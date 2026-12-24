// Module of the MermaidDiagram component (Phydelta.Ph4Blazor.Integrations.Diagrams, issue #126). MermaidDiagram.razor.cs
// imports it on the first interactive render; it is never used during prerendering or in Static SSR.
//
// What it does: validates and draws the diagram text with Mermaid (copied into the package, vendor/mermaid/) inside the
// element Blazor gives it (Blazor does not paint anything inside it), with the library's theme (colors from the theme
// variables, light or dark), and notifies .NET of the clicks on the nodes. It exports the SVG and a PNG.
//
// Strict CSP (docs/csp.md) without nonce: Mermaid injects a <style> into the SVG BEFORE drawing (it measures the texts
// with those styles) and Cytoscape (mindmap) another one in <head>. `style-src 'self'` blocks both (Chromium checks the
// CSP on any connected <style>, even if it is empty or has another type), and styles applied later do not fix the
// measurements. So, while the render lasts (queued: never two at a time):
//   - the <style> elements that Mermaid creates (document.createElement/createElementNS) do not receive their CSS: it goes
//     to an adopted sheet (new CSSStyleSheet + document.adoptedStyleSheets, CSSOM: the CSP does not block it) before Mermaid measures;
//   - those <style> elements are never connected (Node.prototype.insertBefore/appendChild discard them; everything else passes);
//   - everything is restored at the end (finally).
// Mermaid's CSS is already scoped to the diagram id (#id …), so each diagram has its own sheet without mixing.
// Cytoscape does not inject its <style> if there is already an element with its id: a package <link> with the same rule.
// See issue #126 (CSP test) and the E2E with the strict CSP, which fails if a Mermaid version changes this.
//
// Configuration written in the diagram (#137): Mermaid applies the `%%{init: …}%%` directives and the frontmatter `config`
// passing them through its `sanitize`, which removes (at any depth) the keys of the `secure` list. The component extends
// that list (htmlLabels, dompurifyConfig, themeCSS, fonts, logLevel) and, with allowDiagramConfiguration: false, removes
// from the text the directives and the frontmatter except `title` before handing it to Mermaid (keeping the lines: the
// errors still point to the right line).
//
// Layout (#132): ELK does not ship in the package (EPL-2.0). The application can host a module whose default export is
// a list of layout loaders (@mermaid-js/layout-elk) and pass it in layoutLoaders: it is imported once and registered with
// mermaid.registerLayoutLoaders, which replaces the ELK fragment that throws the error.

import mermaid from './vendor/mermaid/mermaid.js';

const CYTOSCAPE_STYLESHEET_ID = '__________cytoscape_stylesheet';
const SVG_NS = 'http://www.w3.org/2000/svg';

let counter = 0;
let queue = Promise.resolve();

/** Puts a task in the render queue (Mermaid keeps global state: never two at a time). */
function enqueue(task) {
  const run = queue.then(task, task);
  queue = run.then(() => { }, () => { });
  return run;
}

function ensureCytoscapeStylesheet() {
  if (document.getElementById(CYTOSCAPE_STYLESHEET_ID)) {
    return;
  }

  const link = document.createElement('link');
  link.id = CYTOSCAPE_STYLESHEET_ID;
  link.rel = 'stylesheet';
  link.href = new URL('./mermaid-cytoscape.css', import.meta.url).href;
  document.head.appendChild(link);
}

// ---------------------------------------------------------------------------------------------------------------
// Theme: with theme 'auto' Mermaid's `base` theme is used with themeVariables taken from the CSS variables. Each one can
// be changed with a custom property --p4b-mermaid-<kebab-name> (for example --p4b-mermaid-primary-color); without it,
// --p4b-theme-* and, if it does not exist, --bs-* (and a fixed fallback color). They are resolved to rgb(…) with a probe element.
// ---------------------------------------------------------------------------------------------------------------

// The probe is inside a wrapper with a sentinel color: an undefined variable makes the value invalid and the probe would
// inherit that color (this is how it is detected, instead of returning the text color).
const SENTINEL = 'rgb(1, 2, 3)';
let probe = null;

function getProbe() {
  if (!probe || !probe.isConnected) {
    const wrapper = document.createElement('span');
    wrapper.setAttribute('aria-hidden', 'true');
    wrapper.style.display = 'none';
    wrapper.style.color = SENTINEL;
    probe = document.createElement('span');
    wrapper.appendChild(probe);
    document.body.appendChild(wrapper);
  }
  return probe;
}

