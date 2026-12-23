from ZONAS_comum import *
from ZONAS_tundra import pinheiro
from ZONAS_deserto import boneco

itens = {}


def item(nome, alcance, peso, reto=False, vira=0, temas=('ilha', 'tundra', 'deserto')):
    def liga(f):
        itens[nome] = (f, alcance, peso, reto, vira, temas)
        return f
    return liga


def arvore(k, tema, i):
    if tema == 'tundra': pinheiro(k, 0, 0, (6.5, 8.2, 5.4)[i], 7 + i)
    elif tema == 'ilha': dead_tree(k, 0, 0, (6.8, 8.0, 5.6)[i], (5, 7, 11)[i], 0, ('AshBark', 'BarkGray', 'AshBark')[i], 21 + i, 7, True, i == 2)
    else: dead_tree(k, 0, 0, (4.4, 5.4, 3.8)[i], (16, 22, 9)[i], 0, ('Soot', 'AshBark', 'Soot')[i], 31 + i, 5, True, i == 2)
    spot('tronco', 0, 0, 0, 0, (0.55, 0, 0))


@item('arvore_a', 1.1, 9, True)
def _(k, g, v, t): arvore(k, t, 0)


@item('arvore_b', 1.2, 8, True)
def _(k, g, v, t): arvore(k, t, 1)


@item('arvore_c', 1.0, 6, True)
def _(k, g, v, t): arvore(k, t, 2)


@item('tronco', 2.8, 3)
def _(k, g, v, t):
    c = 'AshBark' if t != 'deserto' else 'Soot'
    k.tube((-2.8, 0.2, 0), (2.6, 0.16, 0.3), 0.27, 0.17, 8, c, smooth=False, solid=True)
    for i, (x, a) in enumerate(((-0.6, 0.9), (0.9, -1.1), (1.9, 1.4))): k.path([(x, 0.25, 0.1), (x + 0.5, 0.75, 0.1 + a * 0.4), (x + 0.8, 0.95, 0.1 + a)], [0.08, 0.05, 0.01], 5, c, smooth=False)
    for i in range(6):
        a = i * math.tau / 6
        k.path([(-2.7, 0.2, 0), (-3.0, 0.2 + math.sin(a) * 0.4, math.cos(a) * 0.4), (-3.1, 0.2 + math.sin(a) * 0.7, math.cos(a) * 0.7)], [0.12, 0.07, 0.02], 5, c, smooth=False)


@item('pedras_a', 1.5, 6)
def _(k, g, v, t):
    p = tema[t]
    for i, (x, z, r) in enumerate(((0, 0, 0.9), (1.0, 0.5, 0.45), (-0.8, 0.7, 0.35), (0.3, -1.0, 0.3))): k.rock(x, r * 0.15, z, r, (p['pedra'], p['pedra2'])[i % 2], 11 + i, i < 2)


@item('pedras_b', 2.3, 4)
def _(k, g, v, t):
    p = tema[t]
    for i, (x, z, r) in enumerate(((-0.6, 0, 1.4), (1.3, 0.5, 0.8), (0.4, 1.6, 0.4), (-1.7, 1.0, 0.45), (1.0, -1.2, 0.5))): k.rock(x, r * 0.2, z, r, (p['pedra'], p['pedra2'], p['pedra'])[i % 3], 41 + i, i < 2)


@item('mato', 1.0, 9)
def _(k, g, v, t):
    for i, (x, z) in enumerate(((0, 0), (0.6, 0.4), (-0.5, 0.5), (0.2, -0.7), (-0.7, -0.3))): capim(k, x, z, 6, i)


@item('poca', 1.9, 2.6)
def _(k, g, v, t):
    puddle(k, g, 0, 0, 1.35, 5, 0.08)
    puddle(k, g, 1.5, 0.9, 0.45, 7, 0.08)


