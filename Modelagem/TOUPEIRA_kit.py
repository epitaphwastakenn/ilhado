from AR_kit import *

paint, paint_dark, steel, steel_dark, iron, worn, hot, stripe, ink = 'DrillPaint', 'DrillPaintDark', 'DrillSteel', 'DrillSteelDark', 'DrillIron', 'DrillWorn', 'DrillHot', 'Hazard', 'Black'


def polar(angle, r, z=0.0):
    a = math.radians(angle)
    return Vector((math.sin(a) * r, math.cos(a) * r, z))


def spot(angle, r, z=0.0, pitch=0.0):
    a = math.radians(angle)
    up = Vector((math.sin(a), math.cos(a), 0))
    side = Vector((math.cos(a), -math.sin(a), 0))
    base = Matrix((side, up, (0, 0, 1))).transposed()
    return Vector((up.x * r, up.y * r, z)), base @ Matrix.Rotation(math.radians(pitch), 3, 'X')


def steps(a, b, pace):
    count = max(1, int(math.ceil(abs(b - a) / pace)))
    return [a + (b - a) * i / count for i in range(count + 1)]


def shell(part, a0, a1, z0, z1, r, thick, color, bevel=0.025, pace=11.25, slope=0.0, edge=None, angle=30, cut=0.0):
    turn_bevel = math.degrees(bevel / r)
    angles = [a0] + steps(a0 + turn_bevel, a1 - turn_bevel, pace) + [a1]
    rows = [z0, z0 + bevel, z1 - bevel, z1]
    bm = bmesh.new()
    n, m = len(angles), len(rows)

    def reach(z): return r + slope * (z - z0)

    def at(i, z, radius):
        a = angles[i]
        if cut:
            side = min(1.0, min(a - a0, a1 - a) / math.degrees(cut / r))
            middle = (z0 + z1) / 2
            z = middle + (z - middle) * (1 - (1 - side) * cut * 2 / (z1 - z0))
        return bm.verts.new(P(*polar(a, radius, z)))
    top = [[at(i, z, reach(z) - (bevel if i in (0, n - 1) or j in (0, m - 1) else 0)) for j, z in enumerate(rows)] for i in range(n)]
    low = [[at(i, z, reach(z) - thick) for z in (z0, z1)] for i in range(n)]
    for i in range(n - 1):
        for j in range(m - 1):
            face = bm.faces.new((top[i][j], top[i + 1][j], top[i + 1][j + 1], top[i][j + 1]))
            if edge and (j != 1 or i in (0, n - 2)): face.material_index = 1
        bm.faces.new((low[i][0], low[i + 1][0], top[i + 1][0], top[i][0])).material_index = 1 if edge else 0
        bm.faces.new((low[i][1], low[i + 1][1], top[i + 1][-1], top[i][-1])).material_index = 1 if edge else 0
        bm.faces.new((low[i][0], low[i + 1][0], low[i + 1][1], low[i][1])).material_index = 1 if edge else 0
    for i in (0, n - 1): bm.faces.new((low[i][0], top[i][0], top[i][1], top[i][2], top[i][3], low[i][1])).material_index = 1 if edge else 0
    part.absorb(closed(bm), [color, edge] if edge else [color], angle=angle)


def hoop(part, z, r, wide, thick, color, seg=32, bevel=0.02, angle=30):
    half = wide / 2
    lathe(part, (0, 0, z), [(r - thick, -half), (r - bevel, -half), (r, -half + bevel), (r, half - bevel), (r - bevel, half), (r - thick, half), (r - thick, -half)], color, (0, 0, 1), seg, angle, capped=False)


def bolts(part, z, r, count, color, size=0.032, lift=0.02, start=0.0, skip=None):
    for k in range(count):
        a = start + 360 * k / count
        if skip and skip((a + 360) % 360): continue
        bolt(part, polar(a, r, z), polar(a, 1), size, lift, color)


def bolt(part, at, normal, size, lift, color, seg=6):
    lathe(part, Vector(at) - Vector(normal) * 0.01, [(size, 0), (size, lift * 0.6 + 0.01), (size * 0.72, lift + 0.01)], color, normal, seg)


def stripes(part, a0, a1, z0, z1, r, count, lean=0.7, lift=0.006, slope=0.0, color=ink, pace=9.0):
    wide = (a1 - a0) / count
    shift = lean * wide
    for k in range(count):
        ribbon_arc(part, a0 + wide * k, wide * 0.5, shift, z0, z1, r + lift, color, a0, a1, slope)


def ribbon_arc(part, start, wide, shift, z0, z1, r, color, low, high, slope=0.0, cuts=3):
    bm = bmesh.new()
    rows = []
    for i in range(cuts + 1):
        t = i / cuts
        z = z0 + (z1 - z0) * t
        left, right = start + shift * t, start + wide + shift * t
        spots = [max(low, min(high, left + (right - left) * j / 3)) for j in range(4)]
        rows.append([bm.verts.new(P(*polar(a, r + slope * (z - z0), z))) for a in spots])
    for a, b in zip(rows, rows[1:]):
        for j in range(3):
            if (a[j].co - a[j + 1].co).length < 1e-4 and (b[j].co - b[j + 1].co).length < 1e-4: continue
            bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    outward(bm)
    part.absorb(bm, [color], angle=60)


def outward(bm):
    bm.normal_update()
    for face in bm.faces:
        c = U(face.calc_center_median())
        n = U(face.normal)
        if n.x * c.x + n.y * c.y < 0: face.normal_flip()
    bm.normal_update()


