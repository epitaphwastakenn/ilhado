from OFICINA_rua import *
from OFICINA_mapas import *

aguaY, fundoY, caisY, beira, fimTerra = -2.2, -9.2, 0.1, -52.0, -43.0
ruas = [(-5, 5, 38, 110), (-104, 104, 30, 38), (-29, -22, -18, 30), (22, 29, -18, 30), (-98, 98, -26, -18), (-97, -90, -18, 30), (90, 97, -18, 30), (-66, 66, 78.5, 84.5)]
limite = (-104, 104, -28, 110)
praca = (-22, 22, -18, 30)
bolsao = (8, 29.5, 64.5, 76)
rebaixos = [(8.5, 13.5, 73, 78.5), (-104, -90, 27.4, 30.1), (56, 62, 38, 40.5), (-78, -72, 38, 40.5), (76, 82, 27.5, 30), (-88, -82, 27.5, 30)]
escadinhas = [(-91.5, 1), (-62, 1), (-33, 1), (-4.5, 1), (20, 1), (56, -1), (72, 1)]
passos, espelhoCais, pisoCais, largoCais = 20, 0.19, 0.34, 2.4
rampaCais = (81.5, 90.0, -44.5, -58.5)
pier = (40.0, 45.0, -88.0, beira)
pecas = {
    'navio': (-46, -70, 10, 84, 18, 14, 'HullRed', aguaY), 'hospital': (-48, 62, 180, 38, 28, 12, 'PlasterWhite', 0), 'delegacia': (22, 52.5, 180, 22, 20, 8, 'PlasterSky', 0),
    'prefeitura': (56, 62, 180, 32, 26, 9, 'PlasterCream', 0), 'hotel': (56, 4, -90, 34, 26, 20, 'PlasterPink', 0), 'mercado': (-56, 6, 90, 28, 34, 10, 'PlasterOchre', 0),
    'sobrado_a': (-15, 50, 90, 14, 14, 9, 'PlasterMint', 0), 'sobrado_b': (-15, 95.5, 90, 14, 14, 9, 'PlasterPeach', 0), 'sobrado_c': (15, 95.5, -90, 14, 14, 9, 'PlasterSky', 0),
    'bar_do_cais': (12, -40, 0, 16, 12, 5, 'PaintGreen', caisY), 'armazem': (66, -40, 0, 32, 16, 9, 'Brick', caisY), 'capitania': (-14, -40, 0, 14, 12, 12, 'PlasterWhite', caisY)}
casas = [('casa_a', -15.2, 68, 90), ('casa_b', 34, 93.5, 180), ('casa_c', -83, 10, -90), ('casa_d', 83, 10, 90), ('casa_c', 50, 92.5, 180), ('casa_d', -34, 93.5, 180), ('casa_a', -50, 92.5, 180), ('casa_b', 86, 48, 180), ('casa_a', 82, -8, 90), ('casa_b', -82, -8, -90), ('casa_c', -86, 48, 180)]


def existe(nome): return os.path.exists(os.path.join(root, 'Assets', 'Ilhado', 'Modelos', 'ILHA', nome + '.bytes'))


def junta(o):
    for nome, (x, z, yaw, w, d, h, cor, y) in pecas.items():
        if existe(nome): o.peca(nome, x, z, yaw, w, d, y=y)
        else: massa(o, nome, x, z, yaw, w, d, h, cor, y)
        o.ponto(None, 'marca', 'RoofTile', x, 0, z, yaw, w * 0.9, 0, d * 0.9)
    for i, (nome, x, z, yaw) in enumerate(casas):
        if existe(nome): o.peca(nome, x, z, yaw, 12, 12, y=0.0)
        else: massa(o, '%s_%d' % (nome, i), x, z, yaw, 11, 11, 5.5, ('PlasterPink', 'PlasterSky', 'PlasterMint', 'PlasterOchre')[i % 4])
        o.ponto(None, 'marca', 'RoofTileDark', x, 0, z, yaw, 10, 0, 10)


