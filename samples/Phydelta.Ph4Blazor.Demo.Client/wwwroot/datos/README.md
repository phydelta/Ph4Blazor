# Demo geographic data

GeoJSON outlines used by the maps page (`/graficos/mapas`) with `EChartMap.FromUrl`.

| File | Source |
|---|---|
| `mundo.json` | Natural Earth, *Admin 0 – Countries*, 1:110 m (`ne_110m_admin_0_countries.geojson`) |
| `eeuu.json` | Natural Earth, *Admin 1 – States, Provinces*, 1:110 m (`ne_110m_admin_1_states_provinces.geojson`, the 50 states and the District of Columbia) |

Downloaded from <https://github.com/nvkelso/natural-earth-vector> (`geojson` folder).

**License:** public domain. Natural Earth (<https://www.naturalearthdata.com/>) publishes its data without restrictions
of use or attribution requirements; it is credited as a courtesy. They are not the outlines of the reference template
(commercial material).

**How they were generated:** with a custom Node script (not included) that:

- keeps only the `name` property of each region: `NAME_LONG` for countries (e.g. "Russian Federation") and `name` for
  states (e.g. "New York"); the page's data uses those same names;
- rounds the coordinates to 2 decimals, removes repeated points after rounding and discards degenerate rings;
- in `eeuu.json`, moves Alaska (reduced to 35%) and Hawaii below the contiguous states, as in the usual maps of the
  US, so that the map is not tiny.

Size: `mundo.json` ≈ 170 KB (177 regions), `eeuu.json` ≈ 40 KB (51 regions).
