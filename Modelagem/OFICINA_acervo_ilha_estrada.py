from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *

brilhos.update({'est_bomba_antiga': ('TorchGlow', 5.0, 1.0), 'est_bomba_moderna': ('Flash', 4.0, 0.7), 'est_estufa': ('TorchGlow', 3.5, 0.8), 'est_projetor': ('Flash', 5.0, 1.0), 'est_forno_barro': ('TorchGlow', 6.0, 1.4), 'est_pipoqueira': ('TorchGlow', 4.5, 1.0), 'est_totem_preco': ('Flash', 9.0, 1.6), 'est_lustre_roda': ('TorchGlow', 8.5, 2.0), 'est_sirene': ('LightBladeRed', 5.0, 0.7)})
chamasLenha = 'HotSpark'


def secao(z, meia, baixo, cima, n=12, quina=3.2, topo=0.0):
    pts = []
    cy, hy = (baixo + cima) / 2, (cima - baixo) / 2
    for i in range(n):
        a = math.tau * (i + 0.5) / n
        c, s = math.cos(a), math.sin(a)
        r = (abs(c) ** quina + abs(s) ** quina) ** (-1 / quina)
        x, y = c * r * meia, s * r
        pts.append((x * (1 - topo * max(0, y)), cy + y * hy, z))
    return pts


def lataria(p, linhas, cor, n=12, quina=3.2, em='k'):
    aneis = [secao(z, m, a, b, n, quina, (t[0] if t else 0.0)) for z, m, a, b, *t in linhas]
    return p.aneis(aneis, cor, liso=True, em=em)


def rodaCarro(p, x, z, r=0.32, w=0.2, murcha=False, calota='SteelGrayLight'):
    s = 1 if x > 0 else -1
    with p.frame(x, r - (0.05 if murcha else 0), z):
        p.torno([(r * 0.7, -s * w / 2), (r, -s * w * 0.36), (r, s * w * 0.36), (r * 0.72, s * w / 2)], 'Rubber', 14, eixo='x')
        p.torno([(r * 0.66, s * w * 0.42), (r * 0.6, s * (w / 2 + 0.012)), (r * 0.2, s * (w / 2 + 0.03)), (0.02, s * (w / 2 + 0.034))], calota, 12, eixo='x')


def rasga(p, x, z, r=0.36, s=1): p.torno([(r, x - s * 0.02), (r, x + s * 0.012)], 'ClothBlack', 16, (0, 0.365, z), 'x')


def vidros(p, base, cima, y0, y1, cor, faixas=(2, 1), vidro='VisorGlass', folga=0.07):
    z0, z1, w0 = base
    t0, t1, w1 = cima
    a = [(-w0, y0, z0), (w0, y0, z0), (w0, y0, z1), (-w0, y0, z1)]
    b = [(-w1, y1, t0), (w1, y1, t0), (w1, y1, t1), (-w1, y1, t1)]
    c = [(-w1 * 0.9, y1 + 0.05, t0 + 0.12), (w1 * 0.9, y1 + 0.05, t0 + 0.12), (w1 * 0.9, y1 + 0.05, t1 - 0.12), (-w1 * 0.9, y1 + 0.05, t1 - 0.12)]
    p.aneis([[q for q in r] for r in (a, b, c)], cor)
    lados = [(0, 1, 1), (1, 2, faixas[0]), (2, 3, 1), (3, 0, faixas[0])]
    for i, j, n in lados:
        A, B, C, D = (Vector(q) for q in (a[i], a[j], b[j], b[i]))
        normal = (B - A).cross(D - A).normalized()
        meio = Vector((0, (y0 + y1) / 2, (z0 + z1) / 2))
        if normal.dot((A + C) / 2 - meio) < 0: normal = -normal
        for q in range(n):
            u0, u1 = q / n + folga / (B - A).length * (1.2 if q == 0 else 0.45), (q + 1) / n - folga / (B - A).length * (1.2 if q == n - 1 else 0.45)
            pt = lambda u, v: (A.lerp(B, u)).lerp(D.lerp(C, u), v) + normal * 0.008
            f = [pt(u0, 0.1), pt(u1, 0.1), pt(u1, 0.9), pt(u0, 0.9)]
            if (f[1] - f[0]).cross(f[3] - f[0]).dot(normal) < 0: f = f[::-1]
            p.face([tuple(v) for v in f], vidro)


def frenteCarro(p, z, w, y, cor='SteelGrayLight', farol=0.09, grade=True):
    for s in (-1, 1):
        p.torno([(farol + 0.02, z - 0.09), (farol + 0.02, z + 0.02), (farol, z + 0.03)], cor, 12, (s * (w - 0.14), y, 0), 'z')
        p.torno([(farol, z + 0.028), (farol * 0.6, z + 0.045), (0.01, z + 0.05)], 'EyeWhite', 12, (s * (w - 0.14), y, 0), 'z')
    if grade:
        p.bloco(-w + 0.3, y - 0.07, z - 0.05, w - 0.3, y + 0.07, z + 0.022, 'ClothBlack')
        for i in range(3): p.bloco(-w + 0.31, y - 0.045 + i * 0.04, z + 0.02, w - 0.31, y - 0.03 + i * 0.04, z + 0.032, cor)


def parachoque(p, z, w, y, s):
    a, b = sorted((z - s * 0.05, z + s * 0.05))
    p.bloco(-w, y - 0.055, a, w, y + 0.055, b, 'SteelGrayLight', 0.018)
    for q in (-1, 1): p.bloco(q * w * 0.5 - 0.03, y - 0.09, min(z, z + s * 0.08), q * w * 0.5 + 0.03, y + 0.09, max(z, z + s * 0.08), 'SteelGrayLight', 0.01)
    p.bloco(-0.2, y + 0.06, min(z, z + s * 0.02), 0.2, y + 0.17, max(z, z + s * 0.02), 'PlasterOchre')


def lanternas(p, z, w, y):
    for s in (-1, 1): p.bloco(s * (w - 0.14) - 0.1, y - 0.06, z - 0.03, s * (w - 0.14) + 0.1, y + 0.06, z + 0.02, 'ClothRed', 0.012)


def sedan(p, cor, teto, perua=False, picape=False):
    lataria(p, [(-2.18, 0.7, 0.42, 0.8), (-2.1, 0.8, 0.32, 0.9), (-1.1, 0.85, 0.25, 0.95), (0.2, 0.86, 0.25, 0.95), (1.2, 0.84, 0.25, 0.92), (2.02, 0.79, 0.3, 0.86), (2.14, 0.7, 0.42, 0.78)], cor, 12, 5)
    if picape:
        vidros(p, (-0.35, 0.95, 0.77), (-0.22, 0.42, 0.64), 0.92, 1.42, teto, (1, 1))
        p.bloco(-0.7, 0.93, -2.02, 0.7, 0.962, -0.42, 'ClothBlack')
        for x0, x1, z0, z1 in ((-0.8, -0.7, -2.08, -0.4), (0.7, 0.8, -2.08, -0.4), (-0.7, 0.7, -2.08, -1.99)): p.bloco(x0, 0.86, z0, x1, 1.16, z1, cor, 0.015)
    elif perua: vidros(p, (-2.08, 0.95, 0.77), (-1.86, 0.35, 0.64), 0.92, 1.42, teto, (3, 1))
    else: vidros(p, (-1.45, 0.9, 0.77), (-0.92, 0.3, 0.62), 0.92, 1.4, teto, (2, 1))
    frenteCarro(p, 2.135, 0.76, 0.63)
    lanternas(p, -2.15, 0.76, 0.66)
    parachoque(p, 2.2, 0.8, 0.42, 1)
    parachoque(p, -2.24, 0.8, 0.42, -1)
    for s in (-1, 1):
        p.bloco(s * 0.855 - 0.012, 0.6, -1.9, s * 0.855 + 0.012, 0.635, 1.85, 'SteelGrayLight', em='d')
        for z in (-0.62, 0.22): p.bloco(s * 0.862 - 0.012, 0.77, z, s * 0.862 + 0.014, 0.795, z + 0.16, 'SteelGrayLight', em='d')
        p.bloco(min(s * 0.8, s * 0.98), 0.95, 0.62, max(s * 0.8, s * 0.98), 1.06, 0.68, 'SteelGrayLight', 0.01, em='d')
        for z in (-1.32, 1.34):
            rasga(p, s * 0.85, z, 0.36, s)
            rodaCarro(p, s * 0.8, z, 0.31)


def besouro(p, cor):
    lataria(p, [(-1.98, 0.32, 0.42, 0.66), (-1.8, 0.52, 0.32, 0.92), (-1.2, 0.62, 0.26, 1.12), (-0.4, 0.66, 0.24, 1.0), (0.7, 0.64, 0.24, 0.98), (1.3, 0.55, 0.28, 0.94), (1.75, 0.38, 0.36, 0.8), (1.92, 0.2, 0.44, 0.66)], cor, 12, 2.6)
    lataria(p, [(-1.32, 0.46, 0.85, 1.05, 0.1), (-1.02, 0.6, 0.8, 1.32, 0.14), (-0.45, 0.66, 0.8, 1.5, 0.16), (0.2, 0.65, 0.8, 1.48, 0.16), (0.62, 0.6, 0.8, 1.3, 0.14), (0.92, 0.52, 0.85, 1.0, 0.1)], cor, 14, 3.4)
    for s in (-1, 1):
        for z, y1 in ((-1.22, 0.8), (1.2, 0.78)):
            with p.frame(s * 0.64, 0, 0): lataria(p, [(z - 0.52, 0.03, 0.3, 0.36), (z - 0.4, 0.15, 0.3, 0.62), (z, 0.18, 0.34, y1), (z + 0.4, 0.15, 0.3, 0.6), (z + 0.52, 0.03, 0.28, 0.34)], cor, 10, 2.4)
            rasga(p, s * 0.815, z, 0.36, s)
            rodaCarro(p, s * 0.77, z, 0.31, 0.18)
        p.bloco(min(s * 0.6, s * 0.8), 0.27, -0.78, max(s * 0.6, s * 0.8), 0.32, 0.76, 'ClothBlack', 0.01)
        p.torno([(0.11, 1.56), (0.1, 1.62), (0.02, 1.65)], 'EyeWhite', 12, (s * 0.62, 0.68, 0), 'z')
        p.bloco(s * 0.62 - 0.06, 0.6, -1.74, s * 0.62 + 0.06, 0.74, -1.68, 'ClothRed', 0.012)
        for z0, z1, y0, y1, t in ((-0.86, -0.4, 1.02, 1.34, 0.0), (-0.32, 0.4, 1.0, 1.36, 0.0)):
            x = lambda y: s * (0.665 - 0.16 * max(0.0, (y - 1.12) / 0.38) * 0.66 + 0.012)
            q = [(x(y0), y0, z0), (x(y0), y0, z1 + (0.1 if z1 > 0 else 0)), (x(y1), y1, z1 - (0.06 if z1 > 0 else 0)), (x(y1), y1, z0 + (0.14 if z1 < 0 else 0))]
            p.face(q if s < 0 else q[::-1], 'VisorGlass')
    p.face([(-0.44, 1.02, 0.905), (0.44, 1.02, 0.905), (0.4, 1.33, 0.64), (-0.4, 1.33, 0.64)], 'VisorGlass')
    p.face([(0.34, 1.1, -1.3), (-0.34, 1.1, -1.3), (-0.3, 1.32, -1.08), (0.3, 1.32, -1.08)], 'VisorGlass')
    parachoque(p, 1.98, 0.72, 0.44, 1)
    parachoque(p, -2.04, 0.72, 0.44, -1)


