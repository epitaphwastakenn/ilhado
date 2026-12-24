from ZM_tundra_obra import *
import ZM_tundra_planta as tp
import ZM_tundra_moveis as moveis
import ZM_tundra_acabamento as acabamento
import ZM_tundra_povoa as povoa
import ZM_tundra_cenas as cenas
import ZM_tundra_ruina as ruina
from ZM_tundra_planta import n2, n1, t0, a1, a2, a3, nucleo, torre

partes = {}
tranca = ('azul', 'amarelo', 'vermelho')


def r(nome):
    if nome not in partes: partes[nome] = (Kit('malha;' + nome), Kit('vidro;' + nome), Kit('brilho;' + nome))
    return partes[nome]


def parte(sala, resto=''):
    if sala not in tp.area_de: return r('marco_' + sala)
    a = tp.area_de[sala]
    return r(a + ('' if a == sala and not resto else '.' + sala + resto))


def fecha_partes():
    for nome, (k, v, g) in partes.items():
        k.bake(34)
        v.bake()
        g.bake()
    partes.clear()


def feixe_luz(k, g, x, y, z, yaw=0, cor='Flash', alcance=9, forca=2.0, pisca=0.15, vel=1.5, comp=1.5, aceso=True, haste=0.0):
    with k.frame(x, y, z, yaw):
        if haste > 0:
            for s in (-1, 1): k.tube((s * comp * 0.36, 0, 0), (s * comp * 0.36, -haste, 0), 0.012, None, 5, 'MetalDark')
        k.box((0, -haste - 0.035, 0), (comp, 0.07, 0.2), 'MetalPlate', bevel=0.012)
        for s in (-1, 1): k.box((s * (comp / 2 - 0.04), -haste - 0.095, 0), (0.06, 0.07, 0.15), 'MetalPlateDark')
        alvo = g if aceso else k
        alvo.push(k.m)
        for s in (-1, 1): alvo.tube((-comp / 2 + 0.07, -haste - 0.1, s * 0.045), (comp / 2 - 0.07, -haste - 0.1, s * 0.045), 0.026, None, 7, cor if aceso else 'ClothGray')
        alvo.stack.pop()
        q = k.m @ Vector((0, -haste - 0.4, 0))
    if aceso: spot('luz', q.x, q.y, q.z, pisca * 100, (alcance, forca, vel), cor)


def emergencia(k, g, x, y, z, yaw=0, cor='Red', alcance=6, forca=1.6, vel=1.2, pisca=0.5):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.03), (0.26, 0.2, 0.06), 'MetalDark', bevel=0.012)
        g.push(k.m)
        g.tube((0, 0, 0.055), (0, 0, 0.13), 0.075, 0.06, 9, cor)
        g.stack.pop()
        for s in (-1, 1): k.path([(s * 0.09, -0.08, 0.055), (s * 0.09, -0.06, 0.16), (s * 0.09, 0.06, 0.16), (s * 0.09, 0.08, 0.055)], 0.008, 4, 'MetalDark', smooth=False)
        q = k.m @ Vector((0, 0, 0.45))
    spot('luz', q.x, q.y, q.z, pisca * 100, (alcance, forca, vel), cor)


def telhas_de_neve():
    k = r('marco_neve')[0]
    def manta(x0, x1, z0, z1, y, h=0.26, semente=1, recuo=0.35):
        rng = random.Random(semente)
        nx, nz = max(2, round((x1 - x0) / 3.2)), max(2, round((z1 - z0) / 3.2))
        xs = [x0 + recuo + (x1 - x0 - recuo * 2) * i / nx for i in range(nx + 1)]
        zs = [z0 + recuo + (z1 - z0 - recuo * 2) * i / nz for i in range(nz + 1)]
        topo = {}
        for i in range(nx + 1):
            for j in range(nz + 1):
                beira = i in (0, nx) or j in (0, nz)
                topo[i, j] = k.vert((xs[i], y + (0.05 if beira else h * rng.uniform(0.75, 1.35)), zs[j]))
        faces = []
        for i in range(nx):
            for j in range(nz):
                q = [topo[i, j], topo[i, j + 1], topo[i + 1, j + 1], topo[i + 1, j]]
                f = k.bm.faces.new(q)
                f.material_index = k.slot('Snow' if rng.random() < 0.8 else 'SnowMid')
                faces.append(f)
        beirada = [(i, 0) for i in range(nx + 1)] + [(nx, j) for j in range(1, nz + 1)] + [(i, nz) for i in range(nx - 1, -1, -1)] + [(0, j) for j in range(nz - 1, 0, -1)]
        base_ = {c: k.vert((topo[c].co.x, y - 0.02, topo[c].co.z)) for c in beirada}
        for a, b in zip(beirada, beirada[1:] + beirada[:1]):
            f = k.bm.faces.new([topo[a], topo[b], base_[b], base_[a]])
            f.material_index = k.slot('SnowMid')
            faces.append(f)
        k.closed(faces)
    manta(-40.5, -30.0, 14.6, 33, 15.2, semente=1)
    manta(-11.6, 24.5, 14.6, 33, 15.2, semente=2)
    manta(-30.0, -11.6, 31.0, 33, 15.2, semente=3)
    manta(-30.0, -24.2, 28.3, 31.0, 15.2, semente=4)
    manta(-30.0, -26.9, 26.0, 28.9, 15.2, semente=12)
    manta(-30.0, -22.6, 14.6, 18.8, 15.2, semente=5)
    manta(-31.2, 18.2, 0.8, 14.2, 13.9, semente=6)
    manta(18.2, 24.5, 0.8, 14.2, 9.5, semente=7)
    manta(-42.5, -16.6, -27, 0.4, 12.2, semente=8)
    manta(24.6, 45.5, 6, 30, 9.5, semente=9)
    manta(-16.5, 4.6, -9.2, 0.5, 27.0, semente=10)
    manta(-16.5, -12.4, -22.8, -9.2, 27.0, semente=11)


def fachada():
    k, v, g = r('marco_fachada')
    def beiral(x0, x1, z0, z1, y, cor='ConcreteDark', h=0.5, sai=0.22, lados='nsol'):
        e = 0.3
        if 'n' in lados: k.box(((x0 + x1) / 2, y + h / 2 - 0.25, z1 + sai / 2 - e / 2), (x1 - x0 + sai * 2, h, e + sai), cor, bevel=0.04)
        if 's' in lados: k.box(((x0 + x1) / 2, y + h / 2 - 0.25, z0 - sai / 2 + e / 2), (x1 - x0 + sai * 2, h, e + sai), cor, bevel=0.04)
        zc, zl = (z0 + z1) / 2, z1 - z0 - e * 2 + 0.02
        if 'l' in lados: k.box((x1 + sai / 2 - e / 2, y + h / 2 - 0.25, zc), (e + sai, h, zl), cor, bevel=0.04)
        if 'o' in lados: k.box((x0 - sai / 2 + e / 2, y + h / 2 - 0.25, zc), (e + sai, h, zl), cor, bevel=0.04)
    beiral(-40.5, 24.5, 14.2, 33.0, 15.2, lados='nlo')
    beiral(24.5, 45.5, 6.0, 30.0, 9.5, lados='nsl')
    beiral(-42.5, -16.5, -27.0, 0.5, 12.2, lados='so')
    for i in range(11):
        x = -40.0 + i * 6.4
        k.box((x, 7.3, 33.2), (0.9, 15.2, 0.46), 'Concrete', bevel=0.05, solid=True)
        k.box((x, 0.5, 33.29), (1.1, 1.2, 0.56), 'ConcreteDark', bevel=0.05)
    for x in (29.6, 35.4, 39.6, 45.0):
        k.box((x, 4.6, 30.16), (0.7, 9.4, 0.36), 'Concrete', bevel=0.04, solid=True)
    k.box((-8.0, 3.7, 33.12), (63.0, 0.34, 0.28), 'LabTeal')
    k.box((-8.0, 14.0, 33.12), (63.0, 0.5, 0.28), 'LabTeal')
    for i in range(6):
        z = -30.5 + i * 6.0
        k.box((-16.72, 13.4 if z > -27 else 13.4, z), (0.5, 27.0, 0.8), 'ConcreteDark', bevel=0.05, solid=z < -27)
    for z, h in ((-4.5, 26.6), (-10.6, 22.6)): k.box((16.72, h / 2, z), (0.5, h, 0.8), 'ConcreteDark', bevel=0.05, solid=True)
    for x in (-13.0, -8.0):
        k.box((x, 13.4, -34.2), (0.8, 27.0, 0.46), 'ConcreteDark', bevel=0.05, solid=True)
    for y0 in (24.6,):
        k.box((-16.6, y0, -16.75), (0.28, 1.0, 34.6), 'HullRed')
        k.box((-10.9, y0, -34.1), (11.5, 1.0, 0.28), 'HullRed')
        k.box((16.6, y0, -4.4), (0.28, 1.0, 9.6), 'HullRed')
        k.box((0.0, y0, 0.6), (33.2, 1.0, 0.3), 'HullRed')
    for x in (-39.0, -33.0, -27.0, -21.5): k.box((x, 6.0, -27.16), (0.7, 12.0, 0.36), 'ConcreteDark', bevel=0.05, solid=True)
    for z in (-26.0, -17.4, -9.2, -1.0): k.box((-42.66, 6.0, z), (0.36, 12.0, 0.7), 'ConcreteDark', bevel=0.05, solid=True)
    with k.frame(37.5, 0, 30.0):
        k.box((0, 3.5, 1.9), (9.4, 0.34, 4.0), 'Concrete', bevel=0.05, solid=True)
        k.box((0, 3.52, 3.94), (9.5, 0.6, 0.16), 'ConcreteDark', bevel=0.02)
        for s in (-1, 1):
            k.box((s * 4.1, 1.65, 3.4), (0.42, 3.4, 0.42), 'Concrete', bevel=0.04, solid=True)
            k.box((s * 4.1, 0.25, 3.4), (0.6, 0.5, 0.6), 'ConcreteDark', bevel=0.04)
        k.box((0, 0.06, 2.4), (8.6, 0.16, 4.7), 'ConcreteDark', solid=True)
        k.box((0, 4.44, 3.84), (8.9, 1.36, 0.1), 'LabTeal', bevel=0.02)
        letreiro(k, 'USINA AURORA', 0, 4.04, 3.885, 0, 0.85, 'EyeWhite')


