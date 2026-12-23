# Generates the demo's own images for Ph4Blazor (#120): backgrounds, illustrations (light and dark variants) and
# avatars in SVG, drawn with simple shapes and without third-party material. The paths are used by DemoImagenes.cs and the
# origin and license are in samples/Phydelta.Ph4Blazor.Demo/IMAGES.md.
#
# Usage, from the repository root (Python 3, no dependencies): python scripts/generar-imagenes-demo.py
# It is deterministic (fixed seeds): regenerating without changing the script does not change the files.
import os, random, sys

OUT = sys.argv[1] if len(sys.argv) > 1 else "samples/Phydelta.Ph4Blazor.Demo/wwwroot/img/demo"

CLARO = dict(fondo="#e8eefc", fondo2="#f3f6fd", linea="#31374a", suave="#9fa6bc", primario="#3874ff",
             primario2="#a9c2ff", acento="#ffb547", acento2="#ffe0a8", blanco="#ffffff", suelo="#dfe5f2",
             peligro="#ed4b47", exito="#25b003")
OSCURO = dict(fondo="#1c2436", fondo2="#222c42", linea="#cdd3e2", suave="#5b6580", primario="#6f9bff",
              primario2="#2c4580", acento="#f0a531", acento2="#5c4720", blanco="#141824", suelo="#283149",
              peligro="#f26965", exito="#53c43a")

CABECERA = '<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">\n' \
           '<!-- {desc} Dibujo propio de la demo de Ph4Blazor (#120), licencia MIT. -->\n'


def guardar(ruta, w, h, desc, cuerpo):
    ruta = os.path.join(OUT, ruta)
    os.makedirs(os.path.dirname(ruta), exist_ok=True)
    with open(ruta, "w", encoding="utf-8", newline="\n") as f:
        f.write(CABECERA.format(w=w, h=h, desc=desc) + cuerpo + "</svg>\n")


def cresta(rng, w, base, amplitud, pasos, h):
    """Mountain profile: random peaks joined with curves (Catmull-Rom), closed at the bottom."""
    pts = [(-w * .1 + (w * 1.2) * i / pasos, base + rng.uniform(-amplitud, amplitud) * (1.6 if i % 2 else .6))
           for i in range(pasos + 1)]
    d = f"M{pts[0][0]:.0f} {pts[0][1]:.0f}"
    for i in range(len(pts) - 1):
        p0, p1, p2 = pts[max(i - 1, 0)], pts[i], pts[i + 1]
        p3 = pts[min(i + 2, len(pts) - 1)]
        c1 = (p1[0] + (p2[0] - p0[0]) / 6, p1[1] + (p2[1] - p0[1]) / 6)
        c2 = (p2[0] - (p3[0] - p1[0]) / 6, p2[1] - (p3[1] - p1[1]) / 6)
        d += f" C{c1[0]:.0f} {c1[1]:.0f} {c2[0]:.0f} {c2[1]:.0f} {p2[0]:.0f} {p2[1]:.0f}"
    return d + f" L{pts[-1][0]:.0f} {h} L{pts[0][0]:.0f} {h} Z"


def montanas():
    rng = random.Random(37)
    w, h = 1920, 1080
    capas = [(520, 40, 16, "#edf0f5", 1), (620, 60, 12, "#e0e5ee", 1), (740, 90, 9, "#d1d8e3", 1),
             (880, 110, 7, "#c1c9d6", 1)]
    s = ('<defs><linearGradient id="cielo" x1="0" y1="0" x2="0" y2="1">'
         '<stop offset="0" stop-color="#fbfcfe"/><stop offset="1" stop-color="#eef2f8"/></linearGradient>'
         '<linearGradient id="niebla" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fbfcfe" stop-opacity="0"/>'
         '<stop offset="1" stop-color="#fbfcfe" stop-opacity=".85"/></linearGradient></defs>\n'
         f'<rect width="{w}" height="{h}" fill="url(#cielo)"/>\n')
    for base, amp, pasos, color, _ in capas:
        s += f'<path d="{cresta(rng, w, base, amp, pasos, h)}" fill="{color}"/>\n'
        s += f'<rect y="{base - 40}" width="{w}" height="{h - base + 40}" fill="url(#niebla)" opacity=".5"/>\n'
    guardar("fondos/montanas.svg", w, h, "Cordillera entre la niebla (fondo claro).", s)


