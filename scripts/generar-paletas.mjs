#!/usr/bin/env node
// Generates the palettes of Phydelta.Ph4Blazor.Themes.Bootstrap and the layer that applies them (issue #14, ADR-023).
//
//   node scripts/generar-paletas.mjs
//
// What it writes in src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/:
//   - palettes/<name>.css: only --p4b-theme-* tokens, for light and dark. From the few colors of PALETAS it computes the
//     tones, the -rgb triplets (CSS cannot derive them from a color) and the text that contrasts with each color.
//   - ph4blazor-variants.css: maps the tokens to the --bs-* variables and to the colors that Bootstrap compiles into its
//     component rules. The fallbacks come from bootstrap.css, so run it again after updating Bootstrap.
//
// The result is versioned: review the diff and run the tests, which check the contrast and that no compiled color is
// left out.

import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const css = join(resolve(dirname(fileURLToPath(import.meta.url)), '..'), 'src', 'Phydelta.Ph4Blazor.Themes.Bootstrap', 'wwwroot', 'css');

const ESTADOS = ['primary', 'secondary', 'success', 'info', 'warning', 'danger'];
const COLORES = [...ESTADOS, 'light', 'dark'];

// In dark mode the colors are lighter and take dark text, so that they are also readable as text on the background.
const PALETAS = {
  amethyst: {
    description: 'violet on cool neutrals',
    light: {
      primary: '#6d28d9', secondary: '#52525b', success: '#15803d', info: '#0369a1', warning: '#a16207', danger: '#be123c',
      light: '#f1f0f6', dark: '#27242f',
      bg: '#ffffff', color: '#27242f', emphasis: '#0f0d14', bg2: '#e9e7f1', bg3: '#f6f5fa', border: '#d9d6e4',
    },
    dark: {
      primary: '#a78bfa', secondary: '#a5a1b2', success: '#4ade80', info: '#38bdf8', warning: '#facc15', danger: '#fb7185',
      light: '#f1f0f6', dark: '#27242f',
      bg: '#17151f', color: '#dedce6', emphasis: '#ffffff', bg2: '#2e2a3b', bg3: '#221f2d', border: '#453f57',
    },
  },
  terracotta: {
    description: 'burnt orange on warm neutrals',
    light: {
      primary: '#9a3412', secondary: '#57534e', success: '#3f6212', info: '#155e75', warning: '#a16207', danger: '#be123c',
      light: '#f3eee6', dark: '#292524',
      bg: '#fdfbf7', color: '#292524', emphasis: '#0c0a09', bg2: '#ebe5dc', bg3: '#f5f0e8', border: '#dcd3c7',
    },
    dark: {
      primary: '#fb923c', secondary: '#a8a29e', success: '#a3e635', info: '#67e8f9', warning: '#fde047', danger: '#fda4af',
      light: '#f3eee6', dark: '#292524',
      bg: '#1c1917', color: '#e7e2dc', emphasis: '#ffffff', bg2: '#37312c', bg3: '#292420', border: '#50473f',
    },
  },
};

// ---------------------------------------------------------------------------------------------------------------
// Colors.
// ---------------------------------------------------------------------------------------------------------------

const rgb = hex => [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16));
const triplete = hex => rgb(hex).join(', ');
/** `weight` of `a` (0–1) and the rest of `b`. */
const mezcla = (a, b, weight) =>
  '#' + rgb(a).map((x, i) => Math.round(x * weight + rgb(b)[i] * (1 - weight)).toString(16).padStart(2, '0')).join('');
const luminancia = hex => {
  const [r, g, b] = rgb(hex).map(v => (v / 255 <= 0.04045 ? v / 255 / 12.92 : ((v / 255 + 0.055) / 1.055) ** 2.4));
  return 0.2126 * r + 0.7152 * g + 0.0722 * b;
};
const contraste = (a, b) => {
  const [x, y] = [luminancia(a), luminancia(b)].sort((m, n) => n - m);
  return (x + 0.05) / (y + 0.05);
};
const textoSobre = hex => (contraste(hex, '#ffffff') >= 4.5 ? '#ffffff' : '#000000');
const svg = contenido =>
  `url("data:image/svg+xml,${contenido.replaceAll('"', "'").replaceAll('#', '%23').replaceAll('<', '%3c').replaceAll('>', '%3e')}")`;

