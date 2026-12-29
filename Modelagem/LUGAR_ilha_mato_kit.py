from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_cidade_porto, OFICINA_acervo_ilha_mato
from OFICINA_natureza import *
from OFICINA_rocha import *
from OFICINA_chao import Chao
from OFICINA_natureza import rocha, pedregulho
from OFICINA_acervo_cidade_civico import leve
import OFICINA_acervo_forma as verde
from LUGAR_ilha_campo_kit import chao_de, portao, pisado, liga_portas
from LUGAR_porto_comercio_kit import cama, volta, posta, letreiro, toldo, lustra, grade_ferro, telheiro, depois, maos

pintura('m_cal', 'PlasterWhite', 'PlasterCream', 'WoodDark')
pintura('m_mostarda', 'PlasterOchre', 'PlasterOchre')
pintura('m_ceu', 'PlasterSky', 'PlasterSky')
pintura('m_vinho', 'TimberRed', 'TimberRed', 'PlasterCream')
estilos['m_tora'] = dict(estilos['tabua'], base='LogLight', tons=('LogLight',), raros=('BarkLight',), moldura='WoodDark', topo='WoodDark', vao='WoodDark', tinta=0.0, relevo=0.0)
estilos['m_tabua'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight', 'WoodLight'), raros=('WoodLight',), moldura='WoodDark', topo='WoodDark', vao='WoodLight', tinta=0.35, relevo=0.1)
estilos['m_taipa'] = dict(estilos['reboco_creme'], base='AdobeLight', tons=('AdobeLight', 'AdobeDark'), raros=('Clay',), moldura='WoodDark', topo='AdobeDark', vao='AdobeLight', tinta=0.0, relevo=0.0, descasca=False)
estilos['m_barro'] = dict(estilos['m_taipa'], base='AdobeDark', tons=('AdobeDark', 'Clay'))
for nome_, base_, moldura_ in (('m_ripa_verde', 'PaintGreen', 'PlasterCream'), ('m_ripa_vinho', 'TimberRed', 'PlasterCream'), ('m_ripa_mar', 'LabTeal', 'PlasterWhite'), ('m_ripa_amarela', 'PlasterOchre', 'PlasterWhite'), ('m_ripa_branca', 'PlasterWhite', 'PaintGreen')): estilos[nome_] = dict(estilos['tabua'], base=base_, tons=(base_,), raros=(base_,), moldura=moldura_, topo='WoodDark', vao=moldura_, tinta=0.0, relevo=0.0)
estilos['m_zinco'] = dict(estilos['ardosia'], base='SteelGrayLight', tons=('SteelGrayLight', 'MetalLight', 'Rust'), raros=('Rust',), topo='SteelGrayDark', fiada=1.5, pedra=(0.8, 1.6), tinta=0.4, relevo=0.0, cume='SteelGrayDark')
estilos['m_telha_azul'] = dict(estilos['telha_barro'], base='RoofBlue', tons=('RoofBlue', 'RoofSlate'), raros=('RoofSlateDark',), topo='RoofSlateDark', cume='RoofSlateDark')
estilos['m_sape'] = dict(estilos['palha'], base='DryBush', tons=('HayDark', 'DryBush', 'KhakiDark'), raros=('DeadWood',), topo='KhakiDark', fiada=0.5, pedra=(0.5, 1.1), tinta=0.55, relevo=0.4, alto=0.09, cume='KhakiDark')
estilos['m_cavaco'] = dict(estilos['telha_madeira'], raros=('DeadWood', 'BarkLight'))
for nome_, cima_, baixo_, alto_ in (('q_ocre', 'porto_ocre', 'm_vinho', 1.0), ('q_banho', 'porto_azul', 'barra_azul', 1.5), ('q_cal', 'm_cal', 'faixa_azul', 0.85), ('q_barro', 'm_taipa', 'm_barro', 0.95), ('q_menta', 'porto_menta', 'barra_verde', 1.2), ('q_pessego', 'porto_pessego', 'm_vinho', 0.95), ('q_azul', 'porto_azul', 'faixa_mar', 0.95), ('q_branco', 'porto_branco', 'faixa_mar', 0.8), ('q_ripa', 'm_ripa_branca', 'm_ripa_verde', 1.0), ('q_guarda', 'porto_ocre', 'm_ripa_verde', 1.0), ('q_sala', 'porto_branco', 'porto_ocre', 0.9), ('q_ripa_mar', 'm_ripa_branca', 'm_ripa_mar', 1.0)): estilos[nome_] = dict(estilos[cima_], meia=(alto_, baixo_))
pisos['terra'] = dict(lado=(3, 3), tons=('AdobeDark',), chance=0.0)
cor_piso['terra'] = 'AdobeDark'
borda_piso['terra'] = 'AdobeDark'
estilos['m_estrado'] = dict(estilos['m_tabua'], base='PlankDark', tons=('PlankDark',), raros=('PlankDark',), tinta=0.0, relevo=0.0)
estilos['m_onibus'] = dict(estilos['chapa'], base='MechaYellow', tons=('MechaYellow',), raros=('Rust',), moldura='SteelGrayDark', vao='SteelGrayDark', topo='PlasterOchre', juntas=(1.8, 0, 0.05, 0.02, 'SteelGrayDark'))
estilos['m_pedra'] = dict(estilos['fundacao'])
estilos['m_circo'] = dict(estilos['porto_creme'], meia=(1.0, 'm_vinho'))
estilos['m_zinco_parede'] = dict(estilos['chapa'], base='SteelGrayLight', tons=('SteelGrayLight', 'MetalLight'), raros=('Rust',), moldura='PlasterCream', vao='SteelGrayDark', topo='SteelGrayDark')
estilos['m_onibus_dentro'] = dict(estilos['porto_menta'], meia=(1.0, 'm_zinco_parede'), descasca=False)
for nome_, base_, segunda_ in (('m_terra', 'Dirt', 'Soil'), ('m_musgo', 'MossRock', 'RockMid')): estilos[nome_] = dict(estilos['rocha_lisa'], base=base_, tons=(base_, segunda_), raros=(base_,), topo=base_, vao=base_)
mata = ('JungleGrass', 'MeadowGrass', 'JungleGrassDark')


def mapa(o, cor, x, z, w, d, redondo=1): o.marca('marca', cor, x, 0, z, 0, w, redondo, d)


def tronco(o, x, z, r): o.marca('tronco', '', x, 0, z, 0, min(4, r))


def achado(o, tag, x, z, y=None): o.ponto(None, 'saque', tag, x, o.terreno(x, z) if y is None else y, z, 0, 0.5, 0)


def mato(o, *lugares, cores=mata, alto=0.42):
    def faz():
        for i, (x, z, r) in enumerate(lugares):
            while r > 0.3 and pisado(o, x, z, r): r -= 0.15
            if r > 0.3: capim(bloco('mato_%d_%d' % (round(x / 14), round(z / 14))), x, o.terreno(x, z), z, r, max(4, round(r * 9)), 7 + i, alto, cores)
    o.depois.append(faz)


def mancha(o, x, z, rx, rz, cor='Dirt', semente=1, y=0.03, n=22, nome='chao'):
    y += (semente % 5) * 0.009

    def faz():
        rng = random.Random(semente)
        f = [rng.uniform(0.8, 1.08) for _ in range(n)]
        pt = lambda i, q, s=0: (x + math.sin(math.tau * i / n) * rx * f[i % n] * q, y + s, z + math.cos(math.tau * i / n) * rz * f[i % n] * q)
        k = bloco(nome).d
        for i in range(n):
            k.tri(pt(i, 0.86), pt(i + 1, 0.86), (x, y, z), cor)
            k.quad(pt(i, 1, -y - 0.05), pt(i + 1, 1, -y - 0.05), pt(i + 1, 0.86), pt(i, 0.86), cor)
    o.depois.append(faz)


def clareira(o, x, z, rx, rz, cor='Dirt', semente=1, n=22):
    rng = random.Random(semente)
    pts = [(x + math.sin(math.tau * i / n) * rx * q, z + math.cos(math.tau * i / n) * rz * q) for i, q in ((i, rng.uniform(0.9, 1.06)) for i in range(n))]
    areia = cor.startswith('Sand')
    return chao_de(o).praca(pts, 'areia' if areia else 'terra', raio=1.5, nome='clareira', **({} if cor in ('Dirt', 'BeachSand') else dict(tons=(cor,), ordem=2.5)))


def caminho(o, pts, w=1.6, piso='laje_rasa', solta=(), **op): return chao_de(o).calcada(pts, w, piso, curva=3.0, solta=solta, nome='caminho', **op)


def tomba(o, nome, x, z, yaw=0, pitch=0, roll=0, y=0.0, s=1.0, semente=0, bloco_='tralha'):
    def faz():
        b = bloco(bloco_)
        with b.frame(x, y, z, yaw, pitch, roll, s): desenha(b, nome, 0, 0, 0, 0, semente)
    o.depois.append(faz)


def toras(c, x0, x1, z0, z1, y0, y1, r=0.165, sobra=0.3, lados='nslo', cor='LogLight'):
    def faz(b):
        t = c.te
        X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
        for lado in lados:
            eixo, sinal = lados_ret[lado]
            borda = {'n': Z1, 's': Z0, 'l': X1, 'o': X0}[lado]
            a, d = (X0, X1) if eixo else (Z0, Z1)
            y = y0 + r * (1 if eixo else 2)
            while y + r <= y1 + 0.05:
                cortes = []
                for f in c.furadas:
                    if f['para'] != 'fora' and not (f['para'] in c.salas and c.salas[f['para']].ceu) or f['lado'] != lado or not f['lo'] - 0.24 < y < f['hi'] + 0.24: continue
                    m = f['frente'][0] if eixo else f['frente'][1]
                    if a < m < d and abs((f['frente'][1] if eixo else f['frente'][0]) - borda) < 0.6: cortes.append((m - f['w'] / 2 - 0.2, m + f['w'] / 2 + 0.2))
                u = a - sobra
                for p, q in sorted(cortes) + [(d + sobra, 0)]:
                    if p - u > 0.15:
                        pt = lambda v: (v, y, borda) if eixo else (borda, y, v)
                        b.k.tube(pt(u), pt(p), r, None, 8, cor, (False, False), False)
                        for v, s in ((u, -1), (p, 1)): b.k.tube(pt(v), pt(v + s * 0.012), r * 0.99, r * 0.93, 8, 'LogEnd', (True, True), False)
                    u = q
                y += 2 * r
    depois(c, faz)


def placa(b, pts, z0, z1, cor, solido=True):
    if giro_pol(pts) > 0: pts = pts[::-1]
    b.k.pol([(x, y, z1) for x, y in pts[::-1]], cor)
    b.k.pol([(x, y, z0) for x, y in pts], cor)
    for (x0, y0), (x1, y1) in zip(pts, pts[1:] + pts[:1]): b.k.quad((x0, y0, z1), (x1, y1, z1), (x1, y1, z0), (x0, y0, z0), cor)
    if solido: b.casco([(x, y, z) for x, y in pts for z in (z0, z1)])


def taipa(c, *pedacos):
    def faz(b):
        rng = random.Random(5)
        for x, y, z, yaw, w, h in pedacos:
            with b.frame(x, y, z, yaw):
                n = 9
                volta = [(math.cos(math.tau * i / n) * w / 2 * rng.uniform(0.75, 1.1), math.sin(math.tau * i / n) * h / 2 * rng.uniform(0.75, 1.1)) for i in range(n)]
                b.d.pol([(u, v, 0.012) for u, v in volta], 'AdobeDark')
                dentro = lambda u, v: (u / w) ** 2 + (v / h) ** 2 < 0.15
                for i in range(int(w / 0.17)):
                    u = -w / 2 + 0.17 * (i + 0.5)
                    m = h / 2 * math.sqrt(max(0, 1 - (2 * u / w) ** 2)) * 0.86
                    if m > 0.1: b.d.tube((u, -m, 0.03), (u + 0.02, m, 0.03), 0.026, None, 5, 'BarkDark', (True, True), False)
                for i in range(int(h / 0.2)):
                    v = -h / 2 + 0.2 * (i + 0.5)
                    m = w / 2 * math.sqrt(max(0, 1 - (2 * v / h) ** 2)) * 0.86
                    if m > 0.1: b.d.tube((-m, v, 0.055), (m, v + 0.02, 0.055), 0.018, None, 5, 'DeadWood', (True, True), False)
    depois(c, faz)


def placas_no_poste(o, x, z, yaw, textos, cor='WoodDark'):
    def faz():
        b = bloco('placas')
        with b.frame(x, o.terreno(x, z), z, yaw):
            alto = 1.35 + 0.42 * len(textos)
            b.k.tube((0, -0.2, 0), (0, alto, 0), 0.065, 0.05, 7, 'BarkDark', solid=True)
            for i, (texto, fundo, tinta, giro_) in enumerate(textos):
                w = max(0.9, len(texto) * 0.115 + 0.2)
                with b.frame(0, alto - 0.28 - i * 0.42, 0.06, giro_, 0, (2, -3, 4)[i % 3]):
                    b.k.tijolo(-w / 2, -0.15, 0, w / 2, 0.15, 0.035, fundo)
                    escrita(b, texto, 0, 0, 0.04, 0, 0.14, tinta, 'k', w * 0.9)
    o.depois.append(faz)


def bancos_de_tora(o, x, z, raio, angs, comp=1.5):
    def faz():
        b = bloco('fogo_volta')
        for a in angs:
            with b.frame(x + math.sin(math.radians(a)) * raio, 0, z + math.cos(math.radians(a)) * raio, a):
                b.k.tube((-comp / 2, 0.2, 0), (comp / 2, 0.2, 0), 0.21, 0.19, 8, 'BarkDark', (False, False), False)
                for s in (-1, 1): b.k.tube((s * comp / 2, 0.2, 0), (s * (comp / 2 + 0.01), 0.2, 0), 0.2, 0.18, 8, 'LogEnd', (True, True), False)
                b.solido(-comp / 2, 0, -0.19, comp / 2, 0.4, 0.19)
    o.depois.append(faz)


def cerca_rustica(o, pts, h=1.0, passo=1.7, cor='BarkDark', fios=2, solido=True):
    def faz():
        b, rng = bloco('cerca'), random.Random(round(pts[0][0] * 3 + pts[0][1]))
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            n = max(1, round(math.hypot(x1 - x0, z1 - z0) / passo))
            em = [(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n) for i in range(n + 1)]
            for i, (x, z) in enumerate(em):
                if i or (x0, z0) == pts[0]: b.d.tube((x, -0.2, z), (x + rng.uniform(-0.05, 0.05), h + rng.uniform(-0.08, 0.1), z + rng.uniform(-0.05, 0.05)), 0.06, 0.045, 6, cor)
            for (xa, za), (xb, zb) in zip(em, em[1:]):
                for q in range(fios):
                    y = h * (0.42 + 0.44 * q)
                    b.d.tube((xa, y + rng.uniform(-0.05, 0.05), za), (xb, y + rng.uniform(-0.05, 0.05), zb), 0.036, 0.03, 5, 'BarkLight', (False, False), False)
            if solido:
                with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, math.degrees(math.atan2(x1 - x0, z1 - z0)) - 90): b.solido(-math.hypot(x1 - x0, z1 - z0) / 2, 0, -0.06, math.hypot(x1 - x0, z1 - z0) / 2, h, 0.06)
    o.depois.append(faz)


