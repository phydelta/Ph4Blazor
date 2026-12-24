// Module of the EChart component (Phydelta.Ph4Blazor.Charts, issue #34). EChart.razor.cs imports it on the first
// interactive render; it is never used during prerendering or in Static SSR.
//
// What it does (and nothing else): creates the Apache ECharts instance on the element Blazor gives it (Blazor does not
// paint anything inside it), applies the options that arrive as JSON (incremental setOption), resolves the theme colors
// (`var(--…)` strings) and the named functions (`p4b:…`), follows the size of the container (ResizeObserver) and the
// light/dark scheme (`data-bs-theme` on <html>, in addition to the ThemeState notice from .NET), and tells .NET about the
// requested events. No eval, no inline scripts and no `style` attributes in the HTML (strict CSP, docs/csp.md): the
// styles of our own tooltips go through CSSOM.

import * as echarts from './vendor/echarts/echarts.js';

// ---------------------------------------------------------------------------------------------------------------
// Theme colors: a string with `var(--…)` (for example `var(--p4b-theme-primary, var(--bs-primary))`) is resolved with a
// hidden probe element (the browser computes the color with the variables of the active scheme) and passed to ECharts as
// `rgb(…)`. This way it works with any theme (--p4b-theme-*, with --bs-* as fallback) and with dark mode.
// ---------------------------------------------------------------------------------------------------------------

let probe = null;

function getProbe() {
  if (!probe || !probe.isConnected) {
    probe = document.createElement('span');
    probe.setAttribute('aria-hidden', 'true');
    probe.style.display = 'none';
    document.body.appendChild(probe);
  }
  return probe;
}

/** Resolves a CSS color (with `var(--…)`, `rgba(var(--…-rgb), .5)`…) to `rgb(…)`; if it is not valid, it is returned as is. */
export function resolveColor(value) {
  const el = getProbe();
  el.style.color = '';
  el.style.color = value;
  if (!el.style.color) {
    return value;
  }
  return getComputedStyle(el).color || value;
}

/** Theme variable: `--p4b-theme-{name}` and, if it does not exist, `--bs-{fallback ?? name}`. */
function themeVar(name, fallback) {
  return `var(--p4b-theme-${name}, var(--bs-${fallback ?? name}))`;
}

// Chart values customizable with `--p4b-chart-*` custom properties (a theme redefines them in :root and
// [data-bs-theme]; without them the values here apply, which follow the theme variables and Bootstrap). Each token is
// [token it inherits from, default color]: `var(--p4b-chart-x, var(--p4b-chart-parent, …))`, so a theme can change
// only `--p4b-chart-text-muted` and move everything with it, or fine-tune `--p4b-chart-axis-label`.
const chartTokens = {
  'text': [null, themeVar('body-color')],
  'text-strong': [null, themeVar('emphasis-color')],
  'text-muted': [null, themeVar('secondary-color')],
  'text-subtle': [null, themeVar('tertiary-color')],
  'surface': [null, themeVar('body-bg')],
  'background': [null, themeVar('body-bg')],
  'border': [null, themeVar('border-color')],
  'fill': [null, themeVar('tertiary-bg')],
  'accent': [null, themeVar('primary')],
  'hover': ['accent', null],
  'positive': [null, themeVar('success')],
  'negative': [null, themeVar('danger')],
  'axis-line': ['border', null],
  'axis-label': ['text-muted', null],
  'axis-name': ['text-muted', null],
  'split-line': [null, themeVar('border-color-translucent')],
  'legend': ['text-muted', null],
  'legend-inactive': ['text-subtle', null],
  'tooltip-bg': ['surface', null],
  'tooltip-color': ['text', null],
  'color-1': [null, themeVar('primary')],
  'color-2': [null, themeVar('success')],
  'color-3': [null, themeVar('warning')],
  'color-4': [null, themeVar('danger')],
  'color-5': [null, themeVar('info')],
  'color-6': [null, themeVar('secondary')],
};

function chartVar(name) {
  const [parent, fallback] = chartTokens[name];
  return `var(--p4b-chart-${name}, ${parent ? chartVar(parent) : fallback})`;
}

/** Color of the token `--p4b-chart-{name}`, resolved to `rgb(…)`. */
function chartColor(name) {
  return resolveColor(chartVar(name));
}

/** Numeric value of `--p4b-chart-{name}` (or `fallback`). */
function chartNumber(name, fallback) {
  const raw = getComputedStyle(document.body).getPropertyValue(`--p4b-chart-${name}`).trim();
  const value = parseFloat(raw);
  return Number.isFinite(value) ? value : fallback;
}

