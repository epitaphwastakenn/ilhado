from OFICINA import *
from OFICINA_natureza import *
from OFICINA_rocha import *
from OFICINA_natureza import rocha, pedregulho
from ABISMO_obra import telhado as telhadoSolto

pecas = {}


def lugar(f):
    pecas[f.__name__] = f
    return f


def mapa(o, cor, x, z, w, d, redondo=1): o.marca('marca', cor, x, 0, z, 0, w, redondo, d)


def tronco(o, x, z, r): o.marca('tronco', '', x, 0, z, 0, min(4, r))


def saque(o, tag, x, z): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.5, 0)


def trilhos(o, s, x, z0, z1, eixo='z'):
    n = round((z1 - z0) / 2)
    for i in range(n): (s or o).poe('trilho_reto', *((x, z0 + 1 + 2 * i, 0) if eixo == 'z' else (z0 + 1 + 2 * i, x, 90)), livre=True)


def escoras(c, x0, x1, zs, y, h):
    for z in zs:
        for a, b in ((x0, x0 + 0.3), (x1 - 0.3, x1)): c.solido(a, b, z - 0.15, z + 0.15, y, y + h - 0.32, 'WoodDark')
        c.solido(x0, x1, z - 0.19, z + 0.19, y + h - 0.32, y + h, 'PlankDark')


def escorasX(c, z0, z1, xs, y, h):
    for x in xs:
        for a, b in ((z0, z0 + 0.3), (z1 - 0.3, z1)): c.solido(x - 0.15, x + 0.15, a, b, y, y + h - 0.32, 'WoodDark')
        c.solido(x - 0.19, x + 0.19, z0, z1, y + h - 0.32, y + h, 'PlankDark')


def tabua_teto(o, s, pares, y, h, tabuas=True):
    def faz():
        b = bloco(s.bloco)
        for i, (p, q) in enumerate(pares): quadro(b, p, q, y, h, 0.24, 0.26, True, i + 3, 0.4)
        if not tabuas: return
        for (p, q), (r, t) in zip(pares, pares[1:]):
            d, n = Vector((q[0] - p[0], q[1] - p[1])), 7
            for i in range(n):
                if (i * 3 + round(p[0] + p[1])) % 6 == 1: continue
                m = d * ((i + 0.5) / n * 0.8 + 0.1)
                viga(b.d, (p[0] + m.x, y + h - 0.34, p[1] + m.y), (r[0] + m.x, y + h - 0.35, r[1] + m.y), 0.38, 0.05, ('PlankDark', 'WoodDark')[i % 2])
    o.depois.append(faz)


def portico(b, x, z, yaw, w=4.2, h=4.3):
    with b.frame(x, 0, z, yaw):
        k = b.d
        for s in (-1, 1):
            k.box((s * (w / 2 + 0.25), h / 2 - 0.3, 0.45), (0.46, h + 0.6, 0.46), 'WoodDark', bevel=0.04)
            k.box((s * (w / 2 + 0.25), 0.2, 0.45), (0.8, 0.5, 0.8), 'CastleStoneDark', bevel=0.06)
            b.solido(s * (w / 2 + 0.25) - 0.4, -0.4, 0.05, s * (w / 2 + 0.25) + 0.4, 0.45, 0.85)
            b.solido(s * (w / 2 + 0.25) - 0.23, 0, 0.22, s * (w / 2 + 0.25) + 0.23, h, 0.68)
            k.tube((s * (w / 2 + 0.2), h - 1.25, 0.45), (s * (w / 2 - 0.75), h + 0.1, 0.45), 0.12, sides=6, color='PlankDark')
        k.box((0, h + 0.2, 0.45), (w + 2.2, 0.5, 0.5), 'PlankDark', bevel=0.05)
        b.solido(-w / 2 - 1.1, h - 0.05, 0.2, w / 2 + 1.1, h + 0.45, 0.7)
        k.box((0, h + 0.78, 0.45), (2.3, 0.7, 0.12), 'PlankLight', bevel=0.03)
        for s in (-0.7, 0.0, 0.7): k.box((s, h + 0.78, 0.53), (0.34, 0.34, 0.05), 'LumeCyan', (0, 0, 45), 0.02)
        for s in (-1, 1):
            k.tube((s * 1.45, h - 0.02, 0.62), (s * 1.45, h - 0.42, 0.62), 0.018, sides=4, color='MetalDark')
            k.box((s * 1.45, h - 0.62, 0.62), (0.24, 0.05, 0.24), 'MetalDark')
            b.g.box((s * 1.45, h - 0.77, 0.62), (0.17, 0.25, 0.17), 'TorchGlow')
            k.box((s * 1.45, h - 0.92, 0.62), (0.24, 0.05, 0.24), 'MetalDark')
        luz(b, 0, h - 0.9, 1.3, 'TorchGlow', 10, 2.6)
        r = bloco('monte')
        with r.frame(x, 0, z, yaw):
            for s in (-1, 1):
                pedregulho(r, (s * (w / 2 + 1.62), 1.0, 0.0), (1.05, 2.3, 1.0), round(x * 10 + s * 3 + 200), 20, verde=0.3, chao=-1.4)
                pedregulho(r, (s * (w / 2 + 1.75), 3.5, -0.1), (1.15, 1.7, 0.95), round(x * 10 + s * 5 + 400), 20, verde=0.4)


def maquinas(o, x, z, yaw, itens):
    c = o.corpo('maquinas', x, z, yaw, fora='tabua', te=0.35)
    s = c.sala('oficina', -3.6, 3.6, -3, 3, 0.2, 3.4, piso='tabua', parede='tabua', cobre=0)
    c.soco(-3.6, 3.6, -3, 3, y1=0.2)
    for lado, w in (('n', 6.4), ('o', 5.2)): c.abre('oficina', 'fora', lado, 0, w, 3.0, 'vao')
    c.abre('oficina', 'fora', 's', -1.6, 2.8, 3.0, 'vao')
    c.janela('oficina', 'l', 1.4, 2.0, 1.4, 1.2, 'vazia')
    c.telhado(-3.6, 3.6, -3, 3, 3.6, 2.3, 'x', 'telha_madeira', 0.7, tesouras=2.4)
    itens(s)
    s.viga_lustre('lanterna_teto', 0.4, 0, 3.0)
    return c, s


def veios(o, lista):
    def faz():
        b = bloco('veios')
        for nome, x, y, z, yaw, s, alcance in lista:
            flora(b, nome, x, y, z, yaw, s, luzes=0, solido=y < 1)
            if alcance: luz(b, x + math.sin(math.radians(yaw)) * 0.9, y + 1.0, z + math.cos(math.radians(yaw)) * 0.9, 'LumeCyan' if 'ciano' in nome else 'LumeViolet', alcance, 2.0, 0.04, 0.5)
    o.depois.append(faz)


def pe(o, itens):
    def faz():
        b = bloco('mato')
        for nome, x, z, yaw, s in itens: flora(b, nome, x, o.terreno(x, z), z, yaw, s, luzes=0)
    o.depois.append(faz)


