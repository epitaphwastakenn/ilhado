from FAUNA_areia import *

casca, casca2, casca3, quitina, brilho2 = 'CavernRock', 'CavernRockLight', 'CavernRockDark', 'AlienShell', 'AlienShellLight'
raio = 0.172
centro = vec(0, raio, 0.515)
pares = (('F', 0.14, 0.24), ('M', 0.0, 0.01), ('T', -0.15, -0.25))


def elitro(seed):
    e = Massa(0.0078, 0.02)
    e.on('casca', casca)
    c, r = vec(0, 0.265, -0.115), vec(0.24, 0.215, 0.3)
    e.ball(c, r, 'elitroE', 0.02)
    random = sorte.Random(seed)
    for i in range(15):
        a, b = random.uniform(0.25, 1.35), random.uniform(-2.6, -0.5)
        d = vec(math.sin(a) * math.sin(b), math.cos(a), math.sin(a) * math.cos(b))
        e.ball(c + d * r * 0.95, random.uniform(0.035, 0.062), 'elitroE', 0.03)
    e.ball(c, r - 0.042, 'elitroE', 0.01, None, False, True)
    e.box((0.245, 0.3, -0.1), (0.31, 0.5, 0.6), 'elitroE', 0.008, euler(0, 0, 9), 0.01, cut=True)
    e.box((0, 0.0, -0.1), (0.5, 0.185, 0.6), 'elitroE', 0.01, None, 0.01, cut=True)
    e.box((0, 0.3, 0.4), (0.5, 0.5, 0.325), 'elitroE', 0.01, euler(10), 0.01, cut=True)
    shell = brush(c, r)
    e.stain('casca', casca2, ragged(lambda p: p[:, 1] - 0.4, seed, 0.08, 0.025))
    e.stain('casca', casca3, ragged(lambda p: 0.27 - p[:, 1], seed + 1, 0.08, 0.02))
    e.stain('casca', 'MushroomCream', lambda p: -0.012 - shell.distance(p))
    e.stain('casca', 'GeodePurple', lambda p: -0.0275 - shell.distance(p))
    return e.mesh(700, fine=8)


