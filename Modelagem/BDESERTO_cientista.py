from BDESERTO_kit import *
import DEADZONE_mortos as M

host, livid = 'HostSkin', 'HostSkinDark'
trunk = ('peito', 'tronco', 'quadril')
petals_ = (('petalaA', 0), ('petalaB', 120), ('petalaC', 240))


class Hospedeiro(Corpo):
    def at(self, bone):
        return self.bones[bone][0] if bone in self.bones else self.lost[bone]


def hospedeiro():
    b = Hospedeiro('cientista', 'BICHOS')
    b.lost = {name: b.bones.pop(name)[0] for name in ('dedosD', 'maoD')}
    for name, p in (('panoE', (-0.14, 0.92, 0.0)), ('panoD', (0.14, 0.92, 0.0)), ('panoT', (0, 0.93, -0.12))): b.bone(name, p, 'quadril')
    b.bone('panoG', (0, b.m['chest'] + 0.17, 0.12), 'peito')
    stalk = [(0.095, 1.33, -0.05), (0.16, 1.46, -0.085), (0.215, 1.6, -0.055)]
    for i, p in enumerate(stalk): b.bone('haste%d' % (i + 1), p, 'peito' if i == 0 else 'haste%d' % i)
    axis = unit(vec(0.12, 0.5, 0.86))
    neck = vec(0.245, 1.725, 0.02)
    a, o, s = frame_of(axis, (-0.3, 1, 0))
    b.bone('flor', neck - axis * 0.03, 'haste3')
    b.flor = (neck, axis, o, s)
    for name, turn in petals_:
        t = math.radians(turn)
        b.bone(name, neck + (o * math.cos(t) + s * math.sin(t)) * 0.075, 'flor')
    top = b.at('bracoD')
    b.turn = euler(0, 0, b.spread[0])
    b.arm = lambda p: top + b.turn @ (vec(*p) - top)
    whip = [(0.274, 0.83, 0.02), (0.3, 0.63, 0.05), (0.315, 0.43, 0.09), (0.325, 0.25, 0.15)]
    for i, p in enumerate(whip): b.bone('chicote%d' % (i + 1), b.arm(p), 'antebracoD' if i == 0 else 'chicote%d' % i)
    b.whip = [b.arm(p) for p in whip + [(0.33, 0.12, 0.26), (0.33, 0.085, 0.4)]]
    return b


def vine(pile, m, spots, radii, tone=skin, lift=0.004, sides=6):
    path = [onto(m, origin, way, lift)[0] for origin, way in spots]
    fine = []
    for i in range(len(path) - 1):
        middle, n = onto(m, mix(spots[i][0], spots[i + 1][0], 0.5), mix(spots[i][1], spots[i + 1][1], 0.5), lift)
        fine += [path[i], middle]
    fine.append(path[-1])
    fat = np.interp(np.linspace(0, 1, len(fine)), np.linspace(0, 1, len(radii)), radii)
    return pile.tube(fine, list(fat), tone, follow(m), sides, 70)


