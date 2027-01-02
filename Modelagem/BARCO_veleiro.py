from BARCO_kit import *

pinta = {
    'ilha': dict(fundo='RoofBlue', faixa='ClothWhite', casco='ClothWhite', alto='ClothRed', alca='WoodLight', ripa=('PlankLight', 'LogLight'), cabine='EyeWhite', teto='ClothWhite', friso='ClothRed', mastro='WoodLight', vela=('ClothWhite', 'ClothOrange', 'ClothYellow'), jib=('ClothWhite', 'ClothOrange'), capa='ClothRed', colcha='AirlinerTeal', manta='ClothYellow', nome='VENTO EMPRESTADO', letra='ClothNavy', marca='ClothRed', dentro=('PlankLight', 'WoodLight')),
    'tundra': dict(fundo='Black', faixa='ClothWhite', casco='HullRed', alto='DrillIron', alca='PlankDark', ripa=('PlankDark', 'WoodDark'), cabine='WinterShade', teto='DrillIron', friso='HullRed', mastro='PlankDark', vela=('ClothRed', 'HullRed', 'TimberRedDark'), jib=('ClothRed', 'HullRed'), capa='ClothBlack', colcha='ClothRed', manta='BorealFur', nome='SOPRA QUE ESFRIA', letra='ClothWhite', marca='ClothWhite', dentro=('BarkLight', 'PlankDark')),
    'deserto': dict(fundo='Rust', faixa='MummyCloth', casco='PlasterSky', alto='DuneLight', alca='DeadWood', ripa=('DeadWood', 'PaleRock'), cabine='MummyCloth', teto='DuneLight', friso='Sandstone', mastro='DeadWood', vela=('MummyCloth', 'PaleRock', 'Canvas'), jib=('MummyCloth', 'PaleRock'), capa='ClothKhaki', colcha='SandstoneDark', manta='PlasterOchre', nome='AREIA NA CUECA', letra='CharLeatherDark', marca='SandstoneDark', dentro=('DeadWood', 'PlankDark')),
}
casco = Casco(-4.3, 4.5, [(0, 1.0), (0.2, 1.3), (0.45, 1.48), (0.65, 1.38), (0.82, 0.95), (0.93, 0.48), (1, 0.035)], [(0, 1.02), (0.4, 0.95), (0.7, 1.05), (1, 1.32)], [(0, -0.2), (0.25, -0.5), (0.5, -0.64), (0.75, -0.52), (0.9, -0.22), (1, 0.15)], None, 0.6, 1.1, 0.35, 0.07, 0.04, 2.6)
chao, pocoY, banco = -0.44, 0.24, 0.66
za, zb = -1.0, 3.55
cz0, cz1 = -1.0, 2.25
pz0, pz1, pw = -3.05, -1.0, 0.42
bw = 0.88
altoTras, altoFrente = 1.72, 1.56
porta = 0.41
mastro = 0.95


