import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
hull, trim, dark, steel, light, rubber, ink = 'Hazard', 'MechaYellow', 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Rubber', 'Black'
glow, hot = 'Fire', 'Ember'
tall = ((0, 0, 0), (0, 1, 0))

m = Peca('Marcador', smooth=30)


def turned(profile, sides=18, turn=0):
    m.lathe([(0, 0, profile[0][2])] + [(y, r, c) for y, r, c in profile] + [(profile[-1][0], 0, profile[-1][2])], sides=sides, turn=turn, along=tall)


m.lathe([(74, 0, dark), (74, 17, dark), (80, 21, rubber), (222, 21, rubber), (228, 17, dark), (228, 0, dark)], sides=16, along=tall)
for i in range(6): m.ring(ink, (0, 96 + i * 21, 0), (0, 1, 0), 23.4, 18, 9, sides=16, bevel=2)

m.lathe([(38, 0, dark), (38, 24, dark), (44, 31, dark), (60, 31, light), (66, 35, hull), (76, 35, hull), (80, 30, dark), (82, 0, dark)], sides=16, along=tall)
for i in range(4):
    a = math.tau * (i + 0.5) / 4
    m.rod(light, (math.cos(a) * 30, 52, math.sin(a) * 30), (math.cos(a) * 34, 52, math.sin(a) * 34), 5, sides=6)
m.lathe([(-74, 0, light), (-72, 2.2, light), (-34, 9, steel), (6, 14, steel), (40, 17, steel), (40, 0, steel)], sides=12, along=tall)
helix = [Vector((math.cos(t * math.tau * 3.2) * (3.5 + 15 * t), -62 + 98 * t, math.sin(t * math.tau * 3.2) * (3.5 + 15 * t))) for t in [k / 58 for k in range(59)]]
m.sweep(light, helix, [1.6, 3.4, 4.6, 5.2], sides=5, flat=0.7)

m.lathe([(216, 0, dark), (216, 24, dark), (224, 34, dark), (232, 40, light), (240, 40, light), (244, 36, dark), (244, 0, dark)], sides=18, along=tall)
m.lathe([(240, 0, hull), (240, 46, hull), (250, 58, hull), (262, 62, hull), (338, 62, hull), (350, 58, hull), (358, 48, hull), (358, 0, hull)], sides=20, along=tall)
for y in (258, 342): m.ring(dark, (0, y, 0), (0, 1, 0), 66, 56, 11, sides=20, bevel=3)
for i in range(5):
    a = math.radians(38 + i * 26)
    with m.under(Matrix.Translation((0, 300, 0)) @ spin(0, 90 - math.degrees(a), 0)):
        m.block(ink, (0, 0, 61), (9, 60, 5), 1.4)
        m.block(dark, (0, 0, 63), (4, 50, 4), 1)
for side in (-1, 1):
    m.block(dark, (side * 64, 300, 0), (15, 58, 40), 4)
    m.block(steel, (side * 71, 300, 0), (6, 42, 26), 2)
    for y in (283, 317): m.rod(light, (side * 72, y, 0), (side * 77, y, 0), 5, sides=6)

m.rod(dark, (0, 300, -46), (0, 300, -72), 44, sides=24, bevel=4)
m.ring(light, (0, 300, -72), (0, 0, 1), 45, 36, 8, sides=24, bevel=2)
m.rod(ink, (0, 300, -66), (0, 300, -73.2), 36.5, sides=24, bevel=0.4)
face = -75
for k, r in enumerate((11, 19, 27)):
    pts = [Vector((math.cos(t) * r, 291 + math.sin(t) * r, face)) for t in [math.radians(28 + 124 * j / 9) for j in range(10)]]
    m.sweep(glow, pts, 1.9 - k * 0.2, sides=4, up=(0, 0, 1))
bm = bmesh.new()
tri = [bm.verts.new(p) for p in ((-7, 294, face - 1.4), (7, 294, face - 1.4), (0, 276, face - 1.4))]
back = [bm.verts.new((v.co.x, v.co.y, face + 2)) for v in tri]
bm.faces.new(tri)
bm.faces.new(list(reversed(back)))
for i in range(3): bm.faces.new((tri[i], tri[(i + 1) % 3], back[(i + 1) % 3], back[i]))
for f in bm.faces: f.material_index = m.color('Ember')
m.merge(bm)
for i in range(4): m.block(glow if i < 3 else steel, (-13.5 + i * 9, 271, face), (5.4, 3.4, 2), 0.3)

m.lathe([(352, 0, dark), (352, 34, dark), (358, 42, steel), (366, 42, steel), (370, 38, dark), (370, 0, dark)], sides=18, along=tall)
m.lathe([(366, 0, steel), (366, 34, steel), (376, 34, steel), (382, 28, steel), (394, 26, steel), (400, 20, steel), (412, 18, steel), (418, 12, steel), (430, 9, hot), (444, 3, hot), (447, 0, hot)], sides=14, along=tall)
for y, r, n, s in ((374, 34, 9, 10), (391, 26.5, 7, 9), (408, 18.5, 6, 8)):
    for i in range(n):
        a = math.tau * i / n + y
        with m.under(Matrix.Translation((0, y, 0)) @ spin(0, math.degrees(a), 0)):
            m.block(light, (0, 1, r + 1), (s * 0.62, s, s * 0.9), 1.6, (-24, 0, 0), taper=(0.6, 0.6))

m.sweep(ink, spline([(20, 226, 24), (30, 206, 40), (27, 160, 44), (20, 110, 38), (18, 74, 26)], 6), 3.6, sides=6)
m.ring(glow, (28, 178, 43), (0, 1, 0), 6, 3, 9, sides=8)
m.block(dark, (0, 236, -36), (26, 20, 22), 3)
m.rod('Red', (0, 236, -44), (0, 236, -54), 8.5, sides=12)

pieces = [m.finish()]
triangles(pieces)
export('CAVERNA/toupeira')
if '--fotos' in sys.argv:
    base, middle = root + '/shots/modelos/toupeira_', Vector((0, 190, 0))
    shoot(base + '1lado.png', middle + Vector((3000, 0, 0)), middle, width=620, size=(620, 620))
    shoot(base + '2frente.png', middle + Vector((1500, 900, 2200)), middle, width=620, size=(620, 620))
    shoot(base + '3tras.png', middle + Vector((-1300, 1100, -2200)), middle, width=620, size=(620, 620))
    shoot(base + '4tela.png', (0, 330, -330), (0, 290, 0), fov=40)
