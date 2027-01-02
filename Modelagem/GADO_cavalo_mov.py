from GADO_mov import *


def jeito(k, v=1.7, run=13.0, baby=False):
    return dict(k=k, calmo=4.6, cauda=10, base={}, andar=dict(v=v, passo=1.86 * k if not baby else 1.25, sobe=0.11 * k, aceno=4.5), trotar=dict(v=4.2 if not baby else 3.4, passo=2.75 * k, sobe=0.17 * k),
        correr=dict(v=run, passo=5.4 * k if not baby else 3.9, sobe=(0.36 * k, 0.32 * k), pescoco=18, rabo=34, salto=0.07, baixa=0.035), baixa=(0.72, 0.28), focinho=22, desce=0.09 if not baby else 0.24, abaixa=10 if not baby else 15, abre=1.25 if not baby else 1.9, mastiga=5, meia=0.27 * k,
        deita=dict(alto=0.4 * k, inclina=(0, 0, 9), lado=0.02 * k, ossos=dict(pernaFE=(-78, 0, -8), canelaFE=(158, 0, 0), pataFE=(20, 0, 0), pernaFD=(-70, 0, -4), canelaFD=(150, 0, 0), pataFD=(20, 0, 0), pernaTE=(-42, 0, -12), joelhoTE=(66, 0, 0), canelaTE=(-104, 0, 0), pataTE=(24, 0, 0), pernaTD=(-46, 0, 10), joelhoTD=(70, 0, 0), canelaTD=(-106, 0, 0), pataTD=(24, 0, 0), pescoco=(-4, 0, -4), pescoco2=(-4, 0, -3), cabeca=(8, 0, -2), cauda1=(18, 0, 0), cauda2=(-20, 16, 0))))


def empina(f, c, solto):
    k = c['k']
    base = {}
    pe = dict(TE=(-0.03 * k, 0, 0.34 * k), TD=(0.03 * k, 0, 0.2 * k))
    junta = Pose((0, -0.14 * k, -0.1 * k), dict(corpo=(-6, 0, 0), quadril=(-10, 0, 0), pescoco=(6, 0, 0), cabeca=(14, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0)), dict(TE=vec(*pe['TE']) * 0.6, TD=vec(*pe['TD']) * 0.6))
    alto = lambda a, b, p, q: Pose((0, 0.1 * k, -0.34 * k), dict(corpo=(p, 0, 0), quadril=(13, 0, 0), peito=(-4, 0, 0), pescoco=(18, 0, 0), pescoco2=(8, 0, 0), cabeca=(22, q, 0), mandibula=(14, 0, 0), orelhaE=(-34, 0, 0), orelhaD=(-34, 0, 0), cauda1=(-14, 0, 0), cauda2=(18, 6 * q / 8, 0), crina1=(14, 0, 0), crina2=(14, 0, 0)), {**pe, 'FE': (0, (1.05 + a) * k, (-0.16 + a * 0.8) * k), 'FD': (0, (1.05 + b) * k, (-0.16 + b * 0.8) * k)}, pitch=dict(FE=75 - 60 * a, FD=75 - 60 * b, FEq=30, FDq=30))
    desce = Pose((0, -0.07 * k, 0.05 * k), dict(corpo=(5, 0, 0), peito=(3, 0, 0), pescoco=(14, 0, 0), cabeca=(-8, 0, 0), crina1=(-10, 0, 0), crina2=(-10, 0, 0)), dict(FE=(0, 0, 0.12 * k), FD=(0, 0, -0.04 * k), **pe))
    f.clip('empinar', 2.1, keyed([(0, solto), (0.24, junta), (0.66, alto(0.0, 0.25, -50, 4), quick), (0.86, alto(0.34, 0.0, -54, -5)), (1.06, alto(0.0, 0.36, -53, 5)), (1.26, alto(0.22, 0.05, -48, 0)), (1.56, desce, heavy), (1.72, desce), (2.1, solto)], 2.1, 52))


def crina(f, clip_poses):
    for name, seconds, loop, stride, poses in f.clips:
        n = len(poses)
        for i, pose in enumerate(poses):
            t = i / n
            if name == 'correr': a, b = 12 + 8 * math.cos(math.tau * (t - 0.3)), 10 + 8 * math.cos(math.tau * (t - 0.36))
            elif name == 'trotar': a, b = 8 + 8 * onda(t, 2, 0.2), 6 + 8 * onda(t, 2, 0.16)
            elif name == 'andar': a, b = 2 + 3 * onda(t, 2, 0.2), 2 + 3 * onda(t, 2, 0.15)
            elif name in ('parado', 'descansar'): a, b = 1.2 * onda(t, 2, 0.1), 1.5 * onda(t, 2)
            else: continue
            pose.turns.update(crina1=(0, 0, a * 0.9), crina2=(0, 0, b * 0.9), topete=(-a * 0.5, 0, 0))
            pose.turns.update(estriboE=(a * 0.5, 0, 0), estriboD=(a * 0.5, 0, 0))


def faz(name, moves=None, k=1.0, baby=False, test=True, run=13.0, v=1.7):
    f = abre_bicho(name)
    c = jeito(k, v, run, baby)
    quadrupede(f, c, empina)
    crina(f, None)
    escorrega(f)
    f.grava(name, moves)
    return f


if __name__ == '__main__':
    hide = ('Sela', 'Cabresto')
    todos = not [a for a in sys.argv if a in ('cavalo', 'potro')]
    if todos or 'cavalo' in sys.argv:
        f = faz('cavalo')
        if '-sem' not in sys.argv: rolo(f, 'cavalo', [a for a in sys.argv if a in [c[0] for c in f.clips]] or None, 8, hide)
    if todos or 'potro' in sys.argv:
        f = faz('potro', None, 0.66, True, True, 9.5, 1.5)
        if '-sem' not in sys.argv: rolo(f, 'potro', [a for a in sys.argv if a in [c[0] for c in f.clips]] or None, 8)
