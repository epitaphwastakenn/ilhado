from BICHOS_fera import *

pelo, dorso, perna, pele, ferida, osso = 'RootDark', 'Soot', 'DeadWood', 'MangeSkin', 'MangeSore', 'Bone'

f = Fera('alce_mutante')
f.root = 'corpo'
f.bone('corpo', (0, 1.36, 0))
f.bone('quadril', (0, 1.38, -0.34), 'corpo')
f.bone('peito', (0, 1.42, 0.24), 'corpo')
f.bone('pescoco', (0, 1.5, 0.58), 'peito')
f.bone('cabeca', (0, 1.74, 0.98), 'pescoco')
f.bone('mandibula', (0, 1.63, 1.03), 'cabeca')
f.bone('barbela', (0, 1.52, 1.06), 'cabeca')
f.bone('orelhaE', (-0.1, 1.83, 0.92), 'cabeca', True)
f.bone('galhadaE', (-0.08, 1.86, 0.98), 'cabeca', True)
f.bone('fita', (0.53, 1.95, 1.02), 'galhadaD')
f.bone('cauda1', (0, 1.42, -0.78), 'quadril')
f.bone('perninha', (0.2, 1.2, 0.5), 'peito')
f.bone('perninha2', (0.27, 1.02, 0.53), 'perninha')
f.bone('pernaFE', (-0.18, 1.2, 0.5), 'peito', True)
f.bone('canelaFE', (-0.19, 0.93, 0.36), 'pernaFE', True)
f.bone('pataFE', (-0.18, 0.52, 0.44), 'canelaFE', True)
f.bone('pernaTE', (-0.16, 1.26, -0.52), 'quadril', True)
f.bone('canelaTE', (-0.2, 0.96, -0.38), 'pernaTE', True)
f.bone('pataTE', (-0.18, 0.6, -0.72), 'canelaTE', True)
for s, e in lados:
    f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * 0.18, 0, 0.46))
    f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.18, 0, -0.64))

m = Massa(0.015, 0.05)
m.on('pele', pele)
m.ball((0, 1.36, 0.3), (0.255, 0.35, 0.36), 'peito', 0.08)
m.ball((0, 1.58, 0.26), (0.12, 0.17, 0.3), 'peito', 0.12)
m.ball((0, 1.36, -0.1), (0.19, 0.22, 0.38), 'corpo', 0.12)
m.ball((0, 1.38, -0.5), (0.2, 0.22, 0.28), 'quadril', 0.1)
for i in range(11):
    z = 0.36 - i * 0.1
    y = 1.745 - 0.055 * i + 0.0033 * i * i
    m.ball((0, y - 0.045, z), (0.03, 0.055, 0.036), 'peito' if z > 0.06 else 'corpo' if z > -0.3 else 'quadril', 0.05)
for i in range(7):
    z = 0.3 - i * 0.1
    grow = [1.0, 1.03, 1.0, 0.95, 0.9, 0.84, 0.76][i]
    path = [(0.243 * grow * math.sin(a), 1.4 + 0.29 * grow * math.cos(a), z - 0.09 * (1 - math.cos(a))) for a in np.linspace(0.45, 2.2, 6)]
    for a, b in zip(path, path[1:]): m.cone(a, b, 0.022, 0.022, 'peito' if z > 0 else 'corpo', 0.03, True)
