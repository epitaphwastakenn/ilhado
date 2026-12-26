from BICHOS_caverna import *

quitina = ('CastleRoof', 'CastleRoofDark', 'NadirCrust')
f = Fera('aranha_geodo')
f.root = 'corpo'
f.bone('corpo', (0, 0.6, 0.1))
f.bone('abdomen', (0, 0.62, -0.14), 'corpo')
f.bone('fiandeira', (0, 0.72, -1.08), 'abdomen')
f.bone('queliE', (-0.085, 0.58, 0.42), 'corpo', True)
f.bone('presaE', (-0.09, 0.42, 0.52), 'queliE', True)
f.bone('palpoE', (-0.17, 0.52, 0.38), 'corpo', True)
f.bone('palpo2E', (-0.27, 0.5, 0.6), 'palpoE', True)
leque = ((1, 27, 0.95, 1.22), (2, 66, 0.9, 1.12), (3, 108, 0.9, 1.12), (4, 150, 1.0, 1.3))
pernas = {}
for n, graus, alto, longe in leque:
    a = math.radians(graus)
    d = vec(-math.sin(a), 0, math.cos(a))
    quadril = vec(-math.sin(a) * 0.2, 0.6, 0.12 + math.cos(a) * 0.27)
    joelho = quadril + d * 0.4 * longe + (0, 0.52 * alto, 0)
    tornozelo = quadril + d * 0.86 * longe + (0, 0.06, 0)
    ponta = (quadril + d * 1.1 * longe) * (1, 0, 1)
    nome = str(n)
    f.bone('perna' + nome + 'E', quadril, 'corpo', True)
    f.bone('canela' + nome + 'E', joelho, 'perna' + nome + 'E', True)
    f.bone('pata' + nome + 'E', tornozelo, 'canela' + nome + 'E', True)
    pernas[nome] = ponta
    for s, e in lados: f.leg(nome + e, 'perna' + nome + e, 'canela' + nome + e, 'pata' + nome + e, ponta if s < 0 else flip(ponta))

pele, cristais, olhos, ventre, seda = Pile(), Pile(), Pile(), Pile(), Pile()
m = Massa(0.018, 0.05)
m.on('mole', 'NadirCrust')
m.ball((0, 0.59, 0.14), (0.2, 0.13, 0.27), 'corpo', 0.05)
m.cone((0, 0.6, -0.08), (0, 0.64, -0.24), 0.075, 0.1, 'abdomen', 0.05)
m.ball((0, 0.73, -0.6), (0.37, 0.34, 0.45), 'abdomen', 0.06)
m.cone((0, 0.71, -0.95), (0, 0.72, -1.08), 0.13, 0.06, 'fiandeira', 0.05)
m.stain('mole', 'GeodePurple', inside(brush((0, 0.98, -0.66), (0.42, 0.34, 0.48))))
pele.join(m.mesh(560, fine=7))

boca = unit(vec(0.0, 0.88, -0.34))
aberto = lambda s: s @ boca > 0.66
geodo = vec(0, 0.74, -0.6)
raios = vec(0.44, 0.42, 0.52)
rachada(pele, geodo, raios, 26, 'abdomen', rocha, 5, 0.075, 0.17, 0.05, aberto)
random = sorte.Random(4)
aro = facing(boca)
for i in range(20):
    a = math.tau * i / 20
    t = math.acos(0.7) + 0.05 * math.sin(i * 2.7)
    s1 = unit(boca * math.cos(t) + aro @ vec(math.cos(a), math.sin(a), 0) * math.sin(t))
    b = math.tau * (i + 1) / 20
    t2 = math.acos(0.7) + 0.05 * math.sin((i + 1) % 20 * 2.7)
    s2 = unit(boca * math.cos(t2) + aro @ vec(math.cos(b), math.sin(b), 0) * math.sin(t2))
    casca(cristais, [geodo + s * raios * r for s in (s1, s2) for r in (1.0, 0.8)] + [geodo + unit(s * 0.9 + boca * 0.14) * raios * r for s in (s1, s2) for r in (0.97, 0.82)], 'abdomen', ('LumeWhite', 'LumeWhite', 'GeodePink'), 50 + i, 0.0)