def lampiao_fora(o, x, z, yaw, y=2.0, nome='lanterna_parede', alcance=8.5, forca=1.8): return o.poe(nome, x, z, yaw, y=y, alcance=alcance, forca=forca)


def coloca(o, *itens):
    for nome, x, z, *resto in itens:
        op = resto.pop() if resto and isinstance(resto[-1], dict) else {}
        o.poe(nome, x, z, *resto, **op)


def poste(o, x, z, yaw=0, moderno=True, forca=2.2):
    o.poe('p_poste_praca' if moderno else 'lanterna_poste', x, z, yaw, **(dict(alcance=12, forca=forca * 1.4) if moderno else dict(y=0.0)))


def franja_palha(c, x0, x1, y, z, yaw=0, h=0.34, semente=1):
    def faz(b):
        rng, L = random.Random(semente), x1 - x0
        with b.frame((x0 + x1) / 2, y, z, yaw):
            n = max(4, round(L / 0.16))
            for i in range(n):
                q = h * rng.uniform(0.6, 1.1)
                b.d.box((-L / 2 + L * (i + 0.5) / n, 0.06 - q / 2, 0.02 + (i % 3) * 0.056), (L / n * 1.35, q, 0.05), ('HayDark', 'DryBush', 'KhakiDark')[rng.randrange(3)], (0, -8, rng.uniform(-9, 9)))
    depois(c, faz)


