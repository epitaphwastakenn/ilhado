from LUGAR_ilha_naval_kit import *
from OFICINA_mapas import *
from OFICINA_acervo_tundra_cofre import *
from OFICINA_acervo_tundra import *
from OFICINA_gruta import *
from OFICINA_rocha import quadro, arco, tabuado, viga
from ABISMO_obra import piramide
import OFICINA_gruta, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_naval

terreo, fundo_ = 1.2, -5.0
tunelX, tunelZ = -17.0, -56.0
giraTunel = lambda x, z: (tunelX - x, tunelZ - z)
cofreX, cofreZ, raioCofre, meioCofre = 8.4, 3.25, 1.35, 1.15

estilos['ad_cal'] = dict(estilos['reboco'], base='PlasterWhite', tons=('PlasterWhite',), raros=('PlasterCream',), descasca=False)
estilos['ad_chapa'] = dict(estilos['chapa'], base='SteelGrayLight', tons=('SteelGrayLight',), raros=('SteelGrayLight',))
pedra_fria = ('SlateDark', 'CavernRock', 'CavernRockDark')


def fundas(o): return [(c, s) for c in o.corpos for s in c.salas.values() if s.y < -0.5]


def perto_das_fundas(o, x, z):
    melhor = 99.0
    for c, s in fundas(o):
        x0, x1, z0, z1 = s.caixa
        melhor = min(melhor, math.hypot(max(0, x0 - x, x - x1), max(0, z0 - z, z - z1)))
    return melhor


def tampa_de_terra(o, furos=(), morro=None, folga=5.6, passo=1.4, y=0.0):
    cavado = o.terreno
    o.terreno = lambda x, z: 0.0 if perto_das_fundas(o, x, z) < folga and (morro is None or morro.dist(x, z)[0] > 0.97) else cavado(x, z)

    def faz():
        b = bloco('jardim_de_cima')
        q = [s.caixa for _, s in fundas(o)]
        X = linhas([v for f in furos for v in f[:2]], min(v[0] for v in q) - folga, max(v[1] for v in q) + folga, passo)
        Z = linhas([v for f in furos for v in f[2:]], min(v[2] for v in q) - folga, max(v[3] for v in q) + folga, passo)
        dentro = lambda mx, mz: perto_das_fundas(o, mx, mz) < folga and not any(a < mx < d and e < mz < f for a, d, e, f in furos) and (morro is None or mz < morro.frente and morro.dist(mx, mz)[0] > 0.86)
        cheia = {(i, j) for i in range(len(X) - 1) for j in range(len(Z) - 1) if dentro((X[i] + X[i + 1]) / 2, (Z[j] + Z[j + 1]) / 2)}

        def alto(i, j):
            volta = [(i - 1, j - 1), (i, j - 1), (i - 1, j), (i, j)]
            borda = any(k not in cheia for k in volta)
            colado = any(a - 0.02 <= X[i] <= d + 0.02 and e - 0.02 <= Z[j] <= f + 0.02 for a, d, e, f in furos)
            return y - 0.16 if borda and not colado else y
        for i, j in sorted(cheia): b.t.quad((X[i], alto(i, j), Z[j]), (X[i], alto(i, j + 1), Z[j + 1]), (X[i + 1], alto(i + 1, j + 1), Z[j + 1]), (X[i + 1], alto(i + 1, j), Z[j]), 'MeadowGrass')
    o.depois.append(faz)


def confere_tampa(o, furos=(), morro=None, folga=5.6, passo=2.5):
    def cava(x, z):
        y = 0.0
        for cx, cz, hx, hz, fundo, borda, yaw in o.covas:
            d = math.hypot(max(0, abs(x - cx) - hx), max(0, abs(z - cz) - hz))
            t = min(1.0, d / max(borda, 0.1))
            y = min(y, fundo * (1 - t * t * (3 - 2 * t)))
        return y
    q = [s.caixa for _, s in fundas(o)]
    lim = (min(v[0] for v in q) - 9, max(v[1] for v in q) + 9, min(v[2] for v in q) - 9, max(v[3] for v in q) + 9)
    rng, ruins = random.Random(5), {}
    for giro_ in (0, 17, 31, 45, 63, 80):
        a, ox, oz = math.radians(giro_), rng.uniform(0, passo), rng.uniform(0, passo)
        ca, sa, nos = math.cos(a), math.sin(a), {}

        def no(i, j):
            if (i, j) not in nos:
                gx, gz = i * passo + ox, j * passo + oz
                nos[i, j] = cava(gx * ca - gz * sa, gx * sa + gz * ca)
            return nos[i, j]
        for x in np.arange(lim[0], lim[1], 0.5):
            for z in np.arange(lim[2], lim[3], 0.5):
                U, V = (x * ca + z * sa - ox) / passo, (-x * sa + z * ca - oz) / passo
                i, j = math.floor(U), math.floor(V)
                u, v = U - i, V - j
                p, r, s, t = no(i, j), no(i + 1, j), no(i, j + 1), no(i + 1, j + 1)
                y = p + u * (r - p) + v * (t - r) if u >= v else p + v * (s - p) + u * (t - s)
                coberto = perto_das_fundas(o, x, z) < folga - 0.7 or any(e < x < d and f < z < g for e, d, f, g in furos) or morro and morro.dist(x, z)[0] < 0.97 and z < morro.frente
                if y < -0.05 and not coberto: ruins['aparece'] = min(ruins.get('aparece', (0,)), (y, x, z))
                for c, sala in fundas(o):
                    x0, x1, z0, z1 = sala.caixa
                    if x0 + 0.1 < x < x1 - 0.1 and z0 + 0.1 < z < z1 - 0.1 and y > sala.y - 0.5: ruins[sala.nome] = (y, x, z)
    for k, (y, x, z) in ruins.items(): o.erro('COVA APARECE (15)' if k == 'aparece' else 'TERRENO DENTRO DA SALA (13) ' + k, '(%.1f %.1f) y %.2f' % (x, z, y))


def abobada(o, s, eixo, nasce, arcos=(), cor='Brick', faixa='CastleStoneLight', n=14, sem_pilar=()):
    c = s.c
    x0, x1, z0, z1 = s.caixa
    a0, a1, w0, w1 = (x0, x1, z0, z1) if eixo == 'x' else (z0, z1, x0, x1)
    meio, meia, sobe = (w0 + w1) / 2, (w1 - w0) / 2, s.h - nasce - 0.06
    por = lambda a, w, y: Vector((a, s.y + y, w)) if eixo == 'x' else Vector((w, s.y + y, a))
    curva_ = lambda e: [(meio - math.cos(math.pi * i / n) * (meia - e), nasce + math.sin(math.pi * i / n) * (sobe - e)) for i in range(n + 1)]
    for a in arcos:
        for lado in (-1, 1):
            if (a, lado) in sem_pilar: continue
            w = sorted((meio + lado * meia, meio + lado * (meia - 0.2)))
            c.solido(*((a - 0.2, a + 0.2, *w) if eixo == 'x' else (*w, a - 0.2, a + 0.2)), s.y, s.y + nasce, faixa)

    def faz():
        b = bloco(s.bloco)

        def quad(q, cor_, fora):
            m = (q[1] - q[0]).cross(q[2] - q[0])
            b.k.quad(*(q if m.dot(fora) > 0 else q[::-1]), cor_)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            pts = curva_(0.012)
            m = max(1, round((a1 - a0) / 2.0))
            for (w, y), (v, h) in zip(pts, pts[1:]):
                centro = por(0, meio, nasce)
                for k in range(m):
                    p, q = a0 + (a1 - a0) * k / m, a0 + (a1 - a0) * (k + 1) / m
                    f = [por(p, w, y), por(q, w, y), por(q, v, h), por(p, v, h)]
                    quad(f, cor, por(0, meio, nasce - 0.4) - por(0, (w + v) / 2, (y + h) / 2))
            dentro = curva_(0.2)
            for a in arcos:
                for i in range(n):
                    (w, y), (v, h), (w2, y2), (v2, h2) = pts[i], pts[i + 1], dentro[i], dentro[i + 1]
                    centro = por(0, meio, nasce - 0.4) - por(0, (w + v) / 2, (y + h) / 2)
                    quad([por(a - 0.2, w2, y2), por(a + 0.2, w2, y2), por(a + 0.2, v2, h2), por(a - 0.2, v2, h2)], faixa, centro)
                    for t in (-0.2, 0.2): quad([por(a + t, w, y), por(a + t, v, h), por(a + t, v2, h2), por(a + t, w2, y2)], faixa, por(t, 0, 0) - por(0, 0, 0))
                for lado in (-1, 1):
                    if (a, lado) in sem_pilar: continue
                    for y0, y1, g in ((nasce - 0.2, nasce - 0.02, 0.27), (0.0, 0.24, 0.26)):
                        w = sorted((meio + lado * (meia + 0.0), meio + lado * (meia - g)))
                        q0, q1 = por(a - g, w[0], y0), por(a + g, w[1], y1)
                        b.k.tijolo(min(q0.x, q1.x), q0.y, min(q0.z, q1.z), max(q0.x, q1.x), q1.y, max(q0.z, q1.z), 'CastleStone')
    o.depois.append(faz)


