// Scroll-spy, shared by VetoHandbookToc and the nav components' section links.
//
// Works out which section the reader is in and tells .NET only when that changes - never per
// scroll event. Listens on window in the capture phase, because scroll does not bubble: that
// way it hears the window and any scrolling container the page happens to live in.

const handles = new WeakMap();

/** The box a section scrolls in: a scrolling container - a layout's main area, say - or null for the window. */
function scroller(element) {
    for (let parent = element.parentElement; parent && parent !== document.body; parent = parent.parentElement) {
        const overflow = getComputedStyle(parent).overflowY;

        if ((overflow === 'auto' || overflow === 'scroll') && parent.scrollHeight > parent.clientHeight) {
            return parent;
        }
    }

    return null;
}

/** The top of that box, which is where "the top" is for a reader in there: 0 for the window. */
function scrollTop(element) {
    return scroller(element)?.getBoundingClientRect().top ?? 0;
}

/**
 * Scrolls a section to the top of its box over a set time, easing in and out - for a scroll
 * slower (or faster) than the browser's own smooth one, whose speed cannot be set. Lands where
 * scrollIntoView would, scroll-margin-top included. Returns a function that stops it.
 * ponytail: scrolls the nearest scrolling box only, and ignores its scroll-padding-top; use
 * the browser's smooth scroll (duration 0) for nested scrollers.
 */
function scrollOver(target, duration) {
    const box = scroller(target);
    const now = () => box ? box.scrollTop : window.scrollY;
    const max = box ? box.scrollHeight - box.clientHeight : document.documentElement.scrollHeight - innerHeight;
    const margin = parseFloat(getComputedStyle(target).scrollMarginTop) || 0;
    const from = now();
    const to = Math.max(0, Math.min(max, from + target.getBoundingClientRect().top - (box?.getBoundingClientRect().top ?? 0) - margin));
    const ease = t => t < 0.5 ? 4 * t * t * t : 1 - (-2 * t + 2) ** 3 / 2;
    const start = performance.now();
    let frame = 0;

    // 'instant' per step: a page whose CSS says scroll-behavior: smooth would otherwise smooth
    // every frame of this animation, and lag behind it.
    const step = time => {
        const t = Math.min(1, (time - start) / duration);
        (box ?? window).scrollTo({ top: from + (to - from) * ease(t), behavior: 'instant' });
        frame = t < 1 ? requestAnimationFrame(step) : (stop(), 0);
    };

    frame = requestAnimationFrame(step);

    // The reader takes over with the wheel, a touch or a key: let them.
    const stop = () => {
        cancelAnimationFrame(frame);
        removeEventListener('wheel', stop);
        removeEventListener('touchstart', stop);
        removeEventListener('keydown', stop);
    };

    addEventListener('wheel', stop, { passive: true });
    addEventListener('touchstart', stop, { passive: true });
    addEventListener('keydown', stop);

    return stop;
}

/**
 * Starts tracking the current section.
 * @param {HTMLElement} nav the component's root element, used as the handle's key
 * @param {any} dotnet the component's DotNetObjectReference
 * @param {string[]} ids the section ids, in page order
 * @param {number} offset px from the top of the viewport that counts as "reading here"
 * @param {'smooth'|'instant'|'auto'} behavior how the component's own links to these sections
 *     scroll there; 'auto' leaves the click to the browser and Blazor
 * @param {number} duration for 'smooth': ms the scroll takes, or 0 for the browser's own speed
 */
export function observe(nav, dotnet, ids, offset, behavior = 'auto', duration = 0) {
    unobserve(nav);

    let current;
    let frame = 0;
    let stopScroll = () => {};

    const pick = () => {
        frame = 0;

        // The last section whose top has passed the reading line. Looked up each time rather
        // than cached, so sections rendered after the rail are still found.
        let active = null;

        for (const id of ids) {
            const element = document.getElementById(id);

            // A section's own scroll-margin-top is where an anchor jump leaves it, so that
            // line counts as reached too - otherwise jumping to a section would not mark it.
            const margin = element ? parseFloat(getComputedStyle(element).scrollMarginTop) || 0 : 0;

            if (element && element.getBoundingClientRect().top - scrollTop(element) - Math.max(offset, margin) <= 1) {
                active = id;
            }
        }

        if (active !== current) {
            current = active;
            dotnet.invokeMethodAsync('OnSpiedSection', active);
        }
    };

    const onScroll = () => {
        // The component's root has left the page - hidden, or gone before unobserve() could
        // find it by its reference: stop, rather than keep reporting to it.
        if (!nav.isConnected) {
            unobserve(nav);
            return;
        }

        if (!frame) {
            frame = requestAnimationFrame(pick);
        }
    };

    // A link to one of these sections, on this page. Handled here, on the component's root,
    // before Blazor's document-level handler sees it: preventing the default stops Blazor
    // jumping there itself, which would cut a smooth scroll short.
    const onClick = event => {
        if (behavior === 'auto' || event.defaultPrevented || event.button !== 0
            || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
            return;
        }

        const link = event.target.closest('a[href]');
        const url = link && nav.contains(link) ? new URL(link.href, location.href) : null;
        const path = p => p.replace(/\/+$/, '').toLowerCase();

        if (!url || !url.hash || path(url.pathname) !== path(location.pathname)) {
            return;
        }

        const target = document.getElementById(decodeURIComponent(url.hash.slice(1)));

        if (!target) {
            return;
        }

        event.preventDefault();

        const smooth = behavior === 'smooth' && !matchMedia('(prefers-reduced-motion: reduce)').matches;
        stopScroll();

        if (smooth && duration > 0) {
            stopScroll = scrollOver(target, duration);
        } else {
            target.scrollIntoView({ behavior: smooth ? 'smooth' : 'instant', block: 'start' });
        }

        if (url.href !== location.href) {
            history.pushState(history.state, '', url.href);
        }
    };

    window.addEventListener('scroll', onScroll, { capture: true, passive: true });
    window.addEventListener('resize', onScroll, { passive: true });
    nav.addEventListener('click', onClick);
    handles.set(nav, () => {
        cancelAnimationFrame(frame);
        stopScroll();
        window.removeEventListener('scroll', onScroll, { capture: true });
        window.removeEventListener('resize', onScroll);
        nav.removeEventListener('click', onClick);
    });

    pick();
}

/** Stops tracking. */
export function unobserve(nav) {
    const stop = nav && handles.get(nav);

    if (stop) {
        stop();
        handles.delete(nav);
    }
}

/** The ids of the elements under root that match selector, in document order - how VetoHandbookPage sorts its rail. */
export const idsInOrder = (root, selector) => Array.from(root.querySelectorAll(selector), element => element.id);