def mar():
    rng = random.Random(31)
    w, h = 1920, 2000
    s = ('<defs><linearGradient id="cielo" x1="0" y1="0" x2="0" y2="1">'
         '<stop offset="0" stop-color="#1b2338"/><stop offset=".55" stop-color="#4a5a7a"/>'
         '<stop offset="1" stop-color="#8d9bb5"/></linearGradient>'
         '<linearGradient id="agua" x1="0" y1="0" x2="0" y2="1">'
         '<stop offset="0" stop-color="#5d6d8c"/><stop offset="1" stop-color="#0e1422"/></linearGradient>'
         '<radialGradient id="luna" cx=".5" cy=".5" r=".5"><stop offset="0" stop-color="#f6f1e1"/>'
         '<stop offset=".35" stop-color="#f6f1e1" stop-opacity=".35"/><stop offset="1" stop-color="#f6f1e1" stop-opacity="0"/>'
         '</radialGradient></defs>\n'
         f'<rect width="{w}" height="{h}" fill="url(#cielo)"/>\n'
         '<circle cx="1360" cy="520" r="260" fill="url(#luna)"/><circle cx="1360" cy="520" r="62" fill="#f6f1e1"/>\n')
    for i in range(14):  # nubes
        cx, cy, rx = rng.uniform(-100, 2000), rng.uniform(120, 760), rng.uniform(180, 420)
        s += f'<ellipse cx="{cx:.0f}" cy="{cy:.0f}" rx="{rx:.0f}" ry="{rx / 6:.0f}" fill="#c9d2e3" opacity="{rng.uniform(.08, .22):.2f}"/>\n'
    s += f'<path d="{cresta(rng, w, 975, 12, 18, h)}" fill="#2b3550"/>\n'
    s += f'<rect y="990" width="{w}" height="{h - 990}" fill="url(#agua)"/>\n'
    s += '<rect x="1300" y="990" width="120" height="700" fill="#f6f1e1" opacity=".08"/>\n'
    y = 1010
    while y < h:  # waves: thicker and further apart nearer the viewer
        k = (y - 990) / (h - 990)
        largo, alto = 60 + 260 * k, 2 + 14 * k
        fase = rng.uniform(0, largo)
        d = f"M{-fase:.0f} {y:.0f}"
        x = -fase
        while x < w + largo:
            d += f" q{largo / 4:.0f} {-alto:.1f} {largo / 2:.0f} 0 t{largo / 2:.0f} 0"
            x += largo
        s += f'<path d="{d}" fill="none" stroke="#c3cee3" stroke-opacity="{.35 - .25 * k:.2f}" stroke-width="{1 + 3 * k:.1f}"/>\n'
        y += 10 + 70 * k
    guardar("fondos/mar.svg", w, h, "Mar de noche con luna (fondo oscuro).", s)


def curvas():
    w, h = 395, 470
    # No background and translucent blue: the foot of the panel (z-index -1) shows through and works in light and dark.
    s = ('<path d="M0 0 C60 200 180 380 395 470 L0 470 Z" fill="#3874ff" opacity=".07"/>\n'
         '<path d="M0 250 C140 330 260 370 395 385 L395 470 L0 470 Z" fill="#3874ff" opacity=".08"/>\n'
         '<path d="M0 360 C90 400 160 440 220 470 L0 470 Z" fill="#3874ff" opacity=".08"/>\n')
    guardar("fondos/curvas.svg", w, h, "Curvas suaves para el panel lateral del inicio de sesión.", s)


def nubes_y_suelo(p, w, h, suelo_y):
    s = f'<path d="M{w * .1:.0f} {suelo_y} A{w * .4:.0f} {h * .62:.0f} 0 0 1 {w * .9:.0f} {suelo_y} Z" fill="{p["fondo"]}"/>\n'
    for cx, cy, r in ((150, 150, 34), (720, 110, 28), (690, 300, 22)):
        s += (f'<g fill="none" stroke="{p["suave"]}" stroke-width="5" stroke-linecap="round">'
              f'<path d="M{cx - 2.2 * r:.0f} {cy} h{4.4 * r:.0f}"/>'
              f'<path d="M{cx - 1.4 * r:.0f} {cy} a{r * .7:.0f} {r * .7:.0f} 0 0 1 {r * 1.2:.0f} {-r * .5:.0f} a{r:.0f} {r:.0f} 0 0 1 {r * 1.7:.0f} {r * .5:.0f}"/></g>\n')
    s += f'<path d="M60 {suelo_y} H{w - 60}" stroke="{p["linea"]}" stroke-width="6" stroke-linecap="round"/>\n'
    s += f'<path d="M520 {suelo_y} q90 -110 180 -60 q60 -40 120 60 Z" fill="{p["suelo"]}"/>\n'
    return s


