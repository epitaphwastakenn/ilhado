from LUGAR_vila_grandes import *
from LUGAR_vila_casas import *
from ABISMO_natureza import pedras
from OFICINA_natureza import flora

plantas = {
    'vila_estalagem': (-7.3, 12.7, -6.0, 7.5), 'vila_loja': (-10.2, 5.8, -5.1, 7.1), 'vila_capela': (-6.0, 13.2, -10.8, 9.0), 'casa_mestre': (-13.6, 11.9, -5.7, 8.1),
    'vila_ferraria': (-11.8, 11.8, -5.1, 5.0), 'casa_velas': (-6.0, 11.0, -5.5, 7.1), 'casa_botica': (-5.7, 11.6, -5.7, 5.7), 'casa_padeiro': (-5.4, 11.3, -4.4, 7.1),
    'casa_tecela': (-5.5, 11.5, -8.0, 9.0), 'casa_pescador': (-5.7, 10.5, -4.2, 9.5), 'casa_guarda': (-4.4, 12.0, -8.8, 4.4), 'casa_alta': (-5.4, 4.8, -4.5, 7.1),
    'casa_moinho': (-8.2, 6.5, -4.4, 9.2), 'casa_simples': (-10.0, 6.0, -4.3, 8.6), 'vila_trailer': (-7.8, 8.2, -3.1, 7.3)}


def lugar(o, nome, x, z, yaw):
    x0, x1, z0, z1 = plantas[nome]
    u, v = (x0 + x1) / 2, (z0 + z1) / 2
    cs, sn = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    o.peca(nome, x - u * cs - v * sn, z + u * sn - v * cs, yaw, x1 - x0, z1 - z0, y=0.0, meio=(u, v))
    p = lambda a, b: (x + (a - u) * cs + (b - v) * sn, z - (a - u) * sn + (b - v) * cs)
    q = p((x0 + x1) / 2, (z0 + z1) / 2)
    o.ponto(None, 'marca', 'CastleRoof', q[0], 0.0, q[1], yaw, (x1 - x0) * 0.72, 0, (z1 - z0) * 0.7)
    return p


def poe_casa(o, casas, nome, x, z, yaw): casas.setdefault(nome, []).append((lugar(o, nome, x, z, yaw), yaw))


def banca(o, x, z, yaw):
    c = o.corpo('banca', x, z, yaw, fora='castelo', te=0.3)
    s = c.sala('banca', -4.0, 4.0, -3.4, 3.4, 0.22, ceu=True, piso='nobre')
    c.solido(-4.3, 4.3, -3.7, 3.7, -0.6, 0.1, 'CastleStoneDark', fora=True)
    esteios(c, (-3.75, 3.75), (-3.15, 3.15), 0.22, 3.9, 0.17)
    for v in (-3.15, 3.15): c.solido(-4.0, 4.0, v - 0.14, v + 0.14, 3.9, 4.2, 'WoodDark')
    for u in (-3.75, 3.75): c.solido(u - 0.14, u + 0.14, -3.4, 3.4, 3.9, 4.2, 'WoodDark')
    c.chapeu(4.2, 2.6, 'telha', 0.6)
    s.poe('prateleira_fundo', -1.6, -3.1)
    s.poe('prateleira_fundo', 1.6, -3.1)
    s.poe('barril', -3.2, -1.9)
    s.poe('caixote', 3.15, -1.9)
    o.ponto(s, 'vendedor', '', 0, 0.22 - 0.41, -1.2, 0)
    s.luz(0, 3.4, 1.4, 'TorchGlow', 11.0, 2.4)
    return c