@item('cristais', 1.3, 2.2)
def _(k, g, v, t):
    for i in range(8):
        a = i * 0.9
        s = 0.55 + 0.45 * ((i * 5) % 4) / 3
        with k.frame(math.cos(a) * 0.55 * (i > 0), -0.12, math.sin(a) * 0.5 * (i > 0), i * 60, (i * 37) % 44 - 22, (i * 53) % 44 - 22): acende(k, g, lambda q: (q.tube((0, 0, 0), (0, 0.9 * s, 0), 0.17 * s, 0.13 * s, 6, 'ToxicLight', smooth=False), q.tube((0, 0.9 * s, 0), (0, 1.35 * s, 0), 0.13 * s, 0.01, 6, 'ToxicGlow', smooth=False)))
    k.rock(0.5, 0.0, 0.5, 0.35, tema[t]['pedra'], 3, False)
    k.rock(-0.6, 0.0, -0.3, 0.3, tema[t]['pedra2'], 4, False)


@item('ossada', 1.0, 2.6)
def _(k, g, v, t): skeleton(k, 0, 0, 0, 'deitado', {'ilha': 'LifeVest', 'tundra': 'ClothOlive', 'deserto': 'LabWhite'}[t], seed=3)


@item('ossada_b', 1.0, 2.2)
def _(k, g, v, t): skeleton(k, 0, 0, 0, 'deitado', 'HazmatSuit', seed=8)


@item('barris', 1.4, 2.6)
def _(k, g, v, t):
    barrel(k, 0, 0, 0, 'Hazard')
    barrel(k, 0.68, 0.15, 60, 'Rust')
    barrel(k, 0.2, 0.95, 70, 'Hazard', True)


@item('caixotes', 1.5, 1.8)
def _(k, g, v, t):
    caixote(k, 0, 0, 10, 0, 0.95)
    caixote(k, 1.0, 0.3, 40, 0, 0.8, 'ClothOlive')
    lona_chao(k, -0.8, 0.9, 30, 1.6, 1.2)


@item('abrigo', 2.3, 1.2)
def _(k, g, v, t):
    c = {'ilha': 'LifeVest', 'tundra': 'ClothOlive', 'deserto': 'JumpOrange'}[t]
    for s in (-1, 1): k.face([(0, 1.5, -1.5), (0, 1.5, 1.5), (s * 1.25, -0.05, 1.6), (s * 1.25, -0.05, -1.6)], c, False, True)
    k.tube((0, 1.5, -1.6), (0, 1.5, 1.6), 0.03, None, 5, 'WoodDark')
    for z in (-1.5, 1.5): k.tube((0, -0.1, z), (0, 1.52, z), 0.035, None, 5, 'WoodDark')
    k.box((0, 0.04, 0), (1.2, 0.1, 1.9), 'ClothNavy', bevel=0.03)
    for s in (-1, 1): k.solid(k.m, [(s * q, yy, zz) for q, yy in ((1.2, 0), (1.05, 0), (0.55, 0.8), (0.4, 0.8)) for zz in (-1.5, 1.5)])
    for i in range(7): k.rock(math.cos(i * 0.9) * 0.4 - 0.2, 0.04, 2.0 + math.sin(i * 0.9) * 0.3, 0.13, 'StoneBlock', i, False)


@item('cova', 1.4, 1.6)
def _(k, g, v, t):
    cross(k, 0, -0.6, 0, 5, 'WoodDark', helmet='ClothOlive')
    cross(k, 1.0, -0.5, 6, -6, 'MetalPlateDark')


@item('sucata', 2.2, 2.0, temas=('ilha',))
def _(k, g, v, t):
    for i, (x, z, a, w, d) in enumerate(((0, 0, 20, 1.6, 2.2), (1.4, 0.9, 110, 1.1, 1.4))):
        with k.frame(x, -0.06, z, a):
            n = 6
            fora = [(math.sin(q) * w, math.cos(q) * w - w * 0.72) for q in [-0.75 + 1.5 * j / n for j in range(n + 1)]]
            k.rings([[(p_[0], p_[1], zz) for p_ in fora] + [(p_[0] * 0.95, p_[1] - 0.07, zz) for p_ in fora[::-1]] for zz in (-d / 2, d / 2)], ('Airliner', 'AirlinerTeal')[i])
    with k.frame(-1.3, -0.1, 0.9, 40, 78, 0):
        k.box((0, 0.42, 0.02), (0.47, 0.13, 0.48), 'AirlinerTeal', bevel=0.035)
        k.box((0, 0.82, -0.23), (0.46, 0.74, 0.12), 'AirlinerTeal', (0, -10, 0), 0.04)
        k.box((0, 0.2, 0), (0.4, 0.4, 0.3), 'MetalPlate')
    suitcase(k, 0.4, -1.3, 30, 'ClothRed', open_=True)


