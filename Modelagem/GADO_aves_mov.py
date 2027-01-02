from GADO_mov import *


def saltos(t, marks):
    last = marks[-1][1]
    for at, value in marks:
        if t < at: return last
        u = (t - at) / 0.035
        if u < 1: return last + (value - last) * ease(u)
        last = value
    return last


def anda_ave(f, count, duty, stride, lift, body, fold=70, reach=0.0):
    out = []
    for i in range(count):
        t = i / count
        pose = body(t)
        for leg, start in (('E', 0.0), ('D', 0.5)):
            shift, roll = passo(t - start, duty, stride, lift, fold, 0, reach)
            pose.feet[leg], pose.pitch[leg] = shift, roll
        out.append(pose)
    return out


def saw(t):
    t = t % 1.0
    return ease(t / 0.3) if t < 0.3 else 1 - (t - 0.3) / 0.7


def terreiro(f, c):
    k = c['k']
    f.data['k'] = 0.25
    solto = Pose()

    def parado(t):
        yaw, nod = saltos(t, ((0.08, 24), (0.27, -6), (0.42, -34), (0.6, -12), (0.78, 8), (0.9, 0))), saltos(t, ((0.18, 8), (0.34, 0), (0.55, 14), (0.7, -4), (0.9, 0)))
        b = onda(t, 3)
        return Pose((0, 0.0015 * k * b, 0), dict(corpo=(0.6 * b, 0, 0), pescoco=(nod * 0.4, yaw * 0.25, 0), pescoco2=(0, yaw * 0.3, 0), cabeca=(-nod * 0.5, yaw * 0.6, yaw * 0.25), cauda1=(-2 * b, 0, 0), cauda2=(-2 * onda(t, 3, -0.1), 0, 0), mandibula=(5 * max(0, onda(t, 2, 0.1)) ** 8, 0, 0)))

    f.clip('parado', 4.2, [parado(i / 52) for i in range(52)], True)

    def andando(t):
        h, a = saw(2 * t + 0.12), onda(t)
        return Pose((0.006 * k * a, 0.004 * k * onda(t, 2, 0.1) - 0.004 * k, 0), dict(corpo=(2, 0, 2.5 * a), pescoco=(-10 + 26 * h, 0, -1.5 * a), pescoco2=(-4 + 14 * h, 0, 0), cabeca=(12 - 38 * h, 0, 0), cauda1=(3 * onda(t, 2), 4 * a, 0), cauda2=(4 * onda(t, 2, -0.15), 5 * a, 0)))

    w = c['andar']
    f.clip('andar', w[1] / w[0], anda_ave(f, 24, 0.6, w[1], 0.05 * k, andando), True, w[1])

    def correndo(t):
        b, a = onda(t, 2, 0.1), onda(t)
        return Pose((0.004 * k * a, 0.008 * k * b - 0.002 * k, 0), dict(voo=(0.42 + 0.14 * b, 10 + 16 * onda(t, 2, 0.3), 6), corpo=(13, 0, 4 * a), pescoco=(14 + 5 * b, 0, -3 * a), pescoco2=(4, 0, 0), cabeca=(-26 - 4 * b, 0, 0), cauda1=(-10 + 4 * b, 0, 0), cauda2=(6 * onda(t, 2, -0.1), 0, 0), mandibula=(10, 0, 0)))

    r = c['correr']
    f.clip('correr', r[1] / r[0], anda_ave(f, 24, 0.34, r[1], 0.085 * k, correndo, 95, 0.02 * k), True, r[1])

    down = None
    bone, point = f.data['boca']
    for a in np.arange(10, 150, 1.0):
        pose = Pose((0, -0.05 * k, 0.008 * k), dict(corpo=(a * 0.42, 0, 0), pescoco=(a * 0.62, 0, 0), pescoco2=(a * 0.25, 0, 0), cabeca=(-a * 0.35, 0, 0), cauda1=(-a * 0.05, 0, 0)))
        down = pose
        if f.world(pose, bone, point)[1] <= 0.006: break
    print('BICO', f.name, a, f.world(down, bone, point))
    up = blend(solto, down, 0.72)
    alto = blend(solto, down, 0.1).plus(cabeca=(-12, 20, 8))
    seq = [(0, up), (0.13, down, heavy), (0.24, up, quick), (0.4, up), (0.5, down.plus(pescoco=(0, 9, 0)), heavy), (0.61, up.plus(pescoco=(0, 9, 0)), quick), (0.72, down.plus(pescoco=(0, 9, 0)), heavy), (0.84, up, quick), (1.15, alto), (1.75, alto.plus(cabeca=(6, 0, 0), mandibula=(8, 0, 0))), (2.05, up), (2.16, down.plus(pescoco=(0, -10, 0)), heavy), (2.27, up.plus(pescoco=(0, -10, 0)), quick), (2.37, down.plus(pescoco=(0, -10, 0)), heavy), (2.5, up, quick), (2.8, up)]
    f.clip('comer', 2.8, keyed(seq, 2.8, 70, True), True)

    def chocando(t):
        b = onda(t, 3)
        yaw = saltos(t, ((0.2, 22), (0.55, -20), (0.85, 0)))
        return Pose((0, -c['senta'] + 0.0018 * k * b, 0), dict(corpo=(-4 + 0.8 * b, 0, 0), pescoco=(-22, yaw * 0.3, 0), pescoco2=(-12, yaw * 0.3, 0), cabeca=(30, yaw * 0.6, 0), cauda1=(6, 0, 0)))

    f.clip('descansar', 4.6, [chocando(i / 48) for i in range(48)], True)

    bate = lambda o, a, y: Pose((0, y, 0), dict(voo=(o, a, 0), corpo=(-14, 0, 0), pescoco=(-10, 0, 0), cabeca=(-6, 0, 10), mandibula=(22, 0, 0)))
    center = f.bones['corpo'][0]
    costas = vec(4, 0, 168)
    chao = lambda a, o: Pose(vec(0, c['deita'], 0) - euler(*costas) @ center + vec(0, 0, 0) * 1.0, dict(voo=(o, a, 0), pescoco=(48, 0, 0), pescoco2=(26, 0, 0), cabeca=(-20, 0, 16), mandibula=(16, 0, 0), pernaE=(-18, 0, 4), pernaD=(6, 0, -4), canelaE=(18, 0, 0), canelaD=(34, 0, 0), pataE=(46, 0, 0), pataD=(52, 0, 0), cauda1=(-46, 0, 0)), None, costas, None, None, 1.0)
    alvo = chao(-4, 0.3)
    f.clip('morrer', 1.5, keyed([(0, solto), (0.12, bate(0.9, 46, 0.05 * k), quick), (0.24, bate(1.0, -16, 0.09 * k), quick), (0.36, bate(0.9, 44, 0.08 * k)), (0.66, alvo, heavy), (0.74, Pose(alvo.move + vec(0, 0.02 * k, 0), chao(14, 0.42).turns, None, costas, None, None, 1.0), quick), (0.86, alvo, heavy), (1.5, alvo)], 1.5, 46))
    return solto