def aro_do_cofre(o, c, s):
    x, z0, z1, y = cofreX, 2.4, 4.1, fundo_
    c.solido(3.1, 13.7, 2.85, 3.65, y - 0.5, y + 3.9)
    c.vazio(x - 1.5, x + 1.5, z0 - 0.02, z1 + 0.02, y, y + 2.75)
    o.passagem('porta do cofre', x, y, (z0 + z1) / 2, 0, 1.3)

    def faz():
        b = bloco('aro_do_cofre')
        n, r, cy = 40, raioCofre, y + meioCofre
        corta = lambda v: max(v, y + 0.015)
        volta = [(math.sin(math.tau * i / n), math.cos(math.tau * i / n)) for i in range(n)]

        def anel(r0, z_0, r1, z_1, cor, fora):
            for i in range(n):
                (a, e), (d, f) = volta[i], volta[(i + 1) % n]
                q = [Vector((x + a * r0, corta(cy + e * r0), z_0)), Vector((x + d * r0, corta(cy + f * r0), z_0)), Vector((x + d * r1, corta(cy + f * r1), z_1)), Vector((x + a * r1, corta(cy + e * r1), z_1))]
                if (q[2] - q[0]).cross(q[3] - q[1]).length < 1e-5: continue
                g = fora if isinstance(fora, Vector) else Vector((-(a + d), -(e + f), 0))
                m = (q[2] - q[0]).cross(q[3] - q[1])
                b.k.quad(*(q if m.dot(g) > 0 else q[::-1]), cor)
        for z, zz in zip((z0 - 0.05, 2.75, 3.1, 3.45, 3.8), (2.75, 3.1, 3.45, 3.8, z1 + 0.05)): anel(r, z, r, zz, 'SteelGrayLight' if round(z * 10) % 2 else 'MetalPlate', None)
        for z, s_ in ((z1 + 0.05, 1), (z0 - 0.05, -1)):
            frente = Vector((0, 0, s_))
            anel(r, z, r + 0.16, z + s_ * 0.05, 'Brass', frente)
            anel(r + 0.16, z + s_ * 0.05, r + 0.18, z, 'BrassDark', frente)
            for i in range(n):
                (a, e), (d, f) = volta[i], volta[(i + 1) % n]
                k = lambda u, v: (x + min(1.72, max(-1.72, u * 9)) if abs(u) * 1.72 > abs(v) * 1.75 * 0.98 else x + u / max(1e-6, abs(v)) * 1.75, corta(min(y + 2.95, max(y, cy + (v * 9 if abs(v) * 1.72 > abs(u) * 1.75 * 0.98 else v / max(1e-6, abs(u)) * 1.75)))), z)
                q = [Vector((x + a * (r + 0.17), corta(cy + e * (r + 0.17)), z)), Vector((x + d * (r + 0.17), corta(cy + f * (r + 0.17)), z)), Vector(k(d, f)), Vector(k(a, e))]
                m = (q[2] - q[0]).cross(q[3] - q[1])
                if m.length > 1e-5: b.k.quad(*(q if m.dot(frente) > 0 else q[::-1]), 'SteelGrayDark')
            for u in (-1.72, 1.72): b.k.tijolo(x + min(u, u * 1.02) - 0.02, y, min(z, z - s_ * 0.12), x + max(u, u * 1.02) + 0.02, y + 2.95, max(z, z - s_ * 0.12) + 0.004 * s_, 'SteelGrayDark')
            b.k.tijolo(x - 1.77, y + 2.93, min(z, z - s_ * 0.12), x + 1.77, y + 2.99, max(z, z - s_ * 0.12) + 0.004 * s_, 'SteelGrayDark')
            for u, v in ((-1.55, 0.25), (1.55, 0.25), (-1.55, 2.72), (1.55, 2.72), (-1.55, 1.5), (1.55, 1.5)): b.k.tube((x + u, y + v, z), (x + u, y + v, z + s_ * 0.04), 0.05, 0.035, 8, 'Brass', (False, True))
        b.k.tijolo(x - 0.86, y + 0.002, z0 - 0.3, x + 0.86, y + 0.035, z1 + 0.3, 'MetalPlateDark')
        for i in range(9): b.k.tijolo(x - 0.8, y + 0.035, z0 - 0.2 + i * 0.25, x + 0.8, y + 0.045, z0 - 0.14 + i * 0.25, 'SteelGrayLight')
        for i in range(14):
            a0, a1 = math.radians(-128 + 256 * i / 14), math.radians(-128 + 256 * (i + 1) / 14)
            b.casco([(x + math.sin(a) * g, cy + math.cos(a) * g, z) for a in (a0, a1) for g in (r + 0.01, 2.0) for z in (z0 - 0.04, z1 + 0.04)])
    o.depois.append(faz)


def blindagem(o, s, cortes, canos=(), vigas=()):
    c = s.c
    x0, x1, z0, z1 = s.caixa

    def faz():
        b = bloco(s.bloco)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for lado, a0, a1, fixo, sinal in (('n', x0, x1, z1, -1), ('s', x0, x1, z0, 1), ('l', z0, z1, x1, -1), ('o', z0, z1, x0, 1)):
                eixo = lado in 'ns'
                por = lambda u, y, w: Vector((u, s.y + y, fixo + sinal * w)) if eixo else Vector((fixo + sinal * w, s.y + y, u))
                caixa_ = lambda u0, u1, y0, y1, w0, w1, cor, k: (lambda p, q: k.tijolo(min(p.x, q.x), p.y, min(p.z, q.z), max(p.x, q.x), q.y, max(p.z, q.z), cor))(por(u0, y0, w0), por(u1, y1, w1))
                us = linhas([q for par in cortes.get(lado, ()) for q in par], a0 + 0.02, a1 - 0.02, 1.7)
                for n, (u0, u1) in enumerate(zip(us, us[1:])):
                    for m, (y0, y1) in enumerate(((0.16, 1.12), (1.3, 2.3), (2.34, s.h - 0.16))):
                        if u1 - u0 < 0.25 or any(c.em(*por(u0 + (u1 - u0) * t, y, -0.06)) <= 0 for t in (0.06, 0.5, 0.94) for y in (y0 + 0.04, (y0 + y1) / 2, y1 - 0.04)): continue
                        caixa_(u0 + 0.018, u1 - 0.018, y0, y1, -0.01, 0.016, ('SteelGrayLight', 'MetalPlate', 'WinterShade')[(n * 2 + m) % 3], b.k)
                        for u in (u0 + 0.09, u1 - 0.09):
                            for y in (y0 + 0.08, y1 - 0.08): b.d.tube(por(u, y, 0.014), por(u, y, 0.023), 0.024, 0.017, 5, 'SteelGrayDark', (False, True))
                    if all(c.em(*por(u0 + (u1 - u0) * t, 1.2, -0.06)) > 0 for t in (0.04, 0.5, 0.96)): caixa_(u0, u1, 1.15, 1.27, -0.01, 0.02, 'AgedGoldDark', b.k)
                for alto, raio, cor in canos if lado in cortes.get('canos', '') else ():
                    w = 0.1 + raio
                    b.k.tube(por(a0 + 0.05, alto, w), por(a1 - 0.05, alto, w), raio, None, 10, cor)
                    for u in np.arange(a0 + 0.5, a1 - 0.2, 1.9):
                        b.k.tube(por(u - 0.045, alto, w), por(u + 0.045, alto, w), raio + 0.03, None, 10, 'SteelGrayDark')
                        caixa_(u - 0.03, u + 0.03, alto - 0.03, alto + 0.03, -0.01, w, 'SteelGrayDark', b.k)
            for z in vigas:
                b.k.tijolo(x0, s.y + s.h - 0.06, z - 0.16, x1, s.y + s.h + 0.01, z + 0.16, 'SteelGrayDark')
                b.k.tijolo(x0, s.y + s.h - 0.24, z - 0.03, x1, s.y + s.h - 0.06, z + 0.03, 'MetalPlateDark')
                b.k.tijolo(x0, s.y + s.h - 0.29, z - 0.14, x1, s.y + s.h - 0.24, z + 0.14, 'SteelGrayDark')
    o.depois.append(faz)


