from ABISMO_vila import *


def usadas(): return sorted({(nome, v) for nome, x, z, yaw, y, v in casas_vila if nome != 'vila_moinho'} | {('vila_placa', 0)})


def exporta_casa(nome, v):
    comeca()
    b = bloco('casa')
    casas[nome]['f'](b, v)
    d = casas[nome]
    anda_por(nome_peca(nome, v), (0.0, 0.0, d['d'] + 3.0), 24.0)
    b.marca('area', 'casa', 0, 0.15, 0, 0, d['w'] * 1.7, d['alto'] * 0.62, d['d'] * 1.6)
    fecha(nome_peca(nome, v))


if __name__ == '__main__':
    for nome, v in usadas():
        if len(args()) == 0 or nome in args(): exporta_casa(nome, v)
