import math, ABISMO_base


def sitio(o, modo='nivelado', raio=0, mistura=0, desnivel=0, rumo=0):
    o.ponto(None, 'sitio', modo, 0, 0, 0, rumo, raio, mistura, desnivel)
    if modo != 'acompanha' or not desnivel: return
    ux, uz, passo = math.sin(math.radians(rumo)), math.cos(math.radians(rumo)), desnivel / (2.0 * raio)
    o.chao = lambda x, z: passo * (x * ux + z * uz)
    o.inclinado = True


def mar(o, distancia, largura, calado=6, nivel=-2.2, rumo=180): o.ponto(None, 'mar', 'cais', 0, nivel, 0, rumo, distancia, calado, largura)


def portao(o, x, z, yaw, largura=0, nome='principal'): o.ponto(None, 'portao', nome, x, o.chao(x, z) if getattr(o, 'inclinado', False) else 0, z, yaw, largura)


def ronda(o, *pontos):
    for x, y, z in pontos: o.ponto(None, 'ronda', 'no', x, y, z)


def pista(o, x, z, yaw, comprimento, largura): o.ponto(None, 'pista', 'pouso', x, 0.1, z, yaw, comprimento, 0, largura)


def bomba(o, x, y, z, yaw=0, w=1.6, h=2, d=1.6): o.ponto(None, 'bomba', 'gasolina', x, y, z, yaw, w, h, d)


def veiculo(o, tipo, x, z, yaw=0, y=0.1): o.ponto(None, 'veiculo', tipo, x, y, z, yaw)


def farol(o, x, y, z, alcance=160, volta=9): o.ponto(None, 'farol', 'giro', x, y, z, 0, alcance, volta)


def espelha(o):
    o.ponto(None, 'espelho', 'sim', 0, 0, 0)
    ABISMO_base.Bloco.espelhada = True
