from ZM_abismo_alto import *
import numpy as np
from ZM_abismo_rocha import descida, galerias, rampa_mina, piso_mina

ordem = []


def quarto(f):
    ordem.append(f)
    return f


@quarto
def corredor_s1():
    y = em('corredor_s1')
    placa_sala('corredor_s1', 'n', -8.0, 2.76, 'CATALOGAÇÃO', cor='LabTeal', h=0.13)
    placa_sala('corredor_s1', 'n', 9.8, 2.76, 'ENSAIO DE ARMADURAS', cor='HullRed', h=0.12)
    placa_sala('corredor_s1', 's', -5.0, 2.86, 'RESERVA TÉCNICA', cor='ClothNavy', h=0.12)
    placa_sala('corredor_s1', 's', 12.0, 2.86, 'SALA LIMPA 4', cor='ClothBlue', h=0.13)
    placa_sala('corredor_s1', 'n', -23.6, 2.6, 'RESTAURO', cor='BrassDark', h=0.12)
    fixa('extintor', 'corredor_s1', 'n', -2.4, 0.5, 0.04)
    fixa('relogio', 'corredor_s1', 's', 3.4, 2.4, r=0.24)
    par('banco_espera', 'corredor_s1', 's', 8.0, n=3, cor='CastleRoof')
    P.caixote(-11.6, y, 11.1, 8, seed=2, s=0.9, texto='REINO')
    P.caixote(-12.8, y, 11.15, -6, seed=3, s=0.8)
    poe('estatua_coberta', -15.2, y, 11.0, 30, seed=2, h=2.0)
    P.maca(1.4, y, 9.35, 92, seed=5)
    fixa('decalque', 'corredor_s1', 's', 0.4, 1.7, w=1.0, h=1.3, quais=(1,))
    fixa('decalque', 'corredor_s1', 's', 14.3, 1.75, w=0.9, h=1.45, quais=(0, 1, 2))
    P.papeis(-1.0, y, 10.4, 0, r=1.1, n=8, seed=80)
    P.papeis(-22.0, y, 10.4, 0, r=0.9, n=6, seed=81)


@peca
def lote_reliquias(p, rng, w=2.6, itens='esecsee'):
    n = len(itens)
    for i, t in enumerate(itens):
        x = -w / 2 + (i + 0.5) * w / n
        if t == 'e':
            with p.frame(x, 0.018, rng.uniform(-0.05, 0.05), 90 + rng.uniform(-6, 6)): espada_em(p, (-0.42, 0, 0), (1, 0, 0), 0.86, (0, 0, 1), rng.choice(('HollowSteel', 'HollowSteelDark')))
        elif t == 's':
            with p.frame(x, 0, 0, rng.uniform(-14, 14)): escudo_em(p, 0, 0.04, 0, 0.44, (0, 90, 0), rng.choice(('CastleBanner', 'CastleRoof', 'PaintGreen')))
        elif t == 'c': elmo_em(p, (x, 0.155, 0.05), 1.0, rng.choice(('HollowSteel', 'HollowSteelDark')), 'AgedGold', False, False, (rng.uniform(-30, 30), 0, 0))
        elif t == 'd':
            with p.frame(x, 0, 0): p.torno([(0.1, 0), (0.14, 0.02), (0.1, 0.13), (0.13, 0.14), (0.04, 0.05)], 'AgedGold', 10)
        with p.frame(x, 0, 0.4, rng.uniform(-12, 12)): p.bloco(-0.05, 0, -0.03, 0.05, 0.007, 0.03, 'EyeWhite')
    p.soltos = True


@quarto
def catalogo():
    y = em('catalogo')
    for i, (z, itens) in enumerate(((3.4, 'esecse'), (-0.2, 'cdesce'))):
        for j, x in enumerate((-10.6, -6.6)):
            m = poe('mesa_reuniao', x, y, z, 0, w=3.4, d=1.3, cor='LabWhite', pe='SteelGrayDark', seed=i * 2 + j)
            poe('lote_reliquias', x, y + 0.755, z, 0, w=3.0, itens=itens if j == 0 else itens[::-1], seed=i * 3 + j)
    for i, (x, z, a) in enumerate(((-10.0, 1.7, 0), (-6.2, 5.0, 170), (-7.0, -1.7, 20), (-11.4, -1.8, 340))): poe('cadeira_giratoria', x, y, z, a, seed=i + 70, cor='LabTeal')
    for i, z in enumerate((-4.4, -1.2, 2.0, 5.2)): par('estante_reliquias', 'catalogo', 'o', z, w=2.6, seed=i, h=2.9)
    poe('mesa_luz', -1.2, y, 3.0, 90, seed=3, alumia=False)
    par('mesa_lab', 'catalogo', 'l', -1.0, w=2.2, microscopios=2, seed=4)
    par('arquivo_gaveta', 'catalogo', 's', -2.6, n=4, seed=4, abertas=(None, 2, None, None), cor='CastleRoof')
    m = posto(1.0, y, 6.4, 270, 71, True)
    carta(9, m)
    par('armadura', 'catalogo', 's', -13.6, pose='solta', seed=12, etiqueta='PEÇA 0113', aceso=False, tabardo='CastleRoof')
    fixa('quadro_negro', 'catalogo', 's', -4.8, 1.7, w=2.2, h=1.2, textos=('NENHUMA TEM', 'CORPO DENTRO'))
    P.papeis(-3.6, y, 0.4, 0, r=1.3, n=10, seed=82)
    P.pilha_lona(-3.4, y, -4.2, 14, seed=4, w=1.8, d=1.2, h=1.1)
    fixa('estandarte', 'catalogo', 'n', -8.6, 3.9, w=1.3, h=3.0, seed=5)
    fixa('estandarte', 'catalogo', 'n', -11.6, 3.9, w=1.3, h=3.0, seed=6, cor='CastleRoof', tipo='tres')
    crosta(0.6, y, -5.0, 0, seed=31, r=1.3)


@quarto
def armaduras():
    y = em('armaduras')
    poe('armadura_presa', 7.6, y, 1.2, 0, seed=1)
    poe('armadura_presa', 10.6, y, 1.2, 0, seed=2, aceso=False, cor='HollowSteelDark')
    poe('foco_cirurgico', 7.6, y + 4.3, 0.8, 0, alto=1.7)
    poe('cela_vidro', 14.4, y, 4.9, 270, w=2.3, d=2.4)
    poe('armadura', 14.6, y + 0.1, 4.9, 270, seed=20, pose='solta', aceso=True, base=None)
    poe('cela_vidro', 14.4, y, 1.6, 270, w=2.3, d=2.4, quebrada=True)
    P.pegadas(13.0, y, 1.6, 270, passos=8, cor='CavernRockDark', curva=0.3)
    poe('cela_vidro', 14.4, y, -1.7, 270, w=2.3, d=2.4, quebrada=False)
    cacho(14.5, y + 0.1, -1.7, 0, seed=7, h=1.7, n=9)
    poe('portico_armadura', 12.2, y, -5.2, 0, seed=1, aceso=True)
    par('mesa_comando', 'armaduras', 'n', 8.2, w=2.6, ligado=True, seed=11)
    fixa('raiox_elmo', 'armaduras', 'o', 0.4, 1.8)
    par('mesa_lab', 'armaduras', 'o', -2.2, w=2.2, microscopios=1, seed=8)
    par('armario_metal', 'armaduras', 's', 6.2, n=3, portas='fef', cor='LabTeal', seed=41)
    titulo('armaduras', 'l', 1.6, 3.35, 'SE PERGUNTAR PELO REI', sub='NÃO RESPONDA', h=0.2, cor='HullRed', letra='EyeWhite')
    placa_sala('armaduras', 'n', 4.5, 2.7, 'PONTE DE COLETA', cor='HullRed', h=0.12)
    P.papeis(9.2, y, 4.6, 0, r=1.1, n=8, seed=83)
    P.camera_tripe(9.2, y, -1.6, 20)
    cartas[10] = (7.9, y + 1.034, 2.1)


