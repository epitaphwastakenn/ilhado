from BARCO_kit import *

pinta = {
    'ilha': dict(baixo='EyeWhite', casco='ClothYellow', alto='ClothYellow', topo='ClothPink', filete='AirlinerTeal', banco='DrillIron', vivo='ClothPink', tapete='AirlinerTeal', nome='XÔ, SIRI', letra='ClothNavy'),
    'tundra': dict(baixo='ClothBlack', casco='HullRed', alto='HullRed', topo='DrillIron', filete='ClothWhite', banco='CharLeatherDark', vivo='BorealFur', tapete='DrillIron', nome='PICOLÉ A JATO', letra='ClothWhite'),
    'deserto': dict(baixo='MummyCloth', casco='PlasterPeach', alto='PlasterPeach', topo='Sandstone', filete='Rust', banco='Leather', vivo='ClothKhaki', tapete='SandstoneDark', nome='CAMELO D\'ÁGUA', letra='CharLeatherDark'),
}
casco = Casco(-1.45, 1.55, [(0, 0.5), (0.3, 0.57), (0.55, 0.56), (0.78, 0.43), (0.93, 0.2), (1, 0.03)], [(0, 0.24), (0.5, 0.28), (0.8, 0.38), (1, 0.52)], [(0, -0.27), (0.5, -0.3), (0.78, -0.22), (0.92, -0.05), (1, 0.16)], ([(0, 0.86), (0.6, 0.84), (1, 0.75)], [(0, -0.03), (0.5, 0.0), (0.8, 0.14), (1, 0.38)]), 0.6, 0.5, 0.0, 0.04, 0.02, 2.2)
poco = 0.13
dorso = [(-1.45, 0.25, 0.3, 0.25, 0), (-1.3, 0.27, 0.3, 0.26, 0), (-1.16, 0.36, 0.27, 0.24, 0.3), (-1.04, 0.52, 0.23, 0.15, 1), (-0.8, 0.56, 0.2, poco, 1), (-0.3, 0.54, 0.19, poco, 1), (0.1, 0.53, 0.19, poco, 1), (0.3, 0.68, 0.23, poco, 1), (0.42, 0.8, 0.28, 0.16, 0.9), (0.6, 0.81, 0.33, 0.28, 0.2), (0.85, 0.72, 0.33, 0.36, 0), (1.1, 0.62, 0.25, 0.4, 0), (1.3, 0.55, 0.15, 0.44, 0), (1.45, 0.51, 0.06, 0.48, 0)]


