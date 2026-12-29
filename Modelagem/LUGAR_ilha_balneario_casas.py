from LUGAR_ilha_balneario_kit import *

br = dict(cor='White', cor_dentro='White')


def recepcao(o):
    c = o.torre('recepcao', 0, 27, fora=[(0.9, 'bl_turquesa'), (None, 'bl_branco')], te=0.35, n=16, moderno=True)
    s = c.disco('saguao', 7.0, 0.2, 3.5, piso='bl_terrazzo', parede='ch_saguao', teto='WoodLight', cobre=0.2)
    c.porta('saguao', 'fora', 0, w=2.1, h=2.7, folha='LabTeal', **br)
    c.porta('saguao', 'fora', 180, w=2.1, h=2.7, folha='LabTeal', **br)
    c.porta('saguao', 'fora', 90, w=1.5, h=2.6, folha='LabTeal', **br)
    c.porta('saguao', 'fora', 270, w=1.5, h=2.6, folha='LabTeal', **br)
    for a in (22.5, 45, 135, 157.5, 202.5, 225, 315, 337.5): c.janela('saguao', a, w=1.9, h=1.7, y=0.95, **br)
    c.chapeu(3.9, 5.6, 'palha', 1.7)

    def enfeite(b):
        for i in range(16):
            a = math.radians(22.5 * i + 11.25)
            x, z = math.sin(a) * 8.6, math.cos(a) * 8.6
            b.k.tube((x, -0.3, z), (x, 3.86, z), 0.14, 0.12, 12, 'WoodDark', (False, False))
            b.d.tube((x, 0.08, z), (x, 0.3, z), 0.2, 0.17, 12, 'White')
            b.solido(x - 0.1, -0.3, z - 0.1, x + 0.1, 3.7, z + 0.1)
            e = math.radians(22.5 * (i + 1) + 11.25)
            u, v = math.sin(e) * 8.6, math.cos(e) * 8.6
            viga3(b, (x, 3.5, z), (u, 3.5, v), 0.16, 0.24, 'WoodDark')
            for (p0, p1), (q0, q1) in (((x, z), (u, v)), ((u, v), (x, z))):
                L = math.hypot(q0 - p0, q1 - p1)
                viga3(b, (p0, 2.98, p1), (p0 + (q0 - p0) / L * 0.55, 3.5, p1 + (q1 - p1) / L * 0.55), 0.09, 0.1, 'WoodDark')
        gambiarra_festa(b, [(math.sin(math.tau * (i + 0.5) / 16) * 8.74, 3.6, math.cos(math.tau * (i + 0.5) / 16) * 8.74) for i in range(17)], 0.6, ('TorchGlow', 'HotSpark', 'Neon'), 0.055)
        for z, yaw in ((8.6, 0), (-8.6, 180)):
            with b.frame(0, 3.4, z, yaw):
                b.k.tijolo(-1.55, -0.3, -0.1, 1.55, 0.36, 0.06, 'White')
                escrita(b, 'RECEPÇÃO', 0, 0.03, 0.072, 0, 0.4, 'Neon', 'g', placa=(3.1, 0.66))
    depois(c, enfeite)
    m = s.poe('balcao_hotel', 3.6, 3.2, -132)
    s.poe('cadeira_escritorio', 4.45, 3.95, -132)
    s.poe('com_carrinho_mala', 5.4, -1.9, 60)
    s.poe('com_tapete_grande', -2.7, 0.4, 90, semente=1)
    s.poe('sofa_sala', -2.7, 2.6, 180, semente=1)
    s.poe('sofa_sala', -2.7, -1.8, 0, semente=2)
    s.poe('mesa_centro', -2.7, 0.4, 0)
    s.poe('planta_vaso', 0, 0.2, 0, semente=0)
    s.poe('maquina_refri', 3.9, -4.6, -40, semente=1)
    s.poe('com_manequim', 2.6, -5.4, -20, semente=1)
    s.poe('planta_vaso', -4.6, 4.2, 0, semente=1)
    s.poe('bl_flamingo', -4.3, -4.3, 40, semente=0)
    s.teto('com_lustre', 0, 0.2, cor='PlasterCream', alcance=13, forca=2.6)
    for x, z in ((-3.8, 0.4), (3.6, 1.6)): s.teto('com_globo', x, z, cor='PlasterCream', alcance=8, forca=1.6)
    o.caixa(s, 'policia', 4.9, 1.2, -90)
    s.saque(-4.4, 0.4, 'General')
    s.saque(1.6, -2.6, 'Clothing')
    s.posto(1.2, 1.8, 0, 'guarda')