centro = geodo + boca * raios * 0.62
drusa(cristais, centro, boca, 0.29, 17, 3, violeta, 'abdomen', (0.55, 1.75), 0.24, 0.85, 6, 0.1)
drusa(cristais, centro, boca, 0.31, 14, 8, rosa, 'abdomen', (0.4, 0.8), 0.17, 1.2, 5, 0.1)
for spot, way, long, r in (((-0.36, 0.86, -0.42), (-0.9, 0.6, 0.35), 0.2, 0.05), ((0.38, 0.8, -0.66), (0.95, 0.5, -0.1), 0.24, 0.055), ((-0.35, 0.72, -0.86), (-0.8, 0.3, -0.6), 0.2, 0.045), ((0.27, 0.62, -0.98), (0.6, 0.0, -0.9), 0.15, 0.04), ((-0.41, 0.66, -0.55), (-1, 0.05, 0.0), 0.13, 0.04)): cristal(cristais, vec(*spot) - unit(vec(*way)) * 0.05, vec(*spot) + unit(vec(*way)) * long, r, violeta, 'abdomen', int(long * 1000), 5, 0.6)

rachada(pele, (0, 0.62, 0.15), (0.235, 0.17, 0.32), 13, 'corpo', quitina, 9, 0.05, 0.2, 0.06, lambda s: s[1] < -0.55 or s[2] < -0.86)
casca(pele, [(x, y, z) for x, y, z in ((-0.13, 0.66, 0.36), (0.13, 0.66, 0.36), (-0.1, 0.75, 0.32), (0.1, 0.75, 0.32), (-0.11, 0.58, 0.47), (0.11, 0.58, 0.47), (0, 0.71, 0.43), (0, 0.62, 0.52), (-0.16, 0.58, 0.32), (0.16, 0.58, 0.32), (0, 0.78, 0.24))], 'corpo', quitina, 12)
for lado in (-1, 1):
    for (x, y, z), r, way in (((0.066, 0.645, 0.51), 0.052, (0.25, 0.12, 1)), ((0.142, 0.668, 0.43), 0.036, (0.7, 0.3, 0.7)), ((0.058, 0.735, 0.44), 0.03, (0.25, 0.6, 0.8)), ((0.178, 0.63, 0.345), 0.025, (1, 0.25, 0.3))):
        giro = facing(unit(vec(lado * way[0], way[1], way[2])))
        casca(olhos, [vec(lado * x, y, z) + giro @ vec(math.cos(a) * r, math.sin(a) * r * 0.92, 0) for a in np.linspace(0, math.tau, 7)[:-1]] + [vec(lado * x, y, z) + giro @ vec(0, 0, r * 0.55), vec(lado * x, y, z) - giro @ vec(0, 0, r)], 'corpo', ('GeodePink',) * 3, 14)
    e = 'E' if lado < 0 else 'D'
    q, p = f.bones['queli' + e][0], f.bones['presa' + e][0]
    prisma(pele, [q + vec(0, 0.05, -0.03), mix(q, p, 0.35) + vec(lado * 0.012, 0, 0.055), p + vec(0, 0.0, 0.0)], [0.07, 0.088, 0.055], quitina, 'queli' + e, 6, 20 + lado)
    prisma(cristais, [p + vec(0, 0.02, 0), p + vec(lado * 0.012, -0.09, 0.035), p + vec(lado * -0.01, -0.2, 0.0), p + vec(lado * -0.028, -0.27, -0.05)], [0.044, 0.04, 0.026, 0.003], rosa, 'presa' + e, 5, 22 + lado)
    a, b = f.bones['palpo' + e][0], f.bones['palpo2' + e][0]
    prisma(pele, [a, mix(a, b, 0.5) + (0, 0.05, 0), b], [0.04, 0.046, 0.034], quitina, 'palpo' + e, 5, 24 + lado)
    prisma(pele, [b, b + vec(lado * 0.0, -0.1, 0.1), b + vec(lado * -0.03, -0.24, 0.12)], [0.036, 0.04, 0.022], quitina, 'palpo2' + e, 5, 26 + lado)
    cristal(cristais, b + vec(lado * -0.026, -0.21, 0.115), b + vec(lado * -0.045, -0.33, 0.1), 0.024, violeta, 'palpo2' + e, 28 + lado, 5, 0.3)

