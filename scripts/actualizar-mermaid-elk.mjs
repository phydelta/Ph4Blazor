#!/usr/bin/env node
// Copies the ELK layout engine for Mermaid (`@mermaid-js/layout-elk`, which includes elkjs: EPL-2.0) into a
// folder of the application: the demo or yours (issue #132). The Phydelta.Ph4Blazor.Integrations.Diagrams package does NOT
// include ELK: the application provides it and registers it with MermaidDiagramOptions.LayoutLoaders. See
// src/Phydelta.Ph4Blazor.Integrations.Diagrams/README.md and docs/decisions/ADR-017-mermaid-elk-and-configuration.md.
//
//   node scripts/actualizar-mermaid-elk.mjs                              # the demo, version VERSION_POR_DEFECTO
//   node scripts/actualizar-mermaid-elk.mjs --version 1.0.2
//   node scripts/actualizar-mermaid-elk.mjs --destino ../MiApp/wwwroot/lib/mermaid-layout-elk
//
// What it does:
//   1. Downloads `@mermaid-js/layout-elk` with `npm install` into a temporary directory (--ignore-scripts: it does not run
//      the packages' code, it only reads files; --legacy-peer-deps: without installing Mermaid, which is already in the package).
//   2. Copies the minified browser ESM (`dist/mermaid-layout-elk.esm.min.mjs` and the fragments it reaches) to the destination
//      as mermaid-layout-elk.esm.min.js and chunks/*.js. The .js extension (not .mjs) is used so that any server serves
//      it as JavaScript, so the relative imports are rewritten; without the source maps.
//   3. Copies the licenses (layout-elk: MIT; elkjs: EPL-2.0; those of the other dependencies) to licenses/, with an index,
//      and writes VERSION.txt.
//
// Deletes the destination first. The result for the demo (samples/Phydelta.Ph4Blazor.Demo/wwwroot/lib/mermaid-layout-elk) is
// versioned: review the diff and commit. There is no npm in the build. In the application:
//   AddPh4Blazor().AddMermaidDiagrams(o => o.LayoutLoaders.Add("lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js"));

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '1.0.2';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');

const argumentos = process.argv.slice(2);
const argumento = (nombre, porDefecto) => {
  const i = argumentos.indexOf(nombre);
  return i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : porDefecto;
};
const version = versionDeNpm(argumento('--version', VERSION_POR_DEFECTO));
const destino = resolve(argumento('--destino',
  join(raiz, 'samples', 'Phydelta.Ph4Blazor.Demo', 'wwwroot', 'lib', 'mermaid-layout-elk')));

