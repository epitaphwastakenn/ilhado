import sys
from ZM_ilha_terreo import *
from ZM_ilha_fora import *


def abre_lugar():
    comeca('ilha')
    Kit.pecas.clear()
    m, g, v, c = Kit('malha;moveis'), Kit('brilho;luzes'), Kit('vidro;janelas'), Kit('cristal;c')
    usar(m, g, v, c)
    return Obra(24.0, -6.0, 30.0), m, g, v, c


def pele(o, k):
    o.monta()
    for nome in o.grupos(): o.pele(k, nome)
    for nome in o.fachadas(): o.pele(k, nome, True)
    o.colisores()


def janelas_de(o, k, v, cor='WoodDark'):
    for i, p in enumerate(o.janelas):
        rng = random.Random(i + 5)
        w, h = p['larg'], p['alt']
        with k.frame(p['x'], p['y'], p['z'], 0 if p['eixo'] == 'x' else 90):
            e = p['esp'] + 0.08
            for s in (-1, 1): k.box((s * (w / 2 + 0.02), h / 2, 0), (0.1, h - 0.06, e), cor, bevel=0.012)
            k.box((0, h + 0.02, 0), (w + 0.14, 0.1, e + 0.01), cor, bevel=0.012)
            k.box((0, -0.02, 0), (w + 0.2, 0.1, e + 0.08), cor, bevel=0.012)
            k.box((0, h / 2, 0), (0.045, h - 0.06, 0.05), cor)
            k.box((0, h * 0.55, 0), (w - 0.06, 0.045, 0.045), cor)
            k.solid(k.m, [(x, y, z) for x in (-w / 2, w / 2) for y in (0, h) for z in (-0.04, 0.04)])
            v.push(k.m)
            for s in (-1, 1):
                for a, b in ((0.03, h * 0.53), (h * 0.57, h - 0.03)):
                    if rng.random() < 0.35: continue
                    x0, x1 = (0.03, w / 2 - 0.03) if s > 0 else (-w / 2 + 0.03, -0.03)
                    v.face([(x0, a, 0), (x1, a, 0), (x1, b, 0), (x0, b, 0)], 'Glass', False, True)
            v.stack.pop()


def fecha_lugar(kits_, nome, titulo, perigo, portao=False):
    assa(*kits_)
    print('TRIANGULOS', nome, sum(len(p.vertices) - 2 for ob in bpy.context.scene.objects if ob.type == 'MESH' and not ob.name.startswith('solido') for p in ob.data.polygons), 'SOLIDOS', len(Kit.solids))
    fecha('ilha_d_' + nome, titulo, perigo, portao, 13)


def telhado_(k, x0, x1, z0, z1, y, alto, cor, cor2, beiral=0.5, eixo='z', esp=0.14, falhas=()):
    meio, meia = (x0 + x1) / 2, (x1 - x0) / 2 + beiral
    if eixo == 'x': meio, meia = (z0 + z1) / 2, (z1 - z0) / 2 + beiral
    a0, a1 = (z0 - beiral, z1 + beiral) if eixo == 'z' else (x0 - beiral, x1 + beiral)
    sobe = alto * meia / (meia - beiral)
    ponto = lambda s, q, h, t: (meio + s * meia * q, y + alto - sobe * q + h, t) if eixo == 'z' else (t, y + alto - sobe * q + h, meio + s * meia * q)
    n = max(3, round((a1 - a0) / 0.9))
    for s in (-1, 1):
        for i in range(n):
            t0_, t1_ = a0 + (a1 - a0) * i / n, a0 + (a1 - a0) * (i + 1) / n
            partes = [(0.0, 1.0)]
            for fs, fi, q0, q1 in falhas:
                if fs == s and fi == i: partes = [p for p in ((0.0, q0), (q1, 1.0)) if p[1] - p[0] > 0.02]
            for q0, q1 in partes:
                pts = [ponto(s, q, h, t) for q in (q0, q1) for h in (0.0, esp) for t in (t0_, t1_)]
                k.hull(pts, cor2)
                k.solid(k.m, pts)
                m = 5
                for j in range(m):
                    a, b = q0 + (q1 - q0) * j / m, q0 + (q1 - q0) * (j + 1) / m
                    k.hull([ponto(s, q, h, t) for q, hs in ((a, (esp + 0.002, esp + 0.02)), (b, (esp + 0.002, esp + 0.07))) for h in hs for t in (t0_ + 0.02, t1_ - 0.02)], cor)
        for t in (a0 + 0.06, a1 - 0.06): k.hull([ponto(s, q, h, t + d) for q in (0.0, 1.0) for h in (-0.16, 0.0) for d in (-0.05, 0.05)], 'WoodDark')
    k.hull([(meio + d, y + alto + h, t) if eixo == 'z' else (t, y + alto + h, meio + d) for d, h in ((-0.2, 0.06), (0.2, 0.06), (0.0, 0.3)) for t in (a0 - 0.03, a1 + 0.03)], cor)


def oitao(k, x0, x1, z, esp, y, alto, cor, eixo='z'):
    pts = [(x, h, z + d) for x, h in ((x0, y), (x1, y), ((x0 + x1) / 2, y + alto)) for d in (0, esp)] if eixo == 'z' else [(z + d, h, x) for x, h in ((x0, y), (x1, y), ((x0 + x1) / 2, y + alto)) for d in (0, esp)]
    k.hull(pts, cor, solid=True)


def banco_igreja(k, x, y, z, yaw, w=2.2):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.44, 0.02), (w, 0.06, 0.4), 'WoodLight', bevel=0.012)
        k.box((0, 0.78, -0.23), (w, 0.5, 0.05), 'WoodLight', (0, -8, 0), 0.012)
        for s in (-1, 1): k.hull([(s * (w / 2 - 0.02) + q * 0.035, h, d) for q in (-1, 1) for h, d in ((0, -0.26), (0, 0.24), (0.5, 0.24), (1.08, -0.24), (1.08, -0.32))], 'WoodDark')
        k.solid(k.m, [(sx * w / 2, h, d) for sx in (-1, 1) for h, d in ((0, 0.24), (0, -0.3), (0.48, 0.24), (1.06, -0.3))])


