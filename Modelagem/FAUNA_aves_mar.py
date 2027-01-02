from BICHOS_fera import *
from BICHOS_corvos_penas import pluma


def ave(name, tones, reach, bulk, hook):
    claro, dorso, ponta, bico, pe = tones
    f = Model(name)
    f.bone('corpo', (0, 0, 0))
    f.bone('cabeca', (0, 0.03, 0.12), 'corpo')
    f.bone('pes', (0, -0.05, -0.02), 'corpo')
    f.bone('dobra', (0, 0.02, 0.04), 'corpo')
    for s, e in lados:
        f.bone('asa' + e, (s * 0.045, 0.034, 0.05), 'corpo')
        f.bone('ponta' + e, (s * 0.32 * reach, 0.04, 0.07), 'asa' + e)
    m = Massa(0.0078, 0.02)
    m.on('pele', claro)
    m.ball((0, -0.006, 0.01), (0.062 * bulk, 0.06 * bulk, 0.145), 'corpo', 0.03)
    m.ball((0, 0.002, 0.085), (0.05 * bulk, 0.052 * bulk, 0.07), 'corpo', 0.03)
    m.cone((0, 0.004, -0.08), (0, 0.01, -0.21), 0.048 * bulk, 0.016, 'corpo', 0.03)
    m.chain([(0, 0.016, 0.1), (0, 0.042, 0.145), (0, 0.056, 0.185)], [0.04, 0.033, 0.031], 'corpo', 0.03)
    m.ball((0, 0.06, 0.196), (0.035, 0.034, 0.043), 'corpo', 0.018)
    m.stain('pele', dorso, lambda p: np.minimum(p[:, 1] - 0.018, np.minimum(0.09 - p[:, 2], p[:, 2] + 0.16)))
    corpo = m.mesh(560, fine=9)
    corpo.tube([(0, 0.058, 0.226), (0, 0.056, 0.262), (0, 0.05, 0.288 + hook), (0, 0.036, 0.296 + hook)], [(0.014, 0.014), (0.0105, 0.0115), (0.009, 0.0095), (0.002, 0.003)], bico, 'corpo', 7, 50)
    for s in (-1, 1):
        corpo.sphere((s * 0.0295, 0.068, 0.207), 0.0082, 'Black', 'corpo', None, 5, 8)
        corpo.sphere((s * 0.0355, 0.0708, 0.2115), 0.0026, 'White', 'corpo', None, 4, 6)
    for i in range(5):
        u = i - 2
        pluma(corpo, (u * 0.01, 0.012 - abs(u) * 0.003, -0.17), (u * 0.032, 0.008 - abs(u) * 0.003, -0.3 + abs(u) * 0.012), 0.046, claro, 'corpo', (0, 1, 0), 0.006, 0.7)
    f.part('Corpo', corpo, 'corpo')
    for s, e in lados:
        asa, mao = Pile(), Pile()
        a, p = 'asa' + e, 'ponta' + e
        asa.tube([(s * 0.03, 0.03, 0.055), (s * 0.17 * reach, 0.046, 0.1), (s * 0.325 * reach, 0.041, 0.072)], [(0.024, 0.017), (0.019, 0.013), (0.014, 0.01)], dorso, a, 7, 70)
        mao.tube([(s * 0.305 * reach, 0.041, 0.076), (s * 0.45 * reach, 0.036, 0.07), (s * 0.63 * reach, 0.03, 0.0)], [(0.0145, 0.0105), (0.012, 0.008), (0.003, 0.003)], dorso, p, 7, 70)
        for i in range(8):
            t = i / 7
            base = vec(s * (0.04 + 0.28 * t) * reach, 0.036 + 0.006 * math.sin(t * math.pi), 0.062 + 0.03 * math.sin(t * math.pi))
            pluma(asa, base, base + (s * 0.012, -0.008, -0.17 + 0.03 * t), 0.062 * reach, dorso, a, (0, 1, 0), 0.007, 0.75)
        for i in range(8):
            t = i / 7
            base = vec(s * (0.31 + 0.27 * t) * reach, 0.039 - 0.008 * t, 0.07 - 0.055 * t * t)
            ang = math.radians(-86 + 74 * t)
            long = 0.145 + 0.03 * math.sin(t * math.pi)
            pluma(mao, base, base + (s * math.cos(ang) * long * (0.6 + 0.4 * reach), -0.007, math.sin(ang) * long), 0.05 * (0.6 + 0.4 * reach), ponta if t > 0.5 else dorso, p, (0, 1, 0), 0.006, 0.45)
        f.part('Asa' + e, asa, a)
        f.part('Ponta' + e, mao, p)
    dobra = Pile()
    for s in (-1, 1):
        dobra.tube([(s * 0.05 * bulk, 0.028, 0.095), (s * 0.068 * bulk, 0.012, 0.03), (s * 0.06 * bulk, 0.012, -0.07), (s * 0.026, 0.016, -0.25), (s * 0.016, 0.018, -0.33)], [(0.014, 0.024), (0.018, 0.042), (0.016, 0.037), (0.008, 0.016), (0.002, 0.004)], dorso, 'dobra', 8, 70, 1.0, (0, 1, 0))
        pluma(dobra, (s * 0.034, 0.022, -0.16), (s * 0.014, 0.021, -0.37), 0.032, ponta, 'dobra', (s * 0.5, 1, 0), 0.006, 0.3)
    f.part('Dobra', dobra, 'dobra')
    pes = Pile()
    for s in (-1, 1):
        x = s * 0.026
        pes.tube([(x, -0.04, -0.02), (x, -0.075, -0.024)], [0.013, 0.007], claro, 'pes', 6, 70)
        pes.tube([(x, -0.07, -0.024), (x, -0.13, -0.014)], [0.0055, 0.005], pe, 'pes', 6, 70)
        for u in (-1, 0, 1): pes.spike((x, -0.13, -0.016), (x + u * 0.024, -0.138, 0.034 - abs(u) * 0.006), 0.0085, pe, 'pes', 4, (0, 0.003, 0), steps=2)
    f.part('Pes', pes, 'pes')
    made = f.build()
    export('FAUNA/' + name, made)
    if '-sem' not in sys.argv: preview(root.replace('\\', '/') + '/shots/m/' + name + '.png', (30, 90, 200), 24, 520, None, 1.0)
    reset()


ave('gaivota', ('White', 'SteelGrayLight', 'Black', 'ClothYellow', 'ClothOrange'), 1.08, 1.0, 0.0)
ave('albatroz', ('White', 'SteelGrayDark', 'Black', 'PlasterPeach', 'PlasterPeach'), 1.55, 1.12, 0.022)
