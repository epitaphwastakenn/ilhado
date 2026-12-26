from BICHOS_caverna import *

f = esculpido('cogumelao')
caido = ambos(braco=(-4, 0, -7), antebraco=(-16, 0, 4), mao=(-8, 0, 0))


def junta(*parts):
    out = {}
    for p in parts: out.update(p)
    return out


def parado(t):
    b, s = onda(t, 1, 0.1), onda(t)
    return Pose((0.02 * s, -0.03 + 0.014 * b, 0), junta(caido, dict(corpo=(1.2 * b, 0, 1.4 * s), peito=(5 - 2.4 * b, 1.5 * s, -0.8 * s), cabeca=(-3 + 1.6 * b, 5 * onda(t, 1, -0.1), 0), chapeu=(-1.5 * b, 0, -2.0 * s), saia=(1.5 * b, 0, 0), broto=(3 * b, 0, 3 * s)), ambos(braco=(-5 + 2.2 * b, 0, -8 - 1.8 * b), antebraco=(-18 - 3 * b, 0, 4), mao=(-8, 0, 0)), aba(2.0 * b, 1.4, t)))


def andar(t):
    a, bob = onda(t, 1, 0.02), onda(t, 2, 0.12)
    return Pose((0.075 * a, -0.05 + 0.03 * bob, 0), junta(dict(corpo=(3 + 1.6 * bob, 7 * onda(t, 1, 0.25), 4.5 * a), peito=(5 + 2 * bob, -13 * onda(t, 1, 0.25), -4 * a), cabeca=(-4 - 2 * bob, 7 * onda(t, 1, 0.25), -1.5 * a), chapeu=(3.5 * onda(t, 2, -0.08), 0, -5 * onda(t, 1, -0.1)), saia=(3 * bob, 0, 4 * a), broto=(8 * onda(t, 2, -0.1), 0, 6 * a), bracoE=(-5 + 24 * onda(t, 1, 0.25), 0, -10), bracoD=(-5 - 24 * onda(t, 1, 0.25), 0, 10), antebracoE=(-26 + 9 * onda(t, 1, 0.12), 0, 4), antebracoD=(-26 - 9 * onda(t, 1, 0.12), 0, -4), maoE=(-8 + 7 * a, 0, 0), maoD=(-8 - 7 * a, 0, 0)), aba(5 * onda(t, 2, -0.12), 1.5, t)))


def correr(t):
    a, bob = onda(t, 1, 0.02), onda(t, 2, 0.12)
    pose = andar(t)
    pose.move = vec(0.09 * a, -0.09 + 0.06 * bob, 0)
    pose.turns.update(dict(corpo=(13 + 3 * bob, 9 * onda(t, 1, 0.25), 6 * a), peito=(9 + 3 * bob, -18 * onda(t, 1, 0.25), -5 * a), cabeca=(-16 - 3 * bob, 9 * onda(t, 1, 0.25), -2 * a), chapeu=(8 * onda(t, 2, -0.08) - 5, 0, -7 * onda(t, 1, -0.1)), bracoE=(-16 + 44 * onda(t, 1, 0.25), 0, -16), bracoD=(-16 - 44 * onda(t, 1, 0.25), 0, 16), antebracoE=(-52, 0, 6), antebracoD=(-52, 0, -6)))
    pose.turns.update(aba(10 * onda(t, 2, -0.12), 2, t))
    return pose


f.clip('parado', 3.4, [parado(i / 32) for i in range(32)], True)
f.clip('andar', 1.3, marcha(30, {'PE': 0.0, 'PD': 0.5}, 0.62, 1.15, 0.2, 28, andar, land=-10), True, 1.15)
f.clip('correr', 0.82, marcha(26, {'PE': 0.0, 'PD': 0.5}, 0.46, 2.1, 0.3, 42, correr, reach=0.08, land=-12), True, 2.1)

solto = parado(0.0)
agacha = {'PE': (-0.16, 0, 0.12), 'PD': (0.16, 0, 0.12)}


def sentado(t):
    b = onda(t)
    return Pose((0, -0.66 + 0.012 * b, -0.05), junta(dict(corpo=(12, 0, 0), peito=(20 - 1.5 * b, 0, 0), cabeca=(4 + 1.0 * b, 0, 0), chapeu=(-10 - 0.6 * b, 0, 0), saia=(0, 0, 0)), ambos(braco=(-46, 0, 12), antebraco=(-66, 0, 14), mao=(-18, 0, 0)), aba(13 + 1.5 * b)), agacha)


