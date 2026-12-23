// TreeView (#32): only what the browser requires. The tree's keyboard
// (arrows, Home, End, Enter, Space, *, type-ahead by letter) is handled by .NET; here those keys are prevented from scrolling
// the page when the focus is on a node. No styles or nodes.

const KEYS = new Set(['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End', ' ']);

/** Cancels the page scrolling caused by the navigation keys on the nodes of `element`. */
export function tree(element) {
  const abort = new AbortController();
  element.addEventListener('keydown', e => {
    if (KEYS.has(e.key) && !e.altKey && !e.ctrlKey && !e.metaKey && e.target.matches('[role="treeitem"]')) {
      e.preventDefault();
    }
  }, { signal: abort.signal });
  return { dispose: () => abort.abort() };
}
