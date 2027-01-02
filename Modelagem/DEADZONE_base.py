import bpy, bmesh, math, random, os, sys
from mathutils import Matrix, Vector, Euler, noise
from ilhado_blender import *

shots = os.path.join(root, 'shots', 'blender')
os.makedirs(shots, exist_ok=True)
flat, blend, zone = 56.0, 14.0, 62.0
flip = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))


def step(a, b, v):
    t = min(1.0, max(0.0, (v - a) / (b - a)))
    return t * t * (3 - 2 * t)


def bump(v, middle, width):
    t = 1 - abs(v - middle) / width
    return 0.0 if t <= 0 else t * t * (3 - 2 * t)


def block(x, z, cx, cz, hx, hz, fade=6.0):
    ox, oz = max(0.0, abs(x - cx) - hx), max(0.0, abs(z - cz) - hz)
    return step(0, fade, math.hypot(ox, oz))


def crash(x, z):
    mound = math.hypot(x, z + 36)
    wave = 0.34 * math.sin(0.13 * x + 1.1) * math.cos(0.11 * z - 0.6) + 0.18 * math.sin(0.23 * x - 0.31 * z)
    axis = 2.4 * math.sin(z * 0.06)
    along = step(51, 43, z) * step(-13, -5, z)
    side = abs(x - axis)
    trench = -1.7 * (1 - step(2.4, 5.6, side)) + 1.05 * bump(side, 7.2, 3)
    pit = -2.6 * (1 - step(8.5, 16.5, mound))
    engine = math.hypot(x - 33, z - 22)
    scar = -1.0 * (1 - step(2.5, 6, engine)) + 0.6 * bump(engine, 6.6, 2.6)
    return wave * step(17, 25, mound) * (1 - along * (1 - step(7, 11, side))) + trench * along + pit + scar


def plant(x, z):
    wave = 0.24 * math.sin(0.12 * x + 0.4) * math.cos(0.1 * z + 1.9) + 0.12 * math.sin(0.27 * x + 0.21 * z)
    pads = min(block(x, z, 3, -24, 21, 17), block(x, z, 26, 4, 10, 8), step(15, 21, math.hypot(x + 35, z + 16)))
    pond = math.hypot(x - 37, z - 27)
    return wave * pads - 1.5 * (1 - step(5, 9.5, pond)) + 0.5 * bump(pond, 10.6, 2.6)


def crater(x, z, notch=True):
    distance = math.hypot(x, z + 4)
    angle = math.atan2(x, z + 4)
    edge = 33 + 1.6 * math.sin(3 * angle + 0.7) + 1.1 * math.sin(5 * angle + 2.1)
    wave = 0.3 * math.sin(0.1 * x + 0.9) * math.cos(0.12 * z) + 0.15 * math.sin(0.29 * x + 0.17 * z)
    height = wave * step(edge, edge + 10, distance)
    height -= 7.5 * (1 - step(13, edge - 1, distance))
    gate = bump(x, 0, 9) if z > 0 else 0.0
    height += 2.6 * bump(distance, edge + 2.5, 8.5) * (1 - gate)
    if not notch: return height
    t = block(x, z, 0, -31, 20, 16, 2.4)
    return -7.5 + (height + 7.5) * t


reliefs = {'ilha': crash, 'tundra': plant, 'deserto': crater}
theme = ['ilha']


def ground(x, z):
    d = math.hypot(x, z)
    return reliefs[theme[0]](x, z) * (1 - step(flat, flat + blend, d))


def grid_ground(x, z):
    s = 2.5
    gx, gz = x / s, z / s
    i, j = math.floor(gx), math.floor(gz)
    fx, fz = gx - i, gz - j
    h = [ground((i + a) * s, (j + b) * s) for a, b in ((0, 0), (1, 0), (0, 1), (1, 1))]
    if fx >= fz: return h[0] + fx * (h[1] - h[0]) + fz * (h[3] - h[1])
    return h[0] + fz * (h[2] - h[0]) + fx * (h[3] - h[2])


def low_ground(x, z, r):
    return min(ground(x + r * math.cos(a), z + r * math.sin(a)) for a in [i * math.pi / 4 for i in range(8)] + [0]) if r > 0 else ground(x, z)


lados_caixa = ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))


