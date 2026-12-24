from BICHOS_fera import *

f = esculpido('urso_mutante')
base = dict(pescoco=(10, 0, 0), cabeca=(4, 0, 0), mandibula=(3, 0, 0))


def parado(t):
    b, s = onda(t, 2), onda(t)
    turns = dict(base)
    turns.update(corpo=(0.6 * b, 0, 1.4 * s), peito=(-1.6 * b, 0, -0.6 * s), quadril=(0.8 * b, 0, -1.2 * s), pescoco=(16 + 2 * b, 8 * s, 0), cabeca=(6 - 2 * b, 12 * onda(t, 1, 0.08), 4 * s), mandibula=(6 + 5 * b, 0, 0), orelhaE=(0, 8 * onda(t, 3), 0), orelhaD=(0, -8 * onda(t, 3, 0.3), 0), hastes=(1.5 * b, 0, 1.5 * b), fornalhaE=(1.5 * b, 0, 1.0 * b), fornalhaD=(1.5 * b, 0, -1.0 * b))
    return Pose((0.03 * s, -0.02 + 0.012 * b, 0), turns)


def andar(t):
    a, bob = onda(t, 1, 0.05), onda(t, 2, 0.08)
    turns = dict(base)
    turns.update(corpo=(1.0 * bob, 0, 4 * a), peito=(2 * bob, 6 * a, -4 * a), quadril=(-2 * bob, -6 * a, 3 * a), pescoco=(20 + 4 * bob, -5 * a, 2 * a), cabeca=(4 - 3 * bob, -3 * a, 4 * onda(t, 1, -0.1)), mandibula=(10 + 5 * bob, 0, 0), hastes=(4 * bob, 0, 4 * a), orelhaE=(6 * bob, 0, 0), orelhaD=(6 * bob, 0, 0))
    return Pose((0.05 * a, -0.05 + 0.025 * bob, 0), turns)


def correr(t):
    g, c = onda(t, 1, 0.12), onda(t, 1, -0.13)
    turns = dict(base)
    turns.update(corpo=(6 * g, 0, 2.5 * c), peito=(-8 * c - 2, 0, 0), quadril=(14 * c + 3, 0, 0), pescoco=(14 - 8 * g, 0, 0), cabeca=(-8 + 5 * g, 0, 4 * c), mandibula=(24 + 7 * c, 0, 0), hastes=(10 * g, 0, 6 * c), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0))
    return Pose((0, 0.0 + 0.09 * onda(t, 1, 0.36), 0), turns)


f.clip('parado', 4.2, [parado(i / 34) for i in range(34)], True)
f.clip('andar', 1.35, marcha(28, dict(TE=0.0, FE=0.22, TD=0.5, FD=0.72), 0.66, 1.55, {'F': 0.17, 'T': 0.14}, {'F': 58, 'T': 40}, andar), True, 1.55)
f.clip('correr', 0.56, marcha(26, dict(TE=0.0, TD=0.12, FE=0.44, FD=0.57), 0.32, 3.1, {'F': 0.3, 'T': 0.26}, {'F': 74, 'T': 52}, correr, {'F': 0.08, 'T': 0.05}), True, 3.1)

solto = Pose((0, -0.02, 0), base)
arma = Pose((-0.12, -0.05, -0.18), dict(corpo=(-6, 12, 8), peito=(-10, 20, 8), quadril=(2, 0, -4), pescoco=(4, -20, 0), cabeca=(-6, -16, 0), mandibula=(30, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0)), dict(FD=(0.42, 1.62, 0.18), FE=(-0.12, 0, 0.12), TE=(-0.06, 0, 0), TD=(0.08, 0, -0.08)), pitch=dict(FD=-34))
corta = Pose((-0.1, -0.16, 0.24), dict(corpo=(8, -14, -4), peito=(8, -26, -8), quadril=(-6, 0, 0), pescoco=(6, 20, 0), cabeca=(-12, 12, 0), mandibula=(38, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0)), dict(FD=(-0.62, 0.62, 0.78), FE=(-0.16, 0, 0.2), TE=(-0.06, 0, 0), TD=(0.08, 0, -0.08)), pitch=dict(FD=20))
baixa = Pose((-0.06, -0.14, 0.22), {**corta.turns, 'peito': (10, -20, -4), 'mandibula': (20, 0, 0)}, dict(FD=(-0.5, 0.0, 0.5), FE=(-0.16, 0, 0.2), TE=(-0.06, 0, 0), TD=(0.08, 0, -0.08)))
f.clip('patada', 1.7, keyed([(0, solto), (0.5, arma, quick), (0.72, arma), (0.86, corta, heavy), (1.02, baixa, quick), (1.2, baixa), (1.7, solto)], 1.7, 40))

