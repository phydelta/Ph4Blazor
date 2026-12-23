#!/usr/bin/env node
// Updates the copy of DHTMLX Gantt (Community Edition, MIT) served by Phydelta.Ph4Blazor.Integrations.Gantt (issue
// #152, ADR-020). See src/Phydelta.Ph4Blazor.Integrations.Gantt/THIRD-PARTY-NOTICES.md and its README.
//
//   node scripts/actualizar-dhtmlx-gantt.mjs                   # the version pinned in VERSION_POR_DEFECTO
//   node scripts/actualizar-dhtmlx-gantt.mjs --version 10.1.2
//
// What it does:
//   1. Downloads the `dhtmlx-gantt` package with `npm pack` (only the .tgz: it installs and runs nothing) into a
//      temporary directory, checks its SHA-512 hash against INTEGRIDADES (npm's `dist.integrity`, noted when each
//      version is reviewed) and extracts it with `tar`. It only accepts the 10.x branch (the first one with the MIT
//      Community Edition) and checks that the package license is still MIT. For a new version the script fails showing
//      its hash: check it (`npm view dhtmlx-gantt@X dist.integrity`), add it to INTEGRIDADES and run it again.
//   2. Copies the ES module (`codebase/dhtmlxgantt.es.js`, without the source map comment) to
//      wwwroot/vendor/dhtmlx-gantt/dhtmlxgantt.js and checks that it does not use eval or new Function (CSP).
//   3. Copies the sheet (`codebase/dhtmlxgantt.css`) removing the @font-face rules of Inter, which are loaded from Google
//      Fonts (with `font-src 'self'` they are blocked, and they also notify a third party: the package uses the theme's
//      font), and extracts the icon font, embedded as a data: URL (which `font-src 'self'` does not allow), to
//      `dhx-gantt-icons.woff2`. It fails if any http(s) URL or data: font remains.
//   4. Copies the license (MIT) to LICENSE.md in the same folder.
//
// The result is versioned: review the diff, update the version in THIRD-PARTY-NOTICES.md, build
// (`sh ci/build-y-test.sh`) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { copyFileSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const VERSION_POR_DEFECTO = '10.1.2';

// Hash of the .tgz of each reviewed version (= `npm view dhtmlx-gantt@<version> dist.integrity`).
const INTEGRIDADES = {
  '10.1.2': 'sha512-FzSoBuDZFH+wg1NIMDcgUPVebiy7R91Jr6tz/S7jfkq1cI2ilEQte785IVHxzK3sGNYKC9L0CnY4j5JNfpr8QQ==',
};

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Integrations.Gantt', 'wwwroot', 'vendor', 'dhtmlx-gantt');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : VERSION_POR_DEFECTO;
// Exact version (it also prevents anything other than a version from reaching cmd.exe).
if (!/^10\.\d+\.\d+(-[0-9A-Za-z.]+)?$/.test(version)) {
  throw new Error(`Only DHTMLX Gantt 10.x is supported (requested: ${version}).`);
}

