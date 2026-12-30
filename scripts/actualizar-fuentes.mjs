#!/usr/bin/env node
// Updates the fonts of the typographies of Phydelta.Ph4Blazor.Themes.Bootstrap (issue #14, ADR-023).
//
//   node scripts/actualizar-fuentes.mjs
//
// It downloads the fontsource packages of FUENTES into a temporary directory (--ignore-scripts) and copies, unmodified,
// the variable woff2 files (latin and latin-ext, in the styles of `estilos`) to wwwroot/fonts/. The licenses
// (wwwroot/fonts/*-OFL.txt) come from the repository of each font and are kept by hand. When changing a version, update
// THIRD-PARTY-NOTICES.md.

import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const destino = join(resolve(dirname(fileURLToPath(import.meta.url)), '..'), 'src', 'Phydelta.Ph4Blazor.Themes.Bootstrap', 'wwwroot', 'fonts');
const FUENTES = {
  inter: { version: '5.3.2', estilos: ['normal'] },
  literata: { version: '5.3.1', estilos: ['normal', 'italic'] },
};

const temporal = mkdtempSync(join(tmpdir(), 'p4b-fuentes-'));
try {
  const npm = [
    'install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund', '--prefix', temporal,
    ...Object.entries(FUENTES).map(([nombre, { version }]) => `@fontsource-variable/${nombre}@${version}`),
  ];
  // On Windows npm is a .cmd, which execFile does not launch directly: it is run through cmd.exe.
  if (process.platform === 'win32') {
    execFileSync(process.env.ComSpec ?? 'cmd.exe', ['/d', '/c', 'npm', ...npm], { stdio: 'inherit' });
  } else {
    execFileSync('npm', npm, { stdio: 'inherit' });
  }

  mkdirSync(destino, { recursive: true });
  for (const [nombre, { estilos }] of Object.entries(FUENTES)) {
    for (const subconjunto of ['latin', 'latin-ext']) {
      for (const estilo of estilos) {
        const archivo = `${nombre}-${subconjunto}-wght-${estilo}.woff2`;
        copyFileSync(join(temporal, 'node_modules', '@fontsource-variable', nombre, 'files', archivo), join(destino, archivo));
      }
    }
  }
  console.log(`Fonts copied to ${destino}.`);
} finally {
  rmSync(temporal, { recursive: true, force: true });
}
