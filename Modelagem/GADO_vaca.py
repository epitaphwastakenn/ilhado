from GADO_tinta import *


def vaca(name, baby=False):
    f = Bicho(name)
    b = dict(corpo=(0, 1.05, -0.05), quadril=(0, 1.14, -0.48), peito=(0, 1.06, 0.34), pescoco=(0, 1.14, 0.66), pescoco2=(0, 1.22, 0.86), cabeca=(0, 1.36, 1.05), mandibula=(0, 1.25, 1.1), orelha=(-0.115, 1.385, 1.03), cauda=[(0, 1.37, -0.9), (0, 1.2, -1.0), (0, 0.95, -1.01), (0, 0.7, -1.0)],
        ombroF=(0.17, 1.24, 0.4), pernaF=(0.2, 0.78, 0.44), canelaF=(0.185, 0.42, 0.47), pataF=(0.18, 0.15, 0.45), dedosF=(0.18, 0.07, 0.5), pontaF=(0.18, 0.56), pernaT=(0.19, 1.1, -0.56), joelhoT=(0.235, 0.82, -0.4), canelaT=(0.2, 0.51, -0.79), pataT=(0.19, 0.165, -0.74), dedosT=(0.19, 0.07, -0.69), pontaT=(0.19, -0.63))
    esqueleto(f, b)
    f.bone('ubere', (0, 0.74, -0.46), 'quadril')
    f.bone('sino', (0, 1.0, 0.97), 'pescoco2')
    P = Place((0, 1.36, 1.05), rx(44), 1.0)
    m = Argila(f, 0.0135, 0.05)
    m.on('pele', 'CharLace')
    m.ball((0, 0.98, -0.1), (0.35, 0.37, 0.62), 'corpo', 0.1)
    m.ball((0, 0.9, -0.12), (0.335, 0.3, 0.5), 'corpo', 0.1)
    m.ball((0, 1.0, 0.36), (0.27, 0.35, 0.34), 'peito', 0.14)
    m.ball((0, 0.8, 0.52), (0.17, 0.2, 0.22), 'peito', 0.1)
    m.cone((0, 1.33, 0.36), (0, 1.315, 0.0), 0.085, 0.075, 'peito', 0.16)
    m.cone((0, 1.315, 0.0), (0, 1.33, -0.55), 0.075, 0.085, 'corpo', 0.16)
    m.cone((0, 1.33, -0.55), (0, 1.34, -0.84), 0.08, 0.05, 'quadril', 0.14)
    m.ball((0, 1.12, -0.58), (0.27, 0.27, 0.33), 'quadril', 0.14)
    m.ball((0.235, 1.285, -0.48), (0.05, 0.055, 0.07), 'quadril', 0.13, None, True)
    m.ball((0.11, 1.25, -0.84), (0.05, 0.06, 0.06), 'quadril', 0.1, None, True)
    for s, e in lados:
        m.ball((s * 0.2, 1.02, 0.42), (0.1, 0.27, 0.15), 'ombroF' + e, 0.1, rx(-16))
        m.ball((s * 0.19, 0.84, 0.46), (0.1, 0.15, 0.13), 'pernaF' + e, 0.08)
        m.cone((s * 0.2, 0.78, 0.45), (s * 0.186, 0.46, 0.472), 0.088, 0.053, 'pernaF' + e, 0.06)
        m.ball((s * 0.185, 0.42, 0.478), (0.058, 0.066, 0.058), 'canelaF' + e, 0.03)
        m.cone((s * 0.184, 0.39, 0.468), (s * 0.18, 0.18, 0.452), 0.043, 0.039, 'canelaF' + e, 0.02)
        m.ball((s * 0.18, 0.155, 0.448), (0.051, 0.047, 0.052), 'pataF' + e, 0.02)
        m.cone((s * 0.18, 0.145, 0.455), (s * 0.18, 0.085, 0.495), 0.043, 0.048, 'pataF' + e, 0.015)
        m.ball((s * 0.19, 1.02, -0.58), (0.135, 0.27, 0.23), 'pernaT' + e, 0.1, rx(-12))
        m.ball((s * 0.15, 1.02, -0.76), (0.11, 0.25, 0.12), 'pernaT' + e, 0.09, rx(6))
        m.ball((s * 0.225, 0.85, -0.44), (0.09, 0.15, 0.13), 'joelhoT' + e, 0.09)
        m.ball((s * 0.19, 0.84, -0.62), (0.085, 0.15, 0.15), 'joelhoT' + e, 0.09, rx(20))
        m.cone((s * 0.215, 0.8, -0.52), (s * 0.2, 0.56, -0.73), 0.11, 0.06, 'joelhoT' + e, 0.07)
        m.cone((s * 0.2, 0.72, -0.72), (s * 0.198, 0.535, -0.83), 0.045, 0.032, 'joelhoT' + e, 0.05)
        m.ball((s * 0.198, 0.5, -0.785), (0.051, 0.078, 0.062), 'canelaT' + e, 0.03, rx(-8))
        m.cone((s * 0.196, 0.46, -0.778), (s * 0.19, 0.2, -0.745), 0.045, 0.041, 'canelaT' + e, 0.02)
        m.ball((s * 0.19, 0.17, -0.745), (0.052, 0.048, 0.053), 'pataT' + e, 0.02)
        m.cone((s * 0.19, 0.155, -0.735), (s * 0.19, 0.085, -0.69), 0.044, 0.048, 'pataT' + e, 0.015)
        m.cone((s * 0.24, 0.84, -0.34), (s * 0.28, 0.9, -0.12), 0.05, 0.03, 'corpo', 0.12)
    m.cone((0, 1.08, 0.5), (0, 1.2, 0.82), 0.215, 0.15, 'pescoco', 0.14)
    m.cone((0, 1.26, 0.4), (0, 1.34, 0.82), 0.1, 0.085, 'pescoco', 0.14)
    m.cone((0, 1.19, 0.82), (0, 1.3, 1.0), 0.148, 0.122, 'pescoco2', 0.1)
    for i, (x, y, z) in enumerate(((0, 0.7, 0.62), (0, 0.76, 0.76), (0, 0.9, 0.87))): m.ball((x, y, z), (0.034, 0.1, 0.1), 'peito' if i < 1 else 'pescoco' if i < 2 else 'pescoco2', 0.1)
    h = 'cabeca'
    P.ball(m, (0, 0.0, 0.05), (0.118, 0.095, 0.14), h, 0.05)
    P.ball(m, (0, 0.06, -0.03), (0.085, 0.055, 0.07), h, 0.05)
    P.ball(m, (0.06, -0.085, 0.12), (0.048, 0.085, 0.12), h, 0.05, both=True)
    P.cone(m, (0, -0.005, 0.12), (0, -0.01, 0.38), 0.092, 0.068, h, 0.06)
    P.cone(m, (0, -0.06, 0.18), (0, -0.045, 0.38), 0.072, 0.064, h, 0.05)
    P.ball(m, (0, -0.02, 0.435), (0.091, 0.064, 0.066), h, 0.045)
    P.ball(m, (0.056, 0.008, 0.455), (0.034, 0.034, 0.034), h, 0.025, both=True)
    P.ball(m, (0.062, 0.016, 0.486), (0.018, 0.016, 0.016), h, 0.008, euler(0, 30, -28), True, True)
    P.cone(m, (0.088, 0.035, 0.13), (0.08, 0.01, 0.23), 0.035, 0.024, h, 0.04, both=True)
    P.cone(m, (0.05, -0.12, 0.18), (0.026, -0.085, 0.4), 0.048, 0.038, 'mandibula', 0.04, both=True)
    P.ball(m, (0, -0.088, 0.425), (0.056, 0.03, 0.05), 'mandibula', 0.03)
    P.box(m, (0, -0.072, 0.47), (0.12, 0.004, 0.09), h, 0.004, None, 0.002, cut=True)
    m.cone((0.085, 1.475, 1.01), (0.1, 1.49, 1.005), 0.042, 0.036, h, 0.03, True)
    if not baby:
        m.on('ubere', 'WormSkin', 0.03)
        m.ball((0, 0.7, -0.45), (0.165, 0.125, 0.19), 'ubere', 0.05)
        m.ball((0.07, 0.66, -0.4), (0.085, 0.085, 0.09), 'ubere', 0.04, None, True)
        m.ball((0.07, 0.66, -0.52), (0.085, 0.085, 0.09), 'ubere', 0.04, None, True)
        for x in (-0.072, 0.072):
            for z in (-0.375, -0.535): m.cone((x, 0.6, z), (x * 1.08, 0.535, z), 0.023, 0.017, 'ubere', 0.015)
    spots = [((0.3, 1.15, -0.02), (0.22, 0.32, 0.27)), ((-0.32, 1.02, -0.2), (0.22, 0.3, 0.3)), ((-0.12, 1.32, 0.3), (0.28, 0.2, 0.2)), ((0.22, 1.2, -0.78), (0.22, 0.28, 0.2)), ((-0.16, 1.28, -0.72), (0.18, 0.16, 0.2)), ((0.22, 0.95, 0.5), (0.14, 0.2, 0.13)), ((0.0, 1.24, 0.82), (0.26, 0.3, 0.15)), ((-0.24, 0.84, -0.42), (0.1, 0.13, 0.12))]
    m.stain('pele', 'Black', ragged(any_of(*[inside(brush(c, r)) for c, r in spots]), 12, 0.34, 0.06))
    m.stain('pele', 'Black', ragged(any_of(*[inside(P.brush((s * 0.115, 0.0, 0.1), (0.085, 0.14, 0.2))) for s in (-1, 1)], inside(P.brush((0, -0.03, -0.06), (0.2, 0.2, 0.1)))), 4, 0.16, 0.016))
    m.stain('pele', 'WormSkin', ragged(both_of(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.395, inside(P.brush((0, 0, 0.45), 0.17))), 6, 0.1, 0.01))
    m.stain('pele', 'CharMouth', inside(P.brush((0.062, 0.016, 0.48), (0.021, 0.019, 0.022)), P.brush((-0.062, 0.016, 0.48), (0.021, 0.019, 0.022)), P.brush((0, -0.072, 0.44), (0.075, 0.005, 0.075))))
    for s, e in lados:
        for leg, x, z in (('F' + e, 0.18, 0.56), ('T' + e, 0.19, -0.63)):
            m.on('casco', 'DeadWood')
            for u in (-1, 1):
                m.cone((s * x + u * 0.02, 0.075, z - 0.075), (s * x + u * 0.028, 0.004, z - 0.062), 0.034, 0.038, 'dedos' + leg, 0.004)
                m.cone((s * x + u * 0.028, 0.004, z - 0.062), (s * x + u * 0.02, 0.0, z - 0.02), 0.037, 0.022, 'dedos' + leg, 0.006)
            m.box((s * x, -0.25, z), (0.2, 0.25, 0.25), 'dedos' + leg, 0.002, None, 0.0, cut=True)
    m.fino = (P.o, 0.55)
    skin = m.pinta(3200 if baby else 4700, scale=150, edge=0.022)
    big = 1.25 if baby else 1.0
    olho(skin, m, P.p(0, 0.03, 0.135), P.d(1, 0.16, 0.12), 0.031 * big, h, 'WoodDark', 'Black', 0.42, 0.95, 0.27, -10, 1.18, blink=f)
    orelha(skin, (0.1, 1.41, 1.02), (0.3, 1.4, 0.985), 0.062, 'Black', 'WormSkin', 'orelha', (0.12, -0.25, 1), 0.6, 0.014, 6, (0, -0.045, 0), (0.45, 0.9, 1.0, 0.85, 0.5, 0.08))
    if not baby:
        for s in (-1, 1):
            path = curva([(s * 0.08, 1.47, 1.008), (s * 0.155, 1.52, 1.01), (s * 0.205, 1.585, 1.045), (s * 0.19, 1.655, 1.085)], 7)
            skin.tube(path, [0.034, 0.033, 0.031, 0.027, 0.021, 0.014, 0.003], lambda p: 'BirchMark' if p[1] > 1.605 else 'OldBone', h, 8, 80)
    hair = Argila(f, 0.0105)
    hair.on('topo', 'CharLace')
    random = sorte.Random(3)
    for i in range(6):
        x = (i - 2.5) * 0.026
        a = P.p(x * 0.8, 0.1, -0.055)
        hair.cone(a, P.p(x * 1.2, 0.125, 0.0), 0.024, 0.025, h, 0.016)
        hair.cone(P.p(x * 1.2, 0.125, 0.0), P.p(x * 1.5 + 0.01, 0.1, random.uniform(0.06, 0.1)), 0.024, 0.008, h, 0.006)
    skin.join(hair.pinta(280, scale=150, kind='crina'))
    tail = Argila(f, 0.0095)
    tail.on('rabo', 'CharLace')
    line = curva([(0, 1.36, -0.85), (0, 1.32, -0.965), (0, 1.16, -1.01), (0, 0.9, -1.01), (0, 0.72, -1.0)], 8)
    for i in range(7): tail.cone(line[i], line[i + 1], 0.036 - 0.0032 * i, 0.033 - 0.0032 * i, 'cauda1' if i < 2 else 'cauda2' if i < 5 else 'cauda3', 0.01)
    for i in range(6):
        a = math.tau * i / 6
        u = vec(math.cos(a), 0, math.sin(a))
        size = 0.6 if baby else 1.0
        path = [vec(0, 0.74, -1.0) + u * 0.006, vec(0, 0.74 - 0.1 * size, -1.0) + u * 0.028, vec(0, 0.74 - 0.2 * size, -1.0) + u * 0.026, vec(0, 0.74 - random.uniform(0.28, 0.33) * size, -0.995) + u * 0.006]
        for j in range(3): tail.cone(path[j], path[j + 1], (0.017, 0.026, 0.022)[j], (0.026, 0.022, 0.005)[j], 'cauda4', 0.006)
    tail.stain('rabo', 'Black', lambda p: 0.7 - p[:, 1])
    skin.join(tail.pinta(400, scale=150))
    if not baby:
        ring = []
        frame = facing((0, 0.3, 1))
        c = vec(0, 1.22, 0.9)
        loop = [onto(m, c, frame @ vec(math.sin(a), math.cos(a), 0), 0.008, 0.6, 'pele')[0] for a in np.concatenate([np.linspace(0, 2.5, 8), np.linspace(2.72, math.tau - 2.72, 7), np.linspace(math.tau - 2.5, math.tau, 8)])]
        strap(skin, loop, 0.045, 'Leather', 'pescoco2', 0.014, lambda p: p - c)
        low = loop[11]
        top = low + vec(0, -0.02, 0.012)
        skin.tube([top + (-0.022, 0, 0), top + (-0.022, -0.035, 0), top + (0.022, -0.035, 0), top + (0.022, 0, 0)], [0.006] * 4, 'BrassDark', 'sino', 5)
        rows, sides = [(-0.035, 0.022), (-0.045, 0.045), (-0.1, 0.053), (-0.15, 0.068), (-0.158, 0.071), (-0.157, 0.058), (-0.12, 0.046), (-0.06, 0.036)], 12
        points = [top + vec(math.cos(q * math.tau / sides) * r, y, math.sin(q * math.tau / sides) * r) for y, r in rows for q in range(sides)] + [top + vec(0, -0.033, 0), top + vec(0, -0.058, 0)]
        faces = []
        for i in range(len(rows) - 1):
            for q in range(sides):
                a, b_, c_, d = i * sides + q, i * sides + (q + 1) % sides, (i + 1) * sides + q, (i + 1) * sides + (q + 1) % sides
                faces += [(a, b_, d), (a, d, c_)]
        last = (len(rows) - 1) * sides
        for q in range(sides): faces += [(len(points) - 2, (q + 1) % sides, q), (len(points) - 1, last + q, last + (q + 1) % sides)]
        skin.raw(points, faces, lambda p: 'BrassDark' if p[1] < top[1] - 0.14 else 'Brass', 'sino', 45)
        skin.tube([top + (0, -0.06, 0), top + (0, -0.15, 0)], [0.006, 0.006], 'BrassDark', 'sino', 5)
        skin.sphere(top + (0, -0.16, 0), 0.017, 'BrassDark', 'sino', None, 4, 8)
    f.part('Corpo', skin)
    f.data['boca'] = (h, P.p(0, -0.05, 0.49))
    return f


if __name__ in ('__main__', 'escultura'):
    only = [a for a in sys.argv if a in ('vaca', 'bezerro')]
    if not only or 'vaca' in only:
        f = guarda_bicho(vaca('vaca'))
        mostra(f)
        retrato(f, 'vaca_cara', (0, 1.25, 1.2), 0.95)
    if not only or 'bezerro' in only:
        f = vaca('bezerro', True)
        guarda_bicho(encolhe(f, 'bezerro', 0.55, 0.66, 0.64, 0.9, 0.9, 0.84, 44, 0.9, 1.15), 'bezerro')
        mostra(f, 'bezerro')
