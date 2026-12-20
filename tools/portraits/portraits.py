"""Cut-in portraits for the Shinjuku cutscenes.

Flat cel-shaded manga busts: heavy line art, one shading tone per material,
transparent background so they sit on the black halftone panel in Cutins.Print.

Output is 512x512 (power of two, so nothing rescales them on the way in).
"""
import math
import os
import sys

from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib import Layer, Path, LINE, INK, eye, brow  # noqa: E402

W = H = 512

# ----------------------------------------------------------------- palettes
GOJO_HAIR = (236, 240, 250, 255)
GOJO_HAIR_SH = (178, 188, 214, 255)
GOJO_HAIR_DK = (140, 152, 184, 255)
GOJO_SKIN = (250, 226, 210, 255)
GOJO_SKIN_SH = (224, 186, 172, 255)
GOJO_UNI = (32, 32, 44, 255)
GOJO_UNI_SH = (19, 19, 28, 255)
GOJO_EYE = (92, 202, 240, 255)
GOJO_GLOW = (110, 210, 246, 80)

SUKU_HAIR = (32, 30, 42, 255)
SUKU_HAIR_SH = (58, 55, 74, 255)
SUKU_SKIN = (242, 216, 198, 255)
SUKU_SKIN_SH = (214, 178, 162, 255)
SUKU_MARK = (22, 18, 26, 255)
SUKU_EYE = (190, 56, 52, 255)
SUKU_CLOTH = (46, 42, 56, 255)
SUKU_CLOTH_SH = (27, 25, 36, 255)

MAHO_BODY = (64, 62, 78, 255)
MAHO_BODY_SH = (38, 36, 50, 255)
MAHO_PALE = (230, 225, 210, 255)
MAHO_PALE_SH = (184, 178, 164, 255)
MAHO_WING = (148, 146, 160, 255)
MAHO_WING_SH = (104, 102, 120, 255)

YUJI_HAIR = (233, 168, 156, 255)
YUJI_HAIR_SH = (194, 124, 116, 255)
YUJI_SKIN = (248, 222, 206, 255)
YUJI_SKIN_SH = (222, 184, 168, 255)
YUJI_UNI = (34, 34, 46, 255)
YUJI_UNI_SH = (19, 19, 28, 255)
YUJI_COLLAR = (178, 48, 52, 255)
YUJI_EYE = (150, 100, 60, 255)


def strand(a, tip, b, bow=0.0, n=18, taper=0.85):
    """Tapered hair strand: base edge a..b out to a point at `tip`."""
    bx, by = (a[0] + b[0]) / 2.0, (a[1] + b[1]) / 2.0
    dx, dy = tip[0] - bx, tip[1] - by
    L = math.hypot(dx, dy) or 1.0
    nx, ny = -dy / L, dx / L
    ctrl = (bx + dx * 0.42 + nx * bow, by + dy * 0.42 + ny * bow)
    spine = []
    steps = n
    for i in range(steps + 1):
        t = i / steps
        u = 1 - t
        spine.append((u * u * bx + 2 * u * t * ctrl[0] + t * t * tip[0],
                      u * u * by + 2 * u * t * ctrl[1] + t * t * tip[1]))
    w0 = math.dist(a, b) / 2.0
    left, right = [], []
    for i, (x, y) in enumerate(spine):
        t = i / steps
        if i == 0:
            tx, ty = spine[1][0] - x, spine[1][1] - y
        elif i == steps:
            tx, ty = x - spine[-2][0], y - spine[-2][1]
        else:
            tx, ty = spine[i + 1][0] - spine[i - 1][0], spine[i + 1][1] - spine[i - 1][1]
        tl = math.hypot(tx, ty) or 1.0
        px, py = -ty / tl, tx / tl
        hw = w0 * (1 - t) ** taper
        left.append((x + px * hw, y + py * hw))
        right.append((x - px * hw, y - py * hw))
    return left + list(reversed(right))


