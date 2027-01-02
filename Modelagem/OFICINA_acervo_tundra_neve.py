from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from ABISMO_base import aguas_feitas, ruido
import OFICINA_corpo
from OFICINA_corpo import estilo
import numpy as np

__all__ = ['neva', 'neve_telhados', 'neve_muros', 'neve_guardas', 'neve_peitoris', 'neve_topo', 'neve_em', 'monte_neve', 'beira_neve', 'pingentes', 'lombada', 'bolo_neve', 'gelinho', 'marca_limpa']

limpos = []


def marca_limpa(x, z, r): limpos.append((x, z, r))


def solta(kit, m, verts, faces, cor, fecha_=False, liso=True):
    bm = kit.bm
    camada = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
    vs, usados, feitas = {}, set(), []
    pega = lambda i: vs.setdefault(i, None) or vs.__setitem__(i, bm.verts.new(m @ Vector(verts[i]))) or vs[i]
    for q in faces:
        ids = list(dict.fromkeys(q))
        if len(ids) < 3 or frozenset(ids) in usados: continue
        usados.add(frozenset(ids))
        f = bm.faces.new([pega(i) for i in ids])
        f.material_index = kit.slot(cor(q) if callable(cor) else cor)
        f[camada], f.smooth = int(liso), liso
        feitas.append(f)
    if fecha_ and feitas: bmesh.ops.recalc_face_normals(bm, faces=feitas)
    return feitas


def camada_de(b, em): return (b.k if em == 'k' else b.d, b.mat) if hasattr(b, 'mat') else (b.camada(em), b.camada(em).m)


def vira_cima(verts, faces):
    soma = 0.0
    for q in faces:
        a, c, d = (Vector(verts[i]) for i in q[:3])
        soma += (c - a).cross(d - a).y
    return faces if soma >= 0 else [q[::-1] for q in faces]


def lombada(b, pts, larg, alto=0.14, semente=1, em='k', fundo=0.03, passo=0.45, treme=0.25, cor='Snow', abas=0.03, pontas=True):
    pts = [Vector(q) for q in pts]
    linha, falta = [pts[0]], 0
    for a, c in zip(pts, pts[1:]):
        n = max(1, round((c - a).length / passo))
        linha += [a.lerp(c, i / n) for i in range(1, n + 1)]
    if len(linha) < 3: linha = [linha[0], (linha[0] + linha[-1]) / 2, linha[-1]]
    rng, linhas, n = random.Random(semente * 71 + round(pts[0].x * 13 + pts[0].z * 29)), [], len(linha)
    perfil = ((-0.5, -1), (-0.5, 0.3), (-0.4, 0.74), (-0.15, 0.98), (0.15, 0.98), (0.4, 0.74), (0.5, 0.3), (0.5, -1))
    comp = sum((c - a).length for a, c in zip(linha, linha[1:]))
    beira = min(0.14, comp * 0.2)
    etapas = []
    for i, q in enumerate(linha):
        d = linha[min(n - 1, i + 1)] - linha[max(0, i - 1)]
        d = Vector((d.x, 0, d.z)).normalized()
        if pontas and i == 0: etapas += [(q - d * abas, d, 0.72, 0.3), (q + d * beira * 0.35, d, 0.95, 0.75), (q + d * beira, d, 1, 0.95)]
        elif pontas and i == n - 1: etapas += [(q - d * beira, d, 1, 0.95), (q - d * beira * 0.35, d, 0.95, 0.75), (q + d * abas, d, 0.72, 0.3)]
        else: etapas.append((q, d, 1, 1))
    for q, d, fl, fh in etapas:
        s = Vector((d.z, 0, -d.x))
        h = alto * fh * (1 + treme * 1.6 * ruido(q.x * 0.9 + semente, q.z * 0.9, q.y) + rng.uniform(-0.3, 0.3) * treme)
        w = larg * fl + abas * 2 * (1 + rng.uniform(-0.5, 0.6))
        anda = rng.uniform(-0.3, 0.3) * abas
        linhas.append([q + s * (u * w + anda) + Vector((0, -fundo if v < 0 else h * v, 0)) for u, v in perfil])
    m, verts = len(perfil), [v for l in linhas for v in l]
    faces = [(i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j) for i in range(len(linhas) - 1) for j in range(m)]
    faces += [tuple(range(m)), tuple(range((len(linhas) - 1) * m, len(linhas) * m))]
    return solta(*camada_de(b, em), verts, faces, cor, True)


