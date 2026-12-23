#!/usr/bin/env node
// Updates the CodeMirror 6 bundle served by Phydelta.Ph4Blazor.Integrations.CodeEditor (issue #68). See
// src/Phydelta.Ph4Blazor.Integrations.CodeEditor/THIRD-PARTY-NOTICES.md and docs/decisions/ADR-013-code-editor.md.
//
//   node scripts/actualizar-codemirror.mjs
//
// What it does:
//   1. Downloads the CodeMirror 6 packages from PAQUETES (pinned versions) and esbuild with `npm install` into a
//      temporary directory (--ignore-scripts: it does not run the packages' code; esbuild brings its binary as an
//      optional dependency, without postinstall).
//   2. Generates with esbuild ONE minified ESM module (`codemirror.js`) from an entry that re-exports only what
//      `CodeEditor.razor.js` uses: CodeMirror 6 is many ESM modules with bare imports (`@codemirror/state`…) that the
//      browser does not resolve without an import map. The bundle does not import anything else.
//   3. Copies it to src/Phydelta.Ph4Blazor.Integrations.CodeEditor/wwwroot/vendor/codemirror/ with a header listing the
//      packages, their versions and the license, and gathers the licenses (MIT) of all the packages included in
//      LICENSE.txt in the same folder.
//
// The result is versioned: review the diff, update the versions in THIRD-PARTY-NOTICES.md, build
// (`sh ci/build-y-test.sh`) and commit. There is no npm step in the build.

import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

// Top-level packages (transitive dependencies, such as @lezer/* or style-mod, are resolved by npm).
const PAQUETES = {
  '@codemirror/state': '6.7.6',
  '@codemirror/view': '6.43.15',
  '@codemirror/commands': '6.11.1',
  '@codemirror/language': '6.13.1',
  '@codemirror/autocomplete': '6.20.4',
  '@codemirror/lint': '6.9.7',
  '@codemirror/search': '6.7.2',
  '@codemirror/lang-markdown': '6.5.2',
  '@codemirror/lang-yaml': '6.1.3',
  '@codemirror/lang-json': '6.0.2',
  '@lezer/highlight': '1.2.5',
};
const ESBUILD = '0.28.2';

// What the bundle re-exports (and the only thing CodeEditor.razor.js may import).
const ENTRADA = `
export { EditorState, EditorSelection, Compartment, Annotation, Prec, ChangeSet } from '@codemirror/state';
export {
  EditorView, keymap, lineNumbers, highlightActiveLineGutter, highlightSpecialChars, drawSelection, dropCursor,
  rectangularSelection, crosshairCursor, highlightActiveLine, placeholder,
} from '@codemirror/view';
export { defaultKeymap, history, historyKeymap, indentWithTab, isolateHistory } from '@codemirror/commands';
export {
  indentOnInput, syntaxHighlighting, bracketMatching, foldKeymap, LanguageSupport,
} from '@codemirror/language';
export {
  autocompletion, completionKeymap, closeBrackets, closeBracketsKeymap, startCompletion, pickedCompletion,
} from '@codemirror/autocomplete';
export { search, searchKeymap, highlightSelectionMatches } from '@codemirror/search';
export { lintGutter, lintKeymap, setDiagnostics } from '@codemirror/lint';
// Only the language (with GFM) and its keymap: markdown() would pull in @codemirror/lang-html, lang-css and
// lang-javascript (embedded HTML), which triple the size. CodeEditor.razor.js builds the LanguageSupport.
export { markdownLanguage, markdownKeymap } from '@codemirror/lang-markdown';
export { yaml } from '@codemirror/lang-yaml';
export { json } from '@codemirror/lang-json';
export { tags, tagHighlighter } from '@lezer/highlight';
`;

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const destino = join(raiz, 'src', 'Phydelta.Ph4Blazor.Integrations.CodeEditor', 'wwwroot', 'vendor', 'codemirror');

