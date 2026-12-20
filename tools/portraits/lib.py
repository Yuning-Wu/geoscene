"""Supersampled vector drawing helpers for the cut-in portraits.

Everything is authored on a 512x512 grid and drawn at SS times that size, then
downsampled with LANCZOS. That gives clean anti-aliased edges without needing a
browser or an SVG rasteriser.

Coordinate system matches the game's cut-in panel: origin top-left, y grows down.
"""
from PIL import Image, ImageDraw, ImageChops
import math

SS = 4


def cubic(p0, p1, p2, p3, n=26):
    out = []
    for i in range(n + 1):
        t = i / n
        u = 1 - t
        out.append((
            u * u * u * p0[0] + 3 * u * u * t * p1[0] + 3 * u * t * t * p2[0] + t * t * t * p3[0],
            u * u * u * p0[1] + 3 * u * u * t * p1[1] + 3 * u * t * t * p2[1] + t * t * t * p3[1],
        ))
    return out


def quad(p0, p1, p2, n=18):
    out = []
    for i in range(n + 1):
        t = i / n
        u = 1 - t
        out.append((
            u * u * p0[0] + 2 * u * t * p1[0] + t * t * p2[0],
            u * u * p0[1] + 2 * u * t * p1[1] + t * t * p2[1],
        ))
    return out


class Path:
    """Tiny path builder: M / L / C / Q, flattened to a point list."""

    def __init__(self):
        self.pts = []
        self.cur = (0, 0)

    def M(self, p):
        self.cur = p
        self.pts = [p]
        return self

    def L(self, *ps):
        for p in ps:
            self.pts.append(p)
            self.cur = p
        return self

    def C(self, c1, c2, p, n=26):
        self.pts.extend(cubic(self.cur, c1, c2, p, n)[1:])
        self.cur = p
        return self

    def Q(self, c, p, n=18):
        self.pts.extend(quad(self.cur, c, p, n)[1:])
        self.cur = p
        return self

    def mirror_x(self, axis=256.0):
        """Return the x-mirrored copy of this path (handy for symmetric faces)."""
        m = Path()
        m.pts = [(2 * axis - x, y) for x, y in self.pts]
        return m


def _rgba(c):
    if isinstance(c, tuple) and len(c) == 3:
        return c + (255,)
    return c


def mix(a, b, t):
    a, b = _rgba(a), _rgba(b)
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(4))


def shade(c, t=-0.22):
    """Darken toward the line colour; used for the single cel shading tone."""
    return mix(c, (0, 0, 0, 255), -t if t < 0 else t)


def light(c, t=0.3):
    return mix(c, (255, 255, 255, 255), t)


def _ellipse_pts(cx, cy, rx, ry, n=48):
    return [(cx + rx * math.cos(2 * math.pi * i / n), cy + ry * math.sin(2 * math.pi * i / n))
            for i in range(n)]


