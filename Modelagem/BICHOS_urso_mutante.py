from BICHOS_fera import *

pelo, sujo, claro, pele, ferida, queimado = 'FloorTile', 'DeadWood', 'Bone', 'MangeSkin', 'MangeSore', 'AshBark'

f = Fera('urso_mutante')
f.root = 'corpo'
f.bone('corpo', (0, 1.32, -0.1))
f.bone('quadril', (0, 1.28, -0.6), 'corpo')
f.bone('peito', (0, 1.42, 0.35), 'corpo')
f.bone('pescoco', (0, 1.5, 0.92), 'peito')
f.bone('cabeca', (0, 1.5, 1.34), 'pescoco')
f.bone('mandibula', (0, 1.4, 1.42), 'cabeca')
f.bone('orelhaE', (-0.2, 1.7, 1.33), 'cabeca', True)
f.bone('fornalhaE', (-0.02, 1.98, 0.28), 'peito', True)
f.bone('hastes', (-0.3, 1.8, 0.3), 'peito')
f.bone('cauda1', (0, 1.42, -1.12), 'quadril')
f.bone('pernaFE', (-0.42, 1.3, 0.72), 'peito', True)
f.bone('canelaFE', (-0.5, 0.78, 0.55), 'pernaFE', True)
f.bone('pataFE', (-0.5, 0.24, 0.72), 'canelaFE', True)
f.bone('dedosFE', (-0.5, 0.1, 0.95), 'pataFE', True)
f.bone('pernaTE', (-0.34, 1.12, -0.72), 'quadril', True)
f.bone('canelaTE', (-0.42, 0.66, -0.46), 'pernaTE', True)
f.bone('pataTE', (-0.42, 0.2, -0.82), 'canelaTE', True)
for s, e in lados:
    f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * 0.5, 0, 0.8))
    f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.42, 0, -0.68))

m = Massa(0.024, 0.075)
m.on('pele', pele)
m.ball((0, 1.36, 0.42), (0.52, 0.56, 0.66), 'peito', 0.1)
m.ball((0, 1.72, 0.42), (0.34, 0.27, 0.46), 'peito', 0.2)
m.ball((0, 1.26, -0.2), (0.44, 0.45, 0.62), 'corpo', 0.2)
m.ball((0, 1.24, -0.72), (0.43, 0.43, 0.46), 'quadril', 0.16)
for i in range(8):
    z = 0.1 - i * 0.15
    m.ball((0, 1.76 - i * 0.022, z), (0.055, 0.085, 0.06), 'peito' if z > 0 else 'corpo' if z > -0.45 else 'quadril', 0.08)
for i in range(6):
    z = 0.42 - i * 0.16
    grow = [1.0, 1.02, 0.98, 0.92, 0.86, 0.78][i]
    path = [(0.51 * grow * math.sin(a), 1.36 + 0.46 * grow * math.cos(a), z - 0.12 * (1 - math.cos(a))) for a in np.linspace(0.5, 2.1, 6)]
    for a, b in zip(path, path[1:]): m.cone(a, b, 0.036, 0.036, 'peito' if z > 0.05 else 'corpo', 0.045, True)