@lugar
def mina(o):
    c = o.corpo('galeria', fora='rocha_lisa', te=1.6)
    op = dict(piso='batido', parede='rocha_lisa', teto='CavernRockDark', cobre=1.6)
    boca = c.sala('boca', -7, -3, -6.4, -1.6, 0.06, 3.6, **op)
    salao = c.sala('veio', -7, 3.6, -13, -6.8, 0.06, 4.8, **op)
    saida = c.sala('saida', 4.0, 7.4, -12.6, -8.6, 0.06, 3.6, **op)
    c.abre('boca', 'fora', 'n', -5, 3.2, 3.2, 'vao')
    c.abre('boca', 'veio', 's', -5, 3.2, 3.2, 'vao')
    c.abre('veio', 'saida', 'l', -10.6, 3.2, 3.2, 'vao')
    c.abre('saida', 'fora', 'l', -10.6, 3.2, 3.2, 'vao')
    for s, raio in ((boca, (1.5, 1.2)), (salao, (2.4, 1.7)), (saida, (1.5, 1.2))): escava(o, s, raio, 0.5 if s is not salao else 1.1, 0.18, 0.13, 0.65, brita_=0.8, baixo=0.22)
    lastro(o, salao, -5, -5, -12.7, -6.8, 1.9)
    lastro(o, boca, -5, -5, -6.8, -1.6, 1.9)
    tabua_teto(o, boca, [((-7, z), (-3, z)) for z in (-5.7, -4.0, -2.3)], 0.06, 3.6)
    tabua_teto(o, saida, [((x, -12.6), (x, -8.6)) for x in (4.9, 6.6)], 0.06, 3.6)
    tabua_teto(o, salao, [((-7, -8.0), (3.6, -8.0))], 0.06, 4.8, False)
    trilhos(o, salao, -5, -12.8, -6.8)
    trilhos(o, boca, -5, -6.4, -2.4)
    trilhos(o, None, -5, 0.2, 10.2)
    o.poe('vagonete', -5, 7.2, 0, y=0.13, livre=True)
    salao.poe('vagonete', -5, -11.6, 0, y=0.13, livre=True)
    salao.encosta('bancada_carpinteiro', 'n', -0.6)
    salao.caixa_saque('mina', 's', 0.6)
    salao.canto('barril', 'nl')
    salao.teto('lanterna_teto', -5, -8.4)
    salao.teto('lanterna_teto', 1.4, -8.6)
    boca.teto('lanterna_teto', -5, -4.2)
    saida.teto('lanterna_teto', 6.7, -10.6)
    salao.posto(-1.2, -10, 0, 'escavador', 12)

    def itens(s):
        s.poe('guincho', -0.9, -0.6, 90)
        s.encosta('bancada_oficina', 'l', -1.5)
        s.encosta('compressor', 's', 1.7)
        s.caixa_saque('mina', 'l', 1.2)
    maquinas(o, 7.0, 7.3, 0, itens)
    o.poe('sacos_pilha', 0.4, 2.2, 20)
    o.poe('pilha_lenha', -9.6, 4.8, 80)
    o.poe('lanterna_poste', -2.4, 9.6, 0)
    o.poe('caixote', 1.4, 5.2, 12)
    o.caixa(None, 'mina', -9.4, 8.0, 60)
    saque(o, 'Tools', -8.0, 2.6)
    o.posto(-0.6, 8.6, 0, 'escavador', 18)
    o.posto(11.6, -9.4, 90, 'escavador', 18)
    altura = lambda x, z: 6.6 if z < -5.2 and x < 5.2 else 5.2

    testeira(o, 2, 1, (-8.4, -1.6, -0.1, 5.4, -3, 0.015), ((-6.6, -3.4), (0.06, 3.26)), 4)
    testeira(o, 0, 1, (5, 9.015, -0.1, 5.4, -14.0, -7.2), ((-12.2, -9.0), (0.06, 3.26)), 6)

    def rochas():
        colina(bloco('monte'), -8.6, 9.0, -14.6, 0, altura, (('n', -5, 2.3), ('l', -10.6, 2.1)), 7, pico=10.6)
        portico(bloco('portico'), -5, 0, 0)
        portico(bloco('portico'), 9.0, -10.6, 90, 3.8, 4.1)
    o.depois.append(rochas)
    veios(o, [('cristal_m_ciano', -1.6, 0.0, -12.4, 0, 0.9, 9), ('cristal_p_ciano', -3.2, 0.0, -12.5, 40, 1.3, 0), ('cristal_g_ciano', 2.6, 6.6, -4.4, 0, 0.55, 0)])
    veio(o, salao, 's', 1.6, 3.2, 1.4, 3.0, 'LumeCyan', 9, 2, 0.24, 0)
    veio(o, salao, 'o', -11.4, -8.4, 2.6, 1.0, 'LumeCyan', 12, 3, 0.24, 6)
    pe(o, [('samambaia_a', 2.6, 12.0, 0, 0.8), ('musgo_b', -9.8, 11.6, 0, 1), ('metal_a', 11.8, -4.6, 30, 0.8), ('cascalho_b', 1.6, -0.0 + 9.6, 0, 1), ('capim_b', 13.6, 1.4, 0, 1), ('jovem_b', -12.2, 1.4, 0, 1), ('samambaia_c', 13.2, -13.0, 0, 1.2)])
    mapa(o, 'CavernRockDark', 0, -7, 17, 15)
    mapa(o, 'WoodDark', 7, 7.3, 8, 7, 0)
    for x, z in ((-6, -4), (0, -4), (6, -4), (-6, -11), (0, -11), (6, -11), (7, 7.3)): tronco(o, x, z, 4)
    o.vistas += [('chegada', (-2, 1.75, 17), (-1, 3.6, 0)), ('portico', (-3.4, 1.7, 5.5), (-5.2, 2.2, -4)), ('saida', (15.5, 1.75, -6), (7, 3, -10.6)), ('casa', (0.5, 1.7, 12), (7, 1.8, 6.6)), ('vao', (1.6, 1.75, 3.2), (12, 1.6, 3.0))]


