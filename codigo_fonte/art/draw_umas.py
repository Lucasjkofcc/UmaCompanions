#!/usr/bin/env python3
"""Desenha as Umamusume (chibi, contorno grosso) com pycairo.
Gera sprites/<id>_idle.png, <id>_run1.png, <id>_run2.png."""
import math, os, sys
import cairo

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", "sprites")
W, H = 220, 300          # espaço de desenho (unidades lógicas)
SCALE = 2                # resolução final = 440x600
INK = "#1b1622"
LW = 4.0


def rgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))


def mix(a, b, t):
    a, b = rgb(a), rgb(b)
    return "#%02x%02x%02x" % tuple(int((a[i] * (1 - t) + b[i] * t) * 255) for i in range(3))


def fill_stroke(c, color, lw=LW, stroke=True):
    c.set_source_rgb(*rgb(color))
    if stroke:
        c.fill_preserve()
        c.set_source_rgb(*rgb(INK))
        c.set_line_width(lw)
        c.set_line_join(cairo.LINE_JOIN_ROUND)
        c.stroke()
    else:
        c.fill()


def ellipse(c, x, y, rx, ry):
    c.save()
    c.translate(x, y)
    c.scale(rx, ry)
    c.arc(0, 0, 1, 0, 2 * math.pi)
    c.restore()


def thick_line(c, pts, width, color, outline=True):
    """Traço grosso com contorno (membros, cauda)."""
    def path():
        c.move_to(*pts[0])
        if len(pts) == 4:
            c.curve_to(*pts[1], *pts[2], *pts[3])
        else:
            for p in pts[1:]:
                c.line_to(*p)
    c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    if outline:
        path(); c.set_source_rgb(*rgb(INK)); c.set_line_width(width + LW * 2); c.stroke()
    path(); c.set_source_rgb(*rgb(color)); c.set_line_width(width); c.stroke()


def rot(p, o, ang):
    s, co = math.sin(ang), math.cos(ang)
    x, y = p[0] - o[0], p[1] - o[1]
    return (o[0] + x * co - y * s, o[1] + x * s + y * co)


SKIN = "#ffe2cf"
SKIN_SH = "#f2c3ad"


class Uma:
    def __init__(self, id, **k):
        self.id = id
        d = dict(hair="#7a4a2a", hair2=None, eye="#7b5cc4", style="sailor",
                 top="#f6f6f8", collar="#6a4fa8", skirt="#6a4fa8", ribbon="#d8384a",
                 socks="#f6f6f8", shoes="#4a3446", hairlen="medium", streak=None,
                 acc=[], mouth="smile", tail=None, inner_ear="#f3c2c9")
        d.update(k)
        self.__dict__.update(d)
        self.hair2 = self.hair2 or mix(self.hair, "#000000", 0.28)
        self.tail = self.tail or self.hair


# ---------- partes ----------

def draw_tail(c, u, t):
    sway = math.sin(t * 2 * math.pi) * 6
    thick_line(c, [(92, 212), (60, 205 + sway), (36, 240 + sway), (30, 278 + sway)], 16, u.tail)
    thick_line(c, [(80, 214), (56, 218 + sway), (40, 246 + sway), (36, 270 + sway)], 5, u.hair2, outline=False)


def draw_back_hair(c, u):
    if u.hairlen == "long":
        c.move_to(52, 96)
        c.curve_to(40, 150, 46, 200, 62, 226)
        c.line_to(158, 226)
        c.curve_to(174, 200, 180, 150, 168, 96)
        c.close_path()
        fill_stroke(c, u.hair2)
    elif u.hairlen == "medium":
        c.move_to(54, 100)
        c.curve_to(46, 140, 52, 165, 66, 178)
        c.line_to(154, 178)
        c.curve_to(168, 165, 174, 140, 166, 100)
        c.close_path()
        fill_stroke(c, u.hair2)
    if "ponytail" in u.acc:
        c.move_to(64, 66)
        c.curve_to(20, 60, 6, 120, 22, 176)
        c.curve_to(30, 150, 40, 120, 70, 96)
        c.close_path()
        fill_stroke(c, u.hair)
        if u.streak:
            thick_line(c, [(52, 74), (30, 90), (22, 130), (24, 160)], 4, u.streak, outline=False)