m.cone((0.16, 1.58, -0.6), (0.33, 1.5, -0.74), 0.09, 0.1, 'quadril', 0.09, True)
m.chain([(0, 1.52, 0.72), (0, 1.5, 1.05), (0, 1.5, 1.36)], [0.44, 0.33, 0.24], 'pescoco', 0.2)
for s, e in lados:
    big = 1.22 if s > 0 else 1.0
    m.cone((s * 0.32, 1.5, 0.5), (s * 0.45, 1.18, 0.72), 0.27 * big, 0.23 * big, 'pernaF' + e, 0.14)
    m.cone((s * 0.45, 1.18, 0.71), (s * 0.5, 0.78, 0.56), 0.215 * big, 0.17 * big, 'pernaF' + e, 0.06)
    m.cone((s * 0.5, 0.78, 0.56), (s * 0.5, 0.26, 0.71), 0.165 * big, 0.125 * big, 'canelaF' + e, 0.05)
    m.ball((s * 0.52, 0.62, 0.57), (0.13 * big, 0.2, 0.15 * big), 'canelaF' + e, 0.08)
    m.ball((s * 0.5, 0.13, 0.78), (0.16 * big, 0.125, 0.19 * big), 'pataF' + e, 0.06)
    m.cone((s * 0.3, 1.2, -0.7), (s * 0.42, 0.66, -0.48), 0.29, 0.17, 'pernaT' + e, 0.12)
    m.cone((s * 0.42, 0.66, -0.48), (s * 0.42, 0.22, -0.8), 0.165, 0.11, 'canelaT' + e, 0.06)
    m.cone((s * 0.42, 0.13, -0.82), (s * 0.42, 0.09, -0.52), 0.12, 0.11, 'pataT' + e, 0.06)
    for k in range(5):
        u = k - 2
        w = 0.054 * big
        m.cone((s * 0.5 + u * 0.062 * big, 0.12, 0.88), (s * 0.5 + u * 0.075 * big, 0.065, 1.0 - abs(u) * 0.022), w, w * 0.95, 'dedosF' + e, 0.03)
        m.cone((s * 0.42 + u * 0.044, 0.08, -0.5), (s * 0.42 + u * 0.052, 0.05, -0.4 - abs(u) * 0.016), 0.044, 0.042, 'pataT' + e, 0.03)
    m.box((s * 0.46, -0.1, 0.1), (0.4, 0.1, 1.6), 'pataF' + e, 0.01, None, 0.0, cut=True)
m.ball((0.6, 1.36, 0.7), (0.13, 0.17, 0.17), 'pernaFD', 0.06)
m.ball((0.68, 1.12, 0.66), (0.09, 0.14, 0.13), 'pernaFD', 0.05)
m.ball((0.66, 0.6, 0.6), (0.08, 0.13, 0.11), 'canelaFD', 0.05)
m.cone((0, 1.42, -1.06), (0, 1.34, -1.24), 0.1, 0.05, 'cauda1', 0.06)

glow = Pile()
fogo = Pile()
bolhas = [((0.0, 2.02, 0.28), 0.21), ((0.2, 1.97, 0.42), 0.16), ((-0.2, 1.96, 0.38), 0.17), ((0.13, 1.99, 0.1), 0.15), ((-0.13, 1.99, 0.08), 0.16), ((0.0, 1.98, 0.52), 0.14), ((0.3, 1.88, 0.22), 0.12), ((-0.31, 1.86, 0.2), 0.12), ((0.02, 1.93, -0.09), 0.12)]
random = sorte.Random(5)
for i, (c, r) in enumerate(bolhas):
    c = vec(*c)
    side = 'fornalhaD' if c[0] >= 0 else 'fornalhaE'
    n = unit(vec(c[0] * 1.5, 1.0, (c[2] - 0.24) * 1.3))
    m.ball(c - n * r * 0.25, r, side, r * 0.5)
    m.ball(c + n * r * 0.72, (r * 0.62, r * 0.62, r * 0.62), side, r * 0.14, cut=True)
    m.stain('pele', ferida, inside(brush(c + n * r * 0.6, r * 0.82)))
    fogo.sphere(c + n * r * 0.28, (r * 0.62, r * 0.62, r * 0.34), brilho, side, facing(n), 5, 9)
