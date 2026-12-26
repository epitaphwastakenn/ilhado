from mathutils.bvhtree import BVHTree
from COSM_cintura import *


def volta(a, y, g=0.014): return anel(a, y, 0.25 + g, 0.203 + g, 0.186 + g)


def marco(n, up=(0, 1, 0)): return olha(n, up)


def transporte(fio, first):
    out, n = [], np.asarray(first, float)
    for i in range(len(fio)):
        t = unit(fio[min(len(fio) - 1, i + 1)] - fio[max(0, i - 1)])
        n = unit(n - t * (n @ t))
        out.append((t, n, np.cross(t, n)))
    return out


def espiral(base, t, n, size, turns=1.1, count=9, shrink=0.75):
    t, n, base = unit(np.asarray(t, float)), unit(np.asarray(n, float)), np.asarray(base, float)
    out = []
    for i in range(1, count + 1):
        k = i / count
        a, r = k * turns * math.tau, size * (1 - shrink * k)
        out.append(base + n * size + t * math.sin(a) * r - n * math.cos(a) * r)
    return out


def ratinho():
    q = Peca()
    pelo, claro, rosa = 'WolfGray', 'CharLace', 'CharBlush'
    clay = Clay(0.0062)
    clay.crisp = 0.024
    clay.ball((0, 0, 0), (0.047, 0.054, 0.043), k=0.02)
    clay.ball((0, 0.08, 0.012), (0.05, 0.045, 0.045), k=0.018)
    clay.cone((0, 0.07, 0.04), (0, 0.067, 0.07), 0.027, 0.013, k=0.018)
    clay.ball((0.05, 0.128, -0.002), (0.036, 0.038, 0.011), k=0.01, both=True, rot=euler(0, 12, 0))
    clay.chain([(-0.036, 0.026, 0.01), (-0.05, 0.006, 0.036), (-0.018, -0.002, 0.056)], [0.015, 0.014, 0.014], k=0.01)
    clay.chain([(0.036, 0.028, 0.0), (0.075, 0.04, 0.004), (0.104, 0.06, 0.006)], [0.015, 0.0135, 0.015], k=0.01)
    clay.chain([(0.026, -0.036, 0.014), (0.036, -0.044, 0.05), (0.038, -0.03, 0.07)], [0.021, 0.018, 0.02], k=0.012, both=True)
    clay.paint(claro, inside(brush((0, -0.008, 0.04), (0.031, 0.04, 0.03)), brush((0, 0.06, 0.062), (0.021, 0.014, 0.03))))
    clay.paint(rosa, inside(*pair(brush((0.053, 0.13, 0.012), (0.025, 0.027, 0.013), euler(0, 12, 0)), brush((0.038, -0.026, 0.09), 0.013))))
    q.massa(clay, 420, pelo)
    for side in (-1, 1):
        q.bola((side * 0.0225, 0.089, 0.05), (0.0095, 0.0125, 0.007), 'Black', None, 5, 7)
        q.bola((side * 0.0225 + 0.0035, 0.0935, 0.0566), 0.0032, 'White', None, 3, 5)
        for k in (0.35, -0.25): q.cano([(side * 0.014, 0.067 + k * 0.006, 0.071), (side * 0.056, 0.069 + k * 0.04, 0.062)], [0.0017, 0.0006], 'CharStrap', 3)
    q.bola((0, 0.07, 0.083), (0.0095, 0.008, 0.007), 'ClothPink', None, 5, 7)
    q.ficha((0, 0.0495, 0.073), (0.011, 0.012, 0.005), 'CharTeeth', None, 0.001)
    queijo = Peca()
    queijo.placa([(-0.036, -0.017), (0.036, -0.02), (0.036, 0.022)], 0.034, 'Gold', None, (0, 0, 0), 0.003, 'Gold', 'CharBrass', 25)
    for x, y, r in ((0.02, -0.004, 0.0075), (0.0, -0.01, 0.005), (0.026, 0.01, 0.004)): queijo.placa(oval(r, r, 8), 0.003, 'BrassDark', None, (x, y, 0.0172), 0.0008)
    queijo.giro(euler(8, 12, 14), (0, 0, 0), (0.0, -0.008, 0.07))
    q.join(queijo)
    q.cano(curva([(0, -0.044, -0.03), (-0.02, -0.075, -0.055), (-0.046, -0.12, -0.03), (-0.04, -0.17, 0.0), (-0.07, -0.19, 0.02)], 9), [0.0085, 0.008, 0.0072, 0.0066, 0.006, 0.0054, 0.0046, 0.0036, 0.002], 'CharBlush', 5, 80)
    return q


def gato():
    p = Peca()
    fio = curva([(0, 0.9, -0.16), (-0.005, 0.815, -0.255), (-0.035, 0.725, -0.35), (-0.115, 0.675, -0.43), (-0.21, 0.695, -0.48), (-0.268, 0.785, -0.505), (-0.262, 0.89, -0.51), (-0.268, 0.985, -0.505), (-0.335, 1.035, -0.49), (-0.405, 1.0, -0.475), (-0.41, 0.935, -0.47)], 41)
    raios = np.interp(np.linspace(0, 1, 41), [0, 0.1, 0.25, 0.5, 0.75, 0.92, 1], [0.034, 0.044, 0.054, 0.058, 0.055, 0.05, 0.034])
    clay = Clay(0.0095)
    clay.crisp = 0.04
    for i in range(0, 40, 2): clay.cone(fio[i], fio[i + 2], raios[i], raios[i + 2], k=0.012)
    for i, a, size in ((3, 200, 0.05), (5, 150, 0.055), (7, 230, 0.05), (38, 40, 0.05), (39, 160, 0.055), (39, 280, 0.05), (36, 200, 0.045)):
        t = unit(fio[min(40, i + 1)] - fio[i - 1])
        s = unit(np.cross((0, 1, 0.01), t))
        d = s * math.sin(math.radians(a)) + np.cross(t, s) * math.cos(math.radians(a))
        base = fio[i] + d * raios[i] * 0.6
        clay.cone(base, base + d * size * 0.4 + t * size, 0.03, 0.004, k=0.014)

    def ponta(q):
        soft = np.exp(-np.linalg.norm(q[:, None, :] - fio[None, :, :], axis=2) ** 2 / 0.0016)
        t = (soft * np.linspace(0, 1, 41)).sum(axis=1) / np.maximum(1e-9, soft.sum(axis=1))
        return t

    def faixa_(a, b, wave=0.02):
        def field(q):
            t = ponta(q)
            k = np.argmin(np.linalg.norm(q[:, None, :] - fio[None, :, :], axis=2), axis=1)
            side = q - fio[k]
            t = t + wave * np.sin(np.arctan2(side[:, 0] + side[:, 1] * 0.4, side[:, 2]) * 3)
            return np.minimum(t - a, b - t)
        return field
    clay.paint('BruteLight', faixa_(0.13, 0.33, 0.035))
    clay.paint('BruteLight', faixa_(0.6, 0.72, 0.012))
    clay.paint('ClothBlack', faixa_(0.46, 0.53, 0.012))
    clay.paint('ClothBlack', faixa_(0.8, 2, 0.02))
    p.massa(clay, 820, 'CharFur')
    p.bloco((0, 0.93, -0.19), (0.07, 0.066, 0.03), 0.01, 'Leather', None, 1)
    p.torno((0, 0.905, -0.168), unit(fio[4] - fio[0]), ((0.05, 0), (0.054, 0.007), (0.054, 0.022), (0.046, 0.028)), 'CharLeatherDark', 12, 50)
    p.torno((0, 0.94, -0.204), (0, 0, -1), ((0.012, 0), (0.012, 0.004), (0.006, 0.007)), 'Gold', 8, 40)
    r = ratinho()
    r.points = r.points * 1.2
    r.giro(olha((-0.1, 0.02, -1)) @ euler(0, 0, 5), (0, 0, 0), (-0.13, 0.782, -0.452))
    p.join(r)
    return p


