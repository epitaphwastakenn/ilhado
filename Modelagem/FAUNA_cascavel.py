from FAUNA_areia import *

pelo, losango, borda, claro = 'KhakiLight', 'CharFurDark', 'RootDark', 'CharFur'
passo_, meio = 0.08, 7
frente = ['corpo'] + ['f%d' % i for i in range(1, 6)] + ['pescoco']
atras = ['t%d' % i for i in range(1, 8)]
grosso = ([-0.66, -0.56, -0.48, -0.34, -0.15, 0.2, 0.4, 0.5, 0.56], [0.009, 0.013, 0.018, 0.027, 0.034, 0.034, 0.027, 0.019, 0.017])


def esculpe(f):
    f.bone('corpo', (0, 0.034, 0))
    alto = lambda z: float(np.interp(z, *grosso))
    for i, n in enumerate(frente[1:]): f.bone(n, (0, alto(passo_ * (i + 1)), passo_ * (i + 1)), frente[i])
    f.bone('cabeca', (0, 0.026, 0.56), 'pescoco')
    f.bone('mandibula', (0, 0.03, 0.582), 'cabeca')
    f.bone('lingua', (0, 0.032, 0.648), 'cabeca')
    for i, n in enumerate(atras): f.bone(n, (0, alto(-passo_ * i), -passo_ * i), 'corpo' if i == 0 else atras[i - 1])
    f.bone('chocalho', (0, 0.0135, -0.56), 't7')
    m = Massa(0.0042, 0.016)
    m.on('pele', pelo)
    R = lambda z: float(np.interp(z, *grosso))
    for names, way in ((frente, 1), (atras, -1)):
        for i, n in enumerate(names):
            for q in range(2):
                a, b = way * passo_ * (i + q / 2), way * passo_ * (i + (q + 1) / 2)
                m.cone((0, R(a), a), (0, R(b), b), R(a), R(b), n, 0.006)
    m.ball((0, 0.031, 0.6), (0.027, 0.0165, 0.032), 'cabeca', 0.014)
    m.ball((0.0195, 0.03, 0.59), (0.0165, 0.0145, 0.024), 'cabeca', 0.01, None, True)
    m.cone((0, 0.033, 0.61), (0, 0.03, 0.645), 0.0185, 0.0115, 'cabeca', 0.012)
    m.cone((0.011, 0.046, 0.628), (0.023, 0.0455, 0.607), 0.005, 0.0055, 'cabeca', 0.006, True)
    m.box((0, 0.006, 0.625), (0.05, 0.0145, 0.05), 'cabeca', 0.003, None, 0.002, cut=True)
    m.ball((0.0145, 0.032, 0.647), (0.0022, 0.0022, 0.005), 'cabeca', 0.002, None, True, True)
    period = 0.085

    def rombo(grow):
        def field(p):
            z = p[:, 2]
            r = np.interp(z, *grosso)
            u = np.abs(((z / period) % 1) - 0.5) * period
            a = np.abs(np.arctan2(p[:, 0], p[:, 1] - r)) * r
            return np.minimum((0.036 + grow) * (r / 0.034) - u - a * 0.8, np.minimum(0.52 - z, z + 0.46))
        return field

    m.stain('pele', claro, lambda p: np.interp(p[:, 2], *grosso) * 0.55 - p[:, 1])
    m.stain('pele', borda, rombo(0.0065))
    m.stain('pele', losango, rombo(0.0))
    m.stain('pele', borda, both_of(lambda p: -0.46 - p[:, 2], lambda p: 0.006 - np.abs(((p[:, 2] / 0.026) % 1) - 0.5) * 0.026 + 0.0))
    m.stain('pele', borda, inside(*pair(stroke((0.024, 0.037, 0.617), (0.034, 0.026, 0.58), 0.0055, 0.007))))
    m.stain('pele', losango, inside(brush((0, 0.05, 0.59), (0.012, 0.012, 0.026))))
    m.stain('pele', 'CharMouth', both_of(lambda p: 0.0225 - p[:, 1], lambda p: p[:, 2] - 0.586, lambda p: 0.6435 - p[:, 2]))
    body = m.mesh(2500, fine=8)
    j = Massa(0.003, 0.01)
    j.on('pele', claro)
    j.ball((0, 0.0165, 0.595), (0.027, 0.0095, 0.03), 'mandibula', 0.01)
    j.cone((0, 0.0165, 0.6), (0, 0.0165, 0.638), 0.0165, 0.0095, 'mandibula', 0.012)
    j.box((0, 0.034, 0.61), (0.05, 0.014, 0.06), 'mandibula', 0.003, None, 0.002, cut=True)
    j.stain('pele', 'CharMouth', lambda p: p[:, 1] - 0.0192)
    body.join(j.mesh(260, fine=8))
    for s in (-1, 1): body.spike((s * 0.0105, 0.024, 0.638), (s * 0.011, 0.011, 0.632), 0.0022, 'CharTeeth', 'cabeca', 5, (0, 0, 0.0015), steps=2)
    olho(body, (0.0205, 0.041, 0.6185), 0.0062, 'Gold', 'cabeca', 62, -6, losango, 0.3, 14, (0.17, 0.62), gleam=1.5)
    body.tube([(0, 0.0315, 0.612), (0, 0.032, 0.64), (0, 0.032, 0.668)], [0.0018, 0.0018, 0.0016], 'NadirRedDark', 'lingua', 4)
    for s in (-1, 1): body.spike((0, 0.032, 0.667), (s * 0.0075, 0.034, 0.684), 0.0015, 'NadirRedDark', 'lingua', 4, steps=1)
    for i in range(7):
        t = i / 6
        body.sphere((0, 0.0135 + 0.006 * t, -0.566 - 0.0125 * i), (0.0125 - 0.0055 * t, 0.0155 - 0.006 * t, 0.0088), 'OldBone' if i % 2 == 0 else 'HayDark', 'chocalho', None, 6, 8)
    f.part('Corpo', body)


