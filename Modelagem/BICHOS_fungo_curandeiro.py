from BICHOS_caverna import *

talo, sombra, capa, escura, claro = 'FungusStem', 'OldBone', 'CavernMoss', 'CavernMossDark', 'CavernGrassTip'
f = Fera('fungo_curandeiro')
f.root = 'corpo'
f.bone('corpo', (0, 0.3, 0))
f.bone('peito', (0, 0.48, 0), 'corpo')
f.bone('cabeca', (0, 0.62, 0.01), 'peito')
f.bone('chapeu1', (0, 0.8, 0.0), 'cabeca')
f.bone('chapeu2', (0, 1.02, -0.05), 'chapeu1')
f.bone('chapeu3', (0.02, 1.19, -0.16), 'chapeu2')
f.bone('bracoE', (-0.12, 0.55, 0.0), 'peito', True)
f.bone('antebracoE', (-0.23, 0.46, 0.02), 'bracoE', True)
f.bone('maoE', (-0.31, 0.38, 0.1), 'antebracoE', True)
f.bone('pernaE', (-0.075, 0.24, 0), 'corpo', True)
f.bone('canelaE', (-0.085, 0.145, 0.02), 'pernaE', True)
f.bone('peE', (-0.09, 0.05, 0.0), 'canelaE', True)
f.bone('saiaF', (0, 0.42, 0.08), 'corpo')
f.bone('saiaT', (0, 0.42, -0.08), 'corpo')
f.bone('cajado', (0.33, 0.37, 0.13), 'maoD')
f.bone('lume', (0.3, 1.2, 0.27), 'cajado')
for s, e in lados: f.leg('P' + e, 'perna' + e, 'canela' + e, 'pe' + e, (s * 0.09, 0, 0.02))

m = Massa(0.0105, 0.03)
m.on('pele', talo)
m.ball((0, 0.33, 0), (0.125, 0.13, 0.115), 'corpo', 0.04)
m.ball((0, 0.5, 0.0), (0.105, 0.1, 0.095), 'peito', 0.05)
m.cone((0, 0.54, 0), (0, 0.64, 0.01), 0.07, 0.075, 'cabeca', 0.03)
m.ball((0, 0.715, 0.02), (0.145, 0.115, 0.13), 'cabeca', 0.04)
m.ball((0.075, 0.67, 0.085), (0.05, 0.04, 0.05), 'cabeca', 0.03, None, True)
for s, e in lados:
    A, B, C = (f.bones[n + e][0] for n in ('braco', 'antebraco', 'mao'))
    m.cone(A - vec(s * 0.02, 0, 0), B, 0.036, 0.028, 'braco' + e, 0.03)
    m.cone(B, C, 0.028, 0.024, 'antebraco' + e, 0.015)
    m.ball(C + (0, -0.008, 0.012), (0.03, 0.03, 0.032), 'mao' + e, 0.012)
    for k in range(3):
        u = k - 1
        if s > 0: m.cone(C + vec(0.004, 0.012 - 0.022 * k + 0.01, 0.03), C + vec(0.036, 0.012 - 0.022 * k + 0.01, 0.055), 0.0135, 0.011, 'mao' + e, 0.008)
        else: m.cone(C + vec(u * 0.018, -0.02, 0.026), C + vec(u * 0.034, -0.052, 0.05), 0.0135, 0.009, 'mao' + e, 0.008)
    m.cone(C + vec(-s * 0.018, 0.0, 0.016), C + vec(-s * 0.03, 0.012, 0.05), 0.013, 0.01, 'mao' + e, 0.008)
    H, K, F = (f.bones[n + e][0] for n in ('perna', 'canela', 'pe'))
    m.cone(H, K, 0.05, 0.04, 'perna' + e, 0.03)
    m.cone(K, F, 0.04, 0.036, 'canela' + e, 0.012)
    m.ball((s * 0.09, 0.034, 0.03), (0.05, 0.036, 0.07), 'pe' + e, 0.02)
    m.box((s * 0.1, -0.05, 0.0), (0.1, 0.05, 0.2), 'pe' + e, 0.004, None, 0.0, cut=True)
    m.ball((s * 0.062, 0.708, 0.13), (0.045, 0.05, 0.04), 'cabeca', 0.012, cut=True)
