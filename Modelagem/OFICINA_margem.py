from ABISMO_base import *
from OFICINA_escada import vira
import math


def macio(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def varre(k, pts, perfil, cor, pontas=True):
    lados = []
    for i in range(len(pts)):
        ds = [Vector((q.z - p.z, 0, p.x - q.x)).normalized() for p, q in zip(pts[max(0, i - 1):i + 1], pts[max(0, i - 1) + 1:i + 2])]
        m = sum(ds, Vector()).normalized()
        lados.append(m / max(0.5, m.dot(ds[0])))
    aneis = [[p + l * u + Vector((0, y, 0)) for u, y in perfil] for p, l in zip(pts, lados)]
    for a, c in zip(aneis, aneis[1:]):
        meio = sum(a + c, Vector()) / (2 * len(perfil))
        for i in range(len(perfil)):
            j = (i + 1) % len(perfil)
            f = (a[i], c[i], c[j], a[j])
            vira(k, f, cor, sum(f, Vector()) / 4 - meio)
    if pontas:
        vira(k, aneis[0], cor, pts[0] - pts[1])
        vira(k, aneis[-1], cor, pts[-1] - pts[-2])
    return lados


def muro_rampa(b, pts, larg, pe, molha, semente=1, limo=True):
    pts, w, rng = [Vector(p) for p in pts], larg / 2, random.Random(semente)
    lados = varre(b.d, pts, ((-w - 0.09, -0.02), (w + 0.09, -0.02), (w + 0.09, 0.12), (w - 0.04, 0.2), (0.04 - w, 0.2), (-w - 0.09, 0.12)), 'CastleStoneLight')
    for s in (-1, 1):
        varre(b.d, pts, ((s * (w - 0.05), -0.4), (s * (w + 0.05), -0.37), (s * (w + 0.05), -0.27), (s * (w - 0.05), -0.24)), 'CastleStoneLight')
        for (a, la), (c, lc) in zip(zip(pts, lados), zip(pts[1:], lados[1:])):
            p, q = a + la * s * w, c + lc * s * w
            fora = (la + lc) * s
            corte = lambda y0, y1, cor, x=0.0, k=b.k: vira(k, [Vector((v.x, y, v.z)) + fora.normalized() * x for v, y in ((p, y0[0]), (q, y0[1]), (q, y1[1]), (p, y1[0]))], cor, fora)
            linha = [min(molha + 0.32, v.y) for v in (p, q)]
            corte((pe, pe), linha, 'CastleStoneDark')
            if max(p.y, q.y) > molha + 0.33: corte(linha, (p.y, q.y), 'CastleStone')
            if not limo: continue
            n = max(1, round((q - p).length / 0.5))
            for i in range(n):
                u, v = p.lerp(q, i / n), p.lerp(q, (i + 1) / n)
                h0, h1 = [min(t.y - 0.42, molha + 0.2 + 0.5 * (0.5 + ruido(t.x * 1.7, t.z * 1.7, semente))) for t in (u, v)]
                if min(h0, h1) < molha - 0.2: continue
                vira(b.d, [Vector((t.x, y, t.z)) + fora.normalized() * 0.016 for t, y in ((u, molha - 0.45), (v, molha - 0.45), (v, h1), (u, h0))], 'MossRock', fora)
    for (a, la), (c, lc) in zip(zip(pts, lados), zip(pts[1:], lados[1:])):
        b.casco([v + l * s * w + Vector((0, y, 0)) for v, l in ((a, la), (c, lc)) for s in (-1, 1) for y in (pe - v.y, 0.18)])


def bola(k, x, y, z, r, cor):
    aneis = [(-0.92, 0.38), (-0.5, 0.86), (0.05, 1.0), (0.55, 0.83), (0.9, 0.42)]
    for (h0, r0), (h1, r1) in zip(aneis, aneis[1:]): k.tube((x, y + r * (1 + h0), z), (x, y + r * (1 + h1), z), r * r0, r * r1, 8, cor, (False, h1 > 0.8), False)


def pilar_agua(b, x, z, giro, w, pe, alto, molha, remate=True):
    with b.frame(x, 0, z, giro):
        k = b.d
        corte = max(pe, min(alto - 0.3, molha + 0.32))
        b.k.tijolo(-w, pe, -w, w, corte, w, 'CastleStoneDark', sem='bc')
        b.k.tijolo(-w, corte, -w, w, alto, w, 'CastleStone', sem='bc')
        for g in range(4):
            c, s = ((1, 0), (0, 1), (-1, 0), (0, -1))[g]
            f = lambda u, y: (c * u + s * (w + 0.012), y, c * (w + 0.012) - s * u)
            tops = [molha + 0.1 + 0.4 * (0.5 + ruido(x + u * 1.9, z + g * 2.7, u)) for u in (-w, -w * 0.4, w * 0.35, w)]
            if molha + 0.6 < alto - 0.35: vira(k, [f(-w, molha - 0.4), f(w, molha - 0.4)] + [f(u, y) for u, y in zip((w, w * 0.35, -w * 0.4, -w), tops[::-1])], 'MossRock', (s, 0, c))
        for y, h, o in ((alto - 0.34, 0.09, 0.04), (alto - 0.02, 0.1, 0.06), (alto + 0.08, 0.09, 0.12)): k.tijolo(-w - o, y, -w - o, w + o, y + h, w + o, 'CastleStoneLight')
        t, y = w + 0.02, alto + 0.17
        for p, q in (((-t, -t), (t, -t)), ((t, -t), (t, t)), ((t, t), (-t, t)), ((-t, t), (-t, -t))): vira(k, ((p[0], y, p[1]), (q[0], y, q[1]), (q[0] * 0.3, y + 0.13, q[1] * 0.3), (p[0] * 0.3, y + 0.13, p[1] * 0.3)), 'CastleStoneLight', (p[0] + q[0], 0.4, p[1] + q[1]))
        if remate: bola(k, 0, y + 0.1, 0, w * 0.62, 'CastleStoneLight')
        b.solido(-w, pe, -w, w, alto + 0.17, w)


def escadaria(b, s0, y0, n, e, p, meia, pe, agua, abre=0.0, bojo=0.0, muro=0.6, alto=0.62, ate=None, antes=0.0, semente=1, passos=8, topo=True):
    fim = s0 + n * p
    ate = ate if ate is not None else fim
    h = lambda s: meia + abre * macio((s - s0 - 1.2) / max(0.1, ate - s0 - 1.2))
    curva = lambda i: bojo * macio(i / max(1, round((ate - s0) / p)))
    rng = random.Random(semente)

    def arco(i, sai=0.0):
        s = s0 + i * p
        m = h(s) + 0.06
        return [Vector((m * (2 * j / passos - 1), 0, s + sai + curva(i) * (1 - (2 * j / passos - 1) ** 2))) for j in range(passos + 1)]
    sobe = lambda v, y: Vector((v.x, y, v.z))
    for i in range(1, n + 1):
        y = y0 - i * e
        a, c, f = arco(i - 1), arco(i), arco(i, 0.035)
        cor = 'CastleStoneLight' if y > agua + 0.5 else 'CastleStone' if y > agua - 0.25 else 'CastleStoneDark'
        frente = 'CastleStone' if y > agua - 0.25 else 'CastleStoneDark'
        for j in range(passos):
            vira(b.k, (sobe(a[j], y), sobe(a[j + 1], y), sobe(f[j + 1], y), sobe(f[j], y)), cor, (0, 1, 0))
            baixo = y - e if i < n else pe
            vira(b.k, (sobe(c[j], baixo), sobe(c[j + 1], baixo), sobe(c[j + 1], y - 0.06), sobe(c[j], y - 0.06)), frente, (0, 0, 1))
            vira(b.d, (sobe(f[j], y - 0.06), sobe(f[j + 1], y - 0.06), sobe(f[j + 1], y), sobe(f[j], y)), cor, (0, 0, 1))
            vira(b.d, (sobe(f[j], y - 0.06), sobe(f[j + 1], y - 0.06), sobe(c[j + 1], y - 0.06), sobe(c[j], y - 0.06)), frente, (0, -1, 0))
        for lado in (-1, 1):
            if s0 + i * p > ate + 0.2: vira(b.k, [sobe(v, q) for v, q in ((a[0 if lado < 0 else -1], pe), (c[0 if lado < 0 else -1], pe), (c[0 if lado < 0 else -1], y), (a[0 if lado < 0 else -1], y))], frente, (lado, 0, 0))
            if agua - 0.5 < y < agua + 0.75:
                x, r = lado * (h(s0 + (i - 0.5) * p) - 0.02), rng.uniform(0.35, 1.1)
                z = s0 + (i - 1) * p + 0.05
                q = [(x, z), (x - lado * r * 0.5, z), (x - lado * r, z), (x - lado * r * rng.uniform(0.6, 0.9), z + p * 0.45), (x - lado * r * rng.uniform(0.2, 0.5), z + p * 0.75), (x, z + p * 0.8)]
                vira(b.d, [(u, y + 0.014, v + curva(i - 1) * (1 - min(1.0, abs(u) / h(s0 + i * p)) ** 2)) for u, v in q], 'MossRock', (0, 1, 0))
        m = h(s0 + (i - 1) * p)
        b.casco([Vector((q.x, v, q.z)) for q in [Vector((-m, 0, s0 + (i - 1) * p - 0.25)), Vector((m, 0, s0 + (i - 1) * p - 0.25))] + c for v in (pe, y)])
    linha = lambda s: y0 - max(0.0, s - s0) / p * e + alto
    cortes = 8 if abre else 1
    for lado in (-1, 1):
        ss = ([s0 - antes] if antes else []) + [s0 + (ate - s0) * i / cortes for i in range(cortes + 1)]
        muro_rampa(b, [(lado * (h(s) + muro / 2), linha(s), s) for s in ss], muro, pe, agua, semente + lado)
        w = muro / 2 + 0.1
        if topo: pilar_agua(b, lado * (h(s0) + muro / 2), s0 - antes, 0, w, y0 - 0.6, y0 + alto + 0.42, agua)
        giro = lado * math.degrees(math.atan2(h(ate) - h(ate - 0.8), 0.8))
        pilar_agua(b, lado * (h(ate) + muro / 2), ate, giro, w + 0.03, pe, linha(ate) + 0.5, agua)
    return fim, y0 - n * e
