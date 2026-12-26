import sys
from PECAS_camisas_folha import *

pieces = {}
layout = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('s', 'u1'), ('b', 'u1', 4), ('w', 'u1', 4)])
families = {52: ('jacket', 'jacketTrim', 'jacketDark'), 53: ('pants', 'pantsTrim', 'pantsDark'), 54: ('pants', 'pantsTrim', 'pantsDark'), 55: ('shoes', 'shoesTrim', 'shoesDark')}


def unpack(path):
    data = open(path, 'rb').read()
    at, names, out = 8, [], {}
    for _ in range(struct.unpack_from('<i', data, 4)[0]):
        size = struct.unpack_from('<i', data, at)[0]
        names.append(data[at + 4:at + 4 + size].decode())
        at += 4 + size
    count = struct.unpack_from('<i', data, at)[0]
    at += 4
    for _ in range(count):
        group, variant, n, corners = struct.unpack_from('<BBii', data, at)
        rows = np.frombuffer(data, layout, n, at + 10)
        tris = np.frombuffer(data, '<u2', corners, at + 10 + n * 18).reshape(-1, 3).astype(int)
        at += 10 + n * 18 + corners * 2
        w = np.zeros((n, bone_count))
        for k in range(4): np.add.at(w, (np.arange(n), rows['b'][:, k]), rows['w'][:, k] / 255.0)
        out[group, variant] = dict(p=rows['p'] / 12000.0, n=unit(rows['n'].astype(float)), w=w / w.sum(1, keepdims=True), t=tris, s=[names[k] for k in rows['s'][tris[:, 0]]])
    return out


def worn(group, variant, color):
    m, tints = pieces[group, variant], tinted(color)
    dyed = dict(zip(families[group], (tints[16], tints[17], tints[18])))
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array([dyed.get(s) or tone(s) for s in m['s']], float), tag='Peca')


def main():
    for path in sys.argv[1].split(','): pieces.update(unpack(path))
    looks = eval(open(sys.argv[2], encoding='utf8').read())
    jobs, labels = [], []
    for top, color, jacket, jacket_color, pants, pants_color, shoes, shoes_color, pose, kind in looks:
        make, first, second, cover = todas.shirts[top]
        shirt = make(jacket != 0)
        mesh = shirt.mesh()
        items = dress(top, color or first, 0, jacket != 0, mesh=mesh, end=getattr(shirt, 'end', full))
        items = [items[k] for k in range(len(items)) if items[k].get('tag') != 'Pants']
        if jacket > 0: items.append(worn(52, jacket, jacket_color))
        items += [worn(54 if (54, pants) in pieces else 53, pants, pants_color), worn(55, shoes, shoes_color)]
        items = place(items, pose, kind)
        for y, p in ((12, 6), (200, 8)):
            jobs.append((items, dict(yaw=y, pitch=p, size=(400, 600), span=2.0, center=(0, 0.93, 0))))
            labels.append('camisa %d jaqueta %d calca %d calcado %d' % (top, jacket, pants, shoes))
    sheet(os.path.join(root, 'shots/combina_%s.png' % sys.argv[3]), shoot_all(jobs, 3), 6, labels)


if __name__ == '__main__': main()
