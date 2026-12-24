# Architecture decision records (ADR)

Design decisions that condition all the components. Each ADR records the context, the decision and its
consequences. An accepted decision is not edited: if it changes, a new ADR is created that **supersedes** it, and the
old one's status is changed to "Superseded by ADR-00N".

| ADR | Decision | Status |
|---|---|---|
| [ADR-001](ADR-001-class-contract.md) | Class contract: Bootstrap 5.3 + our own extensions via `IStyleProvider` | Accepted (2026-11-01) |
| [ADR-002](ADR-002-render-modes.md) | Components without `@rendermode`, degradation in Static SSR, theme and layout from cookie in prerender | Accepted (2026-11-01) |
| [ADR-003](ADR-003-javascript-replacement.md) | JavaScript replacement: native, wrapped or discarded | Accepted (2026-11-01) |
| [ADR-004](ADR-004-packaging.md) | NuGet packages and private distribution of the second theme package | Accepted (2026-11-01); modified by ADR-015, ADR-019 and ADR-021 |
| [ADR-005](ADR-005-scope-1.0.md) | Scope of 1.0: components, layout and dashboard selection | Accepted (2026-11-01) |
| [ADR-006](ADR-006-carousels-and-galleries.md) | `Carousel`, `Lightbox` and `Scrollspy` native instead of Swiper, GLightbox and BigPicture (uncovered cases) | Accepted (2026-11-01) |
| [ADR-007](ADR-007-localization.md) | Internal texts in `.resx` resources (neutral Spanish + English) behind `IPh4Texts`, optional and replaceable; text parameters `string?` | Proposed (2026-11-11); modified by ADR-016 |
| [ADR-008](ADR-008-drag-and-drop.md) | Drag and drop (`SortableList`) with our own JS module of *pointer events* instead of HTML5 drag and drop or SortableJS; modifies ADR-003 at that point | Proposed (2026-11-11) |
| [ADR-009](ADR-009-echarts-charts.md) | Charts (`Charts`): our own *wrapper* of ECharts copied into the package, minimal typed options + JSON with a generated context, colors `var(--…)` and named functions resolved in the browser | Proposed (2026-11-12) |
| [ADR-010](ADR-010-tinymce-editor.md) | Editor (`Integrations.Editor`): our own wrapper of TinyMCE 8 over `InputBase`; the package does not include TinyMCE (the application hosts it and declares the GPL or commercial license) | Proposed (2026-11-12) |
| [ADR-011](ADR-011-fullcalendar-calendar.md) | Calendar: our own wrapper of FullCalendar 6 copied into the package as an ES module, toolbar in Blazor and no injected styles (strict CSP) | Proposed (2026-11-12) |
| [ADR-012](ADR-012-leaflet.md) | Maps (`LeafletMap`): Leaflet 1.9 UMD and its plugins copied into the package and injected as `<script>` tags from the own origin once; Blazor popups moved by JS into the Leaflet popup without breaking *diffing* | Proposed (2026-11-12) |
| [ADR-013](ADR-013-code-editor.md) | Code editor: CodeMirror 6 in an optional package, bundled with its own ESM bundle (esbuild, versioned) and base styles authorized with the CSP nonce | Proposed (2026-11-12) |
| [ADR-014](ADR-014-rebranding-ph4blazor.md) | Rebranding: the library is named Ph4Blazor (types with the `Ph4` prefix); naming rule replaced by ADR-022 | Accepted (2026-11-18) |
| [ADR-015](ADR-015-license-and-publishing.md) | MIT license (Phydelta LTD) except the second theme; public packages on nuget.org as `Phydelta.Ph4Blazor.*` (packages, assemblies and namespaces) from 1.0.0; code on GitHub postponed (published with ADR-021) | Accepted (2026-12-06); modified by ADR-019 and ADR-021 |
| [ADR-016](ADR-016-english-neutral-language.md) | English as the neutral language of the internal texts (`Ph4Texts.resx`); Spanish moves to `Ph4Texts.es.resx` (modifies ADR-007) | Accepted (2026-12-06) |
| [ADR-017](ADR-017-mermaid-elk-and-configuration.md) | `MermaidDiagram`: ELK is not in the package, the application hosts it and registers it (`LayoutLoaders`); configuration written in the diagram cannot change the protected keys and can be ignored altogether (`AllowDiagramConfiguration`) | Accepted (2026-12-06) |
| [ADR-018](ADR-018-application-texts.md) | The demo's own texts (and those of applications) in `.resx` per page (neutral English + `.es.resx`) with `IStringLocalizer<T>`, `TextosLocales` for the culture of `Ph4Culture`, markup with encoded arguments, `.One`/`.Other` plurals and a resource test (extends ADR-007) | Accepted (2026-12-19) |
| [ADR-019](ADR-019-own-theme.md) | Second theme written from scratch: Bootstrap with tokens + the shared `ph4blazor-compat` layer (modifies ADR-004 and ADR-015) | Superseded by ADR-022 |
| [ADR-020](ADR-020-gantt-chart.md) | Gantt chart: optional `Integrations.Gantt` package on DHTMLX Gantt Community Edition 10 (MIT, verified in the package); requires `style-src-attr 'unsafe-inline'`; implemented in #152 | Accepted (2026-12-20) |
| [ADR-021](ADR-021-github-repository.md) | Public repository `phydelta/Ph4Blazor` on GitHub with a new history, main repository (issues, pull requests, CI, releases); packages published with Trusted Publishing; documentation, issues and commits in English (modifies ADR-004 and ADR-015) | Accepted (2026-12-22) |
| [ADR-022](ADR-022-single-theme.md) | The Bootstrap theme is the only one until there are new themes of our own design; naming rule (supersedes ADR-019, modifies ADR-014) | Accepted (2026-12-24) |
| [ADR-023](ADR-023-theme-groups.md) | A theme is a base framework plus independent groups: palettes and typographies made only of `--p4b-theme-*` tokens, applied to Bootstrap by an opt-in layer | Accepted (2026-12-24) |

Origin: issue #5.
