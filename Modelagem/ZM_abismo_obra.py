from ZM_abismo_rocha import *

cantos = core()
notch = (9.62, -30.12)


def forra(v, cor='MetalPlateDark'):
    k = kit('malha', v.a.grupo)
    with k.frame(v.centro.x, 0, v.centro.z, v.yaw):
        w, p, lo = v.w / 2, v.prof / 2, v.y
        for s in (-1, 1): plana(k, [(s * w, lo - 0.05, -p), (s * w, lo - 0.05, p), (s * w, lo + v.h, p), (s * w, lo + v.h, -p)], cor, (-s, 0, 0))
        plana(k, [(-w, lo + v.h, -p), (w, lo + v.h, -p), (w, lo + v.h, p), (-w, lo + v.h, p)], cor, (0, -1, 0))
        k.box((0, lo - 0.03, 0), (v.w, 0.058, v.prof - 0.05), cor)
        k.solid(k.m, [(sx * (w + 0.1), yy, sz * (p + 0.1)) for sx in (-1, 1) for yy in (lo - 0.3, lo) for sz in (-1, 1)])


def torre_escada(nome, niveis, entrada=1.5, vira=False, cor='Concrete', aberto_em_cima=False, espelha=False):
    s = salas[nome]
    k = kit('malha', s.grupo)
    x0, x1, z0, z1 = s.caixa
    larg, fundo_ = x1 - x0, z1 - z0
    w = (larg - 0.2) / 2
    with k.frame((x0 + x1) / 2, 0, z1 if vira else z0, 180 if vira else 0):
        p = (w + 0.2) / 2 * (-1 if espelha else 1)
        dentro_, fora_ = ((True, False), (False, True)) if espelha else ((False, True), (True, False))
        for n, (y0, y1) in enumerate(zip(niveis, niveis[1:])):
            meio = (y0 + y1) / 2
            degraus = 14
            comp = degraus * 0.27
            escadaria(k, -p, entrada, 0, y0, meio, w, cor, 'ConcreteDark', 'Hazard', dentro_, degraus=degraus)
            bloco(k, (-larg / 2, meio - 0.3, entrada + comp), (larg / 2, meio, fundo_), cor, topo=cor, base_='ConcreteDark')
            with k.frame(p, 0, entrada + comp, 180): escadaria(k, 0, 0, 0, meio, y1, w, cor, 'ConcreteDark', 'Hazard', fora_, degraus=degraus)
            ultimo = n == len(niveis) - 2
            if not (ultimo and aberto_em_cima): bloco(k, (-larg / 2, y1 - 0.3, 0), (larg / 2, y1, entrada), cor, topo=cor, base_='ConcreteDark')
            if ultimo and not aberto_em_cima: corre(k, [(larg / 2 - 0.06, y1, entrada - 0.06), (-0.02, y1, entrada - 0.06)] if espelha else [(-larg / 2 + 0.06, y1, entrada - 0.06), (0.02, y1, entrada - 0.06)], 'Hazard')


def guarda_vidro(k, v, pontos, cor='Brass', h=1.05):
    corre(k, pontos, cor, h, False, 2.2)
    for a, b in zip(pontos, pontos[1:]):
        a, b = Vector(a), Vector(b)
        d = b - a
        yaw = math.degrees(math.atan2(d.x, d.z))
        n = max(1, round(d.length / 2.2))
        for i in range(n):
            c = a + d * (i + 0.5) / n
            with v.frame(c.x, c.y + 0.5, c.z, yaw): v.box((0, 0, 0), (0.02, 0.8, d.length / n - 0.055), 'Glass')


def saguao():
    k, v = kit('malha', 'saguao'), kit('vidro', 'saguao')
    e = 0.36
    bloco(k, (-13.0, A1 - e, 19.4), (13.0, A1, 22.7), 'Concrete', topo='PlankDark', base_='PlasterCream')
    bloco(k, (-13.0, A1 - e, 22.7), (-10.4, A1, 24.4), 'Concrete', topo='PlankDark', base_='PlasterCream')
    bloco(k, (10.2, A1 - e, 22.7), (13.0, A1, 33.4), 'Concrete', topo='PlankDark', base_='PlasterCream')
    for a, b in (((-10.36, 22.74), (10.16, 22.74)), ((10.16, 22.74), (10.16, 33.44)), ((10.16, 33.44), (12.985, 33.44)), ((-10.36, 24.44), (-10.36, 22.74))): viga(k, a, b, A1 + 0.03, 0.44, 0.09, 'Brass')
    guarda_vidro(k, v, [(-10.44, A1, 24.3), (-10.44, A1, 22.62), (10.28, A1, 22.62), (10.28, A1, 33.3), (12.94, A1, 33.3)])
    comp = 28 * 0.3
    escadaria(k, -11.75, 24.4 + comp, 180, T, A1, 2.5, 'CastleStoneLight', 'Concrete', 'Brass', (True, True), 'Brass', 0.3, degraus=28)
    for x, z in ((-8.4, 22.1), (8.4, 22.1), (10.6, 27.6), (10.6, 32.6)): coluna(k, x, z, T, A1 - e, 0.5, 'CastleStoneLight', 'CavernRockDark')
    for x in (-8.4, 8.4): coluna(k, x, 34.2, T, 8.55, 0.46, 'Concrete', 'CavernRockDark')
    for z in (21.0, 25.4, 29.8, 34.0):
        for a, b in ((-13, -5.3), (5.3, 13)): viga(k, (a, z), (b, z), 8.55, 0.42, 0.34, 'Concrete')
    for a, b in ((-5.3, -5.3), (5.3, 5.3)): viga(k, (a, 19.4), (b, 35), 8.55, 0.5, 0.3, 'Concrete')
    aro(k, (-5.2, 5.2, 21.4, 31.4), 8.5, 9.0, 'Concrete')
    claraboia(k, v, (-5.2, 5.2, 21.4, 31.4), 9.0, 1.7)


