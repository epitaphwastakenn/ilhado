from ZM_deserto_pecas import *
from ZM_moveis import tom


@peca
def tela_aramada(p, rng, w=2.4, h=2.3, cor='SteelGrayDark', malha='SteelGrayLight'):
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.025) - 0.025, 0, -0.025, s * (w / 2 - 0.025) + 0.025, h, 0.025, cor)
    for y in (0.08, h * 0.5, h - 0.05): p.bloco(-w / 2 + 0.05, y - 0.022, -0.02, w / 2 - 0.05, y + 0.022, 0.02, cor)
    for y0, y1 in ((0.1, h * 0.5 - 0.022), (h * 0.5 + 0.022, h - 0.07)):
        passo, alto = 0.42, y1 - y0
        n = int((w + alto) / passo)
        for s in (-1, 1):
            for i in range(1, n):
                u = -w / 2 + 0.05 + i * passo
                a, b = [u, y0], [u - alto, y1]
                if a[0] > w / 2 - 0.05: a = [w / 2 - 0.05, y0 + u - (w / 2 - 0.05)]
                if b[0] < -w / 2 + 0.05: b = [-w / 2 + 0.05, y1 - (-w / 2 + 0.05 - b[0])]
                if a[1] >= b[1] - 0.05: continue
                p.barra((s * a[0], a[1], s * 0.007), (s * b[0], b[1], s * 0.007), 0.011, 0.011, malha)
    p.solido(-w / 2, 0, -0.03, w / 2, h, 0.03)


@peca
def biombo(p, rng, cor='PlasterMint', n=3, w=0.62, h=1.75):
    x, z, giro_ = -n * w * 0.44, 0.0, 26
    for i in range(n):
        a = math.radians(giro_)
        nx, nz = x + math.cos(a) * w, z - math.sin(a) * w
        with p.frame((x + nx) / 2, 0, (z + nz) / 2, giro_):
            p.bloco(-w / 2 + 0.03, 0.28, -0.008, w / 2 - 0.03, h - 0.04, 0.008, cor)
            for s in (-1, 1): p.bloco(s * (w / 2 - 0.018) - 0.013, 0.0, -0.013, s * (w / 2 - 0.018) + 0.013, h, 0.013, 'MetalLight')
            for y in (0.26, h - 0.02): p.bloco(-w / 2 + 0.03, y - 0.012, -0.012, w / 2 - 0.03, y + 0.012, 0.012, 'MetalLight')
            p.solido(-w / 2, 0, -0.03, w / 2, h, 0.03)
        x, z, giro_ = nx, nz, -giro_


@peca
def quadro_eletrico(p, rng, n=3, h=2.0, cor='SteelGrayLight', aberto=None):
    w, d = 0.8, 0.5
    p.bloco(-n * w / 2, 0, -d / 2, n * w / 2, 0.1, d / 2 - 0.03, 'MetalDark')
    p.bloco(-n * w / 2, 0.1, -d / 2, n * w / 2, h, d / 2 - 0.03, 'SteelGrayDark')
    for i in range(n):
        x = (i - (n - 1) / 2) * w
        if i == aberto:
            p.bloco(x - w / 2 + 0.05, 0.16, d / 2 - 0.032, x + w / 2 - 0.05, h - 0.06, d / 2 - 0.022, 'Black')
            for k in range(4): p.bloco(x - 0.24, 0.4 + k * 0.38, d / 2 - 0.024, x + 0.24, 0.58 + k * 0.38, d / 2 + 0.03, ('Brass', 'KhakiLight', 'MetalLight', 'Brass')[k])
            for k in range(3): p.cano([(x - 0.18 + 0.16 * k, 1.5, d / 2 + 0.02), (x - 0.1 + 0.12 * k, 1.0, d / 2 + 0.14), (x - 0.2 + 0.2 * k, 0.5, d / 2 + 0.06), (x - 0.1 + 0.1 * k, 0.03, d / 2 + 0.3)], 0.016, ('HullRed', 'ClothBlue', 'ClothYellow')[k], 5)
            with p.frame(x + w / 2 - 0.02, 0, d / 2 - 0.0, 105): p.bloco(-w + 0.06, 0.14, 0, 0, h - 0.05, 0.03, cor)
            continue
        p.bloco(x - w / 2 + 0.02, 0.14, d / 2 - 0.032, x + w / 2 - 0.02, h - 0.04, d / 2, cor, 0.01)
        p.bloco(x + w / 2 - 0.12, 0.95, d / 2 - 0.002, x + w / 2 - 0.08, 1.15, d / 2 + 0.03, 'MetalDark')
        p.face([(x - 0.13, 1.42, d / 2 + 0.0065), (x + 0.13, 1.42, d / 2 + 0.0065), (x, 1.65, d / 2 + 0.0065)], 'Hazard')
        for k in range(4): p.bloco(x - 0.24, 0.3 + k * 0.06, d / 2 - 0.002, x + 0.24, 0.325 + k * 0.06, d / 2 + 0.012, 'MetalDark')
    p.solido(-n * w / 2, 0, -d / 2, n * w / 2, h, d / 2)


