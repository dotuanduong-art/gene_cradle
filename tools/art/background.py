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
    """A big creature seen against the surface light, facing right: spindle body with rounded overlapping lateral lobes, a three-lobe tail fan,
    stalked eyes, two spiny grasping appendages and a ring mouth. It is a shadow, not a sprite: a dark core with a wide dithered edge so it melts
    into the water instead of cutting it out (the renderer adds more transparency on top)."""
    from PIL import ImageDraw, ImageFilter
    body = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(body)
    cy = 150
    hard = Image.new("L", (w, h), 0)  # thin parts stay solid (a dither fade would erase them)
    hd = ImageDraw.Draw(hard)

    def half(x):  # body half-height along the spindle
        t = (x - 170) / 440
        return 6 + 40 * math.sin(math.pi * max(0.0, min(1.0, t * 1.05))) ** 0.75

    d.polygon([(x, cy - half(x) * 0.85) for x in range(170, 611, 4)] + [(x, cy + half(x)) for x in range(610, 169, -4)], fill=255)
    for k in range(9):  # rounded lobes along the belly (big) and the back (small), each overlapping the next
        x = 235 + k * 44
        size = 1.0 - 0.45 * abs(k - 4) / 4
        d.ellipse([x - 30, cy + half(x) - 14, x + 30, cy + half(x) + 34 * size + 10], fill=255)
        d.ellipse([x - 24, cy - half(x) * 0.85 - 20 * size - 6, x + 24, cy - half(x) * 0.85 + 10], fill=255)
    for ang, ln, wid in ((-0.5, 150, 17), (0.0, 175, 20), (0.5, 150, 17)):  # tail fan: three leaf-shaped lobes
        ex, ey = 175 - ln * math.cos(ang), cy - ln * math.sin(ang)
        pts = []
        for s in range(0, 21):
            t = s / 20
            pts.append((175 - ln * t * math.cos(ang), cy - ln * t * math.sin(ang) - wid * math.sin(math.pi * t) ** 0.8))
        for s in range(20, -1, -1):
            t = s / 20
            pts.append((175 - ln * t * math.cos(ang), cy - ln * t * math.sin(ang) + wid * math.sin(math.pi * t) ** 0.8))
        d.polygon(pts, fill=255)
    for ex, ey, ln in ((590, cy - 36, 34), (556, cy - 44, 26)):  # stalked compound eyes
        hd.line([(ex, cy - 26), (ex + ln * 0.5, ey - 6)], fill=255, width=8)
        hd.ellipse([ex + ln * 0.5 - 15, ey - 26, ex + ln * 0.5 + 15, ey + 4], fill=255)
    for off, thick in ((0, 18), (-26, 14)):  # the two spiny grasping appendages, curled down in front of the head
        path = [(600 + off * 0.3, cy + 16 + off), (668 + off, cy + 8 + off), (730 + off * 0.4, cy + 36 + off * 0.5), (756, cy + 92 + off * 0.5)]
        for (x0, y0), (x1, y1) in zip(path, path[1:]):
            hd.line([(x0, y0), (x1, y1)], fill=255, width=thick)
            hd.ellipse([x1 - thick / 2, y1 - thick / 2, x1 + thick / 2, y1 + thick / 2], fill=255)
            for s in range(1, 5):
                sx, sy = x0 + (x1 - x0) * s / 5, y0 + (y1 - y0) * s / 5
                hd.line([(sx, sy), (sx - 5, sy + 18)], fill=255, width=4)
    d.ellipse([574, cy + 26, 626, cy + 76], fill=255)  # ring mouth plate under the head

    # Edge band: erosion rings decide how dense the dither is, so the rim is a soft ordered-dither fade.
    rings, cur = [], body
    for _ in range(7):
        nxt = cur.filter(ImageFilter.MinFilter(3))
        rings.append((cur, nxt))
        cur = nxt
    depth = Image.new("L", (w, h), 0)  # 0 = outside, k = k-th pixel in from the edge, 8 = deep inside
    px = depth.load()
    for k, (a, b) in enumerate(rings, start=1):
        ap, bp = a.load(), b.load()
        for y in range(h):
            for x in range(w):
                if ap[x, y] and not bp[x, y]: px[x, y] = k
    for y in range(h):
        for x in range(w):
            if body.getpixel((x, y)) and px[x, y] == 0: px[x, y] = 8
    img, _ = new(w, h)
    tops = [next((y for y in range(h) if body.getpixel((x, y))), 0) for x in range(w)]
    for y in range(h):
        for x in range(w):
            k = px[x, y]
            if k == 0: continue
            if not dither(x, y, min(1.0, (k - 0.4) / 6.5)): continue
            below_top = y - tops[x]  # a lighter back catches the surface light, fading out over 34 px
            back = k >= 8 and below_top < 34 and dither(x, y, 0.5 * (1 - below_top / 34))
            img.putpixel((x, y), P[1] if back else P[0])
    for y in range(h):
        for x in range(w):
            if hard.getpixel((x, y)): img.putpixel((x, y), P[0])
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
