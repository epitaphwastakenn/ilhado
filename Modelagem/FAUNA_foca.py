from FAUNA_neve import *


def foca(nome, L, H, F, c):
    f = Bicho(nome)
    f.root = 'corpo'
    at = lambda x, y, z: vec(x, y, z) * L
    f.bone('corpo', at(0, 0.24, -0.06))
    f.bone('quadril', at(0, 0.19, -0.42), 'corpo')
    f.bone('cauda1', at(0, 0.12, -0.66), 'quadril')
    f.bone('peito', at(0, 0.25, 0.2), 'corpo')
    f.bone('pescoco', at(0, 0.29, 0.4), 'peito')
    f.bone('cabeca', at(0, 0.36, 0.56), 'pescoco')
    f.bone('mandibula', at(0, 0.36, 0.56) + vec(0, -0.035, 0.02) * H, 'cabeca')
    f.bone('pernaFE', at(-0.17, 0.15, 0.24), 'peito', True)
    f.bone('pataFE', at(-0.25, 0.06, 0.18), 'pernaFE', True)
    f.bone('pernaTE', at(-0.035, 0.1, -0.74), 'cauda1', True)
    f.bone('pataTE', at(-0.06, 0.09, -0.86), 'pernaTE', True)
    m = Barro(0.0125 * L, 0.05 * L, c['suave'], c['fio'], 170)
    m.on('pele', c['base'])
    ball = lambda p, r, b, k=0.1: m.ball(at(*p), vec(*r) * L * vec(F, F, 1), b, k * L)
    ball((0, 0.235, 0.16), (0.2, 0.2, 0.25), 'peito')
    ball((0, 0.235, -0.1), (0.225, 0.22, 0.34), 'corpo')
    ball((0, 0.185, -0.4), (0.165, 0.16, 0.28), 'quadril')
    m.cone(at(0, 0.15, -0.55), at(0, 0.1, -0.76), 0.1 * L * F, 0.055 * L, 'cauda1', 0.08 * L)
    m.chain([at(0, 0.27, 0.3), at(0, 0.31, 0.44), at(0, 0.355, 0.55)], [0.165 * L * F, 0.13 * L * F, 0.105 * H], 'pescoco', 0.09 * L)
    for s, e in lados:
        m.cone(at(s * 0.14, 0.16, 0.24), at(s * 0.25, 0.065, 0.18), 0.055 * L, 0.04 * L, 'pernaF' + e, 0.04 * L)
        for i in range(5):
            u = i / 4
            tip = at(s * (0.37 - 0.05 * u), 0.03, 0.17 - 0.125 * u)
            m.cone(at(s * 0.25, 0.055, 0.195 - 0.045 * u), tip, 0.032 * L, 0.018 * L, 'pataF' + e, 0.014 * L)
        m.cone(at(s * 0.03, 0.105, -0.7), at(s * 0.06, 0.09, -0.86), 0.05 * L, 0.036 * L, 'pernaT' + e, 0.03 * L)
        for i in range(5):
            u = (i - 2) / 2
            long = 0.19 + 0.045 * abs(u)
            m.cone(at(s * 0.06, 0.09 + 0.02 * u, -0.85), at(s * (0.105 + 0.02 * (1 - abs(u))), 0.1 + 0.105 * u, -0.85 - long), 0.03 * L, 0.0155 * L, 'pataT' + e, 0.014 * L)
    m.box(at(0, -0.05, 0), at(0.6, 0.05, 1.6), 'corpo', 0.01, None, 0.0, cut=True)
    if c.get('pelo'):
        mechas(m, 46, 4, (-0.55 * L, 0.34 * L, 0.2 * L, 0.27 * L), (0, 105), 0.06 * L, (0, -0.35, -1.0), 1.7, 0.2)
    for tone, field in c['manchas'](at, L): m.stain('pele', tone, field)
    random = sorte.Random(9)
    spots = []
    for i in range(c.get('pintas', 0)):
        z = random.uniform(-0.56, 0.42) * L
        a = random.uniform(-1.75, 1.75)
        q, n = onto(m, (0, 0.23 * L, z), (math.sin(a), math.cos(a), 0), 0, 0.6 * L)
        r = random.uniform(0.006, 0.026) * L
        if any(np.linalg.norm(q - o) < r + t + 0.008 * L for o, t in spots): continue
        spots.append((q, r))
    if spots: m.stain('pele', c['pinta'], any_of(*[inside(brush(q, (r, r, r * random.uniform(1.0, 1.7)))) for q, r in spots]))
    skin = m.mesh(c['malha'], fine=4)

    b = 'cabeca'
    P = Place(at(0, 0.36, 0.56), euler(4), H)
    k = Barro(0.0078 * H, 0.03, 0.0045, c['fio'], 240, 2.2)
    k.on('pele', c['cara'])
    P.ball(k, (0, 0.012, 0.03), (0.125, 0.112, 0.13), b, 0.04)
    P.ball(k, (0, 0.045, 0.03), (0.1, 0.08, 0.1), b, 0.04)
    P.cone(k, (0, 0.0, 0.0), (0, -0.055, -0.13), 0.112, 0.078, 'pescoco', 0.05)
    P.cone(k, (0, -0.005, 0.1), (0, -0.018, 0.178), 0.075, 0.05, b, 0.045)
    P.ball(k, (0.032, -0.027, 0.19), (0.043, 0.037, 0.043), b, 0.018, both=True)
    P.ball(k, (0, 0.012, 0.19), (0.03, 0.026, 0.035), b, 0.02)
    P.ball(k, (0.066, 0.03, 0.118), (0.034, 0.034, 0.024), b, 0.018, both=True)
    P.box(k, (0, -0.092, 0.15), (0.09, 0.034, 0.11), b, 0.01, euler(4), 0.008, cut=True)
    P.ball(k, (0, -0.06, 0.16), (0.036, 0.02, 0.055), b, 0.01, cut=True)
    k.stain('pele', c['focinho'], ragged(inside(P.brush((0, -0.03, 0.2), (0.085, 0.055, 0.06))), 4, 0.05, 0.006))
    orbita(k, (0.03, 0.022, 0.05), (0.62, 0.14, 0.78), c['olho'] * H, c['orbita'], P, (1.35, 1.35), (0, 0))
    k.stain('pele', 'CharMouth', inside(P.brush((0, -0.062, 0.15), (0.05, 0.02, 0.075))))
    k.stain('pele', 'Black', any_of(inside(P.stroke((0, -0.008, 0.245), (0, -0.056, 0.226), 0.0055, 0.0055)), *[inside(P.brush((s * 0.119, 0.016, 0.01), (0.014, 0.009, 0.013))) for s in (1, -1)]))
    k.stain('pele', c['nuca'], ragged(inside(P.brush((0, 0.1, -0.1), (0.08, 0.06, 0.1))), 3, 0.08, 0.02))
    k.stain('pele', c['papo'], ragged(inside(P.brush((0, -0.15, -0.06), (0.14, 0.08, 0.14))), 3, 0.08, 0.015))
    k.emenda(m, P, -0.06, 0.045)
    head = k.mesh(c['rosto'], fine=5)
    j = Barro(0.0075 * H, 0.03, 0.004, c['fio'], 240, 1.6)
    j.on('pele', c['cara'])
    P.cone(j, (0.045, -0.066, 0.03), (0.016, -0.068, 0.172), 0.032, 0.022, 'mandibula', 0.025, both=True)
    P.ball(j, (0, -0.066, 0.175), (0.032, 0.021, 0.028), 'mandibula', 0.02)
    P.ball(j, (0, -0.07, 0.08), (0.052, 0.028, 0.08), 'mandibula', 0.02)
    P.ball(j, (0, -0.05, 0.13), (0.028, 0.016, 0.062), 'mandibula', 0.008, cut=True)
    j.stain('pele', 'CharMouth', inside(P.brush((0, -0.049, 0.13), (0.034, 0.02, 0.07))))
    head.join(j.mesh(220, fine=8))
    local = Pile()
    local.sphere((0, -0.055, 0.125), (0.022, 0.009, 0.055), 'CharTongue', 'mandibula', None, 4, 8)
    nose = vec(0, 0.008, 0.226)
    local.sphere(nose, (0.0235, 0.0165, 0.015), 'EyeBlack', b, euler(-22), 5, 9)
    for s in (-1, 1):
        local.sphere(nose + (s * 0.01, -0.002, 0.0125), (0.0042, 0.0075, 0.004), 'Black', b, euler(0, 0, s * 28), 3, 5)
        for q in range(5):
            base = vec(s * (0.045 + 0.007 * (q % 2)), -0.014 - 0.0085 * q, 0.222 - 0.006 * (q % 3))
            local.spike(base, base + vec(s * (0.085 + 0.01 * (q % 2)), -0.012 - 0.013 * q, 0.014 - 0.008 * q), 0.0026, c['bigode'], b, 3, (0, -0.012, 0), steps=2)
        local.spike((s * 0.02, -0.052, 0.198), (s * 0.021, -0.07, 0.2), 0.0055, 'CharTeeth', b, 4, steps=1)
    P.put(head, local)
    olhos(head, k, (0.03, 0.022, 0.05), (0.62, 0.14, 0.78), c['olho'] * H, 'EyeBlack', c['palpebra'], sink=0.42, opened=0.24, tilt=-6, pitch=4, ahead=0.3, shine=0.3, place=P, rings=7, sides=12)
    skin.join(head)
    for s, e in lados:
        for i in range(5):
            u = i / 4
            tip = at(s * (0.383 - 0.05 * u), 0.031, 0.172 - 0.13 * u)
            skin.spike(tip, tip + at(s * 0.032, -0.014, -0.008), 0.0075 * L, 'Soot', 'pataF' + e, 4, steps=1)
    f.part('Corpo', skin)
    vida(f, L)
    return f