def faz(mapa):
    c = pinta[mapa]
    rng = random.Random(5)
    reset()
    corpo = casco.casca(lambda j, i: c['baixo'] if j < 3 else c['casco'] if j < 5 else c['alto'], 3, 3, 0, 0)
    corpo += casco.talhamar('DrillIron', 0.016, 0.012, 0.6) + casco.verdugo(0.5, 0.03, 0.025, c['baixo'], 0, 0.94) + casco.verdugo(0.28, 0.02, 0.022, c['baixo'], 0, 0.8)
    corpo += casco.verdugo(0.95, 0.028, 0.045, 'Rubber', 0, 1)
    aneis = []
    for z, alto, w, yp, abre in dorso:
        t = casco.acha(z, casco.topo(z)) if z < 1.4 else casco.acha(1.45, 0.5)
        b, s = max(0.02, casco.meia(z, casco.topo(z) - 0.002, 0)), casco.topo(z)
        w = min(w, b * 0.8)
        fora = lerp(w + (b - w) * 0.5, b - 0.06, abre)
        meio = [(b - 0.002, s - 0.03), (b - 0.006, s + 0.03), (b - 0.045, s + 0.04), (fora, lerp(lerp(s + 0.04, max(alto - 0.05, s + 0.04), 0.3), yp, abre)), (w + 0.03, lerp(lerp(s + 0.04, max(alto - 0.05, s + 0.04), 0.6), yp, abre)), (w, lerp(alto - 0.04, alto - 0.14, abre)), (w * 0.8, alto - 0.02), (w * 0.4, alto), (0, alto + 0.005)]
        aneis.append([(-x, y, z) for x, y in meio] + [(x, y, z) for x, y in meio[::-1][1:]])

    def tinta(i, j):
        k = j if j < 8 else 15 - j
        if k < 2: return c['alto']
        if k == 3 and 3 <= i <= 7: return c['tapete']
        if k == 2 and 3 <= i <= 7: return c['alto']
        if i >= 7: return c['topo'] if k >= 5 else c['filete'] if k == 4 else c['alto']
        return c['alto'] if k < 5 else c['topo']
    capa = loft(aneis, tinta, lambda m: Vector((0, m.y, 0.0)))
    corpo += [sharp(capa, 38)]
    for i, lado in ((0, -1), (-1, 1)):
        a = aneis[i]
        meio = (sum(p[0] for p in a) / len(a), sum(p[1] for p in a) / len(a), a[0][2])
        corpo.append(vira(a + [meio], [(q, q + 1, len(a)) for q in range(len(a) - 1)], [c['alto']] * (len(a) - 1), rumoP(0, 0, lado)))
    corpo += [box((0, 0.262, -1.3), (0.72, 0.016, 0.24), c['tapete'], 0.006)] + [box((x, 0.272, -1.3), (0.018, 0.012, 0.22), 'DrillIron', 0.003) for x in (-0.28, -0.14, 0, 0.14, 0.28)]
    corpo += [box((l * 0.37, poco + 0.006, -0.35 + q * 0.2), (0.18, 0.014, 0.05), 'DrillIron', 0.003) for l in (-1, 1) for q in range(-2, 4)]

    def sela(z, w, h, y):
        return [(-w, y - h * 0.9, z), (-w * 1.04, y - h * 0.4, z), (-w * 0.8, y - h * 0.06, z), (-w * 0.35, y, z), (w * 0.35, y, z), (w * 0.8, y - h * 0.06, z), (w * 1.04, y - h * 0.4, z), (w, y - h * 0.9, z)]
    perfil = [(-1.06, 0.13, 0.12, 0.66), (-1.0, 0.17, 0.2, 0.735), (-0.85, 0.185, 0.22, 0.755), (-0.6, 0.18, 0.22, 0.735), (-0.42, 0.175, 0.24, 0.72), (-0.36, 0.17, 0.2, 0.67), (-0.2, 0.17, 0.19, 0.655), (0.05, 0.165, 0.19, 0.655), (0.2, 0.15, 0.2, 0.69), (0.3, 0.12, 0.16, 0.72)]
    corpo.append(sharp(loft([sela(*p) for p in perfil], lambda i, j: c['vivo'] if j in (0, 6) else c['vivo'] if i == 4 else c['banco'], None, True, (True, True), c['banco']), 45))
    corpo += [tube([(-0.14, 0.6, -1.06), (-0.15, 0.64, -1.16), (-0.1, 0.66, -1.2), (0.1, 0.66, -1.2), (0.15, 0.64, -1.16), (0.14, 0.6, -1.06)], 0.014, 'SteelGrayLight', 7)]
    frente = [(0.66, 0.3, 0.815), (0.85, 0.27, 0.745), (1.05, 0.21, 0.665), (1.2, 0.13, 0.61)]
    tampa = loft([[(-w, y - 0.07, z), (-w, y - 0.012, z), (-w * 0.6, y + 0.016, z), (w * 0.6, y + 0.016, z), (w, y - 0.012, z), (w, y - 0.07, z)] for z, w, y in frente], lambda i, j: c['filete'] if j in (1, 3) else c['alto'], None, True, (True, True), c['alto'])
    join('TampaBau', [sharp(tampa, 30), box((0, 0.63, 1.2), (0.07, 0.02, 0.03), 'DrillIron', 0.005)], (0, 0.8, 0.66))
    corpo += [tube([(0, 0.74, 0.5), (0, 0.9, 0.38)], 0.05, 'DrillIron', 9), gomo([(0, 0.76, 0.53, 0.5, 0.16, 0.06), (0, 0.84, 0.53, 0.42, 0.12, 0.05), (0, 0.9, 0.52, 0.26, 0.08, 0.035)], c['topo'])]
    eixo = (0, 0.92, 0.37)
    gui = [drum(eixo, 0.06, 0.07, 'DrillIron', (0, 0.8, -0.6), 12, 0.012), tube([(-0.36, 0.95, 0.24), (-0.22, 0.985, 0.31), (-0.1, 0.965, 0.36), (0.1, 0.965, 0.36), (0.22, 0.985, 0.31), (0.36, 0.95, 0.24)], 0.014, 'DrillIron', 8), gomo([(0, 0.935, 0.35, 0.16, 0.1, 0.03), (0, 0.985, 0.345, 0.17, 0.11, 0.03), (0, 1.0, 0.345, 0.12, 0.07, 0.025)], c['filete'])]
    for l in (-1, 1): gui += [tube([(l * 0.23, 0.983, 0.305), (l * 0.365, 0.949, 0.238)], 0.021, 'Rubber', 9), tube([(l * 0.21, 0.975, 0.34), (l * 0.25, 0.96, 0.35), (l * 0.35, 0.935, 0.295)], 0.007, 'SteelGrayLight', 5)]
    gui += [tube([(-0.2, 0.97, 0.3), (-0.21, 0.9, 0.24), (-0.2, 0.86, 0.26), (-0.19, 0.93, 0.31)], 0.007, 'Red', 5)]
    join('Guidao', gui, eixo)
    corpo += [drum((0, 0.885, 0.485), 0.07, 0.03, 'DrillIron', tuple(normalPainel), 16, 0.006), drum((0, 0.892, 0.478), 0.06, 0.024, 'Black', tuple(normalPainel), 16, 0.002)]
    n = normalPainel
    m = Vector((0, 0.892, 0.478)) + n * 0.0165
    join('PonteiroV', [beam(tuple(m), tuple(m + subidaPainel * 0.045), 0.007, 0.003, 'Red', 0), drum(tuple(m), 0.009, 0.006, 'Red', tuple(n), 8, 0.001)], tuple(m))
    acesos = [rosca(tuple(m - n * 0.003), 0.05, 0.003, 'Flash', tuple(n), None, 14, 4)]
    for l in (-1, 1):
        corpo += [tube([(l * 0.22, 0.85, 0.54), (l * 0.33, 0.93, 0.56)], 0.011, 'DrillIron', 6), gomo([(l * 0.37, 0.89, 0.56, 0.13, 0.05, 0.02), (l * 0.37, 0.93, 0.56, 0.15, 0.06, 0.025), (l * 0.37, 0.975, 0.56, 0.11, 0.045, 0.02)], c['topo']), box((l * 0.37, 0.932, 0.528), (0.12, 0.055, 0.006), 'PlasterSky', 0.002)]
        q = casco.ponto(0.84, 0.72)
        corpo += [box((l * 0.28, 0.44, 1.13), (0.05, 0.07, 0.14), 'DrillIron', 0.012, (0, l * -38, 0))]
        acesos += [box((l * 0.29, 0.445, 1.15), (0.045, 0.04, 0.12), 'Flash', 0.008, (0, l * -38, 0))]
        acesos += [box((l * 0.36, 0.17, -1.456), (0.12, 0.035, 0.012), 'Red', 0.003)]
    corpo += apagadas(acesos)
    join('LuzAcesa', acesos)
    corpo += [lathe((0, -0.06, -1.4), [(0, 0.1), (0.13, 0.1), (0.13, -0.06), (0.115, -0.07), (0.1, -0.06), (0.1, 0.06), (0, 0.06)], 'SteelGrayDark', 14, (0, 0, 1)), box((0, 0.07, -1.47), (0.3, 0.02, 0.1), 'DrillIron', 0.006)]
    join('Helice', helice((0, -0.06, -1.41), 0.088, 4, 'Brass'), (0, -0.06, -1.41))
    join('Bocal', [lathe((0, -0.06, -1.47), [(0.118, 0.03), (0.118, 0.0), (0.082, -0.15), (0.07, -0.15), (0.1, 0.0), (0.1, 0.03), (0.118, 0.03)], 'DrillIron', 14, (0, 0, 1))] + [drum((0, -0.06 + s * 0.118, -1.465), 0.02, 0.03, 'SteelGrayLight', (0, 1, 0), 8, 0.004) for s in (-1, 1)], (0, -0.06, -1.47))
    pr = casco.z(1, 0.34)
    corpo += [rosca((0, 0.36, pr + 0.035), 0.03, 0.008, 'SteelGrayLight', (1, 0, 0), None, 12, 5)]
    for l in (-1, 1): corpo += cunho((l * 0.44, 0.275, -1.34), 0, 0.5, 'SteelGrayLight')
    corpo += batiza(casco, c['nome'], -0.3, 0.115, 0.1, c['letra'], 1.15, 0.006)
    if mapa == 'ilha':
        for l in (-1, 1):
            p = lambda u, v, l=l: (l * (casco.meia(0.62 + u, 0.17 + v, 0) + 0.008), 0.17 + v, 0.62 + u)
            pts = [p(0, 0)] + [p(math.cos(a) * 0.065 * (1 if k % 2 else 0.45), math.sin(a) * 0.065 * (1 if k % 2 else 0.45)) for k, a in enumerate(passos(0, math.tau * 11 / 12, 11))]
            corpo.append(vira(pts, [(0, 1 + k, 1 + (k + 1) % 12) for k in range(12)], ['ClothOrange'] * 12, rumoP(l, 0, 0)))
    if mapa == 'tundra':
        for l in (-1, 1): corpo += gelo([(l * (casco.meia(z, casco.topo(z) - 0.002, 0) - 0.02), casco.topo(z) + 0.03, z) for z in passos(0.5, 1.35, 8)], 0.09, rng, 0.045, 12, lambda q, k=l: (k, 0, 0), 0.16)
        corpo += monte((0.0, 0.265, -1.32), 0.24, 0.1, 0.06, rng)
    if mapa == 'deserto':
        corpo += [tube([(0, 0.27, -1.24), (0, 0.9, -1.27), (0, 1.9, -1.2)], 0.018, 'DeadWood', 7), drum((0, 0.285, -1.24), 0.05, 0.03, 'DrillIron', (0, 1, 0), 10, 0.005)]
        aros = 8
        topo, R = (0, 1.98, -0.75), 0.85
        gomos, tras = [], []
        for k in range(aros):
            a, b = k * math.tau / aros, (k + 1) * math.tau / aros
            for lista, d in ((gomos, 0), (tras, -0.012)):
                beira = lambda g: (topo[0] + math.cos(g) * R, topo[1] - 0.24 + d, topo[2] + math.sin(g) * R)
                meio = lambda g: (topo[0] + math.cos(g) * R * 0.55, topo[1] - 0.07 + d, topo[2] + math.sin(g) * R * 0.55)
                lista.append(((topo[0], topo[1] + d, topo[2]), meio(a), meio(b), beira(a), beira(b)))
        for lista, s in ((gomos, 1), (tras, -1)):
            for k, (o, m1, m2, b1, b2) in enumerate(lista): corpo.append(vira([o, m1, m2, b1, b2], [(0, 1, 2), (1, 3, 4, 2)], [('Rust', 'MummyCloth')[k % 2]] * 2, rumoP(0, s, 0)))
        corpo += [tube([(0, 1.88, -1.2), (0, 1.94, -0.95), topo], 0.016, 'DeadWood', 7)] + [tube([topo, tuple(Vector(gomos[k][1]) + Vector((0, -0.016, 0))), tuple(Vector(gomos[k][3]) + Vector((0, -0.012, 0)))], 0.007, 'DeadWood', 5) for k in range(aros)]
    join('Corpo', corpo)
    contorno(casco, 0.02, 0.02)
    assento(0, (0, 0.655 + 0.115, -0.1), [(-0.36, poco + 0.1, 0.12), (0.36, poco + 0.1, 0.12)], (-1.1, 0.4, -0.1), [(-0.31, 0.975, 0.262), (0.31, 0.975, 0.262)])
    assento(1, (0, 0.74 + 0.115, -0.68), [(-0.36, poco + 0.1, -0.42), (0.36, poco + 0.1, -0.42)], (1.1, 0.4, -0.7), [(-0.17, 0.95, -0.28), (0.17, 0.95, -0.28)])
    for i, p in enumerate(((0, 0, 1.2), (0, 0, -1.4), (-0.48, 0, 0.5), (0.48, 0, 0.5), (-0.48, 0, -0.9), (0.48, 0, -0.9))): point('Flutua%d' % i, p)
    point('Proa', (0, 0.1, 1.5)), point('Popa', (0, 0, -1.5)), point('Jato', (0, -0.06, -1.64))
    for i, p in enumerate(((0, 0.36, pr + 0.06), (-0.44, 0.31, -1.34), (0.44, 0.31, -1.34))): point('Amarra%d' % i, p)
    point('Ancora', (0, 0.36, pr + 0.06)), point('Bau', (0, 0.75, 0.9)), point('Farol', (0, 0.46, 1.2)), point('Luz0', (0, 0.46, 1.2)), point('Tanque', (0.3, 0.45, 0.9)), point('Entrada0', (0, 0.26, -1.55))
    fecha('moto_agua', mapa, ((0, 1.5, -0.1), (0, 1.55, -0.7)))
    fora = [((2.6, 1.5, 2.6), (0, 0.45, 0), 48), ((-2.5, 1.5, -2.7), (0, 0.45, 0), 48)]
    retratos('moto_agua', mapa, fora + [((0, 1.5, -0.1), (0, 0.9, 0.6), 75), ((1.9, -1.4, -1.9), (0, 0.1, 0), 60)] if mapa == 'ilha' else fora)


def colide():
    reset()
    colideCasco(casco, [-1.43, -0.5, 0.4, 1.0, 1.4], 0.24, False)
    bloco('Movel0', (-0.19, 0.2, -1.06), (0.19, 0.655, 0.25))
    convexo('Movel1', [(l * x, y, z) for l in (-1, 1) for x, y, z in ((0.28, 0.2, 0.3), (0.24, 0.84, 0.4), (0.3, 0.8, 0.62), (0.3, 0.3, 0.8), (0.12, 0.6, 1.3), (0.06, 0.4, 1.42))])
    export('BARCO/moto_agua_col')


if '-col' not in sys.argv:
    for m in mapas(): faz(m)
colide()
