from OFICINA_corpo import estilos, pisos, cor_piso, borda_piso, cores_guarda, estilo
from ABISMO_base import ruido
from OFICINA_acervo_tundra_neve import solta
import math, random
from mathutils import Vector

__all__ = ['estilosDoFrio']


class Livres:
    def __init__(self, livre, y0, y1, passo=0.16):
        n = max(1, round((y1 - y0) / passo))
        self.linhas = [(y0 + (y1 - y0) * i / n, y0 + (y1 - y0) * (i + 1) / n) for i in range(n)]
        self.vagos = [livre(a + 0.002, c - 0.002) for a, c in self.linhas]

    def prumo(self, u0, u1):
        saida = []
        for (a, c), vagos in zip(self.linhas, self.vagos):
            if not any(p - 0.004 <= u0 and u1 <= q + 0.004 for p, q in vagos): continue
            if saida and abs(saida[-1][1] - a) < 1e-6: saida[-1][1] = c
            else: saida.append([a, c])
        return [q for q in saida if q[1] - q[0] > 0.05]


def vivas(lugar, u0, u1, y):
    corpo, x, z, yaw, fora, livre = lugar
    return corpo.quinas_vivas(x, z, yaw, u0, u1, y) if fora and not corpo.polar else (False, False)


def desenha_tora(k, u0, u1, y0, y1, livre, e, rng, lugar):
    n = max(1, round((y1 - y0) / e.get('tora', 0.27)))
    h, tons = (y1 - y0) / n, e['toras']
    R, eixo = h / 2, round(abs(math.sin(math.radians(lugar[3]))))
    for j in range(n):
        lo, m = y0 + h * j, y0 + h * (j + 0.5)
        cor = tons[int((ruido(j * 1.7, u0 * 0.31, lugar[1] + lugar[2]) + 0.5) * 997) % len(tons)]
        cheios = lugar[5](lo + 0.03, lo + h - 0.03)
        for a, c in livre(lo + 0.03, lo + h - 0.03):
            if c - a < 0.06: continue
            ev, dv = vivas(lugar, a, c, m)
            a_, c_ = a - (R * 0.62 if ev else 0), c + (R * 0.62 if dv else 0)
            perfil = [(m - math.cos(math.pi * i / 4) * R, math.sin(math.pi * i / 4) * R * 0.78) for i in range(5)]
            verts = [(a_, v, z) for v, z in perfil] + [(c_, v, z) for v, z in perfil]
            solta(k, k.m, verts, [(i, i + 5, i + 6, i + 1) for i in range(4)] , cor)
            solta(k, k.m, verts, [(4, 3, 2, 1, 0), (5, 6, 7, 8, 9)], 'LogEnd', liso=False)
            if (j + eixo) % 2: continue
            for viva, u, s in ((ev, a, -1), (dv, c, 1)):
                if not viva: continue
                comp, r = 0.27 + 0.05 * math.sin(j * 2.3 + u), R * 0.97
                anel = lambda t, f: [(u + s * t, m + math.sin(math.tau * (i + 0.5) / 8) * r * f, -R * 0.42 + math.cos(math.tau * (i + 0.5) / 8) * r * f) for i in range(8)]
                verts = anel(-0.05, 1) + anel(comp - 0.02, 1) + anel(comp, 0.86)
                lados = [(q * 8 + i, q * 8 + (i + 1) % 8, q * 8 + 8 + (i + 1) % 8, q * 8 + 8 + i) for q in range(2) for i in range(8)]
                solta(k, k.m, verts, lados + [tuple(range(8)), tuple(range(16, 24))], lambda q: 'LogEnd' if min(q) >= 16 else cor, True)


