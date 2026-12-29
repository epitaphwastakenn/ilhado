from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_ilha_luzia
from LUGAR_porto_civico import aligeira, barras, fora_em, leves, pilastras
from ABISMO_natureza import hera
from ABISMO_obra import berco
from LUGAR_ilha_luzia_morro import *

if OFICINA_acervo_ilha_luzia not in OFICINA.modulos: OFICINA.modulos.append(OFICINA_acervo_ilha_luzia)
for dados_ in (('lz_cal', 'PlasterWhite', 'White'), ('lz_rosa', 'PlasterPink', 'PlasterPeach'), ('lz_amarelo', 'PlasterCream', 'PlasterOchre'), ('lz_ocre', 'PlasterOchre', 'PlasterCream'), ('lz_azul', 'PlasterSky', 'PlasterWhite'), ('lz_verde', 'PlasterMint', 'PlasterCream'), ('lz_pessego', 'PlasterPeach', 'PlasterPink')): pintura(*dados_)
for nome_, cor_ in (('azul', 'ClothBlue'), ('marinho', 'ClothNavy'), ('vermelho', 'TimberRed'), ('verde', 'PaintGreen'), ('ocre', 'PlasterOchre'), ('mar', 'LabTeal'), ('marrom', 'WoodDark')): pintura('lz_barra_' + nome_, cor_, cor_)
estilos['lz_arrimo'] = dict(estilos['paredao'], base='CastleStone')
for nome_, alto_, cima_, baixo_ in (('in_azul', 1.1, 'lz_cal', 'lz_barra_azul'), ('in_verde', 1.1, 'lz_amarelo', 'lz_barra_verde'), ('in_vermelho', 1.0, 'lz_cal', 'lz_barra_vermelho'), ('in_ocre', 1.1, 'lz_cal', 'lz_barra_ocre'), ('in_mar', 1.1, 'lz_verde', 'lz_barra_mar'), ('in_rosa', 1.0, 'lz_pessego', 'lz_barra_marrom'), ('in_azulejo', 1.6, 'lz_cal', 'barra_azul'), ('in_padaria', 1.5, 'lz_amarelo', 'parede_azulejo')): estilos[nome_] = dict(estilos[cima_], meia=(alto_, baixo_))
pisos.update({
    'lz_pe': dict(lado=(1.2, 0.9), tons=('CastleStone', 'StoneBlock', 'StoneDust', 'CastleStoneLight'), chance=1.0),
    'lz_taboao': dict(lado=(3.4, 0.46), tons=('PlankDark', 'WoodLight', 'PlankDark', 'PlankLight'), chance=1.0),
    'lz_tijoleira': dict(lado=(0.8, 0.8), tons=('Clay', 'RoofTile', 'Clay'), chance=1.0),
    'lz_ladrilho': dict(lado=(0.9, 0.9), xadrez=('PlasterCream', 'ClothNavy')),
    'lz_nave': dict(lado=(1.0, 1.0), xadrez=('Marble', 'CastleStoneDark'))})
cor_piso.update(lz_pe='CastleStone', lz_taboao='PlankDark', lz_tijoleira='Clay', lz_ladrilho='PlasterCream', lz_nave='Marble')
borda_piso.update(lz_pe='CastleStoneLight', lz_taboao='WoodDark', lz_tijoleira='TimberRed', lz_ladrilho='ClothNavy', lz_nave='CastleStoneLight')


def folhasJanela(c, cor, lados='n', larg=0.5, almofada='WoodLight'):
    def faz(b):
        faixas = [(f['lado'], f['frente'], f['w'], f['lo'], f['hi']) for f in c.furadas if f['para'] == 'fora']
        for f in c.furadas:
            if f['para'] != 'fora' or not f['tipo'].startswith('janela') or f['w'] > 1.4 or f['lado'] not in lados or f.get('sem_folha'): continue
            x, z, yaw = f['frente']
            cs, sn = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
            for s in (-1, 1):
                a = s * (f['w'] / 2 + 0.24 + larg / 2)
                meio = (x + a * cs, z - a * sn)
                if any(l == f['lado'] and lo < f['hi'] and hi > f['lo'] and (p is not f['frente']) and abs((p[0] - meio[0]) * cs - (p[1] - meio[1]) * sn) < w / 2 + larg / 2 + 0.2 for l, p, w, lo, hi in faixas): continue
                if hasattr(c, 'lote') and f['lado'] in 'ns' and abs(meio[0]) + larg / 2 > c.lote.w / 2 - 0.36: continue
                if any(c.em(meio[0] + (e * cs), y, meio[1] - (e * sn)) <= 0 for e in (-larg * 0.55, larg * 0.55) for y in (f['lo'] + 0.05, f['hi'] - 0.05)): continue
                with b.frame(x, 0, z, yaw):
                    m, lo, hi = f['t'] / 2 + 0.012, f['lo'] - 0.02, f['hi'] - 0.06
                    b.d.tijolo(a - larg / 2, lo, m, a + larg / 2, hi, m + 0.045, cor)
                    for y0, y1 in ((lo + 0.08, lo + (hi - lo) * 0.46), (lo + (hi - lo) * 0.54, hi - 0.08)): b.d.tijolo(a - larg / 2 + 0.08, y0, m + 0.045, a + larg / 2 - 0.08, y1, m + 0.062, tom_claro.get(cor, cor), sem='t')
    depois(c, faz)


