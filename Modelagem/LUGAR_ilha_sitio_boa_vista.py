from LUGAR_ilha_campo_kit import *


def celeiro(o):
    c = o.corpo('celeiro', -21, 6, 90, fora=[(0.7, 'campo_pedra'), (None, 'tabua_vermelha')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    nave = c.sala('nave', -6, 6, -8, 8, 0.2, 6.2, piso='terra_batida', parede='tabua_natural', cobre=0)
    loft = c.sala('palheiro', -6, 6, -8, -0.6, 3.7, 2.7, piso='tabuao', parede='tabua_natural', dentro=True, laje=0.3, cobre=0)
    c.solido(-6, 6, -8, -0.6, 3.4, 3.7, 'WoodDark')
    for x in (-2.9, 0.4, 3.4):
        for z in (-0.9, -4.6): c.solido(x - 0.14, x + 0.14, z - 0.14, z + 0.14, 0.2, 3.4, 'WoodDark')
    c.soco(-6, 6, -8, 8, y1=0.5, sai=0.06)
    c.abre('nave', 'fora', 'n', 0, 4.2, 4.0, 'portao')
    c.porta('nave', 'fora', 's', 2.0, 2.2, 2.7)
    c.porta('nave', 'fora', 'l', 4.6, 1.4, 2.6)
    for z in (-6.2, -2.6):
        for lado in 'lo': c.janela('nave', lado, z, 1.4, 1.2, 1.2)
    c.janela('nave', 'o', 6.7, 1.4, 1.3, 1.2)
    for lado in 'lo': c.janela('palheiro', lado, -4.4, 1.6, 1.2, 0.8)
    c.escada('nave', 'palheiro', -5.1, 4.8, 's', 1.6, material='madeira')
    c.guardas.append(('madeira', [[(-4.2, 3.7, -0.66), (0.6, 3.7, -0.66)]]))
    c.guardas.append(('madeira', [[(3.0, 3.7, -0.66), (5.96, 3.7, -0.66)]]))
    mansarda(c, -6, 6, -8, 8, 6.4, (2.3, 2.9), 4.3, 'zinco', 0.7, furos=(('n', 1.0, 0.7, 2.5), ('s', 0.9, 0.7, 2.3)))

    def enfeites(b):
        for s in (-1, 1):
            for giro_, zz in ((0, 8.42),):
                with b.frame(s * 3.35, 0, zz, giro_):
                    b.k.tijolo(-1.05, 0.25, 0.02, 1.05, 4.1, 0.12, 'TimberRed')
                    for x0, y0, x1, y1 in ((-1.05, 0.25, -0.87, 4.1), (0.87, 0.25, 1.05, 4.1), (-0.87, 0.25, 0.87, 0.43), (-0.87, 3.92, 0.87, 4.1), (-0.87, 2.08, 0.87, 2.26)): b.k.tijolo(x0, y0, 0.12, x1, y1, 0.17, 'PlasterWhite')
                    for a, d in (((-0.87, 0.43), (0.87, 2.08)), ((-0.87, 2.26), (0.87, 3.92))):
                        b.k.viga((a[0], a[1], 0.14), (d[0], d[1], 0.14), 0.05, 0.15, 'PlasterWhite', 0)
                        b.k.viga((a[0], d[1], 0.141), (d[0], a[1], 0.141), 0.05, 0.15, 'PlasterWhite', 0)
                    b.solido(-1.05, 0.2, 0, 1.05, 4.1, 0.16)
        b.k.tijolo(-4.7, 4.28, 8.42, 4.7, 4.42, 8.62, 'SteelGrayDark')
        b.k.tijolo(-0.12, 9.6, 8.42, 0.12, 9.8, 10.2, 'WoodDark')
        b.d.tube((0, 9.6, 9.9), (0, 8.4, 9.9), 0.02, sides=4, color='Rope')
        b.d.torneia([(0.05, 0), (0.12, 0.06), (0.12, 0.16), (0.05, 0.22)], 'HullRed', 10, (0, 9.3, 9.9))
        for z in (-3.4, 3.4):
            with de_telhado(b): b.k.torneia([(0.62, 10.2), (0.62, 11.1)], 'PlasterWhite', 8, (0, 0, z), liso=False)
            b.k.torneia([(0.85, 11.1), (0.05, 11.75)], 'SteelGrayDark', 8, (0, 0, z), liso=False)
            for g in range(4):
                with b.frame(0, 0, z, 22.5 + g * 90):
                    for i in range(3): b.d.tijolo(-0.17, 10.74 + i * 0.12, 0.55, 0.17, 10.8 + i * 0.12, 0.62, 'WoodDark')
        b.k.tube((0, 11.7, 3.4), (0, 12.7, 3.4), 0.025, sides=5, color='MetalDark')
        with b.frame(0, 12.5, 3.4, 40):
            b.k.chapa([(-0.7, -0.03), (0.55, -0.03), (0.55, -0.14), (0.85, 0), (0.55, 0.14), (0.55, 0.03), (-0.7, 0.03)], -0.01, 0.01, 'MetalDark')
            b.k.chapa([(-0.3, 0.05), (0.3, 0.05), (0.42, 0.3), (0.3, 0.42), (0.18, 0.26), (-0.12, 0.26), (-0.42, 0.52)], -0.012, 0.012, 'ClothRed')
    depois(c, enfeites)
    for x in (-1.5, 1.5): arandela(c, x, 4.75, 8.4, 0, 12, 1.5)
    for x, z, g, i in ((-1.0, 3.0, 0, 0),): nave.poe('ic_rolo_feno', 4.9, -0.0 + 1.0, 90, semente=i)
    for i, x in enumerate((-4.4, -1.2, 1.9)):
        nave.poe('ic_cocho', x, -7.4, 0, semente=i % 2) if x < 1 else None
    for i, (x, y_, z) in enumerate(((-5.2, 0, -5.6), (-5.2, 0, -4.9), (-5.2, 0.49, -5.25), (5.2, 0, -2.6))): nave.poe('ic_fardo', x, z, 0, y=y_, semente=i, livre=y_ > 0 and 'fardo empilhado em cima de outro fardo')
    nave.encosta('ic_arreios', 'l', 1.9, y=1.1)
    nave.encosta('ic_ferramentas_roca', 'l', -4.4 + 0.0, y=0.5)
    nave.encosta('bancada_carpinteiro', 'n', 4.3)
    nave.poe('ic_latao', -5.4, 7.3)
    nave.poe('ic_latao', -4.9, 7.5, semente=1)
    lampadas(nave, ((-2.6, 3.4), (2.6, 3.4)), 5.6, alcance=13, forca=2.5)
    nave.luz(-1.2, 2.7, -4.0, 'TorchGlow', 9, 1.8)
    nave.caixa_saque('ferramentas', 's', 4.0)
    nave.saque(1.8, 4.6, 'Garage')
    nave.saque(-3.6, -3.6, 'Farm')
    nave.posto(1.0, 1.4, 0, 'convidado')
    for i, (x, y_, z) in enumerate(((-4.9, 0, -7.4), (-3.7, 0, -7.4), (-2.5, 0, -7.4), (-4.3, 0.49, -7.4), (-3.1, 0.49, -7.4), (-3.7, 0.98, -7.4), (-5.3, 0, -6.8), (4.9, 0, -7.4), (3.7, 0, -7.4), (4.3, 0.49, -7.4))): loft.poe('ic_fardo', x, z, 0, y=y_, semente=i, livre=y_ > 0 and 'fardo empilhado em cima de outro fardo')
    loft.poe('ic_rolo_feno', 4.8, -2.0, 90, semente=1)
    loft.encosta('cama_palha', 's', 0.6)
    loft.poe('lampiao', 1.6, -7.4)
    loft.luz(0.4, 2.2, -4.0, 'TorchGlow', 10, 1.8)
    loft.caixa_saque('vila', 'l', -6.2)
    loft.saque(-1.0, -4.8, 'Farm')
    o.vistas += [('celeiro', (0, 1.8, 14), (-20, 5, 6)), ('palheiro', (-27.4, 5.4, 1.2), (-18, 3.4, 8), 15)]


def silos(o):
    yp = 8.8
    a = o.torre('silo_a', -7.4, -24, fora='silo', te=0.25, n=12)
    a.disco('base', 3.9, 0.2, 3.7, piso='cimento', parede='silo_dentro', teto='MetalPlateDark')
    a.disco('meio', 3.9, 4.4, 3.9, piso='tabuao', parede='silo_dentro', teto='MetalPlateDark')
    a.disco('topo', 3.9, yp, 2.7, piso='tabuao', parede='silo_dentro', teto='MetalPlateDark')
    a.porta('base', 'fora', 0, w=1.2, h=2.5)
    f = a.curva('base', 'meio', 60, 1, 1.4, material='ferro', guarda='ferro')
    f = a.curva('meio', 'topo', (f + 60) % 360, 1, 1.4, material='ferro', guarda='ferro')
    a.abre('topo', 'fora', 90, w=1.2, h=2.4, tipo='vao')
    a.janela_livre('meio', (180, 0), 1.0, 1.2, 1.1, tipo='grade')
    a.janela_livre('topo', (180, 0, 270), 1.1, 1.2, 1.0, tipo='grade')
    d = o.torre('silo_b', 6.6, -24, fora='silo', te=0.25, n=12)
    d.disco('graos', 3.4, yp, 2.7, piso='tabuao', parede='silo_dentro', teto='MetalPlateDark', fundo=yp + 1.0)
    d.abre('graos', 'fora', 270, w=1.2, h=2.4, tipo='vao')
    d.janela('graos', 0, w=1.0, h=1.2, y=1.0, tipo='grade')
    d.janela('graos', 180, w=1.0, h=1.2, y=1.0, tipo='grade')
    for torre_, r in ((a, 4.15), (d, 3.65)): depois(torre_, lambda b, r=r: cone(b, 0, yp + 3.2, 0, r, 1.8, 12, 'zinco', 0.25, 0.12, 3, False))
    p = o.corpo('passarela', 0, -24, 0, fora='concreto', te=0.3, alto=True, moderno=True)
    p.sala('ponte', -3.4, 3.1, -0.85, 0.85, yp, ceu=True, piso='grade', laje=0.16)
    for s in (-1, 1): p.guardas.append(('ferro', [[(-3.36, yp, s * 0.8), (3.06, yp, s * 0.8)]]))

    def trelica(b):
        for s in (-1, 1):
            b.k.tijolo(-3.5, yp - 0.34, s * 0.78 - 0.07, 3.2, yp - 0.16, s * 0.78 + 0.07, 'MechaYellow')
            b.k.tijolo(-3.5, yp - 1.2, s * 0.78 - 0.05, 3.2, yp - 1.1, s * 0.78 + 0.05, 'MechaYellow')
            for i in range(7):
                x = -3.4 + i * 1.08
                b.d.tube((x, yp - 1.12, s * 0.78), (x, yp - 0.3, s * 0.78), 0.035, sides=4, color='MechaYellow')
                if i < 6: b.d.tube((x, yp - (1.12 if i % 2 else 0.3), s * 0.78), (x + 1.08, yp - (0.3 if i % 2 else 1.12), s * 0.78), 0.03, sides=4, color='MechaYellow')
    depois(p, trelica)

    def aneis(b):
        for torre_, r, lista in ((a, 4.17, (3.3, 7.6, 11.6)), (d, 3.67, (0.5, 2.3, 4.2, 6.1, 8.0, 11.6))):
            for y in lista: b.d.torneia([(r - 0.05, y), (r + 0.05, y + 0.02), (r + 0.05, y + 0.12), (r - 0.05, y + 0.14)], 'SteelGrayDark', 12, (torre_.x, 0, torre_.z), fase=0.5, liso=False, tampas=(False, False))
        x, z = 6.6, -24
        for torre_, r in ((d, 3.72),):
            for i in range(1, 24): b.d.tube((torre_.x + r + 0.12, i * 0.4, z - 0.22), (torre_.x + r + 0.12, i * 0.4, z + 0.22), 0.018, sides=4, color='MechaYellow', caps=(False, False))
            for s in (-1, 1): b.d.tube((torre_.x + r + 0.12, 0, z + s * 0.24), (torre_.x + r + 0.12, 9.8, z + s * 0.24), 0.028, sides=5, color='MechaYellow')
        b.k.tube((x - 1.4, 1.2, z + 3.4), (x - 1.4, 0.55, z + 4.6), 0.2, sides=8, color='SteelGrayDark')
        for s in (-1, 1): b.k.tube((x - 1.4 + s * 0.35, -0.2, z + 4.35), (x - 1.4 + s * 0.1, 0.62, z + 4.3), 0.045, sides=6, color='SteelGrayDark')
        with b.frame(-7.4, 0, -24):
            b.k.tijolo(-1.75, 8.05 - 0.45, 4.2, 1.75, 8.95 - 0.45, 4.27, 'PlasterWhite')
            for u0, v0, u1, v1 in ((-1.82, 7.53, 1.82, 7.6), (-1.82, 8.5, 1.82, 8.57), (-1.82, 7.6, -1.75, 8.5), (1.75, 7.6, 1.82, 8.5)): b.k.tijolo(u0, v0, 4.18, u1, v1, 4.3, 'TimberRed')
            for s in (-1, 1): b.k.tijolo(s * 1.3 - 0.06, 7.7, 3.7, s * 1.3 + 0.06, 8.4, 4.2, 'SteelGrayDark')
            escrita(b, 'BOA VISTA', 0, 8.05, 4.28, 0, 0.62, 'TimberRed', placa=(3.5, 0.9))
    o.depois.append(lambda: aneis(bloco('silos_fora')))
    base, meio, topo, gr = a.salas['base'], a.salas['meio'], a.salas['topo'], d.salas['graos']
    base.poe(sacos_, -1.2, -1.4, 40)
    base.poe('saco_farinha', 0.4, -0.6)
    base.poe(sacos_, 0.9, 0.6, 100)
    base.poe('caixote', -1.7, 0.3, 25)
    base.poe('ic_balanca_saca', 1.4, -0.9, 200)
    base.poe('ic_fardo', -2.5, -0.9, 80)
    arandela(a, 0.95, 2.7, 4.05, 0, 11, 1.5)
    arandela(d, 0, 3.4, 3.55, 0, 12, 1.5)
    meio.poe('caixote', 0.2, 0.5, 20)
    meio.poe('saco_farinha', -0.8, -0.3)
    for s_ in (base, meio, topo): s_.luz(0, 1.9, 0, 'PlasterCream', 9, 1.8)
    topo.saque(0.9, 0.4, 'Hunting')
    topo.poe('cama_palha', -1.15, 0.6, 80)
    topo.poe('caixote', -1.6, -1.2, 15)
    topo.poe(sacos_, 1.4, -1.3, 60)
    meio.saque(-0.4, 1.3, 'Farm')
    gr.luz(0, 2.2, 0, 'TorchGlow', 7, 1.6)
    gr.poe('ic_serragem', -0.2, 1.7, 0)
    gr.caixa_saque('militar', 90)
    gr.saque(-1.2, -1.6, 'General')
    o.vistas += [('silos', (6, 1.8, 0), (0, 6, -24)), ('passarela', (-3.0, yp + 1.65, -24), (6, yp + 1.0, -23.6), 15), ('vista_alta', (0, yp + 1.7, -23.6), (2, 0.5, 6), 17)]


def leiteria(o):
    c = o.corpo('leiteria', 23, -5, -90, fora=[(1.3, 'barra_verde'), (1.45, 'faixa_verde'), (None, 'campo_cal')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    branco = dict(parede='parede_azulejo', teto='PlasterWhite', piso='branco')
    ordenha = c.sala('ordenha', -11.5, 1.6, -5.4, 4.6, 0.2, 4.2, piso='cimento', parede='duas_azulejo', cobre=0)
    leite = c.sala('sala_leite', 2.0, 7.4, -0.6, 4.6, 0.2, 3.4, cobre=0.4, **branco)
    queijo = c.sala('queijaria', 2.0, 11.5, -5.4, -1.0, 0.2, 3.4, cobre=0.4, **branco)
    cura = c.sala('cura', 7.8, 11.5, -0.6, 4.6, 0.2, 3.4, piso='tijoleira', parede='tabua_clara', teto='PlankDark', cobre=0.4)
    laje_ = c.sala('laje', 1.6, 11.9, -5.8, 5.0, 4.0, ceu=True, piso='cimento')
    c.parapeito(laje_, 0.9, 0.22, cor='PlasterWhite')
    c.soco(-11.5, 11.5, -5.4, 4.6, y1=0.18, sai=0.06)
    c.abre('ordenha', 'fora', 'o', 0.0, 3.4, 3.2, 'portao')
    c.porta('ordenha', 'fora', 'n', -0.4, 1.5, 2.6)
    c.porta('ordenha', 'sala_leite', 'l', 3.2, 1.5, 2.6)
    c.porta('ordenha', 'queijaria', 'l', -3.4, 1.4, 2.6)
    c.porta('sala_leite', 'cura', 'l', 1.0, 1.3, 2.5)
    c.porta('sala_leite', 'queijaria', 's', 5.6, 1.3, 2.5)
    c.porta('sala_leite', 'fora', 'n', 5.8, 1.6, 2.6)
    c.porta('queijaria', 'fora', 'l', -3.2, 1.4, 2.6)
    for x in (-9.6, -6.6, -3.6):
        c.janela('ordenha', 'n', x, 2.0, 1.4, 1.5)
        c.janela('ordenha', 's', x, 2.0, 1.4, 1.5)
    c.janela('sala_leite', 'n', 3.4, 1.4, 1.3, 1.2)
    c.janela('cura', 'n', 9.6, 1.4, 1.0, 1.5)
    for x in (4.4, 8.4): c.janela('queijaria', 's', x, 2.0, 1.4, 1.1)
    c.escada('fora', 'laje', 18.3, 3.6, 'o', 1.6, material='concreto', guarda='ferro')
    c.telhado(-11.5, 1.2, -5.4, 4.6, 4.4, 2.1, 'x', 'zinco', 0.5, tesouras=3.2)

    def lanternim(b):
        z0, z1, y0 = -1.5, 0.7, 6.05
        b.k.tijolo(-10.5, y0 - 0.3, z0, 0.2, y0 + 0.75, z0 + 0.08, 'PaintGreen')
        b.k.tijolo(-10.5, y0 - 0.3, z1 - 0.08, 0.2, y0 + 0.75, z1, 'PaintGreen')
        for x in (-10.5, 0.12): b.k.tijolo(x, y0 - 0.3, z0 + 0.08, x + 0.08, y0 + 0.8, z1 - 0.08, 'PaintGreen')
        m = (z0 + z1) / 2
        for x in (-10.46, 0.16):
            with b.frame(x, 0, m, 90): b.k.chapa([(-1.1, y0 + 0.7), (1.1, y0 + 0.7), (1.1, y0 + 0.75), (0, y0 + 1.2), (-1.1, y0 + 0.75)], -0.04, 0.04, 'PaintGreen')
        agua(b, (-10.62, y0 + 0.7, z1 + 0.16), (0.32, y0 + 0.7, z1 + 0.16), (0.32, y0 + 1.25, m), (-10.62, y0 + 1.25, m), 'zinco', seed=3)
        agua(b, (0.32, y0 + 0.7, z0 - 0.16), (-10.62, y0 + 0.7, z0 - 0.16), (-10.62, y0 + 1.25, m), (0.32, y0 + 1.25, m), 'zinco', seed=4)
        for z, s in ((z1, 1), (z0, -1)):
            for i in range(9):
                x = -10.1 + i * 1.18
                b.d.tijolo(x, y0 + 0.02, z - 0.02 if s > 0 else z - 0.02, x + 0.9, y0 + 0.5, z + 0.02, 'VisorGlass')
    depois(c, lanternim)
    pinta_portas(c, 'PaintGreen', 'PlasterWhite', 'ferro', ('sala_leite',))
    letreiro(c, 'LATICÍNIO BOA VISTA', -5.0, 3.44, 5.0, 0, 6.0, 0.46, 'PaintGreen', 'PlasterCream', 'LEITE · QUEIJO · COALHADA', moldura='PlasterCream')
    toldo(c, 5.8, 3.3, 5.0, 0, 3.2, 1.3, 0.36, ('PaintGreen', 'PlasterWhite'))
    for i, x in enumerate((-9.9, -7.9, -5.9, -3.9)): ordenha.poe('ic_ordenha', x, 3.0, 0)
    for x in (-9.4, -6.4): ordenha.encosta('ic_cocho', 's', x)
    for x, z in ((-2.2, -4.9), (-1.7, -4.7), (-2.0, 4.2)): ordenha.poe('ic_latao', x, z)
    ordenha.poe('ic_fardo', -3.8, -4.9)
    lampadas(ordenha, ((-8.0, -0.6), (-2.2, -0.6)), 3.6, 'com_pendente', alcance=12, forca=2.3, cor='LabWhite')
    ordenha.saque(-5.0, -2.2, 'Farm')
    ordenha.posto(-4.4, -0.8, 90, 'bicho')
    leite.encosta('ic_tanque_leite', 'o', 0.9)
    for x, z in ((7.1, 4.25), (7.1, 3.85), (7.05, 2.0)): leite.poe('ic_latao', x, z, semente=1)
    lustra(leite, ((4.8, 2.0),), 'com_globo', alcance=9, forca=1.9)
    leite.caixa_saque('farmacia', 'l', 2.9)
    leite.saque(4.9, 2.6, 'Kitchen')
    queijo.encosta('ic_prensa_queijo', 's', 6.4)
    queijo.encosta('com_freezer', 's', 10.2)
    m = queijo.poe('mesa_cozinha', 4.6, -3.2, 0)
    posta(o, m, (('queijo', -0.35, 0),))
    queijo.encosta('pia_cozinha', 's', 2.75)
    lustra(queijo, ((4.4, -3.2), (9.0, -3.2)), 'com_globo', alcance=9, forca=1.9)
    queijo.saque(7.6, -2.6, 'Kitchen')
    cura.encosta('ic_estante_queijo', 'l', 0.5)
    cura.encosta('ic_estante_queijo', 'l', 2.5, semente=1)
    cura.encosta('ic_estante_queijo', 's', 9.3)
    cura.encosta(barril_, 'n', 10.9)
    lustra(cura, ((9.4, 2.2),), 'com_pendente', alcance=8, forca=1.6)
    cura.caixa_saque('mercado', 'o', 3.3)
    laje_.poe('com_caixa_dagua', 9.8, -3.8, 0)
    laje_.poe('com_antena', 7.4, -4.4, 30)
    laje_.poe('varal_roupa', 6.4, 2.6, 0)
    laje_.saque(9.6, 2.4, 'Outdoor')
    arandela(c, -1.9, 2.8, 5.0, 0)
    o.vistas += [('leiteria', (4, 1.8, 6), (22, 3, -5))]


def casa(o):
    c = o.corpo('casa', -29, -14.5, 60, fora=[(0.9, 'faixa_mar'), (None, 'campo_ceu')], te=0.38, moderno=True, cor_soco='StoneBlockDark')
    sala_ = c.sala('sala', -5.4, 1.0, -1.0, 4.2, 0.2, 3.0, piso='tabuao', parede='duas_mar', teto='PlankLight', cobre=0.25)
    cozinha = c.sala('cozinha', -5.4, 1.0, -5.0, -1.35, 0.2, 3.0, piso='ladrilho', parede='duas_azulejo', teto='PlankLight', cobre=0.25)
    quarto = c.sala('quarto', 1.35, 5.6, -0.6, 4.2, 0.2, 3.0, piso='tabuao', parede='duas_rosa', teto='PlankLight', cobre=0.25)
    menino = c.sala('quarto_menino', 1.35, 5.6, -5.0, -0.95, 0.2, 3.0, piso='tabuao', parede='duas_ceu', teto='PlankLight', cobre=0.25)
    var = c.sala('varanda', -5.78, 5.98, 4.58, 7.0, 0.2, ceu=True, piso='tijoleira')
    c.soco(-5.4, 5.6, -5.0, 4.2, y1=0.18, sai=0.05)
    c.porta('sala', 'varanda', 'n', -0.6, 1.3, 2.5)
    c.janela('sala', 'n', -3.4, 1.8, 1.4, 0.95)
    c.janela('sala', 'o', 1.6, 1.6, 1.4, 0.95)
    c.abre('sala', 'cozinha', 's', -1.2, 1.8, 2.5, 'arco')
    c.porta('sala', 'quarto', 'l', 0.6, 1.25, 2.5)
    c.porta('cozinha', 'quarto_menino', 'l', -2.2, 1.25, 2.5)
    c.porta('cozinha', 'fora', 'o', -2.4, 1.3, 2.5)
    c.janela('cozinha', 's', -2.4, 1.8, 1.2, 1.1)
    c.janela('quarto', 'n', 3.6, 1.6, 1.4, 0.95)
    c.janela('quarto', 'l', 2.4, 1.4, 1.4, 0.95)
    c.janela('quarto_menino', 's', 3.6, 1.5, 1.3, 0.95)
    c.telhado(-5.4, 5.6, -5.0, 4.2, 3.45, 2.5, 'x', 'telha_barro', 0.5, tesouras=2.8)
    telheiro(c, -5.78, 5.98, 4.58, 7.0, 'n', 3.12, 2.6, (-5.5, -1.7, 2.0, 5.7), 0.2, 'telha_barro', 0.35, 'LabTeal', 0.09)
    pinta_portas(c, 'LabTeal', 'PlankLight')
    venezianas(c, 'LabTeal')
    sala_.encosta('sofa_sala', 'o', 1.6)
    sala_.poe('mesa_centro', -3.4, 1.6, 90)
    sala_.encosta('rack_tv', 's', -3.6)
    sala_.poe('com_tapete', -3.0, 1.6, 90, semente=2)
    sala_.encosta('ic_oratorio', 'l', 2.9)
    lampadas(sala_, ((-2.6, 1.8),), 2.6, alcance=9)
    sala_.saque(-1.2, 2.6, 'Living')
    cozinha.encosta('fogao_lenha', 's', -4.4)
    cozinha.encosta('mesa_pequena', 's', -3.0)
    m = cozinha.poe('mesa_jantar', -2.6, -3.0, 0, semente=1)
    volta(cozinha, m, ('e', ('f', 0.3), 'd'), 'com_cadeira', semente=1)
    o.sobre(m, 'cesto_pao', 0, 0)
    cozinha.encosta('geladeira_cidade', 'l', -4.4)
    lampadas(cozinha, ((-2.6, -3.0),), 2.6, alcance=8, forca=1.8)
    cozinha.saque(-0.9, -4.0 + 0.2, 'Kitchen')
    cama(quarto, 's', 4.0, semente=1, criados=(1,))
    lampadas(quarto, ((3.4, 1.8),), 2.6, alcance=8, forca=1.8)
    quarto.caixa_saque('roupas', 'o', 3.1)
    quarto.saque(4.9, 3.2, 'Bedroom')
    cama(menino, 'l', -3.6, casal=False, semente=2, criados=())
    menino.poe('violao', 1.9, -4.5, 40)
    menino.encosta('com_engradado', 'n', 2.2)
    lampadas(menino, ((3.2, -2.8),), 2.6, alcance=8, forca=1.7)
    menino.saque(2.7, -3.6, 'Bedroom')
    var.poe('ic_rede', 3.8, 5.8, 0, semente=1)
    var.poe('banco', -3.4, 5.0, 0)
    var.poe('com_jardineira', -5.0, 6.5, 0)
    arandela(c, 0.6, 2.2, 4.58, 0, 8, 1.1)
    o.vistas += [('casa', (-13, 1.8, -8), (-29, 2.4, -14.5))]


def acude(o):
    x, z = 25, -27.5
    o.cova(x, z, 3.0, 1.6, -1.5, 6.5)

    def faz():
        b = bloco('acude')
        n = 26
        b.a.pol([(x + math.sin(math.tau * i / n) * 8.4 * (1 + 0.05 * math.sin(i * 1.7)), -0.42, z + math.cos(math.tau * i / n) * 7.0 * (1 + 0.05 * math.cos(i * 2.1))) for i in range(n)], 'LumeTeal')
        tanque(b, x, -0.42, z, 7.0, 5.6, 1.0)
        rng = random.Random(4)
        for i in range(17):
            a = math.tau * i / 17 + rng.uniform(-0.1, 0.1)
            px, pz = x + math.sin(a) * rng.uniform(7.2, 8.6), z + math.cos(a) * rng.uniform(5.8, 7.0)
            if math.hypot(px, pz) > 43 or 3.2 < a < 4.6: continue
            m = bloco('juncos')
            y = o.terreno(px, pz) - 0.18
            for q in range(9):
                g, r = rng.uniform(0, math.tau), rng.uniform(0, 0.35)
                u, v, h = px + math.cos(g) * r, pz + math.sin(g) * r, rng.uniform(0.7, 1.4)
                m.d.face([(u - 0.03, y, v), (u + 0.03, y, v), (u + 0.12 * math.cos(g), y + h, v + 0.12 * math.sin(g))], ('JungleGrass', 'CropGreen', 'MossGreen')[q % 3], both=True)
                if q % 4 == 0: m.d.tube((u, y + h * 0.7, v), (u, y + h * 0.95, v), 0.035, sides=5, color='BarkDark')
        k = bloco('trapiche')
        for i in range(9): k.k.tijolo(x - 9.4 + i * 0.44, -0.02, z - 0.75, x - 9.4 + i * 0.44 + 0.4, 0.06, z + 0.75, ('PlankDark', 'WoodLight')[i % 2])
        k.solido(x - 9.4, -0.2, z - 0.75, x - 5.46, 0.06, z + 0.75)
        for s in (-1, 1): k.k.tijolo(x - 9.4, -0.16, z + s * 0.55 - 0.06, x - 5.46, -0.02, z + s * 0.55 + 0.06, 'WoodDark')
        for u in (-9.2, -7.6, -5.7):
            for s in (-1, 1): k.k.tube((x + u, -1.8, z + s * 0.7), (x + u, 0.35, z + s * 0.7), 0.09, sides=7, color='WoodDark')
    o.depois.append(faz)
    o.ponto(None, 'marca', 'LumeTeal', x, 0, z, 0, 14, 1, 12)
    o.vistas += [('acude', (12, 2.2, -19), (25, -0.3, -28))]


def baia(o, x, z, yaw):
    def faz():
        b = bloco('baia')
        with b.frame(x, 0, z, yaw):
            for u in (-2.6, 0, 2.6):
                for v, h in ((-1.2, 2.5), (1.4, 3.0)):
                    b.k.tijolo(u - 0.09, -0.3, v - 0.09, u + 0.09, h, v + 0.09, 'WoodDark')
                    b.solido(u - 0.12, 0, v - 0.12, u + 0.12, h, v + 0.12)
            for v, h in ((-1.2, 2.5), (1.4, 3.0)): b.k.tijolo(-2.9, h, v - 0.08, 2.9, h + 0.16, v + 0.08, 'WoodDark')
            topo, baixo_ = (3.24, 1.9), (2.52, -1.8)
            cores = ('MetalPlate', 'Rust', 'SteelGrayLight')
            for i in range(6):
                u0, u1 = -3.1 + i * 1.034, -3.1 + (i + 1) * 1.034
                b.k.viga(((u0 + u1) / 2, baixo_[0] + 0.05 + 0.02 * (i % 2), baixo_[1]), ((u0 + u1) / 2, topo[0] + 0.05 + 0.02 * (i % 2), topo[1]), u1 - u0 + 0.06 * (i % 2), 0.06, cores[i % 3], 0)
            b.casco([(u, y + d, v) for u in (-3.1, 3.1) for y, v in (topo, baixo_) for d in (-0.05, 0.02)])
            for h in (0.55, 1.05, 1.5): b.k.tijolo(-2.6, h - 0.09, -1.32, 2.6, h + 0.09, -1.24, 'PlankDark')
            b.solido(-2.6, 0, -1.34, 2.6, 1.6, -1.22)
    o.depois.append(faz)
    a = math.radians(yaw)
    for u, v, nome, i in ((-1.35, -0.4, 'ic_cocho', 0), (1.5, -0.55, 'ic_fardo', 1)): o.poe(nome, x + u * math.cos(a) + v * math.sin(a), z - u * math.sin(a) + v * math.cos(a), yaw, semente=i)
    o.poe('lanterna_poste', x + 3.6 * math.cos(a) + 0.6 * math.sin(a), z - 3.6 * math.sin(a) + 0.6 * math.cos(a), yaw)


def patio(o):
    estradinha(o, [(0, 43), (0, 32), (0, 22), (0, 12), (-1, 3), (-1, -8), (-2, -15)], 5.0, semente=11)
    chao_batido(o, [(-10, 14), (10, 12), (13, 4), (13, -14), (6, -18), (-10, -18), (-13, -4)], semente=12)
    estradinha(o, [(-10, -9), (-17, -10), (-23.6, -11.4)], 2.6, semente=13, sulcos=False, solta=(1,))
    estradinha(o, [(-10, 6), (-13.4, 6)], 4.6, semente=15, sulcos=False, solta=(1,))
    estradinha(o, [(11, -5), (18.6, -5)], 3.0, semente=16, sulcos=False, solta=(1,))
    estradinha(o, [(-5, -16), (-7.4, -19.6)], 2.4, semente=17, sulcos=False, solta=(1,))
    estradinha(o, [(8, 30), (11.5, 30)], 3.4, semente=18, sulcos=False)
    estradinha(o, [(0, 30), (8.6, 30)], 3.4, semente=19, sulcos=False)
    porteira(o, 0, 41, 0, 6.0, 'rustica', 'SÍTIO BOA VISTA', 'TimberRed', 'PaintGreen')
    cerca_linha(o, [(-3.6, 41), (-14, 39.5), (-24, 34), (-32, 26)], 'arame')
    cerca_linha(o, [(3.6, 41), (8, 40.4)], 'arame')
    c = [(10, 33), (10, 16), (30, 16), (30, 28), (22, 36), (10, 36.5)]
    cerca_linha(o, [(10, 27.6), (10, 16), (30, 16), (30, 28), (22, 36), (10, 38), (10, 31.4)], 'curral', nome='curral')
    chao_batido(o, [(11, 17), (29, 17), (29, 27.5), (21.5, 34.5), (11, 36)], 'Mud', 14)
    o.poe('ic_cocho', 20, 17.4, 0)
    o.poe('ic_cocho', 28.6, 22, 90, semente=1)
    o.poe('ic_rolo_feno', 14, 32, 30)
    o.poe('ic_cocho', 24.5, 17.4, 0, semente=1)
    o.poe('ic_cocho', 11.4, 22.5, 90)
    for x, z, g, y, i in ((26.4, 25.6, 40, 0, 0), (25.35, 26.9, 40, 0, 1), (25.88, 26.25, 40, 0.49, 0), (23.9, 28.1, 100, 0, 1)): o.poe('ic_fardo', x, z, g, y=y, semente=i, livre=y > 0 and 'fardo empilhado em cima de outro fardo')
    for i, (x, z) in enumerate(((12.0, 19.4), (12.5, 19.0), (12.05, 18.55))): o.poe('ic_latao', x, z, i * 50, semente=i % 2)
    baia(o, 19.2, 32.4, 180)
    cata_vento(o, 6.5, 6.5, 9.5, 1.8, 30)
    o.poe('ic_cocho', 6.5, 9.0, 0, semente=1)
    lavoura(o, 'milho', -17.5, 28.5, 19, 13)
    lavoura(o, 'abobora', -4, -36.5, 22, 7.5)
    lavoura(o, 'repolho', -37.4, 0.5, 6, 14)
    o.poe('ic_horta', -17.5, -20, 60)
    o.poe('ic_horta', -20, -24, 60, semente=1)
    for x, z, g, i in ((-9.5, 17.5, 20, 0), (-11.4, 18.2, 80, 1), (12.6, 10.6, 0, 1), (-13.5, -13.5, 40, 0)): o.poe('ic_rolo_feno', x, z, g, semente=i)
    o.poe('poco', -17.6, -15.4, 60)
    planta_fora(o, [('ic_arvore', -35, -24, 0, 0), ('ic_arvore', -21, -30, 0, 2), ('ic_arvore', 14.5, -34.5, 0, 1), ('ic_arvore', 35, 12, 0, 0), ('ic_arvore', -36, 15, 0, 1), ('ic_bananeira', -34.5, -6.5), ('ic_bananeira', -36.5, -9.5), ('ic_coqueiro', 37, -18), ('ic_coqueiro', 34, -21.5), ('ic_coqueiro', -9.5, 34 + 3)])
    for x, z, g in ((3.8, 14, 180), (-12, -7.5, 0), (13.4, -16, 90), (3.4, 36, 180)): o.poe('lanterna_poste', x, z, g, y=0.0)
    veiculo(o, 'trator', -8.5, 10, 150)
    veiculo(o, 'colheitadeira', -3.4 - 1.6, 24, 270)
    veiculo(o, 'carro', 9, -1, 0)
    o.posto(3, 24, 180, 'bicho')
    o.posto(19, 25, 200, 'bicho')
    o.posto(-14, -26, 40, 'convidado')
    o.posto(12, -20, 0, 'convidado')
    o.ponto(None, 'saque', 'Farm', 14, 0, 20, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Fishing', 16.2, 0, -24.5, 0, 0.6, 0)


def sitio_boa_vista():
    o = Obra('sitio_boa_vista', 'ILHA/', 'Sítio Boa Vista')
    celeiro(o)
    silos(o)
    leiteria(o)
    casa(o)
    acude(o)
    patio(o)
    mato(o, 43, 300, 2, menos=((10, 30, 16, 36),))
    sitio(o, 'nivelado', 44, 14)
    portao(o, 0, 43, 0, 6)
    ronda(o, (0, 0, 38), (0, 0, 28), (0, 0, 18), (-2, 0, 8), (-2, 0, -2), (4, 0, -12), (-8, 0, -12), (-16, 0, -10))
    o.vistas += [('chegada', (1.5, 1.8, 48), (-2, 5, 0)), ('aerea', (8, 30, 50), (0, 0, -6), 24), ('longe', (30, 6, 62), (0, 5, -6), 28)]
    o.termina()


if __name__ == '__main__' and (not args() or 'sitio_boa_vista' in args()): sitio_boa_vista()
