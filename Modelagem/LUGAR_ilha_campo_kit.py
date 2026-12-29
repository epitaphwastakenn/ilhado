from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_ilha_campo, OFICINA_acervo_cidade_civico
from OFICINA_acervo_cidade_civico import leve

for modulo_ in (OFICINA_acervo_ilha_campo, OFICINA_acervo_cidade_civico):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

for dados_ in (('campo_cal', 'PlasterWhite', 'Marble', 'LabTeal'), ('campo_azul', 'LabTeal', 'PlasterSky', 'PlasterWhite'), ('campo_ceu', 'PlasterSky', 'PlasterWhite', 'PlasterWhite'), ('campo_amarelo', 'PlasterOchre', 'BlossomYellow', 'PlasterWhite'), ('campo_verde', 'PlasterMint', 'PlasterWhite', 'PaintGreen'), ('campo_rosa', 'PlasterPink', 'PlasterCream', 'PlasterWhite'), ('campo_barro', 'PlasterPeach', 'Clay', 'WoodDark'), ('faixa_barro', 'TimberRed', 'Clay')): pintura(*dados_)
estilos['campo_tijolo'] = dict(estilos['tijolo'], topo='Concrete', moldura='PlasterWhite', vao='PlasterWhite')
estilos['campo_pedra'] = dict(estilos['fundacao'], base='StoneBlock', tons=('StoneBlockDark', 'Concrete', 'StoneDust'), raros=('MossRock', 'ConcreteDark'), topo='CastleStoneLight', moldura='PlasterWhite', vao='StoneBlock')


for nome_, cima_, baixo_, h_ in (('duas_ceu', 'campo_ceu', 'campo_cal', 1.15), ('duas_verde', 'porto_creme', 'campo_verde', 1.2), ('duas_rosa', 'campo_rosa', 'porto_creme', 1.1), ('duas_amarela', 'porto_creme', 'campo_amarelo', 1.15), ('duas_pessego', 'porto_creme', 'porto_pessego', 1.2), ('duas_mar', 'campo_cal', 'campo_azul', 1.15), ('duas_barro', 'porto_creme', 'campo_barro', 1.1), ('duas_azulejo', 'porto_creme', 'parede_azulejo', 1.5), ('duas_vinho', 'campo_cal', 'faixa_barro', 1.0)): estilos[nome_] = dict(estilos[cima_], meia=(h_, baixo_))


def tabuado_(nome, tons, moldura='PlasterWhite', raros=('WoodLight',)): estilos[nome] = dict(estilos['tabua'], base=tons[0], tons=tons, raros=raros, moldura=moldura, topo='WoodDark', vao=tons[0], fiada=0.3, tinta=0.5, relevo=0.25, alto=0.016)


tabuado_('tabua_vermelha', ('TimberRed', 'TimberRedDark', 'TimberRed'))
tabuado_('tabua_clara', ('PlankLight', 'LogLight', 'PlankLight'), 'WoodDark')
tabuado_('tabua_natural', ('PlankDark', 'WoodDark', 'PlankDark'), 'PlankLight')
tabuado_('tabua_verde', ('PaintGreen', 'MossGreen', 'PaintGreen'), 'PlasterCream')
tabuado_('tabua_branca', ('PlasterWhite', 'PlasterCream', 'PlasterWhite'), 'PaintGreen', ('PlasterCream',))
estilos['zinco'] = dict(estilos['telha'], base='MetalPlate', tons=('MetalPlate', 'MetalLight', 'SteelGrayLight'), raros=('Rust',), topo='SteelGrayDark', cume='SteelGrayDark')
estilos['taubilha'] = dict(estilos['telha'], base='RoofShingle', tons=('RoofShingle', 'RoofShingleDark', 'PlankDark'), raros=('WoodLight',), topo='RoofShingleDark', cume='RoofShingleDark')
pisos.update({
    'tijoleira': dict(lado=(0.6, 0.6), tons=('Clay', 'RoofTile', 'Clay', 'Clay'), chance=0.7),
    'terra_batida': dict(lado=(2.6, 2.2), tons=('Dirt',), chance=0.0),
    'grama': dict(lado=(2.6, 2.6), tons=('MeadowGrass', 'JungleGrass'), chance=0.4),
    'tabuao': dict(lado=(2.8, 0.42), tons=('PlankDark', 'WoodLight', 'PlankDark', 'PlankLight'), chance=1.0)})
cor_piso.update(tijoleira='Clay', terra_batida='Dirt', grama='MeadowGrass', tabuao='PlankDark')
borda_piso.update(tijoleira='TimberRed', terra_batida='Dirt', grama='MeadowGrass', tabuao='WoodDark')


