from BDESERTO_anima import *
from BDESERTO_cientista import *

loose = ('chicote1', 'chicote2', 'chicote3', 'chicote4', 'petalaA', 'petalaB', 'petalaC', 'flor', 'dedosE', 'panoE', 'panoD', 'panoT', 'panoG')


def base(b, w=0.0, k=0.3):
    return {'cabeca': (12 + 3 * math.sin(w), -8, 30 + 4 * math.sin(w * 1.0 + 1)), 'mandibula': (13 + 4 * math.sin(w + 2), 0, 3), 'tronco': (9, 0, -5), 'peito': (8, 0, -4), 'bracoE': (-16, 0, -7), 'antebracoE': (-30, 0, 0), 'maoE': (-6, 0, 0), 'bracoD': (8, 0, 9), 'antebracoD': (-6, 0, 0), **flor(b, k, 3 * math.sin(w * 2)), 'haste1': (4 * math.sin(w), 0, 3 * math.cos(w)), 'haste2': (5 * math.sin(w + 1), 6 * math.sin(w), 0), 'haste3': (6 * math.sin(w + 2), 8 * math.sin(w + 0.7), 0)}


def rests(b): return {e: b.at('pe' + e).copy() for _, e in lados}


def plant(b, p, spots=None, rolls=None, turns=None):
    spots = spots or rests(b)
    for q, e in lados: shoe(b, p, e, spots[e], (rolls or {}).get(e, 0), (turns or {}).get(e, q * 6))
    return skirt(p)


def skirt(p, back=0.0):
    pitch = {e: eulers(p.turns.get('coxa' + e, np.eye(3)))[0] for _, e in lados}
    p.turns.update({'pano' + e: euler(min(0, pitch[e]) * 0.82 + max(0, pitch[e]) * 0.25, 0, q * 3) for q, e in lados})
    p.turns['panoT'] = euler(max(0, *pitch.values()) * 0.8 + back)
    return p


def parado(b):
    def pose(t):
        w = t * math.tau
        jerk = curve(t, (0.4, 0), (0.44, 1), (0.52, 0.2), (0.56, 0.9), (0.66, 0))
        look_ = curve(t, (0, 0), (0.15, 26), (0.38, 26), (0.5, -22), (0.8, -22), (1, 0))
        p = Pose({**base(b, w, 0.3 + 0.08 * math.sin(w * 2))}, {'quadril': (0.028 * math.sin(w), -0.03 + 0.008 * math.sin(w * 2), 0.012 * math.sin(w))})
        p.add({'quadril': (3, 3 * math.sin(w), -2 * math.sin(w)), 'tronco': (2 * math.sin(w * 2), 0, 3 * math.sin(w)), 'cabeca': (10 * jerk, 0, -16 * jerk), 'haste3': (0, look_ * 0.5, 0), 'flor': (0, look_ * 0.5, 0), 'antebracoE': (-14 * jerk, 0, 0), 'chicote1': (3 * math.sin(w), 0, 5 * math.sin(w)), 'chicote2': (4 * math.sin(w - 0.8), 0, 7 * math.sin(w - 0.8)), 'chicote3': (8 + 6 * math.sin(w * 2 - 1.6), 0, 9 * math.sin(w - 1.6)), 'chicote4': (12 + 14 * math.sin(w * 2 - 2.2), 0, 9 * math.sin(w - 2.2))})
        spots = rests(b)
        spots['E'] = spots['E'] + vec(-0.03, 0, 0.06)
        spots['D'] = spots['D'] + vec(0.03, 0, -0.07)
        return plant(b, p, spots, None, {'E': -8, 'D': 24})
    return pose


