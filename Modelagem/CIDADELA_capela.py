from CIDADELA_planta import *
from CIDADELA_alto import chao

x0, x1, z0, z1 = capela
zm = (z0 + z1) / 2
bx, bz, bl = 25.8, z1 + 3.0, 2.9
parede_h = 11.0


def cascos():
    b = bloco('capela')
    t = 0.8
    muro(b, (x0, z0), (x0, z1), -0.6, parede_h + 0.6, t, [(zm - z0, 2.6, chao, chao + 4.6, 'portal')], fora='castelo', dentro='nobre', seed=901, musgo=2.2, pontas=(0.4, 0.4))
    norte = [dict(c=x - x0, w=1.5, lo=2.8, hi=8.8, tipo='vitral') for x in (31.2, 35.6, 40.0, 44.0)] + [dict(c=bx - x0, w=1.3, lo=chao, hi=chao + 2.5, tipo='porta'), dict(c=bx - x0, w=1.3, lo=5.9, hi=8.3, tipo='arco')]
    muro(b, (x0, z1), (x1, z1), -0.6, parede_h + 0.6, t, norte, fora='castelo', dentro='nobre', seed=902, musgo=2.2, pontas=(0.4, 0.4))
    sul = [dict(c=x1 - x, w=1.5, lo=2.8, hi=8.8, tipo='vitral') for x in (27.2, 31.2, 40.0, 44.0)] + [dict(c=x1 - 36.0, w=1.5, lo=chao, hi=chao + 2.6, tipo='porta', timpano=True)]
    muro(b, (x1, z0), (x0, z0), -0.6, parede_h + 0.6, t, sul, fora='castelo', dentro='nobre', seed=903, musgo=2.2, pontas=(0.4, 0.4))
    muro(b, (x1, z1), (x1, z0), -0.6, parede_h + 0.6, t, [((z1 - z0) / 2, 7.2, -0.6, 9.8, 'ogiva')], fora='castelo', dentro='nobre', seed=904, pontas=(0.4, 0.4))
    c = ret(x0, x1, z0, z1)
    for i in (0, 3): cunhais(b, c[i - 1], c[i], c[(i + 1) % 4], 0, parede_h - 0.3, t, 1.0)
    telhado(b, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, parede_h, 9.2, 'x', oitoes='castelo', dentro='nobre', furos_oitao=[(-1, 0, 3.4, 1.4, 4.8, 'rosacea')], seed=31, t=0.8)
    fita(b, c, parede_h - 0.4, 0.4, 0.22, 'CastleStoneLight', True, 'd', desl=0.4)
    for x in (29.2, 33.4, 37.9, 42.1):
        contraforte(b, x, z1 + 0.4, 0, -0.3, parede_h - 1.2, 0.9, 1.2, 3, 'castelo', seed=int(x)) if x > 29 else None
        if abs(x - 36) > 2.4: contraforte(b, x, z0 - 0.4, 180, -0.3, parede_h - 1.2, 0.9, 1.2, 3, 'castelo', seed=int(x) + 3)
    r, n = 4.3, 5
    pts = [(x1 + math.sin(math.radians(a)) * r, zm + math.cos(math.radians(a)) * r) for a in range(0, 181, 36)]
    for i in range(5):
        a, e = pts[i], pts[i + 1]
        L = math.dist(a, e)
        ang = math.tan(math.radians(18)) * 0.35
        muro(b, a, e, -0.6, 9.6, 0.7, [(L / 2, 1.3, 2.6, 7.8, 'vitral')], fora='castelo', dentro='nobre', seed=910 + i, musgo=2.2, pontas=(ang if i else 0, ang if i < 4 else 0))
        topo = (x1 + 0.2, 13.2, zm)
        o = 1.13
        p, q = (x1 + (a[0] - x1) * o, 8.8, zm + (a[1] - zm) * o), (x1 + (e[0] - x1) * o, 8.8, zm + (e[1] - zm) * o)
        agua(b, p, q, topo, topo, 'ardosia', 0.15, 'nobre', seed=40 + i)
    laje(b, x0 + 0.3, x1 + 0.4, z0 + 0.3, z1 - 0.3, chao, 0.7, 'CastleStoneDark', piso='xadrez', seed=91, sem_teto=True)
    laje_pol(b, [(x1 + 0.4, zm + r)] + [(p[0] - 0.1, p[1]) for p in pts[1:5]] + [(x1 + 0.4, zm - r)], chao, 0.7, 'CastleStoneDark', sem_lado=True)
    berco(b, x0 + 0.4, x1 - 0.4, z0 + 0.4, z1 - 0.4, 8.6, 4.6, 'x', 'PlankDark', 'WoodDark', 8, 4.3, 'ogiva')
    laje(b, x0 + 0.4, x0 + 5.2, z0 + 0.4, z1 - 0.4, 5.9, 0.35, 'PlankDark', teto='WoodDark', piso='tabua', seed=92)
    balaustrada(b, [(x0 + 5.1, z1 - 0.5), (x0 + 5.1, z0 + 0.5)], 5.9)
    for z in (zm - 2.4, zm + 2.4): coluna(b, x0 + 5.0, z, chao, 5.55, 0.24, 'WoodDark', 'CastleStoneDark', 8)
    for i in range(2): b.k.tijolo(x0 - 1.4 + i * 0.4, 0, zm - 2.4 + i * 0.3, x0 - 0.3, 0.15 * (i + 1), zm + 2.4 - i * 0.3, 'CastleStoneLight', sem='bd')
    folhas_portao(b, x0 + 0.35, chao, zm, 90, 2.6, 4.4, 80, 'reto')


