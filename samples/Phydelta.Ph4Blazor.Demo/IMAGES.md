# Demo images: origin and license

None of the demo images comes from the reference template or from other third parties (#120). All of them are
distributed under the repository's MIT license (`LICENSE.txt`).

| Folder (`wwwroot/img/`) | Contents | Source |
|---|---|---|
| `marca/` | Phydelta symbol, favicon and touch icon | Phydelta's own brand |
| `ejemplos/` | Gallery and lightbox images (`galeria-*.svg`) | Gradients generated for the demo (#18) |
| `demo/fondos/` | Mountains (card and zoomable viewer variant), night sea (split variant), curves (side panel) | Own drawing generated with `scripts/generar-imagenes-demo.py` |
| `demo/ilustraciones/` | Sign-in, completed task and 403, 404 and 500 errors, with a `-oscuro` variant | Own drawing generated with `scripts/generar-imagenes-demo.py` |
| `demo/avatares/` | Four sample avatars and the user avatar without a photo | Own drawing generated with `scripts/generar-imagenes-demo.py` |

The paths are used from `Phydelta.Ph4Blazor.Demo.Client/Layout/DemoImagenes.cs`. To change an image, edit the script and
run it again (`python scripts/generar-imagenes-demo.py` from the root); do not edit the SVG files by hand.

The names of the people in the sample data (top bar, notifications, lock screen) are invented.
