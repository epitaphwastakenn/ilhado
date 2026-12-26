from COSTAS_kit import *
import COSTAS_kit


class Peca(COSTAS_kit.Peca):
    def recorte(self, outline, low, high, color, frame, center, bend=None, smooth=30, fundo=False):
        outline, center = np.asarray(outline, float), np.asarray(center, float)
        count = len(outline)

        def leva(q, z):
            v = np.array([q[0], q[1], z])
            return center + frame @ (v if bend is None else bend(v))
        points = [leva(q, z) for z in (low, high) for q in outline]
        area = sum(outline[i][0] * outline[(i + 1) % count][1] - outline[(i + 1) % count][0] * outline[i][1] for i in range(count))
        flip_ = (area > 0) != (np.linalg.det(frame) > 0)
        faces = []
        for i in range(count):
            j = (i + 1) % count
            faces += [f[::-1] if flip_ else f for f in ((i, j, count + j), (i, count + j, count + i))]
        for t in tessellate_polygon([[Vector((q[0], q[1], 0)) for q in outline]]):
            a, b, c = (outline[i] for i in t)
            up = ((b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]) > 0) == (np.linalg.det(frame) > 0)
            t = tuple(t) if up else tuple(t)[::-1]
            faces.append(tuple(count + i for i in t))
            if fundo: faces.append(tuple(t)[::-1])
        self.raw(points, faces, color, 'corpo', smooth)
        return self

    def adesivo(self, outline, alto, color, frame, center, bend=None, smooth=30): return self.recorte(outline, -0.004, alto, color, frame, center, bend, smooth)

    def chapinha(self, outline, thick, color, frame, center, smooth=30): return self.recorte(outline, -thick / 2, thick / 2, color, frame, center, None, smooth, True)

    def cinta(self, path, wide, thick, color, out, smooth=50):
        rows, count = [], len(path)
        for i in range(count):
            t = unit(path[(i + 1) % count] - path[i - 1])
            n = unit(np.asarray(out(path[i]), float))
            s_ = np.cross(n, t)
            rows.append([path[i] + s_ * x + n * y for x, y in ((-wide / 2, -0.004), (-wide / 2, thick), (wide / 2, thick), (wide / 2, -0.004))])
        points, faces = [q for row in rows for q in row], []
        for i in range(count):
            for k in range(3):
                a, b, c, d = i * 4 + k, i * 4 + k + 1, (i + 1) % count * 4 + k, (i + 1) % count * 4 + k + 1
                faces += [(a, b, d), (a, d, c)]
        middle, lado = np.array(points).mean(axis=0), np.array([points[i] for i in faces[2]])
        if np.cross(lado[1] - lado[0], lado[2] - lado[0]) @ (lado[0] - middle) < 0: faces = [f[::-1] for f in faces]
        return self.raw(points, faces, color, 'corpo', smooth)

tras = np.diag([1.0, 1, -1])
mesa = np.stack([np.array((1.0, 0, 0)), np.array((0, 0, 1.0)), np.array((0, -1.0, 0))], axis=1)


def corta(poly, normal, limit):
    out = []
    for i in range(len(poly)):
        a, b = np.asarray(poly[i], float), np.asarray(poly[(i + 1) % len(poly)], float)
        da, db = a @ normal - limit, b @ normal - limit
        if da <= 0: out.append(a)
        if (da < 0 < db) or (db < 0 < da): out.append(a + (b - a) * (da / (da - db)))
    return np.array(out)


def listra(poly, normal, low, high): return corta(corta(poly, np.asarray(normal, float), high), -np.asarray(normal, float), -low)


def gato():
    p = Peca()
    pelo, risca, claro, linha = 'BruteLight', 'BruteDark', 'MushroomCream', 'CharLeatherDark'
    meio, linhas, colunas = np.array((0, 0, -0.335)), 6, 20

    def cesto(t, k, out=0.0):
        a = math.tau * (k + 0.5) / colunas
        x, y = math.sin(a), math.cos(a)
        r = (abs(x) ** 2.5 + abs(y) ** 2.5) ** (-1 / 2.5)
        return meio + np.array((x * r * (0.148 + 0.05 * t + out), 0.835 + 0.27 * t, y * r * (0.1 + 0.036 * t + out)))
    points, faces, tint = [], [], []
    for i in range(linhas):
        for j in range(colunas):
            over = (i + j) % 2
            q = [cesto(i / linhas, j, 0.001), cesto(i / linhas, j + 1, 0.001), cesto((i + 1) / linhas, j + 1, 0.001), cesto((i + 1) / linhas, j, 0.001)]
            at = len(points)
            points += q + [cesto((i + 0.5) / linhas, j + 0.5, 0.017 if over else 0.007)]
            faces += [(at + s, at + (s + 1) % 4, at + 4) for s in range(4)]
            tint += ['PlankLight' if over else 'WoodLight'] * 4
    start = len(p.faces)
    p.raw(points, faces, 'White', 'corpo', 25)
    p.colors[start:] = tint
    p.grade([[cesto(0, k, 0.008) for k in range(colunas)], [cesto(0.06, k, 0.015) for k in range(colunas)]], 'WoodDark', smooth=60)
    for fase in (0, math.pi):
        volta = []
        for k in range(29):
            a = k * 1.35 + fase
            volta.append(cesto(1.0, k * colunas / 28, 0.004 + math.cos(a) * 0.012) + (0, 0.004 + math.sin(a) * 0.012, 0))
        p.cano(volta, 0.0145, 'WoodLight' if fase else 'PlankLight', 4, 80)
    pano = []
    for out, y in ((-0.02, 1.118), (0.02, 1.13), (0.036, 1.1), (0.036, 1.055), (0.038, 1.012)):
        fila = []
        for j in range(13):
            k = 9.5 + (j - 6) * 0.86
            fim = (0.024 if j % 2 else -0.014) * (1 if y < 1.03 else 0)
            q = cesto(1.0, k, out + 0.006 * math.cos(j * 1.6))
            fila.append(np.array((q[0], y + fim, q[2])))
        pano.append(fila)
    p.manto(pano, lambda i, j: True, 0.01, lambda i, j: 'LabTeal' if (i + j) % 2 else 'PlasterCream', 'LabTeal', 40)
    corpo = Clay(0.0085)
    corpo.crisp = 0.05
    corpo.tint = pelo
    corpo.ball((0.03, 1.14, -0.325), (0.155, 0.115, 0.105), k=0.02)
    corpo.chain([(0.1, 1.17, -0.42), (0.118, 1.155, -0.485), (0.122, 1.09, -0.51)], [0.036, 0.036, 0.038], k=0.03)
    corpo.chain([(-0.15, 1.15, -0.41), (-0.165, 1.14, -0.475), (-0.17, 1.085, -0.495)], [0.034, 0.034, 0.036], k=0.03)
    corpo.tint = claro
    corpo.ball((0.122, 1.072, -0.515), (0.041, 0.034, 0.038), k=0.012)
    corpo.ball((-0.17, 1.067, -0.5), (0.039, 0.032, 0.036), k=0.012)
    corpo.tint = None
    corpo.paint(risca, inside(*(stroke((x, 1.27 - abs(x - 0.03) * 0.2, -0.22), (x + 0.01, 1.2, -0.425), 0.013, 0.007) for x in (0.055, 0.105, 0.15)), *(stroke((x, 1.172, -0.42 - z), (x + 0.03, 1.162, -0.4 - z), 0.012, 0.009) for x, z in ((0.075, 0.04), (0.085, 0.085))), stroke((-0.2, 1.155, -0.44), (-0.15, 1.17, -0.47), 0.009, 0.011)))
    p.massa(corpo, 290, pelo)
    for x, z in ((0.122, -0.545), (-0.17, -0.529)):
        for dx in (-0.013, 0.013): p.cano([(x + dx, 1.082, z - 0.004), (x + dx, 1.058, z)], 0.003, linha, 3)
    rabo = curva([(0.13, 1.17, -0.31), (0.2, 1.165, -0.33), (0.244, 1.1, -0.36), (0.25, 1.0, -0.39), (0.225, 0.92, -0.42), (0.18, 0.905, -0.455), (0.155, 0.945, -0.475)], 13)
    p.cano(rabo, [0.031, 0.031, 0.031, 0.032, 0.033, 0.034, 0.034, 0.034, 0.034, 0.033, 0.031, 0.027, 0.02], pelo, 6, 80, tones=[pelo, pelo, risca, pelo, pelo, risca, pelo, pelo, risca, claro, claro, claro], redondo=True)
    c = Peca()
    cara = Clay(0.0078)
    cara.crisp = 0.036
    cara.tint = pelo
    cara.ball((0, 0, 0), (0.122, 0.096, 0.088), k=0.02)
    cara.ball((0.058, -0.03, -0.036), (0.056, 0.048, 0.046), k=0.03, both=True)
    cara.cone((0.07, 0.066, 0.0), (0.094, 0.138, -0.004), 0.043, 0.012, k=0.02, both=True)
    cara.tint = claro
    cara.ball((0.024, -0.035, -0.08), (0.032, 0.027, 0.025), k=0.012, both=True)
    cara.tint = None
    cara.paint('CharBlush', inside(*pair(stroke((0.073, 0.07, -0.055), (0.092, 0.122, -0.035), 0.022, 0.006))))
    c.massa(cara, 500, pelo, True)
    for side in (-1, 1):
        arco, _ = gruda(cara, [(side * (0.05 + math.cos(a) * 0.025), 0.017 - math.sin(a) * 0.017, -0.095) for a in np.linspace(0.05, math.pi - 0.05, 6)], 0.002)
        c.cano(arco, 0.0048, linha, 4, 80)
        for k in range(2):
            (raiz,), _ = gruda(cara, [(side * 0.052, -0.032 - k * 0.014, -0.1)], 0)
            c.cano([raiz, raiz + (side * 0.05, 0.008 - k * 0.012, -0.012), raiz + (side * 0.095, 0.004 - k * 0.026, 0.0)], [0.0026, 0.0024, 0.0014], 'CharTeeth', 3)
    for guia, largo in ([((0, 0.052, -0.1), (0, 0.078, -0.09), (0, 0.105, -0.05), (0, 0.11, -0.01)), 0.0095], *([((x * 0.034, 0.058, -0.1), (x * 0.038, 0.082, -0.08), (x * 0.042, 0.1, -0.04)), 0.008] for x in (-1, 1)), *([((x * 0.098, y, -0.08), (x * 0.116, y + 0.006, -0.05), (x * 0.13, y + 0.012, -0.015)), 0.0075] for x in (-1, 1) for y in (0.004, -0.03))):
        faixa_, _ = gruda(cara, guia, 0.0005)
        c.cano(faixa_, [(largo * 0.35, 0.002), *[(largo, 0.0032)] * (len(guia) - 2), (largo * 0.3, 0.002)], risca, 4, 80, cara.gradient(faixa_[:1])[0])
    (nariz,), _ = gruda(cara, [(0, -0.018, -0.12)], 0.003)
    c.placa([(-0.014, 0.007), (0.014, 0.007), (0, -0.01)], 0.014, 'BlossomPink', tras, nariz, 0.003, smooth=60)
    boca, _ = gruda(cara, [(-0.026, -0.046, -0.12), (-0.013, -0.053, -0.12), (0, -0.036, -0.12), (0.013, -0.053, -0.12), (0.026, -0.046, -0.12)], 0.0015)
    c.cano(boca, 0.0032, linha, 4, 80)
    c.giro(euler(-6, 0, -11), (0, 0, 0), (-0.03, 1.225, -0.455))
    p.join(c)
    for i, (x, y, s) in enumerate(((0.14, 1.315, 0.026), (0.195, 1.375, 0.035))):
        z = [(-1, 1), (1, 1), (1, 0.55), (-0.25, -0.55), (1, -0.55), (1, -1), (-1, -1), (-1, -0.55), (0.25, 0.55), (-1, 0.55)]
        p.chapinha(np.array(z) * s, 0.014, 'White', tras @ euler(0, 0, 10 - i * 22), (x, y, -0.42 - i * 0.02))
    p.bloco((0, 1.08, -0.205), (0.24, 0.34, 0.07), 0.025, 'Leather', None, 1)
    alcas(p, 'Leather', None, 0.046, 0.015, 0.135, 1.24, -0.195, 1.13, None, 'Brass', 9, raiz=0.08)
    return p