m.cone((0.08, 1.54, -0.42), (0.17, 1.5, -0.5), 0.045, 0.055, 'quadril', 0.05, True)
m.chain([(0, 1.44, 0.46), (0, 1.56, 0.72), (0, 1.72, 0.98)], [0.215, 0.165, 0.125], 'pescoco', 0.12)
for s, e in lados:
    m.cone((s * 0.13, 1.46, 0.38), (s * 0.18, 1.14, 0.5), 0.12, 0.115, 'pernaF' + e, 0.08)
    m.cone((s * 0.18, 1.14, 0.49), (s * 0.19, 0.93, 0.37), 0.105, 0.078, 'pernaF' + e, 0.04)
    m.cone((s * 0.19, 0.93, 0.37), (s * 0.18, 0.52, 0.44), 0.074, 0.046, 'canelaF' + e, 0.035)
    m.ball((s * 0.18, 0.52, 0.452), (0.055, 0.07, 0.056), 'pataF' + e, 0.025)
    m.cone((s * 0.18, 0.5, 0.44), (s * 0.18, 0.14, 0.42), 0.043, 0.037, 'pataF' + e, 0.02)
    m.ball((s * 0.18, 0.15, 0.415), (0.046, 0.045, 0.05), 'pataF' + e, 0.02)
    m.cone((s * 0.15, 1.32, -0.48), (s * 0.2, 0.96, -0.39), 0.17, 0.085, 'pernaT' + e, 0.08)
    m.cone((s * 0.2, 0.96, -0.39), (s * 0.18, 0.62, -0.7), 0.085, 0.048, 'canelaT' + e, 0.035)
    m.ball((s * 0.18, 0.61, -0.72), (0.048, 0.07, 0.058), 'pataT' + e, 0.025)
    m.cone((s * 0.18, 0.58, -0.71), (s * 0.18, 0.14, -0.68), 0.046, 0.038, 'pataT' + e, 0.02)
    m.ball((s * 0.18, 0.15, -0.685), (0.046, 0.045, 0.05), 'pataT' + e, 0.02)
    for leg, z in (('pataF', 0.44), ('pataT', -0.66)): m.cone((s * 0.18, 0.13, z - 0.015), (s * 0.18, 0.085, z + 0.015), 0.04, 0.043, leg + e, 0.02)
m.cone((0, 1.46, -0.74), (0, 1.34, -0.84), 0.05, 0.02, 'cauda1', 0.05)
m.cone((0.18, 1.24, 0.5), (0.27, 1.02, 0.53), 0.06, 0.042, 'perninha', 0.04)
m.cone((0.27, 1.02, 0.53), (0.25, 0.85, 0.47), 0.04, 0.032, 'perninha2', 0.015)
glow = Pile()
tumor(m, glow, [((0.13, 1.72, 0.3), 0.105), ((0.03, 1.78, 0.22), 0.085), ((0.19, 1.62, 0.2), 0.08), ((0.09, 1.76, 0.42), 0.07), ((0.16, 1.7, 0.1), 0.06), ((0.22, 1.56, 0.33), 0.06)], 'peito', seed=5)
tumor(m, glow, [((-0.17, 1.62, 0.7), 0.07), ((-0.18, 1.52, 0.62), 0.055), ((-0.13, 1.7, 0.62), 0.05)], 'pescoco', seed=12)
tumor(m, glow, [((-0.17, 1.18, -0.08), 0.075), ((-0.1, 1.13, -0.16), 0.06), ((-0.19, 1.24, -0.18), 0.05)], 'corpo', seed=3)
bones = tuple(n for n in f.bones if n[:4] in ('corp', 'quad', 'peit', 'pesc', 'pern', 'cane') and not n.startswith('perninha')) + ('cauda1',)
before = len(m.shapes)
m.cover('pele', 'pelo', pelo, bones, 0.017)
keep = []
for s in m.shapes:
    small = s.layer == 'pelo' and s.kind == 'ball' and np.ptp(s.data['s']) < 1e-6
    if not small: keep.append(s)
