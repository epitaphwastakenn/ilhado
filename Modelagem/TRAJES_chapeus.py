import math, os, sys
import bpy
import CABECA_kit as K
import CABECA_chapeus as H
from CABECA_kit import *

pi = math.pi
K.shades.update({'arcaneLume': ((110, 236, 250), 'LumeCyan'), 'arcaneLumeDeep': ((46, 150, 214), 'LumeBlue'), 'mineLamp': ((255, 206, 120), 'TorchGlow'), 'arcaneLining': ((20, 24, 46), 'DeepBlack'), 'mineGray': ((92, 96, 104), 'SteelGrayDark'), 'mineGrayDark': ((62, 65, 72), 'MetalDark'), 'outfitGold': ((232, 178, 66), 'Gold'), 'outfitGoldDeep': ((172, 118, 38), 'AgedGoldDark'), 'outfitRoyalDeep': ((30, 58, 122), 'ClothNavy'), 'orange': ((232, 124, 48), 'ClothOrange')})

stations = [(0.0, 0.292, 0.262, 0.262, 0.236, 1.6), (0.12, 0.272, 0.276, 0.272, 0.236, 1.6), (0.3, 0.19, 0.29, 0.283, 0.238, 1.6), (0.48, 0.07, 0.297, 0.291, 0.238, 1.6), (0.64, -0.06, 0.296, 0.292, 0.238, 1.6), (0.78, -0.17, 0.276, 0.283, 0.234, 1.6), (0.89, -0.252, 0.226, 0.255, 0.218, 1.6), (0.96, -0.3, 0.142, 0.195, 0.16, 1.612), (1.0, -0.322, 0.05, 0.095, 0.07, 1.64)]


def station(u):
    for a, b in zip(stations, stations[1:]):
        if u <= b[0]:
            t = (u - a[0]) / (b[0] - a[0])
            return tuple(lerp(p, q, t) for p, q in zip(a, b))
    return stations[-1]


def cowl(u, f, extra=0.0):
    _, z, wide, high, low, middle = station(u)
    reach = lerp(2.5, pi, rise(0.05, 0.5, u))
    a = (f * 2 - 1) * reach
    s, c = math.sin(a), math.cos(a)
    side = abs(s)
    behind = rise(0.3, 0.85, u)
    x = (wide + extra) * M.power(s, 2.5 if c > 0 else 2.2)
    y = middle + ((high if c > 0 else low) + extra) * M.power(c, 2.35 if c > 0 else 2.7)
    peak = max(0.0, c) ** 5
    under = max(0.0, -c)
    z += 0.036 * peak * (1 - rise(0.0, 0.25, u)) - 0.06 * (1 - rise(0.0, 0.4, u)) * under + 0.075 * behind * under - 0.06 * peak * rise(0.55, 0.95, u)
    y += 0.052 * peak * bell(u, 0.82, 0.2) - 0.012 * peak * bell(u, 0.3, 0.14)
    loose = rise(0.16, 0.34, u) * (1 - rise(0.88, 1.0, u))
    fold = 0.0105 * math.sin(u * 15 + abs(a) * 3.6) + 0.006 * math.sin(u * 27 - abs(a) * 4.4 + 1.3)
    grip = 0.010 * math.sin(u * 46) * rise(1.75, 2.3, abs(a)) * (1 - rise(2.7, 3.0, abs(a)))
    x += math.copysign((max(-0.004, fold) + grip) * loose * side ** 0.5, x)
    y += max(-0.003, fold) * loose * max(0.0, c) * (1 - peak)
    return (x, y, z)


