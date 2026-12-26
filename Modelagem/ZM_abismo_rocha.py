from ZM_abismo_planta import *
from ZM_rocha import quadro, manga
import numpy as np


def bate(ix, iy, iz, seed):
    h = (ix * 374761393 + iy * 668265263 + iz * 1440662683 + seed * 1274126177) & 0xffffffff
    h = ((h ^ (h >> 13)) * 1274126177) & 0xffffffff
    h = ((h ^ (h >> 15)) * 2246822519) & 0xffffffff
    return ((h ^ (h >> 16)) & 0xffffff) / 8388607.5 - 1.0


def ruido(x, y, z, freq=0.3, seed=0):
    x, y, z = np.broadcast_arrays(np.asarray(x, float) * freq + seed * 17.31, np.asarray(y, float) * freq - seed * 5.17, np.asarray(z, float) * freq + seed * 9.73)
    ix, iy, iz = np.floor(x).astype(np.int64), np.floor(y).astype(np.int64), np.floor(z).astype(np.int64)
    fx, fy, fz = x - ix, y - iy, z - iz
    ux, uy, uz = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy), fz * fz * (3 - 2 * fz)
    s = 0.0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): s = s + bate(ix + a, iy + b, iz + c, seed) * (ux if a else 1 - ux) * (uy if b else 1 - uy) * (uz if c else 1 - uz)
    return s


def celas(x, y, z, tam=(4.6, 7.5, 4.6), seed=0):
    x, y, z = np.broadcast_arrays(np.asarray(x, float) / tam[0], np.asarray(y, float) / tam[1], np.asarray(z, float) / tam[2])
    ix, iy, iz = np.floor(x).astype(np.int64), np.floor(y).astype(np.int64), np.floor(z).astype(np.int64)
    perto, segundo, valor = np.full(x.shape, 9e9), np.full(x.shape, 9e9), np.zeros(x.shape)
    for a in (-1, 0, 1):
        for b in (-1, 0, 1):
            for c in (-1, 0, 1):
                i, j, k = ix + a, iy + b, iz + c
                d = (i + 0.5 + 0.42 * bate(i, j, k, seed) - x) ** 2 + (j + 0.5 + 0.42 * bate(i, j, k, seed + 1) - y) ** 2 + (k + 0.5 + 0.42 * bate(i, j, k, seed + 2) - z) ** 2
                menor = d < perto
                segundo = np.where(menor, perto, np.minimum(segundo, d))
                valor = np.where(menor, bate(i, j, k, seed + 3), valor)
                perto = np.where(menor, d, perto)
    return valor, np.sqrt(segundo) - np.sqrt(perto)


def suave(a, b, v):
    t = np.clip((v - a) / (b - a), 0.0, 1.0)
    return t * t * (3 - 2 * t)


def ao_segmento(x, z, a, b):
    dx, dz = b[0] - a[0], b[1] - a[1]
    t = np.clip(((x - a[0]) * dx + (z - a[1]) * dz) / max(1e-9, dx * dx + dz * dz), 0.0, 1.0)
    return np.hypot(x - a[0] - dx * t, z - a[1] - dz * t), t


def ao_poligono(x, z, pts):
    longe, dentro_ = np.full(np.broadcast(x, z).shape, 1e9), np.zeros(np.broadcast(x, z).shape, bool)
    for i in range(len(pts)):
        (x0, z0), (x1, z1) = pts[i], pts[i - 1]
        d, _ = ao_segmento(x, z, (x0, z0), (x1, z1))
        longe = np.minimum(longe, d)
        cruza = ((z0 > z) != (z1 > z)) & (x < (x1 - x0) * (z - z0) / ((z1 - z0) or 1e-9) + x0)
        dentro_ ^= cruza
    return np.where(dentro_, -longe, longe)


