from BNADIR_capataz import *

soltos = ('giro', 'lanca1', 'lanca2', 'polia', 'pistaoA', 'pistaoB', 'panoE', 'panoD', 'panoT', 'trofeu1', 'trofeu2', 'apito', 'dedosE', 'maoE', 'antebracoE', 'chama')


def rests(b): return {e: b.at('pe' + e).copy() for _, e in lados}


def aberto(b, e=(-0.05, 0, 0.08), d=(0.06, 0, -0.1)):
    home = rests(b)
    return {'E': home['E'] + vec(*e), 'D': home['D'] + vec(*d)}


def treme(t, *waves): return sum(a * math.sin(t * f + i * 1.7) for i, (a, f) in enumerate(waves))


def base(b, w=0.0, k=1.0):
    return {'quadril': (5 * k, 0, 0), 'tronco': (11 * k, 0, 2), 'peito': (15 * k, 0, 2), 'cabeca': (-22 * k + 1.5 * math.sin(w), 0, 0), 'mandibula': (6 + 3 * math.sin(w + 2), 0, 0), 'bracoE': (-14 + 1.5 * math.sin(w), 0, -9), 'antebracoE': (-28, 0, 0), 'maoE': (-4, 0, 0), 'dedosE': (10, 0, 0)}


def plant(b, p, spots=None, rolls=None, turns=None, pole=None):
    spots = spots or rests(b)
    for q, e in lados: shoe(b, p, e, spots[e], (rolls or {}).get(e, 0), (turns or {}).get(e, q * 10), (pole or {}).get(e))
    pitch = {e: eulers(p.turns.get('coxa' + e, np.eye(3)))[0] for _, e in lados}
    p.turns.update({'pano' + e: euler(min(0, pitch[e]) * 0.62 + max(0, pitch[e]) * 0.2, 0, q * 3) for q, e in lados})
    p.turns['panoT'] = euler(max(0, *pitch.values()) * 0.7)
    return p


def lanca(b, p, tip, pole=(0.0, 0.7, -1.0)):
    frames = world(b, p)
    turn, at = frames['peito'][0], frames['giro'][1]
    way = turn.T @ (vec(*tip) - at)
    yaw = math.degrees(math.atan2(way[0], max(0.35, abs(way[2])) * (1 if way[2] >= -0.2 else -1)))
    if way[2] < -0.2: yaw = math.degrees(math.atan2(-way[0], -way[2]))
    p.turns['giro'] = euler(0, max(-70, min(70, yaw)) * 0.85)
    bend(b, p, ('lanca1', 'lanca2', 'polia'), vec(*tip), pole)
    frames = world(b, p)
    for one, two in (('pistaoA', 'pistaoB'), ('pistaoB', 'pistaoA')):
        rest = b.at(two) - b.at(one)
        up = frames[b.bones[one][1]][0]
        p.turns[one] = up.T @ swing(up @ rest, frames[two][1] - frames[one][1]) @ up
    p.turns['polia'] = frames['lanca2'][0].T @ euler(0, eulers(frames['lanca2'][0])[1])
    return p


def descanso(b, w=0.0):
    p = Pose(base(b, w), {'quadril': (0, -0.06, 0)})
    plant(b, p, aberto(b), None, {'E': -12, 'D': 16})
    return lanca(b, p, (0.82, 3.02, 0.95))


def misto(b, t, *keys):
    return keyed(t, *keys)