def draw_legs(c, u, pose):
    hips = [(100, 228), (120, 228)]
    angs = {"idle": (0.04, -0.04), "run1": (0.55, -0.45), "run2": (-0.45, 0.55)}[pose]
    for i, (hp, a) in enumerate(zip(hips, angs)):
        knee = rot((hp[0], hp[1] + 30), hp, a)
        bend = 0.5 if (pose != "idle" and a < 0) else 0.0
        foot = rot((knee[0], knee[1] + 28), knee, a + bend)
        # pele
        thick_line(c, [hp, knee, foot], 13, SKIN)
        # meias (canela)
        thick_line(c, [knee, foot], 13, u.socks)
        # sapato
        c.save()
        c.translate(*foot)
        c.rotate(a + bend)
        ellipse(c, 5, 4, 12, 7)
        fill_stroke(c, u.shoes)
        c.restore()


def draw_arm(c, u, side, pose):
    sh = (86, 166) if side < 0 else (134, 166)
    swing = {"idle": 0.0, "run1": 0.6, "run2": -0.6}[pose] * side
    base = 0.25 * side
    elbow = rot((sh[0], sh[1] + 22), sh, base + swing)
    hand = rot((elbow[0], elbow[1] + 20), elbow, base + swing - 0.3 * side * (pose != "idle"))
    sleeve = u.top
    if u.style == "labcoat":
        sleeve = "#f4f4f6"
        thick_line(c, [sh, elbow, hand], 17, sleeve)
        # manga comprida cobrindo a mão
        ellipse(c, hand[0], hand[1] + 4, 11, 9)
        fill_stroke(c, sleeve)
        return hand
    thick_line(c, [sh, elbow], 13, sleeve)
    thick_line(c, [elbow, hand], 11, SKIN)
    ellipse(c, hand[0], hand[1] + 2, 6.5, 6.5)
    fill_stroke(c, SKIN, lw=3)
    return hand


def draw_body(c, u):
    # pescoço
    c.rectangle(103, 146, 14, 16)
    fill_stroke(c, SKIN_SH, lw=3)
    # saia/shorts
    if u.style == "gym":
        c.move_to(88, 204); c.line_to(132, 204); c.line_to(138, 230); c.line_to(82, 230); c.close_path()
        fill_stroke(c, u.skirt)
    elif u.style == "labcoat":
        pass
    else:
        c.move_to(88, 200)
        c.line_to(132, 200)
        c.curve_to(142, 214, 148, 226, 150, 236)
        c.line_to(70, 236)
        c.curve_to(72, 226, 78, 214, 88, 200)
        c.close_path()
        fill_stroke(c, u.skirt)
        # pregas
        c.set_source_rgb(*rgb(mix(u.skirt, "#000000", 0.25)))
        c.set_line_width(2)
        for x0, x1 in ((100, 94), (110, 110), (120, 126)):
            c.move_to(x0, 206); c.line_to(x1, 234); c.stroke()
    # tronco
    c.move_to(84, 160)
    c.curve_to(96, 154, 124, 154, 136, 160)
    c.curve_to(138, 178, 136, 192, 134, 206)
    c.line_to(86, 206)
    c.curve_to(84, 192, 82, 178, 84, 160)
    c.close_path()
    fill_stroke(c, u.top)

    if u.style == "sailor":
        # gola marinheiro
        c.move_to(84, 160); c.line_to(110, 182); c.line_to(136, 160)
        c.curve_to(130, 156, 120, 154, 110, 154); c.curve_to(100, 154, 90, 156, 84, 160)
        c.close_path(); fill_stroke(c, u.collar, lw=3)
        c.move_to(88, 163); c.line_to(110, 179); c.line_to(132, 163)
        c.set_source_rgb(1, 1, 1); c.set_line_width(2); c.stroke()
        # laço
        for s in (-1, 1):
            c.move_to(110, 184); c.line_to(110 + 13 * s, 177); c.line_to(110 + 13 * s, 192); c.close_path()
            fill_stroke(c, u.ribbon, lw=2.5)
        ellipse(c, 110, 184, 4, 4); fill_stroke(c, u.ribbon, lw=2.5)
    elif u.style == "gym":
        c.move_to(98, 158); c.line_to(110, 170); c.line_to(122, 158)
        c.set_source_rgb(*rgb(u.collar)); c.set_line_width(4); c.stroke()
        # número no peito
        c.set_source_rgb(*rgb(u.collar))
        c.rectangle(102, 178, 16, 14); c.fill()
        c.set_source_rgb(1, 1, 1); c.rectangle(106, 181, 8, 8); c.fill()
    elif u.style == "dress":
        c.move_to(92, 158); c.curve_to(100, 172, 120, 172, 128, 158)
        c.set_source_rgb(*rgb(u.collar)); c.set_line_width(7); c.stroke()
        ellipse(c, 110, 176, 5, 5); fill_stroke(c, u.ribbon, lw=2.5)
        c.set_source_rgb(*rgb(u.collar)); c.rectangle(87, 198, 46, 6); c.fill()
    elif u.style == "jacket":
        c.move_to(110, 158); c.line_to(110, 206)
        c.set_source_rgb(*rgb(INK)); c.set_line_width(2.5); c.stroke()
        for s in (-1, 1):
            c.move_to(110, 158); c.line_to(110 + 14 * s, 158); c.line_to(110 + 4 * s, 176); c.close_path()
            fill_stroke(c, u.collar, lw=2.5)
        c.set_source_rgb(*rgb(u.ribbon)); c.rectangle(86, 192, 48, 5); c.fill()
    elif u.style == "labcoat":
        # suéter amarelo + gravata, jaleco por cima
        c.move_to(96, 158); c.line_to(124, 158); c.line_to(124, 206); c.line_to(96, 206); c.close_path()
        fill_stroke(c, u.collar, lw=3)
        c.move_to(110, 160); c.line_to(105, 166); c.line_to(110, 194); c.line_to(115, 166); c.close_path()
        fill_stroke(c, u.ribbon, lw=2)
        for s in (-1, 1):
            c.move_to(110 + 12 * s, 156)
            c.curve_to(110 + 30 * s, 158, 110 + 30 * s, 170, 110 + 30 * s, 200)
            c.line_to(110 + 36 * s, 244)
            c.line_to(110 + 12 * s, 244)
            c.line_to(110 + 12 * s, 156)
            c.close_path()
            fill_stroke(c, "#f4f4f6")
        # bolso
        c.rectangle(126, 214, 12, 10); fill_stroke(c, "#f4f4f6", lw=2)


