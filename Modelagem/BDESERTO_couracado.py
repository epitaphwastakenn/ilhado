from BDESERTO_kit import *

front, width, deepth = vec(0, 1.05, 0.38), 0.84, 0.56
hinges = (('testa', 0), ('escudoD', 120), ('escudoE', 240))


def couracado():
    b = Bicho('couracado')
    b.bone('quadril', (0, 0.98, -0.42))
    b.bone('tronco', (0, 1.12, -0.28), 'quadril')
    b.bone('peito', (0, 1.32, -0.06), 'tronco')
    b.bone('cabeca', (0, 1.2, 0.16), 'peito')
    b.bone('testa', (0, 1.66, 0.12), 'peito')
    b.bone('sacoA', (0, 1.6, -0.52), 'peito')
    for q, e in lados:
        b.bone('saco' + e, (q * 0.25, 1.22, -0.62), 'tronco')
        b.bone('braco' + e, (q * 0.48, 1.42, -0.06), 'peito')
        b.bone('antebraco' + e, (q * 0.74, 1.0, -0.06), 'braco' + e)
        b.bone('mao' + e, (q * 0.66, 0.52, 0.16), 'antebraco' + e)
        b.bone('escudo' + e, (q * 0.68, 0.72, 0.26), 'antebraco' + e)
        b.bone('garra' + e, (q * 0.13, 0.98, 0.26), 'cabeca')
        b.bone('coxa' + e, (q * 0.25, 0.95, -0.42), 'quadril')
        b.bone('canela' + e, (q * 0.37, 0.6, -0.14), 'coxa' + e)
        b.bone('tarso' + e, (q * 0.36, 0.28, -0.46), 'canela' + e)
        b.bone('pe' + e, (q * 0.37, 0.075, -0.32), 'tarso' + e)
    return b


def saco(b, name): return b.at(name) - unit(b.at(name) - vec(0, 1.27, -0.18)) * 0.035, unit(b.at(name) - vec(0, 1.27, -0.18)), 0.185 if name == 'sacoA' else 0.168


