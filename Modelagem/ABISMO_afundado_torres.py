from ABISMO_afundado_alas import *


def torre_torta():
    b = bloco('torretorta')
    cx, cz, r, ri = -29.8, -31.2, 4.4, 3.6
    laje(b, -27.4, -23.0, -29.6, -27.2, andar_a, 0.45, 'CastleStoneDark', piso='lajota', seed=801)
    for x in (-26.6, -24.4): b.k.tube((x, -1.8, -27.5), (x, 0.2, -29.0), 0.32, 0.2, 5, 'CastleStoneDark')
    peitoril(b, (-23.1, -29.5), (-25.6, -29.5), andar_a, seed=802)
    with b.frame(cx, 0.0, cz, 225, 8):
        fs = [dict(furo(0, 0, 1.35, 0.0, 2.4, 'porta'), ang=180), dict(furo(0, 0, 1.6, -6.0, -3.6, 'ogiva'), ang=30)]
        fs += [dict(furo(0, 0, 0.9, y + 1.0, y + 2.9, t), ang=a) for y, a, t in ((0.0, 0, 'janela'), (0.0, 90, 'vazia'), (5.0, 60, 'janela'), (5.0, -60, 'vazia'), (5.0, 180, 'janela'))]
        fs += [dict(furo(0, 0, 1.3, 11.0, 13.6, 'vazia', coluna=False), ang=a) for a in (-30, 30, 90, 150, 210, 270)]
        torre(b, 0, 0, r, -8.4, 15.4, 0.8, 12, furos=fs, fora='castelo', topo='cone', pe=dict(alto=3.4, sai=1.1, fundo=1.4), frisos=(4.6, 9.6), bandeira='CastleBanner', seed=803, h_telhado=10.5, musgo=0)
        escada_torre(b, 0, 0, ri, [-7.0, 0.0, 5.0, 10.0], 150, 1, 1.45, 12)
        i = bloco('torretorta1')
        i.pilha[0] = b.pilha[-1].copy()
        for y, tipo in ((0.0, 'laje'), (5.0, 'tabua'), (10.0, 'tabua')): piso_torre(b, 0, 0, 1.95, y, tipo, seed=round(y) + 811)
        y = 0.0
        estante_livros(i, 1.6, y, 2.9, 205, 1.5, 2.2, seed=804, cheio=0.4)
        pilha_livros(i, 0.2, y, 2.9, 7, 805)
        folhas_soltas(i, 0.6, y, 2.2, 0.8, 10, 806)
        barril(i, -1.5, y, 2.7, 20)
        velas(i, -2.4, y, 1.8, 5, 0.2, 807)
        y = 5.0
        cama(i, 0.6, y, 2.0, 90, 1.2, 'CastleRoof', seed=808)
        bau(i, -1.6, y, 2.4, 200)
        caixa(i, -2.6, y, 0.6, 100, 'castelo')
        luz(i, 0, y + 2.6, 0.6, 'TorchGlow', 8, 1.6, 0.12)
        saque(i, 1.6, y, 0.6, 0, 'Bedroom')
        y = 10.0
        telescopio(i, 1.2, y, -1.0, 330 - 225 + 180, 12, 1.1)
        globo(i, -0.8, y, 2.6, 0.45, 9)
        escrivaninha(i, 1.8, y, 2.1, 215, 1.5, seed=809)
        folhas_soltas(i, 0.4, y, 2.2, 0.9, 12, 810)
        caixa(i, -2.5, y, 1.3, 115, 'nobre')
        armila(i, 2.6, y, -0.2, 0.5)
        luz(i, 0, y + 2.8, 0.4, 'TorchGlow', 9, 1.8, 0.12)
        saque(i, 0.2, y, 1.2, 0, 'Office')
        posto(i, 0.2, y, -0.4, 180, 'arqueiro_oco', 7)
        i.pilha[0] = Matrix()