def error404(p):
    w, h, sy = 890, 700, 640
    L = p["linea"]
    s = nubes_y_suelo(p, w, h, sy)
    s += f'<rect x="424" y="200" width="26" height="{sy - 200}" rx="6" fill="{p["suave"]}" stroke="{L}" stroke-width="6"/>\n'
    s += (f'<path d="M250 230 H520 L570 275 L520 320 H250 Z" fill="{p["primario"]}" stroke="{L}" stroke-width="6" stroke-linejoin="round"/>\n'
          f'<path d="M640 360 H370 L320 405 L370 450 H640 Z" fill="{p["acento"]}" stroke="{L}" stroke-width="6" stroke-linejoin="round"/>\n'
          f'<path d="M290 275 H480 M400 405 H600" stroke="{p["blanco"]}" stroke-width="10" stroke-linecap="round" stroke-dasharray="1 26" opacity=".9"/>\n')
    s += (f'<circle cx="437" cy="140" r="58" fill="{p["primario2"]}" stroke="{L}" stroke-width="6"/>\n'
          f'<text x="437" y="164" text-anchor="middle" font-family="sans-serif" font-weight="700" font-size="72" fill="{L}">?</text>\n')
    s += f'<path d="M370 {sy} q20 -30 50 -10 q30 -26 60 0 q24 -10 40 10 Z" fill="{p["suelo"]}" stroke="{L}" stroke-width="5"/>\n'
    return w, h, s


def error403(p):
    w, h, sy = 890, 700, 640
    L = p["linea"]
    s = nubes_y_suelo(p, w, h, sy)
    s += (f'<rect x="300" y="150" width="290" height="{sy - 150}" rx="12" fill="{p["primario2"]}" stroke="{L}" stroke-width="6"/>\n'
          f'<rect x="330" y="180" width="230" height="{sy - 180}" rx="6" fill="{p["primario"]}" stroke="{L}" stroke-width="6"/>\n'
          f'<rect x="360" y="215" width="170" height="130" rx="6" fill="none" stroke="{L}" stroke-width="5" opacity=".5"/>\n'
          f'<rect x="360" y="375" width="170" height="210" rx="6" fill="none" stroke="{L}" stroke-width="5" opacity=".5"/>\n')
    # Padlock
    s += (f'<path d="M408 395 v-38 a37 37 0 0 1 74 0 v38" fill="none" stroke="{L}" stroke-width="14" stroke-linecap="round"/>\n'
          f'<path d="M408 395 v-38 a37 37 0 0 1 74 0 v38" fill="none" stroke="{p["suave"]}" stroke-width="6" stroke-linecap="round"/>\n'
          f'<rect x="385" y="390" width="120" height="100" rx="16" fill="{p["acento"]}" stroke="{L}" stroke-width="6"/>\n'
          f'<circle cx="445" cy="430" r="11" fill="{L}"/><rect x="440" y="432" width="10" height="30" rx="5" fill="{L}"/>\n')
    # Prohibited sign
    s += (f'<circle cx="680" cy="250" r="62" fill="{p["blanco"]}" stroke="{p["peligro"]}" stroke-width="16"/>\n'
          f'<path d="M637 207 L723 293" stroke="{p["peligro"]}" stroke-width="16"/>\n'
          f'<rect x="672" y="312" width="16" height="{sy - 312}" fill="{p["suave"]}" stroke="{L}" stroke-width="5"/>\n')
    return w, h, s


