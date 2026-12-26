from BICHOS_caverna import *

f = esculpido('aranha_geodo')
passada = {'1E': 0.0, '2D': 0.04, '3E': 0.02, '4D': 0.06, '1D': 0.5, '2E': 0.54, '3D': 0.52, '4E': 0.56}
nomes = [n + e for n in '1234' for e in 'ED']


def boca(abre=0.0, morde=0.0):
    return ambos(queli=(-10 * abre + 14 * morde, 0, -8 * abre), presa=(-46 * abre + 20 * morde, 0, 0))


def palpos(t):
    return dict(palpoE=(6 * onda(t, 2), 0, 0), palpoD=(-6 * onda(t, 2), 0, 0), palpo2E=(12 * onda(t, 2, 0.1), 0, 0), palpo2D=(-12 * onda(t, 2, 0.1), 0, 0))


def parado(t):
    b, s = onda(t, 2), onda(t)
    pose = Pose((0.012 * s, 0.018 * b, 0), dict(corpo=(1.2 * b, 1.5 * s, 0), abdomen=(-2.6 * b - 2, -1.5 * s, 0), fiandeira=(4 * onda(t, 3), 0, 0), **palpos(t), **boca(0.12 + 0.1 * onda(t, 3))))
    toca = max(0.0, onda(t, 1, 0.1)) ** 6
    pose.feet['1E'] = vec(0.0, 0.16 * toca, 0.12 * toca)
    toca = max(0.0, onda(t, 1, 0.55)) ** 6
    pose.feet['3D'] = vec(0.05 * toca, 0.12 * toca, 0.0)
    return pose


def andar(t):
    a, bob = onda(t), onda(t, 2, 0.1)
    return Pose((0.016 * a, 0.012 * bob, 0), dict(corpo=(0.8 * bob, 0, 1.6 * a), abdomen=(-2 - 2 * bob, 3.5 * a, 0), fiandeira=(0, 6 * a, 0), **palpos(t), **boca(0.1)))


def correr(t):
    a, bob = onda(t), onda(t, 2, 0.1)
    return Pose((0.02 * a, -0.05 + 0.02 * bob, 0), dict(corpo=(3 + 1.5 * bob, 0, 3 * a), abdomen=(-7 - 3 * bob, 6 * a, 0), fiandeira=(0, 9 * a, 0), **palpos(t * 2), **boca(0.55)))


f.clip('parado', 4.4, [parado(i / 40) for i in range(40)], True)
f.clip('andar', 0.62, marcha(24, passada, 0.6, 0.8, 0.2, 14, andar, land=-3), True, 0.8)
f.clip('correr', 0.34, marcha(20, passada, 0.5, 1.4, 0.26, 20, correr, land=-4), True, 1.4)

solto = parado(0.0)
firme = {n + e: (s * w, 0, z) for n, w, z in (('1', 0.1, 0.02), ('2', 0.14, 0.0), ('3', 0.14, 0.0), ('4', 0.06, -0.08)) for s, e in lados}
mira = Pose((0, 0.1, 0.1), dict(corpo=(8, 0, 0), abdomen=(64, 0, 0), fiandeira=(34, 0, 0), **ambos(palpo=(-30, 0, 0), palpo2=(-20, 0, 0)), **boca(0.7)), {**firme, '1E': (-0.16, 0.5, 0.18), '1D': (0.16, 0.5, 0.18)})
mira2 = Pose((0, 0.13, 0.02), dict(corpo=(4, 0, 0), abdomen=(76, 0, 0), fiandeira=(44, 0, 0), **ambos(palpo=(-34, 0, 0), palpo2=(-24, 0, 0)), **boca(0.9)), {**firme, '1E': (-0.2, 0.66, 0.1), '1D': (0.2, 0.66, 0.1)})
f.clip('mirar', 0.85, keyed([(0, solto), (0.34, mira, quick), (0.85, mira2)], 0.85, 26))
cospe = Pose((0, 0.0, 0.2), dict(corpo=(12, 0, 0), abdomen=(92, 0, 0), fiandeira=(62, 0, 0), **boca(0.2)), {**firme, '1E': (-0.14, 0.12, 0.3), '1D': (0.14, 0.12, 0.3)})
f.clip('cuspir', 0.62, keyed([(0, mira2), (0.07, cospe, quick), (0.2, cospe), (0.62, solto)], 0.62, 22))

baixa = Pose((0, -0.26, -0.12), dict(corpo=(-9, 0, 0), abdomen=(5, 0, 0), **boca(0.4)), firme)
f.clip('agachar', 0.42, keyed([(0, solto), (0.24, baixa, quick), (0.42, Pose(baixa.move + vec(0, -0.03, -0.04), baixa.turns, baixa.feet))], 0.42, 14))


