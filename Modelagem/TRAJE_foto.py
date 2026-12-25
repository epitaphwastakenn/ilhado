from TRAJE_kit import *
from PIL import Image, ImageDraw

skin_tone = (232, 178, 138)
hair_tone = (92, 58, 38)
sky, ground, sun_tone = np.array((0.50, 0.56, 0.66)), np.array((0.30, 0.27, 0.25)), np.array((1.02, 0.96, 0.86))


def linear(c):
    c = np.asarray(c, float) / 255
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def tone(slot):
    if isinstance(slot, str): slot = slot_names[slot]
    base = {0: skin_tone, 1: tuple(int(c * 0.84) for c in skin_tone), 2: (70, 120, 150), 34: (70, 120, 150), 35: (42, 72, 90), 36: (42, 72, 90), 5: (75, 48, 31), 37: (57, 36, 24), 46: tuple(int(c * 0.62) for c in skin_tone), 47: (240, 205, 180), 53: skin_tone, 48: skin_tone, 54: (240, 190, 160), 32: (190, 130, 104), 40: (196, 120, 104), 51: (120, 50, 52), 49: (150, 115, 90), 50: (24, 15, 10), 24: (112, 96, 70), 25: (85, 73, 53), 87: (58, 52, 44), 192: (74, 76, 86)}
    return base.get(slot) or slot_colors.get(slot, (200, 120, 200))


def person(paint=None, hair=1, extra=(), glove=None):
    out = []
    wanted = [('Body', 0), ('EyeRight', 0), ('EyeLeft', 0), ('Brows', 0), ('Nose', 0), ('Mouth', 0), ('Ears', 0), ('Hair', hair)] + list(extra)
    for key in wanted:
        if key not in library: continue
        m = library[key]
        colors, slotted = [], []
        for t in m['t']:
            s = slot_of(m['uv'][t].mean(0))
            if s == 'cabelo': c = hair_tone
            elif s == 'cabeca': c = skin_tone
            elif isinstance(s, str) and s != 'barba':
                c = skin_tone
                along = region_along(s, m['uv'][t].mean(0))
                for low, high, slot in (paint or {}).get(s[:-1] if s != 'tronco' else s, ()):
                    if low <= along < high: c = tone(slot)
            elif glove and s in (0, 54) and 0.4 < m['p'][t][:, 1].mean() < 0.8 and abs(m['p'][t][:, 0]).mean() > 0.2: c = tone(glove)
            else: c = hair_tone if s == 'barba' else tone(s)
            colors.append(c)
        out.append(dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(colors, float), tag=key[0]))
    return out


def dressed(mesh): return dict(p=mesh['p'], n=mesh['n'], w=mesh['w'], t=mesh['t'], c=np.array([tone(s) for s in mesh['s']], float), tag='Traje')


def place(items, pose='parado', kind=0):
    m = make_pose(pose, kind).matrices()
    out = []
    for item in items:
        p = morph(item['p'], item['w'], kind)
        p, n = skinned(p, item['n'], item['w'], m)
        out.append(dict(item, p=p, n=n))
    return out