def de_pe(o, c):
    casa = dict(fundo=1.9)
    s = {}

    def sala(nome, *m, **q): s[nome] = c.sala(nome, *m, **q)
    sala('prensa', -10.5, -3.0, -8.5, 8.5, terreo, 4.1, piso='laje', parede='ad_cal', cobre=0, **casa)
    sala('vestibulo', -2.6, 0.6, 5.9, 8.5, terreo, 3.4, piso='xadrez_nobre', parede='nogueira', cobre=0.7, **casa)
    sala('escada', -2.6, 0.6, -8.5, 5.5, terreo, 3.6, piso='tabua', parede='nogueira', vigas='x', **casa)
    sala('loja', 1.0, 10.5, 1.0, 8.5, terreo, 3.6, piso='xadrez_nobre', parede='vinho', vigas='z', **casa)
    sala('degustacao', 1.0, 10.5, -8.5, 0.6, terreo, 3.6, piso='nogueira', parede='vinho', vigas='z', **casa)
    sala('patamar', -3.4, 1.4, 9.02, 11.2, terreo, ceu=True, piso='laje', fundo=1.6)
    sala('doca', -13.6, -11.02, -3.0, 3.0, terreo, ceu=True, piso='laje', fundo=1.6)
    for q in ('patamar', 'doca'): c.parapeito(s[q], 0.95, 0.3)
    c.escada('fora', 'patamar', -1.0, 13.0, 's', 2.4, guarda='pedra')
    c.escada('fora', 'doca', -12.3, 4.8, 's', 1.9, guarda='pedra')
    c.porta('vestibulo', 'patamar', 'n', -1.0, 1.4, 2.5)
    c.porta('vestibulo', 'escada', 's', -1.0, 1.4, 2.5)
    c.porta('prensa', 'doca', 'o', 0.0, 2.2, 2.7)
    c.abre('escada', 'prensa', 'o', 3.4, 2.0, 2.8)
    c.abre('escada', 'loja', 'l', 3.4, 2.0, 2.8)
    c.abre('loja', 'degustacao', 's', 7.4, 2.4, 2.8)
    for x in (3.4, 7.8): c.janela('loja', 'n', x, 2.0, 1.7, 0.85, tipo='janela_arco')
    c.janela('loja', 'l', 2.6, 1.6, 1.7, 0.85, tipo='janela_arco')
    for x in (3.2, 8.4): c.janela('degustacao', 's', x, 1.9, 1.8, 0.8, tipo='janela_arco')
    c.janela('degustacao', 'l', -1.2, 1.6, 1.8, 0.8, tipo='janela_arco')
    for z in (-6.0, 6.0): c.janela('prensa', 'o', z, 1.8, 1.8, 1.2, tipo='janela_arco')
    for x in (-5.2,): c.janela('prensa', 'n', x, 1.9, 1.8, 1.2, tipo='janela_arco')
    c.janela('prensa', 's', -6.75, 2.4, 1.8, 1.2, tipo='janela_arco')
    c.janela('escada', 's', -1.0, 1.4, 1.6, 1.1, tipo='janela_arco')
    c.vazio(10.45, 11.05, 4.7, 7.3, terreo, terreo + 2.8, s['loja'])
    c.soco(-10.5, 10.5, -8.5, 8.5, -0.5, 1.0, sai=0.05)
    c.telhado(-10.5, 10.5, -8.5, 8.5, 5.3, 6.4, 'x', 'ardosia_escura', 0.95, tesouras=2.6)
    return s


def de_baixo(o, c, s):
    def sala(nome, *m, **q): s[nome] = c.sala(nome, *m, **q)
    sala('pe_da_escada', -2.6, 0.6, -8.5, 0.9, fundo_, 5.5, piso='laje', parede='castelo', teto='PlankDark')
    sala('barris', -19.0, -3.1, -4.2, 3.2, fundo_, 4.2, piso='laje', parede='tijolo', teto='Brick')
    sala('arsenal', -10.6, -3.1, -12.6, -4.9, fundo_, 3.4, piso='nav_piso', parede='ad_cal', teto='Concrete')
    sala('estacao', -19.0, -11.3, -13.0, -4.9, fundo_, 3.6, piso='laje', parede='tijolo', teto='Brick')
    sala('tunel', -16.7, -13.3, -25.5, -13.7, fundo_, 3.2, piso='batido', parede='rocha_lisa', teto='CavernRockDark')
    sala('rotulos', -19.0, -9.2, 4.1, 12.0, fundo_, 3.5, piso='tabua', parede='ad_cal', teto='PlankDark', vigas='z')
    sala('contagem', -8.5, 2.6, 4.1, 12.0, fundo_, 3.5, piso='nogueira', parede='vinho', teto='PlasterCream', vigas='z')
    sala('antecofre', 3.3, 13.4, 4.1, 12.0, fundo_, 3.7, piso='xadrez_nobre', parede='nav_cofre', teto='SteelGrayLight')
    sala('cofre', 3.6, 13.2, -6.6, 2.4, fundo_, 3.5, piso='nav_aco', parede='ad_chapa', teto='SteelGrayLight')
    c.escada('pe_da_escada', 'escada', -1.87, -2.25, 's', 1.45, 'U', 'pedra', 'e', 'madeira')
    c.abre('pe_da_escada', 'barris', 'o', -0.75, 1.6, 2.5)
    c.porta('barris', 'arsenal', 's', -6.9, 1.4, 2.5, folha='ferro')
    c.abre('barris', 'estacao', 's', -17.0, 2.8, 2.5)
    c.porta('arsenal', 'estacao', 'o', -10.6, 1.4, 2.5, folha='ferro')
    c.abre('estacao', 'tunel', 's', -15.0, 2.8, 2.8, tipo='vao')
    c.porta('barris', 'rotulos', 'n', -14.0, 1.6, 2.5)
    c.porta('barris', 'contagem', 'n', -5.0, 1.5, 2.5)
    c.porta('rotulos', 'contagem', 'l', 9.0, 1.4, 2.5)
    c.porta('contagem', 'antecofre', 'l', 8.0, 1.8, 2.6, folha='ferro')
    c.vazio(-16.7, -13.3, -26.05, -25.45, fundo_, fundo_ + 3.2, s['tunel'])
    aro_do_cofre(o, c, s)
    blindagem(o, s['antecofre'], dict(s=((cofreX - 1.78, cofreX + 1.78),), o=((8.0 - 1.15, 8.0 + 1.15),), canos='nl'), ((3.34, 0.055, 'CopperWorn'), (3.14, 0.04, 'HullRed')), (5.0, 7.1, 9.9, 11.4))
    blindagem(o, s['cofre'], dict(n=((cofreX - 1.78, cofreX + 1.78),)), (), (-5.4, -1.2, 1.6))
    abobada(o, s['barris'], 'x', 2.62, (-15.3, -9.7, -3.6), sem_pilar=((-3.6, 1), (-3.6, -1)))
    abobada(o, s['estacao'], 'z', 2.3, (-8.9,), sem_pilar=((-8.9, 1),))
    escava(o, s['tunel'], (1.2, 1.1), 0.5, 0.14, 0.12, 0.8, tons=pedra_fria, brita_=0.7, bocas=False)