/** Text of `--p4b-chart-{name}` (or `fallback`). */
function chartText(name, fallback) {
  return getComputedStyle(document.body).getPropertyValue(`--p4b-chart-${name}`).trim() || fallback;
}

// ---------------------------------------------------------------------------------------------------------------
// Named functions: the options are JSON and cannot carry functions. A string `p4b:<name>` anywhere in the options is
// replaced by the function registered with that name. The application can register its own with registerFunction (same module).
// ---------------------------------------------------------------------------------------------------------------

const functions = new Map();

/**
 * Registers a function to use in the options as `"p4b:<name>"` (formatters, positions…). Call it from
 * an application module that imports this same file (`./_content/Phydelta.Ph4Blazor.Charts/EChart.razor.js`).
 */
export function registerFunction(name, fn) {
  if (typeof name !== 'string' || !/^[\w.-]+$/.test(name) || typeof fn !== 'function') {
    throw new Error('registerFunction(name, fn): name [A-Za-z0-9_.-] and a function.');
  }
  functions.set(name, fn);
}

function element(tag, className, text) {
  const el = document.createElement(tag);
  if (className) {
    el.className = className;
  }
  if (text !== undefined && text !== null) {
    el.textContent = String(text);
  }
  return el;
}

function marker(color) {
  const dot = element('span', 'p4b-chart-tooltip-marker');
  dot.setAttribute('aria-hidden', 'true');
  if (typeof color === 'string') {
    dot.style.backgroundColor = color;
  }
  return dot;
}

function displayValue(value, index = 1) {
  if (Array.isArray(value)) {
    return value[index] ?? value[value.length - 1];
  }
  if (value && typeof value === 'object' && 'value' in value) {
    return displayValue(value.value, index);
  }
  return value;
}

// Title of the axis tooltip: dates, with the short date of the document's language ("Nov 12, 2026").
function axisTitle(param) {
  const value = param.axisValue;
  if (param.axisType && /time/.test(param.axisType) && value !== undefined) {
    const date = new Date(value);
    if (!Number.isNaN(date.getTime())) {
      return new Intl.DateTimeFormat(document.documentElement.lang || undefined, { dateStyle: 'medium' }).format(date);
    }
  }
  return param.axisValueLabel ?? value;
}

// Row "● Series    value": color marker, name and value (in bold, aligned to the end).
function seriesRow(name, value, color) {
  const row = element('div', 'p4b-chart-tooltip-row');
  row.appendChild(marker(color));
  row.appendChild(element('span', 'p4b-chart-tooltip-name', name));
  row.appendChild(element('span', 'p4b-chart-tooltip-value', value));
  return row;
}

// Axis tooltip (trigger "axis"): the axis value and one row per series.
functions.set('tooltip', params => {
  const list = Array.isArray(params) ? params : [params];
  const root = element('div', 'p4b-chart-tooltip');
  if (list.length > 0 && list[0].axisValue !== undefined) {
    root.appendChild(element('div', 'p4b-chart-tooltip-title', axisTitle(list[0])));
  }
  for (const p of list) {
    root.appendChild(seriesRow(p.seriesName, displayValue(p.value), p.borderColor || p.color));
  }
  return root;
});

// Item tooltip (trigger "item"): one row "● Name    value".
functions.set('tooltip-item', params => {
  const p = Array.isArray(params) ? params[0] : params;
  const root = element('div', 'p4b-chart-tooltip');
  root.appendChild(seriesRow(p.name, displayValue(p.value, 0), p.borderColor || p.color));
  return root;
});

// Tooltip position: next to the pointer (to its right and above) and always inside the chart: if it does not fit on
// the right it goes to the left and, if it does not fit above, below.
functions.set('tooltip-position', (point, params, dom, rect, size) => {
  const gap = 14;
  const [width, height] = size.contentSize;
  const [viewWidth, viewHeight] = size.viewSize;
  let x = point[0] + gap;
  if (x + width > viewWidth) {
    x = point[0] - gap - width;
  }
  let y = point[1] - gap - height;
  if (y < 0) {
    y = point[1] + gap;
  }
  return [Math.max(0, Math.min(x, viewWidth - width)), Math.max(0, Math.min(y, viewHeight - height))];
});

// Axis label abbreviated to three letters (for example the months: `value.substring(0, 3)`).
functions.set('abbr3', value => String(value).substring(0, 3));

