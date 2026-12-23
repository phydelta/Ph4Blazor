# Ph4Blazor

Library of native **Blazor** components (Bootstrap 5.3) with **styling separated from behavior**: the components do not
include CSS, and the look comes from an interchangeable theme package. There are two themes: the **Phoenix theme**
(`Phydelta.Ph4Blazor.Themes.Phoenix`) and the **Bootstrap theme** (`Phydelta.Ph4Blazor.Themes.Bootstrap`).

See the [architecture decisions](docs/decisions/README.md) and the [CHANGELOG](CHANGELOG.md).

> **New names.** Since 1.0.0 the packages, assemblies and namespaces are called `Phydelta.Ph4Blazor[.X]`
> ([ADR-015](docs/decisions/ADR-015-license-and-publishing.md)); before that, `Ph4Blazor[.X]`
> ([ADR-014](docs/decisions/ADR-014-rebranding-ph4blazor.md)). The equivalences are listed in the [CHANGELOG](CHANGELOG.md).

## Installation

The public packages are on [nuget.org](https://www.nuget.org/packages?q=Phydelta.Ph4Blazor) (MIT license):

```sh
dotnet add package Phydelta.Ph4Blazor
dotnet add package Phydelta.Ph4Blazor.Themes.Bootstrap
```

## Packages

| Package | Contents | Where |
|---|---|---|
| `Phydelta.Ph4Blazor` | Components, layout, forms, tables and services (no theme CSS) | nuget.org |
| `Phydelta.Ph4Blazor.Icons` | `Icon` component, Feather (SVG) and FontAwesome (webfont) | nuget.org |
| `Phydelta.Ph4Blazor.Themes.Phoenix` | Phoenix theme: compiled CSS (light/dark, RTL), `AddPhoenixTheme()`, `<ThemeHead />`, Nunito Sans font, logo and avatars | nuget.org (with the next version) |
| `Phydelta.Ph4Blazor.Themes.Bootstrap` | Bootstrap 5.3 unmodified + compat layer | nuget.org |
| `Phydelta.Ph4Blazor.Charts` | Charts with Apache ECharts | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.QuickGrid` | `QuickGrid` (Microsoft) and its pagination with the theme's look; sort and page in the URL, also in Static SSR | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.CodeEditor` | `CodeEditor`: text editor with highlighting (Markdown, YAML, JSON) on bundled CodeMirror 6, autocompletion from C# and diagnostics | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.Diagrams` | `MermaidDiagram`: Mermaid diagrams (flowchart, sequence, class, state, ER, Gantt…) from their text, with the light/dark theme and the strict CSP without nonce | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.Calendar` | `EventCalendar`: event calendar with FullCalendar 6 (included in the package) and the theme's look | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.Gantt` | `GanttChart`: Gantt chart with DHTMLX Gantt Community Edition (MIT, included in the package): hierarchy, milestones, dependencies, scales and drag with cancelable events | nuget.org (with the next version) |
| `Phydelta.Ph4Blazor.Integrations.Editor` | `TinyMceEditor`: rich text editor with TinyMCE 8 (hosted by the application; GPL or commercial) | nuget.org |
| `Phydelta.Ph4Blazor.Integrations.Maps` | `LeafletMap`: maps with Leaflet, clusters and a dark filter according to the theme | nuget.org |

## Structure

- `Ph4Blazor.slnx` — solution; `src/` (packable libraries), `tests/` and `samples/`.
- `Directory.Build.props` — single version (`<Version>`) and common options (nullable, warnings as errors, XML
  documentation, deterministic build); `src/Directory.Build.props` adds the NuGet metadata, the `.snupkg` and
  `IsTrimmable`/`IsAotCompatible`.
- `Directory.Packages.props` — centrally managed package versions. `global.json` pins the SDK to 11.0.x.
- `docs/` — [work plan](docs/migration-plan.md), [architecture decisions](docs/decisions/README.md),
  [workflow](docs/workflow.md), [DEV environment in Docker](docs/docker.md),
  [Content Security Policy](docs/csp.md) and [migration guide from the Phoenix theme HTML](docs/migrating-from-phoenix.md).
- `.github/workflows/` — CI (PR) and Release (`v*` tags → nuget.org with Trusted Publishing + GitHub release).
- [CONTRIBUTING.md](CONTRIBUTING.md) and [SECURITY.md](SECURITY.md) — how to contribute and how to report vulnerabilities.
- `ci/`, `scripts/` — scripts used by the workflows and for repository configuration.

## Build

Requires the .NET 11 SDK.

```sh
sh ci/build-y-test.sh   # restore, build, test and pack (packages in artifacts/nupkg)
```

## Demo

`samples/Phydelta.Ph4Blazor.Demo` (server) + `samples/Phydelta.Ph4Blazor.Demo.Client` (WebAssembly) is a Blazor Web
App that serves as living documentation and as a test bench for the render modes: Static SSR by default, and a
selector in the header that switches between Static SSR, Server, WebAssembly and Auto (no page sets `@rendermode`;
see `docs/render-modes.md`).
It references the library and theme projects (not the packages) and is not packed.

```sh
dotnet run --project samples/Phydelta.Ph4Blazor.Demo        # http://localhost:5041
dotnet watch --project samples/Phydelta.Ph4Blazor.Demo      # with hot reload
docker compose up -d --build                            # DEV environment in Docker Desktop → http://localhost:5080
```

Manual tests are done in the Docker DEV environment: see [docs/docker.md](docs/docker.md).

## License

[MIT](LICENSE.txt), Copyright (c) 2026 Phydelta LTD, including the Phoenix theme, rewritten from scratch in #119 (ADR-019).
Each package lists the third-party material it includes in its `THIRD-PARTY-NOTICES.md`.
