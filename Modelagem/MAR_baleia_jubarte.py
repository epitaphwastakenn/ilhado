from MAR_kit import *


def baleia():
    b = Bicho('baleia_jubarte', 13.0, (2048, 2048))
    b.espinha([('cabeca', (0, 0, 0.27)), ('peito', (0, 0, 0.13)), ('corpo', (0, 0, 0)), ('cauda1', (0, 0, -0.1)), ('cauda2', (0, 0, -0.21)), ('cauda3', (0, 0.0, -0.32)), ('leque', (0, 0.001, -0.425))])
    b.osso('boca', (0, -0.012, 0.3), 'cabeca').osso('sopro', (0, 0.066, 0.29), 'cabeca').osso('bocaPonta', (0, -0.03, 0.49), 'cabeca')
    b.osso('nad', (0.075, -0.045, 0.222), 'peito', True)
    for side, k in (('E', -1), ('D', 1)): b.osso('nad%s2' % side, (0.165 * k, -0.084, 0.168), 'nad' + side).osso('nad%s3' % side, (0.25 * k, -0.115, 0.1), 'nad%s2' % side)
    b.osso('lequeE', (-0.07, 0.001, -0.455), 'leque').osso('lequeD', (0.07, 0.001, -0.455), 'leque')
    body = Tronco(
        [(0, -0.006), (0.006, 0.004), (0.03, 0.014), (0.08, 0.026), (0.15, 0.04), (0.195, 0.053), (0.215, 0.056), (0.25, 0.057), (0.36, 0.071), (0.48, 0.071), (0.62, 0.056), (0.75, 0.037), (0.87, 0.02), (0.96, 0.009), (1, 0.005)],
        [(0, -0.022), (0.006, -0.036), (0.03, -0.053), (0.08, -0.071), (0.17, -0.091), (0.28, -0.103), (0.4, -0.1), (0.54, -0.081), (0.7, -0.049), (0.85, -0.022), (0.95, -0.008), (1, -0.003)],
        [(0, 0.014), (0.005, 0.028), (0.03, 0.045), (0.09, 0.061), (0.18, 0.077), (0.3, 0.09), (0.42, 0.087), (0.55, 0.07), (0.7, 0.043), (0.83, 0.022), (0.93, 0.0135), (1, 0.016)],
        head=0.5, tail=-0.44, mid=[(0, 0.5), (0.2, 0.42), (0.5, 0.45), (1, 0.5)], round=[(0, 0.75, 1.05), (0.15, 0.85, 1.1), (0.35, 0.95, 1), (0.8, 1.15, 1), (1, 1.2, 1)],
        bulge=lambda p, t, q: p * np.stack([1 + 0.15 * suave(0.04, 0.3, t) * suave(0.95, 0.5, t), 1 + 0.15 * suave(0.04, 0.3, t) * suave(0.95, 0.5, t), np.ones(np.shape(t))], -1),
        mouth=dict(t0=0.0, t1=0.215, line=curva([(0, -0.013), (0.04, -0.008), (0.1, -0.005), (0.15, -0.009), (0.185, -0.021), (0.215, -0.039)]), roof=0.014, floor=0.05, tongue=0.022, share=0.24, pack=1.25, soft=0.34))
    N = 34

    def pregas(i, t, q):
        m = np.where(q > 0.5, q - 1, q)
        k = m * N
        idx = np.floor(k).astype(int)
        h = sorteio(np.stack([idx, idx * 3 + 1, idx * 0 + 5], -1), 4)
        end = 0.5 + 0.09 * h - 1.1 * np.maximum(0, np.abs(m) - 0.1)
        on = suave(end, end - 0.05, t) * suave(0.255, 0.235, np.abs(m)) * suave(0.0, 0.025, t)
        on = on * np.where(t < 0.215, suave(0.0, 0.008, np.abs(m) * -1 + body.lip(t)), 1)
        f = np.abs(k - idx - 0.5) * 2
        return on, f

    def pele(i):
        p = i['p']
        z, y, t, q = p[..., 2], p[..., 1], i['t'], i['q']
        big, mid, fine = nuvem(p, 0.14, 3), nuvem(p, 0.035, 6), nuvem(p, 0.007, 5)
        high = (y - body.bottom(t)) / np.maximum(body.top(t) - body.bottom(t), 1e-6)
        c = faixa(np.clip(high + 0.1 * big, 0, 1), [(0, '7d8a92'), (0.35, '5c6b76'), (0.7, '46545f'), (1, '37434d')])
        c = mistura(c, '5a666d', suave(0.15, 0.7, mid) * 0.4)
        white = suave(0.02, 0.2, 0.3 * big + 0.22 * mid + 0.36 - high * 1.05) * suave(0.75, 0.4, t)
        c = mistura(c, 'd3d7d2', white * 0.9)
        on, f = pregas(i, t, q)
        groove = suave(0.62, 0.98, f)
        ridge = suave(0.55, 0.1, f)
        c = mistura(c, '8f979a', on * ridge * (0.3 + 0.4 * white))
        c = c * (1 - 0.72 * on * groove)[..., None]
        d, who = pintas(p, 0.016, 31)
        r = np.linalg.norm(p - 0, axis=-1) * 0
        spots = suave(0.05, 0.3, ruido(p, 0.05, 33)) * np.maximum(suave(0.12, 0.05, t) * suave(0.55, 0.3, high), suave(0.25, 0.0, t) * 0.5)
        c = mistura(c, 'cfc8b4', suave(0.3, 0.18, d) * (who > 0.35) * spots)
        c = mistura(c, '6d6a5e', suave(0.1, 0.04, d) * (who > 0.35) * spots)
        d2, w2 = pintas(p, 0.06, 51)
        c = mistura(c, '8d9a9f', suave(0.03, 0.012, np.abs(d2 - 0.3)) * (w2 > 0.86) * 0.22)
        for k in range(12):
            zc, yc = 0.35 - 0.06 * k, 0.03 * math.sin(k * 2.7)
            s = y - yc - 0.6 * math.sin(k * 1.7) * (z - zc)
            side = np.sign(p[..., 0]) == (1 if k % 2 else -1)
            c = mistura(c, 'a9b4b7', suave(0.0011, 0.0004, np.abs(s)) * suave(0.07, 0.03, np.abs(z - zc)) * side * 0.3)
        hole = np.minimum(np.hypot((np.abs(p[..., 0]) - 0.0075 - 0.22 * (z - 0.29)) / 0.0028, (z - 0.29) / 0.016), 9) + (high < 0.7) * 9
        c = mistura(c, '090c0f', suave(1.25, 0.7, hole))
        c = c * (1 + 0.1 * mid + 0.09 * fine)[..., None]
        ring = np.hypot(z - body.z(0.226), (y + 0.029) * 1.2)
        c = mistura(c, '12171b', suave(0.016, 0.007, ring) * 0.8)
        for w in (0.012, 0.0165): c = mistura(c, '6d7a80', suave(0.0011, 0.0003, np.abs(ring - w)) * 0.5)
        lips = np.abs(y - body.full(t, body.lip(t))[..., 1]) * (t < 0.222) + (t >= 0.222) * 9
        c = mistura(c, '0c1013', suave(0.0045, 0.0005, lips) * 0.9)
        mouth = faixa(t, [(0, 'b98a86'), (0.1, '9c6a68'), (0.17, '5f3235'), (0.215, '1d0c0f')])
        return mistura(c, mouth * (1 + 0.16 * mid + 0.1 * fine)[..., None], i['inside'])
    body.nasce(b, (1020, 2030), pele, 46, 7, 9, (700, 500), jawrings=14)
    olho(b, body, 0.226, -0.029, 0.0052, iris=('4a3a2c', '18110c'), white='3a3632', ring='0e1214', size=72, sink=0.35)

    def verruga(i):
        c = np.zeros(i['u'].shape + (3,)) + rgb('3c474d')
        c = mistura(c, '6f7b80', suave(0.5, 0.1, i['u']))
        return c * (1 + 0.15 * nuvem(i['p'], 0.003, 7))[..., None]
    spot = b.lugar(40, 40)
    first = [True]

    def botao(t, q, r, skin):
        for sign in ((1, -1) if q < 0.5 else (1,)):
            p, n = body.point(t, q)
            b.bola(p * vec(sign, 1, 1) - n * vec(sign, 1, 1) * r * 0.15, (r, r, r * 0.8), n * vec(sign, 1, 1), (40, 40), verruga if first[0] else None, skin, 4, 6, rect=spot, label='botao', cover=0.62)
            first[0] = False
    head = b.dorso

    def queixo(p):
        k = suave(0, 0.34, (0.215 - body.t(p[:, 2])) / 0.215)
        out = {n: w * (1 - k) for n, w in head(p).items()}
        out['boca'] = k
        return out
    for t in (0.02, 0.045, 0.07, 0.1, 0.13, 0.165): botao(t, 0.5, 0.0042 - 0.006 * abs(t - 0.06), head)
    for k, t in enumerate((0.012, 0.03, 0.05, 0.072, 0.096, 0.12, 0.146, 0.172)): botao(t, float(body.lip(np.array(t))) + 0.035 + 0.008 * (k % 2), 0.0042, head)
    for k, t in enumerate((0.035, 0.065, 0.1, 0.14)): botao(t, 0.41 + 0.012 * (k % 2), 0.0034, head)
    for k, t in enumerate((0.008, 0.022, 0.04, 0.062, 0.085)): botao(t, float(body.lip(np.array(t))) - 0.04 - 0.012 * (k % 2), 0.0046, queixo)

    def barba(i):
        c = faixa(i['c'], [(0, '2e2c29'), (0.5, '6c6455'), (1, '9a8e74')])
        return c * (0.72 + 0.36 * np.cos(i['s'] * 420) + 0.12 * nuvem(i['p'], 0.006, 3))[..., None]

    def beira(s, drop):
        t = 0.018 + 0.18 * np.asarray(s, float)
        p = body.full(t, body.lip(t)) * vec(0.86, 1, 1)
        p[..., 1] += np.where(drop, -0.004 - 0.03 * np.sin(np.clip(0.15 + np.asarray(s) * 0.95, 0, 1) * math.pi) ** 0.7, 0.008)
        p[..., 0] *= 0.9 if drop else 1
        return p
    b.asa(lambda s: beira(s, False), lambda s: beira(s, True), lambda s: np.full(np.shape(s), 0.0022), np.linspace(0, 1, 9), (60, 400), barba, lambda p, side: b.dorso(p), 3, both=True, label='barba', flare=0)

    def nadadeira(i):
        s, c_, p = i['s'], i['c'], i['p']
        big, mid, fine = nuvem(p, 0.07, 13), nuvem(p, 0.02, 16), nuvem(p, 0.006, 15)
        under = (i['side'] < 0)
        c = np.zeros(c_.shape + (3,)) + rgb('3a4650')
        light = np.where(under, suave(-0.3, 0.05, 0.3 + 0.3 * big + 0.2 * mid), suave(0.06, 0.25, 0.42 * big + 0.3 * mid + 0.2 * s - 0.12 + 0.3 * suave(0.2, 0, c_)))
        c = mistura(c, 'c9ccc6', light * 0.92)
        c = mistura(c, '565f63', suave(0.15, 0.5, mid) * light * 0.35)
        d, who = pintas(p, 0.012, 61)
        c = mistura(c, 'd8d0b8', suave(0.32, 0.2, d) * (who > 0.7) * suave(0.25, 0.05, c_))
        c = mistura(c, '39444a', suave(0.1, 0.03, d) * (who > 0.7) * suave(0.25, 0.05, c_))
        return c * (1 + 0.09 * mid + 0.09 * fine)[..., None]
    knobs = lambda s: 0.0042 * np.maximum(0, np.cos(np.asarray(s) * tau * 7.5)) ** 2 * suave(0.12, 0.25, np.asarray(s)) * (1.15 - 0.5 * np.asarray(s))
    le = curva([(0, 0.06, -0.04, 0.25), (0.15, 0.098, -0.056, 0.243), (0.4, 0.17, -0.086, 0.2), (0.7, 0.25, -0.115, 0.132), (0.92, 0.295, -0.13, 0.074), (1, 0.306, -0.133, 0.05)])
    te = curva([(0, 0.05, -0.042, 0.185), (0.15, 0.086, -0.058, 0.184), (0.4, 0.15, -0.086, 0.146), (0.7, 0.228, -0.115, 0.086), (0.92, 0.284, -0.13, 0.05), (1, 0.303, -0.133, 0.043)])
    lead = lambda s: le(s) + knobs(s)[..., None] * vec(0.55, 0, 1)
    arm = haste(b, ['nad{}', 'nad{}2', 'nad{}3'], [0.085, 0.165, 0.245], [0.014, 0.03, 0.03])
    b.asa(lead, te, curva([(0, 0.0115), (0.3, 0.0085), (0.7, 0.0055), (1, 0.0014)]), np.linspace(0, 1, 31), (360, 700), nadadeira, arm, 5, both=True, label='peitoral')
    escura = lambda i: mistura(np.zeros(i['c'].shape + (3,)) + rgb('3a4650'), '59646a', suave(0.1, 0.6, nuvem(i['p'], 0.02, 3)) * 0.5)
    b.asa(curva([(0, 0, 0.05, -0.105), (0.5, 0, 0.075, -0.147), (1, 0, 0.088, -0.18)]), curva([(0, 0, 0.03, -0.215), (0.5, 0, 0.063, -0.199), (1, 0, 0.084, -0.196)]), curva([(0, 0.011), (0.6, 0.0075), (1, 0.002)]), np.linspace(0, 1, 6), (110, 130), escura, b.dorso, 5, label='dorsal', flare=0.5)

    def leque(i):
        p, c_, under = i['p'], i['c'], i['side'] < 0
        a = np.abs(p[..., 0]) / 0.17
        mid, fine, big = nuvem(p, 0.018, 23), nuvem(p, 0.005, 25), nuvem(p, 0.06, 29)
        c = np.zeros(c_.shape + (3,)) + rgb('3a4650')
        light = under * suave(0.1, 0.32, 0.55 - np.abs(c_ - 0.55) * 1.2 + 0.35 * big + 0.25 * mid) * suave(0.08, 0.2, a + 0.1 * mid) * suave(1.02, 0.85, a + 0.06 * mid)
        c = mistura(c, 'ced0ca', light * 0.94)
        for k in range(9):
            s = p[..., 2] + 0.47 - 0.01 * k + 0.3 * math.sin(k * 2.3) * (np.abs(p[..., 0]) - 0.08)
            c = mistura(c, '3a454b' if k % 2 else '98a3a6', suave(0.0011, 0.0004, np.abs(s)) * suave(0.0, 0.25, ruido(p, 0.03, 70 + k)) * 0.6)
        c = mistura(c, '171d21', suave(0.08, 0, c_) * 0.5 + suave(0.93, 1, c_) * 0.6)
        return c * (1 + 0.1 * mid + 0.08 * fine)[..., None]
    cauda(b, leque, span=0.172, front=-0.4, root=0.088, sweep=0.062, tip=0.01, notch=0.02, y=0.002, size=(560, 760), thick=0.0095, arch=-0.006, serra=0.0024, rows=35, sides=5)

    def fin(t, k):
        if k == 'correr': return {**par('nad', 6, 30, -10), **{n + s: (0, 16 * e, -6 * e + 4 * e * onda(t, 1, 0.3)) for n in () for s, e in ()}, 'nadD2': (0, 20, -4 + 3 * onda(t, 1, 0.3)), 'nadE2': (0, -20, 4 - 3 * onda(t, 1, 0.3))}
        reach = 9 if k == 'nadar' else 13
        up = lambda lag: reach * onda(t, 1, 0.25 - lag)
        return {'nadD': (4 * onda(t, 1, 0.1), 0, up(0) + 6), 'nadE': (4 * onda(t, 1, 0.1), 0, -up(0) - 6), 'nadD2': (0, 0, up(0.12) * 0.8), 'nadE2': (0, 0, -up(0.12) * 0.8), 'nadD3': (0, 0, up(0.24) * 0.9), 'nadE3': (0, 0, -up(0.24) * 0.9)}
    amp = [(0, 0.014), (0.25, 0.006), (0.45, 0.012), (0.7, 0.04), (1, 0.1)]
    mamifero(b, amp, 0.7, (5.2, 52, 0.9, 0.96), (2.8, 40, 1.25, 1.29), (9.0, 72, 0.3), fin, 1.6, 14, 0.5, 3.0)
    calm = nada(b, 48, amp, 0.6, 'x', 0.2, lambda t: fin(t, 'parado'))
    b.clips = [c for c in b.clips if c[0] != 'comer']
    wings = lambda y, z, z2=0, z3=0: {'nadD': (0, y, z), 'nadE': (0, -y, -z), 'nadD2': (0, y * 0.5, z2), 'nadE2': (0, -y * 0.5, -z2), 'nadD3': (0, 0, z3), 'nadE3': (0, 0, -z3)}
    b.clipe('comer', 5.5, quadros([(0, {}), (0.2, {'cabeca': (4, 0, 0), 'peito': (4, 0, 0), 'cauda1': (-8, 0, 0), 'cauda2': (-9, 0, 0), 'cauda3': (-8, 0, 0)}), (0.42, {'cabeca': (-13, 0, 0), 'peito': (-8, 0, 0), 'boca': (46, 0, 0), 'cauda1': (8, 0, 0), 'cauda2': (10, 0, 0), 'leque': (14, 0, 0), **wings(-10, 14, 10, 8)}), (0.55, {'cabeca': (-12, 0, 0), 'peito': (-7, 0, 0), 'boca': (48, 0, 0), 'cauda1': (2, 0, 0), **wings(-14, 18, 12, 8)}), (0.78, {'cabeca': (2, 0, 0), 'boca': (7, 0, 0), 'cauda1': (-3, 0, 0), **wings(0, 4, 0, 0)}), (0.9, {'boca': (1, 0, 0)}), (1, {})], 60, base=calm))
    b.clipe('saltar', 4.6, quadros([
        (0, {**wings(34, -14, -8, -4), 'cauda1': (-7, 0, 0), 'cauda2': (-8, 0, 0), 'cauda3': (-10, 0, 0), 'leque': (-18, 0, 0)}),
        (0.14, {**wings(30, -10, -4, 0), 'cabeca': (-3, 0, 0), 'cauda1': (8, 0, 0), 'cauda2': (9, 0, 0), 'cauda3': (12, 0, 0), 'leque': (20, 0, 0), 'giro': (0, 0, 8)}, 'rapido'),
        (0.36, {**wings(-6, 34, 16, 12), 'cabeca': (-7, 0, 0), 'peito': (-6, 0, 0), 'cauda1': (-3, 0, 0), 'leque': (-6, 0, 0), 'giro': (0, 0, 55)}),
        (0.58, {**wings(-16, 46, 20, 16), 'cabeca': (-9, 4, 0), 'peito': (-8, 4, 0), 'cauda1': (4, 0, 0), 'cauda2': (5, 0, 0), 'leque': (8, 0, 0), 'giro': (0, 0, 118)}),
        (0.74, {**wings(-8, 20, -14, -18), 'cabeca': (-4, 0, 0), 'peito': (-3, 0, 0), 'cauda1': (6, 0, 0), 'cauda2': (8, 0, 0), 'cauda3': (8, 0, 0), 'giro': (0, 0, 150)}, 'pesado'),
        (1, {**wings(6, 0, 0, 0), 'giro': (0, 0, 178), 'cauda1': (-3, 0, 0), 'cauda2': (-4, 0, 0)})], 72))
    b.clipe('cauda', 5.0, quadros([(0, {}), (0.3, {'giro': (26, 0, 0), 'peito': (5, 0, 0), 'cauda1': (10, 0, 0), 'cauda2': (13, 0, 0), 'cauda3': (14, 0, 0), 'leque': (-22, 0, 0), 'lequeD': (0, 0, -14), 'lequeE': (0, 0, 14), **wings(-8, 14, 8, 6)}), (0.48, {'giro': (30, 0, 0), 'peito': (6, 0, 0), 'cauda1': (12, 0, 0), 'cauda2': (16, 0, 0), 'cauda3': (20, 0, 0), 'leque': (26, 0, 0), 'lequeD': (0, 0, -6), 'lequeE': (0, 0, 6), **wings(-8, 18, 8, 6)}), (0.6, {'giro': (18, 0, 0), 'cauda1': (-8, 0, 0), 'cauda2': (-12, 0, 0), 'cauda3': (-14, 0, 0), 'leque': (-4, 0, 0), 'lequeD': (0, 0, 24), 'lequeE': (0, 0, -24), **wings(-6, 10, 4, 4)}, 'pesado'), (0.78, {'giro': (6, 0, 0), 'cauda1': (-5, 0, 0), 'cauda2': (-5, 0, 0)}), (1, {})], 64, base=calm))
    return b.salva()


if __name__ == '__main__': baleia()
