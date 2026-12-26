from PECAS_calcas_folha import *
from PECAS_calcas_pes import shoes
from functools import lru_cache


@lru_cache(None)
def built(kind, index, snug=False): return (pants[index][0](snug) if kind == 'pants' else shoes[index][0]()).finish()


def outfit(pant=None, shoe=None, top='proxy', snug=False, pantColor=None, shoeColor=None, shirtColor=(238, 240, 246), hair=22):
    out = nude(hair, shoe is None, top, shirtColor)
    if pant:
        dye('pants', pantColor or pants[pant][1])
        out.append(dressed(built('pants', pant, snug)))
    if shoe:
        dye('shoes', shoeColor or shoes[shoe][1])
        out.append(dressed(built('shoes', shoe)))
    return out


def main():
    mode = sys.argv[1]
    jobs, labels, columns = [], [], 5
    if mode == 'encaixe':
        for shoe in (12, 14, 10, 13):
            for index in (11, 12, 13, 15, 16, 18):
                items = place(outfit(index, shoe))
                jobs.append((items, dict(yaw=50, pitch=10, size=(320, 330), span=0.62, center=(0, 0.22, 0.02))))
                labels.append('%d + %d' % (index, shoe))
        columns = 6
    elif mode == 'justa':
        for index in sorted(pants):
            for top, y in ((1, 25), (10, 200)):
                items = place(outfit(index, 11, top, True, None, None, (196, 200, 208)), 'parado', 0 if y == 25 else 4)
                jobs.append((items, dict(yaw=y, pitch=8, size=(330, 460), span=1.35, center=(0, 0.68, 0))))
                labels.append('%d justa + camisa %d' % (index, top))
        columns = 10
        jobs, labels = jobs[::2] + jobs[1::2], labels[::2] + labels[1::2]
    elif mode == 'corpos':
        which = [int(x) for x in sys.argv[2].split(',')]
        for index, shoe in zip(which, (10, 11, 13, 12, 14, 15, 16, 10, 13, 12)):
            people = outfit(index, shoe)
            for k in (1, 3, 4, 5, 6): jobs.append((place(people, 'correndo' if k in (4, 6) else 'parado', k), dict(yaw=30 if k % 2 else 60, pitch=8, size=(300, 400), span=1.4, center=(0, 0.62, 0))))
        columns = 5
    elif mode == 'cores':
        combos = [(11, 10, 'preto', 'verde'), (12, 11, 'roxo', 'claro'), (13, 12, 'bege', 'bege'), (14, 13, 'azul', 'preto'), (15, 15, 'claro', 'branco'), (16, 12, 'roxo', 'claro'), (17, 14, 'azul', 'claro'), (18, 16, 'claro', 'preto'), (19, 16, 'preto', 'azul'), (20, 15, 'verde', 'preto')]
        half = combos[:5] if sys.argv[2] == '1' else combos[5:]
        for index, shoe, a, b in half:
            for first in (True, False):
                people = place(outfit(index, shoe, 'proxy', False, None if first else others[a], None if first else others[b]))
                for y, p in ((25, 8), (205, 8)): jobs.append((people, dict(yaw=y, pitch=p, size=(330, 480), span=1.36, center=(0, 0.62, 0))))
        columns = 10
        order = [k for row in range(2) for k in range(len(jobs)) if k // 2 % 2 == row]
        jobs = [jobs[k] for k in order]
    name = 'shots/junto_%s.png' % '_'.join(sys.argv[1:]).replace(',', '_')
    sheet(name, shoot_all(jobs, 4), columns, labels or None)


if __name__ == '__main__': main()
