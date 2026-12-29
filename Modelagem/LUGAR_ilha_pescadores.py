from LUGAR_ilha_pesca_casas import *
from OFICINA_chao import Chao
from OFICINA_acervo_forma import corda as cordaFina
from OFICINA_acervo_mecanica import amarra, amarra_barco, ponto_barco


def praia(o):
    def faz():
        rng = random.Random(12)
        xs, zs = [-meiaPraia + 5 * i for i in range(int(meiaPraia * 2 / 5) + 1)], [z for z, _ in perfilPraia]
        for x0, x1 in zip(xs, xs[1:]):
            for z0, z1 in zip(zs, zs[1:]):
                b = bloco('praia_%d_%d' % (round(x0 / 30), round(z0 / 30)))
                p = [(x, areia(x, z), z) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))]
                meio = (p[0][1] + p[2][1]) / 2
                b.k.quad(*p, 'Sand' if meio > -1.5 else 'SandWet')
                b.casco([(x, y - d, z) for x, y, z in p for d in (0, 1.2)])
        for q in range(26):
            x, z = rng.uniform(-44, 44), rng.uniform(-13, -5)
            if abs(x) < 3: continue
            bloco('praia_%d_0' % round(x / 30)).d.blob((x, areia(x, z) + 0.02, z), rng.uniform(0.05, 0.12), rng.choice(('PlasterPeach', 'PlasterWhite', 'StoneDust')), 0, 0.2, q)
    o.depois.append(faz)


def mancha(o, x, z, w, d, yaw=0, cor='Sand', y=0.03, borda=1.2, semente=1):
    def faz():
        rng = random.Random(semente)
        deitada = w >= d
        L, T = (w, d) if deitada else (d, w)
        n = max(3, round(L / 1.8))
        us = [-L / 2 + L * i / n for i in range(n + 1)]
        fim = lambda i: min(1.0, 0.55 + 0.45 * min(i, n - i) / 1.5)
        baixo, alto = [[lado * (T / 2 * fim(i) + rng.uniform(-borda, borda) * 0.4) for i in range(n + 1)] for lado in (-1, 1)]
        b = bloco('terra_%d_%d' % (round(x / 30), round(z / 30)))
        with b.frame(x, y, z, yaw):
            for i in range(n):
                q = [(us[i], baixo[i]), (us[i], alto[i]), (us[i + 1], alto[i + 1]), (us[i + 1], baixo[i + 1])]
                b.k.quad(*[(u, 0, v) for u, v in q] if deitada else [(v, 0, u) for u, v in q[::-1]], cor)
    o.depois.append(faz)


def passarelas(o):
    trecho(o, (0, 1.2), (0, -6), 3.2, 0.2, 0.1)
    trecho(o, (0, -6), (0, -12), 3.2, 0.1, 0.5)
    trecho(o, (0, -12), (0, -20), 3.2, 0.5)
    praca(o, -7.5, 7.5, -30, -20, 0.5)
    for x in (-3.7, 0, 3.7): estaca(o, x, -25, 0.44)
    trecho(o, (-7.5, -25.5), (-24, -25.5), 2.6, 0.492, 0.5)
    trecho(o, (-24, -25.5), (-27, -25.5), 2.6, 0.5, 1.1)
    trecho(o, (-27, -25.5), (-38.2, -25.5), 2.6, 1.1)
    trecho(o, (-29.9, -26.8), (-30.2, -29.8), 2.2, 1.09, estacas=False)
    praca(o, -50, -46.8, -27.6, -23.4, 1.1, 1)
    trecho(o, (7.5, -25.5), (11, -25.5), 2.6, 0.492, 0.9)
    trecho(o, (11, -25.5), (39.2, -25.5), 2.6, 0.9)
    praca(o, 39.2, 44.8, -30.1, -22.9, 0.9, 2)
    trecho(o, (0, -30), (0, -35.54), 3.0, 0.5, 0.9)
    trecho(o, (-11.2, -39.66), (-11.2, -43.1), 1.7, 0.61, 0.94, estacas=False)
    praca(o, -13.6, -10.6, -49.4, -47.6, -1.93, 1)
    for x, z, yaw, y in ((-2.52, -13, 180, 0.5), (2.52, -10.6, 180, 0.4), (2.3, -30.92, 90, 0.5), (2.7, -19.08, 90, 0.5), (-22.8, -24.2, 0, 0.5), (-21.8, -26.8, 180, 0.5), (-48.5, -23.4, 0, 1.1), (23, -24.2, 0, 0.9), (14.6, -26.8, 180, 0.9), (35.6, -26.8, 180, 0.9), (43.6, -22.9, 0, 0.9), (-10.6, -48.5, 90, -1.93)): escada_mar(o, x, z, yaw, y, 1.7 if y > -1 else 1.4)
    praca(o, 11.6, 14.0, -10.8, -9.4, 0.9, 1)
    escada_mar(o, 12.8, -9.4, 0, 0.9, 1.9)
    praca(o, -22.3, -20.28, -14.3, -11.7, 0.5, 1)
    escada_mar(o, -21.3, -11.7, 0, 0.5, 1.7)
    o.depois.append(lambda: caixote(lugar(0, -6), -1.45, 1.45, -11.0, -1.4, 0.05, -0.26, -3.2))
    for pts, y in (([(-7.4, -20.1), (-1.8, -20.1)], 0.5), ([(-7.4, -20.1), (-7.4, -24.0)], 0.5), ([(7.4, -21.2), (7.4, -24.1)], 0.5), ([(-7.4, -27.0), (-7.4, -29.9), (-1.7, -29.9)], 0.5), ([(7.4, -26.9), (7.4, -29.9)], 0.5), ([(-24.4, -26.72), (-28.6, -26.72)], 1.1), ([(-31.2, -26.72), (-37.6, -26.72)], 1.1), ([(-49.9, -27.5), (-47.2, -27.5)], 1.1), ([(-49.9, -23.6), (-49.9, -27.5)], 1.1), ([(11.2, -26.72), (13.6, -26.72)], 0.9), ([(15.6, -26.72), (24.9, -26.72)], 0.9), ([(27.1, -26.72), (34.6, -26.72)], 0.9), ([(44.7, -23.1), (44.7, -30.0), (39.3, -30.0), (39.3, -26.9)], 0.9)): corda(o, pts, y)