def parado(b):
    relogio = {'bracoE': (-62, 34, -6), 'antebracoE': (-92, 0, 30), 'maoE': (0, 0, 0), 'dedosE': (44, 0, 0)}

    def pose(t):
        w = t * math.tau
        busca = curve(t, (0, 0), (0.1, 26), (0.26, 26), (0.38, -30), (0.44, -30), (0.5, 0), (1, 0))
        ve = curve(t, (0.5, 0), (0.58, 1), (0.78, 1), (0.87, 0))
        p = Pose(base(b, w), {'quadril': (0.03 * math.sin(w), -0.06 + 0.012 * math.sin(w * 2), 0)})
        p.add({'quadril': (0, 2.5 * math.sin(w), -1.5 * math.sin(w)), 'tronco': (1.4 * math.sin(w * 2), 0, 1.6 * math.sin(w)), 'peito': (1.8 * math.sin(w * 2 + 0.6), busca * 0.16, 0), 'cabeca': (10 * ve, busca * 0.8 - 26 * ve, -6 * ve)})
        for name, goal in relogio.items(): p.turns[name] = slerp(p.turns.get(name, np.eye(3)), turned(goal), ve)
        if 0.6 < t < 0.78: p.add({'cabeca': (2.5 * math.sin((t - 0.6) * 120) * smooth((t - 0.6) / 0.03) * smooth((0.66 - t) / 0.02), 0, 0)})
        plant(b, p, aberto(b), None, {'E': -12, 'D': 16})
        return lanca(b, p, (0.82 + 0.05 * math.sin(w), 3.0 + 0.03 * math.sin(w * 2), 0.95 + 0.04 * math.cos(w)))
    return pose


def andar(b, stride=1.5, duty=0.62, lift=0.15):
    def pose(t):
        w = t * math.tau
        p = Pose(base(b, w), {'quadril': (0.08 * math.cos(w), -0.1 + 0.035 * math.cos(w * 2 + 0.6), 0.03 * math.sin(w * 2))})
        p.add({'quadril': (3, 7 * math.sin(w), -4 * math.cos(w)), 'tronco': (2 + 2 * math.sin(w * 2), -5 * math.sin(w), 5 * math.cos(w)), 'peito': (2, -6 * math.sin(w), 3 * math.cos(w)), 'cabeca': (-5 + 3 * math.sin(w * 2 + 1), 5 * math.sin(w), 3 * math.sin(w)), 'bracoE': (-24 * math.sin(w), 0, -5), 'antebracoE': (-8 - 10 * max(0, -math.sin(w)), 0, 0)})
        spots, rolls = {}, {}
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            home = b.at('pe' + e) + vec(q * 0.03, 0, 0)
            if u < duty:
                s = u / duty
                z, y, roll = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -14), (0.18, 0), (0.64, 0), (1, 28))
            else:
                s = (u - duty) / (1 - duty)
                z = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride))
                y = lift * math.sin(math.pi * s ** 0.85)
                roll = curve(s, (0, 28), (0.45, 22), (0.85, -14), (1, -14))
            spots[e] = home + vec(0, y + max(0, roll) * 0.003, z)
            rolls[e] = roll
        plant(b, p, spots, rolls, {'E': -10, 'D': 12})
        return lanca(b, p, (0.8 + 0.09 * math.cos(w), 3.0 + 0.05 * math.sin(w * 2), 0.95 + 0.06 * math.sin(w * 2 + 1)))
    return pose


