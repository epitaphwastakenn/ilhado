import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
dark, plate, trim, rubber, glow, warn = 'MetalDark', 'MetalPlate', 'MetalPlateDark', 'Rubber', 'Xp', 'Hazard'
axis = 60


def grip(p, color, inlay):
    p.plate(color, [(-28, 6), (30, 6), (22, -30), (-2, -96), (-6, -110), (-62, -110), (-66, -98), (-44, -52), (-32, -20)], 19, 5)
    for i in range(4): p.block(inlay, (0, -36 - i * 15, -14 - i * 6.4), (41, 6, 34), 1.5, (-22, 0, 0))
    p.plate(rubber, [(-8, -108), (-62, -108), (-66, -120), (-10, -120)], 21, 4)
    p.sweep(dark, spline([(0, -4, 84), (0, -28, 80), (0, -36, 62), (0, -36, 34), (0, -26, 22)], 4), 4.4, sides=6, flat=1.5)
    p.sweep(trim, spline([(0, 6, 44), (0, -10, 40), (0, -24, 47)], 4), [4, 4, 2.6], sides=6)


body = Peca('Corpo')
grip(body, rubber, dark)
body.loft(dark, [(-128, 22, 92, 24), (-104, 10, 98, 32), (60, 4, 98, 34), (214, 6, 98, 34), (246, 16, 100, 30)], 9, trim)
body.plate(plate, [(-96, 30), (-84, 18), (26, 18), (44, 32), (196, 32), (210, 44), (210, 76), (192, 88), (-82, 88), (-96, 76)], 37, 3, edge='White')
body.plate(dark, [(-60, 40), (6, 40), (20, 52), (20, 66), (8, 76), (-60, 76)], 38.4, 1.2)
body.plate(glow, [(-52, 47), (2, 47), (13, 56), (13, 63), (5, 69), (-52, 69)], 39.2, 0.8)
for i in range(4): body.block(dark, (0, 58, -40 + i * 14), (80.4, 24, 4), 0.6)
for z in (60, 88, 116, 144, 172):
    body.plate(dark, [(z, 46), (z + 11, 46), (z + 19, 74), (z + 8, 74)], 38.2, 0.8)
body.block(warn, (0, 24, 150), (72, 5, 96), 1)
for i in range(6): body.block('Black', (0, 24, 110 + i * 16), (72.8, 5.4, 6), 0.4, (0, 0, 0))
body.block(rubber, (0, 102, 52), (30, 10, 250), 2)
for i in range(12): body.block(trim, (0, 108, -62 + i * 21), (36, 6, 12), 1.4)

body.block(dark, (0, -4, 134), (50, 26, 108), 4)
body.block(trim, (0, -14, 134), (56, 8, 114), 3)

for side in (1, -1):
    y = axis + side * 31
    body.plate(dark, [(236, y - side * 13), (900, y - side * 9), (934, y - side * 9), (912, y + side * 13), (820, y + side * 16), (236, y + side * 16)], 15, 3.4, edge=trim)
    body.plate(trim, [(250, y + side * 13), (640, y + side * 13), (620, y + side * 21), (268, y + side * 21)], 10, 2)
    body.block(glow, (0, y - side * 12.6, 570), (12, 4.4, 650), 0.8)
body.rod('Glass', (0, axis, 236), (0, axis, 318), 12, sides=12)
body.rod(glow, (0, axis, 300), (0, axis, 330), 7, sides=10, tip=2)

coils = 6
for i in range(coils):
    z = 288 + i * 104
    s = 1 - i * 0.035
    body.plate(plate if i % 2 == 0 else dark, [(z - 21, axis - 56 * s), (z + 13, axis - 56 * s), (z + 21, axis - 44 * s), (z + 21, axis + 44 * s), (z + 13, axis + 56 * s), (z - 21, axis + 56 * s), (z - 15, axis + 40 * s), (z - 15, axis - 40 * s)], 32 * s, 4, edge='White' if i % 2 == 0 else trim)
    body.plate(glow, [(z - 9, axis - 30), (z + 9, axis - 30), (z + 9, axis + 30), (z - 9, axis + 30)], 33.4 * s, 0.8)
    body.plate(dark, [(z - 4, axis - 34), (z + 4, axis - 34), (z + 4, axis + 34), (z - 4, axis + 34)], 34.4 * s, 0.6)
    body.block(trim, (0, axis + 57 * s, z), (26, 7, 22), 2)