def dragao():
    p = Peca()
    corpo, escuro, barriga, espinho = 'BossReserved07', 'BossReserved02', 'DuneLight', 'Crystal'
    n = 41
    fio = curva([(0, 0.895, -0.15), (0.0, 0.805, -0.27), (0.03, 0.712, -0.38), (0.11, 0.648, -0.47), (0.23, 0.628, -0.525), (0.35, 0.663, -0.54), (0.44, 0.75, -0.525), (0.475, 0.87, -0.49)], n)
    raios = np.interp(np.linspace(0, 1, n), [0, 0.08, 0.3, 0.6, 0.85, 1], [0.082, 0.09, 0.083, 0.062, 0.04, 0.026])
    quadros = transporte(fio, (0, 0.8, -0.6))
    clay = Clay(0.0105)
    clay.crisp = 0.034
    for i in range(0, n - 1, 2): clay.cone(fio[i], fio[i + 2], raios[i], raios[i + 2], k=0.012)

    def dorso(q):
        k = np.argmin(np.linalg.norm(q[:, None, :] - fio[None, :, :], axis=2), axis=1)
        up = np.array([quadros[i][1] for i in k])
        side = unit(q - fio[k])
        return np.sum(side * up, axis=1) - 0.42 - 0.22 * np.abs((k / 4.0) % 1 - 0.5) * 2
    clay.paint(escuro, dorso)
    p.massa(clay, 900, corpo)
    for i in range(1, n - 5, 3):
        rows = []
        for at, grow in ((i, 1.01), (min(n - 1, i + 3), 1.13), (min(n - 1, i + 3), 0.9)):
            t, up, side = quadros[at]
            rows.append([fio[at] + (-up * math.cos(a) + side * math.sin(a)) * raios[at] * grow for a in np.linspace(-1.02, 1.02, 7)])
        p.grade(rows, barriga, False, False, 40, [barriga, 'DuneShadow'])
    for k, i in enumerate(range(3, n - 3, 4)):
        t, up, side = quadros[i]
        h = 0.115 * (0.55 + 0.45 * math.sin(math.pi * min(1, (k + 1.6) / 6.5))) * (1 - 0.35 * i / n)
        base = fio[i] + up * raios[i] * 0.86
        path = [base, base + up * h * 0.45 + t * h * 0.16, base + up * h * 0.82 + t * h * 0.5, base + up * h * 1.02 + t * h * 0.95]
        p.cano(path, [(h * 0.42, 0.015), (h * 0.33, 0.012), (h * 0.18, 0.008), (0.002, 0.002)], espinho, 6, 40, side, tones=['LabTeal', espinho, 'Ice'])
    for i in range(6, n - 6, 8):
        for s in (-1, 1):
            t, up, side = quadros[i]
            d = unit(side * s + up * 0.12)
            base = fio[i] + d * raios[i] * 0.88
            p.spike(base, base + d * 0.034 + t * 0.045, 0.0155, 'Gold', 'corpo', 5, (0, 0, 0), 50, False, 2)
    t, up, side = quadros[n - 3]
    p.torno(fio[n - 5] , t, ((0.04, 0), (0.05, 0.004), (0.05, 0.022), (0.04, 0.026)), 'Gold', 12, 50)
    p.torno(fio[n - 5] + t * 0.007, t, ((0.05, 0), (0.0535, 0.002), (0.0535, 0.009), (0.05, 0.011)), 'BrassDark', 12, 50)
    base = fio[n - 3]
    for spread, across, size, radius in ((0, 0, 0.235, 0.042), (1, 0.0, 0.15, 0.029), (-1, 0.0, 0.15, 0.029), (0.1, 1, 0.105, 0.022), (-0.1, -1, 0.105, 0.022)):
        way = unit(t + side * spread * 0.62 + up * across * 0.7)
        p.crystal(base - way * 0.012, base + way * size, radius, espinho, 'corpo', 6, 0.5, 0.3 + spread, False, 'Ice')
    raiz = unit(fio[3] - fio[0])
    p.torno(fio[0] + raiz * 0.02, raiz, ((0.09, 0), (0.1, 0.006), (0.1, 0.03), (0.09, 0.036)), 'CharLeatherDark', 14, 50, flat=0.92)
    for a in np.linspace(-1.9, 1.9, 7):
        t, up, side = quadros[2]
        d = up * math.cos(a) + side * math.sin(a)
        p.bola(fio[0] + raiz * 0.038 + d * 0.099, 0.0095, 'Gold', None, 4, 6)
    return p


def frontal(x, g=0.014, n=2.7): return ((1 - min(0.999, abs(x) / (0.25 + g)) ** n) ** (1 / n) - 1) * (0.203 + g)


def braco():
    q = Peca()
    clay = Clay(0.0056)
    clay.crisp = 0.03
    clay.cone((-0.05, -0.026, 0), (0.034, -0.03, 0), 0.0215, 0.0185, k=0.01)
    clay.ball((-0.012, -0.006, 0.003), (0.0285, 0.0265, 0.022), k=0.007)
    clay.cone((0.04, -0.028, 0), (0.036, 0.004, 0.001), 0.0205, 0.0205, k=0.008)
    clay.cone((0.036, 0.004, 0.001), (0.026, 0.03, 0.002), 0.0205, 0.0135, k=0.008)
    clay.box((0.0165, 0.045, 0.004), (0.0225, 0.0165, 0.0165), k=0.005, round=0.0075, rot=euler(0, 0, 14))
    clay.cone((0.034, 0.036, 0.016), (0.01, 0.034, 0.021), 0.0075, 0.0068, k=0.003)
    q.massa(clay, 220, 'Skin')
    for k in range(3): q.cano([(0.0225 - k * 0.0105, 0.0605 - k * 0.0026, 0.0185), (0.0205 - k * 0.0105, 0.0445 - k * 0.0026, 0.0225)], 0.0019, 'SkinDark', 4)
    q.cano(curva([(-0.036, 0.002, 0.0205), (-0.014, 0.0095, 0.024), (0.01, 0.0, 0.0215)], 5), 0.0016, 'SkinDark', 4)
    q.torno((-0.074, -0.0245, 0), (1, -0.03, 0), ((0.021, 0), (0.0275, 0.003), (0.0265, 0.027), (0.0285, 0.028), (0.0285, 0.036), (0.022, 0.037)), 'White', 10, 45, ['White', 'White', 'ClothBlue', 'ClothBlue', 'ClothBlue'], 0.85)
    return q


