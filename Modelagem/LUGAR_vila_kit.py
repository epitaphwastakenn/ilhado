from OFICINA import *
from ABISMO_obra import agua
from ABISMO_natureza import capim, cogumelos, hera, cristais

for nome_, base_, tons_ in (('reboco_rosa', 'PlasterPeach', ('PlasterPeach', 'AdobeLight')), ('reboco_azul', 'PlasterSky', ('PlasterSky', 'PlasterWhite')), ('reboco_verde', 'PlasterMint', ('PlasterMint', 'PlasterCream')), ('reboco_ocre', 'PlasterOchre', ('PlasterOchre', 'AdobeLight'))):
    estilos[nome_] = dict(estilos['reboco_creme'], base=base_, tons=tons_, vao=base_)


def rumo_de(x0, x1, z0, z1, lado):
    eixo, sinal = lados_ret[lado]
    parede, beira = {'n': (z0, z1), 's': (z1, z0), 'l': (x0, x1), 'o': (x1, x0)}[lado]
    fundo = abs(beira - parede)

    def cx(u0, u1, d0, d1, ya, yb):
        a, b = sorted((parede + sinal * d0, parede + sinal * d1))
        return (u0, u1, a, b, ya, yb) if eixo else (a, b, u0, u1, ya, yb)
    pt = lambda u, d, y: (u, y, parede + sinal * d) if eixo else (parede + sinal * d, y, u)
    return cx, pt, fundo, ((x0, x1) if eixo else (z0, z1))


def alpendre(c, x0, x1, z0, z1, lado, alto, baixo, telha='telha', pilares=(), piso=0.2, recuo=0.2, sai=0.4, cor='WoodDark', g=0.12):
    cx, pt, fundo, (u0, u1) = rumo_de(x0, x1, z0, z1, lado)
    a, b = u0 - 0.15, u1 + 0.15
    p = [pt(a, fundo + sai, baixo), pt(b, fundo + sai, baixo), pt(b, -0.12, alto), pt(a, -0.12, alto)]
    if lado in 'sl': p = [p[1], p[0], p[3], p[2]]

    def faz():
        with c.quadro(): agua(c.b, *p, telha, seed=len(c.telhados) + 11)
    c.telhados.append(faz)
    d = fundo - recuo
    topo = alto - (alto - baixo) * (d + 0.12) / (fundo + sai + 0.12) - 0.09
    c.solido(*cx(u0, u1, d - g, d + g, topo - 0.26, topo), cor)
    for u in pilares: c.solido(*cx(u - g, u + g, d - g, d + g, piso, topo - 0.26), cor)


def guarda(c, y, pts, tipo='madeira'):
    def faz():
        with c.quadro(): corrimao(c.b, [(x, y, z) for x, z in pts], tipo)
    c.telhados.append(faz)


def esteios(c, xs, zs, y0, y1, g=0.14, cor='WoodDark'):
    for x in xs:
        for z in zs: c.solido(x - g, x + g, z - g, z + g, y0, y1, cor)


def chamine(c, s, lado, u, ate, meia=0.42):
    x0, x1, z0, z1 = s.caixa
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado] + sinal * c.te
    faixa = sorted((borda - sinal * 0.05, borda + sinal * 0.6))
    for m, a, b, cor in ((meia, -1.4, ate, 'CastleStone'), (meia + 0.1, ate, ate + 0.22, 'CastleStoneDark')): c.solido(*((u - m, u + m, *faixa) if eixo else (*faixa, u - m, u + m)), a, b, cor, fora=True)
    v = sum(faixa) / 2
    c.obra.ponto(s, 'fumaca', '', u if eixo else v, ate + 0.25, v if eixo else u, 0, 0.45, 7)


def em_volta(s, q, lugares, nome='cadeira', folga=0.07):
    w, d, k = q.p.w, q.p.d, acervo[nome].d
    cs, sn = math.cos(math.radians(q.yaw)), math.sin(math.radians(q.yaw))
    for lugar in lugares:
        lado, desvio = lugar if isinstance(lugar, tuple) else (lugar, 0.0)
        u, v, g = {'f': (desvio, d / 2 + k / 2 + folga, 180), 't': (desvio, -d / 2 - k / 2 - folga, 0), 'd': (w / 2 + k / 2 + folga, desvio, -90), 'e': (-w / 2 - k / 2 - folga, desvio, 90)}[lado]
        x, z = q.x + u * cs + v * sn, q.z - u * sn + v * cs
        s.poe(nome, x, z, q.yaw + g)


def dorme(s, lado, u, mesa=1, casal=True, luz=True):
    nome = 'cama_casal' if casal else 'cama_solteiro'
    cama = s.encosta(nome, lado, u)
    lateral = {'n': -1, 's': 1, 'l': 1, 'o': -1}[lado]
    v = u + mesa * (acervo[nome].w / 2 + 0.29)
    criado = s.encosta('criado_mudo', lado, v)
    s.c.obra.sobre(criado, 'vela_mesa' if luz else 'pilha_livros')
    return cama


def posta(o, q, coisas):
    for nome, u, v, *g in coisas: o.sobre(q, nome, u, v, *g)


def jardim(o, x, z, r=0.7, n=7, semente=1): o.depois.append(lambda: capim(bloco('mato'), x, 0.0, z, r, n, semente))


def fungos(o, x, z, r=0.5, n=5, semente=1): o.depois.append(lambda: cogumelos(bloco('mato'), x, 0.0, z, r, n, 0.35, semente))


def cercado(o, pts, abre=()):
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, z1 - z0)
        n = max(1, int(L / 2.0 + 0.01))
        yaw = math.degrees(math.atan2(-(z1 - z0), x1 - x0))
        for i in range(n):
            k = (i + 0.5) * 2.0 / L
            o.poe('cerca', x0 + (x1 - x0) * k, z0 + (z1 - z0) * k, yaw)


pecas = {}


def casa(f):
    pecas[f.__name__] = f
    return f


def monta_pedida(padrao):
    quais = [a for a in args() if not a.startswith('-')] or [padrao]
    for q in quais: pecas[q]()
