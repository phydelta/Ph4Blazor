#!/bin/sh
# Installs the .NET 10 runtime next to the .NET 11 SDK of the container (CI and Release): the packages also target
# net10.0 (#12) and their tests run on both. The SDK and the dotnet host of the image are not touched.
# Requires bash and wget. Locally, install the ASP.NET Core 10 runtime instead (CONTRIBUTING.md).
set -eu

GUION="$(mktemp)"
trap 'rm -f "$GUION"' EXIT
wget -q -O "$GUION" https://dot.net/v1/dotnet-install.sh
bash "$GUION" --channel 10.0 --runtime aspnetcore --skip-non-versioned-files \
  --install-dir "$(dirname "$(readlink -f "$(command -v dotnet)")")"
dotnet --list-runtimes | grep -q '^Microsoft.AspNetCore.App 10\.' || { echo "The .NET 10 runtime was not installed." >&2; exit 1; }
