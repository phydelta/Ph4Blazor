# Ph4Blazor

[![CI](https://github.com/phydelta/Ph4Blazor/actions/workflows/ci.yml/badge.svg)](https://github.com/phydelta/Ph4Blazor/actions/workflows/ci.yml)
[![CodeQL](https://github.com/phydelta/Ph4Blazor/actions/workflows/codeql.yml/badge.svg)](https://github.com/phydelta/Ph4Blazor/actions/workflows/codeql.yml)
[![NuGet](https://img.shields.io/nuget/v/Phydelta.Ph4Blazor)](https://www.nuget.org/packages/Phydelta.Ph4Blazor)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE.txt)

Native **Blazor** components for **Bootstrap 5.3**, with the look kept apart from the behavior: the components ship no
theme CSS, and an interchangeable theme package decides how they look.

**[Live demo and documentation: ph4blazor.phydelta.net](https://ph4blazor.phydelta.net)**

<a href="https://ph4blazor.phydelta.net">
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/images/dashboard-dark.webp">
  <img src="docs/images/dashboard-light.webp" alt="E-commerce dashboard of the demo, built with Ph4Blazor components">
</picture>
</a>

## Features

- **Every render mode.** Static SSR, Interactive Server, Interactive WebAssembly and Auto, with and without
  prerendering. The components never set `@rendermode`, and what each one does without interactivity is
  [documented](docs/render-modes.md).
- **Two themes, or your own.** Plain Bootstrap or the Phoenix theme, both with light and dark mode and RTL. The CSS
  classes come from an `IStyleProvider` that you can override.
- **No `bootstrap.js`.** The behavior is written in C#, with small JavaScript modules loaded when they are needed.
- **Strict CSP.** Works without `'unsafe-inline'` or `'unsafe-eval'` in `script-src` ([recommended policy](docs/csp.md)).
- **Trimming and AOT.** The packages are marked as trimmable and AOT compatible.
- **Localized.** Built-in texts in English and Spanish, replaceable by [your own](docs/localization.md).

## Getting started

> **Coming from 1.x?** Version 2.0 renames part of the public API: follow the
> [migration guide](CHANGELOG.md#breaking-changes-migration-guide-from-1x-to-20-124-131).

Requires .NET 11. Install the components and a theme:

```sh
dotnet add package Phydelta.Ph4Blazor
dotnet add package Phydelta.Ph4Blazor.Themes.Bootstrap
```

Register them in `Program.cs` (also in the one of the WebAssembly client, if there is one):

```csharp
using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

builder.Services.AddPh4Blazor().AddBootstrapTheme();
```

Add the namespaces to `_Imports.razor`:

```razor
@using Phydelta.Ph4Blazor
@using Phydelta.Ph4Blazor.Themes.Bootstrap
```

And the theme to the `<head>` of `App.razor`, before your own stylesheets:

```razor
<ThemeHead />
```

Then use the components:

```razor
@page "/people"
@rendermode InteractiveServer

<Alert Color="Color.Info">Clicked @_count times.</Alert>
<Button Color="Color.Primary" OnClick="() => _count++">Click me</Button>

<DataTable Items="_people" PageSize="10" ShowSearch="true" Hover="true" SortMode="DataTableSortMode.Single">
  <PropertyColumn Property="p => p.Name" />
  <PropertyColumn Property="p => p.Email" />
</DataTable>

@code {
    private int _count;

    private readonly Person[] _people =
    [
        new("Ada", "ada@example.com"),
        new("Grace", "grace@example.com"),
    ];

    private sealed record Person(string Name, string Email);
}
```

To keep the user's theme choice in the prerendered HTML, see the
[Bootstrap theme](src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md).

## Packages

Install only the ones you use. They all share the same version.

| Package | Contents |
|---|---|
| [`Phydelta.Ph4Blazor`](src/Phydelta.Ph4Blazor/README.md) | Components, layout, forms, tables and services |
| [`Phydelta.Ph4Blazor.Themes.Bootstrap`](src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md) | Unmodified Bootstrap 5.3 plus a compatibility layer |
| [`Phydelta.Ph4Blazor.Themes.Phoenix`](src/Phydelta.Ph4Blazor.Themes.Phoenix/README.md) | The Phoenix theme: its own palette, font, logo and avatars |
| [`Phydelta.Ph4Blazor.Icons`](src/Phydelta.Ph4Blazor.Icons/README.md) | `Icon`: Feather (SVG) and Font Awesome Free (webfont) |
| [`Phydelta.Ph4Blazor.Charts`](src/Phydelta.Ph4Blazor.Charts/README.md) | `EChart`: charts with Apache ECharts |
| [`Phydelta.Ph4Blazor.Integrations.Calendar`](src/Phydelta.Ph4Blazor.Integrations.Calendar/README.md) | `EventCalendar`: event calendar with FullCalendar |
| [`Phydelta.Ph4Blazor.Integrations.CodeEditor`](src/Phydelta.Ph4Blazor.Integrations.CodeEditor/README.md) | `CodeEditor`: Markdown, YAML and JSON editor with CodeMirror |
| [`Phydelta.Ph4Blazor.Integrations.Diagrams`](src/Phydelta.Ph4Blazor.Integrations.Diagrams/README.md) | `MermaidDiagram`: diagrams from Mermaid text |
| [`Phydelta.Ph4Blazor.Integrations.Editor`](src/Phydelta.Ph4Blazor.Integrations.Editor/README.md) | `TinyMceEditor`: rich text with TinyMCE, which your application hosts (GPL or commercial license) |
| [`Phydelta.Ph4Blazor.Integrations.Gantt`](src/Phydelta.Ph4Blazor.Integrations.Gantt/README.md) | `GanttChart`: Gantt chart with DHTMLX Gantt Community Edition |
| [`Phydelta.Ph4Blazor.Integrations.Maps`](src/Phydelta.Ph4Blazor.Integrations.Maps/README.md) | `LeafletMap`: maps with Leaflet |
| [`Phydelta.Ph4Blazor.Integrations.QuickGrid`](src/Phydelta.Ph4Blazor.Integrations.QuickGrid/README.md) | Microsoft's `QuickGrid` with the look of the theme |

## Demo

The demo shows the components with their code, and lets you switch theme, language and render mode. Try it at
[ph4blazor.phydelta.net](https://ph4blazor.phydelta.net), or run it with the .NET 11 SDK and Node.js, or with Docker:

```sh
dotnet run --project samples/Phydelta.Ph4Blazor.Demo   # http://localhost:5041
docker compose up -d --build                           # http://localhost:5080
```

| Kanban board | Gantt chart |
|---|---|
| ![Kanban board with cards in four columns](docs/images/kanban.webp) | ![Gantt chart with dependencies between tasks](docs/images/gantt.webp) |

## Documentation

| Document | Contents |
|---|---|
| [Render modes](docs/render-modes.md) | What each component does in each render mode |
| [Theme](docs/theme.md) and [styles](docs/styles.md) | Light and dark mode, RTL, preferences and customization |
| [Forms](docs/forms.md) and [tables](docs/tables.md) | Inputs, validation, `DataTable` and QuickGrid |
| [Localization](docs/localization.md) | Languages and how to replace the texts |
| [Content Security Policy](docs/csp.md) | Recommended policy and how to apply it |
| [Migrating from the Phoenix theme HTML](docs/migrating-from-phoenix.md) | From the template's markup to components |
| [Architecture decisions](docs/decisions/README.md) | Why the library is the way it is |
| [Changelog](CHANGELOG.md) | Release history and migration guides |

## Contributing

Issues and pull requests are welcome: start with [CONTRIBUTING.md](CONTRIBUTING.md). To build, test and pack everything
as CI does (.NET 11 SDK and Node.js):

```sh
sh ci/build-y-test.sh
```

Report vulnerabilities in private, as described in [SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE.txt), Copyright (c) 2026 Phydelta LTD. Each package lists the third-party material it includes in its
`THIRD-PARTY-NOTICES.md`.
