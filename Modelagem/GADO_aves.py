from GADO_tinta import *

lado_z = np.stack([vec(0, 0, 1), vec(0, 1, 0), vec(-1, 0, 0)], axis=1)

galinhas = {
    'galinha': dict(corpo='ScorpionAmber', peito='PlasterOchre', gola='Rust', asa='SandstoneDark', ponta='RoofTileDark', rabo='BirchMark', perna='BlossomYellowDark'),
    'galinha_branca': dict(corpo='CharLace', peito='CharLace', gola='Bone', asa='FloorTile', ponta='CharLace', rabo='FloorTile', perna='BlossomYellowDark'),
    'galinha_carijo': dict(corpo='MetalDark', peito='MetalDark', gola='StoneBlock', asa='StoneBlockDark', ponta='StoneBlock', rabo='MetalDark', perna='BlossomYellowDark', pinta='FloorTile')
}


def pena_curva(pile, path, wides, up, tone, bone, thick=0.16, whole=None):
    path = np.asarray(path, float)
    whole = (path, 0) if whole is None else whole
    points, faces, n = [], [], len(path)
    for i in range(n):
        j = i + whole[1]
        way = unit(whole[0][min(len(whole[0]) - 1, j + 1)] - whole[0][max(0, j - 1)])
        u = unit(vec(*up) - way * (vec(*up) @ way))
        across = np.cross(u, way)
        w, h = wides[i], wides[i] * thick + 0.0008
        points += [path[i] + across * w - u * h * 0.5, path[i] + u * h, path[i] - across * w - u * h * 0.5, path[i] - u * h * 0.9]
    for i in range(n - 1):
        for k in range(4):
            a, b, c, d = i * 4 + k, i * 4 + (k + 1) % 4, i * 4 + 4 + k, i * 4 + 4 + (k + 1) % 4
            faces += [(a, c, d), (a, d, b)]
    faces += [(0, 1, 2), (0, 2, 3), (4 * n - 4, 4 * n - 2, 4 * n - 3), (4 * n - 4, 4 * n - 1, 4 * n - 2)]
    points, faces = np.array(points), np.array(faces)
    a = points[faces]
    if np.sum(np.einsum('ij,ij->i', np.cross(a[:, 0], a[:, 1]), a[:, 2])) < 0: faces = faces[:, ::-1]
    across = []
    for i in range(n):
        way = unit(path[min(n - 1, i + 1)] - path[max(0, i - 1)])
        across.append(unit(np.cross(vec(*up) - way * (vec(*up) @ way), way)))
    return pile.raw(points, faces, barbas(None, None, np.array(across), sum(np.linalg.norm(path[1:] - path[:-1], axis=1)), max(wides), tone, None, 0.6, path), bone, 60)


def volta(old_way, old_up, way, up):
    return facing(vec(*way), up) @ facing(vec(*old_way), old_up).T


def pes(f, skin, hock, ankle, tone, r, toes, hind=1, claw='BirchMark', spur=None, big=1.0):
    for s, e in lados:
        h, a = vec(s * hock[0], *hock[1:]), vec(s * ankle[0], *ankle[1:])
        skin.tube([h + (0, 0.012 * big, 0.004 * big), h, mix(h, a, 0.5), a], [r * 0.9, r * 1.35, r, r * 1.15], tone, 'canela' + e, 7)
        skin.sphere(a, (r * 1.5, r * 1.25, r * 1.5), tone, 'pata' + e, None, 4, 7)
        for x, z, size in toes:
            tip = vec(a[0] + s * x, r * 0.75, a[2] + z)
            mid = mix(a, tip, 0.5) + (0, 0.004 * big, 0)
            skin.tube([a, mid, tip], [r * 0.95, r * 0.85 * size, r * 0.62 * size], tone, 'pata' + e, 6)
            way = unit(vec(tip[0] - a[0], 0, tip[2] - a[2]))
            skin.spike(tip - way * 0.002, tip + way * r * 2.3 + (0, -r * 0.55, 0), r * 0.55, claw, 'pata' + e, 5, (0, r * 0.4, 0), steps=2)
        if spur: skin.spike(mix(h, a, 0.6), mix(h, a, 0.6) + (-s * 0.004, 0.006, -0.026 * big), r * 0.7, 'Bone', 'canela' + e, 6, (0, -0.004, 0), steps=2)
    return skin


