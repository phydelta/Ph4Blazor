#!/usr/bin/env node
// Updates the copy of FullCalendar 6 served by Phydelta.Ph4Blazor.Integrations.Calendar (issue #36). See
// src/Phydelta.Ph4Blazor.Integrations.Calendar/THIRD-PARTY-NOTICES.md and its README.
//
//   node scripts/actualizar-fullcalendar.mjs                  # the version pinned in VERSION_POR_DEFECTO
//   node scripts/actualizar-fullcalendar.mjs --version 6.1.22
//
// What it does:
//   1. Downloads the `fullcalendar` package (the "Standard Bundle": core, daygrid, timegrid, list, multimonth and
//      interaction) with `npm install` into a temporary directory (--ignore-scripts: it does not run the package's code,
//      it only reads files). It only accepts the 6.x branch: 7 changes the API and the styles.
//   2. Converts the already minified global bundle (`index.global.min.js`, which declares `var FullCalendar=…` and imports
//      nothing) into an ES module by appending `export default FullCalendar;` at the end, and saves it as
//      src/Phydelta.Ph4Blazor.Integrations.Calendar/wwwroot/vendor/fullcalendar/fullcalendar.js. That way the component
//      module imports it with a relative path, without global variables or an import map.
//   3. Does the same with the locales (`@fullcalendar/core/locales-all.global.min.js`, which adds the locales to
//      `FullCalendar.globalLocales`): it prepends `import FullCalendar from"./fullcalendar.js";` → `locales-all.js`.
//   4. Extracts the CSS that FullCalendar 6 injects from JS (the `css_248z…` strings that are passed to `injectStyles` in
//      the unminified bundle) to `fullcalendar.css`, to serve it as a file from the own origin, and disables the injection
//      in the bundle (the function that creates the `<style data-fullcalendar>` returns without doing anything): with the
//      strict CSP of docs/csp.md (`style-src 'self'`) that `<style>` is blocked and the browser reports it as an error. The
//      icon font (embedded as a data: URL, which `font-src 'self'` does not allow) is saved as `fcicons.ttf`.
//   5. Copies the license (MIT) to LICENSE.txt in the same folder.
// Each change checks that its pattern appears exactly once: if a new version changes the code, the script fails
// instead of copying something half-done.
//
// The result is versioned: review the diff, update the version in THIRD-PARTY-NOTICES.md, build
// (`sh ci/build-y-test.sh`) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '6.1.22';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Integrations.Calendar', 'wwwroot', 'vendor', 'fullcalendar');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = versionDeNpm(i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : VERSION_POR_DEFECTO);
if (!/^6\./.test(version)) {
  throw new Error(`Solo se admite FullCalendar 6.x (pedida: ${version}).`);
}