const imagenes = (trazo, icono) => ({
  'check-image': svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20"><path fill="none" stroke="${trazo}" stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="m6 10 3 3 6-6"/></svg>`),
  'radio-image': svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="-4 -4 8 8"><circle r="2" fill="${trazo}"/></svg>`),
  'indeterminate-image': svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20"><path fill="none" stroke="${trazo}" stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M6 10h8"/></svg>`),
  'switch-image': svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="-4 -4 8 8"><circle r="3" fill="${trazo}"/></svg>`),
  'accordion-image': svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 16 16" fill="none" stroke="${icono}" stroke-linecap="round" stroke-linejoin="round"><path d="m2 5 6 6 6-6"/></svg>`),
});

function tokens(p, dark) {
  const t = {};
  for (const c of COLORES) {
    const base = p[c];
    const texto = textoSobre(base);
    const fondo = texto === '#ffffff' ? '#000000' : '#ffffff';
    t[c] = base;
    t[`${c}-rgb`] = triplete(base);
    t[`${c}-contrast`] = texto;
    // Away from the text color, so that the contrast grows on hover. Light has no room to get lighter.
    t[`${c}-hover`] = mezcla(base, c === 'light' ? '#000000' : fondo, c === 'light' ? 0.92 : 0.85);
    t[`${c}-active`] = mezcla(base, c === 'light' ? '#000000' : fondo, c === 'light' ? 0.86 : 0.75);
  }
  for (const c of ESTADOS) {
    t[`${c}-text-emphasis`] = mezcla(p[c], dark ? '#ffffff' : '#000000', dark ? 0.7 : 0.6);
    t[`${c}-bg-subtle`] = mezcla(p[c], p.bg, dark ? 0.18 : 0.14);
    t[`${c}-border-subtle`] = mezcla(p[c], p.bg, dark ? 0.45 : 0.38);
  }
  t['light-text-emphasis'] = dark ? p.emphasis : p.secondary;
  t['light-bg-subtle'] = dark ? p.bg2 : p.bg3;
  t['light-border-subtle'] = p.border;
  t['dark-text-emphasis'] = dark ? p.color : p.secondary;
  t['dark-bg-subtle'] = dark ? mezcla(p.bg, '#000000', 0.8) : mezcla(p.border, '#000000', 0.97);
  t['dark-border-subtle'] = dark ? p.border : mezcla(p.border, '#000000', 0.85);

  const par = (nombre, valor) => { t[nombre] = valor; t[`${nombre}-rgb`] = triplete(valor); };
  par('body-color', p.color);
  par('body-bg', p.bg);
  par('emphasis-color', p.emphasis);
  t['secondary-color'] = `rgba(${triplete(p.color)}, 0.75)`;
  t['secondary-color-rgb'] = triplete(p.color);
  par('secondary-bg', p.bg2);
  t['tertiary-color'] = `rgba(${triplete(p.color)}, 0.5)`;
  t['tertiary-color-rgb'] = triplete(p.color);
  par('tertiary-bg', p.bg3);
  par('link-color', p.primary);
  par('link-hover-color', t['primary-hover']);
  t['code-color'] = p.danger;
  t['highlight-color'] = p.color;
  t['highlight-bg'] = t['warning-bg-subtle'];
  t['border-color'] = p.border;
  t['border-color-translucent'] = `rgba(${triplete(p.emphasis)}, 0.16)`;
  t['focus-ring-color'] = `rgba(${triplete(p.primary)}, 0.25)`;
  t['focus-border-color'] = mezcla(p.primary, p.bg, 0.5);
  t['form-valid-color'] = t['form-valid-border-color'] = p.success;
  t['form-invalid-color'] = t['form-invalid-border-color'] = p.danger;
  return { ...t, ...imagenes(textoSobre(p.primary), t['primary-text-emphasis']) };
}

