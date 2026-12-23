# ADR-015 · MIT license and publishing the packages on nuget.org

- **Status:** Accepted (2026-12-06, issue #112). **Modified by [ADR-019](ADR-019-own-phoenix-theme.md)**: the Phoenix
  theme is rewritten without template material, moves to the MIT license and is published on nuget.org. **And by
  [ADR-021](ADR-021-github-repository.md)**: the code is public on GitHub and the packages are published with Trusted
  Publishing.
- **Modifies:** [ADR-004](ADR-004-packaging.md) in its distribution (private feed → nuget.org for the public packages)
  and in the package names; the split into packages does not change.
- **Related:** [ADR-014](ADR-014-rebranding-ph4blazor.md) (names, membership rule for "Phoenix").
- **Execution:** #113 (names), #114 (audit), #115 (license and metadata), #116 (demo), #117 (release), #118 (1.0.0).
  Postponed to v-next: #119, #120, #121, #122.

## Context

Ph4Blazor is private software ("All rights reserved") and its packages are only on the NuGet feed of the Gitea, which
is served over `http://` inside the local network. S-Brain, a public GitHub project, is going to build its website on
Ph4Blazor with the Bootstrap theme: its CI and its Docker image are built outside the local network and cannot restore
the packages, and the current license does not allow redistributing them either.

#109 proposed opening the whole project on GitHub, but today that is not possible:

1. `Ph4Blazor.Themes.Phoenix` contains the copy of the SCSS of the commercial Phoenix v1.23.0 template from ThemeWagon
   (`Styles/theme/` and derived partials in `Styles/ph4blazor/`), its compiled CSS and its images. ThemeWagon's license
   does not allow redistributing it. Changing the name (ADR-014) does not change the origin of the material.
2. The demo uses images from the template (`samples/Ph4Blazor.Demo/wwwroot/img/ph/`). Resolved in #120: own SVG images
   (`samples/Phydelta.Ph4Blazor.Demo/IMAGES.md`).
3. The git history contains the complete template (`vendor/phoenix-v1.23.0/`, removed in #97) and internal addresses.

The rest of the packages have not contained template material since R7 (#97); #114 verifies it before publishing.

## Decision

### License

- **MIT**, holder **Phydelta LTD**: `Copyright (c) 2026 Phydelta LTD`.
- It applies to all the code in the repository **except** `src/Phydelta.Ph4Blazor.Themes.Phoenix/`, which keeps its own
  license: private to Phydelta LTD, with the ThemeWagon material under its commercial license.
- MIT is compatible with the dependencies included in the packages: Bootstrap, Feather, Font Awesome Free (icons
  CC BY 4.0, fonts OFL, code MIT), Floating UI, CodeMirror and FullCalendar (MIT), Apache ECharts (Apache-2.0) and
  Leaflet (BSD-2-Clause). TinyMCE (GPLv2+ or commercial) is **not** included: the application hosts it and chooses its
  license (ADR-010). Each package declares it in its `THIRD-PARTY-NOTICES.md`.

### What is published and where

| Package (ID on nuget.org) | nuget.org | Private feed |
|---|---|---|
| `Phydelta.Ph4Blazor` | Yes | Yes |
| `Phydelta.Ph4Blazor.Icons` | Yes | Yes |
| `Phydelta.Ph4Blazor.Charts` | Yes | Yes |
| `Phydelta.Ph4Blazor.Themes.Bootstrap` | Yes | Yes |
| `Phydelta.Ph4Blazor.Integrations.Calendar` / `.CodeEditor` / `.Diagrams` / `.Editor` / `.Maps` / `.QuickGrid` | Yes | Yes |
| `Phydelta.Ph4Blazor.Themes.Phoenix` | **No** (until #119) | Yes |

- The list of nuget.org packages is **explicit** in the release script: a new package is not published outside until
  it is added to the list.
- The source code stays in the private Gitea. The public GitHub repository, with a new history, is postponed until the
  Phoenix theme and the demo images are rewritten (#119, #120, #121).
- While the code is not public, the packages do **not** carry `RepositoryUrl`, `PackageProjectUrl` or SourceLink (today
  they point to the internal Gitea). The build stays deterministic and the `.snupkg` files are published without local
  paths.

### Names

Organization prefix `Phydelta.*` (reserved on nuget.org), to host more libraries in the future:
`Ph4Blazor[.X]` → `Phydelta.Ph4Blazor[.X]`.

**The `PackageId`, the assembly, the root namespace and the project change at the same time**, so that they match:

| Element | Before | After |
|---|---|---|
| Projects and folders | `src/Ph4Blazor[.X]/Ph4Blazor[.X].csproj` | `src/Phydelta.Ph4Blazor[.X]/Phydelta.Ph4Blazor[.X].csproj` (also tests and demo) |
| Package and assembly | `Ph4Blazor[.X]` | `Phydelta.Ph4Blazor[.X]` |
| Namespaces | `Ph4Blazor[.X]` | `Phydelta.Ph4Blazor[.X]` (`@using Phydelta.Ph4Blazor`) |
| Static assets | `_content/Ph4Blazor[.X]/…` | `_content/Phydelta.Ph4Blazor[.X]/…` (SDK default, `_content/$(PackageId)`) |
| Types and methods | `Ph4ComponentBase`, `AddPh4Blazor`, `Ph4BlazorOptions`… | **unchanged** |
| CSS prefix, cookie and `localStorage` | `p4b-`, `ph4blazor-theme` | **unchanged** |
| Product, solution and repository | Ph4Blazor, `Ph4Blazor.slnx`, `phydelta/Ph4Blazor` | **unchanged** |

This way the package name, the assembly name and the `@using` are the same, as in the rest of the .NET ecosystem. The
cost is another breaking change after ADR-014 (`@using`, `_content/…` paths), acceptable before the first public
release. The types do not change: the `Ph4` prefix is already our own.

The Phoenix theme is also renamed (`Phydelta.Ph4Blazor.Themes.Phoenix`), even though it stays only on the private feed,
so that all projects follow the same rule.

### Publishing

- From the `Release` workflow of the Gitea, whose runner has access to `api.nuget.org` (#117), in addition to the
  private feed.
- With a **temporary API key**: 30-day expiry, push permission only and the pattern `Phydelta.Ph4Blazor*`, stored as
  the secret `NUGET_API_KEY`. It is created just before the release and revoked afterwards. The option recommended by
  nuget.org, *Trusted Publishing*, requires GitHub Actions OIDC, which Gitea does not offer: it will be adopted when we
  move to GitHub (#121).
- Before the *push*, the CI checks the content of the public `.nupkg` files (#114): no template material
  (`themewagon`, `phoenix-v1`) and no internal addresses (`192.168.`). On nuget.org a version cannot be deleted, only
  unlisted.

### Version

The first version on nuget.org is **1.0.0**, with all the public packages at once. The 0.x versions remain only on the
private feed.

## Consequences

- Applications that used the private feed change `PackageReference`, `@using`/`using` and the `_content/…` paths from
  `Ph4Blazor.X` to `Phydelta.Ph4Blazor.X`, and no longer need `allowInsecureConnections` for the public packages. Types
  and methods do not change. The CHANGELOG records it as a migration guide.
- Whoever uses the Phoenix theme still needs the private feed, now for a single package, which depends on
  `Phydelta.Ph4Blazor` 1.0.0.
- `LICENSE.txt`, the metadata (`PackageLicenseExpression`), the README files of the packages and the
  `THIRD-PARTY-NOTICES.md` files are adjusted to this license (#115).
- Once published, a version cannot be withdrawn from nuget.org: an incomplete audit would be permanent. That is why the
  automatic check of #114 is part of the release workflow and is not optional.
- While the code is private, the nuget.org packages have no link to the code and no SourceLink debugging.
- ADR-004 becomes "Modified by ADR-015".
