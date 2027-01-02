from LUGAR_tundra_pf_comercio_kit import *

chao, mez = 0.2, 3.6
beira, cume = 9.85, 14.0
zf, zt = 10.3, -11.4
ferroCor = 'PineMid'


def estrutura(o):
    c = o.corpo('mercado', fora=[(1.0, 'castelo'), (None, 'tc_pinho')], te=te, acesas=0.0)
    s = {}
    def sala(nome, *a, **op): s[nome] = c.sala(nome, *a, **op)
    sala('nave', -5.2, 5.2, zt, zf, chao, 9.6, piso='tc_pedra', parede='tc_mercado', cobre=0)
    sala('peixe', -13.9, -5.65, -5.2, zf, chao, 5.4, piso='branco', parede='tc_mercado', cobre=0)
    sala('camara', -13.9, -5.65, zt, -5.65, chao, 3.2, piso='branco', parede='azulejo', teto='LabWhite', cobre=2.2)
    sala('ala', 5.65, 13.9, -5.2, zf, chao, 6.3, piso='tc_pedra', parede='tc_mercado', cobre=0)
    dentro = dict(piso='tc_tabua', parede='tc_mercado', dentro=True, laje=0.4, cobre=0)
    sala('mez_fundo', 5.65, 13.9, -5.2, -1.8, mez, 2.9, **dentro)
    sala('mez_lado', 10.1, 13.9, -1.8, zf, mez, 2.9, **dentro)
    for q in ((5.65, 13.9, -5.2, -1.8), (10.1, 13.9, -1.8, zf)): c.solido(*q, mez - 0.4, mez, 'WoodLight')
    sala('padaria', 5.65, 13.9, zt, -5.65, chao, 3.0, piso='tc_xadrez', parede='tc_cozinha', teto='PlasterCream', cobre=0.4)
    sala('armazem', 5.65, 13.9, zt, -5.65, mez, 2.9, piso='tc_tabua', parede='tc_madeira', teto='PlankLight', laje=0.4, cobre=0)
    c.solido(-2.4, 2.4, 10.75, 11.6, -0.8, 0.1, 'CastleStone', fora=True)
    c.solido(11.4, 12.5, -10.9, -9.8, 6.6, 10.6, 'Brick', fora=True)
    c.solido(11.3, 12.6, -11.0, -9.7, 10.6, 10.85, 'CastleStoneDark', fora=True)
    o.ponto(None, 'fumaca', '', 11.95, 10.9, -10.35, 0, 0.45, 7)
    for x in (10.25,):
        for z in (-1.65, 2.6, 6.6, 10.1): c.solido(x - 0.11, x + 0.11, z - 0.11, z + 0.11, chao, mez - 0.4, ferroCor)
    c.solido(5.9, 6.12, -2.05, -1.83, chao, mez - 0.4, ferroCor)
    return c, s


