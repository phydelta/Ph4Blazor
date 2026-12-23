// Compiles the SCSS of the Phoenix theme (Styles/) to wwwroot/css. It is invoked by the PhoenixCompilarScss target of
// Phydelta.Ph4Blazor.Themes.Phoenix.Scss.targets; it can also be run by hand: `npm run build`.
//
// Entry stylesheet: Styles/phoenix.scss. Dart Sass + autoprefixer, RTL version with rtlcss and minified version of
// both. Each CSS carries its sourcemap (.map) with the SCSS embedded.
//
// Shared compatibility layer (#119): `@import 'ph4blazor-compat'` includes the stylesheet
// ph4blazor-compat.css of the Bootstrap theme (the same source for both themes), changing its --bs-* variables to
// --phoenix-* (the prefix with which Bootstrap is compiled here). It goes between /*rtl:begin:ignore*/ and
// /*rtl:end:ignore*/: it uses logical properties and already brings its [dir="rtl"] rules, so rtlcss must not touch it.
//
//   <nombre>.css  <nombre>.min.css  <nombre>.rtl.css  <nombre>.rtl.min.css  (+ .map)
//
// The RTL is generated from the expanded stylesheet and then minified (rtlcss does not understand the directives
// /*rtl:...*/ of Bootstrap in Sass's compressed output). Minification is done by Sass itself
// (CSS syntax, compressed style) and its sourcemap is chained back to the SCSS.
//
// Console output: warnings are written with the prefix "notice:" (never "warning:") so that MSBuild
// does not turn them into warnings (the build has TreatWarningsAsErrors). If it fails, it exits with code 1.

import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, relative, resolve, sep } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import * as sass from 'sass';
import postcss from 'postcss';
import autoprefixer from 'autoprefixer';
import rtlcss from 'rtlcss';
import { SourceMapConsumer, SourceMapGenerator } from 'source-map-js';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const estilos = join(raiz, 'Styles');
const salida = resolve(raiz, process.argv[2] ?? join('wwwroot', 'css'));
const nodeModules = join(raiz, 'node_modules');

const entradas = ['phoenix'];

// Stylesheet of the compatibility layer of the Bootstrap theme (MIT, ours).
const hojaCompat = resolve(raiz, '..', 'Phydelta.Ph4Blazor.Themes.Bootstrap', 'wwwroot', 'css', 'ph4blazor-compat.css');

const importadorCompat = {
  canonicalize(url) {
    return url === 'ph4blazor-compat' ? new URL(pathToFileURL(hojaCompat)) : null;
  },
  load() {
    return { contents: compatDelTema(), syntax: 'css' };
  }
};

function compatDelTema() {
  const css = readFileSync(hojaCompat, 'utf8')
    .replace(/^\/\*![\s\S]*?\*\/\s*/, '') // the /*! … */ header is the Bootstrap theme's one
    .replaceAll('--bs-', '--phoenix-');
  return `/*rtl:begin:ignore*/\n${css}\n/*rtl:end:ignore*/\n`;
}

// Already transformed copy for the package (scss/ph4blazor-compat.css): whoever recompiles the theme with their variables
// uses the scss/ folder as load path and `@import 'ph4blazor-compat'` finds it without this script.
const compatDelPaquete = join(raiz, 'obj', 'scss', 'ph4blazor-compat.css');

// Dart Sass deprecation warnings for using @import and the global functions, as Bootstrap 5.3 does. They are silenced
// explicitly: there will be no migration to @use until Bootstrap does it. Bootstrap's own (node_modules) ones
// are silenced by quietDeps.
// The color functions removed in Dart Sass 2 that Bootstrap still calls are defined in Styles/_compat-sass-2.scss.
const deprecacionesSilenciadas = ['import', 'global-builtin', 'if-function'];

const avisos = [];
const logger = {
  warn(mensaje, { deprecation, span }) {
    const donde = span?.url ? ` (${rutaLegible(fileURLToPath(span.url))}:${span.start.line + 1})` : '';
    avisos.push(`notice: sass${deprecation ? ' (deprecation)' : ''}${donde}: ${mensaje.split('\n')[0]}`);
  },
  debug(mensaje) {
    console.log(`sass: ${mensaje}`);
  }
};

function rutaLegible(ruta) {
  return relative(raiz, ruta).split(sep).join('/');
}