@lugar
def mina_2(o):
    c = o.corpo('galeria', fora='rocha_lisa', te=1.6)
    op = dict(piso='batido', parede='rocha_lisa', teto='CavernRockDark', cobre=1.6)
    boca = c.sala('boca', 1, 5, -6.0, -1.6, 0.06, 3.6, **op)
    poco = c.sala('poco', -5, 5, -14.0, -6.4, 0.06, 5.0, piso='batido', parede='rocha_lisa', teto='CavernRockDark', cobre=1.0)
    saida = c.sala('saida', -8.6, -5.4, -11.6, -7.6, 0.06, 3.6, **op)
    c.vazio(-5, 5, -14.0, -6.4, 5.06, 6.2, poco)
    c.abre('boca', 'fora', 'n', 3, 3.2, 3.2, 'vao')
    c.abre('boca', 'poco', 's', 3, 3.2, 3.2, 'vao')
    c.abre('poco', 'saida', 'o', -9.6, 3.2, 3.2, 'vao')
    c.abre('saida', 'fora', 'o', -9.6, 3.2, 3.2, 'vao')
    for s, raio, q in ((boca, (1.5, 1.2), 0.5), (poco, (0.5, 0.35), 1.2), (saida, (1.5, 1.2), 0.5)): escava(o, s, raio, q, 0.18, 0.13, 0.65, brita_=0.8, baixo=0.22)
    lastro(o, poco, 3, 3, -12.6, -6.4, 1.9)
    lastro(o, boca, 3, 3, -6.4, -1.6, 1.9)
    tabua_teto(o, boca, [((1, z), (5, z)) for z in (-5.3, -3.8, -2.3)], 0.06, 3.6)
    tabua_teto(o, saida, [((x, -11.6), (x, -7.6)) for x in (-7.9, -6.1)], 0.06, 3.6)
    trilhos(o, boca, 3, -6.0, -2.0)
    trilhos(o, poco, 3, -12.4, -6.4)
    trilhos(o, None, 3, 0.2, 10.2)
    o.poe('vagonete', 3, 8.4, 0, y=0.13, livre=True)
    poco.poe('vagonete', 3, -11.4, 0, y=0.13, livre=True)
    poco.caixa_saque('mina', 's', -3.6)
    poco.encosta('bancada_carpinteiro', 'n', -1.6)
    poco.canto('barril', 'sl')
    poco.encosta('lanterna_parede', 'l', -8.2, y=2.0)
    poco.encosta('lanterna_parede', 'n', -3.8, y=2.0)
    boca.teto('lanterna_teto', 3, -3.9)
    saida.teto('lanterna_teto', -8, -9.6)
    poco.posto(-3.2, -8.6, 20, 'escavador', 12)
    testeira(o, 2, 1, (-0.4, 6.4, -0.1, 5.4, -3, 0.015), ((1.4, 4.6), (0.06, 3.26)), 8)
    testeira(o, 0, 0, (-10.215, -6, -0.1, 5.4, -13.0, -6.2), ((-11.2, -8.0), (0.06, 3.26)), 9)

    def torre():
        b = bloco('cavalete')
        with b.frame(-0.4, 0.06, -10.4):
            k = b.d
            for sx in (-1, 1):
                for sz in (-1, 1):
                    p, q = Vector((sx * 1.9, -0.1, sz * 1.9)), Vector((sx * 0.8, 10.6, sz * 0.8))
                    k.tube(p, q, 0.24, 0.2, 6, 'WoodDark')
                    b.casco([v + Vector((a * 0.2, 0, d * 0.2)) for v in (p, q) for a in (-1, 1) for d in (-1, 1)])
            canto = lambda y: 1.9 - 1.1 * y / 10.7
            for y0, y1 in ((3.0, 5.6), (5.6, 8.2), (8.2, 10.2)):
                a, d = canto(y0), canto(y1)
                for g in range(4):
                    with b.frame(0, 0, 0, g * 90):
                        k.tube((-a, y0, a), (a, y0, a), 0.12, sides=6, color='PlankDark')
                        k.tube((-a, y0, a + 0.04), (d, y1, d + 0.04), 0.075, sides=5, color='PlankLight')
            k.box((0, 10.75, 0), (2.5, 0.24, 2.5), 'PlankDark', bevel=0.03)
            for s in (-1, 1): k.box((s * 0.42, 11.4, 0), (0.2, 1.4, 0.4), 'WoodDark', bevel=0.02)
            n, eixo = 20, 11.95
            roda = lambda r, x: [(x, eixo + math.cos(math.tau * i / n) * r, math.sin(math.tau * i / n) * r) for i in range(n)]
            k.rings([roda(0.98, -0.1), roda(1.2, -0.1), roda(1.12, 0), roda(1.2, 0.1), roda(0.98, 0.1), roda(0.98, -0.1)], 'MetalDark', (False, False), True)
            for i in range(6): k.tube((0, eixo, 0), (0, eixo + math.cos(math.tau * i / 6) * 1.05, math.sin(math.tau * i / 6) * 1.05), 0.05, sides=5, color='Rust')
            k.tube((-0.6, eixo, 0), (0.6, eixo, 0), 0.11, sides=8, color='MetalDark')
            k.tube((0, eixo, 1.13), (0, 1.55, 0), 0.03, sides=5, color='Rope')
            for i in range(6): k.box((-0.95 + 0.38 * i, 0.09, 0), (0.35, 0.18, 2.2), ('PlankDark', 'WoodDark', 'PlankLight')[i % 3], bevel=0.02)
            b.solido(-1.14, -0.1, -1.1, 1.14, 0.18, 1.1)
            k.tube((0, 0.18, 0), (0, 1.15, 0), 0.42, 0.55, 12, 'PlankDark')
            for y in (0.35, 0.95): k.tube((0, y, 0), (0, y + 0.08, 0), 0.47 + 0.13 * (y - 0.18), None, 12, 'MetalDark')
            for s in (-1, 1): k.tube((s * 0.5, 1.12, 0), (0, 1.6, 0), 0.025, sides=5, color='MetalDark')
            b.casco([(math.cos(i * math.pi / 4) * 0.55, y, math.sin(i * math.pi / 4) * 0.55) for i in range(8) for y in (0.1, 1.2)])
            for i in range(9): b.c.blob((math.cos(i * 2.4) * 0.28, 1.17, math.sin(i * 2.4) * 0.28), (0.14, 0.13, 0.12), ('LumeViolet', 'GeodePink')[i % 2], 0, 0.2, i)
            luz(b, 0, 4.2, 1.6, 'LumeViolet', 11, 2.2, 0.04, 0.5)
            luz(b, 0, 9.4, 0, 'TorchGlow', 9, 1.8)
    o.depois.append(torre)

    def itens(s):
        s.poe('gerador', -0.8, -0.4, 90)
        s.encosta('bancada_oficina', 'l', -1.5)
        s.encosta('bobina_cabo', 's', 0.9)
        s.caixa_saque('mina', 'l', 1.2)
    maquinas(o, -6.4, 7.7, 90, itens)
    o.poe('sacos_pilha', 6.6, 3.0, -30)
    o.poe('lanterna_poste', 0.4, 9.8, 180)
    o.poe('pilha_lenha', 8.6, 6.4, -70)
    o.caixa(None, 'mina', 9.4, 9.4, -120)
    saque(o, 'Tools', 6.6, 6.0)
    o.posto(5.8, 10.4, 0, 'escavador', 18)
    o.posto(-12.0, -8.6, -90, 'escavador', 18)

    def rochas():
        colina(bloco('monte'), -10.2, 6.6, -15.2, 0, lambda x, z: 6.0 if -6.5 < x and z < -5 else 5.2, (('n', 3, 2.3), ('o', -9.6, 2.1)), 23, pico=8.6, abertas=((-5, 5, -14, -6.4),))
        f = bloco('forro')
        rng = random.Random(8)
        for i in range(22):
            t = i / 22 * 35.2
            x, z = (-5.7 + t, -5.7) if t < 11.4 else (5.7, -5.7 - (t - 11.4)) if t < 17.6 + 2.8 else (5.7 - (t - 20.4), -14.7) if t < 31.8 else (-5.7, -14.7 + (t - 31.8) * 2.6)
            pedregulho(f, (x, 6.1, z), (rng.uniform(1.3, 1.7), rng.uniform(0.7, 1.5), rng.uniform(1.0, 1.25)), 700 + i, 20, verde=0.5, chao=None)
        for x in (-8.4, -7.0): pedregulho(f, (x, 5.1, -13.75), (1.35, 1.5, 1.05), 760 + int(x), 20, verde=0.5, chao=None)
        portico(bloco('portico'), 3, 0, 0)
        portico(bloco('portico'), -10.2, -9.6, -90, 3.8, 4.1)
    o.depois.append(rochas)
    veios(o, [('cristal_l_rosa', -3.9, 0, -12.9 + 0.6, 30, 0.0 + 0.62, 0), ('cristal_m_violeta', 0.6, 0, -13.2, 0, 0.8, 8), ('veio_rosa', 4.95, 1.7, -10.0, -90, 1.0, 0), ('cristal_g_violeta', -7.6, 6.2, -3.4, 0, 0.6, 0)])
    pe(o, [('samambaia_a', -1.6, 12.4, 0, 0.8), ('musgo_b', 10.4, 1.6, 0, 1), ('metal_b', -13.0, -3.6, 30, 0.8), ('cascalho_b', 6.4, 8.2, 0, 1), ('capim_b', -12.8, 11.6, 0, 1), ('jovem_a', 11.4, -3.0, 0, 1.1)])
    mapa(o, 'CavernRockDark', -2, -7.6, 17, 15)
    mapa(o, 'WoodDark', -6.4, 7.7, 7, 8, 0)
    for x, z in ((3, -3), (-3, -3), (-8, -3), (3, -10), (-2, -10), (-8, -10), (-6.4, 7.7), (9.0, 10.4)): tronco(o, x, z, 4)
    o.vistas += [('chegada', (2, 1.75, 17.5), (-1, 5, -4)), ('portico', (1.6, 1.7, 5.5), (3.2, 2.2, -4)), ('poco', (4.2, 1.7, -7.2), (-1.4, 3.6, -11.5), 15), ('saida', (-16, 1.75, -5), (-8, 3, -9.6)), ('casa', (0.2, 1.7, 12), (-6.4, 1.8, 7)), ('vao', (-1.4, 1.75, 3.2), (-12, 1.6, 3.0))]