const temporal = mkdtempSync(join(tmpdir(), 'p4b-dhtmlx-gantt-'));
try {
  console.log(`Downloading dhtmlx-gantt@${version}…`);
  const npm = ['pack', `dhtmlx-gantt@${version}`, '--pack-destination', temporal, '--silent'];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe (the version is already validated).
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const tgz = readdirSync(temporal).find(n => n.endsWith('.tgz'));
  if (!tgz) {
    throw new Error('npm pack did not produce a .tgz.');
  }
  const huella = 'sha512-' + createHash('sha512').update(readFileSync(join(temporal, tgz))).digest('base64');
  if (!INTEGRIDADES[version]) {
    throw new Error(`dhtmlx-gantt ${version} is not in INTEGRIDADES. Its hash is ${huella}: compare it with ` +
      `\`npm view dhtmlx-gantt@${version} dist.integrity\`, review the version and add it to the script.`);
  }
  if (huella !== INTEGRIDADES[version]) {
    throw new Error(`The hash of dhtmlx-gantt ${version} (${huella}) does not match the recorded one: not copied.`);
  }
  execFileSync('tar', ['-xzf', tgz, '-C', temporal], { cwd: temporal, stdio: 'inherit' });

  const paquete = join(temporal, 'package');
  const manifiesto = JSON.parse(readFileSync(join(paquete, 'package.json'), 'utf8'));
  if (manifiesto.license !== 'MIT') {
    throw new Error(`dhtmlx-gantt ${manifiesto.version} declares the license "${manifiesto.license}", not MIT: not copied.`);
  }
  const licencia = readFileSync(join(paquete, 'LICENSE.md'), 'utf8');
  if (!/^The MIT License/m.test(licencia)) {
    throw new Error('LICENSE.md of dhtmlx-gantt is not the MIT license: not copied.');
  }

  mkdirSync(destino, { recursive: true });

  // 2. ES module.
  const js = readFileSync(join(paquete, 'codebase', 'dhtmlxgantt.es.js'), 'utf8')
    .replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '\n');
  if (/\beval\(|new Function\(/.test(js)) {
    throw new Error('dhtmlxgantt.es.js uses eval or new Function: review the CSP before updating.');
  }
  if (!/export\s*\{[\s\S]*\bas Gantt\b[\s\S]*\bescapeHTML\b[\s\S]*\}\s*;?\s*$/.test(js)) {
    throw new Error('dhtmlxgantt.es.js no longer exports Gantt and escapeHTML: check the script and the component module.');
  }
  writeFileSync(join(destino, 'dhtmlxgantt.js'), js);

  // 3. Sheet without external fonts and with the icon font as a file.
  let css = readFileSync(join(paquete, 'codebase', 'dhtmlxgantt.css'), 'utf8')
    .replace(/\n?\/\*# sourceMappingURL=\S*\s*\*\/\s*$/, '\n');
  const inter = css.match(/@font-face\{font-family:Inter;[^}]*\}/g) ?? [];
  if (inter.length === 0) {
    throw new Error('dhtmlxgantt.css no longer declares the @font-face rules of Inter: check the script.');
  }
  css = css.replace(/@font-face\{font-family:Inter;[^}]*\}/g, '');
  const iconos = css.match(/@font-face\{font-family:dhx-gantt-icons;[^}]*\}/g) ?? [];
  if (iconos.length !== 1) {
    throw new Error(`Expected one @font-face of dhx-gantt-icons and found ${iconos.length}: check the script.`);
  }
  const woff2 = iconos[0].match(/url\(data:font\/woff2;base64,([A-Za-z0-9+/=]+)\)/);
  if (!woff2) {
    throw new Error('The icon font is no longer embedded as base64 woff2: check the script.');
  }
  writeFileSync(join(destino, 'dhx-gantt-icons.woff2'), Buffer.from(woff2[1], 'base64'));
  // src carries "url(data:font/woff;base64,…) format("woff"),url(data:font/woff2;base64,…) format("woff2")": the ";" in
  // "data:…;base64" prevents cutting at ";", so it is replaced up to the last format().
  const nuevaFuente = iconos[0].replace(/src:url\(data:[\s\S]*format\("woff2?"\)/, 'src:url(dhx-gantt-icons.woff2) format("woff2")');
  css = css.replace(iconos[0], nuevaFuente);
  if (/url\(\s*["']?https?:/i.test(css) || /@import/i.test(css)) {
    throw new Error('dhtmlxgantt.css still loads something from another origin: check the script.');
  }
  if (/url\(\s*["']?data:font/i.test(css)) {
    throw new Error('dhtmlxgantt.css still embeds data: fonts (blocked by font-src): check the script.');
  }
  writeFileSync(join(destino, 'dhtmlxgantt.css'), css);

  // 4. License.
  copyFileSync(join(paquete, 'LICENSE.md'), join(destino, 'LICENSE.md'));

  console.log(`dhtmlx-gantt ${manifiesto.version} copied to ${destino}`);
  console.log(`  removed ${inter.length} @font-face rules of Inter; icon font in dhx-gantt-icons.woff2.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
