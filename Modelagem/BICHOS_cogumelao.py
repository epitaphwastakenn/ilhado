from BICHOS_caverna import *

talo, sombra, capa, escura, borda = 'FungusStem', 'OldBone', 'FungusCap', 'FungusCapDark', 'GeodePurple'
f = Fera('cogumelao')
f.root = 'corpo'
f.bone('corpo', (0, 1.0, 0))
f.bone('peito', (0, 1.4, 0.0), 'corpo')
f.bone('cabeca', (0, 1.86, 0.1), 'peito')
f.bone('mandibula', (0, 1.8, 0.2), 'cabeca')
f.bone('chapeu', (0, 2.12, 0.02), 'cabeca')
f.bone('abaF', (0, 2.16, 0.6), 'chapeu')
f.bone('abaT', (0, 2.2, -0.62), 'chapeu')
f.bone('abaE', (-0.66, 2.18, 0), 'chapeu', True)
f.bone('bracoE', (-0.5, 1.68, 0.02), 'peito', True)
f.bone('antebracoE', (-0.78, 1.22, 0.0), 'bracoE', True)
f.bone('maoE', (-0.86, 0.7, 0.14), 'antebracoE', True)
f.bone('dedosE', (-0.86, 0.5, 0.22), 'maoE', True)
f.bone('pernaE', (-0.27, 0.92, 0), 'corpo', True)
f.bone('canelaE', (-0.35, 0.54, 0.08), 'pernaE', True)
f.bone('peE', (-0.38, 0.16, 0.0), 'canelaE', True)
f.bone('broto', (0.3, 1.86, -0.3), 'peito')
f.bone('saia', (0, 1.02, 0.0), 'corpo')
for s, e in lados: f.leg('P' + e, 'perna' + e, 'canela' + e, 'pe' + e, (s * 0.38, 0, 0.06))

m = Massa(0.024, 0.075)
m.on('pele', talo)
m.ball((0, 1.02, 0.0), (0.4, 0.3, 0.34), 'corpo', 0.14)
m.ball((0, 1.18, 0.05), (0.42, 0.3, 0.37), 'corpo', 0.16)
m.ball((0, 1.5, 0.0), (0.5, 0.32, 0.36), 'peito', 0.18)
m.ball((0, 1.72, -0.06), (0.42, 0.22, 0.32), 'peito', 0.16)
m.cone((0, 1.66, 0.02), (0, 1.98, 0.1), 0.33, 0.27, 'cabeca', 0.14)
m.ball((0, 1.9, 0.16), (0.3, 0.2, 0.22), 'cabeca', 0.1)
for i in range(18):
    a = math.tau * (i + 0.4 * (i % 2)) / 18
    d = vec(math.sin(a), 0, math.cos(a) * 0.86)
    m.cone(vec(0, 0.9, 0.02) + d * 0.35, vec(0, 1.56, 0.0) + d * 0.45, 0.05, 0.04, 'corpo' if i % 3 else 'peito', 0.055)
