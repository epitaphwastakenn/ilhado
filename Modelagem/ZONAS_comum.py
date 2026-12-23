import DEADZONE_ilha, DEADZONE_tundra
from ZONAS_kit import *


def torre_vigia(k, g, x, z, yaw=0, h=4.8, cor='WoodDark', metal='MetalPlateDark', telha='RoofSlate', aceso=True):
    with k.stand(x, z, yaw, 0.0):
        for sx in (-1, 1):
            for sz in (-3.2, -0.2): k.tube((sx * 1.55, -0.3, sz), (sx * 1.55, h + 2.5, sz), 0.09, None, 6, metal, solid=True)
        for q in range(2):
            y0, y1 = 0.2 + q * h / 2, (q + 1) * h / 2
            for sx in (-1, 1):
                k.tube((sx * 1.55, y0, -3.2), (sx * 1.55, y1, -0.2), 0.045, None, 5, metal)
            k.tube((-1.55, y0, -3.2), (1.55, y1, -3.2), 0.045, None, 5, metal)
        laje(k, -1.75, 1.75, -3.4, 0.0, h, 0.16, cor)
        fundo = escada_u(k, 0, 0, 0, 0.0, h, 1.05, 'MetalPlate', 'MetalPlateDark', metal)
        grade(k, (-1.7, -3.35), (1.7, -3.35), h, 1.0, metal, True, 'MetalPlate')
        for s in (-1, 1): grade(k, (s * 1.7, -3.35), (s * 1.7, -0.05), h, 1.0, metal, True, 'MetalPlate')
        grade(k, (-1.7, -0.05), (0.02, -0.05), h, 1.0, metal, True)
        k.rings([[(sx * 2.0, h + 2.45, -1.7 + sz * 2.0) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(sx * 0.12, h + 3.25, -1.7 + sz * 0.12) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]], telha)
        if aceso:
            k.tube((0, h + 1.0, -3.3), (0, h + 1.25, -3.3), 0.05, None, 6, metal)
            k.tube((0, h + 1.35, -3.0), (0, h + 1.3, -3.45), 0.2, 0.26, 10, 'MetalDark')
            acende(k, g, lambda q: q.tube((0, h + 1.3, -3.46), (0, h + 1.299, -3.48), 0.22, None, 10, 'Flash'))
            q = k.m @ Vector((0, h + 1.2, -3.9))
            spot('luz', q.x, q.y, q.z, 60, (15, 2.4, 1.4), 'Flash')
    return fundo


def container_sala(k, v, x, z, yaw=0, cor='LabWhite', y=0.0, comp=6.0, porta='frente', janelas=(), dentro='PlasterWhite', chao=None, furo_teto=None):
    base_y = 0.0
    with k.frame(x, y, z, yaw):
        w, h, t = 1.25, 2.6, 0.08
        laje(k, -w, w, -comp / 2, comp / 2, 0.16, 0.16, chao or 'PlankDark', lado='MetalDark')
        bloco(k, (-w, h, -comp / 2), (w, h + 0.1, comp / 2), cor, base_=dentro)
        for s in (-1, 1):
            furos = sorted([(c, l, lo, hi) for q, c, l, lo, hi in janelas if q == s] + ([(0.0, 1.15, 0.16, 2.25)] if porta == ('dir' if s > 0 else 'esq') else []))
            a, b = ((w - t / 2, comp / 2), (w - t / 2, -comp / 2)) if s > 0 else ((-w + t / 2, -comp / 2), (-w + t / 2, comp / 2))
            parede(k, a, b, h - 0.16, t, [((comp / 2 - c) if s > 0 else (comp / 2 + c), l, lo - 0.16, hi - 0.16, 'vao' if hi > 2.2 else 'janela') for c, l, lo, hi in furos], 0.16, cor, dentro, v=v, moldura='MetalDark')
            n = int(comp / 0.5)
            for i in range(n):
                u = -comp / 2 + 0.25 + i * 0.5
                if any(abs(u - c) < l / 2 + 0.16 for c, l, lo, hi in furos): continue
                k.box((s * (w + 0.02), 1.38, u), (0.05, 2.3, 0.2), cor)
        for s in (-1, 1):
            aberto = porta == ('frente' if s > 0 else 'fundo') or porta == 'dois'
            if not aberto: parede(k, (-w + t, s * (comp / 2 - t / 2)) if s > 0 else (w - t, s * (comp / 2 - t / 2)), (w - t, s * (comp / 2 - t / 2)) if s > 0 else (-w + t, s * (comp / 2 - t / 2)), h - 0.16, t, (), 0.16, cor, dentro)
            else:
                for q in (-1, 1):
                    with k.frame(q * w, 0.2, s * comp / 2, (q if s > 0 else 180 - q) * 0 + (q * 112 if s > 0 else -q * 112)): bloco(k, (min(0, -q * 1.18), 0, -0.035), (max(0, -q * 1.18), h - 0.26, 0.035), cor, solido=False)
        for sx in (-1, 1):
            for sz in (-1, 1): bloco(k, (sx * w - 0.05, 0, sz * (comp / 2 - 0.05) - 0.05), (sx * w + 0.05, h + 0.12, sz * (comp / 2 - 0.05) + 0.05), 'MetalDark', solido=False)