def aberturas(c):
    c.porta('nave', 'fora', 'n', 0, 2.4, 2.8)
    for x in (-3.4, 3.4): c.janela('nave', 'n', x, 2.2, 2.4, 0.8)
    c.janela('nave', 'n', 0, 6.6, 3.6, 5.2, 'janela_arco')
    c.porta('nave', 'fora', 's', 0, 2.0, 2.6)
    c.janela('nave', 's', 0, 5.0, 3.0, 5.6, 'janela_arco')
    for z in (-2.9, 2.55, 8.0): c.abre('nave', 'peixe', 'o', z, 3.9, 3.8, 'arco')
    c.abre('nave', 'ala', 'l', 7.3, 4.2, 3.0, 'vao')
    c.abre('nave', 'ala', 'l', -3.5, 2.6, 2.8, 'vao')
    c.janela('mez_fundo', 'o', -3.5, 2.4, 1.5, 1.0, para='nave', tipo='vazia')
    c.janela('ala', 'o', 7.3, 3.8, 1.8, 4.3, para='nave', tipo='vazia')
    for z in (-8.6, -4.4, -0.2, 4.0, 8.2):
        c.janela('nave', 'o', z, 2.6, 1.3, 7.95)
        c.janela('nave', 'l', z, 2.6, 0.7, 8.7)
    c.porta('nave', 'camara', 'o', -8.4, 1.6, 2.5, folha='ferro')
    c.abre('nave', 'padaria', 'l', -8.4, 2.0, 2.6, 'vao')
    c.porta('mez_fundo', 'armazem', 's', 7.4, 1.4, 2.5)
    c.escada('ala', 'mez_fundo', 6.75, 3.3, 's', 1.8, material='madeira', guarda='madeira')
    c.guardas.append(('madeira', [[(7.75, mez, -1.86), (10.16, mez, -1.86), (10.16, mez, zf - 0.06)]]))
    for x in (-11.9, -7.7): c.janela('peixe', 'n', x, 2.2, 3.0, 0.8, 'janela_arco')
    for z in (-3.0, 1.2, 5.4, 8.8): c.janela('peixe', 'o', z, 2.0, 2.6, 0.9, 'janela_arco')
    c.janela('ala', 'n', 7.8, 2.4, 3.4, 0.8, 'janela_arco')
    c.janela('mez_lado', 'n', 12.0, 2.0, 1.6, 0.9)
    c.janela('ala', 'n', 12.0, 2.0, 1.8, 0.8)
    for z in (-3.4, 1.2, 5.4, 8.8): c.janela('mez_lado' if z > -2 else 'mez_fundo', 'l', z, 1.8, 1.5, 0.95)
    for z in (1.2, 5.4, 8.8): c.janela('ala', 'l', z, 1.8, 1.9, 0.8, 'janela_arco')
    c.janela('padaria', 's', 8.0, 1.8, 1.3, 1.2)
    c.janela('armazem', 's', 8.6, 1.6, 1.3, 1.0)
    retas(c)


def vidraca(b, baixo0, baixo1, alto1, alto0, nx, ny, base=0.0):
    p = [Vector(q) for q in (baixo0, baixo1, alto1, alto0)]
    if (p[1] - p[0]).cross(p[3] - p[0]).y < 0: p = [p[1], p[0], p[3], p[2]]
    n = (p[1] - p[0]).cross(p[3] - p[0]).normalized()
    P = lambda u, v, h=0.0: p[0].lerp(p[1], u).lerp(p[3].lerp(p[2], u), v) + n * h
    if base: 
        faixa = [P(0, 0), P(1, 0), P(1, base), P(0, base)]
        plano(b, [tuple(q) for q in faixa], 'ardosia', 4)
    for i in range(nx + 1):
        u = i / nx
        a, c_ = P(u, base, -0.05), P(u, 1, -0.05)
        larg = 0.1 if i % 3 == 0 else 0.055
        b.k.viga(tuple(a), tuple(c_), larg, 0.14, ferroCor, 0)
    for j in range(1 if base else 0, ny + 1):
        v = base + (1 - base) * j / ny
        b.k.viga(tuple(P(0, v, -0.05)), tuple(P(1, v, -0.05)), 0.07, 0.12, ferroCor, 0)
    for i in range(nx):
        for j in range(ny):
            u0, u1, v0, v1 = i / nx, (i + 1) / nx, base + (1 - base) * j / ny, base + (1 - base) * (j + 1) / ny
            q = [P(u0, v0), P(u1, v0), P(u1, v1), P(u0, v1)]
            b.v.quad(*q, 'Glass'), b.v.quad(*[r - n * 0.012 for r in q[::-1]], 'Glass')
    b.casco([q + n * h for q in (P(0, base), P(1, base), P(1, 1), P(0, 1)) for h in (-0.1, 0.03)])


