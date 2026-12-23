# Phydelta.Ph4Blazor.Integrations.Diagrams

Optional `Phydelta.Ph4Blazor` integration with **Mermaid** (bundled in the package: no CDN or npm). The
`MermaidDiagram` component renders flowcharts, sequence, class, state, entity-relationship, Gantt, pie, mindmap,
timeline and other diagrams from their text, styled by the active theme (light/dark). Requires interactivity (Server,
WebAssembly or Auto); in Static SSR it shows the diagram source in a `<pre>`.

```razor
@using Phydelta.Ph4Blazor.Integrations.Diagrams

<MermaidDiagram Definition="@_source" Title="Sign-up flow" ShowToolbar="true"
                OnNodeClick="OnNode" OnError="OnError" />

@code {
    private string _source = """
        flowchart LR
          A[Start] --> B{Valid data?}
          B -- Yes --> C[Save customer]
          B -- No --> D[Show errors]
        """;

    private void OnNode(MermaidNodeClickEventArgs e) => Console.WriteLine($"{e.NodeId}: {e.Text}");
    private void OnError(MermaidErrorEventArgs e) => Console.WriteLine($"Line {e.Line}: {e.Message}");
}
```

- **Live editing**: changes to `Definition` are re-rendered after `RenderDelay` (300 ms by default). A syntax error
  keeps the last valid diagram and shows the error (with its line) below it; `OnError` reports it.
- **Theme**: `Theme="MermaidTheme.Auto"` (default) takes colors and font from `--p4b-theme-*` (falling back to
  `--bs-*`) and follows light/dark. Override any Mermaid `base` theme variable with a `--p4b-mermaid-*` custom property
  (e.g. `--p4b-mermaid-primary-color`, `--p4b-mermaid-line-color`) or with `ThemeVariables`. Mermaid's own themes are
  also available (`Default`, `Neutral`, `Dark`, `Forest`, `Base`).
- **Node clicks**: with `OnNodeClick`, nodes become focusable buttons (Enter/Space) and you get the node id from the
  diagram text (`A` for `A[Start]`), the SVG element id, the label and the diagram type.
- **Large diagrams**: `Zoomable="true"` puts the diagram inside a `ZoomPanViewer` (zoom, pan, full screen); `Height`
  sets its height.
- **Export**: `ShowToolbar="true"` (copy code, download SVG, download PNG), or `GetSvgAsync`, `DownloadSvgAsync`,
  `DownloadPngAsync` and `CopyDefinitionAsync`.
- **Accessibility**: `role="img"` named by `Title` (or the diagram's `accTitle`) and described by `Description` (or
  `accDescr`).
- **Security and CSP**: Mermaid runs with `securityLevel: 'strict'` (no HTML or scripts in labels, no Mermaid `click`
  callbacks) and SVG text labels. Works with a strict Content Security Policy (`style-src 'self'`) **without nonces**:
  the styles Mermaid injects are moved to adopted stylesheets (CSSOM).
- **Configuration written in the diagram**: a `%%{init: …}%%` directive or `config` in the frontmatter cannot change
  the protected keys: Mermaid's own (`securityLevel`, `maxTextSize`, `maxEdges`…) plus `htmlLabels`, `dompurifyConfig`,
  `themeCSS`, `fontFamily`, `altFontFamily` and `logLevel` (at any depth, so `flowchart.htmlLabels` too). Add more with
  `MermaidDiagramOptions.SecureKeys`. For untrusted text (written by users or agents), `AllowDiagramConfiguration="false"`
  (per component or global) ignores directives and frontmatter configuration completely, keeping the frontmatter
  `title`.
- **Not included**: the ELK layout engine (elkjs is EPL-2.0). Mermaid 12 lays out with ELK by default, so the
  component uses `dagre` (Mermaid's classic layout); a diagram can ask for `layout: layered`. To use ELK, host the ESM
  build of `@mermaid-js/layout-elk` in your app (e.g. `node scripts/actualizar-mermaid-elk.mjs --destino
  wwwroot/lib/mermaid-layout-elk` from the Ph4Blazor repository, or copy it from npm) and register it; complying with its
  license is then up to the application:

  ```csharp
  builder.Services.AddPh4Blazor()
      .AddMermaidDiagrams(o =>
      {
          o.LayoutLoaders.Add("lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js");
          o.Layout = "elk";                     // or Layout="elk" on a single MermaidDiagram
          o.AllowDiagramConfiguration = false; // optional: untrusted text
          o.MaxEdges = 300;                     // optional limits: MaxTextSize, MaxEdges
      });
  ```
- **Theme provider**: `IMermaidStyleProvider` (an `IStyleProvider` extension with default implementations) lets a theme
  change the component classes.

Third-party licenses in `THIRD-PARTY-NOTICES.md` (Mermaid: MIT; its bundled dependencies: MIT, ISC, BSD-3-Clause,
Apache-2.0 and Unlicense).
