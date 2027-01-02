from OFICINA import *
from OFICINA_mapas import mar, sitio, farol, veiculo
from OFICINA_chao import Chao
from OFICINA_navio import *
from ABISMO_marcenaria import escrita
import glob, importlib

for arquivo in sorted(glob.glob(os.path.join(root, 'Modelagem', 'OFICINA_acervo*.py'))): importlib.import_module(os.path.basename(arquivo)[:-3])

brilhoCoral = ('Ember', 'GeodePink', 'TorchGlow', 'LumeViolet', 'Fire')
coresCoral = (('JumpOrange', 'AirlinerOrange'), ('BlossomPink', 'BlossomPinkDark'), ('BlossomYellow', 'BlossomYellowDark'), ('GeodePurple', 'LichPurple'), ('HullRed', 'JumpOrange'))


def fundo_do_mar(o, nivel, raio, fundura=0.0):
    o.agua = nivel
    o.ponto(None, 'mar', 'fundo', 0, nivel, 0, 0, raio, fundura or nivel, raio * 2)
    sitio(o, 'nivelado', raio, 8)


def tona(o, nivel, raio, fundura, chao=None):
    o.agua = nivel
    o.chao = chao or (lambda x, z: nivel - fundura)
    o.ponto(None, 'mar', 'tona', 0, nivel, 0, 0, raio, fundura, raio * 2)


def bola(k, c, r, cor, detalhe=1, torto=0.0, semente=1, forma=(1, 1, 1), liso=False):
    k.stack.append(k.stack[-1] @ Matrix.Translation(Vector(c)) @ Matrix.Diagonal((*forma, 1)))
    k.blob((0, 0, 0), r, cor, detalhe, torto, semente, liso)
    k.stack.pop()


