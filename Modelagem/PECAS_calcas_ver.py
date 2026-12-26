from PECAS_calcas_folha import *


def main():
    which = [int(x) for x in sys.argv[1].split(',')]
    mode = sys.argv[2] if len(sys.argv) > 2 else 'vista'
    tint = others.get(sys.argv[3]) if len(sys.argv) > 3 else None
    jobs, labels = [], []
    columns = 4
    for index in which:
        make, color = pants[index]
        dye('pants', tint or color)
        mesh = make(mode == 'snug').finish()
        print(index, make.__name__, len(mesh['t']), 'tri', 'y', round(mesh['p'][:, 1].min(), 3), round(mesh['p'][:, 1].max(), 3))
        people = nude(top=1 if mode == 'snug' else 'proxy', shirtColor=(90, 100, 120) if mode == 'snug' else (238, 240, 246)) + [dressed(mesh)]
        if mode in ('vista', 'snug'):
            items = place(people)
            for y, p in ((0, 4), (40, 8), (90, 4), (180, 6)): jobs.append((items, dict(yaw=y, pitch=p, size=(430, 520), span=1.32, center=(0, 0.6, 0))))
        elif mode == 'poses':
            for q, y, p, s, c in (('correndo', 60, 6, 1.5, (0, 0.62, 0)), ('correndo2', 20, 6, 1.5, (0, 0.62, 0)), ('agachado', 40, 6, 1.3, (0, 0.5, 0)), ('sentado', 50, 8, 1.4, (0, 0.85, 0.15)), ('deitado', 120, 20, 1.9, (0, 0.2, -0.4)), ('nadando', 60, 12, 1.9, (0, 1.2, -0.2))):
                jobs.append((place(people, q), dict(yaw=y, pitch=p, size=(340, 380), span=s, center=c)))
            columns = 6
        elif mode == 'corpos':
            for k in (1, 3, 4, 5, 6): jobs.append((place(people, 'parado', k), dict(yaw=30 if k % 2 else 200, pitch=7, size=(340, 460), span=1.32, center=(0, 0.6, 0))))
            columns = 5
    name = 'shots/calcas_%s_%s.png' % (mode if not tint else mode + '_' + sys.argv[3], '_'.join(map(str, which)))
    sheet(name, shoot_all(jobs, 4), columns)


if __name__ == '__main__': main()
