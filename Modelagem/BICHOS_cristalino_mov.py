from BICHOS_caverna import *

f = esculpido('cristalino')
tripe = dict(FE=0.0, MD=0.04, TE=0.0, FD=0.5, ME=0.54, TD=0.5)


def parado(t):
    b, s = onda(t, 2), onda(t)
    turns = dict(torax=(1.6 * b, 1.5 * s, 0), cabeca=(-1.5 * b + 2, 6 * onda(t, 1, 0.12), 2 * s), abdo1=(-1.4 * b, -1.5 * s, 0), abdo2=(-2.0 * b, -2.5 * s, 0), cauda=(-3 * b, -3 * onda(t, 1, -0.1), 0), **ambos(mandibula=(0, 7 * onda(t, 3) - 4, 0)))
    return Pose((0.015 * s, 0.016 * b, 0), turns)


def andar(t):
    a, bob = onda(t), onda(t, 2, 0.1)
    turns = dict(corpo=(1.2 * bob, 0, 2.2 * a), torax=(0.6 * bob, 4 * a, -1.2 * a), cabeca=(1.5 - 1.6 * bob, -5 * a, -1 * a), abdo1=(0, -4 * a, 0), abdo2=(-1.5 * bob, -4 * a, 0), cauda=(-3 * bob, -5 * a, 0), **ambos(mandibula=(0, 6 * onda(t, 2) - 5, 0)))
    return Pose((0.02 * a, 0.014 * bob, 0), turns)


def correr(t):
    a, bob = onda(t), onda(t, 2, 0.1)
    turns = dict(corpo=(3 + 2 * bob, 0, 4 * a), torax=(2 * bob, 6 * a, -2 * a), cabeca=(-5 - 2 * bob, -7 * a, -2 * a), abdo1=(-2, -6 * a, 0), abdo2=(-3 * bob - 2, -6 * a, 0), cauda=(-6 * bob, -8 * a, 0), **ambos(mandibula=(0, -20 + 5 * onda(t, 2), 0)))
    return Pose((0.03 * a, -0.03 + 0.026 * bob, 0), turns)


def abre(graus, onda_=0.0):
    return ambos(casca1=(0, 0, graus * 0.9 + onda_), casca2=(0, 0, graus + onda_), casca3=(0, 0, graus * 0.85 - onda_))


f.clip('parado', 4.0, [parado(i / 32) for i in range(32)], True)
f.clip('andar', 0.72, marcha(24, tripe, 0.62, 0.92, 0.17, 26, andar, land=-4), True, 0.92)
f.clip('correr', 0.4, marcha(20, tripe, 0.5, 1.5, 0.24, 36, correr, land=-6), True, 1.5)

solto = parado(0.0)
largo = {n + e: (s * w, 0, z) for n, w, z in (('F', 0.1, 0.06), ('M', 0.12, 0.0), ('T', 0.1, -0.06)) for s, e in lados}
recua = Pose((0, -0.09, -0.2), dict(corpo=(-5, 0, 0), torax=(-7, 0, 0), cabeca=(-8, 0, 0), abdo1=(6, 0, 0), abdo2=(8, 0, 0), cauda=(12, 0, 0), **ambos(mandibula=(-10, -44, 0))))
morde = Pose((0, 0.02, 0.42), dict(corpo=(5, 0, 0), torax=(7, 0, 0), cabeca=(6, 0, 0), abdo1=(-4, 0, 0), abdo2=(-4, 0, 0), **ambos(mandibula=(4, 22, 0))), dict(FE=(0, 0.04, 0.34), FD=(0, 0.04, 0.34)))
f.clip('bote', 1.0, keyed([(0, solto), (0.4, recua, quick), (0.5, recua), (0.6, Pose(morde.move, {**morde.turns, **ambos(mandibula=(-6, -40, 0))}, morde.feet), heavy), (0.66, morde, quick), (0.78, morde), (1.0, solto)], 1.0, 30))

arma = Pose((0, -0.2, -0.03), dict(corpo=(0, 0, 0), torax=(9, 0, 0), cabeca=(16, 0, 0), abdo1=(-9, 0, 0), abdo2=(-12, 0, 0), cauda=(-16, 0, 0), **ambos(mandibula=(8, 18, 0)), **abre(-3)), largo)
arma2 = Pose((0, -0.24, -0.03), {**arma.turns, 'torax': (12, 0, 0), 'abdo1': (-12, 0, 0)}, largo)
f.clip('armar', 1.15, keyed([(0, solto), (0.4, arma, quick), (1.15, arma2)], 1.15, 30))
solta = Pose((0, 0.1, -0.02), dict(torax=(-14, 0, 0), cabeca=(-16, 0, 0), abdo1=(14, 0, 0), abdo2=(16, 0, 0), cauda=(20, 0, 0), **ambos(mandibula=(-10, -40, 0)), **abre(20)), largo)
f.clip('disparar', 0.75, keyed([(0, arma2), (0.09, solta, quick), (0.26, solta), (0.5, Pose((0, -0.05, 0), dict(torax=(4, 0, 0), abdo1=(-4, 0, 0)), largo)), (0.75, solto)], 0.75, 26))

