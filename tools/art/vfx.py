"""Pixel VFX sprites (Art Bible §6: 1-4 px, at most 3 colours, no soft alpha). Writes PH_Fx_*.png.
Smear: the bite crescent, 3 frames per direction (right; left is a flip), in the character colours. Bubbles, a white pixel for particles, a DNA spark."""
import math

from pxl import *

LIGHT, BASE = hexc("#FFE3C7"), hexc("#F2A07B")


def smear(direction, frame):
    """Right-facing crescent, 26x26; Up and Down are the same shape turned a quarter here, so the engine never rotates sprites."""
    size, grow = 26, (0.62, 0.9, 1.0)[frame]
    img, _ = new(size, size)
    for y in range(size):
        for x in range(size):
            dx, dy = x + 0.5 + 2, y + 0.5 - size / 2
            r, ang = math.hypot(dx, dy), math.atan2(dy, dx)
            if abs(ang) >= math.pi / 3:
                continue
            width = 5.5 * math.cos(ang * 1.5) * (0.6 + 0.4 * grow)
            off = abs(r - 18 * grow)
            if off < width and not (frame == 2 and not dither(x, y, 0.55)):
                put(img, x, y, LIGHT if off < width * 0.45 else BASE)
    return img if direction == "Right" else img.rotate(90 if direction == "Up" else -90)


def bubble(r):
    img, d = new(2 * r + 1, 2 * r + 1)
    for a in range(0, 360, 360 // max(8, 6 * r)):
        put(img, r + r * math.cos(math.radians(a)), r + r * math.sin(math.radians(a)), P[5])
    put(img, r - r // 2, r - r // 2, P[7])
    return img


def build():
    out = []
    for d in ("Right", "Up", "Down"):
        for f in range(3):
            im = smear(d, f)
            save(im, f"PH_Fx_Smear{d}_{f:02d}")
            out.append(im)
    for r in (1, 2, 3):
        im = bubble(r)
        save(im, f"PH_Fx_Bubble_{r - 1}")
        out.append(im)
    px, _ = new(1, 1); px.putpixel((0, 0), (255, 255, 255, 255)); save(px, "PH_Fx_Pixel")
    dna, _ = new(3, 3)
    for x, y in ((1, 0), (0, 1), (1, 1), (2, 1), (1, 2)): dna.putpixel((x, y), COLLECT)
    dna.putpixel((1, 1), P[7]); save(dna, "PH_Fx_Dna"); out.append(dna)
    return out


if __name__ == "__main__":
    preview(build(), "vfx", scale=10, cols=8)