def monta_chanfro():
    eixo, saida = (0, 0, 1, 1, 2, 2), [([(v, i // 2) for v in q], (i,)) for i, q in enumerate(lados_caixa)]
    for i, q in enumerate(lados_caixa):
        for a, b in zip(q, q[1:] + q[:1]):
            j = next(j for j, p in enumerate(lados_caixa) if j != i and a in p and b in p)
            if i < j: saida.append(([(b, eixo[i]), (a, eixo[i]), (a, eixo[j]), (b, eixo[j])], (i, j)))
    for v in range(8):
        lados = [i for i, q in enumerate(lados_caixa) if v in q]
        par = (v >> 2 & 1) + (v >> 1 & 1) + (v & 1)
        saida.append(([(v, e) for e in ((0, 1, 2) if par % 2 else (0, 2, 1))], tuple(lados)))
    return saida


chanfro_caixa = monta_chanfro()


def casca_convexa(pontos):
    bm = bmesh.new()
    vs = [bm.verts.new(p) for p in pontos]
    bm.verts.index_update()
    out = bmesh.ops.convex_hull(bm, input=vs)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    faces = []
    for f in bm.faces:
        q = [v.index for v in f.verts]
        i = q.index(min(q))
        faces.append(q[i:] + q[:i])
    usados = sorted({i for q in faces for i in q})
    ordem = {v: i for i, v in enumerate(usados)}
    pts = [vs[i].co.copy() for i in usados]
    bm.free()
    return pts, [[ordem[i] for i in q] for q in sorted(faces)]


def turn(yaw=0, pitch=0, roll=0):
    a, b, c = math.radians(yaw), math.radians(pitch), math.radians(roll)
    y = Matrix(((math.cos(a), 0, math.sin(a)), (0, 1, 0), (-math.sin(a), 0, math.cos(a))))
    x = Matrix(((1, 0, 0), (0, math.cos(b), -math.sin(b)), (0, math.sin(b), math.cos(b))))
    z = Matrix(((math.cos(c), -math.sin(c), 0), (math.sin(c), math.cos(c), 0), (0, 0, 1)))
    return (y @ x @ z).to_4x4()


def at(x, y, z, yaw=0, pitch=0, roll=0, scale=1.0):
    if pitch == 0 and roll == 0 and scale == 1.0:
        c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
        return Matrix(((c + 0.0, 0, s + 0.0, x + 0.0), (0, 1, 0, y + 0.0), (0.0 - s, 0, c + 0.0, z + 0.0), (0, 0, 0, 1)))
    return Matrix.Translation((x, y, z)) @ turn(yaw, pitch, roll) @ Matrix.Scale(scale, 4)


class Kit:
    solids = []
    count = 0

    def __init__(self, name):
        self.name = name
        self.bm = bmesh.new()
        self.slots = []
        self.stack = [Matrix()]
        self.rng = random.Random(sum(ord(c) * (i + 3) for i, c in enumerate(name)))

    @property
    def m(self): return self.stack[-1]

    def push(self, matrix):
        self.stack.append(matrix if matrix is self.stack[-1] else self.m @ matrix)
        return self

    def __enter__(self): return self

    def __exit__(self, *_): self.stack.pop()

    def frame(self, x, y, z, yaw=0, pitch=0, roll=0, scale=1.0): return self.push(at(x, y, z, yaw, pitch, roll, scale))

    def stand(self, x, z, yaw=0, sink=0.0, pitch=0, roll=0, scale=1.0, r=0.0): return self.push(at(x, low_ground(x, z, r) - sink, z, yaw, pitch, roll, scale))

    def slot(self, name):
        if name not in self.slots: self.slots.append(name)
        return self.slots.index(name)

    def vert(self, p): return self.bm.verts.new(self.m @ Vector(p))

    def face(self, points, color, smooth=False, both=False):
        vs = [self.vert(p) for p in points]
        f = self.bm.faces.new(vs)
        f.material_index = self.slot(color)
        f.smooth = smooth
        if both:
            g = self.bm.faces.new([self.vert(p) for p in reversed(points)])
            g.material_index = f.material_index
            g.smooth = smooth
        return f

    def closed(self, faces, inside_out=False):
        bmesh.ops.recalc_face_normals(self.bm, faces=faces)
        if inside_out: bmesh.ops.reverse_faces(self.bm, faces=faces)

    def solid(self, matrix, points):
        Kit.solids.append([matrix @ Vector(p) for p in points])

    def box(self, c, s, color, rot=(0, 0, 0), bevel=0.0, solid=False, top=None, bottom=None):
        local = at(c[0], c[1], c[2], *rot)
        h = (s[0] / 2, s[1] / 2, s[2] / 2)
        corners = [(x * h[0], y * h[1], z * h[2]) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
        if solid: self.solid(self.m @ local, corners)
        m = self.m @ local
        cores = [self.slot(q) for q in (color, color, bottom or color, top or color, color, color)]
        vira = m.determinant() < 0
        novo, face = self.bm.verts.new, self.bm.faces.new
        corte = min(bevel, min(h) * 0.9)
        if corte <= 0:
            vs = [novo(m @ Vector(p)) for p in corners]
            for q, i in zip(lados_caixa, cores): face([vs[v] for v in (q[::-1] if vira else q)]).material_index = i
            return
        tira = [max(0.0, h[i] - corte / max(1e-9, m.col[i].to_3d().length)) for i in range(3)]
        vs = {(v, e): novo(m @ Vector([corners[v][i] if i == e else math.copysign(tira[i], corners[v][i]) for i in range(3)])) for v in range(8) for e in range(3)}
        for q, i in chanfro_caixa: face([vs[v] for v in (q[::-1] if vira else q)]).material_index = min(cores[j] for j in i)

    def hull(self, points, color, solid=False):
        pts, faces = casca_convexa([self.m @ Vector(p) for p in points])
        vs = [self.bm.verts.new(p) for p in pts]
        for q in faces: self.bm.faces.new([vs[i] for i in q]).material_index = self.slot(color)
        if solid: self.solid(self.m, points)

    def rings(self, rings, colors, caps=(True, True), smooth=False, inside_out=False, closed=True):
        n = len(rings[0])
        rows = [[self.vert(p) for p in ring] for ring in rings]
        faces = []
        for i in range(len(rows) - 1):
            for k in range(n if closed else n - 1):
                q = (rows[i][k], rows[i][(k + 1) % n], rows[i + 1][(k + 1) % n], rows[i + 1][k])
                q = [v for j, v in enumerate(q) if all((v.co - w.co).length > 1e-5 for w in q[:j])]
                if len(q) < 3: continue
                f = self.bm.faces.new(q)
                f.material_index = self.slot(colors(i, k) if callable(colors) else colors)
                f.smooth = smooth
                faces.append(f)
        for end, wanted in ((0, caps[0]), (-1, caps[1])):
            if not wanted: continue
            f = self.bm.faces.new(rows[end][::-1] if end == 0 else rows[end])
            f.material_index = self.slot(colors(0 if end == 0 else len(rows) - 2, 0) if callable(colors) else colors)
            faces.append(f)
        lado = self.volume([[v.co for v in row] for row in rows])
        if lado == 0: self.closed(faces, inside_out)
        elif (lado < 0) != inside_out:
            for f in faces: f.normal_flip()
        return faces

    def volume(self, rows):
        o = rows[0][0].copy()
        rows = [[p - o for p in row] for row in rows]
        n, soma, escala = len(rows[0]), 0.0, 0.0
        for a, b in zip(rows, rows[1:]):
            for k in range(n):
                p, q, r, s = a[k], a[(k + 1) % n], b[(k + 1) % n], b[k]
                soma += p.dot(q.cross(r)) + p.dot(r.cross(s))
                escala = max(escala, p.length, r.length)
        for row, sinal in ((rows[0], -1), (rows[-1], 1)):
            for q, r in zip(row[1:], row[2:]): soma += sinal * row[0].dot(q.cross(r))
        return 0 if abs(soma) < escala ** 3 * 1e-7 or abs(soma) < 1e-12 else soma

    def rise(self, faces):
        for f in faces:
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()

    def tube(self, a, b, r0, r1=None, sides=8, color='MetalDark', caps=(True, True), smooth=None, solid=False, twist=0.0):
        a, b = Vector(a), Vector(b)
        r1 = r0 if r1 is None else r1
        axis = (b - a)
        if axis.length < 1e-5: return
        axis.normalize()
        side = Vector((1, 0, 0)) if abs(axis.y) > 0.9 else Vector((0, 1, 0))
        u = axis.cross(side).normalized()
        v = axis.cross(u)
        angles = [twist + math.tau * (k + 0.5) / sides for k in range(sides)]
        rows = [[a + (u * math.cos(t) + v * math.sin(t)) * r0 for t in angles], [b + (u * math.cos(t) + v * math.sin(t)) * max(r1, 0.0005) for t in angles]]
        self.rings(rows, color, caps, sides >= 8 if smooth is None else smooth)
        if solid: self.solid(self.m, [p for row in rows for p in row])

    def path(self, points, radii, sides, color, caps=(True, True), smooth=True):
        pts = [Vector(p) for p in points]
        if not hasattr(radii, '__len__'): radii = [radii] * len(pts)
        rows = []
        ref = None
        for i, p in enumerate(pts):
            axis = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            if ref is None: ref = axis.cross(Vector((0, 1, 0)) if abs(axis.y) < 0.9 else Vector((1, 0, 0))).normalized()
            ref = (ref - axis * ref.dot(axis)).normalized()
            w = axis.cross(ref)
            rows.append([p + (ref * math.cos(math.tau * k / sides) + w * math.sin(math.tau * k / sides)) * radii[i] for k in range(sides)])
        self.rings(rows, color, caps, smooth)

    def blob(self, c, r, color, detail=1, jitter=0.0, seed=1, smooth=False, solid=False, noise_scale=0.0, squash=None):
        if not hasattr(r, '__len__'): r = (r, r, r)
        temp = bmesh.new()
        bmesh.ops.create_icosphere(temp, subdivisions=detail + 1, radius=1.0)
        rng = random.Random(seed)
        remap = {}
        for v in temp.verts:
            d = v.co.normalized()
            k = 1 + (rng.random() * 2 - 1) * jitter
            if noise_scale: k += noise.noise(Vector(d) * noise_scale + Vector((seed * 3.1, seed, 0))) * 0.35
            p = Vector((d.x * r[0] * k, d.y * r[1] * k, d.z * r[2] * k))
            if squash is not None: p.y = max(p.y, squash)
            remap[v] = self.vert(Vector(c) + p)
        faces = []
        for f in temp.faces:
            try: g = self.bm.faces.new([remap[v] for v in f.verts])
            except ValueError: continue
            d = f.calc_center_median().normalized()
            g.material_index = self.slot(color(d) if callable(color) else color)
            g.smooth = smooth
            faces.append(g)
        if solid: self.solid(self.m, [Vector(c) + Vector((v.co.normalized().x * r[0], max(v.co.normalized().y * r[1], squash if squash is not None else -1e9), v.co.normalized().z * r[2])) * 0.94 for v in temp.verts if len(temp.verts) < 50 or v.index % 3 == 0])
        temp.free()

    def rock(self, x, y, z, r, color, seed=1, solid=True, flat_y=0.75):
        self.blob((x, y, z), (r, r * flat_y, r * (0.8 + 0.4 * random.Random(seed).random())), color, 1, 0.16, seed, False, solid, 1.4)

    def bake(self, smooth_angle=None, weld=0.0):
        if len(self.bm.faces) == 0: return None
        if weld > 0: bmesh.ops.remove_doubles(self.bm, verts=self.bm.verts, dist=weld)
        if self.name.startswith('rocha'):
            smooth_angle = None
            for f in self.bm.faces: f.smooth = False
        self.bm.transform(flip)
        bmesh.ops.reverse_faces(self.bm, faces=self.bm.faces)
        mesh = bpy.data.meshes.new(self.name)
        liso = self.bm.faces.layers.int.get('liso')
        if liso and smooth_angle is not None:
            limite = math.radians(smooth_angle)
            for f in self.bm.faces: f.smooth = True
            for e in self.bm.edges: e.smooth = len(e.link_faces) == 2 and (e.calc_face_angle(0) <= limite or all(f[liso] & 1 for f in e.link_faces) and e.calc_face_angle(0) < 1.4)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for name in self.slots: mesh.materials.append(swatch(name))
        if smooth_angle is not None and not liso:
            mesh.shade_smooth()
            mesh.set_sharp_from_angle(angle=math.radians(smooth_angle))
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def empty(name, x, y, z):
    obj = bpy.data.objects.new(name, None)
    obj.location = flip @ Vector((x, y, z))
    bpy.context.scene.collection.objects.link(obj)
    return obj


def spot(kind, x, y, z, yaw=0.0, size=(1, 1, 1), tag=''):
    Kit.count += 1
    return empty('%s;%s;%.1f;%.2f;%.2f;%.2f;%d' % (kind, tag, yaw, size[0], size[1], size[2], Kit.count), x, y, z)


def ramp(k, a, b, width, color, t=0.1):
    a, b = k.m @ Vector(a), Vector(b)
    b.y = ground(b.x, b.z) - 0.06
    d = b - a
    side = Vector((d.z, 0, -d.x)).normalized() * width / 2
    up = side.cross(d).normalized()
    if up.y < 0: up = -up
    pts = [a - side, a + side, b + side * 0.82, b - side * 1.1]
    k.stack.append(Matrix())
    k.rings([[tuple(p - up * t) for p in pts], [tuple(p) for p in pts]], color, (True, True))
    k.solid(Matrix(), [tuple(p - up * h) for p in pts for h in (0, t * 2.5)])
    k.stack.pop()


def solids_to_objects():
    bpy.context.view_layer.update()
    for i, points in enumerate(Kit.solids):
        mesh = bpy.data.meshes.new('solido;%d' % i)
        pts, faces = casca_convexa([flip @ Vector(p) for p in points])
        mesh.from_pydata(pts, [], faces)
        mesh.materials.append(swatch('White'))
        obj = bpy.data.objects.new('solido;%d' % i, mesh)
        obj.hide_render = True
        bpy.context.scene.collection.objects.link(obj)


def shell(obj, name): return empty('casca;' + name, 0, 0, 0)


tints = {}


def show_ground(tint):
    s = 2.5
    n = 34
    bm = bmesh.new()
    layer = bm.loops.layers.color.new('Cor')
    grid = {}
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            grid[i, j] = bm.verts.new(flip @ Vector((i * s, ground(i * s, j * s), j * s)))
    for i in range(-n, n):
        for j in range(-n, n):
            for tri in (((i, j), (i + 1, j), (i + 1, j + 1)), ((i, j), (i + 1, j + 1), (i, j + 1))):
                f = bm.faces.new([grid[k] for k in tri])
                f.smooth = True
                cx, cz = sum(k[0] for k in tri) * s / 3, sum(k[1] for k in tri) * s / 3
                color = tint(cx, cz)
                for loop in f.loops: loop[layer] = (color[0], color[1], color[2], 1)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new('chao')
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new('chao', mesh)
    material = bpy.data.materials.new('chao')
    material.use_nodes = True
    tree = material.node_tree
    shader = next(k for k in tree.nodes if k.type == 'BSDF_PRINCIPLED')
    shader.inputs['Roughness'].default_value = 1
    attribute = tree.nodes.new('ShaderNodeVertexColor')
    attribute.layer_name = 'Cor'
    tree.links.new(attribute.outputs[0], shader.inputs['Base Color'])
    mesh.materials.append(material)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def studio(sky=(0.5, 0.55, 0.45), strength=0.6, sun=2.6, sun_angle=(50, 35)):
    scene = bpy.context.scene
    world = bpy.data.worlds.new('ceu')
    scene.world = world
    world.use_nodes = True
    background = next(k for k in world.node_tree.nodes if k.type == 'BACKGROUND')
    background.inputs[0].default_value = (*sky, 1)
    background.inputs[1].default_value = strength
    data = bpy.data.lights.new('sol', 'SUN')
    data.energy = sun
    data.angle = 0.02
    light = bpy.data.objects.new('sol', data)
    light.rotation_euler = (math.radians(sun_angle[0]), 0, math.radians(sun_angle[1]))
    scene.collection.objects.link(light)
    scene.view_settings.view_transform = 'Standard'
    for name in ('BLENDER_EEVEE_NEXT', 'BLENDER_EEVEE'):
        try:
            scene.render.engine = name
            break
        except TypeError: pass
    try: scene.eevee.taa_render_samples = 16
    except AttributeError: pass


def photo(name, eye, look, lens=26, size=(1100, 620)):
    scene = bpy.context.scene
    data = bpy.data.cameras.new('c')
    data.lens = lens
    data.clip_end = 600
    camera = bpy.data.objects.new('c', data)
    scene.collection.objects.link(camera)
    a, b = flip @ Vector(eye), flip @ Vector(look)
    camera.location = a
    camera.rotation_euler = (b - a).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.filepath = os.path.join(shots, name + '.png')
    bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(camera, do_unlink=True)


def args():
    return sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