def dupla(k, pts, cor, avesso=None):
    k.pol(pts, cor)
    k.pol(pts[::-1], avesso or cor)


def casca_grossa(b, p, esp=0.12):
    p = [Vector(q) for q in p]
    n = (p[1] - p[0]).cross(p[-1] - p[0])
    if n.length < 1e-6: n = (p[2] - p[1]).cross(p[0] - p[1])
    n.normalize()
    b.casco([q + n * s for q in p for s in (0, -esp)])


def arvorona(o, x, z, h, r, copas, nome='arvorona', semente=1, cor='BarkDark', folhas=('LeafMid', 'JungleGrass', 'LeafLight', 'JungleGrassDark')):
    def faz():
        b, rng = bloco(nome), random.Random(semente)
        n = 10
        onda_ = [rng.uniform(0.85, 1.15) for _ in range(n)]
        aneis = []
        for t, q in ((-0.03, 1.75), (0.03, 1.35), (0.1, 1.08), (0.3, 0.95), (0.6, 0.86), (0.85, 0.7), (1.0, 0.45)): aneis.append([(x + math.cos(math.tau * i / n) * r * q * (1 + (onda_[i] - 1) * (2.2 if t < 0.05 else 1)) + 0.25 * math.sin(t * 3), h * t, z + math.sin(math.tau * i / n) * r * q * (1 + (onda_[i] - 1) * (2.2 if t < 0.05 else 1))) for i in range(n)])
        b.k.rings(aneis, lambda a, i: 'BarkDark' if (a * 3 + i) % 7 else 'RootDark', smooth=False)
        b.casco([(x + math.cos(math.tau * i / 8) * r * q, y, z + math.sin(math.tau * i / 8) * r * q) for i in range(8) for y, q in ((-0.5, 1.2), (h * 0.95, 0.85))])
        for i, (cx, cy, cz, cr) in enumerate(copas):
            b.k.path([(x + 0.2, h * 0.72, z), ((x + cx) / 2, (h * 0.75 + cy) / 2 + 0.5, (z + cz) / 2), (cx, cy, cz)], [r * 0.36, r * 0.25, r * 0.12], 6, 'BarkDark', (False, False), False)
            for q in range(4):
                a, s = q * 1.9 + i, cr * rng.uniform(0.55, 0.72)
                centro = (cx + math.cos(a) * cr * 0.55 * (q > 0), cy + (0.35 * cr if q == 0 else rng.uniform(-0.1, 0.2) * cr), cz + math.sin(a) * cr * 0.55 * (q > 0))
                tom_ = folhas[(i + q) % 3]
                b.k.blob(centro, (s * 1.1, s * 0.72, s * 1.1), lambda d, t=tom_: t if d.y > -0.2 else folhas[3], 1, 0.16, semente * 31 + i * 7 + q)
    o.depois.append(faz)
    tronco(o, x, z, min(4, r * 2))