def campeao():
    p = Peca()
    y0 = 0.936
    cinto(p, 'CharStrap', y0, 0.092, 0.015, 'Gold', 24, 0.014)
    meio = np.array((0, y0 - 0.004, 0.237))
    curvada = lambda v: np.array((v[0], v[1], v[2] + frontal(v[0]) + v[1] * 0.16))
    contorno = []
    for i in range(24):
        a = math.tau * i / 24
        x, y = math.sin(a), math.cos(a)
        k = (abs(x) ** 2.5 + abs(y) ** 2.5) ** (-1 / 2.5)
        lobo = 1 + 0.055 * math.cos(a * 6)
        contorno.append((x * k * 0.194 * lobo, y * k * 0.086 * lobo + (0.014 if abs(a) < 0.3 or abs(a - math.tau) < 0.3 else 0)))
    contorno = np.array(contorno)
    p.placa(contorno, 0.014, 'Gold', None, meio, 0.004, None, 'BrassDark', 30, 0, curvada)
    p.placa(recuo(contorno, 0.013), 0.012, 'Brass', None, meio + (0, 0, 0.011), 0.003, None, 'Gold', 30, 0, curvada)
    p.placa(oval(0.136, 0.067, 18, 2.2), 0.012, 'Gold', None, meio + (0, -0.001, 0.0185), 0.004, None, None, 40, 0, curvada)
    p.placa(oval(0.126, 0.0585, 18, 2.2), 0.008, 'ClothRed', None, meio + (0, -0.001, 0.0225), 0.002, None, None, 40, 0, curvada)
    raio = []
    for i in range(22):
        a = math.tau * i / 22
        r = 1 if i % 2 == 0 else 0.62
        raio.append((math.sin(a) * 0.117 * r, math.cos(a) * 0.055 * r))
    p.placa(raio, 0.006, 'BruteLight', None, meio + (0, -0.001, 0.0265), 0.0012, None, None, 20, 0, curvada)
    b = braco()
    b.points = b.points * np.array((0.98, 0.98, 0.75)) + meio + (0.012, -0.009, 0.036)
    p.join(b)
    for i in range(16):
        a = math.tau * (i + 0.5) / 16
        x, y = math.sin(a), math.cos(a)
        k = (abs(x) ** 2.4 + abs(y) ** 2.4) ** (-1 / 2.4)
        q = np.array((x * k * 0.158, y * k * 0.0735, 0.0185))
        p.bola(meio + curvada(q), (0.0072, 0.0072, 0.005), 'White' if i % 2 else 'Frost', None, 3, 4)
    p.placa(estrela(0.021, 5, 0.5), 0.012, 'White', None, meio + curvada(np.array((0, 0.082, 0.021))), 0.003, smooth=20)
    for s in (-1, 1): p.placa(estrela(0.014, 5, 0.5), 0.01, 'White', None, meio + curvada(np.array((s * 0.037, 0.0785, 0.02))), 0.003, smooth=20)
    for a, r in ((1.12, 0.044), (-1.12, 0.044), (1.92, 0.04), (-1.92, 0.04)):
        n = fora(a)
        c, quadro = volta(a, y0) + n * 0.0105, marco(n)
        p.placa(oval(r * 1.04, r, 12), 0.012, 'Gold', quadro, c, 0.003, None, 'BrassDark', 40)
        p.placa(oval(r * 0.8, r * 0.76, 10), 0.007, 'ClothBlue', quadro, c + n * 0.006, 0.0015, smooth=40)
        p.placa(estrela(r * 0.62, 5, 0.48), 0.008, 'Gold', quadro, c + n * 0.01, 0.002, smooth=20)
    n = np.array((0, 0, -1.0))
    c, quadro = volta(math.pi, y0) + n * 0.011, marco(n)
    tras = [(x, y) for x, y in oval(0.098, 0.062, 24, 2.6)]
    p.placa([(x * (1 + 0.05 * math.cos(6 * math.atan2(x, y * 1.5))), y * (1 + 0.05 * math.cos(6 * math.atan2(x, y * 1.5)))) for x, y in tras], 0.014, 'Gold', quadro, c, 0.004, None, 'BrassDark', 30)
    p.placa(oval(0.072, 0.045, 14, 2.4), 0.008, 'ClothRed', quadro, c + n * 0.008, 0.002, smooth=40)
    p.placa([(-0.011, -0.034), (0.013, -0.034), (0.013, 0.035), (0.0, 0.035), (-0.019, 0.02), (-0.013, 0.009), (-0.006, 0.014)], 0.012, 'White', quadro, c + n * 0.013, 0.002, None, None, 20)
    for s in (-1, 1):
        for k in range(3):
            a = math.radians(-50 + k * 42)
            q = np.array((s * (0.044 + 0.012 * math.cos(a)), 0.033 * math.sin(a), 0.013))
            p.pluma(c + quadro @ (q + (-s * 0.006, -0.008, 0)), c + quadro @ (q + (s * 0.007, 0.012, 0)), 0.012, n, 'Gold', None, 0.006, plan=((0, 0.3), (0.5, 1), (1, 0.1)))
    return p


def fitona(p, rows, thick, tone, edge, back):
    rows = np.asarray(rows, float)
    last = rows.shape[1] - 2
    p.manto(rows, lambda i, j: True, thick, lambda i, j: edge if j in (0, last) else tone, lambda i, j: edge if j in (0, last) else back, 70)


def laco():
    p = Peca()
    cor, sombra, renda, fundo = 'FleaLight', 'FleaDark', 'CharLace', 'LichPurple'
    no = np.array((0, 0.93, -0.262))

    def alca(side, way, size, tall, deep, tint, dark, trim, sides=16):
        way = unit(np.asarray(way, float) * (side, 1, 1))
        up = unit(np.array((0, 1.0, 0)) - way * way[1])
        out = np.cross(way, up)
        if out[2] > 0: out = -out
        rows, tones = [], []
        for u, h, d, tone in ((0.02, 0.24, 0.42, tint), (0.16, 0.4, 0.7, tint), (0.38, 0.72, 1.0, tint), (0.64, 0.96, 1.06, tint), (0.84, 1.02, 0.94, tint), (0.9, 1.03, 0.9, trim), (1.0, 0.97, 0.78, trim), (0.985, 0.8, 0.6, dark), (0.7, 0.66, 0.5, dark), (0.35, 0.3, 0.25, dark)):
            ring = []
            for s in range(sides):
                a = math.tau * (s + 0.5) / sides
                x, y = math.sin(a), math.cos(a)
                k = (abs(x) ** 2.5 + abs(y) ** 2.5) ** (-0.4)
                prega = 1 - 0.16 * max(0, 1 - u) * (0.5 + 0.5 * math.cos(a * 4)) - (0.05 if s % 4 == 0 else 0) * u
                ring.append(no + way * size * u + up * (y * k * tall * h * prega - 0.02 * u * u) + out * (x * k * deep * d * prega + 0.012 * u))
            rows.append(ring)
            tones.append(tone)
        p.grade(rows, tint, True, True, 60, tones[1:])
    for side in (-1, 1):
        alca(side, (1, -0.42, 0.0), 0.232, 0.066, 0.04, renda, 'SnowShadow', 'Gold', 12)
        alca(side, (1, 0.2, -0.05), 0.285, 0.103, 0.062, cor, fundo, renda)
    for side in (-1, 1):
        linhas = []
        for i in range(10):
            t = i / 9
            x = side * (0.03 + 0.15 * t ** 0.8 + 0.018 * math.sin(t * 7))
            y = no[1] - 0.02 - 0.44 * t
            z = no[2] - 0.006 - 0.05 * math.sin(t * math.pi * 0.9) - 0.022 * math.sin(t * 9 + side * 0.6)
            w = 0.092 * (0.45 + 0.75 * t)
            tilt = side * (0.2 + 0.32 * t)
            linha = []
            for j in range(7):
                k = j / 6 - 0.5
                corte = 0.1 * abs(k) - 0.016 if i == 9 else 0
                linha.append((x + k * w * math.cos(tilt), y - corte - k * w * math.sin(-tilt) * 0.8, z - 0.012 * math.cos(k * math.pi) - 0.014 * math.sin(k * 5 + t * 5)))
            linhas.append(linha)
        fitona(p, linhas, 0.008, cor, renda, sombra)
    p.almofada(no + (0, -0.002, -0.022), (0.092, 0.104, 0.088), cor, None, 14, 8, 2.8, 2.6)
    for x in (-0.026, 0.026): p.cano(curva([no + (x, 0.05, -0.036), no + (x * 0.8, 0.012, -0.0705), no + (x * 0.8, -0.022, -0.0695), no + (x, -0.052, -0.034)], 6), [(0.004, 0.003)] * 6, sombra, 5)
    c = no + (0, 0.0, -0.068)
    quadro = olha((0, 0.04, -1))
    p.placa(estrela(0.062, 5, 0.52), 0.018, 'Gold', quadro, c, 0.005, None, 'BrassDark', 20, 0.006)
    p.placa(coracao(0.0265, 18), 0.014, 'Neon', quadro, c + (0, 0.0, -0.0125), 0.005, smooth=60, dome=0.006)
    p.ficha(c + (0.009, 0.0125, -0.0245), (0.009, 0.005, 0.003), 'White', quadro @ euler(0, 0, 35), 0.001)
    for s in (-1, 1): p.faixa([volta(math.pi - s * (0.02 + k * 0.24), 0.93, (0.008, 0.008, 0.006, 0.0, -0.016)[k]) for k in range(5)], 0.062, 0.012, cor, np.array([fora(math.pi - s * (0.02 + k * 0.24)) for k in range(5)]), 60, renda)
    return p


