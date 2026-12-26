from PECAS_calcas_folha import *
from PECAS_calcas_pes import shoes


def main():
    which = [int(x) for x in sys.argv[1].split(',')]
    mode = sys.argv[2] if len(sys.argv) > 2 else 'vista'
    tint = others.get(sys.argv[3]) if len(sys.argv) > 3 else None
    jobs, columns = [], 5
    for index in which:
        make, color = shoes[index]
        dye('shoes', tint or color)
        mesh = make().finish()
        print(index, make.__name__, len(mesh['t']), 'tri', mesh['p'].min(0).round(3), mesh['p'].max(0).round(3))
        people = nude(feet=False) + [dressed(mesh)]
        if mode == 'vista':
            items = place(people)
            for y, p, s in ((0, 8, 0.52), (40, 18, 0.52), (90, 4, 0.52), (180, 8, 0.52), (25, 55, 0.56)): jobs.append((items, dict(yaw=y, pitch=p, size=(390, 330), span=s, center=(0, 0.14, 0.04))))
        elif mode == 'poses':
            for q, y, p, s, c in (('correndo', 60, 6, 1.2, (0, 0.42, 0)), ('correndo2', 20, 6, 1.2, (0, 0.42, 0)), ('agachado', 60, 6, 1.0, (0, 0.35, 0)), ('sentado', 50, 8, 1.1, (0, 0.7, 0.3)), ('deitado', 120, 20, 1.3, (0, 0.2, -0.8))):
                jobs.append((place(people, q), dict(yaw=y, pitch=p, size=(340, 330), span=s, center=c)))
    name = 'shots/calcados_%s_%s.png' % (mode if not tint else mode + '_' + sys.argv[3], '_'.join(map(str, which)))
    sheet(name, shoot_all(jobs, 4), columns)


if __name__ == '__main__': main()
