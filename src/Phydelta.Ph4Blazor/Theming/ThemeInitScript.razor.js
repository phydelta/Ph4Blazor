// Theme persistence for ThemeState (interactive). The application to <html> before the first paint is done by
// the inline script of ThemeInitScript, which exposes window.ph4blazorTheme.apply.

const ON_CLIENT_CHANGED = 'OnClientChanged';
const DARK_QUERY = '(prefers-color-scheme: dark)';
// The inline script emits it when the theme changes without interactivity (ThemeToggle in Static SSR).
const CHANGE_EVENT = 'ph4blazor:themechange';

function readCookie(key) {
  const parts = document.cookie ? document.cookie.split('; ') : [];
  for (const part of parts) {
    const eq = part.indexOf('=');
    if (part.slice(0, eq) === key) {
      return decodeURIComponent(part.slice(eq + 1));
    }
  }
  return null;
}

/** Saved value (localStorage or, if there is none, the cookie), or null. */
export function read(key) {
  let value = null;
  try {
    value = localStorage.getItem(key);
  } catch {
    // localStorage not available (strict private mode, sandboxed iframes…).
  }
  return value !== null ? value : readCookie(key);
}

/** Whether the system prefers dark mode. */
export function prefersDark() {
  return window.matchMedia(DARK_QUERY).matches;
}

/** Saves to localStorage and to the cookie (for prerendering) and applies to <html>. */
export function write(key, value) {
  try {
    localStorage.setItem(key, value);
  } catch {
    // Without localStorage, the cookie remains.
  }
  document.cookie = `${key}=${encodeURIComponent(value)}; path=/; max-age=31536000; samesite=lax` +
    (location.protocol === 'https:' ? '; secure' : '');

  if (window.ph4blazorTheme) {
    window.ph4blazorTheme.apply(value);
  } else {
    applyFallback(value);
  }
  removeThemeControlQuery();
}

// Without <ThemeInitScript /> on the page: applies the essentials (without protection against enhanced navigation).
function applyFallback(value) {
  const params = new URLSearchParams(value);
  const scheme = params.get('color-scheme');
  const html = document.documentElement;
  html.setAttribute('data-bs-theme', scheme === 'dark' || (scheme === 'auto' && prefersDark()) ? 'dark' : 'light');
  html.setAttribute('dir', params.get('rtl') === 'true' ? 'rtl' : 'ltr');
  for (const name of ['palette', 'typography']) {
    const variant = params.get(name);
    if (variant && variant !== 'default') {
      html.setAttribute(`data-p4b-${name}`, variant);
    } else {
      html.removeAttribute(`data-p4b-${name}`);
    }
  }
  html.classList.toggle('navbar-vertical-collapsed', params.get('navbar-vertical-collapsed') === 'true');
}

// Like theme-control.js: after an explicit change, the URL stops forcing the configuration on reload.
function removeThemeControlQuery() {
  const url = new URL(location.href);
  if (url.searchParams.get('theme-control') === 'true') {
    url.search = '';
    history.replaceState(history.state, '', url);
  }
}

class ThemeWatcher {
  #dotNetRef;
  #key;
  #abort = new AbortController();

  constructor(dotNetRef, key) {
    this.#dotNetRef = dotNetRef;
    this.#key = key;
    const signal = this.#abort.signal;
    window.matchMedia(DARK_QUERY).addEventListener('change', () => this.#notify(), { signal });
    window.addEventListener('storage', e => {
      if (e.key === this.#key) {
        this.#notify();
      }
    }, { signal });
    window.addEventListener(CHANGE_EVENT, () => this.#notify(), { signal });
  }

  async #notify() {
    try {
      await this.#dotNetRef.invokeMethodAsync(ON_CLIENT_CHANGED, read(this.#key), prefersDark());
    } catch {
      // Circuit disconnected or reference already released.
    }
  }

  dispose() {
    this.#abort.abort();
  }
}

/** Notifies .NET of changes from another tab, of the system preference and of the changes made without interactivity. */
export function watch(dotNetRef, key) {
  return new ThemeWatcher(dotNetRef, key);
}
