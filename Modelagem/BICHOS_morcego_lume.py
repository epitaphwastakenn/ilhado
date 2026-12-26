from BICHOS_caverna import *

pelo = 'CastleRoofDark'
f = Fera('morcego_lume')
f.root = 'corpo'
f.bone('corpo', (0, 0.45, 0))
f.bone('quadril', (0, 0.44, -0.14), 'corpo')
f.bone('cabeca', (0, 0.5, 0.19), 'corpo')
f.bone('mandibula', (0, 0.475, 0.27), 'cabeca')
f.bone('orelhaE', (-0.075, 0.6, 0.21), 'cabeca', True)
f.bone('bracoE', (-0.105, 0.5, 0.09), 'corpo', True)
f.bone('antebracoE', (-0.36, 0.53, -0.05), 'bracoE', True)
f.bone('dedo1E', (-0.7, 0.58, 0.16), 'antebracoE', True)
f.bone('dedo2E', (-0.7, 0.58, 0.16), 'antebracoE', True)
f.bone('dedo3E', (-0.7, 0.58, 0.16), 'antebracoE', True)
f.bone('ponta1E', (-1.02, 0.585, 0.12), 'dedo1E', True)
f.bone('ponta2E', (-0.93, 0.56, -0.14), 'dedo2E', True)
f.bone('peE', (-0.06, 0.42, -0.24), 'quadril', True)
f.bone('bolsa', (0, 0.37, 0.05), 'corpo')

m = Massa(0.011, 0.035)
m.on('pele', pelo)
m.ball((0, 0.45, 0.06), (0.115, 0.115, 0.15), 'corpo', 0.05)
m.ball((0, 0.46, 0.11), (0.125, 0.105, 0.1), 'corpo', 0.05)
m.ball((0, 0.435, -0.13), (0.085, 0.085, 0.13), 'quadril', 0.06)
m.cone((-0.07, 0.49, 0.08), (-0.2, 0.505, 0.03), 0.06, 0.034, 'bracoE', 0.04, True)
m.cone((-0.045, 0.43, -0.19), (-0.07, 0.42, -0.29), 0.034, 0.018, 'peE', 0.03, True)
random = sorte.Random(3)
for i in range(16):
    a = random.uniform(-2.6, 2.6)
    z = random.uniform(-0.12, 0.17)
    d = vec(math.sin(a), math.cos(a), 0)
    q = vec(0, 0.45, z) + d * 0.075
    m.cone(q, q + unit(d * 0.55 + vec(0, 0, -1.0)) * random.uniform(0.085, 0.13), 0.045, 0.006, 'corpo' if z > -0.05 else 'quadril', 0.03)
for i in range(9):
    a = math.radians(-120 + 30 * i)
    d = vec(math.sin(a), math.cos(a) * 0.9, 0)
    q = vec(0, 0.475, 0.16) + d * 0.075
    m.cone(q, q + unit(d + vec(0, 0, -0.55)) * 0.105, 0.05, 0.006, 'corpo', 0.03)
m.stain('pele', 'VeilDeep', ragged(lambda p: p[:, 1] - 0.5, 4, 0.1, 0.02))
m.stain('pele', 'LumeViolet', ragged(inside(stroke((0, 0.44, 0.22), (0, 0.35, 0.03), 0.075, 0.085)), 6, 0.06, 0.012))
pele = m.mesh(900, fine=6)

b = 'cabeca'
P = Place((0, 0.5, 0.19), euler(4), 1.0)
k = Massa(0.0085, 0.022)
k.on('pele', pelo)
P.ball(k, (0, 0.035, 0.05), (0.095, 0.088, 0.09), b, 0.03)
P.cone(k, (0, 0.012, 0.09), (0, -0.002, 0.155), 0.058, 0.04, b, 0.035)
P.ball(k, (0.05, 0.0, 0.085), (0.038, 0.034, 0.045), b, 0.025, both=True)
P.cone(k, (-0.055, 0.075, 0.1), (-0.018, 0.052, 0.137), 0.018, 0.016, b, 0.015, both=True)
P.ball(k, (0.047, 0.043, 0.127), (0.028, 0.025, 0.03), b, 0.012, None, True, True)
P.box(k, (0, -0.045, 0.125), (0.05, 0.022, 0.06), b, 0.01, euler(5), 0.012, cut=True)
for s in (-1, 1):
    P.cone(k, (s * 0.07, 0.0, 0.03), (s * 0.13, -0.045, -0.03), 0.045, 0.006, b, 0.025)
    P.cone(k, (s * 0.05, 0.09, 0.03), (s * 0.075, 0.125, -0.045), 0.04, 0.006, b, 0.025)