def pracinha(o):
    mastro(o, 0, -25, 0.5, 6.4)
    o.poe('banco_cidade', -4.6, -22.2, 150, y=0.5, semente=0)
    o.poe('banco_cidade', 5.4, -28.0, -40, y=0.5, semente=1)
    o.poe('com_mesa_bar', 4.4, -22.4, 0, y=0.5, semente=0)
    for x, z, g in ((5.2, -22.4, -90), (3.6, -22.4, 90)): o.poe('com_cadeira_bar', x, z, g, y=0.5)
    o.poe('pesca_caixa_isopor', -5.6, -28.8, 20, y=0.5)
    o.poe('rede_pesca', -3.6, -29.3, 0, y=0.5)
    o.poe('pesca_corda', 1.6, -28.9, y=0.5)
    o.poe('barril', 6.7, -20.7, y=0.5)
    for x, z in ((-7.2, -20.4), (7.2, -20.4), (-7.2, -29.6), (7.2, -29.6)): mastro(o, x, z, 0.5, 4.6)
    festa = ('TorchGlow', 'TorchGlow', 'ClothRed', 'TorchGlow', 'LumeCyan', 'ClothYellow')
    for x, z in ((-7.2, -20.4), (7.2, -20.4), (-7.2, -29.6), (7.2, -29.6)): colar(o, (0, 6.7, -25), (x, 5.0, z), 0.8, cores=festa)
    o.ponto(None, 'saque', 'Outdoor', -2.6, 0.5, -26.6, 0, 0.6)
    o.posto(2.4, -27.2, 0, 'guarda', y=0.5)
    o.ponto(None, 'luz', 'TorchGlow', 0, 4.6, -25, 0, 13, 2.2, 1.5)
    colar(o, (0, 6.7, -25), (0, 12.46, -38.01), 1.4)
    for a, c, cai in (((-7.2, 5.0, -20.4), (-9.5, 3.3, -24.3), 0.4), ((-9.5, 3.3, -24.3), (-18.6, 3.2, -26.85), 0.6), ((-18.6, 3.2, -26.85), (-25.4, 4.3, -23.5), 0.6), ((-25.4, 4.3, -23.5), (-36.6, 5.4, -26.6), 0.9), ((7.2, 5.0, -29.6), (10.9, 5.4, -26.6), 0.4), ((10.9, 5.4, -26.6), (21.9, 5.4, -24.4), 0.9), ((21.9, 5.4, -24.4), (33.2, 5.4, -26.6), 0.9), ((33.2, 5.4, -26.6), (40.02, 6.6, -23.0), 0.6), ((42, 12.88, -29.98), (26, 5.2, -39), 1.6), ((21.9, 5.4, -24.4), (26, 5.2, -39), 0.9), ((7.2, 5.0, -29.6), (26, 5.2, -39), 1.4)): colar(o, a, c, cai)
    for x, z, y in ((-36.6, -26.6, 1.1), (10.9, -26.6, 0.9), (21.9, -24.4, 0.9), (33.2, -26.6, 0.9)): mastro(o, x, z, y, 4.4)
    for x, z, y, g in ((1.4, -2.4, 0.1, -90), (-1.4, -9.0, 0.32, 90), (1.4, -16.5, 0.5, -90), (-7.9, -24.4, 0.5, 180), (-24.0, -24.4, 0.55, 180), (-31.0, -26.6, 1.1, 0), (-47.2, -23.6, 1.1, 180), (16.0, -26.6, 0.9, 0), (28.0, -26.6, 0.9, 0), (38.4, -24.4, 0.9, 180), (-1.3, -34.6, 0.83, 90), (-12.0, -39.9, 0.62, 0)): lanterna(o, x, z, y, g)


