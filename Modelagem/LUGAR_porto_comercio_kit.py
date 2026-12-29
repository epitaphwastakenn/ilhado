import OFICINA
from OFICINA import *
from OFICINA_mapas import *
from ABISMO_marcenaria import escrita
from ABISMO_obra import agua, oitao
from OFICINA_escada_cor import escada_cor
import OFICINA_acervo_cidade, OFICINA_acervo_cidade_comercio

for modulo_ in (OFICINA_acervo_cidade, OFICINA_acervo_cidade_comercio):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)


def pintura(nome, base, outro, moldura='PlasterWhite'): estilos[nome] = dict(estilos['reboco_creme'], base=base, tons=(base, outro), raros=('StoneDust', 'Concrete'), vao=base, moldura=moldura, topo='Concrete')


def azulejaria(nome, tons, moldura='PlasterWhite'): estilos[nome] = dict(estilos['azulejo'], base='LabWhite', tons=tons, raros=tons, fiada=0.3, pedra=(0.3, 0.32), tinta=0.55, relevo=0.0, moldura=moldura, topo='Marble', vao='LabWhite')


for dados_ in (('porto_rosa', 'PlasterPink', 'PlasterPeach'), ('porto_creme', 'PlasterCream', 'PlasterWhite'), ('porto_branco', 'PlasterWhite', 'PlasterCream'), ('porto_azul', 'PlasterSky', 'PlasterWhite', 'PlasterWhite'), ('porto_menta', 'PlasterMint', 'PlasterCream'), ('porto_ocre', 'PlasterOchre', 'PlasterCream'), ('porto_pessego', 'PlasterPeach', 'PlasterCream')): pintura(*dados_)
for nome_, cor_ in (('faixa_azul', 'ClothNavy'), ('faixa_mar', 'LabTeal'), ('faixa_verde', 'PaintGreen'), ('faixa_vinho', 'TimberRed')): pintura(nome_, cor_, cor_)
azulejaria('barra_azul', ('LabWhite', 'PlasterSky', 'LabWhite', 'LabTeal'))
azulejaria('barra_verde', ('LabWhite', 'PlasterMint', 'PaintGreen'))
azulejaria('barra_amarela', ('LabWhite', 'PlasterOchre', 'PlasterCream'))
azulejaria('barra_rosa', ('LabWhite', 'PlasterPink', 'PlasterWhite'))
azulejaria('parede_azulejo', ('LabWhite', 'Marble', 'PlasterSky'), 'SteelGrayLight')
estilos['tabua_azul'] = dict(estilos['tabua'], base='LabTeal', tons=('LabTeal', 'PlasterSky'), raros=('WoodLight',), moldura='PlasterWhite', topo='WoodDark', vao='LabTeal', fiada=0.3, tinta=0.5, relevo=0.25, alto=0.016)
pisos.update({
    'granilite': dict(lado=(1.8, 1.8), xadrez=('FloorTile', 'Marble')),
    'ladrilho': dict(lado=(1.25, 1.25), xadrez=('PlasterCream', 'LabTeal')),
    'ladrilho_vinho': dict(lado=(1.0, 1.0), xadrez=('PlasterCream', 'TimberRed')),
    'branco': dict(lado=(0.7, 0.7), xadrez=('LabWhite', 'PlasterSky')),
    'taco': dict(lado=(2.2, 0.38), tons=('PlankLight', 'WoodLight', 'PlankLight', 'PlankDark'), chance=1.0),
    'cimento_liso': dict(lado=(2.4, 2.4), tons=('Concrete',), chance=1.0),
    'cimento': dict(lado=(2.4, 2.4), tons=('Concrete', 'ConcreteDark', 'Concrete'), chance=0.6),
    'varanda': dict(lado=(1.3, 1.3), tons=('RoofTile', 'Clay', 'RoofTile'), chance=1.0)})
cor_piso.update(granilite='FloorTile', ladrilho='PlasterCream', ladrilho_vinho='PlasterCream', branco='LabWhite', taco='PlankLight', cimento='Concrete', cimento_liso='Concrete', varanda='Clay')
borda_piso.update(granilite='SteelGrayDark', ladrilho='LabTeal', ladrilho_vinho='TimberRed', branco='Marble', taco='WoodDark', cimento='ConcreteDark', cimento_liso='ConcreteDark', varanda='Clay')


estilos.setdefault('telha_barro', dict(estilos['telha'], tons=('RoofTile', 'RoofTileDark', 'RoofTile'), raros=('RoofRed',), topo='RoofTileDark', cume='RoofTileDark'))


def depois(c, faz):
    def roda():
        with c.quadro(): faz(c.b)
    c.telhados.append(roda)


