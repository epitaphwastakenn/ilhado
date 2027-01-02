from LUGAR_ilha_pesqueiros import *
from LUGAR_mar_kit import *
from LUGAR_mar_naufragio import secao, perfil


def gelo_y(x, z): return 0.45 + 0.12 * math.sin(x * 0.4) * math.cos(z * 0.33)


def baleeiro_gelo():
    o = Obra('baleeiro_gelo', 'MAR/', 'Baleeiro Preso no Gelo')
    tona(o, 0.0, 36, 6, lambda x, z: gelo_y(x, z) if math.hypot(x, z) < 27 else -6)
    o.alcance = 42
    w = o.corpo('navio', 0, 0, 0, fora='m_estrado', te=0.25, alto=True, moderno=True)
    por = dict(piso='tabua', parede='q_guarda', teto='WoodDark')
    porao = w.sala('porao', -3.3, 3.3, -9.5, 7.6, 0.75, 2.9, laje=0.5, **por)
    caldeira = w.sala('caldeira', -3.0, 3.0, 8.0, 13.2, 0.75, 2.9, laje=0.5, **por)
    conves = w.sala('conves', -3.95, 3.95, -12.6, 6.95, 4.05, ceu=True, piso='tabua', laje=0.35)
    cab = w.sala('camara', -3.0, 3.0, 7.2, 13.2, 4.05, 2.7, laje=0.35, piso='tabua', parede='q_guarda', teto='WoodDark')
    w.sala('tombadilho', -3.25, 3.25, 6.95, 13.45, 7.1, ceu=True, piso='tabua', laje=0.3)
    w.abre('porao', 'fora', 'l', -4.0, 2.6, 2.5, 'vao')
    w.abre('porao', 'fora', 'o', 3.0, 1.8, 2.45, 'vao')
    w.porta('porao', 'caldeira', 'n', 0, 1.5, 2.42, folha=False)
    w.porta('camara', 'conves', 's', -1.6, 1.4, 2.42)
    w.escada('porao', 'conves', -2.5, -7.4, 'n', 1.5, material='madeira', guarda='madeira')
    w.janela('camara', 'n', -1.1, 1.8, 1.2, 1.0)
    for l in 'lo': w.janela('camara', l, 10.4, 1.4, 1.1, 1.05)
    w.escada('conves', 'tombadilho', 2.45, 2.3, 'n', 1.45, material='madeira', guarda='madeira')
    for s in (-1, 1): w.guardas.append(('madeira', [[(s * 3.15, 7.1, 8.0 if s > 0 else 7.05), (s * 3.15, 7.1, 13.35)]]))
    w.guardas.append(('madeira', [[(-3.15, 7.1, 13.35), (3.15, 7.1, 13.35)]]))
    w.guardas.append(('madeira', [[(-3.15, 7.1, 7.05), (1.7, 7.1, 7.05)]]))

    def navio():
        b = bloco('casco')
        zs = [-19.5 + i * 1.5 for i in range(24)]
        larg = lambda z: 0.25 + 4.1 * (1 - max(0.0, (-z - 7) / 12.5) ** 1.8) * (1 - 0.3 * suave(8, 15, z))
        topo = lambda z: 4.9 + 1.5 * suave(9, 19, -z) + 0.9 * suave(5, 12, z)
        grade = [[(larg(z) * fx * (1 - 0.5 * suave(8, 19, -z) * (1 - fy)), -1.6 + 1.6 * suave(12, 19, -z) + (topo(z) + 1.6 - 1.6 * suave(12, 19, -z)) * fy, z - 3.2 * suave(8, 19, -z) * fy) for fx, fy in perfil] for z in zs]
        furo = lambda i, j: (zs[i] > -7.1 and zs[i] < -1.6 and grade[i][j][0] > 2 and 0.3 < grade[i][j][1] < 4.0) or (0.4 < zs[i] < 4.0 and grade[i][j][0] < -2 and 0.3 < grade[i][j][1] < 4.0)
        casca(b, grade, 0.16, lambda i, j: 'WoodDark' if (j % 2) else 'BarkDark' if grade[i][j][1] < 3.6 else 'HullRed', lambda i, j: 'PlankDark', lambda i, j: not furo(i, j), eixo=lambda i, j: (0, 2, zs[i]))
        b.k.pol([(x, y, 15.0) for x, y, z in grade[-1]], 'WoodDark')
        b.k.pol([(x, y, 14.84) for x, y, z in grade[-1]][::-1], 'PlankDark')
        for z in (-15.2, -13.9, -12.9):
            l0, l1 = larg(z) - 0.1, larg(z + 1.3) - 0.1
            b.k.pol([(-l0, 4.05, z), (-l1, 4.05, z + 1.3), (l1, 4.05, z + 1.3), (l0, 4.05, z)], 'PlankDark')
            b.k.pol([(l0, 3.8, z), (l1, 3.8, z + 1.3), (-l1, 3.8, z + 1.3), (-l0, 3.8, z)], 'WoodDark')
            b.casco([(x, y, k) for x, k in ((-l0, z), (-l1, z + 1.3), (l1, z + 1.3), (l0, z)) for y in (3.8, 4.05)])
        b.k.tube((0, 5.2, -18.0), (0, 8.2, -27.5), 0.24, 0.1, 9, 'BarkDark', (True, True))
        for z, h in ((-9.8, 15.5), (-0.6, 18.0)):
            b.k.tube((0, 0.8, z), (0, h, z), 0.27, 0.13, 10, 'BarkDark', (True, True))
            b.solido(-0.25, 0.8, z - 0.25, 0.25, h, z + 0.25)
            for y, m in ((h * 0.5, 4.2), (h * 0.76, 3.0)):
                b.k.tube((-m, y, z - 0.28), (m, y, z - 0.28), 0.11, 0.11, 8, 'WoodDark', (True, True))
                varre(b, [(-m + 0.1 + (2 * m - 0.2) * q / 8, y + 0.2 + 0.05 * math.sin(q * 2), z - 0.28) for q in range(9)], lambda t: 0.16 + 0.05 * math.sin(t * 20), 'MummyCloth', 8)
                for q in range(7): b.k.tube((-m + 0.4 + q * (2 * m - 0.8) / 6, y - 0.08, z - 0.28), (-m + 0.4 + q * (2 * m - 0.8) / 6, y - 0.5 - 0.3 * (q % 3), z - 0.28), 0.05, 0.008, 5, 'GlacierIce', (True, True))
            for s in (-1, 1):
                for d in (-1.2, 1.2): bola(b.k, (s * (larg(z + d) - 0.1), topo(z) - 0.06, z + d), 0.13, 'WoodDark', 1, liso=True)
                for d in (-1.2, 1.2): b.k.tube((s * (larg(z + d) - 0.1), topo(z) - 0.1, z + d), (s * 0.1, h * 0.76, z), 0.035, 0.035, 6, 'Rope', (True, True))
        b.k.tube((0, 15.3, -9.8), (0, 17.8, -0.6), 0.03, 0.03, 6, 'Rope', (True, True))
        b.k.tube((0, 15.3, -9.8), (0, 8.1, -27.2), 0.03, 0.03, 6, 'Rope', (True, True))
        escrita(b, 'ESPERANÇA', 0, 4.6, 15.01, 0, 0.62, 'AgedGold', 'k', placa=(4.0, 0.9))
        esqueleto(bloco('marinheiro'), -2.4, 1.0, 11.9, 120, 'senta', 'ClothBlue')

    def gelo():
        b, n = bloco('banquisa'), 40
        aneis = [0, 6, 11, 16, 20.5, 24.5, 27.5, 28.4]
        beira_ = lambda a, r: r * (1 + (0.09 * math.sin(3 * a) + 0.06 * math.sin(7 * a + 1)) * suave(10, 25, r))
        ponto = lambda i, j: (lambda a, r: (math.sin(a) * r, gelo_y(math.sin(a) * r, math.cos(a) * r) if i < 7 else -1.4, math.cos(a) * r))(math.tau * j / n, beira_(math.tau * j / n, aneis[i]))
        for i in range(7):
            for j in range(n):
                q = [ponto(i, j), ponto(i + 1, j), ponto(i + 1, j + 1), ponto(i, j + 1)]
                cor = 'GlacierIce' if i == 6 or (i * 7 + j * 3) % 11 == 0 else 'Snow' if (i + j) % 3 else 'SnowMid'
                for cam in (b.k, b.x):
                    if i == 0: cam.tri(*q[:3], cor)
                    else: cam.quad(*q, cor)
        b.k.pol([(x, -1.4, z) for x, _, z in [ponto(7, j) for j in range(n)]][::-1], 'IceDark')
        rng = random.Random(6)
        for i in range(30):
            s = -1 if i % 2 else 1
            z = -17 + i * 1.12
            if s > 0 and -7 < z < -1 or s < 0 and 0 < z < 6: continue
            x = s * (4.6 + rng.uniform(0, 1.3) - 2.2 * suave(9, 18, -z))
            r, h = rng.uniform(0.6, 1.3), rng.uniform(0.8, 2.3)
            with b.frame(x, 0.2, z, rng.uniform(0, 90), rng.uniform(-18, 18), -s * rng.uniform(8, 30)):
                base = [(math.cos(math.tau * k / 5) * r, math.sin(math.tau * k / 5) * r * 0.7) for k in range(5)]
                b.k.rings([[(u * f, y, v * f) for u, v in base][::-1] for f, y in ((1, -0.7), (1, h * 0.7), (0.72, h))], lambda a, c: 'GlacierIce' if a == 0 else 'Snow', (True, True))
                b.casco([(u, y, v) for u, v in base for y in (-0.7, h * 0.85)])
        for x0, x1, z, g in ((4.5, 9.6, -4.2, 90), (-9.0, -4.5, 3.0, -90)):
            with b.frame(4.25 if g > 0 else -4.25, 0, z, g):
                q = [(-1.6, 0.3, 4.2), (1.6, 0.3, 4.2), (1.5, 0.74, -0.9), (-1.5, 0.74, -0.9)]
                b.k.quad(*q, 'Snow')
                for k in range(4): b.k.quad(q[k], (q[k][0], -0.4, q[k][2]), (q[(k + 1) % 4][0], -0.4, q[(k + 1) % 4][2]), q[(k + 1) % 4], 'SnowMid')
                b.casco([(x, y, k) for x, y, k in q] + [(x, -0.4, k) for x, y, k in q])
    o.depois += [navio, gelo]
    porao.encosta('tu_barril', 'l', 2.2)
    porao.encosta('tu_barril', 'l', 3.2)
    porao.encosta('tu_barril', 'l', 5.6)
    porao.poe('pf_gelo_invade', -1.9, 6.2, 180, livre='gelo que entrou pelo rombo, encostado no canto')
    porao.caixa_saque('tesouro', 'l', 0.4)
    porao.saque(1.6, -7, 'Hunting')
    porao.saque(0.4, 4.8, 'Outdoor')
    for z in (-6, 0, 5): porao.teto('lanterna_teto', 0.9, z)
    caldeira.caixa_saque('ferramentas', 'l', 11.4)
    caldeira.encosta('tu_barril', 'n', 1.2)
    caldeira.saque(0.5, 9.4, 'Gold')
    caldeira.teto('lanterna_teto', 0, 10.8)
    cab.encosta('cama_solteiro_cidade', 'n', 1.4)
    m = cab.poe('mesa_cartas', -1.3, 10.6, 90)
    o.sobre(m, 'livro_aberto', 0.2, 0)
    cab.caixa_saque('tesouro_final', 'l', 8.6)
    cab.teto('lanterna_teto', 0, 10.0)
    cab.saque(-1.8, 12.6, 'Gold')
    conves.poe('gd_harpao', 0, -11.0, 180)
    conves.saque(2.6, -8, 'Hunting')
    conves.posto(1.8, -6.0, 180, 'bicho', 10)
    porao.posto(0.8, 3.0, 180, 'bicho', 8)
    for x, z, g in ((11, -6, 90), (-12, 5, -90), (9, 14, 30)): o.posto(x, z, g, 'bicho', 16)
    o.poe('pesca_gelo', 14, -12, 30)
    o.ponto(None, 'saque', 'Outdoor', 13.2, gelo_y(13.2, -9.4) + 0.02, -9.4, 0)
    desce_agua(o, 22.1, 19.9, 48, 0.5, w=2.0, lado='WoodDark')
    o.ponto(None, 'veiculo', 'barco', 31, 0, 12, 20)
    olhares(o, ('chegada', (27, 5, -26), (0, 6, 0), 24), ('rombo', (13, 2.4, -6), (2, 2, -3.6), 20), ('proa', (-12, 2.6, -25), (0, 5, -8), 22), ('conves_', (-3, 6.2, -11), (1, 5.4, 6), 18))
    o.termina()


if __name__ == '__main__': baleeiro_gelo()
