from LUGAR_tundra_nicolau_igreja import *
from LUGAR_tundra_nicolau_casas import *

riacho = [(-40.8, 29.4), (-33, 30.6), (-20, 31.6), (-8, 31.0), (8, 31.0), (20, 30.0), (30, 28.5)]
lago, raioLago, gelo = (38.6, 26.4), 7.6, -1.1
lamina = [(-42.8, 29.2), *riacho[1:-1], (33.0, 28.0)]
carrossel = (-8.6, 1.0)


def aguaParada(o):
    for (x0, z0), (x1, z1) in zip(riacho, riacho[1:]):
        L = math.hypot(x1 - x0, z1 - z0)
        o.cova((x0 + x1) / 2, (z0 + z1) / 2, L / 2, 1.5, -2.3, 3.2, math.degrees(math.atan2(-(z1 - z0), x1 - x0)))
    o.cova(*lago, 3.6, 3.6, -2.3, 4.2)

    def faz():
        b = bloco('gelo_riacho')
        for (x0, z0), (x1, z1) in zip(lamina, lamina[1:]):
            L = math.hypot(x1 - x0, z1 - z0)
            nx, nz = -(z1 - z0) / L * 3.7, (x1 - x0) / L * 3.7
            pts = [(x0 - nx, z0 - nz), (x1 - nx, z1 - nz), (x1 + nx, z1 + nz), (x0 + nx, z0 + nz)]
            b.casco([(x, y, z) for x, z in pts for y in (gelo - 0.5, gelo)])
        lados = []
        for i, (x, z) in enumerate(lamina):
            a, c = lamina[max(0, i - 1)], lamina[min(len(lamina) - 1, i + 1)]
            L = math.hypot(c[0] - a[0], c[1] - a[1])
            n = (-(c[1] - a[1]) / L * 3.7, (c[0] - a[0]) / L * 3.7)
            lados.append(((x - n[0], z - n[1]), (x + n[0], z + n[1])))
        for (e, d), (e1, d1) in zip(lados, lados[1:]): b.k.quad((d[0], gelo, d[1]), (d1[0], gelo, d1[1]), (e1[0], gelo, e1[1]), (e[0], gelo, e[1]), 'GlacierIce')
        n = 28
        roda = [(lago[0] + math.cos(math.tau * i / n) * raioLago, lago[1] + math.sin(math.tau * i / n) * raioLago) for i in range(n)]
        b.k.pol([(x, gelo + 0.015, z) for x, z in roda[::-1]], 'GlacierIce')
        b.casco([(x, y, z) for x, z in roda for y in (gelo - 0.5, gelo + 0.015)])
        rng = random.Random(5)
        for q in range(16):
            i = rng.randrange(len(riacho) - 1)
            t, w = rng.random(), rng.uniform(-1.8, 1.8)
            x, z = riacho[i][0] + (riacho[i + 1][0] - riacho[i][0]) * t, riacho[i][1] + (riacho[i + 1][1] - riacho[i][1]) * t + w
            if abs(x) < 4: continue
            neve_em(b, x, gelo, z, rng.uniform(1.2, 2.6), rng.uniform(0.7, 1.4), 0.12, rng.uniform(0, 180), q, redondo=True)
        r = bloco('nascente')
        dx, dz = 7.6, -4.3
        for i, (x, y, z, rx, ry, rz) in enumerate(((-50.6, 0.4, 33.6, 2.4, 2.6, 2.2), (-49.4, -0.2, 36.4, 1.9, 1.7, 1.6), (-49.2, -0.2, 30.6, 1.9, 1.5, 1.6), (-51.8, 1.6, 34.0, 1.5, 2.2, 1.6))): pedregulho(r, (x + dx, y, z + dz), (rx, ry, rz), 60 + i, 20)
        with fm.dentro(r) as p:
            for i in range(13):
                a, k = rng.uniform(-1.25, 1.25), rng.uniform(0.8, 1.15)
                x, z = dx - 48.05 - abs(a) * 0.35 + rng.uniform(-0.1, 0.12), dz + 33.5 + a
                topo = 2.35 - abs(a) * 0.55
                p.cano([(x - 0.75, topo, z), (x - 0.1, topo - 0.25, z), (x + 0.05, (topo + gelo) / 2, z + 0.03), (x + 0.12, gelo - 0.1, z)], [0.12 * k, 0.17 * k, 0.15 * k, 0.24 * k], ('GlacierIce', 'Ice', 'Frost')[i % 3], 7)
        r.solido(dx - 49.0, gelo - 0.2, dz + 32.1, dx - 47.9, 1.9, dz + 34.9)
        for x, y, z, w, d in ((-50.8, 2.9, 33.6, 2.4, 2.0), (-49.4, 1.35, 36.4, 1.8, 1.5), (-49.2, 1.15, 30.6, 1.8, 1.4)): neve_em(r, x + dx, y, z + dz, w, d, 0.35, 20, 3, redondo=True, fundo=0.5)
    o.depois.append(faz)


