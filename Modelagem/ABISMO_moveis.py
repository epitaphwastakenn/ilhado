from ABISMO_defesa import *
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
        if eixo == 'x': a, c, d, e = x0 + rng.uniform(-0.02, 0.02), x1 + rng.uniform(-0.02, 0.02), z0 + (z1 - z0) * i / n + 0.004, z0 + (z1 - z0) * (i + 1) / n - 0.004
        else: a, c, d, e = x0 + (x1 - x0) * i / n + 0.004, x0 + (x1 - x0) * (i + 1) / n - 0.004, z0 + rng.uniform(-0.02, 0.02), z1 + rng.uniform(-0.02, 0.02)
        k.tijolo(a, y - esp, d, c, y + rng.uniform(-0.004, 0.004), e, cores[i % len(cores)] if i % 3 else cores[0])


def caneco(b, x, y, z, cor='HollowSteel', s=1.0, taca=False, tomba=0):
    with b.frame(x, y + (0.05 if tomba else 0), z, tomba * 3, tomba, 0, s):
        if taca:
            b.m.tube((0, 0, 0), (0, 0.09, 0), 0.035, 0.012, 4, cor, (False, False), False)
            b.m.tube((0, 0.09, 0), (0, 0.17, 0), 0.025, 0.045, 5, cor, (False, True), False)
        else: b.m.tube((0, 0, 0), (0, 0.13, 0), 0.045, 0.05, 6, cor, (False, True), False)


def prato(b, x, y, z, cor='CastleStoneLight', comida=True, seed=1):
    rng = random.Random(seed)
    b.m.pol([(x + math.cos(-math.tau * i / 7) * 0.14, y + 0.016, z + math.sin(-math.tau * i / 7) * 0.14) for i in range(7)], cor)
    if comida:
        for i in range(rng.randint(1, 3)): b.m.blob((x + rng.uniform(-0.05, 0.05), y + 0.04, z + rng.uniform(-0.05, 0.05)), rng.uniform(0.03, 0.05), rng.choice(('Leather', 'HayDark', 'MushroomRed', 'FungusCap', 'PlasterOchre')), 0)


def jarro(b, x, y, z, cor='RoofTileDark', s=1.0, alca=True, camada='m'):
    with b.frame(x, y, z, 0, 0, 0, s):
        k = getattr(b, camada)
        k.rings([[(math.cos(math.tau * i / 8) * r, h, math.sin(math.tau * i / 8) * r) for i in range(8)] for r, h in ((0.07, 0), (0.12, 0.09), (0.11, 0.2), (0.05, 0.29), (0.065, 0.34))], cor, (True, False), True)
        k.pol([(math.cos(math.tau * i / 8) * 0.05, 0.31, -math.sin(math.tau * i / 8) * 0.05) for i in range(8)], 'Soot')
        if alca: k.path([(0.05, 0.31, 0), (0.15, 0.27, 0), (0.12, 0.14, 0)], 0.014, 4, cor, smooth=False)


def mesa_longa(b, x, y, z, yaw=0, comp=4.0, larg=1.1, posta=True, seed=1, h=0.8, toalha=None, escura=False):
    rng = random.Random(seed)
    cores = ('WoodDark', 'RoofShingleDark', 'PlankDark') if escura else ('WoodLight', 'PlankDark', 'WoodDark')
    with b.frame(x, y, z, yaw):
        k = b.m
        tampo(k, -comp / 2, comp / 2, h, -larg / 2, larg / 2, 0.075, 4, cores, 'x', rng)
        n = max(2, round(comp / 2.2))
        for i in range(n):
            u = -comp / 2 + 0.45 + (comp - 0.9) * i / (n - 1)
            for s in (-1, 1): k.tube((u, 0, s * larg * 0.42), (u, h - 0.08, s * larg * 0.2), 0.055, None, 4, cores[2], (False, False), twist=math.pi / 4)
            k.tijolo(u - 0.05, h - 0.16, -larg * 0.42, u + 0.05, h - 0.075, larg * 0.42, cores[2], sem='c')
        k.tijolo(-comp / 2 + 0.4, 0.28, -0.045, comp / 2 - 0.4, 0.38, 0.045, cores[2])
        if toalha:
            y0 = h + 0.012
            a, c = -larg * 0.24, larg * 0.24
            k.quad((-comp / 2 - 0.03, y0, a), (-comp / 2 - 0.03, y0, c), (comp / 2 + 0.03, y0, c), (comp / 2 + 0.03, y0, a), toalha)
            for s in (-1, 1):
                q = [(s * (comp / 2 + 0.035), y0, a), (s * (comp / 2 + 0.035), y0, c), (s * (comp / 2 + 0.045), h - 0.36, 0), ]
                k.pol(q if s < 0 else q[::-1], toalha)
        if posta:
            passo = 0.72
            m = max(1, int((comp - 0.4) / passo))
            for i in range(m):
                for s in (-1, 1):
                    if rng.random() < 0.3: continue
                    u = -comp / 2 + 0.4 + (comp - 0.8) * (i + 0.5) / m
                    prato(b, u + rng.uniform(-0.05, 0.05), h + 0.004, s * larg * 0.3, rng.choice(('CastleStoneLight', 'WoodLight', 'HollowSteel')), rng.random() < 0.5, seed + i)
                    if rng.random() < 0.7: caneco(b, u + 0.2, h + 0.004, s * larg * 0.22, rng.choice(('HollowSteel', 'AgedGold', 'WoodDark')), 1.0, rng.random() < 0.5, 90 if rng.random() < 0.2 else 0)
            for i in range(max(1, round(comp / 2.4))):
                u = -comp / 2 + comp * (i + 0.5) / max(1, round(comp / 2.4))
                castical(b, u, h + 0.005, 0, 3)
                jarro(b, u + 0.42, h + 0.004, 0.04, rng.choice(('RoofTileDark', 'HollowSteelDark')), 0.9)
        b.solido(-comp / 2, 0, -larg / 2, comp / 2, h, larg / 2)


def banco(b, x, y, z, yaw=0, comp=3.6, h=0.46, cor='PlankDark', tomba=False):
    with b.frame(x, y + (0.16 if tomba else 0), z, yaw, 0 if not tomba else 88):
        k = b.m
        k.tijolo(-comp / 2, h - 0.055, -0.17, comp / 2, h, 0.17, cor)
        for s in (-1, 1): k.tijolo(s * (comp / 2 - 0.3) - 0.04, 0, -0.14, s * (comp / 2 - 0.3) + 0.04, h - 0.055, 0.14, 'WoodDark', sem='c')
        if not tomba: b.solido(-comp / 2, 0, -0.17, comp / 2, h, 0.17)


def cadeira(b, x, y, z, yaw=0, cor='WoodDark', almofada=None, alta=False, bracos=False, tomba=False, h=0.47, s=1.0):
    with b.frame(x, y + (0.24 if tomba else 0), z, yaw, -82 if tomba else 0, 0, s):
        k = b.m
        topo = 1.35 if alta else 0.98
        for sx in (-1, 1):
            k.tijolo(sx * 0.21 - 0.028, 0, 0.17, sx * 0.21 + 0.028, h, 0.226, cor, sem='bc')
            k.tijolo(sx * 0.21 - 0.028, 0, -0.226, sx * 0.21 + 0.028, topo, -0.17, cor, sem='b')
            if bracos:
                k.tijolo(sx * 0.24 - 0.035, h + 0.2, -0.2, sx * 0.24 + 0.035, h + 0.25, 0.24, cor)
                k.tijolo(sx * 0.24 - 0.025, h, 0.18, sx * 0.24 + 0.025, h + 0.2, 0.23, cor, sem='bc')
        k.tijolo(-0.245, h - 0.05, -0.23, 0.245, h, 0.24, cor)
        k.tijolo(-0.2, h + 0.18 if not alta else h + 0.1, -0.215, 0.2, topo - 0.06, -0.185, almofada or 'WoodLight')
        k.tijolo(-0.2, 0.16, -0.21, 0.2, 0.2, -0.18, cor, sem='ed')
        if almofada: k.box((0, h + 0.035, 0.01), (0.42, 0.075, 0.42), almofada, bevel=0.03)
        if alta:
            for sx in (-1, 1): k.blob((sx * 0.21, topo + 0.04, -0.198), 0.045, 'AgedGold', 0)
        if not tomba: b.casco([(sx * 0.24, yy, zz) for sx in (-1, 1) for yy, zz in ((0, 0.24), (0, -0.23), (h, 0.24), (topo - 0.1, -0.23), (topo - 0.1, -0.17))])


def banqueta(b, x, y, z, h=0.45, cor='WoodLight', seed=1):
    k = b.m
    k.tube((x, y + h - 0.05, z), (x, y + h, z), 0.19, None, 8, cor)
    for i in range(3):
        a = math.tau * i / 3 + seed
        k.tube((x + math.cos(a) * 0.17, y, z + math.sin(a) * 0.17), (x + math.cos(a) * 0.1, y + h - 0.05, z + math.sin(a) * 0.1), 0.024, None, 4, 'WoodDark', (False, False))


