// Interop for VetoTextBox's multiline buttons: the clipboard, and the collapse slide.

/**
 * Copies text to the clipboard. Returns false rather than throwing when the browser refuses -
 * the Clipboard API needs a secure context and a user gesture, and neither is guaranteed.
 */
export async function copyText(text) {
    try
    {
        await navigator.clipboard.writeText(text);
        return true;
    } catch {
        return false;
    }
}

/** The field's height right now, in pixels - taken before a collapse or expand re-renders it. */
export function measure(el) {
    return el ? el.getBoundingClientRect().height : 0;
}

/**
 * Slides the field from `from` pixels to the height its new state gives it. No CSS length
 * describes "as tall as the content", so both ends are measured and the slide runs between
 * them; the inline styles are dropped when it ends and the stylesheet takes over again.
 */
export function slide(el, from, ms) {
    if (!el || window.matchMedia('(prefers-reduced-motion: reduce)').matches)
    {
        return;
    }

    finish(el);
    const to = el.getBoundingClientRect().height;

    if (Math.abs(to - from) < 1)
    {
        return;
    }

    // The collapsed state's min/max heights would clamp the slide, so they are lifted until it ends.
    Object.assign(el.style, { minHeight: '0', maxHeight: 'none', overflow: 'hidden', height: `${from}px` });
    el.getBoundingClientRect();
    el.style.transition = `height ${ms}ms cubic-bezier(0.22, 0.61, 0.36, 1)`;
    el.style.height = `${to}px`;

    const done = () => finish(el);
    el._vetoSlideDone = done;
    el.addEventListener('transitionend', done, { once: true });
    el._vetoSlideTimer = setTimeout(done, ms + 50);
}

function finish(el) {
    clearTimeout(el._vetoSlideTimer);

    if (el._vetoSlideDone)
    {
        el.removeEventListener('transitionend', el._vetoSlideDone);
        el._vetoSlideDone = null;
    }

    for (const prop of ['minHeight', 'maxHeight', 'overflow', 'height', 'transition']) {
        el.style[prop] = '';
    }
}