def ruas(o, casas, c):
    chao = Chao(o, raio=1.6)
    chao.rua([(0, 55), (0, 38.0)], 5.0, 'paralelepipedo', curva=3, solta=(1,), nome='rua da ponte')
    chao.rua([(0, 24.0), (0, 12)], 5.0, 'paralelepipedo', curva=3, solta=(0,), nome='rua da feira')
    chao.portao(0, 55, 0, 5.0)
    chao.praca((0, 2.5, 15.6), 'laje_rasa', nome='praca', radial=0, centro=(0, 2.5))
    chao.calcada([(0, -10), (0, -15.78)], 7.4, 'laje_rasa', nome='adro', solta=(1,))
    for corpo, sala, u in casas: chao.liga(corpo, sala, 'n', u, piso='laje_rasa', w=2.0)
    chao.trilha([(10.5, -8.5), (15.5, -15), (18, -23), (25, -26.4), (32.3, -27.3)], 1.8, 'neve_batida', nome='trilha do moinho', solta=(1,))
    chao.trilha([(-10.5, -8.5), (-16.5, -15), (-18.5, -23), (-24, -25), (-30.2, -24.6)], 1.8, 'neve_batida', nome='trilha do celeiro', solta=(1,))
    chao.trilha([(12.4, 10.6), (17, 17.5), (24, 20.0), (31.0, 20.4)], 1.8, 'neve_batida', nome='trilha do lago', solta=(1,))
    return chao


def carrosselNaPraca(o):
    x, z = carrossel
    o.poe('nic_carrossel', x, z, 20)

    def faz():
        b = bloco('fora_carrossel')
        y = o.terreno(x, z)
        disco = lambda r, y0, y1, n=16: b.casco([(x + math.cos(math.tau * i / n) * r, h, z + math.sin(math.tau * i / n) * r) for i in range(n) for h in (y0, y1)])
        disco(4.42, y - 0.3, y + 0.17)
        disco(4.1, y - 0.3, y + 0.38)
        disco(1.12, y, y + 3.2, 10)
        with b.frame(x, y, z, 20):
            for q in range(8):
                a = math.tau * q / 8
                r = 3.35 if q % 2 == 0 else 2.35
                with b.frame(math.cos(a) * r, 0, math.sin(a) * r, -math.degrees(a)): b.solido(-0.2, 0.38, -0.55, 0.2, 2.0, 0.55)
    o.depois.append(faz)