def passo(b, stride, lean, lift, duty=0.62, drag=0.7, sway=0.05, wild=1.0):
    def pose(t):
        w = t * math.tau
        p = Pose({**base(b, w, 0.3 + 0.1 * math.sin(w))}, {'quadril': (sway * math.cos(w), -0.055 + 0.022 * math.cos(w * 2 + 0.6) - 0.03 * max(0, math.sin(w)) * drag, 0.02 * math.sin(w * 2))})
        p.add({'quadril': (lean * 0.4, 9 * math.sin(w), -5 * math.cos(w)), 'tronco': (lean * 0.3 + 3 * math.sin(w * 2), -7 * math.sin(w), 6 * math.cos(w)), 'peito': (lean * 0.3, -7 * math.sin(w), 3 * math.cos(w)), 'cabeca': (-lean * 0.55 + 7 * math.sin(w * 2 + 1.2), 6 * math.sin(w), 8 * math.sin(w + 0.8)), 'haste1': (-lean * 0.4, 0, 0), 'haste2': (6 * wild * math.sin(w * 2 + 0.4), 0, 5 * math.sin(w)), 'haste3': (8 * wild * math.sin(w * 2 - 0.3), 0, 6 * math.sin(w - 0.5)), 'bracoE': (22 * math.sin(w) * wild - lean * 0.4, 0, -4), 'antebracoE': (-8 - 10 * max(0, math.sin(w)), 0, 0), 'bracoD': (lean * 0.2 + 16 + 9 * math.sin(w + math.pi), 0, 4), 'chicote1': (14 + 5 * math.sin(w), 0, 6 * math.sin(w)), 'chicote2': (16 + 6 * math.sin(w - 0.7), 0, 8 * math.sin(w - 0.7)), 'chicote3': (18 + 7 * math.sin(w - 1.4), 0, 10 * math.sin(w - 1.4)), 'chicote4': (12 + 9 * math.sin(w - 2.1), 0, 12 * math.sin(w - 2.1))})
        spots, rolls = {}, {}
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            lame = e == 'D'
            home = b.at('pe' + e) + vec(q * 0.02, 0, 0)
            if u < duty:
                s = u / duty
                z, y, roll = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -14 if not lame else 4), (0.2, 0), (0.62, 0), (1, 30 if not lame else 16))
            else:
                s = (u - duty) / (1 - duty)
                z = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride))
                y = lift * (1 - drag * 0.75 if lame else 1) * math.sin(math.pi * s ** 0.85)
                roll = curve(s, (0, 30 if not lame else 16), (0.45, 28 if lame else 22), (0.85, -14 if not lame else 10), (1, -14 if not lame else 4))
            spots[e] = home + vec(0, y + max(0, roll) * 0.0017, z)
            rolls[e] = roll
        return plant(b, p, spots, rolls, {'E': -8, 'D': 26})
    return pose


def estica(k):
    down = vec(0.05, -1, 0.02)
    return {'chicote%d' % i: tuple(down * k * (0.5 if i == 1 else 1.0)) for i in range(1, 5)}