tumor(m, glow, [((0.62, 1.4, 0.78), 0.12), ((0.7, 1.24, 0.72), 0.095), ((0.66, 1.3, 0.56), 0.085), ((0.72, 1.06, 0.66), 0.075)], 'pernaFD', seed=6)
tumor(m, glow, [((-0.36, 1.08, -0.3), 0.12), ((-0.3, 0.98, -0.42), 0.1), ((-0.42, 1.2, -0.42), 0.085)], 'corpo', seed=8)
bones = tuple(n for n in f.bones if n[:4] in ('corp', 'quad', 'peit', 'pesc', 'pern', 'cane', 'pata', 'caud')) + ('dedosFE',)
m.cover('pele', 'pelo', pelo, bones, 0.03)
m.shapes = [s for s in m.shapes if not (s.layer == 'pelo' and s.kind == 'ball' and np.ptp(s.data['s']) < 1e-6)]
m.on('pelo')
random = sorte.Random(11)
for i in range(46):
    a = random.uniform(-2.0, 2.0)
    z = random.uniform(-0.95, 0.85)
    if abs(a) < 0.55 and -0.15 < z < 0.65: continue
    d = vec(math.sin(a), math.cos(a), 0)
    q, n = onto(m, (0, 1.34, z), d, -0.03, 1.2, 'pelo')
    way = unit(n * 0.42 + vec(0, -0.55, -1.0))
    r = random.uniform(0.085, 0.13)
    m.cone(q, q + way * r * random.uniform(2.0, 2.7), r, 0.012, 'peito' if z > 0.12 else 'corpo' if z > -0.42 else 'quadril', 0.09)
for (x, y, z), (dx, dy, dz), r, bone in [((0, 1.2, 1.0), (0, -0.28, -0.05), 0.17, 'pescoco'), ((0.16, 1.24, 0.92), (0.03, -0.25, -0.08), 0.14, 'pescoco'), ((-0.18, 1.22, 0.92), (-0.03, -0.26, -0.08), 0.15, 'pescoco'), ((0, 0.88, 0.5), (0, -0.2, -0.15), 0.18, 'peito'), ((0.05, 0.86, -0.1), (0, -0.16, -0.18), 0.17, 'corpo'),
    ((-0.62, 0.8, 0.48), (-0.05, -0.16, -0.16), 0.1, 'canelaFE'), ((-0.6, 0.5, 0.56), (-0.04, -0.14, -0.13), 0.09, 'canelaFE'), ((-0.52, 0.72, -0.6), (-0.03, -0.18, -0.16), 0.11, 'pernaTE'), ((0.52, 0.72, -0.6), (0.03, -0.18, -0.16), 0.11, 'pernaTD'), ((-0.36, 1.5, 0.98), (-0.14, -0.04, -0.2), 0.14, 'pescoco'), ((0.34, 1.52, 1.0), (0.13, -0.03, -0.2), 0.13, 'pescoco')]:
    m.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.014, bone, 0.08)
calvas = [((0.0, 2.02, 0.24), (0.42, 0.26, 0.47)), ((0.68, 1.0, 0.66), (0.33, 0.62, 0.36)), ((0.6, 0.3, 0.8), (0.4, 0.45, 0.45)), ((0.5, 1.3, 0.02), (0.22, 0.27, 0.36)), ((-0.46, 1.08, -0.34), (0.2, 0.24, 0.26)), ((-0.46, 1.3, -0.72), (0.14, 0.2, 0.2)), ((-0.5, 1.62, 0.6), (0.14, 0.15, 0.2)), ((0.42, 0.5, -0.66), (0.17, 0.2, 0.17)), ((-0.56, 0.4, 0.7), (0.11, 0.14, 0.14))]
for c, r in calvas: m.ball(c, r, 'corpo', 0.014, None, cut=True)
m.stain('pele', ferida, any_of(*[ragged(inside(brush(vec(*c) + (0, -0.25 * r[1], 0.1 * r[2]), vec(*r) * 0.42)), i, 0.2, 0.05) for i, (c, r) in enumerate(calvas[1:7])]))
m.stain('pelo', queimado, any_of(*[ragged(inside(brush(c, vec(*r) + 0.055)), i, 0.16, 0.05) for i, (c, r) in enumerate(calvas) if i in (0, 3, 4)]))
m.stain('pelo', sujo, ragged(any_of(lambda p: 0.62 - p[:, 1], inside(brush((0, 0.78, 0.1), (0.5, 0.2, 1.0)))), 6, 0.3, 0.1))
m.stain('pelo', claro, ragged(inside(stroke((0, 1.92, 0.9), (0, 1.82, 1.3), 0.16, 0.12), stroke((0, 1.78, -0.4), (0, 1.6, -1.0), 0.13, 0.12)), 7, 0.2, 0.05))
m.stain('pele', 'MangeSkinPale', ragged(any_of(*[inside(brush(vec(*c) + (0.0, 0.35 * r[1], -0.3 * r[2]), vec(*r) * 0.4)) for c, r in calvas[1:6]]), 21, 0.2, 0.04))
skin = m.mesh(4600, fine=8)

