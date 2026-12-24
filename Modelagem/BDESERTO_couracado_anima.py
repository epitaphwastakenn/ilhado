from BDESERTO_anima import *
from BDESERTO_couracado import *

loose = ('maoE', 'maoD', 'garraE', 'garraD', 'escudoE', 'escudoD', 'testa', 'antebracoE', 'antebracoD')


def rests(b): return {e: b.at('pe' + e).copy() for _, e in lados}


def plant(b, p, spots=None, rolls=None, heels=None, yaw=6):
    spots = spots or rests(b)
    for q, e in lados: paw(b, p, e, spots[e], (rolls or {}).get(e, 0), q * yaw, (heels or {}).get(e, 0))
    return p


def sacs(w, k=0.05): return {name: 1 + k * math.sin(w + i * 2.1) for i, name in enumerate(('sacoA', 'sacoE', 'sacoD'))}


def tusks(k): return {'garraE': (0, 26 * k, 0), 'garraD': (0, -26 * k, 0)}


def parado(b):
    def pose(t):
        w = t * math.tau
        peek = curve(t, (0.42, 0), (0.48, 1), (0.66, 1), (0.74, 0))
        p = Pose({'quadril': (1.5 * math.sin(w), 0, 1.6 * math.sin(w)), 'tronco': (2 * math.sin(w), 0, -1.2 * math.sin(w)), 'peito': (2.5 * math.sin(w), 4 * peek * math.sin(t * 40) * 0.3, 0), 'cabeca': (3 * math.sin(w), 0, 0), **tusks(0.3 + 0.3 * math.sin(w * 3)), **abre(0.02 + 0.02 * math.sin(w) + 0.16 * peek)}, {'quadril': (0.015 * math.sin(w), -0.02 + 0.016 * math.sin(w), 0)}, sacs(w * 2, 0.07))
        return plant(b, p)
    return pose


def passada(b, stride, duty, lift, sway, lean, bob, shut=0.03):
    def pose(t):
        w = t * math.tau
        p = Pose({'quadril': (lean * 0.5 + 2 * math.sin(w * 2), 5 * math.sin(w), -sway * math.cos(w)), 'tronco': (lean * 0.3, -4 * math.sin(w), sway * 0.6 * math.cos(w)), 'peito': (lean * 0.2 - 1.5 * math.sin(w * 2 + 0.5), -4 * math.sin(w), sway * 0.7 * math.cos(w)), 'cabeca': (-3 * math.sin(w * 2), 0, 0), **tusks(0.3), **abre(shut + 0.02 * math.sin(w * 2 + 1), 1.2 * math.sin(w * 2))}, {'quadril': (0.045 * math.cos(w), bob[0] + bob[1] * math.cos(w * 2 + 0.6), 0)}, sacs(w * 2, 0.05))
        spots, rolls, heels = {}, {}, {}
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            if u < duty:
                s = u / duty
                z, y = (0.5 - s) * duty * stride, 0.0
                rolls[e], heels[e] = curve(s, (0, -8), (0.15, 0), (0.7, 0), (1, 26)), curve(s, (0, -8), (0.5, 0), (1, 16))
            else:
                s = (u - duty) / (1 - duty)
                z, y = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride)), lift * math.sin(math.pi * s ** 0.85)
                rolls[e], heels[e] = curve(s, (0, 26), (0.4, 30), (0.85, -10), (1, -8)), curve(s, (0, 16), (0.45, 4), (1, -8))
            spots[e] = b.at('pe' + e) + vec(-q * 0.04, y + max(0, rolls[e]) * 0.0016, z)
        return plant(b, p, spots, rolls, heels)
    return pose


def investida(b, stride):
    def pose(t):
        w = t * math.tau
        rise = curve(t, (0, 0.0), (0.2, -0.03), (0.45, 0.09), (0.7, 0.07), (1, 0.0))
        pitch = curve(t, (0, 26), (0.25, 30), (0.5, 16), (0.75, 20), (1, 26))
        p = Pose({'quadril': (pitch * 0.7, 0, 0), 'tronco': (pitch * 0.25, 0, 0), 'peito': (-pitch * 0.25, 0, 3 * math.sin(w)), **tusks(0.1), **abre(0.0), 'testa': (4, 0, 0)}, {'quadril': (0, rise, 0)}, sacs(w, 0.1))
        spots, rolls, heels = {}, {}, {}
        duty = 0.4
        for i, (q, e) in enumerate(lados):
            u = (t - 0.14 * i) % 1.0
            if u < duty:
                s = u / duty
                z, y, rolls[e], heels[e] = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -8), (0.3, 0), (0.6, 0), (1, 34)), curve(s, (0, -6), (1, 26))
            else:
                s = (u - duty) / (1 - duty)
                z, y = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride)), 0.26 * math.sin(math.pi * s ** 0.85)
                rolls[e], heels[e] = curve(s, (0, 34), (0.4, 44), (0.85, -14), (1, -8)), curve(s, (0, 26), (0.5, 6), (1, -6))
            spots[e] = b.at('pe' + e) + vec(-q * 0.05, y + max(0, rolls[e]) * 0.0016, z)
        return plant(b, p, spots, rolls, heels)
    return pose


