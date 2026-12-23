#!/bin/sh
# Publishes to nuget.org ONLY the packages in ci/paquetes-publicos.txt (ADR-015, #117), with their .snupkg.
# It first runs ci/auditar-paquetes.sh again. Idempotent (--skip-duplicate): it can be re-run.
#
# NUGET_API_KEY: the short-lived key that NuGet/login gives with Trusted Publishing (ADR-021). Without it the script
# fails: a release always publishes on nuget.org.
set -eu

PAQUETES="${SALIDA_PAQUETES:-artifacts/nupkg}"
LISTA="$(dirname "$0")/paquetes-publicos.txt"
FUENTE="https://api.nuget.org/v3/index.json"

if [ -z "${NUGET_API_KEY:-}" ]; then
  echo "NUGET_API_KEY is not set: check the Trusted Publishing step (NuGet/login) and the NUGET_USER variable." >&2
  exit 1
fi

sh "$(dirname "$0")/auditar-paquetes.sh" "$PAQUETES"

VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | head -n 1)"
for id in $(grep -v -E '^\s*(#|$)' "$LISTA"); do
  # dotnet nuget push also uploads the .snupkg next to the .nupkg.
  dotnet nuget push "$PAQUETES/$id.$VERSION.nupkg" --source "$FUENTE" --api-key "$NUGET_API_KEY" --skip-duplicate
done
echo "Published on nuget.org: $(grep -c -v -E '^\s*(#|$)' "$LISTA") packages ($VERSION)."