def segue(f, curve, up=(0, 1, 0), nod=0.0):
    abs_ = {}
    turns = {}
    root_ = vec(*curve(0.0))
    for names, way in ((frente + ['cabeca'], 1), (atras + ['chocalho'], -1)):
        for i, n in enumerate(names):
            a, b = vec(*curve(way * passo_ * i)), vec(*curve(way * passo_ * (i + 1)))
            abs_[n] = facing((b - a) * way, up)
    if nod is not None: abs_['cabeca'] = facing(unit(vec(*(abs_['cabeca'] @ vec(0, 0, 1))) * (1, 0, 1) + vec(0, nod, 0)), up)
    for n in abs_:
        parent = f.bones[n][1]
        turns[n] = eixos(abs_[n] if parent is None else abs_[parent].T @ abs_[n])
    return Pose(root_ - f.bones['corpo'][0], turns)


def onda_chao(wave, angle, shift, lift=0.0, start=0.3, high=0.034):
    u = np.linspace(-3 * wave - 1, 3 * wave + 1, 1600)
    a = np.radians(angle) * np.sin(math.tau * u / wave)
    step = u[1] - u[0]
    x, z = np.cumsum(np.sin(a)) * step, np.cumsum(np.cos(a)) * step
    x, z = x - np.interp(0, u, x), z - np.interp(0, u, z)
    stride = float(np.interp(wave, u, z))

    def curve(s):
        v = s + shift * wave
        rise = ease(min(1.0, max(0.0, (s - start) / (0.56 - start)))) * lift
        return vec(float(np.interp(v, u, x)), high + rise, float(np.interp(v, u, z)) - shift * stride)
    return curve, stride


def rolo(turns, head, ahead=(0, 0, 1), rattle=0.1, inner=0.05, gap=0.062):
    points = [vec(0.0, 0.05 + rattle, 0.0), vec(0.0, 0.05 + rattle * 0.5, 0.0), vec(0.012, 0.05, 0.0), vec(inner * 0.7, 0.036, 0.012)]
    last = None
    for a in np.linspace(0.5, turns * math.tau, int(26 * turns)):
        r = inner + gap * a / math.tau
        points.append(vec(math.cos(a) * r, 0.034, math.sin(a) * r))
    a0, a1, way = points[-1], vec(*head), unit(vec(*ahead))
    out = unit(points[-1] - points[-2])
    size = np.linalg.norm(a1 - a0)
    for t in np.linspace(0.08, 1, 14):
        p0, p1, p2, p3 = a0, a0 + out * size * 0.5 + vec(0, 0.02, 0), a1 - way * size * 0.55, a1
        points.append(p0 * (1 - t) ** 3 + p1 * 3 * t * (1 - t) ** 2 + p2 * 3 * t * t * (1 - t) + p3 * t ** 3)
    points = np.array(points)
    far = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(points, axis=0), axis=1))])
    far = far - far[-1] + 0.64
    begin = unit(points[0] - points[1])

    def curve(s):
        if s < far[0]: return points[0] + begin * (far[0] - s)
        if s > far[-1]: return points[-1] + way * (s - far[-1])
        return vec(*[float(np.interp(s, far, points[:, k])) for k in range(3)])
    print('ROLO', round(far[0], 3))
    return curve