def limpos(o): return o.__dict__.setdefault('sem_mato', [])


def chao_batido(o, pts, cor='Dirt', y=0.035, semente=1, tons=('Clay', 'Soil')):
    limpos(o).append(('area', horario(pts), 1.0))

    def faz():
        rng, k = random.Random(semente), bloco('patio_%d' % semente)
        q = horario(pts)
        beira = []
        for (x0, z0), (x1, z1) in zip(q, q[1:] + q[:1]):
            n = max(1, round(math.hypot(x1 - x0, z1 - z0) / 2.2))
            for i in range(n):
                t = i / n
                beira.append((x0 + (x1 - x0) * t + rng.uniform(-0.45, 0.45), z0 + (z1 - z0) * t + rng.uniform(-0.45, 0.45)))
        cx, cz = sum(p[0] for p in beira) / len(beira), sum(p[1] for p in beira) / len(beira)
        fora = [(cx + (x - cx) * (1 + 0.7 / max(1, math.hypot(x - cx, z - cz))), cz + (z - cz) * (1 + 0.7 / max(1, math.hypot(x - cx, z - cz)))) for x, z in beira]
        k.k.pol([(x, y, z) for x, z in beira], cor)
        for i in range(len(beira)):
            j = (i + 1) % len(beira)
            k.k.quad((beira[i][0], y, beira[i][1]), (fora[i][0], -0.12, fora[i][1]), (fora[j][0], -0.12, fora[j][1]), (beira[j][0], y, beira[j][1]), cor)
    o.depois.append(faz)


def estradinha(o, pts, w=4.0, cor='Dirt', y=0.03, semente=1, sulcos=True):
    limpos(o).append(('linha', pts, w / 2 + 0.7))
    y += semente % 3 * 0.02

    def faz():
        rng, b = random.Random(semente), bloco('caminho_%d' % semente)
        ps = [Vector((x, 0, z)) for x, z in pts]
        linha = []
        for a, c in zip(ps, ps[1:]):
            n = max(1, round((c - a).length / 2.5))
            linha += [a.lerp(c, i / n) for i in range(n)]
        linha.append(ps[-1])
        for _ in range(2): linha = [linha[0]] + [(linha[i - 1] + linha[i] * 2 + linha[i + 1]) / 4 for i in range(1, len(linha) - 1)] + [linha[-1]]
        lados = []
        for i, p in enumerate(linha):
            d = (linha[min(i + 1, len(linha) - 1)] - linha[max(i - 1, 0)]).normalized()
            l = Vector((d.z, 0, -d.x))
            lados.append((l, w / 2 + rng.uniform(-0.3, 0.3), w / 2 + rng.uniform(-0.3, 0.3)))
        pt = lambda i, u, h: (linha[i].x + lados[i][0].x * u, h, linha[i].z + lados[i][0].z * u)
        for i in range(len(linha) - 1):
            j = i + 1
            for (u0, h0, v0), (u1, h1, v1) in zip(((-lados[i][1] - 0.6, -0.12, -lados[j][1] - 0.6), (-lados[i][1], y, -lados[j][1]), (lados[i][2], y, lados[j][2])), ((-lados[i][1], y, -lados[j][1]), (lados[i][2], y, lados[j][2]), (lados[i][2] + 0.6, -0.12, lados[j][2] + 0.6))):
                b.k.quad(pt(i, u0, h0), pt(j, v0, h0), pt(j, v1, h1), pt(i, u1, h1), cor)
            if sulcos and w > 3:
                for s in (-1, 1): b.d.quad(pt(i, s * 0.85 - 0.22, y + 0.012), pt(j, s * 0.85 - 0.22, y + 0.012), pt(j, s * 0.85 + 0.22, y + 0.012), pt(i, s * 0.85 + 0.22, y + 0.012), 'Clay')
    o.depois.append(faz)


