# Third-party notices · Phydelta.Ph4Blazor.Integrations.Maps

This package includes third-party material under its own licenses. Everything is served from the package's own origin
(`_content/Phydelta.Ph4Blazor.Integrations.Maps/vendor/…`) and is updated with `node scripts/actualizar-leaflet.mjs`.

## Leaflet 1.9.4

- Source: npm package [`leaflet`](https://www.npmjs.com/package/leaflet) (<https://leafletjs.com>).
- Use: the minified UMD build `dist/leaflet.js` (defines `window.L`), `dist/leaflet.css` and `dist/images/` (default marker
  and layers control icons), without changes except removing the `sourceMappingURL` comment. Served as
  `vendor/leaflet/`. The module `LeafletMap.razor.js` loads them by injecting a `<script>` and a `<link>` from the
  package's own origin.
- License: **BSD-2-Clause**. Copyright (c) 2010-2023, Volodymyr Agafonkin; Copyright (c) 2010-2011, CloudMade. Full text
  in `staticwebassets/vendor/leaflet/LICENSE.txt`.

## Leaflet.markercluster 1.5.3

- Source: npm package [`leaflet.markercluster`](https://www.npmjs.com/package/leaflet.markercluster)
  (<https://github.com/Leaflet/Leaflet.markercluster>).
- Use: `dist/leaflet.markercluster.js` (UMD, extends `window.L`), `dist/MarkerCluster.css` and
  `dist/MarkerCluster.Default.css`, without changes except a header with the version and the license. Served as
  `vendor/leaflet.markercluster/`.
- License: **MIT**. Copyright 2012 David Leaver. Full text in `staticwebassets/vendor/leaflet.markercluster/LICENSE.txt`.

## Leaflet.TileLayer.ColorFilter 2.0.0

- Source: npm package [`leaflet.tilelayer.colorfilter`](https://www.npmjs.com/package/leaflet.tilelayer.colorfilter)
  (<https://github.com/xtk93x/Leaflet.TileLayer.ColorFilter>).
- Use: the global build `dist/leaflet-tilelayer-colorfilter-global.min.js` (extends `L.TileLayer` with the `colorFilter`
  option and `updateColorFilter`), served as `vendor/leaflet.tilelayer.colorfilter/leaflet-tilelayer-colorfilter.js`
  with a header with the version and the license. It applies the filter through CSSOM (`style.filter`).
- License: **MIT**. Copyright (c) 2018-2025 Cláudio T. Kawakani. Full text in
  `staticwebassets/vendor/leaflet.tilelayer.colorfilter/LICENSE.txt`.
