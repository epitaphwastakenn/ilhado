from BNADIR_mineiro import *

soltos = ('maoD', 'antebracoD', 'cachoA', 'cachoB', 'cachoC', 'panoE', 'panoD', 'panoT', 'panoF', 'cabo', 'dedosE')


def rests(b): return {e: b.at('pe' + e).copy() for _, e in lados}


def medidas(b):
    turn = euler(0, 0, b.spread[0])
    hub = turn.T @ (b.arm(0.33, 0.075, 0.02) - b.arm(0.318, 0.79, 0.0))
    b.cabeca_ = hub
    b.alcance = float(np.linalg.norm(hub))
    return b


def segura(b, p, ponta, rumo, bico, cotovelo=(0.7, -0.35, -0.8)):
    d = unit(vec(*rumo))
    second = bend(b, p, ('bracoD', 'antebracoD', 'maoD'), vec(*ponta) - d * b.alcance, cotovelo)
    p.turns['maoD'] = second.T @ reach(b.cabeca_, d, vec(0, 0, -1), vec(*bico))
    return p


def base(b, w=0.0, k=1.0):
    return {'quadril': (4 * k, 0, -3), 'tronco': (12 * k, 0, 5), 'peito': (15 * k, 0, 4), 'cabeca': (-15 * k + 2 * math.sin(w), 5, 11 + 3 * math.sin(w + 1)), 'mandibula': (13 + 4 * math.sin(w + 2), 0, 3), 'bracoE': (-20 + 2 * math.sin(w), 0, -9), 'antebracoE': (-32, 0, 0), 'maoE': (-6, 0, 0), 'dedosE': (6, 0, 0)}


def pano(p):
    pitch = {e: eulers(p.turns.get('coxa' + e, np.eye(3)))[0] for _, e in lados}
    p.turns.update({'pano' + e: euler(min(0, pitch[e]) * 0.72 + max(0, pitch[e]) * 0.25, 0, q * 3) for q, e in lados})
    p.turns['panoT'] = euler(max(0, *pitch.values()) * 0.75)
    p.turns['panoF'] = euler(min(0, *pitch.values()) * 0.75)
    return p


def plant(b, p, spots=None, rolls=None, turns=None, pole=None):
    spots = spots or rests(b)
    for q, e in lados: shoe(b, p, e, spots[e], (rolls or {}).get(e, 0), (turns or {}).get(e, q * 9), (pole or {}).get(e))
    return pano(p)


def aberto(b, e=(-0.03, 0, 0.05), d=(0.04, 0, -0.06)):
    home = rests(b)
    return {'E': home['E'] + vec(*e), 'D': home['D'] + vec(*d)}


def treme(t, *waves): return sum(a * math.sin(t * f + i * 1.7) for i, (a, f) in enumerate(waves))


def bengala(b, p, jit=0.0):
    return segura(b, p, (0.47, 0.055, 0.2 + jit), (0.1, -1, 0.28), (0, 0.3, -1))


def parado(b):
    def pose(t):
        w = t * math.tau
        jerk = curve(t, (0.42, 0), (0.45, 1), (0.52, 0.2), (0.56, 0.8), (0.66, 0))
        olha = curve(t, (0, 0), (0.12, 20), (0.36, 20), (0.5, -26), (0.82, -26), (1, 0))
        p = Pose(base(b, w), {'quadril': (0.03 * math.sin(w), -0.045 + 0.008 * math.sin(w * 2), 0.01 * math.sin(w))})
        p.add({'quadril': (1, 3 * math.sin(w), -2 * math.sin(w)), 'tronco': (1.6 * math.sin(w * 2), 0, 2 * math.sin(w)), 'peito': (2.2 * math.sin(w * 2 + 0.6), olha * 0.15, 0), 'cabeca': (9 * jerk, olha * 0.7, -17 * jerk), 'mandibula': (12 * jerk, 0, 0), 'antebracoE': (-16 * jerk, 0, 0), 'dedosE': (24 * jerk, 0, 0), 'bracoE': (3 * math.sin(w * 2), 0, 0)})
        plant(b, p, aberto(b), None, {'E': -14, 'D': 16})
        return bengala(b, p)
    return pose