m.shapes = keep
m.on('pelo')
for (x, y, z), (dx, dy, dz), r, bone in [
    ((-0.05, 1.74, 0.46), (-0.02, 0.12, -0.2), 0.09, 'pescoco'), ((-0.03, 1.77, 0.62), (0.0, 0.12, -0.18), 0.075, 'pescoco'), ((-0.1, 1.7, 0.28), (-0.07, 0.08, -0.22), 0.09, 'peito'), ((-0.05, 1.72, 0.1), (-0.02, 0.09, -0.22), 0.08, 'peito'), ((0.0, 1.62, -0.06), (0.0, 0.08, -0.2), 0.07, 'corpo'),
    ((0, 1.4, 0.72), (0, -0.24, -0.04), 0.12, 'pescoco'), ((0.06, 1.3, 0.62), (0.02, -0.2, -0.06), 0.1, 'peito'), ((-0.07, 1.26, 0.6), (-0.02, -0.2, -0.08), 0.1, 'peito'), ((0, 1.08, 0.34), (0, -0.16, -0.12), 0.1, 'peito'), ((0.02, 1.16, 0.02), (0.02, -0.13, -0.12), 0.08, 'corpo'),
    ((-0.22, 1.36, 0.42), (-0.06, -0.1, -0.2), 0.08, 'peito'), ((-0.21, 1.06, -0.44), (-0.03, -0.16, -0.12), 0.08, 'pernaTE'), ((0.21, 1.06, -0.44), (0.03, -0.16, -0.12), 0.08, 'pernaTD'), ((-0.19, 0.98, 0.32), (-0.02, -0.13, -0.09), 0.055, 'pernaFE'), ((0.19, 0.98, 0.32), (0.02, -0.13, -0.09), 0.055, 'pernaFD'),
]: m.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.01, bone, 0.055)
calvas = [((0.25, 1.4, 0.0), (0.14, 0.2, 0.27)), ((0.15, 1.72, 0.27), (0.17, 0.16, 0.24)), ((-0.2, 1.6, 0.66), (0.11, 0.17, 0.17)), ((-0.2, 1.18, -0.1), (0.13, 0.15, 0.2)), ((0.2, 1.28, -0.62), (0.1, 0.15, 0.13)), ((0.21, 1.2, 0.5), (0.1, 0.12, 0.11)), ((-0.24, 1.44, 0.18), (0.08, 0.1, 0.12)), ((-0.2, 0.8, 0.4), (0.09, 0.13, 0.09)), ((0, 1.42, -0.86), (0.09, 0.09, 0.09)), ((0.18, 0.72, -0.62), (0.09, 0.11, 0.09))]
for c, r in calvas: m.ball(c, r, 'corpo', 0.008, None, cut=True)
m.stain('pele', ferida, any_of(*[ragged(inside(brush(vec(*c) + (0, -0.25 * r[1], 0.1 * r[2]), vec(*r) * 0.45)), i, 0.12, 0.03) for i, (c, r) in enumerate(calvas[:7])]))
m.stain('pele', perna, lambda p: 0.75 - p[:, 1])
m.stain('pelo', dorso, both_of(ragged(lambda p: p[:, 1] - 1.6 - np.clip(p[:, 2] - 0.4, 0, 1) * 0.3 + np.clip(-p[:, 2], 0, 1) * 0.12, 5, 0.18, 0.06), lambda p: 0.95 + p[:, 2]))
m.stain('pelo', perna, ragged(lambda p: 0.9 - p[:, 1], 6, 0.16, 0.05))
m.stain('pele', 'MangeSkinPale', both_of(ragged(any_of(*[inside(brush(vec(*c) + (0.0, 0.35 * r[1], -0.3 * r[2]), vec(*r) * 0.4)) for c, r in calvas[:5]]), 21, 0.14, 0.03), lambda p: p[:, 1] - 0.8))
skin = m.mesh(3300, fine=8)

