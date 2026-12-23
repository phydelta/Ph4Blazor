#!/usr/bin/env node
// Updates the copy of Apache ECharts served by Phydelta.Ph4Blazor.Charts (issue #34, ADR-003). See
// src/Phydelta.Ph4Blazor.Charts/THIRD-PARTY-NOTICES.md and docs/components.md ("Charts").
//
//   node scripts/actualizar-echarts.mjs                 # the version pinned in VERSION_POR_DEFECTO
//   node scripts/actualizar-echarts.mjs --version 6.2.0
//
// What it does (same pattern as scripts/actualizar-floating-ui.mjs):
//   1. Downloads `echarts` with `npm install` into a temporary directory (--ignore-scripts: it does not run the
//      package's code, it only reads files).
//   2. Copies the already minified, self-contained browser ESM (`dist/echarts.esm.min.mjs`, which includes
//      zrender and tslib) to src/Phydelta.Ph4Blazor.Charts/wwwroot/vendor/echarts/echarts.js, without the source map
//      comment. The .js extension (not .mjs) is used so that any server serves it as JavaScript.
//   3. Copies the translations (`lib/i18n/langXX.js`, ES modules with `export default {…}` and no imports) to
//      vendor/echarts/i18n/: the component loads the one for the UI language on demand (ECharts ships English and Chinese).
//   4. Copies LICENSE (Apache 2.0), NOTICE and the licenses of what is inside the bundle (licenses/LICENSE-d3, zrender
//      and tslib) to the same folder.
//
// The result is versioned: review the diff, update the version in THIRD-PARTY-NOTICES.md and in EChartsVersion
// (src/Phydelta.Ph4Blazor.Charts/EChartsInfo.cs), build (`sh ci/build-y-test.sh`) and commit. There is no npm step in the
// build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '6.1.0';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Charts', 'wwwroot', 'vendor', 'echarts');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = versionDeNpm(i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : VERSION_POR_DEFECTO);

const temporal = mkdtempSync(join(tmpdir(), 'p4b-echarts-'));
try {
  console.log(`Downloading echarts@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `echarts@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const paquete = join(temporal, 'node_modules', 'echarts');
  const versionReal = JSON.parse(readFileSync(join(paquete, 'package.json'), 'utf8')).version;

  const esm = readFileSync(join(paquete, 'dist', 'echarts.esm.min.mjs'), 'utf8')
    .replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '');
  if (/\bfrom\s*["']|\bimport\s*\(/.test(esm)) {
    throw new Error('echarts.esm.min.mjs imports other modules: check the script.');
  }
  if (!/\bexport\s*\{/.test(esm)) {
    throw new Error('echarts.esm.min.mjs is no longer an ES module: check the script.');
  }

  if (existsSync(destino)) {
    rmSync(destino, { recursive: true, force: true });
  }
  mkdirSync(join(destino, 'i18n'), { recursive: true });

  const cabecera = `/*! Apache ECharts ${versionReal} | Apache License 2.0 | https://echarts.apache.org | See LICENSE.txt and NOTICE.txt */\n`;
  writeFileSync(join(destino, 'echarts.js'), cabecera + esm.trimEnd() + '\n');

  const i18n = join(paquete, 'lib', 'i18n');
  let idiomas = 0;
  for (const fichero of readdirSync(i18n).filter(f => /^lang[\w-]+\.js$/.test(f))) {
    const contenido = readFileSync(join(i18n, fichero), 'utf8');
    if (/\bfrom\s*["']|\bimport\s*\(/.test(contenido) || !/export default/.test(contenido)) {
      throw new Error(`${fichero} is no longer an ES module without imports: check the script.`);
    }
    writeFileSync(join(destino, 'i18n', fichero), contenido.trimEnd() + '\n');
    idiomas++;
  }

  copyFileSync(join(paquete, 'LICENSE'), join(destino, 'LICENSE.txt'));
  copyFileSync(join(paquete, 'NOTICE'), join(destino, 'NOTICE.txt'));
  const licencias = join(paquete, 'licenses');
  if (existsSync(licencias)) {
    for (const fichero of readdirSync(licencias)) {
      copyFileSync(join(licencias, fichero), join(destino, `${fichero}.txt`));
    }
  }
  // Dependencies inside the bundle: zrender (BSD-3-Clause) and tslib (0BSD).
  for (const [dependencia, fichero] of [['zrender', 'LICENSE'], ['tslib', 'LICENSE.txt']]) {
    const origen = join(temporal, 'node_modules', dependencia, fichero);
    if (!existsSync(origen)) {
      throw new Error(`License of ${dependencia} not found: check the script.`);
    }
    copyFileSync(origen, join(destino, `LICENSE-${dependencia}.txt`));
  }

  console.log(`Apache ECharts ${versionReal} (and ${idiomas} translations) copied to ${destino}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