def galo(f, c, solto):
    k = c['k']
    puxa = Pose((0, -0.012 * k, -0.012 * k), dict(corpo=(-6, 0, 0), pescoco=(-16, 0, 0), pescoco2=(-10, 0, 0), cabeca=(18, 0, 0), voo=(0.3, 20, 0)))
    bate = lambda a: Pose((0, 0.006 * k, 0), dict(voo=(0.95, a, 0), corpo=(-24, 0, 0), pescoco=(-4, 0, 0), cabeca=(12, 0, 0), cauda1=(10, 0, 0)))
    canta = lambda s: Pose((0, 0.01 * k, 0.012 * k), dict(corpo=(-20, 0, 0), pescoco=(8 + s, 0, 0), pescoco2=(-6, 0, 0), cabeca=(-30 + s, 0, 0), mandibula=(32, 0, 0), cauda1=(14 + s, 0, 0), cauda2=(6 - s, 0, 0)))
    f.clip('cantar', 3.0, keyed([(0, solto), (0.2, bate(50), quick), (0.32, bate(-18), quick), (0.44, bate(52)), (0.56, bate(-18), quick), (0.68, bate(40)), (0.95, puxa), (1.25, canta(0), quick), (1.5, canta(3)), (1.8, canta(-3)), (2.1, canta(4)), (2.4, canta(0)), (3.0, solto)], 3.0, 76))
    arma = Pose((0, -0.03 * k, -0.02 * k), dict(corpo=(10, 0, 0), pescoco=(20, 0, 0), pescoco2=(10, 0, 0), cabeca=(-24, 0, 0), voo=(0.5, 30, 0), cauda1=(-8, 0, 0)))
    pula = lambda a, z: Pose((0, 0.14 * k, 0.05 * k), dict(voo=(1, a, 0), corpo=(-34, 0, 0), pescoco=(12, 0, 0), cabeca=(10, 0, 0), mandibula=(20, 0, 0), cauda1=(-12, 0, 0)), dict(E=(0, 0.15 * k, (0.1 + z) * k), D=(0, 0.13 * k, (0.16 - z) * k)), pitch=dict(E=-50, D=-50))
    f.clip('atacar', 0.9, keyed([(0, solto), (0.2, arma, quick), (0.28, arma), (0.38, pula(52, 0.0), quick), (0.47, pula(-20, 0.07)), (0.56, pula(40, -0.02)), (0.68, Pose((0, -0.03 * k, 0.03 * k), dict(voo=(0.6, 30, 0), corpo=(6, 0, 0))), heavy), (0.9, solto)], 0.9, 36))


