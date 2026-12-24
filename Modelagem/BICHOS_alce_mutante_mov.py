from BICHOS_fera import *

f = esculpido('alce_mutante')
base = dict(pescoco=(8, 0, 0), cabeca=(0, 0, 0), mandibula=(3, 0, 0), perninha=(8, 0, 0), perninha2=(20, 0, 0))


def parado(t):
    b, s = onda(t, 2), onda(t)
    baixa = 0.5 - 0.5 * math.cos(math.tau * t)
    turns = dict(base)
    turns.update(corpo=(0.4 * b, 0, 0.8 * s), peito=(-0.8 * b, 0, 0), quadril=(0.5 * b, 0, -0.8 * s), pescoco=(10 + 20 * baixa + b, 7 * s, 0), cabeca=(4 + 14 * baixa - b, 12 * onda(t, 1, 0.1), 3 * s), mandibula=(3 + 5 * max(0, onda(t, 5)) * baixa, 3 * onda(t, 5, 0.25) * baixa, 0), barbela=(4 * onda(t, 2, 0.2), 0, 5 * onda(t, 1, -0.1)), orelhaE=(0, 14 * max(0, onda(t, 4)), 6 * s), orelhaD=(0, -14 * max(0, onda(t, 3, 0.4)), 6 * s), cauda1=(6 * onda(t, 6), 0, 0), perninha=(8 + 5 * onda(t, 3), 0, 0), perninha2=(22 + 14 * onda(t, 3, -0.1), 0, 0))
    return Pose((0.02 * s, -0.012 + 0.005 * b, 0), turns)


def andar(t):
    a, bob = onda(t, 1, 0.05), onda(t, 2, 0.1)
    turns = dict(base)
    turns.update(corpo=(0.8 * bob, 0, 1.8 * a), peito=(1.4 * bob, 3 * a, -2 * a), quadril=(-1.4 * bob, -3 * a, 2 * a), pescoco=(18 + 5 * bob, -2 * a, 0), cabeca=(2 - 4 * bob, -2 * a, 1.5 * a), barbela=(8 * onda(t, 2, -0.1), 0, 9 * onda(t, 1, -0.15)), orelhaE=(-8, 6 * bob, 0), orelhaD=(-8, -6 * bob, 0), perninha=(8 + 14 * a, 0, 0), perninha2=(24 + 18 * onda(t, 1, -0.12), 0, 0), cauda1=(4 * bob, 0, 0))
    return Pose((0.015 * a, -0.03 + 0.016 * bob, 0), turns)


def correr(t):
    g, c = onda(t, 1, 0.12), onda(t, 1, -0.13)
    turns = dict(base)
    turns.update(corpo=(4 * g, 0, 1.5 * c), peito=(-5 * c - 2, 0, 0), quadril=(9 * c + 2, 0, 0), pescoco=(16 - 7 * g, 0, 0), cabeca=(-2 + 5 * g, 0, 0), mandibula=(10 + 5 * c, 0, 0), barbela=(26 + 18 * onda(t, 1, -0.2), 0, 10 * c), orelhaE=(-14, 20, -10), orelhaD=(-14, -20, 10), perninha=(20 + 26 * g, 0, 0), perninha2=(30 + 30 * onda(t, 1, -0.05), 0, 0), cauda1=(26 + 12 * c, 0, 0))
    return Pose((0, 0.0 + 0.06 * onda(t, 1, 0.36), 0), turns)


def investir(t):
    pose = correr(t)
    g = onda(t, 1, 0.12)
    pose.turns.update(pescoco=(40 - 4 * g, 0, 0), cabeca=(26 + 4 * g, 0, 0), mandibula=(14, 0, 0), peito=(4 - 5 * onda(t, 1, -0.13), 0, 0))
    pose.move = pose.move + vec(0, -0.05, 0)
    return pose


galope = dict(TE=0.0, TD=0.12, FE=0.45, FD=0.58)
f.clip('parado', 5.0, [parado(i / 40) for i in range(40)], True)
f.clip('andar', 1.25, marcha(28, dict(TE=0.0, FE=0.23, TD=0.5, FD=0.73), 0.64, 1.7, {'F': 0.22, 'T': 0.17}, {'F': 78, 'T': 30}, andar), True, 1.7)
f.clip('correr', 0.52, marcha(26, galope, 0.27, 3.7, {'F': 0.32, 'T': 0.28}, {'F': 92, 'T': 44}, correr, {'F': 0.06, 'T': 0.05}), True, 3.7)
f.clip('investir', 0.46, marcha(26, galope, 0.27, 3.9, {'F': 0.32, 'T': 0.28}, {'F': 92, 'T': 44}, investir, {'F': 0.06, 'T': 0.05}), True, 3.9)

