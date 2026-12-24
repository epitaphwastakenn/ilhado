from BDESERTO_anima import *
from BDESERTO_parasita import *

soft_ = ('cauda1', 'cauda2', 'cauda3', 'cauda4', 'petalaA', 'petalaE', 'petalaD')
feet = {e: vec(q * 0.21, 0.035, 0.03) for q, e in lados}


def petals(k, wobble=0.0):
    side = {e: spin(np.cross((0, 0, 1), (q * math.sin(math.radians(120)), math.cos(math.radians(120)), 0)), 60 * k + wobble) for q, e in lados}
    return {'petalaA': (-62 * k + wobble, 0, 0), 'petalaE': side['E'], 'petalaD': side['D']}


def tail(wave, lift=0.0, side=0.0, amp=9.0, lag=0.9):
    return {'cauda%d' % (i + 1): (lift * (1.0 - 0.2 * i) + math.sin(wave * math.tau - lag * i) * amp * 0.5, side + math.sin(wave * math.tau - lag * i + 0.6) * amp, 0) for i in range(4)}


def arms(up=0.0, out=0.0, fold=0.0):
    return {'bracoE': (-up, -out, 0), 'bracoD': (-up, out, 0), 'ganchoE': (-fold, 0, 0), 'ganchoD': (-fold, 0, 0)}


def stand(b, turns=None, moves=None, scales=None, heel=0.0):
    p = Pose(turns, moves, scales)
    for q, e in lados: paw(b, p, e, feet[e], 0, 0, heel)
    return p


def parado(b):
    def pose(t):
        w, c = math.sin(t * math.tau), math.cos(t * math.tau)
        look_ = curve(t, (0, 0), (0.12, 0), (0.18, 22), (0.42, 22), (0.48, -18), (0.72, -18), (0.8, 0), (1, 0))
        nod = curve(t, (0.18, 0), (0.24, -9), (0.4, -6), (0.5, 8), (0.6, 8), (0.74, 0), (1, 0))
        return stand(b, {**petals(0.05 + 0.03 * w), 'quadril': (2 * w, 0, 0), 'peito': (-2 * w - 3, look_ * 0.25, 0), 'cabeca': (nod, look_ * 0.75, look_ * 0.35), **tail(t, 4 + 3 * w, 0, 7), **arms(4 * w, 0, -6 * c)}, {'quadril': (0, 0.012 * w - 0.012, 0)}, {'bolsa': 1 + 0.06 * c})
    return pose


def correr(b, stride):
    def pose(t):
        air = curve(t, (0.2, 0), (0.5, 1), (0.8, 0))
        rise = curve(t, (0, -0.035), (0.1, -0.05), (0.3, 0.05), (0.5, 0.18), (0.72, 0.08), (0.88, 0.0), (1, -0.035))
        pitch = curve(t, (0, 8), (0.12, 10), (0.32, -24), (0.5, -6), (0.75, 20), (0.9, 14), (1, 8))
        p = Pose({**petals(0.1 + 0.12 * air), 'quadril': (pitch, 0, 0), 'tronco': (curve(t, (0, -8), (0.3, 10), (0.6, -4), (0.85, -14), (1, -8)), 0, 0), 'peito': (curve(t, (0, -6), (0.3, 8), (0.6, 0), (1, -6)), 0, 0), 'cabeca': (-pitch * 0.8 + 4, 0, 0), **arms(20 + 25 * air, 12 * air, -10 - 30 * air), **{'cauda%d' % (i + 1): (-pitch * 0.55 + 14 * math.sin(math.tau * (t - 0.1 * i)), 0, 0) for i in range(4)}}, {'quadril': (0, rise, 0)}, {'bolsa': 1 - 0.1 * air})
        duty = 0.34
        for i, (q, e) in enumerate(lados):
            u = (t - 0.045 * i) % 1.0
            if u < duty:
                s = u / duty
                z, y, roll, heel = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -6), (0.25, 0), (0.6, 0), (1, 34)), curve(s, (0, 4), (0.4, 0), (1, 30))
            else:
                s = (u - duty) / (1 - duty)
                z = curve(s, (0, -0.5 * duty * stride), (0.25, -0.27), (0.75, 0.24), (1, 0.5 * duty * stride))
                y = curve(s, (0, 0.0), (0.25, 0.12), (0.5, 0.21), (0.75, 0.13), (1, 0.0))
                roll = curve(s, (0, 34), (0.3, 52), (0.6, 8), (0.85, -22), (1, -6))
                heel = curve(s, (0, 30), (0.35, 34), (0.7, -14), (1, 4))
            paw(b, p, e, feet[e] + vec(0, y + max(0, roll) * 0.0009, z), roll, 0, heel)
        return p
    return pose