def malha_de(campo, caixa, passo=1.0, fecha=True):
    x0, x1, y0, y1, z0, z1 = caixa
    p = passo if hasattr(passo, '__len__') else (passo,) * 3
    n = [max(2, round((b - a) / q)) for a, b, q in ((x0, x1, p[0]), (y0, y1, p[1]), (z0, z1, p[2]))]
    eixos = [np.linspace(a, b, q + 1) for (a, b), q in zip(((x0, x1), (y0, y1), (z0, z1)), n)]
    X, Y, Z = np.meshgrid(*eixos, indexing='ij')
    v = campo(X, Y, Z)
    v = np.where(np.abs(v) < 1e-5, 1e-5, v)
    if fecha:
        for lado in (v[0], v[-1], v[:, 0], v[:, -1], v[:, :, 0], v[:, :, -1]): np.minimum(lado, -0.02, out=lado)
    s = [e[1] - e[0] for e in eixos]
    soma, conta = np.zeros((*n, 3)), np.zeros(n)
    corte = lambda a, b, c: v[a:n[0] + a, b:n[1] + b, c:n[2] + c]
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                for e in range(3):
                    q = [a, b, c]
                    if q[e]: continue
                    q[e] = 1
                    f, g = corte(a, b, c), corte(*q)
                    muda = (f > 0) != (g > 0)
                    t = np.where(muda, f / np.where(muda, f - g, 1), 0)
                    for d, o in enumerate((a, b, c)): soma[..., d] += np.where(muda, o + (t if d == e else 0), 0)
                    conta += muda
    ativo = conta > 0
    pos = soma / np.maximum(conta, 1)[..., None]
    numero = np.full(n, -1)
    numero[ativo] = np.arange(ativo.sum())
    i, j, l = np.nonzero(ativo)
    q = pos[ativo]
    pontos = np.stack([x0 + (i + q[:, 0]) * s[0], y0 + (j + q[:, 1]) * s[1], z0 + (l + q[:, 2]) * s[2]], 1)
    quads = []
    for e in range(3):
        u, o = (e + 1) % 3, (e + 2) % 3
        fatia = [slice(None)] * 3
        fatia[e] = slice(0, -1)
        fatia[u], fatia[o] = slice(1, -1), slice(1, -1)
        frente = list(fatia)
        frente[e] = slice(1, None)
        a, b = v[tuple(fatia)], v[tuple(frente)]
        muda = (a > 0) != (b > 0)
        ii = np.stack(np.nonzero(muda), 1)
        if not len(ii): continue
        ii[:, u] += 1
        ii[:, o] += 1
        celas = []
        for du, do in ((0, 0), (-1, 0), (-1, -1), (0, -1)):
            c = ii.copy()
            c[:, u] += du
            c[:, o] += do
            celas.append(numero[c[:, 0], c[:, 1], c[:, 2]])
        celas = np.stack(celas, 1)
        vira = b[muda] <= 0
        celas[vira] = celas[vira][:, ::-1]
        quads.append(celas[(celas >= 0).all(1)])
    return pontos, np.concatenate(quads)


def talha(k, campo, caixa, cor, passo=1.0, fecha=True, bocas=(), fora=(), so=None):
    pontos, quads = malha_de(campo, caixa, passo, fecha)
    vs = [k.vert(p) for p in pontos]
    antes = set(k.bm.faces)
    for q in quads:
        try: k.bm.faces.new([vs[i] for i in q])
        except ValueError: pass
    novas = [f for f in k.bm.faces if f not in antes]
    for eixo, plano, lado, c, meia in bocas:
        co, no = (Vector((plano, 0, c)), Vector((lado, 0, 0))) if eixo == 'x' else (Vector((c, 0, plano)), Vector((0, 0, lado))) if eixo == 'z' else (Vector((c[0], 0, c[1])) - lado * plano, lado)
        reta = Vector((-no.z, 0, no.x))
        alvo = {f for f in k.bm.faces if f not in antes and any(0 < (v.co - co).dot(no) < 2.8 and abs((v.co - co).dot(reta)) < meia for v in f.verts)}
        geom = set(alvo)
        for f in alvo: geom |= set(f.verts) | set(f.edges)
        if geom: bmesh.ops.bisect_plane(k.bm, geom=list(geom), dist=1e-4, plane_co=co, plane_no=no, clear_outer=True, clear_inner=False)
    novas = [f for f in k.bm.faces if f not in antes]
    bmesh.ops.triangulate(k.bm, faces=novas, quad_method='BEAUTY')
    if so or fora:
        for f in [f for f in k.bm.faces if f not in antes]:
            p = f.calc_center_median()
            if so and not so(p): k.bm.faces.remove(f)
        for prisma in fora: recorta_prisma(k, antes, *prisma)
    for f in [f for f in k.bm.faces if f not in antes]:
        f.normal_update()
        if f.calc_area() < 1e-6:
            k.bm.faces.remove(f)
            continue
        f.smooth = True
        f.material_index = k.slot(cor(f.calc_center_median(), f.normal))
    varre(k, antes)
    for v in [v for v in k.bm.verts if not v.link_faces]: k.bm.verts.remove(v)
    return k


