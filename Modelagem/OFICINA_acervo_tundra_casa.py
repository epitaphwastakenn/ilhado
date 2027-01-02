from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma import pele as corpoPele, seccoes, corda, vela
from OFICINA_acervo_mecanica import lenho
from OFICINA_acervo_ferragem import panoPregas, lencolDobras
from OFICINA_acervo_tundra_neve import bolo_neve, lombada

__all__ = ['bota', 'casaco', 'cachecol', 'muroPedra', 'machado', 'novelo', 'galhada', 'esqui', 'raquete', 'lenhaRachada']
pedrasFrias = ('CastleStone', 'StoneBlock', 'Scree', 'StoneDust', 'SlateRock', 'CastleStone')


def caixaZ(x0, x1, y, z): return lambda u, v, t: (u, v, z + t)


def muroPedra(p, x0, x1, y0, y1, z, rng, fiada=0.2, larg=(0.2, 0.42), sai=0.045, cores=pedrasFrias, base='BasaltLight', giro=None, em='k'):
    n = max(1, round((y1 - y0) / fiada))
    h = (y1 - y0) / n
    monta = giro or (lambda u, v, t: (u, v, z + t))
    p.camada(em).face([monta(x0, y0, 0), monta(x1, y0, 0), monta(x1, y1, 0), monta(x0, y1, 0)], base)
    for j in range(n):
        ws = []
        while sum(ws) < x1 - x0: ws.append(rng.uniform(*larg))
        k, u = (x1 - x0) / sum(ws), x0
        for w in ws:
            w *= k
            a, b, c, d, g = u + 0.008, u + w - 0.008, y0 + h * j + 0.008, y0 + h * (j + 1) - 0.008, min(w, h) * 0.26
            q = lambda: rng.uniform(0.4, 1.3) * g
            pts = [(a + q(), c), (b - q(), c), (b, c + q()), (b, d - q()), (b - q(), d), (a + q(), d), (a, d - q()), (a, c + q())]
            laminaFina(p, pts, sai * rng.uniform(0.7, 1.25), rng.choice(cores), monta, 0.016, em)
            u += w


def lenhaRachada(p, x, y, z, comp, r, rng, eixo='z', em='k', giro=None):
    g = rng.uniform(0, math.tau) if giro is None else giro
    tipo = rng.random()
    if tipo < 0.3: pts = [(math.cos(math.tau * i / 9) * r * 0.86, math.sin(math.tau * i / 9) * r * 0.86, 0) for i in range(9)]
    else:
        f = 0.5 if tipo < 0.72 else 0.27
        n = 6 if f == 0.5 else 4
        pts = [(math.cos(math.tau * f * i / n) * r * 1.12 - r * 0.2, math.sin(math.tau * f * i / n) * r * 1.12 - r * (0.42 if f == 0.5 else 0.45), 1 if i == n else 0) for i in range(n + 1)] + ([(-r * 0.2, -r * 0.45, 1)] if f < 0.5 else [])
    c, s = math.cos(g), math.sin(g)
    pts = [(u * c - v * s, u * s + v * c, t) for u, v, t in pts]
    dz = rng.uniform(-0.02, 0.02)
    monta = (lambda u, v, t: (x + u, y + v, z + t)) if eixo == 'z' else (lambda u, v, t: (x + t, y + v, z - u))
    linhas = [[monta(u * f, v * f, t) for u, v, _ in pts] for t, f in ((-comp / 2 + dz, 0.95), (-comp / 2 + dz + 0.008, 1), (comp / 2 + dz - 0.008, 1), (comp / 2 + dz, 0.95))]
    casca = rng.choice(('BarkLight', 'BarkDark', 'BarkGray'))
    p.aneis(linhas, lambda i, k: ('LogEnd' if pts[k % len(pts)][2] else casca) if i == 1 else 'LogLight', (False, False), em=em)
    for q in (linhas[0][::-1], linhas[-1]): p.face(q, rng.choice(('LogEnd', 'LogEnd', 'LogLight')), em)


def machado(p, a, b, cor='SteelGrayLight', cabo='LogLight', giro=0):
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    lado = d.cross(Vector((0, 0, 1)) if abs(d.z) < 0.8 else Vector((1, 0, 0))).normalized()
    if giro: lado = Matrix.Rotation(math.radians(giro), 3, d) @ lado
    nor = d.cross(lado)
    L = (b - a).length
    varreFina(p, [a.lerp(b, t) + lado * math.sin(t * math.pi * 1.5) * 0.014 for t in (0, 0.12, 0.3, 0.5, 0.7, 0.88, 1.0)], 0.024, 0.038, cabo, nor, r=0.01, n=2, liso=True, escala=lambda t: 1.0 + 0.35 * (t > 0.9))
    c = a + d * 0.07
    perfil = [(-0.05, 0.036), (0.03, 0.034), (0.085, 0.05), (0.15, 0.085), (0.168, 0.02), (0.165, -0.05), (0.14, -0.1), (0.075, -0.045), (0.03, -0.034), (-0.05, -0.032)]
    linhas = [[c + lado * u + d * -v + nor * (s * (0.021 if u < 0.05 else max(0.0025, 0.021 * (0.17 - u) / 0.12))) for u, v in perfil] for s in (-1, 1)]
    p.aneis(linhas, lambda i, k: cor if 1 < k < 7 else 'HullRed')
    return L


def bota(p, x, z, giro=0, cor='Leather', sola='CharStrap', h=0.3, y=0.0, lado=1, forro='CharFur', tomba=0):
    with p.frame(x, y, z, giro, 0, tomba):
        s = [((0, 0.055, -0.095), 0.034, 0.04, 0.03), ((0, 0.06, -0.07), 0.043, 0.055, 0.036), ((0, 0.062, -0.01), 0.045, 0.075, 0.038), ((lado * 0.006, 0.055, 0.06), 0.05, 0.055, 0.032), ((lado * 0.01, 0.05, 0.12), 0.052, 0.036, 0.028), ((lado * 0.006, 0.047, 0.162), 0.036, 0.025, 0.022), ((lado * 0.004, 0.046, 0.178), 0.014, 0.012, 0.012)]
        corpoPele(p, seccoes(s, 2), cor, 12)
        cano = [(0.043, 0.048, 0.07, -0.035), (0.045, 0.052, 0.13, -0.045), (0.05, 0.055, 0.2, -0.05), (0.056, 0.06, h - 0.02, -0.05), (0.057, 0.061, h, -0.05), (0.046, 0.05, h, -0.05), (0.04, 0.044, h - 0.08, -0.05)]
        p.aneis([[(math.cos(math.tau * i / 12) * a, y_, zz + math.sin(math.tau * i / 12) * b) for i in range(12)] for a, b, y_, zz in cano], lambda i, k: forro if i >= 4 else cor, (False, True), True)
        tor(p, [(0.055, h - 0.035), (0.066, h - 0.02), (0.066, h + 0.008), (0.05, h + 0.012)], forro, 12, (0, 0, -0.05))
        contorno = [(-0.036, -0.13), (0.036, -0.13), (0.044, -0.09), (0.04, -0.02), (0.052 + lado * 0.008, 0.07), (0.05 + lado * 0.01, 0.14), (0.028 + lado * 0.006, 0.187), (-0.028 + lado * 0.006, 0.187), (-0.05 + lado * 0.01, 0.14), (-0.052 + lado * 0.008, 0.07), (-0.04, -0.02), (-0.044, -0.09)]
        laminaFina(p, contorno, 0.03, sola, lambda u, v, t: (u, t, v), 0.005)
        cx(p, -0.04, 0, -0.127, 0.04, 0.012, -0.04, sola, 0.004)
        for j in range(4):
            yy, zz = 0.1 + j * 0.036, 0.034 - j * 0.013
            for a, b in ((-1, 1), (1, -1)): tubo(p, [(a * 0.026, yy, zz - 0.006), (0, yy + 0.011, zz + 0.012), (b * 0.026, yy + 0.02, zz - 0.012)], 0.0035, 'CharFur', 4, em='d')