@quarto
def reserva():
    y = em('reserva')
    n = 0
    for z in (15.0, 18.4, 21.8, 25.0):
        for x in (-12.4, -9.7):
            n += 1
            if n in (3, 6): continue
            poe('estante_reliquias', x, y, z, 0 if n % 2 else 180, seed=n + 10, h=3.1, niveis=4)
    b = castelo('reserva', 'pecas')
    with b.frame(0, y, 0):
        K.sarcofago(b, 1.6, 0, 15.6, 90, seed=2)
        K.carroca(b, 1.2, 0, 23.4, 200, carga='barris', quebrada=True)
    for i, (x, z, h, l) in enumerate(((-2.4, 14.2, 2.2, 1.0), (3.4, 18.4, 2.6, 1.3), (-1.8, 18.6, 1.9, 1.0), (3.6, 25.2, 2.3, 1.1))): poe('estatua_coberta', x, y, z, i * 70, seed=i, h=h, larga=l)
    for i, (x, z, a) in enumerate(((-2.2, 21.8, 0), (-2.4, 25.4, 6), (3.6, 13.4, 0))): poe('pedra_numerada', x, y, z, a, seed=i + 5)
    for i, x in enumerate((0.6, 1.8)): P.caixote(x, y, 19.8 + i * 0.3, i * 14, seed=i + 5, s=1.0, texto='REINO')
    placa_sala('reserva', 'n', -8.4, 2.7, 'MENOS LIDO, MAIS SEGURO', cor='HullRed', h=0.11)
    crosta(-7.8, y, 25.0, 0, seed=33, r=1.1)
    P.papeis(-5.4, y, 16.4, 0, r=1.0, n=7, seed=84)
    cartas[11] = (0.6, y + 0.93, 19.8)


@quarto
def capela():
    y = em('capela')
    cx, cz, w, d = 13.4, 18.6, 3.15, 8.7
    b = castelo('capela', 'pedra')
    with b.frame(cx, y + 0.013, cz, 0):
        F = K.furo
        furos = [F(0, 0, 1.6, 0, 2.7, 'portal'), F(-w, 2.6, 0.9, 1.3, 3.5, 'vitral'), F(-w, 5.8, 0.9, 1.3, 3.5, 'vitral'), F(w, 2.2, 0.9, 1.3, 3.5, 'vitral'), F(0, d, 1.5, 1.7, 4.0, 'vitral')]
        K.paredes(b, K.ret(-w, w, 0, d), 0, 4.3, 0.5, furos, fora='castelo', dentro='sala', cunhal=0.6, ruinas={1: [(0.0, 4.3), (0.12, 2.0), (0.3, 0.9), (0.5, 1.6), (0.62, 3.2), (0.7, 4.3), (1.0, 4.3)]})
        K.laje(b, -w + 0.4, w - 0.4, 0.4, d - 0.4, 0.06, 0.2, 'CastleStone', piso='cripta', seed=2)
        K.telhado(b, -w - 0.1, w + 0.1, -0.05, d + 0.05, 4.3, 3.3, 'z', oitoes='castelo', caibros=1.5, falhas=[(1, 2.2, 4.6, 0.0, 1.0), (-1, 2.6, 2.2, 0.35, 1.0)], seed=4)
        for z in (2.6, 4.2):
            for s in (-1, 1):
                if (z, s) != (4.2, 1): K.banco_capela(b, s * 1.55, 0.06, z, 180, w=1.7, quebrado=(z, s) == (2.6, 1))
    m = poe('altar_acordo', cx, y + 0.06, cz + d - 1.4, 180, seed=1, w=2.5)
    poe('leitoril', cx - 2.3, y + 0.06, cz + 4.85, 160, seed=1)
    q = m.ponto('mesa')
    papel['abismo_azul'] = (q[0], q[1] + 0.004, q[2], 170, 0)
    poe('numeros', cx, y + 0.5, cz - 0.262, 180, w=3.9, h=3.2, n=10, inicio=11, evita=((-1.3, 1.3, -1, 2.9),), seed=2)
    poe('numeros', cx - w - 0.262, y + 0.4, cz + 4.4, 270, w=6.0, h=3.2, n=12, inicio=40, evita=((-2.4, -0.6, 0.4, 3.0), (0.8, 2.6, 0.4, 3.0)), seed=3)
    poe('andaime', cx + w + 1.0, y, cz + 6.4, 90, w=3.2, d=1.0, niveis=2, h=2.0)
    for i, (x, z, a) in enumerate(((6.6, 19.0, 90), (6.6, 21.2, 84), (6.7, 23.6, 96), (7.0, 26.6, 0), (19.6, 27.0, 0))): poe('pedra_numerada', x, y, z, a, seed=i + 11, n=6 if i % 2 else 5)
    trilho_teto(cx, y + 9.7, cz + 5.6, 0, w=15.6, gancho=4.4, carro=5.6)
    poe('bloco_suspenso', cx + 5.6, y + 4.3, cz + 5.6, 24, seed=1)
    b2 = castelo('capela', 'obra')
    with b2.frame(0, y, 0):
        K.refletor(b2, 17.9, 0, 18.4, 232, h=2.6, alcance=12, forca=2.2)
        K.refletor(b2, 8.6, 0, 26.6, 122, h=2.6, aceso=False)
        K.fita_zebrada(b2, (8.4, 0, 17.6), (11.2, 0, 17.6))
        K.fita_zebrada(b2, (15.4, 0, 17.6), (18.0, 0, 17.6))
    P.quadro_negro(7.9, y, 19.4, 230, seed=2, w=2.0, rodas=True, textos=('CAPELA: 97 PEDRAS', 'FALTA A C58'))
    m = posto(6.4, y, 14.2, 90, 74, True)
    carta(12, m)
    titulo('capela', 'l', 21.4, 4.6, 'CAPELA DO ACORDO', sub='DESMONTADA EM CANDEIA. REMONTADA AQUI.', h=0.34, cor='ClothBlue')
    P.papeis(9.4, y, 16.2, 0, r=0.9, n=6, seed=85)


@peca
def bloco_suspenso(p, rng):
    p.bloco(-0.45, 0, -0.3, 0.45, 0.46, 0.3, 'CastleStoneLight', 0.03)
    for s in (-1, 1): p.cano([(s * 0.3, 0.46, -0.3), (0, 1.0, 0), (s * 0.3, 0.46, 0.3)], 0.014, 'MetalDark', 4)
    p.texto('C58', (0, 0.23, 0.3065), 0.16, 'HullRed')
    p.soltos = True


