import math, random, bmesh
from mathutils import Vector
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm
from ABISMO_natureza import ruido
from DEADZONE_base import casca_convexa

fundoGelo = ('BossReserved07', 'IceDark', 'Ice', 'GlacierIce')


def poeFace(cam, pts, cor): return (cam.pol if hasattr(cam, 'pol') else cam.face)(pts, cor)


def tomGelo(t, tons=fundoGelo): return tons[0 if t < 0.13 else 1 if t < 0.42 else 2 if t < 0.74 else 3] if len(tons) == 4 else tons[max(0, min(len(tons) - 1, int(t * len(tons))))]


def alisa(cam, faces):
    bm = cam.bm
    n, liso = len(faces), bm.faces.layers.int.get('liso')
    if liso is None: liso, faces = bm.faces.layers.int.new('liso'), None
    faces = faces or list(bm.faces)[-n:]
    for f in faces: f[liso], f.smooth = 1, True
    return faces


def junta_planas(pts):
    vs, faces = casca_convexa([Vector(q) for q in pts])
    bm = bmesh.new()
    novos = [bm.verts.new(v) for v in vs]
    for q in faces: bm.faces.new([novos[i] for i in q])
    bmesh.ops.dissolve_limit(bm, angle_limit=0.05, verts=list(bm.verts), edges=list(bm.edges))
    saida = [[v.co.copy() for v in f.verts] for f in bm.faces]
    bm.free()
    return vs, saida


def bloco_gelo(cam, pts, seed=1, tons=fundoGelo, aro=0.05, quina='LumeWhite', neve=0.72):
    vs, faces = junta_planas(pts)
    c = sum(vs, Vector()) / len(vs)
    lo, hi = min(v.y for v in vs), max(v.y for v in vs)
    rng = random.Random(seed)
    for q in faces:
        g = q
        m = sum(g, Vector()) / len(g)
        n = (g[1] - g[0]).cross(g[2] - g[0])
        if n.length < 1e-7: continue
        n.normalize()
        if n.dot(m - c) < 0: g, n = g[::-1], -n
        if n.y > neve:
            poeFace(cam, g, 'Snow')
            continue
        cor = tomGelo((m.y - lo) / max(0.01, hi - lo) * 0.75 + rng.uniform(-0.05, 0.3), tons)
        if rng.random() < 0.45:
            poeFace(cam, g, cor)
            continue
        d = [v.lerp(m, aro) for v in g]
        for i in range(len(g)):
            j = (i + 1) % len(g)
            poeFace(cam, [g[i], g[j], d[j], d[i]], quina)
        poeFace(cam, d, cor)
    return vs


def pedraGelo(cam, c, r, seed, n=13, **op):
    rng = random.Random(seed)
    pts = []
    for i in range(n):
        y = 1 - 2 * (i + 0.5) / n
        w, a = math.sqrt(1 - y * y), 2.39996 * i + seed
        q = rng.uniform(0.82, 1.08)
        pts.append((c[0] + math.cos(a) * w * r[0] * q, c[1] + y * r[1] * q, c[2] + math.sin(a) * w * r[2] * q))
    return bloco_gelo(cam, pts, seed, **op)


def cristalGelo(cam, a, b, r, seed=1, n=6, tons=fundoGelo, quina='LumeWhite', niveis=((0.0, 0.94), (0.16, 1.0), (0.36, 0.98), (0.58, 0.88), (0.79, 0.64)), aro=0.06):
    a, b, rng = Vector(a), Vector(b), random.Random(seed)
    eixo = b - a
    e = eixo.normalized()
    u = e.cross(Vector((0, 0, 1)) if abs(e.z) < 0.8 else Vector((1, 0, 0))).normalized()
    w = e.cross(u)
    lados = [(math.tau * (i + rng.uniform(-0.16, 0.16)) / n, rng.uniform(0.82, 1.1)) for i in range(n)]
    ponta = b + (u * math.cos(seed) + w * math.sin(seed)) * r * 0.25
    aneis = [[a + eixo * (t + (0.05 * math.sin(g * 1.0 + seed) if t > 0.7 else 0)) + (u * math.cos(g) + w * math.sin(g)) * r * f * k for g, k in lados] for t, f in niveis]
    poeFace(cam, aneis[0][::-1], tons[0])
    salto = [rng.uniform(-0.16, 0.16) for _ in range(n)]
    fios = [[aro * rng.uniform(0.5, 1.0) if rng.random() < 0.5 else 0.0 for _ in range(n)] for _ in range(len(aneis) + 1)]
    for q in range(len(aneis)):
        t = (niveis[q][0] + (niveis[q + 1][0] if q + 1 < len(niveis) else 1.0)) / 2
        for i in range(n):
            j = (i + 1) % n
            p0, p1 = aneis[q][i], aneis[q][j]
            cor = tomGelo(t * 0.95 + salto[i], tons)
            baixo0, baixo1, cima0, cima1 = fios[q][i], fios[q][j], fios[q + 1][i], fios[q + 1][j]
            m0, m1 = p0.lerp(p1, baixo0), p0.lerp(p1, 1 - baixo1)
            if q + 1 < len(aneis):
                s0, s1 = aneis[q + 1][i], aneis[q + 1][j]
                k0, k1 = s0.lerp(s1, cima0), s0.lerp(s1, 1 - cima1)
                for f in ([p0, m0, k0, s0], [m1, p1, s1, k1]):
                    f = [v for c, v in enumerate(f) if (v - f[c - 1]).length > 1e-4]
                    if len(f) > 2: poeFace(cam, f, quina)
                poeFace(cam, [m0, m1, k1, k0], cor)
                if rng.random() < 0.22:
                    x0, x1, x2 = m0.lerp(k0, rng.uniform(0.1, 0.5)).lerp(m1, 0.12), m0.lerp(k1, 0.5), m1.lerp(k1, rng.uniform(0.55, 0.9)).lerp(k0, 0.1)
                    fora = (m1 - m0).cross(k0 - m0).normalized() * 0.006
                    largo = e * r * 0.02
                    for g in ([x0, x1 - largo, x1 + largo], [x1 - largo, x2, x1 + largo]): poeFace(cam, [v + fora for v in g], quina)
            else:
                for f in ([p0, m0, ponta], [m1, p1, ponta]):
                    if (f[0] - f[1]).length > 1e-4: poeFace(cam, f, quina)
                poeFace(cam, [m0, m1, ponta], cor)
    return [p for q in aneis for p in q] + [ponta]


def contornoNeve(w, d, r, n=4):
    r = min(r, w / 2 - 0.001, d / 2 - 0.001)
    return [(sx * (w / 2 - r) + math.cos(math.radians(a0 + 90 * i / n)) * r, sz * (d / 2 - r) + math.sin(math.radians(a0 + 90 * i / n)) * r) for sx, sz, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)) for i in range(n + 1)]