@lugar
def moinho(o):
    c = o.corpo('casa', fora=[(4.0, 'castelo'), (None, 'reboco_creme')], te=0.5, madeira=True)
    baixo = c.sala('moagem', -7.4, 0, -4.4, 4.4, 0.2, 3.6, piso='lajota', parede='reboco_creme', vigas='x')
    cima = c.sala('mezanino', -7.4, 0, -4.4, 4.4, 4.3, 2.8, piso='tabua', parede='reboco_creme', cobre=0)
    c.vazio(-7.4, 0, 1.4, 4.4, 3.7, 4.4, cima)
    for y0, y1 in ((4.72, 4.82), (5.16, 5.3)): c.solido(-5.4, 0, 1.2, 1.36, y0, y1, 'PlankDark')
    for i in range(6): c.solido(-5.4 + i * 1.052, -5.26 + i * 1.052, 1.21, 1.35, 4.3, 5.16, 'WoodDark')
    c.soco(-7.4, 0, -4.4, 4.4)
    c.friso(-7.4, 0, -4.4, 4.4, 4.3, cor='WoodDark')
    c.porta('moagem', 'fora', 'n', -3.2, 2.0, 2.6)
    c.porta('moagem', 'fora', 's', -1.6, 1.3)
    for x in (-6.0, -0.9): c.janela('moagem', 'n', x, 1.3, 1.6, tipo='janela_arco')
    c.janela('moagem', 's', -4.4, 1.5, 1.5)
    for x in (-6.0, -3.2, -0.9): c.janela('mezanino', 'n', x, 1.4, 1.5)
    for x in (-5.0, -2.0): c.janela('mezanino', 's', x, 1.5, 1.5)
    for z in (-1.6, 2.5): c.janela('mezanino', 'o', z, 1.5, 1.5)
    c.janela('mezanino', 'l', -2.6, 1.4, 1.4)
    c.escada('moagem', 'mezanino', -6.5, 3.15, 's', 1.7, material='madeira')
    c.telhado(-7.4, 0, -4.4, 4.4, 7.1, 4.2, 'x', 'telha_madeira', 0.7, tesouras=2.5)
    moenda = baixo.poe('mo_moinho', -1.7, 0)
    baixo.encosta('sacos_pilha', 'l', 2.9)
    baixo.encosta('mesa_cozinha', 'l', -3.0)
    baixo.canto('saco_farinha', 'nl', 'n')
    baixo.encosta('lanterna_parede', 'l', 1.5, y=1.9)
    baixo.teto('lanterna_teto', -3.6, -1.4)
    cima.encosta('cama_solteiro', 'l', -0.6)
    cima.encosta('comoda', 's', -3.5)
    cima.poe('saco_farinha', -4.7, -0.4)
    cima.poe('mesa_pequena', -4.6, 0.7)
    cima.caixa_saque('vila', 'l', -4.0 + 0.4)
    cima.viga_lustre('lanterna_teto', -2.6, -1.6, 2.7)
    cima.saque(-2.8, -1.4, 'Farm')
    baixo.saque(-3.6, 0.6, 'Farm')
    cx, eixo, R = 1.95, 2.75, 2.7
    o.cova(3.5, -0.8, 1.0, 3.6, -0.9, 2.3)
    o.cova(4.6, 3.2, 0.6, 1.2, -0.75, 3.2)

    def roda():
        b = bloco('moinho_roda')
        k, n = b.k, 16
        ponto = lambda a, r, x: (cx + x, eixo + math.cos(a) * r, math.sin(a) * r)
        for x in (-0.6, 0.6):
            for i in range(n):
                a, d = math.tau * i / n, math.tau * (i + 1) / n
                k.rings([[ponto(q, r, x + s) for r, s in ((R - 0.42, -0.06), (R - 0.05, -0.06), (R - 0.05, 0.06), (R - 0.42, 0.06))] for q in (a, d)], 'PlankDark' if i % 2 else 'WoodDark', (False, False))
            for i in range(8):
                a = math.tau * i / 8
                k.tube(ponto(a, 0.2, x), ponto(a, R - 0.3, x), 0.085, sides=6, color='WoodDark')
        for i in range(n):
            a = math.tau * (i + 0.5) / n
            k.rings([[ponto(a + s, r, x) for r, s in ((R - 0.45, 0.0), (R, 0.12), (R + 0.02, 0.15), (R - 0.43, 0.035))] for x in (-0.54, 0.54)], 'PlankLight')
        k.tube(ponto(0, 0, -0.8), ponto(0, 0, 0.8), 0.26, sides=12, color='BarkDark')
        for i in range(14):
            a = math.tau * i / 14
            b.d.tube((-0.72, eixo + math.cos(a) * 0.62, math.sin(a) * 0.62), (-0.98, eixo + math.cos(a) * 0.62, math.sin(a) * 0.62), 0.05, sides=5, color='PlankLight')
        b.d.tube((-0.55, eixo, 0), (-0.75, eixo, 0), 0.74, sides=16, color='PlankDark')
        for i in range(4): b.d.tube((-0.765, eixo, 0), (-0.765, eixo + math.cos(math.tau * i / 4) * 0.68, math.sin(math.tau * i / 4) * 0.68), 0.045, sides=5, color='WoodDark')
        b.d.tube((-0.98, eixo, 0), (cx + 1.35, eixo, 0), 0.15, sides=10, color='BarkDark')
        roda_dagua(b, 'moinho_roda', cx, eixo, 0, 0, R, 0.54, n)
        p = bloco('moinho_prumo')
        p.d.tube((-1.7, 1.3, 0), (-1.7, 3.75, 0), 0.09, sides=8, color='WoodDark')
        p.d.tube((-1.7, eixo - 0.55, 0), (-1.7, eixo - 0.3, 0), 0.5, sides=14, color='WoodDark')
        for i in range(12): p.d.tube((-1.7 + math.cos(math.tau * i / 12) * 0.45, eixo - 0.42, math.sin(math.tau * i / 12) * 0.45), (-1.7 + math.cos(math.tau * i / 12) * 0.66, eixo - 0.42, math.sin(math.tau * i / 12) * 0.66), 0.045, sides=5, color='PlankLight')
        p.marca('gira', 'moinho_prumo', -1.7, eixo, 0, 0, 16, 0)
        e = bloco('engenho')
        e.casco([(cx + x, eixo + math.cos(math.tau * i / 12) * (R - 0.1), math.sin(math.tau * i / 12) * (R - 0.1)) for i in range(12) for x in (-0.6, 0.6)])
        e.solido(cx - 0.6, -1.0, -1.1, cx + 0.6, 0.6, 1.1)
        for s in (-1, 1):
            e.d.tube((cx + 1.15, -1.2, s * 1.1), (cx + 1.15, eixo + 0.1, s * 0.1), 0.16, sides=6, color='WoodDark')
            e.casco([(cx + 1.15 + a * 0.15, y, z + d * 0.15) for a in (-1, 1) for d in (-1, 1) for y, z in ((-1.2, s * 1.1), (eixo, s * 0.1))])
    o.depois.append(roda)

    def agua():
        b = bloco('calha')
        topo, k = eixo + R + 0.18, b.d
        z0, z1 = -12.3, -0.2
        for x0, x1, y0, y1 in ((-0.7, 0.7, 0, 0.12), (-0.7, -0.56, 0.12, 0.62), (0.56, 0.7, 0.12, 0.62)):
            for i in range(4):
                a, d = z0 + (z1 - z0) * i / 4, z0 + (z1 - z0) * (i + 1) / 4
                k.box((cx + (x0 + x1) / 2, topo + (y0 + y1) / 2, (a + d) / 2), (x1 - x0, y1 - y0, d - a - 0.02), ('PlankDark', 'WoodDark')[(i + (y0 > 0)) % 2], bevel=0.015)
        b.solido(cx - 0.7, topo, z0, cx + 0.7, topo + 0.62, z1)
        b.a.quad((cx - 0.56, topo + 0.45, z1 + 0.05), (cx + 0.56, topo + 0.45, z1 + 0.05), (cx + 0.56, topo + 0.45, z0), (cx - 0.56, topo + 0.45, z0), 'LumeTeal')
        queda(b, cx, topo + 0.45, z1 + 0.05, 0, 1.06, 1.05, 0.86)
        for z in (-3.6, -6.6, -9.4):
            for s in (-1, 1):
                k.tube((cx + s * 1.15, -1.2, z), (cx + s * 0.62, topo, z), 0.14, sides=6, color='WoodDark')
                b.casco([(cx + x + s * 0 + a * 0.13, y, z + d * 0.13) for a in (-1, 1) for d in (-1, 1) for x, y in ((s * 1.15, -1.2), (s * 0.62, topo))])
            k.box((cx, topo - 0.1, z), (1.7, 0.2, 0.24), 'PlankDark', bevel=0.02)
            k.tube((cx - 0.92, 2.6, z), (cx + 0.92, 2.6, z), 0.09, sides=6, color='PlankDark')
        r = bloco('nascente')
        for i, (x, y, z, rx, ry, rz) in enumerate(((cx, 1.0, -12.4, 2.6, 2.6, 1.9), (cx - 1.0, 3.6, -12.6, 1.8, 2.4, 1.5), (cx + 1.2, 3.4, -12.7, 1.7, 2.6, 1.5), (cx, 5.0, -12.9, 1.8, 2.9, 1.2), (cx + 2.7, 0.7, -11.9, 1.5, 1.6, 1.5), (cx - 2.8, 0.6, -12.1, 1.4, 1.5, 1.4))): pedregulho(r, (x, y, z), (rx, ry, rz), 300 + i, 22, verde=0.5)
        flora(r, 'cristal_m_ciano', cx - 0.6, 7.5, -12.9, 0, 0.8, luzes=0, solido=False)
        luz(r, cx, 6.9, -10.9, 'LumeCyan', 11, 2.4, 0.04, 0.5)
        lago(b, 4.0, 0.4, 4.6, 8.6, -0.34)
        luz(b, 4.4, 0.7, 2.6, 'LumeTeal', 9, 1.6, 0.05, 0.5)
        m = bloco('mato')
        for nome, x, z, y, yaw, s in (('ninfeia_a', 4.6, 2.6, -0.33, 0, 0.7), ('ninfeia_c', 3.9, 4.2, -0.33, 60, 0.8), ('ninfeia_c', 4.7, -2.6, -0.33, 0, 0.9)): flora(m, nome, x, y, z, yaw, s, luzes=0, solido=False)
    o.depois.append(agua)
    pe(o, [('junco_a', 6.3, 3.4, 0, 0.8), ('junco_b', 5.9, -3.8, 60, 0.7), ('junco_a', 3.0, 6.6, 0, 0.8), ('samambaia_a', 6.8, -8.2, 0, 0.8), ('candeia_c', 9.4, 5.6, 0, 1.0), ('capim_b', 8.6, -1.0, 0, 1), ('capim_a', -9.6, -6.0, 0, 1), ('musgo_a', -10.2, 3.2, 0, 1), ('jovem_c', -10.6, -3.6, 0, 1)])
    o.poe('carroca', -9.8, 7.4, 150)
    o.poe('sacos_pilha', -6.4, 6.0, 10)
    o.poe('barril', -0.4, 5.6)
    o.poe('lanterna_poste', 0.2, 8.4, 180)
    o.poe('cesto_frutas', -7.9, 6.2)
    o.caixa(None, 'vila', 8.0, -5.4, -60)
    saque(o, 'Fishing', 7.4, 0.8)
    o.calcada([(-3.2, 5.4), (-3.2, 9.4), (0.5, 13.0)], 2.4)
    mapa(o, 'CastleRoof', -3.7, 0, 8.4, 9.8, 0)
    mapa(o, 'LumeTeal', 3.6, 0.2, 5, 12)
    tronco(o, -4, 0, 4)
    tronco(o, 3.5, 0, 4)
    tronco(o, 2, -9, 4)
    o.vistas += [('roda', (10.5, 1.75, 8.0), (1.2, 3.2, 0)), ('chegada', (2.5, 1.75, 16), (-1.5, 4, 0)), ('calha', (9.5, 2.2, -12), (0.5, 4, -3)), ('mezanino', (-0.8, 6.0, -3.6), (-4.6, 4.0, 3.5), 15)]


