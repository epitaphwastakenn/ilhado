import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
dark, steel, light, rubber, olive, warn = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Rubber', 'ClothOlive', 'Hazard'
axis = 46

body = Peca('Corpo')
body.plate(rubber, [(-28, 6), (30, 6), (22, -30), (-2, -96), (-6, -110), (-62, -110), (-66, -98), (-44, -52), (-32, -20)], 19, 5)
for i in range(4): body.block(dark, (0, -36 - i * 15, -14 - i * 6.4), (41, 6, 34), 1.5, (-22, 0, 0))
body.sweep(dark, spline([(0, -2, 88), (0, -28, 84), (0, -38, 64), (0, -38, 34), (0, -26, 20)], 4), 5, sides=6, flat=1.6)
body.sweep('Red', spline([(0, 6, 46), (0, -10, 42), (0, -24, 49)], 4), [5, 5, 3], sides=6)

body.loft(dark, [(-150, 12, 78, 34), (-132, -2, 94, 46), (34, -8, 100, 52), (60, -14, 106, 58)], 14, steel)
body.plate(olive, [(-120, 14), (24, 8), (38, 22), (38, 72), (24, 86), (-120, 80), (-132, 66), (-132, 26)], 55, 6, edge='ClothKhaki')
body.plate(dark, [(-100, 30), (-10, 30), (4, 44), (-10, 60), (-100, 60)], 56.4, 1.4)
for i in range(4): body.block(light, (0, 45, -88 + i * 22), (115, 22, 8), 1.5)
body.lathe([(-192, 0, dark), (-192, 26, dark), (-184, 33, steel), (-146, 35, steel), (-140, 30, dark), (-130, 0, dark)], (0, axis), 16)
for i in range(4):
    with body.under(Matrix.Translation((0, axis, 0)) @ spin(0, 0, 45 + i * 90)): body.rod(light, (0, 22, -196), (0, 22, -186), 4.4, sides=6)

body.lathe([(54, 0, dark), (54, 66, dark), (62, 74, steel), (90, 76, steel), (94, 70, dark), (150, 70, dark), (154, 77, steel), (196, 77, steel), (202, 82, warn), (222, 82, warn), (228, 76, steel), (262, 72, steel), (274, 60, dark), (274, 0, dark)], (0, axis), 24)
for i in range(12):
    with body.under(Matrix.Translation((0, axis, 0)) @ spin(0, 0, i * 30)):
        body.block('Black', (0, 71, 122), (13, 6, 42), 1.6)
        if i % 2 == 0: body.block('Black', (0, 80.6, 212), (22, 4, 20.6), 0.6, (0, 0, 0))
        body.block(light, (0, 76, 175), (9, 5, 26), 1.4)

motor = (54, 104)
body.lathe([(-84, 0, dark), (-84, 20, dark), (-77, 25, steel), (26, 25, steel), (30, 21, dark), (66, 21, dark), (66, 0, dark)], motor, 16)
for i in range(6): body.ring(dark, (*motor, -66 + i * 15), (0, 0, 1), 27, 21, 5, sides=16)
body.block(steel, (40, 88, -20), (30, 24, 84), 5, (0, 0, -38))
body.lathe([(-90, 0, 'Red'), (-90, 9, 'Red'), (-84, 11, 'Red'), (-82, 0, 'Red')], motor, 10)

body.sweep(steel, spline([(0, 116, 92), (0, 158, 98), (0, 174, 122), (0, 174, 214), (0, 158, 240), (0, 118, 246)], 5), 8, sides=8)
body.rod(rubber, (0, 174, 126), (0, 174, 212), 13, sides=12, bevel=4)
for i in range(4): body.ring(dark, (0, 174, 142 + i * 18), (0, 0, 1), 14.6, 11, 5, sides=12)

body.block(steel, (-74, 34, 128), (40, 38, 60), 5)
body.plate(dark, [(98, 20), (158, 20), (158, 48), (98, 48)], 12, 3, x=-92)
body.sweep(rubber, spline([(66, 100, -92), (74, 78, -124), (50, 58, -146), (22, 56, -160)], 5), 6.5, sides=8)
body.sweep('ClothOrange', spline([(-46, 86, -96), (-30, 112, -60), (-8, 110, 10), (-20, 108, 70)], 5), 5, sides=6)