def almofadaNeve(cam, x, y, z, w, d, h, r=0.25, seed=1, base=True):
    linhas = []
    for f, v in ((-0.02, 0.0), (0.05, h * 0.28), (0.03, h * 0.62), (-0.07, h * 0.88), (-0.22, h)):
        linhas.append([(x + u * (1 + 2 * f * min(0.4, h) / w), y + v * (1 + 0.16 * ruido(u * 0.9 + seed, k * 0.9, seed * 1.7)) if v else y, z + k * (1 + 2 * f * min(0.4, h) / d)) for u, k in contornoNeve(w, d, r)])
    f = cam.rings(linhas, lambda i, k: 'SnowShadow' if i == 0 else 'SnowMid' if i == 1 else 'Snow', (base, True), smooth=True)
    return alisa(cam, f)


def pingente(cam, x, y, z, h, r=0.045, seed=1):
    t = 0.05 * math.sin(seed * 2.3)
    cam.rings([[(x + math.cos(math.tau * i / 5 + seed) * r * f + t * k, y - h * k + 0.03 * (k == 0), z + math.sin(math.tau * i / 5 + seed) * r * f) for i in range(5)] for f, k in ((1.0, 0.0), (0.62, 0.38), (0.34, 0.72), (0.03, 1.0))], lambda i, q: ('Ice', 'GlacierIce', 'LumeWhite')[min(2, i)] if q % 2 else ('IceDark', 'Ice', 'GlacierIce')[min(2, i)], (True, True), smooth=False)


def pingentes(cam, a, b, h=0.5, passo=0.2, seed=1, r=0.04):
    a, b, rng = Vector(a), Vector(b), random.Random(seed)
    n = max(2, round((b - a).length / passo))
    for i in range(n):
        if rng.random() < 0.2: continue
        q = a.lerp(b, (i + rng.uniform(0.2, 0.8)) / n)
        g = rng.uniform(0.25, 1.0) ** 1.5
        pingente(cam, q.x, q.y, q.z, h * max(0.2, g), r * (0.6 + 0.6 * g), seed * 7 + i)


def neveNoChao(p, rx, rz, h, seed=1, x=0, z=0, em='k'):
    n = 14
    f = [1 + 0.09 * math.sin(2 * math.tau * i / n + seed) + 0.06 * math.sin(3 * math.tau * i / n + seed * 2.3) for i in range(n)]
    alisa(p.camada(em), p.camada(em).rings([[(x + math.cos(math.tau * i / n) * rx * q * f[i], y * (1 + 0.08 * math.sin(math.tau * i / n * 3 + seed)) if y > 0 else y, z + math.sin(math.tau * i / n) * rz * q * f[i]) for i in range(n)] for q, y in ((1.03, -0.12), (1.0, 0.0), (0.88, h * 0.42), (0.62, h * 0.8), (0.3, h))], lambda i, k: 'SnowShadow' if i < 1 else 'SnowMid' if i == 1 else 'Snow', (True, True), smooth=True))


@fino('erm_boneco_neve', 1.5, 1.0, 1.95, 'boneco de neve de cartola, balde ou gorro', fora=True, variantes=3, solido=[(-0.42, 0, -0.42, 0.42, 1.6, 0.42)], centra='')
def bonecoNeve(p, rng, i):
    cor = ('HullRed', 'BossReserved05', 'JumpOrange')[i]
    neveNoChao(p, 0.62, 0.6, 0.16, i)
    p.torno([(0.3, 0.0), (0.43, 0.14), (0.49, 0.36), (0.45, 0.6), (0.34, 0.74), (0.36, 0.84), (0.355, 1.0), (0.28, 1.16), (0.2, 1.22), (0.235, 1.32), (0.25, 1.44), (0.2, 1.58), (0.08, 1.66)], lambda a, b: 'SnowShadow' if a < 1 or a in (4, 8) else 'Snow', 18)
    p.torno([(0.045, -0.24), (0.045, 0), (0.038, 0.1), (0.022, 0.2), (0.004, 0.27)], lambda a, b: ('AirlinerOrange', 'JumpOrange')[a % 2], 8, (0, 1.43, 0.225), 'z')
    for x in (-0.085, 0.085): p.bola((x, 1.5, 0.218), (0.026, 0.028, 0.02), 'EyeBlack', 1)
    for q in range(5): p.bola((-0.1 + 0.05 * q, 1.345 + 0.012 * abs(q - 2) ** 1.6 * 1.0, 0.232 - 0.005 * abs(q - 2)), 0.014, 'EyeBlack', 0)
    for y, z in ((0.86, 0.357), (0.98, 0.355), (0.62, 0.43)): p.bola((0, y, z), 0.026, 'EyeBlack', 1)
    for s in (-1, 1):
        g = 0.12 + 0.2 * ((i + (s > 0)) % 2)
        p.cano([(s * 0.3, 1.0, 0), (s * 0.5, 1.06 + g * 0.4, 0.03), (s * 0.72, 1.1 + g, 0.06)], [0.024, 0.02, 0.012], 'TreantBark', 7)
        for d in (-0.09, 0.02, 0.11): p.cano([(s * 0.64, 1.09 + g * 0.72, 0.05), (s * 0.76, 1.1 + g + d, 0.07 + d * 0.3)], [0.011, 0.005], 'TreantBark', 5)
    fm.torneado(p, [(0.225, 1.17), (0.262, 1.2), (0.265, 1.25), (0.235, 1.285), (0.2, 1.24)], cor, 18, tampas=(False, False))
    p.folha([[(0.1 + u * 0.12 + 0.02 * v, 1.24 - v * 0.42, 0.262 + 0.11 * math.sin(v * 2.2)) for u in (0, 0.5, 1)] for v in (0, 0.2, 0.4, 0.6, 0.8, 1)], cor, 0.02)
    for v in range(5): p.bloco(0.12 + v * 0.025, 0.76, 0.345, 0.137 + v * 0.025, 0.83, 0.357, 'EyeWhite')
    if i == 0:
        with p.frame(0.02, 1.58, -0.01, 0, -4, -6):
            p.torno([(0.3, 0.0), (0.31, 0.012), (0.3, 0.026), (0.175, 0.03), (0.165, 0.12), (0.172, 0.27), (0.165, 0.29)], lambda a, b: 'HullRed' if a == 3 else 'EyeBlack', 18)
    elif i == 1:
        with p.frame(0, 1.545, 0, 20, 5, 7): p.torno([(0.235, 0.0), (0.245, 0.012), (0.235, 0.03), (0.165, 0.27), (0.155, 0.285)], lambda a, b: 'BossReserved01', 16)
        p.cano([(-0.2, 1.62, 0.1), (-0.12, 1.8, 0.24), (0.12, 1.8, 0.24), (0.2, 1.62, 0.1)], 0.009, 'EyeBlack', 6, 0.06)
    else:
        p.torno([(0.235, 1.53), (0.26, 1.55), (0.255, 1.62), (0.225, 1.64), (0.18, 1.75), (0.08, 1.83)], lambda a, b: 'EyeWhite' if a < 3 else ('JumpOrange' if b % 4 < 2 else 'HullRed'), 16)
        p.bola((0, 1.87, 0), 0.07, 'EyeWhite', 1, treme=0.08)