def perua_alta(p, cor, claro_='EyeWhite'):
    dois = lambda i, q: claro_ if 0 <= q <= 6 else cor
    n = 14
    aneis = [secao(z, m, a, b, n, 4.5, 0.12) for z, m, a, b in ((-2.12, 0.74, 0.42, 1.7), (-2.02, 0.83, 0.32, 1.88), (0, 0.86, 0.28, 1.94), (1.72, 0.85, 0.3, 1.9), (2.02, 0.8, 0.36, 1.72), (2.14, 0.7, 0.44, 1.2))]
    p.aneis(aneis, dois, liso=True)
    for s in (-1, 1):
        for i in range(4):
            z0 = -1.86 + i * 0.86
            q = [(s * 0.872, 1.2, z0), (s * 0.872, 1.2, z0 + 0.72), (s * 0.828, 1.6, z0 + 0.72), (s * 0.828, 1.6, z0)]
            p.face(q if s < 0 else q[::-1], 'VisorGlass')
        p.bloco(s * 0.868 - 0.012, 1.05, -2.0, s * 0.868 + 0.012, 1.09, 1.8, 'SteelGrayLight', em='d')
        p.torno([(0.15, 2.08), (0.14, 2.14), (0.02, 2.17)], 'EyeWhite', 14, (s * 0.52, 0.82, 0), 'z')
        p.bloco(s * 0.66 - 0.05, 0.7, -2.15, s * 0.66 + 0.05, 0.98, -2.08, 'ClothRed', 0.012)
        for z in (-1.25, 1.2):
            rasga(p, s * 0.862, z, 0.36, s)
            rodaCarro(p, s * 0.8, z, 0.32)
        q = [(s * 0.05, 1.2, 2.135), (s * 0.66, 1.2, 2.105), (s * 0.6, 1.62, 2.055), (s * 0.05, 1.62, 2.075)]
        p.face(q if s > 0 else q[::-1], 'VisorGlass')
    p.face([(0.6, 1.2, -2.122), (-0.6, 1.2, -2.122), (-0.54, 1.62, -2.112), (0.54, 1.62, -2.112)], 'VisorGlass')
    p.torno([(0.14, 2.12), (0.13, 2.165)], 'SteelGrayLight', 16, (0, 0.98, 0), 'z')
    parachoque(p, 2.2, 0.84, 0.46, 1)
    parachoque(p, -2.2, 0.84, 0.46, -1)


@cid('est_carro', 1.96, 4.64, 1.94, 'carro inteiro parado: sedã, besouro, perua, furgão, picape', variantes=8, solido=[(-0.86, 0, -2.2, 0.86, 0.95, 2.2), (-0.7, 0.95, -1.3, 0.7, 1.42, 0.7)], fora=True)
def carroParado(p, rng, i):
    if i == 0: sedan(p, 'ClothOrange', 'PlasterCream')
    if i == 1: besouro(p, 'PlasterSky')
    if i == 2: sedan(p, 'PlasterMint', 'PlasterMint', perua=True)
    if i == 3: perua_alta(p, 'LabTeal')
    if i == 4: sedan(p, 'TimberRed', 'TimberRed', picape=True)
    if i == 5: besouro(p, 'MechaYellow')
    if i == 6: sedan(p, 'ClothNavy', 'EyeWhite')
    if i == 7: perua_alta(p, 'ClothRed', 'PlasterCream')


@cid('est_carro_prensado', 1.98, 4.39, 1.76, 'pilha de três carros prensados', variantes=3, fora=True)
def carroPrensado(p, rng, i):
    cores = (('ClothBlue', 'Rust', 'PlasterMint'), ('ClothOrange', 'PlasterCream', 'Rust'), ('Rust', 'TimberRed', 'PlasterSky'))[i]
    y = 0.0
    for q, cor in enumerate(cores):
        h = rng.uniform(0.52, 0.62)
        with p.frame(rng.uniform(-0.05, 0.05), y, rng.uniform(-0.08, 0.08), rng.uniform(-3, 3)):
            def bate(v): return v * rng.uniform(0.94, 1.03)
            aneis = [[(bate(x) * m, max(0.0, (yy - 0.1) * h / 0.8 + rng.uniform(-0.02, 0.02)), z) for x, yy, _ in secao(z, 0.86, 0.1, 0.9, 12, 4)] for z, m in ((-2.1, 0.88), (-1.4, 1.0), (-0.6, 0.97), (0.3, 1.02), (1.2, 0.98), (2.1, 0.86))]
            p.aneis(aneis, lambda a, b, cor=cor: cor if (a * 5 + b * 3 + q) % 7 else 'Rust')
            for s in (-1, 1):
                for z in (-1.3, 1.3): p.torno([(0.2, s * 0.84), (0.22, s * 0.88), (0.06, s * 0.9)], 'ClothBlack', 10, (0, h * 0.45, z), 'x')
                p.bloco(s * 0.6 - 0.12, h * 0.4, 2.05, s * 0.6 + 0.12, h * 0.7, 2.12, 'SteelGrayLight', em='d')
        y += h - 0.02


@cid('est_caminhao', 2.66, 9.60, 3.10, 'caminhão de carga antigo, focinho em +z', variantes=2, fora=True, solido=[(-1.2, 0, -4.75, 1.2, 1.15, 0.9), (-1.2, 1.15, -4.75, -1.08, 2.2, 0.9), (1.08, 1.15, -4.75, 1.2, 2.2, 0.9), (-1.1, 1.15, 0.78, 1.1, 2.3, 0.9), (-1.1, 0, 1.05, 1.1, 2.75, 2.95), (-0.85, 0, 2.95, 0.85, 1.8, 4.7)])
def caminhao(p, rng, i):
    cor, faixa = (('ClothRed', 'PlasterCream'), ('PaintGreen', 'MechaYellow'))[i]
    for s in (-1, 1): p.bloco(s * 0.42 - 0.07, 0.62, -4.7, s * 0.42 + 0.07, 0.84, 4.3, 'ClothBlack')
    lataria(p, [(2.7, 0.78, 0.8, 1.9), (3.4, 0.74, 0.78, 1.82), (4.2, 0.62, 0.78, 1.72), (4.52, 0.52, 0.82, 1.6)], cor, 12, 3.6)
    p.bloco(-0.5, 0.84, 4.46, 0.5, 1.6, 4.56, 'SteelGrayLight', 0.03)
    for q in range(7): p.bloco(-0.42 + q * 0.13, 0.92, 4.555, -0.36 + q * 0.13, 1.52, 4.575, 'ClothBlack')
    p.bloco(-1.05, 0.78, 1.05, 1.05, 1.78, 2.75, cor, 0.05)
    vidros(p, (1.06, 2.74, 1.04), (1.12, 2.4, 0.96), 1.76, 2.56, cor, (1, 1))
    p.bloco(-1.07, 1.62, 1.1, 1.07, 1.7, 2.7, faixa, em='d')
    p.bloco(-0.95, 2.6, 1.2, 0.95, 2.68, 2.35, faixa, 0.03)
    p.bloco(-0.6, 2.68, 2.1, 0.6, 2.86, 2.2, faixa, 0.02)
    p.texto(('ESTRELA DO SUL', 'VAI COM CALMA')[i], (0, 2.77, 2.206), 0.1, 'ClothNavy', largura=1.1)
    for s in (-1, 1):
        with p.frame(s * 0.86, 0, 0): lataria(p, [(2.95, 0.1, 0.62, 0.78), (3.2, 0.24, 0.7, 1.1), (3.72, 0.27, 0.8, 1.28), (4.25, 0.24, 0.72, 1.1), (4.5, 0.12, 0.62, 0.8)], cor, 10, 2.8)
        p.torno([(0.17, 4.42), (0.18, 4.52), (0.16, 4.54), (0.02, 4.57)], 'EyeWhite', 14, (s * 0.8, 1.2, 0), 'z')
        rasga2 = [(0.55, s * 1.08 - 0.02), (0.55, s * 1.13)]
        p.torno(rasga2, 'ClothBlack', 16, (0, 0.55, 3.72), 'x')
        rodaCarro(p, s * 1.02, 3.72, 0.5, 0.26, calota=faixa)
        for z in (-3.4, -2.2):
            rodaCarro(p, s * 1.02, z, 0.5, 0.36, calota=faixa)
        p.bloco(min(s * 0.98, s * 1.22), 0.5, 1.1, max(s * 0.98, s * 1.22), 0.6, 2.6, 'SteelGrayDark', 0.01)
        p.cano([(s * 1.06, 1.9, 2.72), (s * 1.24, 1.98, 2.8), (s * 1.24, 2.3, 2.8), (s * 1.02, 2.4, 2.6)], 0.018, 'SteelGrayLight', 6)
        p.bloco(s * 1.24 - 0.09, 1.98, 2.8, s * 1.24 + 0.09, 2.3, 2.84, 'ClothBlack', 0.01)
        p.cano([(s * 0.92, 0.9, 0.96), (s * 0.92, 3.1, 0.96)], 0.06, 'SteelGrayLight', 8)
    p.bloco(-1.1, 0.5, 4.56, 1.1, 0.76, 4.7, 'SteelGrayLight', 0.03)
    p.bloco(-1.2, 0.98, -4.76, 1.2, 1.15, 0.92, 'WoodDark', topo='PlankDark')
    for s in (-1, 1):
        a, c = sorted((s * 1.09, s * 1.17))
        for q in range(4): p.bloco(a, 1.2 + q * 0.25, -4.685, c, 1.42 + q * 0.25, 0.87, ('WoodLight', faixa, 'WoodLight', cor)[q])
        a, c = sorted((s * 1.06, s * 1.2))
        for z in (-4.7, -3.3, -1.9, -0.5, 0.8): p.bloco(a, 1.14, z, c, 2.22, z + 0.1, 'WoodDark')
    for q in range(4): p.bloco(-1.08, 1.2 + q * 0.25, 0.8, 1.08, 1.42 + q * 0.25, 0.88, ('WoodLight', faixa, 'WoodLight', cor)[q])
    for s in (-1, 1): p.bloco(s * 0.98 - 0.12, 0.6, -4.8, s * 0.98 + 0.12, 0.78, -4.74, 'ClothRed', 0.01)
    p.bloco(-0.75, 0.42, -4.79, 0.75, 0.62, -4.74, 'PlasterCream')
    with p.frame(0, 0, 0, 180): p.texto(('NA VOLTA EU PAGO', 'SAUDADE NÃO TEM FREIO')[i], (0, 0.52, 4.795), 0.09, 'ClothNavy', largura=1.35)