def movimentos(f):
    tongue = lambda t, n=3: 168 - 160 * min(1, max(0, onda(t, n)) ** 3 * 1.8) * (1 if onda(t, 1, 0.1) > -0.3 else 0)
    guardada = (168, 0, 0)

    def solta(t):
        curve, _ = onda_chao(0.5, 42, 0.0, 0.055 + 0.006 * onda(t), 0.36)
        pose = segue(f, curve)
        pose.turns['cabeca'] = pose.turns['cabeca'] + vec(0, 16 * onda(t), 0)
        pose.turns['lingua'] = (tongue(t), 0, 0)
        pose.turns['chocalho'] = vec(0, 5 * onda(t, 2), 0)
        return pose

    ciclo(f, 'parado', 3.4, 40, solta)
    for name, wave, angle, speed, count in (('andar', 0.46, 52, 0.6, 32), ('correr', 0.72, 42, 2.4, 24)):
        poses = []
        for i in range(count):
            t = i / count
            curve, stride = onda_chao(wave, angle, t, 0.022, 0.42)
            pose = segue(f, curve)
            heading = sum(vec(*pose.turns[n])[1] for n in frente) + vec(*pose.turns['cabeca'])[1]
            pose.turns['cabeca'] = vec(*pose.turns['cabeca']) - vec(0, 0.6 * ((heading + 180) % 360 - 180), 0)
            pose.turns['lingua'] = (tongue(t, 2), 0, 0)
            poses.append(pose)
        f.clip(name, stride / speed, poses, True, stride)
    livre = solta(0)
    livre.turns['lingua'] = guardada
    bote = rolo(1.42, (0.0, 0.145, 0.075), rattle=0.085)
    lanca = rolo(0.98, (0.0, 0.11, 0.44), rattle=0.085)
    manso = rolo(1.5, (0.03, 0.105, 0.03), (0.5, -0.1, 1), rattle=0.02)
    armada = segue(f, bote, nod=-0.06)
    armada.turns['lingua'] = guardada

    def enrolada(t, i=0):
        pose = armada.copy()
        pose.turns['chocalho'] = pose.turns['chocalho'] + vec(0, 24 if i % 2 else -24, 6 * onda(t, 5))
        pose.turns['pescoco'] = pose.turns['pescoco'] + vec(3 * onda(t, 2), 5 * onda(t), 0)
        pose.turns['cabeca'] = pose.turns['cabeca'] + vec(-3 * onda(t, 2), -5 * onda(t), 0)
        pose.turns['lingua'] = (tongue(t, 4), 0, 0)
        return pose

    def junta(a, b, t):
        out = blend(a, b, t)
        return out

    def passagem(a, b, count, shape=ease, shake=False):
        out = []
        for i in range(count):
            pose = junta(a, b, shape(i / (count - 1)))
            if shake: pose.turns['chocalho'] = pose.turns['chocalho'] + vec(0, 20 if i % 2 else -20, 0)
            out.append(pose)
        return out

    f.clip('enrolar', 0.9, passagem(livre, armada, 26, ease, True))
    f.clip('enrolado', 2.4, [enrolada(i / 72, i) for i in range(72)], True)
    apelido(f, 'enrolado', 'avisar')
    f.clip('desenrolar', 1.0, passagem(armada, livre, 24))
    recua = soma(armada, pescoco=(-8, 0, 0), cabeca=(-6, 0, 0), mandibula=(8, 0, 0))
    bate = segue(f, lanca, nod=0.1)
    bate.turns.update(mandibula=(74, 0, 0), lingua=guardada)
    fecha = bate.copy()
    fecha.turns['mandibula'] = vec(6, 0, 0)
    f.clip('atacar', 0.8, keyed([(0, armada), (0.22, recua), (0.32, bate, heavy), (0.38, fecha), (0.48, fecha), (0.8, armada)], 0.8, 28))

    def dorme(t):
        pose = segue(f, manso, nod=-0.12)
        pose.turns['lingua'] = guardada
        pose.turns['f2'] = vec(*pose.turns['f2']) + vec(1.5 * onda(t, 2), 0, 0)
        return pose

    ciclo(f, 'descansar', 4.0, 24, dorme)

    def engole(t):
        curve, _ = onda_chao(0.5, 42, 0.0, 0.03, 0.36)
        pose = segue(f, curve, nod=-0.1)
        pose.turns['cabeca'] = pose.turns['cabeca'] + vec(6 * onda(t, 3), 7 * onda(t, 3, 0.25), 0)
        pose.turns['mandibula'] = vec(20 + 16 * onda(t, 3, 0.1), 0, 0)
        pose.turns['lingua'] = guardada
        return pose

    ciclo(f, 'comer', 2.4, 30, engole)
    torce = segue(f, onda_chao(0.38, 62, 0.3)[0])
    torce.turns.update(mandibula=(40, 0, 0), lingua=guardada)
    torce2 = segue(f, onda_chao(0.38, 62, 0.8)[0])
    torce2.turns.update(mandibula=(30, 0, 0), lingua=guardada)
    fim_ = segue(f, onda_chao(0.62, 50, 0.15)[0])
    fim_.turns.update(mandibula=(30, 0, 0), lingua=(20, 0, 0))
    fim_ = Pose(fim_.move + (0, 0.066, 0), fim_.turns, None, (0, 0, 178))
    f.clip('morrer', 1.5, keyed([(0, livre), (0.25, torce, quick), (0.5, torce2), (0.95, fim_), (1.5, fim_)], 1.5, 36))


if __name__ == '__main__':
    f = bicho('cascavel', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='escama', macio=0.0035, fio=500, forca=0.2, escama=0.0085, rasga=0.4), head=((0, 0.03, 0.6), 0.06), gap=1.1, reach=0.5, mostra=(('enrolado', 0), ('andar', 0.3), ('atacar', 0.45), ('descansar', 0)))