def torre_caida():
    b = bloco('torrecaida')
    cx, cz, r = 12.6, -41.6, 4.2
    perfil = [(0, 3.6 + 10.6), (0.12, 2.6 + 10.6), (0.3, 1.1 + 10.6), (0.45, 1.3 + 10.6), (0.6, 3.0 + 10.6), (0.8, 4.4 + 10.6), (1, 3.6 + 10.6)]
    fs = [dict(furo(0, 0, 1.5, mezanino, mezanino + 2.4, 'vao'), ang=270), dict(furo(0, 0, 1.94, -3.4, 5.3, 'vao'), ang=210)]
    torre(b, cx, cz, r, -10.6, 5.4, 0.85, 12, furos=fs, fora=[(agua_y + 0.35, 'lodo'), (None, 'castelo')], topo='nada', pe=dict(alto=3.0, sai=1.0, fundo=0.4), seed=821, ruina=perfil)
    piso_redondo(b, cx, cz, 3.4, mezanino, 0.4, 'CastleStoneDark', 12)
    entulho(b, cx + 1.8, mezanino, cz + 1.4, 1.3, 11, 0.7, 822)
    p, q = Vector((11.4, 1.75, -45.0)), Vector((3.6, 0.55, -60.6))
    d = q - p
    L, yaw = d.length, math.degrees(math.atan2(d.x, d.z))
    queda = math.degrees(math.asin(-d.y / L))
    rampa_entulho(b, 9.3, -48.2, yaw + 180, -1.68, mezanino, 2.5, 4.1, 823)
    rampa_entulho(b, 3.7, -60.4, -81, -2.74, -1.78, 2.6, 3.5, 827)
    with b.frame(p.x, p.y, p.z, yaw, 90 + queda):
        fs = [dict(furo(0, 0, 1.0, y, y + 1.7, 'vazia', coluna=False), ang=a) for y, a in ((3.0, 180), (8.2, 150), (13.0, 180), (5.4, 90), (10.6, -90), (6.0, 240))]
        perfil = [(0, 1.6), (0.12, 0.6), (0.3, 1.8), (0.55, 0.3), (0.8, 1.4), (1, 1.6)]
        torre(b, 0, 0, 4.0, 0.6, L, 0.75, 12, furos=fs, fora='castelo', dentro='sala', topo='nada', seed=824, frisos=(5.0, 10.2))
        caracol(b, 0, 0, 2.2, 6.6, 1.9, 3.3, 112, 1, 0.24, miolo=False)
        for y in (5.0, 10.2):
            for a in range(5): b.k.tijolo(-2.9 + a * 0.32 if a < 3 else 1.6 + (a - 3) * 0.6, y - 0.12, -3.0, -2.7 + a * 0.32 if a < 3 else 1.8 + (a - 3) * 0.6, y + 0.1, 0.4 - 0.5 * a, 'WoodDark')
        for y, a in ((0.6, 40), (L, 200)):
            for k in range(7):
                g = math.radians(k * 51 + a)
                with b.frame(math.sin(g) * 3.7, y + (-0.3 if y < 1 else 0.3), math.cos(g) * 3.7, math.degrees(g), 12): b.d.box((0, 0, 0), (1.3, 0.8, 0.7), 'CastleStone' if k % 2 else 'CastleStoneDark', bevel=0.08)
        for x, y, z in ((0.0, 4.0, 3.02), (0.1, 9.4, 3.02), (-0.1, 13.6, 3.02)):
            with b.frame(x, y, z, 0, -90): musgo(b, 0, 0, 0, 0.7, round(y))
    meio = lambda t: p.lerp(q, t)
    for f, lado, raio, k in ((0.34, 1.6, 2.7, 5), (0.5, -1.9, 3.0, 6), (0.66, 1.2, 2.5, 7)):
        c = meio(f)
        b.k.blob((c.x + lado, -5.6, c.z + 0.3 * lado), (raio, 2.3, raio * 0.85), ('CavernRock', 'CavernRockDark')[k % 2], 1, 0.18, k, False, True, 1.2)
    i = bloco('torrecaida1')
    for t, faz in ((0.2, lambda c: barril(i, c.x + 1.0, c.y - 2.95, c.z, 30)), (0.42, lambda c: caixa(i, c.x - 0.9, c.y - 3.0, c.z, 100, 'castelo')), (0.62, lambda c: caixote(i, c.x + 0.9, c.y - 2.95, c.z, 24, 0.8, aberto=True, coisa='AquaShallow')), (0.8, lambda c: ossos(i, c.x, c.y - 3.05, c.z, 0.7, 9, 825, 1))): faz(meio(t))
    for t in (0.12, 0.5, 0.88):
        c = meio(t)
        velas(i, c.x - 1.0, c.y - 2.95, c.z + 0.4, 6, 0.24, round(t * 100))
        luz(i, c.x, c.y - 1.4, c.z, 'TorchGlow', 7.5, 1.5, 0.14)
    c = meio(0.34)
    saque(i, c.x + 0.4, c.y - 3.02, c.z, 0, 'Camp')
    c = meio(0.7)
    saque(i, c.x - 0.4, c.y - 3.02, c.z, 0, 'Hunting')
    posto(i, *(meio(0.52) - Vector((0, 3.05, 0))), yaw, 'armadura_oca', 9)
    b = bloco('conecaido')
    with b.frame(1.4, -3.4, -66.0, yaw + 14, 104):
        cone(b, 0, 0, 0, 3.7, 7.0, 12, 'ardosia', 0.4, seed=826, bandeira='CastleBanner')
        b.k.pol([(math.sin(math.tau * (i + 0.5) / 12) * 3.7, 0.25, math.cos(math.tau * (i + 0.5) / 12) * 3.7) for i in range(12)][::-1], 'RoofShingleDark')
        for u in (-1.8, 0, 1.8): b.d.tijolo(-3.4, -0.02, u - 0.13, 3.4, 0.24, u + 0.13, 'WoodDark')