def asa(b, x0, x1, z0, z1, meio, baixo, alto, cor='White', beira='ClothPink', t=0.22):
    for xa, xc in ((x0, meio), (meio, x1)):
        n = 5
        for i in range(n):
            u0, u1 = xa + (xc - xa) * i / n, xa + (xc - xa) * (i + 1) / n
            h = lambda u: baixo + (alto - baixo) * (abs(u - meio) / max(meio - x0, x1 - meio)) ** 1.35
            q = [(u0, h(u0), z1), (u1, h(u1), z1), (u1, h(u1), z0), (u0, h(u0), z0)]
            b.k.quad(*[(x, y + t, z) for x, y, z in q], 'PlasterCream')
            b.k.quad(*q[::-1], cor)
            for z, f in ((z1, 1), (z0, -1)):
                k = [(u0, h(u0), z), (u1, h(u1), z), (u1, h(u1) + t, z), (u0, h(u0) + t, z)]
                b.k.quad(*(k if f > 0 else k[::-1]), beira)
            b.casco([(x, y + e, z) for x, y, z in q for e in (0, t)])
    for x, s in ((x0, -1), (x1, 1)):
        y = baixo + (alto - baixo) * (abs(x - meio) / max(meio - x0, x1 - meio)) ** 1.35
        k = [(x, y, z0), (x, y, z1), (x, y + t, z1), (x, y + t, z0)]
        b.k.quad(*(k if s < 0 else k[::-1]), beira)


def restaurante(o):
    c = o.corpo('restaurante', 30, -14, 0, fora=[(0.8, 'bl_pastilha'), (None, 'bl_pessego')], te=0.35, moderno=True, cor_soco='White')
    sal = c.sala('salao', -7.5, 2.6, -4.6, 4.2, 0.2, 3.6, piso='bl_mar', parede='ch_celeste', teto='White')
    coz = c.sala('cozinha', 3.0, 7.5, -1.2, 4.2, 0.2, 3.6, piso='branco', parede='ch_cozinha', teto='White')
    dep = c.sala('despensa', 3.0, 7.5, -4.6, -1.55, 0.2, 3.6, piso='branco', parede='ch_cozinha', teto='White')
    var = c.sala('varanda', -7.85, 7.85, -9.6, -4.95, 0.2, ceu=True, piso='bl_deque', fundo=2.2)
    c.porta('salao', 'fora', 'n', -2.6, 2.4, 2.8, folha='LabTeal', **br)
    for u in (-6.0, 0.9): c.janela('salao', 'n', u, 2.2, 1.8, 0.9, **br)
    for z in (-2.6, 1.6): c.janela('salao', 'o', z, 2.4, 1.9, 0.85, **br)
    c.abre('salao', 'varanda', 's', -5.0, 3.0, 2.9, 'vao')
    c.abre('salao', 'varanda', 's', -0.6, 3.0, 2.9, 'vao')
    c.porta('salao', 'cozinha', 'l', 0.4, 1.4, 2.5, folha='White', **br)
    c.porta('cozinha', 'despensa', 's', 5.4, 1.3, 2.5, folha='White', **br)
    c.porta('cozinha', 'fora', 'l', 3.2, 1.3, 2.5, folha='White', **br)
    c.janela('cozinha', 'n', 5.2, 2.4, 1.2, 1.5, **br)
    c.janela('cozinha', 'l', 0.3, 1.6, 1.1, 1.5, **br)
    c.porta('despensa', 'varanda', 's', 4.4, 1.3, 2.5, folha='White', **br)
    c.soco(-7.5, 7.5, -4.6, 4.2, y1=0.18, sai=0.06)
    friso80(c, (-7.5, 7.5, -4.6, 4.2), 4.26)
    c.guardas.append(('navio', [[(-7.8, 0.2, -4.98), (-7.8, 0.2, -9.55), (-1.4, 0.2, -9.55)]]))
    c.guardas.append(('navio', [[(1.4, 0.2, -9.55), (7.8, 0.2, -9.55), (7.8, 0.2, -4.98)]]))

    def fora(b):
        asa(b, -9.0, 9.0, -9.2, 5.6, 0.0, 4.42, 6.3)
        for x in (-7.4, 7.4):
            y = 4.42 + 1.88 * (7.4 / 9.0) ** 1.35
            b.k.tube((x, -1.0, -9.0), (x, y + 0.05, -9.0), 0.12, sides=9, color='White')
            b.solido(x - 0.1, -1.0, -9.1, x + 0.1, y, -8.9)
        h = lambda u: 4.42 + 1.88 * (abs(u) / 9.0) ** 1.35
        for i in range(12):
            u0, u1 = -7.8 + 15.6 * i / 12, -7.8 + 15.6 * (i + 1) / 12
            for z, f in ((4.5, 1), (-4.9, -1)):
                k = [(u0, 4.2, z), (u1, 4.2, z), (u1, h(u1) + 0.02, z), (u0, h(u0) + 0.02, z)]
                b.k.quad(*(k if f > 0 else k[::-1]), ('PlasterSky', 'Frost')[i % 2])
                b.d.tijolo(u0 - 0.04, 4.2, min(z, z + f * 0.05), u0 + 0.04, h(u0), max(z, z + f * 0.05), 'White')
        for x, f in ((-7.8, -1), (7.8, 1)):
            k = [(x, 4.2, -4.9), (x, 4.2, 4.5), (x, h(x) + 0.02, 4.5), (x, h(x) + 0.02, -4.9)]
            b.k.quad(*(k if f < 0 else k[::-1]), 'PlasterPeach')
        with b.frame(-2.6, 3.32, 4.56, 0):
            b.k.tijolo(-2.3, -0.02, 0, 2.3, 0.62, 0.08, 'ClothNavy')
            escrita(b, 'MARISCO DOURADO', 0, 0.3, 0.09, 0, 0.36, 'HotSpark', 'g', 4.2)
        for i in range(3):
            y = -0.02 - i * 0.18
            prisma_(b, [(-1.3 - 0.01 * i, -9.6 - 0.34 * (i + 1)), (1.3 + 0.01 * i, -9.6 - 0.34 * (i + 1)), (1.3 + 0.01 * i, -9.3 + 0.02 * i), (-1.3 - 0.01 * i, -9.3 + 0.02 * i)], y - 0.5, 0.2 - 0.18 * (i + 1), 'White')
        gambiarra_festa(b, [(u, h(u) - 0.02, 5.63) for u in (-9, -7, -5, -3, -1, 0, 1, 3, 5, 7, 9)], 0.5, ('HotSpark', 'TorchGlow'), 0.05, fio=None)
        gambiarra_festa(b, [(u, h(u) - 0.02, -9.23) for u in (-9, -7, -5, -3, -1, 0, 1, 3, 5, 7, 9)], 0.5, ('Neon', 'LumeCyan'), 0.05, fio=None)
        for x in (-4.6, 0.0, 4.6): b.marca('luz', 'TorchGlow', x, 3.4, -7.4, 0, 9, 1.8, 1.5)
        for x in (-4.6, 0.0, 4.6): desenha(b, 'com_pendente', x, h(x), -7.4, 0, 1)
    depois(c, fora)
    for i, (x, z) in enumerate(((-5.8, 2.4), (-5.8, -1.6), (-2.2, -1.6), (0.9, 2.2))):
        m = sal.poe('com_mesa_restaurante', x, z, semente=i % 2)
        volta(sal, m, 'ed', 'com_cadeira', semente=2)
        posta(o, m, (('prato', 0.2, 0.08), ('caneca', -0.2, 0.0)))
    b1 = sal.poe('com_balcao', 1.15, -1.9, -90, semente=1)
    posta(o, b1, (('com_registradora', 0.4, 0, 180), ('garrafas', -0.5, 0)))
    sal.encosta('com_peixe_parede', 'l', -3.2, y=1.8)
    sal.encosta('com_quadro', 'l', 2.8, y=1.5, semente=0)
    lustra(sal, ((-5.6, 2.2), (-5.6, -1.8), (-1.6, -1.6), (0.6, 2.2)), 'com_pendente')
    sal.saque(-3.4, 0.4, 'Kitchen')
    sal.posto(-3.6, -2.8, 0, 'guarda')
    coz.encosta('fogao_industrial', 'n', 3.9)
    coz.encosta('pia_inox', 'l', 1.0)
    coz.poe('mesa_cozinha', 5.0, 1.5, 0)
    coz.encosta('geladeira_cidade', 's', 3.5, semente=0)
    coz.encosta('panelas_parede', 'o', 2.6, y=1.7)
    coz.caixa_saque('mercado', 'n', 5.6)
    lustra(coz, ((5.2, 1.6),))
    coz.saque(4.2, 0.2, 'Kitchen')
    dep.encosta('com_freezer', 'l', -3.4, semente=0)
    lustra(dep, ((5.2, -3.0),))
    dep.caixa_saque('mercado', 'n', 3.8)
    dep.saque(5.2, -3.4, 'Kitchen')
    for i, (x, z) in enumerate(((-5.6, -7.6), (-2.9, -6.6), (3.4, -8.0), (6.0, -6.8))):
        m = var.poe('com_mesa_bar', x, z, semente=i % 2)
        volta(var, m, 'ed', 'com_cadeira_bar', semente=i % 2)
    var.saque(1.2, -6.4, 'Bar')
    var.posto(-0.8, -7.8, 180, 'convidado')