def barraca(k, x, z, yaw, w, d, h, cor, borda, fundo=True, rasgos=(), piso=None):
    n = 13
    with k.stand(x, z, yaw, 0.0, r=2.0):
        def arco(zz, r): return [(math.cos(math.pi * i / (n - 1)) * w / 2 * r, math.sin(math.pi * i / (n - 1)) ** 0.75 * h * r, zz) for i in range(n)]
        seg = max(4, round(d / 1.5))
        for s in range(seg):
            z0, z1 = -d / 2 + d * s / seg, -d / 2 + d * (s + 1) / seg
            a, b, c, e = arco(z0, 1), arco(z1, 1), arco(z0, 0.985), arco(z1, 0.985)
            for i in range(n - 1):
                if (s, i) in rasgos: continue
                color = borda if s in (0, seg - 1) or i in (0, n - 2) else cor
                k.face([a[i], a[i + 1], b[i + 1], b[i]], color, True)
                k.face([c[i], e[i], e[i + 1], c[i + 1]], 'PlasterWhite' if cor != 'ClothOlive' else 'ClothKhaki', True)
        for s in range(seg + 1): k.path(arco(-d / 2 + d * s / seg, 1.012), 0.05, 6, 'MetalPlate' if 0 < s < seg else borda)
        for s in range(seg):
            for i in (0, n - 1): k.path([arco(-d / 2 + d * s / seg, 0.99)[i], arco(-d / 2 + d * (s + 1) / seg, 0.99)[i]], 0.05, 5, borda)
        if fundo:
            for zz, flip_ in ((-d / 2 - 0.01, True), (-d / 2 + 0.02, False)):
                pts = arco(zz, 0.99)
                k.face(pts if not flip_ else pts[::-1], cor)
            k.solid(k.m, [(sx * w * 0.46, yy, -d / 2 + q) for sx in (-1, 1) for yy in (0, h * 0.75) for q in (-0.05, 0.05)])
        if piso: bloco(k, (-w / 2 + 0.25, -0.1, -d / 2 + 0.2), (w / 2 - 0.25, 0.05, d / 2 - 0.2), piso)
        for s in (-1, 1): k.solid(k.m, [(s * w / 2 * q, hh, zz) for q, hh in ((1.0, 0), (0.9, 0), (0.9, h * 0.62), (0.8, h * 0.62)) for zz in (-d / 2, d / 2)])
        for s in (-1, 1): k.solid(k.m, [(s * w / 2 * q, hh, zz) for q, hh in ((0.9, h * 0.6), (0.82, h * 0.58), (0.45, h * 0.98), (0.4, h * 0.92)) for zz in (-d / 2, d / 2)])
        k.solid(k.m, [(s * w / 2 * 0.46, hh, zz) for s in (-1, 1) for hh in (h * 0.95, h * 1.02) for zz in (-d / 2, d / 2)])