@peca
def pilha_lona(p, rng, w=2.0, d=1.4, h=1.3, cor='Tarp', corda='Rope'):
    def volta(q, y, treme): return [(sx * w / 2 * q * (1 + rng.uniform(-treme, treme)), y + rng.uniform(-treme, treme) * (0.4 if y else 0), sz * d / 2 * q * (1 + rng.uniform(-treme, treme))) for sx, sz in ((-1, -1), (-0.35, -1.03), (0.4, -1), (1, -1), (1.03, 0), (1, 1), (0.35, 1.03), (-0.4, 1), (-1, 1), (-1.03, 0))]
    p.aneis([volta(1.16, 0.0, 0.05), volta(1.05, 0.22, 0.03), volta(1.0, h * 0.62, 0.03), volta(0.93, h * 0.93, 0.03), volta(0.55, h, 0.05)], cor, (False, True))
    for x in (-w * 0.26, w * 0.28): p.cano([(x, 0.022, d * 0.62), (x, h * 0.62, d * 0.53), (x, h * 0.97, d * 0.44), (x, h + 0.035, 0), (x, h * 0.97, -d * 0.44), (x, h * 0.62, -d * 0.53), (x, 0.022, -d * 0.62)], 0.018, corda, 4)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def mala_leve(p, rng, cor='ClothRed'):
    p.bloco(-0.33, 0.02, -0.11, 0.33, 0.48, 0.11, cor, 0.035)
    for x in (-0.19, 0.19): p.bloco(x - 0.022, 0.016, -0.116, x + 0.022, 0.486, 0.116, 'Leather')
    p.cano([(-0.09, 0.475, 0), (-0.08, 0.545, 0), (0.08, 0.545, 0), (0.09, 0.475, 0)], 0.014, 'CharLeatherDark', 4)
    p.bloco(-0.06, 0.36, 0.108, 0.06, 0.42, 0.122, 'Brass')


@peca
def riscos(p, rng, colunas=9, linhas=5, cor='CharLeatherDark'):
    for i in range(colunas):
        for j in range(linhas):
            if j == linhas - 1 and i > colunas * 0.6: continue
            x, y = (i - (colunas - 1) / 2) * 0.25 + rng.uniform(-0.02, 0.02), ((linhas - 1) / 2 - j) * 0.25 + rng.uniform(-0.02, 0.02)
            for k in range(4):
                a, t = -x + (k - 1.5) * -0.037, rng.uniform(-0.012, 0.012)
                p.face([(a - 0.0055, y - 0.075, 0.0066), (a + 0.0055, y - 0.075, 0.0066), (a + 0.0055 + t, y + 0.075, 0.0066), (a - 0.0055 + t, y + 0.075, 0.0066)], cor)
            p.face([(-x - 0.085, y + 0.045, 0.0131), (-x - 0.085, y + 0.034, 0.0131), (-x + 0.085, y - 0.055, 0.0131), (-x + 0.085, y - 0.044, 0.0131)], cor)


