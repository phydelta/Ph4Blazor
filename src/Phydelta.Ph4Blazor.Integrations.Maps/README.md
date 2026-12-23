# Phydelta.Ph4Blazor.Integrations.Maps

Optional integration of `Phydelta.Ph4Blazor` with **[Leaflet](https://leafletjs.com)**: `LeafletMap`, a map
with tile layers (OpenStreetMap by default), markers with Blazor popups, clustering
(`leaflet.markercluster`) and a tile color filter that follows the theme's light/dark mode
(`leaflet.tilelayer.colorfilter`). Mapbox and Google Maps are out of scope.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.Maps
```

```razor
@* _Imports.razor *@
@using Phydelta.Ph4Blazor.Integrations.Maps
```

Nothing needs to be registered and no scripts or stylesheets need to be linked: Leaflet 1.9.4, its plugins and its CSS
ship in the package (`_content/Phydelta.Ph4Blazor.Integrations.Maps/vendor/`) and the component loads them only once
per page from the same origin. The theme styles (controls, popups and clusters with the `--p4b-theme-*`/`--bs-*`
variables) are in the package's isolated CSS, which arrives with `{App}.styles.css`. They are customized with its own
`--p4b-leaflet-*` variables (`-bg`, `-bar-bg`, `-popup-bg`, `-color`, `-border-color`, `-radius`, `-control-margin`,
`-cluster-small-rgb`…, defined on `.p4b-leaflet-map` or on an ancestor; see the header of `LeafletMap.razor.css`) and,
for the tile filter, with `--p4b-leaflet-filter-dark` and `--p4b-leaflet-filter-light` (space-separated filters), which
replace `MapColorFilters.Dark`/`Light` when those values are used. The `MapColorFilters` values are an original design
of the package.

## Usage

```razor
<LeafletMap Markers="stores" Cluster="true" Center="new LatLng(40.4168, -3.7038)" Zoom="6"
            PopupMinWidth="180" Class="h-100" OnMarkerClick="Select" OnMoveEnd="v => view = v">
  <PopupTemplate>
    <h6 class="mb-1">@context.Title</h6>
    <p class="m-0 text-body-quaternary">@context.Popup</p>
  </PopupTemplate>
  <StaticContent>Store map (requires interactivity).</StaticContent>
</LeafletMap>

@code {
    MapMarker[] stores =
    [
        new("madrid", new LatLng(40.4168, -3.7038)) { Title = "Madrid", Popup = "Gran Vía 1" },
        new("sevilla", new LatLng(37.3891, -5.9845)) { Title = "Sevilla", Popup = "Avenida de la Constitución 20" },
    ];
    MapViewEventArgs? view;
}
```

| Parameter | What it does |
|---|---|
| `Center`, `Zoom`, `MinZoom`, `MaxZoom`, `ZoomSnap` | View. Changing `Center`/`Zoom` moves the map (unless it is the view the map itself has just reported). |
| `TileLayer` / `TileLayers` | Tile layer (`MapTileLayer`: URL template, mandatory attribution, subdomains, zoom). Defaults to `MapTileLayer.OpenStreetMap`. With several, a layer control. |
| `Markers`, `MarkerIcon` | Markers (`MapMarker`: unique `Id`, `Position`, `Title`, `Popup` as text, `Icon`, `Data`). Pass a new collection to update them: only the ones that change are updated. |
| `PopupTemplate`, `PopupMinWidth` | Popup rendered by Blazor (`RenderFragment<MapMarker>`), with events and state. |
| `Cluster`, `ClusterOptions` | Marker clustering. |
| `FollowTheme`, `DarkColorFilter`, `LightColorFilter` | Tile filter based on `ThemeState` (by default `MapColorFilters.Dark` in dark mode and none in light mode). |
| `ZoomControl`, `ScrollWheelZoom`, `Keyboard` | Interaction. |
| `AriaLabel`, `ZoomInLabel`, `ZoomOutLabel`, `CloseLabel` | Texts (localized by default: "Map", "Zoom in", "Zoom out", "Close"). |
| `StaticContent` | What is shown in Static SSR. |
| `OnClick`, `OnMarkerClick`, `OnMoveEnd`, `OnZoomEnd`, `OnReady` | Events (with the point, the marker or the view: center, zoom and bounds). |

Methods: `SetViewAsync`, `FitBoundsAsync` (with `LatLngBounds.FromPoints`) and `InvalidateSizeAsync`; `View` returns
the last view.

### Blazor popups

Each template is rendered in a hidden store, in a dedicated slot per marker with a single child; the JS module moves
that child into the Leaflet popup while it is open and returns it to its slot when it closes. Blazor updates the
content by reference and never inserts siblings next to it, so *diffing* does not break and clicks work inside the
popup (Leaflet stops `mousedown`, `dblclick`, `contextmenu` and the wheel in the popup). Without a template,
`MapMarker.Popup` is shown as text, never as HTML.

### Size

The container is at least 300 px high (`--p4b-leaflet-map-min-height`). Give it another height with a class (`h-100`
inside a parent with a height) or with the variable. The map readjusts itself whenever the container size changes.

## Tiles, attribution and CSP

Tiles are requested from the layer's server: the `img-src` of your Content Security Policy must allow it (for
example `img-src 'self' data: https://tile.openstreetmap.org`). OpenStreetMap attribution is **mandatory** and the
component always shows it, even if the theme hides it. Tiles from `tile.openstreetmap.org` have a
[usage policy](https://operations.osmfoundation.org/policies/tiles/) that does not allow heavy traffic: in production
use your own server or a provider. Everything else (scripts, stylesheets, icons) comes from the same origin and Leaflet
positions everything via CSSOM, so the recommended policy in `docs/csp.md` is enough.

## Render modes

Leaflet is JavaScript: **the map requires interactivity**. In Static SSR the container is rendered with `StaticContent`
and without controls; during prerendering, the empty container (the map appears when interactivity starts).

Leaflet (BSD-2-Clause) and plugin (MIT) licenses are in `THIRD-PARTY-NOTICES.md`; they are updated with
`node scripts/actualizar-leaflet.mjs`.
