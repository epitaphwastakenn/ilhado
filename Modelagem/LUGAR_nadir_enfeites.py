from NADIR_pecas import *
from ABISMO_natureza import capim


def enfeite(nome, encosta_, raio_, peso, faz):
    o = Obra('abismo_l_' + nome, 'DEADZONE/')
    o.ponto(None, 'entulho', nome, 0, 0, 0, encosta_, raio_, peso, 0)
    o.depois.append(faz)
    o.termina()


def estatua(): desenha(bloco('peca'), 'estatua_cavaleiro', 0, 0, 0)


def ruina():
    b, rng = bloco('peca'), random.Random(11)
    for j in range(6):
        y, x0, x1 = j * 0.45, -2.3 + j * 0.12, (2.3, 2.3, 1.7, 1.0, 0.1, -0.7)[j]
        x, baixo = x0, y - (0.3 if j == 0 else 0)
        while x < x1 - 0.2:
            w = min(rng.uniform(0.6, 1.0), x1 - x)
            b.k.tijolo(x + 0.01, baixo, -0.3 + rng.uniform(-0.02, 0.02), x + w - 0.01, y + 0.44, 0.3 + rng.uniform(-0.02, 0.02), rng.choice(('CastleStone', 'CastleStoneDark', 'CastleStone', 'StoneBlock')))
            x += w
        b.solido(x0, baixo, -0.3, x1, y + 0.45, 0.3)
    for x, z, a, w in ((1.7, 0.9, 20, 0.6), (0.7, 1.2, 65, 0.45), (2.0, -0.8, -30, 0.5), (-0.6, 0.8, 10, 0.4)):
        with b.frame(x, 0, z, a): b.k.tijolo(-w / 2, -0.1, -w * 0.4, w / 2, w * 0.6, w * 0.4, 'CastleStone', sem='b')


def mato():
    for i in range(4): capim(bloco('peca'), math.sin(i * 1.6) * 0.5, -0.02, math.cos(i * 1.6) * 0.5, 0.5, 6, i + 2, 0.42)


if 'estatua' in args(): enfeite('estatua', 0, 1.4, 1.4, estatua)
if 'ruina' in args(): enfeite('ruina', 1, 2.8, 2.2, ruina)
if 'capim' in args(): enfeite('capim', 1, 1.2, 8, mato)