// Number with thousands separators according to the document's language.
functions.set('number', value => typeof value === 'number'
  ? new Intl.NumberFormat(document.documentElement.lang || undefined).format(value)
  : value);

// Thousands abbreviated (`${value / 1000}k`): 150000 → "150k".
functions.set('thousands', value => typeof value === 'number' && Math.abs(value) >= 1000
  ? `${new Intl.NumberFormat(document.documentElement.lang || undefined, { maximumFractionDigits: 1 }).format(value / 1000)}k`
  : value);

// Percentage: "{value}%".
functions.set('percent', value => `${displayValue(value, 0)}%`);

// ---------------------------------------------------------------------------------------------------------------
// Options: JSON → object with resolved colors and functions.
// ---------------------------------------------------------------------------------------------------------------

const functionToken = /^p4b:([\w.-]+)$/;

function resolveDeep(value) {
  if (typeof value === 'string') {
    const match = functionToken.exec(value);
    if (match && functions.has(match[1])) {
      return functions.get(match[1]);
    }
    return value.includes('var(--') ? resolveColor(value) : value;
  }
  if (Array.isArray(value)) {
    let copy = null;
    for (let i = 0; i < value.length; i++) {
      const item = value[i];
      const resolved = item !== null && typeof item === 'object' || typeof item === 'string' ? resolveDeep(item) : item;
      if (resolved !== item) {
        copy ??= value.slice();
        copy[i] = resolved;
      }
    }
    return copy ?? value;
  }
  if (value !== null && typeof value === 'object') {
    let copy = null;
    for (const key of Object.keys(value)) {
      const item = value[key];
      const resolved = item !== null && typeof item === 'object' || typeof item === 'string' ? resolveDeep(item) : item;
      if (resolved !== item) {
        copy ??= { ...value };
        copy[key] = resolved;
      }
    }
    return copy ?? value;
  }
  return value;
}

// Accumulated copy of the options (unresolved) to resolve the colors again when the theme changes. It imitates the
// ECharts merge enough for that: objects deeply, component arrays by `id` or by position, and the rest of the
// arrays (data, links…) replaced.
const componentArrays = new Set([
  'series', 'xAxis', 'yAxis', 'grid', 'legend', 'title', 'tooltip', 'dataZoom', 'visualMap', 'radar', 'polar',
  'angleAxis', 'radiusAxis', 'geo', 'singleAxis', 'parallel', 'parallelAxis', 'calendar', 'dataset', 'graphic',
  'toolbox', 'brush', 'timeline', 'markLine', 'markPoint', 'markArea', 'matrix', 'thumbnail',
]);

function isPlainObject(value) {
  return value !== null && typeof value === 'object' && !Array.isArray(value);
}

function mergeObject(target, source) {
  const result = { ...target };
  for (const key of Object.keys(source)) {
    const next = source[key];
    const prev = result[key];
    if (componentArrays.has(key) && (Array.isArray(next) || isPlainObject(next))) {
      result[key] = mergeComponents(prev, next);
    } else if (isPlainObject(next) && isPlainObject(prev)) {
      result[key] = mergeObject(prev, next);
    } else {
      result[key] = next;
    }
  }
  return result;
}

function mergeComponents(prev, next) {
  const previous = prev === undefined ? [] : Array.isArray(prev) ? prev : [prev];
  const incoming = Array.isArray(next) ? next : [next];
  const result = previous.slice();
  incoming.forEach((item, index) => {
    if (!isPlainObject(item)) {
      result[index] = item;
      return;
    }
    const byId = item.id !== undefined ? result.findIndex(r => isPlainObject(r) && r.id === item.id) : -1;
    const target = byId >= 0 ? byId : index;
    result[target] = isPlainObject(result[target]) ? mergeObject(result[target], item) : item;
  });
  return result;
}

function accumulate(state, raw, notMerge, replaceMerge) {
  if (notMerge || !state) {
    return raw;
  }
  const base = { ...state };
  for (const key of replaceMerge ?? []) {
    delete base[key];
  }
  return mergeObject(base, raw);
}

// ---------------------------------------------------------------------------------------------------------------
// ECharts theme with the colors of the active theme: palette, axes, grid, legend and tooltip. It is recalculated when
// the scheme changes.
// ---------------------------------------------------------------------------------------------------------------