def tora_caida(o, x, z, yaw=0, comp=4.5, r=0.42, semente=1):
    def faz():
        b, rng = bloco('toras_%d' % round(x / 13)), random.Random(semente)
        with b.frame(x, 0, z, yaw):
            n = 10
            anel = lambda v, q: [(v + 0.12 * math.sin(i * 2.3 + v) * (q > 0.9), r * 0.85 + math.sin(math.tau * i / n) * r * q, math.cos(math.tau * i / n) * r * q) for i in range(n)]
            b.k.rings([anel(-comp / 2, 1.12), anel(-comp / 4, 1.0), anel(comp / 4, 0.94), anel(comp / 2, 0.86)], lambda a, i: 'BarkDark' if (a + i) % 4 else 'BarkGray', (False, False), False)
            for s, q in ((-1, 1.08), (1, 0.83)):
                b.k.rings([anel(s * comp / 2, q), anel(s * (comp / 2 - 0.5), q * 0.62)], 'LogEnd' if s < 0 else 'WoodDark', (False, True), False, True)
            for i in range(7): b.d.blob((rng.uniform(-0.45, 0.45) * comp, r * 1.75, rng.uniform(-0.2, 0.2)), (rng.uniform(0.2, 0.5), 0.09, rng.uniform(0.15, 0.3)), ('MossGreen', 'JungleGrassDark')[i % 2], 0, 0.2, i)
            for i in range(6): b.d.torneia([(0.13, 0), (0.15, 0.03), (0.03, 0.07)], 'MushroomCream' if i % 2 else 'MushroomRed', 8, (rng.uniform(-0.45, 0.45) * comp, r * 1.1, r * 0.95))
            b.k.tube((comp * 0.12, r * 1.5, 0), (comp * 0.2, r * 1.5 + 0.8, 0.3), 0.12, 0.05, 6, 'BarkDark')
            b.solido(-comp / 2, 0, -r * 0.9, comp / 2, r * 1.75, r * 0.9)
    o.depois.append(faz)


