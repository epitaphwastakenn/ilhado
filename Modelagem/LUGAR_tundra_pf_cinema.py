from LUGAR_tundra_pf_comercio_kit import *
from OFICINA_gruta import cova_das_salas
from LUGAR_ilha_cine import bolaN

chao, alto1, fundo_, porao = 0.2, 4.1, -0.6, -4.1
telaZ, telaY0, telaY1, telaMeia = -9.7, 1.2, 6.0, 4.3
eave, cume = 9.5, 13.8


def estrutura(o):
    c = o.corpo('cinema', fora=[(0.95, 'castelo'), (None, 'cine_fora')], te=te, moderno=True, acesas=0.0)
    s = {}
    def sala(nome, *a, **op): s[nome] = c.sala(nome, *a, **op)
    foyer = dict(piso='tc_xadrez', parede='tc_foyer', teto='PlasterCream')
    sala('foyer', -13.6, 13.6, 4.2, 9.4, chao, 3.5, cobre=0.4, **foyer)
    sala('plateia', -6.4, 6.4, -5.6, 3.75, fundo_, 9.6, piso='tc_carpete', parede='cine_sala', teto='PlasterCream', laje=0.5, fundo=0.5)
    sala('balcao', -6.4, 6.4, -0.6, 3.75, 3.6, 5.4, piso='tc_carpete', parede='cine_sala', teto='PlasterCream', dentro=True, laje=0.4)
    sala('palco', -6.4, 6.4, -11.5, -6.05, chao, 8.8, piso='tc_tabua', parede='tc_petroleo', teto='PlankDark', laje=0.5, fundo=0.5)
    sala('subida', -10.7, -6.85, -2.3, 3.75, chao, 3.5, piso='tc_xadrez', parede='tc_foyer', teto='PlasterCream', cobre=0.4)
    sala('subida_alta', -10.7, -6.85, -2.3, 3.75, alto1, 2.9, piso='tc_tabua', parede='tc_foyer', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('descida', 6.85, 10.7, -2.6, 3.75, chao, 3.3, piso='tc_tabua', parede='tc_madeira', teto='PlankDark', cobre=0.4, laje=0.5, fundo=0.5)
    sala('descida_funda', 6.85, 10.7, -2.6, 3.75, porao, 3.4, piso='tc_tabua', parede='vinho', teto='PlankDark', cobre=0.4)
    sala('fuga', -10.7, -6.85, -9.1, -2.75, chao, 3.3, piso='tc_tabua', parede='tc_madeira', teto='PlankDark', cobre=0.4, laje=0.5, fundo=0.5)
    sala('fuga_funda', -10.7, -6.85, -9.1, -2.75, porao, 3.4, piso='tc_tabua', parede='vinho', teto='PlankDark', cobre=0.4)
    sala('clube', -6.4, 6.4, -8.8, 3.75, porao, 2.95, piso='tc_tabua', parede='vinho', teto='PlankDark', cobre=0.85, vigas='x')
    sala('camarim', 6.85, 13.6, -11.5, -3.05, chao, 3.3, piso='tc_tabua', parede='tc_quarto_ocre', teto='PlasterCream', cobre=0.4)
    sala('rolos', 11.15, 13.6, -2.6, 3.75, chao, 3.3, piso='cimento_liso', parede='tc_madeira', teto='PlankLight', cobre=0.4)
    sala('cartazes', -13.6, -11.15, -11.5, 3.75, chao, 3.3, piso='cimento_liso', parede='tc_madeira', teto='PlankLight', cobre=0.4)
    sala('cha', -13.6, -2.6, 4.2, 9.4, alto1, 3.2, piso='tc_tabua', parede='tc_foyer', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('cabine', -2.2, 2.2, 4.2, 9.4, alto1, 3.2, piso='cimento_liso', parede='tc_petroleo', teto='PlankDark', laje=0.4, cobre=0.4)
    sala('gerencia', 2.6, 13.6, 4.2, 9.4, alto1, 3.2, piso='tc_tabua', parede='tc_quarto_verde', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('marquise', -7.6, 7.6, 9.85, 11.8, alto1, ceu=True, piso='tc_pedra', laje=0.5)
    c.parapeito(s['marquise'], 1.0, 0.2, cor='LabTeal')
    for z1, topo in ((2.3, 0.2), (0.95, 0.0), (-0.4, -0.2), (-1.75, -0.4)): c.solido(-6.4, 6.4, z1, 3.75 if z1 == 2.3 else z1 + 1.35, fundo_ - 0.2, topo, 'CastleBannerDark')
    c.solido(-6.4, 6.4, -0.6, 3.75, 3.2, 3.6, 'CastleBannerDark')
    for z0, z1, topo in ((2.4, 3.75, alto1), (0.95, 2.4, 3.85)): c.solido(-6.4, 6.4, z0, z1, 3.4, topo, 'CastleBannerDark')
    for x in (-5.9, 5.9): c.solido(x - 0.14, x + 0.14, -0.52, -0.24, fundo_, 3.2, 'AgedGold')
    for x0, x1, z0, z1 in ((-1.55, -1.42, 7.0, 9.4), (1.42, 1.55, 7.0, 9.4), (-1.42, 0.0, 7.0, 7.13)): c.solido(x0, x1, z0, z1, chao, 3.7, 'WoodLight')
    c.solido(-14.05, 14.05, 9.4, 9.85, 7.4, 8.9, 'LabTeal', fora=True)
    for x, topo in ((10.2, 10.1), (6.85, 12.0), (3.4, 14.4)): c.solido(-x, x, 9.4, 9.85, 8.9, topo, 'LabTeal', fora=True)
    for x in (-6.85, 6.4): c.solido(x, x + 0.45, 3.9, 9.4, 7.5, eave, 'LabTeal', fora=True)
    c.solido(-11.6, -6.6, -11.95, -9.4, -1.4, 4.1)
    c.solido(-4.7, 4.7, -6.1, -5.6, -0.2, chao, 'WoodLight')
    c.solido(-2.3, 2.3, 9.85, 10.7, -0.8, 0.1, 'CastleStone', fora=True)
    for x0, x1 in ((-15.0, -14.05), (14.05, 15.0)): c.solido(x0, x1, -11.95, 9.85, -1.4, 0.06, 'CastleStoneDark', fora=True)
    return c, s


def aberturas(c):
    for x in (-3.0, 3.0): c.porta('foyer', 'fora', 'n', x, 2.0, 2.7)
    c.janela('foyer', 'n', 0, 1.7, 1.3, 1.05, tipo='grade')
    for x in (-10.4, 10.4): c.janela('foyer', 'n', x, 3.0, 2.2, 0.7)
    for lado in 'ol': c.janela('foyer', lado, 6.8, 2.2, 1.6, 1.0)
    c.abre('foyer', 'plateia', 's', 0, 2.8, 2.6, 'vao')
    c.abre('foyer', 'subida', 's', -8.78, 1.7, 2.6, 'vao')
    c.abre('foyer', 'descida', 's', 8.78, 1.4, 2.46, 'vao')
    c.porta('foyer', 'rolos', 's', 12.5, 1.3, 2.5)
    c.porta('foyer', 'cartazes', 's', -12.5, 1.3, 2.5)
    c.vazio(-4.7, 4.7, -6.05, -5.6, chao, 6.4, c.salas['palco'])
    for x in (-3.8, 3.8): c.escada('plateia', 'palco', x, -4.55, 's', 1.4, material='madeira', guarda=None)
    c.porta('palco', 'fora', 's', 3.6, 1.4, 2.5)
    c.porta('camarim', 'palco', 'o', -9.6, 1.4, 2.5)
    c.porta('fuga', 'palco', 'l', -8.3, 1.25, 2.5)
    c.porta('fuga', 'cartazes', 'o', -8.3, 1.25, 2.5)
    c.escada('fuga_funda', 'fuga', -7.75, -7.55, 'n', 1.6, 'U', 'madeira', 'e', 'madeira')
    c.escada('descida_funda', 'descida', 7.75, 2.2, 's', 1.6, 'U', 'madeira', 'e', 'madeira')
    c.escada('subida', 'subida_alta', -7.8, 2.25, 's', 1.6, 'U', 'madeira', 'd', 'madeira')
    c.abre('clube', 'descida_funda', 'l', 3.0, 1.3, 2.5, 'vao')
    c.abre('clube', 'fuga_funda', 'o', -8.05, 1.2, 2.5, 'vao')
    c.abre('subida_alta', 'cha', 'n', -8.78, 1.7, 2.5, 'vao')
    c.porta('cha', 'balcao', 's', -4.6, 1.4, 2.5)
    c.porta('gerencia', 'balcao', 's', 4.6, 1.4, 2.5)
    c.porta('cha', 'cabine', 'l', 7.9, 1.2, 2.5)
    c.janela('cabine', 's', 0, 1.0, 0.7, 1.05, para='balcao', tipo='vazia')
    for x in (-4.6, 4.6): c.porta('cha' if x < 0 else 'gerencia', 'marquise', 'n', x, 1.6, 2.5)
    for x in (-12.1, -8.5, 8.5, 12.1): c.janela('cha' if x < 0 else 'gerencia', 'n', x, 2.2, 1.7, 0.8)
    for q, lado in (('cha', 'o'), ('gerencia', 'l')): c.janela(q, lado, 6.8, 2.2, 1.6, 0.9)
    for z in (-9.0, -5.4): c.janela('camarim', 'l', z, 1.5, 1.1, 1.6)
    c.janela('camarim', 's', 10.2, 1.5, 1.1, 1.6)
    c.janela('rolos', 'l', 0.6, 1.2, 0.8, 1.9)
    for z in (-7.4, -0.6): c.janela('cartazes', 'o', z, 1.6, 1.2, 1.4)
    y = 3.6
    recheio(c, -7.55, 1, porao, 4.3, (-8.5, -6.9), (-10.65, -8.72), -2.75)
    recheio(c, 2.2, -1, porao, 4.3, (6.9, 8.5), (8.72, 10.65), -2.6)
    recheio(c, 2.25, -1, chao, 3.9, (-8.55, -6.9), (-10.65, -8.77), -2.3)
    c.guardas.append(('ferro', [[(-6.36, y, -0.52), (6.36, y, -0.52)]]))


def recheio(c, z, d, y, sobe, subida, volta_, fim):
    n = math.ceil(sobe / 0.19 - 1e-6)
    r, n1 = sobe / n, (n + 1) // 2
    L = (n1 - 1) * 0.3
    meio = y + n1 * r
    def faz(b):
        def caixa_(faixa, s0, s1, alto):
            if alto - y < 0.3: return
            z0, z1 = sorted((z + d * s0, z + d * s1))
            b.k.tijolo(faixa[0] + 0.08, y - 0.01, z0 + 0.03, faixa[1] - 0.08, alto, z1 - 0.03, 'WoodDark')
        inteiro = (min(subida[0], volta_[0]), max(subida[1], volta_[1]))
        caixa_(inteiro, L + 0.08, abs(fim - z) - 0.05, meio - 0.12)
        for i in range(5):
            s0, s1 = L * i / 5, L * (i + 1) / 5
            caixa_(volta_, max(s0, 0.1), s1, meio + (L - s1) / 0.3 * r - 0.12)
            caixa_(subida, s0, s1, y + s0 / 0.3 * r - 0.08)
    depois(c, faz)


def meia_agua(c, s, xi, xo, yi, yo, z0, z1, frente=0.0, fundo=0.4, sobra=0.45, semente=3):
    queda = (yi - yo) / (xo - xi)
    depois(c, lambda b: plano(b, [(s * (xo + sobra), yo - queda * sobra, z1 + frente), (s * (xo + sobra), yo - queda * sobra, z0 - fundo), (s * xi, yi, z0 - fundo), (s * xi, yi, z1 + frente)], 'ardosia', semente))


def telhados(o, c):
    for i, s in enumerate((-1, 1)):
        meia_agua(c, s, 6.85, 14.05, 9.35, 7.74, 3.75, 9.4, 0.0, 0.35, semente=3 + i)
        meia_agua(c, s, 6.85, 14.05, 6.2, 3.94, -11.95, -2.75 if s < 0 else 3.75, semente=7 + i)
    meia_agua(c, -1, 11.15, 14.05, 4.85, 3.94, -2.75, 3.75, fundo=0.0, semente=9)
    meia_agua(c, -1, 6.85, 11.15, 8.8, 7.44, -2.75, 3.75, sobra=0.4, semente=10)

    def faz(b):
        for i, s in enumerate((-1, 1)):
            queda = (cume - eave) / 6.85
            plano(b, [(s * 7.3, eave - queda * 0.45, 9.4), (s * 7.3, eave - queda * 0.45, -12.0), (0, cume, -12.0), (0, cume, 9.4)], 'ardosia', 20 + i)
        with de_telhado(b): b.k.tube((0, cume + 0.03, -12.05), (0, cume + 0.03, 9.4), 0.14, None, 6, 'CastleRoofDark')
        oitao(b, 0, -11.725, 180, 13.7, eave - 0.02, cume - eave - 0.02, te, 'cine_fora', 'cine_fora', (), 4)
        for s in (-1, 1):
            chapa_parede(b, [(s * 6.85, 7.6), (s * 14.05, 7.6), (s * 14.05, 7.7), (s * 6.85, 9.3)], 3.975, te, 'LabTeal', -1)
            chapa_parede(b, [(s * 6.85, 3.8), (s * 14.05, 3.8), (s * 14.05, 3.9), (s * 6.85, 6.15)], -11.725, te, 'LabTeal', -1)
        chapa_parede(b, [(-6.85, 7.3), (-11.15, 7.3), (-11.15, 7.4), (-6.85, 8.75)], -2.525, te, 'LabTeal', -1)
    depois(c, faz)


def fachada(o, c):
    def faz(b):
        z = 9.85
        for x, y in ((14.0, 8.9), (10.15, 10.1), (6.8, 12.0), (3.35, 14.4)):
            for s in (-1, 1):
                b.k.tijolo(s * x - 0.16, 4.7, z, s * x + 0.16, y + 0.12, z + 0.16, 'PlasterCream')
                b.g.tijolo(s * x - 0.035, 5.0, z + 0.16, s * x + 0.035, y - 0.1, z + 0.2, 'HotSpark', sem='c')
        for x0, x1, y in ((0, 3.35, 14.4), (3.35, 6.8, 12.0), (6.8, 10.15, 10.1), (10.15, 14.0, 8.9)):
            for s in (-1, 1): b.k.tijolo(min(s * x0, s * x1), y, z - 0.5, max(s * x0, s * x1), y + 0.14, z + 0.2, 'PlasterCream')
        for i in range(3): b.k.tijolo(-1.9 + i * 1.45, 9.0, z, -1.0 + i * 1.45, 13.4 - abs(i - 1) * 0.9, z + 0.12, 'PlasterCream')
        b.k.tijolo(-3.0, 7.6, z, 3.0, 8.72, z + 0.14, 'WoodDark')
        escrita(b, 'NEVASCA', 0, 8.16, z + 0.155, 0, 0.8, 'HotSpark', 'g', placa=(6.0, 1.1))
        b.marca('luz', 'HotSpark', 0, 8.0, z + 2.4, 0, 14, 2.2, 1.5)
        f = 11.8
        b.k.tijolo(-7.0, 4.0, f, 7.0, 4.95, f + 0.06, 'PlasterCream')
        b.g.tijolo(-6.9, 4.08, f + 0.05, 6.9, 4.87, f + 0.075, 'PlasterCream', sem='c')
        escrita(b, 'HOJE: A NEVE NÃO CONTA', 0, 4.62, f + 0.09, 0, 0.34, 'CharStrap', 'k', placa=(13.4, 0.42))
        escrita(b, 'ENTRADA COM CASACO E SEM BOLA DE NEVE', 0, 4.25, f + 0.09, 0, 0.2, 'HullRed', 'k', placa=(13.4, 0.3))
        for i in range(27):
            x = -7.5 + 15 * i / 26
            b.g.blob((x, 3.72, f + 0.04), 0.055, 'HotSpark' if i % 2 else 'PlasterCream', 1)
        for i in range(7):
            for w in (10.4, 11.2): b.g.tijolo(-6.6 + i * 2.2 - 0.14, 3.55, w - 0.14, -6.6 + i * 2.2 + 0.14, 3.598, w + 0.14, 'TorchGlow', sem='c')
        for x in (-4.4, 0, 4.4): b.marca('luz', 'TorchGlow', x, 3.0, 10.9, 0, 9.0, 1.7, 1.5)
        for x in (-7.2, 7.2):
            b.k.tube((x, 7.4, z), (x, 5.05, f - 0.1), 0.035, None, 6, 'CharStrap')
            b.k.tijolo(x - 0.1, 7.3, z, x + 0.1, 7.5, z + 0.06, 'CharStrap')
        pano_lateral(b, 'z', 9.85, 0.13, -14.05, 14.05, 7.34, 7.54)
        for s, zs in ((1, (-11.8, -7.2, -2.8, 1.9)), (-1, (-11.8, -9.3, -4.0, 1.4))):
            x = s * 14.05
            for w in zs: pano_lateral(b, 'x', x, s * 0.09, w - 0.13, w + 0.13, 0.95, 3.7)
            pano_lateral(b, 'x', x, s * 0.12, -11.95, 3.75, 3.5, 3.72)
            for w in (4.0, 9.6): pano_lateral(b, 'x', x, s * 0.09, w - 0.14, w + 0.14, 0.95, 7.3)
            pano_lateral(b, 'x', x, s * 0.12, 3.86, 9.85, 3.7, 3.92), pano_lateral(b, 'x', x, s * 0.12, 3.86, 9.85, 7.26, 7.46)
            x = s * 6.85
            for w in (-11.8, -7.5, -3.3) + ((1.0,) if s > 0 else ()): pano_lateral(b, 'x', x, s * 0.09, w - 0.13, w + 0.13, 6.3, 9.2)
            pano_lateral(b, 'x', x, s * 0.12, -11.95, 3.75 if s > 0 else -2.9, 9.12, 9.34)
            pano_lateral(b, 'z', -11.95, -0.09, s * 6.72, s * 6.98, 0.95, 9.3), pano_lateral(b, 'z', -11.95, -0.09, s * 13.78, s * 14.04, 0.95, 3.7)
            pano_lateral(b, 'z', -11.95, -0.11, s * 6.98, s * 14.04, 3.5, 3.72)
            calha(b, s * 14.05, -11.3, 90 * s, 0.1, 3.55), calha(b, s * 14.05, 4.5, 90 * s, 0.1, 7.3), calha(b, s * 6.45, -11.95, 180, 0.1, 9.1)
        pano_lateral(b, 'z', -11.95, -0.11, -6.72, 6.72, 9.2, 9.44), pano_lateral(b, 'z', -11.95, -0.1, -6.72, 6.72, 4.7, 4.9)
        escada_de_ferro(b, -5.2, -11.95, 180, 0.4, 9.4)
    depois(c, faz)
    for x, z, n in ((14.47, -9.9, 'pilha_lenha'), (-14.47, 0.9 - 3.6, 'pilha_lenha')): o.poe(n, x, z, 90 if x > 0 else -90, y=0.06)
    o.poe('caixote', -14.55, -10.3, 4, y=0.06), o.poe('barril', 14.55, 2.9, 0, y=0.06), o.poe('caixote', 14.58, -3.9, 88, y=0.06)
    letreiro(c, 'CINE NEVASCA', 0, 7.1, -11.96, 180, 9.6, 1.7, 'CastleBanner', 'PlasterCream', 'O INVERNO PASSA, O FILME NÃO', False, 'PlasterCream')
    o.item(None, 'tcm_letreiro_cine', -10.15, 4.0, 10.012, 0, corpo=c, livre='letreiro em balanço preso na fachada, acima da cabeça')
    depois(c, lambda b: [b.marca('luz', 'TorchGlow', -10.15 + s * 1.3, 7.2, 11.2, 0, 9, 1.4, 1.5) for s in (-1, 1)])
    for x in (-6.2, 6.2): o.item(None, 'est_cartaz_filme', x, 1.1, 9.86, 0, corpo=c, semente=1 if x < 0 else 3, livre='cartaz preso na parede da entrada')
    o.item(None, 'est_cartaz_filme', -12.8, 1.1, 9.86, 0, corpo=c, semente=2, livre='cartaz preso na parede da entrada')


def filme(o):
    w, h = telaMeia - 0.1, (telaY1 - telaY0) / 2 - 0.1
    meio = (telaY0 + telaY1) / 2
    def monta(n, fundo, formas):
        def faz():
            b = bloco('filme_%02d' % n)
            with b.frame(0, meio, telaZ + 0.24):
                b.g.quad((-w, -h, 0), (w, -h, 0), (w, h, 0), (-w, h, 0), fundo)
                for i, (pts, cor) in enumerate(formas):
                    z = 0.006 * (i + 1)
                    if isinstance(pts, str):
                        escrita(b, pts, cor[1], cor[2], z, 0, cor[3], cor[0], 'g', w * 1.8)
                        continue
                    area_ = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1]))
                    pts = pts if area_ > 0 else pts[::-1]
                    b.g.pol([(max(-w, min(w, x)), max(-h, min(h, y)), z) for x, y in pts], cor)
        return faz
    ceu, neve, serra = 'LumeBlueDeep', ([(-6, -3), (6, -3), (6, -1.1), (2, -0.8), (-2, -1.3), (-6, -0.9)], 'EyeWhite'), ([(-6, -1.4), (-3.6, 1.0), (-2.4, 0.1), (-0.6, 1.7), (1.4, -0.1), (3.2, 1.2), (6, -1.2)], 'BossReserved05')
    lua = (bolaN(3.2, 1.6, 0.45, 18), 'PlasterCream')
    pinho = lambda x, y, s: [([(x - 0.5 * s, y + k * 0.42 * s), (x + 0.5 * s, y + k * 0.42 * s), (x, y + k * 0.42 * s + 0.8 * s)], 'PineDark') for k in range(3)]
    boneco = lambda x, y, s, braco=0.0: [(bolaN(x, y + 0.4 * s, 0.5 * s, 16), 'SnowShadow'), (bolaN(x, y + 1.05 * s, 0.34 * s, 14), 'SnowShadow'), (bolaN(x, y + 1.52 * s, 0.24 * s, 12), 'SnowShadow'), ([(x, y + 1.5 * s), (x + 0.4 * s, y + 1.46 * s), (x, y + 1.42 * s)], 'JumpOrange'), (bolaN(x - 0.08 * s, y + 1.6 * s, 0.035 * s, 6), 'ClothBlack'), (bolaN(x + 0.1 * s, y + 1.6 * s, 0.035 * s, 6), 'ClothBlack'), ([(x + 0.3 * s, y + 1.05 * s), (x + 0.95 * s, y + (1.0 + braco) * s), (x + 0.95 * s, y + (1.08 + braco) * s), (x + 0.3 * s, y + 1.13 * s)], 'WoodDark'), ([(x - 0.24 * s, y + 1.7 * s), (x + 0.24 * s, y + 1.7 * s), (x + 0.16 * s, y + 2.05 * s), (x - 0.16 * s, y + 2.05 * s)], 'ClothBlack')]
    gente = lambda x, y, s, cor: [([(x - 0.22 * s, y), (x + 0.22 * s, y), (x + 0.16 * s, y + 1.0 * s), (x - 0.16 * s, y + 1.0 * s)], cor), (bolaN(x, y + 1.2 * s, 0.17 * s, 10), 'PlasterPeach'), ([(x - 0.2 * s, y + 1.26 * s), (x + 0.2 * s, y + 1.26 * s), (x, y + 1.55 * s)], 'HullRed')]
    conta = lambda t: [(bolaN(0, 0, 2.0, 28), 'StoneDust'), (bolaN(0, 0, 1.82, 28), 'EyeWhite'), ([(-6, -0.03), (6, -0.03), (6, 0.03), (-6, 0.03)], 'ClothBlack'), (t, ('ClothBlack', 0, 0, 1.7))]
    noite = [lua, serra, neve]
    cenas = [('PlasterCream', conta('3')), ('PlasterCream', conta('2')), ('PlasterCream', conta('1')),
        (ceu, noite + [('A NEVE', ('BlossomYellow', 0, 1.0, 0.95)), ('NÃO CONTA', ('EyeWhite', 0, 0.0, 0.7))]),
        (ceu, noite + pinho(-3.6, -1.3, 1.2) + gente(-1.6, -1.7, 1.2, 'PineMid') + boneco(1.4, -1.9, 1.1)),
        (ceu, noite + pinho(-3.6, -1.3, 1.2) + gente(-1.6, -1.7, 1.2, 'PineMid') + boneco(1.4, -1.9, 1.1, 0.6)),
        ('ClothBlack', [('ELE PISCOU?', ('EyeWhite', 0, 0, 0.8))]),
        (ceu, noite + pinho(-3.6, -1.3, 1.2) + gente(-2.4, -1.7, 1.2, 'PineMid') + boneco(0.2, -2.1, 1.5, 0.9)),
        ('DeepBlue', boneco(0, -4.4, 3.2, 0.5)),
        (ceu, noite + boneco(1.2, -1.9, 1.0, 0.6) + boneco(2.6, -1.8, 0.8) + boneco(-0.2, -1.8, 0.8) + pinho(-3.6, -1.3, 1.2)),
        ('DeepBlue', [('FIM', ('PlasterCream', 0, 0.3, 1.5)), ('FECHE O CASACO AO SAIR', ('HotSpark', 0, -1.6, 0.4))])]
    for i, (fundo, formas) in enumerate(cenas): o.depois.append(monta(i, fundo, formas))
    o.ponto(None, 'cinema', 'lente', 0, alto1 + 1.42, 4.0, 180, 1.7, 1)
    o.ponto(None, 'cinema', 'tela', 0, meio, telaZ + 0.26, 0, telaMeia * 2, telaY1 - telaY0)


