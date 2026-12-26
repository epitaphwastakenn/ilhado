from CHEFOES_escultor import *

b = Boss('galeao_itens')
gold, goldDark, bone_, spirit = 'AgedGold', 'AgedGoldDark', 'OldBone', 'GhostGlow'

relic = b.part('Bussola', None, (0, 0, 0))
base = Matrix.Translation((0, 0.13, 0.04)) @ turn((21, 0, 0))
relic.lathe([(0.02, -0.075), (0.16, -0.07), (0.215, -0.035), (0.235, 0.0), (0.24, 0.035), (0.225, 0.055), (0.2, 0.05), (0.195, 0.03)], lambda i, s: goldDark if i in (1, 2) else gold, 18, 30, base)
relic.lathe([(0.197, 0.0), (0.197, 0.032), (0.0, 0.034)], bone_, 18, 20, base)
for k in range(8):
    a = k * math.pi / 4
    long_ = 0.165 if k % 2 == 0 else 0.1
    d = Vector((math.sin(a), 0, math.cos(a)))
    side = Vector((math.cos(a), 0, -math.sin(a)))
    points = [base @ (d * 0.03 + side * 0.022 + Vector((0, 0.037, 0))), base @ (d * long_ + Vector((0, 0.037, 0))), base @ (d * 0.03 - side * 0.022 + Vector((0, 0.037, 0))), base @ Vector((0, 0.044, 0))]
    relic.mesh(points, [(1, 0, 3), (2, 1, 3)], 'CavernMossDark' if k % 2 == 0 else goldDark, 5)
for k in range(24):
    a = k * math.pi / 12
    relic.box((math.sin(a) * 0.182, 0.038, math.cos(a) * 0.182), (0.008, 0.006, 0.02 if k % 3 else 0.03), 'GhostWoodDark', (0, math.degrees(a), 0), 0, matrix=base)
needle = base @ turn((0, 32, 0))
relic.mesh([needle @ Vector(p) for p in ((-0.02, 0.06, 0), (0, 0.058, 0.17), (0.02, 0.06, 0), (0, 0.074, 0), (0, 0.058, -0.13))], [(3, 1, 0), (2, 1, 3), (4, 3, 0), (4, 2, 3)], [spirit, spirit, 'CastleBanner', 'CastleBanner'], 5)
relic.ball(base @ Vector((0, 0.07, 0)), 0.018, gold, detail=1)
lid = Matrix.Translation(base @ Vector((0, 0.045, -0.235))) @ turn((21 - 102, 0, 0)) @ Matrix.Translation((0, 0, 0.235))
relic.lathe([(0.0, 0.05), (0.13, 0.045), (0.205, 0.022), (0.232, -0.01), (0.238, -0.03), (0.215, -0.03), (0.19, 0.0), (0.0, 0.018)], lambda i, s: 'CavernMossDark' if i == 6 else goldDark if i in (1, 5) else gold, 18, 30, lid)
face = lid @ Matrix.Translation((0, -0.006, 0)) @ aim((0, -1, 0), (0, 0, 1))
relic.put(skull(True, bone_, 'Black'), face @ Matrix.Translation((0, -0.055, 0.0)) @ place(s=(0.15, 0.15, 0.062)))
for side in (-1, 1): relic.ball(face @ Vector((side * 0.031, 0.012, 0.036)), (0.018, 0.018, 0.01), spirit, detail=1)
for side in (-1, 1): relic.tube([face @ Vector((side * 0.075, -0.06, 0.004)), face @ Vector((side * 0.12, 0.0, 0.004)), face @ Vector((side * 0.1, 0.08, 0.004)), face @ Vector((side * 0.13, 0.11, 0.004))], [0.011, 0.014, 0.01, 0.003], gold, 5, 8, 40)
relic.rod(base @ Vector((-0.07, 0.045, -0.236)), base @ Vector((0.07, 0.045, -0.236)), 0.022, 0.022, goldDark, 8, 0.004)
relic.rod(base @ Vector((0, 0.0, 0.235)), base @ Vector((0, 0.0, 0.275)), 0.022, 0.028, gold, 8)
relic.ring(base @ Vector((0, 0.0, 0.305)), (1, 0, 0), 0.035, 0.009, gold, 12, 5)
for k in range(6):
    a = 0.4 + k * 0.42
    p = Vector((0.03 + 0.055 * k, 0.012 + 0.008 * (k % 2), 0.335 + 0.03 * math.sin(k * 1.1) - 0.012 * k))
    relic.ring(p, (0, 1, 0.2) if k % 2 else (0.1, 0.35, 0.9), (0.034, 0.02), 0.0085, goldDark, 8, 4)