def papel(p, topo, n, wide, drop, count=4):
    quadro = marco(n)
    topo = np.asarray(topo, float)
    alto = drop / count
    for k in range(count):
        x = (0.32 if k % 2 else -0.32) * wide
        centro = topo + quadro @ np.array((x, -alto * (k + 0.5), 0.002 + 0.004 * k))
        dobra = quadro @ euler(-10 if k % 2 else 8, 0, 0)
        w, h, s = wide / 2, alto * 0.62, wide * 0.1 * (1 if k % 2 else -1)
        plano = [(-w - s, -h), (w - s, -h), (w + s, h), (-w + s, h)]
        spots = [centro + dobra @ np.array((x, y, z)) for z in (0.0025, -0.0025) for x, y in plano]
        p.solido(spots, [(0, 1, 2), (0, 2, 3), (4, 6, 5), (4, 7, 6)] + [f for i in range(4) for f in ((i, i + 4, (i + 1) % 4 + 4), (i, (i + 1) % 4 + 4, (i + 1) % 4))], 'White' if k % 2 == 0 else 'CharLace', 20)


fibra = ((0, 0.78), (38, 1.08), (82, 1.08))


def trama(c, a, b, r, turn): return [c + (a * math.cos(k) + b * math.sin(k)) * r * grow for k, grow in ((math.radians(120 * lobe + angle) + turn, grow) for lobe in range(3) for angle, grow in fibra)]


def corda():
    p = Peca()
    passos, lados, voltas = 60, 9, 12

    def centro(a):
        f = math.cos(a)
        g = 0.024 + (0.012 * f if f > 0 else 0.018 * -f)
        return anel(a, 0.948 + 0.008 * f, 0.25 + 0.0225, 0.203 + g, 0.186 + g)

    def grosso(a):
        f = math.cos(a)
        return 0.026 + (0.0075 * f * f if f > 0 else 0.019 * abs(f) ** 1.5)
    rows = []
    for a in passo(passos + 1, 0, math.pi):
        t = unit(centro(a + 0.01) - centro(a - 0.01))
        o = fora(a)
        rows.append(trama(centro(a), o, np.cross(t, o), grosso(a), math.tau * voltas / 3 * len(rows) / passos))
    pontos, faces, tint = [q for row in rows[:-1] for q in row], [], []
    for i in range(passos):
        for s in range(lados):
            a, b = i * lados + s, i * lados + (s + 1) % lados
            c, d = (i + 1) % passos * lados + s, (i + 1) % passos * lados + (s + 1) % lados
            faces += [(a, b, d), (a, d, c)]
            tint += ['HayDark' if s % 3 != 1 else 'Hay'] * 2
    p.solido(pontos, faces, tint, 62)
    no = np.array((0, 0.94, -0.292))

    def cordao(path, radii, turn=0.42):
        fio = np.asarray(path, float)
        quadros = transporte(fio, unit(np.cross(fio[1] - fio[0], (0.3, 0.2, 1))))
        before = len(p.faces)
        p.grade([trama(fio[i], quadros[i][1], quadros[i][2], radii[i], i * turn) for i in range(len(fio))], 'Hay', True, True, 62)
        for f in range(before, min(len(p.faces), before + (len(fio) - 1) * 18)):
            if (f - before) // 2 % 3 != 1: p.colors[f] = 'HayDark'
    for side in (-1, 1):
        cordao(curva([no + (side * 0.012, 0.004, 0.0), no + (side * 0.075, 0.058, -0.012), no + (side * 0.15, 0.044, -0.014), no + (side * 0.156, -0.026, -0.014), no + (side * 0.082, -0.04, -0.012), no + (side * 0.01, -0.004, 0.0)], 14), [0.02, 0.023, 0.025, 0.026, 0.026, 0.026, 0.026, 0.026, 0.026, 0.026, 0.026, 0.025, 0.023, 0.02])
        queda = curva([no + (side * 0.02, -0.02, -0.006), no + (side * 0.075, -0.09, -0.02), no + (side * 0.112, -0.165, -0.012)], 6)
        cordao(queda, [0.02, 0.021, 0.021, 0.021, 0.021, 0.02])
        p.torno(queda[-1] + (0, 0.004, 0), (side * 0.12, -1, 0), ((0.02, -0.012), (0.027, -0.006), (0.027, 0.012), (0.021, 0.016), (0.033, 0.075), (0.042, 0.115), (0.028, 0.117)), 'ClothRed', 8, 40, ['ClothRed', 'ClothRed', 'Gold', 'Hay', 'DuneLight', 'HayDark'])
    p.almofada(no + (0, 0.0, -0.014), (0.07, 0.092, 0.07), 'ClothRed', None, 10, 6, 2.6, 2.6)
    sino = no + (0, -0.142, -0.022)
    p.cano([no + (0, -0.03, -0.02), sino + (0, 0.06, 0)], 0.011, 'ClothRed', 6)
    p.torno(sino + (0, 0.058, 0), (0, 1, 0), ((0.02, 0), (0.024, 0.006), (0.016, 0.018)), 'BrassDark', 9, 50)
    p.bola(sino, (0.074, 0.07, 0.074), 'Gold', None, 8, 14)
    p.torno(sino + (0, -0.002, 0), (0, 1, 0), ((0.0735, -0.007), (0.0795, -0.003), (0.0795, 0.003), (0.0735, 0.007)), 'BrassDark', 14, 60)
    p.ficha(sino + (0, -0.037, -0.0585), (0.0085, 0.054, 0.02), 'Black', olha((0, -0.55, -1)), 0.002)
    p.bola(sino + (0, -0.018, -0.0705), 0.0125, 'Black', None, 5, 7)
    for a, drop in ((1.18, 0.17), (1.72, 0.21), (2.32, 0.2)):
        for s in (-1, 1):
            n = fora(s * a)
            q = centro(s * a) + n * (grosso(a) * 0.62)
            p.cano([centro(s * a) + n * grosso(a) * 0.9 + (0, 0.012, 0), q + (0, -0.03, 0.0)], 0.0065, 'ClothRed', 4)
            papel(p, q + (0, -0.026, 0), n, 0.058, drop)
    for s in (-1, 1):
        n = fora(s * 0.4)
        q = centro(s * 0.4) + n * 0.037
        quadro = marco(n) @ euler(0, 0, -s * 5)
        p.placa([(-0.028, -0.052), (0.028, -0.052), (0.028, 0.044), (-0.028, 0.044)], 0.005, 'Paper', quadro, q, 0.001, smooth=20)
        p.placa([(-0.0175, 0), (0, -0.0175), (0.0175, 0), (0, 0.0175)], 0.004, 'ClothRed', quadro, q + quadro @ np.array((0, 0.02, 0.004)), 0.001, smooth=20)
        p.bola(q + quadro @ np.array((0, 0.02, 0.006)), (0.0055, 0.0055, 0.002), 'Paper', quadro, 3, 6)
        for x, y, w, h in ((-0.012, -0.02, 0.0055, 0.034), (0, -0.0225, 0.0055, 0.044), (0.012, -0.02, 0.0055, 0.034)): p.ficha(q + quadro @ np.array((x, y, 0.004)), (w, h, 0.004), 'ClothRed', quadro, 0.001)
    q = centro(0) + (0, 0, 0.034)
    p.bola(q + (0, 0.0, 0.002), (0.026, 0.026, 0.02), 'ClothRed', None, 5, 9)
    p.bola(q + (0, -0.034, 0.008), 0.021, 'Gold', None, 6, 9)
    p.ficha(q + (0, -0.043, 0.0245), (0.004, 0.018, 0.008), 'Black', olha((0, -0.4, 1)), 0.001)
    return p


