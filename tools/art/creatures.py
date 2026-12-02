"""Chapter 1 creeps from the locked group sheet 07 (D59), drawn in side view facing right: Marrella 24x14, Isoxys 24x14, trilobite 24x12.
Four light levels each, a 1 px outline in a darker shade of the creature's own colour, never pure black. Writes PH_<Species>_<Clip>_<NN>.png."""
import math

from pxl import *

# Each species adds at most 2 colours of its own to the Cambri palette (Art Bible §3).
OL_MARRELLA, CREAM = P[3], P[7]
OL_ISOXYS, SHELL_SHADE = hexc("#3F8F86"), hexc("#7FD0B6")
OL_TRILO, TRILO_WARM = P[1], P[6]


def marrella(i):
    img, d = new(24, 14)
    ph = i / 4
    sw = math.sin(2 * math.pi * ph)
    # trunk: a slim segmented body on the left, undulating with the swim wave
    for x in range(3, 15):
        yc = 7.0 + 0.8 * math.sin(2 * math.pi * (ph - x / 12))
        for y in range(round(yc - 1), round(yc + 1)):
            put(img, x, y, P[4] if (x // 2) % 2 == 0 else P[5])
    # head shield: a rounded cap facing right, lit on top
    for y in range(3, 12):
        for x in range(14, 22):
            if ((x + 0.5 - 17.5) / 4.0) ** 2 + ((y + 0.5 - 7.0) / 4.0) ** 2 <= 1:
                put(img, x, y, P[7] if y < 5 else P[5] if y < 8 else P[4])
    outline(img, lambda lit: P[5] if lit else OL_MARRELLA, mask(img))
    # two pairs of long backward-curving spines, clear of the trunk (the anatomy that identifies it)
    for sy, ex, ey in ((4.0, 1.0, 0.0), (5.2, 5.0, 2.5), (9.8, 5.0, 11.5), (11.0, 1.0, 13.0)):
        pts = [(15.0, sy)]
        for k in range(1, 15):
            t = k / 14
            pts.append((15.0 + (ex - 15.0) * t, sy + (ey - sy) * t + 0.9 * sw * t * (1 if ey < sy else -1)))
        polyline(img, pts, CREAM, 0.4)
    for lx in range(4, 14, 2):  # legs: alternate pairs lift each frame
        put(img, lx, 8 + (lx // 2 + i) % 2, P[3])
        put(img, lx, 9 + (lx // 2 + i) % 2, P[5])
    polyline(img, [(21, 5), (22, 3 + (i % 2)), (23, 2)], P[5], 0.4)  # antennae
    polyline(img, [(21, 6), (22, 5), (23, 5 - (i % 2))], P[4], 0.4)
    put(img, 19, 6, P[0])  # eye spot
    put(img, 19, 5, CREAM)
    return img


def isoxys(i):
    img, d = new(24, 14)
    ph = i / 4
    # bivalved carapace: striped oval with a lit top band
    for y in range(2, 11):
        for x in range(2, 18):
            if ((x + 0.5 - 10) / 8.0) ** 2 + ((y + 0.5 - 6.2) / 4.6) ** 2 <= 1:
                put(img, x, y, P[7] if y < 4 else P[5] if (x + y) % 4 else SHELL_SHADE)
    for y in range(8, 11):  # lower valve in shade
        for x in range(2, 18):
            if solid(img, x, y):
                put(img, x, y, SHELL_SHADE if (x + y) % 4 else P[4])
    body = mask(img)
    # large stalked eye sticking out of the front
    for (x, y, c) in ((18, 5, P[4]), (19, 4, P[4]), (19, 5, P[0]), (20, 4, P[0]), (20, 5, P[0]), (19, 3, P[0]), (20, 3, P[0]), (21, 4, P[0]), (21, 5, P[0])):
        put(img, x, y, c)
    put(img, 20, 3, CREAM)
    body = mask(img)
    outline(img, lambda lit: P[5] if lit else OL_ISOXYS, body)
    # long front and rear spines
    polyline(img, [(16, 3), (19, 1), (22, 0 + i % 2)], CREAM, 0.4)
    polyline(img, [(3, 8), (1, 10), (0, 12 - i % 2)], CREAM, 0.4)
    # paddle limbs below, beating in sequence
    for k, lx in enumerate(range(5, 16, 3)):
        off = 1 if (k + i) % 2 else 0
        put(img, lx, 11, P[4])
        put(img, lx + off, 12, P[3])
        put(img, lx + off, 13, P[5])
    return img


def trilobite(i):
    img, d = new(24, 12)
    ph = i / 4
    # dome: cephalon (right), thorax ridges, pygidium (left); flat underside at y = 9
    for x in range(2, 22):
        t = (x - 2) / 19
        top = 9 - (1.5 + 5.5 * math.sin(math.pi * (0.04 + 0.92 * t)) ** 0.8)
        for y in range(int(top), 10):
            if y + 0.5 >= top:
                ridge = 4 <= x <= 15 and x % 2 == 0
                lobe = abs(y - 6.0) < 1.6 and 3 <= x <= 16
                put(img, x, y, P[2] if ridge else P[4] if lobe else P[3] if y > top + 1.4 else P[5])
    # cephalon highlight + eye + genal spine
    for x in range(16, 21):
        put(img, x, 3 + (x - 16) // 3, P[5])
    put(img, 19, 5, P[0])
    put(img, 18, 4, CREAM)
    body = mask(img)
    outline(img, lambda lit: P[5] if lit else OL_TRILO, body)
    polyline(img, [(15, 8), (13, 10), (11, 10)], P[4], 0.4)  # genal spine
    polyline(img, [(21, 5), (23, 4 + i % 2), (23, 2)], TRILO_WARM, 0.4)  # antenna
    for k, lx in enumerate(range(4, 20, 3)):  # legs under the dome, stepping
        step = 1 if (k + i) % 2 else 0
        put(img, lx + step, 10, P[3])
        put(img, lx + step - 1 + 2 * step, 11, P[2])
    return img


SPECIES = {"Marrella": marrella, "Isoxys": isoxys, "Trilobite": trilobite}


def build():
    out = {}
    for name, fn in SPECIES.items():
        frames = [fn(i) for i in range(4)]
        for i, f in enumerate(frames):
            save(f, f"PH_{name}_Swim_{i:02d}" if name != "Trilobite" else f"PH_{name}_Crawl_{i:02d}")
        out[name] = frames
    return out


if __name__ == "__main__":
    out = build()
    preview([f for fr in out.values() for f in fr], "creatures", scale=10, cols=4)