def trilho(o, s, x, z0, z1):
    n = round((z1 - z0) / 2)
    for i in range(n): s.poe('trilho_reto', x, z0 + 1 + i * 2, 0, livre='trilho corrido, modulo encostado no outro')
    lastro(o, s, x, x, z0, z1, 1.9)


def quadros_do_tunel(o, s, x0, x1, zs):
    def faz():
        b = bloco(s.bloco)
        with b.frame(s.c.x, s.c.y0, s.c.z, s.c.yaw):
            for i, z in enumerate(zs): quadro(b, (x0, z), (x1, z), s.y, s.h, 0.14, 0.24, False, i + 1, 0.34)
    o.depois.append(faz)


def movel_de_cima(o, s):
    prensa, vest, esc, loja, deg = (s[q] for q in ('prensa', 'vestibulo', 'escada', 'loja', 'degustacao'))
    prensa.poe('tc_prensa', -6.7, -4.4, 0)
    prensa.encosta('tc_barris', 'l', -5.4)
    prensa.encosta('ic_barril_tonel', 'n', -8.9)
    prensa.encosta('caixa_carga', 'l', 6.4)
    prensa.canto('pilha_lenha', 'so', 'o')
    prensa.encosta('sacos_pilha', 's', -4.2)
    prensa.encosta('caixa_carga', 'o', 3.9)
    prensa.encosta('caixa_carga', 'o', -2.6)
    prensa.encosta('carrinho_carga', 'o', 2.6)
    for z in (-1.3, 4.4): prensa.viga_lustre('est_lustre_roda', -6.7, z, 3.3, eixo='x')
    vest.encosta('banco', 'l', 7.2)
    vest.encosta('tu_cabide', 'l', 7.2, 0.7)
    vest.teto('luminaria_globo', -1.0, 7.2)
    esc.encosta('relogio_pe', 'l', 0.6)
    esc.encosta('quadro_dourado', 'o', 0.2, 1.3, semente=1)
    esc.teto('luminaria_globo', -1.0, 3.4)
    esc.teto('luminaria_globo', -1.0, -0.6)
    esc.poe('tapete_corredor', -1.0, 2.6)
    for u in (3.05, 5.15): loja.encosta('tc_garrafeira', 's', u, semente=round(u))
    balc = [loja.poe('com_balcao', 2.75, 5.95 + q * 2.0, 90) for q in (0, )]
    reg = o.sobre(balc[0], 'com_registradora', -0.45, 0.0, 180)
    o.sobre(balc[0], 'garrafas', 0.55, 0.0)
    loja.encosta('com_garrafeira', 'o', 6.6)
    loja.poe('tc_champanhe', 5.7, 7.7, 180, semente=0)
    loja.poe('tc_mesa_barril', 6.4, 4.8, 20)
    loja.poe('com_tapete', 6.4, 4.8, 0, semente=1)
    for x in (4.2, 8.4): loja.teto('luminaria_globo', x, 4.8)
    deg.lareira('l', -5.0, 13.2, 'lareira_nobre')
    deg.poe('com_tapete_grande', 5.4, -4.6, 0, semente=0)
    mesa = deg.poe('mesa_longa', 5.2, -5.0, 0)
    for x in (-1.2, 0, 1.2):
        deg.poe('cadeira_alta', 5.2 + x, -4.1, 180)
        deg.poe('cadeira_alta', 5.2 + x, -5.9, 0)
        o.sobre(mesa, 'garrafas', x, 0.0, semente=round(x * 2))
    deg.poe('tc_mesa_barril', 2.4, -1.4, 0, semente=1)
    deg.encosta('tc_garrafeira', 'o', -3.7, semente=2)
    deg.encosta('com_garrafeira', 'o', -6.5)
    deg.encosta('quadro_grande', 'n', 3.9, 1.3)
    deg.poe('sofa_veludo', 7.9, -2.3, 180)
    deg.encosta('gramofone', 'l', 0.0)
    deg.encosta('quadro_dourado', 's', 5.8, 1.3, semente=0)
    for x in (4.0, 6.4): deg.teto('com_pendente', x, -5.0)
    deg.teto('luminaria_globo', 7.4, -1.2)


