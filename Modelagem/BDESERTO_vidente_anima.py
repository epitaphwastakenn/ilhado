from BDESERTO_anima import *
from BDESERTO_vidente import *

loose = ('manto1', 'manto2', 'manto3', 'manto1b', 'manto2b', 'manto3b', 'fitaE', 'fitaD', 'dedosE', 'dedosD', 'golaA', 'golaE', 'golaD', 'antebracoE', 'antebracoD', 'maoE', 'maoD')


def rests(b): return {e: b.at('pe' + e).copy() for _, e in lados}


def horns(k): return {'aroE': (0, 8 * k, 13 * k), 'aroD': (0, -8 * k, -13 * k)}


def collar(k): return {'golaA': (-26 * k, 0, 0), 'golaE': (-12 * k, 0, 24 * k), 'golaD': (-12 * k, 0, -24 * k)}


def hang(w, k=1.0): return {**{'manto%d' % i: (3 * k * math.sin(w + i), 0, 3 * k * math.sin(w * 1 + i * 2)) for i in (1, 2, 3)}, 'fitaE': (4 * k * math.sin(w), 0, 0), 'fitaD': (4 * k * math.sin(w + 1), 0, 0)}


def pair_(name, x, y, z): return {name + 'E': (x, -y, -z), name + 'D': (x, y, z)}


def plant(b, p, spots=None, rolls=None, heels=None, yaw=8):
    spots = spots or rests(b)
    for q, e in lados: paw(b, p, e, spots[e], (rolls or {}).get(e, 0), q * yaw, (heels or {}).get(e, 0))
    return p


def parado(b):
    def pose(t):
        w = t * math.tau
        tilt = curve(t, (0, 0), (0.1, 0), (0.15, 24), (0.42, 24), (0.47, -14), (0.7, -14), (0.76, 0), (1, 0))
        turn = curve(t, (0, 0), (0.1, 0), (0.15, -18), (0.42, -18), (0.47, 22), (0.7, 22), (0.76, 0), (1, 0))
        fingers = math.sin(w * 3)
        p = Pose({'quadril': (2, 0, 1.5 * math.sin(w)), 'tronco': (3 + 1.5 * math.sin(w * 2), 0, 0), 'peito': (4 - 2 * math.sin(w * 2), turn * 0.15, 0), 'pescoco': (6, turn * 0.2, 0), 'nuca': (2, turn * 0.3, tilt * 0.3), 'cabeca': (-8, turn * 0.4, tilt * 0.7), **horns(0.25 + 0.3 * math.sin(w * 2)), **collar(0.12 * math.sin(w * 2)), **pair_('braco', 4 + 3 * math.sin(w), 0, 5), **pair_('antebraco', -24 - 4 * math.sin(w), 0, -4), **pair_('mao', -8 + 6 * fingers, 0, 0), **pair_('dedos', -10 - 8 * fingers, 0, 0), **hang(w), 'olho': (0, 0, t * 120)}, {'quadril': (0.012 * math.sin(w), -0.035 + 0.01 * math.sin(w * 2), 0), 'olho': (0, 0.012 * math.sin(w * 2), 0)}, {'olho': 1 + 0.05 * math.sin(w * 4)})
        return plant(b, p)
    return pose


def andar(b, stride):
    def pose(t):
        w = t * math.tau
        thrust = 0.055 * (2 * ((t * 2) % 1.0) - 1) if (t * 2) % 1.0 < 0.72 else 0.055 * (0.44 - 0.44 * 2 * smooth(((t * 2) % 1.0 - 0.72) / 0.28)) / 0.44
        p = Pose({'quadril': (5 + 2 * math.sin(w * 2), 7 * math.sin(w), -3.5 * math.cos(w)), 'tronco': (4, -6 * math.sin(w), 2 * math.cos(w)), 'peito': (5 - 2 * math.sin(w * 2), -7 * math.sin(w), 1.5 * math.cos(w)), 'pescoco': (10 - 90 * thrust, 3 * math.sin(w), 0), 'nuca': (4 + 60 * thrust, 3 * math.sin(w), 0), 'cabeca': (-16 + 40 * thrust, 0, 3 * math.sin(w)), **horns(0.2), **collar(0.15 * math.sin(w * 2)), 'bracoE': (2 + 17 * math.sin(w), 0, -5), 'bracoD': (2 - 17 * math.sin(w), 0, 5), 'antebracoE': (-30 + 9 * math.sin(w - 0.6), 0, 4), 'antebracoD': (-30 - 9 * math.sin(w - 0.6), 0, -4), 'maoE': (-6 + 8 * math.sin(w - 1.2), 0, 0), 'maoD': (-6 - 8 * math.sin(w - 1.2), 0, 0), **pair_('dedos', -14, 0, 0), **hang(w, 1.8)}, {'quadril': (0.022 * math.cos(w), -0.06 + 0.022 * math.cos(w * 2 + 0.7), 0)})
        spots, rolls, heels = {}, {}, {}
        duty = 0.58
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            if u < duty:
                s = u / duty
                z, y = (0.5 - s) * duty * stride, 0.0
                rolls[e], heels[e] = curve(s, (0, -10), (0.16, 0), (0.68, 0), (1, 34)), curve(s, (0, -12), (0.5, 0), (1, 20))
            else:
                s = (u - duty) / (1 - duty)
                z = curve(s, (0, -0.5 * duty * stride), (0.35, -0.12 * stride), (0.72, 0.24 * stride), (1, 0.5 * duty * stride))
                y = 0.2 * math.sin(math.pi * s ** 0.82)
                rolls[e], heels[e] = curve(s, (0, 34), (0.35, 62), (0.75, 6), (1, -10)), curve(s, (0, 20), (0.35, 12), (0.75, -16), (1, -12))
            spots[e] = b.at('pe' + e) + vec(-q * 0.045, y + max(0, rolls[e]) * 0.0009, z)
        return plant(b, p, spots, rolls, heels, 4)
    return pose