def lago(o, x, z, rx, rz, nivel=-0.3, fundo=-1.15, borda=4.5):
    o.cova(x, z, rx - 3.2, rz - 3.2, fundo, borda)
    beira = lambda q, k: (x + math.cos(q) * rx * k * (1 + 0.05 * math.sin(q * 3 + 1)), z + math.sin(q) * rz * k * (1 + 0.05 * math.sin(q * 2)))

    def costa(q):
        for i in range(60, 160):
            p = beira(q, i / 100)
            if o.terreno(*p) > nivel - 0.02: return i / 100
        return 1.6

    def faz():
        b = bloco('lago')
        n = 48
        b.a.pol([(p[0], nivel, p[1]) for p in (beira(-math.tau * i / n, costa(-math.tau * i / n) + 0.14) for i in range(n))], 'WaterShallow')
        tanque(b, x, nivel, z, rx * 1.25, rz * 1.25, 1.2)
        rng = random.Random(4)
        for i in range(64):
            q = math.tau * (i + rng.uniform(-0.25, 0.25)) / 64
            px, pz = beira(q, costa(q) + rng.uniform(0.0, 0.07))
            if i % 16 in (0, 1, 2) or o.cheio(px, -0.2, pz) or o.cheio(px, 0.1, pz) or perto(o, px, pz, 0.5): continue
            if i % 4 == 3: flora(b, rng.choice(('junco_a', 'junco_b')), px, o.terreno(px, pz) - 0.05, pz, rng.uniform(0, 360), rng.uniform(0.8, 1.15), solido=False, luzes=0)
            else: pedras(b, px, o.terreno(px, pz) - 0.08, pz, 0.55, 3, 0.46, i, solido=False)
        for i, (u, v) in enumerate(((0.45, 0.3), (-0.4, -0.35), (0.1, -0.5))): flora(b, 'ninfeia_' + 'abc'[i], x + rx * u, nivel, z + rz * v, i * 70, 1.0, solido=False, luzes=0)
    o.depois.append(faz)


def levada(x0, z0, x1, z1, w=0.62):
    b = bloco('levada')
    L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
    n = max(3, round(L / 1.1))
    with b.frame(x0, 0, z0, yaw):
        for i in range(n):
            a, c = L * i / n + 0.01, L * (i + 1) / n - 0.01
            for s in (-1, 1): b.k.tijolo(min(s * w / 2, s * (w / 2 + 0.2)), -0.7, a, max(s * w / 2, s * (w / 2 + 0.2)), 0.3 - 0.02 * (i % 2), c, ('CastleStoneLight', 'CastleStone', 'StoneBlock')[(i + s) % 3])
        b.k.tijolo(-w / 2, -0.7, 0, w / 2, 0.02, L, 'CastleStoneDark')
        b.a.quad((-w / 2, 0.17, 0), (-w / 2, 0.17, L), (w / 2, 0.17, L), (w / 2, 0.17, 0), 'WaterShallow')
        for s in (-1, 1): b.solido(min(s * w / 2, s * (w / 2 + 0.2)), -0.7, 0, max(s * w / 2, s * (w / 2 + 0.2)), 0.3, L)
        b.solido(-w / 2, -0.7, 0, w / 2, 0.03, L)
        tanque(b, 0, 0.17, L / 2, w / 2, L / 2, 0.15, redondo=False)
        queda(b, 0, 0.17, L, 0, w - 0.04, 0.25)


def perto(o, x, z, r): return any(q.lim[0] - r < x < q.lim[1] + r and q.lim[2] - r < z < q.lim[3] + r for q in o.itens)


def piso_praca(o, raio=16.95, y=0.07):
    def faz():
        b, rng = bloco('piso_praca'), random.Random(8)
        r, faixa = 1.9, 0
        while r < raio - 0.3:
            escura = faixa % 4 == 3
            larg = min(0.55 if escura else 1.25, raio - r)
            n = max(12, round(math.tau * r / (0.9 if escura else 1.7)))
            for i in range(n):
                a0, a1 = math.tau * (i + (faixa % 2) * 0.5) / n, math.tau * (i + 1 + (faixa % 2) * 0.5) / n
                g = 0.025 / r
                cor = rng.choice(('CastleStoneDark', 'StoneBlockDark') if escura else ('CastleStone', 'StoneBlock', 'StoneDust', 'CastleStoneLight'))
                p = [(math.sin(a) * d, y + 0.012, math.cos(a) * d) for a, d in ((a0 + g, r + 0.03), (a0 + g, r + larg - 0.03), (a1 - g, r + larg - 0.03), (a1 - g, r + 0.03))]
                b.d.quad(*p, cor)
            r += larg
            faixa += 1
    o.depois.append(faz)