def mangual(b):
    zero = descanso(b)
    passo_ = aberto(b, (-0.08, 0, 0.42), (0.1, 0, -0.28))
    arma = Pose({**base(b), 'quadril': (-4, 18, 0), 'tronco': (-10, 14, 2), 'peito': (-12, 16, 4), 'cabeca': (8, -40, 0), 'mandibula': (26, 0, 0), 'bracoE': (-74, 20, -16), 'antebracoE': (-26, 0, 0), 'dedosE': (-16, 0, 0)}, {'quadril': (0.04, -0.12, -0.16)})
    plant(b, arma, passo_, {'D': 8}, {'E': -6, 'D': 28})
    lanca(b, arma, (0.72, 3.9, -1.3), (0.1, 0.9, 0.7))
    cume = Pose({**base(b), 'quadril': (4, 4, 0), 'tronco': (2, 0, 0), 'peito': (4, 0, 0), 'cabeca': (-10, -8, 0), 'mandibula': (34, 0, 0), 'bracoE': (-30, 0, -40), 'antebracoE': (-34, 0, 0)}, {'quadril': (0, -0.12, 0.02)})
    plant(b, cume, passo_, {'D': 16}, {'E': -6, 'D': 26})
    lanca(b, cume, (0.55, 4.62, 0.9), (0.1, 0.4, -1))
    joga = Pose({**base(b), 'quadril': (18, -14, 0), 'tronco': (22, -12, -2), 'peito': (22, -14, -4), 'cabeca': (-42, 24, 0), 'mandibula': (30, 0, 0), 'bracoE': (34, 0, -44), 'antebracoE': (-46, 0, 0)}, {'quadril': (0, -0.36, 0.26)})
    plant(b, joga, passo_, {'D': 34}, {'E': -6, 'D': 24})
    lanca(b, joga, (0.28, 1.95, 2.75), (0.1, 1, -0.2))

    def pose(t):
        p = keyed(t, (0, zero), (0.42, arma, 'sai'), (0.66, arma), (0.73, cume, 'entra'), (0.8, joga, 'reto'), (1, joga))
        if 0.3 < t < 0.68:
            k = smooth((t - 0.3) / 0.2)
            p.add({'peito': (1.2 * k * treme(t, (1, 170)), 0, 0), 'cabeca': (0, 0, 1.8 * k * treme(t, (1, 150)))})
        if t > 0.8:
            k = math.exp(-(t - 0.8) * 14) * math.sin((t - 0.8) * 75)
            p.add({'tronco': (3 * k, 0, 0), 'peito': (3 * k, 0, 0), 'cabeca': (7 * k, 0, 0), 'lanca2': (4 * k, 0, 0)})
        return p
    return pose, joga, passo_


def recolhe(b):
    zero = descanso(b)
    _, joga, passo_ = mangual(b)
    puxa = Pose({**base(b), 'quadril': (2, -6, 0), 'tronco': (2, -4, 0), 'peito': (2, -4, 0), 'cabeca': (-6, 8, 0), 'mandibula': (24, 0, 0), 'bracoE': (-54, 40, 0), 'antebracoE': (-66, 0, 0), 'dedosE': (40, 0, 0)}, {'quadril': (0, -0.24, -0.18)})
    plant(b, puxa, passo_, {'E': -6}, {'E': -6, 'D': 24})
    lanca(b, puxa, (0.42, 2.7, 1.75), (0.1, 1, -0.4))

    def pose(t):
        a = blend(puxa, joga, 0.34)
        p = keyed(t, (0, joga), (0.14, puxa, 'suave'), (0.26, a, 'suave'), (0.38, puxa, 'sai'), (0.5, a, 'suave'), (0.62, puxa, 'sai'), (0.74, puxa), (1, zero))
        k = smooth((t - 0.08) / 0.1) * smooth((0.76 - t) / 0.1)
        p.add({'peito': (1.2 * k * treme(t, (1, 150)), 0, 1.2 * k * treme(t, (1, 118)))})
        return p
    return pose


def ergue(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.1), (0.14, 0, -0.1))
    baixa = Pose({**base(b), 'quadril': (16, 0, 0), 'tronco': (20, 0, 0), 'peito': (20, 0, 0), 'cabeca': (-14, 0, 0), 'mandibula': (10, 0, 0), 'bracoE': (-30, 0, -26), 'antebracoE': (-30, 0, 0)}, {'quadril': (0, -0.3, 0.06)})
    plant(b, baixa, pes, None, {'E': -18, 'D': 18})
    lanca(b, baixa, (0.2, 2.2, 2.2), (0.1, 1, -0.3))
    alto = carregado(b, 0.0)

    def pose(t):
        p = keyed(t, (0, zero), (0.34, baixa, 'suave'), (0.5, baixa), (0.86, alto, 'suave'), (1, alto))
        k = smooth((t - 0.36) / 0.1) * smooth((0.84 - t) / 0.2)
        p.add({'peito': (1.8 * k * treme(t, (1, 120)), 0, 1.4 * k * treme(t, (1, 95))), 'tronco': (1.2 * k * treme(t, (1, 140)), 0, 0), 'cabeca': (0, 0, 2.4 * k * treme(t, (1, 110)))})
        return p
    return pose


