from ZONAS_comum import *


def neve(k, itens, seed=1):
    for i, (x, z, r, h) in enumerate(itens): drift(k, x, z, r, h, seed + i, 'Snow' if i % 3 else 'SnowMid')


def pinheiro(k, x, z, h, seed=1):
    rng = random.Random(seed)
    with k.stand(x, z, rng.random() * 360, 0.15, rng.uniform(-4, 4)):
        k.tube((0, 0, 0), (0, h, 0), 0.05 * h * 0.62, 0.02, 7, 'AshBark', smooth=False)
        for i in range(int(h * 2.2)):
            y = h * 0.2 + i * h * 0.78 / (h * 2.2)
            a = i * 2.4 + rng.random() * 0.6
            L = (1 - y / h) * h * 0.24 * rng.uniform(0.6, 1.1) + 0.2
            k.path([(0, y, 0), (math.cos(a) * L * 0.6, y - L * 0.1, math.sin(a) * L * 0.6), (math.cos(a) * L, y - L * 0.34, math.sin(a) * L)], [0.035, 0.024, 0.006], 4, 'AshBark', smooth=False)
        k.solid(k.m, [(math.cos(math.tau * s / 6) * 0.2, y, math.sin(math.tau * s / 6) * 0.2) for s in range(6) for y in (0, 3.0)])


