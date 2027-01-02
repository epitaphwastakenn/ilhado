from GADO_tinta import *

pelagens = {
    'cavalo': dict(pelo='ClothBrown', luz='BarkLight', sombra='Leather', perna='EyeBlack', crina='Black', focinho='Soot', casco='Soot', estrela='CharFur', meia=('TE',)),
    'cavalo_tordilho': dict(pelo='FloorTile', luz='Marble', sombra='Concrete', perna='BarkGray', crina='StoneBlockDark', focinho='MetalDark', casco='MetalDark', estrela=None, meia=()),
    'cavalo_pampa': dict(pelo='CharFur', luz='CharLace', sombra='Bone', perna='CharFur', crina='CharFur', focinho='WormSkin', casco='DeadWood', estrela=None, meia=(), malha='BarkDark')
}


def cavalo(name, coat, baby=False):
    f = Bicho(name)
    b = dict(corpo=(0, 1.22, -0.05), quadril=(0, 1.3, -0.42), peito=(0, 1.26, 0.3), pescoco=(0, 1.36, 0.56), pescoco2=(0, 1.66, 0.79), cabeca=(0, 1.93, 0.96), mandibula=(0, 1.83, 0.99), orelha=(-0.055, 2.03, 0.93), cauda=[(0, 1.42, -0.84), (0, 1.27, -0.98), (0, 1.02, -1.03), (0, 0.76, -1.03)],
        ombroF=(0.13, 1.42, 0.34), pernaF=(0.165, 0.97, 0.42), canelaF=(0.155, 0.52, 0.45), pataF=(0.15, 0.185, 0.43), dedosF=(0.15, 0.075, 0.49), pontaF=(0.15, 0.55), pernaT=(0.13, 1.24, -0.5), joelhoT=(0.185, 0.97, -0.3), canelaT=(0.155, 0.61, -0.74), pataT=(0.15, 0.2, -0.69), dedosT=(0.15, 0.075, -0.63), pontaT=(0.15, -0.57))
    esqueleto(f, b)
    f.bone('crina1', (0, 1.66, 0.55), 'pescoco')
    f.bone('crina2', (0, 1.9, 0.78), 'pescoco2')
    f.bone('topete', (0, 2.02, 0.98), 'cabeca')
    f.bone('sela', (0, 1.6, -0.03), 'corpo')
    f.bone('estriboE', (-0.27, 1.33, 0.06), 'sela', True)
    P = Place((0, 1.93, 0.96), rx(50))
    m = Argila(f, 0.0115, 0.04)
    m.on('pele', coat['pelo'])
    m.ball((0, 1.2, -0.06), (0.262, 0.3, 0.58), 'corpo', 0.1)
    m.ball((0, 1.11, -0.02), (0.235, 0.24, 0.46), 'corpo', 0.1)
    m.ball((0, 1.2, 0.34), (0.215, 0.31, 0.3), 'peito', 0.12)
    m.ball((0, 1.05, 0.44), (0.16, 0.2, 0.24), 'peito', 0.1)
    m.cone((0, 1.47, 0.34), (0, 1.455, 0.08), 0.085, 0.07, 'peito', 0.14)
    m.cone((0, 1.42, 0.05), (0, 1.45, -0.42), 0.08, 0.095, 'corpo', 0.12)
    m.ball((0, 1.3, -0.5), (0.235, 0.24, 0.34), 'quadril', 0.12)
    m.ball((0.1, 1.33, -0.58), (0.13, 0.17, 0.25), 'quadril', 0.1, rx(18), True)
    for s, e in lados:
        m.ball((s * 0.15, 1.24, 0.38), (0.085, 0.25, 0.14), 'ombroF' + e, 0.08, rx(-24))
        m.ball((s * 0.135, 1.12, 0.55), (0.085, 0.12, 0.1), 'ombroF' + e, 0.08)
        m.ball((s * 0.15, 1.02, 0.4), (0.085, 0.14, 0.13), 'pernaF' + e, 0.07, rx(20))
        m.cone((s * 0.163, 0.95, 0.43), (s * 0.155, 0.56, 0.455), 0.078, 0.044, 'pernaF' + e, 0.05)
        m.ball((s * 0.158, 0.84, 0.455), (0.062, 0.14, 0.072), 'pernaF' + e, 0.04)
        m.ball((s * 0.155, 0.52, 0.458), (0.047, 0.062, 0.05), 'canelaF' + e, 0.03)
        m.cone((s * 0.154, 0.48, 0.45), (s * 0.151, 0.22, 0.435), 0.034, 0.031, 'canelaF' + e, 0.02)
        m.cone((s * 0.154, 0.46, 0.424), (s * 0.151, 0.23, 0.408), 0.02, 0.02, 'canelaF' + e, 0.02)
        m.ball((s * 0.15, 0.19, 0.428), (0.041, 0.043, 0.046), 'pataF' + e, 0.02)
        m.cone((s * 0.15, 0.18, 0.435), (s * 0.15, 0.085, 0.485), 0.034, 0.041, 'pataF' + e, 0.015)
        m.ball((s * 0.145, 1.17, -0.52), (0.13, 0.24, 0.22), 'pernaT' + e, 0.09, rx(-14))
        m.ball((s * 0.135, 1.13, -0.7), (0.105, 0.24, 0.13), 'pernaT' + e, 0.08, rx(8))
        m.ball((s * 0.175, 1.01, -0.36), (0.085, 0.14, 0.12), 'joelhoT' + e, 0.08)
        m.cone((s * 0.175, 0.97, -0.42), (s * 0.158, 0.66, -0.69), 0.105, 0.048, 'joelhoT' + e, 0.06)
        m.ball((s * 0.15, 1.0, -0.56), (0.075, 0.14, 0.16), 'joelhoT' + e, 0.08, rx(24))
        m.cone((s * 0.135, 1.0, -0.73), (s * 0.155, 0.78, -0.69), 0.07, 0.045, 'joelhoT' + e, 0.06)
        m.cone((s * 0.16, 0.86, -0.66), (s * 0.155, 0.64, -0.775), 0.045, 0.027, 'joelhoT' + e, 0.05)
        m.ball((s * 0.155, 0.6, -0.735), (0.042, 0.07, 0.056), 'canelaT' + e, 0.03, rx(-10))
        m.cone((s * 0.154, 0.56, -0.725), (s * 0.15, 0.23, -0.69), 0.037, 0.033, 'canelaT' + e, 0.02)
        m.cone((s * 0.154, 0.55, -0.765), (s * 0.15, 0.24, -0.72), 0.021, 0.021, 'canelaT' + e, 0.02)
        m.ball((s * 0.15, 0.2, -0.694), (0.042, 0.044, 0.047), 'pataT' + e, 0.02)
        m.cone((s * 0.15, 0.19, -0.687), (s * 0.15, 0.085, -0.637), 0.035, 0.041, 'pataT' + e, 0.015)
        m.cone((s * 0.19, 0.99, -0.27), (s * 0.18, 1.06, -0.12), 0.04, 0.02, 'corpo', 0.1)
    m.cone((0, 1.2, 0.5), (0, 1.5, 0.74), 0.16, 0.11, 'pescoco', 0.14)
    m.cone((0, 1.4, 0.42), (0, 1.68, 0.68), 0.115, 0.082, 'pescoco', 0.12)
    m.cone((0, 1.5, 0.74), (0, 1.74, 0.94), 0.105, 0.083, 'pescoco2', 0.07)
    m.cone((0, 1.66, 0.66), (0, 1.9, 0.85), 0.08, 0.066, 'pescoco2', 0.07)
    m.cone((0, 1.9, 0.85), (0, 1.955, 0.94), 0.066, 0.06, 'pescoco2', 0.05)
    h = 'cabeca'
    P.ball(m, (0, -0.02, 0.06), (0.088, 0.088, 0.13), h, 0.05)
    P.ball(m, (0.042, -0.092, 0.135), (0.04, 0.098, 0.115), h, 0.04, both=True)
    P.cone(m, (0, 0.008, 0.12), (0, -0.002, 0.45), 0.062, 0.043, h, 0.05)
    P.cone(m, (0, -0.06, 0.18), (0, -0.045, 0.45), 0.055, 0.043, h, 0.05)
    P.ball(m, (0, -0.022, 0.5), (0.056, 0.056, 0.07), h, 0.04)
    P.ball(m, (0.03, 0.004, 0.52), (0.027, 0.03, 0.038), h, 0.025, both=True)
    P.ball(m, (0, -0.05, 0.545), (0.042, 0.028, 0.03), h, 0.025)
    P.cone(m, (0.066, 0.028, 0.125), (0.062, 0.0, 0.215), 0.027, 0.018, h, 0.03, both=True)
    P.ball(m, (0.061, 0.014, 0.54), (0.014, 0.02, 0.014), h, 0.01, euler(0, 30, 24), True, True)
    P.cone(m, (0.035, -0.125, 0.2), (0.02, -0.088, 0.44), 0.04, 0.03, 'mandibula', 0.03, both=True)
    P.ball(m, (0, -0.088, 0.49), (0.037, 0.026, 0.045), 'mandibula', 0.02)
    P.box(m, (0, -0.0755, 0.52), (0.08, 0.0035, 0.085), h, 0.004, None, 0.002, cut=True)
    skin = Pile()
    field = lambda c, r, rot=None: inside(brush(c, r, rot))
    if coat.get('malha'):
        spots = [((0.2, 1.3, 0.1), (0.2, 0.26, 0.3)), ((-0.22, 1.18, -0.22), (0.2, 0.24, 0.24)), ((0.12, 1.28, -0.66), (0.22, 0.28, 0.24)), ((-0.1, 1.42, -0.62), (0.2, 0.2, 0.2)), ((-0.16, 1.25, 0.42), (0.16, 0.24, 0.16)), ((0.0, 1.62, 0.76), (0.2, 0.17, 0.16)), ((0.17, 0.98, -0.36), (0.12, 0.13, 0.14))]
        m.stain('pele', coat['malha'], ragged(any_of(*[field(c, r) for c, r in spots]), 3, 0.26, 0.09))
        m.stain('pele', coat['malha'], ragged(any_of(inside(P.brush((0.1, 0.0, 0.1), (0.07, 0.16, 0.2))), inside(P.brush((-0.1, 0.0, 0.1), (0.07, 0.16, 0.2)))), 5, 0.14, 0.014))
    else:
        m.stain('pele', coat['luz'], ragged(any_of(field((0, 0.84, 0.02), (0.3, 0.13, 0.62)), inside(P.brush((0, -0.1, 0.4), (0.07, 0.08, 0.1)))), 8, 0.2, 0.03))
        m.stain('pele', coat['sombra'], ragged(any_of(field((0, 1.56, 0.0), (0.16, 0.13, 0.9)), field((0, 1.83, 0.72), (0.12, 0.24, 0.16), rx(40))), 9, 0.25, 0.03))
    if name == 'cavalo_tordilho':
        random = sorte.Random(4)
        drops = []
        for i in range(64):
            s, z, y = random.choice((-1, 1)), random.uniform(-0.84, 0.5), random.uniform(0.98, 1.44)
            drops.append(inside(brush((s * 0.22, y, z), (0.1, random.uniform(0.022, 0.036), random.uniform(0.024, 0.04)))))
        m.stain('pele', coat['luz'], any_of(*drops))
    if coat['perna'] != coat['pelo']: m.stain('pele', coat['perna'], ragged(lambda p: np.where(p[:, 2] > 0, 0.56, 0.63) - p[:, 1], 4, 0.12, 0.05))
    for leg in coat['meia']: m.stain('pele', 'CharLace', ragged(both_of(lambda p: 0.36 - p[:, 1], lambda p, s=-1 if leg[1] == 'E' else 1, z=1 if leg[0] == 'F' else -1: np.minimum(p[:, 0] * s, p[:, 2] * z)), 2, 0.08, 0.02))
    m.stain('pele', coat['focinho'], ragged(both_of(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.45, inside(P.brush((0, 0, 0.5), 0.16))), 6, 0.08, 0.012))
    if coat['estrela']: m.stain('pele', coat['estrela'], ragged(any_of(inside(P.brush((0, 0.085, 0.14), (0.032, 0.06, 0.05))), inside(P.stroke((0, 0.07, 0.17), (0.0, 0.05, 0.42), 0.02, 0.011))), 3, 0.06, 0.006))
    m.stain('pele', 'Black', inside(P.brush((0.061, 0.014, 0.535), (0.015, 0.021, 0.02)), P.brush((-0.061, 0.014, 0.535), (0.015, 0.021, 0.02)), P.brush((0, -0.0755, 0.53), (0.04, 0.005, 0.06))))
    for s, e in lados:
        for leg, z in (('F' + e, 0.55), ('T' + e, -0.57)):
            m.on('casco', coat['casco'])
            m.cone((s * 0.15, 0.078, z - 0.062), (s * 0.15, 0.006, z - 0.053), 0.043, 0.056, 'dedos' + leg, 0.01)
            m.box((s * 0.15, -0.25, z), (0.2, 0.25, 0.25), 'dedos' + leg, 0.002, None, 0.0, cut=True)
    m.fino = (P.o, 0.55)
    skin.join(m.pinta(3000 if baby else 4700, scale=170, edge=0.024, firme=('CharMouth', 'Black')))
    big = 1.28 if baby else 1.0
    olho(skin, m, P.p(0, 0.022, 0.15), P.d(1, 0.12, 0.05), 0.0265 * big, h, 'WoodDark', coat['sombra'] if not coat.get('malha') else coat['malha'], 0.42, 0.95, 0.27, -12, 1.2, blink=f)
    tone = coat.get('malha', coat['pelo'])
    orelha(skin, (0.052, 2.005, 0.935), (0.075, 2.165, 0.955), 0.04, tone, coat['sombra'] if tone != coat['sombra'] else coat['focinho'], 'orelha', (0.45, 0, 1), 0.62)
    hair = Argila(f, 0.0095, 0.05)
    hair.on('crina', coat['crina'])
    random = sorte.Random(7)
    crest = curva([(0, 1.535, 0.33), (0, 1.66, 0.52), (0, 1.81, 0.67), (0, 1.955, 0.8), (0, 2.02, 0.91)], 15)
    for i, c in enumerate(crest):
        t = i / 14
        bone = 'pescoco' if t < 0.2 else 'crina1' if t < 0.55 else 'crina2' if t < 0.93 else 'cabeca'
        if baby:
            hair.cone(c - (0, 0.02, 0), c + unit(vec(0.1 * (-1) ** i, 0.8, -0.55)) * random.uniform(0.045, 0.06), 0.034, 0.021, bone, 0.02)
            continue
        hair.ball(c, (0.028, 0.034, 0.045), bone, 0.025)
        drop = 0.3 * (0.65 + 0.35 * math.sin(math.pi * min(1, t * 1.15))) * random.uniform(0.85, 1.12)
        wide = np.interp(t, (0, 0.35, 1), (0.115, 0.108, 0.075))
        a = c + (0.018, 0.012, -0.004)
        b_ = c + (wide * 0.92, -0.085, 0.02)
        d = c + (wide * 1.12, -drop * 0.62, 0.0)
        g = c + (wide * 1.06 + random.uniform(-0.01, 0.012), -drop, -0.05 + random.uniform(-0.02, 0.02))
        low = 'crina1' if t < 0.55 else 'crina2'
        hair.cone(a, b_, 0.026, 0.03, low, 0.02)
        hair.cone(b_, d, 0.03, 0.025, low, 0.008)
        hair.cone(d, g, 0.025, 0.007, low, 0.006)
    if not baby:
        for x, z, drop in ((-0.016, 0.0, 0.17), (0.014, 0.005, 0.2), (0.0, 0.012, 0.15)):
            a, b_ = P.p(x * 0.6, 0.085, 0.01), P.p(x * 1.6, 0.1, 0.09)
            hair.cone(a, b_, 0.022, 0.022, 'topete', 0.014)
            hair.cone(b_, P.p(x * 2.2, 0.082, drop), 0.022, 0.006, 'topete', 0.006)
    skin.join(hair.pinta(420 if baby else 900, scale=110, kind='crina'))
    tail = Argila(f, 0.0105, 0.05)
    tail.on('crina', coat['crina'])
    tail.cone((0, 1.425, -0.79), (0, 1.33, -0.95), 0.036, 0.034, 'cauda1', 0.02)
    for i in range(9):
        a = math.tau * i / 9
        u = vec(math.cos(a), 0, math.sin(a))
        reach = random.uniform(0.92, 1.1) * (0.5 if baby else 1.0)
        path = curva([vec(0, 1.37, -0.9) + u * 0.016, vec(0, 1.24, -1.0) + u * 0.04, vec(0, 1.0, -1.05) + u * (0.06, 0, 0.055), vec(0, 0.74, -1.04) + u * (0.052, 0, 0.045), vec(0, 1.0 - 0.53 * reach, -1.01) + u * 0.018], 6)
        if baby: path = vec(0, 1.37, -0.9) + (path - vec(0, 1.37, -0.9)) * 0.62
        for j in range(5):
            r = (0.026, 0.034, 0.036, 0.033, 0.024, 0.006)
            tail.cone(path[j], path[j + 1], r[j], r[j + 1], ('cauda1', 'cauda2', 'cauda2', 'cauda3', 'cauda4')[j] if not baby else ('cauda1', 'cauda1', 'cauda2', 'cauda2', 'cauda3')[j], 0.008)
    skin.join(tail.pinta(320 if baby else 680, scale=110, kind='crina'))
    f.part('Corpo', skin)
    f.data['boca'] = (h, P.p(0, -0.04, 0.57))
    if not baby:
        arreio(f, m, P)
    return f