P = Place((0, 1.76, 1.0), euler(30, 0, 0), 1.0)
k = Massa(0.011, 0.03)
b = 'cabeca'
k.on('pele', pele)
P.ball(k, (0, 0.01, 0.0), (0.112, 0.118, 0.17), b, 0.05)
P.cone(k, (0, 0.02, 0.1), (0, 0.0, 0.47), 0.09, 0.076, b, 0.06)
P.ball(k, (0, -0.005, 0.53), (0.084, 0.088, 0.1), b, 0.05)
P.ball(k, (0, -0.06, 0.575), (0.066, 0.05, 0.062), b, 0.04)
P.cone(k, (0.05, 0.095, 0.12), (0.108, 0.058, 0.07), 0.03, 0.032, b, 0.03, both=True)
P.ball(k, (0.075, -0.045, 0.08), (0.05, 0.07, 0.11), b, 0.04, both=True)
P.ball(k, (0.098, 0.03, 0.115), (0.03, 0.03, 0.038), b, 0.015, euler(0, 40, -16), True, True)
P.ball(k, (0.062, 0.01, 0.605), (0.022, 0.028, 0.034), b, 0.014, euler(0, 30, 0), True, True)
P.box(k, (0, -0.135, 0.36), (0.12, 0.055, 0.2), b, 0.015, None, 0.02, cut=True)
k.stain('pele', ferida, inside(P.brush((0.098, 0.028, 0.11), (0.045, 0.045, 0.055)), P.brush((-0.098, 0.028, 0.11), (0.045, 0.045, 0.055))))
k.stain('pele', dorso, ragged(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.475 - 0.35 * ((p - P.o) @ P.r)[:, 1], 9, 0.07, 0.015))
k.stain('pele', ferida, ragged(inside(P.brush((0.03, -0.09, 0.6), (0.06, 0.04, 0.05))), 3, 0.05, 0.01))
k.stain('pele', 'Black', inside(P.brush((0.064, 0.01, 0.605), (0.02, 0.025, 0.03)), P.brush((-0.064, 0.01, 0.605), (0.02, 0.025, 0.03))))
k.cover('pele', 'pelo', pelo, (b,), 0.012)
k.on('pelo')
P.cone(k, (0, 0.12, 0.0), (0, 0.15, -0.2), 0.09, 0.012, b, 0.05)
P.cone(k, (0.09, -0.05, -0.02), (0.15, -0.12, -0.16), 0.075, 0.01, b, 0.05, both=True)
P.ball(k, (0.1, 0.03, 0.115), (0.04, 0.036, 0.05), b, 0.006, euler(0, 40, -16), True, True)
P.ball(k, (0, -0.02, 0.6), (0.12, 0.13, 0.12), b, 0.012, cut=True)
P.ball(k, (0.075, 0.08, 0.27), (0.055, 0.05, 0.11), b, 0.008, cut=True)
P.box(k, (0, -0.13, 0.36), (0.13, 0.06, 0.22), b, 0.008, None, 0.02, cut=True)
k.stain('pelo', dorso, ragged(inside(P.stroke((0, 0.13, -0.1), (0, 0.11, 0.36), 0.08, 0.035)), 3, 0.08, 0.02))
k.stain('pelo', perna, ragged(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.36, 4, 0.08, 0.02))
skin.join(k.mesh(850, fine=7))
j = Massa(0.0105, 0.04)
j.on('pele', perna)
P.cone(j, (0.055, -0.1, 0.02), (0.03, -0.128, 0.42), 0.046, 0.032, 'mandibula', 0.03, both=True)
P.ball(j, (0, -0.125, 0.44), (0.05, 0.03, 0.05), 'mandibula', 0.03)
P.ball(j, (0, -0.105, 0.24), (0.055, 0.03, 0.17), 'mandibula', 0.03)
P.ball(j, (0, -0.075, 0.3), (0.036, 0.03, 0.16), 'mandibula', 0.012, None, cut=True)
P.cone(j, (0, -0.16, 0.08), (0, -0.42, 0.12), 0.06, 0.012, 'barbela', 0.05)
P.cone(j, (0, -0.24, 0.1), (0.015, -0.47, 0.18), 0.045, 0.008, 'barbela', 0.03)
j.stain('pele', 'CharMouth', inside(P.brush((0, -0.07, 0.3), (0.04, 0.034, 0.17))))
j.stain('pele', pelo, ragged(lambda p: P.p(0, -0.16, 0)[1] - 0.02 - p[:, 1] - 0.55 * np.clip(1.18 - p[:, 2], -1, 0), 4, 0.07, 0.02))
skin.join(j.mesh(280, fine=8))
local = Pile()
for side in (-1, 1):
    e = 'E' if side < 0 else 'D'
    eye = euler(0, side * 48, side * -14)
    c = vec(side * 0.088, 0.03, 0.1)
    local.sphere(c, 0.034, 'EyeBlack', b, eye, 6, 10)
    P.put(glow, Pile().sphere(c + eye @ vec(0, 0.002, 0.0275), (0.0175, 0.017, 0.0115), brilho, b, eye, 4, 9))
    local.lid(c, 0.035, dorso, b, 0.38, side * -22, 24, side * 48, False, 1.14, 0.1, 3, 9)
    for q in range(3): local.block((side * 0.028 * (q - 0.2) if q else 0.0, -0.1, 0.478 - q * 0.008), (0.022, 0.034, 0.012), 'CharTeeth', 'mandibula', 0.003, euler(20, side * q * 14, 0))
    base, tip = vec(side * 0.092, 0.07, -0.07), vec(side * 0.3, 0.12, -0.17)
    if side > 0: tip = mix(base, tip, 0.62)
    local.tube([base, mix(base, tip, 0.35) + (0, 0.02, 0), mix(base, tip, 0.75) + (0, 0.018, 0), tip], [0.034, 0.062, 0.05, 0.006 if side < 0 else 0.026], pelo, 'orelha' + e, 7, 60, 0.4, (0, 0, 1))
    local.tube([mix(base, tip, 0.2) + (0, 0.012, 0.02), mix(base, tip, 0.5) + (0, 0.02, 0.024), mix(base, tip, 0.88) + (0, 0.008, 0.012)], [0.024, 0.036, 0.008], ferida, 'orelha' + e, 6, 60, 0.3, (0, 0, 1))
    if side < 0: tagged(local, mix(base, tip, 0.55) + (0, 0.0, 0.048), euler(-14, -12, 8), 'orelhaE', '07', size=1.35)
