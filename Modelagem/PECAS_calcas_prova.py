from PECAS_calcas_folha import *

hot = (255, 0, 255)
poses = ['parado', 'correndo', 'correndo2', 'andando', 'agachado', 'sentado', 'deitado', 'nadando']


def painted(low, high, holes=()):
    m = library['Body', 0]
    c = []
    for t in m['t']:
        y, x = m['p'][t][:, 1], np.abs(m['p'][t][:, 0]).max()
        s = slot_of(m['uv'][t].mean(0))
        c.append(hot if s in ('tronco', 'pernaL', 'pernaR') and y.min() > low and y.max() < high else (90, 90, 90))
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(c, float), tag='Body')


def count(items, yaw, pitch, center, span=1.5, size=(420, 420)):
    flat_ = [dict(i, c=np.array(i['c'], float)) for i in items]
    p = np.concatenate([i['p'] for i in flat_])
    offs = np.cumsum([0] + [len(i['p']) for i in flat_])[:-1]
    t, c = np.concatenate([i['t'] + o for i, o in zip(flat_, offs)]), np.concatenate([i['c'] for i in flat_])
    n = np.concatenate([i['n'] for i in flat_])
    toward = ry(yaw) @ rx(-pitch) @ np.array((0, 0, 1.0))
    right = unit(np.cross(toward, (0, 1, 0)))
    up = np.cross(right, toward)
    view = p - np.asarray(center, float)
    k = size[1] / span
    xy = np.stack((size[0] / 2 + view @ right * k, size[1] / 2 - view @ up * k), 1)
    f = np.cross(p[t[:, 1]] - p[t[:, 0]], p[t[:, 2]] - p[t[:, 0]])
    wrong = np.einsum('ij,ij->i', f, n[t].sum(1)) < 0
    t = np.where(wrong[:, None], t[:, [0, 2, 1]], t)
    order = t if handed(xy, t, f, wrong, toward) else t[:, [0, 2, 1]]
    _, face, _ = raster(xy, -(view @ toward), order, size)
    seen = face[face >= 0]
    return int((c[seen] == np.array(hot)).all(1).sum()), len(seen)


def job(args):
    items, kind, pose, yaw, pitch = args
    placed = place(items, pose, kind)
    center = placed[0]['p'][np.abs(items[0]['p'][:, 1] - 0.55) < 0.2].mean(0)
    return kind, pose, yaw, count(placed, yaw, pitch, center)


def sweep(items, kinds=(0, 1, 3, 4, 5, 6), which=poses):
    from multiprocessing import Pool
    jobs = [(items, 0, q, y, 5) for q in which for y in (0, 60, 120, 180, 240, 300)] + [(items, k, q, y, 5) for k in kinds if k for q in ('parado', 'correndo') for y in (0, 90, 180, 270)]
    with Pool(4) as pool: out = pool.map(job, jobs)
    return sorted([(n, k, q, y) for k, q, y, (n, _) in out], reverse=True)


def main():
    which = [int(x) for x in sys.argv[1].split(',')] if len(sys.argv) > 1 else sorted(pants)
    for index in which:
        mesh = pants[index][0]().finish()
        low = mesh['p'][:, 1].min() + 0.035
        if index == 14: low = 0.55
        if index == 19: low = 0.65
        worst = sweep([painted(low, 0.955), dressed(mesh)])
        print(index, len(mesh['t']), 'tri', worst[:4], 'soma', sum(w[0] for w in worst))


if __name__ == '__main__': main()
