# Third-party notices · Phydelta.Ph4Blazor.Themes.Phoenix

The theme is Ph4Blazor's own code (MIT license, the repository's), written from scratch in #119 without material from
any commercial template. It includes or compiles third-party material under these licenses:

## Bootstrap 5.3

- Source: npm package [`bootstrap`](https://www.npmjs.com/package/bootstrap) (<https://getbootstrap.com>).
- Use: the theme's SCSS (`scss/`) imports Bootstrap's. The compiled CSS (`staticwebassets/css/phoenix*.css`)
  contains Bootstrap with its license header.
- License: **MIT**.

  ```text
  The MIT License (MIT)

  Copyright (c) 2011-2025 The Bootstrap Authors

  Permission is hereby granted, free of charge, to any person obtaining a copy
  of this software and associated documentation files (the "Software"), to deal
  in the Software without restriction, including without limitation the rights
  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
  copies of the Software, and to permit persons to whom the Software is
  furnished to do so, subject to the following conditions:

  The above copyright notice and this permission notice shall be included in
  all copies or substantial portions of the Software.

  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
  THE SOFTWARE.
  ```

## Nunito Sans

- Source: npm package [`@fontsource-variable/nunito-sans`](https://www.npmjs.com/package/@fontsource-variable/nunito-sans)
  5.3.0 (<https://github.com/Fonthausen/NunitoSans>).
- Use: variable font (`wght` axis) in `woff2`, subsets latin, latin-ext, cyrillic, cyrillic-ext and vietnamese, served in
  `_content/Phydelta.Ph4Blazor.Themes.Phoenix/fonts/nunito-sans/`.
- License: **SIL Open Font License 1.1**. Copyright 2016 The Nunito Sans Project Authors. Full text in
  `staticwebassets/fonts/nunito-sans/OFL.txt`.

## Feather

The compat layer shared with the Bootstrap theme (`ph4blazor-compat.css`, included in `phoenix.css`) carries the Feather
`x` icon as an inline SVG image. License **MIT**, Copyright (c) 2013-2023 Cole Bemis.

## Images

The logo (`img/icons/logo*.png`) and the default avatars (`img/team/*.webp`) are own drawings, generated with
`scripts/generar-imagenes-tema-phoenix.py` (MIT).