@quarto
def restauro():
    y = em('restauro')
    b = castelo('restauro', 'quadros', False)
    for i, x in enumerate((-32.0, -30.0, -28.0)): fixa('retrato_rei', 'restauro', 'n', x, 1.75, seed=i + 1, torto=(0, 4, 0)[i])
    with b.frame(0, y, 0):
        K.refletor(b, -31.6, 0, 5.9, 150, h=2.2, alcance=8, forca=1.8)
        K.refletor(b, -28.0, 0, 6.0, 206, h=2.2, aceso=False)
    poe('camera_tripe', -29.8, y, 5.6, 180)
    poe('fundo_foto', -29.8, y, 1.0, 0, seed=1)
    poe('armadura', -29.8, y + 0.02, 1.9, 0, seed=31, pose='guarda', base=None, faltam=('elmo',))
    elmo(-28.6, y + 0.05, 2.6, 30, seed=5, deitado=True, suporte=False, etiqueta=False)
    for i, z in enumerate((-1.0, 3.4)): poe('mesa_antiga', -22.6, y, z, 90, w=2.2, d=1.0, seed=i)
    poe('escudo_chao', -22.6, y + 0.76, -0.8, 40, tipo='mesa', etiqueta=True)
    espada_mesa(-22.6, y + 0.765, 3.5, 80, seed=2)
    for i, (x, z, a) in enumerate(((-23.8, -1.0, 90), (-23.9, 3.0, 70))): poe('cadeira_giratoria', x, y, z, a, seed=i + 90, cor='CastleBanner')
    par('estante_reliquias', 'restauro', 'l', 1.2, w=2.2, seed=25, h=2.7)
    par('armario_metal', 'restauro', 'n', -24.4, n=4, portas='fafe', cor='LabTeal', seed=42)
    poe('estatua_coberta', -33.0, y, 7.0, 0, seed=6, h=1.9)
    P.papeis(-26.4, y, 1.4, 0, r=1.0, n=7, seed=86)


@peca
def retrato_rei(p, rng, w=1.2, h=1.6, torto=0):
    with p.frame(0, 0, 0, 0, 0, torto):
        larg = 0.11
        a, c = w / 2, h / 2
        linhas = [[(-a + r, -c + r, z), (a - r, -c + r, z), (a - r, c - r, z), (-a + r, c - r, z)] for r, z in ((0, 0), (0, 0.045), (0.028, 0.066), (0.055, 0.056), (0.08, 0.062), (larg, 0.03), (larg, 0.004))]
        p.aneis(linhas, lambda i, s: 'AgedGold' if i < 4 else 'AgedGoldDark', (True, False))
        for sx in (-1, 1):
            for sy in (-1, 1): p.torno([(0.066, 0.04), (0.058, 0.074), (0.024, 0.07), (0.014, 0.09)], 'AgedGold', 7, (sx * (a - 0.05), sy * (c - 0.05), 0), 'z', liso=False)
        placa_de(p, 'O REI', (0, -c + 0.052, 0.058), 0.05, 'Brass', 'Black', 0.45, 0.01)
        A, C = a - larg + 0.002, c - larg + 0.002

        def q(pts, cor, n): frente(p, [(max(-0.995, min(0.995, x)) * A, max(-0.995, min(0.995, y)) * C, 0.006 + 0.0042 * n) for x, y in pts], cor)
        manto = ('CastleBanner', 'PaintGreen', 'CastleRoof')[rng.randrange(3)]
        sombra_ = {'CastleBanner': 'CastleBannerDark', 'PaintGreen': 'OliveDark', 'CastleRoof': 'ClothNavy'}[manto]
        q([(-1, -1), (1, -1), (1, 1), (-1, 1)], 'CastleRoofDark', 0)
        q([(-0.2, -0.2), (0.75, -0.4), (0.9, 0.35), (0.55, 0.85), (-0.1, 0.92), (-0.65, 0.6), (-0.8, 0.1)], 'CastleRoof' if manto != 'CastleRoof' else 'DeepBlue', 1)
        q([(-0.99, -1), (0.99, -1), (0.92, -0.52), (0.6, -0.3), (0.2, -0.18), (-0.2, -0.18), (-0.6, -0.3), (-0.92, -0.52)], manto, 2)
        q([(-0.99, -1), (-0.5, -1), (-0.34, -0.26), (-0.6, -0.3), (-0.92, -0.52)], sombra_, 3)
        q([(0.5, -1), (0.99, -1), (0.92, -0.52), (0.6, -0.3), (0.34, -0.26)], sombra_, 3)
        q([(-0.52, -0.38), (0, -0.64), (0.52, -0.38), (0.36, -0.22), (0, -0.4), (-0.36, -0.22)], 'EyeWhite', 4)
        for x, y in ((-0.3, -0.36), (0.3, -0.36), (0, -0.55)): q([(x - 0.02, y), (x, y - 0.03), (x + 0.02, y), (x, y + 0.03)], 'Black', 5)
        q([(-0.13, -0.72), (0, -0.9), (0.13, -0.72), (0, -0.64)], 'AgedGold', 5)
        q([(-0.05, -0.74), (0, -0.82), (0.05, -0.74), (0, -0.7)], 'LumeCyan', 6)
        q([(-0.14, -0.42), (0.14, -0.42), (0.15, -0.1), (-0.15, -0.1)], 'Leather', 5)
        q([(-0.37, -0.22), (-0.12, -0.3), (0.12, -0.3), (0.37, -0.22), (0.38, 0.32), (0.25, 0.54), (-0.25, 0.54), (-0.38, 0.32)], 'AshBark', 6)
        q([(-0.13, -0.22), (0.13, -0.22), (0.25, -0.04), (0.28, 0.2), (0.22, 0.42), (0, 0.5), (-0.22, 0.42), (-0.28, 0.2), (-0.25, -0.04)], 'Skin', 7)
        q([(-0.2, 0.0), (-0.08, 0.055), (0.08, 0.055), (0.2, 0.0), (0.26, 0.06), (0.17, -0.3), (0, -0.5), (-0.17, -0.3), (-0.26, 0.06)], 'AshBark', 8)
        q([(-0.09, -0.05), (0.09, -0.05), (0.06, -0.085), (-0.06, -0.085)], 'CastleBannerDark', 9)
        q([(-0.03, 0.07), (0.05, 0.07), (0.02, 0.24), (-0.01, 0.24)], 'Leather', 9)
        for g in (-1, 1):
            q([(g * 0.07, 0.2), (g * 0.17, 0.2), (g * 0.16, 0.25), (g * 0.08, 0.25)], 'EyeWhite', 9)
            q([(g * 0.1, 0.2), (g * 0.14, 0.2), (g * 0.14, 0.25), (g * 0.1, 0.25)], 'Black', 10)
            q([(g * 0.05, 0.285), (g * 0.2, 0.3), (g * 0.19, 0.325), (g * 0.05, 0.31)], 'AshBark', 9)
        q([(-0.31, 0.42), (0.31, 0.42), (0.37, 0.78), (0.18, 0.62), (0, 0.88), (-0.18, 0.62), (-0.37, 0.78)], 'AgedGold', 10)
        for x, y in ((-0.18, 0.5), (0, 0.54), (0.18, 0.5)): q([(x - 0.03, y), (x, y - 0.04), (x + 0.03, y), (x, y + 0.04)], 'LumeCyan' if x == 0 else 'CastleBanner', 11)
    p.soltos = True


