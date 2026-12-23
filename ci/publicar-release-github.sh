#!/bin/sh
# Creates (or updates) the GitHub release of the tag, with the annotated tag message as notes and the public
# packages (.nupkg and .snupkg) attached. Idempotent: it can be re-run.
# Requires: GH_TOKEN, GITHUB_REF_NAME, GITHUB_REPOSITORY and the GitHub CLI (gh).
set -eu

ETIQUETA="${GITHUB_REF_NAME:?GITHUB_REF_NAME is missing}"
: "${GITHUB_REPOSITORY:?GITHUB_REPOSITORY is missing}"
: "${GH_TOKEN:?GH_TOKEN is missing}"
PAQUETES="${SALIDA_PAQUETES:-artifacts/nupkg}"
LISTA="$(dirname "$0")/paquetes-publicos.txt"
VERSION="${ETIQUETA#v}"

ADJUNTOS=""
for id in $(grep -v -E '^\s*(#|$)' "$LISTA"); do
  for ext in nupkg snupkg; do
    f="$PAQUETES/$id.$VERSION.$ext"
    [ -f "$f" ] || { echo "Missing $f."; exit 1; }
    ADJUNTOS="$ADJUNTOS $f"
  done
done

NOTAS="$(mktemp)"
git for-each-ref --format='%(contents)' "refs/tags/$ETIQUETA" > "$NOTAS"
case "$ETIQUETA" in *-*) PRE="--prerelease" ;; *) PRE="" ;; esac

if gh release view "$ETIQUETA" --repo "$GITHUB_REPOSITORY" >/dev/null 2>&1; then
  echo "Release $ETIQUETA already exists: updating it."
  # shellcheck disable=SC2086
  gh release edit "$ETIQUETA" --repo "$GITHUB_REPOSITORY" --title "$ETIQUETA" --notes-file "$NOTAS" $PRE
  # shellcheck disable=SC2086
  gh release upload "$ETIQUETA" --repo "$GITHUB_REPOSITORY" --clobber $ADJUNTOS
else
  # shellcheck disable=SC2086
  gh release create "$ETIQUETA" --repo "$GITHUB_REPOSITORY" --verify-tag --title "$ETIQUETA" \
    --notes-file "$NOTAS" $PRE $ADJUNTOS
fi
echo "Release $ETIQUETA published with $(echo "$ADJUNTOS" | wc -w) files."
