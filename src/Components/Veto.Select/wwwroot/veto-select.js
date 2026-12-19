// Select interop: showing the list in the top layer, and scrolling the highlighted option into
// view, which the list's aria-activedescendant does not do by itself.

/**
 * Shows the list's popover - the list itself, or a wrapper such as the multi select's dropdown -
 * so no ancestor's overflow or stacking context can clip or cover it, and keeps it under its
 * field: the popover's parent is the field's anchor. The loop ends by itself when Blazor removes
 * the closed list. Then scrolls the highlighted option, if any, into view.
 */
export function open(id, activeId) {
    const pop = document.getElementById(id)?.closest('[popover]');
    if (!pop?.showPopover || pop.matches(':popover-open')) return;

    pop.showPopover();
    const anchor = pop.parentElement;
    let last = '';
    const place = () => {
        if (!pop.isConnected) return;
        const r = anchor.getBoundingClientRect();
        const now = `${r.left}|${r.bottom}|${r.width}`;
        if (now !== last) {
            last = now;
            pop.style.setProperty('--veto-select-panel-left', `${r.left}px`);
            pop.style.setProperty('--veto-select-panel-top', `${r.bottom}px`);
            pop.style.setProperty('--veto-select-panel-width', `${r.width}px`);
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

/** The ids of the elements matching selector inside the element with this id, in markup order. */
export function idsInOrder(id, selector) {
    return Array.from(document.getElementById(id)?.querySelectorAll(selector) ?? [], element => element.id);
}