def movel_de_baixo(o, s):
    pe, barris, ars, est, tun, rot, cont, ante, cofre = (s[q] for q in ('pe_da_escada', 'barris', 'arsenal', 'estacao', 'tunel', 'rotulos', 'contagem', 'antecofre', 'cofre'))
    pe.encosta('lz_lampiao', 'n', -1.0, 2.3)
    pe.encosta('lz_lampiao', 'l', -0.6, 2.3)
    for i, u in enumerate((-17.25, -11.5, -7.9)): barris.encosta('tc_barris', 'n', u, semente=i)
    barris.encosta('tc_barris', 's', -12.0, semente=1)
    barris.poe('ic_barril_tonel', -4.4, -2.9, 0)
    barris.poe('tc_mesa_barril', -10.6, -0.5, 0)
    for x in (-16.8, -12.5, -8.2, -4.6): barris.teto('lampada_porao', x, -0.5, livre='pendurada na coroa da abobada')
    ars.encosta('nav_cofre_armas', 'l', -8.6)
    ars.encosta('armario_armas', 'l', -6.4)
    ars.encosta('armario_armas', 'l', -10.7)
    ars.encosta('nav_obuses', 's', -9.3)
    ars.encosta('caixas_militares', 's', -7.3)
    ars.encosta('caixas_militares', 's', -5.8, semente=1)
    m = ars.poe('mesa_taverna', -7.2, -8.8, 90)
    o.sobre(m, 'tc_violino', -0.35, 0.0, 0)
    o.sobre(m, 'caixa_municao', 0.6, 0.12, 20)
    ars.encosta('alvo', 'o', -6.0)
    for x, z in ((-7.2, -8.8), (-7.2, -11.0)): ars.teto('civ_luminaria', x, z)
    trilho(o, est, -15.0, -13.0, -7.0)
    est.poe('tc_vagonete', -15.0, -9.4, 0, 0.13, livre='roda em cima do trilho')
    est.encosta('pesca_muamba', 'o', -11.4)
    est.encosta('pesca_muamba', 'o', -7.6, semente=1)
    est.poe('caixa_carga', -12.4, -6.2, 0)
    est.poe('caixa_carga', -12.45, -7.4, 8)
    est.encosta('tc_champanhe', 'l', -12.4)
    for z in (-6.8, -11.2): est.teto('lampada_porao', -15.0, z, livre='pendurada na coroa da abobada')
    trilho(o, tun, -15.0, -25.5, -13.7)
    gambiarra(o, tun, [(-15.0, -15.4), (-15.0, -19.6), (-15.0, -24.0)], 0.55)
    quadros_do_tunel(o, tun, -16.7, -13.3, (-17.4, -21.6, -25.2))
    rot.encosta('tc_prelo', 'n', -16.6)
    rot.encosta('com_estante_livros', 'n', -11.0)
    rot.encosta('tc_mesa_rotulos', 'n', -13.6)
    rot.poe('tc_mesa_rotulos', -14.0, 7.6, 0)
    rot.poe('cadeira_simples', -14.4, 8.7, 180)
    rot.encosta('tc_garrafeira', 'o', 8.4, semente=0)
    rot.encosta('tc_champanhe', 'o', 6.4, semente=1)
    rot.encosta('estante_aco', 'l', 6.2)
    rot.encosta('quadro_avisos', 's', -11.2, 0.95)
    rot.encosta('tc_barris', 's', -17.0, semente=2)
    for x in (-16.6, -12.0): rot.teto('com_pendente', x, 8.0)
    mesa = cont.poe('tc_mesa_dinheiro', -4.6, 8.4, 0)
    cont.poe('cadeira_escritorio', -5.2, 9.7, 180)
    cont.poe('cadeira_escritorio', -4.0, 9.7, 180)
    cont.poe('tc_mesa_dinheiro', -0.4, 8.4, 0, semente=1)
    cont.poe('cadeira_escritorio', -0.4, 9.7, 180)
    cont.encosta('tc_palete_dinheiro', 's', -0.9, semente=1)
    cont.encosta('tc_palete_dinheiro', 's', 0.8, semente=0)
    cont.canto('cofre_pequeno', 'no', 'n')
    cont.encosta('estante_aco', 'n', -5.2)
    cont.encosta('mapa_parede', 'n', -2.2, 1.0)
    cont.encosta('quadro_negro', 'n', 0.8, 0.95)
    for x in (-4.6, -0.4): cont.teto('civ_luminaria', x, 8.6)
    m = ante.poe('mesa_nogueira', 11.3, 9.3, 180)
    ante.poe('cadeira_escritorio', 11.3, 10.5, 180)
    ante.encosta('poltrona_capitone', 'n', 5.4, semente=1)
    ante.encosta('busto_marmore', 'l', 5.2)
    ante.encosta('armario_armas', 'l', 7.6)
    ante.encosta('quadro_grande', 'n', 5.6, 1.45, semente=1)
    ante.encosta('quadro_dourado', 'n', 8.4, 1.3, semente=1)
    ante.canto('cofre_pequeno', 'nl', 'n')
    ante.poe('com_tapete_grande', 7.6, 8.4, 0, semente=0)
    for x in (5.6, 11.2): ante.teto('civ_luminaria', x, 8.0)
    for u in (-5.5, -3.45, 0.9): cofre.encosta('tc_gavetas', 'o', u - 0.05, semente=round(abs(u)))
    for u in (-5.5, -3.45, 0.9): cofre.encosta('tc_gavetas', 'l', u - 0.05, semente=round(abs(u)) + 1)
    cofre.poe('tc_ouro', 7.0, -2.6, 0)
    cofre.poe('tc_ouro', 9.8, -2.6, 0)
    cofre.encosta('tc_palete_dinheiro', 's', 6.0, semente=0)
    cofre.encosta('tc_palete_dinheiro', 's', 10.8, semente=1)
    cofre.encosta('tc_quadros', 's', 8.4)
    for x, z in ((6.4, 0.2), (10.4, 0.2), (8.4, -4.0)): cofre.teto('civ_luminaria', x, z)


def riqueza(o, s):
    o.caixa(s['cofre'], 'cofre_ouro', 4.4, -1.35, 90)
    o.caixa(s['cofre'], 'cofre_armas', 12.4, -1.35, -90)
    for x, z in ((6.0, -4.0), (10.8, -4.0), (8.4, -1.4), (7.0, -1.4), (9.8, -1.4), (5.6, 1.2), (11.2, 1.2), (8.4, -3.4)): s['cofre'].saque(x, z, 'Gold')
    o.caixa(s['arsenal'], 'arsenal', -9.9, -8.4, 90)
    for x, z in ((-8.6, -7.0), (-5.6, -7.6), (-8.6, -11.0)): s['arsenal'].saque(x, z, 'Armory')
    o.caixa(s['estacao'], 'militar', -18.3, -9.5, 90)
    o.caixa(s['contagem'], 'familia', 2.0, 10.6, -90)
    for sala, x, z, tag in (('loja', 8.6, 6.6, 'Kitchen'), ('loja', 4.6, 2.2, 'Kitchen'), ('degustacao', 8.4, -7.4, 'Kitchen'), ('degustacao', 3.0, -7.4, 'Living'), ('prensa', -9.4, 1.4, 'Tools'), ('prensa', -4.4, 0.4, 'Tools'), ('barris', -14.0, 0.6, 'Kitchen'), ('barris', -9.0, -2.4, 'Kitchen'), ('rotulos', -11.0, 6.6, 'Tools'), ('contagem', -7.0, 6.4, 'Gold'), ('contagem', 1.6, 6.2, 'Gold'), ('contagem', -2.4, 10.4, 'Gold'), ('antecofre', 8.9, 11.2, 'Police'), ('estacao', -16.8, -12.2, 'Tools')): s[sala].saque(x, z, tag)
    posto = lambda sala, x, z, yaw, quem, coleira: s[sala].posto(x, z, yaw, quem, coleira)
    posto('loja', 7.6, 3.2, -60, 'capanga', 12)
    posto('prensa', -5.0, 1.6, -90, 'capanga_serrada', 13)
    posto('barris', -12.2, 0.9, 90, 'capanga_serrada', 14)
    posto('rotulos', -11.6, 9.8, 180, 'capanga', 12)
    posto('contagem', -2.4, 7.0, 180, 'capanga', 12)
    posto('antecofre', 5.6, 6.0, -90, 'capanga_pesado', 11)
    posto('antecofre', 9.2, 6.4, -120, 'capanga', 11)
    posto('estacao', -12.6, -9.6, 180, 'capanga', 13)
    o.ponto(s['antecofre'], 'gancho', 'cofre', cofreX, fundo_, 4.1, 0, raioCofre, 1.7, 2.7)
    o.ponto(s['estacao'], 'gancho', 'pacote', -13.4, fundo_, -11.0, 0)
    for nome in ('contagem', 'antecofre', 'cofre', 'arsenal', 'rotulos'):
        x0, x1, z0, z1 = s[nome].caixa
        o.ponto(s[nome], 'gancho', 'sala_proibida', (x0 + x1) / 2, fundo_, (z0 + z1) / 2, 0, (x1 - x0) / 2, (z1 - z0) / 2)


def letreiros(o, s):
    def faz():
        b = bloco('letreiros')
        with b.frame(5.6, 4.42, 9.0):
            b.d.tijolo(-1.9, 0.0, 0.0, 1.9, 0.62, 0.07, 'WoodDark')
            b.d.tijolo(-1.84, 0.05, 0.07, 1.84, 0.57, 0.085, 'TimberRedDark')
            escrita(b, 'ADEGA BELLACORTE', 0, 0.31, 0.092, 0, 0.3, 'Gold', placa=(3.6, 0.5))
        with b.frame(cofreX, fundo_ + 3.03, 4.1):
            b.d.tijolo(-1.2, 0.0, 0.0, 1.2, 0.36, 0.05, 'AgedGoldDark')
            b.d.tijolo(-1.16, 0.04, 0.05, 1.16, 0.32, 0.062, 'DeepBlack')
            escrita(b, 'SÓ FAMÍLIA', 0, 0.18, 0.069, 0, 0.2, 'AgedGold', placa=(2.2, 0.27))
    o.depois.append(faz)


def motiva(o):
    for q in o.itens:
        if q.livre is True: q.livre = 'lampada pendurada no cabo da gambiarra, presa no teto de pedra'