def bar(o):
    y, cx, cz = -1.72, 26.0, -39.0
    trecho(o, (cx, -31.0), (cx, cz + 5.5), 2.2, y, estacas=False)
    escada_mar(o, cx, -26.8, 180, 0.9, 2.0, y)
    praca(o, cx - 5.5, cx + 5.5, cz - 5.5, cz + 5.5, y, 3, estacas=False)
    escada_mar(o, cx - 5.5, cz - 3.6, -90, y, 1.7)
    escada_mar(o, cx + 5.5, cz + 3.4, 90, y, 1.7)
    escada_mar(o, cx + 3.4, cz - 5.5, 180, y, 1.7)
    for u in (-5.3, 5.3):
        for v in (-5.3, 5.3): estaca(o, cx + u, cz + v, y - 0.05, 0.16, 2.1)
    c = o.corpo('bar', cx, cz, 0, y, fora='ripa_crua', te=0.3, moderno=True, alto=True)
    for u in (-3.9, 3.9):
        for v in (-3.9, 3.9): c.solido(u - 0.12, u + 0.12, v - 0.12, v + 0.12, 0.0, 2.9, 'LogLight')
    for v in (-3.9, 3.9):
        c.solido(-4.1, 4.1, v - 0.1, v + 0.1, 2.9, 3.12, 'WoodDark')
        c.solido(v - 0.1, v + 0.1, -4.0, 4.0, 2.9, 3.12, 'WoodDark')

    def coberta(b):
        piramide(b, -4.0, 4.0, -4.0, 4.0, 2.74, 3.6, 'sape', 0.95, ponta=False)
        b.k.tube((0, 5.9, 0), (0, 7.05, 0), 0.09, 0.07, 8, 'LogLight')
        for u in range(-5, 6, 2):
            for v in (-5.1, 5.1): b.k.tube((u - 0.8, -0.62, v), (u + 0.8, -0.62, v), 0.3, sides=10, color='ClothBlue' if (u // 2) % 2 else 'LifeVest')
        for a, d in (((-5.2, -5.2), (-3.9, -3.9)), ((5.2, -5.2), (3.9, -3.9)), ((-5.2, 5.2), (-3.9, 3.9)), ((5.2, 5.2), (3.9, 3.9))): colar(o, (cx + a[0], y + 2.35, cz + a[1]), (cx + d[0], y + 2.9, cz + d[1]), 0.1)
    depois(c, coberta)
    sai = [(-5.2, 2.35, -5.2), (5.2, 2.35, -5.2), (5.2, 2.35, 5.2), (-5.2, 2.35, 5.2)]
    for a, d in zip(sai, sai[1:] + sai[:1]): colar(o, (cx + a[0], y + a[1], cz + a[2]), (cx + d[0], y + d[1], cz + d[2]), 0.45, cores=('TorchGlow', 'ClothRed', 'TorchGlow', 'LumeCyan'))
    corda(o, [(cx - 5.4, cz + 5.4), (cx - 1.2, cz + 5.4)], y)
    corda(o, [(cx + 1.2, cz + 5.4), (cx + 5.4, cz + 5.4)], y)
    corda(o, [(cx - 5.4, cz + 5.4), (cx - 5.4, cz - 2.6)], y)
    corda(o, [(cx - 5.4, cz - 5.4), (cx + 2.4, cz - 5.4)], y)
    corda(o, [(cx + 5.4, cz - 5.4), (cx + 5.4, cz + 2.4)], y)
    for u, v, g, i in ((-1.0, 0.6, 0, 0), (1.0, 0.6, 0, 1)): o.poe('com_balcao', cx + u, cz + v, g, y=y, semente=i)
    o.poe('com_garrafeira', cx, cz - 1.5, 0, y=y)
    for u in (-1.6, -0.5, 0.6, 1.7): o.poe('banqueta_alta', cx + u, cz + 1.45, 0, y=y)
    o.poe('com_freezer', cx - 2.2, cz - 1.0, 90, y=y, semente=0)
    o.poe('com_jukebox', cx + 3.3, cz - 0.4, -90, y=y)
    for u, v, i in ((-2.9, 3.0, 0), (2.9, -3.2, 1), (-2.9, -3.2, 0)):
        o.poe('com_mesa_bar', cx + u, cz + v, 0, y=y, semente=i)
        for s in (-1, 1): o.poe('com_cadeira_bar', cx + u + s * 0.68, cz + v, -90 * s, y=y, semente=i)
    for u, v in ((0, 1.0), (-2.6, 2.4), (2.4, -2.4)): o.ponto(None, 'luz', 'TorchGlow', cx + u, y + 2.7, cz + v, 0, 8, 1.8, 1.5)
    for u in (-1.35, 1.35): c.solido(u - 0.09, u + 0.09, 5.36, 5.54, 0.0, 3.2, 'LogLight')
    letreiro(c, 'BAR DO SIRI', 0, 2.9, 5.54, 0, 3.4, 0.62, 'ClothRed', 'TorchGlow', moldura='WoodLight', aceso=True)
    o.caixa(None, 'mercado', cx - 3.35, cz + 0.8, 90, y=y)
    o.ponto(None, 'saque', 'Bar', cx - 0.9, y, cz - 0.45, 0, 0.6)
    o.ponto(None, 'saque', 'Kitchen', cx + 0.8, y, cz + 3.0, 0, 0.6)
    o.posto(cx - 1.2, cz + 3.0, 0, 'guarda', y=y)


def mirante(o):
    cx, cz, y0, sobe, L, n = 42.0, -26.5, 0.9, 2.4, 3.6, 12
    topo = y0 + 4 * sobe
    m = at(cx, 0, cz, 0)
    for s, alto in ((1, 1), (-1, 2), (1, 3)): o.pedaco(m, -1.65, 1.65, *sorted((s * 1.8, s * 3.3)), y0 + sobe * alto, y0 + sobe * alto, 0.3)
    for q in ((-2.7, 0.08, -3.5, 3.5), (0.08, 2.7, -3.5, -1.8), (0.08, 2.7, 2.45, 3.5), (1.7, 2.7, -1.8, 2.45)): o.pedaco(m, *q, topo, topo, 0.3)

    def faz():
        b = bloco('mirante')
        rng = random.Random(3)

        def chao(x0, x1, z0, z1, y):
            k = max(1, round((z1 - z0) / 0.3))
            for i in range(k): tabua(b.k, x0, x1, z0 + (z1 - z0) * i / k + 0.004, z0 + (z1 - z0) * (i + 1) / k - 0.004, y, y, rng.choice(madeiras))
            b.k.quad((x0, y - 0.072, z0), (x1, y - 0.072, z0), (x1, y - 0.072, z1), (x0, y - 0.072, z1), 'WoodDark')
            for z in (z0, z1 - 0.12): b.k.tijolo(x0, y - 0.28, z, x1, y - 0.073, z + 0.12, 'WoodDark')
            b.solido(x0, y - 0.28, z0, x1, y, z1)
        with b.frame(cx, 0, cz):
            for x in (-1.8, 1.8):
                for z in (-3.42, 0, 3.42):
                    b.k.tube((x * 1.12, fundoY - 0.6, z * 1.06), (x, topo + 2.5, z), 0.2, 0.13, 7, 'WoodDark')
                    b.solido(x - 0.14, fundoY, z - 0.14, x + 0.14, topo + 2.5, z + 0.14)
            for i in range(4):
                a, c = y0 + sobe * i + 0.2, y0 + sobe * (i + 1) - 0.25
                for x in (-1.98, 1.98):
                    for s in (-1, 1):
                        b.d.tube((x, a, 0), (x, c, s * 3.4), 0.055, sides=4, color='WoodLight')
            linhas = []
            for i in range(4):
                s, x0, x1 = (1, -1.62, -0.08) if i % 2 == 0 else (-1, 0.08, 1.62)
                a, z0 = y0 + sobe * i, -s * L / 2
                for q in range(1, n + 1):
                    u0, u1 = sorted((z0 + s * (q - 1) * L / n, z0 + s * (q * L / n + 0.02)))
                    b.k.tijolo(x0 + 0.05, a + q * 0.2 - 0.06, u0, x1 - 0.05, a + q * 0.2, u1, ('PlankLight', 'WoodLight')[q % 2])
                for x in (x0, x1 - 0.06):
                    p = [(z0, a), (z0 + s * L, a + sobe), (z0 + s * L, a + sobe - 0.34), (z0, a - 0.2)]
                    for u, inv in ((x, s), (x + 0.06, -s)): b.k.pol([(u, h, v) for v, h in p][::-1 if inv > 0 else 1], 'WoodDark')
                    b.k.quad(*[(u, h, v) for u, (v, h) in ((x, p[3]), (x + 0.06, p[3]), (x + 0.06, p[2]), (x, p[2]))][::s], 'WoodDark')
                    b.k.quad(*[(u, h, v) for u, (v, h) in ((x, p[0]), (x, p[1]), (x + 0.06, p[1]), (x + 0.06, p[0]))][::s], 'WoodDark')
                b.casco([(x, h, v) for x in (x0, x1) for v, h in ((z0, a), (z0, a - 0.25), (z0 + s * L, a + sobe), (z0 + s * L, a + sobe - 0.34))])
                linhas += [[(x, a, z0), (x, a + sobe, z0 + s * L)] for x in (x0 + 0.02, x1 - 0.02)]
            caixote(b, -1.56, -0.12, -1.7, 1.75, y0 - 0.1, y0 + sobe - 0.38, y0 - 0.3, 'PlankDark')
            for s, i in ((1, 1), (-1, 2), (1, 3)):
                y = y0 + sobe * i
                chao(-1.62, 1.62, *sorted((s * 1.8, s * 3.3)), y)
                linhas.append([(-1.6, y, s * 1.8), (-1.6, y, s * 3.26), (1.6, y, s * 3.26), (1.6, y, s * 1.8)])
            for q in ((-2.7, 0.08, -3.5, 3.5), (0.08, 2.7, -3.5, -1.8), (0.08, 2.7, 2.45, 3.5), (1.66, 2.7, -1.8, 2.45)): chao(*q, topo)
            linhas.append([(-2.64, topo, -3.44), (2.64, topo, -3.44), (2.64, topo, 3.44), (-2.64, topo, 3.44), (-2.64, topo, -3.44)])
            linhas.append([(0.02, topo, -1.7), (0.02, topo, 2.5), (1.72, topo, 2.5), (1.72, topo, -1.7)])
            guardas(b, linhas, 'madeira')
            for z in (-3.42, 3.42): b.k.tijolo(-1.95, topo + 2.32, z - 0.09, 1.95, topo + 2.5, z + 0.09, 'WoodDark')
            for x in (-1.8, 1.8): b.k.tijolo(x - 0.09, topo + 2.32, -3.42, x + 0.09, topo + 2.5, 3.42, 'WoodDark')
            b.k.tijolo(-1.8, topo + 2.34, -0.08, 1.8, topo + 2.5, 0.08, 'WoodDark')
        t = bloco('mirante_telha')
        with t.frame(cx, 0, cz): piramide(t, -1.95, 1.95, -3.5, 3.5, topo + 2.17, 1.9, 'zinco_velho', 0.85, 2.6)
        brilho_longe(cx - 0.8, topo + 1.86, cz, 0.2)
    o.depois.append(faz)
    o.poe('pesca_telescopio', cx - 1.5, cz - 2.6, 180, y=topo, livre='piso do mirante desenhado à mão')
    o.poe('caixote', cx - 2.1, cz + 0.4, 0, y=topo, livre='piso do mirante desenhado à mão')
    o.poe('pesca_corda', cx - 1.9, cz - 1.0, y=topo, livre='piso do mirante desenhado à mão')
    o.poe('com_pendente', cx - 0.8, cz, 0, y=topo + 2.34, livre='pendurado na viga do mirante', semente=0, **quente)
    o.caixa(None, 'vila', cx - 1.2, cz + 2.9, 180, y=topo)
    o.ponto(None, 'saque', 'Hunting', cx - 0.9, topo, cz - 0.6, 0, 0.6)
    o.ponto(None, 'luz', 'TorchGlow', cx, y0 + 5.6, cz + 2.4, 0, 8, 1.4, 1.5)
    o.posto(cx - 1.0, cz + 1.4, 180, 'guarda', 6, y=topo)


def estaleiro(o):
    c = o.corpo('estaleiro', 37.5, 11.5, 0, 0, fora='ripa_crua', te=0.3, moderno=True)
    p = c.sala('patio', -6.2, 6.2, -7.6, 7.6, 0.08, ceu=True, piso='cimento', fundo=0.6)
    for lado, a, d in (('l', 0, 6.2), ('o', -6.2, 0)): telheiro(c, a, d, -7.6, 7.6, lado, 6.9, 4.7, (-7.2, -0.1, 7.2), 0.08, 'zinco_velho', 0.6)
    for z in (-7.2, 7.2): c.solido(-6.1, 6.1, z - 0.1, z + 0.1, 4.45, 4.67, 'WoodDark')
    for z in (-7.2, 7.2): c.solido(-0.1, 0.1, z - 0.1, z + 0.1, 4.67, 6.6, 'WoodDark')
    letreiro(c, 'ESTALEIRO BIGUÁ', 0, 5.2, 7.31, 0, 5.4, 0.72, 'ClothNavy', 'PlasterCream', moldura='PlasterCream')
    p.poe('pesca_casco_obra', -0.4, -0.6, 180)
    p.poe('bancada_carpinteiro', -5.4, 3.0, 90)
    p.poe('serra_tronco', 4.4, 5.6, 0)
    p.poe('pilha_lenha', -5.6, -1.4, 90)
    p.poe('cavalete', 4.6, 2.6, 80)
    p.poe('pesca_motor', 5.2, -3.4, -90, semente=0)
    p.poe('barril', 5.6, -6.4)
    p.luz(-3.8, 3.6, 3.0, 'TorchGlow', 10, 1.9)
    p.luz(3.8, 3.6, -2.0, 'TorchGlow', 10, 1.9)
    for x, z in ((-3.8, 3.0), (3.8, -2.0)): p.poe('com_pendente', x, z, 0, y=5.0, livre='pendurado na travessa do telheiro', semente=0, **quente)
    for z in (3.0, -2.0): c.solido(-4.9, 4.9, z - 0.09, z + 0.09, 5.08, 5.28, 'WoodDark')
    o.caixa(p, 'ferramentas', 5.5, 0.2, -90)
    p.saque(3.2, -5.2, 'Tools')
    p.saque(-3.8, 5.6, 'Garage')
    p.posto(-3.6, -4.8, 180, 'guarda')

    pontos = [(-7.6, 0.1)] + [(z - 11.5, areia(37, z) + 0.14) for z in (-3, -5, -9, -14)]
    trilho = lambda z: next(y0 + (y1 - y0) * (z - z0) / (z1 - z0) for (z0, y0), (z1, y1) in zip(pontos, pontos[1:]) if z >= z1)

    def carreira(b):
        for x in (-1.2, 1.2):
            for (z0, y0), (z1, y1) in zip(pontos, pontos[1:]): b.k.tube((x, y0, z0), (x, y1, z1), 0.13, sides=4, color='WoodDark', twist=math.pi / 4)
        for z in (-9.5, -12.0, -14.5, -17.0, -19.5, -22.0):
            y = trilho(z) + 0.17
            b.k.tube((-1.7, y, z), (1.7, y, z), 0.1, sides=6, color='LogLight')
    depois(c, carreira)


def rancho(o):
    c = o.corpo('rancho', -36.0, 8.5, 12, 0, fora='ripa_crua', te=0.3, moderno=True)
    for lado, a, d in (('l', 0, 4.4), ('o', -4.4, 0)): telheiro(c, a, d, -4.4, 4.4, lado, 5.0, 2.75, (-4.0, 0.0, 4.0), 0.0, 'sape', 0.7, 'LogLight')
    for z in (-4.0, 4.0): c.solido(-0.09, 0.09, z - 0.09, z + 0.09, 0.0, 4.7, 'LogLight')
    for nome, x, z, g, i in (('pesca_canoa', -2.4, -0.4, 4, 0), ('pesca_canoa', 2.3, 0.2, -3, 2), ('rede_pesca', -1.6, 3.9, 0, 0)):
        q = c.mundo(x, 0, z)
        o.poe(nome, q[0], q[2], g + 12, semente=i, y=0.0)
    p = c.mundo(0.6, 0, -2.2)
    o.ponto(None, 'saque', 'Fishing', p[0], 0.0, p[2], 0, 0.6)
    q = c.mundo(0, 2.6, 0)
    o.ponto(None, 'luz', 'TorchGlow', *q, 0, 9, 1.6, 1.5)


def terra(o):
    chao = Chao(o)
    chao.rua([(0, 54), (0, 30), (0, 5)], 7, 'estrada_terra', raio=3.0, nome='rua da vila')
    chao.portao(0, 54, 0, 7)
    chao.praca((-48.6, 48.6, -0.05, 8.6), 'areia', raio=3.0, nome='orla')
    chao.praca((9.0, 27.2, 29.6, 44.4), 'estrada_terra', raio=2.0, nome='estacionamento')
    chao.rua([(2, 37), (10, 37)], 6, 'estrada_terra', nome='entrada do estacionamento')
    chao.praca((-10.5, 11.4, 5.4), 'areia', nome='roda da fogueira')
    chao.trilha([(-2, 14), (-8, 12.6)], 2.6, 'estrada_terra', nome='caminho da fogueira')
    chao.trilha([(2, 16), (15, 15), (22, 12), (31.4, 11.5)], 3.2, 'estrada_terra', curva=6, solta=(1,), nome='caminho do estaleiro')
    chao.trilha([(-14, 10.5), (-24, 11.5), (-31.4, 9.2)], 2.0, 'terra', solta=(1,), nome='caminho do rancho')
    chao.trilha([(-2, 25.6), (-11.5, 25.6)], 2.2, 'estrada_terra', nome='caminho do campo')
    volta_ = [(math.sin(math.tau * i / 28) * 2.0, math.cos(math.tau * i / 28) * 2.0) for i in range(29)]
    chao.quadra(-22, 31, 24, 15, 0, 'terra', linhas=[[(-11.0, -6.6), (11.0, -6.6), (11.0, 6.6), (-11.0, 6.6), (-11.0, -6.6)], [(0, -6.6), (0, 6.6)], volta_, *[[(s * 11.0, -3), (s * 8.2, -3), (s * 8.2, 3), (s * 11.0, 3)] for s in (-1, 1)]], nome='campo')
    c = o.corpo('chegada', 0, 0, 0, 0, fora='ripa_crua', te=0.3, moderno=True)
    for s in (-1, 1):
        c.solido(s * 4.9 - 0.18, s * 4.9 + 0.18, 47.0, 47.36, -0.5, 5.4, 'WoodDark')
        c.solido(s * 4.9 - 0.32, s * 4.9 + 0.32, 46.86, 47.5, -0.5, 0.5, 'CastleStoneLight')
    c.solido(-5.6, 5.6, 47.04, 47.32, 5.4, 5.68, 'WoodDark')
    c.solido(-5.2, 5.2, 47.08, 47.28, 4.1, 4.28, 'WoodDark')
    letreiro(c, 'VILA DOS PESCADORES', 0, 4.84, 47.29, 0, 7.8, 0.94, 'ClothNavy', 'PlasterCream', 'QUEM CHEGA COM FOME SAI COM PEIXE', moldura='PlasterCream')

    def enfeita(b):
        for s in (-1, 1):
            with b.frame(s * 4.9, 5.68, 47.18, 0):
                b.k.tube((0, 0, 0), (0, 0.5, 0), 0.05, sides=6, color='WoodDark')
                for lado in (0, 180):
                    f = [(-0.6, 0.0), (-0.42, -0.17), (-0.2, -0.26), (0.1, -0.22), (0.35, -0.12), (0.7, -0.3), (0.62, 0.0), (0.7, 0.3), (0.35, 0.12), (0.1, 0.22), (-0.2, 0.26), (-0.42, 0.17)]
                    f = f if lado == 0 else [(-u, v) for u, v in f[::-1]]
                    with b.frame(0, 0.72, 0, lado):
                        b.k.pol([(u, v, 0.03) for u, v in f], 'LabTeal')
                        for (u0, v0), (u1, v1) in zip(f, f[1:] + f[:1]): b.k.quad((u1, v1, 0.03), (u0, v0, 0.03), (u0, v0, -0.001), (u1, v1, -0.001), 'LabTeal')
                        b.d.torneia([(0.045, 0.0), (0.04, 0.02), (0.0, 0.03)], 'EyeWhite', 8, (-0.4 if lado == 0 else 0.4, 0.06, 0.03))
    depois(c, enfeita)
    for s in (-1, 1): colar(o, (s * 4.9, 5.4, 47.2), (s * 5.4, 4.2, 38), 0.6)
    for s in (-1, 1): mastro(o, s * 5.4, 38, 0, 4.3)

    def riscos():
        bloco('terra_campo').k.blob((-20.9, 0.17, 31.8), 0.13, 'PlasterWhite', 2)
        k = bloco('terra_patio')
        for x0, z0, x1, z1 in ((8.6, 29.2, 27.6, 29.2), (27.6, 29.2, 27.6, 44.8), (27.6, 44.8, 8.6, 44.8)):
            k.k.tube((x0, 0.17, z0), (x1, 0.17, z1), 0.17, sides=7, color='LogLight')
            k.solido(min(x0, x1) - 0.15, 0, min(z0, z1) - 0.15, max(x0, x1) + 0.15, 0.33, max(z0, z1) + 0.15)
    o.depois.append(riscos)
    o.poe('pesca_trave', -33.5, 31, 90)
    o.poe('pesca_trave', -10.5, 31, -90)
    o.poe('banco', -22, 40.2, 180)
    o.poe('banco', -17, 40.2, 180)
    o.poe('fogueira', -11, 11, 0)
    for x, z, g in ((-11, 13.6, 180), (-13.8, 11, 90), (-8.4, 10.2, -80)): o.poe('banco', x, z, g)
    for x, z, g, i in ((-24.5, 4.6, 0, 0), (-20.6, 6.6, 8, 1), (-24.8, 8.4, -4, 1)): o.poe('pesca_varal_peixe', x, z, g, semente=i)
    o.poe('pesca_mesa_limpeza', -20.4, 3.0, 0)
    o.poe('pesca_casco_virado', 22.0, 7.6, 24, semente=0)
    o.poe('pesca_casco_virado', 25.8, 17.6, 80, semente=1)
    for nome, x, z, g, i in (('pesca_jangada', 11.4, 4.2, 196, 0), ('pesca_canoa', 6.6, 4.0, 172, 1), ('pesca_canoa', -7.0, 4.2, 186, 3), ('bote', 16.4, 3.4, 160, 1), ('bote', -30.0, 3.4, 200, 2), ('pesca_jangada', -14.6, 4.4, 168, 1)): o.poe(nome, x, z, g, semente=i)
    for x, z, i in ((-16.4, 14.6, 0), (-28.0, 14.2, 1), (6.4, 9.6, 2), (15.6, 11.6, 0), (30.6, 24.8, 1), (-43.2, 1.6, 2), (45.6, 1.0, 0), (7.4, 21.4, 3), (-6.6, 22.4, 1), (-40.0, 20.4, 0), (33.0, 34.6, 2), (-6.8, 42.6, 3), (28.6, -0.6, 3)): o.poe('pesca_coqueiro', x, z, i * 77 + x * 9, semente=i)
    o.poe('varal_roupa', -29.6, 19.0, 10, semente=1)
    o.poe('placa_madeira', 6.4, 27.2, 200)
    o.poe('com_banca_fruta', 8.4, 15.4, -90)
    o.poe('pesca_covo', 18.4, 4.6, 30)
    o.poe('armadilha_lagosta', 13.8, 5.4, 0)
    for x, z, g in ((5.2, 30, -90), (-5.2, 18, 90), (24.4, 1.6, 180), (-18.6, 1.2, 0), (-22, 22.4, 0), (-16, 40.0, 180), (28.2, 30.0, -90)): lanterna(o, x, z, 0.0, g)
    veiculo(o, 'carro', 13.0, 38.4, 20)
    veiculo(o, 'carro', 22.4, 34.6, -100)
    o.caixa(None, 'vila', 10.2, 18.2, -90, y=0.0)
    o.ponto(None, 'saque', 'Market', 6.6, 0.0, 13.2, 0, 0.6)
    o.ponto(None, 'saque', 'Camp', -9.4, 0.0, 13.0, 0, 0.6)
    o.ponto(None, 'saque', 'Fishing', -22.4, 0.0, 11.0, 0, 0.6)
    o.posto(-13.6, 7.6, 0, 'bicho')
    o.posto(19.0, 23.0, 0, 'bicho')
    o.posto(-22.0, 24.0, 0, 'bicho')


def colarDoMar(o):
    pontos = [(-49.8, -27.4), (-47.0, -36.0), (-40.6, -43.4), (-30.0, -48.6), None, (6.4, -50.6), (17.6, -49.4), (32.6, -44.8), (41.6, -38.4), (44.7, -30.05)]
    for p in pontos:
        if p: estaca(o, *p, marY + 4.0, 0.12, 0.0, 0.5)
    for a, c in zip(pontos, pontos[1:]):
        if a and c: colar(o, (a[0], marY + 3.9, a[1]), (c[0], marY + 3.9, c[1]), 0.7)
    colar(o, (1.05, 12.48, -39.05), (26, 5.2, -39), 1.6)


amarras = (
    ('pesca_canoa', (31.6, -29.4, 80, 0.2), (34.2, 0.9, -26.62)),
    ('pesca_canoa', (-33.8, -28.9, 95, 0.2), (-32.2, 1.1, -26.62)),
    ('bote', (-23.9, -41.2, 100, 0.25), None),
    ('pesca_canoa', (-45.0, -33.8, 60, 0.2), None),
    ('pesca_jangada', (13.4, -47.4, 40, 0.24), None),
    ('pesca_jangada', (-37.4, -38.6, -30, 0.24), None))


def poita(b, x, z):
    y = leito(x, z)
    b.d.tijolo(x - 0.22, y - 0.1, z - 0.22, x + 0.22, y + 0.26, z + 0.22, 'ConcreteDark')
    b.d.path([(x + math.cos(math.tau * i / 10) * 0.09, y + 0.32 + math.sin(math.tau * i / 10) * 0.09, z) for i in range(11)], 0.018, 5, 'MetalDark', (False, False))
    return y + 0.4


def atraca(b, a, destino):
    b.d.blob(tuple(a), 0.06, 'Rope', 1)
    if destino is None:
        c = Vector((a.x * 1.03, 0, a.z * 1.05))
        c.y = poita(b, c.x, c.z)
        cordaFina(b, tuple(a), tuple(c), 0.018, 'Rope', 0.12, 12, 'd')
        return
    x, y, z = destino
    with b.frame(x, y, z):
        b.d.tijolo(-0.11, 0, -0.045, 0.11, 0.02, 0.045, 'MetalDark')
        for u in (-0.06, 0.06): b.d.tube((u, 0.01, 0), (u, 0.085, 0), 0.02, sides=8, color='MetalDark')
        b.d.tube((-0.17, 0.09, 0), (0.17, 0.09, 0), 0.024, sides=8, color='MetalDark')
        b.d.path([(-0.1, 0.05, 0.04), (0.1, 0.115, -0.035), (0.13, 0.06, 0.03), (-0.1, 0.12, 0.03), (-0.13, 0.05, -0.03), (0.02, 0.1, -0.05)], 0.018, 5, 'Rope', (True, True), False)
    cordaFina(b, tuple(a), (x + 0.02, y + 0.1, z - 0.05), 0.02, 'Rope', min(0.7, (a - Vector(destino)).length * 0.09), 14, 'd')


def aguas(o):
    for nome, x, z, g, y, i in (('barco_pesca', 11.6, -37.0, 168, 0.75, 0), ('barco_pesca', 38.6, -37.4, 60, 0.75, 2), ('bote', 5.9, -35.2, 12, 0.25, 0), ('bote', -23.9, -41.2, 100, 0.25, 1), ('bote', 18.4, -29.2, 88, 0.25, 2), ('pesca_canoa', 31.6, -29.4, 80, 0.2, 0), ('pesca_canoa', -33.8, -28.9, 95, 0.2, 2), ('pesca_canoa', -45.0, -33.8, 60, 0.2, 3), ('pesca_jangada', 13.4, -47.4, 40, 0.24, 1), ('pesca_jangada', -37.4, -38.6, -30, 0.24, 0), ('boia_mar', 4.0, -53.0, 0, 0.45, 0), ('boia_mar', -31.6, -46.0, 0, 0.45, 1), ('boia_mar', 33.6, -46.4, 0, 0.45, 0)): o.poe(nome, x, z, g, y=marY - y, semente=i, livre='na água, fora de qualquer piso')

    for nome, x, z, g, y, lacos in (('barco_pesca', 11.6, -37.0, 168, 0.75, ((2, 11.25, 0.9, -26.72), (3, 13.55, 0.9, -26.72))), ('barco_pesca', 38.6, -37.4, 60, 0.75, ((1, 44.7, 0.9, -30.0, False), (3, 39.3, 0.9, -30.0))), ('bote', 5.9, -35.2, 12, 0.25, ((0, 7.4, 0.5, -29.84, False),)), ('bote', 18.4, -29.2, 88, 0.25, ((0, 20.25, 0.9, -26.72),))): amarra_barco(o, nome, x, marY - y, z, g, [(q, (a, b, c), 0.062, 0.62, *resto) for q, a, b, c, *resto in lacos], marY, 0.3)

    def cabos():
        for nome, (x, z, g, y), destino in amarras: atraca(bloco('cabos'), Vector(ponto_barco(nome, x, marY - y, z, g)), destino)
        b = bloco('cabos')
        fio = [(-40 + 22 * i / 21, marY + 0.02, -47.5 - 3.2 * math.sin(i / 21 * math.pi)) for i in range(22)]
        b.d.path(fio, 0.016, 4, 'Rope', (True, True), False)
        for i, q in enumerate(fio): b.k.blob(q, 0.15, ('JumpOrange', 'EyeWhite')[i % 2], 1)
        for x, y, z in (fio[0], fio[-1]): b.d.tube((x, y, z), (x, poita(b, x, z), z), 0.016, sides=4, color='Rope')
    o.depois.append(cabos)


def vila_pescadores():
    o = Vila('vila_pescadores', 'ILHA/', 'Vila dos Pescadores')
    o.agua, o.alcance, o.chao = marY, 62.0, leito
    praia(o)
    peixaria(o, -14.8, -16.6, 180, 0.5)
    rendeira(o, -13.5, -33.5, 0, 0.5)
    familia(o, -31.0, -16.0, 180, 1.1)
    pescador(o, -30.5, -35.2, 14, 1.1)
    contador(o, -42.5, -25.5, 1.1)
    armazem(o, 16.0, -16.5, 180, 0.9)
    escolinha(o, 31.0, -18.0, 180, 0.9)
    capela(o, 0, -43.1, 0, 0.9)
    casaBarco(o, -15.5, -45.35, 180, -1.95)
    passarelas(o)
    pracinha(o)
    bar(o)
    mirante(o)
    estaleiro(o)
    rancho(o)
    terra(o)
    aguas(o)
    colarDoMar(o)
    sitio(o, 'nivelado', 54, 14)
    mar(o, -orla, 104, 4, marY, 180)
    portao(o, 0, 54, 0, 8)
    ronda(o, *[(0, 0.05, z) for z in range(50, 3, -9)], (0, 0.1, -4), (0, 0.5, -14), (0, 0.5, -22), (-14, 0.5, -25.5), (-22, 0.5, -25.5), (-33, 1.1, -25.5), (14, 0.9, -25.5), (25, 0.9, -25.5), (36, 0.9, -25.5), (18, 0.05, 32), (-14, 0.05, 18), (24, 0.05, 3), (-22, 0.05, 1.5))
    o.vistas += [('chegada', (1.5, 1.9, 53), (0, 3, 30)), ('praia', (-3, 1.8, 14), (2, 2.5, -25)), ('praca', (-6.4, 2.2, -21), (5, 2.6, -32)), ('capela', (3, 2.2, -22), (0, 5, -43)), ('oeste', (-8.5, 2.2, -25.4), (-40, 3, -25.5)), ('leste', (9, 2.4, -25.6), (40, 4, -26)), ('mar', (6, 1.2, -96), (0, 3, -30)), ('mar_oeste', (-70, 3, -58), (-10, 2, -26)), ('mar_leste', (72, 4, -60), (15, 3, -26)), ('longe', (30, 8, -200), (0, 4, -20)), ('alto_mar', (45, 42, -92), (0, 0, -18)), ('alto_terra', (-42, 45, 72), (0, 0, -8)), ('vigia', (40.2, 12.3, -28.5), (0, 0, -28)), ('bar', (20, 1.6, -30), (26.5, 0.2, -39)), ('muamba', (-4.5, 1.4, -51.5), (-16, 0, -45.5)), ('estaleiro', (27, 1.8, 20), (38, 2.6, 10)), ('campo', (-8, 1.9, 24), (-24, 1, 32)), ('debaixo', (-6, -1.3, -21), (-24, -0.8, -18))]
    o.saque_nas_salas({'peixaria/salao': ('Market', 5), 'peixaria/gelo': ('Kitchen', 1), 'armazem/galpao': ('Fishing', 8), 'contador/roda': ('Military', 2), 'familia/sala': ('Living', 4), 'familia/casal': ('Bedroom', 3), 'familia/criancas': ('Bedroom', 2), 'rendeira/quarto': ('Bedroom', 2)})
    o.termina()


if 'vila_pescadores' in args() or not args(): vila_pescadores()
