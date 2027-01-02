from GADO_tinta import *

ladosF, ladosT = ('FE', 'FD'), ('TE', 'TD')


def passada(count, phases, duty, stride, lift, fold, body, reach=(0, 0), land=0, drop=-13, curl=26):
    out = []
    for i in range(count):
        t = i / count
        pose = body(t)
        for leg, start in phases.items():
            j = 0 if leg[0] == 'F' else 1
            p = (t - start) % 1.0
            shift, roll = passo(p, duty[j], stride, lift[j], fold[j], land, reach[j])
            pose.feet[leg] = pose.feet.get(leg, vec(0, 0, 0)) + shift
            pose.pitch[leg] = pose.pitch.get(leg, 0.0) + roll
            if p < duty[j]: pose.pitch[leg + 'q'] = drop * math.sin(math.pi * p / duty[j])
            else: pose.pitch[leg + 'q'] = curl * math.sin(math.pi * min(1.0, (p - duty[j]) / (1 - duty[j]) * 1.25))
            if j == 0: pose.turns['ombro' + leg] = (-22 * shift[2] / max(0.3, stride * duty[0]), 0, 0)
        out.append(pose)
    return out


def rabo(f, t, lift=0.0, sway=8.0, cycles=1, curl=0.0, lag=0.1):
    n = sum(1 for b in f.bones if b.startswith('cauda'))
    return {'cauda%d' % (i + 1): (lift * (1.0 if i == 0 else 0.35) + curl * i, sway * (0.6 + 0.5 * i) * onda(t, cycles, -lag * i), 0) for i in range(n)}


def orelhas(t, back=0.0, flick=0.0, seed=0.0):
    a = flick * max(0.0, onda(t, 2, seed)) ** 6
    b = flick * max(0.0, onda(t, 2, seed + 0.37)) ** 6
    return dict(orelhaE=(back, a, 0), orelhaD=(back, -b, 0))


def boca_no_chao(f, c, high, body=None):
    bone, point = f.data['boca']
    def make(a):
        pose = (body or Pose()).copy()
        one, two = c['baixa']
        return pose.plus(pescoco=(a * one, 0, 0), pescoco2=(a * two, 0, 0), cabeca=(min(0.0, c['focinho'] - a), 0, 0))
    best = None
    for a in np.arange(0, 190, 1.0):
        y = f.world(make(a), bone, point)[1]
        if best is None or abs(y - high) < best[0]: best = (abs(y - high), a)
        if y <= high: break
    print('BOCA', f.name, 'alvo %.2f erro %.3f angulo %d' % (high, best[0], best[1]))
    return make(best[1]), best[1]