def arreio(f, m, P):
    seat = Pile()
    rows = []
    for i in range(9):
        z = 0.33 - 0.66 * i / 8
        rows.append([onto(m, (0, 1.2, z), (math.sin(a), math.cos(a), 0), 0.014, 0.6, 'pele')[0] for a in np.linspace(-1.75, 1.75, 15)])
    def manta(i, j):
        return 'ClothRed' if i < 0.13 or i > 0.87 else 'PlasterCream' if 0.25 > i or i > 0.75 else 'ClothNavy'
    seat.sheet(np.array(rows), manta, 'sela', 0.018, 60)
    c = Argila(f, 0.0105, 0.04)
    up = 0.055
    c.on('couro', 'Leather')
    c.ball((0, 1.47, 0.0), (0.155, 0.11, 0.27), 'sela', 0.03)
    for s in (-1, 1):
        c.ball((s * 0.18, 1.4, -0.02), (0.1, 0.13, 0.25), 'sela', 0.04, euler(0, 0, s * 34))
        c.ball((s * 0.258, 1.25, 0.05), (0.03, 0.17, 0.13), 'sela', 0.03, euler(0, 0, s * 8))
    c.cone((-0.11, 1.53, -0.24), (0.11, 1.53, -0.24), 0.04, 0.04, 'sela', 0.03)
    c.ball((0, 1.585, -0.262), (0.145, 0.075, 0.035), 'sela', 0.03, rx(-14))
    c.ball((0, 1.55, 0.2), (0.11, 0.09, 0.05), 'sela', 0.03, rx(14))
    c.cone((0, 1.6, 0.21), (0, 1.67, 0.235), 0.022, 0.02, 'sela', 0.012)
    c.ball((0, 1.685, 0.24), (0.04, 0.018, 0.042), 'sela', 0.008, rx(14))
    c.ball((0, 1.64, -0.02), (0.13, 0.095, 0.19), 'sela', 0.03, None, cut=True)
    c.ball((0, 1.17 - up, -0.06), (0.262, 0.318, 0.6), 'sela', 0.004, None, cut=True)
    c.stain('couro', 'RoofShingle', inside(brush((0, 1.52, -0.03), (0.13, 0.07, 0.2))))
    c.stain('couro', 'CharLeatherDark', inside(brush((0, 1.69, 0.24), (0.06, 0.03, 0.06)), brush((0, 1.66, -0.28), (0.2, 0.035, 0.08))))
    seat.join(c.pinta(950, scale=40, edge=0.0, shift=(0, up, 0)).moved(np.eye(3), (0, up, 0)))
    for z in (0.16,):
        path = [onto(m, (0, 1.15, z), (math.sin(a), math.cos(a), 0), 0.02, 0.6, 'pele')[0] for a in np.linspace(1.25, math.tau - 1.25, 15)]
        strap(seat, path, 0.06, 'CharLeatherDark', 'sela', 0.014, lambda p: vec(p[0], p[1] - 1.15, 0))
    for s, e in lados:
        bone = 'estribo' + e
        top, low = vec(s * 0.292, 1.33, 0.06), vec(s * 0.335, 0.86, 0.08)
        strap(seat, [top, mix(top, low, 0.33) + (s * 0.012, 0, 0), mix(top, low, 0.66) + (s * 0.008, 0, 0), low], 0.045, 'CharLeatherDark', bone, 0.014, lambda p, s=s: vec(s, 0, 0))
        ring = [low + vec(0.0, 0.02 - 0.075 + 0.075 * math.cos(a), 0) + vec(0, 0, 0.062 * math.sin(a)) for a in np.linspace(-2.2, 2.2, 9)]
        seat.tube(ring, [0.009] * 9, 'Brass', bone, 6)
        seat.block((low[0], low[1] - 0.105, low[2]), (0.055, 0.016, 0.115), 'CharLeatherDark', bone, 0.005)
        seat.sphere((s * 0.262, 1.38, 0.2), (0.012, 0.02, 0.02), 'Brass', 'sela', None, 4, 8)
        seat.tube([(s * 0.14, 1.53, -0.3), (s * 0.3, 1.43, -0.36)], [0.008, 0.008], 'CharLeatherDark', 'sela', 5)
    roll = vec(0, 1.585, -0.37)
    seat.tube([roll + (-0.27, -0.05, 0), roll + (-0.1, 0.0, 0), roll + (0.1, 0.0, 0), roll + (0.27, -0.05, 0)], [0.06, 0.063, 0.063, 0.06], 'ClothOlive', 'sela', 10)
    for x in (-0.14, 0.14): seat.tube([roll + (x - 0.012, -0.012, 0), roll + (x + 0.012, -0.012, 0)], [0.07, 0.07], 'CharLeatherDark', 'sela', 10)
    f.part('Sela', seat)
    rein = Pile()
    h = 'cabeca'
    def laco(z, tilt, start, stop, count, lift=0.006, center=-0.03):
        frame = P.r @ rx(tilt)
        return [onto(m, P.p(0, center, z), frame @ vec(math.sin(a), math.cos(a), 0), lift, 0.3, 'pele')[0] for a in np.linspace(start, stop, count)]
    out = lambda z: (lambda p: p - P.p(0, -0.03, z))
    strap(rein, laco(0.33, 0, 0, math.tau, 15), 0.022, 'CharLeatherDark', h, 0.008, out(0.33))
    strap(rein, laco(0.085, 6, -1.42, 1.42, 11), 0.02, 'CharLeatherDark', h, 0.008, out(0.085))
    crown = laco(0.03, -16, -1.7, 1.7, 13)
    strap(rein, crown, 0.02, 'CharLeatherDark', h, 0.008, out(0.03))
    for s, e in lados:
        side = [onto(m, P.p(0, y, z), P.d(s, 0, 0), 0.007, 0.3, 'pele')[0] for y, z in ((-0.005, 0.085), (-0.03, 0.14), (-0.045, 0.22), (-0.045, 0.33), (-0.06, 0.435))]
        side = [crown[-1 if s > 0 else 0]] + side
        strap(rein, side, 0.019, 'CharLeatherDark', h, 0.008, lambda p, s=s: P.d(s, 0, 0))
        bit = side[-1] + P.d(s * 0.004, 0, 0)
        frame = facing(P.d(s, 0, 0))
        rein.tube([bit + frame @ vec(math.cos(a) * 0.026, math.sin(a) * 0.026, 0.003) for a in np.linspace(0, math.tau, 9)], [0.005] * 9, 'Brass', h, 5)
        rein.sphere(side[4] + P.d(s * 0.005, 0, 0), 0.012, 'Brass', h, None, 3, 7)
        path = curva([bit, (s * 0.15, 1.5, 0.98), (s * 0.172, 1.48, 0.72), (s * 0.13, 1.56, 0.42), (s * 0.02, 1.625, 0.25)], 12)
        def segue(points):
            t = np.clip((bit[2] - points[:, 2]) / (bit[2] - 0.25), 0, 1)
            keys = [('cabeca', 0.0), ('pescoco2', 0.35), ('pescoco', 0.62), ('sela', 1.0)]
            table = {}
            for i, (n, at) in enumerate(keys):
                left = keys[i - 1][1] if i else -1
                right = keys[i + 1][1] if i < 3 else 2
                table[n] = np.clip(np.where(t <= at, (t - left) / (at - left), (right - t) / (right - at)), 0, 1)
            total = sum(table.values())
            return {n: v / total for n, v in table.items()}
        rein.tube(path, [0.0075] * 12, 'CharLeatherDark', segue, 5, 70, 1.0)
    f.part('Cabresto', rein)


if __name__ in ('__main__', 'escultura'):
    if 'potro' not in sys.argv:
        f = guarda_bicho(cavalo('cavalo', pelagens['cavalo']), None, 2048)
        mostra(f, 'cavalo')
        retrato(f, 'cavalo_cara', (0, 1.72, 1.1), 0.85)
        if '-uma' not in sys.argv:
            for i, name in enumerate(('cavalo_tordilho', 'cavalo_pampa')):
                g = cavalo(name, pelagens[name])
                limpa(g)
                assa(g, 'cavalo_v%d' % (i + 2), 2048, f)
                mostra(g, name, ('Sela', 'Cabresto'))
    if 'potro' in sys.argv:
        f = cavalo('potro', pelagens['cavalo'] | dict(pelo='BarkLight', luz='LogLight', sombra='ClothBrown', perna='ClothBrown', crina='BarkDark'), True)
        guarda_bicho(encolhe(f, 'potro', 0.55, 0.69, 0.615, 1.0, 0.86, 0.8, 50, 0.8, 1.15, 0.98), 'potro')
        mostra(f, 'potro')