P.cone(k, (0, 0.1, 0.05), (0, 0.15, -0.03), 0.045, 0.006, b, 0.025)
k.stain('pele', 'VeilDeep', ragged(lambda p: ((p - P.o) @ P.r)[:, 2] - 0.1, 5, 0.05, 0.012))
k.stain('pele', 'CharMouth', inside(P.brush((0, -0.035, 0.12), (0.052, 0.022, 0.065))))
pele.join(k.mesh(760, fine=6))
j = Massa(0.0085, 0.02)
j.on('pele', 'VeilDeep')
P.cone(j, (0.032, -0.035, 0.06), (0.014, -0.043, 0.142), 0.022, 0.017, 'mandibula', 0.02, both=True)
P.ball(j, (0, -0.045, 0.1), (0.036, 0.015, 0.05), 'mandibula', 0.02)
P.ball(j, (0, -0.023, 0.105), (0.025, 0.015, 0.045), 'mandibula', 0.008, cut=True)
j.stain('pele', 'CharMouth', inside(P.brush((0, -0.022, 0.105), (0.028, 0.017, 0.05))))
pele.join(j.mesh(170, fine=8))

luz, membrana, bolsa = Pile(), Pile(), Pile()
local = Pile()
for i, (a_, r_, h_) in enumerate(((0, 0.0, 0.075), (-38, 0.022, 0.05), (38, 0.022, 0.05))):
    d = euler(0, 0, a_) @ vec(0, 1, 0)
    q = vec(0, 0.018, 0.182)
    local.slab([(-0.016, 0.0), (0.016, 0.0), (0.02, h_ * 0.5), (0.0, h_), (-0.02, h_ * 0.5)], 0.012, 'LumeViolet', b, euler(-16) @ euler(0, 0, a_), q, 0.3)
for s in (-1, 1):
    local.sphere((s * 0.014, 0.01, 0.193), (0.007, 0.006, 0.005), 'EyeBlack', b, None, 3, 6)
    local.spike((s * 0.02, -0.022, 0.172), (s * 0.022, -0.075, 0.175), 0.009, 'CharTeeth', b, 5, steps=2)
    local.spike((s * 0.016, -0.043, 0.147), (s * 0.018, -0.004, 0.158), 0.007, 'CharTeeth', 'mandibula', 5, steps=1)
    for q in range(2): local.spike((s * (0.034 + 0.008 * q), -0.022, 0.145 - 0.024 * q), (s * (0.035 + 0.008 * q), -0.046, 0.147 - 0.024 * q), 0.006, 'CharTeeth', b, 4, steps=1)
P.put(pele, local)
brilho_ = Pile()
for s in (-1, 1):
    giro = euler(0, s * 24, s * 16)
    c = vec(s * 0.047, 0.042, 0.119)
    casca(brilho_, [c + giro @ vec(math.cos(a) * 0.029, math.sin(a) * 0.021, 0) for a in np.linspace(0, math.tau, 9)[:-1]] + [c + giro @ vec(0, 0, 0.017), c - giro @ vec(0, 0, 0.02)], b, ('LumeWhite',) * 3, 5)
    local = Pile()
    local.block(c + giro @ vec(-s * 0.004, 0, 0.0155), (0.0075, 0.03, 0.006), 'EyeBlack', b, 0.002, giro)
    P.put(pele, local)
P.put(luz, brilho_)
for s, e in lados:
    raiz = f.bones['orelha' + e][0]
    fora = unit(vec(s * 0.42, 1.0, -0.12))
    lado_ = unit(np.cross(fora, vec(0, 0, 1)))
    frente = np.cross(lado_, fora) * (1 if np.cross(lado_, fora)[2] > 0 else -1)
    linhas = []
    for t, w in ((-0.12, 0.05), (0.2, 0.074), (0.5, 0.072), (0.78, 0.045), (1.0, 0.006)):
        c = raiz + fora * 0.25 * t - frente * 0.03 * t * t
        linhas.append([c - lado_ * w + frente * w * 0.5, c - lado_ * w * 0.6 + frente * 0.005, c, c + lado_ * w * 0.6 + frente * 0.005, c + lado_ * w + frente * w * 0.5])
    start = len(membrana.faces)
    pele.sheet(linhas, pelo, 'orelha' + e, 0.012, 40, 'LumeViolet')
    for u in (1, 2, 3): luz.tube([linhas[0][u] + frente * 0.01, linhas[1][u] + frente * 0.01, linhas[2][u] + frente * 0.01, linhas[3][u] + frente * 0.008], [0.004, 0.0055, 0.005, 0.002], 'LumeCyan', 'orelha' + e, 4, 60)