for s, e in lados:
    big = 1.14 if s > 0 else 1.0
    A, B, C = (f.bones[n + e][0] for n in ('braco', 'antebraco', 'mao'))
    m.ball(A + (s * 0.0, 0.02, 0), (0.24 * big, 0.24 * big, 0.24 * big), 'braco' + e, 0.12)
    m.cone(A, B, 0.19 * big, 0.145 * big, 'braco' + e, 0.08)
    m.ball(B, 0.15 * big, 'antebraco' + e, 0.06)
    m.cone(mix(B, C, 0.1), mix(B, C, 0.85), 0.165 * big, 0.2 * big, 'antebraco' + e, 0.06)
    for k in range(5):
        a = math.tau * k / 5
        d = vec(math.cos(a), 0, math.sin(a))
        m.cone(mix(B, C, 0.02) + d * 0.09, mix(B, C, 0.95) + d * 0.16 * big, 0.05, 0.055, 'antebraco' + e, 0.04)
    m.ball(C + (0, -0.05, 0.02), (0.185 * big, 0.17 * big, 0.19 * big), 'mao' + e, 0.06)
    for k in range(3):
        u = (k - 1) * 0.115 * big
        p0 = C + vec(u * 0.95, -0.13, 0.1)
        p1 = p0 + vec(u * 0.12, -0.12, 0.09)
        p2 = p1 + vec(-u * 0.1, -0.1, -0.05)
        m.cone(p0, p1, 0.072 * big, 0.07 * big, 'dedos' + e, 0.03)
        m.cone(p1, p2, 0.07 * big, 0.052 * big, 'dedos' + e, 0.012)
    p0 = C + vec(-s * 0.15 * big, -0.05, 0.1)
    m.cone(p0, p0 + vec(-s * 0.04, -0.14, 0.08), 0.06 * big, 0.05 * big, 'mao' + e, 0.03)
    H, K, F = (f.bones[n + e][0] for n in ('perna', 'canela', 'pe'))
    m.cone(H, K, 0.225, 0.18, 'perna' + e, 0.1)
    m.cone(K, F, 0.18, 0.165, 'canela' + e, 0.05)
    m.ball((s * 0.38, 0.13, 0.05), (0.21, 0.14, 0.24), 'pe' + e, 0.06)
    for k in range(4):
        a = math.radians(-60 + 40 * k)
        d = vec(math.sin(a), 0, math.cos(a))
        m.cone(vec(s * 0.38, 0.1, 0.06) + d * 0.14, vec(s * 0.38, 0.035, 0.06) + d * 0.32, 0.075, 0.045, 'pe' + e, 0.03)
    for k in range(3):
        a = math.radians(130 + 50 * k)
        d = vec(math.sin(a), 0, math.cos(a))
        m.cone(vec(s * 0.38, 0.09, 0.0) + d * 0.12, vec(s * 0.38, 0.02, 0.0) + d * 0.27, 0.06, 0.02, 'pe' + e, 0.03)
m.box((0, -0.2, 0), (1.5, 0.2, 1.5), 'corpo', 0.01, None, 0.0, cut=True)
m.ball((0.135, 1.935, 0.355), (0.085, 0.068, 0.085), 'cabeca', 0.03, euler(0, 14, -16), True, True)
m.box((0, 1.78, 0.4), (0.17, 0.036, 0.13), 'cabeca', 0.03, euler(6), 0.03, cut=True)
m.stain('pele', escura, inside(*pair(brush((0.135, 1.935, 0.35), (0.115, 0.095, 0.11), euler(0, 14, -16)))))
m.stain('pele', 'Black', inside(brush((0, 1.78, 0.36), (0.18, 0.045, 0.13))))
m.stain('pele', sombra, ragged(any_of(inside(brush((0, 0.86, 0), (0.6, 0.2, 0.6))), lambda p: 0.42 - p[:, 1]), 6, 0.4, 0.1))
m.stain('pele', 'CavernMossDark', ragged(lambda p: 0.17 - p[:, 1], 8, 0.2, 0.05))
m.stain('pele', escura, ragged(any_of(*[inside(brush(f.bones['mao' + e][0] + vec(0, -0.24, 0.12), (0.34, 0.16, 0.3))) for e in 'ED']), 4, 0.2, 0.05))
m.stain('pele', 'CavernMossDark', ragged(inside(brush((0.36, 1.86, -0.12), (0.3, 0.13, 0.3)), brush((-0.5, 1.88, 0.0), (0.2, 0.08, 0.22))), 12, 0.2, 0.05))
m.stain('pele', sombra, ragged(lambda p: np.sin(np.arctan2(p[:, 0], p[:, 2]) * 7.0 + p[:, 1] * 2.0) * 0.05 - 0.028, 14, 0.5, 0.05))
pele = m.mesh(2500, fine=8)