def fundido(b):
    def pose(t):
        w = t * math.tau
        puxa = curve(t, (0.5, 0), (0.55, 1), (0.6, 0.35), (0.66, 0.9), (0.76, 0))
        p = Pose({'quadril': (6, 0, -2), 'tronco': (17, 5, 6), 'peito': (19, 6, 6), 'cabeca': (24 + 2.5 * math.sin(w), -8, 14), 'mandibula': (20 + 3 * math.sin(w + 1), 0, 4), 'bracoE': (-34, 0, -26), 'antebracoE': (-22, 0, 0), 'maoE': (-24, 0, 0), 'dedosE': (18, 0, 0)}, {'quadril': (0.01, -0.07, 0.02)})
        p.add({'peito': (2 * math.sin(w) - 9 * puxa, 0, 3 * puxa * math.sin(t * 160)), 'tronco': (-5 * puxa, 0, 0), 'cabeca': (-22 * puxa, 10 * puxa, 5 * puxa * math.sin(t * 130)), 'bracoE': (-16 * puxa, 0, -10 * puxa), 'dedosE': (22 * puxa, 0, 0), 'mandibula': (14 * puxa, 0, 0)})
        plant(b, p, aberto(b), None, {'E': -14, 'D': 16})
        return segura(b, p, (0.62, 0.07, 0.42), (0.2, -0.9, 0.4), (0.1, 0.4, -0.9), (0.9, -0.1, -0.5))
    return pose


def passo(b, stride, lean, lift, duty, drop, correndo):
    def pose(t):
        w = t * math.tau
        p = Pose(base(b, w), {'quadril': (0.05 * math.cos(w), -0.06 - drop + 0.022 * math.cos(w * 2 + 0.6) - 0.02 * max(0, math.sin(w)), 0.02 * math.sin(w * 2))})
        p.add({'quadril': (lean * 0.35, 8 * math.sin(w), -5 * math.cos(w)), 'tronco': (lean * 0.35 + 2.5 * math.sin(w * 2), -6 * math.sin(w), 6 * math.cos(w)), 'peito': (lean * 0.3, -7 * math.sin(w), 4 * math.cos(w)), 'cabeca': (-lean * 0.75 + 5 * math.sin(w * 2 + 1.2), 5 * math.sin(w), 7 * math.sin(w + 0.8)), 'mandibula': (6 * math.sin(w * 2) + (8 if correndo else 0), 0, 0), 'bracoE': (-26 * math.sin(w) * (1.5 if correndo else 1) - lean * 0.3, 0, -5 - (8 if correndo else 0)), 'antebracoE': (-10 - 14 * max(0, -math.sin(w)) - (18 if correndo else 0), 0, 0)})
        spots, rolls = {}, {}
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            dura = e == 'E'
            home = b.at('pe' + e) + vec(q * 0.02, 0, 0)
            if u < duty:
                s = u / duty
                z, y, roll = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -12 if not dura else 2), (0.2, 0), (0.62, 0), (1, 30 if not dura else 12))
                x = 0.0
            else:
                s = (u - duty) / (1 - duty)
                z = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride))
                y = lift * (0.5 if dura else 1) * math.sin(math.pi * s ** 0.85)
                roll = curve(s, (0, 30 if not dura else 12), (0.45, 26 if not dura else 10), (0.85, -12 if not dura else 2), (1, -12 if not dura else 2))
                x = q * (0.09 if dura else 0.0) * math.sin(math.pi * s)
            spots[e] = home + vec(x, y + max(0, roll) * 0.0017, z)
            rolls[e] = roll
        plant(b, p, spots, rolls, {'E': -20, 'D': 10})
        if correndo: return segura(b, p, (0.44 + 0.03 * math.sin(w), 1.72 + 0.04 * math.cos(w * 2), -0.36 + 0.05 * math.sin(w)), (0.12, 0.62, -0.72), (0.0, -0.7, -0.62), (0.9, -0.6, -0.1))
        return segura(b, p, (0.5 + 0.02 * math.sin(w), 0.05 + 0.012 * abs(math.sin(w * 7)), -0.5 + 0.05 * math.sin(w)), (0.2, -0.92, -0.62), (0.05, -0.5, -0.85), (0.5, -0.2, 0.9))
    return pose


