from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_carro import carroDeLinha, fusquinha
from OFICINA_acervo_cidade_porto import postePraca, bancoPraca
from OFICINA_acervo_ilha_luzia import posteLampiao

branco, sombraNeve, ferro = 'Snow', 'SnowShadow', 'MetalDark'


def saia(p, y, r, h, n, cor, rng, em='k', dentro_=0.12, dente=0.76, cai=0.22, vira=0.0, grosso=0.05, neve=False):
    m = n * 2
    pontas = [rng.uniform(0.92, 1.06) for _ in range(m)]

    def anel(f, yy, rec, fura=0.0):
        raios = [r * f * pontas[q] * (1 if q % 2 == 0 else 1 - (1 - dente) * rec) for q in range(m)]
        return [(math.cos(math.tau * q / m + vira) * raios[q], yy - fura * (1 if q % 2 == 0 else 0.35), math.sin(math.tau * q / m + vira) * raios[q]) for q in range(m)]
    borda, meio, topo = anel(1.0, y, 1, h * cai), anel(0.62, y + h * 0.4, 0.55, h * cai * 0.2), anel(dentro_, y + h, 0)
    p.aneis([anel(0.5, y + h * 0.16, 0.5), anel(1.0, y - grosso, 1, h * cai), borda, meio, topo], cor, liso=False, em=em)
    if not neve: return
    entre = lambda a, c, t, sobe_: [(u[0] + (v[0] - u[0]) * t, u[1] + (v[1] - u[1]) * t + sobe_, u[2] + (v[2] - u[2]) * t) for u, v in zip(a, c)]
    p.aneis([entre(borda, meio, 0.18, -0.02), [(x, yy + (0.085 if q % 2 == 0 else 0.035), z) for q, (x, yy, z) in enumerate(entre(borda, meio, 0.28, 0.0))], entre(borda, meio, 0.95, 0.1), entre(meio, topo, 0.7, 0.0)], branco, tampas=(False, False), liso=True, em=em)


def pinheiroNevado(p, h, r, andares, rng, neve=1.0, tons=('PineDark', 'PineMid', 'PineDark'), n=9):
    tubo(p, [(0, -0.25, 0), (0, h * 0.5, 0), (0, h * 0.93, 0)], [0.05 * h ** 0.7 + 0.05, 0.06, 0.02], 'BarkDark', 8)
    y, passo = h * 0.13, h * 0.87 / (andares + 0.35)
    for q in range(andares):
        t = q / andares
        saia(p, y, r * (1 - t) ** 0.85 + 0.12, passo * 1.7, n, tons[q % len(tons)], rng, vira=rng.random() * 6, neve=neve > rng.random() * 0.25)
        y += passo
    tor(p, [(0.12, 0), (0.05, h * 0.06), (0.0, h * 0.1)], branco, 8, (0, y - passo * 0.15, 0))


@cid('pf_pinheiro', 4.60, 4.60, 7.60, 'pinheiro nevado', fora=True, solido=[(-0.3, 0, -0.3, 0.3, 4.0, 0.3)], pegada=(-0.5, 0, -0.5, 0.5, 1, 0.5), variantes=4, familia='rua', centra='', fundo=True)
def pinheiro(p, rng, i):
    h, r, n = ((7.4, 2.2, 6), (5.4, 1.75, 5), (6.6, 1.8, 6), (3.6, 1.3, 4))[i]
    pinheiroNevado(p, h, r, n, rng, n=7)


def lampadinhas(p, h, r, voltas, cores, passo=0.42):
    y0, y1, t, pontos = h * 0.14, h * 0.93, 0.0, []
    while t < 1:
        raio = (r * (1 - t) ** 0.85 + 0.1) * 0.99
        a = math.tau * voltas * t
        pontos.append((math.cos(a) * raio, y0 + (y1 - y0) * t, math.sin(a) * raio))
        t += passo / (math.tau * voltas * max(raio, 0.3))
    for q in range(0, len(pontos)):
        x, y, z = pontos[q]
        p.bola((x, y, z), 0.07, cores[q % len(cores)], 0, em='g')
    tubo(p, pontos, 0.012, 'Black', 4, em='d')


