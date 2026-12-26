from OCOS_capitao import *

eases['forte'] = lambda t: t ** 2.2
eases['freia'] = lambda t: 1 - (1 - t) ** 2.2
eases['mola'] = lambda t: 1 - math.exp(-5.2 * t) * math.cos(t * 8.4) if t < 1 else 1.0
repouso = de_lado
soltos = ('tabF1', 'tabF2', 'tabT1', 'tabT2', 'capa1', 'capa2', 'capa3', 'pluma1', 'pluma2', 'elo1', 'elo2', 'fraldaE', 'fraldaD', 'capaE1', 'capaE2', 'capaE3', 'capaE4', 'capaD1', 'capaD2', 'capaD3', 'capaD4', 'pano1', 'pano2', 'pano3', 'pano4', 'arma', 'haste', 'escudo')


def quadro(antes=None, **valores):
    out = {k: (dict(v) if isinstance(v, dict) else v.copy()) for k, v in (antes or {}).items()}
    for k, v in valores.items():
        if v is None: out.pop(k, None)
        elif isinstance(v, dict): out[k] = {**{n: vec(*w) for n, w in out.get(k, {}).items()}, **{n: vec(*w) for n, w in v.items()}}
        else: out[k] = np.atleast_1d(np.asarray(v, float))
    return out


def mistura(a, b, t):
    out = {}
    for k in set(a) | set(b):
        if k not in a or k not in b: out[k] = (a.get(k, b.get(k)))
        elif isinstance(a[k], dict): out[k] = {n: a[k].get(n, vec(0, 0, 0)) * (1 - t) + b[k].get(n, vec(0, 0, 0)) * t for n in set(a[k]) | set(b[k])}
        else: out[k] = a[k] * (1 - t) + b[k] * t
    return out


def em(t, chaves):
    if t <= chaves[0][0]: return chaves[0][1]
    for a, b in zip(chaves, chaves[1:]):
        if t <= b[0]: return mistura(a[1], b[1], eases[b[2] if len(b) > 2 else 'suave']((t - a[0]) / max(1e-9, b[0] - a[0])))
    return chaves[-1][1]


atrasos = {'mq': -0.012, 'q': -0.02, 't': -0.008, 'p': 0.0, 'c': -0.03, 'g': 0.006, 'd': 0.018, 'e': 0.01, 'n': 0.014}


def passa(t, *chaves, lag=1.0, loop=False):
    cache, out = {}, {}
    for k in set().union(*(set(c[1]) for c in chaves)):
        s = t - atrasos.get(k, 0.0) * lag
        if loop: s = s % 1.0
        key = round(s, 6)
        if key not in cache: cache[key] = em(s, chaves)
        if k in cache[key]: out[k] = cache[key][k]
    return out


def eixo(d): return euler(d[1], d[0]) @ euler(0, 0, d[2] if len(d) > 2 else 0)


def mao(b, p, e, grip, W, pole, tilt=62.0, share=0.75, prefer=None):
    wrist0, fist0 = b.at('mao' + e), b.punho(e)
    offset = fist0 - wrist0
    z0 = vec(0, 0, 1)
    d0 = unit(offset - z0 * (offset @ z0))
    rest = np.stack([np.cross(d0, z0), d0, z0], axis=1)
    axis = W[:, 2]
    grip = vec(*grip)
    elbow = world(b, p)['antebraco' + e][1]
    R = np.eye(3)
    for _ in range(4):
        f = unit(grip - elbow)
        d = f - axis * (f @ axis)
        if np.linalg.norm(d) < 0.12: d = d + (vec(*prefer) if prefer is not None else vec(0, -1, 0)) * 0.12
        d = unit(d - axis * (d @ axis))
        R = np.stack([np.cross(d, axis), d, axis], axis=1) @ rest.T
        side = np.cross(d, f)
        size = np.linalg.norm(side)
        if size > 1e-4:
            angle = math.degrees(math.atan2(size, d @ f))
            R = spin(side, min(angle, tilt) * share) @ R
        goal = grip - R @ offset
        second = bend(b, p, ('braco' + e, 'antebraco' + e, 'mao' + e), goal, pole)
        elbow = world(b, p)['antebraco' + e][1]
    p.turns['mao' + e] = second.T @ R
    return R


