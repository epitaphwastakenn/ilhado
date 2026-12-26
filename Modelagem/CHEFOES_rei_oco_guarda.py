from CHEFOES_escultor import *

g = Boss('guarda_oca')
peca = g.part('Guarda', None, (0, 0, 0))
steel, gold = 'HollowGlow', 'AgedGold'
tau = 2 * math.pi


def plate(rows, colors=steel, thick=0.02, outward=None): cloth(peca, rows, colors, thick, 30, outward or (lambda p: Vector((p.x, 0, p.z))))


torso = Sdf(0.03)
torso.ball((0, 1.3, 0.0), (0.33, 0.21, 0.24))
torso.ball((0, 1.1, 0.0), (0.24, 0.24, 0.2), k=0.08)
torso.ball((0.13, 1.32, 0.12), (0.14, 0.12, 0.11), k=0.05, sym=True)
torso.cap((0, 1.42, 0.21), (0, 1.02, 0.2), 0.025, k=0.06)
torso.cut((0, 0.98, 0), (0, -1, 0), 0.01)
torso.cap((0, 1.4, 0), (0, 1.8, 0), 0.15, op='-', k=0.01)
peca.sculpt(torso, 420, steel, [], 35, True)
for y, r, z in ((0.985, 0.232, 0.195), (1.485, 0.17, 0.16)): peca.tube([Vector((math.sin(a) * r, y, math.cos(a) * z)) for a in np.linspace(0, tau, 21)], 0.014, gold, 5, 0, 50, caps=(False, False))
for side in (-1, 1):
    for lift, size in ((0.0, 1.0), (-0.09, 0.95), (-0.17, 0.86)):
        rows = []
        for f in (78, 45, 14) if lift == 0 else (30, 4, -18):
            f = math.radians(f)
            rows.append([Vector((side * (0.3 + math.cos(f) * math.cos(p) * 0.21 * size), 1.42 + lift + math.sin(f) * 0.17, math.cos(f) * math.sin(p) * 0.2 * size)) for p in np.linspace(-1.75, 1.75, 9)])
        plate(rows, steel, 0.016, lambda p: Vector((side, 0.6, 0)))
        peca.tube(rows[-1], 0.012, gold, 5, 0, 50)
for a in (-125, -80, -32, 32, 80, 125):
    t = math.radians(a)
    out, along = Vector((math.sin(t), 0, math.cos(t))), Vector((math.cos(t), 0, -math.sin(t)))
    rows = [[out * (0.235 + 0.09 * k + 0.03 * (1 - u * u)) + along * u * w + Vector((0, 0.96 - 0.3 * k, 0)) for u in np.linspace(-1, 1, 5)] for k, w in ((0, 0.085), (0.4, 0.105), (0.8, 0.09), (1.0, 0.03))]
    plate(rows, steel, 0.014, lambda p, o=out: o)
    peca.tube([row[0] for row in rows] + [row[-1] for row in rows][::-1], 0.01, gold, 4, 0, 50)
for side in (-1, 1): peca.tube([(side * 0.05, 1.44, 0.21), (side * 0.12, 1.28, 0.25), (side * 0.05, 1.08, 0.235)], [0.012, 0.014, 0.008], gold, 4, 7, 50)
g.save()