def chaves(b):
    solto = lambda: Pose(base(b), {'quadril': (0, -0.045, 0)})
    pes = aberto(b)
    frente = aberto(b, (-0.03, 0, 0.26), (0.05, 0, -0.16))
    descanso = bengala(b, plant(b, solto(), pes, None, {'E': -14, 'D': 16}))
    ergue = Pose({**base(b), 'quadril': (-4, 16, 0), 'tronco': (-14, 14, 4), 'peito': (-18, 16, 6), 'cabeca': (16, -30, 6), 'mandibula': (34, 0, 0), 'bracoE': (-82, 24, -12), 'antebracoE': (-22, 0, 0), 'maoE': (-20, 0, 0), 'dedosE': (-14, 0, 0)}, {'quadril': (0.02, -0.06, -0.08)})
    plant(b, ergue, frente, {'D': 10}, {'E': -6, 'D': 26})
    segura(b, ergue, (0.2, 2.42, -0.36), (-0.1, 0.86, -0.42), (0.0, -0.42, -0.86), (1.0, 0.1, 0.2))
    meio_ = Pose({**base(b), 'quadril': (8, -4, 0), 'tronco': (10, -6, 0), 'peito': (10, -8, 0), 'cabeca': (-10, 8, 6), 'mandibula': (40, 0, 0), 'bracoE': (-20, 0, -40), 'antebracoE': (-40, 0, 0)}, {'quadril': (0, -0.11, 0.1)})
    plant(b, meio_, frente, {'D': 22}, {'E': -6, 'D': 24})
    segura(b, meio_, (0.16, 1.72, 1.02), (-0.1, 0.42, 0.9), (0, -0.9, 0.42), (0.9, -0.3, 0.1))
    bate = Pose({**base(b), 'quadril': (20, -10, 0), 'tronco': (26, -10, -2), 'peito': (24, -12, -4), 'cabeca': (-40, 18, 8), 'mandibula': (28, 0, 0), 'bracoE': (22, 0, -46), 'antebracoE': (-50, 0, 0)}, {'quadril': (0, -0.24, 0.16)})
    plant(b, bate, frente, {'D': 34}, {'E': -6, 'D': 22})
    segura(b, bate, (0.12, 0.2, 1.3), (-0.12, -0.34, 0.93), (0, -0.94, -0.34), (0.8, 0.5, -0.4))
    return descanso, ergue, meio_, bate, frente


def golpe(b):
    descanso, ergue, meio_, bate, frente = chaves(b)

    def pose(t):
        p = keyed(t, (0, descanso), (0.4, ergue, 'sai'), (0.66, ergue), (0.71, meio_, 'reto'), (0.755, bate, 'reto'), (1, bate))
        if 0.3 < t < 0.68:
            k = smooth((t - 0.3) / 0.3)
            p.add({'peito': (-3 * k + 1.2 * k * treme(t, (1, 210)), 0, 0), 'bracoD': (1.6 * k * treme(t, (1, 260), (0.6, 190)), 0, 0), 'cabeca': (0, 0, 2.4 * k * treme(t, (1, 230)))})
        if t > 0.755:
            k = math.exp(-(t - 0.755) * 16) * math.sin((t - 0.755) * 90)
            p.add({'tronco': (3.5 * k, 0, 0), 'peito': (4 * k, 0, 0), 'cabeca': (9 * k, 0, 0), 'bracoE': (0, 0, -8 * k)})
        return p
    return pose


