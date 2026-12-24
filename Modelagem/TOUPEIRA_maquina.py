from TOUPEIRA_corpo import *
from TOUPEIRA_broca import *
from TOUPEIRA_membros import *

shots = os.path.join(root, 'shots', 'toupeira')
grow = 1.15
places = {'Seg0': 2.55, 'Seg1': 0.5, 'Seg2': -1.42, 'Seg3': -3.34}
order = list(places)
pods = [(1, 152, 0.0), (1, 208, 0.0), (2, 152, 0.0), (2, 208, 0.0), (3, 152, 0.3), (3, 208, 0.3)]
shoes = [(1, 56, 0.0), (1, -56, 0.0)]
pod_r, head_z, petal_base, hinge_r, shoulder_x, elbow_z = 1.33, 0.87, 0.32, 0.62, 1.42, 0.92


def joints():
    part = Part('Juntas')
    gaps = [(places[a] - 0.84, places[b] + 0.84) for a, b in zip(order, order[1:])]
    for front, back in gaps:
        a, b = front + 0.12, back - 0.12
        lathe(part, (0, 0, 0), [(1.06 + (0.075 if i % 2 else 0.0), a + (b - a) * i / 8) for i in range(9)], 'Rubber', (0, 0, 1), 28, 60, False)
        for angle, r, color, size in ((24, 1.2, 'Rubber', 0.05), (-24, 1.2, 'CopperWorn', 0.04), (74, 1.18, 'Red', 0.036), (-70, 1.2, 'Rubber', 0.055), (-79, 1.18, paint_dark, 0.034), (106, 1.2, 'Rubber', 0.045), (164, 1.2, 'Rubber', 0.05), (196, 1.2, 'CopperWorn', 0.036)):
            p, q = polar(angle, r, front + 0.22), polar(angle + 3, r, back - 0.22)
            tube(part, curve([p, polar(angle, r + 0.05, front - 0.02), polar(angle + 1.5, r + 0.11, (front + back) / 2), polar(angle + 3, r + 0.05, back + 0.02), q], 4), size, color, 7)
    obj = part.build()
    groups = [obj.vertex_groups.new(name=name) for name in order]
    for v in obj.data.vertices:
        z = U(v.co).z
        for i, (front, back) in enumerate(gaps):
            if z > front + 0.4 or z < back - 0.4: continue
            t = min(1, max(0, (front + 0.06 - z) / (front - back + 0.12)))
            t = t * t * (3 - 2 * t)
            if t < 1: groups[i].add([v.index], 1 - t, 'REPLACE')
            if t > 0: groups[i + 1].add([v.index], t, 'REPLACE')
    obj['pele'] = True
    return obj


def world(at, rot=None):
    rot = rot or Matrix.Identity(3)
    columns = [P(*(rot @ U(Vector(axis)))) for axis in ((1, 0, 0), (0, 1, 0), (0, 0, 1))]
    return Matrix.Translation(P(*at)) @ Matrix(columns).transposed().to_4x4()


