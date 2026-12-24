from BDESERTO_kit import *


def parasita():
    b = Bicho('parasita')
    b.bone('quadril', (0, 0.43, -0.1))
    b.bone('tronco', (0, 0.46, 0.02), 'quadril')
    b.bone('peito', (0, 0.5, 0.14), 'tronco')
    b.bone('cabeca', (0, 0.55, 0.25), 'peito')
    axis = unit(vec(0, -0.16, 1))
    neck = b.at('cabeca') + axis * 0.05
    a, o, s = frame_of(axis, (0, 1, 0))
    b.bone('petalaA', neck + o * 0.07, 'cabeca')
    b.bone('petalaD', neck + (o * math.cos(math.radians(120)) + s * math.sin(math.radians(120))) * 0.07, 'cabeca')
    b.bones['petalaE'] = (flip(b.at('petalaD')), 'cabeca')
    if b.at('petalaD')[0] < 0: b.bones['petalaD'], b.bones['petalaE'] = b.bones['petalaE'], b.bones['petalaD']
    b.bone('bolsa', (0, 0.57, 0.02), 'tronco')
    tail = [(0, 0.45, -0.2), (0, 0.465, -0.36), (0, 0.455, -0.53), (0, 0.45, -0.69)]
    for i, p in enumerate(tail): b.bone('cauda%d' % (i + 1), p, 'quadril' if i == 0 else 'cauda%d' % i)
    for q, e in lados:
        b.bone('coxa' + e, (q * 0.1, 0.42, -0.08), 'quadril')
        b.bone('canela' + e, (q * 0.2, 0.37, 0.13), 'coxa' + e)
        b.bone('tarso' + e, (q * 0.205, 0.17, -0.13), 'canela' + e)
        b.bone('pe' + e, (q * 0.21, 0.035, 0.03), 'tarso' + e)
        b.bone('braco' + e, (q * 0.085, 0.46, 0.18), 'peito')
        b.bone('gancho' + e, (q * 0.17, 0.35, 0.13), 'braco' + e)

    m = Carne(b, 0.0075, 0.03)
    m.on('pele', skin)
    m.ball((0, 0.44, -0.09), (0.1, 0.1, 0.13), 'quadril', 0.05)
    m.ball((0, 0.47, 0.04), (0.105, 0.098, 0.13), 'tronco', 0.05)
    m.ball((0, 0.5, 0.16), (0.098, 0.1, 0.11), 'peito', 0.05)
    m.cone((0, 0.52, 0.2), neck - axis * 0.012, 0.076, 0.066, 'cabeca', 0.04)
    m.ball(neck + axis * 0.03, (0.052, 0.052, 0.05), 'cabeca', 0.004, facing(axis), cut=True)
    m.stain('pele', deep, lambda p: 0.066 - np.linalg.norm(p - (neck + axis * 0.03), axis=1))
    m.cone(b.at('quadril') + (0, 0.01, -0.08), tail[0], 0.075, 0.055, 'quadril', 0.04)
    fat = (0.055, 0.042, 0.03, 0.02, 0.007)
    path = tail + [(0, 0.47, -0.84)]
    for i in range(4): m.cone(path[i], path[i + 1], fat[i], fat[i + 1], 'cauda%d' % (i + 1), 0.02)
    for q, e in lados:
        hip, knee, heel, toe = (b.at(k + e) for k in ('coxa', 'canela', 'tarso', 'pe'))
        m.cone(hip, knee, 0.078, 0.046, 'coxa' + e, 0.045)
        m.ball(mix(hip, knee, 0.4) + (q * 0.012, 0.005, 0), (0.062, 0.078, 0.092), 'coxa' + e, 0.04, facing(knee - hip) @ euler(0, 0, 0))
        m.cone(knee, heel, 0.043, 0.025, 'canela' + e, 0.018)
        m.ball(mix(knee, heel, 0.28) + (0, -0.006, -0.006), (0.037, 0.045, 0.05), 'canela' + e, 0.03)
        m.cone(heel, toe, 0.027, 0.023, 'tarso' + e, 0.014)
        m.ball(toe + (0, -0.004, 0.0), (0.036, 0.026, 0.036), 'pe' + e, 0.014)
        for turn, L in ((-26, 0.1), (4, 0.125), (34, 0.095)):
            d = euler(0, turn * q) @ vec(0, 0, 1)
            m.cone(toe + (0, -0.006, 0), toe + d * L * 0.62 + (0, -0.016, 0), 0.02, 0.0165, 'pe' + e, 0.01)
        elbow = b.at('gancho' + e)
        m.cone(b.at('braco' + e), elbow, 0.036, 0.024, 'braco' + e, 0.022)
        m.ball(elbow, 0.028, 'gancho' + e, 0.012)
    m.stain('pele', pale, lambda p: np.minimum(np.minimum(0.452 + 0.16 * (p[:, 2] - 0.05) - p[:, 1], 0.066 - np.abs(p[:, 0])), np.minimum(p[:, 2] + 0.05, 0.3 - p[:, 2])))
    for t in (0.3, 0.52, 0.74):
        for q, e in lados:
            hip, knee = b.at('coxa' + e), b.at('canela' + e)
            c, d = mix(hip, knee, t), unit(knee - hip)
            m.stain('pele', dark, lambda p, c=c, d=d, q=q: np.minimum(0.013 - np.abs((p - c) @ d + 0.25 * np.abs(p[:, 1] - c[1])), np.minimum((p[:, 0] - c[0]) * q + 0.012, 0.1 - np.linalg.norm(p - c, axis=1))))
    m.stain('pele', dark, ragged(any_of(lambda p: np.minimum(-0.36 - p[:, 2], p[:, 1] - 0.3), lambda p: np.minimum(0.15 - p[:, 1], 0.2 - np.abs(p[:, 2]) + 0.1)), 5, 0.08, 0.014))
    body, glow = m.mesh(2300, True), Pile()

    for i, (z, y, size, bone) in enumerate(((-0.185, 0.505, 0.082, 'quadril'), (-0.09, 0.53, 0.098, 'quadril'), (0.155, 0.588, 0.1, 'peito'))): plate(body, (0, y, z), (0, 0.12 if i < 2 else -0.05, -1), (0, 1, 0.05), (0.15 if i < 2 else 0.14, size), bone, 74, 0.016, 0.017, 5, 9, 0.3, 0.0, point=0.35)
    for i in range(3):
        c = mix(tail[i], path[i + 1], 0.45) + (0, fat[i] * 0.86, 0)
        plate(body, c, (0, 0.05, -1), (0, 1, 0), (0.12 - 0.012 * i, fat[i] * 0.95), 'cauda%d' % (i + 1), 66, 0.01, 0.012, 4, 7, 0.4, point=0.4)
    for turn, L in ((0, 0.17), (62, 0.13), (-62, 0.13)):
        d = euler(0, 0, turn) @ vec(0, 0.62, -0.78)
        root_ = vec(0, 0.462, -0.775)
        body.slab([(-0.018, 0), (-0.03, L * 0.5), (0, L), (0.03, L * 0.5), (0.018, 0)], 0.014, rim, 'cauda4', np.stack([unit(np.cross(d, (d[1], -d[0], 0.3))), d, unit(np.cross(unit(np.cross(d, (d[1], -d[0], 0.3))), d))], axis=1), root_, 0.4)
    glow.sphere((0, 0.565, 0.025), (0.06, 0.05, 0.075), lambda p: light if (euler(8).T @ (p - vec(0, 0.565, 0.025)))[1] > 0.05 * math.cos(math.radians(36)) else 'AlienGlowMid' if (euler(8).T @ (p - vec(0, 0.565, 0.025)))[1] > 0.05 * math.cos(math.radians(54)) else 'AlienGlowDeep', 'bolsa', euler(8), 10, 14)
    body.sphere((0, 0.538, 0.025), (0.082, 0.032, 0.095), dark, 'tronco', euler(4), 5, 12)
    for q, e in lados:
        for i, (y, z) in enumerate(((0.485, 0.09), (0.47, 0.0), (0.455, -0.1))):
            spot_, n = onto(m, (0, y, z), (q, 0.28, 0), -0.003, 0.3)
            lantern(body, glow, spot_, n, 0.0135 - 0.0015 * i, ('peito', 'tronco', 'quadril')[i], dark)
        knee, heel, toe, elbow = (b.at(k + e) for k in ('canela', 'tarso', 'pe', 'gancho'))
        plate(body, knee + (q * 0.018, 0.026, 0.028), unit(heel - knee) * 0.6 + vec(0, -0.6, 0.3), (q * 0.25, 0.35, 1), (0.105, 0.042), 'canela' + e, 78, 0.006, 0.013, 5, 7, 0.35, point=0.4)
        claw(body, heel + (0, 0.004, -0.008), heel + (q * 0.004, 0.03, -0.075), 0.019, 'tarso' + e, shell, 'Bone', (0, -0.008, 0))
        for turn, L in ((-26, 0.1), (4, 0.125), (34, 0.095)):
            d = euler(0, turn * q) @ vec(0, 0, 1)
            claw(body, toe + d * L * 0.5 + (0, -0.012, 0), toe + d * (L + 0.012) + (0, -0.032, 0), 0.0195, 'pe' + e, shell, 'Bone', (0, 0.012, 0), 6, 1.0, 0.45)
        tip = elbow + vec(-q * 0.035, -0.07, 0.24)
        claw(body, elbow + (0, 0.004, -0.012), tip, 0.027, 'gancho' + e, shell, 'Bone', (q * 0.035, 0.035, 0.02), 7, 0.7, 0.62)
        claw(body, elbow + (q * 0.004, 0.01, -0.01), elbow + (q * 0.03, 0.035, -0.07), 0.016, 'gancho' + e, shell, rim, (0, 0, 0), 6, 1.0, 0.7)

    ring_ = [neck + (o * math.cos(t) + s * math.sin(t)) * 0.071 for t in np.linspace(0, math.tau, 13)]
    body.tube(ring_, [0.02] * 13, dark, 'cabeca', 7, 70, 1.0, tuple(axis), False)
    glow.sphere(neck - axis * 0.012, (0.034, 0.034, 0.036), light, 'cabeca', facing(axis), 6, 10)
    for bone, angle in (('petalaA', 0), ('petalaD', 120), ('petalaE', 240)):
        t = math.radians(angle)
        out = o * math.cos(t) + s * math.sin(t)
        if angle and out[0] * (1 if bone == 'petalaD' else -1) < 0: out = out * vec(-1, 1, 1)
        spot_ = petal(body, glow, neck, axis, out, 0.34 if angle == 0 else 0.315, 0.108, bone, 57.5, 0.02, 0.36, 0.66, 0.06, 0.0, 0.7, 10, 9, 5, 0.034)
        for u, v, size in ((0.56, 0.5, 0.02), (0.44, 0.32, 0.0115), (0.44, 0.68, 0.0115)):
            c, d = spot_(u, v, 1), spot_(u + 0.05, v, 1) - spot_(u - 0.05, v, 1)
            n = unit(np.cross(d, spot_(u, v + 0.05, 1) - spot_(u, v - 0.05, 1)))
            lantern(body, glow, c - n * (0.004 if v == 0.5 else 0.002) * (1 if n @ out > 0 else -1), n if n @ out > 0 else -n, size, bone, rim)
    b.part('corpo;base', body)
    b.part('brilho;base', glow)
    return b


def aberta(k=1.0):
    return {'petalaA': (-58 * k, 0, 0), 'petalaE': (26 * k, -44 * k, 0), 'petalaD': (26 * k, 44 * k, 0)}


if __name__ == '__main__':
    b = parasita()
    base = joined(b)
    if '-foto' in sys.argv:
        side = moved(base, (0.0, 0, 0), 90)
        shot('par_a', [moved(base, (-0.75, 0, 0), 25), moved(base, (0.55, 0, 0.1), 90), moved(base, (1.5, 0, 0), 205)], (0.35, 0.9, 3.4), (0.35, 0.32, 0), 50, (1500, 700))
        salto = {**aberta(1), 'cabeca': (-10, 0, 0), 'bracoE': (-40, -30, 0), 'bracoD': (-40, 30, 0), 'ganchoE': (-60, 0, 0), 'ganchoD': (-60, 0, 0)}
        shot('par_b', [moved(posed(b, salto), (-0.6, 0.1, 0), 20), moved(posed(b, salto), (0.5, 0.1, 0), 75)], (0, 0.85, 2.4), (0, 0.5, 0), 45, (1400, 800))
    b.finish()