def torre_do_sino():
    b = bloco('torredosino')
    cx, cz, y0, r, ri = -4.6, -59.4, -1.8, 3.8, 3.05
    pts = [(cx + math.sin(math.tau * i / 9) * 6.4 * (1 + 0.16 * math.sin(i * 2.3)), cz + math.cos(math.tau * i / 9) * 5.8 * (1 + 0.14 * math.sin(i * 3.1 + 1))) for i in range(9)]
    rng = random.Random(841)
    anel = lambda f, y: [(cx + (px - cx) * f + rng.uniform(-0.3, 0.3), y + rng.uniform(-0.25, 0.25), cz + (pz - cz) * f + rng.uniform(-0.3, 0.3)) for px, pz in pts]
    linhas = [anel(1.75, -11.5), anel(1.45, -7.0), anel(1.2, -4.0), anel(1.0, y0 - 0.1)]
    for a, c in zip(linhas, linhas[1:]):
        for i in range(9):
            j = (i + 1) % 9
            b.k.tri(a[j], a[i], c[i], ('CavernRock', 'CavernRockDark', 'CavernRockLight')[i % 3])
            b.k.tri(a[j], c[i], c[j], ('CavernRockDark', 'CavernRock')[i % 2])
        b.casco([*a, *c])
    b.k.pol([(p[0], y0, p[2]) for p in reversed(linhas[-1])], 'CavernRockLight')
    b.casco([*[(p[0], y0, p[2]) for p in linhas[-1]], *[(p[0], y0 - 0.6, p[2]) for p in linhas[-1]]])
    with b.frame(cx, y0, cz, 196, 6):
        fs = [dict(furo(0, 0, 1.4, -0.25, 2.3, 'porta'), ang=150), dict(furo(0, 0, 0.8, 1.4, 3.0, 'janela'), ang=0)]
        fs += [dict(furo(0, 0, 0.8, y + 1.0, y + 2.8, t), ang=a) for y, a, t in ((5.4, 60, 'janela'), (5.4, -90, 'vazia'), (10.8, 0, 'janela'), (10.8, 180, 'vazia'))]
        fs += [dict(furo(0, 0, 1.55, 16.2, 19.4, 'ogiva', ornado=False), ang=a) for a in range(0, 360, 60)]
        torre(b, 0, 0, r, -1.6, 20.4, 0.75, 12, furos=fs, fora='castelo', topo='cone', pe=dict(alto=2.4, sai=0.9, fundo=1.2, abre=[(*ponto_em(0, 0, 150, r), 2.3)]), frisos=(5.0, 10.4, 15.6), bandeira='CastleBanner', seed=842, h_telhado=9.5)
        escada_torre(b, 0, 0, ri, [0.1, 5.4, 10.8, 16.2], 20, 1, 1.35, 12)
        b.k.tijolo(-3.0, 19.95, -0.13, 3.0, 20.25, 0.13, 'WoodDark')
        b.marca('movel', 'cast_sino', 0, 19.75, 0, 0, 4, 13, 300)
        for a in (30, 210):
            with b.frame(math.sin(math.radians(a)) * 3.02, 12.9, math.cos(math.radians(a)) * 3.02, a + 180): runas(b, 'O SINO' if a == 30 else 'CHAMA', 0, 0, 0, 0, 0.24, brilha='LumeCyan')
        i = bloco('torredosino1')
        i.pilha[0] = b.pilha[-1].copy()
        cama_palha(i, -0.8, 5.4, 2.0, 80, 'ClothBrown', 844)
        velas(i, 1.9, 10.8, 1.6, 7, 0.3, 845, alcance=7)
        leitoril(i, -0.6, 10.8, 2.0, 200)
        saque(i, 0.6, 10.8, 1.4, 0, 'Church')
        saque(i, 1.4, 5.4, 0.8, 0, 'Camp')
        caixa(i, 0.4, 16.2, 2.2, 180, 'castelo')
        luz(i, 0, 18.0, 0, 'LumeCyan', 11, 2.0, 0.03, 0.5)
        luz(i, 0, 3.6, 0.6, 'TorchGlow', 8, 1.5, 0.12)
        i.pilha[0] = Matrix()
    corrente(b, cx - 6.4, y0 - 0.8, cz + 2.6, 2.3, 24.0)
    cristais(b, cx - 6.4, y0 - 1.2, cz + 0.2, 1.0, 2.4, 8, cores=('LumeBlue', 'VeilBlue'), nucleo='LumeCyan', seed=846, alcance=9)
    cristais(b, cx + 5.0, y0 - 0.6, cz - 2.4, 0.8, 1.8, 7, cores=('LumeBlue', 'LumeTeal'), nucleo='LumeCyan', seed=847)
    for x in (3.6, -3.2): braseiro(b, cx + x, y0, cz + 4.4, 0.9, 9)
    for x, z in ((-4.0, 1.6), (4.4, 1.0)): musgo(b, cx + x, y0, cz + z, 1.2, round(x))
    barco_vivo(b, cx + 8.4, cz + 5.0, 130, 'b', 1.3)
    posto(b, cx + 3.0, y0, cz + 4.4, 30, 'lanceiro_oco', 9)