@peca
def fundo_foto(p, rng, w=3.0, h=2.7):
    for s in (-1, 1):
        p.cano([(s * w / 2, 0, -0.2), (s * w / 2, h, -0.2)], 0.022, 'MetalDark', 6)
        for a in (-0.3, 0.3): p.cano([(s * w / 2, 0.4, -0.2), (s * w / 2 + a, 0.012, -0.2 + a)], 0.012, 'MetalDark', 4)
    p.cano([(-w / 2 - 0.1, h, -0.2), (w / 2 + 0.1, h, -0.2)], 0.05, 'EyeWhite', 8)
    p.folha([[(x, yy, z) for x in (-w / 2 + 0.1, 0, w / 2 - 0.1)] for yy, z in ((h, -0.15), (1.0, -0.15), (0.35, -0.08), (0.1, 0.12), (0.014, 0.45), (0.014, 1.9))], 'EyeWhite', 0.006)
    p.soltos = True


@quarto
def corredor_s2():
    y = em('corredor_s2')
    placa_sala('corredor_s2', 'n', -8.0, 2.76, 'LABORATÓRIO DE LUME', cor='LabTeal', h=0.12)
    placa_sala('corredor_s2', 'n', 6.2, 2.76, 'AR LIMPO', cor='ClothBlue', h=0.13)
    placa_sala('corredor_s2', 'n', 12.7, 2.6, 'SUBESTAÇÃO', cor='Hazard', letra='Black', h=0.11)
    placa_sala('corredor_s2', 's', -9.0, 2.86, 'SALA 11', cor='BrassDark', h=0.14)
    placa_sala('corredor_s2', 'o', 10.1, 2.7, 'LAMPISTERIA\nMINA', cor='PaintGreen', h=0.1)
    fixa('extintor', 'corredor_s2', 'n', -4.4, 0.5, 0.04)
    crosta(3.6, y, 10.6, 0, seed=41, r=1.2)
    cacho(4.2, y, 11.0, 0, seed=11, h=1.3, n=7)
    fixa('veias', 'corredor_s2', 's', 4.0, 1.7, seed=14, r=1.5, superficie='parede')
    veias(-2.0, salas['corredor_s2'].topo, 10.2, 0, seed=15, r=1.4, superficie='teto')
    crosta(-13.8, y, 11.0, 0, seed=42, r=1.0)
    P.vagonete(15.4, y - 0.058, 10.9, 90, seed=1, carga=None, cor='CastleRoof')
    P.papeis(-6.4, y, 10.2, 0, r=0.9, n=6, seed=87)
    par('cilindro_gas', 'corredor_s2', 's', 8.6, n=3, seed=2)


@quarto
def lab_lume():
    y = em('lab_lume')
    for i, (x, e, t) in enumerate(((-13.4, 'azul', '06/87'), (-11.0, 'azul', '03/90'), (-8.6, 'fundo', '11/92'), (-6.2, 'misto', '05/94'), (-3.8, 'vermelho', '12/08'))): poe('coluna_ensaio', x, y, 0.6, 0, seed=i + 1, estado=e, data=t)
    titulo('lab_lume', 'o', 0.6, 3.2, 'O LUME MUDA DE COR QUANDO SE CORTA', h=0.16, cor='HullRed', letra='EyeWhite')
    par('mesa_lab', 'lab_lume', 'o', 5.0, w=2.6, estante=True, seed=11, microscopios=2)
    for i, x in enumerate((-12.6, -3.0)): par('mesa_lab', 'lab_lume', 's', x, w=2.2, seed=13 + i, pia=i == 1, microscopios=i)
    poe('mesa_lab', -9.6, y, -4.4, 0, w=3.0, seed=17, pia=False)
    for i, (x, z, a) in enumerate(((-9.4, -3.3, 176), (-12.2, 6.2, 10), (-2.0, 6.0, 340))): poe('cadeira_giratoria', x, y, z, a, seed=i + 100, cor='LabTeal')
    poe('berco_cilindros', 0.6, y, 4.4, 90, seed=2, n=3, niveis=2, estados='aafvv-')
    for i, (x, z, e) in enumerate(((-14.6, 3.0, 'azul'), (-14.5, 2.3, 'fundo'), (-1.0, -5.6, 'vermelho'))): poe('cilindro_lume', x, y, z, 0, seed=i, estado=e)
    espinho(-2.4, y, -1.6, 0, seed=12, h=2.6, n=7, r=0.34)
    crosta(-4.0, y, -0.6, 0, seed=44, r=1.6, n=20)
    crosta(-1.2, y, -3.0, 0, seed=45, r=1.4)
    veias(-3.4, salas['lab_lume'].topo, -1.0, 0, seed=16, r=2.2, superficie='teto')
    m = posto(-14.4, y, -1.4, 90, 76, False)
    carta(13, m)
    P.papeis(-8.0, y, 3.4, 0, r=1.3, n=10, seed=88)
    fixa('quadro_negro', 'lab_lume', 's', -10.4, 1.7, w=1.6, h=1.1)


@quarto
def limpa_2():
    y = em('limpa_2')
    fixa('chuveiro_descon', 'limpa_2', 'l', 4.4, 0.0)
    par('banco_espera', 'limpa_2', 'o', 5.0, n=3, cor='PlasterSky')
    placa_sala('limpa_2', 's', 4.2, 2.0, 'AR LIMPO', cor='ClothBlue', h=0.11)


@quarto
def eletrica():
    y = em('eletrica')
    par('quadro_eletrico', 'eletrica', 'o', 4.4, n=5, h=2.2, aberto=2, seed=2)
    par('quadro_eletrico', 'eletrica', 'l', 3.2, n=4, h=2.2, seed=3)
    par('gerador', 'eletrica', 'l', 6.4, seed=1, cor='CastleRoof')
    placa_sala('eletrica', 's', 10.6, 2.5, 'ALTA TENSÃO', cor='Hazard', letra='Black', h=0.12, simbolo='raio')
    P.tubulacao([(9.9, y + 3.6, 1.2), (15.6, y + 3.6, 1.2)], raio=0.07, cor='MetalPlateDark', teto=y + 4.0, lados=8)
    P.poca_agua(12.4, y, 5.4, 0, r=0.6)


@quarto
def amostras():
    y = em('amostras')
    par('estante_amostras', 'amostras', 'n', 5.2, n=8, acesas=3, camada=1, liquido='LumeCyan', seed=1)
    par('gavetas_frias', 'amostras', 'n', 11.0, colunas=4, linhas=3, aberta=5, seed=1)
    par('mesa_lab', 'amostras', 's', 9.6, w=2.6, estante=True, seed=21, microscopios=1)
    poe('cadeira_giratoria', 9.6, y, -1.5, 190, seed=110, cor='LabTeal')
    for i, (x, e) in enumerate(((14.6, 'azul'), (15.2, 'vermelho'))): poe('cilindro_lume', x, y, -0.5, 0, seed=i + 5, estado=e)
    P.papeis(6.0, y, -2.4, 0, r=0.9, n=6, seed=89)