@cid('pf_arvore', 6.60, 6.60, 11.60, 'árvore de inverno da praça, iluminada, com estrela e presentes', fora=True, solido=[(-1.0, 0, -1.0, 1.0, 1.0, 1.0), (-0.4, 1.0, -0.4, 0.4, 8.0, 0.4)], pegada=(-1.7, 0, -1.7, 1.7, 1, 1.7), luz=(0, 5.0, 0), brilho=('TorchGlow', 19.0, 3.4), familia='rua', centra='', fundo=True)
def arvoreInverno(p, rng, i):
    tor(p, [(1.25, 0), (1.3, 0.05), (1.3, 0.6), (1.36, 0.64), (1.36, 0.74), (1.16, 0.76), (1.14, 0.62)], 'CastleStone', 20)
    bolha(p, (0, 0.6, 0), (1.14, 0.2, 1.14), branco, 18, 4, de=0)
    with p.frame(0, 0.5, 0): pinheiroNevado(p, 10.2, 3.0, 9, rng, 0.8, n=11)
    with p.frame(0, 0.5, 0): lampadinhas(p, 10.2, 3.02, 8.5, ('TorchGlow', 'Flash', 'LightBladeRed', 'TorchGlow', 'LumeCyan'))
    for q in range(26):
        t = rng.random() ** 1.4 * 0.86
        a, raio = rng.random() * math.tau, (3.0 * (1 - t) ** 0.85 + 0.1) * 0.78
        bolha(p, (math.cos(a) * raio, 0.5 + 10.2 * (0.12 + 0.8 * t), math.sin(a) * raio), 0.15, ('AgedGold', 'HullRed', 'BossReserved02')[q % 3], 8, 6)
    pontas = [(math.cos(math.tau * q / 10 + math.pi / 2) * (0.46 if q % 2 == 0 else 0.19), 10.95 + math.sin(math.tau * q / 10 + math.pi / 2) * (0.46 if q % 2 == 0 else 0.19)) for q in range(10)]
    for a, c in zip(pontas, pontas[1:] + pontas[:1]):
        p.g.tri((a[0], a[1], 0), (c[0], c[1], 0), (0, 10.95, 0.13), 'TorchGlow') if hasattr(p.g, 'tri') else p.g.face([(a[0], a[1], 0), (c[0], c[1], 0), (0, 10.95, 0.13)], 'TorchGlow')
        p.g.face([(c[0], c[1], 0), (a[0], a[1], 0), (0, 10.95, -0.13)], 'TorchGlow')
    for q, (cor, fita_) in enumerate((('HullRed', 'AgedGold'), ('TrinitMid', 'EyeWhite'), ('BossReserved02', 'AgedGold'), ('EyeWhite', 'HullRed'), ('AgedGold', 'HullRed'))):
        a, s = math.tau * q / 5 + 0.3, 0.28 + 0.05 * (q % 3)
        with p.frame(math.cos(a) * 1.7, 0, math.sin(a) * 1.7, rng.uniform(0, 90)):
            cx(p, -s, 0, -s, s, s * 1.5, s, cor, 0.015)
            cx(p, -0.045, 0, -s - 0.006, 0.045, s * 1.5 + 0.006, s + 0.006, fita_, 0)
            cx(p, -s - 0.006, 0, -0.045, s + 0.006, s * 1.5 + 0.006, 0.045, fita_, 0)
            for l in (-1, 1): bolha(p, (l * 0.09, s * 1.5 + 0.06, 0), (0.09, 0.06, 0.05), fita_, 8, 5)


@cid('pf_boneco_neve', 1.25, 0.95, 1.95, 'boneco de neve com cartola de balde e cachecol', fora=True, variantes=3, familia='rua', centra='', fundo=True)
def bonecoNeve(p, rng, i):
    for y, r in ((0.36, 0.46), (0.98, 0.33), (1.43, 0.23)): bolha(p, (0, y, 0), (r, r * 0.93, r), branco, 16, 10)
    tor(p, [(0.03, 0), (0.018, 0.13), (0.002, 0.25)], 'JumpOrange', 8, (0, 1.43, 0.2), 'z')
    for s in (-1, 1): bolha(p, (s * 0.075, 1.5, 0.205), 0.026, 'EyeBlack', 8, 5)
    for q in range(5): bolha(p, ((q - 2) * 0.042, 1.345 + abs(q - 2) * 0.014, 0.208 - abs(q - 2) * 0.006), 0.013, 'EyeBlack', 6, 4)
    for y, z in ((0.86, 0.322), (1.0, 0.33), (1.13, 0.292)): bolha(p, (0, y, z), 0.026, 'EyeBlack', 8, 5)
    cor = ('HullRed', 'BossReserved02', 'TrinitMid')[i]
    aro(p, (0, 1.24, 0), 0.21, 0.06, cor, n=18, m=7, achata=0.8)
    macio(p, 0.08, 0.86, 0.2, 0.2, 1.26, 0.29, cor, 0.02)
    for s in (-1, 1):
        tubo(p, [(s * 0.28, 1.02, 0), (s * 0.45, 1.14, 0.03), (s * 0.6, 1.3, 0.05)], [0.02, 0.016, 0.01], 'BarkDark', 6)
        tubo(p, [(s * 0.5, 1.19, 0.035), (s * 0.6, 1.17, 0.1)], [0.011, 0.006], 'BarkDark', 5)
    if i == 0:
        tor(p, [(0.2, 1.6), (0.17, 1.62), (0.13, 1.9), (0.115, 1.9)], 'SteelGrayLight', 14)
        aro(p, (0, 1.63, 0), 0.19, 0.012, 'SteelGrayDark', n=14, m=5)
    elif i == 1:
        tor(p, [(0.29, 1.585), (0.29, 1.605), (0.175, 1.61), (0.165, 1.86), (0.0, 1.87)], 'EyeBlack', 16)
        tor(p, [(0.178, 1.62), (0.176, 1.68)], 'HullRed', 16, tampas=(False, False))
    else:
        tor(p, [(0.235, 1.5), (0.245, 1.54), (0.24, 1.6), (0.2, 1.7), (0.1, 1.79), (0.0, 1.81)], 'HullRed', 16)
        bolha(p, (0, 1.85, 0), 0.07, 'EyeWhite', 10, 6)


