from GADO_tinta import *


def porco(name, baby=False):
    f = Bicho(name)
    b = dict(corpo=(0, 0.5, -0.02), quadril=(0, 0.53, -0.3), peito=(0, 0.5, 0.2), pescoco=(0, 0.53, 0.38), pescoco2=(0, 0.54, 0.46), cabeca=(0, 0.55, 0.53), mandibula=(0, 0.48, 0.58), orelha=(-0.085, 0.655, 0.53), cauda=[(0, 0.6, -0.56), (0, 0.62, -0.62), (0, 0.6, -0.66)],
        ombroF=(0.12, 0.58, 0.24), pernaF=(0.145, 0.37, 0.27), canelaF=(0.14, 0.215, 0.285), pataF=(0.14, 0.09, 0.27), dedosF=(0.14, 0.045, 0.295), pontaF=(0.14, 0.335), pernaT=(0.13, 0.5, -0.34), joelhoT=(0.165, 0.38, -0.25), canelaT=(0.145, 0.245, -0.42), pataT=(0.14, 0.095, -0.385), dedosT=(0.14, 0.045, -0.36), pontaT=(0.14, -0.32))
    esqueleto(f, b)
    P = Place((0, 0.55, 0.53), rx(22))
    m = Argila(f, 0.0085, 0.03)
    m.on('pele', 'PlasterPink')
    m.ball((0, 0.485, -0.04), (0.25, 0.25, 0.38), 'corpo', 0.06)
    m.ball((0, 0.39, -0.06), (0.222, 0.19, 0.3), 'corpo', 0.06)
    m.ball((0, 0.51, 0.21), (0.208, 0.215, 0.21), 'peito', 0.08)
    m.ball((0, 0.51, -0.32), (0.215, 0.22, 0.22), 'quadril', 0.08)
    for s, e in lados:
        m.ball((s * 0.125, 0.47, 0.25), (0.075, 0.15, 0.1), 'ombroF' + e, 0.06)
        m.cone((s * 0.14, 0.39, 0.265), (s * 0.14, 0.235, 0.283), 0.074, 0.044, 'pernaF' + e, 0.05)
        m.cone((s * 0.14, 0.215, 0.285), (s * 0.14, 0.1, 0.272), 0.041, 0.034, 'canelaF' + e, 0.02)
        m.cone((s * 0.14, 0.09, 0.27), (s * 0.14, 0.055, 0.29), 0.035, 0.036, 'pataF' + e, 0.01)
        m.ball((s * 0.135, 0.46, -0.35), (0.09, 0.15, 0.125), 'pernaT' + e, 0.06, rx(-10))
        m.ball((s * 0.15, 0.38, -0.3), (0.072, 0.1, 0.1), 'joelhoT' + e, 0.06)
        m.cone((s * 0.15, 0.36, -0.33), (s * 0.145, 0.25, -0.405), 0.075, 0.042, 'joelhoT' + e, 0.05)
        m.cone((s * 0.145, 0.24, -0.413), (s * 0.14, 0.11, -0.387), 0.039, 0.034, 'canelaT' + e, 0.02)
        m.cone((s * 0.14, 0.095, -0.383), (s * 0.14, 0.055, -0.36), 0.035, 0.036, 'pataT' + e, 0.01)
    m.cone((0, 0.53, 0.33), (0, 0.55, 0.47), 0.175, 0.14, 'pescoco', 0.08)
    m.ball((0, 0.45, 0.45), (0.11, 0.09, 0.11), 'pescoco2', 0.07)
    h = 'cabeca'
    P.ball(m, (0, 0.03, 0.03), (0.118, 0.115, 0.12), h, 0.05)
    P.ball(m, (0.07, -0.045, 0.05), (0.062, 0.07, 0.075), h, 0.04, both=True)
    P.cone(m, (0, -0.01, 0.1), (0, -0.022, 0.255), 0.082, 0.06, h, 0.06)
    P.cone(m, (0, -0.02, 0.245), (0, -0.02, 0.28), 0.068, 0.068, h, 0.01)
    P.box(m, (0, -0.02, 0.385), (0.12, 0.12, 0.085), h, 0.008, rx(-6), 0.0, cut=True)
    for x in (0.025,): P.ball(m, (x, -0.018, 0.3), (0.0135, 0.022, 0.022), h, 0.004, None, True, True)
    P.cone(m, (0.035, -0.085, 0.07), (0.018, -0.08, 0.2), 0.045, 0.03, 'mandibula', 0.03, both=True)
    m.stain('pele', 'PlasterPeach', ragged(inside(brush((0, 0.27, -0.03), (0.2, 0.08, 0.36)), P.brush((0, -0.1, 0.12), (0.09, 0.05, 0.12))), 4, 0.14, 0.015))
    m.stain('pele', 'WormSkin', ragged(inside(brush((0, 0.74, 0.1), (0.05, 0.07, 0.4))), 8, 0.05, 0.02))
    spots = [((0.16, 0.6, -0.14), (0.11, 0.13, 0.12)), ((-0.17, 0.5, 0.12), (0.09, 0.11, 0.1)), ((-0.1, 0.66, -0.36), (0.12, 0.1, 0.12))]
    m.stain('pele', 'BarkGray', ragged(any_of(*[inside(brush(c, r)) for c, r in spots], inside(P.brush((0.1, 0.05, 0.07), (0.05, 0.07, 0.07)))), 9, 0.14, 0.025))
    m.stain('pele', 'WormSkin', ragged(both_of(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.262, inside(P.brush((0, -0.02, 0.28), 0.1))), 2, 0.1, 0.002))
    m.stain('pele', 'CharMouth', inside(P.brush((0.025, -0.018, 0.297), (0.015, 0.0235, 0.022)), P.brush((-0.025, -0.018, 0.297), (0.015, 0.0235, 0.022)), P.brush((0, -0.074, 0.18), (0.075, 0.0045, 0.085))))
    if not baby: m.stain('pele', 'Mud', ragged(any_of(lambda p: 0.115 - p[:, 1], inside(brush((0.1, 0.3, -0.25), (0.12, 0.06, 0.14)), brush((-0.12, 0.3, 0.12), (0.1, 0.05, 0.14)))), 7, 0.09, 0.035))
    for s, e in lados:
        for leg, z in (('F' + e, 0.335), ('T' + e, -0.32)):
            m.on('casco', 'AshBark')
            for u in (-1, 1):
                m.cone((s * 0.14 + u * 0.014, 0.048, z - 0.05), (s * 0.14 + u * 0.019, 0.003, z - 0.042), 0.023, 0.026, 'dedos' + leg, 0.003)
                m.cone((s * 0.14 + u * 0.019, 0.003, z - 0.042), (s * 0.14 + u * 0.014, 0.0, z - 0.012), 0.025, 0.014, 'dedos' + leg, 0.004)
            m.box((s * 0.14, -0.25, z), (0.15, 0.25, 0.2), 'dedos' + leg, 0.002, None, 0.0, cut=True)
    m.fino = (P.o, 0.32)
    skin = m.pinta(3200 if baby else 5000, scale=210, edge=0.014, streak=0.16, soft=0.003)
    olho(skin, m, P.p(0, 0.055, 0.105), P.d(1, 0.2, 0.42), 0.0165 * (1.35 if baby else 1.0), h, 'WoodDark', 'WormSkin', 0.4, 1.0, 0.3, 4, 1.1, blink=f)
    orelha(skin, (0.075, 0.66, 0.535), (0.135, 0.645, 0.7), 0.07, 'PlasterPink', 'WormSkin', 'orelha', (0.25, -1, 0.1), 0.45, 0.012, 7, (0.0, -0.055, 0), (0.55, 0.9, 1.0, 0.85, 0.5, 0.08))
    spiral = [(0, 0.585, -0.5), (0, 0.6, -0.545)]
    for i in range(13):
        a = i * 0.62
        spiral.append((0.034 * math.sin(a), 0.632 - 0.034 * math.cos(a), -0.565 - 0.0062 * i))
    spiral = np.array(spiral)
    n = len(spiral)
    def segue(points):
        t = np.clip((-points[:, 2] - 0.545) / 0.09, 0, 1)
        return {'cauda1': np.clip(1 - 2 * t, 0, 1), 'cauda2': 1 - np.abs(2 * t - 1), 'cauda3': np.clip(2 * t - 1, 0, 1)}
    skin.tube(spiral, [0.022, 0.017] + [0.0135 - 0.0006 * i for i in range(12)] + [0.003], 'PlasterPink', segue, 7)
    f.part('Corpo', skin)
    f.data['boca'] = (h, P.p(0, -0.06, 0.3))
    return f


if __name__ in ('__main__', 'escultura'):
    f = guarda_bicho(porco('porco'))
    mostra(f)
    retrato(f, 'porco_cara', (0, 0.52, 0.66), 0.5)
    f = porco('leitao', True)
    guarda_bicho(encolhe(f, 'leitao', 0.42, 0.44, 0.5, 0.5, 0.86, 0.82, 22, 1.1, 1.05), 'leitao')
    mostra(f, 'leitao')