def claraboia(k, v, r, y, alto):
    x0, x1, z0, z1 = r
    for a, b in (((x0, z0), (x1, z0)), ((x1, z0), (x1, z1)), ((x1, z1), (x0, z1)), ((x0, z1), (x0, z0))): viga(k, a, b, y + 0.2, 0.24, 0.26, 'MetalPlateDark')
    n = 6
    rng = random.Random(8)
    faltam = {(0, 1), (0, 2), (1, 2), (1, 4)}
    cx = (x0 + x1) / 2
    k.tube((cx, y + alto, z0), (cx, y + alto, z1), 0.09, None, 6, 'MetalPlateDark')
    for i in range(n + 1):
        z = z0 + (z1 - z0) * i / n
        for x in (x0, x1): k.tube((x, y + 0.14, z), (cx, y + alto, z), 0.07, None, 5, 'MetalPlateDark')
        if i in (0, n): k.box((cx, y + alto / 2 + 0.1, z), (0.1, alto - 0.1, 0.1), 'MetalPlateDark')
    for i in range(n):
        a, b = z0 + (z1 - z0) * i / n + 0.08, z0 + (z1 - z0) * (i + 1) / n - 0.08
        for lado, x in enumerate((x0, x1)):
            for q0, q1 in ((0.03, 0.5), (0.52, 0.97)):
                if (lado, i) in faltam and q0 < 0.1 or rng.random() < 0.12: continue
                p = [Vector((x + (cx - x) * q, y + 0.17 + (alto - 0.17) * q, z)) for q, z in ((q0, a), (q1, a), (q1, b), (q0, b))]
                nn = (p[1] - p[0]).cross(p[3] - p[0]).normalized() * 0.01
                v.hull([tuple(c + nn * s) for c in p for s in (-1, 1)], 'Glass')


carro = (-3.0, 3.0, 12.9, 18.5)


def elevador():
    k, g, v = kit('malha', 'elevador'), kit('brilho', 'elevador'), kit('vidro', 'elevador')
    x0, x1, z0, z1 = carro
    piso, teto_ = T + 0.03, T + 3.25
    bloco(k, (x0, piso - 0.02, z0), (x1, piso + 0.06, z1), 'BrassDark', topo='PlankDark')
    for x in (x0, x1):
        s = 1 if x < 0 else -1
        bloco(k, (min(x, x + s * 0.1), piso, z0), (max(x, x + s * 0.1), teto_, z1), 'BrassDark')
        bloco(k, (min(x + s * 0.1, x + s * 0.13), piso + 0.95, z0 + 0.12), (max(x + s * 0.1, x + s * 0.13), teto_ - 0.35, z1 - 0.3), 'PlasterCream', solido=False)
        for zz in (z0 + 1.4, z0 + 2.8, z0 + 4.2): k.box((x + s * 0.14, (piso + teto_) / 2, zz), (0.06, teto_ - piso, 0.08), 'Brass')
        k.box((x + s * 0.36, piso + 0.45, (z0 + z1) / 2 - 0.2), (0.46, 0.08, 4.4), 'Velvet', bevel=0.02, solid=True)
        k.box((x + s * 0.36, piso + 0.23, (z0 + z1) / 2 - 0.2), (0.4, 0.38, 4.3), 'PlankDark')
        k.box((x + s * 0.17, piso + 0.78, (z0 + z1) / 2 - 0.2), (0.08, 0.42, 4.4), 'Velvet', bevel=0.02)
    bloco(k, (x0 + 0.1, piso, z0), (x1 - 0.1, teto_, z0 + 0.1), 'BrassDark')
    bloco(k, (x0 + 0.24, piso + 0.95, z0 + 0.1), (x1 - 0.24, teto_ - 0.35, z0 + 0.13), 'PlasterCream', solido=False)
    alcapao = (-0.7, 0.7, 14.2, 15.6)
    for s in (-1, 1): (g if s < 0 else k).box((s * 1.5, teto_ - 0.03, 15.4), (0.14, 0.05, 1.4), 'TorchGlow' if s < 0 else 'MetalDark')
    laje(k, x0, x1, z0, z1, teto_ + 0.3, 0.3, 'MetalPlateDark', (alcapao,), 'PlasterCream', 'BrassDark')
    for a, b in ((x0, x0 + 0.75), (x1 - 0.75, x1)): bloco(k, (a, piso, z1 - 0.1), (b, teto_, z1), 'BrassDark')
    bloco(k, (x0 + 0.75, piso + 2.75, z1 - 0.1), (x1 - 0.75, teto_, z1), 'BrassDark')
    for s in (-1, 1): k.box((s * 1.95, teto_ + 0.48, (z0 + z1) / 2), (0.16, 0.36, z1 - z0 + 0.3), 'MetalPlateDark', bevel=0.02)
    k.box((0, teto_ + 0.77, (z0 + z1) / 2 + 1.0), (4.2, 0.22, 0.3), 'MetalPlateDark', bevel=0.02)
    for s in (-1, 1):
        for z in (13.4, 17.9): k.box((s * 3.42, T + 7.75, z), (0.16, 15.4, 0.16), 'SteelGrayDark')
        for i in range(6): k.box((s * 3.61, T + 1.4 + i * 2.6, 15.65), (0.4, 0.14, 5.4), 'MetalPlateDark')
    k.box((0, T + 15.32, 16.7), (7.56, 0.32, 0.34), 'MetalPlateDark', bevel=0.02)
    for x in (-0.35, 0.0, 0.35):
        k.tube((x, T + 14.95, 16.52), (x, T + 14.95, 16.88), 0.2, None, 12, 'MetalDark')
        k.tube((x, teto_ + 0.88, 16.7), (x, T + 14.76, 16.7), 0.022, None, 5, 'SteelGrayDark')
    k.box((0, T + 5.6, 12.62), (2.4, 2.2, 0.4), 'ConcreteDark', bevel=0.03)
    for s in (-1, 1):
        k.tube((s * 0.8, T + 6.7, 12.62), (s * 0.8, T + 15.2, 12.62), 0.03, None, 5, 'MetalDark')
        k.box((s * 0.8, T + 15.1, 12.4), (0.16, 0.16, 0.5), 'MetalPlateDark')
    k.solid(k.m, [(x, y, z) for x in (-1.2, 1.2) for y in (T + 4.5, T + 6.7) for z in (12.42, 12.82)])
    for i in range(30): k.box((3.3, T + 4.0 + i * 0.38, 17.3), (0.05, 0.05, 0.5), 'Hazard')
    for z in (17.05, 17.55):
        k.box((3.3, T + 9.6, z), (0.06, 11.6, 0.06), 'Hazard')
        for i in range(1, 6): k.box((3.37, T + 1.4 + i * 2.6, z), (0.1, 0.05, 0.05), 'Hazard')