solto = Pose((0, -0.012, 0), base)
mira = dict(corpo=(5, 0, 0), peito=(6, 0, 0), quadril=(-6, 0, 0), pescoco=(48, 0, 0), cabeca=(30, 0, 0), mandibula=(12, 0, 0), barbela=(-30, 0, 0), orelhaE=(-10, 34, -14), orelhaD=(-10, -34, 14), cauda1=(30, 0, 0), perninha=(20, 0, 0), perninha2=(40, 0, 0))
firme = Pose((0, -0.11, -0.1), mira, dict(FE=(-0.05, 0, 0.12), FD=(0.02, 0, 0.0), TE=(-0.04, 0, -0.06), TD=(0.04, 0, -0.14)))
ergue = Pose((0, -0.1, -0.12), {**mira, 'corpo': (4, 0, -2)}, {**firme.feet, 'FD': (0.02, 0.26, 0.2)}, pitch=dict(FD=54))
raspa = Pose((0, -0.13, -0.06), {**mira, 'corpo': (6, 0, 1)}, {**firme.feet, 'FD': (0.02, 0.0, 0.16)}, pitch=dict(FD=0))
arrasta = Pose((0, -0.13, -0.02), {**mira, 'corpo': (6, 0, 1), 'cabeca': (34, 0, 4)}, {**firme.feet, 'FD': (0.02, 0.02, -0.36)}, pitch=dict(FD=48))
f.clip('raspar', 1.25, keyed([(0, solto), (0.22, firme, quick), (0.38, ergue), (0.48, raspa, heavy), (0.62, arrasta), (0.76, ergue), (0.86, raspa, heavy), (1.0, arrasta), (1.12, firme), (1.25, Pose((0, -0.15, -0.2), mira, firme.feet))], 1.25, 36))

arma = Pose((0, -0.14, -0.14), dict(corpo=(5, 10, 3), peito=(8, 12, 4), quadril=(-6, 0, 0), pescoco=(52, 26, 8), cabeca=(34, 14, 24), mandibula=(8, 0, 0), orelhaE=(-10, 30, -14), orelhaD=(-10, -30, 14)), dict(FE=(-0.08, 0, 0.1), FD=(0.1, 0, -0.04)))
gancho = Pose((0, -0.02, 0.18), dict(corpo=(-4, -10, -4), peito=(-6, -14, -6), quadril=(4, 0, 0), pescoco=(-2, -34, -8), cabeca=(-10, -20, -30), mandibula=(20, 0, 0), orelhaE=(-10, 30, -14), orelhaD=(-10, -30, 14)), dict(FE=(-0.12, 0, 0.16), FD=(0.04, 0, 0.12)))
passou = Pose((0, 0.0, 0.14), {**gancho.turns, 'pescoco': (-10, -40, -8), 'cabeca': (-14, -24, -34)}, gancho.feet)
f.clip('chifrada', 1.4, keyed([(0, solto), (0.42, arma, quick), (0.55, arma), (0.68, gancho, heavy), (0.82, passou, quick), (1.4, solto)], 1.4, 34))

junta = Pose((0, -0.12, 0.12), dict(corpo=(4, 0, 0), peito=(4, 0, 0), quadril=(8, 0, 0), pescoco=(30, 0, 0), cabeca=(6, 0, 0), mandibula=(14, 0, 0), orelhaE=(-10, 34, -14), orelhaD=(-10, -34, 14), cauda1=(20, 0, 0)), dict(TE=(0, 0, 0.24), TD=(0, 0, 0.24)))
coice = Pose((0, 0.02, 0.16), dict(corpo=(20, 0, 0), peito=(6, 0, 0), quadril=(10, 0, 0), pescoco=(26, 0, 0), cabeca=(-8, 0, 0), mandibula=(22, 0, 0), orelhaE=(-10, 34, -14), orelhaD=(-10, -34, 14), cauda1=(-30, 0, 0)), dict(TE=(0, 1.02, -0.62), TD=(0, 0.92, -0.52), FE=(0, 0, 0.1), FD=(0, 0, 0.04)), pitch=dict(TE=92, TD=88))
f.clip('coice', 1.15, keyed([(0, solto), (0.3, junta, quick), (0.4, junta), (0.52, coice, heavy), (0.62, coice), (0.86, junta), (1.15, solto)], 1.15, 30))


