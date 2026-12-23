from ilhado_blender import *
import bmesh, sys

reach = 5.7
spread = math.radians(39)
chord = 2.95
cells = 9
steps = 6
stations = [0, 0.05, 0.13, 0.25, 0.42, 0.6, 0.8, 1]
upper = [0.27, 0.37, 0.43, 0.45, 0.41, 0.31, 0.16, 0.025]
lower = [0.02, 0.0, -0.01, -0.015, -0.01, 0.0, 0.0, 0.0]
colors = ['ClothOrange', 'ClothOlive', 'ClothOlive', 'Canvas', 'ClothOlive', 'Canvas', 'ClothOlive', 'ClothOlive', 'ClothOrange']


def P(x, y, z): return Vector((-x, -z, y))


def blend(values, t):
    for i in range(len(stations) - 1):
        if t <= stations[i + 1]:
            f = (t - stations[i]) / (stations[i + 1] - stations[i])
            return values[i] + (values[i + 1] - values[i]) * f
    return values[-1]


def length_at(u): return chord * (1 - 0.13 * u * u)


def place(u, t, height, billow=0.0):
    angle = u * spread
    r = reach + height + billow
    return P(math.sin(angle) * r, math.cos(angle) * r, length_at(u) * (0.52 - t) + 0.12)


class Shape:
    def __init__(self, name):
        self.name, self.bm, self.colors, self.seams = name, bmesh.new(), [], set()

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def vert(self, p): return self.bm.verts.new(p)

    def face(self, corners, color, outward=None, smooth=True):
        corners = [c for i, c in enumerate(corners) if c not in corners[:i]]
        if len(corners) < 3: return
        f = self.bm.faces.new(corners)
        f.material_index, f.smooth = self.slot(color), smooth
        f.normal_update()
        if outward is not None and f.normal.dot(outward) < 0: f.normal_flip()

    def build(self, angle=40):
        limit = math.radians(angle)
        self.bm.normal_update()
        for edge in self.bm.edges:
            if len(edge.link_faces) != 2 or edge.calc_face_angle(0.0) > limit or edge.link_faces[0].material_index != edge.link_faces[1].material_index or all(v in self.seams for v in edge.verts): edge.smooth = False
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for color in self.colors: mesh.materials.append(swatch(color))
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def tube(shape, points, radius, color, sides=3):
    rings = []
    for i, p in enumerate(points):
        ahead = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
        side = ahead.cross(Vector((0.3, 0.9, 0.31))).normalized()
        over = ahead.cross(side)
        rings.append([shape.vert(p + (side * math.cos(a) + over * math.sin(a)) * radius) for a in (2 * math.pi * k / sides for k in range(sides))])
    for i in range(len(rings) - 1):
        middle = (points[i] + points[i + 1]) / 2
        for k in range(sides):
            quad = [rings[i][k], rings[i][(k + 1) % sides], rings[i + 1][(k + 1) % sides], rings[i + 1][k]]
            shape.face(quad, color, sum((v.co for v in quad), Vector()) / 4 - middle)
    for ring, way in ((rings[0], points[0] - points[1]), (rings[-1], points[-1] - points[-2])): shape.face(list(ring), color, way, False)


