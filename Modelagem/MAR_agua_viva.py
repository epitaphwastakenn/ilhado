from MAR_kit import *


def agua_viva():
    b = Bicho('agua_viva', 0.9, (1024, 512))
    R, n = 0.235, 8
    b.osso('corpo', (0, 0.0, 0)).osso('bocaPonta', (0, -0.05, 0), 'corpo')
    for k in range(n):
        a = tau * k / n
        b.osso('sino%d' % (k + 1), (math.sin(a) * R * 0.62, 0.095, math.cos(a) * R * 0.62), 'corpo')
    for k in range(4):
        a = tau * (k + 0.5) / 4
        q = vec(math.sin(a), 0, math.cos(a))
        b.osso('boca%da' % (k + 1), tuple(q * 0.03 + vec(0, 0.02, 0)), 'corpo').osso('boca%db' % (k + 1), tuple(q * 0.045 + vec(0, -0.13, 0)), 'boca%da' % (k + 1)).osso('boca%dc' % (k + 1), tuple(q * 0.05 + vec(0, -0.27, 0)), 'boca%db' % (k + 1))
    for k in range(n):
        a = tau * k / n
        q = vec(math.sin(a), 0, math.cos(a)) * R * 0.93
        b.osso('fio%da' % (k + 1), tuple(q + vec(0, 0.012, 0)), 'sino%d' % (k + 1)).osso('fio%db' % (k + 1), tuple(q * 0.97 + vec(0, -0.17, 0)), 'fio%da' % (k + 1)).osso('fio%dc' % (k + 1), tuple(q * 0.92 + vec(0, -0.36, 0)), 'fio%db' % (k + 1))

    def sino(U, V):
        g = V * tau
        r = np.interp(U, [0, 0.12, 0.25, 0.38, 0.48, 0.54, 0.58, 0.66, 0.78, 0.9, 1], [0.0, 0.34, 0.63, 0.85, 0.97, 1.0, 0.96, 0.85, 0.62, 0.32, 0.0]) * R
        y = np.interp(U, [0, 0.12, 0.25, 0.38, 0.48, 0.54, 0.58, 0.66, 0.78, 0.9, 1], [0.17, 0.16, 0.13, 0.083, 0.035, 0.0, 0.004, 0.045, 0.085, 0.102, 0.106])
        lobe = suave(0.34, 0.54, U) * suave(0.72, 0.56, U)
        r = r * (1 + 0.035 * lobe * np.cos(g * 16))
        y = y - 0.014 * lobe * (0.5 + 0.5 * np.cos(g * 16))
        return np.stack([np.sin(g) * r, y, np.cos(g) * r], -1), dict(t=U, g=g)

    def vidro(i):
        t, g, p = i['t'], i['g'], i['p']
        r = np.hypot(p[..., 0], p[..., 2]) / R
        big = nuvem(p, 0.06, 3)
        c = faixa(r, [(0, 'f2d3e6'), (0.45, 'd8b4e0'), (0.85, 'b190dc'), (1, '8e6cc8')])
        vein = suave(0.16, 0.0, np.abs(np.sin(g * 8))) * suave(0.25, 0.5, r)
        fine = suave(0.25, 0.0, np.abs(np.sin(g * 32 + 3 * ruido(p, 0.03, 5)))) * suave(0.5, 0.8, r)
        c = mistura(c, '7a4fb8', np.maximum(vein * 0.75, fine * 0.4))
        c = mistura(c, 'fff3fb', suave(0.965, 0.99, r) * 0.7)
        d, who = pintas(p, 0.022, 7)
        c = mistura(c, 'fbe6f4', suave(0.25, 0.1, d) * 0.6)
        alpha = 0.24 + 0.2 * suave(0.5, 1.0, r) + 0.36 * vein + 0.16 * fine + 0.35 * suave(0.94, 0.99, r) + 0.15 * suave(0.25, 0.1, d) + 0.1 * big
        alpha = np.where(t > 0.55, alpha * 0.55, alpha)
        glow = c * (0.3 + 0.42 * suave(0.93, 1.0, r) + 0.32 * vein + 0.25 * suave(0.25, 0.1, d))[..., None]
        return c, alpha, glow

    def pele(p):
        r = np.hypot(p[:, 0], p[:, 2]) / R
        k = suave(0.3, 0.78, r)
        ang = np.arctan2(p[:, 0], p[:, 2]) % tau
        out = {'corpo': 1 - k}
        for j in range(n):
            d = np.abs((ang - tau * j / n + math.pi) % tau - math.pi) / (tau / n)
            out['sino%d' % (j + 1)] = k * np.maximum(0, 1 - d)
        return out
    us = [0, 0.07, 0.14, 0.22, 0.3, 0.38, 0.45, 0.5, 0.54, 0.58, 0.64, 0.74, 0.86, 1]
    b.casca(sino, us, np.linspace(0, 1, 33), (500, 500), vidro, pele, (False, False), 'Vidro', 'sino')

    def gonada(i):
        c = faixa(i['u'], [(0, 'ffd9ec'), (0.6, 'e88fc0'), (1, 'b85a9c')])
        return c, None, c * 0.8
    spot = b.lugar(60, 60)
    for k in range(4):
        a = tau * (k + 0.5) / 4
        q = vec(math.sin(a), 0, math.cos(a))
        side = vec(q[2], 0, -q[0])
        path = lambda s, q=q, side=side: np.asarray(0.045 + 0.047 * np.sin(np.asarray(s, float) * math.pi))[..., None] * q + (0.045 * np.cos(np.asarray(s, float) * math.pi))[..., None] * side + vec(0, 0.118, 0)
        b.cano(path, lambda s: 0.0125 + 0.004 * np.sin(np.asarray(s) * 30), np.linspace(0, 1, 9), 6, None, gonada if k == 0 else None, 'corpo', label='gonada', rect=spot)

    def franja(i):
        s = np.broadcast_to(i['s'], i['u'].shape)
        c = faixa(s, [(0, 'f3bfe0'), (0.4, 'f6d6ea'), (1, 'fdf0f7')])
        edge = np.abs(np.cos(i['g']))
        c = mistura(c, 'd0609f', suave(0.75, 1.0, edge) * 0.7)
        c = mistura(c, 'c07fc8', suave(0.1, 0.5, ruido(i['p'], 0.02, 3)) * 0.4)
        return c, None, c * 0.42
    spot = b.lugar(70, 300)
    for k in range(4):
        a = tau * (k + 0.5) / 4
        q = vec(math.sin(a), 0, math.cos(a))
        side = vec(q[2], 0, -q[0])
        names = ['boca%d%s' % (k + 1, c) for c in 'abc']

        def path(s, q=q, side=side, k=k):
            s = np.asarray(s, float)
            return (0.022 + 0.032 * np.sin(s * 2.6))[..., None] * q + (0.016 * np.sin(s * 17 + k) * suave(0, 0.3, s))[..., None] * side + (0.1 - 0.52 * s)[..., None] * vec(0, 1, 0)

        def skin(p, names=names):
            y = p[:, 1]
            k1, k2, k3 = suave(0.06, -0.02, y), suave(-0.08, -0.18, y), suave(-0.22, -0.32, y)
            return {'corpo': 1 - k1, names[0]: k1 * (1 - k2), names[1]: k1 * k2 * (1 - k3), names[2]: k1 * k2 * k3}
        b.cano(path, curva([(0, 0.02), (0.15, 0.03), (0.5, 0.032), (0.85, 0.02), (1, 0.004)]), np.linspace(0, 1, 27), 8, None, franja if k == 0 else None, skin, label='braco', flat=0.3, up=tuple(q), rect=spot, rib=lambda U, V, k=k: 1 + 0.3 * np.sin(U * 34 + k + 2 * np.sign(np.cos(V * tau - math.pi / 2))) * np.abs(np.cos(V * tau - math.pi / 2)) * suave(0, 0.2, U))

    def fio(i):
        s = np.broadcast_to(i['s'], i['u'].shape)
        c = mistura(faixa(s, [(0, 'b68ad8'), (1, 'f0d8f2')]), '7a4fb8', suave(0.3, 0.9, np.cos(s * 260)) * 0.5)
        return c, None, c * 0.5
    spot = b.lugar(20, 300)
    first = True
    for k in range(16):
        a = tau * k / 16
        q = vec(math.sin(a), 0, math.cos(a))
        j = k // 2
        own = [((j % n) + 1, 1.0)] if k % 2 == 0 else [(j % n + 1, 0.5), ((j + 1) % n + 1, 0.5)]
        long = 0.5 + 0.13 * math.sin(k * 2.4)

        def skin(p, own=own):
            y = p[:, 1]
            k1, k2, k3 = suave(0.03, -0.03, y), suave(-0.11, -0.23, y), suave(-0.3, -0.42, y)
            out = {}
            for w, share in own:
                for name, v in (('sino%d' % w, 1 - k1), ('fio%da' % w, k1 * (1 - k2)), ('fio%db' % w, k1 * k2 * (1 - k3)), ('fio%dc' % w, k1 * k2 * k3)): out[name] = out.get(name, 0) + v * share
            return out
        path = lambda s, q=q, long=long, k=k: q * (R * (0.955 - 0.1 * np.asarray(s, float)))[..., None] + (0.012 - long * np.asarray(s, float))[..., None] * vec(0, 1, 0) + (0.008 * np.sin(np.asarray(s, float) * 9 + k))[..., None] * vec(q[2], 0, -q[0])
        b.cano(path, curva([(0, 0.0045), (0.3, 0.003), (1, 0.0009)]), np.linspace(0, 1, 11), 4, None, fio if first else None, skin, label='fio', up=tuple(q), rect=spot)
        first = False

    def pulsa(count, power, drift, still=0.0):
        out = []
        for i in range(count):
            t = i / count
            shut = lambda x: (math.sin(math.pi * min(1, (x % 1) / 0.32) / 2) if (x % 1) < 0.32 else (1 + math.cos(math.pi * ((x % 1) - 0.32) / 0.68)) / 2)
            s, late = shut(t), shut(t - 0.12)
            pose = {'mover': (0, 0.03 * power * math.sin(tau * (t - 0.2)), 0)}
            for k in range(n):
                a = tau * k / n
                turn = (34 * s - 9) * power
                pose['sino%d' % (k + 1)] = (turn * math.cos(a), 0, -turn * math.sin(a))
                for j, c in enumerate('abc'):
                    m = -turn * (0.8 if j == 0 else 0) + (16 * (late - 0.5) * power * (-1 if j % 2 else 1)) + drift * math.sin(tau * (t - 0.16 * j) + 0.9 * k)
                    w = drift * 0.8 * math.cos(tau * (t - 0.16 * j) + 1.3 * k)
                    pose['fio%d%s' % (k + 1, c)] = (m * math.cos(a) + w * math.sin(a), 0, -m * math.sin(a) + w * math.cos(a))
            for k in range(4):
                a = tau * (k + 0.5) / 4
                for j, c in enumerate('abc'):
                    m = 5 * power * (late - 0.5) * (1 + j) + drift * 0.7 * math.sin(tau * (t - 0.17 * j) + k)
                    pose['boca%d%s' % (k + 1, c)] = (m * math.cos(a), 0, -m * math.sin(a))
            out.append(pose)
        return out
    b.clipe('parado', 3.2, pulsa(44, 0.75, 7), True, 0.1)
    b.clipe('nadar', 2.2, pulsa(36, 1.05, 6), True, 0.73)
    b.clipe('correr', 1.5, pulsa(30, 1.2, 6), True, 0.5)
    b.clipe('comer', 3.2, pulsa(44, 0.6, 10), False)
    morto = pulsa(2, 0.0, 0)[0]
    for k in range(n):
        a = tau * k / n
        morto['sino%d' % (k + 1)] = (-22 * math.cos(a), 0, 22 * math.sin(a))
    b.clipe('morrer', 2.4, quadros([(0, pulsa(4, 0.75, 7)[0]), (0.2, pulsa(4, 1.3, 9)[1], 'rapido'), (1, {**morto, 'giro': (38, 0, 30)})], 34))
    return b.salva()


if __name__ == '__main__': agua_viva()
