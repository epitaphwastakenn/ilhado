import bpy, math, os, struct, sys
import numpy as np

here = os.path.dirname(os.path.abspath(__file__))
root = os.path.dirname(here)
fauna = os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA')
shots = os.path.join(root, 'shots/mar')
os.makedirs(shots, exist_ok=True)


def abre(name):
    data = open(os.path.join(fauna, name + '.bytes'), 'rb').read()
    at = 12
    total = struct.unpack_from('<i', data, 8)[0]

    def text():
        nonlocal at
        n = struct.unpack_from('<i', data, at)[0]
        at += 4 + n
        return data[at - n:at].decode('utf8')
    bones, parts = {}, []
    for _ in range(total):
        name_, up = text(), text()
        pivot = np.array(struct.unpack_from('<3f', data, at))
        n, corners, _, count = struct.unpack_from('<4i', data, at + 12)
        at += 28
        names = [text() for _ in range(count)]
        if not n:
            bones[name_] = (pivot, up or None)
            continue
        raw = np.frombuffer(data, '<f4', n * 8, at).reshape(n, 8)
        at += n * 32
        f = np.frombuffer(data, '<i4', corners, at).reshape(-1, 3)
        at += corners * 4
        skin = np.frombuffer(data, np.dtype([('b', '<i4', 4), ('w', '<f4', 4)]), n, at)
        at += n * 32
        parts.append((name_, raw, f, names, skin))
    data = open(os.path.join(fauna, name + '_mov.bytes'), 'rb').read()
    at = 8
    count = struct.unpack_from('<i', data, at)[0]
    at += 4
    order = [text() for _ in range(count)]
    clips = {}
    n = struct.unpack_from('<i', data, at)[0]
    at += 4
    for _ in range(n):
        label = text()
        seconds, loop, stride, frames = struct.unpack_from('<fifi', data, at)
        at += 16
        rows = np.frombuffer(data, '<f4', frames * (3 + 4 * count), at).reshape(frames, -1)
        at += rows.size * 4
        clips[label] = (seconds, loop, rows[:, :3], rows[:, 3:].reshape(frames, count, 4))
    return bones, parts, order, clips


def matrix(q):
    x, y, z, w = q
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])


def posa(beast, clip=None, frame=0):
    bones, parts, order, clips = beast
    out = {}
    for i, name in enumerate(order):
        pivot, up = bones[name]
        turn = np.eye(3) if clip is None else matrix(clips[clip][3][frame][i])
        if up is None: out[name] = (turn, pivot + (0 if clip is None else clips[clip][2][frame]))
        else: out[name] = (out[up][0] @ turn, out[up][1] + out[up][0] @ (pivot - bones[up][0]))
    made = []
    for label, raw, f, names, skin in parts:
        R = np.array([out[n][0] for n in names])
        T = np.array([out[n][1] - out[n][0] @ bones[n][0] for n in names])
        p = sum(skin['w'][:, k, None] * (np.einsum('ijk,ik->ij', R[skin['b'][:, k]], raw[:, :3]) + T[skin['b'][:, k]]) for k in range(4))
        q = sum(skin['w'][:, k, None] * np.einsum('ijk,ik->ij', R[skin['b'][:, k]], raw[:, 3:6]) for k in range(4))
        made.append((label, p, q, raw[:, 6:8], f))
    return made


def material(name, label):
    key = name + label[:3]
    if key in bpy.data.materials: return bpy.data.materials[key]
    m = bpy.data.materials.new(key)
    m.use_nodes = True
    m.use_backface_culling = True
    shader = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    tex = m.node_tree.nodes.new('ShaderNodeTexImage')
    tex.image = bpy.data.images.load(os.path.join(fauna, name + '.png'))
    m.node_tree.links.new(tex.outputs[0], shader.inputs['Base Color'])
    shader.inputs['Roughness'].default_value = 0.5
    if label.startswith('Vidro'):
        m.node_tree.links.new(tex.outputs[1], shader.inputs['Alpha'])
        m.surface_render_method = 'BLENDED'
    path = os.path.join(fauna, name + '_luz.png')
    if os.path.exists(path):
        glow = m.node_tree.nodes.new('ShaderNodeTexImage')
        glow.image = bpy.data.images.load(path)
        m.node_tree.links.new(glow.outputs[0], shader.inputs['Emission Color'])
        shader.inputs['Emission Strength'].default_value = 1.2
    return m


def gira(yaw=0.0, pitch=0.0, roll=0.0):
    a, b, c = math.radians(yaw), math.radians(pitch), math.radians(roll)
    z = np.array([[math.cos(a), -math.sin(a), 0], [math.sin(a), math.cos(a), 0], [0, 0, 1]])
    x = np.array([[1, 0, 0], [0, math.cos(b), -math.sin(b)], [0, math.sin(b), math.cos(b)]])
    y = np.array([[math.cos(c), 0, math.sin(c)], [0, 1, 0], [-math.sin(c), 0, math.cos(c)]])
    return y @ x @ z


def poe(name, made, view, place):
    for label, p, n, uv, f in made:
        flip = lambda a: np.stack([-a[:, 0], -a[:, 2], a[:, 1]], 1)
        P, N = flip(p) @ view.T + np.array(place), flip(n) @ view.T
        a, b, c = (P[f[:, i]] for i in range(3))
        wrong = np.einsum('ij,ij->i', np.cross(b - a, c - a), N[f].sum(1)) < 0
        g = f.copy()
        g[wrong] = g[wrong][:, [0, 2, 1]]
        mesh = bpy.data.meshes.new(label)
        mesh.from_pydata(P.tolist(), [], g.tolist())
        layer = mesh.uv_layers.new(name='uv')
        layer.data.foreach_set('uv', uv[g.reshape(-1)].reshape(-1))
        mesh.polygons.foreach_set('use_smooth', [True] * len(g))
        mesh.normals_split_custom_set_from_vertices((N / np.linalg.norm(N, axis=1, keepdims=True)).tolist())
        mesh.materials.append(material(name, label))
        bpy.context.scene.collection.objects.link(bpy.data.objects.new(label, mesh))


