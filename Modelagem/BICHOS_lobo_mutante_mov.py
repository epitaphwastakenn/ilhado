from BICHOS_fera import *

f = esculpido('lobo_mutante')
base = dict(pescocoA=(6, 0, 0), cabecaA=(-4, 0, 0), mandibulaA=(4, 0, 0), pescocoB=(16, 0, 0), cabecaB=(14, 0, 8), mandibulaB=(12, 0, 0), cauda1=(-6, 0, 0))


def parado(t):
    b = onda(t, 2)
    s = onda(t)
    turns = dict(base)
    turns.update(corpo=(0.6 * b, 0, 1.2 * s), peito=(-1.6 * b, 0, -0.8 * s), quadril=(0.8 * b, 0, -1.0 * s), pescocoA=(5 + 2.0 * b, 9 * s, 0), cabecaA=(-4 - 2 * b, 14 * onda(t, 1, 0.08), 3 * s), pescocoB=(18 + 3 * onda(t, 2, 0.2), -4 * s, 3 * s), cabecaB=(18 + 4 * onda(t, 2, 0.3), 5 * onda(t, 1, 0.3), 10 + 5 * s), mandibulaB=(13 + 5 * b, 0, 0), mandibulaA=(5 + 3 * b, 0, 0), orelhaA=(0, 8 * onda(t, 3), 0), cauda1=(-6, 6 * s, 0), cauda2=(4, 9 * onda(t, 1, -0.12), 0), cauda3=(6, 11 * onda(t, 1, -0.24), 0))
    return Pose((0.018 * s, -0.022 + 0.006 * b, 0), turns)


def andar(t):
    a = onda(t, 1, 0.05)
    bob = onda(t, 2, 0.1)
    turns = dict(base)
    turns.update(corpo=(3, 0, 2.6 * a), peito=(3 + 2 * bob, 4.5 * a, -4 * a), quadril=(-3, -5 * a, 4 * a), pescocoA=(24 + 3 * bob, -4 * a, 2 * a), cabecaA=(-24 - 3 * bob, -2 * a, 0), mandibulaA=(8 + 3 * bob, 0, 0), pescocoB=(26 + 4 * onda(t, 2, -0.1), 4 * a, 5 * onda(t, 1, -0.15)), cabecaB=(12 + 6 * onda(t, 2, -0.2), 6 * a, 14 + 7 * onda(t, 1, -0.2)), mandibulaB=(16 + 6 * onda(t, 2, -0.25), 0, 0), orelhaA=(-16, 0, 0), cauda1=(4, 7 * a, 0), cauda2=(8, 10 * onda(t, 1, -0.1), 0), cauda3=(8, 12 * onda(t, 1, -0.2), 0))
    return Pose((0.012 * a, -0.085 + 0.012 * bob, 0), turns)


def correr(t):
    g = onda(t, 1, 0.12)
    c = onda(t, 1, -0.13)
    turns = dict(base)
    turns.update(corpo=(5 * g, 0, 2 * c), peito=(-9 * c - 2, 0, -2 * c), quadril=(15 * c + 4, 0, 0), pescocoA=(16 - 9 * g + 5 * c, 3, 0), cabecaA=(-20 + 4 * g, -3, 0), mandibulaA=(17 + 6 * c, 0, 0), pescocoB=(10 + 11 * onda(t, 1, -0.05), 7 * c, 7 * onda(t, 1, 0.05)), cabecaB=(4 + 15 * onda(t, 1, -0.18), 5 * g, 8 + 12 * onda(t, 1, -0.1)), mandibulaB=(26 + 14 * onda(t, 1, -0.25), 0, 0), orelhaA=(-34, 0, 0), orelhaB=(-20 + 16 * c, 0, 0), cauda1=(-32 + 10 * c, 4 * g, 0), cauda2=(-10 + 12 * g, 0, 0), cauda3=(-8 - 14 * c, 0, 0))
    return Pose((0, 0.0 + 0.055 * onda(t, 1, 0.36), 0), turns)


f.clip('parado', 3.6, [parado(i / 28) for i in range(28)], True)
f.clip('andar', 0.9, marcha(24, dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74), 0.64, 1.02, {'F': 0.12, 'T': 0.1}, {'F': 72, 'T': 34}, andar), True, 1.02)
f.clip('correr', 0.42, marcha(24, dict(TE=0.0, TD=0.1, FE=0.44, FD=0.55), 0.27, 2.5, {'F': 0.2, 'T': 0.17}, {'F': 86, 'T': 46}, correr, {'F': 0.05, 'T': 0.04}), True, 2.5)

pe = dict(FE=(0, 0, 0.03), FD=(0, 0, 0.0), TE=(0, 0, 0.0), TD=(0, 0, 0.05))
solto = Pose((0, -0.022, 0), base)


