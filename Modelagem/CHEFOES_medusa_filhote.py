import MEDUSA_kit as kit
from MEDUSA_kit import *

small = 0.088


def spread_dome(target, light, count, around, spots, size, arches):
    kit.lobes = count
    total = count * around
    vertices, faces, paint = [skin(0, 0.0) * size], [], []
    for s in spots[1:]:
        for k in range(total): vertices.append(skin(k * 2 * math.pi / total, s) * size)
    for k in range(total):
        faces.append((0, 1 + k, 1 + (k + 1) % total))
        paint.append('LumeWhite')
    for i in range(len(spots) - 2):
        s = (spots[i + 1] + spots[i + 2]) / 2
        for k in range(total):
            n = (k + 1) % total
            a, c, d, e = 1 + i * total + k, 1 + i * total + n, 1 + (i + 1) * total + n, 1 + (i + 1) * total + k
            u = abs(((k + 0.5) % around) / around * 2 - 1)
            color = 'LumeCyan' if s < 0.25 or s > 0.9 else 'LumeViolet' if u < 0.6 and s > 0.45 else 'LumeBlue'
            if (k + i) % 2: faces += [(a, e, c), (c, e, d)]
            else: faces += [(a, e, d), (a, d, c)]
            paint += [color, color]
    target.mesh(vertices, faces, paint, 0)
    big = Geo()
    turn_ = 2 * math.pi / count
    for k in range(count):
        a = k * turn_
        trace(big, [(a, s) for s in np.linspace(0.16, 0.985, 8)], [0.12, 0.16, 0.2], 0.16, 'LumeCyan')
        if arches: trace(big, [(a + turn_ / 2 + turn_ * 0.34 * side * (1 - q ** 1.9), 0.93 - 0.42 * q) for side, q in [(-1, x) for x in np.linspace(0, 1, 5)] + [(1, x) for x in np.linspace(1, 0, 5)][1:]], 0.13, 0.12, 'LumeWhite')
        big.ball(skin(a, 1.0) + Vector((0, -0.1, 0)), 0.42, 'LumeWhite', detail=1, crease=0)
    trace(big, [(q, 0.99) for q in np.linspace(0, 2 * math.pi, count * 4 + 1)[:-1]], 0.13, 0.12, 'LumeCyan', True)
    big.crystal((0, 6.8, 0), (0, 1, 0), 0.7, 3.0, ['LumeWhite', 'LumeCyan'], 'LumeWhite', 5, 0.1, shoulder=0.4)
    for k in range(5):
        a = k * 2 * math.pi / 5
        out = Vector((math.sin(a), 0, math.cos(a)))
        big.crystal(Vector((0, 6.6, 0)) + out * 1.1, out * 0.6 + Vector((0, 1, 0)), 0.42, 1.7, ['LumeCyan', 'LumeWhite'], 'LumeWhite', 5, 0.1, shoulder=0.4)
    light.put(big, place(s=size))
    kit.lobes = 12


def baby():
    b = Boss('medusa_filhote')
    body = b.part('Sino', None, (0, 0, 0))
    spread_dome(body.gel, body.glow, 6, 4, [0.0, 0.12, 0.26, 0.42, 0.58, 0.74, 0.88, 1.0], small, True)
    inner = b.part('Dentro', None, (0, 0, 0))
    around = 18
    rings_ = [[Vector((math.sin(a) * r, y, math.cos(a) * r)) for a in np.linspace(0, 2 * math.pi, around + 1)[:-1]] for r, y in ((0.5, -0.02), (0.41, 0.09), (0.36, 0.22), (0.28, 0.36), (0.14, 0.46), (0.01, 0.48))]
    vertices = [p for ring in rings_ for p in ring]
    faces, paint = [], []
    for i in range(len(rings_) - 1):
        for k in range(around):
            n = (k + 1) % around
            faces.append((i * around + k, (i + 1) * around + k, (i + 1) * around + n, i * around + n)[::-1])
            paint.append(('LumeCyan', 'LumeViolet', 'VeilBlue', 'LumeViolet', 'LumeBlue')[i])
    inner.gel.mesh(vertices, faces, paint, 0)
    core = b.part('Miolo', None, (0, 0.12, 0))
    core.glow.ball((0, 0.12, 0), (0.12, 0.15, 0.12), 'TorchGlow', detail=1, crease=0)
    for k in range(5):
        a = k * 2 * math.pi / 5
        out = Vector((math.sin(a), 0, math.cos(a)))
        core.glow.crystal(Vector((0, 0.1, 0)) + out * 0.05, out * 0.7 + Vector((0, -0.7, 0)), 0.035, 0.2, ['LumeWhite', 'TorchGlow'], 'LumeWhite', 5, 0.1)
    thread(b.part('Fio', None, (0, 0, 0)), 16, 4, [0.03, 0.022, 0.016, 0.01], 5, lambda t, bead: 'LumeWhite' if bead else 'LumeCyan' if t < 0.5 else 'LumeViolet', 1.9)
    b.save()
    return b