def mangueira(p, a, meio, b, cor='ClothBlack', r=0.018): p.cano([a, meio, b], r, cor, 6, 0.3)


@cid('est_bomba_moderna', 1.01, 0.59, 1.88, 'bomba de posto dos anos 70; mostrador dos dois lados', variantes=3, luz=(0, 1.62, 0.45), fora=True)
def bombaModerna(p, rng, i):
    cor = ('ClothOrange', 'LabTeal', 'TimberRed')[i]
    p.bloco(-0.44, 0, -0.27, 0.44, 0.08, 0.27, 'SteelGrayDark', 0.01)
    p.bloco(-0.42, 0.08, -0.25, 0.42, 1.12, 0.25, 'EyeWhite', 0.03)
    p.bloco(-0.43, 0.5, -0.258, 0.43, 0.7, 0.258, cor, 0.012)
    p.bloco(-0.45, 1.12, -0.28, 0.45, 1.62, 0.28, cor, 0.04)
    p.bloco(-0.4, 1.62, -0.12, 0.4, 1.88, 0.12, 'PlasterCream', 0.03)
    for s in (-1, 1):
        a, c = sorted((s * 0.275, s * 0.29))
        p.bloco(-0.36, 1.2, a, 0.36, 1.54, c, 'ClothBlack')
        for q, t in enumerate(('0 4 7 1', '1 8,5', '0,43')):
            with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(t, (0.08, 1.48 - q * 0.105, 0.295), 0.06, 'HotSpark', em='g')
        a, c = sorted((s * 0.12, s * 0.128))
        with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(('GASOLINA', 'ÁLCOOL', 'DIESEL')[i], (0, 1.75, 0.126), 0.1, 'ClothNavy', largura=0.66)
        a, c = sorted((s * 0.25, s * 0.262))
        p.bloco(-0.3, 0.16, a, 0.3, 0.44, c, 'SteelGrayLight', em='d')
    for s in (-1, 1):
        p.bloco(min(s * 0.42, s * 0.5), 0.86, -0.08, max(s * 0.42, s * 0.5), 1.06, 0.08, 'SteelGrayDark', 0.01)
        p.cano([(s * 0.47, 1.0, 0.0), (s * 0.47, 0.9, 0.12), (s * 0.47, 1.06, 0.2)], 0.025, 'SteelGrayLight', 6)
        mangueira(p, (s * 0.46, 1.4, -0.1), (s * 0.49, 0.2, -0.05), (s * 0.47, 0.98, 0.0))


@cid('est_bomba_antiga', 0.84, 0.74, 2.40, 'bomba antiga de globo de vidro aceso', variantes=2, luz=(0, 2.1, 0.35), fora=True)
def bombaAntiga(p, rng, i):
    cor = ('TimberRed', 'PaintGreen')[i]
    p.torno([(0.31, 0), (0.31, 0.06), (0.27, 0.1), (0.27, 0.2)], 'SteelGrayDark', 16)
    p.torno([(0.255, 0.2), (0.255, 0.75), (0.24, 0.8), (0.24, 1.1), (0.29, 1.16)], cor, 16)
    p.torno([(0.262, 0.44), (0.262, 0.52)], 'PlasterCream', 16)
    p.torno([(0.3, 1.16), (0.33, 1.2), (0.33, 1.66), (0.28, 1.76), (0.1, 1.82), (0.1, 1.86)], cor, 16)
    for s in (0, 180):
        with p.frame(0, 0, 0, s):
            p.torno([(0.27, 0.3), (0.27, 0.345), (0.245, 0.35)], 'SteelGrayLight', 16, (0, 1.43, 0), 'z')
            p.torno([(0.243, 0.335), (0.243, 0.356)], 'EyeWhite', 16, (0, 1.43, 0), 'z')
            for q in range(12):
                a = math.radians(q * 30)
                p.bloco(math.sin(a) * 0.2 - 0.01, 1.43 + math.cos(a) * 0.2 - 0.014, 0.355, math.sin(a) * 0.2 + 0.01, 1.43 + math.cos(a) * 0.2 + 0.014, 0.36, 'ClothBlack', em='d')
            p.barra((0, 1.43, 0.362), (0.1, 1.55, 0.362), 0.02, 0.006, 'ClothRed', em='d')
            p.texto('LITROS', (0, 1.36, 0.359), 0.05, 'ClothNavy', em='d')
    p.torno([(0.1, 1.86), (0.11, 1.89), (0.2, 1.96), (0.25, 2.1), (0.22, 2.26), (0.12, 2.37), (0.02, 2.4)], 'PlasterCream', 16, em='g')
    p.torno([(0.13, 1.84), (0.13, 1.9)], 'Brass', 14)
    p.bloco(0.26, 0.92, -0.05, 0.4, 1.02, 0.05, 'Brass', 0.01)
    mangueira(p, (0.31, 1.3, -0.04), (0.42, 0.24, -0.02), (0.36, 0.98, 0.0))
    p.cano([(-0.3, 1.2, 0), (-0.4, 1.2, 0), (-0.4, 0.86, 0.1)], 0.02, 'Brass', 6)


@cid('est_totem_preco', 2.40, 0.50, 6.20, 'totem de posto com marca e preços acesos', luz=(0, 3.6, 0.8), variantes=2, fora=True, solido=[(-1.0, 0, -0.18, -0.7, 5.9, 0.18), (0.7, 0, -0.18, 1.0, 5.9, 0.18)])
def totemPreco(p, rng, i):
    cor, nome, sub = (('LabTeal', 'MARÉ ALTA', 'AUTO POSTO'), ('TimberRed', 'DA ESTRADA', 'POSTO E PARADA'))[i]
    for s in (-1, 1): p.bloco(s * 0.85 - 0.13, 0, -0.13, s * 0.85 + 0.13, 6.0, 0.13, 'EyeWhite', 0.02)
    p.bloco(-1.2, 4.2, -0.22, 1.2, 6.2, 0.22, cor, 0.06)
    p.bloco(-0.995, 2.3, -0.16, 0.995, 4.0, 0.16, 'ClothBlack', 0.03)
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            p.texto(nome, (0, 4.86, 0.226), 0.36, 'EyeWhite', em='g', largura=2.1)
            p.texto(sub, (0, 4.45, 0.226), 0.16, 'PlasterOchre', em='g', largura=1.8)
            for r, c in ((0.42, 'HotSpark'), (0.3, 'ClothOrange')): p.torno([(r, 0.2 + (0.42 - r) * 0.1), (r, 0.23 + (0.42 - r) * 0.2)], c, 20, (0, 5.62, 0), 'z', em='g' if r > 0.4 else 'k')
            for q in range(3): p.prisma([(-0.36 + 0.02 * q, 5.5 - q * 0.1), (-0.18, 5.58 - q * 0.1), (0, 5.5 - q * 0.1), (0.18, 5.58 - q * 0.1), (0.36, 5.5 - q * 0.1), (0.36, 5.45 - q * 0.1), (0.18, 5.52 - q * 0.1), (0, 5.44 - q * 0.1), (-0.18, 5.52 - q * 0.1), (-0.36, 5.45 - q * 0.1)], 'z', 0.225, 0.275, 'EyeWhite') if q < 2 else None
            for q, (a, b) in enumerate((('GASOLINA', '0,43'), ('ÁLCOOL', '0,27'), ('DIESEL', '0,19'))):
                p.texto(a, (-0.44, 3.68 - q * 0.54, 0.165), 0.16, 'EyeWhite', largura=0.9)
                p.texto(b, (0.52, 3.68 - q * 0.54, 0.165), 0.3, 'HotSpark', em='g')


@cid('est_pilha_pneus', 1.40, 1.26, 1.27, 'pilhas de pneu; duas alturas', variantes=3, fora=True)
def pilhaPneus(p, rng, i):
    def pneu(x, y, z, r, g=0):
        with p.frame(x, y, z, g): p.torno([(r * 0.58, 0.015), (r * 0.92, 0), (r, 0.05), (r, 0.16), (r * 0.92, 0.21), (r * 0.58, 0.195)], 'Rubber', 12, tampas=(False, False)) and p.torno([(r * 0.58, 0.195), (r * 0.55, 0.1), (r * 0.58, 0.015)], 'ClothBlack', 12, tampas=(False, False))
    for (x, z), n in zip(((-0.38, -0.25), (0.38, -0.3), (0.02, 0.34)), ((6, 4, 2), (3, 6, 4), (5, 5, 1))[i]):
        for q in range(n): pneu(x + rng.uniform(-0.025, 0.025), q * 0.212, z + rng.uniform(-0.02, 0.02), rng.uniform(0.29, 0.31))


@cid('est_expositor_pneus', 2.40, 0.64, 1.95, 'cavalete de aço com pneus em pé', frente=0.5)
def expositorPneus(p, rng, i):
    for x in (-1.15, 1.15):
        for z in (-0.26, 0.26): p.bloco(x - 0.03, 0, z - 0.03, x + 0.03, 1.7, z + 0.03, 'MechaYellow', 0.006)
    for y in (0.3, 1.1):
        for z in (-0.2, 0.2): p.barra((-1.17, y, z), (1.17, y, z), 0.05, 0.05, 'SteelGrayDark')
        for q in range(8 if y < 1 else 7):
            x = -0.98 + q * 0.28
            p.torno([(0.19, x - 0.09), (0.3, x - 0.1), (0.32, x - 0.05), (0.32, x + 0.05), (0.3, x + 0.1), (0.19, x + 0.09)], 'Rubber', 14, (0, y + 0.31, 0), 'x', tampas=(False, False))
            p.torno([(0.19, x + 0.09), (0.18, x), (0.19, x - 0.09)], 'ClothBlack', 14, (0, y + 0.31, 0), 'x', tampas=(False, False))
    p.bloco(-1.2, 1.72, -0.28, 1.2, 1.95, -0.22, 'TimberRed', 0.01)
    p.texto('PNEUS', (0, 1.835, -0.215), 0.14, 'PlasterCream')