def vida(f, L):
    up = lambda x, y, z: (x * L, y * L, z * L)
    limp = lambda move, **turns: Pose(up(*move), turns, limp=1.0)
    cauda = lambda a, lift=0.0: dict(pernaTE=(lift, -4 - a, 0), pernaTD=(lift, 4 + a, 0), pataTE=(0, -6 - a, 0), pataTD=(0, 6 + a, 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        flap = max(0.0, onda(t, 1, 0.55)) ** 3 * onda(t, 6)
        return limp((0, 0.004 * b, 0), corpo=(-0.5 * b, 0, 0), peito=(-5 - b, 2 * s, 0), pescoco=(-10 + 1.5 * b, 12 * s, 0), cabeca=(9 - b, 16 * onda(t, 1, 0.08), 5 * s), mandibula=(1, 0, 0), quadril=(1, -2 * s, 0), pernaFE=(0, 0, 3 * b), pernaFD=(0, 10 * flap, -3 * b - 16 * abs(flap)), **cauda(4 + 4 * s))

    def arrasta(force):
        def pose(t):
            a, c, d = onda(t), onda(t, 1, -0.17), onda(t, 1, -0.34)
            return limp((0, 0.03 * force * (1 + a), 0), corpo=(-7 * force * a, 0, 0), peito=(-4 + 14 * force * c, 0, 0), pescoco=(-10 - 9 * force * c, 0, 0), cabeca=(9 + 3 * force * a, 0, 0), mandibula=(1, 0, 0), quadril=(8 * force * d + 2, 0, 0), cauda1=(5 + 11 * force * max(-0.3, -a), 0, 0),
                pernaFE=(0, 28 * force * c, 8 * force * a), pernaFD=(0, -28 * force * c, -8 * force * a), pataFE=(0, 12 * force * c, -8 * force * a), pataFD=(0, -12 * force * c, 8 * force * a), **cauda(5 + 5 * c, 5 * force * max(0.0, -a)))
        return pose

    def nadar(t):
        a, c, d = onda(t), onda(t, 1, -0.16), onda(t, 1, -0.32)
        junto = dict(pernaFE=(0, -56, -14 - 4 * a), pernaFD=(0, 56, 14 - 4 * a), pataFE=(0, -14, -6), pataFD=(0, 14, 6))
        return limp((0.012 * a, 0.0, 0), corpo=(0, 3 * a, 3 * a), peito=(2, 5 * a, 0), pescoco=(9, -4 * a, 0), cabeca=(-7, -5 * a, 0), mandibula=(0, 0, 0), quadril=(-2, 16 * c, 0), cauda1=(-3, 24 * d, 0), pernaTE=(0, 18 * d - 4, 0), pernaTD=(0, 18 * d + 4, 0), pataTE=(0, 20 * onda(t, 1, -0.45), 0), pataTD=(0, 20 * onda(t, 1, -0.45), 0), **junto)

    def comer(t):
        b, s = onda(t, 5), onda(t)
        joga = max(0.0, onda(t, 1, -0.3)) ** 4
        return limp((0, 0, 0), peito=(5 - 14 * joga, 0, 0), pescoco=(20 - 42 * joga, 8 * s, 0), cabeca=(9 - 24 * joga, 5 * s, 10 * onda(t, 3) * (1 - joga)), mandibula=(7 + 7 * b, 0, 0), pernaFE=(0, 16, 0), pernaFD=(0, -16, 0), **cauda(5))

    def descansar(t):
        b, s = onda(t, 2), onda(t)
        coca = max(0.0, onda(t, 1, 0.5)) ** 2 * onda(t, 8)
        pose = deitado(f, 1, 0.215 * L, dict(corpo=(0, 0, 0), peito=(2 - b, -5, 0), pescoco=(-4, -6 - 2 * s, -16), cabeca=(-2, 4, -16 - 2 * b), mandibula=(0, 0, 0), quadril=(2, 7, 0), cauda1=(-3, 12 + 3 * s, 0), pernaFE=(0, -62, -46), pernaFD=(0, 24, 10 + 22 * coca), pataFD=(0, 0, 16 * coca), **cauda(8 + 5 * s)), (0, 0, -32))
        return pose

    def deslizar(t):
        a, c = onda(t, 2), onda(t, 2, 0.25)
        return limp((0, 0.008, 0), corpo=(-2, 2 * a, 2 * c), peito=(-4 + c, 3 * a, 0), pescoco=(-5, -3 * a, 0), cabeca=(6, -3 * a, 3 * c), mandibula=(5, 0, 0), quadril=(2, 6 * a, 0), cauda1=(5, 9 * c, 0), pernaFE=(0, -50, -12 + 5 * a), pernaFD=(0, 50, 12 + 5 * a), **cauda(9 + 4 * a, 4))

    f.volta('parado', 5.0, parado, 44)
    f.clip('andar', 0.42 / 0.7 * L ** 0.5, [arrasta(0.72)(i / 22) for i in range(22)], True, 0.42 * L ** 0.5)
    f.clip('correr', 1.05 / 2.8 * L ** 0.5, [arrasta(1.25)(i / 20) for i in range(20)], True, 1.05 * L ** 0.5)
    f.clip('nadar', 0.9, [nadar(i / 28) for i in range(28)], True, 2.2 * L)
    f.volta('comer', 3.4, comer, 48)
    f.volta('descansar', 6.0, descansar, 56)
    f.volta('deslizar', 1.2, deslizar, 24)
    calma = parado(0.0)
    alto = limp((0, 0.01, 0), peito=(-15, 0, 0), pescoco=(-26, 0, 0), cabeca=(16, 0, 0), mandibula=(1, 0, 0), quadril=(2, 0, 0), pernaFE=(0, 14, -8), pernaFD=(0, -14, 8), **cauda(8, -8))
    espia = lambda y: limp((0, 0.01, 0), **mista(alto.turns, pescoco=(-25, y * 0.6, 0), cabeca=(15, y, y * 0.15)))
    f.cena('levantar', [(0, calma), (0.5, alto, quick), (1.1, espia(34)), (1.5, espia(34)), (2.2, espia(-34)), (2.7, espia(-34)), (3.1, alto), (3.7, calma)], 60)
    fora = limp((0, 0.01, 0), **mista(alto.turns, pescoco=(-32, 0, 0), cabeca=(4, 0, 0), mandibula=(24, 0, 0)))
    f.cena('latir', [(0, calma), (0.3, alto), (0.45, fora, quick), (0.62, alto), (0.8, fora, quick), (1.0, alto), (1.2, fora, quick), (1.45, alto), (1.9, calma)], 44)
    aceno = lambda a: limp((0, 0.0, 0), **mista(alto.turns, peito=(-8, 0, 12), pescoco=(-14, -12, 6), cabeca=(8, -14, 12), pernaFE=(-20, 10, -74 - a), pataFE=(0, 0, -18 - a)))
    f.cena('abanar', [(0, calma), (0.45, aceno(0), quick), (0.65, aceno(24)), (0.85, aceno(-14)), (1.05, aceno(24)), (1.25, aceno(-14)), (1.45, aceno(24)), (1.65, aceno(0)), (2.2, calma)], 48)
    susto = limp((0, 0.03, -0.05), **mista(alto.turns, mandibula=(18, 0, 0)))
    tomba = deitado(f, 1, 0.215 * L, dict(peito=(4, -4, 0), pescoco=(12, -10, -16), cabeca=(8, 0, -18), mandibula=(9, 0, 0), quadril=(0, 8, 0), cauda1=(0, 10, 0), pernaFE=(0, -62, -46), pernaFD=(0, 26, 8), **cauda(4)), (0, 0, 0))
    f.cena('morrer', [(0, calma), (0.3, susto, quick), (0.6, susto), (1.1, tomba, heavy), (1.25, deitado(f, 1, 0.235 * L, tomba.turns, (0, 0, -8))), (1.45, tomba), (2.0, tomba)], 40)


def adulta():
    def manchas(at, L):
        return [('BirchBark', ragged(any_of(lambda p: 0.125 * L - p[:, 1], inside(brush(at(0, 0.18, 0.42), vec(0.2, 0.13, 0.16) * L))), 5, 0.3 * L, 0.05 * L)), ('WolfGray', ragged(inside(stroke(at(0, 0.5, 0.25), at(0, 0.42, -0.5), 0.145 * L, 0.13 * L)), 8, 0.2 * L, 0.05 * L))]
    return foca('foca', 1.0, 1.0, 1.0, dict(base='SteelGrayLight', cara='SteelGrayLight', focinho='BirchBark', orbita='LeadGray', olho=0.0285, palpebra='LeadGray', bigode='ClothWhite', nuca='WolfGray', papo='BirchBark', pinta='LeadGray', pintas=330, suave=0.007, fio=0.06, manchas=manchas, malha=3200, rosto=1700))


def filhote():
    def manchas(at, L):
        return [('CharLace', ragged(lambda p: p[:, 1] - 0.33 * L, 5, 0.3 * L, 0.05 * L)), ('SnowMid', ragged(lambda p: 0.1 * L - p[:, 1], 5, 0.3 * L, 0.05 * L))]
    return foca('foca_filhote', 0.52, 0.86, 1.16, dict(base='Snow', cara='CharLace', focinho='Snow', orbita='WinterShade', olho=0.034, palpebra='WinterShade', bigode='LeadGray', nuca='CharLace', papo='Snow', manchas=manchas, pelo=True, malha=2100, rosto=1300, suave=0.02, fio=0.07))


if __name__ == '__main__':
    for name, make in (('adulta', adulta), ('filhote', filhote)):
        if any(a in sys.argv for a in ('adulta', 'filhote')) and name not in sys.argv: continue
        faz(make(), spots=0.5 if name == 'adulta' else 0.34)
