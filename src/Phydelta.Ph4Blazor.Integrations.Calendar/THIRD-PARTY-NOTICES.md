# Third-party notices · Phydelta.Ph4Blazor.Integrations.Calendar

This package includes third-party material under its own licenses.

## FullCalendar 6.1.22 (Standard Bundle)

- Source: npm packages [`fullcalendar`](https://www.npmjs.com/package/fullcalendar) (core, daygrid, timegrid, list,
  multimonth and interaction) and [`@fullcalendar/core`](https://www.npmjs.com/package/@fullcalendar/core) (locales)
  (<https://fullcalendar.io>).
- Use: the minified global bundle `index.global.min.js`, served as
  `_content/Phydelta.Ph4Blazor.Integrations.Calendar/vendor/fullcalendar/fullcalendar.js` with `export default FullCalendar;`
  added at the end so it can be imported as an ES module; the locales, `locales-all.global.min.js`, as `locales-all.js`
  with `import FullCalendar from"./fullcalendar.js";` at the beginning; and the CSS that FullCalendar injects from JS,
  extracted to `fullcalendar.css` (with the icon font, which was in a `data:` URL, as `fcicons.ttf`). In the bundle the
  injection of the `<style>` is disabled (the function that creates it returns without doing anything) to comply with
  the strict CSP. The component's module (`EventCalendar.razor.js`) imports and links them.
- Update: `node scripts/actualizar-fullcalendar.mjs [--version 6.x.y]` (only branch 6).
- License: **MIT**. Copyright (c) 2021 Adam Shaw. Full text in `staticwebassets/vendor/fullcalendar/LICENSE.txt`.