def limpa():
    for o in list(bpy.context.scene.objects): bpy.data.objects.remove(o, do_unlink=True)


def luz(kind, energy, turn, color=(1, 1, 1)):
    data = bpy.data.lights.new('luz', kind)
    data.energy, data.color = energy, color
    o = bpy.data.objects.new('luz', data)
    o.rotation_euler = [math.radians(v) for v in turn]
    bpy.context.scene.collection.objects.link(o)


def bate(path, size, center, scale=None, eye=None, lens=35, back=(0.3, 0.42, 0.5), power=0.8):
    scene = bpy.context.scene
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    node = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    node.inputs[0].default_value, node.inputs[1].default_value = (*back, 1), power
    data = bpy.data.cameras.new('camera')
    data.clip_end = 500
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    if scale:
        data.type, data.ortho_scale = 'ORTHO', scale
        camera.location = (center[0], -200, center[1])
        camera.rotation_euler = (math.radians(90), 0, 0)
    else:
        from mathutils import Vector
        data.lens = lens
        camera.location = eye
        camera.rotation_euler = (Vector(center) - Vector(eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    for name in ('BLENDER_EEVEE', 'BLENDER_EEVEE_NEXT'):
        try:
            scene.render.engine = name
            break
        except TypeError: pass
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def folha(name, count=6):
    limpa()
    beast = abre(name)
    rest = posa(beast)
    points = np.concatenate([p for _, p, *_ in rest])
    low, high = points.min(0), points.max(0)
    L = high[2] - low[2]
    wide = max(L, high[0] - low[0]) * 1.06
    tall = max((high[1] - low[1]) * 1.25, (high[0] - low[0]) * 0.55, L * 0.34)
    views = [(0, 0), (90, 0), (0, 90), (0, -90), (40, 18), (145, 14)]
    total = wide * 3
    y = 0
    half = [max(tall, (high[0] - low[0]) * 0.62 if abs(v[1]) == 90 else tall) for v in views]
    for i, (yaw, pitch) in enumerate(views):
        col, row = i % 3, i // 3
        view = gira(90 if abs(pitch) == 90 else yaw, 0) if abs(pitch) != 90 else gira(0, pitch) 
        if abs(pitch) == 90: view = gira(0, 0, 90) @ gira(0, pitch)
        else: view = gira(0, pitch) @ gira(yaw)
        poe(name, rest, view, (col * wide, 0, -row * tall * 1.5))
    y = -tall * 1.5 * 2
    small = total / count
    rate = small / wide
    for clip, (seconds, loop, moves, turns) in beast[3].items():
        n = len(moves)
        for i in range(count):
            f = int(round(i * (n if loop else n - 1) / (count if loop else count - 1))) % n
            side = clip in ('nadar', 'correr') and os.environ.get('LADO') == '1'
            view = (gira(0, 0, 90) @ gira(0, 70)) if os.environ.get('CIMA') == '1' and clip not in ('comer', 'atacar') else gira(0, 12) @ gira(62)
            poe(name, [(a, p * rate, b, c, d) for a, p, b, c, d in posa(beast, clip, f)], view, (-wide / 2 + (i + 0.5) * small, 0, y))
        y -= max(tall * 1.35 * rate, small * 0.5)
    luz('SUN', 3.4, (35, 12, 25))
    luz('SUN', 1.0, (100, 0, -50), (0.7, 0.85, 1))
    top = tall * 0.8
    bottom = y + small * 0.1
    height = top - bottom
    w = 1900
    h = int(w * height / total)
    bate(os.path.join(shots, name + '.png'), (w, h), (wide, (top + bottom) / 2), max(total, height))
    print('FOLHA', name, w, h)


def perto(name):
    beast = abre(name)
    limpa()
    clip = next((c for c in ('atacar', 'comer') if c in beast[3]), None)
    n = len(beast[3][clip][2]) if clip else 1
    frame = int((0.42 if clip == 'atacar' else 0.26) * (n - 1))
    rest = posa(beast)
    points = np.concatenate([p for _, p, *_ in rest])
    L = points[:, 2].max() - points[:, 2].min()
    span = L * 0.42
    at = points[:, 2].max() - span * 0.42
    for i, (view, c) in enumerate([(gira(0, 8) @ gira(48), None), (gira(0, 4) @ gira(90), None), (gira(0, 8) @ gira(40), clip), (gira(0, -32) @ gira(35), clip), (gira(0, 50) @ gira(50), None), (gira(0, 2) @ gira(0), clip)]):
        made = posa(beast, c, frame) if c else rest
        spot = view @ np.array([0, -at, 0])
        poe(name, made, view, (i % 3 * span * 1.15 - spot[0], 60 * 0, -(i // 3) * span * 0.8 - spot[2]))
    luz('SUN', 3.4, (35, 12, 25))
    luz('SUN', 1.0, (100, 0, -50), (0.7, 0.85, 1))
    bate(os.path.join(shots, name + '_perto.png'), (1725, 800), (span * 1.15, -span * 0.4), span * 3.45)


if __name__ == '__main__':
    for name in sys.argv[sys.argv.index('--') + 1:]:
        if not name.startswith('-'): folha(name)
        if not name.startswith('-') and '-perto' in sys.argv: perto(name)