function buildTheme() {
  const c = {};
  for (const name of Object.keys(chartTokens)) {
    c[name] = chartColor(name);
  }
  const font = getComputedStyle(document.body).fontFamily || 'sans-serif';
  const labelMargin = chartNumber('axis-label-margin', 10);
  const splitLineType = chartText('split-line-type', 'solid');

  const axis = (splitLine) => ({
    axisLine: { lineStyle: { color: c['axis-line'] } },
    axisTick: { show: false, lineStyle: { color: c['axis-line'] } },
    axisLabel: { color: c['axis-label'], margin: labelMargin },
    splitLine: { show: splitLine, lineStyle: { type: splitLineType, color: c['split-line'] } },
    splitArea: { show: false },
    nameTextStyle: { color: c['axis-name'] },
  });

  return {
    color: [c['color-1'], c['color-2'], c['color-3'], c['color-4'], c['color-5'], c['color-6']],
    backgroundColor: 'transparent',
    textStyle: { fontFamily: font, color: c.text },
    title: { textStyle: { color: c['text-strong'] }, subtextStyle: { color: c['text-muted'] } },
    legend: { textStyle: { color: c.legend }, inactiveColor: c['legend-inactive'], pageTextStyle: { color: c.legend } },
    tooltip: {
      padding: [chartNumber('tooltip-padding-y', 8), chartNumber('tooltip-padding-x', 12)],
      backgroundColor: c['tooltip-bg'],
      borderColor: c.border,
      borderWidth: 1,
      textStyle: { color: c['tooltip-color'], fontFamily: font },
      transitionDuration: 0,
      axisPointer: { lineStyle: { color: c.border }, crossStyle: { color: c.border }, shadowStyle: { color: 'rgba(127,127,127,0.1)' } },
    },
    categoryAxis: axis(false),
    valueAxis: axis(true),
    logAxis: axis(true),
    timeAxis: axis(false),
    radar: {
      axisName: { color: c['text-muted'] },
      axisLine: { lineStyle: { color: c.border } },
      splitLine: { lineStyle: { color: c.border } },
      splitArea: { areaStyle: { color: [c.background, c.surface] } },
    },
    gauge: {
      axisLabel: { color: c['axis-label'] },
      title: { color: c['text-muted'] },
      detail: { color: c.text },
      splitLine: { lineStyle: { color: c['text-subtle'] } },
      axisTick: { lineStyle: { color: c['text-subtle'] } },
    },
    graph: {
      lineStyle: { color: c['text-subtle'] },
      label: { color: c.text },
      edgeLabel: { color: c['text-muted'] },
    },
    geo: {
      itemStyle: { areaColor: c.fill, borderColor: c.border },
      label: { color: c.text },
      emphasis: { itemStyle: { areaColor: c.hover }, label: { color: c.background } },
    },
    map: {
      itemStyle: { areaColor: c.fill, borderColor: c.border },
      label: { color: c.text },
      emphasis: { itemStyle: { areaColor: c.hover }, label: { color: c['text-strong'] } },
    },
    visualMap: { textStyle: { color: c['text-muted'] } },
    dataZoom: {
      textStyle: { color: c['text-muted'] },
      borderColor: c.border,
      fillerColor: 'rgba(127,127,127,0.12)',
      handleStyle: { color: c.surface, borderColor: c.border },
      dataBackground: { lineStyle: { color: c['text-subtle'] }, areaStyle: { color: c.fill } },
    },
    timeline: {
      lineStyle: { color: c.border },
      label: { color: c['text-muted'] },
      itemStyle: { color: c.accent },
      controlStyle: { color: c['text-muted'], borderColor: c['text-muted'] },
      checkpointStyle: { color: c.accent },
    },
    toolbox: { iconStyle: { borderColor: c['text-muted'] } },
    candlestick: {
      itemStyle: { color: c.positive, color0: c.negative, borderColor: c.positive, borderColor0: c.negative },
    },
    loading: { color: c.accent, textColor: c.text, maskColor: 'rgba(127,127,127,0.08)' },
  };
}

// ---------------------------------------------------------------------------------------------------------------
// Locales and maps (ECharts globals: registered once per page).
// ---------------------------------------------------------------------------------------------------------------

const locales = new Map([
  ['ar', 'AR'], ['cs', 'CS'], ['de', 'DE'], ['el', 'EL'], ['en', 'EN'], ['es', 'ES'], ['fa', 'FA'], ['fi', 'FI'],
  ['fr', 'FR'], ['hu', 'HU'], ['it', 'IT'], ['ja', 'JA'], ['ko', 'KO'], ['lv', 'LV'], ['nb', 'nb-NO'], ['no', 'nb-NO'],
  ['nl', 'NL'], ['pl', 'PL'], ['pt', 'PT-br'], ['ro', 'RO'], ['ru', 'RU'], ['si', 'SI'], ['sv', 'SV'], ['th', 'TH'],
  ['tr', 'TR'], ['uk', 'UK'], ['vi', 'VI'], ['zh', 'ZH'],
]);
const loadedLocales = new Map([['EN', Promise.resolve('EN')], ['ZH', Promise.resolve('ZH')]]);

