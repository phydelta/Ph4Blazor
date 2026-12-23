#!/usr/bin/env node
// Regenerates the icons of Phydelta.Ph4Blazor.Icons from npm (issue #11). See src/Phydelta.Ph4Blazor.Icons/README.md.
//
//   node scripts/actualizar-iconos.mjs                 # latest versions
//   node scripts/actualizar-iconos.mjs --feather 4.29.2 --fontawesome 7.3.1
//
// What it does:
//   1. Downloads `feather-icons` and `@fortawesome/fontawesome-free` with `npm install` into a temporary directory
//      (it runs neither the packages' scripts nor their code: it only reads files).
//   2. Generates src/Phydelta.Ph4Blazor.Icons/Feather/FeatherIcons.g.cs and FeatherIconCatalog.g.cs.
//   3. Copies the CSS (all.min.css), the webfonts and the FontAwesome Free license to
//      src/Phydelta.Ph4Blazor.Icons/wwwroot/fontawesome/.
//   4. Updates the Feather license (src/Phydelta.Ph4Blazor.Icons/Licencias/feather-icons-LICENSE.txt).
//
// The result is versioned: review the diff, build (`sh ci/build-y-test.sh`) and commit.

import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

import { versionDeNpm } from './version-npm.mjs';

const raiz = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const proyecto = join(raiz, 'src', 'Phydelta.Ph4Blazor.Icons');

const argumentos = process.argv.slice(2);
const opcion = (nombre, porDefecto) => {
  const i = argumentos.indexOf(`--${nombre}`);
  return i >= 0 && argumentos[i + 1] ? argumentos[i + 1] : porDefecto;
};
const versionFeather = versionDeNpm(opcion('feather', 'latest'));
const versionFontAwesome = versionDeNpm(opcion('fontawesome', 'latest'));

