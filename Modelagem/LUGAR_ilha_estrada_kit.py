from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_cidade_civico, OFICINA_acervo_cidade_porto, OFICINA_acervo_ilha_estrada
from OFICINA_acervo_cidade_porto import fio, varal_roupa
from OFICINA_acervo_ilha_estrada import placaPintada
from OFICINA_natureza import pedregulho
from ABISMO_natureza import capim
import OFICINA_acervo_forma as jardim
from OFICINA_margem import escadaria
from OFICINA_acervo_cidade_civico import leve
from OFICINA_chao import Chao
from OFICINA_acervo_forma import arbusto, canteiro_de, trepadeira, flores as floresDe
import numpy as np

for modulo_ in (OFICINA_acervo_cidade_civico, OFICINA_acervo_cidade_porto, OFICINA_acervo_ilha_estrada):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

for dados_ in (('est_vermelho', 'Red', 'HullRed'), ('est_branco', 'PlasterWhite', 'PlasterWhite'), ('est_cal', 'PlasterWhite', 'PlasterCream'), ('est_petroleo', 'LabTeal', 'LabTeal'), ('est_laranja', 'JumpOrange', 'JumpOrange'), ('est_amarelo', 'MechaYellow', 'MechaYellow'), ('est_azul', 'AirlinerTeal', 'AirlinerTeal'), ('est_marinho', 'DeepBlue', 'DeepBlue')): pintura(*dados_)
estilos['est_tijolo'] = dict(estilos['reboco_creme'], base='Brick', tons=('Brick',), raros=('Brick',), moldura='PlasterCream', topo='ConcreteDark', vao='PlasterCream', tinta=0.0, relevo=0.0)
estilos['est_tabua_vermelha'] = dict(estilos['tabua'], base='TimberRed', tons=('TimberRed', 'TimberRedDark'), raros=('TimberRed',), moldura='PlasterWhite', topo='WoodDark', vao='PlasterWhite', fiada=0.3, tinta=0.5, relevo=0.25, alto=0.016)
estilos['est_tabua_verde'] = dict(estilos['est_tabua_vermelha'], base='PaintGreen', tons=('PaintGreen',), raros=('PaintGreen',), vao='PlasterCream', moldura='PlasterCream')
estilos['est_tabua'] = dict(estilos['est_tabua_vermelha'], base='PlankLight', tons=('PlankLight', 'WoodLight'), raros=('PlankDark',), vao='WoodDark', moldura='WoodDark')
estilos['est_pedra'] = dict(estilos['fundacao'], relevo=0.2, alto=0.08, moldura='PlasterWhite')


def meia(nome, cima, baixo, alto=1.15): estilos[nome] = dict(estilos[cima], meia=(alto, baixo))


meia('m_farol', 'est_branco', 'est_vermelho', 1.0)
meia('m_casa', 'porto_creme', 'barra_azul', 1.0)
meia('m_quarto', 'porto_creme', 'porto_azul', 1.1)
meia('m_maquina', 'est_branco', 'est_petroleo', 1.3)
meia('m_loja', 'est_branco', 'barra_verde', 1.2)
meia('m_laranja', 'porto_creme', 'est_laranja', 1.1)
meia('m_diner', 'porto_creme', 'est_petroleo', 1.1)
meia('m_oficina', 'est_branco', 'est_amarelo', 1.1)
meia('m_madeira', 'porto_creme', 'est_tabua', 1.1)
meia('m_ocre', 'porto_creme', 'porto_ocre', 1.1)
meia('m_banho', 'porto_branco', 'barra_azul', 1.6)
meia('m_rosa', 'porto_creme', 'porto_rosa', 1.1)

lugares = {}


def lugar(f):
    lugares[f.__name__] = f
    return f


def roda_lugares():
    for nome in args():
        if nome in lugares: lugares[nome]()


def no_piso(o, x, z, folga=0.0):
    xs, zs = np.array([x, x + folga, x - folga, x, x]), np.array([z, z, z, z + folga, z - folga])
    return any(f.tem(xs, zs).any() for c in getattr(o, 'chaos', ()) for f in c.formas)


