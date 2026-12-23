#!/usr/bin/env node
// Updates the copy of Mermaid served by Phydelta.Ph4Blazor.Integrations.Diagrams (issue #126, ADR-003). See
// src/Phydelta.Ph4Blazor.Integrations.Diagrams/THIRD-PARTY-NOTICES.md and docs/components.md ("Mermaid diagrams").
//
//   node scripts/actualizar-mermaid.mjs                  # the version pinned in VERSION_POR_DEFECTO
//   node scripts/actualizar-mermaid.mjs --version 12.5.0
//
// What it does (same pattern as scripts/actualizar-echarts.mjs):
//   1. Downloads `mermaid` with `npm install` into a temporary directory (--ignore-scripts: it does not run the package's code,
//      it only reads files).
//   2. Copies the minified browser ESM: the entry `dist/mermaid.esm.min.mjs` and its fragments
//      (`dist/chunks/mermaid.esm.min/*.mjs`, which Mermaid loads on demand depending on the diagram type) to
//      src/Phydelta.Ph4Blazor.Integrations.Diagrams/wwwroot/vendor/mermaid/ (mermaid.js and chunks/*.js). The
//      .js extension (not .mjs) is used so that any server serves it as JavaScript, so the relative imports are rewritten;
//      without the source maps.
//   3. Leaves out the ELK layout engine (`elk-*.mjs`, elkjs: EPL-2.0 or GPL-3.0, 1.6 MB), which Mermaid only loads with
//      `layout: elk`: a module that throws a clear error goes in its place. The application can host ELK on its own
//      (scripts/actualizar-mermaid-elk.mjs) and register it with MermaidDiagramOptions.LayoutLoaders (#132). Only the
//      fragments reachable from the entry (static and dynamic imports) are copied, so what only ELK used does not go either.
//   4. Copies the Mermaid license (MIT), its THIRD_PARTY_NOTICES and the licenses of its dependencies (those inside the
//      fragments) to vendor/mermaid/licenses/, with an index (licenses/README.txt).
//
// The result is versioned: review the diff, update the version in THIRD-PARTY-NOTICES.md and in MermaidDiagram.MermaidVersion,
// build and pass the tests (`sh ci/build-y-test.sh`, including the E2E with the strict CSP: the interception of the <style>
// of MermaidDiagram.razor.js depends on how Mermaid creates them) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const VERSION_POR_DEFECTO = '12.4.1';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Integrations.Diagrams', 'wwwroot', 'vendor', 'mermaid');

const argumentos = process.argv.slice(2);
const i = argumentos.indexOf('--version');
const version = versionDeNpm(i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : VERSION_POR_DEFECTO);

