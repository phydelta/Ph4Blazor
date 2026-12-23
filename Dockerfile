# Demo image (samples/Phydelta.Ph4Blazor.Demo + .Client) for the DEV environment in Docker Desktop.
# See docker-compose.yml and docs/docker.md.
#
# Build and start (from the repository root):
#   docker compose up -d --build        → http://localhost:5080
#
# The Dockerfile is at the root because the demo depends via ProjectReference on the src/ projects and on
# Directory.Build.props, Directory.Packages.props and global.json.

# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
ENV DOTNET_NOLOGO=1 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1
# git: SourceLink for the src/ projects (without .git in the context it only warns).
# nodejs/npm: SCSS pipeline of the Phoenix theme (Phydelta.Ph4Blazor.Themes.Phoenix, docs/styles.md); same as in CI.
RUN apk add --no-cache git nodejs npm icu-libs
WORKDIR /src

# npm dependencies of the SCSS pipeline in their own layer (only changes with package-lock.json). The build sees
# node_modules up to date and does not repeat `npm ci`.
COPY src/Phydelta.Ph4Blazor.Themes.Phoenix/package.json src/Phydelta.Ph4Blazor.Themes.Phoenix/package-lock.json src/Phydelta.Ph4Blazor.Themes.Phoenix/
RUN cd src/Phydelta.Ph4Blazor.Themes.Phoenix && npm ci --no-audit --no-fund

# Restore first, only the project files, to take advantage of the layer cache.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/Directory.Build.props src/
COPY src/Phydelta.Ph4Blazor/Phydelta.Ph4Blazor.csproj src/Phydelta.Ph4Blazor/
COPY src/Phydelta.Ph4Blazor.Icons/Phydelta.Ph4Blazor.Icons.csproj src/Phydelta.Ph4Blazor.Icons/
COPY src/Phydelta.Ph4Blazor.Themes.Phoenix/Phydelta.Ph4Blazor.Themes.Phoenix.csproj src/Phydelta.Ph4Blazor.Themes.Phoenix/Phydelta.Ph4Blazor.Themes.Phoenix.Scss.targets src/Phydelta.Ph4Blazor.Themes.Phoenix/
COPY src/Phydelta.Ph4Blazor.Themes.Bootstrap/Phydelta.Ph4Blazor.Themes.Bootstrap.csproj src/Phydelta.Ph4Blazor.Themes.Bootstrap/
COPY src/Phydelta.Ph4Blazor.Integrations.Editor/Phydelta.Ph4Blazor.Integrations.Editor.csproj src/Phydelta.Ph4Blazor.Integrations.Editor/
COPY src/Phydelta.Ph4Blazor.Integrations.CodeEditor/Phydelta.Ph4Blazor.Integrations.CodeEditor.csproj src/Phydelta.Ph4Blazor.Integrations.CodeEditor/
COPY src/Phydelta.Ph4Blazor.Integrations.Diagrams/Phydelta.Ph4Blazor.Integrations.Diagrams.csproj src/Phydelta.Ph4Blazor.Integrations.Diagrams/
COPY src/Phydelta.Ph4Blazor.Integrations.Gantt/Phydelta.Ph4Blazor.Integrations.Gantt.csproj src/Phydelta.Ph4Blazor.Integrations.Gantt/
COPY src/Phydelta.Ph4Blazor.Integrations.Maps/Phydelta.Ph4Blazor.Integrations.Maps.csproj src/Phydelta.Ph4Blazor.Integrations.Maps/

COPY src/Phydelta.Ph4Blazor.Integrations.Calendar/Phydelta.Ph4Blazor.Integrations.Calendar.csproj src/Phydelta.Ph4Blazor.Integrations.Calendar/
COPY src/Phydelta.Ph4Blazor.Integrations.QuickGrid/Phydelta.Ph4Blazor.Integrations.QuickGrid.csproj src/Phydelta.Ph4Blazor.Integrations.QuickGrid/

COPY src/Phydelta.Ph4Blazor.Charts/Phydelta.Ph4Blazor.Charts.csproj src/Phydelta.Ph4Blazor.Charts/
COPY samples/Directory.Build.props samples/
COPY samples/Phydelta.Ph4Blazor.Demo.Client/Phydelta.Ph4Blazor.Demo.Client.csproj samples/Phydelta.Ph4Blazor.Demo.Client/
COPY samples/Phydelta.Ph4Blazor.Demo/Phydelta.Ph4Blazor.Demo.csproj samples/Phydelta.Ph4Blazor.Demo/
RUN dotnet restore samples/Phydelta.Ph4Blazor.Demo/Phydelta.Ph4Blazor.Demo.csproj

COPY LICENSE.txt ./
COPY assets/ assets/
COPY src/ src/
COPY samples/ samples/
# Without --no-restore: the SDK only adds the package with blazor.web.js/blazor.server.js
# (Microsoft.AspNetCore.App.Internal.Assets) if it sees .razor components, and the previous restore only had
# the .csproj files. This second restore reuses the cache of the previous layer.
# Without .git in the context there is no data for SourceLink: it is disabled to avoid generating warnings.
RUN dotnet publish samples/Phydelta.Ph4Blazor.Demo/Phydelta.Ph4Blazor.Demo.csproj \
    -c Release \
    /p:UseAppHost=false \
    /p:EnableSourceLink=false \
    /p:EnableSourceControlManagerQueries=false \
    -o /app/publish

# ---------- Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS demo
WORKDIR /app
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    ASPNETCORE_HTTP_PORTS=8080
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./
USER $APP_UID
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -q -O /dev/null http://127.0.0.1:8080/ || exit 1
ENTRYPOINT ["dotnet", "Phydelta.Ph4Blazor.Demo.dll"]