def andar(b, stride):
    def pose(t):
        w = t * math.tau
        p = Pose({**petals(0.06 + 0.03 * math.sin(w * 2)), 'quadril': (2 + 2.5 * math.sin(w * 2), 5 * math.sin(w), -4 * math.cos(w)), 'tronco': (-2, -4 * math.sin(w), 3 * math.cos(w)), 'peito': (-3 * math.sin(w * 2 + 0.6), -3 * math.sin(w), 0), 'cabeca': (4 - 7 * math.sin(w * 2 + 0.9), 9 * math.sin(w * 0.5 * 2 + 0.4), 5 * math.sin(w)), **arms(6 + 6 * math.sin(w), 3, -8), **tail(t, 5, 0, 12)}, {'quadril': (0.018 * math.cos(w), 0.006 + 0.014 * math.cos(w * 2 + 0.5), 0)}, {'bolsa': 1 + 0.05 * math.sin(w * 2)})
        duty = 0.6
        for i, (q, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            if u < duty:
                s = u / duty
                z, y, roll, heel = (0.5 - s) * duty * stride, 0.0, curve(s, (0, -8), (0.18, 0), (0.7, 0), (1, 30)), curve(s, (0, -8), (0.5, 0), (1, 22))
            else:
                s = (u - duty) / (1 - duty)
                z, y = curve(s, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride)), 0.075 * math.sin(math.pi * s ** 0.8)
                roll, heel = curve(s, (0, 30), (0.4, 40), (0.8, -12), (1, -8)), curve(s, (0, 22), (0.35, 6), (0.7, -16), (1, -8))
            paw(b, p, e, feet[e] + vec(-q * 0.05, y + max(0, roll) * 0.0008, z), roll, 0, heel)
        return p
    return pose


def bote(b):
    rest = stand(b, {**petals(0.05)})
    low = Pose({**petals(0.34), 'quadril': (-14, 0, 0), 'tronco': (8, 0, 0), 'peito': (4, 0, 0), 'cabeca': (6, 0, 0), **arms(-20, 8, 30), 'cauda1': (22, 0, 0), 'cauda2': (18, 0, 0), 'cauda3': (12, 0, 0)}, {'quadril': (0, -0.17, -0.1)}, {'bolsa': 1.25})
    def pose(t):
        shake = math.sin(t * 70) * smooth((t - 0.4) / 0.6)
        p = keyed(t, (0, rest), (0.45, low, 'sai'), (1, low)).add({'quadril': (0, 1.6 * shake, 0), 'cauda2': (0, 7 * shake, 0), 'cauda3': (0, 10 * shake, 0), 'petalaA': (-10 * abs(shake), 0, 0)})
        for q, e in lados: paw(b, p, e, feet[e], 0, 0, curve(t, (0, 0), (0.5, -10), (1, -12)))
        return p
    return pose