def strap(shape, points, wide, thick, color, across):
    rings = []
    for i, p in enumerate(points):
        ahead = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
        side = (across - ahead * across.dot(ahead)).normalized()
        over = ahead.cross(side)
        rings.append([shape.vert(p + side * (wide * a) + over * (thick * b)) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
    for i in range(len(rings) - 1):
        middle = (points[i] + points[i + 1]) / 2
        for k in range(4):
            quad = [rings[i][k], rings[i][(k + 1) % 4], rings[i + 1][(k + 1) % 4], rings[i + 1][k]]
            shape.face(quad, color, sum((v.co for v in quad), Vector()) / 4 - middle, False)
    for ring, way in ((rings[0], points[0] - points[1]), (rings[-1], points[-1] - points[-2])): shape.face(list(ring), color, way, False)


def box(shape, center, half, color):
    corners = [shape.vert(center + Vector((x * half[0], y * half[1], z * half[2]))) for z in (-1, 1) for y in (-1, 1) for x in (-1, 1)]
    for f in ((0, 1, 3, 2), (4, 5, 7, 6), (0, 1, 5, 4), (2, 3, 7, 6), (0, 2, 6, 4), (1, 3, 7, 5)):
        quad = [corners[i] for i in f]
        shape.face(quad, color, sum((v.co for v in quad), Vector()) / 4 - center, False)


def canopy():
    shape = Shape('velame')
    columns = cells * steps
    top, bottom = [], []
    for c in range(columns + 1):
        u = c / columns * 2 - 1
        puff = math.sin(math.pi * (c % steps) / steps)
        tops, bottoms = [], []
        for s, t in enumerate(stations):
            lift = puff * 0.15 * (1 - 0.55 * t) * (0.55 if s == 0 else 1)
            tops.append(shape.vert(place(u, t, upper[s], lift)))
            bottoms.append(shape.vert(place(u, max(t, 0.05) if s == 0 else t + (0.03 if s == 1 else 0), lower[s], -puff * 0.045 * (1 - t))))
        top.append(tops)
        if c % steps == 0: shape.seams.update(tops + bottoms)
        bottom.append(bottoms)
    for c in range(columns):
        color = colors[c // steps]
        u = (c + 0.5) / columns * 2 - 1
        out = place(u, 0.5, 1) - place(u, 0.5, 0)
        for s in range(len(stations) - 1):
            shape.face([top[c][s], top[c + 1][s], top[c + 1][s + 1], top[c][s + 1]], color, out)
            shape.face([bottom[c][s], bottom[c + 1][s], bottom[c + 1][s + 1], bottom[c][s + 1]], color, -out)
        shape.face([top[c][-1], top[c + 1][-1], bottom[c + 1][-1], bottom[c][-1]], color, P(0, 0, -1))
    for side, column in ((-1, 0), (1, columns)):
        way = P(math.cos(spread) * side, -math.sin(spread), 0)
        for s in range(len(stations) - 1): shape.face([top[column][s], top[column][s + 1], bottom[column][s + 1], bottom[column][s]], colors[0], way)
    for cell in range(cells):
        first = cell * steps
        outer = [top[first + i][0] for i in range(steps + 1)] + [bottom[first + i][0] for i in range(steps, -1, -1)]
        middle = sum((v.co for v in outer), Vector()) / len(outer)
        back = P(0, 0, -0.42)
        inner = [shape.vert(middle + (v.co - middle) * 0.8 + back) for v in outer]
        for i in range(len(outer)):
            j = (i + 1) % len(outer)
            quad = [outer[i], outer[j], inner[j], inner[i]]
            shape.face(quad, 'ClothBlack', middle + back * 0.5 - sum((v.co for v in quad), Vector()) / 4)
        shape.face(inner, 'ClothBlack', P(0, 0, 1), False)
    for side in (-1, 1):
        flap(shape, side)
    return shape


def flap(shape, side):
    ts = [0.05, 0.25, 0.5, 0.78]
    drops = [0.42, 0.55, 0.42, 0.06]
    rows = []
    for t, drop in zip(ts, drops):
        edge = place(side, t, 0.0)
        down = place(side * 1.035, t, -drop)
        thick = P(math.cos(spread) * side, -math.sin(spread), 0) * 0.011
        rows.append([shape.vert(edge + thick), shape.vert(down + thick), shape.vert(down - thick), shape.vert(edge - thick)])
    way = P(math.cos(spread) * side, -math.sin(spread), 0)
    for a, b in zip(rows, rows[1:]):
        shape.face([a[0], b[0], b[1], a[1]], 'ClothOrange', way)
        shape.face([a[3], b[3], b[2], a[2]], 'ClothOrange', -way)
        shape.face([a[1], b[1], b[2], a[2]], 'ClothOrange', P(0, -1, 0), False)
        shape.face([a[0], b[0], b[3], a[3]], 'ClothOrange', P(0, 1, 0), False)
    shape.face(list(rows[0]), 'ClothOrange', P(0, 0, 1), False)
    shape.face(list(rows[-1]), 'ClothOrange', P(0, 0, -1), False)


def lines(shape):
    for side in (-1, 1):
        rows = [(0.1, 0.07), (0.42, 0.0), (0.76, -0.07)]
        for t, shift in rows:
            joint = P(side * 0.37, 0.62, shift)
            for rib in (0.115, 0.335, 0.555, 0.775, 1.0):
                u = rib * side
                end = place(u, t, blend(lower, t) + 0.005)
                tube(shape, [joint, joint.lerp(end, 0.5), end], 0.0085, 'ClothBlack')
        ring = P(side * 0.4, 0.6, -0.1)
        for rib in (0.555, 0.775, 1.0):
            end = place(rib * side, 0.985, 0.0)
            tube(shape, [ring, ring.lerp(end, 0.5), end], 0.0085, 'ClothOrange')
        for shift, wide in ((0.05, 0.022), (-0.05, 0.022)):
            strap(shape, [P(side * 0.17, -0.06, shift * 0.6), P(side * 0.25, 0.04, shift), P(side * 0.335, 0.2, shift), P(side * 0.37, 0.62, shift * 1.3)], wide, 0.006, 'ClothBlack', P(0, 0, 1))
        box(shape, P(side * 0.337, 0.22, 0), (0.016, 0.075, 0.016), 'MetalLight')
        box(shape, P(side * 0.375, 0.62, 0), (0.014, 0.105, 0.014), 'MetalLight')


def slider():
    shape = Shape('corredica')
    size = (0.3, 0.2)
    rows = []
    for i in range(7):
        x = -1 + i / 3
        row = []
        for j in range(5):
            z = -1 + j / 2
            row.append((x * size[0], 0.07 * (1 - x * x) * (1 - z * z * 0.6), z * size[1]))
        rows.append(row)
    over = [[shape.vert(P(x, y + 0.008, z)) for x, y, z in row] for row in rows]
    under = [[shape.vert(P(x, y - 0.008, z)) for x, y, z in row] for row in rows]
    for i in range(6):
        for j in range(4):
            color = 'ClothOrange' if 2 <= i <= 3 else 'ClothOlive'
            shape.face([over[i][j], over[i + 1][j], over[i + 1][j + 1], over[i][j + 1]], color, P(0, 1, 0))
            shape.face([under[i][j], under[i + 1][j], under[i + 1][j + 1], under[i][j + 1]], color, P(0, -1, 0))
    border = [(i, 0) for i in range(7)] + [(6, j) for j in range(1, 5)] + [(i, 4) for i in range(5, -1, -1)] + [(0, j) for j in range(3, 0, -1)]
    for a, b in zip(border, border[1:] + border[:1]):
        quad = [over[a[0]][a[1]], over[b[0]][b[1]], under[b[0]][b[1]], under[a[0]][a[1]]]
        shape.face(quad, 'ClothBlack', sum((v.co for v in quad), Vector()) / 4, False)
    return shape


def toggle():
    shape = Shape('punho')
    loop = [(0.074, 0.004), (0.05, 0.02), (0.02, 0.031), (-0.02, 0.034), (-0.052, 0.028), (-0.073, 0.012), (-0.077, 0), (-0.073, -0.012), (-0.052, -0.028), (-0.02, -0.034), (0.02, -0.031), (0.05, -0.02), (0.074, -0.004)]
    strap(shape, [P(0, y, z) for y, z in loop], 0.014, 0.005, 'ClothOrange', P(1, 0, 0))
    strap(shape, [P(0, 0.085, 0), P(0, 0.06, 0)], 0.018, 0.013, 'ClothBlack', P(1, 0, 0))
    return shape


def cord():
    shape = Shape('cordao')
    tube(shape, [P(0, 0, 0), P(0, 0.5, 0), P(0, 1, 0)], 0.007, 'ClothOrange', 4)
    return shape


def drogue():
    shape = Shape('extrator')
    sides, rings = 12, 5
    out, inside = [], []
    for r in range(1, rings + 1):
        polar = r / rings * math.radians(82)
        out.append([shape.vert(P(math.sin(polar) * math.cos(a) * 0.42, 0.95 + math.cos(polar) * 0.34, math.sin(polar) * math.sin(a) * 0.42)) for a in (2 * math.pi * k / sides for k in range(sides))])
        inside.append([shape.vert(P(math.sin(polar) * math.cos(a) * 0.4, 0.945 + math.cos(polar) * 0.31, math.sin(polar) * math.sin(a) * 0.4)) for a in (2 * math.pi * k / sides for k in range(sides))])
    for skin, y, sign in ((out, 0.95 + 0.34, 1), (inside, 0.945 + 0.31, -1)):
        crown = shape.vert(P(0, y, 0))
        center = P(0, 0.95, 0)
        for k in range(sides):
            color = 'ClothOrange' if k % 2 else 'Canvas'
            if sign < 0: color = 'ClothOrange'
            tri = [crown, skin[0][k], skin[0][(k + 1) % sides]]
            shape.face(tri, color, (sum((v.co for v in tri), Vector()) / 3 - center) * sign)
            for r in range(rings - 1):
                quad = [skin[r][k], skin[r][(k + 1) % sides], skin[r + 1][(k + 1) % sides], skin[r + 1][k]]
                shape.face(quad, color, (sum((v.co for v in quad), Vector()) / 4 - center) * sign)
    for k in range(sides): shape.face([out[-1][k], out[-1][(k + 1) % sides], inside[-1][(k + 1) % sides], inside[-1][k]], 'ClothBlack', P(0, -1, 0), False)
    for k in range(0, sides, 2): tube(shape, [out[-1][k].co.copy(), out[-1][k].co.lerp(P(0, 0, 0), 0.5), P(0, 0, 0)], 0.006, 'ClothBlack')
    return shape


def main():
    reset()
    shape = canopy()
    lines(shape)
    body = shape.build()
    others = [slider().build(), toggle().build(60), drogue().build(50), cord().build()]
    export('PARAQUEDAS/velame', [body] + others)
    if 'foto' in sys.argv:
        for material in bpy.data.materials: material.use_backface_culling = True
        for other in others: other.hide_render = True
        preview('shots/velame.png', angles=(25, 160), pitch=10, size=700, objects=[body])
        preview('shots/velameb.png', angles=(25, 200), pitch=-38, size=700, objects=[body])
        preview('shots/velamet.png', angles=(20,), pitch=55, size=700, objects=[body])
        body.hide_render = True
        for index, other in enumerate(others):
            other.hide_render = False
            preview('shots/peca%d.png' % index, angles=(30,), pitch=20, size=400, objects=[other])
            other.hide_render = True


main()
