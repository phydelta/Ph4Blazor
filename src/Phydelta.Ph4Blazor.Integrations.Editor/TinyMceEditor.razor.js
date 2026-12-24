// TinyMceEditor (#35): creates a TinyMCE 8 editor over the <textarea> that Blazor renders and connects it with .NET.
//
// - TinyMCE does not ship in the package: it is loaded with a <script src> from the same origin (the path comes from .NET
//   based on TinyMceEditorOptions.ScriptPath), once per page. No eval or inline scripts (CSP with script-src 'self').
// - The editor's look stylesheet (tinymce-skin.css) is linked with a <link> from the same origin the first time.
// - The content of the iframe takes the colors and the font of the active theme: they are copied into --p4b-editor-*
//   properties of the iframe's <html> through CSSOM (no <style> nor style attributes), and copied again when the attributes
//   of the page's <html> change (data-bs-theme, classes, dir).
// - The value goes to .NET with TinyMCE's change event (and, with immediate, while typing, with a short wait); .NET
//   sets the value with setContent() only when it changes from outside.
//
// Returns an object with setContent, setReadOnly, setDisabled, setInvalid, focus and dispose.

let loading = null;

/** Loads tinymce.min.js (once) and returns window.tinymce. */
function loadTinyMce(src) {
  if (window.tinymce) {
    return Promise.resolve(window.tinymce);
  }

  if (!loading) {
    loading = new Promise((resolve, reject) => {
      const script = document.createElement('script');
      script.src = src;
      script.async = true;
      script.referrerPolicy = 'origin';
      script.setAttribute('data-p4b-tinymce', '');
      script.addEventListener('load', () => {
        if (window.tinymce) {
          resolve(window.tinymce);
        } else {
          loading = null;
          reject(new Error(`${src} did not define window.tinymce.`));
        }
      });
      script.addEventListener('error', () => {
        loading = null;
        script.remove();
        reject(new Error(`Could not load TinyMCE from ${src}.`));
      });
      document.head.appendChild(script);
    });
  }

  return loading;
}

/** Links the stylesheet if it is not already in the document (enhanced navigation may have removed it). */
function ensureStylesheet(href) {
  if (!href) {
    return;
  }

  const absolute = new URL(href, document.baseURI).href;
  for (const link of document.querySelectorAll('link[rel="stylesheet"]')) {
    if (link.href === absolute) {
      return;
    }
  }

  const link = document.createElement('link');
  link.rel = 'stylesheet';
  link.href = absolute;
  link.setAttribute('data-p4b-editor-css', '');
  document.head.appendChild(link);
}

// Content properties and the variables they come from: first the page's own --p4b-editor-* (the one redefined by whoever
// customizes or by the theme), then --p4b-theme-* and finally the Bootstrap ones.
const CONTENT_VARIABLES = [
  ['--p4b-editor-color', ['--p4b-editor-color', '--p4b-theme-body-color', '--bs-body-color']],
  ['--p4b-editor-bg', ['--p4b-editor-bg', '--p4b-theme-body-bg', '--bs-body-bg']],
  ['--p4b-editor-placeholder', ['--p4b-editor-placeholder', '--p4b-theme-secondary-color', '--bs-secondary-color']],
  ['--p4b-editor-placeholder-size', ['--p4b-editor-placeholder-size']],
  ['--p4b-editor-placeholder-weight', ['--p4b-editor-placeholder-weight']],
  ['--p4b-editor-link', ['--p4b-editor-link', '--p4b-theme-link-color', '--bs-link-color']],
  ['--p4b-editor-code', ['--p4b-editor-code', '--p4b-theme-code-color', '--bs-code-color']],
  ['--p4b-editor-border', ['--p4b-editor-border', '--p4b-theme-border-color', '--bs-border-color']],
  ['--p4b-editor-font', ['--p4b-editor-font', '--p4b-theme-font-sans-serif', '--bs-font-sans-serif']],
  ['--p4b-editor-font-size', ['--p4b-editor-font-size', '--p4b-theme-body-font-size', '--bs-body-font-size']],
];

function themeValue(style, names) {
  for (const name of names) {
    const value = style.getPropertyValue(name).trim();
    if (value) {
      return value;
    }
  }
  return '';
}

function toAbsolute(url) {
  return url ? new URL(url, document.baseURI).href : url;
}

/**
 * Creates the editor. `config` (from .NET): scriptUrl, stylesheetUrl, contentCssUrl, licenseKey, language, languageUrl,
 * toolbar, plugins, menubar, statusbar, height, placeholder, ariaLabel, rtl, dark, readOnly, disabled, invalid,
 * immediate, debounce and options (additional TinyMCE options, which take precedence over the previous ones).
 */