def carregado(b, s):
    pes = aberto(b, (-0.12, 0, 0.1), (0.14, 0, -0.1))
    p = Pose({**base(b), 'quadril': (2, 5 * s, -4 * s), 'tronco': (4, 6 * s, -5 * s), 'peito': (4, 8 * s, -5 * s), 'cabeca': (-10, -8 * s, 3 * s), 'mandibula': (18, 0, 0), 'bracoE': (-46 - 14 * s, 10, -46 + 14 * s), 'antebracoE': (-44, 0, 0), 'dedosE': (-8, 0, 0)}, {'quadril': (-0.12 * s, -0.17 + 0.03 * abs(s), -0.06)})
    plant(b, p, pes, None, {'E': -18, 'D': 18})
    return lanca(b, p, (0.16 + 0.34 * s, 3.62 - 0.1 * abs(s), 1.75), (0.1, 0.8, -1))


def balanca(b):
    def pose(t):
        w = t * math.tau
        p = carregado(b, math.sin(w))
        return p.add({'mandibula': (8 * abs(math.cos(w)), 0, 0), 'peito': (1.5 * math.sin(w * 2), 0, 0)})
    return pose


def anda_balancando(b, stride=1.0):
    solo = andar(b, stride, 0.66, 0.1)

    def pose(t):
        w = t * math.tau
        p = solo(t)
        q = carregado(b, math.sin(w))
        for name in ('tronco', 'peito', 'cabeca', 'mandibula', 'bracoE', 'antebracoE', 'dedosE'): p.turns[name] = q.turns[name]
        return lanca(b, p, (0.16 + 0.34 * math.sin(w), 3.6 - 0.1 * abs(math.sin(w)), 1.75), (0.1, 0.8, -1))
    return pose


def arremessa(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.3), (0.14, 0, -0.24))
    atras = Pose({**base(b), 'quadril': (-4, 26, 0), 'tronco': (-6, 20, 2), 'peito': (-8, 24, 2), 'cabeca': (4, -58, 0), 'mandibula': (24, 0, 0), 'bracoE': (-60, 30, -30), 'antebracoE': (-30, 0, 0)}, {'quadril': (0.06, -0.14, -0.14)})
    plant(b, atras, pes, {'D': 6}, {'E': -8, 'D': 28})
    lanca(b, atras, (1.7, 3.3, -0.5), (-0.2, 1, 0.2))
    frente = Pose({**base(b), 'quadril': (14, -18, 0), 'tronco': (16, -16, 0), 'peito': (16, -20, -2), 'cabeca': (-30, 40, 0), 'mandibula': (34, 0, 0), 'bracoE': (30, 0, -50), 'antebracoE': (-40, 0, 0)}, {'quadril': (0, -0.26, 0.2)})
    plant(b, frente, pes, {'D': 30}, {'E': -8, 'D': 22})
    lanca(b, frente, (0.1, 3.0, 2.45), (0.1, 1, -0.4))
    return lambda t: keyed(t, (0, carregado(b, 0.0)), (0.36, atras, 'sai'), (0.46, atras), (0.58, frente, 'entra'), (0.72, frente), (1, zero))