def trono(b, x, y, z, yaw=0, s=1.0, cor='CastleStoneLight', ouro='AgedGold', pano='CastleBanner', cristal='LumeCyan', degraus=3, larg=5.0):
    with b.frame(x, y, z, yaw, 0, 0, s):
        for i in range(degraus):
            f = (degraus - i) * 0.55
            b.k.tijolo(-larg / 2 - f, i * 0.2, -1.3, larg / 2 + f, (i + 1) * 0.2, 1.3 + f, 'CastleStone' if i % 2 else 'CastleStoneLight', sem='b')
            b.solido(-larg / 2 - f, i * 0.2, -1.3, larg / 2 + f, (i + 1) * 0.2, 1.3 + f)
        alto = degraus * 0.2
        with b.frame(0, alto, -0.3):
            k = b.k
            k.tijolo(-0.75, 0, -0.55, 0.75, 0.24, 0.62, 'CastleStone', sem='b')
            k.tijolo(-0.62, 0.24, -0.5, 0.62, 0.62, 0.5, cor, sem='b')
            b.m.box((0, 0.67, 0.02), (1.02, 0.12, 0.92), pano, bevel=0.05)
            for sx in (-1, 1):
                k.tijolo(sx * 0.64 - 0.13, 0.24, -0.5, sx * 0.64 + 0.13, 1.05, 0.55, cor, sem='b')
                b.d.tijolo(sx * 0.64 - 0.17, 1.05, -0.5, sx * 0.64 + 0.17, 1.15, 0.6, ouro)
                b.d.blob((sx * 0.64, 1.1, 0.6), 0.17, ouro, 1, smooth=True)
                b.d.tijolo(sx * 0.64 - 0.09, 0.34, 0.55, sx * 0.64 + 0.09, 0.95, 0.575, ouro, sem='t')
            costas = [(-0.72, 0.24), (0.72, 0.24), (0.78, 2.3), (0.46, 2.75), (0, 3.35), (-0.46, 2.75), (-0.78, 2.3)]
            for zz, sinal in ((-0.32, 1), (-0.62, -1)): k.pol([(u, v, zz) for u, v in (costas if sinal > 0 else costas[::-1])], cor)
            for (u0, v0), (u1, v1) in zip(costas, costas[1:] + costas[:1]): k.quad((u1, v1, -0.32), (u0, v0, -0.32), (u0, v0, -0.62), (u1, v1, -0.62), 'CastleStone')
            miolo = [(-0.5, 0.75), (0.5, 0.75), (0.54, 2.2), (0.3, 2.5), (0, 2.85), (-0.3, 2.5), (-0.54, 2.2)]
            b.d.pol([(u, v, -0.305) for u, v in miolo], ouro)
            b.m.pol([(u * 0.88, (v - 1.7) * 0.92 + 1.7, -0.29) for u, v in miolo], pano)
            emblema_lume(b.d, 0, 1.75, -0.275, 0.4, ouro)
            for i, (u, v, c, g) in enumerate(() if not cristal else ((-0.95, 2.2, 1.5, -16), (-0.62, 2.7, 1.9, -8), (0, 3.1, 2.5, 0), (0.62, 2.7, 1.9, 8), (0.95, 2.2, 1.5, 16))):
                with b.frame(u, v - 0.5, -0.5, 0, 0, -g):
                    cristal_ponta(b.c, 0, 0, 0, 0.13, c, 'LumeBlue' if i % 2 else 'VeilBlue', i)
                    cristal_ponta(b.g, 0, 0.1, 0.02, 0.07, c * 0.96, cristal, i)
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
        k.tube((0, 0, 0), (0, 0.04 if not alto else 0.08, 0), 0.09 if not alto else 0.2, 0.05, 7, cor)
        k.tube((0, 0.03, 0), (0, h, 0), 0.016 if not alto else 0.03, None, 5, cor, (False, False))
        pontas = [(0, h)] if bracos < 3 else [(-0.13, h - 0.02), (0, h + 0.05), (0.13, h - 0.02)] if not alto else [(-0.3, h), (-0.15, h + 0.08), (0, h + 0.14), (0.15, h + 0.08), (0.3, h)]
        if len(pontas) > 1: k.path([(pontas[0][0], pontas[0][1], 0), (pontas[0][0] * 0.8, h - 0.13 * (2 if alto else 1), 0), (0, h - 0.18 * (2 if alto else 1), 0), (pontas[-1][0] * 0.8, h - 0.13 * (2 if alto else 1), 0), (pontas[-1][0], pontas[-1][1], 0)], 0.013 if not alto else 0.024, 4, cor, smooth=False)
        for u, v in pontas:
            k.tube((u, v, 0), (u, v + 0.02, 0), 0.03, 0.042, 4, cor, (False, True), False)
            k.tube((u, v + 0.02, 0), (u, v + 0.15, 0), 0.022, None, 4, 'MushroomCream', (False, True), False)
            if aceso: b.mg.rings([[(u + math.cos(math.tau * q / 4) * 0.018, v + 0.17, math.sin(math.tau * q / 4) * 0.018) for q in range(4)], [(u, v + 0.26, 0)] * 4], 'Flash', (True, False))
        if aceso and alcance > 0: luz(b, 0, h + 0.35, 0.05, 'TorchGlow', alcance, 1.5, 0.14, 1.7)
        if alto: b.casco([(math.cos(math.tau * i / 6) * 0.12, yy, math.sin(math.tau * i / 6) * 0.12) for i in range(6) for yy in (0, h)])


def cama(b, x, y, z, yaw=0, w=1.1, cor='ClothBrown', dossel=False, rica=False, desfeita=False, seed=1):
    with b.frame(x, y, z, yaw):
        k, L = b.m, 2.1
        madeira = 'WoodDark'
        for sx in (-1, 1):
            for zz in (-L / 2, L / 2): k.tijolo(sx * w / 2 - 0.05, 0, zz - 0.05, sx * w / 2 + 0.05, (2.45 if dossel else 0.95 if zz < 0 else 0.6), zz + 0.05, madeira, sem='b')
            k.tijolo(sx * w / 2 - 0.03, 0.22, -L / 2, sx * w / 2 + 0.03, 0.4, L / 2, madeira, sem='tf')
        k.tijolo(-w / 2, 0.24, -L / 2 - 0.03, w / 2, 1.15 if rica else 0.85, -L / 2 + 0.03, madeira, sem='ed')
        k.tijolo(-w / 2, 0.24, L / 2 - 0.03, w / 2, 0.52, L / 2 + 0.03, madeira, sem='ed')
        k.box((0, 0.44, 0), (w - 0.07, 0.2, L - 0.08), 'ClothWhite', bevel=0.05)
        if desfeita:
            with b.frame(0.1, 0.5, 0.4, 14): k.box((0, 0.03, 0), (w * 0.8, 0.12, 0.8), cor, (0, 0, 4), 0.06)
        else:
            k.box((0, 0.485, 0.28), (w + 0.02, 0.17, L - 0.75), cor, bevel=0.05)
            k.box((0, 0.565, -0.42), (w + 0.03, 0.05, 0.24), 'ClothWhite', bevel=0.02)
        for sx in ((-0.25, 0.25) if w > 1.4 else (0,)): k.box((sx * w, 0.6, -L / 2 + 0.36), (0.5 if w > 1.4 else 0.62, 0.15, 0.34), 'ClothWhite', (0, -10, 0), 0.05)
        if rica:
            escudo(b, 0, 0.98, -L / 2 + 0.05, 0, 0.36, camada='m')
        if dossel:
            k.tijolo(-w / 2 - 0.08, 2.4, -L / 2 - 0.08, w / 2 + 0.08, 2.5, L / 2 + 0.08, madeira)
            for s, a, c in ((1, (-w / 2, L / 2), (w / 2, L / 2)), (1, (w / 2, L / 2), (w / 2, -L / 2)), (1, (-w / 2, -L / 2), (-w / 2, L / 2))):
                n = 6
                for i in range(n):
                    p, q = [(a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t) for t in (i / n, (i + 1) / n)]
                    m = ((p[0] + q[0]) / 2, (p[1] + q[1]) / 2)
                    for vira in (False, True):
                        f = [(p[0], 2.4, p[1]), (m[0], 2.1, m[1]), (q[0], 2.4, q[1])]
                        k.pol(f[::-1] if vira else f, cor if i % 2 else tom(cor))
            for sx in (-1, 1):
                for zz in (-L / 2, L / 2):
                    pts = [(sx * w / 2, 2.38, zz), (sx * (w / 2 + 0.02), 1.3, zz * 0.985), (sx * w / 2, 0.4, zz)]
                    k.path(pts, (0.12, 0.07, 0.13), 6, cor, smooth=False)
        b.solido(-w / 2, 0, -L / 2, w / 2, 0.58, L / 2)
        b.solido(-w / 2, 0.5, -L / 2 - 0.05, w / 2, 1.1 if rica else 0.85, -L / 2 + 0.05)


def beliche_quartel(b, x, y, z, yaw=0, cor='CastleBannerDark', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, L, w = b.m, 2.0, 0.95
        for sx in (-1, 1):
            for zz in (-L / 2, L / 2): k.tijolo(sx * w / 2 - 0.045, 0, zz - 0.045, sx * w / 2 + 0.045, 1.95, zz + 0.045, 'WoodDark', sem='b')
        for h in (0.4, 1.35):
            k.tijolo(-w / 2, h - 0.12, -L / 2, w / 2, h - 0.04, L / 2, 'PlankDark')
            k.box((0, h + 0.03, 0), (w - 0.1, 0.13, L - 0.08), 'KhakiLight', bevel=0.04)
            if rng.random() < 0.75: k.box((rng.uniform(-0.03, 0.03), h + 0.08, 0.3), (w - 0.02, 0.12, L - 0.8), cor, bevel=0.04)
            k.box((0, h + 0.13, -L / 2 + 0.26), (0.5, 0.1, 0.3), 'KhakiLight', bevel=0.04)
        for i in range(4): k.tijolo(w / 2 - 0.02, 0.5 + i * 0.32, L / 2 - 0.55, w / 2 + 0.05, 0.55 + i * 0.32, L / 2 - 0.05, 'WoodLight')
        b.solido(-w / 2, 0, -L / 2, w / 2, 0.5, L / 2)
        b.solido(-w / 2, 1.2, -L / 2, w / 2, 1.45, L / 2)


def barril(b, x, y, z, yaw=0, s=1.0, cor='PlankDark', deitado=False, aberto=False, torneira=False, camada='m', liquido='CastleBannerDark'):
    with b.frame(x, y + (0.34 * s if deitado else 0), z, yaw, 90 if deitado else 0, 0, s):
        k = getattr(b, camada)
        with b.frame(0, -0.45 if deitado else 0, 0):
            n = 9
            perfil = [(0.26, 0), (0.34, 0.3), (0.34, 0.6), (0.26, 0.9)]
            anel = lambda r, h: [(math.cos(math.tau * i / n) * r, h, math.sin(math.tau * i / n) * r) for i in range(n)]
            linhas = [anel(*p) for p in perfil]
            for a, c in zip(linhas, linhas[1:]):
                for i in range(n): k.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], cor if i % 2 else ('WoodDark' if cor != 'WoodDark' else 'RoofShingleDark'))
            for r, h in ((0.3, 0.14), (0.342, 0.45), (0.3, 0.76)):
                a, c = anel(r + 0.012, h - 0.028), anel(r + 0.012, h + 0.028)
                for i in range(n): k.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], 'MetalDark')
            k.pol(list(reversed(anel(0.245, 0.87 if not aberto else 0.74))), liquido if aberto else 'WoodLight')
            if aberto:
                d = anel(0.24, 0.72)
                for i in range(n): k.quad(linhas[-1][i], linhas[-1][(i + 1) % n], d[(i + 1) % n], d[i], 'WoodDark')
            if deitado: k.pol(anel(0.25, 0.02), 'WoodLight')
            if torneira: k.tube((0, 0.9, 0.18), (0, 1.02, 0.18), 0.022, None, 5, 'Brass')
            b.casco([p for q in (anel(0.29, 0), anel(0.31, 0.9)) for p in q[::2]])


