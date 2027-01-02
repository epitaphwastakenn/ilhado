from FAUNA_kit import *

f = Bicho('tatu', 768)
for name, spot, parent in (('corpo', (0, 0.15, 0), None), ('faixaT', (0, 0.158, -0.024), 'corpo'), ('faixaT2', (0, 0.158, -0.073), 'faixaT'), ('quadril', (0, 0.158, -0.121), 'faixaT2'), ('faixaF', (0, 0.158, 0.024), 'corpo'), ('faixaF2', (0, 0.158, 0.073), 'faixaF'), ('peito', (0, 0.158, 0.121), 'faixaF2'), ('pescoco', (0, 0.125, 0.165), 'peito'), ('cabeca', (0, 0.135, 0.205), 'pescoco'), ('mandibula', (0, 0.108, 0.225), 'cabeca')): f.bone(name, spot, parent)
spine = ['quadril', 'faixaT2', 'faixaT', 'corpo', 'faixaF', 'faixaF2', 'peito']


def dobra(pile):
    trunk = sum((pile.skins.pop(b) for b in spine if b in pile.skins), np.zeros(len(pile.points)))
    u = np.clip((pile.points[:, 2] + 0.147) / 0.049, 0, 6)
    for i, b in enumerate(spine): pile.skins[b] = np.maximum(0, 1 - np.abs(u - i)) * trunk
    return pile


f.bone('orelhaE', (-0.028, 0.168, 0.205), 'cabeca', True)
for i, spot in enumerate([(0, 0.1, -0.19), (0, 0.07, -0.245), (0, 0.045, -0.3)]): f.bone('cauda%d' % (i + 1), spot, 'cauda%d' % i if i else 'quadril')
for tag, x, top, mid, low, sole, parent in (('F', 0.062, (0.105, 0.1), (0.06, 0.085), (0.028, 0.1), 0.115, 'peito'), ('T', 0.066, (0.105, -0.105), (0.062, -0.085), (0.03, -0.115), -0.095, 'quadril')):
    f.bone('perna%sE' % tag, (-x, *top), parent, True)
    f.bone('canela%sE' % tag, (-x - 0.006, *mid), 'perna%sE' % tag, True)
    f.bone('pata%sE' % tag, (-x - 0.006, *low), 'canela%sE' % tag, True)
    for s, e in lados: f.leg(tag + e, 'perna%s%s' % (tag, e), 'canela%s%s' % (tag, e), 'pata%s%s' % (tag, e), (s * (x + 0.006), 0, sole))
shell, rim_, bone_, meat = (150, 116, 78), (74, 52, 36), (214, 182, 132), (206, 158, 128)
head = (0, 0.13, 0.25)
zoom = [(head, 0.9, 0.09)]