def bloom(b, pile, glow):
    neck, axis, o, s = b.flor
    m = Carne(b, 0.0085, 0.03)
    m.on('pele', skin)
    path = [b.at('haste1') + (-0.02, -0.08, 0.02), b.at('haste1'), b.at('haste2'), b.at('haste3'), neck - axis * 0.012]
    fat = (0.085, 0.074, 0.058, 0.056, 0.074)
    for i in range(4): m.cone(path[i], path[i + 1], fat[i], fat[i + 1], ('peito', 'haste1', 'haste2', 'haste3')[i], 0.03)
    m.ball(neck - axis * 0.02, 0.07, 'flor', 0.02)
    m.ball(neck + axis * 0.03, (0.055, 0.055, 0.05), 'flor', 0.004, facing(axis), cut=True)
    m.stain('pele', deep, lambda p: 0.068 - np.linalg.norm(p - (neck + axis * 0.03), axis=1))
    for i, t in enumerate((0.35, 0.8)):
        for j in range(1, 4):
            c, d = mix(path[j], path[j + 1], t), unit(path[j + 1] - path[j])
            m.stain('pele', dark, lambda p, c=c, d=d: np.minimum(0.011 - np.abs((p - c) @ d), 0.1 - np.linalg.norm(p - c, axis=1)))
    pile.join(m.mesh(760))
    ring_ = [neck + (o * math.cos(t) + s * math.sin(t)) * 0.076 for t in np.linspace(0, math.tau, 13)]
    pile.tube(ring_, [0.021] * 13, dark, 'flor', 7, 70, 1.0, tuple(axis), False)
    glow.sphere(neck + axis * 0.012, (0.048, 0.048, 0.055), light, 'flor', facing(axis), 7, 12)
    for k in range(6):
        t = math.tau * (k + 0.5) / 6
        d = o * math.cos(t) + s * math.sin(t)
        pile.tube([neck + d * 0.056 - axis * 0.01, neck + d * 0.062 + axis * 0.05, neck + d * 0.05 + axis * 0.1], [0.008, 0.006, 0.004], meat, 'flor', 5)
        glow.sphere(neck + d * 0.05 + axis * 0.104, 0.0095, light, 'flor', None, 4, 6)
    for name, turn in petals_:
        t = math.radians(turn)
        out = o * math.cos(t) + s * math.sin(t)
        spot_ = petal(pile, glow, neck, axis, out, 0.33, 0.122, name, 57, 0.022, 0.4, 0.62, 0.06, 0.0, 0.7, 10, 9, 5, 0.034)
        for u, v, size in ((0.55, 0.5, 0.02), (0.42, 0.31, 0.012), (0.42, 0.69, 0.012)):
            c = spot_(u, v, 1)
            n = unit(np.cross(spot_(u + 0.05, v, 1) - spot_(u - 0.05, v, 1), spot_(u, v + 0.05, 1) - spot_(u, v - 0.05, 1)))
            n = n if n @ out > 0 else -n
            lantern(pile, glow, c - n * 0.003, n, size, name, rim)
    for bone, c, d, size in (('haste1', mix(path[1], path[2], 0.35), path[2] - path[1], 0.072), ('haste2', mix(path[2], path[3], 0.4), path[3] - path[2], 0.062)):
        way = unit(vec(0.75, 0, -0.65) - unit(d) * (vec(0.75, 0, -0.65) @ unit(d)))
        plate(pile, c + way * (size - 0.014), -d, way, (0.13, size), bone, 84, 0.012, 0.014, 5, 9, 0.3, point=0.35)


def lash(b, pile, glow):
    m = Carne(b, 0.0085, 0.03)
    m.on('pele', skin)
    elbow, path, D = b.at('antebracoD'), b.whip, lambda *d: b.turn @ vec(*d)
    m.cone(mix(b.at('bracoD'), elbow, 0.62), elbow, 0.05, 0.062, 'bracoD', 0.02)
    m.cone(elbow, path[0], 0.066, 0.052, 'antebracoD', 0.03)
    m.ball(mix(elbow, path[0], 0.35) + D(0.006, 0, 0.01), (0.07, 0.075, 0.07), 'antebracoD', 0.03)
    fat = (0.052, 0.045, 0.038, 0.031, 0.023, 0.013)
    for i in range(5): m.cone(path[i], path[i + 1], fat[i], fat[i + 1], 'chicote%d' % min(4, i + 1), 0.02)
    front = D(-0.55, 0, 0.83)
    line_ = lambda p: np.min(np.stack([np.linalg.norm(p - path[i] - np.clip(((p - path[i]) @ (path[i + 1] - path[i])) / np.sum((path[i + 1] - path[i]) ** 2), 0, 1)[:, None] * (path[i + 1] - path[i]) - front * fat[i], axis=1) - fat[i] * 0.95 for i in range(5)]), axis=0)
    m.stain('pele', pale, lambda p: -line_(p))
    pile.join(m.mesh(1000))
    side = D(0.8, 0, -0.6)
    for t, w, L in ((0.05, 0.076, 0.17), (0.62, 0.066, 0.16)): plate(pile, mix(elbow, path[0], t) + side * (w - 0.012), path[0] - elbow, side, (L, w), 'antebracoD', 88, 0.014, 0.016, 5, 9, 0.3, point=0.4)
    for i in range(5):
        c, d = mix(path[i], path[i + 1], 0.45), unit(path[i + 1] - path[i])
        out = unit(side - d * (side @ d))
        plate(pile, c + out * fat[i] * 0.9, d, out, (0.135 - 0.012 * i, fat[i] * 0.98), 'chicote%d' % min(4, i + 1), 74, 0.008, 0.012, 4, 7, 0.35, point=0.4)
        out = unit(front - d * (front @ d))
        if i < 4: lantern(pile, glow, c + out * (fat[i] + fat[i + 1]) * 0.49, out, 0.0125 - 0.001 * i, 'chicote%d' % (i + 1), deep)
    end, d = path[-1], unit(path[-1] - path[-2])
    u = unit(np.cross(d, D(0, 1, 0.01)))
    for turn in (0, 120, 240):
        t = math.radians(turn)
        r = u * math.cos(t) + np.cross(d, u) * math.sin(t)
        claw(pile, end - d * 0.012, end + d * 0.11 + r * 0.045, 0.015, 'chicote4', shell, 'Bone', tuple(r * 0.028), 6, 1.0, 0.4)


