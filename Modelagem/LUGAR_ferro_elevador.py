from LUGAR_mer_kit import *
from OFICINA_natureza import forra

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
    gal = c.sala('galeria', -15.0, -8.4, 7.2, 11.4, 3.8, 3.4, piso='concreto', parede='rocha_lisa', teto='CavernRock', cobre=0.5)
    for e in (-1, 1): c.solido(e * cab - 2.0, e * cab + 2.0, 2.29, 2.57, -0.5, 0.0, 'MetalPlateDark')
    c.parapeito(deck, 1.1, 0.2, cor='MetalPlateDark', abre=[('s', e * cab, passagem) for e in (-1, 1)])
    c.parapeito(pat, 1.1, 0.2, cor='MetalPlateDark')
    c.escada('plataforma', 'patamar', 2.5, 10.3, 'o', 1.7, material='concreto', guarda='ferro')
    c.abre('patamar', 'galeria', 'o', 9.3, 2.6, 2.8, 'vao')
    gal.luz(-9.4, 2.7, 9.3, 'JumpOrange', 8, 1.6)
    o.ponto(gal, 'volta', '', -12.2, 3.8, 9.3, 0, 1.0, 3.2, 4.2)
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

    def ferragem():
        b = bloco('ferragem')
        z = prof / 2
        lado = cab + vaoCab / 2
        trelica(b, -lado, lado, -z, z, 0, 12.0, 4.0, 0.14, 0.06, faces='tde')
        for x, q in ((-7.75, 2.85), (7.75, 2.85), (7.75, 11.15), (0.0, 11.15)):
            tubo(b, (x, 0, q), (x, 12.0, q), 0.1)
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
        placa_mer(b, 'COTA -400', -7.86, 7.0, 9.3, 90, 2.4, 0.6, 'JumpOrange', 'ClothBlack')
        forra(b, -15.0, -8.4, 7.2, 11.4, 3.8, 7.2, (('l', 7.2, 11.4, 9),), 41, 0.3, porte=0.62)
        rng = random.Random(5)
        cores = ('CavernRock', 'CavernRockDark', 'SlateDark')
        for i in range(30): b.k.blob((rng.uniform(-10, 10), rng.uniform(12.2, 14.2), rng.uniform(-5, 12)), (rng.uniform(2.2, 3.6), rng.uniform(1.4, 2.4), rng.uniform(2.2, 3.6)), rng.choice(cores), 1, 0.2, i + 40)
        for i in range(26): b.k.blob((rng.uniform(-15.5, -10.6), rng.uniform(9.6, 13.0), rng.uniform(6.6, 12)), (rng.uniform(1.6, 2.4), rng.uniform(1.3, 1.8), rng.uniform(1.6, 2.4)), rng.choice(cores), 1, 0.2, i + 90)
        for i in range(9):
            for q, s in ((5.4, 1), (13.2, 1)): b.k.blob((-15.2 + i * 0.75, 5.2 + (i * 5) % 3 * 0.8 + (q > 9) * 0.4, q + rng.uniform(-0.1, 0.1)), (1.2, 1.7, 1.15), cores[i % 3], 1, 0.2, i + round(q))
        for i in range(8): b.k.blob((-16.8, 4.2 + (i % 3) * 1.6, 6.6 + i * 0.75), (1.2, 1.5, 1.3), cores[i % 3], 1, 0.2, i + 7)
        for i in range(12): b.k.blob((-14.4 + (i % 4) * 1.7, 1.9 - (i % 3) * 0.3, 7.6 + i // 4 * 1.7), (1.5, 1.2, 1.3), cores[(i + 1) % 3], 1, 0.2, i + 31)
    o.depois.append(ferragem)
    o.vistas += [('chegada', (2.75, 1.7, 1.2), (-4, 3.2, 10), 16), ('fora', (13, 6, 19), (-3, 4, 6), 20), ('boca', (-3.8, 5.5, 9.3), (-14, 5.0, 9.3), 16), ('vao', (3.2, 1.7, 9.0), (-1, 1.2, 0), 16)]
    o.termina()


if __name__ == '__main__':
    if 'pecas' in args():
        for f in (lance, cabine, cancela): f()
    else: topo()
