from MAR_kit import *


def golfinho():
    b = Bicho('golfinho', 2.4)
    b.espinha([('cabeca', (0, 0, 0.3)), ('peito', (0, 0, 0.13)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.1)), ('cauda2', (0, 0, -0.22)), ('cauda3', (0, 0.002, -0.33)), ('leque', (0, 0.003, -0.425))])
    b.osso('boca', (0, -0.012, 0.355), 'cabeca').osso('sopro', (0, 0.083, 0.315), 'cabeca').osso('bocaPonta', (0, -0.03, 0.47), 'cabeca')
    b.osso('nad', (0.065, -0.055, 0.235), 'peito', True)
    b.osso('nadE2', (-0.125, -0.085, 0.185), 'nadE').osso('nadD2', (0.125, -0.085, 0.185), 'nadD')
    b.osso('lequeE', (-0.06, 0.003, -0.45), 'leque').osso('lequeD', (0.06, 0.003, -0.45), 'leque')
    body = Tronco(
        [(0, -0.012), (0.01, 0.002), (0.04, 0.009), (0.075, 0.016), (0.095, 0.03), (0.14, 0.056), (0.2, 0.072), (0.3, 0.091), (0.42, 0.1), (0.55, 0.09), (0.7, 0.063), (0.85, 0.034), (0.95, 0.017), (1, 0.009)],
        [(0, -0.034), (0.01, -0.046), (0.04, -0.054), (0.085, -0.059), (0.14, -0.064), (0.22, -0.083), (0.35, -0.098), (0.5, -0.092), (0.7, -0.054), (0.85, -0.024), (0.95, -0.009), (1, -0.002)],
        [(0, 0.01), (0.01, 0.021), (0.04, 0.027), (0.08, 0.035), (0.115, 0.05), (0.165, 0.065), (0.25, 0.079), (0.38, 0.088), (0.5, 0.08), (0.68, 0.046), (0.85, 0.018), (0.93, 0.013), (1, 0.015)],
        head=0.5, tail=-0.43, mid=0.47, round=[(0, 0.9, 1.0), (0.5, 1, 1), (0.8, 1.15, 1), (1, 1.2, 1)],
        mouth=dict(t0=0.0, t1=0.155, line=curva([(0, -0.023), (0.05, -0.024), (0.1, -0.02), (0.135, -0.011), (0.155, -0.004)]), roof=0.007, floor=0.008, tongue=0.005))
    top, flank, belly = '46535f', '7f8d98', 'd3cdc6'

    def pele(i):
        p, n = i['p'], i['n']
        t = i.get('t')
        big, fine = nuvem(p, 0.12, 3), nuvem(p, 0.02, 5)
        high = (p[..., 1] - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        cape = 0.66 + 0.1 * np.sin((t - 0.18) * 9) - 0.2 * suave(0.55, 0.85, t) + 0.03 * big
        c = np.zeros(t.shape + (3,)) + rgb(belly)
        c = mistura(c, flank, suave(0.2, 0.34, high + 0.04 * big + 0.1 * suave(0.5, 0.9, t)))
        c = mistura(c, flank, suave(0.72, 0.92, t) * 0.8)
        c = mistura(c, top, suave(cape - 0.05, cape + 0.07, high))
        c = mistura(c, '39444f', suave(0.86, 1.0, high) * 0.7)
        beak = suave(0.11, 0.08, t)
        c = mistura(c, top, beak * suave(-0.026, -0.016, p[..., 1]) * 0.85)
        dy = p[..., 1] + 0.006
        c = mistura(c, '313a44', suave(0.018, 0.006, np.abs(dy + (t - 0.172) * 0.14)) * suave(0.1, 0.125, t) * suave(0.215, 0.18, t) * 0.75)
        band = np.abs(p[..., 1] + 0.004 + (t - 0.17) * 0.5)
        c = mistura(c, '55626d', suave(0.014, 0.004, band) * suave(0.17, 0.19, t) * suave(0.3, 0.27, t) * 0.55)
        hole = np.hypot((p[..., 0]) / 0.011, (t - 0.2 - 0.25 * np.abs(p[..., 0])) / 0.004)
        c = mistura(c, '14181c', suave(1.3, 0.7, hole) * (high > 0.6))
        c = mistura(c, '2b343c', suave(2.6, 1.2, hole) * 0.5 * (high > 0.6))
        c = c * (1 + 0.05 * big + 0.035 * fine)[..., None]
        for k in range(4):
            q = p[..., 1] - (-0.05 + 0.017 * k) - 0.25 * np.sin(k * 2.1) * (t - 0.5) - 0.006 * np.sin(t * 40 + k)
            c = mistura(c, 'c9d2d8', suave(0.0016, 0.0006, np.abs(q)) * suave(0.0, 0.1, ruido(p * vec(0.01, 0.2, 1), 0.06, 40 + k)) * 0.16)
        lipline = np.abs(p[..., 1] - body.full(t, body.lip(t))[..., 1]) * (t < 0.162)
        c = mistura(c, '232a30', suave(0.0035, 0.0008, lipline) * (t < 0.162) * 0.8)
        return mistura(c, faixa(t, [(0, 'd99a92'), (0.11, 'b96a66'), (0.16, '5a2526')]), i['inside'])
    b_size = (420, 1000)
    body.nasce(b, b_size, pele, 30, 4, 6, (300, 150), jawrings=8)
    olho(b, body, 0.175, -0.006, 0.0085, iris=('3a2b20', '15100c'), white='4a4038', ring='20262c')
    dentes(b, body, 11, 0.0036, 0.0017, 'cabeca', pack=1.0, jut=0.02)
    dentes(b, body, 11, 0.0036, 0.0017, 'boca', upper=False, pack=1.0, jut=0.02)

    def nadadeira(i):
        edge = suave(0.12, 0.0, i['c']) + suave(0.9, 1.0, i['c'])
        c = np.zeros(i['s'].shape + (3,)) + rgb('4c5965')
        c = mistura(c, '94a0a8', (i['side'] < 0) * 0.45 * suave(0.95, 0.3, i['s']))
        c = mistura(c, '333d46', np.clip(edge, 0, 1) * 0.6)
        c = mistura(c, 'aab4ba', suave(0.45, 0.8, nuvem(i['p'] * vec(1, 1, 0.25), 0.02, 9)) * 0.3)
        return c * (1 + 0.07 * nuvem(i['p'], 0.05, 11))[..., None]
    peitoral = haste(b, ['nad{}', 'nad{}2'], [0.07, 0.125], [0.012, 0.02])
    b.asa(curva([(0, 0.05, -0.045, 0.262), (0.3, 0.098, -0.073, 0.237), (0.7, 0.145, -0.1, 0.19), (1, 0.168, -0.113, 0.142)]), curva([(0, 0.05, -0.05, 0.196), (0.3, 0.088, -0.074, 0.187), (0.7, 0.13, -0.099, 0.155), (1, 0.164, -0.1135, 0.131)]), curva([(0, 0.011), (0.5, 0.006), (1, 0.0016)]), np.linspace(0, 1, 7), (150, 190), nadadeira, peitoral, 5, both=True, label='peitoral')
    b.asa(curva([(0, 0, 0.085, 0.075), (0.3, 0, 0.122, 0.026), (0.65, 0, 0.158, -0.022), (1, 0, 0.18, -0.072)]), curva([(0, 0, 0.083, -0.05), (0.3, 0, 0.112, -0.043), (0.65, 0, 0.146, -0.052), (1, 0, 0.178, -0.083)]), curva([(0, 0.01), (0.5, 0.0055), (1, 0.0014)]), np.linspace(0, 1, 7), (150, 190), nadadeira, b.dorso, 5, label='dorsal')
    cauda(b, nadadeira, span=0.135, front=-0.39, root=0.085, sweep=0.082, tip=0.012, notch=0.012, y=0.004, size=(200, 300))

    fins = {'nadar': lambda t: par('nad', 2 * onda(t, 1, 0.1), 0, 5 * onda(t, 1, 0.3)), 'correr': lambda t: par('nad', 8, 22, -14), 'parado': lambda t: par('nad', 6 * onda(t, 1, 0.2), 6 * onda(t, 1), 10 + 8 * onda(t, 1, 0.4))}
    amp = [(0, 0.02), (0.2, 0.01), (0.4, 0.014), (0.7, 0.045), (1, 0.105)]
    mamifero(b, amp, 0.75, (1.3, 24, 0.85, 1.9), (0.55, 20, 1.35, 2.4), (4.0, 40, 0.28), lambda t, k: fins[k](t))
    salto(b, 1.5, 36)
    return b.salva()


if __name__ == '__main__': golfinho()
