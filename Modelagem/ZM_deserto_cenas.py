from ZM_deserto_fora import *
import ZM_deserto_rastros as R
import ZM_moveis as mv


@R.peca
def emblema_piso(p, rng, r=2.1):
    with p.frame(0, 0.0, 0, 0, -90): P.marca_meridiano(p, r, -0.03, 0.018, 'Brass', 'JumpOrange')


@R.peca
def copos(p, rng, n=6, passo=0.46, fundo_=0.42):
    for i in range(n):
        for s in (-1, 1):
            x, z = (i - (n - 1) / 2) * passo, s * fundo_
            cai = (i, s) == (4, 1)
            with p.frame(x, 0.034 if cai else 0, z, 40, 0, 90 if cai else 0): p.torno([(0.026, 0), (0.033, 0.1), (0.028, 0.1), (0.022, 0.015)], 'PlasterSky', 8)
            with p.frame(x + 0.0, 0, z - s * 0.13, 0 if s > 0 else 180): p.prisma([(-0.026, 0), (0.026, 0), (0, 0.05)], 'x', -0.07, 0.07, 'EyeWhite')


@R.peca
def jaleco_vazio(p, rng):
    with p.frame(0, 0.085, -0.52, 0, 90): mv.casaco(p, 'LabWhite', 1.05, 5, 0.4, 0.13, True)


@R.peca
def estante_escura(p, rng, w=2.4, h=2.05, d=0.35):
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, h, d / 2, 'MetalPlateDark')
    for i in range(5):
        y = 0.08 + i * (h - 0.12) / 4.05
        p.bloco(-w / 2 + 0.04, y, -d / 2 + 0.01, w / 2 - 0.04, y + 0.03, d / 2 - 0.01, 'MetalPlateDark')
        if i == 4: continue
        for k in range(3):
            if rng.random() < 0.45: continue
            x = -w * 0.33 + k * w * 0.33 + rng.uniform(-0.2, 0.2)
            p.torno([(0.075, y + 0.03), (0.08, y + 0.2), (0.06, y + 0.23)], rng.choice(('TrinitDark', 'ToxicDark', 'KhakiDark')), 7, (x, 0, rng.uniform(-0.04, 0.05)))
            p.torno([(0.065, y + 0.23), (0.065, y + 0.265)], 'ClothBlack', 7, (x, 0, 0.0))
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def recepcao_cena():
    y = em('recepcao')
    emblema_piso(0.0, y, 30.2, 0)
    P.poca_agua(-2.4, y, 25.6, 0, r=0.5)
    for x in (-3.4, -2.6): R.mala_leve(x, y, 26.7, 0, cor='CharLeatherDark')


def seguranca_cena():
    y = em('seguranca')
    R.tela_aramada(13.9, y, 26.9, 90, w=1.7)
    R.tela_aramada(15.45, y, 29.06, 0, w=3.05)
    R.lampiao(14.5, y, 26.5, 0)
    P.papeis(12.0, y, 29.8, 0, r=0.8, n=6, seed=71)