def cerca_linha(o, pts, tipo='branca', y=0.0, nome='cerca'):
    def faz():
        for n_, ((x0, z0), (x1, z1)) in enumerate(zip(pts, pts[1:])):
            L = math.hypot(x1 - x0, z1 - z0)
            if L < 0.3: continue
            b = bloco('%s_%d_%d' % (nome, round((x0 + x1) / 48), round((z0 + z1) / 48)))
            with b.frame(x0, y, z0, math.degrees(math.atan2(x1 - x0, z1 - z0))):
                n = max(1, round(L / 2.4))
                cor, trave = {'branca': ('PlasterWhite', 'PlasterWhite'), 'arame': ('BarkGray', 'MetalDark'), 'rustica': ('WoodDark', 'BarkLight'), 'curral': ('WoodDark', 'PlankDark')}[tipo]
                ult = n + 1 if n_ == len(pts) - 2 else n
                for i in range(ult):
                    v = L * i / n
                    if tipo in ('arame', 'rustica'): b.k.tube((0, -0.4, v), (0, 1.25, v), 0.085, 0.07, 6, cor)
                    else: b.k.tijolo(-0.07, -0.4, v - 0.07, 0.07, 1.28 if tipo == 'branca' else 1.45, v + 0.07, cor)
                if tipo == 'arame':
                    for h in (0.35, 0.7, 1.05): b.d.tube((0.07, h, 0), (0.07, h, L), 0.012, sides=3, color=trave, caps=(False, False))
                elif tipo == 'rustica':
                    for h in (0.45, 0.95): b.k.tube((0, h, -0.1), (0, h + 0.03, L + 0.1), 0.055, sides=5, color=trave)
                else:
                    for h in ((0.4, 0.75, 1.1) if tipo == 'branca' else (0.3, 0.68, 1.06, 1.36)): b.k.tijolo(0.05, h - 0.065, 0, 0.1, h + 0.065, L, trave)
                b.solido(-0.07, -0.3, 0, 0.1, 1.25 if tipo != 'curral' else 1.42, L)
    o.depois.append(faz)


def porteira(o, x, z, yaw, w=5.0, tipo='branca', nome=None, cor='PlasterWhite', tinta='PaintGreen'):
    def faz():
        b = bloco('porteira')
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1):
                a = s * (w / 2 + 0.25)
                b.k.tijolo(a - 0.25, -0.4, -0.25, a + 0.25, 2.2 if nome is None else 4.0, 0.25, cor)
                b.k.tijolo(a - 0.32, 2.2 if nome is None else 4.0, -0.32, a + 0.32, 2.34 if nome is None else 4.14, 0.32, tinta)
                b.k.tijolo(a - 0.31, -0.3, -0.31, a + 0.31, 0.5, 0.31, 'StoneBlock')
                b.solido(a - 0.28, -0.4, -0.28, a + 0.28, 4.0, 0.28)
                for h in (0.3, 0.65, 1.0, 1.35): b.k.tijolo(a - s * 0.3 - 0.04, h - 0.06, 0.2, a - s * 0.3 + 0.04, h + 0.06, 0.2 + w * 0.46, 'PlankLight' if tipo != 'branca' else 'PlasterWhite')
                b.k.tijolo(a - s * 0.3 - 0.05, 0.2, 0.2 + w * 0.46, a - s * 0.3 + 0.05, 1.45, 0.3 + w * 0.46, 'WoodDark')
                b.solido(a - s * 0.3 - 0.05, 0.1, 0.25, a - s * 0.3 + 0.05, 1.4, 0.3 + w * 0.46)
            if nome:
                b.k.tijolo(-w / 2 - 0.6, 4.14, -0.12, w / 2 + 0.6, 4.4, 0.12, 'WoodDark')
                b.k.tijolo(-w * 0.42, 3.35, -0.06, w * 0.42, 4.1, 0.06, tinta)
                for g in (0, 180):
                    with b.frame(0, 0, 0, g): escrita(b, nome, 0, 3.72, 0.075, 0, 0.36, 'PlasterCream', 'k', w * 0.78)
                b.solido(-w / 2 - 0.6, 3.35, -0.12, w / 2 + 0.6, 4.4, 0.12)
                for s in (-1, 1): desenha(b, 'com_arandela', s * w * 0.3, 4.12, 0.12, 0)
                b.marca('luz', 'TorchGlow', 0, 4.3, 2.2, 0, 10, 1.5, 1.5)
    o.depois.append(faz)


def lavoura(o, tipo, x, z, w, d, yaw=0, y=0.0):
    limpos(o).append(('area', horario([(x - w / 2, z - d / 2), (x - w / 2, z + d / 2), (x + w / 2, z + d / 2), (x + w / 2, z - d / 2)]), 0.8))
    o.ponto(None, 'marca', 'lavoura_' + tipo, x, y, z, yaw, w, 0, d)


def planta_fora(o, lista):
    for i, (nome, x, z, *r) in enumerate(lista): o.poe(nome, x, z, r[0] if r else i * 67 % 360, semente=r[1] if len(r) > 1 else i)


def saia(b, fora, dentro, y0, y1, e='telha_barro', semente=3, cor='RoofTileDark', forro='forro'):
    X0, X1, Z0, Z1 = fora
    x0, x1, z0, z1 = dentro
    A, B, C, D = (X0, y0, Z1), (X1, y0, Z1), (X1, y0, Z0), (X0, y0, Z0)
    a, c, d, f = (x0, y1, z1), (x1, y1, z1), (x1, y1, z0), (x0, y1, z0)
    for i, q in enumerate(((A, B, c, a), (B, C, d, c), (C, D, f, d), (D, A, a, f))): agua(b, *q, e, seed=semente * 9 + i, forro=forro)
    for p, q in ((A, a), (B, c), (C, d), (D, f)): b.d.tube(Vector(p) + Vector((0, 0.05, 0)), Vector(q) + Vector((0, 0.05, 0)), 0.1, 0.09, 6, cor)