tom_claro = {'ClothBlue': 'ClothNavy', 'PaintGreen': 'ClothGreen', 'TimberRed': 'ClothRed', 'LabTeal': 'PlasterSky', 'ClothNavy': 'ClothBlue', 'WoodDark': 'WoodLight', 'ClothYellow': 'PlasterOchre'}


def sacadinha(c, u, y, cor='MetalDark', w=1.52, sai=0.55, z=0.0):
    def faz(b):
        b.k.tijolo(u - w / 2, y - 0.16, z - 0.05, u + w / 2, y, z + sai, 'CastleStoneLight')
        b.k.tijolo(u - w / 2 + 0.1, y - 0.31, z - 0.05, u + w / 2 - 0.1, y - 0.15, z + sai - 0.14, 'CastleStone', sem='c')
        for x in (u - w / 2 + 0.3, u + w / 2 - 0.3): b.k.tijolo(x - 0.08, y - 0.57, z - 0.05, x + 0.08, y - 0.31, z + 0.3, 'CastleStone', sem='c')
        b.solido(u - w / 2, y - 0.28, z - 0.05, u + w / 2, y, z + sai)
    depois(c, faz)
    grade_ferro(c, y, [(u - w / 2 + 0.05, z + 0.04), (u - w / 2 + 0.05, z + sai - 0.05), (u + w / 2 - 0.05, z + sai - 0.05), (u + w / 2 - 0.05, z + 0.04)], 0.95, 0.15, cor)


def moldura_casa(c, w, topo, cor, d=None, larg=0.34, cimalha=0.3, meio=(), baixo=-1.2):
    m = w / 2
    for s in (-1, 1): c.solido(*sorted((s * m, s * (m - larg))), -0.05, 0.075, baixo, topo - cimalha, cor, fora=True)
    c.solido(-m, m, -0.05, 0.1, topo - cimalha, topo - 0.12, cor, fora=True)
    c.solido(-m, m, -0.05, 0.17, topo - 0.12, topo - 0.02, 'White', fora=True)
    for y in meio: c.solido(-m, m, -0.05, 0.09, y - 0.16, y + 0.04, cor, fora=True)


def degrau_porta(c, u, w=1.7, sai=0.42, h=0.0, fundo=0.75): c.solido(u - w / 2, u + w / 2, 0.0, sai, -fundo, h - 0.17, 'CastleStoneLight', fora=True)


def primavera(c, x, z, yaw, w, h, cores=('LeafMid', 'ClothPink', 'LeafDark', 'ClothPink'), y=0.0, semente=1): depois(c, lambda b: trepadeira(b, x, y, z, yaw, w, h, semente, cores))


def trepadeira(b, x, y, z, yaw, w, h, semente, cores):
    rng = random.Random(semente)
    with b.frame(x, y, z, yaw):
        for i in range(max(3, round(w / 0.2))):
            u, comp, v = -w / 2 + rng.random() * w, h * (0.3 + 0.7 * rng.random()), 0.0
            while v < comp:
                s, g, zz = rng.uniform(0.11, 0.155), rng.uniform(-0.9, 0.9), rng.uniform(0.015, 0.05)
                gira = lambda a, c: (u + a * math.cos(g) - c * math.sin(g), -v + a * math.sin(g) + c * math.cos(g))
                p, e, t, d = gira(0, -s), gira(s * 0.75, 0), gira(0, s * 0.8), gira(-s * 0.75, 0)
                b.d.quad((*p, zz + 0.04), (*e, zz), (*t, zz), (*d, zz), rng.choice(cores))
                v += rng.uniform(0.13, 0.2)
                u += rng.uniform(-0.06, 0.06)


def copa(b, x, y, z, r, semente, cores=('LeafMid', 'LeafDark', 'LeafLight')):
    rng = random.Random(semente)
    for i in range(7):
        a = math.tau * i / 6
        d = 0 if i == 6 else r * 0.62
        p = (x + math.cos(a) * d, y + (r * 0.42 if i == 6 else rng.uniform(-0.15, 0.2) * r), z + math.sin(a) * d)
        bolha(b.k, p, r * rng.uniform(0.56, 0.68), cores[i % 3], semente + i)


def bolha(k, p, r, cor, semente, n=9):
    rng = random.Random(semente)
    aneis = [[(p[0] + math.cos(math.tau * (i + 0.5 * (j % 2)) / n) * r * q * f, p[1] + r * h * 0.82, p[2] + math.sin(math.tau * (i + 0.5 * (j % 2)) / n) * r * q * f) for i in range(n) for f in (rng.uniform(0.9, 1.1),)] for j, (q, h) in enumerate(((0.55, -0.8), (0.95, -0.3), (0.98, 0.25), (0.6, 0.78)))]
    for a, c in zip(aneis, aneis[1:]):
        for i in range(n): k.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], cor)
    k.pol(aneis[-1][::-1], cor)
    k.pol(aneis[0], cor)