def juncos(o, *lugares):
    def faz():
        for x, z, r in lugares:
            b, rng = bloco('juncos_%d' % round(x / 13)), random.Random(round(x * 7 + z))
            for i in range(round(r * 13)):
                a, d = rng.uniform(0, math.tau), r * math.sqrt(rng.random())
                px, pz, h, g = x + math.cos(a) * d, z + math.sin(a) * d, rng.uniform(1.0, 1.9), rng.uniform(0, math.tau)
                t = (px + math.cos(g) * 0.16, h, pz + math.sin(g) * 0.16)
                b.d.path([(px, -0.05, pz), ((px + t[0]) / 2, h * 0.6, (pz + t[2]) / 2), t], [0.022, 0.017, 0.012], 4, ('JungleGrass', 'JungleGrassDark', 'MossGreen')[i % 3], (False, False), False)
                if i % 3 == 0: b.d.tube((t[0], h - 0.05, t[2]), (t[0], h + 0.24, t[2]), 0.045, 0.035, 6, 'BarkDark')
            capim(b, x, 0, z, r, round(r * 12), round(x), 0.7, mata)
    o.depois.append(faz)


def beira(o, dist, largura, calado=3.0):
    o.agua = -2.2
    o.chao = lambda x, z: 0.0 if z > -dist else -2.2 - calado
    o.alcance = 46.0
    mar(o, dist, largura, calado, -2.2, 180)