def barquinho(k, x, y, z, yaw, s=0.5, cor='TimberRed'):
    with k.frame(x, y, z, yaw, 0, 0, s):
        k.rings([[(sx * w, h, zz) for sx, w, h in ((-1, w0, 0.3), (-1, w0 * 0.7, 0.08), (0, 0, 0.0), (1, w0 * 0.7, 0.08), (1, w0, 0.3))] for zz, w0 in ((-0.6, 0.12), (-0.3, 0.2), (0.1, 0.22), (0.45, 0.13), (0.68, 0.015))], cor, (True, True))
        k.tube((0, 0.28, 0.05), (0, 1.0, 0.05), 0.012, None, 5, 'WoodLight')
        k.face([(0.004, 0.36, 0.07), (0.004, 0.95, 0.07), (0.004, 0.36, 0.5)], 'EyeWhite', False, True)


def lapide(k, x, z, yaw, seed=1):
    rng = random.Random(seed)
    y = grid_ground(x, z)
    with k.frame(x, y, z, yaw, rng.uniform(-5, 5), rng.uniform(-4, 4)):
        q = rng.random()
        if q < 0.6:
            w = rng.uniform(0.26, 0.34)
            k.rings([[(-w, -0.2, d), (w, -0.2, d), (w, 0.62, d), (w * 0.72, 0.84, d), (0, 0.94, d), (-w * 0.72, 0.84, d), (-w, 0.62, d)] for d in (-0.07, 0.07)], rng.choice(('StoneBlock', 'StoneBlockDark', 'RockMid')))
            for i in range(3): k.box((0, 0.58 - i * 0.1, 0.075), (0.3 - 0.06 * i, 0.025, 0.012), 'ConcreteDark')
        else:
            k.box((0, 0.42, 0), (0.1, 1.2, 0.1), 'WoodDark', bevel=0.012)
            k.box((0, 0.66, 0), (0.62, 0.1, 0.08), 'WoodDark', bevel=0.012)
        k.solid(k.m, [(sx * 0.3, h, sz * 0.08) for sx in (-1, 1) for h in (0, 0.9) for sz in (-1, 1)])
    with k.frame(x, y, z, yaw): k.blob((0, -0.02, 1.0), (0.42, 0.14, 0.85), 'Mud', 1, 0.08, seed, True, False, 0.7, 0.0)