def atrio_cena():
    y = em('atrio')
    cores = ('ClothRed', 'PaintGreen', 'ClothNavy', 'Leather', 'ClothBlue', 'ClothBrown', 'KhakiDark')
    for i in range(14): R.mala_leve(3.35 + 0.86 * (i // 7), y, 14.9 + 0.42 * (i % 7), 0, cor=cores[(i * 3) % 7], seed=i % 3)


def nivel_1():
    y = em('escritorios')
    fixa('riscos', 'escritorios', 'o', 21.0, 1.5, colunas=9, linhas=5)
    R.lampiao(-20.2, y, 20.2, 0)
    y = em('diretoria')
    P.poca_agua(-16.6, y, 8.3, 40, r=0.46)
    y = em('reuniao')
    copos(-10.4, y + 0.75, 7.4, 0)
    y = em('corredor_adm')
    for i, (x, z, a) in enumerate(((-17.4, 3.7, 12), (-18.3, 3.5, 100), (-11.2, 3.8, 160))): R.mala_leve(x, y, z, a, cor=('ClothNavy', 'ClothRed', 'PaintGreen')[i])
    y = em('corredor_lab')
    for i, (x, z, a) in enumerate(((21.6, 3.8, 8), (5.6, 5.4, 80), (4.6, 2.0, 30))): R.mala_leve(x, y, z, a, cor=('KhakiDark', 'ClothBlue', 'Leather')[i])
    y = em('corredor_oeste')
    R.barricada(-14.75, y, -5.6, 270, w=1.4)
    R.pegadas(-15.7, y, -17.0, 6, passos=11)
    R.pegadas(-15.2, y, -22.6, 178, passos=6)
    y = em('corredor_leste')
    P.maca(16.1, y, -11.0, 184, seed=9)
    R.rastro(16.4, y, -17.0, 0, pontos=((0.2, 0), (-0.8, -0.5), (-1.3, -2.4), (-0.7, -4.6), (-1.0, -7.4), (-0.6, -9.2)), w=0.55)
    y = em('enfermaria')
    for i, z in enumerate((7.0, 9.0)): R.biombo(18.0, y, z, 0, seed=i)
    P.maca(15.4, y, 8.0, 90, seed=5)
    P.esqueleto(15.4, y + 0.835, 8.0, 90, seed=91, roupa='paciente')
    y = em('vestiario')
    P.armario_metal(-24.4, y, -17.4, 90, n=4, portas='ffff', seed=17)
    P.armario_metal(-24.93, y, -17.4, 270, n=4, portas='ffff', seed=17)
    R.pegadas(-27.2, y, -16.15, 93, passos=5)
    R.pegadas(-23.4, y, -16.2, 100, passos=9)
    y = em('cozinha')
    P.papeis(-22.6, y, -8.2, 0, r=0.7, n=4, seed=8)
    y = em('refeitorio')
    R.barricada(-35.0, y, -7.6, 282, w=2.6, seed=1)
    R.barricada(-34.9, y, -3.6, 262, w=2.4, seed=2)
    P.esqueleto(-33.7, y + 0.009, -5.4, 250, seed=92, roupa='guarda')
    y = em('lab_contencao')
    R.rastro(0, y, 0, 0, pontos=((26.7, -17.5), (26.1, -18.7), (25.0, -19.2), (23.6, -19.1), (21.8, -19.5), (19.8, -18.3), (18.2, -17.2), (17.3, -17.0)), w=0.8)
    y = em('lab_seco')
    par('quadro_eletrico', 'lab_seco', 'l', -0.95, n=2, h=1.9, cor='LabWhite', aberto=1, seed=6)
    R.biombo(19.4, y, -6.9, 8, cor='LabTeal', seed=4)
    y = em('hangar')
    for i, (x, z, a, w, h) in enumerate(((31.4, 12.4, 20, 2.2, 1.3), (30.5, -5.2, 88, 2.4, 1.6), (37.3, -7.2, 6, 2.6, 1.4), (40.6, -1.5, 82, 1.9, 1.1))): R.pilha_lona(x, y, z, a, w=w, h=h, seed=i + 10, cor=('Tarp', 'ClothOlive', 'ClothKhaki', 'Tarp')[i])
    for x, z, a in ((39.95, -3.0, 0), (41.96, -3.0, 0), (38.9, -1.95, 90)): R.tela_aramada(x, y, z, a, w=2.0)
    y = em('amostras')
    for i, (x, z, a) in enumerate(((19.9, -29.6, 0), (23.6, -29.6, 0), (20.4, -27.2, 0), (22.9, -27.2, 0))): estante_escura(x, y, z, a, seed=i)


def nivel_2():
    y = em('controle')
    fixa('marcador_tempo', 'controle', 'n', -1.4, 3.62)
    P.esqueleto(-2.0, y + 0.009, -2.0, 300, seed=93, roupa='jaleco')
    y = em('eixo')
    R.barricada(-8.4, y, 3.45, 180, w=2.4, seed=3)
    R.barricada(1.5, y, 1.8, 0, w=2.4, seed=4)
    R.rastro(0.6, y, 2.7, 0, pontos=((0, 0), (0.7, 0.2), (1.5, -0.1), (2.0, 0.1)), w=1.3, cor='CharLeatherDark', brilho='Soot')
    P.esqueleto(-10.6, y + 0.009, 3.3, 250, seed=61, roupa='guarda')
    y = em('necropsia')
    jaleco_vazio(15.2, y + 0.9, -4.4, 8)
    y = em('celas')
    fixa('riscos', 'celas', 'o', -28.4, 1.5, colunas=9, linhas=6)
    P.cadeira(18.3, y, -28.2, 90, seed=11)
    R.bandeja_chao(17.6, y, -26.9, 70)
    fixa('arranhoes', 'celas', 'o', -20.6, 1.4, seed=1)
    fixa('arranhoes', 'celas', 'o', -22.6, 1.0, seed=2, n=3)
    R.casulo_aberto(16.9, y, -22.9, 20)
    R.circulo_molhado(16.4, y, -16.5, 0)
    R.balde(17.8, y, -17.7, 40)
    P.cadeira(14.7, y, -16.5, 90, seed=12)
    R.barricada(18.3, y, -9.6, 90, w=1.5, seed=6)
    par('esqueleto', 'celas', 'o', -9.6, pose='encostado', roupa='guarda', seed=97)
    R.lampiao(14.9, y, -10.6, 0)
    P.foco_cirurgico(28.0, y + salas['celas'].h, -27.0, 0, alto=2.0)
    P.poca_agua(27.0, y, -26.2, 30, r=0.45, cor='CharLeatherDark', brilho='TimberRed')
    fixa('sombra_parede', 'celas', 'l', -21.9, 0.0)
    R.tabuas_soltas(27.4, y, -15.6, 0, raio=0.9)
    R.pegadas(27.2, y, -16.3, 238, passos=6, cor='BossReserved06')
    R.radio_banco(25.3, y, -12.9, 300)
    y = em('estacao')
    for i, (x, z, a, w, h) in enumerate(((33.2, -8.0, 4, 2.2, 1.3), (36.0, -13.2, 92, 1.8, 1.1), (34.2, 15.2, 24, 2.2, 1.5), (36.3, 17.6, 84, 1.7, 1.1))): R.pilha_lona(x, y, z, a, w=w, h=h, seed=i, cor=('Tarp', 'ClothOlive')[i % 2])
    R.barricada(35.6, y, 4.5, 8, w=2.6, seed=5)
    p = trilho + 0.24 + 0.745
    P.esqueleto(41.52, p, -1.3, 270, seed=94, pose='sentado', assento=0.45, roupa='jaleco')
    P.esqueleto(39.98, p, -5.1, 90, seed=95, pose='sentado', assento=0.45, roupa='operario')
    y = em('deposito')
    P.cadeira(-37.0, y, 10.5, 180, seed=3)
    R.lampiao(-36.3, y, 10.4, 0)
    for i, (x, z, a, w, h) in enumerate(((-28.0, 13.0, 90, 2.4, 1.6), (-30.8, 20.1, 3, 2.2, 1.2), (-36.4, 20.0, 176, 2.6, 1.6))): R.pilha_lona(x, y, z, a, w=w, h=h, seed=i + 4, cor=('ClothOlive', 'Tarp', 'ClothKhaki')[i])
    y = em('maquinas')
    R.quadro_eletrico(-24.4, y, 1.5, 0, n=4, aberto=2, seed=1)
    R.quadro_eletrico(-24.4, y, 0.96, 180, n=4, seed=2)
    R.pilha_lona(-17.6, y, 4.6, 80, w=2.2, h=1.3, seed=9, cor='ClothOlive')


def nivel_3():
    y = em('portal')
    for i in range(14): R.pegadas(-1.95 + 0.3 * i, y + 0.031, -13.7 + 0.32 * ((i * 5) % 4), -3 + (i * 7) % 7, passos=7, some=True, seed=i % 4)
    y = em('capacitores')
    P.entulho_teto(-2.0, y, 2.4, 30, seed=6, r=1.15, h=0.55)


def antessala():
    y = em('antessala')
    par('banco_espera', 'antessala', 's', -35.9, n=2, cor='CharLeatherDark')
    for i, (x, z) in enumerate(((-34.9, -3.2), (-35.8, -2.7), (-36.7, -3.2))): P.poca_agua(x, y, z, i * 70, r=0.2, seed=i)


avisos = [('recepcao', 'n', 0, 3.45, 'baixo'), ('atrio', 'n', 0, 3.4, None), ('galeria', 's', 0, 2.85, None), ('corredor_adm', 's', -11.6, 2.4, 'dir'), ('corredor_lab', 's', 17.0, 2.4, 'esq'), ('refeitorio', 'l', 2.8, 2.9, 'cima'),
          ('corredor_oeste', 'l', -10.6, 2.4, 'esq'), ('corredor_oeste', 'l', -29.4, 2.4, 'esq'), ('corredor_leste', 'o', -10.8, 2.4, 'dir'), ('corredor_leste', 'o', -29.8, 2.4, 'dir'), ('hangar', 'o', 13.7, 2.3, 'baixo'),
          ('eixo', 'n', 8.6, 2.4, 'esq'), ('eixo', 'n', -7.0, 2.4, 'esq'), ('eixo', 'l', 2.6, 2.85, None), ('estacao', 'o', 3.5, 3.5, None), ('deposito', 'l', 16.4, 3.4, 'esq'), ('tunel', 's', 23.0, 2.6, 'esq'), ('maquinas', 'l', 2.6, 2.9, 'cima'),
          ('ninho', 's', -20.6, 3.4, 'dir'), ('corredor_fundo', 'n', 12.6, 2.2, 'esq'), ('celas', 's', 20.8, 2.95, 'cima'), ('necropsia', 's', 17.0, 2.85, 'cima'), ('portal', 's', -3.9, 2.6, 'dir'), ('capacitores', 'l', 5.7, 2.9, None), ('escada_fundo', 'o', 7.4, 2.9, None)]


def ar_limpo():
    for sala_, lado, u, alto, seta in avisos:
        em(sala_)
        obra(fixa, 'placa_ar', sala_, 'n' if sala_ == 'tunel' else lado, u, alto, 0.002, seta=seta, h=0.2 if salas[sala_].h > 5 else 0.14)


def escadas_cena():
    for nome, sala_, lado, u, cor, niveis in (('LESTE', 'escada_leste', 's', 8.3, 'LabTeal', (0,)), ('CARGA', 'escada_carga', 's', 27.4, 'JumpOrange', (0, 5)), ('NORTE', 'escada_norte', 'n', -11.4, 'HullRed', (0, 5))):
        em(sala_)
        for h in niveis: obra(fixa, 'pintura', sala_, lado, u, h + 4.0, 0.001, texto=nome, h=0.5, cor=cor)
    y = em('escada_leste')
    R.tapete_vivo(9.95, y + 3.75, 11.4, 180, r=0.75, superficie='parede', seed=41)
    P.crescimento(8.0, y, 10.7, 200, seed=43, r=0.6, ramos=5, casulos=2)
    y = em('escada_carga')
    P.caixote(28.6, y, 15.8, 24, seed=44, s=0.8, texto='FRÁGIL', aberto=True)
    R.tabuas_soltas(27.7, y, 14.9, 10, n=3, raio=0.45)
    y = em('escada_norte')
    for x, z, a, c in ((-10.15, -42.7, 8, 'ClothRed'), (-10.2, -42.25, 96, 'ClothNavy'), (-12.65, -42.75, 172, 'PaintGreen')): R.mala_leve(x, y + 2.5, z, a, cor=c, seed=1)
    P.papeis(-11.4, y + 2.5, -42.2, 0, r=0.3, n=2, seed=45)


def tapetes():
    T = lambda nome, x, y, z, r, seed, sup='chao', yaw=0: (em(nome), R.tapete_vivo(x, y, z, yaw, r=r, superficie=sup, seed=seed))
    T('corredor_norte', 7.4, L1, -34.4, 0.95, 1)
    T('celas', 21.6, L2, -26.6, 1.6, 2)
    T('celas', 19.32, L2 + 3.4, -24.6, 0.7, 3, 'parede', 90)
    T('celas', 21.6, L2 + 4.2, -28.2, 1.3, 4, 'teto')
    T('corredor_fundo', -10.0, L2, -34.6, 1.25, 5)
    T('corredor_fundo', 8.8, L2, -34.4, 1.3, 6)
    T('corredor_fundo', 2.2, L2 + 1.6, -36.0, 0.95, 7, 'parede', 0)
    T('maquinas', -16.2, L2, -9.4, 1.5, 8)
    T('ninho', -24.8, fundo, -25.4, 2.1, 10)
    T('ninho', -31.0, fundo, -17.2, 1.8, 11)
    T('ninho', -19.4, fundo, -32.0, 1.6, 12)
    T('ninho', -34.0, fundo + 2.6, -24.6, 1.9, 13, 'parede', 90)
    T('ninho', -21.0, fundo + 6.2, -21.0, 2.0, 14, 'teto')
    T('ninho', -14.0 + 0.0, fundo + 2.4, -23.0, 1.7, 15, 'parede', 270)
    T('portal', -10.6, L3, -20.4, 1.9, 16)
    T('portal', -13.0, L3 + 3.6, -14.6, 1.4, 17, 'parede', 90)
    T('portal', -7.4, L3, -23.6, 1.5, 18)
    T('portal', 5.6, L3, -29.4, 1.3, 19)
    T('capacitores', 8.8, L3, -3.4, 1.3, 20)
    g = 'fissura.gruta_moveis'
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    for i, (x, z, r) in enumerate(((-19.6, -8.6, 1.4), (-23.0, -2.6, 1.8), (-28.0, -4.8, 1.2))): R.tapete_vivo(x, L3 - 0.01, z, i * 50, r=r, seed=30 + i)


def olhos():
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        cantos = [(x, z) for x in (x0 + 0.8, x1 - 0.8) for z in (z0 + 0.8, z1 - 0.8) if dentro(s.pts, x, z) and dentro(s.pts, x + (0.5 if x > (x0 + x1) / 2 else -0.5), z)]
        if len(cantos) < 2: continue
        for q, (x, z) in enumerate((cantos[0], cantos[-1])):
            ax, az = cantos[-1] if q == 0 else cantos[0]
            spot('vista', x, s.y + 1.65, z, math.degrees(math.atan2(ax - x, az - z)), (0, 0, 0), s.nome + '_' + 'ab'[q])


ordem.extend([recepcao_cena, seguranca_cena, atrio_cena, nivel_1, nivel_2, nivel_3, antessala, ar_limpo, escadas_cena, tapetes, olhos])