def palco(o, c, s):
    q = s['palco']
    c.solido(-telaMeia - 0.2, telaMeia + 0.2, telaZ, telaZ + 0.2, telaY0 - 0.2, telaY1 + 0.2, 'PlasterWhite')
    for x in (-3.6, 3.6): c.solido(x - 0.1, x + 0.1, telaZ + 0.02, telaZ + 0.18, chao, telaY0 - 0.2, 'WoodDark')

    def faz(b):
        w, z = telaMeia, telaZ + 0.2
        for x0, x1, a, e in ((-w - 0.2, w + 0.2, telaY1, telaY1 + 0.2), (-w - 0.2, w + 0.2, telaY0 - 0.2, telaY0), (-w - 0.2, -w, telaY0, telaY1), (w, w + 0.2, telaY0, telaY1)): b.k.tijolo(x0, a, z, x1, e, z + 0.06, 'CharStrap')
        for x in (-3.0, 3.0): b.k.tube((x, telaY1 + 0.2, telaZ + 0.1), (x, 8.99, telaZ + 0.1), 0.03, None, 5, 'CharStrap')
        z = -5.6
        for x0, x1, a, e in ((-6.3, 6.3, 6.45, 6.95), (-4.95, -4.7, fundo_, 6.45), (4.7, 4.95, fundo_, 6.45)): b.k.tijolo(x0, a, z, x1, e, z + 0.1, 'AgedGold')
        for i in range(9):
            u = -5.2 + i * 1.3
        for i in range(8):
            u = -5.46 + i * 1.56
            arco_ = [(u - 0.78 + 1.56 * k / 8, 5.95 - 0.55 * math.sin(math.pi * k / 8)) for k in range(9)]
            frente = [(u + 0.78, 6.6)] + [(u - 0.78, 6.6)] + arco_
            for zz, vira_ in ((-5.34, 1), (-5.42, -1)):
                pts = [(a, e, zz) for a, e in frente]
                b.k.pol(pts if vira_ > 0 else pts[::-1], 'CastleBanner')
            for (a, e), (a2, e2) in zip(arco_, arco_[1:]): b.k.quad((a, e, -5.42), (a2, e2, -5.42), (a2, e2, -5.34), (a, e, -5.34), 'AgedGold')
        b.k.tijolo(-6.3, 6.5, -5.5, 6.3, 6.72, -5.3, 'AgedGold')
    depois(c, faz)
    for x, g in ((-5.58, 0), (5.58, 180)): s['plateia'].poe('tcm_cortina', x, -5.2, g)
    q.encosta('com_piano', 'l', -7.6)
    q.poe('microfone', -2.6, -7.9)
    q.luz(-3.4, 7.2, 1.7 - 9.4, 'Frost', 9, 1.0)
    q.encosta('escada_mao', 's', 0.4)
    q.encosta('malas', 's', -2.6)
    luzes(q, ((0.0, -10.7),), 'com_globo', 7, 1.4)
    q.saque(-1.2, -10.7, 'General')