def estacas(o, pontos, y, pe=-6.0, r=0.15, cor='BarkDark', nome='estacas'):
    def faz():
        for i, (x, z) in enumerate(pontos):
            b = bloco('%s_%d' % (nome, round(z / 14)))
            b.k.tube((x, pe, z), (x, y, z), r * 1.1, r, 7, cor, (False, True), False)
            b.d.tube((x, -2.75, z), (x, -2.0 + 0.1 * (i % 3), z), r * 1.16, r * 1.13, 7, 'MossRock', (False, False), False)
            b.solido(x - r, pe, z - r, x + r, y, z + r)
    o.depois.append(faz)


def escada_agua(o, x, z, yaw, y, w=1.9, ate=-3.5, pe=-5.6, piso='PlankLight', lado='WoodDark', guarda=True):
    def faz():
        b = bloco('escada_mar_%d' % round(x + z * 2))
        n = math.ceil((y - ate) / 0.2)
        with b.frame(x, y, z, yaw):
            for i in range(1, n):
                h = -i * 0.2
                h += next((q for q in (0, 0.04, -0.04, 0.07, 0.1) if abs(y + h + q + 2.2) > 0.034 and abs(y + h + q + 2.15) > 0.034))
                seco = y + h > -2.3
                b.k.tijolo(-w / 2, pe - y, (i - 1) * 0.3, w / 2, h - 0.05 * seco, i * 0.3, lado, sem='b', topo='BarkDark')
                if seco: b.d.tijolo(-w / 2 - 0.05, h - 0.05, (i - 1) * 0.3, w / 2 + 0.05, h, i * 0.3 + 0.035, piso)
            L = (n - 1) * 0.3
            b.casco([(u, v, s) for u in (-w / 2, w / 2) for v, s in ((-0.2, 0), (pe - y, 0), (-n * 0.2 + 0.2, L), (pe - y, L))])
            if guarda:
                m = min(L, (y + 1.7) / 0.2 * 0.3)
                for s in (-1, 1):
                    p, q = Vector((s * (w / 2 - 0.05), 0.85, 0.1)), Vector((s * (w / 2 - 0.05), 0.85 - m / 1.5, m))
                    b.k.path([p, q], 0.045, 6, 'BarkLight', (True, True), False)
                    for t in (0.0, 0.5, 1.0): b.k.tube(p.lerp(q, t) - Vector((0, 0.95, 0)), p.lerp(q, t), 0.05, None, 6, 'BarkDark')
    o.depois.append(faz)