def reator_quebrado():
    k = r('marco_reator')[0]
    rng = random.Random(8)
    lista = tp.brecha_leste + [(-9.4, -8.6, 26.9)]
    for i, (z0, z1, h) in enumerate(tp.brecha_leste):
        prox = lista[i + 1][2]
        if prox - h < 0.4: continue
        base_ = h - 0.12
        a, b = z0 + 0.02, z1 + 0.12
        sobe = prox - h
        pts = [(a, base_), (b, base_), (b, h + sobe * rng.uniform(0.72, 0.95)), (z1 - (z1 - z0) * 0.3, h + sobe * rng.uniform(0.35, 0.6)), (z0 + (z1 - z0) * 0.42, h + sobe * rng.uniform(0.2, 0.34)), (a, h + rng.uniform(0.02, 0.2))]
        quebrado(k, 'x', 16.25, 0.46, pts, 'Concrete', 'ConcreteDark')
        if h > 1: k.solid(k.m, [(16.25 + s * 0.23, y, z) for s in (-1, 1) for z, y in ((a, base_), (b, base_), (b, h + sobe * 0.7))])
        for q in range(3):
            z = z0 + (z1 - z0) * (0.2 + 0.3 * q)
            y = h + sobe * (0.1 + 0.3 * q)
            k.path([(16.25, y - 0.7, z), (16.25 + rng.uniform(-0.1, 0.1), y + 0.4, z), (16.25 + rng.uniform(-0.5, 0.5), y + rng.uniform(0.7, 1.2), z - rng.uniform(0.1, 0.5))], 0.024, 4, 'Rust', smooth=False)
    lista = tp.brecha_sul + [(-7.0, -4.8, 26.9)]
    for i, (x0, x1, h) in enumerate(tp.brecha_sul):
        prox = lista[i + 1][2]
        sobe = prox - h
        a, b, base_ = x0 - 0.12, x1 - 0.02, h - 0.12
        pts = [(b, base_), (a, base_), (a, h + sobe * rng.uniform(0.72, 0.95)), (x0 + (x1 - x0) * 0.32, h + sobe * rng.uniform(0.35, 0.6)), (x0 + (x1 - x0) * 0.62, h + sobe * rng.uniform(0.18, 0.32)), (b, h + rng.uniform(0.02, 0.2))]
        quebrado(k, 'z', -33.75, 0.46, pts, 'Concrete', 'ConcreteDark')
        for q in range(3):
            x = x1 - (x1 - x0) * (0.2 + 0.3 * q)
            y = h + sobe * (0.1 + 0.3 * q)
            k.path([(x, y - 1.1, -33.75), (x, y + 0.4, -33.75 + rng.uniform(-0.1, 0.1)), (x + rng.uniform(0.1, 0.5), y + rng.uniform(0.7, 1.2), -33.75 + rng.uniform(-0.5, 0.5))], 0.024, 4, 'Rust', smooth=False)


def molduras(p, portas=True):
    for n, v in enumerate(p.vaos):
        nome = p.objeto_do_vao(v)
        k, vd, g = parte('vaos' if 'fora' in (v.a, v.b) else nome)
        if v.tipo in ('janela', 'vidro'):
            janela(k, vd, v, quebra=2.0 if v.a == v.b else 0.0 if v.tipo == 'vidro' else 0.5, semente=n, cheio=v.tipo == 'vidro' and v.a != v.b)
            continue
        if v.tipo not in tranca: moldura(k, v, soleira=v.a != v.b)
        x, _, z = v.centro
        y = v.caixa[2]
        reto = 90 if v.eixo == 'x' else 0
        if v.tipo == 'guiche': continue
        if v.tipo in tranca:
            segredo = {'azul': 'azul', 'amarelo': 'amarela', 'vermelho': 'vermelha'}[v.tipo]
            spot('porta', x, y, z, reto if v.a == segredo else reto + 180, (v.largura, v.altura, 0), v.tipo)
            continue
        folha_ = 'limpa' if v.tipo == 'limpa' else tp.folhas.get(tuple(sorted((v.a, v.b))))
        if folha_:
            fora_ = v.b if v.a.startswith('limpa') else v.a if v.b.startswith('limpa') else None
            spot('folha', x, y + 0.012, z, reto + (180 if fora_ == v.a else 0), (v.largura - 0.14, v.altura - 0.08, 0), folha_)
        else: spot('passa', x, y, z, reto, (v.largura - 0.16, v.altura - 0.08, v.fundo + 1.4), (v.a + '-' + v.b))


def escadas():
    k, v, g = parte('escada_l')
    x = 16.0
    for y0, y1 in ((n1, t0), (t0, a1), (a1, a2)): escada_dupla(k, x, 8.9, 180, y0, y1, 1.58, 0.2)
    for y in (t0, a1, a2): k.box((x, y - 0.13, 9.8), (3.4, 0.26, 1.8), 'ConcreteDark', solid=True, top='Concrete')
    corrimao(k, (16.05, a2, 8.95), (17.65, a2, 8.95), 1.0)
    emergencia(k, g, 17.68, n1 + 2.5, 9.7, 270, 'Red', 5.5, 2.4)
    for y, cor in ((t0, 'Red'), (a1, 'Flash'), (a2, 'Red')): emergencia(k, g, 14.32, y + 2.5, 9.6, 90, cor, 6.5 if cor == 'Flash' else 5.0, 2.4)
    k, v, g = parte('escada_o')
    x = -27.7
    for y0, y1 in ((n2, n1), (n1, t0), (t0, a1), (a1, a2)): escada_dupla(k, x, 8.9, 180, y0, y1, 1.58, 0.2)
    for y in (n1, t0, a1, a2): k.box((x, y - 0.13, 9.8), (3.4, 0.26, 1.8), 'ConcreteDark', solid=True, top='Concrete')
    corrimao(k, (-27.65, a2, 8.95), (-26.05, a2, 8.95), 1.0)
    for y, cor in ((n2, 'Red'), (n1, 'Red'), (t0, 'Flash'), (a1, 'Red'), (a2, 'Flash')): emergencia(k, g, -29.38, y + 2.7, 10.35 if y < a1 else 8.0, 90, cor, 6.5 if cor == 'Flash' else 5.0, 2.4)
    k, v, g = parte('escada_r')
    escada_dupla(k, 13.2, -7.2, 180, n2, n1, 1.48, 0.2, patamar=1.6, guia='LabTeal')
    k.box((13.2, n1 - 0.13, -5.545), (3.2, 0.26, 3.29), 'ConcreteDark', solid=True, top='SlateDark')
    corrimao(k, (13.2, n1, -7.14), (14.74, n1, -7.14), 1.0, 'LabTeal')
    emergencia(k, g, 13.7, n1 + 2.2, -3.92, 180, 'Red', 6.5, 2.0)
    k, v, g = parte('saguao')
    degraus(k, 43.7, 28.16, 180, t0, a1, 1.9, 0.29, 'Marble', 'PlasterCream', 'TimberRed')
    corrimao(k, (42.72, t0 + 0.24, 27.96), (42.72, a1 + 0.02, 21.25), 1.0, 'Brass', 'MetalDark', rodape=False)
    corrimao(k, (30.7, a1, 21.12), (42.72, a1, 21.12), 1.0, 'Brass', 'MetalDark')


def turboset(k, x, z, y, inteiro=True, semente=1):
    with k.frame(x, y, z):
        def tampa(x0, x1, raio, cor, cinta='MetalPlateDark', nervuras=0, achata=1.0):
            n = 18
            arco = lambda xx, q, baixo=2: [(xx, raio * q * achata * math.sin(math.pi * s / n) + 0.55 - baixo * 0.02, raio * q * math.cos(math.pi * s / n)) for s in range(n + 1)]
            b = 0.16
            k.rings([arco(x0, 0.86), arco(x0 + b, 1), arco(x1 - b, 1), arco(x1, 0.86)], cor, (True, True), True)
            for i in range(nervuras):
                xx = x0 + b + (i + 0.5) * (x1 - x0 - b * 2) / nervuras
                k.rings([arco(xx - 0.06, 1.0, 1), arco(xx - 0.05, 1.05, 1), arco(xx + 0.05, 1.05, 1), arco(xx + 0.06, 1.0, 1)], cinta, (True, True), False)
            k.box(((x0 + x1) / 2, 0.44, 0), (x1 - x0 + 0.1, 0.24, raio * 2 + 0.36), cinta, bevel=0.03)
            for s in (-1, 1):
                for i in range(max(2, round((x1 - x0) / 0.5))): k.tube((x0 + 0.25 + i * 0.5, 0.553, s * (raio + 0.09)), (x0 + 0.25 + i * 0.5, 0.63, s * (raio + 0.09)), 0.045, None, 6, 'MetalLight')
            k.solid(k.m, [(xx, yy, s * raio * q) for xx in (x0, x1) for s in (-1, 1) for yy, q in ((0, 1.05), (0.55, 1.05), (0.55 + raio * achata * 0.72, 0.72), (0.55 + raio * achata, 0.25))])
        k.box((0, 0.16, 0), (15.0, 0.32, 5.6), 'ConcreteDark', bevel=0.05, solid=True)
        tampa(-6.6, -4.2, 1.0, 'LabTeal', nervuras=2)
        tampa(-3.6, -0.2, 2.1, 'LabWhite', nervuras=3, achata=0.92)
        tampa(0.4, 1.9, 0.9, 'LabTeal', nervuras=1)
        tampa(2.6, 6.1, 1.45, 'MetalPlate', 'LabTeal', nervuras=6)
        tampa(6.4, 7.1, 0.7, 'LabTeal')
        for a, b in ((-4.25, -3.55), (-0.25, 0.45), (1.85, 2.65), (6.05, 6.45)): k.tube((a, 0.62, 0), (b, 0.62, 0), 0.3, None, 12, 'MetalLight')
        k.path([(-5.4, 1.5, 0), (-5.4, 2.6, 0), (-4.9, 3.05, 0), (-3.0, 3.05, 0), (-2.2, 2.9, 0), (-2.0, 2.42, 0)], 0.34, 12, 'Airliner')
        for px, py in ((-5.4, 2.0), (-3.9, 3.05)): k.tube((px, py - (0.06 if px < -5 else 0), 0) if px < -5 else (px - 0.06, py, 0), (px, py + 0.06, 0) if px < -5 else (px + 0.06, py, 0), 0.42, None, 12, 'HullRed')
        for s in (-1, 1): k.box((-1.9, 1.0, 2.33 * s), (1.6, 0.86, 0.46), 'LabWhite', bevel=0.06)
        k.box((-1.9, 1.5, 1.95), (0.9, 0.34, 0.02), 'HullRed')