def lancar(b):
    spots = rests(b)
    spots['E'] = spots['E'] + vec(-0.02, 0, 0.16)
    spots['D'] = spots['D'] + vec(0.03, 0, -0.16)
    rest = Pose(base(b), {'quadril': (0, -0.03, 0)})
    wind = Pose({**base(b, 0, 0.72), 'quadril': (-4, 26, 0), 'tronco': (-12, 22, -4), 'peito': (-10, 18, -4), 'cabeca': (4, -40, 18), 'mandibula': (30, 0, 0), 'bracoE': (-46, 0, -30), 'antebracoE': (-50, 0, 0), 'bracoD': (52, 0, 36), 'antebracoD': (26, 0, 0), 'chicote1': (30, 0, 6), 'chicote2': (38, 0, 4), 'chicote3': (44, 0, 0), 'chicote4': (46, 0, 0), 'haste1': (-10, 14, 0), 'haste2': (-14, 0, 0), 'haste3': (-10, 0, 0)}, {'quadril': (0, -0.07, -0.09)})
    crack = Pose({**base(b, 0, 1.0), 'quadril': (12, -20, 0), 'tronco': (16, -18, 0), 'peito': (14, -16, 0), 'cabeca': (-22, 34, 10), 'mandibula': (34, 0, 0), 'bracoE': (30, 0, -26), 'antebracoE': (-26, 0, 0), 'bracoD': (-132, 10, 4), 'antebracoD': (-2, 0, 0), 'chicote1': (4, 0, 0), 'chicote2': (-3, 0, 2), 'chicote3': (3, 0, -2), 'chicote4': (-4, 0, 0), 'haste1': (14, 0, 0), 'haste2': (12, 0, 0), 'haste3': (8, 0, 0)}, {'quadril': (0, -0.09, 0.14), **estica(0.96)})
    limp = Pose({**base(b, 0, 0.4), 'quadril': (14, -12, 0), 'tronco': (18, -8, 0), 'peito': (14, -8, 0), 'cabeca': (4, 10, 26), 'bracoE': (10, 0, -14), 'bracoD': (-62, 0, 8), 'antebracoD': (-10, 0, 0), 'chicote1': (26, 0, 0), 'chicote2': (24, 0, 8), 'chicote3': (20, 0, 0), 'chicote4': (16, 0, 0)}, {'quadril': (0, -0.09, 0.12), **estica(0.2)})
    def pose(t):
        p = keyed(t, (0, rest), (0.34, wind, 'sai'), (0.46, wind), (0.54, crack, 'entra'), (0.62, crack), (0.76, limp, 'suave'), (1, rest))
        if 0.3 < t < 0.5:
            s = math.sin(t * 160)
            p.add({'bracoD': (2.5 * s, 0, 0), 'chicote2': (5 * s, 0, 0), 'flor': (4 * s, 0, 0)})
        step = curve(t, (0, 0), (0.3, 1), (0.8, 1), (1, 0))
        home = rests(b)
        return plant(b, p, {e: home[e] + (spots[e] - home[e]) * step + (vec(0, 0.05 * math.sin(math.pi * min(1, t / 0.3)), 0) if e == 'E' and t < 0.3 else 0) for _, e in lados}, {'D': 18 * step}, {'E': -4, 'D': 26})
    return pose


def garra(b):
    rest = Pose(base(b), {'quadril': (0, -0.03, 0)})
    back = Pose({**base(b, 0, 0.5), 'quadril': (0, -20, 0), 'tronco': (-6, -18, 4), 'peito': (-6, -16, 4), 'cabeca': (6, 30, 26), 'mandibula': (28, 0, 0), 'bracoE': (-128, 0, -34), 'antebracoE': (-46, 0, 0), 'maoE': (-26, 0, 0), 'dedosE': (-20, 0, 0), 'bracoD': (22, 0, 18)}, {'quadril': (0, -0.05, -0.05)})
    down = Pose({**base(b, 0, 0.9), 'quadril': (14, 24, 0), 'tronco': (18, 20, 0), 'peito': (16, 16, 0), 'cabeca': (-16, -30, 20), 'mandibula': (36, 0, 0), 'bracoE': (-48, 30, 14), 'antebracoE': (-12, 0, 0), 'maoE': (18, 0, 0), 'dedosE': (34, 0, 0), 'bracoD': (30, 0, 20), 'haste1': (20, 0, 0), 'haste2': (18, 0, 0)}, {'quadril': (0, -0.1, 0.12)})
    def pose(t):
        p = keyed(t, (0, rest), (0.42, back, 'sai'), (0.5, back), (0.6, down, 'entra'), (0.7, down), (1, rest))
        step = curve(t, (0.42, 0), (0.58, 1), (0.8, 1), (1, 0))
        home = rests(b)
        return plant(b, p, {'E': home['E'] + vec(0, 0.05 * math.sin(math.pi * step), 0.14 * step), 'D': home['D'] + vec(0, 0, -0.1 * step)}, {'D': 14 * step}, {'E': -4, 'D': 24})
    return pose


