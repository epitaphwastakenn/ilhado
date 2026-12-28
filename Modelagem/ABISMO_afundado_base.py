from ABISMO_castelos import *
for nome in ('sala', 'nobre'): estilos[nome] = dict(estilos[nome], relevo=0.0, tinta=0.0)
for nome in ('reboco', 'reboco_creme'): estilos[nome] = dict(estilos[nome], relevo=0.0, tinta=0.0)
ruina_quebrada[0] = True

agua_y = -3.0
raso, salao_piso, capela_piso, cripta_piso = -6.2, -8.6, -7.2, -14.6
mezanino = 0.6
covas = [(0, -25.5, 47.0, 27.5, 6.2, 7.0), (0, -11.6, 11.2, 25.2, 9.8, 3.2), (-17.6, -16.1, 8.6, 12.0, 7.0, 2.6), (17.5, -20.0, 7.4, 14.4, 8.4, 3.0), (17.5, -9.8, 6.6, 7.8, 15.8, 3.4), (17.5, -22.6, 2.6, 6.8, 15.8, 2.6), (-34.8, -9.6, 6.6, 6.6, 7.4, 3.0)]
estilos['lodo'] = dict(estilo('castelo'), base='CastleStoneDark', tons=('StoneBlockDark', 'CavernRockLight', 'CastleStoneDark'), raros=('CavernMossDark', 'SlateRock'), tinta=0.16, relevo=0.03)
molhado = [(agua_y + 0.35, 'lodo'), (None, 'castelo')]
molhado_dentro = [(agua_y + 0.35, 'lodo'), (None, 'sala')]


def relevo_cova(x, z):
    fundo_ = 0.0
    for cx, cz, hx, hz, d, fade in covas:
        ox, oz = max(0.0, abs(x - cx) - hx), max(0.0, abs(z - cz) - hz)
        t = min(1.0, math.hypot(ox, oz) / fade)
        p = -d * (1 - t * t * (3 - 2 * t))
        if abs(p) > abs(fundo_): fundo_ = p
    return fundo_


def solo_lago(x, z, seed=2):
    r = math.hypot(x, z)
    rag = 10 * ruido(x * 0.02, z * 0.02, seed)
    t = min(1.0, max(0.0, (50 - r + rag * 0.25 + 8) / 8))
    y = -5.85 + 5.85 * (t * t * (3 - 2 * t))
    if z > 0:
        c = 1 - min(1.0, max(0.0, (abs(x) - 6.5) / 6))
        y = max(y, y + (0 - y) * c * c * (3 - 2 * c))
    longe = min(1.0, max(0.0, (z - 74) / 26))
    y += (6 - y) * longe
    if r < 72: y += relevo_cova(x, z)
    if z < -60: y -= min(8, (-60 - z) * 0.14)
    return y


def marca_covas(b):
    for cx, cz, hx, hz, d, fade in covas: b.marca('cova', '', cx, -d, cz, 0, hx, fade, hz)


def agua_foto(raio=160, alfa=0.42):
    me = bpy.data.meshes.new('chaofotoagua')
    bm = bmesh.new()
    vs = [bm.verts.new(flip @ Vector(p)) for p in ((-raio, agua_y, -raio), (-raio, agua_y, raio), (raio, agua_y, raio), (raio, agua_y, -raio))]
    bm.faces.new(vs[::-1])
    bm.to_mesh(me)
    bm.free()
    m = bpy.data.materials.new('agua_foto')
    m.use_nodes = True
    s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    s.inputs['Base Color'].default_value = (0.02, 0.16, 0.2, 1)
    s.inputs['Roughness'].default_value = 0.08
    s.inputs['Alpha'].default_value = alfa
    m.surface_render_method = 'BLENDED'
    me.materials.append(m)
    o = bpy.data.objects.new('chaofotoagua', me)
    bpy.context.scene.collection.objects.link(o)


def veu_foto(x=0, z=-265, h=104):
    me = bpy.data.meshes.new('chaofotoveu')
    bm = bmesh.new()
    n = 11
    anel = lambda r, y: [bm.verts.new(flip @ Vector((x + math.sin(math.tau * i / n) * r * (1 + 0.2 * (i % 2)), y, z + math.cos(math.tau * i / n) * r * 0.8))) for i in range(n)]
    linhas = [anel(19, -4), anel(17, h * 0.3), anel(13, h * 0.62), anel(9, h * 0.8), anel(6, h * 0.93), anel(0.5, h)]
    for a, c in zip(linhas, linhas[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], c[(i + 1) % n], c[i])).normal_flip()
    bm.to_mesh(me)
    bm.free()
    m = bpy.data.materials.new('veu_foto')
    m.use_nodes = True
    s = next(q for q in m.node_tree.nodes if q.type == 'BSDF_PRINCIPLED')
    s.inputs['Base Color'].default_value = (0.1, 0.27, 0.95, 1)
    s.inputs['Emission Color'].default_value = (0.1, 0.27, 0.95, 1)
    s.inputs['Emission Strength'].default_value = 1.6
    me.materials.append(m)
    o = bpy.data.objects.new('chaofotoveu', me)
    bpy.context.scene.collection.objects.link(o)