function loadLocale(culture) {
  const code = locales.get(String(culture || '').toLowerCase().split('-')[0]);
  if (!code) {
    return Promise.resolve('EN');
  }
  if (!loadedLocales.has(code)) {
    loadedLocales.set(code, import(`./vendor/echarts/i18n/lang${code}.js`)
      .then(module => {
        echarts.registerLocale(code, module.default);
        return code;
      })
      .catch(() => 'EN'));
  }
  return loadedLocales.get(code);
}

const maps = new Map();

/** Registers a GeoJSON map (text or same-origin URL). Idempotent by name. */
export function registerMap(name, geoJson, url) {
  if (!maps.has(name)) {
    const source = geoJson
      ? Promise.resolve(JSON.parse(geoJson))
      : fetch(url, { credentials: 'same-origin' }).then(r => {
        if (!r.ok) {
          throw new Error(`Could not load the map "${name}" (${r.status}).`);
        }
        return r.json();
      });
    maps.set(name, source.then(json => {
      echarts.registerMap(name, json);
      return name;
    }).catch(error => {
      maps.delete(name);
      throw error;
    }));
  }
  return maps.get(name);
}

// ---------------------------------------------------------------------------------------------------------------
// Events to .NET.
// ---------------------------------------------------------------------------------------------------------------

const eventFields = [
  'componentType', 'componentSubType', 'componentIndex', 'seriesType', 'seriesIndex', 'seriesId', 'seriesName', 'name',
  'dataIndex', 'dataType', 'data', 'value', 'color',
];

function toJson(value) {
  const seen = new WeakSet();
  return JSON.stringify(value, (key, item) => {
    if (typeof item === 'function' || key === 'event' || key === '$vars' || item instanceof Node) {
      return undefined;
    }
    if (item !== null && typeof item === 'object') {
      if (seen.has(item)) {
        return undefined;
      }
      seen.add(item);
    }
    return item;
  });
}

function eventPayload(name, params) {
  if (params && typeof params === 'object' && 'componentType' in params) {
    const payload = {};
    for (const field of eventFields) {
      if (params[field] !== undefined) {
        payload[field] = params[field];
      }
    }
    return toJson(payload);
  }
  return toJson(params ?? {});
}

// ---------------------------------------------------------------------------------------------------------------
// Instance.
// ---------------------------------------------------------------------------------------------------------------

const charts = new Set();
let themeObserver = null;

function watchTheme() {
  if (themeObserver) {
    return;
  }
  themeObserver = new MutationObserver(() => charts.forEach(chart => chart.refreshTheme()));
  themeObserver.observe(document.documentElement, { attributes: true, attributeFilter: ['data-bs-theme', 'data-p4b-palette', 'data-p4b-typography'] });
}

function unwatchTheme() {
  if (charts.size === 0 && themeObserver) {
    themeObserver.disconnect();
    themeObserver = null;
  }
}

class Chart {
  constructor(host, dotnet, config) {
    this.host = host;
    this.dotnet = dotnet;
    this.config = config;
    this.state = null;
    this.chart = null;
    this.disposed = false;
    this.listeners = new Map();
    this.pendingTheme = 0;
    this.resizeFrame = 0;
  }

  async init() {
    const locale = await loadLocale(this.config.locale);
    await Promise.all((this.config.maps ?? []).map(m => registerMap(m.name, m.geoJson, m.url)));
    if (this.disposed) {
      return;
    }

    this.chart = echarts.init(this.host, this.config.theme ? buildTheme() : null, {
      renderer: this.config.renderer || 'canvas',
      locale,
    });
    this.applyEvents(this.config.events);
    this.setOption(this.config.options || '{}', true, false, null);
    this.setLoading(this.config.loading, this.config.loadingText);

    this.resizeObserver = new ResizeObserver(() => {
      cancelAnimationFrame(this.resizeFrame);
      this.resizeFrame = requestAnimationFrame(() => this.resize());
    });
    this.resizeObserver.observe(this.host);

    charts.add(this);
    if (this.config.theme) {
      watchTheme();
    }
  }