@cid('est_elevador_carro', 3.00, 4.24, 3.26, 'elevador de oficina com carro no alto; passa-se por baixo (2 m)', variantes=2, solido=[(-1.5, 0, -0.3, -1.12, 3.8, 0.3), (1.12, 0, -0.3, 1.5, 3.8, 0.3), (-0.86, 2.15, -2.2, 0.86, 3.5, 2.2)])
def elevadorCarro(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 1.3 - 0.18, 0, -0.28, s * 1.3 + 0.18, 0.05, 0.28, 'SteelGrayDark')
        p.bloco(s * 1.3 - 0.13, 0.05, -0.16, s * 1.3 + 0.13, 3.8, 0.16, 'ClothBlue', 0.02)
        p.bloco(min(s * 1.17, s * 1.0), 2.12, -0.2, max(s * 1.17, s * 1.0), 2.42, 0.2, 'MechaYellow', 0.02)
        for z in (-1, 1): p.barra((s * 1.02, 2.2, z * 0.1), (s * 0.55, 2.2, z * 1.0), 0.1, 0.08, 'MechaYellow')
        p.bloco(min(s * 1.42, s * 1.5), 1.2, -0.1, max(s * 1.42, s * 1.5), 1.5, 0.1, 'EyeWhite', 0.01, em='d')
    p.barra((-1.2, 3.74, 0), (1.2, 3.74, 0), 0.1, 0.1, 'ClothBlue')
    with p.frame(0, 2.0, 0): besouro(p, ('PlasterMint', 'PlasterCream')[i])


@cid('est_armario_oleo', 1.60, 0.44, 2.00, 'prateleira de óleo, filtros e correias', frente=0.6, variantes=2)
def armarioOleo(p, rng, i):
    armacao(p, -0.78, 0.78, 0, 1.9, -0.2, 0.2, 0.04, ('TimberRed', 'LabTeal')[i])
    p.bloco(-0.76, 0.03, -0.19, 0.76, 1.85, -0.17, 'PlasterCream')
    p.bloco(-0.8, 1.82, -0.225, 0.8, 2.0, 0.22, ('TimberRed', 'LabTeal')[i], 0.01)
    p.texto('ÓLEO E FILTROS', (0, 1.91, 0.226), 0.09, 'PlasterCream', largura=1.3)
    for l in range(4):
        y = 0.08 + l * 0.44
        p.bloco(-0.75, y - 0.03, -0.18, 0.75, y, 0.19, 'SteelGrayLight')
        x = -0.68
        while x < 0.66:
            c = rng.choice(('MechaYellow', 'ClothRed', 'PaintGreen', 'ClothNavy', 'ClothOrange'))
            for _ in range(rng.randint(2, 4)):
                if x > 0.68: break
                if l % 2:
                    p.torno([(0.05, y), (0.05, y + 0.17), (0.048, y + 0.175)], c, 9, (x, 0, 0.08))
                    p.torno([(0.0505, y + 0.05), (0.0505, y + 0.11)], 'PlasterCream', 9, (x, 0, 0.08))
                    x += 0.107
                else:
                    p.bloco(x - 0.05, y, 0.0, x + 0.055, y + 0.21, 0.14, c, 0.008)
                    p.bloco(x - 0.02, y + 0.2, 0.05, x + 0.02, y + 0.25, 0.09, 'ClothBlack')
                    p.bloco(x - 0.04, y + 0.06, 0.139, x + 0.045, y + 0.13, 0.144, 'EyeWhite')
                    x += 0.118
            x += 0.05


@cid('est_desmonta_pneu', 0.73, 0.94, 1.50, 'máquina de desmontar pneu com roda em cima', frente=0.5)
def desmontaPneu(p, rng, i):
    p.bloco(-0.36, 0, -0.36, 0.36, 0.62, 0.36, 'ClothRed', 0.03)
    p.bloco(-0.3, 0.12, 0.355, 0.3, 0.42, 0.37, 'SteelGrayDark')
    p.torno([(0.3, 0.62), (0.3, 0.68), (0.1, 0.7)], 'SteelGrayLight', 16)
    p.torno([(0.2, 0.7), (0.34, 0.69), (0.37, 0.75), (0.37, 0.84), (0.34, 0.9), (0.2, 0.89)], 'Rubber', 16)
    p.torno([(0.2, 0.86), (0.2, 0.895), (0.04, 0.9), (0.04, 0.95)], 'SteelGrayLight', 12)
    p.bloco(-0.06, 0.6, -0.47, 0.06, 1.5, -0.35, 'SteelGrayDark', 0.01)
    p.bloco(-0.05, 1.4, -0.4, 0.05, 1.5, 0.3, 'SteelGrayDark', 0.01)
    p.cano([(0, 1.5, 0.24), (0, 0.95, 0.24)], 0.03, 'SteelGrayLight', 8)
    for x in (-0.2, 0, 0.2): p.barra((x, 0.06, 0.34), (x, 0.04, 0.46), 0.09, 0.03, 'SteelGrayDark')


@cid('est_calibrador', 0.40, 0.33, 1.60, 'calibrador de pneu com mangueira enrolada', fora=True)
def calibrador(p, rng, i):
    p.bloco(-0.2, 0, -0.16, 0.2, 0.06, 0.16, 'Concrete')
    p.cano([(0, 0.05, 0), (0, 1.1, 0)], 0.05, 'EyeWhite', 10)
    p.bloco(-0.2, 1.05, -0.12, 0.2, 1.6, 0.12, 'ClothBlue', 0.04)
    p.torno([(0.13, 0.12), (0.13, 0.14)], 'EyeWhite', 16, (0, 1.38, 0), 'z')
    p.barra((0, 1.38, 0.148), (0.06, 1.46, 0.148), 0.014, 0.006, 'ClothRed', em='d')
    p.texto('AR', (0, 1.16, 0.126), 0.1, 'EyeWhite')
    for q in range(4): p.torno([(0.14, 0.05 + q * 0.028), (0.165, 0.064 + q * 0.028), (0.14, 0.078 + q * 0.028)], 'ClothBlack', 14, (0, 0.72, 0), 'z')


@cid('est_escova_lavagem', 0.94, 0.94, 2.75, 'escova grande de lavar carro, em pé', variantes=2, fora=True, solido=[(-0.34, 0, -0.34, 0.34, 2.7, 0.34)])
def escovaLavagem(p, rng, i):
    a, c = (('ClothBlue', 'PlasterSky'), ('ClothRed', 'EyeWhite'))[i]
    p.torno([(0.24, 0), (0.24, 0.12), (0.08, 0.14), (0.08, 2.6), (0.18, 2.62), (0.18, 2.75)], 'SteelGrayDark', 12)
    n = 11
    for q in range(n):
        y = 0.24 + q * 0.21
        r = 0.44 + 0.03 * math.sin(q * 2.1)
        linhas = [[(math.cos(math.tau * (s + (q % 2) * 0.5) / 18) * (rr * (1.0 if s % 2 else 0.88)), yy, math.sin(math.tau * (s + (q % 2) * 0.5) / 18) * (rr * (1.0 if s % 2 else 0.88))) for s in range(18)] for rr, yy in ((0.1, y + 0.17), (r, y + 0.1), (r * 0.98, y + 0.0), (0.1, y - 0.03))]
        p.aneis(linhas[::-1], a if q % 3 else c)


@cid('est_estufa', 1.16, 0.48, 0.66, 'estufa de salgado acesa, de balcão', onde='tampo', luz=(0, 0.45, 0.3))
def estufa(p, rng, i):
    p.bloco(-0.58, 0, -0.24, 0.58, 0.1, 0.24, 'SteelGrayLight', 0.01)
    p.bloco(-0.58, 0.58, -0.24, 0.58, 0.66, 0.16, 'SteelGrayLight', 0.01)
    for x in (-0.56, 0.56): p.bloco(x - 0.015, 0.1, -0.23, x + 0.015, 0.58, 0.2, 'SteelGrayLight')
    p.bloco(-0.55, 0.1, -0.24, 0.55, 0.58, -0.225, 'SteelGrayLight')
    p.bloco(-0.54, 0.34, -0.22, 0.54, 0.352, 0.14, 'SteelGrayDark')
    p.bloco(-0.5, 0.555, -0.05, 0.5, 0.578, 0.0, 'HotSpark', em='g')
    for y, c in ((0.1, 'ClothOrange'), (0.352, 'BarkLight')):
        for q in range(9):
            for r in range(2):
                x, z = -0.44 + q * 0.11, -0.12 + r * 0.14
                if (q + r) % 5 == 4: continue
                p.torno([(0.042, y), (0.045, y + 0.03), (0.02, y + 0.07), (0.004, y + 0.095)] if c == 'BarkLight' else [(0.05, y), (0.052, y + 0.02), (0.03, y + 0.045)], c, 7, (x, 0, z))
    p.bloco(-0.545, 0.1, 0.19, 0.545, 0.58, 0.198, 'Glass', em='v')


@cid('est_projetor', 0.71, 1.67, 1.94, 'projetor de cinema de 35 mm; lente em +z', luz=(0, 1.35, -0.4), frente=0.0)
def projetor(p, rng, i):
    cor = 'TrinitMid'
    p.bloco(-0.32, 0, -0.42, 0.32, 0.08, 0.42, 'SteelGrayDark', 0.01)
    p.prisma([(-0.3, 0.08), (0.3, 0.08), (0.16, 0.85), (-0.16, 0.85)], 'z', -0.24, 0.2, cor)
    p.bloco(-0.26, 0.85, -0.86, 0.26, 1.42, -0.05, cor, 0.05)
    p.bloco(-0.2, 0.92, -0.05, 0.2, 1.36, 0.42, 'SteelGrayDark', 0.03)
    p.torno([(0.09, 0.42), (0.09, 0.52), (0.115, 0.54), (0.115, 0.78), (0.09, 0.8)], 'Brass', 16, (0, 1.16, 0), 'z')
    p.torno([(0.085, 0.79), (0.03, 0.806)], 'Flash', 14, (0, 1.16, 0), 'z', em='g')
    p.torno([(0.12, 1.42), (0.12, 1.5), (0.15, 1.52), (0.12, 1.62)], 'SteelGrayDark', 12, (0, 0, -0.6))
    for x, y, z, r in ((0.3, 1.6, 0.18, 0.34), (0.3, 0.72, 0.18, 0.3)):
        p.torno([(r, x), (r, x + 0.02)], 'SteelGrayLight', 20, (0, y, z), 'x')
        p.torno([(r * 0.8, x + 0.02), (r * 0.8, x + 0.06)], 'ClothBlack', 20, (0, y, z), 'x')
        p.torno([(r, x + 0.06), (r, x + 0.08)], 'SteelGrayLight', 20, (0, y, z), 'x')
        p.barra((0.2, y, z), (x, y, z), 0.05, 0.05, 'SteelGrayDark')
        for q in range(4):
            a = math.radians(q * 90 + 20)
            p.torno([(r * 0.24, x + 0.079), (r * 0.24, x + 0.0815)], 'ClothBlack', 10, (0, y + math.cos(a) * r * 0.55, z + math.sin(a) * r * 0.55), 'x', em='d')
    p.cano([(0.34, 1.3, 0.3), (0.3, 1.2, 0.36), (0.34, 1.0, 0.3)], 0.012, 'ClothBlack', 4, achata=2.0)
    for q in range(4): p.bloco(-0.264, 1.0 + q * 0.09, -0.7, -0.258, 1.04 + q * 0.09, -0.3, 'ClothBlack')
    p.torno([(0.07, -0.28), (0.07, -0.262)], 'HotSpark', 10, (0, 1.22, -0.16), 'x', em='g')


