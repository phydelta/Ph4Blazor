# ADR-012 · Maps with Leaflet 1.9 (UMD) loaded by injecting a `<script>`, and Blazor popups moved by JS

- **Status:** Proposed (2026-11-12, issue #37)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Builds on:** [ADR-003](ADR-003-javascript-replacement.md) (Leaflet is wrapped in `Integrations.Maps`) and
  [ADR-004](ADR-004-packaging.md) (optional package).

## Context

The Phoenix theme template draws its maps (the e-commerce dashboard and the compare-hotels page) with Leaflet 1.9,
`leaflet.markercluster` and `leaflet.tilelayer.colorfilter`, loaded as global `<script>` tags. For
`Ph4Blazor.Integrations.Maps` we have to decide:

1. **How to load Leaflet from a placed JS module**, under the strict CSP of `docs/csp.md` (no CDN, no inline, no
   `eval`). Leaflet 1.9 is distributed as UMD (it defines `window.L`) and also as ESM (`leaflet-src.esm.js`). Leaflet 2
   is pure ESM, but in November 2026 it is still in beta (`2.0.0-beta.3` on npm). The two plugins are UMD and **extend
   the global `L` object** (`L.markerClusterGroup`, `L.TileLayer.include`); they do not work with Leaflet 2, and the
   namespace of an ESM is immutable, so they do not work with the ESM build of 1.9 either unless it is copied to a
   global.
2. **How to use a `RenderFragment` as popup content** without breaking Blazor's *diffing*: Leaflet expects an HTML
   string or a node that it inserts into its own DOM.

## Decision

1. **Leaflet 1.9.4 UMD injected once.** `scripts/actualizar-leaflet.mjs` copies into the package (versioned, no npm in
   the build) `leaflet.js`, `leaflet.css` and `images/`, `leaflet.markercluster.js` with its two style sheets, and the
   global build of `leaflet.tilelayer.colorfilter` 2.0.0, with their licenses. `LeafletMap.razor.js` (a placed module,
   imported on the first interactive render) injects into `<head>` the `<script>` tags (Leaflet first, then the
   plugins, `async = false`) and the `<link>` tags from the application's own origin, marked with `data-p4b-leaflet`
   and a shared promise: they load once even if there are several maps, and they are reused if the module is imported
   with another URL (`MapStaticAssets` fingerprint). `script-src 'self'` (or `'strict-dynamic'`: scripts created by a
   trusted script are allowed) and `style-src 'self'` are enough. Leaflet 2 is ruled out until it is stable and the
   plugins support it; the change would stay inside the module (the .NET API does not expose anything from Leaflet).
2. **Popups: Blazor content is moved, not copied.** The component renders each `PopupTemplate` into a hidden store
   (`<div hidden>`), in a slot of its own per marker (`@key` = `MapMarker.Id`) whose **only child** is the content.
   When the popup opens, the module moves that child into the popup container (a `<div>` created by JS, the one Leaflet
   receives); when it closes, it returns it to its slot. Blazor applies content changes by reference to the element,
   wherever it is, and never inserts or removes siblings in the slot (there is only one child, fixed), so its logical
   tree stays consistent. If the marker disappears with the popup open, Blazor removes the slot and the module discards
   the content. Blazor events keep working (they are delegated on the document, and Leaflet 1.9 does not stop `click`
   on popups; it does stop `mousedown`, `touchstart`, `dblclick`, `contextmenu` and the wheel). A `ResizeObserver`
   resizes the popup if the content changes size.
   - Ruled out: **copying the HTML** (`innerHTML`/`cloneNode`) — it loses the events and requires syncing every change;
     and **an HTML string** as the only option — HTML injection and no components. Without a template,
     `MapMarker.Popup` is passed as **text** (`textContent`).
   - Ruled out: a Blazor-own popup positioned above the map — we would have to reimplement Leaflet's anchoring,
     *autopan* and zoom animation.
3. **The Leaflet container is an inner `<div>`** whose markup Blazor does not change again (Leaflet adds classes,
   `tabindex` and children); `Class`, `Style` and the consumer's attributes go on the outside (`role="region"`).
4. **Styles in the package's isolated CSS** (`LeafletMap.razor.css`, `::deep`), derived from third-party styles (see
   THIRD-PARTY-NOTICES.md), with the `--p4b-theme-*` variables and, as a fallback, `--bs-*`: they work with both themes
   and follow dark mode. Unlike the Phoenix theme template, **the attribution is not hidden** (OpenStreetMap requires
   it). `IStyleProvider` only provides `LeafletMap()` and `LeafletMapStatic()`.
5. **Theme**: the tile color filter is decided by .NET with `ThemeState.IsDark` (`Changed` event) and applied with
   `updateColorFilter` (CSSOM).

## Consequences

- No npm dependencies in the build; updating means running the script, reviewing the diff and the versions in
  `THIRD-PARTY-NOTICES.md`.
- The tiles come from another origin: the CSP `img-src` must allow the layer's server (documented in `docs/csp.md`).
  The demo adds OpenStreetMap and CARTO to its strict policy.
- A `window.L` of another version loaded by the application is reused if it is 1.x (the plugins are loaded on top).
- In Static SSR there is no map: a container with `StaticContent`.