def carga(b):
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **horns(0.2), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)})
    cup = Pose({'quadril': (-3, 0, 0), 'tronco': (-6, 0, 0), 'peito': (-9, 0, 0), 'pescoco': (-6, 0, 0), 'nuca': (10, 0, 0), 'cabeca': (2, 0, 0), **horns(1.35), **collar(1.0), **pair_('braco', -96, 26, 22), **pair_('antebraco', -78, 0, 10), **pair_('mao', 24, 0, 0), **pair_('dedos', 16, 0, 0), 'manto1': (10, 0, 8), 'manto2': (14, 0, 0), 'manto3': (10, 0, -8)}, {'quadril': (0, 0.05, -0.03)}, {'olho': 1.75})
    def pose(t):
        p = keyed(t, (0, rest), (0.42, cup, 'sai'), (1, cup))
        k = smooth((t - 0.25) / 0.6)
        s = math.sin(t * 95)
        p.add({**pair_('braco', 1.6 * s * k, 0, 0), **pair_('mao', 5 * s * k, 0, 0), 'cabeca': (1.2 * s * k, 0, 0), 'olho': (0, 0, 420 * t * t)}, None, {'olho': (1 + 0.42 * t) * (1 + 0.07 * s * k)})
        up = smooth(t / 0.4)
        return plant(b, p, {e: b.at('pe' + e) + vec(0, 0.012 * up, 0) for _, e in lados}, {e: 16 * up for _, e in lados}, {e: 10 * up for _, e in lados})
    return pose


def disparo(b):
    cup = carga(b)(1.0)
    push = Pose({'quadril': (12, 0, 0), 'tronco': (13, 0, 0), 'peito': (14, 0, 0), 'pescoco': (14, 0, 0), 'nuca': (6, 0, 0), 'cabeca': (-34, 0, 0), **horns(-0.35), **collar(1.4), **pair_('braco', -116, -6, 8), **pair_('antebraco', -8, 0, 0), **pair_('mao', -34, 0, 0), **pair_('dedos', 34, 0, 0), 'manto1': (24, 0, 0), 'manto2': (28, 0, 0), 'manto3': (24, 0, 0)}, {'quadril': (0, -0.09, 0.1), 'olho': (0, 0, 0.12)}, {'olho': 0.35})
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **horns(0.2), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)}, {'olho': 0.9})
    def pose(t):
        p = keyed(t, (0, cup), (0.16, push, 'entra'), (0.42, push), (1, rest))
        up = 1 - smooth(t / 0.14)
        return plant(b, p, {'E': b.at('peE') + vec(0, 0.012 * up, 0.16 * smooth(t / 0.16) * (1 - smooth((t - 0.5) / 0.4))), 'D': b.at('peD') + vec(0, 0.012 * up, -0.1 * smooth(t / 0.16) * (1 - smooth((t - 0.5) / 0.4)))}, {e: 16 * up for _, e in lados})
    return pose


folded = {'quadril': (16, 0, 0), 'tronco': (24, 0, 0), 'peito': (26, 0, 0), 'pescoco': (30, 0, 0), 'nuca': (20, 0, 0), 'cabeca': (-50, 0, 0), **horns(-1.0), **collar(-0.6), **pair_('braco', -58, -40, -12), **pair_('antebraco', -96, -20, 0), **pair_('mao', -30, 0, 0), **pair_('dedos', -40, 0, 0), 'manto1': (-14, 0, 0), 'manto2': (-14, 0, 0), 'manto3': (-14, 0, 0)}