def esculpe(b):
    m = Carne(b, 0.0165, 0.06)
    m.on('pele', skin)
    m.ball((0, 1.0, -0.42), (0.3, 0.24, 0.25), 'quadril', 0.1)
    m.ball((0, 1.17, -0.27), (0.36, 0.3, 0.29), 'tronco', 0.12)
    m.ball((0, 1.44, -0.12), (0.42, 0.31, 0.32), 'peito', 0.12)
    m.ball((0.24, 1.62, -0.08), (0.2, 0.15, 0.22), 'peito', 0.08, euler(0, 0, -24), True)
    m.ball((0.2, 1.34, 0.12), (0.17, 0.15, 0.1), 'peito', 0.06, euler(0, 20, 0), True)
    m.cone((0, 1.56, -0.02), (0, 1.79, 0.34), 0.2, 0.13, 'testa', 0.09)
    m.ball((0, 1.8, 0.4), (0.4, 0.075, 0.13), 'testa', 0.1, euler(6))
    m.cone((0.16, 1.6, 0.04), (0.33, 1.74, 0.4), 0.1, 0.07, 'testa', 0.09, True)
    m.ball((0, 1.15, 0.12), (0.225, 0.24, 0.19), 'cabeca', 0.07)
    m.ball((0.12, 1.33, 0.2), (0.09, 0.055, 0.08), 'cabeca', 0.04, euler(0, 0, -16), True)
    for q, e in lados:
        a, c, d, s = (b.at(k + e) for k in ('braco', 'antebraco', 'mao', 'escudo'))
        m.ball(a + (q * 0.03, 0.0, 0), (0.19, 0.2, 0.2), 'braco' + e, 0.08)
        m.cone(a, c, 0.15, 0.115, 'braco' + e, 0.05)
        m.ball(mix(a, c, 0.5) + (q * 0.03, 0, 0.05), (0.12, 0.17, 0.12), 'braco' + e, 0.05)
        m.ball(mix(a, c, 0.55) + (q * 0.0, 0, -0.07), (0.11, 0.18, 0.11), 'braco' + e, 0.05)
        m.cone(c, d, 0.13, 0.085, 'antebraco' + e, 0.05)
        m.ball(mix(c, d, 0.3) + (q * 0.02, 0, -0.02), (0.145, 0.2, 0.15), 'antebraco' + e, 0.05)
        m.ball(d + (0, -0.05, 0.02), (0.11, 0.115, 0.115), 'mao' + e, 0.05)
        m.cone(mix(c, d, 0.45), s + (q * 0.03, -0.04, 0.12), 0.11, 0.085, 'escudo' + e, 0.05)
        m.cone(mix(c, d, 0.75), s + (q * -0.06, -0.2, 0.12), 0.08, 0.06, 'escudo' + e, 0.04)
        a, c, d, f = (b.at(k + e) for k in ('coxa', 'canela', 'tarso', 'pe'))
        m.cone(a, c, 0.2, 0.12, 'coxa' + e, 0.09)
        m.ball(mix(a, c, 0.4) + (q * 0.05, 0.02, 0.02), (0.16, 0.2, 0.19), 'coxa' + e, 0.06)
        m.cone(c, d, 0.12, 0.078, 'canela' + e, 0.04)
        m.ball(mix(c, d, 0.28) + (0, -0.01, -0.03), (0.115, 0.13, 0.12), 'canela' + e, 0.05)
        m.cone(d, f, 0.084, 0.085, 'tarso' + e, 0.03)
        m.ball(f, (0.12, 0.08, 0.12), 'pe' + e, 0.04)
        for turn in (-34, 0, 34):
            w = euler(0, turn * q + 6 * q) @ vec(0, 0, 1)
            m.cone(f + (0, -0.012, 0), f + w * 0.19 + (0, -0.027, 0), 0.062, 0.05, 'pe' + e, 0.03)
    for name, bone in (('sacoA', 'peito'), ('sacoE', 'tronco'), ('sacoD', 'tronco')):
        c, out, s = saco(b, name)
        m.ball(c - out * 0.02, s + 0.04, bone, 0.06)
        m.ball(c + out * 0.07, s + 0.002, bone, 0.02, cut=True)
    m.ball((0, 1.14, 0.31), (0.145, 0.145, 0.14), 'cabeca', 0.02, cut=True)
    m.stain('pele', pale, lambda p: np.minimum(np.minimum(p[:, 2] + 0.06, 0.2 - np.abs(p[:, 0])), np.minimum(1.0 - p[:, 1], p[:, 1] - 0.72)))
    for y in (0.8, 0.88, 0.96): m.stain('pele', dark, lambda p, y=y: np.minimum(np.minimum(0.012 - np.abs(p[:, 1] - y - 0.3 * p[:, 0] ** 2 * 4), 0.21 - np.abs(p[:, 0])), p[:, 2] + 0.05))
    m.stain('pele', dark, lambda p: 0.34 + 0.03 * np.sin(p[:, 0] * 30 + p[:, 2] * 24) - p[:, 1])
    m.stain('pele', dark, lambda p: np.minimum(np.minimum(-0.2 - p[:, 2], p[:, 1] - 0.95), 0.42 + 0.04 * np.sin(p[:, 1] * 24) - np.abs(p[:, 0])))
    for name in ('sacoA', 'sacoE', 'sacoD'):
        c, out, s = saco(b, name)
        m.stain('pele', meat, inside(brush(c + out * 0.035, s + 0.052)))
        m.stain('pele', deep, inside(brush(c + out * 0.04, s + 0.02)))
    m.stain('pele', meat, inside(brush((0, 1.14, 0.3), (0.19, 0.19, 0.19))))
    m.stain('pele', deep, inside(brush((0, 1.14, 0.28), (0.14, 0.14, 0.16))))
    for q, e in lados:
        for t in (0.3, 0.5, 0.7):
            c, d = mix(b.at('braco' + e), b.at('antebraco' + e), t), unit(b.at('antebraco' + e) - b.at('braco' + e))
            m.stain('pele', dark, lambda p, c=c, d=d, q=q: np.minimum(0.016 - np.abs((p - c) @ d + 0.4 * np.abs(p[:, 2] - c[2] + 0.05)), np.minimum(0.22 - np.linalg.norm(p - c, axis=1), c[2] + 0.04 - p[:, 2])))
    return m