// ---------- 1. Download ----------
const temporal = mkdtempSync(join(tmpdir(), 'p4b-iconos-'));
try {
  console.log(`Descargando feather-icons@${versionFeather} y @fortawesome/fontawesome-free@${versionFontAwesome}…`);
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    `feather-icons@${versionFeather}`, `@fortawesome/fontawesome-free@${versionFontAwesome}`,
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  const modulos = join(temporal, 'node_modules');
  const feather = join(modulos, 'feather-icons');
  const fontAwesome = join(modulos, '@fortawesome', 'fontawesome-free');
  const leerJson = (ruta) => JSON.parse(readFileSync(ruta, 'utf8'));
  const featherVersion = leerJson(join(feather, 'package.json')).version;
  const fontAwesomeVersion = leerJson(join(fontAwesome, 'package.json')).version;

  // ---------- 2. Feather → C# ----------
  const iconos = leerJson(join(feather, 'dist', 'icons.json'));
  const etiquetas = leerEtiquetas(join(feather, 'dist', 'feather.js'));
  generarFeather(iconos, etiquetas, featherVersion);
  mkdirSync(join(proyecto, 'Licencias'), { recursive: true });
  cpSync(join(feather, 'LICENSE'), join(proyecto, 'Licencias', 'feather-icons-LICENSE.txt'));

  // ---------- 3. FontAwesome Free ----------
  const destino = join(proyecto, 'wwwroot', 'fontawesome');
  rmSync(destino, { recursive: true, force: true });
  mkdirSync(join(destino, 'css'), { recursive: true });
  cpSync(join(fontAwesome, 'css', 'all.min.css'), join(destino, 'css', 'all.min.css'));
  cpSync(join(fontAwesome, 'webfonts'), join(destino, 'webfonts'), { recursive: true });
  cpSync(join(fontAwesome, 'LICENSE.txt'), join(destino, 'LICENSE.txt'));

  console.log(`Feather ${featherVersion}: ${Object.keys(iconos).length} iconos.`);
  console.log(`FontAwesome Free ${fontAwesomeVersion}: ${readdirSync(join(destino, 'webfonts')).join(', ')}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}

/**
 * Feather's search tags are only published inside dist/feather.js (webpack module
 * "./src/tags.json"). The JSON literal is extracted without running the script.
 */
function leerEtiquetas(rutaScript) {
  const codigo = readFileSync(rutaScript, 'utf8');
  const inicio = codigo.indexOf('"./src/tags.json":');
  if (inicio < 0) {
    console.warn('Aviso: no se encontraron las etiquetas de Feather; el catálogo irá sin ellas.');
    return {};
  }
  const coincidencia = /module\.exports = (\{.*?\});?\s*$/m.exec(codigo.slice(inicio));
  return coincidencia ? JSON.parse(coincidencia[1]) : {};
}

/** "arrow-down-circle" → "ArrowDownCircle"; "bar-chart-2" → "BarChart2". */
function aPascal(nombre) {
  return nombre.split('-').map((p) => p.charAt(0).toUpperCase() + p.slice(1)).join('');
}

function literal(texto) {
  if (texto.includes('"""') || /[\r\n]/.test(texto)) {
    throw new Error(`Contenido no representable como literal raw de una línea: ${texto}`);
  }
  return `"""${texto}"""`;
}

function generarFeather(iconos, etiquetas, version) {
  const nombres = Object.keys(iconos).sort();
  const vistos = new Set();
  for (const nombre of nombres) {
    const miembro = aPascal(nombre);
    if (!/^[A-Z][A-Za-z0-9]*$/.test(miembro) || vistos.has(miembro)) {
      throw new Error(`Nombre de miembro no válido o repetido: ${nombre} → ${miembro}`);
    }
    vistos.add(miembro);
  }

  const cabecera = [
    '// <auto-generated>',
    `//   Generated by scripts/actualizar-iconos.mjs from feather-icons ${version} (https://feathericons.com).`,
    '//   Do not edit by hand: run the script again.',
    '//   Feather: Copyright (c) 2013-2023 Cole Bemis, MIT license (Licencias/feather-icons-LICENSE.txt).',
    '// </auto-generated>',
    '',
    '#nullable enable',
    '',
    'namespace Phydelta.Ph4Blazor.Icons;',
    '',
  ];

  const iconosCs = [
    ...cabecera,
    '/// <summary>',
    `/// Icons from <see href="https://feathericons.com">Feather</see> ${version} as inline SVG (without JavaScript).`,
    '/// Usage: <c>&lt;Icon Source="FeatherIcons.Home" /&gt;</c>.',
    '/// </summary>',
    '/// <remarks>',
    '/// <para>Each icon is a separate static property that creates its <see cref="SvgIconSource"/> the first',
    '/// time it is read (and reuses it). This way the SVG literal is only in the body of its getter, and the',
    '/// trimmer (ILLink) removes the icons the application does not use. To iterate over all of them, use',
    '/// <see cref="FeatherIconCatalog"/>, the only type that references them all at once.</para>',
    '/// <para>Feather: Copyright (c) 2013-2023 Cole Bemis, MIT license.</para>',
    '/// </remarks>',
    'public static partial class FeatherIcons',
    '{',
    `    /// <summary>Version of <c>feather-icons</c> from which this class was generated.</summary>`,
    `    public const string Version = "${version}";`,
  ];
  for (const nombre of nombres) {
    iconosCs.push(
      '',
      `    /// <summary><c>${nombre}</c> icon from Feather.</summary>`,
      `    public static SvgIconSource ${aPascal(nombre)} => field ??= Create("${nombre}", ${literal(iconos[nombre])});`,
    );
  }
  iconosCs.push('}', '');

  const catalogoCs = [
    ...cabecera,
    'public static partial class FeatherIconCatalog',
    '{',
    '    private static IconCatalogEntry[] CreateEntries() =>',
    '    [',
  ];
  for (const nombre of nombres) {
    const tags = (etiquetas[nombre] ?? []).map((t) => JSON.stringify(t)).join(', ');
    catalogoCs.push(`        new("${nombre}", nameof(FeatherIcons.${aPascal(nombre)}), FeatherIcons.${aPascal(nombre)}, [${tags}]),`);
  }
  catalogoCs.push('    ];', '}', '');

  const carpeta = join(proyecto, 'Feather');
  if (!existsSync(carpeta)) {
    mkdirSync(carpeta, { recursive: true });
  }
  writeFileSync(join(carpeta, 'FeatherIcons.g.cs'), iconosCs.join('\n'));
  writeFileSync(join(carpeta, 'FeatherIconCatalog.g.cs'), catalogoCs.join('\n'));
}