def preso(b):
    descanso, ergue, meio_, bate, frente = chaves(b)
    puxa = bate.copy()
    puxa.turns.update({k: turned(v) for k, v in {'quadril': (6, -8, 0), 'tronco': (4, -6, 0), 'peito': (6, -8, 0), 'cabeca': (-20, 14, 14), 'bracoE': (-40, 30, -10), 'antebracoE': (-60, 0, 0)}.items()})
    puxa.moves['quadril'] = vec(0, -0.2, -0.07)
    plant(b, puxa, frente, {'E': -4, 'D': 6}, {'E': -6, 'D': 22})
    segura(b, puxa, (0.12, 0.2, 1.3), (-0.12, -0.42, 0.9), (0, -0.9, -0.42), (0.8, 0.5, -0.4))
    arranca = Pose({**base(b), 'quadril': (-6, 6, 0), 'tronco': (-10, 6, 3), 'peito': (-12, 8, 3), 'cabeca': (8, -8, 12), 'mandibula': (24, 0, 0), 'bracoE': (-30, 0, -46), 'antebracoE': (-30, 0, 0)}, {'quadril': (0.02, -0.07, -0.12)})
    plant(b, arranca, aberto(b, (-0.03, 0, 0.18), (0.06, 0, -0.22)), {'D': 8}, {'E': -8, 'D': 24})
    segura(b, arranca, (0.42, 1.0, 0.72), (0.05, 0.05, 1.0), (0, -1, 0.05), (0.8, -0.6, -0.2))

    def pose(t):
        p = keyed(t, (0, bate), (0.12, puxa, 'suave'), (0.2, blend(puxa, bate, 0.55), 'suave'), (0.3, puxa, 'sai'), (0.38, blend(puxa, bate, 0.5), 'suave'), (0.52, puxa, 'sai'), (0.6, puxa), (0.68, arranca, 'sai'), (0.76, arranca), (1, descanso))
        if 0.24 < t < 0.6:
            k = smooth((t - 0.24) / 0.1) * smooth((0.62 - t) / 0.08)
            p.add({'peito': (1.6 * k * treme(t, (1, 190)), 0, 1.6 * k * treme(t, (1, 150))), 'cabeca': (0, 0, 4 * k * treme(t, (1, 120)))})
        return p
    return pose


def solta(b):
    descanso, ergue, meio_, bate, frente = chaves(b)
    return lambda t: keyed(t, (0, bate), (0.2, bate), (1, descanso))


def varrida(b):
    descanso = chaves(b)[0]
    pes = aberto(b, (-0.06, 0, -0.12), (0.06, 0, 0.16))
    carrega = Pose({**base(b), 'quadril': (4, 30, 0), 'tronco': (6, 24, 6), 'peito': (6, 26, 8), 'cabeca': (-4, -62, 4), 'mandibula': (30, 0, 0), 'bracoE': (-60, 40, -20), 'antebracoE': (-64, 0, 0)}, {'quadril': (0.03, -0.12, -0.04)})
    plant(b, carrega, pes, {'E': 10}, {'E': -18, 'D': 22})
    segura(b, carrega, (0.82, 1.18, -0.92), (0.42, 0.12, -0.9), (-0.88, -0.1, -0.42), (0.5, 0.3, 0.9))
    corta = Pose({**base(b), 'quadril': (10, -6, 0), 'tronco': (12, -8, 0), 'peito': (12, -10, 0), 'cabeca': (-22, 12, 4), 'mandibula': (36, 0, 0), 'bracoE': (30, 0, -50), 'antebracoE': (-40, 0, 0)}, {'quadril': (0, -0.14, 0.08)})
    plant(b, corta, pes, {'E': 24}, {'E': -14, 'D': 14})
    segura(b, corta, (0.2, 0.92, 1.42), (-0.05, -0.16, 1.0), (-1, 0, 0), (0.8, -0.5, -0.1))
    passa = Pose({**base(b), 'quadril': (8, -34, 0), 'tronco': (10, -28, -4), 'peito': (10, -30, -6), 'cabeca': (-14, 60, 4), 'mandibula': (18, 0, 0), 'bracoE': (26, 0, -40), 'antebracoE': (-30, 0, 0)}, {'quadril': (-0.03, -0.13, 0.06)})
    plant(b, passa, pes, {'E': 30}, {'E': -10, 'D': 6})
    segura(b, passa, (-0.98, 0.98, 0.78), (-0.92, -0.04, 0.4), (-0.4, 0, -0.92), (0.1, -0.7, 0.8))

    def pose(t):
        p = keyed(t, (0, descanso), (0.4, carrega, 'sai'), (0.47, carrega), (0.545, corta, 'entra'), (0.61, passa, 'reto'), (0.7, passa), (1, descanso))
        if 0.3 < t < 0.48: p.add({'peito': (0, 1.4 * treme(t, (1, 200)), 0), 'bracoD': (1.4 * treme(t, (1, 240)), 0, 0)})
        return p
    return pose