def boate(o):
    c = o.corpo('boate', 20.8, 37.0, -90, fora=[(0.7, 'bl_chiclete'), (None, 'bl_noite')], te=0.4, moderno=True, cor_soco='Black')
    cp = dict(piso='bl_carpete', teto='Black')
    hall = c.sala('entrada', -2.4, 2.4, -3.5, -0.4, 0.2, 3.4, parede='ch_vip', **cp)
    cha = c.sala('chapelaria', -7, -2.8, -3.5, -0.4, 0.2, 3.4, parede='ch_boate', **cp)
    ban = c.sala('banheiro', 2.8, 7, -3.5, -0.4, 0.2, 3.4, piso='bl_pb', parede='ch_banho', teto='White')
    sob = c.sala('lounge', -7, 7, -6.0, -3.9, 0.2, 3.4, parede='ch_boate', **cp)
    pista = c.sala('pista', -7, 7, -13.0, -6.0, 0.2, 6.6, parede='ch_boate', piso='bl_carpete', teto='ClothNavy')
    vip = c.sala('vip', -7, 7, -6.0, -0.4, 4.1, 2.7, parede='ch_vip', **cp)
    cas = c.sala('cassino', 7.4, 12.0, -13.0, -6.0, 0.2, 3.2, piso='bl_carpete', parede='ch_vip', teto='Black')
    c.porta('entrada', 'fora', 'n', 0, 2.2, 2.7, folha='ClothPink', cor='Neon', cor_dentro='ClothPink')
    c.abre('entrada', 'lounge', 's', 0, 2.4, 2.8, 'vao')
    c.abre('entrada', 'chapelaria', 'o', -2.0, 1.6, 2.5, 'vao')
    c.porta('banheiro', 'lounge', 's', 4.9, 1.3, 2.5, folha='ClothPink', cor='White', cor_dentro='White')
    c.porta('pista', 'cassino', 'l', -7.0, 1.25, 2.5, folha='ClothNavy', cor='ClothNavy', cor_dentro='ClothPink')
    c.porta('cassino', 'fora', 's', 9.7, 1.4, 2.5, folha='ferro', cor='MetalDark', cor_dentro='ClothPink')
    c.porta('pista', 'fora', 's', -5.6, 1.6, 2.6, folha='ferro', cor='MetalDark', cor_dentro='MetalDark')
    c.escada('pista', 'vip', -6.15, -12.0, 'n', 1.65, material='ferro', guarda='navio')
    c.guardas.append(('navio', [[(-5.25, 4.1, -5.94), (6.96, 4.1, -5.94)]]))
    for u in (-4.6, 4.6): c.janela('vip', 'n', u, 2.6, 1.2, 0.95, **br)
    c.janela('vip', 'n', 0, 2.6, 1.2, 0.95, **br)
    for y in (4.05, 7.24): friso80(c, (-7, 7, -13.0, -0.4), y, ('ClothPink', 'LabTeal', 'ClothPink'), 0.12, 0.05)
    friso80(c, (7, 12.0, -13.0, -6.0), 3.86, ('ClothPink', 'LabTeal', 'ClothPink'), 0.1, 0.05)
    c.soco(-7, 7, -13, -0.4, y1=0.18, sai=0.06)

    def fachada_(b):
        for i in range(7):
            for s in (-1, 1): b.g.tube((s * (2.6 + i * 0.62), 0.95, 0.06), (s * (2.6 + i * 0.62), 3.4 - i * 0.28, 0.06), 0.035, sides=5, color=('Neon', 'LumeCyan', 'LumeViolet')[i % 3])
        prisma_(b, [(-2.6, -0.12), (2.6, -0.12), (1.9, 1.9), (0, 2.5), (-1.9, 1.9)], 3.25, 3.5, 'White', 'ClothPink', True, 'k', True)
        pts = [(-2.6, 0.05), (-1.9, 1.94), (0, 2.55), (1.9, 1.94), (2.6, 0.05)]
        for p, q in zip(pts, pts[1:]): b.g.tube((p[0], 3.375, p[1]), (q[0], 3.375, q[1]), 0.04, sides=5, color='Neon', caps=(False, False))
        for s in (-1, 1):
            b.k.tube((s * 1.8, 0, 1.75), (s * 1.8, 3.25, 1.75), 0.08, sides=9, color='MetalLight')
            b.solido(s * 1.8 - 0.07, 0, 1.68, s * 1.8 + 0.07, 3.25, 1.82)
        b.k.tijolo(-3.6, 7.3, -1.6, 3.6, 10.1, -1.3, 'ClothNavy')
        for x in (-3.0, 3.0): b.k.tube((x, 7.2, -2.6), (x, 9.0, -1.6), 0.05, sides=6, color='MetalDark')
        for z, yaw in ((-1.29, 0), (-1.61, 180)):
            with b.frame(0, 0, z, yaw):
                escrita(b, 'LUA AZUL', 0.35, 8.8, 0, 0, 0.95, 'Neon', 'g', 5.2)
                escrita(b, 'BOATE', 0.35, 9.62, 0, 0, 0.36, 'LumeCyan', 'g', 3)
                for k in range(14):
                    a0, a1 = math.radians(40 + 280 * k / 14), math.radians(40 + 280 * (k + 1) / 14)
                    b.g.tube((-2.9 + math.cos(a0) * 0.55, 8.95 + math.sin(a0) * 0.55, 0.03), (-2.9 + math.cos(a1) * 0.55, 8.95 + math.sin(a1) * 0.55, 0.03), 0.05, sides=5, color='LumeCyan', caps=(False, False))
        b.solido(-3.6, 7.3, -1.6, 3.6, 10.1, -1.3)
        b.marca('luz', 'Neon', 0, 2.8, 3.4, 0, 11, 2.2, 1.5)
        b.marca('luz', 'LumeCyan', 0, 8.6, 1.4, 0, 12, 2.0, 1.5)
        for lado, x, yaw in (('o', -7.4, -90), ('l', 7.4, 90)):
            with b.frame(x, 0, -9.4, yaw):
                for k in range(5): b.g.tube((-2.6 + k * 0.5, 4.5 + k * 0.42, 0.05), (2.6, 4.5 + k * 0.42, 0.05), 0.035, sides=5, color=('Neon', 'LumeCyan')[k % 2])
        for i in range(8):
            for j in range(6):
                x, z = -3.0 + i, -10.72 + j * 0.86
                cor = ('Neon', 'LumeCyan', 'HotSpark', 'LumeViolet', 'LightBladeGreen')[(i * 2 + j * 3) % 5]
                b.g.pol([(q[0], 0.33, q[1]) for q in horario([(x + 0.03, z + 0.03), (x + 0.97, z + 0.03), (x + 0.97, z + 0.83), (x + 0.03, z + 0.83)])], cor) if (i + j) % 2 else b.k.pol([(q[0], 0.33, q[1]) for q in horario([(x + 0.03, z + 0.03), (x + 0.97, z + 0.03), (x + 0.97, z + 0.83), (x + 0.03, z + 0.83)])], 'White')
        prisma_(b, [(-3.12, -10.84), (5.12, -10.84), (5.12, -5.46), (-3.12, -5.46)], 0.1, 0.32, 'Black', 'MetalLight')
        for x, z, cor, r in ((-1.6, -9.9, 'Neon', 1.1), (3.4, -9.9, 'LumeCyan', 1.6), (-1.6, -7.2, 'LumeViolet', 1.3), (3.4, -7.2, 'HotSpark', 0.9)): luz(b, x, 2.2, z, cor, 8.0, 2.0, 0.5, r)
        for x in (-5.6, 0.0, 5.6):
            for z in (-12.4, -6.6):
                b.d.tube((x, 6.78, z), (x, 6.4, z), 0.05, sides=6, color='MetalDark')
                b.k.tube((x, 6.4, z), (x * 0.9, 6.05, z + (0.3 if z < -9 else -0.3)), 0.12, 0.17, 9, 'Black')
                b.g.tube((x * 0.9, 6.06, z + (0.3 if z < -9 else -0.3)), (x * 0.895, 6.02, z + (0.33 if z < -9 else -0.33)), 0.15, sides=9, color=('Neon', 'LumeCyan', 'HotSpark')[round(x) % 3])
        for x, y, z, yaw, k, e in ((6.98, 1.7, -9.9, -90, 0, 0.85), (6.98, 4.4, -11.4, -90, 3, 0.6), (-6.98, 4.2, -11.2, 90, 1, 0.7), (-2.6, 2.2, -12.97, 0, 2, 1.1), (4.6, 2.2, -12.97, 0, 4, 1.1), (-4.4, 1.35, -3.93, 180, 5, 0.6), (7.42, 1.2, -9.4, 90, 2, 0.6), (11.97, 1.3, -8.6, -90, 1, 0.6)): painel80(b, x, y, z, yaw, k, e)
        for y, cor in ((1.55, 'Neon'), (6.2, 'LumeCyan')):
            b.g.tube((-6.98 if y > 3 else -2.6, y, -12.96), (6.98, y, -12.96), 0.03, sides=5, color=cor)
            b.g.tube((6.96, y, -12.9), (6.96, y, -7.8), 0.03, sides=5, color=cor)
    depois(c, fachada_)
    lustra(hall, ((0, -1.9),), alcance=7, forca=1.5)
    hall.poe('tapete_corredor', 0, -1.95)
    hall.encosta('com_quadro', 'l', -1.8, y=1.5, semente=1)
    cha.encosta('com_arara', 's', -3.9, semente=0)
    cha.encosta('sofa_sala', 'n', -5.2, semente=1)
    lustra(cha, ((-5.0, -1.9),), alcance=7, forca=1.5)
    cha.caixa_saque('roupas', 'o', -2.4)
    cha.saque(-3.5, -1.9, 'Clothing')
    ban.encosta('com_vaso', 'l', -1.0, semente=1)
    ban.encosta('com_vaso', 'l', -2.6, semente=1)
    for u in (3.5, 4.4): ban.encosta('com_pia', 'n', u, semente=1)
    for u in (3.5, 4.4): ban.encosta('com_espelho', 'n', u, y=1.25)
    lustra(ban, ((4.9, -1.9),), alcance=7, forca=1.5)
    ban.saque(5.4, -1.8, 'Bathroom')
    pista.poe('bl_dj', 1.0, -11.42, 0)
    pista.teto('bl_globo', 1.0, -8.9)
    pista.encosta('bl_sofa_curvo', 'l', -11.4, semente=0)
    pista.poe('bl_mesa_boate', 5.0, -11.4)
    b1 = sob.poe('com_balcao', -4.3, -5.2, 180, semente=0)
    posta(o, b1, (('garrafas', -0.5, 0), ('garrafas', 0.4, 0.05)))
    for x in (-4.8, -3.8): sob.poe('banqueta_alta', x, -5.82)
    lustra(sob, ((-4.2, -5.0), (0.2, -5.0), (4.6, -5.0)), 'com_pendente', alcance=7, forca=1.5)
    sob.encosta('com_jukebox', 'l', -5.1)
    pista.saque(5.4, -7.2, 'Bar')
    pista.posto(-4.4, -7.6, 0, 'guarda')
    for u, i in ((-3.0, 0), (1.2, 1), (5.2, 0)): vip.poe('bl_sofa_curvo', u, -2.6, 0, semente=i)
    for u in (-3.0, 1.2, 5.2): vip.poe('bl_mesa_boate', u, -1.2)
    lustra(vip, ((-4.4, -4.6), (0.6, -4.6), (5.0, -4.6)), 'com_pendente', alcance=7, forca=1.5)
    vip.caixa_saque('vila', 'o', -1.4)
    vip.saque(-0.9, -4.6, 'Bar')
    vip.posto(3.2, -4.6, 180, 'convidado')
    cas.poe('bl_roleta', 9.9, -9.4, 90)
    for z in (-10.2, -8.6): cas.poe('banqueta_alta', 8.9, z)
    for i, u in enumerate((-12.2, -11.4, -10.6)): cas.encosta('bl_caca_niquel', 'l', u, semente=i)
    cas.encosta('cofre_grande', 'n', 11.2)
    cas.encosta('bl_flipper', 's', 7.9, semente=2)
    cas.caixa_saque('castelo', 'n', 9.7)
    lustra(cas, ((9.7, -11.2), (9.7, -7.4)), 'com_pendente', alcance=7, forca=1.7)
    cas.saque(8.2, -8.2, 'General')
    cas.posto(8.8, -11.4, 180, 'guarda')
    barras(c, ('pista', 'lounge', 'vip', 'cassino', 'entrada', 'chapelaria'), 'ClothPink', 1.1, 'Black')


