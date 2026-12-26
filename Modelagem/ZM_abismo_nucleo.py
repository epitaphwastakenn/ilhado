from ZM_abismo_tecnica import *

base_nucleo = Vector((-1.4, -15.5, -21.4))
eixo_grande = Vector((-0.075, 1.0, -0.045)).normalized()
ramos_nucleo = [(4, 2.6, 36, 1.35, 9.5), (62, 2.7, 30, 1.25, 8.6), (118, 2.6, 38, 0.95, 7.2), (176, 2.9, 25, 1.75, 14.5), (214, 3.0, 40, 1.0, 7.6), (262, 2.8, 21, 1.8, 15.5), (300, 3.1, 33, 1.2, 10.5), (335, 3.4, 48, 0.8, 6.0)]
ponta_broca = Vector((-0.9, 3.9, -20.2))
topo_haste = Vector((7.4, 25.5, -31.2))


@peca
def estilhaco(p, rng, comp=31.0, r=3.5):
    b = Vector((0, 0, 0))
    placas(p, rng, r * 1.75, 0.95, 26, 0.12)
    viva(p, rng, b, eixo_grande, r, comp, 11, lados=8, falta=0.07, ponta=0.7, afina=0.62, desvio=(-0.5, 0, 0.7))
    d, u, w = eixos(eixo_grande)
    p.casco([tuple(b + d * comp * t + (u * math.cos(math.tau * s / 8) + w * math.sin(math.tau * s / 8)) * r * f) for t, f in ((0.0, 1.0), (0.34, 0.84), (0.69, 0.64)) for s in range(8)])
    p.casco([tuple(b + d * comp * t + (u * math.cos(math.tau * s / 6) + w * math.sin(math.tau * s / 6)) * r * f) for t, f in ((0.68, 0.64), (0.99, 0.06)) for s in range(6)])
    for grau, dist, t, raio, alto in ramos_nucleo:
        a = math.radians(grau)
        q, dd = b + Vector((math.cos(a) * dist, 0, math.sin(a) * dist)), Vector((math.cos(a) * math.sin(math.radians(t)), math.cos(math.radians(t)), math.sin(a) * math.sin(math.radians(t))))
        viva(p, rng, q, dd, raio, alto, max(4, round(alto / raio / 1.7)), falta=0.08)
        e0, e1, e2 = eixos(dd)
        p.casco([tuple(q + dd * alto * tt + (e1 * math.cos(math.tau * s / 6) + e2 * math.sin(math.tau * s / 6)) * raio * f) for tt, f in ((0.0, 0.95), (0.66, 0.72)) for s in range(6)])
    for i in range(15):
        t, a = rng.uniform(0.1, 0.62), rng.random() * math.tau
        fora = u * math.cos(a) + w * math.sin(a)
        q = b + d * comp * t + fora * r * (0.8 - 0.34 * t)
        lasca(p, rng, q, fora + d * rng.uniform(0.35, 1.1), rng.uniform(0.13, 0.3), rng.uniform(1.1, 2.6), brasa=2)
    for i in range(16):
        a, q = rng.random() * math.tau, r * rng.uniform(1.0, 1.72)
        lasca(p, rng, (math.cos(a) * q, 0.1, math.sin(a) * q), (math.cos(a) * rng.uniform(0.3, 0.9), 1, math.sin(a) * rng.uniform(0.3, 0.9)), rng.uniform(0.12, 0.3), rng.uniform(0.9, 2.6), brasa=2)
    p.soltos = True