def draw_face(c, u):
    # rosto
    c.move_to(58, 104)
    c.curve_to(58, 140, 84, 158, 110, 158)
    c.curve_to(136, 158, 162, 140, 162, 104)
    c.curve_to(162, 70, 58, 70, 58, 104)
    c.close_path()
    fill_stroke(c, SKIN)
    # olhos
    for ex, side in ((89, -1), (131, 1)):
        if "hide_right_eye" in u.acc and side > 0:
            continue
        ey = 120
        ellipse(c, ex, ey, 11.5, 14.5); c.set_source_rgb(1, 1, 1); c.fill()
        ellipse(c, ex, ey + 1.5, 10, 13); c.set_source_rgb(*rgb(u.eye)); c.fill()
        ellipse(c, ex, ey - 3, 10, 8); c.set_source_rgba(*rgb(mix(u.eye, "#000000", 0.45)), 0.75); c.fill()
        ellipse(c, ex, ey + 2, 4.5, 6.5); c.set_source_rgb(*rgb(mix(u.eye, "#000000", 0.7))); c.fill()
        ellipse(c, ex, ey + 8, 6, 3.5); c.set_source_rgba(*rgb(mix(u.eye, "#ffffff", 0.5)), 0.8); c.fill()
        ellipse(c, ex - 4, ey - 5, 3.8, 3.8); c.set_source_rgb(1, 1, 1); c.fill()
        ellipse(c, ex + 4, ey + 4, 1.8, 1.8); c.set_source_rgb(1, 1, 1); c.fill()
        # cílios
        c.set_source_rgb(*rgb(INK)); c.set_line_width(4); c.set_line_cap(cairo.LINE_CAP_ROUND)
        c.move_to(ex - 12, ey - 8); c.curve_to(ex - 6, ey - 17, ex + 6, ey - 17, ex + 12, ey - 9); c.stroke()
        c.set_line_width(2.5)
        c.move_to(ex + 11 * side, ey - 9); c.line_to(ex + 15 * side, ey - 12); c.stroke()
    # bochechas
    for bx in (78, 142):
        ellipse(c, bx, 138, 8, 4); c.set_source_rgba(1, 0.55, 0.6, 0.45); c.fill()
    # boca
    c.set_source_rgb(*rgb(INK)); c.set_line_width(2.5)
    if u.mouth == "open":
        c.move_to(103, 140); c.curve_to(105, 150, 115, 150, 117, 140); c.close_path()
        c.set_source_rgb(*rgb("#c2405a")); c.fill_preserve(); c.set_source_rgb(*rgb(INK)); c.stroke()
    elif u.mouth == "smirk":
        c.move_to(104, 143); c.curve_to(110, 146, 114, 144, 118, 139); c.stroke()
    elif u.mouth == "flat":
        c.move_to(106, 143); c.line_to(114, 143); c.stroke()
    else:
        c.move_to(104, 141); c.curve_to(107, 146, 113, 146, 116, 141); c.stroke()


