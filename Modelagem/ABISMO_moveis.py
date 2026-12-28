from ABISMO_marcenaria import *
import ZM_props, ZM_molde

capas = ('CastleBanner', 'ClothNavy', 'PaintGreen', 'Leather', 'CastleRoof', 'TimberRedDark', 'ClothBrown', 'DeepBlue', 'CastleBannerDark', 'KhakiDark')


def mer(b, nome, x, y, z, yaw=0, seed=0, **op):
    ZM_props.usar(b.m, b.mg, b.mv, b.mc)
    return ZM_molde.catalogo[nome](x, y, z, yaw, seed, **op)


def mer_linha(b, nome, pontos, seed=0, **op):
    ZM_props.usar(b.m, b.mg, b.mv, b.mc)
    return ZM_molde.catalogo[nome](pontos, seed, **op)


def tampo(k, x0, x1, y, z0, z1, esp=0.06, n=4, cores=('WoodLight', 'PlankDark', 'WoodDark'), eixo='x', rng=None):
    rng = rng or random.Random(3)
    for i in range(n):
        if eixo == 'x': a, c, d, e = x0 + rng.uniform(-0.012, 0.012), x1 + rng.uniform(-0.012, 0.012), z0 + (z1 - z0) * i / n + 0.003, z0 + (z1 - z0) * (i + 1) / n - 0.003
        else: a, c, d, e = x0 + (x1 - x0) * i / n + 0.003, x0 + (x1 - x0) * (i + 1) / n - 0.003, z0 + rng.uniform(-0.012, 0.012), z1 + rng.uniform(-0.012, 0.012)
        k.quina(a, y - esp, d, c, y - rng.uniform(0.0, 0.004), e, cores[i % len(cores)] if i % 3 else cores[0], ch=0.011, eixo=0 if eixo == 'x' else 2)


def caneco(b, x, y, z, cor='HollowSteel', s=1.0, taca=False, tomba=0):
    with b.frame(x, y + (0.047 * s if tomba else 0), z, tomba * 3, tomba, 0, s):
        k = b.m
        if taca:
            k.torneia([(0.036, 0), (0.01, 0.022), (0.008, 0.05), (0.016, 0.068), (0.01, 0.082), (0.042, 0.13), (0.041, 0.17), (0.034, 0.17), (0.031, 0.13)], cor, 6, tampas=(True, False), liso=False)
            k.pol([(math.cos(-math.tau * (i + 0.5) / 6) * 0.0312, 0.131, math.sin(-math.tau * (i + 0.5) / 6) * 0.0312) for i in range(6)], 'CastleBannerDark')
            return
        madeira = cor.startswith(('Wood', 'Plank', 'Bark'))
        if madeira:
            k.torneia([(0.044, 0.0), (0.047, 0.006), (0.045, 0.122), (0.039, 0.122), (0.038, 0.012)], lambda i, q: cor if q % 2 else tom(cor), 10, tampas=(True, True), liso=False)
            for h in (0.026, 0.098): k.torneia([(0.0466, h - 0.007), (0.0492, h - 0.005), (0.0492, h + 0.005), (0.0466, h + 0.007)], 'MetalDark', 10, tampas=(False, False), liso=False)
        else: k.torneia([(0.05, 0.0), (0.052, 0.008), (0.044, 0.017), (0.042, 0.1), (0.047, 0.112), (0.047, 0.124), (0.04, 0.124), (0.038, 0.017)], cor, 10, tampas=(True, True), liso=False)
        k.pol([(math.cos(-math.tau * (i + 0.5) / 10) * 0.0383, 0.098, math.sin(-math.tau * (i + 0.5) / 10) * 0.0383) for i in range(10)], 'Soot' if tomba else 'Leather')
        k.path([(0.041, 0.104, 0), (0.07, 0.107, 0), (0.085, 0.09, 0), (0.086, 0.052, 0), (0.071, 0.031, 0), (0.043, 0.028, 0)], 0.0078, 5, 'MetalDark' if madeira else cor, (True, True), False)


def prato(b, x, y, z, cor='CastleStoneLight', comida=True, seed=1):
    rng = random.Random(seed)
    b.m.torneia([(0.08, 0), (0.143, 0.02), (0.13, 0.024), (0.088, 0.011)], cor, 7, (x, y, z), liso=False)
    if comida: quitute(b, x, y + 0.011, z, rng.choice(('pao', 'queijo', 'coxa', 'fruta')), rng.uniform(0, 360), 0.9)


def jarro(b, x, y, z, cor='RoofTileDark', s=1.0, alca=True, camada='m'):
    with b.frame(x, y, z, 0, 0, 0, s):
        k = getattr(b, camada)
        k.torneia([(0.072, 0), (0.124, 0.1), (0.127, 0.16), (0.1, 0.23), (0.05, 0.295), (0.07, 0.345), (0.055, 0.345), (0.044, 0.31)], lambda i, q: tom(cor) if i == 2 else cor, 7, tampas=(True, False))
        k.pol([(math.cos(-math.tau * (i + 0.5) / 7) * 0.0445, 0.311, math.sin(-math.tau * (i + 0.5) / 7) * 0.0445) for i in range(7)], 'Soot')
        if alca: k.path([(0.05, 0.322, 0), (0.12, 0.33, 0), (0.158, 0.27, 0), (0.112, 0.18, 0)], (0.013, 0.016, 0.015, 0.012), 4, cor, (False, False), smooth=False)


def mesa_longa(b, x, y, z, yaw=0, comp=4.0, larg=1.1, posta=True, seed=1, h=0.8, toalha=None, escura=False):
    rng = random.Random(seed)
    cores = ('WoodDark', 'RoofShingleDark', 'PlankDark') if escura else ('WoodLight', 'PlankDark', 'WoodLight')
    pe = 'RoofShingleDark' if escura else 'WoodDark'
    with b.frame(x, y, z, yaw):
        k = b.m
        tampo(k, -comp / 2 + 0.11, comp / 2 - 0.11, h, -larg / 2, larg / 2, 0.06, 4, cores, 'x', rng)
        for s in (-1, 1):
            k.quina(s * (comp / 2 - 0.055) - 0.055, h - 0.066, -larg / 2 - 0.012, s * (comp / 2 - 0.055) + 0.055, h + 0.003, larg / 2 + 0.012, pe, ch=0.012)
        n = max(2, round(comp / 2.4))
        for i in range(n):
            u = -comp / 2 + 0.5 + (comp - 1.0) * i / (n - 1)
            k.quina(u - 0.065, 0, -larg * 0.42, u + 0.065, 0.085, larg * 0.42, pe, sem='b', ch=0.018, eixo=2)
            k.quina(u - 0.05, h - 0.145, -larg * 0.4, u + 0.05, h - 0.062, larg * 0.4, pe, ch=0.014, eixo=2)
            perfil = [(-0.15, 0.08), (0.15, 0.08), (0.085, 0.22), (0.07, 0.42), (0.1, h - 0.2), (0.17, h - 0.14), (-0.17, h - 0.14), (-0.1, h - 0.2), (-0.07, 0.42), (-0.085, 0.22)]
            with b.frame(u, 0, 0, 90): k.chapa(perfil, -0.038, 0.038, cores[0], pe)
        k.quina(-comp / 2 + 0.36, 0.3, -0.032, comp / 2 - 0.36, 0.4, 0.032, pe, ch=0.01, eixo=0)
        for s in (-1, 1): k.quina(s * (comp / 2 - 0.42) - 0.014, 0.25, -0.02, s * (comp / 2 - 0.42) + 0.014, 0.45, 0.02, cores[0], ch=0.004)
        if toalha:
            y0, a, e = h + 0.007, larg * 0.24, 0.008
            L = comp / 2 + 0.014
            k.quina(-L, y0, -a, L, y0 + e, a, toalha, ch=0.002, eixo=0)
            for s in (-1, 1):
                k.quina(-L, y0 + e - 0.001, s * (a - 0.045) - 0.012, L, y0 + e + 0.004, s * (a - 0.045) + 0.012, 'AgedGold', sem='b', ch=0.001, eixo=0)
                with b.frame(s * (L + 0.003), 0, 0, 90 * s): k.chapa([(-a, y0 + e), (a, y0 + e), (a, h - 0.2), (0, h - 0.33), (-a, h - 0.2)], -0.004, 0.005, toalha)
                with b.frame(s * (L + 0.003), 0, 0, 90 * s):
                    k.chapa([(-a, h - 0.17), (0, h - 0.3), (a, h - 0.17), (a, h - 0.2), (0, h - 0.33), (-a, h - 0.2)][:3] + [(a, h - 0.2), (0, h - 0.33), (-a, h - 0.2)], 0.0052, 0.0095, 'AgedGold')
                    k.blob((0, h - 0.355, 0), 0.026, 'AgedGold', 0)
        alt = h + (0.016 if toalha else 0.001)
        if posta:
            passo = 0.72
            m = max(1, int((comp - 0.4) / passo))
            for i in range(m):
                for s in (-1, 1):
                    if rng.random() < 0.4: continue
                    u = -comp / 2 + 0.4 + (comp - 0.8) * (i + 0.5) / m
                    prato(b, u + rng.uniform(-0.04, 0.04), h + 0.0005, s * larg * 0.355, rng.choice(('CastleStoneLight', 'WoodLight', 'HollowSteel')), rng.random() < 0.5, seed + i)
                    if rng.random() < 0.55: caneco(b, u + 0.21, h + 0.0005, s * larg * 0.36, rng.choice(('HollowSteel', 'AgedGold', 'WoodDark')), 1.0, rng.random() < 0.4, 90 if rng.random() < 0.15 else 0)
            for i in range(max(1, round(comp / 2.4))):
                u = -comp / 2 + comp * (i + 0.5) / max(1, round(comp / 2.4))
                castical(b, u, alt, 0, 3)
                jarro(b, u + 0.42, alt, 0.03, rng.choice(('RoofTileDark', 'HollowSteelDark')), 0.85)
        b.solido(-comp / 2, 0, -larg / 2, comp / 2, h, larg / 2)


def banco(b, x, y, z, yaw=0, comp=3.6, h=0.46, cor='PlankDark', tomba=False):
    with b.frame(x, y + (0.172 if tomba else 0), z, yaw, 0 if not tomba else 88):
        k = b.m
        for s in (-1, 1): k.quina(-comp / 2, h - 0.052, s * 0.087 - 0.084, comp / 2, h, s * 0.087 + 0.084, cor if s > 0 else 'WoodDark', ch=0.012, eixo=0)
        n = max(2, round(comp / 2.0))
        for i in range(n):
            u = -comp / 2 + 0.32 + (comp - 0.64) * i / (n - 1)
            k.quina(u - 0.07, h - 0.1, -0.15, u + 0.07, h - 0.05, 0.15, 'WoodDark', ch=0.01, eixo=2)
            with b.frame(u, 0, 0, 90): k.chapa([(-0.16, 0), (-0.07, 0), (0, 0.09), (0.07, 0), (0.16, 0), (0.115, h - 0.098), (-0.115, h - 0.098)], -0.027, 0.027, 'WoodDark')
        k.quina(-comp / 2 + 0.2, 0.17, -0.022, comp / 2 - 0.2, 0.235, 0.022, cor, ch=0.007, eixo=0)
        if not tomba: b.solido(-comp / 2, 0, -0.17, comp / 2, h, 0.17)


def cadeira(b, x, y, z, yaw=0, cor='WoodDark', almofada=None, alta=False, bracos=False, tomba=False, h=0.47, s=1.0):
    with b.frame(x, y + (0.245 * s if tomba else 0), z, yaw, -82 if tomba else 0, 0, s):
        k = b.m
        topo = 1.35 if alta else 0.98
        claro = 'WoodLight' if cor != 'WoodLight' else 'PlankLight'
        for sx in (-1, 1):
            k.rings([[(sx * 0.21 + q[0] * r, yy, 0.198 + q[1] * r) for q in ((-1, -1), (-1, 1), (1, 1), (1, -1))] for r, yy in ((0.019, 0.0), (0.028, 0.2), (0.022, 0.23), (0.028, 0.26), (0.028, h - 0.045))], cor, (True, False))
            k.quina(sx * 0.21 - 0.027, 0, -0.225, sx * 0.21 + 0.027, topo, -0.172, cor, sem='b', ch=0.008)
            k.torneia([(0.012, 0), (0.03, 0.02), (0.034, 0.045), (0.018, 0.07), (0.002, 0.084)], 'AgedGold' if alta else cor, 6, (sx * 0.21, topo - 0.003, -0.198), liso=False)
            k.quina(sx * 0.21 - 0.013, 0.13, -0.18, sx * 0.21 + 0.013, 0.165, 0.18, cor, sem='tf', ch=0.005, eixo=2)
            if bracos:
                k.quina(sx * 0.232 - 0.032, h + 0.2, -0.2, sx * 0.232 + 0.032, h + 0.24, 0.25, cor, ch=0.012, eixo=2)
                k.torneia([(0.018, 0), (0.024, 0.05), (0.015, 0.075), (0.022, 0.12), (0.018, 0.202)], cor, 6, (sx * 0.228, h - 0.002, 0.2), tampas=(False, False), liso=False)
                k.torneia([(0.004, -0.036), (0.036, -0.034), (0.036, 0.034), (0.004, 0.036)], cor, 8, (sx * 0.232, h + 0.213, 0.252), 'x', liso=False)
        k.quina(-0.013 - 0.18, 0.13, -0.013, 0.193, 0.163, 0.013, cor, sem='ed', ch=0.005, eixo=0)
        k.quina(-0.25, h - 0.045, -0.235, 0.25, h, 0.25, claro if not almofada else cor, ch=0.012, eixo=0)
        for zz in (-0.198, 0.2): k.quina(-0.185, h - 0.1, zz - 0.012, 0.185, h - 0.043, zz + 0.012, cor, sem='edc', ch=0.004, eixo=0)
        if alta or almofada:
            base = h + 0.11
            k.quina(-0.19, topo - 0.1, -0.218, 0.19, topo - 0.03, -0.178, cor, sem='ed', ch=0.008, eixo=0)
            k.chapa([(-0.13, topo - 0.035), (0.13, topo - 0.035), (0.075, topo + 0.03), (0, topo + 0.065), (-0.075, topo + 0.03)], -0.21, -0.184, cor)
            k.quina(-0.19, base - 0.04, -0.215, 0.19, base, -0.18, cor, sem='ed', ch=0.006, eixo=0)
            k.box((0, (base + topo - 0.1) / 2, -0.195), (0.372, topo - 0.1 - base, 0.05), almofada or claro, bevel=0.014)
            for sx in (-1, 1):
                for i in range(4 if alta else 2): k.cravo(sx * 0.165, base + 0.05 + (topo - 0.2 - base) * i / (3 if alta else 1), -0.17, 0.011, 0.007, 'z', cor='AgedGold')
        else:
            for i, (yy, a) in enumerate(((h + 0.13, 0.03), (h + 0.26, 0.03), (h + 0.4, 0.045))): k.rings([[(u, yy + dy, -0.198 - 0.03 * (1 - (u / 0.19) ** 2) + dz) for dy, dz in ((-a, -0.009), (-a, 0.009), (a, 0.009), (a, -0.009))] for u in (-0.19, -0.07, 0.07, 0.19)], claro, (False, False))
        if almofada: k.box((0, h + 0.032, 0.008), (0.43, 0.068, 0.42), almofada, bevel=0.026)
        if not tomba: b.casco([(sx * 0.24, yy, zz) for sx in (-1, 1) for yy, zz in ((0, 0.24), (0, -0.23), (h, 0.24), (topo - 0.1, -0.23), (topo - 0.1, -0.17))])


def banqueta(b, x, y, z, h=0.45, cor='WoodLight', seed=1):
    k = b.m
    k.torneia([(0.165, h - 0.052), (0.19, h - 0.038), (0.19, h - 0.012), (0.178, h), (0.12, h - 0.005)], cor, 11, (x, y, z), liso=False)
    p = lambda i, t: (x + math.cos(math.tau * i / 3 + seed) * (0.175 - 0.07 * t), y + (h - 0.05) * t, z + math.sin(math.tau * i / 3 + seed) * (0.175 - 0.07 * t))
    for i in range(3):
        k.path([p(i, 0), p(i, 0.35), p(i, 0.42), p(i, 1.02)], (0.017, 0.026, 0.021, 0.026), 6, 'WoodDark', (True, False), False)
        k.viga(p(i, 0.36), p(i + 1, 0.36), 0.018, 0.022, 'WoodDark', sem='tf')


def trono(b, x, y, z, yaw=0, s=1.0, cor='CastleStoneLight', ouro='AgedGold', pano='CastleBanner', cristal='LumeCyan', degraus=3, larg=5.0):
    with b.frame(x, y, z, yaw, 0, 0, s):
        for i in range(degraus):
            f = (degraus - i) * 0.55
            y0, y1 = i * 0.2, (i + 1) * 0.2
            b.k.tijolo(-larg / 2 - f + 0.03, y0, -1.3, larg / 2 + f - 0.03, y1 - 0.055, 1.3 + f - 0.03, 'CastleStone', sem='bc')
            b.k.quina(-larg / 2 - f, y1 - 0.055, -1.3, larg / 2 + f, y1, 1.3 + f, 'CastleStoneLight', ch=0.016, eixo=0)
            b.solido(-larg / 2 - f, i * 0.2, -1.3, larg / 2 + f, (i + 1) * 0.2, 1.3 + f)
        alto = degraus * 0.2
        tapete_l = 0.62
        for i in range(degraus):
            f = (degraus - i) * 0.55
            z1 = 1.3 + f
            b.m.quina(-tapete_l, i * 0.2 + 0.2, (1.3 + f - 0.55 if i < degraus - 1 else 0.3), tapete_l, i * 0.2 + 0.212, z1 + 0.012, pano, sem='b', ch=0.003, eixo=0)
            b.m.quina(-tapete_l, i * 0.2 - (0.0 if i else 0), z1 + 0.0005, tapete_l, i * 0.2 + 0.2, z1 + 0.012, pano, sem='bct', ch=0.003, eixo=0)
            for g in (-1, 1): b.m.quina(g * (tapete_l - 0.05) - 0.022, i * 0.2 + 0.211, (1.3 + f - 0.54 if i < degraus - 1 else 0.32), g * (tapete_l - 0.05) + 0.022, i * 0.2 + 0.217, z1 + 0.008, ouro, sem='b', ch=0.002, eixo=2)
        with b.frame(0, alto, -0.3):
            k = b.k
            k.quina(-0.78, 0, -0.62, 0.78, 0.13, 0.66, 'CastleStone', sem='b', ch=0.022, eixo=0)
            k.quina(-0.72, 0.13, -0.6, 0.72, 0.25, 0.6, 'CastleStone', sem='b', ch=0.02, eixo=0)
            k.tijolo(-0.6, 0.25, -0.5, 0.6, 0.62, 0.5, cor, sem='b')
            b.m.box((0, 0.67, 0.02), (1.0, 0.13, 0.96), pano, bevel=0.045)
            for sx in (-1, 1):
                b.m.cravo(sx * 0.42, 0.67, 0.5, 0.03, 0.02, 'z', cor=ouro)
                k.quina(sx * 0.64 - 0.12, 0.25, -0.5, sx * 0.64 + 0.12, 1.05, 0.52, cor, sem='bc', ch=0.018, eixo=1)
                b.d.quina(sx * 0.64 - 0.16, 1.045, -0.49, sx * 0.64 + 0.16, 1.14, 0.56, ouro, ch=0.026, eixo=2)
                b.d.torneia([(0.06, -0.2), (0.125, -0.18), (0.14, -0.15), (0.14, 0.15), (0.125, 0.18), (0.06, 0.2)], ouro, 10, (sx * 0.64, 1.07, 0.56), 'x', liso=False)
                for g in (-1, 1): b.d.torneia([(0.05, 0.2), (0.05, 0.215), (0.02, 0.23)] if g > 0 else [(0.02, -0.23), (0.05, -0.215), (0.05, -0.2)], 'CastleBanner', 6, (sx * 0.64, 1.07, 0.56), 'x', liso=False)
                b.d.chapa([(sx * 0.64 - 0.085, 0.32), (sx * 0.64 + 0.085, 0.32), (sx * 0.64 + 0.085, 0.84), (sx * 0.64, 0.94), (sx * 0.64 - 0.085, 0.84)], 0.51, 0.545, ouro, ch=0.012)
                b.d.quina(sx * 0.64 - 0.15, 0.25, 0.48, sx * 0.64 + 0.15, 0.31, 0.6, ouro, sem='b', ch=0.014, eixo=0)
            costas = [(-0.72, 0.24), (0.72, 0.24), (0.78, 2.3), (0.46, 2.75), (0, 3.35), (-0.46, 2.75), (-0.78, 2.3)]
            k.chapa(costas, -0.62, -0.32, cor, 'CastleStone', 0.03)
            miolo = [(-0.52, 0.7), (0.52, 0.7), (0.57, 2.24), (0.33, 2.6), (0, 3.02), (-0.33, 2.6), (-0.57, 2.24)]
            b.d.chapa(miolo, -0.33, -0.285, ouro, ch=0.018)
            b.m.chapa([(u * 0.84, (v - 1.75) * 0.9 + 1.75) for u, v in miolo], -0.3, -0.258, pano, ch=0.024)
            for u, v in ((-0.3, 1.2), (0.3, 1.2), (-0.3, 2.2), (0.3, 2.2), (0, 1.05)): b.m.cravo(u, v, -0.259, 0.028, 0.012, 'z', cor=ouro)
            emblema_lume(b.m, 0, 1.75, -0.251, 0.36, ouro)
            for sx in (-1, 1):
                b.d.quina(sx * 0.73 - 0.07, 0.25, -0.66, sx * 0.73 + 0.07, 2.32, -0.28, ouro, sem='b', ch=0.022, eixo=1)
                b.d.torneia([(0.1, 0), (0.12, 0.03), (0.08, 0.07), (0.1, 0.12), (0.004, 0.22)], ouro, 6, (sx * 0.73, 2.31, -0.46), liso=False)
            for i, (u, v, c, g) in enumerate(() if not cristal else ((-0.7, 1.75, 1.75, -20), (-0.44, 2.2, 1.95, -10), (0, 2.6, 2.5, 0), (0.44, 2.2, 1.95, 10), (0.7, 1.75, 1.75, 20))):
                with b.frame(u, v, -0.68, 0, 0, -g):
                    cristal_ponta(b.c, 0, 0, 0, 0.14, c * 0.86, 'LumeBlue' if i % 2 else 'VeilBlue', i)
                    cristal_ponta(b.g, 0.06, 0.05, 0.05, 0.05, c * 0.62, cristal, i + 9)
            if cristal: b.d.quina(-0.7, 1.7, -0.86, 0.7, 1.9, -0.6, 'CastleStone', ch=0.04, eixo=0)
            b.casco([(u, v, zz) for u, v in costas for zz in (-0.62, -0.32)])
            b.solido(-0.78, 0, -0.5, 0.78, 0.66, 0.6)


def cristal_ponta(k, x, y, z, r, h, cor, seed=1, n=5, base=0.75):
    rng = random.Random(seed)
    t = rng.random() * math.tau
    anel = lambda raio, yy: [(x + math.cos(t + math.tau * i / n) * raio, yy, z + math.sin(t + math.tau * i / n) * raio) for i in range(n)]
    a, c, topo = anel(r * base, y), anel(r, y + h * 0.42), (x + rng.uniform(-0.3, 0.3) * r, y + h, z + rng.uniform(-0.3, 0.3) * r)
    for i in range(n):
        j = (i + 1) % n
        k.quad(a[j], a[i], c[i], c[j], cor)
        k.tri(c[j], c[i], topo, cor)


def castical(b, x, y, z, bracos=3, s=1.0, alto=False, aceso=True, alcance=0.0, cor='AgedGold'):
    with b.frame(x, y, z, 0, 0, 0, s):
        k = b.m
        h = 1.45 if alto else 0.3
        if alto:
            for i in range(3):
                a = math.tau * i / 3 + 0.5
                k.path([(math.cos(a) * 0.03, 0.16, math.sin(a) * 0.03), (math.cos(a) * 0.12, 0.13, math.sin(a) * 0.12), (math.cos(a) * 0.17, 0.03, math.sin(a) * 0.17), (math.cos(a) * 0.23, 0.014, math.sin(a) * 0.23)], (0.02, 0.018, 0.016, 0.013), 4, cor, smooth=False)
            k.torneia([(0.012, 0.1), (0.045, 0.13), (0.045, 0.17), (0.024, 0.2), (0.022, 0.62), (0.045, 0.66), (0.045, 0.7), (0.022, 0.74), (0.02, h - 0.34), (0.045, h - 0.31), (0.045, h - 0.27), (0.02, h - 0.24), (0.018, h + 0.1)], cor, 6, liso=False)
        else: k.torneia([(0.088, 0), (0.08, 0.016), (0.015, 0.045), (0.028, 0.12), (0.012, h - 0.004 if bracos < 3 else h + 0.03)], cor, 5, liso=False)
        pontas = [(0, h)] if bracos < 3 else [(-0.13, h - 0.02), (0, h + 0.03), (0.13, h - 0.02)] if not alto else [(-0.3, h), (-0.15, h + 0.06), (0, h + 0.1), (0.15, h + 0.06), (0.3, h)]
        for u, v in pontas:
            if u == 0: continue
            e, f = (h - 0.29, 0.02) if alto else (0.122, 0.0105)
            k.path([(0, e, 0), (u * 0.55, e - (0.02 if alto else 0.012) + abs(u) * 0.1, 0), (u * 0.94, e + (v - e) * 0.42, 0), (u, v + 0.004, 0)], (f, f, f * 0.9, f * 0.8), 3, cor, (False, False), smooth=False)
        q = 1.45 if alto else 1.0
        for u, v in pontas:
            k.torneia([(0.01 * q, -0.004), (0.037 * q, 0.014), (0.026 * q, 0.02)], cor, 4, (u, v, 0), liso=False)
            k.torneia([(0.018 * q, 0.012), (0.017 * q, 0.148 * q)], 'MushroomCream', 4, (u, v, 0), tampas=(False, True), liso=False)
            if aceso: chama_vela(b, u, v + 0.148 * q, 0, q, 'mg', 'm')
        if aceso and alcance > 0: luz(b, 0, h + 0.35, 0.05, 'TorchGlow', alcance, 1.5, 0.14, 1.7)
        if alto: b.casco([(math.cos(math.tau * i / 6) * 0.12, yy, math.sin(math.tau * i / 6) * 0.12) for i in range(6) for yy in (0, h)])