@peca
def haste_sonda(p, rng):
    a, b = topo_haste - base_nucleo, ponta_broca - base_nucleo
    d = (b - a).normalized()
    _, u, w = eixos(d)
    comp = (b - a).length
    ponto = lambda t: a + d * comp * t + u * 0.5 * math.sin(math.pi * t) + w * 0.24 * math.sin(math.tau * t)
    pts = [a - d * 1.4 + u * 1.1 + Vector((0.6, 0.5, 0)), a - d * 0.5 + u * 0.22] + [ponto(i / 9) for i in range(10)]
    p.cano(pts, 0.125, 'MetalLight', 9)
    for i in range(1, 9):
        c = ponto(i / 9 - 0.02)
        p.cano([c - d * 0.36, c - d * 0.26, c + d * 0.26, c + d * 0.36], [0.13, 0.205, 0.205, 0.13], 'SteelGrayDark', 9)
        p.cano([c + d * 0.05, c + d * 0.12], 0.215, 'HullRed' if i % 2 else 'Hazard', 9)
    c = ponto(0.88)
    p.cano([c, ponto(0.97)], 0.24, 'SteelGrayDark', 10)
    p.cano([ponto(0.955), ponto(0.975), ponto(1.0)], [0.25, 0.4, 0.3], 'MetalLight', 10)
    for i in range(3):
        g = math.tau * i / 3
        q = ponto(0.995) + (u * math.cos(g) + w * math.sin(g)) * 0.24
        p.cano([q - d * 0.22, q + d * 0.18], [0.24, 0.12], 'SteelGrayLight', 8)
    meio = ponto(0.62)
    with p.frame(meio.x, meio.y, meio.z + 0.24, 0, 0, 0):
        p.bloco(-1.15, -0.36, -0.03, 1.15, 0.36, 0.03, 'EyeWhite', 0.01)
        p.bloco(-1.15, -0.36, 0.025, 1.15, -0.27, 0.0365, 'HullRed')
        p.texto('MARULHO', (0.0, 0.1, 0.0365), 0.36, 'HullRed')
        p.texto('412 M', (0.0, -0.17, 0.0365), 0.15, 'Black')
        for s in (-0.5, 0.5): p.barra((s * 0.5, 0, -0.02), (s * 0.1, 0.0, -0.22), 0.05, 0.05, 'MetalDark')
    preso = ponto(0.6)
    for q in ((12.35, 11.7, -20.9), (-7.3, 11.7, -21.4), (5.2, 11.7, -14.45)): p.cano([preso, Vector(q) - base_nucleo], 0.03, 'MetalDark', 4)
    p.cano([preso - d * 0.3, preso + d * 0.3], 0.24, 'MetalDark', 8)
    for i in range(9):
        g = rng.random() * math.tau
        lasca(p, rng, ponto(0.985) + (u * math.cos(g) + w * math.sin(g)) * rng.uniform(0.3, 0.75) + d * 0.5, -d * rng.uniform(0.5, 1.0) + (u * math.cos(g) + w * math.sin(g)) * 0.7, rng.uniform(0.08, 0.17), rng.uniform(0.6, 1.5), brasa=2)
    p.soltos = True


@peca
def perfuradora(p, rng):
    p.bloco(-0.55, 0, -0.42, 0.55, 0.16, 0.5, 'MetalDark', 0.02)
    p.torno([(0.3, 0.16), (0.3, 0.28), (0.2, 0.32), (0.2, 0.95)], 'Hazard', 12, liso=False)
    p.bloco(-0.3, 0.9, -0.34, 0.3, 1.45, 0.3, 'Hazard', 0.04)
    p.bloco(-0.32, 1.0, -0.36, 0.32, 1.1, 0.32, 'Black')
    p.barra((0, 1.2, -0.1), (0, 1.36, 1.15), 0.24, 0.24, 'SteelGrayDark', 0.02)
    p.barra((0, 1.34, 1.05), (0, 1.12, 2.0), 0.16, 0.16, 'MetalLight', 0.01)
    p.cano([(0, 1.12, 1.95), (0, 1.02, 2.45)], [0.09, 0.03], 'MetalLight', 8)
    p.cano([(0.2, 1.3, -0.2), (0.45, 1.7, 0.4), (0.12, 1.45, 1.1)], 0.025, 'Rubber', 5)
    p.bloco(-0.52, 0.16, -0.38, -0.3, 1.05, -0.1, 'SteelGrayLight', 0.012)
    P.medidor(p, -0.41, 0.9, -0.1, 0.07, 230)
    p.bloco(-0.46, 0.64, -0.102, -0.36, 0.7, -0.086, 'NadirRed', em='g')
    p.solido(-0.55, 0, -0.42, 0.55, 1.45, 0.5)
    p.soltos = True


inteiras.update({'estilhaco', 'haste_sonda'})
Kit.entram |= {'estilhaco', 'haste_sonda'}
