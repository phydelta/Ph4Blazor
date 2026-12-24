#!/bin/sh
# Audit of the public packages before publishing them to nuget.org (#114, ADR-015). On nuget.org a version
# cannot be deleted, only hidden: this step is mandatory in CI and in Release.
#
# For each package in ci/paquetes-publicos.txt, checks in the already generated .nupkg and .snupkg that:
#   - they exist (the list and the projects are not out of sync);
#   - the .nuspec declares the MIT license and its project and repository URLs are the GitHub ones (#121);
#   - no file contains the name of the theme removed in #13 or material from a commercial template (themewagon, v1.23.0 and
#     the SVG paths that were replaced in #114), internal addresses (192.168.) or local Windows paths.
# Usage: sh ci/auditar-paquetes.sh [packages folder] (default artifacts/nupkg). Requires unzip.
set -eu

PAQUETES="${1:-${SALIDA_PAQUETES:-artifacts/nupkg}}"
LISTA="$(dirname "$0")/paquetes-publicos.txt"
PROHIBIDO='themewagon|v1\.23\.0|192\.168\.|M3\.149 0\.646768|M19\.7369 12\.3941|[A-Za-z]:\\(git|Users|src)\\'
URL_PUBLICA="https://github.com/phydelta/Ph4Blazor"
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | head -n 1)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
errores=0

fallo() { echo "ERROR: $*"; errores=$((errores + 1)); }

for id in $(grep -v -E '^\s*(#|$)' "$LISTA"); do
  nupkg="$PAQUETES/$id.$VERSION.nupkg"
  snupkg="$PAQUETES/$id.$VERSION.snupkg"
  [ -f "$nupkg" ] || { fallo "missing $nupkg"; continue; }
  [ -f "$snupkg" ] || fallo "missing $snupkg"

  dir="$TMP/$id"
  mkdir -p "$dir/nupkg" "$dir/snupkg"
  unzip -q -o "$nupkg" -d "$dir/nupkg"
  [ -f "$snupkg" ] && unzip -q -o "$snupkg" -d "$dir/snupkg"

  nuspec="$(ls "$dir"/nupkg/*.nuspec)"
  grep -q '<license type="expression">MIT</license>' "$nuspec" || fallo "$id: the .nuspec does not declare the MIT license"
  grep -q "<projectUrl>$URL_PUBLICA</projectUrl>" "$nuspec" || fallo "$id: the .nuspec does not have the projectUrl $URL_PUBLICA"
  grep -q -E "<repository [^>]*url=\"$URL_PUBLICA(\.git)?\"" "$nuspec" || fallo "$id: the .nuspec does not have the repository $URL_PUBLICA"
  grep -o -E '(<projectUrl>| url=")[^<"]*' "$nuspec" | grep -v -q -F "$URL_PUBLICA" && fallo "$id: the .nuspec has another URL"

  encontrados="$(grep -r -a -l -i -E "$PROHIBIDO" "$dir" || true)"
  if [ -n "$encontrados" ]; then
    for f in $encontrados; do
      fallo "$id: forbidden content in ${f#"$dir"/}: $(grep -a -o -i -E "$PROHIBIDO" "$f" | sort -u | tr '\n' ' ')"
    done
  fi
  # Font Awesome has icons with that name.
  nombres="$(grep -r -a -l -i 'phoenix' "$dir" | grep -v '/fontawesome/' || true)"
  [ -z "$nombres" ] || fallo "$id: name of the removed theme in $(printf '%s' "$nombres" | tr '\n' ' ')"
  echo "Audited $id $VERSION"
done

if [ "$errores" -gt 0 ]; then
  echo "Audit of the public packages: $errores error(s). Nothing is published on nuget.org."
  exit 1
fi
echo "Audit of the public packages: OK."