def torre_fora():
    k = kit('malha', 'marco_torre')
    m = 4.2
    pts = [(-m, 11.8), (m, 11.8), (m, 19.0), (-m, 19.0)]
    y0, y1 = 16.2, 41.0
    aro(k, [(-m - 0.1, 11.7), (m + 0.1, 11.7), (m + 0.1, 19.1), (-m - 0.1, 19.1)], 15.9, 16.4, 'ConcreteDark', False)
    aro(k, [(-3.8, 12.2), (3.8, 12.2), (3.8, 18.6), (-3.8, 18.6)], 15.67, 16.42, 'ConcreteDark')
    for (a0, b0, c0, d0) in ((-4.3, 4.3, 11.7, 12.2), (-4.3, 4.3, 18.6, 19.1), (-4.3, -3.8, 12.2, 18.6), (3.8, 4.3, 12.2, 18.6)): plana(k, [(a0, 16.41, c0), (b0, 16.41, c0), (b0, 16.41, d0), (a0, 16.41, d0)], 'ConcreteDark', (0, 1, 0))
    dobra = lambda x, y, z: (x + 0.0012 * max(0.0, y - 30) ** 2.35, y - 0.0006 * max(0.0, y - 32) ** 2.4, z + 0.0021 * max(0.0, y - 31) ** 2.2)
    canto = [(-3.9, 12.1), (3.9, 12.1), (3.9, 18.7), (-3.9, 18.7)]
    fim = (39.0, 35.4, 41.2, 37.6)
    passo = 2.45
    for (x, z), alto in zip(canto, fim):
        linha = [dobra(x, y0 + 0.2 + i * passo / 2, z) for i in range(int((alto - y0) / (passo / 2)) + 1)]
        k.path(linha, 0.17, 4, 'SteelGrayDark', smooth=False)
    for i in range(int((y1 - y0) / passo)):
        a, b = y0 + 0.2 + i * passo, y0 + 0.2 + (i + 1) * passo
        for q in range(4):
            (xa, za), (xb, zb) = canto[q], canto[(q + 1) % 4]
            limite = min(fim[q], fim[(q + 1) % 4])
            if b < limite + 0.4:
                k.tube(dobra(xa, b, za), dobra(xb, b, zb), 0.1, None, 4, 'SteelGrayDark', smooth=False)
                p, r = ((xa, a, za), (xb, b, zb)) if (i + q) % 2 else ((xb, a, zb), (xa, b, za))
                k.tube(dobra(*p), dobra(*r), 0.065, None, 4, 'SteelGrayLight' if i % 3 else 'Rust', smooth=False)
            elif a < limite: k.path([dobra(xa, a, za), dobra(xa + (xb - xa) * 0.4, a + 0.5, za + (zb - za) * 0.4), dobra(xa + (xb - xa) * 0.62, a - 0.7, za + (zb - za) * 0.6)], 0.08, 4, 'Rust', smooth=False)
    for x, comp in ((-1.0, 9.0), (0.4, 6.0), (1.5, 12.0)): k.path([dobra(x, 33.55, 12.1), dobra(x + 0.3, 31.0, 13.2), (x + 0.6, 32.0 - comp, 14.4)], 0.035, 4, 'MetalDark')


def faixa_varanda(k, lados, y, larg, esp, topo, baixo, solido=True, corta=None):
    n = len(cantos)
    dentro_ = salas['nucleo'].recuo(larg)
    for i in lados:
        a, b, c, d = cantos[i], cantos[(i + 1) % n], dentro_[(i + 1) % n], dentro_[i]
        fa, fb = (corta or {}).get(i, (0.0, 1.0))
        p = [Vector((a[0], 0, a[1])).lerp(Vector((b[0], 0, b[1])), f) for f in (fa, fb)]
        q = [Vector((d.x, 0, d.z)).lerp(Vector((c.x, 0, c.z)), f) for f in (fa, fb)]
        pol = [p[0], p[1], q[1], q[0]]
        k.rings([[(r.x, y - esp, r.z) for r in pol], [(r.x, y, r.z) for r in pol]], baixo, (True, False))
        plana(k, [(r.x, y, r.z) for r in pol], topo, (0, 1, 0))
        if solido: k.solid(k.m, [(r.x, yy, r.z) for r in pol for yy in (y - esp, y)])