def bolsas(b, body, glow):
    for name in ('sacoA', 'sacoE', 'sacoD'):
        c, out, s = saco(b, name)
        tone = lambda p, c=c + out * 0.02, out=out, s=s: light if (p - c) @ out > s * 0.7071 else 'AlienGlowMid' if (p - c) @ out > s * 0.5 else 'AlienGlowDeep'
        glow.sphere(c + out * 0.02, s, tone, name, facing(out) @ euler(90), 12, 18)
        frame = facing(out)
        for k in range(6):
            t = math.tau * k / 6 + 0.3
            d = frame[:, 0] * math.cos(t) + frame[:, 1] * math.sin(t)
            path = [c + out * 0.02 + (d * math.sin(w) + out * math.cos(w)) * s * 1.02 for w in np.linspace(1.6, 0.35 + 0.3 * (k % 2), 6)]
            body.tube(path, [0.022, 0.017, 0.013, 0.01, 0.007, 0.003], deep, name, 5)
        for k in range(5):
            t = math.tau * (k + 0.5) / 5
            d = frame[:, 0] * math.cos(t) + frame[:, 1] * math.sin(t)
            base = c + d * (s + 0.02) - out * 0.015
            claw(body, base, base + d * 0.035 + out * 0.1, 0.03, 'peito' if name == 'sacoA' else 'tronco', shell, rim, tuple(d * 0.014), 6, 1.0, 0.6)


def boca(b, body, glow):
    glow.sphere((0, 1.14, 0.2), (0.082, 0.082, 0.06), light, 'cabeca', None, 6, 12)
    for ring_, count, r, size in ((0, 10, 0.148, 0.026), (1, 7, 0.108, 0.018)):
        for k in range(count):
            t = math.tau * (k + 0.5 * ring_) / count
            d = vec(math.cos(t), math.sin(t), 0)
            z = 0.32 - 0.06 * ring_
            body.spike(vec(0, 1.14, z) + d * r, vec(0, 1.14, z + 0.045) + d * (r * 0.42), size, 'Bone', 'cabeca', 6, (0, 0, 0.03))
    for q, e in lados:
        for x, y, z, s in ((0.115, 1.355, 0.275, 0.027), (0.185, 1.31, 0.24, 0.019), (0.065, 1.4, 0.26, 0.014)): lantern(body, glow, (q * x, y, z), (q * 0.35, 0.25, 1), s, 'cabeca', shell)
        g = b.at('garra' + e)
        body.sphere(g, 0.05, dark, 'garra' + e, None, 5, 9)
        claw(body, g, g + vec(-q * 0.05, -0.03, 0.25), 0.046, 'garra' + e, shell, 'Bone', (q * 0.07, -0.07, 0), 7, 0.9, 0.55)