def esqui(p, x, z, giro, tomba, cor, cor2, comp=1.75):
    with p.frame(x, -0.18, z, giro, tomba, 0):
        pts = [(0, 0.0, 0.02), (0, 0.4, 0.0), (0, 0.85, 0.018), (0, comp - 0.3, 0), (0, comp - 0.12, 0.03), (0, comp, 0.12)]
        varreFina(p, suaveFina(pts, 2), 0.085, 0.02, cor, escala=lambda t: (1.0 if t < 0.9 else 1.0 - (t - 0.9) * 6, 1))
        p.bloco(-0.035, 0.72, 0.022, 0.035, 0.98, 0.055, 'EyeBlack', 0.008)
        p.bloco(-0.044, 0.9, 0.03, 0.044, 0.95, 0.085, 'SteelGrayLight', 0.008)
        p.bloco(-0.043, 1.15, 0.008, 0.043, 1.3, 0.021, cor2)


@fino('erm_esqui_solto', 0.5, 2.0, 0.2, 'esqui largado na neve com o bastão ao lado', fora=True, variantes=2, solido=None)
def esquiSolto(p, rng, i):
    c = (('HullRed', 'EyeWhite'), ('AirlinerTeal', 'AirlinerOrange'))[i]
    with p.frame(0, 0.035, -0.9, 0, 88): esqui(p, 0, 0, 0, 0, *c)
    with p.frame(0.24, 0.03, -0.6, 14, 89): bastao(p, 0, 0, 0, 0)


def bastao(p, x, z, giro, tomba, comp=1.3):
    with p.frame(x, -0.1, z, giro, tomba, 0):
        p.cano([(0, 0, 0), (0, comp, 0)], 0.011, 'SteelGrayLight', 7)
        p.cano([(0, comp - 0.14, 0), (0, comp + 0.01, 0)], 0.018, 'EyeBlack', 8)
        p.torno([(0.055, 0.2), (0.06, 0.206), (0.055, 0.212)], 'HullRed', 10)


@fino('erm_esquis', 1.5, 0.75, 1.75, 'esquis e bastões fincados num monte de neve', fora=True, variantes=2, solido=[(-0.6, 0, -0.22, 0.6, 1.5, 0.22)])
def esquisNeve(p, rng, i):
    neveNoChao(p, 0.72, 0.36, 0.24, i + 3)
    cores = (('HullRed', 'EyeWhite'), ('BossReserved05', 'AirlinerOrange'), ('JumpOrange', 'EyeBlack'), ('AirlinerTeal', 'EyeWhite'), ('Gold', 'HullRed'))
    for q in range(4):
        c = cores[(q + i * 2) % 5]
        x, t = -0.48 + 0.32 * q, (-6, 5, -4, 7)[(q + i) % 4]
        for s in (-1, 1): esqui(p, x + s * 0.052, 0.03 * (q % 2), rng.uniform(-6, 6), t + s * 1.5, *c, 1.62 + 0.09 * ((q * 2 + i) % 3))
        if q % 2: bastao(p, x + 0.16, 0.1, 10, -7), bastao(p, x + 0.2, -0.1, 0, 6)


@fino('erm_placa', 1.0, 0.7, 2.5, 'placa de trânsito arrancada com o pé de concreto', fora=True, variantes=4, centra='', solido=[(-0.3, 0, -0.3, 0.3, 1.8, 0.3)])
def placaRoubada(p, rng, i):
    torto = (0.1, -0.16, 0.2, -0.08)[i]
    p.torno([(0.31, -0.1), (0.3, 0.12), (0.22, 0.27), (0.05, 0.3)], lambda a, b: ('Concrete', 'ConcreteDark')[(a + b) % 3 == 0], 7, liso=False)
    pts = [(0, 0.1, 0), (0, 1.0, 0), (torto * 0.3, 1.45, 0.02), (torto, 2.3, 0.05)]
    p.cano(pts, 0.032, 'SteelGrayLight', 9, 0.3)
    with p.frame(torto * 0.82, 2.05, 0.09, 0, 2, -torto * 42):
        if i == 0:
            oct_ = [(math.cos(math.radians(22.5 + 45 * k)) * 0.4, math.sin(math.radians(22.5 + 45 * k)) * 0.4) for k in range(8)]
            p.prisma(oct_, 'z', -0.012, 0.0, 'SteelGrayLight')
            t = Pintura(p, -0.4, -0.4, 0.4, 0.4, 0.004)
            t.pol([(0.5 + x * 1.25, 0.5 + y * 1.25) for x, y in oct_], 'EyeWhite'), t.pol([(0.5 + x * 1.12, 0.5 + y * 1.12) for x, y in oct_], 'HullRed')
            p.texto('PARE', (0, 0, 0.012), 0.2, 'EyeWhite', largura=0.58)
        elif i == 2:
            r = [(math.cos(math.tau * k / 20) * 0.38, math.sin(math.tau * k / 20) * 0.38) for k in range(20)]
            p.prisma(r, 'z', -0.012, 0.0, 'SteelGrayLight')
            t = Pintura(p, -0.4, -0.4, 0.4, 0.4, 0.004)
            for f, c in ((1.25, 'HullRed'), (0.95, 'EyeWhite')): t.pol([(0.5 + x * f, 0.5 + y * f) for x, y in r], c)
            p.texto('80', (0, 0, 0.012), 0.26, 'EyeBlack', largura=0.46)
        elif i == 1:
            with p.frame(0, 0, 0, 0, 0, 45):
                for meia, fundo, frente, cor in ((0.31, -0.014, 0.0, 'SteelGrayLight'), (0.305, 0.0, 0.006, 'EyeBlack'), (0.275, 0.006, 0.012, 'Gold')): p.bloco(-meia, -meia, fundo, meia, meia, frente, cor)
            for x0, y0, x1, y1 in ((-0.12, -0.04, 0.12, 0.09), (-0.12, -0.19, -0.08, -0.04), (0.06, -0.19, 0.1, -0.04), (0.1, 0.04, 0.15, 0.17), (0.11, 0.14, 0.23, 0.2), (0.07, 0.2, 0.09, 0.28), (0.15, 0.2, 0.17, 0.29), (0.03, 0.25, 0.09, 0.275), (0.15, 0.25, 0.22, 0.275)): p.bloco(x0, y0, 0.012, x1, y1, 0.018, 'EyeBlack')
        else:
            p.bloco(-0.48, -0.26, -0.012, 0.48, 0.26, 0.0, 'BossReserved05')
            p.texto('VALE BRANCO', (0, 0.1, 0.008), 0.15, 'EyeWhite', largura=0.82)
            p.texto('6 KM', (0, -0.11, 0.008), 0.15, 'EyeWhite', largura=0.5)
        for y in (-0.12, 0.12): p.bloco(-0.05, y - 0.02, -0.035, 0.05, y + 0.02, -0.012, 'SteelGrayDark')