P.put(skin, local)

velas = Pile()
g = Massa(0.0125, 0.05)
g.on('osso', osso)
E_, D_ = 'galhadaE', 'galhadaD'
g.chain([(-0.07, 1.86, 0.97), (-0.2, 1.96, 0.94), (-0.36, 2.02, 0.9)], [0.05, 0.044, 0.05], E_, 0.02)
palma = facing((0.35, 0.25, 1.0), (-0.35, 1, 0))
Q = lambda x, y, z=0.0: vec(-0.42, 2.03, 0.9) + palma @ vec(-x, y, z)
g.chain([(-0.36, 2.02, 0.9), Q(0.02, 0.06), Q(0.1, 0.2), Q(0.14, 0.38), Q(0.12, 0.52)], [0.05, 0.05, 0.046, 0.036, 0.024], E_, 0.03)
for x, y, sx, sy, spin in ((0.05, 0.08, 0.13, 0.085, 20), (0.13, 0.2, 0.135, 0.12, 48), (0.17, 0.36, 0.115, 0.14, 74), (0.14, 0.5, 0.07, 0.1, 88)): g.ball(Q(x, y), (sx, sy, 0.024), E_, 0.045, palma @ euler(0, 0, -spin + 60))
dentes = [(Q(0.02, 0.02, 0.0), Q(-0.02, 0.04, 0.4) + (0.03, 0.02, 0), 0.034), (Q(0.12, 0.02), Q(0.2, 0.0, 0.26), 0.028), (Q(0.2, 0.1), Q(0.4, 0.06, 0.06), 0.028), (Q(0.25, 0.22), Q(0.46, 0.27, 0.02), 0.028), (Q(0.26, 0.36), Q(0.44, 0.47), 0.028), (Q(0.22, 0.48), Q(0.34, 0.66, -0.02), 0.026), (Q(0.14, 0.54), Q(0.17, 0.76, -0.04), 0.025), (Q(0.05, 0.44), Q(-0.04, 0.62, -0.02), 0.022)]
for a, b_, r in dentes:
    g.cone(a, mix(a, b_, 0.6) + vec(0, 0.018, 0), r, r * 0.72, E_, 0.04)
    g.cone(mix(a, b_, 0.6) + vec(0, 0.018, 0), b_, r * 0.72, 0.006, E_, 0.012)
