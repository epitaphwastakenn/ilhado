from LUGAR_mer_kit import *
from OFICINA_rocha import *
from OFICINA_natureza import goteiras

cab, vaoCab, prof = 2.75, 4.7, 4.9
passagem = 2.4


def lance():
    comeca()
    b = bloco('lance')
    alto = 32.0
    for x0, x1 in ((-cab - vaoCab / 2, -cab + vaoCab / 2), (cab - vaoCab / 2, cab + vaoCab / 2)): trelica(b, x0, x1, -prof / 2, prof / 2, 0, alto, 4.0, 0.14, 0.06, faces='td' if x0 > 0 else 'te')
    for x in (-cab - vaoCab / 2, -cab + vaoCab / 2, cab - vaoCab / 2, cab + vaoCab / 2):
        for z in (-0.5, 0.5): b.d.tijolo(x - 0.05, 0, z - 0.05, x + 0.05, alto, z + 0.05, 'MetalLight', sem='bc')
    for i in range(4):
        viga_i(b, (-cab - vaoCab / 2, 7.9 + i * 8, prof / 2), (cab + vaoCab / 2, 7.9 + i * 8, prof / 2), 0.18, 0.26)
        for s in (-1, 1): b.g.blob((s * (cab + vaoCab / 2 + 0.16), 4.0 + i * 8, prof / 2 + 0.05), 0.13, 'JumpOrange', 0)
    for s in (-1, 1): luz(b, s * (cab + vaoCab / 2 + 0.8), 20.0, prof / 2 + 0.8, 'JumpOrange', 11, 1.3)
    for x in (-cab - vaoCab / 2, cab + vaoCab / 2, -0.4, 0.4):
        for z in (-prof / 2, prof / 2): b.solido(x - 0.15, 0, z - 0.15, x + 0.15, alto, z + 0.15)
    fecha('ferro_lance')


def cabine():
    comeca()
    b = bloco('cabine')
    w, d = vaoCab / 2 - 0.22, prof / 2 - 0.22
    b.k.tijolo(-w, -0.3, -d, w, 0.0, d, 'SteelGrayDark', topo='MetalPlate')
    for q in ((-w, -0.3, -d, w, 0.0, d), (-w, 3.0, -d, w, 3.18, d), (-w, 0.0, -d, -w + 0.1, 1.15, d), (w - 0.1, 0.0, -d, w, 1.15, d), (-w, 0.0, -d, w, 1.15, -d + 0.1)): b.solido(*q)
    faixa_perigo(b, -passagem / 2, passagem / 2, d - 0.3, d - 0.02, 0.012, 0.4)
    for sx in (-1, 1):
        for sz in (-1, 1): b.k.tijolo(sx * (w - 0.08) - 0.08, 0.0, sz * (d - 0.08) - 0.08, sx * (w - 0.08) + 0.08, 3.0, sz * (d - 0.08) + 0.08, 'JumpOrange', sem='bc')
        x0, x1 = sorted((sx * w - sx * 0.03, sx * w - sx * 0.09))
        b.k.tijolo(x0, 0.0, -d + 0.16, x1, 0.95, d - 0.16, 'MetalPlateDark', sem='b')
        b.k.tijolo(x0 - 0.02, 1.05, -d + 0.16, x1 + 0.02, 1.15, d - 0.16, 'Hazard')
        for v in (-1.0, 0.0, 1.0): b.d.tijolo(x0 - 0.012, 0.0, v - 0.05, x1 + 0.012, 1.05, v + 0.05, 'SteelGrayDark', sem='bc')
    b.k.tijolo(-w + 0.16, 0.0, -d + 0.03, w - 0.16, 0.95, -d + 0.09, 'MetalPlateDark', sem='b')
    b.k.tijolo(-w + 0.16, 1.05, -d + 0.01, w - 0.16, 1.15, -d + 0.11, 'Hazard')
    for u in (-1.2, 0.0, 1.2): b.d.tijolo(u - 0.05, 0.0, -d + 0.018, u + 0.05, 1.05, -d + 0.102, 'SteelGrayDark', sem='bc')
    b.k.tijolo(-w, 3.0, -d, w, 3.18, d, 'SteelGrayDark')
    for s in (-1, 1):
        b.d.tijolo(s * 1.1 - 0.35, 2.94, -0.12, s * 1.1 + 0.35, 3.0, 0.12, 'LabWhite', sem='c')
        b.g.tijolo(s * 1.1 - 0.3, 2.915, -0.08, s * 1.1 + 0.3, 2.94, 0.08, 'Flash', sem='c')
        b.d.tube((s * 0.4, 3.18, 0), (s * 0.4, 3.55, 0), 0.18, None, 8, 'MetalDark')
    b.d.tijolo(w - 0.34, 1.15, 0.5, w - 0.12, 1.75, 0.9, 'JumpOrange')
    b.g.tijolo(w - 0.355, 1.5, 0.6, w - 0.34, 1.62, 0.72, 'LightBladeGreen', sem='d')
    b.g.tijolo(w - 0.355, 1.28, 0.6, w - 0.34, 1.4, 0.72, 'LightBladeRed', sem='d')
    luz(b, 0, 2.6, 0, 'Flash', 9, 1.8)
    fecha('ferro_cabine')