hole = vec(0.112, 1.175, 0.085)
torn_ = vec(0.125, 1.35, -0.05)


def dressed(b, make):
    m = Massa(0.0112, 0.04)
    flesh(m, b, host, 1.0)
    m.shapes = [s for s in m.shapes if s.bone != 'antebracoD']
    names = make(m)
    for layer in names:
        m.on(layer).ball(hole, (0.082, 0.105, 0.11), 'peito', 0.004, cut=True)
        for k in range(7):
            t = math.tau * (k + 0.3) / 7
            m.cone(hole + (math.cos(t) * 0.07, math.sin(t) * 0.09, 0.05), hole + (math.cos(t) * 0.118, math.sin(t) * 0.145, 0.05), 0.024, 0.003, 'peito', 0.003, cut=True)
        m.on(layer).ball(torn_, (0.1, 0.085, 0.105), 'peito', 0.004, cut=True)
    m.on('pele').ball(hole + (0.0, 0.0, 0.0), (0.075, 0.095, 0.06), 'peito', 0.03)
    for c, s in (((0.094, 1.215, 0.142), 0.03), ((0.142, 1.185, 0.13), 0.025), ((0.1, 1.135, 0.142), 0.024), ((0.135, 1.12, 0.128), 0.018)): m.ball(c, s, 'peito', 0.02)
    m.stain('pele', skin, inside(brush(hole, (0.125, 0.155, 0.15)), brush(torn_, (0.15, 0.13, 0.15))))
    m.stain('pele', meat, inside(brush(hole + (0.0, 0.0, 0.05), (0.05, 0.066, 0.06))))
    for s, e in lados[1:]: m.stain('pele', skin, inside(stroke(mix(b.at('bracoD'), b.at('antebracoD'), 0.4), b.at('antebracoD'), 0.09, 0.09)))
    return m


def growth(pile, glow, m):
    for c, s in (((0.094, 1.215, 0.142), 0.021), ((0.142, 1.185, 0.13), 0.017), ((0.1, 1.135, 0.142), 0.016), ((0.135, 1.12, 0.128), 0.012)):
        spot_, n = onto(m, vec(*c) - (0, 0, 0.06), (0.1, 0, 1), -0.002)
        lantern(pile, glow, spot_, n, s, 'peito', deep)
    vine(pile, m, [((0, 1.1, 0), (0.85, 0, 1)), ((0, 1.03, 0), (0.55, 0, 1)), ((0, 0.97, 0), (0.75, 0, 1)), ((0, 0.92, 0), (1.1, 0, 0.7))], (0.022, 0.018, 0.014, 0.006))
    vine(pile, m, [((0, 1.24, 0), (0.25, 0, 1)), ((0, 1.2, 0), (-0.1, 0, 1)), ((0, 1.13, 0), (-0.42, 0, 1)), ((0, 1.1, 0), (-0.85, 0, 0.8))], (0.02, 0.016, 0.012, 0.005))
    vine(pile, m, [((0, 1.28, 0), (0.7, 0, -0.7)), ((0, 1.2, 0), (0.35, 0, -1)), ((0, 1.1, 0), (0.1, 0, -1)), ((0, 1.02, 0), (-0.2, 0, -1))], (0.024, 0.02, 0.015, 0.006))


def extremes(pile, b, shoe='CharLeatherDark', glove=None):
    hand(pile, b, -1, glove or host, 'Bone', 1.16, 30, 1.1, 1.14, 0.02, None if glove else livid, 330, seed=2, glove=glove is not None)
    boot(pile, b, -1, shoe, 'Black', 0.17, None, None, None, triangles=330)
    foot(pile, b, 1, host, 'Bone', 1.08, 320, livid)


