from MAR_kit import *


def peixe_boi():
    b = Bicho('peixe_boi', 2.9)
    b.espinha([('cabeca', (0, 0.005, 0.32)), ('peito', (0, 0, 0.16)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.1)), ('cauda2', (0, 0, -0.2)), ('cauda3', (0, 0, -0.285)), ('leque', (0, 0, -0.36))])
    b.osso('boca', (0, -0.035, 0.41), 'cabeca').osso('sopro', (0, 0.03, 0.495), 'cabeca').osso('bocaPonta', (0, -0.045, 0.49), 'cabeca')
    b.osso('nad', (0.09, -0.075, 0.25), 'peito', True)
    b.osso('nadE2', (-0.135, -0.115, 0.225), 'nadE').osso('nadD2', (0.135, -0.115, 0.225), 'nadD')
    b.osso('lequeE', (-0.07, 0, -0.42), 'leque').osso('lequeD', (0.07, 0, -0.42), 'leque')

    def rugas(p, t, q):
        folds = sum(0.0035 * np.exp(-((t - c - 0.02 * np.cos(q * tau)) / 0.008) ** 2) for c in (0.155, 0.195, 0.235))
        out = unit(p * vec(1, 1, 0))
        return p - out * folds[..., None]
    body = Tronco(
        [(0, -0.008), (0.005, 0.012), (0.02, 0.031), (0.06, 0.05), (0.11, 0.063), (0.17, 0.076), (0.26, 0.1), (0.42, 0.128), (0.58, 0.116), (0.74, 0.073), (0.87, 0.038), (0.96, 0.017), (1, 0.01)],
        [(0, -0.046), (0.005, -0.06), (0.02, -0.073), (0.06, -0.083), (0.11, -0.084), (0.17, -0.094), (0.28, -0.12), (0.44, -0.13), (0.6, -0.11), (0.75, -0.066), (0.88, -0.03), (0.96, -0.011), (1, -0.004)],
        [(0, 0.018), (0.004, 0.034), (0.02, 0.051), (0.06, 0.061), (0.11, 0.068), (0.17, 0.085), (0.28, 0.118), (0.44, 0.137), (0.6, 0.118), (0.74, 0.08), (0.87, 0.05), (0.95, 0.045), (1, 0.05)],
        head=0.5, tail=-0.37, mid=0.48, round=[(0, 0.7, 0.8), (0.2, 0.9, 0.95), (1, 1, 1)], bulge=rugas,
        mouth=dict(t0=0.0, t1=0.085, line=curva([(0, -0.043), (0.04, -0.05), (0.085, -0.046)]), roof=0.006, floor=0.01, tongue=0.005))

    def pele(i):
        p = i['p']
        x, y, z, t = np.abs(p[..., 0]), p[..., 1], p[..., 2], i['t']
        big, mid, fine = nuvem(p, 0.13, 3), nuvem(p, 0.03, 6), nuvem(p * vec(1, 1, 2), 0.008, 5)
        high = (y - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        c = faixa(np.clip(high + 0.1 * big, 0, 1), [(0, 'a79c8d'), (0.35, '8d8478'), (0.75, '716b62'), (1, '5c5851')])
        algae = suave(0.0, 0.35, mid + 0.5 * big) * suave(0.6, 0.95, high) * suave(0.1, 0.3, t)
        c = mistura(c, '66704a', algae * 0.55)
        folds = sum(np.exp(-((t - k - 0.02 * np.cos(i['q'] * tau)) / 0.0055) ** 2) for k in (0.155, 0.195, 0.235))
        c = c * (1 - 0.38 * folds)[..., None]
        wr = np.abs(ruido(p * vec(0.5, 0.6, 1.6), 0.022, 41))
        c = c * (1 - 0.1 * suave(0.16, 0.0, wr))[..., None]
        pad = suave(0.045, 0.01, t) * suave(0.03, 0.015, y)
        c = mistura(c, '9c8c7e', pad * 0.7)
        d, _ = pintas(p, 0.0075, 21)
        c = mistura(c, '4a423b', suave(0.22, 0.1, d) * suave(0.075, 0.04, t) * 0.7)
        nose = np.hypot((x - 0.016) / 0.0085, (y - 0.022 + 0.3 * (x - 0.016)) / 0.0055) + (t > 0.03) * 9
        c = mistura(c, '1a1614', suave(1.15, 0.75, nose))
        c = mistura(c, '5d534a', suave(1.9, 1.2, nose) * 0.5)
        ring = np.hypot(z - body.z(0.095), y - 0.022)
        for w in (0.011, 0.016, 0.021): c = c * (1 - 0.3 * suave(0.0016, 0.0004, np.abs(ring - w)))[..., None]
        for k in range(4):
            s = z + 0.02 + 0.05 * k - 0.35 * (y - 0.08) - 0.02 * p[..., 0]
            c = mistura(c, 'c3b8a8', suave(0.0035, 0.0012, np.abs(s)) * suave(0.085, 0.1, y) * (p[..., 0] > -0.03) * 0.5)
        c = c * (1 + 0.08 * mid + 0.09 * fine)[..., None]
        lips = np.abs(y - body.full(t, body.lip(t))[..., 1]) + (t > 0.088) * 9
        c = mistura(c, '3b322c', suave(0.005, 0.001, lips) * 0.8)
        return mistura(c, faixa(t, [(0, 'c08c84'), (0.085, '4d2624')]), i['inside'])
    body.nasce(b, (480, 980), pele, 36, 4, 7, (280, 130), jawrings=7, ts=sorted([0, 0.005, 0.018, 0.04, 0.066] + [k + d for k in (0.155, 0.195, 0.235) for d in (-0.018, -0.006, 0.004, 0.016)] + list(np.linspace(0.27, 1, 17)) + [0.11, 0.13]))
    olho(b, body, 0.095, 0.022, 0.0075, iris=('2a2019', '0c0806'), white='2e2822', ring='3a332c')

    def beico(i):
        d, _ = pintas(i['p'], 0.0055, 9)
        c = np.zeros(i['u'].shape + (3,)) + rgb('9b8b7d')
        c = mistura(c, '5a5048', suave(0.2, 0.1, d) * 0.8)
        return c * (1 + 0.12 * nuvem(i['p'], 0.01, 3))[..., None]
    for k in (-1, 1): b.bola((0.027 * k, -0.02, 0.487), (0.029, 0.034, 0.022), (0.25 * k, -0.12, 1), (90, 90), beico, 'cabeca', 7, 11, label='beico')
    fio = b.lugar(6, 6)
    b.image[fio[1] - 2:fio[1] + 8, fio[0] - 2:fio[0] + 8, :3] = rgb('d9ccb4')
    rng = np.random.default_rng(3)
    for k in (-1, 1):
        for j in range(11):
            a, r = rng.uniform(-1.1, 2.4), rng.uniform(0.35, 0.95)
            n = unit(vec(0.25 * k + 0.9 * r * math.cos(a) * k, -0.12 + r * math.sin(a) * 0.9 - 0.25, 0.8))
            at = vec(0.027 * k, -0.02, 0.487) + n * vec(0.029, 0.034, 0.022)
            side = unit(np.cross(n, (0, 1, 0.1)))
            up = np.cross(side, n)
            w = 0.0007
            tip = at + n * rng.uniform(0.009, 0.015) + vec(0, -0.005, 0)
            b.junta([at - n * 0.003 + side * w, at - n * 0.003 - side * w * 0.5 + up * w, at - n * 0.003 - side * w * 0.5 - up * w, tip], [(fio[0] + 3, fio[1] + 3)] * 4, [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], 'cabeca', label='fio')

    def nadadeira(i):
        p = i['p']
        n, fine = nuvem(p, 0.05, 11), nuvem(p, 0.01, 12)
        c = np.zeros(i['c'].shape + (3,)) + rgb('7b746a')
        c = mistura(c, '5c574f', suave(0.0, 0.5, n) * 0.6)
        c = c * (1 - 0.16 * suave(0.12, 0.0, np.abs(ruido(p, 0.02, 14))))[..., None]
        if i.get('unhas'):
            s = np.broadcast_to(i['s'], i['c'].shape)
            for k in range(3):
                nail = np.hypot((s - 0.93) / 0.045, (i['c'] - 0.22 - 0.25 * k) / 0.09)
                c = mistura(c, 'd8ccb2', suave(1.1, 0.8, nail) * (i['side'] > 0))
        else:
            c = mistura(c, '66704a', suave(0.1, 0.5, n) * 0.35)
            c = c * (1 - 0.12 * suave(0.1, 0.02, np.abs(ruido(p * vec(1, 1, 0.1), 0.014, 31))) * (i['c'] > 0.4))[..., None]
        return c * (1 + 0.08 * fine)[..., None]
    arm = haste(b, ['nad{}', 'nad{}2'], [0.095, 0.14], [0.014, 0.018])
    b.asa(curva([(0, 0.06, -0.06, 0.275), (0.3, 0.115, -0.098, 0.266), (0.7, 0.157, -0.135, 0.244), (0.92, 0.171, -0.15, 0.215), (1, 0.172, -0.152, 0.195)]), curva([(0, 0.06, -0.066, 0.215), (0.3, 0.107, -0.1, 0.2), (0.7, 0.144, -0.134, 0.168), (0.92, 0.163, -0.149, 0.163), (1, 0.169, -0.1515, 0.176)]), curva([(0, 0.014), (0.5, 0.009), (1, 0.003)]), np.linspace(0, 1, 9), (170, 200), troca(nadadeira, unhas=1), arm, 5, both=True, label='peitoral')
    lead = curva([(0, 0, 0, -0.31), (0.3, 0.045, 0, -0.325), (0.65, 0.096, 0, -0.366), (0.88, 0.121, 0, -0.415), (1, 0.1265, 0, -0.442)])
    trail = curva([(0, 0, 0, -0.5), (0.3, 0.04, 0, -0.4985), (0.65, 0.085, 0, -0.486), (0.88, 0.116, 0, -0.464), (1, 0.1255, 0, -0.449)])
    two = lambda f: (lambda s: f(np.abs(np.asarray(s, float) * 2 - 1)) * np.stack([np.sign(np.asarray(s, float) * 2 - 1 + 1e-12), np.ones(np.shape(s)), np.ones(np.shape(s))], -1))

    def rabo(p):
        k = suave(0.035, 0.1, np.abs(p[:, 0]))
        back = b.dorso(p)
        out = {n: w * (1 - k) for n, w in back.items()}
        out['lequeE'], out['lequeD'] = k * (p[:, 0] < 0), k * (p[:, 0] >= 0)
        return out
    a = np.sin(np.linspace(-1, 1, 17) * math.pi / 2)
    b.asa(two(lead), two(trail), lambda s: 0.0125 * np.maximum(0.16, 1 - np.abs(np.asarray(s) * 2 - 1) ** 1.6), (a + 1) / 2, (330, 420), nadadeira, rabo, 7, label='leque', flare=0)
    row = lambda t: {'nadD': (14 * onda(t, 1, 0.0), 0, 8 * onda(t, 1, 0.25)), 'nadE': (14 * onda(t, 1, 0.5), 0, -8 * onda(t, 1, 0.75)), 'nadD2': (0, 0, -14 - 10 * onda(t, 1, 0.1)), 'nadE2': (0, 0, 14 + 10 * onda(t, 1, 0.6))}
    fins = {'nadar': lambda t: par('nad', 4 * onda(t, 1, 0.1), 0, 8 * onda(t, 1, 0.3)), 'correr': lambda t: par('nad', 8, 22, -14), 'parado': row}
    amp = [(0, 0.02), (0.2, 0.01), (0.4, 0.014), (0.7, 0.05), (1, 0.12)]
    mamifero(b, amp, 0.62, (3.2, 40, 0.8, 1.0), (1.5, 30, 1.15, 1.55), (6.0, 56, 0.25), lambda t, k: fins[k](t), 1.3, 12, 0.8, 1.7)
    b.clips = [c for c in b.clips if c[0] != 'comer']
    b.clipe('comer', 3.2, quadros([(0, {}), (0.15, {'cabeca': (16, 4, 0), 'peito': (6, 0, 0), 'boca': (10, 0, 0), **par('nad', 10, -34, 6)}), (0.3, {'cabeca': (18, -5, 0), 'peito': (6, 0, 0), **par('nad', 14, -44, 2)}), (0.45, {'cabeca': (13, -2, 0), 'peito': (5, 0, 0), 'boca': (11, 0, 0), **par('nad', 4, -36, 8)}), (0.6, {'cabeca': (16, 3, 0), 'peito': (6, 0, 0), **par('nad', 14, -44, 2)}), (0.75, {'cabeca': (12, 1, 0), 'peito': (5, 0, 0), 'boca': (9, 0, 0), **par('nad', 6, -30, 6)}), (0.88, {'cabeca': (5, 0, 0)}), (1, {})], 48))
    return b.salva()


if __name__ == '__main__': peixe_boi()
