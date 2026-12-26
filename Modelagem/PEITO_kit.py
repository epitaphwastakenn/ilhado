from COSTAS_kit import *
import PEITO_medidas as medidas

gx, gy = np.linspace(-0.24, 0.24, 25), np.linspace(1.0, 1.36, 19)


def grade_frente():
    path = os.path.join(root, 'Logs/peito_frente.npy')
    if os.path.exists(path): return np.load(path)
    out = np.stack([medidas.raio([('Shirt', 0), ('Body', 0)], [(x, y, 0) for x in gx], (0, 0, 1)) for y in gy])
    out = (out + out[:, ::-1]) / 2
    np.save(path, out)
    return out


tecido = grade_frente()


def tela(x, y):
    u, v = np.clip((x + 0.24) / 0.02, 0, 23.999), np.clip((y - 1.0) / 0.02, 0, 17.999)
    i, j = int(u), int(v)
    s, t = u - i, v - j
    return float((tecido[j, i] * (1 - s) + tecido[j, i + 1] * s) * (1 - t) + (tecido[j + 1, i] * (1 - s) + tecido[j + 1, i + 1] * s) * t)


def normal(x, y, h=0.03): return unit(np.array((-(tela(x + h, y) - tela(x - h, y)) / 2 / h, -(tela(x, y + h) - tela(x, y - h)) / 2 / h, 1.0)))


def pele(x, y, lift=0.012): return np.array((x, y, tela(x, y))) + normal(x, y) * lift


def quadro(x, y, spin=0.0): return olha(normal(x, y)) @ euler(0, 0, spin)


def volta(x=0.07, y=1.29, lift=0.02, count=29, fundo=0.0, alto=0.0):
    lado = [(x, y, tela(x, y) + lift), (0.118, 1.335 + alto, tela(0.118, 1.335) + max(0.016, lift * 0.8)), (0.16, 1.374 + alto, 0.066), (0.17, 1.388 + alto, -0.015), (0.148, 1.38 + alto, -0.084), (0.088, 1.364 + alto, -0.142 - fundo)]
    return curva(lado + [(0, 1.354 + alto, -0.159 - fundo)] + [(-a, b, c) for a, b, c in lado[::-1]], count)


def fora(p): return unit((np.asarray(p, float) - (0, 1.2, -0.01)) * np.array((1, 0.35, 1)))


def posto(q, frame, center): return Peca().join(q).giro(frame, (0, 0, 0), center)


def disco(p, center, frame, r, thick, color, sides=14, **more): return p.placa(oval(r, r, sides), thick, color, frame, center, more.pop('bevel', thick * 0.35), smooth=more.pop('smooth', 60), **more)


def misto(a, b, t): return np.asarray(a, float) * (1 - t) + np.asarray(b, float) * t


def elos(p, path, count, size, thick, out, tones):
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(path, axis=0), axis=1))])
    for i in range(count):
        spot, antes, depois = (np.array([np.interp(along[-1] * (i + 0.5) / count + d, along, path[:, k]) for k in range(3)]) for d in (0, -0.004, 0.004))
        way = unit(depois - antes)
        n = np.asarray(out(spot), float)
        n = unit(n - way * (n @ way))
        if i % 2: n = np.cross(way, n)
        p.aro(spot, np.stack([np.cross(way, n), way, n], axis=1), size * 0.6, size, thick, tones[i % len(tones)], 6, 4, 2.6, 80)
    return p
