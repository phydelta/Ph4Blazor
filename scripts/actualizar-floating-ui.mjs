#!/usr/bin/env node
// Updates the copy of Floating UI served by Ph4Blazor (issue #15, ADR-003). See
// src/Phydelta.Ph4Blazor/THIRD-PARTY-NOTICES.md and docs/components.md ("JS support module").
//
//   node scripts/actualizar-floating-ui.mjs                 # the version pinned in VERSION_POR_DEFECTO
//   node scripts/actualizar-floating-ui.mjs --version 1.8.1
//
// What it does:
//   1. Downloads `@floating-ui/dom` (and its dependency `@floating-ui/core`) with `npm install` into a
//      temporary directory (--ignore-scripts: it does not run the package's code, it only reads files).
//   2. Copies the minified browser ESMs (`dist/floating-ui.{core,dom}.browser.min.mjs`) to
//      src/Phydelta.Ph4Blazor/wwwroot/vendor/floating-ui/ as `floating-ui.core.js` and `floating-ui.dom.js`. The
//      browser bundles already include `@floating-ui/utils`; the only thing changed is the specifier
//      `"@floating-ui/core"` of the `dom` one, which becomes relative (`"./floating-ui.core.js"`) so that the
//      browser resolves it without an import map, and a header with the name, version and license is added.
//      The .js extension (not .mjs) is used so that any server serves it as JavaScript.
//   3. Copies the license (MIT) to LICENSE.txt in the same folder.
//
// The result is versioned: review the diff, update the version in THIRD-PARTY-NOTICES.md, build
// (`sh ci/build-y-test.sh`) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '1.8.0';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor', 'wwwroot', 'vendor', 'floating-ui');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = versionDeNpm(i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : VERSION_POR_DEFECTO);

const temporal = mkdtempSync(join(tmpdir(), 'p4b-floating-ui-'));
try {
  console.log(`Downloading @floating-ui/dom@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `@floating-ui/dom@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules', '@floating-ui');
  const versionDe = paquete => JSON.parse(readFileSync(join(modulos, paquete, 'package.json'), 'utf8')).version;
  const versionDom = versionDe('dom');
  const versionCore = versionDe('core');

  const leer = (paquete, fichero) =>
    readFileSync(join(modulos, paquete, 'dist', fichero), 'utf8').replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '');

  const core = leer('core', 'floating-ui.core.browser.min.mjs');
  if (/\bfrom\s*["']/.test(core)) {
    throw new Error('floating-ui.core.browser.min.mjs imports other modules: check the script.');
  }

  const dom = leer('dom', 'floating-ui.dom.browser.min.mjs');
  const especificador = /from\s*"@floating-ui\/core"/g;
  if (!especificador.test(dom)) {
    throw new Error('floating-ui.dom.browser.min.mjs no longer imports "@floating-ui/core": check the script.');
  }
  const domRelativo = dom.replace(especificador, 'from"./floating-ui.core.js"');
  if (/\bfrom\s*"(?!\.\/)/.test(domRelativo)) {
    throw new Error('floating-ui.dom.browser.min.mjs imports other packages: check the script.');
  }

  const cabecera = (paquete, v) =>
    `/*! @floating-ui/${paquete} ${v} | MIT License | (c) Floating UI contributors | https://floating-ui.com */\n`;

  if (!existsSync(destino)) {
    mkdirSync(destino, { recursive: true });
  }
  writeFileSync(join(destino, 'floating-ui.core.js'), cabecera('core', versionCore) + core.trimEnd() + '\n');
  writeFileSync(join(destino, 'floating-ui.dom.js'), cabecera('dom', versionDom) + domRelativo.trimEnd() + '\n');
  copyFileSync(join(modulos, 'dom', 'LICENSE'), join(destino, 'LICENSE.txt'));

  console.log(`@floating-ui/dom ${versionDom} and @floating-ui/core ${versionCore} copied to ${destino}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