def lying(b, back):
    limp = {'chicote1': (4 if back else -4, 0, 12), 'chicote2': (6 if back else -6, 0, 16), 'chicote3': (24 if back else 10, 0, 14), 'chicote4': (58 if back else 40, 0, 16)}
    if back: return Pose({'quadril': (-88, 0, 0), 'tronco': (-2, 0, 3), 'peito': (-4, 4, 4), 'cabeca': (2, 34, 10), 'mandibula': (26, 0, 0), 'bracoE': (-6, 0, -58), 'antebracoE': (-20, 0, 0), 'bracoD': (0, 0, 42), 'antebracoD': (-4, 0, 6), **limp, 'coxaE': (-34, 0, -10), 'canelaE': (58, 0, 0), 'peE': (20, 0, 0), 'coxaD': (-3, 0, 14), 'canelaD': (6, 0, 0), 'peD': (28, 10, 0), 'haste1': (-14, 0, -8), 'haste2': (6, 0, -20), 'haste3': (10, 0, -20), 'flor': (20, 0, -20), 'panoT': (-24, 0, 0), 'panoE': (-20, 0, -14), 'panoD': (-8, 0, 14), **flor(b, 0.55)}, {'quadril': (0, -0.7, 0.1)}, {'flor': 0.92})
    return Pose({'quadril': (86, 0, 0), 'tronco': (4, 0, 4), 'peito': (-4, 0, 6), 'cabeca': (-14, 52, 0), 'mandibula': (10, 0, 0), 'bracoE': (-142, 0, -22), 'antebracoE': (-20, 0, 0), 'bracoD': (-120, 0, 30), 'antebracoD': (-10, 0, 0), **limp, 'coxaE': (-4, 0, -8), 'canelaE': (8, 0, 0), 'peE': (46, 0, 0), 'coxaD': (-10, 0, 16), 'canelaD': (24, 0, 0), 'peD': (40, 0, 0), 'haste1': (-30, 0, 0), 'haste2': (-20, 0, -10), 'haste3': (-16, 0, 0), 'panoT': (4, 0, 0), 'panoE': (12, 0, -6), 'panoD': (12, 0, 6), **flor(b, 0.4)}, {'quadril': (0, -0.7, -0.1)})


def morte(b, pile):
    rest = plant(b, Pose(base(b), {'quadril': (0, -0.03, 0)}))
    hit = plant(b, Pose({**base(b, 0, 1.05), 'quadril': (-14, 8, 0), 'tronco': (-18, 0, 6), 'peito': (-20, 0, 6), 'cabeca': (-30, 0, 20), 'mandibula': (40, 0, 0), 'bracoE': (-60, 0, -50), 'antebracoE': (-30, 0, 0), 'bracoD': (-40, 0, 50), 'haste1': (-30, 0, 20), 'haste2': (-30, 0, 20), 'haste3': (-24, 0, 14), 'chicote1': (-30, 0, 0), 'chicote2': (-40, 0, 0), 'chicote3': (-40, 0, 0)}, {'quadril': (0, -0.08, -0.06)}))
    down = lying(b, True)
    fall = blend(hit, down, 0.62)
    fall.set({'panoT': (-6, 0, 0), 'panoE': (-46, 0, -6), 'panoD': (-28, 0, 6), 'coxaE': (-58, 0, -8), 'canelaE': (72, 0, 0), 'coxaD': (-34, 0, 8), 'canelaD': (52, 0, 0), 'bracoE': (-96, 0, -44), 'bracoD': (-90, 0, 44)})
    bounce = blend(down, fall, 0.07)
    def pose(t):
        p = keyed(t, (0, rest), (0.12, hit, 'sai'), (0.28, fall, 'reto'), (0.38, down, 'reto'), (0.44, bounce, 'sai'), (0.5, down, 'entra'), (1, down))
        if t > 0.42:
            k = 1 - smooth((t - 0.42) / 0.5)
            p.add({'haste2': (0, 0, 9 * k * math.sin(t * 46)), 'chicote3': (0, 0, 14 * k * math.sin(t * 40)), 'chicote4': (0, 0, 18 * k * math.sin(t * 40 - 1)), 'petalaA': (8 * k * math.sin(t * 60), 0, 0)})
            for name, _ in petals_: p.turns[name] = slerp(p.turns[name], flor(b, 0.12)[name], smooth((t - 0.5) / 0.45))
        return settle(b, pile, p, 'quadril', 0.0, loose) if t > 0.13 else p
    return pose


