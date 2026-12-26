from BICHOS_caverna import *

f = esculpido('fungo_curandeiro')


def junta(*parts):
    out = {}
    for p in parts: out.update(p)
    return out


def firma(pose, lean=(0, 0, 0)):
    giro = f.frames(pose)[0]['maoD'][0]
    pose.turns['cajado'] = angulos(giro.T @ euler(*lean))
    return pose


def chapeu(x=0.0, z=0.0): return dict(chapeu1=(x * 0.3, 0, z * 0.3), chapeu2=(x * 0.7, 0, z * 0.7), chapeu3=(x * 1.3, 0, z * 1.2))


def parado(t):
    b, s = onda(t, 2), onda(t)
    pose = Pose((0.012 * s, -0.008 + 0.006 * b, 0), junta(dict(corpo=(1.5 * b, 0, 2 * s), peito=(2 - 2 * b, 4 * s, 0), cabeca=(2 * b, 9 * onda(t, 1, 0.13), 7 * onda(t, 1, 0.2)), saiaF=(3 * b, 0, 0), saiaT=(-3 * b, 0, 0), lume=(5 * onda(t, 1, 0.3), 0, 7 * onda(t, 1, 0.1)), bracoE=(-6 + 4 * b, 0, -4), antebracoE=(-14 - 5 * b, 0, 0), bracoD=(-10, 0, 8), antebracoD=(-16, 0, 0)), chapeu(4 * b, 6 * s)))
    return firma(pose, (2 * b, 0, -2 + 1.5 * s))


def andar(t):
    a, bob = onda(t, 1, 0.02), onda(t, 2, 0.12)
    pose = Pose((0.028 * a, -0.012 + 0.014 * bob, 0), junta(dict(corpo=(6 + 2 * bob, 8 * onda(t, 1, 0.25), 9 * a), peito=(2, -10 * onda(t, 1, 0.25), -6 * a), cabeca=(-5, 4 * onda(t, 1, 0.25), -4 * a), saiaF=(6 * bob, 0, 5 * a), saiaT=(-6 * bob, 0, 5 * a), lume=(16 * onda(t, 2, 0.1), 0, 12 * a), bracoE=(-8 + 22 * onda(t, 1, 0.25), 0, -8), antebracoE=(-22, 0, 0), bracoD=(-16 - 10 * onda(t, 1, 0.25), 0, 10), antebracoD=(-22, 0, 0)), chapeu(7 * onda(t, 2, -0.1), -12 * onda(t, 1, -0.12))))
    return firma(pose, (4 - 8 * onda(t, 1, 0.25), 0, -4))


def fugir(t):
    a, bob = onda(t, 1, 0.02), onda(t, 2, 0.12)
    pose = Pose((0.03 * a, 0.0 + 0.03 * bob, 0), junta(dict(corpo=(18 + 3 * bob, 8 * onda(t, 1, 0.25), 10 * a), peito=(6, -10 * onda(t, 1, 0.25), -6 * a), cabeca=(-20, 22 * onda(t, 1, 0.1), 5 * a), saiaF=(-14 + 8 * bob, 0, 0), saiaT=(-24 - 8 * bob, 0, 0), lume=(30 + 16 * onda(t, 2, 0.1), 0, 20 * a), bracoE=(-20, 0, -118 + 22 * onda(t, 2)), antebracoE=(-10, 0, -34 + 26 * onda(t, 2, 0.12)), bracoD=(-64, 0, 34 + 8 * bob), antebracoD=(-26, 0, 0)), chapeu(-16 + 10 * onda(t, 2, -0.1), -14 * onda(t, 1, -0.12))))
    return firma(pose, (-34 + 8 * bob, 0, -16))


f.clip('parado', 3.0, [parado(i / 30) for i in range(30)], True)
f.clip('andar', 0.62, marcha(24, {'PE': 0.0, 'PD': 0.5}, 0.58, 0.46, 0.07, 30, andar, land=-14), True, 0.46)
f.clip('correr', 0.36, marcha(20, {'PE': 0.0, 'PD': 0.5}, 0.42, 0.86, 0.12, 60, fugir, land=-16), True, 0.86)

solto = parado(0.0)
largo = {'PE': (-0.035, 0, 0.03), 'PD': (0.035, 0, -0.02)}


def curar(t):
    b, s = onda(t, 2), onda(t)
    pose = Pose((0.01 * s, 0.018 + 0.012 * b, 0), junta(dict(corpo=(-4 + 1.5 * b, 0, 3 * s), peito=(-8 - 2 * b, 6 * s, 0), cabeca=(-6 + 3 * b, 0, 4 * s), saiaF=(4 * b, 0, 0), saiaT=(4 * b, 0, 0), lume=(-14 + 6 * b, 0, 8 * s), bracoE=(-96 + 8 * b, -18, -8), antebracoE=(-30 - 8 * onda(t, 2, 0.15), 0, 10), maoE=(-20 + 14 * onda(t, 4), 0, 0), bracoD=(-128 + 3 * b, 0, 16), antebracoD=(-12, 0, 0)), chapeu(-8 + 5 * b, 8 * s)), largo)
    return firma(pose, (20 + 3 * b, 0, -3 + 2 * s))