def rampa(o, x, z, yaw, y0, y1, w, comp, cor='PlankDark', pe=None, tabuas=True, nome='rampa'):
    def faz():
        b = bloco(nome)
        cai = (y1 - y0) / comp
        with b.frame(x, y0, z, yaw):
            n = round(comp / 0.3)
            for i in range(n if tabuas else 0):
                a, c = comp * i / n, comp * (i + 1) / n - 0.02
                b.k.pol([(-w / 2, a * cai, a), (-w / 2, c * cai, c), (w / 2, c * cai, c), (w / 2, a * cai, a)], cor if i % 3 else 'PlankLight')
                if i % 2 == 0: b.d.tijolo(-w / 2 + 0.06, (a + 0.1) * cai, a + 0.1, w / 2 - 0.06, (a + 0.1) * cai + 0.035, a + 0.15, 'WoodDark', sem='b')
            base = (pe - y0) if pe is not None else None
            baixo = lambda v: base if pe is not None else v * cai - 0.16
            f = [(0, 0), (comp, comp * cai), (comp, baixo(comp)), (0, baixo(0))]
            for s in (-1, 1):
                q = [(s * w / 2, h - (0.012 if j < 2 else 0), v) for j, (v, h) in enumerate(f)]
                b.k.pol(q if s > 0 else q[::-1], 'WoodDark')
            if pe is None: b.k.pol([(-w / 2, baixo(0), 0), (w / 2, baixo(0), 0), (w / 2, baixo(comp), comp), (-w / 2, baixo(comp), comp)], 'WoodDark')
            b.k.quad((-w / 2, baixo(comp), comp), (w / 2, baixo(comp), comp), (w / 2, comp * cai - 0.012, comp), (-w / 2, comp * cai - 0.012, comp), 'WoodDark')
            b.k.quad((w / 2, baixo(0), 0), (-w / 2, baixo(0), 0), (-w / 2, -0.012, 0), (w / 2, -0.012, 0), 'WoodDark')
            b.k.pol([(-w / 2, -0.012, 0), (-w / 2, comp * cai - 0.012, comp), (w / 2, comp * cai - 0.012, comp), (w / 2, -0.012, 0)], 'WoodDark')
            b.casco([(u, h, v) for u in (-w / 2, w / 2) for v, h in f])
    o.depois.append(faz)


