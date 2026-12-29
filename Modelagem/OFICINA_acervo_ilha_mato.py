from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma import peixeDe
import OFICINA_acervo_forma as fm

chamas.update({'lareira_suspensa': (0, 0.62, 0), 'fogueira_panela': (0, 0.06, 0)})


def peixeSeco(p, x, y, z, comp, giro, tons, rng):
    ripa(p, (x, y + 0.03, z), (x, y - 0.02, z), 0.005, 0.005, 'Rope', 0)
    with p.frame(x, y - 0.015, z, giro, 0, 0):
        with p.frame(0, -comp * 0.5, 0, 0, -90): peixeDe(p, 0, 0, 0, comp, 0, 0.0, tons[0], tons[1], tons[2], deitado=False, lados=8)


def amarrio(p, x, y, z, r=0.055, voltas=3, eixo='x', cor='Rope'):
    for q in range(voltas): aro(p, (x + (q - (voltas - 1) / 2) * 0.022 * (eixo == 'x'), y + (q - (voltas - 1) / 2) * 0.022 * (eixo == 'y'), z), r, 0.011, cor, eixo, 9, 4)


def galho(p, a, b, r0, r1=None, cor='BarkLight', torto=0.02, n=8, rng=None, em='k'):
    a, b = Vector(a), Vector(b)
    r1 = r1 or r0 * 0.85
    pts = [a.lerp(b, k / 4) + Vector((rng.uniform(-1, 1), 0, rng.uniform(-1, 1))) * (torto if 0 < k < 4 else 0) for k in range(5)]
    tubo(p, pts, [r0 + (r1 - r0) * k / 4 + (r0 * 0.08 * (k % 2)) for k in range(5)], cor, n, em=em)
    d = (b - a).normalized()
    for q, w, s in ((a, r0, -1), (b, r1, 1)): p.camada(em).tube(q - d * s * 0.004, q + d * s * 0.006, w * 0.86, w * 0.8, n, 'LogEnd', (True, True), False)


def ruido_(a, b): return noise.noise(Vector((a, b, 0.37)))


def pintura(p, w, h, tema, z=0.0, em='k'):
    formas = []
    lim = lambda x, y: (max(-w / 2, min(w / 2, x * w)), max(0, min(h, y * h)))

    def f(pts, cor):
        formas.append(([lim(x, y) for x, y in pts], cor, em))
    razao = w / h
    circ = lambda x, y, r, k=16: [(x + math.cos(math.tau * q / k) * r, y + math.sin(math.tau * q / k) * r * razao) for q in range(k)]
    faixa = lambda a, b, cor: f([(-0.5, a), (0.5, a), (0.5, b), (-0.5, b)], cor)
    if tema == 0:
        for a, b, c in ((0.42, 0.62, 'PlasterCream'), (0.6, 0.8, 'PlasterSky'), (0.78, 1.0, 'GlacierBlue')): faixa(a, b, c)
        f(circ(0.24, 0.78, 0.09), 'Gold')
        for x, y, r in ((-0.28, 0.82, 0.08), (-0.18, 0.84, 0.1), (-0.07, 0.82, 0.07)): f(circ(x, y, r, 12), 'EyeWhite')
        for a, b, c in ((0.28, 0.44, 'AirlinerTeal'), (0.2, 0.33, 'LumeTeal'), (0.14, 0.24, 'LumeCyan')): f([(-0.5, a), (0.5, a), (0.5, b)] + [(0.5 - k / 8, b + 0.012 * (k % 2)) for k in range(1, 9)], c)
        f([(-0.5, 0), (0.5, 0), (0.5, 0.1), (0.15, 0.16), (-0.15, 0.14), (-0.5, 0.22)], 'Sand')
        f([(-0.02, 0.4), (0.2, 0.4), (0.16, 0.35), (0.02, 0.35)], 'HullRed'), f([(0.08, 0.42), (0.08, 0.68), (0.2, 0.42)], 'EyeWhite'), f([(0.065, 0.42), (0.065, 0.62), (-0.02, 0.42)], 'PlasterCream')
        f([(-0.44, 0.0), (-0.4, 0.0), (-0.3, 0.5), (-0.32, 0.5)], 'BarkDark')
        for a in (10, 60, 115, 165, 210, 330): f([(-0.31, 0.5), (-0.31 + math.cos(math.radians(a + 14)) * 0.12, 0.5 + math.sin(math.radians(a + 14)) * 0.1), (-0.31 + math.cos(math.radians(a)) * 0.22, 0.47 + math.sin(math.radians(a)) * 0.14)], 'JungleGrassDark')
    elif tema == 1:
        faixa(0, 1, 'PlasterCream')
        for x, y, r, c in ((-0.14, 0.62, 0.27, 'ClothRed'), (0.2, 0.36, 0.22, 'ClothNavy'), (0.18, 0.8, 0.13, 'BlossomYellow'), (-0.26, 0.24, 0.12, 'LabTeal'), (-0.1, 0.58, 0.13, 'ClothOrange'), (0.2, 0.36, 0.1, 'EyeWhite')): f(circ(x, y, r, 22), c)
        for a, b, g in (((-0.48, 0.1), (0.4, 0.95), 0.012), ((-0.4, 0.9), (0.46, 0.16), 0.008), ((-0.5, 0.45), (0.5, 0.52), 0.01)): f([(a[0], a[1] - g), (b[0], b[1] - g), (b[0], b[1] + g), (a[0], a[1] + g)], 'Black')
        f([(-0.42, 0.7), (-0.3, 0.92), (-0.2, 0.72)], 'ClothBlue')
    elif tema == 2:
        for a, b, c in ((0.0, 0.5, 'VeilDeep'), (0.45, 0.75, 'ClothNavy'), (0.72, 1.0, 'DeepBlack')): faixa(a, b, c)
        f(circ(0.18, 0.74, 0.13, 20), 'Flash'), f(circ(0.23, 0.77, 0.11, 18), 'ClothNavy')
        for x, y in ((-0.3, 0.9), (-0.1, 0.8), (-0.38, 0.7), (0.4, 0.92), (0.0, 0.95), (0.38, 0.6), (-0.2, 0.62)): f([(x + math.sin(math.tau * k / 8) * (0.022 if k % 2 == 0 else 0.007), y + math.cos(math.tau * k / 8) * (0.022 if k % 2 == 0 else 0.007) * razao) for k in range(8)], 'Gold')
        f([(-0.5, 0.0), (0.5, 0.0), (0.5, 0.3), (0.3, 0.44), (0.12, 0.34), (-0.1, 0.52), (-0.3, 0.32), (-0.5, 0.4)], 'PineDark'), f([(-0.5, 0.0), (0.5, 0.0), (0.5, 0.18), (0.2, 0.26), (-0.1, 0.16), (-0.5, 0.24)], 'JungleGrassDark')
        f([(-0.24, 0.14), (-0.06, 0.14), (-0.06, 0.26), (-0.24, 0.26)], 'WoodDark'), f([(-0.28, 0.255), (-0.02, 0.255), (-0.15, 0.36)], 'TimberRed'), f([(-0.18, 0.17), (-0.12, 0.17), (-0.12, 0.23), (-0.18, 0.23)], 'HotSpark')
    else:
        for a, b, c in ((0.0, 0.5, 'PlasterPeach'), (0.45, 1.0, 'PlasterPink')): faixa(a, b, c)
        f(circ(0.02, 0.62, 0.36, 24), 'HotSpark')
        f([(-0.34, 0), (0.38, 0), (0.33, 0.24), (0.14, 0.34), (-0.1, 0.34), (-0.29, 0.24)], 'ClothRed'), f([(-0.05, 0.28), (0.09, 0.28), (0.08, 0.42), (-0.04, 0.42)], 'SkinDark')
        f([(-0.24, 0.3), (-0.27, 0.62), (-0.17, 0.85), (0.02, 0.92), (0.21, 0.85), (0.31, 0.62), (0.28, 0.3), (0.16, 0.36), (-0.12, 0.36)], 'CharLeatherDark')
        f([(-0.13, 0.5), (-0.14, 0.66), (0.02, 0.76), (0.18, 0.66), (0.17, 0.5), (0.02, 0.36)], 'SkinDark')
        for x in (-0.06, 0.1): f([(x - 0.045, 0.59), (x, 0.612), (x + 0.045, 0.59), (x, 0.575)], 'EyeWhite'), f(circ(x, 0.592, 0.014, 8), 'Black'), f([(x - 0.05, 0.64), (x + 0.05, 0.645), (x + 0.045, 0.655), (x - 0.045, 0.652)], 'CharLeatherDark')
        f([(-0.03, 0.455), (0.02, 0.47), (0.07, 0.455), (0.02, 0.435)], 'HullRed')
        for x, y, c in ((-0.2, 0.8, 'ClothPink'), (-0.12, 0.87, 'BlossomYellow'), (-0.27, 0.72, 'EyeWhite')):
            for q in range(5): f(circ(x + math.cos(q * 1.257) * 0.045, y + math.sin(q * 1.257) * 0.045 * razao, 0.032, 8), c)
            f(circ(x, y, 0.02, 7), 'Gold')
    arte(p, formas, z + 0.0045)