g.ball(Q(0.27, 0.29), (0.05, 0.035, 0.1), E_, 0.012, palma, cut=True)
galhos = [[(0.07, 1.86, 0.97), (0.2, 1.98, 0.93), (0.36, 2.02, 0.86), (0.5, 2.14, 0.84), (0.56, 2.32, 0.78), (0.52, 2.52, 0.74), (0.6, 2.68, 0.72)], [(0.36, 2.02, 0.86), (0.52, 2.0, 0.98), (0.62, 1.94, 1.16), (0.6, 1.9, 1.38), (0.5, 1.92, 1.56)], [(0.5, 2.14, 0.84), (0.68, 2.2, 0.78), (0.8, 2.34, 0.8), (0.82, 2.5, 0.76)], [(0.2, 1.98, 0.93), (0.24, 2.14, 0.98), (0.2, 2.3, 0.96), (0.27, 2.44, 0.92)], [(0.56, 2.32, 0.78), (0.44, 2.4, 0.68), (0.38, 2.54, 0.6)], [(0.62, 1.94, 1.16), (0.76, 2.02, 1.24), (0.8, 2.14, 1.34)], [(0.68, 2.2, 0.78), (0.78, 2.16, 0.62), (0.88, 2.24, 0.54)], [(0.24, 2.14, 0.98), (0.34, 2.24, 1.1), (0.34, 2.38, 1.18)]]
for n, path in enumerate(galhos):
    start = [0.055, 0.042, 0.038, 0.036, 0.03, 0.028, 0.028, 0.026][n]
    radii = [start * (1 - 0.62 * i / (len(path) - 1)) for i in range(len(path))]
    g.chain(path, radii, D_, 0.03)
    for i, q in enumerate(path[1:-1]): g.ball(q, radii[i + 1] * 1.28, D_, 0.02)
    a, b_ = vec(*path[-2]), vec(*path[-1])
    velas.spike(b_ - unit(b_ - a) * 0.05, b_ + unit(b_ - a) * 0.085, radii[-1] * 1.35, brilho, D_, 6, steps=2)
g.stain('osso', 'DeadWood', ragged(lambda p: 0.24 - np.abs(p[:, 0]), 5, 0.1, 0.05))
skin.join(g.mesh(1500, fine=9))


def rachadura(points, wide):
    path = [onto(g, Q(x, y, 0.0), palma[:, 2], -0.004, 0.12)[0] for x, y in points]
    velas.tube(path, [wide * (0.5 if i in (0, len(path) - 1) else 1.0) for i in range(len(path))], brilho, E_, 5)
    path = [onto(g, Q(x, y, 0.0), -palma[:, 2], -0.004, 0.12)[0] for x, y in points]
    velas.tube(path, [wide * (0.5 if i in (0, len(path) - 1) else 1.0) for i in range(len(path))], brilho, E_, 5)


