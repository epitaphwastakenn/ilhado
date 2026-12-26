import os, sys, math


def poste(k, x, z, y=0.0):
    for i in range(18):
        r = 0.018 if i % 5 else 0.03
        k.box((x, y + 0.05 + i * 0.1, z), (r, 0.1, r), 'EyeWhite' if i % 2 else 'HullRed')


def sobras(kits):
    import bmesh
    verts, faces = [], []
    for k in kits:
        if not k.bm.is_valid: continue
        k.bm.verts.index_update()
        base = len(verts)
        verts += [v.co.copy() for v in k.bm.verts]
        for f in k.bm.faces: faces.append(([base + v.index for v in f.verts], k.slots[f.material_index]))
    return verts, faces


def solda(verts, faces, passo=2e-4):
    mapa, novos, troca = {}, [], []
    for v in verts:
        c = tuple(round(q / passo) for q in v)
        if c not in mapa:
            mapa[c] = len(novos)
            novos.append(v)
        troca.append(mapa[c])
    saida = []
    for ids, cor in faces:
        q = []
        for i in ids:
            if not q or troca[i] != q[-1]: q.append(troca[i])
        if len(q) > 1 and q[0] == q[-1]: q.pop()
        if len(q) > 2: saida.append((q, cor, 0))
    return novos, saida


class Falso:
    def __init__(self, verts, faces, soltos=False): self.camadas, self.soltos = {'k': (verts, faces)}, soltos


def brigas(verts, faces, folga=0.0035):
    from mathutils import Vector
    from ZM_molde import cobre
    dono = dict(verts=verts)
    por, achados, vistos = {}, [], set()
    for ids, cor in faces:
        o, n = verts[ids[0]], Vector()
        for a, b in zip(ids[1:], ids[2:]): n += (verts[a] - o).cross(verts[b] - o)
        if n.length < 1e-7: continue
        area = n.length / 2
        n.normalize()
        por.setdefault(tuple(round(c, 1) for c in n), []).append((n, n.dot(o), ids, dono, area, cor))
    for fs in por.values():
        fs.sort(key=lambda f: f[1])
        for i, a in enumerate(fs):
            for b in fs[i + 1:]:
                if b[1] - a[1] > folga: break
                if a[5] == b[5] or a[0].dot(b[0]) < 0.9995: continue
                area = cobre(a, b)
                if area > 0.0003:
                    par = (a[5], b[5], round(a[1], 2))
                    if par in vistos: continue
                    vistos.add(par)
                    q = sum((verts[n] for n in a[2]), Vector()) / len(a[2])
                    achados.append('BRIGA %s/%s a %.1f mm em %s area %.4f' % (a[5], b[5], (b[1] - a[1]) * 1000, tuple(round(c, 2) for c in q), area))
    return achados


def revista(kits, chao=True, soltos=False):
    from ZM_molde import confere
    verts, faces = sobras(kits)
    if not faces: return ['VAZIO']
    achados = brigas(verts, faces)
    vs, fs = solda(verts, faces)
    achados += [a for a in confere(Falso(vs, fs, soltos), chao) if not a.startswith(('briga', 'normal trocada'))]
    return achados
