from BARCO_kit import *

pinta = {
    'ilha': dict(fundo='HullRed', faixa='ClothWhite', casco='AirlinerTeal', alto='ClothYellow', dentro='PlasterCream', alca='TimberRed', alcaTopo='ClothRed', piso=('PlankLight', 'WoodLight'), banco='WoodLight', motor=('ClothRed', 'ClothWhite'), remo='WoodLight', pa='ClothYellow', nome='AFUNDA NÃO', letra='ClothYellow', gasto=0),
    'tundra': dict(fundo='Black', faixa='ClothWhite', casco='HullRed', alto='ClothBlack', dentro='PlankDark', alca='MetalDark', alcaTopo='MetalDark', piso=('PlankDark', 'WoodDark'), banco='PlankDark', motor=('ClothBlack', 'HullRed'), remo='BarkLight', pa='HullRed', nome='PÉ GELADO', letra='ClothWhite', gasto=0),
    'deserto': dict(fundo='Rust', faixa='MummyCloth', casco='PlasterSky', alto='PlasterOchre', dentro='DeadWood', alca='DeadWood', alcaTopo='PaleRock', piso=('DeadWood', 'PlankDark'), banco='PaleRock', motor=('ClothKhaki', 'Rust'), remo='DeadWood', pa='PlasterSky', nome='CADÊ O MAR', letra='ClothNavy', gasto=0.16),
}
casco = Casco(-2.0, 2.0, [(0, 0.56), (0.25, 0.73), (0.5, 0.79), (0.72, 0.67), (0.9, 0.34), (1, 0.03)], [(0, 0.42), (0.35, 0.38), (0.65, 0.43), (1, 0.7)], [(0, -0.15), (0.45, -0.2), (0.8, -0.16), (0.93, -0.04), (1, 0.1)], None, 0.66, 0.42, 0.07, 0.035, 0.03, 2.6)
chao, banco = -0.06, 0.215