@cid('pf_botas', 1.10, 0.42, 0.42, 'tapete de entrada com três pares de botas', variantes=2, frente=0.2, solido=None)
def botas(p, rng, i):
    cx(p, -0.55, 0, -0.21, 0.55, 0.018, 0.21, 'Rubber', 0.006)
    for q, (x, cor, h) in enumerate(((-0.36, 'ClothBrown', 0.34), (0.0, 'HullRed' if i else 'BossReserved02', 0.3), (0.34, 'EyeBlack', 0.38))):
        for s in (-1, 1):
            with p.frame(x + s * 0.075, 0.018, 0.0, rng.uniform(-9, 9)):
                p.aneis([[(math.cos(math.tau * k / 12) * w, y, z + math.sin(math.tau * k / 12) * d) for k in range(12)] for y, w, z, d in ((0.0, 0.05, 0.02, 0.135), (0.025, 0.054, 0.02, 0.14))], 'Rubber')
                p.aneis([[(math.cos(math.tau * k / 12) * w, y, z + math.sin(math.tau * k / 12) * d) for k in range(12)] for y, w, z, d in ((0.024, 0.05, 0.02, 0.133), (0.075, 0.05, 0.02, 0.13), (0.115, 0.047, -0.02, 0.09), (0.16, 0.045, -0.045, 0.062), (h - 0.03, 0.052, -0.045, 0.066), (h, 0.055, -0.045, 0.07))], cor)
                aro(p, (0, h, -0.045), 0.056, 0.013, 'EyeWhite', n=12, m=5)


@cid('pf_casacos', 1.26, 0.34, 1.12, 'cabideiro com casacos grossos, gorro e cachecol; base a 0,95 m', onde='parede', solido=None, variantes=2)
def casacos(p, rng, i):
    cx(p, -0.62, 0.98, 0, 0.62, 1.1, 0.03, 'WoodDark', 0.008)
    for q in range(5):
        x = -0.48 + q * 0.24
        tubo(p, [(x, 1.05, 0.02), (x, 1.03, 0.08), (x, 1.07, 0.11)], 0.009, 'Brass', 6, 0.02)
    for q, (x, cor, gola) in enumerate(((-0.4, ('HullRed', 'TrinitMid')[i], 'Bone'), (0.1, ('BossReserved02', 'ClothBrown')[i], 'EyeWhite'))):
        secs = [(0.0, 0.21, 0.085), (0.02, 0.215, 0.09), (0.45, 0.19, 0.08), (0.78, 0.18, 0.075), (0.92, 0.12, 0.06), (0.99, 0.05, 0.04)]
        p.aneis([[(x + math.cos(math.tau * k / 16) * w * (1 + 0.05 * math.sin(k * 2.6 + q)), y, 0.115 + math.sin(math.tau * k / 16) * d * (1 + 0.1 * math.sin(k * 3.1))) for k in range(16)] for y, w, d in secs], cor, liso=True)
        aro(p, (x, 0.94, 0.12), 0.085, 0.036, gola, n=14, m=6, achata=0.9)
        for s in (-1, 1): tubo(p, [(x + s * 0.15, 0.84, 0.12), (x + s * 0.235, 0.6, 0.14), (x + s * 0.225, 0.3, 0.15)], [0.058, 0.055, 0.048], cor, 9, 0.05)
        for s in (-1, 1): aro(p, (x + s * 0.225, 0.31, 0.15), 0.044, 0.018, gola, n=10, m=5)
        for y in (0.2, 0.4, 0.6): bolha(p, (x + 0.012, y, 0.2), (0.016, 0.016, 0.009), 'WoodDark', 8, 4, em='d')
    bolha(p, (0.48, 1.0, 0.12), (0.115, 0.13, 0.1), 'JumpOrange', 14, 7, de=-20)
    aro(p, (0.48, 0.97, 0.12), 0.105, 0.03, 'EyeWhite', n=14, m=6)
    bolha(p, (0.48, 1.12, 0.12), 0.045, 'EyeWhite', 9, 6)
    macio(p, 0.32, 0.3, 0.05, 0.4, 1.06, 0.09, 'AgedGold', 0.015)


