from BARCO_kit import *

pinta = {
    'ilha': dict(baixo='Airliner', casco='ClothOrange', faixa='ClothWhite', alto='ClothWhite', deque='EyeWhite', filete='AirlinerTeal', estofo='EyeWhite', vivo='AirlinerTeal', piso=('WoodLight', 'PlankLight'), motor=('ClothWhite', 'ClothOrange'), nome='FOI MAL, VIZINHO', letra='ClothNavy', console='EyeWhite'),
    'tundra': dict(baixo='ClothBlack', casco='HullRed', faixa='ClothWhite', alto='DrillIron', deque='SteelGrayLight', filete='HullRed', estofo='CharLeatherDark', vivo='BorealFur', piso=('PlankDark', 'WoodDark'), motor=('DrillIron', 'HullRed'), nome='FREEZER VELOZ', letra='ClothWhite', console='DrillIron'),
    'deserto': dict(baixo='MummyCloth', casco='PlasterMint', faixa='PaleRock', alto='DuneLight', deque='MummyCloth', filete='Rust', estofo='ClothKhaki', vivo='SandstoneDark', piso=('DeadWood', 'PaleRock'), motor=('MummyCloth', 'Rust'), nome='MIRAGEM 12X', letra='SandstoneDark', console='MummyCloth'),
}
casco = Casco(-3.3, 3.55, [(0, 1.08), (0.3, 1.2), (0.55, 1.2), (0.75, 1.0), (0.9, 0.56), (1, 0.035)], [(0, 0.8), (0.4, 0.84), (0.7, 0.98), (1, 1.2)], [(0, -0.42), (0.5, -0.45), (0.72, -0.38), (0.88, -0.12), (1, 0.42)], ([(0, 0.9), (0.6, 0.88), (1, 0.8)], [(0, -0.06), (0.5, 0.0), (0.75, 0.2), (0.9, 0.52), (1, 0.85)]), 0.6, 1.1, 0.0, 0.07, 0.03, 2.3)
chao, frente, painelZ, popaZ = 0.2, 1.72, 0.62, -2.62