def esqueleto_ave(f, b):
    f.root = 'corpo'
    for name, parent in (('corpo', None), ('quadril', 'corpo'), ('peito', 'corpo'), ('pescoco', 'peito'), ('pescoco2', 'pescoco'), ('cabeca', 'pescoco2'), ('mandibula', 'cabeca'), ('cauda1', 'quadril'), ('cauda2', 'cauda1')): f.bone(name, b[name], parent)
    for name, parent in (('asa', 'peito'), ('asa2', 'asa'), ('perna', 'quadril'), ('canela', 'perna'), ('pata', 'canela')):
        for s, e in lados: f.bone(name + e, (s * b[name][0], b[name][1], b[name][2]), parent if parent in ('peito', 'quadril') else parent + e)
    for s, e in lados: f.bird(e, (s * b['pata'][0], 0, b['sola']))
    way, up = vec(0, -0.12, -1), vec(1, 0.15, 0)
    for s, e in lados:
        f.wings['asa' + e] = (volta(way, up, (0.86, 0.05, -0.5), (0, 1, 0)), (1.0, 0.0))
        f.wings['asa2' + e] = (volta(way, up, (0.97, 0.02, -0.22), (0, 1, 0)), (1.12, 1.0))
    return f


def galinha(name, c, macho=False):
    f = Bicho(name)
    esqueleto_ave(f, dict(corpo=(0, 0.2, 0), quadril=(0, 0.195, -0.035), peito=(0, 0.21, 0.04), pescoco=(0, 0.262, 0.07), pescoco2=(0, 0.315, 0.09), cabeca=(0, 0.362, 0.1), mandibula=(0, 0.364, 0.122), cauda1=(0, 0.25, -0.1), cauda2=(0, 0.31, -0.16), asa=(0.066, 0.245, 0.05), asa2=(0.078, 0.232, -0.02), perna=(0.037, 0.17, -0.005), canela=(0.04, 0.095, -0.03), pata=(0.04, 0.016, -0.004), sola=0.035))
    m = Argila(f, 0.0052, 0.018)
    m.on('pele', c['corpo'])
    m.ball((0, 0.205, -0.01), (0.073, 0.074, 0.1), 'corpo', 0.03, rx(-12))
    m.ball((0, 0.2, 0.05), (0.06, 0.068, 0.058), 'peito', 0.04)
    m.cone((0, 0.225, -0.06), (0, 0.262, -0.125), 0.052, 0.024, 'quadril', 0.04)
    m.ball((0, 0.17, -0.055), (0.055, 0.045, 0.055), 'quadril', 0.04)
    m.cone((0, 0.235, 0.055), (0, 0.3, 0.085), 0.05, 0.033, 'pescoco', 0.04)
    m.cone((0, 0.3, 0.085), (0, 0.35, 0.098), 0.032, 0.025, 'pescoco2', 0.02)
    m.ball((0, 0.368, 0.104), (0.0245, 0.026, 0.03), 'cabeca', 0.014)
    for s, e in lados:
        m.cone((s * 0.037, 0.165, -0.005), (s * 0.04, 0.108, -0.024), 0.036, 0.014, 'perna' + e, 0.02)
    m.stain('pele', c['peito'], ragged(inside(brush((0, 0.19, 0.085), (0.055, 0.075, 0.05)), brush((0, 0.145, -0.01), (0.05, 0.03, 0.1))), 3, 0.05, 0.006))
    m.stain('pele', c['gola'], ragged(lambda p: p[:, 1] - 0.268 + 0.25 * (p[:, 2] - 0.07), 4, 0.03, 0.006))
    m.stain('pele', 'ClothRed', inside(*pair(brush((0.022, 0.366, 0.118), (0.014, 0.017, 0.02)))))
    skin = m.pinta(1500, scale=900, edge=0.007, soft=0.001, low=0.0)
    random = sorte.Random(2)
    neck = lambda t: mix((0, 0.352, 0.098), (0, 0.268, 0.068), t)
    for t, n, long, wide, bone in ((0.1, 8, 0.05, 0.013, 'pescoco2'), (0.5, 9, 0.058, 0.016, 'pescoco2'), (0.9, 10, 0.066, 0.019, 'pescoco')):
        for i in range(n):
            a = math.tau * (i + 0.5 * (t == 0.5)) / n
            d = facing((0, 0.94, 0.3)) @ vec(math.cos(a), math.sin(a), 0)
            spot, up = onto(m, neck(t), d, -0.002, 0.12)
            pena(skin, spot, vec(0, -1, -0.34) + up * 0.34, up, long * (1.25 if macho else 1.0), wide, c['gola'] if (i + int(t * 10)) % 3 else c.get('gola2', c['gola']), bone, -0.12)
    for j, (high, n, long) in enumerate(((0.198, 9, 0.046), (0.222, 8, 0.046), (0.246, 7, 0.042))):
        for i in range(n):
            a = ((i + 0.5) / n - 0.5) * 2.5
            spot, up = onto(m, (0, high, 0.02), (math.sin(a), -0.12, math.cos(a)), -0.001, 0.14)
            pena(skin, spot, vec(0, -1, 0.0) + up * 0.1, up, long, 0.0155, c['peito'] if j < 2 else c['corpo'], 'peito' if abs(a) < 1.0 else 'corpo', -0.3, tip=c.get('pinta'))
    for s, e in lados:
        side = lambda y, z, lift: onto(m, (0, y, z), (s, 0.0, 0), lift, 0.16)[0]
        skin.sphere(side(0.232, 0.03, -0.006), (0.02, 0.034, 0.05), c['asa'], 'asa' + e, rx(8), 5, 9)
        for i in range(6):
            base = side(0.262 - i * 0.013, -0.018 - i * 0.002, 0.004 + 0.002 * (5 - i))
            pena(skin, base, (s * -0.1, -0.02 - i * 0.05, -1), (s, 0.2, 0), 0.125 - i * 0.008, 0.0165, c['ponta'], 'asa2' + e, -0.03)
        for i in range(5):
            base = side(0.262 - i * 0.015, 0.014 - i * 0.002, 0.011 + 0.0015 * (4 - i))
            pena(skin, base, (s * -0.03, -0.06 - i * 0.05, -1), (s, 0.2, 0), 0.084, 0.0165, c['asa'], 'asa' + e, -0.03, tip=c.get('pinta', c['ponta']))
        for i in range(4):
            base = side(0.26 - i * 0.017, 0.045, 0.011 + 0.0015 * (3 - i))
            pena(skin, base, (s * 0.02, -0.1 - i * 0.05, -1), (s, 0.2, 0), 0.06, 0.0175, c['asa'], 'asa' + e, -0.05)
    if macho:
        for i in range(9):
            a = (i - 4) / 4
            base, up = onto(m, (0, 0.22, -0.055), (a * 1.1, 1, -0.25), 0.0, 0.16)
            pena(skin, base, vec(a * 0.75, -0.28 - 0.45 * abs(a), -0.95), up, 0.11, 0.012, c['gola'], 'quadril', -0.18)
        for i in range(8):
            u = (i % 4) / 3
            s = -1 if i < 4 else 1
            base = vec(s * (0.006 + 0.008 * u), 0.262 - 0.008 * u, -0.108)
            pena_curva(skin, [base, base + (s * 0.008, 0.07, -0.035), base + (s * 0.014, 0.125, -0.085)], [0.01, 0.02, 0.006], (s, 0, 0.25), c['rabo'], 'cauda1')
        for i in range(10):
            s = -1 if i % 2 else 1
            u = (i // 2) / 4
            high, far, drop = 0.255 - 0.12 * u, 0.19 - 0.02 * u, 0.15 - 0.04 * u
            base = vec(s * (0.004 + 0.012 * u), 0.268 - 0.012 * u, -0.104)
            path = curva([base, base + (s * (0.01 + 0.014 * u), high * 0.72, -far * 0.22), base + (s * (0.016 + 0.026 * u), high, -far * 0.68), base + (s * (0.02 + 0.036 * u), high * 0.72, -far * 1.12), base + (s * (0.02 + 0.044 * u), high - drop, -far * 1.32)], 8)
            tone = c['rabo'] if i % 3 else c['rabo2']
            pena_curva(skin, path[:4], [0.009, 0.014, 0.0165, 0.017], (s, 0.1, 0.2), tone, 'cauda1', whole=(path, 0))
            pena_curva(skin, path[3:], [0.017, 0.017, 0.015, 0.011, 0.002], (s, 0.1, 0.2), tone, 'cauda2', whole=(path, 3))
    else:
        for i in range(9):
            u = (i - 4) / 4
            base = vec(u * 0.014, 0.262 - 0.01 * abs(u), -0.112)
            pena(skin, base, (u * 0.42, 0.95 - 0.38 * abs(u), -0.72), (1 if u >= 0 else -1, 0, 0.3), 0.125 - 0.022 * abs(u), 0.017, c['rabo'], 'cauda1', -0.1, tip=c.get('pinta'))
        for i in range(6):
            u = (i - 2.5) / 2.5
            base, up = onto(m, (0, 0.22, -0.07), (u, 0.9, -0.35), 0.0, 0.16)
            pena(skin, base, (u * 0.4, 0.28 - 0.5 * abs(u), -0.9), up, 0.072, 0.017, c['corpo'], 'quadril', -0.1)
    g = 1.75 if macho else 1.0
    comb = [(-0.026, 0.0), (-0.033, 0.011 * g), (-0.022, 0.012 * g), (-0.019, 0.025 * g), (-0.009, 0.014 * g), (-0.003, 0.029 * g), (0.006, 0.014 * g), (0.014, 0.024 * g), (0.019, 0.011 * g), (0.026, 0.012 * g), (0.028, -0.001), (0.01, -0.008), (-0.012, -0.008)]
    skin.slab(comb, 0.0085, 'ClothRed', 'cabeca', lado_z, (0, 0.392, 0.108), 0.22, 40)
    for s in (-1, 1):
        skin.sphere((s * 0.009, 0.336 - 0.007 * (g - 1), 0.126), (0.0055, 0.0145 * g ** 0.8, 0.0095), 'ClothRed', 'mandibula', rx(-8), 5, 7)
        skin.sphere((s * 0.0235, 0.358, 0.098), (0.003, 0.0075, 0.0055), 'CharLace' if c['corpo'] == 'CharLace' else 'PlasterPink', 'cabeca', None, 4, 6)
    skin.tube([(0, 0.368, 0.124), (0, 0.367, 0.143), (0, 0.359, 0.158)], [(0.0105, 0.009), (0.0075, 0.0062), (0.0012, 0.0012)], 'BlossomYellowDark', 'cabeca', 7)
    skin.tube([(0, 0.3585, 0.12), (0, 0.358, 0.14), (0, 0.356, 0.15)], [(0.008, 0.005), (0.0055, 0.0035), (0.001, 0.001)], 'ScorpionAmber', 'mandibula', 6)
    olho(skin, m, (0, 0.372, 0.115), (1, 0.1, 0.1), 0.0066, 'cabeca', 'BruteLight', None, 0.35)
    pes(f, skin, (0.04, 0.1, -0.028), (0.04, 0.014, -0.004), c['perna'], 0.0062, ((0, 0.05, 1), (0.024, 0.04, 0.95), (-0.024, 0.04, 0.95), (-0.006, -0.03, 0.8)), spur=macho)
    f.part('Corpo', skin)
    f.data['boca'] = ('cabeca', (0, 0.36, 0.157))
    return escala(f, 1.07 if not macho else 1.24)


def escala(f, s):
    f.bones = {n: (p * s, q) for n, (p, q) in f.bones.items()}
    f.chains = {n: (a, b, c * s) for n, (a, b, c) in f.chains.items()}
    for _, pile, _ in f.parts: pile.points = pile.points * s
    f.data['escala'], f.data['sombra'] = s, 0.5
    bone, p = f.data['boca']
    f.data['boca'] = (bone, vec(*p) * s)
    return f


def pintinho(name):
    f = Bicho(name)
    esqueleto_ave(f, dict(corpo=(0, 0.072, 0), quadril=(0, 0.07, -0.012), peito=(0, 0.075, 0.012), pescoco=(0, 0.095, 0.018), pescoco2=(0, 0.106, 0.022), cabeca=(0, 0.117, 0.026), mandibula=(0, 0.118, 0.045), cauda1=(0, 0.084, -0.04), cauda2=(0, 0.088, -0.05), asa=(0.03, 0.086, 0.012), asa2=(0.035, 0.078, -0.01), perna=(0.015, 0.052, 0), canela=(0.016, 0.032, -0.01), pata=(0.016, 0.006, 0), sola=0.014))
    m = Argila(f, 0.0026, 0.009)
    m.on('pele', 'BlossomYellow')
    m.ball((0, 0.072, -0.004), (0.036, 0.034, 0.042), 'corpo', 0.01)
    m.ball((0, 0.07, 0.018), (0.03, 0.03, 0.026), 'peito', 0.012)
    m.ball((0, 0.126, 0.028), (0.028, 0.027, 0.029), 'cabeca', 0.014)
    m.cone((0, 0.08, 0.014), (0, 0.11, 0.024), 0.026, 0.022, 'pescoco', 0.012)
    random = sorte.Random(9)
    for i in range(40):
        d = unit(vec(random.uniform(-1, 1), random.uniform(-0.6, 1), random.uniform(-1, 0.6)))
        q, n = onto(m, (0, 0.072, -0.004), d, -0.004, 0.08, 'pele')
        if q[1] > 0.096: continue
        m.cone(q, q + unit(n + vec(0, -0.5, -0.9)) * 0.013, 0.0075, 0.0015, 'corpo', 0.006)
    for x, y, z in ((0, 0.152, 0.018), (0.008, 0.15, 0.012), (-0.008, 0.15, 0.012), (0, 0.148, 0.004)): m.cone((x, y - 0.004, z), (x * 1.6, y + 0.008, z - 0.009), 0.006, 0.0015, 'cabeca', 0.005)
    for s, e in lados:
        m.cone((s * 0.016, 0.05, 0), (s * 0.016, 0.036, -0.007), 0.015, 0.006, 'perna' + e, 0.01)
        m.ball((s * 0.036, 0.078, -0.006), (0.007, 0.015, 0.024), 'asa' + e, 0.004, rx(14))
    m.cone((0, 0.08, -0.036), (0, 0.092, -0.056), 0.014, 0.003, 'cauda1', 0.01)
    m.stain('pele', 'BlossomYellowDark', ragged(any_of(inside(brush((0, 0.1, -0.036), (0.024, 0.022, 0.03))), inside(brush((0, 0.156, 0.014), (0.016, 0.012, 0.022)))), 3, 0.02, 0.003))
    skin = m.pinta(1700, scale=1500, edge=0.005, soft=0.0008, low=0.0)
    skin.tube([(0, 0.126, 0.052), (0, 0.124, 0.064), (0, 0.12, 0.07)], [(0.0075, 0.006), (0.005, 0.0042), (0.001, 0.001)], 'BruteLight', 'cabeca', 7)
    skin.tube([(0, 0.1195, 0.05), (0, 0.1185, 0.065)], [(0.0055, 0.0035), (0.002, 0.0015)], 'BruteDark', 'mandibula', 6)
    olho(skin, m, (0, 0.131, 0.035), (1, 0.06, 0.55), 0.0064, 'cabeca', None, None, 0.3)
    pes(f, skin, (0.016, 0.034, -0.008), (0.016, 0.006, 0), 'BruteLight', 0.0032, ((0, 0.02, 1), (0.01, 0.016, 0.95), (-0.01, 0.016, 0.95), (-0.002, -0.012, 0.8)), claw='BruteDark', big=0.5)
    f.part('Corpo', skin)
    f.data['boca'] = ('cabeca', (0, 0.12, 0.07))
    return escala(f, 1.12)


def papagaio(name='papagaio'):
    f = Bicho(name)
    f.root = 'corpo'
    for n, p, q in (('corpo', (0, 0.17, 0), None), ('quadril', (0, 0.15, -0.045), 'corpo'), ('peito', (0, 0.195, 0.025), 'corpo'), ('pescoco', (0, 0.24, 0.05), 'peito'), ('pescoco2', (0, 0.265, 0.058), 'pescoco'), ('cabeca', (0, 0.285, 0.063), 'pescoco2'), ('mandibula', (0, 0.283, 0.095), 'cabeca'), ('cauda1', (0, 0.125, -0.1), 'quadril'), ('cauda2', (0, 0.1, -0.2), 'cauda1')): f.bone(n, p, q)
    bones = (('asa', (0.05, 0.228, 0.038), 'peito'), ('seca', (0.056, 0.222, 0.02), 'asa'), ('secb', (0.058, 0.212, -0.002), 'asa'), ('asa2', (0.06, 0.204, -0.022), 'asa'), ('secc', (0.06, 0.2, -0.03), 'asa2'), ('pria', (0.06, 0.196, -0.042), 'asa2'), ('prib', (0.06, 0.19, -0.054), 'asa2'), ('pric', (0.06, 0.184, -0.064), 'asa2'), ('perna', (0.028, 0.125, -0.012), 'quadril'), ('canela', (0.03, 0.068, -0.03), 'perna'), ('pata', (0.03, 0.014, -0.002), 'canela'))
    for n, p, q in bones:
        for s, e in lados: f.bone(n + e, (s * p[0], p[1], p[2]), q if q in ('peito', 'quadril') else q + e)
    for s, e in lados: f.bird(e, (s * 0.03, 0, 0.03))
    way, up = unit(vec(0.0, -0.42, -1)), vec(1, 0.1, 0)
    opened = dict(asa=((1, 0.06, -0.12), (1.0, 0.0)), seca=((0.06, 0, -1), (1.0, 0.0)), secb=((0.2, 0, -1), (1.0, 0.0)), asa2=((1, 0.0, -0.16), (1.08, 0.9)), secc=((0.38, 0, -1), (1.05, 0.5)), pria=((0.72, 0, -0.9), (1.1, 0.95)), prib=((0.95, 0, -0.5), (1.14, 1.05)), pric=((1, 0, -0.14), (1.18, 1.15)))
    for n, (w, lag) in opened.items():
        for s, e in lados: f.wings[n + e] = (volta(way, up, w, (0, 1, 0)), lag)
    m = Argila(f, 0.0048, 0.016)
    m.on('pele', 'GrassDark')
    m.ball((0, 0.19, 0.022), (0.056, 0.062, 0.05), 'peito', 0.03)
    m.ball((0, 0.17, -0.015), (0.054, 0.055, 0.06), 'corpo', 0.04, rx(-26))
    m.cone((0, 0.155, -0.045), (0, 0.118, -0.115), 0.046, 0.02, 'quadril', 0.04)
    m.cone((0, 0.215, 0.035), (0, 0.27, 0.058), 0.047, 0.037, 'pescoco', 0.03)
    m.ball((0, 0.297, 0.066), (0.0395, 0.041, 0.045), 'cabeca', 0.02)
    m.ball((0, 0.285, 0.085), (0.033, 0.029, 0.03), 'cabeca', 0.016)
    for s, e in lados: m.cone((s * 0.028, 0.125, -0.008), (s * 0.03, 0.078, -0.024), 0.028, 0.0135, 'perna' + e, 0.018)
    m.stain('pele', 'GrassMid', ragged(inside(brush((0, 0.17, 0.05), (0.06, 0.08, 0.045)), brush((0, 0.125, -0.02), (0.05, 0.04, 0.06))), 3, 0.04, 0.005))
    m.stain('pele', 'BlossomYellow', ragged(both_of(inside(brush((0, 0.292, 0.088), (0.055, 0.045, 0.042))), lambda p: p[:, 2] - 0.055), 5, 0.04, 0.004))
    m.stain('pele', 'WaterShallow', ragged(inside(brush((0, 0.33, 0.1), (0.026, 0.018, 0.022))), 6, 0.03, 0.003))
    skin = m.pinta(1500, scale=900, edge=0.007, soft=0.001, low=0.0)
    for t, n, long in ((0.25, 9, 0.04), (0.8, 10, 0.05)):
        for i in range(n):
            a = math.tau * (i + 0.5 * (t > 0.5)) / n
            d = facing((0, 0.93, 0.36)) @ vec(math.cos(a), math.sin(a), 0)
            if d[2] > 0.55 and t < 0.5: continue
            spot, n_ = onto(m, mix((0, 0.275, 0.06), (0, 0.232, 0.042), t), d, -0.001, 0.12)
            pena(skin, spot, vec(0, -1, -0.45) + n_ * 0.28, n_, long, 0.0145, ('GrassMid', 'GrassDark', 'JungleGrass')[i % 3], 'pescoco2' if t < 0.5 else 'pescoco', -0.1)
    for s, e in lados:
        def side(y, z, lift): return onto(m, (0, y, z), (s, 0.0, 0), lift, 0.16)[0]
        w = lambda x, y=-0.42: (s * x, y, -1)
        out = (s, 0.1, 0)
        at = lambda n: f.bones[n + e][0]
        line = curva([side(0.232, 0.046, -0.002), side(0.222, 0.018, 0.002), side(0.204, -0.022, 0.004), side(0.186, -0.06, 0.004)], 6)
        skin.tube(line[:4], [0.008, 0.0125, 0.0125, 0.011], 'JungleGrass', 'asa' + e, 7)
        skin.tube(line[3:], [0.0108, 0.0095, 0.004], 'JungleGrass', 'asa2' + e, 7)
        skin.sphere(line[1] + vec(s * -0.001, -0.014, -0.006), (0.0115, 0.03, 0.044), 'JungleGrass', 'asa' + e, rx(24), 5, 9)
        for bone, n, long, tone, lift in (('pric', 3, 0.15, 'ClothNavy', 0.001), ('prib', 2, 0.146, 'ClothNavy', 0.003), ('pria', 2, 0.136, 'RoofBlue', 0.005), ('secc', 3, 0.118, 'ClothRed', 0.007), ('secb', 3, 0.108, 'RoofBlue', 0.009), ('seca', 3, 0.1, 'JungleGrass', 0.011)):
            p = at(bone)
            for i in range(n):
                u = i - (n - 1) / 2
                base = vec(p[0] + s * (lift - 0.002), p[1] - u * 0.0115 - 0.005, p[2] - u * 0.005)
                pena(skin, base, w(-0.2 - 0.02 * (n < 3), -0.42 - u * 0.05), out, long - abs(u) * 0.004, 0.0155, tone if bone != 'pria' or i else 'ClothNavy', bone + e, -0.03, 0.1, tip='ClothNavy' if bone in ('secc', 'secb') else None)
        for i in range(5):
            c = mix(line[0], line[3], (i + 0.6) / 5)
            pena(skin, c + vec(s * 0.0095, -0.002, 0), w(0.0, -0.46), out, 0.066, 0.0145, 'GrassDark', 'asa' + e, -0.06, 0.1)
            pena(skin, c + vec(s * 0.0125, -0.02, 0.012), w(-0.06, -0.4), out, 0.062, 0.015, 'GrassMid' if i % 2 else 'GrassDark', 'asa' + e, -0.06, 0.1)
            pena(skin, c + vec(s * 0.0145, 0.002, 0.008), w(0.0, -0.5), out, 0.042, 0.0135, 'ClothRed' if i == 0 else 'GrassMid', 'asa' + e, -0.06, 0.12)
        for i in range(4):
            c = mix(line[3], line[5], (i + 0.3) / 4)
            pena(skin, c + vec(s * 0.009, -0.002, 0), w(0.0, -0.44), out, 0.056, 0.0125, 'JungleGrass', 'asa2' + e, -0.06, 0.1)
    for i in range(9):
        u = (i - 4) / 4
        base = vec(u * 0.012, 0.125 - 0.004 * abs(u), -0.1)
        long = 0.2 - 0.05 * abs(u)
        way_ = unit(vec(u * 0.16, -0.27, -1))
        top = vec(u * 0.3, 1, -0.2)
        mid = base + way_ * long * 0.52
        pena_curva(skin, [base, base + way_ * long * 0.3, mid], [0.009, 0.0125, 0.0135], top, 'GrassDark' if i % 2 else 'JungleGrass', 'cauda1')
        pena_curva(skin, [mid, base + way_ * long * 0.8, base + way_ * long], [0.0135, 0.0125, 0.004], top, 'BlossomYellow' if 0 < i < 8 else 'ClothRed', 'cauda2')
    skin.tube(curva([(0, 0.298, 0.096), (0, 0.306, 0.122), (0, 0.29, 0.14), (0, 0.262, 0.133)], 6), [(0.018, 0.019), (0.017, 0.0185), (0.0145, 0.0165), (0.0105, 0.012), (0.006, 0.007), (0.0012, 0.0012)], 'MetalDark', 'cabeca', 9)
    skin.tube([(0, 0.279, 0.09), (0, 0.276, 0.112), (0, 0.28, 0.125)], [(0.0155, 0.0135), (0.013, 0.011), (0.007, 0.004)], 'BirchMark', 'mandibula', 8)
    for s in (-1, 1): skin.sphere(onto(m, (0, 0.303, 0.084), (s, 0.05, 0.12), -0.0045)[0], (0.0075, 0.0135, 0.0135), 'CharFur', 'cabeca', None, 5, 10)
    olho(skin, m, (0, 0.304, 0.085), (1, 0.05, 0.12), 0.0082, 'cabeca', 'BruteLight', None, 0.05)
    pes(f, skin, (0.03, 0.072, -0.028), (0.03, 0.013, -0.002), 'StoneBlockDark', 0.0062, ((0.011, 0.033, 1), (-0.011, 0.034, 1), (0.013, -0.026, 1), (-0.011, -0.025, 0.9)), big=0.8)
    f.part('Corpo', skin)
    f.data['boca'] = ('cabeca', (0, 0.265, 0.134))
    return escala(f, 1.06)


if __name__ in ('__main__', 'escultura'):
    want = [a for a in sys.argv if a in (*galinhas, 'galo', 'pintinho', 'papagaio')]
    for name, c in galinhas.items():
        if want and 'galinha' not in want: continue
        g = galinha('galinha', c)
        if name == 'galinha': first = f = guarda_bicho(g)
        else:
            limpa(g)
            f = assa(g, 'galinha_v%d' % (2 if name.endswith('branca') else 3), 1024, first)
        mostra(f, name)
    if not want or 'galo' in want:
        f = guarda_bicho(galinha('galo', dict(corpo='PineDark', peito='BirchMark', gola='BruteDark', gola2='ScorpionAmber', asa='RoofTileDark', ponta='PineDark', rabo='PineDark', rabo2='AirlinerTeal', perna='BlossomYellowDark'), True))
        mostra(f)
    if not want or 'pintinho' in want: mostra(guarda_bicho(pintinho('pintinho')))
    if not want or 'papagaio' in want:
        f = guarda_bicho(papagaio())
        mostra(f)
        mostra(f, 'papagaio_aberto', pose=Pose((0, 0, 0), dict(voo=(1, 8, 0), corpo=(18, 0, 0), cabeca=(-12, 0, 0))))