@cid('est_rolos_filme', 1.49, 0.40, 2.00, 'estante de latas de filme e cartazes enrolados', frente=0.6)
def rolosFilme(p, rng, i):
    armacao(p, -0.73, 0.73, 0, 2.0, -0.2, 0.2, 0.05, 'WoodDark')
    p.bloco(-0.7, 0.04, -0.19, 0.7, 1.96, -0.17, 'WoodLight')
    for l in range(5):
        y = 0.06 + l * 0.39
        if l: p.bloco(-0.7, y - 0.03, -0.18, 0.7, y, 0.19, 'WoodDark')
        x = -0.66
        while x < 0.58:
            if l == 4:
                p.torno([(0.035, y), (0.035, y + 0.3)], ('PlasterCream', 'EyeWhite', 'PlasterPeach')[int(x * 10) % 3], 8, (x, 0, rng.uniform(-0.06, 0.1)))
                x += 0.1
            elif (l + int(x * 7)) % 3:
                p.torno([(0.165, x), (0.165, x + 0.045)], rng.choice(('SteelGrayLight', 'MetalLight', 'BrassDark')), 14, (0, y + 0.166, 0), 'x')
                p.torno([(0.06, x + 0.044), (0.06, x + 0.05)], 'ClothRed', 10, (0, y + 0.166, 0), 'x')
                x += 0.054
            else:
                for q in range(4):
                    p.torno([(0.16, y + q * 0.05), (0.16, y + q * 0.05 + 0.044)], ('SteelGrayLight', 'BrassDark')[q % 2], 14, (x + 0.16, 0, 0))
                x += 0.36


@cid('est_pipoqueira', 0.92, 0.66, 1.92, 'carrinho de pipoca aceso', luz=(0, 1.45, 0.1), frente=0.5, solido=[(-0.45, 0, -0.32, 0.45, 1.9, 0.32)])
def pipoqueira(p, rng, i):
    for s in (-1, 1): p.torno([(0.22, s * 0.4 - 0.02), (0.22, s * 0.4 + 0.02)], 'SteelGrayDark', 14, (0, 0.22, -0.1), 'x')
    p.bloco(-0.38, 0.22, -0.3, 0.38, 0.86, 0.3, 'ClothRed', 0.02)
    p.texto('PIPOCA', (0, 0.58, 0.306), 0.17, 'PlasterOchre', largura=0.66)
    p.bloco(-0.42, 0.86, -0.33, 0.42, 0.9, 0.33, 'Brass')
    for x in (-0.39, 0.39):
        for z in (-0.3, 0.3): p.bloco(x - 0.018, 0.9, z - 0.018, x + 0.018, 1.62, z + 0.018, 'Brass')
    p.prisma([(-0.46, 1.62), (0.46, 1.62), (0.4, 1.78), (0.16, 1.92), (-0.16, 1.92), (-0.4, 1.78)], 'z', -0.33, 0.33, 'ClothRed')
    for x in (-0.38, 0.38): p.bloco(x - 0.004, 0.9, -0.28, x + 0.004, 1.62, 0.28, 'Glass', em='v')
    p.bloco(-0.37, 0.9, -0.304, 0.37, 1.62, -0.296, 'Glass', em='v')
    for q in range(46):
        x, z = rng.uniform(-0.32, 0.32), rng.uniform(-0.24, 0.24)
        p.bola((x, 0.94 + 0.2 * (1 - (abs(x) / 0.4) ** 2) * rng.random(), z), 0.045, rng.choice(('PlasterCream', 'EyeWhite', 'PlasterOchre')))
    p.torno([(0.1, 1.3), (0.13, 1.34), (0.13, 1.46)], 'SteelGrayLight', 12)
    p.cano([(0, 1.46, 0), (0, 1.62, 0)], 0.012, 'SteelGrayDark', 6)
    p.bloco(-0.3, 1.59, -0.06, 0.3, 1.615, 0.06, 'HotSpark', em='g')


@cid('est_falante', 0.54, 0.40, 1.55, 'poste de alto-falante de cinema, um de cada lado', fora=True, solido=[(-0.09, 0, -0.09, 0.09, 1.4, 0.09)])
def falante(p, rng, i):
    p.torno([(0.2, 0), (0.2, 0.1), (0.07, 0.14)], 'Concrete', 10)
    p.cano([(0, 0.1, 0), (0, 1.5, 0)], 0.04, 'SteelGrayDark', 8)
    p.torno([(0.05, 1.49), (0.07, 1.51), (0.01, 1.55)], 'ClothRed', 8)
    for s in (-1, 1):
        p.bloco(s * 0.17 - 0.1, 1.0, -0.06, s * 0.17 + 0.1, 1.34, 0.06, 'TrinitMid', 0.03)
        for q in range(4): p.bloco(s * 0.17 - 0.07, 1.06 + q * 0.055, 0.058, s * 0.17 + 0.07, 1.085 + q * 0.055, 0.066, 'ClothBlack', em='d')
        p.cano([(s * 0.17, 1.33, 0), (s * 0.16, 1.44, 0), (0, 1.42, 0)], 0.012, 'SteelGrayLight', 5)
        p.cano([(s * 0.17, 1.02, 0), (s * 0.26, 0.55, 0.05), (0.02 * s, 0.5, 0.02)], 0.011, 'ClothBlack', 5, 0.15)


@cid('est_cartaz_filme', 0.92, 0.05, 1.32, 'cartaz de filme inventado, em moldura', onde='parede', solido=None, variantes=5)
def cartazFilme(p, rng, i):
    fundo, titulo, sub = (('ClothNavy', 'O MONSTRO DO MANGUE', 'ELE VEM COM A MARÉ'), ('PlasterOchre', 'AMOR NA ILHA', 'UM VERÃO PARA DOIS'), ('ClothRed', 'KUNG FU NO CAIS', 'SÓ SOBROU UM'), ('LabTeal', 'DISCO VOADOR', 'ELES GOSTAM DE COCO'), ('LichPurple', 'A NOIVA DO FAROL', 'NÃO APAGUE A LUZ'))[i]
    p.bloco(-0.46, 0, 0, 0.46, 1.32, 0.03, 'WoodDark', 0.008)
    p.bloco(-0.41, 0.05, 0.029, 0.41, 1.27, 0.036, fundo)
    def forma(pts, cor, z=0.04): p.prisma(pts, 'z', 0.034, z, cor)
    circulo = lambda x, y, r, n=14: [(x + math.cos(math.tau * q / n) * r, y + math.sin(math.tau * q / n) * r) for q in range(n)]
    if i == 0:
        forma(circulo(0.12, 1.0, 0.13), 'PlasterCream')
        forma([(-0.3, 0.42), (-0.26, 0.72), (-0.12, 0.86), (0.05, 0.8), (0.12, 0.62), (0.22, 0.42)], 'PaintGreen', 0.043)
        for x in (-0.16, -0.03): forma(circulo(x, 0.74, 0.035, 8), 'HotSpark', 0.047)
        forma([(-0.18, 0.6), (0.02, 0.62), (-0.02, 0.54), (-0.13, 0.53)], 'EyeWhite', 0.047)
    if i == 1:
        forma(circulo(0, 0.82, 0.24, 18), 'ClothOrange')
        for q in range(3): forma([(-0.41, 0.6 - q * 0.07), (0.41, 0.6 - q * 0.07), (0.41, 0.56 - q * 0.07), (-0.41, 0.56 - q * 0.07)], 'LabTeal', 0.042)
        for x in (-0.07, 0.07): forma([(x - 0.05, 0.42), (x + 0.05, 0.42), (x + 0.04, 0.68), (x - 0.04, 0.68)], 'ClothNavy', 0.045), forma(circulo(x * 0.7, 0.73, 0.045, 10), 'ClothNavy', 0.045)
    if i == 2:
        forma([(-0.36, 0.44), (-0.1, 0.62), (0.3, 0.98), (0.34, 0.9), (0.02, 0.5)], 'HotSpark', 0.041)
        forma([(-0.12, 0.42), (-0.02, 0.42), (0.02, 0.66), (0.24, 0.78), (0.22, 0.86), (-0.02, 0.8), (-0.14, 0.7)], 'ClothBlack', 0.045)
        forma(circulo(-0.06, 0.9, 0.065, 10), 'ClothBlack', 0.045)
    if i == 3:
        forma([(-0.3, 0.86), (-0.12, 0.93), (0.12, 0.93), (0.3, 0.86), (0.12, 0.79), (-0.12, 0.79)], 'SteelGrayLight', 0.043)
        forma(circulo(0, 0.94, 0.09, 12), 'HotSpark', 0.042)
        forma([(-0.08, 0.79), (0.08, 0.79), (0.24, 0.42), (-0.24, 0.42)], 'PlasterOchre', 0.04)
        forma(circulo(0, 0.52, 0.06, 10), 'WoodDark', 0.044)
    if i == 4:
        forma([(-0.08, 0.42), (0.08, 0.42), (0.05, 0.92), (-0.05, 0.92)], 'EyeWhite', 0.043)
        for q in range(2): forma([(-0.07 + q * 0.012, 0.5 + q * 0.2), (0.07 - q * 0.012, 0.5 + q * 0.2), (0.064 - q * 0.012, 0.58 + q * 0.2), (-0.064 + q * 0.012, 0.58 + q * 0.2)], 'ClothRed', 0.046)
        forma([(0.02, 0.95), (0.4, 1.08), (0.4, 0.86)], 'HotSpark', 0.041)
    p.texto(titulo, (0, 0.28, 0.042), 0.12, 'PlasterCream', largura=0.74)
    p.texto(sub, (0, 0.15, 0.042), 0.06, 'PlasterCream', largura=0.6)


@cid('est_gangorra', 0.51, 2.92, 1.03, 'gangorra de praça', fora=True, solido=[(-0.2, 0, -1.4, 0.2, 0.55, 1.4)])
def gangorra(p, rng, i):
    for s in (-1, 1): p.barra((s * 0.22, 0, -0.12), (s * 0.1, 0.5, 0), 0.05, 0.05, 'ClothBlue'), p.barra((s * 0.22, 0, 0.12), (s * 0.1, 0.5, 0), 0.05, 0.05, 'ClothBlue')
    with p.frame(0, 0.5, 0, 0, 12):
        p.bloco(-0.11, 0, -1.48, 0.11, 0.05, 1.48, 'ClothRed', 0.01)
        for s in (-1, 1):
            p.bloco(-0.15, 0.05, s * 1.3 - 0.15, 0.15, 0.09, s * 1.3 + 0.15, 'MechaYellow', 0.01)
            p.cano([(-0.14, 0.05, s * 1.05), (-0.14, 0.3, s * 1.05), (0.14, 0.3, s * 1.05), (0.14, 0.05, s * 1.05)], 0.018, 'MechaYellow', 6, 0.06)