def pipas(b, x, y, z, yaw=0, n=3, s=1.5, andares=2, seed=1):
    with b.frame(x, y, z, yaw):
        for a in range(andares):
            for i in range(n - a): barril(b, (i - (n - a - 1) / 2) * 0.74 * s, 0.1 + a * 0.6 * s, 0, 0, s, 'PlankDark' if (i + a) % 2 else 'WoodDark', True, torneira=a == 0)
        k = b.m
        for zz in (-0.3 * s, 0.3 * s): k.tijolo(-n * 0.38 * s, 0, zz - 0.07, n * 0.38 * s, 0.16, zz + 0.07, 'WoodDark')


def caixote(b, x, y, z, yaw=0, s=0.8, h=None, cor='PlankLight', aberto=False, coisa=None, seed=1):
    h = h or s
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tijolo(-s / 2, 0, -s / 2, s / 2, h - (0.05 if aberto else 0), s / 2, cor, sem='b' + ('c' if aberto else ''))
        e = 0.07
        for sx in (-1, 1):
            for sz in (-1, 1): k.tijolo(sx * (s / 2 - e / 2 + 0.012) - e / 2, 0, sz * (s / 2 - e / 2 + 0.012) - e / 2, sx * (s / 2 - e / 2 + 0.012) + e / 2, h + 0.01, sz * (s / 2 - e / 2 + 0.012) + e / 2, 'WoodDark', sem='b')
        for yy in (e / 2, h - e / 2):
            for sz in (-1, 1):
                k.tijolo(-s / 2 + e, yy - e / 2, sz * (s / 2 + 0.006) - 0.016, s / 2 - e, yy + e / 2, sz * (s / 2 + 0.006) + 0.016, 'WoodDark', sem='ed')
                k.tijolo(sz * (s / 2 + 0.006) - 0.016, yy - e / 2, -s / 2 + e, sz * (s / 2 + 0.006) + 0.016, yy + e / 2, s / 2 - e, 'WoodDark', sem='tf')
        if aberto:
            k.quad((-s / 2 + 0.04, h - 0.14, -s / 2 + 0.04), (-s / 2 + 0.04, h - 0.14, s / 2 - 0.04), (s / 2 - 0.04, h - 0.14, s / 2 - 0.04), (s / 2 - 0.04, h - 0.14, -s / 2 + 0.04), 'HayDark')
            if coisa:
                rng = random.Random(seed)
                for i in range(7): k.blob((rng.uniform(-0.3, 0.3) * s, h - 0.09, rng.uniform(-0.3, 0.3) * s), 0.075, coisa, 0)
        b.solido(-s / 2, 0, -s / 2, s / 2, h, s / 2)


def saco(b, x, y, z, yaw=0, s=1.0, cor='Canvas', deitado=False):
    with b.frame(x, y + (0.2 * s if deitado else 0), z, yaw, 84 if deitado else 0, 0, s):
        k = b.m
        k.rings([[(math.cos(math.tau * i / 8) * r * (1.1 if i % 2 else 0.95), h, math.sin(math.tau * i / 8) * r * 0.85) for i in range(8)] for r, h in ((0.2, 0), (0.29, 0.16), (0.26, 0.42), (0.09, 0.58), (0.15, 0.68))], cor, (True, True), True)
        k.tube((0, 0.555, 0), (0, 0.605, 0), 0.1, None, 6, 'Rope')
        if not deitado: b.casco([(math.cos(math.tau * i / 6) * 0.26, h, math.sin(math.tau * i / 6) * 0.22) for i in range(6) for h in (0, 0.55)])


def bau(b, x, y, z, yaw=0, w=1.0, aberto=0, ouro=False, cor='WoodDark', camada='m'):
    with b.frame(x, y, z, yaw):
        k, d, h = getattr(b, camada), 0.58, 0.42
        k.tijolo(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor, sem='bc')
        k.quad((-w / 2, h - 0.03, -d / 2), (-w / 2, h - 0.03, d / 2), (w / 2, h - 0.03, d / 2), (w / 2, h - 0.03, -d / 2), 'AgedGold' if ouro else 'Soot')
        for u in (-w / 2 + 0.05, 0, w / 2 - 0.05): k.tijolo(u - 0.04, 0, -d / 2 - 0.012, u + 0.04, h, d / 2 + 0.012, 'MetalDark' if not ouro else 'AgedGoldDark', sem='bc')
        if ouro and aberto:
            rng = random.Random(4)
            for i in range(9): k.blob((rng.uniform(-0.4, 0.4) * w, h, rng.uniform(-0.2, 0.2)), 0.07, rng.choice(('AgedGold', 'Coin', 'AgedGold', 'HollowSteel')), 0)
        with b.frame(0, h, -d / 2, 0, -aberto):
            n = 5
            arco_ = [(d / 2 - math.cos(math.pi * i / n) * d / 2, math.sin(math.pi * i / n) * d * 0.42) for i in range(n + 1)]
            for (z0, y0), (z1, y1) in zip(arco_, arco_[1:]): k.quad((w / 2, y0, z0), (-w / 2, y0, z0), (-w / 2, y1, z1), (w / 2, y1, z1), cor)
            for s in (-1, 1):
                q = [(s * w / 2, yy, zz) for zz, yy in arco_]
                k.pol(q if s > 0 else q[::-1], cor)
            for u in (-w / 2 + 0.05, 0, w / 2 - 0.05):
                for (z0, y0), (z1, y1) in zip(arco_, arco_[1:]): k.quad((u + 0.045, y0 * 1.05 + 0.006, z0), (u - 0.045, y0 * 1.05 + 0.006, z0), (u - 0.045, y1 * 1.05 + 0.006, z1), (u + 0.045, y1 * 1.05 + 0.006, z1), 'MetalDark' if not ouro else 'AgedGoldDark')
            if aberto: k.quad((-w / 2, 0.005, 0), (w / 2, 0.005, 0), (w / 2, 0.005, d), (-w / 2, 0.005, d), 'RoofShingleDark')
            k.tijolo(-0.06, -0.1, d - 0.01, 0.06, 0.08, d + 0.035, 'AgedGold')
        b.solido(-w / 2, 0, -d / 2, w / 2, h + 0.2, d / 2)


def lamina(b, x, y, z, yaw=0, pitch=0, roll=0, comp=0.95, larg=0.055, cor='HollowSteel', guarda='AgedGold', punho='Leather', camada='m', cruz=0.13):
    with b.frame(x, y, z, yaw, pitch, roll):
        k = getattr(b, camada)
        a = [(-larg, 0.06, 0), (0, 0.06, 0.012), (larg, 0.06, 0), (0, 0.06, -0.012)]
        c = [(-larg * 0.75, comp * 0.86, 0), (0, comp * 0.86, 0.01), (larg * 0.75, comp * 0.86, 0), (0, comp * 0.86, -0.01)]
        for i in range(4):
            j = (i + 1) % 4
            k.quad(a[i], a[j], c[j], c[i], cor if i % 2 else 'HollowSteelDark')
            k.tri(c[i], c[j], (0, comp, 0), cor if i % 2 else 'HollowSteelDark')
        k.tijolo(-cruz, 0.02, -0.022, cruz, 0.065, 0.022, guarda)
        k.tube((0, 0.02, 0), (0, -0.17, 0), 0.018, None, 5, punho)
        k.blob((0, -0.19, 0), 0.034, guarda, 0)


def haste(b, x, y, z, yaw=0, pitch=0, roll=0, tipo='lanca', comp=2.4, camada='m', cor='HollowSteel'):
    with b.frame(x, y, z, yaw, pitch, roll):
        k = getattr(b, camada)
        k.tube((0, 0, 0), (0, comp, 0), 0.02, None, 5, 'WoodDark')
        if tipo == 'lanca':
            for s in (1, -1):
                k.tri((-0.05 * s, comp + 0.08, 0), (0.05 * s, comp + 0.08, 0), (0, comp + 0.42, 0), cor)
                k.tri((0.05 * s, comp + 0.08, 0), (-0.05 * s, comp + 0.08, 0), (0, comp - 0.02, 0), 'HollowSteelDark')
        elif tipo == 'alabarda':
            for s in (1, -1):
                p = [(0.02, comp - 0.42, 0), (0.24, comp - 0.52, 0), (0.33, comp - 0.24, 0), (0.24, comp + 0.02, 0), (0.02, comp - 0.1, 0)]
                k.pol(p[::s], cor)
                q = [(-0.02, comp - 0.32, 0), (-0.02, comp - 0.18, 0), (-0.22, comp - 0.3, 0)]
                k.pol(q[::s], 'HollowSteelDark')
                k.tri((-0.035 * s, comp, 0), (0.035 * s, comp, 0), (0, comp + 0.36, 0), cor)
        elif tipo == 'machado':
            for s in (1, -1):
                for lado in (1, -1):
                    p = [(lado * 0.02, comp - 0.36, 0), (lado * 0.3, comp - 0.46, 0), (lado * 0.36, comp - 0.2, 0), (lado * 0.3, comp + 0.06, 0), (lado * 0.02, comp - 0.06, 0)]
                    k.pol(p[::s * lado], cor if lado > 0 else 'HollowSteelDark')


