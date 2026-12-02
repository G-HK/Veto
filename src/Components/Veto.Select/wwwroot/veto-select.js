// Select interop: showing the list in the top layer, and scrolling the highlighted option into
// view, which the list's aria-activedescendant does not do by itself.

/**
 * Shows the list as a popover, so no ancestor's overflow or stacking context can clip or cover
 * it, and keeps it under its field. The list's parent is the field's anchor. The loop ends by
 * itself when Blazor removes the closed list. Then scrolls the highlighted option, if any, into view.
 */
export function open(id, activeId) {
    const list = document.getElementById(id);
    if (!list?.showPopover || list.matches(':popover-open')) return;

    list.showPopover();
    const anchor = list.parentElement;
    let last = '';
    const place = () => {
        if (!list.isConnected) return;
        const r = anchor.getBoundingClientRect();
        const now = `${r.left}|${r.bottom}|${r.width}`;
        if (now !== last) {
            last = now;
            list.style.setProperty('--veto-select-panel-left', `${r.left}px`);
            list.style.setProperty('--veto-select-panel-top', `${r.bottom}px`);
            list.style.setProperty('--veto-select-panel-width', `${r.width}px`);
        }
        requestAnimationFrame(place);
    };
    place();
    if (activeId) reveal(activeId);
}

/** Scrolls the option with this id into view inside its list, moving as little as possible. */
export function reveal(id) {
    document.getElementById(id)?.scrollIntoView({ block: 'nearest' });
}
