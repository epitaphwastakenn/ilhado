from MAR_kit import *


def enguia():
    b = Bicho('enguia_lume', 3.6)
    zs = [0.3, 0.2, 0.1, 0.0, -0.1, -0.2, -0.3, -0.4]
    b.espinha([('cabeca', (0, 0, 0.41)), ('peito', (0, 0, 0.345))] + [('corpo', (0, 0, 0.27))] + [('cauda%d' % (k + 1), (0, 0, z)) for k, z in enumerate([0.19, 0.105, 0.02, -0.065, -0.15, -0.235, -0.32, -0.405])])
    b.osso('boca', (0, -0.006, 0.435), 'cabeca').osso('bocaPonta', (0, -0.005, 0.49), 'cabeca').osso('isca', (0, 0.03, 0.465), 'cabeca').osso('isca2', (0, 0.07, 0.495), 'isca')
    body = Tronco(
        [(0, -0.002), (0.005, 0.005), (0.02, 0.0125), (0.045, 0.021), (0.08, 0.029), (0.13, 0.032), (0.25, 0.031), (0.5, 0.0275), (0.75, 0.019), (0.92, 0.0095), (1, 0.003)],
        [(0, -0.012), (0.005, -0.018), (0.02, -0.025), (0.045, -0.029), (0.08, -0.0315), (0.13, -0.034), (0.25, -0.033), (0.5, -0.028), (0.75, -0.019), (0.92, -0.0095), (1, -0.003)],
        [(0, 0.006), (0.004, 0.0105), (0.02, 0.0165), (0.045, 0.0215), (0.08, 0.0245), (0.13, 0.0245), (0.3, 0.0235), (0.55, 0.0185), (0.8, 0.011), (0.95, 0.005), (1, 0.002)],
        head=0.5, tail=-0.5, mid=0.5, round=(0.95, 1.0),
        mouth=dict(t0=0.0, t1=0.075, line=curva([(0, -0.0075), (0.03, -0.0085), (0.06, -0.005), (0.075, -0.001)]), roof=0.009, floor=0.009, tongue=0.003))

    def brilha(c, k, color='5ff2e0', power=1.0):
        glow = np.zeros(c.shape) + rgb(color) * (np.clip(k, 0, 1) * power)[..., None]
        return mistura(c, color, np.clip(k, 0, 1) * 0.9), glow

    def pele(i):
        p, t = i['p'], i['t']
        y, z = p[..., 1], p[..., 2]
        big, mid, fine = nuvem(p, 0.07, 3), nuvem(p * vec(1, 1, 0.6), 0.02, 6), nuvem(p, 0.005, 5)
        top, low = body.top(t), body.bottom(t)
        high = (y - low) / np.maximum(top - low, 1e-6)
        c = faixa(np.clip(high + 0.16 * big, 0, 1), [(0, '3a5a66'), (0.35, '1f3a4a'), (0.7, '14242f'), (1, '0b151d')])
        net = pintas(p * vec(1, 1, 0.55), 0.016, 8)[0]
        c = mistura(c, '2d5866', suave(0.42, 0.6, net) * 0.55)
        c = mistura(c, '6fa3a8', suave(0.0, 0.5, mid) * suave(0.35, 0.05, high) * 0.4)
        c = c * (1 + 0.1 * fine)[..., None]
        step = 0.028
        beat = np.abs(((z / step) % 1) - 0.5) * step
        line = y - (low + (top - low) * 0.56)
        spot = np.hypot(beat * 0.8, line)
        size = 0.0052 * suave(1.0, 0.75, t) + 0.0016
        k = suave(size * 1.15, size * 0.6, spot) * suave(0.1, 0.13, t)
        halo = np.exp(-(spot / (size * 2.2)) ** 2) * 0.3 * suave(0.1, 0.13, t)
        beat2 = np.abs((((z + 0.007) / (step / 2)) % 1) - 0.5) * step / 2
        small = np.hypot(beat2, y - (low + (top - low) * 0.24))
        k2 = suave(0.0028, 0.0013, small) * suave(0.08, 0.11, t) * suave(0.97, 0.85, t)
        thread = suave(0.0016, 0.0005, np.abs(line)) * suave(0.1, 0.13, t) * 0.5
        cheek = sum(suave(0.0035, 0.0018, np.hypot(z - a, y - c_)) for a, c_ in ((0.437, 0.004), (0.428, -0.008), (0.445, -0.016), (0.418, 0.012)))
        lips = np.abs(y - body.full(t, body.lip(t))[..., 1]) + (t > 0.078) * 9
        c = mistura(c, '060b0f', suave(0.0028, 0.0006, lips) * 0.9)
        c, glow = brilha(c, np.clip(k + halo + k2 * 0.8 + thread + cheek * 0.9, 0, 1))
        inside = i['inside']
        m = faixa(t, [(0, '5f2f5f'), (0.04, '8a3f7a'), (0.075, '2a0f2c')])
        c = mistura(c, m, inside)
        glow = glow * (1 - inside)[..., None] + m * (inside * suave(0.01, 0.06, t) * 0.5)[..., None]
        return c, None, glow
    body.nasce(b, (300, 1012), pele, 58, 3, 5, (200, 120), jawrings=8)

    def iris(i):
        a = i['a'] / (math.pi / 2)
        c = mistura(np.zeros(a.shape + (3,)) + rgb('b8fff0'), '2aa79c', suave(0.5, 0.8, a))
        fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
        c = mistura(c, '03080a', suave(1.1, 0.8, np.hypot(fx / 0.16, fy / 0.6)))
        c = mistura(c, '0b151d', suave(0.82, 0.95, a))
        return c, None, c * 0.55
    q = body.at(0.046, 0.008)
    for s in (1, -1):
        p, n = body.point(0.046, q)
        p, n = p * vec(s, 1, 1), n * vec(s, 1, 1)
        b.bola(p - n * 0.003, (0.0068, 0.0068, 0.0062), n, (56, 56), iris, 'cabeca', 6, 10, label='olho')
    dentes(b, body, 9, 0.0115, 0.0021, 'cabeca', color='d8f5ee', pack=1.1, jut=-0.1, t_end=0.72, alternate=0.35)
    dentes(b, body, 9, 0.0125, 0.0021, 'boca', color='d8f5ee', upper=False, pack=1.1, jut=-0.1, t_end=0.72, alternate=0.35)

    def veu(i):
        c_, s, p = i['c'], np.broadcast_to(i['s'], i['c'].shape), i['p']
        ray = suave(0.5, 1.0, np.cos(p[..., 2] * tau / 0.0145))
        c = faixa(c_, [(0, '14242f'), (0.5, '1f4654'), (1, '2f7f86')])
        c = mistura(c, '0b151d', ray * 0.55)
        edge = suave(0.86, 0.97, c_ + 0.03 * ruido(p, 0.01, 4))
        c, glow = brilha(c, edge * 0.85 + ray * suave(0.5, 0.9, c_) * 0.18, '7df7ea', 0.8)
        return c, None, glow
    zt = lambda s: 0.36 - 0.86 * np.asarray(s, float)
    rise = lambda s: suave(0, 0.08, np.asarray(s, float)) * (0.05 - 0.014 * np.asarray(s, float)) * (1 - 0.75 * np.asarray(s, float) ** 6) * (1 + 0.1 * np.cos(np.asarray(s, float) * 120)) + 0.002
    dorsal = lambda s: np.stack([np.zeros(np.shape(s)), body.top(body.t(zt(s))) - 0.006, zt(s)], -1)
    b.asa(dorsal, lambda s: dorsal(s) + np.stack([np.zeros(np.shape(s)), rise(s) + 0.006, -0.35 * rise(s) - 0.012 * np.asarray(s) ** 8], -1), lambda s: np.full(np.shape(s), 0.0024), np.linspace(0, 1, 44), (100, 1012), veu, b.dorso, 3, label='veu', flare=0, sharp=1.2)
    zb = lambda s: 0.06 - 0.56 * np.asarray(s, float)
    baixo = lambda s: np.stack([np.zeros(np.shape(s)), body.bottom(body.t(zb(s))) + 0.006, zb(s)], -1)
    b.asa(baixo, lambda s: baixo(s) + np.stack([np.zeros(np.shape(s)), -0.75 * rise(s) - 0.006, -0.3 * rise(s) - 0.012 * np.asarray(s) ** 8], -1), lambda s: np.full(np.shape(s), 0.0022), np.linspace(0, 1, 30), (90, 660), veu, b.dorso, 3, label='veuBaixo', flare=0, sharp=1.2)
    b.asa(curva([(0, 0.018, -0.006, 0.372), (0.5, 0.042, -0.002, 0.358), (1, 0.06, 0.002, 0.325)]), curva([(0, 0.018, -0.012, 0.348), (0.5, 0.036, -0.016, 0.326), (1, 0.054, -0.01, 0.308)]), curva([(0, 0.0035), (1, 0.0009)]), np.linspace(0, 1, 7), (80, 80), veu, lambda p, side: b.dorso(p), 4, both=True, label='peitoral', flare=0.3)

    def haste_(i):
        s = np.broadcast_to(i['s'], i['u'].shape)
        c, glow = brilha(mistura(np.zeros(s.shape + (3,)) + rgb('1a303c'), '2f6a72', s), suave(0.75, 1, s) * 0.5)
        return c, None, glow

    def fio(p):
        k, m = suave(0.018, 0.032, p[:, 1]), suave(0.06, 0.08, p[:, 1])
        return {'cabeca': 1 - k, 'isca': k * (1 - m), 'isca2': k * m}
    b.cano(curva([(0, 0, 0.008, 0.458), (0.35, 0, 0.045, 0.468), (0.7, 0, 0.073, 0.495), (1, 0, 0.066, 0.53)]), curva([(0, 0.0032), (0.5, 0.0019), (1, 0.0015)]), np.linspace(0, 1, 9), 5, (30, 80), haste_, fio, label='haste', up=(1, 0, 0))

    def lume(i):
        c = faixa(i['u'], [(0, 'f4fff8'), (0.5, 'b8fff0'), (1, '4fd9cc')])
        return c, None, c
    b.bola((0, 0.0635, 0.535), (0.0085, 0.0085, 0.011), (0, -0.3, 1), (40, 40), lume, 'isca2', 6, 8, label='lume')

    amp = [(0, 0.014), (0.1, 0.012), (0.3, 0.03), (0.6, 0.055), (1, 0.085)]
    lure = lambda t, k=1: {'isca': (6 * k * onda(t, 1, 0.1), 7 * k * onda(t, 1, 0.3), 0), 'isca2': (9 * k * onda(t, 1, 0.0), 8 * k * onda(t, 1, 0.2), 0)}
    b.clipe('nadar', 2.3, nada(b, 40, amp, 1.35, 'y', 0.85, lambda t: lure(t)), True, 1.02)
    b.clipe('correr', 1.0, nada(b, 30, amp, 1.45, 'y', 1.15, lambda t: {'isca': (-28, 0, 0), 'isca2': (-24, 0, 0)}), True, 1.67)
    calm = nada(b, 52, amp, 1.1, 'y', 0.45, lambda t: {**lure(t, 1.6), 'boca': (5 + 4 * onda(t, 2), 0, 0)})
    b.clipe('parado', 4.6, calm, True, 0.3)
    s = lambda k, *v: {'cauda%d' % (j + 1): (0, k * a, 0) for j, a in enumerate(v)}
    b.clipe('atacar', 1.0, quadros([(0, {}), (0.3, {**s(1, 26, 30, 26, -20, -34, -30, -12, 0), 'peito': (0, -22, 0), 'cabeca': (-6, -16, 0), 'boca': (14, 0, 0), 'isca': (-30, 0, 0), 'mover': (0, 0, -0.12)}), (0.43, {**s(1, 4, -4, 6, -4, 4, 6, 4, 0), 'cabeca': (-26, 0, 0), 'peito': (-6, 0, 0), 'boca': (54, 0, 0), 'isca': (-46, 0, 0), 'isca2': (-30, 0, 0), 'mover': (0, 0, 0.13)}, 'rapido'), (0.5, {**s(1, 2, -6, 4, 0, 4, 0, 0, 0), 'cabeca': (6, 0, 0), 'boca': (0, 0, 0), 'isca': (-20, 0, 0), 'mover': (0, 0, 0.15)}, 'rapido'), (0.65, {**s(1, 10, 8, -10, -12, 8, 10, 0, 0), 'cabeca': (2, 16, 10), 'mover': (0, 0, 0.1)}), (0.8, {**s(-1, 10, 6, -10, -8, 6, 8, 0, 0), 'cabeca': (2, -12, -8), 'mover': (0, 0, 0.05)}), (1, {})], 32))
    b.clipe('comer', 1.8, quadros([(0, {}), (0.2, {'cabeca': (-14, 0, 0), 'boca': (36, 0, 0)}), (0.3, {'cabeca': (8, 0, 0)}, 'rapido'), (0.45, {'cabeca': (0, 14, 6), 'boca': (8, 0, 0)}), (0.6, {'cabeca': (0, -14, -6), 'boca': (3, 0, 0)}), (0.75, {'cabeca': (-6, 0, 0), 'boca': (14, 0, 0)}), (1, {})], 36, base=calm))
    b.clipe('morrer', 2.8, quadros([(0, {}), (0.12, {**s(1, 30, 34, 20, -30, -40, -20, 20, 30), 'cabeca': (-20, 20, 0), 'boca': (40, 0, 0)}, 'rapido'), (0.25, {**s(-1, 26, 30, 20, -26, -34, -20, 20, 26), 'cabeca': (10, -20, 0), 'boca': (10, 0, 0), 'giro': (0, 0, 30)}), (0.45, {**s(1, 12, 16, 8, -14, -18, -8, 8, 8), 'giro': (0, 0, 90)}), (1, {**s(1, 14, 16, 12, 6, -8, -14, -16, -10), 'cabeca': (-10, 10, 0), 'boca': (26, 0, 0), 'giro': (0, 0, 168), 'isca': (34, 0, 0), 'isca2': (30, 0, 0)})], 46))
    return b.salva()


if __name__ == '__main__': enguia()