def suporte_armas(b, x, y, z, yaw=0, w=2.0, seed=1, cheio=0.8):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'suporte de armas', w, 0, 1.5)
        k = b.m
        for s in (-1, 1):
            k.tijolo(s * w / 2 - 0.05, 0, 0.02, s * w / 2 + 0.05, 1.55, 0.12, 'WoodDark', sem='b')
            k.tijolo(s * w / 2 - 0.05, 0, 0.02, s * w / 2 + 0.05, 0.08, 0.5, 'WoodDark', sem='b')
        for yy, zz in ((0.12, 0.42), (1.35, 0.14)): k.tijolo(-w / 2, yy - 0.04, zz - 0.04, w / 2, yy + 0.04, zz + 0.04, 'PlankDark')
        n = max(2, round(w / 0.3))
        for i in range(n):
            if rng.random() > cheio: continue
            u = -w / 2 + w * (i + 0.5) / n
            tipo = rng.choice(('lanca', 'alabarda', 'machado', 'espada', 'espada'))
            if tipo == 'espada': lamina(b, u, 1.18, 0.3, 0, 180, 0, 1.0)
            else: haste(b, u, 0.05, 0.42, 0, -11, rng.uniform(-2, 2), tipo, rng.uniform(1.7, 2.1))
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
            b.k.tijolo(-0.42 * s, 0, -0.4 * s, 0.42 * s, 0.14, 0.4 * s, 'CastleStoneDark', sem='b')
        with b.frame(0, (0.14 if pedestal else 0) + (0.22 * s if tomba else 0), 0, 0, -86 if tomba else 0, 0, s):
            k, g = getattr(b, camada), b.mg if camada == 'm' else b.g
            for l in (-1, 1):
                k.tijolo(l * 0.12 - 0.065, 0, -0.1, l * 0.12 + 0.065, 0.1, 0.2, escura, sem='b')
                k.tube((l * 0.12, 0.08, 0), (l * 0.115, 0.52, 0), 0.065, 0.08, 6, cor, (False, False))
                k.tube((l * 0.115, 0.47, 0.01), (l * 0.115, 0.57, 0.01), 0.095, 0.09, 6, escura)
                k.tube((l * 0.115, 0.54, 0), (l * 0.1, 0.92, 0), 0.08, 0.1, 6, cor, (False, False))
                k.blob((l * 0.29, 1.42, 0), (0.15, 0.13, 0.16), cor, 0, smooth=True)
                k.tube((l * 0.31, 1.38, 0), (l * 0.35, 1.08, 0.03), 0.06, 0.055, 5, escura, (False, False))
                k.tube((l * 0.36, 1.12, 0.01), (l * 0.29, 0.86, 0.25), 0.05, 0.065, 5, cor, (True, True))
            k.rings([[(math.cos(math.tau * (i + 0.5) / 8) * rx, h, math.sin(math.tau * (i + 0.5) / 8) * rz) for i in range(8)] for rx, rz, h in ((0.24, 0.2, 0.82), (0.17, 0.135, 0.98), (0.17, 0.14, 1.04), (0.25, 0.185, 1.28), (0.2, 0.15, 1.46), (0.09, 0.09, 1.52))], lambda i, q: escura if i in (0, 1) else cor, (True, False), True)
            k.tijolo(-0.012, 1.06, 0.17, 0.012, 1.42, 0.195, 'AgedGold')
            k.rings([[(math.cos(math.tau * (i + 0.5) / 8) * r, h, math.sin(math.tau * (i + 0.5) / 8) * r + 0.01) for i in range(8)] for r, h in ((0.11, 1.52), (0.135, 1.6), (0.135, 1.7), (0.09, 1.81), (0.01, 1.85))], cor, (True, False), True)
            k.box((0, 1.655, 0.128), (0.2, 0.035, 0.05), 'Soot')
            k.tijolo(-0.012, 1.54, 0.12, 0.012, 1.8, 0.155, 'AgedGold')
            if aceso:
                for l in (-1, 1): g.box((l * 0.045, 1.655, 0.158), (0.045, 0.018, 0.006), brilho)
            for i in range(3): k.path([(0, 1.84, -0.02 - i * 0.03), (0, 1.98 - i * 0.03, -0.1 - i * 0.05), (0, 1.86 - i * 0.05, -0.24 - i * 0.03)], (0.02, 0.035, 0.01), 4, capa or 'CastleBanner', smooth=False)
            if capa:
                n = 4
                pt = lambda i, j: (-0.24 - 0.05 * j + (0.48 + 0.1 * j) * i / n, 1.42 - j * 0.42, -0.17 - 0.04 * j + 0.05 * math.sin(i * 2.1 + seed) * j * 0.5)
                for i in range(n):
                    for j in range(3):
                        a, c, d, e = pt(i, j), pt(i, j + 1), pt(i + 1, j + 1), pt(i + 1, j)
                        k.quad(e, d, c, a, capa)
                        k.quad(a, c, d, e, tom(capa))
            if arma == 'espada': lamina(b, 0, 0.98, 0.3, 0, 180, 0, 0.94, 0.05, camada=camada)
            elif arma in ('lanca', 'alabarda', 'machado'): haste(b, -0.36, 0.02, 0.26, 0, 0, 0, arma, 2.05, camada)
            elif arma == 'escudo':
                escudo(b, 0.3, 0.75, 0.34, 0, 0.55, camada=camada)
                lamina(b, -0.3, 0.98, 0.3, 0, 180, 0, 0.9, camada=camada)
        if not tomba: b.casco([(sx * 0.32 * s, yy, sz * 0.26 * s) for sx in (-1, 1) for yy in (0, 1.9 * s) for sz in (-1, 1)])


def livros(b, x0, x1, y, z0, z1, h=0.32, seed=1, cheio=0.85, camada='m'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    u = x0
    while u < x1 - 0.08:
        if rng.random() > cheio:
            u += rng.uniform(0.08, 0.24)
            continue
        w = min(x1 - u, rng.uniform(0.09, 0.34))
        cor, alto = rng.choice(capas), h * rng.uniform(0.66, 0.98)
        fundo = z0 + (z1 - z0) * rng.uniform(0.8, 0.97)
        k.quad((u, y, fundo), (u + w - 0.006, y, fundo), (u + w - 0.006, y + alto, fundo), (u, y + alto, fundo), cor)
        k.quad((u, y + alto, fundo), (u + w - 0.006, y + alto, fundo), (u + w - 0.006, y + alto, z0), (u, y + alto, z0), 'OldBone')
        sorte = rng.random()
        if sorte < 0.3: k.quad((u, y + alto * 0.66, fundo + 0.004), (u + w - 0.006, y + alto * 0.66, fundo + 0.004), (u + w - 0.006, y + alto * 0.78, fundo + 0.004), (u, y + alto * 0.78, fundo + 0.004), 'AgedGold')
        elif sorte < 0.5 and w > 0.16: k.quad((u + w * 0.45, y, fundo + 0.004), (u + w * 0.5, y, fundo + 0.004), (u + w * 0.5, y + alto, fundo + 0.004), (u + w * 0.45, y + alto, fundo + 0.004), 'Soot')
        u += w


def estante_livros(b, x, y, z, yaw=0, w=1.8, h=2.6, d=0.42, cheio=0.85, cor='WoodDark', seed=1, escada_=False, topo=True, dupla=False):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'estante', w, 0, h)
        k = b.m
        for s in (-1, 1): k.tijolo(s * w / 2 - 0.04, 0, 0, s * w / 2 + 0.04, h, d, cor, sem='b' if dupla else 'bt')
        k.quad((-w / 2, 0, 0.02 if not dupla else d / 2), (w / 2, 0, 0.02 if not dupla else d / 2), (w / 2, h, 0.02 if not dupla else d / 2), (-w / 2, h, 0.02 if not dupla else d / 2), 'RoofShingleDark')
        if dupla: k.quad((w / 2, 0, d / 2), (-w / 2, 0, d / 2), (-w / 2, h, d / 2), (w / 2, h, d / 2), 'RoofShingleDark')
        n = max(2, round(h / 0.52))
        passo = (h - 0.12) / n
        for i in range(n + 1):
            yy = 0.06 + i * passo
            k.tijolo(-w / 2, yy - 0.03, 0 if dupla else 0.01, w / 2, yy, d - 0.01, 'PlankDark', sem='ed' + ('' if dupla else 't'))
            if i < n:
                livros(b, -w / 2 + 0.05, w / 2 - 0.05, yy, (d / 2 if dupla else 0.04), d - 0.05, passo - 0.05, seed * 17 + i, cheio)
                if dupla:
                    with b.frame(0, 0, d, 180): livros(b, -w / 2 + 0.05, w / 2 - 0.05, yy, d / 2, d - 0.05, passo - 0.05, seed * 19 + i, cheio)
        if topo: k.tijolo(-w / 2 - 0.1, h, -0.02 if dupla else 0, w / 2 + 0.1, h + 0.1, d + 0.06, cor, sem='' if dupla else 't')
        if escada_:
            for s in (-0.2, 0.2): k.tube((w * 0.22 + s, 0, d + 0.62), (w * 0.22 + s, h - 0.15, d + 0.03), 0.025, None, 4, 'WoodLight')
            for i in range(int(h / 0.32) - 1):
                t = (i + 0.7) * 0.32 / h
                k.tube((w * 0.22 - 0.2, h * t, d + 0.62 - 0.59 * t), (w * 0.22 + 0.2, h * t, d + 0.62 - 0.59 * t), 0.018, None, 4, 'WoodLight', (False, False))
        b.solido(-w / 2, 0, 0, w / 2, h, d)


def pilha_livros(b, x, y, z, n=4, seed=1, aberto=False):
    rng = random.Random(seed)
    h = y
    for i in range(n):
        w, d, e = rng.uniform(0.2, 0.3), rng.uniform(0.28, 0.38), rng.uniform(0.04, 0.08)
        with b.frame(x + rng.uniform(-0.03, 0.03), h, z + rng.uniform(-0.03, 0.03), rng.uniform(-35, 35)):
            cor = rng.choice(capas)
            b.m.tijolo(-w / 2, 0, -d / 2, w / 2, e, d / 2, cor, sem='b')
            b.m.tijolo(-w / 2 + 0.01, 0.01, d / 2 - 0.004, w / 2 - 0.02, e - 0.01, d / 2 + 0.003, 'Paper', sem='tb')
        h += e
    if aberto: livro_aberto(b, x, h, z, rng.uniform(-30, 30))
    return h


def livro_aberto(b, x, y, z, yaw=0, s=1.0, cor='Leather', brilha=False):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        k.tijolo(-0.25, 0, -0.18, 0.25, 0.012, 0.18, cor, sem='b')
        em = b.mg if brilha else k
        for l in (-1, 1):
            p = [(0, 0.03, -0.165), (0, 0.03, 0.165), (l * 0.12, 0.052, 0.165), (l * 0.12, 0.052, -0.165)]
            q = [(l * 0.12, 0.052, -0.165), (l * 0.12, 0.052, 0.165), (l * 0.235, 0.024, 0.165), (l * 0.235, 0.024, -0.165)]
            for f in (p, q): em.quad(*(f if l > 0 else f[::-1]), 'Paper' if not brilha else 'LumeWhite')
            for i in range(4): k.quad(*([(l * 0.05, 0.047, -0.11 + i * 0.06), (l * 0.05, 0.047, -0.1 + i * 0.06), (l * 0.2, 0.046, -0.1 + i * 0.06), (l * 0.2, 0.046, -0.11 + i * 0.06)][::l]), 'Soot')