@peca
def pegadas(p, rng, passos=9, cor='CharLens', some=True, curva=0.0):
    x, z, a = 0.0, 0.0, 0.0
    for i in range(passos):
        s = 1 if i % 2 else -1
        q = 1.0 - (0.45 * i / passos if some else 0)
        with p.frame(x + math.cos(a) * 0.09 * s, 0.0085, z - math.sin(a) * 0.09 * s, math.degrees(a) + s * 5):
            p.face([(u * 0.045 * q, 0, v * q) for u, v in ((-0.8, -0.01), (-1, 0.07), (-0.7, 0.15), (0.0, 0.175), (0.75, 0.145), (1, 0.07), (0.7, -0.01))], cor)
            p.face([(u * 0.036 * q, 0, v * q) for u, v in ((-0.9, -0.11), (-0.95, -0.045), (0.95, -0.045), (0.9, -0.11), (0, -0.135))], cor)
        x, z, a = x + math.sin(a) * 0.62, z + math.cos(a) * 0.62, a + curva


@peca
def rastro(p, rng, pontos=((0, 0), (0, 2)), w=0.5, cor='BossReserved06', brilho='LichPurple'):
    nos = [Vector((x, 0, z)) for x, z in pontos]
    pts = []
    for i in range(len(nos) - 1):
        a, b, c, d = nos[max(0, i - 1)], nos[i], nos[i + 1], nos[min(len(nos) - 1, i + 2)]
        n = max(3, round((c - b).length / 0.4))
        for q in range(n):
            t = q / n
            pts.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    pts.append(nos[-1])
    fase = rng.uniform(0, 6)
    for escala, alto, c in ((1.0, 0.0085, cor), (0.5, 0.0155, brilho)):
        a, b = [], []
        for i, q in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(0, i - 1)]).normalized()
            lado = Vector((d.z, 0, -d.x))
            ponta = min(1.0, 0.1 + min(i, len(pts) - 1 - i) * 0.24)
            larg = w * escala * ponta * (0.42 + 0.09 * math.sin(i * 0.9 + fase) + 0.07 * math.sin(i * 2.3 + fase * 2) + (0.07 if i % 2 else 0))
            a.append(q + lado * larg + Vector((0, alto, 0)))
            b.append(q - lado * larg + Vector((0, alto, 0)))
        for i in range(len(pts) - 1): p.face([a[i], b[i], b[i + 1], a[i + 1]], c)


@peca
def tapete_vivo(p, rng, r=1.6, superficie='chao', cor='LichPurple', escura='BossReserved06', brilho='LichGlow', veias=6, bolhas=6):
    n = 16
    forma = [r * (0.62 + 0.38 * abs(math.sin(i * 1.93 + r)) * (1 if i % 2 else 0.72)) for i in range(n)]
    giro_ = {'chao': 0, 'parede': 90, 'teto': 180}[superficie]
    with p.frame(0, 0, 0, 0, giro_):
        anel_ = lambda q, y: [(math.cos(math.tau * i / n) * forma[i] * q, y, math.sin(math.tau * i / n) * forma[i] * q) for i in range(n)]
        p.aneis([anel_(1.0, -0.02), anel_(0.93, 0.018), anel_(0.6, 0.045), anel_(0.22, 0.1)], lambda i, s: escura if i == 0 or (s + i) % 3 == 0 else cor, (False, True), True)
        for i in range(veias):
            a = math.tau * i / veias + rng.uniform(-0.2, 0.2)
            d = r * rng.uniform(1.0, 1.45)
            c, s = math.cos(a), math.sin(a)
            p.cano([(c * r * 0.12, 0.08, s * r * 0.12), (c * d * 0.45 - s * 0.1, 0.06, s * d * 0.45 + c * 0.1), (c * d * 0.75 + s * 0.12, 0.03, s * d * 0.75 - c * 0.12), (c * d, -0.004, s * d)], [0.07, 0.055, 0.035, 0.012], escura, 5)
        for i in range(bolhas):
            a, d = rng.random() * math.tau, r * rng.uniform(0.12, 0.62)
            k = rng.uniform(0.05, 0.11)
            p.bola((math.cos(a) * d, 0.05, math.sin(a) * d), (k, k * 0.8, k), brilho, 0, 'g')