def tuft(pts, line, w=3.4):
    """Close an open path back along itself so it can be stroked as a shape."""
    return pts


# --------------------------------------------------------------- face/body
FACE = (Path()
        .M((256, 66))
        .C((312, 66), (364, 100), (366, 166))
        .C((368, 204), (363, 232), (355, 256))
        .C((342, 292), (316, 330), (284, 348))
        .C((273, 356), (239, 356), (228, 348))
        .C((196, 330), (170, 292), (157, 256))
        .C((149, 232), (144, 204), (146, 166))
        .C((148, 100), (200, 66), (256, 66))).pts

HAIRLINE = [(368, 246), (354, 198), (338, 228), (320, 186), (300, 220),
            (278, 184), (256, 216), (234, 182), (212, 218), (190, 188),
            (170, 224), (152, 196), (144, 244)]


def head(lay, skin, skin_sh):
    lay.shape(FACE, skin, LINE, 4.4)
    cheek = (Path().M((159, 232)).C((164, 284), (192, 324), (230, 344))
             .C((246, 352), (266, 352), (282, 344))
             .C((320, 324), (348, 284), (353, 232))
             .C((336, 296), (302, 332), (256, 332))
             .C((210, 332), (176, 296), (159, 232))).pts
    lay.shape(cheek, skin_sh)
    for x, s in ((146, -1), (366, 1)):
        ear = (Path().M((x, 208)).C((x + s * 15, 198), (x + s * 17, 250), (x, 260))).pts
        lay.shape([(x, 206)] + ear + [(x, 260)], skin, LINE, 3.0)
        lay.shape([(x + s * 5, 214), (x + s * 11, 220), (x + s * 11, 240), (x + s * 5, 248)], skin_sh)
    return lay


RIM = (168, 178, 208, 210)


def rim(lay, edge, color, w, clip):
    """Light along a silhouette edge, clipped so it stays inside the shape."""
    r = Layer(W, H)
    r.stroke(edge, color, w, closed=False)
    lay.blit(r, clip=clip)
    return lay


SHOULDERS = (Path().M((44, 512)).C((52, 446), (104, 402), (184, 386))
             .C((220, 378), (292, 378), (328, 386))
             .C((408, 402), (460, 446), (468, 512))).pts + [(468, 512), (44, 512)]

NECK = [(212, 296), (300, 296), (298, 420), (214, 420)]
COLLAR = [(194, 398), (200, 336), (256, 356), (312, 336), (318, 398), (256, 428)]


def torso(lay, cloth, cloth_sh, neck, neck_sh, collar=None, collar_hi=None,
          seam=True):
    """Shoulders, then neck, then the collar band on top — back to front."""
    lay.shape(SHOULDERS, cloth, LINE, 4.4)
    lay.shape((Path().M((44, 512)).C((52, 446), (104, 402), (184, 386))
               .L((206, 410)).C((140, 428), (86, 466), (74, 512))).pts + [(74, 512), (44, 512)],
              cloth_sh)
    lay.shape((Path().M((468, 512)).C((460, 446), (408, 402), (328, 386))
               .L((306, 410)).C((372, 428), (426, 466), (438, 512))).pts + [(438, 512), (468, 512)],
              cloth_sh)
    rim(lay, [(44, 512), (52, 446), (104, 402), (184, 386)], RIM, 9, SHOULDERS)
    rim(lay, [(468, 512), (460, 446), (408, 402), (328, 386)], RIM, 9, SHOULDERS)

    lay.shape(NECK, neck, LINE, 3.6)
    lay.shape([(226, 296), (286, 296), (286, 356), (226, 356)], neck_sh)

    if collar is not None:
        lay.shape(COLLAR, collar, LINE, 4.0)
        lay.shape([(200, 336), (256, 356), (312, 336), (308, 350), (256, 372), (204, 350)],
                  collar_hi or cloth_sh)
        rim(lay, [(200, 338), (256, 358), (312, 338)], collar_hi or cloth_sh, 5, COLLAR)
        if seam:
            lay.stroke([(256, 428), (256, 512)], cloth_sh, 3.4, closed=False)
            lay.stroke([(150, 470), (256, 440), (362, 470)], cloth_sh, 3.0, closed=False)
    return lay


