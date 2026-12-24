from BICHOS_fera import *

f = esculpido('liquidador')
base = dict(quadril=(4, 0, 0), tronco=(8, 0, 0), peito=(10, 0, 0), cabeca=(-8, 0, 10), bracoE=(-22, 0, -8), antebracoE=(-14, 0, 0), bracoD=(-20, 0, 6), antebracoD=(-26, 0, 0), maoD=(0, 0, 0), avental=(-14, 0, 0))
for e in 'ED': base['dedos' + e] = (0, 0, 0)


def parado(t):
    b, s = onda(t, 2), onda(t)
    turns = dict(base)
    turns.update(quadril=(4, 0, 1.5 * s), tronco=(8 + 1.2 * b, 0, 2 + s), peito=(10 + 1.6 * b, 3 * s, 3), cabeca=(-4 + 3 * onda(t, 1, 0.1), 8 * s, 14 + 3 * s), bracoE=(-22 + 2 * b, 0, -8), bracoD=(-20 + 2 * b, 0, 6), antebracoD=(-24 - 3 * b, 0, 0), avental=(-14, 0, 1.5 * s), tanque=(0.8 * b, 0, 0))
    return Pose((0.025 * s, -0.03 + 0.004 * b, 0), turns, dict(PE=(-0.02, 0, 0.05), PD=(0.02, 0, -0.04)))


def andar(t):
    a, k, bob = onda(t, 1, 0.05), onda(t, 1, 0.3), onda(t, 2, 0.1)
    turns = dict(base)
    turns.update(quadril=(6, 5 * a, 3 * k), tronco=(9 + bob, -4 * a, 3 - 4 * k), peito=(11, -7 * a, 4 - 4 * k), cabeca=(-10 + 3 * bob, 7 * a, 14 + 6 * onda(t, 1, 0.15)), bracoE=(-24 + 14 * a, 0, -10), antebracoE=(-16, 0, 0), bracoD=(-26 - 8 * a, 0, 7), antebracoD=(-30, 0, 0), avental=(-18 + 8 * onda(t, 2, -0.1), 0, 4 * a), abaE=(6 * a, 0, -5 - 3 * bob), abaD=(-6 * a, 0, 5 + 3 * bob), tanque=(1.6 * bob, 0, 1.6 * a), mandibula=(0, 0, 0))
    return Pose((0.055 * k, -0.045 + 0.02 * bob, 0), turns)


def correr(t):
    a, k, bob = onda(t, 1, 0.05), onda(t, 1, 0.3), onda(t, 2, 0.12)
    turns = dict(base)
    turns.update(quadril=(12, 9 * a, 4 * k), tronco=(14 + 2 * bob, -8 * a, -5 * k), peito=(14, -14 * a, -5 * k), cabeca=(-26 + 6 * bob, 12 * a + 8 * onda(t, 3), 12 * onda(t, 2, 0.2)), bracoE=(-64 + 30 * a, 20, -34), antebracoE=(-50 - 20 * onda(t, 2), 0, 0), bracoD=(-50 - 34 * a, 0, 26), antebracoD=(-40 + 14 * onda(t, 2, 0.3), 0, 0), avental=(-46 + 22 * onda(t, 2, -0.1), 0, 8 * a), abaE=(0, 0, -22 - 8 * bob), abaD=(0, 0, 22 + 8 * bob), tanque=(3 * onda(t, 4), 0, 3 * onda(t, 5)))
    return Pose((0.06 * k, -0.05 + 0.035 * bob, 0), turns)


f.clip('parado', 4.0, [parado(i / 32) for i in range(32)], True)
f.clip('andar', 1.1, marcha(26, dict(PE=0.0, PD=0.5), 0.62, 1.02, 0.09, 34, andar, -0.02, -12), True, 1.02)
f.clip('correr', 0.52, marcha(24, dict(PE=0.0, PD=0.5), 0.44, 1.95, 0.2, 62, correr, -0.02, -16), True, 1.95)

solto = Pose((0, -0.03, 0), base, dict(PE=(-0.02, 0, 0.05), PD=(0.02, 0, -0.04)))
plantado = dict(PE=(-0.07, 0, 0.17), PD=(0.07, 0, -0.14))
inspira = Pose((0, -0.05, -0.05), dict(quadril=(-2, 10, 0), tronco=(-6, 8, 0), peito=(-8, 14, 0), cabeca=(2, -26, 6), bracoE=(-52, 30, 0), antebracoE=(-66, 0, 0), bracoD=(26, 0, 14), antebracoD=(-88, 0, 0), avental=(-6, 0, 0), tanque=(-3, 0, 0)), plantado)
aponta = Pose((0, -0.07, 0.02), dict(quadril=(4, 0, 0), tronco=(6, 0, 0), peito=(8, -6, 0), cabeca=(-12, 4, 8), bracoE=(-66, 42, 0), antebracoE=(-44, 0, 0), bracoD=(-42, -8, 4), antebracoD=(-40, 0, 0), maoD=(37, 0, 0), avental=(-14, 0, 0)), plantado)
f.clip('mirar', 0.95, keyed([(0, solto), (0.4, inspira, quick), (0.66, inspira), (0.86, aponta, quick), (0.95, aponta)], 0.95, 22))