def voo(b):
    legs = lambda k: {'coxaE': (62 * k, 0, -6), 'coxaD': (62 * k, 0, 6), 'canelaE': (-40 * k, 0, 0), 'canelaD': (-40 * k, 0, 0), 'tarsoE': (46 * k, 0, 0), 'tarsoD': (46 * k, 0, 0), 'peE': (30 * k, 0, 0), 'peD': (30 * k, 0, 0)}
    start = Pose({**petals(0.4), 'quadril': (-24, 0, 0), 'tronco': (6, 0, 0), 'cabeca': (10, 0, 0), **arms(10, 10, 0), **legs(1.0), 'cauda1': (10, 0, 0)})
    full = Pose({**petals(1.12), 'quadril': (-30, 0, 0), 'tronco': (-8, 0, 0), 'peito': (-8, 0, 0), 'cabeca': (14, 0, 0), **arms(58, 34, 40), **legs(0.75), 'cauda1': (16, 0, 0), 'cauda2': (8, 0, 0)}, None, {'bolsa': 1.2})
    grab = Pose({**petals(1.0), 'quadril': (-46, 0, 0), 'tronco': (10, 0, 0), 'peito': (6, 0, 0), 'cabeca': (22, 0, 0), **arms(30, 26, 10), 'coxaE': (-34, 0, -14), 'coxaD': (-34, 0, 14), 'canelaE': (10, 0, 0), 'canelaD': (10, 0, 0), 'cauda1': (24, 0, 0), 'cauda2': (16, 0, 0)}, None, {'bolsa': 1.2})
    return lambda t: keyed(t, (0, start), (0.3, full, 'sai'), (0.62, full), (1, grab)).add({'cauda3': (0, 12 * math.sin(t * 9), 0)})


def preso(b):
    def pose(t):
        beat = max(0.0, math.sin(t * math.tau * 2)) ** 2
        w = math.sin(t * math.tau)
        return Pose({**petals(0.62 - 0.16 * beat, 4 * w), 'quadril': (4 * w, 0, 5 * w), 'tronco': (18 - 10 * beat, 0, 0), 'peito': (14 - 10 * beat, 0, 0), 'cabeca': (10 + 14 * beat, 4 * w, 0), **arms(20 + 8 * beat, 24, -14 * beat), 'coxaE': (-58 + 5 * w, -10, -26), 'coxaD': (-58 - 5 * w, 10, 26), 'canelaE': (16, 0, 0), 'canelaD': (16, 0, 0), 'tarsoE': (22, 0, 0), 'tarsoD': (22, 0, 0), **{'cauda%d' % (i + 1): (12 + 10 * math.sin(math.tau * (t * 2 - 0.13 * i)), 16 * math.sin(math.tau * (t - 0.12 * i)), 0) for i in range(4)}}, None, {'bolsa': (1.25 + 0.35 * beat, 1.35 + 0.45 * beat, 1.2 + 0.25 * beat)})
    return pose


def tonto(b, pile):
    over = Pose({**petals(0.4), 'quadril': (8, 0, 172), 'tronco': (14, 0, 0), 'peito': (14, 0, 0), 'cabeca': (34, 14, 0), **arms(30, 30, 30), 'cauda1': (12, 10, 0), 'cauda2': (4, 14, 0), 'cauda3': (-10, 12, 0)}, {'quadril': (0, -0.2, 0)})
    rest = stand(b, {**petals(0.05)})
    def pose(t):
        kick = lambda s, f=0.0: math.sin(t * math.tau * 4.2 + f) * (1 - smooth((t - 0.45) / 0.2)) * s
        p = keyed(t, (0, over), (0.6, over), (0.86, rest), (1, rest))
        if t < 0.6: p.set({'coxaE': (-40 + kick(24), 0, -16), 'coxaD': (-40 + kick(24, 2.1), 0, 16), 'canelaE': (20 + kick(26, 1), 0, 0), 'canelaD': (20 + kick(26, 3.1), 0, 0), 'tarsoE': (18 + kick(20, 2), 0, 0), 'tarsoD': (18 + kick(20, 4), 0, 0)})
        p.add({'cabeca': (kick(7), kick(9, 1), 0), 'petalaA': (kick(12, 2), 0, 0)})
        return settle(b, pile, p, 'quadril', 0.0, soft_) if t < 0.86 else p
    return pose


def bicada(b):
    rest = stand(b, {**petals(0.05)})
    back = stand(b, {**petals(0.5), 'quadril': (-16, 0, 0), 'tronco': (-8, 0, 0), 'peito': (-10, 0, 0), 'cabeca': (-6, 0, 0), **arms(50, 26, 30), 'cauda1': (12, 0, 0)}, {'quadril': (0, 0.02, -0.12)})
    snap = stand(b, {**petals(0.0), 'quadril': (10, 0, 0), 'tronco': (10, 0, 0), 'peito': (8, 0, 0), 'cabeca': (-14, 0, 0), **arms(-6, -10, -20), 'cauda1': (-16, 0, 0), 'cauda2': (-10, 0, 0)}, {'quadril': (0, -0.05, 0.16)})
    return lambda t: keyed(t, (0, rest), (0.42, back, 'sai'), (0.52, back), (0.62, snap, 'entra'), (0.74, snap), (1, rest))