def por_fora(o, c, s):
    o.poe('tu_lenha', -7.2, -9.48, 180)
    o.poe('pilha_lenha', 5.8, -9.36, 180)
    o.poe('tu_barril', 8.6, -9.5)
    o.poe('tu_barril', 2.2, 9.5)
    o.poe('tu_barril', 3.1, 9.7, 30)
    o.poe('tu_treno', -14.6, -3.9, 20)
    o.poe('caixa_carga', -11.7, -3.9, 4)
    for x, y, z, yaw in ((-2.35, terreo + 2.0, 9.0, 0), (0.35, terreo + 2.0, 9.0, 0), (-11.0, terreo + 2.2, 1.9, -90), (-11.0, terreo + 2.2, -1.9, -90)): o.poe('lz_lampiao', x, z, yaw, y)

    def faz():
        b = bloco('madeirame')
        for s_ in (-1, 1):
            x = s_ * 11.1
            por = lambda z, y: (x, y, z)
            sobe = lambda z: 5.3 + 6.4 * (1 - abs(z) / 8.5) - 0.34
            viga(b.k, por(-8.9, 5.02), por(8.9, 5.02), 0.2, 0.3, 'WoodDark')
            viga(b.k, por(-4.3, 8.0), por(4.3, 8.0), 0.18, 0.26, 'WoodDark')
            for z in (0.0, -4.3, 4.3): viga(b.k, por(z, 5.1), por(z, 11.56 if z == 0 else sobe(z)), 0.18, 0.24, 'WoodDark', (0, 0, 1))
            for l in (-1, 1):
                viga(b.k, por(l * 0.1, 5.2), por(l * 4.25, 7.95), 0.16, 0.2, 'WoodDark')
                viga(b.k, por(l * 4.35, 7.0), por(l * 6.4, 5.15), 0.16, 0.2, 'WoodDark')
            y, z = 9.5, 0.0
            b.k.tube((x + s_ * 0.06, y, z), (x + s_ * 0.16, y, z), 0.62, 0.58, 20, 'PlankDark')
            b.k.tube((x + s_ * 0.16, y, z), (x + s_ * 0.19, y, z), 0.5, 0.48, 20, 'PlankLight')
            for q, (u, v) in enumerate(((-0.2, 0.16), (0, 0.16), (0.2, 0.16), (-0.1, 0.0), (0.1, 0.0), (0, -0.16))): b.k.tube((x + s_ * 0.18, y + v, z + u), (x + s_ * 0.25, y + v, z + u), 0.1, 0.06, 10, 'TimberRed')
        for x in np.arange(-9.0, 9.1, 3.0):
            for l in (-1, 1): viga(b.k, (x, 3.6, l * 9.0), (x, 4.24, l * 9.36), 0.16, 0.2, 'WoodDark')
        for x, l in ((-10.7, 1), (10.7, 1), (-10.7, -1), (10.7, -1)):
            b.k.path([(x, 4.84, l * 9.5), (x, 4.4, l * 9.44), (x, 3.9, l * 9.14), (x, 0.3, l * 9.14), (x, 0.02, l * 9.3)], 0.065, 8, 'CopperWorn', (True, True), False)
            for y in (1.2, 3.3): b.k.tijolo(x - 0.09, y, l * 9.1 - 0.1, x + 0.09, y + 0.06, l * 9.1 + 0.14, 'SteelGrayDark')
        for q, (pts, larg, alto) in enumerate(((((4.3, 9.3), (7.0, 9.42), (10.4, 9.3)), 0.9, 0.34), (((-10.4, 9.32), (-7.4, 9.45), (-3.9, 9.34)), 0.95, 0.38), (((-5.6, -9.36), (-2.0, -9.5), (1.6, -9.42), (4.6, -9.34)), 1.0, 0.4), (((11.36, 3.9), (11.5, 0.6), (11.4, -3.6)), 0.95, 0.36), (((-11.36, -5.4), (-11.5, -7.0), (-11.34, -8.8)), 0.9, 0.34))): lombada(bloco('neve_pe'), [(x, 0.0, z) for x, z in pts], larg, alto, 30 + q, fundo=0.1, treme=0.45, abas=0.12)
        xl, yl = -6.75, 11.2
        for a in (-1, 1):
            for e in (-1, 1): b.k.tijolo(xl + a * 0.85 - 0.11, yl - 0.9, e * 0.85 - 0.11, xl + a * 0.85 + 0.11, yl + 1.93, e * 0.85 + 0.11, 'WoodDark')
        for g in range(4):
            with b.frame(xl, 0, 0, g * 90):
                b.k.tijolo(-0.78, yl - 0.9, 0.74, 0.78, yl + 0.5, 0.9, 'PlankDark')
                b.k.tijolo(-0.78, yl + 1.5, 0.74, 0.78, yl + 1.7, 0.92, 'WoodDark')
                for q in range(5): b.k.pol([(-0.76, yl + 0.56 + q * 0.19, 0.9), (0.76, yl + 0.56 + q * 0.19, 0.9), (0.76, yl + 0.72 + q * 0.19, 0.74), (-0.76, yl + 0.72 + q * 0.19, 0.74)], 'PlankDark'), b.k.pol([(-0.76, yl + 0.53 + q * 0.19, 0.9), (-0.76, yl + 0.69 + q * 0.19, 0.74), (0.76, yl + 0.69 + q * 0.19, 0.74), (0.76, yl + 0.53 + q * 0.19, 0.9)], 'WoodDark')
        b.k.tijolo(xl - 0.72, yl - 0.8, -0.72, xl + 0.72, yl + 1.5, 0.72, 'RootDark')
        piramide(b, xl - 0.95, xl + 0.95, -0.95, 0.95, yl + 1.7, 1.5, 'escama', 0.35, 0.0, 3, True, None)
        b.k.tijolo(xl - 1.05, yl - 1.1, -1.05, xl + 1.05, yl - 0.78, 1.05, 'WoodDark')
        b.k.tijolo(10.82, terreo, 4.5, 11.02, terreo + 2.98, 4.7, 'WoodDark')
        b.k.tijolo(10.82, terreo, 7.3, 11.02, terreo + 2.98, 7.5, 'WoodDark')
        b.k.tijolo(10.82, terreo + 2.8, 4.7, 11.02, terreo + 2.98, 7.3, 'WoodDark')
        for z0, z1, y0, y1 in ((4.5, 4.7, 0, 2.98), (7.3, 7.5, 0, 2.98), (4.7, 7.3, 2.8, 2.98)): b.k.tijolo(10.42, terreo + y0, z0, 10.5, terreo + y1, z1, 'WoodDark')
    o.depois.append(faz)


furosDaCasa = ((-11.0, 11.0, -9.0, 9.0), (-3.4, 1.4, 9.0, 11.2), (-13.6, -11.0, -3.0, 3.0))


def mansao_adega():
    o = Obra('mansao_adega', 'TUNDRA/')
    o.alcance = 46
    c = o.corpo('adega', 0, 0, 0, fora=[(3.3, 'castelo'), (None, 'tabua_escura')], te=0.5)
    s = de_pe(o, c)
    de_baixo(o, c, s)
    cova_das_salas(o, c)
    o.ponto(None, 'seco', 'adega', -3, -14, -7, 0, 44, 20, 48)
    confere_tampa(o, furosDaCasa)
    tampa_de_terra(o, furosDaCasa)
    movel_de_cima(o, s)
    movel_de_baixo(o, s)
    riqueza(o, s)
    letreiros(o, s)
    por_fora(o, c, s)
    sitio(o, 'nivelado')
    y = fundo_
    o.vistas += [('chegada', (9.0, 1.7, 24.0), (-1.0, 3.6, 4.0)), ('lado', (-24.0, 1.7, 14.0), (-4.0, 4.0, 0.0)), ('porta_cofre', (6.0, y + 1.7, 10.6), (8.4, y + 1.2, 3.4), 17), ('cofre_dentro', (8.4, y + 1.7, 2.0), (8.4, y + 1.0, -6.0), 15), ('barris_longe', (-3.8, y + 1.7, 1.0), (-18.0, y + 1.6, -1.0), 15), ('tunel_fim', (-15.0, y + 1.7, -14.0), (-15.0, y + 1.4, -26.0), 16)]
    motiva(o)
    neva(o, degelo=0.0, menos=[(-1.0, 10.9, 1.25), (-1.0, 12.4, 1.9), (-12.3, 0.0, 2.6), (-12.3, 4.2, 1.5), (-6.75, 0.0, 0.9)])
    o.termina()