@fino('erm_treno', 0.9, 2.7, 1.15, 'trenó de cachorros com carga amarrada; anda para +z', fora=True, solido=[(-0.35, 0, -1.0, 0.35, 0.7, 0.9)], variantes=2)
def trenoNeve(p, rng, i):
    pano = ('HullRed', 'BossReserved05')[i]
    for s in (-1, 1):
        x = s * 0.31
        varreFina(p, suaveFina([(x, 0.02, -1.35), (x, 0.02, 0.7), (x, 0.09, 0.98), (x, 0.3, 1.2), (x * 0.9, 0.5, 1.15)], 4), 0.05, 0.035, 'BarkLight')
        for z in (-0.75, -0.2, 0.35, 0.8): p.cano([(x, 0.03, z), (x * 0.94, 0.27, z)], 0.02, 'TreantBark', 7)
        p.cano([(x * 0.94, 0.27, 0.95), (x * 0.94, 0.27, -0.95)], 0.024, 'BarkLight', 8)
        p.cano([(x, 0.03, -0.8), (x * 0.95, 0.6, -0.86), (x * 0.9, 1.0, -1.02)], 0.022, 'BarkLight', 8, 0.1)
        p.cano([(x * 0.93, 0.5, -0.84), (x * 0.95, 0.44, 0.2), (x * 0.94, 0.28, 0.92)], 0.017, 'TreantBark', 7, 0.1)
    p.cano([(-0.28, 1.0, -1.02), (-0.2, 1.1, -1.06), (0.2, 1.1, -1.06), (0.28, 1.0, -1.02)], 0.022, 'BarkLight', 8, 0.08)
    p.cano([(-0.28, 0.5, 1.15), (0.28, 0.5, 1.15)], 0.022, 'BarkLight', 8)
    for x in (-0.22, -0.11, 0, 0.11, 0.22): p.barra((x, 0.29, -0.95), (x, 0.29, 0.92), 0.075, 0.018, 'PlankLight', 0.0)
    fm.pele(p, [((0, 0.42, -0.72), 0.2, 0.1, 0.1), ((0, 0.46, -0.55), 0.27, 0.2, 0.16), ((0, 0.47, 0.0), 0.28, 0.24, 0.17), ((0, 0.44, 0.45), 0.26, 0.17, 0.14), ((0, 0.4, 0.66), 0.16, 0.07, 0.08)], pano, 16)
    for z, h in ((-0.4, 0.68), (0.0, 0.715), (0.35, 0.65)): p.cano([(-0.3, 0.28, z), (-0.285, 0.47, z), (-0.14, h - 0.02, z), (0.14, h - 0.02, z), (0.285, 0.47, z), (0.3, 0.28, z)], 0.013, 'Bone', 6, 0.08)
    p.torno([(0.095, -0.24), (0.115, -0.2), (0.115, 0.2), (0.095, 0.24)], 'OldBone', 12, (0, 0.755, -0.32), 'x')


@fino('erm_barraca', 2.6, 2.6, 1.72, 'barraca de expedição com neve no teto; porta em +z', fora=True, variantes=3, solido=[(-1.1, 0, -1.1, 1.1, 1.3, 1.1)])
def barracaNeve(p, rng, i):
    cor, cor2 = (('JumpOrange', 'EyeBlack'), ('HullRed', 'Bone'), ('AirlinerTeal', 'AirlinerOrange'))[i]
    n = 24

    def ponto(a, t):
        r = 1.2 * (1 - 0.05 * math.cos(6 * a))
        k = math.cos(t * math.pi / 2) ** 0.72
        return (math.sin(a) * r * k, 1.55 * math.sin(t * math.pi / 2) ** 0.92, math.cos(a) * r * k)
    linhas = [[ponto(math.tau * (q + 0.5) / n, t) for q in range(n)] for t in (0, 0.14, 0.3, 0.46, 0.62, 0.78, 0.92, 0.985)]

    def pinta(a, b):
        if a >= 5: return 'Snow'
        if b in (22, 23, 0) and a < 4: return cor2
        return 'EyeWhite' if a == 0 else cor
    p.aneis(linhas, pinta, (True, True), True)
    for q in range(6):
        a = math.tau * (q + 0.5) / 6
        p.cano([Vector(ponto(a, t)) * 1.012 for t in (0, 0.12, 0.26, 0.42, 0.58, 0.72)], 0.014, 'EyeBlack', 6)
        x, _, z = ponto(a, 0)
        p.cano([(x, 0.3, z), (x * 1.13, -0.04, z * 1.13)], 0.007, 'Bone', 5)
    neveNoChao(p, 0.6, 0.42, 0.34, i, -0.95, -0.85)
    neveNoChao(p, 0.42, 0.55, 0.26, i + 5, 1.05, 0.1)
    p.cano([(-0.02, 0.1, 1.236), (-0.02, 0.62, 1.12), (0, 0.95, 0.93)], 0.012, 'Gold', 5)