def placa_plana(b, pts, y0, y1, cor, baixo=None, lado=None, solido=True, camada='k'):
    k = getattr(b, camada)
    pts = horario(pts)
    k.pol([(x, y1, z) for x, z in pts], cor)
    k.pol([(x, y0, z) for x, z in pts[::-1]], baixo or cor)
    for (x0, z0), (x1, z1) in zip(pts, pts[1:] + pts[:1]): k.quad((x0, y1, z0), (x0, y0, z0), (x1, y0, z1), (x1, y1, z1), lado or cor)
    if solido: b.casco([(x, y, z) for x, z in pts for y in (y0, y1)])


def pinta_portas(c, fora, dentro='PlasterWhite', servico='ferro', salas_servico=()):
    for q in c.aber:
        if not q['passagem']: continue
        for lado in ('cor', 'cor_dentro'): q.setdefault(lado, 'PlasterWhite')
        if q.get('folha') is not True: continue
        q['folha'] = servico if q['de'] in salas_servico or q['para'] in salas_servico else fora if q['para'] == 'fora' or c.salas[q['para']].ceu else dentro


def quarto_de_roda(b, x, z, r, a0, a1, y, laje, muro, piso, cor, t=0.18, n=7):
    p = lambda a, q: (x + math.sin(math.radians(a)) * q, z + math.cos(math.radians(a)) * q)
    for i in range(n):
        a, c = a0 + (a1 - a0) * i / n, a0 + (a1 - a0) * (i + 1) / n
        placa_plana(b, [(x, z), p(a, r), p(c, r)], y - laje, y, piso, 'PlasterWhite', cor)
        placa_plana(b, [p(a, r - t), p(a, r), p(c, r), p(c, r - t)], y - 0.001, y + muro, cor)


def letreiro(c, texto, x, y, z, yaw, w, h, base, tinta, sub=None, aceso=False, moldura='WoodDark', fundo=0.09, luz=True):
    def faz(b):
        with b.frame(x, y, z, yaw):
            b.k.tijolo(-w / 2, -h / 2, 0, w / 2, h / 2, fundo, base)
            for x0, y0, x1, y1 in ((-w / 2 - 0.05, h / 2, w / 2 + 0.05, h / 2 + 0.07), (-w / 2 - 0.05, -h / 2 - 0.07, w / 2 + 0.05, -h / 2), (-w / 2 - 0.05, -h / 2, -w / 2, h / 2), (w / 2, -h / 2, w / 2 + 0.05, h / 2)): b.k.tijolo(x0, y0, 0, x1, y1, fundo + 0.04, moldura)
            alto = h * (0.4 if sub else 0.56)
            escrita(b, texto, 0, h * 0.14 if sub else 0, fundo + 0.012, 0, alto, tinta, 'g' if aceso else 'k', w * 0.9)
            if sub: escrita(b, sub, 0, -h * 0.28, fundo + 0.012, 0, h * 0.19, tinta, 'k', w * 0.86)
            if not luz: return
            us = (-w * 0.32, w * 0.32) if w > 3 else (0,)
            for u in us: desenha(b, 'com_arandela', u, h / 2 + 0.05, 0, 0)
            b.marca('luz', 'TorchGlow', 0, h / 2 + 0.3, 2.6 if w > 3 else 1.8, 0, 9.5, 1.1, 1.5)
    depois(c, faz)


def toldo(c, x, y, z, yaw, w, fundo=1.25, queda=0.42, cores=('ClothRed', 'PlasterWhite'), braco=True, bracos=None):
    def faz(b):
        with b.frame(x, y, z, yaw):
            n = max(3, round(w / 0.42) | 1)
            for i in range(n):
                u0, u1, cor = -w / 2 + w * i / n, -w / 2 + w * (i + 1) / n, cores[i % len(cores)]
                topo = [(u0, 0, 0.02), (u0, -queda, fundo), (u1, -queda, fundo), (u1, 0, 0.02)]
                b.k.quad(*topo, cor)
                b.k.quad(*[(a, v - 0.03, d) for a, v, d in topo[::-1]], cor)
                m = (u0 + u1) / 2
                for s, dz in ((1, 0.0), (-1, -0.012)):
                    q = [(u0, -queda, fundo + dz), (u0, -queda - 0.17, fundo + dz), (m, -queda - 0.25, fundo + dz), (u1, -queda - 0.17, fundo + dz), (u1, -queda, fundo + dz)]
                    b.k.pol(q if s > 0 else q[::-1], cor)
            for u in (bracos or (0.05 - w / 2, w / 2 - 0.05)) if braco else ():
                b.d.tube((u, -queda - 0.5, -0.04), (u, -queda - 0.02, fundo - 0.04), 0.018, sides=8, color='MetalDark')
                b.d.quina(u - 0.035, -queda - 0.58, -0.02, u + 0.035, -queda - 0.42, 0.02, 'MetalDark')
    depois(c, faz)


