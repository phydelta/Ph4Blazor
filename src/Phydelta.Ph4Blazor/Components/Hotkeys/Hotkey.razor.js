// Keyboard shortcuts (#71): a keydown listener on the document that recognizes the combinations registered in
// HotkeyService, cancels the browser's action when the shortcut asks for it (it has to happen right away, it cannot wait for
// .NET) and notifies .NET with the shortcut id. It creates no nodes and touches no styles.

const NON_TEXT_INPUTS = new Set([
  'button', 'checkbox', 'color', 'file', 'hidden', 'image', 'radio', 'range', 'reset', 'submit',
]);

function detectMac() {
  const platform = navigator.userAgentData?.platform || navigator.platform || navigator.userAgent || '';
  return /mac|iphone|ipad|ipod/i.test(platform);
}

/** If the browser is from Apple: Mod = Cmd. */
export function isMac() {
  return detectMac();
}

function isEditable(element) {
  if (!(element instanceof Element)) {
    return false;
  }
  if (element.isContentEditable) {
    return true;
  }
  switch (element.tagName) {
    case 'TEXTAREA':
    case 'SELECT':
      return true;
    case 'INPUT':
      return !NON_TEXT_INPUTS.has((element.getAttribute('type') || 'text').toLowerCase());
    default:
      return false;
  }
}

function matches(entry, e, mac) {
  const ctrl = entry.ctrl || (entry.mod && !mac);
  const meta = entry.meta || (entry.mod && mac);
  if (e.ctrlKey !== ctrl || e.metaKey !== meta || e.altKey !== entry.alt) {
    return false;
  }
  if (entry.strictShift && e.shiftKey !== entry.shift) {
    return false;
  }
  const key = (e.key || '').toLowerCase();
  if (key === entry.key) {
    return true;
  }
  // With Alt (Option on Mac) or on other layouts, key can be another character: the physical key is checked.
  if (/^[a-z]$/.test(entry.key)) {
    return e.code === `Key${entry.key.toUpperCase()}`;
  }
  if (/^[0-9]$/.test(entry.key)) {
    return e.code === `Digit${entry.key}`;
  }
  return false;
}

/**
 * Starts listening. Returns an object with update(entries) (the full list of shortcuts, in registration order) and
 * dispose(). Each entry: { id, key, ctrl, alt, shift, meta, mod, strictShift, preventDefault, allowInInputs, scope }.
 */
export function listen(dotnet) {
  const mac = detectMac();
  let entries = [];

  function onKeyDown(e) {
    if (e.defaultPrevented || e.isComposing || e.repeat || !entries.length) {
      return;
    }
    const target = e.composedPath ? e.composedPath()[0] : e.target;
    const editable = isEditable(target);
    let best = null;
    for (const entry of entries) {
      if (!matches(entry, e, mac) || (editable && !entry.allowInInputs)) {
        continue;
      }
      if (entry.scope && !(target instanceof Node && entry.scope.contains(target))) {
        continue;
      }
      if (!best) {
        best = entry;
      } else if (entry.scope && !best.scope) {
        best = entry;
      } else if (!entry.scope && best.scope) {
        // The global one does not win over a scoped one.
      } else if (entry.scope && best.scope && entry.scope !== best.scope && entry.scope.contains(best.scope)) {
        // best is in a more inner scope.
      } else {
        best = entry;
      }
    }
    if (!best) {
      return;
    }
    if (best.preventDefault) {
      e.preventDefault();
    }
    dotnet.invokeMethodAsync('OnHotkey', best.id).catch(() => { });
  }

  document.addEventListener('keydown', onKeyDown);

  return {
    update(list) {
      entries = Array.isArray(list) ? list : [];
    },
    dispose() {
      document.removeEventListener('keydown', onKeyDown);
      entries = [];
    },
  };
}