def esculpe(f):
    f.bone('corpo', (0, 0.24, 0))
    f.bone('puxo', (0, 0.24, 0), 'corpo')
    f.bone('bola', centro, 'puxo')
    f.bone('cabeca', (0, 0.235, 0.215), 'corpo')
    f.bone('antenaE', (-0.055, 0.262, 0.29), 'cabeca', True)
    f.bone('elitroE', (-0.11, 0.33, 0.07), 'corpo', True)
    for s, e in lados:
        for leg, z, out in pares:
            f.bone('perna' + leg + e, (s * 0.115, 0.205, z), 'corpo')
            f.bone('canela' + leg + e, (s * 0.24, 0.27, mix((z, 0, 0), (out, 0, 0), 0.5)[0]), 'perna' + leg + e)
            f.bone('pata' + leg + e, (s * 0.325, 0.045, out), 'canela' + leg + e)
            f.leg(leg + e, 'perna' + leg + e, 'canela' + leg + e, 'pata' + leg + e, (s * 0.34, 0, out))
    m = Massa(0.0068, 0.022)
    m.on('pele', quitina)
    m.ball((0, 0.25, -0.11), (0.185, 0.115, 0.23), 'corpo', 0.03)
    m.ball((0, 0.27, 0.125), (0.172, 0.118, 0.1), 'corpo', 0.03)
    m.ball((0, 0.225, 0.245), (0.088, 0.062, 0.075), 'cabeca', 0.015)
    m.ball((0, 0.19, 0.3), (0.1, 0.02, 0.05), 'cabeca', 0.02, euler(18))
    for u in (-1, -0.34, 0.34, 1): m.cone((u * 0.07, 0.185, 0.32), (u * 0.082, 0.172, 0.352 - 0.014 * abs(u)), 0.021, 0.012, 'cabeca', 0.008)
    m.chain([(0, 0.262, 0.265), (0, 0.345, 0.335), (0, 0.44, 0.345), (0, 0.5, 0.315)], [0.036, 0.026, 0.019, 0.012], 'cabeca', 0.03)
    for s in (-1, 1):
        m.cone((0, 0.47, 0.33), (s * 0.05, 0.535, 0.335), 0.015, 0.007, 'cabeca', 0.01)
        m.cone((s * 0.105, 0.35, 0.15), (s * 0.125, 0.415, 0.195), 0.032, 0.01, 'corpo', 0.02)
    for s, e in lados:
        for leg, z, out in pares:
            a, b, c = f.bones['perna' + leg + e][0], f.bones['canela' + leg + e][0], f.bones['pata' + leg + e][0]
            m.cone(a, b, 0.035, 0.032, 'perna' + leg + e, 0.012)
            m.cone(b, c, 0.029, 0.017, 'canela' + leg + e, 0.008)
            for q in (0.35, 0.62): m.cone(mix(b, c, q), mix(b, c, q + 0.14) + vec(s * 0.032, 0, 0), 0.012, 0.0045, 'canela' + leg + e, 0.006)
            m.cone(c, (s * 0.335, 0.013, out + 0.01), 0.0125, 0.0105, 'pata' + leg + e, 0.006)
            for d in (-1, 1): m.cone((s * 0.335, 0.011, out + 0.008), (s * 0.362, 0.006, out + 0.01 + d * 0.022), 0.009, 0.0042, 'pata' + leg + e, 0.005)
    m.box((0, -0.06, 0), (0.6, 0.06, 0.8), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', brilho2, ragged(any_of(inside(brush((0, 0.375, 0.14), (0.13, 0.03, 0.06))), lambda p: p[:, 1] - 0.43, inside(brush((0, 0.285, 0.26), (0.05, 0.015, 0.03)))), 4, 0.05, 0.008))
    body = m.mesh(2300, fine=9)
    olho(body, (0.068, 0.246, 0.285), 0.0215, 'GeodePink', 'cabeca', 48, -14, quitina, 0.22, -6, (0.5, 0.5), gleam=1.5)
    glow = Pile()
    half = elitro(3)
    for e, pile in (('E', half), ('D', None)):
        if pile is None:
            pile = Pile().add(flip(half.points), half.faces[:, ::-1], half.colors, flip(half.normals)[:, ::-1], {'elitroD': np.ones(len(half.points))})
        else: pile = Pile().add(half.points, half.faces, half.colors, half.normals, {'elitroE': np.ones(len(half.points))})
        body.join(pile)
    random = sorte.Random(9)
    tones = ('GeodePink', 'LumeViolet', 'GeodePurple')
    for i in range(17):
        t = i / 16
        x = (0, -0.045, 0.045)[i % 3]
        z = 0.035 - 0.33 * t
        tall = (0.255 if i % 3 == 0 else 0.185) * (0.72 + 0.5 * math.sin(math.pi * min(1, t * 1.05 + 0.08))) * random.uniform(0.85, 1.08)
        base = vec(x, 0.325 - 0.09 * max(0, t - 0.5), z)
        glow.crystal(base, base + unit(vec(x * 7 + random.uniform(-0.1, 0.1), 1, 0.35 - 1.0 * t)) * tall, 0.036 if i % 3 == 0 else 0.028, tones[i % 3], 'corpo', 6, 0.66, random.uniform(0, 1))
    for s, e in lados:
        a = vec(s * 0.055, 0.265, 0.29)
        line = [a, a + (s * 0.045, 0.04, 0.02), a + (s * 0.09, 0.05, 0.05), a + (s * 0.12, 0.035, 0.085)]
        body.tube(line, [0.0085, 0.0062, 0.0055, 0.006], brilho2, 'antena' + e, 6)
        for k in range(3): glow.sphere(line[-1] + (s * (0.004 + 0.012 * k), 0.008 - 0.008 * k, 0.014), (0.006, 0.011, 0.023), 'LumeCyan', 'antena' + e, euler(14, s * (10 + 22 * k), 0), 5, 7)
    for s in (-1, 1):
        for i in range(3): glow.sphere(onto(m, (0, 0.27, 0.125), (s, 0.15 + 0.5 * i, 0.35), 0.0, 0.3)[0], 0.0085, 'LumeCyan', 'corpo', None, 4, 7)
    ball = Pile().rock(centro, raio * 1.02, 11, 'bola', (casca2, casca, casca3), 46)
    for i in range(11):
        y = 1 - 2 * (i + 0.5) / 11
        r, a = math.sqrt(1 - y * y), 2.4 * i
        d = vec(math.cos(a) * r, y, math.sin(a) * r)
        glow.crystal(centro + d * raio * 0.8, centro + d * raio * 1.035, 0.034 if i % 2 else 0.026, tones[i % 3], 'bola', 5, 0.7, i * 0.3)
    body.join(ball)
    for s, e in lados:
        for i, (x, y, z, tall) in enumerate(((0.17, 0.4, -0.06, 0.12), (0.2, 0.36, -0.16, 0.1), (0.15, 0.4, -0.24, 0.11), (0.225, 0.33, -0.08, 0.075))):
            base = vec(s * x, y, z) * (0.93, 0.95, 1)
            way = unit((base - vec(0, 0.24, -0.11)) * (1.1, 1, 0.9))
            glow.crystal(base, base + way * tall, 0.024, tones[i % 3], 'elitro' + e, 6, 0.66, i * 0.4)
    f.part('Brilho', glow)
    f.part('Corpo', body)

    def baixa(p):
        q = np.array(p, float)
        keep = np.linalg.norm(q - centro, axis=1) < raio * 1.06
        y = np.where(q[:, 1] < 0.2, q[:, 1] * 0.75, q[:, 1] - 0.05)
        q[:, 1] = np.where(keep, q[:, 1], y)
        return q

    f.warp(baixa)


def empurra(f, pose, spin=0.0, place=None):
    place = centro if place is None else vec(*place)
    frames = f.frames(pose)[0]
    turn, origin = frames['corpo']
    way = arc(centro - f.bones['corpo'][0], place - origin)
    pose.turns['puxo'] = eixos(turn.T @ way)
    pose.turns['bola'] = eixos(way.T @ euler(spin, 0, 0))
    return pose


def movimentos(f):
    def parado(t):
        b, s = onda(t, 2), onda(t)
        pose = Pose((0, 0.005 * b, 0), dict(corpo=(0.8 * b, 0, 1.0 * s), cabeca=(4 * b, 9 * s, 0), antenaE=(8 * onda(t, 3), 10 * onda(t, 2, 0.1), 12 * onda(t, 3, 0.2)), antenaD=(8 * onda(t, 3, 0.4), -10 * onda(t, 2, 0.5), -12 * onda(t, 3, 0.6)), elitroE=(0, 0, -2 - 2 * b), elitroD=(0, 0, 2 + 2 * b)))
        return empurra(f, pose)

    ciclo(f, 'parado', 3.6, 36, parado)
    around = math.tau * raio
    phases = dict(FE=0.0, MD=0.03, TE=0.06, FD=0.5, ME=0.53, TD=0.56)
    for name, speed, legs, count, lift, duty in (('andar', 0.7, 4, 60, 0.05, 0.6), ('correr', 2.4, 3, 36, 0.07, 0.42)):
        stride, poses = around / legs, []
        for i in range(count):
            t = i / count
            u = t * legs
            pose = Pose((0.008 * onda(u), 0.004 * onda(u, 2), 0), dict(corpo=(3 + 1.5 * onda(u, 2), 3 * onda(u), 2.5 * onda(u, 1, 0.1)), cabeca=(4 + 5 * onda(u, 2, 0.1), 0, 0), antenaE=(-10 + 8 * onda(u, 2), 0, 6 * onda(u)), antenaD=(-10 + 8 * onda(u, 2), 0, 6 * onda(u)), elitroE=(0, 0, -3 - 2 * onda(u, 2)), elitroD=(0, 0, 3 + 2 * onda(u, 2))))
            for leg, start in phases.items():
                shift, roll = passo((u - start) % 1.0, duty, stride, lift, 24)
                pose.feet[leg], pose.pitch[leg] = shift, roll
            poses.append(empurra(f, pose, 360 * t))
        f.clip(name, around / speed, poses, True, around)

    def comer(t):
        b = onda(t, 4)
        return empurra(f, Pose((0, -0.012, 0.012), dict(corpo=(7 + b, 0, 0), cabeca=(4 + 8 * b, 7 * onda(t, 2), 0), antenaE=(14 * b, 0, 8 * b), antenaD=(14 * b, 0, -8 * b))), 5 * onda(t, 2))

    ciclo(f, 'comer', 2.2, 32, comer)

    def dorme(t):
        b = onda(t, 2)
        pose = Pose((0, -0.085 + 0.003 * b, 0), dict(corpo=(2, 0, 0), cabeca=(16 + b, 0, 0), antenaE=(30, 0, 26), antenaD=(30, 0, -26), elitroE=(0, 0, 3 - b), elitroD=(0, 0, -3 + b)))
        for s, e in lados:
            for leg, z, out in pares: pose.feet[leg + e] = vec(-s * 0.035, 0, -out * 0.18)
        return empurra(f, pose)

    ciclo(f, 'descansar', 4.4, 30, dorme)
    solto = parado(0)
    abre = empurra(f, Pose((0, 0.045, -0.01), dict(corpo=(-9, 0, 0), cabeca=(-10, 0, 0), antenaE=(-18, 0, -10), antenaD=(-18, 0, 10), elitroE=(-14, -22, 44), elitroD=(-14, 22, -44))))
    abre.turns.update(elitroE=(-10, 16, 40), elitroD=(-10, -16, -40))
    vibra = soma(abre, elitroE=(0, 0, 7), elitroD=(0, 0, -7))
    f.clip('brilhar', 2.8, keyed([(0, solto), (0.5, abre, quick), (0.7, vibra), (0.9, abre), (1.1, vibra), (1.3, abre), (1.5, vibra), (1.9, abre), (2.4, solto), (2.8, solto)], 2.8, 56))
    bambo = empurra(f, Pose((0, -0.03, 0), dict(corpo=(-4, 0, 16), cabeca=(10, 0, 0))))
    lie = {}
    for s, e in lados:
        for leg, z, out in pares: lie.update({'perna' + leg + e: vec(0, 0, s * 46), 'canela' + leg + e: vec(0, 0, -s * 62), 'pata' + leg + e: vec(0, 0, -s * 30)})
    fim_ = Pose((0, 0, 0), {**lie, 'cabeca': vec(-14, 0, 0), 'antenaE': vec(20, 0, 20), 'antenaD': vec(20, 0, -20), 'elitroE': vec(0, 0, 8), 'elitroD': vec(0, 0, -8)}, None, (0, 0, 156), limp=1.0)
    low = min(p.points[:, 1].min() for l, p in Lado(f, fim_))
    fim_.move = vec(-0.02, -low - 0.02, -0.06) - vec(0, 0, 0)
    empurra(f, fim_, 60, (0.1, raio, 0.56))
    meio = Pose((0.1, 0.2, -0.03), {**fim_.turns}, None, (0, 0, 80), limp=0.6)
    empurra(f, meio, 30, (0.05, raio, 0.54))
    frames = keyed([(0, solto), (0.22, bambo, quick), (0.5, meio), (0.8, fim_, heavy), (1.4, fim_)], 1.4, 36)
    for i, pose in enumerate(frames):
        t = min(1, max(0, (1.4 * i / 35 - 0.2) / 0.9))
        empurra(f, pose, 60 * ease(t), centro + vec(0.1, 0, 0.045) * ease(t))
    f.clip('morrer', 1.4, frames)


def Lado(f, pose):
    out = []
    for (label, pile, bone), (_, shown) in zip(f.parts, f.posed(pose)):
        keep = pile.skins.get('bola', np.zeros(len(pile.points))) < 0.5
        copy = Pile()
        copy.points = shown.points[keep]
        out.append((label, copy))
    return out


if __name__ == '__main__':
    f = bicho('besouro_geodo', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='rocha', macio=0.008, fio=150, forca=0.3), head=((0, 0.3, 0.27), 0.25), mostra=(('brilhar', 0.4), ('andar', 0.2)))