  setOption(json, notMerge, lazyUpdate, replaceMerge) {
    if (!this.chart) {
      return;
    }
    let raw = typeof json === 'string' ? JSON.parse(json) : json;
    if (this.config.aria && (notMerge || !this.state) && raw.aria === undefined) {
      // Accessible description generated by ECharts (EChart.AutoDescription): kept even if the options are replaced.
      raw = { ...raw, aria: { enabled: true } };
    }
    this.state = accumulate(this.state, raw, notMerge, replaceMerge);
    const options = { notMerge: !!notMerge, lazyUpdate: !!lazyUpdate };
    if (replaceMerge && replaceMerge.length > 0) {
      options.replaceMerge = replaceMerge;
    }
    this.chart.setOption(resolveDeep(raw), options);
  }

  // Recalculates the theme and the `var(--…)` colors of the options. It is batched in one frame: ThemeState notifies
  // from .NET and the MutationObserver sees the attribute of <html>; whatever arrives before the attribute changes is repeated.
  refreshTheme() {
    if (!this.chart || !this.config.theme || this.disposed) {
      return;
    }
    cancelAnimationFrame(this.pendingTheme);
    this.pendingTheme = requestAnimationFrame(() => {
      if (!this.chart || this.disposed) {
        return;
      }
      this.chart.setTheme(buildTheme());
      if (this.state) {
        this.chart.setOption(resolveDeep(this.state), { notMerge: false });
      }
    });
  }

  resize() {
    if (this.chart && !this.disposed) {
      this.chart.resize();
    }
  }

  setLoading(loading, text) {
    if (!this.chart) {
      return;
    }
    if (loading) {
      this.chart.showLoading('default', { text: text ?? '' });
    } else {
      this.chart.hideLoading();
    }
  }

  dispatchAction(json) {
    if (this.chart) {
      this.chart.dispatchAction(typeof json === 'string' ? JSON.parse(json) : json);
    }
  }

  clear() {
    if (this.chart) {
      this.chart.clear();
      this.state = null;
    }
  }

  applyEvents(names) {
    const wanted = new Set(names ?? []);
    for (const [name, handler] of this.listeners) {
      if (!wanted.has(name)) {
        this.chart.off(name, handler);
        this.listeners.delete(name);
      }
    }
    for (const name of wanted) {
      if (!this.listeners.has(name)) {
        const handler = params => {
          if (!this.disposed) {
            this.dotnet.invokeMethodAsync('OnChartEvent', name, eventPayload(name, params)).catch(() => { });
          }
        };
        this.chart.on(name, handler);
        this.listeners.set(name, handler);
      }
    }
  }

  dispose() {
    this.disposed = true;
    cancelAnimationFrame(this.pendingTheme);
    cancelAnimationFrame(this.resizeFrame);
    this.resizeObserver?.disconnect();
    charts.delete(this);
    unwatchTheme();
    if (this.chart) {
      this.chart.dispose();
      this.chart = null;
    }
    this.state = null;
  }
}

/**
 * Creates the chart in `host` and returns the object that .NET handles (IJSObjectReference).
 * @param {HTMLElement} host Empty element that Blazor leaves for ECharts.
 * @param {any} dotnet DotNetObjectReference with OnChartEvent(name, json).
 * @param {{options?: string, theme: boolean, renderer?: string, locale?: string, events?: string[],
 *          maps?: {name: string, url?: string, geoJson?: string}[], loading?: boolean, loadingText?: string}} config
 */
export async function create(host, dotnet, config) {
  const chart = new Chart(host, dotnet, config ?? {});
  try {
    await chart.init();
  } catch (error) {
    // .NET receives a JSException and leaves the container empty: leave a trace in the console.
    console.error('Phydelta.Ph4Blazor.Charts: the chart could not be created.', error);
    chart.dispose();
    throw error;
  }
  return {
    setOption: (json, notMerge, lazyUpdate, replaceMerge) => chart.setOption(json, notMerge, lazyUpdate, replaceMerge),
    refreshTheme: () => chart.refreshTheme(),
    resize: () => chart.resize(),
    setLoading: (loading, text) => chart.setLoading(loading, text),
    setEvents: names => chart.chart && chart.applyEvents(names),
    dispatchAction: json => chart.dispatchAction(json),
    clear: () => chart.clear(),
    registerMap: (name, geoJson, url) => registerMap(name, geoJson, url).then(() => true),
    dispose: () => chart.dispose(),
  };
}