def louro(f):
    f.data['k'] = 0.25
    solto = Pose((0, 0, 0), dict(corpo=(-8, 0, 0), cabeca=(6, 0, 0)))

    def parado(t):
        yaw, roll = saltos(t, ((0.1, 30), (0.3, 8), (0.48, -38), (0.72, -8), (0.9, 0))), saltos(t, ((0.14, 0), (0.34, 24), (0.44, 0), (0.56, -18), (0.72, 0)))
        b = onda(t, 3)
        return Pose((0.002 * onda(t), 0.001 * b, 0), dict(corpo=(-8 + 0.7 * b, 0, 1.2 * onda(t)), pescoco=(0, yaw * 0.3, 0), cabeca=(6 - b, yaw * 0.7, roll), cauda1=(-1.5 * b, 0, 0), cauda2=(0, 0, 0), mandibula=(8 * max(0, onda(t, 3, 0.1)) ** 6, 0, 0)))

    f.clip('parado', 4.4, [parado(i / 54) for i in range(54)], True)

    def andando(t):
        a = onda(t)
        return Pose((0.009 * a, 0.003 * onda(t, 2, 0.1) - 0.004, 0), dict(corpo=(-2, 5 * a, 9 * a), pescoco=(4, -4 * a, -4 * a), cabeca=(2, 0, -5 * a), cauda1=(0, 7 * a, 0)))

    f.clip('andar', 0.2 / 0.6, anda_ave(f, 24, 0.6, 0.2, 0.024, andando, 50), True, 0.2)

    nua = dict(pernaE=(72, 0, 0), pernaD=(72, 0, 0), canelaE=(-14, 0, 0), canelaD=(-14, 0, 0), pataE=(50, 0, 0), pataD=(50, 0, 0))
    def voando(t, flare=0.0):
        beat = math.cos(math.tau * t)
        lag = math.cos(math.tau * (t - 0.14))
        bend = 30 * max(0.0, math.sin(math.tau * (t - 0.5)))
        return Pose((0, -0.022 * beat, 0), dict(voo=(1 - 0.16 * max(0, math.sin(math.tau * (t - 0.5))), 8 + 50 * beat, bend + 9 * lag), corpo=(19 + 3 * onda(t, 1, 0.1), 0, 0), pescoco=(12, 0, 0), cabeca=(-26 - 3 * onda(t, 1, 0.1), 0, 0), cauda1=(-5 + 5 * beat, 0, 0), cauda2=(-3 + 4 * lag, 0, 0), **nua), None, limp=1.0)

    f.clip('voar', 0.3, [voando(i / 20) for i in range(20)], True)
    f.clip('correr', 0.3, [voando(i / 20) for i in range(20)], True, 2.4)
    plana = lambda s: Pose((0, 0.006 * s, 0), dict(voo=(1, 9 + 2.5 * s, -3), corpo=(19, 0, 3 * s), pescoco=(12, 0, 0), cabeca=(-26, 0, -3 * s), cauda1=(-4, 0, 0), **nua), None, limp=1.0)
    f.clip('planar', 2.0, [plana(onda(i / 24)) for i in range(24)], True)
    freio = lambda a, y, tilt: Pose((0, y, -0.01), dict(voo=(1, a, 0), corpo=(tilt, 0, 0), pescoco=(14, 0, 0), cabeca=(-tilt * 0.5, 0, 0), cauda1=(30, 0, 0), cauda2=(10, 0, 0)), dict(E=(0, y + 0.01, 0.045), D=(0, y + 0.01, 0.045)), pitch=dict(E=-24, D=-24))
    senta = Pose((0, -0.028, 0.006), dict(voo=(0.8, 46, 0), corpo=(8, 0, 0), cabeca=(-8, 0, 0), cauda1=(-10, 0, 0)))
    f.clip('pousar', 1.0, keyed([(0, voando(0.0)), (0.14, freio(-24, 0.09, -40)), (0.27, freio(56, 0.075, -46)), (0.38, freio(-20, 0.045, -42)), (0.5, freio(54, 0.02, -28)), (0.62, senta, quick), (0.8, Pose((0, 0.003, 0), dict(voo=(0.25, 20, 0), corpo=(-10, 0, 0), cabeca=(6, 0, 0)))), (1.0, solto)], 1.0, 40))

    down = None
    for a in np.arange(10, 160, 1.0):
        pose = Pose((0, -0.035, 0.0), dict(corpo=(a * 0.5, 0, 0), pescoco=(a * 0.4, 0, 0), pescoco2=(a * 0.2, 0, 0), cabeca=(0, 0, 0), cauda1=(-a * 0.1, 0, 0)))
        high = f.world(pose, *f.data['boca'])[1]
        if down is None or high < best: down, best = pose, high
        if high <= 0.005: break
    down.move = down.move + vec(0, min(0.0, 0.005 - best), 0)
    print('BICO', a, f.world(down, *f.data['boca']))
    up = blend(solto, down, 0.7)
    mao = lambda n: Pose((-0.014, 0.0, 0), dict(corpo=(-4, 0, 7), pescoco=(26, 8, 0), pescoco2=(10, 0, 0), cabeca=(10 + n, 6, 8), mandibula=(6 + n * 2, 0, 0)), dict(D=(-0.008, 0.155, 0.075)), pitch=dict(D=-30))
    f.clip('comer', 3.6, keyed([(0, up), (0.16, down, heavy), (0.3, up, quick), (0.5, up), (0.64, down.plus(pescoco=(0, 8, 0)), heavy), (0.95, down.plus(pescoco=(0, 8, 0))), (1.35, mao(0), quick), (1.5, mao(7)), (1.65, mao(0)), (1.8, mao(7)), (1.95, mao(0)), (2.15, mao(8)), (2.35, mao(0)), (2.55, mao(7)), (2.75, mao(0)), (3.2, up), (3.6, up)], 3.6, 86, True), True)

    def dormindo(t):
        b = onda(t, 2)
        return Pose((-0.022, -0.014 + 0.0015 * b, 0), dict(corpo=(-14 + 1.2 * b, 0, 5), pescoco=(-10, 0, 0), pescoco2=(-6, 50, 0), cabeca=(22 + 2 * b, 92, 0), cauda1=(-2 * b, 0, 0)), dict(D=(-0.006, 0.05, 0.012)), pitch=dict(D=30))

    f.clip('descansar', 4.0, [dormindo(i / 36) for i in range(36)], True)

    def ombro(t):
        yaw, roll = saltos(t, ((0.06, -26), (0.22, -52), (0.36, 0), (0.55, 34), (0.8, 10), (0.94, 0))), saltos(t, ((0.24, 22), (0.34, 0), (0.58, -22), (0.72, 0)))
        b = onda(t, 4)
        shake = max(0.0, math.sin(math.pi * (t - 0.66) / 0.1)) if 0.66 < t < 0.76 else 0.0
        return Pose((0.004 * onda(t, 2), 0.0015 * b - 0.006, 0), dict(voo=(0.16 * shake, 14 * shake * onda(t, 40), 0), corpo=(-30 + b, 0, 3 * onda(t, 2)), quadril=(-4, 0, 0), pescoco=(12, yaw * 0.3, 0), cabeca=(14, yaw * 0.7, roll), cauda1=(-8 - b, 8 * shake * onda(t, 30), 0), mandibula=(10 * max(0, onda(t, 5)) ** 5, 0, 0)))

    f.clip('ombro', 5.0, [ombro(i / 90) for i in range(90)], True)
    center = f.bones['corpo'][0]
    lean = vec(0, 0, 98)
    def chao(a, o, y=0.0): return Pose(vec(0, 0.066 + y, 0) - euler(*lean) @ center, dict(voo=(o * 0.5, a, 0), corpo=(30, 0, 0), pescoco=(-6, 0, 8), cabeca=(-16, 10, 8), mandibula=(14, 0, 0), pernaE=(-10, 0, 4), pernaD=(10, 0, -4), pataE=(50, 0, 0), pataD=(56, 0, 0), cauda1=(-16, 0, 0), cauda2=(-4, 0, 0)), None, lean, None, None, 1.0)
    f.clip('morrer', 1.4, keyed([(0, solto), (0.1, freio(50, 0.03, -10), quick), (0.22, freio(-14, 0.05, -20)), (0.34, freio(44, 0.04, -14)), (0.64, chao(-2, 0.5), heavy), (0.72, chao(18, 0.6, 0.02), quick), (0.84, chao(-2, 0.5), heavy), (1.4, chao(-2, 0.5))], 1.4, 44))


if __name__ == '__main__':
    table = dict(galinha=dict(k=1.07, andar=(0.9, 0.34), correr=(4.0, 0.78), senta=0.088, deita=0.075), galo=dict(k=1.24, andar=(1.0, 0.4), correr=(4.5, 0.9), senta=0.1, deita=0.088), pintinho=dict(k=0.3, andar=(0.6, 0.085), correr=(2.6, 0.2), senta=0.03, deita=0.04))
    want = [a for a in sys.argv if a in (*table, 'papagaio')]
    for name, c in table.items():
        if want and name not in want: continue
        f = abre_bicho(name)
        solto = terreiro(f, c)
        if name == 'galo': galo(f, c, solto)
        escorrega(f)
        f.grava()
        if '-sem' not in sys.argv and '_' not in name: rolo(f, name, None, 8, size=(1900, 280))
    if not want or 'papagaio' in want:
        f = abre_bicho('papagaio')
        louro(f)
        escorrega(f)
        f.grava()
        if '-sem' not in sys.argv: rolo(f, 'papagaio', None, 9, size=(1900, 260), gap=0.5, angle=60)
