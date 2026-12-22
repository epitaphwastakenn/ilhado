import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
dark, steel, plate, warn = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Hazard'

cell = Peca('Celula')
cell.lathe([(-62, 0, dark), (-62, 26, dark), (-56, 31, dark), (-40, 31, steel), (-38, 27, 'Xp'), (38, 27, 'Xp'), (40, 31, steel), (56, 31, dark), (62, 26, dark), (62, 14, dark), (62, 13, 'Gold'), (72, 12, 'Gold'), (72, 0, 'Gold')], sides=16)
for i in range(4):
    with cell.under(spin(0, 0, i * 90)):
        cell.block(plate, (0, 29, 0), (13, 7, 84), 2)
        cell.block(dark, (0, 32.6, 0), (6, 2, 50), 0.6)
for z in (-14, 14): cell.ring(dark, (0, 0, z), (0, 0, 1), 29.4, 25, 6, sides=16)
cell.ring(warn, (0, 0, -48), (0, 0, 1), 32, 29, 6, sides=16)
pieces = [cell.finish()]

fuel = Peca('Combustivel', (300, 0, 0))
with fuel.under(Matrix.Translation((300, 0, 0))):
    fuel.lathe([(-92, 0, 'RoofRed'), (-92, 34, 'RoofRed'), (-84, 45, 'RoofRed'), (-66, 48, 'RoofRed'), (-64, 50, dark), (-54, 50, dark), (-52, 48, 'RoofRed'), (-16, 48, warn), (16, 48, warn), (18, 48, 'RoofRed'), (52, 48, 'RoofRed'), (54, 50, dark), (64, 50, dark), (66, 47, 'RoofRed'), (82, 36, 'RoofRed'), (88, 18, steel), (104, 18, steel), (106, 11, steel), (122, 11, steel), (122, 0, steel)], sides=20)
    for i in range(10):
        with fuel.under(spin(0, 0, i * 36)): fuel.block('Black', (0, 48, 0), (9, 2.4, 31), 0.4, (0, 0, 0))
    fuel.ring('Red', (0, 0, 118), (0, 0, 1), 26, 18, 7, sides=18)
    for i in range(3):
        with fuel.under(Matrix.Translation((0, 0, 118)) @ spin(0, 0, i * 60)): fuel.block('Red', (0, 0, 0), (42, 5, 5), 1)
    fuel.block(dark, (0, 0, 122), (12, 12, 8), 2)
pieces.append(fuel.finish())

load = Peca('Foguete', (600, 0, 0))
with load.under(Matrix.Translation((600, 0, 150))):
    load.lathe([(-306, 0, 'Soot'), (-300, 8, 'Soot'), (-304, 13, 'BrassDark'), (-290, 11, 'BrassDark'), (-286, 16, steel), (-176, 16, steel), (-164, 20, steel), (-152, 27.4, 'ClothOlive'), (-116, 27.4, 'ClothOlive'), (-114, 27.4, 'ClothYellow'), (-104, 27.4, 'ClothYellow'), (-102, 27.4, 'Red'), (-78, 26, 'Red'), (-52, 21.5, 'Red'), (-28, 14.6, 'Red'), (-20, 11.6, dark), (-6, 5, dark), (0, 0, dark)], sides=16)
    for i in range(4):
        with load.under(spin(0, 0, 45 + i * 90)): load.plate(dark, [(-298, 12), (-222, 12), (-250, 46), (-306, 46)], 2.4, 0.8, edge=steel)
    load.ring(dark, (0, 0, -240), (0, 0, 1), 18, 14, 10, sides=16)
pieces.append(load.finish())

triangles(pieces)
export('ARSENAL/municao')
if '--fotos' in sys.argv: album('modelos', 'municao', (300, 0, 0), 900)