inclina = euler(-7, 0, 5)
topo = vec(0, 2.12, 0.02)
Q = lambda x, y, z: topo + inclina @ vec(x, y, z)
c = Massa(0.027, 0.16)
c.on('chapeu', capa)
c.ball(Q(0, 0.2, 0), (0.98, 0.42, 0.95), 'chapeu', 0.1, inclina)
c.ball(Q(0.04, 0.4, -0.05), (0.62, 0.28, 0.6), 'chapeu', 0.3, inclina)
abas = (('abaF', 0), ('abaD', 90), ('abaT', 180), ('abaE', 270))
random = sorte.Random(5)
for i in range(16):
    graus = 360 * i / 16
    a = math.radians(graus)
    d = vec(math.sin(a), 0, math.cos(a))
    dono = min(abas, key=lambda q: abs((graus - q[1] + 180) % 360 - 180))[0]
    grande = random.uniform(0.9, 1.1)
    c.ball(Q(*(d * 0.93 * vec(1.02, 1, 0.98) + vec(0, 0.045 + random.uniform(-0.035, 0.035), 0))), (0.23 * grande, 0.13, 0.23 * grande), dono, 0.12, inclina)
c.ball(Q(0, -0.16, 0), (0.98, 0.3, 0.95), 'chapeu', 0.05, inclina, cut=True)
c.ball(Q(0.98, 0.1, 0.52), (0.13, 0.3, 0.15), 'abaD', 0.04, inclina, cut=True)
c.ball(Q(-1.02, 0.1, -0.5), (0.13, 0.3, 0.11), 'abaE', 0.04, inclina, cut=True)
c.stain('chapeu', escura, ragged(lambda p: 0.2 - ((p - topo) @ inclina)[:, 1], 7, 0.3, 0.09))
c.stain('chapeu', borda, ragged(lambda p: 0.075 - ((p - topo) @ inclina)[:, 1], 9, 0.25, 0.05))
c.on('verruga', talo)
luz = Pile()
pontos = [(0.12, 0.36, 0.13), (0.55, 0.6, 0.12), (0.62, 2.0, 0.15), (0.5, 3.3, 0.13), (0.6, 4.6, 0.14), (0.86, 1.2, 0.1), (0.9, 2.75, 0.11), (0.88, 4.0, 0.1), (0.87, 5.5, 0.12), (0.34, 5.4, 0.1), (0.95, 0.15, 0.085), (0.3, 2.5, 0.085)]
acesas = [(0.36, 1.1, 0.085), (0.75, 1.65, 0.075), (0.68, 2.95, 0.085), (0.42, 4.1, 0.08), (0.78, 5.0, 0.09), (0.85, 0.65, 0.07), (0.58, 6.0, 0.075), (0.92, 3.4, 0.06), (0.1, 3.9, 0.07)]
def no_topo(r, a, layer='chapeu'): return onto(c, Q(math.sin(a) * r * 0.62, -0.05, math.cos(a) * r * 0.62), inclina @ unit(vec(math.sin(a) * r * 0.75, 0.62, math.cos(a) * r * 0.75)), 0.0, 1.3, layer)
marcas = [(no_topo(r, a), w) for r, a, w in pontos]
for (spot, n), w in marcas: c.ball(spot - n * 0.012, (w, w * 0.92, 0.05), 'chapeu', 0.02, facing(n))
chapeu = c.mesh(1500, fine=8)
for r, a, w in acesas:
    spot, n = no_topo(r, a)
    luz.sphere(spot - n * 0.012, (w, w * 0.9, 0.038), 'FungusGlow', 'chapeu', facing(n), 4, 9)
pele.join(chapeu)

lamelas = Pile()
for i in range(30):
    a = math.tau * i / 30
    d = vec(math.sin(a), 0, math.cos(a))
    dono = min(abas, key=lambda q: abs((math.degrees(a) - q[1] + 180) % 360 - 180))[0]
    grade = []
    for r, alto, baixo in ((0.26, 0.1, -0.09), (0.55, 0.13, -0.03), (0.86, 0.09, 0.025)): grade.append([Q(*(d * r + vec(0, alto, 0))), Q(*(d * r + vec(0, baixo, 0)))])
    peso = lambda points, dono=dono: (lambda t: {'chapeu': 1 - t, dono: t})(np.clip((np.linalg.norm((np.asarray(points) - topo) * (1, 0, 1), axis=1) - 0.4) / 0.6, 0, 1))
    lamelas.sheet(grade, 'FungusGlow' if i % 2 else 'LumeTeal', peso, 0.022, 60)