@lugar
def eremita(o):
    c = o.corpo('casa', fora=[(1.0, 'fundacao'), (None, 'reboco_creme')], te=0.5, madeira=True)
    s = c.sala('comodo', -4, 4, -4.6, 2.4, 0.2, 3.0, piso='tabua', parede='reboco_creme', cobre=0)
    v = c.sala('varanda', -4.5, 4.5, 2.9, 5.7, 0.2, ceu=True, piso='tabua')
    c.soco(-4, 4, -4.6, 2.4)
    c.porta('comodo', 'varanda', 'n', 0, 1.4, 2.5)
    for x in (-2.4, 2.4): c.janela('comodo', 'n', x, 1.5, 1.5)
    c.janela('comodo', 'l', 0.6, 1.6, 1.5)
    c.janela('comodo', 'o', -0.2, 1.6, 1.5)
    c.janela('comodo', 's', 1.4, 1.6, 1.5)
    for x in (-4.5, -1.55, 1.25, 4.2): c.solido(x, x + 0.3, 5.4, 5.7, 0.2, 2.86, 'WoodDark')
    c.solido(-4.5, 4.5, 5.36, 5.7, 2.86, 3.2, 'PlankDark')
    for x0, x1 in ((-4.2, -1.55), (1.55, 4.2)): c.solido(x0, x1, 5.48, 5.62, 0.95, 1.1, 'WoodDark')
    for x in (-3.4, -2.4, 2.3, 3.3): c.solido(x, x + 0.1, 5.5, 5.6, 0.2, 0.95, 'PlankDark')
    c.telhado(-4, 4, -4.6, 5.2, 3.2, 3.7, 'z', 'palha', 0.6, tesouras=2.4)
    s.lareira('l', -2.4, 7.6)
    s.canto('cama_solteiro', 'so', 's')
    s.encosta('criado_mudo', 's', -2.2)
    s.encosta('estante_livros', 's', -0.6)
    s.encosta('estante_potes', 's', 3.2)
    mesa = s.poe('mesa_redonda', 2.0, 0.9)
    s.poe('cadeira', 2.0, -0.05, 0)
    s.poe('cadeira', 1.05, 0.95, 90)
    o.sobre(mesa, 'livro_aberto', 0, -0.2)
    o.sobre(mesa, 'vela_mesa', 0.25, 0.25)
    s.poe('poltrona', 1.6, -2.4, 90)
    s.poe('tapete_redondo', -0.6, -1.6)
    s.encosta('comoda', 'o', 1.7)
    s.viga_lustre('lanterna_teto', -1.4, -0.4, 3.0, 'x')
    s.saque(-0.4, -0.2, 'Living')
    v.poe('banco', -3.0, 3.25, 0)
    v.poe('barril', 3.9, 3.4)
    v.saque(2.4, 4.4, 'Office')
    o.caixa(v, 'vila', 1.95, 3.45, 0)
    o.poe('lanterna_poste', 2.9, 8.0, 180)
    for x in (-6.7, -6.7 + 2.2):
        for z in (7.0, 8.2): o.poe('canteiro', x + 0.4, z)
    o.poe('pilha_lenha', 5.6, 1.6, 90)
    o.poe('varal', -6.6, -1.4, 80)
    o.poe('serra_tronco', 7.2, 4.6, 60)
    saque(o, 'Outdoor', 5.6, 6.8)
    o.calcada([(0, 5.9), (0, 9.4)], 1.8)

    def empena():
        b, h = bloco('casa_empena'), 3.7 * 4.2 / 4.5 - 0.12
        a, d, t = (-4.2, 3.2), (4.2, 3.2), (0, 3.2 + h)
        for z, vira in ((2.9, 1), (2.4, -1)):
            p = [(q[0], q[1], z) for q in (a, d, t)]
            b.k.tri(*(p if vira > 0 else p[::-1]), 'PlasterCream')
            for x in (-2.0, 0.0, 2.0) if vira > 0 else (): b.d.box((x, 3.2 + (h * (1 - abs(x) / 4.2)) / 2, z + 0.03 * vira), (0.24, h * (1 - abs(x) / 4.2) - 0.1, 0.08), 'WoodDark')
        b.casco([(q[0], q[1], z) for q in (a, d, t) for z in (2.4, 2.9)])
        with b.frame(0, 0, 5.7):
            for s_ in (-1, 1): b.d.tube((s_ * 2.08, 3.08, 0.05), (0, 5.0, 0.05), 0.1, sides=4, color='WoodDark')
            b.d.box((0, 4.84, 0.05), (0.22, 3.4, 0.12), 'WoodDark')
            b.d.box((0, 5.0, 0.07), (4.16, 0.2, 0.12), 'WoodDark')
    o.depois.append(empena)
    pe(o, [('candeia_c', -7.6, 3.2, 0, 0.9), ('samambaia_c', 6.2, -3.2, 0, 1), ('jovem_a', -5.9, -5.0, 0, 1), ('capim_a', 5.4, -5.6, 0, 1), ('florsino_c', -2.6, 7.6, 0, 1), ('florsino_a', 3.6, 6.8, 0, 1), ('musgo_a', 7.0, 1.0, 0, 0.8)])
    mapa(o, 'Hay', 0, 0.4, 9, 11, 0)
    tronco(o, 0, 0, 4)
    tronco(o, 0, 4, 4)
    o.vistas += [('chegada', (4.5, 1.75, 13), (-0.6, 2.4, 1)), ('varanda', (4.0, 1.75, 5.0), (-2.5, 1.5, 3.2), 16)]


