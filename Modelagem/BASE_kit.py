import math
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import swatch


class Kit:
    def __init__(self, name):
        self.name = name
        self.points = []
        self.faces = []
        self.colors = []
        self.matrix = Matrix.Identity(4)

    def place(self, matrix):
        saved = self.matrix
        self.matrix = saved @ matrix
        return saved

    def face(self, corners, color, inside):
        world = [self.matrix @ Vector(c) for c in corners]
        center = self.matrix @ Vector(inside)
        normal = Vector((0.0, 0.0, 0.0))
        for i in range(len(world)):
            a, b = world[i], world[(i + 1) % len(world)]
            normal += a.cross(b)
        middle = sum(world, Vector()) / len(world)
        if normal.length < 1e-10: return
        if normal.dot(middle - center) < 0: world.reverse()
        start = len(self.points)
        self.points.extend(world)
        self.faces.append(list(range(start, start + len(world))))
        self.colors.append(color)

    def hull(self, rings, color, cap_start=True, cap_end=True, colors=None):
        middles = [sum((Vector(p) for p in ring), Vector()) / len(ring) for ring in rings]
        count = len(rings[0])
        for r in range(len(rings) - 1):
            tone = colors[r] if colors else color
            inside = (middles[r] + middles[r + 1]) / 2
            for i in range(count):
                j = (i + 1) % count
                self.face([rings[r][i], rings[r][j], rings[r + 1][j], rings[r + 1][i]], tone, inside)
        if cap_start: self.face(rings[0], color, (middles[0] + middles[1]) / 2)
        if cap_end: self.face(rings[-1], color, (middles[-1] + middles[-2]) / 2)

    def box(self, center, size, color, bevel=0.0):
        cx, cy, cz = center
        hx, hy, hz = size[0] / 2, size[1] / 2, size[2] / 2
        if bevel <= 0:
            low = [(cx - hx, cy - hy, cz - hz), (cx + hx, cy - hy, cz - hz), (cx + hx, cy + hy, cz - hz), (cx - hx, cy + hy, cz - hz)]
            self.hull([low, [(x, y, cz + hz) for x, y, _ in low]], color)
            return
        b = min(bevel, hx * 0.95, hy * 0.95, hz * 0.95)

        def ring(x, y, z):
            return [(cx - x + b, cy - y, z), (cx + x - b, cy - y, z), (cx + x, cy - y + b, z), (cx + x, cy + y - b, z), (cx + x - b, cy + y, z), (cx - x + b, cy + y, z), (cx - x, cy + y - b, z), (cx - x, cy - y + b, z)]

        self.hull([ring(hx - b * 0.6, hy - b * 0.6, cz - hz), ring(hx, hy, cz - hz + b), ring(hx, hy, cz + hz - b), ring(hx - b * 0.6, hy - b * 0.6, cz + hz)], color)

    def prism(self, center, radius, height, color, sides=6, top=None, turn=0.0, axis='z'):
        top = radius if top is None else top

        def ring(r, h):
            out = []
            for i in range(sides):
                a = turn + i * math.tau / sides
                p = (math.cos(a) * r, math.sin(a) * r, h)
                if axis == 'y': p = (p[0], p[2], p[1])
                if axis == 'x': p = (p[2], p[0], p[1])
                out.append((center[0] + p[0], center[1] + p[1], center[2] + p[2]))
            return out

        if top <= 0.0001:
            base = ring(radius, 0)
            tip = {'z': (0, 0, height), 'y': (0, height, 0), 'x': (height, 0, 0)}[axis]
            tip = tuple(center[i] + tip[i] for i in range(3))
            inside = tuple(center[i] + (tip[i] - center[i]) * 0.3 for i in range(3))
            for i in range(sides): self.face([base[i], base[(i + 1) % sides], tip], color, inside)
            return
        self.hull([ring(radius, 0), ring(top, height)], color, cap_start=False)

    def finish(self, collection=None):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata([tuple(p) for p in self.points], [], self.faces)
        names = sorted(set(self.colors))
        for name in names: mesh.materials.append(swatch(name))
        for polygon, color in zip(mesh.polygons, self.colors):
            polygon.material_index = names.index(color)
            polygon.use_smooth = False
        mesh.validate()
        obj = bpy.data.objects.new(self.name, mesh)
        (collection or bpy.context.scene.collection).objects.link(obj)
        return obj

    @property
    def triangles(self):
        return sum(len(f) - 2 for f in self.faces)


