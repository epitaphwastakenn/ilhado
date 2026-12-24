from DEADZONE_base import *
import sys


def camadas(k, g, v):
    molde = sys.modules.get('ZM_molde')
    if molde:
        k = k or molde.alvo['k']
        g = g or molde.alvo['g']
        v = v or molde.alvo['v']
    if k is None: raise ValueError('passe k= (Kit da peça) ou chame ZM_molde.usar antes')
    return k, g or k, v or k


class junto:
    def __init__(self, camada, k, x, y, z, yaw):
        self.lista = []
        for c in camada:
            if c not in self.lista: self.lista.append(c)
        self.base, self.lugar = k.m, at(x, y, z, yaw)

    def __enter__(self):
        for c in self.lista: c.stack.append(self.base @ self.lugar)

    def __exit__(self, *_):
        for c in self.lista: c.stack.pop()


def fita(k, linha, larguras, cor, grosso=0.006, nervura=None):
    pts = [Vector(p) for p in linha]
    filas = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(0, i - 1)]).normalized()
        lado = Vector((1, 0, 0))
        n = d.cross(lado).normalized() * grosso / 2
        w = lado * larguras[i] / 2
        filas.append([tuple(p - w - n), tuple(p + w - n), tuple(p + w + n), tuple(p - w + n)])
    k.rings(filas, cor, (True, True))


def gravata(x, y, z, yaw, seed=0, k=None, g=None, v=None, raio=0.03, cor='Black'):
    k, g, v = camadas(k, g, v)
    r = raio + 0.007
    with junto((k,), k, x, y, z, yaw):
        def volta(desvio, frente, tras, larga, ponta):
            linha, larg = [], []
            n = 7
            for i in range(n):
                t = i / (n - 1)
                linha.append((desvio + 0.012 * math.sin(t * 4 + seed), -tras * (1 - t), -r - 0.006 * math.sin((1 - t) * 5)))
                larg.append(0.036 + 0.018 * (1 - t))
            for i in range(1, 8):
                a = math.pi * i / 8
                linha.append((desvio, math.sin(a) * r, -math.cos(a) * r))
                larg.append(0.037)
            for i in range(n + 2):
                t = i / (n + 1)
                linha.append((desvio + 0.02 * math.sin(t * 3 + seed), -frente * t, r + 0.008 * math.sin(t * 5)))
                larg.append(0.037 + (larga - 0.037) * t)
            fita(k, linha, larg, cor)
            fim = linha[-1]
            for lado, fx in ((1, 0.0),):
                k.rings([[(fim[0] - larga / 2, fim[1] + 0.001, fim[2] + s * 0.003), (fim[0] + larga / 2, fim[1] + 0.001, fim[2] + s * 0.003), (fim[0], fim[1] - ponta, fim[2] + s * 0.003)] for s in (-1, 1)], cor)
            ini = linha[0]
            w = larg[0]
            k.rings([[(ini[0] - w / 2, ini[1] + 0.001, ini[2] + s * 0.003), (ini[0] + w / 2, ini[1] + 0.001, ini[2] + s * 0.003), (ini[0], ini[1] - 0.026, ini[2] + s * 0.003)] for s in (-1, 1)], cor)
        volta(0.0, 0.56, 0.4, 0.09, 0.05)
    return (0.1, 0.1)


