"""V1 tileset (Thềm Nông): sand over rock, 16x16, the 47 blob masks for a Rule Tile (Art Bible §5), plus a mat tile and decoration props.
Colours follow the locked terrain sheet 04 (colour reference only, D59) and the Cambri palette. Walkable top edges carry a 1 px bright line.
Writes PH_Tile_Sand_<mask>.png (mask = reduced 8-neighbour bits), PH_Tile_Sand_Flat_<n>.png, PH_Tile_Mat_<n>.png and PH_Deco_*.png."""
from pxl import *

N, NE, E, SE, S, SW, W, NW = 1, 2, 4, 8, 16, 32, 64, 128
T = 16


def reduce_mask(m):
    """Canonical blob mask: a corner counts only when both of its edges are present."""
    if not (m & N and m & E): m &= ~NE
    if not (m & E and m & S): m &= ~SE
    if not (m & S and m & W): m &= ~SW
    if not (m & W and m & N): m &= ~NW
    return m


MASKS = sorted({reduce_mask(m) for m in range(256)})  # 47


def _world(m):
    """3x3 tiles of 16 px: the centre is the tile being drawn, a neighbour is a full square when its bit is set."""
    w = [[False] * (3 * T) for _ in range(3 * T)]
    for ty in range(3):
        for tx in range(3):
            bit = {(1, 0): N, (2, 0): NE, (2, 1): E, (2, 2): SE, (1, 2): S, (0, 2): SW, (0, 1): W, (0, 0): NW}.get((tx, ty))
            if (tx, ty) == (1, 1) or (bit and m & bit):
                for y in range(T):
                    for x in range(T):
                        w[ty * T + y][tx * T + x] = True
    return w


def _round(w, m, r=7):
    """Round outer corners (both edges open) and notch inner corners (both edges present, diagonal missing) of the centre tile."""
    def cut(cx, cy, dx, dy, outer):
        for j in range(r):
            for i in range(r):
                x, y = T + (i if dx < 0 else T - 1 - i), T + (j if dy < 0 else T - 1 - j)
                dist = (r - 0.5 - i) ** 2 + (r - 0.5 - j) ** 2 if outer else (i + 0.5) ** 2 + (j + 0.5) ** 2
                if (outer and dist > r * r) or (not outer and dist < r * r * 0.6):
                    w[y][x] = False
    for edges, corner, dx, dy in (((N, W), NW, -1, -1), ((N, E), NE, 1, -1), ((S, W), SW, -1, 1), ((S, E), SE, 1, 1)):
        a, b = (m & edges[0]) != 0, (m & edges[1]) != 0
        if not a and not b: cut(0, 0, dx, dy, True)
        elif a and b and not (m & corner): cut(0, 0, dx, dy, False)


def _erode(w, m, r):
    """Eats a random lumpy profile (0-3 px, zero at both tile borders so neighbours join) into the open left, right and bottom edges, so the rock
    mass is not ruled straight. Open tops are handled by the sand bumps."""
    def profile():
        amp, p = r.uniform(0.8, 3.4), r.uniform(0.6, 1.6)
        lobe = r.uniform(-0.25, 0.25)  # shifts the peak off-centre
        return [int(amp * max(0.0, math.sin(math.pi * min(1.0, max(0.0, (i / (T - 1)) + lobe))) ** p) + r.random() * 0.7) for i in range(T)]
    if m & S == 0:
        pr = profile()
        for x in range(2, T - 2):
            for j in range(pr[x]):
                if w[T + T - 1 - j][T + x] and w[T + T - 2 - j][T + x]: w[T + T - 1 - j][T + x] = False
    if m & W == 0:
        pr = profile()
        for y in range(2, T - 2):
            for j in range(pr[y]):
                if w[T + y][T + j] and w[T + y][T + j + 1]: w[T + y][T + j] = False
    if m & E == 0:
        pr = profile()
        for y in range(2, T - 2):
            for j in range(pr[y]):
                if w[T + y][T + T - 1 - j] and w[T + y][T + T - 2 - j]: w[T + y][T + T - 1 - j] = False