def telhados(c):
    def faz(b):
        s_ = (cume - beira) / 5.65
        for i, s in enumerate((-1, 1)): vidraca(b, (s * 6.05, beira - s_ * 0.4, zt - te - 0.4), (s * 6.05, beira - s_ * 0.4, zf + te + 0.5), (0, cume, zf + te + 0.5), (0, cume, zt - te - 0.4), 15, 3, 0.22)
        b.k.viga((0, cume + 0.03, zt - te - 0.45), (0, cume + 0.03, zf + te + 0.55), 0.34, 0.16, ferroCor, 0)
        q = (7.6 - 5.72) / 8.7
        vidraca(b, (-14.8, 5.72 - q * 0.45, zt - te - 0.3), (-14.8, 5.72 - q * 0.45, zf + te + 0.4), (-5.65, 7.6, zf + te + 0.4), (-5.65, 7.6, zt - te - 0.3), 15, 3, 0.3)
        q = (8.4 - 6.62) / 8.7
        plano(b, [(14.8, 6.62 - q * 0.45, zt - te - 0.3), (14.8, 6.62 - q * 0.45, zf + te + 0.4), (5.65, 8.4, zf + te + 0.4), (5.65, 8.4, zt - te - 0.3)], 'ardosia', 8)
        for z, g in ((zf + te / 2, 0), (zt - te / 2, 180)):
            oitao(b, 0, z, g, 11.3, beira - 0.06, cume - beira - 0.06, te, 'tc_pinho', 'tc_creme', [(0.0, 1.8, 0.7, 2.5, 'janela')] if g else (), 6)
            chapa_parede(b, [(-5.65, 5.6), (-14.35, 5.6), (-14.35, 5.63), (-5.65, 7.42)], z, te, 'PaintGreen', 1)
            chapa_parede(b, [(5.65, 6.5), (14.35, 6.5), (14.35, 6.53), (5.65, 8.22)], z, te, 'PaintGreen', 1)
    depois(c, faz)

    def ferragem(b):
        sobe = lambda x: beira + (5.65 - abs(x)) * (cume - beira) / 5.65 - 0.22
        for z in (-9.0, -4.8, -0.6, 3.6, 7.8):
            b.k.tijolo(-5.25, 9.5, z - 0.07, 5.25, 9.66, z + 0.07, ferroCor)
            for s in (-1, 1):
                b.k.viga((s * 5.2, sobe(5.2) + 0.0, z), (0, sobe(0), z), 0.13, 0.16, ferroCor, 0)
                for x, x2 in ((3.6, 5.0), (1.8, 3.6), (0.0, 1.8)):
                    if x: b.d.viga((s * x, 9.6, z), (s * x, sobe(x), z), 0.06, 0.06, ferroCor, 0)
                    b.d.viga((s * x2, 9.6, z), (s * x, sobe(x), z), 0.05, 0.05, ferroCor, 0)
                b.k.viga((s * 5.22, 8.0, z), (s * 3.9, 9.52, z), 0.09, 0.09, ferroCor, 0)
            b.k.viga((0, 9.6, z), (0, sobe(0), z), 0.08, 0.08, ferroCor, 0)
        for x0, x1, y0, y1 in ((-13.92, -5.63, 5.45, 7.35), (13.92, 5.63, 6.3, 8.1)):
            for z in (-4.0, 0.2, 4.4, 8.6):
                b.k.viga((x0, y0, z), (x1, y1, z), 0.1, 0.16, ferroCor, 0)
    depois(c, ferragem)


