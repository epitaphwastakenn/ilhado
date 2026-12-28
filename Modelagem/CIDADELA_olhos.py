import json, os, sys
import numpy as np
from ABISMO_cena import Cena, raiz
from ABISMO_vistas import vistas


def escadas(c, passo=0.5):
    from scipy.sparse import coo_matrix
    from scipy.sparse.csgraph import connected_components
    nos = c.nos
    chave = {}
    for i, (x, y, z) in enumerate(nos): chave.setdefault((round(x / passo), round(z / passo)), []).append(i)
    A, B, degrau = [], [], np.zeros(len(nos), bool)
    for (i, j), lista in chave.items():
        for di, dj in ((1, 0), (0, 1)):
            for a in lista:
                for b in chave.get((i + di, j + dj), ()):
                    dy = abs(nos[a, 1] - nos[b, 1])
                    if dy < 0.62:
                        A.append(a), B.append(b)
                        if dy > 0.1: degrau[a] = degrau[b] = True
    A, B = np.array(A), np.array(B)
    f = degrau[A] & degrau[B]
    g = coo_matrix((np.ones(f.sum()), (A[f], B[f])), shape=(len(nos), len(nos)))
    n, rotulo = connected_components(g, directed=False)
    saida = []
    for k in range(n):
        ids = np.flatnonzero((rotulo == k) & degrau)
        if len(ids) < 6: continue
        p = nos[ids]
        if p[:, 1].max() - p[:, 1].min() < 1.4: continue
        if abs(p[:, 0]).max() > 80 or p[:, 2].min() < -64 or p[:, 2].max() > 70: continue
        t, q = c.duro.raios(p + (0, 0.3, 0), np.broadcast_to((0, -1.0, 0), p.shape), 0.6, lado=1)
        if (q >= len(c.duro.n) - len(c.terra)).mean() > 0.5: continue
        saida.append(p)
    return saida


def vistas_escadas(c):
    lista = []
    for k, p in enumerate(sorted(escadas(c), key=lambda p: (round(p[:, 0].mean()), round(p[:, 2].mean())))):
        baixo, alto = p[p[:, 1].argmin()], p[p[:, 1].argmax()]
        meio = p[np.argmin(np.abs(p[:, 1] - (baixo[1] + alto[1]) / 2))]
        olho = lambda q: q + (0, 1.6, 0)
        nome = 'escada%02d' % (k + 1)
        lista.append(dict(nome=nome + '_1sobe', olho=olho(baixo), alvo=meio + (0, 1.2, 0)))
        lista.append(dict(nome=nome + '_2meio', olho=olho(meio), alvo=alto + (0, 1.0, 0)))
        lista.append(dict(nome=nome + '_3desce', olho=olho(alto), alvo=meio + (0, 0.6, 0)))
        lista.append(dict(nome=nome + '_4volta', olho=olho(meio), alvo=baixo + (0, 0.6, 0)))
    return lista


def gera(saida, salas=400, fachadas=160, so=None, raio=8.0):
    import ABISMO_vistas
    c = Cena('ABISMO/cidadela')
    cobre = ABISMO_vistas.cobre
    ABISMO_vistas.cobre = lambda c_, p, nota, r, teto, mesmo=1.2: cobre(c_, p, nota, raio if r < 6 else r, teto, mesmo)
    lista = vistas(c, salas, fachadas) + vistas_escadas(c)
    ABISMO_vistas.cobre = cobre
    extra = []
    for v in lista:
        if not v['nome'].startswith('sala') or not v['nome'].endswith('_1'): continue
        o, a = np.array(v['olho']), np.array(v['alvo'])
        g = a - o
        g[1] = 0
        g = g / max(np.linalg.norm(g), 1e-6)
        base = v['nome'][:-2]
        extra.append(dict(nome=base + '_5cima', olho=list(o), alvo=list(o + g * 0.9 + (0, 2.2, 0))))
        extra.append(dict(nome=base + '_6baixo', olho=list(o), alvo=list(o + g * 0.9 - (0, 2.0, 0))))
    lista += extra
    lista.sort(key=lambda v: v['nome'])
    if so: lista = [v for v in lista if any(v['nome'].startswith(s) for s in so)]
    for v in lista: v['olho'], v['alvo'] = ([round(float(x), 3) for x in v[k]] for k in ('olho', 'alvo'))
    lista = [v for v in lista if np.linalg.norm(np.array(v['alvo']) - np.array(v['olho'])) > 0.4]
    det = os.path.join(raiz, 'Logs', 'detector', 'cidadela.json')
    achados = json.load(open(det, encoding='utf8'))['achados'] if os.path.exists(det) else []
    with open(saida, 'w', encoding='utf8') as f: json.dump(dict(peca='ABISMO/cidadela', achados=achados, vistas=lista), f, ensure_ascii=False, indent=0)
    salas_ = sorted({v['nome'].rsplit('_', 1)[0] for v in lista if v['nome'].startswith('sala')})
    print('VISTAS', len(lista), 'salas', len(salas_), 'fachadas', sum(v['nome'].startswith('fachada') for v in lista), 'escadas', len({v['nome'][:8] for v in lista if v['nome'].startswith('escada')}))
    for v in lista:
        if v['nome'].endswith('_1sobe'): print(v['nome'][:8], v['olho'])
    for s in salas_:
        v = next(q for q in lista if q['nome'].startswith(s + '_'))
        print(s, v['olho'])


if __name__ == '__main__':
    a = sys.argv[1:]
    gera(a[0] if a else os.path.join(raiz, 'Logs', 'olhos', 'cidadela.json'), raio=float(a[1]) if len(a) > 1 else 8.0)
