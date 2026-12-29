from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_carro import amassa, cabine, carroDeLinha, choque, farolRedondo, fusquinha, kombinha, paralama, placaCarro
import OFICINA_acervo_forma as fm

brilhos.update({'est_bomba_antiga': ('TorchGlow', 5.0, 1.0), 'est_bomba_moderna': ('Flash', 4.0, 0.7), 'est_estufa': ('TorchGlow', 3.5, 0.8), 'est_projetor': ('Flash', 5.0, 1.0), 'est_forno_barro': ('TorchGlow', 6.0, 1.4), 'est_pipoqueira': ('TorchGlow', 4.5, 1.0), 'est_totem_preco': ('Flash', 9.0, 1.6), 'est_lustre_roda': ('TorchGlow', 8.5, 2.0), 'est_sirene': ('LightBladeRed', 5.0, 0.7)})
chamasLenha = 'HotSpark'


def garra(p, x, y, z, s, cor, unha, dedos=(-32, 0, 32), tras=True, giro=0):
    for g in dedos + ((180,) if tras else ()):
        d, _ = fm.rumo(g + giro)
        c, k = Vector((x, y, z)), (0.55 if g == 180 else 1.0) * s
        p.cano([c + Vector((0, 0.05 * s, 0)), c + d * 0.4 * k + Vector((0, 0.06 * s, 0)), c + d * 0.72 * k + Vector((0, 0.075 * s, 0)), c + d * k + Vector((0, 0.03 * s, 0))], [0.075 * s, 0.062 * s, 0.07 * s, 0.05 * s], cor, 7)
        p.cano([c + d * 0.96 * k + Vector((0, 0.04 * s, 0)), c + d * 1.13 * k + Vector((0, 0.055 * s, 0)), c + d * 1.27 * k + Vector((0, 0.0, 0))], [0.045 * s, 0.034 * s, 0.004 * s], unha, 6)


def pneuDeitado(p, x, y, z, r=0.31, w=0.21, n=18, giro=0.0, tomba=0.0, lama=False):
    with p.frame(x, y, z, giro, tomba):
        perfil = [(r * 0.6, w * 0.12), (r * 0.66, 0.012), (r * 0.8, 0.0), (r * 0.93, 0.012), (r, w * 0.2), (r, w * 0.8), (r * 0.93, w - 0.012), (r * 0.8, w), (r * 0.66, w - 0.012), (r * 0.6, w * 0.88), (r * 0.72, w * 0.7), (r * 0.72, w * 0.3)]
        tor(p, perfil + perfil[:1], lambda k, q: 'ClothBlack' if k in (9, 10, 11) or (k == 4 and q % 2) else 'Mud' if lama and k in (3, 4) and q % 5 == 0 else 'Rubber', n, tampas=(False, False))


def frasco(p, x, y, z, cor, tipo, rng):
    if tipo == 0:
        tor(p, [(0.05, y), (0.052, y + 0.006), (0.05, y + 0.014), (0.05, y + 0.17), (0.053, y + 0.176), (0.05, y + 0.184), (0.044, y + 0.18)], 'SteelGrayLight', 11, (x, 0, z)), tor(p, [(0.0512, y + 0.018), (0.0512, y + 0.166)], cor, 11, (x, 0, z), tampas=(False, False))
        tor(p, [(0.052, y + 0.06), (0.052, y + 0.115)], 'PlasterCream', 11, (x, 0, z), tampas=(False, False)), p.k.face([(x + 0.018, y + 0.075, z + 0.0525), (x + 0.018, y + 0.1, z + 0.0525), (x - 0.018, y + 0.1, z + 0.0525), (x - 0.018, y + 0.075, z + 0.0525)][::-1], cor)
        return 0.112
    if tipo == 1:
        macio(p, x - 0.052, y, z - 0.07, x + 0.052, y + 0.2, z + 0.07, cor, 0.022, 0.025, 2, 2), tor(p, [(0.02, y + 0.19), (0.02, y + 0.235), (0.017, y + 0.24)], 'ClothBlack', 10, (x, 0, z + 0.03)), tubo(p, [(x, y + 0.17, z - 0.055), (x, y + 0.235, z - 0.05), (x, y + 0.235, z - 0.01), (x, y + 0.19, z)], 0.009, cor, 6, 0.02)
        macio(p, x - 0.04, y + 0.05, z + 0.066, x + 0.04, y + 0.14, z + 0.073, 'EyeWhite', 0.008, 0.002, 1, 1, eixo='z'), cx(p, x - 0.028, y + 0.085, z + 0.072, x + 0.028, y + 0.105, z + 0.0745, cor, 0)
        return 0.12
    cx(p, x - 0.055, y, z - 0.06, x + 0.055, y + 0.12, z + 0.07, cor, 0.003), cx(p, x - 0.045, y + 0.03, z + 0.069, x + 0.045, y + 0.09, z + 0.0725, 'EyeWhite', 0), cx(p, x - 0.035, y + 0.05, z + 0.072, x + 0.035, y + 0.064, z + 0.0745, 'ClothBlack', 0)
    if rng.random() > 0.4: cx(p, x - 0.053, y + 0.121, z - 0.058, x + 0.053, y + 0.235, z + 0.066, cor, 0.003), cx(p, x - 0.043, y + 0.15, z + 0.065, x + 0.043, y + 0.21, z + 0.0685, 'EyeWhite', 0)
    return 0.122


def pipoca_(p, x, y, z, r, rng):
    c = rng.choice(('PlasterCream', 'EyeWhite', 'EyeWhite', 'PlasterOchre'))
    p.bola((x, y, z), r, c, 0)
    p.bola((x + r * rng.uniform(-0.8, 0.8), y + r * 0.7, z + r * rng.uniform(-0.8, 0.8)), r * 0.65, 'EyeWhite', 0)


def redeDescanso(p, a, c, d, meio=1.5, alto=1.42, fundo=0.45, larg=0.52):
    n, m = 22, 10
    corda = lambda t: alto - (alto - fundo) * math.sin(math.pi * t) ** 0.8
    t0 = 0.15
    grade = []
    for q in range(n + 1):
        t = t0 + (1 - 2 * t0) * q / n
        x, w = -meio + 2 * meio * t, larg * math.sin(math.pi * t) ** 0.7
        grade.append([(x, corda(t) + (1 - math.cos(u * 1.3)) * 0.42 * math.sin(math.pi * t) + 0.008 * math.sin(j * 2.6 + q * 0.7), w * u) for j, u in ((j, 1 - 2 * j / m) for j in range(m + 1))])
    pele(p, grade, lambda q, j: (a, a, c, d, c)[q % 5], 0.014)
    for s, linha in ((-1, grade[0]), (1, grade[-1])):
        for v in linha[::1]: tubo(p, [v, (s * (meio - 0.09), alto - 0.035, v[2] * 0.12)], 0.006, 'Rope', 4)
        tor(p, [(0.022, s * (meio - 0.12)), (0.028, s * (meio - 0.09)), (0.022, s * (meio - 0.06))], 'Rope', 9, (0, alto - 0.03, 0), 'x')
        aro(p, (s * (meio - 0.02), alto - 0.01, 0), 0.034, 0.009, 'SteelGrayDark', 'z', 14, 6), tor(p, [(0.045, s * (meio + 0.045)), (0.045, s * (meio + 0.03)), (0.012, s * (meio + 0.025)), (0.012, s * (meio + 0.005))], 'SteelGrayDark', 12, (0, alto, 0), 'x')
    for lado in (0, m):
        s = 1 if lado == 0 else -1
        for q in range(n):
            u, v = Vector(grade[q][lado]), Vector(grade[q + 1][lado])
            for k in range(2):
                w0, w1 = u.lerp(v, k / 2 + 0.05), u.lerp(v, k / 2 + 0.45)
                pt = [w0, w1, w1.lerp(w0, 0.4) + Vector((0, -0.15, s * 0.02))]
                p.d.face(pt, (c, d)[(q + k) % 2], both=True)
        tubo(p, [linha[lado] for linha in grade], 0.009, d, 5)
    travesseiro(p, (-meio * 0.5, corda(0.25) + 0.1, 0), 0.4, 0.14, 0.52, c, (0, 0, -34), 5, vies=d)


def bicoBomba(p, x, y, z, s=1, cor='SteelGrayLight', punho='ClothBlack'):
    tubo(p, [(x, y - 0.13, z + 0.012), (x, y, z), (x, y + 0.07, z + 0.05), (x, y + 0.05, z + 0.13), (x, y - 0.03, z + 0.2)], [0.017, 0.02, 0.022, 0.013, 0.011], cor, 8, 0.05, 2)
    tubo(p, [(x, y - 0.12, z + 0.012), (x, y - 0.02, z + 0.002)], 0.024, punho, 8)
    tubo(p, [(x, y - 0.11, z + 0.02), (x, y - 0.1, z + 0.062), (x, y + 0.0, z + 0.075), (x, y + 0.03, z + 0.045)], 0.006, cor, 5, 0.02)


def salgado(p, x, y, z, tipo, rng):
    if tipo == 0: tor(p, [(0.026, y), (0.041, y + 0.012), (0.043, y + 0.032), (0.028, y + 0.062), (0.011, y + 0.09), (0.003, y + 0.102)], ('BarkLight', 'WoodLight')[rng.random() > 0.5], 10, (x, 0, z))
    elif tipo == 1:
        with p.frame(x, y, z, rng.uniform(-14, 14), -16):
            meia = [(math.cos(math.radians(a)) * 0.052, math.sin(math.radians(a)) * 0.05) for a in range(0, 181, 30)]
            p.aneis([[(u * e, v * e + 0.003, w) for u, v in meia] for e, w in ((0.8, -0.018), (1.0, -0.004), (1.0, 0.004), (0.8, 0.018))], 'PlasterOchre', liso=True)
            for u, v in meia[1:-1]: cx(p, u * 1.02 - 0.006, v * 1.02 - 0.006, -0.004, u * 1.02 + 0.006, v * 1.02 + 0.006, 0.004, 'WoodLight', 0)
    else:
        tor(p, [(0.036, y), (0.05, y + 0.008), (0.05, y + 0.02), (0.038, y + 0.026), (0.034, y + 0.02)], 'PlasterOchre', 11, (x, 0, z)), tor(p, [(0.036, y + 0.018), (0.02, y + 0.028), (0.003, y + 0.03)], 'TimberRed', 9, (x, 0, z))


def corrente_(p, a, b, elo=0.085, r=0.0075, cor='SteelGrayLight', em='k'):
    a, b = Vector(a), Vector(b)
    d = b - a
    n = max(1, round(d.length / (elo * 0.78)))
    eixo = d.normalized()
    lado = eixo.cross(Vector((0, 0, 1)) if abs(eixo.z) < 0.9 else Vector((1, 0, 0))).normalized()
    outro = eixo.cross(lado)
    for q in range(n):
        c, u = a + d * ((q + 0.5) / n), lado if q % 2 else outro
        L, w = d.length / n * 0.64, elo * 0.2
        molde.cano(p, [c + eixo * x * L + u * y * w for x, y in ((1.0, 0.35), (1.0, -0.35), (0.6, -1), (-0.6, -1), (-1.0, -0.35), (-1.0, 0.35), (-0.6, 1), (0.6, 1))], r, cor, 4, 0.0, (True, True), em, True, True)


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


@cid('est_carro', 1.98, 4.72, 2.06, 'carro inteiro parado: sedã, fusca, perua de madeira, kombi, picape', variantes=8, solido=[(-0.86, 0, -2.2, 0.86, 0.95, 2.2), (-0.7, 0.95, -1.3, 0.7, 1.42, 0.7)], fora=True, fundo=True)
@esmalta
def carroParado(p, rng, i):
    if i == 0: carroDeLinha(p, 'seda', 'ClothOrange', 'PlasterCream', 0, faixa='EyeWhite')
    if i == 1: fusquinha(p, 'PlasterSky', 0, prancha=True)
    if i == 2: carroDeLinha(p, 'perua', 'PlasterMint', None, 2, farois=2, madeira=True, bagageiro=True)
    if i == 3: kombinha(p, 'LabTeal', 'EyeWhite', 0, 'ClothOrange', bagagem=True)
    if i == 4: carroDeLinha(p, 'picape', 'TimberRed', 'EyeWhite', 3, farois=1)
    if i == 5: fusquinha(p, 'MechaYellow', 1)
    if i == 6: carroDeLinha(p, 'seda', 'ClothNavy', 'EyeWhite', 1, farois=2)
    if i == 7: kombinha(p, 'ClothRed', 'PlasterCream', 1, 'ClothYellow')


@cid('est_carro_prensado', 2.10, 4.60, 1.86, 'pilha de três carros prensados', variantes=3, fora=True, fundo=True)
@esmalta
def carroPrensado(p, rng, i):
    jeitos = ((('seda', 'ClothBlue'), ('perua', 'Rust'), ('seda', 'PlasterMint')), (('picape', 'ClothOrange'), ('seda', 'PlasterCream'), ('perua', 'TimberRed')), (('perua', 'PlasterSky'), ('seda', 'TimberRed'), ('picape', 'MechaYellow')))[i]
    y = 0.0
    for q, (forma, cor) in enumerate(jeitos):
        h = rng.uniform(0.63, 0.69)
        amassa(p, lambda: carroDeLinha(p, forma, cor, None, q + i * 2, ruina=0.2, simples=True), y, h, q + i * 3, rng.uniform(-3, 3), rng.uniform(-0.04, 0.04), rng.uniform(-0.06, 0.06))
        y += h - 0.115


@cid('est_caminhao', 2.76, 9.84, 3.16, 'caminhão de carga antigo, focinho em +z', variantes=2, fora=True, fundo=True, solido=[(-1.2, 0, -4.75, 1.2, 1.15, 0.9), (-1.2, 1.15, -4.75, -1.08, 2.2, 0.9), (1.08, 1.15, -4.75, 1.2, 2.2, 0.9), (-1.1, 1.15, 0.78, 1.1, 2.3, 0.9), (-1.1, 0, 1.05, 1.1, 2.75, 2.95), (-0.85, 0, 2.95, 0.85, 1.8, 4.7)])
@esmalta
def caminhao(p, rng, i):
    cor, faixa = (('ClothRed', 'PlasterCream'), ('PaintGreen', 'MechaYellow'))[i]
    for s in (-1, 1): cx(p, s * 0.36, 0.62, -4.7, s * 0.5, 0.84, 4.36, 'ClothBlack', 0.014)
    for z in (-4.5, -3.4, -2.2, -0.8, 0.4, 2.0, 3.7): cx(p, -0.4, 0.66, z - 0.06, 0.4, 0.8, z + 0.06, 'ClothBlack', 0)
    sec = lambda z, w, y0, y1, r: [(u, (y0 + y1) / 2 + v, z) for u, v in quinas(w * 2, y1 - y0, r, 5)]
    p.aneis([sec(2.72, 0.76, 0.8, 1.86, 0.3), sec(3.4, 0.7, 0.8, 1.82, 0.32), sec(4.1, 0.6, 0.8, 1.74, 0.34), sec(4.42, 0.54, 0.82, 1.66, 0.34), sec(4.5, 0.48, 0.88, 1.58, 0.3)], cor, liso=True)
    p.aneis([sec(4.46, 0.52, 0.82, 1.62, 0.3), sec(4.6, 0.5, 0.84, 1.6, 0.28)], 'SteelGrayLight', liso=True), p.aneis([sec(4.59, 0.44, 0.9, 1.54, 0.24), sec(4.605, 0.44, 0.9, 1.54, 0.24)], 'ClothBlack')
    for q in range(9):
        x = -0.38 + q * 0.095
        h = 0.3 - 0.5 * max(0, abs(x) - 0.24)
        cx(p, x - 0.02, 1.22 - h, 4.6, x + 0.02, 1.22 + h, 4.63, 'SteelGrayLight', 0.006)
    tubo(p, [(0, 1.885, 2.74), (0, 1.84, 3.4), (0, 1.76, 4.1), (0, 1.66, 4.46)], 0.018, 'SteelGrayLight', 7), tor(p, [(0.06, 1.62), (0.02, 1.68), (0.05, 1.74), (0.004, 1.82)], 'Gold', 12, (0, 0, 4.48))
    for s in (-1, 1):
        for q in range(5): cx(p, s * 0.71 - 0.02 * s, 1.16 + q * 0.085, 3.0 + q * 0.01, s * 0.755, 1.19 + q * 0.085, 3.36, 'ClothBlack', 0)
        paralama(p, s, 0.55, 1.12, 3.72, 0.52, 0.66, cor, -10, 200, (1.1, 1.05), 14)
        cx(p, s * 0.8, 0.44, 1.1, s * 1.16, 0.52, 3.04, 'SteelGrayDark', 0.012), cx(p, s * 0.84, 0.515, 1.16, s * 1.12, 0.53, 2.98, 'SteelGrayLight', 0)
        cx(p, s * 0.76, 0.5, 2.9, s * 0.84, 1.0, 3.06, cor, 0)
        for z in (1.3, 2.4): cx(p, s * 0.46, 0.55, z - 0.04, s * 0.9, 0.63, z + 0.04, 'SteelGrayDark', 0)
        farolRedondo(p, s * 0.84, 1.24, 4.38, 0.14, 1, 'Flash'), tor(p, [(0.06, 3.98), (0.13, 4.06), (0.162, 4.2), (0.164, 4.3)], cor, 18, (s * 0.84, 1.24, 0), 'z')
        tor(p, [(0.05, 4.2), (0.055, 4.27), (0.02, 4.29)], 'JumpOrange', 12, (s * 1.0, 1.0, 0.06), 'z')
        pneuBom(p, s * 0.96, 0.52, 3.72, 0.52, 0.28, s, faixa, None, 22, 'aro')
        for z in (-3.45, -2.25):
            for k in (0.78, 1.06): pneuBom(p, s * k, 0.52, z, 0.52, 0.26, s, faixa, None, 22, 'aro' if k > 1 else None)
            arcoL = [[(x, 0.52 + math.sin(math.radians(a)) * rr, z + math.cos(math.radians(a)) * rr) for x, rr in ((s * 0.64, 0.6), (s * 1.2, 0.6), (s * 1.2, 0.575), (s * 0.64, 0.575))] for a in range(15, 166, 25)]
            p.aneis(arcoL, 'ClothBlack')
            tubo(p, [(s * 0.9, 1.0, z), (s * 0.9, 1.13, z)], 0.025, 'SteelGrayDark', 6)
        cx(p, s * 0.82, 0.3, -4.36, s * 1.2, 0.86, -4.33, 'Rubber', 0), cx(p, s * 0.82, 0.82, -4.38, s * 1.2, 1.06, -4.31, 'ClothBlack', 0)
        tubo(p, [(s * 0.96, 0.7, 0.98), (s * 0.96, 2.95, 0.98), (s * 0.96, 3.08, 0.9)], 0.055, 'SteelGrayLight', 10, 0.06), tor(p, [(0.075, 1.6), (0.075, 2.4)], 'SteelGrayDark', 12, (s * 0.96, 0, 0.98)), cx(p, s * 0.88, 2.0, 0.96, s * 0.99, 2.05, 1.12, 'SteelGrayDark', 0)
        tubo(p, [(s * 0.98, 1.84, 2.72), (s * 1.2, 1.88, 2.86), (s * 1.2, 2.32, 2.86), (s * 1.0, 2.38, 2.6)], 0.016, 'SteelGrayLight', 7, 0.05), macio(p, s * 1.2 - 0.09, 1.92, 2.86, s * 1.2 + 0.09, 2.28, 2.9, 'SteelGrayDark', 0.04, 0.012, 3, eixo='z'), cx(p, s * 1.2 - 0.07, 1.95, 2.853, s * 1.2 + 0.07, 2.25, 2.861, 'GlacierBlue', 0)
    for z in (-3.45, -2.25, 3.72): tubo(p, [(-0.9, 0.52, z), (0.9, 0.52, z)], 0.06, 'SteelGrayDark', 9), cx(p, -0.12, 0.38, z - 0.14, 0.12, 0.66, z + 0.14, 'SteelGrayDark', 0.03), [cx(p, s * 0.4, 0.5, z - 0.05, s * 0.48, 0.66, z + 0.05, 'SteelGrayDark', 0) for s in (-1, 1)]
    macio(p, -1.04, 0.8, 1.06, 1.04, 1.78, 2.8, cor, 0.12, 0.04, 4, 2)
    A, B = cabine(p, (1.1, 2.76, 1.0, 1.76, 1.76), (1.16, 2.42, 0.94, 2.5), cor, cor, (0.18,), 'Glass', True, 0.08, 0.1)
    macio(p, -1.05, 1.62, 1.05, 1.05, 1.7, 2.81, faixa, 0.12, 0.008, 4, 1)
    for s in (-1, 1):
        for z in (1.42, 2.66): tubo(p, [(s * 1.043, y, z) for y in (0.86, 1.3, 1.76)], 0.007, 'ClothBlack', 4)
        tubo(p, [(s * 1.04, 1.5, 1.5), (s * 1.08, 1.5, 1.53), (s * 1.08, 1.5, 1.7), (s * 1.04, 1.5, 1.73)], 0.014, 'SteelGrayLight', 6)
        p.prisma([(math.sin(math.tau * k / 10) * (0.17 if k % 2 == 0 else 0.07) * s + 2.06, 1.22 + math.cos(math.tau * k / 10) * (0.17 if k % 2 == 0 else 0.07)) for k in range(10)], 'x', s * 1.03, s * 1.048, faixa)
    macio(p, -0.8, 1.78, 1.3, 0.8, 2.2, 1.46, 'Leather', 0.06, 0.04, 3), aro(p, (0.45, 1.98, 2.35), 0.24, 0.018, 'ClothBlack', 'z', 22, 7), tubo(p, [(0.45, 1.98, 2.35), (0.45, 1.8, 2.6)], 0.025, 'ClothBlack', 7), [tubo(p, [(0.45, 1.98, 2.35), (0.45 + math.cos(a) * 0.24, 1.98 + math.sin(a) * 0.24, 2.35)], 0.011, 'SteelGrayLight', 5) for a in (1.57, 3.66, 5.76)]
    macio(p, -0.62, 2.6, 2.1, 0.62, 2.86, 2.2, faixa, 0.05, 0.02, 3)
    letreiro(p, ('ESTRELA DO SUL', 'VAI COM CALMA')[i], (0, 2.73, 2.206), 0.12, 'ClothNavy', em='k', largura=1.1, gordo=0.02)
    for x in (-0.8, -0.72, 0.72, 0.8): tor(p, [(0.03, 2.55), (0.035, 2.6), (0.02, 2.64)], 'JumpOrange', 9, (x, 0, 2.16), em='g')
    choque(p, 4.72, 1.12, 0.66, 1, 'SteelGrayLight', 0.11, True, 0.3, 8, 0.38, 0.46)
    placaCarro(p, 4.82, 0.5, 1, 'SB 1958'), cx(p, -0.1, 0.52, 4.7, 0.1, 0.6, 4.79, 'SteelGrayDark', 0)
    for q in range(8): cx(p, -1.2 + q * 0.3, 1.05, -4.74, -0.906 + q * 0.3, 1.13, 0.9, ('WoodDark', 'PlankDark', 'WoodLight')[(q * 2) % 3], 0.008)
    for z in (-4.6, -3.7, -2.8, -1.9, -1.0, -0.1, 0.78): cx(p, -1.16, 0.9, z - 0.05, 1.16, 1.05, z + 0.05, 'WoodDark', 0.01)
    for s in (-1, 1):
        cx(p, s * 0.34, 0.83, -4.7, s * 0.52, 0.91, 0.86, 'WoodDark', 0.008)
        for q in range(4): cx(p, s * 1.1, 1.17 + q * 0.26, -4.7, s * 1.155, 1.4 + q * 0.26, 0.88, ('WoodLight', faixa, 'WoodLight', cor)[q], 0.01)
        for z in (-4.66, -3.3, -1.95, -0.6, 0.78): cx(p, s * 1.15, 0.94, z, s * 1.225, 2.26, z + 0.1, 'WoodDark', 0.012), rebites(p, [(s * 1.225, 1.285 + k * 0.26, z + 0.05) for k in range(4)], 'x', 0.02, 'SteelGrayLight', s)
        macio(p, s * 0.98 - 0.13, 0.72, -4.82, s * 0.98 + 0.13, 0.9, -4.74, 'ClothRed', 0.03, 0.012, 3, eixo='z'), cx(p, s * 0.98 - 0.13, 0.86, -4.76, s * 0.98 + 0.13, 1.06, -4.7, 'SteelGrayDark', 0)
    for q in range(4): cx(p, -1.1, 1.17 + q * 0.26, 0.82, 1.1, 1.4 + q * 0.26, 0.875, ('WoodLight', faixa, 'WoodLight', cor)[q], 0.01)
    for x in (-0.5, 0.5): cx(p, x - 0.05, 1.1, 0.87, x + 0.05, 2.26, 0.94, 'WoodDark', 0.01)
    cx(p, -0.82, 0.6, -4.86, 0.82, 0.78, -4.8, 'PlasterCream', 0.01), cx(p, -0.45, 0.62, -4.81, -0.37, 0.8, -4.68, 'SteelGrayDark', 0), cx(p, 0.37, 0.62, -4.81, 0.45, 0.8, -4.68, 'SteelGrayDark', 0)
    with p.frame(0, 0, 0, 180): p.texto(('NA VOLTA EU PAGO', 'SAUDADE NÃO TEM FREIO')[i], (0, 0.69, 4.863), 0.1, 'ClothNavy', largura=1.4)
    tor(p, [(0.24, -0.62), (0.27, -0.58), (0.27, 0.36), (0.24, 0.4)], 'SteelGrayLight', 20, (-0.8, 0.68, 0.2), 'z'), [tor(p, [(0.275, z - 0.025), (0.275, z + 0.025)], 'SteelGrayDark', 20, (-0.8, 0.68, 0.2), 'z') for z in (-0.4, 0.2)], cx(p, -0.6, 0.62, -0.3, -0.46, 0.76, 0.4, 'SteelGrayDark', 0)