/** Resolves a CSS color (with `var(--…)`) to `rgb(…)`; if it is not valid or uses an undefined variable, returns null. */
export function resolveColor(value) {
  const el = getProbe();
  el.style.color = '';
  el.style.color = value;
  if (!el.style.color) {
    return null;
  }
  const color = getComputedStyle(el).color;
  return color && color !== SENTINEL ? color : null;
}

function themeVar(name, fallback) {
  return `var(--p4b-theme-${name}, var(--bs-${name}, ${fallback}))`;
}

// Variables of Mermaid's `base` theme (Mermaid derives the others from these: mainBkg from primaryColor, nodeBorder from
// primaryBorderColor…, so changing primaryColor through ThemeVariables changes the fill of the nodes).
const themeTokens = {
  background: themeVar('body-bg', '#fff'),
  primaryColor: themeVar('primary-bg-subtle', '#cfe2ff'),
  primaryBorderColor: themeVar('primary', '#0d6efd'),
  primaryTextColor: themeVar('emphasis-color', '#000'),
  secondaryColor: themeVar('secondary-bg', '#e9ecef'),
  secondaryBorderColor: themeVar('border-color', '#dee2e6'),
  secondaryTextColor: themeVar('body-color', '#212529'),
  tertiaryColor: themeVar('tertiary-bg', '#f8f9fa'),
  tertiaryBorderColor: themeVar('border-color', '#dee2e6'),
  tertiaryTextColor: themeVar('body-color', '#212529'),
  lineColor: themeVar('secondary-color', '#6c757d'),
  textColor: themeVar('body-color', '#212529'),
  titleColor: themeVar('emphasis-color', '#000'),
  clusterBkg: themeVar('tertiary-bg', '#f8f9fa'),
  clusterBorder: themeVar('border-color', '#dee2e6'),
  edgeLabelBackground: themeVar('body-bg', '#fff'),
  noteBkgColor: themeVar('warning-bg-subtle', '#fff3cd'),
  noteBorderColor: themeVar('warning-border-subtle', '#ffe69c'),
  noteTextColor: themeVar('body-color', '#212529'),
};

const kebab = name => name.replace(/[A-Z]/g, c => '-' + c.toLowerCase());

function isDark() {
  return document.documentElement.getAttribute('data-bs-theme') === 'dark';
}

function themeVariables(host, overrides) {
  const variables = {};
  for (const [name, value] of Object.entries(themeTokens)) {
    const color = resolveColor(`var(--p4b-mermaid-${kebab(name)}, ${value})`);
    if (color) {
      variables[name] = color;
    }
  }

  const style = getComputedStyle(host);
  variables.fontFamily = style.fontFamily;
  variables.fontSize = style.fontSize;
  variables.darkMode = isDark();
  for (const [name, value] of Object.entries(overrides ?? {})) {
    if (typeof value === 'string' && value.includes('var(')) {
      // With CSS variables: the resolved color; if the variable does not exist in the theme, it is ignored (Mermaid would not understand it).
      const color = resolveColor(value);
      if (color) {
        variables[name] = color;
      }
    } else {
      variables[name] = value;
    }
  }
  return variables;
}

// Keys that the diagram text cannot change if .NET does not send the list (MermaidDiagramOptions): Mermaid's own and
// the ones the component adds.
const DEFAULT_SECURE = [
  'secure', 'securityLevel', 'startOnLoad', 'maxTextSize', 'suppressErrorRendering', 'maxEdges',
  'htmlLabels', 'dompurifyConfig', 'themeCSS', 'fontFamily', 'altFontFamily', 'logLevel',
];