def leitoril(b, x, y, z, yaw=0, brilha=False, h=1.12):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tijolo(-0.25, 0, -0.2, 0.25, 0.07, 0.2, 'WoodDark', sem='b')
        k.tube((0, 0.06, 0), (0, h - 0.06, 0), 0.06, 0.045, 6, 'WoodDark')
        with b.frame(0, h, 0, 0, 24):
            k.tijolo(-0.33, -0.03, -0.23, 0.33, 0.01, 0.23, 'WoodDark')
            k.tijolo(-0.33, 0.01, 0.2, 0.33, 0.05, 0.23, 'WoodLight')
            livro_aberto(b, 0, 0.012, -0.02, 180, 1.15, 'CastleBannerDark', brilha)
        b.solido(-0.25, 0, -0.2, 0.25, h, 0.2)


def folhas_soltas(b, x, y, z, r=0.5, n=6, seed=1, cor='Paper', camada='m'):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        with b.frame(x + math.cos(a) * d, y + 0.006 + i * 0.002, z + math.sin(a) * d, rng.random() * 360): getattr(b, camada).quad((-0.1, 0, -0.14), (-0.1, 0, 0.14), (0.1, 0, 0.14), (0.1, 0, -0.14), cor if i % 4 else 'Bone')


def escrivaninha(b, x, y, z, yaw=0, w=1.7, seed=1, vela=True, coisas=True, cor='WoodDark'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, d, h = b.m, 0.8, 0.8
        tampo(k, -w / 2, w / 2, h, -d / 2, d / 2, 0.06, 3, (cor, 'RoofShingleDark'), 'x', rng)
        for s in (-1, 1):
            k.tijolo(s * (w / 2 - 0.2) - 0.2, 0.06, -d / 2 + 0.06, s * (w / 2 - 0.2) + 0.2, h - 0.06, d / 2 - 0.08, cor, sem='c')
            for i in range(3):
                k.tijolo(s * (w / 2 - 0.2) - 0.16, 0.12 + i * 0.21, d / 2 - 0.085, s * (w / 2 - 0.2) + 0.16, 0.29 + i * 0.21, d / 2 - 0.06, 'WoodLight', sem='t')
                k.blob((s * (w / 2 - 0.2), 0.205 + i * 0.21, d / 2 - 0.045), 0.02, 'AgedGold', 0)
        k.quad((w / 2 - 0.4, 0.1, -d / 2 + 0.08), (-w / 2 + 0.4, 0.1, -d / 2 + 0.08), (-w / 2 + 0.4, h - 0.06, -d / 2 + 0.08), (w / 2 - 0.4, h - 0.06, -d / 2 + 0.08), cor)
        if coisas:
            folhas_soltas(b, -0.1, h, 0.05, 0.28, 6, seed)
            pilha_livros(b, w / 2 - 0.28, h, -0.1, rng.randint(2, 4), seed)
            k.tube((-w / 2 + 0.3, h, -0.12), (-w / 2 + 0.3, h + 0.07, -0.12), 0.035, 0.025, 6, 'Soot')
            k.path([(-w / 2 + 0.3, h + 0.05, -0.12), (-w / 2 + 0.34, h + 0.2, -0.16), (-w / 2 + 0.42, h + 0.32, -0.2)], (0.006, 0.018, 0.004), 3, 'EyeWhite', smooth=False)
        if vela: castical(b, -w / 2 + 0.55, h, -0.2, 1)
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def globo(b, x, y, z, r=0.42, seed=1, cor='CastleRoof', terra='AgedGold'):
    k = b.m
    for i in range(3):
        a = math.tau * i / 3 + 0.4
        k.path([(x + math.cos(a) * r * 0.9, y, z + math.sin(a) * r * 0.9), (x + math.cos(a) * r * 0.2, y + 0.35, z + math.sin(a) * r * 0.2), (x + math.cos(a) * r * 1.05, y + 0.72, z + math.sin(a) * r * 1.05)], 0.025, 4, 'WoodDark', smooth=False)
    c = (x, y + 0.72 + r * 0.55, z)
    k.blob(c, r, lambda d: terra if noise.noise(d * 1.7 + Vector((seed, 2, 5))) > 0.12 else cor, 1)
    k.rings([[(c[0] + math.cos(math.tau * i / 14) * q, c[1] + yy, c[2] + math.sin(math.tau * i / 14) * q) for i in range(14)] for q, yy in ((r * 1.08, -0.03), (r * 1.2, -0.03), (r * 1.2, 0.03), (r * 1.08, 0.03), (r * 1.08, -0.03))], 'AgedGold', (False, False))
    b.casco([(x + math.cos(math.tau * i / 6) * r, yy, z + math.sin(math.tau * i / 6) * r) for i in range(6) for yy in (y, c[1] + r * 0.7)])


def armila(b, x, y, z, r=0.8, cor='AgedGold', luz_='LumeCyan', camada='m', brilho='mg'):
    k = getattr(b, camada)
    k.tube((x, y, z), (x, y + 0.12, z), r * 0.5, r * 0.36, 8, 'CastleStoneDark')
    k.tube((x, y + 0.12, z), (x, y + 0.7, z), 0.07, 0.05, 6, cor)
    c = Vector((x, y + 0.7 + r, z))
    for i, (yaw, pitch, q) in enumerate(((0, 90, 1.0), (40, 62, 0.92), (110, 25, 0.84), (0, 0, 0.76))):
        with b.frame(c.x, c.y, c.z, yaw, pitch):
            n, a = 18, r * q
            k.rings([[(math.cos(math.tau * s / n) * o, yy, math.sin(math.tau * s / n) * o) for s in range(n)] for o, yy in ((a - 0.035, -0.022), (a + 0.012, -0.022), (a + 0.012, 0.022), (a - 0.035, 0.022), (a - 0.035, -0.022))], cor if i % 2 == 0 else 'AgedGoldDark', (False, False))
    getattr(b, brilho).blob(tuple(c), r * 0.17, luz_, 0)
    b.casco([(x + math.cos(math.tau * i / 6) * r * 0.7, yy, z + math.sin(math.tau * i / 6) * r * 0.7) for i in range(6) for yy in (y, c.y + r * 0.6)])


def telescopio(b, x, y, z, yaw=0, inclina=28, s=1.0):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        for i in range(3):
            a = math.tau * i / 3 + 0.5
            k.tube((math.cos(a) * 0.55, 0, math.sin(a) * 0.55), (0, 1.25, 0), 0.035, 0.03, 4, 'WoodDark')
        with b.frame(0, 1.32, 0, 0, -inclina):
            for z0, z1, r0, r1, c in ((-0.75, -0.2, 0.07, 0.085, 'AgedGoldDark'), (-0.2, 0.55, 0.1, 0.11, 'AgedGold'), (0.55, 1.35, 0.13, 0.15, 'AgedGoldDark'), (1.3, 1.42, 0.18, 0.18, 'AgedGold')): k.tube((0, 0, z0), (0, 0, z1), r0, r1, 9, c)
            b.mg.tube((0, 0, 1.415), (0, 0, 1.43), 0.14, None, 9, 'LumeBlue')
        b.casco([(math.cos(math.tau * i / 6) * 0.4, yy, math.sin(math.tau * i / 6) * 0.4) for i in range(6) for yy in (0, 1.4)])


def caldeirao(b, x, y, z, s=1.0, tripe=True, cheio='CastleBannerDark', fogo=True, corrente=0.0):
    with b.frame(x, y + (0.3 * s if tripe else 0), z, 0, 0, 0, s):
        k = b.m
        k.rings([[(math.cos(math.tau * i / 9) * r, h, math.sin(math.tau * i / 9) * r) for i in range(9)] for r, h in ((0.16, 0), (0.34, 0.14), (0.38, 0.34), (0.31, 0.52), (0.36, 0.57), (0.3, 0.57), (0.28, 0.47))], 'Soot', (True, False), True)
        (b.mg if cheio.startswith(('Lume', 'Fungus')) else k).pol([(math.cos(-math.tau * i / 9) * 0.29, 0.48, math.sin(-math.tau * i / 9) * 0.29) for i in range(9)], cheio)
        if tripe:
            for i in range(3):
                a = math.tau * i / 3
                k.tube((math.cos(a) * 0.4, -0.3, math.sin(a) * 0.4), (math.cos(a) * 0.3, 0.12, math.sin(a) * 0.3), 0.03, None, 4, 'MetalDark')
            if fogo:
                for i in range(5): b.mg.blob((math.cos(i * 1.26) * 0.14, -0.25, math.sin(i * 1.26) * 0.14), 0.06, 'Ember', 0)
                chama(b, 0, -0.28, 0, 1.0, 'pv', 2)
                b.marca('tocha', '', 0, -0.22, 0, 0, 7)
        if corrente > 0: corrente_ferro(b, (0, 0.55, 0), (0, 0.55 + corrente, 0), 0.12, camada='m')
        b.casco([(math.cos(math.tau * i / 6) * 0.36, yy, math.sin(math.tau * i / 6) * 0.36) for i in range(6) for yy in (-0.3 if tripe else 0, 0.55)])


def prateleira(b, x, y, z, yaw=0, w=1.8, niveis=2, coisas='potes', seed=1, d=0.3, passo=0.42):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'prateleira', w, 0, niveis * passo)
        k = b.m
        for i in range(niveis):
            yy = i * passo
            k.tijolo(-w / 2, yy - 0.035, 0, w / 2, yy, d, 'PlankDark', sem='t')
            for s in (-1, 1): k.pol([(s * (w / 2 - 0.15) + 0.025, yy - 0.035, 0.01), (s * (w / 2 - 0.15) + 0.025, yy - 0.035, d - 0.05), (s * (w / 2 - 0.15) + 0.025, yy - 0.24, 0.01)], 'WoodDark'), k.pol([(s * (w / 2 - 0.15) - 0.025, yy - 0.24, 0.01), (s * (w / 2 - 0.15) - 0.025, yy - 0.035, d - 0.05), (s * (w / 2 - 0.15) - 0.025, yy - 0.035, 0.01)], 'WoodDark')
            if coisas == 'livros': livros(b, -w / 2 + 0.05, w / 2 - 0.05, yy, 0.02, d - 0.04, passo - 0.12, seed + i, 0.75)
            else:
                u = -w / 2 + 0.12
                while u < w / 2 - 0.1:
                    q = rng.random()
                    if coisas == 'pocoes' and q < 0.7:
                        cor = rng.choice(('LumeCyan', 'FungusGlow', 'LumeViolet', 'TorchGlow', 'GeodePink'))
                        b.mg.tube((u, yy + 0.01, d * 0.5), (u, yy + 0.12, d * 0.5), 0.05, 0.03, 6, cor)
                        k.tube((u, yy + 0.12, d * 0.5), (u, yy + 0.2, d * 0.5), 0.02, 0.026, 5, 'WoodLight')
                    elif q < 0.35: jarro(b, u, yy, d * 0.5, rng.choice(('RoofTileDark', 'CastleRoof', 'Clay')), 0.7, False)
                    elif q < 0.6: k.tube((u, yy, d * 0.5), (u, yy + rng.uniform(0.12, 0.22), d * 0.5), 0.07, None, 7, rng.choice(('Clay', 'KhakiLight', 'PlasterOchre', 'CastleStoneLight')))
                    elif q < 0.8: caneco(b, u, yy, d * 0.5, rng.choice(('HollowSteel', 'WoodDark')))
                    u += rng.uniform(0.16, 0.3)