def chales(o):
    lista = (('chale_a1', chale_a, -43.4, 22.0, 90, 0), ('chale_b1', chale_b, -46.0, 9.0, 90, 0), ('chale_a2', chale_a, -44.2, -5.2, 90, 1), ('chale_b2', chale_b, -29.6, -13.0, 180, 1), ('chale_a3', chale_a, 46.4, 6.0, -90, 2), ('chale_b3', chale_b, 44.87, -9.4, -90, 2))
    for nome, f, x, z, yaw, i in lista: f(o, nome, x, z, yaw, i)


def chale_a(o, nome, x, z, yaw, i):
    base, banda, sala_, cor, telha = (('bl_amarelo', 'bl_rosa', 'ch_rosa', 'ClothPink', 'telha_mar'), ('bl_branco', 'bl_celeste', 'ch_celeste', 'LabTeal', 'telha_rosa'), ('bl_amarelo', 'bl_menta', 'ch_menta', 'PaintGreen', 'telha_mar'))[i]
    c = o.corpo(nome, x, z, yaw, fora=[(0.8, banda), (None, base)], te=0.3, moderno=True, cor_soco='White')
    s = c.sala('sala', -3, 3, -5.4, -0.3, 0.2, 2.8, piso='bl_peach', parede=sala_, teto='White', cobre=0)
    b = c.sala('banho', -3, 0, -8.3, -5.7, 0.2, 2.8, piso='bl_mar', parede='ch_banho', teto='White', cobre=0.0)
    k = c.sala('copa', 0.3, 3, -8.3, -5.7, 0.2, 2.8, piso='bl_mar', parede='ch_cozinha', teto='White', cobre=0.0)
    d = c.sala('deque', -3.6, 3.6, 0.0, 2.8, 0.2, ceu=True, piso='bl_deque', fundo=0.8)
    c.porta('sala', 'deque', 'n', 0.0, 2.2, 2.5, folha=cor, **br)
    for u in (-2.1, 2.1): c.janela('sala', 'n', u, 1.2, 1.5, 0.9, **br)
    c.janela('sala', 'o', -1.9, 1.6, 1.25, 0.8, **br)
    c.porta('sala', 'banho', 's', -1.4, 1.2, 2.4, folha='White', **br)
    c.abre('sala', 'copa', 's', 0.95, 1.25, 2.4, 'vao')
    c.porta('copa', 'fora', 'l', -6.75, 1.2, 2.4, folha=cor, **br)
    c.janela('banho', 's', -1.55, 0.8, 0.8, 1.4, **br)
    c.janela('copa', 's', 2.35, 1.0, 1.0, 1.3, **br)
    c.telhado(-3, 3, -8.3, -0.3, 3.0, 4.3, 'z', telha, 0.55, tesouras=2.6)
    c.soco(-3, 3, -8.3, -0.3, y1=0.18, sai=0.05)

    def frente(q):
        with q.frame(0, 4.6, 0.02, 0):
            sol80(q, 0, 0, 0.03, 0.75, camada='k')
            q.d.tijolo(-0.95, -0.24, 0.0, 0.95, -0.15, 0.06, 'White')
            escrita(q, ('CHALÉ SOL', 'CHALÉ BRISA', 'CHALÉ COQUEIRO')[i], 0, -0.5, 0.03, 0, 0.22, cor, 'k', 2.2)
        q.marca('luz', 'TorchGlow', 0, 3.4, 2.2, 0, 9, 1.7, 1.5)
        for u in (-3.0, 3.0):
            q.k.tube((u, 0.2, 2.65), (u, 2.62, 2.65), 0.07, sides=10, color='White')
            q.solido(u - 0.06, 0.2, 2.59, u + 0.06, 2.6, 2.71)
        q.k.tube((-3.08, 2.56, 2.65), (3.08, 2.56, 2.65), 0.06, sides=10, color='White')
        for j in range(9):
            u0 = -3.1 + 6.2 * j / 9
            f = [(u0, 2.98, 0.0), (u0, 2.62, 2.9), (u0 + 6.2 / 9, 2.62, 2.9), (u0 + 6.2 / 9, 2.98, 0.0)]
            q.k.quad(*f, (cor, 'White')[j % 2])
            q.k.quad(*[(a, h - 0.05, e) for a, h, e in f[::-1]], (cor, 'White')[j % 2])
            q.k.quad((u0, 2.57, 2.9), (u0 + 6.2 / 9, 2.57, 2.9), (u0 + 6.2 / 9, 2.62, 2.9), (u0, 2.62, 2.9), 'White')
            if j in (0, 8):
                k_, s_ = u0 if j == 0 else u0 + 6.2 / 9, 1 if j == 0 else -1
                q.k.quad(*[(k_, 2.98, 0.0), (k_, 2.93, 0.0), (k_, 2.57, 2.9), (k_, 2.62, 2.9)][::s_], 'White')
    depois(c, frente)
    for u in (-2.0, 2.0): o.excecao('VAO', *[q for q in c.mundo(u, 3.0, 1.45)], 1.2, 'toldo da varanda embaixo da empena, aberto dos lados')
    d.poe('com_espreguicadeira', -2.2, 1.4, 0, semente=i)
    d.poe('com_jardineira', 2.6, 2.35, 180, semente=i)
    s.poe('bl_cama_redonda', 1.68, -2.72, -90, semente=i)
    s.poe('com_tapete', -0.9, -2.7, 90, semente=(1, 0, 2)[i])
    s.encosta('rack_tv', 'o', -4.2, semente=i % 2)
    s.poe('poltrona_sala', -2.3, -1.0, 130, semente=i)
    if i != 1: s.luz(0, 3.6, -2.8, 'PlasterCream', 9, 2.0)
    else: s.luz(0, 3.6, -2.8, 'TorchGlow', 9, 2.0)
    b.encosta('com_vaso', 'o', -6.3, semente=i)
    b.encosta('com_pia', 's', -2.45, semente=i)
    b.encosta('com_espelho', 's', -2.45, y=1.2)
    b.canto('com_box', 'sl', 's', semente=1)
    b.luz(-1.5, 2.5, -7.0, 'Flash', 5.5, 1.4)
    k.encosta('fogao_gas', 's', 0.65, semente=i)
    k.encosta('geladeira_cidade', 's', 1.33, semente=i)
    k.encosta('pia_cozinha', 's', 2.32, semente=i)
    k.luz(1.6, 2.5, -7.0, 'TorchGlow', 5.5, 1.4)
    s.saque(0.0, -3.9, 'Bedroom')
    k.saque(1.9, -6.6, 'Kitchen')
    s.caixa_saque(('roupas', 'farmacia', 'vila')[i], 'o', -2.65)
    if i != 1: s.posto(-0.9, -1.5, 0, ('guarda', '', 'convidado')[i])