def nucleo():
    k = kit('malha', 'nucleo')
    dentro_ = salas['nucleo'].recuo(2.2)
    n = len(cantos)
    for i in range(n):
        x, z = cantos[i]
        u = Vector((-x, 0, eixo_core[1] - z)).normalized()
        yaw = math.degrees(math.atan2(u.x, u.z))
        alto = topo_core if i not in (1, 2) else 7.6
        with k.frame(x, 0, z, yaw): k.box((0, (S3 + alto) / 2, 0.12), (0.8, alto - S3 + 0.04, 0.66), 'ConcreteDark', bevel=0.05, solid=True)
    larg, y = 2.2, S2
    corta = {2: (0.62, 1.0), 6: (0.0, 0.32)}
    faixa_varanda(k, (2, 3, 4, 5, 6), S2 - 0.007, larg, 0.3, 'MetalPlate', 'MetalPlateDark', True, corta)
    for i in (3, 4, 5):
        a, b = Vector((cantos[i][0], 0, cantos[i][1])), Vector((cantos[(i + 1) % n][0], 0, cantos[(i + 1) % n][1]))
        c, d = dentro_[(i + 1) % n], dentro_[i]
        for f in (0.2, 0.5, 0.8):
            p, q = a.lerp(b, f), Vector((d.x, 0, d.z)).lerp(Vector((c.x, 0, c.z)), f)
            k.tube((q.x, y - 0.14, q.z), (p.x, y - 1.9, p.z), 0.07, None, 5, 'MetalPlateDark')
            k.tube((p.x, y - 0.12, p.z), (q.x, y - 0.12, q.z), 0.06, None, 4, 'MetalPlateDark')
        for f in [q / 8 for q in range(1, 8)]:
            p, q = a.lerp(b, f), Vector((d.x, 0, d.z)).lerp(Vector((c.x, 0, c.z)), f)
            k.tube((p.x, y + 0.004, p.z), (q.x, y + 0.004, q.z), 0.014, None, 4, 'SteelGrayDark', (False, False))
    borda_ = [Vector((q.x, y, q.z)) for q in dentro_]
    e2 = borda_[2].lerp(borda_[3], 0.62)
    w6 = borda_[6].lerp(borda_[7], 0.32)
    corre(k, [tuple(e2 + Vector((0.0, 0, 0.05))), tuple(borda_[3]), tuple(borda_[4]), (4.0, y, borda_[4].z)], 'Hazard', rodape_='MetalPlateDark')
    corre(k, [(2.4, y, borda_[4].z), tuple(borda_[5]), tuple(borda_[6]), tuple(w6)], 'Hazard', rodape_='MetalPlateDark')
    corre(k, [tuple(e2 + Vector((0.0, 0, 0.05))), (13.55, y, e2.z + 0.05)], 'Hazard', rodape_='MetalPlateDark')
    corre(k, [(3.94, y - 0.012, borda_[4].z - 0.06), (3.6, y - 0.04, borda_[4].z - 0.5)], 'Rust', solido=False)
    escadaria(k, -12.62, -26.0, 0, S3, S2, 1.7, 'MetalPlate', 'MetalPlateDark', 'Hazard', (False, True), 'Hazard', degraus=28)
    for z in (-23.4, -20.4): coluna(k, -12.1, z, S3, S3 + (z + 26) * 0.66 - 0.5, 0.18, 'MetalPlateDark', 'MetalPlateDark')

    bloco(k, (3.6, S1 - 0.3, -13.4), (5.5, S1, -6.8), 'MetalPlateDark', topo='MetalPlate', base_='MetalDark')
    bloco(k, (1.9, S1 - 0.3, -16.6), (6.9, S1, -13.4), 'MetalPlateDark', topo='MetalPlate', base_='MetalDark')
    for x, z, (px, pz) in ((3.7, -13.6, (3.7, -6.95)), (5.4, -13.6, (5.4, -6.95)), (2.0, -16.5, (1.2, -6.95)), (6.8, -16.5, (9.6, -10.9))): k.tube((x, S1 - 0.1, z), (px, S1 + 4.4, pz), 0.05, None, 5, 'SteelGrayDark')
    corre(k, [(3.66, S1, -7.0), (3.66, S1, -13.44), (1.96, S1, -13.44), (1.96, S1, -16.54), (3.2, S1, -16.54)], 'Hazard', rodape_='MetalPlateDark')
    corre(k, [(5.6, S1, -16.54), (6.84, S1, -16.54), (6.84, S1, -13.44), (5.44, S1, -13.44), (5.44, S1, -7.0)], 'Hazard', rodape_='MetalPlateDark')
    k.tube((4.4, S1 - 0.2, -15.0), (4.4, S1 - 3.4, -6.95), 0.09, None, 6, 'MetalPlateDark')

    varanda = 2.6
    faixa_varanda(k, (2, 3, 4), T, varanda, 0.34, 'ConcreteDark', 'Concrete', True, {4: (0.0, 0.31), 2: (0.70, 1.0)})
    fundo_ = [Vector((q.x, T, q.z)) for q in salas['nucleo'].recuo(varanda)]
    corre(k, [(2.5, T, fundo_[4].z), tuple(fundo_[4]), tuple(fundo_[3])], 'Hazard')
    corre(k, [(2.14, T, -7.0), (2.2, T, -8.4)], 'Rust', solido=True)
    for i, f in ((3, 0.25), (3, 0.75), (4, 0.12)):
        a, b = Vector((cantos[i][0], 0, cantos[i][1])), Vector((cantos[i + 1][0], 0, cantos[i + 1][1]))
        c, d = fundo_[i + 1], fundo_[i]
        p, q = a.lerp(b, f), Vector((d.x, 0, d.z)).lerp(Vector((c.x, 0, c.z)), f)
        k.hull([(p.x, T - 0.342, p.z), (q.x, T - 0.342, q.z), (p.x, T - 2.0, p.z)] + [(r.x + (b - a).normalized().x * 0.3, yy, r.z + (b - a).normalized().z * 0.3) for r, yy in ((p, T - 0.342), (q, T - 0.342), (p, T - 2.0))], 'ConcreteDark')
    laje_tombada(k)
    tampo(k)


rampa_a, rampa_b = Vector((8.9, 8.28, -29.4)), Vector((11.55, T + 0.02, -15.4))


def laje_tombada(k):
    d = rampa_b - rampa_a
    reto = Vector((d.x, 0, d.z)).normalized()
    lado = Vector((reto.z, 0, -reto.x))
    n = 10
    rng = random.Random(5)
    linhas = []
    for i in range(n + 1):
        p = rampa_a + d * i / n
        e = [1.85 + rng.uniform(-0.12, 0.3), 1.85 + rng.uniform(-0.12, 0.3)]
        if i == 0: p = p - reto * 1.3 + Vector((0, 0.0, 0))
        if i == n: p = p + reto * 0.2
        linhas.append((p - lado * e[0], p + lado * e[1]))
    baixo = Vector((0, -0.55, 0))
    k.rings([[tuple(a), tuple(b), tuple(b + baixo), tuple(a + baixo)] for a, b in linhas], lambda i, s: 'ConcreteDark' if s == 0 else 'StoneDust' if s == 2 else 'Concrete', (True, True))
    a, b = linhas[0], linhas[-1]
    for i in range(0, n, 2):
        p, q = linhas[i], linhas[min(n, i + 2)]
        k.solid(k.m, [tuple(w + Vector((0, yy, 0))) for w in (*p, *q) for yy in (0, -0.5)])
    for i in range(1, n):
        for s, (p, _) in ((-1, linhas[i]), (1, linhas[i][::-1])):
            if rng.random() < 0.45: continue
            c = p + Vector((0, -0.28, 0))
            k.path([c + lado * s * -0.1, c + lado * s * 0.35 + Vector((0, 0.05, 0)), c + lado * s * 0.6 + Vector((rng.uniform(-0.1, 0.1), rng.uniform(-0.3, 0.3), 0))], 0.022, 4, 'Rust', smooth=False)
    for f, r in ((0.12, 0.5), (0.3, 0.34), (0.52, 0.42), (0.7, 0.3)):
        p = rampa_a + d * f + lado * rng.uniform(0.9, 1.5) * rng.choice((-1, 1))
        k.rock(p.x, p.y + r * 0.2, p.z, r, 'ConcreteDark', int(f * 50), True)
    pe = rampa_a.lerp(rampa_b, 0.46)
    k.hull([(pe.x + dx, yy, pe.z + dz) for dx, dz, yy in ((-1.2, -0.5, pe.y - 0.5), (1.3, -0.5, pe.y - 0.5), (1.3, 0.6, pe.y - 1.0), (-1.2, 0.6, pe.y - 1.0), (0.9, -0.2, pe.y - 2.6), (1.5, 0.2, pe.y - 2.6))], 'ConcreteDark')