const declaraciones = pares => pares.map(([k, v]) => `  ${k}: ${v};`).join('\n');
const deTokens = t => declaraciones(Object.entries(t).map(([k, v]) => [`--p4b-theme-${k}`, v]));

mkdirSync(join(css, 'palettes'), { recursive: true });
for (const [nombre, p] of Object.entries(PALETAS)) {
  // :where keeps the specificity of a single attribute, that of Bootstrap's own [data-bs-theme].
  const yo = `[data-p4b-palette="${nombre}"]`;
  writeFileSync(join(css, 'palettes', `${nombre}.css`), `/*!
 * Ph4Blazor · palette "${nombre}": ${p.description}. MIT license (Ph4Blazor's).
 * Generated by scripts/generar-paletas.mjs: do not edit by hand.
 */
${yo},
:where(${yo}) [data-bs-theme="light"] {
${deTokens(tokens(p.light, false))}
}

:where(${yo})[data-bs-theme="dark"],
:where(${yo}) [data-bs-theme="dark"] {
${deTokens(tokens(p.dark, true))}
}
`);
}

// ---------------------------------------------------------------------------------------------------------------
// Layer: tokens → Bootstrap.
// ---------------------------------------------------------------------------------------------------------------

const bootstrap = readFileSync(join(css, 'bootstrap.css'), 'utf8');
function variables(selector) {
  const inicio = bootstrap.indexOf(selector);
  if (inicio < 0) throw new Error(`bootstrap.css does not have "${selector}"`);
  const cuerpo = bootstrap.slice(bootstrap.indexOf('{', inicio) + 1, bootstrap.indexOf('}', inicio));
  return Object.fromEntries([...cuerpo.matchAll(/--bs-([\w-]+):\s*([^;]+);/g)].map(m => [m[1], m[2].trim()]));
}
const claro = variables(':root,\n[data-bs-theme=light] {');
const oscuro = { ...claro, ...variables('\n[data-bs-theme=dark] {') };

const mapeados = Object.keys(tokens(PALETAS.amethyst.light, false)).filter(k => k in claro);
const mapa = valores => declaraciones(mapeados.map(k => [`--bs-${k}`, `var(--p4b-theme-${k}, ${valores[k]})`]));

const CON_TEXTO_NEGRO = new Set(['info', 'warning', 'light']); // What Bootstrap 5.3 uses.
const P = ':where([data-p4b-palette])';
// Same specificity as Bootstrap's [data-bs-theme=dark] rules, which would win otherwise.
const D = '[data-bs-theme="dark"]:where([data-p4b-palette], [data-p4b-palette] *)';
const v = (token, fallback) => `var(--p4b-theme-${token}, ${fallback})`;
const color = c => `var(--bs-${c})`;
const texto = c => v(`${c}-contrast`, CON_TEXTO_NEGRO.has(c) ? '#000' : '#fff');
const tono = (c, estado) =>
  v(`${c}-${estado}`, `color-mix(in srgb, ${color(c)} ${estado === 'hover' ? 85 : 80}%, ${(CON_TEXTO_NEGRO.has(c) && c !== 'light') || c === 'dark' ? '#fff' : '#000'})`);
const regla = (selector, pares, prefijo = P) =>
  `${selector.split(', ').map(s => `${prefijo} ${s}`).join(',\n')} {\n${declaraciones(pares)}\n}\n`;
const btn = pares => pares.map(([k, x]) => [`--bs-btn-${k}`, x]);
const anillo = '0 0 0 0.25rem var(--bs-focus-ring-color)';
const porDefecto = imagenes('#fff', '#052c65');