@fino('erm_truque', 2.3, 2.5, 1.0, 'truque de vagão: dois eixos, rodas de ferro e molas', fora=True)
def truqueTrem(p, rng, i):
    for z in (-0.75, 0.75):
        p.cano([(-0.95, 0.46, z), (0.95, 0.46, z)], 0.07, 'SteelGrayDark', 10)
        for s in (-1, 1):
            p.torno([(0.09, 0.0), (0.12, 0.13), (0.3, 0.05), (0.38, 0.04), (0.38, 0.0), (0.46, 0.0), (0.49, -0.035), (0.49, -0.06), (0.38, -0.07), (0.3, -0.03), (0.1, -0.05)][::-1] if s < 0 else [(0.09, 0.13), (0.3, 0.05), (0.38, 0.06), (0.44, 0.06), (0.445, 0.0), (0.49, -0.02), (0.49, -0.055), (0.1, -0.06)], lambda a, b: 'Rust' if a in (0, 1) else 'SteelGrayDark', 20, (s * 0.72, 0.46, z), 'x') if s > 0 else p.torno([(0.09, -0.13), (0.3, -0.05), (0.38, -0.06), (0.44, -0.06), (0.445, 0.0), (0.49, 0.02), (0.49, 0.055), (0.1, 0.06)], lambda a, b: 'Rust' if a in (0, 1) else 'SteelGrayDark', 20, (s * 0.72, 0.46, z), 'x')
            p.bloco(s * 0.98 - 0.1, 0.33, z - 0.15, s * 0.98 + 0.1, 0.62, z + 0.15, 'Rust', 0.03)
    for s in (-1, 1):
        p.prisma([(-1.15, 0.62), (-0.55, 0.62), (-0.35, 0.45), (0.35, 0.45), (0.55, 0.62), (1.15, 0.62), (1.15, 0.76), (-1.15, 0.76)], 'x', s * 0.93, s * 1.03, 'SteelGrayDark')
        for z in (-0.18, 0.18): p.cano([(s * 0.98, 0.45 + 0.42 * k / 24, z) for k in (0, 24)], 0.05, 'SteelGrayLight', 8)
        for z in (-0.18, 0.18):
            for k in range(4): p.torno([(0.085, 0.49 + k * 0.085), (0.095, 0.51 + k * 0.085), (0.085, 0.53 + k * 0.085)], 'JumpOrange', 10, (s * 0.98, 0, z))
    p.bloco(-1.05, 0.84, -0.32, 1.05, 0.98, 0.32, 'SteelGrayDark', 0.03)
    p.torno([(0.24, 0.98), (0.22, 1.03)], 'Rust', 14)


@fino('erm_gondola', 2.1, 2.5, 3.5, 'cabine de teleférico; porta aberta em +x', fora=True, centra='', solido=[(-0.95, 0, -1.15, -0.85, 2.2, 1.15), (-0.95, 0, -1.15, 0.95, 2.2, -1.05), (-0.95, 0, 1.05, 0.95, 2.2, 1.15), (-0.95, 2.1, -1.15, 0.95, 2.3, 1.15)])
def gondolaNeve(p, rng, i):
    cor = 'HullRed'
    for y0, y1, c in ((0.0, 0.16, 'SteelGrayDark'), (2.1, 2.3, 'EyeWhite')): fm.chanfrado(p, -0.98, y0, -1.18, 0.98, y1, 1.18, c, 0.09)
    for x0, z0, x1, z1 in ((-0.95, -1.15, -0.87, 1.15), (-0.95, 1.07, 0.95, 1.15), (-0.95, -1.15, 0.95, -1.07)):
        p.bloco(x0, 0.14, z0, x1, 0.95, z1, cor, 0.02), p.bloco(x0, 1.82, z0, x1, 2.13, z1, cor, 0.02)
    for x, z in ((-0.91, -1.11), (-0.91, 1.11), (0.91, -1.11), (0.91, 1.11), (0.91, -0.45), (0.91, 0.45), (-0.91, 0), (0, 1.11), (0, -1.11)): p.bloco(x - 0.045, 0.14, z - 0.045, x + 0.045, 2.13, z + 0.045, 'EyeWhite', 0.012)
    for z0, z1 in ((-1.1, -0.45), (0.45, 1.1)): p.bloco(0.87, 0.14, z0, 0.95, 0.95, z1, cor, 0.02), p.bloco(0.87, 1.82, z0, 0.95, 2.13, z1, cor, 0.02)
    for q in ((-0.915, 0.95, -1.08, -0.9, 1.82, -0.05), (-0.915, 0.95, 0.05, -0.9, 1.82, 1.08), (-0.88, 0.95, 1.1, -0.05, 1.82, 1.115), (0.05, 0.95, 1.1, 0.88, 1.82, 1.115), (-0.88, 0.95, -1.115, -0.05, 1.82, -1.1), (0.05, 0.95, -1.115, 0.88, 1.82, -1.1)): p.bloco(*q, 'BossReserved01')
    for z in (-0.78, 0.78): p.bloco(-0.85, 0.42, z - 0.24, 0.6, 0.52, z + 0.24, 'PlankLight', 0.02), p.bloco(-0.8, 0.14, z - 0.05, 0.5, 0.42, z + 0.05, 'SteelGrayDark')
    for x, t in ((0.48, 'VALE'), (-0.48, 'BRANCO')): p.texto(t, (x, 0.6, 1.158), 0.2, 'EyeWhite', largura=0.72)
    almofadaNeve(p.k, 0, 2.28, 0, 1.85, 2.25, 0.3, 0.3, 3)
    p.cano([(0, 2.25, 0), (0, 2.9, 0), (0.12, 3.25, 0), (0.0, 3.42, 0)], 0.055, 'SteelGrayDark', 10, 0.12)
    for z in (-0.28, 0.28): p.torno([(0.17, -0.05), (0.13, -0.02), (0.13, 0.02), (0.17, 0.05)], 'SteelGrayLight', 16, (0, 3.42, z), 'x')
    p.bloco(-0.05, 3.36, -0.4, 0.05, 3.48, 0.4, 'SteelGrayDark', 0.02)


def silhueta(p, h, cor='BossReserved05', escuro='DeepBlack'):
    fm.pele(p, [((0, h * 0.12, 0), 0.1, 0.1, 0.08), ((0, h * 0.3, 0), 0.16, 0.12, 0.1), ((0, h * 0.55, 0), 0.2, 0.13, 0.12), ((0, h * 0.72, 0), 0.22, 0.12, 0.12), ((0, h * 0.78, 0), 0.07, 0.07, 0.07), ((0, h * 0.86, 0.01), 0.11, 0.12, 0.12), ((0, h * 0.94, 0.01), 0.05, 0.06, 0.06)], cor, 12)


def coroaDeGelo(p, r, h, n, seed, abre=0.5, y=0.0, em='k'):
    rng = random.Random(seed)
    for i in range(n):
        a = math.tau * (i + rng.uniform(-0.2, 0.2)) / n
        k = h * rng.uniform(0.6, 1.15)
        cristalGelo(p.camada(em), (math.cos(a) * r, y - 0.12, math.sin(a) * r), (math.cos(a) * (r + k * abre), y + k, math.sin(a) * (r + k * abre)), 0.1 + 0.07 * k, seed * 13 + i, 5)