def couraca(b, m, body, glow):
    plate(body, (0, 1.735, -0.16), (0, -0.2, -1), (0, 1, -0.16), (0.4, 0.33), 'peito', 74, 0.03, 0.045, 6, 13, 0.3, 0.04, point=0.3)
    plate(body, (0, 0.98, -0.665), (0, -1, 0.1), (0, 0.1, -1), (0.26, 0.17), 'quadril', 84, 0.025, 0.036, 5, 9, 0.35, 0.02, point=0.4)
    plate(body, (0, 1.36, -0.625), (0, -1, -0.1), (0, 0.15, -1), (0.2, 0.06), 'tronco', 84, 0.018, 0.028, 5, 7, 0.4, point=0.45)
    for q, e in lados:
        for x, y, shape, bone, turn in ((0.235, 1.53, ((-0.15, -0.05), (-0.13, 0.07), (0.0, 0.1), (0.14, 0.06), (0.17, -0.03), (0.04, -0.1)), 'peito', 10), (0.3, 1.35, ((-0.08, -0.05), (-0.07, 0.05), (0.03, 0.075), (0.13, 0.03), (0.12, -0.05), (0.01, -0.085)), 'peito', 4), (0.245, 1.0, ((-0.05, -0.05), (-0.06, 0.05), (0.03, 0.08), (0.1, 0.03), (0.07, -0.06)), 'tronco', -14), (0.13, 0.86, ((-0.06, -0.035), (-0.06, 0.03), (0.02, 0.05), (0.07, 0.01), (0.04, -0.045)), 'quadril', -10)):
            grow = 1.42 if y > 1.2 else 1.25
            shape = [(u * grow, v * grow) for u, v in shape]
            p, n = onto(m, (q * x, y, -0.15), (q * (0.25 if y > 1.2 else 0.5), 0.05, 1), 0.0, 0.8)
            frame = facing(n) @ euler(0, 0, turn * q)
            body.slab([(u * q, v) for u, v in shape], 0.05, rim, bone, frame, p + n * 0.004, 0.18, dome=0.004)
            body.slab([(u * q * 0.8, v * 0.8) for u, v in shape], 0.05, shell, bone, frame, p + n * 0.017, 0.3, dome=0.014)
        a, c, d, f = (b.at(k + e) for k in ('braco', 'antebraco', 'mao', 'pe'))
        plate(body, a + (q * 0.11, 0.19, -0.02), (q * 1, -0.5, 0), (q * 0.45, 1, 0), (0.44, 0.215), 'braco' + e, 88, 0.04, 0.044, 6, 11, 0.3, 0.05, point=0.35)
        plate(body, a + (q * 0.225, 0.045, -0.02), (q * 0.55, -1, 0), (q * 1, 0.5, 0), (0.33, 0.185), 'braco' + e, 84, 0.032, 0.038, 5, 11, 0.3, 0.02, point=0.35)
        plate(body, a + (q * 0.275, -0.12, -0.02), (q * 0.35, -1, 0), (q * 1, 0.3, 0), (0.28, 0.16), 'braco' + e, 80, 0.026, 0.034, 5, 9, 0.3, 0.02, point=0.4)
        out = unit(vec(q * 0.8, 0.1, -0.7))
        for t, w in ((0.02, 0.155), (0.36, 0.15), (0.68, 0.118)): plate(body, mix(c, d, t) + out * (w - 0.036), d - c, out, (0.25, w), 'antebraco' + e, 84, 0.025, 0.032, 5, 9, 0.35, point=0.4)
        for k, turn in enumerate((-36, 0, 36)):
            w = euler(0, turn * q) @ vec(q * 0.15, 0, -0.35 if k == 1 else 0.6)
            claw(body, d + unit(w) * 0.05 + (0, -0.09, 0), d + unit(w) * 0.14 + (0, -0.35, 0), 0.052, 'mao' + e, shell, 'Bone', tuple(unit(w) * 0.05), 7, 0.9, 0.5)
        h, k, t_ = b.at('coxa' + e), b.at('canela' + e), b.at('tarso' + e)
        way = unit(vec(q, 0.25, 0.25))
        plate(body, mix(h, k, 0.32) + way * 0.2, k - h, way, (0.36, 0.2), 'coxa' + e, 78, 0.032, 0.038, 6, 11, 0.35, point=0.4)
        plate(body, mix(h, k, 0.78) + way * 0.135, k - h, way, (0.24, 0.15), 'coxa' + e, 78, 0.024, 0.032, 5, 9, 0.35, point=0.4)
        plate(body, k + (0, 0.02, 0.095), unit(t_ - k) + vec(0, 0, 0.35), (q * 0.15, 0.4, 1), (0.28, 0.125), 'canela' + e, 82, 0.02, 0.03, 5, 9, 0.35, point=0.4)
        claw(body, t_ + (0, 0.0, -0.03), t_ + (0, 0.07, -0.21), 0.05, 'tarso' + e, shell, rim, (0, -0.02, 0), 7)
        for turn in (-34, 0, 34):
            w = euler(0, turn * q + 6 * q) @ vec(0, 0, 1)
            claw(body, f + w * 0.14 + (0, -0.012, 0), f + w * 0.32 + (0, -0.062, 0), 0.054, 'pe' + e, shell, 'Bone', (0, 0.035, 0), 7, 1.0, 0.45)