def neve_topo(b, pts, larg, alto=0.14, semente=1, **op): return lombada(b, pts, larg, alto, semente, **op)


def bolo_neve(b, x, y, z, w, d, alto=0.14, yaw=0, semente=1, em='k', redondo=False, sag=0.0, aba=0.02, n=20, fundo=0.02, cor='Snow'):
    rng = random.Random(semente * 37 + 5)
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    exp = 1.0 if redondo else 0.42
    fase, linhas = rng.uniform(0, 9), []
    forma = lambda a: (math.copysign(abs(math.cos(a)) ** exp, math.cos(a)), math.copysign(abs(math.sin(a)) ** exp, math.sin(a)))
    for f, h in ((0.97, -1), (1.0, 0.22), (0.95, 0.62), (0.78, 0.9), (0.42, 1.02)):
        anel = []
        for i in range(n):
            a = math.tau * (i + 0.5) / n
            u, v = forma(a)
            borda = 1 + (0.03 * math.sin(a * 3 + fase) + 0.02 * math.sin(a * 5 + fase * 2)) * (f > 0.9)
            u, v = u * (w / 2 + aba) * f * borda, v * (d / 2 + aba) * f * borda
            queda = sag * ((2 * u / w) ** 2 * 0.5 + (2 * v / d) ** 2 * 0.5)
            hh = -fundo if h < 0 else alto * h * (1 + 0.3 * math.sin(u * 3.1 / max(w, 0.3) + fase) * math.cos(v * 2.7 / max(d, 0.3) + fase))
            anel.append((x + u * c + v * s, y + hh - queda, z - u * s + v * c))
        linhas.append(anel)
    verts = [q for l in linhas for q in l] + [(x, y + alto * 1.04, z)]
    faces = [(i * n + j, i * n + (j + 1) % n, (i + 1) * n + (j + 1) % n, (i + 1) * n + j) for i in range(len(linhas) - 1) for j in range(n)]
    faces += [((len(linhas) - 1) * n + j, (len(linhas) - 1) * n + (j + 1) % n, len(verts) - 1) for j in range(n)] + [tuple(range(n))]
    return solta(*camada_de(b, em), verts, faces, cor, True)


def neve_em(b, x, y, z, w, d, alto=0.14, yaw=0, semente=1, **op): return bolo_neve(b, x, y, z, w, d, alto, yaw, semente, **op)


def monte_neve(b, x, y, z, r=0.9, h=0.6, semente=1, estica=1.0, yaw=0, em='k', n=16, solo=None, enterra=0.12):
    rng = random.Random(semente * 53 + 11)
    c, s, fase = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)), rng.uniform(0, 9)
    linhas, m = [], ((1.12, None), (1.0, 0.04), (0.88, 0.3), (0.7, 0.6), (0.46, 0.85), (0.22, 0.97))
    solo = solo or (lambda a, q: y)
    for f, t in m:
        anel = []
        for i in range(n):
            a = math.tau * (i + (0.5 if len(linhas) % 2 else 0)) / n
            k = f * (1 + 0.1 * math.sin(a * 2 + fase) + 0.07 * math.sin(a * 5 + fase * 1.7))
            u, v = math.cos(a) * r * estica * k, math.sin(a) * r * k
            px, pz = x + u * c + v * s, z - u * s + v * c
            base = solo(px, pz)
            topo = -enterra if t is None else h * t * (1 + (0.16 * math.sin(a * 3 + fase + f * 3) + rng.uniform(-0.05, 0.05)) * (0 < t < 0.9))
            anel.append((px, base + topo if t is None or t < 0.5 else base * (1 - t) + y * t + topo, pz))
        linhas.append(anel)
    verts = [q for l in linhas for q in l] + [(x, y + h, z)]
    faces = [(i * n + j, i * n + (j + 1) % n, (i + 1) * n + (j + 1) % n, (i + 1) * n + j) for i in range(len(linhas) - 1) for j in range(n)]
    faces += [((len(linhas) - 1) * n + j, (len(linhas) - 1) * n + (j + 1) % n, len(verts) - 1) for j in range(n)] + [tuple(range(n))]
    kit, mat = camada_de(b, em)
    solta(kit, mat, verts, faces, 'Snow', True)
    for i in range(max(3, round(r * 6))):
        a, f = rng.uniform(0, math.tau), rng.uniform(0.75, 1.15)
        u, v, t = math.cos(a) * r * estica * f, math.sin(a) * r * f, rng.uniform(0.05, 0.12) * (0.6 + r * 0.4)
        px, pz = x + u * c + v * s, z - u * s + v * c
        torrao(kit, mat, px, solo(px, pz) + (t * 0.3 if f > 1 else h * 0.25), pz, t, rng)


