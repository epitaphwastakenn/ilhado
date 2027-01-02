from MAR_kit import *


def guelras(c, p, n, spots, y0, y1, width=0.0018, slant=0.05, color='1d2226', ripple=0.0):
    for z in spots:
        k = suave(y0 - 0.004, y0 + 0.006, p[..., 1]) * suave(y1 + 0.004, y1 - 0.006, p[..., 1])
        d = p[..., 2] - z - slant * (p[..., 1] - (y0 + y1) / 2) + 9 * (p[..., 1] - (y0 + y1) / 2) ** 2
        c = c * (1 - 0.3 * suave(width * 5, 0, d) * suave(-width * 0.5, width, d) * k)[..., None]
        c = mistura(c, color, suave(width, width * 0.45, np.abs(d)) * k)
        c = c * (1 + 0.16 * suave(-width * 4, -width, d) * suave(0, -width, d) * k)[..., None]
    return c


def tigre():
    b = Bicho('tubarao_tigre', 3.8)
    b.espinha([('cabeca', (0, 0, 0.29)), ('peito', (0, 0, 0.14)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.06)), ('cauda2', (0, 0, -0.16)), ('cauda3', (0, 0.002, -0.25)), ('leque', (0, 0.004, -0.33))])
    b.osso('boca', (0, -0.012, 0.392), 'cabeca').osso('bocaPonta', (0, -0.03, 0.44), 'cabeca')
    b.osso('nad', (0.07, -0.045, 0.235), 'peito', True)
    b.osso('nadE2', (-0.14, -0.075, 0.18), 'nadE').osso('nadD2', (0.14, -0.075, 0.18), 'nadD')
    body = Tronco(
        [(0, 0.0), (0.008, 0.016), (0.03, 0.033), (0.08, 0.053), (0.17, 0.077), (0.32, 0.096), (0.5, 0.083), (0.7, 0.053), (0.88, 0.027), (1, 0.021)],
        [(0, -0.012), (0.008, -0.02), (0.03, -0.03), (0.08, -0.046), (0.17, -0.068), (0.32, -0.085), (0.5, -0.074), (0.7, -0.042), (0.88, -0.019), (1, -0.016)],
        [(0, 0.028), (0.006, 0.045), (0.03, 0.064), (0.08, 0.077), (0.17, 0.089), (0.32, 0.091), (0.5, 0.072), (0.7, 0.042), (0.88, 0.021), (1, 0.014)],
        head=0.5, tail=-0.34, mid=[(0, 0.5), (0.1, 0.45), (0.4, 0.42), (1, 0.5)], round=[(0, 0.8, 1.0), (0.3, 0.9, 1.0), (1, 1, 1)],
        mouth=dict(t0=0.045, t1=0.135, half=0.06, round=2.2, roof=0.03, floor=-0.016, share=0.16, pack=1.6, soft=0.3))
    low = '5d6a62'

    def pele(i):
        p = i['p']
        z, y, t = p[..., 2], p[..., 1], i['t']
        big, fine = nuvem(p, 0.1, 3), nuvem(p, 0.014, 5)
        high = (y - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        edge = 0.4 - 0.12 * suave(0.55, 0.95, t) - 0.06 * suave(0.12, 0.0, t)
        c = np.zeros(t.shape + (3,)) + rgb('cfcdbf')
        c = mistura(c, '8b9488', suave(edge - 0.13, edge + 0.03, high + 0.07 * big + 0.03 * fine))
        c = mistura(c, low, suave(edge + 0.06, edge + 0.24, high + 0.05 * big))
        c = mistura(c, '39443f', suave(0.74, 1.0, high + 0.05 * big) * 0.85)
        warp = z + 0.016 * ruido(p * vec(1, 1, 0.6), 0.05, 8) + 0.1 * (y - 0.02)
        bar = np.cos(warp * tau / 0.043)
        rag = ruido(p * vec(1, 1, 2.2), 0.03, 12)
        stripe = suave(0.1, 0.55, bar + 0.55 * rag) * suave(edge + 0.02, edge + 0.3, high + 0.14 * ruido(p * vec(0.3, 0.3, 1), 0.02, 15)) * suave(0.14, 0.26, t)
        c = mistura(c, '232b2a', stripe * 0.86)
        d, who = pintas(p, 0.03, 4)
        c = mistura(c, '27302e', suave(0.34, 0.2, d) * (who > 0.45) * suave(edge + 0.02, edge + 0.16, high) * 0.6 * suave(0.1, 0.2, t))
        c = guelras(c, p, None, [0.288, 0.272, 0.256, 0.24, 0.225], -0.035, 0.036)
        pore, _ = pintas(p, 0.0075, 21)
        c = mistura(c, '2a3230', suave(0.24, 0.12, pore) * suave(0.1, 0.05, t) * 0.55)
        nose = np.hypot((np.abs(p[..., 0]) - 0.041) / 0.011, (z - 0.474) / 0.005) + (y > -0.005) * 9
        c = mistura(c, '14181a', suave(1.1, 0.7, nose))
        for k in range(5):
            s = y - 0.02 - 0.012 * math.sin(k * 3.3) - (0.35 * math.sin(k * 1.9)) * (z - 0.24 + 0.1 * k)
            c = mistura(c, 'b9bfb4', suave(0.0016, 0.0005, np.abs(s)) * suave(0.045, 0.03, np.abs(z - 0.24 + 0.1 * k)) * 0.5)
        c = c * (1 + 0.06 * big + 0.06 * fine)[..., None]
        lips = np.linalg.norm(p - body.full(t, body.lip(t)) * np.stack([np.sign(p[..., 0] + 1e-9), np.ones_like(t), np.ones_like(t)], -1), axis=-1)
        close = (t > 0.043) & (t < 0.145)
        c = mistura(c, '3a2c2a', suave(0.007, 0.001, lips) * close * 0.85)
        gum = faixa(t, [(0.045, 'c98d86'), (0.07, '9a4b48'), (0.1, '5b1f22'), (0.135, '1d0809')])
        return mistura(c, gum * (1 + 0.15 * fine)[..., None], i['inside'])
    body.nasce(b, (470, 1010), pele, 32, 4, 7, (330, 130), jawrings=10)
    olho(b, body, 0.098, 0.014, 0.0115, iris=('8f8a72', '3a382e'), white='1a1c1c', ring='0c0e0e', pupil=0.5, sink=0.5)
    dentes(b, body, 13, 0.0125, 0.0058, 'cabeca', lean=0.15, pack=2.1, jut=0.1, t_end=0.86)
    dentes(b, body, 12, 0.0125, 0.0055, 'boca', upper=False, pack=2.1, lean=0.1, jut=0.2, t_end=0.84)

    def nadadeira(i):
        c_ = i['c']
        s = np.broadcast_to(i['s'], c_.shape)
        n = nuvem(i['p'], 0.05, 11)
        c = np.zeros(s.shape + (3,)) + rgb('55625b')
        c = mistura(c, 'c6c5b8', (i['side'] < 0) * i.get('claro', 0) * suave(1.05, 0.75, s + 0.1 * n))
        c = mistura(c, '2b3432', suave(0.75, 1.0, s + 0.1 * n) * 0.7 + suave(0.1, 0, c_) * 0.3)
        c = mistura(c, '333d3a', suave(0.72, 1.0, c_ + 0.12 * nuvem(i['p'] * vec(1, 1, 0.3), 0.02, 9)) * 0.55)
        return c * (1 + 0.08 * n + 0.05 * nuvem(i['p'], 0.012, 4))[..., None]
    asa = haste(b, ['nad{}', 'nad{}2'], [0.08, 0.14], [0.014, 0.025])
    b.asa(curva([(0, 0.05, -0.04, 0.275), (0.3, 0.115, -0.062, 0.238), (0.7, 0.19, -0.09, 0.165), (1, 0.226, -0.104, 0.108)]), curva([(0, 0.05, -0.046, 0.185), (0.3, 0.104, -0.064, 0.17), (0.7, 0.176, -0.09, 0.118), (1, 0.222, -0.104, 0.096)]), curva([(0, 0.012), (0.5, 0.0065), (1, 0.0015)]), np.linspace(0, 1, 8), (190, 200), troca(nadadeira, claro=1), asa, 5, both=True, label='peitoral')
    b.asa(curva([(0, 0, 0.075, 0.115), (0.3, 0, 0.118, 0.075), (0.7, 0, 0.165, 0.03), (1, 0, 0.187, -0.004)]), curva([(0, 0, 0.075, -0.012), (0.3, 0, 0.108, 0.005), (0.7, 0, 0.152, -0.003), (1, 0, 0.183, -0.018)]), curva([(0, 0.011), (0.5, 0.006), (1, 0.0014)]), np.linspace(0, 1, 7), (170, 180), nadadeira, b.dorso, 5, label='dorsal')
    small = lambda le, te, size=(60, 70), both=False, k=0.005: b.asa(curva(le), curva(te), curva([(0, k), (1, 0.0012)]), np.linspace(0, 1, 5), size, nadadeira, (lambda p, side: b.dorso(p)) if both else b.dorso, 4, both=both, label='aleta')
    small([(0, 0, 0.04, -0.17), (0.5, 0, 0.06, -0.195), (1, 0, 0.073, -0.222)], [(0, 0, 0.036, -0.212), (0.5, 0, 0.052, -0.216), (1, 0, 0.069, -0.236)])
    small([(0, 0, -0.03, -0.18), (0.5, 0, -0.05, -0.203), (1, 0, -0.064, -0.228)], [(0, 0, -0.026, -0.219), (0.5, 0, -0.043, -0.222), (1, 0, -0.061, -0.24)])
    small([(0, 0.02, -0.055, -0.045), (0.5, 0.05, -0.078, -0.07), (1, 0.068, -0.09, -0.1)], [(0, 0.018, -0.052, -0.1), (0.5, 0.042, -0.072, -0.103), (1, 0.066, -0.0895, -0.112)], both=True)
    le = curva([(0, 0, -0.098, -0.428), (0.12, 0, -0.07, -0.397), (0.3, 0, -0.028, -0.35), (0.42, 0, 0.004, -0.318), (0.55, 0, 0.05, -0.355), (0.75, 0, 0.115, -0.42), (0.9, 0, 0.158, -0.468), (1, 0, 0.18, -0.496)])
    te = curva([(0, 0, -0.1, -0.434), (0.12, 0, -0.076, -0.432), (0.3, 0, -0.035, -0.403), (0.42, 0, 0.0, -0.384), (0.55, 0, 0.037, -0.398), (0.75, 0, 0.092, -0.452), (0.86, 0, 0.127, -0.49), (0.91, 0, 0.146, -0.486), (1, 0, 0.177, -0.506)])
    b.asa(le, te, curva([(0, 0.0015), (0.3, 0.008), (0.42, 0.0125), (0.55, 0.008), (1, 0.0015)]), [0, 0.06, 0.13, 0.22, 0.31, 0.38, 0.43, 0.49, 0.57, 0.67, 0.77, 0.85, 0.91, 0.96, 1], (190, 330), troca(nadadeira, s=0.3), 'leque', 5, label='leque', flare=0)
    tubarao(b, [(0, 0.03), (0.15, 0.014), (0.35, 0.016), (0.65, 0.05), (1, 0.125)], (2.1, 32, 0.8, 1.65), (0.85, 24, 1.15, 2.0), (4.2, 44, 0.42))
    return b.salva()


if __name__ == '__main__': tigre()
