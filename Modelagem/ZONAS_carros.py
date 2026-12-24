from DEADZONE_predios import *
from ZONAS_confere import load


def spot_at(k, kind, p, yaw=0.0, size=(1, 1, 1), tag=''):
    q = k.m @ Vector(p)
    way = k.m.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    return spot(kind, q.x, q.y, q.z, math.degrees(math.atan2(way.x, way.z)), size, tag)


def bloco(k, lo, hi, cor, frente=None, tras=None, topo=None, base_=None, solido=True):
    x0, y0, z0 = lo
    x1, y1, z1 = hi
    if x1 - x0 < 0.004 or y1 - y0 < 0.004 or z1 - z0 < 0.004: return
    v = [k.vert((x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
    faces = []
    for q, c in (((0, 1, 3, 2), cor), ((4, 6, 7, 5), cor), ((0, 4, 5, 1), base_ or cor), ((2, 3, 7, 6), topo or cor), ((0, 2, 6, 4), tras or cor), ((1, 5, 7, 3), frente or cor)):
        f = k.bm.faces.new([v[i] for i in q])
        f.material_index = k.slot(c)
        faces.append(f)
    if k.m.determinant() < 0: bmesh.ops.reverse_faces(k.bm, faces=faces)
    if solido: k.solid(k.m, [(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)])


cache = {}


def enxuga(points, tris, taxa):
    mesh = bpy.data.meshes.new('enxuga')
    mesh.from_pydata(points, [], [t for t, _ in tris])
    names = sorted({c for _, c in tris})
    for n in names: mesh.materials.append(bpy.data.materials.get('x' + n) or bpy.data.materials.new('x' + n))
    for f, (_, c) in zip(mesh.polygons, tris): f.material_index = names.index(c)
    obj = bpy.data.objects.new('enxuga', mesh)
    bpy.context.scene.collection.objects.link(obj)
    d = obj.modifiers.new('d', 'DECIMATE')
    d.ratio = taxa
    graph = bpy.context.evaluated_depsgraph_get()
    done = obj.evaluated_get(graph).to_mesh()
    done.calc_loop_triangles()
    out = [v.co.copy() for v in done.vertices], [(tuple(t.vertices), names[t.material_index]) for t in done.loop_triangles]
    bpy.data.objects.remove(obj, do_unlink=True)
    bpy.data.meshes.remove(mesh)
    return out


def racha(points, tris, campo, limiares):
    points = list(points)
    for lim in limiares:
        valor = [campo(p) - lim for p in points]
        feitos, out = {}, []

        def corte(a, b):
            chave = (min(a, b), max(a, b))
            if chave not in feitos:
                t = min(0.94, max(0.06, valor[a] / (valor[a] - valor[b])))
                feitos[chave] = len(points)
                points.append(Vector(points[a]).lerp(Vector(points[b]), t))
            return feitos[chave]
        for t, cor in tris:
            lado = [valor[i] >= 0 for i in t]
            if all(lado) or not any(lado):
                out.append((t, cor))
                continue
            k = next(i for i in range(3) if lado[i] != lado[(i + 1) % 3] and lado[i] != lado[(i + 2) % 3])
            a, b, c = t[k], t[(k + 1) % 3], t[(k + 2) % 3]
            ab, ac = corte(a, b), corte(a, c)
            out += [((a, ab, ac), cor), ((ab, b, c), cor), ((ab, c, ac), cor)]
        tris = out
    return points, tris


leve = [1.0]


def modelo_veic(nome):
    if (nome, leve[0]) in cache: return cache[nome, leve[0]]
    out = []
    for p in load('VEIC/' + nome):
        if not p.tris or p.name not in ('Corpo', 'Interior', 'Volante', 'Lona', 'Chassi'): continue
        weld, points, tris = {}, [], []
        remap = []
        for q in p.points:
            key = (round(q.x * 400), round(q.y * 400), round(q.z * 400))
            if key not in weld:
                weld[key] = len(points)
                points.append(q.copy())
            remap.append(weld[key])
        for t in p.tris:
            r = tuple(remap[i] for i in t)
            if len(set(r)) == 3: tris.append((r, p.colors[p.paint[t[0]]]))
        out.append((p.name, *enxuga(points, tris, leve[0] * (0.5 if p.name in ('Corpo', 'Lona', 'Chassi') else 0.36))))
    cache[nome, leve[0]] = out
    return out


rodas = {'carro': [(0.8, 1.32), (0.8, -1.32)], 'picape': [(0.82, 1.45), (0.82, -1.45)], 'jipe': [(0.79, 1.2), (0.79, -1.2)], 'caminhao': [(0.94, 2.25), (0.94, -1.05), (0.94, -2.25)]}
raio_roda = {'carro': 0.34, 'picape': 0.4, 'jipe': 0.42, 'caminhao': 0.52}
corpo = {'carro': (0.95, 2.25, 1.0, 1.72), 'picape': (0.98, 2.45, 1.1, 1.85), 'jipe': (0.85, 1.95, 1.15, 1.3), 'caminhao': (1.15, 3.4, 2.7, 3.0)}
pinturas = {'ClothRed', 'TimberRed', 'MushroomRed'}
escuro = {'ClothRed': 'TimberRed', 'ClothBlue': 'ClothNavy', 'ClothGreen': 'ClothOlive', 'ClothWhite': 'ClothGray', 'ClothYellow': 'PlasterOchre', 'ClothOlive': 'BarkDark', 'Airliner': 'ClothGray', 'HazmatSuit': 'PlasterOchre', 'PlasterMint': 'ClothGreen', 'PlasterCream': 'PlasterOchre', 'ClothNavy': 'ClothBlack', 'ClothKhaki': 'ClothOlive', 'Sandstone': 'SandstoneDark', 'LabWhite': 'ClothGray', 'JumpOrange': 'Rust'}


def carcaca(k, x, z, yaw=0, modelo='carro', cor='ClothBlue', queimado=False, batida=0.0, tomba=0, y=None, falta=(), pitch=0, seed=1, lona=True, solido=True, faixa=None):
    rng = random.Random(seed)
    w, comp, cap, teto = corpo[modelo]
    r = raio_roda[modelo]
    baixa = 0.09
    chao = low_ground(x, z, 0.9) if y is None else y
    lift = {0: -baixa, 90: w, -90: w, 180: teto - 0.12}.get(tomba, -baixa)
    with k.frame(x, chao + lift, z, yaw, pitch, tomba if abs(tomba) in (90, 180) else tomba):
        if abs(tomba) == 90: k.push(at(0, -0.75 * teto / 1.7, 0))
        clara, sombra = cor, escuro.get(cor, cor)
        for name, points, tris in modelo_veic(modelo):
            if name == 'Lona' and not lona: continue
            if name != 'Interior' or queimado: points, tris = racha(points, tris, lambda q: noise.noise(Vector((q.x * 1.1 + seed * 2, q.y * 1.7, q.z * 1.1))), (0.15,) if queimado else (0.27,))
            move = []
            for q in points:
                p = q.copy()
                front = step(0.35, 1.0, p.z / comp) if batida > 0 else step(0.35, 1.0, -p.z / comp)
                amount = abs(batida) * front
                n = noise.noise(Vector((p.x * 1.6 + seed, p.y * 1.6, p.z * 1.6)))
                n2 = noise.noise(Vector((p.x * 1.6, p.y * 1.6 + seed * 3, p.z * 1.6 + 7)))
                p.z -= math.copysign(amount * (0.75 + 0.5 * n) * 0.62, batida) if batida else 0
                p.y += amount * (0.26 * n2 + 0.12) if p.y > 0.45 else 0
                p.x += amount * 0.24 * n
                amassa = 0.05 if not queimado else 0.075
                p += Vector((n, n2, n * n2)) * amassa * step(0.25, 0.6, p.y)
                if p.y > cap: p.y -= step(cap, teto, p.y) * (0.06 + 0.1 * max(0, n2) + (0.14 if tomba == 180 else 0))
                move.append(k.m @ p)
            made = [k.bm.verts.new(p) for p in move]
            for t, color in tris:
                if modelo == 'caminhao' and not lona and name == 'Corpo' and min(points[i].z for i in t) < 1.0 and max(points[i].y for i in t) > 1.75: continue
                c = sum((points[i] for i in t), Vector()) / 3
                stain = noise.noise(Vector((c.x * 1.1 + seed * 2, c.y * 1.7, c.z * 1.1)))
                if color in pinturas or (modelo in ('caminhao', 'jipe') and color == 'ClothBrown' and name == 'Lona'):
                    if name == 'Lona': color = {'ClothOlive': 'ClothKhaki'}.get(cor, 'ClothKhaki') if not queimado else 'Rust'
                    elif faixa and faixa[1] < c.y < faixa[2]: color = faixa[0]
                    else: color = clara if color != 'TimberRed' else sombra
                    if queimado: color = 'Soot' if stain < 0.15 else 'Rust'
                    elif stain > 0.27: color = 'Rust'
                elif color in ('Flash', 'CrabShell'): color = 'EyeWhite' if not queimado else 'Black'
                elif queimado: color = 'Soot' if stain < 0.15 else 'Rust' if color not in ('Black', 'Rubber') else 'Black'
                try: f = k.bm.faces.new([made[i] for i in t])
                except ValueError: continue
                f.material_index = k.slot(color)
        vx, vy, vz = {'carro': (-0.42, 0.93, 0.53), 'picape': (-0.43, 1.04, 0.59), 'jipe': (-0.4, 1.05, 0.33), 'caminhao': (-0.6, 1.74, 2.5)}[modelo]
        k.tube((vx, vy, vz), (vx, vy - 0.26, vz + 0.4), 0.035, None, 6, 'Black' if not queimado else 'Rust')
        if modelo == 'caminhao':
            for s in (-1, 1): k.box((s * 0.9, 0.86, -2.92), (0.42, 0.34, 0.07), 'MetalDark' if not queimado else 'Rust')
        for i, (wx, wz) in enumerate(rodas[modelo]):
            for s in (-1, 1):
                if (i, s) in falta:
                    k.tube((s * (wx - 0.16), r + 0.04, wz), (s * (wx - 0.04), r + 0.04, wz), 0.11, None, 8, 'Rust')
                    if solido and abs(tomba) not in (90, 180): k.box((s * (wx - 0.17), (r - 0.05) / 2, wz), (0.26, r - 0.05, 0.36), 'ConcreteDark', (0, 8 * s, 0), 0.015)
                    continue
                shift = 0.0
                if batida and (wz > 0) == (batida > 0) and i == 0: shift = -math.copysign(abs(batida) * 0.2, batida)
                with k.frame(s * wx, r * 0.98 if abs(tomba) in (90, 180) else r * 0.9 + baixa, wz + shift, 90 + rng.uniform(-14, 14) * (1 if i == 0 else 0), 0, 0): wheel(k, r, r * 0.62, True, 'Soot' if queimado else 'Rubber')
        if abs(tomba) == 90: k.stack.pop()
        if solido:
            top = teto if modelo != 'jipe' else 1.2
            shift = at(0, -0.75 * teto / 1.7, 0) if abs(tomba) == 90 else Matrix()
            zf = comp - (abs(batida) * 0.4 if batida > 0 else 0)
            k.solid(k.m @ shift, [(sx * w, yy, zz) for sx in (-1, 1) for yy in (0.1, cap) for zz in (-comp, zf)])
            if modelo == 'caminhao': k.solid(k.m @ shift, [(sx * w, yy, zz) for sx in (-1, 1) for yy in (cap - 0.1, 3.0) for zz in (1.2, zf - 0.1)] )
            elif modelo != 'jipe': k.solid(k.m @ shift, [(sx * w * 0.78, yy, zz) for sx in (-1, 1) for yy, zz in ((cap - 0.05, -comp * 0.62 if modelo == 'carro' else -0.4), (cap - 0.05, comp * 0.42), (top - 0.08, -comp * 0.5 if modelo == 'carro' else -0.3), (top - 0.08, comp * 0.2))])
            if modelo == 'caminhao' and lona: k.solid(k.m @ shift, [(sx * w, yy, zz) for sx in (-1, 1) for yy in (cap - 0.1, 2.9) for zz in (-comp, 1.0)])


def onibus(k, v, x, z, yaw=0, cor='PlasterOchre', faixa='Airliner', roll=0, pitch=0, y=None, seed=1, aberto=True, sala=True):
    rng = random.Random(seed)
    chao = low_ground(x, z, 1.0) if y is None else y
    L, W, H0, H1 = 4.4, 1.22, 0.55, 2.75
    piso = 0.62
    with k.frame(x, chao - 0.1, z, yaw, pitch, roll):
        bloco(k, (-W, 0.38, -L), (W, piso, L), 'MetalDark', topo='MetalPlateDark')
        for s in (-1, 1):
            portas = [(-3.35, 0.95), (1.6, 0.95)] if s > 0 and aberto else []
            for c, w in portas:
                bloco(k, (min(s * (W - 0.3), s * (W + 0.32)), -0.05, c - w / 2 + 0.04), (max(s * (W - 0.3), s * (W + 0.32)), 0.36, c + w / 2 - 0.04), 'MetalPlateDark', topo='Hazard')
            cuts = sorted({-L, L} | {c + q * w / 2 for c, w in portas for q in (-1, 1)})
            for a, b in zip(cuts, cuts[1:]):
                mid = (a + b) / 2
                if any(abs(mid - c) < w / 2 for c, w in portas): continue
                n = max(1, round((b - a) / 1.15))
                bloco(k, (min(s * W, s * (W - 0.07)), 2.28, a), (max(s * W, s * (W - 0.07)), 2.5, b), cor)
                bloco(k, (min(s * W, s * (W - 0.07)), piso, a), (max(s * W, s * (W - 0.07)), 1.42, b), cor, base_='MetalDark')
                bloco(k, (min(s * (W + 0.015), s * W), 0.95, a), (max(s * (W + 0.015), s * W), 1.12, b), faixa, solido=False)
                for i in range(n + 1): bloco(k, (min(s * W, s * (W - 0.07)), 1.42, a + (b - a) * i / n - (0.045 if i else 0)), (max(s * W, s * (W - 0.07)), 2.28, a + (b - a) * i / n + (0.045 if i < n else 0)), cor, solido=False)
                k.solid(k.m, [(q, yy, zz) for q in (s * W, s * (W - 0.07)) for yy in (1.4, 2.3) for zz in (a, b)])
                v.push(k.m)
                for i in range(n):
                    if rng.random() < 0.45: continue
                    p0, p1 = a + (b - a) * i / n + 0.05, a + (b - a) * (i + 1) / n - 0.05
                    v.face([(s * (W - 0.035), 1.42, p0), (s * (W - 0.035), 1.42, p1), (s * (W - 0.035), 2.28 if rng.random() < 0.5 else 1.75, p1), (s * (W - 0.035), 2.28, p0)], 'Glass', False, True)
                v.stack.pop()
            bloco(k, (min(s * W, s * (W - 0.07)), 2.5, -L), (max(s * W, s * (W - 0.07)), 2.62, L), cor)
        for s in (-1, 1):
            zz = s * L
            a, b = min(zz, zz - s * 0.08), max(zz, zz - s * 0.08)
            bloco(k, (-W + 0.07, piso, a), (W - 0.07, 1.42, b), cor)
            for q in (-W + 0.07, -0.05, W - 0.17): bloco(k, (q, 1.42, a), (q + 0.1, 2.28, b), cor, solido=False)
            bloco(k, (-W + 0.07, 2.28, a), (W - 0.07, 2.62, b), cor)
            k.solid(k.m, [(q, yy, w) for q in (-W, W) for yy in (1.4, 2.3) for w in (a, b)])
            k.box((0, 0.6, zz + s * 0.06), (2.3, 0.24, 0.14), 'MetalPlateDark', bevel=0.03)
            for q in (-0.85, 0.85): k.box((q, 0.98, zz + s * 0.02), (0.34, 0.2, 0.06), 'EyeWhite' if s > 0 else 'HullRed', bevel=0.02)
        bloco(k, (-W - 0.02, 2.62, -L - 0.02), (W + 0.02, 2.74, L + 0.02), faixa, base_='PlasterCream')
        k.box((0.1, 2.8, -1.4), (1.2, 0.14, 1.6), 'MetalPlate', bevel=0.04)
        for i in range(6):
            for s in (-1, 1):
                zz = -3.0 + i * 1.15
                if s > 0 and (abs(zz + 3.35) < 0.9 or abs(zz - 1.6) < 0.95): continue
                if rng.random() < 0.12: continue
                with k.frame(s * 0.72, piso, zz, rng.uniform(-3, 3)):
                    k.box((0, 0.24, 0), (0.06, 0.46, 0.3), 'MetalDark')
                    k.box((0, 0.46, 0), (0.84, 0.12, 0.44), 'ClothNavy', bevel=0.03)
                    k.box((0, 0.84, -0.22), (0.84, 0.7, 0.1), 'ClothNavy', (0, -8, 0), 0.03)
        with k.frame(-0.62, piso, 3.45):
            k.box((0, 0.46, 0), (0.6, 0.14, 0.5), 'CharLeatherDark', bevel=0.03)
            k.box((0, 0.86, -0.24), (0.56, 0.7, 0.12), 'CharLeatherDark', (0, -8, 0), 0.03)
            k.tube((0, 0.5, 0.62), (0, 0.92, 0.4), 0.03, None, 6, 'MetalDark')
            k.path([(math.cos(q) * 0.22, 0.93 + math.sin(q) * 0.1, 0.4 - math.sin(q) * 0.2) for q in [math.tau * j / 10 for j in range(11)]], 0.022, 5, 'Black')
            k.tube((-0.22, 0.93, 0.4), (0.22, 0.93, 0.4), 0.02, None, 5, 'Black', smooth=False)
        for s in (-1, 1):
            for zz in (-2.6, 2.75):
                with k.frame(s * (W - 0.16), 0.42, zz, 90): wheel(k, 0.45, 0.3)
        if sala: spot_at(k, 'sala', (0, piso, -0.6), 0, (1.6, 3, 6.5))
    return piso


def cisterna(k, x, z, yaw=0, cor='Airliner', faixa='HullRed', seed=1, fura=True):
    carcaca(k, x, z, yaw, 'caminhao', cor, lona=False, seed=seed, falta=((0, 1),))
    with k.stand(x, z, yaw, 0.0, r=0.9):
        n = 18
        prof = [(-3.7, 0.55), (-3.6, 0.95), (-3.3, 1.12), (0.4, 1.12), (0.7, 0.95), (0.78, 0.55)]
        k.rings([[(math.cos(math.tau * i / n) * r, 2.42 + math.sin(math.tau * i / n) * r, zz) for i in range(n)] for zz, r in prof], lambda i, s: faixa if s in (0, 8, 17, 9) and i == 2 else cor, (True, True), True)
        for zz in (-2.8, -1.45, -0.1): k.rings([[(math.cos(math.tau * i / n) * r, 2.42 + math.sin(math.tau * i / n) * r, q) for i in range(n)] for q, r in ((zz - 0.06, 1.1), (zz - 0.06, 1.16), (zz + 0.06, 1.16), (zz + 0.06, 1.1))], 'MetalPlateDark', (False, False), True)
        for zz in (-2.4, -0.6): k.tube((0, 3.45, zz), (0, 3.68, zz), 0.3, None, 10, 'MetalPlate')
        for s in (-1, 1): k.box((s * 0.6, 1.24, -1.45), (0.16, 0.6, 4.0), 'MetalDark')
        k.solid(k.m, [(math.cos(math.tau * i / 8) * 1.1, 2.42 + math.sin(math.tau * i / 8) * 1.1, zz) for i in range(8) for zz in (-3.6, 0.7)])


def bau(k, x, z, yaw=0, cabine='EyeWhite', cor='HazmatSuit', seed=1, queimado=False, y=None):
    carcaca(k, x, z, yaw, 'caminhao', cabine, queimado, lona=False, seed=seed, y=y)
    chao = low_ground(x, z, 0.9) if y is None else y
    with k.frame(x, chao, z, yaw):
        y0, y1 = 1.32, 3.3
        bloco(k, (-1.2, y0, -3.45), (1.2, y0 + 0.1, 1.05), 'MetalPlate')
        bloco(k, (-1.2, y1 - 0.1, -3.45), (1.2, y1, 1.05), cor, base_='MetalPlateDark')
        for s in (-1, 1):
            a, b = sorted((s * 1.2, s * 1.12))
            bloco(k, (a, y0 + 0.1, -3.45), (b, y1 - 0.1, 1.05), cor)
            bloco(k, (min(s * 1.2, s * 1.215), 1.62, -3.4), (max(s * 1.2, s * 1.215), 1.86, 1.0), 'Black', solido=False)
            with k.frame(s * 1.22, 2.55, -1.2, 90 * s): trefoil(k, 0.46, 'Black')
        bloco(k, (-1.12, y0 + 0.1, 0.97), (1.12, y1 - 0.1, 1.05), cor)
        for s in (-1, 1):
            with k.frame(s * 1.16, y0 + 0.1, -3.45, s * 122): bloco(k, (min(0, -s * 1.1), 0, -0.03), (max(0, -s * 1.1), 1.76, 0.03), cor, solido=False)
        for i in range(2): barrel(k, -0.7 + 0.66 * i, 0.4, 40 * i, 'Hazard', y=y0 + 0.14)
        barrel(k, 0.5, -1.0, 80, 'Hazard', True, y0 + 0.1)


def ambulancia(k, x, z, yaw=0, seed=1):
    carcaca(k, x, z, yaw, 'caminhao', 'Airliner', lona=False, seed=seed)
    with k.stand(x, z, yaw, 0.0, r=0.9):
        y0, y1 = 1.32, 3.25
        bloco(k, (-1.2, y0, -3.45), (1.2, y0 + 0.1, 1.05), 'MetalPlate')
        bloco(k, (-1.2, y1 - 0.1, -3.45), (1.2, y1, 1.05), 'Airliner', base_='PlasterWhite')
        for s in (-1, 1):
            a, b = sorted((s * 1.2, s * 1.12))
            bloco(k, (a, y0 + 0.1, -3.45), (b, y1 - 0.1, 1.05), 'Airliner')
            bloco(k, (min(s * 1.205, s * 1.22), 1.9, -3.4), (max(s * 1.205, s * 1.22), 2.2, 1.0), 'HullRed', solido=False)
            with k.frame(s * 1.225, 2.62, -1.2, 90 * s):
                k.box((0, 0, 0), (0.7, 0.22, 0.02), 'HullRed')
                k.box((0, 0, 0), (0.22, 0.7, 0.021), 'HullRed')
        bloco(k, (-1.12, y0 + 0.1, 0.97), (1.12, y1 - 0.1, 1.05), 'Airliner', tras='PlasterWhite')
        for s in (-1, 1):
            with k.frame(s * 1.16, y0 + 0.1, -3.45, s * 122): bloco(k, (min(0, -s * 1.1), 0, -0.03), (max(0, -s * 1.1), 1.7, 0.03), 'Airliner', solido=False)
        k.box((-0.7, 1.82, -1.4), (0.62, 0.14, 1.9), 'ClothBlue', bevel=0.03)
        k.box((-0.7, 1.58, -1.4), (0.5, 0.34, 1.7), 'MetalPlate')
        k.box((0.85, 1.9, -0.4), (0.4, 0.9, 1.6), 'LabWhite', bevel=0.02)
        k.box((0, 3.3, 0.6), (1.5, 0.16, 0.3), 'HullRed', bevel=0.04)