def sand_tile(m, seed, pebbles=True):
    r = rng(seed)
    w = _world(m)
    _round(w, m)
    _erode(w, m, r)
    if m & N == 0:
        amp = r.choice((1, 1.6, 2.2, 2.8))
        for x in range(1, T - 1):
            for y in range(int(amp * math.sin(math.pi * x / (T - 1)) + r.random() * 0.8)):
                if w[T + y][T + x] and w[T + y + 1][T + x]: w[T + y][T + x] = False
    img, _ = new(T, T)
    for y in range(T):
        for x in range(T):
            if not w[T + y][T + x]:
                continue
            up = 0
            while up < 5 and w[T + y - 1 - up][T + x]:
                up += 1
            down_open = not w[T + y + 1][T + x]
            left_open, right_open = not w[T + y][T + x - 1], not w[T + y][T + x + 1]
            top_open = not w[T + y - 1][T + x]
            if top_open:
                c = P[7]  # the 1 px bright walkable edge
            elif up <= 3 and m & N == 0:
                c = P[6] if (x + y * 2 + seed) % 7 else P[7]  # sand, a few sparkles
            elif up == 4 and m & N == 0:
                c = hexc("#A8853F") if (x + seed) % 3 else P[6]  # shade under the sand
            else:
                c = P[1]  # rock is darker than the water behind it, so the gameplay layer out-contrasts the background
                if r.random() < 0.12: c = P[0]
                if r.random() < 0.06: c = P[2]
            if down_open: c = P[0] if up > 4 or m & N else hexc("#A8853F")
            elif left_open or right_open: c = P[3] if (m & N or up > 3) else c
            put(img, x, y, c)
    if pebbles and m & N == 0:  # a few sand pebbles on flat tops
        px = r.randint(3, 12)
        if all(w[T + 1][T + px + k] for k in (0, 1)):
            put(img, px, 1, P[6]); put(img, px + 1, 1, P[5])
    return img


