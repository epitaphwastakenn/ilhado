from MAR_kit import *


def bases(s): return np.asarray(s, float) * 2 - 1


def raia(name, length, size, half, front, back, fat, paint, rect, rows, sides, cuts, y=lambda a: 0 * a, center=0.0, belly=0.6):
    b = Bicho(name, length, size)
    b.osso('corpo', (0, 0, center)).osso('cabeca', (0, 0, center + 0.14), 'corpo')
    for side, k in (('E', -1), ('D', 1)):
        for i, cut in enumerate(cuts): b.osso('asa%s%d' % (side, i + 1), (half * cut * k, float(y(cut)), float((front(cut) + back(cut)) / 2)), 'asa%s%d' % (side, i) if i else 'corpo')

    def skin(p):
        a = np.abs(p[:, 0]) / half
        out, rest = {}, np.ones(len(p))
        for i, cut in enumerate(cuts):
            gap = min(cut, (cuts[i + 1] if i + 1 < len(cuts) else 1) - cut) * 0.9
            k = suave(cut - gap * 0.5, cut + gap * 0.5, a)
            if i == 0: out['corpo'] = rest * (1 - k)
            else:
                for side, on in (('E', p[:, 0] < 0), ('D', p[:, 0] >= 0)): out['asa%s%d' % (side, i)] = rest * (1 - k) * on
            rest = rest * k
        for side, on in (('E', p[:, 0] < 0), ('D', p[:, 0] >= 0)): out['asa%s%d' % (side, len(cuts))] = rest * on
        return out
    b.pele = skin
    edge = lambda f: (lambda s: np.stack([bases(s) * half, y(np.abs(bases(s))), f(np.abs(bases(s)))], -1))
    a = np.linspace(-1, 1, rows)
    b.asa(edge(front), edge(back), lambda s: fat(np.abs(bases(s))), (np.sign(a) * np.abs(a) ** 0.92 + 1) / 2, rect, paint, skin, sides, label='disco', flare=0, sharp=1.9, belly=belly)
    return b