def suave(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def casca(b, grade, esp, fora, dentro, tem=lambda i, j: True, tag='k', eixo=None, colide=True, volta=False, lisa=True, petala=None):
    n, m = len(grade), len(grade[0])
    p = [[Vector(q) for q in linha] for linha in grade]
    meio = eixo or (lambda i, j: sum(p[i], Vector()) / m)
    colunas = m if volta else m - 1
    normais = [[Vector() for _ in range(m)] for _ in range(n)]
    sinal = 0
    for i in range(n - 1):
        for j in range(colunas):
            k = (j + 1) % m
            r = (p[i + 1][j] - p[i][k]).cross(p[i + 1][k] - p[i][j])
            if r.length < 1e-9: continue
            r.normalize()
            centro = (p[i][j] + p[i + 1][j] + p[i + 1][k] + p[i][k]) / 4
            sinal += 1 if r.dot(centro - Vector(meio(i, j))) > 0 else -1
            for a, c in ((i, j), (i + 1, j), (i + 1, k), (i, k)): normais[a][c] += r
    lado = 1 if sinal > 0 else -1
    for linha in normais:
        for q in linha:
            if q.length > 1e-9: q.normalize()
    d = [[p[i][j] - normais[i][j] * esp * lado for j in range(m)] for i in range(n)]
    ha = lambda i, j: 0 <= i < n - 1 and (volta or 0 <= j < m - 1) and tem(i, j % m)
    cam = getattr(b, tag)

    guardados = ({}, {})

    def face(pts, cor, rumo, nos=None, pele=0):
        n_ = (pts[2] - pts[0]).cross(pts[3] - pts[1])
        if n_.length < 1e-6: return
        ordem = [3, 2, 1, 0] if n_.dot(rumo) < 0 else [0, 1, 2, 3]
        if colide: b.x.quad(*[pts[q] for q in ordem], cor)
        if nos is None or not lisa or min((pts[q] - pts[(q + 1) % 4]).length for q in range(4)) < 1e-4:
            cam.quad(*[pts[q] for q in ordem], cor)
            return
        vs = []
        for q in ordem:
            if nos[q] not in guardados[pele]: guardados[pele][nos[q]] = cam.bm.verts.new(cam.stack[-1] @ pts[q])
            vs.append(guardados[pele][nos[q]])
        f = cam.bm.faces.new(vs)
        f.material_index, f.smooth = cam.slot(cor), True

    sorte = random.Random(n * 31 + m)

    def rasga(a, c, para, dentro_, cor):
        lado_ = c - a
        fundo_ = (para - (a + c) / 2)
        comp = petala * sorte.uniform(0.35, 1.0)
        ponta = (a + c) / 2 + lado_ * sorte.uniform(-0.25, 0.25) + fundo_.normalized() * comp * 0.75 + dentro_ * comp * sorte.uniform(0.3, 1.0)
        meio_ = (a + c) / 2 + fundo_.normalized() * comp * 0.5 + dentro_ * comp * 0.12
        g = dentro_ * esp
        cam.rings([[a, c, c + g, a + g], [meio_ - lado_ * 0.36, meio_ + lado_ * 0.36, meio_ + lado_ * 0.36 + g * 0.8, meio_ - lado_ * 0.36 + g * 0.8], [ponta - lado_ * 0.08, ponta + lado_ * 0.08, ponta + lado_ * 0.08 + g * 0.5, ponta - lado_ * 0.08 + g * 0.5]], cor, (True, True))
    for i in range(n - 1):
        for j in range(colunas):
            if not ha(i, j): continue
            k = (j + 1) % m
            fora_ = [p[i][j], p[i + 1][j], p[i + 1][k], p[i][k]]
            rumo = (normais[i][j] + normais[i + 1][j] + normais[i + 1][k] + normais[i][k]) * lado
            nos = ((i, j), (i + 1, j), (i + 1, k), (i, k))
            face(fora_, fora(i, j), rumo, nos, 0)
            face([d[i][j], d[i + 1][j], d[i + 1][k], d[i][k]], dentro(i, j), -rumo, nos, 1)
            centro = sum(fora_, Vector()) / 4
            for (ai, aj), (q, r) in (((i - 1, j), ((i, j), (i, k))), ((i + 1, j), ((i + 1, k), (i + 1, j))), ((i, j - 1), ((i + 1, j), (i, j))), ((i, j + 1), ((i, k), (i + 1, k)))):
                if ha(ai, aj): continue
                face([p[q[0]][q[1]], p[r[0]][r[1]], d[r[0]][r[1]], d[q[0]][q[1]]], dentro(i, j), (p[q[0]][q[1]] + p[r[0]][r[1]]) / 2 - centro)
                if petala and 0 <= ai < n - 1 and (volta or 0 <= aj < m - 1):
                    u = aj % m
                    rasga(p[q[0]][q[1]], p[r[0]][r[1]], (p[ai][u] + p[ai + 1][(u + 1) % m]) / 2, -rumo.normalized(), dentro(i, j))


def duna(b, x, z, rx, rz, h, semente=1, yaw=0, cor='Sand', n=18, aneis=5):
    rng = random.Random(semente)
    fase = [rng.uniform(0, 6.28) for _ in range(4)]
    with b.frame(x, 0, z, yaw):
        pts = []
        for i in range(aneis + 1):
            r = i / aneis
            linha = []
            for j in range(n):
                a = math.tau * j / n
                k = 1 + 0.16 * math.sin(2 * a + fase[0]) + 0.1 * math.sin(3 * a + fase[1]) + 0.06 * math.sin(5 * a + fase[2])
                alto = h * (1 - suave(0, 1, r)) * (1 + 0.14 * math.sin(3 * a + fase[3] + r * 4)) - 0.35 * suave(0.72, 1, r)
                linha.append((math.sin(a) * rx * r * k, alto, math.cos(a) * rz * r * k))
            pts.append(linha)
        for i in range(aneis):
            for j in range(n):
                k = (j + 1) % n
                tom = cor if (i + j) % 7 else 'SandWet' if cor == 'Sand' else cor
                if i == 0:
                    b.t.tri(pts[0][0], pts[1][j], pts[1][k], tom)
                else:
                    b.t.quad(pts[i][j], pts[i + 1][j], pts[i + 1][k], pts[i][k], tom)


def coral(b, x, y, z, tipo, s=1.0, semente=1, cor=None, pitch=0, roll=0):
    rng = random.Random(semente * 31 + len(tipo))
    claro, escuro = coresCoral[(semente if cor is None else cor) % len(coresCoral)]
    luz_ = brilhoCoral[(semente if cor is None else cor) % len(coresCoral)]
    with b.frame(x, y, z, rng.uniform(0, 360), pitch, roll, s):
        k = b.k
        if tipo == 'galho':
            def cresce(a, rumo, comp, r, nivel):
                c = a + rumo * comp
                k.tube(tuple(a), tuple(c), r, r * 0.72, 6, escuro if nivel == 0 else claro, (nivel == 0, True))
                if nivel >= 2:
                    b.g.tube(tuple(a + rumo * comp * 0.55), tuple(c + rumo * 0.02), r * 0.92, r * 0.8, 6, luz_, (False, True))
                    return
                for q in range(3 if nivel == 0 else 2):
                    g = q * 2.2 + rng.uniform(0, 1.3) + nivel
                    cresce(c - rumo * r * 0.5, (rumo * 0.9 + Vector((math.sin(g), 0.15, math.cos(g))) * 0.75).normalized(), comp * rng.uniform(0.62, 0.85), r * 0.72, nivel + 1)
            for q in range(4):
                g = q * 1.57 + rng.uniform(-0.3, 0.3)
                cresce(Vector((math.sin(g) * 0.14, -0.1, math.cos(g) * 0.14)), Vector((math.sin(g) * 0.5, 1, math.cos(g) * 0.5)).normalized(), rng.uniform(0.34, 0.5), 0.075, 0)
        elif tipo == 'mesa':
            onda = [rng.uniform(0.82, 1.12) for _ in range(14)]
            perfil = ((0.3, -0.12), (0.16, 0.2), (0.24, 0.42), (0.92, 0.62), (1.0, 0.68), (0.9, 0.73), (0.35, 0.66), (0.08, 0.64))
            k.rings([[(math.sin(math.tau * j / 14) * r * (onda[j] if r > 0.5 else 1), h + (0.05 * math.sin(j * 1.7) if r > 0.5 else 0), math.cos(math.tau * j / 14) * r * (onda[j] if r > 0.5 else 1)) for j in range(14)] for r, h in perfil], lambda i, j: escuro if i < 3 else claro, (True, True))
            for q in range(9): b.g.blob((math.sin(q * 2.4) * (0.2 + 0.07 * q), 0.7, math.cos(q * 2.4) * (0.2 + 0.07 * q)), 0.05, luz_, 0)
        elif tipo == 'cerebro':
            bola(k, (0, 0.22, 0), 0.62, claro, 2, 0.05, semente, (1, 0.72, 0.92))
            for q in range(6): b.d.rings([[(math.sin(math.tau * j / 10 + q) * r, h, math.cos(math.tau * j / 10 + q) * r * 0.92) for j in range(10)] for r, h in ((0.615 - q * 0.09, 0.3 + q * 0.06), (0.645 - q * 0.09, 0.33 + q * 0.06), (0.6 - q * 0.09, 0.37 + q * 0.06))], escuro, (False, False)) if q < 4 else None
            for q in range(7): b.g.blob((math.sin(q * 0.9) * 0.56, 0.36 + 0.03 * (q % 3), math.cos(q * 0.9) * 0.52), 0.04, luz_, 0)
        elif tipo == 'leque':
            n = 13
            borda = [(math.sin(math.radians(-72 + 144 * j / (n - 1))) * (1 + 0.07 * math.sin(j * 2.3)), 0.18 + math.cos(math.radians(-72 + 144 * j / (n - 1))) * (1.05 + 0.08 * math.sin(j * 1.9))) for j in range(n)]
            curva_ = lambda u, v: 0.16 * u * u * (1 if semente % 2 else -1)
            for lado, esp in ((1, 0.022), (-1, -0.022)):
                for j in range(n - 1):
                    a, c = borda[j], borda[j + 1]
                    for f0, f1, cor_ in ((0.08, 0.55, escuro), (0.55, 1.0, claro)):
                        q = [(a[0] * f, 0.1 + (a[1] - 0.1) * f, curva_(a[0] * f, 0) + esp) for f in (f0, f1)] + [(c[0] * f, 0.1 + (c[1] - 0.1) * f, curva_(c[0] * f, 0) + esp) for f in (f1, f0)]
                        k.quad(*(q if lado > 0 else q[::-1]), cor_)
            for j in range(n - 1):
                a, c = borda[j], borda[j + 1]
                k.quad((a[0], a[1], curva_(a[0], 0) - 0.022), (a[0], a[1], curva_(a[0], 0) + 0.022), (c[0], c[1], curva_(c[0], 0) + 0.022), (c[0], c[1], curva_(c[0], 0) - 0.022), claro)
            for j in range(0, n - 1, 2): b.g.tube((borda[j][0], borda[j][1], curva_(borda[j][0], 0)), (borda[j + 1][0], borda[j + 1][1], curva_(borda[j + 1][0], 0)), 0.03, 0.03, 5, luz_, (True, True))
            for j in range(1, n - 1, 2): b.d.tube((0, 0.1, 0.0), (borda[j][0] * 0.94, borda[j][1] * 0.94, curva_(borda[j][0] * 0.94, 0)), 0.034, 0.012, 5, escuro, (False, True))
            k.tube((0, -0.15, 0), (0, 0.24, 0), 0.09, 0.06, 7, escuro, (True, True))
        elif tipo == 'tubo':
            for q in range(6):
                g, r = q * 1.05 + rng.uniform(-0.2, 0.2), 0.0 if q == 0 else 0.24
                alto, grosso = rng.uniform(0.5, 1.0) + (0.25 if q == 0 else 0), rng.uniform(0.09, 0.13)
                px, pz = math.sin(g) * r, math.cos(g) * r
                k.rings([[(px * (1 + h * 0.5) + math.sin(math.tau * j / 9) * v, h, pz * (1 + h * 0.5) + math.cos(math.tau * j / 9) * v) for j in range(9)] for v, h in ((grosso * 0.8, -0.1), (grosso, alto * 0.6), (grosso * 1.25, alto), (grosso * 0.85, alto), (grosso * 0.6, alto * 0.72))], lambda i, j: claro if i < 3 else escuro, (True, True))
                b.g.rings([[(px * (1 + h * 0.5) + math.sin(math.tau * j / 9) * v, h, pz * (1 + h * 0.5) + math.cos(math.tau * j / 9) * v) for j in range(9)] for v, h in ((grosso * 1.26, alto - 0.05), (grosso * 1.34, alto), (grosso * 1.26, alto + 0.035), (grosso * 0.84, alto + 0.03), (grosso * 0.8, alto - 0.05))], luz_, (False, False))
        elif tipo == 'anemona':
            k.rings([[(math.sin(math.tau * j / 10) * v, h, math.cos(math.tau * j / 10) * v) for j in range(10)] for v, h in ((0.3, -0.06), (0.2, 0.14), (0.26, 0.26), (0.1, 0.24))], escuro, (True, True))
            for q in range(14):
                g, r = q * 2.4, 0.06 + 0.17 * math.sqrt(q / 14)
                a = Vector((math.sin(g) * r, 0.22, math.cos(g) * r))
                c = a + Vector((math.sin(g) * 0.12 + 0.03, 0.2, math.cos(g) * 0.12))
                k.tube(tuple(a), tuple(c), 0.032, 0.026, 5, claro, (False, False))
                b.g.tube(tuple(c), tuple(c + Vector((math.sin(g + 0.8) * 0.1, 0.13, math.cos(g + 0.8) * 0.1))), 0.026, 0.012, 5, luz_, (False, True))


def jardim(o, pontos, nome='coral', s=1.0, semente=1):
    def faz():
        rng = random.Random(semente)
        for i, q in enumerate(pontos):
            x, y, z = q if len(q) == 3 else (q[0], 0, q[1])
            tipo = ('galho', 'cerebro', 'tubo', 'leque', 'mesa', 'galho', 'anemona')[(i + semente) % 7]
            b = bloco('verde_%s_%d_%d' % (nome, round(x / 18), round(z / 18)))
            coral(b, x, y, z, tipo, s * rng.uniform(0.8, 1.5), i + semente * 7)
            g = rng.uniform(0, 6.28)
            coral(b, x + math.sin(g) * s, y, z + math.cos(g) * s, ('anemona', 'galho', 'cerebro')[i % 3], s * rng.uniform(0.45, 0.8), i * 3 + semente)
    o.depois.append(faz)
    for q in pontos[1::4]: o.luzes.append((None, q[0] + 0.5, (q[1] if len(q) == 3 else 0) + 2.0, q[-1] + 0.5, 'HotSpark', 9.5, 3.4))


def algas(b, x, y, z, h=3.0, n=5, semente=1, r=0.5):
    rng = random.Random(semente)
    for q in range(n):
        g, d = q * 2.4 + semente, r * math.sqrt((q + 0.5) / n)
        alto, fase, larg = h * rng.uniform(0.65, 1.1), rng.uniform(0, 6), rng.uniform(0.07, 0.12)
        passos = max(4, int(alto / 0.55))
        linhas = []
        for i in range(passos + 1):
            t = i / passos
            w = larg * (1.0 - 0.75 * t ** 3) * (0.5 if i == 0 else 1)
            cx, cz = x + math.sin(g) * d + 0.28 * t * math.sin(fase + t * 4), z + math.cos(g) * d + 0.28 * t * math.cos(fase + t * 3)
            a = fase + t * 2.2
            ux, uz = math.cos(a), math.sin(a)
            linhas.append([(cx + ux * w, y - 0.15 + t * alto, cz + uz * w), (cx - uz * 0.018, y - 0.15 + t * alto, cz + ux * 0.018), (cx - ux * w, y - 0.15 + t * alto, cz - uz * w), (cx + uz * 0.018, y - 0.15 + t * alto, cz - ux * 0.018)])
        b.k.rings([l[::-1] for l in linhas], 'KelpLight' if q % 3 == 0 else 'KelpDark', (True, True))


def mata_de_algas(o, pontos, h=3.0, semente=1):
    def faz():
        for i, q in enumerate(pontos):
            x, y, z = q if len(q) == 3 else (q[0], 0, q[1])
            algas(bloco('verde_alga_%d_%d' % (round(x / 18), round(z / 18))), x, y, z, h * (0.75 + 0.1 * (i * 3 % 5)), 5, i + semente)
    o.depois.append(faz)


def cabo_guia(o, pontos, cor='LumeTeal', nome='guia', luz=6.0):
    def faz():
        b = bloco(nome)
        resto = 0.6
        for i, (a, c) in enumerate(zip(pontos, pontos[1:])):
            a, c = Vector(a), Vector(c)
            comp = (c - a).length
            b.k.tube(tuple(a), tuple(c), 0.022, 0.022, 6, 'JumpOrange', (True, True))
            b.k.blob(tuple(a), 0.05, 'SteelGrayDark', 1)
            while resto < comp:
                p = a.lerp(c, resto / comp)
                b.g.tube((p.x, p.y - 0.34, p.z), (p.x, p.y - 0.06, p.z), 0.026, 0.026, 7, cor, (True, True))
                b.k.tube((p.x, p.y - 0.07, p.z), (p.x, p.y + 0.025, p.z), 0.02, 0.016, 6, 'SteelGrayDark', (True, True))
                resto += 2.6
            resto -= comp
        b.k.blob(tuple(pontos[-1]), 0.05, 'SteelGrayDark', 1)
    o.depois.append(faz)
    for p in pontos[1:2]: o.luzes.append((None, p[0], p[1] + 0.2, p[2], cor, luz, 1.4))


def bolsa_de_ar(o, nome, x0, x1, z0, z1, y, topo, corpo=None):
    p = corpo.mundo((x0 + x1) / 2, y, (z0 + z1) / 2) if corpo else ((x0 + x1) / 2, y, (z0 + z1) / 2)
    giro = corpo.yaw if corpo else 0
    o.ponto(None, 'seco', nome, p[0], p[1], p[2], giro, x1 - x0, topo - y, z1 - z0)

    def faz():
        b = bloco('ar_' + nome)
        with b.frame(*p, giro):
            w, d = (x1 - x0) / 2, (z1 - z0) / 2
            b.a.quad((-w, 0, -d), (-w, 0, d), (w, 0, d), (w, 0, -d), 'WaterShallow')
            b.a.quad((w, -0.03, -d), (w, -0.03, d), (-w, -0.03, d), (-w, -0.03, -d), 'WaterShallow')
    o.depois.append(faz)


def sino_de_ar(o, x, y, z, yaw=0, nome='sino', cor='BlossomYellow'):
    def faz():
        b = bloco('sino_' + nome)
        with b.frame(x, y + 0.12, z, yaw, 0, 0, 1.45):
            anel = lambda r, h: [(math.sin(math.tau * j / 16) * r, h, math.cos(math.tau * j / 16) * r) for j in range(16)]
            b.k.rings([anel(r, h) for r, h in ((1.35, 1.5), (1.45, 1.5), (1.45, 1.62), (1.36, 1.66), (1.36, 2.7), (1.1, 3.15), (0.6, 3.4), (0.14, 3.46), (0.14, 3.7))], lambda i, j: 'SteelGrayDark' if i in (0, 1, 7) else cor if i != 4 or j % 4 else 'SteelGrayLight', (False, True))
            b.k.rings([anel(r, h) for r, h in ((1.35, 1.5), (1.29, 2.68), (1.04, 3.08), (0.56, 3.32), (0.02, 3.36))], 'EyeWhite', (False, True), inside_out=True)
            b.g.blob((0, 3.16, 0), 0.13, 'TorchGlow', 1)
            b.g.rings([anel(r, h) for r, h in ((1.44, 1.72), (1.49, 1.74), (1.49, 1.88), (1.44, 1.9))], 'HotSpark', (False, False))
            b.g.blob((0, 3.86, 0), 0.19, 'HotSpark', 1)
            b.k.tube((0, 3.66, 0), (0, 3.72, 0), 0.16, 0.16, 8, 'SteelGrayDark', (True, True))
            for q in range(4):
                a = math.tau * (q + 0.5) / 4
                b.g.rings([[(math.sin(a) * v + math.cos(a) * math.sin(math.tau * j / 10) * r, 2.25 + math.cos(math.tau * j / 10) * r, math.cos(a) * v - math.sin(a) * math.sin(math.tau * j / 10) * r) for j in range(10)] for r, v in ((0.2, 1.3), (0.2, 1.42), (0.02, 1.44))], 'TorchGlow', (True, True))
            b.k.tube((0, 3.36, 0), (0, 3.22, 0), 0.05, 0.05, 8, 'SteelGrayDark', (True, True))
            for g in range(3):
                a = math.tau * g / 3 + 0.5
                px, pz = math.sin(a) * 1.41, math.cos(a) * 1.41
                b.k.tube((px, 1.56, pz), (px * 1.12, -0.25, pz * 1.12), 0.06, 0.06, 8, 'SteelGrayDark', (True, True))
                b.k.rings([[(px * 1.12 + math.sin(math.tau * j / 8) * r, h, pz * 1.12 + math.cos(math.tau * j / 8) * r) for j in range(8)] for r, h in ((0.3, -0.1), (0.3, 0.06), (0.1, 0.14))], 'SteelGrayDark', (True, True))
            b.k.rings([[(math.sin(math.tau * j / 16) * r, h, math.cos(math.tau * j / 16) * r) for j in range(16)] for r, h in ((1.38, 2.1), (1.54, 2.1), (1.54, 2.22), (1.38, 2.22))], 'SteelGrayDark', (False, False))
            for a0 in range(8):
                a, c = math.tau * a0 / 8, math.tau * (a0 + 1) / 8
                b.casco([(math.sin(q) * r, h, math.cos(q) * r) for q in (a, c) for r in (1.3, 1.45) for h in (1.5, 3.0)])
            b.casco([(math.sin(math.tau * j / 8) * r, h, math.cos(math.tau * j / 8) * r) for j in range(8) for r, h in ((1.4, 3.0), (0.5, 3.45))])
            b.a.pol(anel(1.33, 1.85), 'WaterShallow')
            b.a.pol(anel(1.33, 1.82)[::-1], 'WaterShallow')
    o.depois.append(faz)
    o.ponto(None, 'seco', nome, x, y + 2.8, z, yaw, 2.9, 1.9, 2.9)
    o.luzes.append((None, x, y + 3.9, z, 'TorchGlow', 10, 2.4))
    o.luzes.append((None, x, y + 6.2, z, 'TorchGlow', 15, 3.2))
    o.luzes.append((None, x, y + 0.9, z, 'TorchGlow', 9, 2.4))


def boia_de_marca(o, x, z, nivel, cor='JumpOrange', fundo=0):
    def faz():
        b = bloco('boia_marca')
        with b.frame(x, nivel, z):
            anel = lambda r, h: [(math.sin(math.tau * j / 14) * r, h, math.cos(math.tau * j / 14) * r) for j in range(14)]
            b.k.rings([anel(r, h) for r, h in ((0.1, -0.7), (0.5, -0.45), (0.72, 0.0), (0.66, 0.3), (0.3, 0.5), (0.09, 0.55), (0.07, 1.8))], lambda i, j: cor if i != 2 else 'EyeWhite', (True, True))
            b.g.blob((0, 1.88, 0), 0.11, 'LumeTeal', 1)
            b.k.tube((0, -0.65, 0), (0, fundo - nivel, 0), 0.022, 0.022, 6, 'Rope', (True, True))
            with b.frame(0, 1.35, 0): b.k.tijolo(0.05, -0.2, -0.012, 0.62, 0.2, 0.012, 'HullRed')
    o.depois.append(faz)
    o.luzes.append((None, x, nivel + 1.9, z, 'LumeTeal', 8, 1.4))


def esqueleto(b, x, y, z, yaw=0, pose='senta', roupa='AirlinerTeal'):
    osso = 'OldBone'
    with b.frame(x, y, z, yaw):
        q = 0.0 if pose == 'deita' else 1.0
        bacia = Vector((0, 0.14, 0))
        rumo = Vector((0, 0.96, -0.27)) if q else Vector((0, 0.06, -1)).normalized()
        frente = Vector((0, 0.27, 0.96)) if q else Vector((0, 1, 0.06)).normalized()
        lado = Vector((1, 0, 0))
        at_ = lambda u, v, w: tuple(bacia + lado * u + rumo * v + frente * w)
        bola(b.k, at_(0, 0, 0), 0.13, osso, 1, forma=(1.2, 0.7, 0.8))
        for i in range(6): b.k.tube(at_(0, 0.06 + i * 0.085, -0.02), at_(0, 0.13 + i * 0.085, -0.02), 0.03, 0.026, 6, osso, (True, True))
        for i in range(4):
            h, r = 0.26 + i * 0.075, 0.13 + 0.018 * math.sin(i)
            arco_ = [at_(math.sin(a) * r, h - 0.03 * (1 - math.cos(a)), 0.06 - math.cos(a) * r * 0.75) for a in [math.radians(-150 + 300 * j / 8) for j in range(9)]]
            for a, c in zip(arco_, arco_[1:]): b.d.tube(a, c, 0.011, 0.011, 5, osso, (True, True))
        b.k.tube(at_(0, 0.52, -0.02), at_(0, 0.68, 0.04), 0.028, 0.026, 6, osso, (True, True))
        b.k.tube(at_(-0.19, 0.53, 0), at_(0.19, 0.53, 0), 0.022, 0.022, 6, osso, (True, True))
        bola(b.k, at_(0, 0.72, 0.05), 0.105, osso, 2, forma=(0.9, 1, 1.1))
        bola(b.k, at_(0, 0.635, 0.1), 0.055, osso, 1, forma=(1.1, 0.7, 0.9))
        for s in (-1, 1): b.d.blob(at_(s * 0.04, 0.73, 0.145), 0.026, 'MetalDark', 1)
        for s in (-1, 1):
            o1, c1, m1 = at_(s * 0.19, 0.52, 0), at_(s * 0.27, 0.25, 0.05), at_(s * 0.16, 0.1, 0.27)
            b.k.tube(o1, c1, 0.021, 0.017, 6, osso, (True, True))
            b.k.tube(c1, m1, 0.017, 0.014, 6, osso, (True, True))
            b.k.blob(m1, 0.034, osso, 1)
            j1 = tuple(bacia + Vector((s * 0.12, 0.1 * q - 0.05, 0.42)))
            p1 = tuple(bacia + Vector((s * 0.14, -0.1, 0.82)))
            b.k.tube(tuple(bacia + lado * s * 0.1), j1, 0.026, 0.021, 6, osso, (True, True))
            b.k.tube(j1, p1, 0.022, 0.017, 6, osso, (True, True))
            bola(b.k, tuple(Vector(p1) + Vector((0, 0.03, 0.05))), 0.05, 'MetalDark', 1, forma=(0.8, 0.8, 1.5))
        if roupa: b.k.rings([[at_(math.sin(math.tau * j / 8) * r, h, math.cos(math.tau * j / 8) * r * 0.75) for j in range(8)][::-1 if q else 1] for r, h in ((0.17, -0.04), (0.18, 0.1), (0.155, 0.2), (0.13, 0.2), (0.14, 0.1))], roupa, (True, True))


def cacadores(o, *onde):
    def faz():
        for x, y, z, yaw in onde: bloco('cacadores').marca('posto', 'mar_cacador', x, y, z, yaw, 30)
    o.depois.append(faz)


def olhares(o, *vistas): o.vistas += list(vistas)


def desce_agua(o, x, z, yaw, y, ate=-1.7, w=1.8, cor='PlankLight', lado='SteelGrayDark', nome='escada_mar', guarda=True):
    def faz():
        b = bloco('%s_%d' % (nome, round(x * 2 + z)))
        n = math.ceil((y - ate) / 0.2)
        fim = n * 0.3
        with b.frame(x, y, z, yaw):
            for i in range(1, n + 1):
                h = -0.2 * i + (0.05 if abs(y - 0.2 * i) < 0.04 else 0)
                b.k.tijolo(-w / 2, h - 0.07, (i - 1) * 0.3 - 0.02, w / 2, h, i * 0.3 + 0.02, cor)
                b.solido(-w / 2, h - 0.2, (i - 1) * 0.3, w / 2, h, i * 0.3 + 0.02)
            for s in (-1, 1):
                b.k.viga((s * w / 2, -0.16, -0.05), (s * w / 2, -0.2 * n - 0.16, fim), 0.07, 0.26, lado)
                if not guarda: continue
                for t in (0.06, 0.5, 0.94): b.k.tube((s * w / 2, -0.2 * n * t - 0.12, fim * t), (s * w / 2, -0.2 * n * t + 0.95, fim * t), 0.035, 0.035, 7, lado, (True, True))
                b.k.tube((s * w / 2, 0.95 - 0.2 * n * 0.04, fim * 0.04), (s * w / 2, 0.95 - 0.2 * n * 0.96, fim * 0.96), 0.035, 0.035, 7, lado, (True, True))
    o.depois.append(faz)


def flutuadores(o, lista, cor='BossReserved02', r=0.45, y=0.12):
    def faz():
        for i, (x0, x1, z) in enumerate(lista):
            b = bloco('boiao_%d' % round(z / 14))
            n = max(1, round((x1 - x0) / 2.4))
            for q in range(n):
                a, c = x0 + (x1 - x0) * q / n + 0.08, x0 + (x1 - x0) * (q + 1) / n - 0.08
                anel = lambda u, v: [(u, y + math.cos(math.tau * j / 12) * v, z + math.sin(math.tau * j / 12) * v) for j in range(12)]
                b.k.rings([anel(u, v) for u, v in ((a, r * 0.7), (a + 0.12, r), (c - 0.12, r), (c, r * 0.7))], lambda i_, j: cor if (q + i) % 4 else 'JumpOrange', (True, True))
            b.solido(x0, y - r, z - r, x1, y + r, z + r)
    o.depois.append(faz)


def estaca_guia(o, pontos, topo, pe, y, cor='BarkDark', r=0.17):
    def faz():
        for x, z in pontos:
            b = bloco('estaca_%d_%d' % (round(x / 14), round(z / 14)))
            b.k.tube((x, pe, z), (x, topo, z), r * 1.1, r, 9, cor, (True, True))
            anel = lambda v, h: [(x + math.sin(math.tau * j / 9) * v, h, z + math.cos(math.tau * j / 9) * v) for j in range(9)]
            b.k.rings([anel(v, h) for v, h in ((r * 1.06, -0.5), (r * 1.2, -0.45), (r * 1.2, 0.2), (r * 1.06, 0.26))], 'MossRock', (False, False))
            b.k.rings([anel(v, h) for v, h in ((r * 1.0, y), (r + 0.1, y), (r + 0.1, y + 0.1), (r * 1.0, y + 0.1))], 'SteelGrayDark', (True, True))
            b.k.rings([anel(v, h) for v, h in ((r * 1.25, topo - 0.02), (r * 1.25, topo + 0.05), (0.03, topo + 0.2))], 'EyeWhite', (True, True))
            b.solido(x - r, pe, z - r, x + r, topo, z + r)
    o.depois.append(faz)


def varal_de_luz(o, pontos, cai=0.5, cor='TorchGlow', nome='festa', passo=0.9, luz=7.0):
    def faz():
        b = bloco(nome)
        for a, c in zip(pontos, pontos[1:]):
            a, c = Vector(a), Vector(c)
            n = max(3, round((c - a).length / passo))
            pts = [a.lerp(c, i / n) - Vector((0, cai * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
            for p, q in zip(pts, pts[1:]): b.k.tube(tuple(p), tuple(q), 0.014, 0.014, 5, 'MetalDark', (True, True))
            for i, p in enumerate(pts[1:-1]):
                b.k.tube((p.x, p.y - 0.07, p.z), (p.x, p.y + 0.01, p.z), 0.022, 0.02, 6, 'MetalDark', (True, True))
                b.g.blob((p.x, p.y - 0.12, p.z), 0.055, (cor, 'BlossomYellow', 'HotSpark')[i % 3], 1)
    o.depois.append(faz)
    for a, c in zip(pontos, pontos[1:]): o.luzes.append((None, (a[0] + c[0]) / 2, (a[1] + c[1]) / 2 - cai, (a[2] + c[2]) / 2, cor, luz, 1.3))


def varre(b, pts, raios, cor, n=8, tag='k', chato=1.0, solido=False, liso=True):
    pts = [Vector(p) for p in pts]
    aneis, lado = [], None
    for i, p in enumerate(pts):
        rumo = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        if lado is None: lado = rumo.cross(Vector((0, 1, 0)) if abs(rumo.y) < 0.9 else Vector((1, 0, 0))).normalized()
        lado = (lado - rumo * lado.dot(rumo)).normalized()
        outro = rumo.cross(lado)
        r = raios[i] if isinstance(raios, (list, tuple)) else raios(i / (len(pts) - 1))
        aneis.append([tuple(p + lado * math.cos(math.tau * j / n) * r + outro * math.sin(math.tau * j / n) * r * chato) for j in range(n)])
    getattr(b, tag).rings(aneis, cor, (True, True), liso and n >= 7)
    if solido:
        for a, c in zip(aneis, aneis[1:]): b.casco(a + c)


def trelica(b, a, c, w, passos, cor, r=0.06, colide=True):
    a, c = Vector(a), Vector(c)
    rumo = (c - a).normalized()
    u = rumo.cross(Vector((0, 1, 0)) if abs(rumo.y) < 0.9 else Vector((1, 0, 0))).normalized()
    v = rumo.cross(u)
    quinas = [(u * x + v * y) * w / 2 for x, y in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
    for q in quinas: b.k.tube(tuple(a + q), tuple(c + q), r, r, 8, cor, (True, True))
    for i in range(passos):
        p0, p1 = a.lerp(c, i / passos), a.lerp(c, (i + 1) / passos)
        for k in range(4):
            q, s = quinas[k], quinas[(k + 1) % 4]
            b.k.tube(tuple(p0 + (q if i % 2 else s)), tuple(p1 + (s if i % 2 else q)), r * 0.6, r * 0.6, 6, cor, (True, True))
            b.k.tube(tuple(p1 + q), tuple(p1 + s), r * 0.6, r * 0.6, 6, cor, (True, True))
    if colide: b.casco([tuple(p + q) for p in (a, c) for q in quinas])


def rebites(b, pts, fora_, cor='SteelGrayDark', r=0.045, passo=0.45):
    for a, c, f in zip(pts, pts[1:], fora_):
        a, c, f = Vector(a), Vector(c), Vector(f).normalized()
        rumo = (c - a)
        n = max(1, round(rumo.length / passo))
        if rumo.length < 1e-4: continue
        u = rumo.normalized()
        v = f.cross(u)
        for i in range(n):
            p = a + rumo * ((i + 0.5) / n)
            base = [p + u * r + v * r, p - u * r + v * r, p - u * r - v * r, p + u * r - v * r]
            b.d.rings([[tuple(q) for q in base], [tuple(q + (p - q) * 0.55 + f * r * 0.8) for q in base]], cor, (False, True))


def pano_rasgado(b, grade, cor, esp=0.03): casca(b, grade, esp, cor, cor, eixo=lambda i, j: Vector(grade[i][j]) + Vector((0.01, -9, 0.02)), colide=False, petala=None)


def rede_de_luz(o, base, boia, nivel): cabo_guia(o, [base, ((base[0] * 2 + boia[0]) / 3, (base[1] * 2 + nivel) / 3, (base[2] * 2 + boia[1]) / 3), ((base[0] + boia[0] * 2) / 3, (base[1] + nivel * 2) / 3, (base[2] + boia[1] * 2) / 3), (boia[0], nivel - 0.6, boia[1])], 'HotSpark', 'subida', 9)
