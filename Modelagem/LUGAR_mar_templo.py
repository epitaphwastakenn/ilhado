from LUGAR_mar_kit import *


def templo_raso():
    o = Obra('templo_raso', 'MAR/', 'Templo da Maré')
    tona(o, 0.0, 32, 6)
    o.alcance = 38
    areia_ = dict(base='Sandstone', tons=('Sandstone', 'SandstoneDark', 'DesertSandDark'), raros=('MossRock', 'DesertSandDark'), topo='Sandstone', moldura='SandstoneDark', vao='SandstoneDark')
    estilos['ruina_mar'], estilos['ruina_mar_dentro'] = dict(estilos['castelo'], **areia_), dict(estilos['sala'], **areia_)
    cor = dict(fora='ruina_mar', te=0.7)
    c = o.corpo('templo', 0, 0, 0, **cor)
    pedra_ = dict(piso='laje', parede='ruina_mar_dentro', teto='SandstoneDark')
    patio = c.sala('patio', -10, 10, -4, 16, -0.6, ceu=True, piso='laje', laje=0.7, fundo=6)
    c.sala('terraco', -10, 10, -9.0, -4.0, 1.0, ceu=True, piso='laje', laje=0.6, fundo=8)
    san = c.sala('santuario', -6, 6, -19.5, -9.7, 1.0, 5.2, laje=0.7, fundo=1, **pedra_)
    cri = c.sala('cripta', -6, 6, -19.5, -9.7, -4.6, 4.9, laje=0.8, **pedra_)
    c.sala('soleira', -3.2, 3.2, -24, -20.2, -4.6, ceu=True, piso='laje', laje=0.6, fundo=3)
    cri.luz(0, 3.9, -14.6, 'LumeTeal', 11, 2.4)
    c.sala('telhado', -6.7, 6.7, -20.2, -9.0, 6.9, ceu=True, piso='laje', laje=0.7)
    c.parapeito(c.salas['telhado'], 0.7, 0.6)
    c.abre('santuario', 'terraco', 'n', 0, 4.2, 4.2, 'arco')
    c.abre('cripta', 'fora', 's', 0, 3.0, 2.8, 'vao')
    for l in 'lo':
        c.janela('santuario', l, -14.6, 1.6, 2.2, 1.6, 'vazia')
    c.escada('patio', 'terraco', 0, -1.7, 's', 6.0, material='pedra', guarda=None)
    c.vazio(-4.9, -2.1, -18.6, -15.8, 0.2, 1.1, c.salas['cripta'])
    bolsa_de_ar(o, 'cripta', -5.9, 5.9, -19.4, -9.8, -1.5, 0.3, c)

    def ruina():
        b, rng = bloco('ruina'), random.Random(4)

        def coluna(x, y, z, h, inteira=True):
            anel = lambda r, v: [(x + math.sin(math.tau * j / 12) * r * (1 if j % 2 else 0.94), v, z + math.cos(math.tau * j / 12) * r * (1 if j % 2 else 0.94)) for j in range(12)]
            linhas = [(0.72, y - 0.3), (0.72, y + 0.25), (0.56, y + 0.36), (0.5, y + h * 0.5), (0.46, y + h - 0.4)]
            linhas += [(0.5, y + h - 0.35), (0.78, y + h - 0.05), (0.78, y + h)] if inteira else [(0.34, y + h - 0.1), (0.12, y + h + 0.12)]
            b.k.rings([anel(r, v) for r, v in linhas], lambda i, j: 'MossRock' if linhas[i][1] < -0.2 and linhas[i + 1][1] < 1 and j % 3 == 0 else 'Sandstone' if (i + j) % 4 else 'SandstoneDark', (True, True))
            b.solido(x - 0.5, y - 0.3, z - 0.5, x + 0.5, y + h, z + 0.5)
        for s in (-1, 1):
            for i, z in enumerate((-2.0, 2.2, 6.4, 10.6, 14.8)):
                inteira = (i, s) in ((0, 1), (1, 1), (2, 1), (0, -1), (1, -1), (4, -1))
                coluna(s * 8.6, -1.1, z, 6.2 if inteira else 1.4 + 0.9 * (i % 3), inteira)
        for s, z0, z1 in ((1, -2.0, 6.4), (-1, -2.0, 2.2)):
            b.k.tijolo(s * 8.6 - 0.62, 5.1, z0 - 0.7, s * 8.6 + 0.62, 5.8, z1 + 0.7, 'Sandstone')
            b.k.tijolo(s * 8.6 - 0.8, 5.8, z0 - 0.9, s * 8.6 + 0.8, 6.1, z1 + 0.9, 'SandstoneDark')
            b.solido(s * 8.6 - 0.7, 5.1, z0 - 0.8, s * 8.6 + 0.7, 6.1, z1 + 0.8)
        for x, z, g, t in ((-3.6, 8.5, 64, 4.4), (4.6, 12.4, 20, 3.2)):
            with b.frame(x, -0.14, z, g):
                anel = lambda r, v: [(math.cos(math.tau * j / 12) * r, math.sin(math.tau * j / 12) * r, v) for j in range(12)]
                b.k.rings([anel(r, v) for r, v in ((0.44, 0), (0.48, 0.1), (0.52, t * 0.5), (0.5, t - 0.1), (0.42, t))], lambda i, j: 'MossRock' if j % 4 == 0 else 'Sandstone', (True, True))
                b.solido(-0.42, -0.42, 0, 0.42, 0.42, t)
        for s in (-1, 1):
            x = s * 4.0
            e = bloco('guardiao_%d' % s)
            with e.frame(x, 1.0, -6.0, 0):
                e.k.tijolo(-1.0, -0.1, -1.5, 1.0, 0.7, 1.5, 'SandstoneDark')
                e.solido(-1.0, 0, -1.5, 1.0, 0.7, 1.5)
                varre(e, [(0, 1.35, -1.25), (0, 1.5, -0.6), (0, 1.55, 0.3), (0, 1.75, 0.8)], [0.5, 0.64, 0.6, 0.45], 'Sandstone', 12, solido=True)
                for q in (-0.38, 0.38):
                    varre(e, [(q, 1.1, 0.5), (q, 0.9, 1.0), (q, 0.84, 1.4)], [0.24, 0.2, 0.2], 'Sandstone', 8)
                    varre(e, [(q * 1.3, 1.25, -0.9), (q * 1.45, 0.95, -0.5), (q * 1.3, 0.84, 0.0)], [0.34, 0.3, 0.2], 'Sandstone', 8)
                varre(e, [(0, 1.7, 0.7), (0, 2.3, 0.85), (0, 2.75, 0.95), (0, 3.05, 0.9)], [0.46, 0.5, 0.42, 0.2], 'Sandstone', 12)
                varre(e, [(0, 2.5, 1.2), (0, 2.42, 1.55)], [0.24, 0.14], 'SandstoneDark', 8)
                for q in (-0.24, 0.24):
                    varre(e, [(q, 2.95, 0.8), (q * 1.25, 3.4, 0.76)], [0.14, 0.03], 'SandstoneDark', 7)
                    e.g.blob((q * 0.75, 2.66, 1.32), 0.07, 'LumeTeal', 1)
        p = bloco('altar')
        p.k.tijolo(-1.5, 0.9, -18.4, 1.5, 1.35, -16.2, 'SandstoneDark')
        p.k.tijolo(-1.2, 1.35, -18.1, 1.2, 1.9, -16.5, 'Sandstone')
        p.solido(-1.5, 0.9, -18.4, 1.5, 1.35, -16.2)
        p.solido(-1.2, 1.35, -18.1, 1.2, 1.9, -16.5)
        p.k.rings([[(math.sin(math.tau * j / 14) * r, h, -17.3 + math.cos(math.tau * j / 14) * r) for j in range(14)] for r, h in ((0.3, 1.9), (0.16, 2.1), (0.5, 2.4), (0.54, 2.5), (0.42, 2.46), (0.1, 2.28))], 'AgedGold', (True, True))
        p.g.blob((0, 2.52, -17.3), 0.2, 'LumeTeal', 2)
        for i, (x, z, rx, rz, h) in enumerate(((13, 6, 4, 8, 6.4), (-13.5, -2, 4, 9, 6.8), (3, 21, 10, 4, 4.4), (-9, -22, 6, 5, 5.5))):
            with bloco('areia').frame(0, -6, 0) as a: duna(a, x, z, rx, rz, h, i + 2)
    o.depois.append(ruina)
    cri.caixa_saque('tesouro_final', 'l', -14.6)
    cri.encosta('sarcofago', 'o', -12.2)
    cri.saque(3.5, -17.8, 'Gold')
    cri.saque(-1.0, -12, 'Gold')
    san.caixa_saque('tesouro', 'l', -17.4)
    san.saque(4.6, -11.2, 'Church')
    san.saque(-4.4, -12, 'Church')
    for x in (-5.2, 5.2): san.encosta('tocha_parede', 'n', x, 2.0)
    for z in (-12.6, -17.2): san.encosta('tocha_parede', 'o', z, 2.0)
    for x, y, z, k in ((0, 4, -17, 'LumeTeal'), (0, -2.6, -14.6, 'LumeTeal'), (4, -0.9, -17, 'TorchGlow'), (0, -3, -22, 'LumeTeal')): o.luzes.append((None, x, y, z, k, 11, 2.4))
    for x, z, g in ((-1.6, -6.5, 0), (1.6, -7.4, 0)): o.posto(x, z, g, 'bicho', 14, y=1.0)
    san.posto(2.6, -13.4, 0, 'bicho', 10)
    c.salas['terraco'].saque(8, -6, 'Outdoor')
    patio.saque(-5.5, 12, 'Outdoor')
    desce_agua(o, 0, 16, 0, -0.6, ate=-2.4, w=5, cor='Sandstone', lado='SandstoneDark', guarda=False)
    o.ponto(None, 'veiculo', 'barco', 0, 0, 24, 180)
    jardim(o, [(12.5, -5.9, -14), (-15, -5.9, 14), (15, -5.9, 18), (-3, -5.9, -25)], 'fundo', 1.2, 2)
    cabo_guia(o, [(0, -0.3, -26), (0.9, -2.4, -20.8), (1.0, -2.2, -14)])
    olhares(o, ('chegada', (20, 4, 30), (0, 2.4, -6), 24), ('mar', (-28, 3, -18), (0, 3, -6), 26), ('patio', (5.5, 1.2, 14), (0, 3, -10), 20), ('cripta', (4.8, -0.8, -10.6), (-2, -2.2, -18), 20))
    o.termina()


if __name__ == '__main__': templo_raso()