m.ball((0, 0.652, 0.143), (0.02, 0.013, 0.03), 'cabeca', 0.006, cut=True)
m.stain('pele', escura, inside(*pair(brush((0.062, 0.708, 0.128), (0.055, 0.061, 0.045)))))
m.stain('pele', 'CharMouth', inside(brush((0, 0.652, 0.138), (0.022, 0.015, 0.03))))
m.stain('pele', sombra, ragged(lambda p: 0.13 - p[:, 1], 3, 0.1, 0.02))
m.stain('pele', capa, ragged(any_of(inside(brush((-0.33, 0.33, 0.13), 0.075)), inside(brush((0.34, 0.37, 0.13), 0.065)), lambda p: 0.055 - p[:, 1]), 5, 0.06, 0.012))
pele = m.mesh(1500, fine=7)

luz, brilho_ = Pile(), Pile()
for s in (-1, 1):
    giro = euler(-4, s * 20, 0)
    c = vec(s * 0.06, 0.706, 0.108)
    luz.sphere(c, (0.034, 0.04, 0.022), 'FungusGlow', 'cabeca', giro, 5, 10)
    pele.sphere(c + giro @ vec(-s * 0.004, 0.002, 0.018), (0.011, 0.02, 0.008), 'Black', 'cabeca', giro, 3, 7)
    pele.tube([(s * 0.03, 0.757, 0.146), (s * 0.062, 0.773, 0.142), (s * 0.098, 0.762, 0.122)], [0.005, 0.009, 0.004], escura, 'cabeca', 5, 60)

for (y, raio, alto, solto, n, tom1, tom2, seed) in ((0.545, 0.085, 0.1, 0.05, 14, claro, capa, 1), (0.47, 0.1, 0.13, 0.075, 16, talo, capa, 2), (0.375, 0.115, 0.17, 0.095, 18, talo, sombra, 3)):
    sorteio = sorte.Random(seed)
    tufo = [sorteio.uniform(-1, 1) for _ in range(n)]
    linhas = []
    for i in range(n + 1):
        a = math.tau * i / n
        d = vec(math.sin(a), 0, math.cos(a))
        fora = 0.016 * (1 if i % 2 else -1)
        cai = alto * (1 + 0.16 * tufo[i % n])
        linhas.append([d * raio + vec(0, y, 0), d * (raio + solto * 0.6 + fora * 0.5) + vec(0, y - cai * 0.42, 0), d * (raio + solto + fora) + vec(0, y - cai, 0)])
    peso = lambda points: (lambda z: {'corpo': np.full(len(points), 0.35), 'saiaF': 0.65 * np.clip(0.5 + z / 0.16, 0, 1), 'saiaT': 0.65 * np.clip(0.5 - z / 0.16, 0, 1)})(np.asarray(points)[:, 2])
    pele.sheet(linhas[::-1], lambda u, v, a_=tom1, b_=tom2: b_ if v > 0.4 else a_, 'peito' if y > 0.5 else peso, 0.012, 50, escura)

centros = [vec(0, 0.785, 0.0), vec(0, 0.83, -0.004), vec(0, 0.92, -0.02), vec(0.0, 1.02, -0.055), vec(0.012, 1.12, -0.11), vec(0.03, 1.185, -0.19), vec(0.05, 1.19, -0.28), vec(0.06, 1.15, -0.345)]
raios = [0.36, 0.235, 0.165, 0.118, 0.084, 0.056, 0.033, 0.01]
eixos = [vec(0, 1, 0)] + [unit(b - a) for a, b in zip(centros[:-1], centros[1:])]
def osso_chapeu(points):
    y = np.asarray(points)[:, 1]
    z = np.asarray(points)[:, 2]
    s2 = np.clip((y - 0.94) / 0.14, 0, 1) if True else 0
    s3 = np.clip((-z - 0.12) / 0.08, 0, 1) * (y > 1.02)
    return {'chapeu1': (1 - s2), 'chapeu2': s2 * (1 - s3), 'chapeu3': s2 * s3}