def dobrado(p, niveis, cor, n=28, ondas=7, em='k', tampas=(True, True), liso=True): return p.aneis([[(cx_ + math.cos(math.tau * i / n) * a * (1 + o * math.sin(math.tau * i * ondas / n + y * 3)), y, cz + math.sin(math.tau * i / n) * b * (1 + o * math.sin(math.tau * i * ondas / n + y * 3))) for i in range(n)] for a, b, y, cx_, cz, o in niveis], cor, tampas, liso, em)


def casaco(p, x, y, z, cor='ClothRed', cor2='CharFur', comp=0.95, giro=0, botoes='Brass', gola=True, larg=1.0, barra=None):
    with p.frame(x, y, z, giro):
        w = larg
        dobrado(p, [(0.215 * w, 0.1, -comp, 0, 0, 0.1), (0.21 * w, 0.098, -comp + 0.03, 0, 0, 0.1), (0.185 * w, 0.085, -comp * 0.6, 0, 0, 0.06), (0.18 * w, 0.082, -0.36, 0, 0, 0.03), (0.195 * w, 0.082, -0.16, 0, 0, 0.0), (0.17 * w, 0.07, -0.075, 0, 0, 0), (0.1 * w, 0.055, -0.03, 0, 0, 0), (0.06, 0.045, -0.005, 0, 0, 0)], (lambda i, k: barra if i < 1 else cor) if barra else cor)
        for s in (-1, 1):
            pts = suaveFina([(s * 0.13 * w, -0.075, 0), (s * 0.2 * w, -0.14, 0.012), (s * 0.235 * w, -0.32, 0.03), (s * 0.245 * w, -0.56, 0.05)], 3)
            tubo(p, pts, [0.05, 0.06, 0.06, 0.057, 0.055, 0.052, 0.05, 0.048, 0.047, 0.046], cor, 10)
            tor(p, [(0.05, 0), (0.056, 0.012), (0.056, 0.05), (0.048, 0.06)], cor2, 10, (s * 0.245 * w, -0.61, 0.052))
            macio(p, s * 0.06 * w, -0.52, 0.07, s * 0.15 * w, -0.42, 0.098, cor, 0.012, n=2)
            macio(p, s * 0.055 * w, -0.44, 0.08, s * 0.155 * w, -0.405, 0.106, cor2 if barra else cor, 0.01, n=2, em='d')
        varreFina(p, [(0, -0.07, 0.07), (0, -0.16, 0.086), (0, -0.36, 0.088), (0, -comp * 0.6, 0.092), (0, -comp + 0.012, 0.104)], 0.034, 0.012, cor2 if barra else cor, (1, 0, 0))
        for j in range(4): tor(p, [(0.013, 0), (0.013, 0.006), (0.006, 0.009)], botoes, 8, (0.012, -0.17 - j * 0.13, 0.096), 'z', em='d')
        if gola: aro(p, (0, -0.035, 0.012), 0.088, 0.03, cor2, 'y', 14, 7, achata=0.8, ex=1.1)
        tubo(p, [(0, -0.02, -0.03), (0, 0.045, -0.045), (0, 0.05, -0.02)], 0.006, 'CharStrap', 5)