def jaleco(b, under='PlasterSky', legs='SteelGrayDark', necktie='ClothRed', high=False, coat='LabWhite', shade='Marble', shoe='CharLeatherDark'):
    def make(m):
        M.trousers(m, b, legs, (0.97, 0.7), seed=3)
        M.shirt(m, b, under, 0.88, 0.012, neck=None if high else (0.082, 0.07, 0.1))
        if high: m.cone((0, 1.31, -0.012), (0, 1.43, -0.022), 0.098, 0.088, 'peito', 0.02)
        M.shirt(m, b, coat, 0.885, 0.032, name='casaco', neck=(0.092, 0.07, 0.11))
        m.on('casaco').ball((0, 0.935, -0.004), (0.238, 0.075, 0.17), 'quadril', 0.05)
        m.box((0.0, 1.0, 0.2), (0.05, 0.34, 0.16), 'peito', 0.004, None, 0.0, cut=True)
        m.cone((0, 1.2, 0.16), (0, 1.38, 0.13), 0.05, 0.1, 'peito', 0.004, cut=True)
        M.sleeves(m, b, coat, (0.95, 0.36), 0.03, torn=(0, 8), seed=4)
        return ('camisa', 'casaco', 'mangas')
    m = dressed(b, make)
    pile, glow = m.mesh(2700), Pile()
    M.tails(pile, m, b, coat, shade, 0.93, 0.5, 20, 0.06, 11)
    lapel = [vec(-0.074, 1.395, 0.07)] + [onto(m, (-x, y, 0), (0, 0, 1), 0.008)[0] for x, y in ((0.094, 1.32), (0.076, 1.23), (0.064, 1.15))]
    strap(pile, lapel, 0.036, shade, 'peito', 0.012, lambda p: vec(0, 0.1, 1))
    for s, e in lados: M.pocket(pile, m, s * 0.12, 0.965, (0.078, 0.082), shade, 'quadril')
    M.pocket(pile, m, -0.108, 1.21, (0.07, 0.07), shade, 'peito')
    for i, pen in enumerate(('ClothRed', 'ClothNavy')): pile.block(onto(m, (-0.095 - 0.024 * i, 1.255, 0), (0, 0, 1), 0.006)[0], (0.012, 0.05, 0.012), pen, 'peito', 0.003)
    if necktie: M.tie(pile, m, b, necktie, 'Velvet', 1.0, -0.03)
    growth(pile, glow, m)
    extremes(pile, b, shoe)
    return pile, glow


def tecnico(b, suit='HazmatSuit', band_='JumpOrange'):
    def make(m):
        M.trousers(m, b, suit, (0.97, 0.7), 0.03, seed=5)
        M.shirt(m, b, suit, None, 0.034, name='casaco', neck=(0.095, 0.06, 0.11))
        m.ball((0, 0.93, 0), (0.19, 0.075, 0.15), 'quadril', 0.03)
        M.sleeves(m, b, suit, (0.97, 0.36), 0.032, torn=(0, 8), seed=7)
        return ('casaco', 'mangas')
    m = dressed(b, make)
    m.on('casaco').cone((-0.09, 1.38, -0.085), (0.02, 1.36, -0.125), 0.055, 0.05, 'peito', 0.02).cone((-0.09, 1.38, -0.085), (-0.125, 1.35, 0.02), 0.055, 0.035, 'peito', 0.02)
    pile, glow = m.mesh(2700), Pile()
    belt(pile, m, 0.955, 0.05, 'Black', 'quadril', 0.006, 'SteelGrayLight')
    for t in (0.4, 0.75): band(pile, m, b.at('antebracoE'), b.at('maoE'), t, 0.034, band_)
    band(pile, m, b.at('canelaE'), b.at('peE'), 0.35, 0.036, band_, reach=0.14)
    strap(pile, [onto(m, (x, y, 0), (0, 0, 1), 0.006)[0] for x, y in ((-0.012, 1.31), (-0.01, 1.22), (-0.006, 1.12), (0, 1.02), (0, 0.985))], 0.022, 'SteelGrayDark', follow(m), 0.01, lambda p: vec(0, 0, 1))
    M.pocket(pile, m, -0.11, 1.2, (0.085, 0.075), 'HazmatSuit', 'peito', band_)
    spot_, n = plate_on(pile, m, (-0.11, 1.285, 0), (0, 0, 1), (0.07, 0.03), 'EyeWhite', 'peito', 0.003, 0.003, 0, 0.01)
    pile.block(spot_ + n * 0.006, (0.05, 0.008, 0.006), 'Black', 'peito', 0.001, facing(n))
    for s in (-1,):
        spot_, n = onto(m, (s * 0.135, 0.955, 0), (s, 0, 0.25), 0.03)
        pile.block(spot_, (0.05, 0.1, 0.05), 'SteelGrayDark', 'quadril', 0.008, facing(n))
        pile.block(spot_ + vec(0, 0.062, 0), (0.012, 0.05, 0.012), 'Black', 'quadril', 0.003, facing(n))
    growth(pile, glow, m)
    extremes(pile, b, 'Rubber', 'Rubber')
    return pile, glow