def portal(o):
    def faz():
        b = bloco('fora_portal')
        with b.frame(0, 0, 49.5):
            for s in (-1, 1):
                with fm.dentro(b) as p:
                    macio(p, s * 3.9 - 0.42, -0.4, -0.42, s * 3.9 + 0.42, 0.7, 0.42, 'CastleStoneDark', 0.06)
                    tor(p, [(0.24, 0.68), (0.27, 0.9), (0.2, 1.1), (0.19, 3.9), (0.27, 4.1), (0.27, 4.35)], 'BarkDark', 12, (s * 3.9, 0, 0))
                    for h in range(6): aro(p, (s * 3.9, 1.4 + h * 0.42, 0), 0.2, 0.035, ('AgedGold', 'HullRed')[h % 2], 'y', 14, 5)
                    ripa(p, (s * 3.85, 3.0, 0), (s * 2.7, 4.25, 0), 0.16, 0.18, 'WoodDark')
                b.solido(s * 3.9 - 0.42, -0.4, -0.42, s * 3.9 + 0.42, 4.3, 0.42)
            b.k.tijolo(-4.6, 4.2, -0.17, 4.6, 4.52, 0.17, 'WoodDark')
            for s in (1, -1): agua(b, *([(-4.7, 5.0, 0.75), (4.7, 5.0, 0.75), (4.7, 5.62, 0), (-4.7, 5.62, 0)] if s > 0 else [(4.7, 5.0, -0.75), (-4.7, 5.0, -0.75), (-4.7, 5.62, 0), (4.7, 5.62, 0)]), 'nic_escama', seed=61 + s)
            b.k.tijolo(-3.0, 4.5, -0.1, 3.0, 5.3, 0.1, 'TrinitDark')
            for s in (-1, 1): b.k.tijolo(s * 3.9 - 0.14, 4.5, -0.14, s * 3.9 + 0.14, 5.35, 0.14, 'WoodDark')
            b.k.tijolo(-4.6, 5.22, -0.1, 4.6, 5.4, 0.1, 'WoodDark')
            for g in (0, 180):
                with b.frame(0, 0, 0, g): escrita(b, 'SAO NICOLAU', 0, 4.87, 0.105, 0, 0.42, 'Gold', placa=(5.6, 0.66))
            for s, yaw in ((-1, -90), (1, 90)):
                with b.frame(s * 4.72, 5.45, 0, yaw, 0, 0, 0.62): desenha(b, 'nic_cabeca', 0, 0, 0, 0, 0)
    o.depois.append(faz)
    o.passagem('portal', 0, 0, 49.5, 0, 5.0)


def cemiterio(o):
    for i, (x, z) in enumerate(((-13.2, -33.5), (-16.2, -33.0), (-19.0, -34.0), (-13.4, -38.5), (-16.4, -38.8), (-19.4, -39.2))): o.poe(('tumulo_a', 'tumulo_b', 'tumulo_c')[i % 3], x, z, (i * 7) % 11 - 5)
    o.poe('pilar_vela', -14.8, -36.0)
    o.poe('banco_jardim', -21.6, -36.4, 90)

    def faz():
        b = bloco('verde_covas')
        for i, (x, z) in enumerate(((-13.2, -33.5), (-16.2, -33.0), (-19.0, -34.0), (-13.4, -38.5), (-16.4, -38.8), (-19.4, -39.2))): monte_neve(b, x + 0.9, 0, z + 0.6, 0.7, 0.22, i, 1.4, i * 40)
    o.depois.append(faz)


def luzes_da_praca(o):
    def faz():
        b = bloco('fora_cordoes')
        for x, z in ((-13.6, 10.4), (13.8, 11.4), (-13.4, -7.8), (13.4, -7.6), (3.4, 20.0), (-3.4, 21.5)):
            a = math.atan2(z + 1.5, x)
            cordao(b, [(math.cos(a) * 0.45, 7.2, -1.5 + math.sin(a) * 0.45), (x, o.terreno(x, z) + 2.84, z)], 0.3, 0.85)
        for x, y, z in ((0, 5.5, 6.0), (-8.0, 5.8, -6.0), (8.6, 5.5, -5.0), (7.5, 5.5, 8.0), (-8.6, 6.2, 8.0), (0, 3.4, 41.0)): b.marca('luz', 'TorchGlow', x, y, z, 0, 15, 2.8, 1.5)
    o.depois.append(faz)


