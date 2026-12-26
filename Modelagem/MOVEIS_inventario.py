import json, pickle
from ZM_abismo import *
import ZM_molde


def guarda(arquivo):
    usos = {}
    for q in Kit.pecas: usos[id(q.molde)] = usos.get(id(q.molde), 0) + 1
    lista = [dict(nome=nome, seed=seed, variacao=dict(var), tri=m.triangulos, usos=usos.get(id(m), 0)) for (nome, seed, var), m in ZM_molde.moldes.items()]
    pickle.dump(lista, open(arquivo, 'wb'))
    resumo = {}
    for q in lista:
        r = resumo.setdefault(q['nome'], [0, 0, 0])
        r[0], r[1], r[2] = r[0] + 1, r[1] + q['usos'], r[2] + q['usos'] * q['tri']
    for nome, (n, u, t) in sorted(resumo.items(), key=lambda q: -q[1][2]): print('%s %d/%d %d' % (nome, n, u, t), end='; ')
    print()


if __name__ == '__main__':
    monta(True, False)
    guarda(os.path.join(root, 'Logs', 'nadir_moldes.pickle'))
    termina(exporta=False)
    relata()