def pedestal(k, x, z, y1):
    for sx in (-6.4, -2.2, 2.2, 6.4):
        for sz in (-2.2, 2.2): k.box((x + sx, (t0 + y1) / 2 - 0.35, z + sz), (1.0, y1 - t0 - 0.7, 1.0), 'ConcreteDark', bevel=0.06, solid=True)
    k.box((x, y1 - 0.36, z), (15.2, 0.72, 5.8), 'Concrete', bevel=0.05, solid=True)


def condensador(k, x, z):
    with k.frame(x, t0, z):
        k.box((0, 1.75, 0), (5.2, 2.7, 3.0), 'LabTeal', bevel=0.12, solid=True)
        for sx in (-1.9, 1.9):
            for sz in (-1, 1): k.box((sx, 0.2, sz), (0.7, 0.42, 0.7), 'ConcreteDark', bevel=0.03)
        for i in range(4): k.box((-1.95 + i * 1.3, 1.75, 0), (0.12, 2.86, 3.16), 'MetalPlateDark')
        for s in (-1, 1):
            k.tube((s * 2.6, 1.75, 0), (s * 3.0, 1.75, 0), 1.05, 0.92, 16, 'MetalPlate')
            k.tube((s * 3.0, 1.75, 0), (s * 3.06, 1.75, 0), 1.02, None, 16, 'MetalPlateDark')
            k.solid(k.m, [(s * q, 1.75 + a * 0.95, b * 0.95) for q in (2.6, 3.06) for a in (-1, 1) for b in (-1, 1)])


def turbinas():
    k, v, g = parte('turbina')
    m, mv, mg = parte('turbina', '_m')
    zc = 24.6
    aberto = [(5.8, 22.2, 21.4, 27.8), (-11.0, 4.6, 21.4, 27.8), (10.3, 17.2, 30.3, 32.2)]
    laje(k, -12.2, 24.04, 14.4, 32.54, a1, 0.24, 'StoneDust', aberto, teto='ConcreteDark', lado='ConcreteDark')
    laje(k, -40.04, -12.2, 14.4, 18.2, a1, 0.24, 'StoneDust', (), teto='ConcreteDark', lado='ConcreteDark')
    for x in (23.0, 16.6, 10.2, 3.8, -2.6, -11.8, -18.6, -25.6, -32.6):
        pilar_i(k, x, 17.95, t0, a1 - 0.24 - 0.5, 0, 0.36)
    viga_i(k, (-39.98, a1 - 0.5, 17.95), (23.98, a1 - 0.5, 17.95), 0.5, 0.24)
    for x in (22.9, 16.6, 10.2, 3.8, -2.6, -11.8): pilar_i(k, x, 29.6, t0, a1 - 0.24 - 0.5, 0, 0.36)
    viga_i(k, (-12.1, a1 - 0.5, 29.6), (23.98, a1 - 0.5, 29.6), 0.5, 0.24)
    for x in (14.0, -3.2):
        pedestal(k, x, zc, a1 + 0.0)
        turboset(m, x, zc, a1, True)
        condensador(m, x - 1.9, zc)
    for x0, x1 in ((5.8, 22.2), (-11.0, 4.6)):
        for z, s in ((21.4, -1), (27.8, 1)): corrimao(k, (x0 - 0.1, a1, z + s * 0.1), (x1 + 0.1, a1, z + s * 0.1))
        for x, s in ((x0, -1), (x1, 1)): corrimao(k, (x + s * 0.1, a1, 21.3), (x + s * 0.1, a1, 27.9))
    degraus(k, 10.45, 31.3, 90, t0, a1, 1.7, 0.28, 'MetalPlate', 'MetalPlateDark')
    corrimao(k, (10.5, t0 + 0.23, 30.5), (17.15, a1, 30.5), 1.0, rodape=False)
    corrimao(k, (10.2, a1, 30.2), (17.3, a1, 30.2))
    corrimao(k, (10.2, a1, 30.2), (10.2, a1, 32.45))
    corrimao(k, (-40.0 + 0.1, a1, 18.12), (-31.3, a1, 18.12))
    corrimao(k, (-29.4, a1, 18.12), (-12.3, a1, 18.12))
    degraus(k, -30.35, 24.92, 180, t0, a1, 1.8, 0.28, 'MetalPlate', 'MetalPlateDark')
    for s in (-1, 1): corrimao(k, (-30.35 + s * 0.86, t0 + 0.2, 24.8), (-30.35 + s * 0.86, a1, 18.2), 1.0, rodape=False)
    corrimao(k, (-12.1, a1, 18.2), (-12.1, a1, 27.7))
    corrimao(k, (-12.1, a1, 32.0), (-12.1, a1, 32.45))
    for i in range(8):
        x = -39.6 + i * 9.05
        for z in (14.72, 32.18):
            if z < 20 and i in (3, 6): continue
            pilar_i(k, x, z, t0, 13.4, 0, 0.5, 'MetalPlateDark', base=False)
        if -28.5 < x < -13:
            trelica(k, (x, 14.35, 14.5), (x, 14.35 if i == 2 else 13.7, 20.2), 1.5)
            trelica(k, (x, 14.35, 28.6 if i == 3 else 26.8), (x, 14.35, 32.4), 1.5)
            continue
        trelica(k, (x, 14.35, 14.45), (x, 14.35, 32.45), 1.5)
    for z in (15.15, 31.75): viga_i(k, (-39.9, 11.0, z), (23.9, 11.0, z), 0.62, 0.3, 'MetalPlateDark', 0.07, 0.07)
    for i in range(8):
        for z, s in ((14.72, 1), (32.18, -1)): k.box((-39.6 + i * 9.05, 10.55, z + s * 0.4), (0.4, 0.28, 0.5), 'MetalPlateDark')
    x = 0.0
    for q in (-1.1, 1.1): viga_i(m, (x + q, 11.95, 14.9), (x + q, 11.95, 32.0), 1.0, 0.44, 'Hazard', 0.08, 0.08)
    for z in (15.15, 31.75):
        m.box((x, 11.52, z), (3.9, 0.36, 0.34), 'Hazard', bevel=0.04)
        for q in (-1.5, 1.5): m.tube((x + q, 11.5, z - 0.1), (x + q, 11.5, z + 0.1), 0.19, None, 10, 'MetalDark')
    m.box((x, 12.75, 24.6), (2.9, 0.5, 2.2), 'MetalPlateDark', bevel=0.05)
    m.tube((x - 0.8, 13.15, 24.6), (x + 0.8, 13.15, 24.6), 0.38, None, 12, 'MetalPlate')
    for q in (-0.12, 0.12): m.tube((x + q, 12.5, 24.6), (x + q, 9.3, 24.6), 0.02, None, 5, 'MetalDark')
    m.box((x, 9.1, 24.6), (0.6, 0.5, 0.36), 'Hazard', bevel=0.06)
    m.path([(x, 8.86, 24.6), (x, 8.55, 24.6), (x + 0.2, 8.3, 24.6), (x + 0.08, 8.08, 24.6), (x - 0.18, 8.2, 24.6)], 0.06, 7, 'MetalDark')
    turbina_morta(m, mg)
    for x, y, z, f in ((14.0, 13.0, 19.6, 14), (-6.0, 13.0, 19.6, 14)): spot('luz', x, y, z, 12, (f, 2.4, 1.0), 'Flash')
    telhado_caido(m)


def turbina_morta(k, g):
    x, z = -20.4, 24.6
    rng = random.Random(3)
    for sx in (-5.0, -1.2):
        for sz in (-2.2, 2.2): k.box((x + sx, t0 + 1.75, z + sz), (1.0, 3.5, 1.0), 'ConcreteDark', bevel=0.06, solid=True)
    k.box((x - 3.1, t0 + 3.85, z), (6.0, 0.7, 5.8), 'Concrete', bevel=0.05, solid=True)
    with k.frame(x - 3.2, t0 + 4.2, z):
        n = 18
        for x0, x1, raio, cor in ((-2.4, -0.2, 1.0, 'LabTeal'),):
            arco = lambda xx, q: [(xx, raio * q * math.sin(math.pi * s / n) + 0.4, raio * q * math.cos(math.pi * s / n)) for s in range(n + 1)]
            k.rings([arco(x0, 0.86), arco(x0 + 0.16, 1), arco(x1 - 0.16, 1), arco(x1, 0.86)], cor, (True, True), True)
            k.box(((x0 + x1) / 2, 0.2, 0), (x1 - x0 + 0.3, 0.4, 2.4), 'MetalPlateDark', bevel=0.03)
            k.solid(k.m, [(xx, yy, s * raio * q) for xx in (x0, x1) for s in (-1, 1) for yy, q in ((0, 1.1), (0.5, 1.05), (1.35, 0.4))])
    with k.frame(x + 3.6, t0 + 1.35, z - 0.4, 24, 0, 9):
        k.tube((-3.6, 0, 0), (3.4, 0, 0), 0.32, None, 14, 'MetalLight')
        for i, (u, raio) in enumerate(((-2.9, 0.85), (-2.45, 0.95), (-2.0, 1.05), (-1.55, 1.15), (-1.1, 1.25), (0.3, 1.25), (0.75, 1.15), (1.2, 1.05), (1.65, 0.95))):
            k.tube((u - 0.1, 0, 0), (u + 0.1, 0, 0), raio * 0.62, None, 16, 'MetalPlateDark')
            for q in range(18):
                if rng.random() < 0.14: continue
                a = math.tau * q / 18 + i * 0.2
                with k.frame(u, math.cos(a) * raio * 0.8, math.sin(a) * raio * 0.8, 0, math.degrees(a) , 0): k.box((0, 0, 0), (0.12, raio * 0.42, 0.07), 'MetalPlate', (28, 0, 0))
        k.solid(k.m, [(u, math.cos(math.tau * q / 8) * 1.1, math.sin(math.tau * q / 8) * 1.1) for u in (-3.0, 1.8) for q in range(8)])
        k.solid(k.m, [(u, math.cos(math.tau * q / 6) * 0.34, math.sin(math.tau * q / 6) * 0.34) for u in (-3.6, 3.4) for q in range(6)])


def laje_inclinada(k, a, b, larg, esp=0.24, cor='FloorTile', lado='ConcreteDark', semente=1, topo_quebrado=True):
    rng = random.Random(semente)
    a, b = Vector(a), Vector(b)
    d = b - a
    s = Vector((d.z, 0, -d.x)).normalized() * larg / 2
    up = s.cross(d).normalized()
    if up.y < 0: up = -up
    n = 5
    borda = []
    for i in range(n + 1):
        t = i / n
        borda.append(a + s * (1 - 2 * t))
    fim = []
    for i in range(n + 1):
        t = i / n
        fim.append(b + s * (1 - 2 * t) - d.normalized() * rng.uniform(0.0, 0.7) * (0 if i in (0, n) else 1))
    cima = borda + fim[::-1]
    k.rings([[tuple(p - up * esp) for p in cima], [tuple(p) for p in cima]], lambda i, q: lado, (True, True))
    f = k.bm.faces
    f.ensure_lookup_table()
    for q in list(f)[-(len(cima) + 2):]:
        q.normal_update()
        if q.normal.dot(up) > 0.95: q.material_index = k.slot(cor)
    k.solid(k.m, [tuple(p - up * h) for p in (a + s, a - s, b + s, b - s) for h in (0, esp)])