@fino('erm_casulo', 1.7, 1.7, 2.5, 'casulo de gelo com alguém dentro; na variante 2 está aberto e vazio', fora=True, variantes=3, centra='', solido=[(-0.5, 0, -0.5, 0.5, 2.1, 0.5)])
def casuloGelo(p, rng, i):
    n, perfil = 10, ((0.0, 0.34), (0.14, 0.56), (0.42, 0.66), (0.68, 0.56), (0.88, 0.34), (1.0, 0.08))
    H = (2.3, 2.05, 2.2)[i]
    g = [[Vector((math.sin(math.tau * (k + 0.5 * (a % 2)) / n) * r * (1 + 0.08 * math.sin(k * 2.7 + a + i)), H * t, math.cos(math.tau * (k + 0.5 * (a % 2)) / n) * r * 0.86)) for k in range(n)] for a, (t, r) in enumerate(perfil)]
    aberto = i == 2

    def vulto(m):
        t = m.y / H
        w = 0.1 + 0.16 * (0.18 < t < 0.68) + 0.04 * (0.7 < t < 0.88)
        return m.z > 0.12 and abs(m.x) < w and 0.1 < t < 0.88
    for a in range(len(g) - 1):
        for k in range(n):
            j = (k + 1) % n
            tris = ((g[a][k], g[a][j], g[a + 1][k]), (g[a][j], g[a + 1][j], g[a + 1][k])) if a % 2 == 0 else ((g[a][k], g[a][j], g[a + 1][j]), (g[a][k], g[a + 1][j], g[a + 1][k]))
            for q in tris:
                m = sum(q, Vector()) / 3
                if aberto and m.z > 0.1 and abs(m.x) < 0.42 and 0.12 < m.y / H < 0.86: continue
                if (q[1] - q[0]).cross(q[2] - q[0]).dot(Vector((m.x, 0, m.z))) < 0: q = q[::-1]
                d = [v.lerp(m, 0.07) for v in q]
                cor = 'BossReserved05' if vulto(m) and not aberto else tomGelo(m.y / H * 0.7 + 0.12 + rng.uniform(-0.12, 0.2))
                for u in range(3): p.face([q[u], q[(u + 1) % 3], d[(u + 1) % 3], d[u]], 'IceDark' if cor == 'BossReserved05' else 'LumeWhite' if (a + k) % 3 else 'GlacierIce')
                p.face(d, cor)
                if aberto:
                    e = [v * 0.8 + Vector((0, 0.1 * H, 0)) for v in q]
                    p.face(e[::-1], ('BossReserved07', 'BossReserved05')[k % 2])
    p.face([g[0][k] for k in range(n)], 'BossReserved07')
    p.face([g[-1][k] for k in range(n)][::-1], 'LumeWhite')
    if aberto:
        borda = {}
        for a in range(len(g) - 1):
            for k in range(n):
                j = (k + 1) % n
                tris = ((g[a][k], g[a][j], g[a + 1][k]), (g[a][j], g[a + 1][j], g[a + 1][k])) if a % 2 == 0 else ((g[a][k], g[a][j], g[a + 1][j]), (g[a][k], g[a + 1][j], g[a + 1][k]))
                for q in tris:
                    m = sum(q, Vector()) / 3
                    if not (m.z > 0.1 and abs(m.x) < 0.42 and 0.12 < m.y / H < 0.86): continue
                    for u in range(3):
                        c = tuple(sorted((tuple(round(v, 4) for v in q[u]), tuple(round(v, 4) for v in q[(u + 1) % 3]))))
                        borda[c] = borda.get(c, 0) + 1
        for (u, v), vezes in borda.items():
            if vezes != 1: continue
            u, v = Vector(u), Vector(v)
            iu, iv = u * 0.8 + Vector((0, 0.1 * H, 0)), v * 0.8 + Vector((0, 0.1 * H, 0))
            for f in ([u, v, iv, iu], [u, iu, iv, v]): p.face(f, 'GlacierIce')
        for k, (x, z, s) in enumerate(((0.35, 0.85, 0.16), (-0.3, 0.95, 0.2), (0.05, 1.1, 0.13), (0.55, 0.65, 0.12))): pedraGelo(p.k, (x, s * 0.4, z), (s, s * 0.6, s * 1.2), 40 + k, 9)
    coroaDeGelo(p, 0.42, 0.62, 7, i + 5, 0.55)


@fino('erm_oferenda', 1.7, 1.25, 0.95, 'pedra chata com tigelas, velas, moedas e fitas', fora=True, variantes=2, luz=(0, 0.75, 0), brilho=('TorchGlow', 4.5, 1.1))
def oferendaNeve(p, rng, i):
    pts = [(math.cos(math.tau * k / 9) * 0.8 * rng.uniform(0.86, 1.05), math.sin(math.tau * k / 9) * 0.56 * rng.uniform(0.86, 1.05)) for k in range(9)]
    p.aneis([[(x * f, y, z * f) for x, z in pts] for f, y in ((0.92, 0.0), (1.0, 0.1), (0.98, 0.36), (0.9, 0.44))], lambda a, k: ('SlateDark', 'TundraRock', 'TundraRock')[min(2, a)] if (a + k) % 4 else 'RockDark')
    for x, z, r, c, c2 in ((-0.45, 0.1, 0.15, 'Clay', 'HullRed'), (0.02, 0.24, 0.12, 'Brass', 'Gold'), (0.46, 0.06, 0.14, 'BossReserved05', 'Bone')):
        p.torno([(r * 0.5, 0.44), (r * 0.62, 0.46), (r * 0.98, 0.54), (r, 0.58), (r * 0.9, 0.575), (r * 0.7, 0.53)], c, 14, (x, 0, z))
        for k in range(7): p.bola((x + math.cos(k * 1.05) * r * 0.5 * (k > 0), 0.565 + 0.02 * (k == 0), z + math.sin(k * 1.05) * r * 0.5 * (k > 0)), r * 0.27, c2, 1)
    for x, z, h in ((-0.18, -0.2, 0.2), (0.0, -0.26, 0.28), (0.17, -0.19, 0.16), (0.32, -0.24, 0.23)):
        p.torno([(0.045, 0.43), (0.038, 0.45), (0.034, 0.44 + h), (0.012, 0.445 + h)], 'Bone', 10, (x, 0, z))
        p.torno([(0.004, 0.44 + h), (0.013, 0.465 + h), (0.002, 0.51 + h)], 'TorchGlow', 7, (x, 0, z), em='g')
    for k in range(7): p.torno([(0.032, 0.44), (0.032, 0.447)], 'Gold', 10, (-0.12 + 0.05 * k * (-1) ** k, 0.0065 * (k % 2), 0.36 - 0.02 * k))
    if i: p.torno([(0.12, 0.44), (0.2, 0.55), (0.17, 0.72), (0.08, 0.84), (0.09, 0.9)], lambda a, b: 'HullRed' if a == 1 else 'OldBone', 14, (-0.42, 0, -0.18))