@peca
def barricada(p, rng, w=2.4, cor='SteelGrayLight', tampo='WoodLight'):
    for i, (x, giro_) in enumerate(((-w * 0.24, 6), (w * 0.27, -9))):
        with p.frame(x, 0, 0.02 * i, giro_, 8):
            p.bloco(-0.68, 0.02, 0.0, 0.68, 0.76, 0.035, tampo, 0.008)
            for s in (-1, 1): p.bloco(s * 0.62 - 0.02, 0.05, -0.66, s * 0.62 + 0.02, 0.73, 0.0, cor)
            p.bloco(-0.6, 0.5, -0.6, -0.2, 0.72, -0.02, tom(cor))
    with p.frame(0.05, 0.74, -0.16, 12, 0, 4): p.bloco(-0.7, 0, -0.3, 0.7, 0.04, 0.3, tampo, 0.008)
    for i, (x, r) in enumerate(((-w * 0.3, 14), (w * 0.12, -20))):
        with p.frame(x, 0.42, 0.13 + 0.05 * i, 0, -6, r): p.bloco(-0.75, -0.07, 0, 0.75, 0.07, 0.03, 'PlankDark' if i else 'PlankLight')
    p.solido(-w / 2 - 0.05, 0, -0.55, w / 2 + 0.05, 0.85, 0.22)


@peca
def marcador_tempo(p, rng, texto='00:11', cor='Red', h=0.34):
    w = h * 3.4
    p.bloco(-w / 2, -h * 0.85, 0, w / 2, h * 0.85, 0.09, 'MetalDark', 0.015)
    p.bloco(-w / 2 + 0.06, -h * 0.85 + 0.06, 0.08, w / 2 - 0.06, h * 0.85 - 0.06, 0.0965, 'Black')
    p.texto(texto, (0, 0, 0.104), h, cor, 'g')


@peca
def placa_ar(p, rng, seta=None, h=0.15):
    p.luz = lambda *a, **op: None
    ZM_molde.catalogo['placa'].desenha(p, rng, texto='AR LIMPO', cor='ClothBlue', h=h, seta=seta, simbolo='mascara', luminosa=True)


@peca
def lampiao(p, rng, aceso=True):
    p.torno([(0.09, 0), (0.09, 0.05), (0.05, 0.07)], 'HullRed', 10)
    p.torno([(0.045, 0.07), (0.062, 0.13), (0.045, 0.21)], 'Flash' if aceso else 'EyeWhite', 8, em='g' if aceso else 'k')
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        p.cano([(math.cos(a) * 0.075, 0.05, math.sin(a) * 0.075), (math.cos(a) * 0.075, 0.23, math.sin(a) * 0.075)], 0.006, 'MetalDark', 4)
    p.torno([(0.085, 0.225), (0.05, 0.27), (0.015, 0.29)], 'HullRed', 10)
    p.cano([(-0.07, 0.24, 0), (-0.05, 0.36, 0), (0.05, 0.36, 0), (0.07, 0.24, 0)], 0.006, 'MetalDark', 4)
    if aceso: p.luz(0, 0.35, 0, 'Fire', 6, 2.2, 0.35, 3)


@peca
def arranhoes(p, rng, n=4, cor='SteelGrayDark'):
    for i in range(n):
        x, y, a = (i - (n - 1) / 2) * 0.5 + rng.uniform(-0.1, 0.1), rng.uniform(-0.35, 0.35), rng.uniform(-0.35, 0.35)
        for k in range(4):
            pts = [(x + (k - 1.5) * 0.075 + a * t + 0.06 * math.sin(t * 2.2), y + 0.36 - 0.72 * t * (1 - 0.09 * abs(k - 1.5))) for t in (0, 0.33, 0.66, 1)]
            for j, ((x0, y0), (x1, y1)) in enumerate(zip(pts, pts[1:])):
                g0, g1 = (0.002, 0.014, 0.012)[j], (0.014, 0.012, 0.002)[j]
                p.face([(x0 - g0, y0, 0.0066), (x1 - g1, y1, 0.0066), (x1 + g1, y1, 0.0066), (x0 + g0, y0, 0.0066)], cor)