def preparo(b):
    rest = Pose(abre(0.02), {'quadril': (0, -0.02, 0)})
    roar = Pose({'quadril': (-16, 0, 0), 'tronco': (-10, 0, 0), 'peito': (-8, 0, 0), 'cabeca': (-14, 0, 0), **tusks(1.7), **abre(1.0)}, {'quadril': (0, 0.03, -0.12)}, {'sacoA': 1.18, 'sacoE': 1.18, 'sacoD': 1.18})
    low = Pose({'quadril': (22, 0, 0), 'tronco': (8, 0, 0), 'peito': (-4, 0, 0), **tusks(0.1), **abre(0.0), 'testa': (4, 0, 0)}, {'quadril': (0, -0.16, -0.14)}, {'sacoA': 1.1, 'sacoE': 1.1, 'sacoD': 1.1})
    def pose(t):
        p = keyed(t, (0, rest), (0.26, roar, 'sai'), (0.56, roar), (0.72, low, 'entra'), (1, low))
        k = smooth((t - 0.2) / 0.1) * (1 - smooth((t - 0.52) / 0.1))
        s = math.sin(t * 150)
        p.add({'cabeca': (2.5 * k * s, 0, 0), 'testa': (3 * k * s, 0, 0), 'peito': (0, 0, 1.2 * k * s)})
        spots, rolls = rests(b), {}
        if t > 0.68:
            u = ((t - 0.68) / 0.32 * 1.5) % 1.0
            e = 'D' if (t - 0.68) / 0.32 * 1.5 < 1 else 'E'
            spots[e] = spots[e] + vec(0, 0.09 * max(0, math.sin(math.pi * u)), -0.2 * math.sin(math.pi * u))
            rolls[e] = 20 * math.sin(math.pi * u)
        return plant(b, p, spots, rolls)
    return pose


def pancada(b):
    rest = Pose(abre(0.02), {'quadril': (0, -0.02, 0)})
    rear = Pose({'quadril': (-24, 0, 0), 'tronco': (-14, 0, 0), 'peito': (-12, 0, 0), 'cabeca': (-6, 0, 0), **tusks(1.6), 'testa': (-66, 0, 0), 'bracoE': (-66, -34, -48), 'bracoD': (-66, 34, 48), 'antebracoE': (-22, -24, 0), 'antebracoD': (-22, 24, 0)}, {'quadril': (0, 0.07, -0.16)}, {'sacoA': 1.15, 'sacoE': 1.15, 'sacoD': 1.15})
    slam = Pose({'quadril': (30, 0, 0), 'tronco': (16, 0, 0), 'peito': (14, 0, 0), 'cabeca': (-24, 0, 0), **tusks(0.2), 'testa': (6, 0, 0), 'bracoE': (-26, 4, 0), 'bracoD': (-26, -4, 0), 'antebracoE': (10, 0, 0), 'antebracoD': (10, 0, 0)}, {'quadril': (0, -0.16, 0.2)}, {'sacoA': 0.86, 'sacoE': 0.86, 'sacoD': 0.86})
    stuck = slam.copy().add({'peito': (-3, 0, 0)}, {'quadril': (0, 0.02, 0)})
    def pose(t):
        p = keyed(t, (0, rest), (0.3, rear, 'sai'), (0.42, rear), (0.5, slam, 'entra'), (0.56, stuck, 'sai'), (0.76, stuck), (1, rest))
        if 0.28 < t < 0.44: p.add({'bracoE': (2 * math.sin(t * 130), 0, 0), 'bracoD': (2 * math.sin(t * 130), 0, 0)})
        if 0.58 < t < 0.76: p.add({'peito': (1.5 * math.sin(t * 110), 0, 1.5 * math.sin(t * 90)), 'bracoE': (0, 2 * math.sin(t * 120), 0), 'bracoD': (0, 2 * math.sin(t * 120), 0)})
        k = smooth((t - 0.42) / 0.08) * (1 - smooth((t - 0.76) / 0.2))
        home = rests(b)
        return plant(b, p, {'E': home['E'] + vec(0, 0, 0.16 * k), 'D': home['D'] + vec(0, 0, -0.12 * k)}, {'D': 12 * k})
    return pose