def cama(b, x, y, z, yaw=0, w=1.1, cor='ClothBrown', dossel=False, rica=False, desfeita=False, seed=1):
    with b.frame(x, y, z, yaw):
        k, L = b.m, 2.1
        mad, claro = 'WoodDark', 'PlankDark'
        for sx in (-1, 1):
            for zz in (-L / 2, L / 2):
                topo = 2.45 if dossel else 0.95 if zz < 0 else 0.6
                k.torneia([(0.04, 0), (0.052, 0.03), (0.036, 0.07), (0.052, 0.13), (0.052, 0.2)], mad, 6, (sx * w / 2, 0, zz), tampas=(True, False), liso=False)
                k.quina(sx * w / 2 - 0.05, 0.19, zz - 0.05, sx * w / 2 + 0.05, min(topo, 0.95), zz + 0.05, mad, ch=0.013, eixo=1)
                if dossel: k.torneia([(0.034, 0.94), (0.05, 0.98), (0.034, 1.04), (0.03, 1.5), (0.046, 1.55), (0.046, 1.6), (0.03, 1.66), (0.034, 2.3), (0.048, 2.41)], mad, 7, (sx * w / 2, 0, zz), tampas=(False, False), liso=False)
                else: k.torneia([(0.02, 0), (0.042, 0.018), (0.042, 0.045), (0.022, 0.07), (0.002, 0.082)], mad, 6, (sx * w / 2, topo - 0.004, zz), liso=False)
            k.quina(sx * w / 2 - 0.028, 0.2, -L / 2 + 0.03, sx * w / 2 + 0.028, 0.42, L / 2 - 0.03, mad, sem='tf', ch=0.01, eixo=2)
        ht = 1.2 if rica else 0.86
        for zz, topo, base in ((-L / 2, ht, 0.24), (L / 2, 0.52, 0.2)):
            k.quina(-w / 2 + 0.03, base, zz - 0.016, w / 2 - 0.03, topo - 0.05, zz + 0.016, claro, sem='ed', ch=0.004, eixo=0)
            k.quina(-w / 2 + 0.03, topo - 0.07, zz - 0.034, w / 2 - 0.03, topo, zz + 0.034, mad, sem='ed', ch=0.012, eixo=0)
            m = max(2, round(w / 0.42))
            for i in range(m + 1):
                u = -w / 2 + 0.09 + (w - 0.18) * i / m
                k.quina(u - 0.03, base + 0.03, zz - 0.026, u + 0.03, topo - 0.068, zz + 0.026, mad, sem='bc', ch=0.006, eixo=1)
        k.box((0, 0.44, 0), (w - 0.06, 0.2, L - 0.09), 'ClothWhite', bevel=0.045)
        faixa = 'AgedGold' if rica else 'KhakiLight'
        if desfeita:
            with b.frame(0.06, 0.02, 0.36, 9): manta(k, w * 0.86, L, 0.53, -0.42, 0.42, cor, faixa, 0.1, seed)
            k.box((0.1 - w * 0.1, 0.585, -0.1), (w * 0.72, 0.07, 0.2), cor, (0, 0, 5), 0.026)
        else:
            manta(k, w + 0.02, L, 0.545, -0.36, L / 2 - 0.06, cor, faixa, 0.19, seed)
            k.box((0, 0.572, -0.41), (w + 0.05, 0.05, 0.2), 'ClothWhite', bevel=0.018)
        for sx in ((-0.25, 0.25) if w > 1.4 else (0,)): k.box((sx * w, 0.615, -L / 2 + 0.29), (0.56 if w > 1.4 else 0.66, 0.14, 0.36), 'ClothWhite', (3 if sx >= 0 else -4, -14, 0), 0.05)
        if rica:
            k.chapa([(-0.42, ht - 0.01), (0.42, ht - 0.01), (0.3, ht + 0.12), (0, ht + 0.22), (-0.3, ht + 0.12)], -L / 2 - 0.02, -L / 2 + 0.02, mad)
            escudo(b, 0, 0.98, -L / 2 + 0.045, 0, 0.34, camada='m')
        if dossel:
            for sx in (-1, 1): k.quina(sx * w / 2 - 0.06, 2.4, -L / 2 - 0.07, sx * w / 2 + 0.06, 2.5, L / 2 + 0.07, mad, ch=0.02, eixo=2)
            for zz in (-1, 1): k.quina(-w / 2 + 0.055, 2.405, zz * L / 2 - 0.055, w / 2 - 0.055, 2.495, zz * L / 2 + 0.055, mad, sem='ed', ch=0.02, eixo=0)
            k.quina(-w / 2 + 0.05, 2.43, -L / 2 + 0.05, w / 2 - 0.05, 2.45, L / 2 - 0.05, cor, ch=0.004)
            for g, c, comp in ((0, (0, L / 2 + 0.074), w), (90, (w / 2 + 0.066, 0), L), (270, (-w / 2 - 0.066, 0), L)):
                n = max(4, round(comp / 0.3))
                with b.frame(c[0], 0, c[1], g):
                    pts = [(-comp / 2, 2.45), (comp / 2, 2.45)]
                    for i in range(n, 0, -1):
                        u1, u0 = -comp / 2 + comp * i / n, -comp / 2 + comp * (i - 1) / n
                        pts += [(u1, 2.26), ((u0 + u1) / 2, 2.17)]
                    pts.append((-comp / 2, 2.26))
                    for i in range(n):
                        u0, u1 = -comp / 2 + comp * i / n, -comp / 2 + comp * (i + 1) / n
                        k.chapa([(u0, 2.452), (u1, 2.452), (u1, 2.27), ((u0 + u1) / 2, 2.17), (u0, 2.27)], -0.002, 0.008, cor if i % 2 else tom(cor))
                    k.quina(-comp / 2 - 0.02, 2.425, 0.004, comp / 2 + 0.02, 2.46, 0.022, 'AgedGold', ch=0.005, eixo=0)
            for sx in (-1, 1):
                for zz in (-1, 1):
                    c = (sx * w / 2, zz * (L / 2 - 0.0))
                    def anel(r, yy, q=0.35): return [(c[0] + math.cos(math.tau * i / 8) * r * (1 + (q if i % 2 else -q) * 0.4), yy, c[1] + math.sin(math.tau * i / 8) * r * (1 + (q if i % 2 else -q) * 0.4)) for i in range(8)]
                    k.rings([anel(0.12, 2.42), anel(0.1, 1.7), anel(0.066, 1.12, 0.1), anel(0.1, 0.95), anel(0.12, 0.46)], lambda i, s: cor if s % 2 else tom(cor))
                    k.torneia([(0.062, 1.09), (0.078, 1.1), (0.078, 1.14), (0.062, 1.15)], 'AgedGold', 8, (c[0], 0, c[1]), tampas=(False, False), liso=False)
        b.solido(-w / 2, 0, -L / 2, w / 2, 0.58, L / 2)
        b.solido(-w / 2, 0.5, -L / 2 - 0.05, w / 2, 1.1 if rica else 0.85, -L / 2 + 0.05)


def beliche_quartel(b, x, y, z, yaw=0, cor='CastleBannerDark', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, L, w = b.m, 2.0, 0.95
        for sx in (-1, 1):
            for zz in (-1, 1):
                k.quina(sx * w / 2 - 0.045, 0, zz * L / 2 - 0.045, sx * w / 2 + 0.045, 1.9, zz * L / 2 + 0.045, 'WoodDark', sem='b', ch=0.012)
                k.torneia([(0.058, 0), (0.02, 0.05)], 'WoodDark', 4, (sx * w / 2, 1.896, zz * L / 2), fase=0.0, liso=False)
        for h in (0.4, 1.35):
            for s in (-1, 1):
                k.quina(s * w / 2 - 0.026, h - 0.13, -L / 2 + 0.03, s * w / 2 + 0.026, h, L / 2 - 0.03, 'PlankDark', sem='tf', ch=0.008, eixo=2)
                k.quina(-w / 2 + 0.03, h - 0.12, s * L / 2 - 0.022, w / 2 - 0.03, h - 0.01, s * L / 2 + 0.022, 'PlankDark', sem='ed', ch=0.008, eixo=0)
                k.quina(-w / 2 + 0.03, h + 0.24, s * L / 2 - 0.018, w / 2 - 0.03, h + 0.32, s * L / 2 + 0.018, 'WoodDark', sem='ed', ch=0.007, eixo=0)
                for u in (-0.2, 0.2): k.quina(u - 0.025, h - 0.015, s * L / 2 - 0.011, u + 0.025, h + 0.245, s * L / 2 + 0.011, 'WoodDark', sem='bc', ch=0.004, eixo=1)
            k.quina(-w / 2 + 0.02, h - 0.09, -L / 2 + 0.02, w / 2 - 0.02, h - 0.045, L / 2 - 0.02, 'WoodLight', sem='edtfc', eixo=2)
            k.box((0, h + 0.02, 0), (w - 0.09, 0.145, L - 0.1), 'KhakiLight', bevel=0.036)
            if rng.random() < 0.75: manta(k, w - 0.075, L, h + 0.07, -0.42, L / 2 - 0.07, cor, tom(cor), 0.12, seed)
            else: k.box((0, h + 0.13, L / 2 - 0.24), (w * 0.62, 0.11, 0.26), cor, (rng.uniform(-6, 6), 0, 0), 0.035)
            k.box((rng.uniform(-0.04, 0.04), h + 0.135, -L / 2 + 0.24), (0.56, 0.12, 0.31), 'Canvas', (rng.uniform(-6, 6), -7, 0), 0.042)
        for sx in (-1, 1): k.quina(sx * w / 2 - 0.018 if sx < 0 else w / 2 - 0.012, 1.58, -L / 2 + 0.03, sx * w / 2 + 0.018, 1.64, (L / 2 - 0.03) if sx < 0 else L / 2 - 0.6, 'WoodDark', sem='t' if sx > 0 else 'tf', ch=0.006, eixo=2)
        k.quina(w / 2 - 0.02, 1.34, L / 2 - 0.63, w / 2 + 0.02, 1.68, L / 2 - 0.585, 'WoodDark', ch=0.006)
        for i in range(4): k.quina(w / 2 + 0.018, 0.5 + i * 0.3, L / 2 - 0.612, w / 2 + 0.062, 0.545 + i * 0.3, L / 2 - 0.063, 'WoodLight', ch=0.008, eixo=2)
        for zz in (L / 2 - 0.6, L / 2 - 0.075): k.quina(w / 2 + 0.024, 0.0, zz - 0.02, w / 2 + 0.056, 1.5, zz + 0.02, 'WoodDark', sem='b', ch=0.006)
        b.solido(-w / 2, 0, -L / 2, w / 2, 0.5, L / 2)
        b.solido(-w / 2, 1.2, -L / 2, w / 2, 1.45, L / 2)


def barril(b, x, y, z, yaw=0, s=1.0, cor='PlankDark', deitado=False, aberto=False, torneira=False, camada='m', liquido='CastleBannerDark'):
    with b.frame(x, y + (0.34 * s if deitado else 0), z, yaw, 90 if deitado else 0, 0, s):
        k = getattr(b, camada)
        with b.frame(0, -0.45 if deitado else 0, 0):
            n = 9
            outra = 'WoodDark' if cor != 'WoodDark' else 'RoofShingleDark'
            anel = lambda r, h: [(math.cos(math.tau * (i + 0.5) / n) * r, h, math.sin(math.tau * (i + 0.5) / n) * r) for i in range(n)]
            fundo = 0.72 if aberto else 0.862
            k.rings(([anel(0.225, 0.035), anel(0.24, 0.0)] if deitado else []) + [anel(0.265, 0.0), anel(0.338, 0.3), anel(0.338, 0.6), anel(0.265, 0.9), anel(0.232, 0.9), anel(0.228, fundo)], lambda i, q: outra if q % 2 or i == (6 if deitado else 4) else cor, (deitado, False))
            tampa = anel(0.2285, fundo + 0.001)
            if aberto: k.pol(tampa[::-1], liquido)
            else:
                faixas = [(-0.229, -0.075), (-0.075, 0.08), (0.08, 0.229)]
                for i, (a, c) in enumerate(faixas):
                    pts = recorta(tampa, a, c)
                    k.pol([(u, fundo + 0.001 + 0.003 * (i == 1), w) for u, w in pts], 'WoodLight' if i != 1 else 'PlankLight')
            for r, h, dr in ((0.303, 0.15, 0.013), (0.338, 0.45, 0.0), (0.303, 0.75, -0.013)) if not deitado else ((0.312, 0.19, 0.013), (0.312, 0.71, -0.013)):
                k.rings(([] if h < 0.4 and not deitado else [anel(r - dr * 0.7 - 0.006, h - 0.032)]) + [anel(r - dr * 0.55 + 0.012, h - 0.024), anel(r + dr * 0.55 + 0.012, h + 0.024), anel(r + dr * 0.7 - 0.006, h + 0.032)], 'MetalDark', (False, False))
            if torneira:
                k.torneia([(0.03, 0.855), (0.018, 0.89), (0.018, 0.985), (0.026, 1.02)], 'Brass', 5, (0, 0, 0.13), liso=False)
                if deitado: k.torneia([(0.012, 0), (0.012, 0.055), (0.032, 0.07)], 'Brass', 4, (0, 0.955, 0.13), 'z', liso=False), k.torneia([(0.014, 0), (0.017, 0.06)], 'Brass', 4, (0, 1.004, 0.146), 'z', liso=False)
                else: k.viga((0, 0.95, 0.11), (0, 0.95, 0.06), 0.05, 0.014, 'Brass')
            elif deitado: k.torneia([(0.034, 0.328), (0.026, 0.352)], 'WoodLight', 6, (0, 0.45, 0), 'x', liso=False)
            b.casco([p for q in (anel(0.29, 0), anel(0.31, 0.9)) for p in q[::2]])


def pipas(b, x, y, z, yaw=0, n=3, s=1.5, andares=2, seed=1):
    with b.frame(x, y, z, yaw):
        k = b.m
        for a in range(andares):
            for i in range(n - a): barril(b, (i - (n - a - 1) / 2) * 0.74 * s, 0.1 + a * 0.6 * s, 0, 0, s, 'PlankDark' if (i + a) % 2 else 'WoodDark', True, torneira=a == 0)
        for zz in (-0.3 * s, 0.3 * s):
            k.quina(-n * 0.38 * s, 0, zz - 0.07, n * 0.38 * s, 0.15, zz + 0.07, 'WoodDark', sem='b', ch=0.018, eixo=0)
            for i in range(n + 1):
                u = (i - n / 2) * 0.74 * s
                with b.frame(u, 0.145, zz): k.chapa([(-0.17 * s, 0), (0.17 * s, 0), (0.05 * s, 0.13 * s), (-0.05 * s, 0.13 * s)] if 0 < i < n else [(-0.09 * s, 0), (0.09 * s, 0), (0.09 * s if i == n else -0.02 * s, 0.15 * s), (0.02 * s if i == n else -0.09 * s, 0.15 * s)], -0.055, 0.055, 'PlankDark')


def caixote(b, x, y, z, yaw=0, s=0.8, h=None, cor='PlankLight', aberto=False, coisa=None, seed=1):
    h = h or s
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        r, e, g = s / 2, 0.075 if s > 0.5 else 0.055, 0.016
        outra = tom(cor) if tom(cor) != cor else 'WoodLight'
        n = max(2, round((h - 0.02) / 0.24))
        fundo = 0.05
        for i in range(n):
            y0, y1 = 0.015 + (h - 0.025) * i / n + 0.004, 0.015 + (h - 0.025) * (i + 1) / n - 0.004
            c = cor if (i + seed) % 3 else outra
            for sg in (-1, 1):
                k.quina(-r + 0.03, y0, sg * (r - g) - 0.012, r - 0.03, y1, sg * (r - g) + 0.012, c, sem='ed' if aberto else 'ed' + ('t' if sg > 0 else 'f'), ch=0.007, eixo=0)
                k.quina(sg * (r - g) - 0.012, y0, -r + 0.03, sg * (r - g) + 0.012, y1, r - 0.03, c, sem='tf' if aberto else 'tf' + ('e' if sg > 0 else 'd'), ch=0.007, eixo=2)
        for sx in (-1, 1):
            for sz in (-1, 1): k.quina(sx * (r - e / 2 + 0.014) - e / 2, 0, sz * (r - e / 2 + 0.014) - e / 2, sx * (r - e / 2 + 0.014) + e / 2, h + 0.006, sz * (r - e / 2 + 0.014) + e / 2, 'WoodDark', sem='b', ch=0.01, eixo=1)
        q = r - e + 0.012
        for sg in (-1, 1):
            for yy in (0.045, h - 0.04):
                k.quina(-q, yy - 0.036, sg * (r + 0.001) - 0.012, q, yy + 0.036, sg * (r + 0.001) + 0.012, 'WoodDark', sem='ed', ch=0.006, eixo=0)
                k.quina(sg * (r + 0.001) - 0.012, yy - 0.036, -q, sg * (r + 0.001) + 0.012, yy + 0.036, q, 'WoodDark', sem='tf', ch=0.006, eixo=2)
            if s > 0.45:
                giro = 1 if seed % 2 else -1
                k.viga((-q * giro, 0.075, sg * (r + 0.0005)), (q * giro, h - 0.07, sg * (r + 0.0005)), 0.014, 0.06, 'WoodDark', ch=0.004, giro=0, sem='tf')
                k.viga((sg * (r + 0.0005), 0.075, -q * giro), (sg * (r + 0.0005), h - 0.07, q * giro), 0.014, 0.06, 'WoodDark', ch=0.004, sem='tf')
            for sx in (-1, 1):
                for yy in (h - 0.04,): k.cravo(sx * (r - e / 2 + 0.014), yy, sg * (r + 0.0135), 0.012, 0.006, 'z', sg)
        if aberto:
            k.quina(-r + 0.03, fundo - 0.02, -r + 0.03, r - 0.03, fundo, r - 0.03, outra, sem='edtf', eixo=1)
            alt = h - 0.13
            k.rings([[(u, yy, w) for u, w in ((-r + 0.026, -r + 0.026), (-r + 0.026, r - 0.026), (r - 0.026, r - 0.026), (r - 0.026, -r + 0.026))] for yy in (fundo, alt)] + [[(u, alt + 0.045, w) for u, w in ((-r * 0.5, -r * 0.55), (-r * 0.6, r * 0.5), (r * 0.55, r * 0.6), (r * 0.6, -r * 0.5))]], 'HayDark', (False, True))
            for i in range(8):
                a = rng.random() * math.tau
                u, w = math.cos(a) * r * rng.uniform(0.35, 0.8), math.sin(a) * r * rng.uniform(0.35, 0.8)
                k.viga((u, alt - 0.01, w), (u + rng.uniform(-0.09, 0.09), alt + rng.uniform(0.05, 0.11), w + rng.uniform(-0.09, 0.09)), 0.012, 0.005, 'Hay')
            if coisa:
                for i in range(9): k.blob((rng.uniform(-0.3, 0.3) * s, alt + 0.06 + (0.05 if i > 6 else 0), rng.uniform(-0.3, 0.3) * s), rng.uniform(0.055, 0.075), coisa, 0, smooth=True)
        else:
            m = max(3, round(s / 0.24))
            for i in range(m):
                a, c = -r + 0.022 + (s - 0.044) * i / m + 0.003, -r + 0.022 + (s - 0.044) * (i + 1) / m - 0.003
                k.quina(a, h - 0.024, -r + 0.02, c, h - 0.002, r - 0.02, cor if (i + seed) % 2 else outra, sem='b', ch=0.007, eixo=2)
            for zz in (-r * 0.56, r * 0.56): k.quina(-r + e * 0.2 + 0.06, h - 0.004, zz - 0.04, r - 0.06 - e * 0.2, h + 0.016, zz + 0.04, 'WoodDark', sem='b', ch=0.006, eixo=0)
        b.solido(-s / 2, 0, -s / 2, s / 2, h, s / 2)


def saco(b, x, y, z, yaw=0, s=1.0, cor='Canvas', deitado=False):
    with b.frame(x, y + (0.236 * s if deitado else 0), z, yaw, 84 if deitado else 0, 0, s):
        k, n = b.m, 8
        anel = lambda r, h, f, q=0.85: [(math.cos(math.tau * i / n) * r * (1 + (f if i % 2 else -f)), h + (0.012 if i % 3 == 0 and 0.1 < h < 0.5 else 0), math.sin(math.tau * i / n) * r * q * (1 + (f if i % 2 else -f))) for i in range(n)]
        k.rings([anel(0.2, 0.0, 0.0), anel(0.275, 0.05, 0.02), anel(0.3, 0.17, 0.0), anel(0.27, 0.34, 0.03), anel(0.19, 0.48, 0.1), anel(0.085, 0.565, 0.14), anel(0.08, 0.6, 0.12), anel(0.145, 0.68, 0.16), anel(0.115, 0.69, 0.16), anel(0.05, 0.62, 0.1)], cor, (True, True))
        k.torneia([(0.074, 0.556), (0.106, 0.583), (0.074, 0.61)], 'Rope', 7, tampas=(False, False), liso=False)
        k.path([(0.085, 0.583, 0.03), (0.15, 0.55, 0.05), (0.17, 0.46, 0.07)], (0.012, 0.011, 0.014), 3, 'Rope', smooth=False)
        if not deitado: b.casco([(math.cos(math.tau * i / 6) * 0.26, h, math.sin(math.tau * i / 6) * 0.22) for i in range(6) for h in (0, 0.55)])


def bau(b, x, y, z, yaw=0, w=1.0, aberto=0, ouro=False, cor='WoodDark', camada='m'):
    with b.frame(x, y, z, yaw):
        k, d, h = getattr(b, camada), 0.58, 0.42
        ferro = 'AgedGoldDark' if ouro else 'MetalDark'
        oculto = not aberto
        claro = 'PlankDark' if cor == 'WoodDark' else tom(cor)
        a, f, e = w / 2 - 0.02, d / 2 - 0.02, 0.03
        for sg in (-1, 1):
            for i in range(3):
                y0, y1 = 0.05 + i * 0.12, 0.05 + (i + 1) * 0.12 - 0.006
                c = cor if i % 2 == 0 else claro
                k.quina(-a, y0, sg * (f - e / 2) - e / 2, a, y1, sg * (f - e / 2) + e / 2, c, sem='ed' + (('t' if sg > 0 else 'f') if oculto else ''), ch=0.0085, eixo=0)
                k.quina(sg * (a - e / 2) - e / 2, y0, -f + 0.01, sg * (a - e / 2) + e / 2, y1, f - 0.01, c, sem='tf' + (('e' if sg > 0 else 'd') if oculto else ''), ch=0.0085, eixo=2)
            k.quina(-w / 2, 0, sg * (d / 2 - 0.03) - 0.03, w / 2, 0.055, sg * (d / 2 - 0.03) + 0.03, ferro, sem='b', ch=0.01, eixo=0)
            k.quina(sg * (w / 2 - 0.029) - 0.029, h - 0.036, -d / 2, sg * (w / 2 - 0.029) + 0.029, h, d / 2, ferro, ch=0.007, eixo=2)
            k.quina(-w / 2 + 0.05, h - 0.036, sg * (d / 2 - 0.028) - 0.028, w / 2 - 0.055, h, sg * (d / 2 - 0.028) + 0.028, ferro, sem='ed', ch=0.007, eixo=0)
            for sx in (-1, 1): k.quina(sx * (w / 2 - 0.045) - 0.042, 0.0, sg * (d / 2 - 0.032) - 0.036, sx * (w / 2 - 0.045) + 0.045, h - 0.03, sg * (d / 2 - 0.032) + 0.036, ferro, sem='bc', ch=0.008, eixo=1)
            k.quina(-0.045, 0.05, sg * (d / 2 - 0.013) - 0.012, 0.045, h - 0.03, sg * (d / 2 - 0.013) + 0.012, ferro, sem='bc', ch=0.005, eixo=1)
            for sx in (-1, 1):
                for yy in (0.2,): k.cravo(sx * (w / 2 - 0.044), yy, sg * (d / 2 + 0.004), 0.014, 0.009, 'z', sg, 'AgedGold')
            k.path([(sg * (w / 2 - 0.022), 0.24, -0.09), (sg * (w / 2 + 0.034), 0.225, -0.065), (sg * (w / 2 + 0.034), 0.225, 0.065), (sg * (w / 2 - 0.022), 0.24, 0.09)], 0.015, 3, 'AgedGold' if ouro else 'MetalLight', (False, False), False)
        if not oculto: k.quina(-a + 0.01, 0.056, -f + 0.01, a - 0.01, 0.07, f - 0.01, 'RoofShingleDark', ch=0.002)
        k.chapa([(-0.085, h - 0.2), (0.085, h - 0.2), (0.085, h - 0.05), (-0.085, h - 0.05)], d / 2 - 0.004, d / 2 + 0.016, 'AgedGold', ch=0.007)
        k.cravo(0, h - 0.13, d / 2 + 0.0165, 0.022, 0.003, 'z', cor='Soot')
        if aberto:
            forro = 'CastleBannerDark' if ouro else 'Soot'
            alt = 0.27 if ouro else 0.09
            k.quina(-a + 0.028, 0.07, -f + 0.028, a - 0.028, alt, f - 0.028, forro, sem='b', ch=0.006, eixo=0)
            if ouro:
                rng = random.Random(4)
                k.blob((0, alt - 0.02, 0), (w * 0.36, 0.13, 0.2), 'AgedGold', 1, 0.12, 3, squash=0.0)
                for i in range(12):
                    u, q = rng.uniform(-0.38, 0.38) * w, rng.uniform(-0.19, 0.19)
                    topo = alt - 0.012 + 0.11 * math.sqrt(max(0, 1 - (u / (w * 0.36)) ** 2 - (q / 0.2) ** 2))
                    with b.frame(u, topo, q, rng.uniform(0, 360), rng.uniform(-28, 28)): k.torneia([(0.036, 0), (0.036, 0.011)], rng.choice(('AgedGold', 'Coin', 'BlossomYellow')), 7, liso=False)
                with b.frame(-w * 0.24, alt + 0.03, 0.05, 20, 24): caneco(b, 0, 0, 0, 'AgedGold', 1.1, True) if camada == 'm' else None
                k.blob((w * 0.27, alt + 0.06, -0.04), 0.04, 'CastleBanner', 0)
        with b.frame(0, h + 0.002, -d / 2, 0, -aberto):
            n = 5
            R, H = d / 2, d * 0.42
            faz = lambda t, folga: (R - math.cos(math.pi * t) * (R - folga), math.sin(math.pi * t) * (H - folga) + 0.03)
            for i in range(n):
                t0, t1 = i / n + 0.006, (i + 1) / n - 0.006
                p = [faz(t0, 0.02), faz(t1, 0.02), faz(t1, 0.046), faz(t0, 0.046)]
                k.rings([[(sx * a, yy, zz) for zz, yy in p] for sx in (-1, 1)], cor if i % 2 == 0 else claro, (False, False))
            for u0, u1, g in ((-w / 2, -w / 2 + 0.085, 0.0), (-0.045, 0.045, 0.006), (w / 2 - 0.085, w / 2, 0.0)):
                k.rings([[(uu, yy, zz) for uu, (zz, yy) in ((u0, faz(i / n, 0.054)), (u0, faz(i / n, g)), (u1, faz(i / n, g)), (u1, faz(i / n, 0.054)))] for i in range(n + 1)], ferro, (False, False), closed=bool(aberto))
                for t in (0.3, 0.7):
                    zz, yy = faz(t, g)
                    g_ = math.pi * t
                    k.cravo((u0 + u1) / 2, yy - 0.004, zz, 0.018, 0.014, 'y', cor='AgedGold')
            for sx in (-1, 1):
                pts = [(sx * (w / 2 - 0.038), yy, zz) for zz, yy in [faz(i / n, 0.03) for i in range(n + 1)]]
                k.rings([[(p[0] + q, p[1], p[2]) for p in pts] for q in (-0.012, 0.012)], claro)
            for sg in (0, 1): k.quina(-w / 2 + 0.004, 0.004, sg * (d - 0.05) + 0.0, w / 2 - 0.004, 0.036, sg * (d - 0.05) + 0.05, ferro, ch=0.007, eixo=0)
            k.chapa([(-0.05, -0.115), (0.05, -0.115), (0.06, 0.09), (-0.06, 0.09)], d - 0.006, d + 0.03, 'AgedGold', ch=0.008)
        b.solido(-w / 2, 0, -d / 2, w / 2, h + 0.2, d / 2)


def lamina(b, x, y, z, yaw=0, pitch=0, roll=0, comp=0.95, larg=0.055, cor='HollowSteel', guarda='AgedGold', punho='Leather', camada='m', cruz=0.13):
    with b.frame(x, y, z, yaw, pitch, roll):
        k = getattr(b, camada)
        a = [(-larg, 0.05, 0), (0, 0.05, 0.013), (larg, 0.05, 0), (0, 0.05, -0.013)]
        c = [(-larg * 0.78, comp * 0.84, 0), (0, comp * 0.84, 0.01), (larg * 0.78, comp * 0.84, 0), (0, comp * 0.84, -0.01)]
        for i in range(4):
            j = (i + 1) % 4
            k.quad(a[i], a[j], c[j], c[i], cor if i % 2 else 'HollowSteelDark' if cor == 'HollowSteel' else tom(cor))
            k.tri(c[i], c[j], (0, comp, 0), cor if i % 2 else 'HollowSteelDark' if cor == 'HollowSteel' else tom(cor))
        k.rings([[(u, v + q * 0.02, w) for q, w in ((-1, -0.018), (-1, 0.018), (1, 0.018), (1, -0.018))] for u, v in ((-cruz, 0.06), (0, 0.04), (cruz, 0.06))], guarda)
        k.torneia([(0.018, 0.03), (0.015, -0.165)], punho, 5, tampas=(False, False), liso=False)
        k.torneia([(0.014, -0.222), (0.035, -0.193), (0.013, -0.162)], guarda, 5, liso=False)


def haste(b, x, y, z, yaw=0, pitch=0, roll=0, tipo='lanca', comp=2.4, camada='m', cor='HollowSteel'):
    with b.frame(x, y, z, yaw, pitch, roll):
        k = getattr(b, camada)
        escura = 'HollowSteelDark' if cor == 'HollowSteel' else tom(cor)
        k.tube((0, 0.03, 0), (0, comp, 0), 0.019, None, 5, 'WoodDark' if cor == 'HollowSteel' else cor, (False, False), False)
        k.torneia([(0.008, 0), (0.025, 0.07)], escura, 5, liso=False)
        k.torneia([(0.02, comp - 0.14), (0.029, comp - 0.1), (0.014, comp + 0.06)], escura, 5, tampas=(False, True), liso=False)

        def folha_(pts, z0, corpo, fio):
            n = len(pts)
            cx, cy = sum(p[0] for p in pts) / n, sum(p[1] for p in pts) / n
            for sg in (1, -1):
                meio = [(cx + (u - cx) * 0.62, cy + (v - cy) * 0.62, sg * z0) for u, v in pts]
                for i in range(n):
                    j = (i + 1) % n
                    q = [(pts[i][0], pts[i][1], 0), (pts[j][0], pts[j][1], 0), meio[j], meio[i]]
                    giro = sum(p[0] * r[1] - r[0] * p[1] for p, r in zip(pts, pts[1:] + pts[:1])) * sg
                    k.quad(*(q if giro > 0 else q[::-1]), fio)
                k.pol(meio if sum(p[0] * r[1] - r[0] * p[1] for p, r in zip(pts, pts[1:] + pts[:1])) * sg > 0 else meio[::-1], corpo)
        def ponta(alto, larg):
            base_ = 0.12 if tipo == 'lanca' else 0.03
            for i in range(4):
                p = [(-larg, comp + base_, 0), (0, comp + base_, 0.015), (larg, comp + base_, 0), (0, comp + base_, -0.015)]
                k.tri(p[i], p[(i + 1) % 4], (0, comp + alto, 0), cor if i % 2 else escura)
                if tipo == 'lanca': k.tri(p[(i + 1) % 4], p[i], (0, comp + 0.02, 0), escura if i % 2 else cor)
        if tipo == 'lanca':
            ponta(0.44, 0.055)
            k.viga((-0.09, comp + 0.0, 0), (0.09, comp + 0.0, 0), 0.02, 0.022, escura)
        elif tipo == 'alabarda':
            folha_([(0.015, comp - 0.4), (0.2, comp - 0.52), (0.31, comp - 0.4), (0.34, comp - 0.24), (0.3, comp - 0.08), (0.22, comp + 0.02), (0.015, comp - 0.1)], 0.014, cor, escura)
            folha_([(-0.015, comp - 0.33), (-0.015, comp - 0.17), (-0.1, comp - 0.2), (-0.24, comp - 0.32), (-0.1, comp - 0.29)], 0.013, escura, cor)
            ponta(0.4, 0.04)
        elif tipo == 'machado':
            for lado in (1, -1): folha_([(lado * 0.015, comp - 0.34), (lado * 0.26, comp - 0.5), (lado * 0.35, comp - 0.36), (lado * 0.38, comp - 0.2), (lado * 0.35, comp - 0.04), (lado * 0.26, comp + 0.08), (lado * 0.015, comp - 0.08)], 0.015, cor, escura)
            ponta(0.24, 0.03)


def suporte_armas(b, x, y, z, yaw=0, w=2.0, seed=1, cheio=0.8):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'suporte de armas', w, 0, 1.5)
        k = b.m
        for s in (-1, 1):
            k.quina(s * w / 2 - 0.05, 0.0, 0.02, s * w / 2 + 0.05, 1.5, 0.12, 'WoodDark', sem='b', ch=0.014)
            k.torneia([(0.052, 0), (0.058, 0.02), (0.03, 0.05), (0.002, 0.07)], 'PlankDark', 4, (s * w / 2, 1.496, 0.07), fase=0, liso=False)
            with b.frame(s * w / 2, 0, 0.02, 90): k.chapa([(-0.5, 0), (-0.08, 0), (-0.08, 0.34), (-0.16, 0.18), (-0.46, 0.1)], -0.042, 0.042, 'WoodDark')
        k.quina(-w / 2 + 0.03, 0.07, 0.3, w / 2 - 0.03, 0.13, 0.5, 'PlankDark', sem='ed', ch=0.012, eixo=0)
        k.quina(-w / 2 + 0.03, 0.12, 0.47, w / 2 - 0.03, 0.18, 0.505, 'WoodDark', sem='ed', ch=0.008, eixo=0)
        for yy, zz in ((1.36, 0.1), (0.62, 0.06)): k.quina(-w / 2 + 0.03, yy - 0.05, zz - 0.034, w / 2 - 0.03, yy + 0.05, zz + 0.034, 'PlankDark', sem='ed', ch=0.012, eixo=0)
        n = max(2, round(w / 0.3))
        for i in range(n + 1):
            u = -w / 2 + 0.06 + (w - 0.12) * i / n
            k.quina(u - 0.014, 1.33, 0.13, u + 0.014, 1.37, 0.34, 'WoodLight', sem='t', eixo=2)
        for i in range(n):
            if rng.random() > cheio: continue
            u = -w / 2 + w * (i + 0.5) / n
            tipo = rng.choice(('lanca', 'alabarda', 'machado', 'espada', 'espada'))
            if tipo == 'espada': lamina(b, u, 1.35, 0.23, 0, 180, 0, 1.0)
            else: haste_apoiada(b, u, tipo, rng.uniform(1.7, 2.05))
        b.solido(-w / 2, 0, 0, w / 2, 1.5, 0.45)


