import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
dark, steel, light, rubber, red, warn, brass = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Rubber', 'RoofRed', 'Hazard', 'BrassDark'
axis = 56

body = Peca('Corpo')
body.plate(rubber, [(-28, 6), (30, 6), (22, -30), (-2, -96), (-6, -110), (-62, -110), (-66, -98), (-44, -52), (-32, -20)], 19, 5)
for i in range(4): body.block(dark, (0, -36 - i * 15, -14 - i * 6.4), (41, 6, 34), 1.5, (-22, 0, 0))
body.sweep(dark, spline([(0, -2, 82), (0, -28, 78), (0, -36, 60), (0, -36, 32), (0, -26, 20)], 4), 4.6, sides=6, flat=1.5)
body.sweep(brass, spline([(0, 6, 44), (0, -10, 40), (0, -24, 47)], 4), [4.4, 4.4, 2.8], sides=6)

body.loft(dark, [(-120, 22, 84, 22), (-98, 8, 94, 32), (90, 2, 94, 34), (132, 10, 88, 30)], 9, steel)
body.plate(red, [(-88, 22), (74, 16), (92, 32), (92, 68), (76, 82), (-88, 82)], 36.6, 3.6, edge='ClothRed')
for i in range(5): body.plate(warn if i % 2 == 0 else 'Black', [(-66 + i * 15, 26), (-51 + i * 15, 26), (-37 + i * 15, 48), (-52 + i * 15, 48)], 37.6, 0.6)
body.lathe([(0, 0, dark), (0, 26, dark), (6, 30, light), (12, 30, light), (14, 25, 'White'), (15, 0, 'White')], sides=18, along=((-34, 62, 48), (-52, 62, 48)))
body.block('Red', (-50.4, 68, 53), (1.6, 18, 3), 0.3, (-38, 0, 0))
for i in range(5):
    a = math.radians(-30 + i * 60)
    body.block('Black', (-50, 62 + math.cos(a) * 21, 48 + math.sin(a) * 21), (1.4, 5, 2), 0.2, (math.degrees(a), 0, 0))

body.rod(steel, (0, 74, 250), (0, 96, 250), 8, sides=10)
body.ring(steel, (0, 56, 250), (0, 0, 1), 28, 20, 26, sides=16)
body.ring('Red', (0, 97, 250), (0, 1, 0), 26, 18.5, 7, sides=18)
for i in range(3):
    with body.under(Matrix.Translation((0, 97, 250)) @ spin(0, i * 60, 0)): body.block('Red', (0, 0, 0), (43, 5, 5), 1.2)
body.rod(brass, (0, 94, 250), (0, 103, 250), 7, sides=8)
body.block(steel, (0, 97, 0), (26, 8, 90), 3)
for i in range(5): body.block(dark, (0, 101, -34 + i * 17), (30, 4, 8), 1)

body.lathe([(120, 0, dark), (120, 28, dark), (128, 31, steel), (150, 31, steel), (156, 24, dark), (420, 22, dark), (424, 27, steel), (446, 27, steel), (450, 20, dark), (560, 18, dark), (560, 0, dark)], (0, axis), 16)
body.lathe([(452, 26, steel), (452, 34, steel), (458, 37, light), (690, 37, light), (696, 34, steel), (696, 28, steel)], (0, axis), 16)
for ring in range(5):
    for i in range(8):
        with body.under(Matrix.Translation((0, axis, 0)) @ spin(0, 0, i * 45 + (22.5 if ring % 2 else 0))): body.block('Black', (0, 36.2, 486 + ring * 42), (13, 3, 26), 1.2)
body.lathe([(660, 0, 'Soot'), (690, 22, 'Soot'), (690, 27, brass), (716, 31, brass), (752, 41, brass), (762, 43, 'Rust'), (768, 41, 'Soot'), (764, 36, 'Soot'), (716, 24, 'Black'), (700, 0, 'Black')], (0, axis), 18)

body.rod(dark, (0, 6, 440), (0, 6, 700), 7, sides=10)
body.rod(steel, (0, 6, 690), (0, 11, 748), 9, sides=10, tip=7)
body.lathe([(0, 5, 'Soot'), (0, 9, brass), (18, 11, brass), (20, 8, 'Soot'), (10, 0, 'Fire')], sides=12, along=((0, 11, 748), (0, 15, 770)))
for z in (470, 610, 690): body.block(dark, (0, 18, z), (16, 34, 12), 3)
body.sweep(brass, spline([(12, 4, 450), (30, 6, 480), (30, 8, 560), (14, 7, 610)], 5), 4, sides=8)

