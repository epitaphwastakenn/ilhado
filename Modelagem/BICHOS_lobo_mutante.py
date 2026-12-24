from BICHOS_fera import *

pelo, dorso, claro, pele, ferida = 'BarkGray', 'AshBark', 'DeadWood', 'MangeSkin', 'MangeSore'

f = Fera('lobo_mutante')
f.root = 'corpo'
f.bone('corpo', (0, 0.84, 0))
f.bone('quadril', (0, 0.86, -0.2), 'corpo')
f.bone('peito', (0, 0.86, 0.14), 'corpo')
f.bone('pescocoA', (-0.05, 0.95, 0.4), 'peito')
f.bone('cabecaA', (-0.185, 1.17, 0.64), 'pescocoA')
f.bone('mandibulaA', (-0.187, 1.13, 0.71), 'cabecaA')
f.bone('orelhaA', (-0.19, 1.25, 0.68), 'cabecaA')
f.bone('pescocoB', (0.07, 0.9, 0.42), 'peito')
f.bone('cabecaB', (0.255, 0.965, 0.66), 'pescocoB')
f.bone('mandibulaB', (0.27, 0.93, 0.72), 'cabecaB')
f.bone('orelhaB', (0.26, 1.02, 0.68), 'cabecaB')
f.bone('cauda1', (0, 0.9, -0.56), 'quadril')
f.bone('cauda2', (0, 0.76, -0.75), 'cauda1')
f.bone('cauda3', (0, 0.56, -0.86), 'cauda2')
f.bone('pernaFE', (-0.135, 0.72, 0.36), 'peito', True)
f.bone('canelaFE', (-0.15, 0.46, 0.25), 'pernaFE', True)
f.bone('pataFE', (-0.15, 0.13, 0.33), 'canelaFE', True)
f.bone('pernaTE', (-0.115, 0.82, -0.42), 'quadril', True)
f.bone('canelaTE', (-0.15, 0.55, -0.3), 'pernaTE', True)
f.bone('pataTE', (-0.145, 0.28, -0.6), 'canelaTE', True)
for s, e in lados:
    f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * 0.15, 0, 0.37))
    f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.145, 0, -0.52))

m = Massa(0.011, 0.034)
m.on('pele', pele)
m.ball((0, 0.83, 0.24), (0.165, 0.235, 0.3), 'peito', 0.05)
m.ball((0, 0.9, 0.3), (0.13, 0.14, 0.2), 'peito', 0.06)
m.ball((0, 0.87, -0.08), (0.098, 0.115, 0.26), 'corpo', 0.08)
m.ball((0, 0.885, -0.4), (0.125, 0.125, 0.2), 'quadril', 0.07)
for i in range(9):
    z = 0.3 - i * 0.095
    y = 1.045 - 0.005 * i - 0.06 * max(0, math.sin((0.3 - z) * 3.4)) + (0.03 if z > 0.1 else 0)
    m.ball((0, y - 0.045, z), (0.026, 0.045, 0.034), 'peito' if z > 0.05 else 'corpo' if z > -0.22 else 'quadril', 0.035)
for i in range(6):
    z = 0.36 - i * 0.085
    grow = [0.93, 1.02, 1.05, 1.02, 0.94, 0.8][i]
    path = [(0.168 * grow * math.sin(a), 0.86 + 0.215 * grow * math.cos(a), z - 0.055 * (1 - math.cos(a))) for a in np.linspace(0.45, 2.35, 6)]
    for a, b in zip(path, path[1:]): m.cone(a, b, 0.017, 0.017, 'peito' if z > 0 else 'corpo', 0.022, True)