def mansao_tunel():
    o = Obra('mansao_tunel', 'TUNDRA/')
    o.alcance = 44
    frente_ = 18.2
    morro = Morro(1.2, 6.9, 13.3, 5.7, frente_ - 0.985, 2.5, 0.75, 4)
    c = o.corpo('tunel', 0, 0, 0, fora='rocha_lisa', te=1.0)
    op = dict(piso='batido', parede='rocha_lisa', teto='CavernRockDark')
    s = {}

    def sala(nome, *m, **q): s[nome] = c.sala(nome, *m, **dict(op, **q))
    sala('trecho', -3.7, -0.3, -29.0, -13.2, fundo_, 3.2)
    sala('desvio', -4.6, 5.4, -12.2, -1.6, fundo_, 4.0)
    sala('rampa', -0.6, 3.0, -0.6, 10.6, fundo_, 8.0, cobre=0.6, chega=(1.2, 0.3))
    sala('boca', -1.6, 4.0, 11.6, frente_ - 2.0, 0.06, 3.7, cobre=0.6)
    c.abre('trecho', 'desvio', 'n', -2.0, 2.6, 2.7, tipo='vao')
    c.abre('desvio', 'rampa', 'n', 1.2, 2.4, 2.7, tipo='vao')
    c.abre('rampa', 'boca', 'n', 1.2, 2.8, 2.78, y=0.06 - fundo_, tipo='vao')
    c.abre('boca', 'fora', 'n', 1.2, 3.8, 3.35, tipo='vao')
    c.vazio(-3.7, -0.3, -30.05, -28.95, fundo_, fundo_ + 3.2, s['trecho'])
    comum = dict(tons=pedra_fria, solo=('BasaltDark', 'SlateDark'))
    escava(o, s['trecho'], (1.2, 1.1), 0.5, 0.14, 0.12, 0.8, brita_=0.6, **comum)
    escava(o, s['desvio'], (1.8, 1.4), 1.0, 0.2, 0.16, 0.8, brita_=0.4, **comum)
    escava(o, s['rampa'], (1.3, 2.2), 0.7, 0.14, 0.12, 0.8, brita_=0.2, sobe=8.0, **comum)
    escava(o, s['boca'], (1.6, 1.2), 0.9, 0.2, 0.15, 0.75, brita_=0.4, **comum)
    nivel = ladeira(o, s['rampa'], 'z', 9.6, 1.0, -0.6, 3.0, 0.06, fundo_, 2, solo=('BasaltDark', 'SlateDark'), raizes=99)
    c.solido(-0.6, 3.0, 9.6, 10.6, fundo_, 0.06, 'BasaltDark')
    cova_das_salas(o, c)
    o.ponto(None, 'seco', 'tunel', 0, -14, -6, 0, 26, 20, 52)
    morro.confere(o)
    confere_tampa(o, (), morro)
    tampa_de_terra(o, (), morro)
    morro.desenha(o)
    face = morro.frente
    topo = lambda x: morro.altura(x, face)
    largo = next(x for x in np.arange(3, 24, 0.1) if topo(x) < 0.15)
    esquerdo = next(x for x in np.arange(-1, -24, -0.1) if topo(x) < 0.15)
    velha = OFICINA_gruta.PeleDaFachada.cor
    nevada = lambda pele, meio, n, rng: 'Snow' if velha(pele, meio, n, rng) == 'MossRock' else 'RockMid' if manchado(meio, pele.semente) > 0.1 else 'RockDark'
    o.depois.append(lambda: setattr(OFICINA_gruta.PeleDaFachada, 'cor', nevada))
    paredao(o, float(esquerdo), float(largo), face, topo, (((-0.7, 3.1), (0.06, 3.41)),), 5, tons=pedra_fria)
    o.depois.append(lambda: setattr(OFICINA_gruta.PeleDaFachada, 'cor', velha))

    def saia():
        b = bloco('encosta_da_boca')
        volta = []
        for q in range(49):
            ang = math.radians(-100 + 200 * q / 48)
            px, pz = morro.beira(1.2 + math.sin(ang) * 60, 6.9 + math.cos(ang) * 60)
            if pz > face + 0.3: px, pz = 1.2 + (px - 1.2) * (face + 0.3 - 6.9) / (pz - 6.9), face + 0.3
            volta.append((px, pz))
        aneis_ = []
        for longe_, y in ((-0.5, -0.1), (1.6, -0.34), (4.5, -2.2), (9.0, -6.5)):
            anel = []
            for px, pz in volta:
                d = math.hypot(px - 1.2, pz - 6.9)
                anel.append(Vector((px + (px - 1.2) / d * longe_, y, pz + (pz - 6.9) / d * longe_)))
            aneis_.append(anel)
        for dentro_a, fora_a in zip(aneis_, aneis_[1:]):
            for q in range(48):
                p = [dentro_a[q], fora_a[q], fora_a[q + 1], dentro_a[q + 1]]
                b.t.quad(*(p if (p[1] - p[0]).cross(p[2] - p[0]).y > 0 else p[::-1]), 'MeadowGrass')
    o.depois.append(saia)

    def costas():
        k, z = bloco('paredao').k, face - 0.03
        xs = linhas([-0.7, 3.1], float(esquerdo), float(largo), 0.8)
        for a, d in zip(xs, xs[1:]):
            baixo = 3.41 if -0.7 < (a + d) / 2 < 3.1 else -0.6
            ta, td = max(baixo + 0.01, topo(a) - 0.28), max(baixo + 0.01, topo(d) - 0.28)
            k.quad((a, baixo, z), (a, ta, z), (d, td, z), (d, baixo, z), 'RockDark')
    o.depois.append(costas)
    trilho(o, s['trecho'], -2.0, -29.0, -13.2)
    trilho(o, s['desvio'], -2.0, -12.2, -4.2)
    d = s['desvio']
    d.poe('tc_vagonete', -2.0, -5.4, 0, 0.13, semente=1, livre='roda em cima do trilho')
    d.encosta('pesca_muamba', 'l', -9.6)
    d.encosta('caixa_carga', 'l', -7.4)
    d.encosta('barril', 'l', -4.0)
    m = d.poe('mesa_pequena', 1.6, -10.6, 0)
    o.sobre(m, 'com_radio', 0, 0)
    d.poe('cadeira', 2.6, -10.6, -90)
    d.poe('mato_catre', 3.9, -11.2 + 0.2, 90)
    gambiarra(o, s['trecho'], [(-2.0, -27.0), (-2.0, -22.0), (-2.0, -17.0)], 0.55)
    gambiarra(o, d, [(0.2, -10.0), (0.2, -4.0)], 0.7)
    quadros_do_tunel(o, s['trecho'], -3.7, -0.3, (-28.6, -24.4, -19.6, -14.6))
    s['boca'].poe('lampiao', 3.3, 12.6)
    s['rampa'].luz(1.2, 6.8, 3.0, 'TorchGlow', 11, 2.0)
    d.posto(1.6, -8.4, 0, 'capanga', 12)
    for sala_, x, z, tag in ((d, 3.6, -5.6, 'Tools'), (d, 0.4, -11.2, 'Camp'), (s['boca'], -0.8, 12.6, 'Camp')): sala_.saque(x, z, tag)
    o.caixa(d, 'militar', -3.8, -8.4, 90)

    def fora():
        b = bloco('pedras')
        for i, (x, z, r) in enumerate(((-3.3, 17.5, 1.3), (-4.9, 17.45, 1.15), (-6.4, 17.3, 1.0), (5.8, 17.5, 1.35), (7.4, 17.4, 1.1), (8.8, 17.2, 0.9), (-7.2, 14.4, 1.2), (9.4, 13.6, 1.3), (-2.8, 2.4, 1.1), (6.4, 1.8, 1.2), (1.8, -2.0, 0.9), (-9.6, 11.0, 0.9), (11.4, 9.4, 0.8), (-7.6, 5.0, 0.7))):
            y = min(morro.altura(x + a, z + e) if z + e < face else 0.0 for a in (-r, 0, r) for e in (-r, 0, r)) if z < 16.5 else 0.8 - r * 1.3
            pinta = b.k.tri
            b.k.tri = lambda p, q, w, cor, *m: pinta(p, q, w, 'Snow' if cor == 'MossRock' else cor, *m)
            penedo(b, (x, y + r * 0.3, z), (r * 1.3, r, r * 1.05), 300 + i, i * 35, ('RockMid',), 28, 0.5)
            del b.k.tri
        for i, (x, z, r, h) in enumerate(((-4.0, 18.3, 1.3, 0.5), (6.4, 18.3, 1.4, 0.55), (-7.6, 17.8, 1.1, 0.4), (9.4, 17.4, 1.0, 0.35))): monte_neve(b, x, 0, z, r, h, i + 3, 1.4, i * 40)
        beira = [(x_ * 0.25 - 0.3, 3.44 + 0.02 * (x_ % 3), face + 0.42) for x_ in range(13)]
        pingentes(bloco('verde_gelo'), beira[1], beira[-2], 0.42, 3.0)
    o.depois.append(fora)
    sitio(o, 'nivelado')
    y = fundo_
    o.vistas += [('boca', (4.6, 1.7, 27.0), (1.0, 1.8, 16.0)), ('morro', (-16.0, 5.0, 24.0), (1.0, 1.5, 8.0)), ('rampa_sobe', (1.2, y + 1.7, 0.0), (1.2, 0.8, 11.0), 15), ('emenda', (-2.0, y + 1.7, -14.0), (-2.0, y + 1.4, -30.0), 16)]
    motiva(o)
    o.termina()