@item('neve', 2.4, 5.0, temas=('tundra',))
def _(k, g, v, t):
    drift(k, 0, 0, 2.0, 0.5, 3, 'Snow')
    drift(k, 1.3, 0.8, 1.1, 0.3, 4, 'SnowMid')


@item('boneco', 0.8, 2.2, True, temas=('deserto',))
def _(k, g, v, t): boneco(k, 0, 0, 0, 0, 'pe', 'ClothRed', 'ClothNavy')


@item('boneco_b', 0.8, 2.0, True, temas=('deserto',))
def _(k, g, v, t): boneco(k, 0, 0, 0, 0, 'pe', 'ClothWhite', 'ClothBrown', True)


@item('estrada_carro_a', 2.5, -4)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', {'ilha': 'ClothBlue', 'tundra': 'ClothRed', 'deserto': 'EyeWhite'}[t], seed=61, falta=((0, 1),))


@item('estrada_carro_b', 2.5, -3)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', 'ClothYellow', t == 'deserto', batida=0.5, seed=62)


@item('estrada_picape', 2.7, -3)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'picape', {'ilha': 'PlasterMint', 'tundra': 'ClothNavy', 'deserto': 'Sandstone'}[t], seed=63, falta=((1, -1),))


@item('estrada_tombado', 2.6, -2)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', 'ClothRed', True, tomba=180, seed=64)


@item('estrada_caminhao', 3.7, -2)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'caminhao', 'ClothOlive', t == 'deserto', seed=65, falta=((1, 1),))


@item('estrada_poste', 0.7, -7, True, 1)
def _(k, g, v, t): poste(k, g, 0, 0, 0, aceso=False, lean=5)


@item('estrada_poste_aceso', 0.7, -4, True, 1)
def _(k, g, v, t): poste(k, g, 0, 0, 0, aceso=True)


@item('estrada_placa', 0.7, -7, True, 1)
def _(k, g, v, t): sign(k, 0, 0, 0, 'placa', 4)


@item('estrada_malas', 1.1, -4)
def _(k, g, v, t):
    suitcase(k, 0, 0, 20, 'ClothRed', True)
    suitcase(k, 0.8, 0.4, 70, 'Leather', False)
    suitcase(k, -0.6, 0.7, 120, 'ClothGreen', open_=True)


@item('estrada_barreira', 1.6, -5, False, 1)
def _(k, g, v, t):
    jersey(k, -0.2, 0, 8)
    sandbags(k, (1.0, 0.5), (2.2, 0.7), 2) if t != 'tundra' else tires(k, 1.6, 0.4, 3, 3)


def borda(k, qual):
    quebra = {'a': 0.0, 'b': 0.35, 'c': 0.15}[qual]
    fence(k, (-4.0, 0.0), (4.0, 0.0), quebra, {'a': 2, 'b': 9, 'c': 4}[qual])
    if qual == 'c': sign(k, 0.4, 0.5, 0, 'placa')


def faz(tema_, qual):
    comeca(tema_)
    leve[0] = 0.75
    k, g, v = Kit('malha;peca'), Kit('brilho;peca'), Kit('vidro;peca')
    nome = qual[2:]
    if qual.startswith('b_'):
        borda(k, nome[-1])
        spot('entulho', 0, 0, 0, 0, (4.0, 1, 0), nome)
    else:
        f, alcance, peso, reto, vira, _ = itens[nome]
        f(k, g, v, tema_)
        spot('entulho', 0, 0, 0, 0 if reto else 1, (alcance, peso, vira), nome)
    assa(k, g, v)
    solids_to_objects()
    export('DEADZONE/' + tema_ + '_' + qual)
    return [('foto', (4, 3, 6), (0, 0.8, 0), 30)]


if __name__ == '__main__':
    for t in args() or ('ilha', 'tundra', 'deserto'):
        for nome, dados in itens.items():
            if t in dados[5]: faz(t, 'l_' + nome)
        for q in 'abc': faz(t, 'b_cerca_' + q)