def mascara():
    p = Peca()
    borracha, escuro = 'OliveDark', 'CharStrap'
    q = Peca()
    clay = Clay(0.0074)
    clay.crisp = 0.026
    clay.ball((0, 0.012, 0), (0.092, 0.112, 0.07), k=0.02)
    clay.cone((0, -0.05, 0.03), (0, -0.062, 0.062), 0.062, 0.05, k=0.03)
    clay.ball((0.046, 0.03, 0.052), (0.044, 0.042, 0.022), k=0.018, both=True, rot=euler(0, 18, 0))
    clay.ball((0, 0.1, 0.03), (0.03, 0.04, 0.03), k=0.03)
    clay.box((0, 0, -0.082), (0.2, 0.2, 0.06), k=0.004, round=0.004, cut=True)
    clay.ball((0, 0.006, -0.03), (0.076, 0.096, 0.055), k=0.006, cut=True)
    clay.paint('Black', inside(brush((0, 0.006, -0.03), (0.079, 0.099, 0.058))))
    boca = inside(brush((0, -0.062, 0.07), (0.075, 0.03, 0.075)))
    clay.paint('CharMouth', boca)
    q.massa(clay, 900, borracha, True)
    for linha, sinal in ((-0.036, -1), (-0.088, 1)):
        for k in range(7):
            x = (k - 3) * 0.0205
            funda = 0.13 - abs(x) * 0.7
            spots, normals = gruda(clay, [(x - 0.0098, linha + abs(x) * 0.13 * -sinal, funda), (x + 0.0098, linha + abs(x) * 0.13 * -sinal, funda), (x, linha + sinal * (0.026 - abs(x) * 0.09), funda), (x, linha + sinal * 0.009, funda)], 0.001)
            topo = spots[3] + normals[3] * 0.009
            baixo = spots.mean(axis=0) - normals[3] * 0.006
            q.solido([spots[0], spots[1], spots[2], topo, baixo], [(0, 1, 3), (1, 2, 3), (2, 0, 3), (0, 4, 1), (1, 4, 2), (2, 4, 0)], 'CharTeeth', 20)
    for side in (-1, 1):
        n = unit(np.array((side * 0.33, 0.04, 1)))
        quadro = olha(n)
        c = np.array((side * 0.047, 0.03, 0.074))
        q.aro(c, quadro, 0.0385, 0.0385, (0.0085, 0.011), 'SteelGrayLight', 16, 6)
        q.placa(oval(0.037, 0.037, 16), 0.014, 'LureGlow', quadro, c, 0.003, smooth=70, dome=0.008)
        q.ficha(c + quadro @ np.array((-0.012, 0.013, 0.0145)), (0.02, 0.0065, 0.004), 'White', quadro @ euler(0, 0, 40), 0.001)
        for k in range(4):
            a = math.tau * (k + 0.5) / 4
            q.bola(c + quadro @ np.array((math.sin(a) * 0.0395, math.cos(a) * 0.0395, 0.01)), 0.0042, 'MetalDark', None, 3, 5)
        sobr = quadro @ euler(0, 0, side * 24)
        q.bloco(c + quadro @ np.array((side * -0.002, 0.034, 0.012)), (0.086, 0.021, 0.026), 0.008, escuro, sobr, 1)
        q.placa([(-0.014, 0.017), (0.02, 0.013), (0.028, -0.006), (0.02, -0.016), (-0.014, -0.014)], 0.01, 'MetalLight', olha((side * 1, 0, 0.12)), (side * 0.092, 0.028, 0.0), 0.002)
        q.faixa(curva([(side * 0.09, 0.028, 0.006), (side * 0.104, 0.06, -0.012), (side * 0.07, 0.13, -0.03), (side * 0.024, 0.176, -0.026)], 7), 0.024, 0.007, escuro, lambda v, s=side: np.array((s, 0.5, 0.1)))
    q.faixa(curva([(0, 0.112, 0.045), (0, 0.142, 0.02), (0, 0.176, -0.022)], 5), 0.03, 0.008, escuro, (0, 0.6, 1))
    f = np.array((0.078, -0.052, 0.028))
    w = unit(np.array((0.8, -0.28, 0.5)))
    q.torno(f, w, ((0.03, -0.01), (0.03, 0.01), (0.026, 0.012), (0.026, 0.018), (0.043, 0.02), (0.046, 0.024), (0.046, 0.036), (0.046, 0.05), (0.046, 0.064), (0.042, 0.069), (0.032, 0.0695), (0.03, 0.064)), 'ClothOlive', 14, 40, ['MetalDark', 'MetalDark', 'MetalDark', 'OliveLight', 'OliveLight', 'OliveLight', 'Hazard', 'OliveLight', 'OliveLight', 'OliveLight', 'MetalDark'])
    frente = olha(w)
    for k in range(6): q.placa(oval(0.0052, 0.0052, 6), 0.004, 'Black', frente, f + w * 0.0655 + frente @ np.array((math.sin(math.tau * k / 6) * 0.018, math.cos(math.tau * k / 6) * 0.018, 0)), 0.001)
    q.points = q.points * 1.16
    centro = np.array((0.15, 0.735, -0.262))
    q.giro(olha((0.3, 0.03, -1)) @ euler(0, 0, 6), (0, 0, 0), centro)
    p.join(q)
    n = unit(np.array((0.3, 0, -1)))
    alto = np.array((0.15, 0.95, -0.198))
    p.faixa(curva([alto + (0, 0.012, 0.01), alto + (0.002, -0.004, -0.012), alto + (0.0, -0.03, -0.016), centro + (-0.012, 0.196, -0.01)], 6), 0.044, 0.012, 'Leather', n)
    p.bloco(alto + (0, -0.006, 0.004), (0.062, 0.05, 0.026), 0.007, escuro, olha(n), 1)
    p.aro(centro + (-0.012, 0.19, -0.008), olha(n), 0.027, 0.018, 0.0055, 'MetalLight', 10, 5, 4)
    return p