mini = base @ Matrix.Translation((0.0, 0.15, 0.0)) @ turn((-21, 38, 5)) @ place(s=0.0135)
hullRows = [[(-1.6, 1.0, -7), (1.6, 1.0, -7), (0.3, -1.6, -5.5), (-0.3, -1.6, -5.5)], [(-2.3, 0.2, -2), (2.3, 0.2, -2), (0.5, -2.4, -2), (-0.5, -2.4, -2)], [(-2.2, 0.2, 3), (2.2, 0.2, 3), (0.4, -2.2, 3), (-0.4, -2.2, 3)], [(-0.15, 1.4, 8), (0.15, 1.4, 8), (0.1, -0.6, 6.6), (-0.1, -0.6, 6.6)]]
relic.loft([[mini @ Vector(p) for p in row] for row in hullRows], lambda i, s: spirit if s else 'FungusGlow', 20)
relic.box((0, 1.9, -5.6), (3.0, 2.2, 3.0), 'FungusGlow', bevel=0, matrix=mini)
for z, tall in ((0.4, 11.5), (4.6, 9.0), (-4.8, 8.0)): relic.rod(mini @ Vector((0, 0, z)), mini @ Vector((0, tall, z)), 0.0035, 0.0025, spirit, 4)
relic.rod(mini @ Vector((0, 1.2, 7.4)), mini @ Vector((0, 3.4, 12)), 0.003, 0.0015, spirit, 4)
for z, y0, y1, w0, w1 in ((0.4, 1.8, 6.2, 3.7, 3.2), (0.4, 6.7, 10.6, 3.0, 2.0), (4.6, 2.0, 5.4, 3.0, 2.6), (4.6, 5.8, 8.6, 2.4, 1.6)):
    grid = [[mini @ Vector((u * (w0 + (w1 - w0) * v), y0 + (y1 - y0) * v, z + 1.5 * math.sin(math.pi * (v * 0.8 + 0.1)) * (1 - 0.6 * u * u))) for u in (-1, -0.4, 0.4, 1)] for v in (0, 0.5, 1)]
    cloth(relic, grid, 'White' if y0 > 5.5 else spirit, 0.003, 20, lambda p: mini.to_3x3() @ Vector((0, 0, 1)))
for k in range(9):
    a = k * 2 * math.pi / 9
    p = mini @ Vector((math.sin(a) * 4.4, -2.2 + 0.5 * (k % 2), math.cos(a) * 8.6))
    relic.tuft(p, mini.to_3x3() @ Vector((math.cos(a), 0.45, -math.sin(a))), (0, 1, 0), 0.06, 0.022, 'FungusGlow' if k % 2 else spirit, None, 0.3)

gun = b.part('Canhao', None, (0, 0, 0))
barrel = turn((90, 0, 0))
gun.gel.lathe([(0.0, -0.62), (0.075, -0.56), (0.055, -0.48), (0.19, -0.43), (0.18, -0.14), (0.2, -0.1), (0.165, 0.0), (0.135, 0.66), (0.185, 0.76), (0.175, 0.85), (0.115, 0.86), (0.1, 0.7)], lambda i, s: 'White' if i == 10 else 'FungusGlow' if i in (4, 5, 7, 8) else spirit, 10, 30, barrel)
for side in (-1, 1):
    gun.gel.slab([(side * 0.21, -0.02, -0.5), (side * 0.21, -0.12, -0.52), (side * 0.21, -0.3, -0.5), (side * 0.21, -0.3, 0.32), (side * 0.21, -0.08, 0.32), (side * 0.21, 0.03, 0.06), (side * 0.21, 0.03, -0.12), (side * 0.21, -0.06, -0.2)], (side, 0, 0), 0.07, 'CavernMoss', 0.012)
    for z in (-0.36, 0.2):
        gun.gel.rod((side * 0.26, -0.34, z), (side * 0.33, -0.34, z), 0.115, 0.115, spirit, 9, 0.012)
        gun.glow.rod((side * 0.33, -0.34, z), (side * 0.345, -0.34, z), 0.035, 0.03, 'White', 6)
for z in (-0.36, 0.2): gun.gel.rod((-0.26, -0.34, z), (0.26, -0.34, z), 0.04, 0.04, 'CavernMoss', 6)
gun.gel.rod((-0.27, 0, -0.02), (0.27, 0, -0.02), 0.05, 0.05, 'FungusGlow', 7)
gun.glow.ring((0, 0, 0.8), (0, 0, 1), 0.185, 0.016, 'White', 12, 4)
gun.glow.ring((0, 0, -0.12), (0, 0, 1), 0.2, 0.014, 'White', 12, 4)
for k, (x, z, long_) in enumerate(((-0.24, 0.16, 1.0), (0.24, 0.1, 1.15), (-0.12, -0.3, 0.85), (0.14, -0.36, 1.0), (0.0, 0.0, 1.3))):
    gun.gel.tube([(x, -0.38, z), (x * 1.2, -0.5, z - 0.16 * long_), (x * 0.9 + 0.05, -0.5 - 0.05 * (k % 2), z - 0.5 * long_), (x * 0.5, -0.36 - 0.07 * (k % 3), z - 0.86 * long_)], [0.085, 0.085, 0.05, 0.0], spirit if k % 2 else 'FungusGlow', 5, 7, 40, 0.7)
ball = b.part('BalaFantasma', None, (0, 0, 0), prop=True)
ball.glow.ball((0, 0, 0), 0.17, 'White', detail=1, crease=10)
for k in range(5):
    a = k * 2 * math.pi / 5
    d = Vector((math.cos(a), math.sin(a), 0))
    ball.glow.tube([d * 0.12, d * 0.17 + Vector((0, 0, -0.25)), d * 0.05 + Vector((0, 0, -0.7 - 0.2 * (k % 2)))], [0.08, 0.06, 0.0], spirit if k % 2 else 'FungusGlow', 4, 0, 30)

if __name__ == '__main__':
    b.save()
    if argument() != 'rapido':
        b.photo('bussola', (-30, 25, 90, 200), 22, 700, focus=(0, 0.24, 0), reach=0.42, hide=('Canhao',))
        b.pose(shift={'Canhao': (0, 0.85, 0)})
        b.photo('canhao', (40, 90), 14, 700, focus=(0, 0.7, 0), reach=1.05, hide=('Bussola',))
