#!/bin/sh
# Guard for the naming rule of ADR-022: the name of the theme removed in #13 must not come back, neither in the contents
# nor in the names of the versioned files. CI runs it; it can also be run locally: sh ci/comprobar-marca.sh
set -eu

NOMBRE='phoenix'

# Only exceptions: the scripts that look for the name, and the icons that Font Awesome calls that way.
set -- \
  ':!ci/comprobar-marca.sh' \
  ':!ci/auditar-paquetes.sh' \
  ':!src/Phydelta.Ph4Blazor.Icons/wwwroot/fontawesome/**'

contenido="$(git -c safe.directory='*' grep -n -i -I "$NOMBRE" -- . "$@" | cut -c 1-300 || true)"
ficheros="$(git -c safe.directory='*' ls-files | grep -i "$NOMBRE" || true)"

if [ -n "$contenido$ficheros" ]; then
  echo "ADR-022: the name of the removed theme appears in:" >&2
  printf '%s\n' "$contenido" "$ficheros" >&2
  exit 1
fi

# Indirect mentions (#20): the author and the version of the original template, nowhere; the generic wording and its source
# files, only in the decision records and the changelog, which explain past decisions. This script and the package audit
# look for them, and third-party libraries are not ours to reword.
ORIGEN='themewagon|v1\.23\.0|leaftlet'
GENERICO='reference template|commercial template|plantilla de referencia|plantilla comercial|original example|ejemplo original|\.pug|src/js/theme|2fa-verification|advance-ajax|bulk-select'

origen="$(git -c safe.directory='*' grep -n -i -I -E "$ORIGEN" -- . \
  ':!ci/comprobar-marca.sh' ':!ci/auditar-paquetes.sh' | cut -c 1-300 || true)"
generico="$(git -c safe.directory='*' grep -n -i -I -E "$GENERICO" -- . \
  ':!ci/comprobar-marca.sh' ':!ci/auditar-paquetes.sh' ':!docs/decisions/**' ':!CHANGELOG.md' \
  ':!*/wwwroot/vendor/**' ':!*/wwwroot/lib/**' \
  | cut -c 1-300 || true)"

if [ -n "$origen$generico" ]; then
  echo "ADR-022: indirect mentions of the original template in:" >&2
  printf '%s\n' "$origen" "$generico" >&2
  exit 1
fi
echo "ADR-022: no mentions of the removed theme."
