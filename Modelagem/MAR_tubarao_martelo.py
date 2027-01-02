from MAR_kit import *
from MAR_tubarao_tigre import guelras


def martelo():
    b = Bicho('tubarao_martelo', 3.4)
    b.espinha([('cabeca', (0, 0, 0.31)), ('peito', (0, 0, 0.16)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.06)), ('cauda2', (0, 0, -0.16)), ('cauda3', (0, 0.002, -0.25)), ('leque', (0, 0.004, -0.33))])
    b.osso('boca', (0, -0.012, 0.37), 'cabeca').osso('bocaPonta', (0, -0.03, 0.42), 'cabeca')
    b.osso('nad', (0.06, -0.04, 0.215), 'peito', True)
    b.osso('nadE2', (-0.12, -0.065, 0.165), 'nadE').osso('nadD2', (0.12, -0.065, 0.165), 'nadD')
    body = Tronco(
        [(0, 0.006), (0.01, 0.014), (0.05, 0.024), (0.1, 0.034), (0.18, 0.06), (0.32, 0.091), (0.48, 0.084), (0.7, 0.05), (0.88, 0.024), (1, 0.018)],
        [(0, -0.008), (0.01, -0.014), (0.05, -0.024), (0.1, -0.036), (0.18, -0.055), (0.32, -0.074), (0.5, -0.066), (0.7, -0.038), (0.88, -0.018), (1, -0.015)],
        [(0, 0.045), (0.01, 0.062), (0.05, 0.072), (0.1, 0.066), (0.16, 0.06), (0.32, 0.076), (0.5, 0.062), (0.7, 0.037), (0.88, 0.018), (1, 0.0125)],
        head=0.475, tail=-0.34, mid=0.45, round=[(0, 0.8, 1.0), (0.3, 0.95, 1.0), (1, 1, 1)],
        mouth=dict(t0=0.055, t1=0.13, half=0.041, round=2.2, roof=0.02, floor=-0.01, share=0.14, pack=1.6, soft=0.3))

    def cor(p, high, edge=0.42):
        big, fine = nuvem(p, 0.1, 3), nuvem(p, 0.012, 5)
        c = np.zeros(high.shape + (3,)) + rgb('d2cdbf')
        c = mistura(c, '978d7a', suave(edge - 0.1, edge + 0.08, high + 0.05 * big))
        c = mistura(c, '736a59', suave(edge + 0.1, edge + 0.3, high + 0.06 * big))
        c = mistura(c, '554e43', suave(0.8, 1.0, high + 0.05 * big) * 0.8)
        return c * (1 + 0.06 * big + 0.06 * fine)[..., None]

    def pele(i):
        p = i['p']
        y, z, t = p[..., 1], p[..., 2], i['t']
        high = (y - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        c = cor(p, high)
        c = guelras(c, p, None, [0.262, 0.247, 0.232, 0.218, 0.205], -0.032, 0.028)
        for k in range(6):
            zc = 0.2 - 0.09 * k
            s = y - 0.03 - 0.01 * math.sin(k * 3.3) - 0.5 * math.sin(k * 1.9) * (z - zc)
            c = mistura(c, 'd0c6b0', suave(0.0014, 0.0005, np.abs(s)) * suave(0.035, 0.02, np.abs(z - zc)) * (np.sign(p[..., 0]) == (1 if k % 2 else -1)) * 0.45)
        lips = np.linalg.norm(p - body.full(t, body.lip(t)) * np.stack([np.sign(p[..., 0] + 1e-9), np.ones_like(t), np.ones_like(t)], -1), axis=-1)
        c = mistura(c, '463530', suave(0.006, 0.001, lips) * (t > 0.053) * (t < 0.14) * 0.85)
        gum = faixa(t, [(0.055, 'c98d86'), (0.08, '9a4b48'), (0.1, '5b1f22'), (0.13, '1d0809')])
        return mistura(c, gum, i['inside'])
    body.nasce(b, (430, 1010), pele, 32, 4, 7, (270, 110), jawrings=9)
    dentes(b, body, 10, 0.0095, 0.0046, 'cabeca', lean=0.1, pack=2.1, jut=0.1, t_end=0.86)
    dentes(b, body, 9, 0.0085, 0.0042, 'boca', upper=False, pack=2.1, lean=0.1, jut=0.1, t_end=0.84)
    S = 0.152
    frente = lambda s: np.stack([(s * 2 - 1) * S, 0.004 + 0.006 * (1 - (s * 2 - 1) ** 2), 0.487 - 0.052 * np.abs(s * 2 - 1) ** 1.7 - 0.006 * np.cos((s * 2 - 1) * 9.42) ** 2 * (np.abs(s * 2 - 1) < 0.84) + 0.004], -1)
    tras = lambda s: np.stack([(s * 2 - 1) * S * 0.985, 0.002 + 0.006 * (1 - (s * 2 - 1) ** 2), 0.392 - 0.008 * np.abs(s * 2 - 1) - 0.035 * np.exp(-(((s * 2 - 1)) / 0.33) ** 2) + 0.022 * np.abs(s * 2 - 1) ** 9], -1)

    def testa(i):
        p = i['p']
        a = np.abs(p[..., 0]) / S
        c = cor(p, np.where(i['side'] * 1.0 > 0, 0.95 - 0.5 * suave(0.12, 0, i['c']), 0.1 + 0.45 * suave(0.1, 0, i['c'])))
        pore, _ = pintas(p, 0.0065, 21)
        c = mistura(c, '4a4238', suave(0.24, 0.12, pore) * suave(0.5, 0.3, i['c']) * 0.55)
        nose = np.hypot((a - 0.76) / 0.055, (i['c'] - 0.045) / 0.02)
        c = mistura(c, '17130f', suave(1.2, 0.7, nose))
        c = mistura(c, '3e372e', suave(0.016, 0.004, np.abs(i['c'] - 0.05)) * suave(0.3, 0.45, a) * suave(0.78, 0.7, a) * 0.6)
        return c
    k = np.linspace(-1, 1, 23)
    b.asa(frente, tras, lambda s: 0.0135 - 0.001 * np.abs(s * 2 - 1) + 0.004 * suave(0.8, 0.97, np.abs(s * 2 - 1)) - 0.006 * suave(0.975, 1.0, np.abs(s * 2 - 1)), (k + 1) / 2, (260, 420), testa, 'cabeca', 6, label='martelo', flare=0, sharp=1.9)

    def iris(i):
        a = i['a'] / (math.pi / 2)
        c = np.zeros(a.shape + (3,)) + rgb('b0a173')
        c = mistura(c, '4b4230', suave(0.5, 0.75, a))
        c = mistura(c, '050505', suave(0.5, 0.4, a))
        c = mistura(c, '0e0d0b', suave(0.82, 0.95, a))
        fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
        return mistura(c, 'ffffff', suave(0.17, 0.1, np.hypot(fx - 0.22, fy - 0.34)) * 0.95)
    for sign in (1, -1): b.bola((S * 0.992 * sign, 0.004, 0.424), (0.0115, 0.0115, 0.0085), (sign, 0.05, 0.12), (56, 56), iris, 'cabeca', 6, 10, label='olho')

    def nadadeira(i):
        c_, s = i['c'], np.broadcast_to(i['s'], i['c'].shape)
        c = cor(i['p'], np.where((i['side'] < 0) & bool(i.get('claro')), 0.15, 0.8))
        c = mistura(c, '3d372f', suave(0.75, 1.0, s + 0.1 * nuvem(i['p'], 0.04, 5)) * 0.6 + suave(0.1, 0, c_) * 0.25)
        return mistura(c, '4b453b', suave(0.75, 1.0, c_ + 0.1 * nuvem(i['p'] * vec(1, 1, 0.3), 0.02, 9)) * 0.5)
    arm = haste(b, ['nad{}', 'nad{}2'], [0.07, 0.12], [0.013, 0.02])
    b.asa(curva([(0, 0.045, -0.035, 0.252), (0.3, 0.095, -0.053, 0.22), (0.7, 0.15, -0.075, 0.16), (1, 0.176, -0.084, 0.118)]), curva([(0, 0.045, -0.04, 0.172), (0.3, 0.085, -0.055, 0.16), (0.7, 0.138, -0.075, 0.119), (1, 0.172, -0.0845, 0.106)]), curva([(0, 0.01), (0.5, 0.0055), (1, 0.0014)]), np.linspace(0, 1, 8), (180, 190), troca(nadadeira, claro=1), arm, 5, both=True, label='peitoral')
    b.asa(curva([(0, 0, 0.065, 0.14), (0.3, 0, 0.125, 0.098), (0.7, 0, 0.205, 0.045), (1, 0, 0.245, 0.0)]), curva([(0, 0, 0.065, 0.022), (0.3, 0, 0.112, 0.034), (0.7, 0, 0.188, 0.01), (1, 0, 0.241, -0.014)]), curva([(0, 0.0105), (0.5, 0.006), (1, 0.0014)]), np.linspace(0, 1, 9), (170, 220), nadadeira, b.dorso, 5, label='dorsal')
    small = lambda le, te, both=False: b.asa(curva(le), curva(te), curva([(0, 0.0045), (1, 0.0011)]), np.linspace(0, 1, 5), (60, 70), nadadeira, (lambda p, side: b.dorso(p)) if both else b.dorso, 4, both=both, label='aleta')
    small([(0, 0, 0.036, -0.17), (0.5, 0, 0.056, -0.198), (1, 0, 0.068, -0.228)], [(0, 0, 0.032, -0.21), (0.5, 0, 0.046, -0.216), (1, 0, 0.064, -0.246)])
    small([(0, 0, -0.026, -0.165), (0.5, 0, -0.05, -0.195), (1, 0, -0.066, -0.222)], [(0, 0, -0.022, -0.212), (0.5, 0, -0.04, -0.214), (1, 0, -0.063, -0.234)])
    small([(0, 0.016, -0.05, -0.04), (0.5, 0.04, -0.074, -0.063), (1, 0.056, -0.088, -0.092)], [(0, 0.014, -0.046, -0.09), (0.5, 0.034, -0.066, -0.093), (1, 0.054, -0.0875, -0.104)], True)
    le = curva([(0, 0, -0.092, -0.42), (0.12, 0, -0.066, -0.392), (0.3, 0, -0.027, -0.35), (0.42, 0, 0.004, -0.318), (0.55, 0, 0.055, -0.352), (0.75, 0, 0.13, -0.412), (0.9, 0, 0.182, -0.462), (1, 0, 0.206, -0.49)])
    te = curva([(0, 0, -0.094, -0.426), (0.12, 0, -0.072, -0.424), (0.3, 0, -0.034, -0.398), (0.42, 0, 0.0, -0.38), (0.55, 0, 0.04, -0.394), (0.75, 0, 0.106, -0.446), (0.86, 0, 0.148, -0.486), (0.91, 0, 0.17, -0.482), (1, 0, 0.203, -0.5)])
    b.asa(le, te, curva([(0, 0.0015), (0.3, 0.0075), (0.42, 0.0115), (0.55, 0.0075), (1, 0.0015)]), [0, 0.06, 0.13, 0.22, 0.31, 0.38, 0.43, 0.49, 0.57, 0.67, 0.77, 0.85, 0.91, 0.96, 1], (190, 330), troca(nadadeira, s=0.3), 'leque', 5, label='leque', flare=0)
    tubarao(b, [(0, 0.045), (0.15, 0.018), (0.35, 0.016), (0.65, 0.052), (1, 0.13)], (1.9, 32, 0.8, 1.68), (0.8, 24, 1.1, 2.1), (4.0, 44, 0.42), 30)
    return b.salva()


if __name__ == '__main__': martelo()
