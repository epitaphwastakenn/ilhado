from FAUNA_kit import *

f = Bicho('tamandua')
f.quadrupede((0, 0.45, 0), (0, 0.45, -0.18), (0, 0.46, 0.14), (0, 0.48, 0.32), (0, 0.49, 0.45), (0, 0.45, 0.52), (0.047, 0.53, 0.46), [(0, 0.47, -0.42), (0, 0.45, -0.66), (0, 0.41, -0.9)],
    ((0.11, 0.42, 0.23), (0.14, 0.25, 0.165), (0.14, 0.075, 0.225), (0.14, 0, 0.235)), ((0.1, 0.4, -0.28), (0.13, 0.25, -0.19), (0.125, 0.08, -0.32), (0.125, 0, -0.28)))
f.bone('lingua', (0, 0.405, 0.845), 'cabeca')
gray, smoke, ink, chalk = (118, 100, 84), (70, 58, 52), (28, 23, 24), (236, 226, 206)
head = (0, 0.46, 0.62)
zoom = [((0, 0.48, 0.55), 0.8, 0.22)]


def make(f):
    m = f.massa(0.0085, 0.032)
    m.ball((0, 0.45, 0.13), (0.135, 0.155, 0.22), 'peito', 0.06)
    m.ball((0, 0.44, -0.07), (0.135, 0.15, 0.25), 'corpo', 0.07)
    m.ball((0, 0.44, -0.26), (0.125, 0.145, 0.18), 'quadril', 0.06)
    m.chain([(0, 0.48, 0.24), (0, 0.49, 0.36), (0, 0.5, 0.46)], [0.118, 0.086, 0.058], ['pescoco', 'pescoco'], 0.06)
    line_ = np.linspace(0.36, -0.42, 13)
    crina(m, [(0, np.interp(z, [-0.42, -0.3, 0.1, 0.36], [0.545, 0.585, 0.612, 0.575]) - 0.014, z) for z in line_], [0.045] * 13, ['pescoco' if z > 0.25 else 'peito' if z > 0.02 else 'corpo' if z > -0.15 else 'quadril' for z in line_], 0.03)
    c = 'cabeca'
    m.ball((0, 0.5, 0.49), (0.054, 0.053, 0.08), c, 0.03)
    m.chain([(0, 0.494, 0.52), (0, 0.463, 0.67), (0, 0.418, 0.85)], [0.046, 0.032, 0.0185], c, 0.03)
    m.ball((0, 0.418, 0.863), (0.0185, 0.0165, 0.012), c, 0.008)
    m.ball((0.044, 0.5, 0.545), (0.0105, 0.01, 0.0115), c, 0.006, None, True, True)
    m.cone((0.04, 0.53, 0.465), (0.062, 0.557, 0.452), 0.02, 0.0155, 'orelhaD', 0.012, True)
    m.ball((0.065, 0.554, 0.47), (0.011, 0.014, 0.012), 'orelhaD', 0.005, None, True, True)
    m.cone((0.1, 0.43, 0.23), (0.14, 0.26, 0.17), 0.088, 0.062, 'pernaFD', 0.05, True)
    m.cone((0.14, 0.25, 0.165), (0.14, 0.085, 0.215), 0.06, 0.05, 'canelaFD', 0.03, True)
    m.ball((0.14, 0.05, 0.235), (0.046, 0.05, 0.052), 'pataFD', 0.02, None, True)
    m.cone((0.095, 0.41, -0.28), (0.13, 0.26, -0.2), 0.1, 0.066, 'pernaTD', 0.05, True)
    m.cone((0.13, 0.25, -0.19), (0.125, 0.09, -0.305), 0.058, 0.042, 'canelaTD', 0.03, True)
    m.cone((0.125, 0.065, -0.325), (0.125, 0.03, -0.25), 0.042, 0.034, 'pataTD', 0.02, True)
    m.chain([(0, 0.47, -0.36), (0, 0.47, -0.5), (0, 0.45, -0.68), (0, 0.42, -0.9), (0, 0.37, -1.16)], [0.075, 0.062, 0.056, 0.05, 0.016], ['cauda1', 'cauda1', 'cauda2', 'cauda3'], 0.05)
    random = np.random.default_rng(4)
    for i, z in enumerate(np.linspace(-0.46, -1.1, 20)):
        bone = 'cauda1' if z > -0.66 else 'cauda2' if z > -0.9 else 'cauda3'
        y = np.interp(z, [-1.16, -0.9, -0.5], [0.37, 0.42, 0.47])
        u = (-0.46 - z) / 0.64
        long = (0.13 + 0.16 * math.sin(math.pi * min(1, u * 0.85 + 0.12))) * random.uniform(0.88, 1.1)
        m.cone((0, y, z), (0, y - long, z - 0.075), 0.046, 0.0125, bone, 0.035)
        m.cone((0, y, z), (0, y + long * 0.42, z - 0.08), 0.045, 0.012, bone, 0.035)
    body = f.malha(m, 5300, zoom)

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        down = 0.5 * grain(p * (1, 0.14, 0.6), 150, 3) + 0.5 * grain(p * (1, 0.12, 0.5), 340, 8)
        tail = ramp(-0.4, -0.5, z)
        hair = fios(p, 170, 3, 0.3) * (1 - tail) + down * tail
        out = tinge(flat(p, gray), smoke, np.clip(ramp(0.3, 0.7, grain(p * (1, 0.5, 0.4), 16, 5)) * 0.5 + tail * 0.65, 0, 1))
        mane = ramp(0.03, 0.012, ax) * ramp(0.56, 0.59, y)
        out = tinge(out, ink, mane * 0.55)
        slope = (y - 0.47) - (0.36 - z) * 0.42
        width = 0.088 * ramp(-0.16, 0.34, z) + 0.004
        reach = ramp(-0.2, -0.14, z) * ramp(0.47, 0.43, z)
        band = ramp(width + 0.006, width - 0.006, np.abs(slope + 0.06 - 0.02 * ramp(0.1, 0.4, z)))
        rim = ramp(width + 0.03, width + 0.018, np.abs(slope + 0.06 - 0.02 * ramp(0.1, 0.4, z)))
        chest = ramp(0.44, 0.38, y) * ramp(0.16, 0.24, z) * ramp(0.1, 0.07, ax)
        arm = (ax > 0.06) * (z > 0.05) * (z < 0.34) * ramp(0.4, 0.34, y)
        out = tinge(out, chalk, rim * reach * (1 - arm) * 0.95)
        out = tinge(out, ink, np.clip(band * reach + chest, 0, 1) * (1 - arm) * 0.95)
        out = tinge(out, chalk, arm * 0.92)
        out = tinge(out, ink, arm * np.clip(line(y - 0.125, 0.021) + ramp(0.07, 0.05, y) + line(y - 0.285, 0.01) * 0.5, 0, 1))
        hind = (z < -0.1) * (z > -0.42) * ramp(0.26, 0.16, y) * (ax > 0.05)
        out = tinge(out, ink, hind * 0.85)
        face = ramp(0.5, 0.58, z)
        out = tinge(out, (146, 126, 106), face * 0.6)
        out = tinge(out, (66, 50, 46), ramp(0.74, 0.85, z) * 0.85)
        out = tinge(out, (22, 16, 18), ramp(0.855, 0.862, z))
        out = tinge(out, (22, 16, 16), ramp(0.0165, 0.013, np.linalg.norm(np.stack([(ax - 0.042) * 0.6, y - 0.5, z - 0.546], axis=1), axis=1)))
        out = tinge(out, (34, 20, 20), line(y - 0.403 - (0.86 - z) * 0.24, 0.0016) * (z > 0.8))
        out = tinge(out, (60, 44, 40), (ax > 0.045) * (y > 0.535) * (z > 0.44) * (z < 0.49) * ramp(0.1, 0.5, n[:, 2]))
        out = tinge(out, (188, 166, 140), tail * ramp(0.62, 0.9, hair) * 0.55)
        quiet = ramp(0.58, 0.66, z)
        return out * (1 + (hair - 0.5) * (0.85 - 0.6 * quiet))[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    extra = Pile()
    extra.tube([(0, 0.408, 0.85), (0, 0.416, 0.8), (0, 0.436, 0.72), (0, 0.455, 0.62)], [0.0042, 0.0042, 0.0036, 0.0016], 'White', 'lingua', 6)
    f.layer(extra, lambda p, n: tinge(flat(p, (224, 96, 110)), (250, 190, 190), ramp(0.3, 0.9, n[:, 1]) * 0.5), 2, 0.0)
    jaw = Pile().sphere((0, 0.418, 0.76), (0.0125, 0.0065, 0.1), 'White', 'mandibula', euler(14), 5, 8)
    f.layer(jaw, lambda p, n: flat(p, (62, 46, 42)), 1, 0.5)
    claws = Pile()
    for s, e in lados:
        for k, big in enumerate((0.7, 1.0, 1.15, 0.6)):
            x = s * (0.14 + (k - 1.5) * 0.024)
            claws.tube([(x, 0.035, 0.27), (x, 0.022, 0.295 + 0.008 * big), (x - s * 0.006, 0.0085, 0.282), (x - s * 0.013, 0.0055, 0.262 - 0.016 * big)], [0.0105 * big ** 0.5, 0.0095 * big ** 0.5, 0.0068, 0.0016], 'White', 'pataF' + e, 5)
        for k in range(4): ponta(claws, (s * (0.125 + (k - 1.5) * 0.016), 0.024, -0.222), (s * (0.125 + (k - 1.5) * 0.019), 0.006, -0.196), 0.0078, 'pataT' + e, 4)
    f.layer(claws, lambda p, n: tinge(flat(p, (212, 196, 160)), (110, 92, 72), ramp(0.02, 0.035, p[:, 1]) * 0.6), 1.2, 0.4)
    f.olho((0.0405, 0.5, 0.5455), 0.0095, (1, 0.1, 0.55), ((64, 38, 24), (28, 18, 14)), 0.5, (26, 18, 16), (120, 102, 86), open_=118, share=0.9, shine=0.3)


f.esculpe(make)


def rabo(t, k=1.0, lift=0):
    return dict(cauda1=(lift, 6 * k * onda(t), 0), cauda2=(lift * 0.3, 9 * k * onda(t, 1, -0.12), 3 * k * onda(t)), cauda3=(lift * 0.3, 11 * k * onda(t, 1, -0.24), 5 * k * onda(t, 1, -0.1)))


def parado(t):
    b, s = onda(t, 2), onda(t)
    sniff = onda(t, 9) * (0.2 < t < 0.5)
    return Pose((0.006 * s, -0.006 + 0.003 * b, 0), {**rabo(t), **piscada(f, t, (0.15, 0.6), 0.03), 'peito': (-0.8 * b, 0, 0), 'pescoco': (6 + 6 * onda(t, 1, 0.1), 15 * s, 0), 'cabeca': (4 + 2.5 * sniff, 12 * onda(t, 1, 0.08), 0), 'orelhaE': (0, 16 * max(0, onda(t, 3)), 0), 'orelhaD': (0, -16 * max(0, onda(t, 4)), 0), 'lingua': (172 * (0.3 < t < 0.33 or 0.4 < t < 0.43), 0, 0)})


f.clip('parado', 4.5, [parado(i / 63) for i in range(63)], True)
andadura(f, 1.0, 5.0, 0.64, 1.6, dict(pescoco=(14, 0, 0), cabeca=(4, 0, 0)), sway=5, drop=0.014, bob=0.012, tail=6, nod=3, gallop=11, spring=0.04, high=0.1, lift=0.055, rush_duty=0.33, tails=3, fold=34, perk=10)
formiga = Pose((0, -0.07, 0.02), dict(corpo=(6, 0, 0), peito=(6, 0, 0), pescoco=(30, 0, 0), cabeca=(0, 0, 0)), dict(FE=(-0.02, 0, 0.06), FD=(0.02, 0, -0.02)))


def comer(t):
    beat = (t * 12) % 1
    lick = 1.0 if beat < 0.5 and not 0.42 < t < 0.56 else 0.0
    dig = max(0, math.sin(math.pi * (t - 0.42) / 0.14)) * abs(onda(t, 14)) if 0.42 < t < 0.56 else 0
    pose = com(formiga, pescoco=(30 + 2 * onda(t, 3), 7 * onda(t), 0), cabeca=(0 + 2 * onda(t, 12), 5 * onda(t, 2), 0), lingua=((168 + 14 * onda(t, 5)) * lick, 0, 0), **rabo(t, 0.7, 12), **piscada(f, t, (0.3, 0.8), 0.03, 0.25))
    pose.feet['FD'] = vec(*pose.feet['FD']) + (0, 0.1 * dig, 0.12 * dig)
    return pose


eats = [comer(i / 90) for i in range(90)]
lift = -min(min(q[0][:, 1].min() for q in f.monta(com(p, lingua=(0, 0, 0)))) for p in eats[::5]) - 0.008
f.clip('comer', 3.0, [f.chao(p, 0, lift) for p in eats], True)


def descansar(t):
    b = onda(t, 2)
    return Pose((0, -0.3 + 0.004 * b, 0), {**f.pisca(1), 'pescoco': (-2 + b, 36, 0), 'cabeca': (-8, 30, 0), 'cauda1': (-9, 30, 86), 'cauda2': (6, 0, 0), 'cauda3': (8 + 2 * b, 0, 0)}, **esfinge(0.16, 0.1, -60, 0.03))


f.clip('descansar', 6.0, f.deita([descansar(i / 44) for i in range(44)]), True)
solto = Pose((0, -0.006, 0), dict(pescoco=(6, 0, 0), cabeca=(4, 0, 0)))
tras = dict(TE=(-0.05, 0, 0.05), TD=(0.05, 0, 0.05))


def em_pe(t, open_=1.0, yaw=0.0):
    b = onda(t, 2)
    return Pose((0, 0.015 + 0.004 * b, -0.16), dict(corpo=(-74, yaw, 2.5 * onda(t)), peito=(4, 0, 0), pescoco=(38, 0, 0), cabeca=(30 + 3 * b, 6 * onda(t), 0), pernaFE=(-24 - 4 * b, 0, -88 * open_), pernaFD=(-24 - 4 * b, 0, 88 * open_), canelaFE=(-2 + 8 * b, 0, 0), canelaFD=(-2 - 8 * b, 0, 0), pataFE=(-22, 0, 0), pataFD=(-22, 0, 0), cauda1=(92, 0, 0), cauda2=(4, 6 * onda(t), 0), cauda3=(-6, 9 * onda(t, 1, -0.1), 0)), tras)


def levanta(pose):
    front = {k: v for k, v in pose.turns.items()}
    loose = Pose(pose.move, front, pose.feet, pose.tilt, pose.pitch)
    loose.livre = True
    return loose


plain_frames = f.frames


def frames(pose):
    if not getattr(pose, 'livre', False): return plain_frames(pose)
    keep = f.legs
    f.legs = [q for q in keep if q[0][0] == 'T']
    try: return plain_frames(pose)
    finally: f.legs = keep


f.frames = frames
f.clip('avisar', 2.4, [levanta(em_pe(i / 48)) for i in range(48)], True)
abre, arma = em_pe(0), com(em_pe(0), corpo=(-70, 26, 0), pernaFD=(-60, 0, 104), pernaFE=(-30, 0, -50))
corta = com(em_pe(0), cauda1=(70, 0, 0), corpo=(-52, -30, 0), pernaFD=(-62, -50, 10), canelaFD=(-8, 0, 0), pernaFE=(-20, 0, -90))
corta2 = com(em_pe(0), cauda1=(70, 0, 0), corpo=(-50, 30, 0), pernaFE=(-62, 50, -10), canelaFE=(-8, 0, 0), pernaFD=(-20, 0, 90))
f.clip('atacar', 1.3, [levanta(p) for p in keyed([(0, abre), (0.25, arma, quick), (0.35, arma), (0.5, corta, heavy), (0.6, corta), (0.78, corta2, quick), (0.9, corta2), (1.3, abre)], 1.3, 40)])
cede = Pose((0, -0.18, 0), dict(corpo=(4, 0, -12), pescoco=(16, 0, 0), cabeca=(8, 0, -8), **f.pisca(0.6)), dict(FE=(-0.04, 0, 0.06), FD=(0.02, 0, -0.04)))
chao = dict(pescoco=(6, 6, 0), cabeca=(4, 0, 8), lingua=(165, 0, 0), pernaFE=(-18, 0, 6), canelaFE=(-14, 0, 0), pernaFD=(-4, 0, 8), canelaFD=(-22, 0, 0), pernaTE=(10, 0, 4), pernaTD=(-6, 0, 8), canelaTD=(18, 0, 0), cauda1=(4, 0, 14), cauda2=(0, 0, 16), cauda3=(0, 0, 16), **f.pisca(1))
caido = f.chao(deitado(f, 1, 0.14, chao), 0.012)
f.clip('morrer', 1.5, keyed([(0, solto), (0.32, cede, quick), (0.72, caido, heavy), (0.84, f.chao(deitado(f, 1, 0.15, chao, (0, 0, -6)))), (1.0, caido), (1.5, caido)], 1.5, 34))

if __name__ == '__main__': f.fim(head, 0.33)
