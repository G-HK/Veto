// Puts VetoGaugeZone children back in markup order: one an @if adds later registers last, but
// its hidden marker sits where it is written.
export const idsInOrder = (root, selector) => Array.from(root.querySelectorAll(selector), element => element.id);