def faz(mapa):
    c = pinta[mapa]
    rng = random.Random(7)
    reset()
    sorte = {}

    def cor(j, i):
        base = c['fundo'] if j < 3 else c['faixa'] if j == 3 else c['alto'] if j == 7 else c['casco']
        if c['gasto'] and j > 2 and sorte.setdefault((j, i // 2), rng.random()) < c['gasto']: return 'DeadWood'
        return base
    corpo = casco.casca(cor, 3, 4, 0.05, 0.013) + casco.talhamar(c['alca'], 0.026, 0.045, 0.06, 0.07)
    corpo += casco.miolo(lambda k: c['dentro'], 7, 0.05)
    corpo += casco.cavernas((0.13, 0.27, 0.41, 0.55, 0.69, 0.82), c['alca'] if mapa != 'ilha' else 'WoodLight', 0.045, 0.024)
    corpo += casco.alca(0.06, 0.03, 0.05, c['alca'], 0, 1, 0.015, c['alcaTopo'])
    corpo += casco.verdugo(lambda t: 0.9, 0.03, 0.03, c['alca'], 0, 0.97)
    x, y, z = casco.ponto(0.88, 1)
    topo = [(-x + 0.03, y + 0.03, z), (x - 0.03, y + 0.03, z)]
    for t in (0.93, 0.97, 1):
        q = casco.ponto(t, 1)
        topo = [(-max(0.005, q[0] - 0.02), q[1] + 0.035, q[2])] + topo + [(max(0.005, q[0] - 0.02), q[1] + 0.035, q[2])]
    corpo.append(plate(topo, (0, 1, 0), 0.035, c['banco'], 0.006))
    corpo += [box((0, 0.3, -1.93), (0.34, 0.3, 0.04), c['banco'], 0.01), box((0, 0.42, -1.985), (0.32, 0.07, 0.15), c['alca'], 0.012)]
    largura = lambda z: max(0, casco.meia(z, chao, 0.05) - 0.03)
    for k in range(-3, 4):
        x0, x1 = k * 0.125 - 0.055, k * 0.125 + 0.055
        zs = [q for q in passos(-1.85, 1.5, 24) if casco.meia(q, chao - 0.02, 0.045) > max(abs(x0), abs(x1))]
        if len(zs) > 2: corpo.append(box(((x0 + x1) / 2, chao - 0.012, (zs[0] + zs[-1]) / 2), (0.11, 0.024, zs[-1] - zs[0]), c['piso'][k % 2], 0.004))
    for z in (-1.3, -0.5, 0.3, 1.0):
        m = casco.meia(z, chao - 0.045, 0.02)
        corpo.append(box((0, chao - 0.045, z), (m * 2, 0.045, 0.05), c['alca'], 0))
    for z, prof in ((-1.5, 0.36), (-0.2, 0.28), (0.9, 0.28)):
        a, b = casco.meia(z - prof / 2, banco, 0.045), casco.meia(z + prof / 2, banco, 0.045)
        for q in range(2):
            z0, z1 = z - prof / 2 + q * prof / 2 + 0.004, z - prof / 2 + (q + 1) * prof / 2 - 0.004
            u, v = lerp(a, b, q / 2), lerp(a, b, (q + 1) / 2)
            corpo.append(plate([(-u, banco, z0), (u, banco, z0), (v, banco, z1), (-v, banco, z1)], (0, 1, 0), 0.036, c['banco'], 0.006))
        for lado in (-1, 1):
            w = casco.meia(z, banco - 0.06, 0.045)
            e, f = z - prof / 2 - 0.08, z + prof / 2 + 0.08
            corpo += [beam((lado * (casco.meia(e, banco - 0.085, 0.045) - 0.014), banco - 0.06, e), (lado * (casco.meia(f, banco - 0.085, 0.045) - 0.014), banco - 0.06, f), 0.03, 0.05, c['alca'], 0.006), beam((lado * (w - 0.1), banco - 0.03, z), (lado * (casco.meia(z, banco + 0.13, 0.04)), banco + 0.13, z), 0.04, 0.03, c['alca'], 0.006, (0, 0, 1))]
        corpo.append(box((0, (chao + banco - 0.036) / 2, z), (0.05, banco - 0.036 - chao, 0.07), c['alca'], 0.008))
    zf = -0.58
    for lado in (-1, 1):
        m, y = casco.meia(zf, casco.topo(zf), 0), casco.topo(zf)
        corpo += [box((lado * (m - 0.015), y + 0.05, zf), (0.085, 0.045, 0.3), c['alca'], 0.01), tube([(lado * (m - 0.015), y + 0.06, zf), (lado * (m - 0.015), y + 0.1, zf)], 0.013, 'BrassDark', 7)]
        arco = [(lado * (m - 0.015), y + 0.135 - 0.04 * math.cos(a), zf + 0.045 * math.sin(a)) for a in passos(-2.3, 2.3, 9)]
        corpo.append(tube(arco, 0.01, 'Brass', 6))
    ladoY = casco.topo(zf) + 0.135
    for nome, lado in (('RemoE', -1), ('RemoD', 1)):
        m = casco.meia(zf, casco.topo(zf), 0) - 0.015
        pe = Vector((lado * m, ladoY, zf))
        d = Vector((lado, -0.3, 0)).normalized()
        linha = lambda q: tuple(pe + d * q)
        cima = Vector((0.3 * lado, 1, 0)).normalized()
        remo = [tube([linha(-0.5), linha(0.0), linha(1.15)], 0.021, c['remo'], 9), tube([linha(-0.66), linha(-0.5)], 0.017, 'Leather', 8), lathe(tuple(pe), [(0.021, -0.11), (0.029, -0.1), (0.029, 0.1), (0.021, 0.11)], 'Leather', 9, tuple(d), 50), rosca(linha(0.075), 0.026, 0.011, 'Leather', tuple(d), None, 12, 5)]
        pa = [[tuple(pe + d * q + Vector((0, 0, 1)) * (u * w) + cima * (v * e - 0.02 * (q > 1.3))) for u, v in ((-1, 0), (-0.25, 0.7), (0, 1.15), (0.25, 0.7), (1, 0), (0.25, -0.7), (0, -1.15), (-0.25, -0.7))] for q, w, e in ((1.1, 0.02, 0.02), (1.24, 0.05, 0.018), (1.38, 0.08, 0.012), (1.66, 0.088, 0.009), (1.72, 0.07, 0.007))]
        remo.append(sharp(loft(pa, lambda i, j: c['remo'] if i < 2 else c['pa'], None, True, (True, True), c['pa']), 40))
        join(nome, remo, tuple(pe))
        mao = linha(-0.58)
        point('Assento1Mao' + ('D' if lado < 0 else 'E'), mao)
    bx, bz = 0, 0.4
    bau = [box((bx, chao + 0.11, bz), (0.5, 0.22, 0.3), c['banco'], 0.008)] + [box((bx + q * 0.18, chao + 0.11, bz), (0.035, 0.226, 0.306), 'Brass' if mapa == 'ilha' else 'MetalDark', 0.004) for q in (-1, 1)] + [tube([(q * 0.25, chao + 0.13, bz - 0.05), (q * 0.285, chao + 0.11, bz - 0.04), (q * 0.285, chao + 0.11, bz + 0.04), (q * 0.25, chao + 0.13, bz + 0.05)], 0.009, 'Rope', 5) for q in (-1, 1)]
    tampa = [box((bx, chao + 0.242, bz), (0.52, 0.042, 0.32), c['alca'], 0.01), box((bx, chao + 0.215, bz + 0.158), (0.05, 0.06, 0.012), 'BrassDark', 0.003)] + [box((bx + q * 0.18, chao + 0.244, bz), (0.036, 0.046, 0.326), 'Brass' if mapa == 'ilha' else 'MetalDark', 0.004) for q in (-1, 1)]
    corpo += bau
    join('TampaBau', tampa, (bx, chao + 0.222, bz - 0.15))
    corpo += [gomo([(0.22, chao, -1.52, 0.3, 0.22, 0.05), (0.22, chao + 0.13, -1.52, 0.3, 0.22, 0.05), (0.22, chao + 0.16, -1.52, 0.24, 0.16, 0.05)], 'ClothRed'), drum((0.28, chao + 0.172, -1.52), 0.03, 0.03, 'Black', (0, 1, 0), 10, 0.005), tube([(0.16, chao + 0.15, -1.52), (0.12, chao + 0.18, -1.6), (0.11, 0.1, -1.72), (0.1, 0.4, -1.86), (0.08, 0.5, -1.97)], 0.009, 'Black', 5)]
    corpo += rolo((0.24, chao, -0.95), 0.12, 3, 0.014, 'Rope', 2)
    for lado in (-1, 1):
        for t in (0.07, 0.86):
            p = casco.ponto(t, 1)
            corpo += cunho((lado * (p[0] - 0.02), p[1] + 0.038, p[2]), lado * (-20 if t > 0.5 else 6), 0.75, 'Brass' if mapa == 'ilha' else 'MetalPlate')
    pz = casco.ponto(1, 1)
    corpo += [rosca((0, 0.34, casco.z(1, 0.34) + 0.07), 0.035, 0.009, 'MetalPlate', (1, 0, 0), None, 12, 5)]
    lz = 1.5
    ly = casco.topo(lz) + 0.05
    lamp = casco.acha(lz, ly)
    corpo += [tube([(0, ly, 1.62), (0, ly + 0.32, 1.62), (0, ly + 0.37, 1.58), (0, ly + 0.36, 1.53)], 0.012, 'MetalDark', 6), lathe((0, ly + 0.16, 1.53), [(0, 0), (0.06, 0.0), (0.06, 0.025), (0.045, 0.03)], 'BrassDark', 10, (0, 1, 0)), lathe((0, ly + 0.16, 1.53), [(0.05, 0.125), (0.066, 0.13), (0.03, 0.17), (0, 0.175)], 'BrassDark', 10, (0, 1, 0)), tube([(0, ly + 0.33, 1.53), (0, ly + 0.36, 1.53)], 0.008, 'MetalDark', 5)]
    corpo += [tube([(math.cos(a) * 0.052, ly + 0.18, 1.53 + math.sin(a) * 0.052), (math.cos(a) * 0.052, ly + 0.3, 1.53 + math.sin(a) * 0.052)], 0.005, 'BrassDark', 4) for a in passos(0, math.tau * 0.75, 3)]
    chama_ = [lathe((0, ly + 0.18, 1.53), [(0, 0), (0.038, 0.0), (0.044, 0.05), (0.036, 0.112), (0, 0.113)], 'TorchGlow', 10, (0, 1, 0), 60)]
    corpo += apagadas(chama_)
    join('LuzAcesa', chama_, (0, ly + 0.24, 1.53))
    balde = (-0.28, chao, -0.85)
    corpo += [lathe(balde, [(0, 0.0), (0.085, 0.0), (0.115, 0.2), (0.122, 0.2), (0.122, 0.212), (0.106, 0.212), (0.08, 0.02), (0, 0.02)], ['ClothBlue' if mapa == 'ilha' else 'MetalPlate'] * 7, 14, (0, 1, 0)), tube([(-0.28 + math.cos(a) * 0.118, 0.145 + chao + 0.06 + math.sin(a) * 0.05, -0.85 + math.sin(a) * 0.1) for a in passos(0, math.pi, 8)], 0.006, 'MetalDark', 4)]
    corpo += batiza(casco, c['nome'], 0.72, 0.265, 0.125, c['letra'], 1.1, 0.016)
    if mapa == 'ilha':
        for lado in (-1, 1):
            for k, t in enumerate((0.1, 0.2)):
                p = casco.ponto(t, 0.72, 0.016)
                corpo += [drum((lado * p[0], p[1], p[2]), 0.038, 0.012, 'BlossomYellow', (1, 0.15, 0), 10, 0.002)] + [drum((lado * p[0], p[1] + math.sin(a) * 0.058, p[2] + math.cos(a) * 0.058), 0.026, 0.01, 'ClothWhite', (1, 0.15, 0), 7, 0.002) for a in passos(0, math.tau * 5 / 6, 5)]
    if mapa == 'tundra':
        for lado in (-1, 1): corpo += gelo([(lado * (p[0] + 0.0), p[1] + 0.038, p[2]) for p in casco.trilho(0.12, 0.33, 0, 7)], 0.1, rng, 0.05, 9, lambda q, l=lado: (l, 0, 0), 0.16) + gelo([(lado * (p[0] - 0.01), p[1] + 0.038, p[2]) for p in casco.trilho(0.62, 0.95, 0, 9)], 0.11, rng, 0.06, 12, lambda q, l=lado: (l, 0, 0), 0.2)
        corpo += monte((0, 0.66, 1.72), 0.16, 0.16, 0.08, rng) + [box((0.0, banco + 0.014, 0.9), (0.9, 0.028, 0.3), 'BorealFurDark', 0.012)]
        corpo += [plate([(-0.5, banco + 0.01, -0.33), (0.5, banco + 0.01, -0.33), (0.45, banco + 0.01, -0.07), (-0.4, banco + 0.01, -0.07)], (0, 1, 0), 0.012, 'ClothRed', 0.004)]
    if mapa == 'deserto':
        for lado in (-1, 1):
            for z in (-1.15, 0.72):
                m, y = casco.meia(z, casco.topo(z), 0) - 0.03, casco.topo(z)
                corpo += [tube([(lado * m, y - 0.25, z), (lado * m, 1.84, z), (lado * (m - 0.03), 1.9, z)], 0.017, 'DeadWood', 7), tube([(lado * m, y - 0.02, z - 0.03), (lado * m, y + 0.07, z + 0.03)], 0.026, 'Rope', 6)]
        corpo += [tube([(-casco.meia(z, casco.topo(z), 0) + 0.05, 1.895, z), (casco.meia(z, casco.topo(z), 0) - 0.05, 1.895, z)], 0.016, 'DeadWood', 7) for z in (-1.15, 0.72)]
        corpo += toldo(-1.2, 0.77, 0.72, 0.74, 1.97, 0.06, ('PlasterOchre', 'MummyCloth'), 0.1, 6, 8)
    join('Corpo', corpo)
    topoPopa = 0.452
    motorp, hel = motor((0, topoPopa + 0.02, -2.085), 0.86, *c['motor'], True, 0.98, '15 CAVALOS')
    join('Motor', motorp, (0, topoPopa + 0.02, -2.085))
    join('Garra', garra((0, topoPopa + 0.0, -2.05), 0.86), (0, topoPopa, -2.05))
    join('Helice', helice(hel, 0.125, 3, 'Brass'), hel)
    contorno(casco, 0.02, 0.03)
    assento(0, (-0.2, banco + 0.125, -1.5), pes(-0.2, chao, -0.95), (-1.3, 0.5, -1.4), [(-0.42, 0.42, -1.15), (0.05, topoPopa + 0.02 + 0.16 * 0.86, -2.085 + 0.37 * 0.86)])
    assento(1, (0, banco + 0.125, -0.2), pes(0, chao, -0.72, -1), (1.4, 0.5, -0.2))
    assento(2, (0, banco + 0.125, 0.9), pes(0, chao, 1.38), (-1.3, 0.5, 0.9))
    for i, p in enumerate(((0, 0, 1.6), (0, 0, -1.9), (-0.66, 0, 0.55), (0.66, 0, 0.55), (-0.6, 0, -1.1), (0.6, 0, -1.1))): point('Flutua%d' % i, p)
    point('Proa', (0, 0.1, 2.0)), point('Popa', (0, 0, -2.05)), point('Jato', (hel[0], hel[1], hel[2] - 0.1))
    for i, (lado, t) in enumerate(((-1, 0.86), (1, 0.86), (-1, 0.07), (1, 0.07))):
        p = casco.ponto(t, 1)
        point('Amarra%d' % i, (lado * (p[0] - 0.02), p[1] + 0.07, p[2]))
    point('Ancora', (0, 0.34, 1.98)), point('Bau', (bx, chao + 0.24, bz)), point('Luz0', (0, ly + 0.24, 1.53)), point('Farol', (0, ly + 0.24, 1.58)), point('Tanque', (0.28, chao + 0.19, -1.52))
    point('Entrada0', (-0.9, 0.0, -0.9)), point('Entrada1', (0.9, 0.0, -0.9))
    ancoraSolta((0.2, 0.5, 1.83), 0.24, 'MetalDark', [(0.18, 0.58, 1.81), (0.13, casco.topo(1.75) + 0.05, 1.77), (0.05, casco.topo(1.66) + 0.045, 1.66)], 75)
    fecha('bote', mapa, ((0, 1.0, -0.2), (0, 1.0, 0.9), (-0.2, 1.0, -1.5)))
    retratos('bote', mapa, [((3.6, 1.7, 3.6), (0, 0.3, 0), 48), ((-3.4, 1.6, -3.8), (0, 0.3, -0.3), 48), ((0, 2.6, -1.6), (0, 0, 0.2), 70), ((2.6, -1.9, 2.4), (0, 0.1, 0), 60)] if mapa == 'ilha' else [((3.6, 1.7, 3.6), (0, 0.3, 0), 48), ((-3.4, 1.6, -3.8), (0, 0.3, -0.3), 48)])


def colide():
    reset()
    colideCasco(casco, [-1.97, -1.1, -0.2, 0.7, 1.3, 1.8], chao)
    bloco('Borda', (-0.56, chao, -2.0), (0.56, 0.44, -1.92))
    for i, z in enumerate((-1.5, -0.2, 0.9)): bloco('Movel%d' % i, (-casco.meia(z, 0.2), banco - 0.04, z - 0.16), (casco.meia(z, 0.2), banco, z + 0.16))
    export('BARCO/bote_col')


if '-col' not in sys.argv:
    for m in mapas(): faz(m)
colide()