def tampo(k):
    fora = oitavado(-lado_core - 0.5, lado_core + 0.5, eixo_core[1] - lado_core - 0.5, eixo_core[1] + lado_core + 0.5, corte_core + 0.2)
    y0, y1 = topo_core, topo_core + 0.72
    laços = [[Vector((p[0], p[1], 0)) for p in fora], [Vector((p[0], p[1], 0)) for p in funil]]
    pontos = laços[0] + laços[1]
    vs = [k.vert((p.x, y1, p.y)) for p in pontos]
    for tri in tessellate_polygon(laços):
        f = k.bm.faces.new([vs[i] for i in tri])
        f.material_index = k.slot('ConcreteDark')
        f.normal_update()
        if f.normal.y < 0: f.normal_flip()
        k.solid(k.m, [(pontos[i].x, yy, pontos[i].y) for i in tri for yy in (y0 + 0.1, y1)])
    for i in range(len(fora)):
        a, b = Vector((fora[i - 1][0], 0, fora[i - 1][1])), Vector((fora[i][0], 0, fora[i][1]))
        meio_ = (a + b) / 2 - Vector((0, 0, eixo_core[1]))
        plana(k, [(a.x, y0 - 0.02, a.z), (b.x, y0 - 0.02, b.z), (b.x, y1, b.z), (a.x, y1, a.z)], 'ConcreteDark', Vector((meio_.x, 0, meio_.z)).normalized())
    rng = random.Random(9)
    for i in range(len(funil)):
        a, b = Vector((funil[i - 1][0], 0, funil[i - 1][1])), Vector((funil[i][0], 0, funil[i][1]))
        centro_ = Vector((2.4, 0, -22))
        n = Vector((b.z - a.z, 0, a.x - b.x)).normalized()
        if n.dot(centro_ - (a + b) / 2) < 0: n = -n
        plana(k, [(a.x, y0 - 0.02, a.z), (b.x, y0 - 0.02, b.z), (b.x, y1, b.z), (a.x, y1, a.z)], 'StoneDust', n)
        for q in range(3):
            if rng.random() < 0.3: continue
            c = a.lerp(b, (q + rng.uniform(0.2, 0.8)) / 3) + Vector((0, y0 + rng.uniform(0.15, 0.55), 0))
            k.path([c - n * 0.1, c + n * rng.uniform(0.3, 0.7), c + n * rng.uniform(0.5, 1.2) + Vector((0, -rng.uniform(0.3, 1.2), 0))], 0.028, 4, 'Rust', smooth=False)
    a, b = Vector((13.6, 0, -26.13)), Vector((5.63, 0, -34.1))
    d = (b - a).normalized()
    meio = Vector((notch[0], 0, notch[1]))
    n = Vector((-1, 0, 1)).normalized()
    for s, dist in ((-1, 2.35), (1, 2.35)):
        p = meio + d * s * dist
        plana(k, [(p.x + n.x * 0.02, 8.1, p.z + n.z * 0.02), (p.x - n.x * 0.55, 8.1, p.z - n.z * 0.55), (p.x - n.x * 0.55, topo_core + 0.72, p.z - n.z * 0.55), (p.x + n.x * 0.02, topo_core + 0.72, p.z + n.z * 0.02)], 'StoneDust', -d * s)
    for s in (-1, 1):
        p, q = meio + d * s * 2.35 - n * 0.54, meio + d * s * (5.62 if s > 0 else 5.65) - n * 0.54
        plana(k, [(p.x, 7.2, p.z), (q.x, 7.2, q.z), (q.x, topo_core + 0.72, q.z), (p.x, topo_core + 0.72, p.z)], 'Concrete', -n)
    p, q = meio - d * 2.35, meio + d * 2.35
    plana(k, [(p.x, 8.25, p.z), (q.x, 8.25, q.z), (q.x - n.x * 0.6, 8.25, q.z - n.z * 0.6), (p.x - n.x * 0.6, 8.25, p.z - n.z * 0.6)], 'StoneDust', (0, 1, 0))


def capela_sala():
    k = kit('malha', 'capela')
    y = S1
    bloco(k, (9.4, y - 0.3, 12.2), (15.6, y, 15.0), 'SteelGrayDark', topo='MetalPlate', base_='SteelGrayDark')
    n, passo = 15, 0.27
    meio = (S1 + S2 - 0.4) / 2
    comp = n * passo
    escadaria(k, 15.6 + comp, 13.0, 270, meio, S1, 1.5, 'MetalPlate', 'SteelGrayDark', 'Hazard', (True, True), 'SteelGrayLight', degraus=n, laje=0.18)
    bloco(k, (15.6 + comp, meio - 0.3, 12.2), (21.4, meio, 16.6), 'SteelGrayDark', topo='MetalPlate', base_='SteelGrayDark')
    escadaria(k, 15.6, 15.8, 90, S2 - 0.4, meio, 1.5, 'MetalPlate', 'SteelGrayDark', 'Hazard', (True, True), 'SteelGrayLight', degraus=n, laje=0.18)
    corre(k, [(9.46, y, 12.3), (9.46, y, 14.94), (15.54, y, 14.94), (15.54, y, 13.84)], 'SteelGrayLight', rodape_='SteelGrayDark')
    corre(k, [(15.6 + comp + 0.06, meio, 13.9), (15.6 + comp + 0.06, meio, 14.9)], 'SteelGrayLight', rodape_='SteelGrayDark')
    corre(k, [(15.6 + comp + 0.1, meio, 16.54), (21.34, meio, 16.54)], 'SteelGrayLight', rodape_='SteelGrayDark')
    for x, z in ((9.6, 14.8), (15.4, 14.8)): coluna(k, x, z, S2 - 0.4, y - 0.3, 0.18, 'SteelGrayDark', 'SteelGrayDark')
    for x, z in ((19.9, 16.4), (21.2, 16.4)): coluna(k, x, z, S2 - 0.4, meio - 0.3, 0.18, 'SteelGrayDark', 'SteelGrayDark')