def mariposa():
    p = Peca()
    asa, baixo = Peca(), Peca()
    veia, menta, lilas, rosa = 'FleaDark', 'PlasterMint', 'FleaLight', 'BlossomPink'

    def folha_(q, borda, raiz, grupos, camadas, base=None, passo=3):
        borda, raiz = np.asarray(borda, float), np.asarray(raiz, float)
        q.chapinha(np.concatenate([base if base is not None else [raiz], borda]), 0.014, veia, tras, (0, 0, 0), 25)
        for g in range(grupos):
            arco = borda[g * passo:(g + 1) * passo + 1]
            for low, high, tone, thick, cheio in camadas:
                beira = arco if cheio else arco[[0, -1]]
                fora = [raiz + (b - raiz) * high for b in beira]
                dentro = [raiz + (b - raiz) * low for b in arco[[-1, 0]]]
                cor = tone[g % len(tone)] if isinstance(tone, (list, tuple)) else tone
                q.chapinha(recuo(np.array(fora + dentro), 0.007), thick, cor, tras, (0, 0, 0), 25)

    def olho(q, centro, size, lados):
        for lado in lados:
            f = np.diag([1.0, 1, lado])
            for r, n, tom, z, dx in ((1.1, 10, 'ClothYellow', 0.017, 0), (0.8, 10, 'CactusFlower', 0.021, 0), (0.52, 8, 'BossReserved06', 0.025, 0), (0.18, 5, 'White', 0.028, 0.2)): q.adesivo(oval(size * r, size * r * 0.92, n) + (size * dx, size * dx), z, tom, f, (*centro, 0), None, 25)
    cima = curva([(0.1, 0.2), (0.24, 0.37), (0.4, 0.475), (0.545, 0.5), (0.625, 0.455), (0.585, 0.35), (0.58, 0.24), (0.53, 0.15), (0.49, 0.05), (0.4, -0.01), (0.27, -0.05)], 19)
    folha_(asa, cima, (0.03, 0.0), 6, ((0.13, 0.42, 'Snow', 0.024, False), (0.42, 0.75, menta, 0.028, False), (0.75, 0.965, (lilas, lilas, rosa, lilas, rosa, lilas), 0.024, True)), [(0.02, -0.03), (0.02, 0.04)])
    asa.cano(curva([(0.02, 0.02), (0.1, 0.205), (0.24, 0.375), (0.4, 0.48), (0.545, 0.505), (0.622, 0.458)], 8) @ np.eye(2, 3), np.linspace(0.024, 0.01, 8), veia, 5, 80)
    olho(asa, (0.37, 0.265), 0.062, (-1, 1))
    fundo = curva([(0.24, -0.02), (0.37, -0.05), (0.455, -0.13), (0.465, -0.23), (0.4, -0.31), (0.33, -0.36), (0.21, -0.33), (0.13, -0.26), (0.07, -0.16)], 13)
    folha_(baixo, fundo, (0.03, 0.0), 4, ((0.16, 0.5, 'Snow', 0.024, False), (0.5, 0.78, menta, 0.028, False), (0.78, 0.96, (rosa, lilas, rosa, lilas), 0.024, True)))
    olho(baixo, (0.3, -0.185), 0.048, (-1,))
    eixo = curva([(0.27, -0.29), (0.288, -0.4), (0.258, -0.5), (0.275, -0.58), (0.36, -0.62)], 11)
    largo = np.interp(np.linspace(0, 1, 11), [0, 0.35, 0.7, 0.88, 1], [0.075, 0.034, 0.032, 0.048, 0.012])
    rumo = unit(np.gradient(eixo, axis=0))
    lado = np.stack([-rumo[:, 1], rumo[:, 0]], axis=1)
    fita = np.concatenate([eixo + lado * largo[:, None], (eixo - lado * largo[:, None])[::-1]])
    baixo.chapinha(fita, 0.014, veia, tras, (0, 0, 0), 25)
    miolo = np.concatenate([(eixo + lado * (largo * 0.62)[:, None])[1:-1], (eixo - lado * (largo * 0.62)[:, None])[1:-1][::-1]])
    baixo.chapinha(miolo[[*range(0, 6), *range(12, 18)]], 0.024, menta, tras, (0, 0, 0), 25)
    baixo.chapinha(miolo[5:13], 0.024, rosa, tras, (0, 0, 0), 25)
    asa.giro(euler(-10, 26, 0), (0, 0, 0), (0.02, 1.185, -0.285))
    baixo.giro(euler(6, 15, 0), (0, 0, 0), (0.02, 1.165, -0.262))
    for q in (asa, baixo):
        p.join(q)
        p.espelha(q)
    felpa = Clay(0.0085)
    felpa.crisp = 0.0
    felpa.ball((0, 1.2, -0.285), (0.078, 0.082, 0.072), k=0.02)
    felpa.ball((0, 1.05, -0.28), (0.05, 0.125, 0.05), k=0.03)
    p.massa(felpa, 220, 'CharFur', True)
    sorte = np.random.default_rng(5)
    for count, raio, fim, z, tom in ((9, 0.044, 0.074, -0.318, 'FleaLight'), (7, 0.032, 0.056, -0.337, 'CharFur')):
        for i in range(count):
            a = math.tau * (i + 0.5 + sorte.uniform(-0.12, 0.12)) / count
            fora = np.array((math.sin(a), math.cos(a), 0))
            base, alto = np.array((0, 1.2, z)), fim * sorte.uniform(0.88, 1.16) * (1.16 if fora[1] < -0.3 else 1)
            p.cano([base + fora * raio * 0.6, base + fora * alto * 0.72 + (0, 0, -0.012), base + fora * alto * 1.12 + (0, -0.006, 0.014)], [(0.027, 0.016), (0.0265, 0.014), (0.003, 0.003)], tom, 4, 80)
    p.bloco((0, 1.14, -0.225), (0.12, 0.2, 0.09), 0.03, 'FleaDark', None, 1)
    for i in range(3): p.aro((0, 1.075 - i * 0.045, -0.28), mesa, 0.052 - i * 0.005, 0.052 - i * 0.005, 0.0095, lilas, 8, 4)
    lua = [(math.sin(a) * 0.05, math.cos(a) * 0.05) for a in np.radians(np.linspace(35, 325, 11))]
    furo = [(0.017 + math.sin(a) * 0.038, math.cos(a) * 0.038) for a in np.radians(np.linspace(318, 42, 8))]
    p.adesivo(np.array(lua + furo), 0.024, 'Gold', tras @ euler(0, 0, -20), (-0.004, 1.2, -0.357))
    p.adesivo(estrela(0.019, 4, 0.42), 0.02, 'White', tras, (0.017, 1.205, -0.357))
    alcas(p, 'FleaDark', 'FleaLight', 0.044, 0.014, 0.135, 1.25, -0.2, 1.13, None, 'Gold', 9, raiz=0.05)
    return p