def telhado_caido(k):
    laje_inclinada(k, (-12.35, a1 - 0.02, 30.0), (-21.6, t0 + 0.05, 30.0), 3.6, 0.24, 'StoneDust', 'ConcreteDark', 5)
    for x, z, r_, h, s in ((-19.0, 21.2, 2.6, 1.0, 3), (-25.2, 28.6, 2.2, 0.8, 5)): monte(k, x, z, r_, h, t0, 'Snow', s)


def reator():
    k, v, g = parte('reator')
    m, mv, mg = parte('reator', '_m')
    cx, cz = nucleo
    c = 5.7 * (2 - math.sqrt(2))
    y0, y1 = n2 + 3.45, t0
    for sx in (-1, 1):
        for sz in (-1, 1):
            tri = [(cx + sx * 5.72, cz + sz * 5.72), (cx + sx * (5.7 - c), cz + sz * 5.72), (cx + sx * 5.72, cz + sz * (5.7 - c))]
            k.hull([(a, y, b) for a, b in tri for y in (y0 + 0.002, y1 - 0.02)], 'Soot', solid=True)
            k.hull([(a, y, b) for a, b in tri for y in (y1 - 0.02, y1)], 'SlateRock')
    oct_ = lambda q, y: [(cx + math.cos(math.tau * (s + 0.5) / 8) * q / math.cos(math.pi / 8), y, cz + math.sin(math.tau * (s + 0.5) / 8) * q / math.cos(math.pi / 8)) for s in range(8)]
    k.rings([oct_(6.6, t0 - 0.02), oct_(6.6, t0 + 0.5), oct_(6.5, t0 + 0.6), oct_(5.78, t0 + 0.6), oct_(5.7, t0 + 0.5), oct_(5.7, t0 - 0.9)], lambda i, s: 'HullRed' if i == 0 else 'Hazard' if i in (1, 2) and s % 2 else 'Concrete' if i < 4 else 'Soot', (False, False))
    for s in range(8):
        a, b = oct_(6.6, 0)[s], oct_(6.6, 0)[(s + 1) % 8]
        d, e = oct_(5.7, 0)[s], oct_(5.7, 0)[(s + 1) % 8]
        k.solid(k.m, [(q[0], y, q[2]) for q in (a, b, d, e) for y in (t0 - 0.9, t0 + 0.6)])
    for y in (n1 + 0.25, n1 + 2.4, y0 + 0.6): k.rings([oct_(5.7, y), oct_(5.48, y), oct_(5.48, y + 0.18), oct_(5.7, y + 0.18)], 'Rust', (False, False))
    with m.frame(cx + 4.7, t0 + 4.3, cz + 2.4, 63, 0, 66):
        disc = lambda y, q: [(math.cos(math.tau * s / 28) * q, y, math.sin(math.tau * s / 28) * q) for s in range(28)]
        m.rings([disc(-0.55, 5.0), disc(0.55, 5.0)], 'ConcreteDark', (True, True), True)
        m.rings([disc(-0.57, 5.0), disc(-0.57, 5.22), disc(0.42, 5.22), disc(0.42, 5.0)], 'Rust', (False, False), True)
        rng = random.Random(4)
        for i in range(-6, 7):
            for j in range(-6, 7):
                if math.hypot(i, j) * 0.76 > 4.5: continue
                cor = ('Hazard', 'ClothRed', 'LabTeal', 'MetalPlate', 'MetalPlate')[(i * 3 + j * 5) % 5]
                m.box((i * 0.76, 0.62, j * 0.76), (0.6, 0.16, 0.6), cor, bevel=0.05)
                if rng.random() < 0.5: m.tube((i * 0.76, -0.55, j * 0.76), (i * 0.76 + rng.uniform(-0.2, 0.2), -0.55 - rng.uniform(0.5, 2.6), j * 0.76 + rng.uniform(-0.2, 0.2)), 0.08, 0.06, 7, 'Rust' if rng.random() < 0.5 else 'MetalLight', smooth=False)
        m.solid(m.m, [(math.cos(math.tau * s / 14) * 5.2, y, math.sin(math.tau * s / 14) * 5.2) for s in range(14) for y in (-0.57, 0.7)])
    y = a2
    passarela(k, -16.0, 16.0, -1.9, 0.4, y, guarda=(('z0', -13.7, 12.3),))
    passarela(k, -16.0, -13.8, -21.2, -1.9, y, guarda=(('x1', -21.1, -1.95),))
    for x in (-12.8, -5.0, 1.0, 7.6):
        k.box((x, y - 0.6, -0.75), (0.16, 0.9, 2.28), 'MetalPlateDark')
    for z in (-6.0, -12.0, -18.0): k.box((-14.9, y - 0.6, z), (2.18, 0.9, 0.16), 'MetalPlateDark')
    comp = degraus(k, -15.1, -21.2, 180, y, a3, 1.7, 0.28, 'MetalPlate', 'MetalPlateDark')
    corrimao(k, (-14.32, y + 0.26, -21.41), (-14.32, a3, -21.2 - comp), 1.0, rodape=False)
    fim = -21.2 - comp
    passarela(k, -16.0, -6.9, -33.5, fim, a3, guarda=(('z1', -14.2, -6.95),))
    for x, z in ((-13.2, fim - 0.3), (-7.6, fim - 0.3)): pilar_i(k, x, z, t0, a3 - 0.3, 0, 0.4)
    pilar_i(k, -14.0, -21.0, t0, y - 0.3, 0, 0.36)
    for q, (y0, y1) in enumerate(((t0, a1), (a1, a2))): escada_dupla(k, 14.2, -4.3, 180, y0, y1, 1.4, 0.2, 'MetalPlate', 'MetalPlateDark', 1.5)
    passarela(k, 12.6, 15.9, -4.3, -2.5, a1, guarda=(('z1', 12.7, 15.85), ('x0', -4.2, -2.55)))
    k.box((14.2, a2 - 0.06, -3.1), (3.2, 0.12, 2.4), 'MetalPlate', solid=True, bottom='MetalPlateDark')
    corrimao(k, (12.65, a2, -4.25), (12.65, a2, -1.95))
    corrimao(k, (14.25, a2, -4.25), (15.75, a2, -4.25))
    for x, z in ((12.62, -2.4), (15.8, -2.4), (12.62, -9.3), (15.8, -9.3)): k.box((x, (t0 + a2) / 2 - 0.1, z), (0.16, a2 - t0 - 0.1, 0.16), 'MetalPlateDark', solid=True)
    for x in (-5.4, 5.4):
        k.box((x, (t0 + a3 - 0.5) / 2, -27.0), (1.3, a3 - 0.3 - t0, 1.3), 'Concrete', bevel=0.08, solid=True)
        k.box((x, t0 + 0.67, -27.0), (1.5, 1.46, 1.5), 'HullRed', bevel=0.06)
        k.hull([(x + s * 0.5, yy, zz) for s in (-1, 1) for yy, zz in ((a3 - 0.42, -27.6), (a3 - 0.42, -33.3), (a3 - 3.6, -33.3), (a3 - 1.4, -27.6))], 'Concrete')
    viga_i(k, (-16.05, 21.4, -8.4), (12.0, 21.4, -8.4), 0.9, 0.42, 'Hazard', 0.09, 0.09)
    trelica(k, (-16.04, 26.2, -4.6), (4.6, 26.2, -4.6), 1.8, n=10)
    trelica(k, (-16.04, 26.2, -9.0), (-4.0, 24.4, -9.8), 1.7, n=6)
    trelica(k, (-16.04, 26.2, -14.2), (-10.6, 25.6, -14.2), 1.6, n=4)
    trelica(k, (-16.04, 26.2, -18.6), (-9.0, 22.6, -18.6), 1.5, n=4)
    spot('luz', cx, t0 + 1.8, cz, 22, (26, 6.0, 1.6), 'CoreBlue')
    spot('luz', cx, n1 - 0.4, cz, 14, (13, 4.0, 1.2), 'CoreBlue')
    spot('luz', cx - 5, t0 + 11.0, cz + 2, 12, (22, 2.4, 0.9), 'CoreBlue')
    spot('nucleo', cx, t0 + 1.0, cz)
    spot('feixe', cx, n2 + 1.2, cz, 0, (4.2, 60, 0), 'CoreBlue')


def raiz():
    k, v, g = parte('raiz')
    cx, cz = nucleo
    lados = 26
    raio = lambda a, q: q * (1 + 0.13 * math.sin(3 * a + 0.4) + 0.08 * math.sin(5 * a + 1.9))
    anel = lambda q, y: [(cx + math.cos(math.tau * s / lados) * raio(math.tau * s / lados, q), n2 + y + 0.05 * math.sin(s * 2.7), cz + math.sin(math.tau * s / lados) * raio(math.tau * s / lados, q)) for s in range(lados)]
    niveis = [(4.1, -0.06), (4.0, 0.16), (3.6, 0.3), (3.1, 0.42), (2.65, 0.86), (2.05, 1.12), (1.55, 1.86), (0.85, 2.16)]
    k.rings([anel(q, y) for q, y in niveis], lambda i, s: 'Soot' if (i * 5 + s * 3) % 7 else 'BasaltDark', (False, True), True)
    rng = random.Random(5)
    altura = lambda q: next(y0 + (y1 - y0) * (q0 - q) / (q0 - q1) for (q0, y0), (q1, y1) in zip(niveis, niveis[1:]) if q1 <= q <= q0) if 0.85 <= q <= 4.1 else 2.16
    ponto = lambda a, q, sobe: (cx + math.cos(a) * raio(a, q), n2 + altura(q) + sobe, cz + math.sin(a) * raio(a, q))
    for s in range(11):
        a = math.tau * s / 11 + rng.uniform(-0.1, 0.1)
        pts = []
        for i in range(9):
            pts.append(ponto(a, 3.95 - i * 0.37, 0.012))
            a += rng.uniform(-0.12, 0.12)
        g.path(pts, [0.05, 0.075, 0.06, 0.085, 0.06, 0.05, 0.06, 0.04, 0.02], 5, 'CoreBlue')
        for i in (2, 4, 6):
            b = a + rng.choice((-1, 1)) * rng.uniform(0.18, 0.3)
            q = 3.95 - i * 0.37
            g.path([pts[i], ponto(b, q - 0.12, 0.01), ponto(b + 0.08, q - 0.4, 0.004)], [0.045, 0.035, 0.012], 5, 'CoreBlue')
    for s in range(15):
        a = math.tau * s / 15 + rng.uniform(-0.1, 0.1)
        q = rng.uniform(3.7, 4.4)
        k.rock(cx + math.cos(a) * raio(a, q), n2 + 0.1, cz + math.sin(a) * raio(a, q), rng.uniform(0.2, 0.42), 'Soot' if s % 3 else 'BasaltDark', s, False, 0.6)
    k.solid(k.m, [(cx + math.cos(math.tau * s / 12) * 3.4, n2 + y, cz + math.sin(math.tau * s / 12) * 3.4) for s in range(12) for y in (-0.05, 0.35)] + [(cx + math.cos(math.tau * s / 8) * 1.4, n2 + 2.0, cz + math.sin(math.tau * s / 8) * 1.4) for s in range(8)])
    spot('luz', cx, n2 + 1.6, cz - 3.4, 20, (9, 2.6, 1.0), 'CoreBlue')
    spot('luz', cx, n2 + 1.6, cz + 3.4, 20, (9, 2.6, 1.3), 'CoreBlue')