// Relative imports of a minified module: `from"./x.mjs"`, `import"./x.mjs"` and `import("./x.mjs")`.
const IMPORT = /(\bfrom\s*|\bimport\s*\(?\s*)(["'])\.\/([\w./-]+?)\.mjs\2/g;

function importsDe(codigo) {
  const estaticos = new Set();
  const dinamicos = new Set();
  for (const m of codigo.matchAll(IMPORT)) {
    (m[1].includes('(') ? dinamicos : estaticos).add(m[3].split('/').pop());
  }
  return { estaticos, dinamicos };
}

const temporal = mkdtempSync(join(tmpdir(), 'p4b-mermaid-'));
try {
  console.log(`Descargando mermaid@${version}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--omit=dev',
    '--prefix', temporal, `mermaid@${version}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const paquete = join(modulos, 'mermaid');
  const versionReal = JSON.parse(readFileSync(join(paquete, 'package.json'), 'utf8')).version;
  const dist = join(paquete, 'dist');
  const origenFragmentos = join(dist, 'chunks', 'mermaid.esm.min');

  const limpiar = codigo => codigo.replace(/\n?\/\/# sourceMappingURL=\S*\s*$/, '');
  const entrada = limpiar(readFileSync(join(dist, 'mermaid.esm.min.mjs'), 'utf8'));
  if (!/\bexport\s*\{/.test(entrada)) {
    throw new Error('mermaid.esm.min.mjs ya no es un módulo ES: revisa el script.');
  }

  // Fragments reachable from the entry, without entering ELK.
  const fragmentos = new Map();
  const esElk = nombre => /^elk-[\w-]+$/.test(nombre);
  const elk = [];
  const pendientes = [...importsDe(entrada).estaticos, ...importsDe(entrada).dinamicos];
  while (pendientes.length > 0) {
    const nombre = pendientes.pop();
    if (fragmentos.has(nombre) || elk.includes(nombre)) {
      continue;
    }

    const fichero = join(origenFragmentos, `${nombre}.mjs`);
    if (!existsSync(fichero)) {
      throw new Error(`No se encuentra el fragmento ${nombre}.mjs: revisa el script.`);
    }

    if (esElk(nombre)) {
      elk.push(nombre);
      continue;
    }

    const codigo = limpiar(readFileSync(fichero, 'utf8'));
    fragmentos.set(nombre, codigo);
    const { estaticos, dinamicos } = importsDe(codigo);
    for (const otro of estaticos) {
      if (esElk(otro)) {
        throw new Error(`${nombre} importa ELK de forma estática: no se puede dejar fuera. Revisa el script.`);
      }
    }
    pendientes.push(...estaticos, ...dinamicos);
  }

  if (elk.length !== 1) {
    throw new Error(`Se esperaba un fragmento de ELK y hay ${elk.length}: revisa el script.`);
  }

  if (existsSync(destino)) {
    rmSync(destino, { recursive: true, force: true });
  }
  mkdirSync(join(destino, 'chunks'), { recursive: true });
  mkdirSync(join(destino, 'licenses'), { recursive: true });

  const cabecera = `/*! Mermaid ${versionReal} | MIT | https://mermaid.js.org | Ver licenses/README.txt */\n`;
  const reescribir = (codigo, prefijo) =>
    codigo.replace(IMPORT, (_, antes, comilla, ruta) => `${antes}${comilla}./${prefijo}${ruta.split('/').pop()}.js${comilla}`);

  writeFileSync(join(destino, 'mermaid.js'), cabecera + reescribir(entrada, 'chunks/').trimEnd() + '\n');
  let bytes = statSync(join(destino, 'mermaid.js')).size;
  for (const [nombre, codigo] of fragmentos) {
    const salida = reescribir(codigo, '');
    if (/["']\.\/[\w./-]+\.mjs["']/.test(salida)) {
      throw new Error(`${nombre} conserva imports .mjs: revisa el script.`);
    }
    writeFileSync(join(destino, 'chunks', `${nombre}.js`), salida.trimEnd() + '\n');
    bytes += statSync(join(destino, 'chunks', `${nombre}.js`)).size;
  }

  // ELK: Mermaid's dynamic import (`layout: elk`) fails with a clear message.
  writeFileSync(join(destino, 'chunks', `${elk[0]}.js`),
    '// El motor de maquetación ELK (elkjs, EPL-2.0) no se incluye en Phydelta.Ph4Blazor.Integrations.Diagrams.\n' +
    "throw new Error('Phydelta.Ph4Blazor.Integrations.Diagrams does not include the ELK layout engine (layout: elk, EPL-2.0). Host @mermaid-js/layout-elk in the application and add it to MermaidDiagramOptions.LayoutLoaders (AddMermaidDiagrams), or use the default layout.');\n");

  // Licenses: Mermaid and its dependencies (except the TypeScript types, which have no code, and elkjs, which is not included).
  copyFileSync(join(paquete, 'LICENSE'), join(destino, 'LICENSE.txt'));
  if (existsSync(join(paquete, 'THIRD_PARTY_NOTICES'))) {
    copyFileSync(join(paquete, 'THIRD_PARTY_NOTICES'), join(destino, 'THIRD_PARTY_NOTICES.txt'));
  }

  const dependencias = [];
  const visitar = carpeta => {
    for (const entrada of readdirSync(carpeta)) {
      if (entrada.startsWith('.')) {
        continue;
      }

      const ruta = join(carpeta, entrada);
      if (entrada.startsWith('@')) {
        visitar(ruta);
        continue;
      }

      const manifiesto = join(ruta, 'package.json');
      if (existsSync(manifiesto)) {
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
    if (p.name === 'mermaid' || p.name === 'elkjs' || p.name.startsWith('@types/')) {
      continue;
    }

    const licencia = readdirSync(ruta).find(f => /^(licen[cs]e|copying)(\.(md|txt))?$/i.test(f));
    const fichero = `${p.name.replace("/", "__")}@${p.version}.txt`;
    if (licencia) {
      copyFileSync(join(ruta, licencia), join(destino, 'licenses', fichero));
    }
    const tipo = typeof p.license === 'string' ? p.license : p.license?.type ?? 'ver el paquete';
    indice.push(`${p.name}@${p.version}  ${tipo}${licencia ? `  (licenses/${fichero})` : ''}`);
  }
  indice.sort();
  writeFileSync(join(destino, 'licenses', 'README.txt'),
    `Mermaid ${versionReal} (MIT, LICENSE.txt y THIRD_PARTY_NOTICES.txt) y las dependencias que pueden ir dentro de sus\n` +
    'fragmentos (chunks/*.js), con su licencia. DOMPurify se usa bajo Apache-2.0 (doble licencia MPL-2.0 o Apache-2.0).\n' +
    'No se incluye elkjs (EPL-2.0): el motor de maquetación ELK no va en el paquete.\n\n' + indice.join('\n') + '\n');

  console.log(`Mermaid ${versionReal} copiado en ${destino}: ${fragmentos.size} fragmentos, ` +
    `${(bytes / 1024 / 1024).toFixed(1)} MB, ${indice.length} dependencias con licencia. ELK fuera (${elk[0]}).`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