def baiacu():
    p = Peca()
    c = np.array((0, 1.095, -0.335))
    w, h, d = 0.2, 0.17, 0.095
    tampa = 'MetalPlateDark'
    p.bloco(c + (0, -h - 0.02, 0), (w * 2 + 0.03, 0.06, d * 2 + 0.03), 0.014, tampa, None, 1)
    p.bloco(c + (0, -h + 0.022, 0), (w * 2 - 0.012, 0.03, d * 2 - 0.012), 0.008, 'Sand', None, 1)
    p.bloco(c + (0, 0, d - 0.012), (w * 2, h * 2, 0.024), 0.006, 'WaterDeep', None, 1)
    for i in range(3): p.adesivo([(-0.17, 0), (-0.08, 0.018), (0, 0), (0.08, 0.018), (0.17, 0), (0.17, 0.016), (0.08, 0.034), (0, 0.016), (-0.08, 0.034), (-0.17, 0.016)], 0.003, 'WaterShallow', tras, c + (0, 0.02 + i * 0.045, d - 0.026))
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(c + (sx * (w - 0.004), 0, sz * (d - 0.004)), (0.02, h * 2, 0.02), 0.006, 'Glass' if sz < 0 else tampa, None, 1)
    aro_ = [(-w, -d), (w, -d), (w, d), (-w, d)]
    for a, b in zip(aro_, aro_[1:] + aro_[:1]):
        a, b = c + (a[0], h, a[1]), c + (b[0], h, b[1])
        way = b - a
        p.bloco((a + b) / 2, (abs(way[0]) + 0.028, 0.03, abs(way[2]) + 0.028), 0.009, tampa, None, 1)
    onda = [[c + (x, h - 0.012 + 0.01 * math.sin(x * 38 + i * 1.9), z) for x in np.linspace(-w + 0.01, w - 0.01, 9)] for i, z in enumerate(np.linspace(-d + 0.006, d - 0.01, 4))]
    p.sheet(onda, lambda s, t: 'White' if s < 0.2 or s > 0.8 else 'WaterShallow', 'corpo', 0.012, 60)
    peixe = Clay(0.0088)
    peixe.crisp = 0.045
    o = c + (0, -0.004, -0.035)
    amarelo, barriga = 'MechaYellow', 'MushroomCream'
    peixe.tint = amarelo
    peixe.ball(o, (0.15, 0.135, 0.112), k=0.02)
    peixe.tint = None
    peixe.paint(barriga, inside(brush(o + (0, -0.095, -0.035), (0.15, 0.085, 0.13))))
    pintas = [(-0.05, 0.115, -0.05, 0.019), (0.045, 0.122, -0.04, 0.022), (0, 0.105, -0.075, 0.014), (0.105, 0.075, -0.06, 0.019), (-0.112, 0.07, -0.055, 0.021), (0.135, 0.035, -0.035, 0.015), (-0.138, 0.02, -0.03, 0.014)]
    peixe.paint('JumpOrange', inside(*(brush(o + np.array(q[:3]), (q[3], q[3], 0.05)) for q in pintas)))
    p.massa(peixe, 420, amarelo, False)
    for x, y in ((-0.085, 0.1), (0, 0.135), (0.085, 0.1), (-0.125, 0.045), (0.125, 0.045), (-0.135, -0.03), (0.135, -0.03), (-0.1, -0.085), (-0.04, -0.105), (0.04, -0.105), (0.1, -0.085), (-0.045, 0.082), (0.045, 0.082), (0, -0.068)):
        r = math.sqrt(max(0, 1 - (x / 0.15) ** 2 - (y / 0.135) ** 2))
        ponto = o + (x, y, -r * 0.112)
        n = unit(np.array((x / 0.15 ** 2, y / 0.135 ** 2, -r / 0.112)))
        p.spike(ponto - n * 0.006, ponto + n * 0.032, 0.0105, 'White' if y > 0 else 'FilterBand', 'corpo', 4, (0, 0, 0), 70, False, 1)
    for side, olhar in ((-1, (-0.004, 0.008)), (1, (0.006, -0.006))):
        olho = o + (side * 0.068, 0.034, -0.097)
        p.bola(olho, (0.042, 0.044, 0.03), 'EyeWhite', euler(0, -side * 18, 0), 6, 10)
        p.bola(olho + (olhar[0] + side * 0.002, olhar[1], -0.0215), (0.0205, 0.0225, 0.0125), 'EyeBlack', euler(0, -side * 14, 0), 4, 8)
        p.bola(olho + (olhar[0] + side * 0.002 - 0.007, olhar[1] + 0.009, -0.033), 0.0058, 'White', None, 4, 6)
        p.bola(o + (side * 0.105, -0.028, -0.082), (0.02, 0.013, 0.012), 'CharBlush', euler(0, -side * 40, 0), 4, 8)
        nada = [(0, 0.022), (0.03, 0.036), (0.052, 0.03), (0.058, 0.008), (0.05, -0.016), (0.028, -0.024), (0, -0.014)]
        p.chapinha([(side * x, y) for x, y in nada], 0.014, 'JumpOrange', olha((-side * 0.5, 0.1, -1)) @ np.diag([-1.0, 1, 1]), o + (side * 0.142, -0.03, -0.03))
    p.aro(o + (0, -0.026, -0.113), olha((0, -0.05, -1)), 0.023, 0.017, 0.0115, 'CactusFlower', 10, 5)
    p.adesivo(oval(0.018, 0.013, 8), 0.005, 'CharMouth', tras, o + (0, -0.026, -0.108))
    for x, y, z, r in ((-0.168, -0.02, -0.075, 0.012), (-0.158, 0.035, -0.082, 0.009), (-0.17, 0.08, -0.076, 0.014), (0.166, 0.095, -0.078, 0.01), (0.03, 0.2, 0.01, 0.018), (0.075, 0.215, -0.03, 0.013), (-0.04, 0.205, -0.03, 0.012)): p.bola(c + (x, y, z), r, 'White' if r < 0.011 else 'Glass', None, 4, 6)
    for x, size, tom in ((0.165, 0.2, 'LeafMid'), (0.185, 0.14, 'LeafLight'), (-0.172, 0.12, 'LeafMid')):
        alga = [c + (x + math.sin(t * 7 + x * 30) * 0.011, -h + 0.03 + size * t, -0.06 + 0.02 * t) for t in np.linspace(0, 1, 6)]
        p.cano(alga, [(0.012, 0.005), (0.016, 0.006), (0.012, 0.005), (0.016, 0.006), (0.01, 0.005), (0.002, 0.002)], tom, 4, 70)
    p.adesivo(estrela(0.04, 5, 0.52), 0.012, 'CrabRed', tras @ euler(0, 0, 14), c + (-0.145, -0.112, -d - 0.004))
    for x, y, s, g in ((-0.13, 0.085, 0.1, 0.012), (-0.1, 0.095, 0.075, 0.005)): p.chapinha([(-s * 0.35 - g, -s * 0.5), (-s * 0.35 + g, -s * 0.5), (s * 0.35 + g, s * 0.5), (s * 0.35 - g, s * 0.5)], 0.0015, 'White', tras, c + (x, y, -d - 0.004))
    p.torno(c + (-0.13, h + 0.006, 0.04), (0, 1, 0), ((0.02, 0), (0.02, 0.02), (0.014, 0.026), (0.013, 0.04)), 'Black', 8)
    tubo = curva([c + (-0.13, h + 0.04, 0.04), c + (-0.17, h + 0.075, 0.03), c + (-0.235, h + 0.02, 0.0), c + (-0.245, -0.05, 0), c + (-0.225, -0.15, 0.0)], 10)
    p.cano(tubo, 0.0085, 'CharLace', 5, 80)
    p.bloco(c + (-0.225, -0.165, 0), (0.05, 0.075, 0.07), 0.014, 'ClothRed', None, 1)
    p.torno(c + (-0.225, -0.16, -0.034), (0, 0, -1), ((0.014, 0), (0.014, 0.008), (0.009, 0.01)), 'ClothYellow', 8)
    p.bloco((0, 1.11, -0.215), (0.25, 0.28, 0.08), 0.025, 'ClothNavy', None, 1)
    alcas(p, 'ClothNavy', 'ClothBlue', 0.048, 0.015, 0.135, 1.25, -0.2, 1.13, None, 'MetalLight', 9, raiz=0.085)
    return p