def cozinha_forno(b, x, y, z, yaw=0, w=2.4, aceso=True):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'forno', w, 0, 1.9)
        k, rng = b.d, random.Random(5)
        b.k.tijolo(-w / 2, 0, 0, w / 2, 0.95, 1.5, 'CastleStone', sem='bt')
        reveste(b, [(-w / 2, 0, 1.5), (w / 2, 0, 1.5), (w / 2, 0.95, 1.5), (-w / 2, 0.95, 1.5)], estilo('sala', relevo=0.5, fiada=0.32, pedra=(0.3, 0.7)), rng)
        n = 7
        for i in range(n):
            for j in range(3):
                p = lambda a, e: (-math.cos(math.pi * a / n) * math.cos(math.pi / 2 * e / 3) * w * 0.44, 0.95 + math.sin(math.pi / 2 * e / 3) * 1.0, 0.62 + (math.sin(math.pi * a / n)) * math.cos(math.pi / 2 * e / 3) * 0.72)
                q = [p(i, j), p(i + 1, j), p(i + 1, j + 1), p(i, j + 1)]
                if j == 2: k.tri(q[0], q[1], q[2], 'Scree')
                else: k.quad(*q, 'Scree' if (i + j) % 2 else 'AdobeDark')
        with b.frame(0, 0.98, 1.33):
            f = dict(tipo='arco', w=0.8, lo=0.0, hi=0.62, flecha=0.4, c=0)
            aduelas(k, f, 0.02, 0.18, 0.06, 'CastleStoneLight', rng, None)
            k.pol([(u, v, 0.04) for u, v in reversed(caminho_vao(f, 4))], 'Soot')
            if aceso:
                for i in range(6): b.g.blob((-0.25 + i * 0.1, 0.05, 0.06), 0.05, 'Ember' if i % 2 else 'Fire', 0)
                chama(b, 0, 0.04, -0.12, 1.1, 'pv', 4)
                b.marca('tocha', '', 0, 0.12, 0.02, 0, 8)
        b.solido(-w / 2, 0, 0, w / 2, 1.7, 1.45)


def carnes(b, x, y, z, yaw=0, w=1.6, n=5, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        b.m.tube((-w / 2, 0, 0), (w / 2, 0, 0), 0.03, None, 5, 'MetalDark')
        for i in range(n):
            u = -w / 2 + w * (i + 0.5) / n
            tipo = rng.random()
            b.m.tube((u, 0, 0), (u, -0.15, 0), 0.008, None, 3, 'Rope', (False, False))
            if tipo < 0.4: b.m.blob((u, -0.36, 0), (0.1, 0.22, 0.09), 'RotFlesh', 0, 0.1, seed + i)
            elif tipo < 0.7:
                for q in range(3): b.m.blob((u, -0.2 - q * 0.11, 0), 0.05, 'Leather', 0)
            else:
                b.m.tube((u, -0.12, 0), (u, -0.34, 0), 0.02, None, 4, 'MetalDark')
                b.m.tube((u, -0.34, 0), (u, -0.36, 0.0), 0.13, None, 8, 'MetalDark')


def altar_lume(b, x, y, z, yaw=0, w=2.6, cor='CastleStoneLight', pano='CastleBanner', cristal=True, brilho='LumeCyan'):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-w / 2 - 0.5, 0, -0.9, w / 2 + 0.5, 0.2, 1.1, 'CastleStone', sem='b')
        b.solido(-w / 2 - 0.5, 0, -0.9, w / 2 + 0.5, 0.2, 1.1)
        b.k.tijolo(-w / 2 + 0.15, 0.2, -0.45, w / 2 - 0.15, 1.05, 0.45, cor, sem='b')
        b.k.tijolo(-w / 2, 1.05, -0.58, w / 2, 1.2, 0.58, cor)
        b.solido(-w / 2, 0.2, -0.55, w / 2, 1.2, 0.55)
        for u in (-w / 2 + 0.45, w / 2 - 0.45): b.d.tube((u, 0.22, 0.47), (u, 1.03, 0.47), 0.09, None, 7, 'CastleStone', (False, False))
        b.m.quad((-0.42, 1.212, -0.6), (-0.42, 1.212, 0.6), (0.42, 1.212, 0.6), (0.42, 1.212, -0.6), pano)
        b.m.quad((-0.42, 0.55, 0.6), (0.42, 0.55, 0.6), (0.42, 1.212, 0.595), (-0.42, 1.212, 0.595), pano)
        emblema_lume(b.m, 0, 0.86, 0.612, 0.2, 'AgedGold')
        for u in (-w * 0.34, w * 0.34): castical(b, u, 1.2, 0, 3)
        if cristal:
            b.d.tube((0, 1.2, 0), (0, 1.42, 0), 0.24, 0.16, 8, 'AgedGold')
            for i, (u, h, g) in enumerate(((0, 1.0, 0), (-0.12, 0.6, 18), (0.13, 0.7, -14), (0.03, 0.5, -5))):
                with b.frame(u, 1.36, 0.02 * i, 0, 0, g):
                    cristal_ponta(b.g, 0, 0, 0, 0.1, h, brilho if i % 2 == 0 else 'LumeWhite', i)
            luz(b, 0, 2.3, 0.3, brilho, 8, 1.8, 0.05, 0.8)


def banco_capela(b, x, y, z, yaw=0, w=2.6, cor='WoodDark', quebrado=False):
    with b.frame(x, y, z, yaw, 0, 7 if quebrado else 0):
        k = b.m
        k.tijolo(-w / 2, 0.42, -0.2, w / 2, 0.47, 0.22, 'PlankDark')
        k.tijolo(-w / 2, 0.55, -0.27, w / 2, 0.98, -0.21, 'PlankDark')
        for s in (-1, 1):
            p = [(-0.3, 0), (0.24, 0), (0.24, 0.5), (0.02, 0.66), (-0.16, 1.02), (-0.3, 1.02)]
            for sinal in (-1, 1):
                u = s * w / 2 + sinal * 0.035
                f = [(u, yy, zz) for zz, yy in p]
                k.pol(f[::-1] if sinal > 0 else f, cor)
            for (z0, y0), (z1, y1) in zip(p[1:], p[2:] + p[:1]): k.quad((s * w / 2 - 0.035, y0, z0), (s * w / 2 + 0.035, y0, z0), (s * w / 2 + 0.035, y1, z1), (s * w / 2 - 0.035, y1, z1), cor)
        b.casco([(sx * w / 2, yy, zz) for sx in (-1, 1) for yy, zz in ((0, 0.22), (0, -0.28), (0.46, 0.22), (0.98, -0.28), (0.98, -0.2))])


def sarcofago(b, x, y, z, yaw=0, efigie=True, aberto=False, cor='CastleStone', tampa_='CastleStoneLight', seed=1, brilho=None):
    with b.frame(x, y, z, yaw):
        k = b.k
        k.tijolo(-0.62, 0, -1.25, 0.62, 0.16, 1.25, 'CastleStoneDark', sem='b')
        k.tijolo(-0.5, 0.16, -1.12, 0.5, 0.85, 1.12, cor, sem='bc')
        for s in (-1, 1):
            for i in range(4):
                b.d.tijolo(s * 0.5 - (0.02 if s > 0 else 0.03), 0.28, -0.95 + i * 0.5, s * 0.5 + (0.03 if s > 0 else 0.02), 0.74, -0.6 + i * 0.5, 'CastleStoneDark', sem='bc')
        if aberto:
            k.quad((-0.42, 0.45, -1.0), (-0.42, 0.45, 1.0), (0.42, 0.45, 1.0), (0.42, 0.45, -1.0), 'Soot')
            for a, c in (((-0.5, -1.12), (-0.4, 1.12)), ((0.4, -1.12), (0.5, 1.12)), ((-0.4, -1.12), (0.4, -1.0)), ((-0.4, 1.0), (0.4, 1.12))): k.tijolo(a[0], 0.44, a[1], c[0], 0.86, c[1], cor, sem='b')
            if brilho: b.g.quad((-0.4, 0.5, -0.98), (-0.4, 0.5, 0.98), (0.4, 0.5, 0.98), (0.4, 0.5, -0.98), brilho)
        with b.frame(0.42 if aberto else 0, 0.85, 0.2 if aberto else 0, 13 if aberto else 0, 0, -16 if aberto else 0):
            k.tijolo(-0.6, 0, -1.22, 0.6, 0.12, 1.22, tampa_)
            if efigie:
                e = b.d
                e.box((0, 0.2, 0.35), (0.5, 0.2, 1.35), tampa_, bevel=0.07)
                e.box((0, 0.25, -0.35), (0.62, 0.26, 0.5), tampa_, bevel=0.09)
                e.blob((0, 0.27, -0.78), (0.17, 0.17, 0.2), tampa_, 1, smooth=True)
                e.box((0, 0.16, -0.82), (0.5, 0.1, 0.36), cor, bevel=0.04)
                lamina(b, 0, 0.36, -0.35, 0, 90, 0, 1.3, 0.05, cor, cor, cor, 'd')
                for s in (-1, 1): e.box((s * 0.1, 0.4, -0.18), (0.18, 0.09, 0.12), tampa_, (0, 0, s * 12), 0.03)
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
            if arma == 'espada': lamina(b, 0, 1.02, 0.3, 0, 180, 0, 1.0, 0.07, cor, cor, cor, camada, 0.2)
            elif arma == 'lanca': haste(b, -0.02, 0.0, 0.3, 0, 0, 0, 'lanca', 2.1, camada, cor)
            elif arma == 'lume':
                b.g.blob((0, 1.12, 0.32), 0.13, 'LumeCyan', 0)
        b.solido(-0.34 * s, topo, -0.28 * s, 0.34 * s, topo + 1.86 * s, 0.34 * s)