def teto(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.12), (0.14, 0, -0.12))
    mira = Pose({**base(b), 'quadril': (6, 0, 0), 'tronco': (6, 0, 0), 'peito': (6, 0, 0), 'cabeca': (-44, 0, 0), 'mandibula': (20, 0, 0), 'bracoE': (-30, 0, -40), 'antebracoE': (-50, 0, 0)}, {'quadril': (0, -0.26, 0)})
    plant(b, mira, pes, None, {'E': -18, 'D': 18})
    lanca(b, mira, (0.9, 3.1, 0.4), (0.4, 0.8, -0.8))
    lanca_ = Pose({**base(b), 'quadril': (-6, 0, 0), 'tronco': (-12, 0, 0), 'peito': (-14, 0, 0), 'cabeca': (-26, 0, 0), 'mandibula': (34, 0, 0), 'bracoE': (-150, 0, -16), 'antebracoE': (-24, 0, 0), 'dedosE': (-14, 0, 0)}, {'quadril': (0, 0.0, -0.02)})
    plant(b, lanca_, pes, {'E': 10, 'D': 10}, {'E': -18, 'D': 18})
    lanca(b, lanca_, (0.5, 4.75, 0.55), (0.1, 0.3, -1))
    puxa = Pose({**base(b), 'quadril': (16, 0, 0), 'tronco': (20, 0, 2), 'peito': (18, 0, 2), 'cabeca': (-6, 0, 0), 'mandibula': (40, 0, 0), 'bracoE': (-96, 30, 0), 'antebracoE': (-50, 0, 0), 'dedosE': (44, 0, 0)}, {'quadril': (0, -0.4, -0.06)})
    plant(b, puxa, pes, None, {'E': -18, 'D': 18})
    lanca(b, puxa, (0.42, 3.5, 0.95), (0.1, 0.9, -1))
    tenso = blend(lanca_, puxa, 0.42)

    def pose(t):
        p = keyed(t, (0, zero), (0.2, mira, 'suave'), (0.27, mira), (0.33, lanca_, 'sai'), (0.42, lanca_), (0.5, tenso, 'suave'), (0.56, puxa, 'entra'), (0.62, tenso, 'suave'), (0.68, puxa, 'entra'), (0.8, puxa), (1, zero))
        k = smooth((t - 0.4) / 0.06) * smooth((0.82 - t) / 0.1)
        p.add({'peito': (1.4 * k * treme(t, (1, 160)), 0, 1.2 * k * treme(t, (1, 125)))})
        return p
    return pose


def inspeciona(b):
    zero = descanso(b)
    pes = aberto(b, (-0.1, 0, 0.2), (0.1, 0, -0.16))
    olha = Pose({**base(b), 'quadril': (12, 0, 0), 'tronco': (18, 0, 0), 'peito': (18, 0, 0), 'cabeca': (-34, 0, 0), 'mandibula': (4, 0, 0), 'bracoE': (-126, 6, -12), 'antebracoE': (-8, 0, 0), 'maoE': (0, 0, 0), 'dedosE': (24, 0, 0)}, {'quadril': (0, -0.22, 0.1)})
    plant(b, olha, pes, {'D': 14}, {'E': -10, 'D': 20})
    lanca(b, olha, (1.05, 3.3, -0.3), (0.2, 0.8, 0.6))

    def pose(t):
        w = (t - 0.2) * 14
        p = keyed(t, (0, zero), (0.2, olha, 'suave'), (0.84, olha), (1, zero))
        k = smooth((t - 0.15) / 0.1) * smooth((0.9 - t) / 0.1)
        return p.add({'peito': (1.2 * k * math.sin(w), 0, 0), 'bracoE': (2 * k * math.sin(w * 0.7), 6 * k * math.sin(w * 0.5), 0)})
    return pose