def minerar(b, y=0.52, z=1.16, cai=0.0):
    pes = aberto(b, (-0.04, 0, 0.16), (0.05, 0, -0.1))
    alto = Pose({**base(b), 'quadril': (0, 8, 0), 'tronco': (-4, 8, 3), 'peito': (-6, 10, 4), 'cabeca': (4, -14, 10), 'bracoE': (-34, 0, -10), 'antebracoE': (-30, 0, 0)}, {'quadril': (0.02, -0.05, -0.05)})
    plant(b, alto, pes, {'D': 6}, {'E': -8, 'D': 20})
    segura(b, alto, (0.3, 2.12, -0.3), (0.0, 0.74, -0.66), (0.0, -0.66, -0.74), (1.0, 0.0, 0.2))
    baixo = Pose({**base(b), 'quadril': (14 + cai * 30, -8, 0), 'tronco': (18 + cai * 30, -8, 0), 'peito': (18 + cai * 20, -8, -2), 'cabeca': (-22, 10, 10), 'bracoE': (4, 0, -26), 'antebracoE': (-36, 0, 0)}, {'quadril': (0, -0.15 - cai * 0.5, 0.1)})
    plant(b, baixo, pes, {'D': 24}, {'E': -8, 'D': 18})
    segura(b, baixo, (0.16, y, z), (-0.1, -0.2 - cai, 0.97), (0, -0.97, -0.2 - cai), (0.8, 0.4, -0.4))
    cava = blend(baixo, alto, 0.1)
    segura(b, cava, (0.16, y - 0.02, z - 0.06), (-0.1, -0.32 - cai, 0.94), (0, -0.94, -0.32 - cai), (0.8, 0.4, -0.4))

    def pose(t):
        w = t * math.tau
        p = keyed(t, (0, cava), (0.12, blend(cava, alto, 0.12), 'suave'), (0.44, alto, 'suave'), (0.5, alto), (0.58, baixo, 'entra'), (0.7, baixo), (0.82, cava, 'suave'), (0.9, baixo, 'suave'), (1, cava, 'suave'))
        if t > 0.58:
            k = math.exp(-(t - 0.58) * 18) * math.sin((t - 0.58) * 80)
            p.add({'tronco': (3 * k, 0, 0), 'peito': (3 * k, 0, 0), 'cabeca': (8 * k, 0, 0)})
        return p
    return pose


def alerta(b):
    descanso = chaves(b)[0]
    pes = aberto(b)
    salta = Pose({**base(b), 'quadril': (-3, 0, 0), 'tronco': (-6, 0, 6), 'peito': (-8, 0, 8), 'cabeca': (-6, 0, 30), 'mandibula': (52, 0, 0), 'bracoE': (-30, 0, -56), 'antebracoE': (-70, 0, 0), 'maoE': (-20, 0, 0), 'dedosE': (-20, 0, 0)}, {'quadril': (0, -0.02, -0.05)})
    plant(b, salta, pes, {'E': 6, 'D': 6}, {'E': -16, 'D': 18})
    segura(b, salta, (0.72, 0.42, 0.28), (0.42, -0.86, 0.3), (0.0, 0.3, -1), (0.9, 0.1, -0.5))
    urra = Pose({**base(b), 'quadril': (12, 0, 0), 'tronco': (18, 0, 0), 'peito': (16, 0, 0), 'cabeca': (-44, 0, -8), 'mandibula': (56, 0, 0), 'bracoE': (30, 0, -50), 'antebracoE': (-60, 0, 0), 'dedosE': (30, 0, 0)}, {'quadril': (0, -0.13, 0.08)})
    plant(b, urra, pes, {'D': 10}, {'E': -16, 'D': 18})
    segura(b, urra, (0.8, 0.5, -0.1), (0.6, -0.78, -0.1), (0, 0.1, -1), (0.8, 0.3, -0.4))

    def pose(t):
        p = keyed(t, (0, descanso), (0.2, salta, 'sai'), (0.34, salta), (0.48, urra, 'suave'), (0.76, urra), (1, descanso))
        if 0.4 < t < 0.82:
            k = smooth((t - 0.4) / 0.1) * smooth((0.84 - t) / 0.1)
            p.add({'cabeca': (2 * k * treme(t, (1, 150)), 0, 5 * k * treme(t, (1, 110))), 'mandibula': (5 * k * treme(t, (1, 170)), 0, 0), 'peito': (0, 0, 1.6 * k * treme(t, (1, 130)))})
        return p
    return pose


