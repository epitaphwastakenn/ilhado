import sys
import PECAS_camisas as todas
from PECAS_camisas_kit import *


def main():
    cells, labels = [], []
    for index in [int(x) for x in sys.argv[1].split(',')] if len(sys.argv) > 1 else sorted(todas.long_sleeves):
        make, first, second, _ = todas.shirts[index]
        mesh = make(False).mesh()
        slot, lift, more = todas.long_sleeves[index]
        for color in (first, second):
            items = []
            for side, name in ((1, 'ViewArmRight'), (-1, 'ViewArmLeft')):
                arm = library[name, 0]
                shift = np.array((side * 0.13, 0, 0))
                items.append(dict(p=arm['p'] + shift, n=arm['n'], w=arm['w'], t=arm['t'], c=np.array([skin_tone] * len(arm['t']), float)))
                view = view_sleeve(mesh, side, lift, slot, **more)
                items.append(dict(painted(view, color), p=view['p'] + shift))
            cells.append((items, dict(yaw=158, pitch=34, center=(0, -0.05, -0.16), span=0.44, size=(480, 370), floor=False)))
            labels.append('%d %d tri' % (index, len(view['t'])))
    sheet(os.path.join(root, 'shots/mangas%s.png' % (sys.argv[1] if len(sys.argv) > 1 else '')), shoot_all(cells, 3), 4, labels)


if __name__ == '__main__': main()
