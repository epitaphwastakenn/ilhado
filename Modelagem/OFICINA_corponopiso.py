import math, sys, time
import numpy as np
from scipy.ndimage import binary_erosion, binary_dilation
from OFICINA_liga import Cena
from OFICINA_piso import Raster, grupos_de, passo, triangulos

minimo = 0.25


def pisado(mapa):
    T, _, Q, nomes = triangulos(mapa.partes[:mapa.info['proprias']])
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    A = np.linalg.norm(n, axis=1)
    m = np.array([q.startswith('chao') for q in nomes])[Q] & (n[:, 1] / np.maximum(A, 1e-12) > 0.85) & (A > 0.002)
    if not m.any(): return None
    r = Raster(T[m], 1.0)
    y = np.full((r.nx, r.nz), -np.inf)
    for t in np.where(m)[0]:
        c = r.pinta(T[t])
        if c is not None and len(c[0]): np.maximum.at(y, (c[0], c[1]), c[2])
    return r, y


def fora_dos_moveis(mapa, X, Z, Y):
    livre = np.ones(len(X), bool)
    for q in mapa.info.get('itens', ()):
        a, c, h = math.radians(q['yaw']), q['centro'], q['meio']
        if h[1] < 0.1: continue
        x, z = X - c[0], Z - c[2]
        livre &= ~((np.abs(x * math.cos(a) - z * math.sin(a)) < h[0] + 0.12) & (np.abs(x * math.sin(a) + z * math.cos(a)) < h[2] + 0.12) & (np.abs(Y + 0.4 - c[1]) < h[1] + 0.5))
    return livre


def trava(mapa): return sorted([('CORPO NO PISO (5)', a, x, y, z, 'casa em cima de %.1f m2 da faixa de andar de %s' % (a, nome)) for a, x, y, z, nome in mapa.info.get('mordidas', ()) if a > minimo] + em_cima(mapa), key=lambda q: -q[1])


def em_cima(mapa):
    p = pisado(mapa)
    if p is None: return []
    r, y = p
    I, J = np.nonzero(np.isfinite(y))
    X, Z, Y = r.x0 + I * passo, r.z0 + J * passo, y[I, J]
    col = np.round((X - mapa.x0) / 0.15).astype(int).clip(0, mapa.nx - 1) * mapa.nz + np.round((Z - mapa.z0) / 0.15).astype(int).clip(0, mapa.nz - 1)
    m = mapa.ocupado(col, Y + 0.36, Y + 0.5)
    m[m] = fora_dos_moveis(mapa, X[m], Z[m], Y[m])
    cheio = np.zeros(y.shape, bool)
    cheio[I[m], J[m]] = True
    miolo = binary_erosion(cheio, np.ones((3, 3)))
    if not miolo.any(): return []
    cheio &= binary_dilation(miolo, np.ones((3, 3)))
    c, saida = Cena(mapa.partes, mapa.info, ('malha',), mapa.info['proprias']), []
    corpos = {q['corpo'] for q in mapa.info['salas'] if q.get('corpo')}
    obra = lambda n: any(n.split(';')[-1].split('.')[0].startswith(k) for k in corpos)
    minhas = np.array([obra(n) for n in c.nomes]) & c.minha
    for i, j in grupos_de(cheio, 0.6):
        k = np.linspace(0, len(i) - 1, min(9, len(i))).astype(int)
        P = np.column_stack((r.x0 + i[k] * passo, y[i[k], j[k]] + 0.42, r.z0 + j[k] * passo))
        _, t = c.malha.perto(P, 0.6)
        t = t[t >= 0]
        if not len(t) or minhas[c.Q[t]].mean() < 0.6: continue
        meio = np.median(i), np.median(j)
        q = np.argmin(np.hypot(i - meio[0], j - meio[1]))
        dono = c.nomes[c.Q[t[minhas[c.Q[t]]][0]]].split(';')[-1]
        area = len(i) * passo * passo
        saida.append(('CORPO NO PISO (5)', area, *map(float, r.onde(i[q], j[q])[:1]), float(y[i[q], j[q]]), float(r.z0 + j[q] * passo), '%s em cima de %.1f m2 de piso' % (dono, area)))
    return saida


def uma(nome):
    from OFICINA_confere import Mapa
    t = time.time()
    return nome, trava(Mapa(nome, 'ILHA/')), time.time() - t


if __name__ == '__main__':
    from concurrent.futures import ProcessPoolExecutor
    from OFICINA_trava import raiz
    lista = [n.split('/')[-1] for l in open(raiz + '/Modelagem/LUGARES.txt', encoding='utf8') if l.startswith('ILHA/') for n in l.split()[0].split(',')]
    with ProcessPoolExecutor(4) as fila:
        for nome, achados, t in fila.map(uma, sys.argv[1:] or lista):
            print('%-22s %3d  %.0f s' % (nome, len(achados), t), flush=True)
            for q in achados[:14]: print('   (%.1f %.1f %.1f) %s' % (*q[2:5], q[5]))