def lampadinhas(o, a, c, n=9, cai=0.6, cores=('HotSpark',), luzes=1, cor='TorchGlow', alcance=8.0, forca=1.4, fio_=True):
    if fio_: fio(o, a, c, cai, 0.014)

    def faz():
        p, q = Vector(a), Vector(c)
        for i in range(n):
            t = (i + 0.5) / n
            v = p.lerp(q, t) - Vector((0, math.sin(math.pi * t) * cai, 0))
            b = bloco('luzinhas_%d_%d' % (round(v.x / 20), round(v.z / 20)))
            b.d.tube((v.x, v.y - 0.05, v.z), (v.x, v.y + 0.01, v.z), 0.022, None, 5, 'ClothBlack', (True, True))
            b.g.rings([[(v.x + math.cos(math.tau * s / 6) * r, v.y - d, v.z + math.sin(math.tau * s / 6) * r) for s in range(6)] for r, d in ((0.02, 0.17), (0.05, 0.13), (0.045, 0.08), (0.02, 0.05))], cores[i % len(cores)], (True, True))
        for i in range(luzes):
            t = (i + 0.5) / luzes
            v = p.lerp(q, t) - Vector((0, math.sin(math.pi * t) * cai + 0.3, 0))
            spot('luz', v.x, v.y, v.z, 0, (alcance, forca, 1.5), cor)
    o.depois.append(faz)


def mureta(o, pts, h=0.85, t=0.36, cor='PlasterWhite', topo='Red', y=0.0, fundo=0.6, nome='mureta'):
    def faz():
        b = bloco(nome)
        for q, ((x0, z0), (x1, z1)) in enumerate(zip(pts, pts[1:])):
            L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
            with b.frame(x0, y, z0, yaw):
                n = max(1, round(L / 3.2))
                b.k.tijolo(-t / 2, -fundo, 0, t / 2, h - 0.004 * q, L, cor)
                b.d.tijolo(-t / 2 - 0.05, h - 0.004 * q, 0, t / 2 + 0.05, h + 0.09 - 0.004 * q, L, topo)
                for i in range(n + (1 if q == len(pts) - 2 else 0)):
                    v = L * i / n
                    b.k.tijolo(-t / 2 - 0.08, -fundo, v - 0.22, t / 2 + 0.08, h + 0.2, v + 0.22, cor)
                    b.d.tijolo(-t / 2 - 0.13, h + 0.2, v - 0.27, t / 2 + 0.13, h + 0.28, v + 0.27, topo)
                    b.solido(-t / 2 - 0.08, -fundo, v - 0.22, t / 2 + 0.08, h + 0.28, v + 0.22)
                b.solido(-t / 2, -fundo, -t / 2, t / 2, h + 0.09, L + t / 2)
    o.depois.append(faz)


def mato(o, pts, cores=('JungleGrass', 'LeafMid', 'JungleGrassDark'), alto=0.45, r=0.6):
    def faz():
        for i, (x, z) in enumerate(pts):
            if no_piso(o, x, z, r): continue
            b = bloco('mato_%d_%d' % (round(x / 16), round(z / 16)))
            capim(b, x, o.terreno(x, z), z, r, 7, i + 3, alto, cores)
            if i % 3 == 0: arbusto(b, x, o.terreno(x, z) - 0.04, z, 0.42, 0.62, flor=('BlossomPink', 'BlossomYellow') if i % 2 else None, semente=i + 1, em='d')
    o.depois.append(faz)