def draw_ears(c, u, t):
    wig = math.sin(t * 2 * math.pi) * 0.06
    for side in (-1, 1):
        c.save()
        c.translate(110 + 34 * side, 66)
        c.rotate(0.32 * side + wig * side)
        c.move_to(-12, 8)
        c.curve_to(-12, -10, -4, -30, 2 * side, -38)
        c.curve_to(8, -30, 13, -10, 12, 8)
        c.close_path()
        fill_stroke(c, u.hair)
        c.move_to(-6, 4); c.curve_to(-6, -8, -1, -22, 2 * side, -28); c.curve_to(5, -20, 7, -8, 6, 4); c.close_path()
        c.set_source_rgb(*rgb(u.inner_ear)); c.fill()
        c.restore()
        if ("ear_cover" in u.acc and side > 0) or ("ear_covers" in u.acc):
            c.save(); c.translate(110 + 34 * side, 66); c.rotate(0.32 * side)
            c.move_to(-13, 9); c.curve_to(-13, -12, -5, -32, 2 * side, -40); c.curve_to(9, -32, 14, -12, 13, 9); c.close_path()
            fill_stroke(c, u.ear_cover_color)
            c.restore()


def draw_front_hair(c, u):
    # calota de cabelo
    c.move_to(52, 112)
    c.curve_to(46, 52, 174, 52, 168, 112)
    # franja em pontas (da direita para a esquerda)
    pts = [(160, 118), (150, 94), (142, 112), (130, 90), (122, 108), (110, 88), (100, 110), (88, 90), (80, 110), (70, 94), (60, 118)]
    if "hide_right_eye" in u.acc:
        pts = [(162, 150), (158, 120), (150, 138), (136, 96), (122, 108), (110, 88), (100, 110), (88, 90), (80, 110), (70, 94), (60, 118)]
    if "messy" in u.acc:
        pts = [(164, 122), (148, 90), (144, 114), (128, 86), (120, 112), (108, 84), (98, 112), (84, 86), (82, 114), (66, 90), (56, 124)]
    px, py = 168, 112
    for i, (x, y) in enumerate(pts):
        mx, my = (px + x) / 2, (py + y) / 2 - 4
        c.curve_to(mx, my, mx, my, x, y)
        px, py = x, y
    c.line_to(52, 112)
    c.close_path()
    fill_stroke(c, u.hair)
    # brilho
    c.set_source_rgba(1, 1, 1, 0.28)
    c.set_line_width(4); c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.move_to(76, 72); c.curve_to(90, 64, 120, 62, 140, 70); c.stroke()
    # mechas laterais
    for side in (-1, 1):
        x0 = 110 + 54 * side
        c.move_to(x0, 100)
        c.curve_to(x0 + 6 * side, 126, x0 + 2 * side, 150, x0 - 4 * side, 166)
        c.curve_to(x0 - 8 * side, 146, x0 - 10 * side, 124, x0 - 8 * side, 104)
        c.close_path()
        fill_stroke(c, u.hair, lw=3)
    if u.streak:
        c.move_to(104, 66); c.curve_to(112, 76, 114, 92, 110, 106); c.curve_to(106, 94, 100, 80, 98, 70); c.close_path()
        fill_stroke(c, u.streak, lw=2.5)