@lugar
def eremita_2(o):
    t = o.torre('cogumelo', 0, -0.6, fora='reboco_creme', te=0.5, n=12)
    s = t.disco('comodo', 4.4, 0.2, 3.5, piso='tabua', parede='reboco_creme', teto='PlasterCream')
    t.soco(0, 360, 0, 4.4, y1=0.2)
    t.porta('comodo', 'fora', 0, w=1.4, h=2.5)
    for a in (60, 120, 240, 300): t.janela('comodo', a, w=1.5, h=1.6, y=1.0)
    s.encosta('fogao_lenha', 90)
    s.encosta('cama_casal', 180)
    s.encosta('estante_livros', 210)
    s.encosta('criado_mudo', 150)
    s.encosta('estante_potes', 270)
    s.encosta('cabide', 330)
    mesa = s.poe('mesa_redonda', 1.2, 0.9)
    s.poe('cadeira', 1.2, -0.1, 0)
    s.poe('banqueta', 0.15, 1.1, 90)
    o.sobre(mesa, 'potes', 0, -0.1)
    o.sobre(mesa, 'vela_mesa', 0.2, 0.28)
    s.poe('tapete_redondo', -1.6, -0.6)
    s.poe('poltrona', -2.2, 0.9, 130)
    s.teto('lanterna_teto', 0, 0)
    s.saque(-0.6, 0.2, 'Living')
    s.saque(-0.4, 2.2, 'Office')

    def copa():
        b = bloco('copa')
        rng, n = random.Random(5), 48
        ang = lambda i: math.tau * i / n
        perfil = [(4.7, 3.95), (6.6, 3.55), (7.15, 3.75), (7.2, 4.2), (6.7, 5.1), (5.7, 6.1), (4.3, 7.0), (2.6, 7.65), (0.9, 7.95)]
        onda_ = lambda i, r: r * (1 + 0.03 * math.sin(ang(i) * 3 + 1) * min(1, r / 5))
        aneis = [[(math.sin(ang(i)) * onda_(i, r), y + 0.1 * math.cos(ang(i) * 2) * min(1, r / 6), -0.6 + math.cos(ang(i)) * onda_(i, r)) for i in range(n)] for r, y in perfil]
        b.k.rings(aneis, lambda i, k: 'FungusStem' if i == 0 else 'FungusCapDark' if i < 3 else 'FungusCap', (False, True), True)
        for i in range(n):
            p, q = aneis[0][i], aneis[1][i]
            lado = Vector((math.cos(ang(i)), 0, -math.sin(ang(i)))) * 0.028
            a, c = Vector(p), Vector(q)
            f = b.g if i % 2 else b.d
            d = Vector((0, -0.16, 0))
            for u in (-1, 1):
                g = (a + lado * u, c + lado * u, c + lado * u + d * 0.4, a + lado * u + d * 2)
                f.quad(*(g if u > 0 else g[::-1]), 'FungusGlow' if i % 2 else 'OldBone')
            f.quad(*[a + lado + d * 2, c + lado + d * 0.4, c - lado + d * 0.4, a - lado + d * 2], 'FungusGlow' if i % 2 else 'OldBone')
        for i in range(17):
            t_, v = math.tau * i * 0.382, 0.15 + 0.75 * ((i * 7) % 17) / 17
            j = 3 + v * 4.4
            k0 = int(j)
            r = perfil[k0][0] + (perfil[k0 + 1][0] - perfil[k0][0]) * (j - k0)
            y = perfil[k0][1] + (perfil[k0 + 1][1] - perfil[k0][1]) * (j - k0)
            fora = Vector((math.sin(t_) * r / 7, 0.35 + (y - 4) / 4, math.cos(t_) * r / 7)).normalized()
            b.k.blob((math.sin(t_) * r * 0.985, y, -0.6 + math.cos(t_) * r * 0.985), rng.uniform(0.28, 0.6), 'OldBone', 1, 0.05, i, True)
        b.casco([aneis[j][i] for j in (0, 2, 3, 5, 7, 8) for i in range(0, n, 2)])
        b.d.path([(4.7, 1.4, -0.6), (5.35, 1.6, -0.6), (5.45, 3.2, -0.6), (5.35, 5.6, -0.6), (5.6, 7.6, -0.7)], [0.2, 0.2, 0.19, 0.19, 0.18], 10, 'MetalDark', (True, True))
        b.d.tube((5.6, 7.55, -0.7), (5.62, 7.85, -0.7), 0.34, 0.06, 10, 'Rust')
        o.marca('fumaca', '', 5.6, 8.0, -0.7, 0, 0.4, 5)
        for a in (45, 135, 225, 315): luz(b, math.sin(math.radians(a)) * 6.7, 2.5, -0.6 + math.cos(math.radians(a)) * 6.7, 'FungusGlow', 7, 0.9, 0.04, 0.5)
    o.depois.append(copa)
    o.caixa(None, 'vila', -5.2, 3.4, 40)
    o.poe('banco', 3.0, 5.1, 25)
    o.poe('lanterna_poste', 3.4, 7.6, 180)
    o.poe('pilha_lenha', 6.6, -3.6, 120)
    o.poe('barril', -6.2, 0.4)
    for x, z in ((-6.0, 6.6), (-3.9, 6.6), (-6.0, 7.8), (-3.9, 7.8)): o.poe('canteiro', x, z)
    saque(o, 'Outdoor', 5.4, 6.4)
    o.calcada([(0, 4.5), (0, 6.6), (1.0, 9.6)], 1.8)
    pe(o, [('jovem_b', 7.6, 1.6, 0, 1.1), ('jovem_a', -7.4, -2.8, 40, 1.1), ('bufa_a', 5.0, -7.2, 0, 1), ('samambaia_c', -4.8, -7.0, 0, 1), ('florsino_c', -1.8, 8.2, 0, 1), ('capim_a', 7.4, 4.6, 0, 1), ('jovem_c', -7.9, 3.6, 0, 1)])
    mapa(o, 'FungusCap', 0, -0.6, 13, 13)
    tronco(o, 0, -0.6, 4)
    o.vistas += [('chegada', (5.0, 1.75, 13), (-0.4, 3.2, 0)), ('porta', (-2.4, 1.7, 9.0), (0.4, 2.4, 0))]


@lugar
def ninho_morcego(o):
    def faz():
        b = bloco('lapa')
        pes = ((-9.0, 4.4, 1), (-7.6, -6.2, 2), (0.6, -10.2, 3), (8.4, -5.4, 4), (8.6, 5.0, 5))
        for x, z, i in pes:
            d = math.hypot(x, z)
            u, w = x / d, z / d
            pedregulho(b, (x, 0.9, z), (2.0, 2.4, 1.9), 10 + i, 22, (i * 50, 0, 0), verde=0.3)
            pedregulho(b, (x + u * 0.2, 3.6, z + w * 0.2), (1.5, 3.0, 1.5), 20 + i, 22, (i * 70, 0, 0), verde=0.2)
            pedregulho(b, (x - u * 0.3, 7.0, z - w * 0.3), (2.9, 2.0, 2.9), 30 + i, 24, (i * 30, 0, 0), verde=0.5, chao=None)
            tronco(o, x, z, 3)
        n = 9
        for i in range(n):
            a = math.tau * (i + 0.3) / n
            pedregulho(b, (math.sin(a) * 7.1, 8.5 + 0.35 * math.sin(i * 2.1), -0.8 + math.cos(a) * 7.1), (3.5, 1.7, 3.3), 50 + i, 24, (i * 40, 0, 0), verde=0.8, chao=None)
        for i in range(5):
            a = math.tau * (i + 0.6) / 5
            pedregulho(b, (math.sin(a) * 7.8, 10.2, -0.8 + math.cos(a) * 7.8), (2.6, 1.5, 2.4), 70 + i, 22, (i * 40, 0, 0), verde=0.9, chao=None)
        g = bloco('goteiras')
        for i in range(n):
            a = math.tau * (i + 0.3) / n
            goteiras(g, math.sin(a) * 6.4, 7.0, -0.8 + math.cos(a) * 6.4, 1.6, 7, 1.7, 90 + i, aceso=0.3)
        for i, a in enumerate((20, 100, 190, 285)):
            x, z = math.sin(math.radians(a)) * 5.4, -0.8 + math.cos(math.radians(a)) * 5.4
            with g.frame(x, 7.1, z, a, 180): flora(g, 'cristal_m_ciano', 0, 0, 0, 0, 0.75, luzes=0, solido=False)
            luz(g, x, 5.6, z, 'LumeCyan', 11, 2.0, 0.05, 0.5)
        f = bloco('altar')
        pedregulho(f, (0, 0.05, -0.8), (3.2, 0.75, 3.0), 81, 26, verde=0.7, bruto=0.05)
        flora(f, 'cristal_l_ciano', 0, 0.55, -0.8, 20, 0.95, luzes=0)
        luz(f, 0, 3.4, -0.8, 'LumeCyan', 13, 2.6, 0.04, 0.5)
        for nome, x, z, yaw, s in (('musgo_b', -4.4, 1.6, 0, 1), ('musgo_b', 4.6, -2.4, 70, 1), ('ossinhos_a', 3.6, 2.6, 0, 1.2), ('ossinhos_a', -3.8, -3.6, 90, 1.2), ('vertebra_a', -4.6, -1.2, 30, 0.7), ('samambaia_a', -10.8, 0.0, 0, 0.9), ('samambaia_b', 11.2, -0.6, 0, 0.7), ('estalagmite_c', 5.0, -9.4, 0, 1), ('estalagmite_c', -5.4, -9.8, 50, 0.9), ('capim_b', 11.4, 7.8, 0, 1), ('pedra_a', -12.0, 7.4, 0, 1)): flora(f, nome, x, 0, z, yaw, s, luzes=0)
    o.depois.append(faz)
    o.caixa(None, 'mina', 4.9, 0.9, 80)
    o.caixa(None, 'mina', -2.6, -5.4, 20)
    saque(o, 'General', 0.2, 6.8)
    saque(o, 'Tools', 2.4, -5.8)
    mapa(o, 'CavernRockLight', 0, -0.8, 21, 21)
    o.vistas += [('chegada', (4, 1.7, 17), (0, 5, -1)), ('dentro', (-3.6, 1.7, 5.6), (1.4, 4.6, -4), 16), ('cima', (0.6, 1.6, 4.4), (0, 8.4, -1.4), 15)]