def cancela():
    comeca()
    b = bloco('cancela')
    w, z = passagem / 2 - 0.02, 2.5
    b.k.tijolo(-w, 0.06, z - 0.03, w, 0.16, z + 0.03, 'SteelGrayDark')
    b.k.tijolo(-w, 1.05, z - 0.035, w, 1.17, z + 0.035, 'Hazard')
    for i in range(9):
        u = -w + 0.04 + (2 * w - 0.08) * i / 8
        b.k.tijolo(u - 0.025, 0.16, z - 0.02, u + 0.025, 1.05, z + 0.02, 'SteelGrayLight', sem='bc')
    b.d.tijolo(-0.42, 0.5, z - 0.034, 0.42, 0.84, z + 0.034, 'HullRed')
    escrita(b, 'POÇO', 0, 0.67, z + 0.036, 0, 0.2, 'EyeWhite', 'd')
    b.solido(-w, 0.02, z - 0.05, w, 1.2, z + 0.05)
    fecha('ferro_cancela')


def topo():
    o = Obra('ferro_topo')
    c = o.corpo('topo', alto=True, fora='rocha_lisa', te=0.5)
    deck = c.sala('plataforma', -8, 8, 2.57, 11.4, 0.0, ceu=True, piso='concreto')
    pat = c.sala('patamar', -7.9, -3.2, 7.2, 11.4, 3.8, ceu=True, piso='concreto')
    gal = c.sala('galeria', -19.0, -8.4, 7.2, 11.4, 3.8, 3.6, piso='batido', parede='rocha_lisa', teto='CavernRockDark', cobre=0.5)
    cha = c.sala('chamine', -24.2, -19.6, 7.0, 11.6, 3.8, 9.4, piso='batido', parede='rocha_lisa', teto='CavernRockDark', cobre=0.5)
    for e in (-1, 1): c.solido(e * cab - 2.0, e * cab + 2.0, 2.29, 2.57, -0.5, 0.0, 'MetalPlateDark')
    c.parapeito(deck, 1.1, 0.2, cor='MetalPlateDark', abre=[('s', e * cab, passagem) for e in (-1, 1)])
    c.parapeito(pat, 1.1, 0.2, cor='MetalPlateDark')
    c.escada('plataforma', 'patamar', 2.5, 10.3, 'o', 1.7, material='concreto', guarda='ferro')
    c.abre('patamar', 'galeria', 'o', 9.3, 3.7, 3.3, 'vao')
    c.abre('galeria', 'chamine', 'o', 9.3, 3.4, 3.1, 'vao')
    o.ponto(gal, 'volta', '', -17.7, 3.8, 9.3, 0, 1.5, 3.4, 4.4)
    cha.luz(-21.9, 6.8, 9.3, 'LumeWhite', 9, 3.0)
    escada_mao, corda = (-22.6, 7.55), (-21.4, 9.0)
    letra = [(-16.95, -14.4, 4.5, 6.3, z - 0.3, z + 0.3) for z in (7.2, 11.4)]
    escava(o, gal, (1.9, 1.5), 0.5, 0.2, 0.14, 0.6, frio, livres=letra, brita_=0.8, baixo=0.24)
    escava(o, cha, (2.0, 1.6), 1.3, 0.3, 0.2, 0.7, frio, brita_=0.9)
    mesa = deck.poe('mesa_escritorio', 5.6, 10.5, 180)
    senta(deck, mesa)
    o.sobre(mesa, 'luz_mesa_portatil', -0.5, 0.05)
    o.sobre(mesa, 'folhas_soltas', 0.1, 0.0)
    o.sobre(mesa, 'garrafa_termica', 0.55, 0.05)
    deck.poe('torre_luz', -6.6, 4.4, 60)
    deck.poe('caixas_militares', 7.3, 4.8, -90)
    deck.poe('broca_reserva', 6.9, 6.8, 0)
    deck.poe('cilindros_gas', -5.0, 10.9, 180)
    deck.poe('tambores_pallet', -6.9, 8.6, 0)
    o.caixa(deck, 'militar', 7.2, 8.9, -90)
    deck.saque(3.2, 7.4, 'Military', 0.9)
    deck.saque(-2.0, 6.0, 'Military', 0.9)
    o.ponto(None, 'vista', '', 0, 1.7, 8.0, 0)
    for i in range(5): gal.poe('trilho_mer', -9.4 - i * 2, 9.3, 90, livre=True)
    lastro(o, gal, -8.5, -18.9, 9.3, 9.3, 1.9)
    for nome, x, z, yaw in (('caixa_ferramentas', -11.1, 10.7, 160), ('radio_mochila', -13.4, 7.95, 30), ('lampiao', -13.9, 10.75, 0), ('garrafa_termica', -13.0, 10.85, 0)): gal.poe(nome, x, z, yaw, 0.02, livre=True)

    def ferragem():
        b = bloco('ferragem')
        z = prof / 2
        lado = cab + vaoCab / 2
        cima = 27.0
        trelica(b, -lado, lado, -z, z, 0, cima, 4.0, 0.14, 0.06, faces='tde')
        for x, q in ((-7.75, 2.85), (7.75, 2.85), (7.75, 11.15), (0.0, 11.15)):
            tubo(b, (x, 0, q), (x, cima, q), 0.1)
            b.solido(x - 0.08, 0, q - 0.08, x + 0.08, 12, q + 0.08)
        for x in (-6.8, 0.0, 6.8): viga_i(b, (x, -0.66, 2.7), (x, -0.66, 11.2), 0.22, 0.32)
        for e in (-1, 1):
            for q in (-1, 1): b.k.tijolo(e * cab + q * 1.3 - 0.07, 0.0, 2.44, e * cab + q * 1.3 + 0.07, 3.75, 2.56, 'JumpOrange', sem='b')
            b.k.tijolo(e * cab - 1.37, 3.75, 2.42, e * cab + 1.37, 3.93, 2.58, 'JumpOrange')
            for q in (-1, 1): b.solido(e * cab + q * 1.3 - 0.07, 0, 2.44, e * cab + q * 1.3 + 0.07, 3.75, 2.56)
            faixa_perigo(b, e * cab - 1.2, e * cab + 1.2, 2.8, 3.15, 0.055, 0.4)
            b.d.tube((e * cab, 7.2, -0.7), (e * cab, 7.2, 0.7), 0.6, None, 14, 'JumpOrange')
            viga_i(b, (e * cab - 2.3, 6.4, 0), (e * cab + 2.3, 6.4, 0), 0.3, 0.4)
            for q in (-2.2, 2.2): viga_i(b, (e * cab + q, 6.1, -z), (e * cab + q, 6.1, z), 0.2, 0.24)
        for q in (7.6, 11.0): viga(b.k, (-3.6, 3.2, q), (-8.6, 1.9, q), 0.2, 0.24, 'SteelGrayDark')

    def rochedo():
        b = bloco('rochedo')
        macico(b, (-25.6, -7.87, 1.7, 31.0, 5.4, 13.2), [(0, (7.45, 11.15), (3.8, 7.1), -7.87)], 23, fundo=1.5, bruto=0.9, passo=1.45, abre=0.16, aba=0.05, sombra=(6.0, 13.0))
        for x0, x1, z0, z1, y0, y1 in ((-7.9, -7.35, 5.2, 7.0, 2.5, 8), (-7.9, -7.35, 11.6, 13.4, 2.5, 8)): b.solido(x0, y0, z0, x1, y1, z1)
        for i, (x, y, q, h) in enumerate(((-9.6, 2.4, 6.6, 1.6), (-12.4, 1.9, 9.0, 2.6), (-15.6, 1.8, 7.8, 2.0), (-18.8, 1.9, 10.4, 3.0), (-22.0, 2.0, 8.6, 2.2), (-11.0, 2.2, 11.6, 1.4))): goteiras(b, x, y + 0.4, q, 1.3, 4, h, i + 70)

    def tunel():
        b = bloco(gal.bloco)
        for i, x in enumerate((-9.7, -11.9, -14.2, -17.0)): quadro(b, (x, 11.4), (x, 7.2), 3.8, 3.6, 0.27, 0.27, i % 2 == 0, i + 3)
        for i, (x0, x1) in enumerate(((-11.9, -9.7), (-14.2, -11.9))):
            for j in range(7):
                q = 7.75 + j * 0.52
                if (i * 5 + j * 3) % 7 != 2: viga(b.d, (x0 - 0.15, 7.13 + (j % 2) * 0.02, q), (x1 + 0.15, 7.14 + (j % 3) * 0.02, q + 0.05), 0.4, 0.05, ('PlankDark', 'WoodDark', 'PlankDark')[j % 3])
        for q, yaw in ((7.2, 0), (11.4, 180)):
            s = 1 if yaw == 0 else -1
            with b.frame(-15.7, 0, q + s * 0.045, yaw):
                escrita(b, 'COTA -400', 0, 5.72, 0.0, 0, 0.28, 'JumpOrange', 'd')
                b.d.tijolo(-0.98, 5.28, -0.01, 0.98, 5.36, 0.006, 'JumpOrange', sem='t')
                for u, h in ((-0.7, 0.34), (-0.1, 0.2), (0.52, 0.46), (0.8, 0.16)): b.d.tijolo(u - 0.014, 5.28 - h, -0.01, u + 0.014, 5.28, 0.005, 'JumpOrange', sem='t')
        fio(b, [(-8.7, 6.75, 10.55), (-9.7, 6.62, 10.55), (-11.9, 6.62, 10.55), (-14.2, 6.62, 10.55), (-17.0, 6.62, 10.55)], 0.16)
        fio(b, [(-8.7, 6.72, 10.8), (-9.7, 6.6, 10.8), (-11.9, 6.6, 10.8), (-14.2, 6.6, 10.8), (-17.0, 6.6, 10.8)], 0.24, 0.03)
        for x, cor, alcance, forca, pisca in ((-10.8, 'TorchGlow', 7, 1.9, 0.0), (-13.1, 'Flash', 7, 1.7, 0.0), (-15.6, 'LumeCyan', 7.5, 2.0, 0.25), (-18.1, 'LumeViolet', 7, 2.4, 0.5)):
            b.d.tube((x, 6.45, 10.55), (x, 6.3, 10.55), 0.05, 0.09, 8, 'MetalDark')
            b.g.blob((x, 6.22, 10.55), (0.085, 0.12, 0.085), cor, 0)
            luz(b, x, 6.0, 10.2, cor, alcance, forca, pisca, 1.1)
        for x, y, z, yaw, roll in ((-12.9, 3.9, 10.95, 20, 62), (-12.6, 3.9, 10.9, -10, 70)):
            with b.frame(x, y, z, yaw, -12, 0):
                b.d.tube((0, 0, 0), (0, 0.95, 0.12), 0.026, None, 6, 'WoodLight')
                b.d.path([(-0.34, 0.8, 0.1), (-0.14, 0.93, 0.115), (0.14, 0.93, 0.115), (0.34, 0.8, 0.1)], [0.012, 0.035, 0.035, 0.012], 4, 'MetalLight')
        with b.frame(-14.9, 3.86, 10.6, 70, 90): b.d.tube((0, 0, 0), (0, 0.9, 0), 0.026, None, 6, 'WoodLight') or b.d.box((0, 0.98, 0), (0.24, 0.3, 0.03), 'SteelGrayDark')
        p = bloco(cha.bloco)
        x, q = escada_mao
        for e in (-0.24, 0.24): p.d.tube((x + e, 3.8, q + 0.35), (x + e, 13.0, q), 0.035, None, 6, 'Rust')
        for i in range(26): p.d.tube((x - 0.24, 4.1 + i * 0.34, q + 0.34 - i * 0.0128), (x + 0.24, 4.1 + i * 0.34, q + 0.34 - i * 0.0128), 0.02, None, 5, 'Rust')
        p.d.tube((corda[0], 5.0, corda[1]), (corda[0], 13.2, corda[1]), 0.022, None, 6, 'Rope')
        p.d.tube((corda[0], 4.86, corda[1]), (corda[0], 5.02, corda[1]), 0.05, 0.05, 6, 'Rope')
        for nome, x, y, z, yaw, e in (('cristal_m_ciano', -23.4, 3.7, 10.8, 200, 0.7), ('cristal_p_violeta', -20.4, 3.75, 11.0, 40, 0.9), ('cristal_p_ciano', -18.5, 3.75, 7.7, 90, 0.7), ('cristal_p_violeta', -18.4, 3.75, 10.95, 300, 0.75)): flora(p, nome, x, y, z, yaw, e, luzes=0, solido=x < -19)
        luz(p, -21.9, 6.2, 9.3, 'LumeCyan', 9, 2.6, 0.2, 0.7)
    veio(o, gal, 'n', -16.0, -18.8, 0.7, 2.5, 'LumeViolet', 9, 3, 0.3, 0)
    veio(o, gal, 's', -17.0, -18.9, 2.3, 0.8, 'LumeCyan', 8, 5, 0.3, 0)
    veio(o, cha, 'o', 8.0, 10.6, 1.0, 5.6, 'LumeCyan', 16, 8, 0.4, 0)
    veio(o, cha, 'n', -23.4, -20.4, 6.4, 2.0, 'LumeViolet', 14, 9, 0.4, 0)
    o.depois += [ferragem, rochedo, tunel]
    o.vistas += [('chegada', (2.75, 1.7, 1.2), (-4, 3.2, 10), 16), ('fora', (13, 6, 19), (-6, 5, 7), 20), ('longe', (10, -22, 26), (-12, 9, 8), 24), ('boca', (-3.6, 5.5, 9.6), (-14, 5.0, 9.3), 16), ('boca_baixo', (1.5, 1.7, 5.0), (-9, 5.6, 9.2), 18), ('tunel', (-9.6, 5.45, 9.6), (-19, 5.1, 9.3), 16), ('marca', (-13.4, 5.45, 10.2), (-17.2, 5.2, 8.4), 16), ('volta_vista', (-17.4, 5.45, 9.3), (-8, 5.2, 9.3), 16), ('chamine', (-20.2, 5.45, 9.3), (-23.4, 9.5, 9.3), 15), ('vao', (3.2, 1.7, 9.0), (-1, 1.2, 0), 16)]
    o.termina()


if __name__ == '__main__':
    if 'pecas' in args():
        for f in (lance, cabine, cancela): f()
    else: topo()