function mermaidConfig(host, options) {
  const theme = options.theme ?? 'auto';
  const settings = options.config ?? {};
  const config = {
    startOnLoad: false,
    // strict: no HTML or scripts in the labels and no Mermaid `click` (the clicks come from this module).
    securityLevel: 'strict',
    suppressErrorRendering: true,
    // Mermaid 12 lays out by default with ELK, which does not ship in the package (elkjs: EPL-2.0): dagre, Mermaid's classic
    // layout, unless the application asks for another (Layout; `elk` if it has registered ELK in layoutLoaders). A diagram
    // can ask for its own in its configuration (`layout: layered`); an unknown one falls back to dagre.
    layout: settings.layout || 'dagre',
    // Labels as SVG text (not HTML in foreignObject). It takes priority over flowchart.htmlLabels.
    htmlLabels: settings.htmlLabels === true,
    secure: Array.isArray(settings.secure) && settings.secure.length > 0 ? [...settings.secure] : [...DEFAULT_SECURE],
    theme: theme === 'auto' ? 'base' : theme,
  };
  if (Number.isFinite(settings.maxTextSize)) {
    config.maxTextSize = settings.maxTextSize;
  }
  if (Number.isFinite(settings.maxEdges)) {
    config.maxEdges = settings.maxEdges;
  }
  if (theme === 'auto') {
    config.themeVariables = themeVariables(host, options.themeVariables);
  } else if (options.themeVariables) {
    config.themeVariables = { ...options.themeVariables };
  }
  return config;
}

// ---------------------------------------------------------------------------------------------------------------
// Configuration written in the diagram (allowDiagramConfiguration: false).
// ---------------------------------------------------------------------------------------------------------------

// The same expressions Mermaid uses to recognize the frontmatter (at the start of the text) and the directives.
const FRONTMATTER = /^(-{3}\s*[\n\r])(.*?)([\n\r]-{3}\s*)(?=[\n\r]|$)/s;
const DIRECTIVE = /%{2}{\s*(?:(\w+)\s*:|(\w+))\s*(?:(\w+)|((?:(?!}%{2}).|\r?\n)*))?\s*(?:}%{2})?/gi;
// Frontmatter keys that are not configuration: the title and the Gantt display mode.
const FRONTMATTER_KEYS = new Set(['title', 'displayMode']);

/** The same number of line breaks that there are in `text` (so as not to move the error lines). */
const newlines = text => text.replace(/[^\n]/g, '');

/**
 * Removes from the text the `%%{…}%%` directives and, from the frontmatter, everything except `title` and `displayMode` (including `config`).
 * Keeps the number of lines.
 */
export function withoutDiagramConfiguration(definition) {
  let text = definition.replace(DIRECTIVE, newlines);
  const match = FRONTMATTER.exec(text);
  if (match) {
    let keep = false;
    const body = match[2].split('\n').map(line => {
      const key = /^([A-Za-z_][\w-]*)\s*:/.exec(line);
      if (key) {
        keep = FRONTMATTER_KEYS.has(key[1]);
      } else if (line.trim() !== '' && !/^\s/.test(line)) {
        // Anything else in the first column (comments, `<<:`, lists): out, and whatever hangs from it.
        keep = false;
      }
      return keep ? line : '';
    });
    text = match[1] + body.join('\n') + match[3] + text.slice(match[0].length);
  }
  return text;
}

// ---------------------------------------------------------------------------------------------------------------
// Layout engines of the application (layoutLoaders): ELK or others.
// ---------------------------------------------------------------------------------------------------------------

const layoutModules = new Map();

/** Imports (once per URL) the layout loader modules and registers them in Mermaid. A failure is reported in the console. */
function loadLayouts(paths) {
  return Promise.all((paths ?? []).map(path => {
    const href = new URL(path, document.baseURI).href;
    let loading = layoutModules.get(href);
    if (!loading) {
      loading = import(href).then(module => {
        const loaders = module.default ?? module.layouts;
        if (!Array.isArray(loaders)) {
          throw new Error('the module does not export a list of layout loaders (export default [...])');
        }
        mermaid.registerLayoutLoaders(loaders);
      }).catch(error => {
        layoutModules.delete(href);
        console.warn(`[Ph4Blazor] MermaidDiagram: could not load the layout module ${path}.`, error);
      });
      layoutModules.set(href, loading);
    }
    return loading;
  }));
}

// ---------------------------------------------------------------------------------------------------------------
// Render with Mermaid's <style> elements diverted to an adopted sheet (see the header).
// ---------------------------------------------------------------------------------------------------------------

function adopt(sheet) {
  document.adoptedStyleSheets = [...document.adoptedStyleSheets, sheet];
}

function unadopt(sheet) {
  if (sheet) {
    document.adoptedStyleSheets = document.adoptedStyleSheets.filter(s => s !== sheet);
  }
}

function findDescriptor(el, prop) {
  for (let o = Object.getPrototypeOf(el); o; o = Object.getPrototypeOf(o)) {
    const d = Object.getOwnPropertyDescriptor(o, prop);
    if (d) {
      return d;
    }
  }
  return null;
}