@lugar
def ninho_cristal(o):
    def faz():
        b = bloco('geodo')
        flora(b, 'geodo_g_rosa', 0, 0.12, -3.4, 0, 1.18, luzes=2, forca=2.4, tintas=6)
        m, rng = bloco('costas'), random.Random(14)
        for nivel, (y, perto, larga, alta, grossa, passo) in enumerate(((0.9, 1.0, 2.2, 2.3, 1.3, 26), (4.1, 0.97, 2.7, 2.4, 1.1, 30), (7.1, 0.72, 2.5, 1.5, 1.7, 42))):
            for i, a in enumerate(range(96 + nivel * 9, (282, 250, 248)[nivel], passo)):
                q = math.radians(a + rng.uniform(-6, 6))
                raio_ = perto / math.hypot(math.sin(q) / 7.3, math.cos(q) / 8.2) + 0.45
                pedregulho(m, (math.sin(q) * raio_, y + rng.uniform(-0.5, 0.5), -3.4 + math.cos(q) * raio_), (larga * rng.uniform(0.8, 1.15), alta * rng.uniform(0.8, 1.15), grossa), 900 + nivel * 20 + i, 22, (math.degrees(q), 0, 0), verde=0.35 + nivel * 0.25, chao=-1.2)
        for a, y, d, inclina, s in ((128, 5.6, 6.4, 50, 0.8), (188, 6.6, 6.6, 42, 1.0)): flora(m, 'cristal_m_rosa' if a != 188 else 'cristal_m_violeta', math.sin(math.radians(a)) * d, y, -3.4 + math.cos(math.radians(a)) * d, a, s, luzes=0, pitch=inclina, solido=False)
        for a, nome, s in ((122, 'samambaia_a', 0.9), (170, 'musgo_b', 1.1), (205, 'samambaia_c', 1.0), (246, 'musgo_a', 1.0)): flora(m, nome, math.sin(math.radians(a)) * 10.6, 0, -3.4 + math.cos(math.radians(a)) * 11.2, a, s, luzes=0)
        c = bloco('coroa')
        for i, (a, d, nome, s) in enumerate(((52, 12.4, 'cristal_g_violeta', 0.8), (84, 13.4, 'cristal_l_rosa', 1.0), (278, 13.2, 'cristal_l_rosa', 1.1), (308, 12.4, 'cristal_g_rosa', 0.75), (150, 14.2, 'cristal_l_rosa', 1.0), (212, 14.2, 'cristal_g_violeta', 0.7))):
            x, z = math.sin(math.radians(a)) * d, math.cos(math.radians(a)) * d
            flora(c, nome, x, 0, z, a, s, luzes=1 if i in (0, 3) else 0)
        for nome, x, z, yaw, s in (('geodo_p_rosa', 5.6, 7.4, 200, 0.9), ('geodo_p_violeta', -6.2, 6.8, 150, 0.75), ('cristal_m_violeta', 9.6, 2.6, 0, 1), ('cristal_m_rosa', -10.0, 1.8, 40, 1), ('cristal_p_rosa', 2.8, 9.4, 0, 1.2), ('cristal_p_violeta', -2.6, 10.4, 0, 1.3), ('cascalho_b', -1.2, 6.8, 0, 1), ('cascalho_a', 2.4, 5.8, 0, 1), ('musgo_b', 8.8, 9.6, 0, 1), ('samambaia_c', -11.4, 6.0, 0, 1)): flora(c, nome, x, 0, z, yaw, s, luzes=0)
    o.depois.append(faz)
    o.caixa(None, 'mina', 0.4, -6.0, 0)
    o.caixa(None, 'mina', -7.2, 9.8, 140)
    o.poe('vagonete', 7.4, 5.2, 62)
    o.poe('lampiao', 6.2, 4.6)
    saque(o, 'Tools', 4.4, 9.0)
    saque(o, 'General', -8.6, 4.4)
    for x, z in ((-7, -5), (7, -5), (0, -11), (-9, 1), (9, 0)): tronco(o, x, z, 3)
    mapa(o, 'GeodePurple', 0, -4, 18, 16)
    o.vistas += [('chegada', (3.5, 1.7, 17), (0, 3.6, -3)), ('dentro', (2.2, 1.7, 3.2), (-1.0, 3.0, -7), 15), ('de_dentro', (-1.6, 1.7, -6.0), (2.0, 2.2, 6), 15)]


@lugar
def ninho_cogumelo(o):
    def faz():
        b = bloco('mae')
        flora(b, 'guarda_a', 0, 0, -1.0, 0, 0.92, luzes=1, forca=2.6)
        flora(b, 'guarda_c', -11.6, 0, -6.4, 90, 0.95, luzes=1, forca=2.0)
        flora(b, 'guarda_c', 11.8, 0, -4.4, 200, 0.8, luzes=1, forca=2.0)
        r = bloco('roda')
        nomes_ = ('jovem_a', 'jovem_c', 'jovem_b')
        for i in range(14):
            a = math.tau * (i + 0.5) / 14
            d = 8.4 + 0.3 * math.sin(i * 2.7)
            x, z = math.sin(a) * d, -1.0 + math.cos(a) * d
            flora(r, nomes_[i % 3], x, 0, z, i * 67, 0.95 + 0.25 * (i % 2), luzes=0)
            if i % 4 == 0: luz(r, x * 0.86, 1.3, z * 0.86, 'FungusGlow', 8, 1.6, 0.05, 0.4)
        for i in range(24):
            a, d = i * 2.4, 3.2 + 4.0 * ((i * 5) % 24) / 24
            flora(r, ('miudo_a', 'miudo_b', 'miudo_c', 'miudo_d')[i % 4], math.sin(a) * d, 0, -1.0 + math.cos(a) * d, i * 40, 1.1, 'medio', luzes=0)
        for nome, x, z, yaw, s in (('musgo_b', -3.4, 2.6, 0, 1.1), ('musgo_b', 3.8, 2.4, 60, 1.1), ('musgo_b', 1.4, -5.6, 0, 1.1), ('bufa_a', 5.6, -12.4, 0, 1.1), ('bufa_b', -5.0, -12.6, 0, 1.0), ('samambaia_a', 12.6, 4.6, 0, 0.9), ('samambaia_b', -12.6, 3.4, 0, 0.7), ('jovem_b', 13.4, -9.6, 0, 1.2)): flora(r, nome, x, 0, z, yaw, s, luzes=0)
    o.depois.append(faz)
    o.poe('banco', 3.0, 0.6, -60)
    o.poe('sacos_pilha', -3.2, -0.6, 70)
    o.poe('lampiao', 2.0, 1.9)
    o.poe('caixote_aberto', -2.6, 1.7, 25)
    o.caixa(None, 'mina', 2.2, -3.4, -40)
    o.caixa(None, 'mina', -2.6, -3.7, 30)
    saque(o, 'General', 0.4, 3.4)
    saque(o, 'Pharmacy', -4.6, 0.8)
    for x, z in ((0, -1), (-11.6, -6.4), (11.8, -4.4)): tronco(o, x, z, 4)
    mapa(o, 'FungusCap', 0, -1, 19, 19)
    o.vistas += [('chegada', (4, 1.7, 17), (0, 5, -1)), ('roda', (-5.4, 1.7, 3.4), (2.6, 1.6, -4), 16), ('copa', (3.4, 1.6, 4.6), (0, 7.6, -1), 15)]