def mangueira(p, a, meio, b, cor='ClothBlack', r=0.018): p.cano([a, meio, b], r, cor, 6, 0.3)


@cid('est_bomba_moderna', 1.10, 0.66, 1.92, 'bomba de posto dos anos 70; mostrador dos dois lados', variantes=3, luz=(0, 1.62, 0.45), fora=True)
@esmalta
def bombaModerna(p, rng, i):
    cor, nome = (('ClothOrange', 'GASOLINA'), ('LabTeal', 'ÁLCOOL'), ('TimberRed', 'DIESEL'))[i]
    macio(p, -0.46, 0, -0.28, 0.46, 0.09, 0.28, 'SteelGrayDark', 0.03, 0.012, 2)
    macio(p, -0.42, 0.08, -0.245, 0.42, 1.12, 0.245, 'EyeWhite', 0.04, 0.012, 3)
    for y, h, c in ((0.56, 0.1, cor), (0.68, 0.035, cor), (0.735, 0.018, cor)): macio(p, -0.426, y, -0.251, 0.426, y + h, 0.251, c, 0.045, 0.004, 3, 1)
    macio(p, -0.45, 1.1, -0.275, 0.45, 1.6, 0.275, cor, 0.05, 0.03, 3)
    macio(p, -0.456, 1.09, -0.28, 0.456, 1.115, 0.28, 'SteelGrayLight', 0.05, 0.004, 3, 1), macio(p, -0.456, 1.585, -0.28, 0.456, 1.605, 0.28, 'SteelGrayLight', 0.05, 0.004, 3, 1)
    for x in (-0.3, 0.3): cx(p, x - 0.03, 1.59, -0.04, x + 0.03, 1.67, 0.04, 'SteelGrayLight', 0.008)
    macio(p, -0.41, 1.655, -0.1, 0.41, 1.9, 0.1, 'SteelGrayLight', 0.05, 0.02, 4)
    macio(p, -0.385, 1.675, -0.11, 0.385, 1.88, 0.11, 'Flash', 0.04, 0.005, 4, 1, eixo='z', em='g')
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            p.texto(nome, (0, 1.777, 0.112), 0.1, 'ClothNavy' if i != 2 else 'HullRed', largura=0.66)
            macio(p, -0.385, 1.165, 0.262, 0.385, 1.54, 0.287, 'SteelGrayLight', 0.03, 0.008, 3, 1, eixo='z')
            macio(p, -0.36, 1.19, 0.27, 0.36, 1.515, 0.292, 'ClothBlack', 0.02, 0.004, 2, 1, eixo='z')
            for q, (rotulo, num) in enumerate((('TOTAL', '4710'), ('LITROS', '1895'), ('PREÇO', '043'))):
                y = 1.455 - q * 0.1
                p.texto(rotulo, (0.215, y, 0.2925), 0.036, 'EyeWhite', largura=0.18)
                for k, d in enumerate(num):
                    x = 0.06 - k * 0.092
                    macio(p, x - 0.038, y - 0.037, 0.285, x + 0.038, y + 0.037, 0.297, 'PlasterCream' if q < 2 else 'HotSpark', 0.008, 0.003, 1, 1, eixo='z')
                    p.texto(d, (x, y, 0.2982), 0.052, 'ClothBlack')
            macio(p, -0.34, 0.16, 0.238, 0.34, 0.5, 0.256, 'SteelGrayLight', 0.03, 0.006, 3, 1, eixo='z')
            for q in range(7): cx(p, -0.28, 0.2 + q * 0.02, 0.253, 0.05, 0.21 + q * 0.02, 0.26, 'SteelGrayDark', 0, 'd')
            tor(p, [(0.02, 0.25), (0.017, 0.266)], 'Brass', 10, (-0.26, 0.42, 0), 'z')
            p.prisma([(math.sin(math.tau * k / 10) * (0.075 if k % 2 == 0 else 0.032), 0.93 + math.cos(math.tau * k / 10) * (0.075 if k % 2 == 0 else 0.032)) for k in range(10)], 'z', 0.242, 0.254, cor)
            p.texto('ILHA', (0, 0.815, 0.247), 0.05, cor)
            cx(p, 0.28, 1.03, 0.243, 0.36, 1.08, 0.252, 'ClothRed', 0)
    for s in (-1, 1):
        macio(p, s * 0.41, 0.78, -0.12, s * 0.475, 1.08, 0.13, 'SteelGrayDark', 0.03, 0.012, 3, 1, eixo='x')
        cx(p, s * 0.47, 0.8, -0.03, s * 0.52, 0.83, 0.05, 'SteelGrayLight', 0.006)
        bicoBomba(p, s * 0.5, 0.96, 0.0)
        tor(p, [(0.03, s * 0.44), (0.03, s * 0.485)], 'Brass', 10, (0, 1.38, -0.12), 'x')
        tubo(p, spline([(s * 0.475, 1.38, -0.12), (s * 0.515, 1.3, -0.14), (s * 0.525, 0.7, -0.17), (s * 0.52, 0.26, -0.09), (s * 0.515, 0.36, 0.0), (s * 0.5, 0.84, 0.012)], 4), 0.017, 'ClothBlack', 7)


@cid('est_bomba_antiga', 0.92, 0.80, 2.46, 'bomba antiga de globo de vidro aceso', variantes=2, luz=(0, 2.1, 0.35), fora=True, centra='')
@esmalta
def bombaAntiga(p, rng, i):
    cor, faixa = (('TimberRed', 'PlasterCream'), ('PaintGreen', 'PlasterCream'))[i]
    tor(p, [(0.36, 0), (0.36, 0.05), (0.32, 0.075), (0.3, 0.1), (0.3, 0.17), (0.27, 0.21)], 'SteelGrayDark', 24)
    rebites(p, [(math.cos(k * 1.047) * 0.335, 0.055, math.sin(k * 1.047) * 0.335) for k in range(6)], 'y', 0.02)
    n = 24
    tor(p, [(0.262, 0.19), (0.262, 0.74), (0.245, 0.79), (0.235, 0.84), (0.235, 1.08), (0.26, 1.14), (0.3, 1.17)], cor, n)
    for q in range(12):
        a = math.tau * q / 12
        tubo(p, [(math.cos(a) * 0.262, 0.24, math.sin(a) * 0.262), (math.cos(a) * 0.262, 0.4, math.sin(a) * 0.262)], 0.012, 'Brass', 5)
    for y in (0.22, 0.42, 0.74): tor(p, [(0.264, y), (0.274, y + 0.012), (0.264, y + 0.024)], 'Brass', n)
    tor(p, [(0.266, 0.47), (0.266, 0.7)], faixa, n, tampas=(True, True))
    tor(p, [(0.3, 1.16), (0.335, 1.18), (0.335, 1.21), (0.32, 1.225), (0.32, 1.62), (0.335, 1.635), (0.335, 1.665), (0.3, 1.7), (0.2, 1.78), (0.12, 1.81), (0.12, 1.86)], lambda k, q: 'Brass' if k in (0, 1, 5, 6) else cor, n)
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            letreiro(p, 'ESTRELA', (0, 0.585, 0.2685), 0.085, 'HullRed' if i == 0 else 'PineDark', em='k', largura=0.4, cilindro=0.2685)
            tor(p, [(0.245, 0.24), (0.25, 0.345), (0.235, 0.365), (0.215, 0.352)], 'Brass', 28, (0, 1.425, 0), 'z', tampas=(True, False))
            tor(p, [(0.22, 0.3), (0.22, 0.346)], 'EyeWhite', 28, (0, 1.425, 0), 'z')
            for q in range(24):
                a = math.radians(q * 15)
                L = 0.04 if q % 6 == 0 else 0.028 if q % 2 == 0 else 0.015
                c, s = math.sin(a), math.cos(a)
                ripa(p, (c * (0.205 - L), 1.425 + s * (0.205 - L), 0.347), (c * 0.205, 1.425 + s * 0.205, 0.347), 0.01 if q % 6 == 0 else 0.006, 0.004, 'ClothBlack', 0, 'd')
            for num, a in (('12', 0), ('3', 90), ('6', 180), ('9', 270)): p.texto(num, (-math.sin(math.radians(a)) * 0.135, 1.425 + math.cos(math.radians(a)) * 0.135, 0.3475), 0.036, 'ClothBlack', em='d')
            p.texto('LITROS', (0, 1.365, 0.3475), 0.024, 'ClothNavy', em='d')
            ripa(p, (0.03, 1.39, 0.354), (-0.105, 1.55, 0.354), 0.014, 0.005, 'ClothRed', 0), ripa(p, (0.0, 1.425, 0.352), (0.09, 1.47, 0.352), 0.011, 0.004, 'ClothBlack', 0), tor(p, [(0.016, 0.346), (0.012, 0.362)], 'Brass', 10, (0, 1.425, 0), 'z')
    tor(p, [(0.15, 1.855), (0.155, 1.88), (0.14, 1.9)], 'Brass', 20)
    bolha(p, (0, 2.13, 0), (0.25, 0.25, 0.2), 'Flash', 24, 14, 'g')
    for g in (0, 180):
        with p.frame(0, 0, 0, g): p.prisma([(math.sin(math.tau * k / 10) * (0.13 if k % 2 == 0 else 0.055), 2.14 + math.cos(math.tau * k / 10) * (0.13 if k % 2 == 0 else 0.055)) for k in range(10)], 'z', 0.15, 0.206, 'HullRed' if i == 0 else 'PineDark')
    tor(p, [(0.05, 2.36), (0.04, 2.4), (0.015, 2.42), (0.012, 2.46)], 'Brass', 12)
    tubo(p, [(0.28, 1.28, -0.05), (0.38, 1.28, -0.05)], 0.028, 'Brass', 9)
    macio(p, 0.24, 0.86, -0.06, 0.36, 0.98, 0.06, 'Brass', 0.03, 0.012, 3, eixo='x'), cx(p, 0.34, 0.86, -0.035, 0.41, 0.885, 0.055, 'Brass', 0.006)
    bicoBomba(p, 0.385, 1.0, 0.0, cor='Brass')
    tubo(p, spline([(0.38, 1.28, -0.05), (0.43, 1.22, -0.07), (0.42, 0.72, -0.13), (0.4, 0.3, -0.07), (0.41, 0.4, 0.02), (0.385, 0.88, 0.012)], 4), 0.017, 'ClothBlack', 7)
    tor(p, [(0.05, -0.33), (0.05, -0.23)], 'Brass', 12, (0, 1.0, 0), 'x'), tubo(p, [(-0.31, 1.0, 0), (-0.37, 1.0, 0), (-0.37, 0.72, 0.1)], 0.016, 'SteelGrayLight', 8, 0.03), tubo(p, [(-0.37, 0.73, 0.095), (-0.45, 0.73, 0.095)], 0.02, 'WoodDark', 9)


@cid('est_totem_preco', 2.56, 0.66, 6.72, 'totem de posto com marca e preços acesos', luz=(0, 3.0, 2.4), variantes=2, fora=True, solido=[(-1.0, 0, -0.18, -0.7, 5.9, 0.18), (0.7, 0, -0.18, 1.0, 5.9, 0.18)], centra='')
@esmalta
def totemPreco(p, rng, i):
    cor, nome, sub, neon_ = (('LabTeal', 'MARÉ ALTA', 'AUTO POSTO', 'LumeCyan'), ('TimberRed', 'DA ESTRADA', 'POSTO E PARADA', 'HotSpark'))[i]
    macio(p, -1.2, 0, -0.3, 1.2, 0.22, 0.3, 'Concrete', 0.1, 0.04, 4)
    for s in (-1, 1):
        macio(p, s * 0.85 - 0.12, 0.2, -0.12, s * 0.85 + 0.12, 4.3, 0.12, 'EyeWhite', 0.04, 0.0, 3)
        macio(p, s * 0.85 - 0.17, 0.2, -0.17, s * 0.85 + 0.17, 0.27, 0.17, 'SteelGrayDark', 0.03, 0.01, 2, 1)
        rebites(p, [(s * 0.85 + x, 0.27, z) for x in (-0.14, 0.14) for z in (-0.14, 0.14)], 'y', 0.02)
        for y, h in ((0.75, 0.14), (0.95, 0.06)): macio(p, s * 0.85 - 0.126, y, -0.126, s * 0.85 + 0.126, y + h, 0.126, cor, 0.045, 0.004, 3, 1)
    for y in (1.3, 2.12): cx(p, -0.75, y - 0.035, -0.035, 0.75, y + 0.035, 0.035, 'SteelGrayLight', 0.008)
    ripa(p, (-0.74, 1.33, 0), (0.74, 2.09, 0), 0.035, 0.05, 'SteelGrayLight', 0.006)
    macio(p, -1.02, 2.28, -0.17, 1.02, 4.04, 0.17, 'SteelGrayLight', 0.08, 0.02, 4, 2, eixo='z')
    macio(p, -1.24, 4.16, -0.21, 1.24, 6.28, 0.21, 'White', 0.36, 0.03, 7, 2, eixo='z')
    circ = lambda r, y=5.6, k=26: [(math.cos(math.tau * q / k) * r, y + math.sin(math.tau * q / k) * r) for q in range(k)]
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            macio(p, -1.17, 4.23, 0.2, 1.17, 6.21, 0.232, cor, 0.31, 0.006, 7, 1, eixo='z')
            tubo(p, [(u, 5.22 + v, 0.245) for u, v in quinas(2.2, 1.84, 0.27, 6)], 0.022, neon_, 6, em='g', fechado=True)
            letreiro(p, nome, (0, 4.89, 0.265), 0.33, 'EyeWhite', 'ClothBlack', 0.035, 'g', 1.86, 0.02, 3)
            p.texto(sub, (0, 4.53, 0.2345), 0.15, 'HotSpark', em='g', largura=1.6)
            for r, c, z in ((0.44, 'EyeWhite', 0.238), (0.4, 'HotSpark', 0.244), (0.27, 'ClothOrange', 0.252)): p.prisma(circ(r, 5.62), 'z', 0.225, z, c, em='g' if c != 'EyeWhite' else 'k')
            for q in range(3):
                y = 5.52 - q * 0.1
                m = math.sqrt(max(0, 0.39 ** 2 - (y - 5.62) ** 2))
                onda = [(-m + 2 * m * k / 12, y + 0.022 * math.sin(k * 1.3 + q)) for k in range(13)]
                p.prisma([(x, v - 0.03) for x, v in onda] + [(x, v + 0.018) for x, v in onda[::-1]], 'z', 0.24, 0.262, ('EyeWhite', cor, 'EyeWhite')[q])
            macio(p, -0.94, 2.36, 0.16, 0.94, 3.96, 0.182, 'ClothBlack', 0.05, 0.006, 3, 1, eixo='z')
            for q, (a, b) in enumerate((('GASOLINA', '0,43'), ('ÁLCOOL', '0,27'), ('DIESEL', '0,19'))):
                y = 3.69 - q * 0.53
                if q: cx(p, -0.88, y + 0.26, 0.18, 0.88, y + 0.272, 0.19, 'SteelGrayLight', 0)
                p.texto(a, (0.46, y, 0.1835), 0.15, 'EyeWhite', largura=0.76)
                x = -0.12
                for d in b:
                    if d == ',': p.texto(',', (x + 0.0, y, 0.1925), 0.28, 'HotSpark', em='g'); x -= 0.05; continue
                    macio(p, x - 0.19, y - 0.19, 0.178, x - 0.005, y + 0.19, 0.19, 'Black', 0.015, 0.003, 1, 1, eixo='z')
                    p.texto(d, (x - 0.0975, y, 0.1915), 0.28, 'HotSpark', em='g', largura=0.16)
                    x -= 0.2
    for q in range(13):
        a = math.pi * (q + 0.5) / 13
        bolha(p, (math.cos(a) * 1.0, 6.3 + math.sin(a) * 0.0, 0), 0.045, ('Flash', neon_)[q % 2], 8, 5, 'g')
    macio(p, -1.06, 6.26, -0.05, 1.06, 6.285, 0.05, 'SteelGrayLight', 0.03, 0.004, 2, 1)
    tubo(p, [(0, 6.27, 0), (0, 6.6, 0)], 0.016, 'SteelGrayLight', 7), bolha(p, (0, 6.64, 0), 0.055, 'LightBladeRed', 12, 8, 'g')


@cid('est_pilha_pneus', 1.38, 1.26, 1.30, 'pilhas de pneu; duas alturas', variantes=3, fora=True, fundo=True)
def pilhaPneus(p, rng, i):
    for (x, z), n in zip(((-0.36, -0.25), (0.36, -0.28), (0.02, 0.3)), ((6, 4, 2), (3, 6, 4), (5, 5, 1))[i]):
        for q in range(n): pneuDeitado(p, x + rng.uniform(-0.02, 0.02), q * 0.209, z + rng.uniform(-0.02, 0.02), rng.uniform(0.285, 0.305), 0.212, 18, rng.uniform(0, 90), lama=(q + i) % 3 == 0)


@cid('est_expositor_pneus', 2.42, 0.64, 2.12, 'cavalete de aço com pneus em pé', frente=0.5)
@esmalta
def expositorPneus(p, rng, i):
    for x in (-1.17, 1.17):
        for z in (-0.26, 0.26):
            ripa(p, (x, 0, z), (x, 1.78, z * 0.9), 0.05, 0.05, 'MechaYellow', 0.01), macio(p, x - 0.045, 0, z - 0.045, x + 0.045, 0.02, z + 0.045, 'SteelGrayDark', 0.01, 0.004, 1, 1)
        for y in (0.3, 1.08, 1.72): ripa(p, (x, y, -0.25), (x, y, 0.25), 0.03, 0.045, 'MechaYellow', 0.006)
        ripa(p, (x, 0.34, -0.24), (x, 1.05, 0.24), 0.02, 0.035, 'MechaYellow', 0.005)
    for y in (0.3, 1.08):
        for z in (-0.17, 0.17): tubo(p, [(-1.2, y + 0.035, z), (1.2, y + 0.035, z)], 0.024, 'SteelGrayLight', 9)
        for q in range(8 if y < 1 else 7):
            x, larg = -0.98 + q * 0.28, rng.uniform(0.18, 0.21)
            r = rng.uniform(0.3, 0.325)
            pneuBom(p, x, y + 0.035 + math.sqrt((r + 0.024) ** 2 - 0.17 ** 2), 0, r, larg, 1, 'SteelGrayLight' if q % 3 == 0 else 'ClothBlack', 'EyeWhite' if q % 4 == 1 else None, 18, 'aro' if q % 3 == 0 else None)
    macio(p, -1.2, 1.74, -0.3, 1.2, 2.1, -0.2, 'TimberRed', 0.04, 0.015, 3, eixo='y')
    macio(p, -1.17, 1.78, -0.205, 1.17, 2.06, -0.19, 'PlasterCream', 0.03, 0.004, 3, 1, eixo='z')
    letreiro(p, 'PNEUS', (0.1, 1.92, -0.182), 0.18, 'TimberRed', em='k', largura=1.3, gordo=0.03)
    for s in (-0.92, 1.0):
        with p.frame(s, 1.92, -0.188): tor(p, [(0.1, 0), (0.1, 0.01), (0.06, 0.012), (0.055, 0.006)], 'ClothBlack', 20, (0, 0, 0), 'z')