def jamanta():
    half = 0.56
    front = curva([(0, 0.3), (0.1, 0.297), (0.16, 0.282), (0.24, 0.24), (0.4, 0.172), (0.6, 0.098), (0.8, 0.0), (0.93, -0.085), (1, -0.15)])
    back = curva([(0, -0.255), (0.06, -0.25), (0.15, -0.205), (0.3, -0.122), (0.5, -0.075), (0.7, -0.075), (0.85, -0.11), (0.95, -0.155), (1, -0.172)])
    fat = curva([(0, 0.074), (0.08, 0.07), (0.18, 0.05), (0.35, 0.027), (0.6, 0.0125), (0.85, 0.005), (1, 0.0014)])

    def pele(i):
        p, top = i['p'], i['side'] > 0
        x, z, c_ = np.abs(p[..., 0]), p[..., 2], i['c']
        a = x / half
        big, mid, fine = nuvem(p, 0.13, 3), nuvem(p, 0.035, 6), nuvem(p, 0.008, 5)
        c = np.zeros(a.shape + (3,)) + rgb('303a46')
        c = mistura(c, '4d5a68', suave(-0.2, 0.5, big) * 0.55)
        patch = suave(0.015, -0.015, np.abs(z - 0.155 + 0.25 * (x - 0.12) + 0.014 * mid) - 0.045 * suave(0.03, 0.12, x) * suave(0.36, 0.2, x))
        c = mistura(c, 'c8ccca', patch * 0.9 * suave(0.035, 0.07, x))
        c = mistura(c, '9aa3a6', suave(0.05, 0.0, back(a) * -1 + z) * suave(0.2, 0.5, a) * 0.5)
        c = mistura(c, '8b969c', suave(0.88, 1.0, a) * 0.6)
        u = np.zeros(a.shape + (3,)) + rgb('e2e2da')
        u = mistura(u, '5d666d', suave(0.13, 0.02, z - back(a)) * 0.85 * suave(0.05, 0.2, a))
        u = mistura(u, '48525a', suave(0.8, 1.0, a + 0.06 * mid) * 0.9)
        for k in range(5):
            zc = 0.17 - 0.042 * k
            d = z - zc + 0.5 * (x - 0.085) ** 2 * 8 - 0.14 * (x - 0.085)
            on = suave(0.032, 0.038, x) * suave(0.138 - 0.008 * k, 0.126 - 0.008 * k, x)
            u = u * (1 - 0.35 * suave(0.016, 0.0, d) * suave(-0.002, 0.003, d) * on)[..., None]
            u = mistura(u, '20262b', suave(0.0038, 0.0016, np.abs(d)) * on)
        d, who = pintas(p * vec(1, 0.2, 1), 0.036, 14)
        belly = suave(0.17, 0.08, x) * suave(-0.22, -0.14, z) * suave(0.02, -0.03, z)
        u = mistura(u, '2b3238', suave(0.36, 0.25, d + 0.12 * ruido(p, 0.01, 4)) * (who > 0.5) * np.maximum(belly, suave(0.03, 0.01, x) * suave(0.2, 0.1, z) * 0.0))
        c = np.where(top[..., None], c, u)
        bocal = suave(0.13, 0.118, x) * suave(0.055, 0.04, c_)
        c = mistura(c, '0c0e11', bocal)
        c = mistura(c, '8d5b57', suave(0.03, 0.01, c_) * suave(0.1, 0.05, x) * 0.0)
        for k in range(8):
            s = z + 0.02 - 0.03 * k - 0.8 * math.sin(k * 2.3) * (p[..., 0] - 0.1 * math.cos(k * 4))
            c = mistura(c, 'a4afb5', suave(0.0015, 0.0005, np.abs(s)) * suave(0.06, 0.03, np.abs(p[..., 0] - 0.1 * math.cos(k * 4))) * top * 0.3)
        return c * (1 + 0.08 * mid + 0.06 * fine)[..., None]
    b = raia('jamanta', 4.0, (1024, 1024), half, front, back, fat, pele, (560, 1010), 37, 8, [0.2, 0.46, 0.72], y=lambda a: -0.004 * np.asarray(a) ** 2)
    b.osso('cauda1', (0, 0, -0.235), 'corpo').osso('cauda2', (0, 0.0, -0.36), 'cauda1').osso('cauda3', (0, 0.0, -0.5), 'cauda2').osso('bocaPonta', (0, 0, 0.3), 'cabeca')
    b.osso('chifre', (0.118, 0, 0.265), 'cabeca', True)

    def rabo(p):
        z = p[:, 2]
        k1, k2, k3 = suave(-0.2, -0.27, z), suave(-0.33, -0.39, z), suave(-0.46, -0.54, z)
        return {'corpo': 1 - k1, 'cauda1': k1 * (1 - k2), 'cauda2': k1 * k2 * (1 - k3), 'cauda3': k1 * k2 * k3}
    fosco = lambda i: (mistura(np.zeros(i['u'].shape + (3,)) + rgb('262e37'), '4b565f', suave(0, 0.5, nuvem(i['p'], 0.03, 3)) * 0.5))
    b.cano(curva([(0, 0, 0.004, -0.17), (0.3, 0, 0.004, -0.33), (1, 0, 0.0, -0.69)]), curva([(0, 0.018), (0.2, 0.0105), (0.5, 0.0055), (1, 0.0016)]), np.linspace(0, 1, 14), 7, (60, 260), fosco, rabo, label='cauda')
    b.asa(curva([(0, 0, 0.012, -0.19), (0.5, 0, 0.04, -0.222), (1, 0, 0.055, -0.25)]), curva([(0, 0, 0.008, -0.255), (0.5, 0, 0.032, -0.258), (1, 0, 0.052, -0.266)]), curva([(0, 0.006), (1, 0.0012)]), np.linspace(0, 1, 5), (60, 70), fosco, rabo, 4, label='dorsal')

    def lobo(i):
        c = np.zeros(i['c'].shape + (3,)) + rgb('252d36')
        c = mistura(c, 'd5d6cf', (i['side'] < 0) * suave(0.9, 0.5, np.broadcast_to(i['s'], i['c'].shape)) * 0.9)
        return c * (1 + 0.1 * nuvem(i['p'], 0.02, 3))[..., None]

    def chifre(p, side):
        k = suave(0.245, 0.3, p[:, 2])
        return {'cabeca': (1 - k), 'chifre' + side: k}
    b.asa(curva([(0, 0.132, 0.03, 0.235), (0.35, 0.141, 0.032, 0.312), (0.75, 0.128, 0.02, 0.372), (1, 0.112, 0.006, 0.392)]), curva([(0, 0.122, -0.036, 0.235), (0.35, 0.124, -0.034, 0.3), (0.75, 0.109, -0.022, 0.352), (1, 0.104, -0.008, 0.382)]), curva([(0, 0.013), (0.4, 0.008), (1, 0.002)]), np.linspace(0, 1, 9), (110, 170), lobo, chifre, 5, both=True, label='chifre', flare=0.2)
    for sign in (1, -1):
        def iris(i):
            a = i['a'] / (math.pi / 2)
            c = mistura(np.zeros(a.shape + (3,)) + rgb('2b2a28'), '060607', suave(0.5, 0.42, a))
            fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
            c = mistura(c, '262e37', suave(0.75, 0.9, a))
            return mistura(c, 'ffffff', suave(0.17, 0.1, np.hypot(fx - 0.22, fy - 0.34)) * 0.95)
        b.bola((0.138 * sign, 0.006, 0.252), (0.013, 0.013, 0.011), (sign, 0.1, 0.45), (48, 48), iris, 'cabeca', 6, 10, label='olho')

    def voo(count, reach, lean=0.0, tail=6, curl=0.0):
        out = []
        for i in range(count):
            t = i / count
            up = lambda lag: -reach * (math.sin(tau * (t - lag)) + 0.18 * math.sin(2 * tau * (t - lag)))
            pose = {'mover': (0, 0.0016 * reach * math.sin(tau * t), 0), 'giro': (-0.12 * reach * math.cos(tau * t), 0, 0), 'cabeca': (0, 0, 0)}
            for side, k in (('D', 1), ('E', -1)):
                for j, (gain, lag) in enumerate(((0.62, 0.0), (0.85, 0.1), (1.05, 0.2))):
                    twist = 0.5 * reach * (0.4 + 0.5 * j) * math.cos(tau * (t - lag))
                    pose['asa%s%d' % (side, j + 1)] = (twist * 0.5, 0, k * (-up(lag) * gain * -1 + lean))
            for j in range(3): pose['cauda%d' % (j + 1)] = (tail * math.sin(tau * (t - 0.2 * j)), 0.5 * tail * math.sin(tau * (t - 0.2 * j - 0.1)), 0)
            soma(pose, par('chifre', curl, -curl * 0.6, 0))
            out.append(pose)
        return out
    b.clipe('nadar', 2.8, voo(44, 24, 3), True, 1.54)
    b.clipe('correr', 1.35, voo(32, 34, 2, 9, 6), True, 2.0)
    calm = voo(56, 9, 7, 5)
    b.clipe('parado', 5.0, calm, True, 0.4)
    b.clipe('comer', 4.0, quadros([(0, {}), (0.2, {**par('chifre', 24, 14, 0), 'giro': (-8, 0, 0)}), (0.5, {**par('chifre', 28, 18, 0), 'giro': (-26, 0, 0)}), (0.8, {**par('chifre', 24, 14, 0), 'giro': (-8, 0, 0)}), (1, {})], 50, base=calm))
    wing = lambda a, c, d: {**par('asa', 0, 0, 0), **{'asaD1': (0, 0, a), 'asaE1': (0, 0, -a), 'asaD2': (0, 0, c), 'asaE2': (0, 0, -c), 'asaD3': (0, 0, d), 'asaE3': (0, 0, -d)}}
    wing_ = lambda a, c, d: {k: v for k, v in wing(a, c, d).items() if k[-1] in '123'}
    b.clipe('saltar', 1.9, quadros([(0, wing_(-28, -30, -34)), (0.18, {**wing_(26, 30, 30), 'cauda1': (16, 0, 0), 'cauda2': (14, 0, 0)}, 'rapido'), (0.45, {**wing_(-10, -14, -18), 'cauda1': (-8, 0, 0), 'cauda2': (-10, 0, 0)}), (0.65, {**wing_(20, 24, 26), 'cauda1': (-12, 0, 0)}), (0.85, {**wing_(-16, -14, -10), 'cauda1': (14, 0, 0), 'cauda2': (12, 0, 0)}), (1, wing_(4, 4, 4))], 42))
    b.clipe('morrer', 3.4, quadros([(0, {}), (0.14, {**wing_(34, 30, 28), 'giro': (-16, 0, 6), 'cauda1': (18, 10, 0)}, 'rapido'), (0.36, {**wing_(-18, -22, -26), 'giro': (8, 0, 40), 'cauda1': (-8, -12, 0)}), (1, {**wing_(-24, -26, -30), 'giro': (10, 0, 165), 'cauda1': (-12, 14, 0), 'cauda2': (-14, 12, 0), 'cauda3': (-14, 10, 0), **par('chifre', 14, 0, 0)})], 48))
    return b.salva()


if __name__ == '__main__': jamanta()