def tapa(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, -0.14), (0.08, 0, 0.2))
    arma = Pose({**base(b), 'quadril': (2, -26, 0), 'tronco': (2, -22, -2), 'peito': (0, -26, -4), 'cabeca': (-10, 60, 0), 'mandibula': (24, 0, 0), 'bracoE': (-54, -52, -70), 'antebracoE': (-58, 0, 0), 'maoE': (-16, 0, 0), 'dedosE': (-12, 0, 0)}, {'quadril': (-0.04, -0.14, -0.08)})
    plant(b, arma, pes, {'E': 8}, {'E': -26, 'D': 10})
    lanca(b, arma, (0.95, 3.1, 0.7))
    bate = Pose({**base(b), 'quadril': (12, 24, 0), 'tronco': (14, 22, 0), 'peito': (14, 26, 2), 'cabeca': (-22, -48, 0), 'mandibula': (30, 0, 0), 'bracoE': (-78, 44, 10), 'antebracoE': (-8, 0, 0), 'maoE': (12, 0, 0), 'dedosE': (6, 0, 0)}, {'quadril': (0.02, -0.22, 0.14)})
    plant(b, bate, pes, {'E': 26}, {'E': -10, 'D': 14})
    lanca(b, bate, (1.1, 3.05, 0.2))

    def pose(t):
        p = keyed(t, (0, zero), (0.38, arma, 'sai'), (0.46, arma), (0.56, bate, 'entra'), (0.7, bate), (1, zero))
        if 0.3 < t < 0.48: p.add({'bracoE': (1.6 * treme(t, (1, 190)), 0, 0)})
        return p
    return pose


def apito(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.1), (0.14, 0, -0.1))
    pega = Pose({**base(b), 'quadril': (4, 0, 0), 'tronco': (6, 0, 0), 'peito': (6, 0, 0), 'cabeca': (-4, 0, 0), 'mandibula': (20, 0, 0), 'bracoE': (-70, 52, 0), 'antebracoE': (-112, 0, 20), 'maoE': (-10, 0, 0), 'dedosE': (50, 0, 0)}, {'quadril': (0, -0.12, 0)})
    plant(b, pega, pes, None, {'E': -18, 'D': 18})
    lanca(b, pega, (0.9, 3.15, 0.75))
    sopra = Pose({**base(b), 'quadril': (-3, 0, 0), 'tronco': (-6, 0, 0), 'peito': (-8, 0, 0), 'cabeca': (-16, 0, 0), 'mandibula': (0, 0, 0), 'bracoE': (-98, 50, -2), 'antebracoE': (-116, 0, 20), 'maoE': (-10, 0, 0), 'dedosE': (50, 0, 0)}, {'quadril': (0, 0.0, -0.04)}, {'chama': 1.3})
    plant(b, sopra, pes, {'E': 8, 'D': 8}, {'E': -18, 'D': 18})
    lanca(b, sopra, (1.2, 4.3, 0.2), (0.2, 0.4, -1))
    urra = Pose({**base(b), 'quadril': (14, 0, 0), 'tronco': (20, 0, 0), 'peito': (20, 0, 0), 'cabeca': (-46, 0, 0), 'mandibula': (46, 0, 0), 'bracoE': (14, 0, -56), 'antebracoE': (-60, 0, 0), 'dedosE': (-10, 0, 0)}, {'quadril': (0, -0.34, 0.14)}, {'chama': 1.45})
    plant(b, urra, pes, None, {'E': -18, 'D': 18})
    lanca(b, urra, (1.45, 3.6, 0.6), (0.2, 0.8, -0.8))

    def pose(t):
        p = keyed(t, (0, zero), (0.16, pega, 'suave'), (0.28, sopra, 'sai'), (0.52, sopra), (0.62, urra, 'suave'), (0.86, urra), (1, zero))
        k = smooth((t - 0.24) / 0.06) * smooth((0.9 - t) / 0.08)
        p.add({'peito': (1.4 * k * treme(t, (1, 170)), 0, 1.4 * k * treme(t, (1, 130))), 'cabeca': (1.6 * k * treme(t, (1, 210)), 0, 2.4 * k * treme(t, (1, 150))), 'mandibula': (3 * k * treme(t, (1, 190)), 0, 0)})
        return p
    return pose