def piscina():
    k, v, g = parte('piscina')
    m, mv, mg = r('fosso')
    x0, x1, z0, z1 = -33.5, -20.5, -19.0, -5.5
    for a, b, z in ((x0 - 0.48, x1 + 0.48, z0 - 0.24), (x0 - 0.48, x1 - 2.28, z1 + 0.24), (x1 + 0.01, x1 + 0.48, z1 + 0.24)): k.box(((a + b) / 2, t0 + 0.08, z), (b - a, 0.22, 0.5), 'MetalPlate', bevel=0.03, solid=True)
    for x, s in ((x0, -1), (x1, 1)): k.box((x + s * 0.24, t0 + 0.08, (z0 + z1) / 2), (0.5, 0.22, z1 - z0 - 0.02), 'MetalPlate', bevel=0.03, solid=True)
    comp = 24 * 0.28
    zb = z1 - comp
    with k.frame(-21.6, 0, zb, 0): degraus(k, 0, 0, 0, n1, t0, 2.18, 0.28, 'MetalPlate', 'MetalPlateDark')
    corrimao(k, (-22.62, n1 + 0.2, zb + 0.1), (-22.62, t0 + 0.02, z1 - 0.15), 1.0, rodape=False)
    passarela(k, -24.2, -20.5, z0, zb, n1, guarda=(('x0', -16.75, zb - 0.05), ('z1', -24.15, -22.7)))
    degraus(k, -24.2 - comp, -17.9, 90, n2, n1, 2.18, 0.28, 'MetalPlate', 'MetalPlateDark')
    corrimao(k, (-24.05 - comp, n2 + 0.22, -16.88), (-24.25, n1, -16.88), 1.0, rodape=False)
    for x, z in ((-24.05, zb - 0.15), (-24.05, -16.7), (-20.7, zb - 0.15)): k.box((x, (n2 + n1) / 2 - 0.15, z), (0.18, n1 - n2 - 0.2, 0.18), 'MetalPlateDark', solid=True)
    for a, b in (((x0 - 0.35, z1 + 0.35), (-22.95, z1 + 0.35)), ((x0 - 0.35, z0 - 0.35), (x0 - 0.35, z1 + 0.35)), ((x0 - 0.35, z0 - 0.35), (x1 + 0.35, z0 - 0.35)), ((x1 + 0.35, z0 - 0.35), (x1 + 0.35, z1 + 0.35))): corrimao(k, (a[0], t0, a[1]), (b[0], t0, b[1]))
    rng = random.Random(9)
    for ix in range(3):
        for iz in range(3):
            x, z = -30.3 + ix * 2.6, -14.0 + iz * 2.9
            if (ix, iz) == (2, 0): continue
            with m.frame(x, n2, z):
                m.box((0, 1.5, 0), (2.0, 3.0, 2.2), 'MetalPlate', bevel=0.03, solid=True)
                for e in (0.35, 1.5, 2.65): m.box((0, e, 0), (2.08, 0.14, 2.28), 'MetalPlateDark')
                for u in (-0.72, -0.24, 0.24, 0.72):
                    for y0, y1 in ((0.0, 0.28), (0.42, 1.43), (1.57, 2.58), (2.72, 2.96)):
                        for lado in (-1, 1):
                            m.box((u, (y0 + y1) / 2, lado * 1.115), (0.08, y1 - y0, 0.05), 'SteelGrayLight')
                            m.box((lado * 1.015, (y0 + y1) / 2, u * 1.1), (0.05, y1 - y0, 0.08), 'SteelGrayLight')
                for a in range(4):
                    for b in range(4):
                        p = (-0.72 + a * 0.48, -0.78 + b * 0.52)
                        if rng.random() < 0.3:
                            m.box((p[0], 3.01, p[1]), (0.36, 0.03, 0.4), 'Black')
                            continue
                        alto = rng.uniform(0.1, 0.24)
                        m.box((p[0], 3.0 + alto / 2, p[1]), (0.34, alto, 0.38), 'MetalLight', bevel=0.03)
                        if rng.random() < 0.7:
                            mg.push(m.m)
                            mg.box((p[0], 3.0 + alto + 0.012, p[1]), (0.2, 0.03, 0.24), 'CoreBlue')
                            mg.stack.pop()
    for z in (-3.6, -20.9): viga_i(m, (-41.9, 8.3, z), (-17.1, 8.3, z), 0.6, 0.3, 'MetalPlateDark', 0.07, 0.07)
    for x in (-41.6, -35.4, -29.2, -23.0, -17.4):
        for z in (-3.6, -20.9):
            if x == -23.0 and z == -20.9: pass
            pilar_i(m, x, z, t0, 8.0, 0, 0.36)
    for q in (-0.9, 0.9): viga_i(m, (-27.0 + q, 9.2, -21.3), (-27.0 + q, 9.2, -3.2), 0.8, 0.36, 'Hazard', 0.08, 0.07)
    for z in (-3.6, -20.9): m.box((-27.0, 8.78, z), (3.0, 0.3, 0.4), 'Hazard', bevel=0.04)
    m.box((-27.0, 9.85, -11.0), (2.4, 0.5, 1.7), 'MetalPlateDark', bevel=0.05)
    m.box((-27.0, 9.1, -11.0), (0.9, 1.1, 0.9), 'Hazard', bevel=0.06)
    m.tube((-27.0, 8.6, -11.0), (-27.0, 1.2, -11.0), 0.14, None, 10, 'MetalLight')
    m.tube((-27.0, 1.2, -11.0), (-27.0, 0.5, -11.0), 0.24, None, 10, 'HullRed')
    spot('luz', -29.0, n2 + 4.6, -11.4, 12, (13, 4.2, 0.8), 'CoreBlue')
    spot('luz', -25.0, t0 + 2.0, -10.0, 10, (17, 2.6, 0.7), 'CoreBlue')


def bombas():
    k, v, g = parte('bombas')
    passarela(k, -22.5, -5.8, 8.2, 10.7, n1, guarda=(('z0', -22.4, -14.2), ('z0', -7.35, -5.9)))
    for x in (-21.6, -14.4, -6.6): pilar_i(k, x, 8.5, n2, n1 - 0.32, 0, 0.3)
    comp = 24 * 0.28
    with k.frame(-14.2, 0, 7.35, 90): degraus(k, 0, 0, 0, n2, n1, 1.6, 0.28, 'MetalPlate', 'MetalPlateDark')
    passarela(k, -7.48, -5.8, 6.5, 8.2, n1, guarda=(('z0', -7.4, -5.85),))
    corrimao(k, (-14.04, n2 + 0.24, 6.6), (-7.5, n1, 6.6), 1.0, rodape=False)
    for x in (-18.6, -9.6):
        with k.frame(x, n2, 2.2):
            k.box((0, 0.25, 0), (3.2, 0.5, 3.2), 'ConcreteDark', bevel=0.06, solid=True)
            disc = lambda q, y: [(math.cos(math.tau * s / 20) * q, y, math.sin(math.tau * s / 20) * q) for s in range(20)]
            k.rings([disc(1.25, 0.5), disc(1.45, 0.8), disc(1.45, 1.7), disc(1.0, 2.2), disc(0.62, 2.35)], lambda i, s: 'LabTeal', (True, True), True)
            k.rings([disc(1.45, 1.16), disc(1.56, 1.16), disc(1.56, 1.34), disc(1.45, 1.34)], 'MetalPlateDark', (False, False), True)
            for s in range(10): k.tube((math.cos(math.tau * s / 10) * 1.5, 1.34, math.sin(math.tau * s / 10) * 1.5), (math.cos(math.tau * s / 10) * 1.5, 1.44, math.sin(math.tau * s / 10) * 1.5), 0.05, None, 6, 'MetalLight')
            k.tube((0, 2.3, 0), (0, 3.0, 0), 0.4, None, 14, 'MetalLight')
            k.rings([disc(0.9, 3.0), disc(1.0, 3.1), disc(1.0, 5.2), disc(0.85, 5.45), disc(0.3, 5.6)], lambda i, s: 'HullRed' if i < 2 else 'MetalPlateDark', (True, True), True)
            for s in range(14): k.box((math.cos(math.tau * s / 14) * 1.03, 4.15, math.sin(math.tau * s / 14) * 1.03), (0.12, 1.9, 0.05), 'HullRed', (90 - math.degrees(math.tau * s / 14), 0, 0))
            for s in range(3):
                a = math.tau * s / 3 + 0.5
                k.box((math.cos(a) * 0.8, 2.65, math.sin(a) * 0.8), (0.16, 0.9, 0.16), 'MetalPlateDark')
            k.solid(k.m, [(math.cos(math.tau * s / 10) * 1.5, y, math.sin(math.tau * s / 10) * 1.5) for s in range(10) for y in (0.4, 2.2)])
            k.solid(k.m, [(math.cos(math.tau * s / 8) * 1.05, y, math.sin(math.tau * s / 8) * 1.05) for s in range(8) for y in (2.2, 5.5)])