def plano():
    k = kit('malha', 'plano')
    z0, z1 = -10.4, -25.4
    comp = z0 - z1
    n = 51
    x0, x1 = 37.0, 42.4
    bloco(k, (x0, S2 - 0.1, z0), (x1, T, -8.4), 'ConcreteDark', topo='ConcreteDark')
    corte_x = 40.4
    pts = [(corte_x, S2 - 0.05, z0), (x1, S2 - 0.05, z0), (x1, T, z0), (corte_x, T, z0), (corte_x, S2, z1), (x1, S2, z1), (corte_x, S2 - 0.05, z1), (x1, S2 - 0.05, z1)]
    k.hull(pts, 'ConcreteDark', solid=True)
    escadaria(k, 38.7, z1, 0, S2, T, 3.4, 'Concrete', 'ConcreteDark', 'Hazard', (True, True), 'Hazard', comp / n, macica=True, degraus=n)
    inclina = math.degrees(math.atan2(T - S2, comp))
    with k.frame(41.4, S2, z1, 0, -inclina):
        L = math.hypot(comp, T - S2)
        for i in range(int(L / 0.75)): k.box((0, 0.05, (i + 0.5) * 0.75), (1.5, 0.11, 0.22), 'WoodDark')
        for s in (-0.45, 0.45):
            k.box((s, 0.13, L / 2), (0.12, 0.05, L), 'MetalDark')
            k.box((s, 0.19, L / 2), (0.06, 0.09, L - 0.03), 'MetalLight')
    for s in (-0.45, 0.45):
        k.box((41.4 + s, S2 + 0.14, (z1 - 29.4) / 2), (0.06, 0.1, abs(z1 + 29.4)), 'MetalLight')
        k.box((41.4 + s, T + 0.045, (z0 - 8.4) / 2), (0.06, 0.1, abs(z0 + 8.4) - 0.04), 'MetalLight')
    for z in (-12.6, -17.4, -22.2):
        for x in (x0 + 0.02, x1 - 0.02): k.box((x, -3.1, z), (0.36, 13.5, 0.5), 'Concrete', bevel=0.03)
        viga(k, (x0, z), (x1, z), 3.6, 0.4, 0.5, 'Concrete')


def controle_sala():
    k = kit('malha', 'controle')
    for s in (-1, 1):
        faixa_x = lambda a, b: (min(s * a, s * b), max(s * a, s * b))
        a, b = faixa_x(1.7, 9.98)
        for z0, z1, h in ((-1.4, 2.6, 0.4), (2.6, 7.98, 0.8)):
            bloco(k, (a, A1 - 0.02, z0), (b, A1 + h, z1), 'PlankDark', topo='SteelGrayDark')
            k.box(((a + b) / 2, A1 + h - 0.02, z0 + 0.03), (b - a - 0.03, 0.064, 0.09), 'AgedGold')
        a, b = faixa_x(1.3, 1.7)
        bloco(k, (a, A1 - 0.02, 4.2), (b, A1 + 0.4, 6.2), 'PlankDark', topo='SteelGrayDark')
        a, b = faixa_x(5.0, 6.4)
        bloco(k, (a, A1 - 0.02, -1.8), (b, A1 + 0.2, -1.4), 'PlankDark', topo='SteelGrayDark')
        bloco(k, (a, A1 + 0.38, 2.2), (b, A1 + 0.6, 2.6), 'PlankDark', topo='SteelGrayDark')


def terraco():
    k = kit('malha', 'casca')
    y = A1
    x0, x1, z0, z1 = salas['fora_museu'].limites
    p = lambda a, b: (k.box(((a[0] + b[0]) / 2, y + 0.5, (a[1] + b[1]) / 2), (abs(a[0] - b[0]) + 0.26, 1.04, abs(a[1] - b[1]) + 0.26), 'Concrete', bevel=0.03, solid=True), k.box(((a[0] + b[0]) / 2, y + 1.06, (a[1] + b[1]) / 2), (abs(a[0] - b[0]) + 0.36, 0.1, abs(a[1] - b[1]) + 0.36), 'ConcreteDark', bevel=0.02))
    p((x0 + 0.13, z1 - 0.13), (-13.5, z1 - 0.13))
    p((x0 + 0.13, z1 - 0.45), (x0 + 0.13, 24.4))
    p((x0 + 0.13, 22.2), (x0 + 0.13, 17.75))
    escadaria(k, x0 - 0.8, 24.3 + 28 * 0.3 - 0.2, 180, 0.05, A1, 1.6, 'Concrete', 'ConcreteDark', 'Hazard', (False, True), 'SteelGrayDark', 0.3, degraus=28, macica=True)
    bloco(k, (x0 - 1.6, A1 - 0.3, 22.2), (x0 - 0.004, A1, 24.1), 'Concrete', topo='ConcreteDark')
    bloco(k, (x0 - 1.6, -0.6, 22.25), (x0 - 1.3, A1 - 0.3, 24.1), 'ConcreteDark')
    corre(k, [(x0 - 1.54, A1, 24.1), (x0 - 1.54, A1, 22.26), (x0 - 0.1, A1, 22.26)], 'SteelGrayDark')


def longe_das_salas(x, z):
    return min(math.hypot(max(s.caixa[0] - x, 0, x - s.caixa[1]), max(s.caixa[2] - z, 0, z - s.caixa[3])) for s in salas.values() if not s.externa and s.y < -1)


def longe_da_mina(x, z): return float(-dentro_mina(np.array([x]), np.array([z]))[0])


def terreno(x, z): return 0.07 + 0.05 * float(ruido(x, 0, z, 0.3, 14))