let reglas = '';
for (const c of COLORES) {
  reglas += regla(`.btn-${c}`, btn([
    ['color', texto(c)], ['bg', color(c)], ['border-color', color(c)],
    ['hover-color', texto(c)], ['hover-bg', tono(c, 'hover')], ['hover-border-color', tono(c, 'active')],
    ['focus-shadow-rgb', `var(--bs-${c}-rgb)`],
    ['active-color', texto(c)], ['active-bg', tono(c, 'active')], ['active-border-color', tono(c, 'active')],
    ['disabled-color', texto(c)], ['disabled-bg', color(c)], ['disabled-border-color', color(c)],
  ]));
  reglas += regla(`.btn-outline-${c}`, btn([
    ['color', color(c)], ['border-color', color(c)],
    ['hover-color', texto(c)], ['hover-bg', color(c)], ['hover-border-color', color(c)],
    ['focus-shadow-rgb', `var(--bs-${c}-rgb)`],
    ['active-color', texto(c)], ['active-bg', color(c)], ['active-border-color', color(c)],
    ['disabled-color', color(c)], ['disabled-border-color', color(c)],
  ]));
  reglas += regla(`.text-bg-${c}`, [['color', `${texto(c)} !important`]]);
  const deEstado = ESTADOS.includes(c);
  const fondo = deEstado ? `var(--bs-${c}-bg-subtle)` : color(c);
  const letra = deEstado ? 'var(--bs-emphasis-color)' : texto(c);
  const capa = n => `color-mix(in srgb, ${fondo} ${n}%, ${letra})`;
  reglas += regla(`.table-${c}`, [
    ['--bs-table-color', letra], ['--bs-table-bg', fondo],
    ['--bs-table-border-color', deEstado ? `var(--bs-${c}-border-subtle)` : capa(80)],
    ['--bs-table-striped-bg', capa(95)], ['--bs-table-striped-color', letra],
    ['--bs-table-active-bg', capa(90)], ['--bs-table-active-color', letra],
    ['--bs-table-hover-bg', capa(92.5)], ['--bs-table-hover-color', letra],
  ]);
  if (deEstado) {
    // With link-opacity-* and link-underline-opacity-*, like Bootstrap's RGBA(…).
    const enlace = opacidad => `color-mix(in srgb, ${tono(c, 'hover')} calc(var(--bs-${opacidad}, 1) * 100%), transparent) !important`;
    reglas += regla(`.link-${c}:hover, .link-${c}:focus`, [
      ['color', enlace('link-opacity')],
      ['-webkit-text-decoration-color', enlace('link-underline-opacity')], ['text-decoration-color', enlace('link-underline-opacity')],
    ]);
  }
}

const primario = color('primary');
const sobrePrimario = texto('primary');
const bordeDeFoco = v('focus-border-color', '#86b7fe');
reglas += [
  regla('.btn-link', btn([['focus-shadow-rgb', 'var(--bs-link-color-rgb)'], ['disabled-color', 'var(--bs-secondary-color)']])),
  regla('.form-control:focus, .form-select:focus, .form-check-input:focus', [['border-color', bordeDeFoco], ['box-shadow', anillo]]),
  regla('.form-check-input:checked, .form-check-input[type="checkbox"]:indeterminate', [['background-color', primario], ['border-color', primario]]),
  regla('.form-check-input:checked[type="checkbox"]', [['--bs-form-check-bg-image', v('check-image', porDefecto['check-image'])]]),
  regla('.form-check-input:checked[type="radio"]', [['--bs-form-check-bg-image', v('radio-image', porDefecto['radio-image'])]]),
  regla('.form-check-input[type="checkbox"]:indeterminate', [['--bs-form-check-bg-image', v('indeterminate-image', porDefecto['indeterminate-image'])]]),
  // Neutral knob while it is off; the :not() keeps the one of the checked state.
  regla('.form-switch .form-check-input:focus:not(:checked)', [['--bs-form-switch-bg', svg('<svg xmlns="http://www.w3.org/2000/svg" viewBox="-4 -4 8 8"><circle r="3" fill="#888"/></svg>')]]),
  regla('.form-switch .form-check-input:checked', [['--bs-form-switch-bg', v('switch-image', porDefecto['switch-image'])]]),
  // One rule per engine: an unknown pseudo-element would discard the whole list.
  ...['-webkit-slider-thumb', '-moz-range-thumb'].flatMap(t => [
    regla(`.form-range::${t}`, [['background-color', primario]]),
    regla(`.form-range::${t}:active`, [['background-color', bordeDeFoco]]),
    regla(`.form-range:focus::${t}`, [['box-shadow', `0 0 0 1px var(--bs-body-bg), ${anillo}`]]),
  ]),
  regla('.form-floating > :disabled ~ label, .form-floating > .form-control:disabled ~ label, .blockquote-footer', [['color', 'var(--bs-secondary-color)']]),
  regla('.dropdown-menu:where(:not(.dropdown-menu-dark))', [
    ['--bs-dropdown-link-active-bg', primario], ['--bs-dropdown-link-active-color', sobrePrimario], ['--bs-dropdown-header-color', 'var(--bs-secondary-color)'],
  ]),
  regla('.nav-link:focus-visible', [['box-shadow', anillo]]),
  regla('.nav-pills', [['--bs-nav-pills-link-active-bg', primario], ['--bs-nav-pills-link-active-color', sobrePrimario]]),
  regla('.accordion', [
    ['--bs-accordion-btn-active-icon', v('accordion-image', porDefecto['accordion-image'])], ['--bs-accordion-btn-focus-box-shadow', anillo],
  ]),
  regla('.accordion-button::after', [
    ['--bs-accordion-btn-icon', v('accordion-image', imagenes('#fff', '#6ea8fe')['accordion-image'])],
    ['--bs-accordion-btn-active-icon', v('accordion-image', imagenes('#fff', '#6ea8fe')['accordion-image'])],
  ], D),
  regla('.pagination', [
    ['--bs-pagination-focus-box-shadow', anillo], ['--bs-pagination-active-bg', primario],
    ['--bs-pagination-active-border-color', primario], ['--bs-pagination-active-color', sobrePrimario],
  ]),
  regla('.progress, .progress-stacked', [['--bs-progress-bar-bg', primario], ['--bs-progress-bar-color', sobrePrimario]]),
  regla('.list-group', [
    ['--bs-list-group-active-bg', primario], ['--bs-list-group-active-border-color', primario], ['--bs-list-group-active-color', sobrePrimario],
  ]),
  regla('.btn-close', [['--bs-btn-close-focus-shadow', anillo]]),
].join('');