def nose(lay, y=290, x=256):
    p = Path().M((x - 3, y - 16)).C((x + 13, y - 6), (x + 13, y + 5), (x - 5, y + 8))
    lay.stroke(p.pts, LINE, 3.0, closed=False)
    return lay


def mouth(lay, y=320, w=24, curve=7.0, x=256, line=LINE, thick=3.4):
    p = Path().M((x - w, y)).C((x - w * 0.4, y + curve), (x + w * 0.4, y + curve), (x + w, y))
    lay.stroke(p.pts, line, thick, closed=False)
    return lay


def hair_cap(lay, base, inner=LINE, w=4.4):
    lay.shape(HAIRLINE + [(146, 248)], base, inner, w)
    return lay


# ------------------------------------------------------------------- 五条悟
def gojo():
    lay = Layer(W, H)
    torso(lay, GOJO_UNI, GOJO_UNI_SH, GOJO_SKIN, GOJO_SKIN_SH,
          collar=GOJO_UNI, collar_hi=(86, 90, 112, 255))
    head(lay, GOJO_SKIN, GOJO_SKIN_SH)

    # ragged cap sitting on the skull, hairline zig-zag over the brow
    cap = (Path().M((144, 244)).C((134, 160), (154, 92), (220, 62))
           .C((258, 44), (308, 50), (340, 80))
           .C((378, 114), (380, 192), (368, 246))).pts
    lay.shape(cap + HAIRLINE, GOJO_HAIR, LINE, 4.4)

    # Spikes sweep up and back rather than radiating like a sea urchin.
    # The widest tips stay inside x=112..404 so the silhouette reads as hair.
    spikes = [
        ((178, 154), (144, 40), (226, 112), 12),
        ((224, 100), (206, 6), (272, 88), 7),
        ((280, 90), (310, 2), (326, 112), -2),
        ((324, 108), (372, 40), (352, 142), -8),
        ((352, 146), (386, 96), (362, 190), -9),
        ((364, 194), (392, 202), (356, 232), -5),
        ((150, 180), (128, 124), (146, 222), 10),
        ((146, 220), (132, 232), (154, 246), 7),
        ((198, 114), (170, 44), (250, 92), 9),
        ((296, 98), (336, 40), (330, 126), -3),
    ]
    for a, tip, b, bow in spikes:
        lay.shape(strand(a, tip, b, bow=bow), GOJO_HAIR, LINE, 3.0)

    # fringe shadow on the forehead, then the bangs that cast it
    lay.shape((Path().M((158, 178)).C((194, 150), (318, 148), (356, 178))
               .C((332, 168), (300, 160), (256, 160))
               .C((212, 160), (184, 168), (158, 178))).pts, GOJO_SKIN_SH)
    bangs = [
        ((172, 172), (162, 236), (212, 174), 8),
        ((204, 162), (200, 232), (250, 164), 5),
        ((246, 160), (260, 226), (294, 166), -5),
        ((290, 168), (314, 230), (332, 180), -8),
        ((328, 182), (348, 218), (354, 200), -6),
    ]
    for a, tip, b, bow in bangs:
        lay.shape(strand(a, tip, b, bow=bow), GOJO_HAIR, LINE, 2.8)

    eye(lay, 203, 240, 70, 48, GOJO_EYE, glow=GOJO_GLOW, style="sharp")
    eye(lay, 309, 240, 70, 48, GOJO_EYE, glow=GOJO_GLOW, style="sharp")
    brow(lay, 203, 192, 62, tilt=6, thick=6, color=GOJO_HAIR_DK)
    brow(lay, 309, 192, 62, tilt=-6, thick=6, color=GOJO_HAIR_DK)
    nose(lay, y=278)
    mouth(lay, y=306, w=26, curve=6)
    return lay