for side in (-1, 1): body.block(steel, (side * 14, 236, 234), (7, 24, 12), 2)
body.block(steel, (0, 218, 234), (38, 14, 16), 3)
body.block('ClothOrange', (0, 234, 234), (5, 20, 6), 1)
body.block(steel, (0, 194, 234), (16, 44, 11), 2)
body.block(steel, (0, 192, 106), (16, 46, 11), 2)
body.block(dark, (0, 218, 106), (40, 10, 14), 2)
for side in (-1, 1): body.block(dark, (side * 14, 233, 106), (10, 28, 10), 2)
pieces = [body.finish()]

barrels = Peca('Canos', (0, axis, 260))
barrels.lathe([(262, 0, steel), (262, 13, steel), (820, 11, steel), (820, 0, steel)], (0, axis), 10)
for i in range(6):
    a = math.tau * i / 6
    x, y = math.cos(a) * 37, axis + math.sin(a) * 37
    barrels.lathe([(262, 0, dark), (262, 14.5, dark), (520, 13, dark), (524, 12, steel), (846, 11.4, steel), (850, 13.4, dark), (880, 13.4, dark), (884, 12, light), (884, 7.4, light), (872, 6.6, 'Black'), (858, 0, 'Black')], (x, y), 12)
for z, width, outer in ((300, 16, 58), (536, 18, 57), (796, 22, 57)):
    barrels.lathe([(z, 0, steel), (z, outer - 3, steel), (z + 3, outer, light), (z + width - 3, outer, light), (z + width, outer - 3, steel), (z + width, 0, steel)], (0, axis), 18)
    for i in range(6):
        a = math.tau * (i + 0.5) / 6
        barrels.rod(dark, (math.cos(a) * 45, axis + math.sin(a) * 45, z - 3), (math.cos(a) * 45, axis + math.sin(a) * 45, z + width + 3), 5, sides=6)
barrels.lathe([(820, 13, dark), (826, 20, dark), (838, 20, dark), (846, 10, dark), (846, 0, dark)], (0, axis), 12)
pieces.append(barrels.finish())

box = Peca('Caixa', (0, -26, 128))
box.block(olive, (0, -102, 128), (124, 136, 190), 10)
box.block(dark, (0, -36, 128), (132, 16, 198), 5)
box.block(dark, (0, -168, 128), (130, 12, 196), 5)
for z in (66, 190): box.block('Leather', (0, -102, z), (127, 139, 16), 3)
box.plate('ClothYellow', [(100, -132), (156, -132), (156, -118), (100, -118)], 63.4, 0.6)
box.plate('ClothYellow', [(100, -82), (156, -82), (156, -76), (100, -76)], 63.4, 0.6)
for i in range(3): box.rod('Gold', (-63.6, -106 + i * 0, 112 + i * 16), (-63.6, -90, 112 + i * 16), 4.4, sides=6, tip=2)
for i in range(3): box.rod('Gold', (63.6, -106, 112 + i * 16), (63.6, -90, 112 + i * 16), 4.4, sides=6, tip=2)
box.sweep(steel, spline([(0, -100, 226), (0, -88, 244), (0, -116, 244), (0, -104, 226)], 4), 4, sides=6)
pieces.append(box.finish())

belt = Peca('Cinta', (-62, -30, 128))
path = spline([(-34, -40, 128), (-84, -34, 128), (-112, -6, 128), (-106, 26, 128), (-70, 36, 128)], 5)
count = 13
for i in range(count):
    t = i / (count - 1) * (len(path) - 1)
    k = min(int(t), len(path) - 2)
    p = path[k].lerp(path[k + 1], t - k)
    way = (path[k + 1] - path[k]).normalized()
    turn = math.degrees(math.atan2(way.y, way.x))
    with belt.under(Matrix.Translation(p) @ spin(0, 0, turn)):
        belt.rod('Gold', (0, 0, -40), (0, 0, 24), 6.4, sides=8)
        belt.rod('Rust', (0, 0, 22), (0, 0, 46), 5.6, sides=8, tip=1.2)
        belt.block(dark, (0, 0, -14), (12.4, 15.4, 12), 1.5)
        belt.block(dark, (0, 0, 10), (12.4, 15.4, 8), 1.5)
pieces.append(belt.finish())

triangles(pieces)
export('ARSENAL/minigun')
if '--fotos' in sys.argv: album('modelos', 'minigun', (0, 10, 330), 1260, hip=(185, -262, 300), extra=(('6mira', (0, 240, -340), (0, 240, 800), 60),))