def relogio_pulso(x, y, z, yaw, seed=0, k=None, g=None, v=None):
    k, g, v = camadas(k, g, v)
    with junto((k,), k, x, y, z, yaw):
        k.tube((0, 0.003, 0), (0, 0.0135, 0), 0.0255, 0.0265, 24, 'SteelGrayLight')
        k.tube((0, 0.0134, 0), (0, 0.0152, 0), 0.0265, 0.0245, 24, 'SteelGrayDark')
        k.tube((0, 0.015, 0), (0, 0.0158, 0), 0.0225, None, 24, 'CharLace')
        for i in range(12):
            a = math.tau * i / 12
            with k.frame(math.sin(a) * 0.0192, 0.0166, math.cos(a) * 0.0192, math.degrees(a)): k.box((0, 0, 0), (0.0012 if i % 3 else 0.0022, 0.0012, 0.0042 if i % 3 else 0.0058), 'Black')
        for horas, comprido, largo, alto in ((3.2 / 12, 0.0115, 0.0026, 0.0174), (12 / 60, 0.0172, 0.0018, 0.0184)):
            with k.frame(0, alto, 0, 360 * horas): k.box((0, 0, comprido / 2 - 0.0025), (largo, 0.0008, comprido + 0.005), 'Black')
        k.tube((0, 0.0172, 0), (0, 0.0196, 0), 0.0018, None, 8, 'HullRed')
        k.tube((0.0255, 0.0085, 0), (0.0312, 0.0085, 0), 0.0032, None, 8, 'SteelGrayLight')
        for s in (-1, 1):
            for q in (-1, 1): k.box((q * 0.0125, 0.008, s * 0.0275), (0.0045, 0.0065, 0.011), 'SteelGrayLight', bevel=0.0012)
            linha = [(0, 0.008, s * 0.029), (0, 0.0066, s * 0.045), (0, 0.0045, s * 0.066), (0, 0.0035, s * 0.092), (0.004, 0.0035, s * (0.112 if s > 0 else 0.124))]
            fita(k, linha, [0.0195, 0.019, 0.018, 0.0172, 0.0165], 'CharLeatherDark', 0.003)
        for i in range(4): k.tube((0.0015, 0.0045, -0.078 - i * 0.011), (0.0015, 0.0056, -0.078 - i * 0.011), 0.0016, None, 6, 'Black')
        k.path([(-0.0125, 0.0045, 0.1125), (-0.0125, 0.0045, 0.122), (0.0165, 0.0045, 0.122), (0.0165, 0.0045, 0.1125)], 0.0015, 5, 'SteelGrayLight')
    return (0.07, 0.26)


def porta_guarda_chuva(x, y, z, yaw, seed=0, k=None, g=None, v=None, molhado=True):
    k, g, v = camadas(k, g, v)
    n = 20
    with junto((k, v), k, x, y, z, yaw):
        def aro(h, r0, r1, alto, cor):
            k.rings([[(math.cos(math.tau * i / n) * r, hh, math.sin(math.tau * i / n) * r) for i in range(n)] for hh, r in ((h, r0), (h, r1), (h + alto, r1), (h + alto, r0), (h, r0))], cor, (False, False), True)
        k.tube((0, 0.02, 0), (0, 0.035, 0), 0.128, None, n, 'BrassDark')
        k.tube((0, 0.0, 0), (0, 0.022, 0), 0.15, 0.142, n, 'Brass')
        aro(0.03, 0.128, 0.142, 0.05, 'BrassDark')
        aro(0.3, 0.128, 0.139, 0.02, 'Brass')
        aro(0.56, 0.126, 0.146, 0.026, 'Brass')
        for i in range(10):
            a = math.tau * i / 10
            k.tube((math.cos(a) * 0.1335, 0.07, math.sin(a) * 0.1335), (math.cos(a) * 0.1335, 0.565, math.sin(a) * 0.1335), 0.006, None, 6, 'BrassDark')
        if molhado:
            rng = random.Random(seed + 3)
            pts = [(math.cos(math.tau * i / 22) * 0.36 * (0.72 + 0.28 * math.sin(i * 1.7 + seed) ** 2 + rng.uniform(0, 0.12)), math.sin(math.tau * i / 22) * 0.3 * (0.76 + 0.24 * math.cos(i * 1.1) ** 2)) for i in range(22)]
            v.rise(v.rings([[(a * 1.03 + 0.06, 0.004, b * 1.03 + 0.04) for a, b in pts], [(a + 0.06, 0.007, b + 0.04) for a, b in pts]], 'Glass', (False, False)))
            v.face([(a + 0.06, 0.007, b + 0.04) for a, b in pts][::-1], 'Glass')
            for i in range(5):
                a, d = rng.uniform(0, math.tau), rng.uniform(0.46, 0.62)
                q = rng.uniform(0.014, 0.03)
                v.face([(math.cos(a) * d + 0.06 + math.cos(math.tau * j / 9) * q, 0.006, math.sin(a) * d * 0.85 + math.sin(math.tau * j / 9) * q) for j in range(9)][::-1], 'Glass')
        k.solid(k.m, [(math.cos(math.tau * i / 8) * 0.15, h, math.sin(math.tau * i / 8) * 0.15) for i in range(8) for h in (0, 0.58)])
    return (0.3, 0.3)