def vaos():
    comp = (passos - 1) * pisoCais
    return [(x, x + comp, beira, beira + largoCais) if s > 0 else (x - comp, x, beira, beira + largoCais) for x, s in escadinhas] + [(*rampaCais[:2], beira, rampaCais[2])]


def altura(r):
    comp = (passos - 1) * pisoCais

    def chao(x, z):
        if z > -28: return r.altura(x, z)
        if pier[0] <= x <= pier[1] and pier[2] <= z <= beira or 36 <= x <= 49 and -88 <= z <= -77: return fundoY
        if z < beira or abs(x) > 92: return fundoY if z < fimTerra else 0.0
        for a, b, c, d in vaos():
            if a < x < b and c <= z < d: return fundoY
        return caisY
    return chao


def degraus(b, x, z, yaw, w, n=passos, topo=caisY, e=espelhoCais, p=pisoCais, base=fundoY):
    with b.frame(x, topo, z, yaw):
        for i in range(1, n):
            y = -i * e
            molhado = topo + y < aguaY + 0.45
            b.k.tijolo(-w / 2, base - topo, (i - 1) * p, w / 2, y, i * p, 'ConcreteDark' if molhado else 'Concrete', sem='bt' if i > 1 else 'b')
            b.d.tijolo(-w / 2, y - 0.05, i * p - 0.05, w / 2, y + 0.006, i * p + 0.025, 'CastleStoneLight' if not molhado else 'MossRock', sem='bt')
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
                        for y0, y1, cor in ((fundoY, aguaY - 0.35, 'ConcreteDark'), (aguaY - 0.35, aguaY + 0.35, 'MossRock'), (aguaY + 0.35, caisY, 'Concrete')): k.quad((f[0], y0, f[1]), (f[0], y1, f[1]), (g[0], y1, g[1]), (g[0], y0, g[1]), cor)
        for x, s in escadinhas: degraus(bloco('cais_%d' % round(x / 36)), x + 0.01 * s, beira + largoCais / 2, 90 * s, largoCais - 0.04)
        b, (x0, x1, z0, z1) = bloco('cais_rampa'), (rampaCais[0] + 0.02, rampaCais[1] - 0.02, *rampaCais[2:])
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
            for s0 in range(0, int(d - c), 6):
                q, u0, u1 = bloco('pier_%d' % (s0 // 12 + i * 3)), c + s0, min(d, c + s0 + 6)
                n = round((u1 - u0) / 0.24)
                for j in range(n): q.k.tijolo(a - rng.uniform(0, 0.06), caisY - 0.07, u0 + (u1 - u0) * j / n + 0.008, b + rng.uniform(0, 0.06), caisY - rng.uniform(0, 0.012), u0 + (u1 - u0) * (j + 1) / n - 0.008, rng.choice(('PlankDark', 'DeadWood', 'PlankDark', 'WoodLight')))
                q.solido(a, caisY - 0.45, u0, b, caisY, u1)
                for u in (a + 0.3, (a + b) / 2, b - 0.3): q.k.tijolo(u - 0.11, caisY - 0.4, u0, u + 0.11, caisY - 0.08, u1, 'WoodDark')
                for u in (a + 0.3, b - 0.3):
                    q.k.tube((u, fundoY - 0.5, u0 + 0.6), (u, caisY - 0.1, u0 + 0.6), 0.19, 0.17, 8, 'WoodDark', (False, False))
                    q.solido(u - 0.15, fundoY, u0 + 0.45, u + 0.15, caisY - 0.4, u0 + 0.75)
                q.k.tijolo(a, caisY - 0.62, u0 + 0.48, b, caisY - 0.38, u0 + 0.72, 'WoodDark')
        degraus(bloco('pier_1'), x1 + 0.95, -58.0, 180, 1.9)
        degraus(bloco('pier_1'), x0 - 0.95, -69.5, 0, 1.9)
        degraus(bloco('pier_4'), 49.95, -86.5, 0, 1.9)
    o.depois.append(faz)


def pinturas(r):
    for z0, z1 in ((39.5, 77), (86, 109)): r.faixa(0, z0, 0, z1, 0.14, 2.2, 2.6, 'ClothYellow')
    for x0, x1 in ((-103, -31), (-20, -7), (7, 20), (31, 103)): r.faixa(x0, 34, x1, 34, 0.14, 2.2, 2.6, 'ClothYellow')
    for x0, x1 in ((-88, -31), (-20, 20), (31, 88)): r.faixa(x0, -22, x1, -22, 0.14, 2.2, 2.6, 'ClothYellow')
    for x in (-25.5, 25.5, -93.5, 93.5): r.faixa(x, -16, x, 28, 0.12, 1.6, 2.4)
    for x0, x1 in ((-64, -7), (7, 64)): r.faixa(x0, 81.5, x1, 81.5, 0.12, 1.6, 2.4)
    for z in (41.8, 75.5, 87.5): r.pedestre(0, z, 9.4)
    for x in (-8.2, 8.2, -32.5, 32.5, -86.5, 86.5): r.pedestre(x, 34, 7.4, 'z')
    for x in (-19, 0, 19, -60, 60): r.pedestre(x, -22, 7.4, 'z')
    for x in (-25.5, 25.5):
        for z in (27, -15): r.pedestre(x, z, 6.4)


def rondas(o, r):
    pontos = [(s * 6.6, z) for s in (-1, 1) for z in range(42, 108, 9) if not 76 < z < 87] + [(x, z) for z in (28.6, 39.6) for x in range(-86, 87, 10) if r.em(x, z) == 2] + [(x, -27.0) for x in range(-90, 91, 11)] + [(x, -16.8) for x in range(-86, 87, 10) if r.em(x, -16.8) == 2]
    pontos += [(s * x, z) for s in (-1, 1) for x in (20.6, 30.4, 88.8) for z in (-8, 1, 10, 19)] + [(x, 85.8) for x in range(-60, 61, 10) if r.em(x, 85.8) == 2]
    ronda(o, *[(x, r.altura(x, z), z) for x, z in pontos])


def porto():
    o = Obra('porto', 'ILHA/', 'Porto Coqueiro')
    o.agua, o.alcance = aguaY, 120.0
    r = Ruas(o, ruas, limite, (praca, bolsao), rebaixos)
    o.chao = altura(r)
    r.desenha()
    pinturas(r)
    cais(o)
    pontao(o)
    junta(o)
    rondas(o, r)
    sitio(o, 'nivelado', 116, 16)
    mar(o, -fimTerra, 184, 7, aguaY, 180)
    portao(o, 0, 110, 0, 10)
    portao(o, 104, 34, 90, 8, 'leste')
    portao(o, -104, 34, -90, 8, 'oeste')
    o.ponto(None, 'vista', 'chegada', 2.5, 1.8, 104, 183)
    o.vistas += [('chegada', (2.5, 1.9, 108), (0, 6, 0)), ('avenida', (-6.5, 1.9, 58), (3, 5, 0)), ('mar', (10, 6, -115), (0, 6, 0)), ('cais_leste', (90, 2, -30), (0, 3, -46)), ('cais_oeste', (-90, 2, -34), (0, 4, -42)), ('alto_mar', (60, 60, -140), (0, 0, 10)), ('alto_norte', (-50, 65, 150), (0, 0, 10)), ('planta', (0.5, 215, 5), (0, 0, 5)), ('orla', (-84, 2, -24), (0, 5, -10)), ('praca', (-18, 1.9, 26), (12, 3, -14))]
    espelha(o)
    o.termina()


if 'porto' in args() or not args(): porto()