olhos = Pile()
for s in (-1, 1):
    giro = facing(unit(vec(s * 0.3, 0.04, 1.0))) @ euler(0, 0, s * 20)
    centro = vec(s * 0.128, 1.925, 0.322)
    casca(olhos, [centro + giro @ vec(x, y, z) for x, y, z in ((-0.078, 0.004, 0), (0.078, 0.01, 0), (-0.036, 0.034, 0.012), (0.04, 0.038, 0.012), (-0.04, -0.034, 0.012), (0.036, -0.036, 0.012), (0, 0, 0.034), (0, 0, -0.04))], 'cabeca', ('FungusGlow',) * 3, 30 + s)
    casca(pele, [centro + giro @ vec(x, y, z) for x, y, z in ((-0.12, 0.05, -0.05), (0.13, 0.055, -0.05), (-0.1, 0.045, 0.05), (0.1, 0.055, 0.045), (0.0, 0.05, 0.075), (0, 0.11, 0.01), (-0.08, 0.1, -0.02), (0.09, 0.105, -0.02))], 'cabeca', (talo, sombra, escura), 32 + s)

j = Massa(0.017, 0.05)
j.on('pele', talo)
j.cone((-0.15, 1.735, 0.27), (0, 1.725, 0.38), 0.062, 0.066, 'mandibula', 0.05, True)
j.ball((0, 1.7, 0.27), (0.17, 0.07, 0.14), 'mandibula', 0.06)
j.stain('pele', sombra, lambda p: 1.7 - p[:, 1])
pele.join(j.mesh(330, fine=7))
for k in range(7):
    u = (k - 3) / 3
    x, z = 0.15 * u, 0.405 - 0.075 * u * u
    pele.spike((x, 1.75, z - 0.02), (x * 1.02, 1.82 + 0.012 * (k % 2), z - 0.012), 0.024, 'CharTeeth', 'mandibula', 5, steps=1)
    if k % 2: pele.spike((x, 1.835, z - 0.03), (x * 1.02, 1.765, z - 0.02), 0.024, 'CharTeeth', 'cabeca', 5, steps=1)

for bone, y, raio, alto, solto, tom_, n in (('peito', 1.8, 0.4, 0.3, 0.2, talo, 22), ('saia', 1.04, 0.4, 0.24, 0.1, talo, 18)):
    linhas = []
    sorteio = sorte.Random(int(y * 10))
    tufo = [sorteio.uniform(-1, 1) for _ in range(n)]
    for i in range(n + 1):
        a = math.tau * i / n
        q, nn = onto(m, (0, y, 0.0), (math.sin(a), 0, math.cos(a)), 0.012, 1.0)
        d = unit(vec(math.sin(a), 0, math.cos(a)))
        cai = alto * (1 + 0.42 * tufo[i % n])
        onda_ = 0.04 * (1 if i % 2 else -1)
        linhas.append([q + vec(0, 0.02, 0), q + d * solto * 0.55 + vec(0, -cai * 0.3, 0) + d * onda_ * 0.4, q + d * (solto + 0.02) + vec(0, -cai * 0.68, 0) + d * onda_, q + d * (solto + 0.01 + 0.03 * tufo[i % n]) + vec(0, -cai, 0) + d * onda_ * 1.3])
    pele.sheet(linhas[::-1], lambda u, v, t=tom_: escura if v > 0.8 else sombra if v > 0.4 else t, bone, 0.02, 50, escura)

def prateleira(centro, fora, largo, fundo, alto, bone, seed):
    fora = unit(vec(*fora) * (1, 0, 1)) if abs(fora[1]) < 0.9 else unit(vec(*fora))
    lado_ = unit(np.cross((0, 1, 0), fora))
    arco = []
    for i in range(9):
        a = math.radians(-96 + 192 * i / 8)
        borda_ = vec(*centro) + lado_ * math.sin(a) * largo + fora * max(-0.1, math.cos(a)) * fundo
        arco.append([vec(*centro) + lado_ * math.sin(a) * largo * 0.35 + vec(0, alto, 0), vec(*centro) + lado_ * math.sin(a) * largo * 0.78 + fora * max(-0.1, math.cos(a)) * fundo * 0.72 + vec(0, alto * 0.72, 0), borda_, borda_ + vec(0, -alto * 0.32, 0) - fora * 0.02])
    pele.sheet(arco[::-1], lambda u, v: capa if v < 0.4 else escura if v < 0.8 else talo, bone, 0.035, 40, talo)