def apagao(b):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.12), (0.14, 0, -0.14))
    choque = Pose({**base(b), 'quadril': (-6, 0, 0), 'tronco': (-10, 8, 4), 'peito': (-12, 10, 6), 'cabeca': (16, 14, 14), 'mandibula': (40, 0, 0), 'bracoE': (-60, 0, -70), 'antebracoE': (-70, 0, 0), 'dedosE': (-20, 0, 0)}, {'quadril': (0, -0.1, -0.16)})
    plant(b, choque, pes, {'E': -8}, {'E': -18, 'D': 18})
    lanca(b, choque, (1.4, 3.3, -0.7), (0.2, 0.9, 0.6))
    joelho = Pose({**base(b), 'quadril': (14, 0, 0), 'tronco': (22, 0, -4), 'peito': (22, 0, -4), 'cabeca': (20, 0, 10), 'mandibula': (20, 0, 0), 'bracoE': (-112, 38, 6), 'antebracoE': (-70, 0, 0), 'maoE': (-10, 0, 0), 'dedosE': (30, 0, 0)}, {'quadril': (0, -0.62, 0.05)})
    spots = {'E': rests(b)['E'] + vec(-0.08, 0, 0.42), 'D': rests(b)['D'] + vec(0.08, 0.05, -0.52)}
    plant(b, joelho, spots, {'D': 62}, {'E': -10, 'D': 12})
    lanca(b, joelho, (1.15, 1.75, 1.5), (0.2, 1, -0.4))

    def pose(t):
        p = keyed(t, (0, zero), (0.06, choque, 'sai'), (0.12, choque), (0.26, joelho, 'entra'), (0.8, joelho), (1, zero))
        k = smooth((t - 0.24) / 0.05) * smooth((0.84 - t) / 0.06)
        p.add({'cabeca': (5 * k * math.sin(t * 38), 9 * k * math.sin(t * 23), 6 * k * math.sin(t * 31)), 'bracoE': (4 * k * math.sin(t * 38), 5 * k * math.sin(t * 27), 0), 'peito': (3 * k * math.sin(t * 19), 0, 0)})
        return p
    return pose


def morte(b, pile):
    zero = descanso(b)
    pes = aberto(b, (-0.12, 0, 0.12), (0.14, 0, -0.14))
    choque = Pose({**base(b), 'quadril': (-8, -6, 0), 'tronco': (-16, -8, -4), 'peito': (-20, -10, -6), 'cabeca': (-16, -14, -16), 'mandibula': (52, 0, 0), 'bracoE': (-40, 0, -84), 'antebracoE': (-60, 0, 0), 'dedosE': (-20, 0, 0)}, {'quadril': (0, -0.1, -0.14)})
    plant(b, choque, pes, {'E': -8}, {'E': -18, 'D': 18})
    lanca(b, choque, (1.5, 4.1, -0.3), (0.2, 0.5, -1))
    joelhos = Pose({**base(b), 'quadril': (2, 0, 0), 'tronco': (10, 0, 4), 'peito': (12, 0, 4), 'cabeca': (16, 0, 12), 'mandibula': (16, 0, 0), 'bracoE': (-8, 0, -14), 'antebracoE': (-12, 0, 0), 'coxaE': (-16, 0, -8), 'canelaE': (104, 0, 0), 'peE': (40, 0, 0), 'coxaD': (-10, 0, 10), 'canelaD': (100, 0, 0), 'peD': (40, 0, 0), 'panoT': (18, 0, 0)}, {'quadril': (0, -0.7, 0)})
    settle(b, pile, joelhos, 'quadril', 0.0, soltos)
    lanca(b, joelhos, (0.9, 2.75, 1.05), (0.2, 0.9, -1))
    bruco = Pose({'quadril': (82, 0, 5), 'tronco': (4, 0, 4), 'peito': (-4, 4, 4), 'cabeca': (-30, 26, 8), 'mandibula': (24, 0, 0), 'bracoE': (-148, 0, -30), 'antebracoE': (-30, 0, 0), 'dedosE': (24, 0, 0), 'coxaE': (2, 0, -12), 'canelaE': (6, 0, 0), 'peE': (44, 0, 0), 'coxaD': (-10, 0, 14), 'canelaD': (24, 0, 0), 'peD': (38, 0, 0), 'panoT': (6, 0, 0), 'panoE': (12, 0, -8), 'panoD': (12, 0, 6)}, {'quadril': (0, -1.0, 0.16)})
    settle(b, pile, bruco, 'quadril', 0.0, soltos)
    lanca(b, bruco, (1.05, 0.16, 2.9), (0.1, 1, 0.2))
    cai = settle(b, pile, blend(joelhos, bruco, 0.55), 'quadril', 0.04, soltos)
    lanca(b, cai, (1.1, 1.7, 2.3), (0.1, 1, -0.2))
    mole = lanca(b, joelhos.copy(), (1.2, 1.5, 1.6), (0.3, 1, -0.4))

    def pose(t):
        p = keyed(t, (0, zero), (0.07, choque, 'sai'), (0.2, choque), (0.32, joelhos, 'entra'), (0.42, mole, 'suave'), (0.54, mole), (0.66, cai, 'entra'), (0.72, bruco, 'reto'), (0.755, blend(bruco, cai, 0.05), 'sai'), (0.8, bruco, 'entra'), (1, bruco))
        if 0.05 < t < 0.22: p.add({'peito': (1.6 * treme(t, (1, 170)), 0, 1.8 * treme(t, (1, 130))), 'cabeca': (3 * treme(t, (1, 190)), 0, 4 * treme(t, (1, 140)))})
        return p
    return pose