def mat_tile(seed):
    """Bacterial mat (06 cell 1): green-teal pads with yellow specks and dark cracks, bright rim on top."""
    r = rng(seed)
    img, _ = new(T, T)
    for y in range(T):
        for x in range(T):
            c = P[4] if (x // 3 + y // 2 + seed) % 3 else P[5]
            if r.random() < 0.12: c = P[6]
            if r.random() < 0.08: c = P[3]
            put(img, x, y, c)
    for _ in range(3):  # cracks
        x, y = r.randint(2, 13), r.randint(3, 12)
        for k in range(r.randint(3, 6)):
            put(img, x, y, P[2]); x += r.choice((-1, 0, 1)); y += r.choice((0, 1))
    for x in range(T): put(img, x, 0, P[7])
    return img


def blob(w, h, seed, c_top, c_mid, c_low, hole=None):
    """Rounded rock / pebble blob with three tones and a darker outline."""
    r = rng(seed)
    img, _ = new(w, h)
    for y in range(h):
        for x in range(w):
            if ((x + 0.5 - w / 2) / (w / 2)) ** 2 + ((y + 0.5 - h * 0.62) / (h * 0.62)) ** 2 <= 1 and y >= 0:
                u = y / h
                put(img, x, y, c_top if u < 0.3 else c_mid if u < 0.7 else c_low)
    outline(img, lambda lit: c_top if lit else P[1], mask(img))
    return img


def _shape_to_sprite(cols, c_body, c_rim, c_under, seed, speckle=True):
    """cols: list of (top, bottom) pixel spans per column (inclusive, y down). Rim colour on exposed side pixels, dark underside."""
    r = rng(seed)
    w = len(cols)
    h = max(b for _, b in cols if b >= 0) + 1
    img, _ = new(w, h)
    for x, (a, b) in enumerate(cols):
        for y in range(a, b + 1):
            c = c_body
            if speckle and r.random() < 0.12: c = P[0] if c_body == P[1] else c_body
            if y == b: c = c_under
            elif x == 0 or x == w - 1 or (x > 0 and cols[x - 1][1] < y) or (x < w - 1 and cols[x + 1][1] < y): c = c_rim
            put(img, x, y, c)
    return img


def lumps():
    """Visual-only fringe that breaks the straight edges of the grid terrain: hanging stalactites (ceilings), sand mounds (floors), rock nubs (walls).
    Drawn so they overlap the terrain by a couple of pixels; RoomDecor places them along exposed edges."""
    out = {}
    for k, (w, h, sharp) in enumerate(((11, 12, 1.8), (9, 16, 1.5), (13, 9, 2.2))):  # stalactites hang down: top row is the base
        r = rng(40 + k)
        cols = []
        for x in range(w):
            t = abs((x + 0.5) / w * 2 - 1)
            ln = int(h * (1 - t ** sharp) ** 0.9 + r.random() * 1.2)
            cols.append((0, max(1, ln)))
        out[f"Stalactite_{k}"] = _shape_to_sprite(cols, P[1], P[2], P[0], 40 + k)
    for k, (w, h) in enumerate(((22, 7), (16, 5), (28, 8))):  # sand mounds: bottom row is the base
        r = rng(60 + k)
        img, _ = new(w, h)
        for x in range(w):
            t = abs((x + 0.5) / w * 2 - 1)
            top = h - int(h * (1 - t ** 1.7) ** 0.8 + r.random() * 0.8)
            for y in range(max(0, min(h - 1, top)), h):
                put(img, x, y, P[7] if y == max(0, min(h - 1, top)) else P[6] if y < h - 2 else hexc("#A8853F"))
        out[f"Mound_{k}"] = img
    for k, (w, h) in enumerate(((7, 14), (9, 10), (6, 9))):  # wall nubs, protruding to the right (flipped for the other wall)
        r = rng(80 + k)
        cols = []
        for x in range(w):
            pass
        img, _ = new(w, h)
        for y in range(h):
            t = abs((y + 0.5) / h * 2 - 1)
            ln = int(w * (1 - t ** 1.6) ** 0.7 + r.random() * 0.8)
            for x in range(min(ln, w)):
                c = P[1] if r.random() > 0.12 else P[0]
                if x == min(ln, w) - 1: c = P[3] if y < h // 2 else P[0]
                if y == 0 or y == h - 1: c = P[3] if y == 0 else P[0]
                put(img, x, y, c)
        out[f"Nub_{k}"] = img
    return out


def deco():
    out = {}
    out.update(lumps())
    out["Pebble_0"] = blob(7, 5, 1, P[4], P[3], P[2])
    out["Pebble_1"] = blob(10, 6, 2, P[4], P[3], P[2])
    out["Pebble_2"] = blob(5, 4, 3, P[5], P[4], P[3])
    out["Rock_0"] = blob(18, 11, 4, P[3], P[2], P[1])
    out["Rock_1"] = blob(26, 14, 5, P[3], P[2], P[1])
    img, _ = new(16, 3)  # sand ripples
    for x in range(16): put(img, x, 1 + (x // 4) % 2, P[7] if x % 4 else P[6])
    out["Ripple_0"] = img
    img, _ = new(12, 3)
    for x in range(12): put(img, x, (x // 3) % 2, P[6])
    out["Ripple_1"] = img
    img, d = new(9, 5)  # burrow hole: dark ellipse with a sand rim
    d.ellipse([0, 1, 8, 4], fill=P[0]); d.arc([0, 0, 8, 3], 180, 360, fill=P[7])
    out["Burrow"] = img
    img, _ = new(9, 5)  # trilobite shell fragment (sand coloured, ribbed)
    for x in range(9):
        for y in range(5 - abs(x - 4) // 2):
            put(img, x, 4 - y, P[6] if x % 2 else hexc("#A8853F"))
    out["Shell_0"] = img
    # sponge / archaeocyath cups: tall tubes with a dark mouth, in the dimmer decoration tones (30% less contrast, Art Bible §5)
    for k, (w, h) in enumerate(((7, 14), (9, 18), (6, 11))):
        img, d = new(w, h)
        for y in range(h):
            for x in range(w):
                put(img, x, y, P[3] if x < w * 0.35 else P[2] if x < w * 0.8 else P[1])
        for x in range(w): put(img, x, 0, P[5] if x < w - 1 else P[3])
        d.ellipse([1, 0, w - 2, 2], fill=P[0])
        for y in range(4, h, 4):
            for x in range(1, w - 1, 2): put(img, x, y, P[4])
        out[f"Sponge_{k}"] = img
    # gene cradle pod (06 / 05): five-fold carved stone half buried in sand; the jade lines pulse over 4 frames
    for f in range(4):
        out[f"Cradle_{f}"] = cradle(f)
    return out


def cradle(f):
    """32x24 pod. Five petals as a flat arch of plates with jade grooves; `f` pulses the jade (0 dim .. 2 bright .. back)."""
    img, d = new(32, 24)
    glow = (0, 1, 2, 1)[f]
    stone, rim, dark = hexc("#3C5F6E"), hexc("#6F94A0"), P[0]
    for y in range(24):
        for x in range(32):
            dx, dy = (x + 0.5 - 16) / 15.5, (y + 0.5 - 24) / 19
            if dx * dx + dy * dy <= 1 and y < 21:
                put(img, x, y, rim if y < 7 else stone if y < 15 else P[1])
    for k in range(5):  # five plate seams radiating from the top
        ang = math.radians(-90 + (k - 2) * 36)
        pts = [(16 + math.cos(ang) * r, 21 + math.sin(ang) * r * 1.15) for r in range(4, 19)]
        for px, py in pts:
            put(img, px, py, dark)
    # the jade carvings: a ring and five ticks, brightness by pulse frame
    jc = (hexc("#1F8F77"), JADE, hexc("#B8FFF0"))[glow]
    for a in range(0, 360, 12):
        put(img, 16 + 5 * math.cos(math.radians(a)), 14 + 4 * math.sin(math.radians(a)), jc)
    for k in range(5):
        ang = math.radians(-90 + (k - 2) * 36)
        for r in (7, 8, 9, 10):
            put(img, 16 + math.cos(ang) * r, 21 + math.sin(ang) * r * 1.0, jc)
    put(img, 16, 14, (hexc("#B8FFF0") if glow else JADE))
    outline(img, lambda lit: P[2] if lit else dark, mask(img))
    for x in range(0, 32):  # sand banks it up from the bottom
        for y in range(19, 24):
            if (y - 19) > 1.5 + 1.2 * math.sin(x * 0.55 + 1): put(img, x, y, P[6] if y < 22 else hexc("#A8853F"))
    for x in range(0, 32, 2): put(img, x, 19 + (x // 2) % 2, P[7])
    return img


def build():
    frames = []
    for m in MASKS:
        t = sand_tile(m, m)
        save(t, f"PH_Tile_Sand_{m:03d}")
        frames.append(t)
        for v in (1, 2):  # look-alikes so the same edge does not repeat in a row (the Rule Tile picks one at random)
            save(sand_tile(m, m + 1000 * v), f"PH_Tile_Sand_{m:03d}_v{v}")
    flat = [sand_tile(E | W | S | SE | SW, s) for s in (11, 23, 37)]  # three variants of the flat top (Art Bible §5)
    for i, t in enumerate(flat): save(t, f"PH_Tile_Sand_Flat_{i}")
    mats = [mat_tile(s) for s in (1, 2, 3)]
    for i, t in enumerate(mats): save(t, f"PH_Tile_Mat_{i}")
    props = deco()
    for k, v in props.items(): save(v, f"PH_Deco_{k}")
    return frames, flat, mats, props


if __name__ == "__main__":
    frames, flat, mats, props = build()
    print(len(MASKS), "masks")
    preview(frames, "tiles", scale=4, cols=12)
    preview(flat + mats + [v for v in props.values()], "deco", scale=5, cols=10)