@peca
def sombra_parede(p, rng, h=2.6, cor='Soot'):
    lado = [(0.10, 0.0), (0.12, 0.5), (0.09, 0.95), (0.19, 1.25), (0.24, 1.7), (0.13, 1.95), (0.07, 2.08)]
    for a, b in zip(lado, lado[1:]):
        p.face([(-a[0], a[1] / 2.6 * h, 0.0066), (a[0], a[1] / 2.6 * h, 0.0066), (b[0], b[1] / 2.6 * h, 0.0066), (-b[0], b[1] / 2.6 * h, 0.0066)], cor)
    for s in (-1, 1):
        braco = [(0.2, 1.66, 0.05), (0.46, 1.3, 0.04), (0.5, 0.75, 0.03), (0.62, 0.42, 0.006)]
        for (x0, y0, g0), (x1, y1, g1) in zip(braco, braco[1:]):
            pts = [(s * (x0 - g0), y0 / 2.6 * h, 0.0126), (s * (x0 + g0), y0 / 2.6 * h, 0.0126), (s * (x1 + g1), y1 / 2.6 * h, 0.0126), (s * (x1 - g1), y1 / 2.6 * h, 0.0126)]
            p.face(pts[::-1] if s > 0 else pts, cor)
    p.anel((0, 2.36 / 2.6 * h, 0.0066), 0.17, 0.27, cor, 16)


@peca
def circulo_molhado(p, rng, r=0.5):
    p.disco_chao((0, 0.0075, 0), r, 'SteelGrayDark', 28)
    p.disco_chao((-r * 0.25, 0.0145, r * 0.3), r * 0.28, 'PlasterSky', 12)


@peca
def balde(p, rng, cor='MetalLight'):
    p.torno([(0.11, 0.0), (0.15, 0.3), (0.16, 0.3), (0.16, 0.315), (0.14, 0.315), (0.105, 0.02)], cor, 12)
    p.cano([(-0.15, 0.29, 0), (-0.1, 0.42, 0.03), (0.1, 0.42, 0.03), (0.15, 0.29, 0)], 0.006, 'MetalDark', 4)


@peca
def radio_banco(p, rng, cor='PlankDark'):
    p.bloco(-0.2, 0.42, -0.16, 0.2, 0.45, 0.16, 'WoodLight')
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * 0.17 - 0.018, 0, sz * 0.13 - 0.018, sx * 0.17 + 0.018, 0.42, sz * 0.13 + 0.018, 'WoodDark')
    p.bloco(-0.17, 0.45, -0.09, 0.17, 0.68, 0.09, cor, 0.02)
    p.bloco(-0.14, 0.48, 0.085, 0.02, 0.65, 0.0965, 'KhakiDark')
    p.bloco(0.045, 0.58, 0.085, 0.145, 0.64, 0.0965, 'Fire', em='g')
    for x in (0.065, 0.125): p.torno([(0.016, 0.085), (0.014, 0.115)], 'Brass', 8, (x, 0.52, 0), 'z')
    p.cano([(0.12, 0.67, -0.05), (0.3, 1.05, -0.05)], 0.005, 'MetalLight', 4)
    p.luz(0.1, 0.62, 0.3, 'Fire', 3.0, 1.0, 0.1)
    p.solido(-0.2, 0, -0.16, 0.2, 0.68, 0.16)


@peca
def bandeja_chao(p, rng):
    p.bloco(-0.2, 0, -0.14, 0.2, 0.02, 0.14, 'MetalLight', 0.006)
    p.torno([(0.05, 0.02), (0.08, 0.055), (0.07, 0.055), (0.045, 0.03)], 'EyeWhite', 10, (-0.08, 0, 0.0))
    p.torno([(0.03, 0.02), (0.034, 0.1), (0.028, 0.1)], 'PlasterSky', 8, (0.1, 0, 0.05))
    p.bloco(0.04, 0.02, -0.1, 0.16, 0.05, -0.03, 'KhakiLight')