def error500(p):
    w, h, sy = 890, 700, 640
    L = p["linea"]
    s = nubes_y_suelo(p, w, h, sy)
    # Server
    s += f'<rect x="260" y="200" width="260" height="{sy - 200}" rx="14" fill="{p["primario2"]}" stroke="{L}" stroke-width="6"/>\n'
    for i, y in enumerate((230, 340, 450)):
        luz = p["peligro"] if i == 1 else p["exito"]
        s += (f'<rect x="285" y="{y}" width="210" height="85" rx="8" fill="{p["primario"]}" stroke="{L}" stroke-width="5"/>\n'
              f'<circle cx="315" cy="{y + 42}" r="10" fill="{luz}" stroke="{L}" stroke-width="3"/>\n'
              f'<path d="M350 {y + 32} h110 M350 {y + 52} h80" stroke="{p["blanco"]}" stroke-width="7" stroke-linecap="round" opacity=".8"/>\n')
    # Smoke
    s += (f'<path d="M420 190 c-30 -30 20 -50 -5 -85 c-20 -30 25 -45 10 -70" fill="none" stroke="{p["suave"]}" stroke-width="10" stroke-linecap="round" opacity=".7"/>\n'
          f'<path d="M470 190 c-20 -25 15 -40 0 -65" fill="none" stroke="{p["suave"]}" stroke-width="8" stroke-linecap="round" opacity=".5"/>\n')
    # Unplugged cable with a spark
    s += (f'<path d="M520 560 C600 560 600 470 660 470" fill="none" stroke="{L}" stroke-width="8" stroke-linecap="round"/>\n'
          f'<rect x="655" y="445" width="60" height="50" rx="8" fill="{p["acento"]}" stroke="{L}" stroke-width="6"/>\n'
          f'<path d="M715 458 h24 M715 482 h24" stroke="{L}" stroke-width="7" stroke-linecap="round"/>\n'
          f'<path d="M800 420 l-22 40 h26 l-24 44" fill="none" stroke="{p["acento"]}" stroke-width="7" stroke-linejoin="round" stroke-linecap="round"/>\n'
          f'<path d="M830 {sy} V500 h-26" fill="none" stroke="{L}" stroke-width="8" stroke-linecap="round"/>\n'
          f'<rect x="790" y="470" width="20" height="60" rx="4" fill="{p["suave"]}" stroke="{L}" stroke-width="5"/>\n')
    return w, h, s


def acceso(p):
    w, h = 890, 700
    L = p["linea"]
    s = f'<ellipse cx="445" cy="380" rx="360" ry="290" fill="{p["fondo"]}"/>\n'
    s += (f'<path d="M445 110 L660 190 V360 C660 500 560 590 445 640 C330 590 230 500 230 360 V190 Z" fill="{p["primario"]}" stroke="{L}" stroke-width="8" stroke-linejoin="round"/>\n'
          f'<path d="M445 160 L615 222 V360 C615 470 535 545 445 588 Z" fill="{p["blanco"]}" opacity=".18"/>\n'
          f'<path d="M395 360 v-50 a50 50 0 0 1 100 0 v50" fill="none" stroke="{L}" stroke-width="18" stroke-linecap="round"/>\n'
          f'<path d="M395 360 v-50 a50 50 0 0 1 100 0 v50" fill="none" stroke="{p["acento2"]}" stroke-width="8" stroke-linecap="round"/>\n'
          f'<rect x="360" y="350" width="170" height="140" rx="20" fill="{p["acento"]}" stroke="{L}" stroke-width="8"/>\n'
          f'<circle cx="445" cy="405" r="15" fill="{L}"/><rect x="438" y="408" width="14" height="44" rx="7" fill="{L}"/>\n')
    # Password dots and sparkles
    s += (f'<rect x="80" y="520" width="230" height="64" rx="32" fill="{p["blanco"]}" stroke="{L}" stroke-width="6"/>\n'
          + "".join(f'<circle cx="{120 + 38 * i}" cy="552" r="10" fill="{L}"/>\n' for i in range(5))
          + f'<path d="M710 140 v40 M690 160 h40 M760 260 v26 M747 273 h26 M130 220 v30 M115 235 h30" stroke="{p["acento"]}" stroke-width="7" stroke-linecap="round"/>\n')
    return w, h, s