def faz(mapa):
    c = pinta[mapa]
    rng = random.Random(11)
    reset()

    def cor(j, i):
        if j < 4: return c['baixo']
        return c['casco'] if j < 7 else c['alto']
    corpo = casco.casca(cor, 4, 5, 0, 0)
    corpo += casco.talhamar('SteelGrayLight', 0.022, 0.018, 0.45)
    corpo += casco.verdugo(0.5, 0.045, 0.035, c['baixo'], 0, 0.95) + casco.verdugo(0.3, 0.03, 0.03, c['baixo'], 0, 0.82) + casco.verdugo(0.8, 0.012, 0.045, c['faixa'], 0, 0.985) + casco.verdugo(0.735, 0.01, 0.018, c['filete'], 0, 0.98)
    corpo += casco.verdugo(0.965, 0.04, 0.05, 'DrillIron' if mapa != 'deserto' else 'Rubber', 0, 1)
    corpo += casco.verdugo(0.965, 0.05, 0.012, 'SteelGrayLight', 0, 1)
    interior = casco.forro(chao, lambda z: casco.topo(z) + 0.01, popaZ, frente, lambda j: c['deque'] if j else c['vivo'], 5, 14, 0.1)
    interior += [piso(chao, passos(popaZ, frente, 14), casco.largo(chao, 0.08), ripas(1.15, 0.12), lambda j: c['piso'][j % 2])]
    interior += [grade([[(l * casco.meia(z, chao + y, 0.1 + 0.02 * (y == 0)), chao + y, z) for y in (0, 0.05)] for z in passos(popaZ, frente, 14)], 'SteelGrayDark', lambda m, l=l: P(-l, 0, 0)) for l in (-1, 1)]
    interior += antepara(casco, frente, chao, casco.topo(frente), 0.04, lambda j: c['deque'], (), 0.08, 0.2, 0.3)
    corpo += casco.alca(0.14, 0.02, 0.05, c['deque'], 0, casco.acha(1.0, 0.9), 0.02, c['deque'], 1.0, False)
    t0 = casco.acha(painelZ + 0.3, casco.topo(painelZ + 0.3))
    corpo += casco.coberta(t0, lambda i, j: c['deque'], 0.1, 8, 0.03)
    corpo += casco.alca(0.07, 0.022, 0.05, c['deque'], t0 - 0.02, 1, 0.02, c['deque'], 1.0, False)
    za = casco.z(t0, casco.S(t0))
    ta = casco.S(t0)
    corpo.append(grade([[(x, y, za) for x, y in ((u * casco.B(t0), ta - 0.1), (u * casco.B(t0), ta + 0.03 + 0.1 * (1 - u * u)))] for u in passos(-1, 1, 8)], c['deque'], rumoP(0, 0, -1)))
    interior.append(piso(lambda z: casco.topo(z) - 0.02, passos(za, frente, 4), lambda z: casco.meia(z, casco.topo(z) - 0.03, 0.05), (-1.3, -0.6, 0, 0.6, 1.3), 'SteelGrayDark', (), True))

    def noDeque(x, z, h=0.0):
        t = casco.acha(z, casco.topo(z))
        b = casco.B(t)
        return (x, casco.S(t) + 0.03 + 0.1 * (1 - min(1, abs(x) / b) ** 2) * min(1, b * 1.6) + h, z)
    for lado in (-1, 1):
        pts = []
        for z0, z1 in ((1.35, 2.35),):
            q = [noDeque(lado * 0.1, z0, 0.005), noDeque(lado * 0.72, z0, 0.005), noDeque(lado * 0.6, 1.9, 0.005), noDeque(lado * 0.38, z1, 0.005), noDeque(lado * 0.1, z1, 0.005)]
            meio = sum((Vector(p) for p in q), Vector()) / 5
            e = [tuple(Vector(p) + Vector((0, 0.05, 0))) for p in q]
            n = (Vector(q[2]) - Vector(q[0])).cross(Vector(q[1]) - Vector(q[0])).normalized()
            corpo.append(plate(e, n if n.y > 0 else -n, 0.07, c['estofo'], 0.022, c['vivo']))
    corpo += [drum(noDeque(0, 2.62, 0.0), 0.17, 0.03, 'SteelGrayLight', (0, 1, 0.08), 18, 0.008), drum(noDeque(0, 2.62, 0.012), 0.14, 0.02, 'DrillIron', (0, 1, 0.08), 18, 0.004), tube([noDeque(-0.06, 2.56, 0.02), noDeque(-0.05, 2.56, 0.05), noDeque(0.05, 2.56, 0.05), noDeque(0.06, 2.56, 0.02)], 0.008, 'SteelGrayLight', 5)]
    corpo += [box(noDeque(0, 3.3, 0.02), (0.13, 0.03, 0.4), 'SteelGrayLight', 0.006), drum(noDeque(0, 3.5, 0.05), 0.035, 0.07, 'Rubber', (1, 0, 0), 10, 0.006)] + [tube([noDeque(0, 3.5, 0.085), noDeque(0, 3.3, 0.06), noDeque(0, 2.95, 0.03)], 0.012, 'Rope', 5)] + rolo(noDeque(0.0, 2.95, 0.0), 0.12, 3, 0.012, 'Rope')
    for lado in (-1, 1):
        linha = []
        for z in (1.15, 1.5, 1.95, 2.4, 2.8, 3.15):
            t = casco.acha(z, casco.topo(z))
            x = casco.B(t) - 0.075
            pe = Vector((lado * x, casco.S(t) + 0.035, z))
            alto = pe + Vector((lado * 0.02, 0.0 if z == 1.15 else 0.3, 0))
            linha.append(tuple(alto))
            if z > 1.2: corpo += [tube([tuple(pe), tuple(alto)], 0.012, 'SteelGrayLight', 6), drum(tuple(pe), 0.026, 0.016, 'SteelGrayLight', (0, 1, 0), 8, 0.003)]
        linha += [(lado * 0.1, casco.S(1) + 0.33, 3.44), (0, casco.S(1) + 0.33, 3.47)]
        corpo.append(tube(linha, 0.016, 'SteelGrayLight', 7))
        for t, s in ((0.06, 1.0), (0.5, 0.9), (0.84, 1.0)):
            p = casco.ponto(t, 1)
            corpo += cunho((lado * (p[0] - 0.05), p[1] + 0.045, p[2]), lado * (0 if t < 0.6 else -24), s, 'SteelGrayLight')
    topoC = ta + 0.13
    larg = casco.B(t0) - 0.1
    consola = [(painelZ + 0.34, 0.62), (painelZ + 0.02, 0.7), (painelZ - 0.1, 0.86), (painelZ - 0.08, 1.0), (painelZ + 0.03, topoC), (painelZ + 0.34, topoC + 0.03)]
    interior.append(sharp(loft([[(u * (larg + 0.03), y, z) for z, y in consola] for u in (-1, 1)], lambda i, j: c['console'], None, True, (True, True), c['console']), 30))
    interior += [box((0, 0.93, painelZ - 0.1), (larg * 1.9, 0.03, 0.03), c['vivo'], 0.008)]
    n = Vector((0, 0.13, -0.11)).normalized()
    base = Vector((0, (1.0 + topoC) / 2, painelZ - 0.025))
    ang = math.degrees(math.atan2(0.11, topoC - 1.0))
    px = -0.5
    interior.append(box(tuple(base + n * 0.004 + Vector((px, 0, 0))), (0.56, topoC - 1.01, 0.012), 'DrillIron', 0.004, (ang, 0, 0)))
    for x, r in ((px - 0.17, 0.056), (px + 0.17, 0.056)): interior += [drum(tuple(base + n * 0.014 + Vector((x, 0, 0))), r, 0.012, 'SteelGrayLight', tuple(n), 16, 0.003), drum(tuple(base + n * 0.018 + Vector((x, 0, 0))), r * 0.85, 0.012, 'Black', tuple(n), 16, 0.001)]
    interior += [box(tuple(base + n * 0.012 + Vector((px + x, -0.0, 0))), (0.022, 0.035, 0.014), k, 0.003, (ang, 0, 0)) for x, k in ((-0.045, 'Red'), (0, 'SteelGrayLight'), (0.045, 'SteelGrayLight'))]
    interior += [box(tuple(base + n * 0.006 + Vector((0.5, 0, 0))), (0.4, topoC - 1.02, 0.016), c['vivo'], 0.006, (ang, 0, 0)), tube([tuple(base + n * 0.05 + Vector((0.33, 0.0, 0))), tuple(base + n * 0.05 + Vector((0.67, 0.0, 0)))], 0.011, 'SteelGrayLight', 6)] + [tube([tuple(base + n * 0.0 + Vector((x, 0.0, 0))), tuple(base + n * 0.052 + Vector((x, 0.0, 0)))], 0.01, 'SteelGrayLight', 6) for x in (0.35, 0.65)]
    bus = (px, topoC + 0.05, painelZ + 0.14)
    interior += [lathe(bus, [(0, -0.05), (0.06, -0.05), (0.055, -0.01), (0.045, 0.0)], 'DrillIron', 12, (0, 1, 0))]
    bussola((bus[0], bus[1] + 0.006, bus[2]), 0.042)
    acesos = []
    for x, r in ((px - 0.17, 0.045), (px + 0.17, 0.045)):
        m = base + n * 0.0255 + Vector((x, 0, 0))
        acesos.append(rosca(tuple(m), r * 0.82, 0.003, 'Flash', tuple(n), None, 14, 4))
        nome = 'PonteiroV' if x < px else 'PonteiroG'
        join(nome, [beam(tuple(m), tuple(m + Vector((0, n.z * -1, n.y)).normalized() * r * 0.8), 0.006, 0.003, 'Red', 0), drum(tuple(m), 0.008, 0.006, 'Red', tuple(n), 8, 0.001)], tuple(m))
    vol = (px, 0.95, painelZ - 0.36)
    interior += [tube([(px, 0.9, painelZ - 0.06), (px, 0.935, painelZ - 0.34)], 0.024, 'Black', 8)]
    join('Volante', steering_wheel(vol, 30, 0.18, 0.016, (90, 210, 330), 'Black' if mapa != 'deserto' else 'Leather'), vol)
    mx, my, mz = -0.16, 0.93, painelZ - 0.14
    interior += [box((mx, 0.89, painelZ - 0.11), (0.09, 0.12, 0.12), 'DrillIron', 0.014)]
    join('Manete', [drum((mx, my, mz), 0.03, 0.1, 'SteelGrayLight', (1, 0, 0), 10, 0.005), tube([(mx - 0.04, my, mz), (mx - 0.04, my + 0.15, mz - 0.03)], 0.01, 'SteelGrayLight', 6), tube([(mx - 0.06, my + 0.16, mz - 0.032), (mx + 0.03, my + 0.16, mz - 0.032)], 0.019, 'Red', 8)], (mx, my, mz))
    zb0, yb0 = painelZ + 0.22, topoC + 0.02
    baseV = [(-larg - 0.0, ta + 0.045, painelZ - 0.45), (-larg * 0.97, yb0 - 0.02, painelZ + 0.1), (-larg * 0.56, yb0 + 0.02, zb0 + 0.14), (0, yb0 + 0.045, zb0 + 0.2), (larg * 0.56, yb0 + 0.02, zb0 + 0.14), (larg * 0.97, yb0 - 0.02, painelZ + 0.1), (larg, ta + 0.045, painelZ - 0.45)]
    topoV = [(-larg * 0.93, ta + 0.2, painelZ - 0.52), (-larg * 0.86, 1.52, painelZ - 0.22), (-larg * 0.5, 1.58, painelZ - 0.05), (0, 1.6, painelZ + 0.0), (larg * 0.5, 1.58, painelZ - 0.05), (larg * 0.86, 1.52, painelZ - 0.22), (larg * 0.93, ta + 0.2, painelZ - 0.52)]
    baseV[2] = (baseV[2][0], noDeque(baseV[2][0], baseV[2][2])[1] + 0.015, baseV[2][2])
    baseV[3] = (0, noDeque(0, baseV[3][2])[1] + 0.015, baseV[3][2])
    baseV[4] = (baseV[4][0], baseV[2][1], baseV[4][2])
    vidros = [mesh('v', [baseV[i], baseV[i + 1], topoV[i + 1], topoV[i]], [(0, 1, 2), (0, 2, 3)], ['Glass'] * 2, lambda m: P(0, 1.2, 0), True) for i in range(6)]
    corpo += [tube(topoV, 0.017, 'SteelGrayLight', 7), tube(baseV, 0.022, 'DrillIron', 6)] + [tube([baseV[i], topoV[i]], 0.014, 'SteelGrayLight', 6) for i in (0, 1, 2, 4, 5, 6)]
    for i, (x, z) in enumerate(((-0.5, -0.2), (0.5, -0.2))):
        interior += [lathe((x, chao, z), [(0, 0.0), (0.17, 0.0), (0.17, 0.02), (0.05, 0.035), (0.045, 0.28), (0.13, 0.3), (0, 0.3)], 'SteelGrayLight', 14, (0, 1, 0))]
        interior += [gomo([(x, chao + 0.29, z, 0.42, 0.42, 0.1), (x, chao + 0.33, z, 0.5, 0.5, 0.12), (x, chao + 0.41, z, 0.5, 0.5, 0.12), (x, chao + 0.44, z, 0.42, 0.42, 0.1)], lambda a, b: c['vivo'] if a == 0 else c['estofo'])]
        interior += [gomo([(x, chao + 0.4, z - 0.2, 0.44, 0.12, 0.05), (x, chao + 0.55, z - 0.24, 0.5, 0.13, 0.05), (x, chao + 0.72, z - 0.265, 0.5, 0.13, 0.05), (x, chao + 0.86, z - 0.28, 0.48, 0.11, 0.045), (x, chao + 0.95, z - 0.29, 0.36, 0.07, 0.03)], lambda a, b: c['vivo'] if a == 1 else c['estofo'])]
        for l in (-1, 1): interior += [gomo([(x + l * 0.235, chao + 0.45, z + 0.0, 0.05, 0.3, 0.02), (x + l * 0.235, chao + 0.56, z, 0.065, 0.34, 0.025), (x + l * 0.235, chao + 0.585, z, 0.05, 0.3, 0.02)], c['vivo'])]
    zb = popaZ + 0.34
    m = casco.meia(zb, chao + 0.12, 0.11)
    interior += [box((0, chao + 0.14, zb), (m * 2, 0.28, 0.56), c['deque'], 0.02), box((0, chao + 0.05, zb + 0.285), (m * 1.9, 0.08, 0.012), c['vivo'], 0.003)]
    for x in (-m * 0.667, 0, m * 0.667):
        interior += [gomo([(x, chao + 0.275, zb, m * 0.6, 0.52, 0.08), (x, chao + 0.33, zb, m * 0.655, 0.57, 0.1), (x, chao + 0.4, zb, m * 0.655, 0.57, 0.1), (x, chao + 0.43, zb, m * 0.56, 0.49, 0.08)], lambda a, b: c['vivo'] if a == 0 else c['estofo'])]
        interior += [gomo([(x, chao + 0.4, zb - 0.23, m * 0.6, 0.11, 0.045), (x, chao + 0.52, zb - 0.25, m * 0.655, 0.13, 0.05), (x, chao + 0.72, zb - 0.27, m * 0.64, 0.11, 0.045), (x, chao + 0.79, zb - 0.28, m * 0.5, 0.06, 0.025)], lambda a, b: c['vivo'] if a == 1 else c['estofo'])]
    yp = casco.topo(popaZ) + 0.015
    corpo += antepara(casco, popaZ - 0.02, chao, yp, 0.04, lambda j: c['deque'], (), 0.05, 0.2, 0.4)
    corpo += [piso(yp + 0.012, [-3.3, -3.1, -2.85, popaZ + 0.02], lambda z: casco.meia(z, casco.topo(z) - 0.01, 0.02), ripas(1.15, 0.13), lambda j: c['piso'][j % 2])]
    corpo += [box((0, yp - 0.02, popaZ + 0.02), (casco.meia(popaZ, yp - 0.05, 0.05) * 2, 0.07, 0.035), c['deque'], 0.01), box((0, yp - 0.015, -3.3), (casco.B(0) * 2 - 0.02, 0.07, 0.04), c['deque'], 0.01)]
    tb = [box((0.62, yp + 0.03, -2.97), (0.52, 0.035, 0.44), c['deque'], 0.012), box((0.62, yp + 0.05, -2.81), (0.1, 0.016, 0.03), 'SteelGrayLight', 0.004)]
    join('TampaBau', tb, (0.62, yp + 0.02, -3.18))
    corpo += [drum((-0.72, yp + 0.02, -2.78), 0.045, 0.02, 'SteelGrayLight', (0, 1, 0), 12, 0.004), drum((-0.72, yp + 0.03, -2.78), 0.03, 0.016, 'Red', (0, 1, 0), 10, 0.003)]
    for l in (-1, 1):
        x = l * 0.72
        corpo += [box((x, 0.26, -3.5), (0.62, 0.05, 0.46), c['deque'], 0.016)] + [box((x + q * 0.11, 0.288, -3.5), (0.095, 0.014, 0.38), c['piso'][q % 2], 0.003) for q in (-2, -1, 0, 1, 2)]
        corpo += [beam((x + q * 0.2, 0.24, -3.66), (x + q * 0.2, 0.04, -3.29), 0.04, 0.03, 'SteelGrayLight', 0.006) for q in (-1, 1)]
    corpo += [tube([(0.55, 0.25, -3.68), (0.55, -0.32, -3.7), (0.85, -0.32, -3.7), (0.85, 0.25, -3.68)], 0.014, 'SteelGrayLight', 6)] + [tube([(0.55, y, -3.69), (0.85, y, -3.69)], 0.014, 'SteelGrayLight', 6) for y in (0.05, -0.14)]
    corpo += [tube([(0.55, 0.3, -3.34), (0.55, yp + 0.3, -3.27), (0.55, yp + 0.34, -3.2), (0.55, yp + 0.02, -3.16)], 0.013, 'SteelGrayLight', 6)]
    my = 0.86
    mot, hel = motor((0, my, -3.42), 1.25, *c['motor'], False, 1.16, 'RONCADOR 150')
    join('Motor', mot, (0, my, -3.42))
    corpo += [box((0, my - 0.16, -3.33), (0.36, 0.5, 0.07), 'DrillIron', 0.014)] + leva(garra((0, 0, 0), 1.2), (0, my - 0.02, -3.37)) + [tube([(0.12, yp + 0.02, -3.2), (0.13, yp + 0.14, -3.28), (0.09, yp + 0.18, -3.42), (0.05, yp + 0.17, -3.52)], 0.016, 'Black', 6)]
    join('Helice', helice(hel, 0.17, 3, 'SteelGrayLight'), hel)
    mastro = (-0.86, yp + 0.0, -3.05)
    corpo += [tube([mastro, (-0.86, 1.75, -3.1)], 0.013, 'SteelGrayLight', 7), lathe((-0.86, 1.75, -3.1), [(0.02, 0), (0.035, 0.01), (0, 0.011)], 'DrillIron', 10, (0, 1, 0)), lathe((-0.86, 1.826, -3.1), [(0, 0), (0.035, 0.001), (0.02, 0.014), (0, 0.015)], 'DrillIron', 10, (0, 1, 0))]
    acesos += [lathe((-0.86, 1.758, -3.1), [(0, 0), (0.028, 0.002), (0.028, 0.066), (0, 0.068)], 'Flash', 10, (0, 1, 0), 60)]
    for l, k in ((-1, 'NadirRed'), (1, 'ToxicLight')):
        p = noDeque(l * 0.3, 3.0, 0.02)
        corpo.append(box(p, (0.07, 0.05, 0.13), 'SteelGrayLight', 0.014))
        acesos.append(box((p[0] + l * 0.032, p[1] + 0.004, p[2] + 0.02), (0.02, 0.03, 0.09), k, 0.005))
    fx, fy, fz = noDeque(0, 1.16, 0.0)
    corpo += [tube([(fx, fy, fz), (fx, fy + 0.09, fz)], 0.02, 'SteelGrayLight', 7), lathe((fx, fy + 0.15, fz), [(0, -0.08), (0.05, -0.07), (0.085, 0.0), (0.09, 0.07), (0.08, 0.075)], 'SteelGrayLight', 14, (0, 0, 1))]
    acesos.append(lathe((fx, fy + 0.15, fz), [(0.082, 0.068), (0.05, 0.078), (0, 0.08)], 'Flash', 14, (0, 0, 1), 60))
    corpo += apagadas(acesos)
    join('LuzAcesa', acesos)
    corpo += batiza(casco, c['nome'], -0.25, 0.33, 0.24, c['letra'], 3.0, 0.008)
    lz, lw = -3.3, 0.5
    for l in (-1, 1):
        for z in (-2.55, 2.0):
            m, y = casco.meia(z, casco.topo(z), 0), casco.topo(z)
            r = 0.085
            fora = max(casco.meia(z, q, 0) for q in (y - 0.15, y - 0.35, y - 0.5)) + r + 0.045
            corpo += defensa((l * fora, y - 0.1, z), 0.42, r, 'EyeWhite' if mapa != 'tundra' else 'HullRed', c['filete'] if mapa != 'tundra' else 'DrillIron')
            corpo += [tube([(l * (m - 0.07), y + 0.05, z), (l * (m + 0.03), y + 0.055, z), (l * fora, y - 0.02, z), (l * fora, y - 0.12, z)], 0.009, 'Rope', 5)]
    if mapa == 'ilha':
        z = -3.1
        corpo += [tube([(0.9, yp, z), (0.9, 2.15, z - 0.14)], 0.014, 'WoodLight', 7), drum((0.9, 2.16, z - 0.14), 0.024, 0.03, 'Gold', (0, 1, 0), 10, 0.006)]
        linhas = [[(0.9 + math.sin(i * 0.9) * 0.05 * i / 6 + e, lerp(a, b, j / 3), z - 0.15 - i * 0.1) for a, b in ((1.72 - 0.0 * i, 2.1),) for j in range(4)] for i in range(7) for e in (0,)]
        frente_ = [[(x - 0.004, y, q) for x, y, q in l] for l in linhas]
        tras = [[(x + 0.004, y, q) for x, y, q in l] for l in linhas]
        corpo += [grade(frente_, lambda i, j: ('AirlinerTeal', 'ClothYellow', 'ClothOrange')[j], rumoP(-1, 0, 0)), grade(tras, lambda i, j: ('AirlinerTeal', 'ClothYellow', 'ClothOrange')[j], rumoP(1, 0, 0))]
        interior += [gomo([(0.0, chao, -1.3, 0.5, 0.34, 0.05), (0.0, chao + 0.25, -1.3, 0.52, 0.36, 0.05)], 'ClothBlue'), gomo([(0.0, chao + 0.25, -1.3, 0.54, 0.38, 0.05), (0.0, chao + 0.31, -1.3, 0.5, 0.34, 0.05)], 'ClothWhite')]
    if mapa == 'tundra':
        for l in (-1, 1):
            corpo += gelo([(l * (p[0] - 0.02), p[1] + 0.045, p[2]) for p in casco.trilho(0.3, 0.52, 0, 8)], 0.13, rng, 0.05, 12, lambda q, k=l: (k, 0, 0), 0.24)
            corpo += gelo([(l * (p[0] - 0.02), p[1] + 0.045, p[2]) for p in casco.trilho(0.66, 0.97, 0, 10)], 0.13, rng, 0.06, 16, lambda q, k=l: (k, 0, 0), 0.3)
        corpo += monte(noDeque(0.45, 2.55, -0.02), 0.3, 0.34, 0.13, rng) + monte(noDeque(-0.28, 2.85, -0.02), 0.22, 0.3, 0.1, rng) + monte((-0.55, yp, -2.95), 0.28, 0.2, 0.1, rng)
        interior += [box((0.0, chao + 0.45, zb + 0.05), (0.7, 0.04, 0.5), 'BorealFurDark', 0.018), box((0.0, chao + 0.3, zb + 0.3), (0.7, 0.32, 0.03), 'BorealFurDark', 0.012)]
    if mapa == 'deserto':
        for l in (-1, 1):
            for z in (-2.2, 0.0):
                m, y = casco.meia(z, casco.topo(z), 0.07), casco.topo(z) + 0.04
                corpo += [tube([(l * m, y - 0.02, z), (l * (m + 0.01), 2.1, z), (l * (m - 0.08), 2.2, z)], 0.017, 'SteelGrayLight', 7), drum((l * m, y + 0.006, z), 0.035, 0.016, 'SteelGrayLight', (0, 1, 0), 10, 0.003)]
        corpo += [tube([(-casco.meia(z, casco.topo(z), 0.15), 2.2, z), (casco.meia(z, casco.topo(z), 0.15), 2.2, z)], 0.016, 'SteelGrayLight', 7) for z in (-2.2, 0.0)]
        corpo += toldo(-2.35, 0.12, 1.14, 1.14, 2.3, 0.09, ('SandstoneDark', 'MummyCloth'), 0.12, 7, 10)
        interior += [gomo([(0.0, chao, -1.3, 0.34, 0.2, 0.04), (0.0, chao + 0.34, -1.3, 0.34, 0.2, 0.04), (0.0, chao + 0.4, -1.3, 0.2, 0.14, 0.04)], 'ClothKhaki'), drum((0.1, chao + 0.42, -1.3), 0.03, 0.05, 'Black', (0, 1, 0), 10, 0.005)]
    join('Interior', interior)
    join('Corpo', corpo)
    join('Vidro', vidros)
    contorno(casco, 0.0, 0.04)
    q = chao + 0.44 + 0.125
    assento(0, (-0.5, q, -0.18), pes(-0.5, chao, 0.36), (-1.6, 0.9, -0.35), [(px - 0.172, 0.97, painelZ - 0.38), (px + 0.172, 0.97, painelZ - 0.38)])
    assento(1, (0.5, q, -0.18), pes(0.5, chao, 0.36), (1.6, 0.9, -0.35))
    assento(2, (-0.48, q - 0.01, zb + 0.02), pes(-0.48, chao, zb + 0.55), (-1.6, 0.9, zb))
    assento(3, (0.48, q - 0.01, zb + 0.02), pes(0.48, chao, zb + 0.55), (1.6, 0.9, zb))
    for i, p in enumerate(((0, 0, 2.5), (0, 0, -3.2), (-1.05, 0, 1.0), (1.05, 0, 1.0), (-1.05, 0, -2.0), (1.05, 0, -2.0))): point('Flutua%d' % i, p)
    point('Proa', (0, 0.2, 3.4)), point('Popa', (0, 0, -3.35)), point('Jato', (hel[0], hel[1], hel[2] - 0.12))
    for i, (l, t) in enumerate(((-1, 0.84), (1, 0.84), (-1, 0.06), (1, 0.06))):
        p = casco.ponto(t, 1)
        point('Amarra%d' % i, (l * (p[0] - 0.05), p[1] + 0.09, p[2]))
    point('Ancora', noDeque(0, 3.5, 0.0)), point('Bau', (0.62, yp, -2.97)), point('Luz0', (-0.86, 1.79, -3.1)), point('Luz1', noDeque(-0.33, 3.0, 0.02)), point('Luz2', noDeque(0.33, 3.0, 0.02)), point('Farol', (0, casco.S(1) + 0.2, 3.62)), point('Tanque', (-0.72, yp + 0.04, -2.78))
    point('Entrada0', (0.72, 0.3, -3.55)), point('Entrada1', (-0.72, 0.3, -3.55))
    ancoraSolta((0, noDeque(0, 3.5)[1] - 0.05, 3.65), 0.4, 'SteelGrayDark', [(0, noDeque(0, 3.5)[1] + 0.06, 3.58), noDeque(0, 3.5, 0.085)])
    fecha('lancha', mapa, ((-0.5, 1.5, -0.3), (0.5, 1.5, -0.3), (0, 1.5, zb), (0, 1.9, -1.2)))
    fora = [((5.6, 2.6, 5.4), (0, 0.4, 0), 50), ((-5.2, 2.4, -6.0), (0, 0.4, -0.3), 50)]
    retratos('lancha', mapa, fora + [((-0.5, 1.5, -0.28), (-0.45, 1.05, 0.8), 80), ((0, 3.2, -4.4), (0, 0.4, 0), 60), ((4, -2.6, 3.6), (0, 0.1, 0), 62), ((0.3, 1.9, 0.1), (0, 0.4, -2.4), 75)] if mapa == 'ilha' else fora)