def fachada(o, c):
    def faz(b):
        z = zf + te
        letra = z + 0.2
        b.k.tijolo(-4.6, 3.75, z, 4.6, 4.75, z + 0.16, 'WoodDark')
        for x0, x1, a, e in ((-4.7, 4.7, 4.75, 4.85), (-4.7, 4.7, 3.65, 3.75), (-4.7, -4.6, 3.75, 4.75), (4.6, 4.7, 3.75, 4.75)): b.k.tijolo(x0, a, z, x1, e, z + 0.22, 'AgedGold')
        escrita(b, 'MERCADO DE PEDRA FRIA', 0, 4.26, z + 0.172, 0, 0.56, 'HotSpark', 'g', placa=(9.0, 0.86))
        b.marca('luz', 'TorchGlow', 0, 4.0, z + 1.8, 0, 12, 2.0, 1.5)
        y, r = 11.6, 0.95
        n = 28
        anel = lambda q: [(math.cos(math.tau * i / n) * q, y + math.sin(math.tau * i / n) * q) for i in range(n)]
        for q, a, d, cor in ((r, z, z + 0.2, 'AgedGold'), (r * 0.88, z + 0.2, z + 0.215, 'EyeWhite')):
            pts = anel(q)
            (b.k if cor != 'EyeWhite' else b.g).pol([(u, v, d) for u, v in pts], 'AgedGold' if cor != 'EyeWhite' else 'PlasterCream')
            for (u, v), (u2, v2) in zip(pts, pts[1:] + pts[:1]): b.k.quad((u, v, a), (u2, v2, a), (u2, v2, d), (u, v, d), 'AgedGoldDark')
        for i in range(12):
            a = math.tau * i / 12
            b.k.viga((math.sin(a) * r * 0.7, y + math.cos(a) * r * 0.7, z + 0.225), (math.sin(a) * r * 0.82, y + math.cos(a) * r * 0.82, z + 0.225), 0.06 if i % 3 else 0.1, 0.012, 'CharStrap', 0)
        for a, L, w in ((math.radians(-52), 0.42, 0.08), (math.radians(60), 0.66, 0.055)): b.k.viga((0, y, z + 0.235), (math.sin(a) * L, y + math.cos(a) * L, z + 0.235), w, 0.012, 'CharStrap', 0)
        f = z + 1.15
        for s in (-1, 1):
            b.k.viga((s * 2.3, 3.6, z), (s * 2.3, 3.12, f), 0.07, 0.07, ferroCor, 0), b.k.viga((s * 2.3, 2.75, z), (s * 2.3, 3.15, f - 0.35), 0.05, 0.05, ferroCor, 0)
    depois(c, faz)

    def copa(b): plano(b, [(-2.5, 3.12, zf + te + 1.18), (2.5, 3.12, zf + te + 1.18), (2.5, 3.62, zf + te), (-2.5, 3.62, zf + te)], 'ardosia', 2)
    depois(c, copa)
    venezianas(c, 'PlasterCream', salas=('armazem', 'padaria'))

    def guarnicao(b):
        for x, topo in ((-14.24, 5.5), (-10.0, 6.3), (-5.72, 9.6), (5.72, 9.6), (9.9, 7.3), (14.24, 6.4)):
            for z, s_ in ((zf + te, 1), (zt - te, -1)): b.k.tijolo(x - 0.14, 1.0, min(z, z + s_ * 0.09), x + 0.14, topo, max(z, z + s_ * 0.09), 'PlasterCream')
        for x, s_, topo, zs in ((-14.35, -1, 5.5, (-11.7, -5.4, -1.0, 3.3, 7.1, 10.6)), (14.35, 1, 6.35, (-11.7, -5.6, -1.0, 3.3, 7.1, 10.6))):
            for z in zs: b.k.tijolo(min(x, x + s_ * 0.09), 1.0, z - 0.14, max(x, x + s_ * 0.09), topo, z + 0.14, 'PlasterCream')
            b.k.tijolo(min(x, x + s_ * 0.13), topo - 0.2, zt - te, max(x, x + s_ * 0.13), topo, zf + te, 'PlasterCream')
        for z, s_ in ((zf + te, 1), (zt - te, -1)):
            for x0, x1, y in ((-14.35, -5.72, 5.4), (5.72, 14.35, 6.3)): b.k.tijolo(x0, y - 0.1, min(z, z + s_ * 0.12), x1, y + 0.1, max(z, z + s_ * 0.12), 'PlasterCream')
            b.k.tijolo(-5.72, 9.55, min(z, z + s_ * 0.12), 5.72, 9.78, max(z, z + s_ * 0.12), 'PlasterCream')
        for x, z, g, y in ((14.35, 9.0 + 1.1, 90, 6.2), (14.35, -11.2, 90, 6.2), (-14.35, 10.1, -90, 5.3), (-14.35, -11.2, -90, 5.3), (5.2, zt - te, 180, 9.4), (-5.2, zt - te, 180, 9.4)): calha(b, x, z, g, 0.05, y)
    depois(c, guarnicao)
    for z in (-8.9, -7.2): o.poe('pilha_lenha', 14.69, z, 90)
    o.poe('barril', -14.72, -8.4, 0), o.poe('caixote', -14.74, -7.5, 3), o.poe('caixote', -14.74, -9.5, -5)
    letreiro(c, 'PÃO QUENTE', 14.35, 3.2, -8.4, 90, 3.6, 0.8, 'HullRed', 'PlasterCream', 'DAS CINCO ÀS CINCO', False, 'PlasterCream')
    letreiro(c, 'GELO E PEIXE', -10.0, 3.3, zt - te - 0.088, 180, 5.0, 0.8, 'BossReserved05', 'EyeWhite', None, False, 'PlasterCream')
    o.poe('caixote', -4.6, 11.4, 10), o.poe('barril', 4.6, 11.15, 0), o.poe('pilha_lenha', 9.4, 11.1, 0), o.poe('pesca_caixa_isopor', -9.6, 11.15, 5)