@cid('pf_treno', 0.95, 2.30, 0.95, 'trenó de carga com lenha amarrada', fora=True, variantes=2, familia='rua', centra='', fundo=True)
def treno(p, rng, i):
    for s in (-1, 1):
        tubo(p, spline([(s * 0.36, 0.035, -1.0), (s * 0.36, 0.035, 0.55), (s * 0.36, 0.1, 0.95), (s * 0.36, 0.4, 1.12), (s * 0.36, 0.52, 0.98)], 4), 0.03, 'WoodDark', 8)
        for z in (-0.8, -0.1, 0.55): ripa(p, (s * 0.36, 0.05, z), (s * 0.33, 0.34, z), 0.05, 0.05, 'WoodDark')
    for z in (-0.8, -0.1, 0.55): ripa(p, (-0.42, 0.34, z), (0.42, 0.34, z), 0.06, 0.05, 'WoodDark')
    for q in range(6): cx(p, -0.42 + q * 0.142, 0.365, -1.0, -0.295 + q * 0.142, 0.39, 0.72, 'PlankLight' if q % 2 else 'WoodLight', 0.005)
    ripa(p, (-0.36, 0.5, 0.98), (0.36, 0.5, 0.98), 0.045, 0.045, 'WoodDark')
    if i == 0:
        for fila, n in ((0, 4), (1, 3), (2, 2)):
            for q in range(n):
                x, y = (q - (n - 1) / 2) * 0.195, 0.49 + fila * 0.17
                tubo(p, [(x, y, -0.92 + rng.uniform(-0.05, 0.05)), (x, y, 0.62 + rng.uniform(-0.06, 0.05))], 0.098, 'BarkDark', 9, tampas=(True, True))
                for z in (-0.985, 0.685): tor(p, [(0.075, 0), (0.0, 0.004)] if z > 0 else [(0.075, 0), (0.0, -0.004)], 'LogEnd', 9, (x, y, z), 'z')
        for z in (-0.6, 0.3): tubo(p, [(-0.44, 0.38, z), (-0.42, 0.52, z), (-0.2, 0.95, z), (0.2, 0.95, z), (0.42, 0.52, z), (0.44, 0.38, z)], 0.013, 'Rope', 6, 0.05)
    else:
        for x, z, cor in ((-0.2, -0.55, 'Bone'), (0.2, -0.5, 'ClothKhaki'), (0.0, 0.2, 'Bone')): macio(p, x - 0.2, 0.39, z - 0.3, x + 0.2, 0.72, z + 0.3, cor, 0.12)
        for z in (-0.5, 0.2): tubo(p, [(-0.44, 0.38, z), (-0.4, 0.74, z), (0.4, 0.74, z), (0.44, 0.38, z)], 0.013, 'Rope', 6, 0.06)


@cid('pf_poste', 0.56, 0.47, 4.30, 'poste de praça com neve na lanterna', fora=True, centra='', solido=[(-0.12, 0, -0.12, 0.12, 4.0, 0.12)], luz=(0, 3.6, 0), brilho=('TorchGlow', 13.0, 2.6), familia='rua')
def posteNeve(p, rng, i):
    postePraca(p, rng, i)
    bolha(p, (0, 3.9, 0), (0.25, 0.24, 0.25), branco, 12, 6, de=-8)
    bolha(p, (0, 0.02, 0), (0.4, 0.13, 0.36), branco, 12, 4, de=-10)


@cid('pf_banco', 1.96, 0.80, 0.98, 'banco de praça com neve no encosto e metade do assento limpa', fora=True, centra='', variantes=2, frente=0.4, familia='rua', solido=[(-0.95, 0, -0.3, 0.95, 0.46, 0.3), (-0.95, 0.46, -0.34, 0.95, 0.86, -0.16)])
def bancoNeve(p, rng, i):
    bancoPraca(p, rng, i % 2)
    macio(p, -0.96, 0.85, -0.42, 0.96, 0.96, -0.27, branco, 0.05)
    a, c = ((-0.95, -0.1), (0.2, 0.95))[i]
    macio(p, a, 0.42, -0.17, c, 0.53, 0.29, branco, 0.09)


@cid('pf_carro_neve', 2.10, 4.80, 1.75, 'carro estacionado há dias, com neve em cima', variantes=4, familia='rua', fora=True, solido=[(-0.88, 0, -2.0, 0.88, 0.85, 2.0), (-0.72, 0.85, -1.25, 0.72, 1.42, 0.7)], fundo=True, centra='')
@esmalta
def carroNeve(p, rng, i):
    if i == 2: fusquinha(p, 'PlasterMint', 3)
    else: carroDeLinha(p, ('seda', 'perua', '', 'seda')[i], ('HullRed', 'PlasterOchre', '', 'PlasterSky')[i], None, 4 + i)
    alto = 1.36 if i != 2 else 1.38
    if i == 1: macio(p, -0.62, alto - 0.02, -1.95, 0.62, alto + 0.17, 0.42, branco, 0.22, 0.1)
    elif i == 2: bolha(p, (0, alto - 0.1, -0.1), (0.6, 0.24, 0.85), branco, 16, 5, de=0)
    else: macio(p, -0.62, alto - 0.02, -0.98, 0.62, alto + 0.17, 0.42, branco, 0.24, 0.1)
    if i != 2:
        macio(p, -0.72, 0.86, 1.18, 0.72, 1.02, 2.06, branco, 0.22, 0.08)
        if i != 1: macio(p, -0.72, 0.88, -2.1, 0.72, 1.06, -1.55, branco, 0.2, 0.08)
    for s in (-1, 1):
        for z in (-1.35, 1.3): bolha(p, (s * 0.72, -0.02, z), (0.42, 0.26, 0.8), branco, 14, 5, de=-10)


