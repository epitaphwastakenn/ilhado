from GADO_mov import *


def jeito(k, v=1.1, run=5.5):
    return dict(k=k, calmo=5.0, cauda=13, base={}, andar=dict(v=v, passo=1.5 * k, sobe=0.085 * k, aceno=3.5), correr=dict(v=run, passo=3.0 * k, sobe=(0.24 * k, 0.22 * k), pescoco=-2, rabo=60, salto=0.05, baixa=0.05, apoio=(0.27, 0.28), ordem=dict(TE=0.0, TD=0.12, FE=0.38, FD=0.5), balanco=1.15, alcance=(0.06 * k, 0.05 * k), orelha=-10),
        baixa=(0.62, 0.38), focinho=16, desce=0.13 if k > 0.9 else 0.2, abaixa=12 if k > 0.9 else 15, abre=1.5, mastiga=9, meia=0.33 * k,
        deita=dict(alto=0.44 * k, inclina=(0, 0, 7), ossos=dict(pernaFE=(-80, 0, -8), canelaFE=(160, 0, 0), pataFE=(20, 0, 0), pernaFD=(-76, 0, -4), canelaFD=(158, 0, 0), pataFD=(20, 0, 0), pernaTE=(-44, 0, -14), joelhoTE=(66, 0, 0), canelaTE=(-106, 0, 0), pataTE=(24, 0, 0), pernaTD=(-48, 0, 16), joelhoTD=(70, 0, 0), canelaTD=(-108, 0, 0), pataTD=(24, 0, 0), pescoco=(-6, 0, -4), pescoco2=(-4, 0, -3), cabeca=(6, 0, 0), cauda1=(16, 0, 0), cauda2=(-16, 20, 0))))


def balanca(f):
    for name, seconds, loop, stride, poses in f.clips:
        n = len(poses)
        for i, pose in enumerate(poses):
            t = i / n
            if 'ubere' in f.bones and stride: pose.turns['ubere'] = (0, 0, (9 if name == 'correr' else 4) * onda(t, 1, 0.2))
            neck = pose.turns.get('pescoco', (0, 0, 0))[0] + pose.turns.get('pescoco2', (0, 0, 0))[0]
            if 'sino' in f.bones: pose.turns['sino'] = (-neck * (0.9 if name != 'morrer' else 0.3) + (24 if name == 'correr' else 8 if stride else 3 if name == 'comer' else 1) * onda(t, 2, 0.3), 0, (6 if stride else 1) * onda(t))


if __name__ == '__main__':
    todos = not [a for a in sys.argv if a in ('vaca', 'bezerro')]
    for name, c in (('vaca', jeito(1.0)), ('bezerro', jeito(0.64, 1.0, 5.0))):
        if not todos and name not in sys.argv: continue
        f = abre_bicho(name)
        quadrupede(f, c)
        balanca(f)
        escorrega(f)
        f.grava()
        if '-sem' not in sys.argv: rolo(f, name, [a for a in sys.argv if a in [c[0] for c in f.clips]] or None, 8)