def filme(b):
    pile = Pile()
    for label, q, _ in b.parts:
        if not label.startswith('vidro'): pile.join(q)
    f = Filme(b)
    f.clip('parado', 6.4, parado(b), True)
    f.clip('andar', 1.5, andar(b), True, 1.5, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('mangual', 1.5, mangual(b)[0], False, 0, [(0.7, 'vento')])
    f.clip('recolhe', 1.7, recolhe(b), False, 0, [(0.14, 'range'), (0.38, 'range'), (0.62, 'range')])
    f.clip('ergue', 1.35, ergue(b), False, 0, [(0.4, 'range')])
    f.clip('balanca', 1.9, balanca(b), True)
    f.clip('desfila', 1.9, anda_balancando(b), True, 1.0, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('arremessa', 1.25, arremessa(b), False, 0, [(0.55, 'vento')])
    f.clip('teto', 2.7, teto(b), False, 0, [(0.3, 'vento'), (0.55, 'range'), (0.67, 'range')])
    f.clip('inspeciona', 3.4, inspeciona(b))
    f.clip('tapa', 1.15, tapa(b), False, 0, [(0.52, 'vento')])
    f.clip('apito', 2.6, apito(b), False, 0, [(0.28, 'apito'), (0.62, 'urra')])
    f.clip('apagao', 3.6, apagao(b), False, 0, [(0.25, 'joelho')])
    f.clip('morte', 3.8, morte(b, pile), False, 0, [(0.31, 'joelho'), (0.72, 'cai')])
    return f, pile


def tira_com_gancho(b, f, name, clip, count=8, gap=2.6, yaw=62, size=(1900, 560)):
    _, seconds, loop, stride, _, frames = f.of(clip)
    times = [i / count if loop else i / (count - 1) for i in range(count)]
    wide = gap * (count - 1)
    piles = [moved(cena(b, frames[int(round(t * (len(frames) - 1)))], clip not in ('morte', 'teto', 'mangual', 'recolhe', 'arremessa')), (wide / 2 - gap * i, 0, 0), yaw) for i, t in enumerate(times)]
    far = (wide + gap * 1.6) * 60 / 36
    shot(name, piles, (0, 1.6 + far * 0.1, far), (0, 1.75, 0), 60, size)


if __name__ == '__main__':
    b = capataz()
    f, pile = filme(b)
    f.export('capataz')
    for name in [a[1:] for a in sys.argv if a.startswith('+')]: tira_com_gancho(b, f, 'cap_' + name, name, 7 if name != 'morte' else 8, 3.1 if name in ('mangual', 'recolhe', 'morte', 'arremessa', 'ergue') else 2.7)
