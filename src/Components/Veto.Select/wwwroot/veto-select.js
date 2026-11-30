// Select interop: the only thing it needs from the browser is scrolling the highlighted option
// into view, which the list's aria-activedescendant does not do by itself.

/** Scrolls the option with this id into view inside its list, moving as little as possible. */
export function reveal(id) {
    document.getElementById(id)?.scrollIntoView({ block: 'nearest' });
}