m.cone((0.06, 0.96, -0.3), (0.115, 0.945, -0.36), 0.03, 0.035, 'quadril', 0.04, True)
m.chain([(-0.04, 0.93, 0.36), (-0.12, 1.07, 0.53), (-0.185, 1.17, 0.66)], [0.15, 0.115, 0.095], ['pescocoA', 'pescocoA'], 0.07)
m.chain([(0.05, 0.88, 0.38), (0.16, 0.925, 0.54), (0.255, 0.965, 0.68)], [0.135, 0.092, 0.07], ['pescocoB', 'pescocoB'], 0.06)
for s, e in lados:
    m.cone((s * 0.1, 0.92, 0.26), (s * 0.135, 0.72, 0.37), 0.075, 0.085, 'pernaF' + e, 0.05)
    m.cone((s * 0.135, 0.72, 0.37), (s * 0.15, 0.46, 0.25), 0.08, 0.05, 'pernaF' + e, 0.03)
    m.cone((s * 0.15, 0.46, 0.25), (s * 0.15, 0.13, 0.33), 0.047, 0.034, 'canelaF' + e, 0.025)
    m.ball((s * 0.15, 0.14, 0.335), (0.04, 0.045, 0.042), 'pataF' + e, 0.02)
    m.cone((s * 0.115, 0.84, -0.4), (s * 0.15, 0.55, -0.3), 0.105, 0.056, 'pernaT' + e, 0.05)
    m.cone((s * 0.15, 0.55, -0.3), (s * 0.145, 0.29, -0.585), 0.055, 0.032, 'canelaT' + e, 0.025)
    m.ball((s * 0.147, 0.44, -0.44), (0.036, 0.075, 0.05), 'canelaT' + e, 0.03)
    m.cone((s * 0.145, 0.3, -0.605), (s * 0.145, 0.08, -0.54), 0.036, 0.034, 'pataT' + e, 0.015)
    for leg, x, z in (('pataF', 0.15, 0.375), ('pataT', 0.145, -0.5)):
        m.cone((s * x, 0.1, z - 0.04), (s * x, 0.05, z + 0.0), 0.035, 0.045, leg + e, 0.02)
        for k in range(4):
            u = k - 1.5
            m.cone((s * x + u * 0.024, 0.05, z + 0.005), (s * x + u * 0.032, 0.026, z + 0.068 - abs(u) * 0.012), 0.024, 0.023, leg + e, 0.012)
m.chain([(0, 0.9, -0.54), (0, 0.79, -0.72), (0, 0.56, -0.86), (0, 0.36, -0.93)], [0.05, 0.034, 0.026, 0.012], ['cauda1', 'cauda2', 'cauda3'], 0.04)

glow = Pile()
tumor(m, glow, [((0.045, 1.055, 0.36), 0.075), ((0.115, 1.03, 0.3), 0.062), ((0.0, 1.09, 0.27), 0.052), ((0.09, 1.085, 0.245), 0.045), ((0.155, 0.96, 0.34), 0.048), ((0.05, 1.075, 0.46), 0.04)], 'peito', seed=4)
tumor(m, glow, [((-0.13, 0.87, -0.42), 0.058), ((-0.15, 0.8, -0.36), 0.045), ((-0.11, 0.95, -0.43), 0.04)], 'quadril', seed=9)
tumor(m, glow, [((0.04, 0.665, 0.06), 0.05), ((-0.02, 0.655, 0.0), 0.04)], 'corpo', seed=2, open_=False)