def venezianas(c, cor, salas=None, menos=()):
    def faz(b):
        for f in c.furadas:
            if f['para'] != 'fora' or f['tipo'] != 'janela' or f['w'] > 1.75 or salas and f['de'] not in salas: continue
            x, z, yaw = f['frente']
            if (f['de'], f['lado']) in menos: continue
            with b.frame(x, 0, z, yaw):
                m, lar, lo, hi = f['t'] / 2, min(0.62, f['w'] / 2), f['lo'], f['hi']
                for s in (-1, 1):
                    a = s * (f['w'] / 2 + 0.21)
                    u0, u1 = sorted((a, a + s * lar))
                    b.d.tijolo(u0, lo - 0.02, m + 0.012, u1, hi + 0.02, m + 0.05, cor, sem='t')
                    n = max(4, round((hi - lo) / 0.17))
                    for i in range(n):
                        y0 = lo + 0.06 + (hi - lo - 0.12) * i / n
                        b.d.quad((u0 + 0.07, y0, m + 0.085), (u1 - 0.07, y0, m + 0.085), (u1 - 0.07, y0 + 0.11, m + 0.064), (u0 + 0.07, y0 + 0.11, m + 0.064), cor)
                        b.d.quad((u0 + 0.07, y0, m + 0.052), (u1 - 0.07, y0, m + 0.052), (u1 - 0.07, y0, m + 0.085), (u0 + 0.07, y0, m + 0.085), 'WoodDark')
    depois(c, faz)


def grade_ferro(c, y, pts, alto=1.0, passo=0.17, cor='MetalDark'):
    c.guardas.append(('ferro', [[(x, y, z) for x, z in pts]]))

    def faz(b):
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            L = math.hypot(x1 - x0, z1 - z0)
            n = max(1, round(L / passo))
            for i in range(1, n):
                x, z = x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n
                b.d.tube((x, y + 0.2, z), (x, y + alto - 0.04, z), 0.012, sides=4, color=cor, caps=(False, False))
                if i % 2: b.d.tijolo(x - 0.03, y + 0.7, z - 0.03, x + 0.03, y + 0.76, z + 0.03, cor)
    depois(c, faz)


def maos(c, y, pontos, sai, cor='MetalDark', alto=0.7):
    def faz(b):
        for x, z, yaw in pontos:
            with b.frame(x, y, z, yaw):
                b.d.tube((0, -alto, 0.0), (0, -0.04, sai), 0.035, sides=5, color=cor)
                b.d.tube((0, -0.05, 0.0), (0, -0.05, sai), 0.03, sides=5, color=cor)
                b.d.tube((0, -alto, 0.02), (0, -0.04, 0.02), 0.03, sides=5, color=cor)
    depois(c, faz)


def telheiro(c, x0, x1, z0, z1, lado, alto, baixo, pilares=(), piso=0.2, e='telha_barro', sai=0.35, cor='WoodDark', g=0.1, recuo=0.15, aba=0.2):
    eixo, sinal = lados_ret[lado]
    parede, beira = {'n': (z0, z1), 's': (z1, z0), 'l': (x0, x1), 'o': (x1, x0)}[lado]
    fundo, (u0, u1) = abs(beira - parede), ((x0, x1) if eixo else (z0, z1))
    pt = lambda u, d, y: (u, y, parede + sinal * d) if eixo else (parede + sinal * d, y, u)
    p = [pt(u0 - aba, fundo + sai, baixo), pt(u1 + aba, fundo + sai, baixo), pt(u1 + aba, -0.06, alto), pt(u0 - aba, -0.06, alto)]
    if lado in 'sl': p = [p[1], p[0], p[3], p[2]]
    depois(c, lambda b: agua(b, *p, e, seed=len(c.telhados) + 11))
    d = fundo - recuo
    topo = alto - (alto - baixo) * (d + 0.06) / (fundo + sai + 0.06) - 0.2

    def cx(a0, a1, d0, d1, ya, yb):
        a, b = sorted((parede + sinal * d0, parede + sinal * d1))
        return (a0, a1, a, b, ya, yb) if eixo else (a, b, a0, a1, ya, yb)
    c.solido(*cx(u0, u1, d - g, d + g, topo - 0.2, topo), cor)
    for u in pilares: c.solido(*cx(u - g, u + g, d - g, d + g, piso, topo - 0.2), cor)