def enfeites(o, casas):

    def bota(casa_, item, a, b, g=0, i=0):
        p, yaw = casas[casa_][i]
        q = p(a, b)
        return o.poe(item, q[0], q[1], yaw + g, y=0.07 if math.hypot(*q) < 16.3 else None, livre=q_dentro(casa_, a, b))
    for u in (-3.6, 1.4, 6.4):
        m = bota('vila_estalagem', 'mesa_taverna', u, 10.0)
        em_volta(o, m, 'ft', 'banco')
        posta(o, m, (('vela_mesa', 0, 0), ('caneca', 0.5, 0.2), ('caneca', -0.6, -0.1)))
    bota('vila_estalagem', 'barril', 10.6, 8.6)
    bota('vila_estalagem', 'barril', 11.4, 8.7)
    bota('vila_estalagem', 'canteiro', -6.3, 8.1)
    for a, b, item in ((-8.9, 5.4, 'caixote'), (-8.1, 5.5, 'caixote_aberto'), (-7.1, 5.4, 'cesto_frutas'), (4.9, 7.9, 'canteiro'), (-4.6, 7.9, 'canteiro')): bota('vila_loja', item, a, b)
    for a, b, item in ((-4.0, 7.7, 'canteiro'), (3.4, 7.7, 'canteiro'), (6.4, 6.0, 'barril')): bota('casa_velas', item, a, b)
    bota('casa_mestre', 'carroca', 8.8, 6.4, 70)
    for casa_, a, b in (('casa_padeiro', -3.6, 7.8), ('casa_padeiro', 7.0, 5.1), ('casa_tecela', -3.4, 7.2), ('vila_ferraria', -6.6, 5.7), ('casa_guarda', 7.8, 5.2), ('casa_botica', -3.6, 6.4)): bota(casa_, 'canteiro', a, b)
    for i in (0, 1):
        bota('casa_alta', 'canteiro', -3.0, 7.7, 0, i)
        bota('casa_alta', 'barril', 4.0, 7.6, 0, i)
    bota('vila_ferraria', 'pilha_lenha', 8.6, 5.6)


def q_dentro(casa_, a, b):
    x0, x1, z0, z1 = plantas[casa_]
    return x0 - 1 < a < x1 + 1 and z0 - 1 < b < z1


def luzes_penduradas(o):
    roda = [(math.sin(math.radians(a)) * 16.4, math.cos(math.radians(a)) * 16.4) for a in (24, 45, 66, 112, 158, 204, 225, 246, 294, 315, 336)]
    for x, z in roda: o.poe('poste_varal', x, z, math.degrees(math.atan2(x, z)), y=0.07 if math.hypot(x, z) < 16.7 else None)
    for i in range(11):
        if i != 3: varal_de_luz(o, roda[i], roda[(i + 1) % 11], 0.7, luzes=i % 3 != 1)
    for s in (-1, 1):
        for i, z in enumerate((29.0, 41.0, 54.6, 72.5) if s > 0 else (30.0, 38.0, 56.5, 72.5)):
            for x in (-4.9, 4.9): o.poe('poste_varal', x, s * z)
            varal_de_luz(o, (-4.9, s * z), (4.9, s * z), 0.6, luzes=True)
    for s in (-1, 1):
        for x in (22.0, 36.0):
            for z in (-3.4, 3.4): o.poe('poste_varal', s * x, z)
            varal_de_luz(o, (s * x, -3.4), (s * x, 3.4), 0.5)