m.cover('pele', 'pelo', pelo, ('corpo', 'peito', 'quadril', 'pescocoA', 'pescocoB', 'pernaFE', 'pernaFD', 'canelaFE', 'canelaFD', 'pernaTE', 'pernaTD', 'canelaTE', 'canelaTD', 'cauda1', 'cauda2'), 0.014, blend=0.0)
m.shapes = [s for s in m.shapes if not (s.layer == 'pelo' and s.kind == 'ball' and np.allclose(s.data['s'][0], s.data['s'][1]) and s.data['s'][0] < 0.095 and s.data['c'][1] > 0.6 and s.bone in ('peito', 'quadril', 'corpo'))]
m.on('pelo')
for (x, y, z), (dx, dy, dz), r, bone in [
    ((-0.1, 1.2, 0.5), (-0.02, 0.09, -0.16), 0.07, 'pescocoA'), ((-0.18, 1.12, 0.5), (-0.1, 0.0, -0.17), 0.065, 'pescocoA'), ((-0.14, 1.0, 0.56), (-0.05, -0.13, -0.07), 0.07, 'pescocoA'), ((-0.03, 1.14, 0.47), (0.02, 0.06, -0.17), 0.055, 'pescocoA'),
    ((-0.05, 1.07, 0.3), (-0.03, 0.09, -0.19), 0.07, 'peito'), ((-0.13, 0.99, 0.27), (-0.07, 0.03, -0.2), 0.07, 'peito'), ((-0.03, 1.03, 0.1), (0.0, 0.07, -0.19), 0.055, 'peito'), ((-0.16, 0.86, 0.36), (-0.06, -0.08, -0.17), 0.06, 'peito'),
    ((-0.06, 0.78, 0.52), (-0.02, -0.18, -0.02), 0.085, 'peito'), ((0.05, 0.75, 0.5), (0.02, -0.17, -0.04), 0.075, 'peito'), ((0.0, 0.63, 0.36), (0.0, -0.11, -0.09), 0.07, 'peito'),
    ((0.0, 0.98, -0.1), (0.0, 0.055, -0.16), 0.045, 'corpo'), ((0.03, 0.99, -0.34), (0.01, 0.05, -0.16), 0.05, 'quadril'),
    ((0.17, 0.66, -0.36), (0.02, -0.12, -0.12), 0.05, 'pernaTD'), ((-0.17, 0.66, -0.36), (-0.02, -0.12, -0.12), 0.05, 'pernaTE'), ((0.15, 0.5, 0.21), (0.02, -0.08, -0.09), 0.035, 'canelaFD'), ((-0.15, 0.5, 0.21), (-0.02, -0.08, -0.09), 0.035, 'canelaFE'),
    ((0, 0.86, -0.64), (0.03, -0.02, -0.13), 0.045, 'cauda1'), ((0.0, 0.74, -0.75), (-0.04, -0.09, -0.11), 0.045, 'cauda2'),
]: m.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.008, bone, 0.04)
calvas = [((0.17, 0.87, 0.1), (0.12, 0.13, 0.2)), ((0.13, 1.03, 0.34), (0.15, 0.12, 0.17)), ((0.2, 0.93, 0.57), (0.13, 0.14, 0.13)), ((-0.17, 0.87, -0.38), (0.11, 0.13, 0.11)), ((-0.17, 0.78, 0.12), (0.06, 0.07, 0.1)), ((0.13, 0.74, -0.42), (0.07, 0.08, 0.07)), ((0.15, 0.42, 0.24), (0.06, 0.09, 0.07)), ((0, 0.6, 0.02), (0.1, 0.09, 0.17)), ((0.02, 0.5, -0.9), (0.09, 0.17, 0.1))]
for i, (c, r) in enumerate(calvas):
    frame = euler(12 * (i % 3), 25 * i, 9 * i)
    m.ball(c, r, 'corpo', 0.006, None, cut=True)
m.stain('pele', ferida, any_of(*[ragged(inside(brush(vec(*c) * (1.02, 1.0, 1.0) + (0, -0.2 * r[1], 0.1 * r[2]), vec(*r) * 0.42)), i, 0.09, 0.02) for i, (c, r) in enumerate(calvas[:4])]))
m.stain('pele', ferida, ragged(lambda p: 0.095 - p[:, 1], 3, 0.09, 0.02))
m.stain('pelo', dorso, both_of(ragged(lambda p: p[:, 1] - 0.955 - np.clip(p[:, 2] - 0.3, 0, 1) * 0.5, 5, 0.13, 0.045), lambda p: 0.75 + p[:, 2]))
m.stain('pelo', claro, ragged(any_of(lambda p: 0.42 - p[:, 1], inside(brush((0, 0.6, 0.48), (0.12, 0.17, 0.12)))), 8, 0.12, 0.03))
m.stain('pele', 'MangeSkinPale', ragged(any_of(*[inside(brush(vec(*c) + (0.0, 0.35 * r[1], -0.3 * r[2]), vec(*r) * 0.4)) for c, r in calvas[:4]]), 21, 0.1, 0.02))
skin = m.mesh(2700, fine=8)