// Relative imports of a minified module: `from"./x.mjs"`, `import"./x.mjs"` and `import("./x.mjs")`.
const IMPORT = /(\bfrom\s*|\bimport\s*\(?\s*)(["'])\.\/([\w./-]+?)\.mjs\2/g;

const importsDe = codigo => [...codigo.matchAll(IMPORT)].map(m => m[3].split('/').pop());
const limpiar = codigo => codigo.replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '');

const temporal = mkdtempSync(join(tmpdir(), 'p4b-mermaid-elk-'));
try {
  console.log(`Descargando @mermaid-js/layout-elk@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--omit=dev',
    '--legacy-peer-deps', '--prefix', temporal, `@mermaid-js/layout-elk@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const paquete = join(modulos, '@mermaid-js', 'layout-elk');
  const versionReal = JSON.parse(readFileSync(join(paquete, 'package.json'), 'utf8')).version;
  const dist = join(paquete, 'dist');
  const origenFragmentos = join(dist, 'chunks', 'mermaid-layout-elk.esm.min');

  const entrada = limpiar(readFileSync(join(dist, 'mermaid-layout-elk.esm.min.mjs'), 'utf8'));
  if (!/\bexport\s*\{[^}]*\bas default\b/.test(entrada)) {
    throw new Error('mermaid-layout-elk.esm.min.mjs ya no tiene un export por defecto: revisa el script.');
  }

  // Fragments reachable from the entry (static and dynamic imports).
  const fragmentos = new Map();
  const pendientes = importsDe(entrada);
  while (pendientes.length > 0) {
    const nombre = pendientes.pop();
    if (fragmentos.has(nombre)) {
      continue;
    }

    const fichero = join(origenFragmentos, `${nombre}.mjs`);
    if (!existsSync(fichero)) {
      throw new Error(`No se encuentra el fragmento ${nombre}.mjs: revisa el script.`);
    }

    const codigo = limpiar(readFileSync(fichero, 'utf8'));
    fragmentos.set(nombre, codigo);
    pendientes.push(...importsDe(codigo));
  }

  if (existsSync(destino)) {
    rmSync(destino, { recursive: true, force: true });
  }
  mkdirSync(join(destino, 'chunks'), { recursive: true });
  mkdirSync(join(destino, 'licenses'), { recursive: true });

  const cabecera =
    `/*! @mermaid-js/layout-elk ${versionReal} | MIT, con elkjs (EPL-2.0) dentro | Ver licenses/README.txt */\n`;
  const reescribir = (codigo, prefijo) =>
    codigo.replace(IMPORT, (_, antes, comilla, ruta) => `${antes}${comilla}./${prefijo}${ruta.split('/').pop()}.js${comilla}`);

  writeFileSync(join(destino, 'mermaid-layout-elk.esm.min.js'), cabecera + reescribir(entrada, 'chunks/').trimEnd() + '\n');
  let bytes = statSync(join(destino, 'mermaid-layout-elk.esm.min.js')).size;
  for (const [nombre, codigo] of fragmentos) {
    const salida = reescribir(codigo, '');
    if (/["']\.\/[\w./-]+\.mjs["']/.test(salida)) {
      throw new Error(`${nombre} conserva imports .mjs: revisa el script.`);
    }
    writeFileSync(join(destino, 'chunks', `${nombre}.js`), salida.trimEnd() + '\n');
    bytes += statSync(join(destino, 'chunks', `${nombre}.js`)).size;
  }

  // Licenses: layout-elk and all installed dependencies (those that may be inside the fragments).
  copyFileSync(join(paquete, 'LICENSE'), join(destino, 'LICENSE.txt'));
  const dependencias = [];
  const visitar = carpeta => {
    for (const nombre of readdirSync(carpeta)) {
      if (nombre.startsWith('.')) {
        continue;
      }

      const ruta = join(carpeta, nombre);
      if (nombre.startsWith('@')) {
        visitar(ruta);
        continue;
      }

      if (existsSync(join(ruta, 'package.json'))) {
        dependencias.push(ruta);
        if (existsSync(join(ruta, 'node_modules'))) {
          visitar(join(ruta, 'node_modules'));
        }
      }
    }
  };
  visitar(modulos);

  const indice = [];
  for (const ruta of dependencias) {
    const p = JSON.parse(readFileSync(join(ruta, 'package.json'), 'utf8'));
    if (p.name === '@mermaid-js/layout-elk' || p.name.startsWith('@types/')) {
      continue;
    }

    const licencia = readdirSync(ruta).find(f => /^(licen[cs]e|copying)(\.(md|txt))?$/i.test(f));
    const fichero = `${p.name.replace('/', '__')}@${p.version}.txt`;
    if (licencia) {
      copyFileSync(join(ruta, licencia), join(destino, 'licenses', fichero));
    }
    const tipo = typeof p.license === 'string' ? p.license : p.license?.type ?? 'ver el paquete';
    indice.push(`${p.name}@${p.version}  ${tipo}${licencia ? `  (licenses/${fichero})` : ''}`);
  }
  indice.sort();
  writeFileSync(join(destino, 'licenses', 'README.txt'),
    `@mermaid-js/layout-elk ${versionReal} (MIT, LICENSE.txt) y las dependencias que pueden ir dentro de sus fragmentos\n` +
    '(chunks/*.js), con su licencia. elkjs, el motor de maquetación, es EPL-2.0. DOMPurify se usa bajo Apache-2.0 (doble\n' +
    'licencia MPL-2.0 o Apache-2.0).\n\n' + indice.join('\n') + '\n');

  writeFileSync(join(destino, 'VERSION.txt'),
    `@mermaid-js/layout-elk ${versionReal} (npm), para Mermaid 12. Licencia: MIT; incluye elkjs (EPL-2.0) y otras\n` +
    'dependencias (licenses/README.txt). Generado por scripts/actualizar-mermaid-elk.mjs de Ph4Blazor.\n');

  console.log(`@mermaid-js/layout-elk ${versionReal} copiado en ${destino}: ${fragmentos.size} fragmentos, ` +
    `${(bytes / 1024 / 1024).toFixed(1)} MB, ${indice.length} dependencias con licencia.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