dobra = {}
for nome, dono, z0, z1, z2, z3 in (('F', 0, 0, 0, 0, 0), ('M', 0, 0, 0, 0, 0), ('T', 0, 0, 0, 0, 0)):
    dobra.update(ambos(**{'perna' + nome: (0, 0, 118), 'canela' + nome: (0, 0, 96), 'pata' + nome: (0, 0, 40)}))
enrolado = Pose((0, 0.04, 0.0), dict(torax=(48, 0, 0), cabeca=(56, 0, 0), abdo1=(-46, 0, 0), abdo2=(-52, 0, 0), cauda=(-56, 0, 0), **ambos(mandibula=(20, 30, 0)), **dobra), None, limp=1.0)
agacha = Pose((0, -0.16, 0), dict(torax=(10, 0, 0), cabeca=(12, 0, 0), abdo1=(-10, 0, 0), abdo2=(-12, 0, 0), cauda=(-14, 0, 0)), largo)
f.clip('enrolar', 0.62, keyed([(0, solto), (0.22, agacha, quick), (0.62, enrolado, ease)], 0.62, 22))
f.clip('bola', 0.4, [enrolado, enrolado, enrolado], True)
zonzo = lambda t: Pose((0.05 * onda(t), -0.17 + 0.012 * onda(t, 2), 0.02), dict(corpo=(17, 0, 5 * onda(t)), torax=(-10, 0, 0), cabeca=(18 + 4 * onda(t, 2), 14 * onda(t, 1, 0.2), 12 * onda(t)), abdo1=(8, 0, 0), abdo2=(6 + 3 * onda(t, 2), 0, 0), cauda=(8, 6 * onda(t), 0), **ambos(mandibula=(10, -18 + 10 * onda(t, 3), 0)), **abre(40, 3 * onda(t, 2))), {n + e: vec(*largo[n + e]) * 1.5 + (0, 0.05 * max(0.0, onda(t, 2, k * 0.21)), 0) for k, (n, s, e) in enumerate((n, s, e) for n in 'FMT' for s, e in lados)})
f.clip('desenrolar', 0.6, keyed([(0, enrolado), (0.3, Pose((0, -0.1, 0), dict(torax=(-14, 0, 0), cabeca=(-10, 0, 0), abdo1=(14, 0, 0), abdo2=(12, 0, 0), **abre(12)), largo), quick), (0.6, zonzo(0.0))], 0.6, 22))
f.clip('tonto', 1.8, [zonzo(i / 28) for i in range(28)], True)

empina = Pose((0, 0.16, -0.12), dict(corpo=(-20, 0, 0), torax=(-16, 0, 0), cabeca=(-20, 8, 0), abdo1=(8, 0, 0), **ambos(mandibula=(-10, -46, 0)), **abre(26)), dict(FE=(-0.05, 0.42, 0.2), FD=(0.05, 0.36, 0.26)))
cai = Pose((0, -0.27, 0.05), dict(corpo=(3, 0, -5), torax=(6, 0, 0), cabeca=(14, 0, -6), abdo1=(-5, 0, 0), abdo2=(-6, 0, 0), cauda=(-10, 0, 0), **abre(18), **ambos(mandibula=(12, -26, 0), pernaF=(4, 22, 32), canelaF=(0, 0, -70), pataF=(0, 0, -26), pernaM=(0, 4, 36), canelaM=(0, 0, -80), pataM=(0, 0, -16), pernaT=(-4, -26, 30), canelaT=(0, 0, -62), pataT=(0, 0, -34))), None, limp=1.0)
quica = Pose((0, -0.23, 0.05), {**cai.turns, 'corpo': (1, 0, 3)}, None, limp=1.0)
fim = Pose((0, -0.28, 0.05), {**cai.turns, 'corpo': (2, 0, -6), 'cabeca': (20, 0, -10)}, None, limp=1.0)
f.clip('morrer', 1.7, keyed([(0, solto), (0.36, empina, quick), (0.6, empina), (0.86, cai, heavy), (0.98, quica, quick), (1.12, cai), (1.7, fim)], 1.7, 44))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    frames, _ = f.frames(enrolado)
    nuvem = np.concatenate([p.points for l, p in f.posed(enrolado) if l == 'Corpo'])
    low, high = np.percentile(nuvem, 1, axis=0), np.percentile(nuvem, 99, axis=0)
    print('BOLA centro', np.round((low + high) / 2, 3), 'raio', np.round((high - low) / 2, 3))
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        if 'bola' in so:
            giros = [Pose(vec(0, 0.72, 0) - euler(a) @ vec(0, 0.36, 0.01), enrolado.turns, None, (a, 0, 0), limp=1.0) for a in (0, 60, 120, 180, 240, 300)]
            film(f, 'bola_lado', giros, gap=2.0, size=(1800, 460), look=0.7)
            film(f, 'bola_frente', giros, gap=2.0, size=(1800, 460), look=0.7, angle=0)
        if 'tonto' in so: film(f, 'tonto_frente', [zonzo(0), zonzo(0.25), zonzo(0.5), zonzo(0.75)], gap=2.6, size=(1800, 560), look=0.6, angle=20)
        for n in so: tira(f, n, 5 if n not in ('bola',) else 1, gap=2.6, size=(1800, 460), look=0.55)