def tapete(b, x0, x1, z0, z1, y, cor='CastleBanner', borda='AgedGold', eixo='z', miolo=None, rasgos=0, seed=1, camada='m'):
    k = getattr(b, camada)
    q = lambda a, c, d, e, yy, cc: k.quad((a, yy, d), (a, yy, e), (c, yy, e), (c, yy, d), cc)
    q(x0, x1, z0, z1, y + 0.016, borda)
    m = min(0.16, (x1 - x0) * 0.1)
    q(x0 + m * 0.55, x1 - m * 0.55, z0 + m * 0.55, z1 - m * 0.55, y + 0.02, tom(cor))
    q(x0 + m, x1 - m, z0 + m, z1 - m, y + 0.024, cor)
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    n = max(1, round(((z1 - z0) if eixo == 'z' else (x1 - x0)) / 2.2))
    for i in range(n):
        u = (i + 0.5) / n
        px, pz = (cx, z0 + (z1 - z0) * u) if eixo == 'z' else (x0 + (x1 - x0) * u, cz)
        s = min(x1 - x0, z1 - z0) * 0.24
        k.quad((px - s * 0.6, y + 0.028, pz), (px, y + 0.028, pz + s), (px + s * 0.6, y + 0.028, pz), (px, y + 0.028, pz - s), miolo or borda)
        k.quad((px - s * 0.36, y + 0.032, pz), (px, y + 0.032, pz + s * 0.6), (px + s * 0.36, y + 0.032, pz), (px, y + 0.032, pz - s * 0.6), cor)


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
        k.tijolo(-w / 2, -h / 2, 0.0, w / 2, h / 2, 0.05, 'AgedGold', sem='t')
        f = lambda pts, zz, c: k.pol([(u, v, 0.05 + zz) for u, v in pts], c)
        a, c = w / 2 - 0.08, h / 2 - 0.08
        f([(-a, -c), (a, -c), (a, c), (-a, c)], 0.004, rng.choice(('CharLeatherDark', 'CastleRoofDark', 'OliveDark')))
        if tema == 'retrato':
            f([(-a * 0.75, -c), (a * 0.75, -c), (a * 0.55, -c * 0.2), (0.0, c * 0.05), (-a * 0.55, -c * 0.2)], 0.008, rng.choice(('CastleBannerDark', 'ClothNavy', 'DeepBlue')))
            f([(-a * 0.24, -c * 0.02), (a * 0.24, -c * 0.02), (a * 0.28, c * 0.36), (0, c * 0.56), (-a * 0.28, c * 0.36)], 0.012, 'OldBone' if rng.random() < 0.5 else 'PlasterPeach')
            f([(-a * 0.32, c * 0.4), (a * 0.32, c * 0.4), (a * 0.36, c * 0.66), (a * 0.16, c * 0.5), (0, c * 0.72), (-a * 0.16, c * 0.5), (-a * 0.36, c * 0.66)], 0.016, 'AgedGold')
        else:
            f([(-a, -c), (a, -c), (a, -c * 0.2), (a * 0.2, c * 0.1), (-a * 0.4, -c * 0.25), (-a, c * 0.05)], 0.008, 'AquaDeep')
            f([(-a * 0.14, -c * 0.4), (a * 0.14, -c * 0.4), (a * 0.18, c * 0.2), (0, c * 0.6), (-a * 0.18, c * 0.2)], 0.012, 'LumeCyan')


def espelho(b, x, y, z, yaw=0, w=0.8, h=1.7, pe=True):
    with b.frame(x, y, z, yaw):
        f = dict(tipo='ogiva', w=w, lo=0.12, hi=h, flecha=w * 0.7, c=0)
        b.m.pol([(u, v, 0.02) for u, v in reversed(caminho_vao(f, 4))], 'PlasterSky')
        aro_faixa(b.m, caminho_vao(f, 4), 0.0, 0.09, 0.05, 'AgedGold')
        if pe:
            for s in (-1, 1): b.m.tijolo(s * w * 0.45 - 0.04, 0, -0.3, s * w * 0.45 + 0.04, 0.12, 0.3, 'WoodDark', sem='b')
        b.solido(-w / 2, 0, -0.1, w / 2, h, 0.1)