def plateia(o, s):
    q = s['plateia']
    for z, y in ((1.5, 0.0 + 0.0), (0.15, -0.2), (-1.2, -0.4), (-2.35, -0.6)):
        for i, x in enumerate((-4.62, -2.2, 2.2, 4.62)):
            q.poe('tcm_poltronas', x, z + 0.1, 180, y=y + 0.6, semente=(i + int(z * 3)) % 3)
    b = s['balcao']
    for z, y in ((1.75, 0.25), (0.35, 0.0)):
        for i, x in enumerate((-4.62, -2.2, 2.2, 4.62)): b.poe('tcm_poltronas', x, z, 180, y=y, semente=(i + int(z)) % 3)
    for x in (-6.38, 6.38):
        for z in (-3.6, -1.2): o.item(q, 'com_arandela', x + (0.02 if x < 0 else -0.02), 2.4, z, 90 if x < 0 else -90)
    q.luz(-4.6, 3.2, -2.4, 'TorchGlow', 9, 1.5)
    q.luz(4.6, 3.2, -2.4, 'TorchGlow', 9, 1.5)
    q.luz(0, 2.6, 2.4, 'TorchGlow', 7, 1.0)
    b.luz(0, 4.6, 1.6, 'TorchGlow', 8, 0.8)
    q.saque(0.0, -4.7, 'General')
    q.saque(-5.6, -3.2, 'Clothing')
    q.posto(0.2, -4.6, 0, 'capanga', 9)
    q.posto(5.4, -4.4, -60, 'capanga', 7)
    b.saque(0.0, 0.1, 'Clothing')


