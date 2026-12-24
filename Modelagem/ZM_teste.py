import sys
from ZONAS_kit import *

nomes = {'ilha': ('Perfuração Marulho', 'afogado', 'lanterna', 'caranguejo_broca'), 'tundra': ('Usina Aurora', 'lobo_mutante', 'liquidador', 'urso_mutante'), 'deserto': ('Instituto Meridiano', 'parasita', 'cientista', 'couracado')}
cinza = dict(fora='Concrete', dentro='ConcreteDark', moldura='MetalPlateDark')


def area(nome, x0, x1, z0, z1, y, h): spot('area', (x0 + x1) / 2, y, (z0 + z1) / 2, 0, (x1 - x0, h, z1 - z0), nome)


def muro(nome, a, b, h, y, furos=(), t=0.3): parede(kits[nome], a, b, h, t, furos, y, **cinza)


def lampada(nome, x, y, z, cor='Flash', alcance=12, forca=2.2): luz(kits[nome], brilhos[nome], x, y, z, cor, alcance, forca, 0.15, 1.2)


kits, brilhos = {}, {}


def principal(tema_):
    comeca(tema_)
    titulo, pequeno, medio, grande = nomes[tema_]
    kits.clear(), brilhos.clear()
    for n in ('terreo', 'subsolo', 'fundo', 'casca'): kits[n], brilhos[n] = Kit('malha;' + n), Kit('brilho;' + n)
    escada_a, escada_b = (11.8, 14.2, -7.3, -3.6), (-10.2, -7.8, -7.4, -0.7)
    cova(-18, 18, -12, 12, -5)
    cova(-12, 8, -12, 2, -12)
    k = kits['casca']
    laje(k, -23.5, 23.5, -17.5, 17.5, 0.1, 0.3, 'ConcreteDark', (escada_a,), 'Concrete')
    laje(k, -20.2, 20.2, -15.2, 15.2, 4.6, 0.3, 'Concrete', (), 'PlasterWhite')
    porta = lambda c, w=2.4: (c, w, 0, 2.6, 'vao')
    muro('casca', (-20, 15), (20, 15), 4.2, 0.1, [porta(20)])
    muro('casca', (20, -15), (-20, -15), 4.2, 0.1)
    muro('casca', (-20, -14.85), (-20, 14.85), 4.2, 0.1, [porta(22)])
    muro('casca', (20, 14.85), (20, -14.85), 4.2, 0.1, [porta(8)])
    muro('terreo', (4, -14.85), (4, 14.85), 4.2, 0.1, [porta(20)])
    muro('terreo', (-12, -14.85), (-12, -7.15), 4.2, 0.1, [(4, 1.8, 0, 2.3, 'vao')])
    muro('terreo', (-19.85, -7), (-11.85, -7), 4.2, 0.1, [(4, 1.8, 0, 2.3, 'vao')])
    spot('folha', -12, 0.1, -10.85, 90, (1.8, 2.3, 0), 'limpa')
    spot('folha', -15.85, 0.1, -7, 0, (1.8, 2.3, 0), 'limpa')
    spot('limpo', -16, 0.1, -11, 0, (8, 4.2, 8), 'Descontaminação A')
    laje(kits['subsolo'], -18.2, 18.2, -12.2, 12.2, -5, 0.25, 'FloorTile', (escada_b,), 'Concrete')
    for a, b, f in (((-18, 12), (18, 12), ()), ((18, -12), (-18, -12), ()), ((-18, -11.85), (-18, 11.85), ()), ((18, 11.85), (18, -11.85), ())): muro('subsolo', a, b, 4.8, -5, f)
    muro('subsolo', (-17.85, 2), (17.85, 2), 4.8, -5, [(16, 3, 0, 2.6, 'vao'), (30, 2.0, 0, 2.6, 'vao')])
    muro('subsolo', (-4, 2.15), (-4, 11.85), 4.8, -5, [(5, 2.0, 0, 2.6, 'vao')])
    muro('subsolo', (7, 2.15), (7, 11.85), 4.8, -5)
    spot('porta', -4, -5, 7.15, 90, (2, 2.6, 0), 'azul')
    spot('porta', 12.15, -5, 2, 180, (2, 2.6, 0), 'amarelo')
    laje(kits['fundo'], -12.2, 8.2, -12.2, 2.2, -12, 0.25, 'MetalPlateDark')
    laje(kits['fundo'], -12.2, 8.2, -12.2, 2.2, -7.6, 0.25, 'Concrete', ((-10.2, -7.8, -8.6, -0.7),), 'Concrete')
    for a, b in (((-12, 2), (8, 2)), ((8, -12), (-12, -12)), ((-12, -11.85), (-12, 1.85)), ((8, 1.85), (8, -11.85))): muro('fundo', a, b, 4.15, -12)
    muro('fundo', (1, -11.85), (1, 1.85), 4.15, -12, [(8, 2.0, 0, 2.6, 'vao')])
    spot('porta', 1, -12, -3.85, 270, (2, 2.6, 0), 'vermelho')
    for x0, x1, z in ((-10.35, -7.65, -8.7), (-10.35, -7.65, -0.6)): muro('fundo', (x0, z), (x1, z), 2.35, -7.6, (), 0.2)
    for x in (-10.3, -7.7): muro('fundo', (x, -8.6), (x, -0.7), 2.35, -7.6, (), 0.2)
    escada(kits['terreo'], 13, -11, 0, -5, 0.1, 2.2, 'Concrete', 'ConcreteDark')
    escada_ate(kits['fundo'], -9, -0.75, 0, -12, -5, 2.2, 'MetalPlate', 'MetalPlateDark')
    grade(kits['terreo'], (11.7, -7.4), (11.7, -3.6), 0.1)
    grade(kits['terreo'], (14.3, -7.4), (14.3, -3.6), 0.1)
    grade(kits['terreo'], (11.7, -7.4), (14.3, -7.4), 0.1)
    for n, x, y, z, cor in (('terreo', -8, 4.2, 6, 'Flash'), ('terreo', 12, 4.2, 4, 'Flash'), ('terreo', -16, 4.2, -11, 'Electric'), ('subsolo', -10, -0.5, -5, 'Flash'), ('subsolo', 10, -0.5, -4, 'Flash'), ('subsolo', 2, -0.5, 7, 'Flash'), ('subsolo', -12, -0.5, 7, 'Electric'), ('subsolo', 13, -0.5, 7, 'Fire'), ('fundo', -4, -8.1, -5, 'Flash'), ('fundo', 5, -8.1, -4, 'Fire')): lampada(n, x, y, z, cor)
    area('terreo', -20, 20, -15, 15, 0.1, 4.4)
    area('subsolo', -18, 18, -12, 12, -5, 4.8)
    area('fundo', -12, 8, -12, 2, -12, 4.4)
    for cor, x, y, z, w, d in (('azul', -11, -5, 7, 14, 10), ('amarelo', 12.5, -5, 7, 11, 10), ('vermelho', 4.5, -12, -5, 7, 14)):
        spot('segredo', x, y, z, 0, (w, 4, d), cor)
        spot('caixa', x + 1.5, y, z + 3, 180, tag='secreto')
        spot('caixa', x - 1.5, y, z + 3, 180, tag='secreto')
        spot('documento', x, y + 0.02, z - 1, 180, (0, 0, 0), tema_ + '_' + cor)
    spot('documento', -8, 0.12, 8, 180, (0, 0, 0), tema_ + '_solto')
    for i, (x, y, z) in enumerate(((-6, 0.12, 10), (-17, 0.12, 0), (8, 0.12, 10), (17, 0.12, -12), (0, 0.12, -10), (-15, -4.98, -8), (5, -4.98, -9), (16, -4.98, -9), (3, -4.98, 9), (-10, -11.98, -8), (-3, -11.98, -8), (-3, -11.98, 0))): spot('cartao', x, y, z, i * 40, (0, 0, 0), ('qualquer', 'azul', 'amarelo', 'vermelho')[i % 4])
    for x, y, z, tag in ((-14, 0.1, 3, 'maleta'), (17, 0.1, 12, 'maleta'), (-18, 0.1, -13, 'medica'), (2, -5, -10, 'maleta'), (0, -5, 10, 'maleta'), (-10, -12, -8, 'nucleo')): spot('caixa', x, y, z, 0, tag=tag)
    for x, y, z, tag, r, n in ((-8, 0.1, 5, 'zumbi', 3, 2), (12, 0.1, 6, 'corredor', 2, 1), (0, 0.1, -10, pequeno, 2, 2), (-14, -5, -5, medio, 2, 1), (10, -5, -7, pequeno, 2, 2), (2, -5, 7, 'inchado', 1.5, 1), (-3, -12, -6, medio, 2, 1)): spot('toca', x, y, z, 0, (r, n, 0), tag)
    spot('covil', 4, -5, -6, 0, (1, 1, 0), grande)
    spot('sala', -4, 0.1, 6, 0, (12, 5, 12), 'Office')
    spot('sala', 11, -5, -5, 0, (12, 4, 8), 'Deadzone')
    spot('sombra', 0, -2.6, 0, 0, (36, 5, 24))
    spot('sombra', -2, -10, -5, 0, (20, 5, 14))
    spot('nucleo', 0, -4, 0, 0)
    spot('entrada', 0, 0, 15.2, 0, (2.4, 0, 0), 'frente')
    spot('entrada', -20.2, 0, 7.15, 270, (2.4, 0, 0), 'oeste')
    spot('entrada', 20.2, 0, 6.85, 90, (2.4, 0, 0), 'leste')
    spot('vista', 0, 1.7, 10, 180, (0, 0, 0), 'saguao')
    assa(*kits.values(), *brilhos.values())
    fecha(tema_, titulo, 3, raio=56)