def torrao(kit, mat, x, y, z, r, rng, cor='Snow'):
    linhas = [[(x + math.cos(math.tau * (i + 0.5 * k) / 5) * r * f * rng.uniform(0.85, 1.1), y + r * h, z + math.sin(math.tau * (i + 0.5 * k) / 5) * r * f * rng.uniform(0.85, 1.1)) for i in range(5)] for k, (f, h) in enumerate(((0.7, -0.75), (1.0, -0.05), (0.62, 0.6)))]
    verts = [q for l in linhas for q in l]
    faces = [(k * 5 + i, k * 5 + (i + 1) % 5, k * 5 + 5 + (i + 1) % 5, k * 5 + 5 + i) for k in range(2) for i in range(5)] + [(4, 3, 2, 1, 0), (10, 11, 12, 13, 14)]
    solta(kit, mat, verts, faces, cor, True, False)


def beira_neve(b, pts, dist=1.4, larg=0.8, alto=0.45, lados=(-1, 1), semente=1, solo=None, vaos=(), passo=0.6, em='k'):
    pts = [Vector((q[0], q[1] if len(q) > 2 else 0.0, q[-1])) for q in pts]
    solo = solo or (lambda x, z: 0.0)
    linha = [pts[0]]
    for a, c in zip(pts, pts[1:]):
        n = max(1, round((c - a).length / passo))
        linha += [a.lerp(c, i / n) for i in range(1, n + 1)]
    kit, mat = camada_de(b, em)
    for lado in lados:
        rng, trechos, atual = random.Random(semente * 97 + lado), [], []
        for i, q in enumerate(linha):
            d = linha[min(len(linha) - 1, i + 1)] - linha[max(0, i - 1)]
            s = Vector((d.z, 0, -d.x)).normalized() * lado
            c = q + s * (dist + larg / 2)
            if any(math.hypot(c.x - x, c.z - z) < r + larg / 2 for x, z, r in list(vaos) + limpos):
                if len(atual) > 2: trechos.append(atual)
                atual = []
            else: atual.append((c, s))
        if len(atual) > 2: trechos.append(atual)
        for t in trechos:
            linhas, m = [], ((-0.62, None), (-0.5, 0.03), (-0.3, 0.62), (-0.06, 1.0), (0.2, 0.8), (0.42, 0.3), (0.6, None))
            for i, (c, s) in enumerate(t):
                ponta = min(1.0, 0.18 + min(i, len(t) - 1 - i) * 0.42)
                f = ponta * (1 + 0.8 * ruido(c.x * 0.45 + semente * 3, c.z * 0.45) + rng.uniform(-0.07, 0.07))
                h, w = alto * max(0.15, f), larg * (0.6 + 0.4 * ponta) * rng.uniform(0.92, 1.1)
                linha_ = []
                for u, v in m:
                    q = c + s * (u * w)
                    linha_.append((q.x, solo(q.x, q.z) + (-0.12 if v is None else h * v * rng.uniform(0.95, 1.04)), q.z))
                linhas.append(linha_)
            k = len(m)
            verts = [v for l in linhas for v in l]
            faces = [(i * k + j, i * k + (j + 1) % k, (i + 1) * k + (j + 1) % k, (i + 1) * k + j) for i in range(len(linhas) - 1) for j in range(k)] + [tuple(range(k)), tuple(range((len(linhas) - 1) * k, len(linhas) * k))]
            solta(kit, mat, verts, faces, 'Snow', True)
            for c, s in t[1:-1]:
                if rng.random() < 0.5:
                    r, q = rng.uniform(0.05, 0.12), c - s * larg * rng.uniform(0.42, 0.62)
                    torrao(kit, mat, q.x, solo(q.x, q.z) + r * 0.4, q.z, r, rng)


