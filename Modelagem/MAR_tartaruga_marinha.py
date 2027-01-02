from MAR_kit import *


def tartaruga():
    b = Bicho('tartaruga_marinha', 1.2)
    b.osso('corpo', (0, 0, 0)).osso('cabeca', (0, 0.01, 0.235), 'corpo').osso('boca', (0, 0.0, 0.37), 'cabeca').osso('bocaPonta', (0, 0, 0.45), 'cabeca')
    b.osso('nad', (0.19, 0.0, 0.19), 'corpo', True).osso('pata', (0.14, -0.01, -0.27), 'corpo', True)
    b.osso('nadE2', (-0.36, -0.01, 0.15), 'nadE').osso('nadD2', (0.36, -0.01, 0.15), 'nadD')
    casco = Tronco(
        [(0, 0.024), (0.02, 0.046), (0.08, 0.076), (0.2, 0.112), (0.38, 0.136), (0.55, 0.13), (0.75, 0.092), (0.92, 0.042), (1, 0.014)],
        [(0, -0.012), (0.02, -0.028), (0.08, -0.05), (0.2, -0.066), (0.4, -0.072), (0.6, -0.068), (0.8, -0.05), (0.93, -0.026), (1, -0.004)],
        [(0, 0.07), (0.02, 0.118), (0.08, 0.186), (0.2, 0.256), (0.36, 0.285), (0.52, 0.276), (0.7, 0.212), (0.86, 0.118), (0.96, 0.05), (1, 0.02)],
        head=0.27, tail=-0.42, mid=[(0, 0.35), (0.3, 0.28), (1, 0.35)], round=(0.9, 1.25))
    meio = [0.02, 0.19, 0.37, 0.55, 0.73, 0.95]

    def pele(i):
        p, t, q = i['p'], i['t'], i['q']
        x, z = np.abs(p[..., 0]), p[..., 2]
        big, mid, fine = nuvem(p, 0.12, 3), nuvem(p, 0.03, 6), nuvem(p, 0.008, 5)
        w = casco.wide(t)
        a = x / np.maximum(w, 1e-6)
        up = (q > 0.25) & (q < 0.75)
        rim = suave(0.02, 0.045, np.minimum(1 - a, np.minimum(t, 1 - t) * 2.2 + 0.02))
        best, second, cor = np.full(t.shape, 9.0), np.full(t.shape, 9.0), np.zeros(t.shape)
        sites = [(0.0, c, 1.0) for c in (0.1, 0.28, 0.46, 0.64, 0.83)] + [(s * 0.62, c, 1.0) for s in (1,) for c in (0.17, 0.37, 0.56, 0.75)]
        hub = [np.zeros(t.shape), np.zeros(t.shape)]
        for k, (sx, st, _) in enumerate(sites):
            d = np.hypot((a - sx) * 0.62, (t - st) * 1.3) + (0.0 if sx else 0.012)
            first = d < best
            second = np.where(first, best, np.minimum(second, d))
            best = np.where(first, d, best)
            cor = np.where(first, k, cor)
            hub[0], hub[1] = np.where(first, sx, hub[0]), np.where(first, st, hub[1])
        edge = second - best
        marg = suave(0.845, 0.86, a + 0.6 * np.maximum(0, 0.07 - np.minimum(t, 1 - t)))
        ang = np.arctan2((a - hub[0]) * 0.62 + 1e-6, (t - hub[1] - 0.05) * 1.3)
        ray = np.cos(ang * 12 + 4 * ruido(p, 0.05, 8) + cor * 2)
        c = faixa(np.clip(0.5 + 0.22 * ray * suave(0.02, 0.09, best) + 0.5 * big, 0, 1), [(0, '3c2a1a'), (0.4, '6a4a28'), (0.72, '9a6f38'), (1, 'c79a55')])
        c = mistura(c, '5d6a3a', suave(0.0, 0.5, mid + 0.4 * big) * 0.35)
        c = mistura(c, '2b1f15', suave(0.03, 0.006, edge) * (1 - marg) * 0.85)
        c = mistura(c, 'd1b27a', suave(0.016, 0.0, np.abs(edge - 0.04)) * (1 - marg) * 0.18)
        cell = np.abs(((t * 15 + 0.25) % 1) - 0.5) * 2
        m = faixa(np.clip(0.5 + 0.5 * np.cos((t * 15 + 0.25) * tau) + 0.3 * mid, 0, 1), [(0, '8a6534'), (1, '4a3520')])
        m = mistura(m, '2b1f15', suave(0.86, 0.97, cell) * 0.85)
        c = mistura(c, m, marg)
        c = mistura(c, '2b1f15', suave(0.02, 0.005, np.abs(a + 0.6 * np.maximum(0, 0.07 - np.minimum(t, 1 - t)) - 0.852)) * 0.75)
        u = mistura(np.zeros(t.shape + (3,)) + rgb('e0cf9e'), 'c2a865', suave(-0.1, 0.5, big) * 0.6)
        lines = np.minimum(np.minimum(x, np.abs(a - 0.62) * 0.2), np.abs(((t * 6) % 1) - 0.5) / 6 * 0.7 + (a > 0.62) * 9)
        u = mistura(u, '8f7440', suave(0.006, 0.0015, lines) * 0.7)
        c = np.where(up[..., None], c, mistura(u, '9a7f4a', suave(0.8, 0.95, a) * 0.6))
        d, who = pintas(p, 0.05, 77)
        c = mistura(c, 'b9b4a0', suave(0.16, 0.1, d) * (who > 0.86) * up)
        c = mistura(c, '5a564a', suave(0.06, 0.03, d) * (who > 0.86) * up)
        return c * (1 + 0.08 * mid + 0.07 * fine)[..., None]
    casco.nasce(b, (620, 560), pele, 20, 4, 7, skin='corpo', ts=[0, 0.01, 0.03, 0.07, 0.13, 0.2, 0.28, 0.37, 0.46, 0.55, 0.64, 0.73, 0.81, 0.88, 0.94, 0.98, 1])

    def escamas(p, base='e2cf9a', plate='5b4a2e', size=0.024, seed=4):
        d, who = pintas(p, size, seed)
        c = mistura(np.zeros(d.shape + (3,)) + rgb(base), plate, suave(0.52, 0.4, d))
        c = mistura(c, '7c6a40', suave(0.25, 0.05, d) * 0.5)
        return c * (1 + 0.1 * nuvem(p, 0.02, 3))[..., None]

    def chato(p, t, q):
        k = np.exp(-((t - 0.02) / 0.07) ** 2)
        p = p.copy()
        p[..., 1] -= 0.012 * k * suave(0.0, 0.03, p[..., 1] + 0.02)
        return p
    cabeca = Tronco(
        [(0, 0.004), (0.02, 0.018), (0.08, 0.036), (0.2, 0.054), (0.38, 0.064), (0.58, 0.056), (0.8, 0.045), (1, 0.04)],
        [(0, -0.03), (0.02, -0.038), (0.1, -0.044), (0.25, -0.05), (0.45, -0.054), (0.65, -0.05), (1, -0.05)],
        [(0, 0.008), (0.02, 0.018), (0.08, 0.032), (0.2, 0.047), (0.4, 0.057), (0.6, 0.052), (0.8, 0.05), (1, 0.055)],
        head=0.455, tail=0.15, mid=0.45, bulge=chato, mouth=dict(t0=0.0, t1=0.24, line=curva([(0, -0.02), (0.08, -0.014), (0.24, -0.02)]), roof=0.008, floor=0.008, tongue=0.005))

    def pescoco(p):
        k = suave(0.19, 0.275, p[:, 2])
        return {'corpo': 1 - k, 'cabeca': k}

    def rosto(i):
        p, t = i['p'], i['t']
        y = p[..., 1]
        c = escamas(p * vec(1, 1, 0.8), size=0.03, seed=6)
        neck = suave(0.55, 0.72, t)
        c = mistura(c, 'b9a473', neck * 0.85)
        c = c * (1 - 0.22 * neck * suave(0.25, 0.0, np.abs(ruido(p * vec(0.4, 0.4, 1), 0.016, 5))))[..., None]
        c = mistura(c, 'e5d8ac', suave(-0.02, -0.036, y) * 0.8)
        beak = suave(0.16, 0.1, t)
        c = mistura(c, 'bda063', beak * 0.9)
        c = mistura(c, '5b4a2e', beak * suave(0.0, 0.5, ruido(p * vec(1, 0.3, 1), 0.01, 3)) * 0.5)
        nose = np.hypot((np.abs(p[..., 0]) - 0.0065) / 0.0035, (y - 0.006) / 0.0035) + (t > 0.06) * 9
        c = mistura(c, '1a130c', suave(1.2, 0.7, nose))
        c = mistura(c, '8c7344', suave(0.024, 0.017, np.hypot(p[..., 2] - cabeca.z(0.29), y - 0.016)) * 0.75)
        lips = np.abs(y - cabeca.full(t, cabeca.lip(t))[..., 1]) + (t > 0.25) * 9
        c = mistura(c, '3a2a18', suave(0.0035, 0.0007, lips) * 0.9)
        return mistura(c, faixa(t, [(0, 'c48e80'), (0.24, '5a2a26')]), i['inside'])
    cabeca.nasce(b, (300, 330), rosto, 18, 3, 6, (160, 90), jawrings=6, skin=pescoco, ts=[0, 0.01, 0.03, 0.07, 0.3, 0.36, 0.44, 0.52, 0.62, 0.74, 0.87, 1])
    olho(b, cabeca, 0.29, 0.016, 0.0145, iris=('5a4326', '20160c'), white='3a2e1e', ring='2a2014', sink=0.35)

    def nadadeira(i):
        c_, s = i['c'], np.broadcast_to(i['s'], i['c'].shape)
        p = i['p']
        size = 0.032 if i.get('grande') else 0.026
        d, who = pintas(p * vec(1, 0.2, 1), size, 12)
        up = mistura(np.zeros(c_.shape + (3,)) + rgb('dcc890'), '4d3c24', suave(0.56, 0.44, d))
        up = mistura(up, '7d6538', suave(0.3, 0.05, d) * 0.5)
        big = np.cos(s * 46 + 1)
        lead = suave(0.24, 0.18, c_)
        up = mistura(up, mistura(np.zeros(c_.shape + (3,)) + rgb('57432a'), 'dcc890', suave(0.75, 0.95, big)), lead)
        under = mistura(np.zeros(c_.shape + (3,)) + rgb('e6d7a8'), 'a88c55', suave(0.55, 1.0, c_ + 0.3 * s) * 0.6)
        c = np.where((i['side'] > 0)[..., None], up, under)
        return c * (1 + 0.1 * nuvem(p, 0.03, 3))[..., None]
    arm = haste(b, ['nad{}', 'nad{}2'], [0.2, 0.35], [0.03, 0.05], root='corpo')
    b.asa(curva([(0, 0.13, 0.0, 0.25), (0.2, 0.25, 0.004, 0.262), (0.45, 0.37, -0.004, 0.238), (0.7, 0.47, -0.014, 0.155), (0.9, 0.53, -0.022, 0.045), (1, 0.545, -0.025, -0.015)]), curva([(0, 0.13, -0.006, 0.13), (0.2, 0.23, -0.002, 0.13), (0.45, 0.335, -0.008, 0.11), (0.7, 0.425, -0.016, 0.055), (0.9, 0.5, -0.023, -0.005), (1, 0.535, -0.0255, -0.03)]), curva([(0, 0.024), (0.3, 0.018), (0.7, 0.01), (1, 0.003)]), np.linspace(0, 1, 11), (210, 330), troca(nadadeira, grande=1), arm, 5, both=True, label='nadadeira', flare=0.3)
    leg = haste(b, ['pata{}'], [0.155], [0.03], root='corpo')
    b.asa(curva([(0, 0.1, -0.005, -0.215), (0.4, 0.19, -0.012, -0.275), (0.8, 0.238, -0.02, -0.37), (1, 0.24, -0.022, -0.42)]), curva([(0, 0.085, -0.008, -0.31), (0.4, 0.125, -0.014, -0.35), (0.8, 0.18, -0.02, -0.42), (1, 0.225, -0.0225, -0.44)]), curva([(0, 0.016), (0.5, 0.0105), (1, 0.0035)]), np.linspace(0, 1, 8), (150, 190), nadadeira, leg, 5, both=True, label='pata', flare=0.2)
    b.cano(curva([(0, 0, -0.01, -0.36), (1, 0, -0.018, -0.47)]), curva([(0, 0.024), (1, 0.004)]), np.linspace(0, 1, 5), 7, (50, 40), lambda i: escamas(i['p'], size=0.016), 'corpo', label='rabo')

    def rema(count, lift, sweep, twist, head=3, legs=8, base=4):
        out = []
        for i in range(count):
            t = i / count
            ph = tau * t
            up = lift * math.cos(ph) + base
            lag = lift * math.cos(ph - 0.9)
            pose = {'mover': (0, 0.0005 * lift * -math.cos(ph - 0.4), 0.0006 * lift * math.sin(ph)), 'giro': (-0.1 * lift * math.sin(ph - 0.3), 0, 0), 'cabeca': (head * math.sin(ph), 0, 0)}
            for s, k in (('D', 1), ('E', -1)):
                pose['nad' + s] = (twist * math.sin(ph), k * (sweep * math.sin(ph) + 4), k * up)
                pose['nad%s2' % s] = (twist * 0.6 * math.sin(ph - 0.6), k * 0.5 * sweep * math.sin(ph - 0.6), k * lag * 0.75)
                pose['pata' + s] = (legs * 0.5 * math.sin(ph + (0 if k > 0 else 0.5)), k * legs * 0.5, k * legs * math.sin(ph + 1))
            out.append(pose)
        return out
    b.clipe('nadar', 2.6, rema(44, 30, 14, 20), True, 1.9)
    b.clipe('correr', 1.15, rema(30, 42, 18, 26, 4, 12), True, 2.6)
    calm = rema(52, 8, 5, 6, 2, 5, 10)
    b.clipe('parado', 4.6, calm, True, 0.1)
    b.clipe('comer', 2.4, quadros([(0, {}), (0.2, {'cabeca': (22, 6, 0), 'boca': (26, 0, 0)}), (0.3, {'cabeca': (26, 4, 0)}, 'rapido'), (0.45, {'cabeca': (6, -12, 6)}), (0.6, {'cabeca': (10, -8, 0), 'boca': (12, 0, 0)}), (0.7, {'cabeca': (8, -6, 0)}), (0.8, {'boca': (10, 0, 0)}), (1, {})], 40, base=calm))
    drag = []
    for i in range(44):
        ph = tau * i / 44
        pull, lift = math.sin(ph), max(0, math.cos(ph))
        pose = {'mover': (0, 0.012 * max(0, -math.cos(ph)), 0.014 * pull), 'giro': (-5 * max(0, -math.cos(ph)), 0, 1.5 * math.sin(ph)), 'cabeca': (-10 + 8 * max(0, -math.cos(ph)), 0, 0)}
        for s, k in (('D', 1), ('E', -1)):
            pose['nad' + s] = (0, k * (-24 * pull), k * (-11 + 24 * lift))
            pose['nad%s2' % s] = (0, k * 8 * pull, k * (-9 + 14 * lift))
            pose['pata' + s] = (0, k * (14 * pull), k * (-4 + 8 * lift))
        drag.append(pose)
    b.clipe('andar', 2.2, drag, True, 0.28)
    limp = lambda a, c: {'nadD': (0, 20, a), 'nadE': (0, -20, -a), 'nadD2': (0, 10, c), 'nadE2': (0, -10, -c), 'pataD': (0, 10, a * 0.5), 'pataE': (0, -10, -a * 0.5)}
    b.clipe('morrer', 2.8, quadros([(0, {}), (0.14, {**limp(36, 20), 'cabeca': (-20, 10, 0), 'giro': (-12, 0, 6)}, 'rapido'), (0.36, {**limp(-20, -18), 'cabeca': (12, -8, 0), 'giro': (6, 0, 60)}), (1, {**limp(-26, -22), 'cabeca': (-26, 14, 0), 'boca': (14, 0, 0), 'giro': (6, 0, 170)})], 44))
    return b.salva()


if __name__ == '__main__': tartaruga()