const temporal = mkdtempSync(join(tmpdir(), 'p4b-codemirror-'));
let esbuild;
try {
  const especificaciones = [...Object.entries(PAQUETES).map(([p, v]) => `${p}@${v}`), `esbuild@${ESBUILD}`];
  console.log(`Downloading ${especificaciones.join(', ')}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    ...especificaciones,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const entrada = join(temporal, 'entrada.mjs');
  writeFileSync(entrada, ENTRADA);

  esbuild = await import(pathToFileURL(join(modulos, 'esbuild', 'lib', 'main.js')).href);
  const resultado = await esbuild.build({
    entryPoints: [entrada],
    absWorkingDir: temporal,
    bundle: true,
    format: 'esm',
    minify: true,
    target: 'es2020',
    platform: 'browser',
    legalComments: 'none',
    metafile: true,
    write: false,
    logLevel: 'warning',
  });
  const codigo = resultado.outputFiles[0].text;
  const salida = Object.values(resultado.metafile.outputs)[0];
  if (salida.imports.length > 0) {
    throw new Error(`The bundle imports other modules (${salida.imports.map(x => x.path).join(', ')}): check the entry point.`);
  }
  if (/\beval\s*\(|new\s+Function\s*\(/.test(codigo)) {
    throw new Error('The bundle uses eval or new Function (the strict CSP would not allow it): check the packages.');
  }

  // Packages that ended up in the bundle (with their version and license).
  const incluidos = new Map();
  // (the metafile entries also include what was read and discarded when pruning: only those that take up bytes count).
  for (const [fichero] of Object.entries(salida.inputs).filter(([, v]) => v.bytesInOutput > 0)) {
    const m = fichero.replaceAll('\\', '/').match(/node_modules\/((?:@[^/]+\/)?[^/]+)\//);
    if (m && !incluidos.has(m[1])) {
      const carpeta = join(modulos, ...m[1].split('/'));
      const paquete = JSON.parse(readFileSync(join(carpeta, 'package.json'), 'utf8'));
      const licencia = readdirSync(carpeta).find(f => /^licen[cs]e/i.test(f));
      incluidos.set(m[1], {
        version: paquete.version,
        licencia: paquete.license,
        texto: licencia ? readFileSync(join(carpeta, licencia), 'utf8').trim() : null,
      });
    }
  }
  const ordenados = [...incluidos.entries()].sort(([a], [b]) => a.localeCompare(b));
  const noMit = ordenados.filter(([, i]) => i.licencia !== 'MIT');
  if (noMit.length > 0) {
    throw new Error(`Packages without the MIT license: ${noMit.map(([p, i]) => `${p} (${i.licencia})`).join(', ')}.`);
  }

  const lista = ordenados.map(([p, i]) => `${p}@${i.version}`).join(', ');
  const cabecera =
    `/*! CodeMirror 6 for Phydelta.Ph4Blazor.Integrations.CodeEditor | MIT License | https://codemirror.net\n` +
    ` * Bundle generated by scripts/actualizar-codemirror.mjs (esbuild ${ESBUILD}) with: ${lista}.\n` +
    ` * Licenses in LICENSE.txt. */\n`;

  // Licenses: one block per distinct text, with the packages that use it.
  const porTexto = new Map();
  for (const [p, i] of ordenados) {
    const texto = i.texto ?? `(${p} does not include a license file; package.json declares ${i.licencia}.)`;
    porTexto.set(texto, [...(porTexto.get(texto) ?? []), `${p}@${i.version}`]);
  }
  const licencias = [
    'Licenses of the packages included in codemirror.js (all MIT).',
    '',
    ...[...porTexto.entries()].flatMap(([texto, paquetes]) => [
      '='.repeat(78), paquetes.join('\n'), '-'.repeat(78), texto, '',
    ]),
  ].join('\n');

  if (!existsSync(destino)) {
    mkdirSync(destino, { recursive: true });
  }
  writeFileSync(join(destino, 'codemirror.js'), cabecera + codigo.trimEnd() + '\n');
  writeFileSync(join(destino, 'LICENSE.txt'), licencias);

  const kb = Math.round(Buffer.byteLength(codigo) / 1024);
  console.log(`codemirror.js (${kb} KB) copied to ${destino} with ${ordenados.length} packages:`);
  for (const [p, i] of ordenados) {
    console.log(`  ${p}@${i.version}`);
  }
} finally {
  // esbuild leaves a service process with its binary open (on Windows the folder could not be deleted).
  await esbuild?.stop?.();
  rmSync(temporal, { recursive: true, force: true });
}
