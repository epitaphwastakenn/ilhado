from LUGAR_porto_casas import *

estilos['p_chapa_amarela'] = dict(estilos['chapa'], base='MechaYellow', tons=('MechaYellow',), raros=('MechaYellow',), juntas=(0.6, 0, 0.09, 0.03, 'MechaYellow'))


def trelica(k, p, q, w, h, passo, cor, r=0.07, fio=0.04):
    p, q = Vector(p), Vector(q)
    d = (q - p).normalized()
    lado = Vector((0, 1, 0)).cross(d).normalized() if abs(d.y) < 0.97 else Vector((1, 0, 0))
    alto = d.cross(lado).normalized()
    n = max(2, round((q - p).length / passo))
    afina = lambda t: 1 - 0.45 * t
    canto = lambda i, s, a: p.lerp(q, i / n) + (lado * s * w / 2 + alto * a * h / 2) * afina(i / n)
    for s, a in ((-1, -1), (1, -1), (1, 1), (-1, 1)): k.viga(canto(0, s, a), canto(n, s, a), r * 2, r * 2, cor, 0)
    for i in range(n):
        for (s, a), (s1, a1) in (((-1, -1), (1, -1)), ((1, -1), (1, 1)), ((1, 1), (-1, 1)), ((-1, 1), (-1, -1))):
            c0, c1 = ((s, a), (s1, a1)) if i % 2 else ((s1, a1), (s, a))
            k.viga(canto(i, *c0), canto(i + 1, *c1), fio * 2, fio * 2, cor, 0)
            if i: k.viga(canto(i, s, a), canto(i, s1, a1), fio * 2, fio * 2, cor, 0)


def trilhos(c, y, pts): c.guardas.append(('amarelo', [[(x, y, z) for x, z in pts]]))


