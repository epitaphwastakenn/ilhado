from CHEFOES_fortaleza_kit import *
import CHEFOES_fortaleza_foto as foto

b = Boss('reliquia_fortaleza_viva')
r = b.part('Reliquia', None, (0, 0, 0))
outline = [(-0.135, 0.05), (0.135, 0.05), (0.215, 0.47), (-0.215, 0.47)]
rows = []
for z, grow in ((-0.11, -0.022), (-0.088, 0.0), (0.088, 0.0), (0.11, -0.022)): rows.append([Vector((x + math.copysign(grow, x), y + (grow if y > 0.2 else -grow), z)) for x, y in outline])
r.loft(rows, lambda i, s: (dark, stone, dark, light)[(s + i) % 4], 0, True, (True, True))
for (x, y, w, h, c) in ((-0.1, 0.41, 0.13, 0.06, light), (0.12, 0.42, 0.1, 0.05, dark), (-0.075, 0.105, 0.08, 0.05, dark), (0.07, 0.1, 0.07, 0.045, light)):
    for s in (-1, 1): plate(r, (x, y, s * 0.108), (0, 0, s), w, h, 0.014, c, sink=0.01)
ring = arch(0.2, 0.16, 0.27, 10)
for side in (1, -1):
    turn = aim((0, 0, side))
    extrude(r, ring, 0.012, turn @ Matrix.Translation((0, 0, 0.1)), 'CavernRockDark')
    ringStones(r, turn @ Matrix.Translation((0, 0, 0.112)), 0.2, 0.27, 0.04, 0.03, ('AgedGold', 'AgedGoldDark'), 7, 0.0, 1.3, 0.16)
    r.lathe([(0.012, 0.0), (0.03, -0.008), (0.045, -0.05), (0.052, -0.1), (0.078, -0.14), (0.082, -0.156), (0.06, -0.15)], lambda i, s: ('AgedGold', 'AgedGold', 'AgedGoldDark', 'AgedGold', 'AgedGoldDark', 'BrassDark')[min(i, 5)], 10, 25, turn @ Matrix.Translation((0, 0.345, 0.125)))
    r.ball((0, 0.18, 0.125 * side), 0.02, 'DrillIron', detail=0, crease=0)
    r.ring((0, 0.352, 0.125 * side), (0, 0, 1), 0.018, 0.006, 'DrillIron', 6, 3, 0)
    for q in (-1, 1): crack(r, wander((q * 0.17, 0.45, 0.112 * side), (q * 0.105, 0.09, 0.112 * side), 7, 0.022, 9 + q + side, (0, 0, side)), 0.022, 'LumeCyan', (0, 0, side), 0.003)
for i, (x, y, z, d, l) in enumerate(((0.19, 0.44, -0.04, (0.7, 1, -0.3), 0.13), (0.15, 0.47, 0.03, (0.2, 1, 0.2), 0.16), (0.21, 0.38, 0.03, (1, 0.5, 0.2), 0.09), (-0.2, 0.42, -0.05, (-0.8, 0.8, -0.2), 0.09))): shard(r, (x, y, z), d, 0.024, l, 30 + i)
for (x, z, w) in ((-0.1, 0.02, 0.12), (0.02, -0.05, 0.09)): r.rock((x, 0.474, z), (w, 0.018, w * 0.8), 7, mossy, (0, x * 200, 0), 4, 0)
b.save()
folder = foto.folder
os.makedirs(folder, exist_ok=True)
b.pose()
for name, yaw, dark_ in (('reliquia_0', 28, False), ('reliquia_1', 28, True), ('reliquia_2', 200, False)): foto.shoot(b, name, (math.sin(math.radians(yaw)) * 1.5, 0.55, math.cos(math.radians(yaw)) * 1.5), (0, 0.26, 0), 24, (640, 640), dark_, None, 'CavernRock')