def desenha_tabuado(k, u0, u1, y0, y1, livre, e, rng, lugar):
    v = Livres(livre, y0, y1)
    n = max(1, round((u1 - u0) / e.get('passo', 0.3)))
    w = (u1 - u0) / n
    for i in range(n):
        a, c, cor = u0 + w * i, u0 + w * (i + 1), rng.choice(e['tabuas'])
        for lo, hi in v.prumo(a + 0.01, c - 0.01): k.quad((a + 0.004, lo, 0.012), (c - 0.004, lo, 0.012), (c - 0.004, hi, 0.012), (a + 0.004, hi, 0.012), cor)
        if i == 0: continue
        for lo, hi in v.prumo(a - 0.03, a + 0.03): k.tijolo(a - 0.028, lo, 0, a + 0.028, hi, 0.034, e['mata'], sem='t')
    ev, dv = vivas(lugar, u0, u1, (y0 + y1) / 2)
    for viva, u, s in ((ev, u0, -1), (dv, u1, 1)):
        if viva:
            p, q = sorted((u + s * 0.05, u - s * 0.13))
            for lo, hi in v.prumo(*sorted((u - s * 0.02, u - s * 0.12))): k.tijolo(p, lo, 0, q, hi, 0.05, e['quina_cor'])


def oitao_tabuado(k, L, h, m, e, rng, f):
    n = max(1, round(L / e.get('passo', 0.3)))
    topo = lambda u: h * max(0.0, 1 - abs(u) / (L / 2)) - 0.01
    for i in range(n):
        a, c, cor = -L / 2 + L * i / n + 0.004, -L / 2 + L * (i + 1) / n - 0.004, rng.choice(e['tabuas'])
        if f and a < f['c'] + f['w'] / 2 + 0.16 and c > f['c'] - f['w'] / 2 - 0.16: continue
        pts = [(a, 0.0), (c, 0.0), (c, topo(c)), *([(0.0, topo(0.0))] if a < 0 < c else []), (a, topo(a))]
        pts = [(u, max(0.0, v), m + 0.012) for u, v in pts]
        pts = [q for j, q in enumerate(pts) if math.dist(q, pts[j - 1]) > 0.004]
        if len(pts) > 2: k.pol(pts, cor)
        if i and topo(a) > 0.08: k.tijolo(a - 0.032, 0, m, a + 0.024, min(topo(a - 0.032), topo(a + 0.024)), m + 0.034, e['mata'], sem='t')


def oitao_tora(k, L, h, m, e, rng, f):
    n = max(1, round(h / e.get('tora', 0.27)))
    d = h / n
    for j in range(n):
        meio = d * (j + 0.5)
        lado = L / 2 * (1 - (meio + d * 0.3) / h)
        if lado < 0.1: continue
        trechos = [(-lado, lado)]
        if f and f['lo'] - 0.16 < meio < f['hi'] + 0.16: trechos = [(-lado, f['c'] - f['w'] / 2 - 0.16), (f['c'] + f['w'] / 2 + 0.16, lado)]
        cor = rng.choice(e['toras'])
        for a, c in trechos:
            if c - a < 0.1: continue
            perfil = [(meio - math.cos(math.pi * i / 4) * d / 2, m + math.sin(math.pi * i / 4) * d * 0.39) for i in range(5)]
            verts = [(a, v, z) for v, z in perfil] + [(c, v, z) for v, z in perfil]
            solta(k, k.m, verts, [(i, i + 5, i + 6, i + 1) for i in range(4)], cor)
            solta(k, k.m, verts, [(4, 3, 2, 1, 0), (5, 6, 7, 8, 9)], 'LogEnd', liso=False)


def vagas(livre, v0, v1, larg, folga=0.0):
    for a, c in livre(v0, v1):
        a, c = a + folga, c - folga
        if c - a < 0.22: continue
        n = max(1, round((c - a) / larg))
        for i in range(n): yield a + (c - a) * i / n, a + (c - a) * (i + 1) / n


def regua(k, livre, v0, v1, sai, cor, ch=0.012):
    for a, c in livre(v0, v1):
        if c - a < 0.04: continue
        k.quad((a, v0, 0), (c, v0, 0), (c, v0 + ch, sai), (a, v0 + ch, sai), cor)
        k.quad((a, v0 + ch, sai), (c, v0 + ch, sai), (c, v1 - ch, sai), (a, v1 - ch, sai), cor)
        k.quad((a, v1 - ch, sai), (c, v1 - ch, sai), (c, v1, 0), (a, v1, 0), cor)
        k.pol([(a, v0, 0), (a, v0 + ch, sai), (a, v1 - ch, sai), (a, v1, 0)], cor)
        k.pol([(c, v1, 0), (c, v1 - ch, sai), (c, v0 + ch, sai), (c, v0, 0)], cor)


