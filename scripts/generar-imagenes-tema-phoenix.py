# Generates the images of the Phoenix theme package (Phydelta.Ph4Blazor.Themes.Phoenix, wwwroot/img): the theme logo and
# the default avatars. Own drawing with simple shapes (#119), without third-party material; the repository's MIT license.
# Usage, Phoenix theme images (from the repository root): python scripts/generar-imagenes-tema-phoenix.py   (requires Pillow)
from pathlib import Path

from PIL import Image, ImageDraw

DESTINO = Path(__file__).resolve().parent.parent / "src" / "Phydelta.Ph4Blazor.Themes.Phoenix" / "wwwroot" / "img"
ESCALA = 8  # drawn at 8x and then scaled down: smoothed edges

PRIMARIO = (56, 116, 255, 255)
BLANCO = (255, 255, 255, 255)
GRIS_FONDO = (227, 230, 237, 255)
GRIS_FIGURA = (162, 169, 185, 255)


def lienzo(ancho, alto, fondo=(0, 0, 0, 0)):
    im = Image.new("RGBA", (ancho * ESCALA, alto * ESCALA), fondo)
    return im, ImageDraw.Draw(im)


def reducir(im, ancho, alto):
    return im.resize((ancho, alto), Image.LANCZOS)


def chevrones(d, cx, base, ancho, alto, grosor, color, n=3, paso=None):
    """Three rising V-shaped "wings": the theme symbol."""
    paso = paso or alto * 0.9
    for i in range(n):
        y = base - i * paso
        d.line([(cx - ancho / 2, y), (cx, y - alto), (cx + ancho / 2, y)], fill=color, width=int(grosor), joint="curve")


def logotipo(ancho, alto, color_simbolo, fondo):
    s = ESCALA
    im, d = lienzo(ancho, alto)
    if fondo:
        d.rounded_rectangle([0, 0, ancho * s - 1, alto * s - 1], radius=int(min(ancho, alto) * s * 0.22), fill=fondo)
    chevrones(d, ancho * s / 2, alto * s * 0.80, ancho * s * 0.56, alto * s * 0.20, min(ancho, alto) * s * 0.085,
              color_simbolo, paso=alto * s * 0.19)
    return reducir(im, ancho, alto)


def persona(tam, fondo, figura, recorte_redondo=False):
    s = ESCALA
    t = tam * s
    im, d = lienzo(tam, tam, fondo)
    d.ellipse([t * 0.32, t * 0.20, t * 0.68, t * 0.56], fill=figura)                    # head
    d.pieslice([t * 0.15, t * 0.62, t * 0.85, t * 1.32], 180, 360, fill=figura)        # shoulders
    d.rectangle([t * 0.15, t * 0.97, t * 0.85, t], fill=figura)
    if recorte_redondo:
        mascara = Image.new("L", im.size, 0)
        ImageDraw.Draw(mascara).ellipse([0, 0, t - 1, t - 1], fill=255)
        im.putalpha(mascara)
    return reducir(im, tam, tam)


def main():
    (DESTINO / "icons").mkdir(parents=True, exist_ok=True)
    (DESTINO / "team").mkdir(parents=True, exist_ok=True)
    logotipo(128, 128, BLANCO, PRIMARIO).save(DESTINO / "icons" / "logo.png", optimize=True)
    logotipo(48, 48, BLANCO, None).save(DESTINO / "icons" / "logo-white.png", optimize=True)
    persona(512, (169, 194, 255, 255), (56, 116, 255, 255)).save(DESTINO / "team" / "avatar.webp", quality=90)
    persona(74, GRIS_FONDO, GRIS_FIGURA).convert("RGB").save(DESTINO / "team" / "avatar-placeholder.webp", quality=90)
    persona(100, (169, 194, 255, 255), (56, 116, 255, 255), recorte_redondo=True).save(
        DESTINO / "team" / "avatar-rounded.webp", quality=90)


main()
