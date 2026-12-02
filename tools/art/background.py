"""V1 parallax layers from the locked sheet 05 (D59): far water + rays, mid rock walls, near decoration, foreground silhouettes, plus the
Anomalocaris shadow and a sun-ray sprite. All horizontally tileable at 640 px (one screen). Contrast and saturation fall off with distance.
Writes PH_Bg_v1_<Layer>.png, PH_Bg_v1_Ray.png and PH_Anomalocaris_Shadow.png."""
import math

from PIL import Image

from pxl import *

WIDTH = 640


def pn(x):
    """Smooth periodic noise in about -1..1 (periods divide the 640 px width, so layers still tile)."""
    return 0.55 * math.sin(2 * math.pi * 23 * x / WIDTH + 1.3) + 0.3 * math.sin(2 * math.pi * 41 * x / WIDTH + 0.4) + 0.15 * math.sin(2 * math.pi * 67 * x / WIDTH + 2.1)


def wrap_put(img, x, y, c):
    for off in (-WIDTH, 0, WIDTH):
        put(img, x + off, y, c)


def far(h=480):
    img, _ = new(WIDTH, h)
    ramp = [P[7], P[5], P[4], P[3], P[2], P[1], P[0]]
    r = rng(5)
    rays = [(40 + 95 * k + r.randint(-18, 18), r.uniform(0.7, 1.0), r.uniform(16, 30)) for k in range(7)]
    for y in range(h):
        base = 1.6 + 4.6 * smooth(0, h * 0.95, y) ** 0.9
        for x in range(WIDTH):
            lvl = base
            for cx, strength, hw in rays:
                dx = (x - (cx + 0.34 * y) + WIDTH / 2) % WIDTH - WIDTH / 2
                width = hw * (0.5 + 0.9 * y / h)
                if abs(dx) < width:
                    lvl -= 1.6 * strength * (1 - abs(dx) / width) * (1 - 0.85 * y / h)
            lvl = max(0.0, min(5.999, lvl))
            i = int(lvl) + (1 if lvl - int(lvl) > (BAYER[y % 4][x % 4] + 0.5) / 16 else 0)
            img.putpixel((x, y), ramp[min(i, 6)])
    # surface sparkle: small plus-shaped glints near the top
    for _ in range(60):
        x, y = r.randint(0, WIDTH - 1), r.randint(2, 70)
        c = P[7] if y < 30 else P[5]
        for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            wrap_put(img, x + dx, y + dy, c)
    return img


