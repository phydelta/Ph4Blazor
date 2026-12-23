#!/usr/bin/env node
// Copies TinyMCE (self-hosted, no CDN) into a folder of the application: the demo or yours (issue #35). The
// Phydelta.Ph4Blazor.Integrations.Editor package does NOT include TinyMCE (GPLv2+ or commercial): the application provides it.
// See src/Phydelta.Ph4Blazor.Integrations.Editor/README.md and docs/decisions/ADR-010-tinymce-editor.md.
//
//   node scripts/actualizar-tinymce.mjs                                  # the demo, version VERSION_POR_DEFECTO
//   node scripts/actualizar-tinymce.mjs --version 8.10.2 --idiomas es,fr_FR,pt_BR
//   node scripts/actualizar-tinymce.mjs --destino ../MiApp/wwwroot/lib/tinymce
//
// What it does:
//   1. Downloads `tinymce` (and `tinymce-i18n`, the community language packages) with `npm install` into a
//      temporary directory (--ignore-scripts: it does not run the packages' code, it only reads files).
//   2. Copies to the destination only what TinyMCE loads minified: tinymce.min.js, themes/silver, models/dom,
//      icons/default, the oxide and oxide-dark skins, the default and dark content styles, the plugin.min.js of each
//      plugin (plus the emoticons and help resources) and the languages requested in langs/.
//   3. Copies the license (license.md: GPLv2+ or commercial) and notices.txt (third parties) and writes VERSION.txt.
//
// Deletes the destination first. The result for the demo (samples/Phydelta.Ph4Blazor.Demo/wwwroot/lib/tinymce) is versioned:
// review the diff, update the version in the demo's THIRD-PARTY-NOTICES.md and commit. There is no npm in the build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, relative, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '8.10.2';
const IDIOMAS_POR_DEFECTO = 'es';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');

const argumentos = process.argv.slice(2);
const argumento = (nombre, porDefecto) => {
  const i = argumentos.indexOf(nombre);
  return i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : porDefecto;
};
const version = versionDeNpm(argumento('--version', VERSION_POR_DEFECTO));
const idiomas = argumento('--idiomas', IDIOMAS_POR_DEFECTO).split(',').map(s => s.trim()).filter(Boolean);
const destino = resolve(argumento('--destino', join(raiz, 'samples', 'Phydelta.Ph4Blazor.Demo', 'wwwroot', 'lib', 'tinymce')));

const temporal = mkdtempSync(join(tmpdir(), 'p4b-tinymce-'));
try {
  console.log(`Downloading tinymce@${version} and tinymce-i18n…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `tinymce@${version}`, 'tinymce-i18n',
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const origen = join(temporal, 'node_modules', 'tinymce');
  const versionReal = JSON.parse(readFileSync(join(origen, 'package.json'), 'utf8')).version;
  const mayor = versionReal.split('.')[0];
  const i18n = join(temporal, 'node_modules', 'tinymce-i18n', `langs${mayor}`);

  rmSync(destino, { recursive: true, force: true });
  mkdirSync(destino, { recursive: true });

  const copiar = rutaRelativa => {
    const desde = join(origen, rutaRelativa);
    if (!existsSync(desde)) {
      throw new Error(`${rutaRelativa} does not exist in tinymce@${versionReal}: check the script.`);
    }
    const hasta = join(destino, rutaRelativa);
    mkdirSync(dirname(hasta), { recursive: true });
    copyFileSync(desde, hasta);
  };

  // All files (recursively) of a folder that match the filter.
  const ficheros = (carpeta, filtro) => {
    const resultado = [];
    const recorrer = dir => {
      for (const nombre of readdirSync(dir)) {
        const ruta = join(dir, nombre);
        if (statSync(ruta).isDirectory()) {
          recorrer(ruta);
        } else if (filtro(nombre)) {
          resultado.push(relative(origen, ruta));
        }
      }
    };
    recorrer(join(origen, carpeta));
    return resultado;
  };

  [
    'tinymce.min.js', 'license.md', 'notices.txt',
    'themes/silver/theme.min.js', 'models/dom/model.min.js', 'icons/default/icons.min.js',
  ].forEach(copiar);

  for (const skin of ['oxide', 'oxide-dark']) {
    ficheros(join('skins', 'ui', skin), n => n.endsWith('.min.css')).forEach(copiar);
  }
  for (const contenido of ['default', 'dark']) {
    copiar(join('skins', 'content', contenido, 'content.min.css'));
  }

  for (const plugin of readdirSync(join(origen, 'plugins'))) {
    copiar(join('plugins', plugin, 'plugin.min.js'));
  }
  ficheros(join('plugins', 'emoticons', 'js'), n => n.endsWith('.min.js')).forEach(copiar);
  // Keyboard help of the help plugin: English and the languages requested.
  for (const idioma of ['en', ...idiomas]) {
    const ruta = join('plugins', 'help', 'js', 'i18n', 'keynav', `${idioma}.js`);
    if (existsSync(join(origen, ruta))) {
      copiar(ruta);
    }
  }

  mkdirSync(join(destino, 'langs'), { recursive: true });
  for (const idioma of idiomas) {
    const fichero = join(i18n, `${idioma}.js`);
    if (!existsSync(fichero)) {
      throw new Error(`tinymce-i18n does not have langs${mayor}/${idioma}.js.`);
    }
    copyFileSync(fichero, join(destino, 'langs', `${idioma}.js`));
  }

  writeFileSync(join(destino, 'VERSION.txt'),
    `TinyMCE ${versionReal} (npm: tinymce), with the languages ${idiomas.join(', ') || '(none)'} of tinymce-i18n.\n` +
    'License: GPLv2 or later, or a commercial license from Tiny Technologies (license.md). The language packs have\n' +
    'the same license as TinyMCE. Generated by scripts/actualizar-tinymce.mjs of Ph4Blazor.\n');

  console.log(`TinyMCE ${versionReal} copied to ${destino} (languages: ${idiomas.join(', ') || 'none'}).`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