def pilares(c, pontos, y0, y1, g=0.12, cor='PlasterWhite', base=None):
    for x, z in pontos:
        c.solido(x - g, x + g, z - g, z + g, y0, y1, cor)
        if base: c.solido(x - g - 0.06, x + g + 0.06, z - g - 0.06, z + g + 0.06, y0, y0 + 0.3, base)


def lampadas(s, pontos, y=None, nome='com_pendente', **op):
    for i, (x, z) in enumerate(pontos):
        if y is None or s.op.get('cobre', 0) > 0: s.teto(nome, x, z, cor=op.get('cor', 'PlasterCream'), alcance=op.get('alcance', 9), forca=op.get('forca', 1.9), semente=op.get('semente', 0))
        else: s.viga_lustre(nome, x, z, y, cor=op.get('cor', 'PlasterCream'), alcance=op.get('alcance', 11), forca=op.get('forca', 2.2), semente=op.get('semente', 0))


def arandela(c, x, y, z, yaw, alcance=9.0, forca=1.2):
    def faz(b):
        with b.frame(x, y, z, yaw):
            desenha(b, 'com_arandela', 0, 0, 0, 0)
            b.marca('luz', 'TorchGlow', 0, 0.1, 1.5, 0, alcance, forca, 1.5)
    depois(c, faz)


def roda_engenho(o, c, nome, cx, eixo, z, R, meia=0.5, n=16, chapa='PlankDark', giro=14):
    def faz():
        b = bloco(nome)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            k = b.k
            ponto = lambda a, r, x: (cx + x, eixo + math.cos(a) * r, z + math.sin(a) * r)
            for x in (-meia - 0.06, meia + 0.06):
                for i in range(n):
                    a, d = math.tau * i / n, math.tau * (i + 1) / n
                    k.rings([[ponto(q, r, x + s) for r, s in ((R - 0.42, -0.06), (R - 0.05, -0.06), (R - 0.05, 0.06), (R - 0.42, 0.06))] for q in (a, d)], chapa if i % 2 else 'WoodDark', (False, False))
                for i in range(8): k.tube(ponto(math.tau * i / 8, 0.2, x), ponto(math.tau * i / 8, R - 0.3, x), 0.085, sides=6, color='WoodDark')
            for i in range(n):
                a = math.tau * (i + 0.5) / n
                k.rings([[ponto(a + s, r, x) for r, s in ((R - 0.45, 0.0), (R, 0.12), (R + 0.02, 0.15), (R - 0.43, 0.035))] for x in (-meia, meia)], 'PlankLight')
            k.tube(ponto(0, 0, -meia - 0.7), ponto(0, 0, meia + 0.7), 0.2, sides=10, color='BarkDark')
            roda_dagua(b, nome, cx, eixo, z, 0, R, meia, n, giro)
            e = bloco(nome + '_apoio')
            with e.frame(c.x, c.y0, c.z, c.yaw): e.casco([(cx + x, eixo + math.cos(math.tau * i / 12) * (R - 0.1), z + math.sin(math.tau * i / 12) * (R - 0.1)) for i in range(12) for x in (-meia - 0.1, meia + 0.1)])
    o.depois.append(faz)


