// Layout interop. Deliberately tiny: the shell's responsive behaviour is CSS, so JavaScript only
// locks scrolling behind an overlay drawer and moves focus into and out of it.

let lockCount = 0;
let previousOverflow = '';

/**
 * Locks or unlocks page scrolling. Reference-counted, so two overlays open at once do not
 * leave scrolling broken when only one of them closes.
 */
export function setScrollLock(locked) {
    const body = document.body;

    if (locked) {
        if (lockCount === 0) {
            previousOverflow = body.style.overflow;
            body.style.overflow = 'hidden';
        }

        lockCount++;
        return;
    }

    lockCount = Math.max(0, lockCount - 1);

    if (lockCount === 0) {
        body.style.overflow = previousOverflow;
    }
}

/**
 * Moves focus into an overlay drawer that has just opened, remembering what had it - usually
 * the toggle - so restoreFocus can hand it back. Without this, focus stays on the toggle and an
 * Escape pressed there never reaches the drawer.
 */
export function focusDrawer(drawer) {
    if (!drawer || drawer.contains(document.activeElement)) return;
    drawer._vetoReturnFocus = document.activeElement;
    drawer.focus({ preventScroll: true });
}

/**
 * Returns focus to whatever had it before the drawer opened - but only when focus is still in
 * the drawer or has fallen to the body, so a close caused by clicking elsewhere does not pull
 * focus back from where the user put it.
 */
export function restoreFocus(drawer) {
    const target = drawer?._vetoReturnFocus;
    if (!target) return;
    drawer._vetoReturnFocus = null;

    const active = document.activeElement;
    if ((active === document.body || drawer.contains(active)) && target.isConnected) {
        target.focus({ preventScroll: true });
    }
}

/**
 * Whether the viewport is at least `minWidth` CSS pixels wide.
 *
 * Called once, when a responsive drawer first renders, so it can decide whether to start open.
 * A drawer that defaults to open would otherwise cover the whole screen on a phone the moment
 * the page loads. This is a single call at startup, not a resize listener - everything after it
 * is handled by the media queries in the drawer's stylesheet.
 */
export function matchesMinWidth(minWidth) {
    return window.matchMedia(`(min-width: ${minWidth}px)`).matches;
}