@cid('est_escorregador', 0.78, 3.53, 2.31, 'escorregador de foguete; sobe por -z, desce para +z', fora=True, solido=[(-0.4, 0, -1.75, 0.4, 0.5, -1.35), (-0.4, 0, -1.35, 0.4, 1.0, -1.0), (-0.4, 0, -1.0, 0.4, 1.5, -0.3), (-0.4, 0.0, -0.3, 0.4, 0.95, 0.6), (-0.4, 0, 0.6, 0.4, 0.4, 1.7)])
def escorregador(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.34, 0.035, -1.7), (s * 0.34, 1.5, -0.95), 0.05, 0.07, 'ClothBlue')
        for z in (-0.95, -0.3): p.cano([(s * 0.36, 0, z), (s * 0.36, 2.3, z)], 0.028, 'ClothBlue', 6)
        p.cano([(s * 0.36, 2.28, -0.95), (s * 0.36, 2.28, -0.3)], 0.024, 'ClothBlue', 6)
        p.barra((s * 0.33, 1.6, -0.3), (s * 0.33, 0.22, 1.6), 0.04, 0.16, 'MechaYellow')
    for q in range(6): p.barra((-0.32, 0.22 + q * 0.23, -1.59 + q * 0.115), (0.32, 0.22 + q * 0.23, -1.59 + q * 0.115), 0.12, 0.04, 'SteelGrayLight')
    p.bloco(-0.38, 1.46, -0.98, 0.38, 1.52, -0.28, 'ClothRed', 0.01)
    p.folha([[(0.32, 1.52, -0.3), (-0.32, 1.52, -0.3)], [(0.32, 0.2, 1.52), (-0.32, 0.2, 1.52)], [(0.32, 0.16, 1.76), (-0.32, 0.16, 1.76)]], 'SteelGrayLight', 0.03, liso=False)
    for s in (-1, 1): p.cano([(s * 0.3, 0, 1.62), (s * 0.3, 0.18, 1.62)], 0.025, 'ClothBlue', 6)


@cid('est_balanco', 2.59, 1.47, 2.24, 'balanço de dois lugares', fora=True, solido=[(-1.3, 0, -0.75, -1.15, 2.2, 0.75), (1.15, 0, -0.75, 1.3, 2.2, 0.75)])
def balanco(p, rng, i):
    for s in (-1, 1):
        for z in (-1, 1): p.cano([(s * 1.26, 0, z * 0.7), (s * 1.16, 2.18, 0)], 0.035, 'ClothRed', 7)
        p.barra((s * 1.22, 0.9, -0.4), (s * 1.22, 0.9, 0.4), 0.04, 0.04, 'ClothRed')
    p.cano([(-1.2, 2.2, 0), (1.2, 2.2, 0)], 0.04, 'ClothRed', 8)
    for x, t in ((-0.55, 0.14), (0.55, -0.05)):
        for s in (-1, 1): p.cano([(x + s * 0.19, 2.18, 0), (x + s * 0.19, 0.5, t)], 0.009, 'SteelGrayLight', 4)
        p.bloco(x - 0.24, 0.46, t - 0.11, x + 0.24, 0.5, t + 0.11, 'MechaYellow', 0.01)


@cid('est_gira_gira', 2.25, 2.28, 1.05, 'gira-gira colorido', fora=True, solido=[(-1.0, 0, -1.0, 1.0, 0.26, 1.0), (-0.08, 0.26, -0.08, 0.08, 1.0, 0.08)])
def giraGira(p, rng, i):
    p.torno([(0.3, 0), (0.3, 0.12), (1.12, 0.16), (1.14, 0.2), (1.12, 0.25)], 'SteelGrayDark', 20)
    for q in range(6):
        a0, a1 = math.radians(q * 60 + 2), math.radians(q * 60 + 58)
        pts = [(math.cos(a) * r, math.sin(a) * r) for r, a in ((0.14, a0), (1.05, a0), (1.08, (a0 + a1) / 2), (1.05, a1), (0.14, a1))]
        p.prisma(pts, 'y', 0.245, 0.27, ('ClothRed', 'MechaYellow', 'ClothBlue')[q % 3])
        a = math.radians(q * 60)
        p.cano([(math.cos(a) * 1.02, 0.25, math.sin(a) * 1.02), (math.cos(a) * 1.02, 0.95, math.sin(a) * 1.02), (0, 1.0, 0)], 0.022, 'EyeWhite', 6, 0.15)
    p.torno([(0.06, 0.25), (0.06, 1.0), (0.09, 1.02), (0.02, 1.05)], 'ClothRed', 10)


penas = ('ClothRed', 'MechaYellow', 'ClothBlue', 'PaintGreen')


def arara(p, corpo='ClothRed', asa='ClothBlue', meio='MechaYellow'):
    p.aneis([[(math.cos(math.tau * q / 10) * r, y, z + math.sin(math.tau * q / 10) * r * 1.1) for q in range(10)] for r, y, z in ((0.035, 0.0, -0.02), (0.07, 0.05, 0.0), (0.09, 0.14, 0.01), (0.08, 0.23, 0.0), (0.055, 0.29, 0.01), (0.068, 0.35, 0.03), (0.05, 0.41, 0.03), (0.01, 0.43, 0.02))], corpo, liso=True)
    p.bola((0, 0.345, 0.075), (0.045, 0.04, 0.03), 'EyeWhite', 1)
    p.aneis([[(math.cos(math.tau * q / 7) * r, y + math.sin(math.tau * q / 7) * r, z) for q in range(7)] for r, y, z in ((0.036, 0.355, 0.085), (0.03, 0.35, 0.115), (0.016, 0.33, 0.135), (0.004, 0.3, 0.14))], 'EyeWhite' if corpo == 'ClothBlue' else 'PlasterCream', liso=True)
    for s in (-1, 1):
        p.bola((s * 0.052, 0.37, 0.062), 0.011, 'EyeBlack', 1)
        for a, b, c, w in ((0.27, 0.1, corpo, 0.07), (0.2, 0.0, meio, 0.075), (0.13, -0.12, asa, 0.07)):
            p.folha([[(s * 0.082, a, -0.045), (s * 0.1, a, 0.04)], [(s * 0.098, (a + b) / 2, -0.06), (s * 0.108, (a + b) / 2, 0.03)], [(s * 0.075, b, -0.075), (s * 0.075, b, -0.045)]], c, 0.012)
        p.cano([(s * 0.03, 0.03, 0.0), (s * 0.035, -0.01, 0.02), (s * 0.035, -0.012, 0.05)], 0.01, 'SteelGrayDark', 5)
    for q, c in enumerate((corpo, asa, meio)):
        x = (q - 1) * 0.026
        p.folha([[(x - 0.02, 0.05, -0.03), (x + 0.02, 0.05, -0.03)], [(x - 0.018, -0.16, -0.08), (x + 0.018, -0.16, -0.08)], [(x - 0.004, -0.36 + abs(q - 1) * 0.08, -0.12), (x + 0.004, -0.36 + abs(q - 1) * 0.08, -0.12)]], c, 0.008)


@cid('est_papagaio', 0.80, 0.47, 1.87, 'papagaio no poleiro, olhando para +z', solido=[(-0.12, 0, -0.12, 0.12, 1.8, 0.12)])
def papagaio(p, rng, i):
    p.torno([(0.24, 0), (0.24, 0.04), (0.06, 0.08), (0.03, 0.14)], 'WoodDark', 12)
    p.cano([(0, 0.1, 0), (0, 1.4, 0)], 0.025, 'WoodLight', 8)
    p.cano([(-0.36, 1.4, 0), (0.36, 1.4, 0)], 0.022, 'WoodLight', 8)
    p.torno([(0.05, 1.42), (0.07, 1.5), (0.065, 1.5), (0.045, 1.44)], 'SteelGrayLight', 10, (0.33, 0, 0))
    p.torno([(0.05, 1.42), (0.07, 1.5), (0.065, 1.5), (0.045, 1.44)], 'SteelGrayLight', 10, (-0.33, 0, 0))
    with p.frame(0.02, 1.435, 0, 14): arara(p, 'PaintGreen', 'ClothBlue', 'MechaYellow')


@cid('est_rede', 3.03, 1.05, 1.43, 'rede de descanso entre dois ganchos; estica em x', variantes=3, solido=[(-1.0, 0.0, -0.4, 1.0, 0.75, 0.4)])
def rede(p, rng, i):
    a, c = (('ClothRed', 'PlasterCream'), ('LabTeal', 'EyeWhite'), ('ClothOrange', 'PlasterOchre'))[i]
    n = 12
    f = lambda t: 1.4 - 0.94 * math.sin(math.pi * t) ** 0.8
    linhas = []
    for q in range(n + 1):
        t = 0.14 + 0.72 * q / n
        x, y, w = -1.5 + 3.0 * t, f(t), 0.5 * math.sin(math.pi * t) ** 0.6
        linhas.append([(x, y + (1 - math.cos(u * 1.25)) * 0.42 * math.sin(math.pi * t), w * u) for u in (1, 0.6, 0.2, -0.2, -0.6, -1)])
    for q in range(n): p.folha(linhas[q:q + 2], a if q % 3 else c, 0.014)
    for s, l in ((-1, linhas[0]), (1, linhas[-1])):
        for v in l: p.cano([v, (s * 1.5, 1.4, 0)], 0.008, 'PlasterCream', 4)
        p.torno([(0.03, s * 1.5 - 0.012), (0.03, s * 1.5 + 0.012)], 'SteelGrayDark', 8, (0, 1.4, 0), 'x')
    for s in (0, 5):
        for q in range(n):
            u, v = Vector(linhas[q][s]), Vector(linhas[q + 1][s])
            for t in (0.25, 0.75):
                m = u.lerp(v, t)
                p.barra(tuple(m), (m.x, m.y - 0.13, m.z + (0.02 if s == 0 else -0.02)), 0.012, 0.012, c, em='d')
    p.almofada((-0.72, 0.78, 0), 0.36, 0.12, 0.5, c, (0, 0, -28))