@fino('erm_orgao', 3.6, 1.7, 3.6, 'órgão de tubos de gelo; organista em +z', luz=(0, 1.6, 0.6), brilho=('LumeBlue', 7.0, 1.6), solido=[(-1.7, 0, -0.75, 1.7, 2.6, 0.25)])
def orgaoGelo(p, rng, i):
    for k in range(13):
        u = k - 6
        h = 3.5 - 0.27 * abs(u) + 0.28 * (abs(u) % 2)
        cristalGelo(p.k, (u * 0.245, 0.55, -0.45 + 0.02 * abs(u)), (u * 0.245, h, -0.45 + 0.02 * abs(u)), 0.135, k + 3, 8, niveis=((0.0, 0.92), (0.1, 1.0), (0.45, 1.0), (0.88, 0.96)), aro=0.16)
        p.torno([(0.142, 0.9), (0.15, 0.93), (0.142, 0.96)], 'Brass', 10, (u * 0.245, 0, -0.45 + 0.02 * abs(u)))
    pts = [(x, y, z) for x in (-1.72, 1.72) for y, z in ((0.0, -0.78), (0.0, 0.1), (0.62, -0.78), (0.7, 0.02), (0.75, -0.7))]
    bloco_gelo(p.k, pts, 5, neve=2)
    bloco_gelo(p.k, [(x, y, z) for x in (-0.75, 0.75) for y, z in ((0.0, 0.0), (0.0, 0.32), (0.86, 0.0), (0.86, 0.5), (0.72, 0.52))], 8, neve=2)
    for k in range(22): p.bloco(-0.66 + k * 0.06, 0.865, 0.26, -0.605 + k * 0.06, 0.885, 0.48, 'Bone')
    for k in range(21):
        if k % 7 not in (2, 6): p.bloco(-0.617 + k * 0.06, 0.885, 0.26, -0.585 + k * 0.06, 0.902, 0.39, 'EyeBlack')
    p.bloco(-0.3, 1.0, 0.1, 0.3, 1.28, 0.12, 'Bone')
    p.bloco(-0.32, 0.86, 0.08, 0.32, 1.0, 0.13, 'BarkLight')
    for y in (1.06, 1.12, 1.18, 1.24): p.bloco(-0.26, y, 0.12, 0.26, y + 0.006, 0.122, 'EyeBlack', em='d')
    bloco_gelo(p.k, [(x, y, z) for x in (-0.55, 0.55) for y, z in ((0.0, 0.68), (0.0, 0.88), (0.46, 0.64), (0.46, 0.92))], 9, neve=2)
    p.almofada((0, 0.48, 0.78), 0.95, 0.12, 0.3, 'HullRed')