pontos = dict(ombro=vec(-0.11, 0.5, 0.09), cotovelo=vec(-0.36, 0.53, -0.05), pulso=vec(-0.7, 0.58, 0.16), t1=vec(-1.24, 0.565, 0.02), t2=vec(-1.06, 0.52, -0.36), t3=vec(-0.66, 0.48, -0.5), tornozelo=vec(-0.05, 0.42, -0.29))
j1, j2 = vec(-1.02, 0.585, 0.12), vec(-0.93, 0.56, -0.14)


def curva(pts, t):
    seg = np.linalg.norm(np.diff(np.array(pts), axis=0), axis=1)
    total = np.concatenate([[0], np.cumsum(seg)]) / seg.sum()
    return vec(*[np.interp(t, total, [p[i] for p in pts]) for i in range(3)])


def pesos(e, tabela):
    def field(points):
        out = {}
        for i, p in enumerate(points):
            key = tuple(np.round(p if e == 'E' else flip(p), 4))
            alvo = min(tabela, key=lambda q: (q[0][0] - key[0]) ** 2 + (q[0][1] - key[1]) ** 2 + (q[0][2] - key[2]) ** 2)
            for n, w in alvo[1].items(): out.setdefault(n, np.zeros(len(points)))[i] = w
        return {(n if n[-1] not in 'E' else n[:-1] + e): w for n, w in out.items()}
    return field


def painel(nome, A, B, ossosA, ossosB, recorte, linhas=5, colunas=5, cor=None):
    tabela, grade = [], []
    for i in range(linhas):
        s = i / (linhas - 1)
        linha = []
        for k_ in range(colunas):
            t = k_ / (colunas - 1)
            corte = s * (1 - recorte * 4 * t * (1 - t) * s)
            a, b_ = curva(A, corte), curva(B, corte)
            p = a + (b_ - a) * t + vec(0, -0.03 * 4 * t * (1 - t) * s, 0)
            w = {}
            for ossos, quanto in ((ossosA, 1 - t), (ossosB, t)):
                for n, q in ossos(corte).items(): w[n] = w.get(n, 0) + q * quanto
            linha.append(p)
            tabela.append((tuple(np.round(p, 4)), {n: q for n, q in w.items() if q > 0.01}))
        grade.append(linha)
    for s, e in lados:
        rows = grade if s < 0 else [[flip(p) for p in linha] for linha in grade][::-1]
        tom_ = (lambda u, v: 'LumeBlue' if u > 0.75 else 'LumeBlueDeep' if u > 0.35 else 'VeilDeep') if s < 0 else (lambda u, v: 'LumeBlue' if u < 0.25 else 'LumeBlueDeep' if u < 0.65 else 'VeilDeep')
        membrana.sheet(rows, tom_, pesos(e, tabela), 0.006, 60, 'VeilDeep')


duro = lambda n: (lambda t: {n: 1.0})
def dedo(base, ponta, onde): return lambda t: {base: 1.0 - np.clip((t - onde + 0.12) / 0.24, 0, 1), ponta: float(np.clip((t - onde + 0.12) / 0.24, 0, 1))}


painel('p1', [pontos['pulso'], j1, pontos['t1']], [pontos['pulso'], j2, pontos['t2']], dedo('dedo1E', 'ponta1E', 0.59), dedo('dedo2E', 'ponta2E', 0.56), 0.2)
painel('p2', [pontos['pulso'], j2, pontos['t2']], [pontos['pulso'], pontos['t3']], dedo('dedo2E', 'ponta2E', 0.56), duro('dedo3E'), 0.22)
braco_ = [pontos['ombro'], pontos['cotovelo'], pontos['pulso']]
tabela, grade = [], []
for i in range(5):
    v = i / 4
    linha = []
    for k_ in range(7):
        u = k_ / 6
        topo = curva(braco_, u)
        fundo = pontos['tornozelo'] + (pontos['t3'] - pontos['tornozelo']) * u + vec(0, 0, 0.13 * 4 * u * (1 - u)) if u > 0 else pontos['tornozelo']
        lado0 = curva([pontos['ombro'], vec(-0.05, 0.45, -0.1), pontos['tornozelo']], v)
        lado1 = curva([pontos['pulso'], pontos['t3']], v)
        reto = topo + (fundo - topo) * v
        p = reto + (lado0 - (topo if u else pontos['ombro']) * 0 - curva([pontos['ombro'], pontos['tornozelo']], v)) * (1 - u) + vec(0, -0.035 * 4 * v * (1 - v) * u, 0)
        arm = {'bracoE': 1.0 - float(np.clip((u - 0.32) / 0.2, 0, 1)), 'antebracoE': float(np.clip((u - 0.32) / 0.2, 0, 1))}
        w = {'corpo': (1 - u) ** 2 * 0.8}
        fora = u ** 2 * min(1.0, v * 1.6)
        w['dedo3E'] = fora
        resto = max(0.0, 1 - w['corpo'] - fora)
        for n, q in arm.items(): w[n] = w.get(n, 0) + q * resto * (1 - 0.35 * v * (1 - u))
        w['quadril'] = resto * 0.35 * v * (1 - u)
        total = sum(w.values())
        linha.append(p)
        tabela.append((tuple(np.round(p, 4)), {n: q / total for n, q in w.items() if q / total > 0.01}))
    grade.append(linha)