def colide():
    reset()
    colideCasco(casco, [-3.28, -2.64, -1.3, 0.2, 1.2, 2.2, 2.9, 3.4], chao, True, 0.12)
    yp = casco.topo(popaZ) + 0.027
    bloco('Piso0', (-1.05, yp - 0.3, -3.3), (1.05, yp, popaZ))
    bloco('Piso1', (-1.04, 0.2, -3.73), (-0.4, 0.29, -3.28)), bloco('Piso2', (0.4, 0.2, -3.73), (1.04, 0.29, -3.28))
    for i, (a, b) in enumerate(((0.92, 1.7), (1.7, 2.5), (2.5, 3.1), (3.1, 3.5))):
        convexo('Proa%d' % i, [(l * casco.meia(z, casco.topo(z), 0) * u, casco.topo(z) + h, z) for z in (a, b) for l in (-1, 1) for u, h in ((1, 0.03), (0.5, 0.1), (1, -0.1))])
    bloco('Movel0', (-1.0, 0.62, 0.52), (1.0, 1.06, 0.96))
    convexo('Movel1', [(x, y, z) for x in (-1, 1) for y, z in ((1.05, 0.9), (1.05, 0.82), (1.58, 0.62), (1.58, 0.55))])
    for i, x in enumerate((-0.5, 0.5)): bloco('Banco%d' % i, (x - 0.25, chao, -0.45), (x + 0.25, chao + 0.44, 0.05)), bloco('Encosto%d' % i, (x - 0.24, chao + 0.4, -0.53), (x + 0.24, chao + 0.95, -0.38))
    bloco('Banco2', (-1.0, chao, popaZ), (1.0, chao + 0.43, popaZ + 0.63)), bloco('Encosto2', (-1.0, chao, popaZ - 0.02), (1.0, chao + 0.78, popaZ + 0.14))
    export('BARCO/lancha_col')


if '-col' not in sys.argv:
    for m in mapas(): faz(m)
colide()