def tonto(t):
    s, c = onda(t), onda(t, 1, 0.25)
    return Pose((0.05 * s, -0.16 + 0.015 * c, -0.02), dict(corpo=(6, 0, 4 * s), peito=(6, 4 * c, 0), quadril=(-4, 0, -3 * s), pescoco=(44 + 5 * c, 16 * s, 10 * s), cabeca=(20 + 6 * s, 10 * c, 16 * c), mandibula=(22 + 5 * s, 0, 0), barbela=(-20, 0, 18 * s), orelhaE=(20, 0, -24), orelhaD=(20, 0, 24)), dict(FE=(-0.16, 0, 0.1), FD=(0.18, 0, -0.04), TE=(-0.1, 0, 0.06), TD=(0.12, 0, -0.06)))


f.clip('tonto', 1.8, [tonto(i / 26) for i in range(26)], True)
alto = Pose((0, 0.0, -0.06), dict(corpo=(-5, 0, 0), peito=(-6, 0, 0), quadril=(4, 0, 0), pescoco=(-16, 0, 0), cabeca=(-34, 0, 0), mandibula=(30, 0, 0), barbela=(20, 0, 0), orelhaE=(-10, 30, 0), orelhaD=(-10, -30, 0), cauda1=(20, 0, 0)), dict(FE=(-0.04, 0, 0.06), FD=(0.04, 0, 0)))
treme = Pose((0, 0.0, -0.06), {**alto.turns, 'pescoco': (-19, 3, 0), 'cabeca': (-37, 5, 3), 'mandibula': (26, 0, 0)}, alto.feet)
f.clip('bramir', 1.7, keyed([(0, solto), (0.32, alto, quick), (0.6, treme), (0.85, alto), (1.1, treme), (1.7, solto)], 1.7, 28))

cede = Pose((0, -0.52, 0.1), dict(corpo=(14, 0, -8), peito=(8, 0, -6), quadril=(4, 0, 0), pescoco=(-6, -18, 0), cabeca=(-12, 0, -10), mandibula=(26, 0, 0)), dict(FE=(-0.06, 0, 0.1), FD=(0.06, 0, -0.5), TE=(-0.05, 0, 0.1), TD=(0.06, 0, 0.0)), pitch=dict(FD=70))
chao = dict(corpo=(0, 0, 0), peito=(4, 6, 0), quadril=(-4, -6, 0), pescoco=(26, 12, 0), cabeca=(10, 4, 34), mandibula=(24, 0, 0), barbela=(0, 0, -30), orelhaE=(0, 0, 10), orelhaD=(20, 0, 30), cauda1=(10, 0, 20), perninha=(30, 0, 0), perninha2=(40, 0, 0), pernaFE=(-22, 0, 4), canelaFE=(-34, 0, 0), pataFE=(64, 0, 0), pernaFD=(4, 0, -14), canelaFD=(-50, 0, 0), pataFD=(66, 0, 0), pernaTE=(14, 0, 4), canelaTE=(26, 0, 0), pataTE=(-30, 0, 0), pernaTD=(-10, 0, -12), canelaTD=(40, 0, 0), pataTD=(-26, 0, 0))
queda = deitado(f, 1, 0.25, chao)
quica = deitado(f, 1, 0.31, {**chao, 'pescoco': (10, 4, 0), 'cabeca': (0, 0, 24)}, (0, 0, -5))
f.clip('morrer', 2.0, keyed([(0, solto), (0.4, cede, quick), (0.55, cede), (1.05, queda, heavy), (1.2, quica), (1.42, queda), (2.0, queda)], 2.0, 40))

for name, seconds, loop, stride, poses in f.clips:
    for i, pose in enumerate(poses):
        if name == 'morrer' and pose.limp > 0.5: continue
        down = sum(pose.turns.get(b, (0, 0, 0))[0] for b in ('corpo', 'peito', 'pescoco', 'cabeca'))
        roll = sum(pose.turns.get(b, (0, 0, 0))[2] for b in ('corpo', 'peito', 'pescoco', 'cabeca'))
        pose.turns['fita'] = (-down * 0.94 + 5 * onda(i / len(poses), 2 if loop else 3), 0, -roll * 0.8 + 6 * onda(i / len(poses), 1 if loop else 2, 0.2))

if __name__ == '__main__':
    for n in ('andar', 'correr', 'investir'): desliza(f, n)
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6, gap=3.0, size=(1800, 400), look=1.2)