def faz(mapa):
    c = pinta[mapa]
    rng = random.Random(31)
    reset()
    vidros, acesos = [], []
    corpo = casco.casca(lambda j, i: 'DeadWood' if mapa == 'deserto' and j > 4 and (i * 5 + j * 7) % 13 == 0 else c['fundo'] if j < 4 else c['faixa'] if j == 4 else c['alto'] if j >= 9 else c['casco'], 4, 5, 0.07, 0.0)
    corpo += casco.talhamar(c['alca'], 0.03, 0.03, 0.75, 0.03)
    corpo += casco.verdugo(0.97, 0.035, 0.05, c['alca'], 0, 1)
    topoD = lambda z: casco.topo(z) + 0.012
    zs = sorted(set(passos(-4.24, 4.35, 17)) | {cz0, cz1, pz0, pz1})
    xs = ripas(1.5, 0.11)
    lc = lambda z: casco.meia(z, casco.topo(z) - 0.005, 0.01)
    corpo.append(piso(topoD, zs, lc, xs, lambda j: c['ripa'][j % 2], [(-0.8, 0.8, cz0, cz1 - 0.1), (-0.99, 0.99, pz0 - 0.75, pz1)]))
    corpo += casco.alca(0.06, 0.02, 0.07, c['alca'], 0, 1, 0.035)
    for s in (-1, 1):
        corpo += [box((s * 0.98, 1.06, (pz0 - 0.75 + pz1) / 2), (0.06, 0.3, pz1 - pz0 + 0.79), c['cabine'], 0.014, None, c['alca'])]
        corpo += [box((s * (pw + 0.02), (banco + pocoY) / 2 - 0.02, (pz0 - 0.75 + pz1) / 2), (0.04, banco - pocoY - 0.02, pz1 - pz0 + 0.75), c['cabine'], 0.006)]
        corpo += [box((s * (pw + 0.045 + q * 0.105), banco - 0.018, (pz0 - 0.75 + pz1) / 2), (0.097, 0.036, pz1 - pz0 + 0.74), c['ripa'][q % 2], 0.004) for q in range(5)]
        corpo += [box((s * 0.955, 0.8, (pz0 - 0.75 + pz1) / 2), (0.03, 0.34, pz1 - pz0 + 0.75), c['cabine'], 0)]
        corpo += [box((s * (pw - 0.004), 0.47, -1.6), (0.014, 0.24, 0.5), c['alca'], 0.005), drum((s * (pw - 0.014), 0.47, -1.6), 0.02, 0.02, 'Brass', (1, 0, 0), 8, 0.004)]
        corpo += almofada((s * (pw + 0.27), banco + 0.035, -1.75), (0.44, 0.075, 1.2), c['colcha'], c['manta'])
    corpo += [piso(pocoY, [pz0 - 0.75, pz0, pz1], pw + 0.01, ripas(pw + 0.01, 0.105), lambda j: c['ripa'][j % 2])]
    corpo += [box((0, 0.92, pz0 - 0.75), (1.96, 0.58, 0.05), c['cabine'], 0.008, None, c['alca']), box((0, 0.44, pz0 - 0.75), (pw * 2 + 0.08, 0.44, 0.05), c['cabine'], 0)]
    corpo += [box((0, 0.57, pz0 - 0.5), (0.82, 0.66, 0.44), c['cabine'], 0.014)] + [box((0, 0.915, pz0 - 0.5 + (q - 1.5) * 0.115), (0.86, 0.034, 0.107), c['ripa'][q % 2], 0.004) for q in range(4)] + almofada((0, 0.965, pz0 - 0.5), (0.6, 0.07, 0.4), c['colcha'], c['manta'])
    for s in (-1, 1): corpo += [drum((s * 0.3, pocoY + 0.006, pz0 - 0.2), 0.04, 0.01, 'MetalPlateDark', (0, 1, 0), 10, 0.002)]

    vp = (0, 1.16, -2.62)
    corpo += [gomo([(0, pocoY, -2.5, 0.24, 0.22, 0.05), (0, pocoY + 0.06, -2.5, 0.18, 0.17, 0.05), (0, 0.95, -2.48, 0.15, 0.14, 0.05), (0, 1.2, -2.48, 0.2, 0.18, 0.06), (0, 1.27, -2.48, 0.22, 0.2, 0.06)], c['cabine']), tube([(0, 1.16, -2.56), (0, 1.16, -2.64)], 0.025, 'BrassDark', 8), lathe((0, 1.27, -2.48), [(0, 0), (0.085, 0), (0.08, 0.03), (0.06, 0.045)], 'Brass', 14, (0, 1, 0))]
    bussola((0, 1.318, -2.48), 0.058)
    corpo += [tube([(-0.1, 1.05, -2.5), (-0.1, 1.36, -2.54), (0.1, 1.36, -2.54), (0.1, 1.05, -2.5)], 0.012, 'MetalPlate', 6)]
    volante = [rosca(vp, 0.3, 0.014, 'MetalPlate' if mapa != 'deserto' else 'DeadWood', (0, 0, 1), None, 26, 6), drum(vp, 0.035, 0.05, 'Brass', (0, 0, 1), 10, 0.008)] + [tube([vp, (math.cos(a) * 0.3, vp[1] + math.sin(a) * 0.3, vp[2])], 0.007, 'MetalPlate', 5) for a in passos(0, math.tau * 5 / 6, 5)] + [tube([(math.cos(a) * 0.3, vp[1] + math.sin(a) * 0.3, vp[2]) for a in passos(math.pi / 2 - 0.16, math.pi / 2 + 0.16, 4)], 0.021, 'Rope', 7)]
    join('Volante', inclina(volante, vp), vp)

    dentro = []
    mad = lambda j: c['dentro'][j % 2]
    dentro.append(piso(chao, passos(za + 0.0, zb, 12), casco.largo(chao, 0.05), ripas(1.0, 0.11), lambda j: ('WoodLight', 'PlankDark')[j % 2]))
    dentro += casco.forro(chao, lambda z: casco.topo(z) + 0.0, za, zb, lambda j: 'PlasterCream' if j > 3 else mad(j), 7, 14, 0.06)
    dentro.append(piso(lambda z: casco.topo(z) - 0.035, sorted(set(passos(za, zb, 10)) | {cz1 - 0.1}), casco.largo(lambda z: casco.topo(z) - 0.035, 0.05), ripas(1.5, 0.25), lambda j: 'PlasterCream', [(-0.8, 0.8, cz0, cz1 - 0.1)], True))
    dentro += antepara(casco, zb, chao, casco.topo(zb) - 0.03, 0.04, mad, (), 0.05, 0.22, 0.14)
    dentro += antepara(casco, za, chao, pocoY + 0.02, 0.05, mad, (), 0.05, 0.2, 0.14)
    dentro += antepara(casco, za, pocoY, casco.topo(za), 0.05, mad, ((-porta, porta, pocoY, casco.topo(za)),), 0.03, 0.2, 0.14, None, (-1, 1), False, lambda j: c['cabine'])

    def parede(z): return lerp(altoTras, altoFrente, (z - cz0) / (cz1 - cz0))
    wb, wt = bw, 0.76
    yb = lambda z: casco.topo(z) - 0.02
    fz = cz1 - 0.28
    lat = (0.12, 0.34, 0.3, 0.74), (0.4, 0.62, 0.3, 0.74), (0.68, 0.86, 0.34, 0.74)
    for s in (-1, 1):
        if s > 0: q = [(wb, yb(cz1), cz1), (wb, yb(cz0), cz0), (wt, altoTras, cz0), (wt, altoFrente, fz)]
        else: q = [(-wb, yb(cz0), cz0), (-wb, yb(cz1), cz1), (-wt, altoFrente, fz), (-wt, altoTras, cz0)]
        fu = lat if s < 0 else tuple((1 - b, 1 - a, v0, v1) for a, b, v0, v1 in lat)
        corpo += painel(*q, 0.05, c['cabine'], c['dentro'][0], fu, vidros, c['alca'], 0.028)
    corpo += painel((-wb, yb(cz1), cz1), (wb, yb(cz1), cz1), (wt, altoFrente, fz), (-wt, altoFrente, fz), 0.05, c['cabine'], c['dentro'][0], ((0.14, 0.43, 0.34, 0.74), (0.57, 0.86, 0.34, 0.74)), vidros, c['alca'], 0.028)
    pj = porta + 0.03
    corpo += painel((wb, yb(cz0), cz0), (pj, yb(cz0), cz0), (pj, altoTras, cz0), (wt, altoTras, cz0), 0.05, c['cabine'], c['dentro'][0]) + painel((-pj, yb(cz0), cz0), (-wb, yb(cz0), cz0), (-wt, altoTras, cz0), (-pj, altoTras, cz0), 0.05, c['cabine'], c['dentro'][0])
    for s in (-1, 1): corpo += [box((s * (porta + 0.03), (pocoY + altoTras) / 2, cz0 - 0.015), (0.06, altoTras - pocoY, 0.09), c['alca'], 0.008)]
    corpo += [box((0, pocoY + 0.015, cz0), (porta * 2, 0.05, 0.1), c['alca'], 0.008)]
    gz1 = -0.12
    def tetoY(x, z): return parede(min(z, fz)) + 0.05 * (1 - (x / 0.82) ** 2) + 0.03
    tzs = [cz0 - 0.07, cz0 + 0.1, gz1, 0.5, mastro, 1.5, fz + 0.05]
    txs = [-0.82, -0.79, -0.6, -porta, 0, porta, 0.6, 0.79, 0.82]
    buraco = lambda i, j: tzs[i] < gz1 - 0.01 and 3 <= j <= 4
    for d, rumo, tinta in ((0.0, 1, None), (-0.05, -1, 'PlasterCream')):
        verts = [(x, tetoY(x, z) + d - (0.02 if abs(x) > 0.81 and d == 0 else 0), z) for z in tzs for x in txs]
        faces, tons = [], []
        for i in range(len(tzs) - 1):
            for j in range(len(txs) - 1):
                if buraco(i, j): continue
                faces.append((i * 9 + j, i * 9 + j + 1, i * 9 + j + 10, i * 9 + j + 9)), tons.append(tinta or (c['friso'] if j in (0, 7) else c['teto']))
        corpo.append(vira(verts, faces, tons, rumoP(0, rumo, 0)))
    for s in (-1, 1):
        corpo.append(loft([[(s * 0.82, tetoY(0.82, z) - 0.06, z), (s * 0.82, tetoY(0.82, z) - 0.015, z), (s * 0.835, tetoY(0.82, z) - 0.03, z)] for z in tzs], c['friso'], None, True, (True, True), c['friso']))
        corpo += [tube([(s * 0.58, tetoY(0.58, 0.1) + 0.0, 0.1), (s * 0.58, tetoY(0.58, 0.2) + 0.06, 0.16), (s * 0.58, tetoY(0.58, 1.3) + 0.06, 1.34), (s * 0.58, tetoY(0.58, 1.4), 1.4)], 0.015, c['alca'], 7)]
        corpo += [box((s * (porta + 0.03), altoTras + 0.075, (cz0 + gz1) / 2 + 0.38), (0.045, 0.06, gz1 - cz0 + 0.8), c['alca'], 0.008)]
    for z, lado in ((tzs[0], -1), (tzs[-1], 1)):
        linha = [(x, tetoY(x, z), z) for x in txs]
        for a, b in zip(linha, linha[1:]):
            if lado < 0 and abs(a[0] + b[0]) < 0.9 and abs(a[0]) <= porta and abs(b[0]) <= porta: continue
            corpo.append(beam((a[0], a[1] - 0.028, a[2]), (b[0], b[1] - 0.028, b[2]), 0.03, 0.06, c['friso'], 0, (0, 0, 1)))
    for z, h in ((fz - 0.03, altoFrente), (cz0 + 0.03, altoTras)):
        for a, b in zip(txs, txs[1:]):
            if z < 0 and abs(a + b) / 2 < porta: continue
            corpo.append(box(((a + b) / 2, h + 0.012, z), (b - a, 0.07, 0.05), c['dentro'][0], 0))
    corpo += [box((0, altoTras + 0.055, gz1), (porta * 2 + 0.06, 0.1, 0.05), c['alca'], 0.008)]
    gaiuta = ([grade([[(x, altoTras + 0.125 + 0.03 * (1 - (x / 0.44) ** 2), z) for x in passos(-0.44, 0.44, 4)] for z in (cz0 - 0.06, gz1 + 0.02)], c['friso'], rumoP(0, 1, 0)), grade([[(x, altoTras + 0.1 + 0.03 * (1 - (x / 0.44) ** 2), z) for x in passos(-0.44, 0.44, 4)] for z in (cz0 - 0.06, gz1 + 0.02)], 'PlasterCream', rumoP(0, -1, 0))] + [box((s * 0.44, altoTras + 0.11, (cz0 + gz1) / 2 - 0.02), (0.03, 0.045, gz1 - cz0 + 0.08), c['alca'], 0.006) for s in (-1, 1)] + [box((0, altoTras + 0.126, z), (0.88, 0.055, 0.03), c['alca'], 0.006) for z in (cz0 - 0.06, gz1 + 0.02)])
    corpo += leva(gaiuta, (0, -0.035, 0.87))
    pa = painel((porta - 0.005, pocoY + 0.045, cz0 - 0.03), (-porta + 0.005, pocoY + 0.045, cz0 - 0.03), (-porta + 0.005, altoTras + 0.07, cz0 - 0.03), (porta - 0.005, altoTras + 0.07, cz0 - 0.03), 0.035, c['alca'], c['alca'], ((0.25, 0.75, 0.6, 0.86),), None, c['friso'], 0.025)
    hy = altoTras + 0.07 - pocoY - 0.045
    pa += [pane([(0.2, pocoY + 0.045 + hy * 0.6, cz0 - 0.012), (-0.2, pocoY + 0.045 + hy * 0.6, cz0 - 0.012), (-0.2, pocoY + 0.045 + hy * 0.86, cz0 - 0.012), (0.2, pocoY + 0.045 + hy * 0.86, cz0 - 0.012)], 'PlasterSky', True)]
    pa += [box((0, pocoY + 0.2 + q * 0.1, cz0 - 0.036), (0.56, 0.06, 0.016), c['ripa'][0], 0.004) for q in range(6)] + [tube([(-0.34, 1.0, cz0 - 0.03), (-0.34, 1.0, cz0 - 0.08), (-0.25, 1.0, cz0 - 0.085)], 0.011, 'Brass', 7), tube([(-0.34, 1.0, cz0 + 0.0), (-0.34, 1.0, cz0 + 0.05), (-0.25, 1.0, cz0 + 0.055)], 0.011, 'Brass', 7)]
    join('PortaCabine', pa, (porta, pocoY, cz0 - 0.03))

    nd = 3
    sobe, corre = (pocoY - chao) / (nd + 1), 0.2
    for k in range(1, nd + 1):
        y, z = pocoY - k * sobe + 0.0, cz0 + 0.03 + (k - 0.5) * corre
        dentro += [box((0, (y + chao) / 2, z), (0.72, y - chao, corre), 'WoodDark', 0.006), box((0, y - 0.0, z + 0.01), (0.76, 0.03, corre + 0.03), 'PlankLight', 0.006)]
    wa = 0.44
    def movel(s, z0, z1, y, frente, tampo, prof=None):
        r = []
        m = lambda z, q: casco.meia(z, q, 0.065)
        zq = passos(z0, z1, 4)
        r.append(grade([[(s * wa, q, z) for q in (chao, y)] for z in zq], frente, rumoP(-s, 0, 0)))
        r.append(grade([[(s * wa, y, z), (s * max(wa, m(z, y)), y, z)] for z in zq], tampo, rumoP(0, 1, 0)))
        for z, l in ((z0, -1), (z1, 1)): r.append(vira([(s * wa, chao, z), (s * wa, y, z), (s * max(wa + 0.01, m(z, y)), y, z), (s * max(wa + 0.01, m(z, lerp(chao, y, 0.5))), lerp(chao, y, 0.5), z), (s * max(wa + 0.005, m(z, chao)), chao, z)], [(0, 1, 2, 3, 4)], [frente], rumoP(0, 0, l)))
        r.append(box((s * (wa - 0.003), y - 0.02, (z0 + z1) / 2), (0.03, 0.05, z1 - z0 + 0.02), tampo, 0.008))
        return r
    cozy = 0.45
    dentro += movel(-1, -0.34, 0.95, cozy, c['dentro'][1], 'PlankLight')
    for z in (-0.02, 0.32, 0.66): dentro += [box((-wa + 0.008, 0.0, z), (0.014, 0.6, 0.3), c['dentro'][0], 0.006), drum((-wa + 0.022, 0.12, z + 0.1), 0.014, 0.024, 'Brass', (1, 0, 0), 8, 0.003)]
    fx, fz_ = -0.76, 0.06
    dentro += [box((fx, cozy + 0.05, fz_), (0.44, 0.1, 0.5), 'MetalPlate', 0.016), box((fx, cozy + 0.104, fz_), (0.38, 0.012, 0.44), 'DrillIron', 0.003)]
    for q, z in enumerate((-0.07, 0.19)):
        dentro += [rosca((fx, cozy + 0.118, z), 0.065, 0.008, 'MetalDark', (0, 1, 0), None, 14, 5)] + [beam((fx - 0.1 * math.cos(a), cozy + 0.13, z - 0.1 * math.sin(a)), (fx + 0.1 * math.cos(a), cozy + 0.13, z + 0.1 * math.sin(a)), 0.012, 0.012, 'MetalDark', 0) for a in (0.4, 0.4 + math.pi / 2)]
        dentro += [drum((fx + 0.226, cozy + 0.05, z), 0.022, 0.02, 'Black', (1, 0, 0), 10, 0.004)]
        acesos.append(lathe((fx, cozy + 0.112, z), [(0, 0), (0.045, 0.0), (0.05, 0.012), (0, 0.014)], 'TorchGlow', 12, (0, 1, 0), 60))
    dentro += [lathe((fx, cozy + 0.137, 0.19), [(0, 0), (0.1, 0), (0.115, 0.03), (0.11, 0.09), (0.05, 0.12), (0, 0.125)], 'ClothRed', 14, (0, 1, 0), 50), lathe((fx, cozy + 0.26, 0.19), [(0, 0), (0.016, 0.0), (0.018, 0.025), (0, 0.03)], 'Black', 8, (0, 1, 0), 60), tube([(fx + 0.1, cozy + 0.19, 0.19), (fx + 0.16, cozy + 0.24, 0.19), (fx + 0.19, cozy + 0.255, 0.19)], 0.015, 'ClothRed', 7), tube([(fx, cozy + 0.24, 0.1), (fx, cozy + 0.33, 0.12), (fx, cozy + 0.33, 0.26), (fx, cozy + 0.24, 0.28)], 0.008, 'Black', 5)]
    dentro += [gomo([(-0.76, cozy + 0.002, 0.68, 0.42, 0.34, 0.06), (-0.76, cozy + 0.02, 0.68, 0.42, 0.34, 0.06)], 'MetalPlate'), gomo([(-0.76, cozy + 0.021, 0.68, 0.34, 0.26, 0.05), (-0.76, cozy + 0.023, 0.68, 0.33, 0.25, 0.05)], 'MetalDark'), tube([(-0.98, cozy + 0.02, 0.68), (-0.98, cozy + 0.24, 0.68), (-0.9, cozy + 0.28, 0.68), (-0.84, cozy + 0.24, 0.68)], 0.011, 'Brass', 7)]
    dentro += movel(1, -0.34, 1.25, -0.02, c['dentro'][1], 'WoodLight')
    m1 = min(casco.meia(z, 0.06, 0.08) for z in (-0.3, 1.2))
    dentro += almofada(((wa + m1) / 2, 0.035, 0.45), (m1 - wa - 0.01, 0.1, 1.54), c['colcha'], c['manta'])
    for z in (-0.02, 0.45, 0.92):
        b0, b1 = casco.meia(z, 0.12, 0.13), casco.meia(z, 0.5, 0.13)
        dentro.append(sharp(loft([[(x0 + dx, y, z + dz) for dx, dz in ((-e, -0.21), (0.05, -0.215), (0.05, 0.215), (-e, 0.21))] for x0, y, e in ((b0, 0.09, 0.03), (lerp(b0, b1, 0.3), 0.2, 0.07), (lerp(b0, b1, 0.8), 0.42, 0.07), (b1, 0.5, 0.02))], c['manta'], None, True, (True, True), c['manta']), 45))
    cam0, cam1, cy = 1.42, zb - 0.03, 0.08
    zq = passos(cam0, cam1, 6)
    dentro.append(grade([[(-casco.meia(z, cy, 0.065), cy, z), (casco.meia(z, cy, 0.065), cy, z)] for z in zq], 'PlankLight', rumoP(0, 1, 0)))
    dentro += antepara(casco, cam0, chao, cy, 0.035, lambda j: mad(j), (), 0.06, 0.2, 0.15)
    def lenc(y0, y1, z0, z1, folga, cor, n=5):
        zz = passos(z0, z1, n)
        g = lambda z, y, f: max(0.02, casco.meia(z, cy, 0.075) - f)
        aneis = [[(-g(z, 0, folga), y0, z), (-g(z, 0, folga) + 0.01, y1 - 0.025, z), (-g(z, 0, folga + 0.05), y1, z), (g(z, 0, folga + 0.05), y1, z), (g(z, 0, folga) - 0.01, y1 - 0.025, z), (g(z, 0, folga), y0, z)] for z in zz]
        return [sharp(loft(aneis, cor, None, True, (True, True), cor), 40)]
    dentro += lenc(cy, cy + 0.13, cam0 + 0.02, cam1 - 0.02, 0.02, 'ClothWhite', 7) + lenc(cy + 0.05, cy + 0.155, cam0 + 0.005, cam0 + 1.1, 0.0, c['colcha']) + lenc(cy + 0.06, cy + 0.168, cam0 + 0.88, cam0 + 1.14, -0.0, c['manta'], 2)
    for x in (-0.21, 0.21): dentro += [gomo([(x, cy + 0.12, 2.55, 0.34, 0.26, 0.08), (x, cy + 0.17, 2.55, 0.4, 0.32, 0.1), (x, cy + 0.23, 2.56, 0.3, 0.2, 0.08)], 'EyeWhite', 3, 60)]
    for s in (-1, 1):
        pr = lambda z, e: s * (casco.meia(z, 0.6, 0.06) - e)
        dentro += [plate([(pr(2.05, 0), 0.63, 2.05), (pr(2.75, 0), 0.63, 2.75), (pr(2.75, 0.15), 0.63, 2.75), (pr(2.05, 0.15), 0.63, 2.05)], (0, 1, 0), 0.025, 'WoodLight', 0), beam((pr(2.05, 0.145), 0.655, 2.05), (pr(2.75, 0.145), 0.655, 2.75), 0.02, 0.06, 'WoodDark', 0)]
        for k in range(5): dentro.append(box((pr(2.15 + k * 0.05, 0.075), 0.72, 2.15 + k * 0.05), (0.11, 0.17 + 0.015 * (k % 3), 0.04), ('ClothRed', 'AirlinerTeal', 'ClothYellow', 'ClothNavy', 'ClothGreen')[(k + (s > 0) * 2) % 5], 0))
    lam = (0, tetoY(0, 0.45) - 0.05, 0.45)
    dentro += [tube([lam, (0, lam[1] - 0.05, 0.45)], 0.007, 'BrassDark', 5), lathe((0, lam[1] - 0.05, 0.45), [(0, 0.005), (0.03, 0.0), (0.075, -0.05), (0.07, -0.055), (0.02, -0.02), (0, -0.02)], 'Brass', 12, (0, 1, 0))]
    acesos.append(lathe((0, lam[1] - 0.115, 0.45), [(0, 0), (0.028, 0.01), (0.032, 0.04), (0.015, 0.07), (0, 0.07)], 'TorchGlow', 9, (0, 1, 0), 60))
    dentro += [drum((-casco.meia(0.95, 0.72, 0.075), 0.74, 1.1), 0.07, 0.03, 'Brass', (1, 0, 0), 16, 0.006), drum((-casco.meia(0.95, 0.72, 0.075) + 0.014, 0.74, 1.1), 0.058, 0.01, 'ClothWhite', (1, 0, 0), 16, 0.001)]

    quilha = [[(0.07 * e * math.sin(a), y, lerp(z0, z1, (1 - math.cos(a)) / 2)) for a in passos(0, math.tau * 11 / 12, 11)] for y, z0, z1, e in ((-0.5, -0.95, 1.15, 1.0), (-0.95, -0.72, 0.85, 0.8), (-1.42, -0.55, 0.62, 0.7))]
    corpo.append(sharp(loft(quilha, c['fundo'], None, True, (True, True), c['fundo']), 50))
    corpo.append(lathe((0, -1.5, 0.05), [(0, -0.95), (0.06, -0.85), (0.13, -0.45), (0.15, 0.1), (0.11, 0.55), (0, 0.78)], c['fundo'], 12, (0, 0, 1), 50))
    lz = casco.z(0, 0.6) - 0.07
    corpo += [box((0, y, casco.z(0, y) - 0.05), (0.07, 0.05, 0.16), 'MetalPlate', 0.01) for y in (0.1, 0.66)]
    join('Leme', [tube([(0, -0.3, lz), (0, 0.78, lz)], 0.026, 'MetalPlate', 8), plate([(0.025, 0.7, lz + 0.02), (0.025, 0.72, lz - 0.2), (0.025, 0.1, lz - 0.34), (0.025, -0.95, lz - 0.4), (0.025, -1.05, lz - 0.05), (0.025, -0.2, lz + 0.02)], (1, 0, 0), 0.05, c['alca'], 0.012, c['fundo'])], (0, 0.2, lz))
    mc = (0.62, 0.72, casco.z(0, 0.72) - 0.16)
    mot, hel = motor(mc, 0.72, c['friso'], 'ClothWhite', False, 1.25, 'PREGUIÇA 5')
    join('Motor', mot, mc), join('Helice', helice(hel, 0.1, 3, 'Brass'), hel)
    corpo += leva(garra((0, 0, 0), 0.72), (mc[0], mc[1] - 0.01, mc[2] + 0.02)) + [box((mc[0], 0.66, mc[2] + 0.085), (0.26, 0.24, 0.06), c['alca'], 0.01), box((mc[0], 0.62, mc[2] + 0.15), (0.1, 0.1, 0.16), 'MetalPlate', 0.01)]
    ex = -0.62
    corpo += [tube([(ex + q * 0.16, 1.07, -4.16), (ex + q * 0.16, 1.2, -4.3), (ex + q * 0.16, 0.95, -4.42), (ex + q * 0.16, -0.35, -4.22)], 0.014, 'MetalPlate', 6) for q in (-1, 1)] + [tube([(ex - 0.16, y, lerp(-4.22, -4.42, (y + 0.35) / 1.3)), (ex + 0.16, y, lerp(-4.22, -4.42, (y + 0.35) / 1.3))], 0.014, 'MetalPlate', 6) for y in (-0.28, 0.0, 0.28, 0.56, 0.84)]

    my0, my1 = tetoY(0, mastro), 11.2
    corpo += [lathe((0, 0, mastro), [(0, my0 - 0.01), (0.14, my0 - 0.01), (0.14, my0 + 0.04), (0.085, my0 + 0.07), (0.078, my0 + 0.3), (0.075, 6.5), (0.055, my1), (0, my1 + 0.02)], ['MetalPlate', 'MetalPlate', 'MetalPlate', 'MetalPlate', c['mastro'], c['mastro'], 'MetalPlate'], 10, (0, 1, 0), 40)]
    corpo += [tube([(-0.55, 6.6, mastro - 0.08), (0, 6.65, mastro), (0.55, 6.6, mastro - 0.08)], 0.02, 'MetalPlate', 6), drum((0, my1 + 0.03, mastro), 0.05, 0.03, 'MetalPlate', (0, 1, 0), 8, 0.005), tube([(0, my1 + 0.03, mastro), (0, my1 + 0.22, mastro)], 0.008, 'MetalDark', 5)]
    join('Biruta', [plate([(0.004, my1 + 0.17, mastro - 0.24), (0.004, my1 + 0.27, mastro - 0.24), (0.004, my1 + 0.235, mastro), (0.004, my1 + 0.26, mastro + 0.12), (0.004, my1 + 0.22, mastro + 0.24), (0.004, my1 + 0.18, mastro + 0.12), (0.004, my1 + 0.205, mastro)], (1, 0, 0), 0.008, c['friso'], 0)], (0, my1 + 0.22, mastro))
    estai0, estai1 = Vector((0, casco.S(1) + 0.12, 4.36)), Vector((0, 10.0, mastro + 0.08))
    corpo += [tube([tuple(estai0), tuple(estai1)], 0.009, 'MetalDark', 4)]
    for s in (-1, 1):
        cx = casco.meia(mastro - 0.1, casco.topo(mastro), 0) - 0.05
        corpo += [tube([(s * cx, casco.topo(mastro) + 0.05, mastro - 0.12), (s * 0.55, 6.6, mastro - 0.08), (s * 0.04, 10.6, mastro)], 0.008, 'MetalDark', 4), tube([(s * (cx - 0.01), casco.topo(mastro) + 0.05, mastro - 0.35), (s * 0.05, 6.5, mastro)], 0.007, 'MetalDark', 4), box((s * cx, casco.topo(mastro) + 0.07, mastro - 0.22), (0.02, 0.14, 0.36), 'MetalPlate', 0.005)]
        corpo += [tube([(s * 0.85, casco.S(0) + 0.05, -4.18), (0, 3.6, -3.72), (0, my1, mastro - 0.03)], 0.007, 'MetalDark', 4)]
    ry = 2.32
    ret0, ret1 = (0, ry, mastro - 0.12), (0, ry + 0.06, -3.1)
    join('Retranca', [tube([ret0, ret1], 0.05, c['mastro'], 9), lathe(ret1, [(0, -0.06), (0.056, -0.05), (0.056, 0.02), (0, 0.02)], 'MetalPlate', 9, (0, 0, 1), 40), box((0, ry, mastro - 0.115), (0.05, 0.1, 0.09), 'MetalPlate', 0.01), box((0, ry - 0.07, -1.9), (0.04, 0.06, 0.1), 'MetalPlate', 0.008), tube([(0, ry - 0.05, mastro - 1.0), (0, ry - 0.12, mastro - 0.96)], 0.012, 'MetalPlate', 5)], (0, ry, mastro - 0.075))
    join('Escota', [tube([(0, ry - 0.1, -1.9), (0, 1.36, -2.54)], 0.011, 'Rope', 5), tube([(0.03, ry - 0.1, -1.9), (0.05, 1.36, -2.54)], 0.011, 'Rope', 5)], (0, ry - 0.1, -1.9))
    def vela(u, v):
        y = lerp(ry + 0.12, 10.9, v)
        fundo = -3.0
        corda_ = (mastro - 0.1 - fundo) * (1 - v) ** 0.82 + 0.12 * (1 - v) + 0.1
        z = mastro - 0.1 - corda_ * u
        b = 0.0
        return (b, y - 0.05 * u * (1 - v), z)
    def pano(f, nu, nv, cor, esp=0.014):
        r = []
        for k in (-1, 1): r.append(grade([[(f(u, v)[0] + k * esp / 2, f(u, v)[1], f(u, v)[2]) for u in passos(0, 1, nu)] for v in passos(0, 1, nv)], cor, lambda m, q=k: P(q, 0, 0)))
        borda = [f(u, 0) for u in passos(0, 1, nu)] + [f(1, v) for v in passos(0, 1, nv)[1:]]
        r.append(tube(borda, 0.014, c['friso'] if mapa != 'ilha' else 'ClothNavy', 4))
        r.append(tube([f(0, v) for v in passos(0, 1, nv)], 0.016, 'ClothWhite' if mapa != 'deserto' else 'Canvas', 4))
        return r
    grande = pano(vela, 12, 12, lambda i, j: c['vela'][1] if i in (3, 4) else c['vela'][2] if i == 5 else c['vela'][0])
    for v in (0.3, 0.52, 0.74):
        for k in (-1, 1): grande.append(sharp(loft([[(vela(u, v)[0] + k * (0.007 + e), vela(u, v)[1] + w, vela(u, v)[2]) for e, w in ((0, -0.02), (0.01, -0.012), (0.01, 0.012), (0, 0.02))] for u in passos(0.35, 0.99, 4)], c['alca'], None, True, (True, True), c['alca']), 40))
    def simbolo(pts, cor, cy_, cu, sai=0.02):
        for k in (-1, 1):
            vs = []
            for a, b in pts:
                u, v = cu + a / (3.9 * (1 - cy_) ** 0.82), cy_ + b / 8.5
                q = vela(u, v)
                vs.append((q[0] + k * sai, q[1], q[2]))
            grande.append(vira(vs, [(0, 1 + i, 1 + (i + 1) % (len(vs) - 1)) for i in range(len(vs) - 1)], [cor] * (len(vs) - 1), lambda m, q=k: P(q, 0, 0)))
    estrela = lambda n, R, r: [(0, 0)] + [(math.cos(a) * (R if i % 2 else r), math.sin(a) * (R if i % 2 else r)) for i, a in enumerate(passos(0, math.tau * (2 * n - 1) / (2 * n), 2 * n - 1))]
    if mapa == 'ilha': simbolo(estrela(12, 0.52, 0.36), 'ClothRed', 0.16, 0.45), simbolo(estrela(10, 0.3, 0.28), 'ClothYellow', 0.16, 0.45, 0.028)
    elif mapa == 'tundra': simbolo(estrela(6, 0.55, 0.14), 'Snow', 0.17, 0.45)
    else:
        simbolo([(0, 0), (-0.35, -0.3), (0.35, -0.3), (0.35, 0.05), (-0.35, 0.05)], 'PaleRock', 0.1, 0.55)
        simbolo([(0, 0)] + [(math.cos(a) * 0.3, math.sin(a) * 0.3) for a in passos(0, math.tau * 11 / 12, 11)], 'SandstoneDark', 0.2, 0.42)
    join('VelaGrande', grande, (0, ry, mastro - 0.075))
    rolos = [[(math.cos(a) * r * 1.05, ry + 0.16 + math.sin(a) * r * 0.9 + 0.01 * (k % 2), z) for a in passos(0, math.tau * 9 / 10, 9)] for k, (z, r) in enumerate([(mastro - 0.16, 0.16), (0.3, 0.175), (-0.4, 0.15), (-1.1, 0.16), (-1.8, 0.13), (-2.5, 0.115), (-3.0, 0.07)])]
    join('VelaGrandeFerrada', [sharp(loft(rolos, c['capa'], None, True, (True, True), c['capa']), 50)] + [rosca((0, ry + 0.11, z), r, 0.012, 'Rope', (0, 0, 1), None, 12, 4, 1) for z, r in ((0.35, 0.2), (-0.7, 0.19), (-1.7, 0.175), (-2.48, 0.15))] + [tube([(0, ry + 0.2, mastro - 0.14), (0, ry + 0.55, mastro - 0.1)], 0.06, c['capa'], 7)], (0, ry, mastro - 0.075))
    def bujarrona(u, v):
        q = estai0.lerp(estai1, 0.03 + 0.93 * v)
        larg = 2.95 * (1 - v) ** 0.95 + 0.06
        b = 0.0
        return (b, q.y + 0.18 * u * (1 - v), q.z - 0.02 - larg * u)
    jib = pano(bujarrona, 10, 12, lambda i, j: c['jib'][1] if i in (0, 1) else c['jib'][0], 0.012)
    join('Bujarrona', jib, tuple(estai0))
    fer = [estai0.lerp(estai1, v) for v in passos(0.03, 0.96, 10)]
    join('BujarronaFerrada', [sharp(loft([[(p.x + math.cos(a) * r, p.y, p.z + math.sin(a) * r) for a in passos(0, math.tau * 7 / 8, 7)] for p, r in zip(fer, (0.03, 0.085, 0.08, 0.085, 0.075, 0.07, 0.066, 0.058, 0.05, 0.042, 0.02))], lambda i, j: c['capa'] if (i + j // 2) % 4 == 0 else c['jib'][0], None, True, (True, True), c['capa']), 60)], tuple(estai0))
    corpo += [drum((0, estai0.y + 0.1, estai0.z - 0.04), 0.09, 0.07, 'DrillIron', (0, 1, -0.3), 12, 0.012)]
    for s in (-1, 1):
        for (x, y, z) in ((s * 1.08, 1.0, -1.7), ):
            corpo += [lathe((s * 0.985, 1.21, z), [(0, 0), (0.07, 0), (0.07, 0.02), (0.05, 0.04), (0.045, 0.09), (0.06, 0.12), (0.055, 0.135), (0, 0.137)], 'MetalPlate', 12, (0, 1, 0))]
        corpo += cunho((s * 1.06, casco.topo(0.2) + 0.012, 0.2), 0, 0.9)
        pq = []
        for z in (-4.05, -2.9, -1.6, -0.3, 1.1, 2.4, 3.5):
            x = casco.meia(z, casco.topo(z) - 0.005, 0) - 0.045
            b = Vector((s * x, casco.topo(z) + 0.065, z))
            pq.append(b)
            corpo += [tube([tuple(b), tuple(b + Vector((s * 0.02, 0.56, 0)))], 0.011, 'MetalPlate', 6), box(tuple(b), (0.05, 0.016, 0.05), 'MetalPlate', 0)]
        for h in (0.3, 0.55): corpo += [tube([tuple(b + Vector((s * 0.02 * h / 0.56, h, 0))) for b in pq] + [(s * 0.14, casco.S(1) + 0.07 + h, 4.32)], 0.006 if h < 0.5 else 0.008, 'MetalPlate', 4)]
        corpo += [tube([(s * 0.14, casco.S(1) + 0.6, 4.32), (s * 0.1, casco.S(1) + 0.04, 4.3)], 0.013, 'MetalPlate', 6), tube([(s * 0.14, casco.S(1) + 0.62, 4.32), (0, casco.S(1) + 0.62, 4.42)], 0.013, 'MetalPlate', 6)]
        for z in (-3.9, 3.6): corpo += cunho((s * (casco.meia(z, casco.topo(z) - 0.005, 0) - 0.16), casco.topo(z) + 0.014, z), s * (-22 if z > 0 else 8), 1.0)
        for z in (-3.3, 1.7):
            m = casco.meia(z, casco.topo(z) - 0.005, 0)
            corpo += defensa((s * (m + 0.1), casco.topo(z) - 0.12, z), 0.5, 0.1, 'EyeWhite' if mapa != 'tundra' else 'HullRed', c['marca'] if mapa != 'tundra' else 'DrillIron')
            corpo += [tube([(s * (m - 0.03), casco.topo(z) + 0.06, z), (s * (m + 0.05), casco.topo(z) + 0.07, z), (s * (m + 0.1), casco.topo(z) - 0.02, z), (s * (m + 0.1), casco.topo(z) - 0.14, z)], 0.009, 'Rope', 5)]
    corpo += boia((-0.98, casco.S(0) + 0.36, -4.1), (0.25, 0, 1), 'ClothOrange', 'ClothWhite', 0.24)
    gaz = 2.85
    corpo += [box((0, casco.topo(gaz) + 0.045, gaz), (0.56, 0.07, 0.56), c['alca'], 0.014), box((0, casco.topo(gaz) + 0.085, gaz), (0.44, 0.02, 0.44), 'PlasterSky', 0.008)]
    corpo += [tube([(0, casco.S(1) + 0.075, 4.45), (0, casco.topo(3.9) + 0.1, 3.95), (0, casco.topo(3.6) + 0.04, 3.55)], 0.012, 'Rope', 5), drum((0, casco.topo(3.55) + 0.05, 3.5), 0.1, 0.09, 'DrillIron', (0, 1, 0), 12, 0.02)] + rolo((-0.42, casco.topo(3.2) + 0.012, 3.15), 0.15, 3, 0.016, 'Rope', 2)
    corpo += [box((0, casco.S(1) + 0.045, 4.3), (0.12, 0.04, 0.34), 'MetalPlate', 0.008)]
    for s, k in ((-1, 'NadirRed'), (1, 'ToxicLight')):
        corpo += [box((s * 0.17, casco.S(1) + 0.66, 4.3), (0.05, 0.09, 0.09), 'DrillIron', 0.01)]
        acesos.append(box((s * 0.196, casco.S(1) + 0.66, 4.315), (0.016, 0.06, 0.06), k, 0.004))
    acesos.append(lathe((0, my1 + 0.045, mastro + 0.03), [(0, 0), (0.03, 0.002), (0.03, 0.06), (0, 0.065)], 'Flash', 8, (0, 1, 0), 60))
    corpo += [box((0, 4.2, mastro + 0.1), (0.08, 0.08, 0.08), 'DrillIron', 0.01)]
    acesos.append(box((0, 4.2, mastro + 0.143), (0.06, 0.06, 0.012), 'Flash', 0.004))
    corpo += [box((0.48, tetoY(0.48, 1.5) + 0.09, 1.55), (0.36, 0.2, 0.26), 'ClothOrange', 0.03)]
    join('TampaBau', [box((-pw - 0.27, banco + 0.012, pz0 - 0.38), (0.48, 0.03, 0.7), c['alca'], 0.008), box((-pw - 0.08, banco + 0.03, pz0 - 0.38), (0.03, 0.012, 0.12), 'Brass', 0.003)], (-pw - 0.5, banco + 0.0, pz0 - 0.38))
    join('LuzAcesa', acesos)
    corpo += batiza(casco, c['nome'], -0.95, lambda z: casco.topo(z) - 0.4, 0.2, c['letra'] if mapa != 'tundra' else 'ClothWhite', 2.6, 0.008)
    if mapa == 'ilha': corpo += [tube([(s * 0.0, casco.S(0) + 0.05, -4.25), (0, casco.S(0) + 1.1, -4.42)], 0.013, 'WoodLight', 6) for s in (1,)] + [grade([[(0.004 * k + 0.05 * math.sin(i * 1.1) * i / 5, y, -4.44 - i * 0.11) for y in passos(1.78, 2.1, 3)] for i in range(6)], lambda i, j: ('AirlinerTeal', 'ClothYellow', 'ClothOrange')[j], rumoP(k, 0, 0)) for k in (-1, 1)]
    if mapa == 'tundra':
        for s in (-1, 1):
            for t0, t1, q in ((0.14, 0.34, 11), (0.5, 0.95, 24)): corpo += gelo([(s * (p[0] - 0.02), p[1] + 0.065, p[2]) for p in casco.trilho(t0, t1, 0, 10)], 0.12, rng, 0.05, q, lambda p, l=s: (l, 0, 0), 0.32)
            corpo += gelo([(s * 0.78, tetoY(0.78, z) - 0.01, z) for z in passos(-0.9, 1.9, 8)], 0.13, rng, 0.05, 12, lambda p, l=s: (l, 0, 0), 0.2)
        corpo += monte((-0.3, tetoY(0.3, 1.4) - 0.01, 1.55), 0.36, 0.3, 0.1, rng) + monte((0.3, casco.topo(3.2), 3.2), 0.28, 0.4, 0.12, rng)
    if mapa == 'deserto':
        for s in (-1, 1):
            for z in (-3.8, -1.08): corpo += [tube([(s * 0.98, 1.18, z), (s * 0.98, 2.1, z)], 0.016, 'DeadWood', 6)]
        corpo += [tube([(-0.98, 2.1, z), (0.98, 2.1, z)], 0.016, 'DeadWood', 6) for z in (-3.8, -1.08)]
        corpo += toldo(-3.95, -1.0, 1.05, 1.05, 2.2, 0.06, ('Sandstone', 'MummyCloth'), 0.12, 6, 8)
    join('Interior', dentro), join('Corpo', corpo), join('Vidro', vidros)
    contorno(casco, 0.0, 0.03)
    q = 1.0 + 0.125
    assento(0, (0, q, pz0 - 0.47), pes(0, pocoY, pz0 - 0.0), (0.7, 0.75, pz0 - 0.1), [naRoda(vp, -0.27, 0.13), naRoda(vp, 0.27, 0.13)])
    olha(0, 0)
    for i, (s, z) in enumerate(((-1, -1.5), (1, -1.5), (-1, -2.1))): assento(1 + i, (s * (pw + 0.24), banco + 0.075 + 0.125, z), [(s * 0.2, pocoY + 0.09, z - s * 0.13), (s * 0.2, pocoY + 0.09, z + s * 0.13)], (0, pocoY + 0.1, z)), olha(1 + i, -s * 90)
    for i, p in enumerate(((0, pocoY, -1.5), (-1.14, casco.topo(0.3), 0.3), (1.14, casco.topo(0.3), 0.3), (0, casco.topo(3.3), 3.3))): point('Pe%d' % i, p)
    for i, p in enumerate(((0, 0, 3.0), (0, 0, -3.7), (-1.25, 0, 0.8), (1.25, 0, 0.8), (-1.2, 0, -2.0), (1.2, 0, -2.0))): point('Flutua%d' % i, p)
    point('Proa', (0, 0.3, 4.3)), point('Popa', (0, 0, -4.2)), point('Jato', (hel[0], hel[1], hel[2] - 0.1)), point('Mastro', (0, my1, mastro))
    for i, (s, z) in enumerate(((-1, 3.6), (1, 3.6), (-1, -3.9), (1, -3.9))): point('Amarra%d' % i, (s * (casco.meia(z, casco.topo(z) - 0.005, 0) - 0.16), casco.topo(z) + 0.07, z))
    point('Ancora', (0, casco.S(1) + 0.05, 4.5)), point('Bau', (-pw - 0.27, banco, pz0 - 0.38)), point('Luz0', (0, my1 + 0.08, mastro)), point('LuzCabine', (0, lam[1] - 0.12, 0.45)), point('Farol', (0, 4.2, mastro + 0.16)), point('Tanque', (mc[0], mc[1] + 0.35, mc[2] - 0.12)), point('Cama', (0, cy + 0.17, 2.3)), point('Fogao', (fx, cozy + 0.12, fz_)), point('Entrada0', (ex, 0.1, -4.6))
    ancoraSolta((0, casco.S(1) - 0.04, 4.6), 0.44, 'MetalPlate', [(0, casco.S(1) + 0.06, 4.54), (0, casco.S(1) + 0.075, 4.45)])
    fecha('veleiro', mapa, ((0, 1.2, 0.3), (0, 1.2, 0.9), (0, 1.0, -0.2), (0, 0.6, 1.6), (0, 1.9, -3.5), (0, 1.9, -1.5)), ('Corpo', 'Interior'), casco)
    fer_ = ('Contorno', 'VelaGrandeFerrada', 'BujarronaFerrada')
    abre = ('Contorno', 'VelaGrandeFerrada', 'BujarronaFerrada', 'PortaCabine')
    recolhe = ('Contorno', 'VelaGrande', 'Bujarrona')
    fora = [((12.5, 4.6, 9.5), (0, 4.6, 0), 55, (480, 640), fer_), ((-7.0, 3.4, -7.0), (0, 1.3, -0.3), 55, (640, 480), recolhe)]
    if mapa == 'ilha': fora += [((0, 1.25, -0.2), (0, 0.5, 2), 90, (640, 480), fer_), ((-0.1, 1.25, 0.9), (-0.5, 0.45, -0.3), 95, (640, 480), abre), ((0.0, 1.2, 1.3), (0.0, 0.5, -1.2), 90, (640, 480), abre), ((0, 2.05, -3.9), (0, 0.9, -1), 85, (640, 480), abre), ((6, -3.5, -5), (0, 0, 0), 60, (640, 480), recolhe), ((2.2, 4.2, 5.2), (0, 1.1, 0.5), 65, (640, 480), recolhe)]
    retratos('veleiro', mapa, fora)


def colide():
    reset()
    zs = [-4.2, pz0 - 0.75, -2.0, za, 0.2, 1.42, 2.4, zb, 4.3]
    for i, (a, b) in enumerate(zip(zs, zs[1:])):
        oco = za <= a < zb - 0.01
        bancoY = pocoY if pz0 - 0.755 < a < za - 0.01 else chao if oco else casco.topo((a + b) / 2) - 0.1
        pts = []
        for z in (a, b):
            for y in passos(casco.fundo, bancoY, 4):
                m = casco.meia(z, y, 0)
                if m > 0: pts += [(m, y, z), (-m, y, z)]
            pts.append((0, min(casco.K(casco.acha(z, bancoY)), bancoY - 0.05), z))
        convexo('Casco%d' % i, pts)
        for nome, s in (('E', -1), ('D', 1)):
            if not oco and not pz0 - 0.755 < a < za - 0.01: continue
            for k, (y0, y1) in enumerate(((bancoY - 0.02, 0.35), (0.35, None))):
                pts = []
                for z in (a, b):
                    for y in (y0, casco.topo(z) + 0.01 if y1 is None else y1):
                        m = casco.meia(z, min(y, casco.topo(z)), 0)
                        pts += [(s * m, y, z), (s * max(0, m - 0.08), y, z)]
                convexo('Borda%s%d_%d' % (nome, i, k), pts)
    lc = lambda z: casco.meia(z, casco.topo(z) - 0.005, 0)
    def deck(nome, a, b, x0=None, x1=None): convexo(nome, [(x, casco.topo(z) + h, z) for z in (a, b) for x in (-lc(z) if x0 is None else x0, lc(z) if x1 is None else x1) for h in (-0.05, 0.012)])
    deck('Piso0', -4.28, pz0 - 0.75), deck('Piso1', cz1 - 0.1, 3.3), deck('Piso2', 3.3, 4.35)
    for s, n_ in ((-1, 'E'), (1, 'D')):
        for k, (a, b, x) in enumerate(((pz0 - 0.75, -2.0, 0.95), (-2.0, za, 0.95), (za, 0.6, 0.8), (0.6, cz1 - 0.1, 0.8))): convexo('Passeio%s%d' % (n_, k), [(s * u, casco.topo(z) + h, z) for z in (a, b) for u in (x, lc(z)) for h in (-0.05, 0.012)])
        bloco('Banco' + n_, (min(s * pw, s * 1.0), pocoY, pz0 - 0.75), (max(s * pw, s * 1.0), banco, pz1))
        bloco('Braco' + n_, (min(s * 0.95, s * 1.01), banco, pz0 - 0.753), (max(s * 0.95, s * 1.01), 1.21, pz1))
        convexo('Cabine' + n_, [(s * (x - d), y, z) for d in (0, 0.06) for x, y, z in ((bw, 0.93, cz0), (bw, 0.95, cz1), (0.76, altoTras, cz0), (0.76, altoFrente, cz1 - 0.28))])
        bloco('CabineTras' + n_, (min(s * porta, s * 1.38), chao, za - 0.03), (max(s * porta, s * 1.38), casco.topo(za), za + 0.03))
        bloco('CabineAlta' + n_, (min(s * porta, s * 0.78), 0.9, za - 0.03), (max(s * porta, s * 0.78), altoTras + 0.05, za + 0.04))
        convexo('TetoLado' + n_, [(s * x, y + h, z) for x in (porta + 0.0, 0.82) for h in (-0.0, 0.09) for y, z in ((altoTras, cz0 - 0.07), (altoTras - 0.045, -0.12))])
    convexo('Teto', [(x, y + h, z) for x in (-0.82, 0.82) for h in (0.0, 0.09) for y, z in ((altoTras - 0.045, -0.12), (altoFrente, cz1 - 0.23))])
    convexo('CabineFrente', [(s * x, y, z - d) for s in (-1, 1) for d in (0, 0.06) for x, y, z in ((bw, 0.95, cz1), (0.76, altoFrente, cz1 - 0.28))])
    bloco('Movel0', (-0.43, pocoY, pz0 - 0.75), (0.43, 1.0, pz0 - 0.27)), bloco('Movel1', (-0.11, pocoY, -2.6), (0.11, 1.35, -2.38)), bloco('Parede0', (-1.0, pocoY, pz0 - 0.753), (1.0, 1.21, pz0 - 0.72))
    bloco('Parede1', (-0.42, chao, za - 0.04), (0.42, pocoY, za + 0.02))
    convexo('Rampa', [(x, y, z) for x in (-0.38, 0.38) for y, z in ((pocoY, za), (chao, za + 0.72), (chao - 0.05, za))])
    bloco('Movel2', (-1.3, chao, -0.34), (-0.43, 0.45, 0.95)), bloco('Movel3', (-0.98, 0.45, -0.2), (-0.53, 0.56, 0.32)), bloco('Movel4', (0.43, chao, -0.34), (1.3, 0.085, 1.25))
    convexo('Cama', [(s * casco.meia(z, 0.1, 0.06), y, z) for z in (1.42, zb) for s in (-1, 1) for y in (chao + 0.1, 0.24)])
    bloco('Parede2', (-0.9, chao, zb - 0.02), (0.9, 1.1, zb + 0.04))
    bloco('PortaCabine', (-porta, pocoY + 0.045, cz0 - 0.03), (porta, altoTras + 0.07, cz0 + 0.005))
    bloco('Mastro', (-0.08, 1.6, mastro - 0.08), (0.08, 11.2, mastro + 0.08))
    export('BARCO/veleiro_col')


if '-col' not in sys.argv:
    for m in mapas(): faz(m)
colide()