def janelaBonde(p, s, z0, z1, y0, y1, X):
    cx(p, s * (X - 0.035), y0, z0 + 0.05, s * (X - 0.02), y1, z1 - 0.05, 'Glass', 0, 'v')
    ym = y0 + (y1 - y0) * 0.68
    cx(p, s * (X - 0.05), ym - 0.02, z0 + 0.03, s * (X - 0.005), ym + 0.02, z1 - 0.03, 'WoodDark', 0.004)


bondeSolido = [(-1.12, 0, -4.1, 1.12, 0.62, 4.1), (-1.12, 0.62, -4.1, -1.02, 2.9, 4.1), (1.02, 0.62, -2.05, 1.12, 2.9, 2.05), (1.02, 0.62, -4.1, 1.12, 2.9, -3.55), (1.02, 0.62, 3.55, 1.12, 2.9, 4.1), (-1.12, 0.62, -4.1, 1.12, 2.9, -4.0), (-1.12, 0.62, 4.0, 1.12, 2.9, 4.1), (-1.15, 2.9, -4.2, 1.15, 3.1, 4.2), (-1.02, 0.62, -3.0, -0.56, 1.06, 3.0), (0.56, 0.62, -1.95, 1.02, 1.06, 1.95), (1.12, 0, -3.5, 1.5, 0.33, -2.1), (1.12, 0, 2.1, 1.5, 0.33, 3.5)]