export async function create(textarea, dotnet, config) {
  const tinymce = await loadTinyMce(toAbsolute(config.scriptUrl));
  ensureStylesheet(config.stylesheetUrl);

  const wrapper = textarea.parentElement;
  let editor = null;
  let disposed = false;
  let lastValue = textarea.value;
  let timer = 0;
  let observer = null;
  let labelListener = null;
  let label = null;

  const applyTheme = () => {
    const doc = editor?.getDoc?.();
    if (!doc || !doc.documentElement) {
      return;
    }

    // Fonts of the typographies: the document of the editor does not inherit the @font-face rules of the page.
    for (const link of document.querySelectorAll('link[data-p4b-typography-sheet]')) {
      if (![...doc.querySelectorAll('link[rel="stylesheet"]')].some(other => other.href === link.href)) {
        const copy = doc.createElement('link');
        copy.rel = 'stylesheet';
        copy.href = link.href;
        doc.head.appendChild(copy);
      }
    }

    const style = getComputedStyle(wrapper ?? document.documentElement);
    const root = doc.documentElement.style;
    for (const [property, names] of CONTENT_VARIABLES) {
      const value = themeValue(style, names);
      if (value) {
        root.setProperty(property, value);
      } else {
        root.removeProperty(property);
      }
    }

    const dark = document.documentElement.getAttribute('data-bs-theme') === 'dark';
    root.setProperty('--p4b-editor-color-scheme', dark ? 'dark' : 'light');
    doc.documentElement.setAttribute('data-bs-theme', dark ? 'dark' : 'light');
  };

  const notify = () => {
    if (!editor || disposed) {
      return;
    }

    clearTimeout(timer);
    timer = 0;
    const html = editor.getContent();
    if (html === lastValue) {
      return;
    }

    lastValue = html;
    dotnet.invokeMethodAsync('OnChangeAsync', html).catch(() => { });
  };

  const notifyLater = () => {
    clearTimeout(timer);
    timer = setTimeout(notify, config.debounce ?? 300);
  };

  const setInvalid = invalid => {
    if (!editor) {
      return;
    }

    const targets = [editor.iframeElement, editor.getBody?.()];
    for (const element of targets) {
      if (!element) {
        continue;
      }
      if (invalid) {
        element.setAttribute('aria-invalid', 'true');
      } else {
        element.removeAttribute('aria-invalid');
      }
    }
  };

  // The FormField label points to the (hidden) <textarea>: the click must go to the editor.
  if (textarea.id) {
    label = document.querySelector(`label[for="${CSS.escape(textarea.id)}"]`);
    if (label) {
      labelListener = event => {
        event.preventDefault();
        editor?.focus();
      };
      label.addEventListener('click', labelListener);
    }
  }

  const options = {
    target: textarea,
    license_key: config.licenseKey ?? undefined,
    skin: config.dark ? 'oxide-dark' : 'oxide',
    content_css: [config.dark ? 'dark' : 'default', toAbsolute(config.contentCssUrl)].filter(Boolean),
    menubar: config.menubar ?? false,
    statusbar: config.statusbar ?? false,
    plugins: config.plugins ?? '',
    toolbar: config.toolbar === '' ? false : config.toolbar,
    toolbar_mode: 'sliding',
    promotion: false,
    directionality: config.rtl ? 'rtl' : 'ltr',
    readonly: !!config.readOnly,
    disabled: !!config.disabled,
    // Absolute paths of links and images are not rewritten (TinyMCE makes them relative by default).
    relative_urls: false,
    convert_urls: false,
    setup: ed => {
      editor = ed;
      ed.on('init', () => {
        applyTheme();
        setInvalid(!!config.invalid);
        lastValue = ed.getContent();
      });
      ed.on('change undo redo', notify);
      ed.on('blur', notify);
      if (config.immediate) {
        ed.on('input keyup', notifyLater);
      }
    },
  };

  if (config.height) {
    options.height = config.height;
  }
  if (config.placeholder) {
    options.placeholder = config.placeholder;
  }
  if (config.ariaLabel) {
    options.iframe_aria_text = config.ariaLabel;
  }
  if (config.language) {
    options.language = config.language;
    if (config.languageUrl) {
      options.language_url = toAbsolute(config.languageUrl);
    }
  }
  if (config.options) {
    Object.assign(options, config.options);
  }

  const editors = await tinymce.init(options);
  editor = editors?.[0] ?? editor;

  observer = new MutationObserver(() => applyTheme());
  observer.observe(document.documentElement, {
    attributes: true,
    attributeFilter: ['data-bs-theme', 'data-p4b-palette', 'data-p4b-typography', 'class', 'dir'],
  });

  const handle = {
    /** Sets the content that arrives from .NET (without notifying back). */
    setContent(html) {
      if (!editor) {
        return;
      }
      const value = html ?? '';
      if (editor.getContent() !== value) {
        editor.setContent(value);
      }
      lastValue = editor.getContent();
    },
    setReadOnly(readOnly) {
      editor?.mode?.set(readOnly ? 'readonly' : 'design');
    },
    setDisabled(disabled) {
      editor?.options?.set('disabled', !!disabled);
    },
    setInvalid,
    focus() {
      editor?.focus();
    },
    dispose() {
      if (disposed) {
        return;
      }
      disposed = true;
      clearTimeout(timer);
      observer?.disconnect();
      if (label && labelListener) {
        label.removeEventListener('click', labelListener);
      }
      try {
        editor?.remove();
      } catch {
        // The DOM is already gone (Blazor removed it): there is nothing to restore.
      }
      editor = null;
    },
  };

  if (config.readOnly) {
    handle.setReadOnly(true);
  }

  return handle;
}