for s, e in lados:
    rows = [list(r) for r in zip(*grade)] if s < 0 else [[flip(p) for p in r] for r in zip(*grade)][::-1]
    membrana.sheet(rows, lambda u, v: 'LumeBlue' if v > 0.75 else 'LumeBlueDeep' if v > 0.4 else 'VeilDeep', pesos(e, tabela), 0.006, 60, 'VeilDeep')

for s, e in lados:
    F = (lambda p: p) if s < 0 else flip
    A, C, W = F(pontos['ombro']), F(pontos['cotovelo']), F(pontos['pulso'])
    pele.tube([A, mix(A, C, 0.5) + (0, 0.012, 0), C], [0.032, 0.027, 0.02], pelo, 'braco' + e, 6, 60)
    pele.tube([C, mix(C, W, 0.4) + (0, 0.014, 0), W], [0.02, 0.022, 0.016], pelo, 'antebraco' + e, 6, 60)
    pele.sphere(W, 0.022, pelo, 'antebraco' + e, None, 4, 6)
    pele.spike(W + (0, 0.01, 0.01), W + vec(s * -0.02, 0.035, 0.1), 0.014, 'CharTeeth', 'antebraco' + e, 5, (0, 0.02, 0), steps=2)
    for base, ponta, meio, tip, r in (('dedo1', 'ponta1', j1, pontos['t1'], 0.013), ('dedo2', 'ponta2', j2, pontos['t2'], 0.011)):
        pele.tube([W, mix(W, F(meio), 0.5) + (0, 0.006, 0), F(meio)], [r, r * 0.95, r * 0.8], pelo, base + e, 5, 60)
        pele.tube([F(meio), F(tip)], [r * 0.8, r * 0.3], pelo, ponta + e, 5, 60)
        luz.tube([mix(W, F(meio), 0.1) + (0, 0.012, 0), mix(W, F(meio), 0.55) + (0, 0.015, 0), F(meio) + (0, 0.011, 0)], [0.004, 0.0065, 0.006], 'LumeCyan', base + e, 4, 60)
        luz.tube([F(meio) + (0, 0.011, 0), mix(F(meio), F(tip), 0.6) + (0, 0.008, 0), F(tip)], [0.006, 0.0045, 0.0015], 'LumeCyan', ponta + e, 4, 60)
    pele.tube([W, mix(W, F(pontos['t3']), 0.5) + (0, 0.004, 0), F(pontos['t3'])], [0.011, 0.009, 0.004], pelo, 'dedo3' + e, 5, 60)
    luz.tube([mix(W, F(pontos['t3']), 0.12) + (0, 0.011, 0), mix(W, F(pontos['t3']), 0.6) + (0, 0.01, 0), F(pontos['t3'])], [0.004, 0.0055, 0.0015], 'LumeCyan', 'dedo3' + e, 4, 60)
    foot_ = F(vec(-0.07, 0.42, -0.29))
    for u in (-1, 0, 1): pele.spike(foot_, foot_ + vec(u * 0.018, -0.012, -0.062), 0.011, 'CharTeeth', 'pe' + e, 4, (0, 0.012, 0), steps=2)

bolsa.sphere((0, 0.352, 0.055), (0.062, 0.058, 0.09), 'LumeCyan', 'bolsa', euler(-14), 7, 10)
bolsa.sphere((0, 0.375, 0.135), (0.04, 0.04, 0.05), 'LumeWhite', 'bolsa', euler(-30), 5, 8)

f.part('BrilhoBolsa', bolsa)
f.part('BrilhoVeias', luz)
f.part('CristalAsa', membrana)
f.part('Corpo', pele)
guarda(f)
print('triangulos', len(pele.faces), len(membrana.faces), len(luz.faces), len(bolsa.faces))
if __name__ == '__main__':
    turnaround(f, angles=(32, 90, 205, 0), size=620)
    retrato(f, angles=(28,), size=620)
    retrato(f, angles=(16,), size=620, look=(0, 0.54, 0.25), reach=0.3, name='rosto', high=0.06)