def morte(b, pile):
    rest = stand(b, {**petals(0.05)})
    hit = stand(b, {**petals(0.9), 'quadril': (-30, 0, 14), 'tronco': (-14, 0, 0), 'peito': (-12, 0, 0), 'cabeca': (-30, 20, 0), **arms(70, 40, 40), 'cauda1': (30, 0, 0), 'cauda2': (24, 0, 0)}, {'quadril': (0, 0.05, -0.06)})
    side = Pose({**petals(0.75), 'quadril': (4, 0, 96), 'tronco': (12, 0, 0), 'peito': (14, 0, 6), 'cabeca': (22, 0, 14), **arms(24, 10, 40), 'coxaE': (-30, 0, 0), 'coxaD': (-8, 0, -8), 'canelaE': (36, 0, 0), 'canelaD': (22, 0, 0), 'tarsoE': (30, 0, 0), 'tarsoD': (10, 0, 0), 'cauda1': (16, -14, 0), 'cauda2': (20, -4, 0), 'cauda3': (18, 6, 0)}, {'quadril': (0, -0.25, 0)}, {'bolsa': 0.75})
    curl = Pose({**petals(0.42), 'quadril': (4, 0, 98), 'tronco': (20, 0, 0), 'peito': (22, 0, 4), 'cabeca': (34, 0, 10), **arms(36, 0, 64), 'coxaE': (-62, 0, 0), 'coxaD': (-46, 0, -4), 'canelaE': (62, 0, 0), 'canelaD': (56, 0, 0), 'tarsoE': (52, 0, 0), 'tarsoD': (40, 0, 0), 'peE': (40, 0, 0), 'peD': (34, 0, 0), 'cauda1': (34, -18, 0), 'cauda2': (40, -2, 0), 'cauda3': (38, 8, 0), 'cauda4': (30, 6, 0)}, {'quadril': (0, -0.25, 0)}, {'bolsa': (0.6, 0.35, 0.7)})
    def pose(t):
        p = keyed(t, (0, rest), (0.14, hit, 'sai'), (0.36, side, 'entra'), (0.5, side), (0.82, curl), (1, curl))
        if 0.36 < t < 0.8: p.add({'coxaE': (10 * math.sin(t * 60), 0, 0), 'cabeca': (6 * math.sin(t * 47), 0, 0), 'petalaA': (8 * math.sin(t * 52), 0, 0)}, k=1 - (t - 0.36) / 0.44)
        return settle(b, pile, p, 'quadril', 0.0, soft_) if t > 0.14 else p
    return pose


def filme(b):
    pile = joined(b)
    f = Filme(b)
    f.clip('parado', 4.2, parado(b), True)
    f.clip('andar', 0.7, andar(b, 0.85), True, 0.85, [(0.02, 'passo'), (0.52, 'passo')])
    f.clip('correr', 0.42, correr(b, 1.75), True, 1.75, [(0.02, 'passo')], 48)
    f.clip('bote', 0.5, bote(b))
    f.clip('voo', 0.6, voo(b))
    f.clip('preso', 1.1, preso(b), True, 0, [(0.12, 'suga'), (0.62, 'suga')])
    f.clip('tonto', 1.5, tonto(b, pile))
    f.clip('bicada', 0.62, bicada(b))
    f.clip('morte', 1.5, morte(b, pile), False, 0, [(0.36, 'cai')])
    return f, pile


if __name__ == '__main__':
    b = parasita()
    f, pile = filme(b)
    f.export('parasita')
    wanted = [a[1:] for a in sys.argv if a.startswith('+')]
    for name in wanted: f.strip(pile, 'par_' + name, name, 8, 1.05, 62, (1900, 420), 60, 0.35)