def polvo():
    p = Peca()
    pele, ventosa, mancha = 'CharTongue', 'PlasterPeach', 'ClothRed'
    c = np.array((0, 0.868, -0.315))
    clay = Clay(0.0098)
    clay.crisp = 0.03
    clay.ball(c + (0.012, 0.022, -0.012), (0.128, 0.098, 0.105), k=0.03, rot=euler(0, 0, -7))
    clay.ball(c + (0, -0.05, 0.03), (0.098, 0.055, 0.085), k=0.04)
    for side in (-1, 1):
        for y, z in ((0.045, 0.085), (0.0, 0.09), (-0.05, 0.075)): clay.cone(c + (side * 0.05, y - 0.02, 0.05), c + (side * 0.13, y, z), 0.04, 0.026, k=0.03)
    clay.paint(mancha, inside(brush(c + (0.075, 0.1, -0.05), (0.022, 0.018, 0.022)), brush(c + (0.035, 0.122, -0.02), (0.014, 0.012, 0.014))))
    p.massa(clay, 360, pele)
    for side in (-1, 1):
        n = unit(np.array((side * 0.28, 0.05, -1)))
        quadro = olha(n)
        olho = c + (side * 0.052, 0.018, -0.108)
        p.bola(olho, (0.036, 0.042, 0.022), 'White', quadro, 6, 11)
        p.placa(oval(0.0268, 0.0332, 14), 0.01, 'Black', quadro, olho + n * 0.0155 + (-side * 0.003, -0.002, 0), 0.0025, smooth=70, dome=0.0045)
        p.bola(olho + quadro @ np.array((-0.0085, 0.0125, 0.0225)), (0.009, 0.01, 0.0045), 'White', quadro, 4, 7)
        p.bola(olho + quadro @ np.array((0.0085, -0.014, 0.022)), (0.005, 0.005, 0.0035), 'White', quadro, 3, 5)
        spot, normal = gruda(clay, [c + (side * 0.092, -0.028, -0.1)], -0.002)
        p.bola(spot[0], (0.019, 0.0115, 0.006), 'CharBlush', olha(normal[0]), 5, 8)
    spot, normal = gruda(clay, [c + (0, -0.03, -0.13)], 0.0)
    p.bola(spot[0], (0.0165, 0.0135, 0.0085), 'CharMouth', olha(normal[0]), 5, 9)
    p.bola(spot[0] + normal[0] * 0.0055 + (0, -0.006, 0), (0.01, 0.006, 0.005), 'ClothPink', olha(normal[0]), 4, 7)
    spot, normal = gruda(clay, [c + (-0.07, 0.115, -0.05)], 0.004)
    quadro = olha(normal[0]) @ euler(0, 0, 18)
    p.placa(estrela(0.05, 5, 0.5), 0.02, 'Gold', quadro, spot[0], 0.007, None, 'BlossomYellowDark', 50, 0.009)

    def tentaculo(path, count, fim, r0, r1, out, copos=6, first=0.2):
        fio = np.concatenate([curva(path, count), np.asarray(fim, float)])
        along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(fio, axis=0), axis=1))])
        raios = r0 + (r1 - r0) * (along / along[-1]) ** 1.1
        p.cano(fio, list(raios), pele, 5, 80)
        for k in range(copos):
            s = along[-1] * (first + (0.95 - first) * k / (copos - 1))
            j = min(len(fio) - 2, int(np.searchsorted(along, s, side='right')) - 1)
            t = unit(fio[j + 1] - fio[j])
            spot = fio[j] + t * (s - along[j])
            o = out(spot) if callable(out) else np.asarray(out, float)
            o = unit(o - t * (o @ t))
            r = float(np.interp(s, along, raios))
            quadro = olha(o)
            aro_ = [spot + o * r * h + quadro @ np.array((math.cos(math.tau * q / 5) * r * w, math.sin(math.tau * q / 5) * r * w, 0)) for w, h in ((0.6, 0.7), (0.48, 1.12)) for q in range(5)]
            p.solido(aro_ + [spot + o * r * 0.98], [f for q in range(5) for f in ((q, (q + 1) % 5, (q + 1) % 5 + 5), (q, (q + 1) % 5 + 5, q + 5), (q + 5, (q + 1) % 5 + 5, 10))], ventosa, 40)
    baixo = lambda q: unit(np.array((q[0], 0, q[2]))) * 0.62 + np.array((0, -0.78, 0))
    for side in (-1, 1):
        def roda_(a, y, g=0.016): return anel(side * a, y, 0.25 + g, 0.203 + g + 0.006, 0.186 + g + 0.008)
        def lado(a): return unit(roda_(a - 0.05, 0) - roda_(a, 0))
        fim = roda_(0.95, 0.965)
        tentaculo([c + (side * 0.055, 0.04, 0.035), c + (side * 0.105, 0.075, 0.075), roda_(2.5, 0.968, 0.026), roda_(2.0, 0.982, 0.022), roda_(1.55, 0.984, 0.021), roda_(1.2, 0.972), fim], 10, espiral(fim, lado(0.95), (0, 1, 0), 0.023, 0.95, 7, 0.7), 0.03, 0.008, baixo, 5, 0.25)
        metade = [np.array((side * 16 * math.sin(t) ** 3 * 0.0047 + side * 0.006, 0.952 + (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) * 0.0046, 0.252)) for t in np.linspace(2.75, 0.32, 10)]
        tentaculo([c + (side * 0.055, 0.0, 0.035), c + (side * 0.115, 0.03, 0.08), roda_(2.45, 0.93, 0.026), roda_(2.0, 0.937, 0.022), roda_(1.55, 0.937, 0.022), roda_(1.1, 0.93, 0.022), roda_(0.75, 0.915, 0.026), roda_(0.42, 0.893, 0.03), np.array((side * 0.03, 0.879, 0.25))], 12, metade, 0.031, 0.0115, baixo, 7, 0.22)
        fim = roda_(1.3, 0.898, 0.022)
        tentaculo([c + (side * 0.05, -0.05, 0.025), c + (side * 0.115, -0.012, 0.075), roda_(2.4, 0.885, 0.03), roda_(1.95, 0.89, 0.024), roda_(1.6, 0.896, 0.022), fim], 9, espiral(fim, lado(1.3), (0, -1, 0), 0.025, 0.95, 7, 0.7), 0.028, 0.008, baixo, 4, 0.28)
        fim = np.array((side * 0.2, 0.705, -0.325))
        tentaculo([c + (side * 0.05, -0.075, 0.0), c + (side * 0.085, -0.125, -0.01), (side * 0.135, 0.7, -0.33), fim], 8, espiral(fim, (side * 1, 0.35, 0), (-side * 0.35, 1, 0), 0.032, 1.0, 9, 0.75), 0.031, 0.008, (0, -0.2, -1), 6, 0.22)
    return p