def gelinho(kit, m, x, y, z, comp, r, rng, n=5, cor=None):
    cor = cor or rng.choice(('GlacierIce', 'Frost', 'Ice'))
    tx, tz = rng.uniform(-0.04, 0.04) * comp, rng.uniform(-0.04, 0.04) * comp
    linhas = [[(x + tx * t + math.cos(math.tau * (i + 0.3 * k) / n) * r * f, y - comp * t, z + tz * t + math.sin(math.tau * (i + 0.3 * k) / n) * r * f) for i in range(n)] for k, (t, f) in enumerate(((0.0, 1.0), (0.22, 0.74), (0.6, 0.4)))]
    verts = [q for l in linhas for q in l] + [(x + tx, y - comp, z + tz)]
    faces = [(k * n + i, k * n + (i + 1) % n, k * n + n + (i + 1) % n, k * n + n + i) for k in range(2) for i in range(n)] + [(2 * n + i, 2 * n + (i + 1) % n, 3 * n) for i in range(n)] + [tuple(range(n))]
    solta(kit, m, verts, faces, cor, True)


def pingentes(b, a, c, comp=0.35, densidade=2.6, semente=1, r=0.03, em='d', piso=None):
    a, c = Vector(a), Vector(c)
    L = (c - a).length
    rng, (kit, m) = random.Random(semente * 41 + round(a.x * 7 + a.z * 11)), camada_de(b, em)
    n = max(1, round(L * densidade))
    for i in range(n):
        t = (i + rng.uniform(0.15, 0.85)) / n
        q = a.lerp(c, t)
        forca = 0.55 + 1.1 * ruido(q.x * 0.8 + semente, q.z * 0.8, 3.1)
        if forca < 0.3 or rng.random() < 0.12: continue
        l = comp * max(0.25, forca * rng.uniform(0.5, 1.5))
        if piso is not None: l = min(l, q.y - piso)
        if l < 0.06: continue
        gelinho(kit, m, q.x, q.y + 0.02, q.z, l + 0.02, r * (0.6 + 0.7 * min(1.6, l / comp)), rng)


def solo_de(o): return lambda x, z: o.terreno(x, z)


def dentro_de_sala(o, p):
    for c in o.corpos:
        v = c.volta @ p
        for s in c.salas.values():
            if s.ceu or not s.y - 0.1 < v.y < s.y + s.h + 0.3: continue
            x0, x1, z0, z1 = s.caixa
            if c.polar and math.hypot(v.x, v.z) < z1 or not c.polar and x0 - 0.05 < v.x < x1 + 0.05 and z0 - 0.05 < v.z < z1 + 0.05: return True
    return False


def dentro_pol(pol, x, z, folga=0.0):
    sinal = 0
    for a, c in zip(pol, pol[1:] + pol[:1]):
        ex, ez = c.x - a.x, c.z - a.z
        L = math.hypot(ex, ez)
        if L < 0.02: continue
        d = (ex * (z - a.z) - ez * (x - a.x)) / L
        if abs(d) <= folga: continue
        if sinal and (d > 0) != (sinal > 0): return False
        sinal = 1 if d > 0 else -1
    return True


def coberto_por(x, y, z, aguas, menos=None, teto=30):
    for pol, n in aguas:
        if pol is menos or not dentro_pol(pol, x, z, 0.02): continue
        h = pol[0].y - ((x - pol[0].x) * n.x + (z - pol[0].z) * n.z) / n.y
        if y + 0.08 < h < y + teto: return True
    return False