random = sorte.Random(8)
n = 16
points, faces = [], []
for i, (c, r, d) in enumerate(zip(centros, raios, eixos)):
    frame = facing(d, (0, 0, -1)) if i else np.stack([vec(1, 0, 0), vec(0, 0, -1), vec(0, 1, 0)], axis=1)
    for k in range(n):
        a = math.tau * k / n
        r_ = r * (1 + (0.07 * math.sin(3 * a + 1) + 0.03 * math.sin(7 * a) if i == 0 else 0.03 * math.sin(4 * a + i)))
        q = c + frame @ vec(math.cos(a) * r_, math.sin(a) * r_, 0)
        if i == 0: q[1] += 0.022 * math.sin(2 * a + 0.6) - 0.012 + 0.075 * max(0.0, q[2] / 0.36) ** 1.3 - 0.03 * max(0.0, -q[2] / 0.36)
        points.append(q)
points.append(centros[-1] + eixos[-1] * 0.02)
for i in range(len(centros) - 1):
    for k in range(n):
        a, b_ = i * n + k, i * n + (k + 1) % n
        faces += [(a, b_, b_ + n), (a, b_ + n, a + n)]
for k in range(n): faces.append(((len(centros) - 1) * n + k, (len(centros) - 1) * n + (k + 1) % n, len(points) - 1))
points, faces = np.array(points), np.array(faces)
meio = points[faces].mean(axis=1)
perto = np.array([centros[int(np.argmin([np.linalg.norm(q - c) for c in centros]))] for q in meio])
normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
errado = np.sum(normal * (meio - perto + vec(0, 0.05, 0)), axis=1) < 0
faces[errado] = faces[errado][:, ::-1]
def tom_chapeu(q): return escura if q[1] < 0.81 and np.linalg.norm(q[[0, 2]]) > 0.27 else capa if q[1] < 1.14 and q[2] > -0.2 else claro
pele.raw(points, faces, tom_chapeu, osso_chapeu, 40)
def borda_(k, dentro, desce): return points[k % n] * vec(dentro, 1, dentro) + vec(0, -desce, 0)
baixo = [[borda_(k, 1.0, 0.0), borda_(k, 0.97, 0.022), borda_(k, 0.42, -0.012)] for k in range(n + 1)]
pele.sheet(baixo, lambda u, v: escura if v < 0.5 else talo, 'chapeu1', 0.008, 60, escura)
for k in range(20):
    a = math.tau * k / 20
    d = vec(math.sin(a), 0, math.cos(a))
    sobe = lambda r: 0.075 * max(0.0, d[2] * r / 0.36) ** 1.3 - 0.03 * max(0.0, -d[2] * r / 0.36)
    brilho_.sheet([[d * r + vec(0, y0 - 0.004 + sobe(r), 0), d * r + vec(0, y1 + sobe(r), 0)] for r, y0, y1 in ((0.15, 0.785, 0.735), (0.23, 0.785, 0.757), (0.3, 0.785, 0.772))], 'FungusGlow' if k % 2 else 'LumeTeal', 'chapeu1', 0.012, 60)
for a, t, w in ((0.3, 1.4, 0.034), (1.5, 1.7, 0.028), (2.6, 1.3, 0.036), (3.7, 1.8, 0.03), (4.8, 1.35, 0.032), (5.7, 2.0, 0.024), (0.9, 2.6, 0.022), (3.1, 2.8, 0.024), (5.1, 3.1, 0.02), (2.0, 0.55, 0.03), (4.2, 0.5, 0.034), (0.0, 0.5, 0.028)):
    i = int(t)
    u = t - i
    k = a / math.tau * n
    k0 = int(k)
    def anel(j): return mix(points[j * n + k0 % n], points[j * n + (k0 + 1) % n], k - k0)
    q = mix(anel(i), anel(i + 1), u)
    n_ = unit(np.cross(anel(i + 1) - anel(i), points[i * n + (k0 + 1) % n] - points[i * n + k0 % n]))
    if n_ @ (q - mix(centros[i], centros[i + 1], u) + vec(0, 0.02, 0)) < 0: n_ = -n_
    luz.sphere(q, (w, w * 0.92, 0.011), 'FungusGlow', 'chapeu1' if t < 2 else 'chapeu2', facing(n_), 3, 8)