def varre(k, antes, minimo=0.5):
    resta = {f for f in k.bm.faces if f not in antes}
    while resta:
        ilha, pilha = [], [resta.pop()]
        while pilha:
            f = pilha.pop()
            ilha.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g in resta:
                        resta.discard(g)
                        pilha.append(g)
        if sum(f.calc_area() for f in ilha) < minimo:
            for f in ilha: k.bm.faces.remove(f)


def recorta_prisma(k, antes, pts, y0, y1):
    area_ = sum(pts[i - 1][0] * pts[i][1] - pts[i][0] * pts[i - 1][1] for i in range(len(pts)))
    pol = pts if area_ > 0 else pts[::-1]
    planos = []
    for i in range(len(pol)):
        a, b = pol[i], pol[(i + 1) % len(pol)]
        n = Vector((b[1] - a[1], 0, a[0] - b[0])).normalized()
        planos.append((Vector((a[0], 0, a[1])), n))
    planos += [(Vector((0, y1, 0)), Vector((0, 1, 0))), (Vector((0, y0, 0)), Vector((0, -1, 0)))]
    lo = Vector((min(p[0] for p in pol), y0, min(p[1] for p in pol)))
    hi = Vector((max(p[0] for p in pol), y1, max(p[1] for p in pol)))
    novos = {}

    def canto(p):
        c = (round(p.x, 4), round(p.y, 4), round(p.z, 4))
        if c not in novos: novos[c] = k.bm.verts.new(p)
        return novos[c]
    for f in list(k.bm.faces):
        if f in antes: continue
        co = [v.co for v in f.verts]
        if any(max(c[i] for c in co) <= lo[i] or min(c[i] for c in co) >= hi[i] for i in range(3)): continue
        resto, partes = [c.copy() for c in co], []
        for o, n in planos:
            fora, den = [], []
            for i in range(len(resto)):
                p, q = resto[i - 1], resto[i]
                dp, dq = (p - o).dot(n), (q - o).dot(n)
                if dp * dq < -1e-12:
                    m = p.lerp(q, dp / (dp - dq))
                    fora.append(m), den.append(m)
                if dq >= -1e-9: fora.append(q)
                if dq <= 1e-9: den.append(q)
            if len(fora) >= 3: partes.append(fora)
            resto = den
            if len(resto) < 3: break
        if len(resto) < 3: continue
        k.bm.faces.remove(f)
        for pol_ in partes:
            limpo = [q for i, q in enumerate(pol_) if (q - pol_[i - 1]).length > 1e-4]
            for i in range(1, len(limpo) - 1):
                tri = [canto(limpo[0]), canto(limpo[i]), canto(limpo[i + 1])]
                if len(set(tri)) < 3 or (tri[1].co - tri[0].co).cross(tri[2].co - tri[0].co).length < 1e-5: continue
                try: k.bm.faces.new(tri)
                except ValueError: pass


