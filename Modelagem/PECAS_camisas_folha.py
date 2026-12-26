import sys
import PECAS_camisas as todas
from PECAS_camisas_kit import *

pants_tints = [((62, 86, 128), 0), ((48, 48, 56), 4), ((150, 128, 92), 2), ((112, 60, 60), 5), ((84, 92, 104), 7), ((58, 100, 92), 1)]
hairs = [1, 7, 12, 18]


def dress(index, color=None, pants=0, snug=False, hair=None, mesh=None, end=full):
    make, first, second, cover = todas.shirts[index]
    color = color or first
    tints = tinted(color)
    skin = []
    for region, low, high, slot in cover:
        slot_colors[900 + len(skin)] = tints.get(slot_names[slot]) or tone(slot)
        skin.append((region, full - end + 0.03 if low == 'fim' else low, high, 900 + len(skin)))
    paint = {}
    for region, low, high, slot in skin: paint.setdefault(region, []).append((low, high, slot))
    c, variant = pants_tints[pants % len(pants_tints)]
    dark = tuple(int(q * 0.6) for q in c)
    low = from_library('Pants', variant + 64, {19: c, 20: tuple(int(q * 0.76) for q in c), 21: dark})
    return person(paint, hair or hairs[index % len(hairs)], glove=None) + [low, painted(mesh, color)]


def main():
    which = [int(x) for x in sys.argv[1].split(',')] if len(sys.argv) > 1 and sys.argv[1] != 'todas' else sorted(todas.shirts)
    mode = sys.argv[2] if len(sys.argv) > 2 else 'vista'
    size = (330, 480)
    jobs, labels, columns = [], [], 8
    for index in which:
        make, first, second, cover = todas.shirts[index]
        snug = 'justa' in mode
        shirt = make(snug)
        mesh = shirt.mesh()
        end = getattr(shirt, 'end', full)
        print(index, make.__name__, len(mesh['t']), 'tri', len(mesh['p']), 'pontos', 'justa' if snug else '')
        a, b = (dress(index, color, index + k, snug, mesh=mesh, end=end) for k, color in enumerate((first, second)))
        if mode.startswith('vista'):
            for items in (a, b):
                items = place(items)
                for y, p in ((0, 5), (38, 9), (90, 5), (180, 7)):
                    jobs.append((items, dict(yaw=y, pitch=p, size=size, span=1.32, center=(0, 1.06, 0), scale=2, floor=False)))
                    labels.append(str(index))
        elif mode.startswith('perto'):
            columns = 3
            items = place(a)
            for y, p, s, c in ((0, 4, 0.72, (0, 1.12, 0)), (42, 14, 0.72, (0, 1.12, 0)), (180, 6, 0.72, (0, 1.12, 0))):
                jobs.append((items, dict(yaw=y, pitch=p, size=(640, 600), span=s, center=c, floor=False)))
                labels.append(str(index))
        elif mode.startswith('poses'):
            for q, y, p, s, c in (('correndo', 60, 8, 1.8, (0, 0.95, 0)), ('correndo2', 215, 8, 1.8, (0, 0.95, 0)), ('agachado', 35, 8, 1.5, (0, 0.62, 0)), ('deitado', 60, 22, 1.9, (0, 0.2, -0.3)), ('sentado', 50, 10, 1.5, (0, 1.05, 0.15)), ('mirando', 25, 8, 1.5, (0, 1.05, 0)), ('nadando', 60, 14, 1.9, (0, 1.2, -0.1)), ('bracos_altos', 20, 8, 1.8, (0, 1.05, 0))):
                jobs.append((place(a, q), dict(yaw=y, pitch=p, size=(330, 330), span=s, center=c)))
                labels.append('%d %s' % (index, q))
        elif mode.startswith('corpos'):
            columns = 6
            for k in range(1, 7):
                jobs.append((place(a, 'parado', k), dict(yaw=30, pitch=8, size=(330, 400), span=1.25, center=(0, 1.08, 0), floor=False)))
                labels.append('%d corpo %d' % (index, k))
        elif mode.startswith('busto'):
            columns = 6
            for k, y in ((6, 0), (6, 45), (4, 20)):
                jobs.append((place(a, 'parado', k), dict(yaw=y, pitch=6, size=(400, 380), span=0.68, center=(0, 1.1, 0.02), floor=False)))
                labels.append('%d corpo %d' % (index, k))
    name = os.path.join(root, 'shots/%s_%s.png' % (mode, sys.argv[3] if len(sys.argv) > 3 else 'folha'))
    sheet(name, shoot_all(jobs, 3), columns, labels)


if __name__ == '__main__': main()