def chao_lago(raio=110, passo=2.5):
    n = int(raio / passo)
    bm = bmesh.new()
    vs = {(i, j): bm.verts.new(flip @ Vector((i * passo, solo_lago(i * passo, j * passo) - 0.02, j * passo))) for i in range(-n, n + 1) for j in range(-n, n + 1)}
    for i in range(-n, n):
        for j in range(-n, n):
            for tri in (((i, j), (i + 1, j + 1), (i + 1, j)), ((i, j), (i, j + 1), (i + 1, j + 1))):
                f = bm.faces.new([vs[q] for q in tri][::-1])
                f.normal_update()
                g = ruido(i * 0.13, j * 0.13, 5)
                f.material_index = 1 if abs(f.normal.z) < 0.6 else 2 if g > 0.1 else 3 if g < -0.3 else 0
    me = bpy.data.meshes.new('chaofoto')
    bm.to_mesh(me)
    bm.free()
    for c in ('CavernRock', 'CavernRockDark', 'CavernMossDark', 'CavernRockLight'): me.materials.append(swatch(c))
    o = bpy.data.objects.new('chaofoto', me)
    bpy.context.scene.collection.objects.link(o)


def barco(b, x, y, z, yaw=0, tomba=0, bica=0, s=1.0, cor='PlankDark', borda='WoodDark', lanterna_=False, remos=True, camada='k', solido=True, faixa=None, carga=None, boia=False, assoalho=None):
    with b.frame(x, y, z, yaw, bica, tomba, s):
        k = getattr(b, camada)
        secoes = [(-2.15, 0.42, 0.30, 0.62), (-1.5, 0.66, 0.08, 0.56), (-0.5, 0.82, 0.0, 0.5), (0.6, 0.78, 0.0, 0.52), (1.6, 0.5, 0.1, 0.62), (2.35, 0.06, 0.42, 0.86)]
        def anel(q, folga=0.0):
            zz, w, f, t = q
            w, f = max(0.02, w - folga), f + folga
            return [(-w, t, zz), (-w * 0.86, (f + t) * 0.5, zz), (-w * 0.45, f, zz), (w * 0.45, f, zz), (w * 0.86, (f + t) * 0.5, zz), (w, t, zz)]
        fora, dentro = [anel(q) for q in secoes], [anel(q, 0.05) for q in secoes]
        for a, c in zip(fora, fora[1:]):
            for i in range(5): k.quad(a[i], a[i + 1], c[i + 1], c[i], (faixa or cor) if i in (0, 4) else cor if i != 2 else borda)
        for a, c in zip(dentro, dentro[1:]):
            for i in range(5): k.quad(a[i + 1], a[i], c[i], c[i + 1], 'WoodLight' if i == 2 else cor)
        for lado in (0, 5):
            for (a, c), (d, e) in zip(zip(fora, fora[1:]), zip(dentro, dentro[1:])):
                q = [a[lado], c[lado], e[lado], d[lado]]
                q = [(p[0], p[1] + 0.02, p[2]) for p in q]
                k.quad(*(q if lado == 5 else q[::-1])[::-1], borda)
        k.pol(fora[0], cor)
        k.pol(dentro[0][::-1], cor)
        for zz, w in ((-1.35, 0.6), (-0.1, 0.76), (1.05, 0.62)): k.tijolo(-w, 0.33, zz - 0.14, w, 0.38, zz + 0.14, 'WoodLight')
        if assoalho is not None:
            def meia(q):
                zz, w_, f_, t_ = q
                w_, f_ = w_ - 0.05, f_ + 0.05
                m = (f_ + t_) * 0.5
                if assoalho <= m: return 0.45 * w_ + (assoalho - f_) / max(1e-3, m - f_) * 0.41 * w_
                return 0.86 * w_ + (assoalho - m) / max(1e-3, t_ - m) * 0.14 * w_
            borda_ = []
            for q0, q1 in zip(secoes, secoes[1:]):
                d0, d1 = q0[2] + 0.05 <= assoalho, q1[2] + 0.05 <= assoalho
                if d0: borda_.append((meia(q0) - 0.01, q0[0]))
                if d0 != d1: borda_.append((0.03, q0[0] + (assoalho - q0[2] - 0.05) / (q1[2] - q0[2]) * (q1[0] - q0[0])))
            if secoes[-1][2] + 0.05 <= assoalho: borda_.append((meia(secoes[-1]) - 0.01, secoes[-1][0]))
            contorno = [(-hw, assoalho, zz) for hw, zz in borda_] + [(hw, assoalho, zz) for hw, zz in reversed(borda_)]
            k.pol(contorno, 'WoodLight')
            k.pol(contorno[::-1], 'WoodLight')
            for zz in (-0.9, -0.3, 0.3, 0.9): b.d.tijolo(-0.3, assoalho, zz - 0.012, 0.3, assoalho + 0.014, zz + 0.012, 'PlankDark', sem='b')
        if remos:
            for sx in (-1, 1):
                b.d.tube((sx * 0.35, 0.42, -1.5), (sx * 0.5, 0.5, 1.5), 0.025, None, 5, 'WoodLight', (False, False))
                b.d.tijolo(sx * 0.5 - 0.08, 0.485, 1.3, sx * 0.5 + 0.08, 0.51, 1.9, 'WoodLight')
        if lanterna_:
            b.d.path([(0, 0.8, 2.25), (0, 1.6, 2.5), (0, 1.95, 2.2), (0, 1.8, 1.95)], 0.035, 5, 'AgedGoldDark', smooth=False)
            b.d.tube((0, 1.76, 1.95), (0, 1.66, 1.95), 0.03, 0.11, 6, 'AgedGoldDark')
            b.g.tube((0, 1.66, 1.95), (0, 1.4, 1.95), 0.1, 0.08, 6, 'LumeCyan')
            luz(b, 0, 1.5, 1.95, 'LumeCyan', 8, 1.6, 0.03, 0.5)
        if carga == 'sacos':
            for q in range(3): saco(b, -0.2 + 0.25 * (q % 2), 0.12 if assoalho is None else assoalho, -0.75 + q * 0.4, 40 * q, 0.75, deitado=q == 1)
        elif carga == 'cristais': cristais(b, 0, 0.1 if assoalho is None else assoalho, -0.7, 0.35, 0.8, 6, base=None, solido=False, seed=5)
        elif carga == 'vela': velas(b, 0, 0.1 if assoalho is None else assoalho, 0.5, 6, 0.22, 3)
        if solido: b.casco([p for q in (secoes[0], secoes[2], secoes[3], secoes[4], secoes[5]) for p in anel(q)])