def drone():
    p = Peca()
    o = np.array((0, 1.13, -0.335))
    casco_, escuro, claro, ferro = 'ClothOlive', 'OliveDark', 'OliveLight', 'MetalDark'
    p.placa([(-0.075, 0.155), (0.075, 0.155), (0.118, 0.09), (0.105, -0.1), (0.055, -0.165), (-0.055, -0.165), (-0.105, -0.1), (-0.118, 0.09)], 0.1, casco_, tras, o, 0.018, None, None, 30)
    p.placa([(-0.06, 0.13), (0.06, 0.13), (0.094, 0.08), (-0.094, 0.08)], 0.02, escuro, tras, o + (0, 0.008, -0.052), 0.005, smooth=20)
    p.placa([(-0.082, -0.092), (0.082, -0.092), (0.045, -0.147), (-0.045, -0.147)], 0.02, escuro, tras, o + (0, 0, -0.052), 0.005, smooth=20)
    for sx in (-1, 1):
        for sy in (-1, 1):
            hub = o + (sx * 0.262, sy * 0.2, -0.012)
            p.cano([o + (sx * 0.07, sy * 0.065, 0), o + (sx * 0.17, sy * 0.13, -0.002), hub], [(0.026, 0.022), (0.02, 0.018), (0.021, 0.018)], ferro, 6, 40)
            p.cano([o + (sx * 0.12, sy * 0.099, 0), o + (sx * 0.15, sy * 0.119, -0.001)], [(0.027, 0.025)] * 2, 'Hazard', 6, 40)
            p.torno(hub + (0, 0, 0.03), (0, 0, -1), ((0.026, 0), (0.03, 0.006), (0.03, 0.045), (0.022, 0.054)), claro, 7, 40)
            inicio = len(p.faces)
            p.aro(hub + (0, 0, -0.03), np.eye(3), 0.121, 0.121, (0.0095, 0.02), ferro, 16, 4)
            for f in range(inicio, len(p.faces)):
                if (f - inicio) // 8 // 2 % 2: p.colors[f] = 'Hazard'
            for k in range(3):
                a = 40 + k * 120 + sx * 25 + sy * 13
                p.chapinha([(-0.009, 0), (0.009, 0), (0.021, 0.045), (0.017, 0.1), (0.002, 0.108), (-0.011, 0.1), (-0.008, 0.045)], 0.006, 'SteelGrayLight', tras @ euler(0, 14, a), hub + (0, 0, -0.036))
            p.torno(hub + (0, 0, -0.022), (0, 0, -1), ((0.02, 0), (0.02, 0.014), (0.01, 0.026)), 'JumpOrange', 6, 50)
    olho = o + (0, 0.0, -0.05)
    p.torno(olho, (0, 0, -1), ((0.084, 0), (0.088, 0.01), (0.086, 0.034), (0.072, 0.044), (0.07, 0.036)), ferro, 16, 40)
    p.bola(olho + (0, 0, -0.026), (0.071, 0.071, 0.036), 'EyeBlack', None, 6, 14)
    p.torno(olho + (0, 0, -0.048), (0, 0, -1), ((0.046, 0), (0.046, 0.008), (0.04, 0.0125)), 'LightBladeRed', 14, 50)
    p.torno(olho + (0, 0, -0.054), (0, 0, -1), ((0.024, 0), (0.024, 0.009), (0.017, 0.0125)), 'EyeBlack', 9, 50)
    p.bola(olho + (0.017, 0.022, -0.064), (0.0105, 0.0105, 0.006), 'White', None, 4, 8)
    palpebra = []
    for i in range(5):
        lat = math.radians(8 + i * 21)
        palpebra.append([olho + np.array((math.cos(a) * 0.081 * math.cos(lat - math.radians(8)) if i < 4 else 0.0, 0.026 + 0.058 * math.sin(lat) + 0.012 * math.cos(a) * 0, -0.026 - math.sin(a) * 0.052 * math.cos(lat))) for a in np.linspace(0, math.pi, 9)])
    p.sheet(palpebra, claro, 'corpo', 0.009, 60)
    p.cano([olho + (math.cos(a) * 0.083, 0.03, -0.026 - math.sin(a) * 0.055) for a in np.linspace(0, math.pi, 9)], 0.0075, escuro, 4, 80)
    for i in range(5): p.ficha(o + (-0.028 + i * 0.012, -0.119, -0.0635), (0.0045, 0.026, 0.005), 'CharTeeth', euler(0, 180, 0) @ euler(0, 0, 0 if i < 4 else 0), 0.001)
    p.ficha(o + (-0.01, -0.119, -0.066), (0.062, 0.0045, 0.005), 'CharTeeth', euler(0, 180, 0) @ euler(0, 0, -18), 0.001)
    p.adesivo(estrela(0.026, 5, 0.48), 0.005, 'CharTeeth', tras, o + (0, 0.112, -0.0615))
    for sx in (-1, 1):
        base = o + (sx * 0.052, -0.2, -0.025)
        p.torno(base + (0, 0.1, 0), (0, -1, 0), ((0.021, 0), (0.024, 0.006), (0.024, 0.1), (0.022, 0.104), (0.017, 0.13), (0.004, 0.152)), 'SnowMid', 9, 40, ['MetalDark', 'SnowMid', 'ClothRed', 'ClothRed', 'ClothRed'])
        for a in (0, 90, 180, 270): p.chapinha([(0.02, 0.07), (0.046, 0.094), (0.046, 0.066), (0.022, 0.035)], 0.006, ferro, euler(0, a + 45, 0), base)
        p.bloco(base + (0, 0.05, 0.02), (0.03, 0.05, 0.04), 0.006, escuro, None, 1)
        antena = [o + (sx * 0.055, 0.15, 0.01), o + (sx * 0.075, 0.24, 0.0)]
        p.cano(antena, [0.007, 0.0045], ferro, 5)
        p.bola(antena[1], 0.0125, 'Red' if sx < 0 else 'LureGlow', None, 3, 6)
    p.bloco((0, 1.13, -0.23), (0.17, 0.25, 0.11), 0.03, escuro, None, 1)
    alcas(p, escuro, None, 0.05, 0.015, 0.138, 1.26, -0.2, 1.12, casco_, 'MetalLight', 9, raiz=0.055)
    return p


def escudo():
    p = Peca()
    o, raio = np.array((0, 1.1, -0.36)), 0.272

    def cupula(q): return np.array([q[0], q[1], q[2] + 0.05 * (1 - (q[0] ** 2 + q[1] ** 2) / raio ** 2)])
    for side in (-1, 1):
        m = Peca()
        m.cano(curva([(0, -0.44, 0), (0.008, -0.2, 0), (-0.004, 0.05, 0), (0, 0.42, 0)], 5), [(0.021, 0.017)] * 5, 'WoodDark', 7, 60)
        for y in (-0.405, -0.36, 0.245): m.torno((0.002, y, 0), (0.12, 1, 0), ((0.021, 0), (0.026, 0.006), (0.026, 0.034), (0.021, 0.04)), 'CharLeatherDark', 6, 50, flat=0.85)
        m.torno((0, -0.46, 0), (0, 1, 0), ((0.015, 0), (0.028, 0.012), (0.028, 0.03), (0.02, 0.04)), 'Brass', 8, 40)
        lamina = [(-0.035, 0.03), (0.0, 0.048), (0.07, 0.05), (0.13, 0.095), (0.178, 0.12), (0.19, 0.04), (0.186, -0.05), (0.16, -0.14), (0.125, -0.175), (0.115, -0.1), (0.075, -0.04), (0.0, -0.045), (-0.035, -0.03)]
        m.placa(np.array(lamina), 0.034, 'SteelGrayDark', tras, (0, 0.37, 0), 0.01, None, 'SteelGrayDark', 25)
        fio = [(0.15, 0.096), (0.178, 0.12), (0.205, 0.045), (0.201, -0.05), (0.172, -0.15), (0.125, -0.175), (0.136, -0.12), (0.155, -0.04), (0.157, 0.03)]
        m.placa(np.array(fio), 0.018, 'SnowMid', tras, (0, 0.37, 0), 0.006, smooth=20)
        m.adesivo([(0.02, 0.0), (0.05, 0.026), (0.085, 0.022), (0.105, 0.05), (0.11, 0.0), (0.1, -0.06), (0.085, -0.012), (0.05, -0.024)], 0.005, 'Brass', tras, (0, 0.37, -0.0165))
        m.placa([(-0.03, 0.02), (-0.075, 0.012), (-0.1, -0.02), (-0.07, -0.016), (-0.03, -0.022)], 0.024, 'SteelGrayDark', tras, (0, 0.37, 0), 0.006, smooth=25)
        m.cano([(0, 0.41, 0), (0, 0.435, 0)], (0.026, 0.021), 'Brass', 7)
        if side < 0: m = Peca().espelha(m)
        m.points = m.points * np.array((1.12, 1.1, 1))
        m.giro(euler(0, 0, -41 * side), (0, 0, 0), (0, 1.115, -0.275 if side > 0 else -0.315))
        p.join(m)
    p.placa(oval(raio - 0.006, raio - 0.006, 24), 0.03, 'WoodDark', tras, o + (0, 0, 0.012), 0.006, smooth=40)
    for k in range(8):
        a0, a1 = math.radians(k * 45 + 1.6), math.radians(k * 45 + 43.4)
        fora = [(math.sin(a) * 0.243, math.cos(a) * 0.243) for a in np.linspace(a0, a1, 5)]
        meio_ = [(math.sin(a) * 0.17, math.cos(a) * 0.17) for a in (a1,)]
        dentro = [(math.sin(a) * 0.085, math.cos(a) * 0.085) for a in (a1, a0)]
        outro = [(math.sin(a0) * 0.17, math.cos(a0) * 0.17)]
        p.adesivo(np.array(fora + meio_ + dentro + outro), 0.012, 'RoofBlue' if k % 2 else 'CharFur', tras, o + (0, 0, -0.006), cupula, 20)
    aro_ = [[o + np.array((math.sin(a) * r, math.cos(a) * r, z)) for r, z in ((0.236, -0.018), (0.248, -0.037), (0.274, -0.031), (0.284, -0.004), (0.262, 0.026))] for a in np.linspace(0, math.tau, 25)]
    p.grade(aro_, 'MetalPlateDark', True, False, 60)
    for k in range(8):
        a = math.radians(k * 45 + 22.5)
        p.bola(o + (math.sin(a) * 0.259, math.cos(a) * 0.259, -0.034), (0.0145, 0.0145, 0.011), 'Brass', None, 3, 6)
    p.torno(o + (0, 0, -0.03), (0, 0, -1), ((0.1, 0), (0.104, 0.01), (0.1, 0.03), (0.088, 0.038)), 'BrassDark', 16, 40)
    j = Peca()
    clay = Clay(0.0078)
    clay.crisp = 0.034
    clay.tint = 'Brass'
    clay.ball((0, 0, 0), (0.08, 0.082, 0.048), k=0.02)
    clay.ball((0.032, 0.03, -0.034), (0.034, 0.017, 0.02), k=0.018, both=True)
    clay.cone((0, -0.012, -0.02), (0, -0.042, -0.09), 0.05, 0.042, k=0.025)
    clay.ball((0, -0.088, -0.05), (0.036, 0.022, 0.034), k=0.012)
    clay.cone((0.058, 0.044, 0.0), (0.112, 0.062, -0.014), 0.027, 0.007, k=0.012, both=True)
    clay.tint = 'BrassDark'
    clay.ball((0, -0.043, -0.128), (0.047, 0.036, 0.014), k=0.005)
    clay.tint = None
    clay.paint('Black', inside(*pair(brush((0.017, -0.042, -0.143), (0.0095, 0.014, 0.014))), *pair(brush((0.04, 0.005, -0.045), (0.02, 0.014, 0.025)))))
    j.massa(clay, 420, 'Brass', True)
    for side in (-1, 1): j.adesivo(oval(0.0095, 0.0135, 7) + (side * 0.017, 0), 0.003, 'Black', tras, (0, -0.042, -0.1415))
    for side in (-1, 1):
        presa = curva([(side * 0.03, -0.078, -0.082), (side * 0.076, -0.084, -0.1), (side * 0.1, -0.038, -0.106), (side * 0.088, 0.016, -0.1)], 6)
        j.cano(presa, [0.016, 0.017, 0.0155, 0.0125, 0.008, 0.0015], 'CharTeeth', 6, 80)
    for i in range(5): j.spike((math.sin(math.radians(i * 22 - 44)) * 0.05, 0.05 + math.cos(math.radians(i * 22 - 44)) * 0.018, -0.012), (math.sin(math.radians(i * 22 - 44)) * 0.095, 0.05 + math.cos(math.radians(i * 22 - 44)) * 0.075, -0.004), 0.018, 'BrassDark', 'corpo', 4, (0, 0, 0), 40, False, 1)
    j.aro((0, -0.084, -0.13), olha((0, 0.25, -1)), 0.024, 0.026, 0.006, 'SteelGrayLight', 10, 4)
    j.points = j.points * np.array((1.12, 1.12, 0.92))
    j.giro(np.eye(3), (0, 0, 0), o + (0, 0.004, -0.082))
    p.join(j)
    fl = Peca()
    fl.cano([(0, 0, 0), (0, 0.23, 0)], 0.0068, 'PlankLight', 6)
    for k in range(3): fl.chapinha([(0.005, 0.15), (0.034, 0.172), (0.034, 0.222), (0.005, 0.205)], 0.005, 'ClothRed' if k else 'CharLace', euler(0, k * 120 + 30, 0), (0, 0, 0))
    fl.torno((0, 0.225, 0), (0, 1, 0), ((0.009, 0), (0.009, 0.012), (0.005, 0.016)), 'Black', 6)
    ponta = o + (0.16, -0.115, -0.035)
    fl.giro(olha((1, 0.2, 0.3), unit(np.array((0.32, -0.12, -1)))), (0, 0, 0), ponta)
    p.join(fl)
    for a, b in (((-0.19, 0.115), (-0.1, 0.175)), ((-0.175, 0.09), (-0.115, 0.13))):
        a, b = np.array(a), np.array(b)
        n = np.array((-(b - a)[1], (b - a)[0])) / np.linalg.norm(b - a)
        z = -0.044
        p.adesivo([a, (a + b) / 2 + n * 0.007, b, (a + b) / 2 - n * 0.007], 0.0145, 'CharLeatherDark', tras, o + (0, 0, -0.006), cupula)
    p.bloco((0, 1.12, -0.225), (0.2, 0.22, 0.1), 0.03, 'CharLeatherDark', None, 1)
    alcas(p, 'CharLeatherDark', 'Leather', 0.048, 0.015, 0.135, 1.25, -0.2, 1.13, None, 'Brass', 9, raiz=0.09)
    return p