livreLado = ((0.10, None, -0.05), (-0.05, None, -0.06), (-0.085, None, 0.05), (-0.06, 0.55, 0), (0.05, 0.88, 0), (0.24, 1.0, 0))
livreBeiral = ((0.12, None, -0.07), (-0.06, None, -0.10), (-0.15, None, -0.03), (-0.19, None, 0.08), (-0.13, 0.62, 0), (0.05, 0.9, 0), (0.34, 1.0, 0))


def agua_neve(b, bg, pol, n, aguas, o, grossura, gelo, degelo, semente, comp):
    tri = len(pol) == 3
    p0, p1, p2, p3 = (*pol, pol[2]) if tri else pol
    if min(p0.y, p1.y) > max(p2.y, p3.y): p0, p1, p2, p3 = p2, p3, p0, p1
    L, S = (p1 - p0).length, ((p3 + p2) / 2 - (p0 + p1) / 2).length
    if L < 0.5 or S < 0.4: return
    ng = grossura * min(1.0, 0.35 + n.y * 0.85)

    def junta(a, c):
        for q, _ in aguas:
            if q is pol: continue
            for u, v in zip(q, q[1:] + q[:1]):
                e = v - u
                if e.length < 0.1: continue
                e_ = e.normalized()
                if all((w - u - e_ * max(-0.15, min(e.length + 0.15, (w - u).dot(e_)))).length < 0.12 for w in (a.lerp(c, 0.12), a.lerp(c, 0.88))): return True
        return False

    def encosta_(a, c, fora):
        m = (a + c) / 2 + fora * 0.2 + Vector((0, 0.22, 0))
        return o is not None and o.cheio(m.x, m.y, m.z) is not None
    centro = (p0 + p1 + p2 + p3) / 4
    lados = []
    for a, c in ((p0, p1), (p1, p2), (p3, p2), (p0, p3)):
        if (c - a).length < 0.05:
            lados.append(('nada', Vector()))
            continue
        fora = n.cross((c - a).normalized())
        if fora.dot(a - centro) < 0: fora = -fora
        lados.append(('junta' if junta(a, c) else 'parede' if encosta_(a, c, fora) else 'livre', fora))

    def perfil(tipo, comprimento, meio, beiral, inverso):
        if tipo == 'livre': borda = [(d, h, q) for d, h, q in (livreBeiral if beiral else livreLado) if d < comprimento * 0.45]
        elif tipo == 'nada': borda = [(0.0, 1.0, 0)]
        elif tipo == 'parede': borda = [(-0.04, 1.0, 0), (0.12, 1.0, 0)]
        else: borda = [(0.0, None, -0.1), (0.0, 1.0, 0), (0.16, 1.0, 0)]
        return borda
    fim = 0.36
    passo_u, passo_v = (0.42, 0.42) if degelo > 0 else (0.62, 0.72)
    nu, nv = max(1, round((L - fim * 2) / passo_u)), max(1, round((S - fim * 2) / passo_v))
    colunas = [(0, *q) for q in perfil(lados[3][0], L, 0, False, 0)] + [(None, i / nu, None, None) for i in range(nu + 1)] + [(1, *q) for q in perfil(lados[1][0], L, 0, False, 1)[::-1]]
    filas = [(0, *q) for q in perfil(lados[0][0], S, 0, True, 0)] + [(None, i / nv, None, None) for i in range(nv + 1)] + [(1, *q) for q in perfil(lados[2][0], S, 0, False, 1)[::-1]]
    ult = lambda lista, l: max([q[1] for q in lista if q[0] == l] or [0.0])
    a0, a1, b0, b1 = ult(colunas, 0), ult(colunas, 1), ult(filas, 0), ult(filas, 1)
    a0, a1, b0, b1 = (max(q, 0.3) for q in (a0, a1, b0, b1))

    def medida_(q, total, i0, i1):
        if q[0] is None: return i0 + (total - i0 - i1) * q[1], 1.0, 0.0, 0.0
        d, h, dip = q[1:]
        return (d if q[0] == 0 else total - d), h, dip, min(0.0, d)
    if L < a0 + a1 + 0.1 or S < b0 + b1 + 0.1: a0 = a1 = L * 0.3; b0 = b1 = S * 0.3
    colunas = [q for q in colunas if q[0] is not None or True]
    verts, vivos, cima = [], [], n
    subida = ((p3 + p2) / 2 - (p0 + p1) / 2).normalized()
    plano = math.hypot(subida.x, subida.z)
    incl = subida.y / max(0.05, plano)
    for fi in filas:
        sv, hv, dv, ov = medida_(fi, S, b0, b1)
        v = max(0.0, min(1.0, sv / S))
        a, c = p0.lerp(p3, v), p1.lerp(p2, v)
        larg = (c - a).length
        for co in colunas:
            su, hu, du, ou = medida_(co, L, a0, a1)
            if larg > 0.02 and co[0] == 0: u = max(0.0, min(0.5, co[1] / larg))
            elif larg > 0.02 and co[0] == 1: u = 1 - max(0.0, min(0.5, co[1] / larg))
            else:
                e0, e1 = min(0.45, a0 / max(0.02, larg)), min(0.45, a1 / max(0.02, larg))
                u = e0 + (1 - e0 - e1) * (co[1] if co[0] is None else co[0])
            q = a.lerp(c, u)
            if fi[0] is not None and sv < 0: q = q + lados[0][1] * -sv * (1 + 0.6 * ruido(q.x * 1.1 + semente, q.z * 1.1))
            if fi[0] == 1 and fi[1] < 0: q = q + lados[2][1] * -fi[1]
            if co[0] == 0 and co[1] < 0: q = q + lados[3][1] * -co[1]
            if co[0] == 1 and co[1] < 0: q = q + lados[1][1] * -co[1]
            r = ruido(q.x * 0.33 + semente * 1.7, q.z * 0.33, 0.5) + 0.35 * ruido(q.x * 1.2, q.z * 1.2, semente)
            H = ng * (1 + 0.5 * r)
            vivo = True
            if degelo > 0:
                m = ruido(q.x * 0.4 + semente * 5.3, q.z * 0.4, 9.1) + 0.5 + max(0.0, 0.9 - sv) * 0.9 * (lados[0][0] == 'livre') + max([0.0] + [0.5 - w for w, t in ((su, lados[3][0]), (L - su, lados[1][0])) if t == 'livre'])
                H *= math.sqrt(max(0.0, min(1.0, (m - degelo) / 0.16)))
                vivo = m > degelo
            if any(math.hypot(q.x - x, q.z - z) < r_ for x, z, r_ in limpos): vivo = False
            if vivo and co[0] is None and fi[0] is None and o is not None and o.cheio(q.x, q.y + 0.12, q.z): vivo = False
            if lados[2][0] == 'junta' and not tri:
                d = max(0.0, (S - sv) * plano)
                H -= math.sqrt((incl * d) ** 2 + 0.11 ** 2) - incl * d
            baixos = [dip for h, dip in ((hv, dv), (hu, du)) if h is None]
            if not vivo and not baixos: q = q - n * 0.05
            elif baixos: q = q + n * min(baixos)
            else: q = q + Vector((0, max(0.0, H) * min(hv, hu) if min(hv, hu) < 0.9 else max(0.0, H) * hv * hu, 0))
            verts.append(q)
            vivos.append(vivo)
    m, faces = len(colunas), []
    fundo = set()
    for i in range(len(filas) - 1):
        for j in range(m - 1):
            q = (i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j)
            if not any(vivos[k] for k in q): continue
            meio = sum((verts[k] for k in q), Vector()) / 4
            if o is not None and dentro_de_sala(o, meio): continue
            faces.append(q)
            if i < 2 and filas[0][0] == 0 and lados[0][0] == 'livre': fundo.add(q)
    faces = vira_cima(verts, faces) if faces else []
    fundo = {frozenset(q) for q in fundo}
    limpa = []
    for q in faces:
        ids = []
        for k in q:
            if not any((verts[k] - verts[w]).length < 1e-4 for w in ids): ids.append(k)
        if len(ids) > 2: limpa.append(tuple(ids))
    solta(b.k, b.mat, verts, limpa, lambda q: 'SnowShadow' if frozenset(q) in fundo else 'Snow')
    if gelo > 0 and lados[0][0] == 'livre':
        e, rng = lados[0][1], random.Random(semente * 3 + round(p0.x * 5 + p0.z * 7))
        a, c = p0 + e * 0.07 - Vector((0, 0.05, 0)), p1 + e * 0.07 - Vector((0, 0.05, 0))
        for i in range(max(1, round(L / 1.4))):
            t0, t1 = i / max(1, round(L / 1.4)), (i + 1) / max(1, round(L / 1.4))
            if rng.random() > 0.35 + gelo * 0.6: continue
            q = a.lerp(c, (t0 + t1) / 2)
            if any(math.hypot(q.x - x, q.z - z) < r_ for x, z, r_ in limpos) or o is not None and (dentro_de_sala(o, q - Vector((0, 0.3, 0))) or o.cheio(q.x, q.y - 0.2, q.z)): continue
            piso = o.terreno(q.x, q.z) + 2.35 if o is not None else None
            pingentes(bg, a.lerp(c, t0), a.lerp(c, t1), comp * (0.6 + rng.random() * 0.8), 2.0 + gelo * 2.2, semente + i, 0.042, 'd', piso)