pe = dict(TE=(-0.1, 0, 0.12), TD=(0.1, 0, 0.12))
alto = dict(corpo=(-58, 0, 0), quadril=(10, 0, 0), peito=(-6, 0, 0), pescoco=(34, 0, 0), cabeca=(24, 0, 0), mandibula=(34, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0))
encolhe = Pose((0, -0.3, -0.24), dict(corpo=(-8, 0, 0), peito=(-4, 0, 0), quadril=(-8, 0, 0), pescoco=(16, 0, 0), cabeca=(0, 0, 0), mandibula=(14, 0, 0)), {**pe, 'FE': (0, 0.0, 0.06), 'FD': (0, 0, 0.06)})
empina = Pose((0, 0.34, -0.42), alto, {**pe, 'FE': (-0.12, 2.4, -0.1), 'FD': (0.16, 2.6, -0.12)}, pitch=dict(FE=-52, FD=-62))
empina2 = Pose((0, 0.4, -0.46), {**alto, 'corpo': (-64, 0, 0), 'cabeca': (14, 0, 0), 'mandibula': (44, 0, 0)}, {**pe, 'FE': (-0.16, 2.95, -0.38), 'FD': (0.2, 3.1, -0.42)}, pitch=dict(FE=-78, FD=-84))
bate = Pose((0, -0.34, 0.28), dict(corpo=(12, 0, 0), peito=(12, 0, 0), quadril=(-14, 0, 0), pescoco=(8, 0, 0), cabeca=(-22, 0, 0), mandibula=(40, 0, 0), hastes=(20, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0)), {**pe, 'FE': (-0.12, 0, 0.5), 'FD': (0.12, 0, 0.5)})
f.clip('esmagar', 2.9, keyed([(0, solto), (0.3, encolhe), (0.85, empina, quick), (1.3, empina2), (1.5, bate, heavy), (1.66, Pose(bate.move + vec(0, 0.06, 0), bate.turns, bate.feet), quick), (1.85, bate), (2.2, bate), (2.9, solto)], 2.9, 62))

urra = Pose((0, 0.0, -0.1), dict(corpo=(-6, 0, 0), peito=(-10, 0, 0), quadril=(4, 0, 0), pescoco=(-12, 0, 0), cabeca=(-22, 0, 0), mandibula=(46, 0, 0), orelhaE=(-34, 0, 0), orelhaD=(-34, 0, 0), hastes=(-10, 0, 0)), dict(FE=(-0.12, 0, 0.12), FD=(0.12, 0, 0.12)))
urra2 = Pose((0, 0.0, -0.08), {**urra.turns, 'pescoco': (-8, 14, 0), 'cabeca': (-20, 8, 6)}, urra.feet)
urra3 = Pose((0, 0.0, -0.08), {**urra.turns, 'pescoco': (-8, -14, 0), 'cabeca': (-20, -8, -6)}, urra.feet)
f.clip('rugir', 2.2, keyed([(0, solto), (0.35, urra, quick), (0.7, urra2), (1.15, urra3), (1.5, urra), (2.2, solto)], 2.2, 40))


def arfar(t):
    b, s = onda(t, 2), onda(t)
    return Pose((0, -0.36 + 0.03 * b, 0.02), dict(corpo=(12 + 1.5 * b, 0, 2 * s), peito=(10 - 3 * b, 0, 0), quadril=(-12, 0, 0), pescoco=(27 + 4 * b, 6 * s, 0), cabeca=(9 - 5 * b, 6 * s, 6 * s), mandibula=(26 + 9 * b, 0, 0), orelhaE=(16, 0, -16), orelhaD=(16, 0, 16), fornalhaE=(-6 - 3 * b, 0, 9 + 3 * b), fornalhaD=(-6 - 3 * b, 0, -9 - 3 * b), hastes=(3 * b, 0, 0)), dict(FE=(-0.14, 0, 0.24), FD=(0.14, 0, 0.2), TE=(-0.08, 0, 0.1), TD=(0.08, 0, 0.1)))


f.clip('arfar', 1.7, [arfar(i / 28) for i in range(28)], True)


def tonto(t):
    s, c = onda(t), onda(t, 1, 0.25)
    pose = arfar(t)
    pose.move = vec(0.08 * s, -0.24 + 0.02 * c, -0.04)
    pose.turns.update(corpo=(6, 0, 5 * s), pescoco=(22 + 5 * c, 14 * s, 10 * s), cabeca=(6, 10 * c, 14 * c), fornalhaE=(0, 0, 0), fornalhaD=(0, 0, 0))
    return pose


f.clip('tonto', 1.9, [tonto(i / 28) for i in range(28)], True)

cede = Pose((0, -0.5, 0.05), dict(corpo=(10, 0, -6), peito=(8, 0, -4), quadril=(-6, 0, 0), pescoco=(-10, -10, 0), cabeca=(-20, 0, -8), mandibula=(40, 0, 0)), dict(FE=(-0.16, 0, 0.3), FD=(0.2, 0, 0.22), TE=(-0.1, 0, 0.1), TD=(0.12, 0, 0.1)))
chao = dict(corpo=(0, 0, 0), peito=(4, 4, 0), quadril=(-4, -4, 0), pescoco=(24, 10, 0), cabeca=(8, 0, 20), mandibula=(24, 0, 0), orelhaE=(10, 0, 0), orelhaD=(10, 0, 20), hastes=(0, 0, 0), pernaFE=(-24, 0, 6), canelaFE=(-26, 0, 0), pataFE=(36, 0, 0), pernaFD=(-44, 0, -16), canelaFD=(-20, 0, 0), pataFD=(30, 0, 0), pernaTE=(-10, 0, 4), canelaTE=(24, 0, 0), pataTE=(10, 0, 0), pernaTD=(-30, 0, -12), canelaTD=(40, 0, 0), pataTD=(10, 0, 0))
queda = deitado(f, 1, 0.52, chao)
quica = deitado(f, 1, 0.57, {**chao, 'pescoco': (10, 4, 0)}, (0, 0, -4))
f.clip('morrer', 2.6, keyed([(0, solto), (0.5, cede, quick), (0.9, cede), (1.5, queda, heavy), (1.66, quica), (1.9, queda), (2.6, queda)], 2.6, 48))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6 if n != 'esmagar' else 8, gap=3.4, size=(1800, 420), look=1.3)
