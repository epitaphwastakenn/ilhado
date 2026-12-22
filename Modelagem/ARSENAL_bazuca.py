import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
dark, steel, light, rubber, olive, sand, warn = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Rubber', 'ClothOlive', 'ClothKhaki', 'Hazard'
middle, gap, bore = 88, 41, 34


def rocket(p, x, y, tip=606):
    z = tip
    p.lathe([(z - 300, 0, dark), (z - 300, 12, dark), (z - 288, 16, steel), (z - 176, 16, steel), (z - 164, 20, steel), (z - 152, 27.4, olive), (z - 116, 27.4, olive), (z - 114, 27.4, 'ClothYellow'), (z - 104, 27.4, 'ClothYellow'), (z - 102, 27.4, 'Red'), (z - 78, 26, 'Red'), (z - 52, 21.5, 'Red'), (z - 28, 14.6, 'Red'), (z - 20, 11.6, dark), (z - 6, 5, dark), (z, 0, dark)], (x, y), 16)
    for i in range(4):
        with p.under(Matrix.Translation((x, y, 0)) @ spin(0, 0, 45 + i * 90)):
            p.plate(dark, [(z - 300, 10), (z - 240, 10), (z - 262, 28), (z - 306, 28)], 1.8, 0.6)


body = Peca('Corpo')
body.plate(rubber, [(-28, 6), (30, 6), (22, -30), (-2, -96), (-6, -110), (-62, -110), (-66, -98), (-44, -52), (-32, -20)], 19, 5)
for i in range(4): body.block(dark, (0, -36 - i * 15, -14 - i * 6.4), (41, 6, 34), 1.5, (-22, 0, 0))
body.sweep(dark, spline([(0, 0, 90), (0, -26, 86), (0, -36, 66), (0, -36, 34), (0, -26, 20)], 4), 5, sides=6, flat=1.6)
body.sweep('Red', spline([(0, 8, 46), (0, -10, 42), (0, -24, 49)], 4), [5, 5, 3], sides=6)
body.block(dark, (0, 6, 30), (44, 22, 170), 5)

for sx in (-1, 1):
    for sy in (-1, 1):
        x, y = sx * gap, middle + sy * gap
        body.lathe([(-420, bore - 5, 'Black'), (-420, 41, dark), (-414, 43, dark), (-388, 36, dark), (-376, bore + 3, olive), (520, bore + 3, olive), (522, bore + 5, sand), (540, bore + 5, sand), (544, bore + 2, dark), (544, bore - 3, dark), (470, bore - 4, 'Black'), (300, bore - 4, 'Black'), (300, 0, 'Black')], (x, y), 18)
        body.lathe([(-419, bore - 5, 'Black'), (-360, bore - 8, 'Soot'), (-340, 0, 'Soot')], (x, y), 18)
side = gap + bore


def band(z, depth, color, trim, extra=7):
    r = side + extra
    c = 24
    pts = [(-r, -r + c), (-r + c, -r), (r - c, -r), (r, -r + c), (r, r - c), (r - c, r), (-r + c, r), (-r, r - c)]
    bm = bmesh.new()
    low = [bm.verts.new((x, middle + y, z)) for x, y in pts]
    high = [bm.verts.new((x, middle + y, z + depth)) for x, y in pts]
    index = body.color(color)
    for i in range(8): bm.faces.new((low[i], low[(i + 1) % 8], high[(i + 1) % 8], high[i])).material_index = index
    bm.faces.new(low).material_index = index
    bm.faces.new(high).material_index = index
    rim = [e for e in bm.edges if abs(e.verts[0].co.z - e.verts[1].co.z) < 0.01]
    made = bmesh.ops.bevel(bm, geom=rim, offset=min(4, depth * 0.3), segments=1, affect='EDGES', profile=0.5)
    for f in made['faces']: f.material_index = body.color(trim)
    for sx in (-1, 1):
        for sy in (-1, 1): pass
    body.merge(bm)


band(-352, 40, olive, sand)
band(-206, 26, dark, steel, 5)
band(20, 120, olive, sand, 8)
band(286, 26, dark, steel, 5)
body.block(dark, (0, middle, 150), (20, 150, 640), 4)
body.block(dark, (0, middle, 150), (150, 20, 640), 4)

for sx in (-1, 1):
    body.plate(dark, [(36, middle - 26), (124, middle - 26), (124, middle + 26), (36, middle + 26)], side + 9, 1.4)
    for i in range(3): body.plate(warn, [(44 + i * 28, middle - 18), (56 + i * 28, middle - 18), (68 + i * 28, middle + 18), (56 + i * 28, middle + 18)], side + 10, 0.8)

r = side + 11
for sx in (-1, 1):
    body.block(dark, (sx * (side + 6), middle, 506), (10, side * 2 - 30, 26), 3)
    body.block(dark, (0, middle + sx * (side + 6), 506), (side * 2 - 30, 10, 26), 3)

body.block(rubber, (0, middle - side - 14, -150), (92, 18, 150), 7)
body.plate(rubber, [(-226, middle - side - 14), (-76, middle - side - 14), (-92, middle - side - 34), (-210, middle - side - 34)], 40, 8)

body.plate(rubber, [(206, middle - side - 2), (262, middle - side - 2), (254, -36), (250, -84), (240, -94), (222, -94), (212, -84), (214, -36)], 16, 5)
body.block(dark, (0, middle - side - 8, 234), (46, 14, 76), 4)

sight = 214
body.block(dark, (0, middle + side + 10, 90), (48, 18, 90), 4)
body.block(steel, (0, middle + side + 24, 90), (30, 16, 60), 4)
body.plate(dark, [(66, sight - 32), (120, sight - 32), (120, sight - 24), (66, sight - 24)], 34, 2.4)
body.plate(dark, [(60, sight + 26), (126, sight + 26), (118, sight + 36), (68, sight + 36)], 34, 3)
for sx in (-1, 1): body.block(dark, (sx * 31, sight + 1, 92), (7, 56, 56), 2)
body.block(steel, (0, sight - 34, 92), (40, 10, 50), 3)
body.block('Red', (0, sight - 14, 112), (2.4, 20, 2), 0)
for sx in (-1, 1): body.block('Red', (sx * 15, sight, 112), (18, 2.4, 2), 0)
body.block('ClothOrange', (0, sight, 112), (4, 4, 2), 0)
body.rod(steel, (30, sight + 4, 92), (46, sight + 4, 92), 8, sides=10)
body.sweep('ClothOrange', spline([(22, middle + side + 22, 60), (44, middle + side + 16, 30), (56, middle + side + 6, 60), (60, middle + side - 4, 90)], 5), 4.4, sides=6)
pieces = [body.finish()]

for n, (sx, sy) in enumerate(((1, 1), (-1, 1), (1, -1), (-1, -1))):
    x, y = sx * gap, middle + sy * gap
    load = Peca('Foguete%d' % (n + 1), (x, y, 440))
    rocket(load, x, y)
    pieces.append(load.finish())

triangles(pieces)
export('ARSENAL/bazuca')
if '--fotos' in sys.argv: album('modelos', 'bazuca', (0, 40, 60), 1160, hip=(225, -225, 300), extra=(('6mira', (0, sight, -240), (0, sight, 800), 60),))