def superficie():
    k = Kit('terra;cobertura_nadir')
    kits['terra;cobertura_nadir'] = k
    furos = []
    for nome in ('fora_saguao', 'fora_seguranca', 'fora_museu', 'fora_cantina', 'fora_doca', 'fora_escada'):
        x0, x1, z0, z1 = salas[nome].limites
        furos.append((x0 + 0.12, x1 - 0.12, z0 + 0.12, z1 - 0.12))
    for nome in ('plano', 'escada_a', 'escada_b'):
        x0, x1, z0, z1 = salas[nome].caixa
        furos.append((x0 - 0.2, x1 + 0.2, z0 - 0.2, z1 + 0.2))
    passo, lim = 1.6, 57.6
    linha = [-lim + i * passo for i in range(int(2 * lim / passo) + 1)]
    xs, zs = list(linha), list(linha)
    for eixo, quais in ((xs, (0, 1)), (zs, (2, 3))):
        for v in sorted({f[i] for f in furos for i in quais}):
            i = min(range(len(eixo)), key=lambda q: abs(eixo[q] - v))
            if abs(eixo[i] - v) < passo * 0.45: eixo[i] = v
            else: eixo.append(v)
        eixo.sort()
    for f in furos:
        for i, eixo in ((0, xs), (1, xs), (2, zs), (3, zs)):
            if min(abs(f[i] - q) for q in eixo) > 1e-6: eixo.append(f[i])
    xs, zs = cortes(xs, -lim, lim, 0.05), cortes(zs, -lim, lim, 0.05)
    gx, gz = np.meshgrid(np.array(xs), np.array(zs), indexing='ij')
    fundo_rocha = macico(gx, np.full(gx.shape, 0.4), gz)
    perto = np.array([[min(longe_das_salas(x, z), longe_da_mina(x, z)) for z in zs] for x in xs])

    def altura(i, j):
        d = perto[i, j]
        if d > 7.4: return -0.5
        return terreno(xs[i], zs[j]) * (1 - step(4.6, 6.8, d)) - 0.45 * step(5.4, 7.4, d)
    malha = {}
    for i in range(len(xs) - 1):
        for j in range(len(zs) - 1):
            mx, mz = (xs[i] + xs[i + 1]) / 2, (zs[j] + zs[j + 1]) / 2
            if any(f[0] < mx < f[1] and f[2] < mz < f[3] for f in furos): continue
            quina = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
            if min(perto[q] for q in quina) > 7.4 or min(fundo_rocha[q] for q in quina) > 2.4 or max(math.hypot(xs[a], zs[b]) for a, b in quina) > 57.0: continue
            for q in quina:
                if q not in malha: malha[q] = k.vert((xs[q[0]], altura(*q), zs[q[1]]))
            for tri in ((0, 1, 2), (0, 2, 3)):
                f = k.bm.faces.new([malha[quina[q]] for q in tri])
                f.material_index = k.slot('Dirt')
                f.smooth = True
                f.normal_update()
                if f.normal.y < 0: f.normal_flip()
    shell(None, 'cobertura_nadir')


def versos():
    k = kit('malha', 'gruta.portais')
    quadro(k, 'x', -19.3, -1, 2.6, 2.6, S3, S3 + 2.6, 0.0, 5.2, S3 - 0.5, S3 + 3.6, 'ConcreteDark')
    manga(k, 'x', -19.3, -19.0, 2.6, 2.6, S3, S3 + 2.6, 'StoneDust', 'ConcreteDark')
    k = kit('malha', 'mina.portais')
    quadro(k, 'x', -44.3, 1, 7.4, 1.6, S3, S3 + 2.3, 5.0, 9.8, S3 - 0.5, S3 + 3.4, 'ConcreteDark')
    manga(k, 'x', -44.6, -44.3, 7.4, 1.6, S3, S3 + 2.3, 'StoneDust', 'ConcreteDark')
    quadro(k, 'x', -20.3, -1, 25.2, 2.6, S3, S3 + 2.7, 22.4, 28.0, S3 - 0.5, S3 + 3.7, 'CastleStoneDark')
    manga(k, 'x', -20.3, -20.0, 25.2, 2.6, S3, S3 + 2.7, 'CastleStoneDark', 'CastleStoneDark')
    quadro(k, 'x', -36.3, -1, -16.0, 3.0, S2, S2 + 2.7, -18.8, -13.2, S2 - 0.5, S2 + 3.7, 'ConcreteDark')
    manga(k, 'x', -36.3, -36.0, -16.0, 3.0, S2, S2 + 2.7, 'StoneDust', 'ConcreteDark')
    k = kit('malha', 'gruta.portais')
    c = Vector((boca_sw[0], 0, boca_sw[1]))
    n = Vector((-1, 0, -1)).normalized()
    with k.frame(c.x, 0, c.z, math.degrees(math.atan2(n.x, n.z))):
        quadro(k, 'z', 0.32, 1, 0, 3.0, S3, S3 + 2.8, -4.6, 4.6, S3 - 0.6, S3 + 4.8, 'ConcreteDark')
        manga(k, 'z', -0.01, 0.32, 0, 3.0, S3, S3 + 2.8, 'StoneDust', 'ConcreteDark')
        k.box((0, S3 - 0.156, 0.92), (3.86, 0.3, 1.2), 'ConcreteDark')


forros = {'corredor_t': [(3, 1), (14, 0), (20, 1)], 'corredor_u1': [(5, 0), (17, 1)], 'corredor_s1': [(4, 1), (12, 0), (21, 1)], 'catalogo': [(3, 8), (9, 2), (10, 2)], 'armaduras': [(2, 3), (7, 8)], 'restauro': [(8, 1)], 'lab_lume': [(4, 3), (11, 8), (12, 8)], 'amostras': [(6, 2)], 'direcao': [(1, 4)], 'traducao': [(6, 1)]}


def cela_forro(s, i, j):
    x0, x1, z0, z1 = s.caixa
    nx, nz = max(1, round((x1 - x0) / s.cor['forro'])), max(1, round((z1 - z0) / s.cor['forro']))
    return x0 + (x1 - x0) * i / nx + 0.012, x0 + (x1 - x0) * (i + 1) / nx - 0.012, z0 + (z1 - z0) * j / nz + 0.012, z0 + (z1 - z0) * (j + 1) / nz - 0.012


def buracos_forro():
    for nome, celas_ in forros.items():
        salas[nome].bolsos = [cela_forro(salas[nome], i, j) for i, j in celas_]
        salas[nome].furos_teto += salas[nome].bolsos


def bolsos():
    for nome, celas_ in forros.items():
        s = salas[nome]
        k = kit('malha', s.grupo)
        y = s.topo
        for n, (i, j) in enumerate(celas_):
            x0, x1, z0, z1 = cela_forro(s, i, j)
            aro(k, (x0, x1, z0, z1), y - 0.002, y + 0.24, 'ConcreteDark')
            plana(k, [(x0, y + 0.24, z0), (x1, y + 0.24, z0), (x1, y + 0.24, z1), (x0, y + 0.24, z1)], 'Soot', (0, -1, 0))
            rng = random.Random(n * 7 + len(nome))
            cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
            k.tube((x0 - 0.007, y + 0.14, cz - 0.12), (x1 + 0.007, y + 0.14, cz - 0.12), 0.06, None, 8, 'MetalPlate')
            k.path([(cx + 0.1, y + 0.23, cz + 0.16), (cx + 0.12, y + 0.02, cz + 0.2), (cx + 0.04, y - rng.uniform(0.3, 0.7), cz + 0.17), (cx + 0.16, y - rng.uniform(0.35, 0.8), cz + 0.28)], 0.012, 5, rng.choice(('ClothYellow', 'HullRed', 'Rubber')))