@cid('pf_bonde', 3.10, 9.30, 3.75, 'bonde elétrico parado na neve, aberto, em que se entra pelas portas do lado +x', fora=True, centra='', solido=bondeSolido, pegada=(-1.2, 0, -4.4, 1.55, 3, 4.4), luz=(0, 2.7, 0), brilho=('TorchGlow', 9.0, 2.0), familia='rua', fundo=True)
def bonde(p, rng, i):
    X, Z, piso, verm, creme = 1.12, 4.1, 0.62, 'HullRed', 'Bone'
    cx(p, -0.95, 0.38, -Z + 0.1, 0.95, 0.56, Z - 0.1, 'SteelGrayDark', 0.02)
    cx(p, -X, 0.52, -Z, X, piso, Z, 'WoodDark', 0.01)
    for z in (-2.35, 2.35):
        for s in (-1, 1):
            cx(p, s * 0.72, 0.2, z - 0.95, s * 0.82, 0.42, z + 0.95, 'SteelGrayDark', 0.02)
            for q in (-0.62, 0.62):
                tor(p, [(0.33, -0.07), (0.36, -0.06), (0.33, -0.03), (0.33, 0.05), (0.1, 0.05), (0.09, 0.1)], 'SteelGrayDark', 18, (s * 0.66, 0.33, z + q), 'x')
                tor(p, [(0.27, 0.052), (0.27, 0.056), (0.12, 0.056)], 'Rust', 18, (s * 0.66, 0.33, z + q), 'x', tampas=(False, False))
            for q in (-0.2, 0.2): tubo(p, [(s * 0.86, 0.2, z + q), (s * 0.86, 0.42, z + q)], 0.05, 'Rust', 8)
    vaos = {-1: [], 1: [(-3.5, -2.1), (2.1, 3.5)]}
    for s in (-1, 1):
        livres = [(-Z, Z)] if s < 0 else [(-Z, -3.5), (-2.1, 2.1), (3.5, Z)]
        for a, c in livres:
            cx(p, s * (X - 0.09), piso, a, s * X, 1.5, c, verm, 0.008)
            cx(p, s * (X - 0.02), 0.6, a + 0.01, s * (X + 0.025), 0.7, c - 0.01, creme, 0.008)
            cx(p, s * (X - 0.03), 1.38, a + 0.01, s * (X + 0.02), 1.5, c - 0.01, creme, 0.008)
            n = max(1, round((c - a) / 1.02))
            for q in range(n + 1):
                z = a + (c - a) * q / n
                z = min(max(z, a + 0.045), c - 0.045)
                cx(p, s * (X - 0.08), 1.5, z - 0.045, s * X, 2.52, z + 0.045, creme, 0.006)
            for q in range(n):
                if c - a > 1: janelaBonde(p, s, a + (c - a) * q / n, a + (c - a) * (q + 1) / n, 1.5, 2.5, X)
        cx(p, s * (X - 0.09), 2.5, -Z, s * X, 2.9, Z, verm, 0.008)
        cx(p, s * (X - 0.02), 2.78, -Z + 0.02, s * (X + 0.03), 2.88, Z - 0.02, creme, 0.008)
    for f in (-1, 1):
        z = f * Z
        a, c = (z - 0.09, z) if f > 0 else (z, z + 0.09)
        cx(p, -X + 0.09, piso, a, X - 0.09, 1.55, c, verm, 0.006)
        cx(p, -X + 0.09, 2.5, a, X - 0.09, 2.9, c, verm, 0.006)
        for x in (-1.0, -0.36, 0.36, 1.0): cx(p, x - 0.045, 1.55, a, x + 0.045, 2.5, c, creme, 0.006)
        for x0, x1 in ((-0.96, -0.4), (-0.32, 0.32), (0.4, 0.96)): cx(p, x0, 1.55, z - f * 0.05, x1, 2.5, z - f * 0.035, 'Glass', 0, 'v')
        tor(p, [(0.17, 0), (0.18, 0.05), (0.15, 0.09)] if f > 0 else [(0.15, -0.09), (0.18, -0.05), (0.17, 0)], 'Brass', 16, (0, 1.12, z), 'z')
        tor(p, [(0.13, 0.092), (0.0, 0.1)] if f > 0 else [(0.0, -0.1), (0.13, -0.092)], 'Flash', 14, (0, 1.12, z), 'z', em='g')
        cx(p, -0.62, 2.56, z if f > 0 else z - 0.05, 0.62, 2.84, z + 0.05 if f > 0 else z, 'EyeBlack', 0.008)
        with p.frame(0, 2.7, z + f * 0.053, 0 if f > 0 else 180): letreiro(p, '7 PEDRA FRIA', (0, 0, 0), 0.15, 'Hay', largura=1.05)
        cx(p, -0.8, 0.36, z if f > 0 else z - 0.2, 0.8, 0.5, z + 0.2 if f > 0 else z, 'SteelGrayDark', 0.03)
        cx(p, -0.9, 0.12, z if f > 0 else z - 0.1, 0.9, 0.3, z + 0.1 if f > 0 else z, 'WoodDark', 0.02)
    def arco(o_, h, y):
        n = 10
        return [(-o_ + 2 * o_ * q / n, y + h * (1 - (2 * q / n - 1) ** 2)) for q in range(n + 1)]
    pol = arco(X + 0.12, 0.26, 2.92) + [(X + 0.12, 2.88), (-X - 0.12, 2.88)]
    corta(p, pol, 'z', -Z - 0.18, Z + 0.18, 'WoodDark', ch=0.0)
    pele(p, [[(x, y + 0.02 + 0.19 * min(1.0, 3.2 * min(q, 10 - q) / 10 + 0.12) * min(1.0, 0.25 + 3 * min(k, 14 - k) / 14) * (1 + 0.2 * math.sin(k * 1.7 + q)), -Z - 0.14 + (2 * Z + 0.28) * k / 14) for q, (x, y) in enumerate(arco(X + 0.1, 0.26, 2.92))] for k in range(15)], lambda a, j: branco, 0.03)
    for x in (-0.55, 0.55):
        tubo(p, [(x, 2.62, -Z + 0.04), (x, 2.62, Z - 0.04)], 0.016, 'Brass', 6)
        for q in range(7):
            z = -3.0 + q
            tubo(p, [(x, 2.62, z), (x, 2.89, z)], 0.01, 'Brass', 5)
            aro(p, (x, 2.47, z + 0.4), 0.075, 0.012, 'WoodLight', 'x', 12, 5)
            cx(p, x - 0.008, 2.54, z + 0.385, x + 0.008, 2.635, z + 0.415, 'ClothBrown', 0)
    for s, a, c in ((-1, -3.0, 3.0), (1, -1.95, 1.95)):
        cx(p, s * 0.6, piso, a + 0.05, s * 1.0, 0.96, c - 0.05, 'WoodDark', 0.01)
        for q in range(4): cx(p, s * (0.56 + q * 0.115), 0.96, a, s * (0.66 + q * 0.115), 1.05, c, 'PlankLight' if q % 2 else 'WoodLight', 0.012)
        for q in range(2): cx(p, s * 0.99, 1.14 + q * 0.16, a, s * 1.03, 1.26 + q * 0.16, c, 'WoodLight', 0.01)
    for z in (-3.62, 3.62, -2.0, 2.0): tubo(p, [(0.93, piso, z), (0.93, 2.89, z)], 0.02, 'Brass', 8)
    for f in (-1, 1):
        tor(p, [(0.15, piso), (0.15, 1.45), (0.17, 1.5), (0.17, 1.56), (0.0, 1.57)], 'TrinitDark', 14, (-0.55, 0, f * 3.72))
        ripa(p, (-0.55, 1.6, f * 3.72), (-0.37, 1.6, f * 3.6), 0.03, 0.025, 'Brass')
    for z in (-2.8, 2.8):
        cx(p, 1.1, 0.27, z - 0.66, 1.46, 0.33, z + 0.66, 'WoodDark', 0.012)
        for q in (-0.5, 0.5): ripa(p, (0.86, 0.48, z + q), (1.34, 0.28, z + q), 0.05, 0.03, 'SteelGrayDark')
    for z in (-1.8, 0, 1.8): bolha(p, (0, 2.86, z), (0.13, 0.12, 0.13), 'Flash', 10, 5, em='g', de=-90, ate=0)
    cx(p, -0.4, 3.12, -0.5, 0.4, 3.3, 0.5, 'SteelGrayDark', 0.03)
    tubo(p, [(0, 3.28, 0.2), (0, 3.62, -1.0), (0, 3.44, -3.7)], 0.025, 'SteelGrayDark', 7)
    tubo(p, [(0, 3.1, -3.7), (0, 3.5, -3.7)], 0.03, 'SteelGrayDark', 7)
    aro(p, (0, 3.5, -3.7), 0.08, 0.016, 'SteelGrayDark', 'z', 10, 5)
    for s in (-1, 1): bolha(p, (-0.95, -0.02, s * 1.0), (0.6, 0.46, 1.5), branco, 16, 6, de=-10)
    for f in (-1, 1):
        for x, rx, ry, rz in ((-0.45, 1.05, 0.52, 0.75), (0.6, 0.8, 0.36, 0.6)): bolha(p, (x, -0.02, f * 4.15), (rx, ry, rz), branco, 14, 6, de=-10)
    for s in (-1, 1):
        for q in range(16):
            z, h = -Z + 0.3 + q * 0.5 + rng.uniform(-0.1, 0.1), rng.uniform(0.1, 0.3)
            tubo(p, [(s * (X + 0.11), 2.9, z), (s * (X + 0.11), 2.9 - h, z)], [0.018, 0.003], 'Ice', 5, em='d')