def boneco_treino(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tijolo(-0.4, 0, -0.06, 0.4, 0.1, 0.06, 'WoodDark')
        k.tijolo(-0.06, 0, -0.4, 0.06, 0.1, 0.4, 'WoodDark')
        k.tube((0, 0, 0), (0, 1.75, 0), 0.05, None, 5, 'WoodLight')
        k.tube((-0.62, 1.38, 0), (0.62, 1.38, 0), 0.04, None, 5, 'WoodLight')
        k.tube((0, 0.85, 0), (0, 1.5, 0), 0.19, 0.22, 8, 'HayDark')
        for yy in (0.95, 1.2, 1.42): k.tube((0, yy - 0.02, 0), (0, yy + 0.02, 0), 0.225, None, 8, 'Rope')
        k.blob((0, 1.72, 0), 0.15, 'Canvas', 0)
        escudo(b, 0.5, 1.2, 0.08, 0, 0.42, camada='m')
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
    with b.frame(x, y, z, yaw, 0, 0, s):
        if fardo:
            b.m.box((0, 0.24, 0), (1.05, 0.48, 0.55), 'Hay', bevel=0.05)
            for u in (-0.28, 0.28): b.m.tijolo(u - 0.02, 0, -0.285, u + 0.02, 0.49, 0.285, 'Rope', sem='b')
            b.solido(-0.52, 0, -0.27, 0.52, 0.48, 0.27)
        else: b.m.blob((0, 0.0, 0), (1.0, 0.6, 0.9), 'Hay', 1, 0.12, seed, squash=0.0)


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
        for s in (-1, 1):
            with b.frame(s * 0.92, 0.62 if not (quebrada and s > 0) else 0.2, 0.1, 90, 0, 0 if not (quebrada and s > 0) else 70): roda(b, 0, 0, 0, 0.62)
        b.solido(-0.8, 0.3, -1.3, 0.8, 1.2, 1.3)


def roda(b, x, y, z, r=0.6, raios=8, cor='WoodDark', aro='MetalDark', camada='m'):
    k = getattr(b, camada)
    with b.frame(x, y, z):
        n = 14
        anel = lambda q, zz: [(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, zz) for i in range(n)]
        k.rings([anel(r * 0.86, -0.045), anel(r, -0.045), anel(r, 0.045), anel(r * 0.86, 0.045), anel(r * 0.86, -0.045)], lambda i, s: aro if i == 1 else cor, (False, False))
        k.tube((0, 0, -0.09), (0, 0, 0.09), r * 0.17, None, 8, cor)
        for i in range(raios):
            a = math.tau * i / raios
            k.tube((math.cos(a) * r * 0.1, math.sin(a) * r * 0.1, 0), (math.cos(a) * r * 0.88, math.sin(a) * r * 0.88, 0), 0.028, None, 4, cor, (False, False))


def barraca_mercado(b, x, y, z, yaw=0, w=2.8, d=1.8, pano=('CastleBanner', 'ClothWhite'), coisas='frutas', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        for sx in (-1, 1):
            k.tijolo(sx * w / 2 - 0.05, 0, d / 2 - 0.05, sx * w / 2 + 0.05, 2.15, d / 2 + 0.05, 'WoodDark', sem='b')
            k.tijolo(sx * w / 2 - 0.05, 0, -d / 2 - 0.05, sx * w / 2 + 0.05, 2.65, -d / 2 + 0.05, 'WoodDark', sem='b')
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
        k = b.m
        k.tube((0, 0, 0), (0, 0.5, 0), 0.27, 0.24, 8, 'BarkDark')
        k.box((0, 0.56, 0), (0.24, 0.12, 0.3), 'MetalDark', bevel=0.02)
        k.box((0, 0.66, 0), (0.12, 0.12, 0.22), 'MetalDark')
        k.box((0, 0.78, -0.02), (0.18, 0.14, 0.5), 'HollowSteelDark', bevel=0.02)
        k.tube((0, 0.79, 0.23), (0, 0.8, 0.48), 0.075, 0.012, 6, 'HollowSteelDark')
        b.casco([(sx * 0.24, yy, sz * 0.26) for sx in (-1, 1) for yy in (0, 0.84) for sz in (-1, 1)])


def forja(b, x, y, z, yaw=0, w=2.2, acesa=True, alto=3.2):
    with b.frame(x, y, z, yaw):
        rng = random.Random(8)
        b.k.tijolo(-w / 2, 0, 0, w / 2, 0.82, 1.15, 'CastleStoneDark', sem='bt')
        for p in ([(-w / 2, 0, 1.15), (w / 2, 0, 1.15), (w / 2, 0.82, 1.15), (-w / 2, 0.82, 1.15)], [(w / 2, 0, 1.15), (w / 2, 0, 0), (w / 2, 0.82, 0), (w / 2, 0.82, 1.15)], [(-w / 2, 0, 0), (-w / 2, 0, 1.15), (-w / 2, 0.82, 1.15), (-w / 2, 0.82, 0)]): reveste(b, p, estilo('escuro', relevo=0.5, fiada=0.28, pedra=(0.3, 0.7)), rng)
        b.d.tijolo(-w / 2 - 0.06, 0.82, 0, w / 2 + 0.06, 0.92, 1.21, 'CastleStone', sem='bt')
        b.d.quad((-w * 0.34, 0.93, 0.2), (-w * 0.34, 0.93, 0.95), (w * 0.34, 0.93, 0.95), (w * 0.34, 0.93, 0.2), 'Soot')
        if acesa:
            for i in range(16): b.g.blob((rng.uniform(-0.3, 0.3) * w, 0.95, rng.uniform(0.28, 0.85)), rng.uniform(0.05, 0.09), rng.choice(('Ember', 'Fire', 'DrillHot')), 0)
            for i in range(3): chama(b, -0.3 + i * 0.3, 0.92, 0.55, 1.3, 'pv', i)
            b.marca('fogo', '', 0, 0.94, 0.55, 0, 11)
        for q0, q1, h0, h1 in ((0.52, 0.2, 1.9, alto),):
            a = [(-w * q0, h0, 0.0), (w * q0, h0, 0.0), (w * q0, h0, 1.2), (-w * q0, h0, 1.2)]
            c = [(-w * q1, h1, 0.0), (w * q1, h1, 0.0), (w * q1, h1, 0.55), (-w * q1, h1, 0.55)]
            for i in (1, 2, 3): b.k.quad(a[(i + 1) % 4], a[i], c[i], c[(i + 1) % 4], 'CastleStone')
            for i in (1, 2, 3): b.k.quad(a[i], a[(i + 1) % 4], c[(i + 1) % 4], c[i], 'Soot')
        b.solido(-w / 2, 0, 0, w / 2, 0.92, 1.18)


def grade_cela(b, a, c, y, h=2.8, porta=None, cor='MetalDark', aberta=0, solido=True):
    L = math.dist(a, c)
    with b.frame(a[0], y, a[1], vento(a, c)):
        n = max(2, round(L / 0.19))
        for i in range(n + 1):
            u = L * i / n
            if porta and abs(u - porta) < 0.6: continue
            b.d.tijolo(u - 0.022, 0, -0.022, u + 0.022, h, 0.022, cor, sem='bc')
        for yy in (0.12, h * 0.5, h - 0.1):
            for u0, u1 in (((0, porta - 0.62), (porta + 0.62, L)) if porta and yy < h - 0.2 else ((0, L),)): b.d.tijolo(u0, yy - 0.035, -0.035, u1, yy + 0.035, 0.035, cor)
        if solido:
            for u0, u1 in (((0, porta - 0.62), (porta + 0.62, L)) if porta else ((0, L),)): b.solido(u0, 0, -0.05, u1, h, 0.05)
        if porta:
            with b.frame(porta - 0.6, 0, 0, aberta):
                for i in range(7): b.d.tijolo(0.02 + i * 0.19 - 0.02, 0.05, -0.02, 0.02 + i * 0.19 + 0.02, h - 0.16, 0.02, cor, sem='bc')
                for yy in (0.08, 1.05, h - 0.2): b.d.tijolo(0, yy - 0.035, -0.032, 1.18, yy + 0.035, 0.032, cor)
                b.d.tijolo(1.0, 0.95, -0.06, 1.18, 1.18, 0.06, 'HollowSteelDark')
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
    with b.frame(x, y, z, yaw):
        b.m.blob((0, 0, 0), (0.6, 0.14, 1.05), 'HayDark', 1, 0.14, seed, squash=0.0)
        b.m.box((0.02, 0.12, 0.25), (0.85, 0.06, 1.1), manta, (6, 0, 3), 0.03)


def refletor(b, x, y, z, yaw=0, h=2.0, aceso=True, cor='Frost', alcance=13.0, forca=2.6, duplo=True, inclina=16):
    with b.frame(x, y, z, yaw):
        k = b.m
        for i in range(3):
            a = math.tau * i / 3 + 0.5
            k.tube((math.cos(a) * 0.5, 0, math.sin(a) * 0.5), (0, h * 0.55, 0), 0.02, None, 4, 'MetalDark')
        k.tube((0, h * 0.5, 0), (0, h, 0), 0.025, None, 5, 'SteelGrayLight')
        for u in ((-0.26, 0.26) if duplo else (0,)):
            with b.frame(u, h + 0.08, 0.05, 0, inclina):
                k.box((0, 0, 0), (0.42, 0.3, 0.13), 'JumpOrange', bevel=0.03)
                for i in range(4): k.tijolo(-0.17 + i * 0.1, -0.12, -0.1, -0.13 + i * 0.1, 0.12, -0.06, 'MetalDark')
                (b.g if aceso else k).tijolo(-0.17, -0.11, 0.066, 0.17, 0.11, 0.075, cor if aceso else 'VisorGlass', sem='t')
        if duplo: k.tijolo(-0.4, h - 0.02, -0.02, 0.4, h + 0.02, 0.02, 'MetalDark')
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
        k.box((0, h / 2, 0), (w, h, d), cor, bevel=0.035)
        for u in (-w * 0.32, w * 0.32): k.tijolo(u - 0.03, 0.02, d / 2 - 0.005, u + 0.03, h - 0.02, d / 2 + 0.02, 'MetalDark', sem='tb')
        k.tijolo(-w / 2 + 0.03, h * 0.62, -d / 2 - 0.006, w / 2 - 0.03, h * 0.66, d / 2 + 0.006, 'MetalDark', sem='bc')
        k.tijolo(-w * 0.2, h * 0.24, d / 2, w * 0.2, h * 0.5, d / 2 + 0.012, 'LabWhite', sem='t')
        k.tube((-0.13, h + 0.03, 0), (0.13, h + 0.03, 0), 0.02, None, 5, 'Rubber')
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def mesa_campo(b, x, y, z, yaw=0, w=1.8, d=0.75, h=0.76, itens=('papeis', 'amostras', 'lampada'), seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tijolo(-w / 2, h - 0.035, -d / 2, w / 2, h, d / 2, 'SteelGrayLight')
        for s in (-1, 1):
            k.tube((s * w * 0.46, 0, -d * 0.45), (s * w * 0.2, h - 0.04, d * 0.4), 0.018, None, 4, 'MetalDark', (False, False))
            k.tube((s * w * 0.46, 0, d * 0.45), (s * w * 0.2, h - 0.04, -d * 0.4), 0.018, None, 4, 'MetalDark', (False, False))
        n = len(itens)
        for i, item in enumerate(itens):
            u = -w / 2 + w * (i + 0.5) / n
            if item == 'papeis': folhas_soltas(b, u, h, 0, 0.18, 6, seed + i)
            elif item == 'amostras':
                for q in range(4):
                    k.tube((u - 0.18 + q * 0.12, h, -0.08), (u - 0.18 + q * 0.12, h + 0.015, -0.08), 0.045, None, 7, 'MetalDark')
                    cristal_ponta(b.mg, u - 0.18 + q * 0.12, h + 0.015, -0.08, 0.025, rng.uniform(0.09, 0.17), rng.choice(('LumeCyan', 'GeodePink', 'LumeViolet')), q)
            elif item == 'lampada':
                k.tube((u, h, -0.15), (u, h + 0.02, -0.15), 0.07, None, 7, 'MetalDark')
                k.path([(u, h, -0.15), (u - 0.03, h + 0.28, -0.2), (u, h + 0.42, -0.02)], 0.012, 4, 'MetalDark', smooth=False)
                b.mg.tube((u, h + 0.4, 0.0), (u, h + 0.36, 0.04), 0.03, 0.075, 7, 'Frost')
            elif item == 'radio':
                k.box((u, h + 0.13, 0), (0.42, 0.26, 0.2), 'ClothOlive', bevel=0.02)
                for q in range(3): k.tube((u - 0.12 + q * 0.12, h + 0.08, 0.1), (u - 0.12 + q * 0.12, h + 0.08, 0.125), 0.022, None, 6, 'MetalLight')
                b.mg.tijolo(u - 0.15, h + 0.15, 0.1, u + 0.05, h + 0.21, 0.106, 'Hazard', sem='t')
                k.tube((u + 0.18, h + 0.24, -0.05), (u + 0.24, h + 0.75, -0.08), 0.006, None, 3, 'MetalLight', (False, False))
            elif item == 'livros': pilha_livros(b, u, h, 0, 4, seed + i, True)
            elif item == 'cafe':
                k.tube((u, h, 0.1), (u, h + 0.1, 0.1), 0.04, None, 7, 'ClothWhite')
                k.tube((u + 0.13, h, -0.05), (u + 0.13, h + 0.27, -0.05), 0.05, 0.045, 7, 'HullRed')
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def quadro_notas(b, x, y, z, yaw=0, w=1.8, h=1.2, pe=True, seed=1, tema='castelo'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, topo = b.m, 1.0 if pe else 0.0
        if pe:
            for s in (-1, 1):
                k.tube((s * w * 0.42, 0, 0.35), (s * w * 0.42, 2.2, 0), 0.025, None, 4, 'MetalDark')
                k.tube((s * w * 0.42, 0, -0.4), (s * w * 0.42, 2.1, -0.02), 0.025, None, 4, 'MetalDark')
        k.tijolo(-w / 2, topo, 0.02, w / 2, topo + h, 0.06, 'MetalLight')
        k.tijolo(-w / 2 + 0.04, topo + 0.04, 0.058, w / 2 - 0.04, topo + h - 0.04, 0.066, 'LabWhite', sem='t')
        f = lambda pts, c: k.pol([(u, topo + v, 0.07) for u, v in pts], c)
        if tema == 'castelo':
            for u, l, a in ((-0.5, 0.14, 0.5), (-0.24, 0.1, 0.72), (0.02, 0.16, 0.58)): f([(u - l, 0.2), (u + l, 0.2), (u + l, a), (u, a + 0.16), (u - l, a)], 'PlasterSky')
            for i in range(3): k.tijolo(-0.7, topo + 0.24 + i * 0.16, 0.069, 0.2, topo + 0.25 + i * 0.16, 0.072, 'HullRed', sem='t')
        for i in range(6):
            u, v = rng.uniform(0.3, 0.75) * w / 1.8, rng.uniform(0.2, h - 0.25)
            with b.frame(u, topo + v, 0.07 + i * 0.002, 0, 0, rng.uniform(-9, 9)): k.quad((-0.09, -0.12, 0), (0.09, -0.12, 0), (0.09, 0.12, 0), (-0.09, 0.12, 0), rng.choice(('Paper', 'KhakiLight', 'PlasterSky')))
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