def make(f):
    m = f.massa(0.0042, 0.017)
    m.ball((0, 0.118, 0.085), (0.078, 0.062, 0.09), 'peito', 0.03)
    m.ball((0, 0.116, 0.0), (0.082, 0.064, 0.08), 'corpo', 0.03)
    m.ball((0, 0.118, -0.09), (0.084, 0.064, 0.09), 'quadril', 0.03)
    m.cone((0, 0.125, 0.15), (0, 0.135, 0.205), 0.042, 0.03, 'pescoco', 0.02)
    for leg, x, z0, z1, z2 in (('F', 0.062, 0.1, 0.085, 0.1), ('T', 0.066, -0.105, -0.085, -0.115)):
        m.cone((x, 0.105, z0), (x + 0.006, 0.06, z1), 0.034, 0.024, 'perna%sD' % leg, 0.02, True)
        m.cone((x + 0.006, 0.06, z1), (x + 0.006, 0.026, z2), 0.022, 0.018, 'canela%sD' % leg, 0.012, True)
        m.cone((x + 0.006, 0.022, z2), (x + 0.006, 0.013, z2 + 0.02), 0.018, 0.015, 'pata%sD' % leg, 0.01, True)
    c = 'cabeca'
    m.ball((0, 0.138, 0.222), (0.034, 0.032, 0.04), c, 0.015)
    m.cone((0, 0.134, 0.24), (0, 0.117, 0.33), 0.026, 0.0115, c, 0.02)
    m.ball((0, 0.116, 0.336), (0.0125, 0.0105, 0.009), c, 0.005)
    m.ball((0.027, 0.139, 0.244), (0.0085, 0.0085, 0.0095), c, 0.005, None, True, True)
    m.cone((0.022, 0.16, 0.205), (0.032, 0.203, 0.192), 0.0125, 0.0115, 'orelhaD', 0.006, True)
    m.ball((0.034, 0.192, 0.207), (0.0085, 0.022, 0.0085), 'orelhaD', 0.004, None, True, True)
    m.chain([(0, 0.105, -0.17), (0, 0.072, -0.24), (0, 0.046, -0.3), (0, 0.034, -0.37)], [0.031, 0.022, 0.015, 0.006], ['cauda1', 'cauda2', 'cauda3'], 0.02)
    body = dobra(f.malha(m, 2700, zoom))
    scales = semeia(body, lambda p, n: np.full(len(p), 0.0085), 3, None, 16000)[0]

    def tone(p, n):
        x, y, z = p.T
        out = flat(p, meat)
        who, edge = celulas(p, scales)
        wave = np.random.default_rng(3).random(len(scales))[who]
        plated = np.clip((z > 0.195) * ramp(0.1, 0.3, n[:, 1]) * ramp(0.305, 0.29, z) + ramp(-0.16, -0.18, z) + ramp(0.07, 0.05, y) * (np.abs(x) > 0.03) * (n[:, 2] > -0.6), 0, 1)
        out = tinge(out, shell, plated)
        out = tinge(out, rim_, ramp(0.0026, 0.001, edge) * plated * 0.8) * (0.86 + 0.28 * wave)[:, None]
        out = tinge(out, rim_, line(np.sin((z + 0.02) * 190), 0.25) * (z < -0.19) * 0.8)
        belly = ramp(0.075, 0.06, y) * (np.abs(x) < 0.06) * (z < 0.2)
        out = tinge(out, (226, 186, 152), belly * 0.7)
        out = tinge(out, (186, 120, 106), ramp(0.318, 0.33, z))
        out = tinge(out, (46, 24, 22), ramp(0.0032, 0.002, np.hypot(np.abs(x) - 0.0045, y - 0.117)) * (z > 0.335))
        out = tinge(out, (38, 26, 22), ramp(0.0105, 0.0085, np.linalg.norm(np.stack([(np.abs(x) - 0.03) * 0.5, y - 0.139, z - 0.246], axis=1), axis=1)))
        ear = (y > 0.168) * (z < 0.215)
        out = tinge(out, (204, 140, 118), ear * ramp(0.1, 0.4, n[:, 2]))
        out = tinge(out, (94, 50, 46), line(y - 0.1115 + (z - 0.33) * -0.02, 0.0013) * (z > 0.27))
        return out * (0.9 + 0.2 * grain(p, 260, 4))[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    s = f.massa(0.0042, 0.019)
    s.ball((0, 0.118, 0.1), (0.106, 0.12, 0.155), 'peito', 0.02)
    s.ball((0, 0.114, -0.1), (0.108, 0.126, 0.155), 'quadril', 0.02)
    for i, (z, bone) in enumerate(((-0.05, 'faixaT'), (-0.028, 'faixaT'), (-0.006, 'corpo'), (0.016, 'corpo'), (0.038, 'faixaF'), (0.06, 'faixaF'))): s.ball((0, 0.115, z), (0.106, 0.124, 0.03), bone, 0.006)
    s.box((0, 0.0, 0), (0.2, 0.082, 0.4), 'corpo', 0.01, None, 0.01, cut=True)
    s.ball((0, 0.075, 0.0), (0.088, 0.08, 0.3), 'corpo', 0.01, cut=True)
    for end in (-1, 1): s.box((0, 0.1, end * 0.27), (0.2, 0.3, 0.1), 'corpo', 0.055, None, 0.01, cut=True)
    plate = dobra(f.malha(s, 2700))
    hexes = semeia(plate, lambda p, n: np.full(len(p), 0.0125), 9, None, 16000)[0]

    def armor(p, n):
        x, y, z = p.T
        who, edge = celulas(p, hexes)
        wave = np.random.default_rng(5).random(len(hexes))[who]
        dome = np.abs(z - 0.003) > 0.066
        angle = np.arctan2(x, y - 0.08)
        out = flat(p, shell) * (0.84 + 0.34 * wave)[:, None]
        out = np.where(dome[:, None], tinge(tinge(out, bone_, ramp(0.0035, 0.007, edge) * 0.35), rim_, ramp(0.0026, 0.0008, edge) * 0.85), out)
        u = (z + 0.061) / 0.022
        seam = np.abs(u - np.round(u)) * 0.022
        cols = np.abs(np.sin(angle * 17 + np.round(u - 0.5) * 1.57))
        band = tinge(flat(p, shell), bone_, ramp(0.003, 0.009, seam) * 0.45)
        band = tinge(band, rim_, np.maximum(ramp(0.0045, 0.002, seam), ramp(0.3, 0.12, cols) * 0.6))
        out = np.where(dome[:, None], out, band)
        out = tinge(out, bone_, ramp(0.097, 0.088, y) * ramp(-0.2, 0.2, n[:, 1] + 0.4) * 0.75)
        out = tinge(out, (96, 66, 50), ramp(-0.15, -0.5, np.sum(n * unit(np.stack([x, y - 0.07, 0 * x], axis=1)), axis=1)))
        return out * (0.88 + 0.24 * grain(p, 200, 4))[:, None]
    f.layer(plate, armor)
    extra = Pile()
    extra.sphere((0, 0.108, 0.285), (0.011, 0.0062, 0.042), 'White', 'mandibula', euler(8), 5, 8)
    for s_ in (-1, 1):
        for leg, x, z in (('pataF', 0.068, 0.122), ('pataT', 0.072, -0.093)):
            for k in range(3): extra.spike((s_ * (x + (k - 1) * 0.011), 0.013, z + 0.004), (s_ * (x + (k - 1) * 0.014), 0.003, z + (0.032 if leg == 'pataF' else 0.02)), 0.0052, 'White', leg + ('D' if s_ > 0 else 'E'), 5, (0, 0.003, 0), steps=2)
    f.layer(extra, lambda p, n: np.where((p[:, 1] > 0.05)[:, None], flat(p, (196, 142, 118)), flat(p, (226, 204, 158))), 1.4, 0.4)
    f.olho((0.0262, 0.139, 0.2455), 0.0078, (1, 0.15, 0.55), ((60, 36, 24), (28, 18, 14)), 0.5, (30, 20, 16), (176, 130, 104), open_=112, share=0.9, shine=0.3)


f.esculpe(make)


def parado(t):
    b, sniff = onda(t, 2), onda(t, 14) * (t < 0.35 or 0.55 < t < 0.8)
    s = onda(t)
    up = 1 if 0.5 < t < 0.85 else 0
    lift = ease(min(1, max(0, (t - 0.45) / 0.08))) - ease(min(1, max(0, (t - 0.85) / 0.08)))
    return Pose((0, -0.002 + 0.0015 * b, 0), dict(corpo=(-4 * lift, 0, 0), peito=(-5 * lift, 0, 0), pescoco=(8 - 16 * lift + 1.5 * sniff, 14 * s, 0), cabeca=(6 - 10 * lift + 2.5 * sniff, 10 * s, 0), orelhaE=(0, 18 * max(0, onda(t, 3)), 0), orelhaD=(0, -18 * max(0, onda(t, 4)), 0), cauda1=(0, 5 * s, 0), cauda2=(0, 8 * s, 0), cauda3=(0, 10 * s, 0), **piscada(f, t, (0.2, 0.7), 0.03)))


f.clip('parado', 4.0, [parado(i / 56) for i in range(56)], True)
andadura(f, 0.8, 3.4, 0.2, 0.52, dict(pescoco=(10, 0, 0), cabeca=(6, 0, 0)), sway=3, drop=0.004, bob=0.004, tail=8, nod=4, gallop=9, spring=0.014, high=0.03, lift=0.018, rush_duty=0.34, tails=3, fold=30, perk=10)


def comer(t):
    dig, s = onda(t, 7), onda(t)
    return Pose((0, -0.014, 0), dict(corpo=(7, 0, 0), peito=(6, 3 * dig, 0), pescoco=(22 + 2 * dig, 8 * s, 0), cabeca=(12 + 3 * onda(t, 7, 0.2), 6 * s, 0), mandibula=(3 + 3 * dig, 0, 0), cauda1=(8, 6 * dig, 0), **piscada(f, t, (0.5,), 0.04, 0.3)), dict(FE=(0, 0.014 * max(0, dig), 0.03 * dig + 0.012), FD=(0, 0.014 * max(0, -dig), -0.03 * dig + 0.012)))


f.clip('comer', 2.0, f.deita([comer(i / 56) for i in range(56)]), True)


def descansar(t):
    b = onda(t, 2)
    return Pose((0, -0.05 + 0.002 * b, 0), dict(pescoco=(22, 0, 0), cabeca=(4 + b, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30 + 20 * max(0, onda(t, 4)) * (t > 0.7), 0, 0), cauda1=(18, 20, 0), cauda2=(14, 26, 0), cauda3=(10, 30, 0), **f.pisca(0.95)), **esfinge(0.03, 0.02, -30, 0.006))


f.clip('descansar', 5.0, f.deita([descansar(i / 40) for i in range(40)]), True)
bend = 60.5
tight = {**{b: (bend, 0, 0) for b in ('faixaF', 'faixaF2', 'peito')}, **{b: (-bend, 0, 0) for b in ('faixaT', 'faixaT2', 'quadril')}, 'orelhaE': (-70, 0, 0), 'orelhaD': (-70, 0, 0), **f.pisca(1)}
cloud = np.concatenate([q['points'] for q in f.paper.parts])
skins = {b: np.concatenate([q['skins'].get(b, np.zeros(len(q['points']))) for q in f.paper.parts]) for b in f.bones}


def centro(turns):
    frames = f.frames(Pose((0, 0, 0), turns, limp=1.0))[0]
    return np.mean([frames[b][1] + frames[b][0] @ vec(0, 0, 0) for b in ('faixaF', 'faixaT', 'faixaF2', 'faixaT2', 'peito', 'quadril')], axis=0)


middle = centro(tight)


def guarda_dentro(names, seed, mirror=False, tries=500):
    global tight
    random = np.random.default_rng(seed)
    every = names + [other(n) for n in names] if mirror else names
    mine = sum(skins[b] for b in every) > 0.6
    spots = cloud[mine][::3]
    table = {b: skins[b][mine][::3] for b in f.bones}

    def cost(values):
        turns = dict(tight)
        for n, v in zip(names, values):
            turns[n] = (v, 0, 0)
            if mirror: turns[other(n)] = (v, 0, 0)
        frames = f.frames(Pose((0, 0, 0), turns, limp=1.0))[0]
        p = sum(w[:, None] * ((spots - f.bones[b][0]) @ frames[b][0].T + frames[b][1]) for b, w in table.items() if w.any())
        return np.hypot(p[:, 1] - middle[1], p[:, 2] - middle[2]).max(), turns
    best, state = (9, None), None
    for i in range(tries):
        wide = 190 if i < tries * 0.5 else 190 * (1 - i / tries) + 4
        values = random.uniform(-170, 170, len(names)) if state is None or i < tries * 0.5 else state + random.normal(0, wide * 0.3, len(names))
        now = cost(values)
        if now[0] < best[0]: best, state = now, values
    tight = best[1]
    print('GUARDA', names, 'raio', round(float(best[0]), 3))


guarda_dentro(['pescoco', 'cabeca'], 1)
guarda_dentro(['cauda1', 'cauda2', 'cauda3'], 2)
guarda_dentro(['pernaFE', 'canelaFE', 'pataFE'], 3, True)
guarda_dentro(['pernaTE', 'canelaTE', 'pataTE'], 4, True)


def bola(t):
    b = onda(t, 3)
    peek = max(0, 1 - abs(t - 0.66) / 0.14) ** 0.7 if abs(t - 0.66) < 0.14 else 0
    wob = 7 * math.sin(math.tau * t * 5) * max(0, 1 - t / 0.35)
    mine = {**tight, 'faixaF': (bend + 0.4 * b, 0, 0), **f.pisca(1 - peek)}
    for name, value, yaw in (('faixaF2', 36, 0), ('peito', 22, 0), ('pescoco', 4, 0), ('cabeca', -8, 9 * onda(t, 6))): mine[name] = tuple(vec(*mine[name]) * (1 - peek) + vec(value, yaw, 0) * peek)
    return f.chao(Pose((0, 0, 0), mine, None, (wob - 80, 0, wob * 0.5), limp=1.0))


f.clip('bola', 5.0, [bola(i / 70) for i in range(70)], True)
ball = np.concatenate([q[0] for q in f.monta(Pose((0, 0, 0), tight, limp=1.0))])
size = (np.ptp(ball[:, 1]) + np.ptp(ball[:, 2])) / 4
print('BOLA raio', round(float(size), 3), 'medida', np.ptp(ball, axis=0).round(3))
f.clip('rola', math.tau * size / 2.6, [f.chao(Pose((0, 0, 0), tight, None, (360 * i / 30, 0, 0), limp=1.0)) for i in range(30)], True, math.tau * size)
solto = Pose((0, -0.002, 0))
pulo = Pose((0, 0.16, 0), dict(corpo=(-6, 0, 0), peito=(-10, 0, 0), pescoco=(-14, 0, 0), orelhaE=(20, 0, 0), orelhaD=(20, 0, 0), pernaFE=(-40, 0, -12), pernaFD=(-40, 0, 12), pernaTE=(40, 0, -12), pernaTD=(40, 0, 12), cauda1=(30, 0, 0)), limp=1.0)
f.clip('susto', 0.62, keyed([(0, solto), (0.08, Pose((0, -0.03, 0))), (0.24, pulo, quick), (0.3, pulo), (0.44, Pose((0, -0.025, 0)), heavy), (0.62, solto)], 0.62, 20))
barriga = dict(pescoco=(-16, 10, 0), cabeca=(-10, 0, 8), mandibula=(14, 0, 0), pernaFE=(20, 0, 20), pernaFD=(26, 0, -20), canelaFE=(-60, 0, 0), canelaFD=(-50, 0, 0), pernaTE=(-20, 0, 20), pernaTD=(-28, 0, -20), canelaTE=(50, 0, 0), canelaTD=(60, 0, 0), cauda1=(-10, 20, 0), **f.pisca(1))
costas = lambda roll: f.chao(Pose((0, 0.1, 0), barriga, None, (0, 0, roll), limp=1.0), 0.004)
f.clip('morrer', 1.5, keyed([(0, solto), (0.2, Pose((0, -0.03, 0), dict(pescoco=(20, 0, 0)))), (0.55, costas(172), heavy), (0.72, costas(196)), (0.9, costas(168)), (1.08, costas(184)), (1.25, costas(178)), (1.5, costas(178))], 1.5, 40))

if __name__ == '__main__': f.fim(head, 0.12)