def foice():
    p = Peca()
    q = Peca()
    aco, brilho, osso = 'SlateDark', 'LichGlow', 'Bone'
    cabo = curva([(0.026, -0.6, 0), (-0.01, -0.4, 0.004), (0.014, -0.18, 0), (-0.012, 0.08, 0.004), (0.006, 0.3, 0), (0, 0.53, 0)], 12)
    q.cano(cabo, [0.019, 0.024, 0.0205, 0.0225, 0.02, 0.0235, 0.02, 0.0225, 0.02, 0.0235, 0.021, 0.024], 'RootDark', 6, 60)
    q.spike((0.026, -0.58, 0), (0.036, -0.72, 0), 0.027, 'MetalPlate', 'corpo', 6, (0, 0, 0), 30, False, 2)
    q.torno((0.026, -0.6, 0), (-0.1, 1, 0), ((0.026, 0), (0.034, 0.008), (0.034, 0.028), (0.025, 0.036)), 'BrassDark', 8, 40)
    for y0, n in ((-0.01, 3), (0.27, 3)):
        for i in range(n): q.torno((0.0, y0 + i * 0.034, 0), (0.0, 1, 0.24 * (1 if i % 2 else -1)), ((0.0245, 0), (0.03, 0.006), (0.03, 0.03), (0.0245, 0.036)), 'MummyCloth' if i % 2 else osso, 6, 50)
    costa = curva([(0.05, 0.5), (-0.08, 0.575), (-0.25, 0.575), (-0.42, 0.49), (-0.55, 0.33), (-0.615, 0.12)], 15)
    corte = curva([(0.02, 0.4), (-0.1, 0.425), (-0.24, 0.41), (-0.38, 0.335), (-0.5, 0.22), (-0.615, 0.12)], 15)
    fio = corte + (costa - corte) * 0.34
    q.placa(np.concatenate([costa[:-1], [costa[-1] * 0.5 + fio[-2] * 0.5], fio[:-1][::-1]]), 0.036, aco, tras, (0, 0, 0), 0.01, None, 'MetalPlateDark', 25)
    points, faces = [], []
    for k in range(len(corte)): points += [np.array((*corte[k], 0)), np.array((*fio[k], -0.021)), np.array((*fio[k], 0.021))]
    for k in range(len(corte) - 1):
        a, d = k * 3, k * 3 + 3
        faces += [(a, d, d + 1), (a, d + 1, a + 1), (a, a + 2, d + 2), (a, d + 2, d), (a + 1, d + 1, d + 2), (a + 1, d + 2, a + 2)]
    last = (len(corte) - 1) * 3
    q.solido(points, faces + [(0, 1, 2), (last, last + 2, last + 1)], brilho, 25)
    for k, r in ((4, 0.023), (6, 0.026), (8, 0.021)):
        centro = np.array((*(fio[k] * 0.45 + costa[k] * 0.55), 0))
        for face in (-1, 1):
            q.adesivo(oval(r, r, 8), 0.0215, 'MetalPlateDark', np.diag([1.0, 1, face]), centro)
            q.adesivo(oval(r * 0.62, r * 0.62, 8), 0.0245, brilho, np.diag([1.0, 1, face]), centro)
    for i in range(7):
        t = i * 1.8 + 1.0
        k = int(t)
        a = costa[k] + (costa[k + 1] - costa[k]) * (t - k)
        rumo = unit(costa[k + 1] - costa[k])
        fora = np.array((rumo[1], -rumo[0]))
        size = 1 - i * 0.07
        frame = np.stack([np.array((*rumo, 0)), np.array((*fora, 0)), np.array((0, 0, 1.0))], axis=1)
        q.bloco((*(a + fora * 0.004), 0), (0.045 * size, 0.036 * size, 0.058 * size), 0.012 * size, osso, frame, 1, smooth=60)
        q.spike((*(a + fora * 0.012), 0), (*(a + fora * 0.062 * size + rumo * 0.026), 0), 0.0135 * size, osso, 'corpo', 5, (0, 0, 0), 70, False, 1)
    q.giro(euler(0, 0, 21), (0, 0, 0), (0.0, 1.1, -0.35))
    p.join(q)
    j = np.array((-0.182, 1.565, -0.385))
    clay = Clay(0.0078)
    clay.crisp = 0.03
    clay.tint = osso
    clay.ball((0, 0, 0), (0.07, 0.064, 0.05), k=0.02)
    clay.cone((0, -0.03, -0.012), (0, -0.115, -0.012), 0.046, 0.026, k=0.03)
    clay.ball((0.034, -0.008, -0.044), (0.021, 0.02, 0.026), k=0.005, both=True, cut=True)
    clay.ball((0.012, -0.102, -0.038), (0.0075, 0.014, 0.012), k=0.004, both=True, cut=True)
    clay.tint = None
    clay.paint('Black', inside(*pair(brush((0.034, -0.008, -0.032), (0.022, 0.021, 0.022))), *pair(brush((0.012, -0.102, -0.034), (0.008, 0.0145, 0.012)))))
    c = Peca()
    c.massa(clay, 280, osso, True)
    for side in (-1, 1):
        c.bola((side * 0.034, -0.008, -0.033), 0.0095, brilho, None, 4, 6)
        chifre = curva([(side * 0.045, 0.035, 0.0), (side * 0.1, 0.07, 0.004), (side * 0.135, 0.02, -0.014), (side * 0.108, -0.04, -0.034), (side * 0.076, -0.026, -0.05)], 9)
        c.cano(chifre, np.linspace(0.026, 0.004, 9), 'BarkGray', 6, 35, tones=['BarkGray', 'AshBark'] * 4)
    c.giro(euler(0, 0, 13), (0, 0, 0), j)
    p.join(c)
    alma = Clay(0.0082)
    alma.crisp = 0.03
    alma.tint = 'Snow'
    alma.ball((0, 0.02, 0), (0.092, 0.092, 0.068), k=0.02)
    alma.ball((0, -0.05, 0.0), (0.082, 0.07, 0.06), k=0.03)
    alma.chain([(0.0, -0.09, 0), (0.028, -0.165, 0.004), (-0.004, -0.225, 0.0), (0.012, -0.275, -0.004)], [0.058, 0.04, 0.024, 0.008], k=0.03)
    alma.chain([(-0.06, -0.03, -0.028), (-0.118, -0.015, -0.055), (-0.148, 0.004, -0.045)], [0.026, 0.024, 0.025], k=0.02)
    alma.chain([(-0.05, -0.075, -0.02), (-0.105, -0.085, -0.055), (-0.14, -0.078, -0.05)], [0.024, 0.022, 0.023], k=0.02)
    alma.tint = None
    alma.paint('Frost', lambda s: -s[:, 1] - 0.165 + 0.012 * np.sin(s[:, 0] * 90))
    a_ = Peca()
    a_.massa(alma, 330, 'Snow')
    for side in (-1, 1):
        a_.bola((side * 0.034 + 0.004, 0.03, -0.06), (0.0145, 0.0205, 0.0095), 'EyeBlack', None, 5, 8)
        a_.bola((side * 0.034, 0.037, -0.0685), 0.0052, 'White', None, 4, 6)
        a_.bola((side * 0.06 + 0.004, 0.004, -0.053), (0.0135, 0.0085, 0.006), 'CharBlush', euler(0, -side * 30, 0), 4, 7)
    a_.bola((0.004, 0.004, -0.0665), (0.0095, 0.0115, 0.006), 'CharMouth', None, 4, 8)
    a_.giro(euler(0, 0, 8), (0, 0, 0), (0.225, 0.93, -0.36))
    p.join(a_)
    p.bloco((-0.02, 1.13, -0.225), (0.15, 0.3, 0.1), 0.03, 'ClothBlack', euler(0, 0, 21), 1)
    for y in (0.115, -0.085): p.bloco(np.array((-0.0, 1.1, -0.305)) + euler(0, 0, 21) @ np.array((0.0, y, 0)), (0.062, 0.03, 0.09), 0.01, 'MetalPlate', euler(0, 0, 21), 1)
    bandoleira(p, -1, 'ClothBlack', 0.054, 0.015, 'SlateDark', 'MetalLight', None, ((0.1, 1.27, -0.2), (0.215, 0.98, -0.175), (0.06, 1.02, -0.215)), 17)
    return p