def escudo(b, body, glow):
    for bone, turn in hinges:
        t = math.radians(turn)
        out = vec(math.sin(t), math.cos(t), 0)
        spot_ = petal(body, glow, front, (0, 0, 1), out, deepth, width, bone, 58.6, 0.075, 0.06, 0.97, 0.03, 0.0, 0.0, 11, 13, 0, 0.05)
        tier(body, spot_, 0.015, 0.42, bone, 0.066, 0.02, (0.075, 0.925), 0.1, 5, 13, keel=0.02)
        tier(body, spot_, 0.27, 0.68, bone, 0.078, 0.026, (0.12, 0.88), 0.12, 5, 11, keel=0.022)
        tier(body, spot_, 0.52, 0.985, bone, 0.085, 0.05, (0.16, 0.84), 0.12, 6, 9, keel=0.024, taper=0.25)
        for v in (0.028, 0.972):
            path = [spot_(u, v, 1) + unit(out + vec(0, 0, 1.4 * u)) * 0.004 for u in np.linspace(0.08, 0.95, 11)]
            glow.tube(path, [0.007, 0.013, 0.016, 0.018, 0.018, 0.018, 0.018, 0.017, 0.015, 0.011, 0.005], light, bone, 6)
        for v, u, s in ((0.3, 0.2, 0.022), (0.7, 0.2, 0.022)):
            c = spot_(u, v, 1)
            n = unit(c - front - vec(0, 0, 0.1))
            lantern(body, glow, c + n * 0.052, n, s, bone, rim)


def completo():
    b = couracado()
    m = esculpe(b)
    body, glow = m.mesh(4600, True), Pile()
    bolsas(b, body, glow)
    boca(b, body, glow)
    couraca(b, m, body, glow)
    escudo(b, body, glow)
    b.part('corpo;base', body)
    b.part('brilho;base', glow)
    return b


def abre(k, wobble=0.0):
    return {'testa': (-58 * k + wobble, 0, 0), 'bracoE': (4 * k, -40 * k, -20 * k), 'bracoD': (4 * k, 40 * k, 20 * k), 'antebracoE': (0, -26 * k + wobble, 0), 'antebracoD': (0, 26 * k - wobble, 0)}


if __name__ == '__main__':
    b = completo()
    base = joined(b)
    if '-foto' in sys.argv:
        aberto = posed(b, abre(1))
        shot('cou_a', [moved(base, (-2.7, 0, 0), 12), moved(base, (-0.5, 0, 0), 80), moved(base, (1.7, 0, 0), 205), person((3.3, 0, 0))], (0.2, 1.7, 7.6), (0.2, 1.05, 0), 46, (1750, 850))
        shot('cou_b', [moved(aberto, (0, 0, 0), 18)], (0.5, 1.7, 3.9), (0, 1.12, 0), 40, (1100, 900))
    b.finish()
