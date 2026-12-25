import sys
from TRAJE_foto import *
import TRAJE_trajes as todos


def main():
    which = [int(x) for x in sys.argv[1].split(',')] if len(sys.argv) > 1 else range(1, 11)
    mode = sys.argv[2] if len(sys.argv) > 2 else 'vista'
    for index in which:
        make, paint, glove = todos.trajes[index][:3]
        mesh = make().finish()
        hair = 22 if index % 2 else 1
        people = person(paint, hair, glove=glove) + [dressed(mesh)]
        print(index, make.__name__, len(mesh['t']), 'tri', len(mesh['p']), 'pontos')
        name = 'shots/traje%02d_%s.png' % (index, mode)
        if mode == 'vista':
            items = place(people)
            jobs = [(items, dict(yaw=y, pitch=p, size=(470, 690), span=2.0, center=(0, 0.93, 0))) for y, p in ((0, 5), (38, 9), (90, 5), (180, 7))]
            sheet(name, shoot_all(jobs), 4)
        elif mode == 'perto':
            items = place(people)
            jobs = [(items, dict(yaw=y, pitch=p, size=(620, 620), span=s, center=c)) for y, p, s, c in ((22, 10, 0.75, (0, 1.12, 0)), (200, 12, 0.8, (0, 1.05, 0)), (35, 22, 0.62, (0, 0.2, 0.05)))]
            sheet(name, shoot_all(jobs), 3)
        elif mode == 'poses':
            names = ['correndo', 'correndo2', 'agachado', 'deitado', 'sentado', 'mirando', 'nadando', 'bracos_altos']
            jobs = [(place(people, q), dict(yaw=y, pitch=p, size=(430, 430), span=s, center=c)) for q, y, p, s, c in (('correndo', 60, 8, 1.95, (0, 0.9, 0)), ('correndo2', 215, 8, 1.95, (0, 0.9, 0)), ('agachado', 35, 8, 1.6, (0, 0.62, 0)), ('deitado', 60, 22, 2.0, (0, 0.2, -0.3)), ('sentado', 50, 10, 1.6, (0, 1.05, 0.15)), ('mirando', 25, 8, 1.7, (0, 1.0, 0)), ('nadando', 60, 14, 2.0, (0, 1.2, -0.1)), ('bracos_altos', 20, 8, 1.95, (0, 1.0, 0)))]
            sheet(name, shoot_all(jobs, 6), 4, names)
        elif mode == 'corpos':
            jobs = [(place(people, 'parado', k), dict(yaw=30, pitch=8, size=(330, 560), span=2.0, center=(0, 0.93, 0))) for k in range(7)]
            sheet(name, shoot_all(jobs, 6), 7)


if __name__ == '__main__': main()