@quarto
def bombas():
    y = em('bombas')
    for i, (x, z, a, e, pa) in enumerate(((24.2, -8.4, 0, 'azul', False), (31.6, -8.4, 180, 'fundo', True), (24.2, -23.6, 0, 'vermelho', False), (31.0, -21.6, 180, 'vermelho', True))): poe('bomba_lume', x, y, z, a, seed=i, estado=e, parada=pa)
    poe('tanque_lume', 33.8, y, -2.4, 180, h=6.8, r=1.45, estado='azul', nivel=0.35)
    poe('tanque_lume', 19.0, y, -27.0, 45, h=6.8, r=1.45, estado='vermelho', nivel=0.9)
    alto = S2 + 7.2
    tubo_lume(((16.5, -7.2, -19.4), (20.0, -7.2, -19.4), (20.0, alto, -19.4), (20.0, alto, -8.4), (23.85, alto, -8.4), (23.85, y + 4.6, -8.4)), raio=0.24, estado='fundo', teto=y + 8.6)
    tubo_lume(((16.5, -7.2, -21.0), (21.2, -7.2, -21.0), (21.2, alto - 0.7, -21.0), (21.2, alto - 0.7, -23.6), (23.85, alto - 0.7, -23.6), (23.85, y + 4.6, -23.6)), raio=0.24, estado='vermelho', teto=y + 8.6)
    tubo_lume(((16.5, -7.2, -22.6), (18.4, -7.2, -22.6), (18.4, alto - 1.4, -22.6), (18.4, alto - 1.4, -15.6), (31.35, alto - 1.4, -15.6), (31.35, alto - 1.4, -21.6), (31.35, y + 4.6, -21.6)), raio=0.24, estado='vermelho', teto=y + 8.6)
    tubo_lume(((23.0, y + 0.9, -9.7), (23.0, y + 0.9, -12.6), (33.6, y + 0.9, -12.6), (33.6, y + 0.9, -5.4)), raio=0.18, estado='azul', piso=y)
    par('mesa_comando', 'bombas', 's', 22.0, w=3.4, cor='CastleRoof', ligado=True, seed=31)
    par('quadro_eletrico', 'bombas', 's', 26.8, n=5, h=2.1, seed=8)
    par('prateleira_industrial', 'bombas', 'l', -13.4, w=2.6, h=2.4, carga='mista', cheia=0.6, seed=9)
    espinho(28.0, y, -26.2, 0, seed=13, h=4.6, n=8, r=0.55)
    crosta(26.2, y, -26.4, 0, seed=46, r=2.2, n=26)
    crosta(30.8, y, -25.4, 0, seed=47, r=1.6)
    fixa('veias', 'bombas', 'n', 26.0, 3.4, seed=17, r=2.6, superficie='parede')
    fixa('veias', 'bombas', 'o', -24.4, 2.6, seed=18, r=2.0, superficie='parede')
    titulo('bombas', 's', 31.0, 4.6, 'CASA DE BOMBAS', sub='NÃO DESLIGUE A BOMBA 3', h=0.42, cor='CastleRoof', letra='EyeWhite')
    placa_sala('bombas', 'l', -27.6, 3.5, 'PLANO INCLINADO', cor='HullRed', h=0.16)
    for i, (x, z) in enumerate(((18.0, -8.2), (18.7, -8.8))): P.barril(x, y, z, i * 40, seed=i + 3, cor='CastleRoof', lados=10)
    P.papeis(20.4, y, -5.2, 0, r=1.2, n=7, seed=90)
    P.balde(26.4, y, -15.6, 0)
    trilho_teto(27.6, y + 8.3, -8.4, 0, w=16.0, gancho=2.2, carro=3.0, sobe=0.3)


@quarto
def vela_sala():
    s = salas['vela']
    y = em('vela')
    poe('vela_eterna', -9.2, y, 16.2, 180, seed=1)
    cordao([(-9.2 + math.cos(math.radians(a)) * 1.5, y, 16.2 + math.sin(math.radians(a)) * 1.5) for a in range(-60, 241, 60)], cor='CastleBanner')
    poe('registrador', -12.9, y, 16.6, 90, seed=1, cor='PlasterMint')
    monte_papel(-12.3, y, 18.4, 0, seed=2, r=1.0, h=0.75, voltas=17)
    monte_papel(-12.9, y, 13.6, 0, seed=3, r=0.8, h=0.5, voltas=11)
    P.tubulacao([(-12.5, y + 0.02, 16.2), (-9.7, y + 0.02, 16.2)], raio=0.015, cor='Rubber', lados=5, colide=False)
    fixa('mural_velas', 'vela', 's', -9.2, 1.75, w=6.6, h=2.2, seed=1)
    m = poe('mesa_antiga', -5.35, y, 16.6, 270, w=1.8, d=0.85, seed=1)
    poe('cadeira_madeira', -6.4, y, 16.5, 265, seed=1)
    q = m.ponto('tampo')
    papel['abismo_amarelo'] = (q[0] - 0.1, q[1] + 0.004, q[2] + 0.2, 270, 0)
    fixa('relogio', 'vela', 'l', 14.2, 2.5)
    titulo('vela', 'n', -12.0, 2.2, '11,4 CM', sub='A MESMA MEDIDA DESDE 1987', h=0.26, cor='CastleBannerDark', letra='AgedGold', w=2.6)
    poe('cadeira_madeira', -7.6, y, 13.6, 30, seed=2)


@quarto
def lampisteria():
    y = em('lampisteria')
    fixa('quadro_lampadas', 'lampisteria', 'o', 6.4, 0.45, seed=2, linhas=3)
    par('banco_vestiario', 'lampisteria', 's', -28.6, w=2.2, seed=6)
    poe('balcao_lampadas', -29.4, y, 6.4, 90, seed=1)
    par('armario_metal', 'lampisteria', 'n', -30.4, n=4, portas='ffef', cor='CastleRoof', seed=43)
    par('prateleira_industrial', 'lampisteria', 'n', -22.4, w=2.2, h=2.2, carga='mista', cheia=0.7, seed=10)
    P.vagonete(-23.6, y - 0.058, 6.4, 30, seed=2, cor='CastleRoof', carga=None)
    fixa('quadro_avisos', 'lampisteria', 's', -23.6, 1.6, w=1.8, titulo='TURNOS', seed=5)
    titulo('lampisteria', 's', -26.8, 2.7, 'QUEM DESCE LEVA A LUZ', sub='QUEM SOBE DEVOLVE', h=0.18, cor='PaintGreen', letra='EyeWhite')
    P.papeis(-25.4, y, 5.0, 0, r=1.0, n=6, seed=91)
    fixa('relogio', 'lampisteria', 'l', 4.6, 2.5)
    fixa('prateleira_quatro', 'lampisteria', 'l', 6.6, 1.32, seed=1)
    cartas[0] = (-29.35, y + 1.03, 5.6)


