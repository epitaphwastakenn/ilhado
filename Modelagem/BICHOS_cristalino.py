from BICHOS_caverna import *

f = Fera('cristalino')
f.root = 'corpo'
f.bone('corpo', (0, 0.56, 0))
f.bone('torax', (0, 0.58, 0.18), 'corpo')
f.bone('cabeca', (0, 0.56, 0.46), 'torax')
f.bone('abdo1', (0, 0.58, -0.18), 'corpo')
f.bone('abdo2', (0, 0.55, -0.43), 'abdo1')
f.bone('cauda', (0, 0.5, -0.66), 'abdo2')
f.bone('mandibulaE', (-0.15, 0.36, 0.84), 'cabeca', True)
f.bone('nucleo', (0, 0.84, 0.0), 'corpo')
f.bone('casca1E', (-0.5, 0.6, 0.27), 'torax', True)
f.bone('casca2E', (-0.52, 0.6, -0.02), 'corpo', True)
f.bone('casca3E', (-0.48, 0.58, -0.27), 'abdo1', True)
pares = (('F', 'torax', 0.34, 0.6, 0.76, 0.84), ('M', 'corpo', -0.01, 0.0, 0.0, 0.0), ('T', 'abdo1', -0.32, -0.54, -0.72, -0.8))
for nome, dono, z0, z1, z2, z3 in pares:
    largo = 0.06 if nome == 'M' else 0.0
    f.bone('perna' + nome + 'E', (-0.36, 0.5, z0), dono, True)
    f.bone('canela' + nome + 'E', (-0.76 - largo, 0.84, z1), 'perna' + nome + 'E', True)
    f.bone('pata' + nome + 'E', (-0.97 - largo, 0.34, z2), 'canela' + nome + 'E', True)
    for s, e in lados: f.leg(nome + e, 'perna' + nome + e, 'canela' + nome + e, 'pata' + nome + e, (s * (1.04 + largo), 0, z3))

cacos = [('caco0', 'cabeca', (0, 0.78, 0.62), (0, 0.62, 0.8)), ('caco1', 'casca1E', (-0.36, 0.86, 0.26), (-0.72, 0.8, 0.52)), ('caco2', 'casca1D', (0.36, 0.86, 0.26), (0.72, 0.8, 0.52)), ('caco3', 'casca2E', (-0.42, 0.86, -0.06), (-0.95, 0.78, -0.02)), ('caco4', 'casca2D', (0.42, 0.86, -0.06), (0.95, 0.78, -0.02)), ('caco5', 'abdo2', (-0.27, 0.76, -0.46), (-0.66, 0.8, -0.6)), ('caco6', 'abdo2', (0.27, 0.76, -0.46), (0.66, 0.8, -0.6)), ('caco7', 'cauda', (0, 0.6, -0.8), (0, 0.55, -0.9))]
for nome, dono, spot, _ in cacos: f.bone(nome, spot, dono)

m = Massa(0.021, 0.06)
m.on('mole', 'CavernRockDark')
m.ball((0, 0.56, 0.16), (0.42, 0.24, 0.26), 'torax', 0.1)
m.ball((0, 0.57, -0.06), (0.42, 0.25, 0.24), 'corpo', 0.1)
m.ball((0, 0.55, -0.3), (0.37, 0.22, 0.22), 'abdo1', 0.1)
m.ball((0, 0.5, -0.52), (0.29, 0.19, 0.2), 'abdo2', 0.1)
m.ball((0, 0.45, -0.7), (0.2, 0.14, 0.18), 'cauda', 0.1)
m.ball((0, 0.52, 0.52), (0.36, 0.2, 0.24), 'cabeca', 0.08)
m.ball((0, 0.42, 0.7), (0.24, 0.13, 0.17), 'cabeca', 0.08)
for nome, dono, z0, z1, z2, z3 in pares: m.cone((-0.24, 0.5, z0 * 0.9), (-0.4, 0.52, z0), 0.15, 0.12, dono, 0.06, True)
m.ball((0, 0.98, 0.02), (0.19, 0.2, 0.44), 'corpo', 0.05, cut=True)
m.stain('mole', 'GeodePurple', inside(brush((0, 0.96, 0.02), (0.24, 0.3, 0.5))))
m.stain('mole', 'VeilDeep', ragged(lambda p: 0.42 - p[:, 1], 3, 0.2, 0.05))
pele = m.mesh(1250, fine=6)