def campanario():
    b = bloco('campanario')
    c = ret(bx - bl + 0.4, bx + bl - 0.4, bz - bl + 0.4, bz + bl - 0.4)
    niveis = [chao, 5.9, 23.6]
    fs = [furo(bx - bl + 0.4, bz, 1.0, 9.0, 12.0, 'janela'), furo(bx, bz + bl - 0.4, 1.0, 9.0, 12.0, 'janela'), furo(bx + bl - 0.4, bz, 1.0, 17.0, 20.0, 'janela'), furo(bx - bl + 0.4, bz, 1.0, 17.0, 20.0, 'janela'), furo(bx, bz + bl - 0.4, 0.3, 2.6, 4.2, 'seteira')]
    fs += [furo(bx, bz - bl + 0.4, 1.3, chao, chao + 2.5, 'vao'), furo(bx, bz - bl + 0.4, 1.3, 5.9, 8.3, 'vao')]
    fs += [furo(px, pz, 2.6, 24.6, 29.2, 'vazia', coluna=False) for px, pz in ((bx - bl + 0.4, bz), (bx + bl - 0.4, bz), (bx, bz + bl - 0.4), (bx, bz - bl + 0.4))]
    paredes(b, c, -0.6, 31.4, 0.8, fs, fora=[(12, 'castelo'), (None, 'paredao')], dentro='sala', cunhal=0.95, seed=921, musgo=2.2, pula=())
    fe = ret(bx - bl, bx + bl, bz - bl, bz + bl)
    for y in (13.8, 22.6): fita(b, fe, y, 0.36, 0.2, 'CastleStoneLight', True, 'd')
    for sx in (-1, 1):
        for sz in (-1, 1): contraforte(b, bx + sx * (bl - 0.6), bz + sz * bl, 0 if sz > 0 else 180, -0.3, 13.4, 1.0, 1.0, 3, 'castelo', seed=sx + sz * 2) if sz > 0 else None
    matacaes(b, fe, 30.8, 0.4, 0.8, 0.95)
    piramide(b, bx - bl - 0.1, bx + bl + 0.1, bz - bl - 0.1, bz + bl + 0.1, 31.0, 15.5, seed=6, bandeira='CastleBanner')
    for sx in (-1, 1):
        for sz in (-1, 1): cone(b, bx + sx * (bl + 0.15), 31.0, bz + sz * (bl + 0.15), 0.62, 3.4, 8, 'ardosia', 0.15, ponta=True, solido=False)
    escada_torre(b, bx, bz, 1.98, niveis, sentido=1, porta=180)
    for y in (11.0, 17.0): luz(b, bx + 1.2, y, bz - 1.2, 'TorchGlow', 7, 1.4, 0.12)
    for i, y in enumerate(niveis):
        if i == 0: laje(b, bx - bl + 0.7, bx + bl - 0.7, bz - bl + 0.7, bz + bl - 0.7, y, 0.6, 'CastleStoneDark')
        else:
            from CIDADELA_alto import colar
            colar(b, bx, bz, 1.98, bl - 0.75, y, 0.3, 'CastleStoneDark')
        luz(b, bx + 1.2, y + 3.2, bz - 1.2, 'TorchGlow', 7, 1.4, 0.12)
    sino(b, bx, 26.4, bz, 1.0, viga=4.4)
    posto(b, bx - 1.5, niveis[2], bz + 1.4, 315, 'arqueiro_oco', 7)
    caixa(b, bx - 1.5, niveis[2], bz - 1.5, 45, 'castelo')
    b.d.tube((bx + 0.1, 26.3, bz), (bx + 0.12, 24.9, bz), 0.022, None, 4, 'Rope', (False, False)), b.d.blob((bx + 0.12, 24.86, bz), 0.06, 'Rope', 0)
    papel(b, bx + 0.12, 25.2, bz - 0.05, 180, 'abismo_sino', 1)