def calha_alta(o, c, x, z0, z1, topo, passos, larga=0.6, cor='campo_tijolo', arcos=True, queda_=0.9, base=0.0):
    for z in passos: c.solido(x - larga - 0.12, x + larga + 0.12, z - 0.45, z + 0.45, -0.6, topo - 0.12, 'Brick' if arcos else 'WoodDark', fora=True)

    def faz(b):
        k = b.k
        for x0, x1, y0, y1 in ((-larga, larga, -0.14, 0.06), (-larga, -larga + 0.14, 0.06, 0.52), (larga - 0.14, larga, 0.06, 0.52)): k.tijolo(x + x0, topo + y0, z0, x + x1, topo + y1, z1, 'StoneBlock' if arcos else 'PlankDark')
        b.solido(x - larga, topo - 0.14, z0, x + larga, topo + 0.5, z1)
        b.a.quad((x - larga + 0.14, topo + 0.36, z1 + 0.04), (x + larga - 0.14, topo + 0.36, z1 + 0.04), (x + larga - 0.14, topo + 0.36, z0), (x - larga + 0.14, topo + 0.36, z0), 'LumeTeal')
        queda(b, x, topo + 0.36, z1 + 0.04, 0, (larga - 0.14) * 2 - 0.04, queda_, 0.7)
        if not arcos: return
        ps = sorted(passos)
        for a, d in zip(ps, ps[1:]):
            m, r = (a + d) / 2, (d - a) / 2 - 0.45
            for i in range(8):
                t0, t1 = math.pi * i / 8, math.pi * (i + 1) / 8
                y = lambda t: topo - 0.14 - 0.35 - r * 0.62 + math.sin(t) * r * 0.62
                p, q = (m - math.cos(t0) * r, y(t0)), (m - math.cos(t1) * r, y(t1))
                for s in (-1, 1):
                    f = [(x + s * (larga + 0.02), p[1], p[0]), (x + s * (larga + 0.02), topo - 0.14, p[0]), (x + s * (larga + 0.02), topo - 0.14, q[0]), (x + s * (larga + 0.02), q[1], q[0])]
                    k.quad(*(f if s > 0 else f[::-1]), 'Brick')
                k.quad((x - larga, q[1], q[0]), (x - larga, p[1], p[0]), (x + larga, p[1], p[0]), (x + larga, q[1], q[0]), 'Clay')
    depois(c, faz)


def tanque_pedra(c, x0, x1, z0, z1, agua_=0.42, alto=0.6, t=0.3, cor='StoneBlock', y=0.0, abre=None):
    if abre: c.solido(*abre, z1 - t, z1, y - 0.6, y + agua_ - 0.06, cor, fora=True)
    for q in ((x0, x1, z0, z0 + t), *(((x0, abre[0], z1 - t, z1), (abre[1], x1, z1 - t, z1)) if abre else ((x0, x1, z1 - t, z1),)), (x0, x0 + t, z0 + t, z1 - t), (x1 - t, x1, z0 + t, z1 - t)): c.solido(*q, y - 0.6, y + alto, cor, fora=True)

    def faz(b):
        b.k.quad((x0 + t, y + 0.03, z0 + t), (x0 + t, y + 0.03, z1 - t), (x1 - t, y + 0.03, z1 - t), (x1 - t, y + 0.03, z0 + t), 'MossRock')
        b.a.quad((x0 + t, y + agua_, z0 + t), (x0 + t, y + agua_, z1 - t), (x1 - t, y + agua_, z1 - t), (x1 - t, y + agua_, z0 + t), 'LumeTeal')
        tanque(b, (x0 + x1) / 2, y + agua_, (z0 + z1) / 2, (x1 - x0) / 2 - t, (z1 - z0) / 2 - t, agua_, 0, False)
    c.telhados.insert(0, lambda: roda_no_quadro(c, faz))


def roda_no_quadro(c, faz):
    with c.quadro(): faz(c.b)


def pontos_da_ronda(o, *pontos): ronda(o, *[(x, y, z) for x, y, z in pontos])


estilos['silo'] = dict(estilos['tabua'], base='SteelGrayLight', tons=('MetalLight', 'SteelGrayLight', 'MetalPlate'), raros=('MetalPlate',), moldura='SteelGrayDark', topo='SteelGrayDark', vao='SteelGrayDark', fiada=0.9, pedra=(1.4, 2.0), tinta=0.75, relevo=0.0)
estilos['silo_dentro'] = dict(estilos['silo'], base='MetalPlate', tons=('MetalPlate', 'SteelGrayLight'), raros=('Rust',))