def terreo(o, c, s):
    q = s['foyer']
    q.poe('banqueta_alta', -0.6, 8.0)
    q.luz(0, 2.8, 8.1, 'TorchGlow', 5, 1.2)
    q.poe('tcm_baleiro', 5.6, 5.6, 0)
    q.poe('est_pipoqueira', 7.3, 5.0, 0)
    q.encosta('com_garrafeira', 's', 5.4)
    q.encosta('sofa_saguao', 'n', 7.2)
    q.poe('com_tapete', 0.0, 5.6, 0, semente=2)
    q.encosta('sofa_saguao', 'n', -7.2, semente=1)
    q.encosta('com_jukebox', 's', -5.0)
    q.encosta('planta_vaso', 's', -2.4), q.encosta('planta_vaso', 's', 2.4)
    for x, k in ((-3.8, 0), (-6.6, 4)): q.encosta('est_cartaz_filme', 's', x, y=1.1, semente=k)
    q.encosta('tcm_porta_falsa', 's', 8.78, livre='porta escondida: a folha fica aberta de proposito na frente da propria passagem')
    q.encosta('roupas_gancho', 's', 10.7, y=1.05)
    luzes(q, ((0, 5.6),), 'com_lustre', 11, 2.0)
    luzes(q, ((-8.0, 6.6), (8.0, 6.6)), 'com_pendente', 10, 2.0)
    q.saque(-10.0, 6.2, 'General')
    q.caixa_saque('roupas', 'n', -12.6)
    q.posto(-4.4, 7.6, 160, 'capanga', 9)
    q = s['rolos']
    q.encosta('est_rolos_filme', 'l', 0.8)
    luzes(q, ((12.2, 0.6),), 'com_globo', 7, 1.6)
    q.caixa_saque('ferramentas', 's', 12.2)
    q = s['cartazes']
    q.encosta('mato_telas', 'l', -4.6)
    q.encosta('est_cartaz_filme', 'l', -1.0, y=1.1, semente=3), q.encosta('est_cartaz_filme', 'l', 0.4, y=1.1, semente=1)
    q.encosta('bancada_carpinteiro', 'o', -4.2)
    q.encosta('pilha_lenha', 'o', 0.6)
    q.encosta('fogao_lenha', 's', -12.4)
    luzes(q, ((-12.4, 0.8), (-12.4, -4.2), (-12.4, -9.2)), 'com_globo', 7, 1.6)
    q.saque(-12.2, -2.4, 'Tools')
    q = s['camarim']
    q.encosta('tcm_penteadeira', 'l', -7.2), q.encosta('tcm_penteadeira', 'n', 9.2, semente=1)
    q.poe('banqueta', 12.2, -7.2), q.poe('banqueta', 9.2, -4.5)
    q.encosta('com_arara', 's', 12.4), q.encosta('com_arara', 's', 8.3, semente=1)
    q.encosta('com_manequim', 'n', 11.0), q.encosta('com_manequim', 'n', 11.8, semente=2)
    q.encosta('sofa_sala', 'o', -5.6, semente=2)
    q.poe('com_tapete', 10.2, -7.4, 0, semente=1)
    luzes(q, ((10.2, -7.4),), 'com_pendente', 9, 1.8)
    q.caixa_saque('roupas', 'l', -8.8)
    q.saque(10.0, -6.0, 'Clothing')
    for n, x, z in (('subida', -8.8, 3.1), ('subida_alta', -8.8, 3.1), ('descida', 8.8, 3.1), ('descida_funda', 8.8, 3.0), ('fuga', -8.8, -8.4), ('fuga_funda', -8.8, -8.4)): luzes(s[n], ((x, z),), 'com_globo', 8, 1.3)