def giro(b):
    rest = Pose(abre(0.02), {'quadril': (0, -0.02, 0)})
    coil = Pose({'quadril': (6, 34, 0), 'tronco': (8, 22, 0), 'peito': (6, 18, 0), **tusks(0.6), 'testa': (-12, 0, 0), 'bracoE': (0, 14, 6), 'bracoD': (6, 30, 22), 'antebracoD': (0, 20, 0)}, {'quadril': (0, -0.14, 0)}, {'sacoA': 1.1})
    whirl = Pose({'quadril': (8, 0, 0), 'tronco': (6, -16, 0), 'peito': (4, -14, 0), **tusks(1.0), 'testa': (-20, 0, 0), 'bracoE': (0, -30, -34), 'bracoD': (-4, 52, 40), 'antebracoE': (0, -14, 0), 'antebracoD': (0, 34, 0)}, {'quadril': (0, -0.1, 0)})
    def pose(t):
        p = keyed(t, (0, rest), (0.34, coil, 'sai'), (0.44, coil), (0.54, whirl, 'suave'), (0.76, whirl), (1, rest))
        turn = curve(t, (0.42, 0), (0.8, 1)) * -360.0
        p.turns['quadril'] = euler(0, turn) @ p.turns.get('quadril', np.eye(3))
        hub = b.at('quadril') * vec(1, 0, 1) + vec(0, 0, 0.12)
        p.moves['quadril'] = p.moves.get('quadril', vec(0, 0, 0)) + euler(0, turn) @ hub - hub
        spots, rolls = {}, {}
        for i, (q, e) in enumerate(lados):
            hop = max(0, math.sin((t - 0.42) / 0.38 * math.tau * 1.5 + math.pi * i)) if 0.42 < t < 0.8 else 0
            spots[e] = euler(0, turn) @ (b.at('pe' + e) + vec(0, 0, 0.12)) - vec(0, 0, 0.12) + vec(0, 0.1 * hop, 0)
            rolls[e] = 14 * hop
        for q, e in lados: paw(b, p, e, spots[e], rolls[e], turn + q * 6, 0, euler(0, turn) @ vec(q * 0.3, 0.1, 1))
        return p
    return pose


def tonto(b):
    rest = Pose(abre(0.02), {'quadril': (0, -0.02, 0)})
    crash = Pose({'quadril': (-20, 0, 4), 'tronco': (-14, 0, 4), 'peito': (-10, 0, 6), 'cabeca': (-24, 0, 0), **tusks(1.8), **abre(0.7)}, {'quadril': (0, -0.02, -0.24)}, {'sacoA': 1.2, 'sacoE': 1.2, 'sacoD': 1.2})
    slump = Pose({'quadril': (20, 0, -4), 'tronco': (20, 0, -4), 'peito': (18, 0, 6), 'cabeca': (16, 0, 0), **tusks(0.9), 'testa': (-44, 0, 0), 'bracoE': (-18, -40, -30), 'bracoD': (-12, 42, 34), 'antebracoE': (0, -22, 0), 'antebracoD': (0, 26, 0)}, {'quadril': (0, -0.3, -0.12)})
    def pose(t):
        p = keyed(t, (0, rest), (0.07, crash, 'sai'), (0.22, slump, 'suave'), (0.82, slump), (1, rest))
        k = smooth((t - 0.2) / 0.08) * (1 - smooth((t - 0.76) / 0.14))
        w = t * math.tau * 3
        p.add({'peito': (3 * k * math.sin(w), 0, 5 * k * math.cos(w)), 'cabeca': (6 * k * math.sin(w + 1), 9 * k * math.sin(w), 0), 'testa': (6 * k * math.sin(w), 0, 0)}, None, sacs(w * 2, 0.12 * k))
        return plant(b, p)
    return pose


def estouro(b):
    rest = Pose(abre(0.02), {'quadril': (0, -0.02, 0)})
    arch = Pose({'quadril': (-18, 0, 5), 'tronco': (-18, 0, 4), 'peito': (-20, 6, 6), 'cabeca': (-20, 0, 0), **tusks(1.9), **abre(0.8)}, {'quadril': (0, 0.04, 0.1)})
    bent = Pose({'quadril': (18, 0, -3), 'tronco': (14, 0, 0), 'peito': (12, 0, -4), 'cabeca': (6, 0, 0), **tusks(0.6), **abre(0.3)}, {'quadril': (0, -0.2, 0)})
    def pose(t):
        p = keyed(t, (0, rest), (0.13, arch, 'sai'), (0.3, arch), (0.52, bent), (0.68, bent), (1, rest))
        if 0.1 < t < 0.36: p.add({'cabeca': (4 * math.sin(t * 140), 0, 0), 'testa': (5 * math.sin(t * 130), 0, 0)})
        return plant(b, p)
    return pose