f.clip('sentado', 4.6, [sentado(i / 34) for i in range(34)], True)
quieto = sentado(0.0)
abre_ = Pose((0, -0.62, 0.0), junta(quieto.turns, dict(cabeca=(-10, 0, 0), chapeu=(-22, 0, 0)), aba(-6)), agacha)
apoia = Pose((0, -0.36, 0.1), junta(dict(corpo=(26, 0, 0), peito=(20, 0, 0), cabeca=(-22, 0, 0), chapeu=(6, 0, 0)), ambos(braco=(-30, 0, -26), antebraco=(-20, 0, 0), mao=(-10, 0, 0)), aba(10)), agacha)
sacode = lambda v: Pose((0.03 * v, 0.02, 0), junta(caido, dict(corpo=(-4, 0, 2 * v), peito=(-6, 8 * v, 0), cabeca=(-10, 16 * v, 0), chapeu=(-4, 0, 12 * v)), ambos(braco=(-10, 0, -20), antebraco=(-40, 0, 0)), aba(-8 * abs(v))))
f.clip('levantar', 1.6, keyed([(0, quieto), (0.2, abre_, quick), (0.42, abre_), (0.76, apoia), (1.04, sacode(1), quick), (1.18, sacode(-1)), (1.32, sacode(0.6)), (1.6, solto)], 1.6, 46))

passo_ = {'PE': (-0.1, 0, 0.1), 'PD': (0.1, 0, -0.06)}
ergue = Pose((0, 0.05, -0.14), junta(dict(corpo=(-12, 0, 0), peito=(-20, 0, 0), cabeca=(6, 0, 0), chapeu=(-14, 0, 0)), ambos(braco=(-168, 0, -10), antebraco=(-34, 0, 0), mao=(-20, 0, 0)), aba(-12)), passo_)
ergue2 = Pose((0, 0.08, -0.18), junta(ergue.turns, dict(peito=(-25, 0, 0), chapeu=(-18, 0, 0)), aba(-15)), passo_)
desce = Pose((0, -0.32, 0.2), junta(dict(corpo=(26, 0, 0), peito=(36, 0, 0), cabeca=(-30, 0, 0), chapeu=(16, 0, 0)), ambos(braco=(-62, 0, 10), antebraco=(-12, 0, 0), mao=(-14, 0, 0)), aba(24)), {'PE': (-0.12, 0, 0.16), 'PD': (0.12, 0, -0.14)})
f.clip('golpe', 1.7, keyed([(0, solto), (0.5, ergue, quick), (0.84, ergue2), (0.98, desce, heavy), (1.06, Pose(desce.move + vec(0, 0.05, 0), junta(desce.turns, dict(chapeu=(-8, 0, 0)), aba(-12)), desce.feet), quick), (1.18, desce), (1.34, desce), (1.7, solto)], 1.7, 52))

puxa = Pose((0.05, -0.08, -0.1), junta(dict(corpo=(2, -22, 0), peito=(2, -38, 0), cabeca=(-2, 44, 0), chapeu=(0, 0, -6), bracoD=(-20, 70, 62), antebracoD=(-56, 0, 0), maoD=(-10, 0, 0), bracoE=(-30, 0, -14), antebracoE=(-50, 0, 0))), passo_)
varre = Pose((-0.04, -0.14, 0.16), junta(dict(corpo=(10, 24, 0), peito=(12, 44, 0), cabeca=(-8, -34, 0), chapeu=(4, 0, 12), bracoD=(-78, -30, 14), antebracoD=(-14, 0, 0), maoD=(-6, 0, 0), bracoE=(16, 0, -26), antebracoE=(-34, 0, 0)), aba(8)), {'PE': (-0.1, 0, 0.2), 'PD': (0.12, 0, -0.08)})
f.clip('varrer', 1.25, keyed([(0, solto), (0.44, puxa, quick), (0.56, puxa), (0.72, varre, heavy), (0.88, varre), (1.25, solto)], 1.25, 40))

inala = Pose((0, -0.28, -0.06), junta(dict(corpo=(6, 0, 0), peito=(14, 0, 0), cabeca=(12, 0, 0), chapeu=(-8, 0, 0)), ambos(braco=(-24, 0, -30), antebraco=(-58, 0, 10), mao=(-20, 0, 0)), aba(20)), agacha)
inala2 = Pose((0, 0.03, -0.12), junta(dict(corpo=(-8, 0, 0), peito=(-18, 0, 0), cabeca=(-14, 0, 0), chapeu=(-10, 0, 0)), ambos(braco=(10, 0, -54), antebraco=(-40, 0, 0), mao=(0, 0, 0)), aba(-22)), agacha)
f.clip('inchar', 1.2, keyed([(0, solto), (0.36, inala, quick), (0.56, inala), (1.08, inala2), (1.2, inala2)], 1.2, 36))
sopra = Pose((0, -0.42, 0.06), junta(dict(corpo=(18, 0, 0), peito=(24, 0, 0), cabeca=(12, 0, 0), chapeu=(10, 0, 0)), ambos(braco=(-34, 0, -34), antebraco=(-34, 0, 0)), aba(34)), agacha)
f.clip('soprar', 1.15, keyed([(0, inala2), (0.09, sopra, quick), (0.2, Pose(sopra.move + vec(0, 0.06, 0), junta(sopra.turns, aba(-8)), agacha), quick), (0.32, sopra), (0.7, sopra), (1.15, solto)], 1.15, 36))