def recheio():
    b = bloco('capela_moveis')
    altar_lume(b, x1 + 1.6, chao, zm, 270, 2.6)
    for i, z in enumerate((zm - 2.9, zm + 2.9)): estatua(b, x1 + 1.7, chao, z, 270, 1.45, ('lume', 'espada')[i], h_base=0.7)
    tapete(b, x0 + 1.2, x1 - 0.2, zm - 0.9, zm + 0.9, chao, 'CastleBanner', eixo='x')
    for i in range(6):
        for s in (-1, 1):
            if (i, s) == (3, 1): continue
            banco_capela(b, x0 + 7.0 + i * 1.9, chao, zm + s * 2.9, 90 + (12 if (i, s) == (4, -1) else 0), 2.9, quebrado=(i, s) == (4, -1))
    entulho(b, x0 + 12.6, chao, zm + 3.0, 1.2, 9, 0.6, 5)
    for x, y in ((31.0, 7.6), (38.4, 7.6)): lustre(b, x, y, zm, 1.3, 10, 4.6, 14, 2.3)
    for x in (28.6, 34.8, 41.0): luz(b, x, chao + 4.4, zm, 'TorchGlow', 13, 2.6, 0.05)
    for s in (-1, 1):
        castical(b, x1 - 1.4, chao, zm + s * 2.4, 5, alto=True, alcance=7)
        castical(b, x1 - 1.4, chao, zm + s * 3.4, 5, alto=True)
        for x in (33.4, 42.0): estandarte(b, x, 8.6, zm + s * (z1 - zm - 0.42), 180 if s > 0 else 0, 1.0, 4.2, 'CastleRoof' if x > 40 else 'CastleBanner', seed=int(x), camada='m')
    velas(b, 27.6, chao, z0 + 1.2, 9, 0.5, 4, alcance=7), velas(b, 45.0, chao, z1 - 1.0, 7, 0.4, 6)
    leitoril(b, x1 - 2.6, chao, zm - 1.7, 90, True)
    luz(b, x0 + 2.6, chao + 3.6, zm, 'TorchGlow', 9, 1.5, 0.12)
    escrivaninha(b, 26.4, 5.9, z0 + 1.6, 0, 1.6, 7), estante_livros(b, 25.8, 5.9, z1 - 0.9 - 2.6, 90, 1.4, 2.2, seed=9)
    caixa(b, 28.4, 5.9, z0 + 1.2, 330, 'castelo')
    lapide(b, ['NINGUEM CHEGA', 'NINGUEM SAI', 'NADA ACABA'], x0 - 0.42, 5.7, zm, 270, 0.3, raspada=True)
    mesa_campo(b, x0 - 1.5, 0, zm + 3.4, 250, 1.6, 0.7, itens=('lampada', 'papeis', 'livros'), seed=9)
    papel(b, x0 - 1.5, 0.785, zm + 3.3, 250, 'abismo_verga')
    refletor(b, x0 - 3.0, 0, zm + 2.0, 80, 1.9, alcance=9, duplo=False, inclina=-24)
    caixa_mer(b, x0 - 1.3, 0, zm + 4.9, 20)
    saque(b, 29.0, chao, zm + 4.2, 0, 'Church', 0.5), saque(b, 41.6, chao, zm - 4.2, 0, 'Church', 0.5)
    posto(b, 40.0, chao, zm, 270, 'capitao_oco', 14), posto(b, 30.4, chao, zm - 0.4, 270, 'armadura_oca', 14)
    posto(b, 28.6, 5.9, zm, 90, 'arqueiro_oco', 8)
    area('capela', (x0 + x1) / 2 + 2, chao, zm, x1 - x0 + 5, 12, z1 - z0)
    area('capela_moveis', (x0 + x1) / 2 + 2, chao, zm, x1 - x0 + 5, 12, z1 - z0)


def ligacao():
    b = bloco('capela_cripta')
    xm, w = 36.0, 1.5
    za, zc = z0 - 0.35, pfim
    L = za - zc
    for s in (-1, 1): muro(b, (xm - w, zc) if s < 0 else (xm + w, za), (xm - w, za) if s < 0 else (xm + w, zc), -0.6, 4.6, 0.5, [(L * q, 0.9, 1.5, 2.8, 'grade') for q in (0.3, 0.7)], fora='castelo', dentro='cripta', seed=930 + s, musgo=2.0)
    laje(b, xm - w, xm + w, zc - 1.2, za + 0.5, chao, 0.6, 'CastleStoneDark', piso='cripta')
    telhado(b, xm - w - 0.3, xm + w + 0.3, zc, za, 4.0, 1.7, 'z', beiral=0.25, seed=6, ponta=False)
    vigamento(b, xm - w, xm + w, zc, za, 4.0, 'x', 2.0, 0.2, 0.18)
    luz(b, xm, 3.2, (za + zc) / 2, 'TorchGlow', 8, 1.4, 0.14)
    posto(b, xm, chao, zc + 4.0, 0, 'armadura_oca', 12)