b = 'cabeca'
P = Place((0, 1.5, 1.34), euler(9), 1.0)
k = Massa(0.0155, 0.045)
k.on('pele', pele)
P.ball(k, (0, 0.05, 0.05), (0.25, 0.225, 0.25), b, 0.08)
P.cone(k, (0, 0.0, 0.22), (0, -0.04, 0.5), 0.145, 0.108, b, 0.09)
P.cone(k, (0, 0.09, 0.22), (0, 0.03, 0.5), 0.055, 0.055, b, 0.06)
P.cone(k, (0.06, 0.175, 0.24), (0.18, 0.125, 0.2), 0.055, 0.055, b, 0.05, both=True)
P.ball(k, (0.17, -0.05, 0.12), (0.12, 0.12, 0.15), b, 0.07, both=True)
P.ball(k, (0.06, -0.055, 0.46), (0.07, 0.07, 0.1), b, 0.05, both=True)
P.ball(k, (0.13, 0.085, 0.262), (0.06, 0.05, 0.06), b, 0.025, euler(0, 24, -14), True, True)
P.box(k, (0, -0.175, 0.36), (0.2, 0.075, 0.27), b, 0.02, euler(4), 0.02, cut=True)
P.ball(k, (0, -0.1, 0.38), (0.08, 0.06, 0.15), b, 0.02, cut=True)
k.stain('pele', ferida, inside(P.brush((0.13, 0.085, 0.25), (0.09, 0.08, 0.09)), P.brush((-0.13, 0.085, 0.25), (0.09, 0.08, 0.09))))
k.stain('pele', 'CharMouth', inside(P.brush((0, -0.1, 0.36), (0.11, 0.07, 0.2))))
k.stain('pele', queimado, ragged(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.4 + 0.5 * ((p - P.o) @ P.r)[:, 1], 6, 0.1, 0.02))
k.stain('pele', ferida, ragged(inside(P.brush((0.05, -0.09, 0.44), (0.09, 0.03, 0.12))), 4, 0.06, 0.012))
k.on('carne', 'MangeDeep')
P.ball(k, (-0.045, 0.05, 0.05), (0.236, 0.212, 0.236), b, 0.05)
P.cone(k, (-0.052, 0.0, 0.23), (-0.036, -0.03, 0.47), 0.122, 0.088, b, 0.05)
P.ball(k, (-0.128, 0.075, 0.24), (0.06, 0.055, 0.07), b, 0.012, None, cut=True)
P.box(k, (0, -0.165, 0.36), (0.2, 0.075, 0.27), b, 0.01, euler(4), 0.02, cut=True)
k.stain('carne', ferida, ragged(inside(P.brush((-0.19, -0.02, 0.12), (0.08, 0.1, 0.13)), P.brush((-0.1, 0.0, 0.36), (0.07, 0.05, 0.1))), 3, 0.08, 0.02))
k.on('osso', 'Bone')
P.cone(k, (-0.04, 0.17, 0.25), (-0.17, 0.142, 0.215), 0.042, 0.046, b, 0.03)
P.cone(k, (-0.17, 0.142, 0.215), (-0.24, 0.06, 0.15), 0.046, 0.034, b, 0.03)
P.ball(k, (-0.12, 0.215, 0.06), (0.11, 0.05, 0.12), b, 0.03, euler(-14, 0, 26))
P.cone(k, (-0.13, 0.0, 0.31), (-0.222, -0.005, 0.18), 0.044, 0.042, b, 0.025)
P.cone(k, (-0.222, -0.005, 0.18), (-0.252, 0.035, 0.03), 0.04, 0.032, b, 0.025)
P.cone(k, (-0.045, 0.115, 0.25), (-0.035, 0.05, 0.46), 0.042, 0.036, b, 0.03)
P.cone(k, (-0.16, -0.075, 0.22), (-0.085, -0.075, 0.47), 0.036, 0.042, b, 0.03)
P.ball(k, (-0.128, 0.075, 0.25), (0.056, 0.05, 0.075), b, 0.012, None, cut=True)
P.box(k, (0, -0.172, 0.36), (0.2, 0.075, 0.27), b, 0.01, euler(4), 0.02, cut=True)
k.on('pele')
for c, r_ in (((-0.17, 0.09, 0.24), 0.135), ((-0.24, 0.0, 0.14), 0.12), ((-0.13, -0.03, 0.36), 0.095), ((-0.2, 0.17, 0.12), 0.1)): P.ball(k, c, r_, b, 0.02, cut=True)
k.cover('pele', 'pelo', pelo, (b,), 0.024)
k.on('pelo')
P.cone(k, (0.2, 0.0, 0.03), (0.38, -0.08, -0.2), 0.17, 0.018, b, 0.08)
P.cone(k, (-0.2, -0.06, -0.02), (-0.36, -0.12, -0.22), 0.16, 0.018, b, 0.08)
P.cone(k, (0.14, -0.11, 0.05), (0.2, -0.3, -0.06), 0.13, 0.016, b, 0.08)
P.cone(k, (0, 0.24, 0.0), (0.02, 0.3, -0.26), 0.14, 0.018, b, 0.08)
for c, r_ in (((-0.17, 0.09, 0.25), 0.15), ((-0.25, 0.0, 0.15), 0.13), ((-0.13, -0.03, 0.37), 0.11), ((-0.2, 0.19, 0.12), 0.11), ((-0.27, -0.1, 0.04), 0.075), ((-0.11, 0.25, 0.02), 0.06), ((-0.26, 0.12, 0.03), 0.08)): P.ball(k, c, r_, b, 0.008, cut=True)
P.ball(k, (0.133, 0.085, 0.27), (0.075, 0.064, 0.09), b, 0.01, euler(0, 24, -14), cut=True)
P.ball(k, (0, -0.03, 0.56), (0.17, 0.15, 0.16), b, 0.015, cut=True)
P.box(k, (0, -0.165, 0.37), (0.22, 0.075, 0.28), b, 0.01, euler(4), 0.02, cut=True)
P.ball(k, (0.21, -0.06, 0.24), (0.07, 0.07, 0.09), b, 0.01, cut=True)
k.stain('pelo', queimado, ragged(inside(P.brush((-0.2, 0.09, 0.2), (0.17, 0.2, 0.25))), 5, 0.1, 0.02))
k.stain('pelo', claro, ragged(inside(P.stroke((0.02, 0.27, 0.0), (0.03, 0.14, 0.36), 0.1, 0.05)), 5, 0.1, 0.02))
skin.join(k.mesh(1500, fine=7))
j = Massa(0.015, 0.05)
j.on('pele', sujo)
P.cone(j, (0.12, -0.12, 0.08), (0.045, -0.165, 0.44), 0.075, 0.05, 'mandibula', 0.05, both=True)
P.ball(j, (0, -0.165, 0.45), (0.08, 0.05, 0.065), 'mandibula', 0.05)
P.ball(j, (0, -0.15, 0.24), (0.12, 0.05, 0.2), 'mandibula', 0.05)
P.ball(j, (0, -0.095, 0.3), (0.075, 0.055, 0.2), 'mandibula', 0.02, euler(6), cut=True)
P.cone(j, (0.03, -0.17, 0.2), (0.04, -0.32, 0.12), 0.09, 0.012, 'mandibula', 0.05)
j.stain('pele', 'CharMouth', inside(P.brush((0, -0.09, 0.3), (0.082, 0.06, 0.215))))
j.stain('pele', pele, ragged(both_of(lambda p: ((p - P.o) @ P.r)[:, 1] + 0.165, lambda p: ((p - P.o) @ P.r)[:, 2] - 0.18), 5, 0.1, 0.03))
skin.join(j.mesh(420, fine=8))
local = Pile()
local.sphere((0, -0.115, 0.29), (0.055, 0.02, 0.17), 'CharTongue', 'mandibula', euler(6), 5, 8)
local.sphere((0, 0.035, 0.555), (0.07, 0.052, 0.045), 'EyeBlack', b, euler(-14), 6, 10)
for side in (-1, 1):
    local.spike((side * 0.066, -0.085, 0.5), (side * 0.072, -0.22, 0.52), 0.026, 'CharTeeth', b, 6, (0, 0, 0.008), steps=2)
    local.spike((side * 0.052, -0.14, 0.455), (side * 0.058, -0.03, 0.475), 0.023, 'CharTeeth', 'mandibula', 6, steps=2)
    for q in range(2): local.spike((side * (0.016 + 0.024 * q), -0.09, 0.535), (side * (0.016 + 0.024 * q), -0.135, 0.54), 0.014, 'CharTeeth', b, 4, steps=1)
    for q in range(4): local.spike((side * (0.082 + q * 0.007), -0.095, 0.44 - q * 0.052), (side * (0.083 + q * 0.007), -0.148, 0.44 - q * 0.052), 0.021, 'CharTeeth', b, 5, steps=1)
    if side < 0:
        for q in range(4): local.spike((-0.128 - q * 0.012, -0.095 + q * 0.004, 0.29 - q * 0.04), (-0.134 - q * 0.013, -0.158 + q * 0.004, 0.29 - q * 0.04), 0.024, 'CharTeeth', b, 5, steps=1)
    for q in range(3): local.spike((side * (0.062 + q * 0.008), -0.118, 0.39 - q * 0.052), (side * (0.064 + q * 0.008), -0.072, 0.39 - q * 0.052), 0.019, 'CharTeeth', 'mandibula', 5, steps=1)
    eye = euler(0, side * 26, side * -14)
    c = vec(side * 0.128, 0.08, 0.238)
    e = 'E' if side < 0 else 'D'
    if side > 0:
        local.sphere(c, 0.047, 'EyeBlack', b, eye, 6, 10)
        P.put(glow, Pile().sphere(c + eye @ vec(0, 0.003, 0.0385), (0.0235, 0.0235, 0.0145), brilho, b, eye, 4, 9))
        local.lid(c, 0.049, queimado, b, 0.42, side * -20, 26, side * 26, False, 1.14, 0.1, 3, 9)
    else: P.put(glow, Pile().sphere(c + (0, -0.004, -0.008), 0.031, brilho, b, eye, 5, 9))
    base, tip = vec(side * 0.17, 0.2, 0.0), vec(side * 0.25, 0.36, -0.03)
    local.tube([base, mix(base, tip, 0.4), mix(base, tip, 0.8), tip], [0.075, 0.095, 0.075, 0.02] if side > 0 else [0.07, 0.085, 0.06, 0.03], pelo if side > 0 else pele, 'orelha' + e, 9, 70, 0.42, (0, 0, 1))
    local.tube([mix(base, tip, 0.25) + (0, 0, 0.026), mix(base, tip, 0.55) + (0, 0, 0.03), mix(base, tip, 0.88) + (0, 0, 0.018)], [0.045, 0.058, 0.02], ferida, 'orelha' + e, 7, 60, 0.3, (0, 0, 1))
    if side > 0: tagged(local, mix(base, tip, 0.5) + (0.02, 0, 0.055), euler(0, 12, -14), 'orelhaD', '01', size=1.9)