def lanterna():
    p = Peca()
    ferro, luz = 'MetalDark', 'LichGlow'
    q = Peca()
    q.torno((0, -0.105, 0), (0, 1, 0), ((0.044, 0), (0.066, 0.004), (0.07, 0.014), (0.07, 0.022), (0.056, 0.032)), ferro, 6, 30)
    q.torno((0, -0.08, 0), (0, 1, 0), ((0.043, 0), (0.049, 0.02), (0.049, 0.11), (0.042, 0.13)), luz, 10, 60, [luz, 'Crystal', luz])
    q.torno((0, 0.048, 0), (0, 1, 0), ((0.082, 0), (0.084, 0.008), (0.062, 0.03), (0.032, 0.058), (0.022, 0.062), (0.025, 0.07), (0.025, 0.08), (0.014, 0.09)), ferro, 6, 30, [ferro, 'MetalPlateDark', 'MetalPlateDark', ferro, 'Brass', 'Brass', 'Brass'])
    for k in range(6):
        a = math.tau * (k + 0.5) / 6
        d = np.array((math.cos(a), 0, math.sin(a)))
        q.cano([d * 0.061 + (0, -0.078, 0), d * 0.063 + (0, -0.02, 0), d * 0.067 + (0, 0.052, 0)], 0.0062, ferro, 5, 40)
        q.spike(d * 0.08 + (0, 0.052, 0), d * 0.1 + (0, 0.078, 0), 0.0095, 'Brass', 'corpo', 5, (0, -0.004, 0), 50, False, 2)
    for y in (-0.03,): q.aro((0, y, 0), olha((0, 1, 0)), 0.061, 0.061, 0.0042, ferro, 12, 4)
    q.aro((0, 0.158, 0), np.eye(3), 0.024, 0.026, 0.0052, 'Brass', 12, 5)
    q.points = q.points * 1.14
    centro = np.array((-0.182, 0.7, -0.285))
    q.giro(euler(4, 14, 5), (0, 0, 0), centro)
    p.join(q)
    topo = centro + euler(4, 14, 5) @ np.array((0, 0.158 * 1.14 + 0.02, 0))
    alto = np.array((-0.178, 0.93, -0.183))
    corrente(p, [topo, alto + (0, -0.02, -0.012)], 3, 0.0165, 0.0045, 'MetalLight', (0, 0, -1), ['SteelGrayLight', 'MetalLight'])
    n = unit(np.array((-0.4, 0, -1)))
    p.faixa([alto + (0, 0.032, 0.0), alto + (0, 0.004, 0) + n * 0.008, alto + (0, -0.026, 0) + n * 0.006], 0.05, 0.014, 'CharLeatherDark', n)
    p.bola(alto + (0, 0.006, 0) + n * 0.017, (0.009, 0.009, 0.006), 'Brass', None, 4, 7)
    g = Peca()
    clay = Clay(0.0082)
    clay.crisp = 0.026
    cabeca = np.array((0.045, 0.875, -0.4))
    rabo = curva([centro + (0.012, -0.01, -0.05), centro + (0.05, -0.05, -0.098), centro + (0.13, -0.045, -0.12), (0.022, 0.7, -0.395), (0.055, 0.775, -0.39), cabeca + (0, -0.03, 0)], 15)
    raios = np.interp(np.linspace(0, 1, 15), [0, 0.15, 0.4, 0.65, 0.85, 1], [0.012, 0.02, 0.026, 0.04, 0.066, 0.08])
    for i in range(14): clay.cone(rabo[i], rabo[i + 1], raios[i], raios[i + 1], k=0.012)
    clay.ball(cabeca + (0, 0.012, 0), (0.09, 0.086, 0.076), k=0.02)
    clay.cone(cabeca + (0.005, 0.085, 0.0), cabeca + (0.04, 0.122, 0.004), 0.022, 0.006, k=0.03)
    for side in (-1, 1): clay.chain([cabeca + (side * 0.062, -0.045, -0.012), cabeca + (side * 0.108, -0.035, -0.042), cabeca + (side * 0.128, 0.004, -0.052)], [0.022, 0.019, 0.021], k=0.012)
    clay.paint(luz, lambda v: 0.03 - (v[:, 0] + 0.075) - (v[:, 1] - 0.655) * 0.55 + 0.012 * np.sin(v[:, 1] * 120))
    clay.paint('GhostBlue', lambda v: 0.735 - v[:, 1] + 0.012 * np.sin(v[:, 0] * 90))
    clay.paint('CharMouth', inside(brush(cabeca + (0, -0.022, -0.085), (0.026, 0.023, 0.03))))
    g.massa(clay, 900, 'White')
    for side in (-1, 1):
        spot, normal = gruda(clay, [cabeca + (side * 0.035, 0.028, -0.1)], 0.0)
        quadro = olha(normal[0])
        g.bola(spot[0], (0.0165, 0.0235, 0.0085), 'Black', quadro, 7, 10)
        g.bola(spot[0] + quadro @ np.array((-0.004, 0.009, 0.0078)), (0.0055, 0.0065, 0.003), 'White', quadro, 4, 6)
        spot, normal = gruda(clay, [cabeca + (side * 0.062, -0.004, -0.09)], -0.001)
        g.bola(spot[0], (0.0135, 0.0085, 0.005), 'CharBlush', olha(normal[0]), 4, 7)
    spot, normal = gruda(clay, [cabeca + (0, -0.03, -0.1)], 0.0)
    g.cano(curva([spot[0] + (0, -0.002, 0.006), spot[0] + (0.002, -0.016, -0.012), spot[0] + (0.006, -0.036, -0.013)], 5), [(0.011, 0.006), (0.0125, 0.006), (0.013, 0.006), (0.012, 0.0055), (0.006, 0.003)], 'CharTongue', 7, 80, (0, 0, 1))
    p.join(g)
    return p


arcoiris = (('Red', 'CharStar'), ('Fire', 'AirlinerOrange'), ('Gold', 'BlossomYellowDark'), ('LeafLight', 'LeafMid'), ('LightBlade', 'SlimeDark'), ('Magic', 'LichPurple'), ('BossLight', 'BossDark'))


def giz(p, base, way, size, radius, tom, worn=1.0, lados=6):
    claro, papel_ = tom
    r, h, ponta = radius, size * 0.78, 0.26 * size * worn
    p.torno(base, way, ((r, 0), (r, h * 0.18), (r, h * 0.25), (r, h * 0.86), (r * 0.85, h * 0.88), (r * 0.8, h), (r * 0.28, h + ponta)), claro, lados, 40, [papel_, 'Black', papel_, 'Black', claro, claro])


def municao():
    p = Peca()
    y0 = 0.945
    cinto(p, 'ClothOlive', y0, 0.062, 0.012, 'OliveDark', 26, 0.012)
    gastos = (1.0, 0.55, 1.0, 1.0, 0.7, 1.0, 0.4, 1.0, 1.0)
    angulos = [a for a in passo(24, 0, math.pi) if 0.34 < abs(a) < 2.72]
    for k, a in enumerate(angulos):
        n = fora(a)
        frente = abs(a) < 1.15
        size = (0.134 if frente else 0.158) * (0.94 + 0.06 * math.sin(k * 2.4))
        worn = gastos[k % 9]
        c = volta(a, y0, 0.012) + n * 0.0205
        giz(p, c + (0, -0.056 if frente else -0.078, 0), unit(np.array((0, 1, 0)) + n * 0.03), size, 0.0205, arcoiris[k % 7], worn)
        t = np.cross((0, 1, 0), n)
        p.ficha(c + n * 0.0175, (0.046, 0.026, 0.008), 'OliveLight', marco(n), 0.003)
    c = volta(0, y0, 0.012) + (0, 0, 0.012)
    p.bloco(c, (0.112, 0.082, 0.02), 0.008, 'OliveDark', None, 1)
    p.placa(oval(0.046, 0.033, 16, 5), 0.006, 'Paper', None, c + (0, 0, 0.011), 0.001, smooth=30)
    e = c + (0, 0, 0.0155)
    p.aro(e + (0.0, 0.0, 0), np.eye(3), 0.017, 0.0165, 0.0021, 'Red', 12, 4)
    for k in range(8):
        a = math.tau * k / 8 + 0.2
        d = np.array((math.sin(a), math.cos(a), 0))
        p.cano([e + d * 0.0205, e + d * (0.029 if k % 2 else 0.026)], 0.0019, 'Fire', 4)
    for s in (-1, 1): p.bola(e + (s * 0.006, 0.004, 0), (0.0022, 0.0034, 0.0016), 'LightBlade', None, 3, 5)
    p.cano(curva([e + (-0.0085, -0.004, 0), e + (0, -0.0095, 0), e + (0.0085, -0.004, 0)], 5), 0.0019, 'LightBlade', 4)
    q = Peca()
    w, h, d = 0.21, 0.13, 0.1
    q.bloco((0, 0, 0), (w, h, d), 0.008, 'OliveDark', None, 1)
    for y in (-0.045, 0.052): q.bloco((0, y, 0), (w + 0.008, 0.013, d + 0.008), 0.004, 'ClothOlive', None, 1)
    q.placa(estrela(0.036, 5, 0.45), 0.004, 'Gold', None, (0.052, 0.002, d / 2 + 0.002), 0.0008, smooth=20)
    for k, (x, tom) in enumerate(((-0.075, 'Red'), (-0.055, 'Gold'), (-0.035, 'LightBlade'))): q.cano(curva([(x - 0.006, -0.028, d / 2 + 0.002), (x + 0.007, -0.01, d / 2 + 0.002), (x - 0.007, 0.008, d / 2 + 0.002), (x + 0.006, 0.03, d / 2 + 0.002)], 7), 0.0042, tom, 4, 60)
    q.bloco((0, h / 2 + 0.036, d / 2 - 0.13), (w + 0.006, 0.09, 0.012), 0.005, 'ClothOlive', euler(-14, 0, 0), 1)
    for k, (x, z, lean, turn, tam) in enumerate(((-0.078, 0.012, -0.22, 0.2, 0.15), (-0.045, -0.012, -0.06, -0.1, 0.17), (-0.012, 0.016, 0.1, 0.25, 0.145), (0.024, -0.01, 0.02, 0.0, 0.172), (0.06, 0.014, 0.2, 0.2, 0.15), (0.086, -0.012, 0.34, -0.05, 0.14))): giz(q, (x, h / 2 - 0.085, z), unit(np.array((lean, 1, turn * 0.5))), tam, 0.021, arcoiris[(k * 3 + 1) % 7])
    for s in (-1, 1): q.aro((s * (w / 2 + 0.004), 0.012, 0), olha((1, 0, 0)), 0.024, 0.016, 0.0044, 'MetalLight', 10, 4, 3)
    q.points = q.points * np.array((1.05, 1, 1))
    q.giro(olha((0, 0, -1)) @ euler(0, 0, 0), (0, 0, 0), (0, 0.868, -0.262))
    p.join(q)
    for x in (-0.07, 0.07): p.faixa(curva([(x, 0.972, -0.2), (x, 0.978, -0.212), (x, 0.93, -0.214), (x, 0.87, -0.212)], 5), 0.03, 0.008, 'CharCanvas', (0, 0.1, -1))
    return p