def rochas_do_lago():
    b = bloco('rochaslago')
    rng = random.Random(861)
    for k, (x, z, r) in enumerate(((36, -34, 3.4), (39, -30, 2.2), (30, -44, 2.6), (-41, -34, 3.0), (-38, -40, 2.1), (-20, -50, 2.4), (22, -53, 2.0), (43, -12, 2.6), (-47, -20, 2.2))):
        b.k.blob((x, -6.6 + r * 0.5, z), (r, r * rng.uniform(1.0, 1.7), r * rng.uniform(0.8, 1.1)), ('CavernRock', 'CavernRockDark', 'CavernRockLight')[k % 3], 1, 0.2, k + 3, False, True, 1.2)
        if k % 2 == 0: cristais(b, x + r * 0.5, -3.4, z + r * 0.4, 0.7, 1.7, 6, cores=('LumeBlue', 'VeilBlue'), nucleo='LumeCyan', seed=862 + k, alcance=8)
    for x, z, r, n in ((30, -18, 3.0, 9), (-30, -22, 2.4, 7), (-14, -42, 2.6, 8), (14, 6, 2.0, 7), (-14, 5, 2.2, 8), (22, -44, 2.4, 7)): nenufares(b, x, z, r, n, round(x + z * 2))
    for x, z, h, t in ((33.5, -14.0, 5.4, 6), (36.0, -20.0, 2.6, -9), (31.0, -26.0, 4.0, 12)):
        with b.frame(x, -7.2, z, 20, 0, t): coluna(b, 0, 0, 0, h + 4.2, 0.62, 'CastleStone', n=8, capitel=h > 3)
    with b.frame(34.8, -3.05, -17.0, 28, 9, 8):
        b.k.box((0, 0, 0), (1.2, 0.9, 6.6), 'CastleStoneLight', bevel=0.08)
        b.casco([(sx * 0.6, sy * 0.45, sz * 3.3) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
    barco(b, 27.4, agua_y - 0.5, -9.6, 60, 24, 14, 1.0, remos=False)
    with b.frame(-46.0, 0, 6.0): cais(b)


def cais(b):
    for q in range(12): b.k.tijolo(-0.9, agua_y + 0.42, -q * 0.62 - 0.6, 0.9, agua_y + 0.62, -q * 0.62 - 0.02, 'PlankDark' if q % 2 else 'WoodLight')
    b.solido(-0.9, agua_y + 0.3, -7.6, 0.9, agua_y + 0.62, 0)
    for q in range(4):
        for s in (-1, 1): b.d.tube((s * 0.92, -7.0, -q * 2.3 - 0.3), (s * 0.92, agua_y + (1.5 if q % 2 else 1.0), -q * 2.3 - 0.3), 0.09, None, 5, 'WoodDark')
    barco_vivo(b, 2.1, -4.6, 8, 'b', 1.2)
