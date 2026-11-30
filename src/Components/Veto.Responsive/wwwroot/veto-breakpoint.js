// Breakpoint interop. One matchMedia query per breakpoint, so .NET hears about a resize only
// when it crosses one - never once per pixel of a drag.

/**
 * Reports the breakpoint index (how many of `widths` the viewport is at least as wide as) to
 * `OnBreakpointChanged` now and whenever it changes. `widths` comes from .NET so the table has
 * one home. Returns a handle whose `dispose` removes the listeners.
 */
export function observe(dotnet, widths) {
    const queries = widths.map(w => window.matchMedia(`(min-width: ${w}px)`));
    let last = -1;

    // A jump across several breakpoints fires one event per query; only the first one changes the index.
    const report = () => {
        const index = queries.filter(q => q.matches).length;
        if (index !== last) {
            last = index;
            dotnet.invokeMethodAsync('OnBreakpointChanged', index);
        }
    };

    queries.forEach(q => q.addEventListener('change', report));
    report();

    return {
        dispose: () => queries.forEach(q => q.removeEventListener('change', report))
    };
}