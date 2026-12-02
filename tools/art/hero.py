"""Mẫu Lỗi, 48x24, facing right (D59: direction A 'misplaced embryo' + frayed tail of C; D60: size). Writes PH_Hero_<clip>_<NN>.png."""
import math

from pxl import *

W, H = 48, 24
# The character keeps the functional colours (Art Bible §3); darker shades of the same hue are the outline and shadow levels.
OL_DARK, OL_LIT = hexc("#6B3530"), hexc("#B5654F")
SHADE2, SHADE, BASE, LIGHT = hexc("#A8553E"), hexc("#C4745A"), hexc("#F2A07B"), hexc("#FFE3C7")
ORGAN2 = hexc("#8F4635")
JADE_D = hexc("#2A9C86")
GHOST = [P[1], P[2], P[3], P[5]]


def filament(img, x, y, length, angle, curve, phase, c):
    """1 px hair that sweeps back and wobbles; angle 0 = forward, pi = straight back."""
    pts = [(x, y)]
    for k in range(1, length + 1):
        a = angle + curve * k / length + 0.22 * math.sin(2 * math.pi * phase + k * 0.45)
        x, y = x + math.cos(a), y + math.sin(a)
        pts.append((x, y))
    polyline(img, pts, c, 0.35)


def hero(phase=0.0, amp=1.5, tail_x=10, head_x=38, jaw=0.0, sweep=0.0, bow=0.0, lift=0.0, squash=1.0, flare=0.0):
    img, d = new(W, H)
    cy = 12.0 + lift

    def spine(x):
        t = (x - tail_x) / (head_x - tail_x)
        return cy + (amp * (1 - t) ** 1.4 * wave(t, phase) if t < 1 else 0) + bow * max(0.0, t) ** 2

    def half(x):
        t = (x - tail_x) / (head_x + 4 - tail_x)
        return squash * (0.6 + 4.8 * smooth(0.05, 0.8, t)) * (1 - 0.55 * smooth(0.88, 1.0, t))

    # --- body: one column per x, four light levels from the top edge down
    for x in range(tail_x - 1, head_x + 5):
        yc, h = spine(x), half(x)
        for y in range(int(yc - h) - 1, int(yc + h) + 2):
            if yc - h <= y + 0.5 <= yc + h:
                u = (y + 0.5 - (yc - h)) / (2 * h)
                put(img, x, y, LIGHT if u < 0.2 else BASE if u < 0.6 else SHADE if u < 0.86 else SHADE2)
    body = mask(img)

    # --- notochord: faint jade thread with V-shaped myomere ticks above it
    for x in range(tail_x + 3, head_x - 5):
        yn = round(spine(x) - 0.8)
        put(img, x, yn, JADE_D if x % 5 == 0 else JADE)
        if x % 4 == 0:
            for k in range(3):
                if solid(img, x + k, yn - 2 + k) and (x + k, yn - 2 + k) in body:
                    put(img, x + k, yn - 2 + k, LIGHT)
    # --- organs in the wrong place (belly, behind the notochord)
    for ox, oy, r, c in ((tail_x + 8, 2.3, 2.3, SHADE2), (tail_x + 12.5, 1.4, 1.6, ORGAN2), (tail_x + 5, 1.8, 1.2, ORGAN2)):
        if half(ox) > 3:
            disc(img, ox, spine(ox) + oy, r, c)
            put(img, ox - 1, spine(ox) + oy - 1, SHADE)

    # --- eye: huge, dark glass with a teal rim and a highlight that is always drawn (Art Bible §2)
    ex, ey = head_x - 1.0, spine(head_x) - 0.6
    disc(img, ex, ey, 4.9, OL_DARK)
    disc(img, ex, ey, 3.9, P[0])
    for y in range(int(ey) - 4, int(ey) + 5):
        for x in range(int(ex) - 4, int(ex) + 5):
            if get(img, x, y) == P[0] and (x + 0.5 - ex) + (y + 0.5 - ey) > 2.2:
                put(img, x, y, P[2])
    for dx, dy in ((-2, -2), (-1, -2), (-2, -1)):
        put(img, ex + dx, ey + dy, LIGHT)
    put(img, ex + 1.6, ey + 2.0, P[5])
    solid_mask = mask(img)

    # --- jaws (closed: the tapered snout is just the body). Open: a dark maw between two jaw bars with needle teeth.
    if jaw > 0:
        hx, hy = head_x + 1.0, spine(head_x) + 2.0
        ln = 7.0
        ang = (-0.10 - 0.45 * jaw, 0.10 + 0.80 * jaw)
        tips = [(hx + ln * math.cos(a), hy + ln * math.sin(a)) for a in ang]
        if jaw > 0.25:
            d.polygon([(round(hx), round(hy - 0.5)), (round(tips[0][0]), round(tips[0][1])), (round(tips[1][0]), round(tips[1][1])), (round(hx), round(hy + 0.5))], fill=OL_DARK)
        teeth = []
        for a, (tx, ty), side in zip(ang, tips, (-1, 1)):
            nx, ny = -math.sin(a), math.cos(a)
            d.polygon([(round(hx - nx * 1.4), round(hy - ny * 1.4)), (round(hx + nx * 1.4), round(hy + ny * 1.4)),
                       (round(tx + nx * 0.4), round(ty + ny * 0.4)), (round(tx - nx * 0.4), round(ty - ny * 0.4))], fill=BASE)
            for f in (0.4, 0.65, 0.9):
                px, py = hx + (tx - hx) * f, hy + (ty - hy) * f
                teeth.append((px - nx * side * 1.7, py - ny * side * 1.7))
        if jaw > 0.25:
            for tx, ty in teeth:
                put(img, tx, ty, LIGHT)
        solid_mask = mask(img)

    outline(img, lambda lit: OL_LIT if lit else OL_DARK, solid_mask)

    # --- hairs after the outline: frayed tail (C), belly tendrils, back filaments
    back = math.pi - 0.1 * (1 - sweep)
    for k, a in enumerate((back - 0.35, back, back + 0.35)):
        filament(img, tail_x + 0.5, spine(tail_x) + 0.3, 11 - k, a * (1 - 0.35 * sweep) + 0.1 * sweep, 0.45 * (1 - sweep), phase + k * 0.17, BASE if k == 1 else SHADE)
    for x0, ln, k in ((tail_x + 15, 12, 0), (tail_x + 9, 13, 1)):
        filament(img, x0, spine(x0) + half(x0) - 0.4, ln, math.pi * (0.55 + 0.45 * sweep) - flare, 0.9 * (1 - sweep), phase + 0.3 * k, BASE)
    for x0, ln in ((tail_x + 15, 6), (tail_x + 9, 7)):
        filament(img, x0, spine(x0) - half(x0) + 0.4, ln, -math.pi * (0.7 + 0.3 * sweep) + flare, -0.4 * (1 - sweep), phase + 0.5, SHADE)
    return img