def volta(s, q, lugares, nome, folga=0.05, **op):
    w, d, k = q.p.w, q.p.d, acervo[nome].d
    cs, sn = math.cos(math.radians(q.yaw)), math.sin(math.radians(q.yaw))
    for lugar in lugares:
        lado, desvio = lugar if isinstance(lugar, tuple) else (lugar, 0.0)
        u, v, g = {'f': (desvio, d / 2 + k / 2 + folga, 180), 't': (desvio, -d / 2 - k / 2 - folga, 0), 'd': (w / 2 + k / 2 + folga, desvio, -90), 'e': (-w / 2 - k / 2 - folga, desvio, 90)}[lado]
        s.poe(nome, q.x + u * cs + v * sn, q.z - u * sn + v * cs, q.yaw + g, **op)


def posta(o, q, coisas):
    for nome, u, v, *g in coisas: o.sobre(q, nome, u, v, *g)


def cama(s, lado, u, casal=True, criados=(1,), semente=0, quadro=True):
    nome = 'cama_casal_cidade' if casal else 'cama_solteiro_cidade'
    q = s.encosta(nome, lado, u, semente=semente)
    for k in criados:
        s.encosta('com_criado', lado, u + k * (acervo[nome].w / 2 + 0.3), semente=semente, cor='TorchGlow', alcance=3.5, forca=0.35)
    if quadro: s.encosta('com_quadro', lado, u, y=1.6, semente=semente)
    return q


def paredes_livres(c, s, lado, y0, y1, passo=0.05):
    x0, x1, z0, z1 = s.caixa
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
    a, b = (x0, x1) if eixo else (z0, z1)
    n = int((b - a) / passo)
    trechos = []
    for i in range(n):
        u = a + (i + 0.5) * (b - a) / n
        fora = (u, borda + sinal * 0.06) if eixo else (borda + sinal * 0.06, u)
        dentro = (u, borda - sinal * 0.06) if eixo else (borda - sinal * 0.06, u)
        if all(c.em(fora[0], s.y + y, fora[1]) > 0 and c.em(dentro[0], s.y + y, dentro[1]) <= 0 for y in (y0 + 0.05, (y0 + y1) / 2, y1 - 0.02)):
            if trechos and trechos[-1][1] == i: trechos[-1][1] = i + 1
            else: trechos.append([i, i + 1])
    return [(a + p * (b - a) / n, a + q * (b - a) / n) for p, q in trechos if (q - p) * passo > 0.25], borda, eixo, sinal


def lambri(c, s, alto=1.15, cor='WoodDark', painel='WoodLight', lados='nslo', base=0.0, folga=0.26):
    def faz(b):
        for lado in lados:
            trechos, borda, eixo, sinal = paredes_livres(c, s, lado, base, alto)
            for u0, u1 in trechos:
                m = [u for u in (u0, u1)]
                x0, x1, z0, z1 = s.caixa
                p0, p1 = (x0, x1) if eixo else (z0, z1)
                m = (u0 if abs(u0 - p0) < 0.02 else u0 + folga, u1 if abs(u1 - p1) < 0.02 else u1 - folga)
                if m[1] - m[0] < 0.25: continue
                meio = (m[0] + m[1]) / 2
                L = m[1] - m[0]
                with b.frame(*((meio, s.y, borda) if eixo else (borda, s.y, meio)), giros[lado] + 180):
                    k = b.d
                    b.k.quad((-L / 2, base, 0.012), (L / 2, base, 0.012), (L / 2, alto, 0.012), (-L / 2, alto, 0.012), painel)
                    for y0, y1, sai in ((base, base + 0.16, 0.032), (alto - 0.09, alto, 0.03), (alto, alto + 0.035, 0.05)): k.tijolo(-L / 2, y0, 0, L / 2, y1, sai, cor)
                    n = max(1, round(L / 0.8))
                    for i in range(n + 1):
                        x = -L / 2 + (L - 0.08) * i / n
                        k.tijolo(x, base + 0.16, 0, x + 0.08, alto - 0.09, 0.026, cor, sem='tbc')
    depois(c, faz)


def cortinas(s, lado, u, semente=0): s.encosta('cortina_praia', lado, u, y=0.32, semente=semente)


def lustra(s, pontos, nome='com_globo', **op):
    for x, z in pontos: s.teto(nome, x, z, cor='PlasterCream', alcance=op.get('alcance', 8.5), forca=op.get('forca', 1.9))


def cozinha(s, lado, u0, coisas, semente=0):
    u = u0
    for nome in coisas:
        w = acervo[nome].w
        s.encosta(nome, lado, u + w / 2, semente=semente)
        u += w + 0.03
    return u


def varalzinho(o, x, z, yaw=0): o.poe('varal', x, z, yaw)


pecas = {}


def predio(f):
    pecas[f.__name__] = f
    return f