contrafortes = [
    (-9.5, 7.0, 10.5, 12.5, 21.5, 0.24, 8), (0.5, 1.5, 10.0, 11.0, 27.0, 0.22, -6), (12.0, 4.0, 11.5, 14.5, 18.5, 0.20, 8), (-20.0, 1.0, 10.5, 12.5, 19.0, 0.26, -10), (-31.5, -4.5, 12.0, 14.0, 14.2, 0.24, 8), (-41.0, -13.0, 10.5, 15.0, 9.6, 0.34, 12), (-42.5, 0.4, 7.6, 8.0, 7.2, 0.34, 0),
    (-19.5, -21.0, 11.0, 15.5, 25.5, 0.30, 14), (-22.0, -36.0, 14.5, 14.0, 17.5, 0.36, 24), (-4.0, -40.5, 15.0, 12.5, 18.5, 0.34, -8), (0.0, -19.0, 18.0, 18.5, 15.0, 0.03, 0), (20.5, -13.5, 11.0, 14.0, 16.5, 0.28, -10), (32.0, -19.5, 13.0, 13.5, 11.2, 0.30, 14), (41.2, -20.0, 10.2, 13.6, 9.4, 0.22, 6), (30.0, -34.0, 12.0, 11.0, 7.2, 0.42, 30), (-35.0, -27.0, 13.0, 13.0, 11.4, 0.38, -20), (-13.2, -4.4, 7.4, 7.6, 14.0, 0.18, 0), (-44.4, 31.0, 4.4, 4.4, 3.6, 0.26, 10), (46.0, -32.0, 5.6, 5.4, 4.6, 0.26, 20), (20.5, -3.0, 8.5, 9.0, 13.5, 0.14, 0)]


def bloco_rochoso(x, y, z):
    f = np.full(np.broadcast(x, y, z).shape, -40.0)
    onda_ = 1.1 * ruido(x, y * 0.6, z, 0.12, 3) + 0.55 * ruido(x, y * 0.8, z, 0.31, 5)
    for i, (cx, cz, rx, rz, h, fina, giro) in enumerate(contrafortes):
        a = math.radians(giro)
        dx, dz = x - cx, z - cz
        u, w = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
        t = np.clip(y / h, -0.2, 1.2)
        aperta = 1.0 - fina * np.clip(t, 0, 1.2) ** 1.4 + 0.10 * np.clip(-t, 0, 1)
        r = (np.abs(u / (rx * aperta)) ** 2.7 + np.abs(w / (rz * aperta)) ** 2.7) ** (1 / 2.7)
        lado = (1 - r) * min(rx, rz) * aperta
        alto = (h + 1.6 * ruido(x, 0, z, 0.16, 11 + i) - y) * 0.8
        f = np.maximum(f, np.minimum(lado, alto))
    degrau = (y + 0.9 * ruido(x, 0, z, 0.07, 21)) / 3.4
    degrau = degrau - np.floor(degrau)
    bloco_, fenda = celas(x, y, z, (4.8, 8.5, 4.8), 91)
    return f + 0.7 * onda_ + 0.7 * (0.5 - degrau) + 1.35 * bloco_ - 0.9 * (1 - suave(0.0, 0.16, fenda))


cone_topo, cone_base = (13.4, -34.6), (24.0, -47.5)


def escombro(x, z):
    d, t = ao_segmento(x, z, (12.0, -33.0), (16.0, -39.0))
    alto = 9.0 - 0.06 * t * 7 - 0.50 * np.maximum(0.0, d - 2.6)
    alto = alto + 0.5 * ruido(x, 0, z, 0.42, 31) * suave(1.8, 5.0, d) + 0.25 * ruido(x, 0, z, 0.9, 32) * suave(1.8, 4.0, d)
    ex, ez = cone_base[0] - cone_topo[0], cone_base[1] - cone_topo[1]
    comp = math.hypot(ex, ez)
    ao_longo = ((x - cone_topo[0]) * ex + (z - cone_topo[1]) * ez) / comp
    lado = np.abs((x - cone_topo[0]) * ez - (z - cone_topo[1]) * ex) / comp
    trilha = 8.6 - 0.515 * np.maximum(0.0, ao_longo)
    peso = (1 - suave(1.7, 3.4, lado)) * suave(-2.5, -0.5, ao_longo)
    return alto * (1 - peso) + trilha * peso