def torre_fria():
    k, v, g = r('marco_torre')
    i, iv, ig = parte('bacia')
    chao_, escada__ = r('bacia_o')[0], r('bacia_n')[0]
    x, z = torre
    H, pe = 38.0, 5.2
    lados, filas = 36, 15
    rad = lambda y: 8.4 * math.sqrt(1 + ((y - 29.0) / 21.5) ** 2)
    rng = random.Random(12)
    limite = []
    for s in range(lados):
        grau = (s + 0.5) * 360 / lados
        morde = max(bump(grau, 128, 58) * 15.0, bump(grau, 96, 20) * 5)
        limite.append(H - morde - (rng.uniform(0, 1.3) if morde > 0.2 else 0))
    furo = lambda s, q: (s, q) in ((22, 5), (22, 6), (23, 5), (23, 6), (23, 7), (24, 6))
    ys = [pe + (H - pe) * q / filas for q in range(filas + 1)]

    def pt(s, y, t):
        a = math.tau * s / lados
        q = rad(y) - t
        return (x + math.cos(a) * q, y, z + math.sin(a) * q)
    aqui = lambda s, q: 0 <= q < filas and ys[q] < limite[s % lados] - 0.4 and not furo(s % lados, q)
    for s in range(lados):
        for q in range(filas):
            if not aqui(s, q): continue
            y0, y1 = ys[q], min(ys[q + 1], limite[s])
            o = [pt(s, y0, 0), pt(s + 1, y0, 0), pt(s + 1, y1, 0), pt(s, y1, 0)]
            e = [pt(s, y0, 0.45), pt(s + 1, y0, 0.45), pt(s + 1, y1, 0.45), pt(s, y1, 0.45)]
            mancha = noise.noise(Vector((s * 0.42, q * 0.16, 3))) > 0.3
            k.face(o[::-1], 'HullRed' if q in (filas - 1, filas - 3) else 'ConcreteDark' if mancha else 'Concrete', True)
            k.face(e, 'ConcreteDark' if q % 5 else 'SlateRock', True)
            for ds, dq, e0, e1 in ((0, -1, 0, 1), (1, 0, 1, 2), (0, 1, 2, 3), (-1, 0, 3, 0)):
                if not aqui(s + ds, q + dq) or dq == 1 and y1 < ys[q + 1]: k.face([e[e1], e[e0], o[e0], o[e1]], 'ConcreteDark')
        if s % 3 == 0:
            pts = [pt(s, y, -0.08) for y in ys if y < min(limite[s], limite[s - 1])]
            if len(pts) > 1: k.path(pts, 0.11, 4, 'Concrete', smooth=False)
    aro = lambda q, y, n=36: [(x + math.cos(math.tau * s / n) * q, y, z + math.sin(math.tau * s / n) * q) for s in range(n)]
    k.rings([aro(rad(pe) + 0.12, pe - 0.35), aro(rad(pe) + 0.12, pe + 0.25), aro(rad(pe) - 0.62, pe + 0.25), aro(rad(pe) - 0.62, pe - 0.35), aro(rad(pe) + 0.12, pe - 0.35)], 'Concrete', (False, False))
    vazias = (12, 13, 14, 22, 23, 30)
    for n in range(18):
        a = math.tau * n / 18
        topo = (x + math.cos(a) * (rad(pe) - 0.25), pe - 0.3, z + math.sin(a) * (rad(pe) - 0.25))
        for ds in (-1, 1):
            b = a + ds * math.tau / 72 * 1.55
            pe_ = (x + math.cos(b) * 14.2, -0.1, z + math.sin(b) * 14.2)
            k.tube(pe_, topo, 0.3, 0.26, 8, 'Concrete', smooth=False)
            k.box((pe_[0], 0.3, pe_[2]), (0.9, 0.5, 0.9), 'ConcreteDark', (-math.degrees(b), 0, 0), 0.05)
            eixo = Vector(topo) - Vector(pe_)
            meio = Vector(pe_) + eixo * 0.45
            k.solid(Matrix(), [(p.x + sx * 0.28, p.y, p.z + sz * 0.28) for p in (Vector(pe_), meio) for sx in (-1, 1) for sz in (-1, 1)])
    n = 36
    k.rings([aro(16.2, -0.5), aro(16.2, 0.06), aro(16.05, 0.14), aro(8.6, 0.15)], lambda i_, s: 'ConcreteDark' if i_ < 2 else 'Concrete', (False, False))
    for s in range(12):
        a0, a1_ = math.tau * s / 12, math.tau * (s + 1) / 12
        k.solid(Matrix(), [(x + math.cos(a) * q, y, z + math.sin(a) * q) for a in (a0, a1_) for q in (8.0, 16.2) for y in (-0.4, 0.14)])
    i.rings([aro(8.62, 0.14), aro(8.62, 0.55), aro(8.5, 0.62), aro(8.0, 0.62), aro(7.95, 0.55), aro(7.95, n1 + 2.95)], lambda i_, s: 'Hazard' if i_ in (1, 2) and s % 4 < 2 else 'Concrete' if i_ < 4 else 'ConcreteDark', (False, False))
    porta_ = lambda s: s in (17, 18)
    for s in range(n):
        a0, a1_ = math.tau * s / n, math.tau * (s + 1) / n
        p0, p1 = (x + math.cos(a0) * 7.95, z + math.sin(a0) * 7.95), (x + math.cos(a1_) * 7.95, z + math.sin(a1_) * 7.95)
        if not porta_(s): i.face([(p0[0], n1, p0[1]), (p1[0], n1, p1[1]), (p1[0], n1 + 2.95, p1[1]), (p0[0], n1 + 2.95, p0[1])], 'ConcreteDark', True)
        q0, q1 = (x + math.cos(a0) * 8.9, z + math.sin(a0) * 8.9), (x + math.cos(a1_) * 8.9, z + math.sin(a1_) * 8.9)
        i.solid(Matrix(), [(q[0], y, q[1]) for q in (p0, p1, q0, q1) for y in ((n1 + 2.95 if porta_(s) else n1 - 0.2), 0.14 if False else 0.62)])
    chao_.face([(p[0], n1, p[2]) for p in aro(7.95, 0)][::-1], 'ConcreteDark')
    i.solid(Matrix(), [(p[0], y, p[2]) for p in aro(8.2, 0, 12) for y in (n1 - 0.4, n1)])
    zt = z + 1.41
    for s in (-1, 1):
        zz = z + s * 1.38
        i.box((26.0, n1 + 1.48, zz + s * 0.12), (1.1, 2.96, 0.3), 'Concrete')
    i.box((26.0, n1 + 3.05, z), (1.1, 0.24, 3.3), 'Concrete')
    i.box((26.0, n1 - 0.05, z), (1.3, 0.1, 2.8), 'ConcreteDark', solid=True)
    comp = 24 * 0.28
    with escada__.frame(x + 5.3, 0, z + 4.0 - comp, 0): degraus(escada__, 0, 0, 0, n1, t0, 1.6, 0.28, 'Concrete', 'ConcreteDark')
    escada__.box((x + 5.3, t0 - 0.12, z + 5.3), (1.7, 0.24, 2.6), 'Concrete', solid=True)
    corrimao(escada__, (x + 4.55, n1 + 0.24, z + 4.0 - comp + 0.16), (x + 4.55, t0, z + 3.95), 1.0, rodape=False)
    corrimao(escada__, (x + 4.5, t0, z + 4.0), (x + 4.5, t0, z + 6.4), 1.0)
    spot('sombra', x, 6, z, 0, (22, 20, 22))


def chamine():
    k, v, g = r('marco_chamine')
    x, z, H, base_ = -21.6, -30.6, 46.0, 0.05
    aro = lambda y, q, n=20: [(x + math.cos(math.tau * s / n) * q, base_ + y, z + math.sin(math.tau * s / n) * q) for s in range(n)]
    rad = lambda y: 1.7 - 0.6 * y / H
    n = 11
    for i in range(n):
        y0, y1 = H * i / n, H * (i + 1) / n
        k.rings([aro(y0, rad(y0)), aro(y1, rad(y1))], 'HullRed' if i % 2 else 'Airliner', (False, False), True)
    k.rings([aro(H, rad(H)), aro(H + 0.25, rad(H) + 0.14), aro(H + 0.25, rad(H) - 0.16), aro(H - 1.5, rad(H) - 0.2)], 'MetalDark', (False, True), True)
    k.rings([aro(-0.1, 2.3), aro(0.9, 2.3), aro(1.1, 2.1), aro(1.1, 1.6)], 'ConcreteDark', (False, False))
    k.solid(Matrix(), [(p[0], y, p[2]) for p in aro(0, 2.2, 10) for y in (-0.4, 1.1)])
    k.solid(Matrix(), [(p[0], y, p[2]) for p in aro(0, 1.7, 10) for y in (1.0, 16)])
    topo, m = 33.0, 9
    cantos = [math.tau * (s + 0.5) / 4 for s in range(4)]
    q_ = lambda y: 3.9 - 1.9 * y / topo
    pt = lambda a, y: (x + math.cos(a) * q_(y), base_ + y, z + math.sin(a) * q_(y))
    for s in range(4):
        a, b = cantos[s], cantos[(s + 1) % 4]
        for i in range(m):
            y0, y1 = topo * i / m, topo * (i + 1) / m
            k.tube(pt(a, y0), pt(a, y1), 0.12, None, 6, 'HullRed', smooth=False)
            k.tube(pt(a, y1), pt(b, y1), 0.07, None, 5, 'MetalPlateDark', smooth=False)
            k.tube(pt(a, y0), pt(b, y1), 0.05, None, 5, 'MetalPlateDark', smooth=False)
        p = pt(a, 0)
        k.box((p[0], 0.25, p[2]), (0.8, 0.5, 0.8), 'ConcreteDark', bevel=0.05, solid=True)
        k.solid(Matrix(), [(w[0] + sx, w[1], w[2] + sz) for w in (pt(a, 0), pt(a, 6)) for sx in (-0.13, 0.13) for sz in (-0.13, 0.13)])
    for y in (16.0, topo): k.rings([aro(y, rad(y) + 0.04), aro(y, rad(y) + 1.0), aro(y + 0.12, rad(y) + 1.0), aro(y + 0.12, rad(y) + 0.04)], 'MetalPlateDark', (False, False))
    for y in (H - 0.7, topo + 0.6, 16.8):
        for s in range(4):
            a = math.tau * s / 4
            g.blob((x + math.cos(a) * (rad(y) + 0.17), base_ + y, z + math.sin(a) * (rad(y) + 0.17)), 0.18, 'Red', 0)