def cima(o, s):
    q = s['cha']
    for i, (x, z) in enumerate(((-12.0, 6.0), (-12.0, 8.2), (-9.4, 7.9), (-6.6, 7.6))): mesa_posta(o, q, x, z, 'com_mesa_bar', 'ed', 'cadeira_baile', semente=i)
    q.encosta('com_vitrine', 's', -6.6)
    q.encosta('com_jukebox', 'l', 5.6)
    q.poe('com_tapete', -6.2, 6.0, 0, semente=3)
    q.encosta('est_cartaz_filme', 's', -11.6, y=1.0, semente=0)
    luzes(q, ((-10.6, 6.8), (-5.0, 6.8)), 'com_pendente', 9, 1.9)
    q.saque(-9.0, 6.4, 'Living')
    q = s['cabine']
    q.poe('est_projetor', 0.0, 5.3, 180, livre='o projetor fica colado na janelinha dele, de propósito')
    q.encosta('est_rolos_filme', 'l', 7.4)
    q.encosta('tcm_bobinas', 'n', 0.2)
    luzes(q, ((0, 7.4),), 'com_globo', 7, 1.3)
    q.caixa_saque('castelo', 'n', -1.4)
    q = s['gerencia']
    m = q.poe('escrivaninha', 10.6, 6.6, 90)
    q.poe('cadeira_escritorio', 11.6, 6.6, -90)
    q.encosta('cofre_grande', 's', 12.8)
    q.encosta('estante_livros', 's', 10.8), q.encosta('arquivo_aco', 's', 9.4)
    q.encosta('sofa_sala', 's', 7.4, semente=1)
    q.poe('mesa_centro', 7.4, 6.4, 0)
    q.poe('poltrona', 9.0, 8.6, 200)
    q.encosta('com_quadro', 'o', 7.4, y=1.5, semente=3)
    q.poe('com_tapete', 7.4, 6.8, 0, semente=0)
    luzes(q, ((10.4, 7.6), (6.4, 6.8)), 'com_pendente', 9, 1.9)
    q.saque(8.6, 6.4, 'Office')
    q.posto(6.6, 7.6, 180, 'capanga', 8)