def macico(x, y, z):
    f = bloco_rochoso(x, y, z)
    oco = ao_poligono(x, z, funil) - (0.9 + 0.32 * np.maximum(0.0, y - 12.0)) + 0.5 * ruido(x, y, z, 0.35, 41)
    f = np.where(y > 9.0, np.minimum(f, oco), f)
    e, w = (15.5, -38.5), (8.0, -28.4)
    d, t = ao_segmento(x, z, w, e)
    vala = np.maximum(d - (3.1 + 0.42 * np.maximum(0, y - 9.0)), 8.3 - y) + 0.35 * ruido(x, y, z, 0.5, 42)
    f = np.minimum(f, vala)
    torre_ = np.maximum(np.abs(x) - 5.0, 11.4 - z) + 0.3 * ruido(x, y, z, 0.4, 43)
    f = np.where(y > 8.4, np.minimum(f, torre_), f)
    janelas_ = np.maximum.reduce([10.9 + 0.8 * np.maximum(0.0, y - 14.4) - z, np.abs(x + 2.8) - 17.8, 9.4 - y]) + 0.25 * ruido(x, y, z, 0.5, 44)
    f = np.minimum(f, janelas_)
    longe_do_core = np.hypot(x, z - eixo_core[1])
    f = np.maximum(f, np.where(longe_do_core > 14.9, (escombro(x, z) - y) * 0.9, -40.0))
    raio = np.hypot(x, z)
    return np.minimum(f, (54.6 + 5.6 * np.exp(-((x - 46.2) ** 2 + (z + 32.2) ** 2) / 46.0) - raio) * 1.2)


def cor_macico(p, n):
    perto = math.hypot(p.x - 2.0, p.z + 22.0) + max(0.0, 12 - p.y) * 0.5
    mancha = float(ruido(p.x, p.y, p.z, 0.22, 51))
    doente = perto + mancha * 6.0
    if doente < 13.5: return 'NadirCrust'
    if doente < 16.0: return 'NadirRedDark' if mancha > 0.25 else 'NadirCrust'
    if n.y > 0.7: return 'CavernRockLight'
    if n.y < -0.15: return 'CavernRockDark'
    camada = p.y / 5.2 + float(ruido(p.x, 0, p.z, 0.06, 52)) * 0.8
    camada -= math.floor(camada)
    return 'CavernRockDark' if camada < 0.26 else 'CavernRock'


galerias = [([(-10.6, -31.2), (-15.0, -32.0), (-20.5, -30.2), (-24.6, -24.0), (-26.0, -14.0), (-28.0, -4.0), (-30.6, 5.0), (-32.0, 12.0)], [1.9, 2.0, 2.2, 2.1, 2.1, 2.2, 2.5, 3.6]), ([(-18.8, 2.6), (-22.0, 2.8), (-26.0, 4.2), (-29.6, 6.0)], [1.7, 1.9, 2.0, 2.4]), ([(-44.9, 7.4), (-42.0, 8.0), (-38.0, 11.5)], [1.4, 1.9, 3.0]), ([(-19.8, 25.2), (-22.4, 25.0), (-26.0, 23.6)], [1.7, 2.1, 3.4])]
salao_mina = [(-33.0, 21.0, 10.4), (-29.0, 17.0, 7.6), (-36.6, 15.6, 6.6), (-28.6, 25.4, 6.4)]
pilares_mina = [(-38.0, 25.4, 1.05), (-27.4, 26.2, 1.0), (-26.6, 15.4, 1.1)]
descida = [(-36.4, -16.0), (-39.6, -15.2), (-41.4, -11.0), (-40.8, -3.0), (-39.4, 4.0), (-37.4, 9.6)]


def dentro_mina(x, z):
    d = np.full(np.broadcast(x, z).shape, -99.0)
    for pts, raios in galerias:
        for i in range(len(pts) - 1):
            longe, t = ao_segmento(x, z, pts[i], pts[i + 1])
            d = np.maximum(d, raios[i] + (raios[i + 1] - raios[i]) * t - longe)
    for cx, cz, r in salao_mina: d = np.maximum(d, r - np.hypot(x - cx, z - cz))
    return d


def piso_mina(x, z):
    parada = np.minimum.reduce([np.hypot(x - a, z - b) for a, b in ((-10.6, -31.2), (-19.0, 2.6), (-44.6, 7.4), (-20.0, 25.2))])
    return S3 - 0.03 + 0.11 * ruido(x, 0, z, 0.45, 61) * suave(0.8, 2.4, parada)