graveto = [vec(0.325, 0.02, 0.1), vec(0.34, 0.2, 0.115), vec(0.325, 0.37, 0.13), vec(0.345, 0.62, 0.125), vec(0.325, 0.88, 0.12), vec(0.345, 1.1, 0.105), vec(0.355, 1.27, 0.13), vec(0.335, 1.36, 0.2), vec(0.305, 1.345, 0.27)]
pele.tube(graveto, [0.013, 0.018, 0.0165, 0.02, 0.0175, 0.02, 0.0175, 0.013, 0.007], 'BarkGray', 'cajado', 7, 45)
pele.tube([graveto[5], graveto[5] + vec(0.05, 0.08, -0.03), graveto[5] + vec(0.06, 0.16, -0.02)], [0.013, 0.01, 0.003], 'BarkGray', 'cajado', 5, 45)
for q, r in ((graveto[3], 0.03), (graveto[5], 0.027)): pele.sphere(q, (r, r * 0.8, r), 'RootDark', 'cajado', None, 4, 7)
for i in range(7):
    a = i * 1.1
    pele.tube([mix(graveto[4], graveto[5], i / 7) + vec(math.cos(a), 0, math.sin(a)) * 0.021, mix(graveto[4], graveto[5], (i + 1) / 7) + vec(math.cos(a + 1.1), 0, math.sin(a + 1.1)) * 0.021], [0.0055, 0.0055], capa, 'cajado', 4, 60)
fio = [graveto[-1], vec(0.301, 1.3, 0.272), vec(0.3, 1.25, 0.27)]
pele.tube(fio, [0.005, 0.005, 0.005], 'RootDark', 'lume', 4, 60)
pele.sphere((0.3, 1.245, 0.27), (0.03, 0.02, 0.03), escura, 'lume', None, 4, 8)
for i in range(5):
    a = math.tau * i / 5
    d = vec(math.sin(a), 0, math.cos(a))
    pele.tube([vec(0.3, 1.24, 0.27) + d * 0.022, vec(0.3, 1.19, 0.27) + d * 0.062, vec(0.3, 1.125, 0.27) + d * 0.036, vec(0.3, 1.1, 0.27)], [0.007, 0.0065, 0.006, 0.005], 'RootDark', 'lume', 4, 60)
nucleo = Pile()
nucleo.sphere((0.3, 1.175, 0.27), (0.05, 0.058, 0.05), 'FungusGlow', 'lume', None, 7, 10)
for i, (x, z, h, r) in enumerate(((-0.16, -0.06, 0.05, 0.03), (0.13, -0.12, 0.065, 0.034), (0.05, 0.19, 0.04, 0.026))):
    base = vec(x, 0.835 if i < 2 else 0.825, z)
    d = unit(vec(x * 2.4, 1, z * 2.4))
    pele.tube([base, base + d * h], [r * 0.35, r * 0.28], talo, 'chapeu1', 6, 60)
    pele.sphere(base + d * h, (r, r * 0.8, r), 'FungusCap', 'chapeu1', facing(d) @ euler(90), 4, 8, False, 0.0, 0.52, 0.15)
corda = [vec(math.sin(a) * 0.118, 0.44 + 0.045 * math.cos(a - 0.7), math.cos(a) * 0.112) for a in np.linspace(0, math.tau, 17)]
pele.tube(corda, [0.008] * 17, 'Rope', 'peito', 5, 70, caps=False)
for x, tom_ in ((-0.055, 'LumeViolet'), (0.0, 'GeodePink'), (0.05, 'LumeCyan')): cristal(pele, (x, 0.425 - abs(x) * 0.1, 0.128), (x * 1.1, 0.365 - abs(x) * 0.2, 0.137), 0.012, (tom_, tom_, tom_), 'peito', int(x * 100) + 9, 5, 0.5)

f.part('BrilhoLume', nucleo)
f.part('BrilhoLamelas', brilho_)
f.part('BrilhoPintas', luz)
f.part('Corpo', pele)
guarda(f)
print('triangulos', len(pele.faces), len(brilho_.faces), len(luz.faces), len(nucleo.faces))
if __name__ == '__main__':
    turnaround(f, angles=(32, 90, 205, 0), size=620)
    retrato(f, angles=(28,), size=620, person_=(0.9, 0, -0.2))
    retrato(f, angles=(14,), size=620, look=(0, 0.75, 0.05), reach=0.42, name='rosto', high=0.02)