def baixo(o, s):
    q = s['nave']
    for i, (n, x, z) in enumerate((('tcm_barraca_queijo', 1.75, 6.4), ('tcm_barraca_casaco', -1.75, 6.4), ('tcm_barraca_ferramenta', 1.75, 2.6), ('tcm_barraca_queijo', -1.75, 2.6), ('tcm_barraca_casaco', 1.75, -1.2), ('tcm_barraca_ferramenta', -1.75, -1.2))):
        q.poe(n, x, z, 90 if x > 0 else -90, alcance=5.5, forca=1.1)
    q.poe('lixeira_rua', 1.7, -7.6)
    q.poe('com_banca_flores', 0.0, -4.9, 0)
    q.poe('com_banca_fruta', 0.0, -6.5, 180, semente=1)
    q.encosta('banco_jardim', 'o', -5.9)
    q.poe('carrinho_carga', -3.6, -10.4, 30)
    q.encosta('sacos_pilha', 's', 3.6)
    q.encosta('relogio', 'n', -1.75)
    for z in (6.4, 2.0, -3.0, -8.4): q.luz(0, 7.4, z, 'TorchGlow', 12, 1.7)
    q.saque(0, 4.5, 'Clothing'), q.saque(-4.0, -6.4, 'General'), q.saque(3.9, 0.6, 'Tools')
    q.posto(4.0, 4.6, 90, 'capanga', 10)
    q.posto(-0.6, -8.6, 0, 'capanga', 10)
    q = s['peixe']
    q.poe('com_banca_peixe', -9.8, 7.4, 90), q.poe('com_banca_peixe', -9.9, 3.2, 90), q.poe('com_banca_peixe', -9.8, -1.0, 90, semente=1) 
    q.encosta('pesca_mesa_limpeza', 's', -11.6)
    q.encosta('pesca_gelo', 'o', 7.2), q.encosta('pesca_gelo', 'o', 3.2, semente=1), q.encosta('pesca_caixa_isopor', 'o', -0.8)
    q.encosta('com_peixe_parede', 's', -8.0, y=1.7)
    for z in (7.4, 3.2, -1.0): q.luz(-9.6, 3.6, z, 'PlasterCream', 8, 1.7)
    q.saque(-7.4, 5.2, 'Kitchen'), q.saque(-7.4, 0.8, 'Kitchen')
    q.caixa_saque('mercado', 's', -9.6)
    q.posto(-7.3, -3.4, 60, 'capanga', 8)
    q = s['camara']
    for x, z in ((-11.8, -9.4), (-9.6, -9.4), (-11.8, -7.4)): q.teto('carnes_teto', x, z)
    q.encosta('pesca_gelo', 's', -12.6), q.encosta('pesca_gelo', 'o', -8.6, semente=1)
    q.encosta('com_freezer', 'n', -8.0), q.encosta('com_freezer', 'n', -9.8, semente=1)
    q.encosta('ic_estante_queijo', 's', -8.4)
    q.encosta('pesca_caixa_isopor', 's', -10.6)
    q.luz(-9.6, 2.8, -8.4, 'Frost', 10, 1.9)
    q.saque(-9.6, -8.6, 'Kitchen')
    q.caixa_saque('mercado', 'n', -12.8)
    q = s['padaria']
    q.encosta('est_forno_barro', 'l', -9.9), q.encosta('est_forno_barro', 'l', -7.4)
    q.poe('mesa_cozinha', 9.2, -8.6)
    posta(o, o.itens[-1], (('pao', -0.52, -0.12), ('pao', -0.19, 0.14)))
    q.encosta('lz_paes', 'n', 9.0), q.encosta('lz_paes', 'n', 11.0)
    q.encosta('estante_potes', 's', 6.4)
    luzes(q, ((8.0, -7.4), (10.6, -9.4)), 'com_globo', 8, 1.8)
    q.saque(7.4, -9.6, 'Kitchen'), q.saque(10.9, -6.9, 'Kitchen')
    q = s['ala']
    b1, b2 = q.poe('com_balcao', 9.2, 5.6, -90, semente=2), q.poe('com_vitrine', 9.2, 7.5, -90)
    q.encosta('com_tecidos', 'l', 3.3), q.encosta('com_sapatos', 'l', 7.1), q.encosta('com_sapatos', 's', 7.4, semente=1) 
    q.encosta('com_banca_tempero', 'l', -1.0)
    q.encosta('com_gondola', 's', 9.6)
    q.encosta('com_gondola', 's', 12.6, semente=1)
    posta(o, b1, (('com_registradora', 0.5, 0.0, 180),))
    for x, z in ((11.9, 6.6), (11.9, 0.6), (8.6, -3.6)): q.luz(x, 2.7, z, 'TorchGlow', 8, 1.6)
    q.luz(8.0, 5.0, 6.4, 'TorchGlow', 12, 2.2)
    q.luz(8.4, 5.4, 0.6, 'TorchGlow', 12, 2.2)
    q.saque(7.6, 9.2, 'Clothing'), q.saque(11.0, 1.8, 'Clothing')
    q.caixa_saque('roupas', 'l', 9.6)


