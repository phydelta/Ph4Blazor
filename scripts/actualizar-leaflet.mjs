#!/usr/bin/env node
// Updates the copy of Leaflet and its two plugins served by Phydelta.Ph4Blazor.Integrations.Maps (issue #37). See
// src/Phydelta.Ph4Blazor.Integrations.Maps/THIRD-PARTY-NOTICES.md and docs/decisions/ADR-012-leaflet.md.
//
//   node scripts/actualizar-leaflet.mjs                       # the versions pinned below
//   node scripts/actualizar-leaflet.mjs --leaflet 1.9.4 --markercluster 1.5.3 --colorfilter 2.0.0
//
// What it does:
//   1. Downloads `leaflet`, `leaflet.markercluster` and `leaflet.tilelayer.colorfilter` with `npm install` into a
//      temporary directory (--ignore-scripts: it does not run the packages' code, it only reads files).
//   2. Copies to src/Phydelta.Ph4Blazor.Integrations.Maps/wwwroot/vendor/:
//      - leaflet/: `leaflet.js` (minified UMD build: defines `window.L`), `leaflet.css` and `images/` (the icons of the
//        default marker and of the layers control, which `leaflet.css` references with relative paths).
//      - leaflet.markercluster/: `leaflet.markercluster.js` (UMD, needs `window.L`), `MarkerCluster.css` and
//        `MarkerCluster.Default.css`.
//      - leaflet.tilelayer.colorfilter/: `leaflet-tilelayer-colorfilter.js` (the "global" build, which uses `window.L`).
//      The `sourceMappingURL` comments are removed (the .map files are not copied) and a header with the name, the
//      version and the license is added to the JS files that do not have one.
//   3. Copies the licenses (BSD-2-Clause for Leaflet, MIT for the plugins) as LICENSE.txt in each folder.
//
// The UMD build of Leaflet 1.9 is used (not the ESM `leaflet-src.esm.js` nor Leaflet 2, still in beta) because the two
// plugins extend the global object `L`; the LeafletMap.razor.js module loads it by injecting a <script> from the own
// origin, only once (see the ADR).
//
// The result is versioned: review the diff, update the versions in THIRD-PARTY-NOTICES.md, build
// (`sh ci/build-y-test.sh`) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSIONES_POR_DEFECTO = { leaflet: '1.9.4', markercluster: '1.5.3', colorfilter: '2.0.0' };

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const vendor = join(raiz, 'src', 'Phydelta.Ph4Blazor.Integrations.Maps', 'wwwroot', 'vendor');

const argumentos = process.argv.slice(2);
const argumento = (nombre, defecto) => {
  const i = argumentos.indexOf(`--${nombre}`);
  return i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : defecto;
};
const versiones = {
  leaflet: versionDeNpm(argumento('leaflet', VERSIONES_POR_DEFECTO.leaflet)),
  markercluster: versionDeNpm(argumento('markercluster', VERSIONES_POR_DEFECTO.markercluster)),
  colorfilter: versionDeNpm(argumento('colorfilter', VERSIONES_POR_DEFECTO.colorfilter)),
};

const temporal = mkdtempSync(join(tmpdir(), 'p4b-leaflet-'));
try {
  const paquetes = [
    `leaflet@${versiones.leaflet}`,
    `leaflet.markercluster@${versiones.markercluster}`,
    `leaflet.tilelayer.colorfilter@${versiones.colorfilter}`,
  ];
  console.log(`Downloading ${paquetes.join(', ')}…`);
  const npm = ['install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal, ...paquetes];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const versionDe = paquete => JSON.parse(readFileSync(join(modulos, paquete, 'package.json'), 'utf8')).version;
  const leer = (...ruta) =>
    readFileSync(join(modulos, ...ruta), 'utf8').replace(/\n?\/[/*]# sourceMappingURL=\S*\s*(\*\/)?\s*$/, '').trimEnd() + '\n';
  const carpeta = nombre => {
    const destino = join(vendor, nombre);
    rmSync(destino, { recursive: true, force: true });
    mkdirSync(destino, { recursive: true });
    return destino;
  };

  // Leaflet.
  const vLeaflet = versionDe('leaflet');
  const leaflet = carpeta('leaflet');
  const leafletJs = leer('leaflet', 'dist', 'leaflet.js');
  if (!/window\.L\s*=/.test(leafletJs)) {
    throw new Error('leaflet.js no longer defines window.L: check the script and LeafletMap.razor.js.');
  }
  writeFileSync(join(leaflet, 'leaflet.js'), leafletJs);
  writeFileSync(join(leaflet, 'leaflet.css'), leer('leaflet', 'dist', 'leaflet.css'));
  mkdirSync(join(leaflet, 'images'));
  for (const imagen of readdirSync(join(modulos, 'leaflet', 'dist', 'images'))) {
    copyFileSync(join(modulos, 'leaflet', 'dist', 'images', imagen), join(leaflet, 'images', imagen));
  }
  copyFileSync(join(modulos, 'leaflet', 'LICENSE'), join(leaflet, 'LICENSE.txt'));

  // leaflet.markercluster (its minified build has no header).
  const vCluster = versionDe('leaflet.markercluster');
  const cluster = carpeta('leaflet.markercluster');
  const clusterJs = leer('leaflet.markercluster', 'dist', 'leaflet.markercluster.js');
  writeFileSync(join(cluster, 'leaflet.markercluster.js'),
    `/*! Leaflet.markercluster ${vCluster} | MIT License | (c) 2012 David Leaver | https://github.com/Leaflet/Leaflet.markercluster */\n` + clusterJs);
  writeFileSync(join(cluster, 'MarkerCluster.css'), leer('leaflet.markercluster', 'dist', 'MarkerCluster.css'));
  writeFileSync(join(cluster, 'MarkerCluster.Default.css'), leer('leaflet.markercluster', 'dist', 'MarkerCluster.Default.css'));
  copyFileSync(join(modulos, 'leaflet.markercluster', 'MIT-LICENCE.txt'), join(cluster, 'LICENSE.txt'));

  // leaflet.tilelayer.colorfilter (the global build already has a header; the version and the license are added).
  const vFiltro = versionDe('leaflet.tilelayer.colorfilter');
  const filtro = carpeta('leaflet.tilelayer.colorfilter');
  const global = join('leaflet.tilelayer.colorfilter', 'dist', 'leaflet-tilelayer-colorfilter-global.min.js');
  if (!existsSync(join(modulos, global))) {
    throw new Error('leaflet.tilelayer.colorfilter no longer includes the global build: check the script.');
  }
  writeFileSync(join(filtro, 'leaflet-tilelayer-colorfilter.js'),
    `/*! Leaflet.TileLayer.ColorFilter ${vFiltro} | MIT License */\n` + leer(global));
  copyFileSync(join(modulos, 'leaflet.tilelayer.colorfilter', 'LICENSE'), join(filtro, 'LICENSE.txt'));

  console.log(`Leaflet ${vLeaflet}, Leaflet.markercluster ${vCluster} and Leaflet.TileLayer.ColorFilter ${vFiltro} copied to ${vendor}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