f.clip('curar', 1.7, [curar(i / 28) for i in range(28)], True)

pulo = firma(Pose((0, 0.14, -0.05), junta(dict(corpo=(-10, 0, 0), peito=(-12, 0, 0), cabeca=(-10, 0, 0), saiaF=(-20, 0, 0), saiaT=(20, 0, 0), lume=(-30, 0, 0), bracoE=(-20, 0, -120), antebracoE=(0, 0, -30), bracoD=(-50, 0, 50), antebracoD=(-20, 0, 0)), chapeu(18, 0)), {'PE': (-0.03, 0.13, 0.03), 'PD': (0.03, 0.13, 0.02)}), (-20, 0, -20))
cai_ = firma(Pose((0, -0.05, 0.0), junta(dict(corpo=(10, 0, 0), peito=(10, 0, 0), cabeca=(-6, 0, 0), saiaF=(14, 0, 0), saiaT=(-14, 0, 0), bracoE=(-30, 0, -60), antebracoE=(-30, 0, 0), bracoD=(-30, 0, 20), antebracoD=(-20, 0, 0)), chapeu(-22, 0)), largo), (0, 0, -6))
f.clip('susto', 0.6, keyed([(0, solto), (0.05, cai_, quick), (0.22, pulo, quick), (0.4, cai_, heavy), (0.6, solto)], 0.6, 22))

puxa = firma(Pose((0, 0.03, -0.05), junta(dict(corpo=(-10, 0, 0), peito=(-18, 0, 0), cabeca=(-14, 0, 0), saiaF=(-10, 0, 0), saiaT=(10, 0, 0), bracoE=(20, 0, -50), antebracoE=(-20, 0, 0), bracoD=(-20, 0, 40), antebracoD=(-10, 0, 0)), chapeu(-14, 0)), largo), (-10, 0, -12))
sopro = firma(Pose((0, -0.04, 0.07), junta(dict(corpo=(16, 0, 0), peito=(20, 0, 0), cabeca=(-12, 0, 0), saiaF=(18, 0, 0), saiaT=(-18, 0, 0), bracoE=(24, 0, -30), antebracoE=(-10, 0, 0), bracoD=(-30, 0, 24), antebracoD=(-10, 0, 0)), chapeu(20, 0)), largo), (16, 0, -8))
f.clip('soprar', 0.95, keyed([(0, solto), (0.42, puxa, quick), (0.5, puxa), (0.58, sopro, heavy), (0.76, sopro), (0.95, solto)], 0.95, 30))


def no_chao(h, tilt, turns, lean=(0, 0, 0)):
    return firma(Pose(vec(0, h, 0) - euler(*tilt) @ f.bones['corpo'][0], turns, None, tilt, limp=1.0), lean)


gira = firma(Pose((0.03, 0.02, 0), junta(dict(corpo=(-10, 0, 12), peito=(-12, 20, 0), cabeca=(-20, 0, 16), bracoE=(-60, 0, -70), antebracoE=(-20, 0, 0), bracoD=(-70, 0, 40), antebracoD=(-20, 0, 0)), chapeu(-10, 22)), largo), (-20, 0, -30))
deita = dict(corpo=(0, 0, 0), peito=(-6, 0, 0), cabeca=(16, 10, 0), saiaF=(-10, 0, 0), saiaT=(10, 0, 0), bracoE=(-10, 0, -70), antebracoE=(-10, 0, 0), bracoD=(-14, 0, 64), antebracoD=(-8, 0, 0), pernaE=(-24, 0, -10), canelaE=(20, 0, 0), pernaD=(-10, 0, 14), canelaD=(30, 0, 0))
chao1 = no_chao(0.16, (-84, 0, 0), junta(deita, chapeu(30, 0)), (-86, 0, -20))
chao2 = no_chao(0.2, (-80, 0, 0), junta(deita, chapeu(4, 0)), (-80, 0, -20))
fim = no_chao(0.14, (-86, 0, 0), junta(deita, chapeu(16, 10)), (-87, 0, -20))
f.clip('morrer', 1.8, keyed([(0, solto), (0.22, pulo, quick), (0.5, gira), (0.9, chao1, heavy), (1.0, chao2, quick), (1.14, chao1), (1.5, fim), (1.8, fim)], 1.8, 48))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    nuvem = np.concatenate([p.points for l, p in f.posed(fim)])
    print('fim mais baixo', np.round(nuvem.min(axis=0), 2), 'mais alto', np.round(nuvem.max(axis=0), 2))
    print('lume curando', np.round(f.frames(curar(0))[0]['lume'][1], 2))
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6, gap=1.5, size=(1800, 520), look=0.62, angle=42)