pfim = 14.0


def cemiterio():
    b = bloco('cemiterio')
    rng = random.Random(8)
    for i in range(16):
        x, z = 51.6 + (i % 4) * 2.9 + rng.uniform(-0.3, 0.3), 33.6 + (i // 4) * 3.3 + rng.uniform(-0.3, 0.3)
        if math.hypot(x - 72, z - 36) < 8.6 or z > 63 - (x - 44) * 0.96 - 3.4: continue
        with b.frame(x, -0.05, z, 180 + rng.uniform(-10, 10), rng.uniform(-8, 6), rng.uniform(-7, 7)):
            h = rng.uniform(0.8, 1.4)
            if i % 3 == 0:
                b.d.tijolo(-0.4, 0, -0.1, 0.4, h, 0.1, 'CastleStoneDark', sem='b')
                b.d.tube((0, h, -0.1), (0, h, 0.1), 0.4, None, 10, 'CastleStoneDark')
            elif i % 3 == 1:
                b.d.pol([(-0.35, 0, 0.09), (0.35, 0, 0.09), (0.3, h, 0.09), (0, h + 0.3, 0.09), (-0.3, h, 0.09)], 'CastleStone')
                b.d.pol([(-0.35, 0, -0.09), (0.35, 0, -0.09), (0.3, h, -0.09), (0, h + 0.3, -0.09), (-0.3, h, -0.09)][::-1], 'CastleStone')
                for p, q in (((-0.35, 0), (-0.3, h)), ((-0.3, h), (0, h + 0.3)), ((0, h + 0.3), (0.3, h)), ((0.3, h), (0.35, 0))): b.d.quad((p[0], p[1], 0.09), (q[0], q[1], 0.09), (q[0], q[1], -0.09), (p[0], p[1], -0.09), 'CastleStone')
            else: lamina(b, 0, 0.95, 0, rng.uniform(-30, 30), 180, 0, 1.0, 0.06, 'HollowSteelDark', camada='d')
            emblema_lume(b.d, 0, h * 0.62, 0.102, 0.16, 'CastleStoneLight') if i % 3 != 2 else None
            b.solido(-0.35, 0, -0.1, 0.35, h, 0.1)
        b.d.blob((x, -0.04, z + 0.95), (0.5, 0.16, 0.95), 'CavernMossDark', 0, 0.1, i, squash=0.0)
        if i % 5 == 0: velas(b, x + 0.3, 0, z + 0.3, 3, 0.12, i)
    lanterna(b, 56.6, 2.6, 41.8, 200, 'poste', alcance=11)
    for i in range(5): musgo(b, 52 + rng.uniform(0, 10), 0, 34 + rng.uniform(0, 9), rng.uniform(1.0, 1.8), 40 + i, tufos=8)
    estatua(b, 50.4, 0, 45.4, 150, 1.9, 'lume', h_base=1.1)
    cogumelos(b, 60.0, 0, 34.8, 0.7, 6, 0.5, 8, alcance=6)
    papel(b, 53.4, 0.02, 37.6, 20, 'abismo_tumulos')
    saque(b, 58.0, 0, 39.6, 0, 'Church', 0.6)
    posto(b, 55.4, 0, 37.6, 270, 'armadura_oca', 16)


def capela_():
    cascos()
    campanario()
    recheio()
    ligacao()
    cemiterio()


vistas = {
    'c_entra': ((x0 + 1.0, chao + 1.7, zm + 0.4), (x1, chao + 3.4, zm), 17), 'c_altar': ((40.6, chao + 1.7, zm + 2.2), (47.6, chao + 1.8, zm - 0.6), 20), 'c_coro': ((28.6, 7.6, zm + 3.0), (44, 3.5, zm - 1), 17), 'c_volta': ((44.6, chao + 1.7, zm - 1.4), (26, 5.6, zm + 0.6), 17),
    'c_fora': ((10, 1.7, 46), (30, 14, 34), 17), 'c_fora2': ((58, 1.7, 48), (42, 10, 34), 18), 'c_sino': ((bx - 1.7, 25.3, bz + 1.7), (bx + 0.6, 27.0, bz - 1.2), 16), 'c_tumulos': ((62.0, 1.7, 47.0), (53, 1.0, 36), 20), 'c_ligacao': ((36, chao + 1.7, 25.4), (36, chao + 1.5, 12), 19)}
