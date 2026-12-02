"""Tiny pixel-art toolkit for the PH_* placeholder sprites (D52, D61). Hard pixels only: alpha is 0 or 255, no anti-aliasing.

Everything here draws into Pillow RGBA images with ImageDraw (which does not anti-alias) and writes PNGs under Assets/_Project/Art/_Placeholder.
"""
import math
import os
import random

from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "_Project", "Art", "_Placeholder")
PREVIEW = os.path.join(ROOT, "Temp", "art_preview")  # Temp/ is git-ignored


def hexc(s, a=255):
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16), a)


# Art Bible §3: Cambri / Thềm Nông, dark to light.
P = [hexc(h) for h in ("#0B2A3A", "#12445A", "#1D6B7D", "#2F9A9A", "#5CC7B8", "#A8E6CF", "#D9B36C", "#F2E6B1")]
DANGER, COLLECT, INTERACT = hexc("#D9434B"), hexc("#F5D547"), hexc("#8FE3FF")
JADE, VOID = hexc("#3EF0C8"), hexc("#06080C")
CLEAR = (0, 0, 0, 0)


def new(w, h):
    img = Image.new("RGBA", (w, h), CLEAR)
    return img, ImageDraw.Draw(img)


def put(img, x, y, c):
    x, y = int(round(x)), int(round(y))
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((x, y), c)


def get(img, x, y):
    return img.getpixel((x, y)) if 0 <= x < img.width and 0 <= y < img.height else CLEAR


def solid(img, x, y):
    return get(img, x, y)[3] > 0


def mask(img):
    return {(x, y) for y in range(img.height) for x in range(img.width) if img.getpixel((x, y))[3] > 0}


def outline(img, shade_fn, only=None):
    """1 px outline around the opaque pixels. shade_fn(lit_side) -> colour; the lit side is above the body (light comes from the top).
    only: restrict the outline to pixels of this set (so thin filaments drawn later are not outlined)."""
    body = only if only is not None else mask(img)
    ring = {}
    for (x, y) in body:
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            q = (x + dx, y + dy)
            if q not in body and not solid(img, *q):
                ring[q] = ring.get(q, False) or (dy == 1)  # the body is below this pixel: lit side
    for (x, y), lit in ring.items():
        put(img, x, y, shade_fn(lit))


def polyline(img, pts, c, step=0.5):
    """Smooth 1 px curve through float points (Catmull-Rom-free: linear between dense samples)."""
    last = None
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(1, int(max(abs(x1 - x0), abs(y1 - y0)) / step))
        for i in range(n + 1):
            p = (round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n))
            if p != last:
                put(img, p[0], p[1], c)
                last = p


def disc(img, cx, cy, r, c):
    for y in range(int(cy - r - 1), int(cy + r + 2)):
        for x in range(int(cx - r - 1), int(cx + r + 2)):
            if (x + 0.5 - cx) ** 2 + (y + 0.5 - cy) ** 2 <= r * r:
                put(img, x, y, c)


def smooth(a, b, t):
    t = max(0.0, min(1.0, (t - a) / (b - a)))
    return t * t * (3 - 2 * t)


BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]


def dither(x, y, level):
    """True where an ordered-dither pattern at `level` (0..1) is on."""
    return level > (BAYER[y % 4][x % 4] + 0.5) / 16


def tint(c, toward, k):
    return tuple(int(c[i] + (toward[i] - c[i]) * k) for i in range(3)) + (c[3],)


def posterize(img, ramp):
    """Maps every opaque pixel to the closest-luma colour of `ramp` (keeps death frames inside the palette)."""
    out = img.copy()
    luma = lambda c: 0.3 * c[0] + 0.59 * c[1] + 0.11 * c[2]
    for (x, y) in mask(img):
        l = luma(img.getpixel((x, y)))
        out.putpixel((x, y), min(ramp, key=lambda r: abs(luma(r) - l)))
    return out


def save(img, name):
    os.makedirs(OUT, exist_ok=True)
    img.save(os.path.join(OUT, name + ".png"))


def preview(frames, name, scale=6, bg=P[0], cols=None):
    """Writes Temp/art_preview/<name>.png: frames in a grid on a dark background, nearest-neighbour upscaled (for my eyes only)."""
    os.makedirs(PREVIEW, exist_ok=True)
    cols = cols or len(frames)
    rows = (len(frames) + cols - 1) // cols
    w, h = frames[0].size
    sheet = Image.new("RGBA", (cols * (w + 2) + 2, rows * (h + 2) + 2), bg)
    for i, f in enumerate(frames):
        sheet.alpha_composite(f, (2 + (i % cols) * (w + 2), 2 + (i // cols) * (h + 2)))
    sheet.resize((sheet.width * scale, sheet.height * scale), Image.NEAREST).save(os.path.join(PREVIEW, name + ".png"))


def rng(seed):
    return random.Random(seed)


def wave(t, phase, waves=1.2):
    return math.sin(2 * math.pi * (waves * t - phase))
