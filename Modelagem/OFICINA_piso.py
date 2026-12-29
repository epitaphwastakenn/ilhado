import math
import numpy as np
from scipy.ndimage import binary_closing, binary_erosion, distance_transform_edt, find_objects, label

passo = 0.1
de_piso = ('Asphalt', 'Concrete', 'StoneBlock', 'StoneDust', 'CastleStone', 'Plaster', 'White', 'Clay', 'Brick', 'Dirt', 'Gravel', 'FloorTile', 'Marble', 'Plank', 'Wood', 'DeadWood', 'RockMid', 'RoofTile', 'TimberRed', 'LabWhite', 'LabTeal', 'Black', 'ClothBlack', 'PaintGreen', 'ClothGreen', 'Scree', 'Sandstone', 'Sand')
de_madeira = ('Plank', 'Wood', 'DeadWood')


def triangulos(partes, fora=('.moveis', '.chama', '.noite', '.longe', '.detalhe')):
    T, C, Q, nomes = [], [], [], []
    for p in partes:
        if p.campos[0] != 'malha' or not len(p.tris) or any(f in p.campos[1] for f in fora): continue
        cores = np.array(p.cores, object)
        T.append(p.pontos[p.tris])
        C.append(cores[p.cor[p.tris[:, 0]]])
        Q.append(np.full(len(p.tris), len(nomes)))
        nomes.append(p.campos[1])
    return np.concatenate(T), np.concatenate(C), np.concatenate(Q), nomes


class Raster:
    def __init__(self, T, folga=3.0):
        self.x0, self.z0 = T[:, :, 0].min() - folga, T[:, :, 2].min() - folga
        self.nx, self.nz = int((T[:, :, 0].max() + folga - self.x0) / passo) + 1, int((T[:, :, 2].max() + folga - self.z0) / passo) + 1

    def pinta(self, q):
        a, b = q.min(axis=0), q.max(axis=0)
        i = np.arange(max(0, math.ceil((a[0] - self.x0) / passo)), min(self.nx - 1, math.floor((b[0] - self.x0) / passo)) + 1)
        j = np.arange(max(0, math.ceil((a[2] - self.z0) / passo)), min(self.nz - 1, math.floor((b[2] - self.z0) / passo)) + 1)
        if not len(i) or not len(j): return None
        I, J = (v.ravel() for v in np.meshgrid(i, j, indexing='ij'))
        x, z = self.x0 + I * passo, self.z0 + J * passo
        n = np.cross(q[1] - q[0], q[2] - q[0])
        s, ok = np.sign(n[1]), np.ones(len(I), bool)
        for k in range(3):
            u, v = q[k], q[(k + 1) % 3]
            ok &= s * ((v[2] - u[2]) * (x - u[0]) - (v[0] - u[0]) * (z - u[2])) >= -1e-7
        return I[ok], J[ok], (q[0][1] - (n[0] * (x - q[0][0]) + n[2] * (z - q[0][2])) / n[1])[ok]

    def onde(self, i, j): return float(self.x0 + i * passo), float(self.z0 + j * passo)


def grupos_de(mascara, minimo):
    r, n = label(mascara, np.ones((3, 3)))
    if not n: return
    conta = np.bincount(r.ravel(), minlength=n + 1)
    for k, caixa in enumerate(find_objects(r), 1):
        if conta[k] * passo * passo >= minimo:
            i, j = np.nonzero(r[caixa] == k)
            yield i + caixa[0].start, j + caixa[1].start