def covas_e_luzes():
    f = 3.6
    def c(x0, x1, z0, z1, y): cova(x0, x1, z0, z1, y, f, 0.5)
    c(-12.0, 14.8, -26.5, 10.7, n2 - 0.25)
    c(-22.6, -12.0, -3.4, 10.7, n2 - 0.25)
    c(14.3, 17.7, 3.8, 10.7, n1 - 0.25)
    c(-29.4, -22.5, 3.8, 10.7, n2 - 0.25)
    c(-33.5, -20.5, -19.0, -5.5, n2 - 0.25)
    c(-20.5, -12.0, -22.5, -5.5, n2 - 0.25)
    c(14.8, 26.4, -21.5, -18.5, n1 - 0.25)
    x, z = torre
    for hx, hz in ((8.2, 3.6), (3.6, 8.2), (6.1, 6.1)): c(x - hx, x + hx, z - hz, z + hz, n1 - 0.25)
    spot('sombra', -8, 6.5, 7.2, 0, (66, 17, 14.5))
    spot('sombra', -8, -4.6, -8, 0, (56, 9.6, 41))
    spot('sombra', 34.8, 4.6, 13, 0, (23, 11, 17))
    spot('sombra', 29, 4.6, 24, 0, (9, 11, 13))
    spot('sombra', 19.4, n1 + 1.4, -20, 0, (16, 5, 5))
    spot('sombra', -29.5, -4.0, -12, 0, (14, 10, 14))
    spot('sombra', 37.8, 4.6, 23.8, 0, (15, 9.4, 12))
    spot('sombra', 6.5, 2.2, 23.5, 0, (35, 4.4, 18.4))
    spot('sombra', -29.5, 5.8, -13, 0, (25.6, 11.6, 27.4))


marcas_de_saque = {'seguranca': 'Armory', 'arquivo': 'Office', 'escritorios': 'Office', 'diretor': 'Office', 'cantina': 'Kitchen', 'almox': 'Tools', 'oficina': 'Tools', 'laboratorio': 'Pharmacy', 'dosimetria': 'Pharmacy', 'calculo': 'Office', 'vestiario': 'Bedroom'}
sem_saque = {'poco', 'bacia', 'escada_l', 'escada_o', 'escada_r', 'raiz', 'limpa1', 'limpa2', 'limpa3', 'azul', 'amarela', 'vermelha', 'fenda', 'tunel', 'corredor0o', 'corredor1o', 'chuveiros'}


def volume(p, salas):
    c = [q for s in salas for q in p.salas[s].caixas]
    return [f(q[i] for q in c) for i, f in ((0, min), (1, max), (2, min), (3, max), (4, min), (5, max))]


def marcadores(p):
    for nome, salas in tp.areas.items():
        c = volume(p, salas)
        if nome == 'piscina*': c[2] = t0
        if nome == 'bacia*': continue
        spot('area', (c[0] + c[1]) / 2, c[2], (c[4] + c[5]) / 2, 0, (c[1] - c[0], c[3] - c[2], c[5] - c[4]), nome)
    for nome, hx, hz in (('bacia*', 6.05, 6.05), ('bacia_o*', 7.9, 3.65), ('bacia_n*', 3.65, 7.9)): spot('area', torre[0], n1, torre[1], 0, (hx * 2, 8.4, hz * 2), nome)
    c = p.salas['piscina'].caixas[1]
    spot('area', (c[0] + c[1]) / 2, c[2], (c[4] + c[5]) / 2, 0, (c[1] - c[0], t0 - 0.1 - c[2], c[5] - c[4]), 'fosso*')
    for nome, cor in (('azul', 'azul'), ('amarela', 'amarelo'), ('vermelha', 'vermelho')):
        c = p.salas[nome].caixas[0]
        spot('segredo', (c[0] + c[1]) / 2, c[2], (c[4] + c[5]) / 2, 0, (c[1] - c[0], c[3] - c[2], c[5] - c[4]), cor)
    for nome, titulo in (('limpa1', 'Descontaminação 1'), ('limpa2', 'Descontaminação 2'), ('limpa3', 'Descontaminação 3')):
        c = p.salas[nome].caixas[0]
        spot('limpo', (c[0] + c[1]) / 2, c[2], (c[4] + c[5]) / 2, 0, (c[1] - c[0], c[3] - c[2], c[5] - c[4]), titulo)
    for nome, x, z, yaw, larg in (('principal', 37.5, 35.3, 0, 3.0), ('turbinas', 1.6, 34.2, 0, 1.9), ('trilhos', -41.4, 23.5, 270, 4.4), ('brecha', 15.0, -34.6, 180, 1.8), ('torre', 50.6, -20.0, 90, 2.4)): spot('entrada', x, 0, z, yaw, (larg, 0, 0), nome)
    for nome, s in p.salas.items():
        if nome in sem_saque: continue
        if nome in ('reator', 'piscina'): continue
        c = max(s.caixas, key=lambda q: (q[1] - q[0]) * (q[5] - q[4]))
        area = (c[1] - c[0]) * (c[5] - c[4])
        spot('sala', (c[0] + c[1]) / 2, c[2], (c[4] + c[5]) / 2, 0, (c[1] - c[0] - 0.8, max(1, min(6, round(area / 26))), c[5] - c[4] - 0.8), marcas_de_saque.get(nome, 'Deadzone'))
    for x, y, z, w, n, q in ((-11.0, t0, -26.0, 7, 3, 12), (11.0, t0, -15.0, 7, 2, 10), (-37.8, t0, -13.0, 6, 3, 22), (-25.0, t0, -1.8, 12, 2, 3)): spot('sala', x, y, z, 0, (w, n, q), 'Deadzone')
    for tag, x, y, z, yaw in caixas_: spot('caixa', x, y, z, yaw, tag=tag)
    for tag, x, y, z, raio, n in tocas_: spot('toca', x, y, z, 0, (raio, n, 0), tag)
    for tag, x, y, z, raio, volume_ in sons_ + cenas.sons(): spot('som', x, y, z, 0, (raio, volume_, 0), tag)
    for tag, x, y, z in covis_: spot('covil', x, y, z, 0, (1, 1, 0), tag)
    for tag, x, y, z, yaw in cartoes_: spot('cartao', x, y, z, yaw, (0, 0, 0), tag)
    for tag, x, y, z, yaw, parede_ in documentos_: spot('documento', x, y, z, yaw, (parede_, 0, 0), 'tundra_' + tag)


caixas_ = [('maleta', 26.0, t0, 28.6, 180), ('maleta', 26.0, a1, 28.6, 180), ('maleta', 43.9, a1, 7.3, 0), ('maleta', -39.1, t0, 2.0, 0), ('maleta', -24.7, t0, 1.8, 0), ('maleta', -39.2, a1, 16.0, 90), ('maleta', -39.1, a1, 1.9, 0), ('maleta', -13.2, a1, 1.8, 0), ('maleta', -15.3, a2, 1.8, 0),
           ('maleta', -39.1, a2, 13.1, 180), ('maleta', 13.0, a2, 1.8, 0), ('maleta', -32.6, n2, -6.4, 180), ('maleta', -18.5, n1, -21.7, 0), ('maleta', -21.6, n2, -2.6, 0), ('maleta', 34.0, n1, -26.6, 0), ('maleta', 5.1, n1, -0.6, 0), ('nucleo', -6.0, n2, -21.7, 45), ('nucleo', 0.0, t0, -32.6, 0),
           ('medica', 23.2, t0, 4.4, 270), ('medica', 13.2, a1, 1.9, 270), ('medica', -18.5, n2, -17.0, 0),
           ('secreto', 13.2, n1, -0.7, 0), ('secreto', 7.2, n1, -0.7, 0), ('secreto', 10.3, n2, -3.1, 0), ('secreto', 8.5, n2, -3.1, 0), ('secreto', 5.7, a3, -32.7, 0), ('secreto', 5.7, a3, -26.8, 180), ('secreto', 3.9, a3, -32.7, 0)]
tocas_ = [('zumbi', 36.5, t0, 24.0, 2.0, 2), ('zumbi', 41.5, t0, 15.4, 1.0, 1), ('corredor', 26.8, a1, 25.0, 0.8, 1), ('lobo_mutante', -34.0, t0, 29.4, 2.5, 3), ('zumbi', -36.4, t0, 4.5, 0.6, 1), ('zumbi', -35.4, a1, 9.8, 1.0, 2), ('corvos_mutantes', -35.0, a2, 7.0, 1.5, 1),
          ('liquidador', -1.0, t0, 4.4, 1.0, 1), ('inchado', -20.4, t0, 6.2, 1.2, 1), ('zumbi', -4.0, a1, 8.6, 1.2, 2), ('liquidador', -19.6, a1, 3.4, 1.0, 1), ('zumbi', 31.0, a1, 13.6, 1.0, 1), ('corredor', -5.0, a2, 7.0, 1.5, 1), ('liquidador', -20.0, a2, 6.0, 1.0, 1),
          ('inchado', -38.0, t0, -14.0, 1.5, 1), ('liquidador', -22.6, n2, -16.0, 1.0, 1), ('zumbi', 2.4, n1, 9.0, 0.8, 1), ('liquidador', 0.0, n1, 2.4, 1.0, 1), ('corredor', 9.6, n1, -24.0, 1.0, 1), ('corredor', -9.6, n1, -25.0, 1.0, 1), ('inchado', -17.4, n1, -19.6, 1.0, 1), ('corvos_mutantes', 34.0, n1, -20.0, 2.5, 1),
          ('liquidador', -4.6, n2, -20.6, 0.8, 1), ('corredor', 7.6, n2, -5.2, 0.8, 1), ('liquidador', 3.0, t0, -27.4, 1.5, 1)]
sons_ = [('AuroraReactor', 0.0, -2.0, -15.5, 26, 0.9), ('RoofWind', -20.0, 12.0, 24.0, 30, 0.7), ('RoofWind', 4.0, 20.0, -22.0, 28, 0.6), ('PoolEcho', -27.0, -6.0, -12.0, 20, 0.7), ('TowerWind', 34.0, 4.0, -20.0, 24, 0.7), ('OldPump', -14.0, -6.0, 3.0, 18, 0.6), ('ContourModel', 10.2, -3.0, 1.9, 8, 0.8), ('SteelCreak', 0.0, 9.0, 24.0, 34, 0.6), ('SteelCreak', -10.0, 10.0, -12.0, 30, 0.5)]
covis_ = [('alce_mutante', -9.0, t0, -24.0), ('urso_mutante', -14.0, n2, -1.0)]
cartoes_, documentos_ = [], []


