import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

dark, steel, plate, black, brass, rust = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Black', 'Gold', 'Rust'
alive = ['GeodePink', 'LumeViolet', 'GeodePink', 'GeodePurple', 'GeodePink', 'LumeViolet']
gone = ['ClothGray', 'MetalPlate', 'SlateRock', 'MetalPlateDark', 'ClothGray', 'MetalPlate']

heart = [(10, 9.5, 0, 0), (30, 15.5, 0.6, 0.4), (62, 17.2, 0.2, 0.9), (92, 13.2, -0.8, 0.8)]
heartTip = (126, 1.6, 2.2)
facets = 6
grow = Matrix.Translation((0, 0, 10)) @ Matrix.Diagonal((1.2, 1.2, 1.2, 1)) @ Matrix.Translation((0, 0, -10))
stretch = [1.0, 0.86, 1.08, 0.94, 1.04, 0.9]


def corner(level, i):
    z, r, x, y = heart[level]
    a = math.tau * (i % facets) / facets + math.pi / 6
    lift = [0, 3, -4, 5, -2, 4][i % facets] * (1 if level in (2, 3) else 0.4)
    return Vector((x + math.cos(a) * r * stretch[i % facets], y + math.sin(a) * r * stretch[i % facets], z + lift))


def crystal(p, colors):
    bm = bmesh.new()
    rings = [[bm.verts.new(corner(level, i)) for i in range(facets)] for level in range(len(heart))]
    top = bm.verts.new((heartTip[1], heartTip[2], heartTip[0]))
    bm.faces.new(list(reversed(rings[0]))).material_index = p.color(colors[3])
    for level in range(1, len(rings)):
        for i in range(facets):
            j = (i + 1) % facets
            a, b, c, d = rings[level - 1][i], rings[level - 1][j], rings[level][j], rings[level][i]
            turn = (i + level) % 2 == 0
            tris = ((a, b, c), (a, c, d)) if turn else ((a, b, d), (b, c, d))
            for k, tri in enumerate(tris): bm.faces.new(tri).material_index = p.color(colors[(i + level * 2 + k) % len(colors)])
    for i in range(facets): bm.faces.new((rings[-1][i], rings[-1][(i + 1) % facets], top)).material_index = p.color(colors[(i * 2 + 1) % len(colors)])
    p.merge(bm)


def shard(p, colors, angle, foot, out, lean, radius, up):
    a = math.radians(angle)
    side = Vector((math.cos(a), math.sin(a), 0))
    base = side * out + Vector((0, 0, foot))
    axis = (Vector((0, 0, 1)) + side * lean).normalized()
    turn = Vector((0, 0, 1)).rotation_difference(axis).to_matrix().to_4x4()
    with p.under(Matrix.Translation(base) @ turn): p.gem(colors, (0, 0, 0), radius, up, up * 0.35, sides=5, waist=up * 0.16, turn=a, squash=0.88)


def stone(name, colors):
    p = Peca(name, smooth=6)
    with p.under(grow): crystal(p, colors)
    shard(p, colors, 2, 30, 18, 0.95, 8.0, 60)
    shard(p, colors, 196, 26, 18, 0.8, 8.6, 66)
    shard(p, colors, 308, 24, 17, 0.85, 7.0, 46)
    return p.finish()


def surface(turn, z):
    for level in range(1, len(heart)):
        i = int(turn) % facets
        f = turn - int(turn)
        low = corner(level - 1, i).lerp(corner(level - 1, i + 1), f)
        high = corner(level, i).lerp(corner(level, i + 1), f)
        if z <= high.z or level == len(heart) - 1:
            t = (z - low.z) / (high.z - low.z)
            return low.lerp(high, t)


def cracks(name, runs, width):
    p = Peca(name)
    for run in runs:
        path = []
        for k, (turn, z) in enumerate(run):
            at = surface(turn, z)
            path.append(at + Vector((at.x, at.y, 0)).normalized() * 0.25)
        with p.under(grow): p.sweep(black, path, [width * 0.5] + [width] * (len(path) - 2) + [width * 0.2], sides=4)
    return p.finish()


def claw():
    p = Peca('CristalGarra')
    p.lathe([(-16, 0, steel), (-16, 11, steel), (-16, 14.5, steel), (-13, 16.5, steel), (0, 16.5, dark), (2, 15, black), (5, 15, black), (6, 18.5, dark), (9, 20, dark), (15, 20, dark), (18, 18.5, steel), (18, 12, black), (13, 9, black), (13, 0, black)], sides=16)
    for i in range(8):
        a = math.tau * i / 8
        p.block(rust if i % 2 else plate, (math.cos(a) * 19.8, math.sin(a) * 19.8, 12), (3.4, 3.4, 4.6), 0.8, turn=(0, 0, math.degrees(a)))
    for i in range(3):
        a = math.tau * i / 3 - math.pi / 2
        with p.under(Matrix.Rotation(a, 4, 'Z')):
            spine = spline([(17.5, 0, 9), (22.5, 0, 26), (24.5, 0, 48), (22, 0, 68), (16.2, 0, 83)], 4)
            p.sweep(dark, spine, ramp([4.6, 4.2, 3.7, 3.0, 0.7], len(spine)), sides=6, up=(0, 1, 0), flat=1.25, tint=lambda k, side: steel if side in (0, 5) else dark)
            p.block(plate, (24.6, 0, 40), (5.5, 9.6, 6), 1)
            p.rod(brass, (26, 0, 40), (29, 0, 40), 2, sides=6, bevel=0.5)
            p.block(rust, (20.6, 0, 20), (6, 11.5, 8), 1.2, turn=(0, 14, 0))
    p.ring(steel, (0, 0, 40), (0, 0, 1), 25, 22.4, 4, sides=18, bevel=0.8)
    return p.finish()


def build():
    first = [[(0.5, 46), (0.75, 54), (0.35, 61), (0.7, 70), (0.45, 80)], [(3.4, 34), (3.7, 43), (3.3, 52), (3.6, 60)]]
    second = [[(1.5, 40), (1.2, 50), (1.65, 58), (1.35, 68), (1.6, 76), (1.4, 86)], [(4.5, 48), (4.8, 57), (4.3, 65), (4.6, 78)], [(2.5, 62), (2.2, 70), (2.7, 80)], [(5.5, 38), (5.2, 48), (5.7, 57), (5.4, 70)]]
    return [claw(), stone('CristalPedra', alive), stone('CristalApagado', gone), cracks('CristalTrincaA', first, 0.6), cracks('CristalTrincaB', second, 0.7)]


if __name__ == '__main__':
    reset()
    pieces = build()
    triangles(pieces)
    export('ATTACH/cristal')
    if '--fotos' in sys.argv:
        os.makedirs('v8/CRISTAL/shots/cristal', exist_ok=True)
        sets = {'vivo': (0, 1), 'gasto': (0, 1, 3, 4), 'apagado': (0, 2, 3, 4)}
        for name, picks in sets.items():
            for i, other in enumerate(pieces): other.hide_render = i not in picks
            preview('v8/CRISTAL/shots/cristal/%s.png' % name, size=420, objects=[pieces[i] for i in picks])