def arco(z, w, y0, h, bojo=0.0, gap=0.0, sides=11, full=112, drop=0.0, seed=1, rough=0.012):
    random = sorte.Random(seed)
    out = []
    for i in range(sides):
        a = math.radians(-full + 2 * full * i / (sides - 1))
        lobe = bojo * max(0.0, math.cos(a * 1.9)) ** 2
        x = math.copysign(abs(math.sin(a)) ** 0.86, math.sin(a)) * w
        y = y0 + math.cos(a) * h + lobe - drop * abs(math.sin(a)) ** 4
        out.append(vec(x + random.uniform(-rough, rough), y + random.uniform(-rough, rough), z - 0.06 * abs(math.sin(a)) ** 2 + random.uniform(-rough, rough)))
    return out


def placa(z0, z1, w, y0, h, bone, seed, flare=0.055, sides=11, full=112, grow=0.96, thick=0.05):
    a = arco(z0, w * grow, y0, h * 0.97, 0.02, sides=sides, full=full, seed=seed)
    b = arco(z0 + (z1 - z0) * 0.45, w * 1.03, y0, h + 0.022, 0.03, sides=sides, full=full, seed=seed + 1)
    c = arco(z1, w * 1.0, y0, h + flare, 0.03, sides=sides, full=full, seed=seed + 2)
    return [list(linha) for linha in zip(a, b, c)]