def caixao():
    p = Peca()
    q = Peca()
    forma = np.array([(-0.098, 0.325), (0.098, 0.325), (0.182, 0.165), (0.108, -0.335), (-0.108, -0.335), (-0.182, 0.165)])
    tabua, escuro, ouro = 'TimberRedDark', 'RootDark', 'Brass'
    q.placa(forma, 0.135, escuro, tras, (0, 0, 0.0), 0.01, None, 'BarkDark', 20)
    q.placa(recuo(forma, 0.014), 0.01, 'Black', tras, (0, 0, -0.067), 0.002)
    for i, y in enumerate((0.02, -0.22)):
        half = np.interp(y, [-0.335, 0.165, 0.325], [0.108, 0.182, 0.098])
        for side in (-1, 1): q.bloco((side * (half + 0.004), y, 0.0), (0.02, 0.05, 0.142), 0.005, 'BrassDark', euler(0, 0, -side * (8.4 if y < 0.165 else -27)), 1)
    t = Peca()
    t.placa(forma * 1.045, 0.03, ouro, tras, (0, 0, 0), 0.006, escuro, 'BrassDark', 20)
    t.placa(recuo(forma * 1.045, 0.014), 0.034, tabua, tras, (0, 0, -0.004), 0.006, None, None, 20)
    t.placa(recuo(forma * 1.045, 0.044), 0.012, ouro, tras, (0, 0, -0.022), 0.003, smooth=20)
    t.placa(recuo(forma * 1.045, 0.052), 0.016, 'Velvet', tras, (0, 0, -0.023), 0.004, smooth=20)
    s = np.array((0, 0.165, -0.034))
    cranio = [(-0.058, 0.03), (-0.04, 0.062), (0, 0.074), (0.04, 0.062), (0.058, 0.03), (0.056, -0.004), (0.034, -0.026), (0.03, -0.056), (-0.03, -0.056), (-0.034, -0.026), (-0.056, -0.004)]
    t.placa(cranio, 0.02, ouro, tras, s, 0.006, smooth=40)
    for side in (-1, 1): t.adesivo(oval(0.0165, 0.0185, 8) + (side * 0.025, 0.012), 0.004, 'Black', tras, s + (0, 0, -0.01))
    t.adesivo([(-0.007, -0.018), (0.007, -0.018), (0, -0.004)], 0.004, 'Black', tras, s + (0, 0, -0.01))
    for x in (-0.014, 0, 0.014): t.ficha(s + (x, -0.046, -0.013), (0.0035, 0.018, 0.005), 'Black', euler(0, 180, 0), 0.0005)
    t.giro(euler(0, 0, -14.5), (0.09, -0.335, 0), (0.022, 0, -0.092))
    q.join(t)
    for x, y in ((-0.13, 0.182), (-0.082, 0.19)):
        q.bola((x, y, -0.0765), (0.0165, 0.02, 0.006), 'LichGlow', None, 5, 9)
        q.bola((x + 0.004, y - 0.002, -0.0825), (0.006, 0.0095, 0.003), 'Black', None, 4, 6)
    for base, dobra, ponta, r in (((-0.092, 0.092), (-0.052, 0.112), (0.006, 0.122), 0.0118), ((-0.09, 0.066), (-0.046, 0.075), (0.02, 0.078), 0.0125), ((-0.09, 0.04), (-0.05, 0.038), (0.012, 0.032), 0.0122), ((-0.092, 0.016), (-0.058, 0.004), (-0.008, -0.01), 0.0108)):
        a, c_, d_ = np.array((*base, -0.096)), np.array((*dobra, -0.15)), np.array((*ponta, -0.124))
        q.cano([a, a * 0.5 + c_ * 0.5, c_, c_ * 0.66 + d_ * 0.34 + (0, 0, -0.006), c_ * 0.4 + d_ * 0.6 + (0, 0, -0.006), c_ * 0.18 + d_ * 0.82 + (0, 0, -0.003), d_], [r, r * 0.62, r * 1.12, r * 0.6, r, r * 0.6, r * 0.55], 'Bone', 5, 60)
    q.bloco((-0.112, 0.054, -0.083), (0.052, 0.098, 0.036), 0.014, 'Bone', euler(0, 0, 4), 1, smooth=60)
    caminho = curva([(-0.17, -0.03, 0.05), (-0.176, -0.045, -0.06), (-0.12, -0.07, -0.136), (0, -0.1, -0.142), (0.12, -0.09, -0.138), (0.215, -0.062, -0.132), (0.254, -0.042, -0.09), (0.2, -0.03, -0.02)], 40)
    corrente(q, caminho, 13, 0.026, 0.0062, 'SteelGrayLight', lambda s: (0.0, 0, -1) if -0.13 < s[0] < 0.225 else (np.sign(s[0]), 0, -0.2), ['SteelGrayLight', 'MetalPlate'])
    trava = np.array((0.004, -0.14, -0.158))
    q.aro(trava + (0, 0.032, 0), olha((0, 0, -1)), 0.024, 0.032, 0.0075, 'SteelGrayLight', 10, 5)
    q.bloco(trava, (0.08, 0.068, 0.036), 0.012, 'Gold', None, 1)
    q.adesivo(oval(0.0105, 0.0105, 8) + (0, 0.006), 0.0035, 'Black', tras, trava + (0, 0, -0.0165))
    q.adesivo([(-0.004, 0.002), (0.004, 0.002), (0.0075, -0.02), (-0.0075, -0.02)], 0.003, 'Black', tras, trava + (0, 0, -0.0165))
    for x, alto, r in ((-0.066, 0.066, 0.0225), (-0.012, 0.1, 0.025), (0.042, 0.05, 0.022)):
        base = np.array((x, 0.32, -0.01))
        q.torno(base, (0, 1, 0), ((r * 1.5, 0), (r * 1.35, 0.01), (r * 1.05, 0.016), (r, alto), (r * 0.8, alto + 0.005)), 'MushroomCream', 7, 50)
        q.cano([base + (r * 0.95, alto, -0.006), base + (r * 1.12, alto * 0.62, -0.008), base + (r * 1.1, alto * 0.42, -0.008)], [0.006, 0.0075, 0.009], 'White', 4, 80)
        q.cano([base + (0, alto, 0), base + (0, alto + 0.018, 0)], 0.003, 'Black', 4)
        q.torno(base + (0, alto + 0.01, 0), (0.06, 1, 0), ((0.004, 0), (0.0125, 0.012), (0.0105, 0.026), (0.001, 0.05)), 'Fire', 7, 70, ['Flash', 'Fire', 'Fire'])
    q.giro(euler(0, 0, 5), (0, 0, 0), (0, 1.045, -0.328))
    p.join(q)
    p.bloco((0, 1.1, -0.22), (0.2, 0.3, 0.09), 0.025, 'ClothBlack', None, 1)
    alcas(p, 'ClothBlack', 'Velvet', 0.048, 0.015, 0.135, 1.25, -0.2, 1.13, None, 'Brass', 9, raiz=0.07)
    return p


def laminas():
    p = Peca()
    o = np.array((0, 1.16, -0.325))

    def lamina_(cor, tamanho):
        q = Peca()
        def anel(y, w, t): return [(w, y, 0), (0, y, t), (-w, y, 0), (0, y, -t)]
        q.grade([anel(y * tamanho, w, t) for y, w, t in ((0, 0.026, 0.012), (0.1, 0.034, 0.016), (0.2, 0.027, 0.0165), (0.62, 0.043, 0.0165), (0.8, 0.036, 0.013), (1.0, 0.0012, 0.001))], cor, smooth=20)
        for face in (-1, 1): q.solido([(0.0, 0.07 * tamanho, face * 0.011), (0.013, 0.28 * tamanho, face * 0.0145), (0.016, 0.62 * tamanho, face * 0.0125), (0.0, 0.88 * tamanho, face * 0.0105), (-0.016, 0.62 * tamanho, face * 0.0125), (-0.013, 0.28 * tamanho, face * 0.0145), (0, 0.5 * tamanho, face * 0.0225)], [(k, (k + 1) % 6, 6) for k in range(6)] + [(0, 2, 1), (0, 3, 2), (0, 4, 3), (0, 5, 4)], 'White', 20)
        guarda = [(0, 0.028), (0.026, 0.006), (0.058, 0.036), (0.05, -0.01), (0.02, -0.026), (0, -0.018), (-0.02, -0.026), (-0.05, -0.01), (-0.058, 0.036), (-0.026, 0.006)]
        q.placa(guarda, 0.03, 'Gold', tras, (0, 0, 0), 0.007, smooth=30)
        q.cano([(0, -0.02, 0), (0, -0.085, 0)], (0.0125, 0.0105), 'ClothBlack', 6, 60)
        q.crystal((0, -0.08, 0), (0, -0.118, 0), 0.016, cor, 'corpo', 5, 0.4)
        return q
    for i, (angulo, tamanho, cor) in enumerate(((31, 0.42, 'Neon'), (62, 0.45, 'Magic'), (93, 0.4, 'LightBlade'), (124, 0.33, 'Crystal'))):
        for side in (-1, 1):
            q = lamina_(cor, tamanho)
            q.points = q.points + (0, 0.25, 0)
            q.giro(euler(0, 0, -angulo * side) @ euler(-9 if i else -13, 0, 0), (0, 0, 0), o + (0, 0, -0.012 * (i % 2) - 0.004 * (side > 0)))
            p.join(q)
    p.torno(o + (0, 0, 0.03), (0, 0, -1), ((0.085, 0), (0.092, 0.012), (0.09, 0.034), (0.075, 0.042)), 'ClothBlack', 20, 40)
    p.aro(o + (0, 0, -0.004), tras, 0.102, 0.102, 0.0115, 'Gold', 24, 6)
    p.placa(estrela(0.074, 4, 0.3), 0.024, 'Neon', tras, o + (0, 0, -0.018), 0.005, smooth=20, dome=0.012)
    p.placa(estrela(0.046, 4, 0.36), 0.02, 'LightBlade', tras @ euler(0, 0, 45), o + (0, 0, -0.014), 0.004, smooth=20, dome=0.006)
    p.bola(o + (0, 0, -0.038), 0.0155, 'White', None, 5, 8)
    for i in range(8):
        a = math.radians(i * 45 + 22.5)
        way = np.array((math.sin(a), math.cos(a), 0))
        if way[1] > 0.99: continue
        p.crystal(o + way * 0.128 + (0, 0, -0.008), o + way * 0.176 + (0, 0, -0.008), 0.0105, 'Gold', 'corpo', 4, 0.4)
    p.bloco((0, 1.15, -0.23), (0.15, 0.2, 0.12), 0.03, 'ClothBlack', None, 1)
    alcas(p, 'ClothBlack', 'FleaDark', 0.044, 0.014, 0.13, 1.25, -0.19, 1.13, None, 'Gold', 9, raiz=0.06)
    return p