@cid('pf_quiosque', 3.30, 2.70, 3.65, 'quiosque de chocolate quente e patins; atende em +z, porta atrás', fora=True, centra='', frente=0.9, luz=(0, 2.2, 1.0), brilho=('TorchGlow', 9.0, 2.2), familia='rua', fundo=True, variantes=2, solido=[(-1.5, 0, 0.75, 1.5, 1.05, 1.2), (-1.5, 0, -1.2, -1.4, 2.4, 1.2), (1.4, 0, -1.2, 1.5, 2.4, 1.2), (-1.5, 0, -1.2, 0.0, 2.4, -1.1), (-1.6, 2.4, -1.3, 1.6, 2.7, 1.3)])
def quiosque(p, rng, i):
    listra, texto_ = (('HullRed', 'Bone'), 'CHOCOLATE QUENTE') if i == 0 else (('BossReserved02', 'Bone'), 'ALUGUEL DE PATINS')
    cx(p, -1.5, 0.0, -1.2, 1.5, 0.07, 1.2, 'PlankDark', 0.01)
    for q in range(10):
        a = -1.5 + q * 0.3
        cx(p, a + 0.004, 0.07, 1.1, a + 0.296, 0.98, 1.2, listra[q % 2], 0.008)
    for s in (-1, 1):
        for q in range(8):
            a = -1.2 + q * 0.3
            cx(p, s * 1.4, 0.07, a + 0.004, s * 1.5, 2.4, a + 0.296, listra[q % 2], 0.008)
    for q in range(5): cx(p, -1.4 + q * 0.28 + 0.004, 0.07, -1.2, -1.4 + (q + 1) * 0.28 - 0.004, 2.4, -1.1, listra[q % 2], 0.008)
    cx(p, -1.62, 0.98, 0.72, 1.62, 1.05, 1.38, 'WoodLight', 0.012)
    cx(p, -1.42, 1.92, 1.06, 1.42, 2.4, 1.23, 'WoodDark', 0.01)
    with p.frame(0, 2.1, 1.233): letreiro(p, texto_, (0, 0, 0), 0.2, 'BlossomYellow', largura=2.6)
    topo = [(-1.75, -1.45), (1.75, -1.45), (1.75, 1.6), (-1.75, 1.6)]
    anel = lambda f, y: [(x * f, y, 0.07 + (z - 0.07) * f) for x, z in topo]
    p.aneis([anel(1.0, 2.38), anel(1.0, 2.46), anel(0.12, 3.3)], 'TrinitDark')
    miudo = lambda f, y, o_=0.0: [(x * f, y, 0.07 + (z - 0.07) * f) for (x0, z0), (x1, z1) in zip(topo, topo[1:] + topo[:1]) for t in (0, 0.25, 0.5, 0.75) for x, z in ((x0 + (x1 - x0) * t, z0 + (z1 - z0) * t),)]
    p.aneis([miudo(0.95, 2.52), miudo(1.0, 2.5), miudo(1.02, 2.56), miudo(0.97, 2.66), miudo(0.7, 2.92), miudo(0.3, 3.3), miudo(0.08, 3.42)], branco, liso=True)
    tubo(p, [(0.9, 2.7, -0.6), (0.9, 3.5, -0.6)], 0.09, 'SteelGrayDark', 10)
    tor(p, [(0.15, 3.5), (0.15, 3.53), (0.02, 3.62)], 'SteelGrayDark', 12, (0.9, 0, -0.6))
    if i == 0:
        tor(p, [(0.17, 1.05), (0.19, 1.08), (0.19, 1.42), (0.13, 1.5), (0.03, 1.55)], 'Brass', 16, (-0.85, 0, 0.92))
        tubo(p, [(-0.85, 1.14, 1.09), (-0.85, 1.14, 1.2), (-0.85, 1.09, 1.21)], 0.016, 'BrassDark', 6)
        for q in range(5):
            x, z = -0.35 + q * 0.16, 1.05 + 0.1 * (q % 2)
            tor(p, [(0.036, 1.05), (0.043, 1.15), (0.037, 1.15), (0.035, 1.13)], ('HullRed', 'EyeWhite')[q % 2], 10, (x, 0, z))
            tor(p, [(0.036, 1.135), (0.0, 1.14)], 'ClothBrown', 10, (x, 0, z))
    cx(p, -1.38, 1.5, -1.09, -0.05, 1.54, -0.85, 'WoodLight', 0.006)
    cx(p, -1.38, 0.9, -1.09, -0.05, 0.94, -0.85, 'WoodLight', 0.006)
    for y in (0.94, 1.54):
        for q in range(4):
            x = -1.2 + q * 0.32
            for s in (-1, 1):
                with p.frame(x + s * 0.06, y, -0.97):
                    cx(p, -0.006, 0.0, -0.13, 0.006, 0.05, 0.14, 'SteelGrayLight', 0.002)
                    macio(p, -0.04, 0.05, -0.1, 0.04, 0.12, 0.12, ('EyeWhite', 'ClothBrown')[q % 2], 0.03)
                    macio(p, -0.037, 0.1, -0.1, 0.037, 0.26, 0.0, ('EyeWhite', 'ClothBrown')[q % 2], 0.03)