def quadrupede(f, c, extra=None):
    k, L = c['k'], c.get('leve', 1.0)
    f.data['k'] = k
    top = f.bones['corpo'][0][1]
    base = c.get('base', {})

    def parado(t):
        b, s = onda(t, 2), onda(t)
        turns = dict(base)
        turns.update(corpo=(0, 0, 0.5 * s), peito=(-0.5 * b, 0, -0.3 * s), quadril=(0.3 * b, 0, -0.7 * s), pescoco=(1.5 * b + 2, 5 * s, 0), pescoco2=(1.2 * b, 4 * onda(t, 1, -0.05), 0), cabeca=(-2 * b, 6 * onda(t, 1, 0.07), 2 * s), mandibula=(c.get('mastiga', 0) * (0.5 + 0.5 * onda(t, 5)), 0, 0))
        turns.update(rabo(f, t, 0, c.get('cauda', 9), 2))
        turns.update(orelhas(t, 0, 26))
        return Pose((0.008 * k * s, 0.003 * k * b - 0.004 * k, 0), turns)

    f.clip('parado', c.get('calmo', 4.0), [parado(i / 32) for i in range(32)], True)

    w = c['andar']
    def andando(t):
        a, bob = onda(t, 1, 0.05), onda(t, 2, 0.1)
        turns = dict(base)
        turns.update(corpo=(0.5 * bob, 0, 1.3 * a), peito=(0.7 * bob, 2.2 * a, -1.5 * a), quadril=(-0.7 * bob, -2.5 * a, 1.8 * a), pescoco=(5 + w.get('aceno', 3) * bob, -2 * a, 0), pescoco2=(2 + w.get('aceno', 3) * 0.6 * onda(t, 2, 0.04), -1.5 * a, 0), cabeca=(-5 - w.get('aceno', 3) * 1.1 * onda(t, 2, 0.02), 0, 0))
        turns.update(rabo(f, t, 4, c.get('cauda', 9) * 1.0))
        turns.update(orelhas(t, -4 + 4 * bob, 0))
        return Pose((0.012 * k * a, -0.012 * k + 0.012 * k * bob, 0), turns)

    f.clip('andar', w['passo'] / w['v'], passada(28, dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74), (0.62, 0.63), w['passo'], (w['sobe'] * 1.1, w['sobe']), (62, 46), andando, w.get('alcance', (0.0, 0.0))), True, w['passo'])

    if 'trotar' in c:
        q = c['trotar']
        def trotando(t):
            a, bob = onda(t), onda(t, 2, 0.07)
            turns = dict(base)
            turns.update(corpo=(0, 0, 1.0 * a), peito=(0.8 * bob, 1.5 * a, -0.8 * a), quadril=(-0.8 * bob, -1.5 * a, 1.0 * a), pescoco=(-3 + 1.5 * bob, 0, 0), pescoco2=(2 + 1.5 * bob, 0, 0), cabeca=(3 - 2.5 * bob, 0, 0))
            turns.update(rabo(f, t, 14 + 4 * bob, 5))
            turns.update(orelhas(t, 4 * bob, 0))
            return Pose((0, 0.03 * k * onda(t, 2, 0.02) + 0.005 * k, 0), turns)
        f.clip('trotar', q['passo'] / q['v'], passada(28, dict(TE=0.0, FD=0.02, TD=0.5, FE=0.52), (0.37, 0.39), q['passo'], (q['sobe'] * 1.15, q['sobe']), (82, 62), trotando, q.get('alcance', (0.04 * k, 0.0)), 0, -20), True, q['passo'])

    r = c['correr']
    phases, duty = r.get('ordem', dict(TE=0.0, TD=0.115, FE=0.36, FD=0.485)), r.get('apoio', (0.2, 0.215))
    def correndo(t):
        p = math.cos(math.tau * (t - 0.47))
        rise = math.cos(math.tau * (t - 0.86))
        tuck = math.cos(math.tau * (t + 0.04))
        m = r.get('balanco', 1.0)
        turns = dict(base)
        turns.update(corpo=(4.6 * m * p, 0, 1.2 * onda(t, 1, 0.1)), peito=(2.5 * m * tuck, 0, 0), quadril=(-9 * m * tuck + 1, 0, 0), pescoco=(r.get('pescoco', 16) + 5 * m * math.cos(math.tau * (t - 0.5)), 0, 0), pescoco2=(r.get('pescoco', 16) * 0.35 + 4 * m * math.cos(math.tau * (t - 0.54)), 0, 0), cabeca=(-r.get('pescoco', 16) * 0.8 - 7 * m * math.cos(math.tau * (t - 0.5)), 0, 0), mandibula=(3, 0, 0))
        turns.update(rabo(f, t, r.get('rabo', 46) + 9 * math.cos(math.tau * (t - 0.3)), 5))
        turns.update(orelhas(t, r.get('orelha', -32), 0))
        return Pose((0, (r.get('salto', 0.05) * rise - r.get('baixa', 0.03)) * k, 0), turns)
    f.clip('correr', r['passo'] / r['v'], passada(32, phases, duty, r['passo'], r['sobe'], (100, 84), correndo, r.get('alcance', (0.12 * k, 0.06 * k)), 0, -24, 40), True, r['passo'])

    spread = dict(FE=(0, 0, 0.2 * k * c.get('abre', 1)), FD=(0, 0, -0.1 * k * c.get('abre', 1)))
    stance = Pose((0, -c.get('desce', 0.03) * k, 0.03 * k), dict(base), spread)
    stance = stance.plus(peito=(c.get('abaixa', 5), 0, 0), corpo=(c.get('abaixa', 5) * 0.5, 0, 0))
    graze, angle = boca_no_chao(f, c, 0.035 * max(k, 0.5), stance)
    lifted, _ = boca_no_chao(f, c, 0.16 * max(k, 0.4), stance)
    def comendo(t):
        pull = max(0.0, math.sin(math.tau * 2 * t)) ** 4
        pose = blend(graze, lifted, 0.5 * pull)
        sweep = onda(t)
        pose = pose.plus(pescoco=(0, 3 * sweep, 0), pescoco2=(0, 4 * sweep, 0), cabeca=(4 * pull, 4 * onda(t, 1, 0.1), 3 * sweep), mandibula=(3 + 6 * (0.5 + 0.5 * onda(t, 9)), 0, 0), corpo=(0.3 * onda(t, 2), 0, 0))
        pose.turns.update(rabo(f, t, 0, c.get('cauda', 9) * 1.3, 2))
        pose.turns.update(orelhas(t, -6, 30, 0.2))
        return pose
    f.clip('comer', c.get('come', 4.4), [comendo(i / 44) for i in range(44)], True)

    d = c['deita']
    lay = dict(base)
    lay.update(d['ossos'])
    def descansando(t):
        b, s = onda(t, 2), onda(t)
        pose = Pose((d.get('lado', 0.0), d['alto'] - top, 0), lay, None, d.get('inclina', (0, 0, 0)), None, None, 1.0)
        pose = pose.plus(corpo=(0, 0, 0), peito=(-0.7 * b, 0, 0), pescoco=(1.5 * b, 4 * s, 0), pescoco2=(1 * b, 5 * s, 0), cabeca=(-1.5 * b, 5 * onda(t, 1, 0.08), 0), mandibula=(c.get('mastiga', 0) * (0.5 + 0.5 * onda(t, 6)), 0, 0))
        for n, v in rabo(f, t, 0, 5).items(): pose = pose.plus(**{n: v})
        pose.turns.update(orelhas(t, 0, 26, 0.1))
        return pose
    f.clip('descansar', 5.0, [descansando(i / 40) for i in range(40)], True)

    solto = parado(0)
    fraco = Pose((0.03 * k, -0.2 * k, 0.03 * k), {**base, 'corpo': (7, 0, -7), 'peito': (5, 0, -3), 'pescoco': (-8, -8, 0), 'cabeca': (-14, 0, -6), 'mandibula': (12, 0, 0)}, dict(FE=(-0.08 * k, 0, 0.14 * k), FD=(0.1 * k, 0, -0.1 * k), TD=(0.05 * k, 0, 0.1 * k)))
    flat = {**base, 'pescoco': (20, 0, 4), 'pescoco2': (4, 0, 3), 'cabeca': (4, 0, 8), 'mandibula': (8, 0, 0), 'pernaFE': (-18, 0, 5), 'canelaFE': (22, 0, 0), 'pataFE': (20, 0, 0), 'pernaFD': (-34, 0, -6), 'canelaFD': (48, 0, 0), 'pataFD': (20, 0, 0), 'pernaTE': (8, 0, 4), 'joelhoTE': (-6, 0, 0), 'canelaTE': (4, 0, 0), 'pataTE': (16, 0, 0), 'pernaTD': (-16, 0, -5), 'joelhoTD': (20, 0, 0), 'canelaTD': (-14, 0, 0), 'pataTD': (24, 0, 0), 'cauda1': (8, 0, 0), **c.get('morto', {})}
    half = c['meia']
    queda, quica = deitado(f, 1, half, flat), deitado(f, 1, half + 0.045 * k, {**flat, 'pescoco': (4, 0, -6), 'cabeca': (-6, 0, -4)}, (0, 0, -4))
    f.clip('morrer', c.get('cai', 1.9), keyed([(0, solto), (0.35, fraco, quick), (0.6, fraco), (1.1, queda, heavy), (1.24, quica, quick), (1.42, queda, heavy), (c.get('cai', 1.9), queda)], c.get('cai', 1.9), 44))
    if extra: extra(f, c, solto)
    return f