def morte(b, pile):
    rest = plant(b, Pose(abre(0.02), {'quadril': (0, -0.02, 0)}))
    arch = plant(b, Pose({'quadril': (-20, 0, 3), 'tronco': (-18, 0, 4), 'peito': (-18, 0, 5), 'cabeca': (-24, 0, 0), **tusks(2.0), **abre(1.1)}, {'quadril': (0, 0.05, -0.08)}))
    sway = plant(b, Pose({'quadril': (6, 8, -9), 'tronco': (8, 6, -8), 'peito': (10, 0, -10), 'cabeca': (12, 0, 0), **tusks(0.8), 'testa': (-30, 0, 0), 'bracoE': (6, -20, -14), 'bracoD': (4, 46, 36), 'antebracoD': (0, 20, 0)}, {'quadril': (-0.05, -0.16, 0.02)}))
    kneel = Pose({'quadril': (18, 0, 6), 'tronco': (20, 0, 4), 'peito': (20, 0, 4), 'cabeca': (20, 0, 0), **tusks(0.6), 'testa': (-26, 0, 0), 'bracoE': (-22, -30, -30), 'bracoD': (-22, 30, 30), 'coxaE': (-30, 0, -10), 'coxaD': (-30, 0, 10), 'canelaE': (58, 0, 0), 'canelaD': (58, 0, 0), 'tarsoE': (-28, 0, 0), 'tarsoD': (-28, 0, 0), 'peE': (34, 0, 0), 'peD': (34, 0, 0)}, {'quadril': (0, -0.5, 0.05)})
    down = Pose({'quadril': (54, 0, 10), 'tronco': (16, 0, 5), 'peito': (6, 0, 5), 'cabeca': (10, 0, 0), **tusks(0.0), 'testa': (-86, 0, 8), 'bracoE': (-52, -36, -58), 'bracoD': (-40, 40, 62), 'antebracoE': (-6, -30, 0), 'antebracoD': (-6, 34, 0), 'coxaE': (-2, 0, -18), 'coxaD': (-10, 0, 20), 'canelaE': (44, 0, 0), 'canelaD': (58, 0, 0), 'tarsoE': (-10, 0, 0), 'tarsoD': (-20, 0, 0), 'peE': (44, 0, 0), 'peD': (40, 0, 0)}, {'quadril': (0, -0.7, 0.2)}, {'sacoA': 0.8, 'sacoE': 0.8, 'sacoD': 0.8})
    def pose(t):
        p = keyed(t, (0, rest), (0.1, arch, 'sai'), (0.24, arch), (0.4, sway), (0.52, kneel, 'entra'), (0.6, kneel), (0.72, down, 'entra'), (1, down))
        if 0.08 < t < 0.26: p.add({'cabeca': (4 * math.sin(t * 150), 0, 0), 'testa': (4 * math.sin(t * 140), 0, 0)})
        fade = 1 - 0.45 * smooth((t - 0.5) / 0.4)
        p.add(None, None, {'sacoA': fade, 'sacoE': fade, 'sacoD': fade})
        return settle(b, pile, p, 'quadril', 0.0, loose) if t > 0.44 else p
    return pose


def filme(b):
    pile = joined(b)
    f = Filme(b)
    f.clip('parado', 4.4, parado(b), True)
    f.clip('andar', 1.25, passada(b, 1.35, 0.64, 0.12, 5, 8, (-0.05, 0.022)), True, 1.35, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('investida', 0.46, investida(b, 3.4), True, 3.4, [(0.05, 'passo'), (0.2, 'passo')], 48)
    f.clip('preparo', 1.15, preparo(b))
    f.clip('pancada', 2.1, pancada(b))
    f.clip('giro', 1.7, giro(b), False, 0, (), 45)
    f.clip('tonto', 2.8, tonto(b))
    f.clip('estouro', 1.3, estouro(b))
    f.clip('morte', 3.0, morte(b, pile), False, 0, [(0.52, 'joelho'), (0.72, 'cai')])
    return f, pile


if __name__ == '__main__':
    b = completo()
    f, pile = filme(b)
    f.export('couracado')
    if '-sai' in sys.argv: b.finish()
    for name in [a[1:] for a in sys.argv if a.startswith('+')]: f.strip(pile, 'cou_' + name, name, 8, 2.35, 56, (1900, 420), 60, 0.95)