def morte(b, pile):
    descanso = chaves(b)[0]
    dura = Pose({**base(b), 'quadril': (-4, 0, 0), 'tronco': (-12, 6, 4), 'peito': (-16, 8, 6), 'cabeca': (-26, 10, 16), 'mandibula': (44, 0, 0), 'bracoE': (-50, 0, -60), 'antebracoE': (-80, 0, 0), 'dedosE': (30, 0, 0), 'bracoD': (-10, 0, 40), 'antebracoD': (-20, 0, 0), 'maoD': (10, 0, 0)}, {'quadril': (0, -0.05, -0.04)})
    plant(b, dura, aberto(b), None, {'E': -14, 'D': 16})
    joelho = Pose({**base(b), 'quadril': (4, 0, 0), 'tronco': (16, 4, -4), 'peito': (18, 4, -4), 'cabeca': (22, 0, 20), 'mandibula': (18, 0, 0), 'bracoE': (-10, 0, -12), 'antebracoE': (-14, 0, 0), 'bracoD': (-6, 0, 22), 'antebracoD': (-8, 0, 0), 'maoD': (-40, 0, 0), 'coxaE': (-20, 0, -8), 'canelaE': (106, 0, 0), 'peE': (40, 0, 0), 'coxaD': (-12, 0, 10), 'canelaD': (102, 0, 0), 'peD': (40, 0, 0), 'panoE': (-14, 0, -4), 'panoD': (-8, 0, 4), 'panoT': (14, 0, 0)}, {'quadril': (0, -0.42, 0)})
    bruco = Pose({'quadril': (84, 0, 4), 'tronco': (4, 0, 4), 'peito': (-6, 6, 4), 'cabeca': (-18, 46, 6), 'mandibula': (16, 0, 0), 'bracoE': (-150, 0, -26), 'antebracoE': (-34, 0, 0), 'dedosE': (20, 0, 0), 'bracoD': (-96, 0, 40), 'antebracoD': (-8, 0, 0), 'maoD': (4, 0, -78), 'coxaE': (2, 0, -12), 'canelaE': (6, 0, 0), 'peE': (44, 0, 0), 'coxaD': (-12, 0, 12), 'canelaD': (26, 0, 0), 'peD': (38, 0, 0), 'panoT': (4, 0, 0), 'panoE': (10, 0, -8), 'panoD': (10, 0, 6)}, {'quadril': (0, -0.7, 0.1)})
    settle(b, pile, joelho, 'quadril', 0.0, soltos)
    segura(b, joelho, (0.5, 0.05, 0.42), (0.1, -0.86, 0.5), (0, 0.5, -0.86), (0.8, 0.1, -0.6))
    settle(b, pile, bruco, 'quadril', 0.0, soltos)
    cai = settle(b, pile, blend(joelho, bruco, 0.55), 'quadril', 0.03, soltos)
    segura(b, cai, (0.62, 0.12, 0.95), (0.3, -0.3, 0.9), (-0.8, -0.5, 0.1), (0.8, 0.4, 0.2))
    segura(b, bruco, (0.86, 0.045, 1.42), (0.42, -0.03, 0.9), (-0.9, 0.02, 0.42), (0.8, 0.5, 0.2))

    def pose(t):
        p = keyed(t, (0, descanso), (0.1, dura, 'sai'), (0.22, dura), (0.36, joelho, 'entra'), (0.5, joelho), (0.6, cai, 'entra'), (0.66, bruco, 'reto'), (0.7, blend(bruco, cai, 0.05), 'sai'), (0.75, bruco, 'entra'), (1, bruco))
        if 0.08 < t < 0.24: p.add({'peito': (2 * treme(t, (1, 170)), 0, 2 * treme(t, (1, 130))), 'cabeca': (3 * treme(t, (1, 190)), 0, 0)})
        return p
    return pose


