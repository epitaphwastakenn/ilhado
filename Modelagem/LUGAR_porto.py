import sys
from LUGAR_porto_casas import *
from OFICINA_acervo_cidade_porto import *

aguaY, fundoY, caisY, beira, fimTerra = -2.2, -9.2, 0.1, -52.0, -43.0
ruas = [(-5, 5, 38, 110), (-104, 104, 30, 38), (-29, -22, -18, 30), (22, 29, -18, 30), (-98, 98, -26, -18), (-97, -90, -18, 30), (90, 97, -18, 30), (-70, 70, 78.5, 84.5), (-80, -70.5, 38, 58)]
limite = (-104, 104, -28, 110)
praca = (-22, 22, -18, 30)
bolsao = (8, 29.5, 64.5, 76)
patios = [(-8.32, -7.5, 40.5, 76), (-8.32, -7.5, 87, 103), (7.5, 8.2, 40.5, 64.5), (-60, -36, 40.5, 48.6), (13, 31, 40.5, 43), (45, 67, 40.5, 49.6), (31.5, 43.6, -8, 16), (-39.4, -31.5, -10, 22), (24, 38, 87, 88.6), (-56.5, -28, 87, 87.8), (43.5, 56.5, 87, 87.8), (10.5, 19.5, 92.5, 99.5)]
jardins = [(8, 18.5, 13, 24), (-18.5, -8, 13, 24), (8, 18.5, -13, -3)]
rebaixos = [(8.5, 13.5, 73, 78.5), (-104, -90, 27.4, 30.1), (56, 62, 38, 40.5), (76, 82, 27.5, 30), (-88, -82, 27.5, 30)]
escadinhas = [(-91.6, 1), (-56, 1), (-4.5, 1), (20.6, 1), (57.4, -1), (72, 1)]
passos, espelhoCais, pisoCais, largoCais = 26, 0.185, 0.34, 2.6
rampaCais = (82.0, 90.0, -44.5, -58.5)
pier = (40.0, 45.0, -88.0, beira - 0.03)
pecas = {
    'navio': (-46, -64.9, 10, 84, 18, 14, 'HullRed', 0), 'hospital': (-48, 62, 180, 38, 28, 12, 'PlasterWhite', 0), 'delegacia': (22, 52.5, 180, 22, 20, 8, 'PlasterSky', 0),
    'prefeitura': (56, 62, 180, 32, 26, 9, 'PlasterCream', 0), 'hotel': (56, 4, -90, 34, 26, 20, 'PlasterPink', 0), 'mercado': (-56, 6, 90, 28, 34, 10, 'PlasterOchre', 0),
    'sobrado_a': (-15, 50, 90, 14, 14, 9, 'PlasterMint', 0), 'sobrado_b': (-15, 95.5, 90, 14, 14, 9, 'PlasterPeach', 0), 'sobrado_c': (31, 95.2, 180, 14, 14, 9, 'PlasterSky', 0),
    'bar_do_cais': (12, -40, 0, 16, 12, 5, 'PaintGreen', caisY), 'armazem': (66, -40, 0, 32, 16, 9, 'Brick', caisY), 'capitania': (-31, -40, 0, 14, 12, 12, 'PlasterWhite', caisY), 'guindaste': (-14.5, -39.2, 180, 10, 9.4, 12, 'MechaYellow', caisY)}
casas = [('casa_a', -15.2, 68, 90), ('casa_c', -81.2, 10, -90), ('casa_d', 81.2, 10, 90), ('casa_c', 50, 93.4, 180), ('casa_d', -34, 93.9, 180), ('casa_a', -50, 93.4, 180), ('casa_b', 86, 48, 180), ('casa_a', 81.2, -7.5, 90), ('casa_b', -81.2, -7.5, -90), ('casa_c', -91, 47, 180)]


def arquivo(nome): return 'porto_' + nome if nome.startswith('casa_') or nome in ('armazem', 'capitania', 'guindaste') else nome


def junta(o):
    for nome, (x, z, yaw, w, d, h, cor, y) in pecas.items():
        o.peca(arquivo(nome), x, z, yaw, *((w, d) if nome not in ('navio', 'guindaste') else ()), y=y)
        o.ponto(None, 'marca', 'RoofTile', x, 0, z, yaw, w * 0.9, 0, d * 0.9)
    for i, (nome, x, z, yaw) in enumerate(casas):
        o.peca(arquivo(nome), x, z, yaw, 12, 12, y=0.0)
        o.ponto(None, 'marca', 'RoofTileDark', x, 0, z, yaw, 10, 0, 10)


def vaos():
    comp = (passos - 1) * pisoCais
    return [(x, x + comp, beira, beira + largoCais) if s > 0 else (x - comp, x, beira, beira + largoCais) for x, s in escadinhas] + [(*rampaCais[:2], beira, rampaCais[2])]


def altura(r, madeira=False):
    comp = (passos - 1) * pisoCais

    def chao(x, z):
        if z > -28: return r.altura(x, z)
        if pier[0] <= x <= pier[1] and pier[2] <= z <= beira or 36 <= x <= 49 and -88 <= z <= -77: return caisY if madeira else fundoY
        if z < beira or abs(x) > 92: return fundoY if z < fimTerra else 0.0
        for a, b, c, d in vaos():
            if a < x < b and c <= z < d: return fundoY
        return caisY if madeira else 0.0
    return chao


def degraus(b, x, z, yaw, w, n=passos, topo=caisY, e=espelhoCais, p=pisoCais, base=fundoY, patamar=0.0):
    with b.frame(x, topo, z, yaw):
        for i in range(1, n):
            y = -i * e
            molhado = topo + y < aguaY + 0.45
            b.k.tijolo(-w / 2, base - topo, (i - 1) * p, w / 2, y, i * p, 'ConcreteDark' if molhado else 'Concrete', sem='bt' if i > 1 else 'b')
            b.d.tijolo(-w / 2, y - 0.05, i * p - 0.05, w / 2, y + 0.006, i * p + 0.025, 'CastleStoneLight' if not molhado else 'MossRock', sem='bt')
        if patamar:
            b.k.tijolo(-w / 2, base - topo, -patamar, w / 2, -0.004, 0, 'Concrete', sem='b')
            b.solido(-w / 2, base - topo, -patamar, w / 2, 0, 0)
        L = (n - 1) * p
        b.casco([(u, v, s) for u in (-w / 2, w / 2) for v, s in ((-e, 0), (base - topo, 0), (-n * e + e, L), (base - topo, L))])