def bote_mer(b, x, y, z, yaw=0, s=1.0):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.d
        k.path([(-0.62, 0.28, -1.6), (-0.66, 0.28, 0.6), (-0.42, 0.36, 1.5), (0, 0.44, 1.95), (0.42, 0.36, 1.5), (0.66, 0.28, 0.6), (0.62, 0.28, -1.6)], 0.24, 8, 'JumpOrange')
        k.tijolo(-0.56, 0.1, -1.5, 0.56, 0.24, 1.2, 'MetalPlateDark')
        k.tijolo(-0.6, 0.15, -1.62, 0.6, 0.55, -1.5, 'WoodDark')
        k.box((0, 0.72, -1.72), (0.3, 0.42, 0.34), 'DrillIron', bevel=0.05)
        k.tube((0, 0.55, -1.75), (0, -0.4, -1.8), 0.05, None, 5, 'DrillSteel')
        k.tijolo(-0.55, 0.38, -0.5, 0.55, 0.43, -0.2, 'WoodLight')
        for u in (-0.68, 0.68): k.tijolo(u - 0.02, 0.3, -0.6, u + 0.02, 0.42, 0.2, 'LabWhite') if u < 0 else k.tijolo(u - 0.02, 0.3, -0.6, u + 0.02, 0.42, 0.2, 'LabWhite')
        b.casco([(sx * 0.8, yy, zz) for sx in (-1, 1) for yy in (0.05, 0.5) for zz in (-1.7, 1.0)] + [(0, 0.5, 2.1), (0, 0.2, 1.9)])


def nenufares(b, x, z, r=2.0, n=7, seed=1, y=None, flor=True):
    rng = random.Random(seed)
    y = agua_y + 0.02 if y is None else y
    feitos = []
    for i in range(n * 4):
        if len(feitos) >= n: break
        a, d, s = rng.random() * math.tau, r * math.sqrt(rng.random()), rng.uniform(0.22, 0.5)
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        if any(math.hypot(px - q[0], pz - q[1]) < s + q[2] for q in feitos): continue
        feitos.append((px, pz, s))
        corte = rng.random() * math.tau
        pts = [(px, y, pz)] + [(px + math.sin(corte + 0.25 + (math.tau - 0.5) * j / 8) * s, y + 0.012 * (j % 2), pz + math.cos(corte + 0.25 + (math.tau - 0.5) * j / 8) * s) for j in range(9)]
        b.d.pol(pts, rng.choice(('CavernMoss', 'CavernMossDark', 'CavernGrass')))
        if flor and i % 3 == 0:
            for j in range(6):
                t = math.tau * j / 6
                p = lambda q, h, f: (px + math.cos(t + f) * q, y + h, pz + math.sin(t + f) * q)
                for vira in (1, -1): b.g.pol([p(0.02, 0.03, 0), p(0.1, 0.1, 0.35), p(0.19, 0.19, 0), p(0.1, 0.1, -0.35)][::vira], 'LumeWhite' if j % 2 else 'LumeCyan')


def corrente_velas(b, pts, y, n=6, seed=1):
    rng = random.Random(seed)
    for i in range(n):
        (ax, az), (cx, cz) = pts
        t = rng.random()
        velas(b, ax + (cx - ax) * t, y, az + (cz - az) * t, rng.randint(2, 5), 0.14, seed * 7 + i)