def margens(o):
    def faz():
        rng = random.Random(8)
        for s in (-1, 1):
            linha = []
            for (x0, z0), (x1, z1) in zip(riacho, riacho[1:]):
                L = math.hypot(x1 - x0, z1 - z0)
                for i in range(max(1, round(L / 1.1))):
                    t = i / max(1, round(L / 1.1))
                    d = 3.2 + rng.uniform(-0.25, 0.35)
                    linha.append((x0 + (x1 - x0) * t - (z1 - z0) / L * d * s, z0 + (z1 - z0) * t + (x1 - x0) / L * d * s))
            trecho = []
            for x, z in linha + [(0, 0)]:
                if abs(x) < 4.4 or math.hypot(x - lago[0], z - lago[1]) < 7.4:
                    if len(trecho) > 2: lombada(bloco('verde_margem_%d' % round(trecho[0][0] / 20)), trecho, 1.5, 0.42, 3 + s, abas=0.1, fundo=0.3)
                    trecho = []
                else: trecho.append((x, gelo + 0.02, z))
        beira = [(lago[0] + math.cos(a) * 6.1, gelo + 0.02, lago[1] + math.sin(a) * 6.1) for a in (math.radians(g) for g in range(-118, 91, 10))]
        lombada(bloco('verde_margem_lago'), beira, 1.7, 0.5, 9, abas=0.1, fundo=0.3)
    o.depois.append(faz)


def praca(o):
    o.poe('nic_arvore_feira', 0, -1.5)
    carrosselNaPraca(o)
    for x, z, yaw, i in ((10.6, 7.6, -115, 0), (12.3, 2.6, -90, 3), (10.9, -2.6, -68, 1), (-6.4, 12.0, 155, 2)): o.poe('nic_barraca', x, z, yaw, semente=i)
    o.poe('nic_treno', 6.2, 14.2, -60, semente=0)
    o.poe('nic_boneco_neve', -4.6, 18.4, 25, semente=0)
    o.poe('nic_boneco_neve', 34.6, 18.0, 40, semente=1)
    o.poe('braseiro', 6.8, 1.6)
    for x, z, g in ((4.6, 5.8, 150), (5.6, -3.4, 60)): o.poe('banco_jardim', x, z, g)
    for x, z in ((8.0, 5.2),): o.poe('barril', x, z)
    o.poe('placa_madeira', 3.6, 21.0, 0)
    lamp(o, (3.4, 45.0, -90), (-3.4, 40.5, 90), (3.4, 20.0, -90), (-3.4, 21.5, 90), (-13.6, 10.4, 120), (13.8, 11.4, -130), (-13.4, -7.8, 60), (13.4, -7.6, -60), (-4.9, -13.6, 90), (4.9, -13.6, -90))
    lamp(o, (16.4, -20.4, -90), (24.6, -25.2, 180), (31.0, -25.0, 180), (-16.8, -20.6, 90), (-23.2, -24.2, 180), (-29.0, -24.8, 180), (18.6, 16.6, 0), (26.6, 19.4, 0), (30.6, 18.4, 0))
    for x, z, yaw, i in ((-36.6, 2.0, 90, 0), (22.4, 1.2, -90, 1), (-22.6, -20.6, 0, 0), (21.4, -21.2, 0, 1)): o.poe('nic_lenha', x, z, yaw, semente=i)
    o.poe('nic_treno', -21.4, -9.4, 30, semente=1)
    o.poe('carroca', 27.4, -35.6, 60)
    o.poe('pilha_lenha', 41.4, -26.4, 45)