def sumir(b):
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)})
    shut = Pose(folded, {'quadril': (0, -0.2, 0)}, {'olho': 2.1})
    return lambda t: plant(b, keyed(t, (0, rest), (0.6, shut, 'entra'), (1, shut)))


def surgir(b):
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **horns(0.2), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)})
    shut = Pose(folded, {'quadril': (0, -0.2, 0)}, {'olho': 2.1})
    wide = Pose({'quadril': (-6, 0, 0), 'tronco': (-8, 0, 0), 'peito': (-12, 0, 0), 'pescoco': (-8, 0, 0), 'cabeca': (8, 0, 0), **horns(1.2), **collar(1.2), **pair_('braco', -20, 0, 62), **pair_('antebraco', -30, 0, 10), **pair_('dedos', 20, 0, 0), 'manto1': (20, 0, 10), 'manto2': (24, 0, 0), 'manto3': (20, 0, -10)}, {'quadril': (0, 0.02, 0)}, {'olho': 1.3})
    return lambda t: plant(b, keyed(t, (0, shut), (0.2, shut), (0.5, wide, 'sai'), (0.62, wide), (1, rest)))


def pulso(b):
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **horns(0.2), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)})
    shut = Pose({**folded, **horns(-0.6)}, {'quadril': (0, -0.24, -0.04)}, {'olho': 1.9})
    burst = Pose({'quadril': (-8, 0, 0), 'tronco': (-12, 0, 0), 'peito': (-18, 0, 0), 'pescoco': (-14, 0, 0), 'nuca': (-6, 0, 0), 'cabeca': (10, 0, 0), **horns(1.6), **collar(1.8), **pair_('braco', -34, 0, 92), **pair_('antebraco', -10, 0, 8), **pair_('mao', 24, 0, 0), **pair_('dedos', 30, 0, 0), 'manto1': (30, 0, 20), 'manto2': (40, 0, 0), 'manto3': (30, 0, -20)}, {'quadril': (0, 0.04, 0.02)}, {'olho': 0.6})
    def pose(t):
        p = keyed(t, (0, rest), (0.4, shut, 'sai'), (0.5, shut), (0.58, burst, 'entra'), (0.74, burst), (1, rest))
        if 0.3 < t < 0.52: p.add({'peito': (2 * math.sin(t * 170), 0, 0), 'cabeca': (0, 0, 3 * math.sin(t * 150))})
        return plant(b, p)
    return pose


def tonto(b):
    rest = Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **horns(0.2), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)})
    snap = Pose({'quadril': (-14, 10, 6), 'tronco': (-16, 6, 4), 'peito': (-18, 8, 0), 'pescoco': (-24, 0, 10), 'nuca': (-16, 0, 14), 'cabeca': (-20, 20, 24), **horns(1.4), **collar(-0.5), 'bracoE': (-70, 0, -60), 'bracoD': (-30, 0, 80), **pair_('antebraco', -50, 0, 0), **pair_('dedos', 30, 0, 0)}, {'quadril': (0, -0.08, -0.1)}, {'olho': 0.4})
    sag = Pose({'quadril': (22, 0, -4), 'tronco': (20, 0, 0), 'peito': (20, 0, 0), 'pescoco': (24, 0, 0), 'nuca': (14, 0, 0), 'cabeca': (8, 0, -16), **horns(-0.9), **collar(-1.0), 'bracoE': (-84, -34, 6), 'bracoD': (-20, 0, 14), 'antebracoE': (-118, -24, 0), 'antebracoD': (-20, 0, 0), **pair_('dedos', -16, 0, 0)}, {'quadril': (0, -0.3, 0)}, {'olho': 0.55})
    def pose(t):
        p = keyed(t, (0, rest), (0.1, snap, 'sai'), (0.3, sag, 'suave'), (0.74, sag), (1, rest))
        k = smooth((t - 0.22) / 0.1) * (1 - smooth((t - 0.7) / 0.2))
        w = t * math.tau * 2.4
        p.add({'peito': (0, 5 * k * math.sin(w), 4 * k * math.cos(w)), 'cabeca': (6 * k * math.sin(w * 1.3), 0, 12 * k * math.sin(w)), 'bracoD': (0, 0, 8 * k * math.sin(w))}, None, {'olho': 1 + 0.25 * k * math.sin(t * 90)})
        return plant(b, p)
    return pose