def predio():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;bloco'), Kit('vidro;bloco'), Kit('brilho;bloco'), Kit('malha;marco')
    x0, x1, z0, z1, h = -10.0, 10.0, -13.0, -3.0, 2.8
    nivel = lambda n: 0.35 + n * (h + 0.22)
    laje(m, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, 0.35, 0.65, 'FloorTile', lado='ConcreteDark')
    ex0, ex1, ez = -1.55, 1.55, -8.4
    quebra = lambda t: 9 if t < 0.72 else 2.8 - 2.6 * step(0.72, 0.86, t)
    papel = ('PlasterMint', 'PlasterPeach', 'PlasterSky', 'PlasterPink')
    for n in range(4):
        y = nivel(n)
        ultimo = n == 3
        jan = [(2.4, 1.6, 0.85, 2.1, 'janela' if n != 1 else 'tabua'), (6.2, 1.6, 0.85, 2.1, 'janela'), (13.8, 1.6, 0.85, 2.1, 'janela' if n else 'tabua'), (17.6, 1.6, 0.85, 2.1, 'janela')]
        meio = [(10.0, 1.6, 0, 2.3, 'vao')] if n == 0 else [(10.0, 1.2, 0.85, 2.1, 'janela')]
        casa(m, v, x0, x1, z0, z1, h, y, 0.26, frente=jan + meio, tras=[(c, 1.6, 0.85, 2.1, 'janela' if (n + i) % 3 else 'tabua') for i, c in enumerate((2.4, 6.2, 13.8, 17.6))], esq=[(3.4, 1.3, 0.85, 2.1, 'janela')], dir_=[(6.6, 1.3, 0.85, 2.1, 'janela')], fora='Concrete' if n % 2 else 'PlasterCream', dentro=papel[n], barra=('LabTeal' if n == 0 else 'ConcreteDark', 0.42 if n else 0.9, papel[n]), moldura='EyeWhite', ruinas={'frente': quebra, 'dir': lambda t: 0.5 + 2.4 * step(0.3, 0.7, t)} if ultimo else {})
        if n: laje(m, x0 - 0.13, x1 + 0.13, z0 - 0.13, z1 + 0.13, y, 0.22, 'PlankDark', [(ex0 + 0.1, ex1 - 0.1, z0 + 0.13, ez)], teto='PlasterWhite', lado='ConcreteDark')
        for s, x in ((-1, ex0), (1, ex1)):
            parede(k, (x, z0), (x, z1), h, 0.16, [(7.2, 1.1, 0, 2.1, 'porta' if (n, s) != (2, 1) else 'vao')], y, 'PlasterWhite' if s > 0 else papel[n], papel[n] if s > 0 else 'PlasterWhite', barra=('PaintGreen', 1.1, papel[n]) if s < 0 else (papel[n], 1.1, 'PaintGreen'), pontas=(-0.13, -0.13))
            parede(k, (min(x, s * 9.9), -8.0), (max(x, s * 9.9), -8.0), h, 0.14, [(6.6 if s < 0 else 1.8, 1.05, 0, 2.1, 'vao')], y, papel[n], papel[(n + 1) % 4], pontas=(-0.1, -0.1), ruina=(lambda t: 2.0) if ultimo and s > 0 else None)
    topo = nivel(4)
    laje(m, x0 - 0.2, 4.4, z0 - 0.2, z1 + 0.2, topo, 0.24, 'ConcreteDark', [(ex0 + 0.1, ex1 - 0.1, z0 + 0.13, ez)], teto='PlasterWhite', lado='Concrete')
    laje(m, 4.4, 8.0, z0 - 0.2, -7.4, topo, 0.24, 'ConcreteDark', teto='PlasterWhite', lado='Concrete')
    for n in range(4):
        escada_u(k, 0, ez - 0.02, 180, nivel(n), nivel(n + 1), 1.24, 'ConcreteDark', 'Concrete', 'ClothNavy', vao=0.1)
    grade(k, (0.1, ez), (1.4, ez), topo, 1.0, 'ClothNavy')
    parede(m, (ex0 + 0.05, z0), (ex0 + 0.05, ez), 2.4, 0.2, (), topo, 'Concrete', 'Concrete', pontas=(-0.1, 0))
    parede(m, (ex1 - 0.05, ez), (ex1 - 0.05, z0), 2.4, 0.2, (), topo, 'Concrete', 'Concrete', pontas=(0, -0.1))
    parede(m, (ex1 + 0.05, z0), (ex0 - 0.05, z0), 2.4, 0.2, (), topo, 'Concrete', 'Concrete')
    laje(m, ex0 - 0.3, ex1 + 0.3, z0 - 0.3, ez + 0.3, topo + 2.6, 0.2, 'ConcreteDark')
    parapeito(m, x0 - 0.1, 4.3, z0 - 0.1, z1 + 0.1, topo, 0.7, 'Concrete', 0.2, vaos=('dir', 'tras'))
    parede(m, (8.0, z0 - 0.1), (x0 - 0.1, z0 - 0.1), 0.7, 0.2, (), topo, 'Concrete', 'Concrete')
    letreiro(m, 'BLOCO 5', -5.6, nivel(2) - 0.46, z1 + 0.16, 0, 0.6, 'HullRed')
    for i, (x, z, a) in enumerate(((-7.4, -5.0, 30), (-4.0, -11.0, 200))):
        with m.frame(x, topo, z, a):
            m.tube((0, 0, 0), (0, 3.4, 0), 0.04, None, 6, 'MetalDark', solid=True)
            for q in range(5): m.tube((-0.7 + 0.08 * q, 2.0 + q * 0.3, 0), (0.7 - 0.08 * q, 2.0 + q * 0.3, 0), 0.018, None, 4, 'MetalLight')
            m.tube((0, 2.0, 0), (0, 3.3, 0), 0.025, None, 4, 'MetalLight')
    for n in range(4):
        y = nivel(n)
        with k.frame(0, y, 0):
            if n == 0:
                for i in range(6): k.box((-1.42 + 0.0, 1.35 + 0.34 * (i % 2), -4.4 - 0.36 * (i // 2)), (0.1, 0.3, 0.32), 'ClothNavy', bevel=0.01)
                papeis(k, 0, -5.0, 1.2, 12, 0, 3)
                skeleton(k, 0.7, -6.2, 160, 'deitado', 'ClothOlive', 0, 2)
            sofa(k, -5.6, -3.65, 180, 0, ('ClothRed', 'ClothGreen', 'ClothBlue', 'ClothBrown')[n], 2.0)
            armario(k, -9.5, -5.6, 90, 0, 1.8, 2.0, 0.5, aberto=n == 2)
            table(k, -5.2, 0, -5.6, 0, 1.4, 0.8, color='WoodDark', loot=0.2)
            sala(k, -5.8, -5.5, 7.4, 4.0, 0, 3, 'Living')
            cama(k, -8.6, -11.8, 0, 0, ('ClothBlue', 'ClothRed', 'ClothGreen', 'ClothYellow')[n])
            cama(k, -5.8, -11.8, 0, 0, ('ClothPink', 'ClothBlue', 'ClothRed', 'ClothGreen')[n])
            armario(k, -2.6, -12.5, 0, 0, 1.2, 2.0, 0.5, 'WoodLight', 'WoodDark')
            sala(k, -5.8, -10.6, 7.2, 3.8, 0, 3, 'Bedroom')
            if n < 3:
                pia(k, 5.0, -3.5, 180, 0, 2.2, 'PlasterSky' if n != 2 else 'PlasterMint', 'Marble')
                fogao(k, 3.4, -3.5, 180, 0)
                geladeira(k, 2.1, -3.6, 180, 0, 'EyeWhite')
                table(k, 6.4, 0, -6.2, 0, 1.4, 0.9, color='WoodLight', loot=0.0)
                for q, (cx, ca, cf) in enumerate(((5.2, 90, False), (7.7, 262, False), (6.4, 30, True))): chair(k, cx, 0, -6.2 if q < 2 else -7.3, ca, 'WoodDark', cf)
                sala(k, 5.8, -5.5, 7.4, 4.0, 0, 3, 'Kitchen')
                cama(k, 8.8, -11.6, 0, 0, ('ClothGreen', 'ClothYellow', 'ClothRed')[n])
                armario(k, 5.4, -12.5, 0, 0, 1.6, 2.0, 0.5)
                sala(k, 5.8, -10.6, 7.2, 3.8, 0, 3, 'Bedroom')
            if n == 1:
                skeleton(k, -5.6, -3.95, 180, 'sentado', 'ClothRed', 0.42, 8)
                skeleton(k, -4.9, -4.0, 190, 'sentado', 'PlasterMint', 0.42, 9)
            if n == 2: skeleton(k, 8.8, -11.6, 0, 'deitado', 'ClothWhite', 0.5, 12)
        if n in (0, 2): luz(k, g, -5.6, y + h - 0.02, -5.6, 'Flash', 7, 1.3, 0.75 if n else 0.3, 6)
        if n in (1, 3): luz(k, g, 0, y + h - 0.02, -5.6, 'Flash' if n == 1 else 'ToxicLight', 6, 1.3, 0.6, 5)
    caixa(k, -9.0, -9.0, 90, nivel(1))
    caixa(k, 9.0, -4.0, 210, nivel(2))
    caixa(k, 3.0, -9.2, 180, nivel(3))
    caixa(k, -8.8, -11.6, 60, topo)
    cama(k, -6.4, -8.6, 80, topo, 'LifeVest')
    for i in range(3): barrel(k, -2.6 + 0.0 * i, -4.0 - i * 0.7, i * 40, 'Rust', y=topo)
    sala(k, -6, -7.4, 5, 7, topo, 4, 'Camp')
    rubble(k, 7.4, -5.0, 2.2, 18, ('Concrete', 'ConcreteDark', 'PlasterSky', 'Brick'), 4, nivel(3), 0.55, True, True)
    rubble(k, 11.8, -1.4, 2.6, 18, ('Concrete', 'ConcreteDark', 'PlasterCream', 'Brick'), 5, None, 0.8, True, True)
    laje(m, -1.6, 1.6, z1 + 0.3, z1 + 2.4, 0.22, 0.42, 'Concrete', lado='ConcreteDark')
    laje(m, -1.8, 1.8, z1 + 0.13, z1 + 2.2, nivel(1) - 0.05, 0.16, 'ConcreteDark')
    for s in (-1, 1): m.box((s * 1.6, 1.6, z1 + 2.0), (0.14, 2.76, 0.14), 'ClothNavy', solid=True)
    for i, (x, w, c) in enumerate(((-9.0, 3.6, 'Concrete'), (10.2, 3.6, 'PlasterMint'))):
        with k.stand(x if i == 0 else 15.6, 5.6 if i == 0 else -7.6, 90 if i == 0 else 268, 0.0, r=1.6): garagem(k, v, w)
    with k.stand(-15.0, -10.6, 14, 0.0):
        for s in (-1, 1):
            for q in (-1, 1): k.tube((s * 1.9, 0, q * 0.95), (s * 1.9, 2.4, 0), 0.05, None, 6, 'ClothNavy')
            k.solid(k.m, [(s * 1.9 + a * 0.06, yy, b * w) for a in (-1, 1) for yy, w in ((0, 0.95), (2.4, 0.05)) for b in (-1, 1)])
        k.tube((-1.95, 2.4, 0), (1.95, 2.4, 0), 0.05, None, 6, 'ClothNavy')
        for u, a in ((-0.9, 10), (0.6, -6)):
            r = math.radians(a)
            for q in (-0.2, 0.2): k.tube((u + q, 2.38, 0), (u + q, 2.4 - math.cos(r) * 1.85, math.sin(r) * 1.85), 0.012, None, 4, 'MetalDark')
            k.box((u, 2.4 - math.cos(r) * 1.85, math.sin(r) * 1.85), (0.48, 0.05, 0.24), 'WoodLight', (0, -a, 0), 0.01)
    carcaca(k, 4.8, 5.4, 78, 'carro', 'ClothRed', seed=3, falta=((0, 1),))
    carcaca(k, 5.4, 9.2, 262, 'carro', 'PlasterMint', seed=9, batida=0.4)
    carcaca(k, -3.8, 13.6, 24, 'picape', 'ClothNavy', seed=11, falta=((1, -1),))
    v2 = Kit('vidro;onibus')
    onibus(k, v2, 14.6, 6.8, 164, 'LabTeal', 'EyeWhite', seed=13)
    poste(k, g, -5.0, 4.0, 90, aceso=True)
    poste(k, g, 9.4, 13.2, 250, lean=8)
    for i, (x, z, c) in enumerate(((1.4, 2.4, 'ClothRed'), (2.2, 3.4, 'ClothNavy'), (-1.8, 5.2, 'Leather'), (3.0, 12.4, 'ClothGreen'), (0.4, 9.6, 'ClothGray'))): suitcase(k, x, z, i * 65, c, i % 2 == 0, i == 1)
    for x, z, a, c, s in ((-0.6, 7.6, 30, 'ClothKhaki', 1), (7.8, 1.8, 140, 'HazmatSuit', 2), (-10.6, 12.0, 220, 'ClothBlue', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    neve(k, [(-12.4, -2.0, 1.8, 0.5), (9.6, 16.6, 2.2, 0.5), (18.6, -0.6, 2.0, 0.6), (-16.8, 9.0, 2.4, 0.6), (5.6, -16.6, 2.6, 0.6), (-6.0, -16.4, 2.4, 0.5)], 3)
    for i, (x, z, hh) in enumerate(((-18.6, -3.6, 8), (-14.6, 14.6, 7), (18.6, -14.4, 8.6), (17.6, 14.6, 7.4), (-17.6, -15.6, 7.8))): pinheiro(k, x, z, hh, i)
    for x, z in ((0, 11), (-11, 1.6), (9, -0.4), (-14, -5), (13, -14), (10, 8)): toca(k, x, z)
    toca(k, -5.6, -7.0, nivel(1))
    toca(k, 5.6, -7.0, nivel(2))
    toca(k, -4.6, -9.6, nivel(3))
    spot('marca', 0, 0, -8, 0, (20, 0, 10), 'Concrete')
    spot('marca', 14.6, 0, 6.8, 164, (2.6, 0, 8.8), 'LabTeal')
    assa(k, v, g, m, v2)
    fecha('tundra_d_predio', 'Bloco 5', 1)
    return [('geral', (24, 17, 27), (0, 4.5, -3), 22), ('frente', (2, 2.0, 20), (0, 5, -4), 18), ('sala', (-2.0, 5.0, -7.4), (-8, 4.2, -3.6), 15, (-5.6, 5.8, -5.6)), ('escada', (0.6, 5.0, -3.8), (-0.4, 4.4, -13), 16, (0, 5.8, -5)), ('topo', (3.4, 14.6, -4.0), (-8, 12.8, -11), 18), ('cozinha', (2.0, 2.0, -7.6), (6.5, 1.2, -3.4), 15, (5.4, 2.8, -6))]


def garagem(k, v, w=3.6, cor='Rust', d=6.0):
    laje(k, -w / 2 - 0.1, w / 2 + 0.1, -d / 2 - 0.1, d / 2 + 0.1, 0.08, 0.3, 'Concrete')
    casa(k, v, -w / 2, w / 2, -d / 2, d / 2, 2.5, 0.08, 0.16, frente=[(w / 2, w - 0.6, 0, 2.2, 'vao')], fora=cor, dentro='MetalPlateDark')
    laje(k, -w / 2 - 0.2, w / 2 + 0.2, -d / 2 - 0.2, d / 2 + 0.3, 2.72, 0.14, 'MetalPlateDark')
    with k.frame(0, 2.28, d / 2 + 0.06, 0, -62): k.box((0, -0.0, 0.5), (w - 0.66, 0.05, 1.1), cor, bevel=0.01)
    shelf(k, -w / 2 + 0.38, 0.08, -0.9, 90, 2.0, 1.9, 'PlankDark', seed=int(w * 10))
    table(k, 0.4, 0.08, -d / 2 + 0.55, 0, 1.8, 0.7, color='PlankDark', loot=0.3)
    spot_at(k, 'sala', (0, 0.08, 0), 0, (w - 0.6, 3, d - 0.8), 'Garage')


def vagao(k, v, g, x, z, yaw, cor='ClothGreen', faixa='BlossomYellow', carga=False, seed=1, comp=11.0, porta=0.0, luzes=True):
    rng = random.Random(seed)
    with k.frame(x, 0.0, z, yaw):
        W, P, L = 1.45, 1.15, comp / 2
        bloco(k, (-W, P - 0.22, -L), (W, P, L), 'MetalDark', topo='PlankDark' if carga else 'FloorTile')
        for zz in (-L + 1.6, L - 1.6):
            k.box((0, 0.6, zz), (2.0, 0.4, 2.2), 'MetalDark', bevel=0.04)
            for q in (-0.75, 0.75):
                for s in (-1, 1): k.tube((s * 0.68, 0.5, zz + q), (s * 0.8, 0.5, zz + q), 0.44, None, 14, 'MetalPlateDark')
                k.tube((-0.7, 0.5, zz + q), (0.7, 0.5, zz + q), 0.07, None, 6, 'MetalDark')
        k.solid(k.m, [(sx * 1.0, yy, zz) for sx in (-1, 1) for yy in (0, P) for zz in (-L, L)])
        for s in (-1, 1): k.tube((0, 0.85, s * L), (0, 0.85, s * (L + 0.5)), 0.12, None, 8, 'MetalDark')
        h = 2.5
        if carga: jan = {1: [(L + porta, 2.4, 0, 2.2, 'vao')], -1: []}
        else: jan = {s: [(1.0, 1.0, 0, 2.1, 'vao')] * (s > 0) + [(2.3 + i * 1.5, 1.05, 0.85, 1.75, 'janela') for i in range(int((comp - 3.4) / 1.5))] + ([(comp - 1.0, 1.0, 0, 2.1, 'vao')] if s > 0 else []) for s in (-1, 1)}
        parede(k, (W, L), (W, -L), h, 0.1, jan[1], P, cor, 'PlasterCream' if not carga else 'PlankDark', v=v, moldura='MetalPlateDark', barra=(faixa, 0.5, cor) if not carga else None, pontas=(0, 0))
        parede(k, (-W, -L), (-W, L), h, 0.1, jan[-1], P, cor, 'PlasterCream' if not carga else 'PlankDark', v=v, moldura='MetalPlateDark', barra=(faixa, 0.5, cor) if not carga else None, pontas=(0, 0))
        for s in (-1, 1): parede(k, (s * W - s * 0.05, s * (L - 0.05)) if s > 0 else (W - 0.05, -L + 0.05), (-W + 0.05, s * (L - 0.05)), h, 0.1, [(W - 0.05, 0.9, 0, 2.1, 'vao')] if not carga else (), P, cor, 'PlasterCream' if not carga else 'PlankDark') if s < 0 else parede(k, (-W + 0.05, L - 0.05), (W - 0.05, L - 0.05), h, 0.1, [(W - 0.05, 0.9, 0, 2.1, 'vao')] if not carga else (), P, cor, 'PlasterCream' if not carga else 'PlankDark')
        n = 9
        arco = lambda zz, r: [(math.cos(math.pi * i / (n - 1)) * (W + 0.1) * (1 if r else 0.93), P + h + math.sin(math.pi * i / (n - 1)) * 0.5 * (1 if r else 0.8), zz) for i in range(n)]
        a, b = arco(-L - 0.1, True), arco(L + 0.1, True)
        k.rings([[(p_[0], p_[1], p_[2]) for p_ in a] + [(-W - 0.1, P + h - 0.06, -L - 0.1), (W + 0.1, P + h - 0.06, -L - 0.1)], [(p_[0], p_[1], p_[2]) for p_ in b] + [(-W - 0.1, P + h - 0.06, L + 0.1), (W + 0.1, P + h - 0.06, L + 0.1)]], lambda i, s: 'MetalPlateDark' if s < n else 'PlasterWhite')
        k.solid(k.m, [(sx * (W + 0.1), yy, zz) for sx in (-1, 1) for yy in (P + h - 0.05, P + h + 0.3) for zz in (-L, L)])
        if carga:
            for i in range(int(comp / 0.9)):
                u = -L + 0.45 + i * 0.9
                for s in (-1, 1):
                    if s > 0 and abs(-u - porta) < 1.4: continue
                    k.box((s * (W + 0.07), P + 1.25, u), (0.06, 2.4, 0.09), 'MetalPlateDark')
        else:
            for i in range(int((comp - 4.0) / 1.5)):
                u = -L + 2.6 + i * 1.5
                for s in (-1, 1):
                    if rng.random() < 0.15: continue
                    with k.frame(s * 0.92, P, u, 0 if i % 2 else 180):
                        k.box((0, 0.42, 0), (0.92, 0.12, 0.46), 'ClothRed', bevel=0.03)
                        k.box((0, 0.2, 0), (0.86, 0.38, 0.3), 'MetalDark')
                        k.box((0, 0.84, -0.22), (0.92, 0.76, 0.1), 'ClothRed', (0, -7, 0), 0.03)
                        k.solid(k.m, [(sx * 0.46, yy, zz) for sx in (-1, 1) for yy in (0, 0.48) for zz in (-0.26, 0.24)])
            if luzes: luz(k, g, 0, P + h - 0.03, 0, 'Flash', 7, 1.4, 0.72, 6)
        spot_at(k, 'sala', (0, P, 0), 0, (1.6 if not carga else 2.4, 4, comp - 2.0), 'Garage' if carga else '')
    return P


def estacao():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;estacao'), Kit('vidro;estacao'), Kit('brilho;estacao'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -11.0, 5.0, -2.6, 4.6, 0.95, 3.6
    laje(m, -20.0, 14.0, -6.06, z1 + 0.4, y, 1.2, 'FloorTile', lado='Concrete')
    k.box((-3.0, y + 0.012, -5.2), (34.0, 0.024, 0.24), 'BlossomYellow')
    laje(m, -8.0, 2.0, z1 + 0.4, z1 + 2.0, y, 1.2, 'FloorTile', lado='Concrete')
    for i in range(4): bloco(m, (-6.0, -0.2, z1 + 2.0 + i * 0.32), (0.0, y - (i + 1) * 0.19, z1 + 2.0 + (i + 1) * 0.32), 'Concrete')
    m.solid(Matrix(), [(x, yy, zz) for x in (-6, 0) for yy, zz in ((y, z1 + 1.9), (-0.02, z1 + 3.6), (-0.4, z1 + 1.9))])
    casa(m, v, x0, x1, z0, z1, h, y, 0.3, frente=[(3.0, 1.8, 0.9, 2.7, 'janela'), (8.0, 2.4, 0, 2.7, 'vao'), (13.0, 1.8, 0.9, 2.7, 'janela')], tras=[(3.4, 1.4, 0, 2.5, 'vao'), (8.0, 2.4, 0.9, 2.7, 'janela'), (12.6, 1.4, 0, 2.5, 'vao')], esq=[(3.6, 1.4, 0.9, 2.5, 'janela')], dir_=[(3.6, 1.4, 0.9, 2.5, 'tabua')], fora='PlasterOchre', dentro='PlasterCream', barra=('LabTeal', 1.0, 'Brick'), moldura='EyeWhite')
    telhado(m, x0, x1, z0, z1, y + h, 2.4, 'RoofSlate', 0.7, 'x', 'PlasterOchre', falhas=((1, 9, 12, 0.3, 0.8),))
    base, topo = y + h + 2.4, y + h + 3.8
    for s in (-1, 1): m.rings([[(xx, yy, 1.0 + s * zz) for yy, zz in ((base - 0.68, 1.1), (base + 0.05, 0.0), (topo, 0.0), (topo, 1.1))] for xx in (-4.1, -1.9)], 'PlasterOchre')
    m.solid(Matrix(), [(xx, yy, 1.0 + zz) for xx in (-4.1, -1.9) for yy in (base - 0.6, topo) for zz in (-1.1, 1.1)])
    m.rings([[(-3.0 + sx * r, yy, 1.0 + sz * r) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for yy, r in ((y + h + 3.8, 1.5), (y + h + 5.4, 0.08))], 'RoofSlate')
    for s in (-1, 1):
        with m.frame(-3.0, y + h + 3.1, 1.0 + s * 1.11, 0 if s > 0 else 180):
            m.tube((0, 0, -0.02), (0, 0, 0.05), 0.72, None, 20, 'EyeWhite')
            for i in range(12): m.box((math.sin(i * math.pi / 6) * 0.58, math.cos(i * math.pi / 6) * 0.58, 0.06), (0.05, 0.12, 0.02), 'Black', (0, 0, -i * 30))
            m.box((0.12, 0.13, 0.07), (0.06, 0.42, 0.02), 'Black', (0, 0, -42))
            m.box((-0.05, 0.24, 0.075), (0.045, 0.56, 0.02), 'Black', (0, 0, 10))
    letreiro(m, 'SOLSTÍCIO', -3.0, y + 2.8, z1 + 0.2, 0, 0.24, 'EyeWhite', 'ClothNavy')
    parede(k, (-1.0 + 1.6, z0), (0.6, z1), h, 0.16, [(3.6, 1.1, 0, 2.2, 'porta')], y, 'PlasterCream', 'PlasterCream', barra=('LabTeal', 1.0, 'LabTeal'), pontas=(-0.15, -0.15))
    for i in range(3):
        with k.frame(-8.6 + i * 2.6, y, 0.6, 0 if i % 2 else 180):
            for q in range(2):
                k.box((0, 0.44, 0.24 - q * 0.0), (2.0, 0.07, 0.42), 'WoodLight', bevel=0.012)
            k.box((0, 0.78, 0.02), (2.0, 0.6, 0.06), 'WoodLight', (0, -8, 0), 0.012)
            for s in (-0.9, 0.9): k.box((s, 0.22, 0.2), (0.08, 0.44, 0.44), 'MetalDark')
            k.solid(k.m, [(sx, yy, zz) for sx in (-1, 1) for yy, zz in ((0, 0.45), (0, -0.05), (0.48, 0.45), (1.05, -0.05))])
    skeleton(k, -6.0, 0.9, 0, 'sentado', 'ClothRed', y + 0.42, 3)
    suitcase(k, -5.2, 1.6, 20, 'Leather', False, y=y)
    suitcase(k, -9.4, 2.4, 60, 'ClothGreen', True, y=y)
    k.box((2.2, y + 0.55, 2.4), (2.6, 1.1, 0.6), 'WoodDark', bevel=0.03, solid=True)
    k.box((2.2, y + 1.13, 2.4), (2.8, 0.06, 0.74), 'WoodLight', bevel=0.01)
    armario(k, 4.5, -0.4, -90, y, 1.8, 2.1, 0.5, 'MetalPlate', 'MetalPlateDark')
    table(k, 2.4, y, -2.1, 0, 1.8, 0.7, color='WoodDark', loot=0.4)
    caixa(k, 3.9, 3.8, 200, y)
    sala(k, 2.8, 0.6, 3.6, 5.6, y, 4, 'Office')
    sala(k, -5.2, 1.0, 10, 6, y, 5)
    luz(k, g, -5.2, y + 3.4, 1.0, 'Flash', 9, 1.6, 0.7, 6)
    luz(k, g, 2.8, y + 3.2, 0.4, 'Flash', 7, 1.4, 0.3)
    trilho_z = (-7.6, -11.4)
    for tz in trilho_z:
        for i in range(58):
            x = -22.4 + i * 0.78
            if math.hypot(x, tz) < 23: k.box((x, 0.06, tz), (0.24, 0.14, 2.3), 'WoodDark')
        ext = math.sqrt(22.6 ** 2 - tz ** 2)
        for s in (-0.72, 0.72): k.box((0, 0.17, tz + s), (ext * 2, 0.12, 0.08), 'Rust')
    P = vagao(k, v, g, -10.0, trilho_z[0], 270, 'ClothGreen', 'BlossomYellow', seed=3)
    vagao(k, v, g, 2.4, trilho_z[0], 270, 'ClothGreen', 'BlossomYellow', seed=5)
    vagao(k, v, g, -4.4, trilho_z[1], 90, 'Rust', carga=True, seed=6, comp=9.0, luzes=False)
    vagao(k, v, g, 6.4, trilho_z[1], 90, 'ClothBrown', carga=True, seed=7, comp=9.0, luzes=False)
    caixa(k, -13.6, -7.6, 90, P)
    caixa(k, 6.6, -7.6, -90, P)
    caixa(k, -7.4, -11.4, 90, P)
    for i in range(3): caixote(k, 8.8 - i * 1.1, -11.8, i * 7, P, 0.9)
    for (sx, sz) in ((-4.4, -14.6), (6.4, -14.6)): escada_ate(k, sx, sz + 1.72, 0, 0.0, P, 1.6, 'PlankLight', 'WoodDark', (False, False))
    with k.frame(13.4, 0, trilho_z[0], 90):
        k.box((0, 0.95, 0), (2.3, 0.5, 8.4), 'MetalDark', bevel=0.05, solid=True)
        k.box((0, 2.1, -0.6), (1.9, 1.9, 6.0), 'HullRed', bevel=0.12, solid=True)
        k.box((0, 2.6, 2.95), (2.5, 2.9, 1.9), 'HullRed', bevel=0.12, solid=True)
        k.box((0, 3.3, 3.92), (2.1, 0.8, 0.05), 'CharLens', bevel=0.03)
        for s in (-1, 1): k.box((s * 1.26, 3.3, 3.0), (0.04, 0.8, 1.2), 'CharLens', bevel=0.02)
        k.box((0, 4.12, 2.95), (2.7, 0.2, 2.2), 'MetalPlateDark', bevel=0.06)
        k.box((0, 1.9, -3.64), (1.2, 1.2, 0.06), 'Black', bevel=0.03)
        for s in (-1, 1):
            for i in range(4): k.tube((s * 0.7, 0.55, -3.0 + i * 1.8), (s * 0.86, 0.55, -3.0 + i * 1.8), 0.52, None, 16, 'MetalPlateDark')
            k.box((s * 0.98, 1.8, -0.6), (0.06, 0.24, 5.8), 'BlossomYellow')
            for i in range(7): k.box((s * 0.97, 2.4, -2.8 + i * 0.6), (0.05, 0.7, 0.2), 'Black')
        k.tube((0, 3.0, -2.2), (0, 3.6, -2.2), 0.2, 0.24, 10, 'MetalDark')
        k.box((0, 0.5, -4.4), (2.3, 0.7, 0.3), 'Hazard', (0, 20, 0), 0.04)
    m.tube((18.6, -0.2, -3.6), (18.6, 7.0, -3.6), 0.12, 0.09, 8, 'MetalPlateDark', solid=True)
    m.box((18.6, 6.4, -3.5), (0.5, 1.5, 0.3), 'Black', bevel=0.05)
    acende(m, g, lambda q: q.tube((18.6, 6.8, -3.34), (18.6, 6.8, -3.32), 0.15, None, 10, 'Red'))
    m.tube((18.6, 6.1, -3.34), (18.6, 6.1, -3.32), 0.15, None, 10, 'ClothGreen')
    for x in (-17.4, 8.6): poste(k, g, x, 0.0, 180, 4.8 + y, aceso=x > 0)
    for x in (-15.0, 9.6, 12.2):
        with k.frame(x, y, -1.6, 0):
            k.box((0, 0.44, 0), (1.8, 0.07, 0.44), 'WoodLight', bevel=0.012, solid=True)
            for s in (-0.8, 0.8): k.box((s, 0.22, 0), (0.08, 0.44, 0.4), 'MetalDark')
    escada_ate(k, -18.4, z1 + 0.4 - 0.0, 180, 0.0, y, 1.6, 'Concrete', 'ConcreteDark', (True, True), cheia=True)
    escada_ate(k, 12.4, z1 + 0.4, 180, 0.0, y, 1.6, 'Concrete', 'ConcreteDark', (True, True), cheia=True)
    grade(k, (-17.4, z1 + 0.3), (-11.2, z1 + 0.3), y, 1.0, 'ClothNavy')
    grade(k, (5.2, z1 + 0.3), (11.4, z1 + 0.3), y, 1.0, 'ClothNavy')
    onibus(k, v, 11.0, 12.6, 104, 'EyeWhite', 'HullRed', seed=9)
    carcaca(k, -9.6, 11.4, 66, 'caminhao', 'ClothOlive', seed=31)
    carcaca(k, -14.6, 14.0, 230, 'carro', 'ClothYellow', seed=33, falta=((0, -1),))
    for i in range(6): suitcase(k, (-1, 1.4, -4, 3.4, -6.4, 6.6)[i], (8.6, 10.4, 12.4, 14.6, 9.4, 8.0)[i], i * 60, ('ClothRed', 'ClothBlue', 'Leather', 'ClothGreen', 'ClothGray', 'ClothNavy')[i], i % 2 == 0, i == 3)
    for x, z, a, c, s in ((2.0, 12.6, 30, 'ClothKhaki', 1), (-3.4, 15.6, 200, 'ClothRed', 2), (-12.8, -14.6, 120, 'HazmatSuit', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    neve(k, [(-6, 16.6, 2.2, 0.5), (17.0, 6.0, 2.4, 0.6), (-19.4, 8.6, 2.0, 0.5), (0.8, -15.8, 2.2, 0.5), (14, -14.4, 2.4, 0.6)], 21)
    for i, (x, z, hh) in enumerate(((-16.6, -14.0, 8), (6.0, -19.2, 7.4), (18.8, 11.6, 8), (-7.6, -18.6, 7))): pinheiro(k, x, z, hh, 20 + i)
    for x, z in ((0, 9), (-14, 9), (8, 7), (-12, -15), (14, 1.0), (0, -13.6)): toca(k, x, z if z != 1.0 else 8.6)
    toca(k, -13, 0.4, y)
    toca(k, 8.4, 0.6, y)
    spot('marca', -3, 0, 1, 0, (16, 0, 7.2), 'RoofSlate')
    spot('marca', -3, 0, -7.6, 90, (3, 0, 26), 'ClothGreen')
    spot('marca', 1, 0, -11.4, 90, (3, 0, 20), 'Rust')
    assa(k, v, g, m)
    fecha('tundra_d_estacao', 'Estação Solstício', 0)
    return [('geral', (20, 15, 25), (0, 1.5, -3), 23), ('frente', (-2, 2.0, 21), (-2, 3.4, 0), 18), ('saguao', (-0.2, 2.8, 4.0), (-9, 1.6, -1.6), 15, (-5, 4, 1)), ('vagao', (-5.4, 2.9, -7.6), (-15, 2.2, -7.6), 18, (-10, 3.4, -7.6)), ('trilhos', (-20, 2.4, -14.6), (6, 2.0, -8.6), 20), ('plataforma', (13, 2.7, -3.4), (-12, 2.0, -4.6), 20)]


def transformador(k, x, z, yaw=0, seed=1, queimado=False):
    c = 'Soot' if queimado else 'MetalPlate'
    with k.stand(x, z, yaw, 0.0):
        bloco(k, (-2.2, -0.2, -1.5), (2.2, 0.3, 1.5), 'Concrete')
        k.box((0, 1.6, 0), (3.0, 2.6, 1.7), c, bevel=0.07, solid=True)
        for s in (-1, 1):
            for i in range(9): k.box((-1.2 + i * 0.3, 1.5, s * 1.1), (0.08, 2.0, 0.5), 'MetalPlateDark')
        k.solid(k.m, [(sx * 1.5, yy, sz * 1.35) for sx in (-1, 1) for yy in (0, 2.6) for sz in (-1, 1)])
        k.tube((-1.0, 3.35, -0.3), (1.0, 3.35, -0.3), 0.32, None, 12, c)
        for i in range(2): k.box((-0.7 + 1.4 * i, 3.0, -0.3), (0.16, 0.4, 0.3), 'MetalDark')
        for i in range(3):
            u = -0.9 + i * 0.9
            for q in range(5): k.tube((u, 2.9 + q * 0.17, 0.45), (u, 2.98 + q * 0.17, 0.45), 0.17, 0.11, 10, 'ClothBrown' if not queimado else 'Soot')
            k.tube((u, 2.9, 0.45), (u, 3.95, 0.45), 0.07, None, 6, 'ClothBrown')
        k.box((1.53, 1.5, 0.2), (0.06, 0.8, 0.6), 'Hazard', bevel=0.01)


def portico(m, x, z, yaw, w=9.0, h=7.6):
    with m.stand(x, z, yaw, 0.0):
        for s in (-1, 1):
            for q in (-1, 1): m.tube((s * w / 2 + q * 0.35, -0.2, 0), (s * w / 2 + q * 0.22, h, 0), 0.07, None, 5, 'MetalPlateDark')
            for i in range(7): m.tube((s * w / 2 - 0.34, i * h / 7, 0), (s * w / 2 + 0.32, (i + 1) * h / 7, 0), 0.035, None, 4, 'MetalPlateDark') if i % 2 == 0 else m.tube((s * w / 2 + 0.34, i * h / 7, 0), (s * w / 2 - 0.32, (i + 1) * h / 7, 0), 0.035, None, 4, 'MetalPlateDark')
            m.solid(m.m, [(s * w / 2 + q * 0.4, yy, r * 0.12) for q in (-1, 1) for yy in (0, h) for r in (-1, 1)])
        truss(m, (-w / 2 - 0.3, h, 0), (w / 2 + 0.3, h, 0), 0.6, 'MetalPlateDark', 10, 0.04)
        for i in range(3):
            u = -w / 2 + (i + 0.5) * w / 3
            for q in range(5): m.tube((u, h - 0.62 - q * 0.17, 0), (u, h - 0.7 - q * 0.17, 0), 0.11, 0.17, 9, 'ClothBrown')
            m.tube((u, h - 0.5, 0), (u, h - 1.5, 0), 0.04, None, 5, 'MetalDark')


def subestacao():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;energia'), Kit('vidro;energia'), Kit('brilho;energia'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = 6.0, 17.0, -7.0, 2.0, 0.3, 3.2
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.55, 'FloorTile', lado='ConcreteDark')
    casa(k, v, x0, x1, z0, z1, h, y, 0.28, frente=[(2.4, 1.8, 1.0, 2.2, 'janela'), (5.6, 1.4, 0, 2.2, 'porta'), (8.8, 1.8, 1.0, 2.2, 'janela')], esq=[(5.6, 1.3, 0, 2.2, 'porta')], fora='PlasterMint', dentro='PlasterCream', barra=('LabTeal', 1.1, 'ConcreteDark'), moldura='MetalPlateDark')
    laje(k, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, y + h + 0.24, 0.24, 'ConcreteDark', teto='PlasterWhite')
    parapeito(k, x0 - 0.25, x1 + 0.25, z0 - 0.25, z1 + 0.25, y + h + 0.24, 0.5, 'PlasterMint', 0.2, vaos=('tras',))
    escada_ate(k, 14.8, z0 - 0.4, 0, 0, y + h + 0.24, 1.2, 'MetalPlate', 'MetalPlateDark')
    parede(k, (x0, -2.6), (x1, -2.6), h, 0.16, [(3.0, 1.2, 0, 2.2, 'vao'), (8.6, 1.2, 0, 2.2, 'porta')], y, 'PlasterCream', 'PlasterCream', barra=('LabTeal', 1.1, 'LabTeal'), pontas=(-0.14, -0.14))
    console(k, g, 16.3, y, -0.4, -90, 3.4, 5, 'LabTeal', True, 0.75)
    chair(k, 14.9, y, -0.4, 90)
    table(k, 8.0, y, -1.9, 0, 1.8, 0.7, color='WoodLight', loot=0.4)
    shelf(k, 6.4, y, 0.4, 90, 1.8, 2.0, seed=4)
    caixa(k, 13.0, -2.0, 0, y)
    sala(k, 11.4, -0.3, 9.6, 3.8, y, 5, 'Office')
    for i in range(5):
        for zz in (-6.4,):
            k.box((8.4 + i * 1.5, y + 1.05, zz), (1.3, 2.1, 0.7), 'MechaGray', bevel=0.02, solid=True)
            acende(k, g, lambda q: q.box((8.0 + i * 1.5, y + 1.7, zz + 0.36), (0.12, 0.12, 0.03), ('Red', 'ToxicGlow', 'Hazard')[i % 3]))
            for q in range(4): k.box((8.55 + i * 1.5, y + 0.6 + q * 0.12, zz + 0.356), (0.7, 0.04, 0.012), 'Black')
            k.tube((8.55 + i * 1.5, y + 1.7, zz + 0.35), (8.55 + i * 1.5, y + 1.7, zz + 0.4), 0.13, None, 12, 'EyeWhite')
    caixa(k, 7.0, -5.8, 60, y)
    sala(k, 11.4, -4.6, 9.8, 2.4, y, 4, 'Tools')
    luz(k, g, 11.4, y + h - 0.03, -0.3, 'Flash', 9, 1.6, 0.74, 8)
    luz(k, g, 11.4, y + h - 0.03, -4.4, 'Red', 7, 1.8, 0.5, 4)
    caixa(k, 8.0, -4.6, 90, y + h + 0.24)
    sala(k, 11, -2.6, 8, 6, y + h + 0.24, 2)
    for i, (x, z, a, q) in enumerate(((-13.4, 3.0, 0, False), (-6.6, 3.0, 0, True), (-13.4, -5.4, 0, False), (-6.6, -5.4, 0, False))): transformador(k, x, z, a, i, q)
    for z in (-10.4, -1.2, 7.4): portico(m, -10.0, z, 0, 14.0, 7.6)
    for i in range(3):
        u = -14.67 + i * 4.67
        for a, b in ((-10.4, -1.2), (-1.2, 7.4)):
            if (i, a) == (1, -1.2): continue
            pts = [(u, 6.05 - 0.9 * math.sin(math.pi * t / 6), a + (b - a) * t / 6) for t in range(7)]
            m.path(pts, 0.022, 4, 'MetalDark', smooth=False)
    m.path([(-10.0, 6.05, -1.2), (-9.9, 3.4, -0.4), (-9.4, 0.8, 0.4), (-8.8, 0.06, 1.0), (-7.0, 0.05, 0.6)], 0.025, 5, 'MetalDark')
    acende(k, g, lambda q: [q.path([(-7.0, 0.05, 0.6), (-6.8 + 0.12 * i, 0.4 + 0.1 * i, 0.7), (-6.95 + 0.2 * i, 0.7, 0.9 - 0.1 * i), (-6.6 + 0.14 * i, 1.1 + 0.1 * i, 1.0)], 0.018, 4, 'CoreBlue', smooth=False) for i in range(3)])
    spot('luz', -6.8, 0.9, 0.9, 90, (10, 4.0, 9), 'CoreBlue')
    with m.stand(1.6, -13.6, 24, 0.0):
        w = lambda q: 1.7 * (1 - q / 16.0 * 0.8)
        H = 15.0
        for q in range(8):
            y0, y1 = H * q / 8, H * (q + 1) / 8
            for a, b in (((-1, -1), (1, -1)), ((1, -1), (1, 1)), ((1, 1), (-1, 1)), ((-1, 1), (-1, -1))):
                m.tube((a[0] * w(y0), y0 - (0.3 if q == 0 else 0), a[1] * w(y0)), (a[0] * w(y1), y1, a[1] * w(y1)), 0.09, None, 5, 'MetalPlateDark', smooth=False)
                m.tube((a[0] * w(y0), y0, a[1] * w(y0)), (b[0] * w(y1), y1, b[1] * w(y1)), 0.045, None, 4, 'MetalPlateDark', smooth=False)
        for yy, r in ((10.4, 3.6), (12.6, 3.0), (14.6, 2.2)):
            truss(m, (-r, yy, 0), (r, yy, 0), 0.4, 'MetalPlateDark', 8, 0.035)
            for s in (-1, 1):
                for q in range(4): m.tube((s * (r - 0.2), yy - 0.42 - q * 0.16, 0), (s * (r - 0.2), yy - 0.5 - q * 0.16, 0), 0.1, 0.15, 8, 'ClothBrown')
        m.solid(m.m, [(sx * 1.6, yy, sz * 1.6) for sx in (-1, 1) for yy in (0, 6) for sz in (-1, 1)])
    fence(k, (-18.6, 11.2), (-11.0, 14.6), 0.1, 3)
    fence(k, (-9.4, 15.0), (-1.8, 15.6), 0.2, 4)
    fence(k, (2.8, 15.4), (11.0, 14.0), 0.15, 5)
    fence(k, (-19.4, 9.0), (-20.2, -4.0), 0.25, 6)
    fence(k, (-19.6, -6.0), (-13.4, -14.6), 0.3, 7)
    for x, z, a in ((-6.0, 14.4, 6), (6.0, 14.2, -5), (-18.0, 2.0, -80)): sign(k, x, z, a, 'placa')
    container_sala(k, v, 15.6, 9.4, 210, 'MetalPlate', 0.0, 6.0, 'frente', dentro='MetalLight')
    with k.frame(15.6, 0.16, 9.4, 210):
        shelf(k, -0.95, 0, -0.8, 90, 2.2, 1.9, seed=14)
        caixa(k, 0.3, -2.3, 0, 0)
        sala(k, 0, 0, 2.0, 5, 0, 3, 'Tools')
        luz(k, g, 0, 2.38, 0, 'Flash', 5, 1.3, 0.5, 4)
    carcaca(k, -2.4, 9.0, 110, 'caminhao', 'MechaYellow', seed=41, falta=((2, 1),))
    carcaca(k, 5.4, 8.4, 20, 'picape', 'MechaYellow', seed=42)
    for i in range(4):
        with k.stand(-15.6 + i * 1.5, 9.6 - 0.2 * i, 90 + i * 9, -0.02):
            k.tube((0, 0.62, -0.34), (0, 0.62, 0.34), 0.34, None, 12, 'WoodDark')
            for s in (-1, 1): k.tube((0, 0.62, s * 0.36), (0, 0.62, s * 0.44), 0.62, None, 16, 'PlankLight')
            k.solid(k.m, [(math.cos(q * math.pi / 4) * 0.62, 0.62 + math.sin(q * math.pi / 4) * 0.62, zz) for q in range(8) for zz in (-0.44, 0.44)])
    for x, z, a, c, s in ((-3.0, 1.6, 30, 'MechaYellow', 1), (0.8, -4.6, 200, 'ClothOlive', 2), (2.6, 11.6, 90, 'HazmatSuit', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for i, (x, z) in enumerate(((3.6, -8.6), (4.3, -8.0), (3.4, -7.5), (18.4, 4.6))): barrel(k, x, z, i * 47, ('Rust', 'Hazard')[i % 2], i == 1)
    neve(k, [(-3.4, -7.4, 1.8, 0.5), (2.4, 4.0, 2.0, 0.5), (18.8, -9.2, 2.2, 0.6), (-17.0, -0.8, 1.8, 0.5), (9.4, 19.4, 2.0, 0.5)], 33)
    for i, (x, z, hh) in enumerate(((10.4, -15.6, 8), (-7.6, -18.4, 7.4), (20.4, 6.0, 7.2))): pinheiro(k, x, z, hh, 40 + i)
    for x, z in ((0, 7), (-10, -1), (-2, -9), (3, 0), (10, -11), (12, 12)): toca(k, x, z)
    spot('marca', 11.5, 0, -2.5, 0, (11, 0, 9), 'PlasterMint')
    for x, z in ((-13.4, 3), (-6.6, 3), (-13.4, -5.4), (-6.6, -5.4)): spot('marca', x, 0, z, 0, (4, 0, 3), 'MetalPlateDark')
    assa(k, v, g, m)
    fecha('tundra_d_subestacao', 'Subestação Norte', 1)
    return [('geral', (22, 16, 25), (0, 2, -2), 23), ('frente', (1, 2.0, 21), (-2, 3.4, -3), 18), ('controle', (7.2, 2.2, 1.2), (15, 1.4, -1), 15, (11, 3, -0.3)), ('paineis', (15.8, 2.2, -3.4), (8, 1.4, -5.6), 15, (11, 3, -4.4)), ('trafos', (-2, 2.0, 5), (-14, 2.6, -5), 18)]


def abrigo():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;abrigo'), Kit('vidro;abrigo'), Kit('brilho;abrigo'), Kit('malha;marco')
    F, M = -4.2, 2.9
    cova(-13.0, 13.0, -13.0, 4.0, F, folga=3.0)
    capa('abrigo', -13.0, 13.0, -13.0, 4.0, [(-2.4, 2.4, 3.1, 11.5)], margem=(7.0, 7.0, 6.6, 9.0), morro=0.8)
    covas.append((0.0, 7.6, 4.4, 5.6, F - 0.12, 0, 0.6))
    laje(k, -13.2, 13.2, -13.2, 4.2, F, 0.3, 'FloorTile')
    laje(k, -13.2, 13.2, -13.2, 4.2, F + M + 0.6, 0.6, 'ConcreteDark', teto='PlasterWhite')
    fx = ('LabTeal', 1.1, 'LabTeal')
    par = lambda a, b, furos=(), t=0.22: parede(k, a, b, M, t, furos, F, 'PlasterWhite', 'PlasterWhite', barra=fx, pontas=(0, 0))
    par((-13.0, 4.0), (13.0, 4.0), [(13.0, 1.8, 0, 2.3, 'vao')], 0.3)
    par((13.0, 4.0), (13.0, -13.0), (), 0.3)
    par((13.0, -13.0), (-13.0, -13.0), (), 0.3)
    par((-13.0, -13.0), (-13.0, 4.0), (), 0.3)
    par((-12.9, 1.4), (12.9, 1.4), [(12.9, 2.0, 0, 2.3, 'vao')])
    par((-12.9, -1.4), (12.9, -1.4), [(3.4, 1.2, 0, 2.2, 'vao'), (9.4, 1.2, 0, 2.2, 'vao'), (16.4, 1.2, 0, 2.2, 'vao'), (22.6, 1.2, 0, 2.2, 'vao')])
    for x in (-6.6, 0.0, 6.6): par((x, -12.9), (x, -1.5), [(7.0, 1.2, 0, 2.2, 'vao')] if x != 0.0 else ())
    n = math.ceil((0.1 - F) / 0.19) * 0.27
    escada(k, 0, 4.2 + 0.0, 0, F, 0.1, 2.4, 'Concrete', 'ConcreteDark', (False, False), cheia=True)
    for s in (-1, 1): parede(k, (s * 1.45, 4.1 if s < 0 else 11.0), (s * 1.45, 11.0 if s < 0 else 4.1), 0.1 - F, 0.24, (), F, 'Concrete', 'Concrete')
    topo = 0.1
    casa(m, None, -2.4, 2.4, 3.0, 11.6, 2.8, topo, 0.34, frente=[(2.4, 2.4, 0, 2.4, 'vao')], fora='Concrete', dentro='Concrete', barra=('Hazard', 0.3, 'ConcreteDark'))
    laje(m, -2.6, -1.35, 2.8, 11.8, topo, 0.5, 'ConcreteDark')
    laje(m, 1.35, 2.6, 2.8, 11.8, topo, 0.5, 'ConcreteDark')
    laje(m, -1.35, 1.35, 4.2 + n - 0.05, 13.4, topo, 0.5, 'ConcreteDark')
    laje(m, -1.35, 1.35, 2.8, 4.1, topo, 0.5, 'ConcreteDark')
    m.hull([(sx * 2.8, yy, zz) for sx in (-1, 1) for yy, zz in ((topo + 2.78, 12.0), (topo + 3.1, 12.0), (topo + 2.78, 2.6), (topo + 4.2, 2.6), (topo + 4.2, 5.0))], 'ConcreteDark', solid=True)
    with m.frame(-1.2, topo + 0.02, 11.9, -108):
        m.box((0.7, 1.2, 0), (1.5, 2.36, 0.26), 'Hazard', bevel=0.05)
        m.tube((0.8, 1.25, 0.12), (0.8, 1.25, 0.26), 0.36, None, 12, 'MetalDark')
        for q in range(4): m.box((0.8 + math.cos(q * math.pi / 2 + 0.4) * 0.3, 1.25 + math.sin(q * math.pi / 2 + 0.4) * 0.3, 0.22), (0.12, 0.12, 0.06), 'MetalLight', bevel=0.02)
    letreiro(m, 'ABRIGO 3', 0, topo + 2.5, 11.82, 0, 0.2, 'EyeWhite')
    for s in (-1, 1):
        with m.frame(s * 1.9, topo + 1.5, 11.79): trefoil(m, 0.3, 'Hazard')
    luz(k, g, 0, topo + 2.7, 8.4, 'Red', 7, 2.0, 0.4, 3)
    for x in (-9.0, 0.0, 9.0): luz(k, g, x, F + M - 0.03, 0.0, 'Flash', 7, 1.4, 0.75 if x else 0.25, 7)
    luz(k, g, 0.0, F + M - 0.03, 2.7, 'Red', 6, 1.6, 0.3, 2)
    for i in range(5):
        for s in (-1, 1):
            if i == 2: continue
            k.box((-11.0 + i * 5.4, F + 0.24, 3.4), (1.6, 0.48, 0.5), 'WoodLight', bevel=0.02, solid=True) if s < 0 else None
    sala(k, -6.5, 2.7, 11, 1.8, F, 2)
    sala(k, 6.5, 2.7, 11, 1.8, F, 2)
    caixa(k, -11.8, 2.7, 90, F)
    for i in range(3):
        for j in range(2):
            x, z = -12.2 + 0.0, -3.4 - i * 3.0
            cama(k, -11.9, z, 90, F + j * 1.15, ('ClothOlive', 'ClothBlue', 'ClothRed')[(i + j) % 3])
            for q in ((-12.75, z - 0.42), (-11.0, z - 0.42), (-12.75, z + 0.42), (-11.0, z + 0.42)):
                if j: k.box((q[0], F + 0.75, q[1]), (0.06, 1.5, 0.06), 'MetalDark')
    for i in range(2): cama(k, -7.7, -8.2 - i * 3.0, 270, F, 'ClothOlive')
    skeleton(k, -11.9, -6.4, 90, 'deitado', 'ClothBlue', F + 0.5, 11)
    skeleton(k, -9.4, -5.0, 200, 'deitado', 'ClothRed', F, 12)
    caixa(k, -9.6, -12.3, 0, F)
    sala(k, -9.8, -7.2, 6.0, 11, F, 5, 'Bedroom')
    luz(k, g, -9.8, F + M - 0.03, -7.2, 'Flash', 9, 1.4, 0.72, 5)
    pia(k, -3.4, -12.55, 0, F, 3.2, 'LabTeal', 'MetalLight')
    fogao(k, -5.6, -12.55, 0, F)
    geladeira(k, -0.6, -12.4, 0, F, 'EyeWhite')
    for i in range(2):
        z = -4.4 - i * 3.2
        table(k, -2.8, F, z, 0, 2.6, 0.9, color='MetalLight', loot=0.4 if i else -0.4)
        for s in (-1, 1): k.box((-2.8, F + 0.24, z + s * 0.85), (2.4, 0.48, 0.36), 'MetalPlate', bevel=0.02, solid=True)
    skeleton(k, -2.2, -4.0, 180, 'sentado', 'LabWhite', F + 0.36, 14)
    skeleton(k, -3.4, -8.3, 0, 'sentado', 'ClothOlive', F + 0.36, 15)
    sala(k, -3.3, -7.2, 5.8, 11, F, 6, 'Kitchen')
    luz(k, g, -3.3, F + M - 0.03, -7.2, 'Flash', 9, 1.6, 0.25)
    console(k, g, 3.3, F, -12.5, 0, 4.8, 17, 'LabTeal', True, 0.8)
    table(k, 3.3, F, -7.0, 0, 2.6, 1.3, color='WoodDark', loot=0.4)
    k.box((3.3, F + 0.875, -7.0), (2.0, 0.012, 0.95), 'Paper')
    for i in range(6): k.box((2.6 + i * 0.27, F + 0.89, -7.2 + 0.1 * (i % 4)), (0.06, 0.04, 0.06), 'HullRed' if i % 2 else 'ClothNavy')
    for i, (cx, cz, a) in enumerate(((2.4, -5.9, 180), (4.2, -5.9, 170), (3.3, -11.3, 180), (5.0, -7.2, 260))): chair(k, cx, F, cz, a)
    k.box((6.44, F + 1.6, -5.4), (0.04, 1.5, 2.6), 'PaintGreen')
    skeleton(k, 3.3, -11.0, 180, 'sentado', 'ClothOlive', F + 0.46, 18, helmet='ClothOlive')
    caixa(k, 0.8, -11.6, 90, F)
    sala(k, 3.3, -7.2, 5.8, 11, F, 5, 'Military')
    luz(k, g, 3.3, F + M - 0.03, -7.2, 'ToxicLight', 8, 1.6, 0.5, 4)
    for i in range(4): shelf(k, 12.5, F, -3.2 - i * 2.4, -90, 2.2, 2.1, seed=50 + i)
    for i in range(3): shelf(k, 9.6, F, -4.4 - i * 2.8, 90, 2.2, 2.1, seed=60 + i)
    for i in range(4): barrel(k, 7.3 + 0.0 * i, -8.4 - i * 0.68, i * 40, 'PlasterSky' if i % 2 else 'LabTeal', y=F)
    caixa(k, 11.0, -12.3, 0, F)
    sala(k, 9.8, -7.2, 6.0, 11, F, 6, 'Military')
    luz(k, g, 9.8, F + M - 0.03, -7.2, 'Flash', 9, 1.5, 0.75, 8)
    spot('sombra', 0, F + 1.6, -4.4, 0, (26.4, 3.8, 17.6))
    spot('sombra', 0, F + 2.0, 6.4, 0, (2.8, 4.0, 5.0))
    toca(k, -8, 0, F)
    toca(k, 8, 0, F)
    toca(k, -2.8, -10.4, F)
    toca(k, 9, -11, F)
    for i, (x, z) in enumerate(((-9.4, -7.0), (8.6, -4.0), (-4.0, -11.0), (10.6, 1.6))):
        y = cima(x, z)
        m.tube((x, y - 0.4, z), (x, y + 2.4, z), 0.28, None, 10, 'MetalPlate', solid=True)
        m.tube((x, y + 2.4, z), (x, y + 2.7, z), 0.5, 0.3, 10, 'MetalPlateDark')
        for q in range(3): m.tube((x, y + 1.0 + q * 0.4, z), (x, y + 1.05 + q * 0.4, z), 0.31, None, 10, 'MetalPlateDark')
    with m.stand(-13.6, 11.0, 30, 0.0):
        m.tube((0, -0.2, 0), (0, 7.4, 0), 0.1, 0.07, 8, 'MetalPlateDark', solid=True)
        for a in (0, 120, 240):
            with m.frame(0, 7.3, 0, a):
                m.rings([[(math.cos(math.tau * i / 12) * r, math.sin(math.tau * i / 12) * r, zz) for i in range(12)] for zz, r in ((0.02, 0.08), (0.5, 0.14), (0.95, 0.42), (0.95, 0.38), (0.5, 0.1))], 'HullRed', (True, True), True)
    for i, (a, b) in enumerate((((-7.6, 14.4), (-3.4, 14.8)), ((3.4, 14.8), (7.6, 14.4)))): sandbags(k, a, b, 4)
    onibus(k, v, 11.6, 11.6, 122, 'ClothOlive', 'ClothKhaki', seed=19)
    carcaca(k, -8.6, 9.6, 50, 'carro', 'ClothWhite', seed=71, falta=((0, 1),))
    carcaca(k, 5.6, 17.6, 200, 'carro', 'ClothBlue', seed=73, batida=0.4)
    for i in range(7): suitcase(k, (-2, 3.4, -5, 1.4, 5, -0.8, 2.6)[i], (16, 13.2, 12, 18, 10, 13.4, 15.6)[i], i * 60, ('ClothRed', 'ClothBlue', 'Leather', 'ClothGreen', 'ClothGray', 'ClothNavy', 'ClothPink')[i], i % 2 == 0, i == 3)
    for x, z, a, c, s in ((0.6, 14.4, 10, 'ClothRed', 1), (-1.2, 13.4, 190, 'ClothBlue', 2), (2.2, 12.6, 80, 'LabWhite', 3), (-3.0, 17.4, 40, 'ClothKhaki', 4)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    neve(k, [(-16.4, 3.6, 2.4, 0.6), (17.4, 2.4, 2.4, 0.6), (-6.0, 19.6, 2.0, 0.5)], 45)
    for i, (x, z, hh) in enumerate(((-18.6, -6.6, 8), (18.8, -7.4, 8.4), (0.4, -21.0, 7.6), (-19.2, 8.4, 7), (19.0, 8.4, 7.4))): pinheiro(k, x, z, hh, 50 + i)
    for x, z in ((-6, 13), (7, 14), (-15, 6), (15, 6)): toca(k, x, z)
    spot('marca', 0, 0, 7.4, 0, (5, 0, 9), 'Concrete')
    assa(k, v, g, m)
    fecha('tundra_d_abrigo', 'Abrigo Nuclear 3', 2)
    return [('geral', (20, 14, 27), (0, 1.0, 0), 23), ('frente', (3, 2.0, 21), (0, 1.8, 6), 18), ('descida', (0, 1.9, 11.2), (0, -3.4, 0), 18, (0, 1.8, 8), (0, -1.8, 2.6)), ('corredor', (-11.6, -2.6, 0.7), (6, -3.0, -0.4), 16, (-9, -1.6, 0), (0, -1.6, 0)), ('refeitorio', (-0.8, -2.4, -2.2), (-4.6, -3.2, -10), 15, (-3.3, -1.6, -7)), ('comando', (0.9, -2.4, -2.2), (4.4, -3.2, -11), 15, (3.3, -1.6, -7)), ('dormitorio', (-7.2, -2.4, -2.2), (-11.6, -3.2, -9), 15, (-9.8, -1.6, -7))]


def piscina():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;piscina'), Kit('vidro;piscina'), Kit('brilho;piscina'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -14.0, 9.0, -14.0, 2.0, 0.25, 6.0
    bx0, bx1, bz0, bz1, F = -11.0, 5.0, -11.0, -3.0, -2.5
    covas.append(((bx0 + bx1) / 2, (bz0 + bz1) / 2, (bx1 - bx0) / 2 + 2.6, (bz1 - bz0) / 2 + 1.9, F - 0.3, 0, 0.6))
    capa('piso', x0 + 2, x1 - 2, z0 + 2, z1 - 2, [(bx0 - 0.3, bx1 + 0.3, bz0 - 0.3, bz1 + 0.3)], y=0.05, margem=(5.5, 5.5, 5.0, 5.0))
    laje(m, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.5, 'FloorTile', [(bx0, bx1, bz0, bz1)], lado='ConcreteDark')
    azul = 'PlasterSky'
    raso = -1.1
    vs = [((bx0, F), (-5.0, F)), ((-5.0, F), (0.0, raso)), ((0.0, raso), (bx1 - 1.6, raso))]
    for (a, ya), (b, yb) in vs:
        pts = [(a, ya, bz0), (a, ya, bz1), (b, yb, bz1), (b, yb, bz0)]
        k.face(pts, azul)
        k.solid(Matrix(), [q for q in pts] + [(q[0], q[1] - 0.4, q[2]) for q in pts])
    for i in range(6): bloco(k, (bx1 - 1.6 + i * 0.27, raso - 0.3, bz0), (bx1 - 1.6 + (i + 1) * 0.27, raso + (i + 1) * (y - raso) / 7, bz1), azul, topo='EyeWhite')
    for zz, s in ((bz0, 1), (bz1, -1)):
        a, b = sorted((zz, zz - s * 0.3))
        bloco(k, (bx0 - 0.3, F - 0.3, a), (bx1, y - 0.02, b), azul)
        k.box(((bx0 + bx1) / 2, y - 0.35, zz + s * 0.006), (bx1 - bx0, 0.14, 0.012), 'ClothNavy')
    bloco(k, (bx0 - 0.3, F - 0.3, bz0), (bx0, y - 0.02, bz1), azul)
    bloco(k, (bx1, raso - 0.4, bz0 - 0.3), (bx1 + 0.3, y - 0.02, bz1 + 0.3), azul)
    for i in range(1, 4):
        z = bz0 + i * 2.0
        for (a, ya), (b, yb) in vs: k.face([(a, ya + 0.006, z - 0.12), (a, ya + 0.006, z + 0.12), (b, yb + 0.006, z + 0.12), (b, yb + 0.006, z - 0.12)], 'ClothNavy')
    for zz in (bz0 - 0.02, bz1 + 0.02): k.box(((bx0 + bx1) / 2, y + 0.04, zz), (bx1 - bx0 + 0.6, 0.1, 0.36), 'EyeWhite', bevel=0.02)
    k.box((bx0 - 0.12, y + 0.04, (bz0 + bz1) / 2), (0.36, 0.1, bz1 - bz0), 'EyeWhite', bevel=0.02)
    jan = [(2.6 + i * 3.6, 2.6, 1.0, 5.2, 'janela') for i in range(6)]
    casa(m, v, x0, x1, z0, z1, h, y, 0.36, frente=[j for i, j in enumerate(jan) if i != 5], tras=jan, esq=[(4.0, 2.4, 1.0, 5.2, 'janela'), (11.4, 2.4, 1.0, 5.2, 'janela')], dir_=[(3.4, 1.8, 0, 2.5, 'vao'), (10.0, 1.4, 0, 2.3, 'porta')], fora='Concrete', dentro='PlasterMint', barra=('FloorTile', 1.0, 'ConcreteDark'), moldura='EyeWhite')
    for i in range(6):
        x = x0 + 0.9 + i * 4.3
        truss(m, (x, y + h - 0.02, z0 + 0.2), (x, y + h - 0.02, z1 - 0.2), 0.7, 'MetalPlateDark', 10, 0.05)
    laje(m, x0 - 0.4, -3.4, z0 - 0.4, z1 + 0.4, y + h + 0.26, 0.26, 'ConcreteDark', [(-9.0, -5.6, -9.0, -5.0)], teto='PlasterWhite', lado='Concrete')
    laje(m, -3.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, y + h + 0.26, 0.26, 'ConcreteDark', [(0.8, 5.0, -3.4, -0.2)], teto='PlasterWhite', lado='Concrete')
    m.box((-2.5, y + h + 0.95, z1 + 0.2), (9.6, 1.4, 0.14), 'EyeWhite', bevel=0.02)
    letreiro(m, 'PISCINA AZUL', -2.5, y + h + 0.62, z1 + 0.29, 0, 0.68, 'ClothNavy')
    with k.frame(bx0 - 1.3, y, (bz0 + bz1) / 2, 90):
        for s in (-1, 1): k.box((s * 0.5, 1.4, -0.4), (0.12, 2.8, 0.12), 'MetalLight', solid=True)
        for i in range(8): k.tube((-0.5, 0.35 + i * 0.34, -0.42), (0.5, 0.35 + i * 0.34, -0.42), 0.028, None, 5, 'MetalLight')
        k.box((0, 2.85, 0.9), (0.9, 0.12, 3.4), 'PlasterSky', bevel=0.02, solid=True)
        for s in (-1, 1): k.box((s * 0.5, 1.4, 0.5), (0.12, 2.8, 0.12), 'MetalLight', solid=True)
    for i in range(4):
        with k.frame(bx1 + 0.75, y, bz0 + 1.0 + i * 2.0, -90): k.box((0, 0.26, 0), (0.6, 0.5, 0.6), 'EyeWhite', (0, 8, 0), 0.04, solid=True)
    for i in range(3): laje(k, -13.0, 4.0, 0.9 - i * 0.75 + 0.0, 1.7 - i * 0.0 if i == 0 else 0.95 - (i - 1) * 0.75, y + 1.2 - i * 0.4, 1.2 - i * 0.4, 'PlankLight', lado='ConcreteDark')
    for i, (x, z, ang) in enumerate(((-9.4, -9.0, 40), (-7.4, -5.0, 130), (-8.2, -7.2, 220))): skeleton(k, x, z, ang, 'deitado', ('PlasterSky', None, 'HazmatSuit')[i], F, 60 + i)
    puddle(k, g, -8.4, -7.0, 2.0, 21, 0.04, y=F)
    spot('luz', -8.4, F + 1.4, -7.0, 18, (11, 2.6, 0.8), 'ToxicGlow')
    caixa(k, -9.8, -10.2, 40, F)
    sala(k, -8.0, -7.0, 5.4, 7.2, F, 3)
    for i in range(3):
        with k.frame((-3.4, 1.6, 6.4)[i], y + 0.12, (-12.4, -12.2, -0.6)[i], i * 70, 90, 0):
            k.rings([[(math.cos(math.tau * a / 12) * (0.42 + math.cos(math.tau * b / 6) * 0.13), math.sin(math.tau * a / 12) * (0.42 + math.cos(math.tau * b / 6) * 0.13), math.sin(math.tau * b / 6) * 0.13) for b in range(6)] for a in list(range(12)) + [0]], 'HullRed' if i % 2 else 'BlossomYellow', (False, False), True)
    sala(k, -2, -12.5, 18, 2.2, y, 3)
    caixa(k, -12.8, -12.8, 40, y)
    luz(k, g, -8.6, y + h - 0.8, -7.0, 'Flash', 11, 1.6, 0.74, 7)
    luz(k, g, 1.4, y + h - 0.8, -7.0, 'Flash', 11, 1.4, 0.4, 4)
    ax0, ax1, az0, az1, ah = 9.0, 17.0, -14.0, 0.0, 3.0
    laje(k, ax0 + 0.3, ax1 + 0.3, az0 - 0.3, az1 + 0.3, y, 0.5, 'FloorTile', lado='ConcreteDark')
    parede(k, (ax0 + 0.18, az1), (ax1, az1), ah, 0.26, [(5.0, 1.6, 0, 2.3, 'porta')], y, 'PlasterSky', 'PlasterWhite', barra=('LabTeal', 1.2, 'ConcreteDark'), pontas=(0, 0.13))
    parede(k, (ax1, az1), (ax1, az0), ah, 0.26, [(3.4, 1.6, 1.4, 2.3, 'janela'), (10.6, 1.6, 1.4, 2.3, 'janela')], y, 'PlasterSky', 'PlasterWhite', barra=('LabTeal', 1.2, 'ConcreteDark'), pontas=(-0.13, -0.13), v=v)
    parede(k, (ax1, az0), (ax0 + 0.18, az0), ah, 0.26, (), y, 'PlasterSky', 'PlasterWhite', barra=('LabTeal', 1.2, 'ConcreteDark'), pontas=(0.13, 0))
    laje(k, ax0 + 0.2, ax1 + 0.4, az0 - 0.4, az1 + 0.4, y + ah + 0.22, 0.22, 'ConcreteDark', teto='PlasterWhite')
    parede(k, (ax0 + 0.2, -4.4), (ax1 - 0.14, -4.4), ah, 0.14, [(5.6, 1.2, 0, 2.2, 'vao')], y, 'PlasterWhite', 'PlasterWhite', barra=('LabTeal', 1.2, 'LabTeal'))
    parede(k, (ax0 + 0.2, -9.4), (ax1 - 0.14, -9.4), ah, 0.14, [(5.6, 1.2, 0, 2.2, 'vao')], y, 'PlasterWhite', 'PlasterWhite', barra=('LabTeal', 1.2, 'LabTeal'))
    k.box((11.0, y + 0.55, -3.0), (2.6, 1.1, 0.7), 'LabTeal', bevel=0.03, solid=True)
    k.box((11.0, y + 1.13, -3.0), (2.8, 0.06, 0.84), 'WoodLight', bevel=0.01)
    armario(k, 16.5, -2.4, -90, y, 1.6, 2.0, 0.5, 'MetalPlate', 'LabTeal')
    sala(k, 13, -2.2, 7, 3.6, y, 3, 'Office')
    locker_row(k, 11.2, y, -9.0, 0, 5, 'LabTeal', True, 31)
    locker_row(k, 16.4, y, -7.0, -90, 5, 'LabTeal', True, 32)
    k.box((12.4, y + 0.24, -6.6), (2.8, 0.48, 0.42), 'WoodLight', bevel=0.02, solid=True)
    caixa(k, 10.2, -5.4, 120, y)
    sala(k, 13, -6.9, 7, 4.4, y, 4, 'Clothing')
    for i in range(4):
        with k.frame(10.2 + i * 1.7, y, -13.82):
            k.tube((0, 0.4, 0.0), (0, 2.2, 0.0), 0.02, None, 5, 'MetalLight')
            k.path([(0, 2.2, 0), (0, 2.3, 0.12), (0, 2.22, 0.3)], 0.02, 5, 'MetalLight')
            k.tube((0, 2.22, 0.3), (0, 2.16, 0.32), 0.09, None, 9, 'MetalLight')
            if i < 3: bloco(k, (0.8, 0.0, -0.2), (0.86, 1.9, 1.2), 'PlasterSky')
    vaso(k, 16.4, -10.4, -90, y)
    skeleton(k, 12.0, -11.6, 60, 'sentado', 'PlasterSky', y, 66)
    sala(k, 13, -11.6, 7, 3.8, y, 2, 'Bathroom')
    luz(k, g, 13, y + ah - 0.03, -2.2, 'Flash', 7, 1.4, 0.3)
    luz(k, g, 13, y + ah - 0.03, -7.0, 'Flash', 7, 1.4, 0.75, 8)
    luz(k, g, 13, y + ah - 0.03, -11.6, 'ToxicLight', 7, 1.4, 0.5, 4)
    rubble(k, 2.8, -1.4, 1.6, 12, ('ConcreteDark', 'Concrete', 'PlasterWhite'), 71, y, 0.5, True, True)
    rubble(k, -7.4, -7.0, 1.8, 12, ('ConcreteDark', 'Concrete', 'PlasterWhite'), 72, F, 0.5, True, True)
    laje(m, 12.4, 15.6, az1 + 0.3, az1 + 2.4, 0.14, 0.3, 'Concrete')
    carcaca(k, -8.6, 9.6, 96, 'carro', 'ClothRed', seed=81, falta=((1, 1),))
    carcaca(k, 3.6, 11.4, 200, 'carro', 'ClothKhaki', seed=83)
    carcaca(k, -14.6, 8.4, 30, 'picape', 'ClothGreen', seed=84, falta=((0, -1),))
    for i in range(5):
        with k.stand(9.0 + i * 0.7, 6.8 + 0.1 * (i % 2), 90, 0.0):
            for s in (-0.5, 0.5): k.rings([[(math.cos(math.tau * a / 12) * r, 0.33 + math.sin(math.tau * a / 12) * r, s + q) for a in range(12)] for r, q in ((0.33, -0.02), (0.33, 0.02), (0.28, 0.02), (0.28, -0.02), (0.33, -0.02))], 'Rubber', (False, False), True)
            k.path([(0, 0.33, -0.5), (0, 0.72, -0.2), (0, 0.72, 0.36), (0, 0.33, 0.5)], 0.02, 5, ('HullRed', 'ClothBlue', 'BlossomYellow')[i % 3], smooth=False)
            k.path([(0, 0.33, -0.5), (0, 0.33, 0.0), (0, 0.72, 0.36)], 0.018, 5, ('HullRed', 'ClothBlue', 'BlossomYellow')[i % 3], smooth=False)
    grade(k, (8.4, 7.4), (12.6, 7.4), 0.0, 0.7, 'MetalLight')
    poste(k, g, -2.4, 7.2, 0, aceso=True)
    poste(k, g, 14.6, 6.6, 200, lean=6)
    for x, z, a, c, s in ((-3.0, 13.6, 30, 'ClothKhaki', 1), (8.0, 14.4, 140, 'HazmatSuit', 2)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    neve(k, [(-17.6, -4.0, 2.2, 0.6), (-4.0, 17.4, 2.2, 0.5), (16.2, 12.4, 2.4, 0.6), (-2.0, -18.6, 2.6, 0.6)], 63)
    for i, (x, z, hh) in enumerate(((-18.8, 2.0, 8), (-15.8, 14.4, 7.4), (12.6, 18.0, 7.6), (-12.4, -18.6, 8.2), (12.0, -18.8, 7.6))): pinheiro(k, x, z, hh, 70 + i)
    for x, z in ((-3, 9), (10, 11), (-13, 12), (2, 15)): toca(k, x, z)
    toca(k, -5, -7, F + 0.1)
    toca(k, 0, -12.4, y)
    toca(k, 13, -6, y)
    spot('marca', -2.5, 0, -6, 0, (23, 0, 16), 'Concrete')
    spot('marca', -3, 0, -7, 0, (16, 0, 8), 'PlasterSky')
    spot('marca', 13, 0, -7, 0, (8, 0, 14), 'PlasterSky')
    assa(k, v, g, m)
    fecha('tundra_d_piscina', 'Piscina Azul', 1)
    return [('geral', (22, 17, 26), (0, 1.5, -4), 22), ('frente', (3, 2.0, 21), (0, 3.4, -2), 18), ('dentro', (7.6, 2.2, -0.4), (-9, 0.4, -9), 14, (0, 5, -7), (-9, 3, -7)), ('fundo', (0.4, 0.4, -4.0), (-10, -1.8, -9), 15, (-6, 3, -7)), ('vestiario', (16.0, 2.0, -4.9), (11, 1.2, -8.6), 15, (13, 2.8, -7))]


def helicoptero_caido(k, g, x, z, yaw=0):
    from DEADZONE_tundra import helicopter
    helicopter(k, g, x, z)


def cemiterio():
    p = comeca('tundra')
    leve[0] = 0.55
    k, v, g, m = Kit('malha;patio'), Kit('vidro;patio'), Kit('brilho;patio'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -18.0, -4.0, -16.0, -5.0, 0.2, 5.2
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.45, 'Concrete')
    casa(m, v, x0, x1, z0, z1, h, y, 0.22, frente=[(3.6, 3.8, 0, 3.8, 'vao'), (9.6, 3.8, 0, 3.8, 'vao'), (13.0, 1.1, 0, 2.2, 'porta')], esq=[(3.2, 1.8, 1.4, 2.6, 'janela'), (7.6, 1.8, 1.4, 2.6, 'janela')], tras=[(2.6, 2.0, 3.2, 4.4, 'janela'), (7.0, 2.0, 3.2, 4.4, 'janela'), (11.4, 2.0, 3.2, 4.4, 'janela')], fora='MetalPlate', dentro='MetalPlateDark', barra=('ClothOlive', 1.2, 'Brick'), moldura='MetalDark')
    telhado(m, x0, x1, z0, z1, y + h, 1.8, 'MetalPlateDark', 0.4, 'x', 'MetalPlate', falhas=((1, 3, 5, 0.2, 0.7), (-1, 9, 11, 0.3, 0.8)), forro='Rust')
    letreiro(m, 'OFICINA 9', -10.8, y + 4.2, z1 + 0.13, 0, 0.6, 'EyeWhite')
    laje(k, x0 + 0.12, x1 - 0.12, z0 + 0.12, -13.0, y + 2.9, 0.16, 'PlankDark', [(x1 - 5.2, x1 - 0.2, -14.3, -13.0)], teto='MetalDark')
    escada_ate(k, x1 - 5.2, -13.65, -90, y, y + 2.9, 1.2, 'MetalPlate', 'MetalPlateDark', (True, True))
    grade(k, (x0 + 0.2, -13.05), (x1 - 0.2, -13.05), y + 2.9)
    for x in (-16.2, -11.4, -8.4): k.box((x, y + 1.37, -13.2), (0.18, 2.74, 0.18), 'MetalDark', solid=True)
    caixa(k, -16.8, -14.8, 40, y + 2.9)
    shelf(k, -13.6, y + 2.9, -15.5, 0, 2.2, 1.9, seed=3)
    sala(k, -13.2, -14.6, 8.4, 2.4, y + 2.9, 4, 'Garage')
    carcaca(k, -14.4, -8.4, 8, 'jipe', 'ClothOlive', seed=91, y=y, falta=((0, 1), (0, -1)))
    for s in (-1, 1): k.box((-14.4 + s * 0.6, y + 0.1, -7.0), (0.3, 0.24, 0.4), 'WoodDark')
    carcaca(k, -8.4, -8.8, 186, 'caminhao', 'ClothOlive', seed=92, y=y, lona=False, falta=((1, 1),))
    table(k, -17.2, y, -11.0, 90, 3.0, 0.8, color='PlankDark', loot=0.6)
    shelf(k, -17.6, y, -7.0, 90, 2.0, 2.0, seed=5)
    barrel(k, -16.8, -15.2, 0, 'HullRed', y=y)
    barrel(k, -16.1, -15.3, 40, 'Rust', y=y)
    tires(k, -11.4, -15.0, 4, 3, y)
    tires(k, -10.4, -15.2, 3, 4, y)
    caixa(k, -13.0, -15.2, 0, y)
    sala(k, -11, -9.4, 12.6, 6.4, y, 5, 'Garage')
    luz(k, g, -14.4, y + 5.0, -8.8, 'Flash', 10, 1.7, 0.72, 6)
    luz(k, g, -8.0, y + 5.0, -8.8, 'Flash', 10, 1.5, 0.3)
    cores = ('ClothOlive', 'ClothRed', 'EyeWhite', 'ClothBlue', 'ClothKhaki', 'PlasterMint', 'ClothYellow', 'ClothNavy')
    vagas = [(0.6, 9.6, 92, 'caminhao'), (0.8, 4.6, 88, 'carro'), (0.4, 1.2, 94, 'jipe'), (0.8, -2.4, 86, 'carro'), (0.6, -6.6, 90, 'caminhao'),
             (9.4, 8.8, 268, 'carro'), (9.0, 5.4, 272, 'picape'), (9.6, 1.6, 266, 'carro')]
    for i, (x, z, a, tipo) in enumerate(vagas): carcaca(k, x, z, a, tipo, cores[(i * 3) % 8], queimado=i in (3,), seed=100 + i, batida=(0, 0.4, 0, -0.4, 0, 0.5, 0, 0)[i], falta=(((0, 1),), (), ((1, 1),), ((0, -1), (1, 1)), (), ((1, -1),), (), ((0, 1),))[i])
    carcaca(k, 9.2, -2.6, 270, 'carro', 'ClothRed', seed=120)
    carcaca(k, 9.4, -2.4, 262, 'carro', 'EyeWhite', seed=121, y=1.5)
    ambulancia(k, -7.2, 10.8, 40, 95)
    onibus(k, v, 17.0, 5.4, 4, 'PlasterOchre', 'EyeWhite', seed=11)
    with k.stand(11.4, -14.4, 0, 0.0): pass
    helicoptero_caido(k, g, 12.0, -10.6)
    caixa(k, 14.6, -14.4, -40, 0.0)
    gx, gz = 3.6, -14.6
    for s in (-1, 1):
        for q in (-1, 1): m.tube((gx + s * 5.0 + q * 0.9, -0.2, gz), (gx + s * 5.0, 7.0, gz), 0.12, None, 6, 'MechaYellow', solid=True)
        m.tube((gx + s * 5.0 - 0.5, 3.4, gz), (gx + s * 5.0 + 0.5, 3.4, gz), 0.07, None, 5, 'MechaYellow')
    m.box((gx, 7.2, gz), (11.4, 0.5, 0.5), 'MechaYellow', bevel=0.05)
    m.box((gx + 1.4, 6.8, gz), (0.8, 0.5, 0.8), 'MetalDark', bevel=0.05)
    m.tube((gx + 1.4, 6.7, gz), (gx + 1.4, 3.42, gz), 0.03, None, 5, 'MetalDark')
    for s in (-1, 1):
        for q in (-1, 1): m.tube((gx + 1.4, 3.44, gz), (gx + 1.4 + s * 0.6, 2.86, gz + q * 1.0), 0.02, None, 4, 'MetalDark')
    carcaca(m, gx + 1.4, gz, 12, 'carro', 'ClothBlue', seed=130, y=1.35, solido=False, falta=((0, 1), (0, -1), (1, 1), (1, -1)))
    m.solid(Matrix.Translation((gx + 1.4, 1.3, gz)), [(sx * 0.9, yy, sz * 2.1) for sx in (-1, 1) for yy in (0, 1.6) for sz in (-1, 1)])
    for i in range(3): tires(k, (15.4, 16.2, -2.6)[i], (-5.4, -6.2, 14.8)[i], (4, 2, 3)[i], 30 + i)
    for x, z in ((-15.4, 6.6), (-14.2, 8.4), (-16.2, 9.4)): container_sucata(k, x, z)
    fence(k, (-19.8, 1.0), (-17.6, 12.0), 0.2, 21)
    fence(k, (-15.8, 14.0), (-5.0, 18.6), 0.25, 22)
    fence(k, (4.0, 19.0), (14.0, 15.8), 0.2, 23)
    poste(k, g, -3.4, 6.6, 90, aceso=True)
    poste(k, g, 13.4, 12.6, 230, aceso=False, lean=10)
    sign(k, -4.6, 19.4, 4, 'placa')
    sign(k, 4.6, 19.4, -4, 'placa')
    for x, z, a, c, s in ((4.8, 7.0, 30, 'ClothOlive', 1), (5.2, -4.8, 140, 'HazmatSuit', 2), (-2.6, -2.0, 220, 'ClothOlive', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    puddle(k, g, 5.0, 2.2, 1.5, 41)
    puddle(k, g, -2.8, -8.8, 1.3, 42)
    spot('luz', 5.0, 1.0, 2.2, 16, (8, 1.8, 0.8), 'ToxicLight')
    neve(k, [(-12.0, 1.4, 2.4, 0.5), (14.0, 1.0, 1.6, 0.4), (6.0, 13.0, 2.0, 0.5), (18.4, -12.8, 2.2, 0.6)], 77)
    for i, (x, z, hh) in enumerate(((-18.6, -1.6, 7.4), (18.8, -5.0, 8), (-2.0, -20.4, 7.8))): pinheiro(k, x, z, hh, 80 + i)
    for x, z in ((-10, -1), (5, 5), (5, -9), (13, 3), (-9, 5), (0, 14)): toca(k, x, z)
    toca(k, -11.4, -10.6, y)
    sala(k, 5, 3, 5, 12, 0, 3)
    spot('marca', -11, 0, -10.5, 0, (14, 0, 11), 'MetalPlateDark')
    spot('marca', 5, 0, 1, 0, (14, 0, 20), 'Rust')
    assa(k, v, g, m)
    fecha('tundra_d_cemiterio', 'Cemitério de Carros', 2)
    return [('geral', (22, 16, 26), (0, 1, -3), 23), ('frente', (-2, 2.0, 22), (0, 2.4, -3), 18), ('corredor', (5, 1.9, 12.4), (4.4, 1.6, -6), 18), ('oficina', (-5.0, 2.4, -6.0), (-16, 1.4, -12), 15, (-14, 4, -9), (-8, 4, -9)), ('guincho', (9.6, 2.2, -5.4), (3, 3.0, -15), 18)]


def container_sucata(k, x, z):
    a = (x * 37 + z * 11) % 90
    with k.stand(x, z, a, 0.0):
        c = ('Rust', 'ClothOlive', 'MetalPlate')[int(abs(x)) % 3]
        k.box((0, 0.55, 0), (1.5, 1.1, 1.1), c, bevel=0.03, solid=True)
        for i in range(5): k.box((-0.5 + i * 0.25, 1.12 + 0.05 * (i % 2), 0.1 * (i % 3) - 0.1), (0.5, 0.16, 0.7), ('MetalPlateDark', 'Rust', 'MetalLight')[i % 3], (i * 33, 8 * (i % 3) - 8, 10 * (i % 2)))


def bombas():
    p = comeca('tundra')
    k, v, g, m = Kit('malha;bombas'), Kit('vidro;bombas'), Kit('brilho;bombas'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -9.0, 9.0, -16.2, -1.0, 0.3, 6.6
    F = -4.6
    bx0, bx1, bz0, bz1 = -7.0, 7.0, -14.4, -5.4
    cova(-7.0, 7.0, bz0, bz1, F, folga=2.6)
    tz0, tz1 = -5.4, 10.6
    covas.append((0.0, 4.6, 7.6, 9.8, F - 0.12, 0, 0.6))
    capa('bombas', -7.0, 7.0, bz0, 11.0, [(bx0 - 0.2, bx1 + 0.2, bz0 - 0.2, bz1 + 0.2)], margem=(7.0, 7.0, 5.6, 6.6), y=0.06)
    escb = (2.4, 6.8, -11.6, -10.3)
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.5, 'FloorTile', [(bx0, bx1, bz0, bz1)], lado='ConcreteDark')
    casa(m, v, x0, x1, z0, z1, h, y, 0.36, frente=[(3.4, 2.4, 1.2, 5.0, 'janela'), (9.0, 2.2, 0, 3.0, 'vao'), (14.6, 2.4, 1.2, 5.0, 'janela')], tras=[(3.4, 2.4, 1.2, 5.0, 'janela'), (9.0, 2.4, 1.2, 5.0, 'janela'), (14.6, 2.4, 1.2, 5.0, 'janela')], esq=[(3.6, 2.2, 1.2, 5.0, 'janela'), (10.4, 2.2, 1.2, 5.0, 'janela')], dir_=[(3.6, 2.2, 1.2, 5.0, 'janela'), (10.4, 1.4, 0, 2.3, 'porta')], fora='Brick', dentro='PlasterCream', barra=('LabTeal', 1.3, 'ConcreteDark'), moldura='EyeWhite', ruinas={'esq': lambda t: 9 if t < 0.6 else 3.0 + 1.2 * math.sin(t * 30)})
    for i in range(5): k.box((x0 + 0.02 + i * 4.49, 3.4, z1 + 0.24), (0.5, 6.6, 0.24), 'Brick', bevel=0.03)
    telhado(m, x0, x1, z0, z1, y + h, 2.4, 'RoofSlate', 0.5, 'z', 'Brick', falhas=((-1, 8, 12, 0.25, 0.85),), forro='WoodDark')
    letreiro(m, 'CASA DE BOMBAS', 0, y + 5.4, z1 + 0.38, 0, 0.44, 'EyeWhite', 'ClothNavy')
    laje(k, bx0 - 0.3, bx1 + 0.3, bz0 - 0.3, bz1 + 0.3, F, 0.3, 'Concrete')
    P = y - 0.02 - F
    for a, b, furos in (((bx1, bz0), (bx0, bz0), ()), ((bx0, bz0), (bx0, bz1), ()), ((bx1, bz1), (bx1, bz0), ())): parede(k, a, b, P, 0.3, furos, F, 'Concrete', 'Concrete', barra=('ToxicDark', 0.7, 'Concrete'), pontas=(0.0, 0.0))
    parede(k, (bx0 - 0.15, bz1), (bx1 + 0.15, bz1), P, 0.3, [(7.15, 3.0, 0, 3.0, 'vao')], F, 'Concrete', 'Concrete', barra=('ToxicDark', 0.7, 'Concrete'))
    escada_ate(k, bx1 - 1.3, bz1, 0, F, y, 2.3, 'MetalPlate', 'MetalPlateDark', (True, False))
    grade(k, (bx0, bz1 + 0.05), (bx1 - 2.5, bz1 + 0.05), y, 1.0, 'Hazard')
    grade(k, (bx0 - 0.05, bz0), (bx0 - 0.05, bz1), y, 1.0, 'Hazard')
    grade(k, (bx0, bz0 - 0.05), (bx1, bz0 - 0.05), y, 1.0, 'Hazard')
    grade(k, (bx1 + 0.05, bz0), (bx1 + 0.05, bz1), y, 1.0, 'Hazard')
    for i, x in enumerate((-5.0, -2.2)):
        with k.frame(x, F, -10.4):
            bloco(k, (-1.0, 0, -1.6), (1.0, 0.52, 1.6), 'ConcreteDark')
            k.tube((0, 1.1, -1.4), (0, 1.1, 0.4), 0.62, None, 16, ('LabTeal', 'LabTeal', 'Rust')[i], solid=True)
            k.tube((0, 1.1, 0.4), (0, 1.1, 0.9), 0.62, 0.3, 16, 'MetalPlateDark')
            for q in range(6): k.box((math.cos(q * math.pi / 3) * 0.64, 1.1 + math.sin(q * math.pi / 3) * 0.64, -0.5), (0.1, 0.1, 1.7), 'MetalPlateDark', (0, 0, q * 60))
            k.tube((0, 1.1, 1.2), (0, 1.1, 1.5), 0.85, None, 18, 'HullRed' if i < 2 else 'Rust')
            k.path([(0, 1.1, 1.4), (0, 1.1, 2.4), (0, 1.3, 2.9), (0, 2.2, 3.1), (0, 3.9, 3.1)], 0.36, 12, 'PlasterSky' if i < 2 else 'Rust')
            for yy in (2.4, 3.5): k.tube((0, yy, 3.1), (0, yy + 0.14, 3.1), 0.46, None, 12, 'MetalDark')
            k.solid(k.m, [(sx * 0.7, yy, zz) for sx in (-1, 1) for yy in (0, 1.9) for zz in (1.1, 3.4)])
    k.path([(-6.6, 0.0 - 0.6, -7.3), (-3.6, -0.6, -7.3), (-1.7, -0.6, -7.3)], 0.42, 12, 'PlasterSky')
    for x in (-5.0, -2.2): k.tube((x, -0.9, -7.3), (x, -0.6, -7.3), 0.4, None, 12, 'MetalDark')
    puddle(k, g, 0.6, -6.6, 1.3, 51, 0.04, y=F)
    luz(k, g, -5.6, y + h - 1.0, -9.0, 'Flash', 12, 1.8, 0.3)
    luz(k, g, 4.0, y + h - 1.0, -9.0, 'Flash', 12, 1.6, 0.75, 7)
    spot('luz', 0, F + 2.2, -8.0, 30, (11, 2.6, 2), 'ToxicLight')
    caixa(k, -6.2, -12.4, 45, F)
    sala(k, 0, -9.4, 12, 7, F, 4, 'Tools')
    console(k, g, -7.9, y, -3.2, 90, 3.0, 61, 'LabTeal', True, 0.6)
    caixa(k, 8.0, -14.0, -40, y)
    shelf(k, 8.3, y, -3.2, -90, 2.0, 2.0, seed=62)
    sala(k, 0, -3.2, 15, 3.4, y, 4, 'Tools')
    G = 3.0
    T = F + G
    laje(k, -4.4, 4.4, bz1 + 0.15, 11.2, F, 0.3, 'Concrete')
    laje(k, -4.6, 4.6, bz1 + 0.15, 11.4, T + 0.6, 0.6, 'ConcreteDark', teto='Concrete')
    for a, b in (((4.4, 11.0), (4.4, bz1)), ((-4.4, bz1), (-4.4, 11.0)), ((-4.4, 11.0), (4.4, 11.0))): parede(k, a, b, G, 0.3, (), F, 'Concrete', 'Concrete', barra=('ToxicDark', 0.5, 'Concrete'), pontas=(0, 0))
    for s in (-1, 1):
        for q, (r, yy, c) in enumerate(((0.42, 0.75, 'PlasterSky'), (0.28, 1.65, 'Hazard'), (0.2, 2.3, 'HullRed'))):
            xx = s * (4.1 - r)
            if s > 0 and q == 0: continue
            k.path([(xx, F + yy, bz1 + 0.3), (xx, F + yy, 3.0), (xx, F + yy, 10.7)], r, 12, c)
            for zz in (-3.4, 0.4, 4.2, 8.0): k.box((s * 4.05, F + yy, zz), (0.5, r * 2 + 0.16, 0.14), 'MetalDark')
    k.solid(Matrix(), [(x, yy, z) for x in (-4.2, -3.2) for yy in (F, F + 1.3) for z in (bz1 + 0.3, 10.7)])
    for zz in (-2.0, 3.0, 8.0): luz(k, g, 0, T - 0.03, zz, 'Red' if zz != 3.0 else 'ToxicLight', 7, 2.0, 0.4 if zz != 8.0 else 0.75, 4)
    for i in range(7):
        a = i * 0.93
        with k.frame(0.4 + math.cos(a) * 0.9, F - 0.05, 9.2 + math.sin(a) * 0.6, i * 50, (i * 37) % 40 - 20, (i * 53) % 40 - 20): acende(k, g, lambda q: (q.tube((0, 0, 0), (0, 0.7 + 0.35 * (i % 3), 0), 0.16, 0.12, 6, 'ToxicLight', smooth=False), q.tube((0, 0.7 + 0.35 * (i % 3), 0), (0, 1.1 + 0.4 * (i % 3), 0), 0.12, 0.01, 6, 'ToxicGlow', smooth=False)))
    caixa(k, 3.4, 9.6, 210, F, 'nucleo')
    caixa(k, 3.4, 0.6, -90, F)
    spot_at(k, 'covil', (0.4, F, 5.4))
    skeleton(k, 1.6, 6.6, 120, 'deitado', 'HazmatSuit', F, 65)
    skeleton(k, -2.0, 2.4, 20, 'deitado', 'LabWhite', F, 66)
    skull(k, 2.2, F + 0.02, 8.0, 40)
    sala(k, 0.6, 2.8, 5.6, 14, F, 6)
    spot('sombra', 0, F + 1.5, 2.8, 0, (9, 3.4, 16))
    spot('sombra', 0, F + 0.6, -9.3, 0, (14, 3.6, 8))
    toca(k, 1.0, -1.6, F)
    toca(k, -3.0, -12.2, F)
    for (tx, tz) in ((-14.0, 7.0), (14.0, 6.0)):
        n = 22
        aro = lambda yy, r: [(tx + math.cos(math.tau * i / n) * r, yy, tz + math.sin(math.tau * i / n) * r) for i in range(n)]
        m.rings([aro(-0.2, 3.9), aro(2.6, 3.9), aro(2.6, 3.5), aro(0.5, 3.5)], lambda i, s: 'ConcreteDark' if i == 0 and s % 4 == 0 else 'Concrete', (False, False), True)
        m.rise(m.rings([aro(1.7, 3.52), aro(1.7, 0.02)], 'IceDark' if tx < 0 else 'ToxicDark', (False, False)))
        for i in range(n):
            a0, a1 = math.tau * i / n, math.tau * (i + 1) / n
            m.solid(Matrix.Translation((tx, 0, tz)), [(math.cos(a) * r, yy, math.sin(a) * r) for a in (a0, a1) for r in (3.5, 3.9) for yy in (0, 2.6)])
        m.solid(Matrix(), aro(0.0, 3.6)[::2] + aro(1.66, 3.6)[::2])
        m.box((tx, 2.75, tz), (8.2, 0.12, 1.1), 'MetalPlate', solid=True)
        for s in (-1, 1): grade(m, (tx - 4.0, tz + s * 0.5), (tx + 4.0, tz + s * 0.5), 2.81, 0.95, 'MetalPlateDark')
        m.tube((tx, 1.7, tz), (tx, 3.3, tz), 0.22, None, 10, 'MetalPlateDark')
        escada_ate(k, tx + (3.95 if tx < 0 else -3.95), tz, -90 if tx < 0 else 90, 0, 2.81, 1.0, 'MetalPlate', 'MetalPlateDark')
        if tx > 0:
            acende(m, g, lambda q: q.rise([q.face(aro(1.73, 2.4)[::-1], 'ToxicGlow')]))
            spot('luz', tx, 3.2, tz, 15, (10, 2.2, 0.8), 'ToxicGlow')
    caixa(k, -16.6, 7.0, 90, 2.81)
    pipe(k, [(-10.2, 0.5, 6.0), (-7.8, 0.5, 4.0), (-7.8, 0.5, 0.0), (-9.4, 0.5, -2.4)], 0.3, 'PlasterSky', ice=True, seed=5)
    pipe(k, [(10.2, 0.5, 5.0), (8.0, 0.5, 3.0), (8.0, 0.5, -0.8)], 0.3, 'Rust', seed=6)
    for x, zz in ((-7.8, 3.0), (-7.8, 0.6), (8.0, 1.8)): k.box((x, 0.15, zz), (0.8, 0.4, 0.3), 'ConcreteDark', solid=True)
    carcaca(k, 5.0, 14.6, 118, 'caminhao', 'EyeWhite', seed=141)
    carcaca(k, -6.6, 14.6, 40, 'carro', 'ClothKhaki', seed=142, falta=((0, 1),))
    for i, (x, z) in enumerate(((-3.4, 1.2), (-4.1, 1.6), (4.6, 2.0), (12.4, -3.4), (13.0, -4.0))): barrel(k, x, z, i * 47, ('Hazard', 'Rust')[i % 2], i == 2)
    for x, z, a, c, s in ((1.4, 9.0, 30, 'HazmatSuit', 1), (-2.4, 5.0, 200, 'HazmatSuit', 2)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    neve(k, [(-13.6, -6.0, 2.4, 0.6), (13.4, -10.0, 2.4, 0.6), (0.0, 17.6, 2.0, 0.4)], 93)
    for i, (x, z, hh) in enumerate(((-17.8, -8.0, 8), (17.6, -13.0, 8.2), (-13.4, -16.4, 7.4), (12.6, 15.8, 7.4))): pinheiro(k, x, z, hh, 90 + i)
    for x, z in ((0, 6), (-6, 9), (7, 9), (12, -6), (-12, -10)): toca(k, x, z)
    toca(k, 0, -3.0, y)
    spot('marca', 0, 0, -8, 0, (18, 0, 14), 'Brick')
    for tx, tz, c in ((-14, 7, 'IceDark'), (14, 6, 'ToxicDark')): spot('marca', tx, 0, tz, 0, (7.8, 1, 7.8), c)
    assa(k, v, g, m)
    fecha('tundra_d_bombas', 'Casa de Bombas', 3)
    return [('geral', (23, 17, 26), (0, 1.5, -2), 23), ('frente', (1, 2.0, 21), (0, 3.4, -3), 18), ('salao', (7.8, 2.4, -2.4), (-4, -2.4, -11), 15, (-4, 5.4, -9), (3, 5, -9), (0, -2, -8)), ('fosso', (5.6, -2.8, -6.4), (-5, -3.4, -11), 15, (0, -1.6, -8), (0, 4, -9)), ('galeria', (0.6, -2.8, -4.6), (0.4, -3.4, 10), 16, (0, -2, -2), (0, -2, 3), (0, -2, 8)), ('tanque', (6.6, 4.0, 11.6), (14, 1.6, 5), 20)]
