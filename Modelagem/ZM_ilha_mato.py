import sys
import ZM_entulho as antigo
from ZM_ilha_terreo import *

itens = {}


def item(nome, alcance, peso, reto=False, vira=0):
    def liga(f):
        itens[nome] = (f, alcance, peso, reto, vira)
        return f
    return liga


for nome in ('arvore_a', 'arvore_b', 'arvore_c', 'tronco', 'pedras_a', 'pedras_b', 'mato', 'cova', 'abrigo', 'estrada_poste', 'estrada_poste_aceso'):
    f_, a_, p_, r_, v_, _ = antigo.itens[nome]
    itens[nome] = ((lambda k, g, f=f_: f(k, g, None, 'ilha')), a_, p_, r_, v_)


@item('ossada', 1.0, 2.2)
def _(k, g): esqueleto(0, 0, 0, 0, 3, roupa='operario')


@item('ossada_b', 1.0, 1.8)
def _(k, g): esqueleto(0, 0, 0, 0, 8, pose='bracos', roupa='soldado')


@item('ossada_c', 1.0, 1.2)
def _(k, g):
    esqueleto(0, 0, 0, 0, 12, roupa='mergulhador')


@item('barris', 1.4, 2.4)
def _(k, g):
    barril(0, -0.03, 0, 0, 1, cor='ClothBlue', simbolo='')
    barril(0.72, -0.03, 0.15, 60, 2, cor='Rust', simbolo='')
    barril(0.2, -0.03, 1.05, 70, 3, cor='AirlinerTeal', simbolo='', deitado=True)


@item('caixotes', 1.5, 1.8)
def _(k, g):
    caixote(0, -0.04, 0, 10, 2, s=0.95, texto='AMOSTRAS')
    caixote(1.05, -0.04, 0.3, 40, 3, s=0.75, aberto=True)


@item('barco', 1.7, 1.6)
def _(k, g): barco_pequeno(0, -0.02, 0, 0, 4)


@item('testemunhos', 1.3, 1.6)
def _(k, g):
    for i, (x, z, a, l) in enumerate(((0, 0, 20, 1.4), (0.3, 0.35, 34, 1.1), (-0.5, 0.5, -40, 0.8), (0.6, -0.6, 80, 1.2))):
        u, w = math.sin(math.radians(a)) * l / 2, math.cos(math.radians(a)) * l / 2
        testemunho(k, (x - u, 0.05, z - w), (x + u, 0.05, z + w), 0.075, i + 3)
    k.box((-0.75, 0.07, -0.5), (0.5, 0.18, 1.3), 'PlankLight', (14, 0, 0), 0.01)
    for q in (-0.12, 0.12): k.box((-0.75 + q, 0.165, -0.5), (0.18, 0.012, 1.16), 'PlankDark', (14, 0, 0))


@item('hastes', 2.6, 1.6)
def _(k, g):
    for i, (z, a, h) in enumerate(((0, 0, 0.09), (0.2, 3, 0.09), (-0.24, -5, 0.09), (0.05, 11, 0.25))):
        with k.frame(0.2 * i, h, z, a, 0, 0):
            k.tube((-2.3, 0, 0), (2.0, 0, 0), 0.07, None, 8, 'Rust' if i % 2 else 'SteelGrayDark')
            k.tube((2.0, 0, 0), (2.35, 0, 0), 0.095, None, 8, 'MetalPlateDark')
    k.solid(k.m, [(x, h, z) for x in (-2.3, 2.4) for h in (0, 0.26) for z in (-0.36, 0.36)])
    broca(k, -1.6, -0.06, 1.0, 40, 0.55)


@item('estrada_carro_a', 2.5, -2)
def _(k, g): carro_queimado(0, 0, 0, 0, 1, modelo='carro', queimado=False, cor='ClothBlue', batida=0.3, detalhe=0.6)


@item('estrada_carro_b', 2.5, -2)
def _(k, g): carro_queimado(0, 0, 0, 0, 2, modelo='carro', queimado=True, batida=0.5, detalhe=0.6)


@item('estrada_picape', 2.7, -2)
def _(k, g): carro_queimado(0, 0, 0, 0, 3, modelo='picape', queimado=False, cor='AirlinerTeal', batida=0.2, falta=((1, -1),), detalhe=0.6)


@item('estrada_tombado', 2.6, -1)
def _(k, g): carro_queimado(0, 0, 0, 0, 4, modelo='jipe', queimado=True, tomba=90, detalhe=0.6)


@item('estrada_placa', 0.7, -4, True, 1)
def _(k, g): placa(0, 0, 0, 0, 3, texto='PERIGO', simbolo='atencao', cor='Hazard', letra='Black', montagem='poste')


@item('estrada_placa_b', 0.7, -3, True, 1)
def _(k, g): placa(0, 0, 0, 0, 4, texto='PERFURAÇÃO\nMARULHO', cor='AirlinerTeal', montagem='poste')


@item('estrada_malas', 1.1, -4)
def _(k, g):
    mala(0, 0, 0, 20, 1, cor='ClothRed')
    mala(0.8, 0, 0.5, 70, 2, cor='Leather', estado='deitada')
    mala(-0.7, 0, 0.8, 120, 3, cor='ClothGreen', estado='aberta')


@item('estrada_barreira', 1.6, -5, False, 1)
def _(k, g):
    barreira_concreto(-0.2, 0, 0, 8, 2)
    cone(1.7, 0, 0.5, 0, 1)
    cone(2.1, 0, -0.3, 30, 2, caido=True)


def faz(nome):
    comeca('ilha')
    leve[0] = 0.75
    Kit.pecas.clear()
    k, g, v, c = Kit('malha;peca'), Kit('brilho;peca'), Kit('vidro;peca'), Kit('cristal;peca')
    usar(k, g, v, c)
    f, alcance, peso, reto, vira = itens[nome]
    f(k, g)
    spot('entulho', 0, 0, 0, 0 if reto else 1, (alcance, peso, vira), nome)
    n = sum(len(q.verts) - 2 for q in k.bm.faces)
    assa(k, g, v, c)
    solids_to_objects()
    export('DEADZONE/ilha_l_' + nome)
    print(nome, n)


if __name__ == '__main__':
    for nome in [q for q in args() if q in itens] or list(itens):
        faz(nome)
        if 'fotos' in args():
            show_ground(lambda x, z: (0.4, 0.36, 0.26))
            studio((0.44, 0.5, 0.44), 0.6, 2.4)
            for m in bpy.data.materials: m.use_backface_culling = True
            photo('mato_' + nome, (3.4, 2.4, 4.6), (0, 0.6, 0), 32, (420, 300))