body.plate(rubber, [(366, 34), (424, 34), (414, 4), (410, -62), (400, -74), (380, -74), (370, -62), (374, 4)], 17, 6)
body.block(dark, (0, 32, 396), (44, 20, 74), 5)

body.lathe([(-70, 0, 'ClothOlive'), (-70, 12, 'ClothOlive'), (-58, 23, 'ClothOlive'), (96, 23, 'ClothOlive'), (110, 14, 'ClothOlive'), (114, 9, steel), (136, 9, steel), (136, 0, steel)], (58, 40), 14)
for z in (-36, 64): body.ring(dark, (58, 40, z), (0, 0, 1), 26, 21, 12, sides=14)
for z in (-36, 64): body.block(dark, (42, 44, z), (24, 18, 12), 3)
body.sweep(rubber, spline([(58, 40, 134), (58, 44, 170), (44, 54, 196), (26, 56, 206)], 5), 7, sides=8)

body.sweep(rubber, spline([(-26, -24, 330), (-44, -8, 352), (-46, 26, 344), (-28, 48, 322)], 6), 9.5, sides=10)
body.ring(brass, (-28, 48, 322), (0.7, 0.35, -0.7), 13, 6, 12, sides=10)
for z in (138, 330): body.block(dark, (0, 14, z), (30, 26, 18), 4)
body.block(steel, (0, 4, 234), (26, 8, 220), 3)

body.sweep(steel, spline([(0, 66, -112), (0, 64, -200), (0, 52, -300), (0, 34, -352), (0, 4, -362), (0, -50, -362)], 5), 9, sides=8)
body.sweep(steel, spline([(0, 30, -112), (0, 16, -180), (0, -22, -270), (0, -60, -354)], 5), 7.4, sides=8)
body.plate(rubber, [(-346, -76), (-346, 60), (-368, 66), (-384, 40), (-384, -50), (-370, -80)], 21, 7)

rear, front, top = -76, 640, 128
body.block(dark, (0, 100, rear), (38, 16, 26), 4)
for sx in (-1, 1): body.block(dark, (sx * 12, 116, rear), (9, 24, 12), 2)
body.block(dark, (0, 98, front), (14, 18, 18), 3)
body.block('ClothOrange', (0, 116, front), (5, 24, 8), 1)
for sx in (-1, 1): body.block(dark, (sx * 16, 112, front), (6, 30, 12), 1.6)
pieces = [body.finish()]

tank = Peca('Tanque', (0, -30, 234))
tank.lathe([(118, 0, red), (118, 26, red), (124, 40, red), (138, 48, red), (166, 50, red), (170, 53, dark), (182, 53, dark), (186, 50, warn), (206, 50, warn), (208, 50, red), (270, 50, red), (274, 53, dark), (286, 53, dark), (290, 50, red), (312, 48, red), (328, 38, red), (334, 20, steel), (348, 18, steel), (350, 0, steel)], (0, -52), 20)
for i in range(10):
    with tank.under(Matrix.Translation((0, -52, 0)) @ spin(0, 0, i * 36)): tank.plate('Black', [(188, 49), (194, 49), (204, 49), (198, 49), (198, 50.8), (188, 50.8)], 6, 0)
for sx in (-1, 1):
    with tank.under(Matrix.Translation((0, -52, 238)) @ spin(0, 0, sx * -90)):
        tank.plate('ClothYellow', [(-20, 49.4), (20, 49.4), (20, 51), (-20, 51)], 20, 0)
        tank.gem(['Black'], (0, 51.4, 0), 9, 13, 8, sides=4, squash=0.12)
tank.lathe([(96, 0, dark), (96, 14, dark), (104, 17, steel), (120, 17, steel), (120, 0, steel)], (0, -52), 12)
tank.sweep(steel, spline([(0, -98, 160), (0, -122, 172), (0, -124, 230), (0, -122, 288), (0, -98, 300)], 5), 6, sides=8)
pieces.append(tank.finish())

triangles(pieces)
export('ARSENAL/lanca')
if '--fotos' in sys.argv: album('modelos', 'lanca', (0, 10, 190), 1300, hip=(170, -190, 290), extra=(('6mira', (0, top, -300), (0, top, 800), 60),))