def pequeno(tema_, portao=False):
    comeca(tema_)
    k, g = Kit('malha;posto'), Kit('brilho;posto')
    laje(k, -5, 5, -4, 4, 0.12, 0.3, 'ConcreteDark')
    casa(k, None, -4.6, 4.6, -3.6, 3.6, 3.0, 0.12, 0.25, frente=[(4.6, 2.0, 0, 2.4, 'vao')], fora='Concrete', dentro='PlasterWhite')
    laje(k, -4.9, 4.9, -3.9, 3.9, 3.32, 0.2, 'ConcreteDark')
    luz(k, g, 0, 2.95, 0)
    if not portao: spot('caixa', -3, 0.12, -2.4, 0, tag='maleta')
    spot('toca', 2, 0.12, 0, 0, (1.5, 1, 0), 'zumbi')
    spot('sala', 0, 0.12, 0, 0, (8, 3, 6), 'Deadzone')
    spot('som', 3.5, 0.9, -2.5, 0, (12, 0.5, 0), 'EngineIdle')
    assa(k, g)
    fecha(tema_ + ('_d_guarita' if portao else '_d_teste'), 'Guarita' if portao else 'Posto de Teste', 0 if portao else 1, portao, 13)


if __name__ == '__main__':
    for nome in [a for a in args() if a in nomes]:
        principal(nome)
        pequeno(nome)
        pequeno(nome, True)