async function renderIntercepted(id, definition, sheet, container) {
  const marker = '#' + id;
  const chunks = [];
  const diverted = new WeakSet();

  const divert = el => {
    for (const prop of ['innerHTML', 'textContent']) {
      const d = findDescriptor(el, prop);
      Object.defineProperty(el, prop, {
        configurable: true,
        get() { return d.get.call(this); },
        set(value) {
          if (typeof value === 'string' && value.includes(marker)) {
            chunks.push(value);
            sheet.replaceSync(chunks.join('\n'));
            diverted.add(el);
          } else {
            d.set.call(this, value);
          }
        },
      });
    }
    return el;
  };

  const create = document.createElement;
  const createNS = document.createElementNS;
  const insertBefore = Node.prototype.insertBefore;
  const appendChild = Node.prototype.appendChild;
  document.createElement = function (tag, ...rest) {
    const el = create.call(this, tag, ...rest);
    return String(tag).toLowerCase() === 'style' ? divert(el) : el;
  };
  document.createElementNS = function (ns, tag, ...rest) {
    const el = createNS.call(this, ns, tag, ...rest);
    return String(tag).toLowerCase() === 'style' ? divert(el) : el;
  };
  Node.prototype.insertBefore = function (node, ref) {
    return diverted.has(node) ? node : insertBefore.call(this, node, ref);
  };
  Node.prototype.appendChild = function (node) {
    return diverted.has(node) ? node : appendChild.call(this, node);
  };

  try {
    // Mermaid's temporary container goes inside the canvas: the diagrams that measure their width (Gantt) take the canvas
    // width and not the one of <body>.
    const { svg } = await mermaid.render(id, definition, container);
    if (chunks.length === 0) {
      console.warn(`[Ph4Blazor] MermaidDiagram: the CSS of ${id} was not captured; has Mermaid changed?`);
    }
    return { svg: stripStyles(svg), css: chunks.join('\n') };
  } finally {
    delete document.createElement;
    delete document.createElementNS;
    Node.prototype.insertBefore = insertBefore;
    Node.prototype.appendChild = appendChild;
    // What Mermaid leaves in <body> if it fails halfway (its temporary container is "d" + id).
    document.getElementById('d' + id)?.remove();
  }
}

/** Removes the <style> elements from the SVG (empty: their CSS is already in the adopted sheet). */
function stripStyles(svg) {
  const doc = new DOMParser().parseFromString(svg, 'image/svg+xml');
  if (doc.querySelector('parsererror')) {
    // Not well-formed XML (such as an unclosed <br> in a label): the HTML parser accepts it.
    const html = new DOMParser().parseFromString(svg, 'text/html');
    html.querySelectorAll('style').forEach(s => s.remove());
    return html.body.innerHTML;
  }
  doc.querySelectorAll('style').forEach(s => s.remove());
  return new XMLSerializer().serializeToString(doc.documentElement);
}

/** Line of the Mermaid error (the parsers of each diagram type report it in different ways). */
function errorInfo(error) {
  const message = String(error?.message ?? error ?? '').trim();
  let line = error?.hash?.loc?.first_line ?? (typeof error?.hash?.line === 'number' ? error.hash.line + 1 : null);
  if (line == null) {
    const match = /line\s*:?\s*(\d+)/i.exec(message);
    line = match ? Number(match[1]) : null;
  }
  return { ok: false, message, line };
}

// ---------------------------------------------------------------------------------------------------------------
// Nodes: click and keyboard (with OnNodeClick).
// ---------------------------------------------------------------------------------------------------------------

const NODE_SELECTOR = 'g.node, .task, rect.actor, g.actor';

/** Node id in the diagram text from the element id (flowchart-A-0 → A, classId-Customer-0 → Customer…). */
function nodeId(elementId) {
  const match = /^(?:flowchart|classId|state|entity)-(.+)-\d+$/.exec(elementId);
  return match ? match[1] : elementId;
}

function nodeArgs(svg, node) {
  const prefix = svg.id + '-';
  const rawId = node.id || node.closest('[id]')?.id || '';
  const elementId = rawId.startsWith(prefix) ? rawId.slice(prefix.length) : rawId;
  const text = (node.classList.contains('task')
    ? svg.querySelector(`#${CSS.escape(rawId)}-text`)?.textContent
    : node.textContent ?? node.getAttribute('name')) ?? '';
  return {
    nodeId: nodeId(elementId),
    elementId,
    text: text.replace(/\s+/g, ' ').trim(),
    diagramType: svg.getAttribute('aria-roledescription') ?? '',
  };
}