def cais(o):
    furos = vaos()
    xs, zs = unicos([-92, 92] + [v for q in furos for v in q[:2]]), unicos([beira, -28.0] + [v for q in furos for v in q[2:]])

    def faz():
        rng = random.Random(5)
        cheio = lambda x, z: -92 < x < 92 and beira < z < -28 and not any(a < x < b and c < z < d for a, b, c, d in furos)
        for a, b in zip(xs, xs[1:]):
            for c, d in zip(zs, zs[1:]):
                if not cheio((a + b) / 2, (c + d) / 2): continue
                bloco('cais_%d' % round((a + b) / 72)).solido(a, fundoY, c, b, caisY, d)
                nx, nz = max(1, round((b - a) / 4)), max(1, round((d - c) / 4))
                for i in range(nx):
                    for j in range(nz):
                        u0, u1, v0, v1 = a + (b - a) * i / nx, a + (b - a) * (i + 1) / nx, c + (d - c) * j / nz, c + (d - c) * (j + 1) / nz
                        bloco('cais_%d' % round((u0 + u1) / 72)).k.quad((u0, caisY, v0), (u0, caisY, v1), (u1, caisY, v1), (u1, caisY, v0), 'Concrete' if rng.random() > 0.22 else 'ConcreteDark')
                for lado, px, pz, p, q in (('s', (a + b) / 2, c - 0.05, (b, c), (a, c)), ('n', (a + b) / 2, d + 0.05, (a, d), (b, d)), ('o', a - 0.05, (c + d) / 2, (a, c), (a, d)), ('l', b + 0.05, (c + d) / 2, (b, d), (b, c))):
                    if cheio(px, pz) or lado == 'n' and d > -28.1: continue
                    n = max(1, round(math.hypot(p[0] - q[0], p[1] - q[1]) / 5))
                    for i in range(n):
                        f, g = [(p[0] + (q[0] - p[0]) * t / n, p[1] + (q[1] - p[1]) * t / n) for t in (i, i + 1)]
                        k = bloco('cais_%d' % round((f[0] + g[0]) / 72)).k
                        for y0, y1, cor in ((fundoY, aguaY - 0.4, 'ConcreteDark'), (aguaY - 0.4, aguaY + 0.12, 'MossRock'), (aguaY + 0.12, caisY - 0.35, 'Concrete'), (caisY - 0.35, caisY, 'CastleStoneLight')): k.quad((g[0], y0, g[1]), (g[0], y1, g[1]), (f[0], y1, f[1]), (f[0], y0, f[1]), cor)
        for x, s in escadinhas: degraus(bloco('cais_%d' % round(x / 36)), x + 0.01 * s, beira + largoCais / 2, 90 * s, largoCais - 0.04)
        b, (x0, x1, z0, z1) = bloco('cais_rampa'), (rampaCais[0] + 0.06, rampaCais[1] - 0.06, *rampaCais[2:])
        desce = lambda z: caisY - (z0 - z) * 0.285
        cortes = [z0 + (z1 - z0) * i / 6 for i in range(7)]
        for p, q in zip(cortes, cortes[1:]):
            b.k.quad((x0, desce(q), q), (x0, desce(p), p), (x1, desce(p), p), (x1, desce(q), q), 'Concrete' if desce(q) > aguaY else 'ConcreteDark')
            for x in (x0, x1): b.k.face([(x, desce(p), p), (x, desce(q), q), (x, fundoY, q), (x, fundoY, p)], 'ConcreteDark', both=True)
        b.k.face([(x0, desce(z1), z1), (x1, desce(z1), z1), (x1, fundoY, z1), (x0, fundoY, z1)], 'ConcreteDark', both=True)
        b.casco([(x, y, z) for x in (x0, x1) for z in (z0, z1) for y in (fundoY, desce(z))])
    o.depois.append(faz)