def escudos_parede(b, x, y, z, yaw=0, n=3, passo=1.1, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'escudos', (n - 1) * passo + 0.6, -0.35, 0.35)
        for i in range(n):
            u = (i - (n - 1) / 2) * passo
            for s in (-1, 1): lamina(b, u + s * 0.38, -0.36, 0.05, 0, 0, s * 45, 1.0)
            escudo(b, u, 0, 0.07, 0, 0.6, *rng.choice((('CastleBanner', 'CastleRoof'), ('ClothNavy', 'AgedGoldDark'), ('CastleRoof', 'CastleStoneLight'))), camada='m')


def armadura(b, x, y, z, yaw=0, s=1.0, arma='espada', capa='CastleBanner', aceso=True, pedestal=True, seed=1, tomba=False, camada='m', cor='HollowSteel', escura='HollowSteelDark', brilho='HollowGlow'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        if pedestal:
            b.k.quina(-0.42 * s, 0, -0.4 * s, 0.42 * s, 0.09, 0.4 * s, 'CastleStoneDark', sem='b', ch=0.016, eixo=0)
            b.k.quina(-0.38 * s, 0.085, -0.36 * s, 0.38 * s, 0.14, 0.36 * s, 'CastleStone', sem='b', ch=0.014, eixo=0)
        with b.frame(0, (0.14 if pedestal else 0) + (0.22 * s if tomba else 0), 0, 0, -86 if tomba else 0, 0, s):
            k, g = getattr(b, camada), b.mg if camada == 'm' else b.g
            anel = lambda rx, rz, h, n=8, zz=0.0, xx=0.0: [(xx + math.cos(math.tau * (i + 0.5) / n) * rx, h, zz + math.sin(math.tau * (i + 0.5) / n) * rz) for i in range(n)]
            maos = {'espada': ((-0.045, 0.98, 0.3), (0.045, 1.07, 0.3)), 'escudo': ((-0.3, 0.98, 0.3), (0.3, 0.86, 0.27)), None: ((-0.34, 0.86, 0.1), (0.34, 0.86, 0.1))}.get(arma, ((-0.36, 1.12, 0.26), (0.34, 0.9, 0.14)))
            for l in (-1, 1):
                k.rings([[(l * 0.12 + u * w, h, zz) for u, h in ((-1, 0.0), (1, 0.0), (1, a), (0.5, a + 0.03), (-0.5, a + 0.03), (-1, a))] for w, a, zz in ((0.055, 0.07, -0.1), (0.068, 0.085, 0.03), (0.03, 0.022, 0.235))], escura)
                k.torneia([(0.062, 0.08), (0.082, 0.34), (0.068, 0.49)], cor, 6, (l * 0.118, 0, 0), tampas=(False, False), liso=False)
                k.torneia([(0.066, 0.46), (0.102, 0.52), (0.08, 0.6)], escura, 5, (l * 0.115, 0, 0.008), liso=False)
                k.viga((l * 0.115, 0.535, 0.085), (l * 0.115, 0.535, 0.125), 0.05, 0.05, cor, giro=45)
                k.rings([anel(r, r * 0.95, h, 6, 0, xx) for r, h, xx in ((0.075, 0.57, l * 0.114), (0.096, 0.72, l * 0.112), (0.1, 0.9, l * 0.1))], cor, (False, False))
                m = Vector(maos[0 if l < 0 else 1])
                ombro, cot = Vector((l * 0.285, 1.375, 0)), Vector((l * 0.37, 1.1, -0.02))
                if arma == 'espada': cot = Vector((l * 0.36, 1.12, 0.06))
                k.path([ombro, ombro.lerp(cot, 0.5), cot], (0.06, 0.062, 0.05), 5, escura, (False, False), False)
                k.torneia([(0.02, -0.066), (0.068, 0), (0.02, 0.066)], cor, 5, tuple(cot), liso=False)
                k.path([cot, cot.lerp(m, 0.45), cot.lerp(m, 0.86)], (0.052, 0.064, 0.05), 5, cor, (False, True), False)
                k.box(tuple(m), (0.075, 0.085, 0.085), escura)
                for i, (dy, r) in enumerate(((0.0, 0.158),)):
                    with b.frame(l * (0.272 + i * 0.014), 1.435 + dy, 0, 0, 0, -l * (14 + i * 9)): k.rings([anel(r * 0.84, r * 0.92, -0.12, 6), anel(r, r * 1.06, -0.035, 6), anel(r * 0.78, r * 0.84, 0.045, 6), anel(r * 0.25, r * 0.3, 0.085, 6)], lambda q, g: cor if q else escura)
            k.rings([anel(*q) for q in ((0.268, 0.228, 0.79), (0.2, 0.165, 0.93), (0.172, 0.139, 1.0), (0.222, 0.172, 1.16), (0.252, 0.19, 1.28), (0.225, 0.165, 1.42), (0.12, 0.11, 1.52))], lambda i, q: escura if i in (0, 1) else cor, (True, True))
            k.rings([anel(0.178, 0.146, 0.97), anel(0.193, 0.162, 1.005), anel(0.178, 0.146, 1.045)], 'Leather', (False, False))
            k.quina(-0.036, 0.975, 0.14, 0.036, 1.04, 0.172, 'AgedGold', ch=0.01)
            for q in (-1, 0, 1): k.chapa([(q * 0.115 - 0.05, 0.778), (q * 0.115 + 0.05, 0.778), (q * 0.1 + 0.042, 0.965), (q * 0.1 - 0.042, 0.965)], 0.17 - abs(q) * 0.03, 0.215 - abs(q) * 0.035, cor)
            k.rings([[(u * 0.014, h, zz) for u, zz in ((-1, za - 0.03), (-1, za), (1, za), (1, za - 0.03))] for h, za in ((1.07, 0.16), (1.27, 0.2), (1.42, 0.172))], 'AgedGold')
            k.rings([anel(0.148, 0.142, 1.495), anel(0.125, 0.122, 1.56)], escura)
            k.rings([anel(*q, 8, 0.01) for q in ((0.112, 0.118, 1.535), (0.134, 0.14, 1.66), (0.1, 0.108, 1.79), (0.045, 0.05, 1.842))], cor)
            k.rings([[(u, h, zz) for u, zz in ((-0.108, 0.082), (0, 0.176 - a), (0.108, 0.082), (0.09, 0.06), (-0.09, 0.06))] for h, a in ((1.55, 0.03), (1.6, 0.0), (1.64, 0.0))], escura)
            k.box((0, 1.662, 0.108), (0.2, 0.034, 0.075), 'Soot')
            k.rings([[(u, h, zz) for u, zz in ((-0.112, 0.08), (0, 0.166 - a), (0.112, 0.08), (0.09, 0.05), (-0.09, 0.05))] for h, a in ((1.68, 0.0), (1.72, 0.004), (1.765, 0.04))], cor)
            k.rings([[(u * 0.011, h, zz) for u, zz in ((-1, za - 0.03), (-1, za), (1, za), (1, za - 0.03))] for h, za in ((1.685, 0.176), (1.76, 0.144), (1.835, 0.066), (1.862, -0.02), (1.82, -0.1))], 'AgedGold')
            if aceso:
                for l in (-1, 1): g.box((l * 0.046, 1.662, 0.143), (0.052, 0.018, 0.012), brilho, (-l * 26, 0, 0))
            penacho = capa or 'CastleBanner'
            k.rings([[(u, 1.85 + v * a, -0.035 - r) for u, v in ((-0.012, 0), (-0.022, 0.5), (0, 1), (0.022, 0.5), (0.012, 0))] for a, r in ((0.02, -0.06), (0.13, -0.03), (0.17, 0.04), (0.14, 0.12), (0.05, 0.19))], penacho)
            if capa:
                n, m = 4, 3
                def pt(i, j, fora):
                    t = i / n * 2 - 1
                    onda = 0.028 * math.cos(i * 2.6 + seed) * j / m
                    return (t * (0.235 + 0.037 * j), 1.45 - j * 0.44 + abs(t) * (0.02 if j else 0.03), -0.145 - 0.055 * (1 - t * t) - 0.04 * j - onda - fora)
                for i in range(n):
                    for j in range(m):
                        a, c, d, e = pt(i, j, 0.014), pt(i, j + 1, 0.014), pt(i + 1, j + 1, 0.014), pt(i + 1, j, 0.014)
                        k.quad(e, d, c, a, capa if j < m - 1 or True else tom(capa))
                        a, c, d, e = pt(i, j, 0), pt(i, j + 1, 0), pt(i + 1, j + 1, 0), pt(i + 1, j, 0)
                        k.quad(a, c, d, e, tom(capa))
                    k.quad(pt(i, m, 0), pt(i, m, 0.014), pt(i + 1, m, 0.014), pt(i + 1, m, 0), 'AgedGold')
                for i in (0, n):
                    for j in range(m):
                        q = [pt(i, j, 0), pt(i, j, 0.014), pt(i, j + 1, 0.014), pt(i, j + 1, 0)]
                        k.quad(*(q if i == 0 else q[::-1]), tom(capa))
                for l in (-1, 1): k.torneia([(0.034, -0.012), (0.034, 0.006), (0.012, 0.016)], 'AgedGold', 6, (l * 0.16, 1.44, 0.13), 'z', liso=False)
            if arma == 'espada': lamina(b, 0, 1.0, 0.3, 0, 180, 0, 0.98, 0.05, camada=camada)
            elif arma in ('lanca', 'alabarda', 'machado'): haste(b, -0.36, 0.0, 0.26, 0, 0, 0, arma, 2.05, camada)
            elif arma == 'escudo':
                escudo(b, 0.3, 0.8, 0.33, 0, 0.6, camada=camada)
                lamina(b, -0.3, 1.0, 0.3, 0, 180, 0, 0.98, camada=camada)
        if not tomba: b.casco([(sx * 0.32 * s, yy, sz * 0.26 * s) for sx in (-1, 1) for yy in (0, 1.9 * s) for sz in (-1, 1)])


def livros(b, x0, x1, y, z0, z1, h=0.32, seed=1, cheio=0.85, camada='m'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    u, tomba = x0, 0
    while u < x1 - 0.05:
        if rng.random() > cheio:
            u += rng.uniform(0.08, 0.22)
            continue
        cor, alto = rng.choice(capas), h * rng.uniform(0.66, 0.96)
        fundo = z0 + (z1 - z0) * rng.uniform(0.82, 0.97)
        serie = rng.choice((1, 1, 2, 3))
        for _ in range(serie):
            w = min(x1 - u, rng.uniform(0.075, 0.12) if serie > 1 else rng.uniform(0.08, 0.17))
            if w < 0.045: break
            a, c, e = u, u + w - 0.004, 0.011
            m, novo = k.stack[-1], k.bm.verts.new
            if serie > 1 or w < 0.1 or rng.random() < 0.4:
                k.quad((a, y, fundo), (c, y, fundo), (c, y + alto, fundo), (a, y + alto, fundo), cor)
                if y + alto < 1.9: k.quad((a, y + alto, fundo), (c, y + alto, fundo), (c, y + alto, z0), (a, y + alto, z0), 'OldBone')
                if serie > 2 or rng.random() < 0.3: k.quad((a + w * 0.16, y + alto * 0.7, fundo + 0.004), (c - w * 0.16, y + alto * 0.7, fundo + 0.004), (c - w * 0.16, y + alto * 0.8, fundo + 0.004), (a + w * 0.16, y + alto * 0.8, fundo + 0.004), 'AgedGold')
                fundo = z0 + (z1 - z0) * rng.uniform(0.84, 0.97) if serie == 1 else fundo + (0.006 if _ % 2 else -0.006)
                u += w
                continue
            v = [novo(m @ Vector(p)) for p in ((a, y, fundo - e), (a + w * 0.2, y, fundo), (c - w * 0.2, y, fundo), (c, y, fundo - e), (a, y + alto, fundo - e), (a + w * 0.2, y + alto, fundo), (c - w * 0.2, y + alto, fundo), (c, y + alto, fundo - e), (a, y + alto, z0), (c, y + alto, z0))]
            for q, tinta in (((0, 1, 5, 4), tom(cor)), ((1, 2, 6, 5), cor), ((2, 3, 7, 6), tom(cor)), ((4, 5, 6, 7, 9, 8), 'OldBone')): k.bm.faces.new([v[i] for i in q]).material_index = k.slot(tinta)
            if rng.random() < 0.3:
                for f0, f1 in ((0.7, 0.8),): k.quad((a + w * 0.2, y + alto * f0, fundo + 0.004), (c - w * 0.2, y + alto * f0, fundo + 0.004), (c - w * 0.2, y + alto * f1, fundo + 0.004), (a + w * 0.2, y + alto * f1, fundo + 0.004), 'AgedGold')
            u += w


def estante_livros(b, x, y, z, yaw=0, w=1.8, h=2.6, d=0.42, cheio=0.85, cor='WoodDark', seed=1, escada_=False, topo=True, dupla=False):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'estante', w, 0, h)
        k = b.m
        for s in (-1, 1):
            k.quina(s * (w / 2 - 0.022) - 0.022, 0, 0, s * (w / 2 - 0.022) + 0.022, h, d - 0.012, cor, sem='b' if dupla else 'bt', ch=0.004, eixo=1)
            for face in ((1, -1) if dupla else (1,)): k.quina(s * (w / 2 - 0.04) - 0.045, 0.0, d - 0.02 if face > 0 else -0.012, s * (w / 2 - 0.04) + 0.045, h, d + 0.012 if face > 0 else 0.02, cor, sem='b', ch=0.009, eixo=1)
        meio = d / 2 if dupla else 0.012
        k.quina(-w / 2 + 0.03, 0.02, meio - 0.008, w / 2 - 0.03, h - 0.01, meio + 0.008, 'RoofShingleDark', sem='ed', ch=0.002, eixo=0)
        n = max(2, round(h / 0.52))
        passo = (h - 0.12) / n
        for i in range(n + 1):
            yy = 0.1 + i * passo if i == 0 else 0.06 + i * passo
            k.quina(-w / 2 + 0.03, yy - 0.032, 0.012 if not dupla else 0.004, w / 2 - 0.03, yy, d - 0.004, 'PlankDark', sem='ed' + ('' if dupla else 't'), ch=0.007, eixo=0)
            if i < n:
                sobra = 0.06 + (i + 1) * passo - yy
                livros(b, -w / 2 + 0.055, w / 2 - 0.055, yy, meio + 0.012, d - 0.03, sobra - 0.055, seed * 17 + i, cheio)
                if dupla:
                    with b.frame(0, 0, d, 180): livros(b, -w / 2 + 0.055, w / 2 - 0.055, yy, meio + 0.012, d - 0.03, sobra - 0.055, seed * 19 + i, cheio)
        for face in ((1, -1) if dupla else (1,)): k.quina(-w / 2 - 0.02, 0, d - 0.01 if face > 0 else -0.032, w / 2 + 0.02, 0.09, d + 0.032 if face > 0 else 0.01, cor, sem='b', ch=0.012, eixo=0)
        if topo:
            t0 = -0.03 if dupla else 0
            k.quina(-w / 2 - 0.04, h - 0.05, t0, w / 2 + 0.04, h + 0.02, d + 0.03, cor, sem='' if dupla else 't', ch=0.012, eixo=0)
            k.quina(-w / 2 - 0.09, h + 0.018, t0 * 2, w / 2 + 0.09, h + 0.075, d + 0.066, 'PlankDark', sem='' if dupla else 't', ch=0.018, eixo=0)
            k.quina(-w / 2 - 0.06, h + 0.073, t0, w / 2 + 0.06, h + 0.1, d + 0.04, cor, sem='' if dupla else 't', ch=0.008, eixo=0)
        if escada_:
            for s in (-0.2, 0.2): k.viga((w * 0.22 + s, 0.01, d + 0.62), (w * 0.22 + s, h - 0.12, d + 0.05), 0.032, 0.05, 'WoodLight', ch=0.008)
            m = int(h / 0.32) - 1
            for i in range(m):
                t = (i + 0.7) * 0.32 / h
                k.viga((w * 0.22 - 0.195, h * t, d + 0.62 - 0.6 * t), (w * 0.22 + 0.195, h * t, d + 0.62 - 0.6 * t), 0.026, 0.05, 'PlankLight', sem='tf', ch=0.006, giro=90)
        b.solido(-w / 2, 0, 0, w / 2, h, d)


def pilha_livros(b, x, y, z, n=4, seed=1, aberto=False):
    rng = random.Random(seed)
    h = y
    for i in range(n):
        w, d, e = rng.uniform(0.2, 0.29), rng.uniform(0.28, 0.37), rng.uniform(0.045, 0.08)
        with b.frame(x + rng.uniform(-0.025, 0.025), h, z + rng.uniform(-0.025, 0.025), rng.uniform(-35, 35)):
            k, cor = b.m, rng.choice(capas)
            k.tijolo(-w / 2 + 0.004, 0.008, -d / 2 + 0.01, w / 2 - 0.012, e - 0.008, d / 2 - 0.01, 'Paper', sem='bce')
            for yy in (0, e - 0.009): k.tijolo(-w / 2 + 0.002, yy, -d / 2, w / 2, yy + 0.009, d / 2, cor, sem='e')
            k.rings([[(-w / 2 + u, v, s * d / 2) for u, v in ((0.004, 0), (0.004, e), (-0.012, e * 0.82), (-0.016, e / 2), (-0.012, e * 0.18))] for s in (-1, 1)], cor)
            for s in (-0.3, 0.3): k.tijolo(-w / 2 - 0.0195, e * 0.2, s * d - 0.012, -w / 2 - 0.008, e * 0.8, s * d + 0.012, 'AgedGold', sem='d')
        h += e
    if aberto: livro_aberto(b, x, h, z, rng.uniform(-30, 30))
    return h


def livro_aberto(b, x, y, z, yaw=0, s=1.0, cor='Leather', brilha=False):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        for l in (-1, 1): k.quina(l * 0.009, 0, -0.185, l * 0.255, 0.012, 0.185, cor, ch=0.004, eixo=2)
        k.quina(-0.014, 0.001, -0.184, 0.014, 0.016, 0.184, tom(cor), ch=0.004, eixo=2)
        em = b.mg if brilha else k
        folha_ = 'Paper' if not brilha else 'LumeWhite'
        for l in (-1, 1):
            perfil = [(0.0, 0.011), (l * 0.238, 0.011), (l * 0.24, 0.024), (l * 0.19, 0.042), (l * 0.12, 0.053), (l * 0.04, 0.049), (0.0, 0.034)]
            em.rings([[(u, v, zz) for u, v in perfil] for zz in (-0.17, 0.17)], folha_)
            for i in range(5):
                comp = 0.0 if i else 0.03
                a, c = l * 0.05, l * (0.112 - comp)
                e, f = l * 0.128, l * (0.185 - comp - (0.02 if i == 4 else 0))
                zz = -0.12 + i * 0.056
                for u0, v0, u1, v1 in ((a, 0.0575, c, 0.0605), (e, 0.06, f, 0.051)):
                    q = [(u0, v0, zz), (u0, v0, zz + 0.014), (u1, v1, zz + 0.014), (u1, v1, zz)]
                    k.quad(*(q if l > 0 else q[::-1]), 'Soot' if i else 'CastleBanner')
        k.quina(-0.006, 0.034, -0.17, 0.006, 0.039, 0.245, 'CastleBanner', ch=0.001, eixo=2)


def leitoril(b, x, y, z, yaw=0, brilha=False, h=1.12):
    with b.frame(x, y, z, yaw):
        k = b.m
        for g in (0, 90):
            with b.frame(0, 0, 0, g):
                perfil = [(-0.27, 0), (-0.17, 0), (-0.13, 0.025), (0.13, 0.025), (0.17, 0), (0.27, 0), (0.27, 0.045), (0.2, 0.075), (0.09, 0.11), (-0.09, 0.11), (-0.2, 0.075), (-0.27, 0.045)]
                k.chapa(perfil if g == 0 else [(u * 0.8, v - 0.004 * (v > 0.02)) for u, v in perfil], -0.036, 0.036, 'WoodDark')
        k.torneia([(0.06, 0.1), (0.07, 0.13), (0.045, 0.17), (0.04, 0.3), (0.058, 0.36), (0.066, 0.42), (0.058, 0.48), (0.036, 0.55), (0.034, h - 0.26), (0.055, h - 0.22), (0.055, h - 0.18), (0.036, h - 0.15), (0.05, h - 0.055)], 'PlankDark', 8, tampas=(False, False), liso=False)
        for s in (-1, 1):
            with b.frame(s * 0.12, h, 0, 90): k.chapa([(-0.17, -0.114), (0.16, 0.032), (0.17, 0.0), (0.03, -0.2), (-0.03, -0.2), (-0.16, -0.135)], -0.014, 0.014, 'WoodDark')
        k.quina(-0.135, h - 0.2, -0.026, 0.135, h - 0.15, 0.026, 'WoodDark', ch=0.008, eixo=0)
        with b.frame(0, h, 0, 0, 24):
            k.quina(-0.33, -0.032, -0.24, 0.33, -0.002, 0.24, 'PlankDark', ch=0.01, eixo=0)
            for s in (-1, 1): k.quina(s * 0.324 - 0.018, -0.038, -0.246, s * 0.324 + 0.018, 0.012, 0.246, 'WoodDark', ch=0.008, eixo=2)
            k.quina(-0.35, -0.036, 0.226, 0.35, 0.052, 0.256, 'WoodDark', ch=0.009, eixo=0)
            for s in (-1, 1): k.cravo(s * 0.26, 0.01, 0.2565, 0.016, 0.008, 'z', cor='AgedGold')
            livro_aberto(b, 0, -0.001, 0.0, 180, 1.12, 'CastleBannerDark', brilha)
        b.solido(-0.25, 0, -0.2, 0.25, h, 0.2)


def folhas_soltas(b, x, y, z, r=0.5, n=6, seed=1, cor='Paper', camada='m'):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        with b.frame(x + math.cos(a) * d, y + 0.005 + i * 0.0045, z + math.sin(a) * d, rng.random() * 360): getattr(b, camada).quad((-0.1, 0, -0.14), (-0.1, 0, 0.14), (0.1, 0, 0.14), (0.1, 0, -0.14), cor if i % 4 else 'Bone')


def escrivaninha(b, x, y, z, yaw=0, w=1.7, seed=1, vela=True, coisas=True, cor='WoodDark'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, d, h = b.m, 0.8, 0.8
        k.quina(-w / 2 - 0.02, h - 0.045, -d / 2 - 0.01, w / 2 + 0.02, h, d / 2 + 0.01, cor, ch=0.014, eixo=0)
        k.quina(-w / 2 + 0.01, h - 0.07, -d / 2 + 0.02, w / 2 - 0.01, h - 0.044, d / 2 - 0.02, 'RoofShingleDark', ch=0.008, eixo=0)
        k.quina(-w / 2 + 0.2, h - 0.002, -d / 2 + 0.12, w / 2 - 0.2, h + 0.004, d / 2 - 0.07, 'PaintGreen', sem='b', ch=0.002, eixo=0)
        for s in (-1, 1):
            c = s * (w / 2 - 0.225)
            k.quina(c - 0.2, 0.07, -d / 2 + 0.05, c + 0.2, h - 0.068, d / 2 - 0.09, cor, sem='c', ch=0.014, eixo=1)
            k.quina(c - 0.215, 0, -d / 2 + 0.035, c + 0.215, 0.075, d / 2 - 0.072, 'RoofShingleDark', sem='b', ch=0.014)
            for i in range(3):
                y0 = 0.1 + i * 0.208
                k.quina(c - 0.168, y0, d / 2 - 0.1, c + 0.168, y0 + 0.188, d / 2 - 0.068, 'PlankDark', sem='t', ch=0.008, eixo=0)
                k.quina(c - 0.13, y0 + 0.034, d / 2 - 0.07, c + 0.13, y0 + 0.154, d / 2 - 0.0595, 'WoodLight', sem='t', ch=0.005, eixo=0)
                k.cravo(c, y0 + 0.108, d / 2 - 0.0595, 0.018, 0.012, 'z', cor='AgedGold')
                k.argola((c, y0 + 0.082, d / 2 - 0.05), 0.027, 0.0055, 'AgedGold', 6)
        k.quina(-w / 2 + 0.41, 0.16, -d / 2 + 0.07, w / 2 - 0.41, h - 0.066, -d / 2 + 0.09, 'PlankDark', sem='ed', ch=0.004, eixo=0)
        k.quina(-w / 2 + 0.41, h - 0.15, d / 2 - 0.12, w / 2 - 0.41, h - 0.066, d / 2 - 0.1, cor, sem='ed', ch=0.006, eixo=0)
        if coisas:
            folhas_soltas(b, -0.1, h + 0.0035, 0.05, 0.26, 6, seed)
            pilha_livros(b, w / 2 - 0.26, h, -0.12, rng.randint(2, 4), seed)
            u = -w / 2 + 0.26
            k.torneia([(0.036, 0), (0.04, 0.012), (0.034, 0.05), (0.018, 0.06), (0.02, 0.075), (0.012, 0.075)], 'DeepBlue', 7, (u, h, -0.12), liso=False)
            k.path([(u, h + 0.05, -0.12), (u + 0.03, h + 0.16, -0.15), (u + 0.09, h + 0.3, -0.2)], (0.004, 0.017, 0.002), 4, 'EyeWhite', smooth=False)
        if vela: castical(b, -w / 2 + 0.5, h, -0.24, 1)
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def globo(b, x, y, z, r=0.42, seed=1, cor='CastleRoof', terra='AgedGold'):
    k = b.m
    with b.frame(x, y, z):
        k.torneia([(r * 0.5, 0.06), (r * 0.52, 0.075), (r * 0.52, 0.105), (r * 0.3, 0.12), (0.03, 0.14), (0.026, 0.3), (0.045, 0.33), (0.026, 0.36), (0.026, 0.5), (0.05, 0.53), (0.05, 0.56), (0.02, 0.6)], 'WoodDark', 8, liso=False)
        for i in range(4):
            a = math.tau * i / 4 + 0.4
            k.path([(math.cos(a) * r * 0.42, 0.085, math.sin(a) * r * 0.42), (math.cos(a) * r * 0.85, 0.05, math.sin(a) * r * 0.85), (math.cos(a) * r * 1.0, 0.026, math.sin(a) * r * 1.0)], (0.03, 0.026, 0.026), 5, 'WoodDark', smooth=False)
        c = Vector((0, 0.66 + r, 0))
        for i in range(4):
            a = math.tau * i / 4 + 0.4
            k.path([(math.cos(a) * 0.03, 0.55, math.sin(a) * 0.03), (math.cos(a) * r * 0.75, 0.58, math.sin(a) * r * 0.75), (math.cos(a) * r * 1.13, 0.66 + r * 0.45, math.sin(a) * r * 1.13), (math.cos(a) * r * 1.16, c.y, math.sin(a) * r * 1.16)], (0.018, 0.02, 0.018, 0.018), 4, 'WoodDark', (False, False), False)
        k.torneia([(r * 1.075, -0.028), (r * 1.235, -0.022), (r * 1.235, 0.022), (r * 1.075, 0.028), (r * 1.075, -0.028)], 'WoodLight', 14, tuple(c), tampas=(False, False), liso=False)
        k.torneia([(r * 1.1, 0.026), (r * 1.1, 0.034), (r * 1.19, 0.032), (r * 1.19, 0.022)], 'AgedGold', 14, tuple(c), tampas=(False, False), liso=False)
        with b.frame(c.x, c.y, c.z, 30, 0, 23):
            k.torneia([(r * 1.025, -0.016), (r * 1.06, -0.016), (r * 1.06, 0.016), (r * 1.025, 0.016), (r * 1.025, -0.016)], 'AgedGold', 15, eixo='z', tampas=(False, False), liso=False)
            for s in (-1, 1): k.torneia([(0.02, 0.985 * r), (0.02, 1.04 * r), (0.032, 1.05 * r), (0.032, 1.09 * r), (0.01, 1.12 * r)] if s > 0 else [(0.01, -1.12 * r), (0.032, -1.09 * r), (0.032, -1.05 * r), (0.02, -1.04 * r), (0.02, -0.985 * r)], 'AgedGold', 6, liso=False)
            k.blob((0, 0, 0), r, lambda d: 'EyeWhite' if abs(d.y) > 0.93 else terra if noise.noise(d * 1.25 + Vector((seed, 2, 5))) + 0.45 * noise.noise(d * 3.4 + Vector((7, seed, 1))) > 0.07 else cor, 2)
        b.casco([(math.cos(math.tau * i / 6) * r, yy, math.sin(math.tau * i / 6) * r) for i in range(6) for yy in (0, c.y + r * 0.7)])


def armila(b, x, y, z, r=0.8, cor='AgedGold', luz_='LumeCyan', camada='m', brilho='mg'):
    k = getattr(b, camada)
    with b.frame(x, y, z):
        k.torneia([(r * 0.52, 0), (r * 0.52, 0.05), (r * 0.42, 0.08), (r * 0.36, 0.12)], 'CastleStoneDark', 8, liso=False)
        k.torneia([(0.12, 0.115), (0.13, 0.14), (0.05, 0.18), (0.042, 0.34), (0.075, 0.38), (0.042, 0.43), (0.05, 0.6), (0.085, 0.64), (0.05, 0.7)], cor, 7, liso=False)
        n = 20
        aro = lambda a, l, e, c: k.torneia([(a - l, -e), (a, -e), (a, e), (a - l, e), (a - l, -e)], c, n, tampas=(False, False), liso=False)
        for g in (0, 90, 180, 270):
            t = math.radians(g + 45)
            k.path([(math.cos(t) * 0.04, 0.66, math.sin(t) * 0.04), (math.cos(t) * r * 0.75, 0.7 + r * 0.24, math.sin(t) * r * 0.75), (math.cos(t) * r * 1.06, 0.7 + r, math.sin(t) * r * 1.06)], (0.024, 0.02, 0.018), 4, 'AgedGoldDark', smooth=False)
        with b.frame(0, 0.7 + r, 0):
            aro(r * 1.1, 0.075, 0.018, 'AgedGoldDark')
            with b.frame(0, 0, 0, 24, 0, 23):
                k.tube((0, -r * 0.99, 0), (0, r * 0.99, 0), 0.012, None, 5, cor, smooth=False)
                for i, (yaw, q, c) in enumerate(((0, 1.0, cor), (62, 0.91, 'AgedGoldDark'), (124, 0.82, cor))):
                    with b.frame(0, 0, 0, yaw, 90): aro(r * q, 0.034, 0.018, c)
                aro(r * 0.905, 0.03, 0.026, cor)
                for s in (-1, 1): k.blob((0, s * r * 1.0, 0), 0.034, cor, 0)
                getattr(b, brilho).blob((0, 0, 0), r * 0.17, luz_, 1 if r > 0.5 else 0, smooth=True)
                k.torneia([(r * 0.172, -0.014), (r * 0.21, 0), (r * 0.172, 0.014)], 'AgedGoldDark', 10, tampas=(False, False), liso=False)
                with b.frame(0, 0, 0, 40): 
                    k.viga((r * 0.55, 0, -0.0), (r * 0.17, 0, 0), 0.01, 0.01, cor)
                    k.blob((r * 0.56, 0, 0), r * 0.055, 'CastleRoof', 0, smooth=True)
                    k.viga((-r * 0.7, 0, 0.0), (-r * 0.17, 0, 0), 0.01, 0.01, cor)
                    k.blob((-r * 0.7, 0, 0), r * 0.04, 'CastleBanner', 0, smooth=True)
        c = Vector((x, y + 0.7 + r, z))
    b.casco([(x + math.cos(math.tau * i / 6) * r * 0.7, yy, z + math.sin(math.tau * i / 6) * r * 0.7) for i in range(6) for yy in (y, c.y + r * 0.6)])


def telescopio(b, x, y, z, yaw=0, inclina=28, s=1.0):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        pe = lambda i, t: (math.cos(math.tau * i / 3 + 0.5) * (0.56 - 0.5 * t), 1.2 * t, math.sin(math.tau * i / 3 + 0.5) * (0.56 - 0.5 * t))
        for i in range(3):
            for g in (-1, 1):
                a = math.tau * i / 3 + 0.5
                l = Vector((-math.sin(a), 0, math.cos(a))) * 0.028 * g
                k.viga(Vector(pe(i, 0.42)) + l, Vector(pe(i, 1.0)) + l, 0.022, 0.034, 'WoodDark')
            k.viga(pe(i, 0.02), pe(i, 0.55), 0.03, 0.036, 'PlankDark')
            k.torneia([(0.004, 0), (0.024, 0.05)], 'AgedGoldDark', 5, pe(i, 0), liso=False)
            k.viga(pe(i, 0.46), (0, 0.5, 0), 0.016, 0.02, 'AgedGoldDark')
        k.torneia([(0.03, 0.485), (0.03, 0.515)], 'AgedGoldDark', 6, liso=False)
        k.torneia([(0.06, 1.15), (0.09, 1.17), (0.09, 1.22), (0.035, 1.25), (0.035, 1.3)], 'AgedGoldDark', 8, liso=False)
        k.quina(-0.115, 1.22, -0.035, 0.115, 1.25, 0.035, 'AgedGoldDark', ch=0.006, eixo=0)
        for g in (-1, 1):
            k.quina(g * 0.115 - 0.012, 1.22, -0.035, g * 0.115 + 0.012, 1.37, 0.035, 'AgedGoldDark', ch=0.005, eixo=1)
            k.torneia([(0.03, -0.022), (0.03, 0.022)], 'AgedGold', 8, (g * 0.13, 1.32, 0), 'x', liso=False)
        with b.frame(0, 1.32, 0, 0, -inclina):
            k.torneia([(0.034, -0.92), (0.05, -0.915), (0.05, -0.89), (0.032, -0.87), (0.032, -0.76), (0.058, -0.75), (0.058, -0.72), (0.05, -0.71), (0.052, -0.3), (0.075, -0.29), (0.075, -0.26), (0.068, -0.25)], 'AgedGoldDark', 10, eixo='z', tampas=(True, False), liso=False)
            k.torneia([(0.068, -0.26), (0.072, 0.4), (0.09, 0.42), (0.09, 0.47), (0.084, 0.48)], 'AgedGold', 10, eixo='z', tampas=(False, False), liso=False)
            for zz in (-0.12, 0.14): k.torneia([(0.07, -0.03), (0.082, -0.022), (0.082, 0.022), (0.07, 0.03)], 'Leather' if zz < 0 else 'AgedGoldDark', 10, (0, 0, zz), 'z', (False, False), False)
            k.torneia([(0.084, 0.47), (0.09, 1.2), (0.125, 1.24), (0.125, 1.38), (0.105, 1.38), (0.105, 1.3)], 'AgedGold', 10, eixo='z', tampas=(False, False), liso=False)
            b.mg.torneia([(0.1055, 1.3), (0.06, 1.322)], 'LumeBlue', 10, eixo='z', tampas=(False, True), liso=False)
            k.torneia([(0.02, 0), (0.02, 0.03), (0.032, 0.032), (0.032, 0.05)], 'AgedGoldDark', 7, (0.05, 0, -0.5), 'x', liso=False)
            k.torneia([(0.018, -0.24), (0.018, 0.1), (0.026, 0.12), (0.026, 0.17)], 'AgedGoldDark', 6, (0, 0.115, -0.2), 'z', liso=False)
            for zz in (-0.36, -0.12): k.viga((0, 0.06, zz), (0, 0.11, zz), 0.014, 0.014, 'AgedGoldDark')
        b.casco([(math.cos(math.tau * i / 6) * 0.4, yy, math.sin(math.tau * i / 6) * 0.4) for i in range(6) for yy in (0, 1.4)])


def caldeirao(b, x, y, z, s=1.0, tripe=True, cheio='CastleBannerDark', fogo=True, corrente=0.0):
    with b.frame(x, y + (0.3 * s if tripe else 0), z, 0, 0, 0, s):
        k, n = b.m, 11
        k.torneia([(0.12, 0), (0.24, 0.045), (0.345, 0.15), (0.385, 0.29), (0.37, 0.42), (0.315, 0.51), (0.33, 0.54), (0.375, 0.56), (0.375, 0.585), (0.315, 0.585), (0.285, 0.52), (0.3, 0.46)], 'Soot', n, tampas=(True, False))
        k.torneia([(0.386, 0.3), (0.396, 0.312), (0.392, 0.342), (0.379, 0.352)], 'MetalDark', n, tampas=(False, False), liso=False)
        em = b.mg if cheio.startswith(('Lume', 'Fungus')) else k
        em.pol([(math.cos(-math.tau * (i + 0.5) / n) * 0.301, 0.47, math.sin(-math.tau * (i + 0.5) / n) * 0.301) for i in range(n)], cheio)
        for i in range(5): em.blob((math.cos(i * 2.3) * 0.05 * (i + 0.6), 0.47, math.sin(i * 2.3) * 0.05 * (i + 0.6)), 0.03 + 0.007 * (i % 3), cheio, 0, squash=0.0)
        for g in (-1, 1):
            k.torneia([(0.028, -0.01), (0.028, 0.03)], 'MetalDark', 6, (g * 0.37, 0.47, 0), 'x', liso=False)
            k.argola((g * 0.4, 0.4, 0), 0.07, 0.012, 'MetalLight', 8, 'x', 4)
        with b.frame(0.1, 0.46, -0.06, 30, 0, -24):
            k.viga((0, -0.06, 0), (0, 0.42, 0), 0.028, 0.02, 'WoodLight')
        if tripe:
            for i in range(3):
                a = math.tau * i / 3
                k.path([(math.cos(a) * 0.3, 0.12, math.sin(a) * 0.3), (math.cos(a) * 0.37, -0.05, math.sin(a) * 0.37), (math.cos(a) * 0.4, -0.27, math.sin(a) * 0.4), (math.cos(a) * 0.45, -0.3, math.sin(a) * 0.45)], (0.036, 0.03, 0.024, 0.03), 5, 'MetalDark', smooth=False)
            if fogo:
                for i in range(4):
                    a = math.tau * i / 4 + 0.5
                    p, q = Vector((math.cos(a) * 0.31, -0.255, math.sin(a) * 0.31)), Vector((math.cos(a + 0.5) * -0.03, -0.2, math.sin(a + 0.5) * -0.03))
                    k.tube(p, q, 0.04, 0.035, 6, 'BarkDark', smooth=False)
                    k.tube(p - (q - p).normalized() * 0.004, p, 0.03, None, 6, 'LogEnd', smooth=False)
                for i in range(6): b.mg.blob((math.cos(i * 1.05 + 0.2) * 0.13, -0.272, math.sin(i * 1.05 + 0.2) * 0.13), 0.038 + 0.01 * (i % 2), 'Ember' if i % 2 else 'Fire', 0, squash=-0.026)
                for i in range(9): k.blob((math.cos(math.tau * i / 9) * 0.56, -0.26, math.sin(math.tau * i / 9) * 0.56), (0.1, 0.075, 0.09), ('CastleStoneDark', 'CastleStone')[i % 2], 0, 0.14, i, squash=-0.04)
                chama(b, 0, -0.28, 0, 1.0, 'pv', 2)
                b.marca('tocha', '', 0, -0.22, 0, 0, 7)
        if corrente > 0:
            for g in (-1, 1): k.path([(g * 0.4, 0.46, 0), (g * 0.3, 0.72, 0), (0, 0.86, 0)], 0.012, 4, 'MetalDark', smooth=False)
            corrente_ferro(b, (0, 0.84, 0), (0, 0.55 + corrente, 0), 0.12, camada='m')
        b.casco([(math.cos(math.tau * i / 6) * 0.36, yy, math.sin(math.tau * i / 6) * 0.36) for i in range(6) for yy in (-0.3 if tripe else 0, 0.55)])


def prateleira(b, x, y, z, yaw=0, w=1.8, niveis=2, coisas='potes', seed=1, d=0.3, passo=0.42):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'prateleira', w, 0, niveis * passo)
        k = b.m
        for i in range(niveis):
            yy = i * passo
            k.quina(-w / 2, yy - 0.036, 0, w / 2, yy, d, 'PlankDark', sem='t', ch=0.009, eixo=0)
            k.quina(-w / 2 + 0.03, yy - 0.09, 0, w / 2 - 0.03, yy - 0.034, 0.024, 'WoodDark', sem='t', ch=0.005, eixo=0)
            for s in (-1, 1):
                with b.frame(s * (w / 2 - 0.16), yy - 0.034, 0, 90): k.chapa([(0, 0), (-d + 0.045, 0), (-d + 0.05, -0.035), (-0.12, -0.1), (-0.055, -0.21), (0, -0.23)], -0.02, 0.02, 'WoodDark')
            if coisas == 'livros': livros(b, -w / 2 + 0.05, w / 2 - 0.05, yy, 0.012, d - 0.04, passo - 0.12, seed + i, 0.75)
            else:
                u = -w / 2 + 0.12
                while u < w / 2 - 0.1:
                    q = rng.random()
                    if coisas == 'pocoes' and q < 0.7: frasco(b, u, yy, d * 0.52, rng.choice(('LumeCyan', 'FungusGlow', 'LumeViolet', 'TorchGlow', 'GeodePink')), rng.randint(0, 2), rng.uniform(1.0, 1.3))
                    elif q < 0.35: jarro(b, u, yy, d * 0.5, rng.choice(('RoofTileDark', 'CastleRoof', 'Clay')), 0.7, False)
                    elif q < 0.65: pote(b, u, yy, d * 0.5, rng.choice(('Clay', 'KhakiLight', 'PlasterOchre', 'CastleStoneLight')), rng.uniform(0.14, 0.22))
                    elif q < 0.85: caneco(b, u, yy, d * 0.5, rng.choice(('HollowSteel', 'WoodDark')))
                    u += rng.uniform(0.17, 0.28)


def cozinha_forno(b, x, y, z, yaw=0, w=2.4, aceso=True, teto=None):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'forno', w, 0, 1.9)
        k, rng = b.d, random.Random(5)
        b.k.tijolo(-w / 2, 0, 0, w / 2, 0.86, 1.45, 'CastleStoneDark', sem='b')
        boca = lambda s, v: abs(s - w / 2) < 0.46 and v < 0.6
        alvenaria(k, (-w / 2, 1.45), (w / 2, 1.45), 0.0, 0.86, 0.215, seed=3, livre=boca)
        alvenaria(k, (w / 2, 1.45), (w / 2, 0), 0.0, 0.86, 0.215, seed=4)
        alvenaria(k, (-w / 2, 0), (-w / 2, 1.45), 0.0, 0.86, 0.215, seed=5)
        k.quina(-w / 2 - 0.05, 0.86, 0, w / 2 + 0.05, 0.96, 1.52, 'CastleStoneLight', sem='bt', ch=0.022, eixo=0)
        k.quina(-0.42, 0.02, 1.4, 0.42, 0.62, 1.456, 'Soot', sem='bt')
        for sx in (-1, 1): k.quina(sx * 0.43 - 0.05, 0, 1.42, sx * 0.43 + 0.05, 0.6, 1.5, 'CastleStoneLight', sem='bt', ch=0.012)
        k.quina(-0.52, 0.58, 1.42, 0.52, 0.68, 1.505, 'CastleStoneLight', sem='t', ch=0.014, eixo=0)
        for i in range(9):
            u, v = -0.3 + (i % 4) * 0.2 + (0.1 if i >= 4 else 0), 0.075 + (i // 4) * 0.13
            if abs(u) > 0.36: continue
            k.tube((u, v, 1.44), (u, v, 1.5), 0.066, None, 6, 'BarkDark', smooth=False)
            k.tube((u, v, 1.5), (u, v, 1.503), 0.052, None, 6, 'LogEnd', smooth=False)
        n, m = 10, 4
        p = lambda a, e, r=1.0: (-math.cos(math.pi * a / n) * math.cos(math.pi / 2 * e / m) * w * 0.42 * r, 0.955 + math.sin(math.pi / 2 * e / m) * 0.92 * r, 0.62 + (math.sin(math.pi * a / n)) * math.cos(math.pi / 2 * e / m) * 0.72 * r)
        for j in range(m):
            for i in (0, n):
                a, c = p(i, j), p(i, j + 1)
                q = [(a[0], a[1], 0), a, c, (c[0], c[1], 0)]
                k.quad(*(q if i == 0 else q[::-1]), 'Brick' if j == 0 else 'Clay')
            for i in range(n):
                if j < 2 and i in (4, 5): continue
                q = [p(i, j), p(i + 1, j), p(i + 1, j + 1), p(i, j + 1)]
                cor = 'Brick' if j == 0 else 'AdobeDark' if j == 2 and 4 <= i <= 5 else 'Clay'
                if j == m - 1: k.tri(q[0], q[1], q[2], cor)
                else: k.quad(*q, cor)
        k.torneia([(0.17, 0), (0.17, 0.7), (0.21, 0.72), (0.21, 0.8), (0.13, 0.8), (0.12, 0.6)], 'CastleStone', 8, (0, 1.75, 0.42), tampas=(False, True), liso=False)
        if teto and teto > 2.6:
            k.tube((0, 2.45, 0.42), (0, teto + 0.02, 0.42), 0.13, None, 8, 'CastleStone', (False, False))
            k.torneia([(0.13, -0.08), (0.2, -0.05), (0.2, 0.0)], 'CastleStoneDark', 8, (0, teto, 0.42), tampas=(False, False), liso=False)
        fundo_ = [(p(0, j)[0], p(0, j)[1], 0.004) for j in range(m + 1)] + [(p(n, j)[0], p(n, j)[1], 0.004) for j in range(m - 1, -1, -1)]
        k.pol(fundo_, 'CastleStoneDark')
        with b.frame(0, 0.96, 1.24):
            f = dict(tipo='arco', w=0.8, lo=0.0, hi=0.62, flecha=0.4, c=0)
            cam = caminho_vao(f, 6)
            fora = [(u * 1.32, v * 1.22 if v > 0 else v) for u, v in cam]
            for i in range(len(cam) - 1):
                a, c, d, e = cam[i], cam[i + 1], fora[i + 1], fora[i]
                k.rings([[(q[0], q[1], zz) for q in (a, c, d, e)] for zz in (-0.3, 0.14)] + [[(q[0] * 0.985 + (a[0] + d[0]) / 2 * 0.015, q[1], 0.155) for q in (a, c, d, e)]], 'Brick')
            k.pol([(u, v, -0.295) for u, v in reversed(cam)], 'Soot')
            k.quina(-0.4, -0.004, -0.3, 0.4, 0.012, 0.13, 'Soot', sem='b')
            if aceso:
                for i in range(9): b.g.blob((-0.27 + (i % 5) * 0.135, 0.035, -0.12 + 0.12 * (i // 5)), 0.042 + 0.012 * (i % 2), 'Ember' if i % 2 else 'Fire', 0, squash=-0.02)
                chama(b, 0, 0.02, -0.06, 1.0, 'pv', 4)
                b.marca('tocha', '', 0, 0.12, -0.02, 0, 8)
        with b.frame(w / 2 - 0.16, 0.0, 1.62, 0, -7):
            k.viga((0, 0.05, 0), (0, 1.62, 0), 0.044, 0.044, 'WoodLight')
            k.chapa([(-0.13, 1.5), (0.13, 1.5), (0.15, 1.72), (0.09, 1.86), (-0.09, 1.86), (-0.15, 1.72)], -0.012, 0.012, 'PlankLight')
        b.solido(-w / 2, 0, 0, w / 2, 1.7, 1.45)


def presunto(k):
    k.tube((0, -0.004, 0), (0, -0.034, 0), 0.013, 0.016, 6, 'ScorpionDark', smooth=False)
    k.torneia([(0.02, -0.04), (0.023, -0.044), (0.023, -0.052), (0.02, -0.056)], 'Rope', 6, liso=False)
    n, perfil = 16, [(-0.034, 0.016), (-0.09, 0.018), (-0.14, 0.024), (-0.18, 0.044), (-0.23, 0.07), (-0.29, 0.092), (-0.35, 0.104), (-0.41, 0.1), (-0.46, 0.08), (-0.5, 0.045), (-0.518, 0.012)]
    aneis = [[(min(math.sin(math.tau * (q + 0.5) / n) * r, r * 0.42), y, math.cos(math.tau * (q + 0.5) / n) * r * 0.78 + r * 0.08) for q in range(n)] for y, r in perfil]
    cor = lambda i, q: 'Leather' if i < 3 else 'TimberRed' if math.sin(math.tau * (q + 1) / n) > 0.5 else 'MushroomCream' if math.sin(math.tau * (q + 1) / n) > 0.15 else 'Leather'
    k.rings(aneis, cor)


def carnes(b, x, y, z, yaw=0, w=1.6, n=5, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tube((-w / 2, 0, 0), (w / 2, 0, 0), 0.026, None, 6, 'MetalDark', smooth=False)
        for s in (-1, 1): k.torneia([(0.026, 0), (0.044, 0.01), (0.044, 0.03), (0.02, 0.045)], 'MetalDark', 6, (s * w / 2 - (0.045 if s < 0 else 0), 0, 0), 'x', liso=False)
        for s in (-1, 1):
            u = s * (w / 2 - 0.14)
            cima = raio(b.mat @ Vector((u, 0.04, 0)), (b.mat.to_3x3() @ Vector((0, 1, 0))).normalized(), 6.0)
            atras = raio(b.mat @ Vector((u, 0.0, -0.04)), (b.mat.to_3x3() @ Vector((0, 0, -1))).normalized(), 0.8)
            if cima and (cima <= 1.8 or not atras):
                k.tube((u, 0.0, 0), (u, 0.04 + cima + 0.02, 0), 0.011, None, 4, 'MetalDark', (False, False), False)
                k.quina(u - 0.045, 0.04 + cima - 0.015, -0.045, u + 0.045, 0.04 + cima + 0.005, 0.045, 'MetalDark', ch=0.006)
                continue
            if atras:
                k.viga((u, 0.0, 0.0), (u, 0.0, -0.04 - atras - 0.02), 0.022, 0.03, 'MetalDark')
                k.quina(u - 0.05, -0.06, -0.04 - atras - 0.004, u + 0.05, 0.06, -0.04 - atras + 0.012, 'MetalDark', ch=0.005)
        ordem = ['presunto', 'linguica', 'frigideira', 'ervas', 'alho', 'panela']
        rng.shuffle(ordem)
        for i in range(n):
            u = -w / 2 + w * (i + 0.5) / n
            tipo = ordem[i % len(ordem)]
            k.path([(u, 0.012, -0.03), (u, 0.031, 0), (u, 0.012, 0.03), (u, -0.05, 0.03), (u, -0.1, 0), (u, -0.085, -0.025)], 0.0065, 4, 'MetalLight', smooth=False)
            with b.frame(u, -0.08, 0, rng.uniform(-14, 14)):
                if tipo == 'presunto':
                    presunto(k)
                elif tipo == 'linguica':
                    for q in range(5): k.torneia([(0.008, 0.045), (0.03, 0.03), (0.034, 0), (0.03, -0.03), (0.008, -0.045)], 'Leather' if q % 2 else 'ScorpionDark', 6, (math.sin(q * 1.5) * 0.016, -0.06 - q * 0.085, math.cos(q * 1.5) * 0.012))
                elif tipo == 'frigideira':
                    k.viga((0, 0.0, 0), (0, -0.27, 0), 0.024, 0.01, 'MetalDark')
                    k.torneia([(0.125, -0.02), (0.14, 0.012), (0.132, 0.012), (0.118, -0.012)], 'MetalDark', 11, (0, -0.39, 0), 'z', liso=False)
                elif tipo == 'panela':
                    k.path([(-0.085, -0.13, 0), (-0.07, -0.05, 0), (0, -0.01, 0), (0.07, -0.05, 0), (0.085, -0.13, 0)], 0.007, 4, 'MetalDark', smooth=False)
                    k.torneia([(0.07, -0.29), (0.1, -0.26), (0.098, -0.13), (0.108, -0.12), (0.088, -0.12), (0.086, -0.17)], 'CopperWorn', 9, liso=False)
                elif tipo == 'alho':
                    k.viga((0, 0, 0), (0, -0.42, 0), 0.014, 0.014, 'Hay')
                    for q in range(7): k.torneia([(0.006, 0.05), (0.028, 0.012), (0.026, -0.018), (0.006, -0.03)], 'MushroomCream', 6, (math.cos(q * 2.4) * 0.03, -0.1 - q * 0.048, math.sin(q * 2.4) * 0.03))
                else:
                    k.torneia([(0.02, -0.02), (0.017, -0.06), (0.02, -0.075)], 'Rope', 6, liso=False)
                    for q in range(6):
                        a = math.tau * q / 6
                        k.path([(0, -0.03, 0), (math.cos(a) * 0.035, -0.16, math.sin(a) * 0.035), (math.cos(a) * 0.07, -0.32, math.sin(a) * 0.07)], (0.008, 0.028, 0.003), 4, ('CavernMoss', 'PineLight', 'CavernGrass')[q % 3], smooth=False)


def altar_lume(b, x, y, z, yaw=0, w=2.6, cor='CastleStoneLight', pano='CastleBanner', cristal=True, brilho='LumeCyan'):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-w / 2 - 0.47, 0, -0.87, w / 2 + 0.47, 0.15, 1.07, 'CastleStoneDark', sem='bc')
        b.k.quina(-w / 2 - 0.5, 0.145, -0.9, w / 2 + 0.5, 0.2, 1.1, 'CastleStone', ch=0.016, eixo=0)
        b.solido(-w / 2 - 0.5, 0, -0.9, w / 2 + 0.5, 0.2, 1.1)
        b.k.tijolo(-w / 2 + 0.17, 0.2, -0.43, w / 2 - 0.17, 1.05, 0.43, cor, sem='bc')
        b.d.quina(-w / 2 + 0.1, 0.2, -0.5, w / 2 - 0.1, 0.3, 0.5, 'CastleStone', sem='b', ch=0.024, eixo=0)
        b.d.quina(-w / 2 + 0.08, 0.99, -0.51, w / 2 - 0.08, 1.06, 0.51, 'CastleStone', ch=0.024, eixo=0)
        b.k.quina(-w / 2, 1.055, -0.58, w / 2, 1.2, 0.58, cor, ch=0.026, eixo=0)
        b.solido(-w / 2, 0.2, -0.55, w / 2, 1.2, 0.55)
        for g in (-1, 1):
            for u in (-w / 2 + 0.24, -w * 0.2, w * 0.2, w / 2 - 0.24): b.d.torneia([(0.075, 0.29), (0.075, 0.33), (0.05, 0.36), (0.046, 0.86), (0.075, 0.92), (0.075, 1.0)], cor, 7, (u, 0, g * 0.44), tampas=(False, False), liso=False)
            for u in (-w * 0.33, w * 0.33):
                l = w * 0.055
                b.d.chapa([(u - l, 0.4), (u + l, 0.4), (u + l, 0.74), (u, 0.88), (u - l, 0.74)], 0.425, 0.45, 'CastleStone', ch=0.01) if g > 0 else None
        k = b.m
        k.quina(-0.42, 1.198, -0.59, 0.42, 1.208, 0.597, pano, sem='b', ch=0.003, eixo=2)
        for g in (1, -1):
            with b.frame(0, 0, 0, 0 if g > 0 else 180):
                k.chapa([(-0.42, 1.207), (0.42, 1.207), (0.42, 0.62), (0, 0.42), (-0.42, 0.62)], 0.585, 0.6, pano)
                for (u0, v0), (u1, v1) in (((-0.42, 0.66), (0, 0.46)), ((0, 0.46), (0.42, 0.66))): k.rings([[(u0, v0 + d, zz) for d, zz in ((-0.05, 0.594), (0, 0.594), (0, 0.6055), (-0.05, 0.6055))], [(u1, v1 + d, zz) for d, zz in ((-0.05, 0.594), (0, 0.594), (0, 0.6055), (-0.05, 0.6055))]], 'AgedGold')
                emblema_lume(k, 0, 0.86, 0.608, 0.2, 'AgedGold')
                k.blob((0, 0.39, 0.592), 0.035, 'AgedGold', 0)
        for u in (-w * 0.36, w * 0.36): castical(b, u, 1.199, 0, 3)
        with b.frame(-0.68, 1.2, 0.2, 14): livro_aberto(b, 0, 0, 0, 0, 0.8, 'CastleBannerDark')
        caneco(b, w * 0.2, 1.2, 0.12, 'AgedGold', 1.3, True)
        if cristal:
            b.d.torneia([(0.24, 1.205), (0.25, 1.23), (0.2, 1.27), (0.15, 1.3), (0.15, 1.34), (0.2, 1.4), (0.19, 1.43), (0.12, 1.41)], 'AgedGold', 9, liso=False)
            for i, (u, h, g) in enumerate(((0, 1.0, 0), (-0.1, 0.62, 18), (0.11, 0.72, -14), (0.03, 0.5, -5))):
                with b.frame(u, 1.36, 0.02 * i, 0, 0, g):
                    cristal_ponta(b.g, 0, 0, 0, 0.09, h, brilho if i % 2 == 0 else 'LumeWhite', i)
            luz(b, 0, 2.3, 0.3, brilho, 8, 1.8, 0.05, 0.8)


def banco_capela(b, x, y, z, yaw=0, w=2.6, cor='WoodDark', quebrado=False):
    with b.frame(x, y, z, yaw, 0, 7 if quebrado else 0):
        k = b.m
        claro = 'PlankDark'
        for i in range(2): k.quina(-w / 2 + 0.02, 0.425, -0.2 + i * 0.212, w / 2 - 0.02, 0.47, 0.006 + i * 0.212, claro if i else 'WoodLight', sem='ed', ch=0.012, eixo=0)
        k.quina(-w / 2 + 0.02, 0.36, 0.17, w / 2 - 0.02, 0.43, 0.195, cor, sem='ed', ch=0.006, eixo=0)
        with b.frame(0, 0.5, -0.215, 0, -7):
            for i in range(2): k.quina(-w / 2 + 0.02, 0.04 + i * 0.205, -0.02, w / 2 - 0.02, 0.24 + i * 0.205, 0.016, claro if i % 2 else 'WoodLight', sem='ed', ch=0.007, eixo=0)
            k.quina(-w / 2 + 0.01, 0.445, -0.034, w / 2 - 0.01, 0.5, 0.034, cor, sem='ed', ch=0.012, eixo=0)
            k.quina(-w / 2 + 0.02, 0.26, -0.13, w / 2 - 0.02, 0.285, -0.018, cor, sem='ed', ch=0.006, eixo=0)
            for u in (-w * 0.25, w * 0.25): k.quina(u - 0.12, 0.284, -0.115, u + 0.12, 0.325, -0.03, 'CastleBannerDark', ch=0.008, eixo=0)
        n = 2 if w < 3.2 else 3
        for i in range(n):
            u = -w / 2 + w * i / (n - 1)
            p = [(0.3, 0), (0.3, 0.98), (0.27, 1.06), (0.2, 1.08), (0.15, 1.02), (0.06, 0.72), (-0.1, 0.62), (-0.24, 0.6), (-0.27, 0.54), (-0.2, 0.44), (-0.2, 0.1), (-0.26, 0.05), (-0.26, 0)]
            with b.frame(u, 0, 0, 90):
                k.chapa(p, -0.036, 0.036, cor)
                if i in (0, n - 1):
                    g = 1 if i else -1
                    m = [(0.24, 0.14), (0.24, 0.88), (0.17, 0.86), (0.08, 0.62), (-0.14, 0.52), (-0.14, 0.14)]
                    k.chapa(m, 0.034 if g > 0 else -0.044, 0.044 if g > 0 else -0.034, claro)
            k.quina(u - 0.055, 0, -0.32, u + 0.055, 0.045, 0.28, cor, sem='b', ch=0.012, eixo=2)
        k.quina(-w / 2 + 0.02, 0.12, -0.03, w / 2 - 0.02, 0.17, 0.03, cor, sem='ed', ch=0.008, eixo=0)
        b.casco([(sx * w / 2, yy, zz) for sx in (-1, 1) for yy, zz in ((0, 0.22), (0, -0.28), (0.46, 0.22), (0.98, -0.28), (0.98, -0.2))])


def sarcofago(b, x, y, z, yaw=0, efigie=True, aberto=False, cor='CastleStone', tampa_='CastleStoneLight', seed=1, brilho=None):
    with b.frame(x, y, z, yaw):
        k, e = b.k, b.d
        k.quina(-0.64, 0, -1.27, 0.64, 0.1, 1.27, 'CastleStoneDark', sem='b', ch=0.02, eixo=2)
        k.quina(-0.57, 0.1, -1.19, 0.57, 0.2, 1.19, cor, sem='b', ch=0.03, eixo=2)
        for g in (-1, 1):
            k.tijolo(g * 0.45 - 0.05, 0.2, -1.12, g * 0.45 + 0.05, 0.8, 1.12, cor, sem='b')
            k.tijolo(-0.4, 0.2, g * 1.06 - 0.06, 0.4, 0.8, g * 1.06 + 0.06, cor, sem='bed')
        for g in (-1, 1):
            for i in range(4):
                c = -0.78 + i * 0.52
                with b.frame(g * 0.5, 0, c, 90 * g):
                    e.chapa([(-0.19, 0.27), (0.19, 0.27), (0.19, 0.55), (0, 0.72), (-0.19, 0.55)], -0.004, 0.01, 'CastleStoneDark')
                    e.chapa([(-0.05, 0.3), (0.05, 0.3), (0.075, 0.5), (0, 0.65), (-0.075, 0.5)], 0.006, 0.03, tampa_, ch=0.01)
            for i in range(5): e.quina(g * 0.505 - 0.02, 0.2, -1.04 + i * 0.52 - 0.045, g * 0.505 + 0.026, 0.78, -1.04 + i * 0.52 + 0.045, cor, sem='bc' + ('e' if g > 0 else 'd'), ch=0.012, eixo=1)
            with b.frame(0, 0, g * 1.12, 0 if g > 0 else 180):
                e.chapa([(-0.3, 0.27), (0.3, 0.27), (0.3, 0.72), (-0.3, 0.72)], -0.004, 0.012, 'CastleStoneDark')
                emblema_lume(e, 0, 0.47, 0.019, 0.17, tampa_)
        k.quina(-0.4, 0.2, -1.0, 0.4, 0.44, 1.0, 'Soot', sem='bedtf', eixo=1)
        if aberto:
            b.m.box((0, 0.47, 0.05), (0.52, 0.12, 1.62), 'MummyCloth', bevel=0.045)
            if not brilho: caveira(b, 0, 0.44, -0.82, 180)
            else: b.g.quina(-0.36, 0.45, -0.96, 0.36, 0.5, 0.96, brilho, sem='b', ch=0.01)
        else: k.quina(-0.41, 0.7, -1.01, 0.41, 0.79, 1.01, 'Soot', sem='edtf', eixo=1)
        if aberto: b.solido(-0.62, 0.8, -2.3, 0.62, 0.95, -1.15)
        with b.frame(0.08 if aberto else 0, 0.8, -0.95 if aberto else 0, 6 if aberto else 0):
            k.quina(-0.56, -0.004, -1.18, 0.56, 0.05, 1.18, cor, ch=0.016, eixo=2)
            k.quina(-0.62, 0.046, -1.24, 0.62, 0.15, 1.24, tampa_, ch=0.024, eixo=2)
            if efigie:
                with b.frame(0, 0.0, 0):
                    e.quina(-0.5, 0.14, -1.12, 0.5, 0.17, 1.12, cor, ch=0.01, eixo=2)
                    e.box((0, 0.21, -0.86), (0.5, 0.1, 0.34), cor, bevel=0.035)
                    e.rings([[(math.cos(math.tau * (i + 0.5) / 8) * rx, 0.165 + max(0, math.sin(math.tau * (i + 0.5) / 8)) * ry, zz) for i in range(8)] for rx, ry, zz in ((0.17, 0.12, -0.6), (0.31, 0.2, -0.5), (0.29, 0.22, -0.2), (0.22, 0.17, 0.05), (0.25, 0.17, 0.25), (0.2, 0.13, 0.86), (0.15, 0.1, 0.92))], tampa_)
                    e.blob((0, 0.31, -0.8), (0.125, 0.115, 0.15), tampa_, 1, smooth=True)
                    e.torneia([(0.135, -0.03), (0.15, -0.02), (0.15, 0.02), (0.135, 0.03)], 'AgedGold', 8, (0, 0.31, -0.89), 'z', liso=False)
                    e.box((0, 0.395, -0.76), (0.035, 0.05, 0.06), tampa_, bevel=0.01)
                    for g in (-1, 1):
                        e.path([(g * 0.29, 0.28, -0.44), (g * 0.31, 0.27, -0.16), (g * 0.06, 0.4, -0.12)], (0.075, 0.066, 0.05), 6, tampa_, smooth=False)
                        e.box((g * 0.08, 0.27, 0.95), (0.11, 0.2, 0.1), tampa_, bevel=0.03)
                    lamina(b, 0, 0.4, -0.22, 0, 90, 0, 1.0, 0.045, cor, cor, cor, 'd')
        b.solido(-0.55, 0, -1.15, 0.55, 1.0, 1.15)


def nicho_ossos(b, x, y, z, yaw=0, w=1.6, h=0.7, d=0.7, seed=1, corpo=True, brilho=None):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        k.quad((-w / 2, 0.02, -d), (-w / 2, 0.02, 0), (w / 2, 0.02, 0), (w / 2, 0.02, -d), 'SlateDark')
        if corpo:
            k.box((0.1, 0.1, -d / 2), (w * 0.72, 0.14, d * 0.5), 'MummyCloth', bevel=0.05)
            caveira(b, -w * 0.36, 0.03, -d / 2, 90 + rng.uniform(-30, 30))
        else:
            for i in range(7):
                caveira(b, -w / 2 + 0.15 + (i % 5) * w / 5.2, 0.03 + (0.19 if i > 4 else 0), -d * rng.uniform(0.35, 0.6), rng.uniform(-40, 40))
        if brilho: velas(b, w * 0.3, 0.03, -d * 0.3, 2, 0.06, seed)


def caveira(b, x, y, z, yaw=0, s=1.0, cor='OldBone', camada='m'):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = getattr(b, camada)
        k.blob((0, 0.12, -0.02), (0.095, 0.1, 0.12), cor, 0, smooth=True)
        k.box((0, 0.045, 0.065), (0.1, 0.07, 0.08), cor, bevel=0.015)
        for i in (-1, 1): k.box((i * 0.04, 0.115, 0.092), (0.045, 0.045, 0.025), 'Soot')


def ossos(b, x, y, z, r=0.8, n=10, seed=1, caveiras=2, cor='OldBone'):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        px, pz, g, c = x + math.cos(a) * d, z + math.sin(a) * d, rng.random() * math.tau, rng.uniform(0.12, 0.24)
        p, q = Vector((px - math.cos(g) * c, y + 0.03, pz - math.sin(g) * c)), Vector((px + math.cos(g) * c, y + rng.uniform(0.02, 0.09), pz + math.sin(g) * c))
        b.m.tube(p, q, 0.017, None, 4, cor)
        for w in (p, q): b.m.blob(tuple(w), 0.03, cor, 0)
    for i in range(caveiras): caveira(b, x + rng.uniform(-0.6, 0.6) * r, y, z + rng.uniform(-0.6, 0.6) * r, rng.random() * 360)


def estatua(b, x, y, z, yaw=0, s=1.6, arma='espada', cor='CastleStoneLight', base=True, quebrada=False, camada='k', capa=True, h_base=1.1):
    with b.frame(x, y, z, yaw):
        topo = 0.0
        if base:
            r = 0.62 * s
            b.k.tijolo(-r, 0, -r, r, 0.24, r, 'CastleStoneDark', sem='b')
            b.k.tijolo(-r * 0.8, 0.24, -r * 0.8, r * 0.8, h_base - 0.14, r * 0.8, 'CastleStone', sem='bc')
            b.k.tijolo(-r * 0.95, h_base - 0.14, -r * 0.95, r * 0.95, h_base, r * 0.95, 'CastleStoneLight')
            escudo(b, 0, h_base * 0.55, r * 0.8, 0, 0.34 * s, 'CastleStoneDark', 'CastleStone', 'CastleStoneLight', 'CastleStoneLight')
            b.solido(-r, 0, -r, r, h_base, r)
            topo = h_base
        with b.frame(0, topo, 0, 0, 0, 0, s):
            k = getattr(b, camada)
            for l in (-1, 1):
                k.box((l * 0.12, 0.05, 0.05), (0.15, 0.1, 0.3), cor, bevel=0.02)
                k.tube((l * 0.12, 0.08, 0), (l * 0.1, 0.95, 0), 0.08, 0.11, 6, cor, (False, False))
                if quebrada and l > 0: continue
                k.blob((l * 0.29, 1.4, 0), (0.13, 0.12, 0.14), cor, 0)
                k.tube((l * 0.31, 1.38, 0), (l * 0.33, 1.08, 0.06), 0.065, 0.06, 6, cor, (False, False))
                k.tube((l * 0.33, 1.08, 0.06), (l * 0.07, 1.0, 0.27), 0.06, 0.055, 6, cor)
            k.rings([[(math.cos(math.tau * (i + 0.5) / 8) * rx, h, math.sin(math.tau * (i + 0.5) / 8) * rz) for i in range(8)] for rx, rz, h in ((0.27, 0.22, 0.7), (0.19, 0.15, 1.0), (0.26, 0.19, 1.28), (0.2, 0.15, 1.46), (0.09, 0.09, 1.52))], cor, (True, False), True)
            if not quebrada:
                k.rings([[(math.cos(math.tau * (i + 0.5) / 8) * r, h, math.sin(math.tau * (i + 0.5) / 8) * r + 0.01) for i in range(8)] for r, h in ((0.11, 1.5), (0.14, 1.62), (0.12, 1.76), (0.01, 1.86))], cor, (True, False), True)
                b.d.box((0, 1.66, 0.13), (0.2, 0.04, 0.04), 'CastleStoneDark')
            if capa:
                n = 4
                pt = lambda i, j: (-0.25 - 0.07 * j + (0.5 + 0.14 * j) * i / n, 1.44 - j * 0.46, -0.16 - 0.06 * j + 0.05 * math.sin(i * 2.1) * j * 0.5)
                for i in range(n):
                    for j in range(3):
                        a, c, d, e = pt(i, j), pt(i, j + 1), pt(i + 1, j + 1), pt(i + 1, j)
                        k.quad(e, d, c, a, cor)
                        k.quad(a, c, d, e, tom(cor))
            if arma == 'espada': lamina(b, 0, 1.02, 0.3, 0, 180, 0, 1.0, 0.07, cor, cor, cor, camada, 0.2)
            elif arma == 'lanca': haste(b, -0.02, 0.0, 0.3, 0, 0, 0, 'lanca', 2.1, camada, cor)
            elif arma == 'lume':
                b.g.blob((0, 1.12, 0.32), 0.13, 'LumeCyan', 0)
        b.solido(-0.34 * s, topo, -0.28 * s, 0.34 * s, topo + 1.86 * s, 0.34 * s)


def tapete(b, x0, x1, z0, z1, y, cor='CastleBanner', borda='AgedGold', eixo='z', miolo=None, rasgos=0, seed=1, camada='m'):
    k = getattr(b, camada)
    m = min(0.16, (x1 - x0) * 0.1, (z1 - z0) * 0.1)
    topo, alto = y + 0.02, y + 0.027
    k.quina(x0, y + 0.001, z0, x1, topo, z1, borda, sem='b', ch=0.006, eixo=2 if z1 - z0 > x1 - x0 else 0)
    caixa_ = lambda f: (x0 + m * f, x1 - m * f, z0 + m * f, z1 - m * f)

    def anel(fora, dentro, yy, cc):
        a, c = caixa_(fora), caixa_(dentro) if dentro is not None else None
        if c is None:
            k.quad((a[0], yy, a[2]), (a[0], yy, a[3]), (a[1], yy, a[3]), (a[1], yy, a[2]), cc)
            return
        for p_ in (((a[0], a[2]), (a[0], a[3]), (c[0], c[3]), (c[0], c[2])), ((a[0], a[3]), (a[1], a[3]), (c[1], c[3]), (c[0], c[3])), ((a[1], a[3]), (a[1], a[2]), (c[1], c[2]), (c[1], c[3])), ((a[1], a[2]), (a[0], a[2]), (c[0], c[2]), (c[1], c[2]))): k.quad(*[(u, yy, w) for u, w in p_], cc)
    anel(0.3, 1.05, alto, tom(cor))
    anel(1.05, 1.3, alto, borda)
    anel(1.3, None, alto, cor)
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    n = max(1, round(((z1 - z0) if eixo == 'z' else (x1 - x0)) / 2.2))
    for i in range(n):
        u = (i + 0.5) / n
        px, pz = (cx, z0 + (z1 - z0) * u) if eixo == 'z' else (x0 + (x1 - x0) * u, cz)
        s_ = min(x1 - x0, z1 - z0) * 0.27
        losango = lambda r: [(px - s_ * 0.7 * r, pz), (px, pz + s_ * r), (px + s_ * 0.7 * r, pz), (px, pz - s_ * r)]
        for r0, r1, cc in ((1.0, 0.78, miolo or borda), (0.78, 0.42, tom(cor))):
            a, c = losango(r0), losango(r1)
            for j in range(4): k.quad((a[j][0], alto + 0.007, a[j][1]), (a[(j + 1) % 4][0], alto + 0.007, a[(j + 1) % 4][1]), (c[(j + 1) % 4][0], alto + 0.007, c[(j + 1) % 4][1]), (c[j][0], alto + 0.007, c[j][1]), cc)
        c = losango(0.42)
        k.quad(*[(q[0], alto + 0.007, q[1]) for q in c], miolo or borda)
    comp = (x1 - x0) if eixo == 'z' else (z1 - z0)
    for lado in (0, 1):
        t = max(5, min(26, round(comp / 0.11)))
        for i in range(t):
            u = (i + 0.5) / t
            if eixo == 'z':
                p, d = (x0 + (x1 - x0) * u, y + 0.006, z1 - 0.002 if lado else z0 + 0.002), (0, 0, 1 if lado else -1)
                w = (comp / t * 0.3, 0, 0)
            else:
                p, d = (x1 - 0.002 if lado else x0 + 0.002, y + 0.006, z0 + (z1 - z0) * u), (1 if lado else -1, 0, 0)
                w = (0, 0, comp / t * 0.3)
            p, d, w = Vector(p), Vector(d) * 0.075, Vector(w)
            a, c, e = p - w, p + w, p + d - Vector((0, 0.003, 0))
            f = k.bm.faces.new([k.vert(v) for v in (a, c, e)])
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()
            f.material_index = k.slot('MushroomCream')


def tapecaria(b, x, y, z, yaw=0, w=2.6, h=2.8, tema='veu', cor='CastleRoof', borda='AgedGold', seed=1):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'tapecaria', w, -h, 0)
        k = b.m
        k.tube((-w / 2 - 0.15, 0.03, 0.06), (w / 2 + 0.15, 0.03, 0.06), 0.035, None, 5, 'WoodDark')
        k.tijolo(-w / 2, -h, 0.03, w / 2, 0, 0.05, borda, sem='t')
        m = 0.14
        f = lambda pts, zz, c: k.pol([(u, v, 0.05 + zz) for u, v in pts], c)
        f([(-w / 2 + m, -h + m), (w / 2 - m, -h + m), (w / 2 - m, -m), (-w / 2 + m, -m)], 0.004, cor)
        if tema == 'veu':
            f([(-w / 2 + m, -h + m), (w / 2 - m, -h + m), (w / 2 - m, -h * 0.72), (w * 0.2, -h * 0.66), (-w * 0.15, -h * 0.74), (-w / 2 + m, -h * 0.68)], 0.008, 'AquaDeep')
            f([(-0.34, -h * 0.76), (0.34, -h * 0.76), (0.4, -h * 0.5), (0.24, -h * 0.26), (0.0, -h * 0.17), (-0.24, -h * 0.26), (-0.4, -h * 0.5)], 0.012, 'LumeBlue')
            f([(-0.16, -h * 0.72), (0.16, -h * 0.72), (0.18, -h * 0.48), (0, -h * 0.28), (-0.18, -h * 0.48)], 0.016, 'LumeCyan')
            for i in range(9):
                a = random.Random(seed + i)
                u, v = a.uniform(-0.42, 0.42) * w, -h * a.uniform(0.1, 0.45)
                if abs(u) > 0.5: f([(u - 0.03, v), (u, v - 0.05), (u + 0.03, v), (u, v + 0.05)], 0.01, 'AgedGold')
        elif tema == 'castelo':
            f([(-w / 2 + m, -h + m), (w / 2 - m, -h + m), (w / 2 - m, -h * 0.7), (0, -h * 0.58), (-w / 2 + m, -h * 0.72)], 0.008, 'CavernMossDark')
            for u, a, l in ((-0.5, 0.42, 0.16), (0, 0.24, 0.22), (0.5, 0.4, 0.16)):
                f([(u - l, -h * 0.64), (u + l, -h * 0.64), (u + l, -h * a), (u - l, -h * a)], 0.012, 'CastleStoneLight')
                f([(u - l * 1.3, -h * a), (u + l * 1.3, -h * a), (u, -h * a + 0.42)], 0.014, 'CastleBanner')
        elif tema == 'descida':
            f([(-0.09, -h * 0.72), (0.09, -h * 0.72), (0.09, -m), (-0.09, -m)], 0.012, 'HollowSteel')
            f([(-w / 2 + m, -h + m), (w / 2 - m, -h + m), (w / 2 - m, -h * 0.78), (-w / 2 + m, -h * 0.78)], 0.01, 'CastleStoneDark')
            for i in range(7):
                u = -w * 0.38 + i * w * 0.127
                if abs(u) < 0.1: continue
                f([(u - 0.06, -h * 0.79), (u + 0.06, -h * 0.79), (u + 0.045, -h * 0.66), (u, -h * 0.62), (u - 0.045, -h * 0.66)], 0.014, 'OldBone')
        n = max(4, round(w / 0.16))
        for i in range(n):
            u = -w / 2 + w * (i + 0.5) / n
            k.tri((u - 0.05, -h, 0.045), (u, -h - 0.13, 0.045), (u + 0.05, -h, 0.045), 'AgedGoldDark')


def cortina(b, x, y, z, yaw=0, w=1.4, h=3.0, cor='CastleBanner', aberta=0.0, seed=1):
    with b.frame(x, y, z, yaw):
        k, n = b.m, max(4, round(w / 0.18))
        k.tube((-w / 2 - 0.1, 0, 0.08), (w / 2 + 0.1, 0, 0.08), 0.025, None, 5, 'AgedGoldDark')
        pt = lambda i, j: (-w / 2 + w * i / n * (1 - aberta * 0.6 * j), -h * j, 0.08 + (0.06 if i % 2 else -0.03))
        for i in range(n):
            a, c, d, e = pt(i, 0), pt(i, 1), pt(i + 1, 1), pt(i + 1, 0)
            cc = cor if i % 2 else tom(cor)
            k.quad(a, c, d, e, cc)
            k.quad(e, d, c, a, cc)


def quadro(b, x, y, z, yaw=0, w=1.0, h=1.3, tema='retrato', seed=1, torto=0):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw, 0, torto):
        na_parede(b, 'quadro', w, -h / 2, h / 2)
        k = b.m
        larg = min(0.1, w * 0.1)
        moldura(k, w, h, larg)
        a, c = w / 2 - larg + 0.002, h / 2 - larg + 0.002
        cor_fundo = rng.choice(('CharLeatherDark', 'CastleRoofDark', 'OliveDark'))
        passo = 0.0042

        def f(pts, n, cor):
            corta = [(max(-0.995, min(0.995, u)) * a, max(-0.995, min(0.995, v)) * c) for u, v in pts]
            if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(corta, corta[1:] + corta[:1])) < 0: corta.reverse()
            k.pol([(u, v, 0.006 + passo * n) for u, v in corta], cor)
        f([(-1, -1), (1, -1), (1, 1), (-1, 1)], 0, cor_fundo)
        q = min(1.0, a / c)
        if tema == 'retrato':
            pele = rng.choice(('PlasterPeach', 'PlasterOchre', 'OldBone'))
            manto = rng.choice(('CastleBannerDark', 'ClothNavy', 'DeepBlue', 'PaintGreen'))
            claro = {'CastleBannerDark': 'CastleBanner', 'ClothNavy': 'CastleRoof', 'DeepBlue': 'AquaDeep', 'PaintGreen': 'CavernMoss'}[manto]
            pelo = rng.choice(('ClothGray', 'WoodDark', 'MushroomCream', 'RoofShingleDark'))
            f([(-0.2, -0.2), (0.75, -0.4), (0.9, 0.35), (0.55, 0.85), (-0.1, 0.92), (-0.65, 0.6), (-0.8, 0.1)], 1, {'CharLeatherDark': 'WoodDark', 'CastleRoofDark': 'CastleRoof', 'OliveDark': 'PaintGreen'}[cor_fundo])
            f([(-0.98, -1), (0.98, -1), (0.92, -0.52), (0.6, -0.3), (0.2, -0.18), (-0.2, -0.18), (-0.6, -0.3), (-0.92, -0.52)], 2, manto)
            f([(-0.98, -1), (-0.5, -1), (-0.34, -0.26), (-0.6, -0.3), (-0.92, -0.52)], 3, claro)
            f([(0.5, -1), (0.98, -1), (0.92, -0.52), (0.6, -0.3), (0.34, -0.26)], 3, claro)
            f([(-0.52, -0.38), (0, -0.64), (0.52, -0.38), (0.36, -0.22), (0, -0.4), (-0.36, -0.22)], 4, 'MushroomCream')
            f([(-0.1, -0.62), (0, -0.78), (0.1, -0.62), (0, -0.5)], 5, 'AgedGold')
            f([(-0.13, -0.42), (0.13, -0.42), (0.15, -0.1), (-0.15, -0.1)], 5, tom(pele) if tom(pele) != pele else 'Leather')
            rosto = [(-0.13, -0.22), (0.13, -0.22), (0.25, -0.04), (0.28, 0.2), (0.22, 0.42), (0, 0.5), (-0.22, 0.42), (-0.28, 0.2), (-0.25, -0.04)]
            f([(-0.36, -0.2), (-0.12, -0.3), (0.12, -0.3), (0.36, -0.2), (0.37, 0.32), (0.25, 0.54), (-0.25, 0.54), (-0.37, 0.32)], 6, pelo)
            f(rosto, 7, pele)
            if rng.random() < 0.65: f([(-0.2, 0.0), (-0.08, 0.05), (0.08, 0.05), (0.2, 0.0), (0.24, 0.0), (0.14, -0.26), (0, -0.4), (-0.14, -0.26), (-0.24, 0.0)], 8, pelo)
            f([(-0.03, 0.06), (0.05, 0.06), (0.02, 0.24), (-0.01, 0.24)], 9, 'Leather')
            for g in (-1, 1):
                f([(g * 0.07, 0.2), (g * 0.17, 0.2), (g * 0.16, 0.255), (g * 0.08, 0.255)], 9, 'Soot')
                f([(g * 0.05, 0.285), (g * 0.2, 0.3), (g * 0.19, 0.325), (g * 0.05, 0.31)], 9, pelo)
            f([(-0.09, -0.05), (0.09, -0.05), (0.06, -0.085), (-0.06, -0.085)], 9, 'CastleBannerDark')
            f([(-0.31, 0.42), (0.31, 0.42), (0.37, 0.76), (0.18, 0.6), (0, 0.84), (-0.18, 0.6), (-0.37, 0.76)], 10, 'AgedGold')
            for u, v in ((-0.18, 0.5), (0, 0.54), (0.18, 0.5)): f([(u - 0.03, v), (u, v - 0.045), (u + 0.03, v), (u, v + 0.045)], 11, 'CastleBanner')
        elif tema == 'natureza':
            f([(-1, -1), (1, -1), (1, -0.35), (-1, -0.35)], 1, 'WoodDark')
            f([(-0.4, -0.5), (-0.05, -0.5), (0.02, -0.05), (-0.12, 0.35), (-0.14, 0.6), (-0.3, 0.6), (-0.32, 0.35), (-0.47, -0.05)], 2, 'CastleRoof')
            for u, v, cc in ((0.2, -0.42, 'CastleBanner'), (0.48, -0.46, 'PineLight'), (0.34, -0.2, 'BlossomYellow')): f([(u + math.cos(math.tau * i / 8) * 0.17, v + math.sin(math.tau * i / 8) * 0.17 * q) for i in range(8)], 3, cc)
        else:
            f([(-1, -0.25), (1, -0.25), (1, 0.3), (0.2, 0.55), (-0.5, 0.42), (-1, 0.6)], 1, 'DeepBlue')
            f([(-1, -0.25), (-0.55, -0.25), (-0.62, 0.16), (-0.8, 0.3), (-1, 0.24)], 2, 'CavernRockDark')
            f([(1, -0.25), (0.42, -0.25), (0.6, 0.1), (0.76, 0.42), (1, 0.34)], 2, 'CavernRockDark')
            f([(-1, -1), (1, -1), (1, -0.25), (-1, -0.25)], 2, 'AquaDeep')
            f([(-0.36, -0.25), (0.36, -0.25), (0.42, 0.3), (0.2, 0.66), (0, 0.84), (-0.2, 0.66), (-0.42, 0.3)], 3, 'LumeBlueDeep')
            f([(-0.18, -0.25), (0.18, -0.25), (0.24, 0.24), (0, 0.72), (-0.24, 0.24)], 4, 'LumeBlue')
            f([(-0.07, -0.2), (0.07, -0.2), (0.1, 0.2), (0, 0.55), (-0.1, 0.2)], 5, 'LumeCyan')
            for i in range(5): f([(-0.3 + i * 0.05, -0.36 - i * 0.12), (0.3 - i * 0.05, -0.36 - i * 0.12), (0.26 - i * 0.05, -0.41 - i * 0.12), (-0.26 + i * 0.05, -0.41 - i * 0.12)], 4, 'LumeCyan' if i % 2 == 0 else 'LumeBlue')
            f([(-1, -1), (-0.2, -1), (-0.38, -0.78), (-0.72, -0.66), (-1, -0.7)], 6, 'CavernMossDark')
            f([(-0.76, -0.78), (-0.64, -0.78), (-0.65, -0.46), (-0.75, -0.46)], 7, 'CastleStoneLight')
            f([(-0.8, -0.46), (-0.6, -0.46), (-0.7, -0.26)], 7, 'CastleBanner')


def espelho(b, x, y, z, yaw=0, w=0.8, h=1.7, pe=True):
    with b.frame(x, y, z, yaw):
        k = b.m
        f = dict(tipo='ogiva', w=w, lo=0.12, hi=h, flecha=w * 0.7, c=0)
        cam = caminho_vao(f, 5)
        cx, cy = 0.0, (0.12 + h) / 2
        fora = [(u + (0.095 if u > 0.001 else -0.095 if u < -0.001 else 0), v + (0.13 if abs(u) < 0.001 else 0.05 if v > h * 0.6 else -0.09 if v < 0.2 else 0)) for u, v in cam]
        k.chapa([(u, v) for u, v in cam], 0.0, 0.018, 'PlasterSky', 'WoodDark')
        k.pol([(u, v, 0.0215) for u, v in ((-w * 0.3, 0.3), (-w * 0.12, 0.3), (w * 0.26, h * 0.62), (w * 0.08, h * 0.62))], 'EyeWhite')
        n = len(cam)
        linhas = [[(fora[i][0], fora[i][1], -0.02), (fora[i][0], fora[i][1], 0.035), (fora[i][0] * 0.6 + cam[i][0] * 0.4, fora[i][1] * 0.6 + cam[i][1] * 0.4, 0.058), (cam[i][0], cam[i][1], 0.03), (cam[i][0], cam[i][1], -0.02)] for i in range(n)]
        k.rings(linhas + [linhas[0]], lambda i, s: 'AgedGold' if s in (0, 1) else 'AgedGoldDark', (False, False))
        k.torneia([(0.055, 0), (0.07, 0.02), (0.05, 0.06), (0.06, 0.1), (0.004, 0.17)], 'AgedGold', 7, (0, max(v for _, v in fora) - 0.02, 0.01), liso=False)
        if pe:
            for s in (-1, 1):
                with b.frame(s * (w / 2 + 0.12), 0, 0, 90): k.chapa([(-0.34, 0), (-0.24, 0), (-0.2, 0.04), (0.2, 0.04), (0.24, 0), (0.34, 0), (0.33, 0.07), (0.08, 0.14), (-0.08, 0.14), (-0.33, 0.07)], -0.035, 0.035, 'WoodDark')
                k.torneia([(0.034, 0.12), (0.045, 0.16), (0.03, 0.2), (0.026, 0.6), (0.042, 0.64), (0.03, 0.7), (0.028, h * 0.56), (0.05, h * 0.58), (0.05, h * 0.61), (0.004, h * 0.67)], 'WoodDark', 7, (s * (w / 2 + 0.12), 0, 0), liso=False)
            k.quina(-w / 2 - 0.12, 0.066, -0.028, w / 2 + 0.12, 0.112, 0.028, 'WoodDark', sem='ed', ch=0.008, eixo=0)
        b.solido(-w / 2, 0, -0.1, w / 2, h, 0.1)


def boneco_treino(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        for g in (0, 90):
            with b.frame(0, 0, 0, g): k.quina(-0.42, 0.0 if g == 0 else 0.004, -0.06, 0.42, 0.1 if g == 0 else 0.094, 0.06, 'WoodDark', sem='b', ch=0.016, eixo=0)
        for g in range(4):
            with b.frame(0, 0, 0, g * 90): k.viga((0.28, 0.09, 0), (0.03, 0.4, 0), 0.05, 0.05, 'WoodDark')
        k.torneia([(0.05, 0.08), (0.046, 1.6)], 'WoodLight', 6, liso=False)
        k.viga((-0.66, 1.38, 0), (0.66, 1.38, 0), 0.07, 0.07, 'WoodLight')
        for g in (-1, 1):
            k.torneia([(0.055, 0), (0.075, 0.03), (0.07, 0.22), (0.05, 0.25)], 'Hay', 7, (g * 0.36 - 0.125, 1.38, 0), 'x', liso=False)
            for u in (-0.07, 0.07): k.torneia([(0.07, -0.012), (0.081, 0), (0.07, 0.012)], 'Rope', 7, (g * 0.36 + u, 1.38, 0), 'x', (False, False), False)
        k.torneia([(0.1, 0.8), (0.17, 0.84), (0.2, 0.95), (0.185, 1.12), (0.215, 1.32), (0.2, 1.46), (0.08, 1.54)], lambda i, q: 'Hay' if (q + i) % 3 else 'HayDark', 9, liso=False)
        for yy, r in ((0.95, 0.2), (1.14, 0.187), (1.38, 0.21)): k.torneia([(r - 0.006, yy - 0.02), (r + 0.014, yy - 0.01), (r + 0.014, yy + 0.01), (r - 0.006, yy + 0.02)], 'Rope', 9, tampas=(False, False), liso=False)
        k.chapa([(-0.1, 1.1), (0.1, 1.1), (0.12, 1.32), (0, 1.38), (-0.12, 1.32)], 0.14, 0.222, 'Canvas', ch=0.01)
        k.torneia([(0.07, 0), (0.06, 0.004)], 'CastleBanner', 9, (0, 1.23, 0.2225), 'z', liso=False)
        k.torneia([(0.028, 0), (0.024, 0.004)], 'EyeWhite', 8, (0, 1.23, 0.2275), 'z', liso=False)
        k.torneia([(0.05, 1.54), (0.12, 1.6), (0.148, 1.7), (0.13, 1.81), (0.06, 1.87), (0.01, 1.88)], 'Canvas', 9)
        k.torneia([(0.055, 1.535), (0.075, 1.55), (0.055, 1.565)], 'Rope', 8, liso=False)
        for g in (-1, 1):
            for r in (45, -45):
                with b.frame(g * 0.05, 1.73, 0.13, g * 20, 0, r): k.quina(-0.028, -0.006, -0.005, 0.028, 0.006, 0.014, 'Soot', ch=0.002, eixo=0)
        escudo(b, 0.56, 1.24, 0.07, 0, 0.44, camada='m')
        k.quina(0.53, 1.2, 0.03, 0.59, 1.5, 0.062, 'Leather', ch=0.006)
        b.solido(-0.2, 0, -0.2, 0.2, 1.8, 0.2)


def alvo(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        for s in (-1, 1): k.tube((s * 0.5, 0, 0.15), (s * 0.12, 1.75, -0.05), 0.035, None, 4, 'WoodDark')
        k.tube((0, 0, -0.7), (0, 1.65, -0.08), 0.035, None, 4, 'WoodDark')
        for i, (r, c) in enumerate(((0.62, 'HayDark'), (0.54, 'ClothWhite'), (0.38, 'CastleBanner'), (0.22, 'ClothWhite'), (0.09, 'CastleBanner'))): k.tube((0, 1.15, 0.08 + i * 0.012 - (0.16 if i == 0 else 0)), (0, 1.15, 0.1 + i * 0.012), r, None, 12, c, (i == 0, True), False)
        for u, v in ((0.1, 0.05), (-0.18, 0.16), (0.02, -0.22)):
            k.tube((u, 1.15 + v, 0.14), (u + 0.03, 1.2 + v, 0.72), 0.009, None, 3, 'WoodLight', (False, False))
            k.tri((u, 1.17 + v, 0.6), (u + 0.05, 1.25 + v, 0.74), (u + 0.01, 1.2 + v, 0.74), 'ClothWhite')
        b.solido(-0.55, 0, -0.15, 0.55, 1.75, 0.15)


def feno(b, x, y, z, s=1.0, yaw=0, fardo=True, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        if fardo:
            for i in range(3): k.box((-0.35 + i * 0.35, 0.245, 0), (0.352, 0.47 + 0.02 * (i % 2), 0.54 + 0.02 * ((i + 1) % 2)), 'Hay' if i % 2 else 'HayDark', bevel=0.045)
            for u in (-0.2, 0.2):
                k.rings([[(u + w, yy, zz) for yy, zz in ((0.004, -0.29), (0.004, 0.29), (0.5, 0.29), (0.5, -0.29))] for w in (-0.016, 0.016)], 'Rope')
            for i in range(16):
                a = rng.randrange(4)
                p = Vector((rng.uniform(-0.45, 0.45), 0.47, rng.uniform(-0.22, 0.22))) if a < 2 else Vector((rng.uniform(-0.45, 0.45), rng.uniform(0.08, 0.42), 0.262 * (1 if a == 2 else -1)))
                d = Vector((rng.uniform(-0.09, 0.09), 0.06 if a < 2 else rng.uniform(-0.04, 0.04), 0 if a < 2 else 0.06 * (1 if a == 2 else -1)))
                k.viga(p - d * 0.4, p + d, 0.014, 0.006, 'Hay', ch=0.001)
            b.solido(-0.52, 0, -0.27, 0.52, 0.48, 0.27)
        else:
            n = 13
            def anel(r, h, t): return [(math.cos(math.tau * i / n) * r * (1 + rng.uniform(-t, t)), h * (1 + rng.uniform(-t, t) * 0.6), math.sin(math.tau * i / n) * r * 0.9 * (1 + rng.uniform(-t, t))) for i in range(n)]
            k.rings([anel(1.0, 0.0, 0.07), anel(0.9, 0.17, 0.08), anel(0.68, 0.36, 0.09), anel(0.4, 0.53, 0.1), anel(0.12, 0.62, 0.1)], lambda i, q: 'Hay' if (i * 5 + q * 3) % 4 else 'HayDark', (False, True))
            for i in range(44):
                a, t = rng.random() * math.tau, rng.uniform(0.05, 1.0)
                r, h = 0.97 - 0.62 * t ** 1.4, 0.55 * t
                p = Vector((math.cos(a) * r, h, math.sin(a) * r * 0.9))
                d = Vector((math.cos(a) * rng.uniform(0.04, 0.16), rng.uniform(-0.02, 0.12), math.sin(a) * rng.uniform(0.04, 0.16)))
                k.viga(p - d * 0.5, p + d, 0.024, 0.008, 'Hay' if i % 3 else 'HayDark', ch=0.001)


def carroca(b, x, y, z, yaw=0, carga='barris', quebrada=False, cor='PlankDark'):
    with b.frame(x, y, z, yaw, 0, 0):
        k = b.m
        with b.frame(0, 0.72, 0, 0, 7 if not quebrada else -9, 6 if quebrada else 0):
            tampo(k, -0.75, 0.75, 0.0, -1.3, 1.3, 0.07, 5, (cor, 'WoodDark', 'PlankDark'), 'z')
            for s in (-1, 1):
                for yy in (0.18, 0.4): k.tijolo(s * 0.75 - 0.025, yy - 0.07, -1.3, s * 0.75 + 0.025, yy + 0.07, 1.3, cor)
                for zz in (-1.2, 0, 1.2): k.tijolo(s * 0.75 - 0.04, -0.1, zz - 0.04, s * 0.75 + 0.04, 0.52, zz + 0.04, 'WoodDark')
                k.tube((s * 0.5, -0.05, 1.2), (s * 0.42, -0.02, 2.9), 0.04, None, 5, 'WoodDark')
            k.tijolo(-0.75, 0, -1.32, 0.75, 0.42, -1.27, cor)
            if carga == 'barris':
                for i, zz in enumerate((-0.8, 0.0)): barril(b, -0.3 + 0.55 * (i % 2), 0.0, zz, 20 * i, 0.9)
                saco(b, 0.3, 0, -0.85, 30)
            elif carga == 'feno': feno(b, 0, 0.02, -0.1, 0.85, 90, False)
        if not quebrada:
            k.tube((-0.92, 0.62, 0.1), (0.92, 0.62, 0.1), 0.05, None, 6, 'WoodDark')
            for s in (-1, 1): k.tijolo(s * 0.5 - 0.06, 0.55, 0.0, s * 0.5 + 0.06, 0.7, 0.2, 'WoodDark')
        for s in (-1, 1):
            with b.frame(s * 0.92, 0.62 if not (quebrada and s > 0) else 0.2, 0.1, 90, 0, 0 if not (quebrada and s > 0) else 70): roda(b, 0, 0, 0, 0.62)
        k.tube((-0.92, 0.62, 0.1), (0.92, 0.2 if quebrada else 0.62, 0.1), 0.045, None, 5, 'WoodDark')
        b.solido(-0.8, 0.3, -1.3, 0.8, 1.2, 1.3)


def roda(b, x, y, z, r=0.6, raios=8, cor='WoodDark', aro='MetalDark', camada='m'):
    k = getattr(b, camada)
    with b.frame(x, y, z):
        n = 13
        anel = lambda q, zz: [(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, zz) for i in range(n)]
        k.rings([anel(r * 0.965, -0.044), anel(r * 0.85, -0.04), anel(r * 0.85, 0.04), anel(r * 0.965, 0.044)], cor, (False, False), inside_out=True)
        k.rings([anel(r * 0.96, -0.038), anel(r, -0.034), anel(r, 0.034), anel(r * 0.96, 0.038)], aro, (False, False))
        k.torneia([(r * 0.09, -0.125), (r * 0.1, -0.085), (r * 0.18, -0.07), (r * 0.18, 0.07), (r * 0.1, 0.085), (r * 0.09, 0.125)], lambda i, q: aro if i in (0, 4) else cor, 7, eixo='z', liso=False)
        for i in range(raios):
            a = math.tau * i / raios
            c, q = math.cos(a), math.sin(a)
            k.path([(c * r * 0.12, q * r * 0.12, 0), (c * r * 0.45, q * r * 0.45, 0), (c * r * 0.86, q * r * 0.86, 0)], (0.034, 0.024, 0.03), 4, 'WoodLight' if cor == 'WoodDark' else cor, (False, False), False)


def barraca_mercado(b, x, y, z, yaw=0, w=2.8, d=1.8, pano=('CastleBanner', 'ClothWhite'), coisas='frutas', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        for sx in (-1, 1):
            k.tijolo(sx * w / 2 - 0.05, 0, d / 2 - 0.05, sx * w / 2 + 0.05, 2.19, d / 2 + 0.05, 'WoodDark', sem='b')
            k.tijolo(sx * w / 2 - 0.05, 0, -d / 2 - 0.05, sx * w / 2 + 0.05, 2.685, -d / 2 + 0.05, 'WoodDark', sem='b')
        n = max(4, round(w / 0.4))
        for i in range(n):
            a, c = -w / 2 - 0.12 + (w + 0.24) * i / n, -w / 2 - 0.12 + (w + 0.24) * (i + 1) / n
            cor = pano[i % len(pano)]
            p = [(a, 2.1, d / 2 + 0.35), (c, 2.1, d / 2 + 0.35), (c, 2.72, -d / 2 - 0.1), (a, 2.72, -d / 2 - 0.1)]
            k.quad(*p, cor)
            k.quad(*p[::-1], tom(cor))
            for vira in (1, -1): k.pol([(a, 2.1, d / 2 + 0.35), (a, 1.92, d / 2 + 0.36), ((a + c) / 2, 1.84, d / 2 + 0.36), (c, 1.92, d / 2 + 0.36), (c, 2.1, d / 2 + 0.35)][::vira], cor)
        tampo(k, -w / 2, w / 2, 0.9, 0.0, d / 2, 0.06, 3)
        k.tijolo(-w / 2, 0.1, d / 2 - 0.06, w / 2, 0.86, d / 2 - 0.02, 'PlankDark')
        if coisas == 'frutas':
            m = max(2, round(w / 0.62))
            for i in range(m):
                u = -w / 2 + w * (i + 0.5) / m
                k.tijolo(u - 0.27, 0.9, 0.12, u + 0.27, 1.02, d / 2 - 0.08, 'WoodLight', sem='bc')
                cor = rng.choice(('FungusCap', 'MushroomCream', 'BlossomYellow', 'PineLight', 'CastleBanner', 'LumeTeal'))
                for q in range(9): k.blob((u + rng.uniform(-0.19, 0.19), 1.02 + rng.uniform(-0.02, 0.05), d / 4 + rng.uniform(-0.22, 0.22)), 0.075, cor, 0)
        elif coisas == 'potes':
            for i in range(6): jarro(b, -w / 2 + w * (i + 0.5) / 6, 0.9, d * 0.27, rng.choice(('RoofTileDark', 'CastleRoof', 'Clay')), rng.uniform(0.7, 1.1))
        elif coisas == 'panos':
            for i in range(5):
                cor = rng.choice(('CastleBanner', 'ClothNavy', 'PaintGreen', 'AgedGold', 'Velvet'))
                k.tube((-w / 2 + w * (i + 0.5) / 5, 1.0, 0.05), (-w / 2 + w * (i + 0.5) / 5, 1.0, d / 2 - 0.05), 0.1, None, 7, cor)
        b.solido(-w / 2, 0, -0.02, w / 2, 0.92, d / 2)
        for sx in (-1, 1): b.solido(sx * w / 2 - 0.06, 0, -d / 2 - 0.06, sx * w / 2 + 0.06, 2.4, -d / 2 + 0.06)


def bigorna(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k, n = b.m, 10
        rng = random.Random(3)
        anel = lambda r, h: [(math.cos(math.tau * i / n) * r * (1.05 if i % 3 == 0 else 0.98), h, math.sin(math.tau * i / n) * r * (1.05 if i % 3 == 0 else 0.98)) for i in range(n)]
        k.rings([anel(0.31, 0), anel(0.275, 0.09), anel(0.255, 0.3), anel(0.262, 0.488)], lambda i, q: 'BarkDark' if q % 3 else 'BarkLight', (False, False))
        k.rings([anel(0.262, 0.488), anel(0.24, 0.5)], 'LogEnd', (False, True))
        k.torneia([(0.268, 0.36), (0.278, 0.37), (0.278, 0.41), (0.268, 0.42)], 'MetalDark', n, tampas=(False, False), liso=False, fase=0)
        k.rings([[(sx * a, h, sz * c - 0.05) for sx, sz in ((-1, -1), (-1, 1), (1, 1), (1, -1))] for a, c, h in ((0.14, 0.2, 0.495), (0.15, 0.21, 0.51), (0.15, 0.21, 0.54), (0.085, 0.13, 0.6), (0.075, 0.115, 0.65), (0.092, 0.17, 0.71), (0.1, 0.22, 0.745), (0.1, 0.22, 0.862))], 'HollowSteelDark')
        k.rings([[(math.cos(math.tau * i / 7) * r, 0.86 - r + (0.02 if j > 2 else 0) + math.sin(math.tau * i / 7) * r, zz) for i in range(7)] for j, (r, zz) in enumerate(((0.082, 0.14), (0.078, 0.24), (0.055, 0.34), (0.03, 0.42), (0.008, 0.47)))], 'HollowSteelDark')
        k.quina(-0.092, 0.856, -0.29, 0.092, 0.872, 0.165, 'HollowSteel', sem='b', ch=0.006, eixo=2)
        k.quina(-0.018, 0.871, -0.25, 0.018, 0.8745, -0.215, 'Soot', sem='b', ch=0.001)
        with b.frame(0.03, 0.905, 0.02, 62):
            k.viga((0, 0, -0.1), (0, 0.0, 0.26), 0.026, 0.03, 'WoodLight')
            k.quina(-0.085, -0.032, -0.145, 0.085, 0.034, -0.075, 'MetalDark', ch=0.01, eixo=0)
        for g in (-1, 1): k.cravo(g * 0.125, 0.54, -0.05, 0.018, 0.012, 'y', cor='MetalDark')
        b.casco([(sx * 0.24, yy, sz * 0.26) for sx in (-1, 1) for yy in (0, 0.84) for sz in (-1, 1)])


def forja(b, x, y, z, yaw=0, w=2.2, acesa=True, alto=3.2):
    with b.frame(x, y, z, yaw):
        rng = random.Random(8)
        k = b.d
        b.k.tijolo(-w / 2, 0, 0, w / 2, 0.8, 1.13, 'CastleStoneDark', sem='bc')
        for i, (p, q) in enumerate((((-w / 2, 1.13), (w / 2, 1.13)), ((w / 2, 1.13), (w / 2, 0)), ((-w / 2, 0), (-w / 2, 1.13)))): alvenaria(k, p, q, 0.0, 0.8, 0.2, seed=7 + i)
        for a, c, d, e in ((-w / 2 - 0.06, w / 2 + 0.06, 0.92, 1.2), (-w / 2 - 0.06, w / 2 + 0.06, 0, 0.22)): k.quina(a, 0.8, d, c, 0.92, e, 'CastleStoneLight', ch=0.02, eixo=0)
        for g in (-1, 1): k.quina(g * (w / 2 - 0.13) - 0.19, 0.8, 0.21, g * (w / 2 - 0.13) + 0.19, 0.92, 0.93, 'CastleStoneLight', sem='tf', ch=0.02, eixo=2)
        k.quina(-w / 2 + 0.2, 0.7, 0.2, w / 2 - 0.2, 0.83, 0.94, 'Soot', sem='b')
        for i in range(24):
            u, v = rng.uniform(-0.31, 0.31) * w, rng.uniform(0.3, 0.84)
            quente = acesa and abs(u) < 0.42
            (b.g if quente else k).blob((u, 0.85, v), rng.uniform(0.045, 0.08), rng.choice(('Ember', 'Fire', 'DrillHot')) if quente else 'Soot', 0, squash=-0.03)
        if acesa:
            for i in range(3): chama(b, -0.3 + i * 0.3, 0.86, 0.55, 1.3, 'pv', i)
            b.marca('fogo', '', 0, 0.88, 0.55, 0, 11)
        h0, h1, f0, f1 = 1.9, alto, 0.52, 0.2
        aba = lambda q, yy, d: [(-w * q, yy, 0.0), (w * q, yy, 0.0), (w * q, yy, d), (-w * q, yy, d)]
        b.k.rings([aba(f0, h0, 1.2), aba(f0, h0 + 0.12, 1.2), aba(f0 - 0.02, h0 + 0.14, 1.16), aba(f1 + 0.04, h1 - 0.42, 0.62), aba(f1, h1 - 0.1, 0.55), aba(f1, h1, 0.55)], lambda i, s: 'CastleStoneLight' if i < 2 else 'CastleStoneDark' if i == 2 else 'CastleStone', (False, True))
        b.k.rings([aba(f0 - 0.045, h0, 1.13)[::-1], aba(f0 - 0.06, h0 + 0.16, 1.08)[::-1], aba(f1 - 0.04, h1 - 0.12, 0.47)[::-1]], 'Soot', (False, True), inside_out=True)
        fora, dentro_ = aba(f0, h0, 1.2), aba(f0 - 0.045, h0, 1.13)
        for i in (1, 2, 3): b.k.quad(fora[i], fora[(i + 1) % 4], dentro_[(i + 1) % 4], dentro_[i], 'CastleStoneLight')
        ya, yb = h0 + 0.14, h1 - 0.42
        lado3 = lambda q, v, d: aba(q, v, d)[1:] + aba(q, v, d)[:1]
        for t in (0.3, 0.65):
            qs = [(f0 - 0.02 + (f1 + 0.04 - f0 + 0.02) * u, ya + (yb - ya) * u, 1.16 + (0.62 - 1.16) * u) for u in (t - 0.06, t)]
            b.k.rings([lado3(qs[0][0], qs[0][1], qs[0][2]), lado3(qs[0][0] + 0.016, qs[0][1], qs[0][2] + 0.016), lado3(qs[1][0] + 0.016, qs[1][1], qs[1][2] + 0.016), lado3(qs[1][0], qs[1][1], qs[1][2])], 'CastleStone', (False, False), closed=False)
        for g in (-1, 1):
            with b.frame(g * (w * f0 - 0.1), 0, 0, 90): k.chapa([(0, h0 - 0.62), (-0.14, h0 - 0.62), (-0.2, h0 - 0.44), (-0.62, h0 - 0.12), (-0.68, h0 + 0.01), (0, h0 + 0.01)], -0.07, 0.07, 'CastleStone', ch=0.012)
        k.quina(-w * f0 - 0.04, h0 - 0.02, 1.2, w * f0 + 0.04, h0 + 0.14, 1.3, 'WoodDark', ch=0.014, eixo=0)
        for u in (-0.42, 0.42): k.cravo(u * w, h0 + 0.06, 1.3, 0.016, 0.01, 'z', cor='MetalDark')
        k.viga((-w * f0 + 0.06, h0, 1.34), (w * f0 - 0.06, h0, 1.34), 0.026, 0.026, 'MetalDark')
        for g in (-1, 1): k.viga((g * (w * f0 - 0.08), h0, 1.29), (g * (w * f0 - 0.08), h0, 1.355), 0.03, 0.03, 'MetalDark')
        for i, u in enumerate((-0.34, -0.17, 0.0, 0.17, 0.32)):
            px = u * w
            k.path([(px, h0 + 0.01, 1.325), (px, h0 + 0.04, 1.355), (px, h0 - 0.02, 1.375), (px, h0 - 0.06, 1.36)], 0.006, 4, 'MetalLight', smooth=False)
            ferramenta(k, ('tenaz', 'martelo', 'atiçador', 'tenaz', 'martelo')[i], px, h0 - 0.06, 1.36, i)
        b.solido(-w / 2, 0, 0, w / 2, 0.92, 1.18)


def ferramenta(k, tipo, x, y, z, seed=1):
    if tipo == 'martelo':
        k.argola((x, y - 0.02, z), 0.02, 0.004, 'MetalDark', 6, 'x')
        k.viga((x, y - 0.04, z), (x, y - 0.36, z), 0.024, 0.018, 'WoodLight')
        k.quina(x - 0.022, y - 0.43, z - 0.075, x + 0.022, y - 0.36, z + 0.05, 'HollowSteelDark', ch=0.008, eixo=2)
        k.quina(x - 0.016, y - 0.42, z + 0.05, x + 0.016, y - 0.37, z + 0.075, 'HollowSteel', ch=0.006, eixo=2)
    elif tipo == 'tenaz':
        for s in (-1, 1):
            k.path([(x + s * 0.012, y, z), (x + s * 0.018, y - 0.32, z), (x - s * 0.01, y - 0.42, z), (x - s * 0.024, y - 0.5, z + 0.012), (x - s * 0.012, y - 0.55, z + 0.03)], 0.007, 4, 'MetalDark', smooth=False)
        k.cravo(x, y - 0.36, z + 0.007, 0.012, 0.008, 'z', cor='HollowSteel')
    else:
        k.argola((x, y - 0.025, z), 0.025, 0.005, 'MetalDark', 6, 'x')
        k.viga((x, y - 0.05, z), (x, y - 0.62, z), 0.014, 0.014, 'MetalDark')
        k.path([(x, y - 0.62, z), (x, y - 0.66, z + 0.02), (x, y - 0.66, z + 0.06)], 0.008, 4, 'MetalDark', smooth=False)


def grade_cela(b, a, c, y, h=2.8, porta=None, cor='MetalDark', aberta=0, solido=True):
    L = math.dist(a, c)
    with b.frame(a[0], y, a[1], vento(a, c)):
        k = b.d
        n = max(2, round(L / 0.19))
        for i in range(n + 1):
            u = L * i / n
            if porta and abs(u - porta) < 0.66: continue
            k.tube((u, 0, 0), (u, h, 0), 0.024, None, 5, cor, (False, False), False)
            if n < 14: k.torneia([(0.036, 0), (0.021, 0.04)], cor, 5, (u, 0, 0), tampas=(False, False), liso=False)
        for yy in (0.16, h * 0.5, h - 0.1):
            for u0, u1 in (((0, porta - 0.62), (porta + 0.62, L)) if porta and yy < h - 0.2 else ((0, L),)):
                if u1 - u0 > 0.05: k.quina(u0, yy - 0.036, -0.034, u1, yy + 0.036, 0.034, cor, ch=0.008, eixo=0)
        if porta:
            for g in (-1, 1): k.quina(porta + g * 0.65 - 0.035, 0, -0.042, porta + g * 0.65 + 0.035, h - 0.07, 0.042, cor, sem='b', ch=0.01, eixo=1)
        if solido:
            for u0, u1 in (((0, porta - 0.62), (porta + 0.62, L)) if porta else ((0, L),)): b.solido(u0, 0, -0.05, u1, h, 0.05)
        if porta:
            alto = h - 0.16
            with b.frame(porta - 0.6, 0, 0, aberta):
                for u in (0.03, 1.17): k.quina(u - 0.028, 0.05, -0.028, u + 0.028, alto, 0.028, cor, ch=0.007, eixo=1)
                for i in range(5): k.tube((0.22 + i * 0.19, 0.09, 0), (0.22 + i * 0.19, alto - 0.04, 0), 0.022, None, 5, cor, (False, False), False)
                for yy in (0.085, 1.05, alto - 0.035): k.quina(0.05, yy - 0.036, -0.03, 1.15, yy + 0.036, 0.03, cor, sem='ed', ch=0.007, eixo=0)
                k.quina(0.93, 0.93, -0.055, 1.185, 1.18, 0.055, 'HollowSteelDark', ch=0.014, eixo=1)
                for g in (-1, 1):
                    k.torneia([(0.026, 0), (0.026, 0.007)] if g > 0 else [(0.026, -0.007), (0.026, 0)], 'AgedGoldDark', 7, (1.06, 1.09, g * 0.055), 'z', liso=False)
                    k.cravo(1.06, 1.09, g * 0.0625, 0.012, 0.003, 'z', g, 'Soot')
                    k.argola((1.06, 0.97, g * 0.064), 0.034, 0.007, 'MetalLight', 7, a0=0, a1=360)
                for yy in (0.4, alto - 0.35): k.torneia([(0.03, -0.07), (0.036, -0.06), (0.036, 0.06), (0.03, 0.07)], 'HollowSteelDark', 7, (0.0, yy, 0), liso=False)
                if solido: b.solido(0, 0, -0.05, 1.18, h - 0.1, 0.05)


def correntes_parede(b, x, y, z, yaw=0, n=2):
    with b.frame(x, y, z, yaw):
        for i in range(n):
            u = (i - (n - 1) / 2) * 0.7
            b.d.tijolo(u - 0.08, 0, 0, u + 0.08, 0.16, 0.05, 'MetalDark', sem='t')
            corrente_ferro(b, (u, 0.04, 0.07), (u + 0.06, -0.62, 0.12), 0.13, camada='m')
            b.m.rings([[(u + 0.06 + math.cos(math.tau * s / 8) * r, -0.7 + math.sin(math.tau * s / 8) * r, zz) for s in range(8)] for r, zz in ((0.055, 0.1), (0.075, 0.1), (0.075, 0.15), (0.055, 0.15), (0.055, 0.1))], 'MetalDark', (False, False))


def manivela(b, x, y, z, yaw=0, w=2.2):
    with b.frame(x, y, z, yaw):
        k = b.m
        for s in (-1, 1):
            for q in (-1, 1): k.tube((s * w / 2, 0, q * 0.45), (s * w / 2, 1.2, 0), 0.06, None, 4, 'WoodDark')
            with b.frame(s * (w / 2 + 0.16), 1.08, 0, 90): roda(b, 0, 0, 0, 0.5, 6)
        k.tube((-w / 2 - 0.2, 1.08, 0), (w / 2 + 0.2, 1.08, 0), 0.07, None, 6, 'MetalDark')
        k.tube((-w * 0.32, 1.08, 0), (w * 0.32, 1.08, 0), 0.2, None, 10, 'WoodLight')
        for i in range(9): k.rings([[(-w * 0.28 + i * 0.13 * w / 2.2 + dx, 1.08 + math.cos(math.tau * s / 10) * r, math.sin(math.tau * s / 10) * r) for s in range(10)] for dx, r in ((-0.03, 0.2), (0, 0.235), (0.03, 0.2))], 'MetalDark', (False, False))
        b.solido(-w / 2, 0, -0.35, w / 2, 1.3, 0.35)


def cama_palha(b, x, y, z, yaw=0, manta='ClothBrown', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, n = b.m, 14
        def anel(rx, rz, h, t): return [(math.cos(math.tau * i / n) * rx * (1 + rng.uniform(-t, t)), h * (1 + rng.uniform(-t, t)), math.sin(math.tau * i / n) * rz * (1 + rng.uniform(-t, t))) for i in range(n)]
        k.rings([anel(0.64, 1.12, 0.0, 0.05), anel(0.56, 1.04, 0.1, 0.05), anel(0.42, 0.88, 0.15, 0.04)], lambda i, s: 'Hay' if s % 3 else 'HayDark', (False, True))
        for i in range(26):
            a = rng.random() * math.tau
            p = Vector((math.cos(a) * 0.56, 0.04, math.sin(a) * 1.02))
            d = Vector((math.cos(a) * rng.uniform(0.08, 0.2), rng.uniform(-0.03, 0.09), math.sin(a) * rng.uniform(0.08, 0.2)))
            k.viga(p - d * 0.4, p + d, 0.018, 0.007, 'Hay' if i % 2 else 'HayDark', ch=0.001)
        with b.frame(0.02, -0.375, 0.05, 4): globals()['manta'](k, 0.9, 2.0, 0.53, -0.25, 0.86, manta, tom(manta), 0.09, seed)
        k.box((0, 0.2, -0.72), (0.52, 0.12, 0.3), 'Canvas', (rng.uniform(-9, 9), -6, 0), 0.042)


def refletor(b, x, y, z, yaw=0, h=2.0, aceso=True, cor='Frost', alcance=13.0, forca=2.6, duplo=True, inclina=16):
    with b.frame(x, y, z, yaw):
        k = b.m
        for i in range(3):
            a = math.tau * i / 3 + 0.5
            p = lambda r, yy: (math.cos(a) * r, yy, math.sin(a) * r)
            k.viga(p(0.52, 0.03), p(0.035, h * 0.52), 0.034, 0.022, 'JumpOrange')
            k.torneia([(0.045, 0), (0.045, 0.02), (0.02, 0.05)], 'Rubber', 6, p(0.52, 0), liso=False)
            k.viga(p(0.27, h * 0.27), (0, h * 0.2, 0), 0.02, 0.014, 'MetalDark', sem='tf')
        k.torneia([(0.03, h * 0.17), (0.03, h * 0.22), (0.019, h * 0.22), (0.019, h * 0.46), (0.045, h * 0.47), (0.045, h * 0.55), (0.024, h * 0.56), (0.024, h * 0.74), (0.036, h * 0.75), (0.018, h * 0.765), (0.018, h - 0.006)], 'SteelGrayLight', 6, liso=False)
        k.torneia([(0.012, 0.02), (0.012, 0.05), (0.028, 0.05), (0.028, 0.065)], 'MetalDark', 6, (0, h * 0.735, 0.012), 'z', liso=False)
        for u in ((-0.26, 0.26) if duplo else (0,)):
            for g in (-1, 1): k.quina(u + g * 0.222 - 0.007, h - 0.02, 0.03, u + g * 0.222 + 0.007, h + 0.11, 0.07, 'MetalDark', ch=0.002, eixo=1)
            k.quina(u - 0.229, h - 0.032, 0.026, u + 0.229, h - 0.012, 0.074, 'MetalDark', ch=0.004, eixo=0)
            with b.frame(u, h + 0.08, 0.05, 0, inclina):
                k.rings([[(sx * 0.21 * f, sy * 0.15 * f2, zz) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for f, f2, zz in ((0.62, 0.62, -0.1), (0.96, 0.96, -0.045), (0.96, 0.96, 0.03), (1.0, 1.0, 0.04), (1.0, 1.0, 0.075), (0.9, 0.86, 0.075), (0.84, 0.8, 0.045))], 'JumpOrange', (True, True))
                for i in range(3): k.quina(-0.1 + i * 0.1 - 0.012, -0.1, -0.118, -0.1 + i * 0.1 + 0.012, 0.1, -0.05, 'MetalDark', sem='f', eixo=1)
                (b.g if aceso else k).tijolo(-0.172, -0.114, 0.046, 0.172, 0.114, 0.056, cor if aceso else 'VisorGlass', sem='t')
                for i in (-1, 1): k.viga((i * 0.065, -0.128, 0.07), (i * 0.065, 0.128, 0.07), 0.009, 0.009, 'MetalDark', sem='tf')
                k.viga((-0.188, 0.0, 0.074), (0.188, 0.0, 0.074), 0.009, 0.009, 'MetalDark', sem='tf')
                for g in (-1, 1): k.torneia([(0.022, 0), (0.022, 0.016)], 'Rubber', 6, (g * 0.215 - 0.008 + g * 0.012, 0, 0), 'x', liso=False)
        if duplo: k.quina(-0.5, h - 0.05, 0.034, 0.5, h - 0.03, 0.066, 'SteelGrayLight', ch=0.004, eixo=0)
        k.torneia([(0.034, h - 0.07), (0.04, h - 0.06), (0.04, h - 0.01), (0.02, h)], 'MetalDark', 7, (0, 0, 0.02), liso=False)
        k.path([(0.05, h - 0.05, 0.0), (0.09, h * 0.8, -0.05), (0.03, h * 0.5, -0.06), (0.06, h * 0.2, -0.12), (0.12, 0.02, -0.3), (0.35, 0.014, -0.5)], 0.011, 4, 'Rubber', smooth=False)
        if aceso: luz(b, 0, h + 0.05, 0.6, cor, alcance, forca, 0.03, 1.0)
        b.casco([(math.cos(math.tau * i / 5) * 0.2, yy, math.sin(math.tau * i / 5) * 0.2) for i in range(5) for yy in (0, h)])


def cabo(b, pts, r=0.028, cor='Rubber', camada='m', solto=0.12, seed=1):
    rng = random.Random(seed)
    saida = []
    for p, q in zip(pts, pts[1:]):
        p, q = Vector(p), Vector(q)
        n = max(1, round((q - p).length / 1.1))
        lado = Vector((-(q - p).z, 0, (q - p).x))
        lado = lado.normalized() if lado.length > 1e-3 else Vector()
        for i in range(n): saida.append(p.lerp(q, i / n) + lado * rng.uniform(-solto, solto) * (1 if 0 < i else 0))
    saida.append(Vector(pts[-1]))
    getattr(b, camada).path(saida, r, 5, cor, smooth=False)


def caixa_mer(b, x, y, z, yaw=0, w=0.9, h=0.5, d=0.55, cor='JumpOrange', aberta=False, texto='MERIDIANO', seed=1):
    with b.frame(x, y, z, yaw):
        k = b.m
        t, e = h * 0.68, 0.03
        fundo = {'JumpOrange': 'Rust'}.get(cor, tom(cor))
        k.rings([[(sx * (w / 2 - r), yy, sz * (d / 2 - r)) for sx, sz in ((-1, -1), (-1, 1), (1, 1), (1, -1))] for r, yy in ((0.035, 0.018), (0.012, 0.05), (0.004, t - 0.03), (0.0, t - 0.03), (0.0, t), (e, t), (e, 0.07))], lambda i, s: fundo if i > 4 else cor, (True, True))
        for sx in (-1, 1):
            for sz in (-1, 1): k.quina(sx * (w / 2 - 0.09) - 0.05, 0, sz * (d / 2 - 0.09) - 0.05, sx * (w / 2 - 0.09) + 0.05, 0.03, sz * (d / 2 - 0.09) + 0.05, 'Rubber', sem='b', ch=0.008)
            for i in range(1):
                for sg in (-1, 1): k.quina(sx * (w / 2 - 0.11 - i * 0.075) - 0.016, 0.06, sg * (d / 2 + 0.002) - 0.01, sx * (w / 2 - 0.11 - i * 0.075) + 0.016, t - 0.045, sg * (d / 2 + 0.002) + 0.01, cor, sem='t' if sg > 0 else 'f', eixo=1)
            k.quina(sx * (w / 2 + 0.004) - 0.012, t - 0.16, -0.09, sx * (w / 2 + 0.004) + 0.012, t - 0.055, 0.09, 'MetalDark', ch=0.005, eixo=2)
            k.path([(sx * (w / 2 + 0.012), t - 0.08, -0.065), (sx * (w / 2 + 0.045), t - 0.1, -0.055), (sx * (w / 2 + 0.045), t - 0.1, 0.055), (sx * (w / 2 + 0.012), t - 0.08, 0.065)], 0.0095, 4, 'Rubber', smooth=False)
        k.quina(-w * 0.2, 0.09, d / 2 - 0.004, w * 0.2, t - 0.075, d / 2 + 0.008, 'LabWhite', sem='t', ch=0.003, eixo=0)
        if texto:
            curto = 'MER' if texto == 'MERIDIANO' else texto
            lin = min(0.075, (t - 0.18) * 0.62)
            escrita(b, curto, 0, (0.09 + t - 0.075) / 2 + 0.006, d / 2 + 0.0125, 0, lin, 'LabTeal', 'm', w * 0.34)
        gira = -78 if aberta else 0
        with b.frame(0, t + 0.004, -d / 2, 0, gira):
            H = h - t - 0.004
            linhas = [[(sx * (w / 2 - r), yy, d / 2 + sz * (d / 2 - r)) for sx, sz in ((-1, -1), (-1, 1), (1, 1), (1, -1))] for r, yy in ((e, H * 0.45), (e, 0.0), (0.0, 0.0), (0.0, 0.03), (0.008, 0.03), (0.02, H * 0.7), (0.06, H))]
            k.rings(linhas, lambda i, s: fundo if i == 0 else cor, (True, True))
            for u in (-w * 0.2, w * 0.2): k.quina(u - 0.02, H - 0.008, 0.08, u + 0.02, H + 0.006, d - 0.08, cor, sem='b', ch=0.004, eixo=2)
            k.path([(-0.1, H - 0.01, d / 2), (-0.09, H + 0.045, d / 2), (0.09, H + 0.045, d / 2), (0.1, H - 0.01, d / 2)], 0.012, 4, 'Rubber', smooth=False)
            for u in (-w * 0.33, w * 0.33):
                k.quina(u - 0.028, -0.07, d - 0.002, u + 0.028, 0.045, d + 0.016, 'MetalLight', ch=0.005, eixo=1)
                k.quina(u - 0.018, 0.0, d + 0.014, u + 0.018, 0.035, d + 0.022, 'MetalDark', ch=0.003, eixo=0)
        for u in (-w * 0.3, w * 0.3): k.torneia([(0.013, -0.05), (0.013, 0.05)], 'MetalDark', 5, (u, t + 0.002, -d / 2 - 0.006), 'x', liso=False)
        if aberta:
            rng = random.Random(seed)
            k.quina(-w / 2 + e + 0.004, 0.08, -d / 2 + e + 0.004, w / 2 - e - 0.004, t - 0.09, d / 2 - e - 0.004, 'Rubber', sem='b', ch=0.01, eixo=0)
            for i in range(4):
                u = -w * 0.33 + i * w * 0.22
                k.torneia([(0.05, 0), (0.05, 0.012), (0.038, 0.012)], 'MetalDark', 8, (u, t - 0.095, 0.03), liso=False)
                if i % 3 != 2: cristal_ponta(b.mg, u, t - 0.09, 0.03, 0.03, rng.uniform(0.09, 0.15), rng.choice(('LumeCyan', 'LumeViolet', 'LumeBlue')), i)
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def mesa_campo(b, x, y, z, yaw=0, w=1.8, d=0.75, h=0.76, itens=('papeis', 'amostras', 'lampada'), seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        k.quina(-w / 2, h - 0.03, -d / 2, w / 2, h, d / 2, 'SteelGrayLight', ch=0.008, eixo=0)
        k.quina(-w / 2 + 0.03, h - 0.06, -d / 2 + 0.03, w / 2 - 0.03, h - 0.028, d / 2 - 0.03, 'MetalDark', ch=0.006, eixo=0)
        for s in (-1, 1):
            u = s * (w / 2 - 0.22)
            for g in (-1, 1):
                k.viga((u + g * 0.018, 0.025, g * d * 0.44), (u + g * 0.018, h - 0.05, -g * d * 0.38), 0.03, 0.03, 'MetalDark')
                k.quina(u + g * 0.018 - 0.026, 0, g * d * 0.44 - 0.03, u + g * 0.018 + 0.026, 0.035, g * d * 0.44 + 0.03, 'Rubber', sem='b', ch=0.006)
            k.torneia([(0.018, -0.045), (0.018, 0.045)], 'MetalLight', 6, (u, h * 0.47, 0.012), 'x', liso=False)
        k.viga((-w / 2 + 0.2, 0.2, -d * 0.23), (w / 2 - 0.2, 0.2, -d * 0.23), 0.024, 0.024, 'MetalDark')
        n = len(itens)
        for i, item in enumerate(itens):
            u = -w / 2 + w * (i + 0.5) / n
            if item == 'papeis':
                k.quina(u - 0.13, h, -0.14, u + 0.13, h + 0.012, 0.18, 'WoodDark', sem='b', ch=0.003, eixo=2)
                k.quina(u - 0.045, h + 0.011, -0.15, u + 0.045, h + 0.034, -0.115, 'MetalLight', ch=0.004, eixo=0)
                folhas_soltas(b, u, h + 0.013, 0.03, 0.05, 3, seed + i)
                for q in range(6): k.quina(u - 0.085, h + 0.0305, -0.07 + q * 0.03, u + rng.uniform(0.02, 0.085), h + 0.0325, -0.062 + q * 0.03, 'Soot', sem='b', ch=0.0004, eixo=0)
                k.viga((u + 0.17, h + 0.008, -0.08), (u + 0.2, h + 0.008, 0.07), 0.012, 0.012, 'Hazard')
            elif item == 'amostras':
                k.quina(u - 0.25, h, -0.15, u + 0.25, h + 0.02, -0.01, 'LabWhite', sem='b', ch=0.005, eixo=0)
                for q in range(4):
                    k.torneia([(0.045, 0), (0.045, 0.014), (0.034, 0.014), (0.03, 0.008)], 'MetalDark', 8, (u - 0.18 + q * 0.12, h + 0.019, -0.08), liso=False)
                    cristal_ponta(b.mg, u - 0.18 + q * 0.12, h + 0.025, -0.08, 0.025, rng.uniform(0.09, 0.17), rng.choice(('LumeCyan', 'GeodePink', 'LumeViolet')), q)
                    k.quina(u - 0.205 + q * 0.12, h + 0.0005, 0.03, u - 0.155 + q * 0.12, h + 0.004, 0.07, 'Paper', sem='b', ch=0.001)
            elif item == 'lampada':
                k.torneia([(0.085, 0), (0.085, 0.012), (0.065, 0.026), (0.014, 0.034)], 'PaintGreen', 9, (u, h, -0.15), liso=False)
                k.viga((u, h + 0.025, -0.15), (u - 0.02, h + 0.24, -0.23), 0.014, 0.014, 'MetalLight')
                k.viga((u - 0.02, h + 0.24, -0.23), (u, h + 0.42, -0.06), 0.014, 0.014, 'MetalLight')
                k.blob((u - 0.02, h + 0.24, -0.23), 0.02, 'MetalDark', 0)
                with b.frame(u, h + 0.41, -0.035, 0, 52):
                    k.torneia([(0.02, -0.075), (0.034, -0.06), (0.04, -0.02), (0.088, 0.055), (0.082, 0.055), (0.036, -0.012)], 'PaintGreen', 9, eixo='z', liso=False)
                    b.mg.torneia([(0.05, 0.012), (0.036, 0.032), (0.012, 0.042)], 'Frost', 8, eixo='z', liso=False)
            elif item == 'radio':
                k.box((u, h + 0.135, 0), (0.42, 0.25, 0.2), 'ClothOlive', bevel=0.022)
                k.quina(u - 0.185, h + 0.03, 0.096, u + 0.185, h + 0.24, 0.106, 'MetalDark', sem='t', ch=0.003, eixo=0)
                k.torneia([(0.062, 0), (0.062, 0.008), (0.05, 0.008), (0.045, 0.003)], 'SteelGrayDark', 10, (u + 0.1, h + 0.1, 0.106), 'z', liso=False)
                for q in range(3): k.quina(u + 0.06, h + 0.075 + q * 0.022, 0.108, u + 0.14, h + 0.083 + q * 0.022, 0.115, 'MetalLight', sem='t', ch=0.001, eixo=0)
                for q in range(3): k.torneia([(0.02, 0), (0.02, 0.014), (0.015, 0.02)], 'MetalLight', 7, (u - 0.14 + q * 0.055, h + 0.075, 0.106), 'z', liso=False)
                b.mg.quina(u - 0.165, h + 0.14, 0.104, u + 0.0, h + 0.215, 0.1105, 'Hazard', sem='t', ch=0.002, eixo=0)
                k.quina(u - 0.07, h + 0.145, 0.109, u - 0.064, h + 0.21, 0.1145, 'HullRed', sem='t', ch=0.0005)
                k.path([(u - 0.13, h + 0.25, 0), (u - 0.12, h + 0.3, 0), (u + 0.12, h + 0.3, 0), (u + 0.13, h + 0.25, 0)], 0.012, 5, 'Rubber', smooth=False)
                k.path([(u + 0.18, h + 0.24, -0.05), (u + 0.21, h + 0.5, -0.065), (u + 0.24, h + 0.78, -0.08)], (0.007, 0.005, 0.003), 4, 'MetalLight', smooth=False)
            elif item == 'livros': pilha_livros(b, u, h, 0, 4, seed + i, True)
            elif item == 'cafe':
                with b.frame(u, h, 0.1): k.torneia([(0.034, 0), (0.042, 0.012), (0.042, 0.095), (0.036, 0.095), (0.034, 0.075)], 'ClothWhite', 8, liso=False), k.argola((0.045, 0.052, 0), 0.026, 0.007, 'ClothWhite', 6)
                k.torneia([(0.052, 0), (0.056, 0.012), (0.056, 0.2), (0.046, 0.225), (0.05, 0.23), (0.05, 0.28), (0.036, 0.295)], lambda q, g: 'MetalLight' if q > 2 else 'HullRed', 9, (u + 0.14, h, -0.05), liso=False)
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def quadro_notas(b, x, y, z, yaw=0, w=1.8, h=1.2, pe=True, seed=1, tema='castelo'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, topo = b.m, 1.0 if pe else 0.0
        if pe:
            for s in (-1, 1):
                u = s * (w / 2 + 0.035)
                k.quina(u - 0.022, 0.05, 0.018, u + 0.022, topo + h + 0.06, 0.062, 'MetalDark', ch=0.006, eixo=1)
                k.quina(u - 0.03, 0.03, -0.34, u + 0.03, 0.075, 0.38, 'MetalDark', ch=0.009, eixo=2)
                k.viga((u, 0.07, -0.26), (u, 0.62, 0.03), 0.028, 0.028, 'MetalDark')
                for zz in (-0.31, 0.35): k.torneia([(0.034, -0.036), (0.034, 0.036)], 'Rubber', 8, (u, 0.034, zz), 'x', liso=False)
                k.torneia([(0.026, 0), (0.026, 0.02), (0.012, 0.028)] if s > 0 else [(0.012, -0.028), (0.026, -0.02), (0.026, 0)], 'MetalLight', 7, (u + s * 0.022, topo + h * 0.5, 0.04), 'x', liso=False)
            k.quina(-w / 2 - 0.02, 0.3, 0.028, w / 2 + 0.02, 0.34, 0.052, 'MetalDark', sem='ed', ch=0.006, eixo=0)
        with b.frame(0, topo + h / 2, 0.012):
            moldura(k, w, h, 0.045, 0.05, 'MetalLight', 'SteelGrayDark', False)
            k.pol([(-w / 2 + 0.04, -h / 2 + 0.04, 0.012), (w / 2 - 0.04, -h / 2 + 0.04, 0.012), (w / 2 - 0.04, h / 2 - 0.04, 0.012), (-w / 2 + 0.04, h / 2 - 0.04, 0.012)], 'LabWhite')
        k.quina(-w * 0.3, topo - 0.004, 0.05, w * 0.3, topo + 0.012, 0.13, 'MetalLight', ch=0.004, eixo=0)
        for i, c in enumerate(('HullRed', 'ClothBlue', 'Soot')): k.viga((-0.2 + i * 0.14, topo + 0.02, 0.09), (-0.1 + i * 0.14, topo + 0.02, 0.092), 0.018, 0.018, c)
        z0 = 0.0285
        f = lambda pts, c, n=0: k.pol([(u, topo + v, z0 + 0.0042 * n) for u, v in (pts if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1])) > 0 else pts[::-1])], c)
        def risco(p, q, c, n=1, g=0.011):
            d = Vector((q[0] - p[0], q[1] - p[1]))
            t = Vector((-d.y, d.x)).normalized() * g / 2
            f([(p[0] - t.x, p[1] - t.y), (q[0] - t.x, q[1] - t.y), (q[0] + t.x, q[1] + t.y), (p[0] + t.x, p[1] + t.y)], c, n)
        q = w / 1.8
        if tema == 'castelo':
            f([(-0.82 * q, 0.13), (0.24 * q, 0.13), (0.24 * q, 0.2), (0.06 * q, 0.25), (-0.4 * q, 0.27), (-0.7 * q, 0.22), (-0.82 * q, 0.17)], 'CavernRockLight')
            for u, l, a in ((-0.62, 0.07, 0.58), (-0.42, 0.13, 0.46), (-0.2, 0.09, 0.8), (0.0, 0.07, 0.6)):
                f([((u - l) * q, 0.22), ((u + l) * q, 0.22), ((u + l) * q, a), ((u - l) * q, a)], 'PlasterSky', 1)
                f([((u - l * 1.35) * q, a - 0.005), ((u + l * 1.35) * q, a - 0.005), (u * q, a + 0.17)], 'ClothBlue', 2)
                f([((u - l * 0.25) * q, a - 0.14), ((u + l * 0.25) * q, a - 0.14), ((u + l * 0.25) * q, a - 0.05), ((u - l * 0.25) * q, a - 0.05)], 'ClothNavy', 2)
            risco((-0.8 * q, 0.2), (-0.8 * q, 0.98), 'HullRed', 1)
            for i in range(5): risco((-0.83 * q, 0.2 + i * 0.195), (-0.77 * q, 0.2 + i * 0.195), 'HullRed', 2)
            risco((-0.2 * q, 0.97), (0.12 * q, 1.04), 'HullRed', 1)
            f([(-0.2 * q, 0.95), (-0.13 * q, 0.96), (-0.15 * q, 1.0)], 'HullRed', 3)
        else:
            for i in range(5): risco((-0.7 * q, 0.95 - i * 0.14), ((-0.1 + 0.12 * (i % 3)) * q, 0.95 - i * 0.14), 'Soot' if i % 2 else 'ClothBlue')
        notas = []
        for i in range(5):
            for _ in range(12):
                u, v = (0.42 + rng.uniform(0, 0.36)) * q, rng.uniform(0.24, h - 0.24)
                if all(abs(u - a) > 0.2 or abs(v - c) > 0.26 for a, c in notas): break
            else: continue
            notas.append((u, v))
            with b.frame(u, topo + v, z0 + 0.003, 0, 0, rng.uniform(-8, 8)):
                cor = ('Paper', 'KhakiLight', 'PlasterSky')[i % 3]
                k.quina(-0.085, -0.115, 0, 0.085, 0.115, 0.004, cor, sem='t', ch=0.001, eixo=1)
                if i % 3 == 2:
                    k.pol([(-0.065, -0.05, 0.0082), (0.065, -0.05, 0.0082), (0.065, 0.06, 0.0082), (-0.065, 0.06, 0.0082)], 'ClothNavy')
                    k.pol([(-0.03, -0.05, 0.0122), (0.03, -0.05, 0.0122), (0.0, 0.045, 0.0122)], 'PlasterSky')
                else:
                    for g in range(4): k.pol([(-0.062, 0.05 - g * 0.036, 0.0082), (0.062 - 0.03 * (g % 2), 0.05 - g * 0.036, 0.0082), (0.062 - 0.03 * (g % 2), 0.06 - g * 0.036, 0.0082), (-0.062, 0.06 - g * 0.036, 0.0082)], 'SteelGrayDark')
                k.torneia([(0.012, 0.004), (0.012, 0.014), (0.007, 0.018)], ('HullRed', 'LabTeal')[i % 2], 6, (0, 0.095, 0), 'z', liso=False)
        b.solido(-w / 2, topo * 0.4, 0, w / 2, topo + h, 0.08)


def fita_zebrada(b, p, q, h=0.95, postes=True, cor='Hazard'):
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    n = max(1, round(L / 2.2))
    for i in range(n + 1):
        c = p.lerp(q, i / n)
        if postes:
            b.m.tube(c, c + Vector((0, h + 0.06, 0)), 0.02, None, 5, 'JumpOrange')
            b.m.tube(c, c + Vector((0, 0.04, 0)), 0.15, None, 8, 'Rubber')
    m = max(2, round(L / 0.35))
    d = (q - p).normalized()
    for i in range(m):
        t0, t1 = i / m, (i + 1) / m
        cai = lambda t: -0.12 * abs(math.sin(math.pi * t * n))
        a, c = p.lerp(q, t0) + Vector((0, h + cai(t0), 0)), p.lerp(q, t1) + Vector((0, h + cai(t1), 0))
        u = Vector((0, 0.07, 0))
        for f in ((a, c, c + u, a + u), (c, a, a + u, c + u)): b.m.quad(*f, cor if i % 2 else 'Black')


def estantes(b, x, z, yaw, comp, y, h=3.0, d=0.42, seed=1, cheio=0.85, escada_a=None, passo=1.9):
    n = max(1, round(comp / passo))
    w = comp / n
    with b.frame(x, y, z, yaw):
        for i in range(n): estante_livros(b, -comp / 2 + w * (i + 0.5), 0, 0, 0, w - 0.06, h, d, cheio, seed=seed * 31 + i, escada_=escada_a == i)


def quitute(b, x, y, z, tipo='pao', giro=0, s=1.0):
    with b.frame(x, y, z, giro, 0, 0, s):
        k = b.m
        if tipo == 'pao':
            k.torneia([(0.02, -0.095), (0.05, -0.06), (0.054, 0.02), (0.044, 0.07), (0.016, 0.095)], 'PlasterOchre', 5, (0, 0.03, 0), 'x', liso=False, fase=0.75)
            for u in (-0.03, 0.03): k.tijolo(u - 0.007, 0.055, -0.032, u + 0.007, 0.086, 0.026, 'HayDark', sem='b')
        elif tipo == 'queijo':
            p = [(0.0, -0.075), (0.085, 0.03), (0.0, 0.065), (-0.085, 0.03)]
            k.rings([[(u, h, w) for u, w in p] for h in (0.0, 0.055)], 'BlossomYellow')
            k.cravo(0.03, 0.055, 0.0, 0.014, -0.004, 'y', cor='HayDark')
        elif tipo == 'coxa':
            k.torneia([(0.012, -0.13), (0.02, -0.122), (0.009, -0.108), (0.011, -0.05), (0.044, 0.0), (0.046, 0.05), (0.015, 0.09)], lambda i, q: 'OldBone' if i < 3 else 'Leather', 5, (0, 0.045, 0), 'x', liso=False)
        else:
            for i in range(3):
                a = math.tau * i / 3 + 0.4
                k.torneia([(0.016, 0.0), (0.038, 0.034), (0.026, 0.064), (0.004, 0.058)], ('CastleBanner', 'PineLight', 'MushroomRed')[i], 6, (math.cos(a) * 0.043, 0, math.sin(a) * 0.043))


def manta(k, w, L, y, z0, z1, cor, faixa=None, cai=0.17, seed=1):
    rng = random.Random(seed)
    n = 4
    linhas = []
    for j in range(n + 1):
        zz = z0 + (z1 - z0) * j / n
        t = rng.uniform(-0.006, 0.006)
        a = cai + (rng.uniform(-0.03, 0.03) if 0 < j < n else 0)
        m = w / 2
        linhas.append([(-m - 0.02, y - a, zz), (-m - 0.026, y - 0.03, zz), (-m + 0.05, y + 0.034 + t, zz), (m - 0.05, y + 0.034 - t, zz), (m + 0.026, y - 0.03, zz), (m + 0.02, y - a, zz), (m - 0.03, y - a, zz), (-m + 0.03, y - a, zz)])
    k.rings(linhas, lambda i, s: faixa if faixa and i in (1, 3) and s < 5 else cor)


def recorta(anel, a, c):
    pts = [(p[0], p[2]) for p in anel][::-1]
    for lim, sinal in ((a, 1), (c, -1)):
        novo = []
        for p, q in zip(pts, pts[1:] + pts[:1]):
            dp, dq = (p[0] - lim) * sinal, (q[0] - lim) * sinal
            if dp >= 0: novo.append(p)
            if dp * dq < 0:
                t = dp / (dp - dq)
                novo.append((p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t))
        pts = novo
    return pts


def haste_apoiada(b, u, tipo, comp):
    with b.frame(u, 0.128, 0.4, 0, -9):
        with b.frame(0, 0, 0, 74 if tipo != 'lanca' else 0): haste(b, 0, 0, 0, 0, 0, 0, tipo, comp)


def frasco(b, x, y, z, cor, tipo=0, s=1.0):
    with b.frame(x, y, z, 0, 0, 0, s):
        perfis = ([(0.03, 0), (0.052, 0.02), (0.052, 0.07), (0.018, 0.115), (0.018, 0.15), (0.024, 0.156)], [(0.028, 0), (0.05, 0.03), (0.058, 0.06), (0.04, 0.1), (0.015, 0.125), (0.015, 0.17), (0.022, 0.176)], [(0.036, 0), (0.036, 0.11), (0.02, 0.135), (0.02, 0.16), (0.027, 0.165)])
        p = perfis[tipo % 3]
        b.mg.torneia(p[:4], cor, 6, tampas=(True, False), liso=False)
        b.m.torneia([(p[3][0] + 0.001, p[3][1] - 0.004), (p[-1][0], p[-1][1]), (p[-1][0] * 0.7, p[-1][1] + 0.022), ], 'WoodLight', 6, tampas=(False, True), liso=False)
        b.m.quina(-0.02, 0.028, 0.04, 0.02, 0.06, p[1][0] * 0.87 + 0.004 + (0.006 if tipo % 3 == 1 else 0), 'Paper', sem='t', ch=0.001)


def pote(b, x, y, z, cor, h=0.17, r=0.07, tampa='WoodLight'):
    b.m.torneia([(r * 0.92, 0), (r, h * 0.78), (r * 0.78, h * 0.9)], cor, 7, (x, y, z), tampas=(True, False), liso=False)
    b.m.torneia([(r * 0.88, h * 0.87), (r * 0.9, h * 0.98), (r * 0.25, h), (r * 0.22, h * 1.12)], tampa, 7, (x, y, z), tampas=(False, True), liso=False)


def moldura(k, w, h, larg=0.09, fundo=0.05, cor='AgedGold', dentro_='AgedGoldDark', enfeite=True):
    a, c = w / 2, h / 2
    faixas = [(0.0, 0.0), (0.0, fundo * 0.7), (larg * 0.24, fundo), (larg * 0.5, fundo * 0.86), (larg * 0.72, fundo * 0.92), (larg, fundo * 0.5), (larg, 0.004)]
    linhas = []
    for r, zz in faixas: linhas.append([(-a + r, -c + r, zz), (a - r, -c + r, zz), (a - r, c - r, zz), (-a + r, c - r, zz)])
    k.rings(linhas, lambda i, s: cor if i in (0, 1, 2, 3) else dentro_, (False, False))
    k.pol([(-a, -c, 0.0), (-a, c, 0.0), (a, c, 0.0), (a, -c, 0.0)], 'WoodDark')
    if enfeite:
        for sx in (-1, 1):
            for sy in (-1, 1):
                r = larg * 0.42
                with k.push(Matrix.Translation((sx * (a - r), sy * (c - r), 0))): k.torneia([(larg * 0.62, fundo * 0.6), (larg * 0.5, fundo * 1.22), (larg * 0.2, fundo * 1.1), (larg * 0.12, fundo * 1.45)], cor, 6, eixo='z', liso=False)