P.put(skin, local)
for s, e in lados:
    for k_ in range(5):
        u = k_ - 2
        long = 0.23 if s > 0 else 0.13
        x = s * 0.5 + u * (0.0915 if s > 0 else 0.075)
        tip = vec(x, 0.075, 1.035 - abs(u) * 0.022)
        skin.spike(tip, tip + (u * 0.012, -0.055, long), 0.036 if s > 0 else 0.03, 'Soot' if s < 0 else 'Bone', 'dedosF' + e, 6, (0, 0.022, 0), steps=3, flat=1.25)
        tip = vec(s * 0.42 + u * 0.052, 0.055, -0.372 - abs(u) * 0.016)
        skin.spike(tip, tip + (0, -0.035, 0.08), 0.022, 'Soot', 'pataT' + e, 5, (0, 0.01, 0), steps=2)
barras = Pile()
for (x, y, z), (dx, dy, dz), long, r, tone in [((-0.34, 1.72, 0.44), (-0.45, 1.0, -0.35), 0.72, 0.026, 'Rust'), ((-0.42, 1.58, 0.24), (-0.9, 0.75, -0.5), 0.5, 0.026, 'Rust'), ((-0.24, 1.78, 0.66), (-0.3, 1.0, 0.25), 0.42, 0.024, 'LeadGray')]:
    way = unit(vec(dx, dy, dz))
    q = vec(x, y, z)
    kink = q + way * long * 0.6
    end = kink + unit(way + (0.15, -0.3, -0.35)) * long * 0.45
    skin.tube([q - way * 0.1, kink, end], [r, r, r], tone, 'hastes', 6, 40)
    for t in np.linspace(0.12, 0.92, 7): skin.tube([mix(q, kink, t) - way * 0.008, mix(q, kink, t) + way * 0.008], [r * 1.3, r * 1.3], tone, 'hastes', 6, 40)
    skin.sphere(q + way * 0.0, (0.07, 0.03, 0.07), 'Blood', 'hastes', facing(way) @ euler(90), 4, 8)