class Side:
    """Face de um painel: u para o lado, v para cima, d para fora a partir do plano central."""

    def __init__(self, kit, u_axis, v_axis, out_axis, origin=(0, 0, 0)):
        self.kit = kit
        self.u = Vector(u_axis)
        self.v = Vector(v_axis)
        self.o = Vector(out_axis)
        self.origin = Vector(origin)

    def at(self, u, v, d):
        return self.origin + self.u * u + self.v * v + self.o * d

    def polygon(self, outline, base, top, bevel, color, edge=None):
        middle = (sum(p[0] for p in outline) / len(outline), sum(p[1] for p in outline) / len(outline))
        inside = self.at(middle[0], middle[1], base)
        low = [self.at(u, v, base) for u, v in outline]
        rim = max(base, top - bevel)
        high = [self.at(u, v, rim) for u, v in outline]
        inner = [self.at(u, v, top) for u, v in inset(outline, bevel)]
        count = len(outline)
        for i in range(count):
            j = (i + 1) % count
            if rim > base + 1e-5: self.kit.face([low[i], low[j], high[j], high[i]], edge or color, inside)
            self.kit.face([high[i], high[j], inner[j], inner[i]], edge or color, inside)
        self.kit.face(inner, color, inside)

    def plate(self, u0, u1, v0, v1, base, top, bevel, color, edge=None):
        self.polygon([(u0, v0), (u1, v0), (u1, v1), (u0, v1)], base, top, bevel, color, edge)

    def octagon(self, u0, u1, v0, v1, cut, base, top, bevel, color, edge=None):
        self.polygon([(u0 + cut, v0), (u1 - cut, v0), (u1, v0 + cut), (u1, v1 - cut), (u1 - cut, v1), (u0 + cut, v1), (u0, v1 - cut), (u0, v0 + cut)], base, top, bevel, color, edge)

    def bar(self, a, b, width, base, top, bevel, color, edge=None):
        a, b = Vector(a), Vector(b)
        along = (b - a).normalized()
        across = Vector((-along.y, along.x)) * (width / 2)
        self.polygon([tuple(a - across), tuple(b - across), tuple(b + across), tuple(a + across)], base, top, bevel, color, edge)

    def rivet(self, u, v, base, color, radius=0.026, height=0.016):
        ring = [self.at(u + math.cos(i * math.tau / 6) * radius, v + math.sin(i * math.tau / 6) * radius, base) for i in range(6)]
        tip = self.at(u, v, base + height)
        inside = self.at(u, v, base - 0.01)
        for i in range(6): self.kit.face([ring[i], ring[(i + 1) % 6], tip], color, inside)

    def bolt(self, u, v, base, color, radius=0.042, height=0.026, cap=None):
        def ring(r, d, turn=0.0):
            return [self.at(u + math.cos(turn + i * math.tau / 6) * r, v + math.sin(turn + i * math.tau / 6) * r, d) for i in range(6)]
        inside = self.at(u, v, base)
        low, high = ring(radius, base), ring(radius * 0.8, base + height)
        for i in range(6): self.kit.face([low[i], low[(i + 1) % 6], high[(i + 1) % 6], high[i]], color, inside)
        self.kit.face(high, cap or color, inside)

    def rivets(self, points, base, color, radius=0.026, height=0.016):
        for u, v in points: self.rivet(u, v, base, color, radius, height)


def inset(outline, amount):
    area = sum(outline[i][0] * outline[(i + 1) % len(outline)][1] - outline[(i + 1) % len(outline)][0] * outline[i][1] for i in range(len(outline)))
    turn = 1 if area > 0 else -1
    result = []
    for i in range(len(outline)):
        p, a, b = Vector(outline[i]), Vector(outline[i - 1]), Vector(outline[(i + 1) % len(outline)])
        d1, d2 = (p - a).normalized(), (b - p).normalized()
        n1, n2 = Vector((-d1.y, d1.x)) * turn, Vector((-d2.y, d2.x)) * turn
        bisector = n1 + n2
        scale = amount / max(0.2, bisector.dot(n1))
        result.append(tuple(p + bisector * scale))
    return result


def spread(start, end, step):
    count = max(1, round(abs(end - start) / step))
    return [start + (end - start) * i / count for i in range(count + 1)]


def border(u0, u1, v0, v1, step):
    points = [(u, v) for v in (v0, v1) for u in spread(u0, u1, step)]
    points += [(u, v) for u in (u0, u1) for v in spread(v0, v1, step)[1:-1]]
    return points