def rosnar(t):
    r = 1.6 * onda(t, 9)
    b = onda(t)
    return Pose((0, -0.12 + 0.008 * b, -0.03), dict(corpo=(5, 0, 0), peito=(6 + b, 0, 0), quadril=(-5, 0, 0), pescocoA=(26 + b, 0, 0), cabecaA=(-25 + r * 0.5, 0, r), mandibulaA=(17 + r, 0, 0), pescocoB=(8 + 2 * b, -12, 0), cabecaB=(-14 + r, -16, -8 + r), mandibulaB=(26 - r, 0, 0), orelhaA=(-40, 0, 0), orelhaB=(-24, 0, 0), cauda1=(-26, 5 * b, 0), cauda2=(-8, 8 * b, 0)), dict(FE=(-0.04, 0, 0.05), FD=(0.04, 0, 0.0), TE=(-0.03, 0, 0), TD=(0.03, 0, 0.04)))


f.clip('rosnar', 1.4, [rosnar(i / 36) for i in range(36)], True)

baixo = Pose((0, -0.27, -0.16), dict(corpo=(9, 0, 0), peito=(4, 0, 0), quadril=(-14, 0, 0), pescocoA=(18, 0, 0), cabecaA=(-26, 0, 0), mandibulaA=(20, 0, 0), pescocoB=(-6, -14, 0), cabecaB=(-14, -18, -10), mandibulaB=(32, 0, 0), orelhaA=(-46, 0, 0), orelhaB=(-30, 0, 0), cauda1=(-34, 0, 0), cauda2=(-6, 0, 0)), dict(FE=(-0.03, 0, 0.1), FD=(0.03, 0, 0.06), TE=(-0.03, 0, 0.05), TD=(0.03, 0, 0.09)))
fundo = Pose((0, -0.31, -0.24), {**baixo.turns, 'cabecaA': (-32, 0, 0), 'mandibulaA': (34, 0, 0), 'cabecaB': (-20, -18, -6), 'quadril': (-18, 0, 0)}, baixo.feet)
f.clip('armar', 0.6, keyed([(0, solto), (0.24, baixo, quick), (0.46, fundo), (0.6, fundo)], 0.6, 15))

salto = Pose((0, 0.02, 0.08), dict(corpo=(-14, 0, 0), peito=(-10, 0, 0), quadril=(12, 0, 0), pescocoA=(2, 0, 0), cabecaA=(-18, 0, 0), mandibulaA=(38, 0, 0), pescocoB=(-8, -8, 0), cabecaB=(-8, -10, -6), mandibulaB=(34, 0, 0), orelhaA=(-52, 0, 0), orelhaB=(-40, 0, 0), cauda1=(-26, 0, 0), cauda2=(-20, 0, 0)), dict(FE=(-0.02, 0.28, 0.3), FD=(0.02, 0.24, 0.24), TE=(0, 0.04, -0.34), TD=(0, 0.02, -0.28)), pitch=dict(FE=30, FD=40, TE=70, TD=70))
voo = Pose((0, 0.02, 0.1), {**salto.turns, 'corpo': (-2, 0, 0), 'quadril': (-6, 0, 0), 'mandibulaA': (46, 0, 0), 'mandibulaB': (46, 0, 0), 'pescocoA': (8, 0, 0)}, dict(FE=(-0.02, 0.3, 0.42), FD=(0.02, 0.27, 0.36), TE=(0, 0.26, -0.3), TD=(0, 0.23, -0.2)), pitch=dict(FE=4, FD=8, TE=80, TD=76))
desce = Pose((0, -0.04, 0.12), dict(corpo=(12, 0, 0), peito=(6, 0, 0), quadril=(-14, 0, 0), pescocoA=(24, 8, 0), cabecaA=(6, 8, 10), mandibulaA=(2, 0, 0), pescocoB=(14, -10, 0), cabecaB=(-2, -14, -10), mandibulaB=(36, 0, 0), orelhaA=(-52, 0, 0), cauda1=(-40, 0, 0), cauda2=(-12, 0, 0)), dict(FE=(-0.03, 0.06, 0.26), FD=(0.03, 0.04, 0.2), TE=(0, 0.3, 0.0), TD=(0, 0.26, 0.08)), pitch=dict(FE=-6, FD=-4, TE=50, TD=46))
f.clip('bote', 0.5, keyed([(0, fundo), (0.1, salto, quick), (0.28, voo), (0.4, desce), (0.5, desce)], 0.5, 16))
pousa = Pose((0, -0.2, 0.06), dict(corpo=(10, 0, 0), peito=(6, 0, 0), quadril=(-10, 0, 0), pescocoA=(24, 10, 0), cabecaA=(-6, 12, 14), mandibulaA=(6, 0, 0), pescocoB=(20, -8, 0), cabecaB=(6, -10, 8), mandibulaB=(6, 0, 0), orelhaA=(-30, 0, 0), cauda1=(-10, 0, 0)), dict(FE=(-0.05, 0, 0.14), FD=(0.05, 0, 0.04), TE=(-0.02, 0, 0.1), TD=(0.02, 0, 0.16)))
f.clip('aterrar', 0.7, keyed([(0, desce), (0.12, pousa, quick), (0.32, pousa), (0.7, solto)], 0.7, 16))