def trava(mapa):
    T, C, Q, nomes = triangulos(mapa.partes[:mapa.info['proprias']])
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    A = np.linalg.norm(n, axis=1)
    ny = n[:, 1] / np.maximum(A, 1e-12)
    meio = T.mean(axis=1)
    alto = meio[:, 1] - mapa.terreno(meio[:, 0], meio[:, 2])
    cor = np.array([any(c.startswith(p) for p in de_piso) for c in C])
    deitado = (ny > 0.9) & (A > 0.01) & cor & (alto > -0.3) & (alto < 7)
    if not deitado.any(): return []
    r = Raster(T[deitado])
    X, Z = np.meshgrid(r.x0 + np.arange(r.nx) * passo, r.z0 + np.arange(r.nz) * passo, indexing='ij')
    solo = mapa.terreno(X, Z)
    baixo, madeira, segundo = np.full((r.nx, r.nz), np.inf), np.zeros((r.nx, r.nz), bool), np.zeros((r.nx, r.nz), bool)
    casa = np.zeros((r.nx, r.nz), np.int16)
    feita = np.array([q.startswith('chao') for q in nomes])
    ordem = np.nonzero(deitado)[0]
    for t in ordem[np.argsort(meio[ordem, 1])]:
        c = r.pinta(T[t])
        if c is None or not len(c[0]): continue
        I, J, y = c
        ok = y > solo[I, J] - 0.06
        I, J, y = I[ok], J[ok], y[ok]
        antes = baixo[I, J]
        if not feita[Q[t]]:
            dobra = (antes < 1e8) & (y - antes > 0.0015) & (y - antes < 0.05) & (casa[I, J] != 0) & (casa[I, J] != Q[t] + 1)
            segundo[I[dobra], J[dobra]] = True
        novo = antes > 1e8
        baixo[I[novo], J[novo]] = y[novo]
        casa[I[novo], J[novo]] = Q[t] + 1
        madeira[I[novo], J[novo]] = C[t].startswith(de_madeira)
    saida = []
    piso = baixo < 1e8
    rente = piso & (baixo - solo < 0.75)
    segundo = binary_erosion(segundo, np.ones((3, 3)))
    for i, j in grupos_de(segundo, 0.6):
        x, z = r.onde(np.median(i), np.median(j))
        saida.append(('PISO SOBREPOSTO (5)', len(i) * passo * passo, x, float(np.median(baixo[i, j])), z, 'dois pisos um por cima do outro em %.1f m2' % (len(i) * passo * passo)))
    junto = binary_closing(np.pad(rente, 4), np.ones((3, 3)))[4:-4, 4:-4]
    q, m = label(junto, np.ones((3, 3)))
    tam = np.bincount(q.ravel(), minlength=m + 1) * passo * passo
    grandes = [k for k in range(1, m + 1) if tam[k] > 3.0]
    todos = np.isin(q, grandes)
    vistos = []
    onde_col = lambda i, j: np.array([(min(max(round((r.x0 + i * passo - mapa.x0) / 0.15), 0), mapa.nx - 1)) * mapa.nz + min(max(round((r.z0 + j * passo - mapa.z0) / 0.15), 0), mapa.nz - 1)])

    def tapado(k, i, j, d, c, v):
        y = float(baixo[i, j]) if baixo[i, j] < 1e8 else float(solo[i, j])
        if mapa.ocupado(onde_col(i, j), np.array([y + 2.0]), np.array([y + 7.0]))[0]: return True
        n = int(v / passo) + 1
        a, b = np.nonzero(todos[i - n:i + n + 1, j - n:j + n + 1] & (q[i - n:i + n + 1, j - n:j + n + 1] != k))
        if not len(a): return True
        t = np.argmin(np.hypot(a - n, b - n))
        a, b = a[t] - n, b[t] - n
        if abs((baixo[i + a, j + b] if baixo[i + a, j + b] < 1e8 else y) - y) > 0.35: return True
        return any(mapa.ocupado(onde_col(i + a * f, j + b * f), np.array([y + 0.7]), np.array([y + 1.4]))[0] for f in np.linspace(0, 1.3, max(3, n)))
    for k in grandes:
        outros = todos & (q != k)
        if not outros.any(): continue
        i, j = np.nonzero(q == k)
        c = (slice(max(0, i.min() - 30), i.max() + 31), slice(max(0, j.min() - 30), j.max() + 31))
        o = outros[c]
        if not o.any(): continue
        d = distance_transform_edt(~o) * passo
        li, lj = i - c[0].start, j - c[1].start
        v = d[li, lj]
        while True:
            b = int(np.argmin(v))
            if v[b] > 2.5: break
            perto = np.hypot(i - i[b], j - j[b]) * passo
            zona = perto < 2.5
            if v[b] > 0.25 and tapado(k, i[b], j[b], d, c, v[b]): pass
            elif v[b] > 0.25 and not any(math.hypot(i[b] - a, j[b] - e) * passo < 4 for a, e in vistos):
                P = np.column_stack((i[zona] - i[b], j[zona] - j[b])) * passo
                e = -P.mean(axis=0)
                L = np.hypot(*e)
                if L > 0.5:
                    e /= L
                    longo, lado = -(P @ e), P @ np.array((-e[1], e[0]))
                    largura = np.percentile(lado, 96) - np.percentile(lado, 4)
                    if np.percentile(longo, 97) > 2.0 and largura < 3.6 and largura < np.percentile(longo, 97) * 1.5:
                        x, z = r.onde(i[b], j[b])
                        vistos.append((i[b], j[b]))
                        saida.append(('CAMINHO SOLTO (5)', 0, x, float(baixo[i[b], j[b]]) if baixo[i[b], j[b]] < 1e8 else 0.0, z, 'a ponta do piso (%.1f m de largura) para a %.1f m do piso seguinte' % (largura, v[b])))
            v = np.where(perto < 4, 99.0, v)
    col = ((np.round((X - mapa.x0) / 0.15).astype(int)).clip(0, mapa.nx - 1) * mapa.nz + np.round((Z - mapa.z0) / 0.15).astype(int).clip(0, mapa.nz - 1)).ravel()
    vazio = ~mapa.ocupado(col, (solo + 0.08).ravel(), (solo + 0.2).ravel()).reshape(solo.shape)
    q, m = label(vazio)
    fora = np.unique(np.concatenate((q[0], q[-1], q[:, 0], q[:, -1])))
    aberto = np.isin(q, fora[fora > 0])
    altura = np.where(piso, baixo - solo, 0)
    ruim = piso & aberto & ~madeira & (altura > 0.28) & (altura < np.where(solo < -1.2, 6.0, 2.2)) & binary_erosion(piso, np.ones((3, 3)), iterations=2)
    agua = mapa.info.get('agua')
    if agua is not None: ruim &= solo > agua
    for i, j in grupos_de(ruim, 0.09):
        L = math.hypot(np.ptp(i), np.ptp(j)) * passo
        if L < 0.8 or len(i) * passo * passo < 0.25: continue
        b = len(i) // 2
        x, z = r.onde(i[b], j[b])
        saida.append(('CHAO COM VAO (13)', 0, x, float(baixo[i[b], j[b]]), z, 'piso de %.1f m a %.2f m do terreno com vao aberto embaixo, sem parede ate o chao' % (L, altura[i[b], j[b]])))
    motivos = [m for m in mapa.info.get('motivos', ()) if m.get('motivo')]
    return [q for q in saida if not any(m['regra'] in q[0] and math.dist(m['p'], q[2:5]) <= m['raio'] for m in motivos)]