@cid('est_elevador_carro', 3.10, 4.40, 3.90, 'elevador de oficina com carro no alto; passa-se por baixo (2 m)', variantes=2, solido=[(-1.5, 0, -0.3, -1.12, 3.8, 0.3), (1.12, 0, -0.3, 1.5, 3.8, 0.3), (-0.86, 2.15, -2.2, 0.86, 3.5, 2.2)], fundo=True)
@esmalta
def elevadorCarro(p, rng, i):
    for s in (-1, 1):
        macio(p, s * 1.3 - 0.2, 0, -0.3, s * 1.3 + 0.2, 0.04, 0.3, 'SteelGrayDark', 0.02, 0.008, 2, 1)
        rebites(p, [(s * 1.3 + x, 0.04, z) for x in (-0.16, 0.16) for z in (-0.25, 0.25)], 'y', 0.024)
        p.prisma([(s * 1.44, -0.17), (s * 1.44, 0.17), (s * 1.18, 0.17), (s * 1.18, 0.1), (s * 1.36, 0.1), (s * 1.36, -0.1), (s * 1.18, -0.1), (s * 1.18, -0.17)], 'y', 0.035, 3.76, 'ClothBlue')
        for z in (-1, 1): p.prisma([(s * 1.44, 0.035), (s * 1.12, 0.035), (s * 1.18, 0.14), (s * 1.3, 0.34), (s * 1.44, 0.34)], 'z', z * 0.17, z * 0.185, 'ClothBlue')
        tor(p, [(0.028, 0.05), (0.028, 3.74)], 'SteelGrayLight', 10, (s * 1.27, 0, 0))
        for k in range(26): tor(p, [(0.029, 0.4 + k * 0.125), (0.036, 0.43 + k * 0.125), (0.029, 0.46 + k * 0.125)], 'SteelGrayDark', 8, (s * 1.27, 0, 0), tampas=(False, False), em='d')
        macio(p, s * 1.06, 2.05, -0.21, s * 1.34, 2.5, 0.21, 'MechaYellow', 0.03, 0.015, 2)
        for q in range(4): p.prisma([(-0.2 + q * 0.11, 2.08), (-0.15 + q * 0.11, 2.08), (-0.1 + q * 0.11, 2.2), (-0.15 + q * 0.11, 2.2)], 'x', s * 1.058, s * 1.054, 'ClothBlack')
        for z in (-1, 1):
            tor(p, [(0.075, 2.05), (0.075, 2.22)], 'SteelGrayDark', 14, (s * 1.08, 0, z * 0.15))
            ripa(p, (s * 1.08, 2.13, z * 0.15), (s * 0.78, 2.13, z * 0.66), 0.12, 0.09, 'MechaYellow', 0.012)
            ripa(p, (s * 0.84, 2.13, z * 0.56), (s * 0.58, 2.13, z * 1.0), 0.085, 0.06, 'SteelGrayLight', 0.008)
            tor(p, [(0.03, 2.1), (0.03, 2.2), (0.085, 2.205), (0.085, 2.24)], 'Rubber', 14, (s * 0.58, 0, z * 1.0))
        macio(p, s * 1.24, 3.74, -0.2, s * 1.48, 3.88, 0.2, 'ClothBlue', 0.02, 0.012, 2)
    cx(p, -1.3, 3.78, -0.07, 1.3, 3.86, 0.07, 'ClothBlue', 0.012), cx(p, -1.2, 0.0, -0.09, 1.2, 0.022, 0.09, 'SteelGrayDark', 0.006)
    macio(p, 1.44, 1.05, -0.12, 1.54, 1.5, 0.12, 'EyeWhite', 0.02, 0.012, 2)
    for y, c in ((1.4, 'LightBladeGreen'), (1.28, 'HotSpark'), (1.15, 'ClothRed')): tor(p, [(0.03, 1.535), (0.026, 1.552)], c, 10, (0, y, 0), 'x')
    tubo(p, [(1.49, 1.48, 0), (1.49, 3.7, 0), (1.44, 3.8, 0)], 0.018, 'ClothBlack', 6, 0.05)
    with p.frame(0, 2.005, 0): fusquinha(p, ('PlasterMint', 'PlasterCream')[i], i)


@cid('est_armario_oleo', 1.66, 0.48, 2.12, 'prateleira de óleo, filtros e correias', frente=0.6, variantes=2)
@esmalta
def armarioOleo(p, rng, i):
    cor = ('TimberRed', 'LabTeal')[i]
    macio(p, -0.8, 0, -0.22, 0.8, 0.07, 0.2, 'SteelGrayDark', 0.02, 0.008, 2)
    for s in (-1, 1): macio(p, s * 0.76, 0.06, -0.22, s * 0.8, 1.86, 0.2, cor, 0.015, 0.006, 2, 1)
    cx(p, -0.77, 0.06, -0.22, 0.77, 1.86, -0.195, 'PlasterCream', 0.004)
    macio(p, -0.82, 1.84, -0.23, 0.82, 2.1, 0.23, cor, 0.03, 0.015, 3), macio(p, -0.76, 1.88, 0.222, 0.76, 2.06, 0.238, 'PlasterCream', 0.03, 0.004, 3, 1, eixo='z')
    letreiro(p, 'ÓLEO E FILTROS', (0, 1.965, 0.241), 0.1, cor, em='k', largura=1.3, gordo=0.02)
    for l in range(4):
        y = 0.09 + l * 0.44
        cx(p, -0.765, y - 0.03, -0.2, 0.765, y, 0.185, 'SteelGrayLight', 0.004), cx(p, -0.765, y - 0.035, 0.18, 0.765, y + 0.02, 0.195, 'SteelGrayLight', 0.004)
        x = -0.69
        while x < 0.67:
            c, tipo = rng.choice(('MechaYellow', 'ClothRed', 'PaintGreen', 'ClothNavy', 'ClothOrange')), (l + rng.randrange(2)) % 3
            for _ in range(rng.randint(2, 4)):
                if x > 0.68: break
                passo = frasco(p, x, y, 0.06, c, tipo, rng)
                x += passo
            x += 0.04
        for k in range(3): cx(p, -0.5 + k * 0.48, y - 0.028, 0.194, -0.42 + k * 0.48, y + 0.012, 0.199, 'HotSpark', 0)


@cid('est_desmonta_pneu', 0.76, 0.95, 1.62, 'máquina de desmontar pneu com roda presa em cima e pedais em +z', frente=0.5)
@esmalta
def desmontaPneu(p, rng, i):
    macio(p, -0.36, 0.04, -0.34, 0.36, 0.6, 0.34, 'ClothRed', 0.06, 0.025, 3)
    for x in (-0.3, 0.3):
        for z in (-0.28, 0.28): tor(p, [(0.045, 0), (0.045, 0.045)], 'SteelGrayDark', 10, (x, 0, z))
    macio(p, -0.3, 0.2, 0.33, 0.3, 0.52, 0.35, 'SteelGrayDark', 0.03, 0.006, 3, 1, eixo='z')
    for q in range(5): cx(p, -0.24, 0.26 + q * 0.028, 0.348, 0.02, 0.272 + q * 0.028, 0.356, 'ClothBlack', 0)
    p.texto('FORÇA 3', (0, 0.465, 0.352), 0.06, 'MechaYellow', largura=0.36)
    cx(p, -0.33, 0.04, 0.32, 0.33, 0.17, 0.36, 'ClothBlack', 0.006)
    for q, x in enumerate((-0.2, 0, 0.2)):
        ripa(p, (x, 0.13, 0.32), (x, 0.075, 0.45), 0.035, 0.025, 'SteelGrayLight', 0.005)
        macio(p, x - 0.055, 0.055, 0.385, x + 0.055, 0.085, 0.47, 'Rubber', 0.015, 0.008, 2)
        for k in range(3): cx(p, x - 0.042, 0.084, 0.4 + k * 0.022, x + 0.042, 0.09, 0.411 + k * 0.022, 'SteelGrayDark', 0)
    tor(p, [(0.2, 0.59), (0.2, 0.63), (0.31, 0.64), (0.32, 0.655), (0.31, 0.67), (0.06, 0.675)], 'SteelGrayLight', 28)
    for q in range(4):
        with p.frame(0, 0.67, 0, 45 + 90 * q): cx(p, -0.035, 0, 0.12, 0.035, 0.03, 0.29, 'SteelGrayDark', 0.007), cx(p, -0.025, 0.0, 0.215, 0.025, 0.075, 0.25, 'SteelGrayDark', 0.007)
    tor(p, [(0.215, 0.715), (0.24, 0.695), (0.33, 0.7), (0.362, 0.725), (0.37, 0.76), (0.37, 0.83), (0.362, 0.865), (0.33, 0.89), (0.24, 0.895), (0.215, 0.875), (0.215, 0.715)], 'Rubber', 30, tampas=(False, False))
    for q in range(30):
        a = math.tau * q / 30
        with p.frame(math.cos(a) * 0.365, 0.795, math.sin(a) * 0.365, 90 - math.degrees(a)): ripa(p, (-0.016, -0.045, 0.004), (0.016, 0.045, 0.004), 0.014, 0.014, 'ClothBlack', 0)
    tor(p, [(0.222, 0.71), (0.226, 0.88), (0.21, 0.888), (0.2, 0.86), (0.19, 0.79), (0.09, 0.8), (0.07, 0.83), (0.03, 0.84)], 'SteelGrayLight', 28, tampas=(True, True))
    for q in range(5): tor(p, [(0.018, 0.796), (0.018, 0.803)], 'ClothBlack', 10, (math.cos(q * 1.2566) * 0.135, 0, math.sin(q * 1.2566) * 0.135))
    macio(p, -0.075, 0.55, -0.47, 0.075, 1.46, -0.31, 'ClothRed', 0.03, 0.015, 3)
    macio(p, -0.085, 1.44, -0.475, 0.085, 1.6, -0.27, 'SteelGrayDark', 0.03, 0.02, 3)
    cx(p, -0.045, 1.48, -0.33, 0.045, 1.56, 0.26, 'SteelGrayLight', 0.012)
    macio(p, -0.065, 1.44, 0.14, 0.065, 1.6, 0.27, 'SteelGrayDark', 0.025, 0.015, 3)
    tubo(p, [(0, 1.62, 0.21), (0, 0.96, 0.21)], 0.024, 'SteelGrayLight', 10)
    ripa(p, (0, 0.98, 0.21), (0.03, 0.9, 0.235), 0.06, 0.03, 'SteelGrayDark', 0.008), tor(p, [(0.026, -0.018), (0.026, 0.018)], 'MechaYellow', 10, (0.03, 0.895, 0.235), 'x')
    tubo(p, [(0.06, 1.52, 0.2), (0.16, 1.53, 0.2)], 0.01, 'SteelGrayLight', 6), bolha(p, (0.17, 1.53, 0.2), 0.024, 'ClothBlack', 10, 6)
    tubo(p, [(-0.05, 1.3, -0.33), (-0.2, 1.1, -0.36), (-0.22, 0.7, -0.35), (-0.2, 0.58, -0.3)], 0.011, 'ClothBlue', 6, 0.12)
    tor(p, [(0.05, 0.595), (0.055, 0.7), (0.035, 0.73)], 'MechaYellow', 12, (0.27, 0, -0.27)), tubo(p, [(0.27, 0.72, -0.27), (0.29, 0.83, -0.29)], 0.01, 'WoodLight', 6)