def hecho(p):
    w, h = 444, 358
    L = p["linea"]
    s = f'<ellipse cx="222" cy="190" rx="190" ry="150" fill="{p["fondo"]}"/>\n'
    s += (f'<path d="M60 300 C140 300 120 230 200 240" fill="none" stroke="{p["suave"]}" stroke-width="6" stroke-dasharray="4 16" stroke-linecap="round"/>\n'
          f'<path d="M200 230 L390 70 L300 290 L255 220 Z" fill="{p["primario"]}" stroke="{L}" stroke-width="7" stroke-linejoin="round"/>\n'
          f'<path d="M200 230 L255 220 L390 70 Z" fill="{p["primario2"]}" stroke="{L}" stroke-width="7" stroke-linejoin="round"/>\n'
          f'<path d="M255 220 L262 290 L300 290" fill="{p["primario"]}" stroke="{L}" stroke-width="7" stroke-linejoin="round"/>\n'
          f'<circle cx="110" cy="110" r="44" fill="{p["exito"]}" stroke="{L}" stroke-width="7"/>\n'
          f'<path d="M90 110 l14 14 l26 -28" fill="none" stroke="{p["blanco"]}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>\n'
          f'<path d="M340 270 v24 M328 282 h24 M60 200 v20 M50 210 h20" stroke="{p["acento"]}" stroke-width="6" stroke-linecap="round"/>\n')
    return w, h, s


def avatares():
    pieles = ["#f1c7a5", "#c98e68", "#8d5a3b", "#e8b48c"]
    pelos = ["#3b2a22", "#1f1a17", "#a5652f", "#6b4b36"]
    fondos = ["#a9c2ff", "#ffd59a", "#b6e3c6", "#f5b8c4"]
    ropas = ["#3874ff", "#e5780b", "#25b003", "#c2185b"]
    for i in range(4):
        s = (f'<rect width="200" height="200" fill="{fondos[i]}"/>\n'
             f'<path d="M30 200 C30 150 65 128 100 128 C135 128 170 150 170 200 Z" fill="{ropas[i]}"/>\n'
             f'<rect x="88" y="105" width="24" height="30" rx="10" fill="{pieles[i]}"/>\n'
             f'<circle cx="100" cy="85" r="36" fill="{pieles[i]}"/>\n')
        if i % 2 == 0:  # long hair
            s += f'<path d="M62 92 C58 48 90 38 104 42 C132 44 146 66 138 96 C134 76 120 62 100 60 C82 62 68 74 62 92 Z" fill="{pelos[i]}"/>\n' \
                 f'<path d="M62 92 C60 120 66 140 76 150 L72 100 Z M138 96 C140 120 134 140 124 150 L128 100 Z" fill="{pelos[i]}"/>\n'
        else:  # short hair
            s += f'<path d="M64 84 C62 52 86 42 102 44 C126 44 140 60 136 84 C128 68 116 62 100 62 C84 62 72 70 64 84 Z" fill="{pelos[i]}"/>\n'
        s += f'<circle cx="87" cy="88" r="4" fill="#2a2a2a"/><circle cx="113" cy="88" r="4" fill="#2a2a2a"/>\n' \
             f'<path d="M90 104 q10 8 20 0" fill="none" stroke="#2a2a2a" stroke-width="3" stroke-linecap="round"/>\n'
        guardar(f"avatares/avatar-{i + 1}.svg", 200, 200, f"Avatar de ejemplo {i + 1}.", s)
    s = ('<rect width="200" height="200" fill="#e3e6ed"/>\n'
         '<circle cx="100" cy="80" r="36" fill="#a2a9b9"/>\n'
         '<path d="M30 200 C30 150 65 126 100 126 C135 126 170 150 170 200 Z" fill="#a2a9b9"/>\n')
    guardar("avatares/sin-foto.svg", 200, 200, "Avatar para usuarios sin foto.", s)


montanas(); mar(); curvas(); avatares()
for nombre, fn, desc in (("error-403", error403, "Ilustración del error 403 (acceso denegado)."),
                         ("error-404", error404, "Ilustración del error 404 (página no encontrada)."),
                         ("error-500", error500, "Ilustración del error 500 (error del servidor)."),
                         ("acceso", acceso, "Ilustración del inicio de sesión."),
                         ("hecho", hecho, "Ilustración de tarea terminada (sesión cerrada, alta completada).")):
    for sufijo, paleta, tema in (("", CLARO, "Tema claro."), ("-oscuro", OSCURO, "Tema oscuro.")):
        w, h, cuerpo = fn(paleta)
        guardar(f"ilustraciones/{nombre}{sufijo}.svg", w, h, f"{desc} {tema}", cuerpo)
print("ok")
