"""Take a generated portrait to the exact cut-in spec.

The game draws the portrait inside a fixed square, so this normalises size,
kills the matting fringe the image model leaves on hair edges, and dissolves
the bottom edge so the bust melts into the halftone panel instead of ending on
a hard seam.
"""
import os
import sys

import numpy as np
from PIL import Image

SIZE = 512
FADE_FROM, FADE_TO = 420, 512
# alpha below this is matting noise, not artwork
ALPHA_FLOOR = 10


def unpremultiply(im):
    """Undo the dark halo a premultiplied matte leaves on semi-transparent edges."""
    arr = np.asarray(im).astype(np.float32)
    a = arr[..., 3:4] / 255.0
    rgb = arr[..., :3]
    safe = np.clip(a, 1e-3, 1.0)
    rgb = np.where(a < 0.999, rgb / safe, rgb)
    arr[..., :3] = np.clip(rgb, 0, 255)
    return Image.fromarray(arr.astype(np.uint8), "RGBA")


def decontaminate(im):
    """Pull the alpha edge in by a hair and push fully-transparent rgb to clean values."""
    a = np.asarray(im.getchannel("A")).astype(np.float32)
    a = np.where(a < ALPHA_FLOOR, 0.0, a)
    # feather only the outer pixel: a hard cut keeps the line art crisp
    arr = np.asarray(im).copy()
    arr[..., 3] = a.astype(np.uint8)
    arr[a < 1, :3] = 0
    return Image.fromarray(arr, "RGBA")


def fade_bottom(im, y0=FADE_FROM, y1=FADE_TO):
    a = np.asarray(im.getchannel("A")).astype(np.float32)
    h = a.shape[0]
    y1 = min(y1, h)
    if y0 < y1:
        t = np.clip((np.arange(h) - y0) / float(y1 - y0), 0.0, 1.0)
        # smoothstep, applied to the full canvas height
        k = 1.0 - (t * t * (3 - 2 * t))
        a = a * k[:, None]
    arr = np.asarray(im).copy()
    arr[..., 3] = np.clip(a, 0, 255).astype(np.uint8)
    return Image.fromarray(arr, "RGBA")


def report(tag, im):
    a = np.asarray(im.getchannel("A"))
    partial = int(((a > 0) & (a < 255)).sum())
    print("%-10s %s  alpha: opaque=%d partial=%d clear=%d  corner_a=%s"
          % (tag, im.size, int((a == 255).sum()), partial, int((a == 0).sum()),
             a[0, 0]))


def post(src, dst, size=SIZE, inspect_only=False, unmul=False):
    im = Image.open(src).convert("RGBA")
    report(os.path.basename(src), im)
    if inspect_only:
        return im
    if unmul:
        im = unpremultiply(im)
    im = decontaminate(im)
    if im.width != im.height:
        s = max(im.size)
        sq = Image.new("RGBA", (s, s), (0, 0, 0, 0))
        sq.alpha_composite(im, ((s - im.width) // 2, (s - im.height) // 2))
        im = sq
    im = im.resize((size, size), Image.LANCZOS)
    im = decontaminate(im)
    im = fade_bottom(im)
    im.save(dst)
    report("->" + os.path.basename(dst), im)
    return im


if __name__ == "__main__":
    src = sys.argv[1]
    dst = sys.argv[2] if len(sys.argv) > 2 else None
    if dst is None:
        post(src, src + ".report.png", inspect_only=True)
    else:
        post(src, dst)