def arruina(p):
    kits = [q for lista in list(partes.values()) + list(moveis.partes.values()) for q in lista]
    ru = ruina.aplica(p, kits, parte, caixas_)
    vistas_.clear()
    for nome in p.salas:
        if nome in ('bacia', 'poco'): continue
        ru.sala(nome)
        pontos, c = ru.marcas(2)
        meio = Vector(((c[0] + c[1]) / 2, c[2] + 1.35, (c[4] + c[5]) / 2))
        for i, q in enumerate(pontos):
            alvo = Vector(pontos[1 - i]) if len(pontos) == 2 else meio
            alvo = alvo * 0.6 + meio * 0.4
            yaw = math.degrees(math.atan2(alvo.x - q[0], alvo.z - q[2]))
            vistas_.append((nome, q, yaw, alvo))
            if i == 0: spot('vista', *q, yaw, (0, 0, 0), nome)


vistas_ = []


def constroi():
    comeca('tundra')
    zera()
    Kit.pecas.clear()
    partes.clear()
    p = tp.monta()
    base.reliefs['tundra'] = buraco
    covas_e_luzes()
    p_ = ergue(p)
    molduras(p)
    fachada()
    reator_quebrado()
    telhas_de_neve()
    escadas()
    turbinas()
    reator()
    raiz()
    piscina()
    bombas()
    torre_fria()
    chamine()
    ca, do = moveis.tudo(lambda: (povoa.tudo(), cenas.tudo(), acabamento.geral(p, lambda nome, _: parte(nome, '_acaba')), acabamento.desgaste(p, lambda nome, _: parte(nome, '_acaba')), acabamento.natureza(), arruina(p)))
    cartoes_[:], documentos_[:] = ca, do
    marcadores(p)
    fecha_partes()
    if 'sempoda' not in args(): poda(fora=('malha;a_', 'malha;marco_fora', 'malha;alto.ventilacao_moveis', 'malha;marco_patio'))
    for cx, cz, hx, hz, d, yaw, f in covas: spot('cova', cx, d, cz, yaw, (hx, f, hz))
    return p


def luzes_de_previa(escala=26):
    for o in list(bpy.context.scene.objects):
        if o.type != 'EMPTY' or not o.name.startswith('luz;'): continue
        campos = o.name.split(';')
        data = bpy.data.lights.new('p', 'POINT')
        data.energy, data.shadow_soft_size = float(campos[4]) * float(campos[3]) * escala / 2, 0.3
        data.color = tuple(linear(c) for c in palette.get(campos[1], (255, 255, 255)))
        data.use_shadow = False
        luz_ = bpy.data.objects.new('p', data)
        luz_.location = o.location
        bpy.context.scene.collection.objects.link(luz_)


vistas = {
    'ar': ((62, 46, 74), (0, 4, 0), 24), 'ar2': ((66, 40, -62), (4, 4, -6), 24), 'ar3': ((-70, 40, -50), (-4, 4, -4), 24), 'frente': ((30, 2, 62), (4, 8, 20), 18),
    'saguao': ((44, 1.8, 28.8), (31, 2.4, 19.5), 15), 'saguao2': ((31.2, 6.4, 18.6), (43, 3.2, 27.5), 15), 'turb_baixo': ((23, 1.8, 20.2), (0, 2, 22), 15), 'turb_alto': ((22.5, 6.4, 15.4), (-12, 7, 26), 15), 'turb_oeste': ((-39, 1.8, 30.5), (-10, 6, 22), 15), 'turb_deck': ((-38, 6.3, 16), (0, 6, 25), 15),
    'reator': ((-9.6, 1.9, -0.6), (3, 3, -20), 14), 'reator_alto': ((-15, 11, -2), (4, 2, -20), 14), 'reator_sala': ((-14.5, 16.4, -31.2), (6, 4, -12), 14), 'reator_fora': ((24, 2, -31), (0, 9, -16), 15), 'vermelha': ((-6.0, 16.2, -32.8), (4, 15.6, -26), 14),
    'piscina': ((-18, 1.9, -1), (-32, -3, -16), 14), 'piscina_fundo': ((-22.4, -7.0, -6.6), (-31, -6, -14), 14), 'bombas': ((-6.4, -2.6, 9.6), (-19, -6.5, 0), 14), 'bombas2': ((-10.5, -7.2, -2.6), (-17, -5.5, 8), 14), 'raiz': ((5.8, -7.2, -21.4), (-1, -6.6, -14), 14), 'anel': ((-9.6, -2.7, -5.6), (-9.6, -2.9, -24), 16), 'tunel': ((12.4, -2.7, -20), (34, -3, -20), 16), 'bacia': ((29, -2.6, -23.5), (37, 4, -16), 12), 'torre_dentro': ((24.5, 1.9, -14), (38, 9, -24), 12),
    'escada_l': ((16.9, 6.3, 10.3), (15.4, 5.4, 4), 13), 'corredor0': ((23, 1.8, 12.5), (-6, 1.6, 12.5), 16), 'controle': ((8, 6.4, 2), (-11, 5.4, 9), 14), 'corredor1': ((23, 6.3, 12.5), (-6, 6.1, 12.8), 16), 'terraco': ((-30.4, 10.9, 13), (-39, 11, 3), 14), 'escada_anel': ((14.4, n1 + 1.65, -4.4), (12.2, n1 + 0.4, -8.4), 14), 'escada_anel2': ((12.4, n2 + 1.7, -4.4), (13.4, n1 - 0.4, -9.6), 13), 'dreno_sul': ((-10.5, n2 + 1.65, -11.5), (-10.5, n2 + 1.0, -17.8), 14), 'dreno_norte': ((-10.2, n2 + 1.65, -15.4), (-10.6, n2 + 1.2, -4), 14), 'anel_fenda': ((-9.6, n1 + 1.65, -25.0), (1.0, n1 + 1.1, -25.0), 14), 'anel_fenda2': ((6.5, n1 + 1.65, -24.4), (-4.0, n1 + 1.1, -25.2), 14), 'anel_frente': ((-4.4, n1 + 1.6, -26.2), (-4.4, n1 + 1.1, -23.7), 14), 'anel_leste': ((9.6, n1 + 1.65, -9.0), (9.6, n1 + 1.3, -20), 14), 'abrigo_leste': ((10.4, n2 + 1.65, -4.7), (3.0, n2 + 1.0, -6.0), 14), 'abrigo_oeste': ((2.6, n2 + 1.65, -4.8), (9.0, n2 + 1.0, -6.0), 14), 'quadros_a': ((-1.4, t0 + 1.65, 10.2), (-3.0, t0 + 1.0, 1.0), 14), 'quadros_b': ((-6.2, t0 + 1.65, 4.0), (3.0, t0 + 1.0, 8.0), 14), 'quadros_c': ((-0.6, t0 + 1.65, 7.6), (3.4, t0 + 0.9, 9.6), 14), 'reles_a': ((0.4, n1 + 1.65, 6.9), (-1.0, n1 + 1.0, -1.0), 14), 'reles_b': ((0.4, n1 + 1.65, -0.9), (3.0, n1 + 0.9, 5.5), 14), 'medidores': ((3.6, a2 + 1.65, 11.5), (3.2, a2 + 1.3, 14.0), 14), 'medidores2': ((7.9, a2 + 1.65, 12.0), (0.0, a2 + 1.2, 13.2), 14), 'alto_leste': ((16.5, a2 + 1.65, 12.6), (6.0, a2 + 1.4, 12.0), 14), 'alto_oeste': ((-6.6, a2 + 1.65, 12.9), (-13.0, a2 + 1.2, 12.6), 14), 'porta_anel': ((9.4, n1 + 1.65, -9.0), (12.0, n1 + 1.0, -5.6), 14)}


def cantos(p, pedidos):
    for nome, s in p.salas.items():
        if nome == 'bacia' or pedidos and nome not in pedidos: continue
        for i, (dono, q, yaw, alvo) in enumerate([v for v in vistas_ if v[0] == nome]): photo('salas/%s_%d' % (nome, i), q, (alvo.x, q[1] - 0.25, alvo.z), 15, (900, 520))


def previa(quais, sol=2.4):
    show_ground(lambda x, z: (0.62, 0.63, 0.65))
    studio((0.46, 0.55, 0.62), 0.35, sol, (52, 28))
    luzes_de_previa()
    for m in bpy.data.materials: m.use_backface_culling = True
    for o in bpy.context.scene.objects:
        if o.type != 'MESH' or not o.name.startswith(('brilho', 'vidro', 'cristal')): continue
        for i, m in enumerate(o.data.materials):
            nome = m.name.split('.')[0] + '_' + o.name.split(';')[0]
            novo = bpy.data.materials.get(nome) or m.copy()
            novo.name = nome
            s = next(q for q in novo.node_tree.nodes if q.type == 'BSDF_PRINCIPLED')
            if o.name.startswith('brilho'):
                s.inputs['Emission Color'].default_value = s.inputs['Base Color'].default_value
                s.inputs['Emission Strength'].default_value = 1.6
            elif o.name.startswith('vidro'): s.inputs['Alpha'].default_value = 0.14
            else: s.inputs['Roughness'].default_value = 0.12
            o.data.materials[i] = novo
    for nome in quais:
        olho, alvo, lente = vistas[nome]
        photo('tundra_' + nome, olho, alvo, lente, (1200, 680))


if __name__ == '__main__':
    ops = args()
    p = constroi()
    fecha_ = 'exporta' in ops
    if fecha_:
        spot('distrito', 0, 0, 0, 0, (56.0, 3, 0), 'Usina Aurora')
        solids_to_objects()
        export('DEADZONE/tundra')
    if 'EXPORTAVISTAS' in os.environ:
        with open(os.environ['EXPORTAVISTAS'], 'w') as saida: saida.write(''.join('%s_%d %.2f %.2f %.2f %.2f %.2f %.2f\n' % (n, i % 2, *q, alvo.x, q[1] - 0.25, alvo.z) for i, (n, q, yaw, alvo) in enumerate(vistas_)))
    print('FACES', sum(len(o.data.polygons) for o in bpy.context.scene.objects if o.type == 'MESH' and not o.name.startswith('solido')), 'SOLIDOS', len(Kit.solids), 'LUZES', sum(o.name.startswith('luz;') for o in bpy.context.scene.objects))
    for o in sorted((o for o in bpy.context.scene.objects if o.type == 'MESH'), key=lambda o: -len(o.data.polygons))[:12]: print(o.name, len(o.data.polygons))
    quais = [o for o in ops if o in vistas] or ([v for v in vistas] if 'todas' in ops else [])
    pedidos = [o[5:] for o in ops if o.startswith('sala:')]
    if quais or pedidos or 'salas' in ops: previa(quais)
    if pedidos or 'salas' in ops: cantos(p, pedidos)