def assemble(objects, opened=0.0, stroke=None, wheel_turn=0.0, only=None):
    made = []

    def put(name, matrix):
        if only and name not in only: return
        copy = bpy.data.objects.new(name + '_c', objects[name].data)
        copy.matrix_world = matrix
        bpy.context.scene.collection.objects.link(copy)
        made.append(copy)
    seg = {name: Vector((0, 0, z)) for name, z in places.items()}
    for name, holder in (('Escudo', 'Seg0'), ('Farois', 'Seg0'), ('Tronco', 'Seg1'), ('Motor', 'Seg2'), ('Cauda', 'Seg3')): put(name, world(seg[holder]))
    put('Juntas', world((0, 0, 0)))
    head = seg['Seg0'] + Vector((0, 0, head_z))
    put('Fornalha', world(head - Vector((0, 0, 0.1))))
    put('Miolo', world(head + Vector((0, 0, 0.7 + opened * 0.012))))
    put('RodaFora', world(head, turn(0, 0, wheel_turn)))
    for k in range(petals):
        roll = Matrix.Rotation(math.radians(360 / petals * k - wheel_turn * 2), 3, 'Z')
        pivot = Vector((0, hinge_r, 0))
        tilt = Matrix.Rotation(math.radians(-opened), 3, 'X')
        put('Petala', world(head + Vector((0, 0, petal_base + opened * 0.006)) + roll @ (pivot - tilt @ pivot), roll @ tilt))
    put('Turbina', world(seg['Seg3'] + Vector((0, 0, -0.74))))
    for index, angle, z in pods:
        roll = Matrix.Rotation(math.radians(180 - angle), 3, 'Z')
        at = seg['Seg%d' % index] + polar(angle, pod_r, z)
        put('Lagarta', world(at, roll))
        put('Esteira0', world(at, roll))
    for index, angle, z in shoes: put('Sapata', world(seg['Seg%d' % index] + polar(angle, 1.32, z), Matrix.Rotation(math.radians(-angle), 3, 'Z')))
    stroke = stroke or {1: (180, 0, 0), -1: (180, 0, 0)}
    for s in (1, -1):
        yaw, pitch, elbow = stroke[s]
        base = seg['Seg0'] + Vector((s * shoulder_x, 0, 0.02))
        flip = Matrix.Diagonal((s, 1, 1))
        arm = Matrix.Rotation(math.radians(s * yaw), 3, 'Y') @ Matrix.Rotation(math.radians(pitch), 3, 'X') @ flip
        wrist = Matrix.Rotation(math.radians(s * (yaw + elbow)), 3, 'Y') @ Matrix.Rotation(math.radians(pitch), 3, 'X') @ flip
        put('Braco', world(base, arm))
        put('Mao', world(base + arm @ Vector((0, 0, elbow_z)), wrist))
    return made


def build():
    made = [f() for f in (furnace, core, wheel, petal, shield, lens, power, engine, tail, fan, pod, shoe, upper_arm, hand)] + pistons() + [tread(k) for k in range(6)]
    return [part.build() for part in made] + [joints()]


def flags(name):
    found = [a for a in args if a.startswith(name + '=')]
    return found[0].split('=', 1)[1].split(',') if found else None


if __name__ == '__main__':
    reset()
    objects = build()
    report(objects)
    if 'exporta' in args:
        for obj in objects: obj.data.transform(Matrix.Scale(grow, 4))
        export('TOUPEIRA/maquina')
    if 'fotos' in args:
        os.makedirs(shots, exist_ok=True)
        for obj in objects: obj.hide_render = True
        table = {obj.name: obj for obj in objects}
        dig = {1: (58, 24, -14), -1: (112, 14, 14)}
        views = {
            'frente': ((1.6, 0.3, 11.2), (0.2, -0.1, 3.0), 40, 0, None),
            'lado': ((9.5, 1.2, 0.6), (0, 0, 0.2), 60, 0, None),
            'tres': ((5.6, 2.6, 8.2), (0, -0.1, 1.2), 50, 0, dig),
            'atras': ((-4.4, 2.2, -8.4), (0, 0, -1.4), 48, 0, dig),
            'baixo': ((4.2, -1.2, 5.6), (0, -0.4, 0.6), 60, 0, dig),
            'escuro': ((0.7, -0.4, 9.4), (0, -0.05, 3.0), 46, 26, dig),
            'p_escudo': ((3.4, 1.8, 4.6), (0.6, 0.6, 2.4), 50, 0, dig),
            'p_tronco': ((4.2, 0.7, 0.9), (0.9, 0.1, 0.4), 42, 0, dig),
            'p_motor': ((3.2, 2.4, -0.6), (0.6, 0.5, -1.6), 48, 0, dig),
            'p_cauda': ((2.6, 0.6, -6.6), (0.3, 0, -3.6), 44, 0, dig),
            'p_baixo': ((3.0, -2.6, 1.0), (0.3, -1.0, -0.6), 60, 0, dig),
            'p_garra': ((4.6, 0.2, 5.0), (2.3, -0.9, 3.4), 40, 0, dig),
        }
        chosen = flags('v')
        for name, (eye, target, fov, opened, stroke) in views.items():
            if chosen and name not in chosen: continue
            copies = assemble(table, opened, stroke, 8)
            for copy in copies:
                for slot in copy.data.materials: slot.use_backface_culling = True
            studio(os.path.join(shots, name + '.png'), eye, target, fov, (1100, 720), name == 'escuro', [(420, (0, 0, 4.3), (0, 0, 0), (1, 0.42, 0.12)), (160, (0, 0.2, 7.0), (0, 0, 0), (1, 0.6, 0.3))])
            for copy in copies: bpy.data.objects.remove(copy, do_unlink=True)
        print('FOTOS', shots)