def metades(rows, corte):
    n = len(rows)
    return rows[:n // 2 + 1 - corte], rows[n // 2 + corte:]


def borda(rows, lado):
    linha = rows[-1] if lado < 0 else rows[0]
    return linha


segmentos = [('casca1', 0.47, 0.08, 0.56, 0.52, 0.36, 21), ('casca2', 0.16, -0.2, 0.58, 0.52, 0.4, 31), ('casca3', -0.1, -0.44, 0.53, 0.5, 0.39, 41)]
veias = Pile()
cristais = Pile()
nucleo = Pile()
for bone, z0, z1, w, y0, h, seed in segmentos:
    esquerda, direita = metades(placa(z0, z1, w, y0, h, bone, seed, sides=13), 1)
    for lado, half in ((-1, esquerda), (1, direita)):
        bone = bone[:6] + ('E' if lado < 0 else 'D')
        chapa(pele, half, bone, 0.055, rocha, seed + lado)
        beira = half[-1] if lado < 0 else half[0]
        dentro = [q + vec(-lado * 0.035, -0.075, 0) for q in beira]
        agata = [q + vec(-lado * 0.012, 0.012, 0) for q in beira]
        faixa = [agata, dentro] if lado < 0 else [dentro, agata]
        chapa(cristais, faixa, bone, 0.028, ('LumeWhite', 'LumeWhite', 'GeodePink'), seed, 0.0)
        for k, ponta in enumerate((half[0], half[-1]) if lado < 0 else (half[-1], half[0])):
            if k: continue
            q = ponta[1]
            casca(pele, [q + vec(lado * -0.03, 0.05, 0.12), q + vec(lado * -0.03, 0.05, -0.1), q + vec(lado * -0.08, -0.03, 0.1), q + vec(lado * -0.08, -0.03, -0.1), q + vec(lado * 0.11, -0.05, -0.02), q + vec(lado * 0.13, -0.09, -0.14)], bone, rocha, seed + 5)
        linha = [q + vec(0, -0.028, 0.004) for q in [r[0] for r in (half[2:] if lado < 0 else half[:-2])]]
        veias.tube(linha, [0.013] * len(linha), 'GeodePink', bone, 4, 60)
for bone, z0, z1, w, y0, h, seed in (('abdo2', -0.36, -0.64, 0.44, 0.46, 0.35, 51), ('cauda', -0.57, -0.84, 0.32, 0.41, 0.27, 61)):
    rows = placa(z0, z1, w, y0, h, bone, seed, sides=11)
    chapa(pele, rows, bone, 0.055, rocha, seed)
    veias.tube([r[0] + vec(0, -0.03, 0.004) for r in rows[2:-2]], [0.012] * (len(rows) - 4), 'GeodePink', bone, 4, 60)
    for lado, q in ((-1, rows[0][1]), (1, rows[-1][1])): casca(pele, [q + vec(lado * -0.03, 0.05, 0.1), q + vec(lado * -0.03, 0.05, -0.09), q + vec(lado * -0.08, -0.02, 0.08), q + vec(lado * -0.08, -0.02, -0.08), q + vec(lado * 0.1, -0.05, -0.06), q + vec(lado * 0.1, -0.09, -0.16)], bone, rocha, seed + 7)

escudo = []
random = sorte.Random(70)
for i in range(13):
    a = math.radians(-108 + 216 * i / 12)
    s_, c_ = math.sin(a), math.cos(a)
    linha = []
    frente = max(0.0, c_) ** 1.5
    for t, r, y in ((0.0, 0.44, 0.0), (0.36, 0.68, -0.035), (0.72, 0.92, -0.125), (1.0, 1.03, -0.29)):
        dente = (0.055 if i % 2 == 0 else -0.045) * t
        x = s_ * 0.58 * (r + dente * 0.5)
        z = 0.4 + (0.12 + 0.48 * (r + dente)) * c_ if c_ > 0 else 0.4 + 0.12 * c_ * r
        alto = 0.88 + y * (1 - 0.46 * frente * t) - 0.05 * abs(s_) + (0.055 if i in (3, 6, 9) else -0.012) * (1 - t * 0.6) + random.uniform(-0.008, 0.008)
        linha.append(vec(x, alto, z))
    escudo.append(linha)
chapa(pele, escudo, 'cabeca', 0.07, rocha, 71, 0.14, 8)
casca(pele, [(-0.15, 0.87, 0.42), (0.15, 0.87, 0.42), (-0.11, 0.97, 0.5), (0.11, 0.97, 0.5), (-0.07, 0.87, 0.86), (0.07, 0.87, 0.86), (0, 0.99, 0.62), (0, 0.76, 1.1), (-0.12, 0.8, 0.8), (0.12, 0.8, 0.8), (0, 0.9, 0.92)], 'cabeca', rocha, 72)
escuro = ('CavernRock', 'CavernRockDark', 'CavernRockDark')
casca(pele, [(-0.36, 0.7, 0.6), (0.36, 0.7, 0.6), (-0.3, 0.5, 0.72), (0.3, 0.5, 0.72), (-0.2, 0.7, 0.8), (0.2, 0.7, 0.8), (-0.1, 0.5, 0.86), (0.1, 0.5, 0.86), (0, 0.66, 0.9), (0, 0.44, 0.84), (-0.36, 0.5, 0.5), (0.36, 0.5, 0.5), (-0.18, 0.42, 0.7), (0.18, 0.42, 0.7)], 'cabeca', escuro, 73)
for lado in (-1, 1):
    base = vec(lado * 0.54, 0.56, 0.42)
    casca(pele, [base + vec(0, 0.09, 0.15), base + vec(0, -0.06, 0.14), base + vec(lado * 0.07, 0.02, 0.05), base + vec(-lado * 0.08, 0.06, -0.02), base + vec(-lado * 0.07, -0.06, -0.02), base + vec(lado * 0.2, -0.05, -0.42)], 'cabeca', rocha, 74 + lado)
    giro = facing(unit(vec(lado * 0.42, 0.02, 0.9))) @ euler(0, 0, lado * 22)
    olho = vec(lado * 0.17, 0.6, 0.83)
    casca(veias, [olho + giro @ vec(x, y, z) for x, y, z in ((-0.095, 0.006, 0), (0.1, 0.012, 0), (-0.045, 0.045, 0.008), (0.045, 0.05, 0.008), (-0.045, -0.034, 0.008), (0.045, -0.032, 0.008), (0, 0.004, 0.032), (0, 0, -0.05))], 'cabeca', ('LumeWhite',) * 3, 76 + lado)
    casca(pele, [olho + giro @ vec(x, y, z) for x, y, z in ((-0.13, 0.05, -0.05), (0.14, 0.055, -0.05), (-0.12, 0.05, 0.04), (0.12, 0.06, 0.03), (0.0, 0.055, 0.06), (0, 0.1, 0.0), (-0.08, 0.1, -0.02), (0.08, 0.1, -0.02))], 'cabeca', rocha, 78 + lado)
    for k, (x, y, z, r_) in enumerate(((0.3, 0.57, 0.74, 0.024), (0.33, 0.62, 0.68, 0.019), (0.07, 0.535, 0.87, 0.018))): veias.sphere((lado * x, y, z), (r_, r_, r_ * 0.8), 'LumeWhite', 'cabeca', None, 3, 6)
    e = 'E' if lado < 0 else 'D'
    raiz = vec(lado * 0.2, 0.43, 0.82)
    casca(pele, [raiz + vec(*q) * (lado, 1, 1) for q in ((-0.08, 0.07, -0.1), (0.1, 0.07, -0.1), (-0.08, -0.06, -0.1), (0.1, -0.06, -0.1), (0.12, 0.05, 0.1), (0.08, -0.06, 0.1), (0.0, 0.055, 0.14))], 'mandibula' + e, rocha, 81 + lado)
    prisma(cristais, [raiz + vec(lado * 0.05, 0.0, 0.05), raiz + vec(lado * 0.07, -0.03, 0.2), raiz + vec(lado * 0.0, -0.07, 0.35), raiz + vec(lado * -0.11, -0.11, 0.44)], [0.074, 0.07, 0.048, 0.004], rosa, 'mandibula' + e, 5, 83 + lado, 0.8)
    cristal(cristais, raiz + vec(lado * -0.02, -0.03, 0.08), raiz + vec(lado * -0.1, -0.12, 0.22), 0.034, rosa, 'mandibula' + e, 85 + lado, 5, 0.42)
    for k, (x, y, z, dx, dy, dz, l) in enumerate(((0.5, 0.66, 0.6, 0.7, 0.45, 0.5, 0.19), (0.43, 0.72, 0.7, 0.4, 0.7, 0.55, 0.14), (0.55, 0.67, 0.48, 0.9, 0.5, 0.1, 0.14))): cristal(cristais, (lado * x, y, z), vec(lado * x, y, z) + unit(vec(lado * dx, dy, dz)) * l, 0.04, rosa if k % 2 else violeta, 'cabeca', 90 + k + lado, 5, 0.6)
for bone, pontos in (('cabeca', ((-0.09, 0.955, 0.66), (-0.17, 0.875, 0.72), (-0.22, 0.88, 0.66), (-0.33, 0.8, 0.72))), ('cabeca', ((0.12, 0.96, 0.56), (0.22, 0.905, 0.58), (0.27, 0.9, 0.5), (0.4, 0.84, 0.5)))): rachadura(veias, m, pontos, 'GeodePink', bone)

for nome, dono, z0, z1, z2, z3 in pares:
    for s, e in lados:
        a, b, c = (f.bones[n + nome + e][0] for n in ('perna', 'canela', 'pata'))
        tip = vec(s * (1.04 + (0.06 if nome == 'M' else 0.0)), 0, z3)
        seed = 100 + ord(nome) + (3 if s > 0 else 0)
        prisma(pele, [a, mix(a, b, 0.3) + (0, 0.02, 0), mix(a, b, 0.75) + (0, 0.02, 0), b], [0.085, 0.105, 0.088, 0.06], rocha, 'perna' + nome + e, 6, seed)
        pedra(pele, b, (0.085, 0.082, 0.085), seed, 'canela' + nome + e, rocha, 12)
        prisma(pele, [b, mix(b, c, 0.35) + vec(s * 0.03, 0.0, 0), c], [0.062, 0.08, 0.056], rocha, 'canela' + nome + e, 6, seed + 1)
        prisma(pele, [c + unit(c - tip) * 0.05, c + unit(c - tip) * 0.01, c - unit(c - tip) * 0.05], [0.055, 0.074, 0.062], rocha, 'pata' + nome + e, 6, seed + 2)
        cristal(cristais, c, tip, 0.05, violeta, 'pata' + nome + e, seed, 5, 0.34, 0.9, 0.0)
        casca(pele, [mix(a, b, 0.42) + vec(s * x, y, z) for x, y, z in ((-0.06, 0.11, 0.05), (-0.06, 0.11, -0.05), (0.14, 0.13, 0.04), (0.14, 0.13, -0.04), (0.05, 0.19, 0.0), (0.04, 0.05, 0.08), (0.04, 0.05, -0.08))], 'perna' + nome + e, rocha, seed + 4)

for i, (nome, dono, spot, way) in enumerate(cacos):
    spot, way = vec(*spot), unit(vec(*way))
    frame = facing(way)
    longo = (0.5, 0.62, 0.62, 0.66, 0.66, 0.52, 0.52, 0.46)[i]
    pedra(pele, spot - way * 0.05, (0.13, 0.1, 0.13), 200 + i, dono, rocha, 12)
    cristal(cristais, spot - way * 0.04, spot + way * longo, 0.115 if i not in (0, 7) else 0.095, rosa, nome, 210 + i, 6, 0.66)
    for k in range(4):
        a = math.tau * (k + 0.3 * i) / 4
        out = frame @ vec(math.cos(a), math.sin(a), 0)
        cristal(cristais, spot + out * 0.075 - way * 0.05, spot + out * 0.17 + way * longo * (0.42 + 0.12 * ((k * 7 + i) % 3)), 0.056, rosa if (k + i) % 2 else violeta, nome, 230 + i * 5 + k, 5, 0.62)
    cristal(cristais, spot - way * 0.03, spot + way * 0.06, 0.085, violeta, dono, 260 + i, 6, 0.4)

random = sorte.Random(9)
for i in range(26):
    z = 0.42 - 0.82 * (i % 13) / 12
    lado = -1 if i < 13 else 1
    fundo = vec(lado * 0.15, 0.82, z)
    way = unit(vec(-lado * random.uniform(0.1, 0.5), 1.0, random.uniform(-0.35, 0.35)))
    cristal(cristais, fundo, fundo + way * random.uniform(0.09, 0.17), random.uniform(0.028, 0.042), rosa if i % 3 else violeta, 'torax' if z > 0.18 else 'corpo' if z > -0.18 else 'abdo1', 300 + i, 5, 0.55)
nucleo_rosa = ('GeodePink', 'GeodePink', 'GeodePurple')
cristal(nucleo, (0, 0.72, 0.0), (0, 1.0, 0.03), 0.12, nucleo_rosa, 'nucleo', 401, 6, 0.6)
for i in range(6):
    a = math.tau * i / 6
    cristal(nucleo, (math.sin(a) * 0.05, 0.74, math.cos(a) * 0.1), (math.sin(a) * 0.12, 0.9, math.cos(a) * 0.27), 0.062, nucleo_rosa, 'nucleo', 402 + i, 5, 0.6)

f.part('BrilhoNucleo', nucleo)
f.part('BrilhoVeias', veias)
f.part('Cristal', cristais)
f.part('Corpo', pele)
guarda(f)
print('triangulos', len(pele.faces), len(cristais.faces), len(veias.faces), len(nucleo.faces))
if __name__ == '__main__':
    turnaround(f, angles=(32, 90, 205, 0), size=620)
    retrato(f, angles=(28,), size=620)
    retrato(f, angles=(14,), size=620, look=(0, 0.62, 0.6), reach=0.62, name='rosto', high=0.1)