class Layer:
    def __init__(self, w, h, ss=SS):
        self.w, self.h, self.ss = w, h, ss
        self.img = Image.new("RGBA", (w * ss, h * ss), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img)

    # -- geometry helpers -------------------------------------------------
    def _p(self, pts):
        s = self.ss
        return [(x * s, y * s) for x, y in pts]

    def _w(self, w):
        return max(1, int(round(w * self.ss)))

    # -- primitives -------------------------------------------------------
    def poly(self, pts, fill):
        self.d.polygon(self._p(pts), fill=_rgba(fill))
        return self

    def stroke(self, pts, color, w=3.0, closed=True):
        p = self._p(pts)
        if closed and len(p) > 2:
            p = p + [p[0]]
        self.d.line(p, fill=_rgba(color), width=self._w(w), joint="curve")
        r = self._w(w) / 2.0
        for (x, y) in (p[0], p[-1]):
            self.d.ellipse([x - r, y - r, x + r, y + r], fill=_rgba(color))
        return self

    def shape(self, pts, fill, line=None, w=3.0):
        """Fill, then lay the line art on top of the boundary."""
        self.poly(pts, fill)
        if line is not None:
            self.stroke(pts, line, w)
        return self

    def ellipse(self, cx, cy, rx, ry, fill=None, line=None, w=3.0):
        box = [cx - rx, cy - ry, cx + rx, cy + ry]
        if fill is not None:
            self.d.ellipse(self._p_box(box), fill=_rgba(fill))
        if line is not None:
            self.d.ellipse(self._p_box(box), outline=_rgba(line), width=self._w(w))
        return self

    def _p_box(self, b):
        s = self.ss
        return [b[0] * s, b[1] * s, b[2] * s, b[3] * s]

    def bar(self, x0, y0, x1, y1, fill):
        self.d.rectangle(self._p_box([x0, y0, x1, y1]), fill=_rgba(fill))
        return self

    def line(self, pts, color, w=3.0):
        self.d.line(self._p(pts), fill=_rgba(color), width=self._w(w), joint="curve")
        return self

    def ring(self, cx, cy, r, color, w=3.0):
        self.d.ellipse(self._p_box([cx - r, cy - r, cx + r, cy + r]),
                       outline=_rgba(color), width=self._w(w))
        return self

    # -- compositing ------------------------------------------------------
    def blit(self, other, clip=None):
        """Composite another Layer. `clip` is a point list acting as a stencil."""
        src = other.img
        if clip is not None:
            m = Image.new("L", src.size, 0)
            ImageDraw.Draw(m).polygon(other._p(clip), fill=255)
            src = src.copy()
            src.putalpha(ImageChops.multiply(src.getchannel("A"), m))
        self.img.alpha_composite(src)
        return self

    def halftone(self, pts, color, pitch=7.0, r=1.6, offset=(0, 0)):
        """Dot screen inside a polygon — the manga texture used on the panels."""
        m = Image.new("L", self.img.size, 0)
        ImageDraw.Draw(m).polygon(self._p(pts), fill=255)
        dots = Image.new("L", self.img.size, 0)
        dd = ImageDraw.Draw(dots)
        s = self.ss
        step = max(1, int(pitch * s))
        rr = r * s
        rows = int(self.h * s / step) + 2
        cols = int(self.w * s / step) + 2
        for j in range(rows):
            for i in range(cols):
                x = i * step + (step / 2 if j % 2 else 0) + offset[0] * s
                y = j * step + offset[1] * s
                dd.ellipse([x - rr, y - rr, x + rr, y + rr], fill=255)
        dots = ImageChops.multiply(dots, m)
        col = Image.new("RGBA", self.img.size, _rgba(color))
        col.putalpha(ImageChops.multiply(dots, col.getchannel("A")))
        self.img.alpha_composite(col)
        return self

    def blur_shadow(self, pts, color, blur=9, offset=(0, 0)):
        from PIL import ImageFilter
        sh = Layer(self.w, self.h, self.ss)
        sh.poly([(x + offset[0], y + offset[1]) for x, y in pts], color)
        sh.img = sh.img.filter(ImageFilter.GaussianBlur(blur * self.ss))
        self.img.alpha_composite(sh.img)
        return self

    # -- output -----------------------------------------------------------
    def save(self, path, size=None):
        w, h = (size or (self.w, self.h))
        out = self.img.resize((w, h), Image.LANCZOS)
        out.save(path)
        return out


# ---------------------------------------------------------------- palettes
LINE = (28, 24, 34, 255)
INK = (20, 17, 24, 255)