def parto(b, pile):
    rest = plant(b, Pose(base(b), {'quadril': (0, -0.03, 0)}))
    knees = Pose({**base(b, 0, 0.5), 'quadril': (6, 0, 0), 'tronco': (22, 0, -8), 'peito': (26, 0, -8), 'cabeca': (34, 0, 26), 'mandibula': (20, 0, 0), 'bracoE': (-18, 0, -8), 'antebracoE': (-10, 0, 0), 'bracoD': (-14, 0, 10), 'coxaE': (-24, 0, -6), 'canelaE': (112, 0, 0), 'peE': (34, 0, 0), 'coxaD': (-14, 0, 10), 'canelaD': (104, 0, 0), 'peD': (36, 0, 0), 'panoE': (-22, 0, -4), 'panoD': (-14, 0, 4), 'panoT': (16, 0, 0), 'haste1': (-34, 0, 0), 'haste2': (-26, 0, 0), 'haste3': (-16, 0, 0), 'chicote3': (30, 0, 0), 'chicote4': (40, 0, 0)}, {'quadril': (0, -0.42, 0)})
    strain = knees.copy().set({'tronco': (8, 0, -6), 'peito': (4, 0, -6), 'cabeca': (30, 0, 44), 'haste1': (-30, 0, -10), 'haste2': (-18, 0, -8), 'haste3': (-6, 0, 0), **flor(b, 0.0), 'bracoE': (-30, 0, -40), 'bracoD': (-10, 0, 40)}, {'haste3': (0, 0.05, 0), 'flor': (0, 0.05, 0)}, {'flor': 1.22})
    torn = knees.copy().set({'tronco': (30, 0, -4), 'peito': (30, 0, -4), 'cabeca': (40, 0, 30), 'haste1': (30, 0, 14), 'haste2': (50, 0, 10), 'haste3': (50, 0, 0)}, None, {'flor': 0.02})
    down = lying(b, False).set({'haste1': (40, 0, 20), 'haste2': (50, 0, 10), 'haste3': (40, 0, 0)}, None, {'flor': 0.02})
    fall = blend(torn, down, 0.5)
    def pose(t):
        p = keyed(t, (0, rest), (0.17, knees, 'entra'), (0.26, knees), (0.46, strain, 'suave'), (0.5, strain), (0.515, torn, 'reto'), (0.6, torn), (0.7, fall, 'entra'), (0.78, down, 'reto'), (1, down))
        if 0.24 < t < 0.51:
            k = smooth((t - 0.24) / 0.2)
            s = math.sin(t * 190)
            p.add({'haste1': (0, 0, 5 * k * s), 'haste2': (4 * k * s, 0, 7 * k * math.sin(t * 150)), 'haste3': (0, 0, 9 * k * s), 'petalaA': (-9 * k * abs(s), 0, 0), 'cabeca': (4 * k * s, 0, 0), 'peito': (0, 0, 2 * k * s)}, None, {'flor': 1 + 0.08 * k * s})
        return settle(b, pile, p, 'quadril', 0.0, loose) if t > 0.06 else p
    return pose


def filme(b, look='a'):
    pile = joined(b, look)
    f = Filme(b)
    f.clip('parado', 4.6, parado(b), True)
    f.clip('andar', 1.15, passo(b, 1.15, 12, 0.075), True, 1.15, [(0.03, 'passo'), (0.53, 'arrasta')])
    f.clip('correr', 0.72, passo(b, 1.75, 26, 0.13, 0.5, 0.45, 0.06, 1.5), True, 1.75, [(0.03, 'passo'), (0.53, 'passo')])
    f.clip('chicote', 1.5, lancar(b), False, 0, [(0.46, 'estala')])
    f.clip('garra', 0.95, garra(b))
    f.clip('morte', 2.4, morte(b, pile), False, 0, [(0.38, 'cai')])
    f.clip('parto', 2.4, parto(b, pile), False, 0, [(0.16, 'joelho'), (0.78, 'cai')])
    return f, pile


if __name__ == '__main__':
    b = cientista(('a',) if any(a.startswith('+') for a in sys.argv) else ('a', 'b', 'c'))
    f, pile = filme(b)
    f.export('cientista')
    for name in [a[1:] for a in sys.argv if a.startswith('+')]: f.strip(pile, 'cie_' + name, name, 8 if name != 'chicote' else 9, 1.15 if name != 'chicote' else 1.5, 62, (1900, 420), 60, 0.95)