rachadura([(-0.02, 0.03), (0.06, 0.1), (0.08, 0.2), (0.13, 0.28), (0.12, 0.4), (0.16, 0.5)], 0.013)
rachadura([(0.08, 0.2), (0.15, 0.2), (0.2, 0.16)], 0.011)
rachadura([(0.13, 0.28), (0.2, 0.36), (0.22, 0.44)], 0.011)
rachadura([(0.06, 0.1), (0.13, 0.09)], 0.01)
for i, (q, drop, w, tone) in enumerate([((-0.3, 1.97, 0.9), 0.24, 0.05, 'Blood'), (tuple(Q(0.13, 0.06) + (0, -0.03, 0)), 0.2, 0.04, 'Blood'), ((0.6, 1.92, 1.12), 0.22, 0.045, 'Blood')]):
    q = vec(*q)
    skin.sheet([[q + (-w / 2, 0, 0), q + (w / 2, 0, 0)], [q + (-w * 0.45, -drop * 0.4, 0.015), q + (w * 0.5, -drop * 0.4, 0.015)], [q + (-w * 0.2, -drop * 0.75, 0), q + (w * 0.35, -drop * 0.7, 0)], [q + (w * 0.05, -drop, -0.01), q + (w * 0.12, -drop, -0.01)]], tone, E_ if q[0] < 0 else D_, 0.01)
fita = [(-0.36, 2.0, 0.96), (-0.2, 1.93, 1.02), (0.0, 2.0, 1.04), (0.2, 1.93, 1.0), (0.34, 2.04, 0.95), (0.5, 1.98, 1.02), (0.56, 1.72, 1.02), (0.52, 1.5, 0.98), (0.57, 1.3, 0.97)]
rows = []
fine = []
for i in range(len(fita) - 1):
    for t in (0, 0.5): fine.append(mix(fita[i], fita[i + 1], t))
fine.append(vec(*fita[-1]))
for i, q in enumerate(fine):
    lean = math.sin(i * 0.9) * 0.02
    rows.append([q + (0, 0.032, lean), q + (0, -0.032, -lean)] if i < 11 else [q + (0.03, 0, lean), q + (-0.03, 0.0, -lean)])
skin.sheet(rows, lambda i, k_: 'Hazard' if int(round(i * (len(rows) - 2))) % 2 else 'Black', lambda p: {E_: (p[:, 0] < -0.12) * 1.0, 'cabeca': (np.abs(p[:, 0]) <= 0.12) * 1.0, D_: ((p[:, 0] > 0.12) & ((p[:, 1] > 1.92) | (p[:, 0] < 0.45))) * 1.0, 'fita': ((p[:, 0] >= 0.45) & (p[:, 1] <= 1.92)) * 1.0}, 0.008)
for s, e in lados:
    for leg, z in (('pataF', 0.46), ('pataT', -0.64)):
        for u in (-1, 1):
            skin.slab([(-0.034, -0.062), (0.03, -0.062), (0.036, 0.0), (0.012, 0.078), (-0.02, 0.07), (-0.036, 0.01)] if u > 0 else [(0.034, -0.062), (-0.03, -0.062), (-0.036, 0.0), (-0.012, 0.078), (0.02, 0.07), (0.036, 0.01)], 0.1, 'CharLeatherDark', leg + e, np.stack([vec(1, 0, 0), vec(0, 0, 1), vec(0, 1, 0)], axis=1), (s * 0.18 + u * 0.037, 0.05, z), 0.22)
        for u in (-1, 1): skin.spike((s * 0.18 + u * 0.03, 0.17, z - 0.075), (s * 0.18 + u * 0.036, 0.12, z - 0.115), 0.022, 'CharLeatherDark', leg + e, 5, steps=1)
skin.spike((0.25, 0.862, 0.475), (0.245, 0.775, 0.455), 0.037, 'CharLeatherDark', 'perninha2', 6, steps=2, blunt=0.4)
f.part('Brilho', glow)
f.part('BrilhoGalhada', velas)
f.part('Corpo', skin)
guarda(f)
print('triangulos', len(skin.faces), len(glow.faces), len(velas.faces))
if __name__ == '__main__':
    turnaround(f)
    turnaround(f, mood='zona', angles=(28, -40), size=700)