@peca
def casulo_aberto(p, rng, r=0.5, cor='LichPurple', escura='BossReserved06'):
    n = 7
    for i in range(n):
        a = math.tau * i / n
        with p.frame(0, 0, 0, math.degrees(a)): p.aneis([[(x * w, y, z) for x, y, z in ((-1, h, d), (1, h, d), (1, h - 0.02, d + 0.04), (-1, h - 0.02, d + 0.04))] for w, h, d in ((r * 0.4, 0.02, r * 0.45), (r * 0.42, r * 0.5, r * 0.8), (r * 0.26, r * 0.95, r * 0.82), (0.012, r * (1.2 + 0.2 * (i % 2)), r * 1.02))], cor if i % 2 else escura, (True, True))
    p.disco_chao((0, 0.032, 0), r * 0.5, 'LichGlow', 10, 'g')


@peca
def tabuas_soltas(p, rng, n=5, raio=0.8):
    for i in range(n):
        a = math.tau * i / n + rng.uniform(-0.3, 0.3)
        with p.frame(math.cos(a) * raio * (0.6 + 0.4 * (i % 2)), 0.0, math.sin(a) * raio * (0.6 + 0.4 * (i % 2)), rng.uniform(0, 180)): p.bloco(-0.28 - 0.08 * (i % 3), 0.0, -0.06, 0.24, 0.022, 0.06, 'PlankLight' if i % 2 else 'PlankDark')


@peca
def pintura(p, rng, texto='1', h=1.2, cor='JumpOrange', letra2=None):
    p.texto(texto, (0, 0, 0.0066), h, cor)


@peca
def pedestal_amostra(p, rng):
    p.torno([(0.62, 0.0), (0.62, 0.1), (0.5, 0.16), (0.42, 0.2), (0.38, 0.86), (0.44, 0.92), (0.44, 0.98)], lambda i, s: 'MetalDark' if i < 2 else 'LabWhite' if i < 4 else 'ClothBlue', 16, liso=False)
    p.torno([(0.3, 0.98), (0.3, 1.0)], 'CoreBlue', 16, em='g')
    p.torno([(0.33, 0.98), (0.33, 1.66)], 'Glass', 16, em='v', tampas=(False, False))
    p.torno([(0.37, 1.66), (0.37, 1.74), (0.2, 1.8)], 'MetalDark', 16, liso=False)
    for i in range(3):
        a = math.tau * i / 3 + 0.5
        p.cano([(math.cos(a) * 0.35, 0.98, math.sin(a) * 0.35), (math.cos(a) * 0.35, 1.68, math.sin(a) * 0.35)], 0.014, 'MetalDark', 5)
    p.torno([(0.05, 1.01), (0.06, 1.05), (0.06, 1.24), (0.032, 1.3), (0.032, 1.36)], 'Glass', 10, em='v')
    p.torno([(0.048, 1.02), (0.054, 1.05), (0.054, 1.13)], 'CoreBlue', 10, em='g')
    p.torno([(0.034, 1.355), (0.03, 1.4)], 'Leather', 8)
    with p.frame(0, 0.62, 0.4, 0, -3):
        p.bloco(-0.17, -0.06, -0.01, 0.17, 0.06, 0.018, 'Brass')
        p.texto('AMOSTRA 0', (0, 0, 0.0245), 0.045, 'CharLens')
    p.luz(0, 1.5, 0.45, 'CoreBlue', 6.0, 2.2, 0.08, 0.6)
    p.casco([(math.cos(math.tau * s / 8) * r, y, math.sin(math.tau * s / 8) * r) for s in range(8) for r, y in ((0.6, 0), (0.44, 1.75))])


inteiras.update({'arranhoes', 'sombra_parede', 'circulo_molhado', 'tabuas_soltas', 'casulo_aberto', 'pedestal_amostra', 'bandeja_chao', 'radio_banco', 'pintura'})
inteiras.update({'pegadas', 'riscos', 'rastro', 'tapete_vivo', 'tela_aramada', 'marcador_tempo', 'biombo'})