for side in (1, -1):
    body.sweep(rubber, spline([(32, axis + side * 20, 210), (40, axis + side * 34, 262), (38, axis + side * 40, 340), (36, axis + side * 38, 420)], 5), 5.4, sides=6)
    body.sweep('ClothOrange', spline([(-32, axis + side * 14, 210), (-41, axis + side * 26, 262), (-39, axis + side * 34, 330), (-36, axis + side * 36, 400)], 5), 5, sides=6)

for side in (-1, 1):
    x = side * 25
    body.lathe([(252, 0, dark), (252, 12, dark), (258, 15, dark), (272, 15, dark), (274, 17, trim), (404, 17, trim), (406, 15, dark), (420, 15, dark), (426, 11, dark), (426, 0, dark)], (x, -14), 12)
    for i in range(5): body.lathe([(282 + i * 24, 12, 'Crystal'), (282 + i * 24, 18, 'Crystal'), (288 + i * 24, 18, 'Crystal'), (288 + i * 24, 12, 'Crystal'), (282 + i * 24, 12, 'Crystal')], (x, -14), 12)
body.block(dark, (0, -6, 338), (34, 22, 170), 4)
body.plate(rubber, [(316, -20), (366, -20), (360, -50), (356, -92), (346, -100), (330, -100), (320, -92), (322, -50)], 15, 5)

body.plate(dark, [(-122, 84), (-122, 58), (-250, 46), (-396, 30), (-408, 34), (-408, 82), (-392, 92), (-150, 94)], 17, 4, edge=trim)
body.plate(dark, [(-122, 34), (-122, 14), (-210, -20), (-372, -66), (-408, -66), (-408, -30), (-388, -28), (-236, 6)], 13, 4, edge=trim)
body.plate(plate, [(-214, 88), (-228, 104), (-344, 104), (-360, 90)], 22, 5, edge='White')
body.plate(rubber, [(-400, -78), (-400, 94), (-424, 88), (-432, 40), (-430, -40), (-420, -80)], 23, 6)
body.sweep('ClothOrange', spline([(0, 16, -118), (0, 0, -160), (0, 14, -220), (0, 2, -286), (0, 20, -340)], 5), 6, sides=6)
body.rod(trim, (0, 22, -346), (0, 22, -388), 14, sides=10)

eye = 158
pieces = [body.finish()]
body = Peca('Luneta')
body.plate(trim, [(-34, 108), (44, 108), (30, 134), (-20, 134)], 15, 3)
body.plate(trim, [(100, 108), (168, 108), (154, 134), (114, 134)], 15, 3)
body.loft(dark, [(-86, eye - 20, eye + 20, 20), (-70, eye - 26, eye + 26, 26), (-30, eye - 27, eye + 27, 27), (-10, eye - 23, eye + 23, 23), (120, eye - 23, eye + 23, 23), (150, eye - 32, eye + 32, 32), (226, eye - 33, eye + 33, 33), (238, eye - 28, eye + 40, 30)], 9, trim)
body.lathe([(238.5, 0, 'Denim'), (238.5, 22, 'Denim'), (236, 26, 'Black')], (0, eye), 14)
body.lathe([(-86.5, 18, 'Black'), (-86.6, 15, 'Black'), (-84, 0, 'Denim')], (0, eye), 14)
body.lathe([(-98, 14, rubber), (-98, 21, rubber), (-84, 22, rubber), (-84, 14, rubber), (-98, 14, rubber)], (0, eye), 14)
body.plate(glow, [(24, eye - 4), (92, eye - 4), (92, eye + 4), (24, eye + 4)], 23.8, 0.5)
body.rod(rubber, (0, eye + 20, 60), (0, eye + 38, 60), 14, sides=10)
body.rod(trim, (0, eye + 36, 60), (0, eye + 41, 60), 10, sides=10)

pieces.append(body.finish())

cell = Peca('Celula', (0, -6, 134))
cell.block(plate, (0, -46, 134), (42, 78, 90), 7)
cell.block(dark, (0, -88, 134), (50, 16, 100), 5)
cell.block(warn, (0, -78, 134), (43.6, 4, 91.6), 0.8)
for i in range(4): cell.block(glow, (0, -46, 104 + i * 20), (44, 44, 10), 1.4)
for i in range(5): cell.block(dark, (0, -46, 94 + i * 20), (45.4, 52, 4), 0.8)
cell.block(dark, (0, -14, 134), (34, 20, 78), 3)
for side in (-1, 1): cell.block('Gold', (side * 9, -5, 134), (6, 8, 60), 1)
pieces.append(cell.finish())

triangles(pieces)
export('ARSENAL/railgun')
if '--fotos' in sys.argv: album('modelos', 'railgun', (0, 40, 250), 1480, hip=(170, -190, 280), extra=(('6mira', (0, eye, -190), (0, eye, 800), 60),))