def pernas(b, p, q):
    for s, e in lados:
        rest = b.at('pe' + e)
        d, r = q.get('p' + e, vec(0, 0, 0)), q.get('r' + e, vec(0, 0))
        lift = max(0.0, r[0]) * 0.0021 + max(0.0, -r[0]) * 0.0009
        yaw = r[1] if len(r) > 1 else 0
        knee = euler(0, yaw * 0.75 + s * 5) @ vec(s * 0.14, 0.05, 1)
        shoe(b, p, e, rest + d + vec(0, lift, 0) + euler(0, yaw) @ vec(0, 0, max(0.0, r[0]) * 0.0011), r[0], yaw, knee)
    return p


def tecido(b, p, q):
    pitch = {e: eulers(p.turns.get('coxa' + e, np.eye(3)))[0] for _, e in lados}
    lean = eulers(p.turns.get('quadril', np.eye(3)))[0]
    for s, e in lados: p.turns['fralda' + e] = euler(min(0, pitch[e]) * 0.72 + max(0, pitch[e]) * 0.3, 0, s * (2 + 0.05 * abs(pitch[e])))
    front, back = min(0, *pitch.values()), max(0, *pitch.values())
    if 'tabF1' in b.bones: p.turns.update({'tabF1': euler(front * 0.74 - max(0, lean) * 0.4), 'tabF2': euler(-front * 0.42)})
    if 'tabT1' in b.bones: p.turns.update({'tabT1': euler(back * 0.7 - min(0, lean) * 0.4), 'tabT2': euler(-back * 0.35)})
    return p


def resolve(b, q, duas=False, aberta=None):
    p = Pose({'quadril': q.get('q', (0, 0, 0)), 'tronco': q.get('t', (0, 0, 0)), 'peito': q.get('p', (0, 0, 0)), 'cabeca': q.get('c', (0, 0, 0))}, {'quadril': q.get('mq', (0, 0, 0))})
    if 'mc' in q: p.moves['cabeca'] = q['mc'].copy()
    for name, v in q.get('x', {}).items(): p.turns[name] = euler(*v)
    for name, v in q.get('m', {}).items(): p.moves[name] = v.copy()
    pernas(b, p, q)
    poleE, poleD = q.get('kE', vec(-1, -0.75, -0.35)), q.get('kD', vec(1, -0.8, -0.45))
    if 'g' in q:
        W = eixo(q['d'])
        R = mao(b, p, 'D', q['g'], W, poleD)
        p.turns['arma'] = R.T @ W
        if 'h' in q:
            hold = world(b, p)['maoD']
            base_ = hold[1] + hold[0] @ (b.punho('D') - b.at('maoD'))
            mao(b, p, 'E', base_ + W[:, 2] * q['h'][0], W if len(q['h']) < 2 or q['h'][1] > 0 else W @ euler(0, 180), poleE)
    if 'e' in q:
        S = euler(q['n'][1], q['n'][0], q['n'][2] if len(q['n']) > 2 else 0)
        grip = q['e'] + S @ vec(0.055, -0.01, -0.075)
        handle = np.stack([S[:, 2], S[:, 0], S[:, 1]], axis=1)
        atras = q['kE'] if 'kE' in q else S @ vec(-0.55, -0.5, -0.9) + vec(0, -0.6, 0)
        R = mao(b, p, 'E', grip, handle, atras, 40)
        p.turns['escudo'] = R.T @ S @ repouso.T
        turn, at = world(b, p)['maoE'][:2]
        p.moves['escudo'] = turn.T @ (q['e'] - at) - (b.at('escudo') - b.at('maoE'))
    if 'lE' in q:
        W = eixo(q['wE']) if 'wE' in q else euler(-70, 0)
        R = mao(b, p, 'E', q['lE'], W, poleE)
        if 'haste' in b.bones: p.turns['haste'] = R.T @ W
    for s, e in lados:
        arm = p.turns.get('braco' + e, np.eye(3))
        extra = q.get('o' + e, vec(0, 0, 0))
        p.turns['ombreira' + e] = slerp(np.eye(3), arm, 0.46) @ euler(*extra)
        away = unit(arm @ vec(0, -1, 0))
        lift = max(0.0, away[1] + 0.35)
        p.moves['ombreira' + e] = vec(-s * 0.018 * lift, 0.035 * lift, 0)
    return tecido(b, p, q)