def guindaste():
    o = Obra('porto_guindaste', 'ILHA/')
    c = o.corpo('portico', 0, 0, fora='p_chapa_amarela', te=0.15, moderno=True, desce=False)
    deque = c.sala('deque', -4.6, 4.4, -4.6, 4.6, 5.1, ceu=True, piso='grade', laje=0.4)
    patamar = c.sala('patamar', 4.4, 6.0, -4.6, -2.9, 5.1, ceu=True, piso='grade', laje=0.25)
    alto = c.sala('alto', -2.8, 4.4, -4.6, 0.05, 9.0, ceu=True, piso='grade', laje=0.35)
    volta = c.sala('volta', -4.6, -2.8, -4.6, -2.6, 9.0, ceu=True, piso='grade', laje=0.35)
    cabine = c.sala('cabine', -2.2, 3.8, 0.2, 4.4, 9.0, 2.9, piso='grade', parede='chapa', teto='SteelGrayLight', laje=0.35, cobre=0.2)
    for x in (-4.2, 4.0):
        for z in (-4.2, 4.2):
            c.solido(x - 0.35, x + 0.35, z - 0.35, z + 0.35, 0.0, 4.7, 'MechaYellow')
            c.solido(x - 0.6, x + 0.6, z - 0.6, z + 0.6, -0.4, 0.55, 'Concrete')
    for x, z in ((-2.45, -4.2), (-2.0, 2.2), (4.0, -2.55), (4.0, 4.2)): c.solido(x - 0.2, x + 0.2, z - 0.2, z + 0.2, 5.1, 8.65, 'MechaYellow')
    for z in (-4.35, 4.0): c.solido(-4.6, 4.4, z, z + 0.35, 4.35, 4.7, 'MechaYellow')
    for x in (-4.35, 3.8): c.solido(x, x + 0.35, -4.6, 4.6, 4.35, 4.7, 'MechaYellow')
    c.escada('fora', 'patamar', 5.2, 4.9, 's', 1.5, material='ferro', guarda='amarelo')
    c.escada('deque', 'volta', -3.7, 3.4, 's', 1.5, material='ferro', guarda='amarelo')
    trilhos(c, 5.1, [(4.3, -2.8), (4.3, 4.5), (-4.5, 4.5), (-4.5, -4.5), (5.9, -4.5), (5.9, -2.95)])
    trilhos(c, 9.0, [(-2.7, -2.55), (-2.7, -0.05)])
    trilhos(c, 9.0, [(-4.5, -2.65), (-4.5, -4.5), (4.3, -4.5), (4.3, -0.05)])
    c.porta('cabine', 'alto', 's', 0.2, 1.3, 2.5, tipo='porta')
    c.janela('cabine', 'n', 0.8, 4.6, 1.8, 0.8)
    c.janela('cabine', 'l', 2.3, 2.6, 1.6, 0.9)
    c.janela('cabine', 'o', 2.3, 2.6, 1.6, 0.9)
    cabine.poe('console_controle', 1.6, 3.4, 180)
    cabine.poe('cadeira_escritorio', 1.6, 2.35, 0)
    cabine.canto('armario_vestiario', 'so')
    cabine.encosta('painel_eletrico', 's', 2.8)
    cabine.teto('luminaria_teto', 0.8, 2.3, cor='TorchGlow', alcance=8, forca=1.8)
    o.caixa(cabine, 'militar', -1.4, 3.7, 180)
    cabine.saque(0.3, 2.2, 'Military')
    deque.poe('guincho', 1.2, 2.4)
    deque.poe('gerador', 1.4, -1.8)
    deque.saque(-1.4, -3.2, 'General')
    deque.luz(0, 2.6, 0, 'TorchGlow', 9, 1.5)
    alto.posto(1.6, -2.6, 180, 'guarda', 8)

    def faz():
        b = bloco('lanca')
        k = b.k
        for x in (-4.2, 4.0): k.viga((x, 0.6, -3.9), (x, 4.4, 3.9), 0.2, 0.2, 'MechaYellow', 0)
        k.viga((4.0, 5.2, 4.0), (4.0, 8.6, -2.6), 0.16, 0.16, 'MechaYellow', 0)
        k.viga((4.0, 7.5, -2.6), (4.0, 8.7, -4.3), 0.16, 0.16, 'MechaYellow', 0)
        for s in (-1, 1):
            k.viga((0.8 + s * 2.2, 12.1, 0.6), (0.8 + s * 0.5, 20.0, -0.6), 0.3, 0.3, 'MechaYellow', 0)
            k.viga((0.8 + s * 1.6, 9.2, -4.2), (0.8 + s * 0.5, 20.0, -0.6), 0.24, 0.24, 'MechaYellow', 0)
            k.viga((0.8 + s * 1.146, 17.0, -0.144), (0.8 + s * 0.948, 15.6, -2.067), 0.14, 0.14, 'MechaYellow', 0)
        k.quina(0.0, 19.8, -0.85, 1.6, 20.15, -0.35, 'MechaYellow')
        k.quina(-0.9, 12.02, 1.2, 2.5, 12.7, 3.6, 'MechaGray')
        trelica(k, (0.8, 12.6, 3.2), (0.8, 27.5, 24.0), 1.7, 1.5, 2.0, 'MechaYellow', 0.075, 0.035)
        k.torneia([(0.44, -0.3), (0.5, -0.27), (0.5, 0.27), (0.44, 0.3)], 'MetalDark', 18, (0.8, 27.6, 24.0), 'x')
        k.viga((0.24, 27.6, 24.0), (1.36, 27.6, 24.0), 0.16, 0.16, 'MetalDark', 0)
        for x in (0.27, 1.21): k.quina(x, 27.0, 23.62, x + 0.12, 27.98, 24.36, 'MechaYellow')
        k.quina(0.3, 27.9, 23.72, 1.3, 28.0, 23.92, 'MechaYellow')
        k.torneia([(0.05, 27.98), (0.05, 28.16)], 'MetalDark', 10, (0.8, 0, 23.82))
        k.torneia([(0.4, -0.5), (0.4, 0.5)], 'MetalDark', 10, (0.8, 20.3, -0.6), 'x')
        for x in (0.6, 1.0):
            b.d.path([(x, 20.6, -0.6), (x, 27.9, 23.9)], 0.03, 4, 'Black', (False, False), False)
            b.d.path([(x, 20.5, -0.7), (x, 12.7, 2.0)], 0.03, 4, 'Black', (False, False), False)
            b.d.path([(x, 27.5, 24.5), (x, 17.6, 24.5)], 0.03, 4, 'Black', (False, False), False)
        k.quina(0.45, 16.7, 24.2, 1.15, 17.7, 24.8, 'MechaYellow')
        k.argola((0.8, 16.45, 24.5), 0.2, 0.06, 'MetalDark', 9, 'z', 5)
        with b.frame(0.8, 12.4, 24.5, 12):
            for x in (-2.9, 2.9):
                for z in (-1.1, 1.1): b.d.path([(0, 3.84, 0), (x, 2.55, z)], 0.028, 4, 'Black', (False, False), False)
            conteinerCorpo(b, 'ClothOrange', 'BRISA')
            b.solido(-3.03, 0, -1.22, 3.03, 2.59, 1.22)
        for x, y, z in ((0.8, 28.28, 23.82), (0.8, 20.78, -0.6)):
            b.g.blob((x, y, z), 0.16, 'Red', 1, 0, 1, True)
            spot('luz', x, y, z, 60, (9.0, 1.6, 1.5), 'Red')
        escrita(b, 'PORTO COQUEIRO', 0, 4.52, 4.36, 0, 0.26, 'Black')
        escrita(b, 'PORTO COQUEIRO', 0, 4.52, -4.36, 180, 0.26, 'Black')
    o.depois.append(faz)
    o.vistas += [('longe', (-22, 3, 26), (0, 13, 6)), ('cidade', (14, 1.8, -20), (0, 11, 0)), ('deque', (3.4, 6.8, -3.8), (-3, 6.4, 3.4))]
    o.termina()


