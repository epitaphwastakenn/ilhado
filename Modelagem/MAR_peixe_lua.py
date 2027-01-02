from MAR_kit import *


def peixe_lua():
    b = Bicho('peixe_lua', 2.2)
    b.osso('corpo', (0, 0, 0)).osso('cabeca', (0, 0, 0.27), 'corpo').osso('boca', (0, -0.012, 0.44), 'cabeca').osso('bocaPonta', (0, 0, 0.5), 'cabeca')
    b.osso('dorsal', (0, 0.27, -0.25), 'corpo').osso('dorsal2', (0, 0.47, -0.31), 'dorsal').osso('anal', (0, -0.27, -0.25), 'corpo').osso('anal2', (0, -0.47, -0.31), 'anal')
    b.osso('leque', (0, 0, -0.33), 'corpo').osso('nad', (0.098, 0.005, 0.12), 'corpo', True)
    body = Tronco(
        [(0, 0.016), (0.012, 0.03), (0.05, 0.05), (0.12, 0.115), (0.25, 0.215), (0.42, 0.295), (0.6, 0.325), (0.8, 0.318), (0.94, 0.29), (1, 0.262)],
        [(0, -0.018), (0.012, -0.033), (0.05, -0.055), (0.12, -0.125), (0.25, -0.225), (0.42, -0.3), (0.6, -0.325), (0.8, -0.316), (0.94, -0.288), (1, -0.26)],
        [(0, 0.014), (0.012, 0.024), (0.05, 0.038), (0.12, 0.066), (0.25, 0.098), (0.4, 0.108), (0.6, 0.088), (0.8, 0.052), (0.94, 0.026), (1, 0.015)],
        head=0.5, tail=-0.38, mid=0.5, round=(1.0, 0.95),
        mouth=dict(t0=0.0, t1=0.045, line=curva([(0, -0.001), (0.03, -0.003), (0.045, -0.002)]), roof=0.012, floor=0.012, tongue=0.0, soft=0.4))

    def couro(p, high):
        big, mid, fine = nuvem(p, 0.13, 3), nuvem(p, 0.035, 6), nuvem(p, 0.008, 5)
        c = faixa(np.clip(high + 0.14 * big, 0, 1), [(0, 'c9ccc8'), (0.45, 'a5adaf'), (0.8, '77838a'), (1, '55626a')])
        d, who = pintas(p * vec(0.6, 1, 1), 0.06, 14)
        c = mistura(c, 'e3e4de', suave(0.42, 0.24, d + 0.25 * ruido(p, 0.02, 4)) * (who > 0.35) * 0.65)
        net = np.abs(ruido(p, 0.03, 9))
        c = mistura(c, '5f6c74', suave(0.1, 0.0, net) * suave(0.25, 0.7, high) * 0.35)
        return c * (1 + 0.08 * mid + 0.08 * fine)[..., None]

    def pele(i):
        p, t = i['p'], i['t']
        y, z = p[..., 1], p[..., 2]
        c = couro(p, (y + 0.32) / 0.64)
        gill = np.hypot((z - 0.155) / 0.012, (y - 0.006) / 0.032)
        c = mistura(c, '20272b', suave(1.15, 0.75, gill))
        c = mistura(c, 'e0ded6', suave(0.35, 0.0, np.abs(gill - 1.5)) * 0.35)
        ring = np.hypot(z - body.z(0.165), y - 0.032)
        for w in (0.03, 0.036, 0.043): c = c * (1 - 0.18 * suave(0.0025, 0.0006, np.abs(ring - w)))[..., None]
        fold = sum(np.exp(-((z + 0.335 - 0.012 * np.cos(y * 60) - k) / 0.004) ** 2) for k in (0, 0.016))
        c = c * (1 - 0.3 * fold)[..., None]
        lips = suave(0.022, 0.006, t)
        c = mistura(c, 'd8cfc4', lips * 0.85)
        return mistura(c, faixa(t, [(0, 'c98f88'), (0.045, '4a2223')]), i['inside'])
    vida = lambda p: {'corpo': 1 - suave(0.2, 0.34, p[:, 2]) - 0 * p[:, 2], 'cabeca': suave(0.2, 0.34, p[:, 2])}
    body.nasce(b, (620, 560), pele, 24, 3, 9, (120, 50), jawrings=5, skin=vida)
    olho(b, body, 0.165, 0.032, 0.022, iris=('c2b48a', '4a4438'), white='6e7376', ring='3b444a', pupil=0.5, size=72, sink=0.5)
    for top in (True, False):
        y = 1.0 if top else -1.0

        def pano(i, top=top):
            p, c_ = i['p'], i['c']
            s = np.broadcast_to(i['s'], c_.shape)
            c = mistura(couro(p, np.full(c_.shape, 0.75)), '4c5961', suave(0.1, 0.8, s) * 0.7)
            c = c * (1 - 0.14 * suave(0.5, 1, np.cos(c_ * 60 + 4 * ruido(p, 0.05, 2))) * suave(0.1, 0.4, s))[..., None]
            return mistura(c, '36424a', suave(0.9, 1, c_) * 0.5)
        names = ('dorsal', 'dorsal2') if top else ('anal', 'anal2')

        def skin(p, names=names, y=y):
            h = p[:, 1] * y
            k, m = suave(0.23, 0.33, h), suave(0.4, 0.53, h)
            return {'corpo': 1 - k, names[0]: k * (1 - m), names[1]: k * m}
        b.asa(curva([(0, 0, 0.2 * y, -0.16), (0.3, 0, 0.36 * y, -0.19), (0.65, 0, 0.53 * y, -0.245), (0.9, 0, 0.625 * y, -0.3), (1, 0, 0.645 * y, -0.328)]), curva([(0, 0, 0.2 * y, -0.352), (0.3, 0, 0.33 * y, -0.356), (0.65, 0, 0.5 * y, -0.348), (0.9, 0, 0.61 * y, -0.35), (1, 0, 0.64 * y, -0.35)]), curva([(0, 0.03), (0.3, 0.019), (0.7, 0.01), (1, 0.003)]), np.linspace(0, 1, 11), (190, 330), pano, skin, 6, label=names[0], flare=0.3)

    def leme(i):
        p = i['p']
        c = couro(p, np.full(i['c'].shape, 0.6))
        c = c * (1 - 0.16 * suave(0.4, 1, np.cos(p[..., 1] * 90)) * suave(0.3, 0.8, i['c']))[..., None]
        return mistura(c, '4c5961', suave(0.85, 1, i['c']) * 0.6)
    traz = lambda s: np.stack([np.zeros(np.shape(s)), (np.asarray(s, float) * 2 - 1) * 0.3, -0.37 - 0.1 * (1 - np.abs(np.asarray(s, float) * 2 - 1) ** 2.4) - 0.01 * np.cos((np.asarray(s, float) * 2 - 1) * 22)], -1)
    frente = lambda s: np.stack([np.zeros(np.shape(s)), (np.asarray(s, float) * 2 - 1) * 0.285, -0.3 + 0 * np.asarray(s, float)], -1)
    b.asa(frente, traz, lambda s: 0.021 - 0.012 * np.abs(np.asarray(s, float) * 2 - 1) ** 2, np.linspace(0, 1, 25), (130, 330), leme, lambda p: {'corpo': 1 - suave(-0.33, -0.39, p[:, 2]), 'leque': suave(-0.33, -0.39, p[:, 2])}, 5, label='leme', flare=0)
    b.asa(curva([(0, 0.08, 0.03, 0.125), (0.5, 0.125, 0.06, 0.1), (1, 0.15, 0.06, 0.055)]), curva([(0, 0.08, -0.035, 0.1), (0.5, 0.125, -0.03, 0.05), (1, 0.15, 0.025, 0.035)]), curva([(0, 0.007), (1, 0.0018)]), np.linspace(0, 1, 7), (90, 90), leme, haste(b, ['nad{}'], [0.1], [0.012], root='corpo'), 4, both=True, label='peitoral', flare=0.3)

    def rema(count, reach, twist, sway):
        out = []
        for i in range(count):
            ph = tau * i / count
            a, c = reach * math.sin(ph), reach * 0.8 * math.sin(ph - 0.7)
            out.append({'dorsal': (0, twist * math.cos(ph), a), 'dorsal2': (0, twist * math.cos(ph - 0.6), c), 'anal': (0, twist * math.cos(ph), -a), 'anal2': (0, twist * math.cos(ph - 0.6), -c), 'leque': (0, 0.6 * reach * math.sin(ph - 1.1), 0), 'giro': (0, sway * math.cos(ph), 0), 'mover': (-0.0007 * reach * math.sin(ph), 0, 0), 'boca': (5 + 5 * math.sin(2 * ph), 0, 0), **par('nad', 0, 14 * math.sin(3 * ph), 8 * math.cos(3 * ph))})
        return out
    b.clipe('nadar', 2.6, rema(44, 27, 15, 2), True, 1.3)
    b.clipe('correr', 1.2, rema(30, 38, 20, 3), True, 1.64)
    calm = rema(56, 10, 6, 2)
    b.clipe('parado', 4.8, calm, True, 0.1)
    b.clipe('comer', 2.0, quadros([(0, {}), (0.3, {'boca': (18, 0, 0), 'cabeca': (-5, 0, 0)}), (0.42, {'cabeca': (4, 0, 0)}, 'rapido'), (0.65, {'boca': (16, 0, 0)}), (0.75, {}), (1, {})], 34, base=calm))
    b.clipe('morrer', 3.2, quadros([(0, {}), (0.15, {'dorsal': (0, 0, 40), 'anal': (0, 0, -40), 'giro': (-10, 14, 0), 'boca': (24, 0, 0)}, 'rapido'), (0.4, {'dorsal': (0, 0, -25), 'anal': (0, 0, 25), 'giro': (0, -8, 35)}), (1, {'dorsal': (0, 0, 16), 'dorsal2': (0, 0, 22), 'anal': (0, 0, 16), 'anal2': (0, 0, 22), 'leque': (0, 12, 0), 'boca': (18, 0, 0), 'giro': (6, 0, 88)})], 46))
    return b.salva()


if __name__ == '__main__': peixe_lua()