def caneta_molhada(x, y, z, yaw, seed=0, k=None, g=None, v=None):
    k, g, v = camadas(k, g, v)
    with junto((k,), k, x, y, z, yaw):
        k.tube((0, 0.0065, -0.042), (0, 0.0065, 0.075), 0.0062, 0.0055, 12, 'Black')
        k.tube((0, 0.0065, -0.045), (0, 0.0065, -0.041), 0.0068, None, 12, 'Brass')
        k.tube((0, 0.0065, -0.064), (0, 0.0065, -0.045), 0.0046, 0.0055, 10, 'Black')
        k.hull([(-0.0036, 0.0085, -0.064), (0.0036, 0.0085, -0.064), (0, 0.0052, -0.083), (-0.0028, 0.005, -0.064), (0.0028, 0.005, -0.064)], 'Brass')
        k.face([(math.cos(math.tau * i / 12) * (0.009 + 0.002 * math.sin(i * 2.4)), 0.0015, -0.09 + math.sin(math.tau * i / 12) * (0.008 + 0.002 * math.cos(i * 1.9))) for i in range(12)][::-1], 'Black')
    return (0.03, 0.18)


def jaleco_gancho(x, y, z, yaw, seed=0, k=None, g=None, v=None, cor='LabWhite'):
    k, g, v = camadas(k, g, v)
    rng = random.Random(seed)
    with junto((k,), k, x, y, z, yaw):
        k.box((0, 0.02, 0.012), (0.07, 0.12, 0.022), 'MetalPlateDark', bevel=0.006)
        k.path([(0, 0.0, 0.022), (0, -0.03, 0.055), (0, -0.02, 0.085), (0, 0.012, 0.092)], 0.007, 8, 'SteelGrayLight')
        n = 20
        abre = rng.uniform(-0.012, 0.012)
        niveis = [(-0.035, 0.045, 0.03, 0.0), (-0.07, 0.1, 0.045, 0.0), (-0.12, 0.185, 0.06, 0.05), (-0.22, 0.2, 0.072, 0.3), (-0.45, 0.19, 0.08, 0.6), (-0.7, 0.205, 0.088, 0.9), (-0.95, 0.225, 0.095, 1.0), (-1.04, 0.23, 0.098, 1.0)]
        filas = []
        for h, rx, rz, dobra in niveis:
            fila = []
            for i in range(n):
                a = math.tau * i / n
                prega = 1 + 0.1 * dobra * math.sin(a * 6 + seed) + 0.05 * dobra * math.sin(a * 9 + 2)
                fila.append((math.cos(a) * rx * prega + abre * dobra, h, 0.022 + rz + math.sin(a) * rz * prega))
            filas.append(fila)
        frente = {n // 4 - 1, n // 4}
        k.rings(filas, cor, (True, True), True)
        def pele(x, h, sobra=0.0):
            for (h0, a0, b0, d0), (h1, a1, b1, d1) in zip(niveis, niveis[1:]):
                if h1 <= h <= h0:
                    t = (h0 - h) / (h0 - h1)
                    rx, rz, dobra = a0 + (a1 - a0) * t, b0 + (b1 - b0) * t, d0 + (d1 - d0) * t
                    u = max(-0.98, min(0.98, (x - abre * dobra) / rx))
                    seno = math.sqrt(1 - u * u)
                    a = math.atan2(seno, u)
                    prega = 1 + 0.1 * dobra * math.sin(a * 6 + seed) + 0.05 * dobra * math.sin(a * 9 + 2)
                    return (x, h, 0.022 + rz + seno * rz * prega + sobra)
            return (x, h, 0.2 + sobra)

        def retalho(pontos, tom, baixo=-0.004, alto=0.008): k.rings([[pele(a, h, s) for a, h in pontos] for s in (baixo, alto)], tom)

        retalho([(-0.052, -0.09), (0.052, -0.09), (0.048, -0.13), (0.003, -0.33), (-0.003, -0.33), (-0.048, -0.13)], 'WinterShade', -0.006, 0.003)
        for i in range(4):
            a, b, c = pele(0.006, -0.37 - i * 0.15)
            k.tube((a, b, c - 0.004), (a, b, c + 0.005), 0.0105, None, 10, 'SteelGrayLight')
        for s in (-1, 1):
            k.path([(s * 0.12, -0.145, 0.086), (s * 0.175, -0.168, 0.086), (s * 0.217, -0.25, 0.086), (s * 0.24, -0.45, 0.092), (s * 0.238, -0.66, 0.11)], [0.034, 0.05, 0.053, 0.05, 0.046], 10, cor)
            k.tube((s * 0.238, -0.655, 0.11), (s * 0.2375, -0.672, 0.111), 0.05, None, 10, 'WinterShade')
            retalho([(s * 0.004, -0.345), (s * 0.05, -0.245), (s * 0.094, -0.215), (s * 0.082, -0.175), (s * 0.108, -0.165), (s * 0.075, -0.085), (s * 0.05, -0.085), (s * 0.046, -0.14)], 'CharLace', -0.002, 0.013)
            for alto_, baixo_, tom, sobra in ((-0.66, -0.8, 'CharLace', 0.009), (-0.655, -0.682, 'WinterShade', 0.0245)):
                xs = [s * (0.062 + 0.0185 * i) if sobra < 0.01 else s * (0.055 + 0.0213 * i) for i in range(6)]
                retalho([(a, alto_) for a in xs] + [(a, baixo_) for a in xs[::-1]], tom, sobra - 0.0205 if sobra > 0.01 else -0.004, sobra)
        retalho([(-0.125, -0.29), (-0.075, -0.29), (-0.075, -0.32), (-0.125, -0.32)], 'LabTeal', -0.002, 0.007)
    return (0.55, 0.22)


def roupa_dobrada(x, y, z, yaw, seed=0, k=None, g=None, v=None):
    k, g, v = camadas(k, g, v)
    with junto((k,), k, x, y, z, yaw):
        for i, (w, h, d, cor) in enumerate(((0.36, 0.05, 0.28, 'Denim'), (0.34, 0.045, 0.265, 'ClothKhaki'), (0.31, 0.035, 0.25, 'ClothWhite'))):
            base = sum((0.05, 0.045)[:i])
            k.box((0, base + h / 2, 0), (w, h - 0.002, d), cor, (0, 0, 0), 0.016)
            k.box((0, base + h / 2, d / 2 - 0.002), (w - 0.05, 0.004, 0.02), 'CharStrap')
        k.box((0, 0.133, 0.05), (0.1, 0.006, 0.12), 'CharLace', bevel=0.002)
        for s in (-1, 1):
            with k.frame(s * 0.075, 0, 0.3, s * 3):
                k.hull([(a * 0.049, h, b) for a in (-1, 1) for h, b in ((0, -0.125), (0, 0.136), (0.018, 0.142), (0.018, -0.13))], 'CharSole')
                k.hull([(a * 0.041, h, b) for a in (-1, 1) for h, b in ((0.016, -0.118), (0.016, 0.128), (0.04, 0.128), (0.056, 0.09), (0.07, 0.01), (0.1, -0.035), (0.1, -0.112))], 'CharLeatherDark')
                k.hull([(a * 0.028, h, b) for a in (-1, 1) for h, b in ((0.099, -0.056), (0.106, -0.056), (0.106, -0.104), (0.099, -0.104))], 'Black')
                for i in range(3): k.box((0, 0.064 + i * 0.012, 0.05 - i * 0.024), (0.05, 0.005, 0.006), 'CharLace', (0, 20, 0))
    return (0.38, 0.76)


def maquete_ilha(x, y, z, yaw, seed=0, k=None, g=None, v=None, raio=1.0):
    k, g, v = camadas(k, g, v)
    rng = random.Random(seed + 11)
    n = 32
    with junto((k, g, v), k, x, y, z, yaw):
        def anel(alvo, h0, h1, r0, r1, cor, liso=True): alvo.rings([[(math.cos(math.tau * i / n) * r, h, math.sin(math.tau * i / n) * r) for i in range(n)] for h, r in ((h0, r0), (h0, r1), (h1, r1), (h1, r0), (h0, r0))], cor, (False, False), liso)
        k.tube((0, 0, 0), (0, 0.09, 0), raio + 0.12, raio + 0.08, n, 'MetalDark')
        k.tube((0, 0.09, 0), (0, 0.62, 0), raio * 0.62, raio * 0.7, n, 'SteelGrayDark')
        k.tube((0, 0.62, 0), (0, 0.72, 0), raio * 0.96, raio + 0.06, n, 'MetalPlateDark')
        for i in range(8):
            a = math.tau * (i + 0.5) / 8
            with k.frame(math.cos(a) * raio * 0.655, 0.35, math.sin(a) * raio * 0.655, 90 - math.degrees(a)):
                k.box((0, 0, 0.02), (0.13, 0.5, 0.06), 'MetalPlateDark', bevel=0.012)
                g.box((0, 0.02, 0.053), (0.028, 0.34, 0.01), 'CoreBlue')
        k.tube((0, 0.712, 0), (0, 0.735, 0), raio * 0.985, None, n, 'WaterDeep')
        anel(k, 0.72, 0.79, raio * 0.985, raio + 0.05, 'SteelGrayLight')
        anel(g, 0.79, 0.806, raio * 0.995, raio + 0.03, 'CoreBlue')
        anel(v, 0.806, 1.34, raio * 1.004, raio * 1.02, 'Glass')
        anel(k, 1.34, 1.375, raio * 0.99, raio + 0.035, 'SteelGrayLight')
        anel(g, 1.352, 1.364, raio + 0.03, raio + 0.042, 'CoreBlue')
        s, lados = 14, 26
        def terra(i, j):
            t = i / s
            a = math.tau * j / lados
            costa = raio * 0.74 * (0.84 + 0.12 * math.sin(a * 2 + 0.8) + 0.08 * math.sin(a * 5 + 1.9) + 0.05 * math.sin(a * 9))
            r = costa * t
            px, pz = math.cos(a) * r, math.sin(a) * r
            pico = 0.34 * math.exp(-((px + 0.16) ** 2 + (pz - 0.1) ** 2) / 0.022) + 0.2 * math.exp(-((px - 0.2) ** 2 + (pz + 0.12) ** 2) / 0.03) + 0.05 * math.exp(-(px * px + pz * pz) / 0.2)
            borda = min(1, (1 - t) * 4)
            return (px, 0.737 + (0.012 + pico + 0.016 * noise.noise(Vector((px * 9, pz * 9, 2)))) * borda ** 0.7, pz)
        grade = [[k.vert(terra(i, j)) for j in range(lados)] for i in range(1, s + 1)]
        topo = k.vert(terra(0, 0))
        def pinta(p, normal):
            h = p[1]
            if h > 0.97: return 'SnowMid'
            if normal < 0.62: return 'SlateRock'
            if h < 0.752: return 'Sand'
            return 'JungleGrassDark' if h > 0.83 else 'JungleGrass'
        faces = []
        for j in range(lados):
            faces.append(k.bm.faces.new((topo, grade[0][j], grade[0][(j + 1) % lados])))
            for i in range(s - 1): faces.append(k.bm.faces.new((grade[i][j], grade[i + 1][j], grade[i + 1][(j + 1) % lados], grade[i][(j + 1) % lados])))
        k.rise(faces)
        volta = k.m.inverted()
        for f in faces: f.material_index = k.slot(pinta(volta @ f.calc_center_median(), abs(f.normal.y)))
        for i in range(46):
            a, r = rng.uniform(0, math.tau), raio * 0.55 * math.sqrt(rng.random())
            px, pz = math.cos(a) * r, math.sin(a) * r
            pico = 0.34 * math.exp(-((px + 0.16) ** 2 + (pz - 0.1) ** 2) / 0.022) + 0.2 * math.exp(-((px - 0.2) ** 2 + (pz + 0.12) ** 2) / 0.03) + 0.05 * math.exp(-(px * px + pz * pz) / 0.2)
            if pico > 0.12: continue
            b = 0.737 + 0.004 + pico
            k.tube((px, b, pz), (px, b + 0.05, pz), 0.016, 0.001, 5, 'JungleLeafDark', smooth=False)
        for px, pz, w, h in ((0.05, 0.22, 0.045, 0.05), (0.11, 0.25, 0.035, 0.035), (0.02, 0.28, 0.04, 0.03), (0.09, 0.19, 0.03, 0.065)):
            k.box((px, 0.75 + h / 2, pz), (w, h + 0.02, w), 'PlasterCream', (rng.uniform(0, 50), 0, 0))
            g.box((px, 0.75 + h * 0.6, pz), (w + 0.004, 0.007, w * 0.6), 'Flash', (0, 0, 0))
        g.tube((0.05, 0.8, 0.23), (0.05, 1.3, 0.23), 0.0035, None, 6, 'CoreBlue')
        k.solid(k.m, [(math.cos(math.tau * i / 10) * (raio + 0.08), h, math.sin(math.tau * i / 10) * (raio + 0.08)) for i in range(10) for h in (0, 1.36)])
    return (2 * raio + 0.24, 2 * raio + 0.24)


def barco_pequeno(x, y, z, yaw, seed=0, k=None, g=None, v=None):
    k, g, v = camadas(k, g, v)
    with junto((k,), k, x, y, z, yaw):
        n = 11
        def perfil(t, dentro):
            meio = math.sin(math.pi * min(1, 0.16 + t * 0.92)) ** 0.62
            w = 0.62 * meio * (1 - max(0, t - 0.8) * 3.4) + 0.012 - (0.035 if dentro else 0)
            q = 0.08 + 0.34 * max(0, t - 0.55) ** 2 * 2.2 + (0.035 if dentro else 0)
            borda = 0.5 + 0.2 * t * t
            zz = -1.35 + t * 2.75
            w = max(w, 0.012)
            return [(-w, borda, zz), (-w * 0.93, borda - 0.17, zz), (-w * 0.62, q + 0.04, zz), (0, q, zz), (w * 0.62, q + 0.04, zz), (w * 0.93, borda - 0.17, zz), (w, borda, zz)]
        fora = [perfil(i / (n - 1), False) for i in range(n)]
        dentro = [perfil(i / (n - 1), True) for i in range(n)]
        cores = lambda i, j: 'TimberRed' if j in (0, 5) else 'PlasterCream'
        a = k.rings(fora, cores, (False, False), True, closed=False)
        for f in a:
            f.normal_update()
            c = k.m.inverted() @ f.calc_center_median()
            alvo = Vector((c.x, c.y - 0.45, 0))
            if f.normal.dot(k.m.to_3x3() @ alvo) < 0: f.normal_flip()
        b = k.rings(dentro, 'PlankLight', (False, False), True, closed=False)
        for f in b:
            f.normal_update()
            c = k.m.inverted() @ f.calc_center_median()
            alvo = Vector((-c.x, 0.75 - c.y, 0))
            if f.normal.dot(k.m.to_3x3() @ alvo) < 0: f.normal_flip()
        for lado in (0, 6):
            s = -1 if lado == 0 else 1
            k.path([(p[lado][0] - s * 0.012, p[lado][1] + 0.006, p[lado][2]) for p in fora], 0.03, 8, 'WoodDark')
        p = fora[0]
        k.rings([[(q[0] * 1.01, q[1] - 0.007, q[2] - 0.045) for q in p], [(q[0] * 1.01, q[1] - 0.007, q[2] + 0.012) for q in p]], 'WoodDark')
        for t in (0.24, 0.55): 
            q = perfil(t, True)
            k.box((0, 0.4 + 0.1 * t, q[0][2]), (abs(q[1][0]) * 2 + 0.01, 0.035, 0.24), 'WoodLight', bevel=0.008)
        for s in (-1, 1):
            k.path([(s * 0.17, 0.5, -1.24), (s * 0.2, 0.5, -0.4), (s * 0.17, 0.52, 0.3)], 0.02, 8, 'PlankLight')
            with k.frame(s * 0.17, 0.52, 0.3, 0, -3): k.hull([(a * w, h * 0.011, zz) for a in (-1, 1) for h in (-1, 1) for w, zz in ((0.022, 0.0), (0.075, 0.12), (0.07, 0.36), (0.045, 0.4))], 'PlankLight')
        with k.frame(0, 0.12, -0.55): 
            for i in range(3): k.path([(math.cos(math.tau * j / 14) * (0.17 - i * 0.01), 0.03 + i * 0.028, math.sin(math.tau * j / 14) * (0.17 - i * 0.01)) for j in range(15)], 0.016, 6, 'Rope')
        for zz, w in ((-0.75, 0.42), (0.55, 0.36)):
            k.box((0, 0.045, zz), (1.0, 0.09, 0.1), 'WoodDark', bevel=0.01)
            for s in (-1, 1): k.hull([(s * w, 0.085, zz + q) for q in (-0.05, 0.05)] + [(s * (w - 0.12), 0.085, zz + q) for q in (-0.05, 0.05)] + [(s * w, 0.165 if zz < 0 else 0.25, zz + q) for q in (-0.05, 0.05)], 'WoodDark')
        k.solid(k.m, [(a * 0.6, h, zz) for a in (-1, 1) for h in (0.1, 0.55) for zz in (-1.4, 0.7)] + [(0, h, 1.35) for h in (0.3, 0.68)])
    return (1.3, 2.85)


todos = [gravata, relogio_pulso, porta_guarda_chuva, caneta_molhada, jaleco_gancho, roupa_dobrada, maquete_ilha, barco_pequeno]

if __name__ == '__main__':
    olhos = {'gravata': (0.75, 0.05, 0.9), 'relogio_pulso': (0.1, 0.26, -0.2), 'porta_guarda_chuva': (0.9, 0.95, 1.1), 'caneta_molhada': (0.12, 0.17, -0.17), 'jaleco_gancho': (0.8, -0.2, 1.6), 'roupa_dobrada': (0.6, 0.65, 0.75), 'maquete_ilha': (1.5, 2.2, 2.3), 'barco_pequeno': (2.1, 1.7, 2.4)}
    alvos = {'gravata': (0, -0.22, 0), 'porta_guarda_chuva': (0, 0.27, 0), 'jaleco_gancho': (0, -0.5, 0.1), 'maquete_ilha': (0, 0.75, 0), 'barco_pequeno': (0, 0.35, 0), 'roupa_dobrada': (0, 0.05, 0.08)}
    for f in todos:
        if args() and f.__name__ not in args(): continue
        reset()
        k, g, v = Kit('k'), Kit('g'), Kit('v')
        f(0, 0, 0, 0, 1, k=k, g=g, v=v)
        if f is gravata: k.tube((-0.4, 0, 0), (0.4, 0, 0), 0.03, None, 12, 'SteelGrayLight')
        for q in (k, g): q.bake(38)
        o = v.bake(38)
        if o:
            m = o.data.materials[0]
            s = next(q for q in m.node_tree.nodes if q.type == 'BSDF_PRINCIPLED')
            s.inputs['Alpha'].default_value = 0.25
        if f in (porta_guarda_chuva, maquete_ilha, barco_pequeno, roupa_dobrada, relogio_pulso, caneta_molhada):
            c = Kit('chao')
            c.box((0, -0.05, 0), (6, 0.1, 6), 'ConcreteDark')
            c.bake()
        studio((0.55, 0.6, 0.65), 0.7, 2.6, (42, 30))
        photo('h_' + f.__name__, olhos[f.__name__], alvos.get(f.__name__, (0, 0.01, 0)), 38, (800, 640))