def capela():
    o, m, g, v, c = abre_lugar()
    k = Kit('malha;casa')
    y = 0.36
    madeira = estilo('PlankDark', 'PlasterCream', 'PlankDark', 'WoodLight', 1.0, 'WoodDark')
    caiado = dict(piso='StoneBlock', teto='StoneBlock', faixas=[(0.95, 'StoneBlock'), (99, 'PlasterWhite')], xadrez=None)
    o.massa('nave', -3.7, 3.7, -0.4, 4.3, -11.0, 0.4, caiado)
    o.massa('torre', -1.7, 1.7, -0.4, 7.6, 0.4, 3.6, caiado)
    o.sala('nave_i', -3.4, 3.4, -10.7, 0.1, y, 4.3, madeira)
    o.poe(fora, '', -3.4, 3.4, 4.2, 4.3, -10.7, 0.1)
    o.sala('torre_i', -1.4, 1.4, 0.7, 3.3, y, 4.4, madeira)
    o.sala('sino', -1.4, 1.4, 0.7, 3.3, 4.7, 7.3, madeira)
    p = o.porta('torre_i', 0, 3.45, 'x', 1.7, y, 2.6)
    o.porta('nave_i', 0, 0.4, 'x', 1.9, y, 2.7)
    for z in (-2.4, -5.3, -8.2):
        for s in (-1, 1): o.janela('nave_i', s * 3.55, z, 'z', 0.95, y + 1.2, 1.9)
    for x, z, eixo in ((0, 3.45, 'x'), (0, 0.55, 'x'), (-1.55, 2.0, 'z'), (1.55, 2.0, 'z')): o.abre('sino', x, z, eixo, 1.3, 5.3, 1.7)
    o.bloco(-3.4, 1.2, -10.7, -8.6, y, y + 0.2, 'StoneBlock', 'nave_i', 'Marble')
    for i in range(3): o.massa('adro', -1.7, 1.7, -0.4, 0.09 + 0.09 * i, 3.6, 4.7 - 0.3 * i, dict(piso='StoneBlock', teto='StoneBlock', faixas=[(99, 'StoneBlockDark')], xadrez=None))
    pele(o, k)
    for q in o.portas: moldura(k, q, 'WoodDark', 0.12)
    janelas_de(o, k, v)
    oitao(k, -3.7, 3.7, 0.1, 0.3, 4.3, 2.6, 'PlasterWhite')
    oitao(k, -3.7, 3.7, -11.0, 0.3, 4.3, 2.6, 'PlasterWhite')
    telhado_(k, -3.7, 3.7, -11.0, 0.1, 4.3, 2.6, 'RoofTileDark', 'PlankDark', falhas=((1, 5, 0.3, 0.72), (1, 6, 0.2, 0.8), (-1, 9, 0.55, 0.85)))
    for z in (-9.6, -7.4, -5.2, -3.0, -0.9): viga_madeira(k, z)
    k.rings([[(sx * r, h, 2.0 + sz * r) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for h, r in ((7.6, 1.95), (7.76, 1.95), (10.6, 0.06))], 'RoofTileDark')
    k.box((0, 11.05, 2.0), (0.1, 1.2, 0.1), 'WoodDark', bevel=0.012)
    k.box((0, 11.25, 2.0), (0.66, 0.1, 0.09), 'WoodDark', bevel=0.012)
    torno_y(k, [(0.08, 6.75), (0.24, 6.68), (0.3, 6.35), (0.4, 6.1), (0.46, 6.02), (0.4, 6.02), (0.26, 6.3), (0.18, 6.6)], 'Brass', 16, 0, 2.0)
    k.tube((-1.42, 6.82, 2.0), (1.42, 6.82, 2.0), 0.06, None, 8, 'WoodDark')
    for i, z in enumerate((-1.6, -2.9, -4.2, -5.5, -6.8)):
        for s in (-1, 1):
            if (i, s) in ((3, 1), (0, -1)): continue
            banco_igreja(m, s * 2.05, y, z, 180 + (0, 3, -2, 0, 5)[i] * s, 2.3)
    m.box((-0.2, y + 0.2 + 0.5, -9.7), (2.0, 1.0, 0.8), 'Marble', bevel=0.03, solid=True)
    m.box((-0.2, y + 1.225, -9.7), (2.3, 0.05, 1.0), 'ClothWhite', bevel=0.01)
    with m.frame(-0.2, y + 2.55, -10.55, 0, 0, 0, 2.2): roda_leme(m, 0, 0, 0)
    for i, x in enumerate((-1.1, -0.75, 0.3, 0.65)): vela(m, g, x, y + 1.252, -9.7 + 0.12 * (i % 2), 0.16 + 0.05 * (i % 3))
    for i in range(9):
        vela(m, g, 2.0 + (i % 3) * 0.32, y, -10.2 + (i // 3) * 0.34, 0.1 + 0.05 * ((i * 7) % 4))
    for i, (x, z, h) in enumerate(((-2.2, -3.0, 3.2), (1.5, -3.0, 3.4), (-1.2, -5.2, 3.1), (2.3, -5.2, 3.3), (0.5, -7.4, 3.5), (-2.4, -7.4, 3.4), (0.7, -0.9, 3.5))):
        barquinho(m, x, y + h - 0.75, z, 40 * i, 0.62, ('TimberRed', 'AirlinerTeal', 'ClothNavy', 'PaintGreen')[i % 4])
        for d in (-0.3, 0.3): m.tube((x + math.sin(math.radians(40 * i)) * d, y + h - 0.6, z + math.cos(math.radians(40 * i)) * d), (x, 4.42, z), 0.005, None, 3, 'Rope', (False, False))
    quadro_avisos(3.4, y + 1.75, -0.95, 270, 5, w=1.1, titulo='VOLTAMOS', n=7)
    encosta(esqueleto, -3.4, y, -7.9, 90, 7, pose='encostado', roupa='operario')
    esqueleto(1.4, y, -7.6, 160, 9, roupa='operario')
    rng = random.Random(6)
    for r in range(4):
        for q in range(2):
            for s in (-1, 1):
                if (r, q, s) in ((1, 0, 1), (3, 1, -1)): continue
                lapide(m, s * (6.0 + q * 2.4 + rng.uniform(-0.2, 0.2)), 1.2 - r * 2.9 + rng.uniform(-0.2, 0.2), rng.uniform(-6, 6), r * 4 + q * 2 + s + 3)
    for x, z, i in ((-9.6, 6.0, 1), (9.4, 5.2, 2), (-4.9, 6.4, 3), (5.4, -10.6, 4), (-7.8, -10.0, 5)): capim(m, x, z, 6, i)
    with m.frame(7.8, grid_ground(7.8, 6.6), 6.6, 30): dead_tree(m, 0, 0, 5.6, 6, 40, seed=4)
    spot('caixa', -2.94, y + 0.21, -9.4, 90, tag='maleta')
    spot('caixa', -2.6, y + 0.01, -0.45, 180, tag='maleta')
    spot('sala', 0, y, -5, 0, (6, 4, 9), 'Church')
    spot('toca', 0, y, -4.8, 0, (1.0, 1, 0), 'zumbi')
    spot('toca', -7.4, 0.05, -4, 0, (2, 2, 0), 'zumbi')
    spot('luz', -0.2, y + 2.2, -9.2, 30, (8, 2.2, 3), 'Fire')
    spot('luz', 2.2, y + 1.4, -9.4, 40, (5, 1.6, 4), 'Fire')
    spot('luz', 0, 6.4, 2.0, 20, (6, 1.4, 1), 'Fire')
    spot('vista', 0, 1.9, 9.5, 180)
    spot('marca', 0, 0, -4, 0, (8, 0, 14), 'PlasterWhite')
    fecha_lugar((k, m, g, v), 'capela', 'Capela dos Que Voltam', 1)
    return [('capela_frente', (4.5, 1.9, 11), (0, 3.2, 0), 18), ('capela_geral', (14, 9, 13), (0, 2, -3), 24), ('capela_dentro', (0.3, 2.0, -0.4), (-0.4, 1.5, -10), 15), ('capela_volta', (-0.8, 2.1, -8.6), (0.6, 1.8, 1), 15)]


def viga_madeira(k, z):
    k.box((0, 4.42, z), (7.2, 0.2, 0.18), 'WoodDark')
    k.box((0, 5.4, z), (0.14, 1.76, 0.14), 'WoodDark')
    for s in (-1, 1): k.tube((s * 1.9, 4.5, z), (0.0, 5.6, z), 0.06, None, 6, 'WoodDark')


def traineira(k, g, v, m, x, y, z, yaw, tomba=5, cor='AirlinerTeal', baixo='HullRed', nome='VOLTA CERTA'):
    with k.frame(x, y, z, yaw, 0, tomba):
        n = 15
        def corte(t, e=0.0):
            z_ = -5.4 + 10.8 * t
            w = 1.95 * min(1.0, (0.62 + t * 1.3)) * (1 - max(0, (t - 0.55) / 0.45) ** 2.2) + 0.03 - e
            fundo_ = 0.0 + 1.35 * max(0, (t - 0.72) / 0.28) ** 2 + e
            borda_ = 2.15 + 0.75 * max(0, t - 0.4) ** 1.6 * 2 + 0.12 * (1 - t)
            w = max(w, 0.03)
            return [(-w, borda_, z_), (-w * 0.98, 1.35, z_), (-w * 0.82, 0.62 + fundo_ * 0.5, z_), (-w * 0.34, fundo_ + 0.1, z_), (0, fundo_, z_), (w * 0.34, fundo_ + 0.1, z_), (w * 0.82, 0.62 + fundo_ * 0.5, z_), (w * 0.98, 1.35, z_), (w, borda_, z_)]
        buraco_ = lambda i, j: i in (8, 9) and j == 7
        for e, dentro_ in ((0.0, False), (0.07, True)):
            sec = [corte(i / (n - 1), e) for i in range(n)]
            for i in range(n - 1):
                for j in range(8):
                    if buraco_(i, j): continue
                    a, b, c_, d = sec[i][j], sec[i][j + 1], sec[i + 1][j + 1], sec[i + 1][j]
                    cor_ = 'PlankDark' if dentro_ else (baixo if j in (2, 3, 4, 5) else cor)
                    f = k.face([a, b, c_, d], cor_, True)
                    f.normal_update()
                    alvo = f.calc_center_median() - k.m @ Vector((0, 1.4, (a[2] + c_[2]) / 2))
                    if (f.normal.dot(alvo) < 0) != dentro_: f.normal_flip()
            p = sec[0]
            f = k.face(p, 'PlankDark' if dentro_ else cor)
            f.normal_update()
            if (f.normal.dot(k.m.to_3x3() @ Vector((0, 0, -1))) < 0) != dentro_: f.normal_flip()
        sec, den = [corte(i / (n - 1)) for i in range(n)], [corte(i / (n - 1), 0.07) for i in range(n)]
        for (i0, j0), (i1, j1) in (((8, 7), (8, 8)), ((10, 7), (10, 8)), ((8, 7), (9, 7)), ((9, 7), (10, 7))): k.face([sec[i0][j0], sec[i1][j1], den[i1][j1], den[i0][j0]], 'WoodDark', False, True)
        for i in range(n - 1):
            for j in range(8):
                if buraco_(i, j): continue
                pts = [Vector(q) for q in (sec[i][j], sec[i][j + 1], sec[i + 1][j + 1], sec[i + 1][j])]
                c0 = Vector((0, 1.4, (pts[0].z + pts[2].z) / 2))
                k.solid(k.m, pts + [q + (c0 - q).normalized() * 0.12 for q in pts])
        k.solid(k.m, [Vector(q) for q in sec[0]] + [Vector(q) + Vector((0, 0, 0.12)) for q in sec[0]])
        for j, faixa_ in ((0, sec), (8, sec[:9]), (8, sec[10:])): k.path([(q[j][0], q[j][1] + 0.05, q[j][2]) for q in faixa_], 0.06, 7, 'WoodDark')
        conves = lambda t: 1.62 + 0.5 * max(0, t - 0.6)
        for i in range(n - 2):
            t0_, t1_ = max(0.012, i / (n - 1)), (i + 1) / (n - 1)
            if i in (6, 7): continue
            a, b = corte(t0_, 0.05), corte(t1_, 0.05)
            pts = [(-a[7][0] * 0.99, conves(t0_), a[0][2]), (a[7][0] * 0.99, conves(t0_), a[0][2]), (b[7][0] * 0.99, conves(t1_), b[0][2]), (-b[7][0] * 0.99, conves(t1_), b[0][2])]
            k.hull([(q[0], q[1] - d, q[2]) for q in pts for d in (0, 0.07)], 'PlankLight', solid=True)
        for s in (-1, 1):
            a, b, d = corte(6 / 14, 0.05), corte(8 / 14, 0.05), corte(7 / 14, 0.05)
            k.hull([(s * w, 1.62 - q, zz) for zz, w1 in ((a[0][2], a[7][0] * 0.99), (d[0][2], d[7][0] * 0.99), (b[0][2], b[7][0] * 0.99)) for w in (0.62, w1) for q in (0, 0.07)], 'PlankLight', solid=True)
        for lo, hi in (((-0.7, 1.62, -0.86), (-0.62, 1.84, 0.86)), ((0.62, 1.62, -0.86), (0.7, 1.84, 0.86)), ((-0.62, 1.62, -0.86), (0.62, 1.84, -0.78)), ((-0.62, 1.62, 0.78), (0.62, 1.84, 0.86))): bloco(k, lo, hi, 'WoodDark')
        bloco(k, (-0.62, 1.7, -0.78), (0.62, 1.78, 0.78), 'PlankDark')
        for q in range(3): k.box((-0.42 + q * 0.42, 1.786, 0), (0.38, 0.02, 1.5), 'PlankLight')
        k.hull([(x, h - d, 1.54 + z_) for x, h in ((1.62, 1.66), (5.4, -0.4)) for d in (0, 0.07) for z_ in (-0.5, 0.5)], 'PlankLight', solid=True)
        for q in range(9): k.hull([(1.95 + q * 0.36 + d, 1.48 - q * 0.196 - d * 0.545 + h, 1.54 + z_) for d in (0, 0.05) for h in (0, 0.03) for z_ in (-0.46, 0.46)], 'WoodDark')
        for s in (-1, 1): bloco(k, (min(s * 1.15, s * 1.07), 1.62, -4.4), (max(s * 1.15, s * 1.07), 3.7, -2.0), 'EyeWhite', base_='EyeWhite')
        for lo, hi in (((-1.07, 1.62, -4.4), (1.07, 3.7, -4.32)), ((-1.07, 1.62, -2.08), (-0.15, 3.7, -2.0)), ((0.85, 1.62, -2.08), (1.07, 3.7, -2.0)), ((-0.15, 3.6, -2.08), (0.85, 3.7, -2.0))): bloco(k, lo, hi, 'EyeWhite')
        k.box((0, 3.76, -3.2), (2.7, 0.12, 2.9), cor, bevel=0.03, solid=True)
        for s in (-1, 1):
            for zz in (-3.7, -2.7): k.box((s * 1.155, 2.95, zz), (0.03, 0.6, 0.7), 'IceDark')
        k.box((0, 2.95, -4.41), (1.4, 0.6, 0.03), 'IceDark')
        k.box((-0.6, 2.95, -1.99), (0.6, 0.6, 0.03), 'IceDark')
        k.box((-0.4, 2.1, -4.05), (1.1, 0.95, 0.42), 'WoodDark', bevel=0.02, solid=True)
        roda_leme(k, -0.4, 2.65, -3.78)
        k.tube((0, 1.6, 1.4), (0, 6.6, 1.4), 0.09, 0.06, 8, 'WoodLight', solid=True)
        k.tube((0, 2.6, 1.3), (0, 4.6, -1.6), 0.06, 0.04, 8, 'WoodLight')
        k.tube((0, 6.4, 1.4), (0, 3.4, 5.2), 0.012, None, 4, 'Rope', (False, False))
        for s in (-1, 1): k.tube((0, 6.4, 1.4), (s * 1.75, 2.4, 0.2), 0.012, None, 4, 'Rope', (False, False))
        k.tube((0, 6.55, 1.4), (0, 6.85, 1.4), 0.05, None, 6, 'HullRed')
        for s, a in ((1, 90), (-1, -90)): letras_parede(k, nome, s * 1.945, 1.76, -0.85, a, 0.24, 'EyeWhite', 1.9, 0.05)
        k.box((0, 0.95, -5.62), (0.08, 1.0, 0.5), 'WoodDark', bevel=0.01)
        k.tube((0, 0.42, -5.45), (0, 0.42, -5.7), 0.06, None, 8, 'Brass')
        for i in range(3):
            with k.frame(0, 0.42, -5.66, 0, 0, 120 * i): k.box((0, 0.2, 0), (0.17, 0.32, 0.03), 'Brass', (24, 0, 0), 0.01)


def roda_leme(k, x, y, z):
    with k.frame(x, y, z):
        k.path([(math.cos(math.tau * i / 14) * 0.24, math.sin(math.tau * i / 14) * 0.24, 0) for i in range(15)], 0.018, 6, 'WoodLight')
        for i in range(3):
            a = math.pi * i / 3
            k.tube((math.cos(a) * 0.33, math.sin(a) * 0.33, 0), (-math.cos(a) * 0.33, -math.sin(a) * 0.33, 0), 0.013, None, 6, 'WoodLight')
        k.tube((0, 0, -0.2), (0, 0, 0.04), 0.04, None, 8, 'Brass')


def rede(k, x, y, z, yaw, r=1.4, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        k.blob((0, 0.0, 0), (r, 0.34, r * 0.7), 'PaintGreen', 2, 0.1, seed, True, False, 1.1, 0.0)
        for i in range(7):
            a = rng.random() * math.tau
            q = r * rng.uniform(0.5, 0.95)
            k.blob((math.cos(a) * q, 0.13 + 0.12 * rng.random(), math.sin(a) * q * 0.7), (0.1, 0.1, 0.13), rng.choice(('LifeVest', 'JumpOrange')), 1, smooth=True)


def barcos():
    o, m, g, v, c = abre_lugar()
    k = Kit('malha;barcos')
    y = 0.0
    traineira(k, g, v, m, -2.0, -0.05, -2.6, 64, 5)
    for a, b, h, s in ((-3.9, 0.9, 0.75, 1), (1.2, -4.8, 0.75, -1), (0.9, 0.6, 0.6, 1)):
        k.hull([(a + dx * 0.16, hh, b + dz * 0.16) for dx in (-1, 1) for dz in (-1, 1) for hh in (-0.1, h)], 'WoodDark', solid=True)
    barco_pequeno(7.4, 0.0, 5.0, 200, 3, k=m, g=g, v=v)
    barco_pequeno(8.8, 0.0, -2.0, 145, 4, k=m, g=g, v=v)
    barco_pequeno(-8.4, 0.0, 6.2, 60, 5, k=m, g=g, v=v)
    for i, (x, z, a) in enumerate(((5.0, 1.2, 30), (-6.8, -8.4, 100), (3.6, -9.2, 10))): rede(m, x, -0.02, z, a, 1.2, i + 3)
    for x, z in ((5.4, -8.2), (8.6, -8.2), (5.4, -5.4), (8.6, -5.4)): k.tube((x, -0.1, z), (x, 2.95 if z < -7 else 2.4, z), 0.06, None, 8, 'WoodDark', solid=True)
    k.hull([(x, h + d, z) for x in (5.0, 9.0) for z, h in ((-8.6, 2.99), (-5.0, 2.34)) for d in (0, 0.07)], 'RoofShingleDark', solid=True)
    barco_mesa(m, 7.0, y, -7.7)
    f = caixote(8.15, 0, -7.75, 5, 3, s=0.7, texto='ISCA')
    for i in range(4): m.path([(math.cos(math.tau * j / 12) * (0.28 - i * 0.02) + 8.0, 0.03 + i * 0.05, math.sin(math.tau * j / 12) * (0.28 - i * 0.02) - 6.0) for j in range(13)], 0.026, 6, 'Rope')
    esqueleto(4.4, 0, -4.4, 300, 11, roupa='mergulhador')
    esqueleto(-6.0, 0, 5.4, 200, 13, pose='bracos', roupa='operario')
    spot('caixa', 6.9, 0.02, -5.0, 200, tag='maleta')
    placa(2.8, 0, 9.0, 0, 3, texto='PRAIA\n1  2  3', cor='WoodLight', letra='Black', montagem='poste', h=0.2)
    for x, z, i in ((-10.6, -1.8, 1), (10.8, 0.8, 2), (-3.4, 10.2, 3), (1.6, -11.2, 4), (-10.0, -6.4, 5)): capim(m, x, z, 6, i)
    for x, z, r, i in ((-10.2, 2.4, 0.5, 1), (0.6, 11.0, 0.45, 3)):
        m.rock(x, 0.0, z, r, 'BasaltLight', i)
    areal(m)
    with k.frame(-2.0, -0.05, -2.6, 64, 0, 5):
        spot_at(k, 'caixa', (0.62, 1.635, -3.18), 270, tag='maleta')
        spot_at(k, 'luz', (0, 3.2, -3.0), 50, (5, 1.6, 5), 'Flash')
        spot_at(k, 'sala', (0, 1.64, -1.4), 0, (2.6, 2, 0.8), 'Deadzone')
    spot('toca', 3.4, 0.05, 3.2, 0, (2.5, 2, 0), 'afogado')
    spot('toca', -7.6, 0.05, 1.0, 0, (1.6, 1, 0), 'zumbi')
    spot('vista', 3.0, 1.8, 11, 190)
    spot('marca', -2, 0, -2.6, 64, (4, 0, 11), 'AirlinerTeal')
    fecha_lugar((k, m, g, v), 'barcos', 'Cemitério de Barcos', 2)
    return [('barcos_frente', (5.5, 1.8, 12), (-1.5, 1.6, -2), 20), ('barcos_geral', (13, 9, 12), (0, 1, -1), 24), ('barcos_buraco', (0.5, 1.6, 4.4), (-2.2, 1.2, -2.6), 18), ('barcos_dentro', (-3.4, 1.7, -3.4), (3, 1.4, -0.8), 13)]


def barco_mesa(k, x, y, z):
    k.box((x, y + 0.82, z), (1.6, 0.06, 0.7), 'PlankLight', bevel=0.01)
    for sx in (-0.7, 0.7):
        for sz in (-0.27, 0.27): k.box((x + sx, y + 0.395, z + sz), (0.07, 0.79, 0.07), 'WoodDark')
    for i in range(3): k.hull([(x - 0.5 + i * 0.3 + a, y + 0.85 + h, z + b) for a, b, h in ((-0.04, -0.16, 0.01), (0.04, -0.16, 0.01), (0, 0.16, 0.01), (0, 0.02, 0.05), (0, 0.2, 0.03))], 'MetalLight')
    solido_caixa(k, x - 0.8, x + 0.8, y, y + 0.86, z - 0.35, z + 0.35)


def areal(k):
    n, m_ = 22, 4
    ponto = lambda i, j: (math.sin(math.tau * i / n) * (2.4 + j * 2.0) * (1 + 0.07 * math.sin(math.tau * i / n * 3)), 0.055 - 0.022 * j, math.cos(math.tau * i / n) * (2.4 + j * 2.0) * (1 + 0.06 * math.cos(math.tau * i / n * 2)))
    for i in range(n):
        q = k.face([ponto(i, 0), ponto(i + 1, 0), (0, 0.06, 0)], 'Sand', True)
        q.normal_update()
        if q.normal.y < 0: q.normal_flip()
        for j in range(m_ - 1):
            q = k.face([ponto(i, j), ponto(i, j + 1), ponto(i + 1, j + 1), ponto(i + 1, j)], 'Sand' if j < 1 else 'SandWet', True)
            q.normal_update()
            if q.normal.y < 0: q.normal_flip()


def abrigo_meteorologico(k, x, z, yaw=0):
    y = grid_ground(x, z)
    with k.frame(x, y, z, yaw):
        for sx in (-0.3, 0.3):
            for sz in (-0.24, 0.24): k.box((sx, 0.55, sz), (0.06, 1.2, 0.06), 'EyeWhite')
        for i in range(8): k.box((0, 1.2 + i * 0.09, 0), (0.74, 0.03, 0.62), 'EyeWhite', (0, 0, 0))
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * 0.36, 1.53, sz * 0.3), (0.05, 0.76, 0.05), 'EyeWhite')
        k.box((0, 1.95, 0), (0.9, 0.07, 0.78), 'EyeWhite', (0, 0, 4), 0.012)
        k.solid(k.m, [(sx * 0.4, h, sz * 0.34) for sx in (-1, 1) for h in (0, 1.98) for sz in (-1, 1)])


def pluviometro(k, x, z, cheio=True):
    y = grid_ground(x, z)
    k.tube((x, y - 0.1, z), (x, y + 0.9, z), 0.03, None, 8, 'WoodLight')
    torno_y(k, [(0.06, y + 0.72), (0.07, y + 0.74), (0.07, y + 1.05), (0.12, y + 1.16), (0.11, y + 1.16), (0.05, y + 1.06)], 'MetalLight', 12, x, z)
    if cheio: k.tube((x, y + 1.1, z), (x, y + 1.105, z), 0.075, None, 12, 'WaterDeep')


def tempo():
    o, m, g, v, c = abre_lugar()
    k = Kit('malha;casa')
    y = 0.3
    dentro_ = estilo('PlankDark', 'PlasterCream', 'PlankLight', 'LabTeal', 1.0, 'WoodDark')
    fora_ = dict(piso='Concrete', teto='WoodDark', faixas=[(0.6, 'ConcreteDark'), (99, 'EyeWhite')], xadrez=None)
    o.massa('casa', -4.2, 3.2, -0.4, 3.5, -9.6, -3.4, fora_)
    o.sala('sala_i', -3.9, 2.9, -9.3, -3.7, y, 3.2, dentro_)
    o.massa('soleira', -1.6, 0.6, -0.4, 0.15, -3.4, -2.6, dict(piso='Concrete', teto='Concrete', faixas=[(99, 'ConcreteDark')], xadrez=None))
    p = o.porta('sala_i', -0.5, -3.55, 'x', 1.2, y, 2.25)
    o.janela('sala_i', 1.7, -3.55, 'x', 1.5, y + 0.95, 1.2)
    o.janela('sala_i', -2.7, -3.55, 'x', 1.3, y + 0.95, 1.2)
    o.janela('sala_i', 3.05, -6.6, 'z', 1.8, y + 0.95, 1.2)
    pele(o, k)
    moldura(k, p, 'WoodDark', 0.1)
    janelas_de(o, k, v)
    telhado_(k, -4.2, 3.2, -9.6, -3.4, 3.5, 1.5, 'RoofGreen', 'PlankLight', 0.5, 'x')
    for x, s in ((-4.2, 0), (2.9, 0)): oitao(k, -9.6, -3.4, x, 0.3, 3.5, 1.5, 'EyeWhite', 'x')
    f = encosta(mesa_escritorio, 1.0, y, -9.3, 0, 3, w=2.0, itens=('papel',), cor='WoodDark', tampo='WoodLight')
    radio_mesa(m, g, 1.5, y + 0.76, -9.0, 0, True)
    cadeira(0.8, y, -8.1, 176, 2, tipo='ripa', cor='WoodLight')
    esqueleto(0.8, y, -8.1, 176, 21, pose='sentado', roupa='jaleco', assento=0.485)
    encosta(arquivo_gaveta, -3.9, y, -5.4, 90, 3, n=2)
    encosta(quadro_negro, -3.9, y + 1.65, -7.6, 90, 6, w=2.2, textos=('03:12  1 M', 'O CÍRCULO ANDA'))
    encosta(cama_ferro, -2.2, y, -9.3, 0, 4, manta='ClothOlive')
    estante_livros(m, 2.9, y, -4.6, 270, 1.3, 1.9, 7)
    relogio(m, -0.6, y + 2.4, -9.3, 0, 3, 12, 0.2)
    lampada_teto(-0.4, 3.2, -6.6, 0, tipo='pendente', haste=0.6, cor='Fire', alcance=8.0, forca=2.0, pisca=0.2)
    mx, mz = 6.4, -7.4
    for a in range(3):
        u, w = giro(a, 3, 0.55)
        k.tube((mx + u, 0, mz + w), (mx + u * 0.4, 13.0, mz + w * 0.4), 0.05, None, 8, 'HullRed' if a else 'EyeWhite', solid=True)
        u2, w2 = giro(a + 1, 3, 0.55)
        for i in range(10):
            t0_, t1_ = i / 10, (i + 1) / 10
            r0, r1 = 1 - 0.6 * t0_, 1 - 0.6 * t1_
            k.tube((mx + u * r0, 13 * t0_ + 0.05, mz + w * r0), (mx + u2 * r1, 13 * t1_ - 0.05, mz + w2 * r1), 0.018, None, 5, 'EyeWhite' if i % 2 else 'HullRed')
    k.box((mx, 0.08, mz), (1.7, 0.16, 1.7), 'ConcreteDark', bevel=0.02)
    k.box((mx, 13.05, mz), (0.7, 0.1, 0.7), 'MetalPlateDark')
    for i in range(3):
        u, w = giro(i, 3, 0.42)
        k.tube((mx, 13.7, mz), (mx + u, 13.7, mz + w), 0.012, None, 5, 'MetalLight')
        k.blob((mx + u, 13.7, mz + w), 0.09, 'MetalLight', 1)
    k.tube((mx, 13.1, mz), (mx, 13.75, mz), 0.025, None, 6, 'MetalLight')
    k.box((mx, 13.35, mz + 0.1), (0.02, 0.2, 0.7), 'HullRed')
    g.blob((mx + 0.3, 13.2, mz + 0.3), 0.08, 'Red', 1)
    abrigo_meteorologico(m, 5.0, 1.4, 8)
    abrigo_meteorologico(m, 7.2, 0.2, -6)
    trilha = [(-9.0 + i * 1.55, 7.2 - 0.9 * i + 0.9 * math.sin(i * 0.9)) for i in range(9)]
    for i, (x, z) in enumerate(trilha):
        yy = grid_ground(x, z) + 0.012
        n = 20
        for q in range(n):
            a, b, c_, d = (giro(q + t, n, r) for t, r in ((0, 0.5), (1, 0.5), (1, 0.56), (0, 0.56)))
            f = m.face([(x + s[0], yy, z + s[1]) for s in (a, b, c_, d)][::-1], 'EyeWhite')
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()
        m.box((x + 0.62, yy + 0.24, z), (0.035, 0.56, 0.035), 'WoodLight')
        m.box((x + 0.62, yy + 0.47, z + 0.024), (0.17, 0.11, 0.012), 'Paper')
        if i % 2 == 0: pluviometro(m, x - 0.95, z + 0.35, i != 8)
    esqueleto(4.6, 0, 6.6, 220, 25, roupa='jaleco')
    encosta(barril, 3.4, 0, -8.6, 90, 5, cor='ClothBlue', simbolo='', aberto=True)
    gerador(-6.6, 0, -6.6, 80, 6)
    caixote(-6.4, 0, -3.8, 12, 4, s=0.8, texto='BALÕES')
    placa(-3.4, 0, 9.6, 0, 3, texto='ESTAÇÃO\nMETEOROLÓGICA', cor='LabTeal', montagem='poste', h=0.15)
    for x, z, i in ((-10.4, -2.0, 1), (10.6, 3.6, 2), (9.4, -8.2, 3), (-8.0, -9.4, 4), (0.8, 11.0, 5)): capim(m, x, z, 6, i)
    spot('caixa', 2.2, y + 0.01, -7.0, 270, tag='maleta')
    spot('caixa', 8.6, 0.02, -3.2, 200, tag='maleta')
    spot('sala', -0.5, y, -6.5, 0, (5.6, 4, 4.4), 'Office')
    spot('toca', -0.4, y, -5.6, 0, (0.8, 1, 0), 'zumbi')
    spot('toca', 6.6, 0.05, 4.4, 0, (2.2, 2, 0), 'corredor')
    spot('vista', -2, 1.8, 11, 180)
    spot('marca', -0.5, 0, -6.5, 0, (7.4, 0, 6.2), 'EyeWhite')
    fecha_lugar((k, m, g, v), 'tempo', 'Estação Meteorológica', 1)
    return [('tempo_frente', (3.5, 1.9, 12), (0, 1.8, -4), 18), ('tempo_geral', (13, 9, 13), (0, 2, -2), 24), ('tempo_dentro', (-0.3, 1.95, -4.2), (0.4, 1.3, -9), 14), ('tempo_circulos', (-7.6, 1.8, 9.6), (3, 0, 0), 18)]


def guarita_casa(o, x0, x1, z0, z1, porta_lado, nome):
    est = estilo('Concrete', 'PlasterWhite', 'PlasterWhite', 'LabTeal', 1.0, 'Hazard')
    fora_ = dict(piso='MetalPlateDark', teto='Concrete', faixas=[(1.0, 'Hazard'), (99, 'EyeWhite')], xadrez=None)
    o.massa(nome, x0, x1, -0.4, 2.95, z0, z1, fora_)
    o.sala(nome + '_i', x0 + 0.2, x1 - 0.2, z0 + 0.2, z1 - 0.2, 0.15, 2.75, est)
    zc = (z0 + z1) / 2
    o.porta(nome + '_i', x0 + 0.1 if porta_lado < 0 else x1 - 0.1, z0 + 1.0, 'z', 1.0, 0.15, 2.15)
    o.janela(nome + '_i', x1 - 0.1 if porta_lado < 0 else x0 + 0.1, zc, 'z', z1 - z0 - 1.4, 1.1, 1.1)
    for z in (z0 + 0.1, z1 - 0.1): o.janela(nome + '_i', (x0 + x1) / 2, z, 'x', x1 - x0 - 1.2, 1.1, 1.1)


def portao_():
    o, m, g, v, c = abre_lugar()
    k = Kit('malha;posto')
    guarita_casa(o, -7.0, -4.0, -1.4, 2.6, -1, 'leste')
    guarita_casa(o, 4.0, 7.0, -1.4, 2.6, 1, 'oeste')
    pele(o, k)
    for p in o.portas: moldura(k, p, 'MetalPlateDark', 0.1)
    janelas_de(o, k, v, 'MetalPlateDark')
    for s in (-1, 1):
        k.box((s * 3.6, 2.7, 3.8), (0.5, 5.4, 0.5), 'ConcreteDark', bevel=0.05, solid=True)
        k.box((s * 3.6, 0.2, 3.8), (0.9, 0.4, 0.9), 'ConcreteDark', bevel=0.05, solid=True)
    k.box((0, 5.15, 3.8), (8.0, 1.0, 0.36), 'AirlinerTeal', bevel=0.04)
    letras_parede(k, 'PERFURAÇÃO MARULHO', 0, 5.3, 3.98, 0, 0.42, 'EyeWhite', 6.2, 0.04)
    letras_parede(k, 'ÁREA FECHADA', 0, 4.82, 3.98, 0, 0.2, 'Hazard', 4.0, 0.03)
    for s in (-1, 1): g.blob((s * 3.6, 5.52, 3.8), 0.14, 'Red', 1)
    k.box((-3.3, 0.55, 2.2), (0.4, 1.1, 0.4), 'Hazard', bevel=0.03, solid=True)
    with k.frame(-3.3, 1.0, 2.44, 0, 0, 58):
        for i in range(8): k.box((0.35 + i * 0.66, 0, 0), (0.66, 0.12, 0.06), 'HullRed' if i % 2 else 'EyeWhite')
    barreira_concreto(3.2, 0, 7.8, 24, 2)
    barreira_concreto(-3.4, 0, 9.6, -18, 3)
    barreira_concreto(-3.2, 0, -5.2, 100, 4, quebrada=True)
    sacos_areia([(-9.2, 0, 4.4), (-7.0, 0, 5.4), (-4.8, 0, 5.2)], 3, fileiras=4)
    sacos_areia([(4.8, 0, 5.4), (7.2, 0, 5.6), (9.0, 0, 4.4)], 4, fileiras=4)
    container(7.8, 0, -5.4, 282, 5, cor='SteelGrayLight', texto='QUARENTENA', portas=(96, 90))
    torre_luz(-8.8, 0, -4.2, 0, 3, giro=140)
    torre_luz(8.8, 0, 7.4, 0, 4, giro=-140, acesa=False)
    f = encosta(mesa_escritorio, -4.2, 0.15, 0.9, 270, 7, folga=0.07, w=1.6, itens=('papel', 'telefone', 'computador'))
    computador_antigo(*f.ponto('computador'), 270, 3)
    cadeira_giratoria(-5.5, 0.15, 0.9, 80, 4)
    esqueleto(-5.5, 0.15, 0.9, 80, 31, pose='sentado', roupa='guarda', assento=0.49)
    encosta(armario_metal, 6.8, 0.15, 1.5, 270, 4, n=3, portas='afe', cor='ClothOlive')
    for i, (x, z, a, r) in enumerate(((1.4, 5.0, 40, 'soldado'), (-1.6, -3.4, 200, 'paciente'), (6.0, -9.0, 120, 'soldado'))): esqueleto(x, 0, z, a, 33 + i, roupa=r)
    for i, (x, z) in enumerate(((2.0, 9.4), (-2.2, 6.6), (0.6, -6.4))): mala(x, 0, z, 50 * i + 20, i + 2, cor=('ClothRed', 'ClothNavy', 'ClothGreen')[i], estado=('deitada', 'aberta', 'deitada')[i])
    carro_queimado(-6.8, 0, -7.6, 60, 5, modelo='jipe', queimado=True, batida=0.3)
    gerador(-9.4, 0, 0.6, 90, 4)
    cone(1.9, 0, 6.6, 0, 1)
    cone(-1.4, 0, 8.4, 0, 2, caido=True)
    placa(-8.2, 0, 8.6, 0, 3, texto='USO DE MÁSCARA\nOBRIGATÓRIO', simbolo='mascara', cor='Hazard', letra='Black', montagem='poste')
    placa(7.8, 0, 9.4, 0, 4, texto='', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste')
    for x, z, i in ((-11.2, 3.0, 1), (11.2, 0.4, 2), (-10.4, -6.0, 3), (4.0, -10.6, 4)): capim(m, x, z, 6, i)
    with k.frame(7.8, 0, -5.4, 282): spot_at(k, 'caixa', (0, 0.17, -1.9), 0, tag='maleta')
    spot('caixa', 5.6, 0.16, -0.7, 0, tag='maleta')
    spot('luz', -5.5, 2.4, 0.6, 14, (6, 1.8, 1.4), 'Flash')
    spot('luz', 5.5, 2.4, 0.6, 70, (6, 1.6, 6), 'Flash')
    spot('luz', 0, 4.4, 5.2, 10, (11, 2.4, 1), 'Flash')
    spot('luz', 3.6, 5.8, 4.2, 60, (9, 1.8, 1), 'Red')
    spot('sala', 5.5, 0.15, 0.6, 0, (2.4, 2, 3.4), 'Military')
    spot('toca', -1.5, 0.05, -8.4, 0, (2.0, 1, 0), 'zumbi')
    spot('toca', 6.2, 0.05, -2.8, 0, (1.0, 1, 0), 'zumbi')
    spot('vista', 0, 1.8, 12, 180)
    spot('marca', 0, 0, 0.6, 0, (14, 0, 4), 'EyeWhite')
    fecha_lugar((k, m, g, v), 'portao', 'Portão da Marulho', 0, True)
    return [('portao_frente', (1.5, 1.8, 14), (0, 2.6, 0), 18), ('portao_geral', (13, 9, 14), (0, 1, 0), 24), ('portao_tras', (-2, 1.8, -12), (0, 2.2, 4), 18), ('portao_guarita', (-6.4, 1.8, -0.9), (-4.4, 1.2, 2), 14)]


todos = {'capela': capela, 'barcos': barcos, 'tempo': tempo, 'portao': portao_}

if __name__ == '__main__':
    from ZM_ilha import fotografa
    pede = args()
    for nome in [q for q in pede if q in todos] or list(todos):
        vistas = todos[nome]()
        if 'fotos' in pede:
            show_ground(lambda x, z: (0.4, 0.36, 0.26))
            fotografa(vistas, 'lugar', (900, 520), forca=0.6)