@peca
def balcao_lampadas(p, rng, w=4.4):
    p.bloco(-w / 2 + 0.03, 0.08, -0.29, w / 2 - 0.03, 0.94, 0.29, 'PaintGreen')
    p.bloco(-w / 2 + 0.0, 0, -0.27, w / 2 - 0.0, 0.1, 0.33, 'Black', 0.01)
    p.bloco(-w / 2 - 0.05, 0.955, -0.38, w / 2 + 0.05, 1.02, 0.4, 'PlankDark', 0.018)
    p.bloco(-w / 2 - 0.015, 0.9, -0.33, w / 2 + 0.015, 0.957, 0.35, 'WoodDark', 0.014)
    n = max(3, round(w / 0.75))
    for i in range(n + 1):
        x = -w / 2 + 0.055 + (w - 0.11) * i / n
        p.bloco(x - 0.045, 0.09, 0.27, x + 0.045, 0.905, 0.318, 'WoodDark', 0.012)
    for i in range(n):
        x0, x1 = -w / 2 + 0.055 + (w - 0.11) * i / n + 0.09, -w / 2 + 0.055 + (w - 0.11) * (i + 1) / n - 0.09
        p.bloco(x0, 0.19, 0.28, x1, 0.83, 0.306, mv.tom('PaintGreen') if mv.tom('PaintGreen') != 'PaintGreen' else 'OliveDark', 0.012)
    p.cano([(-w / 2 + 0.1, 0.2, 0.43), (w / 2 - 0.1, 0.2, 0.43)], 0.022, 'Brass', 8)
    for s in (-1, 0, 1): p.barra((s * (w / 2 - 0.25), 0.2, 0.3), (s * (w / 2 - 0.25), 0.2, 0.43), 0.03, 0.03, 'Brass')
    for i in range(5):
        x = -w / 2 + 0.5 + i * (w - 1.0) / 4
        z = rng.uniform(-0.12, 0.12)
        p.torno([(0.07, 1.019), (0.07, 1.03), (0.058, 1.04), (0.058, 1.1), (0.045, 1.12), (0.045, 1.24), (0.056, 1.25), (0.05, 1.275), (0.018, 1.3)], lambda q, s: 'KhakiLight' if q == 4 else 'Brass' if q > 4 else 'SteelGrayDark', 10, (x, 0, z), liso=False)
        p.cano([(x - 0.045, 1.25, z), (x - 0.04, 1.36, z), (x + 0.04, 1.36, z), (x + 0.045, 1.25, z)], 0.006, 'MetalDark', 4)
        placa_de(p, '%02d' % (i * 7 + 12), (x + 0.16, 1.055, z + 0.06), 0.04, 'Brass', 'Black', 0.4, 0.008)
        p.bloco(x + 0.11, 1.019, z + 0.02, x + 0.21, 1.03, z + 0.07, 'Brass')
    p.solido(-w / 2, 0, -0.34, w / 2, 1.02, 0.34)
    p.ponto('tampo', w * 0.18, 1.024, 0.1)
    p.soltos = True


@quarto
def banho():
    y = em('banho')
    for i in range(5): par('chuveiro', 'banho', 'n', -31.2 + i * 1.0, seed=i)
    par('banco_vestiario', 'banho', 's', -29.8, w=2.0, seed=7)
    P.poca_agua(-29.6, y, -2.0, 0, r=0.8)


@quarto
def vestiario():
    y = em('vestiario')
    teto_ = salas['vestiario'].topo
    n = 0
    cores = ('ClothNavy', 'JumpOrange', 'ClothOlive', 'CastleBanner', 'ClothNavy')
    for i in range(6):
        for j in range(5):
            x, z = -33.8 + i * 2.75, -20.8 + j * 3.3
            if x > -24 and z < -14 and z > -19: continue
            n += 1
            vazio = n % 5 == 2
            baixo = n in (7, 16, 21)
            cesto_roupa(x + 0.3 * math.sin(n * 2.1), teto_, z + 0.3 * math.cos(n * 1.7), n * 40, seed=n % 4, cai=6.2 if baixo else (3.7 + (n * 7 % 5) * 0.32), cor=cores[n % 5], capacete=('MechaYellow', 'ClothWhite', 'HullRed')[n % 3], vazio=vazio)
    for i, (x, z) in enumerate(((-31.0, -8.0), (-25.4, -8.0), (-31.0, -12.6), (-25.4, -20.6), (-31.0, -20.6))): poe('banco_vestiario', x, y, z, 0, w=2.6, seed=i + 9, coisas=i % 3 == 0)
    par('armario_metal', 'vestiario', 'n', -33.0, n=5, portas='ffeff', cor='CastleRoof', seed=44)
    fixa('cremalheiras', 'vestiario', 'l', -8.6, 0.0, seed=1)
    titulo('vestiario', 's', -30.6, 4.4, 'TURNO DA MANHÃ', sub='40 DESCERAM', h=0.36, cor='PaintGreen', letra='EyeWhite')
    placa_sala('vestiario', 'o', -16.0, 3.1, 'MINA', cor='HullRed', h=0.22)
    placa_sala('vestiario', 'l', -16.4, 2.72, 'NÚCLEO', cor='HullRed', h=0.16)
    crosta(-34.6, y, -12.0, 0, seed=51, r=1.6)
    cacho(-35.0, y, -12.4, 0, seed=13, h=1.6, n=8)
    P.papeis(-27.0, y, -15.4, 0, r=1.2, n=7, seed=92)


@peca
def cremalheiras(p, rng, w=6.0, n=14):
    p.bloco(-w / 2, 1.0, 0, w / 2, 1.16, 0.06, 'PlankDark')
    for i in range(n):
        x = -w / 2 + 0.25 + i * (w - 0.5) / (n - 1)
        p.cano([(x - 0.06, 1.14, 0.06), (x - 0.06, 1.12, 0.14), (x + 0.06, 1.04, 0.14), (x + 0.06, 1.02, 0.06)], 0.012, 'MetalLight', 4)
        p.cano([(x, 1.08, 0.13), (x + 0.02, 1.6, 0.1), (x, 8.19, 0.16)], 0.01, 'MetalDark', 3)
        p.bloco(x - 0.05, 0.86, 0.0, x + 0.05, 0.96, 0.02, 'Brass')
    p.soltos = True


@quarto
def tunel_o():
    y = em('tunel_o')
    crosta(-15.2, y, -17.6, 0, seed=52, r=0.8)
    fixa('veias', 'tunel_o', 'n', -15.6, 1.5, seed=19, r=1.2, superficie='parede')


@quarto
def plano():
    y = em('plano')
    s = salas['plano']
    P.vagonete(41.4, y + 0.096, -27.6, 0, seed=3, cor='CastleRoof', carga=None)
    b = castelo('plano', 'carro')
    poe('carro_plano', 41.4, S2 + 6.6, -25.4 + 6.6 / (T - S2) * 15.0, 0, seed=1)
    placa_sala('plano', 'l', -27.0, 2.6, 'NÃO SUBA NO CARRO', cor='HullRed', h=0.14)
    crosta(39.0, y, -28.6, 0, seed=53, r=1.1)
    fixa('veias', 'plano', 'n', 39.4, 3.0, seed=20, r=1.8, superficie='parede')
    poe('cilindro_lume', 38.6, y, -28.9, 0, seed=9, estado='vazio')
    P.papeis(39.6, y, -27.0, 0, r=0.8, n=5, seed=93)