for s, e in lados:
    B, C = f.bones['antebraco' + e][0], f.bones['mao' + e][0]
    for k, (t, l, d, h) in enumerate(((0.18, 0.15, 0.17, 0.07), (0.45, 0.2, 0.22, 0.085), (0.74, 0.18, 0.2, 0.08))):
        fora = unit(vec(s * 0.95, 0, -0.35 + 0.2 * k))
        prateleira(mix(B, C, t) + fora * 0.12, fora, l, d, h, 'antebraco' + e, k)
prateleira((-0.3, 1.36, -0.27), (-0.6, 0, -1), 0.17, 0.17, 0.07, 'peito', 5)
prateleira((-0.12, 1.12, -0.3), (-0.2, 0, -1), 0.2, 0.18, 0.07, 'corpo', 6)

def cogumelinho(base, way, alto, raio, bone, tom_=capa, brilho_=True, seed=1):
    base, way = vec(*base), unit(vec(*way))
    dobra = unit(way + vec(0, 0.7, 0))
    meio = base + way * alto * 0.5
    fim = meio + dobra * alto * 0.5
    pele.tube([base - way * 0.04, meio, fim], [raio * 0.36, raio * 0.26, raio * 0.24], talo, bone, 7, 60)
    giro = facing(dobra) @ euler(90)
    pele.sphere(fim - dobra * raio * 0.1, (raio, raio * 0.82, raio), tom_, bone, giro, 4, 10, False, 0.0, 0.5, 0.14)
    if brilho_: luz.sphere(fim - dobra * raio * 0.1, (raio * 0.8, raio * 0.12, raio * 0.8), 'FungusGlow', bone, giro, 3, 9)
    for k in range(3):
        a = seed + k * 2.2
        q = fim - dobra * raio * 0.1 + giro @ (vec(math.sin(a) * 0.62, 0.6, math.cos(a) * 0.62) * raio)
        pele.sphere(q, raio * 0.17, talo, bone, giro, 3, 6)

cogumelinho((-0.42, 1.86, -0.1), (-0.3, 1, -0.3), 0.26, 0.13, 'peito', capa, True, 1)
cogumelinho((-0.56, 1.84, 0.02), (-0.6, 1, 0.1), 0.18, 0.09, 'bracoE', escura, True, 2)
cogumelinho((-0.28, 1.78, -0.28), (-0.2, 0.8, -0.8), 0.2, 0.1, 'peito', escura, True, 3)
cogumelinho((0.3, 1.82, -0.26), (0.25, 1, -0.45), 0.36, 0.2, 'broto', capa, True, 4)
cogumelinho((0.05, 1.5, -0.35), (0.1, 0.6, -1), 0.2, 0.11, 'peito', capa, True, 5)
cogumelinho((0.5, 1.9, 0.02), (0.5, 1, 0.0), 0.2, 0.1, 'bracoD', capa, True, 6)
cogumelinho((0.24, 1.22, -0.33), (0.4, 0.5, -1), 0.16, 0.085, 'corpo', escura, True, 7)
for r, a, h, w in ((0.7, 3.8, 0.17, 0.09), (0.8, 3.62, 0.12, 0.065), (0.3, 1.8, 0.15, 0.08)):
    spot, n = no_topo(r, a)
    cogumelinho(spot, n, h, w, 'chapeu', escura, True, r * 10)

f.part('BrilhoLamelas', lamelas)
f.part('BrilhoPintas', luz.join(olhos))
f.part('Corpo', pele)
guarda(f)
print('triangulos', len(pele.faces), len(lamelas.faces), len(luz.faces))
if __name__ == '__main__':
    turnaround(f, angles=(32, 90, 205, 0), size=620)
    retrato(f, angles=(28,), size=620, person_=(1.5, 0, 0.1))
    retrato(f, angles=(14,), size=620, look=(0, 1.9, 0.2), reach=0.85, name='rosto', high=0.0)