def tutu():
    p = Peca()
    colunas, ondas = 45, 9

    def saia(y0, frente, meio, tras, largo, adiante, atras, tone, back, alto, cai):
        rows = [[], [], [], []]
        for j in range(colunas + 1):
            a = math.tau * j / colunas
            s, c = math.sin(a), math.cos(a)
            x, z = math.copysign(abs(s) ** 0.86, s), math.copysign(abs(c) ** 0.86, c)
            solta = (0.5 if c > 0 else 1) * (1 if abs(s) < 0.8 else 0.5)
            crista = math.cos(j * math.tau * ondas / colunas)
            borda = np.array((x * largo, 0, z * (adiante if z > 0 else atras) * (1 + 0.05 * crista * solta)))
            y1 = meio + (frente - meio) * max(0, c) ** 1.2 + (tras - meio) * max(0, -c) ** 1.2 + crista * alto * solta
            dentro = volta(a, 0, 0.004)
            for i, t in enumerate((0, 0.5, 0.86, 1)):
                q = dentro + (borda - dentro) * t ** 0.85
                rows[i].append((q[0], y0 + (y1 - y0) * t ** cai, q[2]))
        p.manto(np.asarray(rows, float), lambda i, j: True, 0.006, lambda i, j: 'CharLace' if i == 2 else tone, back, 80)
    saia(0.905, 0.884, 0.835, 0.705, 0.308, 0.385, 0.475, 'ClothPink', 'BossDark', 0.017, 0.95)
    saia(0.942, 0.916, 0.884, 0.812, 0.303, 0.345, 0.4, 'BossLight', 'ClothPink', 0.016, 1.05)
    saia(0.968, 0.948, 0.93, 0.9, 0.296, 0.305, 0.325, 'CharBlush', 'BossLight', 0.014, 1.3)
    cinto(p, 'BossDark', 0.968, 0.05, 0.014, 'BossLight', 24, 0.014)
    for a in (0.42, 0.85, 1.3, 1.75, 2.2):
        for s in (-1, 1): p.bola(volta(s * a, 0.968) + fora(s * a) * 0.0095, 0.0085, 'White', None, 3, 5)
    c = np.array((0, 0.955, -0.242))
    for side in (-1, 1):
        rows = []
        for u, h, d in ((0.0, 0.3, 0.4), (0.35, 0.66, 0.8), (0.8, 1.05, 1.0), (1.0, 0.85, 0.5), (0.86, 0.5, 0.25)):
            rows.append([c + np.array((side * u * 0.148, math.cos(k) * 0.06 * h + u * 0.012, -(0.022 + math.sin(k) * 0.032 * d))) for k in (math.tau * (s + 0.5) / 9 for s in range(9))])
        p.grade(rows, 'BossDark', True, True, 60, ['BossDark', 'BossDark', 'BossDark', 'Velvet'])
        ponta = [[c + np.array((side * (0.02 + 0.055 * t + (k - 0.5) * 0.05 * (0.6 + t)), -0.02 - 0.15 * t - (0.022 * abs(k - 0.5) * 2 if t == 1 else 0), -0.03 - 0.115 * math.sin(t * 1.5) - 0.012 * math.cos((k - 0.5) * 3))) for k in (0, 0.5, 1)] for t in (0, 0.33, 0.66, 1)]
        p.manto(np.asarray(ponta), lambda i, j: True, 0.006, 'BossDark', 'Velvet', 70)
    p.almofada(c + (0, 0, -0.03), (0.054, 0.066, 0.054), 'BossDark', None, 9, 6)
    p.placa(coracao(0.0225, 14), 0.012, 'Gold', olha((0, 0.1, -1)), c + (0, 0, -0.058), 0.003, smooth=60, dome=0.004)
    p.placa(coracao(0.024, 14), 0.014, 'Gold', None, volta(0, 0.968) + (0, 0, 0.012), 0.004, smooth=60, dome=0.004)
    return p


pecas2 = {11: gato, 12: dragao, 13: campeao, 14: laco, 15: corda, 16: mascara, 17: polvo, 18: lanterna, 19: municao, 20: tutu}


def choque(label, piece, stances=('para', 'corre', 'agacha', 'arma'), shape='normal'):
    wear = [k for k in boneco.outfit(shirt=1, hair=1) if k[0] in ('Body', 'Shirt', 'Pants')]
    spots = boneco.vestida(piece.points, shape, boneco.hips)
    for stance in stances:
        where = boneco.pose(stance)
        moved = boneco.carried(spots, where, boneco.hips)
        text = []
        for (group, _), points, faces in boneco.solid(wear, shape, stance):
            tree = BVHTree.FromPolygons([tuple(q) for q in points], [tuple(int(i) for i in f) for f in faces])
            deep = []
            for k, q in enumerate(moved):
                spot, normal, _, far = tree.find_nearest(Vector(q), 0.08)
                if spot is None or (Vector(q) - spot).dot(normal) >= 0 or far < 0.006: continue
                deep.append((far, k))
            if deep:
                far, k = max(deep)
                mid = piece.points[[d[1] for d in deep]].mean(axis=0)
                text.append('%s %d fundo %.3f em (%.2f %.2f %.2f) meio (%.2f %.2f %.2f)' % (group, len(deep), far, *piece.points[k], *mid))
        print('   ', label, shape, stance, ' | '.join(text) or 'livre')


def faz():
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    options = dict(a.split('=', 1) for a in args if '=' in a)
    wanted = [int(n) for n in options['so'].split(',')] if 'so' in options else list(pecas2)
    reset()
    made = []
    for number in wanted:
        try: piece = pecas2[number]()
        except Exception:
            import traceback
            print('FALHOU', number, traceback.format_exc()[-700:])
            continue
        label = 'cintura_%02d' % number
        confere(label, piece)
        made.append((label, piece))
        if 'choque' in args: choque(label, piece)
        if 'grava' in args: grava(label, piece)
    if 'sem' in args: return
    names = options.get('vistas', 'costas,tres,lado,quina').split(',')
    wear = boneco.outfit(shirt=int(options.get('camisa', 1)), vest=int(options['colete']) if 'colete' in options else None, hair=int(options.get('cabelo', 1)))
    folha(made, names, boneco.hips, os.path.join(root, 'shots/m', options.get('pasta', 'cintura2')), options.get('corpo', 'normal'), wear, int(options.get('largura', 420)), int(options.get('altura', 560)))


if __name__ == '__main__': faz()