def mansarda(c, x0, x1, z0, z1, y, dobra_, alto, e='zinco', beiral=0.5, cor='TimberRed', borda='PlasterWhite', furos=()):
    t = c.te
    X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
    m, (dx, dy) = (X0 + X1) / 2, dobra_
    meia = (X1 - X0) / 2

    def faz(b):
        a0, a1 = Z0 - beiral, Z1 + beiral
        s0 = dy / dx
        for s in (1, -1):
            pt = lambda u, v, z: (m + s * u, v, z)
            quadros = (((meia + beiral * 0.6, y - s0 * beiral * 0.6), (meia - dx, y + dy)), ((meia - dx, y + dy), (0.0, y + alto)))
            for i, ((u0, v0), (u1, v1)) in enumerate(quadros):
                p = [pt(u0, v0, a1), pt(u0, v0, a0), pt(u1, v1, a0), pt(u1, v1, a1)]
                if s < 0: p = [p[1], p[0], p[3], p[2]]
                agua(b, *p, e, seed=i * 3 + s + 5)
        with de_telhado(b): b.k.tube((m, y + alto + 0.04, a0), (m, y + alto + 0.04, a1), 0.14, sides=6, color='SteelGrayDark')
        g = 0.17
        esq = [(meia, y), (meia - dx, y + dy - g), (0, y + alto - g)]
        for z, giro in ((Z1 - t / 2, 0), (Z0 + t / 2, 180)):
            with b.frame(m, 0, z, giro):
                furo_ = next((f for f in furos if (f[0] == 'n') == (giro == 0)), None)
                if furo_ is None: pols = [[(-meia, y), (meia, y), (meia - dx, y + dy - g), (0, y + alto - g), (-meia + dx, y + dy - g)]]
                else:
                    w, h0, h1 = furo_[1:]
                    pols = [[(-meia, y), (-w, y), (-w, y + h1), (-w, y + alto - g - (alto - dy) * w / (meia - dx)), (-meia + dx, y + dy - g)], [(w, y), (meia, y), (meia - dx, y + dy - g), (w, y + alto - g - (alto - dy) * w / (meia - dx)), (w, y + h1)], [(-w, y + h1), (w, y + h1), (w, y + alto - g - (alto - dy) * w / (meia - dx)), (0, y + alto - g), (-w, y + alto - g - (alto - dy) * w / (meia - dx))]]
                    if h0 > 0.01: pols.append([(-w, y), (w, y), (w, y + h0), (-w, y + h0)])
                for pol in pols:
                    b.k.chapa(pol, -t / 2, t / 2, cor)
                    b.k.chapa(pol, -t / 2 - 0.03, -t / 2, 'PlankDark')
                    b.casco([(u, v, zz) for u, v in pol for zz in (-t / 2, t / 2)])
                n = round(meia * 2 / 0.5)
                for i in range(1, n):
                    u = -meia + 2 * meia * i / n
                    a = abs(u)
                    topo = y + dy - g + (alto - dy) * (1 - a / (meia - dx)) if a < meia - dx else y + (dy - g) * (meia - a) / dx
                    if furo_ and a < furo_[1] + 0.12: continue
                    if topo - y > 0.2: b.d.tijolo(u - 0.035, y, t / 2, u + 0.035, topo - 0.05, t / 2 + 0.03, 'TimberRedDark' if cor == 'TimberRed' else 'WoodDark', sem='t')
                for p, q in (((meia, y), esq[1]), (esq[1], esq[2])):
                    for s in (1, -1): b.k.viga((p[0] * s, p[1] - 0.2, t / 2 + 0.05), (q[0] * s, q[1] - 0.2, t / 2 + 0.05), 0.26, 0.1, borda, 0, 90)
                if furo_:
                    w, h0, h1 = furo_[1:]
                    for u0, v0, u1, v1 in ((-w - 0.14, y + h0 - 0.14, -w, y + h1 + 0.14), (w, y + h0 - 0.14, w + 0.14, y + h1 + 0.14), (-w, y + h1, w, y + h1 + 0.14), (-w, y + h0 - 0.14, w, y + h0)): b.k.tijolo(u0, v0, t / 2, u1, v1, t / 2 + 0.07, borda)
        k = max(1, round((Z1 - Z0) / 3.0))
        for i in range(1, k):
            z = Z0 + (Z1 - Z0) * i / k
            for s in (1, -1):
                b.d.viga((m + s * (meia - 0.4), y - 0.1, z), (m + s * (meia - dx - 0.12), y + dy - 0.45, z), 0.16, 0.2, 'WoodDark', 0)
                b.d.viga((m + s * (meia - dx - 0.12), y + dy - 0.45, z), (m, y + alto - 0.5, z), 0.16, 0.2, 'WoodDark', 0)
            b.d.viga((m - meia + dx, y + dy - 0.55, z), (m + meia - dx, y + dy - 0.55, z), 0.16, 0.2, 'WoodDark', 0)
    depois(c, faz)