def mid(h=300):
    img, _ = new(WIDTH, h)
    r = rng(9)
    top = [0.0] * WIDTH
    spires = [(r.randint(0, WIDTH), r.randint(16, 40), r.randint(80, 180)) for _ in range(10)]
    for x in range(WIDTH):
        hill = 52 + 16 * math.sin(2 * math.pi * x / WIDTH * 2 + 1) + 9 * math.sin(2 * math.pi * x / WIDTH * 5)
        t = hill
        for cx, w, ht in spires:
            dx = min(abs(x - cx), WIDTH - abs(x - cx))
            if dx < w:
                t = max(t, 60 + (ht - 60) * (1 - (dx / w) ** 2.4) ** 0.6 + 4.0 * pn(x * 1.0))  # blunt rounded stacks, not triangles
        top[x] = t
    # an arch of rock (05, strip 2): a hollow cut out of a wide mass
    arch_x, arch_w = 470, 76
    for x in range(arch_x - arch_w // 2, arch_x + arch_w // 2):
        top[x] = max(top[x], 120 + 20 * math.cos((x - arch_x) / arch_w * math.pi))
    for x in range(WIDTH):
        for y in range(int(top[x])):
            yy = h - 1 - y
            lit = y > top[x] - 3
            c = P[3] if lit else P[2] if y > 24 or (x + y) % 3 else P[3]  # lighter than the gameplay rock: far things are water-tinted
            if y < 34 and dither(x, y, 0.45 * (1 - y / 34)) and not lit: c = P[1]  # fade into the water at the foot
            img.putpixel((x, yy), c)
    for x in range(arch_x - 22, arch_x + 22):  # the hole under the arch
        for y in range(0, int(40 - abs(x - arch_x) * 0.9)):
            if 20 < 120 + 0 - y and y > 14: img.putpixel((x, h - 1 - y), CLEAR)
    return img


def near(h=220):
    img, _ = new(WIDTH, h)
    r = rng(13)
    for x in range(WIDTH):
        ridge = 46 + 14 * math.sin(2 * math.pi * x / WIDTH * 3) + 6 * math.sin(2 * math.pi * x / WIDTH * 8 + 2)
        for y in range(int(ridge)):
            c = P[3] if y > ridge - 2 else P[2] if (x + y * 2) % 5 else P[1]
            img.putpixel((x, h - 1 - y), c)
    deco = {k: Image.open(os.path.join(OUT, f"PH_Deco_Sponge_{k}.png")) for k in range(3)}
    for i in range(14):
        k = r.randint(0, 2)
        x = int(i * WIDTH / 14 + r.randint(-10, 10))
        ridge = 46 + 14 * math.sin(2 * math.pi * x / WIDTH * 3) + 6 * math.sin(2 * math.pi * x / WIDTH * 8 + 2)
        sp = deco[k]
        for off in (-WIDTH, 0, WIDTH):
            img.alpha_composite(sp, (max(0, x + off), int(h - ridge - sp.height + 3))) if 0 <= x + off <= WIDTH - sp.width else None
    for i in range(18):  # pebbles and rock mounds on the ridge
        x = r.randint(0, WIDTH - 1)
        ridge = 46 + 14 * math.sin(2 * math.pi * x / WIDTH * 3) + 6 * math.sin(2 * math.pi * x / WIDTH * 8 + 2)
        for dx in range(-3, 4):
            for dy in range(3 - abs(dx) // 2):
                wrap_put(img, x + dx, h - int(ridge) - dy, P[3] if dy == 2 else P[2])
    return img


def foreground(h=360):
    """Near-black silhouettes; under 25% of a screen (Art Bible §5)."""
    img, _ = new(WIDTH, h)
    r = rng(21)
    col = P[0]

    def spire(cx, w, ht, base=0):
        for x in range(-w, w + 1):
            t = ht * (1 - (abs(x) / w) ** 2.2) ** 0.6 + 3.0 * pn(cx + x)
            for y in range(int(t)):
                wrap_put(img, cx + x, h - 1 - base - y, col)
    for cx, w, ht in ((30, 40, 50), (84, 26, 32), (122, 20, 20), (545, 36, 42), (604, 28, 60), (505, 18, 20)):
        spire(cx, w, ht)
    for _ in range(46):  # drifting sediment
        wrap_put(img, r.randint(0, WIDTH - 1), r.randint(10, h - 60), r.choice((P[3], P[4], P[5])))
    for _ in range(7):  # bubbles
        cx, cy, rad = r.randint(0, WIDTH - 1), r.randint(30, h - 80), r.randint(1, 3)
        for a in range(0, 360, 20):
            wrap_put(img, cx + round(rad * math.cos(math.radians(a))), cy + round(rad * math.sin(math.radians(a))), P[5])
    return img


def ray(w=72, h=400):
    """One slanted sun ray: dithered, bright at the top, thinning to nothing at the bottom. Hard pixels only."""
    img, _ = new(w, h)
    for y in range(h):
        cx = w * 0.35 + 0.34 * y
        half = 5 + 11 * y / h
        for x in range(w):
            d = abs(x - cx)
            if d < half:
                dens = (1 - d / half) ** 0.8 * (1 - y / h) ** 1.1
                if dither(x, y, dens): img.putpixel((x, y), P[7] if dens > 0.55 else P[5])
    return img


def anomalocaris(w=1024, h=320):
    """Big dark silhouette facing right: spindle body with lateral flaps, a three-plume tail fan, stalked eyes, two spiny frontal appendages
    and a ring mouth. Water-tinted (the darkest palette tone with a slightly lighter rim) so it reads as a shape in the deep, not a sprite."""
    img, d = new(w, h)
    body, rim = P[0], P[1]
    cy = 138
    pts = []
    for x in range(150, 600):
        t = (x - 150) / 450
        half = 5 + 38 * math.sin(math.pi * min(1.0, t * 1.08)) ** 0.7
        pts.append((x, cy - half * 0.82, cy + half))
    d.polygon([(x, a) for x, a, b in pts] + [(x, b) for x, a, b in reversed(pts)], fill=body)
    for k in range(11):  # lateral flaps hang along the belly and rise along the back, each overlapping the next
        x0 = 210 + k * 33
        for side in (1, -1):
            yb = cy + side * (30 + 8 * math.sin(math.pi * k / 10)) * (1 if side == 1 else 0.8)
            flap = [(x0, yb - side * 10), (x0 + 14, yb + side * 26), (x0 + 38, yb + side * 30), (x0 + 46, yb - side * 6), (x0 + 24, yb - side * 14)]
            d.polygon([(round(a), round(b)) for a, b in flap], fill=body)
    for k, (ang, ln) in enumerate(((-0.55, 150), (0.0, 175), (0.55, 150))):  # tail fan: three plumes with a feathered edge
        for s in range(0, ln, 2):
            ex = 160 - s * math.cos(ang)
            ey = cy - s * math.sin(ang)
            half = 4 + 12 * math.sin(math.pi * s / ln)
            for y in range(int(ey - half), int(ey + half)):
                put(img, ex, y, body)
            if s % 8 == 0:
                d.line([(ex, ey - half - 5), (ex + 6, ey - half)], fill=body)
                d.line([(ex, ey + half + 5), (ex + 6, ey + half)], fill=body)
    for ex, ey, ln in ((572, cy - 40, 30), (548, cy - 46, 24)):  # stalked compound eyes
        d.line([(ex, cy - 30), (ex + ln * 0.5, ey - 10)], fill=body, width=6)
        d.ellipse([ex + ln * 0.5 - 13, ey - 26, ex + ln * 0.5 + 13, ey], fill=body)
    for off, thick in ((0, 11), (-26, 8)):  # the pair of spiny grasping appendages, hooked downward in front of the head
        path = [(590 + off * 0.3, cy + 20 + off), (660 + off, cy + 12 + off), (726 + off * 0.4, cy + 40 + off * 0.5), (748, cy + 94 + off * 0.5)]
        for (x0, y0), (x1, y1) in zip(path, path[1:]):
            d.line([(x0, y0), (x1, y1)], fill=body, width=thick)
            for s in range(1, 6):
                sx, sy = x0 + (x1 - x0) * s / 6, y0 + (y1 - y0) * s / 6
                d.line([(sx, sy), (sx - 4, sy + 16)], fill=body, width=3)
    d.ellipse([570, cy + 28, 622, cy + 76], fill=body)  # ring mouth plate under the head
    for a in range(0, 360, 24):
        d.line([(596 + 22 * math.cos(math.radians(a)), cy + 52 + 22 * math.sin(math.radians(a))),
                (596 + 31 * math.cos(math.radians(a)), cy + 52 + 31 * math.sin(math.radians(a)))], fill=body, width=2)
    outline(img, lambda lit: rim, mask(img))
    for (x, y) in list(mask(img)):  # a faint rim only on the upper edge (light from the surface)
        if not solid(img, x, y - 1): img.putpixel((x, y), rim)
    return img


def build():
    out = {"Far": far(), "Mid": mid(), "Near": near(), "Foreground": foreground()}
    for name, im in out.items():
        save(im, f"PH_Bg_v1_{name}")
    save(ray(), "PH_Bg_v1_Ray")
    shadow = anomalocaris()
    save(shadow, "PH_Anomalocaris_Shadow")
    return out, shadow


if __name__ == "__main__":
    out, shadow = build()
    os.makedirs(PREVIEW, exist_ok=True)
    comp = Image.new("RGBA", (640, 360), P[0])
    comp.alpha_composite(out["Far"].crop((0, 0, 640, 360)))
    comp.alpha_composite(out["Mid"].crop((0, 0, 640, 300)), (0, 360 - 300 + 20))
    comp.alpha_composite(out["Near"], (0, 360 - 220 + 40))
    comp.alpha_composite(out["Foreground"])
    comp.save(os.path.join(PREVIEW, "bg_composite.png"))
    sh = Image.new("RGBA", shadow.size, P[2])
    sh.alpha_composite(shadow)
    sh.save(os.path.join(PREVIEW, "shadow.png"))