def botijao():
    p = Peca()
    azul, fita = 'ClothBlue', 'SteelGrayLight'
    for side in (-1, 1):
        base = np.array((side * 0.113, 0.875, -0.338))
        p.torno(base, (0, 1, 0), ((0.05, 0.0), (0.09, 0.014), (0.109, 0.055), (0.11, 0.165), (0.1155, 0.17), (0.1155, 0.186), (0.11, 0.191), (0.109, 0.3), (0.09, 0.345), (0.03, 0.37)), azul, 14, 50, [azul, azul, azul, 'Stained', 'Stained', 'Stained', azul, azul, azul])
        topo = base + (0, 0.35, 0)
        for k in range(3):
            a = math.radians(k * 120 + 60)
            fora = np.array((math.sin(a), 0, math.cos(a)))
            p.ficha(topo + fora * 0.064 + (0, 0.03, 0), (0.042, 0.075, 0.013), azul, np.stack([np.cross((0, 1, 0), fora), np.array((0, 1.0, 0)), fora], axis=1), 0.003)
        p.aro(topo + (0, 0.07, 0), mesa, 0.067, 0.067, (0.0085, 0.013), azul, 12, 4)
        p.torno(topo + (0, 0.014, 0), (0, 1, 0), ((0.022, 0), (0.022, 0.014), (0.013, 0.018), (0.013, 0.05)), 'Brass', 7)
        p.torno(topo + (0, 0.06, 0), (0, 1, 0), ((0.03, 0), (0.034, 0.006), (0.034, 0.016), (0.028, 0.022)), 'Red', 8, 30)
        p.torno(base + (0, 0.012, 0), (0, -1, 0), ((0.04, 0), (0.036, 0.022), (0.048, 0.045), (0.078, 0.1), (0.07, 0.102), (0.05, 0.07)), 'MetalDark', 12, 50, ['MetalDark', 'MetalPlate', 'MetalPlateDark', 'MetalPlateDark', 'DrillHot'])
        fogo = [base + (0, -0.07, 0), base + (0, -0.125, 0), base + (side * 0.006, -0.19, 0), base + (-side * 0.01, -0.265, -0.008), base + (side * 0.014, -0.345, -0.004)]
        p.cano(fogo, [0.052, 0.062, 0.05, 0.028, 0.003], 'Fire', 8, 80, tones=['Flash', 'ClothYellow', 'Fire', 'Ember'])
        for k in range(4):
            a = math.radians(k * 90 + 45 + side * 14)
            fora = np.array((math.sin(a), 0, math.cos(a)))
            p.cano([base + fora * 0.045 + (0, -0.09, 0), base + fora * 0.07 + (0, -0.15, 0), base + fora * 0.09 + (0, -0.24 + 0.035 * (k % 2), 0)], [0.022, 0.026, 0.002], 'Fire', 4, 80, tones=['ClothYellow', 'Ember'])
        papel = [(0.0, 0.1), (0.085, -0.03), (0.095, -0.115), (0.05, -0.085), (0.0, -0.075)]
        p.chapinha([(side * x, y) for x, y in papel], 0.016, 'CharCanvas', tras, base + (side * 0.106, 0.09, -0.01))
        for y, tilt in ((0.12, 12), (0.045, -9)): p.ficha(base + (side * 0.118, y, -0.016), (0.075, 0.021, 0.03), fita, euler(0, 180, 0) @ euler(0, side * 14, tilt * side), 0.002)
    for y, tilt in ((0.965, 0.008), (1.142, -0.006)):
        volta = [np.array((x, y + tilt * math.sin(3 * i), z - 0.338)) for i, (x, z) in enumerate(oval(0.2285, 0.1175, 22, 2.9))]
        p.cinta(volta, 0.048, 0.006, fita, lambda v: (v - np.array((0, v[1], -0.338))) * np.array((0.4, 0, 1)), 60)
    p.adesivo([(-0.03, -0.022), (0.026, -0.024), (0.034, -0.008), (0.024, 0.0), (0.036, 0.012), (0.026, 0.024), (-0.03, 0.022)], 0.004, 'SteelGrayDark', tras @ euler(0, 0, -9), (0.1, 1.139, -0.4615))
    m = np.array((0, 1.225, -0.435))
    p.bloco(m + (0, -0.012, 0.024), (0.1, 0.085, 0.05), 0.012, 'WoodLight', euler(0, 0, 4), 1)
    p.torno(m + (0, 0.004, 0.006), (0, 0, -1), ((0.052, 0), (0.056, 0.006), (0.056, 0.02), (0.048, 0.026)), 'MetalDark', 16, 40)
    p.adesivo(oval(0.047, 0.047, 14), 0.004, 'CharLace', tras, m + (0, 0.004, -0.0205))
    setor = [(math.sin(a) * r, math.cos(a) * r) for r, faixa_ in ((0.042, np.radians(np.linspace(20, 115, 6))), (0.022, np.radians(np.linspace(115, 20, 6)))) for a in faixa_]
    p.adesivo(np.array(setor), 0.003, 'Red', tras, m + (0, 0.004, -0.0245))
    for a in (-115, -80, -45, -10): p.ficha(m + (math.sin(math.radians(a)) * 0.034, 0.004 + math.cos(math.radians(a)) * 0.034, -0.0265), (0.0045, 0.013, 0.004), 'Black', euler(0, 180, 0) @ euler(0, 0, a), 0.0005)
    p.ficha(m + (0.0135, 0.0095, -0.0295), (0.0058, 0.044, 0.005), 'Black', euler(0, 180, 0) @ euler(0, 0, 80), 0.001)
    p.bola(m + (0, 0.004, -0.03), 0.0075, 'Black', None, 4, 8)
    for side in (-1, 1):
        mangueira = curva([(side * 0.113, 1.27, -0.37), (side * 0.1, 1.3, -0.425), (side * 0.083, 1.23, -0.46), (side * 0.05, 1.13, -0.478), (side * 0.018, 1.04, -0.472), (side * 0.03, 0.94, -0.458), (side * 0.085, 0.855, -0.4)], 12)
        p.cano(mangueira, 0.0125, 'JumpOrange', 5, 80)
        p.torno(mangueira[-3], mangueira[-2] - mangueira[-3], ((0.0145, 0), (0.0155, 0.004), (0.0155, 0.014), (0.0145, 0.018)), 'MetalLight', 7)
    aviso = np.array((-0.118, 1.058, -0.4525))
    tri = np.array([(0, 0.052), (0.05, -0.034), (-0.05, -0.034)])
    p.adesivo(tri * 1.1, 0.004, 'Black', tras, aviso)
    p.adesivo(tri * 0.84, 0.007, 'Hazard', tras, aviso)
    p.adesivo(curva([(0, 0.026), (0.012, 0.006), (0.017, -0.012), (0, -0.024), (-0.017, -0.012), (-0.01, 0.002), (-0.004, 0.006), (0, 0.026)], 10)[:-1], 0.0095, 'Black', tras, aviso)
    flor = np.array((0.122, 1.052, -0.4525))
    for k in range(5):
        a = math.tau * k / 5
        p.adesivo(oval(0.0185, 0.0185, 7) + (math.sin(a) * 0.0225, math.cos(a) * 0.0225), 0.004 + k * 0.0004, 'CharLace', tras, flor)
    p.adesivo(oval(0.0145, 0.0145, 8), 0.009, 'ClothYellow', tras, flor)
    p.bloco((0, 1.1, -0.215), (0.25, 0.3, 0.08), 0.02, 'WoodDark', None, 1)
    alcas(p, 'Rope', None, 0.046, 0.017, 0.135, 1.25, -0.2, 1.13, None, 'MetalLight', 9, raiz=0.09)
    return p