def cata_vento(o, x, z, alto=9.0, raio=1.7, yaw=20, cor='ClothRed', nome='catavento'):
    def faz():
        b = bloco(nome + '_torre')
        for sx in (-1, 1):
            for sz in (-1, 1):
                b.k.tube((x + sx * 1.35, -0.3, z + sz * 1.35), (x + sx * 0.22, alto, z + sz * 0.22), 0.07, sides=5, color='SteelGrayLight')
                b.k.tijolo(x + sx * 1.35 - 0.25, -0.4, z + sz * 1.35 - 0.25, x + sx * 1.35 + 0.25, 0.2, z + sz * 1.35 + 0.25, 'Concrete')
                b.casco([(x + sx * 1.35 + a, 0, z + sz * 1.35 + c) for a in (-0.1, 0.1) for c in (-0.1, 0.1)] + [(x + sx * 0.7 + a, alto / 2, z + sz * 0.7 + c) for a in (-0.1, 0.1) for c in (-0.1, 0.1)])
        meia = lambda y: 1.35 + (0.22 - 1.35) * y / alto
        for i in range(5):
            y, y1 = 0.4 + i * alto / 5.3, 0.4 + (i + 1) * alto / 5.3
            w, w1 = meia(y), meia(y1)
            for g in range(4):
                with b.frame(x, 0, z, g * 90):
                    b.d.tube((-w1, y1, w1), (w1, y1, w1), 0.035, sides=4, color='SteelGrayDark')
                    b.d.tube((-w, y, w), (w1, y1, w1), 0.022, sides=4, color='SteelGrayDark', caps=(False, False))
        b.k.tijolo(x - 0.5, alto - 0.08, z - 0.5, x + 0.5, alto + 0.02, z + 0.5, 'PlankDark')
        eixo = alto + 0.45
        with b.frame(x, eixo, z, yaw):
            b.k.torneia([(0.12, -0.5), (0.17, -0.4), (0.17, 0.3), (0.1, 0.36)], 'SteelGrayDark', 10, (0, 0, 0), 'z')
            b.k.tube((0, 0, -0.4), (0, 0.05, -2.0), 0.035, sides=5, color='SteelGrayDark')
            with b.frame(0, 0, 0, 90): b.k.chapa([(1.5, -0.08), (2.5, -0.55), (2.32, 0.03), (2.5, 0.62), (1.5, 0.16)], -0.012, 0.012, cor)
        r = bloco(nome)
        with r.frame(x, eixo, z, yaw):
            r.k.torneia([(0.2, 0.36), (0.22, 0.42), (0.12, 0.52)], 'SteelGrayDark', 12, (0, 0, 0), 'z')
            n = 16
            for i in range(n):
                a = math.tau * i / n
                p = lambda r_, d, zz: (math.sin(a + d) * r_, math.cos(a + d) * r_, zz)
                r.k.face([p(raio * 0.36, -0.12, 0.38), p(raio, -0.13, 0.36), p(raio, 0.13, 0.52), p(raio * 0.36, 0.12, 0.46)], ('PlasterWhite', cor)[i % 2], both=True)
            for q in (0.4, 0.92): r.d.argola((0, 0, 0.44), raio * q, 0.018, 'SteelGrayDark', 20, 'z', 3)
        r.marca('gira', nome, x, eixo, z, yaw, 75, 1)
        for s in (-1, 1): b.d.tube((x + s * 0.18, 0, z + 1.42), (x + s * 0.16, alto, z + 0.3), 0.025, sides=4, color='SteelGrayDark')
        for i in range(1, round(alto / 0.42)):
            y = i * 0.42
            b.d.tube((x - 0.18, y, z + 1.42 - 1.12 * y / alto), (x + 0.18, y, z + 1.42 - 1.12 * y / alto), 0.016, sides=4, color='SteelGrayDark', caps=(False, False))
        b.k.tube((x, -0.2, z), (x, alto, z), 0.05, sides=6, color='MetalPlateDark')
    o.depois.append(faz)
    o.ponto(None, 'tronco', '', x, 0, z, 0, 2.2)


def lustra(s, pontos, nome='com_globo', **op):
    for x, z in pontos: s.teto(nome, x, z, cor='PlasterCream', alcance=op.get('alcance', 8.5), forca=op.get('forca', 1.5), semente=op.get('semente', 0))


barril_, sacos_, tonel_, arvore_, estante_ = leve('barril', 0.5), leve('sacos_pilha', 0.55), leve('ic_barril_tonel', 0.6), 'ic_arvore', leve('estante_livros', 0.6)


def perto_da_linha(pts, x, z):
    menor = 99.0
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        dx, dz = x1 - x0, z1 - z0
        k = min(1, max(0, ((x - x0) * dx + (z - z0) * dz) / max(1e-6, dx * dx + dz * dz)))
        menor = min(menor, math.hypot(x - x0 - dx * k, z - z0 - dz * k))
    return menor