def portaria(nome):
    p = comeca(nome)
    k, v, g = Kit('malha;posto'), Kit('vidro;posto'), Kit('brilho;posto')
    m = Kit('malha;marco')
    fora, metal, aviso = p['fora'], p['metal'], p['aviso']
    casa(k, v, -16, -7, 1.5, 9.5, 2.9, 0.14, frente=[(2.2, 1.5, 0.95, 2.1, 'janela'), (6.8, 1.5, 0.95, 2.1, 'grade')], dir_=[(4.6, 1.2, 0.0, 2.15, 'porta'), (1.9, 1.6, 0.95, 2.1, 'janela')], esq=[(4, 1.4, 1.1, 2.1, 'tabua')], fora=fora, dentro=p['dentro'], barra=(p['faixa'], 1.0, p['faixa']), moldura='MetalPlateDark')
    laje(k, -16.3, -6.7, 1.2, 9.8, 0.14, 0.4, 'FloorTile', lado='ConcreteDark')
    laje(k, -16.4, -6.6, 1.1, 9.9, 3.22, 0.2, 'ConcreteDark', teto='PlasterWhite')
    parapeito(k, -16.2, -6.8, 1.3, 9.7, 3.22, 0.55, fora, vaos=('tras',))
    parede(k, (-11.5, 1.5), (-11.5, 9.5), 2.9, 0.14, [(6.4, 1.1, 0, 2.1, 'vao')], 0.14, p['dentro'], p['dentro'], pontas=(-0.12, -0.12))
    escada_ate(k, -11.2, 1.1, 0, 0.0, 3.22, 1.2, 'MetalPlate', 'MetalPlateDark')
    sandbags(k, (-15.6, 9.2), (-11.4, 9.2), 3, y=3.22)
    caixa(k, -14.6, 3.0, 40, 3.22)
    sala(k, -11.6, 5.4, 7.5, 6, 3.22, 3, 'Military')
    console(k, g, -8.6, 0.14, 8.7, 180, 2.6, 5, 'MetalPlate', False, 0.4)
    chair(k, -8.6, 0.14, 7.5, 0)
    table(k, -10.4, 0.14, 3.0, 90, 1.6, 0.7, color='WoodLight', loot=0.2)
    locker_row(k, -15.6, 0.14, 3.2, 90, 5, metal, True, 4)
    shelf(k, -11.85, 0.14, 4.6, -90, 1.9, 2.0, seed=9)
    caixa(k, -14.8, 8.3, 140, 0.14)
    sala(k, -13.8, 5.5, 4, 7, 0.14, 4, 'Military')
    sala(k, -9.2, 5.5, 4, 7, 0.14, 4)
    luz(k, g, -13.8, 2.95, 5.5, 'Flash', 7, 1.8, 0.7, 7)
    luz(k, g, -9.2, 2.95, 5.5, 'Flash', 7, 1.6, 0.2)
    papeis(k, -9.6, 5.2, 1.6, 10, 0.14, 3)
    for i in range(7):
        z = 4.4 - i * 1.5
        arco = lambda r, zz=z: [(math.cos(math.pi * q / 10) * 3.1 * r, math.sin(math.pi * q / 10) ** 0.7 * 3.7 * r, zz) for q in range(11)]
        k.path(arco(1), 0.07, 6, aviso if i % 2 == 0 else 'MetalLight')
        for s in (-1, 1): k.box((s * 3.1, 0.06, z), (0.4, 0.14, 0.4), 'MetalDark', bevel=0.02)
        k.solid(k.m, [(sx * 3.1 + q * 0.09, yy, z + zz) for sx in (-1,) for q in (-1, 1) for yy in (0, 1.6) for zz in (-0.09, 0.09)])
        k.solid(k.m, [(3.1 + q * 0.09, yy, z + zz) for q in (-1, 1) for yy in (0, 1.6) for zz in (-0.09, 0.09)])
        if i == 6: continue
        a, b, c, d = arco(0.99), arco(0.99, z - 1.5), arco(0.975), arco(0.975, z - 1.5)
        for q in range(10):
            if (i, q) in ((1, 7), (1, 8), (3, 2), (4, 2), (4, 3), (4, 6), (5, 8)): continue
            k.face([a[q], b[q], b[q + 1], a[q + 1]], 'LabWhite', True)
            k.face([c[q], c[q + 1], d[q + 1], d[q]], 'PlasterWhite', True)
        if i in (1, 3): k.tube((-2.2, 3.05, z - 0.7), (2.2, 3.05, z - 0.7), 0.04, None, 6, 'MetalLight')
    for i in range(9):
        if i in (3, 4, 5): continue
        alto = math.sin(math.acos(min(0.98, abs(-2.6 + i * 0.65) / 3.1))) ** 0.7 * 3.7
        with k.frame(-2.6 + i * 0.65, 0, 4.42): k.box((0, 0.35 + alto / 2, 0), (0.5, alto - 0.62, 0.02), 'PlasterSky')
    luz(k, g, 0, 3.35, 0.0, 'ToxicLight', 9, 2.0, 0.65, 6)
    portal_z = 13.4
    for s in (-1, 1): m.box((s * 4.6, 2.9, portal_z), (0.6, 5.8, 0.6), 'ConcreteDark', bevel=0.06, solid=True)
    m.box((0, 5.6, portal_z), (10.4, 0.9, 0.5), metal, bevel=0.05, solid=True)
    letreiro(m, 'QUARENTENA', 0, 5.33, portal_z + 0.26, 0, 0.55, 'EyeWhite')
    for s in (-1, 1):
        with m.frame(s * 4.6, 4.4, portal_z + 0.31): trefoil(m, 0.28, aviso)
    acende(m, g, lambda q: [q.blob((s * 4.6, 5.95, portal_z), 0.16, 'Red', 1) for s in (-1, 1)])
    with k.stand(-4.0, portal_z - 0.9, 0, 0.1):
        k.box((0, 0.6, 0), (0.42, 1.2, 0.42), aviso, bevel=0.03, solid=True)
        with k.frame(0, 1.05, 0.26, 0, 0, 52):
            for i in range(9): k.box((0.35 + i * 0.68, 0, 0), (0.68, 0.13, 0.07), 'HullRed' if i % 2 else 'Airliner')
    for x, z, yaw in ((5.3, 11.6, 84), (-5.2, 17.0, 10), (3.6, 19.8, -12), (-3.9, -8.2, 14), (4.4, -11.0, -8), (7.6, 14.0, 4)): jersey(k, x, z, yaw)
    container_sala(k, v, 11.2, 6.0, 90, metal, 0.0, 6.0, 'esq', [(-1, -2.0, 1.1, 1.0, 1.9)])
    container_sala(k, v, 11.2, 2.6, 90, 'LabWhite', 0.0, 6.0, 'dir', [(1, 1.9, 1.1, 1.0, 1.9)])
    container_sala(k, v, 11.8, 4.7, 90, aviso, 2.72, 6.0, 'dir', [(-1, 1.9, 1.2, 1.0, 1.9)])
    laje(k, 8.3, 14.9, -0.1, 1.33, 2.8, 0.1, 'MetalPlate')
    for q in (8.5, 11.6, 14.7): k.tube((q, 0, 0.0), (q, 2.7, 0.0), 0.06, None, 6, 'MetalPlateDark', solid=True)
    grade(k, (8.35, -0.05), (14.85, -0.05), 2.8)
    grade(k, (14.85, -0.05), (14.85, 1.3), 2.8)
    laje(k, 8.0, 14.6, 1.33, 3.4, 2.8, 0.09, 'MetalPlate')
    escada(k, 7.72, -4.4, 0, 0.0, 2.8, 1.1, 'MetalPlate', 'MetalPlateDark')
    laje(k, 7.1, 8.35, -0.38, 1.33, 2.8, 0.1, 'MetalPlate')
    grade(k, (7.15, -0.3), (7.15, 1.28), 2.8)
    grade(k, (7.15, 1.28), (8.0, 1.28), 2.8)
    table(k, 13.2, 0.16, 6.55, 0, 1.6, 0.6, loot=0.0)
    shelf(k, 9.2, 0.16, 5.12, 0, 1.4, 1.9, seed=12)
    caixa(k, 13.5, 5.4, -90, 0.16)
    sala(k, 11.2, 6.0, 5.2, 2.0, 0.16, 4)
    cama(k, 9.4, 2.9, 90, 0.16, 'ClothOlive')
    armario(k, 13.7, 2.9, -90, 0.16, 1.0, 1.9, 0.5, 'MetalPlateDark', 'MetalPlate')
    sala(k, 11.2, 2.6, 5.2, 2.0, 0.16, 3, 'Military')
    cama(k, 13.8, 5.2, 90, 2.88, 'ClothOlive')
    caixa(k, 10.0, 5.3, 180, 2.88)
    sala(k, 11.8, 4.7, 5.2, 2.0, 2.88, 3)
    luz(k, g, 11.2, 2.52, 6.0, 'Flash', 6, 1.4, 0.3)
    luz(k, g, 11.8, 5.24, 4.7, 'Flash', 6, 1.4, 0.75, 7)
    torre_vigia(k, g, -10.0, 17.8, 160, 4.8)
    caixa(k, -9.3, 20.0, 160, 4.8, 'maleta')
    v2 = Kit('vidro;onibus')
    onibus(k, v2, 9.6, 17.4, 96, 'PlasterOchre', 'Airliner', seed=3)
    carcaca(k, -2.0, 21.0, 172, 'carro', 'ClothBlue', seed=2, falta=((0, 1),), batida=0.5)
    carcaca(k, 2.3, 16.2, 186, 'picape', 'ClothWhite', seed=5, batida=-0.4)
    ambulancia(k, -8.6, -9.0, 24, 4)
    carcaca(k, 9.4, -9.4, 156, 'jipe', metal if metal != 'Sandstone' else 'ClothKhaki', seed=6, falta=((1, -1),))
    generator(k, 16.2, 8.6, 24)
    cable(k, [(15.8, 0.4, 8.2), (15.0, 0.05, 7.6), (14.3, 0.3, 6.6)], 0.03)
    mast(k, g, 5.6, 9.6, 200, 6.2, 0)
    mast(k, g, -6.2, -5.4, 30, 6.0, 9, False)
    q = Vector((5.6, 5.9, 9.2))
    spot('luz', q.x, q.y, q.z, 70, (16, 2.6, 2.0), 'Flash')
    sandbags(k, (4.6, 8.4), (8.0, 8.0), 4)
    sandbags(k, (-6.4, 11.6), (-9.6, 12.0), 4)
    tires(k, 16.4, 0.2, 3, 4)
    barrel(k, 16.0, -2.6, 20)
    barrel(k, 15.2, -3.0, 80, 'Rust')
    barrel(k, 17.2, -1.6, 30, 'Hazard', True)
    for i in range(3): corpo_saco(k, -15.6 + i * 1.0, -3.4 + 0.2 * (i % 2), 4 * i, 0.0)
    skeleton(k, 1.9, 9.4, 40, 'deitado', 'HazmatSuit', seed=3)
    skeleton(k, -6.2, 3.2, 90, 'sentado', 'ClothOlive', seed=5, helmet='ClothOlive')
    skeleton(k, 4.9, -6.6, 200, 'deitado', 'ClothBlue', seed=8)
    for i, (x, z) in enumerate(((3.4, 14.6), (-2.8, 11.4), (0.6, 18.6), (12.6, 13.4), (-3.4, 23.2))): suitcase(k, x, z, i * 70, ('ClothRed', 'Leather', 'ClothNavy', 'ClothGreen', 'ClothGray')[i], i % 2 == 0, i == 1)
    for i, (x, z) in enumerate(((-18, 14), (18, 12), (-17.6, -6), (19, 4), (6.5, -14), (-13, -14), (14, -14))): capim(k, x, z, 6, i)
    for x, z, yaw in ((-5.4, 23.4, 4), (5.4, 23.4, -4)): sign(k, x, z, yaw, 'placa')
    for x, z in ((-12, -6), (12, -6), (0, -14), (-18, 8), (17, 14), (6, 20)): toca(k, x, z)
    spot('marca', -11.5, 0, 5.5, 0, (9.4, 0, 8.6), 'ConcreteDark')
    spot('marca', 11.4, 0, 4.4, 90, (5.4, 0, 6.2), metal)
    spot('marca', 0, 0, 0, 0, (6.2, 0, 9.5), 'LabWhite')
    assa(k, v, g, m, v2)
    fecha(nome + '_d_portaria', 'Posto de Quarentena', 0, True)
    return [('geral', (22, 16, 30), (-1, 1.5, 3), 24), ('estrada', (0.6, 2.0, 27), (0, 2.4, 0), 22), ('tras', (-16, 10, -20), (2, 1.5, 4), 24), ('sala', (-8.0, 1.8, 2.2), (-13, 1.0, 8), 16, (-9.2, 2.6, 5.5), (-13.8, 2.6, 5.5))]