def clube(o, s):
    q = s['clube']
    for x in (-3.0, -1.0): q.poe('com_balcao', x, -5.6, 0, semente=2)
    for x in (-3.6, -2.6, -1.6, -0.6): q.poe('banqueta_alta', x, -4.85)
    posta(o, o.itens[-6], (('garrafas', -0.5, 0.0), ('com_registradora', 0.5, 0.0, 180)))
    for x in (-3.2, -1.1): q.encosta('com_garrafeira', 's', x)
    for i, (x, z) in enumerate(((3.6, -5.4), (4.0, -1.8), (-3.6, 1.2))):
        m = q.poe('mesa_redonda', x, z)
        volta(q, m, 'fte' if i else 'fd', 'cadeira_alta')
        posta(o, m, (('moedas', 0.15, 0.1), ('garrafas', -0.2, -0.1)))
    q.poe('bl_roleta', 0.4, -1.6, 0)
    q.encosta('com_piano', 'n', 0.4)
    q.encosta('sofa_saguao', 'o', -2.4), q.encosta('sofa_saguao', 'o', 1.8, semente=1)
    q.encosta('com_quadro', 'l', -4.4, y=1.4, semente=5), q.encosta('com_quadro', 'l', -1.6, y=1.4, semente=7)
    q.encosta('bl_caca_niquel', 'l', 0.9), q.encosta('bl_caca_niquel', 'l', 0.1, semente=1)
    q.poe('com_tapete_grande', 0.4, -1.6, 90, semente=0)
    luzes(q, ((-2.0, -4.6), (3.8, -4.6), (0.4, -1.6), (4.0, 0.9), (-3.6, 1.2)), 'com_pendente', 8, 1.8)
    q.caixa_saque('nobre', 's', 4.8), q.caixa_saque('familia', 's', 3.2)
    q.saque(1.8, -4.2, 'Bar'), q.saque(-5.4, -0.2, 'Bar'), q.saque(2.4, 1.6, 'Living')
    q.posto(1.6, -6.4, 0, 'capanga_serrada', 8), q.posto(2.2, 2.6, 180, 'capanga', 9), q.posto(-1.6, -7.0, 0, 'capanga', 5)
    o.ponto(q, 'gancho', 'sala_proibida', 0, porao, -2.4, 0, 6.4, 6.1)
    o.ponto(q, 'gancho', 'entrega', 1.4, porao, -3.4, 0)