# ------------------------------------------------------------------- 宿傩
SUKU_HAIRLINE = [(368, 240), (352, 196), (334, 226), (316, 190), (296, 222),
                 (274, 186), (252, 218), (230, 184), (208, 220), (186, 190),
                 (166, 228), (150, 198), (144, 240)]


def sukuna():
    lay = Layer(W, H)
    torso(lay, SUKU_CLOTH, SUKU_CLOTH_SH, SUKU_SKIN, SUKU_SKIN_SH,
          collar=SUKU_CLOTH, collar_hi=(126, 120, 138, 255))
    head(lay, SUKU_SKIN, SUKU_SKIN_SH)

    cap = (Path().M((142, 240)).C((132, 158), (152, 90), (218, 60))
           .C((256, 42), (306, 48), (338, 78))
           .C((376, 112), (378, 190), (366, 242))).pts
    lay.shape(cap + SUKU_HAIRLINE, SUKU_HAIR, LINE, 4.4)

    # shorter, harder spikes than Gojo's — he reads as bristling, not fluffy
    spikes = [
        ((180, 150), (152, 66), (226, 112), 10),
        ((226, 100), (214, 24), (270, 90), 6),
        ((278, 92), (308, 18), (322, 110), -3),
        ((318, 106), (356, 48), (348, 138), -7),
        ((350, 142), (378, 96), (360, 186), -8),
        ((362, 190), (386, 196), (356, 228), -5),
        ((152, 176), (134, 118), (148, 220), 9),
        ((146, 216), (134, 228), (154, 244), 6),
        ((204, 112), (188, 48), (250, 92), 8),
        ((292, 96), (322, 44), (326, 124), -3),
    ]
    for a, tip, b, bow in spikes:
        lay.shape(strand(a, tip, b, bow=bow), SUKU_HAIR, LINE, 3.0)

    # sharp bangs that cut across the brow
    bangs = [
        ((166, 176), (186, 246), (214, 180), 7),
        ((204, 168), (222, 250), (252, 172), 5),
        ((246, 168), (268, 244), (292, 176), -5),
        ((288, 176), (312, 240), (328, 188), -7),
        ((324, 190), (344, 224), (352, 204), -5),
        ((176, 178), (150, 226), (166, 200), 9),
    ]
    for a, tip, b, bow in bangs:
        lay.shape(strand(a, tip, b, bow=bow), SUKU_HAIR, LINE, 2.8)

    eye(lay, 203, 244, 68, 40, SUKU_EYE, style="sharp", sclera=(246, 240, 238, 255))
    eye(lay, 309, 244, 68, 40, SUKU_EYE, style="sharp", sclera=(246, 240, 238, 255))
    brow(lay, 203, 196, 64, tilt=9, thick=6, color=SUKU_HAIR)
    brow(lay, 309, 196, 64, tilt=-9, thick=6, color=SUKU_HAIR)

    # Sukuna's tattoos: one bar under each eye and a stroke down each cheek.
    # Kept sparse on purpose — extra bars turn his face into a tiger's.
    for cx, s in ((203, -1), (309, 1)):
        lay.shape([(cx - 30, 272), (cx + 30, 270), (cx + 30, 278), (cx - 30, 281)], SUKU_MARK)
        lay.shape([(cx + s * 26, 286), (cx + s * 44, 306), (cx + s * 36, 316), (cx + s * 20, 296)],
                  SUKU_MARK)
    lay.shape([(176, 300), (204, 318), (199, 327), (171, 310)], SUKU_MARK)
    lay.shape([(336, 300), (308, 318), (313, 327), (341, 310)], SUKU_MARK)
    nose(lay, y=282)
    mouth(lay, y=312, w=30, curve=3)
    return lay


