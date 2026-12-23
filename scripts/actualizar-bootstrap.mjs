#!/usr/bin/env node
// Updates the Bootstrap CSS of Phydelta.Ph4Blazor.Themes.Bootstrap from npm (issue #10). See
// src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md.
//
//   node scripts/actualizar-bootstrap.mjs            # the bootstrap version in the package-lock.json of the Phoenix theme (Themes.Phoenix)
//   node scripts/actualizar-bootstrap.mjs --version 5.3.8
//
// By default it uses the same version the Phoenix theme builds with (src/Phydelta.Ph4Blazor.Themes.Phoenix/package-lock.json):
// so both themes always start from the same Bootstrap. To upgrade, first update the Phoenix theme's copy
// (`npm install --save-dev bootstrap@5.3.x` in its folder) and then run this script without arguments.
//
// What it does:
//   1. Downloads `bootstrap` with `npm install` into a temporary directory (--ignore-scripts: it does not run the
//      package's code, it only reads files).
//   2. Copies dist/css/bootstrap{,.rtl}{,.min}.css to src/Phydelta.Ph4Blazor.Themes.Bootstrap/wwwroot/css/ without changing
//      the rules: it only removes the final comment `/*# sourceMappingURL=… */`, because the .map files are not included
//      (they weigh ~2 MB and point to the SCSS, which is not in the package either).
//   3. Copies the license (MIT) to wwwroot/css/bootstrap-LICENSE.txt. The version is kept in the header of each sheet
//      (`Bootstrap  v5.3.x`), which is what the tests check.
//
// The result is versioned: review the diff, build (`sh ci/build-y-test.sh`) and commit.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Themes.Bootstrap', 'wwwroot', 'css');
const lockPhoenix = join(raiz, 'src', 'Phydelta.Ph4Blazor.Themes.Phoenix', 'package-lock.json');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = versionDeNpm(i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : versionDePhoenix());

function versionDePhoenix() {
  const lock = JSON.parse(readFileSync(lockPhoenix, 'utf8'));
  const v = lock.packages?.['node_modules/bootstrap']?.version;
  if (!v) {
    throw new Error(`bootstrap not found in ${lockPhoenix}: pass --version.`);
  }
  return v;
}

const temporal = mkdtempSync(join(tmpdir(), 'p4b-bootstrap-'));
try {
  console.log(`Downloading bootstrap@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `bootstrap@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const paquete = join(temporal, 'node_modules', 'bootstrap');
  const versionReal = JSON.parse(readFileSync(join(paquete, 'package.json'), 'utf8')).version;
  if (!/^5\.3\./.test(versionReal)) {
    console.warn(`warning: bootstrap ${versionReal} is not 5.3.x; check ph4blazor-compat.css and the style provider.`);
  }

  if (!existsSync(destino)) {
    mkdirSync(destino, { recursive: true });
  }
  for (const nombre of ['bootstrap.css', 'bootstrap.min.css', 'bootstrap.rtl.css', 'bootstrap.rtl.min.css']) {
    const css = readFileSync(join(paquete, 'dist', 'css', nombre), 'utf8')
      .replace(/\n?\/\*# sourceMappingURL=[^*]*\*\/\s*$/, '\n');
    writeFileSync(join(destino, nombre), css);
  }
  copyFileSync(join(paquete, 'LICENSE'), join(destino, 'bootstrap-LICENSE.txt'));

  console.log(`Bootstrap ${versionReal} copied to ${destino}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