def vila():
    o = Obra('sao_nicolau', 'TUNDRA/', 'São Nicolau')
    o.alcance = 60
    igreja_(o)
    b, a, t, s, m, g = brinquedeiro(o), casaAvo(o), taverna(o), sineiro(o), moinho(o), celeiro(o)
    p = ponte(o)
    aguaParada(o)
    chao = ruas(o, ((b, 'loja', -3.6), (a, 'sala', -1.8), (t, 'salao', -2.1), (s, 'sala', -1.2)), p)
    portal(o)
    praca(o)
    luzes_da_praca(o)
    margens(o)
    cemiterio(o)
    pinhal(o, ((-9, 45), (-15, 41), (-22, 44.5), (-30, 40), (-36.5, 36.5), (9, 45.5), (15, 41), (22, 45), (30, 40.5), (-14, 24), (-24, 21.5), (-36, 22), (-46, 21), (-45, 8), (-46, -6), (-43, -18), (-28, -41), (-12.5, -48), (17.5, -46.5), (22, -42), (43.5, -14), (45, 0), (44, 12), (16.5, -31), (28, -43), (-44, -25)))
    montes(o, ((3.8, 43, 1.0, 0.5), (-3.8, 47.6, 1.1, 0.6), (17.5, 5.6, 1.3, 0.7), (-18.4, -2.6, 1.4, 0.8), (18.8, -9.4, 1.2, 0.7), (-19.4, 13.4, 1.5, 0.9), (-13.4, -21, 1.6, 0.9), (13.8, -22.6, 1.7, 1.0), (15.4, -36, 1.8, 0.9), (8.4, 19.4, 1.4, 0.7), (-9.8, 20.6, 1.6, 0.8), (22.8, 19.0, 1.1, 0.6), (31, -20.6, 1.2, 0.6), (-34, -23.6, 1.3, 0.7), (-37.6, 12, 1.4, 0.8), (38, 6.4, 1.5, 0.8)))
    neva(o, degelo=0.34, comp=0.24, menos=((2.3, -29.3, 1.6), (-2.3, -29.3, 1.6), (2.6, -20.1, 0.9), (-2.6, -20.1, 0.9), (0, -16.6, 4.6), (0, -18.0, 2.5), (-8.3, -41.6, 2.7), (-30.8, -24.9, 1.6)))
    sitio(o, 'nivelado', 55, 14)
    ronda(o, (0, 0, 50), (0, 0, 40), (0, 0.2, 31), (0, 0, 20), (6, 0, 9), (8, 0, -7), (0, 0, -13), (-11, 0, -7), (-14, 0, 4), (-8, 0, 9))
    for x, z, yaw, quem in ((3.0, 9.6, 0, 'guarda'), (6.0, -8.8, 180, 'guarda'), (-15.6, -12.4, 90, 'guarda'), (27.5, 23.4, 200, 'convidado'), (-37, 24.0, 0, 'bicho'), (22, -36, 0, 'bicho'), (-24, -34, 0, 'bicho')): o.posto(x, z, yaw, quem)
    for x, z, tag in ((8.6, 9.4, 'Market'), (9.4, -6.2, 'Market'), (-12.8, 7.4, 'General'), (-17.4, -36, 'Outdoor'), (35.2, 15.6, 'Outdoor')): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6, 0)
    o.caixa(None, 'vila', 37.4, 18.4, 200)
    o.vistas += [('chegada', (0, 1.9, 53), (0, 6, 20)), ('praca', (4.5, 2.2, 21), (-1, 5, -8)), ('alto', (34, 26, 44), (0, 2, -4)), ('igreja', (13, 3, -9), (0, 9, -26)), ('igreja_tras', (22, 8, -52), (0, 6, -34)), ('carrossel', (-1.8, 1.9, 7.5), (-9, 2, 1)), ('feira', (3.4, 1.9, 8.6), (12, 1.6, 1.5)), ('ponte', (13, 1.8, 40), (0, 2, 31)), ('moinho', (20, 2, -25), (36, 6, -31)), ('celeiro', (-26, 2, -28), (-37, 3, -31)), ('lago', (31, 3, 19.4), (41, 0, 28)), ('nascente', (-34, 2.4, 26), (-42, 0.5, 29.4))]
    o.janelas_da_noite = lambda chance=1.0: Obra.janelas_da_noite(o, 1.0)
    o.termina()


if __name__ == '__main__': vila()
