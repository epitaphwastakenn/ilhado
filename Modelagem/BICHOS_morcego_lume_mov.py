from BICHOS_caverna import *

f = esculpido('morcego_lume')


def posto(h, turns, tilt, x=0.0, z=0.0): return Pose(vec(x, h, z) - euler(*tilt) @ f.bones['corpo'][0], turns, None, tilt)


def bate(t, ganho=1.0, meio=0.0, dobra=1.0):
    a, b, c = onda(t), onda(t, 1, -0.11), onda(t, 1, -0.2)
    sobe = max(0.0, -onda(t, 1, 0.25))
    return ambos(braco=(0, 10 * dobra * sobe - 4, meio + 40 * a * ganho), antebraco=(0, 26 * dobra * sobe, 22 * b * ganho), dedo1=(0, -20 * dobra * sobe, 20 * c * ganho), dedo2=(0, -14 * dobra * sobe, 22 * c * ganho), dedo3=(0, -6 * dobra * sobe, 14 * c * ganho), ponta1=(0, -8 * dobra * sobe, 16 * c * ganho), ponta2=(0, -6 * dobra * sobe, 16 * c * ganho))


def voar(t):
    a = onda(t)
    return Pose((0, -0.055 * onda(t, 1, -0.05), 0), dict(corpo=(8 + 4 * a, 0, 0), quadril=(-6 - 5 * a, 0, 0), cabeca=(-8 - 5 * a, 0, 0), mandibula=(6 + 5 * onda(t, 1, 0.2), 0, 0), bolsa=(6 * a, 0, 0), **ambos(orelha=(-16 - 6 * a, 0, 6)), **bate(t)))


def pairar(t):
    a = onda(t)
    return Pose((0, -0.06 * onda(t, 1, -0.05), 0), dict(corpo=(-34 + 4 * a, 0, 0), quadril=(22 - 6 * a, 0, 0), cabeca=(26 - 4 * a, 0, 0), mandibula=(16 + 6 * a, 0, 0), bolsa=(8 * a, 0, 0), **ambos(orelha=(-6 - 5 * a, 0, 4)), **bate(t, 1.12, 0, 1.3)))


def planar(t):
    a = onda(t, 2)
    return Pose((0, 0.012 * onda(t), 0), dict(corpo=(4, 0, 3 * onda(t)), quadril=(-8, 0, 0), cabeca=(-6, 0, -3 * onda(t)), mandibula=(10, 0, 0), **ambos(orelha=(-24, 0, 6), braco=(0, -6, -10 + 2 * a), antebraco=(0, 6, -4 + 3 * a), dedo1=(0, -4, 6 + 4 * onda(t, 4)), dedo2=(0, 0, 6 + 5 * onda(t, 4, 0.1)), dedo3=(0, 0, 4 * onda(t, 4, 0.2)))))


def fechada(mais=0.0, solta=0.0):
    return ambos(braco=angulos(euler(0, 0, 70 - solta * 40) @ euler(0, -58 + solta * 34, 0)), antebraco=(0, 112 - 70 * solta, 0), dedo1=(0, -124 + 80 * solta, mais), dedo2=(0, -94 + 60 * solta, mais), dedo3=(0, -62 + 44 * solta, mais), ponta1=(0, -10, 0), ponta2=(0, -8, 0))


def pendurado(t):
    s, b = onda(t), onda(t, 2)
    vira = 34 * math.sin(math.tau * t) * abs(math.sin(math.tau * t))
    return posto(0.62, dict(quadril=(2 * b, 0, 0), cabeca=(64 + 3 * b, 0, vira), mandibula=(3 + 3 * b, 0, 0), bolsa=(3 * b, 0, 0), **ambos(orelha=(-10 - 14 * max(0, onda(t, 3)) ** 5, 0, 4)), **fechada(2 * b)), (90, 180, 2.6 * s), 0.018 * s, 0.008 * b)


f.clip('voar', 0.42, [voar(i / 20) for i in range(20)], True)
f.clip('pairar', 0.36, [pairar(i / 20) for i in range(20)], True)
f.clip('planar', 1.6, [planar(i / 24) for i in range(24)], True)
f.clip('pendurado', 4.2, [pendurado(i / 40) for i in range(40)], True)

dorme = pendurado(0.0)
espia = posto(0.62, {**dorme.turns, 'cabeca': (84, 0, 0), 'mandibula': (24, 0, 0), **ambos(orelha=(-34, 0, -14)), **fechada(0, 0.22)}, (90, 180, 0))
abre1 = posto(0.6, {**dorme.turns, 'cabeca': (90, 0, 0), 'mandibula': (38, 0, 0), **ambos(orelha=(-10, 0, 8)), **fechada(0, 0.66)}, (84, 180, 0))
f.clip('acordar', 0.8, keyed([(0, dorme), (0.16, espia, quick), (0.3, Pose(espia.move, {**espia.turns, 'cabeca': (82, 0, 12)}, None, espia.tilt)), (0.42, Pose(espia.move, {**espia.turns, 'cabeca': (82, 0, -12)}, None, espia.tilt)), (0.66, abre1, quick), (0.8, abre1)], 0.8, 28))


def queda(t):
    v = onda(t, 2)
    return posto(0.55, dict(corpo=(0, 0, 0), quadril=(-6, 0, 0), cabeca=(12 + 2 * v, 0, 0), mandibula=(20, 0, 0), **ambos(orelha=(-46, 0, 10), braco=(0, -64, 12 + 3 * v), antebraco=(0, 60, 0), dedo1=(0, -66, 4 * v), dedo2=(0, -46, 5 * v), dedo3=(0, -26, 5 * v))), (86, 180, 0))


