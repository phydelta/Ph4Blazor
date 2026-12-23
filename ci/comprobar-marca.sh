#!/bin/sh
# Guard for the membership rule of ADR-014: "Phoenix" may only appear in the Phoenix theme and in the files that
# talk about the theme or about legal provenance. It fails if it appears in any other versioned file. CI runs it; it can also be run locally: sh ci/comprobar-marca.sh
#
# To allow a new file, add it to the list below with a comment saying why.
set -eu

# Mentions allowed in any file: the theme package and its public API (whoever uses the theme names it), the
# template path and the fa-phoenix-* icons of Font Awesome.
PERMITIDAS='Themes\.Phoenix|PhoenixThemeAssets|PhoenixStyleProvider|AddPhoenixTheme|PhoenixTheme(Options|BuilderExtensions)|PhoenixFont|vendor/phoenix-v1\.23\.0|fa-phoenix-'

set -- \
  ':!src/Phydelta.Ph4Blazor.Themes.Phoenix/' \
  ':!tests/' \
  ':!**/THIRD-PARTY-NOTICES.md' \
  ':!LICENSE.txt' \
  ':!CHANGELOG.md' \
  ':!docs/decisions/ADR-014-rebranding-ph4blazor.md'   ':!docs/decisions/ADR-015-license-and-publishing.md' \
  ':!docs/decisions/ADR-019-own-phoenix-theme.md' \
  ':!docs/theme.md' \
  ':!docs/styles.md' \
  ':!docs/migrating-from-phoenix.md' \
  ':!docker-compose.yml' \
  ':!scripts/actualizar-bootstrap.mjs'   ':!scripts/generar-imagenes-tema-phoenix.py' \
  ':!ci/comprobar-marca.sh'   ':!ci/auditar-paquetes.sh' \
  ':!**/fontawesome/**' \
  ':!samples/*/Temas/*'
# ADR-015 and ADR-019: license, legal provenance and the rewrite of the Phoenix theme. ci/auditar-paquetes.sh: looks for leftovers of the template.
# tests/: deliberately verify the behavior of the Phoenix theme (PhoenixStyleProvider, its style sheets).
# docs/theme.md and docs/styles.md: document both themes and the SCSS pipeline of the Phoenix theme.
# docs/migrating-from-phoenix.md: migration guide from the template; it cites its files and keys (phoenix.js, phoenixTheme…).
# samples/*/Temas/: the theme selector of the demo (Phoenix | Bootstrap).
# docker-compose.yml: DEMO_THEME=Phoenix|Bootstrap. scripts/actualizar-bootstrap.mjs: takes the version of the Phoenix theme.
# scripts/generar-imagenes-tema-phoenix.py: images of the Phoenix theme package.

encontradas="$(git -c safe.directory='*' grep -n -i -I 'phoenix' -- . "$@" | grep -v -i -E "$PERMITIDAS" || true)"

# Demo and documentation files that talk about the Phoenix theme as such (theme selector, comparisons).
# Lines that name the theme with the word "tema" or in the selector (Phoenix | Bootstrap) are allowed.
# In English (XML documentation, #130): "Phoenix theme" and "Phoenix and/or/vs Bootstrap".
encontradas="$(printf '%s\n' "$encontradas" | grep -v -E -i 'tema ?phoenix|phoenix theme|phoenix (y|o|frente a|and|or|vs\.?|\|) bootstrap|bootstrap (y|o|frente a|and|or|vs\.?|\|) phoenix|"Phoenix"' || true)"

if [ -n "$encontradas" ]; then
  echo "ADR-014: \"Phoenix\" outside the allowed files:" >&2
  printf '%s\n' "$encontradas" >&2
  echo "" >&2
  echo "Use a neutral name or, if the text is about the Phoenix theme itself, write \"Phoenix theme\"." >&2
  exit 1
fi
echo "ADR-014: no mentions of Phoenix outside the allowed files."
