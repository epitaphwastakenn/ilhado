from MAR_kit import *


def narval():
    b = Bicho('narval', 4.2)
    b.espinha([('cabeca', (0, 0, 0.32)), ('peito', (0, 0, 0.15)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.1)), ('cauda2', (0, 0, -0.22)), ('cauda3', (0, 0.002, -0.33)), ('leque', (0, 0.002, -0.425))])
    b.osso('boca', (0, -0.025, 0.42), 'cabeca').osso('sopro', (0, 0.083, 0.36), 'cabeca').osso('bocaPonta', (0, -0.03, 0.49), 'cabeca')
    b.osso('nad', (0.07, -0.06, 0.27), 'peito', True)
    b.osso('nadE2', (-0.11, -0.085, 0.235), 'nadE').osso('nadD2', (0.11, -0.085, 0.235), 'nadD')
    b.osso('lequeE', (-0.05, 0.002, -0.45), 'leque').osso('lequeD', (0.05, 0.002, -0.45), 'leque')
    body = Tronco(
        [(0, 0.022), (0.005, 0.034), (0.025, 0.05), (0.06, 0.065), (0.11, 0.077), (0.17, 0.082), (0.3, 0.1), (0.45, 0.102), (0.6, 0.086), (0.75, 0.058), (0.88, 0.029), (0.96, 0.012), (1, 0.007)],
        [(0, -0.022), (0.005, -0.033), (0.025, -0.047), (0.07, -0.062), (0.14, -0.079), (0.3, -0.103), (0.45, -0.102), (0.6, -0.081), (0.75, -0.048), (0.88, -0.021), (0.96, -0.007), (1, -0.002)],
        [(0, 0.022), (0.004, 0.034), (0.025, 0.051), (0.06, 0.064), (0.12, 0.075), (0.28, 0.095), (0.44, 0.095), (0.6, 0.073), (0.75, 0.044), (0.87, 0.022), (0.94, 0.0145), (1, 0.017)],
        head=0.5, tail=-0.435, mid=0.47, round=[(0, 0.9, 0.95), (1, 1.1, 1)],
        mouth=dict(t0=0.0, t1=0.07, line=curva([(0, -0.012), (0.03, -0.018), (0.055, -0.013), (0.07, -0.006)]), roof=0.008, floor=0.01, tongue=0.005))

    def pele(i):
        p = i['p']
        y, z, t = p[..., 1], p[..., 2], i['t']
        big, fine = nuvem(p, 0.12, 3), nuvem(p, 0.015, 5)
        high = (y - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        c = np.zeros(t.shape + (3,)) + rgb('d5d6cd')
        c = mistura(c, 'a9aeaa', suave(0.35, 0.8, high + 0.1 * big) * 0.7)
        for size, seed, share in ((0.045, 3, 0.25), (0.026, 8, 0.1), (0.014, 12, 0.0)):
            d, who = pintas(p * vec(1, 1, 0.75), size, seed)
            cover = suave(0.22, 0.85, high + 0.16 * big + 0.25 * suave(0.2, 0.0, t) - share * 0.4)
            c = mistura(c, '3a434a', suave(0.5, 0.36, d + 0.1 * ruido(p, 0.008, seed)) * (who < cover) * 0.88)
        c = mistura(c, '2c343b', suave(0.78, 1.0, high + 0.1 * big) * 0.75 + suave(0.1, 0.02, t) * suave(0.45, 0.7, high) * 0.6)
        ridge = suave(0.006, 0.0, np.abs(p[..., 0])) * (high > 0.8) * suave(0.5, 0.53, t) * suave(0.7, 0.66, t)
        c = mistura(c, '1b2126', ridge * 0.6)
        hole = np.hypot(p[..., 0] / 0.011, (z - 0.36 + 0.25 * np.abs(p[..., 0])) / 0.0045) + (y < 0.05) * 9
        c = mistura(c, '0c0f11', suave(1.3, 0.7, hole))
        c = c * (1 + 0.05 * big + 0.05 * fine)[..., None]
        lips = np.abs(y - body.full(t, body.lip(t))[..., 1]) + (t > 0.075) * 9
        c = mistura(c, '1d2225', suave(0.004, 0.0008, lips) * 0.85)
        return mistura(c, faixa(t, [(0, 'c9918b'), (0.07, '4a2022')]), i['inside'])
    body.nasce(b, (450, 1010), pele, 33, 4, 6, (260, 100), jawrings=7)
    olho(b, body, 0.088, 0.002, 0.007, iris=('2e241c', '0d0907'), white='2b2624', ring='15191b')

    def presa(i):
        s, g = i['s'], i['g']
        twist = np.cos(g * 1 - s * 95)
        c = faixa(s, [(0, '8d7a5b'), (0.15, 'c9b88f'), (0.7, 'e2d8ba'), (0.93, 'f0ead6'), (1, 'fbf8ee')])
        c = mistura(c, '5f4f38', suave(-0.35, -0.95, twist) * suave(1.0, 0.85, s) * 0.8)
        c = mistura(c, '76704f', suave(0.1, 0.6, nuvem(i['p'], 0.02, 3)) * 0.35 * suave(0.5, 0, s))
        return c
    way = curva([(0, -0.012, 0.004, 0.455), (1, -0.022, 0.02, 0.975)])
    b.cano(way, curva([(0, 0.0112), (0.1, 0.0105), (0.6, 0.0068), (0.95, 0.0026), (1, 0.0006)]), np.concatenate([np.linspace(0, 0.94, 46), [0.975, 1]]), 8, (64, 560), presa, 'cabeca', label='presa', rib=lambda U, V: 1 + 0.13 * np.cos(V * tau - U * 95) * suave(1, 0.9, U))
    beico = lambda i: np.zeros(i['u'].shape + (3,)) + rgb('343c42')
    b.bola((-0.0125, 0.0048, 0.494), (0.0165, 0.0155, 0.012), (0, 0.03, 1), (30, 30), beico, 'cabeca', 5, 9, label='gengiva')

    def nadadeira(i):
        n = nuvem(i['p'], 0.04, 11)
        c = np.zeros(i['c'].shape + (3,)) + rgb('4a545a')
        d, who = pintas(i['p'], 0.016, 5)
        c = mistura(c, 'b9bdb7', suave(0.45, 0.3, d) * (who < 0.5) * 0.6)
        c = mistura(c, '22292e', suave(0.12, 0, i['c']) * 0.6 + suave(0.85, 1, i['c']) * 0.7)
        return c * (1 + 0.08 * n)[..., None]
    arm = haste(b, ['nad{}', 'nad{}2'], [0.075, 0.115], [0.012, 0.016])
    b.asa(curva([(0, 0.05, -0.05, 0.295), (0.3, 0.09, -0.072, 0.283), (0.7, 0.13, -0.094, 0.25), (1, 0.145, -0.096, 0.21)]), curva([(0, 0.05, -0.054, 0.23), (0.3, 0.083, -0.073, 0.216), (0.7, 0.118, -0.093, 0.193), (1, 0.14, -0.0955, 0.196)]), curva([(0, 0.011), (0.5, 0.0065), (1, 0.0016)]), np.linspace(0, 1, 7), (160, 180), nadadeira, arm, 5, both=True, label='peitoral')
    cauda(b, nadadeira, span=0.125, front=-0.395, root=0.1, sweep=0.03, tip=0.02, notch=0.022, y=0.003, size=(260, 400), rows=17, point=2.6)
    fins = {'nadar': lambda t: par('nad', 2 * onda(t, 1, 0.1), 0, 7 * onda(t, 1, 0.3)), 'correr': lambda t: par('nad', 8, 20, -12), 'parado': lambda t: par('nad', 6 * onda(t, 1, 0.2), 8 * onda(t), 8 + 10 * onda(t, 1, 0.4))}
    amp = [(0, 0.016), (0.2, 0.008), (0.4, 0.013), (0.7, 0.045), (1, 0.1)]
    mamifero(b, amp, 0.72, (2.2, 34, 0.85, 1.25), (1.1, 26, 1.25, 1.83), (5.0, 50, 0.3), lambda t, k: fins[k](t), 1.0, 11, 0.8, 1.4)
    salto(b, 1.9, 40, 0.8)
    return b.salva()


if __name__ == '__main__': narval()