puxa = Pose((0, -0.1, -0.12), dict(corpo=(0, -6, 0), peito=(-4, -8, 0), quadril=(-4, 0, 0), pescocoA=(-20, -16, 0), cabecaA=(-14, -8, 0), mandibulaA=(40, 0, 0), pescocoB=(12, 0, 0), cabecaB=(0, -8, 0), mandibulaB=(22, 0, 0), orelhaA=(-46, 0, 0), cauda1=(-24, 0, 0)), pe)
crava = Pose((0, -0.12, 0.16), dict(corpo=(6, 6, 0), peito=(8, 10, 0), quadril=(-6, 0, 0), pescocoA=(30, 14, 0), cabecaA=(-22, 6, 14), mandibulaA=(0, 0, 0), pescocoB=(-22, 14, 0), cabecaB=(-18, 0, 0), mandibulaB=(44, 0, 0), orelhaA=(-50, 0, 0), cauda1=(-34, 0, 0)), dict(FE=(0, 0, 0.18), FD=(0, 0, 0), TE=(0, 0, 0), TD=(0, 0, 0.05)))
crava2 = Pose((0, -0.12, 0.2), dict(corpo=(6, -8, 0), peito=(8, -12, 0), quadril=(-6, 0, 0), pescocoA=(4, -20, 0), cabecaA=(-10, -4, 0), mandibulaA=(24, 0, 0), pescocoB=(24, -16, 0), cabecaB=(-14, -14, -20), mandibulaB=(0, 0, 0), orelhaA=(-40, 0, 0), cauda1=(-34, 0, 0)), dict(FE=(0, 0, 0.18), FD=(0, 0, 0.14), TE=(0, 0, 0), TD=(0, 0, 0.05)))
f.clip('morder', 1.15, keyed([(0, solto), (0.34, puxa, quick), (0.42, puxa), (0.5, crava, heavy), (0.6, crava), (0.74, crava2, quick), (0.84, crava2), (1.15, solto)], 1.15, 28))

alto = Pose((0, -0.03, -0.05), dict(corpo=(-6, 0, 0), peito=(-8, 0, 0), quadril=(4, 0, 0), pescocoA=(-44, 4, 0), cabecaA=(-34, 0, 0), mandibulaA=(24, 0, 0), pescocoB=(-10, -8, 0), cabecaB=(-26, -8, 0), mandibulaB=(28, 0, 0), orelhaA=(-52, 0, 0), orelhaB=(-30, 0, 0), cauda1=(6, 0, 0)), pe)
alto2 = Pose((0, -0.02, -0.06), {**alto.turns, 'pescocoA': (-50, -6, 0), 'cabecaA': (-38, 0, 0), 'pescocoB': (-16, -2, 0), 'cabecaB': (-32, -6, 0)}, pe)
f.clip('uivar', 2.0, keyed([(0, solto), (0.4, alto, quick), (1.0, alto2), (1.5, alto), (2.0, solto)], 2.0, 30))

cede = Pose((0, -0.3, 0.02), dict(corpo=(8, 0, -14), peito=(10, 0, -6), quadril=(4, 0, 0), pescocoA=(-14, -14, 0), cabecaA=(-24, 0, -14), mandibulaA=(30, 0, 0), pescocoB=(34, 6, 0), cabecaB=(26, 0, 20), mandibulaB=(26, 0, 0), cauda1=(-10, 0, 0)), dict(FE=(-0.05, 0, 0.12), FD=(0.03, 0, -0.1), TE=(-0.05, 0, 0.1), TD=(0.04, 0, -0.04)), tilt=(0, 0, 0))
chao = dict(corpo=(0, 0, 0), peito=(6, 4, 0), quadril=(-4, -4, 0), pescocoA=(18, 10, 6), cabecaA=(10, 0, 20), mandibulaA=(26, 0, 0), pescocoB=(14, -52, 0), cabecaB=(16, -30, 6), mandibulaB=(22, 0, 0), cauda1=(10, 0, 14), cauda2=(12, 0, 12), cauda3=(10, 0, 0), orelhaA=(-20, 0, 0), pernaFE=(-26, 0, 6), canelaFE=(-28, 0, 0), pataFE=(50, 0, 0), pernaFD=(-6, 0, 10), canelaFD=(-40, 0, 0), pataFD=(56, 0, 0), pernaTE=(16, 0, 4), canelaTE=(22, 0, 0), pataTE=(-20, 0, 0), pernaTD=(-6, 0, 8), canelaTD=(34, 0, 0), pataTD=(-26, 0, 0))
queda = deitado(f, 1, 0.17, chao)
quica = deitado(f, 1, 0.2, {**chao, 'pescocoA': (-6, 10, 0), 'cabecaA': (0, 0, 8), 'pescocoB': (4, -34, 0)}, (0, 0, -6))
f.clip('morrer', 1.5, keyed([(0, solto), (0.22, cede, quick), (0.62, queda, heavy), (0.76, quica), (0.94, queda), (1.5, queda)], 1.5, 34))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 6, gap=2.15 if n not in ('bote', 'correr') else 2.6, size=(1800, 330), look=0.62)