def armazem():
    o = Obra('porto_armazem', 'ILHA/')
    c = o.corpo('galpao', 0, 0, fora=[(1.1, 'concreto'), (None, 'p_tijolo')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    a, d = 0.1, 3.7
    g = c.sala('galpao', -15.2, 15.2, -7.2, 7.2, a, 6.6, piso='concreto', parede='p_tijolo', cobre=0)
    pn = c.sala('passarela_n', -15.2, 15.2, 5.0, 7.2, d, 2.9, piso='grade', parede='p_tijolo', teto='PlankDark', dentro=True, laje=0.25, cobre=0)
    ps = c.sala('passarela_s', -15.2, 15.2, -7.2, -5.0, d, 2.9, piso='grade', parede='p_tijolo', teto='PlankDark', dentro=True, laje=0.25, cobre=0)
    pt = c.sala('ponte', -1.2, 1.2, -5.0, 5.0, d, 2.9, piso='grade', parede='p_tijolo', teto='PlankDark', dentro=True, laje=0.25, cobre=0)
    for q in ((-15.2, 15.2, 5.0, 7.2), (-15.2, 15.2, -7.2, -5.0), (-1.2, 1.2, -5.0, 5.0)): c.solido(*q, d - 0.25, d, 'MetalPlateDark')
    for x in (-10, -5, 5, 10):
        for z in (-5.15, 5.15): c.solido(x - 0.11, x + 0.11, z - 0.11, z + 0.11, a, d - 0.25, 'MetalPlateDark')
    c.soco(-15.2, 15.2, -7.2, 7.2, -1.0, 0.3, 0.08)
    c.friso(-15.2, 15.2, -7.2, 7.2, 6.6, 0.35, 0.12, 'Concrete')
    for x in (-15.2, -10.2, -5.2, 0.0, 5.2, 10.2, 15.2):
        for z0, z1 in ((7.6, 7.78), (-7.78, -7.6)): c.solido(x - 0.3, x + 0.3, z0, z1, -0.5, 6.3, 'Concrete', fora=True)
    c.telhado(-15.2, 15.2, -7.2, 7.2, 6.7, 3.0, 'x', 'telha_barro', 0.6, tesouras=3.0)
    c.escada('galpao', 'passarela_n', 14.4, -0.4, 'n', 1.5, material='ferro', guarda='amarelo')
    c.escada('galpao', 'passarela_s', -14.4, 0.4, 's', 1.5, material='ferro', guarda='amarelo')
    for pts in ([(-15.1, 5.05), (-1.15, 5.05), (-1.15, -5.05), (-13.55, -5.05)], [(13.55, 5.05), (1.15, 5.05), (1.15, -5.05), (15.1, -5.05)]): trilhos(c, d, pts)
    for x in (-7.7, 7.7): c.abre('galpao', 'fora', 'n', x, 4.0, 3.2, 'vao')
    c.porta('galpao', 'fora', 'n', 2.6, 1.3, 2.5)
    c.abre('galpao', 'fora', 's', -2.6, 3.6, 3.2, 'vao')
    c.porta('galpao', 'fora', 's', 7.7, 1.4, 2.5)
    c.abre('galpao', 'fora', 'o', 2.7, 4.0, 4.4, 'vao')
    for x in (-12.7, -7.7, -2.6, 2.6, 7.7, 12.7):
        c.janela('passarela_n', 'n', x, 2.2, 1.3, 1.0)
        c.janela('passarela_s', 's', x, 2.2, 1.3, 1.0)
    c.janela('galpao', 'l', 2.0, 2.4, 1.6, 4.2)
    c.janela('galpao', 'l', -2.6, 2.4, 1.6, 4.2)
    g.poe('p_conteiner', 7.8, -2.6, 0)
    g.poe('empilhadeira', -4.4, 0.6, 40)
    for x, z, n in ((-10.8, -4.0, 'pallet_sacos'), (-9.2, -4.0, 'pallet_sacos'), (-7.4, -3.9, 'tambores_pallet'), (4.0, 2.6, 'pallet_sacos'), (11.0, 2.0, 'tambores_pallet'), (4.0, 0.8, 'bobina_cabo')): g.poe(n, x, z)
    for u in (-13.0, -11.7): g.encosta('estante_aco', 'n', u)
    for x, z, q in ((11.6, -0.2, 20), (12.9, -0.6, -10), (-3.0, -3.6, 10), (10.0, 3.8, 0)): g.poe('p_caixote_peixe', x, z, q)
    mesa = g.poe('mesa_escritorio', 13.0, -6.2, 0)
    o.sobre(mesa, 'telefone', -0.45, 0.1)
    o.sobre(mesa, 'prancheta', 0.1, 0.1)
    g.poe('cadeira_escritorio', 13.0, -5.3, 180)
    g.encosta('arquivo_aco', 's', 14.6)
    g.encosta('quadro_avisos', 's', 11.4, y=1.0)
    pn.poe('tambor', -14.6, 6.6)
    pn.encosta('estante_aco', 'n', -5.2)
    ps.encosta('estante_aco', 's', 5.2)
    ps.poe('p_corda_rolo', 11.8, -6.3)
    for x in (-9.24, 0, 9.24):
        g.luz(x, 5.2, 0, 'TorchGlow', 13, 2.0)
        o.depois.append(lambda x=x: pendente(c, x, 6.3, 0, 1.0))
    for q, z in ((pn, 6.1), (ps, -6.1)):
        for x in (-8, 8): q.luz(x, 2.4, z, 'TorchGlow', 9, 1.1)
    for x, z in ((-7.7, 3.4), (7.7, 3.4)): g.luz(x, 2.6, z, 'TorchGlow', 8, 1.1)
    o.caixa(g, 'ferramentas', -6.2, -6.0, 0)
    o.caixa(ps, 'militar', 14.4, -6.3, -90)
    g.saque(-6.0, 3.0, 'Tools')
    g.saque(2.4, -3.4, 'General')
    g.saque(9.6, 0.4, 'General')
    pn.saque(9.4, 6.2, 'Military')
    pn.saque(-9.0, 6.1, 'Tools')
    espalha(g, 'Tools', 8)
    g.posto(-1.4, 2.6, 0, 'guarda', 12)
    pt.posto(0, -1.0, 0, 'guarda', 10)

    def fora():
        b = bloco('galpao_fora')
        letreiro(b, 'ARMAZÉM 3', -15.72, 6.9, -3.3, -90, 4.6, 1.1, 'PlasterCream', 'HullRed')
        letreiro(b, 'ARMAZÉM 3', 15.62, 7.0, 0, 90, 5.4, 1.2, 'PlasterCream', 'HullRed')
        letreiro(b, 'ARMAZÉM 3', 0.0, 3.95, 7.8, 0, 3.6, 0.8, 'PlasterCream', 'HullRed')
    o.depois.append(fora)
    o.vistas += [('frente', (-16, 1.8, 22), (0, 4, 0)), ('passarela', (-13, 5.4, 6.1), (6, 3, -4)), ('baixo', (-13.6, 1.8, 3), (8, 3, -2)), ('mar', (14, 1.8, -20), (0, 4, 0))]
    o.termina()


def pendente(c, x, y, z, cai):
    with c.quadro(x, y, z):
        b = c.b
        b.d.path([(0, 0.6, 0), (0, -cai + 0.25, 0)], 0.015, 4, 'Black', (False, False), False)
        b.d.torneia([(0.07, -cai + 0.3), (0.09, -cai + 0.2), (0.34, -cai), (0.32, -cai), (0.07, -cai + 0.17)], 'PaintGreen', 10, tampas=(True, True))
        b.g.blob((0, -cai + 0.04, 0), 0.1, 'Flash', 0, 0, 1, True)


def capitania():
    o = Obra('porto_capitania', 'ILHA/')
    c = o.corpo('capitania', 0, 0.2, fora=[(1.0, 'p_barra_azul'), (None, 'p_branco')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    a, d, e = 0.2, 4.1, 8.0
    rec = c.sala('recepcao', -6.4, 0.6, -0.8, 5.0, a, 3.4, piso='xadrez', parede='p_creme', teto='PlasterWhite')
    radio = c.sala('radio', -6.4, 0.6, -5.4, -1.15, a, 3.4, piso='tabua', parede='p_creme', teto='PlasterWhite')
    dep = c.sala('deposito', 0.95, 6.2, 1.15, 5.0, a, 3.4, piso='concreto', parede='p_branco', teto='PlasterWhite')
    t0 = c.sala('escada0', 0.95, 6.2, -5.4, 0.8, a, 3.4, piso='xadrez', parede='p_creme', teto='PlasterWhite')
    t1 = c.sala('chefia', 0.95, 6.2, -5.4, 0.8, d, 3.4, piso='tabua', parede='p_creme', teto='PlasterWhite')
    t2 = c.sala('vigia', 0.95, 6.2, -5.4, 0.8, e, 3.0, piso='tabua', parede='p_celeste', teto='PlasterWhite')
    ter = c.sala('terraco', -6.8, 0.55, -5.8, 5.4, d, ceu=True, piso='lajota')
    ter2 = c.sala('terraco_n', 0.55, 6.6, 1.2, 5.4, d, ceu=True, piso='lajota')
    for s in (ter, ter2): c.parapeito(s, 1.0, 0.22, cor='PlasterWhite')
    c.soco(-6.4, 6.2, -5.4, 5.0, -1.0, 0.35, 0.06)
    c.friso(-6.4, 6.2, -5.4, 5.0, 4.05, 0.26, 0.1, 'ClothNavy')
    c.friso(0.95, 6.2, -5.4, 0.8, 8.0, 0.26, 0.1, 'ClothNavy')
    c.telhado(0.95, 6.2, -5.4, 0.8, 11.5, 1.7, 'z', 'telha_barro', 0.6)
    c.escada('escada0', 'chefia', 5.45, -0.7, 's', 1.5, 'U', escada_cor('PlasterCream'), 'd', 'ferro')
    c.escada('chefia', 'vigia', 5.45, -0.7, 's', 1.5, 'U', escada_cor('PlasterCream'), 'd', 'ferro')
    c.porta('recepcao', 'fora', 'n', -2.9, 1.9, 2.6)
    c.porta('recepcao', 'radio', 's', -1.6, 1.3, 2.5)
    c.abre('recepcao', 'escada0', 'l', 0.05, 1.3, 2.6, 'vao')
    c.porta('radio', 'fora', 's', -4.8, 1.3, 2.5)
    c.porta('deposito', 'recepcao', 'o', 3.2, 1.3, 2.5)
    c.porta('deposito', 'fora', 'n', 4.4, 1.6, 2.5)
    c.porta('chefia', 'terraco_n', 'n', 3.6, 1.3, 2.5)
    for x in (-5.2, -0.6): c.janela('recepcao', 'n', x, 1.6, 1.6)
    c.janela('recepcao', 'o', 2.2, 2.2, 1.6)
    c.janela('radio', 'o', -3.4, 2.0, 1.6)
    c.janela('radio', 's', -1.4, 2.6, 1.6)
    c.janela('deposito', 'l', 3.0, 1.6, 1.2, 1.3)
    c.janela('escada0', 's', 2.05, 1.3, 1.5)
    c.janela('chefia', 's', 2.05, 1.3, 1.6)
    c.janela('chefia', 'o', -2.6, 1.8, 1.6)
    c.janela('vigia', 's', 2.3, 2.3, 1.7, 0.8)
    c.janela('vigia', 's', 4.9, 2.1, 1.7, 0.8)
    c.janela('vigia', 'n', 2.3, 2.3, 1.7, 0.8)
    c.janela('vigia', 'n', 4.9, 2.1, 1.7, 0.8)
    for z in (-4.0, -0.9): c.janela('vigia', 'o', z, 2.4, 1.7, 0.8)
    for z in (-4.0, -0.9): c.janela('vigia', 'l', z, 2.4, 1.7, 0.8)
    bal = rec.poe('balcao_hotel', -4.3, 1.4)
    o.sobre(bal, 'telefone', -0.7, 0.12)
    rec.poe('cadeira_escritorio', -4.3, 0.35)
    rec.canto('planta_vaso', 'no')
    rec.encosta('mapa_parede', 's', -3.7, y=0.9)
    rec.encosta('quadro_avisos', 's', -5.5, y=1.0)
    lampada(rec, -2.9, 2.2, forca=1.6)
    m = radio.encosta('bancada_lab', 'l', -3.2)
    o.sobre(m, 'radio_mochila', 0.0, 0.0)
    radio.poe('cadeira_escritorio', -1.0, -3.2, 90)
    radio.encosta('console_controle', 'n', -4.4)
    radio.encosta('arquivo_aco', 'o', -5.05)
    lampada(radio, forca=1.6)
    dep.encosta('estante_aco', 's', 2.2)
    dep.encosta('estante_aco', 's', 3.5)
    dep.poe('p_corda_rolo', 2.6, 4.2)
    lampada(dep)
    lampada(t0, 1.9, -2.5)
    mc = t1.encosta('mesa_escritorio', 'o', -4.55)
    o.sobre(mc, 'telefone', -0.45, 0.1)
    o.sobre(mc, 'luminaria_mesa', 0.45, 0.0)
    t1.encosta('cofre_pequeno', 'o', -1.15)
    lampada(t1, 1.9, -2.5)
    t2.poe('cadeira_escritorio', 1.5, -4.6, 160)
    lampada(t2, 1.9, -2.5, forca=1.5)
    ter.poe('p_antena_tv', -5.7, 4.2)
    ter.poe('p_mesa_guarda_sol', -4.6, -3.6)
    ter.poe('banco_vestiario', -2.0, 4.4)
    ter.luz(-3, 2.4, 1, 'TorchGlow', 10, 1.4)
    rec.saque(-0.8, 3.6, 'Office')
    radio.saque(-3.4, -4.4, 'Office')
    dep.saque(3.6, 2.6, 'Tools')
    t1.saque(2.3, 0.0, 'Office')
    t2.saque(1.9, -2.2, 'Military')
    o.caixa(dep, 'ferramentas', 1.55, 4.4, 180)
    o.caixa(t2, 'arsenal', 1.7, 0.25, 180)
    espalha(rec, 'Office', 2)
    espalha(radio, 'Office', 2)
    espalha(dep, 'Tools', 3)
    espalha(t1, 'Office', 2)
    rec.posto(-0.9, 1.9, 0, 'guarda', 10)
    ter.posto(-3.0, -1.6, 0, 'guarda', 9)

    def mastro():
        b = bloco('mastro')
        with b.frame(c.x, c.y0, c.z, c.yaw):
            k, x, z, n, lado, y0, y1 = b.k, -3.4, 1.6, 9, 1.1, d, d + 17.0
            canto = lambda i, j: Vector((x + math.cos(math.tau * j / 3) * lado * (1 - 0.72 * i / n) * 0.62, y0 + (y1 - y0) * i / n, z + math.sin(math.tau * j / 3) * lado * (1 - 0.72 * i / n) * 0.62))
            for i in range(n):
                cor = ('Red', 'EyeWhite')[i % 2]
                for j in range(3):
                    k.viga(canto(i, j), canto(i + 1, j), 0.09, 0.09, cor, 0)
                    b.d.viga(canto(i, j), canto(i + 1, (j + 1) % 3), 0.05, 0.05, cor, 0)
                    b.d.viga(canto(i + 1, j), canto(i + 1, (j + 1) % 3), 0.05, 0.05, cor, 0)
            for j in range(3): k.quina(canto(0, j).x - 0.16, y0, canto(0, j).z - 0.16, canto(0, j).x + 0.16, y0 + 0.14, canto(0, j).z + 0.16, 'Concrete')
            b.solido(x - 0.5, y0, z - 0.6, x + 0.68, y0 + 9, z + 0.6)
            k.viga((x, y1 - 0.2, z), (x, y1 + 2.4, z), 0.06, 0.06, 'EyeWhite', 0)
            for y, r in ((y1 - 2.0, 0.55), (y1 - 5.6, 0.7)):
                aro = lado * (1 - 0.72 * (y - y0) / (y1 - y0)) * 0.62 + 0.05
                k.torneia([(aro, -0.03), (aro, 0.03)], 'MetalDark', 14, (x, y, z))
                with b.frame(x, y, z, 150):
                    k.viga((0, 0, -0.1), (0, 0, 0.3), 0.09, 0.09, 'SteelGrayLight', 0)
                    k.torneia([(0.07, 0.24), (0.12, 0.28), (0.12, 0.4), (0.05, 0.42)], 'SteelGrayLight', 12, (0, 0, 0), 'z')
                    b.d.viga((0, 0, 0.3), (0, 0, 0.78), 0.04, 0.04, 'MetalDark', 0)
                    b.d.torneia([(0.06, 0.76), (0.06, 0.86)], 'MetalDark', 10, (0, 0, 0), 'z')
                    k.torneia([(0.1, 0.3), (r, 0.62), (r * 0.94, 0.62), (0.1, 0.36)], 'EyeWhite', 12, (0, 0, 0), 'z')
            for px, pz in ((-6.5, -5.4), (-6.5, 5.0), (0.2, 5.0)): b.d.path([(x, y1 - 3.5, z), (px, d + 1.0, pz)], 0.018, 3, 'MetalDark', (False, False), False)
            b.g.blob((x, y1 + 2.5, z), 0.15, 'Red', 1, 0, 1, True)
            b.marca('luz', 'Red', x, y1 + 2.5, z, 60, 10.0, 1.8, 1.5)
            letreiro(b, 'CAPITANIA DO PORTO', -2.9, 3.42, 5.42, 0, 5.6, 0.62, 'PlasterCream', 'ClothNavy')
    o.depois.append(mastro)
    pinta_folhas(c, 'ClothNavy')
    o.vistas += [('frente', (-10, 1.8, 18), (0, 5, 0)), ('mar', (12, 1.8, -18), (0, 5, 0)), ('terraco', (-6, 5.8, -5), (3, 6.4, 3))]
    o.termina()


pecas_.update({'porto_' + f.__name__: f for f in (guindaste, armazem, capitania)})
if __name__ == '__main__':
    for nome in args():
        if nome in pecas_: pecas_[nome]()