def cachecol(p, x, y, z, cores=('ClothGreen', 'CharFur'), comp=0.62, giro=0, larg=0.11):
    with p.frame(x, y, z, giro):
        for s, c in ((-1, comp), (1, comp * 0.78)):
            n = 12
            linhas = []
            for i in range(n + 1):
                t = i / n
                linhas.append([(s * (0.014 + 0.028 * min(1, t * 4)) + larg * 0.55 * (u - 0.5) * (0.6 + 0.4 * min(1, t * 3)) + 0.006 * math.sin(t * 9), 0.012 - c * t, 0.022 + 0.014 * math.sin(math.pi * u) + 0.012 * math.sin(t * 7 + s) + 0.02 * (1 - t) * (t < 0.2)) for u in (0, 0.25, 0.5, 0.75, 1)])
            pele(p, linhas[::-1], lambda i, j: cores[(i // 2) % len(cores)], 0.014)
            for q in range(6):
                xx = s * 0.042 + larg * 0.55 * ((q + 0.5) / 6 - 0.5) + 0.006 * math.sin(9)
                ripa(p, (xx, 0.016 - c, 0.026 + 0.012 * math.sin(7 + s)), (xx + 0.004, -0.045 - c, 0.026 + 0.012 * math.sin(7 + s)), 0.007, 0.007, cores[0], 0, 'd')
        aro(p, (0, 0.012, 0.012), 0.03, 0.016, cores[0], 'x', 12, 7, de=0, ate=180, ex=1.0)


def galhada(p, x, y, z, s=1.0, cor='Bone', ponta='CharFur', lado=1):
    a = lado
    tronco_ = suaveFina([(x + a * 0.05 * s, y, z), (x + a * 0.15 * s, y + 0.05 * s, z + 0.03 * s), (x + a * 0.31 * s, y + 0.18 * s, z + 0.06 * s), (x + a * 0.37 * s, y + 0.38 * s, z + 0.05 * s), (x + a * 0.31 * s, y + 0.58 * s, z + 0.06 * s)], 4)
    r = [0.03 * s * (1 - 0.72 * i / (len(tronco_) - 1)) for i in range(len(tronco_))]
    tubo(p, tronco_, r, cor, 8)
    tor(p, [(0.036 * s, -0.01), (0.044 * s, 0.0), (0.036 * s, 0.012)], 'BarkGray', 9, tuple(tronco_[0]), 'x')
    for i, (dx, dy, dz, c) in ((2, (-0.02, 0.15, 0.13, 1)), (6, (0.1, 0.15, 0.06, 1)), (9, (0.12, 0.17, 0.02, 1)), (12, (0.1, 0.16, 0.02, 0.8))):
        q = tronco_[i]
        f = Vector((a * dx, dy, dz)) * s
        tubo(p, suaveFina([q - f * 0.05, q + f * 0.45 + Vector((a * 0.02 * s, -0.01 * s, 0)), q + f], 3), [r[i] * 0.72, r[i] * 0.66, r[i] * 0.6, r[i] * 0.5, r[i] * 0.4, r[i] * 0.28, 0.003], cor, 7)


def esqui(p, x, y0, y1, z, cor='LogLight', faixa='HullRed', w=0.075, em='k'):
    L, pts = y1 - y0, []
    for t in (0, 0.02, 0.2, 0.44, 0.5, 0.56, 0.8, 0.88, 0.93, 0.97, 1.0):
        pts.append((x, y0 + L * t, z + 0.012 * math.sin(math.pi * min(1, t / 0.88)) + (0.16 * ((t - 0.86) / 0.14) ** 2 if t > 0.86 else 0)))
    varreFina(p, pts, w, 0.014, cor, (1, 0, 0), r=0.004, escala=lambda t: (0.94 if t < 0.85 else 1.05 if t < 0.95 else 0.28, 1))
    for a, b, c in ((0.62, 0.66, faixa), (0.68, 0.7, 'CharFur'), (0.72, 0.76, faixa)): cx(p, x - w * 0.46, y0 + L * a, z + 0.012, x + w * 0.46, y0 + L * b, z + 0.024, c, 0.002, 'd')
    macio(p, x - w * 0.4, y0 + L * 0.45, z + 0.014, x + w * 0.4, y0 + L * 0.57, z + 0.034, 'Rubber', 0.012, n=2)
    aro(p, (x, y0 + L * 0.53, z + 0.02), w * 0.55, 0.008, 'Leather', 'y', 10, 5, de=0, ate=180)


def bastao(p, a, b, cor='LogLight', em='k'):
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    tubo(p, [a, a.lerp(b, 0.06), b], [0.003, 0.011, 0.012], cor, 7)
    tubo(p, [b - d * 0.12, b - d * 0.02, b + d * 0.012], [0.017, 0.019, 0.012], 'Leather', 8)
    c = a.lerp(b, 0.07)
    aro(p, tuple(c), 0.055, 0.006, 'Leather', 'y', 14, 5)
    for i in range(2): tubo(p, [c + Vector((math.cos(i * 1.57) * 0.055, 0, math.sin(i * 1.57) * 0.055)), c - Vector((math.cos(i * 1.57) * 0.055, 0, math.sin(i * 1.57) * 0.055))], 0.004, 'CharFur', 4)
    aro(p, tuple(b - d * 0.05 + Vector((0.03, -0.04, 0))), 0.045, 0.004, 'Leather', 'z', 10, 4)


def raquete(p, x, y, z, s=1.0, giro=0, cor='LogLight', trama='CharFur'):
    with p.frame(x, y, z, 0, 0, giro):
        volta = suaveFina([(0, -0.44 * s, 0.014), (0.05 * s, -0.26 * s, 0.014), (0.125 * s, -0.06 * s, 0.014), (0.14 * s, 0.14 * s, 0.014), (0.09 * s, 0.29 * s, 0.024), (0, 0.345 * s, 0.032), (-0.09 * s, 0.29 * s, 0.024), (-0.14 * s, 0.14 * s, 0.014), (-0.125 * s, -0.06 * s, 0.014), (-0.05 * s, -0.26 * s, 0.014)], 4, True)
        tubo(p, volta, 0.012, cor, 7, fechado=True)
        dentro = lambda v: max([abs(q.x) for q in volta if abs(q.y - v) < 0.035 * s] or [0])
        for v in (0.17 * s, -0.09 * s): ripa(p, (-dentro(v) , v, 0.016), (dentro(v), v, 0.016), 0.022, 0.014, cor, 0.004)
        for k in range(-7, 9):
            for m in (-1, 1):
                pts = [(u * 0.02 * s, k * 0.055 * s + m * u * 0.026 * s) for u in range(-9, 10)]
                pts = [q for q in pts if abs(q[0]) < dentro(q[1]) - 0.002 and -0.36 * s < q[1] < 0.32 * s]
                if len(pts) > 2: tubo(p, [(*pts[0], 0.015), (*pts[-1], 0.017)], 0.0032, trama, 4, liso=False)
        macio(p, -0.04 * s, -0.03 * s, 0.018, 0.04 * s, 0.12 * s, 0.03, 'Leather', 0.012, n=2)
        aro(p, (0, 0.05 * s, 0.026), 0.05 * s, 0.007, 'Leather', 'y', 10, 5, de=0, ate=180)


def novelo(p, x, y, z, r, cor, rng, em='k'):
    bolha(p, (x, y, z), r * 0.93, cor, 12, 7, em)
    for k in range(7):
        a, b = rng.uniform(0, math.pi), rng.uniform(0.2, 1.3)
        u, v = Vector((math.cos(a), 0, math.sin(a))), Vector((-math.sin(a) * math.cos(b), math.sin(b), math.cos(a) * math.cos(b)))
        tubo(p, [Vector((x, y, z)) + (u * math.cos(math.tau * i / 14) + v * math.sin(math.tau * i / 14)) * r * 0.955 for i in range(14)], r * 0.075, cor, 4, fechado=True, em=em)


@cid('tu_fogao_lenha', 0.95, 0.86, 2.46, 'fogao a lenha de ferro com cano que entra na parede, chaleira e brasa', frente=0.8, luz=(0, 0.42, 0.42), fundo=True)
def fogaoLenha(p, rng, i=0):
    for x in (-0.36, 0.36):
        for z in (-0.2, 0.24): tubo(p, suaveFina([(x * 0.94, 0.2, z * 0.92), (x * 1.08, 0.12, z * 1.1), (x * 1.0, 0.03, z * 1.05), (x * 1.12, 0.012, z * 1.2)], 3), [0.034, 0.034, 0.034, 0.032, 0.028, 0.024, 0.022, 0.024, 0.026, 0.02], 'MetalDark', 8)
    macio(p, -0.41, 0.17, -0.27, 0.41, 0.74, 0.31, 'CharStrap', 0.045, 0.02, n=3)
    macio(p, -0.45, 0.17, -0.31, 0.45, 0.215, 0.35, 'MetalDark', 0.05, 0.012)
    macio(p, -0.465, 0.74, -0.325, 0.465, 0.785, 0.365, 'MetalDark', 0.05, 0.014)
    for x in (-0.23, 0.2):
        for r, c in ((0.135, 'SteelGrayDark'), (0.08, 'MetalDark'), (0.03, 'SteelGrayDark')): tor(p, [(r, 0.783), (r, 0.789 + (0.135 - r) * 0.04), (r - 0.008, 0.792 + (0.135 - r) * 0.04)], c, 20, (x, 0, 0.12))
    macio(p, -0.36, 0.27, 0.3, 0.06, 0.66, 0.335, 'MetalDark', 0.04, 0.01)
    macio(p, 0.1, 0.27, 0.3, 0.36, 0.66, 0.33, 'MetalDark', 0.03, 0.01)
    macio(p, -0.3, 0.36, 0.322, 0.0, 0.58, 0.338, 'CharStrap', 0.035, 0.006)
    macio(p, -0.278, 0.38, 0.33, -0.022, 0.56, 0.341, 'Ember', 0.03, 0.002, em='g')
    for k in range(5): ripa(p, (-0.24 + k * 0.045, 0.37, 0.346), (-0.24 + k * 0.045, 0.57, 0.346), 0.012, 0.01, 'MetalDark', 0.003)
    for x, s in ((-0.02, 1), (0.13, 1)):
        tubo(p, [(x + 0.03, 0.47, 0.33), (x + 0.03, 0.47, 0.375), (x + 0.03, 0.39, 0.39)], 0.009, 'Brass', 7, 0.02)
        bolha(p, (x + 0.03, 0.385, 0.39), 0.018, 'Brass', 9, 6)
    for x in (-0.36, 0.36):
        for y in (0.33, 0.6): tor(p, [(0.013, -0.03), (0.013, 0.03)], 'Brass', 7, (x * 1.0, y, 0.33), em='d')
    tubo(p, [(-0.43, 0.7, 0.34), (-0.43, 0.7, 0.4), (0.43, 0.7, 0.4), (0.43, 0.7, 0.34)], 0.012, 'Brass', 8, 0.035)
    cx(p, 0.16, 0.45, 0.328, 0.3, 0.54, 0.34, 'CharStrap', 0.006)
    for k in range(3): cx(p, 0.175 + k * 0.042, 0.46, 0.337, 0.2 + k * 0.042, 0.53, 0.345, 'Brass', 0.003, 'd')
    tor(p, [(0.1, 0.785), (0.1, 0.8), (0.078, 0.815), (0.075, 0.83), (0.075, 1.3), (0.083, 1.305), (0.083, 1.33), (0.075, 1.335), (0.075, 1.9)], 'CharStrap', 16, (0.2, 0, -0.17))
    tubo(p, [(0.2, 1.88, -0.17), (0.2, 2.14, -0.17), (0.2, 2.24, -0.24), (0.2, 2.26, -0.36), (0.2, 2.26, -0.43)], [0.075, 0.075, 0.076, 0.075, 0.075], 'CharStrap', 16)
    tor(p, [(0.083, 1.875), (0.083, 1.91)], 'MetalDark', 16, (0.2, 0, -0.17))
    tor(p, [(0.17, -0.43), (0.165, -0.412), (0.09, -0.4)], 'MetalDark', 20, (0.2, 2.26, 0), 'z')
    tubo(p, [(0.27, 1.5, -0.17), (0.32, 1.5, -0.17)], 0.007, 'Brass', 6)
    aro(p, (0.335, 1.5, -0.17), 0.018, 0.006, 'Brass', 'z', 10, 5)
    chaleiraDe(p, -0.23, 0.79, 0.12, rng, 'HullRed')


def chaleiraDe(p, x, y, z, rng, cor='HullRed', s=1.0, giro=35):
    with p.frame(x, y, z, giro, 0, 0, s):
        tor(p, [(0.09, 0), (0.108, 0.012), (0.118, 0.05), (0.108, 0.1), (0.075, 0.135), (0.056, 0.142)], cor, 20)
        tor(p, [(0.062, 0.138), (0.064, 0.146), (0.045, 0.16), (0.012, 0.167), (0.01, 0.178)], cor, 18)
        bolha(p, (0, 0.188, 0), 0.014, 'CharStrap', 9, 6)
        tor(p, [(0.111, 0.016), (0.1125, 0.026)], 'CharFur', 20, tampas=(False, False), em='d')
        bico = suaveFina([(0.095, 0.055, 0), (0.14, 0.08, 0), (0.158, 0.125, 0), (0.185, 0.145, 0)], 3)
        tubo(p, bico, [0.03, 0.027, 0.023, 0.02, 0.018, 0.016, 0.0145, 0.014, 0.0135, 0.015], cor, 10)
        tubo(p, suaveFina([(-0.075, 0.12, 0), (-0.09, 0.2, 0), (-0.04, 0.255, 0), (0.04, 0.255, 0), (0.085, 0.2, 0), (0.07, 0.12, 0)], 3), 0.007, 'SteelGrayDark', 7)
        tubo(p, [(-0.045, 0.254, 0), (0, 0.262, 0), (0.045, 0.254, 0)], [0.012, 0.014, 0.012], 'WoodDark', 9)


@cid('tu_chaleira', 0.36, 0.28, 0.28, 'chaleira esmaltada (azul, vermelha ou creme)', onde='tampo', variantes=3, fundo=True)
def chaleira(p, rng, i=0): chaleiraDe(p, 0, 0, 0, rng, ('BossReserved05', 'HullRed', 'CharFur')[i], giro=0)


@cid('lareira_rustica', 2.2, 0.92, 2.5, 'lareira de pedra do campo com verga de tora, meias e lenha; usar s.lareira(lado, nome=...) para a chamine', onde='parede', frente=0.8, luz=(0, 0.3, 0.36), tampos=[(1.36, -0.95, 0.95, 0.1, 0.5)])
def lareiraRustica(p, rng, i=0):
    for s in (-1, 1):
        a, b = sorted((s * 0.52, s * 0.98))
        cx(p, a, 0.08, 0, b, 1.16, 0.46, 'BasaltLight', 0)
        muroPedra(p, a, b, 0.08, 1.16, 0.46, rng, 0.21, (0.18, 0.34))
        fora = (lambda u, v, t: (s * (0.98 + t), v, (0.46 - u) if s > 0 else u))
        muroPedra(p, 0.0, 0.46, 0.08, 1.16, 0, rng, 0.21, (0.18, 0.3), giro=fora)
        dentro = (lambda u, v, t: (s * (0.514 - t), v, u if s > 0 else 0.46 - u))
        muroPedra(p, 0.02, 0.44, 0.08, 1.02, 0, rng, 0.21, (0.18, 0.3), 0.02, ('SlateDark', 'BasaltDark', 'RockDark'), 'CharStrap', dentro)
    cx(p, -0.53, 0.09, 0.005, 0.53, 1.03, 0.024, 'CharStrap', 0)
    muroPedra(p, -0.5, 0.5, 0.08, 1.02, 0.03, rng, 0.21, (0.2, 0.34), 0.02, ('SlateDark', 'BasaltDark', 'RockDark'), 'CharStrap')
    cx(p, -0.98, 1.0, 0, 0.98, 1.17, 0.44, 'BasaltLight', 0)
    muroPedra(p, -1.06, 1.06, 0, 0.09, 0.86, rng, 0.09, (0.3, 0.5), 0.02)
    cx(p, -1.055, 0, 0, 1.055, 0.07, 0.85, 'CastleStoneDark', 0.01)
    for a, b in ((-1.06, -0.36), (-0.36, 0.38), (0.38, 1.06)): cx(p, a + 0.005, 0.07, 0.0, b - 0.005, 0.1, 0.87, rng.choice(pedrasFrias), 0.012)
    lenho(p, (-1.08, 1.24, 0.37), (1.08, 1.24, 0.37), 0.13, 'BarkLight', lados=12, seed=4, nos=3)
    cx(p, -1.04, 1.31, 0.0, 1.04, 1.365, 0.54, 'WoodDark', 0.014)
    with p.frame(0, 0, 0):
        n = 5
        for j in range(n):
            y0, y1 = 1.365 + 1.1 * j / n, 1.365 + 1.1 * (j + 1) / n
            w = 0.88 - 0.18 * j / (n - 1)
            d = 0.38 - 0.06 * j / (n - 1)
            cx(p, -w, y0, 0, w, y1, d, 'BasaltLight', 0)
            muroPedra(p, -w, w, y0, y1, d, rng, 0.22, (0.24, 0.46), 0.045)
            for s in (-1, 1): muroPedra(p, 0, d, y0, y1, 0, rng, 0.22, (0.16, 0.3), 0.04, giro=(lambda u, v, t, s=s, w=w, d=d: (s * (w + t), v, d - u if s > 0 else u)))
    for x in (-0.26, 0.26):
        tubo(p, [(x, 0.1, 0.14), (x, 0.2, 0.16), (x, 0.2, 0.5), (x, 0.36, 0.54)], 0.014, 'MetalDark', 7, 0.04)
        ripa(p, (x - 0.06, 0.105, 0.5), (x + 0.06, 0.105, 0.5), 0.02, 0.016, 'MetalDark', 0.004)
        ripa(p, (x, 0.1, 0.5), (x, 0.2, 0.5), 0.02, 0.02, 'MetalDark', 0.004)
        bolha(p, (x, 0.375, 0.545), 0.024, 'Brass', 9, 6)
    for a, c, r, s in (((-0.38, 0.265, 0.24), (0.36, 0.27, 0.22), 0.06, 1), ((-0.36, 0.26, 0.38), (0.38, 0.265, 0.4), 0.055, 2), ((-0.3, 0.365, 0.33), (0.31, 0.36, 0.28), 0.05, 3)): lenho(p, a, c, r, 'BarkDark', lados=9, seed=s, nos=0, trechos=2)
    for k in range(9): bolha(p, (rng.uniform(-0.3, 0.3), 0.115, rng.uniform(0.18, 0.44)), rng.uniform(0.02, 0.04), rng.choice(('Ember', 'Fire', 'Ember')), 6, 4, 'g')
    for x, c in ((-0.72, 'HullRed'), (-0.46, 'PineMid'), (0.62, 'HullRed')): meiaDe(p, x, 1.24, 0.515, c, rng)


def meiaDe(p, x, y, z, cor, rng):
    s = [((x, y, z), 0.045, 0.022), ((x, y - 0.1, z + 0.004), 0.044, 0.026), ((x + 0.002, y - 0.19, z + 0.006), 0.046, 0.03), ((x + 0.02, y - 0.25, z + 0.006), 0.048, 0.034), ((x + 0.07, y - 0.285, z + 0.006), 0.036, 0.03), ((x + 0.105, y - 0.29, z + 0.006), 0.014, 0.014)]
    linhas = []
    for (q, a, b), t in zip(s, (0, 0, 10, 45, 80, 90)):
        c, d = math.cos(math.radians(t)), math.sin(math.radians(t))
        linhas.append([(q[0] + math.cos(w) * a * c, q[1] + math.cos(w) * a * d, q[2] + math.sin(w) * b) for w in (math.tau * k / 12 for k in range(12))])
    p.aneis(linhas, lambda i, k: 'CharFur' if i == 4 else cor, liso=True)
    tor(p, [(0.05, -0.05), (0.056, -0.04), (0.056, 0.005), (0.048, 0.014)], 'CharFur', 12, (x, y, z), em='k')


@fino('tu_lenha', 1.74, 0.66, 1.42, 'pilha de lenha rachada entre estacas, com telhadinho de tabua e neve em cima', fora=True)
def lenhaPilha(p, rng, i=0):
    for x in (-0.76, 0.76):
        for z in (-0.2, 0.2): macio(p, x - 0.04, 0, z - 0.04, x + 0.04, 1.2 if z < 0 else 1.06, z + 0.04, 'WoodDark', 0.012, 0.004, n=1, seg=1)
    for z in (-0.2, 0.2): lenho(p, (-0.82, 0.05, z), (0.82, 0.05, z), 0.05, 'BarkGray', lados=8, seed=int(z * 10) + 5, nos=0, trechos=2)
    y, lin = 0.16, 0
    while y < 0.96:
        r, x = 0.066, -0.65 + (0.04 if lin % 2 else 0)
        while x < 0.67:
            q = rng.uniform(0.055, 0.075)
            lenhaRachada(p, x, y + rng.uniform(-0.006, 0.006), rng.uniform(-0.015, 0.015), 0.44, q, rng)
            x += q * 1.86
        y += r * 1.72
        lin += 1
    for x in (-0.76, 0.76): ripa(p, (x, 1.17, -0.3), (x, 1.035, 0.3), 0.06, 0.05, 'WoodDark')
    for k in range(4):
        z = -0.235 + k * 0.155
        ripa(p, (-0.85, 1.195 - (z + 0.235) * 0.225 + 0.012 * (k % 2), z), (0.85, 1.195 - (z + 0.235) * 0.225 + 0.012 * (k % 2), z), 0.17, 0.024, ('PlankDark', 'DeadWood', 'WoodDark', 'PlankDark')[k])
    with p.frame(0, 1.165, 0, 0, 12.7, 0): bolo_neve(p, 0, 0, 0, 1.64, 0.56, 0.16, semente=3, n=26, fundo=0.03)


@fino('tu_toco', 0.95, 0.8, 0.9, 'toco de rachar lenha com machado cravado, lascas e neve', fora=True)
def tocoMachado(p, rng, i=0):
    n, r = 16, 0.27
    sul = [1 + rng.uniform(-0.06, 0.06) for _ in range(n)]
    anel = lambda y, f: [(math.cos(math.tau * k / n) * r * f * sul[k], y, math.sin(math.tau * k / n) * r * f * sul[k]) for k in range(n)]
    p.aneis([anel(0, 1.14), anel(0.06, 1.06), anel(0.2, 1.0), anel(0.42, 0.99), anel(0.435, 0.94)], lambda a, k: 'BarkDark' if k % 5 and k % 7 else 'RootDark', (True, False))
    p.aneis([anel(0.435, 0.94), anel(0.438, 0.7), anel(0.436, 0.68), anel(0.439, 0.4), anel(0.437, 0.38), anel(0.44, 0.05)], lambda a, k: ('LogEnd', 'LogLight', 'LogEnd', 'LogLight', 'LogEnd')[a], (False, True))
    machado(p, (0.02, 0.43, 0.03), (-0.34, 0.86, 0.12))
    for x, z, g in ((0.36, 0.2, 20), (0.3, -0.24, 100), (-0.32, 0.26, 70)):
        with p.frame(x, 0.05, z, g): lenhaRachada(p, 0, 0, 0, 0.3, 0.065, rng)
    for _ in range(9):
        a, d = rng.uniform(0, 6.28), rng.uniform(0.3, 0.42)
        with p.frame(math.cos(a) * d, 0.012, math.sin(a) * d * 0.85, rng.uniform(0, 180)): cx(p, -0.03, -0.012, -0.012, 0.03, 0.004, 0.012, 'LogEnd', 0.003, 'd')
    bolo_neve(p, 0.11, 0.437, -0.11, 0.24, 0.2, 0.045, semente=2, redondo=True, n=12, fundo=0.01, aba=0)


@cid('tu_botas', 1.05, 0.42, 0.62, 'banco porta-botas da entrada: quatro pares, um molhado com pocinha', frente=0.6, variantes=2, fundo=True)
def portaBotas(p, rng, i=0):
    for x in (-0.49, 0.49): laminaFina(p, [(-0.17, 0), (-0.09, 0), (-0.06, 0.05), (0.06, 0.05), (0.09, 0), (0.17, 0), (0.17, 0.46), (-0.17, 0.46)], 0.03, 'PlankDark', lambda u, v, t, x=x: (x - 0.015 + t, v, u))
    for k in range(3): cx(p, -0.52, 0.46, -0.195 + k * 0.132, 0.52, 0.49, -0.068 + k * 0.132, ('PlankLight', 'PlankDark', 'PlankLight')[k], 0.007)
    for z in (-0.11, -0.03, 0.05, 0.13): ripa(p, (-0.475, 0.09, z), (0.475, 0.09, z), 0.05, 0.018, 'PlankDark')
    cores = (('Leather', 'CharStrap', 'BarkDark', 'HullRed'), ('CharLeatherDark', 'PineDark', 'Leather', 'BossReserved05'))[i]
    for k, c in enumerate(cores):
        x = -0.355 + k * 0.236
        for s in (-1, 1): bota(p, x + s * 0.056, 0.005, rng.uniform(-5, 5), c, h=0.27 + 0.03 * (k % 2), y=0.1, lado=s)
    travesseiro(p, (-0.24, 0.52, 0), 0.4, 0.08, 0.33, 'HullRed', n=5, vies='CharFur')
    macio(p, 0.12, 0.49, -0.09, 0.42, 0.55, 0.11, 'CharFur', 0.03, 0.02)
    for k in range(3): cx(p, 0.115, 0.5, -0.05 + k * 0.05, 0.425, 0.553, -0.03 + k * 0.05, 'PineMid', 0.006, 'd')


@cid('tu_cabide', 1.58, 0.34, 1.35, 'cabide de parede com casacos, cachecol, gorro e luvas; y=0.65 deixa a prateleira a 2 m', onde='parede', variantes=2)
def cabideCasacos(p, rng, i=0):
    laminaFina(p, [(-0.72, 1.02), (0.72, 1.02), (0.72, 1.13), (0.66, 1.18), (-0.66, 1.18), (-0.72, 1.13)], 0.028, 'WoodDark', lambda u, v, t: (u, v, t))
    cx(p, -0.74, 1.18, 0, 0.74, 1.208, 0.24, 'PlankDark', 0.008)
    for x in (-0.6, 0, 0.6): laminaFina(p, [(0, 1.18), (0.2, 1.18), (0.17, 1.14), (0.06, 1.1), (0.028, 1.03), (0, 1.03)], 0.026, 'WoodDark', lambda u, v, t, x=x: (x - 0.013 + t, v, u))
    for k in range(5):
        x = -0.6 + k * 0.3
        tubo(p, suaveFina([(x, 1.09, 0.02), (x, 1.055, 0.07), (x, 1.07, 0.105), (x, 1.105, 0.11)], 3), 0.008, 'Brass', 7)
        bolha(p, (x, 1.112, 0.11), 0.014, 'Brass', 8, 5)
    a = (('HullRed', 'CharFur', None), ('BossReserved02', 'WolfGray', None)) if i == 0 else (('PineMid', 'CharFur', None), ('Leather', 'CharFur', None))
    casaco(p, -0.53, 1.05, 0.125, a[0][0], a[0][1], 0.92, 4)
    casaco(p, 0.05, 1.05, 0.13, a[1][0], a[1][1], 0.98, -5, 'SteelGrayLight', larg=1.05)
    cachecol(p, 0.44, 1.08, 0.09, ('PineMid', 'CharFur') if i == 0 else ('HullRed', 'CharFur'), 0.7)
    tor(p, [(0.0935, 1.21), (0.1, 1.215), (0.1, 1.25), (0.09, 1.258), (0.085, 1.29), (0.055, 1.325), (0.01, 1.338)], 'HullRed' if i else 'BlossomYellowDark', 16, (-0.38, 0, 0.12))
    tor(p, [(0.099, 1.208), (0.106, 1.216), (0.106, 1.246), (0.099, 1.252)], 'CharFur', 16, (-0.38, 0, 0.12), tampas=(False, False))
    bolha(p, (-0.38, 1.337, 0.12), 0.026, 'CharFur', 9, 6)
    for s in (0, 1):
        with p.frame(0.2 + s * 0.16, 1.212, 0.11, 20 - s * 45):
            macio(p, -0.04, 0, -0.06, 0.04, 0.032, 0.07, 'BarkDark', 0.034, 0.014)
            macio(p, 0.025, 0.002, -0.02, 0.066, 0.028, 0.045, 'BarkDark', 0.016, 0.012)
            macio(p, -0.044, -0.001, -0.105, 0.044, 0.036, -0.055, 'CharFur', 0.018, 0.012)


@cid('tapete_pele', 1.62, 1.56, 0.12, 'tapete de pele de urso-pardo ou de rena, com volume; pisa por cima', solido=None, variantes=3, fundo=True)
def tapetePele(p, rng, i=0):
    cor, claro, escuro = (('CharFurDark', 'KhakiDark', 'BarkDark'), ('EyeWhite', 'CharFur', 'WolfGray'), ('BarkGray', 'CharFur', 'Leather'))[i]
    forma_ = [(0, 0.66), (0.1, 0.62), (0.2, 0.5), (0.36, 0.55), (0.58, 0.66), (0.7, 0.62), (0.66, 0.5), (0.48, 0.34), (0.44, 0.12), (0.46, -0.14), (0.56, -0.36), (0.74, -0.56), (0.72, -0.68), (0.58, -0.67), (0.36, -0.52), (0.2, -0.54), (0.06, -0.62), (0, -0.7)]
    meia = suaveFina([(a, 0, b) for a, b in forma_], 3)
    volta = [(q.x, q.z) for q in meia] + [(-q.x, q.z) for q in reversed(meia[1:-1])]
    n = len(volta)
    dente = [1 + (0.035 if k % 2 else -0.02) + rng.uniform(-0.012, 0.012) for k in range(n)]
    linhas = [[(u * f * (dente[k] if f > 0.9 else 1), h * (1 + 0.25 * max(0, f - 0.5) * math.sin(k * 0.9 + f * 5)), v * f * (dente[k] if f > 0.9 else 1)) for k, (u, v) in enumerate(volta)] for f, h in ((1.0, 0.002), (0.985, 0.016), (0.9, 0.034), (0.7, 0.04), (0.42, 0.0405), (0.16, 0.041), (0.004, 0.041))]
    p.aneis(linhas, lambda a, k: escuro if a < 2 else cor if a < 3 else claro if a > 4 and i != 0 else cor, (True, True), True)
    if i == 0:
        with p.frame(0, 0.025, 0.66):
            corpoPele(p, seccoes([((0, 0.02, -0.1), 0.09, 0.05, 0.03), ((0, 0.03, 0.0), 0.11, 0.06, 0.04), ((0, 0.025, 0.07), 0.07, 0.04, 0.035), ((0, 0.02, 0.13), 0.045, 0.028, 0.03), ((0, 0.018, 0.155), 0.02, 0.014, 0.018)], 2), cor, 12)
            for s in (-1, 1):
                bolha(p, (s * 0.085, 0.07, -0.02), (0.032, 0.03, 0.015), escuro, 9, 6)
                bolha(p, (s * 0.038, 0.066, 0.068), 0.009, 'EyeBlack', 7, 5)
            bolha(p, (0, 0.034, 0.15), (0.017, 0.012, 0.012), 'EyeBlack', 8, 5)


@cid('tu_chifre', 1.12, 0.26, 1.0, 'galhada de alce em escudo de madeira', onde='parede')
def chifreParede(p, rng, i=0):
    esc = suaveFina([(0, 0, 0), (0.13, 0.08, 0), (0.17, 0.26, 0), (0.12, 0.38, 0), (0, 0.42, 0), (-0.12, 0.38, 0), (-0.17, 0.26, 0), (-0.13, 0.08, 0)], 3, True)
    laminaFina(p, [(q.x, q.y) for q in esc], 0.034, 'WoodDark', lambda u, v, t: (u, v, t), 0.01)
    laminaFina(p, [(q.x * 0.8, 0.21 + (q.y - 0.21) * 0.82) for q in esc], 0.02, 'PlankDark', lambda u, v, t: (u, v, 0.03 + t), 0.008)
    corpoPele(p, seccoes([((0, 0.28, 0.04), 0.075, 0.05, 0.07), ((0, 0.285, 0.075), 0.068, 0.045, 0.06), ((0, 0.285, 0.1), 0.03, 0.025, 0.03)], 2), 'Bone', 12)
    for s in (-1, 1): galhada(p, s * 0.02, 0.3, 0.075, 1.12, lado=s)
    placa = [(-0.06, 0.1), (0.06, 0.1), (0.06, 0.135), (-0.06, 0.135)]
    laminaFina(p, placa, 0.008, 'Brass', lambda u, v, t: (u, v, 0.048 + t), 0.002)


def camaColcha(p, w, L, y, rng, cores, cai_=True):
    macio(p, -w / 2, y, -L / 2, w / 2, y + 0.2, L / 2, 'EyeWhite', 0.06, 0.04)
    nx, nz = 6, 7
    x0, x1, z0, z1 = -w / 2 - 0.025 * cai_, w / 2 + 0.025 * cai_, -L / 2 + 0.5, L / 2 + 0.02
    alto = lambda u, v: y + 0.222 + 0.016 * abs(math.sin(u * nx * math.pi) * math.sin(v * nz * math.pi)) ** 0.5
    linhas, tam = [], 2
    for a in range(-2, nx * tam + 3):
        u = max(0, min(1, a / (nx * tam)))
        x = x0 + (x1 - x0) * u
        cai = {-2: 0.3, -1: 0.14}.get(a, {1: 0.14, 2: 0.3}.get(a - nx * tam, 0)) * (1 if cai_ else 0.2)
        fora = (0.02 if cai_ else 0.004) if cai else 0
        linhas.append([(x + (-fora if a < 0 else fora) * (1 + math.sin(b * 1.3) * 0.5), alto(u, b / (nz * tam)) - cai, z0 + (z1 - z0) * b / (nz * tam)) for b in range(nz * tam + 1)] + [(x + (-fora if a < 0 else fora), alto(u, 1) - max(cai, 0.24), z1 + 0.014)])
    pele(p, linhas[::-1], lambda i, j: cores[((max(0, i - 2) // tam) * 3 + (min(j, nz * tam - 1) // tam) * 5 + ((max(0, i - 2) // tam) * (min(j, nz * tam - 1) // tam)) % 3) % len(cores)] if 1 < i < nx * tam + 2 and j < nz * tam else cores[0], 0.012, fundo='CharFur')
    macio(p, -w / 2 - 0.012, y + 0.16, z0 - 0.12, w / 2 + 0.012, y + 0.235, z0 + 0.05, 'EyeWhite', 0.03, 0.03)
    k = 2 if w > 1.1 else 1
    for q in range(k): travesseiro(p, ((q - (k - 1) / 2) * w * 0.48, y + 0.25, -L / 2 + 0.24), w * 0.9 / k, 0.17, 0.4, 'CharLace', (0, 14, 0), 6, vies='WinterShade')


retalhos = ('HullRed', 'PineMid', 'BlossomYellowDark', 'CharFur', 'BossReserved05', 'MushroomRed', 'CharLace')


@cid('cama_colcha', 1.46, 2.1, 1.2, 'cama de casal de madeira pesada com colcha de retalhos', frente=0.0, fundo=True)
def camaDeColcha(p, rng, i=0):
    for z, h in ((-1.0, 1.12), (1.0, 0.72)):
        for x in (-0.68, 0.68):
            macio(p, x - 0.045, 0, z - 0.045, x + 0.045, h, z + 0.045, 'WoodDark', 0.014, 0.008, n=2)
            tor(p, [(0.03, h), (0.042, h + 0.02), (0.045, h + 0.045), (0.03, h + 0.07), (0.005, h + 0.08)], 'PlankDark', 12, (x, 0, z))
        topo = suaveFina([(-0.64, h - 0.12, 0), (-0.3, h - 0.08, 0), (0, h - 0.01, 0), (0.3, h - 0.08, 0), (0.64, h - 0.12, 0)], 4)
        laminaFina(p, [(-0.64, 0.34), (0.64, 0.34)] + [(q.x, q.y) for q in reversed(topo)], 0.034, 'PlankDark', lambda u, v, t, z=z: (u, v, z - 0.017 + t), 0.007)
    for x in (-0.68, 0.68): cx(p, x - 0.018, 0.22, -0.96, x + 0.018, 0.4, 0.96, 'WoodDark', 0.008)
    cx(p, -0.66, 0.26, -0.95, 0.66, 0.3, 0.95, 'PlankDark', 0)
    camaColcha(p, 1.28, 1.9, 0.3, rng, retalhos)


@cid('cama_alcova', 2.3, 1.2, 2.35, 'cama de alcova: armario fechado de madeira pintada com cortina, colcha, prateleira e lampiao', frente=0.8, fundo=True, luz=(0.78, 1.52, -0.3))
def camaAlcova(p, rng, i=0):
    cor, vivo = 'PineMid', 'HullRed'
    for x in (-1.11, 1.11): cx(p, x - 0.03, 0, -0.58, x + 0.03, 2.2, 0.5, cor, 0.006)
    cx(p, -1.08, 0, -0.58, 1.08, 2.2, -0.555, 'PlankDark', 0)
    for k in range(9): cx(p, -1.075 + k * 0.239, 0.4, -0.556, -1.075 + (k + 1) * 0.239 - 0.006, 2.18, -0.546, ('PlankDark', 'PlankLight', 'PlankDark')[k % 3], 0.003)
    cx(p, -1.15, 2.2, -0.6, 1.15, 2.25, 0.56, cor, 0.01)
    cx(p, -1.12, 2.25, -0.6, 1.12, 2.3, 0.53, vivo, 0.01)
    cx(p, -1.08, 0.05, 0.42, 1.08, 0.52, 0.47, cor, 0.004)
    for k in range(3):
        x = -0.72 + k * 0.72
        almofadaPorta(p, x - 0.31, 0.12, x + 0.31, 0.46, 0.468, 0.02, 'RoofGreen', 0.02)
        tor(p, [(0.02, 0), (0.024, 0.014), (0.012, 0.026)], 'Brass', 10, (x, 0.29, 0.486), 'z')
        florzinha(p, x - 0.2, 0.29, 0.49, 0.045), florzinha(p, x + 0.2, 0.29, 0.49, 0.045)
    cx(p, -1.1, 0.52, 0.38, 1.1, 0.56, 0.5, vivo, 0.01)
    arco = suaveFina([(-1.08, 1.86, 0), (-0.8, 1.9, 0), (-0.5, 2.02, 0), (0, 2.07, 0), (0.5, 2.02, 0), (0.8, 1.9, 0), (1.08, 1.86, 0)], 4)
    laminaFina(p, [(q.x, q.y) for q in arco] + [(1.08, 2.2), (-1.08, 2.2)], 0.04, cor, lambda u, v, t: (u, v, 0.45 + t), 0.006)
    varreFina(p, [(q.x, q.y - 0.004, 0.485) for q in arco], 0.03, 0.03, vivo, (0, 0, 1))
    for x in (-0.55, 0, 0.55): florzinha(p, x, 2.13, 0.492, 0.05)
    cx(p, -1.08, 0.36, -0.55, 1.08, 0.4, 0.42, 'PlankDark', 0)
    with p.frame(0, 0, -0.06, 90): camaColcha(p, 0.92, 2.1, 0.4, rng, retalhos, False)
    tubo(p, [(-1.08, 1.84, 0.4), (1.08, 1.84, 0.4)], 0.012, 'Brass', 8)
    panoPregas(p, ((-1.06, 0.4), (-0.7, 0.4)), 0.6, 1.83, vivo, 0.034, 5, 0.008)
    panoPregas(p, ((0.74, 0.4), (1.06, 0.4)), 0.6, 1.83, vivo, 0.034, 5, 0.008)
    for a, b in ((-1.075, -0.685), (0.725, 1.075)): cx(p, a, 1.1, 0.352, b, 1.125, 0.448, 'Brass', 0.006)
    cx(p, -1.0, 1.42, -0.55, 1.0, 1.446, -0.36, 'PlankLight', 0.006)
    x = -0.9
    for k in range(9):
        w, h = rng.uniform(0.03, 0.05), rng.uniform(0.16, 0.24)
        cx(p, x, 1.446, -0.53, x + w, 1.446 + h, -0.4, rng.choice(('HullRed', 'BossReserved05', 'BlossomYellowDark', 'PineMid', 'Leather')), 0.004)
        x += w + 0.003
    lampiaoDe(p, 0.78, 1.446, -0.46, 0.8)


def florzinha(p, x, y, z, r, cor='CharLace', miolo='BlossomYellowDark'):
    for k in range(6):
        a = math.tau * k / 6
        p.disco((x + math.cos(a) * r * 0.55, y + math.sin(a) * r * 0.55, z + 0.0003 * k), r * 0.36, cor, 6, 'd')
    p.disco((x, y, z + 0.004), r * 0.3, miolo, 8, 'd')


def lampiaoDe(p, x, y, z, s=1.0, cor='HullRed', aceso=True, alca=True):
    with p.frame(x, y, z, 0, 0, 0, s):
        tor(p, [(0.075, 0), (0.082, 0.006), (0.082, 0.04), (0.07, 0.056), (0.04, 0.062), (0.04, 0.078), (0.05, 0.084)], cor, 18)
        tor(p, [(0.036, 0.084), (0.055, 0.12), (0.057, 0.16), (0.042, 0.205), (0.036, 0.218)], 'Glass', 16, em='v')
        tor(p, [(0.008, 0.084), (0.021, 0.115), (0.016, 0.145), (0.002, 0.185)], 'TorchGlow' if aceso else 'CharFur', 10, em='g' if aceso else 'k')
        tor(p, [(0.046, 0.214), (0.052, 0.22), (0.05, 0.236), (0.03, 0.262), (0.03, 0.276), (0.036, 0.282), (0.012, 0.296)], cor, 16)
        for k in range(4):
            a = math.tau * (k + 0.5) / 4
            tubo(p, [(math.cos(a) * 0.05, 0.08, math.sin(a) * 0.05), (math.cos(a) * 0.066, 0.14, math.sin(a) * 0.066), (math.cos(a) * 0.047, 0.222, math.sin(a) * 0.047)], 0.003, 'SteelGrayDark', 5)
        tor(p, [(0.01, 0), (0.012, 0.012), (0.004, 0.02)], 'Brass', 8, (0.08, 0.032, 0), 'x')
        for q in (-1, 1): tubo(p, [(q * 0.062, 0.05, 0), (q * 0.09, 0.09, 0), (q * 0.09, 0.2, 0), (q * 0.05, 0.236, 0)], 0.005, cor, 6, 0.02)
        if alca: tubo(p, suaveFina([(-0.088, 0.19, 0), (-0.088, 0.29, 0), (0, 0.36, 0), (0.088, 0.29, 0), (0.088, 0.19, 0)], 3), 0.0035, 'SteelGrayDark', 5)


@cid('tu_lampiao', 0.22, 0.2, 0.38, 'lampiao de querosene aceso, para mesa, janela ou chao', onde='tampo', luz=(0, 0.14, 0), variantes=2, fundo=True, brilho=('TorchGlow', 7.0, 1.6))
def lampiaoMesa(p, rng, i=0): lampiaoDe(p, 0, 0, 0, 1.0, ('HullRed', 'PineMid')[i])


@cid('tu_trico', 0.56, 0.46, 0.42, 'cesto de trico: novelos, agulhas e um cachecol pela metade', onde='chao', fundo=True)
def tricoCesto(p, rng, i=0):
    for k in range(6):
        r = 0.16 + 0.01 * k
        aro(p, (0, 0.022 + k * 0.034, 0), r, 0.02, ('Rope', 'DuneShadow')[k % 2], 'y', 22, 6)
    tor(p, [(0.16, 0.012), (0.16, 0.03)], 'DuneShadow', 22)
    aro(p, (0, 0.215, 0), 0.216, 0.017, 'LogLight', 'y', 24, 6)
    for x, y, z, r, c in ((-0.09, 0.17, 0.05, 0.095, 'HullRed'), (0.09, 0.17, 0.07, 0.085, 'CharFur'), (0.0, 0.17, -0.1, 0.095, 'PineMid'), (0.02, 0.265, 0.01, 0.075, 'BlossomYellowDark')): novelo(p, x, y, z, r, c, rng)
    for a, b in (((-0.13, 0.4, 0.02), (0.06, 0.22, 0.02)), ((0.17, 0.41, -0.03), (-0.03, 0.22, 0.04))):
        tubo(p, [a, b], [0.0055, 0.0045], 'LogEnd', 6)
        bolha(p, a, 0.013, 'HullRed', 8, 5)
    linhas = []
    for t in range(13):
        q = t / 12
        y = 0.27 - 0.03 * q if q < 0.25 else 0.262 - (q - 0.25) * 0.33
        z = 0.1 + 0.45 * q if q < 0.25 else 0.2125 + 0.03 * math.sin((q - 0.25) * 4)
        linhas.append([(u * 0.13 + 0.09, max(0.012, y) + 0.006 * math.sin(u * 14), min(z + 0.012, 0.235)) for u in (-0.5, -0.25, 0, 0.25, 0.5)])
    pele(p, linhas, lambda a, j: ('HullRed', 'CharFur')[(a // 2) % 2], 0.012)
    tubo(p, suaveFina([(0.03, 0.02, 0.2), (0.12, 0.008, 0.215), (0.2, 0.008, 0.19), (0.25, 0.008, 0.12)], 4), 0.004, 'BlossomYellowDark', 5)
    novelo(p, 0.235, 0.045, 0.05, 0.043, 'BlossomYellowDark', rng)


@cid('tu_esquis_parede', 0.8, 0.3, 2.0, 'par de esquis antigos cruzados com bastoes, no suporte; y=0.5', onde='parede')
def esquisParede(p, rng, i=0):
    for y in (0.55, 1.3): laminaFina(p, [(-0.34, y - 0.04), (0.34, y - 0.04), (0.37, y), (0.34, y + 0.04), (-0.34, y + 0.04), (-0.37, y)], 0.026, 'WoodDark', lambda u, v, t: (u, v, t), 0.007)
    for s, z in ((-1, 0.03), (1, 0.066)):
        with p.frame(0, 0.95, 0, 0, 0, s * 13): esqui(p, 0, -0.93, 0.93, z, 'LogLight', 'HullRed')
    for s, z in ((-1, 0.12), (1, 0.145)): bastao(p, (s * 0.33, 0.28, z), (-s * 0.1, 1.42, z))
    for y in (0.55, 1.3):
        for s in (-1, 1): tubo(p, [(s * (0.12 if y == 0.55 else 0.02), y + 0.0, 0.02), (s * (0.12 if y == 0.55 else 0.02), y - 0.01, 0.15), (s * (0.12 if y == 0.55 else 0.02), y + 0.03, 0.162)], 0.009, 'Brass', 7, 0.02)


@cid('tu_raquetes_parede', 0.52, 0.13, 0.86, 'raquetes de neve de couro trancado cruzadas na parede; y=1.1', onde='parede')
def raquetesParede(p, rng, i=0):
    raquete(p, -0.02, 0.5, 0.0, 1.08, 22)
    raquete(p, 0.02, 0.5, 0.034, 1.08, -22)
    tubo(p, [(0, 0.6, 0), (0, 0.6, 0.072)], 0.009, 'Brass', 7)
    bolha(p, (0, 0.6, 0.074), 0.016, 'Brass', 9, 6)


@fino('tu_treno', 0.72, 1.5, 0.82, 'treno de madeira com patins de ferro, manta e corda', fora=True)
def trenoMadeira(p, rng, i=0):
    for x in (-0.25, 0.25):
        pts = suaveFina([(x, 0.024, -0.66), (x, 0.02, -0.2), (x, 0.02, 0.3), (x, 0.07, 0.56), (x, 0.22, 0.69), (x, 0.37, 0.64), (x, 0.4, 0.53)], 4)
        varreFina(p, [q + Vector((0, 0.016, 0)) for q in pts], 0.034, 0.03, 'WoodDark', (1, 0, 0))
        varreFina(p, pts, 0.022, 0.012, 'SteelGrayDark', (1, 0, 0), r=0.002)
        for z in (-0.48, -0.1, 0.28):
            ripa(p, (x, 0.04, z), (x * 0.9, 0.29, z), 0.03, 0.036, 'WoodDark')
            ripa(p, (x, 0.06, z + 0.02), (x * 0.92, 0.28, z + 0.13), 0.018, 0.02, 'PlankDark', 0.003)
        ripa(p, (x * 0.92, 0.3, -0.62), (x * 0.92, 0.3, 0.52), 0.04, 0.034, 'WoodDark')
    for z in (-0.48, -0.1, 0.28): ripa(p, (-0.27, 0.27, z), (0.27, 0.27, z), 0.034, 0.03, 'PlankDark')
    for k in range(5): ripa(p, (-0.2 + k * 0.1, 0.327, -0.64), (-0.2 + k * 0.1, 0.327, 0.5), 0.086, 0.018, ('PlankLight', 'LogLight')[k % 2], 0.005)
    tubo(p, [(-0.27, 0.4, 0.53), (0.27, 0.4, 0.53)], 0.018, 'WoodDark', 9)
    for x in (-0.25, 0.25): tubo(p, suaveFina([(x * 0.92, 0.3, -0.56), (x, 0.55, -0.62), (x, 0.75, -0.72)], 3), 0.017, 'WoodDark', 8)
    tubo(p, [(-0.27, 0.75, -0.72), (0.27, 0.75, -0.72)], 0.02, 'WoodDark', 9)
    for y, z in ((0.45, -0.605), (0.6, -0.645)): ripa(p, (-0.25, y, z), (0.25, y, z), 0.02, 0.05, 'PlankLight', 0.005)
    linhas = [[(x, 0.345 + 0.012 * math.sin(x * 21 + z * 9) + (0.02 if abs(x) < 0.2 else 0) - (0.1 if abs(x) > 0.3 else 0), z) for z in (-0.5, -0.4, -0.25, -0.1, 0.02, 0.08)] for x in (-0.31, -0.27, -0.2, -0.1, 0, 0.1, 0.2, 0.27, 0.31)]
    pele(p, linhas, lambda a, j: 'CharFur' if j in (1, 3) else 'HullRed', 0.016)
    corda(p, (-0.24, 0.41, 0.54), (0.24, 0.41, 0.54), 0.01, 'Rope', 0.28, 12)


@fino('tu_barril', 0.74, 0.74, 1.12, 'barril de carvalho com tampa de neve', fora=True)
def barrilNeve(p, rng, i=0):
    n, H = 16, 0.95
    raio = lambda t: 0.27 + 0.07 * math.sin(math.pi * t)
    for k in range(n):
        a0, a1 = math.tau * k / n + 0.008, math.tau * (k + 1) / n - 0.008
        linhas = []
        for t in (0, 0.02, 0.25, 0.5, 0.75, 0.98, 1):
            r = raio(t) - (0.008 if t in (0, 1) else 0)
            linhas.append([(math.cos(a) * q, H * t, math.sin(a) * q) for a, q in ((a0, r - 0.035), (a1, r - 0.035), (a1, r), ((a0 + a1) / 2, r + 0.005), (a0, r))])
        p.aneis(linhas, rng.choice(('PlankDark', 'WoodDark', 'PlankDark', 'WoodLight')))
    for t in (0.06, 0.26, 0.74, 0.94):
        r0, r1 = raio(t - 0.025) + 0.004, raio(t + 0.025) + 0.004
        tor(p, [(r0 - 0.01, H * (t - 0.025)), (r0 + 0.007, H * (t - 0.025)), (r1 + 0.007, H * (t + 0.025)), (r1 - 0.01, H * (t + 0.025))], 'MetalDark', 24, tampas=(False, False), liso=False)
        rebite(p, 0, H * t, (r0 + r1) / 2 + 0.006, 'z', 0.011)
    for y in (0.05, H - 0.05): tor(p, [(0.25, y - 0.012), (0.25, y + 0.012)], 'PlankDark', 24)
    bolo_neve(p, 0, H - 0.04, 0, 0.5, 0.5, 0.17, semente=4, redondo=True, n=20, aba=0.02)