// ---------------------------------------------------------------------------------------------------------------
// Export.
// ---------------------------------------------------------------------------------------------------------------

function exportSvg(state) {
  const svg = state.host.querySelector('svg');
  if (!svg) {
    return null;
  }

  const copy = svg.cloneNode(true);
  copy.removeAttribute('style');
  copy.querySelectorAll('[tabindex]').forEach(n => { n.removeAttribute('tabindex'); n.removeAttribute('role'); });
  const box = svg.viewBox?.baseVal;
  if (box && box.width > 0) {
    copy.setAttribute('width', String(Math.ceil(box.width)));
    copy.setAttribute('height', String(Math.ceil(box.height)));
  }
  // In the exported file the CSS goes inside the SVG (outside the page there is no CSP that blocks it).
  const style = document.createElementNS(SVG_NS, 'style');
  const background = resolveColor(themeVar('body-bg', '#fff'));
  style.textContent = state.css + (background ? `\n#${svg.id}{background-color:${background};}` : '');
  copy.insertBefore(style, copy.firstChild);
  return '<?xml version="1.0" encoding="UTF-8"?>\n' + new XMLSerializer().serializeToString(copy);
}

function download(blob, fileName) {
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = fileName;
  a.hidden = true;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

async function svgToPngBlob(svgText, scale) {
  // data: (not blob:) for the image: the recommended CSP only allows img-src 'self' data:.
  const img = new Image();
  img.decoding = 'async';
  img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(svgText);
  await img.decode();
  const canvas = document.createElement('canvas');
  canvas.width = Math.max(1, Math.ceil(img.naturalWidth * scale));
  canvas.height = Math.max(1, Math.ceil(img.naturalHeight * scale));
  const context = canvas.getContext('2d');
  context.scale(scale, scale);
  context.drawImage(img, 0, 0);
  return await new Promise((resolve, reject) =>
    canvas.toBlob(b => (b ? resolve(b) : reject(new Error('Could not generate the PNG.'))), 'image/png'));
}

// ---------------------------------------------------------------------------------------------------------------
// API for .NET.
// ---------------------------------------------------------------------------------------------------------------

/**
 * Creates the diagram on `host`. `options`: { theme, themeVariables, clickable, config }; `config` (MermaidJsConfig):
 * { layout, htmlLabels, maxTextSize, maxEdges, secure, allowDiagramConfiguration, layoutLoaders }.
 * Returns the object that .NET handles it with (render, setOptions, refreshTheme, svg, downloadSvg, downloadPng, dispose).
 */
export function create(host, callbacks, options) {
  ensureCytoscapeStylesheet();
  const state = {
    host,
    callbacks,
    options: { ...options },
    base: `p4b-mermaid-${++counter}`,
    renders: 0,
    definition: '',
    sheet: null,
    css: '',
    key: null,
    diagramType: '',
    title: null,
    description: null,
    disposed: false,
  };

  const markNodes = () => {
    const svg = host.querySelector('svg');
    if (!svg) {
      return;
    }
    for (const node of svg.querySelectorAll(NODE_SELECTOR)) {
      if (state.options.clickable) {
        node.setAttribute('tabindex', '0');
        node.setAttribute('role', 'button');
      } else {
        node.removeAttribute('tabindex');
        node.removeAttribute('role');
      }
    }
  };

  const activate = node => {
    const svg = host.querySelector('svg');
    if (svg && !state.disposed) {
      callbacks.invokeMethodAsync('OnNodeClick', nodeArgs(svg, node)).catch(() => { });
    }
  };

  const onClick = e => {
    if (!state.options.clickable) {
      return;
    }
    const node = e.target.closest?.(NODE_SELECTOR);
    if (node && host.contains(node)) {
      activate(node);
    }
  };

  const onKeyDown = e => {
    if (!state.options.clickable || (e.key !== 'Enter' && e.key !== ' ')) {
      return;
    }
    const node = e.target.closest?.(NODE_SELECTOR);
    if (node && host.contains(node)) {
      e.preventDefault();
      activate(node);
    }
  };

  host.addEventListener('click', onClick);
  host.addEventListener('keydown', onKeyDown);

  const render = definition => enqueue(async () => {
    if (state.disposed) {
      return { ok: true };
    }

    state.definition = definition ?? '';
    if (!state.definition.trim()) {
      host.replaceChildren();
      unadopt(state.sheet);
      state.sheet = null;
      state.css = '';
      state.key = null;
      return { ok: true };
    }

    // Same text and same configuration (colors already resolved) as what is drawn: nothing to do. It avoids the double
    // render when ThemeState (.NET) and the data-bs-theme observer notify at the same time.
    const config = mermaidConfig(host, state.options);
    const settings = state.options.config ?? {};
    const text = settings.allowDiagramConfiguration === false
      ? withoutDiagramConfiguration(state.definition)
      : state.definition;
    const key = JSON.stringify([text, config]);
    if (key === state.key && host.querySelector('svg')) {
      return { ok: true, diagramType: state.diagramType, title: state.title, description: state.description };
    }

    await loadLayouts(settings.layoutLoaders);
    if (state.disposed) {
      return { ok: true };
    }

    mermaid.initialize(config);
    try {
      await mermaid.parse(text);
    } catch (error) {
      state.key = null;
      return errorInfo(error);
    }

    const id = `${state.base}-${++state.renders}`;
    const sheet = new CSSStyleSheet();
    adopt(sheet);
    let result;
    try {
      result = await renderIntercepted(id, text, sheet, host);
    } catch (error) {
      unadopt(sheet);
      state.key = null;
      return errorInfo(error);
    }

    if (state.disposed) {
      unadopt(sheet);
      return { ok: true };
    }

    // The previous diagram keeps its sheet until it is replaced: no flicker.
    host.innerHTML = result.svg;
    unadopt(state.sheet);
    state.sheet = sheet;
    state.css = result.css;
    state.key = key;
    const svg = host.querySelector('svg');
    state.diagramType = svg?.getAttribute('aria-roledescription') ?? '';
    // accTitle / accDescr of the text: Mermaid sets them as the <title> and <desc> of the SVG.
    state.title = svg?.querySelector(':scope > title')?.textContent?.trim() || null;
    state.description = svg?.querySelector(':scope > desc')?.textContent?.trim() || null;
    markNodes();
    return { ok: true, diagramType: state.diagramType, title: state.title, description: state.description };
  });

  // Switch between light and dark, or of palette or typography (in addition to the ThemeState notice from .NET).
  const look = () => ['data-bs-theme', 'data-p4b-palette', 'data-p4b-typography']
    .map(name => document.documentElement.getAttribute(name)).join('|');
  let currentLook = look();
  const themeObserver = new MutationObserver(() => {
    if (look() !== currentLook) {
      currentLook = look();
      if ((state.options.theme ?? 'auto') === 'auto' && state.definition.trim()) {
        render(state.definition);
      }
    }
  });
  themeObserver.observe(document.documentElement, { attributes: true, attributeFilter: ['data-bs-theme', 'data-p4b-palette', 'data-p4b-typography'] });

  return {
    render,
    setOptions(options) {
      state.options = { ...options };
      markNodes();
    },
    refreshTheme() {
      currentLook = look();
      return state.definition.trim() ? render(state.definition) : Promise.resolve({ ok: true });
    },
    svg() {
      return enqueue(() => exportSvg(state));
    },
    async copyText(text) {
      try {
        await navigator.clipboard.writeText(text);
        return true;
      } catch {
        return false;
      }
    },
    downloadSvg(fileName) {
      return enqueue(() => {
        const text = exportSvg(state);
        if (!text) {
          return false;
        }
        download(new Blob([text], { type: 'image/svg+xml' }), fileName);
        return true;
      });
    },
    downloadPng(fileName, scale) {
      return enqueue(async () => {
        const text = exportSvg(state);
        if (!text) {
          return false;
        }
        try {
          download(await svgToPngBlob(text, scale > 0 ? scale : 2), fileName);
          return true;
        } catch (error) {
          console.warn('[Ph4Blazor] MermaidDiagram: could not export the PNG.', error);
          return false;
        }
      });
    },
    dispose() {
      state.disposed = true;
      themeObserver.disconnect();
      host.removeEventListener('click', onClick);
      host.removeEventListener('keydown', onKeyDown);
      unadopt(state.sheet);
      state.sheet = null;
      host.replaceChildren();
    },
  };
}
