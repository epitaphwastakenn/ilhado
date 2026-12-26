import os, struct
import numpy as np

raiz = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
modelos = os.path.join(raiz, 'Assets', 'Ilhado', 'Modelos')


class Parte:
    __slots__ = ('nome', 'campos', 'pivo', 'pontos', 'normais', 'cores', 'cor', 'tris')


def le(caminho):
    with open(os.path.join(modelos, caminho + '.bytes'), 'rb') as f: dados = f.read()
    if dados[:4] != b'ILHM': raise ValueError(caminho)
    onde = 12
    total = struct.unpack_from('<i', dados, 8)[0]
    partes = []

    def texto():
        nonlocal onde
        n = struct.unpack_from('<i', dados, onde)[0]
        onde += 4 + n
        return dados[onde - n:onde].decode('utf8')
    for _ in range(total):
        p = Parte()
        p.nome = texto()
        texto()
        p.campos = p.nome.split(';')
        p.pivo = np.array(struct.unpack_from('<3f', dados, onde), dtype=np.float64)
        np_, nc, ncor, nosso = struct.unpack_from('<4i', dados, onde + 12)
        onde += 28
        p.cores = [texto() for _ in range(ncor)]
        for _ in range(nosso): texto()
        bruto = np.frombuffer(dados, dtype=np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')]), count=np_, offset=onde)
        onde += np_ * 28
        p.pontos = bruto['p'].astype(np.float64) + p.pivo
        p.normais = bruto['n'].astype(np.float64)
        p.cor = bruto['c'].copy()
        p.tris = np.frombuffer(dados, dtype='<i4', count=nc, offset=onde).reshape(-1, 3).copy()
        onde += nc * 4
        if nosso: onde += np_ * 32
        if len(p.tris):
            a, b, c = (p.pontos[p.tris[:, i]] for i in range(3))
            lado = np.einsum('ij,ij->i', np.cross(b - a, c - a), p.normais[p.tris].sum(axis=1)) < 0
            p.tris[lado] = p.tris[lado][:, [0, 2, 1]]
        partes.append(p)
    return partes