def arrimo(o, x0, x1, z, pe=-6.0, topo=0.12, cor='WoodDark', vaos=()):
    def faz():
        b, rng = bloco('arrimo'), random.Random(4)
        cortes = [x0] + [v for q in sorted(vaos) for v in q] + [x1]
        for a, c in zip(cortes[::2], cortes[1::2]):
            if c - a < 0.1: continue
            n = max(1, round((c - a) / 0.42))
            for i in range(n):
                u, v = a + (c - a) * i / n, a + (c - a) * (i + 1) / n
                b.k.tijolo(u + 0.012, pe, z - 0.2 + rng.uniform(-0.03, 0.03), v - 0.012, topo - 0.1, z + 0.12, ('BarkDark', 'WoodDark', 'DeadWood')[rng.randrange(3)])
            b.k.tijolo(a, topo - 0.1, z - 0.3, c, topo, z + 0.24, cor)
            b.solido(a, pe, z - 0.25, c, topo, z + 0.2)
        n = round((x1 - x0) / 0.62)
        for i in range(n):
            u, v = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            b.k.tijolo(u + 0.01, -0.12, z + 0.2, v - 0.01, 0.05 - rng.uniform(0, 0.008), z + 3.3 + rng.uniform(-0.25, 0.1), ('PlankDark', 'PlankLight', 'DeadWood', 'PlankDark')[rng.randrange(4)])
        b.solido(x0, -3.4, z + 0.2, x1, 0.05, z + 3.3)
    o.depois.append(faz)


def redes_ao_vento(o, x0, x1, z, alto=2.6, yaw=0, semente=1, cor='LabTeal'):
    def faz():
        b, rng, L = bloco('redes'), random.Random(semente), x1 - x0
        with b.frame((x0 + x1) / 2, 0, z, yaw):
            n = max(1, round(L / 2.6))
            for i in range(n + 1): b.k.tube((-L / 2 + L * i / n, -0.3, 0), (-L / 2 + L * i / n, alto + 0.15, 0), 0.07, 0.05, 7, 'BarkDark', solid=True)
            for i in range(n):
                a, w = -L / 2 + L * i / n, L / n
                m, p = 9, 6
                pt = lambda u, v: (a + w * u / m, alto - (alto - 0.5) * v / p * (0.82 + 0.18 * math.cos(u * 1.4 + i)) - 0.28 * math.sin(math.pi * u / m), 0.09 * math.sin(u * 1.1 + v + i))
                for u in range(m):
                    for v in range(p):
                        for q, r in (((u, v), (u + 1, v + 1)), ((u + 1, v), (u, v + 1))): b.d.tube(pt(*q), pt(*r), 0.009, None, 3, cor, (False, False), False)
                b.d.path([pt(u, 0) for u in range(m + 1)], 0.018, 4, 'Rope', (False, False), False)
                for u in range(0, m + 1, 3): b.d.blob(pt(u, 0), 0.07, ('ClothOrange', 'EyeWhite')[u % 2], 0)
    o.depois.append(faz)


def monta_pedida():
    for nome in args():
        if nome in pecas: pecas[nome]()