def estoura(b):
    descanso = chaves(b)[0]
    pes = aberto(b, (-0.05, 0, 0.02), (0.05, 0, -0.02))
    dobra = Pose({**base(b), 'quadril': (12, 0, 0), 'tronco': (24, 0, -4), 'peito': (26, 0, -4), 'cabeca': (18, 0, 14), 'mandibula': (10, 0, 0), 'bracoE': (-46, 40, 0), 'antebracoE': (-96, 0, 0), 'dedosE': (40, 0, 0)}, {'quadril': (0, -0.16, 0)})
    plant(b, dobra, pes, None, {'E': -16, 'D': 16})
    segura(b, dobra, (0.4, 0.06, 0.34), (0.05, -0.95, 0.34), (0, 0.3, -1))
    abre_ = Pose({**base(b), 'quadril': (-5, 0, 0), 'tronco': (-10, 0, 0), 'peito': (-14, 0, 0), 'cabeca': (-24, 0, 6), 'mandibula': (60, 0, 0), 'bracoE': (-30, 0, -104), 'antebracoE': (-30, 0, 0), 'maoE': (-30, 0, 0), 'dedosE': (-24, 0, 0), 'bracoD': (-26, 0, 98), 'antebracoD': (-20, 0, 0), 'maoD': (-20, 0, 0)}, {'quadril': (0, 0.0, 0.02)}, {'cachoA': 1.5, 'cachoB': 1.7, 'cachoC': 1.7})
    plant(b, abre_, {e: v + vec(0, 0.05, 0) for e, v in pes.items()}, {'E': 34, 'D': 34}, {'E': -16, 'D': 16})

    def pose(t):
        p = keyed(t, (0, descanso), (0.2, dobra, 'sai'), (0.34, dobra), (0.62, abre_, 'suave'), (1, abre_))
        k = smooth((t - 0.15) / 0.7)
        p.add({'peito': (2.6 * k * treme(t, (1, 210)), 2 * k * treme(t, (1, 170)), 2.4 * k * treme(t, (1, 140))), 'cabeca': (4 * k * treme(t, (1, 230)), 0, 5 * k * treme(t, (1, 160))), 'bracoE': (0, 0, 3 * k * treme(t, (1, 190))), 'bracoD': (0, 0, 3 * k * treme(t, (1, 220)))}, None, {'cachoA': 1 + 0.05 * k * treme(t, (1, 120)), 'cachoB': 1 + 0.05 * k * treme(t, (1, 140))})
        return p
    return pose


def filme(b, look='a'):
    medidas(b)
    pile = junta(b, look)
    f = Filme(b)
    f.clip('parado', 5.0, parado(b), True)
    f.clip('minerar', 2.1, minerar(b), True, 0, [(0.57, 'bate')])
    f.clip('fundido', 5.6, fundido(b), True, 0, [(0.55, 'range')])
    f.clip('cavar', 2.3, minerar(b, 0.17, 1.08, 0.3), True, 0, [(0.57, 'bate')])
    f.clip('andar', 1.25, passo(b, 0.98, 4, 0.08, 0.64, 0.0, False), True, 0.98, [(0.03, 'passo'), (0.53, 'arrasta')])
    f.clip('correr', 0.7, passo(b, 1.75, 22, 0.15, 0.46, 0.03, True), True, 1.75, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('golpe', 1.15, golpe(b), False, 0, [(0.755, 'crava')])
    f.clip('preso', 1.35, preso(b), False, 0, [(0.12, 'range'), (0.3, 'range'), (0.52, 'range'), (0.66, 'arranca')])
    f.clip('solta', 0.55, solta(b))
    f.clip('varrida', 1.05, varrida(b))
    f.clip('alerta', 1.1, alerta(b), False, 0, [(0.42, 'urra')])
    f.clip('morte', 2.5, morte(b, pile), False, 0, [(0.35, 'joelho'), (0.66, 'cai')])
    f.clip('estoura', 0.95, estoura(b))
    return f, pile


if __name__ == '__main__':
    wanted = [a[1:] for a in sys.argv if a.startswith('+')]
    b = mineiro(('a',) if wanted else ('a', 'b', 'c'))
    f, pile = filme(b)
    f.export('mineiro_cristal')
    for name in wanted: f.strip(pile, 'min_' + name, name, 8, 1.25 if name not in ('golpe', 'preso', 'minerar', 'varrida', 'morte') else 1.75, 62, (1900, 460), 60, 0.95)