def eye(lay, cx, cy, w, h, iris, *, line=LINE, style="normal", tilt=0.0,
        sclera=(252, 250, 250, 255), glow=None):
    """One anime eye: sclera + iris + pupil + highlight + lash line.

    `style`: normal | sharp | soft
    """
    rx, ry = w / 2.0, h / 2.0
    lid = Path().M((cx - rx, cy + ry * 0.18))
    if style == "sharp":
        lid.C((cx - rx * 0.9, cy - ry * 0.72), (cx - rx * 0.15, cy - ry * 1.06), (cx + rx * 0.42, cy - ry * 0.86))
        lid.C((cx + rx * 0.78, cy - ry * 0.72), (cx + rx * 0.94, cy - ry * 0.42), (cx + rx, cy + ry * 0.12))
    elif style == "soft":
        lid.C((cx - rx * 0.86, cy - ry * 0.78), (cx - rx * 0.1, cy - ry * 1.12), (cx + rx * 0.52, cy - ry * 0.92))
        lid.C((cx + rx * 0.84, cy - ry * 0.78), (cx + rx, cy - ry * 0.36), (cx + rx, cy + ry * 0.16))
    else:
        lid.C((cx - rx * 0.88, cy - ry * 0.80), (cx - rx * 0.12, cy - ry * 1.08), (cx + rx * 0.48, cy - ry * 0.88))
        lid.C((cx + rx * 0.82, cy - ry * 0.74), (cx + rx * 0.98, cy - ry * 0.34), (cx + rx, cy + ry * 0.16))
    lid.C((cx + rx * 0.90, cy + ry * 0.62), (cx + rx * 0.42, cy + ry * 0.98), (cx - rx * 0.06, cy + ry * 0.98))
    lid.C((cx - rx * 0.52, cy + ry * 0.98), (cx - rx * 0.92, cy + ry * 0.72), (cx - rx, cy + ry * 0.18))
    shape = lid.pts

    # iris drawn on its own layer so it can be stencilled to the eye opening
    inner = Layer(lay.w, lay.h, lay.ss)
    iy = cy + ry * 0.06
    irx, iry = w * 0.30, h * 0.40
    if glow:
        inner.ellipse(cx, iy, irx * 1.6, iry * 1.6, fill=glow)
    inner.ellipse(cx, iy, irx, iry, fill=iris)
    # lighter lower half, the usual anime iris ramp
    iris_low = Layer(lay.w, lay.h, lay.ss)
    iris_low.ellipse(cx, iy + iry * 0.46, irx * 1.05, iry * 0.74, fill=light(iris, 0.46))
    inner.blit(iris_low, clip=_ellipse_pts(cx, iy, irx, iry))
    inner.ellipse(cx, iy + iry * 0.10, irx * 0.60, iry * 0.72, fill=shade(iris, 0.35))
    inner.ellipse(cx, iy + iry * 0.06, irx * 0.34, iry * 0.50, fill=INK)
    inner.ellipse(cx - irx * 0.40, iy - iry * 0.42, irx * 0.30, iry * 0.34, fill=(255, 255, 255, 255))
    inner.ellipse(cx + irx * 0.44, iy + iry * 0.46, irx * 0.17, iry * 0.20, fill=(255, 255, 255, 220))

    lay.ellipse(cx, cy, rx, ry, fill=sclera)
    lay.blit(inner, clip=shape)
    # lash line: heavy on top, feathered at the outer corner
    thick = max(2.6, h * 0.19)
    top = lid.pts[:len(lid.pts) // 2 + 2]
    lay.stroke(top, line, thick, closed=False)
    lay.stroke(lid.pts[len(lid.pts) // 2:], line, max(1.4, thick * 0.42), closed=False)
    return lay


def brow(lay, cx, cy, w, tilt=0.0, thick=5.0, color=LINE):
    """Angular anime eyebrow. tilt>0 raises the outer end."""
    p = Path().M((cx - w / 2, cy + tilt))
    p.C((cx - w * 0.18, cy + tilt - thick * 0.35), (cx + w * 0.16, cy - tilt - thick * 1.1),
        (cx + w / 2, cy - tilt))
    pts = p.pts
    under = [(x, y + thick) for x, y in reversed(pts)]
    lay.poly(pts + under, color)
    return lay