def draw_accessories(c, u, hand_l, hand_r):
    a = u.acc
    if "headband" in a:   # faixa (hachimaki) da Urara
        c.move_to(56, 96); c.curve_to(80, 86, 140, 86, 164, 96); c.line_to(164, 106); c.curve_to(140, 96, 80, 96, 56, 106); c.close_path()
        fill_stroke(c, "#f6f6f8", lw=3)
        ellipse(c, 110, 95, 6, 5); c.set_source_rgb(*rgb("#e0383e")); c.fill()
        thick_line(c, [(58, 100), (40, 96), (34, 110)], 5, "#f6f6f8")
        thick_line(c, [(58, 102), (44, 112), (44, 124)], 5, "#f6f6f8")
    if "hairband" in a:
        c.move_to(60, 84); c.curve_to(80, 60, 140, 60, 160, 84)
        c.set_source_rgb(*rgb(INK)); c.set_line_width(9); c.stroke()
        c.move_to(60, 84); c.curve_to(80, 60, 140, 60, 160, 84)
        c.set_source_rgb(*rgb(u.hairband_color)); c.set_line_width(5); c.stroke()
    if "ribbon" in a:
        for s in (-1, 1):
            c.move_to(140, 66); c.line_to(140 + 14 * s, 56); c.line_to(140 + 14 * s, 76); c.close_path()
            fill_stroke(c, u.ribbon, lw=2.5)
        ellipse(c, 140, 66, 4, 4); fill_stroke(c, u.ribbon, lw=2.5)
    if "cap" in a:        # chapéu da Gold Ship
        c.move_to(78, 64); c.curve_to(80, 30, 140, 30, 142, 64); c.close_path()
        fill_stroke(c, "#c8323c")
        c.rectangle(76, 60, 68, 8); fill_stroke(c, "#f0c84a", lw=3)
        ellipse(c, 110, 44, 6, 6); fill_stroke(c, "#f0c84a", lw=2.5)
    if "hat" in a:        # chapéu da Rice Shower
        ellipse(c, 110, 66, 70, 14); fill_stroke(c, "#2b3a7a")
        c.move_to(74, 64); c.curve_to(76, 26, 144, 26, 146, 64); c.close_path(); fill_stroke(c, "#2b3a7a")
        c.rectangle(75, 54, 70, 8); c.set_source_rgb(*rgb("#5a3a8a")); c.fill()
        for dx, dy in ((0, 0), (6, -3), (-5, -4), (2, -8)):
            ellipse(c, 138 + dx, 52 + dy, 5, 5); fill_stroke(c, "#d0304a", lw=2)
    if "tube" in a and hand_r:   # tubo de ensaio da Tachyon
        x, y = hand_r[0] + 4, hand_r[1] - 10
        c.save(); c.translate(x, y); c.rotate(0.35)
        c.rectangle(-5, -22, 10, 30); fill_stroke(c, "#d8f0ff", lw=3)
        c.rectangle(-4, -6, 8, 13); c.set_source_rgb(*rgb("#6bff8a")); c.fill()
        ellipse(c, 0, -6, 9, 9); c.set_source_rgba(0.42, 1, 0.55, 0.25); c.fill()
        c.restore()
    if "onigiri" in a and hand_r:
        x, y = hand_r[0] + 6, hand_r[1] - 4
        c.move_to(x, y - 12); c.line_to(x + 11, y + 7); c.line_to(x - 11, y + 7); c.close_path()
        fill_stroke(c, "#f8f8f8", lw=3)
        c.rectangle(x - 5, y, 10, 7); c.set_source_rgb(*rgb("#1f3a2a")); c.fill()
    if "mic" in a and hand_r:
        x, y = hand_r[0] + 4, hand_r[1] - 12
        thick_line(c, [(x, y + 10), (x, y - 2)], 4, "#333333")
        ellipse(c, x, y - 6, 6, 6); fill_stroke(c, "#bbbbc8", lw=3)