def prancha():
    p = Peca()
    b = Peca()
    meia = curva([(0, 0.665), (0.055, 0.6), (0.112, 0.46), (0.15, 0.26), (0.162, 0.04), (0.156, -0.2), (0.128, -0.42), (0.085, -0.56), (0.05, -0.6)], 17)
    direita = list(meia)
    esquerda = [(-x, y) for x, y in meia[::-1]]
    dentes = []
    centro, raio = np.array((-0.17, 0.29)), 0.095
    for k in range(6):
        a0 = math.radians(-78 + k * 27)
        for f in (0.12, 0.5, 0.88):
            a = a0 + math.radians(27) * f
            dentes.append(centro + np.array((math.cos(a), math.sin(a))) * (raio + (0.014 if f == 0.5 else -0.004)))
    antes = [q for q in esquerda if q[1] < dentes[0][1] - 0.004]
    depois = [q for q in esquerda[:-1] if q[1] > dentes[-1][1] + 0.004]
    contorno = np.array([*direita, *antes, *dentes, *depois], float)
    b.placa(contorno, 0.05, 'PlasterCream', tras, (0, 0, 0), 0.013, None, 'CharFur', 45)
    face = recuo(contorno, 0.013)
    n = unit(np.array((0.42, 1.0)))
    for low, high, tone in ((-0.66, -0.5, 'LabTeal'), (-0.49, -0.42, 'ClothYellow'), (-0.41, -0.34, 'JumpOrange'), (-0.33, -0.26, 'CactusFlower'), (0.36, 0.42, 'CactusFlower'), (0.43, 0.49, 'JumpOrange'), (0.5, 0.66, 'LabTeal')): b.adesivo(listra(face, n, low, high), 0.004, tone, tras, (0, 0, -0.025))
    b.bloco((0, 0.0, -0.026), (0.008, 1.16, 0.008), 0.002, 'WoodDark', None, 1)
    sol = np.array((0.005, 0.15, -0.026))
    b.adesivo(oval(0.092, 0.092, 16), 0.005, 'ClothYellow', tras, sol)
    b.adesivo(oval(0.07, 0.07, 14), 0.0075, 'FilterBand', tras, sol)
    onda = [(-0.142, -0.05), (0.146, -0.05), (0.146, -0.012), (0.1, -0.02), (0.06, -0.006), (0.05, 0.022), (0.066, 0.036), (0.088, 0.026), (0.098, 0.046), (0.076, 0.072), (0.034, 0.078), (-0.008, 0.058), (-0.04, 0.022), (-0.085, 0.0), (-0.142, -0.006)]
    b.adesivo(onda, 0.0105, 'LabTeal', tras, sol + (-0.006, -0.085, 0))
    b.adesivo([(0.088, 0.026), (0.098, 0.046), (0.076, 0.072), (0.034, 0.078), (-0.008, 0.058), (0.03, 0.06), (0.066, 0.056)], 0.013, 'White', tras, sol + (-0.006, -0.085, 0))
    b.adesivo([(-0.142, -0.05), (0.146, -0.05), (0.146, -0.034), (0.09, -0.04), (0.03, -0.028), (-0.03, -0.038), (-0.09, -0.026), (-0.142, -0.034)], 0.013, 'RoofBlue', tras, sol + (-0.006, -0.085, 0))
    for x, y, s, a in ((0, -0.5, 1.0, 0), (-0.085, -0.43, 0.75, 10), (0.085, -0.43, 0.75, -10)):
        quilha = curva([(0.05, 0), (0.022, 0.05), (-0.03, 0.09), (-0.056, 0.092), (-0.044, 0.05), (-0.045, 0.0)], 9)
        frame = euler(0, 0, a) @ np.stack([np.array((0, 1.0, 0)), np.array((0, 0, -1.0)), np.array((-1.0, 0, 0))], axis=1)
        b.chapinha(quilha * s, 0.014, 'CactusFlower', frame, (x, y, -0.024))
    for giro_ in (38, -52):
        f = euler(0, 0, giro_)
        b.bloco((-0.035, 0.395, -0.03), (0.125, 0.036, 0.01), 0.004, 'BirchBark' if giro_ > 0 else 'PlasterPeach', f, 1)
        b.bloco(np.array((-0.035, 0.395, -0.035)), (0.035, 0.028, 0.01), 0.003, 'MushroomCream', f, 1)
    corda = curva([(0.03, -0.56, -0.03), (0.08, -0.62, -0.05), (0.13, -0.56, -0.055), (0.115, -0.47, -0.05), (0.075, -0.5, -0.045), (0.1, -0.58, -0.06), (0.15, -0.6, -0.05), (0.155, -0.53, -0.045)], 15)
    b.cano(corda, 0.007, 'EyeBlack', 4, 80)
    b.points = b.points * np.array((0.97, 0.9, 1))
    b.giro(euler(-1.5, 0, 19), (0, 0, 0), (0.015, 1.045, -0.35))
    p.join(b)
    t = Peca()
    couro, ventre = 'BossReserved01', 'Snow'
    corpo = Clay(0.0085)
    corpo.crisp = 0.032
    corpo.tint = couro
    corpo.ball((0, 0.065, -0.012), (0.082, 0.105, 0.055), k=0.02)
    corpo.ball((0, -0.06, 0.004), (0.084, 0.12, 0.066), k=0.045)
    corpo.chain([(0, -0.12, 0.006), (0.008, -0.21, 0.008), (0.03, -0.285, 0.006)], [0.064, 0.042, 0.023], k=0.035)
    corpo.ball((0.032, 0.05, -0.052), (0.028, 0.03, 0.02), k=0.02)
    corpo.ball((-0.032, 0.05, -0.052), (0.028, 0.03, 0.02), k=0.02)
    corpo.tint = ventre
    corpo.ball((0, 0.045, 0.074), (0.062, 0.075, 0.024), k=0.02)
    corpo.ball((0, -0.05, 0.036), (0.062, 0.12, 0.05), k=0.02)
    t.massa(corpo, 460, couro)
    for side in (-1, 1):
        nada = curva([(0.055, 0.0), (0.125, -0.03), (0.185, -0.105), (0.19, -0.145), (0.135, -0.125), (0.06, -0.085)], 9)
        t.placa([(side * x, y) for x, y in nada], 0.02, couro, olha((side * 0.25, 0, -1)) @ np.diag([-1.0, 1, 1]), (0, -0.01, 0.0), 0.006, None, ventre, 45)
        t.bola((side * 0.044, 0.062, -0.062), (0.0195, 0.0215, 0.0135), 'EyeWhite', euler(0, -side * 24, 0), 5, 9)
        t.bola((side * 0.042, 0.067, -0.0715), (0.0125, 0.0145, 0.0085), 'EyeBlack', euler(0, -side * 20, 0), 4, 8)
        t.bola((side * 0.042 - 0.004, 0.073, -0.0785), 0.0042, 'White', None, 3, 6)
        t.bola((side * 0.058, 0.03, -0.053), (0.0125, 0.0085, 0.006), 'CharBlush', euler(0, -side * 38, 0), 4, 7)
        for k in range(3): t.cano([(side * 0.071, -0.008 - k * 0.018, -0.036), (side * 0.052, -0.014 - k * 0.018, -0.056)], 0.0035, 'BossReserved05', 4)
        cauda = curva([(0.0, 0.03), (0.05, -0.005), (0.098, -0.07), (0.1, -0.095), (0.055, -0.06), (0.0, -0.035)], 9)
        t.placa([(side * x, y) for x, y in cauda], 0.018, couro, tras @ euler(0, 0, -16), (0.034, -0.29, 0.006), 0.005, smooth=45)
    dorsal = curva([(0.045, 0.0), (0.0, 0.055), (-0.045, 0.098), (-0.066, 0.1), (-0.052, 0.05), (-0.055, 0.0)], 9)
    t.placa(dorsal, 0.02, couro, np.stack([np.array((0, 1.0, 0)), np.array((0, 0, -1.0)), np.array((-1.0, 0, 0))], axis=1), (0, -0.05, -0.052), 0.006, smooth=45)
    for k in range(9):
        a = math.radians(-72 + k * 18)
        base = np.array((math.sin(a) * 0.076, 0.07 + math.cos(a) * 0.098, 0.012))
        fora = np.array((math.sin(a) * 0.35, math.cos(a) * 0.35, 1.0))
        t.spike(base, base + unit(fora) * 0.036, 0.0125, 'White', 'corpo', 4, (0, 0, 0), 30, False, 1)
    t.points = t.points * 1.12
    t.giro(euler(0, 0, 50), (0, 0, 0), (0.245, 0.965, -0.392))
    p.join(t)
    p.bloco((0, 1.12, -0.25), (0.17, 0.26, 0.16), 0.03, 'LabTeal', None, 1)
    alcas(p, 'LabTeal', 'ClothYellow', 0.046, 0.015, 0.135, 1.25, -0.2, 1.13, None, 'Gold', 9, raiz=0.07)
    return p


pecas = [None] * 10 + [gato, mariposa, baiacu, drone, escudo, foice, caixao, laminas, botijao, prancha]
if __name__ == '__main__':
    if '--' not in sys.argv: sys.argv.append('--')
    if 'conta' in sys.argv:
        import collections, linecache
        gasto, somar = collections.Counter(), Peca.add

        def soma(self, points, faces, colors, normals, skins):
            quadro = sys._getframe(1)
            pilha = []
            while quadro:
                if quadro.f_code.co_filename.endswith('COSM_costas2.py'): pilha.append(quadro.f_lineno)
                quadro = quadro.f_back
            if sys._getframe(1).f_code.co_name not in ('join', 'espelha') and pilha: gasto[pilha[0]] += len(faces)
            return somar(self, points, faces, colors, normals, skins)
        Peca.add = soma
        for n in [int(x) for x in next(a for a in sys.argv if a.startswith('so='))[3:].split(',')]:
            gasto.clear()
            reset()
            total = len(pecas[n - 1]().faces)
            print('PECA', n, total)
            for line, faces in sorted(gasto.items(), key=lambda v: -v[1])[:16]: print('   ', faces, line, linecache.getline(__file__, line).strip()[:110])
        sys.exit()
    if not any(a.startswith('so=') for a in sys.argv): sys.argv.append('so=' + ','.join(str(i) for i in range(11, 21)))
    roda(pecas, boneco.torso, 'costas', 'costas,tres,lado,quina')