def cima(o, s):
    q = s['mez_lado']
    for i, z in enumerate((8.6, 5.6, 2.2)): mesa_posta(o, q, 11.6, z, 'com_mesa_bar', 'ft', 'com_cadeira_bar', semente=i)
    q.encosta('fogao_lenha', 'l', 7.1)
    q.encosta('com_quadro', 'l', 3.4, y=1.4, semente=2)
    for z in (7.4, 2.4): q.luz(11.8, 2.5, z, 'TorchGlow', 8, 1.6)
    q.saque(12.8, 3.9, 'Living')
    q.posto(12.9, 0.4, 180, 'capanga', 8)
    q = s['mez_fundo']
    q.encosta('com_garrafeira', 's', 10.4)
    q.encosta('com_costura', 's', 12.4)
    q.luz(9.0, 2.5, -3.4, 'TorchGlow', 8, 1.6)
    q = s['armazem']
    for i, (x, z, g) in enumerate(((13.2, -10.6, 0), (13.2, -9.7, 12), (12.3, -10.7, 20))): q.poe('caixote', x, z, g)
    q.encosta('estante_aco', 'l', -7.2), q.encosta('estante_aco', 's', 6.6), q.encosta('sacos_pilha', 'n', 10.4)
    q.encosta('com_engradado', 's', 10.6), q.encosta('mesa_escritorio', 'n', 12.6)
    q.luz(9.6, 2.7, -8.4, 'TorchGlow', 9, 1.9)
    q.caixa_saque('castelo', 'l', -8.6), q.saque(9.0, -7.4, 'General')
    o.ponto(q, 'gancho', 'pacote', 9.8, mez, -9.8, 0)


@peca_tundra
def pf_mercado():
    o = Obra('pf_mercado', 'TUNDRA/')
    sitio(o, 'nivelado', 16)
    c, s = estrutura(o)
    aberturas(c)
    telhados(c)
    fachada(o, c)
    baixo(o, s)
    cima(o, s)
    o.excecao('VAO', 5.66, 8.45, -2.3, 14, 'beiral da nave por cima da fileira de janelas altas; a parede está logo atrás')
    neve_no_pe(o, [(14.64, -6.0, 14.64, 0.6), (14.64, 2.0, 14.64, 9.6), (-14.64, -6.6, -14.64, 2.2), (-14.64, 3.4, -14.64, 9.6), (-13.6, 11.02, -11.0, 11.02), (-8.4, 11.02, -5.6, 11.02), (5.4, 11.02, 8.0, 11.02), (10.6, 11.02, 13.8, 11.02)])
    tudo_aceso(o)
    neva(o, 0.42, muros=False)
    o.vistas += [('rua', (6, 1.8, 28), (0, 6, 0)), ('esquina', (-22, 6, 25), (0, 6, 0)), ('entrada', (3, 1.7, 17), (0, 3.4, 9)), ('fundos', (18, 6, -24), (0, 5, 0)), ('telhado', (-14, 24, 22), (0, 8, 0)), ('do_mezanino', (12.8, 5.3, 9.4), (4, 2, -3))]
    o.termina()