def draw(u, pose, path):
    surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, W * SCALE, H * SCALE)
    c = cairo.Context(surf)
    c.scale(SCALE, SCALE)
    t = {"idle": 0.0, "run1": 0.25, "run2": 0.75}[pose]
    bob = {"idle": 0, "run1": -5, "run2": -2}[pose]
    lean = {"idle": 0, "run1": 0.06, "run2": 0.06}[pose]

    # pernas sem inclinação; resto do corpo inclinado e balançando
    draw_tail(c, u, t)
    draw_legs(c, u, pose)
    c.save()
    c.translate(110, 230 + bob); c.rotate(lean); c.translate(-110, -230)
    draw_back_hair(c, u)
    hand_l = draw_arm(c, u, -1, pose)
    draw_body(c, u)
    hand_r = draw_arm(c, u, 1, pose)
    draw_ears(c, u, t)
    draw_face(c, u)
    draw_front_hair(c, u)
    draw_accessories(c, u, hand_l, hand_r)
    c.restore()
    surf.write_to_png(path)


UMAS = [
    Uma("urara", hair="#f6a1cc", eye="#c0307f", style="gym", top="#f6f6f8", collar="#e0383e", skirt="#e0383e",
        socks="#f6f6f8", shoes="#e0383e", acc=["headband"], mouth="open"),
    Uma("tachyon", hair="#8a5a34", eye="#d81f3c", style="labcoat", top="#f4f4f6", collar="#f0c84a", ribbon="#262033",
        socks="#262033", shoes="#5e3a1e", acc=["messy", "tube"], mouth="smirk"),
    Uma("cafe", hair="#2e2834", hair2="#1c1820", eye="#e8b830", hairlen="long", style="jacket", top="#2f4a4a",
        collar="#e8c040", skirt="#223636", ribbon="#e8c040", socks="#2a2030", shoes="#2a2030", mouth="flat"),
    Uma("spe", hair="#4a2b1d", eye="#8a63d2", streak="#f6f6f8", collar="#7a5bc0", skirt="#7a5bc0", ribbon="#e05a8a", mouth="open"),
    Uma("suzuka", hair="#e0703a", eye="#3fa36b", hairlen="long", collar="#3f9d63", skirt="#3f9d63", ribbon="#f0c84a",
        acc=["ear_cover"], mouth="smile"),
    Uma("oguri", hair="#dcdce6", hair2="#a9a9bb", eye="#4a78d0", hairlen="long", style="jacket", top="#f4f4f6",
        collar="#2f4f9a", skirt="#2f4f9a", ribbon="#2f4f9a", acc=["onigiri"], mouth="flat"),
    Uma("teio", hair="#6b3f22", eye="#3a7ad8", streak="#f6f6f8", style="jacket", top="#f6f6f8", collar="#3a5fc8",
        skirt="#3a5fc8", ribbon="#3a5fc8", shoes="#3a5fc8", acc=["ponytail"], mouth="open"),
    Uma("mcqueen", hair="#b9a2d6", eye="#7a4fb0", hairlen="long", style="dress", top="#2a2433", collar="#f4f4f6",
        skirt="#2a2433", ribbon="#7a4fb0", socks="#2a2433", shoes="#1a1622", acc=["hairband"], mouth="smile"),
    Uma("golshi", hair="#c9cfd8", hair2="#9aa2b0", eye="#d4324a", hairlen="long", style="jacket", top="#c8323c",
        collar="#f4f4f6", skirt="#c8323c", ribbon="#f0c84a", acc=["cap"], mouth="open"),
    Uma("rice", hair="#45344a", eye="#8a4fd0", hairlen="long", style="dress", top="#2b3a7a", collar="#c8323c",
        skirt="#2b3a7a", ribbon="#d0304a", socks="#1e1a24", shoes="#1e1a24", acc=["hat", "hide_right_eye"], mouth="smile"),
    Uma("kitasan", hair="#3d3346", eye="#c83a3a", style="jacket", top="#1f1a24", collar="#d83a3a", skirt="#1f1a24",
        ribbon="#d83a3a", socks="#f4f4f6", shoes="#d83a3a", acc=["ribbon", "mic"], mouth="open"),
]
for u in UMAS:
    u.ear_cover_color = "#3fa36b"
    u.hairband_color = "#f4f4f6"

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for u in UMAS:
        for pose in ("idle", "run1", "run2"):
            draw(u, pose, os.path.join(OUT, "%s_%s.png" % (u.id, pose)))
    print("ok", len(UMAS) * 3, "->", os.path.abspath(OUT))
