from MAR_kit import *


def polvo():
    b = Bicho('polvo', 1.4)
    b.osso('corpo', (0, 0, 0.02)).osso('manto', (0, 0.055, -0.03), 'corpo').osso('manto2', (0, 0.09, -0.16), 'manto').osso('bocaPonta', (0, -0.05, 0.06), 'corpo')
    angles = [math.radians(v) for v in (18, 58, 105, 152)]
    arms = []
    for k, a in enumerate(angles):
        arms.append((k + 1, a))
    arms += [(8 - k, -a) for k, a in enumerate(angles)]
    arms.sort()

    def caminho(a):
        out = vec(math.sin(a), 0, math.cos(a))
        side = vec(out[2], 0, -out[0])
        bend = 1 if a > 0 else -1
        long = 1.0 + 0.12 * math.cos(a)
        return curva([(0, *(out * 0.02 + vec(0, 0.0, 0.03))), (0.12, *(out * 0.085 + vec(0, -0.022, 0.03))), (0.35, *(out * 0.215 * long + side * 0.012 * bend + vec(0, -0.052, 0.03))), (0.65, *(out * 0.375 * long + side * 0.07 * bend + vec(0, -0.056, 0.03))), (0.88, *(out * 0.455 * long + side * 0.15 * bend + vec(0, -0.04, 0.03))), (1, *(out * 0.45 * long + side * 0.205 * bend + vec(0, -0.026, 0.03)))])
    cuts = [0.1, 0.34, 0.58, 0.8]
    for n, a in arms:
        way = caminho(a)
        for j, s in enumerate(cuts): b.osso('braco%d%s' % (n, 'abcd'[j]), tuple(way(np.array(s))), 'corpo' if j == 0 else 'braco%d%s' % (n, 'abcd'[j - 1]))

    def couro(p, seed=0):
        big, mid, fine = nuvem(p, 0.09, 3 + seed), nuvem(p, 0.025, 6), nuvem(p, 0.007, 5)
        c = faixa(np.clip(0.5 + 0.6 * big + 0.35 * mid, 0, 1), [(0, '8a3623'), (0.45, 'bf5634'), (0.75, 'd97c50'), (1, 'eeb283')])
        d, who = pintas(p, 0.018, 4)
        c = mistura(c, 'e8c19a', suave(0.26, 0.14, d) * (who > 0.5) * 0.55)
        d, who = pintas(p, 0.0065, 9)
        c = mistura(c, '5a1f16', suave(0.3, 0.15, d) * 0.4)
        return c * (1 + 0.1 * fine)[..., None]

    def manto(U, V):
        t, g = U, V * tau
        r = curva([(0, 0.012), (0.03, 0.035), (0.1, 0.062), (0.2, 0.072), (0.3, 0.068), (0.38, 0.064), (0.5, 0.084), (0.68, 0.098), (0.85, 0.078), (0.95, 0.044), (1, 0.01)])(t)
        mid = curva([(0, 0, 0.0, 0.1), (0.1, 0, 0.018, 0.075), (0.25, 0, 0.045, 0.03), (0.38, 0, 0.06, -0.025), (0.55, 0, 0.082, -0.1), (0.8, 0, 0.1, -0.2), (1, 0, 0.1, -0.285)])(t)
        e = 0.01
        bump = 1 + 0.03 * np.sin(g * 5 + t * 30) * suave(0.4, 0.55, t)
        x = np.sin(g) * r * 1.02 * bump
        y = np.cos(g) * r * 0.92 * bump
        tilt = curva([(0, 0.9), (0.3, 0.6), (0.6, 0.25), (1, 0.05)])(t)
        return mid + np.stack([x, y * np.cos(tilt), y * np.sin(tilt)], -1), dict(t=t, g=g)

    def pele(i):
        p, t = i['p'], i['t']
        c = couro(p)
        c = mistura(c, 'e3b48c', suave(-0.2, -0.9, np.cos(i['g'])) * 0.45)
        wart, who = pintas(p, 0.032, 41)
        c = mistura(c, 'efcfa6', suave(0.3, 0.1, wart) * (who > 0.3) * 0.5)
        c = c * (1 - 0.25 * suave(0.03, 0.0, np.abs(t - 0.385)))[..., None]
        eye = np.hypot(p[..., 2] - 0.045, p[..., 1] - 0.072)
        c = mistura(c, '5a1f16', suave(0.036, 0.022, eye) * (np.abs(p[..., 0]) > 0.03) * 0.5)
        return c

    def alma(p):
        z = p[:, 2] - 0.3 * (p[:, 1] - 0.06)
        k, m = suave(0.01, -0.07, z), suave(-0.11, -0.21, z)
        return {'corpo': 1 - k, 'manto': k * (1 - m), 'manto2': k * m}
    b.casca(manto, [0, 0.02, 0.05, 0.1, 0.16, 0.22, 0.28, 0.34, 0.38, 0.42, 0.48, 0.56, 0.64, 0.73, 0.82, 0.9, 0.96, 1], np.linspace(0, 1, 19), (420, 420), pele, alma, label='manto')

    def iris(i):
        a = i['a'] / (math.pi / 2)
        fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
        c = mistura(np.zeros(a.shape + (3,)) + rgb('e0b94e'), '8a5a20', suave(0.45, 0.75, a))
        c = mistura(c, '0a0706', suave(1.1, 0.85, np.hypot(fx / 0.62, (fy - 0.12 * np.cos(fx * 4)) / 0.2)))
        c = mistura(c, '8c3a26', suave(0.72, 0.84, a))
        return mistura(c, 'ffffff', suave(0.15, 0.08, np.hypot(fx - 0.25, fy - 0.38)) * 0.95)
    for sign in (1, -1): b.bola((0.056 * sign, 0.073, 0.045), (0.0275, 0.0265, 0.023), (sign, 0.25, 0.35), (80, 80), iris, 'corpo', 7, 12, label='olho')
    b.cano(curva([(0, 0.03, 0.03, 0.0), (0.5, 0.075, 0.022, 0.01), (1, 0.1, 0.02, 0.035)]), curva([(0, 0.02), (0.5, 0.0155), (0.9, 0.0135), (1, 0.011)]), np.linspace(0, 1, 6), 8, (70, 60), lambda i: mistura(couro(i['p']), '3a1510', suave(0.85, 1.0, i['s']) * 0.8), 'corpo', label='sifao')

    def saia(U, V):
        t, g = U, V * tau
        ks = np.array(sorted(a % tau for _, a in arms))
        near = np.min(np.abs((g[..., None] - ks + math.pi) % tau - math.pi), axis=-1)
        on = np.exp(-(near / 0.2) ** 2)
        reach = 0.108 + 0.012 * on
        r = np.interp(t, [0, 0.25, 0.5, 0.52, 0.75, 1], [0.25, 0.65, 1, 1, 0.65, 0.2]) * reach
        y = np.interp(t, [0, 0.25, 0.5, 0.52, 0.75, 1], [0.03, 0.006, -0.03, -0.034, -0.02, -0.012])
        y = y - 0.014 * on * np.sin(np.clip(t, 0, 1) * math.pi)
        return np.stack([np.sin(g) * r, y, np.cos(g) * r + 0.03], -1), dict(t=t, g=g)

    def membrana(i):
        c = couro(i['p'])
        c = mistura(c, 'e0b596', suave(0.5, 0.56, i['t']) * 0.75)
        r = np.hypot(i['p'][..., 0], i['p'][..., 2] - 0.03)
        return mistura(c, '1a0d0a', suave(0.02, 0.012, r) * (i['t'] > 0.6))
    b.casca(saia, [0, 0.25, 0.42, 0.5, 0.52, 0.62, 0.8, 1], np.linspace(0, 1, 33), (420, 120), membrana, 'corpo', label='saia')
    pele_ = b.lugar(150, 420)
    copo = b.lugar(24, 24)
    b.image[copo[1] - 2:copo[1] + 26, copo[0] - 2:copo[0] + 26, :3] = rgb('ecd0b4')
    yy, xx = np.mgrid[0:24, 0:24]
    r = np.hypot(yy - 11.5, xx - 11.5) / 12
    b.image[copo[1]:copo[1] + 24, copo[0]:copo[0] + 24, :3] = mistura(np.zeros((24, 24, 3)) + rgb('efd6bd'), '9a5f48', suave(0.55, 0.35, r) * 0.85)

    def braco(i):
        s = np.broadcast_to(i['s'], i['u'].shape)
        p = np.stack([np.cos(i['g']) * 0.03, np.sin(i['g']) * 0.03, s * 0.6], -1)
        c = couro(p, 2)
        down = suave(-0.55, -0.85, np.sin(i['g']))
        c = mistura(c, 'e2b799', down * 0.9)
        c = mistura(c, '7a2f20', suave(0.06, 0.01, np.abs(np.sin(i['g']) + 0.68)) * 0.4)
        return mistura(c, 'c98a63', suave(0.8, 1, s) * 0.5)
    first = True
    for n, a in arms:
        way = caminho(a)
        names = ['braco%d%s' % (n, c) for c in 'abcd']
        ss = np.linspace(0, 1, 200)
        line = way(ss)

        def skin(p, line=line, names=names):
            s = ss[np.argmin(((p[:, None] - line[None]) ** 2).sum(-1), axis=1)]
            out, rest = {}, np.ones(len(p))
            for j, cut in enumerate(cuts):
                k = suave(cut - 0.09, cut + 0.09, s)
                out['corpo' if j == 0 else names[j - 1]] = rest * (1 - k)
                rest = rest * k
            out[names[-1]] = rest
            return out
        fat = curva([(0, 0.026), (0.12, 0.031), (0.35, 0.0245), (0.65, 0.0145), (0.9, 0.0065), (1, 0.0025)])
        b.cano(way, fat, np.linspace(0, 1, 15), 8, None, braco if first else None, skin, label='braco', flat=0.9, rect=pele_)
        first = False
        for j, s in enumerate(np.linspace(0.15, 0.88, 11)):
            p = way(np.array(s))
            d = unit(way(np.array(s + 0.01)) - way(np.array(s - 0.01)))
            side = unit(np.cross((0, 1, 0), d))
            down = np.cross(side, d)
            down = down if down[1] < 0 else -down
            f = float(fat(np.array(s)))
            for sg in ((1, -1) if s < 0.72 else (0,)):
                at = p + down * f * 0.8 + side * sg * f * 0.45
                rr = f * (0.4 if sg else 0.5)
                ring = [(at + (side * math.cos(tau * k / 6) + d * math.sin(tau * k / 6)) * rr * w + down * f * h) for w, h in ((0.8, -0.15), (1.0, 0.2)) for k in range(6)]
                P = ring + [at - down * f * 0.2, at + down * f * 0.1]
                F = [(k, (k + 1) % 6, 6 + (k + 1) % 6) for k in range(6)] + [(k, 6 + (k + 1) % 6, 6 + k) for k in range(6)] + [(12, (k + 1) % 6, k) for k in range(6)] + [(13, 6 + k, 6 + (k + 1) % 6) for k in range(6)]
                uv = [(copo[0] + 11.5 + 10.5 * math.cos(tau * k / 6), copo[1] + 11.5 + 10.5 * math.sin(tau * k / 6)) for k in range(6)] * 2 + [(copo[0] + 11.5, copo[1] + 1), (copo[0] + 11.5, copo[1] + 11.5)]
                b.junta(P, uv, F, lambda q, skin=skin, at=at: {k: np.full(len(q), float(v[0])) for k, v in skin(at[None]).items()}, label='ventosa')

    def bracos(f):
        pose = {}
        for n, a in arms:
            out = vec(math.sin(a), 0, math.cos(a))
            for j in range(4):
                lift, swing, twist = f(n, a, j)
                pose['braco%d%s' % (n, 'abcd'[j])] = (-lift * out[2], swing, lift * out[0])
        return pose

    def solto(count, lift, swing, base=0.0, rate=1, pulse=3):
        out = []
        for i in range(count):
            t = i / count
            pose = bracos(lambda n, a, j: (base + lift * (0.5 + 0.35 * j) * math.sin(tau * (rate * t - 0.14 * j + 0.37 * n)), swing * (0.5 + 0.4 * j) * math.sin(tau * (t - 0.17 * j + 0.23 * n)), 0))
            soma(pose, {'manto': (pulse * math.sin(tau * t), 0, 0), 'manto2': (pulse * 1.4 * math.sin(tau * (t - 0.12)), 0, 0), 'mover': (0, 0.006 * math.sin(tau * t), 0)})
            out.append(pose)
        return out
    b.clipe('parado', 4.4, solto(52, 9, 9), True, 0.1)

    def rasteja(count):
        out = []
        for i in range(count):
            t = i / count
            def f(n, a, j):
                ph = tau * (t + 0.375 * n)
                ahead = math.cos(a)
                side = math.copysign(1, a)
                return (9 * max(0, math.sin(ph - 0.5 * j)) * (1 + 0.5 * j) - 2, side * 13 * math.cos(ph - 0.6 * j) * (0.8 if j else 1), 0)
            pose = bracos(f)
            soma(pose, {'manto': (3 * math.sin(tau * 2 * t), 3 * math.sin(tau * t), 0), 'manto2': (4 * math.sin(tau * 2 * t - 0.6), 4 * math.sin(tau * t - 0.5), 0), 'mover': (0, 0.005 * math.sin(tau * 2 * t), 0)})
            out.append(pose)
        return out
    b.clipe('nadar', 2.0, rasteja(40), True, 1.43)

    def fecha(k, curl=0.0):
        pose = {}
        for n, a in arms:
            out = vec(math.sin(a), 0, math.cos(a))
            axis = unit(np.cross(out, vec(0, 0, 1))) if abs(math.sin(a)) > 1e-3 else vec(0, 1, 0)
            turn = math.degrees(math.acos(np.clip(out[2], -1, 1)))
            pose['braco%da' % n] = (0, -math.copysign(turn, a) * k * 0.86, 0)
            for j, c in enumerate('bcd'): pose['braco%d%s' % (n, c)] = (curl * out[2], 0, curl * out[0])
        return pose
    puff = lambda x: {'manto': (x, 0, 0), 'manto2': (x * 1.3, 0, 0)}
    jato = quadros([(0, {**fecha(0.45, 8), **puff(5)}), (0.3, {**fecha(0.15, 14), **puff(8)}), (0.48, {**fecha(0.95, -2), **puff(-5)}, 'rapido'), (0.8, {**fecha(0.8, 0), **puff(-3)}), (1, {**fecha(0.45, 8), **puff(5)})], 29)[:-1]
    b.clipe('correr', 0.95, jato, True, 1.8)
    b.clipe('jato', 0.9, quadros([(0, {}), (0.25, {**fecha(0.0, 16), **puff(8)}), (0.45, {**fecha(0.95, -2), **puff(-6)}, 'rapido'), (0.8, {**fecha(0.85, 0), **puff(-3)}), (1, fecha(0.5, 6))], 26))
    b.clipe('comer', 2.2, quadros([(0, {}), (0.3, {**bracos(lambda n, a, j: (-16 if j else 6, 0, 0)), 'mover': (0, -0.01, 0)}), (0.5, {**bracos(lambda n, a, j: (-22 if j else 4, 0, 0)), 'mover': (0, -0.018, 0), **puff(6)}), (0.7, {**bracos(lambda n, a, j: (-18 if j else 6, 0, 0)), **puff(-3)}), (1, {})], 38, base=solto(38, 5, 6)))
    b.clipe('morrer', 2.4, quadros([(0, {}), (0.16, {**bracos(lambda n, a, j: (22, 10 * (-1) ** n, 0)), **puff(-12)}, 'rapido'), (0.4, {**bracos(lambda n, a, j: (-14 - 4 * j, 8 * (-1) ** n, 0)), **puff(10), 'giro': (-20, 0, 20)}), (1, {**bracos(lambda n, a, j: (-12 - 3 * j, 10 * (-1) ** n, 0)), 'manto': (16, 8, 0), 'manto2': (20, 8, 0), 'giro': (-34, 0, 58)})], 40))
    return b.salva()


if __name__ == '__main__': polvo()