def relic():
    b = Boss('medusa_reliquia')
    part = b.part('Reliquia', None, (0, 0, 0))
    lift = Matrix.Translation((0, 0.42, 0))
    shape = [(0.0, 0.0), (0.045, 0.0), (0.085, -0.014), (0.112, -0.05), (0.122, -0.1), (0.132, -0.17), (0.152, -0.235), (0.19, -0.278), (0.202, -0.3), (0.192, -0.312), (0.165, -0.3), (0.135, -0.24), (0.11, -0.15), (0.085, -0.06), (0.0, -0.04)]
    part.lathe(shape, lambda i, s: 'AgedGoldDark' if i in (3, 6) else 'BrassDark' if i > 9 else 'AgedGold', 16, 24, lift)
    for y, r in ((-0.062, 0.117), (-0.18, 0.137), (-0.262, 0.178)): part.ring((0, 0.42 + y, 0), (0, 1, 0), r, 0.009, 'Brass', 16, 4, 30)
    for k in range(10):
        a = k * 2 * math.pi / 10
        out = Vector((math.sin(a), 0, math.cos(a)))
        part.box(Vector((0, 0.3, 0)) + out * 0.131, (0.011, (0.052, 0.034)[k % 2], 0.01), 'TorchGlow', (0, math.degrees(a), (0, 24)[k % 2]), 0)
    part.ball((0, 0.105, 0), (0.05, 0.056, 0.05), 'LumeWhite', detail=1, crease=0)
    part.rod((0, 0.36, 0), (0, 0.13, 0), 0.01, 0.012, 'BrassDark', 5)
    for k in range(5):
        a = k * 2 * math.pi / 5 + 0.3
        out = Vector((math.sin(a), 0, math.cos(a)))
        part.crystal(Vector((0, 0.1, 0)) + out * 0.028, out * 0.75 + Vector((0, -0.7, 0)), 0.015, 0.075, ['LumeCyan', 'LumeWhite'], 'LumeWhite', 5, 0.1)
    for k in range(6):
        a = k * math.pi / 3
        out, side = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
        outline = [(0.02, 0.485, 0.03), (0.085, 0.47, 0.062), (0.142, 0.415, 0.078), (0.168, 0.345, 0.07), (0.19, 0.285, 0.04), (0.222, 0.255, 0.004)]
        vertices, faces, paint = [], [], []
        for i, (r, y, w) in enumerate(outline):
            for u in (-1, 0, 1): vertices.append(out * (r + 0.012 * (1 - abs(u))) + side * u * w + Vector((0, y, 0)))
        for i in range(len(outline) - 1):
            for u in range(2):
                q = i * 3 + u
                faces.append((q, q + 3, q + 4, q + 1))
                paint.append(('LumeCyan', 'LumeBlue', 'LumeViolet', 'LumeViolet', 'LumeCyan')[i])
        thick = [p + (out * 0.014 + Vector((0, -0.01, 0))) * -1 for p in vertices]
        count = len(vertices)
        shell = faces + [tuple(i + count for i in f[::-1]) for f in faces]
        part.mesh(vertices + thick, shell, paint + ['VeilDeep'] * len(faces), 0)
        ridge = [out * (r + 0.02) + Vector((0, y + 0.004, 0)) for r, y, w in outline]
        part.tube(ridge, [0.007, 0.008, 0.008, 0.007, 0.003], 'LumeWhite', 4, 9, 0)
    part.crystal((0, 0.455, 0), (0, 1, 0), 0.032, 0.2, ['LumeWhite', 'LumeCyan', 'LumeBlue'], 'LumeWhite', 6, 0.1, shoulder=0.4)
    for k in range(6):
        a = k * math.pi / 3 + math.pi / 6
        out = Vector((math.sin(a), 0, math.cos(a)))
        part.crystal(Vector((0, 0.46, 0)) + out * 0.048, out * 0.5 + Vector((0, 1, 0)), 0.019, 0.105 if k % 2 else 0.08, ['LumeCyan', 'LumeBlue', 'LumeWhite'], 'LumeWhite', 5, 0.1, shoulder=0.45)
    for k in range(5):
        a = k * 2 * math.pi / 5 + 0.2
        out, side = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
        path = [out * (0.115 + 0.05 * t + 0.022 * math.sin(t * 7 + k)) + side * 0.03 * math.sin(t * 6 + k * 2) + Vector((0, 0.12 - 0.2 * t, 0)) for t in np.linspace(0, 1, 9)]
        part.ribbon(path, [0.05, 0.062, 0.05, 0.012], lambda t, s, k=k: 'GeodePink' if s in (0, 3) and t < 0.7 else 'LumeViolet' if t < 0.6 else 'LumeBlue', out, 0.012, 0, 0)
    for p in range(len(part.v)): part.v[p] = part.v[p] + Vector((0, 0.09, 0))
    b.save()
    return b


if __name__ == '__main__':
    made = baby()
    relic_ = relic()
    if argument() != 'rapido':
        relic_.photo('item', (20, 80, 200), 14, 640)