carroSolido = [(-1.0, 0, -1.5, 1.0, 0.45, 1.5), (-1.0, 0.45, -1.5, -0.92, 1.35, 1.5), (0.92, 0.45, -1.5, 1.0, 1.35, 1.5), (-1.0, 0.45, -1.5, 1.0, 1.35, -1.42), (-1.05, 2.55, -1.55, 1.05, 2.7, 1.55)]


@cid('pf_funicular', 2.20, 3.40, 3.10, 'carrinho do funicular, com teto e bancos; entra por +z', fora=True, centra='', solido=carroSolido, luz=(0, 2.4, 0), brilho=('TorchGlow', 7.0, 1.6), familia='rua', fundo=True)
def funicular(p, rng, i):
    cx(p, -0.95, 0.12, -1.5, 0.95, 0.36, 1.5, 'SteelGrayDark', 0.02)
    cx(p, -1.0, 0.36, -1.5, 1.0, 0.45, 1.5, 'WoodDark', 0.01)
    for x in (-0.55, 0.55):
        for z in (-0.95, 0.95): tor(p, [(0.17, -0.05), (0.2, -0.04), (0.17, 0.05)], 'SteelGrayDark', 14, (x, 0.17, z), 'x')
    for s in (-1, 1):
        cx(p, s * 0.92, 0.45, -1.5, s * 1.0, 1.3, 1.5, 'TrinitMid', 0.008)
        cx(p, s * 0.9, 1.3, -1.5, s * 1.03, 1.37, 1.5, 'Brass', 0.01)
        cx(p, s * 0.5, 0.45, -1.4, s * 0.92, 0.88, 0.9, 'WoodLight', 0.012)
        for z in (-1.45, 0.0, 1.45): cx(p, s * 0.92, 1.37, z - 0.04, s * 1.0, 2.56, z + 0.04, 'Bone', 0.006)
    cx(p, -0.92, 0.45, -1.5, 0.92, 1.3, -1.42, 'TrinitMid', 0.008)
    cx(p, -0.92, 1.3, -1.52, 0.92, 1.37, -1.4, 'Brass', 0.01)
    corta(p, [(-1.1, 2.54), (-1.1, 2.6), (-0.6, 2.76), (0, 2.82), (0.6, 2.76), (1.1, 2.6), (1.1, 2.54)][::-1], 'z', -1.62, 1.62, 'WoodDark')
    pele(p, [[(x, 2.58 + 0.24 * (1 - (x / 1.1) ** 2) + 0.17 * min(1, 0.2 + 3 * (1 - abs(x) / 1.08)) * min(1, 0.2 + 3 * (1 - abs(z) / 1.6)), z) for x in (-1.07, -0.95, -0.7, -0.35, 0, 0.35, 0.7, 0.95, 1.07)] for z in (-1.6, -1.5, -1.2, -0.6, 0, 0.6, 1.2, 1.5, 1.6)], lambda a, j: branco, 0.03)
    bolha(p, (0, 2.53, 0), (0.12, 0.1, 0.12), 'Flash', 10, 5, em='g', de=-90, ate=0)


grupos = {'pf_rua': ['pf_pinheiro', 'pf_arvore', 'pf_boneco_neve', 'pf_treno', 'pf_poste', 'pf_banco'], 'pf_grande': ['pf_bonde', 'pf_quiosque', 'pf_funicular', 'pf_carro_neve'], 'pf_casa': ['pf_botas', 'pf_casacos']}

if __name__ == '__main__': trabalha(__file__, grupos)