meia('cine_sala', 'tc_vinho', 'tc_madeira', 1.0)


@peca_tundra
def pf_cinema():
    o = Obra('pf_cinema', 'TUNDRA/')
    sitio(o, 'nivelado', 16)
    c, s = estrutura(o)
    aberturas(c)
    telhados(o, c)
    fachada(o, c)
    filme(o)
    palco(o, c, s)
    plateia(o, s)
    terreo(o, c, s)
    cima(o, s)
    clube(o, s)
    cova_das_salas(o, c, -14.5, 1.1)
    neve_no_pe(o, [(14.34, -8.6, 14.34, -4.9), (14.34, -3.0, 14.34, 2.2), (14.34, 4.9, 14.34, 9.4), (-14.34, -9.3, -14.34, -4.2), (-14.34, -1.5, -14.34, 3.9), (-14.34, 4.9, -14.34, 9.4)], 0.06)
    neve_no_pe(o, [(-13.4, 10.12, -11.4, 10.12), (11.0, 10.12, 13.6, 10.12), (7.6, 10.12, 9.8, 10.12)])
    tudo_aceso(o)
    neva(o, 0.42, corrimaos=False, comp=0.2)
    o.vistas += [('rua', (6, 1.8, 28), (0, 7, 0)), ('esquina', (-22, 5, 26), (0, 6, 0)), ('entrada', (3.5, 1.7, 17), (0, 3.2, 9)), ('fundos', (18, 6, -24), (0, 5, 0)), ('telhado', (14, 24, 22), (0, 9, 0)), ('sala_cine', (1.0, 1.8, 3.2), (-0.6, 2.4, -8)), ('do_balcao', (-3.2, 6.0, 3.2), (0.5, 3, -8)), ('do_palco', (0.6, 1.9, -7.4), (0, 2.4, 3))]
    o.termina()