def mato(o, raio_, n=260, semente=1, flores=('BlossomYellow', 'EyeWhite', 'BlossomPink'), menos=(), alto=1.0):
    def livre_(x, z, r):
        for tipo, pts, folga in limpos(o):
            if tipo == 'area' and dentro_de(pts, x, z): return False
            if perto_da_linha(pts + pts[:1] if tipo == 'area' else pts, x, z) < (r if tipo == 'area' else folga + r): return False
        if any(x0 < x < x1 and z0 < z < z1 for x0, x1, z0, z1 in menos) or o.terreno(x, z) < -0.35: return False
        for c in o.corpos:
            v = c.volta @ Vector((x, 0, z))
            for s in c.salas.values():
                if s.y + c.y0 > 2.4: continue
                if c.polar and math.hypot(v.x, v.z) < s.caixa[3] + 0.8 or not c.polar and s.caixa[0] - 0.8 < v.x < s.caixa[1] + 0.8 and s.caixa[2] - 0.8 < v.z < s.caixa[3] + 0.8: return False
        if any(o.cheio(x + a * r * 1.5, 0.3 + o.terreno(x, z), z + c * r * 1.5) for a in (-1, 0, 1) for c in (-1, 0, 1)): return False
        return not any(q.lim[0] - r < x < q.lim[1] + r and q.lim[2] - r < z < q.lim[3] + r and q.y0 < 0.6 for q in o.itens)

    def faz():
        rng, feitos, voltas = random.Random(semente * 31), 0, 0
        while feitos < n and voltas < n * 6:
            voltas += 1
            a, r = rng.uniform(0, math.tau), raio_ * math.sqrt(rng.uniform(0.02, 1))
            x, z = math.sin(a) * r, math.cos(a) * r
            if ruido(x * 0.09 + semente, z * 0.09) < rng.uniform(-0.4, 0.15): continue
            grande = feitos % 9 == 0
            if not livre_(x, z, 0.75 if grande else 0.35): continue
            feitos += 1
            y, b = o.terreno(x, z) - 0.06, bloco('mato_%d_%d' % (round(x / 24), round(z / 24)))
            if grande:
                for q in range(3):
                    p, g = (x + rng.uniform(-0.4, 0.4), y + 0.3, z + rng.uniform(-0.4, 0.4)), rng.uniform(0.35, 0.6) * alto
                    b.d.blob(p, (g, g * 0.8, g), ('BushGreen', 'LeafMid', 'LeafDark')[(feitos + q) % 3], 0, 0.22, feitos * 3 + q)
                    for k in range(5):
                        d = Vector((rng.uniform(-1, 1), rng.uniform(0.1, 1), rng.uniform(-1, 1))).normalized()
                        m, lado = Vector(p) + d * g * 0.8, d.cross(Vector((0, 1, 0.2))).normalized() * 0.09
                        b.d.face([m - lado, m + d * 0.26, m + lado], ('LeafLight', 'LeafMid')[k % 2], both=True)
                continue
            for q in range(5):
                g, h = q * 1.2566 + rng.uniform(0.1, 0.9), rng.uniform(0.25, 0.55) * alto
                u, v = math.cos(g), math.sin(g)
                b.d.face([(x + v * 0.05, y, z - u * 0.05), (x - v * 0.05, y, z + u * 0.05), (x + u * h * 0.55, y + h, z + v * h * 0.55)], ('JungleGrass', 'MeadowGrass', 'GrassMid', 'CropGreen')[(q + feitos) % 4], both=True)
            if feitos % 4 == 1:
                cor = flores[(feitos // 4) % len(flores)]
                for q in range(3):
                    u, v, h = x + rng.uniform(-0.25, 0.25), z + rng.uniform(-0.25, 0.25), rng.uniform(0.3, 0.5)
                    b.d.face([(u - 0.012, y, v), (u + 0.012, y, v), (u, y + h, v)], 'JungleGrassDark', both=True)
                    b.d.torneia([(0.01, 0), (0.07, 0.03), (0.02, 0.05)], cor, 5, (u, y + h - 0.02, v))
    o.depois.append(faz)


def trepadeira(c, pontos, cores=('LeafDark', 'BushGreen', 'LeafMid'), flor='BlossomPink', semente=1):
    def faz(b):
        rng = random.Random(semente)
        for x, topo, z, yaw, w, h in pontos:
            with b.frame(x, topo, z, yaw):
                for i in range(round(w * h * 11)):
                    u = rng.uniform(-1, 1)
                    v = -h * rng.random() ** 1.5 * (1 - 0.55 * u * u)
                    s, a = rng.uniform(0.13, 0.21), rng.uniform(-0.6, 0.6)
                    p, cor = Vector((u * w / 2, v + 0.1, 0.05 + rng.uniform(0, 0.1))), flor if flor and rng.random() < 0.28 else cores[i % 3]
                    b.d.face([p + Vector((-s * 0.5, 0.0, 0)), p + Vector((s * math.sin(a), -s * 1.1, 0.07)), p + Vector((s * 0.5, 0.05, 0.02)), p + Vector((0, s * 0.55, 0.0))], cor)
                for i in range(max(2, round(w * 1.4))): b.d.blob((-w / 2 + w * (i + 0.5) / max(2, round(w * 1.4)), 0.12, -0.05), (0.34, 0.2, 0.26), cores[i % 3], 0, 0.25, i)
    depois(c, faz)