# ------------------------------------------------------------------- 虎杖悠仁
YUJI_HAIRLINE = [(360, 238), (346, 202), (330, 230), (312, 196), (292, 226),
                 (270, 194), (248, 224), (226, 194), (204, 226), (184, 200),
                 (166, 232), (152, 206), (146, 236)]


def yuji():
    lay = Layer(W, H)
    torso(lay, YUJI_UNI, YUJI_UNI_SH, YUJI_SKIN, YUJI_SKIN_SH,
          collar=YUJI_UNI, collar_hi=YUJI_COLLAR)
    head(lay, YUJI_SKIN, YUJI_SKIN_SH)

    # Yuji's hair is short and round: a low cap with stubby points, so he does
    # not share Gojo's tall spiked silhouette.
    cap = (Path().M((146, 240)).C((138, 172), (158, 116), (216, 88))
           .C((254, 70), (302, 76), (332, 104))
           .C((364, 134), (368, 198), (358, 240))).pts
    lay.shape(cap + YUJI_HAIRLINE, YUJI_HAIR, LINE, 4.4)

    spikes = [
        ((182, 160), (168, 106), (226, 128), 8),
        ((226, 116), (224, 66), (270, 110), 5),
        ((276, 110), (300, 62), (318, 128), -3),
        ((316, 124), (346, 84), (342, 150), -6),
        ((344, 152), (366, 116), (356, 188), -7),
        ((156, 184), (142, 140), (150, 222), 8),
        ((150, 216), (140, 228), (158, 242), 5),
        ((204, 126), (190, 78), (250, 108), 7),
        ((290, 110), (318, 72), (324, 132), -3),
    ]
    for a, tip, b, bow in spikes:
        lay.shape(strand(a, tip, b, bow=bow), YUJI_HAIR, LINE, 3.0)

    # forward-swept fringe, softer than Sukuna's
    bangs = [
        ((170, 178), (176, 240), (212, 180), 6),
        ((204, 170), (212, 244), (250, 174), 4),
        ((246, 172), (258, 240), (292, 178), -4),
        ((288, 178), (308, 232), (326, 190), -6),
        ((322, 192), (342, 220), (350, 204), -5),
    ]
    for a, tip, b, bow in bangs:
        lay.shape(strand(a, tip, b, bow=bow), YUJI_HAIR, LINE, 2.8)

    eye(lay, 203, 242, 68, 46, YUJI_EYE, style="normal")
    eye(lay, 309, 242, 68, 46, YUJI_EYE, style="normal")
    brow(lay, 203, 194, 62, tilt=2, thick=6, color=YUJI_HAIR_SH)
    brow(lay, 309, 194, 62, tilt=-2, thick=6, color=YUJI_HAIR_SH)
    nose(lay, y=280)
    mouth(lay, y=310, w=26, curve=9)
    return lay