@casa
def vila():
    o = Obra('vila')
    p = o.torre('praca', 0, 0, fora='castelo', te=0.0, n=24)
    chao = p.disco('praca', 17.0, 0.07, ceu=True, piso='lajota', borda=0.0, desenho=False)
    piso_praca(o)
    casas = {}
    o.poe('chafariz', 0, 0, 0, y=0.07)
    poe_casa(o, casas, 'vila_estalagem', 24.0, 22.5, -133)
    poe_casa(o, casas, 'vila_loja', -23.0, 21.5, 133)
    poe_casa(o, casas, 'casa_velas', -22.5, -22.0, 45)
    poe_casa(o, casas, 'casa_botica', 22.5, -21.5, -46)
    poe_casa(o, casas, 'vila_capela', -52.0, 3.0, 90)
    poe_casa(o, casas, 'casa_mestre', 50.0, 0.0, -90)
    poe_casa(o, casas, 'casa_padeiro', 14.2, 46.0, -90)
    poe_casa(o, casas, 'casa_alta', -13.6, 45.0, 90)
    poe_casa(o, casas, 'casa_guarda', 14.0, 66.0, -90)
    poe_casa(o, casas, 'casa_tecela', -16.5, 63.0, 90)
    poe_casa(o, casas, 'vila_ferraria', 13.0, -48.0, -90)
    poe_casa(o, casas, 'casa_simples', -14.6, -46.0, 90)
    poe_casa(o, casas, 'casa_alta', -13.6, -63.0, 90)
    poe_casa(o, casas, 'vila_trailer', 13.6, -70.0, -90)
    poe_casa(o, casas, 'casa_moinho', 28.5, -43.0, 0)
    poe_casa(o, casas, 'casa_pescador', 45.0, -57.5, 0)
    lago(o, 46.0, -37.0, 10.5, 9.5)
    o.depois.append(lambda: levada(35.0, -43.2, 40.4, -39.8))
    enfeites(o, casas)
    luzes_penduradas(o)
    banca(o, 10.6, -10.2, -46)
    for x, z, g in ((-11.0, 8.2, 127), (-7.6, 11.6, 147), (11.6, 7.6, -123), (-11.4, -7.4, 57), (-7.8, -11.2, 35)):
        b = o.poe('barraca_mercado', x, z, g, y=0.07)
        o.sobre(b, 'vasilha', -0.75, 0.35)
    for a in (18, 162, 198, 342, 72, 108, 252, 288): o.poe('lanterna_poste', math.sin(math.radians(a)) * 16.0, math.cos(math.radians(a)) * 16.0, a + 90, y=0.07)
    for i in range(8): o.poe('banco_jardim', math.sin(math.tau * (i + 0.5) / 8) * 5.6, math.cos(math.tau * (i + 0.5) / 8) * 5.6, (i + 0.5) * 45 + 180, y=0.07)
    for s in (-1, 1):
        for z in (30.0, 56.0, 76.0): o.poe('lanterna_poste', s * 5.2, s * 0.4 + z, 180 if s > 0 else 0)
        for z in (-34.0, -76.0): o.poe('lanterna_poste', s * 5.2, s * 0.4 + z, 180 if s > 0 else 0)
    for x in (24.0, 34.0, -24.0, -34.0): o.poe('lanterna_poste', x, 3.3 if x > 0 else -3.3, 90 if x > 0 else -90)
    for z0, z1 in ((17.2, 84.0), (-17.2, -84.0)): o.calcada([(0, z0), (0, z1)], 7.4, tam=1.35, falta=0.06)
    o.calcada([(17.2, 0), (41.5, 0)], 4.6, tam=1.1)
    o.calcada([(-17.2, 0), (-42.0, 0)], 4.6, tam=1.1)
    o.calcada([(36.0, -2.6), (35.5, -14.0), (32.0, -28.0)], 2.4)
    o.calcada([(37.8, -14.6), (55.0, -20.0), (59.0, -40.0), (56.5, -47.5)], 2.2)
    o.poe('placa_madeira', 4.9, 20.5, 90)
    o.poe('placa_madeira', -4.9, -20.5, -90)
    o.poe('placa_madeira', 5.0, 81.0, 90)
    o.poe('placa_madeira', -5.0, -81.0, -90)
    o.poe('poco', -28.0, 7.4, 90)
    o.poe('carroca', 27.5, 6.6, 95)
    o.poe('banco_jardim', -33.0, 5.0, 180)
    o.poe('banco_jardim', 33.0, 4.8, 180)
    for x, z, g in ((-30.0, -5.4, 0), (-34.0, -5.4, 0), (30.0, -4.8, 0), (22.5, 5.0, 0)): o.poe('canteiro', x, z, g)
    for x, z, g in ((-38.0, -11.0, 200), (-47.0, 24.0, 0), (39.0, 15.4, 90), (40.0, -15.6, 180), (-26.0, -38.0, 0), (30.0, 41.0, 0)): o.poe('lanterna_poste', x, z, g)
    for x, z in ((-13.6, 4.6), (-13.6, -4.6), (5.4, 13.4), (-5.4, 13.4), (5.4, -13.2), (-5.4, -13.6)): o.poe('pilar_vela', x, z, y=0.07)
    horta(o)
    cemiterio(o)
    mirante(o)
    for x, z, g in ((38.6, -23.6, 160), (55.0, -26.4, 200)): o.poe('banco_jardim', x, z, g)
    o.poe('barco_pequeno', 54.8, -41.0, 70, y=-0.45, livre=True)
    o.poe('lanterna_poste', 36.6, -24.4, -60)
    o.poe('lanterna_poste', 57.6, -33.0, 180)
    for x, z, n in ((-39.0, 24.0, 1), (-60.0, 20.0, 2), (38.0, 17.0, 3), (62.0, 22.0, 4), (-38.0, -20.0, 5), (-60.0, -24.0, 6), (62.0, -22.0, 7), (-30.0, 38.0, 8), (30.0, 40.0, 9), (-30.0, -62.0, 10)):
        jardim(o, x, z, 1.6, 14, n)
    for x, z, n in ((-41.0, 21.0, 1), (40.0, 20.5, 2), (-29.5, -58.0, 3), (63.0, -17.0, 4), (33.0, 58.0, 5)): fungos(o, x, z, 0.9, 7, n)
    o.ponto(None, 'caixa', 'vila', 30.6, 0.01, 8.8, 200, 1, 1, 1)
    for tipo, x, y, z, raio_, vol in (('CrystalHum', 40, 6.0, 44, 40, 0.2),): o.ponto(None, 'som', tipo, x, y, z, 0, raio_, vol)
    o.ponto(None, 'vista', '', 6.0, 1.8, 40.0, 188)
    for x, z in ((-30.0, 11.0), (29.0, -4.0), (-12.5, 2.0), (12.0, 3.0), (52.0, -24.0)): o.ponto(None, 'saque', 'Outdoor', x, 0.07 if abs(x) < 16 else 0.0, z, 0, 0.6)
    o.vistas += [('chegada', (2.5, 1.9, 60), (-1, 5, 0)), ('praca', (-3, 1.9, 15.5), (6, 3.4, -14)), ('praca2', (4, 1.9, -15.5), (-10, 4, 10)), ('capela', (-20, 1.9, -1), (-55, 6, 2)), ('mestre', (20, 1.9, 1), (50, 4.5, 0)), ('lago', (58, 2.0, -22), (36, 2.5, -48)), ('banca', (3.2, 1.8, -3.4), (10.2, 1.8, -9.6)), ('sul', (-2.5, 1.9, -78), (1, 5, -20)), ('mirante', (30, 2.0, 40), (46, 2.5, 46)), ('horta', (-30, 2.0, 30), (-46, 1.0, 42)), ('cemiterio', (-34, 2.0, -26), (-47, 1.0, -36))]
    o.termina()


