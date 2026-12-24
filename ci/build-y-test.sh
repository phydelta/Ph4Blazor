#!/bin/sh
# Restores, builds, tests and packs the solution. Used by CI and Release; it can be run locally.
# Optional variables: CONFIGURACION (Release), SALIDA_PAQUETES (artifacts/nupkg).
set -eu

CONFIGURACION="${CONFIGURACION:-Release}"
SALIDA_PAQUETES="${SALIDA_PAQUETES:-artifacts/nupkg}"

SOLUCION="$(ls ./*.slnx ./*.sln 2>/dev/null | head -n 1 || true)"
if [ -z "$SOLUCION" ]; then
  echo "There is no solution yet (*.slnx / *.sln): nothing to build."
  exit 0
fi
echo "Solution: $SOLUCION ($CONFIGURACION)"

dotnet --info | head -n 20
rm -rf TestResults
dotnet restore "$SOLUCION"
dotnet build "$SOLUCION" -c "$CONFIGURACION" --no-restore
# Microsoft.Testing.Platform (global.json): .trx results and Cobertura coverage (coverlet) in TestResults/.
# One test assembly at a time: with the unit tests on two target frameworks (#12), running them together takes the CPU of
# the CI runner from the tests that measure time.
dotnet test --solution "$SOLUCION" -c "$CONFIGURACION" --no-build --max-parallel-test-modules 1 --results-directory TestResults \
  --report-xunit-trx --coverlet --coverlet-output-format cobertura
rm -rf "$SALIDA_PAQUETES"
dotnet pack "$SOLUCION" -c "$CONFIGURACION" --no-build -o "$SALIDA_PAQUETES"
ls -l "$SALIDA_PAQUETES" 2>/dev/null || true