@lugar
def ninho_teia(o):
    escalas = (0.98, 1.14, 1.24, 1.24, 1.12)
    zs = (-10.6, -7.2, -3.6, 0.2, 3.8)

    def faz():
        b = bloco('ossada')
        for i, (z, s) in enumerate(zip(zs, escalas)): flora(b, 'costela_a', 0, 0, z, 180 if i % 2 else 0, s, luzes=0)
        topos = [Vector((0, 6.35 * s, z)) for z, s in zip(zs, escalas)]
        b.d.path([(0, 3.4, -15.4), (0, 5.2, -13.0), *[tuple(p - Vector((0, 0.2, 0))) for p in topos], (0, 5.6, 6.6)], [0.12, 0.26, 0.36, 0.42, 0.46, 0.46, 0.42, 0.32], 8, 'OldBone')
        for i in range(11):
            t = i / 10
            z = -12.6 + t * 18.4
            y = float(np.interp(z, [-13.0, *zs, 6.6], [5.2, *[p.y - 0.2 for p in topos], 5.6]))
            b.d.box((0, y + 0.45, z), (0.26, 0.95, 0.5), 'OldBone', (0, -14, 0), 0.08)
            b.d.box((0, y, z), (1.1, 0.3, 0.42), 'Bone', (0, 0, 0), 0.08)
        flora(b, 'cranio_a', 0, 0.1, 9.6, 0, 1.15, luzes=0)
        t = bloco('teias')
        lado = lambda s, z, e: [(s * 2.55 * e, 4.5 * e, z), (s * 2.1 * e, 5.05 * e, z), (s * 1.2 * e, 5.35 * e, z), (0, 5.5 * e, z)]
        for i in range(4):
            for s in (-1, 1): lencol(t, lado(s, zs[i], escalas[i]), lado(s, zs[i + 1], escalas[i + 1]), 0.35, 7, 0.028, 20 + i * 2 + s)
        agulhas = ((-10.6, -8.6, 8.6, 1.9), (10.8, -6.6, 9.4, 2.0), (-10.8, 3.0, 7.2, 1.7), (10.4, 4.6, 7.8, 1.8))
        for i, (x, z, h, r) in enumerate(agulhas):
            agulha(t, x, z, h, r, 40 + i)
            tronco(o, x, z, 2)
            s, j = (-1 if x < 0 else 1), (0, 1, 3, 4)[i]
            pontos = [(s * 2.62 * escalas[j], y * escalas[j], zs[j]) for y in (3.3, 3.8, 4.3, 4.7)]
            alto = [(x - s * 0.45 * (1 - k * 0.12), h * (0.6 + 0.1 * k), z + 0.25 * (k - 1.5)) for k in range(4)]
            lencol(t, pontos, alto, 0.55, 8, 0.03, 60 + i, 0.08)
        for i, (x, z, comp, r, alvo) in enumerate(((-1.5, -5.4, 1.5, 0.42, 6.0), (1.3, -1.6, 1.3, 0.38, 6.6), (-1.2, 2.0, 1.4, 0.4, 6.4), (0.9, -8.9, 1.2, 0.36, 5.9))): casuloSeda(t, x, 3.15 + 0.2 * (i % 2), z, comp, r, 80 + i, (x * 0.8, alvo, z))
        for i, (x, z, comp, r, tomba, yaw) in enumerate(((-6.4, -4.4, 1.9, 0.55, 12, 60), (6.4, -1.0, 2.1, 0.6, 10, -80), (-5.8, 5.4, 1.7, 0.5, 14, 100))): casuloSeda(t, x, -0.12, z, comp, r, 90 + i, None, tomba, yaw)
        for i, (x, z, r, n) in enumerate(((-1.4, -9.2, 0.7, 9), (5.6, -4.6, 0.8, 10), (-7.0, 1.2, 0.7, 8))):
            ovosLume(t, x, 0, z, r, n, 100 + i)
            luz(t, x, 1.5, z, 'GeodePink', 9, 2.2, 0.06, 0.7)
        luz(t, 0, 3.6, -3.0, 'LumeViolet', 11, 1.8, 0.05, 0.5)
        luz(t, 1.6, 2.4, 13.6, 'LumeCyan', 9, 1.6, 0.05, 0.5)
        for nome, x, z, yaw, s in (('ossinhos_a', 1.2, 1.2, 0, 1.2), ('ossinhos_a', -1.0, -2.2, 60, 1.1), ('vertebra_a', 5.8, 8.2, 40, 1), ('musgo_b', -4.6, 8.6, 0, 1), ('samambaia_a', 13.0, -1.0, 0, 0.8), ('samambaia_c', -13.0, -3.0, 0, 1), ('capim_b', 7.0, 11.6, 0, 1), ('seca_a', -8.2, -13.0, 0, 0.8)): flora(b, nome, x, 0, z, yaw, s, luzes=0)
    o.depois.append(faz)
    o.caixa(None, 'mina', 1.3, -11.2, -10)
    o.caixa(None, 'mina', 6.6, 2.4, -70)
    saque(o, 'Clothing', -3.8, 7.0)
    saque(o, 'General', 4.2, -9.6)
    for z in (-10, -5, 0, 9.6): tronco(o, 0, z, 4)
    mapa(o, 'OldBone', 0, -3.4, 6, 18)
    mapa(o, 'OldBone', 0, 9.6, 5, 7)
    o.vistas += [('chegada', (6.5, 1.75, 17), (0, 3.6, 2)), ('dentro', (0.6, 1.7, 5.4), (-0.3, 3.4, -8), 15), ('lado', (9.5, 1.75, -1.4), (0, 3.6, -4), 17)]


@lugar
def ninho_lume(o):
    o.cova(0, 0, 1.6, 1.2, -0.62, 5.4)
    o.cova(-3.2, 1.6, 0.8, 0.6, -0.5, 3.6)
    o.cova(3.4, -1.4, 0.8, 0.6, -0.5, 3.8, 35)

    def faz():
        b = bloco('poca')
        lago(b, 0, 0, 9.0, 8.0, -0.2, 'LumeCyan')
        rng = random.Random(4)
        for i in range(16):
            a, d = i * 2.4, 4.6 * math.sqrt((i + 0.5) / 16)
            x, z = math.sin(a) * d, math.cos(a) * d * 0.85
            b.g.pol([(x + u, o.terreno(x, z) + 0.05 + 0.002 * i, z + w) for u, w in manchas(rng, rng.uniform(0.3, 0.75), 9)], ('LumeCyan', 'LumeTeal', 'LumeWhite')[i % 3])
        luz(b, 0, 1.3, 0, 'LumeCyan', 15, 3.2, 0.05, 0.4)
        for x, z in ((-4.4, 3.0), (4.4, -2.6)): luz(b, x, 1.0, z, 'LumeTeal', 9, 1.8, 0.05, 0.5)
        ilha = bloco('ilha')
        pedregulho(ilha, (0, -0.3, 0), (2.2, 0.75, 1.9), 11, 26, verde=0.7, bruto=0.05)
        pedregulho(ilha, (1.6, -0.5, 1.9), (1.5, 0.55, 1.3), 13, 20, verde=0.7, bruto=0.05)
        pedregulho(ilha, (2.2, -0.62, 3.3), (1.4, 0.4, 1.2), 17, 20, verde=0.7, bruto=0.05)
        flora(ilha, 'cristal_l_ciano', -0.9, 0.2, -0.7, 0, 0.75, luzes=0)
        f = bloco('margem')
        flora(f, 'salgueiro_a', -8.6, 0, -5.4, 20, 1.05, luzes=1, forca=2.0)
        flora(f, 'salgueiro_c', 9.4, 0, -6.6, 90, 1.05, luzes=1, forca=1.8)
        flora(f, 'candeia_a', 9.8, 0, 6.4, 0, 0.9, luzes=1, forca=1.8)
        for nome, x, z, yaw, s in (('ninfeia_b', 3.2, 2.1, 0, 0.7), ('ninfeia_a', -3.4, 1.7, 40, 0.8), ('ninfeia_c', -2.6, -2.6, 0, 0.9), ('ninfeia_a', 2.8, -2.5, 80, 0.7), ('ninfeia_c', 0.4, 3.2, 0, 0.9)): flora(f, nome, x, -0.165, z, yaw, s, luzes=0, solido=False)
        for i, (nome, x, z, s) in enumerate((('junco_b', -5.9, 2.6, 0.8), ('junco_a', -6.4, -1.2, 0.9), ('junco_b', 6.0, 1.6, 0.8), ('junco_a', 5.6, -3.4, 0.9), ('junco_a', -2.4, -5.4, 0.8), ('florsino_c', 4.2, 6.6, 1.2), ('florsino_a', -4.2, 6.2, 1.2), ('florsino_c', -7.6, 4.8, 1.1), ('samambaia_b', -11.4, 2.0, 0.7), ('samambaia_a', 12.4, 0.0, 0.8), ('cristal_m_ciano', -11.0, 8.0, 1.0), ('cristal_l_ciano', 0.8, -10.8, 1.0), ('pedra_b', 6.6, 9.8, 1.0), ('musgo_b', 1.0, 8.4, 1.0), ('musgo_b', -8.0, 8.8, 0.9), ('estalagmite_a', -5.6, -11.2, 1.0), ('capim_b', 7.6, 3.6, 1.0))): flora(f, nome, x, o.terreno(x, z), z, i * 53, s, luzes=0)
    o.depois.append(faz)
    q = o.caixa(None, 'mina', 0.5, 0.45, 20, y=0.4)
    q.livre = True
    o.caixa(None, 'mina', 7.6, 0.2, -80)
    saque(o, 'General', -2.4, 8.0)
    saque(o, 'Kitchen', 5.6, 7.6)
    for x, z in ((-8.6, -5.4), (9.4, -6.6), (9.8, 6.4), (0, 0)): tronco(o, x, z, 4)
    mapa(o, 'LumeCyan', 0, 0, 11, 10)
    o.vistas += [('chegada', (4, 1.7, 16), (-0.5, 2.4, 0)), ('margem', (-5.0, 1.6, 7.6), (1.0, 0.8, -2.0), 18), ('cruza', (3.2, 1.4, 4.4), (-4, 2.6, -4), 16)]


pedidas = [a for a in args() if not a.startswith('-')] or list(pecas)
for nome in pedidas:
    o = Obra(nome)
    pecas[nome](o)
    try: o.termina()
    except Exception:
        import traceback
        traceback.print_exc()