def teto_mina(x, z):
    alto = np.full(np.broadcast(x, z).shape, -11.35)
    aberto = np.minimum(suave(12.4, 16.4, z), 1.0) * (1 - suave(8.5, 13.0, np.hypot(x + 33.0, z - 21.5)))
    alto = alto + aberto * 7.2
    return np.where((x > -20.6) & (z < 5), -12.2, alto)


def arco_mina(d, alto, h, largura, quina=2.5):
    lado = 1 - np.clip(d / largura, -0.6, 1.0)
    return (1 - np.abs(lado) ** quina * np.sign(lado) - np.maximum(0.0, h / alto) ** quina) * np.minimum(largura, alto) * 0.6


comprimentos = [0.0]
for a_, b_ in zip(descida, descida[1:]): comprimentos.append(comprimentos[-1] + math.hypot(b_[0] - a_[0], b_[1] - a_[1]))


def rampa_mina(x, z):
    melhor, piso = np.full(np.broadcast(x, z).shape, 99.0), np.full(np.broadcast(x, z).shape, S2)
    total = comprimentos[-1]
    for i in range(len(descida) - 1):
        longe, t = ao_segmento(x, z, descida[i], descida[i + 1])
        ao_longo = comprimentos[i] + (comprimentos[i + 1] - comprimentos[i]) * t
        q = np.clip((ao_longo - 2.2) / (total - 4.4), 0, 1)
        y = S2 - 0.03 + (S3 - S2) * q
        perto = longe < melhor
        melhor, piso = np.where(perto, longe, melhor), np.where(perto, y, piso)
    return melhor, piso


def campo_mina(x, y, z):
    piso = piso_mina(x, z)
    h = y - piso
    d = dentro_mina(x, z) + 0.42 * ruido(x, y * 1.4, z, 0.55, 71) + 0.18 * ruido(x, y * 2, z, 1.3, 72)
    teto = teto_mina(x, z) + 0.5 * ruido(x, 0, z, 0.4, 73) * suave(13, 17, z)
    alto = np.minimum(2.7 + 1.5 * suave(1.0, 3.6, d) + 6.4 * suave(3.0, 8.0, d), teto - piso)
    f = np.minimum(h, arco_mina(d, np.maximum(alto, 2.4), np.maximum(0.0, h), 1.35))
    lado, base = rampa_mina(x, z)
    hr = y - base
    dr = 1.95 - lado + 0.25 * ruido(x, y * 1.4, z, 0.6, 74)
    r = np.minimum(hr, arco_mina(dr, 2.95, np.maximum(0.0, hr), 1.3))
    f = np.maximum(f, r)
    for px, pz, pr in pilares_mina: f = np.minimum(f, np.hypot(x - px, z - pz) - pr - 0.05 * np.abs(h - 4.0) - 0.3 * ruido(x, y, z, 0.7, 77))
    for eixo, plano, c, meia, piso_, topo_, lado_ in bocas_mina:
        longe, corre = (np.abs(x - plano), np.abs(z - c)) if eixo == 'x' else (np.abs(z - plano), np.abs(x - c))
        f = np.maximum(f, np.minimum.reduce([meia + 0.45 - corre, topo_ + 0.3 - (y - piso_), 1.7 - longe, y - piso_ + 0.03]))
    vai, corre = (boca_sw[0] - x + boca_sw[1] - z) * 0.70711, np.abs(x - boca_sw[0] - z + boca_sw[1]) * 0.70711
    return np.maximum(f, np.minimum.reduce([1.95 - corre, 3.1 - (y - S3), 1.7 - np.abs(vai - 0.32), y - S3 + 0.03]))


bocas_mina = [('x', -19.3, 2.6, 1.3, S3, 2.6, 1), ('x', -44.3, 7.4, 0.8, S3, 2.3, -1), ('x', -20.3, 25.2, 1.3, S3, 2.7, 1), ('x', -36.3, -16.0, 1.5, S2, 2.7, 1)]
boca_sw = (-9.59, -30.12)


