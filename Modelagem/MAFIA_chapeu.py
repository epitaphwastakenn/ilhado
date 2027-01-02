import math, os, sys
import bpy
import CABECA_kit as K
import CABECA_chapeus as H
from CABECA_kit import *

pi = math.pi
base = (0, 1.704, -0.004)


def crease(p):
    x, y, z = p
    high = rise(1.8, 1.92, y)
    pinch = rise(0.0, 0.17, z) * high
    x *= 1 - 0.34 * pinch * rise(0.0, 0.08, abs(x))
    dent = bell(x, 0, 0.062) * (1 - rise(0.13, 0.21, abs(z + 0.01)))
    y -= 0.05 * dent * rise(1.885, 1.925, p[1])
    y += 0.014 * rise(0.03, 0.17, z) * high * (1 - dent)
    return (x, y, z)


def round_at(t, wide, deep, square=2.5): return (wide * M.power(math.sin(t), square), deep * M.power(math.cos(t), square) - 0.004)
def way_at(t): return norm((M.power(math.sin(t), 1.4), 0, M.power(math.cos(t), 1.4)))


def fedora():
    m = Mold(crease=50)
    light = Mold.light
    around_ = 32 if light else 44
    rings = [(1.69, 0.268, 0.254, 2.5, -0.004), (1.74, 0.266, 0.252, 2.5, -0.004), (1.79, 0.26, 0.246, 2.5, -0.004), (1.835, 0.25, 0.237, 2.45, -0.005), (1.875, 0.238, 0.226, 2.4, -0.006), (1.905, 0.222, 0.211, 2.35, -0.006), (1.922, 0.204, 0.194, 2.3, -0.006), (1.929, 0.18, 0.171, 2.2, -0.006), (1.93, 0.146, 0.142, 2.1, -0.006), (1.93, 0.108, 0.112, 2.0, -0.006), (1.93, 0.068, 0.078, 2.0, -0.006), (1.93, 0.03, 0.038, 2.0, -0.006)]
    H.crown(m, rings, 'hat', sides=around_, change=crease)
    curve = lambda a, w: w ** 1.5 * (0.034 * max(0.0, -math.cos(a)) ** 1.5 + 0.026 * abs(math.sin(a)) ** 2 - 0.05 * max(0.0, math.cos(a)) ** 1.6) - 0.005 * math.sin(pi * w)
    tops = H.brim(m, base, (0.262, 0.248), (0.384, 0.392), curve, 0.0125, 'hat', 'hatTrim', sides=around_, rings=5)
    edge = [M.plus(m.points[i], (0, -0.0042, 0)) for i in tops[-1]]
    tube(m, edge, 0.0074, 'hatTrim', 5 if light else 6, True)
    floor = [m.add((q[0], 1.7, q[1])) for q in (round_at(tau * k / around_, 0.262, 0.248) for k in range(around_))]
    top = m.add((0, 1.712, -0.004))
    for k in range(around_): m.face([floor[k], floor[(k + 1) % around_], top], 'gearDarker', (0, -1, 0))
    count = 28 if light else 44
    path, ups = [], []
    for k in range(count):
        t = tau * k / count
        x, z = round_at(t, 0.2695, 0.2555)
        path.append((x, 1.737, z))
        ups.append(way_at(t))
    ribbon(m, path, ups, 0.05, 0.0056, 'wine', True, 0.008)
    for y in (1.7145, 1.7595): tube(m, [M.plus((p[0], y - 0.0008 * (y > 1.74), p[2]), u, 0.0045) for p, u in zip(path, ups)], 0.0024, 'wineDark', 4, True)
    t = 1.32
    x, z = round_at(t, 0.2695, 0.2555)
    out = way_at(t)
    frame = basis(out)
    middle = M.plus((x, 1.737, z), out, 0.0105)
    for s in (-1, 1):
        fan = [(s * 0.004, -0.011), (s * 0.05, -0.021), (s * 0.044, 0.0), (s * 0.05, 0.021), (s * 0.004, 0.011)]
        plate(m, K.flatspot(M.plus(middle, out, -0.004), frame), fan if s > 0 else fan[::-1], 0.0072, 'wine', rings=0, dome=0.003)
    rbox(m, M.plus(middle, out, 0.002), frame, (0.0165, 0.0285, 0.0125), 'wineDark')
    way = norm(M.plus(M.plus(scaled(frame[0], -0.42 if frame[0][2] > 0 else 0.42), (0, 1, 0), 1.0), out, 0.1))
    root = M.plus(M.plus(middle, (0, -0.012, 0)), out, 0.0)
    side = norm(M.cross(way, out))
    shape = [(0.0, 0.0035), (0.2, 0.0135), (0.45, 0.0175), (0.7, 0.015), (0.9, 0.0085), (1.0, 0.0015)]
    rows = []
    for f, wide in shape:
        c = M.plus(M.plus(root, way, 0.128 * f), out, 0.008 * math.sin(pi * f * 0.8))
        rows.append([m.add(M.plus(M.plus(c, side, wide * a), out, b)) for a, b in ((-1, 0.0), (0, 0.0042), (1, 0.0), (0, -0.0026))])
    for a, b in zip(rows, rows[1:]):
        for k in range(4):
            ring = [a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k]]
            m.face(ring, 'gold' if a is rows[-2] else 'lace' if a in rows[2:4] else 'gearDark', M.minus(m.middle(ring), M.plus(root, way, 0.128 * 0.5)) if False else (out if k in (0, 1) else scaled(out, -1)))
    m.face(rows[0], 'gearDark', scaled(way, -1))
    m.face(rows[-1], 'gold', way)
    return [m]


items = {'chapeu_mafia': dict(forma=fedora, cor=('RoofSlateDark', 'DrillIron'), escala=0.52, budget=2000, boneco=dict(hair=1, hat=0))}
args = sys.argv[sys.argv.index('--') + 1:]
K.reset()
K.M.groups = list(K.M.groups) + ['Extra%d' % i for i in range(40)]
if 'ver' in args:
    pieces = K.library()
    for name, item in items.items():
        K.clear()
        K.tint(*item['cor'])
        K.Mold.ground = False
        K.dummy(pieces, **item['boneco'], body=True)
        molds = item['forma']()
        print('PECA', name, sum(len(f) - 2 for m in molds for f in m.faces))
        for mold in molds: mold.build()
        K.shoot(K.root + '/shots/blender/v_' + name, (0, 40, 90, 180, (-35, 28)), (0, 1.62, 0), 0.95, size=440)
else:
    for name, item in items.items():
        K.tint(*item['cor'])
        K.Mold.ground = False
        worn = K.record('ROUPA/' + name + '_vestida', K.worn_entries(item['forma']()))
        K.Mold.ground = True
        rest = lambda: K.settle(item['forma'](), item['escala'], 180)
        icon = K.loose_entry(rest())
        K.clear()
        K.Mold.light = True
        low = K.slim(rest(), item['budget'], 0.016)
        K.Mold.light = False
        loose = K.record('ROUPA/' + name, [K.slim_entry(low), ('icone',) + icon[1:]])
        print('SAIU', name, worn, loose - len(icon[4]) // 3)