@cid('est_forno_barro', 1.70, 1.74, 2.60, 'forno de barro aceso com chaminé; boca em +z', luz=(0, 1.15, 0.9), frente=0.8, fora=True, solido=[(-0.85, 0, -0.85, 0.85, 1.75, 0.8)])
def fornoBarro(p, rng, i):
    p.bloco(-0.82, 0, -0.84, 0.82, 0.8, 0.76, 'CastleStone')
    for q in range(4):
        for r in range(5):
            x0 = -0.8 + r * 0.33 + (0.12 if q % 2 else 0)
            p.bloco(x0, 0.03 + q * 0.19, 0.75, min(0.81, x0 + 0.3), 0.19 + q * 0.19, 0.785, ('CastleStoneLight', 'CastleStoneDark', 'StoneBlock')[(q + r) % 3], em='d')
    p.bloco(-0.28, 0.05, 0.72, 0.28, 0.6, 0.792, 'ClothBlack')
    for q in range(5): p.torno([(0.055, 0.7), (0.055, 0.84)], 'WoodLight', 7, (-0.2 + (q % 3) * 0.17, 0.12 + (q // 3) * 0.12, 0), 'z', em='d')
    p.bloco(-0.85, 0.8, -0.87, 0.85, 0.88, 0.86, 'Brick')
    p.aneis([[(math.cos(math.tau * q / 16) * r, y, -0.08 + math.sin(math.tau * q / 16) * r) for q in range(16)] for r, y in ((0.74, 0.88), (0.76, 1.1), (0.68, 1.4), (0.5, 1.62), (0.25, 1.74), (0.02, 1.77))], 'Clay', liso=True)
    arco = [(math.cos(math.pi * q / 8) * 0.33, 0.9 + math.sin(math.pi * q / 8) * 0.4) for q in range(9)]
    p.prisma(arco, 'z', 0.4, 0.74, 'Brick')
    p.prisma([(x * 0.78, 0.89 + (y - 0.9) * 0.8) for x, y in arco], 'z', 0.7, 0.75, 'ClothBlack')
    p.prisma([(x * 0.6, 0.905 + (y - 0.9) * 0.42) for x, y in arco], 'z', 0.72, 0.757, chamasLenha, em='g')
    p.torno([(0.17, 1.6), (0.15, 2.45), (0.2, 2.48), (0.2, 2.56), (0.12, 2.6)], 'Brick', 10, (0, 0, -0.42))


@cid('est_galo_sucata', 1.08, 2.63, 2.55, 'escultura de galo feita de sucata', fora=True, solido=[(-0.5, 0, -0.7, 0.5, 2.0, 0.7)])
def galoSucata(p, rng, i):
    p.torno([(0.55, 0), (0.55, 0.12), (0.48, 0.16)], 'Concrete', 14)
    for s in (-1, 1):
        p.cano([(s * 0.16, 0.95, 0), (s * 0.2, 0.55, 0.1), (s * 0.2, 0.16, 0)], 0.035, 'SteelGrayDark', 7)
        for g in (-30, 0, 30): p.barra((s * 0.2, 0.18, 0), (s * 0.2 + math.sin(math.radians(g)) * 0.26, 0.18, math.cos(math.radians(g)) * 0.26), 0.04, 0.03, 'SteelGrayDark')
    aneisG = ((-0.62, 1.42, 0.16), (-0.35, 1.2, 0.36), (0.0, 1.15, 0.42), (0.32, 1.3, 0.34), (0.5, 1.6, 0.2), (0.56, 1.95, 0.13), (0.62, 2.2, 0.12), (0.72, 2.28, 0.04))
    linhas = [[(math.cos(math.tau * q / 9) * r, y + math.sin(math.tau * q / 9) * r, z) for q in range(9)] for z, y, r in aneisG]
    p.aneis(linhas, lambda a, q: ('Rust', 'ClothOrange', 'TimberRed', 'BrassDark', 'Rust', 'MechaYellow')[(a * 2 + q) % 6])
    p.prisma([(0.7, 2.28), (0.98, 2.18), (0.72, 2.14)], 'x', -0.05, 0.05, 'MechaYellow')
    for q in range(4): p.torno([(0.1, -0.02), (0.1, 0.02)], 'ClothRed', 10, (0, 2.4 + 0.05 * math.sin(q * 1.2), 0.42 + q * 0.09), 'x')
    p.torno([(0.07, -0.03), (0.07, 0.03)], 'ClothRed', 8, (0, 2.06, 0.74), 'x')
    for s in (-1, 1):
        p.torno([(0.045, s * 0.1), (0.045, s * 0.13)], 'EyeWhite', 8, (0, 2.24, 0.62), 'x')
        for q in range(4):
            with p.frame(s * (0.39 - q * 0.03), 1.34 - q * 0.02, 0.16 - q * 0.14, 0, 0, s * 12): p.torno([(0.2 - q * 0.02, -0.012), (0.2 - q * 0.02, 0.012)], ('SteelGrayLight', 'ClothBlue', 'BrassDark', 'Rust')[q], 10, eixo='x')
    for q, c in enumerate(('ClothBlue', 'PaintGreen', 'Rust', 'MechaYellow', 'ClothRed', 'LabTeal')):
        a = math.radians(100 + q * 16)
        x = (q - 2.5) * 0.1
        p.cano([(x * 0.6, 1.42, -0.55), (x, 1.42 + math.sin(a) * 0.85, -0.55 + math.cos(a) * 0.5 - 0.1), (x * 1.6, 1.36 + math.sin(a) * 0.72 - 0.2, -0.9 - q * 0.02 + math.cos(a) * 0.3)], [0.05, 0.045, 0.015], c, 6, 0.3)


@cid('est_robo_sucata', 1.32, 0.86, 2.75, 'escultura de robô feita de latas e peças', fora=True, solido=[(-0.45, 0, -0.35, 0.45, 2.6, 0.35)])
def roboSucata(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.22 - 0.15, 0, -0.18, s * 0.22 + 0.15, 0.16, 0.3, 'SteelGrayDark', 0.03)
        for q in range(4): p.torno([(0.09, 0.16 + q * 0.18), (0.115, 0.25 + q * 0.18), (0.09, 0.34 + q * 0.18)], ('SteelGrayLight', 'Rust')[q % 2], 9, (s * 0.22, 0, 0))
        p.torno([(0.13, s * 0.4), (0.13, s * 0.52)], 'MechaYellow', 10, (0, 1.72, 0), 'x')
        braco = [(s * 0.52, 1.72, 0), (s * 0.58, 1.34, 0.08), (s * 0.5, 1.02, 0.34)] if s > 0 else [(s * 0.52, 1.72, 0), (s * 0.62, 2.02, 0.06), (s * 0.54, 2.42, 0.1)]
        p.cano(braco, 0.055, 'SteelGrayLight', 7, 0.1)
        p.bola(braco[-1], 0.09, 'ClothRed', 1)
    p.bloco(-0.4, 0.86, -0.27, 0.4, 1.86, 0.27, 'ClothBlue', 0.05)
    for x, y, c in ((-0.2, 1.62, 'HotSpark'), (0, 1.62, 'ClothRed'), (0.2, 1.62, 'PaintGreen')): p.torno([(0.06, 0.26), (0.05, 0.31)], c, 10, (x, y, 0), 'z', em='g' if c == 'HotSpark' else 'k')
    p.bloco(-0.26, 1.0, 0.265, 0.26, 1.42, 0.29, 'SteelGrayDark')
    for q in range(5): p.bloco(-0.22, 1.05 + q * 0.07, 0.288, 0.22, 1.085 + q * 0.07, 0.3, 'SteelGrayLight', em='d')
    p.torno([(0.1, 1.84), (0.1, 1.96)], 'SteelGrayDark', 10)
    p.torno([(0.27, 1.95), (0.27, 2.38), (0.22, 2.44)], 'ClothOrange', 12)
    for s in (-1, 1): p.torno([(0.085, 0.24), (0.085, 0.29), (0.06, 0.3)], 'EyeWhite', 12, (s * 0.12, 2.22, 0), 'z'), p.bola((s * 0.12, 2.22, 0.3), 0.03, 'EyeBlack', 1)
    p.bloco(-0.14, 2.03, 0.235, 0.14, 2.08, 0.28, 'ClothBlack')
    p.torno([(0.3, 2.42), (0.1, 2.56), (0.03, 2.62), (0.02, 2.75)], 'SteelGrayLight', 12)


@cid('est_bancada_sucata', 2.19, 0.76, 1.85, 'prateleira de peças: calotas, rádios, motores', frente=0.6, variantes=2, fora=True)
def bancadaSucata(p, rng, i):
    for x in (-1.06, 1.06):
        for z in (-0.34, 0.34): p.bloco(x - 0.035, 0, z - 0.035, x + 0.035, 1.85, z + 0.035, 'WoodDark')
    for l in range(4):
        y = 0.12 + l * 0.52
        p.bloco(-1.08, y - 0.05, -0.38, 1.08, y, 0.38, 'PlankDark')
        x = -0.92
        while x < 0.92 and l < 3:
            t = rng.randrange(5)
            if t == 0: p.torno([(0.17, 0.0), (0.16, 0.03), (0.06, 0.05)], 'SteelGrayLight', 14, (x, y + 0.17, rng.uniform(0, 0.2)), 'z')
            if t == 1:
                p.bloco(x - 0.17, y, -0.1, x + 0.17, y + 0.22, 0.14, rng.choice(('WoodLight', 'ClothRed', 'PlasterMint')), 0.02)
                p.torno([(0.07, 0.14), (0.07, 0.15)], 'ClothBlack', 10, (x - 0.07, y + 0.11, 0), 'z')
                p.bloco(x + 0.03, y + 0.05, 0.138, x + 0.14, y + 0.17, 0.148, 'PlasterCream')
            if t == 2:
                p.bloco(x - 0.16, y, -0.18, x + 0.16, y + 0.2, 0.16, 'Rust', 0.03)
                for q in range(3): p.torno([(0.045, y + 0.2), (0.045, y + 0.3)], 'SteelGrayDark', 8, (x - 0.1 + q * 0.1, 0, 0))
            if t == 3:
                for q in range(3): p.torno([(0.08, y + q * 0.09), (0.08, y + q * 0.09 + 0.08)], ('MechaYellow', 'ClothBlue', 'Rust')[q], 9, (x, 0, 0.05))
            if t == 4:
                with p.frame(x, y, 0.05, rng.uniform(-30, 30)): p.bloco(-0.15, 0, -0.15, 0.15, 0.18, 0.15, 'PlankLight'), p.bloco(-0.12, 0.17, -0.12, 0.12, 0.24, 0.12, 'SteelGrayDark', 0.03)
            x += 0.4


@cid('est_cata_vento', 0.58, 0.88, 4.34, 'mastro de cata-vento de sucata; as pás são postas à parte', fora=True, solido=[(-0.1, 0, -0.1, 0.1, 4.2, 0.1)])
def cataVento(p, rng, i):
    p.torno([(0.3, 0), (0.3, 0.1), (0.1, 0.14)], 'Concrete', 10)
    p.cano([(0, 0.1, 0), (0, 4.1, 0)], [0.06, 0.04], 'Rust', 8)
    p.cano([(0, 4.1, -0.4), (0, 4.1, 0.4)], 0.03, 'SteelGrayDark', 7)
    p.prisma([(-0.44, 3.92), (-0.2, 4.1), (-0.44, 4.34)], 'x', -0.012, 0.012, 'ClothRed')
    for y in (0.4, 1.1): p.torno([(0.09, y), (0.09, y + 0.05)], 'MechaYellow', 8)


@cid('est_sirene', 1.15, 1.70, 1.48, 'buzina de nevoeiro: corneta dupla para +z', fora=True)
def sireneNevoa(p, rng, i):
    p.bloco(-0.5, 0, -0.75, 0.5, 0.12, 0.35, 'SteelGrayDark')
    p.torno([(0.34, -0.7), (0.36, -0.64), (0.36, 0.0), (0.34, 0.06)], 'ClothRed', 14, (0, 0.52, 0), 'z')
    for x in (-0.3, 0.3):
        p.cano([(x, 0.6, -0.4), (x, 1.2, -0.4), (x, 1.2, 0.0)], 0.06, 'SteelGrayLight', 8, 0.2)
        p.torno([(0.07, 0.0), (0.09, 0.4), (0.17, 0.75), (0.28, 0.95), (0.26, 0.95), (0.1, 0.55)], 'ClothRed', 16, (x, 1.2, 0), 'z', tampas=(True, True))
        p.torno([(0.1, 0.5), (0.1, 0.56)], 'ClothBlack', 12, (x, 1.2, 0), 'z')


@cid('est_lustre_roda', 1.25, 1.24, 0.92, 'lustre feito de roda de carroça com lampiões', onde='teto', solido=None, luz=(0, -0.85, 0))
def lustreRoda(p, rng, i):
    p.cano([(0, 0, 0), (0, -0.62, 0)], 0.02, 'SteelGrayDark', 6)
    p.torno([(0.6, -0.68), (0.62, -0.72), (0.62, -0.62), (0.55, -0.62), (0.55, -0.72)], 'WoodDark', 18, tampas=(False, False))
    p.torno([(0.55, -0.72), (0.6, -0.68)], 'WoodDark', 18, tampas=(False, False))
    p.torno([(0.1, -0.76), (0.1, -0.58)], 'WoodDark', 10)
    for q in range(6):
        a = math.radians(q * 60)
        c, s = math.cos(a), math.sin(a)
        p.barra((c * 0.08, -0.67, s * 0.08), (c * 0.56, -0.67, s * 0.56), 0.05, 0.04, 'WoodLight')
        p.cano([(c * 0.58, -0.64, s * 0.58), (0, -0.1, 0)], 0.006, 'SteelGrayDark', 4)
        if q % 2 == 0:
            p.torno([(0.05, -0.76), (0.05, -0.72)], 'Brass', 8, (c * 0.58, 0, s * 0.58))
            p.torno([(0.03, -0.92), (0.055, -0.86), (0.045, -0.76)], 'HotSpark', 8, (c * 0.58, 0, s * 0.58), em='g')


@fino('est_cama_motel', 1.76, 2.16, 1.12, 'cama de casal de motel com colcha listrada; cabeceira em -z', variantes=4)
def camaMotel(p, rng, i):
    from OFICINA_acervo_cidade_navio import camaDe
    a, c, est, vies = (('CrabShell', 'CharFur', 'CastleBanner', 'AgedGold'), ('LabTeal', 'EyeWhite', 'VerdigrisDark', 'Brass'), ('BruteLight', 'DuneLight', 'BruteDark', 'Brass'), ('AlienSkinDark', 'AlienPale', 'LichPurple', 'Brass'))[i]
    for sx in (-1, 1):
        for sz in (-0.85, 0.85): p.cano([(sx * 0.72, 0, sz + 0.02), (sx * 0.7, 0.14, sz)], [0.017, 0.028], 'WoodDark', 10)
    p.bloco(-0.8, 0.13, -0.98, 0.8, 0.29, 1.01, 'WoodDark', 0.014)
    for s in (-1, 1): p.bloco(s * 0.8 - 0.01, 0.17, -0.94, s * 0.8 + 0.006, 0.25, 0.97, 'RoofShingle', 0.006)
    borda = [(-0.87, 0.08), (0.87, 0.08), (0.87, 0.82)] + [(math.cos(math.pi * k / 14) * 0.87, 0.84 + math.sin(math.pi * k / 14) ** 0.6 * 0.27) for k in range(1, 14)] + [(-0.87, 0.82)]
    laminaFina(p, borda, 0.07, 'WoodDark', lambda u, v, t: (u, v, -1.075 + t), 0.014)
    dentro = lambda u: 0.79 + (max(0, 1 - (u / 0.8) ** 2) ** 0.3) * 0.25
    nx, ny = 24, 10
    def capitone(u, v):
        x = -0.8 + 1.6 * u
        y = 0.4 + (dentro(x) - 0.4) * v
        bot = min(((x - (bx + (0.1 if q % 2 else 0))) ** 2 + ((y - (0.55 + q * 0.13)) * 1.1) ** 2) for q in range(4) for bx in (-0.6, -0.4, -0.2, 0.0, 0.2, 0.4, 0.6))
        beira = min(1, min(u, 1 - u) * 9, min(v, 1 - v) * 5)
        return (-x, y, -1.008 + 0.062 * beira ** 0.5 - 0.034 * math.exp(-bot / 0.0018))
    malhaFina(p, capitone, nx, ny, est, 0.01)
    for q in range(4):
        for bx in (-0.6, -0.4, -0.2, 0.0, 0.2, 0.4, 0.6):
            x, y = bx + (0.1 if q % 2 else 0), 0.55 + q * 0.13
            if y < dentro(x) - 0.06 and abs(x) < 0.72: prego(p, x, y, -0.985, 0.012, vies, 'z', 0.008, 8)
    p.cano([(u * 0.945, 0.03 + v * 0.955 + 0.0, -1.004) for u, v in borda[2:]], 0.011, vies, 7)
    camaDe(p, 1.62, -0.95, 1.03, 0.29, 0.25, 'EyeWhite', a, lambda q: (a, a, c, a, est, a, a)[q % 7], -0.33, ((-0.4, 0.68), (0.4, 0.68)), 0.32)


@cid('est_geladeirinha', 0.64, 0.58, 0.93, 'caixa térmica de refrigerante de balcão', variantes=2, fora=True)
def geladeirinha(p, rng, i):
    c = ('ClothRed', 'ClothBlue')[i]
    for x in (-0.24, 0.24):
        for z in (-0.22, 0.22): p.bloco(x - 0.03, 0, z - 0.03, x + 0.03, 0.2, z + 0.03, 'SteelGrayDark')
    p.bloco(-0.3, 0.18, -0.28, 0.3, 0.8, 0.28, c, 0.03)
    p.bloco(-0.31, 0.8, -0.29, 0.31, 0.88, 0.29, 'SteelGrayLight', 0.02)
    p.cano([(-0.1, 0.88, 0), (-0.1, 0.915, 0), (0.1, 0.915, 0), (0.1, 0.88, 0)], 0.01, 'SteelGrayDark', 5)
    p.texto('GELADO', (0, 0.52, 0.286), 0.12, 'EyeWhite', largura=0.5)
    p.bloco(0.302, 0.55, -0.05, 0.325, 0.62, 0.05, 'SteelGrayLight', em='d')


@cid('est_maquete_farol', 0.60, 0.60, 1.55, 'maquete do farol num pedestal', solido='caixa')
def maqueteFarol(p, rng, i):
    p.bloco(-0.28, 0, -0.28, 0.28, 0.8, 0.28, 'WoodDark', 0.02)
    p.bloco(-0.3, 0.8, -0.3, 0.3, 0.86, 0.3, 'WoodLight', 0.01)
    p.torno([(0.25, 0.86), (0.2, 0.92), (0.1, 0.95)], 'RockMid', 9)
    for q in range(5): p.torno([(0.1 - q * 0.008, 0.94 + q * 0.09), (0.093 - q * 0.008, 1.03 + q * 0.09)], 'ClothRed' if q % 2 else 'EyeWhite', 12)
    p.torno([(0.09, 1.38), (0.09, 1.4)], 'SteelGrayDark', 12)
    p.torno([(0.045, 1.4), (0.045, 1.46)], 'HotSpark', 10, em='g')
    p.torno([(0.065, 1.46), (0.04, 1.5), (0.004, 1.55)], 'ClothRed', 12)


def placaPintada(texto, w, h, fundo='PlankLight', letra='ClothNavy', torta=0.0, sub=None, seta=0):
    nome = 'est_placa_' + re.sub('[^a-z0-9]+', '_', (texto + fundo + str(round(w * 100))).lower().translate(str.maketrans('áàâãéêíóôõúç', 'aaaaeeiooouc')))
    if nome in acervo: return nome

    @cid(nome, w + 0.1, 0.08, h + 0.1, 'placa pintada à mão', onde='parede', solido=None, centra='', fora=True)
    def faz(p, rng, i):
        n = max(1, round(h / 0.24))
        with p.frame(0, h / 2 + 0.05, 0, 0, 0, torta):
            for q in range(n):
                y0, y1 = -h / 2 + h * q / n + 0.006, -h / 2 + h * (q + 1) / n - 0.006
                d0, d1 = rng.uniform(0, 0.05), rng.uniform(0, 0.05)
                p.bloco(-w / 2 + d0, y0, 0.02, w / 2 - d1, y1, 0.05, fundo)
            for x in (-w * 0.36, w * 0.36): p.bloco(x - 0.03, -h / 2 + 0.02, 0, x + 0.03, h / 2 - 0.02, 0.021, 'WoodDark')
            p.texto(texto, (0, h * 0.16 if sub else 0, 0.055), h * (0.36 if sub else 0.5), letra, largura=w * 0.86)
            if sub: p.texto(sub, (0, -h * 0.27, 0.055), h * 0.17, letra, largura=w * 0.8)
    return nome


grupos = {
    'est_carros': ['est_carro', 'est_carro_prensado', 'est_caminhao', 'est_elevador_carro'],
    'est_posto': ['est_bomba_moderna', 'est_bomba_antiga', 'est_totem_preco', 'est_pilha_pneus', 'est_expositor_pneus', 'est_armario_oleo', 'est_desmonta_pneu', 'est_calibrador', 'est_escova_lavagem', 'est_estufa'],
    'est_cinema': ['est_projetor', 'est_rolos_filme', 'est_pipoqueira', 'est_falante', 'est_cartaz_filme', 'est_gangorra', 'est_escorregador', 'est_balanco', 'est_gira_gira'],
    'est_ze': ['est_papagaio', 'est_rede', 'est_forno_barro', 'est_galo_sucata', 'est_robo_sucata', 'est_bancada_sucata', 'est_cata_vento', 'est_sirene', 'est_lustre_roda', 'est_cama_motel', 'est_geladeirinha', 'est_maquete_farol']}

if __name__ == '__main__': trabalha(__file__, grupos)