// Sourcemap sources relative to the output folder (no absolute paths: reproducible build).
function fuentesRelativas(mapa) {
  mapa.sources = mapa.sources.map(fuente =>
    fuente.startsWith('file:') ? relative(salida, fileURLToPath(fuente)).split(sep).join('/') : fuente
  );
  return mapa;
}

function compilarScss(entrada) {
  const resultado = sass.compile(join(estilos, `${entrada}.scss`), {
    style: 'expanded',
    loadPaths: [nodeModules],
    importers: [importadorCompat],
    sourceMap: true,
    sourceMapIncludeSources: true,
    silenceDeprecations: deprecacionesSilenciadas,
    quietDeps: true,
    logger
  });
  return { css: resultado.css, mapa: fuentesRelativas(resultado.sourceMap) };
}

// Passes the stylesheet through PostCSS plugins, keeping the sourcemap back to the SCSS.
async function postProcesar(css, mapaPrevio, plugins, fichero) {
  const resultado = await postcss(plugins).process(css, {
    from: join(salida, `${fichero}.entrada`),
    to: join(salida, fichero),
    map: { prev: mapaPrevio, inline: false, annotation: false, sourcesContent: true }
  });
  for (const aviso of resultado.warnings()) {
    avisos.push(`notice: ${aviso.plugin ?? 'postcss'} (${fichero}): ${aviso.text}`);
  }
  // What the plugins generate (prefixes) points to PostCSS's own input: its
  // content is not embedded (it would be the whole stylesheet again inside the .map).
  const mapa = resultado.map.toJSON();
  mapa.sourcesContent = mapa.sources.map((fuente, i) =>
    fuente.endsWith('.entrada') ? null : (mapa.sourcesContent?.[i] ?? null)
  );
  return { css: resultado.css, mapa };
}

// Minifies with Sass (plain CSS, compressed style) and composes the sourcemap: min → expanded → SCSS.
function minificar(css, mapaPrevio, ficheroExpandido) {
  const url = pathToFileURL(join(salida, ficheroExpandido));
  const resultado = sass.compileString(css, { syntax: 'css', style: 'compressed', url, sourceMap: true, logger });
  const generador = SourceMapGenerator.fromSourceMap(new SourceMapConsumer(resultado.sourceMap));
  generador.applySourceMap(new SourceMapConsumer(mapaPrevio), url.href);
  return { css: resultado.css, mapa: generador.toJSON() };
}

function escribir(fichero, { css, mapa }) {
  mapa.file = fichero;
  writeFileSync(join(salida, fichero), `${css}\n/*# sourceMappingURL=${fichero}.map */\n`);
  writeFileSync(join(salida, `${fichero}.map`), JSON.stringify(mapa));
  console.log(`  ${rutaLegible(join(salida, fichero))} (${(Buffer.byteLength(css) / 1024).toFixed(0)} KB)`);
}

async function main() {
  mkdirSync(salida, { recursive: true });
  mkdirSync(dirname(compatDelPaquete), { recursive: true });
  writeFileSync(compatDelPaquete, compatDelTema());
  const inicio = Date.now();
  console.log(`Ph4Blazor: compiling SCSS (Dart Sass ${sass.info.split('\t')[1]}) to ${rutaLegible(salida)}`);

  for (const entrada of entradas) {
    const scss = compilarScss(entrada);

    const ltr = await postProcesar(scss.css, scss.mapa, [autoprefixer({ cascade: false })], `${entrada}.css`);
    escribir(`${entrada}.css`, ltr);
    escribir(`${entrada}.min.css`, minificar(ltr.css, ltr.mapa, `${entrada}.css`));

    const rtl = await postProcesar(ltr.css, ltr.mapa, [rtlcss()], `${entrada}.rtl.css`);
    escribir(`${entrada}.rtl.css`, rtl);
    escribir(`${entrada}.rtl.min.css`, minificar(rtl.css, rtl.mapa, `${entrada}.rtl.css`));
  }

  for (const aviso of avisos) {
    console.log(aviso);
  }
  console.log(`Ph4Blazor: SCSS compiled in ${((Date.now() - inicio) / 1000).toFixed(1)} s.`);
}

main().catch(error => {
  // Sass message with file and line. Without "error:" at the start: MSBuild already reports the exit code.
  console.error(`Ph4Blazor: SCSS compilation failed.\n${error.message ?? error}`);
  process.exit(1);
});