def hood():
    m = Mold(crease=60)
    rows, cols = (12, 24) if Mold.light else (30, 60)
    us = [(k / rows) ** 0.92 for k in range(rows + 1)]
    grid = [[m.add(cowl(u, k / cols)) for k in range(cols + 1)] for u in us]
    core = lambda p: (0, 1.62, max(-0.18, min(0.2, p[2])))
    for a, b in zip(grid, grid[1:]): m.bridge(a, b, 'hat', core, closed=False)
    tip = m.add((0, 1.655, -0.328))
    for k in range(cols): m.face([grid[-1][k], grid[-1][k + 1], tip], 'hat', (0, 0, -1))
    inner = [[m.add(cowl(u, k / cols, -0.012)) for k in range(cols + 1)] for u in us if u < 0.86]
    for a, b in zip(inner, inner[1:]):
        for k in range(cols):
            ring = [a[k], a[k + 1], b[k + 1], b[k]]
            m.face(ring, 'arcaneLining', M.minus(core(m.middle(ring)), m.middle(ring)))
    back = m.add(m.middle(inner[-1]))
    for k in range(cols): m.face([inner[-1][k], inner[-1][k + 1], back], 'arcaneLining', (0, 0, 1))
    for side in (0, -1):
        edge = [r[side] for r in grid[:len(inner)]]
        fold = [r[side] for r in inner]
        for i in range(len(inner) - 1): m.face([edge[i], edge[i + 1], fold[i + 1], fold[i]], 'hatTrim', (0, -1, 0))
    fs = [k / 40 for k in range(41)]
    lip = [mix(cowl(0.0, f, 0.001), cowl(0.0, f, -0.013), 0.4) for f in fs]
    tube(m, lip, 0.0095, 'outfitGold', 6 if Mold.light else 8)

    def strip(u0, u1, lift, color):
        ring = [[m.add(cowl(u, f, h)) for f in fs] for u, h in ((u0, 0.0), (u0, lift), (u1, lift), (u1, 0.0))]
        for a, b in zip(ring, ring[1:]): m.bridge(a, b, color, core, closed=False)

    strip(0.03, 0.16, 0.0075, 'outfitGoldDeep')
    strip(0.162, 0.176, 0.0098, 'outfitGold')
    count = 6 if Mold.light else 10
    for k in range(-count // 2, count // 2 + 1):
        f = 0.5 + k * 0.068
        if not 0.1 < f < 0.9: continue
        u = 0.098
        p = cowl(u, f, 0.0078)
        along = norm(M.minus(cowl(u, f + 0.01, 0.005), cowl(u, f - 0.01, 0.005)))
        ahead = norm(M.minus(cowl(u + 0.02, f, 0.005), cowl(u - 0.02, f, 0.005)))
        n = norm(M.cross(along, ahead))
        if M.dot(n, M.minus(p, core(p))) < 0: n = scaled(n, -1)
        big = k % 2 == 0
        a, b = (0.0135, 0.0105) if big else (0.0055, 0.0055)
        plate(m, K.flatspot(p, (along, ahead, n)), [(0, b), (a, 0), (0, -b), (-a, 0)], 0.0034, 'arcaneLume' if big else 'arcaneLumeDeep', rings=0)
    seam = [cowl(u, 0.5, 0.0015) for u in [lerp(0.19, 0.97, k / 14) for k in range(15)]]
    tube(m, seam, 0.0042, 'hatTrim', 5)
    if not Mold.light:
        for f in (0.24, 0.76):
            p = cowl(0.42, f, 0.001)
            along = norm(M.minus(cowl(0.42, f + 0.01), cowl(0.42, f - 0.01)))
            ahead = norm(M.minus(cowl(0.44, f), cowl(0.4, f)))
            n = norm(M.cross(along, ahead))
            if M.dot(n, M.minus(p, core(p))) < 0: n = scaled(n, -1)
            frame = (ahead, scaled(along, 1 if along[1] > 0 else -1), n)
            circle = [M.plus(M.plus(p, frame[0], 0.034 * math.cos(tau * k / 20)), frame[1], 0.034 * math.sin(tau * k / 20)) for k in range(20)]
            tube(m, [M.plus(q, n, 0.001) for q in circle], 0.0026, 'outfitGold', 5, True)
            for a, b in (((0, 0.024), (0.02, 0)), ((0.02, 0), (0, -0.024)), ((0, -0.024), (-0.02, 0)), ((-0.02, 0), (0, 0.024))): tube(m, [M.plus(M.plus(M.plus(p, frame[0], x), frame[1], y), n, 0.0015) for x, y in (a, b)], 0.0023, 'arcaneLumeDeep', 5)
    return [m]


def miner():
    m = Mold(crease=38)
    line = lambda t: K.around(t, 1.722, 1.704, 1.672, 1.636)
    thick = lambda t, v: 0.036 + 0.024 * rise(0.05, 0.9, v)
    shell(m, line, thick, 'hat', columns=48, rows=12, rim='hatTrim')
    count = 48
    loops = []
    for reach, drop in ((0.03, 0.014), (0.052, 0.005), (0.066, -0.004), (0.068, -0.0105), (0.05, -0.01), (0.026, -0.002)):
        loop = []
        for k in range(count):
            t = lerp(-pi, pi, k / count)
            n = K.skin_normal(t, line(t))
            flat = norm((n[0], 0, n[2]))
            ahead = 1 + 0.75 * (1 - rise(0.2, 1.05, H.bent(t))) + 0.35 * rise(2.0, 2.9, H.bent(t))
            loop.append(m.add(M.plus(M.plus(K.skin(t, line(t)), flat, 0.03 + (reach - 0.03) * ahead if reach > 0.03 else reach), (0, 1, 0), drop)))
        loops.append(loop)
    for i, (a, b) in enumerate(zip(loops, loops[1:])):
        for k in range(count):
            j = (k + 1) % count
            ring = [a[k], a[j], b[j], b[k]]
            m.face(ring, 'mineGrayDark' if i in (1, 2) else 'hat' if i == 0 else 'hatTrim', (0, 1, 0) if i < 2 else M.minus(m.middle(ring), (0, m.middle(ring)[1] + 0.02, 0)) if i == 2 else (0, -1, 0))
    for x in (-0.074, 0.074):
        p, u = H.slice_path(x, 60, 142, 13, 0.051)
        ribbon(m, p, u, lambda t: 0.024 * (0.6 + 0.4 * math.sin(pi * t) ** 0.4), 0.0105, 'hat', sink=0.016)
    p, u = H.slice_path(0.0, 64, 150, 15, 0.0535)
    ribbon(m, p, u, 0.04, 0.0085, 'mineGrayDark', sink=0.016)
    for i in (4, 7, 10): rbox(m, M.plus(p[i], u[i], 0.0085), basis(u[i], (0, 0, 1)), (0.024, 0.007, 0.0035), 'mineGray')
    spot = onhead(0.0, 1.812, 0.05)
    way = norm((0, 0.2, 1))
    rbox(m, M.plus(spot, way, 0.004), basis(way), (0.07, 0.066, 0.03), 'mineGrayDark')
    revolve(m, spot, way, [(0.041, 0.012), (0.044, 0.018), (0.044, 0.044), (0.05, 0.05), (0.05, 0.061), (0.044, 0.064), (0.0405, 0.057)], 22, 'metalLight')
    plate(m, K.flatspot(M.plus(spot, way, 0.054), basis(way)), oval(0.041, 0.041, 2, 22), 0.003, 'mineLamp', dome=0.009, rings=2, sink=0.002)
    for a in range(3):
        q = tau * a / 3 + pi / 2
        f = basis(way)
        rbox(m, M.plus(M.plus(M.plus(spot, f[0], 0.0465 * math.cos(q)), f[1], 0.0465 * math.sin(q)), way, 0.055), f, (0.01, 0.01, 0.016), 'outfitGoldDeep')
    cable = [M.plus(spot, (0.03, 0.012, 0.0)), onhead(0.42, 1.826, 0.06), onhead(1.0, 1.815, 0.06), onhead(1.7, 1.797, 0.0565), onhead(2.4, 1.768, 0.055), onhead(2.95, 1.725, 0.058)]
    tube(m, spline(cable, 22), 0.0062, 'rubber', 6)
    for a, y in ((1.0, 1.818), (2.05, 1.784)): rbox(m, onhead(a, y, 0.06), headframe(a, y), (0.016, 0.022, 0.011), 'metalLight')
    rbox(m, onhead(pi, 1.712, 0.056), headframe(pi, 1.712), (0.086, 0.052, 0.032), 'mineGrayDark')
    rbox(m, onhead(pi, 1.712, 0.0725), headframe(pi, 1.712), (0.05, 0.012, 0.004), 'orange')
    strap = lambda t: 1.752 - 0.012 * rise(0.6, 2.4, H.bent(t))
    path, ups = track([(t, strap(t)) for t in [0.36 + (tau - 0.72) * k / 14 for k in range(15)]], 48, 0.0505)
    ribbon(m, path, ups, 0.027, 0.0055, 'leather', sink=0.012, edge='leatherDark')
    for side in (-1, 1):
        a = side * 0.262
        p = onhead(a, 1.7535, 0.058)
        frame = basis(norm((math.sin(a) * 0.7, 0.24, 1)))
        stretch = (1.12, 0.86)
        revolve(m, p, frame[2], [(0.052, -0.022), (0.0545, 0.004), (0.0505, 0.012)], 22, 'leatherDark', stretch=stretch)
        revolve(m, p, frame[2], [(0.0465, 0.006), (0.0495, 0.012), (0.0495, 0.026), (0.0455, 0.03), (0.0385, 0.029), (0.037, 0.025)], 22, 'brass', stretch=stretch)
        plate(m, K.flatspot(p, frame), oval(0.0415, 0.0315, 2, 22), 0.002, 'visor', 0.023, dome=0.006, rings=2, sink=0.002)
        for x, w in ((-0.011, 0.0115), (0.0065, 0.0045)): plate(m, K.flatspot(p, frame), [(x - w / 2 - 0.007, -0.015), (x + w / 2 - 0.007, -0.015), (x + w / 2 + 0.007, 0.017), (x - w / 2 + 0.007, 0.017)], 0.0014, 'visorShine', 0.0292, rings=0, sink=0.003)
    tube(m, spline([onhead(-0.07, 1.752, 0.074), onhead(0, 1.757, 0.08), onhead(0.07, 1.752, 0.074)], 6), 0.0068, 'leatherDark', 7)
    side = 1.62
    plate(m, headspot(side, 1.765), oval(0.026, 0.026, 2, 18), 0.0035, 'mineGrayDark', 0.0535, rings=0)
    plate(m, headspot(side, 1.765), oval(0.019, 0.019, 2, 18), 0.0045, 'outfitGold', 0.0535, rings=0)
    plate(m, headspot(side, 1.765), [(-0.0025, -0.018), (0.0025, -0.018), (0.0025, 0.018), (-0.0025, 0.018)], 0.0058, 'mineGrayDark', 0.0535, rings=0)
    plate(m, headspot(side, 1.765), [(-0.018, -0.0025), (0.018, -0.0025), (0.018, 0.0025), (-0.018, 0.0025)], 0.0058, 'mineGrayDark', 0.0535, rings=0)
    if not Mold.ground: H.chin(m, 'strap', [[(1.45, 1.67), (1.38, 1.56), (1.1, 1.45), (0.6, 1.416)]], cup=True, wide=0.0135)
    return [m]


items = {'capuz_arcanista': dict(forma=hood, cor=('CastleRoofDark', 'DeepBlack'), escala=0.52, budget=1900, boneco=dict(hair=-1, hat=0, ears=False)), 'capacete_artilheiro': dict(forma=miner, cor=('BruteDark', 'CopperDark' if 'CopperDark' in palette else 'Rust'), escala=0.52, budget=1900, boneco=dict(hair=1, hat=0))}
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