def cor_mina(p, n):
    mancha = float(ruido(p.x, p.y, p.z, 0.26, 81))
    if n.y > 0.7: return 'CavernRockDark' if mancha > -0.2 else 'CavernRock'
    if mancha > 0.42 and p.z < -22: return 'NadirCrust'
    if p.y < S3 + 0.6 + 0.5 * mancha: return 'CavernRockDark'
    return 'CavernRockLight' if mancha > 0.28 else 'CavernRock'


def abre_sw(p):
    n = Vector((-1, 0, -1)).normalized()
    return (Vector((p.x, 0, p.z)) - Vector((boca_sw[0], 0, boca_sw[1]))).dot(n) > 0.32 or abs((p.x - boca_sw[0]) - (p.z - boca_sw[1])) > 6


def externas(folga=0.12):
    prismas = []
    for s in salas.values():
        if not s.externa: continue
        x0, x1, z0, z1 = s.limites
        topo_ = s.topo - s.borda + 0.0 if s.nome not in ('fora_poco',) else 99
        prismas.append((ret(x0 + folga, x1 - folga, z0 + folga, z1 - folga), s.y + folga if s.y > 0 else -9, s.topo + 0.05))
    for s in salas.values():
        if s.externa or s.topo < 0.5 or s.nome in ('nucleo', 'elevador', 'saguao', 'museu', 'seguranca', 'corredor_u2'): continue
        x0, x1, z0, z1 = s.caixa
        if s.nome in ('corredor_t', 'corredor_u1'): z1 = 11.8
        prismas.append((ret(x0 - 0.36, x1 + 0.36, z0 - 0.36, z1 + 0.36), max(-9, s.y - 0.6), s.topo + 0.4))
    return prismas


def paredao():
    k = kit('rocha', 'marco_paredao')
    drum = oitavado(-lado_core - 0.35, lado_core + 0.35, eixo_core[1] - lado_core - 0.35, eixo_core[1] + lado_core + 0.35, corte_core + 0.14)
    talha(k, lambda x, y, z: -macico(x, y, z), (-56, 56, -2.4, 32.4, -55.5, 21.5), cor_macico, (1.7, 1.45, 1.7), False, (), externas() + [(drum, -20, 12.25)], lambda p: p.y > -2.2)
    shell(None, 'marco_paredao')


def mina():
    bocas = [(e, plano, lado_, c, meia + 1.4) for e, plano, c, meia, _, _, lado_ in bocas_mina] + [('d', 0.32, Vector((1, 0, 1)).normalized(), boca_sw, 2.9)]
    na_gruta = lambda p: p.z < 8.6 and p.x > -34.2
    for nome, quais in (('gruta', lambda p: abre_sw(p) and na_gruta(p)), ('mina', lambda p: not na_gruta(p))):
        talha(kit('rocha', nome + '.rocha'), campo_mina, (-46.6, -8.4, S3 - 0.8, -3.0, -35.4, 32.8), cor_mina, (0.72, 0.62, 0.72), True, bocas, (), quais)
        shell(None, nome + '.rocha')


def expostas():
    achados = []
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        pts = []
        for i in range(9):
            for j in range(9):
                x, z = x0 - 0.3 + (x1 - x0 + 0.6) * i / 8, z0 - 0.3 + (z1 - z0 + 0.6) * j / 8
                for y in (s.y + 0.5, s.y + s.h * 0.5, s.topo + 0.3):
                    if y < 0.3: continue
                    if s.nome == 'nucleo' and (y > 8 and x > -9 or not dentro(s.pts, x * 0.99, eixo_core[1] + (z - eixo_core[1]) * 0.99)): continue
                    if any(e.externa and e.limites[0] < x < e.limites[1] and e.limites[2] < z < e.limites[3] and e.y < y < e.topo for e in salas.values()): continue
                    pts.append((x, y, z))
        if not pts: continue
        q = np.array(pts)
        f = macico(q[:, 0], q[:, 1], q[:, 2])
        ruim = q[f < 0.25]
        if len(ruim): achados.append((s.nome, len(ruim), len(q), ruim.min(0).round(1).tolist(), ruim.max(0).round(1).tolist()))
    return achados


if __name__ == '__main__':
    comeca('abismo')
    planta()
    for q in expostas(): print('EXPOSTA', q)
