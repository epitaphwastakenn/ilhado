from BARCO_kit import *

pinta = {
    'ilha': dict(fundo='HullRed', faixa='ClothWhite', casco='RoofBlue', alto='ClothYellow', dentro='PlasterMint', alca='ClothRed', marca='HullRed', piso=('PlankLight', 'WoodLight', 'PlankLight'), parede='PlasterCream', saia='AirlinerTeal', teto='ClothRed', porta='AirlinerTeal', porao=('PlankDark', 'WoodDark'), lata='ClothYellow', rede='AirlinerTeal', nome='DONA ENCRENCA', letra='ClothWhite', porto='SANTA LUZIA'),
    'tundra': dict(fundo='Black', faixa='ClothWhite', casco='HullRed', alto='DrillIron', dentro='SteelGrayDark', alca='MetalDark', marca='ClothWhite', piso=('PlankDark', 'WoodDark', 'DeadWood'), parede='WinterShade', saia='HullRed', teto='DrillIron', porta='HullRed', porao=('BarkLight', 'PlankDark'), lata='HullRed', rede='ClothNavy', nome='PINGUIM ILEGAL', letra='ClothWhite', porto='SEM PORTO'),
    'deserto': dict(fundo='Rust', faixa='MummyCloth', casco='PlasterMint', alto='DuneLight', dentro='PaleRock', alca='DeadWood', marca='SandstoneDark', piso=('DeadWood', 'PaleRock', 'DeadWood'), parede='MummyCloth', saia='Sandstone', teto='SandstoneDark', porta='PlasterSky', porao=('DeadWood', 'PlankDark'), lata='ClothKhaki', rede='HayDark', nome='SEDE DE PEIXE', letra='CharLeatherDark', porto='LONGE DO MAR'),
}
casco = Casco(-6.7, 7.2, [(0, 1.8), (0.15, 2.05), (0.4, 2.25), (0.62, 2.3), (0.78, 2.14), (0.9, 1.36), (1, 0.05)], [(0, 1.75), (0.3, 1.62), (0.6, 1.78), (0.8, 2.25), (1, 3.05)], [(0, -1.2), (0.3, -1.55), (0.65, -1.5), (0.85, -1.15), (0.95, -0.6), (1, 0.1)], None, 0.6, 1.7, 0.5, 0.11, 0.05, 2.6)
deque, fundoP, altoP = 0.95, -1.17, 0.85
ca, cb, cw, ct = 0.45, 2.75, 1.0, 3.12
pp = 3.35
pd = 1.52
boca, peZ = (-0.5, 0.5, -3.15, -0.8), -2.97
za, zb = -4.7, 0.2


def cantoX(z, w=0.33):
    return min(casco.meia(q, fundoP + 0.02, 0.12) for q in (z - 0.25, z + 0.25)) - w