def neve_telhados(o=None, grossura=0.3, gelo=0.5, degelo=0.0, semente=1, comp=0.32, menos=()):
    limpos.extend(menos)
    aguas = []
    for q in aguas_feitas:
        pol = [Vector(v) for v in q]
        n = (pol[1] - pol[0]).cross(pol[2] - pol[0])
        if n.length < 1e-6: n = (pol[2] - pol[0]).cross(pol[3] - pol[0])
        n.normalize()
        if n.y < 0: n = -n
        if n.y > 0.2: aguas.append((pol, n))
    for i, (pol, n) in enumerate(aguas):
        topo = max(pol, key=lambda v: v.y)
        c = sum(pol, Vector()) / len(pol)
        if coberto_por(c.x, c.y + 0.3, c.z, aguas, pol): continue
        fatia = '%d_%d' % (round(c.x / 18), round(c.z / 18))
        agua_neve(bloco('neve_telha_' + fatia), bloco('verde_gelo_' + fatia), pol, n, aguas, o, grossura, gelo, degelo, semente, comp)
    return aguas


def trechos_livres(o, pts, aguas):
    saida, atual = [], []
    for q in pts:
        q = Vector(q)
        tapado = coberto_por(q.x, q.y, q.z, aguas) or dentro_de_sala(o, q) or o.cheio(q.x, q.y + 0.12, q.z) or any(math.hypot(q.x - x, q.z - z) < r for x, z, r in limpos)
        if tapado:
            if len(atual) > 1: saida.append(atual)
            atual = []
        else: atual.append(q)
    if len(atual) > 1: saida.append(atual)
    return saida