def cofre_porta():
    o = Obra('cofre_porta', 'TUNDRA/')

    def faz():
        b = bloco('porta')
        r, cx_, cy, n = 1.44, -1.68, meioCofre, 48
        corta = lambda v: max(v, 0.05)
        volta = [(math.sin(math.tau * i / n), math.cos(math.tau * i / n)) for i in range(n)]
        perfil = [(0.0, 0.0, 'SteelGrayLight'), (1.16, 0.0, 'SteelGrayLight'), (1.2, 0.03, 'Brass'), (1.3, 0.03, 'MetalPlate'), (1.33, 0.06, 'MetalPlate'), (1.33, 0.2, 'SteelGrayDark'), (r, 0.22, 'SteelGrayLight'), (r, 0.42, 'SteelGrayLight'), (1.38, 0.46, 'Brass'), (1.24, 0.46, 'SteelGrayDark'), (1.2, 0.43, 'MetalPlate'), (0.62, 0.43, 'Brass'), (0.58, 0.47, 'SteelGrayDark'), (0.0, 0.47, 'SteelGrayDark')]
        for (r0, z0, cor), (r1, z1, _) in zip(perfil, perfil[1:]):
            for i in range(n):
                (a, e), (d, f) = volta[i], volta[(i + 1) % n]
                q = [Vector((cx_ + u * g, corta(cy + v * g), z)) for u, v, g, z in ((a, e, r0, z0), (d, f, r0, z0), (d, f, r1, z1), (a, e, r1, z1))]
                q = [p for k, p in enumerate(q) if (p - q[k - 1]).length > 1e-4]
                if len(q) < 3: continue
                m = (q[1] - q[0]).cross(q[2] - q[0])
                if m.length < 1e-7: continue
                fora = Vector(((a + d) * (z1 - z0), (e + f) * (z1 - z0), -2 * (r1 - r0)))
                b.k.pol(q if m.dot(fora) > 0 else q[::-1], cor)
        for i in range(12):
            a = math.tau * (i + 0.5) / 12
            u, v = math.sin(a), math.cos(a)
            if cy + v * 1.3 < 0.15: continue
            b.k.tube((cx_ + u * 1.3, cy + v * 1.3, 0.13), (cx_ + u * 1.47, cy + v * 1.47, 0.13), 0.052, 0.045, 10, 'Brass')
            b.k.tube((cx_ + u * 0.92, cy + v * 0.92, 0.43), (cx_ + u * 0.92, cy + v * 0.92, 0.475), 0.05, 0.036, 8, 'Brass', (False, True))
        for a in (20, 90, 160, 200, 270, 340):
            u, v = math.sin(math.radians(a)), math.cos(math.radians(a))
            b.k.tube((cx_ + u * 0.6, cy + v * 0.6, 0.485), (cx_ + u * 1.2, cy + v * 1.2, 0.485), 0.035, None, 8, 'SteelGrayLight')
        b.k.tube((-0.28, cy + 0.75, 0.3), (0.0, cy + 0.75, 0.3), 0.13, 0.1, 10, 'SteelGrayDark')
        b.k.tube((-0.28, cy - 0.75, 0.3), (0.0, cy - 0.75, 0.3), 0.13, 0.1, 10, 'SteelGrayDark')
        b.k.tube((0, 0.02, 0.3), (0, 2.5, 0.3), 0.13, None, 14, 'MetalPlate')
        for v in (0.3, 0.62, 1.68, 2.0): b.k.tube((0, v, 0.3), (0, v + 0.05, 0.3), 0.155, None, 14, 'Brass')
        b.k.tube((0, 2.5, 0.3), (0, 2.6, 0.3), 0.13, 0.06, 14, 'Brass')
        for q in range(8):
            a0, a1 = math.tau * q / 8, math.tau * (q + 1) / 8
            b.casco([(cx_ + math.sin(a) * g, max(0.05, cy + math.cos(a) * g), z) for a in (a0, a1) for g in (0.0, r) for z in (0.02, 0.46)])
        b.solido(-0.32, 0.05, 0.16, 0.13, 2.55, 0.44)
    o.depois.append(faz)

    o.termina()


def cofre_volante():
    o = Obra('cofre_volante', 'TUNDRA/')

    def faz():
        b = bloco('volante')
        b.k.tube((0, 0, -0.02), (0, 0, 0.1), 0.2, 0.17, 20, 'SteelGrayLight')
        b.k.tube((0, 0, 0.1), (0, 0, 0.26), 0.07, None, 14, 'Brass')
        b.k.tube((0, 0, 0.26), (0, 0, 0.3), 0.09, 0.05, 14, 'Brass')
        n = 28
        volta = [Vector((math.sin(math.tau * i / n) * 0.44, math.cos(math.tau * i / n) * 0.44, 0.22)) for i in range(n)]
        for i in range(n):
            a, d = volta[i], volta[(i + 1) % n]
            b.k.tube(a - (d - a) * 0.06, d + (d - a) * 0.06, 0.03, None, 8, 'Brass', (False, False))
        for i in range(5):
            u, v = math.sin(math.tau * i / 5), math.cos(math.tau * i / 5)
            b.k.tube((u * 0.05, v * 0.05, 0.2), (u * 0.43, v * 0.43, 0.22), 0.024, None, 8, 'Brass')
            b.k.tube((u * 0.44, v * 0.44, 0.22), (u * 0.6, v * 0.6, 0.22), 0.026, 0.034, 8, 'WoodDark')
    o.depois.append(faz)
    o.termina()


if __name__ == '__main__':
    for nome in args():
        if nome in ('mansao_adega', 'mansao_tunel', 'cofre_porta', 'cofre_volante'): globals()[nome]()