def lambril(k, u0, u1, y0, topo, livre, e, larg=0.86):
    regua(k, livre, y0, y0 + 0.2, 0.036, e['pe'])
    for a, c in vagas(livre, y0 + 0.2, topo, larg):
        k.almofada(a + 0.08, c - 0.08, y0 + 0.28, topo - 0.09, 0, 0.03, 0.035, 1, e['almofada'])
        k.tijolo(a - 0.012, y0 + 0.2, 0, a + 0.012, topo, 0.02, e['pe'], sem='tbc')


def desenha_nogueira(k, u0, u1, y0, y1, livre, e, rng, lugar):
    meio = y0 + (1.05 if y1 - y0 > 2.2 else (y1 - y0) * 0.45)
    lambril(k, u0, u1, y0, meio, livre, e)
    regua(k, livre, meio, meio + 0.1, 0.055, e['pe'])
    for a, c in vagas(livre, meio + 0.12, y1 - 0.24, 0.86):
        k.almofada(a + 0.08, c - 0.08, meio + 0.2, y1 - 0.34, 0, 0.032, 0.045, 1, e['almofada'])
        k.tijolo(a - 0.012, meio + 0.1, 0, a + 0.012, y1 - 0.24, 0.02, e['pe'], sem='tbc')
    regua(k, livre, y1 - 0.24, y1 - 0.02, 0.07, e['pe'], 0.05)
    regua(k, livre, y1 - 0.29, y1 - 0.255, 0.03, 'AgedGold', 0.008)


def desenha_vinho(k, u0, u1, y0, y1, livre, e, rng, lugar):
    if e['base'] == e['baixo'][0]: return lambril(k, u0, u1, y0, y1, livre, e)
    meio = y0
    regua(k, livre, meio, meio + 0.1, 0.055, e['pe'])
    regua(k, livre, meio + 0.13, meio + 0.16, 0.014, 'AgedGold', 0.004)
    passo, z = 0.52, 0.007
    n, m = max(1, round((u1 - u0) / passo)), max(1, int((y1 - meio - 0.62) / (passo * 0.62)))
    for j in range(m):
        v = meio + 0.4 + j * passo * 0.62
        vagos = livre(v - 0.16, v + 0.16)
        for i in range(n):
            u = u0 + (i + (0.25 if j % 2 else 0.75)) * (u1 - u0) / n
            if not any(a + 0.12 < u < c - 0.12 for a, c in vagos): continue
            k.pol([(u, v - 0.15, z), (u + 0.045, v - 0.03, z), (u, v + 0.15, z), (u - 0.045, v - 0.03, z)], e['flor'])
            for s in (-1, 1):
                q = [(u + s * 0.05, v - 0.075, z), (u + s * 0.115, v + 0.005, z), (u + s * 0.095, v + 0.09, z), (u + s * 0.055, v + 0.0, z)]
                k.pol(q if s > 0 else q[::-1], e['flor'])
    regua(k, livre, y1 - 0.24, y1 - 0.02, 0.07, e['pe'], 0.05)
    regua(k, livre, y1 - 0.29, y1 - 0.255, 0.03, 'AgedGold', 0.008)