def raster(xy, z, tris, size, attrs=None):
    w, h = size
    a, b, c = xy[tris[:, 0]], xy[tris[:, 1]], xy[tris[:, 2]]
    area = (b[:, 0] - a[:, 0]) * (c[:, 1] - a[:, 1]) - (b[:, 1] - a[:, 1]) * (c[:, 0] - a[:, 0])
    keep = area < -1e-9
    ids = np.nonzero(keep)[0]
    a, b, c, area, tri = a[keep], b[keep], c[keep], area[keep], tris[keep]
    lo = np.floor(np.minimum(np.minimum(a, b), c) - 0.5).astype(int).clip(0)
    hi = np.ceil(np.maximum(np.maximum(a, b), c) - 0.5).astype(int)
    hi[:, 0], hi[:, 1] = np.minimum(hi[:, 0], w - 1), np.minimum(hi[:, 1], h - 1)
    wide, tall = (hi[:, 0] - lo[:, 0] + 1).clip(0), (hi[:, 1] - lo[:, 1] + 1).clip(0)
    count = wide * tall
    depth, face, bary = np.full(w * h, 1e9), np.full(w * h, -1, int), np.zeros((w * h, 3))
    order = np.arange(len(count))
    split = np.array_split(order, max(1, int(count.sum() // 6000000) + 1))
    for part in split:
        n = count[part]
        if n.sum() == 0: continue
        which = np.repeat(part, n)
        step = np.arange(n.sum()) - np.repeat(np.cumsum(n) - n, n)
        x, y = lo[which, 0] + step % wide[which], lo[which, 1] + step // wide[which]
        px, py = x + 0.5, y + 0.5
        A, B, C = a[which], b[which], c[which]
        u = ((B[:, 0] - px) * (C[:, 1] - py) - (B[:, 1] - py) * (C[:, 0] - px)) / area[which]
        v = ((C[:, 0] - px) * (A[:, 1] - py) - (C[:, 1] - py) * (A[:, 0] - px)) / area[which]
        s = 1 - u - v
        inside = (u >= -1e-6) & (v >= -1e-6) & (s >= -1e-6)
        which, u, v, s, at = which[inside], u[inside], v[inside], s[inside], (y * w + x)[inside]
        t = tri[which]
        d = z[t[:, 0]] * u + z[t[:, 1]] * v + z[t[:, 2]] * s
        rank = np.lexsort((d, at))
        at, d, which, u, v, s = at[rank], d[rank], which[rank], u[rank], v[rank], s[rank]
        first = np.ones(len(at), bool)
        first[1:] = at[1:] != at[:-1]
        at, d, which = at[first], d[first], which[first]
        better = d < depth[at]
        at = at[better]
        depth[at], face[at] = d[better], ids[which[better]]
        bary[at] = np.stack((u[first][better], v[first][better], s[first][better]), 1)
    return depth, face, bary


def shoot(items, yaw=0.0, pitch=8.0, center=(0, 0.95, 0), span=2.05, size=(420, 640), back=(0.60, 0.66, 0.72), scale=2, floor=True, flags=None):
    p, n = np.concatenate([i['p'] for i in items]), np.concatenate([i['n'] for i in items])
    offs = np.cumsum([0] + [len(i['p']) for i in items])[:-1]
    t, c = np.concatenate([i['t'] + o for i, o in zip(items, offs)]), np.concatenate([i['c'] for i in items])
    owner = np.concatenate([np.full(len(i['t']), k) for k, i in enumerate(items)])
    if floor:
        k = len(p)
        g = 1.6
        p = np.concatenate((p, [(-g, 0, -g), (g, 0, -g), (g, 0, g), (-g, 0, g)]))
        n = np.concatenate((n, [(0, 1, 0)] * 4))
        t, c = np.concatenate((t, [(k, k + 2, k + 1), (k, k + 3, k + 2)])), np.concatenate((c, [(150, 158, 150)] * 2))
        owner = np.concatenate((owner, [-1, -1]))
    w, h = size[0] * scale, size[1] * scale
    toward = ry(yaw) @ rx(-pitch) @ np.array((0, 0, 1.0))
    right = unit(np.cross(toward, (0, 1, 0)))
    up = np.cross(right, toward)
    view = p - np.asarray(center, float)
    unit_ = h / span
    xy = np.stack((w / 2 + view @ right * unit_, h / 2 - view @ up * unit_), 1)
    z = -(view @ toward)
    f = np.cross(p[t[:, 1]] - p[t[:, 0]], p[t[:, 2]] - p[t[:, 0]])
    wrong = np.einsum('ij,ij->i', f, n[t].sum(1)) < 0
    t = np.where(wrong[:, None], t[:, [0, 2, 1]], t)
    flip = lambda q, d, tr: raster(q, d, tr, (w, h))
    signed = lambda q, tr: tr
    depth, face, bary = raster(xy * (1, 1), z, t[:, ::1] if handed(xy, t, f, wrong, toward) else t[:, [0, 2, 1]], (w, h))
    swapped = not handed(xy, t, f, wrong, toward)
    seen = face >= 0
    corner = t[face[seen]]
    if swapped: corner = corner[:, [0, 2, 1]]
    b = bary[seen][:, :, None]
    normal, spot = unit((n[corner] * b).sum(1)), (p[corner] * b).sum(1)
    light = unit(ry(yaw - 38) @ rx(-46) @ np.array((0, 0, 1.0)))
    lr = unit(np.cross(light, (0, 1, 0)))
    lu = np.cross(lr, light)
    res, reach = 900, 1.35
    lxy = np.stack(((view @ lr / reach + 1) * res / 2, (1 - view @ lu / reach) * res / 2), 1)
    lz = -(view @ light)
    order = t if handed(lxy, t, f, wrong, light) else t[:, [0, 2, 1]]
    ld, _, _ = raster(lxy, lz, order[:-2] if floor else order, (res, res))
    ld = ld.reshape(res, res)
    s = spot + normal * 0.012 - np.asarray(center, float)
    sx, sy, sz = (s @ lr / reach + 1) * res / 2, (1 - s @ lu / reach) * res / 2, -(s @ light)
    lit = np.zeros(len(sx))
    for ox, oy in ((-1.2, -0.6), (0.6, -1.2), (1.2, 0.6), (-0.6, 1.2), (0, 0)):
        ix, iy = (sx + ox).astype(int).clip(0, res - 1), (sy + oy).astype(int).clip(0, res - 1)
        lit += (ld[iy, ix] > sz - 0.004) / 5
    diffuse = np.clip(normal @ light, 0, 1) * lit
    hemi = (normal[:, 1] * 0.5 + 0.5)[:, None]
    base = linear(c[face[seen]])
    image = np.tile(linear(np.array(back) * 255), (w * h, 1))
    d2 = np.where(depth > 1e8, 3.0, depth).reshape(h, w)
    ao = np.zeros((h, w))
    for i in range(16):
        r = (0.35 + (i % 4) * 0.25) * 0.045 * unit_
        dx, dy = int(round(math.cos(i * 2.4) * r)), int(round(math.sin(i * 2.4) * r))
        gap = d2 - np.roll(np.roll(d2, dy, 0), dx, 1)
        ao += np.clip((gap - 0.006) / 0.02, 0, 1) * np.clip(1.6 - gap / 0.1, 0, 1)
    ao = 1 - 0.55 * np.clip(ao / 9, 0, 1)
    shade = (mix(ground, sky, hemi) * 0.95) * ao.reshape(-1)[seen][:, None] + diffuse[:, None] * sun_tone * 0.92
    image[seen] = base * shade
    if flags is not None: flags.append(np.bincount(owner[face[seen]] + 1, minlength=len(items) + 1))
    picture = Image.fromarray((srgb(image.reshape(h, w, 3)) * 255).astype(np.uint8))
    return picture.resize(size, Image.LANCZOS)


def handed(xy, t, f, wrong, toward):
    face = np.where(wrong[:, None], -f, f)
    a, b, c = xy[t[:, 0]], xy[t[:, 1]], xy[t[:, 2]]
    area = (b[:, 0] - a[:, 0]) * (c[:, 1] - a[:, 1]) - (b[:, 1] - a[:, 1]) * (c[:, 0] - a[:, 0])
    facing = face @ toward
    return float(np.sum(area * facing)) < 0


def sheet(path, cells, columns, labels=None):
    w, h = cells[0].size
    rows = (len(cells) + columns - 1) // columns
    out = Image.new('RGB', (w * columns, h * rows), (150, 160, 170))
    for i, cell in enumerate(cells):
        out.paste(cell, (i % columns * w, i // columns * h))
        if labels: ImageDraw.Draw(out).text((i % columns * w + 6, i // columns * h + 5), labels[i], fill=(20, 24, 30))
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out.save(path)
    print('FOLHA', path)


def task(job):
    items, options = job
    return shoot(items, **options)


def shoot_all(jobs, workers=5):
    from multiprocessing import Pool
    with Pool(min(workers, len(jobs))) as pool: return pool.map(task, jobs)
