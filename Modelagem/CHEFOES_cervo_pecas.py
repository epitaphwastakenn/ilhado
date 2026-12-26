from CHEFOES_escultor import *

fundo, claro, nevoa = tone['iceDeep'], 'GlacierBlue', 'GlacierIce'


def galho(points, radii, count):
    path = curve(points, count)
    return path, [spread(radii, i / (len(path) - 1)) for i in range(len(path))]


def haste():
    b = Boss('cervo_haste')
    corpo = b.part('Haste', None, (0, 0, 0))
    base = b.part('Base', None, (0, 0, 0))
    rng = random.Random(4)
    tronco = [(0.0, -1.2, 0.0), (0.05, 0.2, -0.05), (-0.16, 1.5, 0.06), (0.12, 2.9, 0.16), (-0.02, 4.2, 0.0), (0.14, 5.4, -0.08)]
    lados = [([(-0.1, 1.35, 0.05), (-0.5, 1.75, 0.35), (-0.78, 2.45, 0.5), (-0.72, 3.15, 0.44)], [0.19, 0.15, 0.1, 0.0]), ([(0.06, 2.35, 0.12), (0.52, 2.7, -0.08), (0.86, 3.35, -0.28), (0.84, 4.15, -0.3)], [0.17, 0.13, 0.09, 0.0]), ([(0.05, 3.5, 0.08), (-0.3, 3.85, 0.05), (-0.46, 4.45, 0.02), (-0.4, 5.0, -0.02)], [0.13, 0.1, 0.06, 0.0])]
    path, size = galho(tronco, [0.42, 0.36, 0.3, 0.23, 0.15, 0.0], 13)
    pick = lambda t, s: 'BorealGreen' if t > 0.9 else nevoa if s % 3 == 0 else claro if s % 3 == 1 else fundo
    corpo.tube(path, size, lambda t, s: nevoa if s % 3 == 0 else claro if s % 3 == 1 else fundo, 6, 0, 8, spin=1.6)
    for points, radii in lados:
        path, size = galho(points, radii, 7)
        corpo.tube(path, size, lambda t, s: nevoa if s % 3 == 0 else claro if s % 3 == 1 else fundo, 5, 0, 8, spin=0.8)
    brilho = corpo.glow
    for points, radii, keep in [(tronco, [0.42, 0.36, 0.3, 0.23, 0.15, 0.0], 0.8)] + [(points, radii, 0.52) for points, radii in lados]:
        path, size = galho(points, radii, 25)
        first = int(len(path) * keep)
        ponta = path[first:]
        corte = [max(0.0, r) * 1.22 + 0.022 * (1 - i / (len(ponta) - 1)) for i, r in enumerate(size[first:])]
        corte[0] *= 0.55
        ponta[-1] = ponta[-1] + (ponta[-1] - ponta[-2]) * 2.2
        corte[-1] = 0.0
        brilho.tube(ponta, corte, lambda t, s: 'LumeWhite' if t > 0.72 else 'BorealGreen' if t > 0.3 else 'LumeTeal', 5, 0, 12)
    for k, y in enumerate((0.55, 1.05, 1.75, 2.5)):
        c = curve(tronco, 40)[int((y + 1.2) / 6.6 * 39)]
        a = k * 2.3 + 0.5
        brilho.crystal(c + vec((math.cos(a), 0, math.sin(a))) * (0.2 - 0.03 * k), (math.cos(a) * 0.9, 0.75, math.sin(a) * 0.9), 0.085 - 0.01 * k, 0.42 - 0.05 * k, 'BorealGreen', 'LumeWhite', 5)
    for k in range(11):
        a = k * 2 * math.pi / 11 + rng.uniform(-0.2, 0.2)
        far = rng.uniform(0.35, 0.95)
        tall = rng.uniform(0.7, 1.7) * (1.25 - far * 0.55)
        way = (math.cos(a) * rng.uniform(0.35, 0.7), 1, math.sin(a) * rng.uniform(0.35, 0.7))
        base.crystal((math.cos(a) * far, -0.35, math.sin(a) * far), way, 0.13 + 0.12 * rng.random(), tall, [claro, nevoa, fundo], None, 5)
    for k in range(7):
        a = k * 2 * math.pi / 7 + 0.3
        base.rock((math.cos(a) * 1.05, 0.02, math.sin(a) * 1.05), (0.75, 0.42, 0.62), k, lambda face: 'Snow' if face.normal.y > 0.4 else 'SnowShadow', (0, math.degrees(-a), 0), 7, 0.06)
    b.save()
    b.pose()
    b.photo('corpo', (25, 115), 10, 700, 1.0)