@peca
def carro_plano(p, rng, w=1.7, d=2.6):
    g = math.degrees(math.atan2(10.15, 15.0))
    p.prisma([(-d / 2, -0.42), (d / 2, 1.32), (d / 2, 1.42), (-d / 2, 1.42)], 'x', -w / 2 + 0.1, w / 2 - 0.1, 'MetalPlateDark')
    p.bloco(-w / 2, 1.42, -d / 2, w / 2, 1.52, d / 2, 'Hazard', 0.012)
    for s in (-1, 1):
        for z in (-d / 2 + 0.05, d / 2 - 0.05): p.bloco(s * (w / 2 - 0.05) - 0.04, 1.52, z - 0.04, s * (w / 2 - 0.05) + 0.04, 2.37, z + 0.04, 'SteelGrayDark')
        p.bloco(s * (w / 2 - 0.05) - 0.025, 2.27, -d / 2, s * (w / 2 - 0.05) + 0.025, 2.37, d / 2, 'SteelGrayDark')
        for z in (-0.8, 0.8): p.torno([(0.2, s * 0.45 - 0.05), (0.2, s * 0.45 + 0.05)], 'MetalDark', 10, (0, z * 0.6767 + 0.42, z), 'x')
    for i in range(2):
        with p.frame(-0.35 + i * 0.7, 1.52, 0.1): p.torno([(0.24, 0), (0.24, 0.16), (0.19, 0.18)], 'SteelGrayDark', 10)
        p.torno([(0.17, 1.68), (0.17, 2.52)], 'NadirRed', 8, (-0.35 + i * 0.7, 0, 0.1), em='g')
        p.torno([(0.21, 2.52), (0.24, 2.54), (0.24, 2.66), (0.1, 2.74)], 'SteelGrayDark', 10, (-0.35 + i * 0.7, 0, 0.1))
    p.solido(-w / 2, 0.9, -d / 2, w / 2, 2.6, d / 2)
    p.soltos = True


@quarto
def nucleo():
    y = em('nucleo')
    estilhaco(base_nucleo.x, base_nucleo.y, base_nucleo.z, 0, seed=3)
    haste_sonda(base_nucleo.x, base_nucleo.y, base_nucleo.z, 0, seed=1)
    for i, (x, z, r, n) in enumerate(((-1.6, -13.6, 3.0, 24), (5.4, -17.8, 2.6, 20), (7.4, -23.6, 2.8, 22), (3.4, -29.6, 2.6, 20), (-4.6, -30.4, 2.4, 18), (-7.8, -24.4, 2.3, 17), (-7.2, -17.2, 2.4, 18), (10.6, -28.0, 1.7, 14), (-1.0, -9.6, 1.5, 13))): crosta(x, y, z, i * 40, seed=60 + i, r=r, n=n, alto=0.24)
    for i, (x, z, h, r) in enumerate(((10.6, -14.6, 3.6, 0.42), (11.4, -24.8, 4.4, 0.5), (4.8, -32.4, 3.4, 0.4), (-11.0, -14.4, 2.8, 0.34))): espinho(x, y, z, i * 70, seed=30 + i, h=h, n=6, r=r)
    lume(0.9, y, -13.2, 0, seed=3, h=1.8, n=9, base='CavernRockDark')
    lume(-2.6, y, -12.4, 60, seed=4, h=1.1, n=7, base='CavernRockDark')
    lume(2.6, y, -11.6, 20, seed=6, h=0.8, n=6, base='CavernRockDark')
    n = len(salas['nucleo'].pts)
    for i, (lado, f, alto, r) in enumerate(((1, 0.5, 6.0, 3.0), (2, 0.4, 3.0, 2.6), (3, 0.35, 12.0, 3.2), (5, 0.5, 10.0, 3.4), (6, 0.6, 5.0, 3.0), (7, 0.5, 11.0, 3.0), (0, 0.5, 13.0, 2.8), (0, 0.2, 4.0, 2.4))):
        a, d, comp, nn = salas['nucleo'].aresta(lado)
        p = a + d * comp * f + nn * folga
        veias(p.x, y + alto, p.z, math.degrees(math.atan2(nn.x, nn.z)), seed=70 + i, r=r, n=6, grosso=0.09, superficie='parede')
    for i, z in enumerate((-19.4, -21.0, -22.6)): tubo_lume(((1.6 + 0.4 * i, -8.2 + 0.3 * i, z), (4.6, -7.2, z), (13.55, -7.2, z)), raio=0.24, estado=('fundo', 'vermelho', 'vermelho')[i], cada=2.4)
    poe('perfuradora', 4.2, S1, -14.6, 214, seed=1)
    for i, (x, z, a) in enumerate(((2.6, -14.1, 60), (6.1, -15.6, 0))): poe('cilindro_lume', x, S1, z, a, seed=20 + i, estado=('fundo', 'vermelho')[i], h=1.2, r=0.17)
    poe('camera_tripe', 5.9, T, -8.0, 200)
    P.papeis(-6.8, y, -10.6, 0, r=0.9, n=6, seed=95)
    P.esqueleto(-7.0, y, -9.4, 140, seed=13, pose='deitado', roupa='LabWhite')
    obra('placa', 11.16, S2 + 1.9, -12.46, 225, texto='412', cor='HullRed', h=0.4)


@quarto
def refugio():
    y = em('refugio')
    poe('beliche', 2.75, y, -2.6, 0, seed=9, manta='PlasterSky', arrumada=True)
    par('prateleira_industrial', 'refugio', 'o', -2.4, w=2.0, h=2.1, carga='mista', cheia=0.9, seed=12, cor='EyeWhite', viga='PlasterSky')
    par('chuveiro_descon', 'refugio', 'o', -5.2)
    placa_sala('refugio', 'n', 2.2, 2.2, 'AR LIMPO', cor='ClothBlue', h=0.12)
    fixa('riscos', 'refugio', 'l', -4.8, 1.5, colunas=7, linhas=4)


@quarto
def corredor_s3():
    y = em('corredor_s3')
    placa_sala('corredor_s3', 'n', -2.6, 2.4, 'REFÚGIO 3', seta='esq', cor='ClothBlue', h=0.12)
    placa_sala('corredor_s3', 's', -12.0, 2.4, 'MINA', seta='dir', cor='HullRed', h=0.14)
    P.trilho(((-18.8, y, 3.5), (-6.4, y, 3.5)), brita=False)
    P.vagonete(-8.2, y + 0.096, 3.5, 90, seed=4, cor='CastleRoof')
    crosta(-15.4, y, 1.6, 0, seed=71, r=1.0)
    crosta(1.6, y, 3.6, 0, seed=72, r=0.9)
    fixa('veias', 'corredor_s3', 'n', -11.0, 1.6, seed=21, r=1.4, superficie='parede')
    P.papeis(-4.6, y, 2.2, 0, r=0.7, n=4, seed=96)


@quarto
def antessala():
    y = em('antessala')
    for s in (-1, 1): poe('armadura', -17.3, y, 25.2 + s * 1.75, 270, seed=50 + s, pose='guarda', base=None, cor='HollowSteelDark', aceso=False, tabardo='CastleBannerDark')
    crosta(-19.0, y, 23.6, 0, seed=73, r=0.7)
    crosta(-18.8, y, 26.8, 0, seed=74, r=0.6)
    fixa('veias', 'antessala', 's', -18.4, 1.8, seed=22, r=1.1, superficie='parede')