const temporal = mkdtempSync(join(tmpdir(), 'p4b-fullcalendar-'));
try {
  console.log(`Descargando fullcalendar@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `fullcalendar@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const versionDe = paquete => JSON.parse(readFileSync(join(modulos, paquete, 'package.json'), 'utf8')).version;
  const versionBundle = versionDe('fullcalendar');
  const versionCore = versionDe('@fullcalendar/core');
  if (versionBundle !== versionCore) {
    throw new Error(`fullcalendar ${versionBundle} y @fullcalendar/core ${versionCore} no coinciden: revisa el script.`);
  }

  const leer = (...ruta) =>
    readFileSync(join(modulos, ...ruta), 'utf8').replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '');

  // 2. Global bundle → ES module.
  const bundle = leer('fullcalendar', 'index.global.min.js').trimEnd();
  if (!/^\/\*![\s\S]*?\*\/\s*var FullCalendar=function\(/.test(bundle)) {
    throw new Error('index.global.min.js ya no empieza por «var FullCalendar=function(»: revisa el script.');
  }
  if (/(^|[;}\n])\s*(import|export)\s/.test(bundle.replace(/"(?:[^"\\]|\\.)*"|'(?:[^'\\]|\\.)*'|`(?:[^`\\]|\\.)*`/g, '""'))) {
    throw new Error('index.global.min.js contiene import/export: revisa el script.');
  }

  // 2b. No injected styles: the function that creates the <style data-fullcalendar> (registerStylesRoot in the source
  //     code) returns without doing anything. With the strict CSP that <style> is blocked and the browser reports it as
  //     an error in the console; the same styles arrive through fullcalendar.css (step 4), which the component module links.
  const registro = /function (\w+)\((\w+)\)\{(let (\w+)=\w+\.get\(\2\);if\(!\4\|\|!\4\.isConnected\)\{if\(\4=\2\.querySelector\("style\[data-fullcalendar\]"\))/g;
  const coincidencias = [...bundle.matchAll(registro)];
  if (coincidencias.length !== 1) {
    throw new Error(`No se encuentra (una sola vez) la función que inyecta los estilos (${coincidencias.length}): revisa el script.`);
  }
  const bundleSinEstilos = bundle.replace(registro,
    (_, nombre, parametro, cuerpo) => `function ${nombre}(${parametro}){return;/* Ph4Blazor: estilos en fullcalendar.css */${cuerpo}`);

  // 3. Locales → ES module that imports the previous one.
  const idiomas = leer('@fullcalendar', 'core', 'locales-all.global.min.js').trimEnd();
  if (!idiomas.includes('FullCalendar.globalLocales.push(')) {
    throw new Error('locales-all.global.min.js ya no usa FullCalendar.globalLocales.push: revisa el script.');
  }
  const cabeceraIdiomas = /^\/\*![\s\S]*?\*\//.exec(idiomas);
  if (!cabeceraIdiomas) {
    throw new Error('locales-all.global.min.js no tiene cabecera de licencia: revisa el script.');
  }
  const idiomasEsm = cabeceraIdiomas[0] + '\nimport FullCalendar from"./fullcalendar.js";' +
    idiomas.slice(cabeceraIdiomas[0].length).trimStart() + '\n';

  // 4. Injected CSS → file. In the unminified bundle each plugin declares `var css_248z… = "…";` and calls
  //    `injectStyles(css_248z…)`; the strings are JS literals with double quotes (they are read as JSON).
  const fuente = leer('fullcalendar', 'index.global.js');
  const declaraciones = [...fuente.matchAll(/var (css_248z\$?\d*) = ("(?:[^"\\]|\\.)*");/g)];
  const inyectadas = [...fuente.matchAll(/injectStyles\((css_248z\$?\d*)\);/g)].map(m => m[1]);
  if (declaraciones.length === 0 || declaraciones.length !== inyectadas.length) {
    throw new Error(`Se esperaban tantas hojas como llamadas a injectStyles (${declaraciones.length} / ${inyectadas.length}): revisa el script.`);
  }
  const porNombre = new Map(declaraciones.map(m => [m[1], JSON.parse(m[2])]));
  const css = inyectadas.map(nombre => {
    const texto = porNombre.get(nombre);
    if (texto === undefined) {
      throw new Error(`injectStyles(${nombre}) sin declaración: revisa el script.`);
    }
    return texto.trim();
  });

  // 4b. The icon font (fcicons) is embedded in a data: URL, which the CSP of docs/csp.md does not allow in font-src:
  //     it is saved as a file (fcicons.ttf) and the sheet references it with a relative path.
  const fuentes = [];
  const cssConFuente = css.map(hoja => hoja.replace(/url\("data:application\/x-font-ttf;charset=utf-8;base64,([A-Za-z0-9+/=]+)"\)/g,
    (_, base64) => {
      fuentes.push(Buffer.from(base64, 'base64'));
      return 'url("fcicons.ttf")';
    }));
  if (fuentes.length !== 1 || cssConFuente.some(hoja => /url\(\s*["']?data:/.test(hoja))) {
    throw new Error(`Se esperaba una sola fuente data: en el CSS (${fuentes.length}) y ninguna otra URL data:: revisa el script.`);
  }

  const cabecera = `/*! FullCalendar Standard Bundle v${versionBundle} | MIT License | (c) 2024 Adam Shaw | https://fullcalendar.io */\n`;

  if (!existsSync(destino)) {
    mkdirSync(destino, { recursive: true });
  }
  writeFileSync(join(destino, 'fullcalendar.js'), bundleSinEstilos + '\nexport default FullCalendar;\n');
  writeFileSync(join(destino, 'locales-all.js'), idiomasEsm);
  writeFileSync(join(destino, 'fullcalendar.css'),
    cabecera +
    '/* CSS que FullCalendar inyecta desde JS, extraído por scripts/actualizar-fullcalendar.mjs. Único cambio: la fuente de\n' +
    '   iconos (fcicons) se sirve como fichero en lugar de una URL data:. */\n' +
    cssConFuente.join('\n') + '\n');
  writeFileSync(join(destino, 'fcicons.ttf'), fuentes[0]);
  copyFileSync(join(modulos, 'fullcalendar', 'LICENSE.md'), join(destino, 'LICENSE.txt'));

  console.log(`FullCalendar ${versionBundle} copiado en ${destino}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