def neve_muros(o, alto=0.15, largo=1.1, aguas=(), semente=1, corpos=None):
    for c in o.corpos:
        if corpos and c.nome not in corpos or getattr(c, 'S', None) is None: continue
        S, A, B, Y = c.S, c.A, c.B, c.Y
        b = bloco('neve_muro_' + c.nome)
        tapado = np.zeros(S.shape[:2], bool)
        for j in range(S.shape[2] - 1, -1, -1):
            cheio = S[:, :, j] > 0
            m = cheio & ~tapado
            tapado |= cheio
            if not m.any(): continue
            acima = S[:, :, j + 1] if j + 1 < S.shape[2] else np.zeros(m.shape, int)
            m &= acima != -999
            for v in {int(q) for q in np.unique(acima[m])}:
                if v < 0 and v != -999:
                    s = c.salas_id(-v) if -v <= len(c.salas) else None
                    if s is not None and (not s.ceu or Y[j + 1] <= s.y + 0.06): m &= acima != v
            y = float(Y[j + 1])
            for i0, i1, j0, j1 in OFICINA_corpo.retangulos(m):
                a0, a1, r0, r1 = float(A[i0]), float(A[i1]), float(B[j0]), float(B[j1])
                if c.polar:
                    if r1 - r0 > largo or r1 - r0 < 0.12: continue
                    r = (r0 + r1) / 2
                    n = max(2, round(math.radians(a1 - a0) * r / 0.5))
                    pts, larg = [(*c.pos(a0 + (a1 - a0) * i / n, r),) for i in range(n + 1)], r1 - r0
                    pts = [(x, y, z) for x, z in pts]
                else:
                    w, d = a1 - a0, r1 - r0
                    larg, longo = min(w, d), max(w, d)
                    if larg > largo or larg < 0.1 or longo < 0.16: continue
                    e = min(0.02, longo * 0.1)
                    n = max(2, round(longo / 0.5))
                    ps, qs = ((a0 + e, (r0 + r1) / 2), (a1 - e, (r0 + r1) / 2)) if w >= d else (((a0 + a1) / 2, r0 + e), ((a0 + a1) / 2, r1 - e))
                    pts = [(ps[0] + (qs[0] - ps[0]) * i / n, y, ps[1] + (qs[1] - ps[1]) * i / n) for i in range(n + 1)]
                if c.obra.terreno(*c.mundo(*pts[len(pts) // 2])[::2]) > c.y0 + y - 0.25: continue
                for t in trechos_livres(o, [c.mundo(*q) for q in pts], () if y < 1.2 and larg < 0.4 else aguas): lombada(b, t, larg, min(alto, larg * 0.75), semente, passo=0.6, abas=min(0.03, larg * 0.1))


def neve_guardas(o, alto=0.07, aguas=(), semente=1):
    b = bloco('neve_guardas')
    for tipo, linha in OFICINA_corpo.guardas_feitas:
        larg, topo = {'madeira': (0.19, 1.0), 'pedra': (0.3, 1.0)}.get(tipo, (0.11, 1.0))
        for p, q in zip(linha, linha[1:]):
            p, q = Vector(p), Vector(q)
            if (q - p).length < 0.3: continue
            e = (q - p).normalized() * 0.12
            n = max(2, round((q - p).length / 0.5))
            pts = [(p + e).lerp(q - e, i / n) + Vector((0, topo, 0)) for i in range(n + 1)]
            for t in trechos_livres(o, pts, aguas): lombada(b, t, larg, alto, semente, 'd', abas=0.012, passo=0.5)


def neve_peitoris(o, alto=0.09, semente=1, chance=0.85):
    for c in o.corpos:
        b = bloco('neve_muro_' + c.nome)
        for f in c.furadas:
            if f['para'] == 'fora' and f['tipo'] == 'porta' and estilo(c.faixa_de(f)).get('verga_neve'):
                x, z, yaw = f['frente']
                w = f['w'] / 2 + f.get('larg', 0.24) * 1.5 - 0.06
                with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(x, f['hi'] + 0.35, z, yaw): lombada(b, [(-w, 0, f['t'] / 2 + 0.05), (0, 0, f['t'] / 2 + 0.05), (w, 0, f['t'] / 2 + 0.05)], 0.1, 0.09, semente, 'd', abas=0.004, passo=0.4)
            if f['para'] != 'fora' or f['passagem'] or not f['tipo'].startswith('janela') or f['w'] < 0.6: continue
            x, z, yaw = f['frente']
            if random.Random(round(x * 13 + z * 7 + f['lo'])).random() > chance: continue
            fundo = f['t'] / 2
            with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(x, f['lo'], z, yaw): lombada(b, [(-f['w'] / 2 + 0.04, 0, fundo * 0.62), (0, 0, fundo * 0.62), (f['w'] / 2 - 0.04, 0, fundo * 0.62)], fundo * 0.6, alto, semente, 'd', abas=0.0, fundo=0.02, passo=0.4)


def neva(o, grossura=0.3, gelo=0.5, degelo=0.3, muros=True, corrimaos=True, peitoris=True, semente=1, menos=(), largo=1.1, comp=0.46):
    def faz():
        limpos.clear()
        aguas = neve_telhados(o, grossura, gelo, degelo, semente, comp, menos)
        if muros: neve_muros(o, grossura * 0.55, largo, aguas, semente)
        if corrimaos: neve_guardas(o, aguas=aguas, semente=semente)
        if peitoris: neve_peitoris(o, semente=semente)
    o.depois.append(faz)
