def sitio(o, modo='nivelado', raio=0, mistura=0): o.ponto(None, 'sitio', modo, 0, 0, 0, 0, raio, mistura)


def mar(o, distancia, largura, calado=6, nivel=-2.2, rumo=180): o.ponto(None, 'mar', 'cais', 0, nivel, 0, rumo, distancia, calado, largura)


def portao(o, x, z, yaw, largura=0, nome='principal'): o.ponto(None, 'portao', nome, x, 0, z, yaw, largura)


def ronda(o, *pontos):
    for x, y, z in pontos: o.ponto(None, 'ronda', 'no', x, y, z)


def pista(o, x, z, yaw, comprimento, largura): o.ponto(None, 'pista', 'pouso', x, 0.1, z, yaw, comprimento, 0, largura)


def bomba(o, x, y, z, yaw=0, w=1.6, h=2, d=1.6): o.ponto(None, 'bomba', 'gasolina', x, y, z, yaw, w, h, d)


def veiculo(o, tipo, x, z, yaw=0, y=0.1): o.ponto(None, 'veiculo', tipo, x, y, z, yaw)


def espelha(o): o.ponto(None, 'espelho', 'sim', 0, 0, 0)