def horta(o):
    for i in range(3):
        for j in range(3): o.poe('canteiro', -50.0 + i * 3.6, 38.0 + j * 2.6, 0)
    cercado(o, [(-54.0, 34.6), (-46.0, 34.6)])
    cercado(o, [(-54.0, 47.0), (-38.0, 47.0)])
    cercado(o, [(-54.1, 34.8), (-54.1, 46.8)])
    o.poe('barril', -38.6, 40.0)
    o.poe('banco_jardim', -38.6, 43.4, -90)
    o.poe('lanterna_poste', -44.0, 34.4, 0)
    o.calcada([(-29.5, 28.5), (-36.0, 36.0), (-41.0, 41.0)], 1.8)


def cemiterio(o):
    for i, n in enumerate(('tumulo_a', 'tumulo_c', 'tumulo_b', 'tumulo_c', 'tumulo_b', 'tumulo_a')): o.poe(n, -52.0 + (i % 3) * 4.0, -31.0 - (i // 3) * 5.2, 0)
    o.poe('estatua_rainha', -48.0, -42.2, 0)
    cercado(o, [(-56.0, -44.0), (-40.0, -44.0)])
    cercado(o, [(-56.1, -43.8), (-56.1, -27.8)])
    cercado(o, [(-39.9, -43.8), (-39.9, -31.8)])
    o.poe('banco_jardim', -54.6, -39.6, 90)
    o.poe('cristal_lume_a', -42.0, -42.0)
    o.poe('cristal_lume_a', -54.0, -42.4)
    o.calcada([(-36.0, -6.0), (-41.0, -20.0), (-46.0, -28.5)], 1.8)


def mirante(o):
    c = o.corpo('coreto', 46.0, 46.0, -135, fora='castelo', te=0.3)
    s = c.sala('coreto', -4.2, 4.2, -4.2, 4.2, 1.5, ceu=True, piso='nobre')
    c.escada('fora', 'coreto', 0, 6.3, 's', 2.6, material='pedra', guarda='pedra')
    c.parapeito(s, 0.95, 0.3)
    esteios(c, (-3.9, 3.9), (-3.9, 3.9), 1.5, 4.9, 0.2, 'CastleStone')
    for v in (-3.9, 3.9): c.solido(-4.2, 4.2, v - 0.16, v + 0.16, 4.9, 5.2, 'WoodDark')
    for u in (-3.9, 3.9): c.solido(u - 0.16, u + 0.16, -4.2, 4.2, 4.9, 5.2, 'WoodDark')
    c.chapeu(5.2, 2.8, 'ardosia', 0.5)
    s.poe('cristal_lume_b', 0, 0)
    s.poe('banco_jardim', 0, -3.4)
    s.poe('banco_jardim', -3.4, 0, 90)
    s.poe('banco_jardim', 3.4, 0, -90)
    s.luz(0, 2.4, 0, 'LumeCyan', 11.0, 2.2)
    o.calcada([(33.0, 33.5), (40.0, 40.0)], 2.0)
    for x, z in ((36.4, 40.0), (40.0, 36.4), (33.4, 37.2), (37.2, 33.4)): o.poe('banco', x, z, 45)
    for x, z in ((39.0, 47.6), (47.6, 39.0)): o.poe('poste_varal', x, z)
    varal_de_luz(o, (39.0, 47.6), (47.6, 39.0), 0.5)
    for x, z, n in ((56.0, 40.0, 2), (40.0, 57.0, 3), (54.0, 53.0, 4)): o.depois.append(lambda x=x, z=z, n=n: cristais(bloco('mato'), x, 0.0, z, 1.0, 2.4, 6, seed=n))


if __name__ == '__main__': monta_pedida('vila')
