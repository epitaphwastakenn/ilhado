import os, shutil, sys
import numpy as np
import ABISMO_remenda as R
from ABISMO_leitor import modelos


def posicoes(partes):
    return [(p.tipo, p.v['p'].astype(np.float64) + p.pivo, p.t) for p in partes]


def devolve(antes, partes, tipos=('malha', 'brilho')):
    depois = posicoes(partes)
    tris, normais, donos = [], [], []
    for i, ((tipo, pa, ta), (_, pb, _)) in enumerate(zip(antes, depois)):
        if tipo not in tipos or not len(ta): continue
        q = pa[ta]
        n = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0])
        a = np.linalg.norm(n, axis=1)
        ok = a > 1e-9
        n[ok] /= a[ok][:, None]
        tris.append(q[ok])
        normais.append(n[ok])
        donos.append((pb[:len(pa)] - pa)[ta[ok]])
    if not tris: return 0
    tris, normais, donos = np.concatenate(tris), np.concatenate(normais), np.concatenate(donos)
    plano = np.einsum('ij,ij->i', normais, tris[:, 0])
    lo, hi = tris.min(axis=1) - 0.002, tris.max(axis=1) + 0.002
    total = 0
    for (tipo, pa, ta), parte in zip(antes, partes):
        if tipo not in tipos or not len(ta): continue
        d = parte.v['p'][:len(pa)].astype(np.float64) + parte.pivo - pa
        mov = np.flatnonzero(np.linalg.norm(d, axis=1) > 1e-5)
        if not len(mov): continue
        q = pa[ta]
        n = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0])
        a = np.linalg.norm(n, axis=1)
        ok = a > 1e-9
        n[ok] /= a[ok][:, None]
        faces = {}
        for f in np.flatnonzero(ok):
            for v in ta[f]: faces.setdefault(v, []).append(f)
        for v in mov:
            u = d[v] / np.linalg.norm(d[v])
            if v not in faces or any(abs(n[f] @ u) > 0.2 for f in faces[v]): continue
            p = pa[v]
            cand = np.flatnonzero((np.abs(normais @ u) > 0.99) & (np.abs(normais @ p - plano) < 0.0009) & np.all(p >= lo, axis=1) & np.all(p <= hi, axis=1))
            if any(np.abs(donos[c] - d[v]).max() < 1e-4 for c in cand): continue
            parte.v['p'][v] = (p - parte.pivo).astype(np.float32)
            total += 1
    return total


def trata(peca):
    nome = 'ABISMO/' + peca
    _, partes = R.abre(nome)
    antes = posicoes(partes)
    for _ in range(3): print(peca, 'mesmo plano: %d lugares, %d pontos afastados' % R.separa(nome), flush=True)
    cabeca, partes = R.abre(nome)
    print(peca, 'fendas fechadas: %d pontos devolvidos' % devolve(antes, partes), flush=True)
    R.grava(nome, cabeca, partes)
    for _ in range(6):
        lugares, faces = R.forra(nome)
        print(peca, 'avesso: %d lugares, %d faces forradas' % (lugares, faces), flush=True)
        if faces < 20: break


if __name__ == '__main__':
    for peca in [a for a in sys.argv[1:] if a[0] != '-']: trata(peca)
