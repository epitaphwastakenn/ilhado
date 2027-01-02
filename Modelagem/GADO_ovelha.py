from GADO_tinta import *


def ovelha(name, baby=False):
    f = Bicho(name)
    b = dict(corpo=(0, 0.58, -0.02), quadril=(0, 0.61, -0.25), peito=(0, 0.59, 0.19), pescoco=(0, 0.64, 0.34), pescoco2=(0, 0.74, 0.43), cabeca=(0, 0.84, 0.49), mandibula=(0, 0.785, 0.525), orelha=(-0.06, 0.865, 0.475), cauda=[(0, 0.69, -0.46), (0, 0.62, -0.5), (0, 0.54, -0.505)],
        ombroF=(0.09, 0.66, 0.22), pernaF=(0.11, 0.43, 0.24), canelaF=(0.105, 0.245, 0.255), pataF=(0.1, 0.09, 0.245), dedosF=(0.1, 0.04, 0.27), pontaF=(0.1, 0.305), pernaT=(0.1, 0.58, -0.3), joelhoT=(0.125, 0.45, -0.2), canelaT=(0.105, 0.29, -0.415), pataT=(0.1, 0.095, -0.385), dedosT=(0.1, 0.04, -0.36), pontaT=(0.1, -0.325))
    esqueleto(f, b)
    P = Place((0, 0.84, 0.49), rx(40))
    face = 'AshBark'
    m = Argila(f, 0.0075, 0.028)
    m.on('pele', 'PlasterWhite')
    m.ball((0, 0.555, -0.04), (0.142, 0.165, 0.3), 'corpo', 0.05)
    m.ball((0, 0.57, 0.18), (0.125, 0.17, 0.17), 'peito', 0.07)
    m.cone((0, 0.69, 0.18), (0, 0.69, -0.36), 0.045, 0.05, 'corpo', 0.07)
    m.ball((0, 0.6, -0.29), (0.125, 0.135, 0.17), 'quadril', 0.07)
    for s, e in lados:
        m.ball((s * 0.095, 0.56, 0.215), (0.055, 0.14, 0.085), 'ombroF' + e, 0.05)
        m.cone((s * 0.108, 0.46, 0.235), (s * 0.105, 0.265, 0.254), 0.056, 0.031, 'pernaF' + e, 0.04)
        m.ball((s * 0.105, 0.245, 0.257), (0.032, 0.038, 0.032), 'canelaF' + e, 0.02)
        m.cone((s * 0.104, 0.235, 0.253), (s * 0.1, 0.1, 0.246), 0.025, 0.0225, 'canelaF' + e, 0.01)
        m.cone((s * 0.1, 0.09, 0.246), (s * 0.1, 0.05, 0.268), 0.027, 0.027, 'pataF' + e, 0.01)
        m.ball((s * 0.1, 0.55, -0.31), (0.07, 0.14, 0.115), 'pernaT' + e, 0.05, rx(-10))
        m.ball((s * 0.115, 0.46, -0.25), (0.055, 0.085, 0.085), 'joelhoT' + e, 0.05)
        m.cone((s * 0.113, 0.45, -0.28), (s * 0.106, 0.305, -0.395), 0.062, 0.031, 'joelhoT' + e, 0.04)
        m.ball((s * 0.105, 0.285, -0.41), (0.029, 0.04, 0.034), 'canelaT' + e, 0.02)
        m.cone((s * 0.104, 0.27, -0.408), (s * 0.1, 0.105, -0.387), 0.026, 0.0235, 'canelaT' + e, 0.01)
        m.cone((s * 0.1, 0.095, -0.385), (s * 0.1, 0.05, -0.362), 0.027, 0.027, 'pataT' + e, 0.01)
    m.cone((0, 0.6, 0.27), (0, 0.74, 0.43), 0.105, 0.072, 'pescoco', 0.07)
    m.cone((0, 0.74, 0.43), (0, 0.83, 0.485), 0.07, 0.064, 'pescoco2', 0.04)
    m.cone((0, 0.68, -0.44), (0, 0.55, -0.5), 0.03, 0.022, 'cauda1', 0.03)
    h = 'cabeca'
    P.ball(m, (0, 0.005, 0.03), (0.068, 0.064, 0.082), h, 0.03)
    P.ball(m, (0.032, -0.045, 0.06), (0.03, 0.045, 0.06), h, 0.03, both=True)
    P.cone(m, (0, 0.0, 0.06), (0, -0.01, 0.2), 0.05, 0.035, h, 0.04)
    P.ball(m, (0, -0.022, 0.218), (0.039, 0.034, 0.034), h, 0.02)
    P.ball(m, (0.019, -0.006, 0.248), (0.008, 0.0065, 0.009), h, 0.004, euler(0, 30, -30), True, True)
    P.cone(m, (0.026, -0.062, 0.08), (0.013, -0.045, 0.2), 0.024, 0.019, 'mandibula', 0.02, both=True)
    P.box(m, (0, -0.0395, 0.23), (0.05, 0.0025, 0.05), h, 0.003, None, 0.0012, cut=True)
    near = inside(P.brush((0, -0.02, 0.1), (0.1, 0.1, 0.18)))
    m.stain('pele', face, ragged(both_of(lambda p: ((p - P.o) @ P.r)[:, 2] + 0.01, near), 5, 0.06, 0.006))
    m.stain('pele', face, ragged(lambda p: np.where(p[:, 2] > 0, 0.36, 0.37) - p[:, 1], 6, 0.08, 0.02))
    m.stain('pele', 'CharMouth', inside(P.brush((0.019, -0.006, 0.245), (0.009, 0.008, 0.011)), P.brush((-0.019, -0.006, 0.245), (0.009, 0.008, 0.011)), P.brush((0, -0.0395, 0.235), (0.028, 0.0035, 0.03))))
    for s, e in lados:
        for leg, z in (('F' + e, 0.305), ('T' + e, -0.325)):
            m.on('casco', 'Soot')
            for u in (-1, 1):
                m.cone((s * 0.1 + u * 0.011, 0.045, z - 0.042), (s * 0.1 + u * 0.0155, 0.003, z - 0.036), 0.018, 0.0205, 'dedos' + leg, 0.003)
                m.cone((s * 0.1 + u * 0.0155, 0.003, z - 0.036), (s * 0.1 + u * 0.011, 0.0, z - 0.011), 0.02, 0.011, 'dedos' + leg, 0.004)
            m.box((s * 0.1, -0.25, z), (0.12, 0.25, 0.16), 'dedos' + leg, 0.002, None, 0.0, cut=True)
    m.fino = (P.o, 0.3)
    skin = m.pinta(2000 if baby else 2700, scale=230, edge=0.02, soft=0.003, low=0.34)
    olho(skin, m, P.p(0, 0.012, 0.085), P.d(1, 0.14, 0.2), 0.0155 * (1.3 if baby else 1.0), h, 'PlasterOchre', 'BirchMark', 0.4, 1.0, 0.27, -12, 1.15, blink=f)
    orelha(skin, (0.055, 0.872, 0.47), (0.17, 0.85, 0.455), 0.03, face, 'WormSkin', 'orelha', (0.1, -0.2, 1), 0.55, 0.009, 6, (0, -0.03, 0), (0.45, 0.9, 1.0, 0.85, 0.5, 0.1))
    f.part('Corpo', skin)
    w = Argila(f, 0.0095 if not baby else 0.0085, 0.04)
    w.on('la', 'CharFur')
    grow = 0.036 if baby else 0.062
    w.ball((0, 0.565, -0.04), (0.145 + grow, 0.15 + grow, 0.3 + grow * 0.7), 'corpo', 0.05)
    w.ball((0, 0.58, 0.18), (0.125 + grow, 0.155 + grow, 0.165 + grow * 0.6), 'peito', 0.06)
    w.ball((0, 0.6, -0.29), (0.128 + grow, 0.135 + grow, 0.165 + grow), 'quadril', 0.06)
    w.cone((0, 0.62, 0.27), (0, 0.745, 0.41), 0.1 + grow * 0.9, 0.075 + grow * 0.45, 'pescoco', 0.05)
    w.ball((0, 0.79, 0.43), (0.068 + grow * 0.35, 0.06, 0.055), 'pescoco2', 0.04)
    for s, e in lados:
        w.ball((s * 0.11, 0.48, -0.28), (0.055 + grow * (0.5 if not baby else 1.0), 0.1, 0.11), 'pernaT' + e, 0.04)
        w.ball((s * 0.1, 0.48, 0.22), (0.05 + grow * (0.5 if not baby else 0.9), 0.09, 0.09), 'ombroF' + e, 0.04)
    random = sorte.Random(12)
    shell = list(w.shapes)
    base = Argila(f, 0.01)
    base.names, base.tones, base.joins, base.shapes = list(w.names), dict(w.tones), dict(w.joins), shell
    golden = math.pi * (3 - math.sqrt(5))
    count = 190 if not baby else 150
    for i in range(count):
        y = 1 - 2 * (i + 0.5) / count
        r = math.sqrt(1 - y * y)
        a = golden * i
        d = unit(vec(math.cos(a) * r * 0.8, y * 0.8, math.sin(a) * r))
        q, n = onto(base, vec(0, 0.58, d[2] * 0.26 - 0.02), d, 0.0, 0.6, 'la')
        size = random.uniform(0.034, 0.05) * (0.72 if baby else 1.0)
        bone = 'quadril' if q[2] < -0.22 else 'corpo' if q[2] < 0.1 else 'peito' if q[1] < 0.72 or q[2] < 0.26 else 'pescoco'
        w.ball(q - n * size * 0.25, (size, size, size * 0.95), bone, 0.006)
    for i in range(13):
        a = math.tau * i / 13
        q = vec(0, 0.7, 0.36) + facing((0, 0.72, 0.6)) @ vec(math.cos(a), math.sin(a), 0) * (0.088 + grow * 0.55)
        w.ball(q, 0.04 if not baby else 0.027, 'pescoco', 0.006)
    top = Place((0, 0.84, 0.49), rx(40))
    for x, y, z, r in ((0, 0.062, -0.01, 0.036), (0.032, 0.05, -0.012, 0.03), (-0.032, 0.05, -0.012, 0.03), (0.016, 0.066, 0.022, 0.027), (-0.018, 0.064, 0.024, 0.026), (0, 0.058, 0.05, 0.02)): top.ball(w, (x, y, z), r * (0.85 if baby else 1.0), h, 0.006)
    if not baby:
        for i, y in enumerate((0.67, 0.62, 0.57)): w.ball((0.012 * (-1) ** i, y, -0.485 - 0.012 * i), (0.046 - 0.004 * i, 0.04, 0.042 - 0.004 * i), 'cauda%d' % (i + 1), 0.006)
    w.stain('la', 'Bone', ragged(inside(brush((0, 0.36, -0.03), (0.24, 0.1, 0.5))), 5, 0.1, 0.02))
    f.part('La', w.pinta(2300 if baby else 4200, relax=0, scale=120, edge=0.02, kind='la'))
    f.data['boca'] = (h, P.p(0, -0.035, 0.25))
    return f


if __name__ in ('__main__', 'escultura'):
    f = guarda_bicho(ovelha('ovelha'))
    mostra(f)
    mostra(f, 'ovelha_tosada', ('La',))
    retrato(f, 'ovelha_cara', (0, 0.8, 0.56), 0.42)
    f = ovelha('cordeiro', True)
    guarda_bicho(encolhe(f, 'cordeiro', 0.55, 0.62, 0.68, 0.49, 0.88, 0.86, 40, 1.0, 1.15), 'cordeiro')
    mostra(f, 'cordeiro')
