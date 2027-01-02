from GADO_mov import *


def jeito(k, v=1.1, run=5.5):
    return dict(k=k * 0.55, calmo=4.2, cauda=6, base={}, andar=dict(v=v, passo=0.86 * k, sobe=0.055 * k, aceno=3), correr=dict(v=run, passo=1.95 * k, sobe=(0.17 * k, 0.16 * k), pescoco=4, rabo=10, salto=0.14, baixa=0.04, apoio=(0.24, 0.25), ordem=dict(TE=0.0, TD=0.08, FE=0.42, FD=0.51), balanco=1.5, alcance=(0.03 * k, 0.03 * k), orelha=-22),
        baixa=(0.66, 0.34), focinho=22, desce=0.08 if k > 0.9 else 0.18, abaixa=9 if k > 0.9 else 13, abre=1.0, mastiga=9, meia=0.17 * k,
        deita=dict(alto=0.225 * k, inclina=(0, 0, 5), ossos=dict(pernaFE=(-76, 0, -6), canelaFE=(154, 0, 0), pataFE=(20, 0, 0), pernaFD=(-72, 0, -2), canelaFD=(150, 0, 0), pataFD=(20, 0, 0), pernaTE=(-44, 0, -8), joelhoTE=(64, 0, 0), canelaTE=(-104, 0, 0), pataTE=(24, 0, 0), pernaTD=(-48, 0, 10), joelhoTD=(68, 0, 0), canelaTD=(-106, 0, 0), pataTD=(24, 0, 0))))


if __name__ == '__main__':
    for name, c in (('ovelha', jeito(1.0)), ('cordeiro', jeito(0.62, 1.0, 4.5))):
        f = abre_bicho(name)
        quadrupede(f, c)
        escorrega(f)
        f.grava()
        if '-sem' not in sys.argv: rolo(f, name, None, 8)