def reliquia():
    b = Boss('cervo_reliquia')
    corpo = b.part('Reliquia', None, (0, 0, 0))
    s = 0.36
    tronco = [(0.05, 0.12, 0.02), (0.12, 0.21, -0.02), (0.29, 0.33, -0.1), (0.46, 0.52, -0.14), (0.55, 0.77, -0.12), (0.53, 1.03, -0.05), (0.44, 1.26, 0.04)]
    galhos = [[(0.1, 0.19, 0.0), (0.15, 0.22, 0.16), (0.19, 0.33, 0.27), (0.18, 0.46, 0.32)], [(0.22, 0.28, -0.05), (0.31, 0.31, 0.09), (0.38, 0.44, 0.17), (0.38, 0.58, 0.19)], [(0.44, 0.48, -0.13), (0.56, 0.54, -0.03), (0.66, 0.68, 0.02), (0.68, 0.84, 0.02)], [(0.55, 0.76, -0.12), (0.67, 0.86, -0.12), (0.74, 1.01, -0.13), (0.74, 1.17, -0.15)], [(0.5, 1.12, 0.0), (0.38, 1.2, -0.02), (0.31, 1.32, -0.03), (0.28, 1.44, -0.02)]]
    tom = lambda y: 'BorealGreen' if y < 0.42 else 'LumeCyan' if y < 0.72 else 'LumeViolet' if y < 0.98 else 'BorealPink'
    for side in (-1, 1):
        flat = Vector((side, 1, 1))
        way = lambda p: Vector((p[0] * side * s, p[1] * s, p[2] * s))
        for points, r, sides in [(tronco, [0.062, 0.058, 0.054, 0.05, 0.043, 0.034, 0.004], 7)] + [(g, [0.042, 0.036, 0.026, 0.003], 6) for g in galhos]:
            path = curve([way(p) for p in points], 3 * (len(points) - 1) + 1)
            low, high = points[0][1], points[-1][1]
            corpo.tube(path, [spread(r, i / (len(path) - 1)) * s * 1.18 for i in range(len(path))], lambda t, k, a=low, c=high: tom(a + (c - a) * t), sides, 0, 60)
        for k in range(6):
            a = k * math.pi / 3
            corpo.ball(way((0.055, 0.115, 0.02)) + Vector((math.cos(a) * 0.024, 0, math.sin(a) * 0.024)), 0.0125, 'Bone', detail=1)
    colunas = 34
    ondas = lambda x: 0.032 * math.sin(x * 31 + 0.7) + 0.014 * math.sin(x * 67)
    faixas = ['BorealGreen', 'BorealGreen', 'LumeTeal', 'LumeCyan', 'LumeViolet', 'BorealPink', 'BorealPink']
    linhas = []
    for i in range(colunas + 1):
        u = i / colunas * 2 - 1
        x = u * 0.163
        chao = 0.175 + 0.11 * u * u + 0.012 * math.sin(i * 1.7)
        alto = 0.19 + 0.05 * math.sin(i * 0.83 + 1) + 0.035 * math.sin(i * 2.1) - 0.05 * abs(u) ** 3
        linhas.append([Vector((x + 0.012 * math.sin(i * 0.9), chao + alto * j / len(faixas), ondas(x) - 0.026 + 0.012 * j / len(faixas))) for j in range(len(faixas) + 1)])
    pontos, faces, cores = [], [], []
    for i in range(colunas):
        for j, cor in enumerate(faixas):
            a, c, d, e = linhas[i][j], linhas[i + 1][j], linhas[i + 1][j + 1], linhas[i][j + 1]
            if j == len(faixas) - 1: d = e = e.lerp(d, 0.5) + Vector((0, 0.02, 0))
            n = Vector((0, 0, 0.0016))
            k = len(pontos)
            pontos += [a + n, c + n, d + n, e + n, a - n, c - n, d - n, e - n]
            faces += [(k, k + 1, k + 2, k + 3), (k + 7, k + 6, k + 5, k + 4)]
            cores += [cor, cor]
    corpo.mesh(pontos, faces, cores, 0)
    corpo.ball((0, 0.026, 0.0), (0.062, 0.03, 0.05), 'BorealFur', detail=2, crease=20)
    corpo.ring((0, 0.034, 0.0), (0, 1, 0), (0.058, 0.047), 0.0085, 'AgedGold', 18, 6)
    corpo.crystal((0, 0.022, 0.04), (0, 0.35, 1), 0.02, 0.05, ['LumeWhite', 'BorealGreen'], 'LumeWhite', 6)
    for k, x in enumerate((-0.044, 0.044)): corpo.tuft((x, 0.02, 0.0), (0.35 * (1 if x > 0 else -1), -1, 0.15), (0, 0, 1), 0.062, 0.034, 'BorealFur', 'BorealFurDark', 0.1, 0.35)
    corpo.tuft((0, 0.012, -0.02), (0, -1, -0.1), (0, 0, 1), 0.07, 0.045, 'BorealFur', 'BorealFurDark', 0.1, 0.35)
    b.save()
    b.pose()
    b.photo('corpo', (20, 60), 14, 700, 1.15)


haste()
reliquia()
