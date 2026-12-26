import json, os, sys
import numpy as np
from ABISMO_detector import saida, rotulos
from ABISMO_cena import Cena
from ABISMO_retrato import Retrato, folha


def camera(r, a, perto=2.6):
    p, olho = np.array(a['p']), np.array(a.get('olho', a['p']))
    if a['classe'] in ('virado', 'passagem') or a['texto'].startswith('baú'): p = p + (0, 0.1, 0)
    v = olho - p
    L = np.linalg.norm(v)
    if L < 1e-3: v, L = np.array((1.0, 0.6, 1.0)), 1.6
    alvo = max(perto, a['tamanho'] * 1.3 if a['classe'] in ('solto', 'atravessa', 'fresta') else 0)
    return p + v / L * min(L, alvo), p


def tira(pecas, classe=None, quantas=12, minimo=1, colunas=4, caminho=None, semente=1, w=400, h=260, ids=None):
    todos = []
    for peca in pecas:
        with open(os.path.join(saida, peca + '.json'), encoding='utf8') as f: d = json.load(f)
        todos += [(peca, d['peca'], a) for a in d['achados'] if (classe is None or a['classe'] == classe) and a['gravidade'] >= minimo and (ids is None or a['id'] in ids)]
    rng = np.random.default_rng(semente)
    if len(todos) > quantas: todos = [todos[i] for i in sorted(rng.choice(len(todos), quantas, replace=False))]
    retratos, ims, tx = {}, [], []
    for peca, nome, a in todos:
        if nome not in retratos: retratos[nome] = Retrato(Cena(nome))
        olho, p = camera(retratos[nome], a)
        ims.append(retratos[nome].foto(olho, p, w, h, costas=a['classe'] == 'vazado'))
        tx.append('%s #%d g%d %s' % (peca[:14], a['id'], a['gravidade'], a['texto']))
    if ims: folha(ims, tx, colunas, caminho or 'amostra.jpg')
    return len(ims)


if __name__ == '__main__':
    pecas, classe, caminho = sys.argv[1].split(','), sys.argv[2] if sys.argv[2] in rotulos else None, sys.argv[3]
    quantas = int(sys.argv[4]) if len(sys.argv) > 4 else 12
    minimo = int(sys.argv[5]) if len(sys.argv) > 5 else 1
    ids = {int(q) for q in sys.argv[6].split(',')} if len(sys.argv) > 6 else None
    print(tira(pecas, classe, quantas, minimo, caminho=caminho, ids=ids))