def ghost(img, k, dissolve=0.0):
    """Death: pull the colours into the cold palette and let the pixels thin out."""
    out = posterize(img, GHOST) if k >= 0.5 else img.copy()
    for (x, y) in mask(out):
        if dissolve > 0 and not dither(x, y, 1 - dissolve) and out.getpixel((x, y)) not in (LIGHT, P[0]):
            out.putpixel((x, y), CLEAR)
    return out


def lighten(img, k):
    out = img.copy()
    for (x, y) in mask(img):
        if img.getpixel((x, y)) in (LIGHT, BASE, SHADE, SHADE2):  # not the eye, jade or outline
            out.putpixel((x, y), tint(img.getpixel((x, y)), LIGHT, k))
    return out


def build():
    clips = {
        "Idle": [hero(phase=i / 4, amp=1.4) for i in range(4)],
        "Swim": [hero(phase=i / 6, amp=3.0, sweep=0.15) for i in range(6)],
        "Dash": [hero(tail_x=13, amp=0.6, squash=1.12, sweep=0.2), hero(tail_x=5, amp=0.3, squash=0.88, sweep=1.0, head_x=39),
                 hero(tail_x=6, amp=1.2, squash=0.92, sweep=0.9, phase=0.3, head_x=39)],
        "Bite": [hero(phase=0.1, amp=1.2, jaw=0.35, tail_x=11), hero(phase=0.3, amp=0.8, jaw=1.0, tail_x=8, head_x=40),
                 hero(phase=0.5, amp=0.8, jaw=0.7, tail_x=8, head_x=40, sweep=0.5), hero(phase=0.7, amp=1.2, jaw=0.2, tail_x=10)],
        "Hurt": [lighten(hero(phase=0.0, amp=0.6, bow=3.0, jaw=0.5, flare=0.5, lift=0.5, tail_x=13, squash=1.05), 0.45),
                 lighten(hero(phase=0.3, amp=1.4, bow=1.4, jaw=0.25, flare=0.25, tail_x=11), 0.2)],
        "Die": [hero(phase=0.2, amp=0.5, bow=5.0, jaw=0.6, lift=-0.5, tail_x=12), hero(phase=0.4, amp=0.4, bow=7.0, lift=-1.5, tail_x=12, squash=0.95),
                None, None],
    }
    clips["Die"][2] = ghost(hero(phase=0.5, amp=0.3, bow=8.0, lift=-2.5, tail_x=13, squash=0.9), 1, 0.15)
    clips["Die"][3] = ghost(hero(phase=0.6, amp=0.3, bow=8.0, lift=-3.5, tail_x=13, squash=0.85), 1, 0.55)
    for name, frames in clips.items():
        for i, f in enumerate(frames):
            save(f, f"PH_Hero_{name}_{i:02d}")
    return clips


if __name__ == "__main__":
    clips = build()
    allf = [f for fr in clips.values() for f in fr]
    preview(allf, "hero", scale=5, cols=6)
    print("hero frames:", len(allf))