arcos = {'corredor_t': [('x', q) for q in (-15.6, -6.4, 4.4, 14.6)], 'corredor_u1': [('x', q) for q in (-15.6, -4.6, 5.6, 15.6)], 'corredor_s1': [('x', q) for q in (-20.4, -12.6, -1.4, 5.6, 15.4)], 'corredor_s2': [('x', q) for q in (-14.6, -5.0, 2.0, 9.6, 15.6)], 'corredor_u2': [('x', q) for q in (-10.4, -2.4, 5.4)], 'corredor_s3': [('x', q) for q in (-14.0, -8.0)]}


def arcadas():
    for nome, lista in arcos.items():
        s = salas[nome]
        k = kit('malha', s.grupo)
        fundo_ = s.tipo in ('eixo_fundo',)
        cor, pe, prof = ('ConcreteDark', 'MetalDark', 0.16) if fundo_ else ('PlankDark', 'ClothNavy', 0.1)
        for eixo, q in lista:
            faces_ = []
            for i in range(len(s.pts)):
                a, d, comp, n = s.aresta(i)
                if abs(d.z if eixo == 'z' else d.x) < 0.99: continue
                u = (q - a.z) / d.z if eixo == 'z' else (q - a.x) / d.x
                if not 0.3 < u < comp - 0.3 or any(f[0] - 0.42 < u < f[1] + 0.42 for f in s.furos[i]): continue
                p = a + d * u
                if abs(p.z - 10) < 2.4 or eixo == 'z' or abs(p.z - 2.6) < 2.4: faces_.append((p, n))
            for p, n in faces_:
                with k.frame(p.x, 0, p.z, math.degrees(math.atan2(n.x, n.z))):
                    k.box((0, (s.y + s.topo) / 2, prof / 2 - 0.02), (0.42, s.h + 0.04, prof + 0.04), cor, bevel=0.02)
                    k.box((0, s.y + 0.1, prof / 2 - 0.02), (0.5, 0.26, prof + 0.1), pe, bevel=0.02)
            if len(faces_) == 2:
                (p, _), (r, _) = faces_
                viga(k, (p.x, p.z), (r.x, r.z), s.topo, 0.24, 0.42, cor)


def fachada():
    k = kit('malha', 'casca')
    bloco(k, (-19.72, 3.6, 12.04), (-13.5, 9.78, 12.4), 'Concrete', topo='ConcreteDark')
    zf = salas['fora_saguao'].limites[3]
    for x in (-13.1, 13.1, -2.15, 2.15): k.box((x, 4.6, zf + 0.22), (0.62, 10.6, 0.7), 'Concrete', bevel=0.05, solid=True)
    k.box((0, 9.1, zf + 0.34), (27.4, 1.7, 0.9), 'Concrete', bevel=0.06, solid=True)
    k.box((0, 10.02, zf + 0.34), (27.7, 0.16, 1.1), 'ConcreteDark', bevel=0.03)
    k.box((0, 3.4, zf + 1.6), (5.0, 0.24, 3.4), 'ConcreteDark', bevel=0.04, solid=True)
    k.box((0, 3.4, zf + 3.33), (5.06, 0.32, 0.08), 'AgedGold', bevel=0.02)
    for s in (-1, 1): k.tube((s * 2.2, 3.5, zf + 3.0), (s * 2.0, 6.6, zf + 0.4), 0.05, None, 6, 'SteelGrayDark')
    x0, x1, z0, z1 = salas['fora_museu'].limites
    for i in range(9):
        x = x0 + 1.2 + i * 2.35
        k.box((x, 2.5, z1 + 0.13), (0.42, 5.9, 0.36), 'ConcreteDark' if i % 2 else 'Concrete', bevel=0.04)
    for i in range(6): k.box((x0 - 0.13, 2.37, z0 + 1.2 + i * 0.86), (0.36, 5.6, 0.32), 'ConcreteDark', bevel=0.04)
    dx0, dx1, dz0, dz1 = salas['fora_doca'].limites
    for x in (dx0 + 0.4, 29.4, 38.6, dx1 - 0.4): k.box((x, 4.4, dz1 + 0.16), (0.62, 10.2, 0.44), 'ConcreteDark', bevel=0.04)
    for z in (-5.8, 0.0, 5.8, 12.4): k.box((dx1 + 0.16, 4.4, z), (0.44, 10.2, 0.6), 'ConcreteDark', bevel=0.04)
    ux0, ux1, uz0, uz1 = salas['fora_u2'].limites
    plana(k, [(ux0, 9.2, uz0), (ux1, 9.2, uz0), (ux1, 9.2, uz1), (ux0, 9.2, uz1)], 'ConcreteDark', (0, -1, 0))
    k.box(((ux0 + ux1) / 2, 9.9, uz1 + 0.35), (ux1 - ux0 + 0.2, 0.3, 0.9), 'ConcreteDark', bevel=0.05)
    for x in (-18.6, -10.7, -5.05, 5.05, 12.8): k.box((x, 11.7, uz1 + 0.2), (0.34, 4.9, 0.5), 'ConcreteDark', bevel=0.04)
    px0, px1, pz0, pz1 = salas['fora_poco'].limites
    for s in (-1, 1): k.box((s * 4.25, 12.38, 15.4), (0.3, 7.6, 1.5), 'ConcreteDark', bevel=0.05)
    for y in (10.4, 12.6, 14.8): k.box((0, y, pz1 + 0.1), (7.0, 0.26, 0.3), 'ConcreteDark', bevel=0.03)


def arquitetura(rocha_=True):
    comeca('abismo')
    planta()
    ligar()
    buracos_forro()
    fura('nucleo', notch[0], notch[1], 4.7, 8.25, 11.7)
    for nome in list(salas):
        if nome.startswith('fora_'): cobre(nome)
        else:
            salas[nome].cor = dict(salas[nome].cor, teto_casco=False)
            ergue(nome)
    molduras()
    for v in ligacoes:
        if v.tipo == 'nada': forra(v)
    bolsos()
    arcadas()
    saguao()
    elevador()
    torre_fora()
    torre_escada('escada_a', [S2, S1, T, A1, A2], 1.5, True)
    torre_escada('escada_b', [S2, S1, T, A1], 1.5, True)
    torre_escada('escada_c', [S3, S2, S1, T], 1.5, True, espelha=True)
    nucleo()
    capela_sala()
    plano()
    controle_sala()
    terraco()
    fachada()
    versos()
    if not rocha_: return
    paredao()
    mina()
    superficie()