def bolaListrada_(p, x, y, z, r, cores, n=24, m=12):
    linhas = [[(x + math.sin(math.pi * k / m) * r * math.cos(math.tau * q / n), y - math.cos(math.pi * k / m) * r, z + math.sin(math.pi * k / m) * r * math.sin(math.tau * q / n)) for q in range(n)] for k in range(1, m)]
    p.aneis(linhas, lambda k, q: cores[(q * len(cores) // n) % len(cores)], liso=True)


def molduras_(pts, raios, n):
    pts = [Vector(q) for q in pts]
    saida, ref = [], None
    for k, q in enumerate(pts):
        eixo = (pts[min(k + 1, len(pts) - 1)] - pts[max(k - 1, 0)]).normalized()
        if ref is None: ref = eixo.cross(Vector((0, 0, 1))).normalized()
        ref = (ref - eixo * ref.dot(eixo)).normalized()
        outro = eixo.cross(ref)
        r = raios[min(k, len(raios) - 1)]
        saida.append([q + (ref * math.cos(math.tau * s / n) + outro * math.sin(math.tau * s / n)) * r for s in range(n)])
    return saida


def tora(p, a, c, r, casca='BarkLight', miolo='LogEnd', lados=7, em='k', r1=None):
    a, c = Vector(a), Vector(c)
    p.camada(em).tube(a, c, r, r1 or r, lados, casca, (False, False), False)
    d = (c - a).normalized()
    for q, s, raio_ in ((a, -1, r), (c, 1, r1 or r)): p.camada(em).tube(q - d * s * 0.004, q + d * s * 0.012, raio_ * 0.99, raio_ * 0.9, lados, miolo, (True, True), False)


def peixe(p, x, y, z, comp=0.34, cor='MetalLight', barriga='EyeWhite', yaw=0):
    with p.frame(x, y - comp * 0.5, z, yaw, -90): fm.peixeDe(p, 0, 0, 0, comp, dorso=cor, meio=cor, barriga=barriga, deitado=False, lados=8, em='d')


def pneu(p, x, y, z, r=0.36, w=0.24, eixo='y', cor='Rubber'):
    p.torno([(r * 0.56, 0.0), (r * 0.94, 0.0), (r, w * 0.2), (r, w * 0.8), (r * 0.94, w), (r * 0.56, w), (r * 0.52, w * 0.5), (r * 0.56, 0.0)], cor, 12, (x, y, z), eixo, (False, False))


@cid('mato_couro', 1.76, 0.88, 1.98, 'couro esticado secando em armação de paus', fora=True, variantes=2)
def matoCouro(p, rng, i):
    pelo, mancha = (('Leather', 'ClothBrown'), ('PlasterCream', 'BarkDark'))[i]
    for s in (-1, 1):
        galho(p, (s * 0.72, 0, 0.12), (s * 0.66, 1.94, -0.1), 0.05, 0.038, 'BarkDark', 0.012, 9, rng)
        galho(p, (s * 0.7, 0, -0.46), (s * 0.67, 1.5, -0.075), 0.036, 0.03, 'BarkDark', 0.012, 8, rng)
        amarrio(p, s * 0.67, 1.44, -0.055, 0.058, 3, 'y')
    zy = lambda y: 0.12 - y * 0.1134
    for y in (0.26, 1.7):
        galho(p, (-0.86, y, zy(y) + 0.075), (0.86, y, zy(y) + 0.075), 0.042, 0.036, 'BarkLight', 0.008, 9, rng)
        for s in (-1, 1): aro(p, (s * 0.7, y, zy(y) + 0.036), 0.075, 0.012, 'Rope', 'x', 10, 5), aro(p, (s * 0.7 + 0.024, y, zy(y) + 0.036), 0.075, 0.012, 'Rope', 'x', 10, 5)
    meia = [(0.0, 1.56), (0.09, 1.6), (0.13, 1.52), (0.15, 1.4), (0.25, 1.37), (0.4, 1.49), (0.49, 1.53), (0.52, 1.43), (0.41, 1.28), (0.35, 1.14), (0.33, 0.98), (0.35, 0.82), (0.43, 0.66), (0.54, 0.5), (0.5, 0.41), (0.38, 0.47), (0.25, 0.55), (0.13, 0.52), (0.06, 0.42), (0.02, 0.33), (0.0, 0.33)]
    curvo = [(q.x, q.y) for q in spline([(*q, 0) for q in meia[1:-1]], 2)]
    contorno = curvo + [(-x, y) for x, y in curvo[::-1]]
    zc = lambda x, y: zy(y) + 0.045 + 0.022 * math.sin(x * 6 + y * 4) * max(0, 1 - abs(x) / 0.5)
    formas = [(contorno, pelo)]
    if i:
        for u, v, r, g in ((-0.2, 1.22, 0.13, 0), (0.17, 1.02, 0.12, 2), (-0.08, 0.76, 0.12, 4), (0.24, 0.66, 0.08, 1), (0.02, 1.4, 0.07, 3), (-0.4, 0.52, 0.06, 2), (0.42, 1.45, 0.05, 5)): formas.append(([(u + math.cos(math.tau * k / 11) * r * (1 + 0.25 * math.sin(k * 2.3 + g)), v + math.sin(math.tau * k / 11) * r * 0.85 * (1 + 0.25 * math.cos(k * 1.9 + g))) for k in range(11)], mancha))
    else:
        for f_, c in ((0.8, 'ClothBrown'), (0.52, 'WoodDark')): formas.append(([(x * f_, 0.95 + (y - 0.95) * (0.5 + f_ * 0.45)) for x, y in contorno], c))
    arte(p, formas, 0, lambda x, y: (x, y, zc(x, y)))
    costas = len(p.k.bm.faces)
    arte(p, [(contorno, 'SkinDark')], 0, lambda x, y: (x, y, zc(x, y) - 0.024))
    for f_ in list(p.k.bm.faces)[costas:]: f_.normal_flip()
    for (x0, y0), (x1, y1) in zip(contorno, contorno[1:] + contorno[:1]): p.k.face([(x0, y0, zc(x0, y0)), (x1, y1, zc(x1, y1)), (x1, y1, zc(x1, y1) - 0.024), (x0, y0, zc(x0, y0) - 0.024)], 'SkinDark')
    for s in (-1, 1):
        for x, y, alvo in ((0.49, 1.47, 1.52), (0.35, 1.1, 1.14), (0.33, 0.9, 0.9), (0.42, 0.68, 0.66), (0.5, 0.47, 0.44)):
            lado = s * (0.72 - 0.031 * alvo)
            tubo(p, [(s * (x - 0.02), y, zc(s * x, y) + 0.004), (lado, alvo, zy(alvo) + 0.045)], 0.0065, 'Rope', 5)
            aro(p, (lado, alvo, zy(alvo)), 0.056, 0.008, 'Rope', 'y', 9, 4), rebite(p, s * (x - 0.022), y, zc(s * x, y) + 0.002, 'z', 0.013, 'BarkDark')
        for x, y, u, v in ((0.08, 1.56, 0.1, 1.7), (0.44, 1.49, 0.42, 1.7), (0.46, 0.45, 0.46, 0.26), (0.06, 0.4, 0.08, 0.26)): tubo(p, [(s * x, y, zc(s * x, y) + 0.004), (s * u, v, zy(v) + 0.117 if v > 1 else zy(v) + 0.118)], 0.0065, 'Rope', 5), aro(p, (s * u, v, zy(v) + 0.075), 0.05, 0.008, 'Rope', 'x', 9, 4)
    with p.frame(-0.5, 0.0, 0.26, 40):
        tor(p, [(0.09, 0), (0.12, 0.03), (0.13, 0.16), (0.12, 0.165), (0.105, 0.05)], 'WoodLight', 14, tampas=(True, True)), tor(p, [(0.112, 0.1), (0.11, 0.11)], 'BarkDark', 14)
        tubo(p, [(0.0, 0.08, 0.03), (0.12, 0.24, 0.05)], 0.012, 'WoodDark', 6)


@cid('mato_trofeu', 0.84, 0.63, 0.93, 'cabeça de caça na parede: javali, veado ou peixe grande; base a 1,5 m', onde='parede', solido=None, variantes=3, pegada=(-0.42, 0, 0, 0.42, 0.93, 0.63))
def matoTrofeu(p, rng, i):
    fm.livre(p)
    if i == 2:
        oval = lambda f, z: [(math.cos(math.tau * k / 28) * 0.41 * f, 0.3 + math.sin(math.tau * k / 28) * 0.24 * f, z) for k in range(28)]
        p.aneis([oval(1.0, 0), oval(1.0, 0.018), oval(0.96, 0.03), oval(0.9, 0.032), oval(0.88, 0.04), oval(0.3, 0.041)], lambda a, k: 'BarkDark' if a in (2, 3) else 'WoodDark', (True, True), True)
        p.cano([(0.05, 0.3, 0.03), (0.05, 0.3, 0.12)], 0.02, 'BrassDark', 8)
        fm.peixeDe(p, -0.01, 0.32, 0.13, 0.78, -90, dorso='AirlinerTeal', meio='Verdigris', barriga='EyeWhite', barbatana='LabTeal', deitado=False, lados=16, alto=0.36, empina=0.18)
        fm.chanfrado(p, -0.1, 0.085, 0.036, 0.1, 0.13, 0.05, 'AgedGold', 0.004)
        return
    escudo = [(0.0, 0.0), (0.13, 0.05), (0.235, 0.16), (0.27, 0.32), (0.25, 0.48), (0.27, 0.56), (0.16, 0.545), (0.0, 0.6), (-0.16, 0.545), (-0.27, 0.56), (-0.25, 0.48), (-0.27, 0.32), (-0.235, 0.16), (-0.13, 0.05)]
    nivel = lambda f, z: [(x * f, 0.31 + (y - 0.31) * f, z) for x, y in escudo]
    p.aneis([nivel(1, 0), nivel(1, 0.02), nivel(0.95, 0.034), nivel(0.88, 0.036), nivel(0.85, 0.046)], lambda a, k: 'BarkDark' if a in (1, 2) else 'WoodDark', (True, True), False)
    fm.chanfrado(p, -0.075, 0.055, 0.04, 0.075, 0.095, 0.054, 'AgedGold', 0.004)
    if i == 0:
        pelo, escuro, claro_, focinho = 'CharFurDark', 'BarkDark', 'DeadWood', 'PlasterPeach'
        pesc = fm.seccoes([((0, 0.32, 0.035), 0.165, 0.2, 0.19), ((0, 0.34, 0.13), 0.155, 0.185, 0.17), ((0, 0.345, 0.22), 0.135, 0.15, 0.14)], 2)
        cab = fm.seccoes([((0, 0.35, 0.18), 0.12, 0.13, 0.12), ((0, 0.345, 0.27), 0.115, 0.115, 0.11), ((0, 0.315, 0.36), 0.08, 0.08, 0.085), ((0, 0.285, 0.46), 0.056, 0.056, 0.055), ((0, 0.275, 0.54), 0.056, 0.056, 0.05), ((0, 0.274, 0.555), 0.05, 0.05, 0.046)], 2)
    else:
        pelo, escuro, claro_, focinho = 'LogLight', 'BarkLight', 'DuneLight', 'EyeBlack'
        pesc = fm.seccoes([((0, 0.25, 0.035), 0.15, 0.19, 0.19), ((0, 0.31, 0.12), 0.12, 0.155, 0.15), ((0, 0.41, 0.2), 0.085, 0.11, 0.11), ((0, 0.485, 0.245), 0.07, 0.085, 0.085)], 2)
        cab = fm.seccoes([((0, 0.52, 0.19), 0.05, 0.05), ((0, 0.52, 0.26), 0.083, 0.08, 0.085), ((0, 0.49, 0.35), 0.07, 0.066, 0.075), ((0, 0.445, 0.45), 0.043, 0.042, 0.045), ((0, 0.42, 0.52), 0.04, 0.036, 0.036), ((0, 0.41, 0.545), 0.026, 0.022, 0.024)], 2)
    fm.pele(p, pesc, lambda a, k: claro_ if 9 <= k <= 12 else pelo, 16)
    fm.pele(p, cab, lambda a, k: (claro_ if i else escuro) if a > 4 and 8 <= k <= 13 else pelo, 16)
    fm.plumagem(p, pesc, 0.52, 0.95, 4, (14, 11), 0, 360, (0.085, 0.08), (0.05, 0.04), lambda f, q: (pelo, escuro, pelo, claro_ if i else escuro)[(f + q * 2) % 4], 0.16)
    if i == 0:
        fm.plumagem(p, cab, 0.02, 0.4, 4, 5, 55, 125, 0.11, 0.032, (escuro, 'BarkDark'), 0.35)
        p.torno([(0.05, 0.545), (0.056, 0.556), (0.052, 0.57), (0.03, 0.574)], focinho, 14, (0, 0.274, 0), 'z')
        for s in (-1, 1): p.torno([(0.012, 0.571), (0.009, 0.577)], 'CharMouth', 8, (s * 0.02, 0.278, 0), 'z')
        p.cano([(-0.05, 0.24, 0.5), (0, 0.232, 0.545), (0.05, 0.24, 0.5)], 0.007, 'CharMouth', 6)
    else:
        p.torno([(0.022, 0.535), (0.026, 0.55), (0.016, 0.562)], 'EyeBlack', 12, (0, 0.418, 0), 'z')
        p.cano([(-0.03, 0.392, 0.5), (0, 0.386, 0.545), (0.03, 0.392, 0.5)], 0.004, 'BarkDark', 5)
    for s in (-1, 1):
        ox, oy, oz = (0.092, 0.4, 0.325) if i == 0 else (0.066, 0.525, 0.33)
        fm.olho(p, (s * ox, oy, oz), 0.017, s, 'BarkDark', aro=escuro)
        p.cano([(s * (ox - 0.012), oy + 0.022, oz - 0.03), (s * (ox + 0.012), oy + 0.024, oz), (s * (ox - 0.004), oy + 0.008, oz + 0.032)], [0.006, 0.01, 0.005], pelo, 6)
        base, ponta_ = ((0.085, 0.44, 0.2), (0.2, 0.585, 0.17)) if i == 0 else ((0.06, 0.565, 0.23), (0.235, 0.635, 0.2))
        a, c = Vector((s * base[0], base[1], base[2])), Vector((s * ponta_[0], ponta_[1], ponta_[2]))
        d = (c - a).normalized()
        l = d.cross(Vector((0, 0, 1))).normalized()
        for cor, w, z in ((pelo, 1.0, 0.0), (focinho if i == 0 else claro_, 0.66, 0.006)): fm.lamina(p, [[a - l * 0.026 * w + Vector((0, 0, z + 0.008)), a + Vector((0, 0, z - 0.012)), a + l * 0.026 * w + Vector((0, 0, z + 0.008))], [a.lerp(c, 0.45) - l * 0.045 * w + Vector((0, 0, z + 0.012)), a.lerp(c, 0.45) + Vector((0, 0, z - 0.014)), a.lerp(c, 0.45) + l * 0.045 * w + Vector((0, 0, z + 0.012))], [a.lerp(c, 1.0 if w == 1 else 0.86) + Vector((0, 0, z))]], cor)
        if i == 0:
            p.cano([(s * 0.05, 0.248, 0.49), (s * 0.088, 0.262, 0.515), (s * 0.098, 0.31, 0.52), (s * 0.08, 0.355, 0.505)], [0.014, 0.014, 0.01, 0.002], 'Bone', 8)
            p.cano([(s * 0.05, 0.262, 0.455), (s * 0.075, 0.28, 0.462), (s * 0.078, 0.305, 0.46)], [0.01, 0.009, 0.002], 'Bone', 7)
        else:
            haste = [(s * 0.035, 0.585, 0.235), (s * 0.075, 0.665, 0.18), (s * 0.19, 0.735, 0.15), (s * 0.3, 0.79, 0.175), (s * 0.375, 0.87, 0.23), (s * 0.385, 0.925, 0.27)]
            p.torno([(0.022, -0.01), (0.03, 0.0), (0.022, 0.012)], 'BarkGray', 10, haste[0])
            p.cano(fm.suaviza(haste, 1), [0.022, 0.021, 0.02, 0.019, 0.018, 0.017, 0.016, 0.014, 0.012, 0.004], lambda a, k: ('OldBone', 'KhakiDark')[(a + k) % 4 == 0], 9)
            for (x, h, z), (u, v, w) in (((0.065, 0.645, 0.195), (0.06, 0.73, 0.32)), ((0.2, 0.74, 0.15), (0.18, 0.87, 0.21)), ((0.3, 0.79, 0.175), (0.27, 0.92, 0.23))): p.cano([(s * x, h, z), (s * (x + u) / 2, (h + v) / 2 - 0.012, (z + w) / 2 + 0.012), (s * u, v, w)], [0.015, 0.011, 0.002], 'OldBone', 8)


@cid('mato_cavalete', 0.92, 0.84, 1.90, 'cavalete de pintor com quadro; pintor em +z', frente=0.6, variantes=4)
def matoCavalete(p, rng, i):
    for s in (-1, 1): ripa(p, (s * 0.38, 0, 0.3), (s * 0.055, 1.86, -0.08), 0.045, 0.028, 'WoodLight', 0.007)
    ripa(p, (0, 0, -0.42), (0, 1.76, -0.1), 0.045, 0.028, 'WoodLight', 0.007)
    cx(p, -0.09, 1.74, -0.115, 0.09, 1.8, -0.03, 'WoodDark', 0.008), rebite(p, 0, 1.77, -0.03, 'z', 0.018, 'Brass')
    ripa(p, (-0.31, 0.42, 0.215), (0.31, 0.42, 0.215), 0.025, 0.04, 'WoodLight', 0.006)
    tubo(p, [(0, 0.44, 0.21), (0, 0.4, -0.34)], 0.004, 'Rope', 4)
    ripa(p, (0, 0.42, 0.21), (0, 1.72, -0.055), 0.05, 0.022, 'WoodLight', 0.006)
    with p.frame(0, 0.68, 0.17, 0, -11.6):
        macio(p, -0.42, -0.03, -0.02, 0.42, 0.004, 0.115, 'WoodLight', 0.01, 0.006, 2, 1), cx(p, -0.42, 0, 0.1, 0.42, 0.022, 0.115, 'WoodDark', 0)
        for x in (-0.3, 0.3): rebite(p, x, -0.013, 0.115, 'z', 0.012, 'Brass')
        w, h = 0.74, 0.92
        cx(p, -w / 2, 0.004, 0, w / 2, h, 0.03, 'Canvas', 0.004)
        for x0, x1, y0, y1 in ((-w / 2, w / 2, 0.004, 0.05), (-w / 2, w / 2, h - 0.046, h), (-w / 2, -w / 2 + 0.046, 0.05, h - 0.046), (w / 2 - 0.046, w / 2, 0.05, h - 0.046)): cx(p, x0 * 0.985, y0 + (0.004 if y0 < h / 2 else -0.004), -0.014, x1 * 0.985, y1 - 0.004, 0.006, 'WoodLight', 0)
        with p.frame(0, 0.004, 0): pintura(p, w - 0.012, h - 0.012, i, 0.0305)
        cx(p, -0.05, h - 0.012, -0.02, 0.05, h + 0.04, 0.05, 'WoodDark', 0.006), cx(p, -0.05, h - 0.02, 0.036, 0.05, h + 0.03, 0.05, 'WoodDark', 0)
        for q, c in enumerate(('ClothRed', 'ClothBlue', 'BlossomYellow', 'EyeWhite')):
            with p.frame(-0.3 + q * 0.075, 0.016, 0.066, rng.uniform(-30, 30)): tor(p, [(0.004, -0.034), (0.013, -0.03), (0.013, 0.018)], 'SteelGrayLight', 8, (0, 0, 0), 'z'), tor(p, [(0.0135, -0.02), (0.0135, 0.008)], c, 8, (0, 0, 0), 'z'), tor(p, [(0.008, 0.018), (0.007, 0.032)], 'ClothBlack', 7, (0, 0, 0), 'z')
        for q in range(3): tubo(p, [(0.08 + q * 0.035, 0.012, 0.05), (0.26 + q * 0.03, 0.014, 0.08)], 0.005, ('WoodDark', 'ClothRed', 'WoodLight')[q], 5), tubo(p, [(0.26 + q * 0.03, 0.014, 0.08), (0.292 + q * 0.03, 0.013, 0.085)], [0.007, 0.002], 'BarkDark', 5)
    with p.frame(0.36, 0.66, 0.3, 20, 0, 0):
        borda = [(0.12, 0), (0.1, 0.09), (0.0, 0.13), (-0.1, 0.1), (-0.13, 0.0), (-0.09, -0.08), (-0.02, -0.06), (0.03, -0.09), (0.1, -0.07)]
        tubo(p, [(-0.02, 0.0, -0.02), (-0.05, -0.0, -0.08)], 0.008, 'WoodDark', 5)
        p.prisma([(x * 0.9, z * 0.9) for x, z in borda], 'y', 0.0, 0.012, 'PlankLight')
        for q, c in enumerate(('ClothRed', 'ClothBlue', 'BlossomYellow', 'EyeWhite', 'LeafMid', 'ClothOrange')): bolha(p, (math.cos(q * 0.8 + 0.2) * 0.078, 0.012, math.sin(q * 0.8 + 0.2) * 0.08), (0.017, 0.009, 0.015), c, 7, 4)


@cid('mato_telas', 1.46, 0.62, 1.24, 'telas encostadas, latas de tinta e pincéis; costas em -z', variantes=2)
def matoTelas(p, rng, i):
    temas = ((0, 2, 1), (3, 1, 0))[i]
    for q, (x, w, h, giro_) in enumerate(((-0.32, 0.8, 1.2, 0), (0.28, 0.74, 0.96, 1.5), (-0.14, 0.64, 0.72, -2))):
        z = -0.13 + q * 0.105
        with p.frame(x, 0.0, z, 0, -8.5 - q, giro_):
            cx(p, -w / 2, 0.012, 0, w / 2, h, 0.028, 'Canvas', 0.004)
            for x0, x1, y0, y1 in ((-w / 2, w / 2, 0.012, 0.055), (-w / 2, w / 2, h - 0.045, h), (-w / 2, -w / 2 + 0.045, 0.05, h - 0.04), (w / 2 - 0.045, w / 2, 0.05, h - 0.04)): cx(p, x0 * 0.985, y0 + (0.004 if y0 < h / 2 else -0.004), -0.014, x1 * 0.985, y1 - 0.004, 0.006, 'WoodLight', 0)
            if q != 1:
                for x0, x1, y0, y1 in ((-w / 2 - 0.03, w / 2 + 0.03, 0.0, 0.04), (-w / 2 - 0.03, w / 2 + 0.03, h - 0.035, h + 0.005), (-w / 2 - 0.03, -w / 2 + 0.012, 0.0, h), (w / 2 - 0.012, w / 2 + 0.03, 0.0, h)): cx(p, x0, y0, -0.004, x1, y1, 0.044, ('WoodDark', None, 'BrassDark')[q], 0.007)
            with p.frame(0, 0.014, 0): pintura(p, w - 0.014, h - 0.03, temas[q], 0.0285)
    for q, (cor, x, z) in enumerate((('ClothRed', 0.44, 0.16), ('ClothBlue', 0.6, 0.13), ('BlossomYellow', 0.5, 0.0))):
        tor(p, [(0.074, 0), (0.077, 0.006), (0.074, 0.012), (0.074, 0.145), (0.079, 0.15), (0.079, 0.158), (0.066, 0.158), (0.064, 0.146)], 'SteelGrayLight', 16, (x, 0, z), tampas=(True, False)), tor(p, [(0.066, 0.14), (0.065, 0.1465)], cor, 16, (x, 0, z))
        tor(p, [(0.0755, 0.035), (0.0755, 0.115)], cor, 16, (x, 0, z), tampas=(False, False)), tor(p, [(0.0762, 0.06), (0.0762, 0.09)], 'EyeWhite', 16, (x, 0, z), tampas=(False, False))
        tubo(p, [(x + math.cos(a) * 0.081, 0.13 - 0.075 * math.sin(a), z + 0.02 + 0.03 * math.sin(a)) for a in [math.pi * k / 7 for k in range(8)]], 0.003, 'SteelGrayDark', 4, em='d')
        for k in range(2): cx(p, x + 0.02 + k * 0.022, 0.1 - k * 0.03, z + 0.07, x + 0.032 + k * 0.022, 0.156, z + 0.079, cor, 0, 'd')
        if q < 2: tubo(p, [(x - 0.03, 0.12, z), (x + 0.03, 0.31, z - 0.02)], [0.006, 0.008], 'WoodLight', 6), tubo(p, [(x - 0.034, 0.1, z), (x - 0.028, 0.14, z)], 0.012, 'SteelGrayDark', 6)
    pele(p, [[(0.2 + u * 0.22 + 0.02 * math.sin(v * 9), 0.012 + 0.018 * abs(math.sin(u * 5 + v * 7)), 0.14 + v * 0.16) for v in (0, 0.33, 0.66, 1)] for u in (0, 0.25, 0.5, 0.75, 1)], lambda a, j: ('EyeWhite', 'ClothRed', 'EyeWhite', 'ClothBlue')[(a * 2 + j * 3) % 4], 0.008)


@cid('mato_escultura', 1.16, 0.96, 2.42, 'escultura de quintal: argolas, sereia ou totem de mosaico', fora=True, variantes=3)
def matoEscultura(p, rng, i):
    macio(p, -0.45, 0, -0.42, 0.45, 0.09, 0.42, 'Concrete', 0.05, 0.02, 3), macio(p, -0.38, 0.08, -0.36, 0.38, 0.4, 0.36, 'Concrete', 0.04, 0.03, 3), macio(p, -0.41, 0.38, -0.39, 0.41, 0.45, 0.39, 'CastleStoneLight', 0.05, 0.02, 3)
    macio(p, -0.16, 0.2, 0.35, 0.16, 0.3, 0.37, 'Brass', 0.015, 0.004, 2, 1, eixo='z'), p.texto(('ELOS', 'SEREIA', 'CARAS')[i], (0, 0.25, 0.371), 0.05, 'WoodDark', largura=0.26)
    if i == 0:
        tor(p, [(0.12, 0.44), (0.09, 0.47), (0.05, 0.52)], 'SteelGrayDark', 14)
        for r, y, giro_, cor, tomba in ((0.5, 1.02, 20, 'TimberRed', 0), (0.34, 1.62, 100, 'BlossomYellow', 6), (0.22, 2.07, 50, 'ClothBlue', -8)):
            with p.frame(0, y, 0, giro_, 0, tomba): aro(p, (0, 0, 0), r, 0.062, cor, 'z', 36, 12)
        for y, g in ((1.4, 60), (1.9, 75)): bolha(p, (0, y, 0), 0.075, 'SteelGrayLight', 12, 8)
    elif i == 1:
        m = 'Marble'
        pedra = lambda r, y, s: [(math.cos(math.tau * q / 11) * r * (1 + 0.14 * math.sin(q * 2.1 + s)), y + 0.02 * math.sin(q * 1.7 + s), math.sin(math.tau * q / 11) * r * 0.86 * (1 + 0.14 * math.cos(q * 1.6 + s))) for q in range(11)]
        p.aneis([pedra(0.36, 0.445, 0), pedra(0.37, 0.58, 0.3), pedra(0.3, 0.78, 1), pedra(0.2, 0.88, 1.6)], lambda k, q: ('RockMid', 'RockLight', 'TundraRock')[(k * 2 + q) % 3])
        cauda = spline([(0.02, 1.12, -0.02), (0.05, 0.95, 0.08), (0.22, 0.86, 0.24), (0.38, 0.68, 0.24), (0.42, 0.54, 0.06), (0.38, 0.6, -0.16)], 4)
        raios = [0.135, 0.15, 0.155, 0.15, 0.145, 0.14, 0.135, 0.128, 0.12, 0.112, 0.104, 0.096, 0.088, 0.08, 0.072, 0.064, 0.056, 0.048, 0.042, 0.038, 0.034]
        p.aneis(molduras_(cauda, raios, 12), lambda k, q: ('Verdigris', 'LabTeal')[(k + q) % 2], liso=True)
        fim = cauda[-1]
        for s in (-1, 1): pele(p, [[(fim.x + s * 0.0, fim.y - 0.02, fim.z), (fim.x + s * 0.0, fim.y + 0.03, fim.z)], [(fim.x + s * 0.1, fim.y + 0.02, fim.z - 0.08), (fim.x + s * 0.06, fim.y + 0.12, fim.z - 0.07)], [(fim.x + s * 0.15, fim.y + 0.06, fim.z - 0.14), (fim.x + s * 0.12, fim.y + 0.17, fim.z - 0.12)], [(fim.x + s * 0.19, fim.y + 0.14, fim.z - 0.17), (fim.x + s * 0.17, fim.y + 0.2, fim.z - 0.15)]], 'Verdigris', 0.014)
        oval_ = lambda y, w, d, x=0.0, z=0.0, k=14: [(x + math.cos(math.tau * q / k) * w, y, z + math.sin(math.tau * q / k) * d) for q in range(k)]
        p.aneis([oval_(1.06, 0.14, 0.11, 0.02, -0.01), oval_(1.16, 0.135, 0.1, 0.01, -0.02), oval_(1.28, 0.1, 0.078, 0, -0.025), oval_(1.4, 0.125, 0.09, 0, -0.02), oval_(1.52, 0.165, 0.095, 0, -0.02), oval_(1.6, 0.16, 0.075, 0, -0.025), oval_(1.65, 0.075, 0.055, 0, -0.025), oval_(1.7, 0.046, 0.045, 0, -0.02), oval_(1.78, 0.045, 0.045, 0, -0.01)], m, liso=True)
        for s in (-1, 1):
            bolha(p, (s * 0.068, 1.455, 0.06), (0.06, 0.058, 0.05), 'BlossomPink', 12, 8)
            for k in range(4): tubo(p, [(s * 0.068, 1.41, 0.1), (s * 0.068 + (k - 1.5) * 0.028, 1.5, 0.095)], 0.004, 'EyeWhite', 4, em='d')
        tubo(p, spline([(-0.155, 1.57, -0.02), (-0.27, 1.45, 0.05), (-0.33, 1.27, 0.09), (-0.28, 1.08, 0.12), (-0.24, 0.93, 0.13)], 3), [0.05, 0.047, 0.044, 0.042, 0.04, 0.038, 0.036, 0.034, 0.032, 0.03, 0.028, 0.026, 0.032], m, 9), bolha(p, (-0.235, 0.9, 0.135), (0.035, 0.028, 0.05), m, 9, 6)
        tubo(p, spline([(0.155, 1.57, -0.02), (0.3, 1.6, 0.06), (0.36, 1.76, 0.12), (0.28, 1.95, 0.13)], 3), [0.05, 0.046, 0.043, 0.041, 0.039, 0.036, 0.034, 0.031, 0.029, 0.03], m, 9)
        tor(p, [(0.012, -0.06), (0.05, 0.0), (0.075, 0.06), (0.06, 0.1), (0.02, 0.12)], 'BlossomPink', 12, (0.27, 1.99, 0.135)), tubo(p, [(0.27 + math.cos(t * 1.1) * 0.05 * (1 - t / 14), 2.05 + t * 0.006, 0.135 + math.sin(t * 1.1) * 0.05 * (1 - t / 14)) for t in range(12)], 0.012, 'BlossomPink', 5)
        bolha(p, (0, 1.88, 0.0), (0.088, 0.112, 0.098), m, 16, 12), bolha(p, (0, 1.865, 0.095), (0.014, 0.02, 0.016), m, 8, 6)
        for s in (-1, 1): bolha(p, (s * 0.034, 1.89, 0.084), (0.015, 0.009, 0.008), 'EyeBlack', 8, 5)
        bolha(p, (0, 1.828, 0.084), (0.02, 0.008, 0.009), 'HullRed', 8, 5)
        cabelo = 'ClothOrange'
        p.aneis([[(math.cos(math.radians(a)) * w, y - 0.03 * max(0, math.sin(math.radians(a))) , z0 + math.sin(math.radians(a)) * d) for a in range(0, 360, 26)] for y, w, d, z0 in ((1.2, 0.02, 0.02, -0.16), (1.3, 0.12, 0.05, -0.15), (1.5, 0.165, 0.065, -0.12), (1.7, 0.13, 0.07, -0.075), (1.86, 0.115, 0.095, -0.03), (1.95, 0.105, 0.105, -0.008), (2.01, 0.07, 0.075, -0.008), (2.03, 0.01, 0.01, -0.008))], cabelo, liso=True)
        for s in (-1, 1): tubo(p, spline([(s * 0.07, 1.96, 0.05), (s * 0.115, 1.85, 0.05), (s * 0.12, 1.7, 0.03), (s * 0.15, 1.5, 0.07), (s * 0.12, 1.36, 0.085)], 3), [0.022, 0.028, 0.03, 0.032, 0.034, 0.035, 0.035, 0.034, 0.033, 0.03, 0.026, 0.02, 0.008], cabelo, 7)
        for q in range(5): p.prisma([(math.sin(math.tau * k / 10) * (0.032 if k % 2 == 0 else 0.013) - 0.08 + q * 0.04, 1.985 + 0.022 * (1 - abs(q - 2) / 2) + math.cos(math.tau * k / 10) * (0.032 if k % 2 == 0 else 0.013)) for k in range(10)], 'z', 0.07 - 0.012 * abs(q - 2), 0.086 - 0.012 * abs(q - 2), 'Gold') if q in (0, 2, 4) else bolha(p, (-0.08 + q * 0.04, 1.985, 0.074), 0.014, 'EyeWhite', 7, 5)
    else:
        cores = ('LabTeal', 'BlossomYellow', 'ClothRed', 'EyeWhite', 'ClothNavy', 'ClothOrange')
        for b in range(3):
            y0, r = 0.45 + b * 0.55, 0.31 - b * 0.03
            n, m = 18, 5
            P = lambda q, y, e=0.0: (math.cos(math.tau * q / n) * (r + e + 0.025 * math.sin(math.pi * (y - y0) / 0.55)), y, math.sin(math.tau * q / n) * (r + e + 0.025 * math.sin(math.pi * (y - y0) / 0.55)))
            tor(p, [(r - 0.012, y0), (r + 0.008, y0 + 0.275), (r - 0.012, y0 + 0.55)], 'Concrete', n)
            for k in range(m):
                for q in range(n):
                    ya, yb = y0 + 0.03 + k * 0.1, y0 + 0.03 + (k + 1) * 0.1 - 0.008
                    f = [P(q + 0.05 + 0.5 * (k % 2), ya), P(q + 0.05 + 0.5 * (k % 2), yb), P(q + 0.95 + 0.5 * (k % 2), yb), P(q + 0.95 + 0.5 * (k % 2), ya)]
                    p.k.face(f, cores[(k * 2 + q * (1 + b) + rng.randrange(2)) % 6])
            tor(p, [(r + 0.02, y0 + 0.53), (r + 0.045, y0 + 0.545), (r + 0.02, y0 + 0.56)], 'AgedGold', n)
            for s in (-1, 1):
                ex, ey = s * 0.105, y0 + 0.36
                ez = math.sqrt(r * r - ex * ex)
                with p.frame(ex, ey, ez, s * 22): tor(p, [(0.07, 0.0), (0.078, 0.03), (0.06, 0.042)], ('AgedGold', 'ClothNavy', 'LabTeal')[b], 18, (0, 0, 0), 'z'), tor(p, [(0.056, 0.035), (0.03, 0.055), (0.004, 0.058)], 'EyeWhite', 16, (0, 0, 0), 'z'), tor(p, [(0.026, 0.05), (0.02, 0.066), (0.004, 0.068)], 'Black', 12, (s * -0.008, -0.004, 0), 'z')
                with p.frame(s * (r + 0.02), y0 + 0.3, 0, 90 * s): p.prisma([(-0.07, -0.1), (0.05, -0.08), (0.08, 0.02), (0.03, 0.12), (-0.05, 0.1)], 'z', -0.05, 0.04, cores[(b * 2 + 1) % 6], encolhe=0.015)
            p.aneis([[(x * w, y0 + yy, r + z) for x, z in ((-1, 0.0), (-0.5, d), (0.5, d), (1, 0.0))] for yy, w, d in ((0.2, 0.05, 0.07), (0.24, 0.055, 0.1), (0.36, 0.026, 0.05), (0.42, 0.02, 0.012))], 'BlossomYellow' if b != 0 else 'ClothOrange')
            p.aneis([[(math.cos(math.radians(a)) * 0.115 * e, y0 + 0.12 + math.sin(math.radians(a)) * 0.05 * e, math.sqrt(max(0.01, r * r - (math.cos(math.radians(a)) * 0.115 * e) ** 2)) + z) for a in range(0, 360, 30)] for e, z in ((1.0, 0.0), (1.0, 0.032), (0.72, 0.036), (0.66, 0.012))], lambda k, q: 'ClothRed' if k < 2 else 'Black')
            for q in range(4): cx(p, -0.055 + q * 0.03, y0 + 0.12, r + 0.008, -0.031 + q * 0.03, y0 + 0.146, r + 0.03, 'EyeWhite', 0)
        for q in range(7):
            g = math.radians(-75 + q * 25)
            with p.frame(0, 2.08, 0, 0, 0, math.degrees(g)): p.prisma([(-0.035, 0.0), (0.035, 0.0), (0.045, 0.2), (0.0, 0.31), (-0.045, 0.2)], 'z', -0.02, 0.02, cores[q % 6], encolhe=0.006), tor(p, [(0.018, 0.018), (0.014, 0.027)], 'EyeWhite', 10, (0, 0.2, 0), 'z')
        bolha(p, (0, 2.1, 0), 0.12, 'AgedGold', 16, 10)


@cid('mato_galinheiro', 2.76, 2.36, 2.20, 'galinheiro de tela com ninhos e rampa; porta em +z', fora=True, frente=0.6)
def matoGalinheiro(p, rng, i):
    for x in (-1.25, -0.1, 1.25):
        for z in (-0.8, 0.8): galho(p, (x, 0, z), (x, 1.74 if z > 0 else 1.96, z), 0.052, 0.046, 'BarkDark', 0.006, 9, rng)
    cx(p, -1.27, 0.5, -0.82, -0.08, 0.56, 0.82, 'PlankDark', 0.01)
    for x in (-1.1, -0.3): cx(p, x - 0.04, 0.42, -0.8, x + 0.04, 0.5, 0.8, 'WoodDark', 0.008)
    for q in range(6):
        y0, y1 = 0.54 + q * 0.2, 0.735 + q * 0.2
        cor = ('TimberRed', 'HullRed')[q % 3 == 1]
        cx(p, -1.285, y0, -0.8, -1.25, min(y1, 1.72), 0.8, cor, 0.007), cx(p, -1.25, y0, -0.84, -0.1, y1 if q < 5 else 1.9, -0.805, cor, 0.007), cx(p, -0.115, y0, -0.8, -0.085, y1, -0.1, cor, 0.007), cx(p, -0.115, y0, 0.32, -0.085, y1, 0.8, cor, 0.007)
        if q in (0, 5): cx(p, -1.25, y0, 0.805, -0.1, y1, 0.84, cor, 0.007)
    for q in range(4): cx(p, -1.23 + q * 0.375, 0.56, 0.3, -1.205 + q * 0.375, 1.02, 0.82, 'PlankLight', 0.006)
    cx(p, -1.23, 1.0, 0.28, -0.1, 1.03, 0.84, 'PlankLight', 0.006), cx(p, -1.23, 0.56, 0.28, -0.1, 0.68, 0.3, 'PlankLight', 0.004)
    for q in range(3):
        x = -1.02 + q * 0.375
        for k in range(16):
            a = k * 2.4
            r = 0.05 + 0.1 * (k / 16)
            with p.frame(x + math.cos(a) * r, 0.6 + 0.022 * (k % 3), 0.55 + math.sin(a) * r * 1.2, math.degrees(-a) + 90, rng.uniform(-12, 12)): ripa(p, (-0.08, 0, 0), (0.08, 0.02, 0), 0.016, 0.012, ('Hay', 'HayDark', 'DryBush')[k % 3], 0)
        tor(p, [(0.15, 0.565), (0.16, 0.6), (0.13, 0.64), (0.08, 0.61), (0.01, 0.6)], ('Hay', 'HayDark')[q % 2], 12, (x, 0, 0.55))
        for k in range((2, 0, 3)[q]): bolha(p, (x - 0.035 + k * 0.045, 0.645, 0.54 + 0.03 * (k % 2)), (0.026, 0.024, 0.034), ('EyeWhite', 'PlasterPeach')[k % 2], 10, 7)

    def tela(a, b, alto, n):
        a, b = Vector(a), Vector(b)
        L = (b - a).length
        passo = L / n
        sobe = max(1, round(alto / passo))
        for q in range(-sobe, n):
            for vira in (0, 1):
                u0, u1, y0, y1 = q, q + sobe, 0.0, alto
                if u0 < 0: y0, u0 = -u0 / sobe * alto, 0
                if u1 > n: y1, u1 = alto * (n - q) / sobe, n
                if u1 - u0 < 0.05: continue
                f = (lambda u: a.lerp(b, u / n)) if not vira else (lambda u: b.lerp(a, u / n))
                p.d.tube(f(u0) + Vector((0, 0.05 + y0, 0.0)), f(u1) + Vector((0, 0.05 + y1, 0.0)), 0.0045, None, 3, 'SteelGrayLight', (False, False), False)
    tela((-0.1, 0, -0.8), (1.25, 0, -0.8), 1.62, 9), tela((1.25, 0, -0.8), (1.25, 0, 0.8), 1.62, 11), tela((-0.1, 0, 0.8), (0.42, 0, 0.8), 1.62, 4)
    for y in (0.06, 1.68):
        for a, b in (((-0.1, y, 0.8), (1.25, y, 0.8)), ((1.25, y, -0.8), (1.25, y, 0.8)), ((-0.1, y, -0.8), (1.25, y, -0.8))):
            if y < 1 and a[2] == 0.8 and b[2] == 0.8: b = (0.45, y, 0.8)
            ripa(p, a, b, 0.05, 0.06, 'WoodDark', 0.01)
    ripa(p, (0.45, 0.0, 0.8), (0.45, 1.68, 0.8), 0.05, 0.05, 'WoodDark', 0.01)
    with p.frame(1.21, 0.0, 0.84, 24):
        for a, b in (((-0.72, 0.1, 0), (0, 0.1, 0)), ((-0.72, 1.58, 0), (0, 1.58, 0)), ((-0.72, 0.85, 0), (0, 0.85, 0)), ((-0.72, 0.08, 0), (-0.72, 1.6, 0)), ((0, 0.08, 0), (0, 1.6, 0)), ((-0.7, 0.12, 0), (-0.02, 0.83, 0))): ripa(p, a, b, 0.03, 0.05, 'WoodLight', 0.007)
        tela((-0.7, 0.05, 0), (-0.02, 0.05, 0), 1.45, 5)
        for y in (0.3, 1.35): cx(p, -0.02, y, -0.02, 0.05, y + 0.08, 0.02, 'SteelGrayDark', 0)
        cx(p, -0.76, 0.86, 0.01, -0.68, 0.9, 0.04, 'SteelGrayDark', 0)
    for y, z in ((0.85, -0.45), (1.15, -0.15)): galho(p, (-0.1, y, z), (1.25, y, z), 0.024, 0.022, 'BarkLight', 0.01, 8, rng)
    ripa(p, (0.86, 0.02, 0.1), (-0.12, 0.55, 0.1), 0.28, 0.026, 'PlankLight', 0.006)
    for q in range(7):
        t = (q + 0.6) / 7.4
        ripa(p, (0.86 - 0.98 * t, 0.045 + 0.53 * t, -0.03), (0.86 - 0.98 * t, 0.045 + 0.53 * t, 0.23), 0.022, 0.016, 'WoodDark', 0)
    n = 9
    for q in range(n):
        x0, x1 = -1.36 + 2.72 * q / n, -1.36 + 2.72 * (q + 1) / n
        cor = ('MetalLight', 'Rust', 'SteelGrayLight')[(q * 2 + q // 3) % 3]
        pele(p, [[(x0 + (x1 - x0 + 0.02) * k / 6, y + 0.014 * math.cos(math.pi * k), z) for k in range(7)] for y, z in ((1.76, 1.04), (2.08, -1.04))], cor, 0.012)
    for z, y in ((0.8, 1.77), (-0.8, 2.0)): ripa(p, (-1.32, y, z), (1.32, y, z), 0.05, 0.06, 'WoodDark', 0.01)
    with p.frame(0.85, 0, -0.42):
        tor(p, [(0.13, 0), (0.15, 0.03), (0.14, 0.035), (0.09, 0.02), (0.08, 0.02), (0.075, 0.2), (0.05, 0.25), (0.02, 0.26)], 'ClothRed', 18), aro(p, (0, 0.28, 0), 0.025, 0.006, 'SteelGrayDark', 'z', 10, 5)
    for q in range(24): cx(p, 0.1 + (q * 7 % 11) * 0.09, 0, -0.65 + (q * 5 % 13) * 0.1, 0.125 + (q * 7 % 11) * 0.09, 0.008, -0.638 + (q * 5 % 13) * 0.1, ('HayDark', 'BlossomYellow')[q % 2], 0)


@cid('mato_bananeira', 2.46, 2.25, 2.54, 'touceira de bananeira', solido=[(-0.25, 0, -0.25, 0.25, 1.8, 0.25)], pegada=(-0.45, 0, -0.45, 0.45, 2.0, 0.45), fora=True, variantes=2, centra='')
def matoBananeira(p, rng, i): fm.bananeiraDe(p, ((0.0, 0.04, 1.8), (0.3, -0.12, 1.4), (-0.22, -0.24, 1.0)), 8 + i, 7, 0 if i == 0 else -1, 6)


@cid('mato_rede', 3.06, 1.08, 1.86, 'rede de dormir armada em dois mourões; comprida em x', solido=[(-1.45, 0, -0.1, -1.25, 1.6, 0.1), (1.25, 0, -0.1, 1.45, 1.6, 0.1), (-0.8, 0.3, -0.35, 0.8, 0.62, 0.35)], fora=True, variantes=3, centra='')
def matoRede(p, rng, i):
    from OFICINA_acervo_ilha_estrada import redeDescanso
    a, c, d = (('ClothRed', 'EyeWhite', 'ClothNavy'), ('LabTeal', 'BlossomYellow', 'EyeWhite'), ('ClothOrange', 'ClothNavy', 'BlossomYellow'))[i]
    for s in (-1, 1):
        galho(p, (s * 1.4, 0, 0), (s * 1.37, 1.84, 0), 0.085, 0.07, 'BarkDark', 0.006, 11, rng), tor(p, [(0.13, 0), (0.12, 0.04), (0.08, 0.06)], 'RockMid', 9, (s * 1.4, 0, 0), liso=False)
        for q in range(3): aro(p, (s * 1.377, 1.42 + q * 0.024, 0), 0.081, 0.013, 'Rope', 'y', 12, 5)
    redeDescanso(p, a, c, d, 1.29, 1.44, 0.46, 0.46)


@cid('lareira_suspensa', 1.18, 1.18, 3.08, 'lareira redonda de aço pendurada, dos anos 70', solido=[(-0.45, 0, -0.45, 0.45, 1.5, 0.45)], frente=0.5)
def lareiraSuspensa(p, rng, i):
    p.torno([(0.58, 0.0), (0.6, 0.05), (0.52, 0.09)], 'CastleStoneDark', 16)
    p.torno([(0.2, 0.09), (0.12, 0.3), (0.34, 0.46), (0.5, 0.56), (0.52, 0.62), (0.46, 0.62), (0.3, 0.54)], 'MetalDark', 14, tampas=(True, True))
    for q in range(3): p.barra((math.cos(q * 2.1) * 0.46, 0.6, math.sin(q * 2.1) * 0.46), (math.cos(q * 2.1) * 0.46, 1.1, math.sin(q * 2.1) * 0.46), 0.03, 0.03, 'MetalDark')
    p.torno([(0.5, 1.08), (0.52, 1.14), (0.3, 1.5), (0.13, 1.75), (0.12, 3.08)], 'TimberRed', 14, tampas=(True, False))
    for q in range(4): tora(p, (math.cos(q * 0.8) * 0.26, 0.58 + q * 0.025, math.sin(q * 0.8) * 0.26), (-math.cos(q * 0.8) * 0.26, 0.6 + q * 0.025, -math.sin(q * 0.8) * 0.26), 0.04, 'BarkDark', lados=5)


@cid('mato_vitrola', 1.88, 0.58, 1.06, 'móvel baixo com vitrola, discos e vaso', tampos=[(0.66, 0.15, 0.9, -0.22, 0.22)], frente=0.5, fundo=True)
def matoVitrola(p, rng, i):
    macio(p, -0.92, 0.2, -0.24, 0.92, 0.66, 0.24, 'WoodDark', 0.02, 0.014, 2, 2)
    cx(p, -0.88, 0.235, 0.2, 0.88, 0.625, 0.244, 'BarkDark', 0)
    for x0, cor in ((-0.875, 'WoodLight'), (0.32, 'WoodLight')):
        cx(p, x0, 0.24, 0.225, x0 + 0.555, 0.62, 0.252, cor, 0.006)
        for q in range(9): cx(p, x0 + 0.02 + q * 0.0585, 0.255, 0.25, x0 + 0.02 + q * 0.0585 + 0.045, 0.605, 0.262, cor, 0.005)
        tor(p, [(0.012, 0.25), (0.012, 0.27), (0.022, 0.275), (0.02, 0.288)], 'Brass', 12, (x0 + (0.5 if x0 < 0 else 0.055), 0.43, 0), 'z')
    for y0, y1 in ((0.24, 0.36), (0.368, 0.488), (0.496, 0.62)): cx(p, -0.305, y0, 0.225, 0.305, y1, 0.256, 'BlossomYellow', 0.006), macio(p, -0.07, (y0 + y1) / 2 - 0.01, 0.252, 0.07, (y0 + y1) / 2 + 0.01, 0.272, 'Brass', 0.008, 0.005, 2, 1, eixo='z')
    for x in (-0.78, 0.78):
        for z in (-0.16, 0.15): tubo(p, [(x * 1.07, 0.0, z * 1.25), (x * 0.985, 0.27, z * 0.96)], [0.013, 0.027], 'WoodLight', 10), tor(p, [(0.018, 0), (0.0175, 0.035)], 'Brass', 10, (x * 1.068, 0, z * 1.24))
    macio(p, -0.87, 0.67, -0.21, -0.3, 0.79, 0.2, 'ClothRed', 0.02, 0.01, 2), macio(p, -0.875, 0.76, -0.215, -0.295, 0.772, 0.205, 'SteelGrayLight', 0.02, 0.002, 2, 1)
    for x in (-0.8, -0.37): tor(p, [(0.02, 0.66), (0.02, 0.675)], 'Rubber', 8, (x, 0, 0.12))
    c = (-0.62, 0, -0.01)
    tor(p, [(0.168, 0.79), (0.168, 0.806), (0.16, 0.81)], 'SteelGrayLight', 30, c), tor(p, [(0.158, 0.809), (0.158, 0.815), (0.12, 0.817), (0.118, 0.815), (0.09, 0.817), (0.088, 0.815), (0.055, 0.817)], 'Black', 30, c), tor(p, [(0.053, 0.815), (0.051, 0.819)], 'ClothOrange', 18, c), tor(p, [(0.005, 0.818), (0.003, 0.83)], 'SteelGrayLight', 6, c)
    tor(p, [(0.032, 0.788), (0.03, 0.815), (0.018, 0.835)], 'SteelGrayDark', 14, (-0.37, 0, -0.13)), tubo(p, [(-0.37, 0.845, -0.17), (-0.37, 0.845, 0.02), (-0.45, 0.828, 0.075)], 0.006, 'SteelGrayLight', 6, 0.05), cx(p, -0.47, 0.818, 0.06, -0.44, 0.832, 0.092, 'ClothBlack', 0)
    for q in range(2): tor(p, [(0.016, 0.788), (0.014, 0.805)], ('EyeWhite', 'ClothBlack')[q], 10, (-0.4 + q * 0.05, 0, 0.16))
    for s in (-1, 1): cx(p, -0.6 + s * 0.2, 0.78, -0.225, -0.56 + s * 0.2, 0.8, -0.2, 'SteelGrayDark', 0)
    for x in (-0.245, 0.09): tubo(p, [(x, 0.665, -0.16), (x, 0.86, -0.16), (x, 0.86, 0.1), (x, 0.665, 0.1)], 0.006, 'Brass', 6, 0.03)
    for q in range(12):
        x, h = -0.232 + q * 0.026, 0.96 + 0.012 * ((q * 5) % 3)
        cx(p, x, 0.664, -0.18, x + 0.02, h, 0.12, ('ClothRed', 'EyeWhite', 'LabTeal', 'Black', 'BlossomYellow', 'ClothPink')[(q * 5) % 6], 0), cx(p, x + 0.004, 0.72, 0.119, x + 0.016, h - 0.05, 0.1215, 'PlasterCream', 0)


@cid('mato_pilao', 0.98, 0.58, 1.54, 'pilão de madeira com mão de pilão e gamela', fora=True)
def matoPilao(p, rng, i):
    c = (-0.2, 0, 0)
    tor(p, [(0.215, 0), (0.235, 0.02), (0.235, 0.09), (0.2, 0.12), (0.14, 0.24), (0.125, 0.3), (0.14, 0.36), (0.22, 0.5), (0.255, 0.62), (0.262, 0.78), (0.25, 0.8), (0.205, 0.795), (0.19, 0.74), (0.12, 0.6), (0.02, 0.56)], lambda k, q: 'LogEnd' if k in (10, 11) else 'WoodDark' if k > 11 else ('BarkLight', 'WoodLight')[(q // 3) % 2], 24, c)
    for y, r in ((0.3, 0.129), (0.7, 0.262)): tor(p, [(r, y - 0.012), (r + 0.008, y), (r, y + 0.012)], 'WoodDark', 24, c, tampas=(False, False))
    tor(p, [(0.185, 0.7), (0.15, 0.73), (0.004, 0.745)], 'BlossomYellow', 18, c)
    with p.frame(-0.18, 0.7, 0.02, 0, 0, 5): tor(p, [(0.045, -0.06), (0.058, -0.02), (0.056, 0.14), (0.035, 0.2), (0.026, 0.28), (0.024, 0.5), (0.03, 0.58), (0.05, 0.64), (0.056, 0.72), (0.05, 0.8), (0.03, 0.825)], 'WoodLight', 16)
    g = (0.28, 0, 0.05)
    tor(p, [(0.11, 0), (0.13, 0.01), (0.19, 0.06), (0.205, 0.085), (0.2, 0.095), (0.185, 0.085), (0.12, 0.035), (0.01, 0.028)], 'PlankLight', 24, g)
    for q in range(26):
        a, r = q * 2.4, 0.028 * math.sqrt(q)
        bolha(p, (g[0] + math.cos(a) * r, 0.055 + 0.03 * (1 - r / 0.15) + 0.004 * (q % 3), g[2] + math.sin(a) * r), (0.02, 0.014, 0.017), ('BlossomYellow', 'BlossomYellowDark', 'HotSpark')[q % 3], 7, 4)
    for q in range(2):
        with p.frame(0.12 + q * 0.09, 0.022, 0.24 - q * 0.02, 30 + q * 40): tor(p, [(0.006, -0.08), (0.02, -0.07), (0.022, 0.0), (0.018, 0.06), (0.005, 0.085)], lambda k, s: ('BlossomYellow', 'Gold')[(k + s) % 2], 10, (0, 0, 0), 'z', liso=False), pele(p, [[(-0.02, 0.0, -0.05), (0.0, 0.014, -0.05), (0.02, 0.0, -0.05)], [(-0.016, 0.0, -0.12), (0.0, 0.01, -0.12), (0.016, 0.0, -0.12)]], 'CropGreen', 0.004)


@cid('mato_mapa_trilha', 2.58, 1.02, 2.62, 'painel de trilhas do parque com telhadinho e bichos; leitor em +z', fora=True, frente=0.6, solido=[(-1.05, 0, -0.12, 1.05, 2.2, 0.12)], centra='')
def matoMapaTrilha(p, rng, i):
    for x in (-0.99, 0.99):
        tubo(p, [(x, 0, 0), (x, 2.3, 0)], [0.085, 0.074], 'BarkLight', 12), tor(p, [(0.13, 0), (0.12, 0.05), (0.08, 0.075)], 'RockMid', 9, (x, 0, 0), liso=False)
        for s in (-1, 1): ripa(p, (x, 1.95, 0), (x, 2.28, s * 0.36), 0.05, 0.05, 'WoodDark', 0.01)
    for y in (0.8, 2.06): cx(p, -0.99, y - 0.045, -0.05, 0.99, y + 0.045, 0.05, 'WoodDark', 0.012)
    cx(p, -0.92, 0.84, -0.03, 0.92, 2.02, 0.02, 'PaintGreen', 0.0)
    cx(p, -0.915, 0.845, -0.044, 0.915, 2.015, -0.028, 'PlankDark', 0)
    for q in range(1, 6): cx(p, -0.92, 0.84 + q * 0.197 - 0.004, -0.049, 0.92, 0.84 + q * 0.197 + 0.004, -0.04, 'BarkDark', 0)
    letreiro(p, 'TRILHAS DO PARQUE', (0, 1.915, 0.026), 0.1, 'EyeWhite', 'PineDark', 0.008, 'k', 1.5, 0.02)
    for x0, x1, y0, y1 in ((-0.24, 0.88, 0.88, 1.8),): cx(p, x0 - 0.02, y0 - 0.02, 0.018, x1 + 0.02, y1 + 0.02, 0.032, 'WoodLight', 0.005), cx(p, x0, y0, 0.03, x1, y1, 0.036, 'GlacierBlue', 0)
    formas = [([(-0.236, 0.884), (0.876, 0.884), (0.876, 1.796), (-0.236, 1.796)], 'GlacierBlue')]

    def f(pts, cor):
        formas.append((pts, cor))
    ilha = lambda e, g=0: [(0.33 + math.cos(a) * 0.44 * e * (1 + 0.15 * math.sin(a * 3 + 1 + g)), 1.33 + math.sin(a) * 0.35 * e * (1 + 0.13 * math.cos(a * 2 + g))) for a in [math.tau * q / 30 for q in range(30)]]
    f(ilha(1.09), 'WaterShallow'), f(ilha(1.0), 'Sand'), f(ilha(0.93), 'MeadowGrass')
    f([(0.12 + (x - 0.33) * 0.42, 1.42 + (y - 1.33) * 0.5) for x, y in ilha(1, 2)], 'LeafMid'), f([(0.5 + (x - 0.33) * 0.36, 1.22 + (y - 1.33) * 0.4) for x, y in ilha(1, 4)], 'JungleGrassDark'), f([(0.34 + (x - 0.33) * 0.15, 1.36 + (y - 1.33) * 0.17) for x, y in ilha(1, 1)], 'WaterShallow')
    for x, y in ((0.52, 1.5), (0.6, 1.46), (0.45, 1.53)): f([(x - 0.05, y - 0.04), (x + 0.05, y - 0.04), (x, y + 0.055)], 'RockMid'), f([(x - 0.018, y + 0.02), (x + 0.018, y + 0.02), (x, y + 0.055)], 'EyeWhite')
    arte(p, formas, 0.0405)
    z = 0.0425
    for cor, pts in (('ClothRed', [(0.0, 1.22), (0.12, 1.3), (0.24, 1.24), (0.4, 1.2), (0.52, 1.28), (0.66, 1.4)]), ('BlossomYellow', [(0.12, 1.3), (0.1, 1.44), (0.22, 1.54), (0.4, 1.5), (0.5, 1.44)]), ('EyeWhite', [(0.4, 1.2), (0.42, 1.08), (0.3, 1.04)])):
        linha = spline([(x, y, z) for x, y in pts], 5)
        for k in range(0, len(linha) - 1, 2): ripa(p, linha[k], linha[k + 1], 0.016, 0.004, cor, 0)
        for x, y in (pts[0], pts[-1]): tor(p, [(0.022, z - 0.002), (0.02, z + 0.006)], cor, 12, (x, y, 0), 'z'), tor(p, [(0.01, z), (0.01, z + 0.0075)], 'EyeWhite', 10, (x, y, 0), 'z')
    with p.frame(0.8, 1.7, z): p.prisma([(0, 0.06), (0.018, 0.0), (0, -0.06), (-0.018, 0.0)], 'z', 0, 0.004, 'HullRed'), p.prisma([(0.05, 0.0), (0.0, 0.014), (-0.05, 0.0), (0, -0.014)], 'z', 0, 0.003, 'ClothNavy'), p.texto('N', (0, 0.083, 0.002), 0.034, 'ClothNavy')
    for q, (nome, km, cor) in enumerate((('PRAIA', '2 KM', 'ClothRed'), ('MIRANTE', '4 KM', 'BlossomYellow'), ('GRUTA', '1 KM', 'EyeWhite'))):
        y = 1.62 - q * 0.3
        macio(p, -0.88, y - 0.125, 0.016, -0.32, y + 0.125, 0.034, 'PlasterCream', 0.025, 0.004, 2, 1, eixo='z')
        cx(p, -0.375, y - 0.1, 0.032, -0.345, y + 0.1, 0.038, cor if cor != 'EyeWhite' else 'WinterShade', 0)
        p.texto(nome, (-0.51, y + 0.06, 0.0355), 0.055, 'WoodDark', largura=0.24), p.texto(km, (-0.51, y - 0.03, 0.0355), 0.04, 'PaintGreen', largura=0.2)
        cx(p, -0.62, y - 0.085, 0.033, -0.4, y - 0.078, 0.036, 'ClothGray', 0)
        bx, by, bz = -0.76, y, 0.035
        g = lambda pts, c, e=0.0: p.prisma([(bx + u, by + v) for u, v in pts], 'z', bz - 0.002, bz + 0.005 + e, c)
        if q == 0:
            g([(math.cos(math.radians(a)) * 0.055, math.sin(math.radians(a)) * 0.04 - 0.005) for a in range(0, 360, 30)], 'CrabRed', 0.004)
            for s in (-1, 1):
                for k in range(3): ripa(p, (bx + s * 0.045, by - 0.015 - k * 0.008, bz + 0.004), (bx + s * (0.085 - k * 0.012), by - 0.04 - k * 0.012, bz + 0.004), 0.006, 0.005, 'CrabRed', 0)
                g([(s * u, v) for u, v in ((0.05, 0.01), (0.085, 0.04), (0.075, 0.08), (0.06, 0.05), (0.05, 0.075), (0.045, 0.04))], 'CrabRed'), rebite(p, bx + s * 0.018, by + 0.04, bz + 0.004, 'z', 0.008, 'Black')
        elif q == 1:
            for s in (-1, 1): g([(0, -0.01), (s * 0.04, 0.045), (s * 0.095, 0.03), (s * 0.08, 0.005), (s * 0.04, 0.0)], ('ClothNavy', 'ClothBlue')[s > 0])
            g([(0.016, 0.04), (0.02, -0.03), (0.0, -0.085), (-0.02, -0.03), (-0.016, 0.04), (0, 0.06)], 'ClothRed', 0.004), g([(0.012, 0.05), (0.032, 0.035), (0.01, 0.025)], 'Gold', 0.006)
        else:
            for s in (-1, 1): g([(0, 0.0), (s * 0.03, 0.04), (s * 0.095, 0.05), (s * 0.08, 0.0), (s * 0.055, 0.012), (s * 0.04, -0.02), (s * 0.02, -0.005)], 'ClothBlack')
            g([(0.018, -0.04), (0.022, 0.02), (0.02, 0.055), (0.008, 0.035), (-0.008, 0.035), (-0.02, 0.055), (-0.022, 0.02), (-0.018, -0.04)], 'SteelGrayDark', 0.004)
    for x, y in ((-0.9, 1.98), (0.9, 1.98), (-0.9, 0.86), (0.9, 0.86)): rebite(p, x, y, 0.02, 'z', 0.014, 'Brass')
    cume, beira = 2.56, 2.2
    for s in (-1, 1):
        for fila in range(3):
            t0, t1 = fila / 3, (fila + 1.25) / 3
            n = 12
            for q in range(n):
                x0 = -1.24 + 2.48 * (q + 0.5 * (fila % 2) * 0.0) / n
                e = rng.uniform(-0.012, 0.012)
                a, b = max(0.0, 1 - t1), 1 - t0
                P = lambda t, h: (cume - (cume - beira) * t + h, s * 0.47 * t)
                (ya, za), (yb, zb) = P(a, 0.012 + 0.0 * fila), P(b, 0.04)
                p.aneis([[(x, ya, za), (x, yb + e, zb + s * e), (x, yb - 0.026 + e, zb - s * 0.006), (x, ya - 0.02, za)] for x in (x0 + 0.004, x0 + 2.48 / n - 0.004)], rng.choice(('RoofShingle', 'RoofShingle', 'WoodDark', 'RoofShingleDark')))
        ripa(p, (-1.2, 2.265, s * 0.36), (1.2, 2.265, s * 0.36), 0.05, 0.05, 'WoodDark', 0.01)
        for x in (-1.0, 0.0, 1.0): ripa(p, (x, 2.545, 0), (x, 2.2, s * 0.45), 0.045, 0.045, 'WoodDark', 0.008)
    ripa(p, (-1.26, 2.6, 0), (1.26, 2.6, 0), 0.1, 0.035, 'WoodDark', 0.01), ripa(p, (-1.16, 2.52, 0), (1.16, 2.52, 0), 0.05, 0.07, 'WoodDark', 0.008)
    for x in (-0.99, 0.99): cx(p, x - 0.04, 2.25, -0.04, x + 0.04, 2.5, 0.04, 'WoodDark', 0.008)


@cid('mato_caiaque', 1.00, 3.48, 1.37, 'dois caiaques no suporte; compridos em z', fora=True)
def matoCaiaque(p, rng, i):
    for z in (-0.9, 0.9):
        for s in (-1, 1): p.bloco(s * 0.45 - 0.035, 0, z - 0.035, s * 0.45 + 0.035, 1.05, z + 0.035, 'WoodDark')
        for y in (0.3, 0.95): p.barra((-0.5, y, z), (0.5, y, z), 0.06, 0.06, 'WoodDark')
    for y, cor, fita in ((0.36, 'ClothOrange', 'EyeWhite'), (1.0, 'BlossomYellow', 'ClothNavy')):
        linhas = [[(math.cos(math.tau * q / 8 + 0.39) * 0.32 * e, y + 0.17 + math.sin(math.tau * q / 8 + 0.39) * 0.17 * e + s, z) for q in range(8)] for z, e, s in ((-1.74, 0.06, 0.12), (-1.2, 0.6, 0.03), (-0.4, 1, 0), (0.4, 1, 0), (1.2, 0.6, 0.03), (1.74, 0.06, 0.12))]
        p.aneis(linhas, lambda a, q, cor=cor, fita=fita: fita if q in (7, 3) else cor, liso=True)
        p.torno([(0.23, y + 0.33), (0.25, y + 0.37), (0.19, y + 0.37), (0.19, y + 0.32)], 'Black', 10, (0, 0, -0.1))


@cid('mato_fumeiro', 1.76, 1.50, 3.06, 'fumeiro de tábua aberto com peixe na fumaça e brasa; boca em +z', fora=True, luz=(0, 0.5, 0.2), brilho=('Fire', 5.0, 1.4), frente=0.7, solido=[(-0.75, 0, -0.6, 0.75, 2.3, 0.6)], centra='')
def matoFumeiro(p, rng, i):
    for x in (-0.68, 0.68):
        for z in (-0.52, 0.52): cx(p, x - 0.055, 0, z - 0.055, x + 0.055, 2.14, z + 0.055, 'WoodDark', 0.012)
    for q in range(6): cx(p, -0.66 + q * 0.22 + 0.004, 0.06, -0.585, -0.44 + q * 0.22 - 0.004, 2.1 + rng.uniform(-0.03, 0.02), -0.55, ('PlankDark', 'DeadWood', 'WoodDark')[q % 3], 0.008)
    for q in range(5):
        for s in (-1, 1): cx(p, s * 0.71, 0.06, -0.55 + q * 0.22 + 0.004, s * 0.745, 2.1 + rng.uniform(-0.03, 0.02), -0.33 + q * 0.22 - 0.004, ('DeadWood', 'PlankDark', 'WoodDark')[(q + s) % 3], 0.008)
    for y in (0.5, 1.8):
        for s in (-1, 1): cx(p, s * 0.742, y, -0.55, s * 0.775, y + 0.09, 0.55, 'WoodDark', 0.008)
        cx(p, -0.7, y, -0.615, 0.7, y + 0.09, -0.582, 'WoodDark', 0.008)
    cx(p, -0.74, 2.08, 0.46, 0.74, 2.18, 0.58, 'WoodDark', 0.012), cx(p, -0.74, 2.08, -0.58, 0.74, 2.18, -0.46, 'WoodDark', 0.012)
    cx(p, -0.6, 0, -0.5, 0.6, 0.26, 0.4, 'Soot', 0)
    for fila in range(3):
        for (x0, x1, z0, z1) in ((-0.64, 0.64, 0.34, 0.46), (-0.64, -0.5, -0.5, 0.34), (0.5, 0.64, -0.5, 0.34)):
            comp = x1 - x0 if x1 - x0 > 0.3 else z1 - z0
            n = round(comp / 0.21)
            for q in range(n):
                a, b = (q + 0.02) / n, (q + 0.98) / n
                cor = ('Brick', 'TimberRed', 'Clay')[(q * 2 + fila) % 3]
                if x1 - x0 > 0.3: cx(p, x0 + comp * a, fila * 0.115, z0, x0 + comp * b, fila * 0.115 + 0.107, z1 + 0.006 * (q % 2), cor, 0.007)
                else: cx(p, x0, fila * 0.115, z0 + comp * a, x1, fila * 0.115 + 0.107, z0 + comp * b, cor, 0.007)
    for q in range(26):
        x, z, r = rng.uniform(-0.44, 0.44), rng.uniform(-0.42, 0.28), rng.uniform(0.035, 0.06)
        p.bola((x, 0.27 + rng.uniform(0, 0.03), z), (r, r * 0.7, r), ('Ember', 'Fire', 'Soot', 'HotSpark', 'Soot')[q % 5], 0, em='g' if q % 5 in (0, 1, 3) else 'k', liso=False, treme=0.2, seed=q)
    for a, b in (((-0.38, 0.33, -0.1), (0.3, 0.36, 0.12)), ((0.36, 0.33, -0.2), (-0.22, 0.4, 0.05)), ((-0.1, 0.32, 0.25), (0.08, 0.42, -0.32))): galho(p, a, b, 0.045, 0.038, 'Soot', 0.006, 8, rng)
    tons = (('CopperWorn', 'ClothBrown', 'BlossomYellowDark'), ('Leather', 'CopperWorn', 'KhakiDark'))
    for y, z in ((1.28, 0.2), (1.9, 0.12), (1.9, -0.26), (1.28, -0.3)):
        galho(p, (-0.72, y, z), (0.72, y, z), 0.018, 0.016, 'BarkDark', 0.004, 7, rng)
        for q in range(6): peixeSeco(p, -0.52 + q * 0.208, y - 0.03, z, 0.34 + 0.05 * (q % 2), 90 + rng.uniform(-20, 20), tons[q % 2], rng)
    for s in (-1, 1):
        for q in range(4):
            x0 = -0.86 + q * 0.43
            pele(p, [[(x0 + 0.45 * k / 6, 2.66 - 0.56 * t + 0.012 * math.cos(math.pi * k), s * (0.02 + 0.74 * t)) for k in range(7)] for t in (0, 1)][::s], ('MetalLight', 'Rust', 'SteelGrayLight')[(q + (s > 0) * 2) % 3], 0.012)
        for x in (-0.68, 0.68): ripa(p, (x, 2.14, s * 0.56), (x, 2.62, 0.0), 0.05, 0.06, 'WoodDark', 0.01)
    for x in (-0.7, 0.7): p.prisma([(-0.56, 2.14), (0.56, 2.14), (0.0, 2.6)], 'x', x - 0.018, x + 0.018, 'PlankDark')
    ripa(p, (-0.88, 2.67, 0), (0.88, 2.67, 0), 0.16, 0.03, 'SteelGrayDark', 0.006)
    tor(p, [(0.095, 2.35), (0.095, 2.86), (0.1, 2.87), (0.085, 2.875)], ('Rust'), 16, (0.35, 0, -0.24))
    for q in range(3): tubo(p, [(0.35 + math.cos(q * 2.1) * 0.09, 2.85, -0.24 + math.sin(q * 2.1) * 0.09), (0.35 + math.cos(q * 2.1) * 0.09, 2.95, -0.24 + math.sin(q * 2.1) * 0.09)], 0.007, 'SteelGrayDark', 5)
    tor(p, [(0.17, 2.94), (0.175, 2.95), (0.1, 3.0), (0.01, 3.04)], 'SteelGrayDark', 18, (0.35, 0, -0.24))


@cid('mato_guindastinho', 1.30, 6.20, 4.10, 'guindastinho de pesca com guincho, gancho e rede cheia; lança para +z', fora=True, solido=[(-0.6, 0, -1.3, 0.6, 1.2, 0.5), (-0.14, 1.2, -0.3, 0.14, 3.4, 0.1)], pegada=(-0.7, 0, -1.4, 0.7, 3.4, 0.6), centra='')
def matoGuindastinho(p, rng, i):
    am, esc = 'MechaYellow', 'SteelGrayDark'
    macio(p, -0.62, 0, -1.28, 0.62, 0.06, 0.54, esc, 0.06, 0.02, 3), macio(p, -0.42, 0.055, -0.5, 0.42, 0.12, 0.34, esc, 0.05, 0.015, 3)
    rebites(p, [(x, 0.06, z) for x in (-0.52, 0.52) for z in (-1.18, -0.4, 0.44)], 'y', 0.03), rebites(p, [(math.cos(a) * 0.29, 0.12, -0.1 + math.sin(a) * 0.29) for a in [math.tau * k / 8 for k in range(8)]], 'y', 0.024)
    tor(p, [(0.23, 0.11), (0.23, 0.18), (0.17, 0.22), (0.145, 0.3), (0.135, 3.2), (0.17, 3.23), (0.17, 3.36), (0.12, 3.4), (0.1, 3.46)], lambda k, q: esc if k in (0, 1, 5, 6, 7) else am, 20, (0, 0, -0.1))
    for q in range(4):
        with p.frame(0, 0.12, -0.1, 45 + 90 * q): p.prisma([(0.12, 0), (0.33, 0), (0.14, 0.42), (0.12, 0.42)], 'z', -0.012, 0.012, am)
    a, b = Vector((0, 3.28, -0.1)), Vector((0, 3.98, 2.52))
    for s in (-1, 1):
        for h in (0.09, -0.09): ripa(p, a + Vector((s * 0.085, h, 0)), b + Vector((s * 0.06, h * 0.7, 0)), 0.035, 0.035, am, 0.006)
        n = 9
        for q in range(n):
            t0, t1 = q / n, (q + 1) / n
            P = lambda t, h: a.lerp(b, t) + Vector((s * (0.085 - 0.025 * t), h * (1 - 0.3 * t), 0))
            ripa(p, P(t0, -0.09 if q % 2 else 0.09), P(t1, 0.09 if q % 2 else -0.09), 0.016, 0.022, am, 0)
    for q in range(10):
        c = a.lerp(b, q / 9)
        for h in (0.09, -0.09): cx(p, -0.085 + 0.0028 * q, c.y + h * (1 - 0.033 * q) - 0.011, c.z - 0.011, 0.085 - 0.0028 * q, c.y + h * (1 - 0.033 * q) + 0.011, c.z + 0.011, am, 0)
    for s in (-1, 1): ripa(p, (s * 0.1, 1.66, 0.0), (s * 0.09, 3.52, 1.22), 0.05, 0.085, am, 0.01), rebite(p, s * 0.13, 1.72, 0.03, 'x', 0.035, esc, s), rebite(p, s * 0.118, 3.5, 1.2, 'x', 0.03, esc, s)
    macio(p, -0.14, 1.56, -0.06, 0.14, 1.78, 0.1, esc, 0.03, 0.012, 2)
    for s in (-1, 1): p.prisma([(2.38, 3.88), (2.66, 3.98), (2.7, 3.9), (2.62, 3.8), (2.42, 3.8)], 'x', s * 0.055, s * 0.075, esc)
    tor(p, [(0.13, -0.045), (0.13, -0.035), (0.105, -0.012), (0.105, 0.012), (0.13, 0.035), (0.13, 0.045)], esc, 22, (0, 3.9, 2.55), 'x'), tubo(p, [(-0.09, 3.9, 2.55), (0.09, 3.9, 2.55)], 0.02, 'SteelGrayLight', 9)
    tor(p, [(0.09, -0.045), (0.09, -0.035), (0.07, -0.01), (0.07, 0.01), (0.09, 0.035), (0.09, 0.045)], esc, 18, (0, 3.52, -0.18), 'x'), [ripa(p, (s * 0.06, 3.38, -0.12), (s * 0.06, 3.56, -0.18), 0.02, 0.06, esc, 0) for s in (-1, 1)]
    for s in (-1, 1): p.prisma([(-1.24, 0.05), (-0.62, 0.05), (-0.8, 0.82), (-1.08, 0.82)], 'x', s * 0.34, s * 0.375, am), tor(p, [(0.27, s * 0.25), (0.28, s * 0.255), (0.28, s * 0.275), (0.27, s * 0.28)], esc, 26, (0, 0.62, -0.94), 'x')
    tor(p, [(0.12, -0.26), (0.12, 0.26)], esc, 18, (0, 0.62, -0.94), 'x')
    for q in range(17): tor(p, [(0.15, -0.24 + q * 0.029), (0.168, -0.226 + q * 0.029), (0.15, -0.212 + q * 0.029)], ('Rope', 'KhakiDark')[q % 2], 18, (0, 0.62, -0.94), 'x', tampas=(False, False))
    tor(p, [(0.17, 0.375), (0.19, 0.385), (0.19, 0.415), (0.17, 0.425), (0.03, 0.43)], lambda k, q: esc, 24, (0, 0.62, -0.94), 'x')
    for q in range(16): cx(p, 0.385, 0.62 + math.sin(q * 0.3927) * 0.19 - 0.012, -0.94 + math.cos(q * 0.3927) * 0.19 - 0.012, 0.415, 0.62 + math.sin(q * 0.3927) * 0.19 + 0.012, -0.94 + math.cos(q * 0.3927) * 0.19 + 0.012, esc, 0)
    tubo(p, [(-0.4, 0.62, -0.94), (0.5, 0.62, -0.94)], 0.028, 'SteelGrayLight', 9), ripa(p, (0.5, 0.62, -0.94), (0.5, 0.94, -0.94), 0.045, 0.022, 'SteelGrayLight', 0.005), tubo(p, [(0.5, 0.92, -0.94), (0.63, 0.92, -0.94)], 0.022, 'WoodLight', 9)
    cabo = [(0, 0.785, -0.92), (0, 3.6, -0.24), (0, 3.61, -0.16), (0, 4.03, 2.5), (0, 4.02, 2.6), (0, 3.9, 2.675), (0, 2.28, 2.675)]
    tubo(p, cabo, 0.011, 'ClothBlack', 6)
    macio(p, -0.07, 2.08, 2.6, 0.07, 2.32, 2.75, am, 0.04, 0.02, 3, eixo='x'), tor(p, [(0.05, -0.078), (0.05, 0.078)], esc, 14, (0, 2.2, 2.675), 'x')
    tubo(p, spline([(0, 2.1, 2.675), (0, 1.98, 2.675), (0.06, 1.9, 2.675), (0.05, 1.81, 2.675), (-0.02, 1.78, 2.675), (-0.075, 1.83, 2.675), (-0.07, 1.9, 2.675)], 3), [0.024] * 12 + [0.022, 0.02, 0.018, 0.016, 0.012, 0.008, 0.005], esc, 9)
    c = Vector((0, 1.32, 2.675))
    perfil = [(0.02, 0.5), (0.12, 0.42), (0.27, 0.27), (0.37, 0.06), (0.37, -0.12), (0.27, -0.32), (0.1, -0.44), (0.01, -0.46)]
    n = 14
    anel = lambda r, h, g: [(c.x + math.cos(math.tau * (q + g) / n) * r, c.y + h, c.z + math.sin(math.tau * (q + g) / n) * r) for q in range(n)]
    p.aneis([anel(r * 0.9, h * 0.93 - 0.02, 0.5 * (k % 2)) for k, (r, h) in enumerate(perfil[2:])] + [anel(0.01, -0.44, 0)], lambda k, q: ('SteelGrayDark', 'AirlinerTeal', 'SteelGrayLight', 'MetalLight')[(k * 3 + q * 2 + (q * k) % 3) % 4], liso=True)
    for q in range(26):
        a, h = q * 2.4, 0.26 - (q % 7) * 0.09
        r = 0.31 * math.sqrt(max(0.1, 1 - (h / 0.5) ** 2))
        with p.frame(c.x + math.cos(a) * r, c.y + h, c.z + math.sin(a) * r, 90 - math.degrees(a) + rng.uniform(-30, 30), rng.uniform(-50, 50)): peixeDe(p, 0, 0, 0, rng.uniform(0.26, 0.36), 90, 0.0, *(('SteelGrayDark', 'SteelGrayLight', 'EyeWhite'), ('AirlinerTeal', 'SteelGrayLight', 'EyeWhite'), ('CrabRed', 'PlasterPeach', 'EyeWhite'))[q % 3], deitado=False, lados=7)
    for q in range(n):
        for s in (-1, 1): tubo(p, [(c.x + math.cos(math.tau * (q + s * k * 0.5) / n) * (r + 0.035), c.y + h, c.z + math.sin(math.tau * (q + s * k * 0.5) / n) * (r + 0.035)) for k, (r, h) in enumerate(perfil)], 0.0055, 'Rope', 3)
    for q in range(4): tubo(p, [(math.cos(q * 1.57) * 0.05, 1.82, 2.675 + math.sin(q * 1.57) * 0.05), (0.0, 1.805, 2.675)], 0.008, 'Rope', 4)
    aro(p, (0, 1.82, 2.675), 0.055, 0.012, 'Rope', 'y', 12, 5)


@cid('mato_varas', 1.56, 0.62, 2.40, 'cavalete com varas de pesca, puçá e balde', fora=True, frente=0.4)
def matoVaras(p, rng, i):
    for s in (-1, 1):
        ripa(p, (s * 0.62, 0, 0.17), (s * 0.62, 1.0, -0.015), 0.045, 0.06, 'WoodDark', 0.01), ripa(p, (s * 0.62, 0, -0.19), (s * 0.62, 1.0, 0.015), 0.045, 0.06, 'WoodDark', 0.01)
        rebite(p, s * 0.645, 0.95, 0, 'x', 0.016, 'Brass', s)
    for y, z in ((0.3, 0.115), (0.92, 0.0)):
        cx(p, -0.66, y - 0.035, z - 0.02, 0.66, y + 0.035, z + 0.02, 'WoodLight', 0.01)
        for q in range(6): tor(p, [(0.024, -0.016), (0.024, 0.016)], 'BarkDark', 9, (-0.5 + q * 0.2, y + 0.0, z + 0.036), 'y') if y > 0.5 else None
    cx(p, -0.64, 0.05, 0.1, 0.64, 0.09, 0.24, 'WoodLight', 0.008)
    for q, c in enumerate(('ClothRed', 'BrassDark', 'ClothNavy', 'BarkDark', 'LabTeal')):
        x = -0.5 + q * 0.2
        base, topo = Vector((x, 0.09, 0.185)), Vector((x + 0.02, 2.36 - 0.05 * (q % 3), -0.12))
        P = lambda t: base.lerp(topo, t) + Vector((0, 0, 0.04 * math.sin(math.pi * t)))
        tubo(p, [P(t) for t in (0, 0.06, 0.22, 0.26)], [0.017, 0.018, 0.016, 0.013], 'LogEnd', 9)
        tubo(p, [P(t) for t in (0.25, 0.5, 0.75, 0.9, 1.0)], [0.0095, 0.008, 0.0055, 0.004, 0.0025], c, 7)
        for t in (0.4, 0.58, 0.76, 0.92): u = P(t); aro(p, (u.x, u.y, u.z + 0.016 - 0.006 * t), 0.013 - 0.007 * t, 0.0022, 'SteelGrayLight', 'y', 9, 4), tubo(p, [P(t - 0.006), P(t + 0.006)], 0.0115 - 0.006 * t, 'SteelGrayDark', 6)
        u = P(0.2)
        tor(p, [(0.036, -0.03), (0.04, -0.028), (0.028, -0.022), (0.028, 0.022), (0.04, 0.028), (0.036, 0.03)], 'SteelGrayDark', 16, (u.x, u.y, u.z + 0.06), 'x'), tor(p, [(0.03, -0.021), (0.03, 0.021)], 'EyeWhite', 14, (u.x, u.y, u.z + 0.06), 'x')
        tubo(p, [(u.x, u.y, u.z + 0.012), (u.x, u.y, u.z + 0.04)], 0.012, 'SteelGrayDark', 6), tubo(p, [(u.x + 0.028, u.y, u.z + 0.06), (u.x + 0.052, u.y, u.z + 0.06), (u.x + 0.052, u.y - 0.04, u.z + 0.075)], 0.005, 'SteelGrayLight', 5), bolha(p, (u.x + 0.058, u.y - 0.043, u.z + 0.076), 0.011, 'ClothBlack', 7, 5)
        tubo(p, [(u.x, u.y + 0.028, u.z + 0.06)] + [(P(t).x, P(t).y, P(t).z + 0.018 - 0.006 * t) for t in (0.4, 0.58, 0.76, 0.92)] + [P(1.0)], 0.0014, 'EyeWhite', 3, em='d')
    cabo = [(0.7, 0.1, 0.14), (0.685, 1.5, 0.05)]
    tubo(p, cabo, 0.014, 'WoodLight', 8), cx(p, 0.62, 0.88, 0.02, 0.72, 0.96, 0.07, 'WoodDark', 0.008)
    c = Vector((0.68, 1.68, 0.04))
    aro(p, c, 0.18, 0.011, 'SteelGrayLight', 'z', 22, 6)
    for q in range(12):
        a = math.tau * q / 12
        d0, d1 = Vector((math.cos(a), math.sin(a), 0)), Vector((math.cos(a + 0.52), math.sin(a + 0.52), 0))
        for giro_ in (0.5, -0.5):
            pts = [c + Vector((math.cos(a + giro_ * t) * r, math.sin(a + giro_ * t) * r - 0.16 * t * t, -0.2 * t)) for t, r in ((0, 0.18), (0.4, 0.165), (0.75, 0.12), (1.0, 0.03))]
            tubo(p, pts, 0.0035, 'EyeWhite', 3)
    with p.frame(-0.42, 0, 0.36 - 0.1):
        tor(p, [(0.085, 0), (0.09, 0.006), (0.115, 0.2), (0.12, 0.205), (0.12, 0.215), (0.106, 0.215), (0.1, 0.17)], 'ClothBlue', 18, tampas=(True, False)), tor(p, [(0.103, 0.165), (0.102, 0.172)], 'WaterShallow', 18), tubo(p, [(math.cos(a) * 0.118, 0.205 + math.sin(a) * 0.12, 0) for a in [math.pi * k / 10 for k in range(11)]], 0.004, 'SteelGrayDark', 5)
        with p.frame(0.02, 0.18, 0, 30, -50): peixeDe(p, 0, 0, 0, 0.17, 0, 0.0, 'AirlinerTeal', 'SteelGrayLight', 'EyeWhite', deitado=False, lados=8)


@cid('mato_jirau', 3.08, 1.34, 1.86, 'jirau de secar peixe com duas fileiras; comprido em x', fora=True, variantes=2)
def matoJirau(p, rng, i):
    for x in (-1.4, 1.4):
        for s in (-1, 1): galho(p, (x, 0, s * 0.6), (x + rng.uniform(-0.01, 0.01), 1.82, s * -0.05), 0.044, 0.034, 'BarkDark', 0.012, 9, rng)
        galho(p, (x, 1.02, -0.42), (x, 1.02, 0.42), 0.03, 0.028, 'BarkLight', 0.006, 8, rng)
        amarrio(p, x, 1.63, 0.0, 0.082, 4), aro(p, (x, 1.03, 0.26), 0.05, 0.011, 'Rope', 'z', 9, 4), aro(p, (x, 1.03, -0.26), 0.05, 0.011, 'Rope', 'z', 9, 4)
    galho(p, (-1.38, 0.35, 0.47), (1.38, 0.9, 0.34), 0.022, 0.018, 'BarkDark', 0.01, 7, rng)
    tons = (('CopperWorn', 'KhakiLight', 'PlasterCream'), ('SteelGrayDark', 'SteelGrayLight', 'EyeWhite'))
    for y, z in ((1.68, 0.0), (1.07, 0.27), (1.07, -0.27)):
        galho(p, (-1.5, y, z), (1.5, y, z), 0.034, 0.028, 'BarkLight', 0.008, 9, rng)
        n = 10
        for q in range(n):
            if rng.random() > 0.12: peixeSeco(p, -1.2 + 2.4 * q / (n - 1), y - 0.045, z, rng.uniform(0.3, 0.42), rng.uniform(60, 120), tons[(q + i) % 2], rng)


@cid('mato_catre', 0.88, 2.04, 0.60, 'cama de campanha com saco de dormir; cabeceira em -z', variantes=4)
def matoCatre(p, rng, i):
    cor, forro = (('ClothOlive', 'JumpOrange'), ('ClothRed', 'PlasterCream'), ('ClothNavy', 'ClothRed'), ('ClothOrange', 'ClothNavy'))[i]
    for s in (-1, 1): tubo(p, [(s * 0.385, 0.35, -0.99), (s * 0.385, 0.35, 0.99)], 0.021, 'WoodLight', 8)
    for z in (-0.72, 0, 0.72):
        for s in (-1, 1): ripa(p, (s * 0.37, 0.012, z + s * 0.017), (-s * 0.37, 0.345, z + s * 0.017), 0.028, 0.036, 'WoodLight', 0.007), macio(p, s * 0.375 - 0.025, 0, z + s * 0.017 - 0.02, s * 0.375 + 0.025, 0.026, z + s * 0.017 + 0.02, 'Rubber', 0.01, 0.006, 1, 1)
        rebite(p, 0, 0.18, z + 0.036, 'z', 0.014, 'Brass')
    lona = [(0.4, 0.33), (0.409, 0.355), (0.385, 0.376), (0.22, 0.362), (0.0, 0.354), (-0.22, 0.362), (-0.385, 0.376), (-0.409, 0.355), (-0.4, 0.33)]
    pele(p, [[(x, y, z) for x, y in lona] for z in (-0.95, -0.36, 0.3, 0.95)], 'Canvas', 0.012)
    n, m = 14, 9
    perfil = lambda t: 0.33 * (1 - 0.3 * max(0, t - 0.3) / 0.7) * (1 if t < 0.93 else math.sqrt(max(0.05, 1 - ((t - 0.93) / 0.075) ** 2)))
    grade = []
    for k in range(n + 1):
        t = k / n
        z = -0.4 + 1.36 * t
        w = perfil(t)
        gomo = 0.018 * abs(math.sin(math.pi * k / 2)) + 0.012
        grade.append([(math.cos(math.pi * j / m) * w, 0.366 + math.sin(math.pi * j / m) ** 0.7 * (0.1 + gomo) * (1 - 0.2 * t), z) for j in range(m + 1)])
    pele(p, grade, cor, 0.014)
    dobra1 = [[(u * 0.345, 0.372 + 0.118 * math.sqrt(max(0, 1 - u * u)) + 0.02 + e, z + 0.03 * math.sin(u * 3)) for u in (1, 0.8, 0.4, 0, -0.4, -0.8, -1)] for z, e in ((-0.16, 0.012), (-0.28, 0.022), (-0.42, 0.012), (-0.45, -0.02))]
    pele(p, dobra1, forro, 0.014)
    pele(p, [[(math.cos(math.pi * j / 8) * w, 0.366 + math.sin(math.pi * j / 8) * 0.045, z) for j in range(9)] for z, w in ((-0.42, 0.33), (-0.7, 0.35), (-0.9, 0.31), (-0.97, 0.2))], forro, 0.012)
    travesseiro(p, (0.01, 0.455, -0.74), 0.54, 0.16, 0.32, 'EyeWhite', (4, 4, 0), 5)
    tubo(p, [(perfil(k / 8) * 0.97, 0.385, -0.12 + 1.02 * k / 8) for k in range(9)], 0.006, 'Brass', 4, em='d')
    if i % 2:
        with p.frame(-0.14, 0.5, 0.52, 24): cx(p, -0.09, 0, -0.065, 0.09, 0.03, 0.065, 'HullRed', 0.004), cx(p, -0.086, 0.005, -0.067, 0.094, 0.025, 0.061, 'Paper', 0)
    else:
        with p.frame(0.05, 0.475, 0.5, 14): pele(p, [[(x, 0.012 + 0.02 * math.sin(x * 14 + z * 9) ** 2, z) for z in (-0.13, 0, 0.13)] for x in (-0.18, -0.09, 0, 0.09, 0.18)], lambda a, j: (forro, 'ClothGray')[a % 2], 0.014)


@cid('mato_chuva', 2.62, 2.62, 2.48, 'lona de colher chuva em quatro varas, com tambor cheio', fora=True, solido=[(-0.32, 0, -0.32, 0.32, 0.9, 0.32)], pegada=(-1.2, 0, -1.2, 1.2, 2.2, 1.2), variantes=2, centra='')
def matoChuva(p, rng, i):
    cor, remendo = (('Tarp', 'ClothOrange'), ('ClothOrange', 'Tarp'))[i]
    topo = {}
    for a in (-1, 1):
        for s in (-1, 1):
            h = 2.44 if a > 0 else 2.24
            galho(p, (a * 1.2, 0, s * 1.2), (a * 1.13, h, s * 1.13), 0.042, 0.03, 'BarkDark', 0.02, 8, rng)
            topo[a, s] = Vector((a * 1.135, h - 0.12, s * 1.135))
            amarrio(p, a * 1.135, h - 0.12, s * 1.135, 0.044, 3, 'y')
            tubo(p, [(a * 1.16, h - 0.14, s * 1.16), (a * 1.27, 0.12, s * 1.27)], 0.006, 'Rope', 5), ripa(p, (a * 1.285, 0, s * 1.285), (a * 1.262, 0.17, s * 1.262), 0.03, 0.03, 'WoodLight', 0.006)
    n = 10

    def alto(u, v):
        canto = (topo[-1, -1].y * (1 - u) * (1 - v) + topo[1, -1].y * (1 + u) * (1 - v) + topo[-1, 1].y * (1 - u) * (1 + v) + topo[1, 1].y * (1 + u) * (1 + v)) / 4
        return canto - 0.62 * (1 - u * u) * (1 - v * v) - 0.16 * (2 - u * u - v * v) * 0.6 + 0.012 * math.sin(u * 7) * math.sin(v * 6)
    lado = lambda u, v: 1.09 * u * (1 - 0.1 * (1 - v * v))
    pele(p, [[(lado(u, v), alto(u, v), lado(v, u)) for v in [-1 + 2 * k / n for k in range(n + 1)]] for u in [-1 + 2 * k / n for k in range(n + 1)]], lambda a, j: remendo if (a, j) in ((2, 6), (3, 6), (2, 7), (3, 7)) else cor, 0.014)
    for (a, s), q in topo.items(): tubo(p, [(a * 1.085, alto(a, s), s * 1.085), q], 0.008, 'Rope', 5), aro(p, (a * 1.05, alto(a * 0.96, s * 0.96) + 0.006, s * 1.05), 0.024, 0.006, 'Brass', 'y', 9, 4, 'd')
    fundo = alto(0, 0)
    tor(p, [(0.055, fundo - 0.03), (0.06, fundo - 0.02), (0.03, fundo - 0.07), (0.026, fundo - 0.12)], 'SteelGrayLight', 12)
    bolha(p, (0, fundo + 0.018, 0), (0.26, 0.012, 0.26), 'WaterShallow', 16, 4)
    tor(p, [(0.27, 0), (0.29, 0.012), (0.285, 0.03), (0.28, 0.05), (0.28, 0.28), (0.294, 0.295), (0.294, 0.31), (0.28, 0.325), (0.28, 0.56), (0.294, 0.575), (0.294, 0.59), (0.28, 0.605), (0.28, 0.85), (0.294, 0.865), (0.294, 0.885), (0.268, 0.885), (0.265, 0.8)], lambda k, q: 'Rust' if ruido_(k * 0.5 + i * 4, q * 0.45) > 0.24 else 'ClothBlue', 22, tampas=(True, False))
    tor(p, [(0.27, 0.78), (0.268, 0.81)], 'WaterShallow', 22)
    for r, x, z in ((0.05, 0.0, 0.0), (0.1, 0.0, 0.0)): aro(p, (x, 0.812, z), r, 0.004, 'LumeWhite', 'y', 14, 4, 'd')
    tubo(p, [(0.0, 0.2, 0.275), (0.0, 0.2, 0.34), (0, 0.16, 0.35)], 0.014, 'Brass', 7, 0.02), tubo(p, [(-0.03, 0.225, 0.315), (0.03, 0.225, 0.315)], 0.007, 'Brass', 5)
    with p.frame(0.0, 0.0, 0.42): tor(p, [(0.09, 0), (0.115, 0.15), (0.12, 0.155), (0.108, 0.15), (0.085, 0.02)], 'SteelGrayLight', 16), tor(p, [(0.1, 0.09), (0.1, 0.1)], 'WaterShallow', 14), tubo(p, [(math.cos(a) * 0.118, 0.15 + math.sin(a) * 0.1, 0.02) for a in [math.pi * k / 8 for k in range(9)]], 0.004, 'SteelGrayDark', 4)


@cid('mato_recados', 2.06, 0.34, 2.18, 'mural de recados: fotos, bilhetes e a contagem dos dias; leitor em +z', fora=True, frente=0.5, variantes=2)
def matoRecados(p, rng, i):
    for x in (-0.86, 0.86): galho(p, (x, 0, 0), (x, 2.12, 0), 0.065, 0.052, 'BarkDark', 0.008, 10, rng), tor(p, [(0.12, 0), (0.11, 0.035), (0.07, 0.05)], 'RockMid', 8, (x, 0, 0), liso=False)
    for q in range(5): cx(p, -0.95 + rng.uniform(-0.03, 0.03), 0.7 + q * 0.24, 0.05, 0.95 + rng.uniform(-0.03, 0.03), 0.93 + q * 0.24, 0.084, ('PlankLight', 'PlankDark', 'DeadWood')[(q + i) % 3], 0.01)
    for q in range(5): rebites(p, [(x, 0.815 + q * 0.24, 0.084) for x in (-0.86, 0.86)], 'z', 0.012, 'SteelGrayDark')
    for s in (-1, 1): ripa(p, (-1.0, 2.045, s * 0.075 + 0.02), (1.0, 2.045, s * 0.075 + 0.02), 0.03, 0.03, 'WoodDark', 0.006)
    for q in range(7): pele(p, [[(x, 2.1 - abs(z) * 0.35 + 0.02, z + 0.02) for x in (-1.02 + q * 0.292, -1.02 + (q + 1) * 0.292 - 0.01)] for z in (-0.15, 0, 0.15)], ('RoofShingle', 'WoodDark', 'RoofShingleDark')[q % 3], 0.022, liso=False)
    circ = lambda x, y, r, k=10, ry=None: [(x + math.cos(math.tau * q / k) * r, y + math.sin(math.tau * q / k) * (ry or r)) for q in range(k)]
    ret_ = lambda x0, y0, x1, y1: [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
    for q in range(12):
        x, y = -0.7 + (q % 5) * 0.345 + rng.uniform(-0.03, 0.03), 1.73 - (q // 5) * 0.3 + rng.uniform(-0.025, 0.025)
        foto_ = q % 2 == 1
        w, h = (0.17, 0.2) if foto_ else rng.choice(((0.17, 0.2), (0.21, 0.15)))
        with p.frame(x, y, 0.087, 0, 0, rng.uniform(-9, 9)):
            curva_ = lambda v: 0.018 * max(0.0, -v / h - 0.1) ** 2 * 4
            pele(p, [[(-w / 2, v, curva_(v) + 0.003), (w / 2, v, curva_(v) + 0.003)] for v in (h / 2, 0, -h * 0.3, -h / 2)][::-1], 'EyeWhite' if q % 3 else 'PlasterCream', 0.003)
            z = 0.0065
            if foto_:
                a, b, c, d = -w * 0.41, -h * 0.24, w * 0.41, h * 0.42
                formas = [(ret_(a, b, c, d), ('PlasterSky', 'GlacierBlue', 'PlasterPeach')[q % 3]), (ret_(a, b, c, b + (d - b) * 0.42), ('Sand', 'MeadowGrass', 'LabTeal')[q % 3])]
                if q % 4 == 1:
                    for u, cor, cab in ((-0.03, 'ClothRed', 'BarkDark'), (0.032, 'ClothNavy', 'Soot')): formas += [(ret_(u - 0.02, b, u + 0.02, b + 0.055), cor), (circ(u, b + 0.074, 0.017), 'SkinDark'), ([(u - 0.018, b + 0.076), (u + 0.018, b + 0.076), (u + 0.012, b + 0.096), (u - 0.012, b + 0.096)], cab)]
                else: formas += [(circ(0.03, d - 0.025, 0.014), 'Gold'), ([(-0.05, b + 0.03), (0.05, b + 0.03), (0.035, b + 0.012), (-0.038, b + 0.012)], 'HullRed'), ([(0, b + 0.034), (0, b + 0.09), (0.035, b + 0.034)], 'EyeWhite')]
                arte(p, formas, z)
            else:
                for l in range(4): cx(p, -w * 0.38, h * (0.24 - l * 0.16), 0.0045, w * (0.36 if l < 3 else 0.05), h * (0.24 - l * 0.16) + 0.006, 0.0062, 'ClothNavy' if q % 4 else 'BarkDark', 0)
            tor(p, [(0.013, 0.004), (0.012, 0.012), (0.007, 0.014), (0.009, 0.022), (0.004, 0.025)], ('ClothRed', 'MechaYellow', 'ClothBlue')[q % 3], 10, (0, h * 0.42, 0), 'z')
    for g in range(5):
        for q in range(4): ripa(p, (-0.72 + g * 0.3 + q * 0.042, 0.755, 0.0855), (-0.715 + g * 0.3 + q * 0.042 + rng.uniform(-0.006, 0.006), 0.885, 0.0855), 0.011, 0.005, 'EyeWhite', 0)
        if g < 4: ripa(p, (-0.76 + g * 0.3, 0.775, 0.087), (-0.55 + g * 0.3, 0.87, 0.087), 0.011, 0.005, 'EyeWhite', 0)


@cid('fogueira_panela', 1.49, 1.57, 1.71, 'fogueira de pedra com tripé e panela', fora=True, solido=[(-0.4, 0, -0.4, 0.4, 0.2, 0.4)])
def fogueiraPanela(p, rng, i):
    p.torno([(0.6, 0.0), (0.54, 0.035), (0.2, 0.05)], 'Soot', 12, liso=False)
    for q in range(11):
        a, r = math.tau * q / 11, rng.uniform(0.11, 0.15)
        p.k.blob((math.cos(a) * 0.6, 0.085, math.sin(a) * 0.6), (r, r * 0.7, r * 0.85), ('RockMid', 'StoneBlock', 'RockLight')[q % 3], 0, 0.12, q)
    for q in range(5): p.k.tube((math.cos(q * 1.26) * 0.42, 0.06, math.sin(q * 1.26) * 0.42), (0, 0.3, 0), 0.05, 0.03, 6, 'BarkDark')
    for q in range(10): p.g.blob((math.cos(q * 2.4) * 0.08 * math.sqrt(q), 0.07, math.sin(q * 2.4) * 0.08 * math.sqrt(q)), 0.055, 'Ember' if q % 3 else 'Fire', 0, 0.2, q)
    for q in range(3): p.k.tube((math.cos(q * 2.094 + 0.5) * 0.76, 0, math.sin(q * 2.094 + 0.5) * 0.76), (-math.cos(q * 2.094 + 0.5) * 0.05, 1.7, -math.sin(q * 2.094 + 0.5) * 0.05), 0.03, 0.022, 6, 'BarkLight')
    p.d.path([(0, 1.6, 0), (0, 1.05, 0)], 0.01, 4, 'MetalDark', (False, False), False)
    p.torno([(0.1, 0.62), (0.2, 0.68), (0.23, 0.82), (0.2, 0.92), (0.22, 0.94), (0.18, 0.94), (0.17, 0.86)], 'MetalDark', 11, tampas=(True, True))
    p.cano([(-0.21, 0.92, 0), (-0.13, 1.06, 0), (0.13, 1.06, 0), (0.21, 0.92, 0)], 0.01, 'MetalDark', 4, 0.05)


@cid('mato_cavalinho', 0.65, 1.63, 2.52, 'cavalinho de carrossel no mastro dourado; olha para +z', fora=True, variantes=3, solido=[(-0.25, 0, -0.6, 0.25, 1.6, 0.6)])
def matoCavalinho(p, rng, i):
    fm.livre(p)
    pelo, sela, manta_, crina, crina2 = (('EyeWhite', 'HullRed', 'SlimeDark', 'BlossomYellow', 'BlossomYellowDark'), ('WinterShade', 'LabTeal', 'EyeWhite', 'SlateDark', 'SlateRock'), ('Skin', 'BossReserved02', 'HullRed', 'CharFur', 'EyeWhite'))[i]
    ouro_ = 'AgedGold'
    p.torno([(0.32, 0), (0.325, 0.012), (0.325, 0.045), (0.3, 0.06), (0.22, 0.068), (0.2, 0.1), (0.1, 0.115), (0.06, 0.15), (0.032, 0.17)], lambda a, q: 'HullRed' if a in (2, 3) else ouro_, 24)
    n = 40
    p.aneis([[(math.cos(math.tau * k / 9 + q * 0.42) * 0.031 * (1 + (0.16 if k % 3 == 0 else 0)), 0.16 + 2.24 * q / n, math.sin(math.tau * k / 9 + q * 0.42) * 0.031 * (1 + (0.16 if k % 3 == 0 else 0))) for k in range(9)] for q in range(n + 1)], lambda a, k: ouro_ if k % 3 else 'AgedGoldDark', liso=True)
    p.torno([(0.032, 2.38), (0.062, 2.4), (0.05, 2.42), (0.07, 2.455), (0.04, 2.49), (0.006, 2.52)], ouro_, 16)
    y = 1.0
    tronco_ = fm.seccoes([((0, y + 0.07, -0.53), 0.05, 0.07), ((0, y + 0.05, -0.45), 0.145, 0.15, 0.16), ((0, y + 0.02, -0.28), 0.172, 0.165, 0.18), ((0, y - 0.005, -0.02), 0.158, 0.155, 0.165), ((0, y + 0.03, 0.22), 0.165, 0.175, 0.19), ((0, y + 0.1, 0.37), 0.125, 0.16, 0.18), ((0, y + 0.13, 0.44), 0.06, 0.09, 0.1)], 2)
    fm.pele(p, tronco_, pelo, 18)
    pescoco = fm.seccoes([((0, y + 0.1, 0.25), 0.115, 0.15, 0.17), ((0, y + 0.27, 0.39), 0.088, 0.12, 0.125), ((0, y + 0.44, 0.48), 0.068, 0.09, 0.09), ((0, y + 0.57, 0.53), 0.062, 0.075, 0.075)], 3)
    fm.pele(p, pescoco, pelo, 16)
    fm.pele(p, fm.seccoes([((0, y + 0.6, 0.46), 0.045, 0.045), ((0, y + 0.59, 0.53), 0.075, 0.08, 0.095), ((0, y + 0.55, 0.62), 0.07, 0.07, 0.085), ((0, y + 0.48, 0.71), 0.047, 0.045, 0.05), ((0, y + 0.43, 0.77), 0.046, 0.042, 0.042), ((0, y + 0.41, 0.795), 0.03, 0.025, 0.025)], 2), lambda a, k: 'PlasterPeach' if a > 8 else pelo, 14)
    p.cano([(-0.04, y + 0.4, 0.775), (0, y + 0.392, 0.8), (0.04, y + 0.4, 0.775)], 0.004, 'BarkDark', 5)
    fm.pele(p, fm.seccoes([(c, m * 1.045, a * 1.045, b_ * 1.045) for c, m, a, b_ in tronco_[4:8]], 1), lambda a, k: manta_, 18)
    for t in (4, 7):
        c, m, a, b_ = tronco_[t]
        eixo, lado, alto = fm.quadros([Vector(s[0]) for s in tronco_])[t]
        p.cano([c + lado * math.cos(g) * m * 1.06 + alto * math.sin(g) * (a if math.sin(g) > 0 else b_) * 1.06 for g in (math.tau * k / 24 for k in range(24))], 0.0085, ouro_, 6, fechado=True)
    fm.pele(p, fm.seccoes([((0, y + 0.165, -0.24), 0.1, 0.07, 0.03), ((0, y + 0.15, -0.16), 0.13, 0.055, 0.05), ((0, y + 0.14, -0.05), 0.12, 0.04, 0.05), ((0, y + 0.155, 0.06), 0.1, 0.05, 0.05), ((0, y + 0.2, 0.13), 0.05, 0.05, 0.05), ((0, y + 0.23, 0.15), 0.02, 0.02)], 2), sela, 14)
    for s in (-1, 1):
        aba = [[(s * (0.12 + 0.052 * math.sin(v * 1.5)), y + 0.15 - 0.27 * v, -0.17 + 0.2 * u + 0.03 * v * (1 if u > 0.5 else -1)) for u in (0, 0.33, 0.66, 1.0)] for v in (0, 0.3, 0.6, 0.85, 1.0)]
        p.folha(aba, sela, 0.012)
        p.cano([(s * 0.172, y + 0.05, -0.07), (s * 0.19, y - 0.1, -0.05), (s * 0.19, y - 0.2, -0.05)], 0.0085, 'BarkDark', 6)
        p.cano([(s * 0.19, y - 0.2, -0.05), (s * 0.2, y - 0.245, -0.095), (s * 0.2, y - 0.262, -0.05), (s * 0.2, y - 0.245, -0.005)], 0.008, ouro_, 6, fechado=True)
        for q in range(7):
            c, nor, _ = fm.naPele(tronco_, 0.8, (-55 + 15 * q) if s > 0 else (235 - 15 * q))
            with fm.cabeca(p, c + nor * 0.004, nor): p.torno([(0.018, -0.005), (0.016, 0.008), (0.006, 0.013)], (ouro_, 'Red')[q % 2], 8)
        f1 = fm.seccoes([((s * 0.1, y - 0.03, 0.27), 0.07, 0.085), ((s * 0.115, y - 0.13, 0.4), 0.056, 0.058), ((s * 0.112, y - 0.18 - 0.03 * s, 0.54), 0.04, 0.042), ((s * 0.11, y - 0.3 - 0.03 * s, 0.53), 0.029, 0.031), ((s * 0.11, y - 0.41 - 0.03 * s, 0.45), 0.032, 0.033)], 2)
        f2 = fm.seccoes([((s * 0.1, y - 0.0, -0.36), 0.085, 0.12), ((s * 0.115, y - 0.17, -0.35), 0.064, 0.078), ((s * 0.112, y - 0.3, -0.42 + 0.04 * s), 0.04, 0.045), ((s * 0.11, y - 0.43, -0.53 + 0.04 * s), 0.03, 0.032), ((s * 0.11, y - 0.52, -0.6 + 0.04 * s), 0.034, 0.034)], 2)
        for perna in (f1, f2):
            fm.pele(p, perna, pelo, 12)
            a, c = Vector(perna[-2][0]), Vector(perna[-1][0])
            d = (c - a).normalized()
            p.cano([c - d * 0.01, c + d * 0.065], [0.036, 0.047], 'BarkDark', 10)
            p.torno([(0.035, -0.006), (0.041, 0), (0.035, 0.006)], ouro_, 10, tuple(c - d * 0.012))
        fm.olho(p, (s * 0.066, y + 0.585, 0.605), 0.017, s, 'BarkDark', aro=pelo)
        p.cano([(s * 0.047, y + 0.622, 0.585), (s * 0.075, y + 0.622, 0.61), (s * 0.063, y + 0.6, 0.642)], [0.005, 0.009, 0.004], pelo, 6)
        p.torno([(0.009, 0), (0.007, s * 0.004)], 'BarkDark', 8, (s * 0.043, y + 0.44, 0.772), 'x')
        fm.pele(p, [((s * 0.038, y + 0.65, 0.5), 0.022, 0.018), ((s * 0.046, y + 0.7, 0.5), 0.022, 0.014), ((s * 0.043, y + 0.75, 0.512), 0.003, 0.003)], pelo, 8)
        p.cano([(s * 0.05, y + 0.645, 0.52), (s * 0.077, y + 0.57, 0.56), (s * 0.058, y + 0.49, 0.695)], 0.007, sela, 6)
        p.cano([(s * 0.057, y + 0.485, 0.7), (s * 0.1, y + 0.33, 0.5), (s * 0.1, y + 0.23, 0.25), (s * 0.03, y + 0.21, 0.12)], 0.0065, sela, 6)
        p.torno([(0.016, -0.004), (0.016, 0.004)], ouro_, 12, (s * 0.057, y + 0.487, 0.7), 'x')
    p.cano([(math.cos(math.tau * k / 12) * 0.053, y + 0.475 + math.sin(math.tau * k / 12) * 0.052, 0.715 - math.sin(math.tau * k / 12) * 0.02) for k in range(12)], 0.007, sela, 6, fechado=True)
    p.cano([(-0.05, y + 0.65, 0.555), (0, y + 0.672, 0.58), (0.05, y + 0.65, 0.555)], 0.007, sela, 6)
    p.torno([(0.022, 0), (0.018, 0.01), (0.007, 0.014)], 'Red', 10, (0, y + 0.648, 0.6), 'z')
    for q in range(11):
        t = q / 10
        c, _, _ = fm.naPele(pescoco, min(0.98, 0.12 + 0.86 * t), 90)
        s = -1 if q % 2 else 1
        fm.mecha(p, [c + Vector((0, -0.01, 0.01)), c + Vector((s * 0.045, 0.045, -0.04)), c + Vector((s * 0.1, 0.0, -0.09)), c + Vector((s * 0.105, -0.09, -0.1)), c + Vector((s * 0.085, -0.13, -0.05))], 0.036, (crina, crina2)[q // 2 % 2], 7)
    for s in (-1, 0, 1): fm.mecha(p, [(s * 0.012, y + 0.665, 0.5), (s * 0.03, y + 0.7, 0.57), (s * 0.03, y + 0.65, 0.635), (s * 0.02, y + 0.6, 0.655)], 0.024, (crina, crina2)[s % 2], 6)
    for q in range(6):
        s = (q - 2.5) * 0.02
        fm.mecha(p, [(s * 0.4, y + 0.1, -0.5), (s, y + 0.17, -0.63), (s * 1.8, y + 0.05, -0.735), (s * 2.0, y - 0.17, -0.72 + 0.02 * (q % 2)), (s * 1.4, y - 0.33 + 0.04 * (q % 3), -0.785)], 0.042, (crina, crina2)[q % 2], 7)


@cid('mato_canhao_circo', 1.42, 2.74, 2.04, 'canhão de homem-bala com estrelas; boca para +z', fora=True, variantes=2)
def matoCanhaoCirco(p, rng, i):
    a, c = (('ClothRed', 'BlossomYellow'), ('ClothBlue', 'EyeWhite'))[i]
    with p.frame(0, 0.86, -0.3, 0, -28):
        tor(p, [(0.03, -1.12), (0.08, -1.1), (0.1, -1.05), (0.06, -1.0), (0.07, -0.96), (0.28, -0.9), (0.41, -0.78), (0.44, -0.6), (0.4, -0.3), (0.365, 0.1), (0.34, 1.1), (0.36, 1.2), (0.43, 1.3), (0.45, 1.36), (0.45, 1.46), (0.42, 1.5), (0.32, 1.5), (0.3, 1.4), (0.28, 0.8), (0.03, 0.78)], lambda k, q: 'AgedGold' if k < 4 else c if k in (12, 13, 14, 15) else 'ClothBlack' if k > 16 else a, 28, eixo='z')
        for z, r in ((-0.62, 0.443), (-0.1, 0.39), (0.42, 0.362), (0.94, 0.35)): tor(p, [(r, z), (r + 0.022, z + 0.012), (r + 0.022, z + 0.07), (r, z + 0.082)], 'AgedGold', 28, eixo='z'), rebites(p, [(math.cos(q * math.tau / 12) * (r + 0.02), math.sin(q * math.tau / 12) * (r + 0.02), z + 0.041) for q in range(0)], 'z')
        for fila, z in enumerate((0.2, 0.7)):
            r = 0.372 if fila == 0 else 0.356
            for q in range(6):
                g = math.radians(60 * q + 30 * fila)
                with p.frame(0, 0, z, 0, 0, math.degrees(g)):
                    p.prisma([(math.sin(math.tau * k / 10) * (0.1 if k % 2 == 0 else 0.042), z_) for k, z_ in [(k, math.cos(math.tau * k / 10) * (0.1 if k % 2 == 0 else 0.042)) for k in range(10)]], 'y', r - 0.03, r + 0.005, c)
        tubo(p, [(0, 0.42, -0.74), (0.0, 0.5, -0.78), (0.05, 0.56, -0.86), (0.02, 0.62, -0.94)], 0.012, 'Rope', 6), bolha(p, (0.02, 0.63, -0.95), 0.028, 'HotSpark', 8, 5, 'g')
        for s in (-1, 1): tor(p, [(0.09, s * 0.36), (0.09, s * 0.47), (0.06, s * 0.48)], 'AgedGold', 16, (0, 0, 0), 'x')
        for q in range(9):
            g = math.tau * q / 9
            bolha(p, (math.cos(g) * 0.385, math.sin(g) * 0.385, 1.5), 0.026, ('Flash', 'HotSpark')[q % 2], 7, 4, 'g')
    for s in (-1, 1):
        x = s * 0.6
        tor(p, [(0.44, -0.045), (0.5, -0.045), (0.5, 0.045), (0.44, 0.045), (0.44, -0.045)], c, 30, (x, 0.54, -0.3), 'x', (False, False))
        tor(p, [(0.5, -0.05), (0.525, -0.05), (0.525, 0.05), (0.5, 0.05), (0.5, -0.05)], 'SteelGrayDark', 30, (x, 0.54, -0.3), 'x', (False, False))
        for q in range(10):
            g = math.tau * q / 10
            tubo(p, [(x, 0.54 + math.sin(g) * 0.08, -0.3 + math.cos(g) * 0.08), (x, 0.54 + math.sin(g) * 0.27, -0.3 + math.cos(g) * 0.27), (x, 0.54 + math.sin(g) * 0.45, -0.3 + math.cos(g) * 0.45)], [0.022, 0.032, 0.022], a if q % 2 else 'EyeWhite', 7)
        tor(p, [(0.1, s * 0.52), (0.11, s * 0.55), (0.11, s * 0.65), (0.07, s * 0.68), (0.03, s * 0.7)], 'AgedGold', 18, (0, 0.54, -0.3), 'x')
        ripa(p, (s * 0.45, 0.84, -0.06), (s * 0.4, 0.1, -1.34), 0.075, 0.17, 'WoodDark', 0.016), macio(p, s * 0.45 - 0.05, 0.72, -0.44, s * 0.45 + 0.05, 1.0, -0.12, 'WoodDark', 0.05, 0.012, 3, eixo='x')
        rebites(p, [(s * 0.492, 0.7 - k * 0.2, -0.3 - k * 0.345) for k in range(3)], 'x', 0.02, 'AgedGold', s)
        cx(p, s * 0.4 - 0.05, 0, -1.42, s * 0.4 + 0.05, 0.1, -1.24, 'SteelGrayDark', 0.012)
    tubo(p, [(-0.62, 0.54, -0.3), (0.62, 0.54, -0.3)], 0.045, 'SteelGrayDark', 12)
    for y, z in ((0.3, -0.98), (0.12, -1.32)): cx(p, -0.42, y - 0.045, z - 0.05, 0.42, y + 0.045, z + 0.05, 'WoodDark', 0.012)
    aro(p, (0, 0.13, -1.42), 0.06, 0.013, 'SteelGrayDark', 'z', 14, 6)


@cid('mato_picadeiro', 1.98, 1.50, 1.16, 'tralha de circo: pedestal, bola listrada, claves e argola', fora=True, variantes=2)
def matoPicadeiro(p, rng, i):
    c, n = (-0.4, 0, -0.1), 24
    tor(p, [(0.44, 0), (0.455, 0.02), (0.44, 0.07), (0.37, 0.09)], 'AgedGold', n, c)
    tor(p, [(0.36, 0.085), (0.3, 0.45)], lambda k, q: ('ClothRed', 'EyeWhite')[q // 2 % 2], n, c, liso=False)
    tor(p, [(0.3, 0.44), (0.37, 0.46), (0.385, 0.49), (0.37, 0.52), (0.33, 0.525)], 'AgedGold', n, c), tor(p, [(0.335, 0.522), (0.33, 0.532)], 'ClothBlue', n, c)
    for q in range(12):
        g = math.tau * (q + 0.5) / 12
        x, z = c[0] + math.cos(g) * 0.386, c[2] + math.sin(g) * 0.386
        bolha(p, (x, 0.49, z), 0.02, 'Flash', 7, 4, 'g')
    for q in range(6):
        g = math.tau * q / 6 + 0.13
        with p.frame(c[0] + math.cos(g) * 0.335, 0.27, c[2] + math.sin(g) * 0.335, 90 - math.degrees(g), -9): p.prisma([(math.sin(math.tau * k / 10) * (0.06 if k % 2 == 0 else 0.025), math.cos(math.tau * k / 10) * (0.06 if k % 2 == 0 else 0.025)) for k in range(10)], 'z', -0.01, 0.012, 'BlossomYellow')
    x, z = (0.48, 0.0) if i else (c[0], c[2])
    y = 0.3 if i else 0.83
    bolaListrada_(p, x, y, z, 0.3, ('ClothBlue', 'EyeWhite', 'BlossomYellow', 'ClothRed', 'EyeWhite', 'LabTeal'))
    for s in (-1, 1): tor(p, [(0.06, s * 0.285), (0.055, s * 0.302), (0.004, s * 0.304)], 'EyeWhite', 12, (x, y, z))
    for q in range(3):
        with p.frame(0.36 + q * 0.14, 0.062, 0.44 - q * 0.06, 35 + q * 28): tor(p, [(0.012, -0.02), (0.024, -0.015), (0.024, 0.0), (0.014, 0.012), (0.015, 0.18), (0.03, 0.25), (0.055, 0.34), (0.06, 0.39), (0.045, 0.46), (0.022, 0.49), (0.004, 0.495)], lambda k, s_, q=q: 'ClothBlack' if k < 3 else 'EyeWhite' if k in (5, 8) else ('ClothRed', 'LabTeal', 'BlossomYellow')[q], 14, eixo='z')
    if not i:
        n = 28
        aro(p, (0.52, 0.02, -0.32), 0.31, 0.019, 'ClothOrange', 'y', n, 7)
        for q in range(8): molde.cano(p, [(0.52 + math.cos(math.radians(q * 45 + k * 7)) * 0.31, 0.02, -0.32 + math.sin(math.radians(q * 45 + k * 7)) * 0.31) for k in range(4)], 0.0205, 'EyeWhite', 7, 0.0, (True, True))
    with p.frame(-0.02, 0.0, 0.47, 25):
        tor(p, [(0.19, 0), (0.2, 0.008), (0.19, 0.014), (0.115, 0.018), (0.12, 0.1), (0.13, 0.22), (0.128, 0.226), (0.0, 0.228)], lambda k, q: 'ClothRed' if k == 3 else 'ClothBlack', 22)


@cid('mato_pneus', 1.62, 1.56, 1.48, 'pilhas de pneu', fora=True, variantes=3, fundo=True)
def matoPneus(p, rng, i):
    from OFICINA_acervo_ilha_estrada import pneuDeitado
    for q, (x, z, n) in enumerate((((-0.38, -0.34, 5), (0.4, -0.3, 3), (0.0, 0.38, 2)), ((-0.4, 0, 3), (0.4, 0.1, 4)), ((0, -0.3, 6), (-0.36, 0.36, 2), (0.42, 0.36, 1)))[i]):
        for y in range(n): pneuDeitado(p, x + rng.uniform(-0.05, 0.05), y * 0.222, z + rng.uniform(-0.05, 0.05), rng.uniform(0.33, 0.37), 0.225, 18, rng.uniform(0, 90), lama=(y + q) % 2 == 0)


@cid('mato_trator', 2.00, 3.03, 2.56, 'trator velho sem uma roda, enferrujado; frente em +z', fora=True, solido=[(-0.5, 0.3, -0.9, 0.5, 1.4, 1.5), (-1.0, 0, -1.3, 1.0, 1.4, 0.0)], centra='')
def matoTrator(p, rng, i):
    vermelho = lambda a, q: 'HullRed' if (a + q) % 4 else 'Rust'
    p.aneis([[(x, y, z) for x, y in ((-0.36, 0.72), (0.36, 0.72), (0.38, 1.2), (0.26, 1.36), (-0.26, 1.36), (-0.38, 1.2))] for z in (0.0, 0.7, 1.4)], vermelho)
    p.bloco(-0.3, 0.75, 1.4, 0.3, 1.28, 1.46, 'MetalDark')
    for q in range(5): p.bloco(-0.27, 0.8 + q * 0.09, 1.46, 0.27, 0.84 + q * 0.09, 1.475, 'Rust')
    p.bloco(-0.24, 0.5, -0.9, 0.24, 0.95, 1.3, 'Rust')
    for s in (-1, 1):
        with p.frame(s * 0.78, 0.76, -0.62):
            p.torno([(0.42, -0.18), (0.7, -0.18), (0.76, -0.1), (0.76, 0.1), (0.7, 0.18), (0.42, 0.18), (0.4, 0)], 'Rubber', 16, eixo='x', tampas=(False, False))
            p.torno([(0.42, -0.06), (0.2, -0.11), (0.1, -0.11), (0.1, 0.11), (0.2, 0.11), (0.42, 0.06)], 'BlossomYellowDark', 12, eixo='x')
            for q in range(16): p.d.box((0, math.sin(q * 0.3927) * 0.77, math.cos(q * 0.3927) * 0.77), (0.34, 0.06, 0.07), 'Rubber', (0, -math.degrees(q * 0.3927), 0))
        p.aneis([[(s * 0.56, 0.76 + math.sin(a) * r, -0.62 + math.cos(a) * r), (s * 1.0, 0.76 + math.sin(a) * r, -0.62 + math.cos(a) * r), (s * 1.0, 0.76 + math.sin(a) * (r + 0.03), -0.62 + math.cos(a) * (r + 0.03)), (s * 0.56, 0.76 + math.sin(a) * (r + 0.03), -0.62 + math.cos(a) * (r + 0.03))] for r, a in [(0.86, math.radians(30 + q * 24)) for q in range(6)]], 'HullRed')
        p.k.box((s * 0.42, 1.08, 1.49), (0.14, 0.14, 0.05), 'EyeWhite')
    p.torno([(0.2, -0.09), (0.36, -0.09), (0.36, 0.09), (0.2, 0.09)], 'Rubber', 12, (0.55, 0.36, 1.15), 'x')
    p.barra((-0.6, 0.42, 1.15), (0.5, 0.42, 1.15), 0.09, 0.09, 'Rust')
    coxim(p, 0, 1.0, -0.62, 0.46, 0.1, 0.42, 'Black', r=0.08)
    p.bloco(-0.22, 1.05, -0.88, 0.22, 1.42, -0.8, 'Black', 0.02)
    p.barra((0, 1.2, 0.0), (0, 1.55, -0.26), 0.04, 0.04, 'MetalDark')
    with p.frame(0, 1.56, -0.26, 0, 32): p.cano([(math.cos(math.tau * q / 12) * 0.2, 0, math.sin(math.tau * q / 12) * 0.2) for q in range(12)], 0.016, 'Black', 5, fechado=True)
    p.cano([(0.18, 1.34, 1.0), (0.18, 2.2, 1.0), (0.18, 2.36, 0.9)], 0.045, 'Rust', 7, 0.05)
    for a in (-0.5, 0.5):
        for z in (-1.1, 0.0): p.barra((a, 1.0, z), (a, 2.5, z), 0.045, 0.045, 'HullRed')
    p.bloco(-0.68, 2.5, -1.25, 0.68, 2.56, 0.2, 'Rust', 0.01)


@cid('mato_roupas', 1.40, 1.08, 0.47, 'monte de roupa rasgada, sapatos e uma mochila', fora=True, solido=None, variantes=3)
def matoRoupas(p, rng, i):
    cores = ('ClothRed', 'Denim', 'ClothYellow', 'ClothGray', 'ClothOlive', 'EyeWhite', 'ClothPink', 'LabTeal')
    centro = lambda x, z: 0.12 * math.exp(-((x - 0.05) ** 2 + z * z) / 0.075)
    base = rng.uniform(0, 20)
    for q in range(6):
        a, d = q * 1.05 + i, (0.21, 0.23, 0.2, 0.12, 0.1, 0.03)[q]
        x0, z0, giro_ = 0.05 + math.cos(a) * d, math.sin(a) * d, rng.uniform(0, 3.1)
        w, h = rng.uniform(0.2, 0.26), rng.uniform(0.17, 0.22)
        c, s = math.cos(giro_), math.sin(giro_)
        cor = cores[(q * 3 + i * 2) % 8]
        risca = q % 3 == 1
        n, m = 10, 9
        grade = []
        for k in range(n + 1):
            linha = []
            for j in range(m + 1):
                u, v = -1 + 2 * k / n, -1 + 2 * j / m
                borda = 1 + 0.22 * ruido_(k * 0.9 + base, j * 1.1 + q * 3)
                x, z = u * w * borda * (1 - 0.18 * v * v), v * h * borda
                X, Z = x0 + x * c - z * s, z0 + x * s + z * c
                r = max(abs(u), abs(v))
                y = 0.014 + q * 0.03 * (1 - r ** 4) + centro(X, Z) * (0.35 + q * 0.13) + 0.11 * abs(ruido_(X * 7 + q * 5, Z * 11 + base)) * (1.15 - r)
                linha.append((X, max(0.012, y), Z))
            grade.append(linha)
        pele(p, grade, (lambda a_, j, cor=cor: 'EyeWhite' if j % 3 == 1 else cor) if risca else cor, 0.01)
        if q in (1, 4):
            for lado in (-1, 1):
                tx, tz = x0 + (lado * w * 0.9) * c, z0 + (lado * w * 0.9) * s
                ang = giro_ + (0 if lado > 0 else math.pi) + rng.uniform(-0.6, 0.6)
                pts = [(tx, 0.06 + centro(tx, tz) * 0.5, tz), (tx + math.cos(ang) * 0.12, 0.045, tz + math.sin(ang) * 0.12), (tx + math.cos(ang + 0.5) * 0.23, 0.035, tz + math.sin(ang + 0.5) * 0.23)]
                tubo(p, spline(pts, 3), [0.062, 0.06, 0.058, 0.055, 0.052, 0.05, 0.052], cor, 8, achata=0.5)

    def sapato(x, z, g, cor, deita=0, bota=False):
        with p.frame(x, 0.0, z, g, 0, deita):
            sola = lambda y, e=1.0: [(u * e, y, v * e) for u, v in ((0.032, -0.12), (0.04, -0.04), (0.046, 0.05), (0.038, 0.11), (0.0, 0.135), (-0.034, 0.11), (-0.036, 0.05), (-0.03, -0.04), (-0.03, -0.12), (0, -0.13))]
            p.aneis([sola(0.0), sola(0.026)], 'EyeWhite' if not bota else 'ClothBlack')
            corpo = [sola(0.026, 0.96), [(u * 0.94, 0.062 if v < 0.09 else 0.05, v * 0.95) for u, _, v in sola(0)], [(u * 0.8, 0.095 if v < 0.02 else 0.072, v * 0.86 - 0.012) for u, _, v in sola(0)], [(u * 0.72, 0.13 if bota else 0.11, min(v, 0.02) * 0.8 - 0.03) for u, _, v in sola(0)]]
            if bota: corpo += [[(u * 0.85, 0.21, min(v, 0.01) * 0.8 - 0.035) for u, _, v in sola(0)], [(u * 0.62, 0.17, min(v, 0.01) * 0.6 - 0.04) for u, _, v in sola(0)]]
            else: corpo += [[(u * 0.5, 0.07, min(v, 0.0) * 0.6 - 0.04) for u, _, v in sola(0)]]
            p.aneis(corpo, lambda k, s: 'ClothBlack' if k == len(corpo) - 2 else cor, liso=True)
            for k in range(3): ripa(p, (-0.022, 0.082 + k * 0.012, 0.045 - k * 0.024), (0.022, 0.082 + k * 0.012, 0.045 - k * 0.024), 0.008, 0.006, 'EyeWhite', 0, 'd')
    sapato(0.5, 0.26, 25, ('ClothRed', 'CharLeatherDark', 'ClothNavy')[i], 0, i == 1), sapato(0.55, -0.02, -50, ('ClothRed', 'CharLeatherDark', 'ClothNavy')[i], 0, i == 1)
    cor = ('ClothOrange', 'ClothNavy', 'ClothGreen')[i]
    with p.frame(-0.44, 0.0, -0.18, 32, -14):
        with p.frame(0, 0.02, 0.0):
            macio(p, -0.17, 0, -0.1, 0.17, 0.4, 0.1, cor, 0.075, 0.06, 4, 3)
            macio(p, -0.125, 0.03, 0.08, 0.125, 0.2, 0.15, cor, 0.04, 0.03, 3, 2), tubo(p, [(-0.1, 0.165, 0.147), (0.1, 0.165, 0.147)], 0.006, 'Brass', 4)
            pele(p, [[(x, y, z) for x in (-0.15, -0.07, 0.07, 0.15)] for y, z in ((0.39, -0.08), (0.425, 0.0), (0.39, 0.105), (0.3, 0.125), (0.24, 0.135))], 'Leather', 0.012)
            for x in (-0.08, 0.08): cx(p, x - 0.014, 0.19, 0.14, x + 0.014, 0.28, 0.152, 'CharLeatherDark', 0), cx(p, x - 0.02, 0.22, 0.15, x + 0.02, 0.25, 0.158, 'Brass', 0)
            for s in (-1, 1): tubo(p, spline([(s * 0.08, 0.36, -0.09), (s * 0.12, 0.26, -0.17), (s * 0.12, 0.1, -0.15), (s * 0.11, 0.04, -0.09)], 3), 0.014, 'Leather', 5, achata=2.0)
            tubo(p, [(-0.03, 0.4, -0.06), (-0.03, 0.45, -0.06), (0.03, 0.45, -0.06), (0.03, 0.4, -0.06)], 0.008, 'Leather', 5, 0.02)


@cid('mato_ovos', 1.38, 1.38, 0.71, 'ninhada de ovos de casca grossa em cama de palha', fora=True, variantes=2, solido=[(-0.4, 0, -0.4, 0.4, 0.5, 0.4)])
def matoOvos(p, rng, i):
    fm.livre(p)
    p.torno([(0.6, 0.0), (0.585, 0.07), (0.53, 0.15), (0.46, 0.17), (0.38, 0.13), (0.28, 0.1), (0.04, 0.09)], lambda a, q: 'HayDark' if (a + q) % 5 else 'DryBush', 22, liso=False)
    for q in range(150):
        a, camada_ = q * 2.39996, q % 4
        r, y = (0.585, 0.545, 0.5, 0.42)[camada_] + rng.uniform(-0.02, 0.02), (0.045, 0.1, 0.155, 0.16)[camada_] + rng.uniform(-0.01, 0.02)
        g, comp = a + math.pi / 2 + rng.uniform(-0.45, 0.45), rng.uniform(0.2, 0.36)
        m = Vector((math.cos(a) * r, y, math.sin(a) * r))
        d = Vector((math.cos(g), rng.uniform(-0.16, 0.22), math.sin(g))) * comp / 2
        meio = m * 1.03 + Vector((0, 0.012, 0))
        p.cano([m - d, meio, m + d], [0.004, 0.0095, 0.003], ('Hay', 'HayDark', 'DryBush', 'LogLight')[(q // 4) % 4], 4, em='k' if q % 3 else 'd', tampas=(False, False))
    for q in range(9):
        a = q * 0.7
        p.cano([(math.cos(a) * 0.44, 0.13, math.sin(a) * 0.44), (math.cos(a + 0.3) * 0.56, 0.17 + 0.03 * (q % 2), math.sin(a + 0.3) * 0.56), (math.cos(a + 0.62) * 0.57, 0.09, math.sin(a + 0.62) * 0.57)], [0.014, 0.012, 0.005], 'BarkGray', 6)
    casca_, tons = (('Bone', ('FleaDark', 'LichPurple', 'FleaLight')), ('Verdigris', ('BarkDark', 'VerdigrisDark', 'CharLeatherDark')))[i]
    ovos = ((0.0, 0.03, 0.29, 5, 0), (0.27, 0.05, 0.245, -16, 80), (-0.05, 0.28, 0.25, 17, 190 - 180), (-0.26, -0.02, 0.255, -18, 280), (0.05, -0.26, 0.235, 18, 170))
    for q, (x, z, h, tomba, g) in enumerate(ovos):
        with p.frame(x, 0.09 + h * 0.97, z, g, tomba):
            perfil = [(math.sin(math.pi * k / 11) * 0.74 * h * (1 - 0.13 * -math.cos(math.pi * k / 11)), -math.cos(math.pi * k / 11) * h) for k in range(12)]
            quebra = q == 2
            p.torno(perfil if not quebra else perfil[:9], casca_, 18, tampas=(True, not quebra))
            for k in range(16):
                a, v = k * 2.39996 + q, 0.86 - 1.45 * (k + 0.5) / 16
                if quebra and v > 0.45: continue
                e = math.asin(v)
                d = Vector((math.cos(a) * math.cos(e) * 0.74 * (1 - 0.13 * v), math.sin(e), math.sin(a) * math.cos(e) * 0.74 * (1 - 0.13 * v))) * h
                nor = Vector((d.x / 0.55, d.y, d.z / 0.55)).normalized()
                w = rng.uniform(0.014, 0.036)
                with fm.cabeca(p, d - nor * 0.004, nor, rng.uniform(-3, 3)): p.aneis([[(math.cos(math.tau * u / 7) * w * f * (1 + 0.3 * math.sin(u * 2.3 + k)), y_, math.sin(math.tau * u / 7) * w * f * (1 + 0.3 * math.sin(u * 2.3 + k))) for u in range(7)] for f, y_ in ((1.0, 0.0), (0.8, 0.0085))], tons[k % 3], (False, True), True, 'k' if w > 0.025 else 'd')
            if quebra:
                r0, y0 = perfil[8]
                dente = [(math.cos(math.tau * k / 18) * r0, y0 + (0.05 if k % 2 else 0.0) + 0.012 * math.sin(k * 1.9), math.sin(math.tau * k / 18) * r0) for k in range(18)]
                p.aneis([[(math.cos(math.tau * (k + 0.5) / 18) * r0, y0, math.sin(math.tau * (k + 0.5) / 18) * r0) for k in range(18)], dente, [(u[0] * 0.93, u[1], u[2] * 0.93) for u in dente]], casca_, (False, False), False)
                parede = [[(u[0] * 0.93, u[1], u[2] * 0.93) for u in dente + dente[:1]], [(math.cos(math.tau * k / 18) * r0 * 0.8, y0 - 0.1, math.sin(math.tau * k / 18) * r0 * 0.8) for k in range(19)]]
                fm.lamina(p, parede, 'EyeWhite')
                p.torno([(r0 * 0.82, y0 - 0.09), (0.02, y0 - 0.075)], 'ToxicLight' if i else 'LumeViolet', 18, tampas=(False, True), em='k')
    for q in range(5): fm.escama(p, (0.4 * math.cos(q * 0.5 + 1.2), 0.2, 0.42 * math.sin(q * 0.5 + 1.2)), (math.cos(q), 1.5, math.sin(q)), (1, 0.1, q - 2), 0.08, 0.07, casca_, 0.1)


grupos = {
    'mato_casa': ['mato_couro', 'mato_trofeu', 'mato_cavalete', 'mato_telas', 'mato_escultura', 'mato_galinheiro', 'mato_bananeira', 'mato_rede', 'lareira_suspensa', 'mato_vitrola', 'mato_pilao', 'mato_mapa_trilha', 'mato_caiaque'],
    'mato_agua': ['mato_fumeiro', 'mato_guindastinho', 'mato_varas', 'mato_jirau', 'mato_catre', 'mato_chuva', 'mato_recados', 'fogueira_panela'],
    'mato_bicho': ['mato_cavalinho', 'mato_canhao_circo', 'mato_picadeiro', 'mato_pneus', 'mato_trator', 'mato_roupas', 'mato_ovos']}

if __name__ == '__main__': trabalha(__file__, grupos)