@quarto
def acordo():
    y = em('acordo')
    m = poe('mesa_dupla', -11.2, y, 25.2, 90, seed=1)
    poe('cadeira_vazia', -11.2, y, 27.4, 180, seed=1, tipo='pedra')
    poe('cadeira_vazia', -11.2, y, 23.0, 0, seed=2)
    poe('cadeira_vazia', -8.6, y, 25.2, 270, seed=3)
    q = m.ponto('papel')
    papel['abismo_vermelho'] = (q[0], q[1] + 0.005, q[2], 90, 0)
    poe('relevo_acordo', -6.002, y, 25.2, 270, seed=1)
    for i in range(13):
        a = math.tau * i / 13 + 0.2
        rr = 2.35 + 0.5 * math.sin(i * 2.3)
        x, z = -8.6 + math.cos(a) * rr, 25.2 + math.sin(a) * rr
        if x > -7.9 or x < -11.9 or (abs(x + 11.2) < 1.3 and abs(z - 25.2) < 2.8): continue
        crosta(x, y, z, i * 40, seed=80 + i, r=0.72, n=9, alto=0.12, lascas=1)
    for i, (x, z) in enumerate(((-14.6, 21.6), (-14.8, 28.8), (-10.0, 28.9), (-10.2, 21.5))): crosta(x, y, z, 0, seed=100 + i, r=1.15, n=14)
    for i, (x, z, h) in enumerate(((-15.4, 21.2, 2.2), (-15.4, 29.2, 2.6), (-9.4, 29.5, 2.0), (-9.6, 20.9, 2.3))): cacho(x, y, z, i * 80, seed=40 + i, h=h, n=9)
    for i, (lado, u) in enumerate((('n', -11.0), ('s', -10.6), ('o', 28.4), ('o', 22.0))): fixa('veias', 'acordo', lado, u, 2.0, seed=90 + i, r=1.7, n=7, superficie='parede')
    veias(-10.0, salas['acordo'].topo, 25.2, 0, seed=95, r=2.6, n=9, grosso=0.07, superficie='teto')


@peca
def relevo_acordo(p, rng, w=5.4, h=3.2):
    p.bloco(-w / 2, 0.45, 0, w / 2, 0.45 + h, 0.12, 'CastleStone', 0.03)
    p.bloco(-w / 2 + 0.16, 0.6, 0.1, w / 2 - 0.16, 0.3 + h, 0.14, 'CastleStoneDark')
    clausulas(p, 0, 0.45 + h * 0.6, 0.1465, 0.62, 'AgedGold', 2.6)
    p.bloco(-1.5, 0.78, 0.13, 1.5, 1.42, 0.165, 'SteelGrayLight', 0.006)
    for i, t in enumerate(('NINGUÉM CHEGA', 'NINGUÉM SAI', 'NADA ACABA')): p.texto(t, (0, 1.28 - i * 0.18, 0.1715), 0.1, 'Black')
    p.soltos = True


@quarto
def escada_c():
    y = em('escada_c')
    placa_sala('escada_c', 'l', 5.2, 2.2, 'EMERGÊNCIA', cor='PaintGreen', h=0.13, luminosa=True)


def no_piso(x, z): return float(piso_mina(np.array([x]), np.array([z]))[0])


@quarto
def mina_moveis():
    y = em('salao', 'mina', S3)
    poe('britador', -38.0, no_piso(-38.0, 17.4), 17.4, 90, seed=1)
    esteira(((-35.6, S3 + 0.7, 11.6), (-37.6, S3 + 4.3, 15.2)), seed=2, w=0.8, piso=S3)
    poe('guincho_mina', -32.4, S3 + 0.02, 29.9, 180, seed=1)
    P.torre_luz(-29.8, S3 + 0.02, 27.4, 190, seed=1, h=4.0, alcance=15, forca=2.6, cor='Hazard')
    for i, (x, z, h) in enumerate(((-41.6, 23.6, 2.2), (-35.4, 30.6, 2.6), (-24.6, 28.4, 2.0), (-41.0, 26.8, 1.7))): lume(x, no_piso(x, z), z, i * 50, seed=i + 10, h=h, n=9, cor='LumeBlue' if i % 2 == 0 else 'LumeCyan')
    for i, (x, z, h, r) in enumerate(((-24.8, 18.8, 3.2, 0.4), (-39.4, 12.8, 2.4, 0.32))): espinho(x, no_piso(x, z), z, i * 50, seed=i + 60, h=h, n=7, r=r)
    crosta(-26.6, S3 + 0.0, 17.6, 0, seed=111, r=1.4, n=16)
    crosta(-28.6, S3 + 0.02, 13.4, 0, seed=112, r=1.4)
    for i, (x, z, a) in enumerate(((-33.6, 11.2, 8), (-26.2, 21.2, 60))): P.vagonete(x, no_piso(x, z) + 0.02 * i - 0.03, z, a, seed=i + 5, cor='CastleRoof', tombado=i == 1)
    P.trilho(((-30.6, S3 + 0.0, 5.6), (-31.8, S3 + 0.0, 11.0), (-31.8, S3 + 0.0, 14.4)), brita=False)
    for i, (x, z) in enumerate(((-28.2, 28.8), (-27.3, 29.2))): P.barril(x, S3, z, i * 50, seed=i + 7, cor='CastleRoof', lados=10)
    poe('berco_cilindros', -41.0, S3 + 0.02, 21.0, 90, seed=5, n=3, niveis=2, estados='a-vf-a')
    y = em('gruta_moveis', 'gruta', S3)
    for pts, raios in galerias[:1]:
        for i in range(len(pts) - 1):
            (xa, za), (xb, zb) = pts[i], pts[i + 1]
            comp = math.hypot(xb - xa, zb - za)
            n = max(1, round(comp / 4.6))
            for q in range(n):
                t = (q + 0.5) / n
                x, z, r = xa + (xb - xa) * t, za + (zb - za) * t, raios[i] + (raios[i + 1] - raios[i]) * t
                if z > 9 or (x > -13 and i == 0): continue
                poe('escora', x, no_piso(x, z), z, math.degrees(math.atan2(xb - xa, zb - za)), seed=i * 3 + q, w=r * 2 - 1.0, h=2.55, torta=((i + q) % 3 - 1) * 1.5)
    P.trilho(((-15.0, S3, -31.8), (-20.5, S3, -30.0), (-24.4, S3, -24.0), (-25.8, S3, -14.0), (-27.8, S3, -4.0), (-30.4, S3, 5.0)), brita=False, seed=2)
    P.vagonete(-25.4, no_piso(-25.4, -16.4) + 0.03, -16.4, 4, seed=8, cor='CastleRoof', tombado=True)
    for i, (x, z, h) in enumerate(((-27.0, -20.0, 1.2), (-30.2, -1.6, 1.4), (-22.6, 1.8, 0.9), (-16.8, -33.2, 1.1))): lume(x, no_piso(x, z), z, i * 70, seed=i + 20, h=h, n=7, cor=('LumeCyan', 'LumeBlue', 'LumeViolet', 'LumeBlue')[i])
    for i, (x, z, h) in enumerate(((-13.6, -30.6, 1.5), (-20.9, -26.9, 1.3), (-24.2, -8.6, 1.0))): cacho(x, no_piso(x, z), z, i * 50, seed=i + 80, h=h, n=7)
    crosta(-12.4, S3 + 0.02, -31.8, 0, seed=113, r=1.2)
    P.esqueleto(-27.4, S3 + 0.02, -9.6, 96, seed=14, pose='encostado', roupa='JumpOrange', capacete='MechaYellow')
    for t in (0.18, 0.46, 0.74):
        i = min(len(descida) - 2, int(t * (len(descida) - 1)))
        f = t * (len(descida) - 1) - i
        (xa, za), (xb, zb) = descida[i], descida[i + 1]
        x, z = xa + (xb - xa) * f, za + (zb - za) * f
        poe('escora', x, float(rampa_mina(np.array([x]), np.array([z]))[1][0]), z, math.degrees(math.atan2(xb - xa, zb - za)), seed=int(t * 100), w=3.0, h=2.45)