@fino('erm_dolmen_osso', 1.5, 0.8, 2.7, 'poste de ossos com fitas e sinos de vento', fora=True, variantes=2, centra='', solido=[(-0.12, 0, -0.12, 0.12, 2.2, 0.12)])
def posteOssos(p, rng, i):
    p.cano([(0, -0.2, 0), (0.03, 1.2, 0.02), (-0.02, 2.45, 0)], [0.08, 0.065, 0.05], 'TreantBark', 9)
    p.cano([(-0.7, 2.22, 0), (0, 2.12, 0.03), (0.7, 2.25, 0)], [0.035, 0.05, 0.035], 'TreantBark', 8, 0.3)
    fm.pele(p, [((0, 2.36, -0.16), 0.08, 0.07, 0.07), ((0, 2.42, -0.05), 0.14, 0.12, 0.09), ((0, 2.38, 0.1), 0.1, 0.09, 0.08), ((0, 2.31, 0.28), 0.06, 0.06, 0.05), ((0, 2.28, 0.4), 0.045, 0.03, 0.03)], 'Bone', 14)
    for s in (-1, 1):
        p.bola((s * 0.09, 2.42, 0.09), (0.035, 0.038, 0.03), 'EyeBlack', 1)
        p.cano([(s * 0.1, 2.5, -0.06), (s * 0.3, 2.62, -0.1), (s * 0.42, 2.86, 0.02)], [0.035, 0.026, 0.006], 'OldBone', 8, 0.12)
        p.cano([(s * 0.3, 2.62, -0.1), (s * 0.46, 2.6, 0.06)], [0.02, 0.005], 'OldBone', 7)
    for k, x in enumerate((-0.6, -0.42, -0.24, 0.26, 0.44, 0.62)):
        L, y0 = 0.34 + 0.12 * (k % 3), 2.18 + 0.05 * abs(x)
        if k % 2: p.cano([(x, y0, 0), (x, y0 - 0.16, 0)], 0.007, 'Bone', 5), p.torno([(0.02, y0 - 0.16), (0.03, y0 - 0.2), (0.022, y0 - 0.3), (0.034, y0 - 0.16 - L * 0.7)], 'OldBone', 8, (x, 0, 0))
        else: p.folha([[(x + 0.05 * (u - 0.5) + 0.02 * math.sin(v * 5), y0 - v * 0.62, 0.05 + 0.12 * v * math.sin(v * 3 + k)) for u in (0, 1)] for v in (0, 0.25, 0.5, 0.75, 1)], ('HullRed', 'BossReserved05', 'Gold')[k // 2], 0.008)


def rodaLoco(p, x, z, r, s, raios=8):
    p.torno([(r * 0.82, 0.05), (r * 0.98, 0.05), (r, -0.03), (r * 1.06, -0.05), (r * 1.06, -0.09), (r * 0.82, -0.09), (r * 0.82, 0.05)] if s > 0 else [(r * 0.82, -0.05), (r * 0.98, -0.05), (r, 0.03), (r * 1.06, 0.05), (r * 1.06, 0.09), (r * 0.82, 0.09), (r * 0.82, -0.05)], 'SteelGrayDark', 18, (x, r, z), 'x', (False, False))
    p.torno([(0.13, -0.08), (0.13, 0.08)], 'HullRed', 12, (x, r, z), 'x')
    for k in range(raios):
        a = math.tau * k / raios
        p.barra((x, r + math.sin(a) * 0.1, z + math.cos(a) * 0.1), (x, r + math.sin(a) * r * 0.85, z + math.cos(a) * r * 0.85), 0.06, 0.05, 'HullRed')


@fino('erm_locomotiva', 3.2, 9.6, 4.4, 'locomotiva a vapor com limpa-neve em +z; cabine em -z', fora=True, centra='', solido=[(-1.1, 0, -4.2, 1.1, 3.0, 3.4), (-1.45, 0, -4.4, 1.45, 3.9, -2.0), (-1.4, 0, 3.4, 1.4, 1.9, 5.0)])
def locomotivaNeve(p, rng, i):
    p.torno([(0.86, -2.2), (0.92, -2.15), (0.92, 3.05), (0.97, 3.08), (0.97, 3.5), (0.9, 3.56), (0.3, 3.62), (0.05, 3.66)], lambda a, b: 'EyeBlack' if a > 1 else 'BossReserved05' if a == 1 else 'SteelGrayDark', 28, (0, 2.1, 0), 'z')
    for z in (-1.2, 0.2, 1.6, 2.7): p.torno([(0.925, z - 0.04), (0.945, z - 0.03), (0.945, z + 0.03), (0.925, z + 0.04)], 'Brass', 28, (0, 2.1, 0), 'z', (False, False))
    p.torno([(0.26, 2.95), (0.24, 3.05), (0.22, 3.5), (0.3, 3.85), (0.42, 4.1), (0.43, 4.2), (0.34, 4.22), (0.28, 4.0)], lambda a, b: 'Brass' if a in (4, 5) else 'EyeBlack', 20, (0, 0, 2.7), tampas=(True, True))
    for z, r, h, c in ((1.1, 0.36, 3.5, 'Brass'), (-0.5, 0.3, 3.4, 'BossReserved05')): p.torno([(r * 1.2, 2.9), (r, 3.06), (r, h - 0.2), (r * 0.8, h - 0.04), (r * 0.3, h + 0.03)], c, 18, (0, 0, z))
    with p.frame(0, 3.06, 3.42):
        p.bloco(-0.16, -0.12, -0.2, 0.16, 0.02, 0.14, 'EyeBlack', 0.02)
        p.torno([(0.2, -0.16), (0.24, -0.1), (0.24, 0.16), (0.21, 0.18)], 'Brass', 18, (0, 0.24, 0), 'z')
        p.torno([(0.19, 0.181), (0.1, 0.21)], 'TorchGlow', 16, (0, 0.24, 0), 'z', em='g')
    p.torno([(0.5, 3.6), (0.5, 3.66), (0.44, 3.69)], 'SteelGrayLight', 22, (0, 2.1, 0), 'z')
    p.texto('407', (0, 2.1, 3.7), 0.34, 'Gold', largura=0.7)
    p.bloco(-1.05, 1.0, -4.3, 1.05, 1.22, 3.5, 'SteelGrayDark', 0.03)
    for s in (-1, 1):
        p.bloco(min(s * 0.58, s * 1.45), 1.4, -2.0, max(s * 0.58, s * 1.45), 1.48, 3.3, 'HullRed', 0.0)
        p.cano([(s * 1.0, 2.62, -2.14), (s * 1.04, 2.62, 3.1)], 0.03, 'Brass', 8)
        for z in (-1.4, 0.0, 1.4, 2.8): p.cano([(s * 0.72, 2.44, z), (s * 1.02, 2.62, z)], 0.02, 'Brass', 6)
        for z in (-1.5, 0.05, 1.6): rodaLoco(p, s * 0.86, z, 0.72, s)
        rodaLoco(p, s * 0.86, -3.4, 0.45, s, 6), rodaLoco(p, s * 0.86, 2.85, 0.42, s, 6)
        p.barra((s * 1.02, 0.52, -1.5), (s * 1.02, 0.52, 1.6), 0.06, 0.13, 'SteelGrayLight', 0.0)
        p.barra((s * 1.1, 0.52, 0.05), (s * 1.1, 0.8, 2.6), 0.05, 0.1, 'SteelGrayLight', 0.0)
        p.torno([(0.28, 2.35), (0.33, 2.4), (0.33, 3.1), (0.28, 3.15)], 'EyeBlack', 18, (s * 1.12, 0.86, 0), 'z')
        for z in (-1.5, 0.05, 1.6): p.torno([(0.07, 0), (0.07, 0.16)] if s > 0 else [(0.07, -0.16), (0.07, 0)], 'SteelGrayDark', 10, (s * 1.0, 0.52, z), 'x')
    for s in (-1, 1):
        p.bloco(s * 1.34 - 0.05, 1.2, -4.3, s * 1.34 + 0.05, 2.45, -2.1, 'BossReserved05', 0.02)
        for z in (-4.25, -3.2, -2.15): p.bloco(s * 1.34 - 0.06, 2.4, z - 0.07, s * 1.34 + 0.06, 3.5, z + 0.07, 'BossReserved05', 0.02)
        with p.frame(s * 1.395, 1.85, -3.2, 90 * s): p.texto('BOREAL', (0, 0, 0.004), 0.36, 'Gold', largura=1.7)
    p.bloco(-1.3, 1.2, -2.2, 1.3, 2.5, -2.1, 'BossReserved05'), p.bloco(-1.3, 2.4, -2.19, -0.98, 3.5, -2.11, 'BossReserved05'), p.bloco(0.98, 2.4, -2.19, 1.3, 3.5, -2.11, 'BossReserved05'), p.bloco(-1.0, 3.1, -2.19, 1.0, 3.5, -2.11, 'BossReserved05')
    p.bloco(-1.3, 1.12, -4.3, 1.3, 1.24, -2.1, 'PlankDark')
    p.torno([(0.62, 0.0), (0.62, 0.08), (0.3, 0.1)][::-1], 'SteelGrayDark', 20, (0, 2.05, -2.3), 'z')
    p.torno([(0.24, -0.03), (0.24, 0.02)], 'Ember', 14, (0, 1.95, -2.3), 'z', em='g')
    arco = [(math.sin(math.radians(a)) * 1.62, 3.3 + math.cos(math.radians(a)) * 0.62) for a in range(-90, 91, 18)]
    dentro_ = [(x * 0.95, y - 0.09) for x, y in arco]
    p.prisma(arco + dentro_[::-1], 'z', -4.5, -1.95, 'EyeBlack')
    p.aneis([[(x * f, y + h, z) for x, y in arco[2:-2]] + [(x * f, y - 0.005, z) for x, y in arco[2:-2][::-1]] for z, f, h in ((-4.52, 0.94, 0.05), (-4.3, 1.0, 0.17), (-2.2, 1.0, 0.2), (-1.92, 0.94, 0.05))], 'Snow', (True, True), True)
    f = lambda y, z, w: [(-w, y, z - 0.75), (0, y, z), (w, y, z - 0.75)]
    a, b, c = f(0.02, 5.0, 1.45), f(1.0, 4.55, 1.5), f(1.9, 4.75, 1.62)
    for u, v in ((a, b), (b, c)):
        for k in (0, 1): p.folha([[u[k], u[k + 1]], [v[k], v[k + 1]]], 'HullRed', 0.06, False)
    for s in (-1, 1): p.barra((s * 0.8, 1.1, 3.4), (s * 0.8, 1.2, 4.2), 0.14, 0.14, 'SteelGrayDark'), p.barra((s * 0.3, 1.1, 3.4), (s * 0.3, 1.0, 4.45), 0.12, 0.12, 'SteelGrayDark')