def voo(t):
    a = onda(t)
    pes = {}
    for n, fora, alto, z in (('1', -0.18, 0.42, 0.42), ('2', 0.1, 0.36, 0.26), ('3', 0.12, 0.3, -0.3), ('4', -0.12, 0.26, -0.44)):
        for s, e in lados: pes[n + e] = (s * fora, alto + 0.03 * a * s, z)
    return Pose((0, 0.06, 0), dict(corpo=(-14, 0, 2 * a), abdomen=(-12, 0, 0), **boca(1.0)), pes)


f.clip('voo', 0.4, [voo(i / 8) for i in range(8)], True)
pousa = Pose((0, -0.3, 0.02), dict(corpo=(6, 0, 0), abdomen=(-12, 0, 0), **boca(0.5)), {k: vec(*v) * 1.3 for k, v in firme.items()})
f.clip('pouso', 0.46, keyed([(0, voo(0)), (0.07, pousa, quick), (0.16, pousa), (0.46, solto)], 0.46, 18))

ergue = Pose((0, 0.14, -0.2), dict(corpo=(-24, 0, 0), abdomen=(12, 0, 0), **ambos(palpo=(-34, 0, 0)), **boca(1.0)), {**firme, '1E': (0.02, 0.62, 0.24), '1D': (-0.02, 0.62, 0.24), '2E': (-0.06, 0.2, 0.16), '2D': (0.06, 0.2, 0.16)})
crava = Pose((0, -0.14, 0.4), dict(corpo=(18, 0, 0), abdomen=(-14, 0, 0), **ambos(palpo=(20, 0, 0)), **boca(0.0, 1.0)), {**firme, '1E': (0.12, 0.0, 0.4), '1D': (-0.12, 0.0, 0.4), '2E': (0.0, 0, 0.14), '2D': (0.0, 0, 0.14)})
f.clip('morder', 0.95, keyed([(0, solto), (0.36, ergue, quick), (0.46, ergue), (0.56, crava, heavy), (0.7, crava), (0.95, solto)], 0.95, 30))


def largada(t, forca=1.0):
    turns = dict(abdomen=(-10 + 4 * onda(t, 2), 0, 0), **boca(0.6 + 0.3 * onda(t, 4)))
    for i, n in enumerate('1234'):
        for s, e in lados:
            w = onda(t, 2, i * 0.17 + (0.31 if s > 0 else 0)) * forca
            turns['perna' + n + e] = (0, 0, s * (-26 + 9 * w))
            turns['canela' + n + e] = (0, 0, s * (-34 - 16 * w))
            turns['pata' + n + e] = (0, 0, s * (-30 - 14 * w))
    return Pose((0, 1.02 + 0.015 * onda(t, 4) * forca, 0), turns, None, (0, 0, 180 + 5 * onda(t, 1) * forca), limp=1.0)


f.clip('caida', 1.2, [largada(i / 26) for i in range(26)], True)
lado_ = Pose((0, 0.72, 0), largada(0).turns, None, (0, 0, 96), limp=0.8)
f.clip('levantar', 0.6, keyed([(0, largada(0)), (0.3, lado_, quick), (0.6, solto)], 0.6, 20))

treme = Pose((0, 0.1, -0.06), dict(corpo=(-16, 0, 6), abdomen=(20, 0, 0), **boca(1.0)), {**firme, '1E': (0, 0.4, 0.2), '1D': (0, 0.5, 0.1), '2E': (0, 0.2, 0.1)})
morta = largada(0.0, 0.0)
for i, n in enumerate('1234'):
    for s, e in lados:
        k = 1 + 0.12 * math.sin(i * 2.1 + s)
        morta.turns['perna' + n + e] = (0, 0, s * -38 * k)
        morta.turns['canela' + n + e] = (0, 0, s * -66 * k)
        morta.turns['pata' + n + e] = (0, 0, s * -52 * k)
meio = Pose((0, 0.95, 0), largada(0.2).turns, None, (0, 0, 100), limp=0.9)
bate = Pose((0, 1.0, 0), largada(0.3).turns, None, (0, 0, 184), limp=1.0)
pulo = Pose((0, 1.08, 0), largada(0.4).turns, None, (0, 0, 178), limp=1.0)
fim = Pose((0, 1.0, 0), morta.turns, None, (0, 0, 180), limp=1.0)
f.clip('morrer', 1.9, keyed([(0, solto), (0.28, treme, quick), (0.5, meio), (0.7, bate, heavy), (0.8, pulo, quick), (0.92, bate), (1.7, fim), (1.9, fim)], 1.9, 50))

if __name__ == '__main__':
    for n in ('andar', 'correr'): desliza(f, n)
    for nome, pose in (('caida', largada(0)), ('fim', fim)):
        nuvem = np.concatenate([p.points for l, p in f.posed(pose) if l == 'Corpo'])
        print(nome, 'mais baixo', np.round(nuvem.min(axis=0), 2), 'mais alto', np.round(nuvem.max(axis=0), 2))
    f.save()
    if '-sem' not in sys.argv:
        so = [a for a in sys.argv if a in [c[0] for c in f.clips]] or [c[0] for c in f.clips]
        for n in so: tira(f, n, 5, gap=3.0, size=(1800, 520), look=0.7)