def chacoalha(p, t, amp, seed=0.0, freq=1.0):
    w = math.tau * freq
    p.moves['cabeca'] = p.moves.get('cabeca', vec(0, 0, 0)) + vec(0.006 * math.sin(w * t + seed), 0.012 * math.sin(w * t * 2 + 1.1 + seed), 0.004 * math.cos(w * t + seed)) * amp
    for s, e in lados: p.moves['ombreira' + e] = p.moves.get('ombreira' + e, vec(0, 0, 0)) + vec(0, 0.007 * math.sin(w * t * 2 + 2.0 + s + seed), 0) * amp
    return p


def passada(b, base_, stride, lift, duty, lean, bob, sway, turn, arms=1.0, foot=0.0, yaw=(-4, 10), wide=0.0, roll=(-16, 32), kick=0.0):
    def pose(t):
        w = t * math.tau
        q = quadro(base_)
        q['mq'] = q.get('mq', vec(0, 0, 0)) + vec(sway * math.cos(w), bob[0] + bob[1] * math.cos(w * 2 + 0.55), 0.012 * math.sin(w * 2))
        q['q'] = q.get('q', vec(0, 0, 0)) + vec(lean * 0.4 + 1.5 * math.sin(w * 2 + 0.6), turn * math.sin(w), -sway * 60 * math.cos(w))
        q['t'] = q.get('t', vec(0, 0, 0)) + vec(lean * 0.35, -turn * 0.7 * math.sin(w), sway * 34 * math.cos(w))
        q['p'] = q.get('p', vec(0, 0, 0)) + vec(lean * 0.25 - 1.2 * math.sin(w * 2 + 0.2), -turn * 0.8 * math.sin(w), sway * 30 * math.cos(w))
        q['c'] = q.get('c', vec(0, 0, 0)) + vec(-lean * 0.8 + 2.4 * math.sin(w * 2 + 1.5), turn * 0.45 * math.sin(w), -sway * 14 * math.cos(w - 0.6))
        for i, (s, e) in enumerate(lados):
            u = (t + 0.5 * i) % 1.0
            if u < duty:
                k = u / duty
                z, y, r = (0.5 - k) * duty * stride, 0.0, curve(k, (0, roll[0]), (0.14, 0), (0.62, 0), (1, roll[1]))
            else:
                k = (u - duty) / (1 - duty)
                z = curve(k, (0, -0.5 * duty * stride), (1, 0.5 * duty * stride))
                y = lift * math.sin(math.pi * k ** 0.82)
                r = curve(k, (0, roll[1]), (0.42, roll[1] * 0.8 + kick), (0.86, roll[0]), (1, roll[0]))
            q['p' + e] = q.get('p' + e, vec(0, 0, 0)) * vec(1, 1, 0) + vec(s * wide, y, z + foot)
            q['r' + e] = vec(r, yaw[i])
        clank = math.exp(-6 * ((t * 2) % 1.0))
        if 'g' in q and arms: q['g'] = q['g'] + vec(0, bob[1] * 0.8 * math.cos(w * 2) - 0.012 * clank, 0.05 * arms * math.sin(w))
        if 'e' in q and arms: q['e'] = q['e'] + vec(0, bob[1] * 0.8 * math.cos(w * 2 + 0.4) - 0.01 * clank, -0.03 * arms * math.sin(w))
        if 'lE' in q and arms: q['lE'] = q['lE'] + vec(0, bob[1] * 0.8 * math.cos(w * 2 + 0.4), -0.05 * arms * math.sin(w))
        return chacoalha(resolve(b, q), t, 1.0)
    return pose


def treme(q, t, a, b, amp, keys=('g',), rate=46.0):
    k = smooth((t - a) / 0.05) * (1 - smooth((t - b) / 0.05))
    if k <= 0: return q
    for i, name in enumerate(keys):
        if name in q: q[name] = q[name] + vec(math.sin(t * rate * 6.1 + i), math.sin(t * rate * 7.3 + 2 * i), math.sin(t * rate * 5.3 + 3 * i)) * amp * k
    return q


def golpe(b, chaves, lag=1.0, tremor=None, jiggle=0.6):
    def pose(t):
        q = passa(t, *chaves, lag=lag)
        if tremor: q = treme(q, t, *tremor)
        return chacoalha(resolve(b, q), t, jiggle, 0.5, 1.6)
    return pose
