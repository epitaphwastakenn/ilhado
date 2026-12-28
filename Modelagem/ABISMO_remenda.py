import os, struct, sys
from collections import defaultdict
import numpy as np
from ABISMO_leitor import modelos
from ABISMO_detector import Detector

sobe = 0.006
formato = np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')])


class Bruta:
    pass


def abre(nome):
    with open(os.path.join(modelos, nome + '.bytes'), 'rb') as f: dados = f.read()
    onde = 12
    partes = []

    def texto():
        nonlocal onde
        n = struct.unpack_from('<i', dados, onde)[0]
        onde += 4 + n
        return dados[onde - n - 4:onde]
    for _ in range(struct.unpack_from('<i', dados, 8)[0]):
        p = Bruta()
        rotulo = texto()
        p.tipo = rotulo[4:].decode('utf8').split(';')[0]
        p.cabeca = rotulo + texto() + dados[onde:onde + 12]
        p.pivo = np.array(struct.unpack_from('<3f', dados, onde))
        npontos, nc, ncor, nosso = struct.unpack_from('<4i', dados, onde + 12)
        if nosso: raise ValueError('peça com ossos: ' + nome)
        onde += 28
        p.ncor = ncor
        p.cores = b''.join(texto() for _ in range(ncor))
        p.v = np.frombuffer(dados, formato, npontos, onde).copy()
        onde += npontos * 28
        p.t = np.frombuffer(dados, '<i4', nc, onde).reshape(-1, 3).copy()
        onde += nc * 4
        partes.append(p)
    return dados[:8], partes


def grava(nome, cabeca, partes):
    fora = bytearray(cabeca + struct.pack('<i', len(partes)))
    for p in partes: fora += p.cabeca + struct.pack('<4i', len(p.v), p.t.size, p.ncor, 0) + p.cores + p.v.tobytes() + p.t.astype('<i4').tobytes()
    with open(os.path.join(modelos, nome + '.bytes'), 'wb') as f: f.write(fora)


class Remendo(Detector):
    def __init__(self, nome):
        super().__init__(nome)
        self.lista = []

    def anota(self, classe, gravidade, p, texto, tam=0.0, tris=None, olho=None, n=None):
        self.lista.append((classe, np.unique(tris), p, n))


def origem(partes, c):
    dono, linha, fica = [], [], []
    for i, p in enumerate(partes):
        if p.tipo not in ('malha', 'brilho', 'vidro', 'vitral', 'cristal', 'terra', 'rocha', 'agua') or not len(p.t): continue
        q = (p.v['p'].astype(np.float64) + p.pivo)[p.t]
        dono.append(np.full(len(p.t), i))
        linha.append(np.arange(len(p.t)))
        fica.append(np.linalg.norm(np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]), axis=1) / 2 > 1e-7)
    fica = np.concatenate(fica)
    dono, linha = np.concatenate(dono)[fica], np.concatenate(linha)[fica]
    if len(dono) != int((c.dono == 0).sum()): raise ValueError('triângulos fora de ordem')
    return dono, linha


def separa(nome):
    cabeca, partes = abre(nome)
    r = Remendo(nome)
    c = r.c
    dono, linha = origem(partes, c)
    r.zfighting()
    planos = {}
    altura = np.zeros(len(c.T))
    plano = np.einsum('ij,ij->i', c.N, c.T[:, 0])
    por_grupo = defaultdict(list)
    for i in np.flatnonzero(c.dono == 0): por_grupo[c.grupo[i]].append(i)
    por_grupo = {g: np.array(q) for g, q in por_grupo.items()}
    move = {}
    for _, tris, p, n in r.lista:
        tris = tris[c.dono[tris] == 0]
        n = np.asarray(n)
        d = float(np.dot(n, p))
        lados = {}
        for t in tris:
            g = c.grupo[t]
            lados.setdefault((g, c.cor[t]), None)
        if len(lados) < 2:
            if len(tris) < 2: continue
        for chave in lados:
            q = por_grupo[chave[0]]
            q = q[(c.cor[q] == chave[1]) & (c.N[q] @ n > 0.9997) & (np.abs(c.T[q] @ n - d).max(axis=1) < 0.0062)]
            lados[chave] = q
        ordem = sorted((k for k in lados if len(lados[k])), key=lambda k: (c.area[lados[k]].sum(), k))
        for k in ordem[:-1]:
            nivel = tuple(np.round(n, 2) + 0.0)
            if (k, nivel, round(d, 2)) in planos: continue
            planos[(k, nivel, round(d, 2))] = True
            outros = any(o[0] == k[0] and o != k for o in ordem)
            for t in lados[k]:
                v = partes[dono[t]].t[linha[t]]
                for i in v: move[(dono[t], i)] = n
            if outros: continue
            q = por_grupo[k[0]]
            perto = np.abs(c.T[q] @ n - d) < 0.0008
            for t in q[perto.any(axis=1)]:
                v = partes[dono[t]].t[linha[t]]
                for i, sim in zip(v, np.abs(c.T[t] @ n - d) < 0.0008):
                    if sim: move[(dono[t], i)] = n
    for (i, j), n in move.items(): partes[i].v['p'][j] += (n * sobe).astype(np.float32)
    grava(nome, cabeca, partes)
    return len(r.lista), len(move)


def forra(nome):
    cabeca, partes = abre(nome)
    r = Remendo(nome)
    c = r.c
    dono, linha = origem(partes, c)
    r.vazado()
    quais = np.unique(np.concatenate([t for _, t, _, _ in r.lista])) if r.lista else np.zeros(0, int)
    quais = quais[c.dono[quais] == 0]
    chave = np.c_[c.grupo, np.round(c.N, 2) * 100, np.round(np.einsum('ij,ij->i', c.N, c.T[:, 0]), 2) * 100].astype(np.int64)
    _, face = np.unique(chave, axis=0, return_inverse=True)
    quais = np.flatnonzero(np.isin(face.ravel(), face.ravel()[quais]) & (c.dono == 0))
    for i in np.unique(dono[quais]):
        p = partes[i]
        t = p.t[linha[quais[dono[quais] == i]]]
        novo = p.v[t.ravel()].copy()
        q = novo['p'].reshape(-1, 3, 3)
        n = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]).astype(np.float64)
        n /= np.maximum(np.linalg.norm(n, axis=1), 1e-12)[:, None]
        n[np.einsum('ij,ij->i', n, novo['n'].reshape(-1, 3, 3).sum(axis=1)) < 0] *= -1
        n = np.repeat(n, 3, axis=0).astype(np.float32)
        novo['p'] -= n * 0.002
        novo['n'] = -n
        p.t = np.concatenate([p.t, np.arange(len(novo)).reshape(-1, 3)[:, [0, 2, 1]] + len(p.v)])
        p.v = np.concatenate([p.v, novo])
    grava(nome, cabeca, partes)
    return len(r.lista), len(quais)


if __name__ == '__main__':
    so_avesso = '-avesso' in sys.argv
    for nome in [a for a in sys.argv[1:] if a[0] != '-']:
        for volta in range(0 if so_avesso else 3): print(nome, 'mesmo plano: %d lugares, %d pontos afastados' % separa('ABISMO/' + nome), flush=True)
        for volta in range(6):
            lugares, faces = forra('ABISMO/' + nome)
            print(nome, 'avesso: %d lugares, %d faces forradas' % (lugares, faces), flush=True)
            if faces < 20: break