def chale_b(o, nome, x, z, yaw, i):
    base, banda, sala_, cor = (('bl_celeste', 'bl_branco', 'ch_celeste', 'LabTeal'), ('bl_rosa', 'bl_branco', 'ch_rosa', 'ClothPink'), ('bl_menta', 'bl_branco', 'ch_menta', 'PaintGreen'))[i]
    c = o.corpo(nome, x, z, yaw, fora=[(0.55, 'bl_pastilha'), (3.2, banda), (None, base)], te=0.3, moderno=True, cor_soco='White')
    s = c.sala('sala', -3.2, 3.2, -5.4, -0.3, 0.2, 2.9, piso='bl_terrazzo', parede=sala_, teto='White')
    b = c.sala('banho', -3.2, 0.2, -8.4, -5.7, 0.2, 2.9, piso='bl_mar', parede='ch_banho', teto='White')
    k = c.sala('copa', 0.5, 3.2, -8.4, -5.7, 0.2, 2.9, piso='bl_mar', parede='ch_cozinha', teto='White')
    q = c.sala('quarto', -3.2, 3.2, -8.4, -4.0, 3.6, 2.8, piso='bl_peach', parede=sala_, teto='White')
    t = c.sala('terraco', -3.5, 3.5, -3.7, 0.0, 3.6, ceu=True, piso='bl_deque')
    p = c.sala('patamar', 3.5, 5.36, -3.7, -1.9, 3.6, ceu=True, piso='bl_deque', laje=0.3)
    d = c.sala('frente', -3.5, 3.5, 0.0, 2.4, 0.2, ceu=True, piso='bl_deque', fundo=0.8)
    c.escada('fora', 'patamar', 4.43, 3.55, 's', 1.62, material='concreto', guarda='navio')
    c.parapeito(t, 1.0, 0.16, cor='White')
    c.parapeito(p, 1.0, 0.16, cor='White')
    c.porta('sala', 'frente', 'n', -0.9, 2.0, 2.5, folha=cor, **br)
    c.janela('sala', 'n', 1.9, 1.8, 1.5, 0.9, **br)
    for l in 'ol': c.janela('sala', l, -2.8, 1.7, 1.4, 0.9, **br)
    c.porta('sala', 'banho', 's', -1.4, 1.2, 2.4, folha='White', **br)
    c.abre('sala', 'copa', 's', 1.28, 1.4, 2.4, 'vao')
    c.porta('copa', 'fora', 'l', -6.9, 1.2, 2.4, folha=cor, **br)
    c.janela('banho', 'o', -7.0, 0.9, 0.9, 1.6, 'janela_arco', flecha=0.45, **br)
    c.janela('copa', 's', 2.5, 1.0, 1.0, 1.3, **br)
    c.porta('quarto', 'terraco', 'n', 1.4, 2.0, 2.4, folha=cor, **br)
    c.janela('quarto', 'n', -1.6, 2.0, 1.5, 0.8, **br)
    c.janela('quarto', 's', 1.5, 1.8, 1.3, 1.05, **br)
    for l in 'ol': c.janela('quarto', l, -6.2, 1.1, 1.1, 1.1, 'janela_arco', flecha=0.55, **br)
    c.solido(-3.75, 3.75, -8.95, -3.4, 6.9, 7.12, 'White', fora=True)
    friso80(c, (-3.2, 3.2, -8.4, -0.3), 3.55, (cor, 'White'), 0.12, 0.05)
    friso80(c, (-3.2, 3.2, -8.4, -4.0), 6.88, (cor, 'White'), 0.12, 0.05)
    c.soco(-3.2, 3.2, -8.4, -0.3, y1=0.18, sai=0.05)

    def frente(g):
        prisma_(g, [(-3.47, -0.12), (3.47, -0.12), (3.47, 1.4), (2.6, 2.3), (-2.6, 2.3), (-3.47, 1.4)], 2.95, 3.15, 'White', cor, True, 'k', True)
        for u in (-3.0, 3.0):
            g.k.tube((u, 0.2, 1.55), (u, 2.96, 1.55), 0.09, sides=9, color='White')
            g.solido(u - 0.08, 0.2, 1.47, u + 0.08, 2.96, 1.63)
        with g.frame(-1.6, 6.0, -3.68, 0): escrita(g, ('CHALÉ LUA', 'CHALÉ CONCHA', 'CHALÉ ONDA')[i], 0, 0.32, 0.03, 0, 0.3, cor, 'k', 2.8)
        g.marca('luz', 'TorchGlow', 0, 2.6, 1.8, 0, 8, 1.6, 1.5)
        g.marca('luz', 'TorchGlow', 0, 5.8, -2.0, 0, 8, 1.4, 1.5)
        for s_ in (-1, 1):
            g.solido(s_ * 1.6 - 0.05, 7.1, -6.9, s_ * 1.6 + 0.05, 7.9, -6.8)
        desenha(g, 'com_caixa_dagua', -1.4, 7.12, -6.8, 0, 0)
        desenha(g, 'com_antena', 1.8, 7.12, -6.6, 0, 0)
    depois(c, frente)
    s.encosta('sofa_sala', 'o', -2.8, semente=i)
    s.poe('com_tapete', -0.7, -2.8, 90, semente=(1, 0, 2)[i])
    s.poe('mesa_centro', -1.0, -2.8, 90)
    s.encosta('rack_tv', 'l', -4.5, semente=i % 2)
    m = s.poe('com_mesa_bar', 2.2, -1.35, semente=i % 2)
    volta(s, m, 'e', 'com_cadeira', semente=i)
    lustra(s, ((-0.4, -2.8),), 'com_globo')
    s.saque(0.6, -4.4, 'Living')
    b.encosta('com_vaso', 'o', -6.3, semente=i)
    b.encosta('com_pia', 's', -2.7, semente=i)
    b.encosta('com_espelho', 's', -2.7, y=1.2)
    b.canto('com_box', 'sl', 's', semente=1)
    lustra(b, ((-1.5, -7.0),), alcance=5, forca=1.4)
    k.encosta('fogao_gas', 's', 0.85, semente=i)
    k.encosta('geladeira_cidade', 's', 1.53, semente=i + 1)
    k.encosta('pia_cozinha', 's', 2.52, semente=i)
    lustra(k, ((1.8, -7.0),), alcance=5, forca=1.4)
    k.saque(2.2, -6.5, 'Kitchen')
    q.poe('bl_cama_redonda', -1.5, -7.05, 0, semente=(i + 1) % 3)
    q.encosta('comoda', 's', 1.5)
    o.caixa(q, ('vila', 'roupas', 'farmacia')[i], 2.7, -7.2, -90)
    lustra(q, ((0, -6.0),))
    q.saque(0.6, -4.9, 'Bedroom')
    if i == 1: t.poe('bl_jacuzzi', -2.0, -1.7)
    else: t.poe('com_espreguicadeira', -2.4, -1.9, 0, semente=i)
    t.poe('com_mesa_bar', 1.6, -1.2, semente=i % 2)
    t.saque(0.4, -2.2, 'Outdoor')
    if i != 2: t.posto(0.0, -1.0, 0, 'guarda')
    d.poe('com_jardineira', 2.4, 0.4, 0, semente=i)