@cid('est_calibrador', 0.52, 0.42, 1.66, 'calibrador de pneu com mostrador e mangueira enrolada no gancho', fora=True, variantes=2)
@esmalta
def calibrador(p, rng, i):
    cor = ('ClothBlue', 'ClothRed')[i]
    macio(p, -0.22, 0, -0.18, 0.22, 0.07, 0.18, 'Concrete', 0.05, 0.02, 3)
    tor(p, [(0.1, 0.068), (0.1, 0.085), (0.055, 0.1)], 'SteelGrayDark', 14)
    rebites(p, [(math.cos(a) * 0.08, 0.085, math.sin(a) * 0.08) for a in (0.8, 2.35, 3.9, 5.5)], 'y', 0.013)
    tor(p, [(0.05, 0.08), (0.046, 1.12)], 'EyeWhite', 14)
    for y in (0.2, 0.3): tor(p, [(0.052, y), (0.052, y + 0.05)], cor, 14)
    macio(p, -0.19, 1.08, -0.11, 0.19, 1.6, 0.1, cor, 0.09, 0.03, 5, 3, eixo='z')
    tor(p, [(0.15, 0.095), (0.155, 0.11), (0.14, 0.13), (0.128, 0.122)], 'SteelGrayLight', 28, (0, 1.4, 0), 'z', tampas=(False, False))
    tor(p, [(0.132, 0.09), (0.132, 0.118)], 'EyeWhite', 28, (0, 1.4, 0), 'z')
    for q in range(17):
        a = math.radians(-130 + q * 260 / 16)
        L = 0.03 if q % 4 == 0 else 0.017
        c, s = math.sin(a), math.cos(a)
        ripa(p, (-c * (0.122 - L), 1.4 + s * (0.122 - L), 0.119), (-c * 0.122, 1.4 + s * 0.122, 0.119), 0.007 if q % 4 == 0 else 0.004, 0.003, 'ClothRed' if q > 12 else 'ClothBlack', 0)
    ripa(p, (0.018, 1.378, 0.124), (-0.062, 1.472, 0.124), 0.009, 0.004, 'ClothRed', 0), tor(p, [(0.013, 0.118), (0.01, 0.13)], 'ClothBlack', 10, (0, 1.4, 0), 'z')
    p.texto('LIBRAS', (0, 1.335, 0.1195), 0.022, 'ClothNavy', largura=0.09)
    macio(p, -0.1, 1.13, 0.09, 0.1, 1.22, 0.106, 'EyeWhite', 0.02, 0.004, 3, 1, eixo='z'), p.texto('AR', (0, 1.175, 0.1075), 0.06, cor)
    for s in (-1, 1): tor(p, [(0.022, 0.095), (0.02, 0.115)], ('LightBladeGreen', 'ClothRed')[s > 0], 10, (s * 0.145, 1.17, 0), 'z')
    tubo(p, [(0, 0.86, 0.03), (0, 0.86, 0.17), (0, 0.9, 0.185)], 0.014, 'SteelGrayDark', 7, 0.02)
    voltas = []
    for q in range(56):
        a = math.tau * q / 14
        voltas.append((math.sin(a) * (0.155 - 0.006 * (q // 14)), 0.735 + math.cos(a) * 0.145, 0.07 + q * 0.0017))
    tubo(p, [(0.12, 1.1, -0.02), (0.17, 1.0, 0.0), (0.09, 0.93, 0.06)] + voltas + [(0.06, 0.885, 0.17), (0.17, 0.72, 0.18), (0.18, 0.52, 0.17)], 0.012, 'ClothBlack', 6)
    tubo(p, [(0.18, 0.54, 0.17), (0.182, 0.45, 0.17), (0.182, 0.42, 0.14)], 0.013, 'Brass', 7, 0.02)
    tor(p, [(0.012, 1.595), (0.028, 1.61), (0.028, 1.64), (0.01, 1.66)], 'HotSpark', 10, em='g')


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


@cid('est_estufa', 1.20, 0.52, 0.72, 'estufa de salgado acesa, de balcão; vidro curvo para +z', onde='tampo', luz=(0, 0.45, 0.3))
@esmalta
def estufa(p, rng, i):
    for x in (-0.5, 0.5):
        for z in (-0.18, 0.18): tor(p, [(0.022, 0), (0.026, 0.03)], 'Rubber', 9, (x, 0, z))
    macio(p, -0.59, 0.025, -0.245, 0.59, 0.12, 0.245, 'ClothRed', 0.03, 0.012, 2)
    macio(p, -0.594, 0.112, -0.249, 0.594, 0.13, 0.249, 'SteelGrayLight', 0.03, 0.004, 2, 1)
    p.texto('QUENTINHO', (0, 0.073, 0.247), 0.05, 'PlasterCream', largura=0.5)
    tor(p, [(0.022, 0.243), (0.02, 0.262)], 'ClothBlack', 12, (-0.5, 0.072, 0), 'z'), tor(p, [(0.012, 0.243), (0.01, 0.252)], 'LightBladeRed', 8, (-0.42, 0.072, 0), 'z', em='g')
    curva_ = [(0.235, 0.13), (0.24, 0.3), (0.225, 0.42), (0.18, 0.52), (0.1, 0.59), (0.0, 0.62)]
    lado_ = [(-0.235, 0.13)] + curva_ + [(-0.235, 0.62)]
    for s in (-1, 1): tubo(p, [(s * 0.575, y, z) for z, y in lado_], 0.011, 'SteelGrayLight', 6, fechado=True), p.v.face([(s * 0.575, y, z) for z, y in lado_], 'Glass', both=True)
    for a, b in zip(curva_, curva_[1:]): p.v.face([(-0.57, a[1], a[0]), (0.57, a[1], a[0]), (0.57, b[1], b[0]), (-0.57, b[1], b[0])], 'Glass', both=True)
    macio(p, -0.59, 0.61, -0.245, 0.59, 0.675, 0.03, 'SteelGrayLight', 0.03, 0.015, 2)
    cx(p, -0.57, 0.13, -0.245, 0.57, 0.615, -0.232, 'SteelGrayDark', 0)
    for x in (-0.28, 0.28): macio(p, x - 0.27, 0.15, -0.252, x + 0.27, 0.6, -0.243, 'VisorGlass', 0.02, 0.003, 2, 1, eixo='z'), cx(p, x - 0.02, 0.33, -0.262, x + 0.02, 0.41, -0.25, 'SteelGrayLight', 0)
    cx(p, -0.565, 0.36, -0.23, 0.565, 0.372, 0.13, 'SteelGrayLight', 0)
    for s in (-1, 1): cx(p, s * 0.55, 0.13, -0.05, s * 0.565, 0.372, -0.03, 'SteelGrayLight', 0)
    tubo(p, [(-0.5, 0.59, -0.1), (0.5, 0.59, -0.1)], 0.014, 'HotSpark', 8, em='g')
    for b, (x0, x1, tipo) in enumerate(((-0.54, -0.2, 0), (-0.17, 0.17, 1), (0.2, 0.54, 2))):
        for y, zs in ((0.132, (-0.14, -0.03, 0.08, 0.17)), (0.373, (-0.15, -0.05, 0.05))):
            t = (tipo + (y > 0.2)) % 3
            fundo_ = 0.21 if y < 0.2 else 0.115
            cx(p, x0, y, -0.2, x1, y + 0.012, fundo_, 'EyeWhite', 0)
            for zz in (-0.2, fundo_ - 0.008): cx(p, x0, y + 0.01, zz, x1, y + 0.022, zz + 0.008, 'EyeWhite', 0)
            for q in range(3):
                for z in zs:
                    if rng.random() < 0.12: continue
                    salgado(p, x0 + 0.055 + q * 0.112, y + 0.012, z, t, rng)
    for x, t in ((-0.37, '0,50'), (0.0, '0,40'), (0.37, '0,60')):
        with p.frame(x, 0.158, 0.226, 0, -12): cx(p, -0.045, -0.02, 0, 0.045, 0.026, 0.004, 'HotSpark', 0), p.texto(t, (0, 0.003, 0.005), 0.03, 'HullRed', largura=0.075)
    tubo(p, [(0.42, 0.68, -0.12), (0.32, 0.7, -0.05), (0.2, 0.685, -0.03)], 0.006, 'SteelGrayLight', 5), tubo(p, [(0.42, 0.68, -0.09), (0.32, 0.71, -0.04), (0.2, 0.685, -0.015)], 0.006, 'SteelGrayLight', 5)


@cid('est_projetor', 0.86, 1.76, 2.04, 'projetor de cinema de 35 mm; lente em +z', luz=(0, 1.35, -0.4), frente=0.0)
@esmalta
def projetor(p, rng, i):
    cor, claro_ = 'TrinitMid', 'TrinitLight'
    macio(p, -0.34, 0, -0.44, 0.34, 0.07, 0.44, 'SteelGrayDark', 0.05, 0.02, 3)
    linhas = [[(u, y, v - 0.02) for u, v in quinas(w, d, 0.05, 3)] for w, d, y in ((0.56, 0.62, 0.06), (0.5, 0.56, 0.14), (0.3, 0.38, 0.5), (0.3, 0.38, 0.8), (0.42, 0.6, 0.9))]
    p.aneis(linhas, cor, liso=True)
    macio(p, -0.11, 0.32, 0.165, 0.11, 0.62, 0.185, 'SteelGrayLight', 0.02, 0.005, 2, 1, eixo='z')
    for q, c in enumerate(('ClothRed', 'HotSpark', 'LightBladeGreen')): tor(p, [(0.02, 0.183), (0.017, 0.198)], c, 10, (-0.06 + q * 0.06, 0.55, 0), 'z', em='g' if q else 'k')
    tor(p, [(0.05, 0.183), (0.05, 0.195)], 'EyeWhite', 16, (0, 0.44, 0), 'z'), ripa(p, (0, 0.44, 0.198), (0.025, 0.475, 0.198), 0.006, 0.003, 'ClothRed', 0)
    macio(p, -0.27, 0.87, -0.88, 0.27, 1.44, -0.06, cor, 0.09, 0.05, 4, 3)
    for s in (-1, 1):
        for q in range(6): cx(p, s * 0.267, 0.98 + q * 0.045, -0.76, s * 0.277, 1.0 + q * 0.045, -0.44, 'ClothBlack', 0)
        macio(p, s * 0.262, 0.97, -0.36, s * 0.282, 1.32, -0.14, claro_, 0.03, 0.006, 3, 1, eixo='x')
        tor(p, [(0.045, s * 0.278), (0.045, s * 0.29)], 'HotSpark', 16, (0, 1.18, -0.25), 'x', em='g'), tor(p, [(0.06, s * 0.276), (0.06, s * 0.29), (0.046, s * 0.294)], 'SteelGrayLight', 16, (0, 1.18, -0.25), 'x', tampas=(True, False))
    tor(p, [(0.13, 1.42), (0.13, 1.47), (0.1, 1.49), (0.1, 1.6), (0.14, 1.62), (0.12, 1.68), (0.02, 1.7)], 'SteelGrayDark', 16, (0, 0, -0.56))
    macio(p, -0.17, 0.9, -0.08, 0.2, 1.4, 0.4, 'SteelGrayDark', 0.05, 0.03, 3)
    macio(p, 0.19, 0.95, -0.02, 0.215, 1.35, 0.34, 'SteelGrayLight', 0.03, 0.006, 3, 1, eixo='x')
    tor(p, [(0.1, 0.38), (0.1, 0.45), (0.085, 0.46), (0.085, 0.53), (0.12, 0.55), (0.12, 0.62), (0.1, 0.63), (0.1, 0.74), (0.125, 0.76), (0.125, 0.8), (0.105, 0.8), (0.09, 0.76)], 'Brass', 24, (0.02, 1.16, 0), 'z')
    for q in range(16): cx(p, 0.02 + math.cos(q * 0.3927) * 0.121 - 0.006, 1.16 + math.sin(q * 0.3927) * 0.121 - 0.006, 0.56, 0.02 + math.cos(q * 0.3927) * 0.121 + 0.006, 1.16 + math.sin(q * 0.3927) * 0.121 + 0.006, 0.61, 'BrassDark', 0, 'd')
    tor(p, [(0.09, 0.765), (0.06, 0.785), (0.01, 0.792)], 'Flash', 20, (0.02, 1.16, 0), 'z', em='g')
    for y, z, r, cheio in ((1.66, 0.16, 0.34, 0.27), (0.66, 0.2, 0.31, 0.17)):
        x = 0.31
        for x0 in (x, x + 0.07):
            tor(p, [(r * 0.9, x0), (r, x0 + 0.002), (r, x0 + 0.01), (r * 0.9, x0 + 0.012), (r * 0.9, x0)], 'SteelGrayLight', 30, (0, y, z), 'x', tampas=(False, False))
            tor(p, [(r * 0.2, x0), (r * 0.2, x0 + 0.012)], 'SteelGrayLight', 16, (0, y, z), 'x')
            for q in range(5):
                a = math.tau * q / 5 + 0.3
                ripa(p, (x0 + 0.006, y + math.sin(a) * r * 0.17, z + math.cos(a) * r * 0.17), (x0 + 0.006, y + math.sin(a) * r * 0.92, z + math.cos(a) * r * 0.92), 0.012, 0.055, 'SteelGrayLight', 0)
        tor(p, [(cheio, x + 0.012), (cheio, x + 0.07)], 'ClothBlack', 28, (0, y, z), 'x')
        tubo(p, [(0.15, y, z), (x + 0.11, y, z)], 0.02, 'SteelGrayDark', 10), tor(p, [(0.03, x + 0.082), (0.025, x + 0.11)], 'ClothRed', 12, (0, y, z), 'x')
    ripa(p, (0.17, 1.36, 0.16), (0.17, 1.68, 0.16), 0.05, 0.09, 'SteelGrayDark', 0.012), ripa(p, (0.17, 0.96, 0.18), (0.17, 0.62, 0.2), 0.05, 0.09, 'SteelGrayDark', 0.012)
    tubo(p, spline([(0.35, 1.44, 0.32), (0.31, 1.33, 0.3), (0.28, 1.27, 0.2), (0.28, 1.16, 0.26), (0.28, 1.04, 0.2), (0.31, 0.96, 0.3), (0.35, 0.84, 0.3)], 4), 0.009, 'ClothBlack', 4, achata=2.6)
    for y, z in ((1.28, 0.2), (1.03, 0.2)): tor(p, [(0.03, 0.21), (0.03, 0.3), (0.018, 0.305)], 'SteelGrayLight', 12, (0, y, z), 'x')
    tubo(p, spline([(-0.15, 0.5, -0.2), (-0.3, 0.3, -0.24), (-0.3, 0.06, -0.3), (-0.33, 0.075, -0.4)], 4), 0.011, 'ClothBlack', 6)


@cid('est_rolos_filme', 1.56, 0.48, 2.06, 'estante de latas de filme e cartazes enrolados', frente=0.6)
@esmalta
def rolosFilme(p, rng, i):
    for s in (-1, 1): macio(p, s * 0.71, 0, -0.21, s * 0.75, 2.02, 0.21, 'WoodDark', 0.015, 0.006, 2, 1)
    macio(p, -0.77, 1.98, -0.23, 0.77, 2.04, 0.23, 'WoodDark', 0.02, 0.012, 2), cx(p, -0.72, 0.02, -0.21, 0.72, 2.0, -0.19, 'WoodLight', 0)
    cx(p, -0.72, 0, 0.12, 0.72, 0.06, 0.16, 'BarkDark', 0)
    for l in range(5):
        y = 0.08 + l * 0.385
        cx(p, -0.72, y - 0.03, -0.2, 0.72, y, 0.195, 'WoodDark', 0.006)
        x = -0.68
        while x < (0.6 if l == 4 else 0.64):
            if l == 4:
                r = rng.uniform(0.024, 0.036)
                with p.frame(x + r, y, rng.uniform(-0.1, 0.1), 0, 0, 0): tor(p, [(r, 0), (r, rng.uniform(0.26, 0.31)), (r * 0.72, 0.262), (r * 0.7, 0.23)], ('PlasterCream', 'EyeWhite', 'PlasterPeach', 'PlasterSky')[int(x * 10) % 4], 12), tor(p, [(r * 1.04, 0.12), (r * 1.04, 0.135)], 'ClothRed', 12)
                x += r * 2 + 0.012
            elif (l + int(x * 7)) % 3 or x > 0.33:
                c, w = rng.choice(('SteelGrayLight', 'MetalLight', 'BrassDark', 'ClothNavy')), 0.045
                R = 0.158
                tor(p, [(R - 0.005, x), (R, x + 0.004), (R, x + 0.02), (R + 0.003, x + 0.022), (R + 0.003, x + 0.04), (R - 0.004, x + w)], c, 16, (0, y + R + 0.003, 0), 'x')
                cx(p, x + 0.006, y + R - 0.03, R - 0.004, x + 0.04, y + R + 0.035, R + 0.006, 'PlasterCream', 0), cx(p, x + 0.014, y + R - 0.012, R + 0.005, x + 0.032, y + R + 0.02, R + 0.0075, 'ClothRed', 0)
                x += w + 0.012
            else:
                for q in range(rng.randint(3, 5)):
                    ox = rng.uniform(-0.008, 0.008)
                    c = ('SteelGrayLight', 'BrassDark', 'MetalLight')[(q + l) % 3]
                    tor(p, [(0.152, y + q * 0.052), (0.156, y + q * 0.052 + 0.004), (0.156, y + q * 0.052 + 0.024), (0.16, y + q * 0.052 + 0.026), (0.16, y + q * 0.052 + 0.046), (0.154, y + q * 0.052 + 0.051)], c, 16, (x + 0.165 + ox, 0, 0)), cx(p, x + 0.12 + ox, y + q * 0.052 + 0.008, 0.15, x + 0.21 + ox, y + q * 0.052 + 0.04, 0.164, 'PlasterCream', 0)
                x += 0.345


@cid('est_pipoqueira', 1.10, 0.92, 2.18, 'carrinho de pipoca aceso, com toldo listrado', luz=(0, 1.45, 0.1), frente=0.5, solido=[(-0.45, 0, -0.32, 0.45, 1.9, 0.32)], centra='')
@esmalta
def pipoqueira(p, rng, i):
    for s in (-1, 1):
        x = s * 0.45
        tor(p, [(0.24, -0.018), (0.27, -0.018), (0.27, 0.018), (0.24, 0.018), (0.24, -0.018)], 'ClothRed', 24, (x, 0.27, -0.12), 'x', (False, False)), aro(p, (x, 0.27, -0.12), 0.262, 0.013, 'Rubber', 'x', 24, 6)
        for q in range(10): tubo(p, [(x, 0.27, -0.12), (x, 0.27 + math.sin(q * 0.6283) * 0.25, -0.12 + math.cos(q * 0.6283) * 0.25)], 0.009, 'MechaYellow', 6)
        tor(p, [(0.045, -0.035), (0.045, 0.035)], 'Brass', 14, (x, 0.27, -0.12), 'x')
        tubo(p, [(s * 0.33, 0.36, 0.26), (s * 0.33, 0.0, 0.29)], 0.016, 'SteelGrayDark', 8), tubo(p, [(s * 0.34, 0.92, 0.3), (s * 0.34, 0.95, 0.38)], 0.013, 'Brass', 7)
    tubo(p, [(-0.45, 0.27, -0.12), (0.45, 0.27, -0.12)], 0.016, 'SteelGrayDark', 8)
    tubo(p, [(-0.34, 0.95, 0.38), (0.34, 0.95, 0.38)], 0.017, 'WoodLight', 9)
    macio(p, -0.39, 0.3, -0.31, 0.39, 0.88, 0.31, 'ClothRed', 0.03, 0.015, 2)
    for s, g in ((1, 0), (-1, 180)):
        with p.frame(0, 0, 0, g):
            macio(p, -0.35, 0.36, 0.3, 0.35, 0.83, 0.322, 'PlasterCream', 0.04, 0.006, 3, 1, eixo='z'), macio(p, -0.33, 0.38, 0.316, 0.33, 0.81, 0.328, 'ClothRed', 0.03, 0.004, 3, 1, eixo='z')
            letreiro(p, 'PIPOCA', (0, 0.66, 0.334), 0.15, 'Gold', 'HullRed', 0.008, 'k', 0.58, 0.03), p.texto('QUENTINHA', (0, 0.49, 0.33), 0.06, 'PlasterCream', largura=0.46)
    macio(p, -0.44, 0.87, -0.35, 0.44, 0.915, 0.35, 'Brass', 0.02, 0.012, 2)
    for x in (-0.4, 0.4):
        for z in (-0.31, 0.31): tor(p, [(0.02, 0.91), (0.013, 0.95), (0.013, 1.6), (0.02, 1.64)], 'Brass', 10, (x, 0, z))
    for a, b in (((-0.4, -0.3), (-0.4, 0.3)), ((0.4, 0.3), (0.4, -0.3)), ((-0.39, 0.31), (0.39, 0.31)), ((0.39, -0.31), (-0.39, -0.31))): p.v.face([(a[0], 0.915, a[1]), (b[0], 0.915, b[1]), (b[0], 1.62, b[1]), (a[0], 1.62, a[1])], 'Glass', both=True)
    cx(p, -0.38, 0.913, -0.29, 0.38, 0.93, 0.29, 'EyeWhite', 0)
    monte_ = lambda x, z: 0.93 + 0.2 * max(0, 1 - ((x + 0.08) / 0.4) ** 2) * max(0.2, 1 - (z / 0.36) ** 2)
    p.aneis([[(-0.08 * (1 - e) + math.cos(math.tau * q / 14) * 0.36 * e, 0.925 + h, math.sin(math.tau * q / 14) * 0.28 * e) for q in range(14)] for e, h in ((1, 0), (0.95, 0.05), (0.7, 0.13), (0.35, 0.18), (0.02, 0.19))], 'PlasterCream')
    for q in range(70):
        x, z = rng.uniform(-0.35, 0.35), rng.uniform(-0.265, 0.265)
        pipoca_(p, x, monte_(x, z) + 0.004, z, rng.uniform(0.017, 0.024), rng)
    tor(p, [(0.05, 1.27), (0.12, 1.29), (0.14, 1.33), (0.14, 1.44), (0.148, 1.45), (0.13, 1.45), (0.12, 1.34)], 'SteelGrayLight', 22, tampas=(True, True)), tubo(p, [(-0.38, 1.4, 0), (0.38, 1.4, 0)], 0.01, 'SteelGrayDark', 7), tubo(p, [(0.38, 1.4, 0), (0.46, 1.4, 0), (0.46, 1.3, 0), (0.5, 1.3, 0)], 0.01, 'SteelGrayDark', 7, 0.02), bolha(p, (0.505, 1.3, 0), 0.02, 'ClothRed', 9, 6)
    for q in range(12):
        a = q * 0.52
        pipoca_(p, math.cos(a) * 0.09, 1.45 + 0.02 * (q % 3), math.sin(a) * 0.09, 0.02, rng)
    tor(p, [(0.02, 1.62), (0.05, 1.57), (0.045, 1.53), (0.02, 1.52)], 'HotSpark', 12, (-0.2, 0, 0), em='g'), tor(p, [(0.02, 1.62), (0.05, 1.57), (0.045, 1.53), (0.02, 1.52)], 'HotSpark', 12, (0.2, 0, 0), em='g')
    macio(p, -0.45, 1.62, -0.36, 0.45, 1.69, 0.36, 'Brass', 0.03, 0.012, 2)
    n = 10
    for q in range(n):
        x0, x1 = -0.52 + 1.04 * q / n, -0.52 + 1.04 * (q + 1) / n
        perfil = [(-0.44, 1.69), (-0.3, 1.86), (-0.1, 1.96), (0.1, 1.96), (0.3, 1.86), (0.44, 1.69)]
        pele(p, [[(x1, y, z), (x0, y, z)] for z, y in perfil], ('ClothRed', 'EyeWhite')[q % 2], 0.014)
        for s in (-1, 1): p.k.face([(x0, 1.695, s * 0.441), (x1, 1.695, s * 0.441), (x1, 1.64, s * 0.448), ((x0 + x1) / 2, 1.605, s * 0.45), (x0, 1.64, s * 0.448)], ('ClothRed', 'EyeWhite')[q % 2], both=True)
    for s in (-1, 1): p.prisma([(-0.42, 1.68), (0.42, 1.68), (0.3, 1.85), (0.1, 1.945), (-0.1, 1.945), (-0.3, 1.85)], 'x', s * 0.44, s * 0.47, 'ClothRed')
    tor(p, [(0.05, 1.95), (0.05, 1.99), (0.02, 2.0), (0.016, 2.04)], 'Brass', 12), bolha(p, (0, 2.09, 0), 0.062, 'Gold', 14, 9)


@cid('est_falante', 0.62, 0.44, 1.58, 'poste de alto-falante de cinema, um de cada lado', fora=True, solido=[(-0.09, 0, -0.09, 0.09, 1.4, 0.09)], centra='')
@esmalta
def falante(p, rng, i):
    tor(p, [(0.21, 0), (0.21, 0.06), (0.17, 0.11), (0.06, 0.13)], 'Concrete', 14)
    tor(p, [(0.042, 0.11), (0.038, 1.36)], 'SteelGrayDark', 10)
    for y in (0.3, 0.42): tor(p, [(0.045, y), (0.045, y + 0.06)], 'MechaYellow', 10, em='d')
    macio(p, -0.075, 1.33, -0.055, 0.075, 1.47, 0.055, 'TrinitMid', 0.025, 0.012, 2)
    tor(p, [(0.05, 1.468), (0.052, 1.49), (0.04, 1.53), (0.012, 1.55)], 'LightBladeRed', 12, em='g'), tor(p, [(0.058, 1.465), (0.058, 1.48)], 'SteelGrayLight', 12)
    for s in (-1, 1):
        tubo(p, [(s * 0.06, 1.41, 0), (s * 0.19, 1.41, 0), (s * 0.19, 1.45, 0)], 0.01, 'SteelGrayLight', 6, 0.02)
        with p.frame(s * 0.18, 1.224, 0, 0, 0, s * 2):
            macio(p, -0.095, -0.15, -0.06, 0.095, 0.13, 0.05, 'TrinitMid', 0.045, 0.02, 4, eixo='z')
            macio(p, -0.072, -0.07, 0.045, 0.072, 0.105, 0.058, 'ClothBlack', 0.03, 0.004, 3, 1, eixo='z')
            for q in range(5): cx(p, -0.066, -0.05 + q * 0.031, 0.055, 0.066, -0.037 + q * 0.031, 0.067, 'SteelGrayLight', 0, 'd')
            tor(p, [(0.02, 0.046), (0.018, 0.068), (0.008, 0.072)], 'EyeWhite', 10, (0, -0.108, 0), 'z')
            tubo(p, [(-0.05, 0.12, 0), (-0.05, 0.19, 0), (0.05, 0.19, 0), (0.05, 0.12, 0)], 0.009, 'SteelGrayLight', 6, 0.03, 2)
        tubo(p, spline([(s * 0.19, 1.08, 0.0), (s * 0.2, 0.9, 0.03), (s * 0.15, 0.66, 0.045), (s * 0.08, 0.62, 0.035), (s * 0.035, 0.74, 0.0)], 4), 0.009, 'ClothBlack', 6)


@cid('est_cartaz_filme', 0.98, 0.09, 1.38, 'cartaz de filme inventado, em moldura', onde='parede', solido=None, variantes=5)
@esmalta
def cartazFilme(p, rng, i):
    ceu, titulo, sub, letra = ((('VeilDeep', 'ClothNavy', 'AlienShell', 'LichPurple'), 'O MONSTRO DO MANGUE', 'ELE VEM COM A MARÉ', 'LightBladeGreen'), (('ClothPink', 'PlasterPeach', 'HotSpark', 'ClothOrange'), 'AMOR NA ILHA', 'UM VERÃO PARA DOIS', 'EyeWhite'), (('HullRed', 'ClothRed', 'JumpOrange', 'ClothOrange'), 'KUNG FU NO CAIS', 'SÓ SOBROU UM', 'Gold'), (('DeepBlack', 'DeepBlue', 'LabTeal', 'LumeTeal'), 'DISCO VOADOR', 'ELES GOSTAM DE COCO', 'Gold'), (('AlienShell', 'LichPurple', 'AlienSkin', 'ClothPink'), 'A NOIVA DO FAROL', 'NÃO APAGUE A LUZ', 'EyeWhite'))[i]
    for x0, y0, x1, y1 in ((-0.49, 0, 0.49, 0.055), (-0.49, 1.325, 0.49, 1.38), (-0.49, 0.03, -0.435, 1.35), (0.435, 0.03, 0.49, 1.35)): macio(p, x0, y0, 0, x1, y1, 0.05, 'BrassDark', 0.014, 0.01, 2, 1, eixo='z')
    for x, y in ((-0.4625, 0.0275), (0.4625, 0.0275), (-0.4625, 1.3525), (0.4625, 1.3525)): tor(p, [(0.02, 0.048), (0.016, 0.056), (0.004, 0.06)], 'Brass', 10, (x, y, 0), 'z')
    cx(p, -0.44, 0.05, 0.0, 0.44, 1.33, 0.02, 'ClothBlack', 0)
    alturas = (0.355, 0.56, 0.78, 1.0, 1.326)
    formas = [([(-0.434, a), (0.434, a), (0.434, b), (-0.434, b)], c) for a, b, c in zip(alturas, alturas[1:], ceu[::-1])]

    def forma(pts, cor, em='k'): formas.append(([(max(-0.434, min(0.434, x)), max(0.355, min(1.326, y))) for x, y in pts], cor, em))
    circ = lambda x, y, r, k=20, ry=None: [(x + math.cos(math.tau * q / k) * r, y + math.sin(math.tau * q / k) * (ry or r)) for q in range(k)]
    if i == 0:
        forma(circ(0.16, 1.06, 0.16, 24), 'PlasterCream'), forma(circ(0.11, 1.1, 0.03, 10), 'PlasterOchre'), forma(circ(0.21, 1.02, 0.022, 9), 'PlasterOchre')
        for x, h in ((-0.4, 0.5), (-0.33, 0.62), (0.32, 0.55), (0.41, 0.66)):
            forma([(x - 0.012, 0.36), (x + 0.012, 0.36), (x + 0.008, 0.36 + h), (x - 0.008, 0.36 + h)], 'DeepBlack')
            for q in range(4): forma([(x, 0.36 + h - q * 0.08), (x + 0.09, 0.4 + h - q * 0.08), (x + 0.02, 0.33 + h - q * 0.08)], 'PineDark'), forma([(x, 0.36 + h - q * 0.08), (x - 0.09, 0.4 + h - q * 0.08), (x - 0.02, 0.33 + h - q * 0.08)], 'PineDark')
        corpo = [(-0.31, 0.36), (-0.3, 0.6), (-0.24, 0.76), (-0.2, 0.92), (-0.13, 0.86), (-0.06, 0.9), (0.01, 0.86), (0.08, 0.92), (0.12, 0.76), (0.19, 0.6), (0.21, 0.36)]
        forma(corpo, 'PineMid'), forma([(x * 0.8 - 0.012, 0.36 + (y - 0.36) * 0.86) for x, y in corpo], 'PaintGreen')
        for x in (-0.13, 0.03): forma(circ(x, 0.7, 0.05, 12), 'Gold', 'g'), forma([(x - 0.012, 0.66), (x + 0.012, 0.66), (x + 0.012, 0.74), (x - 0.012, 0.74)], 'Black')
        forma([(-0.2, 0.6), (0.1, 0.6), (0.06, 0.52), (-0.05, 0.49), (-0.16, 0.52)], 'Black')
        for q in range(5): forma([(-0.18 + q * 0.055, 0.598), (-0.14 + q * 0.055, 0.598), (-0.16 + q * 0.055, 0.56)], 'EyeWhite')
        for s in (-1, 1):
            x = -0.05 + s * 0.27
            forma([(x - 0.05, 0.36), (x + 0.05, 0.36), (x + 0.06, 0.56), (x - 0.06, 0.56)], 'PineMid')
            for q in range(3): forma([(x - 0.06 + q * 0.04, 0.55), (x - 0.022 + q * 0.04, 0.55), (x - 0.04 + q * 0.04, 0.62)], 'EyeWhite')
        for q in range(2): forma([(-0.436, 0.42 - q * 0.05)] + [(-0.436 + 0.872 * k / 10, 0.43 - q * 0.05 + 0.014 * (k % 2)) for k in range(11)] + [(0.436, 0.36), (-0.436, 0.36)], ('DeepBlue', 'DeepBlack')[q])
    if i == 1:
        forma(circ(0, 0.8, 0.27, 28), 'Gold', 'g'), forma(circ(0, 0.8, 0.22, 26), 'HotSpark', 'g')
        for q in range(5): forma([(-0.436, 0.66 - q * 0.06), (0.436, 0.66 - q * 0.06), (0.436, 0.6 - q * 0.06), (-0.436, 0.6 - q * 0.06)], ('LumeTeal', 'LabTeal', 'AirlinerTeal', 'LabTeal', 'AirlinerTeal')[q])
        for q in range(5): forma([(-0.14 + 0.03 * q, 0.645 - q * 0.05), (0.14 - 0.03 * q, 0.645 - q * 0.05), (0.12 - 0.03 * q, 0.632 - q * 0.05), (-0.12 + 0.03 * q, 0.632 - q * 0.05)], 'Gold')
        for s in (-1, 1):
            x = s * 0.07
            forma([(x - 0.06, 0.36), (x + 0.06, 0.36), (x + 0.05, 0.6), (x + 0.02, 0.68), (x - 0.03, 0.68), (x - 0.055, 0.6)], 'ClothNavy'), forma(circ(x * 0.72, 0.745, 0.055, 16), 'ClothNavy')
        forma([(0.02, 0.8), (0.1, 0.8), (0.14, 0.62), (0.1, 0.55), (0.08, 0.7)], 'ClothNavy')
        for x0, s in ((-0.36, 1), (0.38, -1)):
            tronco = [(x0 + s * 0.12 * (k / 6) ** 2, 0.36 + 0.72 * k / 6) for k in range(7)]
            forma([(x - 0.018, y) for x, y in tronco] + [(x + 0.014, y) for x, y in tronco[::-1]], 'DeepBlack')
            tx, ty = tronco[-1]
            for a in (15, 60, 110, 160, 200, 340): forma([(tx, ty), (tx + math.cos(math.radians(a + 12)) * 0.1, ty + math.sin(math.radians(a + 12)) * 0.08 + 0.01), (tx + math.cos(math.radians(a - 8)) * 0.18, ty + math.sin(math.radians(a - 8)) * 0.13 - 0.04), (tx + math.cos(math.radians(a - 14)) * 0.09, ty + math.sin(math.radians(a - 14)) * 0.05 - 0.02)], 'DeepBlack')
    if i == 2:
        for q in range(12):
            a, b = math.radians(q * 30), math.radians(q * 30 + 13)
            forma([(0.0, 0.8), (max(-0.436, min(0.436, math.cos(a) * 0.62)), max(0.36, min(1.33, 0.8 + math.sin(a) * 0.62))), (max(-0.436, min(0.436, math.cos(b) * 0.62)), max(0.36, min(1.33, 0.8 + math.sin(b) * 0.62)))], 'HotSpark')
        forma(circ(0.02, 0.8, 0.22, 26), 'EyeWhite'), forma(circ(0.02, 0.8, 0.2, 26), 'Red')
        preto = lambda pts: forma(pts, 'Black')
        preto([(-0.13, 0.36), (-0.03, 0.36), (0.0, 0.6), (-0.1, 0.62)]), preto([(-0.1, 0.58), (0.03, 0.62), (0.34, 0.82), (0.31, 0.9), (0.0, 0.76), (-0.1, 0.72)]), forma([(0.3, 0.8), (0.4, 0.86), (0.38, 0.95), (0.3, 0.91)], 'PlasterCream')
        preto([(-0.16, 0.66), (0.0, 0.62), (-0.02, 0.92), (-0.2, 0.9)]), forma([(-0.155, 0.69), (-0.005, 0.66), (-0.007, 0.695), (-0.16, 0.725)], 'Gold')
        preto([(-0.18, 0.88), (-0.34, 0.78), (-0.31, 0.72), (-0.14, 0.8)]), preto([(-0.34, 0.77), (-0.36, 0.95), (-0.3, 0.95), (-0.3, 0.75)]), preto([(-0.05, 0.9), (0.12, 0.98), (0.14, 1.12), (0.08, 1.12), (0.06, 1.02), (-0.06, 0.96)])
        forma(circ(-0.1, 1.0, 0.075, 18), 'PlasterCream'), preto([(-0.18, 1.0), (-0.17, 1.075), (-0.1, 1.095), (-0.03, 1.07), (-0.025, 1.0), (-0.05, 1.03), (-0.15, 1.035)]), forma([(-0.178, 1.02), (-0.022, 1.02), (-0.024, 1.038), (-0.176, 1.038)], 'Red'), forma([(-0.17, 1.03), (-0.3, 1.07), (-0.27, 1.02)], 'Red')
        forma([(-0.436, 0.36), (0.436, 0.36), (0.436, 0.4), (-0.436, 0.4)], 'WoodDark')
    if i == 3:
        for q in range(22): x, y = rng.uniform(-0.41, 0.41), rng.uniform(0.8, 1.3); forma(circ(x, y, rng.uniform(0.004, 0.009), 5), 'EyeWhite', 'g')
        forma([(-0.1, 0.94), (0.1, 0.94), (0.3, 0.38), (-0.3, 0.38)], 'HotSpark', 'g'), forma([(-0.06, 0.94), (0.06, 0.94), (0.17, 0.38), (-0.17, 0.38)], 'Flash', 'g')
        forma(circ(0, 1.05, 0.13, 22), 'LumeCyan', 'g'), forma(circ(0, 1.04, 0.045, 14, 0.055), 'LeafMid')
        for x in (-0.02, 0.02): forma(circ(x, 1.045, 0.014, 8, 0.02), 'Black')
        forma(circ(0, 0.97, 0.33, 28, 0.075), 'SteelGrayDark'), forma(circ(0, 0.982, 0.32, 28, 0.06), 'SteelGrayLight'), forma(circ(0, 0.995, 0.2, 24, 0.032), 'WinterShade')
        for q in range(7): forma(circ(-0.27 + q * 0.09, 0.955 + 0.014 * abs(q - 3) - 0.012, 0.018, 9), ('Red', 'Gold')[q % 2], 'g')
        forma(circ(0.02, 0.62, 0.05, 14), 'WoodDark'), forma(circ(0.005, 0.63, 0.007, 6), 'Black'), forma(circ(0.03, 0.635, 0.007, 6), 'Black'), forma(circ(-0.06, 0.52, 0.04, 14), 'LeafMid')
        for x0, h in ((-0.33, 0.34), (0.34, 0.28)):
            forma([(x0 - 0.012, 0.38), (x0 + 0.014, 0.38), (x0 + 0.03, 0.38 + h), (x0 + 0.012, 0.38 + h)], 'DeepBlack')
            for a in (10, 55, 125, 170, 215, 325): forma([(x0 + 0.02, 0.38 + h), (x0 + 0.02 + math.cos(math.radians(a + 10)) * 0.07, 0.39 + h + math.sin(math.radians(a + 10)) * 0.06), (x0 + 0.02 + math.cos(math.radians(a)) * 0.13, 0.36 + h + math.sin(math.radians(a)) * 0.09)], 'DeepBlack')
        forma([(-0.436, 0.36), (0.436, 0.36), (0.436, 0.39), (0.2, 0.41), (-0.1, 0.4), (-0.436, 0.42)], 'DeepBlack')
    if i == 4:
        forma(circ(-0.24, 1.14, 0.09, 20), 'PlasterCream'), forma([(0.12, 1.06), (-0.436, 1.26), (-0.436, 0.98)], 'HotSpark', 'g'), forma([(0.2, 1.06), (0.436, 1.16), (0.436, 0.98)], 'HotSpark', 'g')
        for q in range(5): a, b = 0.075 - q * 0.007, 0.44 + q * 0.11; forma([(0.16 - a, b), (0.16 + a, b), (0.16 + a - 0.007, b + 0.11), (0.16 - a + 0.007, b + 0.11)], ('EyeWhite', 'Red')[q % 2])
        forma([(0.1, 0.99), (0.22, 0.99), (0.22, 1.015), (0.1, 1.015)], 'Black'), forma([(0.125, 1.015), (0.195, 1.015), (0.195, 1.09), (0.125, 1.09)], 'Gold', 'g'), forma([(0.11, 1.09), (0.21, 1.09), (0.16, 1.15)], 'Red')
        forma([(0.0, 0.36), (0.436, 0.36), (0.436, 0.42), (0.3, 0.47), (0.12, 0.46), (0.04, 0.41)], 'DeepBlack')
        vest = [(-0.36, 0.36), (-0.08, 0.36), (-0.14, 0.52), (-0.165, 0.68), (-0.13, 0.78), (-0.2, 0.83), (-0.27, 0.78), (-0.245, 0.68), (-0.29, 0.52)]
        forma([(-0.36, 0.38), (-0.4, 0.55), (-0.33, 0.78), (-0.25, 0.94), (-0.17, 0.95), (-0.13, 0.86), (-0.1, 0.7), (-0.12, 0.5)], 'WinterShade'), forma(vest, 'EyeWhite')
        for q in range(4): forma([(-0.34 + q * 0.07, 0.36), (-0.31 + q * 0.07, 0.36), (-0.235 + q * 0.022, 0.6)], 'WinterShade')
        forma(circ(-0.2, 0.875, 0.05, 16, 0.06), 'SkinDark'), forma([(-0.255, 0.87), (-0.25, 0.93), (-0.2, 0.95), (-0.15, 0.93), (-0.145, 0.87), (-0.17, 0.91), (-0.23, 0.91)], 'Black')
        for x in (-0.22, -0.18): forma(circ(x, 0.875, 0.007, 6), 'Black')
        forma([(-0.14, 0.76), (-0.02, 0.7), (-0.02, 0.68), (-0.16, 0.71)], 'SkinDark'), forma(circ(-0.01, 0.71, 0.03, 10), 'Red'), forma(circ(0.02, 0.73, 0.022, 9), 'ClothPink')
    arte(p, formas, 0.026)
    cx(p, -0.436, 0.054, 0.02, 0.436, 0.36, 0.0535, 'ClothBlack' if i != 1 else 'AirlinerTeal', 0)
    palavras = titulo.split(' ')
    meio = min(range(1, len(palavras)), key=lambda k: abs(len(' '.join(palavras[:k])) - len(' '.join(palavras[k:]))))
    for q, linha in enumerate((' '.join(palavras[:meio]), ' '.join(palavras[meio:]))): letreiro(p, linha, (0, 0.295 - q * 0.095, 0.055), 0.078, letra, em='k', largura=0.74, gordo=0.025)
    p.texto(sub, (0, 0.115, 0.055), 0.04, 'PlasterCream', largura=0.66)
    for q in range(2): cx(p, -0.3, 0.068 + q * 0.0085, 0.053, 0.3, 0.071 + q * 0.0085, 0.0545, 'ClothGray', 0)


@cid('est_gangorra', 0.56, 3.00, 1.12, 'gangorra de praça com pegadores e pneus de batente', fora=True, solido=[(-0.2, 0, -1.4, 0.2, 0.55, 1.4)], variantes=2)
@esmalta
def gangorra(p, rng, i):
    tabua, ferro_ = (('ClothRed', 'ClothBlue'), ('MechaYellow', 'PaintGreen'))[i]
    macio(p, -0.27, 0, -0.27, 0.27, 0.05, 0.27, 'Concrete', 0.06, 0.02, 3)
    for s in (-1, 1):
        for z in (-1, 1):
            tubo(p, [(s * 0.2, 0.04, z * 0.17), (s * 0.15, 0.52, 0)], 0.026, ferro_, 9)
            tor(p, [(0.05, 0.045), (0.045, 0.06)], 'SteelGrayDark', 10, (s * 0.2, 0, z * 0.17))
        tubo(p, [(s * 0.18, 0.24, -0.1), (s * 0.18, 0.24, 0.1)], 0.018, ferro_, 7)
        tor(p, [(0.05, s * 0.115), (0.05, s * 0.18), (0.03, s * 0.19)], ferro_, 14, (0, 0.52, 0), 'x')
        rebite(p, s * 0.19, 0.52, 0, 'x', 0.022, 'SteelGrayLight', s)
    tubo(p, [(-0.17, 0.52, 0), (0.17, 0.52, 0)], 0.024, 'SteelGrayLight', 10)
    with p.frame(0, 0.535, 0, 0, 11.5):
        for x in (-0.055, 0.055): cx(p, x - 0.05, 0.01, -1.46, x + 0.05, 0.058, 1.46, tabua, 0.012)
        for z in (-0.6, 0, 0.6): cx(p, -0.1, -0.012, z - 0.05, 0.1, 0.014, z + 0.05, 'SteelGrayDark', 0.004), rebites(p, [(x, 0.058, z) for x in (-0.055, 0.055)], 'y', 0.014)
        for s in (-1, 1):
            macio(p, -0.165, 0.055, s * 1.27 - 0.16, 0.165, 0.095, s * 1.27 + 0.16, ('MechaYellow', 'ClothRed')[i], 0.07, 0.014, 4)
            for x in (-0.09, 0, 0.09): rebite(p, x, 0.095, s * 1.27, 'y', 0.011)
            tubo(p, [(-0.075, 0.05, s * 1.0), (-0.075, 0.3, s * 1.0), (0.075, 0.3, s * 1.0), (0.075, 0.05, s * 1.0)], 0.016, 'SteelGrayLight', 8, 0.05)
            for g in (-1, 1): tubo(p, [(0.075 * g, 0.3, s * 1.0), (0.17 * g, 0.3, s * 1.0)], 0.016, 'SteelGrayLight', 8), tubo(p, [(0.09 * g, 0.3, s * 1.0), (0.18 * g, 0.3, s * 1.0)], 0.022, 'Rubber', 9)
            meia = [[(x, 0.012 - math.sin(math.radians(a)) * r, s * 1.2 + math.cos(math.radians(a)) * r) for x, r in ((-0.07, 0.17), (-0.05, 0.2), (0.05, 0.2), (0.07, 0.17), (0.06, 0.13), (-0.06, 0.13))] for a in range(0, 181, 20)]
            p.aneis(meia, 'Rubber', liso=True)


@cid('est_escorregador', 0.92, 3.62, 2.72, 'escorregador de foguete; sobe por -z, desce para +z', fora=True, solido=[(-0.4, 0, -1.75, 0.4, 0.5, -1.35), (-0.4, 0, -1.35, 0.4, 1.0, -1.0), (-0.4, 0, -1.0, 0.4, 1.5, -0.3), (-0.4, 0.0, -0.3, 0.4, 0.95, 0.6), (-0.4, 0, 0.6, 0.4, 0.4, 1.7)], centra='')
@esmalta
def escorregador(p, rng, i):
    for s in (-1, 1):
        ripa(p, (s * 0.34, 0.03, -1.72), (s * 0.34, 1.52, -0.98), 0.035, 0.1, 'ClothBlue', 0.01)
        tubo(p, [(s * 0.39, 0.5, -1.5), (s * 0.39, 0.78, -1.56), (s * 0.39, 2.16, -0.92), (s * 0.39, 2.16, -0.36), (s * 0.39, 1.5, -0.3)], 0.021, 'MechaYellow', 9, 0.12, 4)
        tubo(p, [(s * 0.39, 1.84, -1.07), (s * 0.39, 1.84, -0.33)], 0.015, 'MechaYellow', 8)
        tubo(p, [(s * 0.35, 1.0, -1.24), (s * 0.39, 1.3, -1.32)], 0.014, 'MechaYellow', 7)
        for z in (-0.95, -0.33):
            tubo(p, [(s * 0.36, 0, z), (s * 0.36, 1.5, z)], 0.032, 'ClothBlue', 10)
            tor(p, [(0.075, 0), (0.07, 0.03), (0.036, 0.045)], 'Concrete', 12, (s * 0.36, 0, z))
        ripa(p, (s * 0.36, 0.25, -0.93), (s * 0.36, 1.38, -0.35), 0.02, 0.035, 'ClothBlue', 0.005)
        tubo(p, [(s * 0.36, 1.48, -0.95), (s * 0.36, 1.48, -0.3)], 0.025, 'ClothBlue', 9)
        tubo(p, [(s * 0.32, 0, 1.5), (s * 0.32, 0.25, 1.46)], 0.026, 'ClothBlue', 9), tor(p, [(0.06, 0), (0.055, 0.025)], 'Concrete', 12, (s * 0.32, 0, 1.5))
        tubo(p, [(s * 0.32, 0, 0.55), (s * 0.32, 0.9, 0.55)], 0.026, 'ClothBlue', 9), tor(p, [(0.06, 0), (0.055, 0.025)], 'Concrete', 12, (s * 0.32, 0, 0.55))
    for z in (-0.95, -0.33): tubo(p, [(-0.36, 0.72, z), (0.36, 0.72, z)], 0.018, 'ClothBlue', 8)
    for z in (0.55, 1.5): tubo(p, [(-0.32, 0.16, z), (0.32, 0.16, z)], 0.018, 'ClothBlue', 8)
    for q in range(6):
        t = (q + 0.8) / 6.6
        y, z = 0.03 + 1.49 * t, -1.72 + 0.74 * t
        cx(p, -0.325, y - 0.018, z - 0.075, 0.325, y + 0.018, z + 0.075, 'ClothRed', 0.008)
        for k in range(3): cx(p, -0.28, y + 0.017, z - 0.052 + k * 0.045, 0.28, y + 0.024, z - 0.036 + k * 0.045, 'SteelGrayLight', 0, 'd')
    macio(p, -0.39, 1.49, -1.0, 0.39, 1.535, -0.28, 'ClothRed', 0.03, 0.012, 2)
    caminho = spline([(1.545, -0.42, 0), (1.54, -0.26, 0), (1.36, 0.02, 0), (1.0, 0.45, 0), (0.72, 0.78, 0), (0.42, 1.14, 0), (0.27, 1.42, 0), (0.23, 1.66, 0), (0.235, 1.78, 0)], 3)
    corte = ((-0.375, 0.13), (-0.355, 0.15), (-0.335, 0.13), (-0.32, 0.02), (-0.28, 0.0), (0.0, -0.004), (0.28, 0.0), (0.32, 0.02), (0.335, 0.13), (0.355, 0.15), (0.375, 0.13))
    grade = []
    for k, q in enumerate(caminho):
        a, b = caminho[max(0, k - 1)], caminho[min(len(caminho) - 1, k + 1)]
        d = (b - a).normalized()
        grade.append([(u, q.x + v * d.y, q.y - v * d.x) for u, v in corte])
    pele(p, grade, lambda a, j: 'MechaYellow' if j in (0, 1, 2, 7, 8, 9) else 'SteelGrayLight', 0.022)
    for s in (-1, 1): tubo(p, [(s * 0.39, 2.16, -0.64), (s * 0.24, 2.4, -0.64), (0, 2.46, -0.64)], 0.018, 'MechaYellow', 8, 0.08)
    with p.frame(0, 2.44, -0.64):
        tor(p, [(0.06, -0.02), (0.075, 0.02), (0.072, 0.11), (0.045, 0.2), (0.012, 0.26), (0.003, 0.28)], lambda k, q: 'ClothRed' if k > 2 or k == 0 else 'EyeWhite', 14)
        for q in range(3):
            with p.frame(0, 0, 0, 120 * q): p.prisma([(0.06, 0.0), (0.14, -0.05), (0.14, 0.0), (0.066, 0.1)], 'z', -0.007, 0.007, 'ClothBlue')
        tor(p, [(0.022, 0.068), (0.018, 0.078)], 'ClothBlue', 10, (0, 0.07, 0), 'z')


@cid('est_balanco', 2.77, 1.58, 2.26, 'balanço de dois lugares, de corrente e assento de borracha', fora=True, solido=[(-1.3, 0, -0.75, -1.15, 2.2, 0.75), (1.15, 0, -0.75, 1.3, 2.2, 0.75)], centra='')
@esmalta
def balanco(p, rng, i):
    for s in (-1, 1):
        for z in (-1, 1):
            tubo(p, [(s * 1.29, 0, z * 0.7), (s * 1.17, 2.16, z * 0.03)], 0.036, 'ClothRed', 11)
            tor(p, [(0.09, 0), (0.085, 0.035), (0.045, 0.05)], 'Concrete', 12, (s * 1.29, 0, z * 0.7))
            for y in (0.55, 0.63): tor(p, [(0.041, y), (0.041, y + 0.04)], 'EyeWhite', 11, (s * (1.29 - 0.0555 * y), 0, z * (0.7 - 0.31 * y)))
        tubo(p, [(s * 1.236, 0.95, -0.405), (s * 1.236, 0.95, 0.405)], 0.024, 'ClothRed', 9)
        for z in (-1, 1): tor(p, [(0.046, -0.03), (0.046, 0.03)], 'SteelGrayDark', 10, (s * 1.236, 0.95, z * 0.405), 'z', em='d')
        tor(p, [(0.07, s * 1.1), (0.075, s * 1.13), (0.075, s * 1.24), (0.05, s * 1.26)], 'ClothBlue', 14, (0, 2.17, 0), 'x')
    tubo(p, [(-1.2, 2.17, 0), (1.2, 2.17, 0)], 0.042, 'ClothRed', 12)
    for x, t, cor in ((-0.55, 0.16, 'MechaYellow'), (0.55, -0.07, 'ClothBlue')):
        for s in (-1, 1):
            u = x + s * 0.2
            tor(p, [(0.05, -0.022), (0.05, 0.022)], 'SteelGrayDark', 12, (u, 2.17, 0), 'x')
            aro(p, (u, 2.105, 0), 0.022, 0.007, 'SteelGrayLight', 'z', 10, 5)
            corrente_(p, (u, 2.09, 0.002), (u, 0.56, t), 0.13, 0.0075)
            tubo(p, [(u, 2.09, 0.002), (u, 0.56, t)], 0.0035, 'SteelGrayDark', 3)
            tubo(p, [(u, 0.57, t), (u, 0.5, t - 0.07)], 0.006, 'SteelGrayLight', 5), tubo(p, [(u, 0.57, t), (u, 0.5, t + 0.07)], 0.006, 'SteelGrayLight', 5)
            tubo(p, [(u, 1.05 + 0.0, t * 0.7), (u, 1.32, t * 0.52)], 0.016, cor, 8)
        pele(p, [[(x + 0.24 * f, 0.5 - 0.06 * (1 - f * f), t + z) for z in (-0.105, -0.09, 0, 0.09, 0.105)] for f in (-1, -0.85, -0.5, 0, 0.5, 0.85, 1)], lambda a, j: 'Rubber' if j in (0, 3) else cor, 0.022)


@cid('est_gira_gira', 2.32, 2.32, 1.08, 'gira-gira colorido com volante no meio', fora=True, solido=[(-1.0, 0, -1.0, 1.0, 0.26, 1.0), (-0.08, 0.26, -0.08, 0.08, 1.0, 0.08)], centra='', fundo=True)
@esmalta
def giraGira(p, rng, i):
    tor(p, [(0.42, 0), (0.42, 0.05), (0.2, 0.08), (0.2, 0.14), (1.08, 0.17), (1.145, 0.18), (1.155, 0.205), (1.145, 0.235), (1.1, 0.24)], 'SteelGrayDark', 36)
    aro(p, (0, 0.208, 0), 1.148, 0.018, 'MechaYellow', 'y', 40, 7)
    cores = ('ClothRed', 'MechaYellow', 'ClothBlue')
    for q in range(6):
        a0, a1 = math.radians(q * 60 + 1.4), math.radians(q * 60 + 58.6)
        pts = [(math.cos(a0) * 0.17, math.sin(a0) * 0.17)] + [(math.cos(a0 + (a1 - a0) * k / 6) * 1.07, math.sin(a0 + (a1 - a0) * k / 6) * 1.07) for k in range(7)] + [(math.cos(a1) * 0.17, math.sin(a1) * 0.17)]
        p.prisma(pts, 'y', 0.236, 0.262, cores[q % 3])
        for k in range(3):
            for m in range(k + 2):
                a = a0 + (a1 - a0) * (m + 0.75) / (k + 2.5)
                r = 0.42 + k * 0.23
                with p.frame(math.cos(a) * r, 0.262, math.sin(a) * r, 45 * (m % 2) + 20 * k): cx(p, -0.03, 0, -0.009, 0.03, 0.005, 0.009, 'SteelGrayLight', 0, 'd')
        a = math.radians(q * 60)
        c, s = math.cos(a), math.sin(a)
        tubo(p, [(c * 1.02, 0.25, s * 1.02), (c * 1.04, 0.9, s * 1.04), (c * 0.86, 0.96, s * 0.86), (c * 0.2, 0.68, s * 0.2), (c * 0.05, 0.66, s * 0.05)], 0.021, 'EyeWhite', 9, 0.14, 4)
        tor(p, [(0.05, 0.25), (0.045, 0.275)], 'SteelGrayDark', 10, (c * 1.02, 0, s * 1.02))
        tubo(p, [(c * 1.027, 0.5, s * 1.027), (c * 1.035, 0.74, s * 1.035)], 0.03, cores[q % 3], 9)
        b = math.radians(q * 60 + 30)
        if q % 2 == 0:
            with p.frame(math.cos(b) * 0.68, 0.26, math.sin(b) * 0.68, 90 - math.degrees(b)):
                macio(p, -0.26, 0.17, -0.11, 0.26, 0.21, 0.11, 'WoodLight', 0.05, 0.012, 3)
                for x in (-0.18, 0.18): tubo(p, [(x, 0, 0.0), (x, 0.18, 0)], 0.022, 'SteelGrayDark', 8)
    tor(p, [(0.1, 0.25), (0.09, 0.3), (0.055, 0.34), (0.05, 0.88), (0.075, 0.9), (0.075, 0.95), (0.03, 0.98)], 'ClothRed', 16)
    aro(p, (0, 0.98, 0), 0.24, 0.019, 'MechaYellow', 'y', 26, 8)
    for q in range(3): tubo(p, [(0, 0.95, 0), (math.cos(q * 2.094) * 0.24, 0.98, math.sin(q * 2.094) * 0.24)], 0.014, 'SteelGrayLight', 7)
    bolha(p, (0, 0.99, 0), 0.05, 'ClothBlue', 14, 8)


penas = ('ClothRed', 'MechaYellow', 'ClothBlue', 'PaintGreen')


def arara(p, corpo='Red', asa='SlimeDark', meio='BlossomYellow'):
    fm.livre(p)
    tronco_ = fm.seccoes([((0, -0.045, -0.085), 0.022, 0.018), ((0, 0.02, -0.05), 0.05, 0.045, 0.05), ((0, 0.12, -0.005), 0.078, 0.07, 0.08), ((0, 0.21, 0.015), 0.074, 0.066, 0.07), ((0, 0.285, 0.015), 0.055, 0.052, 0.054), ((0, 0.34, 0.025), 0.056, 0.056, 0.05)], 2)
    fm.pele(p, tronco_, corpo, 14)
    fm.plumagem(p, tronco_, 0.2, 0.95, 9, (8, 13), 0, 360, (0.055, 0.04), (0.042, 0.03), lambda f, q: corpo if (f + q) % 4 else {'Red': 'HullRed', 'PaintGreen': 'LeafMid', 'LeafMid': 'JungleGrass'}.get(corpo, corpo), 0.12, True)
    fm.pele(p, fm.seccoes([((0, 0.33, -0.045), 0.03, 0.03), ((0, 0.355, -0.01), 0.052, 0.054), ((0, 0.362, 0.04), 0.053, 0.052), ((0, 0.352, 0.082), 0.038, 0.04)], 2), corpo, 14)
    for s in (-1, 1):
        with p.frame(s * 0.044, 0.352, 0.052, s * 58):
            p.torno([(0.032, -0.012), (0.03, 0.004), (0.02, 0.01)], 'EyeWhite', 12, eixo='z')
            for q in range(3): p.cano([(-0.02, -0.004 - q * 0.007, 0.009), (0.018, -0.006 - q * 0.007, 0.009)], 0.0012, 'EyeBlack', 3, em='d')
        fm.olho(p, (s * 0.051, 0.368, 0.055), 0.009, s, 'BlossomYellow')
        asaS = fm.seccoes([((s * 0.058, 0.265, 0.02), 0.018, 0.022), ((s * 0.083, 0.21, 0.0), 0.02, 0.048), ((s * 0.084, 0.11, -0.03), 0.017, 0.05), ((s * 0.06, 0.0, -0.075), 0.01, 0.03), ((s * 0.035, -0.09, -0.115), 0.004, 0.008)], 2)
        fm.pele(p, asaS, asa, 10)
        a0, a1 = (92, 268) if s > 0 else (88, -88)
        for f, (t, comp, larg, cs) in enumerate(((0.55, 0.2, 0.036, (asa, 'SlimeDark')), (0.42, 0.15, 0.038, (asa, 'SlimeLight')), (0.27, 0.09, 0.036, ('LeafMid', 'JungleGrass')), (0.16, 0.075, 0.034, (meio, meio)), (0.04, 0.065, 0.032, (corpo, corpo)))): fm.plumagem(p, asaS, t, t, 1, 5, a0, a1, comp, larg, cs, 0.08, f > 1, True)
        p.cano([(s * 0.032, 0.05, 0.0), (s * 0.034, 0.012, 0.012), (s * 0.034, -0.004, 0.014)], [0.016, 0.011, 0.009], 'SteelGrayDark', 7)
        for d in (-1, 1): p.cano([(s * 0.034 + d * 0.006, 0.002, 0.014), (s * 0.034 + d * 0.011, 0.004, 0.036), (s * 0.034 + d * 0.012, -0.016, 0.042), (s * 0.034 + d * 0.012, -0.03, 0.032)], [0.007, 0.0075, 0.006, 0.002], 'SteelGrayDark', 6)
    fm.pele(p, fm.seccoes([((0, 0.362, 0.078), 0.026, 0.026, 0.02), ((0, 0.358, 0.108), 0.022, 0.024, 0.014), ((0, 0.33, 0.13), 0.013, 0.014), ((0, 0.295, 0.128), 0.002, 0.003)], 3), 'EyeWhite' if corpo == 'Red' else 'EyeBlack', 10)
    fm.pele(p, fm.seccoes([((0, 0.328, 0.078), 0.018, 0.01, 0.014), ((0, 0.318, 0.1), 0.012, 0.007, 0.009), ((0, 0.317, 0.112), 0.002, 0.002)], 2), 'EyeBlack', 8)
    for q, c in enumerate((asa, corpo, 'SlimeLight', corpo, asa, corpo, meio)):
        x = (q - 3) * 0.013
        fm.pena(p, (x * 0.8, 0.01, -0.07), (x * 1.7, -0.36 + 0.05 * abs(q - 3), -0.19 + 0.004 * abs(q - 3)), 0.034, c, lado=(1, 0, 0), curva=-0.012, cor2=asa)


@cid('est_papagaio', 0.80, 0.47, 1.87, 'papagaio no poleiro, olhando para +z', solido=[(-0.12, 0, -0.12, 0.12, 1.8, 0.12)])
def papagaio(p, rng, i):
    fm.livre(p)
    p.torno([(0.235, 0), (0.235, 0.022), (0.215, 0.04), (0.1, 0.055), (0.06, 0.085), (0.05, 0.14), (0.034, 0.17)], 'WoodDark', 20)
    p.torno([(0.032, 0.15), (0.027, 0.5), (0.04, 0.52), (0.045, 0.545), (0.04, 0.57), (0.026, 0.6), (0.023, 1.34), (0.036, 1.36), (0.036, 1.42), (0.02, 1.44)], lambda a, q: 'AgedGold' if a in (2, 3) else 'WoodLight', 12)
    galho = [(-0.38, 1.405, 0.0), (-0.2, 1.4, 0.008), (0.0, 1.402, 0.0), (0.2, 1.397, -0.008), (0.38, 1.4, 0.0)]
    p.cano(galho, [0.022, 0.024, 0.026, 0.024, 0.02], 'BarkLight', 10)
    p.cano([(0.17, 1.4, 0), (0.21, 1.44, 0.05), (0.215, 1.46, 0.085)], [0.013, 0.01, 0.007], 'BarkLight', 6)
    for s in (-1, 1):
        for q in range(3): p.torno([(0.024, -0.004), (0.0275, 0), (0.024, 0.004)], 'Rope', 10, (s * (0.12 + 0.012 * q), 1.4, 0), 'x', em='d')
        p.cano([(s * 0.33, 1.41, 0), (s * 0.33, 1.43, 0.045), (s * 0.33, 1.415, 0.075)], 0.006, 'SteelGrayDark', 6)
        p.torno([(0.03, 1.375), (0.048, 1.385), (0.058, 1.43), (0.062, 1.432), (0.054, 1.43), (0.045, 1.405)], 'SteelGrayLight', 16, (s * 0.33, 0, 0.125))
        p.torno([(0.046, 1.408), (0.03, 1.42), (0.008, 1.424)], 'BarkDark' if s > 0 else 'WaterShallow', 12, (s * 0.33, 0, 0.125), tampas=(False, True))
    for q in range(7): p.bola((0.33 + 0.02 * math.cos(q * 2.4) * math.sqrt(q) * 0.7, 1.424, 0.125 + 0.02 * math.sin(q * 2.4) * math.sqrt(q) * 0.7), (0.008, 0.005, 0.005), ('Hay', 'EyeBlack')[q % 2], 0, em='d')
    p.cano([(0.09, 1.38, 0), (0.095, 1.24, 0.0), (0.05, 1.12, 0.035), (0.026, 1.05, 0.02)], 0.0045, 'SteelGrayLight', 5, 0.05, em='d')
    p.torno([(0.032, 1.03), (0.036, 1.045), (0.032, 1.06)], 'SteelGrayLight', 12, em='d')
    with p.frame(0.02, 1.436, 0, 14): arara(p, 'LeafMid', 'SlimeDark', 'BlossomYellow')


@cid('est_rede', 3.14, 1.16, 1.56, 'rede de descanso entre dois ganchos; estica em x', variantes=3, solido=[(-1.0, 0.0, -0.4, 1.0, 0.75, 0.4)], centra='', fundo=True)
def rede(p, rng, i):
    redeDescanso(p, *(('ClothRed', 'PlasterCream', 'ClothOrange'), ('LabTeal', 'EyeWhite', 'ClothNavy'), ('ClothOrange', 'PlasterOchre', 'ClothRed'))[i], 1.42, 1.42, 0.5)
    arcoPe = spline([(-1.5, 1.52, 0), (-1.43, 1.1, 0), (-1.16, 0.52, 0), (-0.7, 0.2, 0), (0, 0.11, 0), (0.7, 0.2, 0), (1.16, 0.52, 0), (1.43, 1.1, 0), (1.5, 1.52, 0)], 3)
    p.aneis([[(q.x + d.y * u, q.y - d.x * u, w) for u, w in ((-0.045, -0.03), (-0.045, 0.03), (0.045, 0.03), (0.045, -0.03))] for q, d in ((q, (arcoPe[min(k + 1, len(arcoPe) - 1)] - arcoPe[max(k - 1, 0)]).normalized()) for k, q in enumerate(arcoPe))], 'WoodLight')
    for x in (-0.72, 0.72):
        macio(p, x - 0.05, 0.0, -0.52, x + 0.05, 0.1, 0.52, 'WoodDark', 0.02, 0.014, 2)
        cx(p, x - 0.04, 0.08, -0.05, x + 0.04, 0.2, 0.05, 'WoodDark', 0.006)
        for s in (-1, 1): ripa(p, (x, 0.08, s * 0.4), (x * 1.12, 0.27, s * 0.03), 0.045, 0.04, 'WoodDark', 0.007), rebite(p, x, 0.1, s * 0.46, 'y', 0.016)
    for s in (-1, 1): rebites(p, [(s * 1.475, 1.42, z) for z in (0.03,)], 'z', 0.02)


@cid('est_forno_barro', 1.90, 1.96, 2.78, 'forno de barro aceso com chaminé; boca em +z', luz=(0, 1.15, 0.9), frente=0.8, fora=True, solido=[(-0.85, 0, -0.85, 0.85, 1.75, 0.8)], centra='')
def fornoBarro(p, rng, i):
    cx(p, -0.8, 0, -0.82, 0.8, 0.8, 0.74, 'CastleStoneDark', 0)
    for g, larg, fundo in ((0, 1.6, 0.74), (180, 1.6, 0.82), (90, 1.56, 0.8), (-90, 1.56, 0.8)):
        with p.frame(0, 0, 0 if g in (0, 180) else -0.04, g):
            for q in range(4):
                u = -larg / 2 - 0.02
                while u < larg / 2 - 0.02:
                    w = min(rng.uniform(0.24, 0.4), larg / 2 + 0.02 - u)
                    if larg / 2 + 0.02 - u - w < 0.12: w = larg / 2 + 0.02 - u
                    meio_, y = u + w / 2, 0.0 + q * 0.2
                    if not (g == 0 and abs(meio_) < 0.36 and q < 3): macio(p, u + 0.008, y + (0.0 if q == 0 else 0.006), fundo - 0.04, u + w - 0.008, y + 0.19, fundo + rng.uniform(0.025, 0.05), rng.choice(('CastleStoneLight', 'StoneBlock', 'StoneDust', 'Scree')), 0.03, 0.018, 2, 1, eixo='z')
                    u += w
    cx(p, -0.34, 0.0, 0.5, 0.34, 0.6, 0.745, 'ClothBlack', 0), macio(p, -0.44, 0.58, 0.7, 0.44, 0.7, 0.8, 'WoodDark', 0.02, 0.015, 2)
    for q, (x, y) in enumerate(((-0.24, 0.07), (-0.09, 0.07), (0.07, 0.07), (0.23, 0.07), (-0.16, 0.2), (0.0, 0.2), (0.15, 0.2), (-0.08, 0.33), (0.08, 0.33))):
        r = rng.uniform(0.058, 0.07)
        p.k.tube((x, y, 0.6), (x, y, 0.8 + rng.uniform(-0.02, 0.05)), r, r * 0.95, 10, 'BarkLight', (False, False), True), tor(p, [(r * 0.93, 0.79), (r * 0.5, 0.835 + 0.0), (0.004, 0.836)], 'LogEnd', 10, (x, y, 0), 'z')
    macio(p, -0.9, 0.79, -0.92, 0.9, 0.88, 0.94, 'Brick', 0.04, 0.02, 3)
    n = 28
    domo = [(0.77, 0.87), (0.79, 1.0), (0.77, 1.2), (0.68, 1.42), (0.52, 1.6), (0.3, 1.72), (0.02, 1.76)]
    p.aneis([[(math.cos(math.tau * q / n) * r * (1 + 0.014 * math.sin(q * 1.7 + k)), y + 0.008 * math.sin(q * 2.3 + k), -0.1 + math.sin(math.tau * q / n) * r * (1 + 0.014 * math.cos(q * 1.3 + k))) for q in range(n)] for k, (r, y) in enumerate(domo)], 'Clay', liso=True)
    for k, (a, b) in enumerate((((0.5, 1.35), (0.62, 1.12)), ((2.2, 1.4), (2.35, 1.18)), ((4.1, 1.5), (4.3, 1.22)))): tubo(p, [(math.cos(t) * r, y, -0.1 + math.sin(t) * r) for t, y, r in ((a[0], a[1], 0.725), ((a[0] + b[0]) / 2 + 0.05, (a[1] + b[1]) / 2, 0.772), (b[0], b[1], 0.79))], 0.006, 'BarkDark', 4, em='d')
    arco_ = lambda r, e, k=12: [(math.cos(math.pi * q / k) * r * e, 0.88 + math.sin(math.pi * q / k) * 0.42 * r / 0.33) for q in range(k + 1)]
    fora_, dentro = arco_(0.42, 1.0), arco_(0.3, 1.0)
    for q in range(12):
        a, b, c, d = fora_[q], fora_[q + 1], dentro[q + 1], dentro[q]
        folga = lambda u, v, t: (u[0] + (v[0] - u[0]) * t, u[1] + (v[1] - u[1]) * t)
        p.prisma([folga(a, b, 0.05), folga(a, b, 0.95), folga(c, d, 0.05), folga(c, d, 0.95)], 'z', 0.45, 0.8 + 0.012 * (q % 2), ('Brick', 'TimberRed')[q % 2])
    p.prisma([(0.31, 0.87)] + [(x * 1.02, y) for x, y in dentro] + [(-0.31, 0.87)], 'z', 0.5, 0.62, 'Soot')
    for q in range(5):
        x, h = -0.18 + q * 0.09, (0.12, 0.2, 0.25, 0.19, 0.11)[q]
        tor(p, [(0.02, 0.0), (0.045, h * 0.25), (0.03, h * 0.6), (0.003, h)], ('Fire', 'HotSpark', 'Flash', 'HotSpark', 'Fire')[q], 8, (x, 0.9, 0.66 - 0.02 * (q % 2)), em='g')
    for x, g in ((-0.09, 14), (0.08, -20)):
        with p.frame(x, 0.905, 0.68, g): p.k.tube((-0.13, 0, 0), (0.13, 0, 0), 0.03, 0.027, 8, 'Soot', (True, True), True)
    tor(p, [(0.21, 1.42), (0.2, 1.7), (0.17, 1.78), (0.16, 2.5), (0.21, 2.53), (0.22, 2.6), (0.21, 2.66), (0.13, 2.66), (0.12, 2.5)], lambda k, q: ('Brick', 'TimberRed')[(q + k) % 2] if k in (4, 5) else 'Clay', 18, (0, 0, -0.5))
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        ripa(p, (math.cos(a) * 0.16, 2.64, -0.5 + math.sin(a) * 0.16), (math.cos(a) * 0.16, 2.74, -0.5 + math.sin(a) * 0.16), 0.04, 0.04, 'Brick', 0)
    macio(p, -0.23, 2.73, -0.73, 0.23, 2.77, -0.27, 'CastleStone', 0.03, 0.01, 2)
    tubo(p, [(0.6, 0.9, 0.9), (0.74, 2.0, 0.62)], 0.017, 'WoodLight', 7), pele(p, [[(0.74 + u * 0.13 * w, 2.0 + v, 0.62 - v * 0.24) for u in (-1, 0, 1)] for v, w in ((-0.02, 0.5), (0.05, 1), (0.25, 1), (0.31, 0.6))], 'PlankLight', 0.014)


@cid('est_galo_sucata', 1.08, 2.83, 2.55, 'escultura de galo feita de sucata', fora=True, solido=[(-0.5, 0, -0.7, 0.5, 2.0, 0.7)])
def galoSucata(p, rng, i):
    fm.livre(p)
    p.torno([(0.54, 0), (0.54, 0.05), (0.5, 0.07), (0.5, 0.2), (0.47, 0.235), (0.43, 0.24)], lambda a, q: 'Concrete' if a > 1 else 'ConcreteDark', 24)
    fm.chanfrado(p, -0.13, 0.085, 0.46, 0.13, 0.175, 0.508, 'AgedGold', 0.006)
    for s in (-1, 1): fm.rebite(p, (s * 0.11, 0.13, 0.507), 0.009, 'BrassDark')
    corpo = fm.seccoes([((0, 1.62, -0.74), 0.05, 0.08, 0.08), ((0, 1.44, -0.56), 0.17, 0.17, 0.2), ((0, 1.3, -0.28), 0.29, 0.26, 0.32), ((0, 1.27, 0.02), 0.33, 0.27, 0.37), ((0, 1.36, 0.28), 0.29, 0.25, 0.34), ((0, 1.56, 0.45), 0.205, 0.2, 0.24), ((0, 1.8, 0.52), 0.14, 0.15, 0.15), ((0, 2.02, 0.55), 0.105, 0.115, 0.11), ((0, 2.16, 0.6), 0.09, 0.09, 0.09)], 2)
    fm.pele(p, corpo, lambda a, q: ('Rust', 'TimberRedDark')[(a + q) % 5 == 0], 16)
    fm.plumagem(p, corpo, 0.1, 0.58, 7, (7, 13), 188, 352, (0.2, 0.17), (0.15, 0.13), lambda f, q: ('VerdigrisDark', 'Rust', 'TimberRedDark', 'DeepBlue')[(f * 3 + q * 2) % 4], 0.12, True)
    fm.plumagem(p, corpo, 0.12, 0.46, 5, (5, 8), 25, 155, 0.3, 0.12, lambda f, q: ('BrassDark', 'CopperWorn', 'AgedGold')[(f + q * 2) % 3], 0.13)
    fm.plumagem(p, corpo, 0.55, 0.96, 9, (17, 11), 0, 360, (0.36, 0.17), (0.105, 0.07), lambda f, q: (('Rust', 'CopperWorn'), ('CopperWorn', 'BruteLight'), ('BruteLight', 'AgedGold'), ('AgedGold', 'Gold'))[min(3, f * 4 // 9)][q % 2], 0.1)
    for s in (-1, 1):
        asa = fm.seccoes([((s * 0.27, 1.5, 0.3), 0.05, 0.08, 0.1), ((s * 0.345, 1.42, 0.14), 0.065, 0.15, 0.19), ((s * 0.36, 1.35, -0.12), 0.055, 0.16, 0.2), ((s * 0.31, 1.31, -0.38), 0.04, 0.12, 0.14), ((s * 0.24, 1.33, -0.55), 0.02, 0.05, 0.05)], 2)
        fm.pele(p, asa, 'TimberRedDark', 12)
        a0, a1 = (100, 262) if s > 0 else (80, -82)
        fm.plumagem(p, asa, 0.62, 0.42, 1, 5, a0 + (a1 - a0) * 0.42, a1, 0.62, 0.13, ('DeepBlue', 'VerdigrisDark'), 0.05, frente=True)
        fm.plumagem(p, asa, 0.56, 0.5, 1, 5, a0 + (a1 - a0) * 0.2, a1, 0.42, 0.135, ('Rust', 'CopperWorn'), 0.09, frente=True)
        fm.plumagem(p, asa, 0.42, 0.4, 1, 6, a0, a1, 0.27, 0.125, ('BossReserved07', 'Verdigris'), 0.12, True, True)
        fm.plumagem(p, asa, 0.26, 0.2, 1, 6, a0, a1, 0.23, 0.125, ('Verdigris', 'VerdigrisDark'), 0.13, True, True)
        fm.plumagem(p, asa, 0.1, 0.02, 2, 6, a0, a1, 0.22, 0.12, ('CopperWorn', 'Rust'), 0.13, True, True)
        coxa = fm.seccoes([((s * 0.16, 1.2, 0.04), 0.15, 0.17, 0.17), ((s * 0.17, 0.98, 0.07), 0.12, 0.13, 0.14), ((s * 0.165, 0.8, 0.03), 0.062, 0.065, 0.065)], 2)
        fm.pele(p, coxa, 'Rust', 12)
        fm.plumagem(p, coxa, 0.35, 0.95, 4, (9, 6), 0, 360, (0.17, 0.13), (0.12, 0.08), lambda f, q: ('Rust', 'TimberRedDark', 'CopperWorn')[(f + q) % 3], 0.14, True, True)
        x, z = s * 0.17, 0.08
        p.cano([(s * 0.165, 0.84, 0.03), (s * 0.165, 0.74, 0.0), (x, 0.5, 0.03), (x, 0.27, z)], [0.045, 0.05, 0.038, 0.042], 'BrassDark', 10)
        for q in range(8):
            t = q / 8
            c = Vector((s * 0.165, 0.72, 0.004)).lerp(Vector((x, 0.32, z - 0.008)), t)
            p.torno([(0.041, -0.018), (0.053, -0.01), (0.053, 0.008), (0.041, 0.016)], ('AgedGold', 'BrassDark')[q % 2], 10, tuple(c), em='d')
        p.cano([(x, 0.42, 0.03), (x - s * 0.02, 0.43, -0.06), (x - s * 0.02, 0.5, -0.12)], [0.026, 0.018, 0.003], 'AgedGold', 7)
        garra(p, x, 0.235, z, 0.27, 'BrassDark', 'SteelGrayDark')
        fm.olho(p, (s * 0.082, 2.2, 0.655), 0.03, s, 'Gold', aro='HullRed')
        fm.pele(p, fm.seccoes([((s * 0.045, 2.12, 0.71), 0.022, 0.03), ((s * 0.052, 2.04, 0.735), 0.028, 0.055), ((s * 0.05, 1.95, 0.74), 0.03, 0.06), ((s * 0.045, 1.89, 0.735), 0.01, 0.02)], 2), 'Red', 10)
        fm.escama(p, (s * 0.09, 2.16, 0.6), (s, 0, 0), (0, -1, -0.15), 0.1, 0.06, 'EyeWhite', 0.05, True)
    fm.pele(p, fm.seccoes([((0, 2.13, 0.52), 0.07, 0.08), ((0, 2.19, 0.6), 0.092, 0.1), ((0, 2.19, 0.7), 0.078, 0.082), ((0, 2.175, 0.77), 0.05, 0.05)], 2), lambda a, q: 'HullRed' if a > 2 else 'CopperWorn', 14)
    fm.pele(p, fm.seccoes([((0, 2.19, 0.75), 0.046, 0.042, 0.03), ((0, 2.185, 0.84), 0.034, 0.034, 0.016), ((0, 2.14, 0.93), 0.006, 0.008)], 2), 'Gold', 10)
    fm.pele(p, fm.seccoes([((0, 2.15, 0.75), 0.034, 0.014, 0.022), ((0, 2.135, 0.83), 0.022, 0.012, 0.014), ((0, 2.125, 0.885), 0.004, 0.004)], 2), 'BlossomYellowDark', 8)
    crista = [(0.775, 2.2), (0.8, 2.27), (0.77, 2.36), (0.735, 2.3), (0.705, 2.335), (0.695, 2.455), (0.65, 2.36), (0.625, 2.38), (0.6, 2.51), (0.555, 2.39), (0.53, 2.4), (0.49, 2.5), (0.465, 2.36), (0.435, 2.36), (0.375, 2.42), (0.4, 2.29), (0.44, 2.19), (0.55, 2.24), (0.68, 2.25)]
    p.aneis([[(x, y, z) for z, y in ([(0.6 + (z - 0.6) * f, 2.3 + (y - 2.3) * f) for z, y in crista])] for x, f in ((-0.03, 0.9), (-0.018, 1.0), (0.018, 1.0), (0.03, 0.9))], 'Red')
    tons = (('VerdigrisDark', 'Verdigris'), ('DeepBlue', 'BossReserved07'), ('LabTeal', 'VerdigrisDark'), ('BossReserved07', 'DeepBlue'), ('Rust', 'CopperWorn'))
    for q in range(17):
        s, k = (q % 2) * 2 - 1, q // 2
        x = s * (0.012 + 0.016 * k)
        fm.plumaLonga(p, (x, 1.52 + 0.016 * (8 - k), -0.62 + 0.004 * k), 180 + s * (2 + 3.2 * k), 92 - 9 * k, 150 - 9 * k, (1.2, 1.17, 1.1, 1.03, 0.95, 0.86, 0.77, 0.67, 0.56)[k], 0.17 - 0.006 * k, *tons[(k * 2 + q % 2) % 5], 9, talo='SteelGrayDark')
    for q in range(12): fm.plumaLonga(p, ((q - 5.5) * 0.028, 1.58, -0.52), 180 + (q - 5.5) * 13, 35 - 3 * abs(q - 5.5), 95, 0.42 - 0.02 * abs(q - 5.5), 0.09, ('AgedGold', 'CopperWorn', 'BrassDark')[q % 3], n=4)


@cid('est_robo_sucata', 1.32, 0.90, 2.75, 'escultura de robô feita de latas e peças', fora=True, solido=[(-0.45, 0, -0.35, 0.45, 2.6, 0.35)])
def roboSucata(p, rng, i):
    fm.livre(p)
    aco, ferr, azul = 'SteelGrayLight', 'Rust', 'BossReserved07'
    for s in (-1, 1):
        x = s * 0.22
        fm.chanfrado(p, x - 0.15, 0, -0.2, x + 0.15, 0.1, 0.32, 'SteelGrayDark', 0.03)
        fm.pele(p, [((x, 0.09, -0.14), 0.1, 0.07, 0.03), ((x, 0.1, 0.05), 0.125, 0.1, 0.03), ((x, 0.09, 0.22), 0.12, 0.07, 0.03), ((x, 0.08, 0.29), 0.08, 0.03, 0.03)], 'HullRed', 12)
        for q in range(3): fm.rebite(p, (x - 0.07 + 0.07 * q, 0.05, 0.318), 0.014, aco)
        p.cano([(x, 0.14, 0.0), (x, 0.9, 0.0)], 0.045, 'SteelGrayDark', 12)
        mola = [(x + math.cos(t * 0.9) * 0.082, 0.2 + t * 0.0125, math.sin(t * 0.9) * 0.082) for t in range(27)]
        p.cano(mola, 0.0145, aco, 7)
        for y in (0.185, 0.54, 0.86): p.torno([(0.09, y - 0.02), (0.105, y - 0.008), (0.105, y + 0.008), (0.09, y + 0.02)], ferr, 18, (x, 0, 0))
        fm.pele(p, [((x, 0.6, 0.04), 0.085, 0.07), ((x, 0.7, 0.05), 0.095, 0.085), ((x, 0.8, 0.04), 0.085, 0.07)], 'MechaYellow', 14)
    fm.chanfrado(p, -0.34, 0.84, -0.22, 0.34, 0.94, 0.22, 'SteelGrayDark', 0.03)
    fm.chanfrado(p, -0.4, 0.92, -0.27, 0.4, 1.84, 0.27, azul, 0.055, 3)
    for y in (0.99, 1.77):
        p.bloco(-0.406, y - 0.02, -0.277, 0.406, y + 0.02, 0.277, 'SteelGrayDark', 0.008)
        for q in range(7):
            for z in (-1, 1): fm.rebite(p, (-0.33 + 0.11 * q, y, z * 0.273), 0.0135, aco) if z > 0 else p.torno([(0.0135, 0), (0.007, -0.009)], aco, 8, (-0.33 + 0.11 * q, y, -0.273), 'z', em='d')
    p.torno([(0.13, 0.262), (0.135, 0.275), (0.125, 0.295), (0.112, 0.292), (0.11, 0.278)], 'BrassDark', 24, (-0.19, 1.53, 0), 'z', tampas=(True, False))
    p.torno([(0.112, 0.27), (0.11, 0.281)], 'CharFur', 24, (-0.19, 1.53, 0), 'z')
    for q in range(9):
        a = math.radians(-40 + 260 * q / 8)
        p.barra((-0.19 + math.cos(a) * 0.08, 1.53 + math.sin(a) * 0.08, 0.2825), (-0.19 + math.cos(a) * 0.1, 1.53 + math.sin(a) * 0.1, 0.2825), 0.007, 0.004, 'Red' if q < 3 else 'EyeBlack')
    p.barra((-0.19 + 0.02, 1.53 - 0.012, 0.287), (-0.19 - 0.075, 1.53 + 0.05, 0.287), 0.01, 0.005, 'Red')
    p.torno([(0.016, 0.28), (0.012, 0.294)], 'BrassDark', 10, (-0.19, 1.53, 0), 'z')
    for x, y, c, em in ((0.08, 1.62, 'Red', 'k'), (0.2, 1.62, 'HotSpark', 'g'), (0.32, 1.62, 'LeafMid', 'k')):
        p.torno([(0.045, 0.262), (0.048, 0.276), (0.038, 0.282)], 'SteelGrayDark', 16, (x, y, 0), 'z')
        p.torno([(0.036, 0.27), (0.034, 0.294), (0.018, 0.306)], c, 14, (x, y, 0), 'z', em=em)
    for x in (0.12, 0.27):
        p.bloco(x - 0.04, 1.42, 0.265, x + 0.04, 1.52, 0.28, 'SteelGrayDark', 0.004)
        p.cano([(x, 1.47, 0.27), (x, 1.5 if x < 0.2 else 1.44, 0.325)], [0.011, 0.014], aco, 8)
    fm.chanfrado(p, -0.27, 1.06, 0.262, 0.27, 1.36, 0.284, 'SteelGrayDark', 0.008)
    for q in range(6): p.barra((-0.23, 1.095 + q * 0.046, 0.286), (0.23, 1.095 + q * 0.046, 0.286), 0.03, 0.014, aco, giro=28)
    for sx in (-1, 1):
        for sy in (1.08, 1.34): fm.rebite(p, (sx * 0.252, sy, 0.283), 0.0095, 'BrassDark')
    p.cano([(0.25, 1.75, -0.26), (0.25, 1.75, -0.36), (0.25, 2.1, -0.36)], 0.04, ferr, 12, 0.07)
    p.torno([(0.042, 2.08), (0.055, 2.1), (0.055, 2.14), (0.035, 2.135)], 'SteelGrayDark', 14, (0.25, 0, -0.36))
    p.torno([(0.13, -0.06), (0.14, -0.045), (0.14, 0.045), (0.13, 0.06)], 'SteelGrayDark', 18, (-0.18, 1.5, -0.3), 'z')
    for q in range(5): p.barra((-0.18, 1.5, -0.366), (-0.18 + math.cos(math.tau * q / 5) * 0.115, 1.5 + math.sin(math.tau * q / 5) * 0.115, -0.366), 0.026, 0.012, aco)
    for s in (-1, 1):
        p.torno([(0.11, s * 0.39), (0.14, s * 0.41), (0.145, s * 0.47), (0.12, s * 0.51), (0.05, s * 0.525)], 'MechaYellow', 18, (0, 1.68, 0), 'x')
        for q in range(6): p.torno([(0.014, s * 0.5), (0.008, s * 0.52)], aco, 8, (0, 1.68 + math.sin(q * 1.047) * 0.095, math.cos(q * 1.047) * 0.095), 'x', em='d')
        a, c, m = (Vector((s * 0.49, 1.68, 0)), Vector((s * 0.565, 1.36, 0.06)), Vector((s * 0.5, 1.12, 0.3))) if s > 0 else (Vector((s * 0.49, 1.68, 0)), Vector((s * 0.585, 1.94, 0.05)), Vector((s * 0.53, 2.28, 0.1)))
        for u, v in ((a, c), (c, m)):
            k = 7
            p.cano([u.lerp(v, q / (2 * k)) for q in range(2 * k + 1)], [0.05 if q % 2 else 0.062 for q in range(2 * k + 1)], aco, 12)
        p.bola(tuple(c), 0.075, ferr, 1)
        d = (m - c).normalized()
        l = Vector((1, 0, 0)) if s > 0 else Vector((0, 0, 1))
        l = (l - d * l.dot(d)).normalized()
        p.cano([m - d * 0.03, m + d * 0.05], [0.075, 0.07], 'HullRed', 14)
        for g in (-1, 1): p.cano([m + d * 0.03 + l * g * 0.03, m + d * 0.08 + l * g * 0.085, m + d * 0.15 + l * g * 0.08, m + d * 0.19 + l * g * 0.025], [0.028, 0.026, 0.022, 0.012], 'SteelGrayDark', 8)
    for y in range(3): p.torno([(0.09, 1.83 + y * 0.035), (0.115, 1.8475 + y * 0.035), (0.09, 1.865 + y * 0.035)], 'SteelGrayDark', 18)
    p.torno([(0.235, 1.93), (0.262, 1.945), (0.262, 1.985), (0.25, 1.995), (0.25, 2.09), (0.258, 2.1), (0.25, 2.11), (0.25, 2.33), (0.262, 2.34), (0.262, 2.375), (0.22, 2.41)], lambda a, q: 'BruteDark' if a in (1, 2, 8, 9) else 'BruteLight', 28)
    for s in (-1, 1):
        with p.frame(s * 0.105, 2.225, 0.2, s * 20):
            p.torno([(0.085, -0.02), (0.092, 0.045), (0.082, 0.062), (0.07, 0.055)], aco, 20, eixo='z')
            p.torno([(0.074, 0.03), (0.066, 0.06), (0.04, 0.076)], 'EyeWhite', 18, eixo='z')
            p.torno([(0.03, 0.07), (0.026, 0.084), (0.01, 0.089)], 'EyeBlack', 12, (-s * 0.008, -0.004, 0), 'z')
            p.cano([(-0.1, 0.1 - 0.018 * s, 0.03), (0, 0.118, 0.034), (0.1, 0.1 - 0.02 * s, 0.03)], 0.014, 'SteelGrayDark', 8)
        p.torno([(0.06, s * 0.235), (0.07, s * 0.25), (0.07, s * 0.29), (0.045, s * 0.31), (0.016, s * 0.315), (0.012, s * 0.37)], ferr, 16, (0, 2.17, 0), 'x')
        p.bola((s * 0.375, 2.17, 0), 0.026, 'Red', 1)
    with p.frame(0, 2.035, 0.236):
        fm.chanfrado(p, -0.13, -0.042, 0, 0.13, 0.042, 0.028, 'EyeBlack', 0.01)
        for q in range(6): fm.chanfrado(p, -0.118 + q * 0.0405, -0.034, 0.018, -0.084 + q * 0.0405, 0.034, 0.036, ('EyeWhite', 'AgedGold')[q == 4], 0.005)
    p.torno([(0.032, 0.24), (0.034, 0.275), (0.02, 0.285)], ferr, 6, (0, 2.125, 0), 'z')
    p.torno([(0.25, 2.385), (0.258, 2.39), (0.255, 2.402), (0.12, 2.52), (0.05, 2.575), (0.034, 2.6), (0.03, 2.7), (0.034, 2.705), (0.026, 2.705), (0.022, 2.62)], aco, 24)
    p.cano([(0.2, 2.445, 0.02), (0.235, 2.53, 0.02), (0.2, 2.56, 0.02), (0.13, 2.535, 0.02)], 0.011, aco, 7, 0.03)
    p.cano([(0.0, 2.6, 0), (0.0, 2.75, 0)], [0.008, 0.005], 'MetalDark', 6)


@cid('est_bancada_sucata', 2.24, 0.82, 1.98, 'prateleira de peças: calotas, rádios, motores', frente=0.6, variantes=2, fora=True)
@esmalta
def bancadaSucata(p, rng, i):
    for x in (-1.06, 1.06):
        for z in (-0.33, 0.33): ripa(p, (x, 0, z), (x, 1.94, z), 0.075, 0.075, 'WoodDark', 0.012)
        ripa(p, (x, 0.16, -0.3), (x, 1.6, 0.3), 0.03, 0.06, 'WoodLight', 0.007)
    ripa(p, (-1.03, 0.2, -0.35), (1.03, 1.55, -0.35), 0.06, 0.025, 'WoodLight', 0.006)
    for l in range(4):
        y = 0.14 + l * 0.52
        for z in (-0.33, 0.33): ripa(p, (-1.08, y - 0.075, z), (1.08, y - 0.075, z), 0.03, 0.06, 'WoodDark', 0.006)
        for q in range(4): cx(p, -1.1 + rng.uniform(-0.012, 0.012), y - 0.045, -0.385 + q * 0.193, 1.1 + rng.uniform(-0.012, 0.012), y, -0.2 + q * 0.193, ('PlankDark', 'WoodLight', 'DeadWood')[(q + l) % 3], 0.008)
        x, k = -0.84, l * 2 + i
        while x < 0.92 and l < 3:
            t = k % 6
            k += 1
            if t == 0:
                with p.frame(x, y + 0.165, -0.12, rng.uniform(-10, 10), -16):
                    tor(p, [(0.165, 0), (0.17, 0.012), (0.155, 0.03), (0.13, 0.022), (0.09, 0.036), (0.055, 0.03), (0.045, 0.055), (0.004, 0.06)], 'SteelGrayLight', 24, (0, 0, 0), 'z'), tor(p, [(0.03, 0.055), (0.026, 0.064)], 'ClothRed', 12, (0, 0, 0), 'z')
                    for a in range(8): cx(p, math.cos(a * 0.785) * 0.11 - 0.012, math.sin(a * 0.785) * 0.11 - 0.012, 0.022, math.cos(a * 0.785) * 0.11 + 0.012, math.sin(a * 0.785) * 0.11 + 0.012, 0.032, 'ClothBlack', 0)
            if t == 1:
                c = rng.choice(('WoodLight', 'ClothRed', 'PlasterMint'))
                macio(p, x - 0.18, y, -0.1, x + 0.18, y + 0.23, 0.1, c, 0.04, 0.02, 3), macio(p, x - 0.155, y + 0.035, 0.095, x + 0.155, y + 0.2, 0.108, 'PlasterCream', 0.02, 0.004, 2, 1, eixo='z')
                tor(p, [(0.062, 0.105), (0.062, 0.115)], 'BrassDark', 20, (x + 0.075, y + 0.118, 0), 'z'), [cx(p, x + 0.025, y + 0.078 + g * 0.018, 0.113, x + 0.125, y + 0.084 + g * 0.018, 0.119, 'ClothBlack', 0) for g in range(5)]
                for g in range(2): tor(p, [(0.018, 0.105), (0.016, 0.125)], 'ClothBlack', 12, (x - 0.12 + g * 0.07, y + 0.07, 0), 'z')
                cx(p, x - 0.14, y + 0.12, 0.106, x - 0.01, y + 0.17, 0.112, 'Gold', 0), tubo(p, [(x - 0.14, y + 0.22, -0.05), (x - 0.2, y + 0.42, -0.07)], 0.004, 'SteelGrayLight', 5)
            if t == 2:
                macio(p, x - 0.18, y, -0.16, x + 0.18, y + 0.15, 0.14, 'SteelGrayDark', 0.02, 0.01, 2), macio(p, x - 0.15, y + 0.14, -0.12, x + 0.15, y + 0.2, 0.1, 'Rust', 0.02, 0.01, 2)
                for q in range(4): tor(p, [(0.026, y + 0.2), (0.026, y + 0.215), (0.012, y + 0.22), (0.012, y + 0.27), (0.007, y + 0.275), (0.006, y + 0.295)], ('EyeWhite', 'SteelGrayLight')[q % 2], 9, (x - 0.115 + q * 0.077, 0, 0.0))
                tor(p, [(0.07, 0.14), (0.085, 0.15), (0.085, 0.175), (0.07, 0.185)], 'SteelGrayLight', 18, (x, y + 0.085, 0), 'z'), tubo(p, [(x + 0.16, y + 0.17, 0.05), (x + 0.21, y + 0.19, 0.08), (x + 0.21, y + 0.05, 0.13)], 0.018, 'ClothBlack', 7, 0.04)
            if t == 3:
                for q in range(3):
                    c = ('MechaYellow', 'ClothBlue', 'Rust')[(q + k) % 3]
                    tor(p, [(0.075, y + q * 0.1), (0.078, y + q * 0.1 + 0.005), (0.074, y + q * 0.1 + 0.012), (0.074, y + q * 0.1 + 0.085), (0.078, y + q * 0.1 + 0.092), (0.074, y + q * 0.1 + 0.098)], c, 16, (x + 0.012 * (q % 2), 0, 0.04)), tor(p, [(0.0752, y + q * 0.1 + 0.03), (0.0752, y + q * 0.1 + 0.066)], 'PlasterCream', 16, (x + 0.012 * (q % 2), 0, 0.04), tampas=(False, False))
            if t == 4:
                for a in ((-0.17, 0.17, 0.12, 0.15), (-0.17, 0.17, -0.15, -0.12)): cx(p, x + a[0], y, a[2], x + a[1], y + 0.16, a[3], 'PlankLight', 0.006)
                for s in (-1, 1): cx(p, x + s * 0.14, y, -0.13, x + s * 0.17, y + 0.16, 0.13, 'WoodLight', 0.006)
                cx(p, x - 0.15, y, -0.13, x + 0.15, y + 0.06, 0.13, 'BarkDark', 0)
                for q in range(6):
                    g, u, v = rng.uniform(0, 180), rng.uniform(-0.08, 0.08), rng.uniform(-0.07, 0.07)
                    with p.frame(x + u, y + 0.1 + q * 0.016, v, g, rng.uniform(-22, 22)):
                        if q % 3 == 0: tor(p, [(0.03, -0.015), (0.055, -0.012), (0.055, 0.012), (0.03, 0.015), (0.03, -0.015)], 'SteelGrayLight', 12, tampas=(False, False))
                        elif q % 3 == 1: ripa(p, (-0.11, 0, 0), (0.1, 0, 0), 0.02, 0.01, 'SteelGrayLight', 0), tor(p, [(0.012, -0.007), (0.024, -0.007), (0.024, 0.007), (0.012, 0.007), (0.012, -0.007)], 'SteelGrayLight', 9, (0.115, 0, 0), tampas=(False, False))
                        else: tubo(p, [(-0.07, 0, 0), (0.07, 0.02, 0)], 0.014, 'CopperWorn', 7)
            if t == 5:
                with p.frame(x, y + 0.088, 0.02, 90): tor(p, [(0.03, -0.1), (0.055, -0.08), (0.088, 0.02), (0.088, 0.045), (0.08, 0.05), (0.074, 0.036), (0.004, 0.015)], lambda a, q: 'Flash' if a > 4 else 'SteelGrayLight', 20, (0, 0, 0), 'z')
                with p.frame(x + 0.02, y + 0.088, -0.16, 70): tor(p, [(0.03, -0.1), (0.055, -0.08), (0.088, 0.02), (0.088, 0.045), (0.08, 0.05), (0.074, 0.036), (0.004, 0.015)], lambda a, q: 'ClothRed' if a > 4 else 'SteelGrayLight', 20, (0, 0, 0), 'z')
            x += 0.43


@cid('est_cata_vento', 0.68, 1.34, 4.50, 'mastro de cata-vento de sucata; as pás são postas à parte', fora=True, solido=[(-0.1, 0, -0.1, 0.1, 4.2, 0.1)], centra='', pegada=(-0.35, 0, -0.35, 0.35, 4.4, 0.35))
@esmalta
def cataVento(p, rng, i):
    tor(p, [(0.34, 0), (0.34, 0.07), (0.28, 0.12), (0.12, 0.15)], 'Concrete', 16)
    for q in range(3):
        a = math.tau * q / 3 + 0.5
        c, s = math.cos(a), math.sin(a)
        ripa(p, (c * 0.27, 0.1, s * 0.27), (c * 0.045, 1.0, s * 0.045), 0.03, 0.04, 'Rust', 0.006)
        rebite(p, c * 0.26, 0.13, s * 0.26, 'y', 0.02, 'SteelGrayDark')
    tor(p, [(0.066, 0.1), (0.062, 1.5), (0.075, 1.51), (0.075, 1.6), (0.055, 1.61), (0.05, 2.9), (0.062, 2.91), (0.062, 2.99), (0.044, 3.0), (0.038, 4.02)], lambda k, q: ('Rust', 'Rust', 'SteelGrayDark', 'Rust', 'CopperWorn', 'CopperWorn', 'SteelGrayDark', 'Rust', 'Rust')[k], 12)
    for y, c in ((0.42, 'MechaYellow'), (0.52, 'EyeWhite'), (0.62, 'MechaYellow')): tor(p, [(0.069, y), (0.069, y + 0.08)], c, 12)
    for y, g, c, r in ((1.95, 0, 'ClothRed', 0.05), (2.2, 120, 'ClothBlue', 0.045), (2.45, 240, 'PaintGreen', 0.05), (2.68, 40, 'ClothYellow', 0.04)):
        with p.frame(0, y, 0, g):
            tubo(p, [(0, 0, 0.04), (0, 0.02, 0.13), (0, -0.03, 0.15)], 0.007, 'SteelGrayDark', 5, 0.03)
            tor(p, [(r * 0.85, -0.17), (r, -0.16), (r, -0.05), (r * 0.8, -0.035)], c, 12, (0, 0, 0.15)), tor(p, [(r * 1.02, -0.125), (r * 1.02, -0.08)], 'EyeWhite', 12, (0, 0, 0.15))
    tor(p, [(0.055, 3.95), (0.085, 3.98), (0.085, 4.03), (0.05, 4.05)], 'SteelGrayDark', 14)
    macio(p, -0.075, 4.02, -0.16, 0.075, 4.19, 0.2, 'ClothBlue', 0.03, 0.02, 3, eixo='z')
    for z in (-0.1, 0.12): cx(p, -0.08, 4.05, z - 0.012, 0.08, 4.196, z + 0.012, 'SteelGrayLight', 0)
    tor(p, [(0.045, 0.19), (0.045, 0.26), (0.028, 0.27), (0.028, 0.44)], 'SteelGrayDark', 12, (0, 4.1, 0), 'z')
    tubo(p, [(0, 4.1, -0.14), (0, 4.1, -0.46)], 0.02, 'SteelGrayDark', 8)
    p.prisma([(-0.33, 4.07), (-0.42, 3.94), (-0.66, 3.84), (-0.6, 4.1), (-0.66, 4.36), (-0.42, 4.26), (-0.33, 4.13)], 'x', -0.008, 0.008, 'ClothRed')
    for s in (-1, 1): p.prisma([(-0.44, 4.0), (-0.6, 3.93), (-0.555, 4.1), (-0.6, 4.27), (-0.44, 4.2)], 'x', s * 0.008, s * 0.013, 'MechaYellow'), rebites(p, [(s * 0.013, 4.1, z) for z in (-0.38, -0.44)], 'x', 0.012, 'SteelGrayDark', s)
    tubo(p, [(0, 4.18, 0), (0, 4.4, 0)], 0.01, 'SteelGrayDark', 6), bolha(p, (0, 4.44, 0), 0.045, 'ClothYellow', 12, 8)


@cid('est_sirene', 1.20, 1.78, 1.56, 'buzina de nevoeiro: corneta dupla para +z', fora=True)
@esmalta
def sireneNevoa(p, rng, i):
    macio(p, -0.52, 0, -0.78, 0.52, 0.1, 0.38, 'Concrete', 0.05, 0.025, 3)
    for x in (-0.36, 0.36):
        cx(p, x - 0.045, 0.1, -0.74, x + 0.045, 0.17, 0.32, 'SteelGrayDark', 0.01)
        for z in (-0.66, 0.24): rebite(p, x, 0.17, z, 'y', 0.022)
    for z in (-0.5, 0.02):
        p.prisma([(-0.36, 0.16), (0.36, 0.16), (0.27, 0.4), (-0.27, 0.4)], 'z', z - 0.04, z + 0.04, 'SteelGrayDark')
    tor(p, [(0.05, -0.84), (0.2, -0.82), (0.31, -0.76), (0.34, -0.68), (0.34, 0.08), (0.31, 0.16), (0.2, 0.22), (0.05, 0.24)], 'ClothRed', 26, (0, 0.56, 0), 'z')
    for z in (-0.68, -0.24, 0.08): tor(p, [(0.342, z - 0.02), (0.352, z - 0.012), (0.352, z + 0.012), (0.342, z + 0.02)], 'Brass', 26, (0, 0.56, 0), 'z')
    tor(p, [(0.09, 0.2), (0.09, 0.255), (0.075, 0.26)], 'Brass', 20, (0, 0.62, 0), 'z'), tor(p, [(0.078, 0.24), (0.078, 0.258)], 'EyeWhite', 20, (0, 0.62, 0), 'z'), ripa(p, (0, 0.62, 0.262), (0.04, 0.665, 0.262), 0.008, 0.004, 'ClothRed', 0)
    tor(p, [(0.05, 0.86), (0.05, 0.96), (0.09, 0.965), (0.09, 0.99)], 'Brass', 14, (0, 0, -0.5)), aro(p, (0, 1.03, -0.5), 0.085, 0.012, 'ClothRed', 'y', 18, 6), tubo(p, [(0, 0.98, -0.5), (0, 1.04, -0.5)], 0.014, 'SteelGrayLight', 7), tubo(p, [(-0.085, 1.03, -0.5), (0.085, 1.03, -0.5)], 0.009, 'ClothRed', 5)
    for x in (-0.31, 0.31):
        tubo(p, [(x * 0.55, 0.82, -0.3), (x, 1.02, -0.3), (x, 1.2, -0.3), (x, 1.2, 0.02)], 0.055, 'SteelGrayLight', 12, 0.13, 4)
        tor(p, [(0.085, -0.02), (0.085, 0.02)], 'SteelGrayDark', 14, (x, 1.2, -0.14), 'z')
        for k in range(6): rebite(p, x + math.cos(k * 1.047) * 0.07, 1.2 + math.sin(k * 1.047) * 0.07, -0.12, 'z', 0.01)
        corneta = [(0.055, -0.02), (0.075, 0.0), (0.085, 0.22), (0.11, 0.42), (0.155, 0.6), (0.225, 0.76), (0.29, 0.86), (0.3, 0.875), (0.29, 0.885), (0.215, 0.76), (0.145, 0.6), (0.1, 0.42), (0.07, 0.22), (0.02, 0.2)]
        tor(p, corneta, lambda k, q: 'Brass' if k in (6, 7) else 'ClothRed' if k < 6 else 'HullRed' if k < 11 else 'ClothBlack', 28, (x, 1.2, 0), 'z')
        tor(p, [(0.105, 0.3), (0.112, 0.32), (0.112, 0.36), (0.108, 0.38)], 'Brass', 18, (x, 1.2, 0), 'z')
        ripa(p, (x, 1.1, 0.34), (x * 0.7, 0.86, 0.06), 0.05, 0.025, 'SteelGrayDark', 0.006)
    cx(p, -0.3, 1.075, 0.31, 0.3, 1.105, 0.37, 'SteelGrayDark', 0.008)
    tubo(p, spline([(0.3, 0.45, -0.7), (0.44, 0.3, -0.7), (0.46, 0.12, -0.5), (0.5, 0.11, -0.2)], 4), 0.014, 'ClothBlack', 6)


@cid('est_lustre_roda', 1.40, 1.40, 1.12, 'lustre feito de roda de carroça com lampiões', onde='teto', solido=None, luz=(0, -0.85, 0))
def lustreRoda(p, rng, i):
    tor(p, [(0.09, 0), (0.09, -0.02), (0.05, -0.05)], 'SteelGrayDark', 14), aro(p, (0, -0.075, 0), 0.03, 0.009, 'SteelGrayDark', 'z', 12, 6)
    y = -0.72
    n = 30
    tor(p, [(0.53, y - 0.045), (0.6, y - 0.045), (0.6, y + 0.045), (0.53, y + 0.045), (0.53, y - 0.045)], lambda k, q: ('WoodLight', 'PlankDark')[q // 5 % 2], n, tampas=(False, False)), tor(p, [(0.6, y - 0.035), (0.612, y - 0.035), (0.612, y + 0.035), (0.6, y + 0.035)], 'SteelGrayDark', n, tampas=(False, False))
    tor(p, [(0.05, y - 0.13), (0.075, y - 0.1), (0.09, y - 0.06), (0.09, y + 0.06), (0.075, y + 0.1), (0.05, y + 0.13)], 'WoodDark', 18)
    for h in (-0.07, 0.07): aro(p, (0, y + h, 0), 0.089, 0.01, 'SteelGrayDark', 'y', 18, 6)
    for q in range(10):
        a = math.tau * q / 10
        c, s = math.cos(a), math.sin(a)
        tubo(p, [(c * 0.07, y, s * 0.07), (c * 0.2, y, s * 0.2), (c * 0.4, y, s * 0.4), (c * 0.545, y, s * 0.545)], [0.02, 0.028, 0.022, 0.018], 'WoodLight', 8)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        c, s = math.cos(a), math.sin(a)
        corrente_(p, (0, -0.1, 0), (c * 0.555, y + 0.06, s * 0.555), 0.075, 0.006, 'SteelGrayDark'), tubo(p, [(0, -0.1, 0), (c * 0.555, y + 0.05, s * 0.555)], 0.003, 'SteelGrayDark', 3), aro(p, (c * 0.565, y + 0.055, s * 0.565), 0.018, 0.006, 'SteelGrayDark', 'x', 8, 4)
    for q in range(5):
        a = math.tau * q / 5 + 0.3
        x, z = math.cos(a) * 0.6, math.sin(a) * 0.6
        tubo(p, [(math.cos(a) * 0.56, y - 0.04, math.sin(a) * 0.56), (x, y - 0.09, z)], 0.008, 'SteelGrayDark', 6)
        tor(p, [(0.02, y - 0.085), (0.035, y - 0.11), (0.05, y - 0.13), (0.052, y - 0.145)], 'BrassDark', 14, (x, 0, z)), tor(p, [(0.032, y - 0.143), (0.05, y - 0.19), (0.05, y - 0.23), (0.034, y - 0.28)], 'HotSpark', 14, (x, 0, z), em='g')
        tor(p, [(0.036, y - 0.278), (0.055, y - 0.29), (0.055, y - 0.335), (0.03, y - 0.35)], 'BrassDark', 14, (x, 0, z))
        for g in range(3): tubo(p, [(x + math.cos(g * 2.094) * 0.05, y - 0.14, z + math.sin(g * 2.094) * 0.05), (x + math.cos(g * 2.094) * 0.062, y - 0.21, z + math.sin(g * 2.094) * 0.062), (x + math.cos(g * 2.094) * 0.053, y - 0.29, z + math.sin(g * 2.094) * 0.053)], 0.004, 'BrassDark', 4)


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


@cid('est_geladeirinha', 0.70, 0.62, 0.98, 'caixa térmica antiga de refrigerante, de tampa e abridor', variantes=3, fora=True)
@esmalta
def geladeirinha(p, rng, i):
    c, faixa = (('ClothRed', 'EyeWhite'), ('ClothBlue', 'EyeWhite'), ('LabTeal', 'PlasterCream'))[i]
    for x in (-0.25, 0.25):
        for z in (-0.21, 0.21):
            ripa(p, (x * 1.06, 0.012, z * 1.06), (x, 0.24, z), 0.035, 0.035, 'SteelGrayLight', 0.007)
            tor(p, [(0.026, 0), (0.022, 0.018)], 'Rubber', 9, (x * 1.06, 0, z * 1.06))
        ripa(p, (x * 1.04, 0.1, -0.215), (x * 1.04, 0.1, 0.215), 0.02, 0.024, 'SteelGrayLight', 0)
    macio(p, -0.31, 0.2, -0.27, 0.31, 0.8, 0.27, c, 0.05, 0.03, 4, 3)
    macio(p, -0.316, 0.7, -0.276, 0.316, 0.73, 0.276, 'SteelGrayLight', 0.055, 0.006, 4, 1)
    macio(p, -0.316, 0.24, -0.276, 0.316, 0.262, 0.276, 'SteelGrayLight', 0.055, 0.006, 4, 1)
    macio(p, -0.325, 0.795, -0.285, 0.325, 0.825, 0.285, 'SteelGrayLight', 0.055, 0.008, 4, 1)
    macio(p, -0.32, 0.822, -0.28, 0.32, 0.9, 0.28, faixa, 0.055, 0.035, 4, 3)
    tubo(p, [(-0.1, 0.9, 0.0), (-0.1, 0.945, 0.0), (0.1, 0.945, 0.0), (0.1, 0.9, 0.0)], 0.012, 'SteelGrayLight', 8, 0.03)
    for x in (-0.1, 0.1): tor(p, [(0.024, 0.897), (0.02, 0.908)], 'SteelGrayDark', 10, (x, 0, 0))
    for x in (-0.18, 0.18): cx(p, x - 0.035, 0.77, -0.3, x + 0.035, 0.85, -0.272, 'SteelGrayDark', 0.006), tubo(p, [(x - 0.035, 0.81, -0.3), (x + 0.035, 0.81, -0.3)], 0.011, 'SteelGrayLight', 7)
    macio(p, -0.035, 0.755, 0.268, 0.035, 0.86, 0.296, 'SteelGrayLight', 0.012, 0.006, 2)
    macio(p, -0.255, 0.36, 0.262, 0.255, 0.62, 0.276, faixa, 0.1, 0.005, 5, 1, eixo='z')
    p.texto('GELADO', (0, 0.505, 0.278), 0.095, c, largura=0.4)
    onda = [(-0.17 + 0.34 * k / 14, 0.42 + 0.012 * math.sin(k * 0.9)) for k in range(15)]
    for a, b in zip(onda, onda[1:]): p.k.face([(*a, 0.278), (*b, 0.278), (b[0], b[1] + 0.014, 0.278), (a[0], a[1] + 0.014, 0.278)], c)
    macio(p, 0.305, 0.52, -0.045, 0.325, 0.64, 0.045, 'SteelGrayLight', 0.02, 0.005, 3, 1, eixo='x')
    tubo(p, [(0.32, 0.6, -0.022), (0.345, 0.6, -0.022), (0.345, 0.6, 0.022), (0.32, 0.6, 0.022)], 0.006, 'SteelGrayDark', 6, 0.012)
    cx(p, 0.31, 0.43, -0.05, 0.34, 0.435, 0.05, 'SteelGrayLight', 0), cx(p, 0.336, 0.43, -0.05, 0.341, 0.49, 0.05, 'SteelGrayLight', 0)
    tor(p, [(0.02, -0.31), (0.024, -0.33), (0.018, -0.345)], 'SteelGrayDark', 9, (0, 0.3, 0.1), 'x')


@cid('est_maquete_farol', 0.64, 0.64, 1.72, 'maquete do farol com ilhota, casinha e barco, num pedestal', solido='caixa')
@esmalta
def maqueteFarol(p, rng, i):
    macio(p, -0.3, 0, -0.3, 0.3, 0.09, 0.3, 'WoodDark', 0.03, 0.02, 2)
    macio(p, -0.255, 0.08, -0.255, 0.255, 0.78, 0.255, 'WoodLight', 0.02, 0.01, 2)
    for g in range(4):
        with p.frame(0, 0, 0, 90 * g):
            for x in (-0.225, 0.225): cx(p, x - 0.03, 0.1, 0.25, x + 0.03, 0.76, 0.268, 'WoodDark', 0.006)
            for y in (0.13, 0.73): cx(p, -0.2, y - 0.03, 0.25, 0.2, y + 0.03, 0.267, 'WoodDark', 0.006)
    macio(p, -0.12, 0.38, 0.25, 0.12, 0.52, 0.272, 'Brass', 0.015, 0.005, 2, 1, eixo='z')
    for y, h in ((0.475, 0.032), (0.42, 0.022)): p.texto('FAROL' if y > 0.45 else 'DA ILHA', (0, y, 0.2735), h, 'WoodDark', largura=0.2)
    macio(p, -0.31, 0.77, -0.31, 0.31, 0.85, 0.31, 'WoodDark', 0.04, 0.025, 3)
    macio(p, -0.275, 0.845, -0.275, 0.275, 0.862, 0.275, 'WaterDeep', 0.05, 0.006, 3, 1)
    for x, z, w in ((-0.2, 0.17, 0.05), (0.19, -0.16, 0.06), (0.17, 0.22, 0.045), (-0.19, -0.2, 0.05)): aro(p, (x, 0.862, z), w, 0.005, 'WaterShallow', 'y', 8, 4, de=20, ate=170)
    lados_ = 11
    nivel = lambda r, y, s: [(math.cos(math.tau * q / lados_) * r * (1 + 0.16 * math.sin(q * 2.3 + s)) - 0.02, y + 0.008 * math.sin(q * 1.7 + s), math.sin(math.tau * q / lados_) * r * (1 + 0.16 * math.cos(q * 1.9 + s)) - 0.02) for q in range(lados_)]
    p.aneis([nivel(0.21, 0.855, 0), nivel(0.205, 0.89, 0), nivel(0.165, 0.915, 1), nivel(0.15, 0.95, 1)], lambda k, q: ('RockMid', 'RockLight', 'RockDark')[(k + q) % 3] if k < 2 else 'LeafMid')
    f = (-0.05, 0, -0.04)
    for q in range(6): tor(p, [(0.082 - q * 0.0058, 0.94 + q * 0.08), (0.0762 - q * 0.0058, 1.02 + q * 0.08)], ('EyeWhite', 'ClothRed')[q % 2], 20, f)
    for q in range(3):
        with p.frame(f[0], 1.04 + q * 0.13, f[2], 30 + q * 70): cx(p, -0.011, 0, 0.055, 0.011, 0.032, 0.078 - q * 0.009, 'ClothNavy', 0.003)
    with p.frame(f[0], 0.94, f[2], 20): cx(p, -0.017, 0, 0.07, 0.017, 0.055, 0.086, 'WoodDark', 0.003)
    tor(p, [(0.05, 1.415), (0.078, 1.43), (0.078, 1.442)], 'SteelGrayDark', 20, f)
    for q in range(10):
        a = math.tau * q / 10
        tubo(p, [(f[0] + math.cos(a) * 0.071, 1.44, f[2] + math.sin(a) * 0.071), (f[0] + math.cos(a) * 0.071, 1.482, f[2] + math.sin(a) * 0.071)], 0.0028, 'EyeWhite', 4)
    aro(p, (f[0], 1.482, f[2]), 0.071, 0.0035, 'EyeWhite', 'y', 20, 5)
    tor(p, [(0.038, 1.44), (0.038, 1.52)], 'HotSpark', 14, f, em='g')
    for q in range(6):
        a = math.tau * q / 6
        tubo(p, [(f[0] + math.cos(a) * 0.04, 1.44, f[2] + math.sin(a) * 0.04), (f[0] + math.cos(a) * 0.04, 1.522, f[2] + math.sin(a) * 0.04)], 0.004, 'SteelGrayDark', 4)
    tor(p, [(0.055, 1.518), (0.056, 1.53), (0.035, 1.565), (0.01, 1.59), (0.007, 1.62), (0.003, 1.64)], 'ClothRed', 18, f)
    with p.frame(0.095, 0.93, 0.03, 35):
        cx(p, -0.045, 0, -0.03, 0.045, 0.05, 0.03, 'PlasterCream', 0)
        p.prisma([(-0.04, 0.048), (0.04, 0.048), (0.0, 0.085)], 'x', -0.052, 0.052, 'RoofTile')
        cx(p, -0.01, 0, 0.028, 0.01, 0.034, 0.033, 'ClothBlue', 0), cx(p, 0.02, 0.05, -0.02, 0.033, 0.1, -0.007, 'Brick', 0)
    with p.frame(0.2, 0.862, 0.2, -40):
        p.aneis([[(x * w, y, z) for x, y in ((-0.6, 0.0), (0.6, 0.0), (1, 0.02), (-1, 0.02))] for z, w in ((-0.05, 0.016), (0.0, 0.022), (0.035, 0.014), (0.058, 0.002))], 'ClothBlue')
        tubo(p, [(0, 0.018, 0), (0, 0.09, 0)], 0.002, 'WoodDark', 4), p.prisma([(-0.045, 0.028), (0.0, 0.028), (0.0, 0.085)], 'x', -0.001, 0.001, 'EyeWhite')


def placaPintada(texto, w, h, fundo='PlankLight', letra='ClothNavy', torta=0.0, sub=None, seta=0):
    nome = 'est_placa_' + re.sub('[^a-z0-9]+', '_', (texto + fundo + str(round(w * 100))).lower().translate(str.maketrans('áàâãéêíóôõúç', 'aaaaeeiooouc')))
    if nome in acervo: return nome

    @cid(nome, w + 0.1, 0.08, h + 0.1, 'placa pintada à mão', onde='parede', solido=None, centra='', fora=True)
    def faz(p, rng, i):
        n = max(1, round(h / 0.24))
        with p.frame(0, h / 2 + 0.05, 0, 0, 0, torta):
            p.bloco(-w / 2 + 0.06, -h / 2 + 0.01, 0.013, w / 2 - 0.06, h / 2 - 0.01, 0.0205, 'WoodDark')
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