digits = {
    '0': [((0.1, 0), (0.9, 0), (1, 0.12), (1, 0.88), (0.9, 1), (0.1, 1), (0, 0.88), (0, 0.12)), ((0.3, 0.2), (0.7, 0.2), (0.7, 0.8), (0.3, 0.8))],
}


def stencil(part, text, angle, z, r, high, color, lift=0.007, flip=1, slope=0.0):
    font = {'0': ['0111', '1001', '1001', '1001', '1110'], '1': ['010', '110', '010', '010', '111'], '2': ['1110', '0001', '0110', '1000', '1111'], '4': ['1001', '1001', '1111', '0001', '0001'], '7': ['1111', '0001', '0010', '0100', '0100'], '-': ['000', '000', '111', '000', '000'], 'T': ['11111', '00100', '00100', '00100', '00100'], 'P': ['1110', '1001', '1110', '1000', '1000'], 'E': ['1111', '1000', '1110', '1000', '1111'], 'R': ['1110', '1001', '1110', '1010', '1001'], 'I': ['1', '1', '1', '1', '1'], 'G': ['0111', '1000', '1011', '1001', '0110'], 'O': ['0110', '1001', '1001', '1001', '0110'], ' ': ['00'] * 5}
    cell = high / 5
    wide = sum(len(font[c][0]) + 1 for c in text) - 1
    at = -wide * cell / 2
    for c in text:
        for row, line in enumerate(font[c]):
            run = 0
            for col, mark in enumerate(line + '0'):
                if mark == '1': run += 1
                elif run:
                    a, b = at + (col - run) * cell, at + col * cell
                    up, down = high / 2 - row * cell, high / 2 - (row + 1) * cell - 0.0005
                    patch(part, angle, z, r, flip, a, b, down, up, color, lift, slope)
                    run = 0
        at += (len(font[c][0]) + 1) * cell


def patch(part, angle, z, r, flip, a, b, down, up, color, lift, slope=0.0):
    bm = bmesh.new()
    rows = []
    for v in (down, up):
        tilt = angle - math.degrees(v / r) * (1 if math.sin(math.radians(angle)) > 0 else -1)
        rows.append([bm.verts.new(P(*polar(tilt, r + lift + slope * (z + flip * u), z + flip * u))) for u in (a, b)])
    bm.faces.new((rows[0][0], rows[0][1], rows[1][1], rows[1][0]))
    outward(bm)
    part.absorb(bm, [color], angle=60)


def pick(part, at, aim, size=1.0, tip=hot, body=steel_dark, seg=8):
    aim = Vector(aim).normalized()
    lathe(part, Vector(at) - aim * 0.05 * size, [(0.075 * size, 0), (0.08 * size, 0.09 * size), (0.055 * size, 0.13 * size), (0.055 * size, 0.17 * size, worn), (0.04 * size, 0.24 * size, worn), (0.0, 0.36 * size, tip)], body, aim, seg, 30)


def tooth(part, at, base, size, color=worn, tip=hot):
    w, h, d = size
    at = Vector(at)
    rows = [(-0.5, 0.0, 1.0, 1.0), (0.0, 0.42, 0.92, 0.8), (0.32, 0.85, 0.78, 0.45), (0.5, 1.0, 0.62, 0.12)]
    bm = bmesh.new()
    rings = []
    for lean, up, wide, deep in rows:
        rings.append([bm.verts.new(P(*(at + base @ Vector((sx * w / 2 * wide, up * h, lean * d * 0.6 + sz * d / 2 * deep))))) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
    for i, (a, b) in enumerate(zip(rings, rings[1:])):
        for k in range(4): bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k])).material_index = 1 if i == 2 else 0
    bm.faces.new(rings[0])
    bm.faces.new(rings[-1]).material_index = 1
    part.absorb(closed(bm), [color, tip], angle=20)


def beam(part, a, b, wide, high, color, up=(0, 1, 0), bevel=0.02, end=None):
    a, b = Vector(a), Vector(b)
    along = (b - a).normalized()
    up = Vector(up)
    up = (up - along * up.dot(along)).normalized()
    side = up.cross(along)
    rot = Matrix((side, up, along)).transposed()
    block(part, (a + b) / 2, (wide, high, (b - a).length), color, bevel, rot, top=end)


def studio(path, eye, target, fov=50, size=(960, 640), dark=False, extra=()):
    scene = bpy.context.scene
    made = []

    def lamp(kind, energy, place=None, rotation=(0, 0, 0), color=(1, 1, 1), radius=0.3):
        data = bpy.data.lights.new('luz', kind)
        data.energy = energy
        data.color = color
        if kind == 'POINT': data.shadow_soft_size = radius
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = rotation
        if place: light.location = P(*place)
        scene.collection.objects.link(light)
        made.append(light)
    if dark:
        lamp('SUN', 0.12, None, (math.radians(40), 0, math.radians(30)), (0.6, 0.75, 1))
        for entry in extra: lamp('POINT', *entry)
    else:
        lamp('SUN', 3.0, None, (math.radians(48), 0, math.radians(35)))
        lamp('SUN', 0.9, None, (math.radians(65), 0, math.radians(215)))
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.012, 0.014, 0.02, 1) if dark else (0.32, 0.42, 0.52, 1)
    background.inputs[1].default_value = 1.0 if dark else 0.7
    data = bpy.data.cameras.new('camera')
    data.angle = math.radians(fov)
    data.clip_start, data.clip_end = 0.02, 200
    camera = bpy.data.objects.new('camera', data)
    camera.location = P(*eye)
    camera.rotation_euler = (P(*target) - P(*eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