def cabeca(place, e, bald, seed, triangles=760):
    P = place
    k = Massa(0.0078 * P.s, 0.02)
    b, j, o = 'cabeca' + e, 'mandibula' + e, 'orelha' + e
    k.on('pele', pele)
    P.ball(k, (0, 0.028, 0.055), (0.1, 0.088, 0.115), b, 0.03)
    P.cone(k, (0, 0.012, 0.13), (0, -0.018, 0.325), 0.062, 0.041, b, 0.045)
    P.cone(k, (0, 0.05, 0.14), (0, 0.012, 0.3), 0.028, 0.024, b, 0.04)
    P.cone(k, (0.026, 0.085, 0.135), (0.084, 0.058, 0.11), 0.022, 0.022, b, 0.02, both=True)
    P.ball(k, (0.066, -0.002, 0.1), (0.042, 0.036, 0.055), b, 0.03, both=True)
    P.ball(k, (0.03, -0.022, 0.29), (0.028, 0.028, 0.05), b, 0.03, both=True)
    P.ball(k, (0.063, 0.043, 0.152), (0.028, 0.024, 0.03), b, 0.012, euler(0, 28, -14), True, True)
    P.box(k, (0, -0.085, 0.23), (0.09, 0.04, 0.17), b, 0.012, euler(8), 0.01, cut=True)
    P.ball(k, (0, -0.052, 0.25), (0.034, 0.03, 0.09), b, 0.01, cut=True)
    k.stain('pele', 'CharMouth', inside(P.brush((0, -0.05, 0.23), (0.052, 0.034, 0.135))))
    k.stain('pele', ferida, inside(P.brush((0.062, 0.04, 0.145), (0.042, 0.036, 0.05)), P.brush((-0.062, 0.04, 0.145), (0.042, 0.036, 0.05))))
    if not bald:
        k.cover('pele', 'pelo', pelo, (b,), 0.01 * P.s)
        k.on('pelo')
        P.cone(k, (0.07, 0.0, 0.06), (0.165, -0.035, -0.06), 0.055, 0.008, b, 0.04, True)
        P.cone(k, (0.06, -0.03, 0.05), (0.11, -0.13, -0.03), 0.05, 0.008, b, 0.04, True)
        P.cone(k, (0, 0.09, 0.03), (0.0, 0.12, -0.13), 0.06, 0.01, b, 0.04)
        P.ball(k, (0.09, 0.0, 0.11), (0.05, 0.06, 0.07), b, 0.006, cut=True)
        P.ball(k, (-0.064, 0.04, 0.155), (0.033, 0.029, 0.045), b, 0.006, cut=True)
        P.ball(k, (0, -0.03, 0.36), (0.07, 0.07, 0.075), b, 0.01, cut=True)
        P.box(k, (0, -0.078, 0.24), (0.1, 0.045, 0.2), b, 0.006, euler(8), 0.01, cut=True)
        k.stain('pelo', dorso, ragged(inside(P.stroke((0, 0.13, -0.05), (0, 0.075, 0.2), 0.055, 0.02)), seed, 0.06, 0.012))
        k.stain('pelo', claro, ragged(inside(P.brush((0.05, -0.02, 0.24), (0.045, 0.026, 0.08)), P.brush((-0.05, -0.02, 0.24), (0.045, 0.026, 0.08))), seed, 0.05, 0.01))
    else:
        P.ball(k, (0.055, 0.1, 0.06), 0.04, b, 0.02)
        P.ball(k, (0.085, 0.075, 0.03), 0.03, b, 0.015)
        k.stain('pele', ferida, ragged(inside(P.brush((-0.04, 0.09, 0.02), (0.06, 0.05, 0.08)), P.brush((0.03, 0.0, 0.3), (0.04, 0.05, 0.05))), seed, 0.06, 0.02))
        k.on('fiapos', dorso)
        for x, z in ((-0.03, 0.02), (-0.055, -0.03), (0.0, -0.04)): P.cone(k, (x, 0.085, z), (x * 1.2, 0.14, z - 0.075), 0.022, 0.005, b, 0.006)
    out = k.mesh(triangles, fine=7)
    J = Massa(0.0076 * P.s, 0.03)
    J.on('pele', pele if bald else claro)
    P.cone(J, (0.04, -0.045, 0.07), (0.016, -0.075, 0.28), 0.03, 0.019, j, 0.02, both=True)
    P.ball(J, (0, -0.074, 0.285), (0.032, 0.022, 0.028), j, 0.02)
    P.ball(J, (0, -0.062, 0.17), (0.05, 0.018, 0.12), j, 0.02)
    P.ball(J, (0, -0.036, 0.185), (0.026, 0.024, 0.12), j, 0.01, euler(8), cut=True)
    J.stain('pele', 'CharMouth', inside(P.brush((0, -0.03, 0.18), (0.036, 0.034, 0.14))))
    out.join(J.mesh(210, fine=8))
    local = Pile()
    local.sphere((0, -0.05, 0.17), (0.021, 0.008, 0.085), 'CharTongue', j, euler(9), 4, 7)
    local.sphere((0, 0.004, 0.352), (0.03, 0.024, 0.024), 'EyeBlack', b, euler(-16), 5, 9)
    for side in (-1, 1):
        local.spike((side * 0.032, -0.032, 0.322), (side * 0.034, -0.088, 0.33), 0.0115, 'CharTeeth', b, 5, steps=1)
        local.spike((side * 0.025, -0.066, 0.295), (side * 0.028, -0.012, 0.302), 0.0105, 'CharTeeth', j, 5, steps=1)
        for q in range(3): local.spike((side * (0.036 + q * 0.004), -0.032, 0.275 - q * 0.036), (side * (0.037 + q * 0.004), -0.062, 0.273 - q * 0.036), 0.0105, 'CharTeeth', b, 4, steps=1)
        for q in range(2): local.spike((side * (0.03 + q * 0.004), -0.055, 0.25 - q * 0.04), (side * (0.031 + q * 0.004), -0.032, 0.25 - q * 0.04), 0.0095, 'CharTeeth', j, 4, steps=1)
        blind = bald and side > 0
        eye = euler(0, side * 30, side * -14)
        c = vec(side * 0.058, 0.043, 0.142)
        if blind:
            local.sphere(c, 0.026, 'RotPale', b, eye, 6, 9)
            local.lid(c, 0.027, pele, b, 0.5, 0, 34, side * 30, False, 1.12, 0.1, 3, 9)
            continue
        local.sphere(c, 0.026, 'EyeBlack', b, eye, 6, 9)
        shine = Pile().sphere(c + eye @ vec(0, 0.002, 0.0205), (0.0145, 0.0145, 0.0095), brilho, b, eye, 4, 9)
        P.put(glow, shine)
        local.lid(c, 0.027, pele if bald else dorso, b, 0.4, side * -20, 26, side * 30, False, 1.14, 0.1, 3, 9)
    for side in (-1, 1):
        torn = side < 0 if e == 'A' else True
        tall = (0.62 if torn else 1.0) * (0.7 if bald else 1.0)
        tilt_ = 0.6 if bald else 0.0
        base, tip = vec(side * 0.062, 0.082, 0.03), vec(side * (0.105 + tilt_ * 0.08), 0.082 + 0.15 * tall * (1 - tilt_ * 0.5), 0.005 - tilt_ * 0.05)
        local.tube([base, mix(base, tip, 0.35), mix(base, tip, 0.75), tip], [0.04, 0.042, 0.026 if not torn else 0.03, 0.004 if not torn else 0.015], pele if bald else dorso, o, 7, 60, 0.42, (0, 0, 1))
        local.tube([mix(base, tip, 0.2) + (0, 0, 0.012), mix(base, tip, 0.5) + (0, 0, 0.013), mix(base, tip, 0.86) + (0, 0, 0.008)], [0.022, 0.026, 0.006], ferida, o, 6, 60, 0.3, (0, 0, 1))
        if e == 'A' and side > 0: tagged(local, mix(base, tip, 0.42) + (0.012, 0.0, 0.028), euler(0, 14, -12), o, '31', size=1.05)
    P.put(out, local)
    return out


A = Place((-0.185, 1.17, 0.64), euler(10, -13, 3), 1.12)
B = Place((0.255, 0.965, 0.66), euler(17, 30, -17), 0.93)
skin.join(cabeca(A, 'A', False, 3))
skin.join(cabeca(B, 'B', True, 7, 700))
for s, e in lados:
    for leg, x, z in (('pataF', 0.15, 0.375), ('pataT', 0.145, -0.5)):
        for k in range(4):
            u = k - 1.5
            tip = vec(s * x + u * 0.032, 0.03, z + 0.084 - abs(u) * 0.012)
            skin.spike(tip, tip + (u * 0.006, -0.022, 0.046), 0.0125, 'CharLeatherDark', leg + e, 5, (0, 0.006, 0), steps=2)
f.part('Brilho', glow)
f.part('Corpo', skin)
guarda(f)
print('triangulos', len(skin.faces), len(glow.faces))
if __name__ == '__main__':
    turnaround(f)
    turnaround(f, mood='zona', angles=(28, -40), size=700)