def mangueira(o, x, y, z, h=6.5, r=3.0, semente=1):
    def faz():
        b = bloco('arvores')
        b.k.tube((x, y - 0.4, z), (x + 0.15, y + h * 0.45, z), 0.42, 0.28, 9, 'BarkDark', (False, False))
        for i in range(4):
            a = math.tau * i / 4 + semente
            b.k.tube((x + 0.12, y + h * 0.36, z), (x + math.cos(a) * r * 0.5, y + h * 0.68, z + math.sin(a) * r * 0.5), 0.18, 0.09, 6, 'BarkDark', (False, False))
        copa(b, x, y + h * 0.78, z, r, semente)
        b.solido(x - 0.32, y - 0.4, z - 0.32, x + 0.32, y + h * 0.5, z + 0.32)
    o.depois.append(faz)


def palmeira(o, x, y, z, h=9.0, semente=1, comp=2.6):
    def faz():
        b, rng = bloco('arvores'), random.Random(semente)
        niveis = [(0.0, 0.3), (0.06, 0.24), (0.35, 0.2), (0.6, 0.23), (0.93, 0.15)]
        for (t0, r0), (t1, r1) in zip(niveis, niveis[1:]): b.k.tube((x, y - 0.3 + (h + 0.3) * t0, z), (x, y - 0.3 + (h + 0.3) * t1, z), r0, r1, 9, 'Concrete', (False, False))
        b.k.tube((x, y + h * 0.92, z), (x, y + h, z), 0.17, 0.09, 8, 'LeafLight', (False, True))
        n = 13
        for i in range(n):
            a = math.tau * i / n + rng.uniform(-0.12, 0.12)
            c, s, sobe_ = math.cos(a), math.sin(a), 0.75 if i % 2 else 0.35
            L = comp * rng.uniform(0.88, 1.08)
            pts = [(L * t, h - 0.05 + L * (sobe_ * math.sin(math.pi * t * 0.62) * 0.8 - 0.42 * t * t), w) for t, w in ((0.0, 0.05), (0.25, 0.3), (0.55, 0.4), (0.8, 0.3), (1.0, 0.03))]
            for (u0, v0, w0), (u1, v1, w1) in zip(pts, pts[1:]):
                for lado in (-1, 1):
                    q = [(x + c * u - s * w * lado, y + v - w * 0.5 * (w > 0.04), z + s * u + c * w * lado) for u, v, w in ((u0, v0, w0), (u1, v1, w1))]
                    e = [(x + c * u, y + v, z + s * u) for u, v in ((u0, v0), (u1, v1))]
                    f = (e[0], e[1], q[1], q[0])
                    for ordem in (1, -1): b.k.quad(*f[::ordem], 'PalmLeaf' if lado > 0 else 'LeafMid')
        b.solido(x - 0.2, y - 0.3, z - 0.2, x + 0.2, y + h * 0.9, z + 0.2)
    o.depois.append(faz)


def gambiarra_festa(b, pts, passo=0.6, cores=('TorchGlow', 'HotSpark', 'TorchGlow'), r=0.055, cai=0.0, fio='MetalDark'):
    resto = 0.0
    for p, q in zip(pts, pts[1:]):
        p, q = Vector(p), Vector(q)
        L = (q - p).length
        em = lambda t: p.lerp(q, t) - Vector((0, cai * 4 * t * (1 - t), 0))
        m = max(1, round(L / 1.6)) if cai else 1
        if fio:
            for i in range(m): b.d.tube(em(i / m), em((i + 1) / m), 0.012, sides=3, color=fio, caps=(False, False))
        v = resto
        while v < L:
            c = em(v / L)
            b.g.tube((c.x, c.y - r * 2.0, c.z), (c.x, c.y, c.z), r, r * 0.6, 5, cores[round((v + p.x) / passo) % len(cores)])
            v += passo
        resto = v - L


def bandeirinhas(o, a, c, cai=0.5, semente=1, cores=('ClothRed', 'ClothYellow', 'ClothBlue', 'PlasterMint', 'ClothPink', 'White')):
    def faz():
        b = bloco('bandeirinhas')
        p, q = Vector(a), Vector(c)
        L = (q - p).length
        n = max(4, round(L / 0.42))
        em = lambda t: p.lerp(q, t) - Vector((0, cai * 4 * t * (1 - t), 0))
        for i in range(n): b.d.tube(em(i / n), em((i + 1) / n), 0.012, sides=3, color='ClothWhite', caps=(False, False))
        rumo = (q - p).normalized() * 0.13
        for i in range(n):
            m, cor = em((i + 0.5) / n), cores[(i * 5 + semente) % len(cores)]
            e, d = m - rumo, m + rumo
            f = [e, e - Vector((0, 0.36, 0)), m - Vector((0, 0.25, 0)), d - Vector((0, 0.36, 0)), d]
            for g in ((f[0], f[1], f[2]), (f[0], f[2], f[4]), (f[2], f[3], f[4])):
                b.d.tri(*g, cor)
                b.d.tri(*g[::-1], cor)
    o.depois.append(faz)