writeFileSync(join(css, 'ph4blazor-variants.css'), `/*!
 * Ph4Blazor · ph4blazor-variants.css
 * Applies the palettes and typographies (--p4b-theme-* tokens) to Bootstrap 5.3. MIT license (Ph4Blazor's).
 * Generated by scripts/generar-paletas.mjs: do not edit by hand.
 */

/*
 * - Nothing here applies without data-p4b-palette or data-p4b-typography on an ancestor.
 * - Every token has Bootstrap's value as the fallback: a palette may define only some.
 * - :where() does not add specificity: the application's --bs-* and rules, linked later, still win.
 * - It goes after ph4blazor-compat.css.
 */

/* Palette: variables */
[data-p4b-palette],
:where([data-p4b-palette]) [data-bs-theme="light"] {
${mapa(claro)}
}

:where([data-p4b-palette])[data-bs-theme="dark"],
:where([data-p4b-palette]) [data-bs-theme="dark"] {
${mapa(oscuro)}
}

/* Palette: colors that Bootstrap compiles into the component rules */
${reglas}
/* Typography */
[data-p4b-typography] {
${declaraciones(['body-font-family', 'body-font-weight', 'body-line-height', 'font-monospace']
  .map(k => [`--bs-${k}`, `var(--p4b-theme-${k}, ${claro[k]})`]))}
  /* Tooltips and popovers use this one. */
  --bs-font-sans-serif: var(--p4b-theme-font-sans-serif, var(--p4b-theme-body-font-family, ${claro['font-sans-serif']}));
}

${['h1', 'h2', 'h3', 'h4', 'h5', 'h6'].flatMap(h => [h, `.${h}`]).map(h => `:where([data-p4b-typography]) ${h}`).join(',\n')} {
  font-family: var(--p4b-theme-heading-font-family, inherit);
  letter-spacing: var(--p4b-theme-heading-letter-spacing, normal);
  font-weight: var(--p4b-theme-heading-font-weight, 500);
  line-height: var(--p4b-theme-heading-line-height, 1.2);
}
`);
console.log(`Palettes: ${Object.keys(PALETAS).join(', ')}. Tokens mapped to --bs-*: ${mapeados.length}.`);