def faz(mapa):
    c = pinta[mapa]
    rng = random.Random(21)
    reset()
    vidros, acesos, luzes = [], [], []

    def cor(j, i):
        if mapa == 'deserto' and j > 3 and (i * 7 + j * 5) % 11 == 0: return 'DeadWood'
        return c['fundo'] if j < 4 else c['faixa'] if j == 4 else c['alto'] if j >= 9 else c['casco']
    corpo = casco.casca(cor, 4, 6, 0.09, 0.016)
    corpo += casco.talhamar(c['alca'], 0.055, 0.1, 0.03, 0.22, lambda u: 0.14 if u < 0.6 else 0.09)
    beira = lambda t: (lambda b: b + (1 - b) * 2 / 3)(casco.vem(t, 0.14))
    corpo += casco.alca(0.14, 0.05, 0.09, c['alca'], 0, 1, 0.03)
    corpo += casco.verdugo(beira, 0.06, 0.07, c['alca'], 0, 0.97) + casco.verdugo(lambda t: 0.72 + 0.03 * t, 0.06, 0.09, c['alca'], 0, 0.96)
    topo = lambda z: casco.topo(z) + 0.0
    corpo += casco.forro(deque, topo, -6.58, pp, c['dentro'], 3, 20, 0.11)
    corpo += casco.forro(pd, topo, pp, 6.95, c['dentro'], 3, 12, 0.11)
    bic = [(z, casco.meia(z, casco.topo(z) - 0.01, 0.02)) for z in (6.3, 6.6, 6.85, 7.05, 7.15)]
    corpo.append(grade([[(-m, casco.topo(z) + 0.055, z), (m, casco.topo(z) + 0.055, z)] for z, m in bic], c['alca'], rumoP(0, 1, 0)))
    corpo.append(grade([[(-m, casco.topo(z) - 0.0, z), (m, casco.topo(z) - 0.0, z)] for z, m in bic], c['alca'], rumoP(0, -1, 0)))
    corpo.append(box((0, casco.topo(6.3) + 0.028, 6.3), (bic[0][1] * 2, 0.07, 0.05), c['alca'], 0.008))
    corpo += antepara(casco, -6.55, deque, casco.S(0) + 0.01, 0.05, lambda j: c['dentro'], (), 0.06, 0.3, 0.5)
    for lado in (-1, 1):
        for z in passos(-6.0, 2.9, 11) + [3.9, 4.6, 5.2]:
            y0 = deque if z < pp else pd
            m0, m1 = casco.meia(z, y0, 0.1), casco.meia(z, casco.topo(z) - 0.02, 0.1)
            corpo.append(beam((lado * m0, y0, z), (lado * m1, casco.topo(z) - 0.01, z), 0.07, 0.09, c['alca'], 0, (0, 0, 1)))
    furo = [boca]
    tons = lambda j: c['piso'][(j * 7 + j // 3) % 3]
    corpo.append(piso(deque, passos(-6.58, pp, 16), casco.largo(deque, 0.08), ripas(2.2, 0.16), tons, furo))
    corpo.append(piso(pd, [pp, 3.9, 4.4, 4.9, 5.4, 5.8, 6.15, 6.45, 6.7], casco.largo(pd, 0.09), ripas(2.1, 0.16), tons))
    corpo += antepara(casco, pp, deque, pd, 0.06, lambda j: c['dentro'], (), 0.07, 0.3, 0.32)
    corpo.append(box((0, pd - 0.01, pp - 0.015), (casco.meia(pp, pd, 0.12) * 2, 0.07, 0.09), c['alca'], 0.01))
    for lado in (-1, 1):
        md = casco.meia(pp, deque + 0.02, 0.13)
        corpo += [box((lado * (md + 1.06) / 2, deque + 0.145, pp - 0.24), (md - 1.06, 0.29, 0.42), c['piso'][1], 0.012, None, c['piso'][0])]
        for z in (-5.9, -1.9, 1.5):
            m = casco.meia(z, deque + 0.1, 0.0)
            corpo += [box((lado * (casco.meia(z, deque + 0.08, 0.11) - 0.0), deque + 0.07, z), (0.03, 0.1, 0.3), 'Black', 0.004)]
    bx0, bx1, bz0, bz1 = boca
    corpo += [box((x, deque + 0.055, (bz0 + bz1) / 2), (0.08, 0.17, bz1 - bz0 + 0.16), c['alca'], 0.012) for x in (bx0 - 0.04, bx1 + 0.04)] + [box((0, deque + 0.055, z), (bx1 - bx0, 0.17, 0.08), c['alca'], 0.012) for z in (bz0 - 0.04, bz1 + 0.04)]
    corpo += [box(((bx0 + bx1) / 2 + s * (bx1 - bx0 + 0.0) / 2 + s * 0.01, deque - 0.06, (bz0 + bz1) / 2), (0.03, 0.14, bz1 - bz0), c['porao'][0], 0) for s in (-1, 1)] + [box((0, deque - 0.06, z), (bx1 - bx0, 0.14, 0.03), c['porao'][0], 0) for z in (bz0 - 0.01, bz1 + 0.01)]
    for nome, s in (('TampaPoraoE', -1), ('TampaPoraoD', 1)):
        y = deque + 0.165
        folha = [box((s * (0.125 + q * 0.25), y, (bz0 + bz1) / 2), (0.244, 0.05, bz1 - bz0 + 0.12), c['piso'][q], 0.008) for q in (0, 1)]
        folha += [box((s * 0.29, y + 0.032, z), (0.56, 0.022, 0.1), c['alca'], 0.006) for z in (bz0 + 0.3, bz1 - 0.3)] + [box((s * 0.545, y + 0.02, z), (0.09, 0.03, 0.14), 'MetalDark', 0.006) for z in (bz0 + 0.3, bz1 - 0.3)]
        folha += [tube([(s * 0.1, y + 0.025, -1.99), (s * 0.1, y + 0.065, -1.97), (s * 0.1, y + 0.065, -1.83), (s * 0.1, y + 0.025, -1.81)], 0.011, 'MetalPlate', 6)]
        join(nome, folha, (s * 0.56, y - 0.01, (bz0 + bz1) / 2))

    dentro = []
    porao = lambda j: c['porao'][j % 2]
    dentro.append(piso(fundoP, passos(za, zb, 10), casco.largo(fundoP, 0.09), ripas(1.6, 0.17), lambda j: ('PlankLight', 'PlankDark')[j % 2]))
    dentro += casco.forro(fundoP, altoP, za, zb, porao, 9, 12, 0.11, (-1, 1))
    dentro.append(piso(altoP, passos(za, zb, 10), casco.largo(altoP, 0.09), ripas(2.2, 0.2), lambda j: c['porao'][0], furo, True))
    for z, l in ((za, 1), (zb, -1)): dentro += antepara(casco, z, fundoP, altoP, 0.06, porao, (), 0.09, 0.22, 0.24)
    for z in (-4.0, -3.25, -0.55):
        m = casco.meia(z, altoP - 0.05, 0.13)
        dentro.append(box((0, altoP - 0.055, z), (m * 2, 0.11, 0.12), c['porao'][1], 0.012))
    for z in (-4.35, -3.25, -2.0, -0.55):
        for lado in (-1, 1):
            pts = [(lado * (casco.meia(z, y, 0.11) - 0.035), y, z) for y in passos(fundoP, altoP, 6)]
            dentro.append(sharp(loft([[(x - 0.04, y, q - 0.05), (x + 0.04, y, q - 0.05), (x + 0.04, y, q + 0.05), (x - 0.04, y, q + 0.05)] for x, y, q in pts], c['porao'][1], None, True, (True, True), c['porao'][1]), 30))
    n = 10
    subida = (deque - fundoP) / n
    corre = (bz1 - peZ - 0.06) / n
    for k in range(1, n):
        y, z = deque - k * subida, bz1 - 0.03 - (k - 0.5) * corre
        dentro.append(box((0, y - 0.022, z), (0.9, 0.044, corre + 0.04), 'PlankLight', 0))
    for lado in (-1, 1):
        dentro.append(beam((lado * 0.465, deque - subida - 0.02, bz1 - 0.02), (lado * 0.465, fundoP + 0.05, peZ + corre * 0.75), 0.045, 0.24, c['porao'][1], 0.01, (1, 0, 0)))
        dentro.append(tube([(lado * 0.47, altoP - 0.03, bz1 - 0.25), (lado * 0.47, altoP - 0.24, bz1 - 0.38), (lado * 0.47, fundoP + 1.0, peZ + 0.42), (lado * 0.47, fundoP + 0.02, peZ + 0.42)], 0.02, 'MetalPlate', 7))
    gelo_ = lambda w, h, d: peixes(w, h, d, semente=rng.randint(1, 99))
    for s, z, g, y in ((1, -3.95, 3, 0), (1, -3.95, -3, 0.3), (-1, -3.9, -4, 0), (-1, -0.25, 2, 0), (-1, -0.25, -3, 0.3)):
        x = s * cantoX(z)
        dentro += caixote((x, fundoP + y, z), (0.62, 0.28, 0.42), c['lata'], 'PlankDark', gelo_ if y or x < 0 and z < -1 else None, g)
    for x, z in ((cantoX(-0.25, 0.31), -0.25),):
        dentro += [lathe((x, fundoP, z), [(0, 0), (0.25, 0), (0.29, 0.2), (0.3, 0.42), (0.29, 0.64), (0.25, 0.84), (0.22, 0.84), (0.22, 0.8), (0, 0.8)], ['WoodLight', 'MetalDark', 'WoodLight', 'WoodLight', 'MetalDark', 'WoodLight', 'WoodDark', 'WoodDark'], 16, (0, 1, 0), 24)]
    dentro += rolo((-cantoX(-3.3, 0.26), fundoP, -3.3), 0.22, 4, 0.024, 'Rope', 2)
    rede1 = [(0.0, 0.35, 0), (0.25, 0.1, 0), (0.6, -0.14, 0), (1.0, -0.2, 0), (1.4, -0.14, 0), (1.75, 0.1, 0), (2.0, 0.35, 0)]
    xr = casco.meia(-2.0, 0.0, 0.11) - 0.5
    for s in (-1,):
        aneis = []
        for u, h, _ in rede1:
            w = 0.05 if h > 0.3 else 0.3
            aneis.append([(s * (xr) + q * w, 0.05 + h + (0.12 if abs(q) > 0.9 else 0) + e, -3.0 + u) for q, e in ((-1, 0), (0, -0.03), (1, 0), (1, 0.02), (0, -0.01), (-1, 0.02))])
        dentro.append(sharp(loft(aneis, c['rede'], None, True, (True, True), c['rede']), 60))
        dentro += [tube([(s * xr, 0.4, -3.0), (s * xr, altoP - 0.1, -3.25)], 0.014, 'Rope', 5), tube([(s * xr, 0.4, -1.0), (s * xr, altoP - 0.1, -0.55)], 0.014, 'Rope', 5)]
    lam = (0.0, altoP - 0.11, -3.6)
    dentro += [tube([(0, altoP + 0.01, -3.6), (0, altoP - 0.12, -3.6)], 0.01, 'MetalDark', 5), lathe((0, altoP - 0.16, -3.6), [(0, 0.05), (0.05, 0.045), (0.12, 0.0), (0.11, -0.005), (0.04, 0.03), (0, 0.03)], 'MetalPlateDark', 12, (0, 1, 0))]
    acesos.append(lathe((0, altoP - 0.2, -3.6), [(0, -0.035), (0.035, -0.02), (0.04, 0.02), (0.02, 0.065), (0, 0.066)], 'Flash', 10, (0, 1, 0), 60))

    jan = (0.52, 0.86)
    y0, y1 = deque, ct - 0.06
    par = lambda j: c['parede']
    frenteZ, incl = cb, 0.16
    cabine = painel((-cw, y0, frenteZ), (cw, y0, frenteZ), (cw, y1, frenteZ + incl), (-cw, y1, frenteZ + incl), 0.06, c['parede'], 'PlankLight', ((0.06, 0.34, *jan), (0.37, 0.63, *jan), (0.66, 0.94, *jan)), vidros, c['porta'])
    comp = cb - ca
    for lado in (-1, 1):
        a, b = ((cw, y0, cb), (cw, y0, ca)) if lado > 0 else ((-cw, y0, ca), (-cw, y0, cb))
        ta_, tb_ = ((cw, y1, ca), (cw, y1, cb + incl)) if lado > 0 else ((-cw, y1, cb + incl), (-cw, y1, ca))
        fu = ((0.07, 0.42, *jan), (0.52, 0.9, *jan)) if lado > 0 else ((0.1, 0.48, *jan), (0.58, 0.93, *jan))
        cabine += painel(a, b, ta_, tb_, 0.06, c['parede'], 'PlankLight', fu, vidros, c['porta'])
    px0, px1, ph = 0.04, 0.9, 2.02
    u = lambda x: (cw - x) / (2 * cw)
    alto = y1 - y0
    cabine += painel((cw, y0, ca), (-cw, y0, ca), (-cw, y1, ca), (cw, y1, ca), 0.06, c['parede'], 'PlankLight', ((u(px1), u(px0), 0.0, ph / alto), (0.62, 0.92, *jan)), None, c['porta'])
    vidros.append(mesh('v', [(-cw + (1 - 0.92) * 2 * cw, y0 + alto * jan[0], ca + 0.03), (-cw + (1 - 0.62) * 2 * cw, y0 + alto * jan[0], ca + 0.03), (-cw + (1 - 0.62) * 2 * cw, y0 + alto * jan[1], ca + 0.03), (-cw + (1 - 0.92) * 2 * cw, y0 + alto * jan[1], ca + 0.03)], [(0, 1, 2, 3)], ['Glass'], lambda m: P(0, 0, 9)))
    for lado in (-1, 1):
        cabine += [box((lado * (cw + 0.008), y0 + 0.3, (ca + cb) / 2), (0.03, 0.6, comp + 0.03), c['saia'], 0.006), box((lado * (cw + 0.012), y0 + 0.62, (ca + cb) / 2), (0.05, 0.05, comp + 0.05), c['porta'], 0.01)]
        cabine += [beam((lado * cw, y0, cb), (lado * cw, y1, cb + incl), 0.08, 0.08, c['porta'], 0.012), box((lado * cw, (y0 + y1) / 2, ca + 0.02), (0.08, y1 - y0, 0.08), c['porta'], 0.012)]
    cabine += [box((0, y0 + 0.3, cb + 0.03), (cw * 2, 0.6, 0.05), c['saia'], 0.006), box((-0.48, y0 + 0.3, ca - 0.008), (1.0, 0.6, 0.03), c['saia'], 0.006), box((0, y0 + 0.62, cb + 0.055), (cw * 2 + 0.06, 0.05, 0.05), c['porta'], 0.01)]
    tz0, tz1, tw = ca - 0.42, cb + incl + 0.12, cw + 0.14
    teto = []
    for y, e in ((ct - 0.06, 0.02), (ct - 0.03, 0.0), (ct + 0.03, 0.0), (ct + 0.07, 0.06)): teto.append([(x, y, (tz0 + tz1) / 2 + z) for x, z in redondo((tw - e) * 2, tz1 - tz0 - e * 2, 0.22, 3)])
    teto.append([(x, ct + 0.11, (tz0 + tz1) / 2 + z) for x, z in redondo(tw * 1.2, (tz1 - tz0) * 0.65, 0.2, 3)])
    cabine.append(sharp(loft(teto, lambda i, j: c['alca'] if i < 2 else c['teto'], None, True, (True, True), 'PlasterCream'), 30))
    porta = painel((px1 - 0.01, y0 + 0.015, ca - 0.0), (px0 + 0.01, y0 + 0.015, ca), (px0 + 0.01, y0 + ph - 0.01, ca), (px1 - 0.01, y0 + ph - 0.01, ca), 0.045, c['porta'], c['porta'], ((0.25, 0.75, 0.56, 0.84),), None, c['parede'], 0.03)
    porta += [pane([(px1 - 0.23, y0 + ph * 0.56, ca + 0.022), (px0 + 0.23, y0 + ph * 0.56, ca + 0.022), (px0 + 0.23, y0 + ph * 0.845, ca + 0.022), (px1 - 0.23, y0 + ph * 0.845, ca + 0.022)], 'PlasterSky', True)]
    porta += [box(((px0 + px1) / 2, y0 + 0.55, ca - 0.008), (0.62, 0.75, 0.02), c['saia'], 0.008), box((px1 - 0.02, y0 + 0.3, ca - 0.01), (0.07, 0.12, 0.02), 'BrassDark', 0.004), box((px1 - 0.02, y0 + 1.7, ca - 0.01), (0.07, 0.12, 0.02), 'BrassDark', 0.004)]
    porta += [tube([(px0 + 0.07, y0 + 0.98, ca - 0.0), (px0 + 0.07, y0 + 0.98, ca - 0.05), (px0 + 0.17, y0 + 0.98, ca - 0.055)], 0.012, 'Brass', 7), tube([(px0 + 0.07, y0 + 0.98, ca + 0.04), (px0 + 0.07, y0 + 0.98, ca + 0.09), (px0 + 0.17, y0 + 0.98, ca + 0.095)], 0.012, 'Brass', 7)]
    join('PortaCabine', porta, (px1, y0, ca - 0.01))
    corpo += cabine

    con = [(cb - 0.06, y0), (cb - 0.42, y0), (cb - 0.42, y0 + 0.72), (cb - 0.5, y0 + 0.78), (cb - 0.48, y0 + 0.872), (cb - 0.225, y0 + 1.088), (cb - 0.0, y0 + 1.088)]
    dentro.append(sharp(loft([[(x, y, z) for z, y in con] for x in (-cw + 0.06, cw - 0.06)], lambda i, j: 'WoodDark' if j in (3, 4) else c['saia'] if j < 3 else 'WoodLight', None, True, (True, True), 'WoodLight'), 24))
    dentro += [box((x, y0 + 0.38, cb - 0.428), (0.46, 0.56, 0.02), 'WoodLight', 0.01) for x in (-0.64, 0.64)] + [drum((x, y0 + 0.5, cb - 0.445), 0.018, 0.03, 'Brass', (0, 0, 1), 8, 0.004) for x in (-0.45, 0.45)]
    nn = normalPainel
    pp0 = Vector((0, y0 + 0.98, cb - 0.3525))
    for x, r, nome in ((-0.5, 0.085, 'PonteiroV'), (0.5, 0.085, 'PonteiroG'), (-0.74, 0.055, None), (0.74, 0.055, None)):
        m = pp0 + Vector((x, 0, 0))
        dentro += [drum(tuple(m + nn * 0.008), r, 0.024, 'Brass', tuple(nn), 18, 0.005), drum(tuple(m + nn * 0.018), r * 0.86, 0.012, 'ClothWhite', tuple(nn), 18, 0.001)]
        up = subidaPainel
        q = m + nn * 0.0265
        ag = [beam(tuple(q - up * r * 0.15), tuple(q + up * r * 0.7), 0.009, 0.004, 'Red', 0), drum(tuple(q), 0.012, 0.008, 'Black', tuple(nn), 8, 0.001)]
        if nome: join(nome, ag, tuple(q))
        else: dentro += ag
        acesos.append(rosca(tuple(m + nn * 0.0245), r * 0.78, 0.004, 'TorchGlow', tuple(nn), None, 14, 4))
    bz = (0, y0 + 1.088, cb - 0.13)
    dentro += [lathe(bz, [(0, 0), (0.1, 0), (0.1, 0.03), (0.075, 0.05), (0.08, 0.1), (0.066, 0.104)], 'Brass', 14, (0, 1, 0))]
    bussola((0, y0 + 1.195, cb - 0.13), 0.066)
    eixo = (0, y0 + 1.0, cb - 0.74)
    roda = [rosca(eixo, 0.27, 0.021, 'WoodDark', (0, 0, 1), None, 24, 7), drum(eixo, 0.06, 0.07, 'Brass', (0, 0, 1), 14, 0.012), rosca(eixo, 0.2, 0.008, 'Brass', (0, 0, 1), None, 20, 5)]
    for k in range(8):
        a = k * math.tau / 8
        d = Vector((math.cos(a), math.sin(a), 0))
        roda.append(lathe(eixo, [(0, 0.04), (0.013, 0.045), (0.016, 0.14), (0.012, 0.25), (0.017, 0.29), (0.02, 0.33), (0.012, 0.38), (0, 0.385)], 'WoodLight', 7, tuple(d), 50))
    join('Volante', inclina(roda, eixo), eixo)
    dentro += [tube([(0, y0 + 1.0, cb - 0.76), (0, y0 + 1.0, cb - 0.38)], 0.026, 'BrassDark', 9), box((0, y0 + 0.84, cb - 0.46), (0.2, 0.34, 0.1), 'WoodDark', 0.014)]
    mx = (0.27, y0 + 1.1, cb - 0.2)
    dentro += [drum((0.27, y0 + 1.1, cb - 0.2), 0.05, 0.05, 'Brass', (1, 0, 0), 14, 0.008)]
    join('Manete', [tube([mx, (0.27, y0 + 1.24, cb - 0.23)], 0.011, 'Brass', 7), lathe((0.27, y0 + 1.23, cb - 0.23), [(0, 0), (0.02, 0.005), (0.024, 0.03), (0.016, 0.05), (0, 0.052)], 'Red', 9, (0, 1, 0), 50), drum(mx, 0.03, 0.07, 'BrassDark', (1, 0, 0), 10, 0.005)], mx)
    ba = (0, y0, 1.585)
    dentro += [lathe(ba, [(0, 0), (0.2, 0), (0.2, 0.025), (0.04, 0.05), (0.035, 0.62), (0.1, 0.64), (0, 0.64)], 'MetalDark', 14, (0, 1, 0)), rosca((0, y0 + 0.28, 1.585), 0.15, 0.012, 'MetalPlate', (0, 1, 0), None, 18, 6)] + [tube([(0, y0 + 0.28, 1.585), (math.cos(a) * 0.15, y0 + 0.28, 1.585 + math.sin(a) * 0.15)], 0.009, 'MetalPlate', 5) for a in (0.5, 2.6, 4.7)]
    dentro += [gomo([(0, y0 + 0.63, 1.585, 0.36, 0.34, 0.1), (0, y0 + 0.66, 1.585, 0.42, 0.4, 0.12), (0, y0 + 0.72, 1.585, 0.42, 0.4, 0.12), (0, y0 + 0.75, 1.585, 0.34, 0.32, 0.1)], lambda i, j: 'CharLeatherDark' if i == 1 else 'Leather'), tube([(-0.17, y0 + 0.7, 1.435), (-0.17, y0 + 0.95, 1.375), (0.17, y0 + 0.95, 1.375), (0.17, y0 + 0.7, 1.435)], 0.014, 'MetalPlate', 7), gomo([(0, y0 + 0.88, 1.37, 0.38, 0.05, 0.02), (0, y0 + 0.96, 1.365, 0.4, 0.06, 0.025), (0, y0 + 1.06, 1.355, 0.34, 0.04, 0.018)], 'Leather')]
    dentro += [box((-0.76, y0 + 0.2, 1.14), (0.36, 0.4, 1.1), 'WoodLight', 0.014), box((-0.575, y0 + 0.2, 1.14), (0.014, 0.28, 0.9), 'WoodDark', 0.006)] + almofada((-0.76, y0 + 0.445, 1.14), (0.36, 0.09, 1.08), c['alca'], c['letra'])
    dentro += [box((0.81, y0 + 1.02, 1.9), (0.26, 0.035, 0.68), 'WoodLight', 0.008), beam((0.94, y0 + 0.8, 1.64), (0.72, y0 + 1.0, 1.64), 0.03, 0.03, 'WoodDark', 0.004), beam((0.94, y0 + 0.8, 2.16), (0.72, y0 + 1.0, 2.16), 0.03, 0.03, 'WoodDark', 0.004)]
    dentro += [box((0.82, y0 + 1.042, 2.0), (0.22, 0.006, 0.42), 'Paper', 0.0), tube([(0.8, y0 + 1.055, 1.86), (0.86, y0 + 1.055, 2.12)], 0.008, 'HullRed', 5)] + [lathe((0.81, y0 + 1.038, 1.66), [(0, 0), (0.035, 0), (0.04, 0.09), (0.034, 0.09), (0.03, 0.012), (0, 0.012)], 'ClothWhite', 12, (0, 1, 0))]
    dentro += [box((-0.7, ct - 0.19, cb - 0.12), (0.34, 0.16, 0.2), 'DrillIron', 0.014), drum((-0.8, ct - 0.19, cb - 0.225), 0.045, 0.012, 'MetalPlate', (0, 0, 1), 12, 0.002), box((-0.64, ct - 0.165, cb - 0.224), (0.12, 0.04, 0.012), 'ToxicDark', 0.002), tube([(-0.56, ct - 0.25, cb - 0.2), (-0.52, ct - 0.42, cb - 0.24), (-0.48, ct - 0.28, cb - 0.2)], 0.007, 'Black', 5), box((-0.48, ct - 0.25, cb - 0.2), (0.05, 0.08, 0.04), 'Black', 0.01)]
    sino = (0.62, ct - 0.06, cb - 0.5)
    dentro += [tube([sino, (0.62, ct - 0.14, cb - 0.5)], 0.009, 'BrassDark', 6)]
    dentro += ([lathe((0.62, ct - 0.28, cb - 0.5), [(0, 0.02), (0.075, 0.0), (0.085, 0.0), (0.06, 0.05), (0.05, 0.11), (0.025, 0.145), (0, 0.15)], 'Brass', 14, (0, 1, 0), 50), drum((0.62, ct - 0.285, cb - 0.5), 0.016, 0.03, 'BrassDark', (0, 1, 0), 8, 0.005), corda([(0.62, ct - 0.29, cb - 0.5), (0.62, ct - 0.45, cb - 0.5)], 0.007, 'ClothWhite', 5)])
    dentro += [lathe((0, ct - 0.1, 1.5), [(0, 0.045), (0.09, 0.04), (0.09, 0.02), (0.07, 0.018)], 'Brass', 12, (0, 1, 0))]
    acesos.append(lathe((0, ct - 0.1, 1.5), [(0.07, 0.02), (0.05, -0.02), (0, -0.035)], 'Flash', 12, (0, 1, 0), 60))

    bauz = 0.15
    corpo += [box((-0.52, deque + 0.2, bauz), (0.86, 0.4, 0.42), c['lata'], 0.014)] + [box((-0.52 + q * 0.33, deque + 0.2, bauz), (0.05, 0.406, 0.428), 'MetalDark', 0.005) for q in (-1, 1)]
    join('TampaBau', [box((-0.52, deque + 0.43, bauz), (0.9, 0.06, 0.46), c['alca'], 0.014), box((-0.52, deque + 0.4, bauz - 0.225), (0.07, 0.08, 0.014), 'BrassDark', 0.003)], (-0.52, deque + 0.405, bauz + 0.21))
    for lado in (-1, 1):
        m = min(casco.meia(z, deque + 0.05, 0.12) for z in (-4.65, -3.15))
        x = lado * (m - 0.21)
        corpo += [box((x, deque + 0.19, -3.9), (0.42, 0.38, 1.5), c['saia'], 0.014), box((x - lado * 0.005, deque + 0.4, -3.9), (0.45, 0.045, 1.54), c['piso'][0], 0.01)] + [box((x - lado * 0.214, deque + 0.19, -3.9 + q * 0.37), (0.012, 0.26, 0.64), c['piso'][1], 0.006) for q in (-1, 1)]
    xa = min(casco.meia(z, deque + 0.05, 0.12) for z in (-4.65, -3.15)) - 0.21

    gz = -6.05
    for lado in (-1, 1):
        m = casco.meia(gz, 1.5, 0.16)
        corpo += [beam((lado * m, deque, gz), (lado * (m - 0.25), 3.9, gz + 0.1), 0.13, 0.13, c['lata'], 0.02), box((lado * m, deque + 0.03, gz), (0.28, 0.06, 0.28), 'MetalDark', 0.01)]
        corpo += [beam((lado * (m - 0.06), deque, gz + 1.0), (lado * (m - 0.2), 3.3, gz + 0.1), 0.09, 0.09, c['lata'], 0.014), box((lado * (m - 0.06), deque + 0.025, gz + 1.0), (0.2, 0.05, 0.2), 'MetalDark', 0.01)]
    mt = casco.meia(gz, 1.5, 0.16) - 0.25
    corpo += [box((0, 3.95, gz + 0.1), (mt * 2 + 0.3, 0.16, 0.16), c['lata'], 0.02)]
    for x in (-0.62, 0.62):
        corpo += [tube([(x, 3.88, gz + 0.1), (x, 3.78, gz + 0.1)], 0.016, 'MetalDark', 6), box((x - 0.045, 3.68, gz + 0.1), (0.016, 0.26, 0.16), 'MetalDark', 0.006), box((x + 0.045, 3.68, gz + 0.1), (0.016, 0.26, 0.16), 'MetalDark', 0.006), lathe((x, 3.66, gz + 0.1), [(0, -0.036), (0.1, -0.034), (0.07, 0), (0.1, 0.034), (0, 0.036)], 'MetalPlate', 14, (1, 0, 0))]
        corpo += [tube([(x, deque + 0.74, gz + 0.5), (x, 3.66, gz + 0.19), (x, 3.755, gz + 0.1), (x, 3.66, gz + 0.01), (x, 2.5, gz + 0.0)], 0.012, 'Rope', 5), lathe((x, 2.5, gz), [(0, 0.0), (0.05, -0.02), (0.07, -0.1), (0.05, -0.18), (0, -0.2)], 'ClothOrange', 10, (0, 1, 0), 60), tube([(x, 2.3, gz), (x, 2.24, gz), (x + 0.04, 2.2, gz), (x + 0.03, 2.15, gz), (x - 0.03, 2.16, gz)], 0.012, 'MetalPlate', 6)]
    gx = (0, deque + 0.5, gz + 0.62)
    guincho = [lathe(gx, [(0, -0.86), (0.33, -0.86), (0.33, -0.82), (0.1, -0.8), (0.1, 0.8), (0.33, 0.82), (0.33, 0.86), (0, 0.86)], ['MetalPlateDark', 'MetalPlate', 'MetalPlateDark', 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'MetalPlateDark'], 18, (1, 0, 0))]
    perfilR = [(0.1, -0.79)] + [(0.24 + 0.035 * math.sin(k * 1.9) + (0.02 if k % 2 else 0), -0.76 + k * 0.1267) for k in range(13)] + [(0.1, 0.79)]
    guincho += [lathe(gx, perfilR, [c['rede'] if k % 3 else 'Rope' for k in range(len(perfilR) - 1)], 14, (1, 0, 0), 20)]
    for k in range(9):
        a, x = k * 2.2, -0.65 + k * 0.162
        guincho.append(lathe((x, gx[1] + math.sin(a) * 0.28, gx[2] + math.cos(a) * 0.28), [(0, -0.06), (0.03, -0.05), (0.045, 0), (0.03, 0.05), (0, 0.06)], 'ClothOrange', 8, (1, 0, 0), 60))
    join('Guincho', guincho, gx)
    for s in (-1, 1): corpo += [plate([(s * 0.9 + 0.03, deque, gx[2] - 0.3), (s * 0.9 + 0.03, deque, gx[2] + 0.3), (s * 0.9 + 0.03, gx[1] + 0.09, gx[2] + 0.1), (s * 0.9 + 0.03, gx[1] + 0.09, gx[2] - 0.1)], (1, 0, 0), 0.06, c['saia'], 0.01), drum((s * 0.94, gx[1], gx[2]), 0.07, 0.08, 'Brass', (1, 0, 0), 12, 0.01)]
    corpo += [box((1.17, deque + 0.25, gx[2]), (0.36, 0.5, 0.46), 'MetalPlateDark', 0.03), box((1.17, deque + 0.52, gx[2]), (0.28, 0.06, 0.36), 'MetalDark', 0.012), tube([(1.28, deque + 0.52, gx[2] + 0.1), (1.28, deque + 0.8, gx[2] + 0.14)], 0.012, 'MetalPlate', 6), lathe((1.28, deque + 0.79, gx[2] + 0.14), [(0, 0), (0.025, 0.01), (0.025, 0.04), (0, 0.05)], 'Red', 8, (0, 1, 0), 60)]
    mz = 1.15
    corpo += [tube([(0, ct + 0.08, mz), (0, 5.9, mz)], 0.055, 'WoodLight', 10), drum((0, ct + 0.13, mz), 0.12, 0.06, 'MetalDark', (0, 1, 0), 12, 0.01), lathe((0, 5.9, mz), [(0, 0.1), (0.05, 0.08), (0.06, 0.0), (0, 0.0)], c['alca'], 10, (0, 1, 0), 50), box((0, 5.1, mz), (1.5, 0.06, 0.06), 'WoodLight', 0.012), box((0, 4.5, mz + 0.18), (0.34, 0.04, 0.36), 'MetalPlateDark', 0.008)]
    for s in (-1, 1): corpo += [tube([(s * 0.72, 5.1, mz), (0, 5.75, mz)], 0.008, 'MetalDark', 4)]
    join('Radar', [drum((0, 4.56, mz + 0.2), 0.05, 0.08, 'ClothWhite', (0, 1, 0), 10, 0.01), box((0, 4.64, mz + 0.2), (0.95, 0.09, 0.1), 'ClothWhite', 0.02), box((0, 4.64, mz + 0.252), (0.9, 0.05, 0.006), c['saia'], 0)], (0, 4.56, mz + 0.2))
    for s in (-1, 1):
        pe, pt = Vector((s * (casco.meia(0.1, 1.7, 0.1)), casco.topo(0.1) + 0.06, 0.1)), Vector((s * 1.5, 6.3, 0.75))
        corpo += [tube([tuple(pe), tuple(pe.lerp(pt, 0.5)), tuple(pt)], 0.042, 'WoodLight', 8), drum(tuple(pe), 0.1, 0.1, 'MetalDark', (0, 0, 1), 10, 0.01), tube([tuple(pt), (0, 5.85, mz)], 0.009, 'MetalDark', 4), tube([tuple(pe.lerp(pt, 0.58)), (s * 0.7, 5.1, mz)], 0.009, 'MetalDark', 4), drum(tuple(pt), 0.05, 0.05, c['alca'], tuple((pt - pe).normalized()), 8, 0.01)]
    corpo += [tube([(0, 5.85, mz), (0, 4.03, gz + 0.1)], 0.01, 'MetalDark', 4), tube([(0, 5.85, mz), (0, casco.S(1) + 0.18, 7.1)], 0.01, 'MetalDark', 4)]
    if mapa == 'ilha':
        for k in range(1, 12):
            p = Vector((0, 5.85, mz)).lerp(Vector((0, casco.S(1) + 0.18, 7.1)), k / 12.5)
            corpo.append(mesh('b', [(0.006, p.y, p.z - 0.13), (0.006, p.y - 0.06, p.z + 0.11), (0.01, p.y - 0.34, p.z), (-0.006, p.y, p.z - 0.13), (-0.006, p.y - 0.06, p.z + 0.11), (-0.01, p.y - 0.34, p.z)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], [('ClothRed', 'ClothYellow', 'AirlinerTeal', 'ClothWhite')[k % 4]] * 5))
    ch = (-0.62, ct + 0.05, 0.85)
    corpo += [lathe(ch, [(0, 0), (0.12, 0.0), (0.12, 0.05), (0.085, 0.07), (0.085, 0.62), (0.1, 0.63), (0.1, 0.68), (0.07, 0.68), (0.07, 0.4), (0, 0.4)], ['MetalDark', 'MetalDark', 'MetalDark', c['alca'], 'Black', 'Black', 'Black', 'Soot', 'Soot'], 12, (0, 1, 0))]
    fr = (0.0, ct + 0.12, cb + 0.25)
    corpo += [tube([(0.0, ct + 0.05, cb + 0.22), (0.0, ct + 0.2, cb + 0.22)], 0.025, 'MetalDark', 7), lathe((0, ct + 0.27, cb + 0.25), [(0, -0.13), (0.08, -0.12), (0.12, 0.0), (0.125, 0.09), (0.11, 0.095)], 'MetalPlate', 14, (0, 0, 1))]
    acesos.append(lathe((0, ct + 0.27, cb + 0.25), [(0.113, 0.085), (0.07, 0.1), (0, 0.105)], 'Flash', 14, (0, 0, 1), 60))
    for s, k in ((-1, 'NadirRed'), (1, 'ToxicLight')):
        corpo += [box((s * (tw - 0.1), ct + 0.09, 1.9), (0.14, 0.05, 0.3), 'DrillIron', 0.008), box((s * (tw - 0.16), ct + 0.17, 1.9), (0.02, 0.14, 0.3), 'DrillIron', 0.005)]
        acesos.append(lathe((s * (tw - 0.09), ct + 0.11, 1.9), [(0, 0), (0.045, 0.0), (0.05, 0.05), (0.04, 0.1), (0, 0.105)], k, 10, (0, 1, 0), 60))
    corpo += [tube([(0, 5.96, mz), (0, 6.08, mz)], 0.018, 'MetalDark', 6)]
    acesos.append(lathe((0, 6.07, mz), [(0, 0), (0.045, 0.005), (0.045, 0.08), (0, 0.09)], 'Flash', 10, (0, 1, 0), 60))
    corpo += [box((0, 3.84, gz + 0.22), (0.24, 0.1, 0.12), 'MetalDark', 0.012)]
    acesos.append(box((0, 3.815, gz + 0.285), (0.2, 0.07, 0.014), 'Flash', 0.004))
    corpo += apagadas(acesos)
    join('LuzAcesa', acesos)
    for s in (-1, 1): corpo += boia((s * (cw + 0.075), deque + 0.48, 0.95 if s > 0 else 2.2), (1, 0, 0), 'ClothOrange' if mapa != 'deserto' else 'PlasterPeach', 'ClothWhite', 0.27)
    zc = 4.35
    corpo += [box((0, pd + 0.16, zc), (0.5, 0.32, 0.4), 'MetalPlateDark', 0.03), lathe((0, pd + 0.34, zc), [(0, -0.44), (0.1, -0.42), (0.06, -0.3), (0.06, -0.24), (0.15, -0.22), (0.15, -0.16), (0.1, -0.14), (0.1, 0.14), (0.15, 0.16), (0.15, 0.22), (0.06, 0.24), (0.06, 0.3), (0.1, 0.42), (0, 0.44)], 'MetalPlate', 14, (1, 0, 0))]
    corpo += [tube([(0, pd + 0.43, zc + 0.06), (0, pd + 0.2, 5.4), (casco.meia(6.35, 2.8, 0) * 0.5, casco.topo(6.2) + 0.0, 6.1), (casco.meia(6.35, casco.topo(6.35) - 0.01, 0) - 0.28, casco.topo(6.35) + 0.07, 6.2)], 0.02, 'MetalDark', 6)]
    corpo += leva([deita(deita(o, (1, 0, 0), 84), (0, 1, 0), 15) for o in ancora((0, 0, 0), 0.8, 'MetalDark')], (-0.6, pd + 0.05, 4.9))
    corpo += rolo((0.7, pd, 4.85), 0.24, 4, 0.026, 'Rope', 2)
    for s in (-1, 1):
        corpo += [lathe((s * 0.45, pd, 5.75), [(0, 0), (0.1, 0), (0.1, 0.02), (0.06, 0.04), (0.06, 0.2), (0.085, 0.23), (0.07, 0.26), (0, 0.265)], 'MetalDark', 12, (0, 1, 0))]
        for z in (-6.2, -2.2, 3.0, 5.2):
            x = casco.meia(z, casco.topo(z) - 0.005, 0) - 0.04
            corpo += cunho((s * x, casco.topo(z) + 0.072, z), s * (-22 if z > 5 else 0), 1.5, 'MetalPlate')
        for z in ((-5.2, -2.9, -0.4, 2.1, 4.1)):
            m, y = casco.meia(z, casco.topo(z) - 0.01, 0), casco.topo(z)
            fora = casco.meia(z, 0.95, 0) + 0.14
            if z in (-2.9, 2.1, 4.1):
                corpo += pneu((s * (fora + 0.01), 0.72, z), (1, 0, 0), 0.27, 0.11)
                corpo += [tube([(s * (m - 0.16), y + 0.05, z), (s * (m + 0.05), y + 0.09, z), (s * (fora + 0.04), y - 0.25, z), (s * (fora + 0.01), 1.06, z)], 0.014, 'Rope', 5), tube([(s * (fora + 0.13), 0.86, z), (s * (fora + 0.06), 1.11, z), (s * (fora - 0.1), 0.95, z)], 0.014, 'Rope', 5)]
            else:
                corpo += defensa((s * (fora + 0.1), 1.05, z), 0.62, 0.15, 'ClothOrange' if mapa != 'tundra' else 'ClothWhite', c['alca'])
                corpo += [tube([(s * (m - 0.16), y + 0.05, z), (s * (m + 0.05), y + 0.09, z), (s * (fora + 0.1), y - 0.2, z), (s * (fora + 0.1), 1.0, z)], 0.012, 'Rope', 5)]
    corpo += batiza(casco, c['nome'], 3.75, lambda z: casco.topo(z) - 0.33, 0.27, c['marca'], 2.9, 0.022)
    zt = casco.z(0, 1.2) - 0.012
    corpo += letreiro(c['porto'], (0, 1.18, casco.z(0, 1.16) - 0.02), 0.2, c['letra'], -1, 2.2, 'z', lambda u_, v_: (u_, 1.18 + v_, casco.z(0, 1.18 + v_) - 0.012))
    for s in (-1, 1):
        ox = [(5.9, 2.05)]
        for oz, oy in ox:
            p = lambda a, r, k, l=s: (l * (casco.meia(oz + math.cos(a) * r, oy + math.sin(a) * r, 0) + k), oy + math.sin(a) * r, oz + math.cos(a) * r)
            for r, k, t in ((0.17, 0.02, 'ClothWhite'), (0.095, 0.026, 'AirlinerTeal' if mapa == 'ilha' else 'Black'), (0.05, 0.032, 'Black')):
                pts = [p(0, 0, k)] + [p(a, r, k) for a in passos(0, math.tau * 13 / 14, 13)]
                corpo.append(vira(pts, [(0, 1 + q, 1 + (q + 1) % 14) for q in range(14)], [t] * 14, rumoP(s, 0, 0)))
    zl = casco.z(0, -0.6)
    corpo += [tube([(0, -0.78, zl + 1.0), (0, -0.78, zl - 0.18)], 0.05, 'MetalPlateDark', 9), box((0, -1.3, zl + 0.1), (0.1, 0.12, 1.3), c['fundo'], 0.02), box((0, 0.42, casco.z(0, 0.4) - 0.1), (0.14, 0.14, 0.26), 'MetalDark', 0.02)]
    join('Helice', helice((0, -0.78, zl - 0.2), 0.42, 4, 'Brass'), (0, -0.78, zl - 0.2))
    lx = casco.z(0, 0.4) - 0.14
    join('Leme', [tube([(0, 0.55, lx), (0, -1.28, lx)], 0.045, 'MetalDark', 8), plate([(0.03, 0.15, lx + 0.06), (0.03, 0.15, lx - 0.42), (0.03, -0.3, lx - 0.66), (0.03, -1.2, lx - 0.66), (0.03, -1.27, lx + 0.06)], (1, 0, 0), 0.06, c['fundo'], 0.014)], (0, -0.4, lx))
    corpo += [box((0, -1.32, lx + 0.1), (0.1, 0.07, 0.5), c['fundo'], 0.014)]
    for s in (-1, 1):
        x = 1.15 * s
        zq = casco.z(0, 0.6)
        if s > 0: corpo += [tube([(x - 0.18, 1.78, zq + 0.3), (x - 0.18, 1.86, zq + 0.02), (x - 0.18, 1.7, casco.z(0, 1.6) - 0.1), (x - 0.18, -0.45, casco.z(0, 0.0) - 0.1)], 0.02, 'MetalPlate', 7), tube([(x + 0.18, 1.78, zq + 0.3), (x + 0.18, 1.86, zq + 0.02), (x + 0.18, 1.7, casco.z(0, 1.6) - 0.1), (x + 0.18, -0.45, casco.z(0, 0.0) - 0.1)], 0.02, 'MetalPlate', 7)] + [tube([(x - 0.18, y, lerp(casco.z(0, 0) - 0.1, casco.z(0, 1.6) - 0.1, max(0, (y + 0.45) / 2.15))), (x + 0.18, y, lerp(casco.z(0, 0) - 0.1, casco.z(0, 1.6) - 0.1, max(0, (y + 0.45) / 2.15)))], 0.018, 'MetalPlate', 6) for y in passos(-0.4, 1.5, 7)]
    if mapa == 'tundra':
        for s in (-1, 1):
            for t0, t1, q in ((0.12, 0.34, 11), (0.5, 0.66, 9), (0.72, 0.97, 16)): corpo += gelo([(s * (p[0] - 0.045), p[1] + 0.073, p[2]) for p in casco.trilho(t0, t1, 0, 7)], 0.22, rng, 0.08, q, lambda p, l=s: (l, 0, 0), 0.5)
            corpo += gelo([(s * (tw - 0.06), ct + 0.03, z) for z in passos(tz0 + 0.15, tz1 - 0.15, 6)], 0.22, rng, 0.08, 16, lambda p, l=s: (l, 0, 0), 0.38)
        corpo += gelo([(x, 4.03, gz + 0.1) for x in passos(-mt, mt, 9)], 0.18, rng, 0.07, 12, lambda p: (0, 0, 1), 0.3)
        corpo += monte((-0.3, ct + 0.09, 2.1), 0.7, 0.65, 0.16, rng) + monte((0.2, pd - 0.01, 5.05), 0.5, 0.42, 0.18, rng)
    if mapa == 'deserto':
        for s in (-1, 1):
            z = -4.75
            m = casco.meia(z, casco.topo(z) - 0.01, 0) - 0.05
            corpo += [tube([(s * m, casco.topo(z) + 0.06, z), (s * (m - 0.08), 3.32, z)], 0.03, 'DeadWood', 8), drum((s * m, casco.topo(z) + 0.085, z), 0.06, 0.04, 'MetalDark', (0, 1, 0), 10, 0.006)]
        corpo += [tube([(-1.95, 3.32, -4.75), (1.95, 3.32, -4.75)], 0.028, 'DeadWood', 8), tube([(-1.3, ct + 0.06, tz0 + 0.14), (-1.3, 3.34, tz0 + 0.1)], 0.02, 'DeadWood', 6), tube([(1.3, ct + 0.06, tz0 + 0.14), (1.3, 3.34, tz0 + 0.1)], 0.02, 'DeadWood', 6), tube([(-1.75, 3.35, tz0 + 0.1), (1.75, 3.35, tz0 + 0.1)], 0.026, 'DeadWood', 8)]
        corpo += toldo(-4.95, tz0 + 0.2, 1.95, 1.8, 3.47, 0.12, ('Sandstone', 'MummyCloth'), 0.17, 8, 12)
    boca_ = [(z, 1.25 * math.sin(math.pi * (0.5 + 0.5 * u ** 0.8)) + 0.05, -0.5 - 0.5 * u) for u, z in ((0, -8.0), (0.25, -9.2), (0.5, -10.4), (0.75, -11.6), (1, -12.8))]
    nv, rede = 10, []
    em = lambda q, a: (math.cos(a) * boca_[q][1], boca_[q][2] + math.sin(a) * boca_[q][1] * 0.55, boca_[q][0])
    for k in range(nv): rede.append(tube([em(q, k * math.tau / nv + (0.31 if q % 2 else 0)) for q in range(5)], 0.016, c['rede'], 3, False)), rede.append(tube([em(q, k * math.tau / nv - (0.31 if q % 2 else 0)) for q in range(5)], 0.016, c['rede'], 3, False))
    for q in range(5): rede.append(rosca((0, 0, 0), 1, 0.02, 'Rope' if q == 0 else c['rede'], (0, 0, 1), None, 12, 3)), [setattr(v, 'co', P(-v.co.x * boca_[q][1], v.co.z * boca_[q][1] * 0.55 + boca_[q][2], -v.co.y + boca_[q][0])) for v in rede[-1].data.vertices]
    for k in range(6):
        p = em(0, math.pi * (k + 0.5) / 6)
        rede.append(drum(p, 0.09, 0.16, 'ClothOrange', (1, 0, 0), 8, 0.02))
    for s in (-1, 1): rede.append(tube([(s * 0.62, 3.6, gz + 0.02), (s * 0.95, 1.2, -6.95), (s * 1.24, -0.45, -8.0)], 0.014, 'Rope', 4))
    join('Rede', rede, (0, 0, -6.8))
    xa_, ya_ = casco.meia(6.35, 2.0, 0) + 0.16, casco.topo(6.35)
    ancoraSolta((xa_, ya_ - 0.5, 6.35), 0.75, 'MetalDark', [(xa_ + 0.02, ya_ - 0.05, 6.35), (casco.meia(6.35, ya_ - 0.01, 0) + 0.02, ya_ + 0.1, 6.35), (casco.meia(6.35, ya_ - 0.01, 0) - 0.3, ya_ + 0.06, 6.2)], 72)
    for nome, lista in (('Interior', dentro), ('Corpo', corpo), ('Vidro', vidros)): join(nome, lista)
    contorno(casco, 0.0, 0.05)
    assento(0, (0, y0 + 0.75 + 0.115, 1.607), [(-0.14, y0 + 0.36, 1.77), (0.14, y0 + 0.36, 1.77)], (0.5, y0 + 0.1, 1.0), [naRoda(eixo, -0.26, 0.08), naRoda(eixo, 0.26, 0.08)])
    olha(0, 0)
    assento(1, (-0.74, y0 + 0.49 + 0.115, 1.14), [(-0.26, y0 + 0.09, 1.28), (-0.26, y0 + 0.09, 1.0)], (-0.2, y0 + 0.1, 0.9))
    olha(1, 90)
    for i, (s, z) in enumerate(((-1, -3.53), (-1, -4.27), (1, -3.53), (1, -4.27))): assento(2 + i, (s * xa, deque + 0.42 + 0.115, z), [(s * (xa - 0.5), deque + 0.09, z - s * 0.14), (s * (xa - 0.5), deque + 0.09, z + s * 0.14)], (s * (xa - 0.75), deque + 0.1, z)), olha(2 + i, -s * 90)
    for i, p in enumerate(((-1.3, deque, -1.8), (1.3, deque, -1.8), (0, deque, -3.9), (0.0, pd, 5.2))): point('Pe%d' % i, p)
    for i, p in enumerate(((0, 0, 5.2), (0, 0, -6.2), (-2.0, 0, 2.2), (2.0, 0, 2.2), (-1.9, 0, -3.6), (1.9, 0, -3.6))): point('Flutua%d' % i, p)
    point('Proa', (0, 0.3, 6.8)), point('Popa', (0, 0, -6.6)), point('Jato', (0, -0.78, zl - 0.5))
    for i, (s, z) in enumerate(((-1, 5.2), (1, 5.2), (-1, -6.2), (1, -6.2))): point('Amarra%d' % i, (s * (casco.meia(z, casco.topo(z) - 0.005, 0) - 0.04), casco.topo(z) + 0.16, z))
    point('Ancora', (casco.meia(6.35, 2.0, 0) + 0.16, casco.topo(6.35) - 0.05, 6.35)), point('Bau', (-0.52, deque + 0.42, bauz)), point('BauPorao', (cantoX(-3.95), fundoP + 0.35, -3.95)), point('Luz0', (0, 6.11, mz)), point('Luz1', (-tw + 0.09, ct + 0.16, 1.9)), point('Luz2', (tw - 0.09, ct + 0.16, 1.9)), point('Luz3', (0, 3.8, gz + 0.3)), point('LuzCabine', (0, ct - 0.14, 1.5)), point('LuzPorao', (0, altoP - 0.22, -3.6)), point('Farol', (0, ct + 0.27, cb + 0.38)), point('Fumaca', (-0.62, ct + 0.75, 0.85)), point('Tanque', (1.17, deque + 0.56, gx[2])), point('Entrada0', (1.15, 0.1, -7.1)), point('Porao', (0, fundoP, bz0 - 0.4))
    fecha('traineira', mapa, ((0, 2.6, 1.6), (0, 2.6, 0.8), (-0.6, 2.4, 1.8), (0, 0.5, -3.6), (0, 0.5, -4.3), (0, 0.5, -0.3), (0, 2.5, -4), (0.0, 3.2, 5)), ('Corpo', 'Interior'), casco)
    fora = [((10.5, 5.2, 10.5), (0, 1.3, 0), 50), ((-9.5, 5.5, -11.5), (0, 1.3, -0.5), 50)]
    if mapa == 'tundra': fora += [((4.5, 2.2, 10.5), (0, 1.4, 5), 50)]
    if mapa == 'ilha': fora += [((0, 2.62, 1.0), (0, 1.95, 2.6), 85), ((0.3, 2.6, 2.1), (-0.3, 1.7, 0.2), 95), ((0, 0.55, -4.4), (0, -0.25, -1.5), 90), ((0.2, 0.6, -0.5), (0, -0.3, -4.5), 90), ((0, 5.6, -7.6), (0, 0.9, -2.6), 75), ((7.5, -5, -7), (0, 0.2, 0), 60), ((1.5, 2.7, -1.6), (0, 1.2, 0.5), 85), ((-0.2, 3.6, 3.4), (0, 1.7, 6), 80)]
    if mapa == 'deserto': fora += [((0, 2.7, -0.1), (0, 1.3, -6), 90)]
    retratos('traineira', mapa, fora)


def colide():
    reset()
    zs = [-6.68, -5.6, za, -3.0, -1.4, zb, 1.8, pp, 4.4, 5.4, 6.3]
    for i, (a, b) in enumerate(zip(zs, zs[1:])):
        for nome, l in (('CascoE', -1), ('CascoD', 1)):
            oco = za <= a and b <= zb
            topoY = fundoP if oco else (deque if a < pp - 0.01 else pd) - 0.3
            if l > 0: continue
            pts = []
            for z in (a, b):
                for y in passos(casco.fundo, topoY, 4):
                    m = casco.meia(z, y, 0)
                    if m > 0: pts += [(m, y, z), (-m, y, z)]
                pts.append((0, min(casco.K(casco.acha(z, topoY)), topoY - 0.05), z))
            convexo('Casco%d' % i, pts)
        for nome, l in (('E', -1), ('D', 1)):
            ys = [(fundoP, -0.15), (-0.15, deque), (deque, None)] if za <= a and b <= zb else [(None, None)]
            for k, (y0, y1) in enumerate(ys):
                pts = []
                for z in (a, b):
                    base = (deque if a < pp - 0.01 else pd) - 0.05
                    for y in (base if y0 is None else y0, casco.topo(z) + 0.075 if y1 is None else y1):
                        m = casco.meia(z, min(y, casco.topo(z)), 0)
                        pts += [(l * m, y, z), (l * max(0, m - 0.11), y, z)]
                convexo('Borda%s%d_%d' % (nome, i, k), pts)
    bloco('Borda', (-1.9, deque, -6.72), (1.9, 1.82, -6.5))
    x0, x1, z0, z1 = boca
    w = lambda z: casco.meia(z, deque, 0.05)
    deck = lambda nome, a, b, c0=-1, c1=1: convexo(nome, [(s, y, z) for z in (a, b) for s in ((-w(z) if c0 == -1 else c0), (w(z) if c1 == 1 else c1)) for y in (altoP, deque)])
    deck('Piso0', -6.65, -4.7), deck('Piso1', -4.7, z0), deck('Piso2', z1, 1.2), deck('Piso3', 1.2, pp)
    convexo('Piso4', [(s, y, z) for z in (z0, z1) for s in (-w(z), x0) for y in (altoP, deque)])
    convexo('Piso5', [(s, y, z) for z in (z0, z1) for s in (x1, w(z)) for y in (altoP, deque)])
    for i, (a, b) in enumerate(((pp, 4.4), (4.4, 5.4), (5.4, 6.45))): convexo('Proa%d' % i, [(s * casco.meia(z, pd, 0.05), y, z) for z in (a, b) for s in (-1, 1) for y in (pd - 0.35, pd)])
    bloco('Parede0', (-1.9, deque, pp - 0.03), (1.9, pd, pp + 0.05))
    for s in (-1, 1): bloco('Degrau%s' % ('E' if s < 0 else 'D'), (s * 1.45 - 0.39, deque, pp - 0.45), (s * 1.45 + 0.39, deque + 0.29, pp))
    bloco('Parede1', (-1.9, fundoP, za - 0.04), (1.9, altoP, za + 0.03)), bloco('Parede2', (-1.9, fundoP, zb - 0.03), (1.9, altoP, zb + 0.04))
    convexo('Rampa', [(x, y, z) for x in (-0.48, 0.48) for y, z in ((deque - 0.02, z1 + 0.02), (deque - 0.14, z1 + 0.02), (fundoP, peZ + 0.06), (fundoP - 0.1, peZ + 0.14))])
    for i, (a, b) in enumerate((((x0 - 0.08, z0 - 0.08), (x0, z1 + 0.08)), ((x1, z0 - 0.08), (x1 + 0.08, z1 + 0.08)), ((x0, z0 - 0.08), (x1, z0)), ((x0, z1), (x1, z1 + 0.08)))): bloco('Braco%d' % i, (a[0], deque - 0.05, a[1]), (b[0], deque + 0.14, b[1]))
    bloco('TampaPoraoE', (-0.57, deque + 0.14, z0 - 0.06), (-0.003, deque + 0.19, z1 + 0.06)), bloco('TampaPoraoD', (0.003, deque + 0.14, z0 - 0.06), (0.57, deque + 0.19, z1 + 0.06))
    for s, n_ in ((-1, 'E'), (1, 'D')): convexo('Cabine' + n_, [(s * x, y, z) for x in (cw - 0.07, cw + 0.03) for y, z in ((deque, ca), (deque, cb), (ct, ca), (ct, cb + 0.16))])
    convexo('CabineFrente', [(s * cw, y, z + k) for s in (-1, 1) for k in (-0.06, 0.03) for y, z in ((deque, cb), (ct, cb + 0.16))])
    bloco('CabineTras0', (-cw, deque, ca - 0.02), (0.04, ct, ca + 0.06)), bloco('CabineTras1', (0.9, deque, ca - 0.02), (cw, ct, ca + 0.06)), bloco('CabineTras2', (0.04, deque + 2.02, ca - 0.02), (0.9, ct, ca + 0.06))
    bloco('Teto', (-cw - 0.14, ct - 0.06, ca - 0.42), (cw + 0.14, ct + 0.08, cb + 0.28))
    bloco('PortaCabine', (0.05, deque + 0.015, ca), (0.89, deque + 2.01, ca + 0.045))
    bloco('Movel0', (-cw, deque, cb - 0.48), (cw, deque + 1.03, cb)), bloco('Movel1', (-0.2, deque, 1.385), (0.2, deque + 0.75, 1.785)), bloco('Movel2', (-cw, deque, 0.59), (-0.58, deque + 0.49, 1.69)), bloco('Movel3', (0.68, deque + 0.85, 1.56), (cw, deque + 1.04, 2.24))
    bloco('Movel4', (-0.97, deque, -0.08), (-0.07, deque + 0.46, 0.38))
    xa = min(casco.meia(z, deque + 0.05, 0.12) for z in (-4.65, -3.15))
    bloco('Movel5', (-xa, deque, -4.67), (-xa + 0.44, deque + 0.42, -3.13)), bloco('Movel6', (xa - 0.44, deque, -4.67), (xa, deque + 0.42, -3.13))
    bloco('Movel7', (-0.97, deque, -5.75), (1.36, deque + 0.8, -5.1)), bloco('Movel8', (-0.3, pd, 4.1), (0.3, pd + 0.48, 4.6))
    for i, (x, z) in enumerate(((cantoX(-3.95), -3.95), (-cantoX(-3.9), -3.9), (-cantoX(-0.25), -0.25), (cantoX(-0.25), -0.25))): bloco('Movel%d' % (9 + i), (x - 0.31, fundoP, z - 0.24), (x + 0.31, fundoP + (0.3 if i == 1 else 0.6 if i < 3 else 0.84), z + 0.24))
    m = casco.meia(-6.05, 1.5, 0.16)
    for s, n_ in ((-1, 'E'), (1, 'D')): convexo('Portico' + n_, [(s * m + k, y, -6.05 + q) if y < 2 else (s * (m - 0.25) + k, y, -5.95 + q) for y in (deque, 3.9) for k in (-0.07, 0.07) for q in (-0.07, 0.07)])
    export('BARCO/traineira_col')


if '-col' not in sys.argv:
    for m in mapas(): faz(m)
colide()
