from FAUNA_areia import *

pele, dorso, ventre, ramo, franja, pinta = 'AlienPale', 'FungusCap', 'DeepPale', 'GeodePink', 'GeodePink', 'LumeCyan'


def esculpe(f):
    f.bone('corpo', (0, 0.085, 0))
    f.bone('quadril', (0, 0.082, -0.07), 'corpo')
    f.bone('peito', (0, 0.088, 0.06), 'corpo')
    f.bone('cabeca', (0, 0.1, 0.15), 'peito')
    f.bone('mandibula', (0, 0.082, 0.18), 'cabeca')
    for i, y in enumerate((0.135, 0.118, 0.1)): f.bone('guelra%dE' % (i + 1), (-0.07, y, 0.165), 'cabeca', True)
    for i, z in enumerate((-0.15, -0.225, -0.3, -0.37)): f.bone('cauda%d' % (i + 1), (0, 0.085 - 0.004 * i, z), 'quadril' if i == 0 else 'cauda%d' % i)
    patas(f, ((0.05, 0.075, 0.075), (0.096, 0.07, 0.06), (0.118, 0.02, 0.085), 0.095), ((0.042, 0.072, -0.105), (0.09, 0.07, -0.085), (0.112, 0.022, -0.118), -0.1), False)
    m = Massa(0.0045, 0.018)
    m.on('pele', pele)
    m.ball((0, 0.09, 0.07), (0.058, 0.05, 0.075), 'peito', 0.025)
    m.ball((0, 0.084, -0.02), (0.06, 0.049, 0.1), 'corpo', 0.025)
    m.ball((0, 0.082, -0.11), (0.044, 0.041, 0.07), 'quadril', 0.025)
    m.ball((0, 0.108, 0.205), (0.094, 0.05, 0.068), 'cabeca', 0.025)
    m.ball((0, 0.102, 0.25), (0.073, 0.037, 0.045), 'cabeca', 0.03)
    m.ball((0.068, 0.118, 0.17), (0.024, 0.032, 0.022), 'cabeca', 0.02, None, True)
    m.chain([(0, 0.085, -0.13), (0, 0.082, -0.225), (0, 0.078, -0.3), (0, 0.074, -0.37), (0, 0.07, -0.43)], [0.037, 0.026, 0.018, 0.011, 0.005], ['cauda1', 'cauda2', 'cauda3', 'cauda4'], 0.02)
    for s, e in lados:
        for root_, elbow, wrist, leg, size in (((0.046, 0.076, 0.075), (0.096, 0.07, 0.06), (0.118, 0.022, 0.085), 'F', 1.0), ((0.038, 0.072, -0.105), (0.09, 0.07, -0.085), (0.112, 0.024, -0.116), 'T', 1.08)):
            F = vec(s, 1, 1)
            m.cone(vec(*root_) * F, vec(*elbow) * F, 0.021 * size, 0.0165 * size, 'perna' + leg + e, 0.014)
            m.cone(vec(*elbow) * F, vec(*wrist) * F, 0.016 * size, 0.012 * size, 'canela' + leg + e, 0.008)
            bone = ('pata' if leg == 'F' else 'dedos') + leg + e
            z = wrist[2] + 0.012
            m.cone(vec(*wrist) * F, vec(s * (wrist[0] + 0.002), 0.011, z), 0.012, 0.0125, 'pata' + leg + e, 0.008)
            for k in range(4):
                way = euler(0, s * 14 + (k - 1.5) * 32) @ vec(0, 0, 1)
                m.cone(vec(s * (wrist[0] + 0.002), 0.01, z), vec(s * (wrist[0] + 0.002), 0.0075, z) + way * 0.03, 0.008, 0.0062, bone, 0.006)
    m.on('nadadeira', dorso)
    fin = [(0.03, 0.128, 0.012), (-0.06, 0.142, 0.02), (-0.15, 0.155, 0.034), (-0.24, 0.158, 0.052), (-0.32, 0.148, 0.058), (-0.39, 0.125, 0.052), (-0.445, 0.095, 0.03)]
    names = ['corpo', 'quadril', 'cauda1', 'cauda2', 'cauda3', 'cauda4']
    for (za, ya, ra), (zb, yb, rb), bone in zip(fin, fin[1:], names):
        for q in range(3):
            t = (q + 0.5) / 3
            z, y, r = za + (zb - za) * t, ya + (yb - ya) * t, ra + (rb - ra) * t
            low = 0.1 if z > -0.15 else 0.1 - 0.05 * min(1, (-0.15 - z) / 0.12)
            m.ball((0, (y + low) / 2, z), (0.0095, (y - low) / 2 + 0.006, 0.026), bone, 0.02)
    m.box((0, -0.05, 0), (0.3, 0.05, 0.6), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', ventre, ragged(lambda p: 0.066 - p[:, 1] - np.clip(np.abs(p[:, 0]) - 0.06, 0, 1) * 5 + np.clip(p[:, 2] - 0.16, 0, 1) * 0.18, 3, 0.06, 0.006))
    m.stain('pele', dorso, ragged(inside(brush((0, 0.155, 0.19), (0.05, 0.02, 0.05)), brush((0, 0.14, 0.05), (0.03, 0.02, 0.1)), brush((0, 0.125, -0.08), (0.025, 0.02, 0.07))), 5, 0.03, 0.006))
    m.stain('pele', 'PlasterPink', inside(*pair(brush((0.072, 0.1, 0.236), (0.02, 0.013, 0.018)))))
    body = m.mesh(2600, fine=8)
    j = Massa(0.0038, 0.012)
    j.on('pele', ventre)
    j.ball((0, 0.081, 0.215), (0.083, 0.021, 0.055), 'mandibula', 0.02)
    j.ball((0, 0.08, 0.248), (0.067, 0.019, 0.04), 'mandibula', 0.02)
    j.box((0, 0.105, 0.23), (0.12, 0.0145, 0.1), 'mandibula', 0.003, None, 0.002, cut=True)
    j.stain('pele', 'FungusCapDark', lambda p: p[:, 1] - 0.0885)
    body.join(j.mesh(300, fine=7))
    boca = [vec(math.sin(a) * 0.079, 0.0925 + 0.012 * (abs(a) / 1.35) ** 3, 0.226 + math.cos(a) * 0.068) for a in np.linspace(-1.35, 1.35, 15)]
    boca = [onto(m, (0, q[1], 0.2), (q[0], 0, q[2] - 0.2), 0.0002, 0.2, 'pele')[0] for q in boca]
    body.tube(boca, [0.0015] + [0.0024] * 13 + [0.0015], 'FungusCapDark', 'cabeca', 5)
    glow = Pile()
    for s, e in lados:
        c = onto(m, (0, 0.126, 0.2), (s * 0.9, 0.12, 0.42), -0.003, 0.2, 'pele')[0]
        body.sphere(c, 0.0135, 'EyeBlack', 'cabeca', None, 7, 11)
        look = euler(-12, s * 62, 0)
        body.sphere(c + look @ vec(0.004, 0.0055, 0.0108), 0.0034, 'White', 'cabeca', None, 4, 7)
        body.sphere(c + look @ vec(-0.004, -0.004, 0.0118), 0.0017, 'White', 'cabeca', None, 3, 6)
        for i, (tip, high) in enumerate((((0.158, 0.262, 0.1), 0.135), ((0.198, 0.19, 0.078), 0.118), ((0.182, 0.112, 0.07), 0.1))):
            bone = 'guelra%d%s' % (i + 1, e)
            a, b = vec(s * 0.066, high, 0.166), vec(s * tip[0], tip[1], tip[2])
            out = unit(b - a)
            bend = vec(s * 0.018, 0.012 - 0.01 * i, -0.01)
            line = [mix(a, b, t) + bend * math.sin(math.pi * t) for t in np.linspace(0, 1, 6)]
            body.tube(line, [0.0125, 0.0115, 0.0095, 0.0075, 0.0055, 0.0025], ramo, bone, 7)
            flat = unit(np.cross(out, (0, 0, 1)))
            for k in range(5):
                t = 0.26 + 0.155 * k
                o = mix(a, b, t) + bend * math.sin(math.pi * t)
                size = 0.046 * math.sin(math.pi * (0.3 + 0.6 * t)) + 0.006
                for d in (-1, 1):
                    q = o + (flat * d * 0.85 + out * 0.6) * size + vec(0, 0, -0.012)
                    glow.tube([o, mix(o, q, 0.55) + vec(0, 0, 0.004), q], [0.0042, 0.0062, 0.002], franja if k < 3 else 'LumeViolet', bone, 4, flat=0.55)
            glow.sphere(b, 0.0065, 'LumeViolet', bone, None, 4, 7)
        for i in range(6):
            z = 0.09 - 0.052 * i
            spot, n = onto(m, (0, 0.088, z), (s, 0.28, 0), 0.0, 0.3, 'pele')
            glow.sphere(spot, (0.0085 - 0.0008 * i, 0.0085 - 0.0008 * i, 0.003), pinta, 'peito' if z > 0.04 else 'corpo' if z > -0.08 else 'quadril', facing(n), 4, 8)
        for i in range(3):
            spot, n = onto(m, (0, 0.11, 0.2), (s * (0.5 + 0.25 * i), 1.0 - 0.18 * i, -0.1 + 0.2 * i), 0.0, 0.3, 'pele')
            glow.sphere(spot, (0.0062, 0.0062, 0.0028), pinta, 'cabeca', facing(n), 4, 7)
    f.part('Brilho', glow)
    f.part('Corpo', body)


def movimentos(f):
    guelras = ['guelra%d' % i for i in (1, 2, 3)]

    def abana(t, k=1.0, n=2, back=0):
        out = {}
        for i, g in enumerate(guelras):
            w = onda(t, n, -0.09 * i)
            out[g + 'E'] = vec(0, -back + 9 * k * w, -7 * k * w)
            out[g + 'D'] = vec(0, back - 9 * k * w, 7 * k * w)
        return out

    def extra(clip, t):
        swing = {'cauda%d' % (i + 1): (0, (10 + 3 * i) * onda(t, 1, -0.1 * i), 0) for i in range(4)}
        if clip == 'parado': return dict(**abana(t), cabeca=(0, 0, 5 * onda(t, 1, 0.2)))
        if clip == 'andar': return dict(**abana(t, 0.7, 1, 10), **swing, corpo=(0, 9 * onda(t, 1, 0.1), 0), peito=(0, 8 * onda(t, 1, 0.05), 0), quadril=(0, -11 * onda(t, 1, 0.05), 0), cabeca=(0, -10 * onda(t, 1, 0.03), 0))
        if clip == 'correr': return dict(**abana(t, 0.7, 1, 24), corpo=(0, 14 * onda(t, 1, 0.1), 0), quadril=(0, -18 * onda(t, 1, 0.05), 0), cabeca=(0, -12 * onda(t), 0), cauda1=(-10, 20 * onda(t, 1, 0), 0), cauda2=(0, 24 * onda(t, 1, -0.1), 0), cauda3=(0, 26 * onda(t, 1, -0.2), 0), cauda4=(0, 26 * onda(t, 1, -0.3), 0))
        if clip in ('comer', 'descansar'): return abana(t, 0.6, 1, 6 if clip == 'comer' else 16)
        return {}

    solto = quadrupede(f, dict(perna=0.09, anda=0.6, corre=2.6, passo=1.5, salto=2.6, calma=4.4, extra=extra, fases=dict(TE=0.0, FE=0.5, TD=0.5, FD=0.0), mira=16, grossura=0.16, assenta=0.0, verga=1.0, galope=0.3, apoio=0.4, dobra=(36, 24), chao=0.02))
    f.clips = [c for c in f.clips if c[0] != 'descansar']
    drop = pontos(f, Pose(), ('corpo', 'peito', 'quadril'))[:, 1].min() - 0.002

    def deita(t):
        b = onda(t, 2)
        return Pose((0, -drop + 0.002 * b, 0), {**abana(t, 0.5, 1, 14), 'peito': vec(-1.5 * b, 0, 0), 'cabeca': vec(2 + b, 0, 6), 'cauda1': vec(-3, 24, 0), 'cauda2': vec(0, 30, 0), 'cauda3': vec(0, 32, 0), 'cauda4': vec(0, 30, 0)}, dict(FE=(-0.012, 0, 0.02), FD=(0.012, 0, 0.0), TE=(-0.012, 0, 0.0), TD=(0.012, 0, -0.015)))

    ciclo(f, 'descansar', 5.0, 30, deita)

    def nadar(t):
        w = lambda a, k: a * onda(t, 1, -0.11 * k)
        turns = dict(**abana(t, 0.5, 1, 30), corpo=vec(0, w(7, 0), 2 * onda(t)), peito=vec(0, -w(5, 0), 0), cabeca=vec(-2, -w(7, -0.4), 0), quadril=vec(0, w(9, 0.8), 0), cauda1=vec(0, w(17, 1.5), 0), cauda2=vec(0, w(22, 2.3), 0), cauda3=vec(0, w(26, 3.1), 0), cauda4=vec(0, w(28, 3.9), 0))
        for s, e in lados:
            k = 5 * onda(t, 2, 0.1 * s)
            turns.update({'pernaF' + e: vec(0, s * (62 + k), 0), 'canelaF' + e: vec(34, 0, 0), 'pataF' + e: vec(30, 0, 0), 'pernaT' + e: vec(0, s * (58 - k), 0), 'canelaT' + e: vec(34, 0, 0), 'pataT' + e: vec(24, 0, 0), 'dedosT' + e: vec(20, 0, 0)})
        return Pose((0, 0.004 * onda(t, 2), 0), turns, limp=1.0)

    f.clip('nadar', 0.62 / 1.1, [nadar(i / 26) for i in range(26)], True, 0.62)
    abre = soma(solto, peito=(-10, 0, 0), cabeca=(-16, 0, 0), mandibula=(34, 0, 0), **{g + 'E': (0, 26, -14 + 4 * i) for i, g in enumerate(guelras)}, **{g + 'D': (0, -26, 14 - 4 * i) for i, g in enumerate(guelras)})
    treme_ = soma(abre, **{g + 'E': (0, 10, -8) for g in guelras}, **{g + 'D': (0, -10, 8) for g in guelras})
    f.clip('bocejar', 2.6, keyed([(0, solto), (0.7, abre), (0.9, treme_), (1.1, abre), (1.3, treme_), (1.6, abre), (2.1, solto), (2.6, solto)], 2.6, 46))


if __name__ == '__main__':
    f = bicho('axolote_lume', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='pele', macio=0.012, fio=260, forca=0.16), head=((0, 0.13, 0.19), 0.17), mostra=(('nadar', 0.2), ('bocejar', 0.4)))