for nome, ponta in pernas.items():
    for s, e in lados:
        a, b, c = (f.bones[n + nome + e][0] for n in ('perna', 'canela', 'pata'))
        tip = ponta if s < 0 else flip(ponta)
        out = unit((c - a) * (1, 0, 1))
        seed = 100 + int(nome) * 10 + (3 if s > 0 else 0)
        prisma(pele, [a - out * 0.05, a + (0, 0.03, 0) + out * 0.04, mix(a, b, 0.55) + out * 0.015, b], [0.06, 0.078, 0.062, 0.05], quitina, 'perna' + nome + e, 6, seed)
        pedra(pele, b, (0.066, 0.066, 0.066), seed, 'canela' + nome + e, quitina, 11)
        prisma(pele, [b, mix(b, c, 0.4) + out * 0.045 + (0, 0.02, 0), c], [0.046, 0.054, 0.036], quitina, 'canela' + nome + e, 6, seed + 1)
        prisma(pele, [c - unit(tip - c) * 0.03, c + unit(tip - c) * 0.02, mix(c, tip, 0.5) + out * 0.02], [0.03, 0.043, 0.03], quitina, 'pata' + nome + e, 6, seed + 2)
        cristal(cristais, mix(c, tip, 0.44) + out * 0.018, tip, 0.031, violeta, 'pata' + nome + e, seed, 5, 0.25, 0.95, 0.0)
        cristal(cristais, mix(a, b, 0.5) + (0, 0.02, 0), mix(a, b, 0.5) + unit(vec(0, 1, 0) - out * 0.35) * 0.17, 0.03, violeta, 'perna' + nome + e, seed + 5, 5, 0.55)
        cristal(cristais, b + out * 0.02, b + unit(vec(0, 1, 0) + out * 0.25) * 0.2, 0.04, rosa if int(nome) % 2 else violeta, 'canela' + nome + e, seed + 6, 5, 0.55)
        for k, t in enumerate((0.32, 0.62)): cristal(cristais, mix(b, c, t) + out * 0.03, mix(b, c, t) + unit(out + (0, 0.45, 0)) * (0.13 - 0.03 * k), 0.02, violeta, 'canela' + nome + e, seed + 8 + k, 4, 0.5)

for y, r in ((0.0, 0.1), (0.075, 0.055), (0.15, 0.11)): casca(ventre, [(math.sin(a) * r, 0.352 + 0.02 * (r < 0.06), -0.5 - y - 0.0 + math.cos(a) * 0.02) for a in np.linspace(0, math.tau, 9)[:-1]] + [(math.sin(a) * r * 0.9, 0.42, -0.5 - y + math.cos(a) * 0.02) for a in np.linspace(0, math.tau, 9)[:-1]], 'abdomen', ('GeodePink',) * 3, 40)
ventre.sphere(geodo, (0.383, 0.362, 0.452), 'GeodePurple', 'abdomen', None, 7, 12, False, 0.3, 1.0)
for i in range(7):
    a = math.tau * i / 7
    prisma(pele, [(math.cos(a) * 0.05, 0.72 + math.sin(a) * 0.05, -1.03), (math.cos(a) * 0.062, 0.72 + math.sin(a) * 0.062, -1.1), (math.cos(a) * 0.022, 0.72 + math.sin(a) * 0.022, -1.17)], [0.026, 0.024, 0.006], quitina, 'fiandeira', 5, 60 + i)
seda.sphere((0, 0.72, -1.11), (0.04, 0.04, 0.05), 'LumeWhite', 'fiandeira', None, 5, 8)

f.part('BrilhoOlhos', olhos)
f.part('BrilhoVentre', ventre)
f.part('BrilhoSeda', seda)
f.part('Cristal', cristais)
f.part('Corpo', pele)
guarda(f)
print('triangulos', len(pele.faces), len(cristais.faces), len(olhos.faces), len(ventre.faces), len(seda.faces))
if __name__ == '__main__':
    turnaround(f, angles=(32, 90, 205, 0), size=620)
    retrato(f, angles=(28,), size=620)
    retrato(f, angles=(14,), size=620, look=(0, 0.62, 0.4), reach=0.5, name='rosto', high=0.12)
