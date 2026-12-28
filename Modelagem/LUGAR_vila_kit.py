from OFICINA import *
from OFICINA_acervo_vila_kit import cortina, cx, fofo, latao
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


@peca('poste_varal', 0.44, 0.44, 4.7, solido=[(-0.14, 0, -0.14, 0.14, 4.7, 0.14)])
def poste_varal(b):
    k = b.k
    k.tijolo(-0.22, -0.3, -0.22, 0.22, 0.24, 0.22, 'CastleStoneDark')
    k.tijolo(-0.09, 0.24, -0.09, 0.09, 4.62, 0.09, 'WoodDark')
    k.tijolo(-0.14, 4.5, -0.14, 0.14, 4.68, 0.14, 'PlankDark')


def lanterninha(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        b.d.tube((0, -0.16, 0), (0, 0, 0), 0.012, sides=4, color='MetalDark')
        b.d.tube((0, -0.24, 0), (0, -0.14, 0), 0.15, 0.03, 6, 'MetalDark')
        b.g.tube((0, -0.46, 0), (0, -0.24, 0), 0.085, 0.1, 6, 'TorchGlow')
        b.d.tube((0, -0.5, 0), (0, -0.46, 0), 0.12, sides=6, color='MetalDark')


def varal_de_luz(o, a, c, cai=0.55, passo=2.2, alto=4.55, luzes=True):
    def faz():
        b = bloco('varais')
        p, q = Vector((a[0], alto, a[1])), Vector((c[0], alto, c[1]))
        L = (q - p).length
        ponto = lambda t: p.lerp(q, t) - Vector((0, math.sin(math.pi * t) * cai, 0))
        b.d.path([ponto(i / 10) for i in range(11)], 0.022, 4, 'Rope', (False, False), True)
        n = max(1, round(L / passo))
        for i in range(n):
            v = ponto((i + 0.5) / n)
            lanterninha(b, *v, i * 40)
        v = ponto(0.5)
        if luzes: spot('luz', v.x, v.y - 0.5, v.z, 0, (8.0, 1.3, 1.5), 'TorchGlow')
    o.depois.append(faz)


def lanterna_fora(o, x, z, yaw, y=1.95, nome='lanterna_parede'): o.poe(nome, x, z, yaw, y=y, alcance=8.0, forca=2.0)


com_cortina = ('quarto', 'sala', 'salao', 'sobrado', 'sotao', 'jantar', 'biblioteca', 'morada', 'atelie', 'guarnicao')
panos = (('CastleBanner', 'AgedGold'), ('ClothNavy', 'AgedGold'), ('ClothGreen', 'PlasterCream'), ('ClothBrown', 'AgedGold'), ('CastleRoof', 'PlasterCream'), ('ClothOlive', 'AgedGold'))


def cortina_do_vao(b, w, lo, hi, sobra, pano, fita, barra):
    k, alto = b.m, hi + 0.17
    meia = w / 2 + sobra + 0.05
    k.torneia([(0.018, 0), (0.018, meia * 2)], latao, 8, (-meia, alto, 0.14), 'x')
    for l in (-1, 1):
        k.torneia([(0.018, 0), (0.042, 0.03), (0.036, 0.065), (0.008, 0.095)] if l > 0 else [(0.008, -0.095), (0.036, -0.065), (0.042, -0.03), (0.018, 0)], latao, 8, (l * meia, alto, 0.14), 'x')
        cx(k, l * (meia - 0.04), alto - 0.05, 0.07, 0.035, 0.1, 0.14, latao)
        x0, x1 = sorted((l * w * 0.41, l * (w / 2 + sobra)))
        y0 = lo - barra
        cortina(k, x0, x1, y0, alto - 0.004, 0.14, 0.028, 4, pano, 0.018, (0.42, 0.5, l * (x1 - x0) * 0.22))
        fofo(k, (x0 + x1) / 2 + l * (x1 - x0) * 0.22, y0 + (alto - y0) * 0.42 - 0.035, 0.13, (x1 - x0) * 0.56, 0.07, 0.11, fita, 0.2)


def folga_da_cortina(o, c, f, m, barra):
    s, w = c.salas[f['de']], f['w']
    u0, u1 = (s.caixa[0], s.caixa[1]) if f['lado'] in 'ns' else (s.caixa[2], s.caixa[3])
    u = f['frente'][0 if f['lado'] in 'ns' else 1]
    livre = min(u - w / 2 - u0, u1 - u - w / 2) - 0.12
    for g in c.furadas:
        if g is f or g['lado'] != f['lado'] or f['de'] not in (g['de'], g['para']) or g['hi'] < f['lo'] or g['lo'] > f['hi'] + 0.2: continue
        v = g['frente'][0 if f['lado'] in 'ns' else 1]
        if abs(v - u) > 0.01: livre = min(livre, (abs(v - u) - w / 2 - g['w'] / 2) / 2 - 0.1)
    if livre < 0.1 or s.y + s.h < f['hi'] + 0.3: return 0.0
    sobra = min(0.32, livre)
    for sinal in (-1, 1):
        pts = [m @ Vector((sinal * x, 0, -f['t'] / 2 - z)) for x in (w * 0.41, w / 2 + sobra + 0.08) for z in (0.02, 0.2)]
        x0, x1, z0, z1 = min(q.x for q in pts), max(q.x for q in pts), min(q.z for q in pts), max(q.z for q in pts)
        for q in o.itens:
            if q.sala is not s or q.p.onde == 'teto': continue
            a = q.p.caixa()
            if q.y + a[4] < f['lo'] - barra - 0.02 or q.y + a[1] > f['hi'] + 0.25: continue
            pol = o.planta(q.corpo, q.x, q.z, a[0], a[3], a[2], a[5], q.yaw)
            if min(p[0] for p in pol) < x1 and max(p[0] for p in pol) > x0 and min(p[1] for p in pol) < z1 and max(p[1] for p in pol) > z0: return 0.0
    return sobra


def acende_janelas(o):
    pano, fita = panos[sum(map(ord, o.nome)) % len(panos)]

    def faz():
        for c in o.corpos:
            for s in c.salas.values():
                b, prontas = bloco(s.bloco), []
                for f in c.furadas:
                    if f['de'] != s.nome or f['para'] != 'fora' or f['tipo'] not in ('janela', 'janela_arco', 'janela_reta'): continue
                    x, z, yaw = f['frente']
                    sorte = random.Random(round(x * 13 + z * 29 + f['lo'] * 7))
                    with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(x, 0, z, yaw):
                        if f['lo'] > 2.8 and sorte.random() < 0.6: b.g.pol([(u, v, 0.024) for u, v in reversed(caminho_vao(f))], 'TorchGlow')
                    if c.polar or not s.nome.startswith(com_cortina): continue
                    m = at(c.x, c.y0, c.z, c.yaw) @ at(x, 0, z, yaw)
                    prontas.append((f, next(((folga, barra) for barra in (0.26, 0.0) for folga in (folga_da_cortina(o, c, f, m, barra),) if folga > 0), None)))
                livres_ = [(f, q) for f, q in prontas if q is not None]
                if not livres_ or len(livres_) * 2 < len(prontas): continue
                curta = min(barra for _, (_, barra) in livres_)
                for f, (sobra, _) in livres_:
                    x, z, yaw = f['frente']
                    with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(x, 0, z, yaw), b.frame(0, 0, -f['t'] / 2, 180): cortina_do_vao(b, f['w'], f['lo'], f['hi'], sobra, pano, fita, curta)
    o.depois.append(faz)


pecas = {}
Corpo.acesas = 0.0


def casa(f):
    pecas[f.__name__] = f
    return f


def monta_pedida(padrao):
    quais = [a for a in args() if not a.startswith('-')] or [padrao]
    for q in quais: pecas[q]()