def desenha_marmore(k, u0, u1, y0, y1, livre, e, rng, lugar):
    regua(k, livre, y0, y0 + 0.26, 0.04, e['pe'], 0.02)
    regua(k, livre, y0 + 0.27, y0 + 0.295, 0.02, 'AgedGold', 0.005)
    n = max(1, round((y1 - y0 - 0.5) / 1.3))
    h = (y1 - y0 - 0.5) / n
    for j in range(n):
        v0, v1 = y0 + 0.3 + h * j, y0 + 0.3 + h * (j + 1)
        for a, c in vagas(livre, v0, v1, 1.5):
            k.almofada(a + 0.008, c - 0.008, v0 + 0.008, v1 - 0.008, 0, 0.02, 0.012, 1, rng.choice(e['tons']))
            if c - a < 0.5 or rng.random() < 0.35: continue
            u0_, lado, n_ = rng.uniform(a + 0.12, c - 0.12), rng.choice((-1, 1)), 9
            fase, sobe = rng.uniform(0, 6), rng.uniform(0.45, 0.8) * (v1 - v0)
            base_ = rng.uniform(v0 + 0.05, v1 - 0.05 - sobe)
            pts = [(u0_ + lado * (c - a) * 0.5 * i / n_ + 0.03 * math.sin(i * 0.8 + fase), base_ + sobe * i / n_, 0.0075 * math.sin(math.pi * (i + 0.15) / (n_ + 0.3))) for i in range(n_ + 1)]
            pts = [q for q in pts if a + 0.03 < q[0] < c - 0.03]
            for (ua, va, wa), (ub, vb, wb) in zip(pts, pts[1:]): k.quad((ua - wa, va, 0.027), (ua + wa, va, 0.027), (ub + wb, vb, 0.027), (ub - wb, vb, 0.027), e['veio'])
    regua(k, livre, y1 - 0.2, y1 - 0.02, 0.08, e['base'], 0.05)
    regua(k, livre, y1 - 0.235, y1 - 0.21, 0.025, 'AgedGold', 0.006)


def desenha_modulo(k, u0, u1, y0, y1, livre, e, rng, lugar):
    n = max(1, round((y1 - y0) / 1.25))
    h = (y1 - y0) / n
    for j in range(n):
        v0, v1 = y0 + h * j, y0 + h * (j + 1)
        for a, c in vagas(livre, v0, v1, 1.25):
            k.almofada(a + 0.024, c - 0.024, v0 + 0.024, v1 - 0.024, 0, 0.022, 0.02, 1, e['base'])
            if a > u0 + 0.05: k.quad((a - 0.014, v0, 0.006), (a + 0.014, v0, 0.006), (a + 0.014, v1, 0.006), (a - 0.014, v1, 0.006), 'SteelGrayDark')
            if j: k.quad((a, v0 - 0.014, 0.0065), (c, v0 - 0.014, 0.0065), (c, v0 + 0.014, 0.0065), (a, v0 + 0.014, 0.0065), 'SteelGrayDark')
            for s, t in ((0, 0), (0, 1), (1, 0), (1, 1)):
                p, q = a + 0.09 + (c - a - 0.18) * s, v0 + 0.09 + (h - 0.18) * t
                k.pol([(p + math.cos(math.tau * i / 6) * 0.018, q + math.sin(math.tau * i / 6) * 0.018, 0.028) for i in range(6)], 'SteelGrayDark')
    ev, dv = vivas(lugar, u0, u1, (y0 + y1) / 2)
    for viva, u, s in ((ev, u0, -1), (dv, u1, 1)):
        if viva:
            p, q = sorted((u + s * 0.05, u - s * 0.1))
            for lo, hi in Livres(livre, y0, y1).prumo(*sorted((u, u - s * 0.1))): k.tijolo(p, lo, 0, q, hi, 0.05, e['quina_cor'], sem='t')


def cobre_escama(b, p, fora, e, rng):
    L, H = (p[1] - p[0]).length, ((p[3] + p[2]) / 2 - (p[0] + p[1]) / 2).length
    m = max(1, round(H / 0.4))
    ponto = lambda uu, vv, z: p[0].lerp(p[1], uu).lerp(p[3].lerp(p[2], uu), vv) + fora * z
    for r in range(m):
        v0, v1 = r / m, min(1.0, (r + 1.12) / m)
        larg = (ponto(1, v0, 0) - ponto(0, v0, 0)).length
        n = max(1, round(larg / 0.46))
        for i in range(n + r % 2):
            a, c = max(0.0, (i - 0.5 * (r % 2)) / n), min(1.0, (i + 1 - 0.5 * (r % 2)) / n)
            if (c - a) * larg < 0.1: continue
            g, cor, z = 0.006 / larg, rng.choice(e['tons'] if rng.random() > 0.1 else e['raros']), rng.uniform(0.04, 0.056)
            q = [(a + g, v0 + 0.3 / m), ((a * 3 + c) / 4, v0 + 0.06 / m), ((a + c * 3) / 4, v0 + 0.06 / m), (c - g, v0 + 0.3 / m)]
            pe, topo = [ponto(u, v, z) for u, v in q], [ponto(c - g, v1, 0.014), ponto(a + g, v1, 0.014)]
            b.d.pol(pe + topo, cor)
            for w in range(3): b.d.quad(ponto(*q[w], 0.0), ponto(*q[w + 1], 0.0), pe[w + 1], pe[w], e['topo'])