busca = Pose((0, -0.05, -0.05), junta(dict(corpo=(-2, 8, 0), peito=(-4, 26, 0), cabeca=(-2, -22, 0), chapeu=(0, 0, 8), bracoD=(-176, 0, -34), antebracoD=(-72, 0, 0), maoD=(-10, 0, 0), bracoE=(-36, 0, -16), antebracoE=(-40, 0, 0))), passo_)
arma = Pose((0.03, 0.0, -0.18), junta(dict(corpo=(-10, -14, 0), peito=(-16, -30, 0), cabeca=(4, 36, 0), chapeu=(-8, 0, -6), bracoD=(-150, 0, 44), antebracoD=(-62, 0, 0), maoD=(-26, 0, 0), bracoE=(-78, 0, -10), antebracoE=(-16, 0, 0)), aba(-8)), {'PE': (-0.1, 0, 0.16), 'PD': (0.12, 0, -0.16)})
joga = Pose((-0.03, -0.12, 0.2), junta(dict(corpo=(14, 14, 0), peito=(20, 32, 0), cabeca=(-14, -28, 0), chapeu=(12, 0, 6), bracoD=(-58, 0, -6), antebracoD=(-8, 0, 0), maoD=(24, 0, 0), bracoE=(20, 0, -22), antebracoE=(-26, 0, 0)), aba(12)), {'PE': (-0.1, 0, 0.2), 'PD': (0.12, 0, -0.1)})
f.clip('arremessar', 1.65, keyed([(0, solto), (0.36, busca, quick), (0.54, busca), (0.92, arma), (1.0, arma), (1.12, joga, heavy), (1.28, joga), (1.65, solto)], 1.65, 48))

leva = Pose((0, -0.06, -0.16), junta(dict(corpo=(-10, 0, 5), peito=(-16, 12, 0), cabeca=(-12, -8, 0), chapeu=(-14, 0, 8)), ambos(braco=(-30, 0, -34), antebraco=(-50, 0, 0)), aba(-10)), {'PE': (-0.06, 0, -0.16), 'PD': (0.08, 0, 0.06)})
f.clip('cambalear', 0.7, keyed([(0, solto), (0.12, leva, quick), (0.3, leva), (0.7, solto)], 0.7, 22))

joelho = Pose((0, -0.4, 0.02), junta(dict(corpo=(-6, 0, 4), peito=(-10, 0, 6), cabeca=(-26, 12, 0), chapeu=(-12, 0, 12)), ambos(braco=(-14, 0, -22), antebraco=(-20, 0, 0)), aba(-6)), {'PE': (-0.12, 0, 0.05), 'PD': (0.14, 0, 0.1)})
tomba = dict(corpo=(0, 0, 0), peito=(-6, 0, 0), cabeca=(-18, 0, 0), chapeu=(-14, 0, 0), bracoE=(-140, 0, -40), antebracoE=(-26, 0, 0), maoE=(0, 0, 0), bracoD=(-20, 0, 50), antebracoD=(-14, 0, 0), pernaE=(8, 0, -8), canelaE=(16, 0, 0), peE=(30, 0, 0), pernaD=(-6, 0, 10), canelaD=(34, 0, 0), peD=(26, 0, 0))
def no_chao(h, inclinado, turns, z=0.0):
    lean = (inclinado, 0, 0)
    return Pose(vec(0, h, z) - euler(*lean) @ f.bones['corpo'][0], turns, None, lean, limp=1.0)
bate_ = no_chao(0.44, 80, junta(tomba, aba(16)), 0.1)
quica = no_chao(0.52, 78, junta(tomba, dict(chapeu=(4, 0, 0)), aba(-14)), 0.1)
murcha = no_chao(0.4, 82, junta(tomba, dict(chapeu=(-20, 0, 6)), aba(30)), 0.1)
f.clip('morrer', 2.6, keyed([(0, solto), (0.3, leva, quick), (0.72, joelho), (1.0, joelho), (1.4, bate_, heavy), (1.52, quica, quick), (1.68, bate_), (2.3, murcha), (2.6, murcha)], 2.6, 62))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    for nome, pose in (('sentado', quieto), ('fim', murcha)):
        nuvem = np.concatenate([p.points for l, p in f.posed(pose)])
        print(nome, 'mais baixo', np.round(nuvem.min(axis=0), 2), 'mais alto', np.round(nuvem.max(axis=0), 2))
    for nome, pose, t in (('golpe', desce, 0), ('joga', joga, 0), ('arma', arma, 0)):
        quadro = f.frames(pose)[0]
        print(nome, 'maoE', np.round(quadro['dedosE'][1], 2), 'maoD', np.round(quadro['dedosD'][1], 2))
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6 if n not in ('golpe', 'arremessar', 'levantar', 'morrer') else 7, gap=3.0, size=(1900, 560), look=1.2, angle=60)