faixa = []
lamp = Pile()
c = vec(0, 1.5, 1.25)
frame = euler(8)
for i in range(29):
    a = math.tau * i / 28
    q, n = onto(m, c, frame @ vec(math.sin(a), math.cos(a), 0), 0.02, 0.9)
    faixa.append([q - (0, 0, 0.055), q + (0, 0, 0.055)])
skin.sheet(faixa, 'Rubber', 'pescoco', 0.035, 60)
q, n = onto(m, c, frame @ vec(0.55, -0.83, 0), 0.055, 0.9)
fr = facing(n, (0, 0, 1))
skin.block(q, (0.15, 0.2, 0.1), 'HazmatSuit', 'pescoco', 0.018, fr)
skin.block(q + n * 0.05, (0.1, 0.13, 0.02), 'LeadGray', 'pescoco', 0.006, fr)
skin.tube([q + fr @ vec(0.045, 0.1, 0.0), q + fr @ vec(0.06, 0.26, 0.03)], [0.009, 0.006], 'Black', 'pescoco', 5)
lamp.sphere(q + n * 0.062 + fr @ vec(-0.025, 0.035, 0), 0.02, 'LightBladeRed', 'pescoco', None, 5, 8)
f.part('Brilho', glow)
f.part('BrilhoFornalha', fogo)
f.part('BrilhoColar', lamp)
f.part('Corpo', skin)
guarda(f)
print('triangulos', len(skin.faces), len(glow.faces), len(fogo.faces))
if __name__ == '__main__':
    turnaround(f)
    turnaround(f, mood='zona', angles=(28, -40), size=700)
