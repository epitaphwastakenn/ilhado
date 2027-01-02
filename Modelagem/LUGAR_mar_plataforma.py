from LUGAR_ilha_pesqueiros import *
from LUGAR_mar_kit import *


def trelica(b, a, c, w, passos, cor, r=0.06):
    a, c = Vector(a), Vector(c)
    rumo = (c - a).normalized()
    u = rumo.cross(Vector((0, 1, 0)) if abs(rumo.y) < 0.9 else Vector((1, 0, 0))).normalized()
    v = rumo.cross(u)
    quinas = [(u * x + v * y) * w / 2 for x, y in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
    for q in quinas: b.k.tube(tuple(a + q), tuple(c + q), r, r, 7, cor, (True, True))
    for i in range(passos):
        p0, p1 = a.lerp(c, i / passos), a.lerp(c, (i + 1) / passos)
        for k in range(4):
            q, s = quinas[k], quinas[(k + 1) % 4]
            b.k.tube(tuple(p0 + (q if i % 2 else s)), tuple(p1 + (s if i % 2 else q)), r * 0.6, r * 0.6, 6, cor, (True, True))
            b.k.tube(tuple(p1 + q), tuple(p1 + s), r * 0.6, r * 0.6, 6, cor, (True, True))
    b.casco([tuple(p + q) for p in (a, c) for q in quinas])


def plataforma():
    o = Obra('plataforma', 'MAR/', 'Plataforma Netuno 3')
    tona(o, 0.0, 36, 14)
    o.alcance = 46
    a, b2, d3 = 9.0, 13.5, 17.6
    w = o.corpo('conves', 0, 0, 0, fora='casco_branco', te=0.2, alto=True, moderno=True)
    c = o.corpo('modulos', 0, 0, 0, fora=[(a + 1.0, 'casco_vermelho'), (None, 'casco_branco')], te=0.25, alto=True, moderno=True)
    ceu = dict(ceu=True, piso='chapa_piso', laje=0.4)
    w.sala('desembarque', 14, 17.6, -12, -6.3, 1.0, **ceu)
    d1 = w.sala('deck1', -13, 13, -10, 10, a, **ceu)
    w.sala('orelha', 13, 17.6, 5.2, 9.4, a, **ceu)
    d2 = w.sala('deck2', -13, 13, 0.05, 4.0, b2, **ceu)
    d2b = w.sala('corredor2', -2.55, 2.55, -10, 0.05, b2, **ceu)
    topo = w.sala('deck3', -13, 13, -10, 0.05, d3, **ceu)
    w.sala('deck3b', -6, 2.1, 0.05, 4.0, d3, **ceu)
    w.escada('desembarque', 'orelha', 15.8, -7.2, 'n', 1.8, material='ferro', guarda='amarelo')
    w.escada('deck1', 'corredor2', 0, 7.6, 's', 1.8, material='ferro', guarda='amarelo')
    w.escada('deck2', 'deck3b', 8.3, 3.0, 'o', 1.6, material='ferro', guarda='amarelo')
    sal = dict(piso='chapa_piso', teto='SteelGrayDark', laje=0.3)
    maq = c.sala('maquinas', -12.4, -2.8, -9.4, -0.2, a + 0.06, 3.7, parede='nau_maquinas', **sal)
    alo = c.sala('alojamento', 2.8, 12.4, -9.4, -0.2, a + 0.06, 3.7, parede='nau_menta', **sal)
    con = c.sala('controle', -12.4, -2.8, -9.4, -0.2, b2 + 0.06, 3.4, parede='nau_creme', **sal)
    ref = c.sala('refeitorio', 2.8, 12.4, -9.4, -0.2, b2 + 0.06, 3.4, parede='nau_celeste', **sal)
    for q, x in (('maquinas', -7.5), ('alojamento', 7.5), ('controle', -6), ('refeitorio', 6)): c.porta(q, 'fora', 'n', x, 1.6, 2.5, folha=False)
    for q, l in (('maquinas', 'l'), ('alojamento', 'o'), ('controle', 'l'), ('refeitorio', 'o')): c.porta(q, 'fora', l, -5, 1.5, 2.5, folha=False)
    for q, l, us in (('maquinas', 'o', (-7, -3)), ('alojamento', 'l', (-7, -3)), ('controle', 'o', (-2.4,)), ('refeitorio', 'l', (-7, -3)), ('controle', 's', (-10, -6)), ('refeitorio', 's', (6, 10)), ('alojamento', 's', (10.2,)), ('controle', 'n', (-10,)), ('refeitorio', 'n', (10,))):
        for u in us: c.janela(q, l, u, 2.0, 1.4, 1.0)
    for y in (a, d3):
        pts = [(-12.85, y, 9.85), (-12.85, y, -9.85), (12.85, y, -9.85), (12.85, y, 5.1)] if y == a else [(-6.1, y, -0.1), (-12.85, y, -0.1), (-12.85, y, -9.85), (12.85, y, -9.85), (12.85, y, -0.1), (2.2, y, -0.1)]
        w.guardas.append(('ferro', [pts]))
    w.guardas.append(('ferro', [[(-12.85, a, 9.85), (12.85, a, 9.85), (12.85, a, 9.5)]]))
    w.guardas.append(('ferro', [[(17.45, a, 5.4), (17.45, a, 9.25), (13.1, a, 9.25)]]))
    w.guardas.append(('ferro', [[(-12.85, b2, 0.7), (-12.85, b2, 3.85), (-1.2, b2, 3.85)], [(1.2, b2, 3.85), (12.85, b2, 3.85), (12.85, b2, 0.7)]]))
    w.guardas.append(('ferro', [[(-5.85, d3, 0.0), (-5.85, d3, 3.85), (2.0, d3, 3.85)]]))

    def estrutura():
        b = bloco('jaqueta')
        anel = lambda x, z, r, h: [(x + math.sin(math.tau * j / 14) * r, h, z + math.cos(math.tau * j / 14) * r) for j in range(14)]
        for sx in (-1, 1):
            for sz in (-1, 1):
                x, z = sx * 10.5, sz * 7.5
                b.k.rings([anel(x, z, r, h) for r, h in ((1.05, -18), (1.05, -0.9), (1.2, -0.85), (1.2, 0.5), (1.05, 0.55), (1.05, 2.2), (1.05, 2.5), (1.05, 7.6), (1.5, 8.55))], lambda i, j: 'MossRock' if i in (2, 3) else 'Rust' if i == 4 or i == 0 and j % 3 == 0 else 'Hazard' if i == 6 else 'BlossomYellowDark', (True, True))
                b.solido(x - 0.95, -18, z - 0.95, x + 0.95, 8.55, z + 0.95)
        for y0, y1 in ((-16, -7.5), (-7.5, 1.6), (1.6, 8.0)):
            for sz in (-1, 1):
                b.k.tube((-10.5, y0, sz * 7.5), (10.5, y1, sz * 7.5), 0.3, 0.3, 9, 'BlossomYellowDark', (True, True))
                b.k.tube((10.5, y0, sz * 7.5), (-10.5, y1, sz * 7.5), 0.3, 0.3, 9, 'BlossomYellowDark', (True, True))
            for sx in (-1, 1):
                b.k.tube((sx * 10.5, y0, -7.5), (sx * 10.5, y1, 7.5), 0.3, 0.3, 9, 'BlossomYellowDark', (True, True))
                b.k.tube((sx * 10.5, y0, 7.5), (sx * 10.5, y1, -7.5), 0.3, 0.3, 9, 'BlossomYellowDark', (True, True))
        for z in (-9, -3, 3, 9): b.k.tijolo(-12.9, 8.1, z - 0.2, 12.9, 8.6, z + 0.2, 'SteelGrayDark')
        for x in (-12, -4, 4, 12): b.k.tijolo(x - 0.2, 8.0, -9.8, x + 0.2, 8.55, 9.8, 'SteelGrayDark')
        for x in (14.3, 17.3):
            for z in (-11.7, -6.6): b.k.tube((x, -18, z), (x, 0.65, z), 0.22, 0.22, 9, 'BlossomYellowDark', (True, True))
        b.k.tube((15.8, 8.4, 5.5), (11.2, 5.4, 7.2), 0.16, 0.16, 8, 'SteelGrayDark', (True, True))
        for x, z in ((0, -4), (0, 4), (-3, 0)): b.k.tube((x, -18, z), (x, 8.7, z), 0.34, 0.34, 10, 'Rust', (True, True))
        for x in (-11.5, -4, 4, 11.5): b.k.tube((x, a, 3.7), (x, b2 - 0.35, 3.7), 0.11, 0.11, 8, 'SteelGrayDark', (True, True), solid=True)
        for x in (-5.6, 1.2): b.k.tube((x, b2, 3.7), (x, d3 - 0.35, 3.7), 0.11, 0.11, 8, 'SteelGrayDark', (True, True), solid=True)
        g = bloco('guindaste')
        g.k.rings([anel(9.6, 7.2, r, h) for r, h in ((1.2, a), (1.2, a + 0.3), (0.8, a + 0.4), (0.8, a + 6.6), (1.3, a + 6.8), (1.3, a + 7.3))], lambda i, j: 'Hazard' if i == 4 else 'JumpOrange', (True, True))
        g.solido(8.8, a, 6.4, 10.4, a + 7.3, 8.0)
        with g.frame(9.6, a + 7.3, 7.2, 62):
            g.k.tijolo(-1.3, 0, -1.8, 1.3, 0.3, 1.5, 'SteelGrayDark')
            g.k.tijolo(-1.1, 0.3, -1.8, 1.1, 1.5, -0.6, 'SteelGrayDark')
            g.k.tijolo(-1.2, 0.3, 0.1, -0.1, 1.9, 1.4, 'JumpOrange')
            g.v.tijolo(-1.1, 0.9, 1.4, -0.2, 1.75, 1.43, 'Glass')
            trelica(g, (0.5, 0.5, 1.0), (0.5, 8.5, 17), 0.8, 11, 'JumpOrange')
            trelica(g, (0.5, 0.3, -0.9), (0.5, 4.6, -1.2), 0.6, 4, 'JumpOrange', 0.05)
            for s in (-0.2, 0.2): g.k.tube((0.5 + s, 4.6, -1.2), (0.5 + s, 8.7, 16.8), 0.03, 0.03, 6, 'MetalDark', (True, True))
            g.k.tube((0.5, 8.3, 17), (0.5, -2.4, 17), 0.035, 0.035, 6, 'MetalDark', (True, True))
            g.k.tijolo(0.2, -3.0, 16.7, 0.8, -2.3, 17.3, 'Hazard')
            varre(g, [(0.5, -3.0, 17), (0.5, -3.5, 17), (0.75, -3.8, 17), (0.95, -3.5, 17)], [0.09, 0.09, 0.08, 0.03], 'SteelGrayDark', 7)
        h = bloco('tocha_gas')
        trelica(h, (-12.6, a + 0.2, 9.0), (-21, a + 9, 15), 0.9, 9, 'HullRed')
        h.k.tube((-12.6, a + 0.3, 9.0), (-21.2, a + 9.6, 15.2), 0.13, 0.13, 8, 'SteelGrayDark', (True, True))
        m = bloco('mastro_radio')
        trelica(m, (11.5, d3, -8.5), (11.5, d3 + 8, -8.5), 0.7, 7, 'HullRed')
        m.g.blob((11.5, d3 + 8.15, -8.5), 0.18, 'LightBladeRed', 1)
        p, y = bloco('pouso').d, d3 + 0.025
        disco = lambda r, j: (-7.4 + math.sin(math.tau * j / 40) * r, y, -4.75 + math.cos(math.tau * j / 40) * r)
        for j in range(40):
            p.quad(disco(4.2, j), disco(4.6, j), disco(4.6, j + 1), disco(4.2, j + 1), 'BlossomYellow')
        for x0, x1, z0, z1 in ((-9.1, -8.4, -6.9, -2.6), (-6.4, -5.7, -6.9, -2.6), (-8.4, -6.4, -5.1, -4.4)): p.quad((x0, y, z0), (x0, y, z1), (x1, y, z1), (x1, y, z0), 'EyeWhite')
        for j in range(0, 40, 5):
            x, _, z = disco(4.95, j)
            bloco('pouso').g.blob((x, d3 + 0.09, z), 0.1, 'LumeTeal', 1)
        escrita(bloco('nome'), 'NETUNO 3', -7.6, b2 + 2.95, 0.07, 0, 0.55, 'AquaDeep', 'k')
    o.depois.append(estrutura)
    maq.poe('gerador', -9.6, -6.6, 0)
    maq.encosta('painel_eletrico', 's', -5.4)
    maq.poe('bomba', -5.0, -3.2, 90)
    maq.caixa_saque('ferramentas', 'o', -5)
    maq.saque(-8, -2, 'Garage')
    for u in (4.2, 7.6): alo.encosta('beliche_navio', 's', u)
    alo.encosta('armario_tripulante', 'n', 4.2)
    alo.encosta('armario_tripulante', 'n', 11.4)
    alo.caixa_saque('roupas', 's', 11.3)
    alo.saque(9, -4, 'Bedroom')
    con.encosta('nav_painel_sub', 's', -8)
    con.encosta('tc_radioamador', 'o', -6)
    con.encosta('estante_aco', 's', -3.9)
    con.caixa_saque('arsenal', 'n', -8.2)
    con.saque(-7, -4, 'Military')
    ref.poe('mesa_refeitorio', 6.4, -5.4, 0)
    ref.poe('mesa_refeitorio', 9.8, -5.4, 0)
    ref.encosta('fogao_industrial', 's', 8)
    ref.encosta('geladeira', 's', 3.5)
    ref.caixa_saque('mercado', 'n', 8)
    ref.saque(11.4, -2, 'Kitchen')
    topo.caixa_saque('tesouro_final', 's', 7.0)
    topo.saque(4, -3, 'Military')
    topo.saque(5, -7, 'Gold')
    for q in (maq, alo, con, ref):
        x, z = q.centro
        for dx in (-2.4, 2.4): q.teto('luminaria_teto', x + dx, z, 90)
    d1.poe('tambores_pallet', -11.4, 6.6)
    d1.poe('tambores_tres', -8.6, 8.4)
    d1.poe('caixa_carga', 5.2, 8.6, 15)
    for x, z, g, q in ((-4.5, 6, 0, a), (6, 4.4, 90, a), (-10, 2.4, 180, a), (15.4, 7.6, 180, a), (-8, 2.4, 0, b2), (10.8, 1.4, 0, b2), (-3, -3, 0, d3), (8.5, -5, 90, d3)): o.posto(x, z, g, 'guarda', 18, y=q)
    con.posto(-7.4, -6.2, 0, 'guarda', 8)
    alo.posto(8, -3.4, 0, 'guarda', 8)
    for x, y, z, cor in ((0, a + 3, 8, 'TorchGlow'), (-11, a + 3, 5, 'TorchGlow'), (11, a + 3, 3, 'TorchGlow'), (15.8, 3.2, -9, 'TorchGlow'), (0, b2 + 2.6, 2.4, 'TorchGlow'), (-6, d3 + 3, -4, 'HotSpark'), (6, d3 + 3, -4, 'TorchGlow')): o.luzes.append((None, x, y, z, cor, 13, 2.2))
    desce_agua(o, 17.6, -10, 90, 1.0)
    desce_agua(o, 14.0, -8.4, -90, 1.0)
    o.ponto(None, 'veiculo', 'barco', 20.6, 0, -2.5, 0)
    olhares(o, ('chegada', (34, 2.5, 30), (0, 10, 0), 24), ('mar', (-36, 3, -26), (0, 10, 0), 26), ('embaixo', (19, 2.6, -14), (-4, 5, 2), 22), ('deck', (11.8, 10.8, 5.9), (-6, 11, 0), 18), ('topo', (12, 19.6, -1), (-6, 18, -6), 20))
    o.termina()


if __name__ == '__main__': plataforma()