def jato(t):
    s, r = onda(t), onda(t, 7)
    pose = aponta.copy()
    pose.turns = {**aponta.turns, 'peito': (8 + 0.8 * r, -6 + 17 * s, 0), 'cabeca': (-12, 4 - 9 * s, 8 + r), 'bracoD': (-44 + 1.4 * r, -8 + 9 * s, 4), 'antebracoD': (-40 + 1.6 * r, 0, 0), 'tanque': (1.2 * r, 0, 0), 'avental': (-16 + 2 * r, 0, 0)}
    return pose


f.clip('jato', 1.1, [jato(i / 30) for i in range(30)], True)
puxa = Pose((0, -0.06, -0.06), dict(quadril=(0, 24, 0), tronco=(-2, 18, 0), peito=(0, 26, 0), cabeca=(-8, -44, 6), bracoE=(-40, 0, -20), antebracoE=(-40, 0, 0), bracoD=(-44, 0, 52), antebracoD=(-54, 0, 0), avental=(-14, 0, 0)), plantado)
bate = Pose((0, -0.09, 0.1), dict(quadril=(8, -18, 0), tronco=(12, -16, 0), peito=(14, -30, 0), cabeca=(-18, 36, 8), bracoE=(-20, 0, -34), antebracoE=(-30, 0, 0), bracoD=(-86, -46, 10), antebracoD=(-14, 0, 0), avental=(-22, 0, 0)), plantado)
f.clip('golpe', 1.3, keyed([(0, solto), (0.42, puxa, quick), (0.56, puxa), (0.68, bate, heavy), (0.84, bate), (1.3, solto)], 1.3, 30))
susto = Pose((0, -0.08, 0.06), dict(quadril=(-4, 0, 0), tronco=(-16, 0, 6), peito=(-20, 0, 8), cabeca=(-26, 24, 0), bracoE=(24, 0, -50), antebracoE=(-90, 0, 0), bracoD=(24, 0, 56), antebracoD=(-70, 0, 0), avental=(4, 0, 0), tanque=(-6, 0, 0)), plantado)
susto2 = Pose((0.05, -0.12, 0.02), dict(quadril=(8, 0, 0), tronco=(20, 14, -6), peito=(20, 18, -8), cabeca=(-20, -30, 10), bracoE=(40, 0, -40), antebracoE=(-110, 0, 0), bracoD=(-40, 0, 40), antebracoD=(-60, 0, 0), avental=(-26, 0, 0), tanque=(5, 0, 0)), plantado)
f.clip('pane', 0.8, keyed([(0, solto), (0.14, susto, quick), (0.36, susto), (0.56, susto2), (0.8, susto2)], 0.8, 20))
joelho = Pose((0, -0.42, 0.06), dict(quadril=(6, 0, 0), tronco=(10, 0, 4), peito=(8, 0, 6), cabeca=(20, 0, 16), bracoE=(-8, 0, -12), antebracoE=(-10, 0, 0), bracoD=(-6, 0, 12), antebracoD=(-10, 0, 0), avental=(-34, 0, 0)), dict(PE=(-0.04, 0.02, -0.32), PD=(0.04, 0.02, -0.4)), pitch=dict(PE=78, PD=80))
bruco = Pose((0, -0.62, 0.62), dict(quadril=(0, 0, 0), tronco=(-4, 0, 3), peito=(-3, 6, 0), cabeca=(-14, 44, 10), bracoE=(-128, 0, -30), antebracoE=(-26, 0, 0), bracoD=(-96, 0, 34), antebracoD=(-50, 0, 0), avental=(-2, 0, 0), coxaE=(2, 0, -5), canelaE=(4, 0, 0), peE=(46, 0, 0), coxaD=(-6, 0, 7), canelaD=(14, 0, 0), peD=(40, 0, 0)), tilt=(84, 0, 0), limp=1.0)
bruco.move = vec(0.0, 0.24, 0.5) - euler(84, 0, 0) @ f.bones['quadril'][0]
f.clip('morrer', 1.7, keyed([(0, solto), (0.42, joelho, quick), (0.72, joelho), (1.1, bruco, heavy), (1.7, bruco)], 1.7, 36))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 7, gap=1.45, size=(1800, 400), look=0.95, angle=62)