heads = {
    'a': dict(gaunt=0.9, nose='nariz', eyes=(0.92, 0), hair='SteelGrayLight', style='monge', gape=1.0, seed=4),
    'b': dict(gaunt=0.7, nose='nariz', eyes=(1, 0), hair='BarkDark', style='coque', gape=0.6, seed=7),
    'c': dict(gaunt=1.0, nose='osso', eyes=(1, 0), hair='BarkDark', style='falho', gape=1.2, grin=-1, seed=9),
}


def crust(b, pile, glow, m=None):
    base = vec(0, b.m['neck'], 0)
    for i, (x, y, z, s) in enumerate(((0.074, 0.262, 0.172, 0.03), (0.118, 0.225, 0.143, 0.02), (0.112, 0.302, 0.146, 0.021), (0.146, 0.262, 0.104, 0.015))):
        n = unit(vec(x * 1.1, 0.1 * (y - 0.24), z))
        lantern(pile, glow, base + vec(x, y, z), n, s, 'cabeca', dark)
    for a, c, r in (((0.075, 0.33, 0.17), (0.05, 0.43, 0.13), 0.014), ((0.145, 0.235, 0.12), (0.15, 0.13, 0.09), 0.014), ((0.05, 0.225, 0.19), (0.015, 0.16, 0.19), 0.01), ((0.16, 0.3, 0.09), (0.19, 0.36, -0.02), 0.015)):
        a, c = vec(*a), vec(*c)
        pile.tube([base + a, base + (a + c) / 2 * 1.02 + vec(0, 0.004, 0.006), base + c], [r, r * 0.8, r * 0.25], skin, 'cabeca', 6)


def cientista(which=('a', 'b', 'c')):
    b = hospedeiro()
    pile, glow = Pile(), Pile()
    bloom(b, pile, glow)
    lash(b, pile, glow)
    b.part('corpo;todos', pile)
    b.part('brilho;todos', glow)
    makes = {'a': lambda: jaleco(b), 'b': lambda: jaleco(b, 'LabTeal', 'ClothNavy', None, True, shoe='Black'), 'c': lambda: tecnico(b)}
    for name in which:
        body, shine = makes[name]()
        face, eyes = head(b, host, livid, 'LichGlow', sockets=skin, gum=dark, teeth='CharTeeth', **heads[name])
        body.join(face)
        shine.join(eyes)
        crust(b, body, shine)
        b.part('corpo;' + name, body)
        b.part('brilho;' + name, shine)
    return b.bake()


def flor(b, k, wobble=0.0):
    neck, axis, o, s = b.flor
    out = {}
    for i, (name, turn) in enumerate(petals_):
        t = math.radians(turn)
        out[name] = spin(np.cross(axis, o * math.cos(t) + s * math.sin(t)), 60 * k + wobble * (1 if i else -1))
    return out


mole = {'cabeca': (12, -8, 32), 'mandibula': (14, 0, 0), 'tronco': (10, 0, -5), 'peito': (8, 0, -4), 'bracoE': (-22, 0, -8), 'antebracoE': (-34, 0, 0), 'bracoD': (6, 0, 10), 'coxaE': (-14, 0, 0), 'canelaE': (18, 0, 0), 'coxaD': (10, 0, 0), 'canelaD': (12, 0, 0)}


if __name__ == '__main__':
    b = cientista()
    if '-foto' in sys.argv:
        piles = [posed(b, {**mole, **flor(b, 0.35)}, look=name) for name in 'abc']
        shot('cie_a', [moved(p, (-1.05 + 1.05 * i, 0, 0), 12) for i, p in enumerate(piles)] + [moved(piles[0], (2.1, 0, 0), 195)], (0.5, 1.25, 4.6), (0.5, 1.0, 0), 38, (1700, 950))
        shot('cie_b', [moved(p, (-0.62 + 0.62 * i, 0, 0), 14) for i, p in enumerate(piles)], (0.0, 1.62, 1.75), (0.0, 1.45, 0), 32, (1600, 850))
    b.finish()
