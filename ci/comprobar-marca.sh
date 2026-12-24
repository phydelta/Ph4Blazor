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
echo "ADR-022: no mentions of the removed theme."
