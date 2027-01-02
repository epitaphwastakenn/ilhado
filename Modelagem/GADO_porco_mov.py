from GADO_mov import *


def jeito(k, v=1.1, run=5.0):
    return dict(k=k * 0.5, calmo=3.8, cauda=0, base={}, andar=dict(v=v, passo=0.82 * k, sobe=0.05 * k, aceno=2.5), correr=dict(v=run, passo=1.75 * k, sobe=(0.13 * k, 0.12 * k), pescoco=2, rabo=4, salto=0.07, baixa=0.04, apoio=(0.26, 0.27), ordem=dict(TE=0.0, TD=0.1, FE=0.4, FD=0.5), balanco=1.4, alcance=(0.02 * k, 0.02 * k), orelha=-16),
        baixa=(0.6, 0.4), focinho=16, desce=0.1, abaixa=9, abre=0.8, mastiga=8, meia=0.2 * k,
        deita=dict(alto=0.25 * k, inclina=(0, 0, 16), ossos=dict(pernaFE=(-74, 0, -6), canelaFE=(140, 0, 0), pataFE=(20, 0, 0), pernaFD=(-60, 0, 14), canelaFD=(110, 0, 0), pataFD=(20, 0, 0), pernaTE=(-54, 0, -26), joelhoTE=(56, 0, 0), canelaTE=(-90, 0, 0), pataTE=(24, 0, 0), pernaTD=(-34, 0, 26), joelhoTD=(16, 0, 0), canelaTD=(-28, 0, 0), pataTD=(24, 0, 0), pescoco=(10, 0, -8), pescoco2=(8, 0, -4), cabeca=(-6, 0, -4))))


def rabinho(f):
    for name, seconds, loop, stride, poses in f.clips:
        for i, pose in enumerate(poses):
            t = i / len(poses)
            if name != 'morrer': pose.turns.update(cauda1=(0, 12 * onda(t, 3 if loop else 2), 0), cauda2=(0, 14 * onda(t, 3, -0.12), 20 * onda(t, 2)), cauda3=(0, 16 * onda(t, 3, -0.24), 0))


if __name__ == '__main__':
    for name, c in (('porco', jeito(1.0)), ('leitao', jeito(0.44, 0.9, 4.0))):
        f = abre_bicho(name)
        quadrupede(f, c)
        rabinho(f)
        escorrega(f)
        f.grava()
        if '-sem' not in sys.argv: rolo(f, name, [a for a in sys.argv if a in [c[0] for c in f.clips]] or None, 8)