def morte(b, pile):
    rest = plant(b, Pose({'peito': (4, 0, 0), 'cabeca': (-8, 0, 0), **pair_('braco', 4, 0, 5), **pair_('antebraco', -24, 0, -4)}, {'quadril': (0, -0.035, 0)}))
    arch = plant(b, Pose({'quadril': (-16, 0, 0), 'tronco': (-20, 0, 0), 'peito': (-24, 0, 0), 'pescoco': (-22, 0, 0), 'nuca': (-10, 0, 0), 'cabeca': (-6, 0, 0), **horns(1.9), **collar(2.0), **pair_('braco', -20, 0, 104), **pair_('antebraco', -14, 0, 0), **pair_('mao', 20, 0, 0), **pair_('dedos', 40, 0, 0), 'manto1': (24, 0, 20), 'manto2': (30, 0, 0), 'manto3': (24, 0, -20)}, {'quadril': (0, 0.03, -0.04)}, {'olho': 2.6}))
    legs = {'coxaE': (-34, 0, -14), 'canelaE': (96, 0, 0), 'tarsoE': (-20, 0, 0), 'peE': (30, 0, 0), 'coxaD': (-24, 0, 16), 'canelaD': (88, 0, 0), 'tarsoD': (-24, 0, 0), 'peD': (30, 0, 0)}
    knees = Pose({'quadril': (10, 0, 0), 'tronco': (16, 0, 0), 'peito': (18, 0, 0), 'pescoco': (26, 0, 0), 'nuca': (20, 0, 0), 'cabeca': (20, 0, 10), **horns(-1.3), **collar(-1.0), **pair_('braco', 10, 0, 12), **pair_('antebraco', -10, 0, 0), **legs, 'manto1': (30, 0, 0), 'manto2': (34, 0, 0), 'manto3': (30, 0, 0)}, {'quadril': (0, -0.55, 0)}, {'olho': 0.0})
    down = Pose({'quadril': (84, 0, 14), 'tronco': (4, 8, 0), 'peito': (-4, 10, 0), 'pescoco': (-6, 0, 16), 'nuca': (-4, 0, 14), 'cabeca': (22, 0, 18), **horns(-1.3), **collar(-1.0), 'bracoE': (-172, 0, -26), 'bracoD': (-6, 0, 30), 'antebracoE': (-10, 0, 0), 'antebracoD': (-8, 0, 8), **pair_('dedos', -8, 0, 0), 'coxaE': (-6, 0, -10), 'canelaE': (16, 0, 0), 'tarsoE': (20, 0, 0), 'peE': (40, 0, 0), 'coxaD': (-26, 0, 26), 'canelaD': (52, 0, 0), 'tarsoD': (-6, 0, 0), 'peD': (40, 0, 0), 'manto1': (4, 0, 0), 'manto2': (2, 0, 0), 'manto3': (4, 0, 0)}, {'quadril': (0, -0.95, 0)}, {'olho': 0.0})
    def pose(t):
        p = keyed(t, (0, rest), (0.16, arch, 'sai'), (0.34, arch), (0.37, arch.copy().set(None, None, {'olho': 0.0}), 'entra'), (0.52, knees, 'entra'), (0.66, knees), (0.8, down, 'entra'), (1, down))
        if 0.12 < t < 0.36:
            s, k = math.sin(t * 260), smooth((t - 0.12) / 0.1)
            p.add({'peito': (2.5 * s * k, 0, 0), 'cabeca': (3 * s * k, 0, 0), **pair_('braco', 0, 0, 3 * s * k)}, None, {'olho': 1 + 0.16 * s * k})
        return settle(b, pile, p, 'quadril', 0.0, loose) if t > 0.38 else p
    return pose


def filme(b):
    pile = joined(b)
    f = Filme(b)
    f.clip('parado', 5.2, parado(b), True)
    f.clip('andar', 1.1, andar(b, 1.7), True, 1.7, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('carga', 1.25, carga(b))
    f.clip('disparo', 0.75, disparo(b))
    f.clip('sumir', 0.36, sumir(b))
    f.clip('surgir', 0.6, surgir(b))
    f.clip('pulso', 1.1, pulso(b))
    f.clip('tonto', 1.9, tonto(b))
    f.clip('morte', 2.6, morte(b, pile), False, 0, [(0.52, 'joelho'), (0.8, 'cai')])
    return f, pile


if __name__ == '__main__':
    b = completo()
    f, pile = filme(b)
    f.export('vidente')
    if '-sai' in sys.argv: b.finish()
    for name in [a[1:] for a in sys.argv if a.startswith('+')]: f.strip(pile, 'vid_' + name, name, 8, 1.15, 58, (1900, 520), 60, 1.2)