def cobre_grama(b, p, fora, e, rng):
    L, H = (p[1] - p[0]).length, ((p[3] + p[2]) / 2 - (p[0] + p[1]) / 2).length
    ponto = lambda uu, vv, z: p[0].lerp(p[1], uu).lerp(p[3].lerp(p[2], uu), vv) + fora * z
    nu, nv = max(2, round(L / 0.9)), max(2, round(H / 0.8))
    verts = [ponto(i / nu, j / nv, (0.0 if i in (0, nu) else 0.05) + 0.1 * max(0.0, ruido(i * 0.9 + p[0].x, j * 0.8 + p[0].z, 2.2) + 0.3)) if 0 < j < nv else ponto(i / nu, j / nv, 0.05) for j in range(nv + 1) for i in range(nu + 1)]
    faces = [(j * (nu + 1) + i, j * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i) for j in range(nv) for i in range(nu)]
    solta(b.d, b.mat, verts, faces, lambda q: e['tons'][(q[0] * 7 + q[0] // 5) % len(e['tons'])])
    b.k.tube(ponto(0.002, 0, -0.04) - (p[3] - p[0]).normalized() * 0.05, ponto(0.998, 0, -0.04) - (p[2] - p[1]).normalized() * 0.05, 0.1, None, 8, 'BarkDark')
    for _ in range(int(L * H * 1.3)):
        u, v = rng.uniform(0.02, 0.98), rng.uniform(0.03, 0.99) ** 0.9
        q, cor = ponto(u, v, 0.02), rng.choice(('FrozenGrass', 'HayDark', 'TundraMoss', 'DryBush'))
        for s in range(3):
            a = rng.uniform(0, math.tau)
            d, lado = Vector((math.cos(a), 0, math.sin(a))), Vector((-math.sin(a), 0, math.cos(a))) * rng.uniform(0.03, 0.05)
            pts = [q - lado, q + lado, q + d * rng.uniform(0.05, 0.16) + Vector((0, rng.uniform(0.2, 0.38), 0))]
            b.d.pol(pts, cor)
            b.d.pol(pts[::-1], cor)


madeira = dict(topo='WoodDark', moldura='WoodDark', vao='WoodDark', fiada=0.3, pedra=(1.0, 2.0), tinta=0.0, relevo=0.0, alto=0.02, raros=('WoodDark',))
estilosDoFrio = {
    'tora': dict(madeira, base='BarkLight', tons=('LogLight',), toras=('LogLight', 'BarkLight', 'LogLight'), desenho=desenha_tora, oitao=oitao_tora, folga_vao=0.14, moldura='WoodDark'),
    'tora_escura': dict(madeira, base='RootDark', tons=('RoofShingle',), toras=('RoofShingle', 'RoofShingleDark', 'WoodDark'), desenho=desenha_tora, oitao=oitao_tora, folga_vao=0.14, moldura='LogLight')}
for nome, base, tabuas, mata, quina in (('vermelha', 'TimberRedDark', ('TimberRed', 'TimberRed', 'HullRed'), 'TimberRed', 'PlasterWhite'), ('amarela', 'PlasterOchre', ('PlasterOchre',), 'PlasterOchre', 'PlasterWhite'), ('branca', 'PlasterWhite', ('PlasterWhite',), 'PlasterWhite', 'WoodDark'), ('azul', 'RoofBlue', ('RoofBlue', 'RoofBlue', 'BossReserved05'), 'RoofBlue', 'PlasterWhite'), ('verde', 'PaintGreen', ('PaintGreen', 'PaintGreen', 'RoofGreen'), 'PaintGreen', 'PlasterWhite'), ('escura', 'RootDark', ('RoofShingleDark', 'WoodDark', 'RoofShingleDark'), 'RootDark', 'WoodDark')):
    estilosDoFrio['tabua_' + nome] = dict(madeira, base=base, tons=tabuas, tabuas=tabuas, mata=mata, quina_cor=quina, moldura=quina, desenho=desenha_tabuado, oitao=oitao_tabuado, folga_vao=0.13)
estilosDoFrio['pedra_neve'] = dict(estilos['castelo'], verga_neve=True)
estilosDoFrio['pedra_escura_neve'] = dict(estilos['fundacao'], verga_neve=True)
nobre = dict(topo='WoodDark', moldura='WoodDark', vao='WoodDark', fiada=0.5, pedra=(1.0, 2.0), tinta=0.0, relevo=0.0, alto=0.02, raros=('WoodDark',), pe='CharLeatherDark', almofada='DesertVarnish', folga_vao=0.2)
estilosDoFrio['nogueira'] = dict(nobre, base='CharLeatherDark', tons=('DesertVarnish',), desenho=desenha_nogueira)
estilosDoFrio['vinho'] = dict(nobre, base='BossReserved04', tons=('BossReserved04',), flor='Blood', desenho=desenha_vinho, baixo=('CharLeatherDark', 1.05))
estilosDoFrio['marmore'] = dict(nobre, base='CharLace', tons=('CharLace', 'EyeWhite', 'CharLace'), veio='WinterShade', pe='CharStrap', moldura='AgedGold', vao='CharLace', topo='CharLace', desenho=desenha_marmore)
estilosDoFrio['marmore_negro'] = dict(estilosDoFrio['marmore'], base='CharStrap', tons=('CharStrap', 'EyeBlack', 'CharStrap'), veio='AgedGoldDark', pe='EyeBlack', vao='CharStrap', topo='CharStrap')
rede = dict(topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark', fiada=1.2, pedra=(1.0, 2.0), tinta=0.0, relevo=0.0, alto=0.02, raros=('Airliner',), desenho=desenha_modulo, folga_vao=0.2, quina_cor='SteelGrayDark')
estilosDoFrio['modulo_laranja'] = dict(rede, base='AirlinerOrange', tons=('AirlinerOrange',), placa='AirlinerOrange')
estilosDoFrio['modulo_branco'] = dict(rede, base='Airliner', tons=('Airliner',), placa='Airliner')
estilosDoFrio['modulo_faixa'] = dict(rede, base='Airliner', tons=('Airliner',), placa='Airliner', baixo=('AirlinerOrange', 1.2))
estilosDoFrio['escama'] = dict(estilos['telha_madeira'], base='RoofShingleDark', tons=('RoofShingle', 'RoofShingleDark', 'WoodDark', 'RoofShingle'), raros=('DeadWood', 'BarkGray'), topo='RootDark', cobre=cobre_escama, cume='RootDark')
estilosDoFrio['escama_vermelha'] = dict(estilosDoFrio['escama'], base='TimberRedDark', tons=('TimberRed', 'TimberRedDark', 'HullRed'), raros=('RoofShingleDark',), topo='TimberRedDark', cume='TimberRedDark')
estilosDoFrio['grama'] = dict(estilos['palha'], base='TundraMoss', tons=('TundraMoss', 'FrozenGrass', 'TundraMoss', 'MossRock'), raros=('DryBush',), topo='RootDark', cobre=cobre_grama, cume='TundraMoss')
estilos.update(estilosDoFrio)
pisos.update({
    'xadrez_nobre': dict(lado=(0.8, 0.8), xadrez=('CharLace', 'CharStrap'), falta=0.0),
    'nogueira': dict(lado=(2.2, 0.2), tons=('WoodDark', 'RoofShingleDark', 'WoodDark'), chance=1.0),
    'vinil_rede': dict(lado=(1.2, 1.2), xadrez=('WinterShade', 'Airliner'), falta=0.0)})
cor_piso.update({'xadrez_nobre': 'CharLace', 'nogueira': 'RootDark', 'vinil_rede': 'WinterShade'})
borda_piso.update({'xadrez_nobre': 'CharStrap', 'nogueira': 'RootDark', 'vinil_rede': 'AirlinerOrange'})
cores_guarda['tora'] = ('BarkLight', 'LogLight')
cores_guarda['nobre'] = ('WoodDark', 'AgedGold')