# ------------------------------------------------------------------- 魔虚罗
def mahoraga():
    lay = Layer(W, H)
    torso(lay, MAHO_BODY, MAHO_BODY_SH, MAHO_BODY, MAHO_BODY_SH,
          collar=MAHO_BODY, collar_hi=MAHO_PALE, seam=False)
    lay.shape(FACE, MAHO_BODY, LINE, 4.4)
    lay.shape((Path().M((159, 232)).C((164, 284), (192, 324), (230, 344))
               .C((246, 352), (266, 352), (282, 344))
               .C((320, 324), (348, 284), (353, 232))
               .C((336, 296), (302, 332), (256, 332))
               .C((210, 332), (176, 296), (159, 232))).pts, MAHO_BODY_SH)

    # four wings unfolding from the eye sockets — curved and layered, not bars
    for s in (-1, 1):
        ex = 256 + s * 34
        for dy, span, rise, tone in ((-40, 190, 152, MAHO_PALE),
                                     (-6, 212, 92, MAHO_WING),
                                     (30, 182, 34, MAHO_PALE),
                                     (64, 148, -14, MAHO_WING_SH)):
            a = (ex, 226 + dy - 24)
            b = (ex + s * 12, 236 + dy + 20)
            tip = (ex + s * span, 236 + dy - rise)
            lay.shape(strand(a, tip, b, bow=34 * s), tone, LINE, 3.2)
    # pale eye bands with dark pupils
    for cx in (204, 308):
        lay.shape([(cx - 30, 226), (cx + 30, 226), (cx + 30, 250), (cx - 30, 250)],
                  MAHO_PALE, LINE, 3.0)
        lay.shape([(cx - 17, 232), (cx + 17, 232), (cx + 17, 246), (cx - 17, 246)], INK)
        lay.shape([(cx - 5, 233), (cx + 5, 233), (cx + 5, 245), (cx - 5, 245)], (230, 60, 60, 255))
    # brow ridge and a wide toothed maw
    lay.shape([(206, 206), (306, 204), (306, 212), (206, 214)], MAHO_PALE)
    lay.shape((Path().M((210, 292)).C((230, 306), (282, 306), (302, 292))
               .C((292, 322), (220, 322), (210, 292))).pts, (24, 20, 28, 255), LINE, 3.4)
    for i in range(6):
        x = 218 + i * 15
        lay.shape([(x, 294), (x + 8, 294), (x + 6, 306), (x + 2, 306)], MAHO_PALE)
        lay.shape([(x, 316), (x + 8, 316), (x + 6, 305), (x + 2, 305)], MAHO_PALE)
    # eight-handled wheel
    cx, cy, r = 256, 92, 88
    lay.ring(cx, cy, r, MAHO_PALE, 9)
    for i in range(8):
        a = i * math.pi / 4 + math.pi / 8
        lay.line([(cx, cy), (cx + r * 0.94 * math.cos(a), cy + r * 0.94 * math.sin(a))],
                 MAHO_PALE, 7)
    lay.ellipse(cx, cy, 16, 16, fill=MAHO_PALE, line=LINE, w=3)
    return lay


FADE_FROM, FADE_TO = 424, 512


def finish(lay):
    """Downsample and dissolve the bottom edge.

    The cut-in draws the portrait in a fixed square, so a hard bottom edge shows
    up as a straight seam across the shoulders. Ramping the alpha out lets the
    bust melt into the halftone panel instead.
    """
    im = lay.img.resize((W, H), Image.LANCZOS)
    a = im.getchannel("A")
    px = a.load()
    span = float(FADE_TO - FADE_FROM)
    for y in range(FADE_FROM, FADE_TO):
        t = (y - FADE_FROM) / span
        k = 1.0 - t * t * (3 - 2 * t)
        for x in range(W):
            v = px[x, y]
            if v:
                px[x, y] = int(v * k)
    im.putalpha(a)
    return im


def _sheet(fns, path, names=None):
    sh = Image.new("RGBA", (W * len(fns), H), (20, 18, 26, 255))
    for i, fn in enumerate(fns):
        sh.alpha_composite(finish(fn()), (i * W, 0))
    sh.resize((W * len(fns) // 2, H // 2), Image.LANCZOS).save(path)
    print("wrote", path)


if __name__ == "__main__":
    HERE = os.path.dirname(os.path.abspath(__file__))
    out = os.path.join(HERE, "out")
    os.makedirs(out, exist_ok=True)
    # source names; the build maps them onto the game's player/boss/beast/student slots
    CHARS = [("gojo", gojo), ("sukuna", sukuna), ("mahoraga", mahoraga), ("yuji", yuji)]
    if len(sys.argv) > 1:
        pick = set(sys.argv[1:])
        CHARS = [c for c in CHARS if c[0] in pick]
    for name, fn in CHARS:
        finish(fn()).save(os.path.join(out, "%s.png" % name))
        print("wrote %s.png" % name)
    _sheet([fn for _, fn in CHARS], os.path.join(out, "sheet.png"))