def pontao(o):
    def faz():
        x0, x1, z0, z1 = pier
        rng = random.Random(9)
        ret_ = [(x0, x1, -77.0, z1), (36.0, 49.0, z0, -77.0)]
        for i, (a, b, c, d) in enumerate(ret_):
            for s0 in range(0, math.ceil(d - c), 6):
                q, u0, u1 = bloco('pier_%d' % (s0 // 12 + i * 3)), c + s0, min(d, c + s0 + 6)
                n = round((u1 - u0) / 0.24)
                for j in range(n): q.k.tijolo(a - rng.uniform(0, 0.06), caisY - 0.07, u0 + (u1 - u0) * j / n + 0.008, b + rng.uniform(0, 0.06), caisY - rng.uniform(0, 0.012), u0 + (u1 - u0) * (j + 1) / n - 0.008, rng.choice(('PlankDark', 'DeadWood', 'PlankDark', 'WoodLight')))
                q.solido(a, caisY - 0.45, u0, b, caisY, u1)
                for u in (a + 0.3, (a + b) / 2, b - 0.3): q.k.tijolo(u - 0.11, caisY - 0.4, u0, u + 0.11, caisY - 0.08, u1, 'WoodDark')
                for u in (a + 0.3, b - 0.3):
                    q.k.tube((u, fundoY - 0.5, u0 + 0.6), (u, caisY - 0.1, u0 + 0.6), 0.19, 0.17, 8, 'WoodDark', (False, False))
                    q.solido(u - 0.15, fundoY, u0 + 0.45, u + 0.15, caisY - 0.4, u0 + 0.75)
                q.k.tijolo(a, caisY - 0.62, u0 + 0.48, b, caisY - 0.38, u0 + 0.72, 'WoodDark')
        degraus(bloco('pier_1'), x1 + 0.95, -58.0, 180, 1.9, patamar=1.5)
        degraus(bloco('pier_1'), x0 - 0.95, -69.5, 0, 1.9, patamar=1.5)
        degraus(bloco('pier_4'), 49.95, -86.5, 0, 1.9, patamar=1.5)
        for q, x, z in (('pier_1', x0 + 0.005, -69.5), ('pier_1', x1 - 0.275, -66.3), ('pier_4', 48.72, -86.5)):
            bloco(q).k.tijolo(x, fundoY, z, x + 0.27, caisY - 0.47, z + 8.3, 'ConcreteDark')
            bloco(q).solido(x, fundoY, z, x + 0.27, caisY - 0.46, z + 8.3)
    o.depois.append(faz)


def pinturas(r):
    for z0, z1 in ((39.5, 77), (86, 109)): r.faixa(0, z0, 0, z1, 0.14, 2.2, 2.6, 'ClothYellow')
    for x0, x1 in ((-103, -31), (-20, -7), (7, 20), (31, 103)): r.faixa(x0, 34, x1, 34, 0.14, 2.2, 2.6, 'ClothYellow')
    for x0, x1 in ((-88, -31), (-20, 20), (31, 88)): r.faixa(x0, -22, x1, -22, 0.14, 2.2, 2.6, 'ClothYellow')
    for x in (-25.5, 25.5, -93.5, 93.5): r.faixa(x, -16, x, 28, 0.12, 1.6, 2.4)
    for x0, x1 in ((-69, -7), (7, 69)): r.faixa(x0, 81.5, x1, 81.5, 0.12, 1.6, 2.4)
    for z in (41.8, 75.5, 87.5): r.pedestre(0, z, 9.4)
    for x in (-8.2, 8.2, -32.5, 32.5, -86.5, 86.5): r.pedestre(x, 34, 7.4, 'z')
    for x in (-19, 0, 19, -60, 60): r.pedestre(x, -22, 7.4, 'z')
    for x in (-25.5, 25.5):
        for z in (27, -15): r.pedestre(x, z, 6.4)


def livre(o, x, z, r=0.9): return not any(math.hypot(q.x - x, q.z - z) < r + max(q.p.w, q.p.d) / 2 for q in o.itens if q.tipo == 'peca' and q.corpo is None)


def luz_na_rua(o):
    linhas = [([(-5.9, z) for z in (45, 60, 75.6, 88, 104)], 90), ([(x, 39.0) for x in (-98, -84, -66, -47, -28, -10)], 180), ([(x, 39.0) for x in (10, 31, 50, 68, 88, 99)], 180), ([(x, -17.0) for x in (-86, -68, -48, -31.5)], 180), ([(x, -17.0) for x in (31.5, 50, 68, 86)], 180), ([(-97.9, z) for z in (-14, 6, 26)], 90), ([(97.9, z) for z in (-14, 6, 26)], -90), ([(x, 85.4) for x in (-62, -43.2, -26.6, -9.4)], 180), ([(x, 85.4) for x in (9.4, 26.6, 42, 58)], 180)]
    for pts, yaw in linhas:
        for i, (x, z) in enumerate(pts): o.poe('p_poste_rua', x, z, yaw, semente=int(i % 3 == 1), alcance=17.0, forca=9.0)
        rede_eletrica(o, pts, yaw)
    for x, z, yaw in ((-29.9, 3.0, 90), (29.9, 3.0, -90), (-80.9, 55.6, 90)): o.poe('p_poste_rua', x, z, yaw, alcance=17.0, forca=9.0)
    for x, z in ((10.0, 107.0), (11.3, 102.4)): o.ponto(None, 'luz', 'TorchGlow', x, 2.6, z, 0, 9, 4.0)
    for x, z in ((-20.6, -14), (-20.6, 6), (20.6, -14), (20.6, 6), (-6.3, -14.5), (6.3, -14.5), (-6.3, 11), (6.3, 11), (-6.3, 25.5), (6.3, 25.5), (-6.3, 0), (6.3, 0)): o.poe('p_poste_praca', x, z, alcance=11.0, forca=4.5)
    for x, z, g in ((-88, -29.2, 180), (-46, -29.2, 180), (-3.4, -33, 180), (27, -30, 180), (47.8, -50.6, 0), (88, -31, 180), (36.8, -77.8, 180), (-59.2, -45.0, 180)): o.poe('p_refletor_cais', x, z, g, y=caisY, alcance=24.0, forca=14.0, livre=z < -70)


def praca_viva(o):
    o.poe('chafariz', 0, 5.5, 0)
    c = o.corpo('coreto', -13.2, -8.0, 0, y=calcadaAlta, fora='p_branco', te=0.2)
    s = c.sala('coreto', -3.5, 3.5, -3.5, 3.5, 0.95, ceu=True, piso='xadrez')
    c.escada('fora', 'coreto', 0, 4.7, 's', 2.4, material='concreto', guarda='ferro')
    for pts in ([(-1.35, 3.4), (-3.4, 3.4), (-3.4, -3.4), (3.4, -3.4), (3.4, 3.4), (1.35, 3.4)],): c.guardas.append(('ferro', [[(x, 0.95, z) for x, z in pts]]))
    esteios(c, (-3.25, 3.25), (-3.25, 3.25), 0.95, 4.2, 0.13, 'PlasterWhite')
    for v in (-3.25, 3.25):
        c.solido(-3.5, 3.5, v - 0.13, v + 0.13, 4.2, 4.45, 'PaintGreen')
        c.solido(v - 0.13, v + 0.13, -3.5, 3.5, 4.2, 4.45, 'PaintGreen')
    c.chapeu(4.45, 2.1, 'telha_barro', 0.5)
    s.luz(0, 2.6, 0, 'TorchGlow', 10, 1.8)
    s.saque(1.8, -1.6, 'Outdoor')
    o.poe('p_ancora', 13.2, 3.2, 0)
    for x, z, g in ((-4.2, 5.5, 90), (4.2, 5.5, -90), (0, 9.7, 180), (-6.3, 5.6, 90), (6.3, 5.6, -90), (-6.3, 18.3, 90), (6.3, 18.3, -90), (6.3, -7.4, -90)): o.poe('p_banco_praca', x, z, g)
    for x, z in ((-7.2, 13.0), (7.2, 13.0), (-7.2, 23.8), (7.2, 23.8)): o.poe('p_lixeira_rua', x - 0.1 * (1 if x > 0 else -1), z)
    for i, (x, z) in enumerate(((-15.8, 16), (-10.6, 21.4), (15.6, 15.8), (10.8, 21.2), (15.4, -10.2), (11, -5.6))): o.poe('p_arvore_rua', x, z, i * 70, semente=(0, 1, 3, 0, 1, 2)[i], livre=True)
    for i, (x, z) in enumerate(((-20.4, 24), (-20.4, 15), (20.4, 24), (20.4, 15), (20.4, -4), (-3.6, -16.6), (3.6, -16.6), (12, -16.6), (-12, -16.6))): o.poe('p_coqueiro', x, z, i * 47, semente=i)
    for i, (x, z, g) in enumerate(((-3.6, 26.9, 0), (3.6, 26.9, 0), (-19.4, -1.6, 90), (19.4, 9.2, 90), (-17.4, 9, 0), (17.4, 9.4, 0))): o.poe('p_jardineira', x, z, g, semente=i)
    o.poe('p_banca_jornal', 13.5, 27.6, 180)
    o.poe('p_orelhao', 17.6, 28.2, 0, semente=0)
    o.poe('p_orelhao', -19, 28.4, 0, semente=1)
    o.poe('p_ponto_onibus', -11.5, 28.6, 0)
    o.poe('p_carrinho_coco', 9.2, -15.2, 180)
    for i, (x, z) in enumerate(((13.6, 10.2), (17.0, -14.9))): o.poe('p_mesa_guarda_sol', x, z, 0, semente=i)
    for x, z, g in ((12.0, 10.6, 100), (15.2, 10.0, -80), (15.2, -14.6, 100)): o.poe('p_cadeira_plastico', x, z, g, livre=True)
    o.depois.append(ondas)


def ondas():
    b, y = bloco('praca_desenho'), calcadaAlta + 0.013
    for z0, z1 in ((-14.5, 1.6), (9.8, 26.2)):
        n = round((z1 - z0) / 1.5)
        for i in range(n):
            z = z0 + (z1 - z0) * (i + 0.5) / n
            m = 14
            linha = lambda t, s: (-5.2 + 10.4 * t, y, z + math.sin(t * math.tau * 2) * 0.42 + s * 0.27)
            for q in range(m): b.d.quad(linha(q / m, -1), linha(q / m, 1), linha((q + 1) / m, 1), linha((q + 1) / m, -1), 'BasaltDark')
    for i in range(28):
        a, c = math.tau * i / 28, math.tau * (i + 1) / 28
        if i % 2: b.d.quad(*[(math.sin(t) * r, y, 5.5 + math.cos(t) * r) for t, r in ((a, 2.3), (a, 3.3), (c, 3.3), (c, 2.3))], 'BasaltDark')


def ruas_vivas(o, r):
    for x, z, g, nome, outra in ((7.0, 40.0, 0, 'AVENIDA CENTRAL', 'RUA DO MEIO'), (-7.0, 86.6, 0, 'AVENIDA CENTRAL', 'RUA DE CIMA'), (-21.4, -17.4, 0, 'RUA DA ORLA', 'PRAÇA DO CORETO'), (89.4, 29.4, 90, 'RUA LESTE', 'RUA DO MEIO'), (-89.4, 29.4, 90, 'RUA OESTE', 'RUA DO MEIO')): o.poe('p_placa_rua', x, z, g, rua=nome, outra=outra)
    for x, z, g, i in ((5.5, 107, 0, 1), (-98.4, 38.6, -90, 1), (98.4, 29.4, 90, 1), (-7.2, 77.8, 90, 0), (7.2, 85.2, -90, 0), (30.2, 27.9, 0, 0), (-30.2, -15.8, 180, 0)): o.poe('p_placa_pare', x, z, g, semente=i)
    for x, z, g in ((5.8, 38.6, 180), (-5.8, 29.4, 0)): o.poe('p_semaforo', x, z, g)
    for x, z in ((6.9, 58.6), (-6.9, 30 - 1.2), (-31, 39.8), (57.6, 28.6), (-88.9, -10), (88.9, 20)): o.poe('p_hidrante', x, z)
    for i, (x, z, g) in enumerate(((3.6, 54, 3), (-3.7, 92, 184), (62, 36.95, 88), (-50, 31.05, -94), (-27.95, 4, 178), (27.95, -9, 3), (70, -24.95, 91), (-60, -19.05, -88), (95.95, 2, 181), (-24, 83.4, 86), (36, 79.55, -88), (-74.2, 55, 178), (-78, 44, 0))): o.poe('p_carcaca_carro', x, z, g, semente=i)
    for tipo, x, z, g in (('carro', -78, 51, 0), ('carro', 23.05, 12, 180), ('viatura', 13.4, 70.4, 180), ('viatura', 18.4, 70.4, 180), ('carro', 48.5, 79.6, -90), ('picape', 34.5, -40, 20), ('carro', -40, -24.95, 90), ('jipe', 95.9, 22, 180)): o.ponto(None, 'veiculo', tipo, x, o.terreno(x, z) + 0.05, z, g)
    for i, (x, z, g) in enumerate(((-31.2, 28.7, 0), (31, 40, 0), (8.6, 63.6, 0), (-30.4, 14, 0), (30.4, -14, 0), (-88.6, 1.6, 0), (88.7, 1.8, 0), (-42, 86.2, 0), (42, 86.2, 0), (-7.75, 60.2, 0), (68, -27, 0))): o.poe('p_saco_lixo', x, z, g + i * 40, semente=i)
    for x, z, g, i in ((-78, 27.0, 0, 0), (26.6, 74.6, 0, 1), (88.7, -14.6, 90, 1)): o.poe('p_cacamba', x, z, g, semente=i, livre=True)
    for x, z, i in ((-8.7, 59.4, 0), (9.8, 90.6, 2), (-8.9, 105.6, 1), (27.6, 88.4, 2), (-27.6, 88.4, 0), (-42, 91.4, 1), (41.2, 91.6, 3), (-59.6, 91.4, 0), (-24.5, 101.6, 2), (24.5, 102.2, 0), (41.5, 101.8, 2), (60.6, 90.4, 1), (-81.5, 1.4, 0), (81.5, 1.4, 3), (77, 55, 2), (-84, 56, 0), (38, 47, 1), (-68.8, 72, 2), (-28, 70, 0)): o.poe('p_arvore_rua', x, z, x * 7, semente=i, livre=True)
    for i, (x, z) in enumerate(((-97.8, 16), (-97.8, -4), (97.8, 16), (97.8, -4), (-58, -27.0), (-20, -27.0), (30, -27.0), (48, -27.0), (84, -27.0), (-76, -27.0), (-38, -27.0), (6, -27.0), (6.6, 108.4), (-6.6, 108.4))): o.poe('p_coqueiro', x, z, i * 61, semente=i)
    for x, z, g in ((6.7, 49, -90), (-6.7, 71.5, 90), (52, 28.9, 0), (-56, -27.2, 0), (14, -27.2, 0), (40, -27.2, 0), (70, 39.8, 180)): o.poe('p_banco_concreto', x, z, g)
    for x, z, i in ((6.8, 45.4, 0), (-6.8, 66.4, 1), (33, 28.8, 0), (-33.5, -16.4, 1), (60, 86.2, 0)): o.poe('p_lixeira_rua', x, z, semente=i)
    for i, (x, z, g) in enumerate(((-101.5, 31.3, 80), (-99, 36.6, 100), (-96.6, 31.2, 95))): o.poe('barreira_concreto', x, z, g + 90 if i == 1 else g)
    for x, z in ((-95.4, 32.6), (-97.6, 35.4), (-3.0, 98), (-1.6, 99.4), (3.4, 71)): o.poe('cone', x, z)


def boas_vindas(o):
    o.poe('p_ancora', 15, 96, -25)
    for x, z, g, i in ((11.8, 98.4, 45, 0), (18.2, 98.4, -45, 1), (11.8, 93.6, 0, 2), (18.2, 93.6, 0, 0)): o.poe('p_jardineira', x, z, g, semente=i)
    for x, z in ((9.4, 101.5), (21.2, 100.5), (21.4, 90.5)): o.poe('p_coqueiro', x, z, x * 30, semente=2)
    o.poe('p_banco_praca', 15, 93.4, 0)

    def placa():
        b = bloco('boas_vindas')
        with b.frame(10.6, 0, 104.6, 18):
            for x in (-2.5, 2.5): b.k.quina(x - 0.16, -0.3, -0.16, x + 0.16, 2.5, 0.16, 'PlasterWhite')
            b.k.quina(-2.9, 0.7, -0.12, 2.9, 2.3, 0.12, 'ClothNavy')
            b.solido(-2.9, -0.3, -0.16, 2.9, 2.5, 0.16)
            for g in (0, 180):
                with b.frame(0, 0, 0, g):
                    escrita(b, 'PORTO COQUEIRO', 0, 1.72, 0.126, 0, 0.46, 'EyeWhite', largura=4.4)
                    escrita(b, 'SEJA BEM-VINDO', 0, 1.1, 0.126, 0, 0.26, 'ClothYellow')
    o.depois.append(placa)


def quintais(o):
    def muro_baixo(x0, z0, x1, z1, h=1.15, cor='PlasterWhite'):
        def faz():
            L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
            b = bloco('muros_%d_%d' % (round(x0 / 40), round(z0 / 40)))
            with b.frame(x0, 0, z0, yaw):
                b.k.quina(-0.1, -0.4, 0.3, 0.1, h, L - 0.3, cor, 'b', None, 0)
                b.d.quina(-0.125, -0.1, 0.31, 0.125, 0.26, L - 0.31, 'ConcreteDark', 'b', None, 0)
                b.d.quina(-0.15, h, 0.31, 0.15, h + 0.08, L - 0.31, 'Concrete', '', None, 0)
                for v in (0.17, L - 0.17):
                    b.k.quina(-0.17, -0.4, v - 0.17, 0.17, h + 0.24, v + 0.17, cor, 'b', None, 0)
                    b.d.quina(-0.22, h + 0.24, v - 0.22, 0.22, h + 0.33, v + 0.22, 'PlasterWhite', '', None, 0)
                b.solido(-0.12, -0.4, 0, 0.12, h + 0.08, L)
        o.depois.append(faz)

    def portao_ferro(x, z, w, yaw):
        def faz():
            b = bloco('muros_%d_%d' % (round(x / 40), round(z / 40)))
            with b.frame(x, 0, z, yaw):
                for y in (0.16, 0.62, 1.12): b.d.tijolo(0, y, -0.018, w, y + 0.04, 0.018, 'MetalDark')
                for i in range(8): b.d.tijolo(w * i / 7 - 0.012, 0.1, -0.012, w * i / 7 + 0.012, 1.24 + 0.1 * math.sin(math.pi * i / 7), 0.012, 'MetalDark')
        o.depois.append(faz)
    for x0, x1, cor in ((-44.1, -42.6, 'PlasterMint'), (-41.2, -39.6, 'PlasterMint'), (38.1, 41.4, 'PlasterPink'), (42.8, 44.2, 'PlasterPink'), (-27.8, -24.5, 'PlasterSky')): muro_baixo(x0, 87.5, x1, 87.5, cor=cor)
    portao_ferro(-42.58, 87.62, 1.2, -78)
    portao_ferro(41.42, 87.62, 1.2, -78)
    for s, cor in ((-1, 'PlasterMint'), (1, 'PlasterOchre')):
        muro_baixo(s * 87.1, -1.2, s * 87.1, 0.7, cor=cor)
        muro_baixo(s * 87.1, 2.2, s * 87.1, 3.8, cor=cor)
        muro_baixo(s * 74.8, -1.2, s * 74.8, 3.8, cor=cor)
        varal_roupa(o, (s * 78.4, -1.6), (s * 78.4, 4.2), 2.9, 3 + s)
        o.poe('tambor', s * 76.0, -0.4)
        o.ponto(None, 'saque', 'Outdoor', s * 79.6, 0.0, 2.6, 0, 0.6)
    for x in (-42, 42): varal_roupa(o, (x - 2.2, 95.5), (x + 2.2, 95.5), 2.9, int(x) + 50)


def cais_vivo(o):
    conteineres = [(-85, -31.2, 0, 0, 0), (-78.4, -31.2, 0, 1, 1), (-85, -31.2, 0, 2, 2), (-69.6, -31.2, 0, 3, 0), (-63.2, -31.2, 0, 4, 1), (-88.6, -38.4, 90, 5, 0), (-81, -36.6, 0, 1, 0), (-74.3, -38.4, 90, 0, 0), (-66.5, -36.3, 0, 3, 0), (-66.5, -36.3, 0, 1, 2), (-81.5, -41.8, 180, 4, 0), (-68.5, -41.8, 180, 2, 1), (-60.4, -39.6, 90, 5, 0), (-54.6, -33.2, 0, 0, 0), (-54.6, -33.2, 0, 4, 2), (-54.0, -42.2, 0, 2, 0)]
    for x, z, g, i, tipo in conteineres: o.poe('p_conteiner_aberto' if tipo == 1 else 'p_conteiner', x, z, g, y=caisY + (2.6 if tipo == 2 else 0.0), semente=i, livre=tipo > 0)
    o.ponto(None, 'saque', 'Tools', -79.2, caisY + 0.02, -31.2, 0, 0.6)
    o.ponto(None, 'saque', 'General', -64.2, caisY + 0.02, -31.2, 0, 0.6)
    o.ponto(None, 'caixa', 'militar', -70.0, caisY + 0.18, -41.8, 90, 1, 1, 1)
    o.ponto(None, 'saque', 'General', -77.6, caisY, -39.4, 0, 0.6)
    o.ponto(None, 'saque', 'Military', -57.6, caisY, -36.4, 0, 0.6)
    for x in (-82, -45, -24, 5, 12, 30.4, 36.5, 46.4, 66, 70.8): o.poe('p_amarrador', x, -51.4, x * 9, y=caisY)
    barcos = [(11.5, -54.9, 90, 0), (64, -54.9, -90, 1), (35.2, -72.0, 4, 2), (47.4, -72.4, 180, 0)]
    for x, z, g, i in barcos: o.poe('p_barco_pesca', x, z, g, y=aguaY - 0.62, semente=i, livre=True)
    for (x0, y0, z0), (x1, y1, z1) in (((8.0, -0.8, -53.6), (12, 0.35, -51.4)), ((60.4, -0.8, -53.6), (66, 0.35, -51.4))): fio(o, (x0, y0, z0), (x1, y1, z1), 0.25, 0.03, 'Rope', 'cabos')
    o.poe('barco_pequeno', 85.6, -40.6, 20, y=caisY)
    o.poe('barco_virado', 88.0, -38.6, 10, y=caisY)
    for x, z, g in ((22.4, -31.4, 0), (26.0, -33.0, 25), (31.0, -30.8, 0), (87.6, -34.6, 90)): o.poe('rede_pesca', x, z, g, y=caisY)
    for i, (x, z, g) in enumerate(((24.0, -36.2, 0), (25.1, -36.4, 0), (24.4, -37.6, 90), (39.0, -47.0, 10), (46.6, -48.0, 80), (30, -47.4, 0))): o.poe('p_caixote_peixe', x, z, g, y=caisY, semente=i)
    for x, z in ((34.6, -47.4), (28.8, -36.0), (-22, -44.4), (-43.4, -44.6)): o.poe('p_corda_rolo', x, z, y=caisY)
    for x, z, n, g in ((40.0, -34.0, 'pallet_sacos', 0), (42.0, -34.4, 'tambores_pallet', 10), (-46.6, -31.2, 'tambores_pallet', 0), (-44.8, -31.4, 'pallet_sacos', 0), (-6.4, -31.0, 'bobina_cabo', 0), (-21.6, -31.6, 'empilhadeira', 200), (43.4, -38.2, 'tambores_pallet', 40), (48.0, -36, 'tambor', 0), (48.0, -36.9, 'tambor', 0)): o.poe(n, x, z, g, y=caisY)
    for x, z, g in ((-47.4, -36.4, 60), (-50.0, -37.8, 10), (-40.6, -45.0, 100)): o.poe('caixote', x, z, g, y=caisY)
    for x, z, g in ((27, -40, 0), (44.4, -44, 0), (-49, -44.6, 0)): o.ponto(None, 'saque', 'Fishing' if x > 0 else 'General', x, caisY, z, g, 0.6)
    for x, z, g, quem in ((-71, -44.6, 0, 'guarda'), (-44, -37.6, 0, 'guarda'), (32, -34, 0, 'guarda'), (0.5, -29.6, 0, 'guarda'), (87, -29.6, 0, 'bicho'), (-94.6, 39.0, -90, 'guarda')): o.posto(x, z, g, quem, 16)
    for x, z, tag in ((-3.5, 8.6, 'Outdoor'), (3.2, 14.6, 'Outdoor'), (14.6, 12.4, 'Outdoor'), (-16.6, 26.2, 'Outdoor'), (16.2, -8.6, 'Outdoor'), (-70, 41.5, 'Garage'), (14.8, 74.0, 'Garage'), (24.6, 67.0, 'Garage'), (22.4, -35.4, 'Fishing'), (32.4, -31.8, 'Fishing'), (38.6, -36.4, 'Fishing'), (43.8, -86.2, 'Fishing'), (47.0, -81.4, 'Fishing'), (87.4, -32.6, 'Fishing'), (-42.6, -33.2, 'Tools'), (-6.2, -33.6, 'Tools'), (-83.2, -33.8, 'General'), (-71.0, -34.0, 'General'), (-57.8, -44.6, 'General'), (15.0, 98.2, 'Outdoor')): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6)
    o.ponto(None, 'marca', 'Concrete', 0, 0, -40, 0, 184, 0, 24)
    casinha(o)


def casinha(o):
    c = o.corpo('casinha', 40.1, -83.6, 0, y=caisY, fora='p_tabua_verde', te=0.32, moderno=True, alto=True)
    s = c.sala('casinha', -2.5, 2.5, -2.4, 2.4, 0.14, 2.7, piso='tabua', parede='tabua', teto='PlankDark', cobre=0.3, laje=0.2)
    c.telhado(-2.5, 2.5, -2.4, 2.4, 3.2, 1.3, 'x', 'telha_barro', 0.35)
    c.porta('casinha', 'fora', 'l', 0.6, 1.3, 2.4)
    c.janela('casinha', 's', 0, 2.0, 1.2)
    c.janela('casinha', 'n', 0.6, 1.4, 1.1)
    c.janela('casinha', 'o', 0, 1.4, 1.1)
    s.encosta('mesa_escritorio', 's', -0.2)
    s.canto('p_corda_rolo', 'no')
    s.canto('barril', 'so', 'o')
    s.teto('lampada_gaiola', 0, 0, cor='TorchGlow', alcance=8, forca=1.6)
    s.saque(1.0, -0.8, 'Fishing')
    o.caixa(s, 'mercado', -1.75, 0.6, 90)
    o.poe('rede_pesca', 46.6, -87.2, 0, y=caisY, livre=True)
    o.poe('p_caixote_peixe', 47.6, -78.2, 0, y=caisY, livre=True)
    o.poe('banco', 44.6, -87.0, 0, y=caisY, livre=True)


def verde(o, r):
    lotes = [(x, z, *((w, d) if yaw % 180 == 0 else (d, w))) for x, z, yaw, w, d, *_ in pecas.values()] + [(x, z, 12, 12) for _, x, z, _ in casas]
    perto = lambda x, z, m: any(abs(x - a) < w / 2 + m and abs(z - c) < d / 2 + m for a, c, w, d in lotes)

    def chega(x, z):
        for px, pz, g, meia in ((0, 110, 0, 8), (104, 34, 90, 7), (-104, 34, -90, 7), (70, 81.5, 62, 7), (-70, 81.5, -62, 7)):
            sx, sz = math.sin(math.radians(g)), math.cos(math.radians(g))
            if (x - px) * sx + (z - pz) * sz > -2.5 and abs((x - px) * sz - (z - pz) * sx) < meia + max(0.0, (x - px) * sx + (z - pz) * sz) * 0.12: return True
        return False

    def grama(x, z, m=0.0): return -103 < x < 103 and -17 < z < 107 and not chega(x, z) and all(r.em(x + a, z + c) == 0 for a in (-m, m) for c in (-m, m))

    def lugar(x, z): return bloco('verde_%d_%d' % (round(x / 28), round(z / 28)))

    def moita(b, x, z, s, i, flor=None):
        rng = random.Random(i)
        cores = (('LeafMid', 'BushGreen', 'LeafDark'), ('JungleGrass', 'LeafMid', 'JungleGrassDark'), ('BushGreen', 'LeafDark', 'JungleGrassDark'))[i % 3]
        for q in range(3):
            a = q * 2.1 + i
            y = s * rng.uniform(0.42, 0.6)
            b.d.blob((x + math.sin(a) * s * 0.42, y * 0.62, z + math.cos(a) * s * 0.42), (s * 0.62, y, s * 0.62), lambda d, q=q: cores[q % 2] if d.y > -0.1 else cores[2], 1 if q == 0 else 0, 0.2, i * 7 + q)
        for _ in range(9 if flor else 0):
            a, e = rng.uniform(0, math.tau), rng.uniform(0.3, 1.2)
            b.d.blob((x + math.sin(a) * math.cos(e) * s * 0.95, s * (0.35 + 0.62 * math.sin(e)), z + math.cos(a) * math.cos(e) * s * 0.95), 0.06, flor, 0, 0, q)

    def tufo(b, x, z, rng, alto):
        for _ in range(5):
            a, h = rng.uniform(0, math.tau), alto * rng.uniform(0.6, 1.25)
            ux, uz = math.cos(a), math.sin(a)
            px, pz = x + ux * 0.07, z + uz * 0.07
            pts = [(px - uz * 0.035, -0.02, pz + ux * 0.035), (px + uz * 0.035, -0.02, pz - ux * 0.035), (px + ux * h * 0.45, h, pz + uz * h * 0.45)]
            cor = rng.choice(('GrassMid', 'JungleGrass', 'GrassMid', 'MeadowGrass'))
            b.d.tri(*pts, cor)
            b.d.tri(pts[1], pts[0], pts[2], cor)

    def faz():
        rng = random.Random(23)
        itens = [(q.x, q.z, max(q.p.w, q.p.d) / 2) for q in o.itens if q.corpo is None and not q.nome.startswith('peca ')]
        vago = lambda x, z, m: all(math.hypot(x - a, z - c) > m + s for a, c, s in itens)
        postas = []
        for i in range(5200):
            x, z = rng.uniform(-103, 103), rng.uniform(-17, 107)
            if not grama(x, z, 0.12) or perto(x, z, -0.35): continue
            sorte = rng.random()
            if sorte < 0.055 and grama(x, z, 0.6) and not perto(x, z, 0.5) and vago(x, z, 0.8) and all(math.hypot(x - a, z - c) > 4 for a, c in postas):
                postas.append((x, z))
                moita(lugar(x, z), x, z, rng.uniform(0.42, 0.62), i, rng.choice((None, 'BlossomPink', 'BlossomYellow', 'White')))
            elif sorte < 0.11:
                cor = rng.choice(('White', 'BlossomYellow', 'BlossomPink', 'ClothOrange'))
                for _ in range(4):
                    a, c = x + rng.uniform(-0.5, 0.5), z + rng.uniform(-0.5, 0.5)
                    if not grama(a, c, 0.05): continue
                    b, h = lugar(a, c), rng.uniform(0.16, 0.3)
                    b.d.tijolo(a - 0.008, -0.02, c - 0.008, a + 0.008, h, c + 0.008, 'JungleGrass', sem='bt')
                    b.d.blob((a, h, c), (0.055, 0.035, 0.055), cor, 0, 0, i)
            else: tufo(lugar(x, z), x, z, rng, 0.3 if sorte < 0.8 else 0.46)
        for x0, z0, x1, z1 in ((67.8, 41.4, 73.6, 41.4), (40.6, 41.4, 44.2, 41.4), (42.0, 75.9, 70.0, 75.9), (-73.9, -8.6, -73.9, 9.6), (-73.9, 15.2, -73.9, 21.4), (-66.6, 41.4, -61.0, 41.4), (-35.0, 41.4, -24.0, 41.4), (74.0, 10.0, 74.0, 15.6)):
            L = math.hypot(x1 - x0, z1 - z0)
            for i in range(max(2, round(L / 0.78))):
                x, z = x0 + (x1 - x0) * i * 0.78 / L, z0 + (z1 - z0) * i * 0.78 / L
                if grama(x, z, 0.3) and vago(x, z, 0.4): lugar(x, z).d.blob((x, 0.36, z), (0.5, 0.44 + 0.05 * (i % 3), 0.5), lambda d, i=i: ('BushGreen', 'LeafMid')[i % 2] if d.y > -0.2 else 'LeafDark', 1, 0.2, i)
    o.depois.append(faz)


def fim_de_rua(o, lado):
    def faz():
        b, rng = bloco('fim_%d' % lado), random.Random(40 + lado)
        n, x0 = 9, 104 * lado
        borda = [(x0 + lado * (1.6 + 2.6 * math.sin(math.pi * (i + 0.5) / n) + rng.uniform(-0.5, 0.7)), 29.0 + 10.0 * i / (n - 1)) for i in range(n)]
        for (xa, za), (xb, zb) in zip(borda, borda[1:]):
            q = [(x0 - lado * 0.05, 0.022, za), (xa, 0.004, za), (xb, 0.004, zb), (x0 - lado * 0.05, 0.022, zb)]
            b.k.quad(*(q[::-1] if lado > 0 else q), 'Gravel')
        for i in range(26):
            z = rng.uniform(29.4, 38.6)
            x, s = x0 + lado * rng.uniform(0.2, 3.8), rng.uniform(0.05, 0.14)
            b.d.blob((x, s * 0.3, z), (s, s * 0.6, s), rng.choice(('StoneDust', 'Concrete', 'RockMid')), 0, 0.2, i)
        for z in (29.1, 38.9):
            b.k.torneia([(0.11, -0.3), (0.11, 0.78), (0.07, 0.86), (0.0, 0.87)], 'Concrete', 8, (x0 - lado * 0.3, 0, z))
            b.d.torneia([(0.115, 0.56), (0.115, 0.7)], 'Hazard', 8, (x0 - lado * 0.3, 0, z))
            b.solido(x0 - lado * 0.3 - 0.1, -0.3, z - 0.1, x0 - lado * 0.3 + 0.1, 0.86, z + 0.1)
    o.depois.append(faz)


def rondas(o, r):
    pontos = [(s * 6.6, z) for s in (-1, 1) for z in range(42, 108, 9) if not 76 < z < 87] + [(x, z) for z in (28.6, 39.6) for x in range(-86, 87, 10) if r.em(x, z) == 2] + [(x, -27.0) for x in range(-90, 91, 11)] + [(x, -16.8) for x in range(-86, 87, 10) if r.em(x, -16.8) == 2]
    pontos += [(s * x, z) for s in (-1, 1) for x in (20.6, 30.4, 88.8) for z in (-8, 1, 10, 19)] + [(x, 85.8) for x in range(-60, 61, 10) if r.em(x, 85.8) == 2]
    ronda(o, *[(x, r.altura(x, z), z) for x, z in pontos if livre(o, x, z)])


def porto():
    o = Obra('porto', 'ILHA/', 'Porto Coqueiro')
    o.agua, o.alcance = aguaY, 120.0
    r = Ruas(o, ruas, limite, (praca, bolsao, *patios), rebaixos, jardins)
    o.chao = altura(r, True)
    r.desenha()
    pinturas(r)
    cais(o)
    pontao(o)
    junta(o)
    luz_na_rua(o)
    praca_viva(o)
    ruas_vivas(o, r)
    boas_vindas(o)
    quintais(o)
    verde(o, r)
    cais_vivo(o)
    rondas(o, r)
    o.depois.append(lambda: setattr(o, 'chao', altura(r)))
    sitio(o, 'nivelado', 116, 16)
    mar(o, -fimTerra, 184, 7, aguaY, 180)

    for lado in (-1, 1): fim_de_rua(o, lado)
    portao(o, 0, 110, 0, 10)
    portao(o, 104, 34, 90, 8, 'leste')
    portao(o, -104, 34, -90, 8, 'oeste')
    portao(o, 70, 81.5, 62, 6.5, 'nordeste')
    portao(o, -70, 81.5, -62, 6.5, 'noroeste')
    o.ponto(None, 'vista', 'chegada', 2.5, 1.8, 104, 183)
    o.vistas += [('chegada', (2.5, 1.9, 108), (4, 7, 0)), ('chegada_larga', (2.5, 5, 138), (8, 6, 30), 17), ('escadinha', (-1, 1.8, -47), (0, -2.4, -52)), ('nado', (24, -1.9, -58), (23, -1.6, -50)), ('pier_', (43, 1.8, -53), (42, 1.6, -84)), ('hotel', (32, 1.8, -12), (50, 8, 4)), ('guindaste', (-1, 1.8, -29), (-15, 11, -42)), ('labirinto', (-76.8, 1.8, -33.6), (-60, 1.4, -39)), ('rua_leste', (89, 1.8, 26), (92, 2.4, -10)), ('rua_cima', (60, 1.8, 82), (0, 3, 84)), ('hospital', (-24, 1.8, 41), (-50, 5, 56)), ('patio_policia', (29, 2, 77), (14, 1, 66)), ('avenida', (-6.5, 1.9, 58), (3, 5, 0)), ('mar', (10, 6, -115), (0, 6, 0)), ('cais_leste', (90, 2, -30), (0, 3, -46)), ('cais_oeste', (-90, 2, -34), (0, 4, -42)), ('alto_mar', (60, 60, -140), (0, 0, 10)), ('alto_norte', (-50, 65, 150), (0, 0, 10)), ('planta', (0.5, 215, 5), (0, 0, 5)), ('orla', (-84, 2, -24), (0, 5, -10)), ('praca', (-18, 1.9, 26), (12, 3, -14))]
    o.termina()


if 'porto' in args() or not args(): porto()