def flores(o, pts):
    def faz():
        for i, (x, z) in enumerate(pts):
            if no_piso(o, x, z, 0.5): continue
            b, rng = bloco('mato_%d_%d' % (round(x / 16), round(z / 16))), random.Random(i * 5 + 1)
            lugares = [(x + math.cos(q * 2.4 + i) * 0.17 * math.sqrt(q), z + math.sin(q * 2.4 + i) * 0.17 * math.sqrt(q)) for q in range(5)]
            jardim.flores(b, [(u, o.terreno(u, v), v) for u, v in lugares], (('margarida', 'geranio'), ('rosa', 'margarida'), ('lavanda', 'margarida'))[i % 3], semente=i + 3)
            for q, (u, v) in enumerate(lugares): jardim.forracao(b, u + 0.12, o.terreno(u, v) - 0.02, v - 0.1, 0.2, semente=i * 7 + q, n=6)
    o.depois.append(faz)


def pedras_soltas(o, lista, tons=('RockMid', 'RockDark', 'SlateRock'), nome='pedras', verde=0.0, chao=-1.2):
    def faz():
        for i, (x, y, z, rx, ry, rz, giro) in enumerate(lista): pedregulho(bloco('%s_%d' % (nome, i // 6)), (x, y, z), (rx, ry, rz), 31 + i * 7, 22, (giro, 0, 0), tons, True, 'k', verde, chao)
    o.depois.append(faz)


def circulo(r, n=16, giro=0.0, y=0.0, fecha=True): return [(math.sin(math.radians(giro + 360 * i / n)) * r, y, math.cos(math.radians(giro + 360 * i / n)) * r) for i in range(n + (1 if fecha else 0))]


def dir_(a, r): return math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r


def placa(o, x, y, z, yaw, texto, w, h, corpo=None, **op): return o.item(None, placaPintada(texto, w, h, **op), x, y, z, yaw, corpo=corpo, livre='placa pregada na parede ou no poste')


def janelas(c, s, *lista, h=1.55, y=0.95, tipo='janela'):
    for lado, u, w in lista: c.janela(s, lado, u, w, h, y, tipo)


def pintado(c, texto, x, y, z, yaw, w, h, fundo='PlasterCream', letra='TimberRed', sub=None, faixa=None):
    def faz(b):
        with b.frame(x, y, z, yaw):
            b.d.quad((-w / 2, -h / 2, 0.012), (w / 2, -h / 2, 0.012), (w / 2, h / 2, 0.012), (-w / 2, h / 2, 0.012), faixa or letra)
            m = 0.09
            b.d.quad((-w / 2 + m, -h / 2 + m, 0.02), (w / 2 - m, -h / 2 + m, 0.02), (w / 2 - m, h / 2 - m, 0.02), (-w / 2 + m, h / 2 - m, 0.02), fundo)
            escrita(b, texto, 0, h * 0.15 if sub else 0, 0.03, 0, h * (0.36 if sub else 0.46), letra, 'd', w * 0.86)
            if sub: escrita(b, sub, 0, -h * 0.27, 0.03, 0, h * 0.17, letra, 'd', w * 0.8)
    depois(c, faz)


def salas_acesas(*salas, **op):
    for s in salas: lustra(s, (s.centro,), **op)


def tapume(o, pts, nome, cores=('AirlinerTeal', 'PlasterCream', 'JumpOrange'), h=1.9):
    def faz():
        q, i = 0, 0
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
            n = max(1, round(L / 1.15))
            b = bloco(nome)
            with b.frame(x0, 0, z0, yaw):
                for i in range(n):
                    a, c, cor = L * i / n, L * (i + 1) / n, cores[(q + i) % len(cores)]
                    y = h + 0.22 * math.sin((q + i) * 0.9)
                    pol = [(a + 0.02, -0.4), (c - 0.02, -0.4), (c - 0.02, y - 0.18), (c - 0.2, y), (a + 0.2, y), (a + 0.02, y - 0.18)]
                    b.k.rings([[(d, v, u) for u, v in pol] for d in (-0.05, 0.05)], cor, (True, True))
                for y in (0.5, 1.4): b.d.tijolo(-0.13, y, 0, -0.05, y + 0.1, L, 'WoodDark')
                b.solido(-0.12, -0.4, 0, 0.07, h + 0.1, L)
            q += n
    o.depois.append(faz)