f.clip('queda', 0.3, [queda(i / 10) for i in range(10)], True)
estala = posto(0.57, dict(corpo=(0, 0, 0), quadril=(40, 0, 0), cabeca=(30, 0, 0), mandibula=(46, 0, 0), bolsa=(-10, 0, 0), **ambos(orelha=(6, 0, 10), braco=(0, 12, -34), antebraco=(0, -8, -14), dedo1=(0, 10, -12), dedo2=(0, 4, -16), dedo3=(0, -8, -12), ponta1=(0, 0, -14), ponta2=(0, 0, -14))), (-46, 0, 0))
meio_ = posto(0.55, dict(corpo=(0, 0, 0), cabeca=(14, 0, 0), mandibula=(34, 0, 0), **ambos(braco=(0, -24, 0), antebraco=(0, 24, 0), dedo1=(0, -24, 0), dedo2=(0, -16, 0))), (20, 0, 0))
f.clip('abrir', 0.5, keyed([(0, meio_), (0.08, estala, quick), (0.24, estala), (0.5, pairar(0.0))], 0.5, 18))

recua = Pose((0, 0.1, -0.16), dict(corpo=(-30, 0, 0), quadril=(16, 0, 0), cabeca=(6, 0, 0), mandibula=(42, 0, 0), **ambos(orelha=(-20, 0, 6), braco=(0, 14, -44), antebraco=(0, 14, -10), dedo1=(0, 6, -10), dedo2=(0, 4, -14), dedo3=(0, 0, -10))))
morde = Pose((0, -0.02, 0.3), dict(corpo=(16, 0, 0), quadril=(-14, 0, 0), cabeca=(-20, 0, 0), mandibula=(52, 0, 0), **ambos(orelha=(-46, 0, 8), braco=(0, -34, 34), antebraco=(0, 30, 12), dedo1=(0, -30, 10), dedo2=(0, -20, 14), dedo3=(0, -10, 10))))
fecha = Pose((0, -0.02, 0.32), {**morde.turns, 'mandibula': (0, 0, 0), 'cabeca': (4, 0, 0)})
f.clip('morder', 0.62, keyed([(0, pairar(0.0)), (0.2, recua, quick), (0.34, morde, heavy), (0.4, fecha, quick), (0.62, voar(0.0))], 0.62, 22))


def tonto(t):
    a, c = onda(t, 3), onda(t)
    turns = dict(corpo=(-16 + 8 * c, 0, 24 * c), quadril=(18, 0, 0), cabeca=(20 + 10 * onda(t, 2), 14 * c, 20 * onda(t, 1, 0.2)), mandibula=(26 + 8 * a, 0, 0), **ambos(orelha=(16, 0, 24)))
    for e, fase in (('E', 0.0), ('D', 0.17)):
        sg = 1 if e == 'E' else -1
        w = onda(t, 3, fase)
        turns['braco' + e] = (0, 0, sg * (8 + 24 * w))
        turns['antebraco' + e] = (0, sg * 34, sg * 14 * w)
        turns['dedo1' + e] = (0, sg * -34, sg * 18 * w)
        turns['dedo2' + e] = (0, sg * -24, sg * 20 * w)
        turns['dedo3' + e] = (0, sg * -10, sg * 12 * w)
    return Pose((0.05 * c, 0.03 * a, 0), turns)


f.clip('tonto', 1.1, [tonto(i / 30) for i in range(30)], True)

choque = Pose((0, 0.05, 0), dict(corpo=(-20, 0, 14), cabeca=(-30, 0, 0), mandibula=(50, 0, 0), **ambos(orelha=(20, 0, 20), braco=(0, 10, -30), antebraco=(0, 0, -10), dedo1=(0, 6, -12), dedo2=(0, 2, -16))))
cai = posto(0.5, dict(corpo=(0, 0, 0), quadril=(20, 0, 0), cabeca=(-26, 14, 0), mandibula=(34, 0, 0), **ambos(orelha=(10, 0, 20), braco=(0, -10, 60), antebraco=(0, 34, 26), dedo1=(0, -40, 34), dedo2=(0, -28, 40), dedo3=(0, -14, 30))), (0, 40, 176))
chao = posto(0.115, dict(corpo=(0, 0, 0), quadril=(8, 0, 0), cabeca=(-18, 26, 14), mandibula=(30, 0, 0), bolsa=(0, 0, 0), bracoE=(0, -26, 10), antebracoE=(0, 40, 2), dedo1E=(0, -52, -4), dedo2E=(0, -34, 0), dedo3E=(0, -16, 0), bracoD=(0, -6, -8), antebracoD=(0, -14, 6), dedo1D=(0, 26, 0), dedo2D=(0, 20, 2), dedo3D=(0, 6, 0), **ambos(orelha=(10, 0, 26))), (0, 40, 180))
f.clip('morrer', 1.5, keyed([(0, voar(0.0)), (0.14, choque, quick), (0.5, cai), (0.8, chao, heavy), (0.88, Pose(chao.move + vec(0, 0.05, 0), chao.turns, None, (0, 40, 176)), quick), (1.0, chao), (1.5, chao)], 1.5, 44))

if __name__ == '__main__':
    for nome, pose in (('pendurado', dorme), ('chao', chao)):
        nuvem = np.concatenate([p.points for l, p in f.posed(pose)])
        print(nome, 'mais baixo', np.round(nuvem.min(axis=0), 2), 'mais alto', np.round(nuvem.max(axis=0), 2))
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6, gap=2.4 if n not in ('pendurado', 'acordar', 'queda') else 1.4, size=(1800, 460), look=0.55, angle=30)
