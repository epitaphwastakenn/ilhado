from ABISMO_base import *
from mathutils.bvhtree import BVHTree
from collections import deque
import time

passo, degrau, queda, cabeca, corpo = 0.42, 0.5, 1.2, 1.78, 0.3


def arvore(terreno=88.0, cova=None):
    pontos, faces, donos = [], [], []
    for n, solido in enumerate(Kit.solids):
        bm = bmesh.new()
        vs = [bm.verts.new(p) for p in solido]
        out = bmesh.ops.convex_hull(bm, input=vs)
        lixo = {g for g in out['geom_interior'] + out['geom_unused'] if isinstance(g, bmesh.types.BMVert)}
        bmesh.ops.delete(bm, geom=[v for v in lixo if v.is_valid], context='VERTS')
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bmesh.ops.triangulate(bm, faces=bm.faces)
        base = len(pontos)
        bm.verts.index_update()
        pontos += [v.co.copy() for v in bm.verts]
        for f in bm.faces:
            faces.append([base + v.index for v in f.verts])
            donos.append(n)
        bm.free()
    if terreno:
        m, q = 2.0, int(terreno // 2.0)
        grade = {}
        for i in range(-q, q + 1):
            for j in range(-q, q + 1):
                x, z = i * m, j * m
                if math.hypot(x, z) > terreno: continue
                grade[i, j] = len(pontos)
                pontos.append(Vector((x, cova(x, z) if cova else 0.0, z)))
        for (i, j), a in grade.items():
            c, d, e = grade.get((i, j + 1)), grade.get((i + 1, j + 1)), grade.get((i + 1, j))
            if None in (c, d, e): continue
            faces += [[a, c, d], [a, d, e]]
            donos += [-1, -1]
    return BVHTree.FromPolygons(pontos, faces), donos


class Andador:
    def __init__(self, tree, topo=90.0):
        self.tree, self.topo, self.colunas = tree, topo, {}

    def pisos(self, i, j):
        chave = (i, j)
        if chave in self.colunas: return self.colunas[chave]
        x, z = i * passo, j * passo
        lista, y = [], self.topo
        for _ in range(60):
            hit = self.tree.ray_cast(Vector((x, y, z)), Vector((0, -1, 0)), y + 20)
            if hit[0] is None: break
            lista.append((hit[0].y, hit[1].y))
            y = hit[0].y - 0.02
        saida = []
        for n, (h, ny) in enumerate(lista):
            if ny < 0.62: continue
            acima = self.tree.ray_cast(Vector((x, h + 0.05, z)), Vector((0, 1, 0)), cabeca + 0.3)
            if acima[0] is not None and acima[0].y - h < cabeca: continue
            if self.dentro(x, h + 0.4, z): continue
            saida.append(h)
        self.colunas[chave] = saida
        return saida

    def dentro(self, x, y, z):
        hit = self.tree.ray_cast(Vector((x, y, z)), Vector((0.031, 1, 0.017)).normalized(), 60)
        return hit[0] is not None and hit[1].dot(Vector((0.031, 1, 0.017))) > 0 and self.par(x, y, z)

    def par(self, x, y, z):
        d = Vector((0.9, 0.05, 0.42)).normalized()
        hit = self.tree.ray_cast(Vector((x, y, z)), d, 60)
        return hit[0] is not None and hit[1].dot(d) > 0

    def livre(self, a, b):
        for alto in (0.55, 1.25):
            p, q = Vector((a[0], a[1] + alto, a[2])), Vector((b[0], b[1] + alto, b[2]))
            d = q - p
            L = d.length
            if L < 1e-4: continue
            if self.tree.ray_cast(p, d / L, L + corpo * 0.6)[0] is not None: return False
        return True

    def espalha(self, inicio):
        i0, j0 = round(inicio[0] / passo), round(inicio[2] / passo)
        ini = min(self.pisos(i0, j0), key=lambda h: abs(h - inicio[1]))
        vistos = {(i0, j0, round(ini, 2)): None}
        fila = deque([(i0, j0, ini)])
        while fila:
            i, j, h = fila.popleft()
            for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                for alvo in self.pisos(i + di, j + dj):
                    if alvo - h > degrau or h - alvo > queda: continue
                    chave = (i + di, j + dj, round(alvo, 2))
                    if chave in vistos: continue
                    if not self.livre((i * passo, h, j * passo), ((i + di) * passo, alvo, (j + dj) * passo)): continue
                    vistos[chave] = (i, j, round(h, 2))
                    fila.append((i + di, j + dj, alvo))
        return vistos


def rastro(vistos, x, z, y0=-9, y1=99, cada=6):
    alvos = [k for k in vistos if abs(k[0] * passo - x) < 1.0 and abs(k[1] * passo - z) < 1.0 and y0 <= k[2] <= y1]
    if not alvos: return print('RASTRO: ninguem chega em', x, z)
    k, linha = alvos[0], []
    while k:
        linha.append(k)
        k = vistos[k]
    print('RASTRO ate', x, z, ':', ' <- '.join('(%.1f %.1f %.1f)' % (q[0] * passo, q[2], q[1] * passo) for q in linha[::cada]))


def confere(inicio, cova=None, terreno=88.0, mostra=True, fora=()):
    t = time.time()
    tree, donos = arvore(terreno, cova)
    a = Andador(tree)
    vistos = a.espalha(inicio)
    mapa = {}
    for i, j, h in vistos: mapa.setdefault((i, j), []).append(h)

    def chega(x, y, z, raio, alcance=1.35):
        n = int(raio / passo) + 1
        i0, j0 = round(x / passo), round(z / passo)
        melhor = None
        for i in range(i0 - n, i0 + n + 1):
            for j in range(j0 - n, j0 + n + 1):
                for h in mapa.get((i, j), ()):
                    if abs(h - y) > alcance: continue
                    d = math.hypot(i * passo - x, j * passo - z)
                    if d <= raio and (melhor is None or d < melhor): melhor = d
        return melhor
    ruins = {}
    for o in bpy.data.objects:
        if o.type != 'EMPTY': continue
        c = o.name.split(';')
        if c[0] not in ('posto', 'caixa', 'saque', 'papel', 'folha', 'vendedor'): continue
        p = Vector((-o.location.x, o.location.z, -o.location.y))
        d = chega(p.x, p.y, p.z, 0.75 if c[0] == 'posto' else 1.7, 2.0 if c[0] == 'papel' and float(c[3]) > 0.5 else 1.35)
        if d is None: ruins.setdefault(c[0], []).append((c[1], round(p.x, 1), round(p.y, 1), round(p.z, 1)))
        if c[0] == 'posto' and a.dentro(p.x, p.y + 0.9, p.z): ruins.setdefault('posto dentro de solido', []).append((c[1], round(p.x, 1), round(p.y, 1), round(p.z, 1)))
        if c[0] in ('posto', 'caixa', 'saque'):
            hit = tree.ray_cast(Vector((p.x, p.y + 0.35, p.z)), Vector((0, -1, 0)), 3.0)
            if hit[0] is None or abs(hit[0].y - p.y) > 0.3: ruins.setdefault('fora do chao', []).append((c[0], c[1], round(p.x, 1), round(p.y, 1), round(p.z, 1), 'chao', None if hit[0] is None else round(hit[0].y, 2)))
    if mostra:
        print('ANDOU: %d celulas (%.0f m2), %.1f s' % (len(vistos), len(vistos) * passo * passo, time.time() - t))
        faixas = {}
        for _, _, h in vistos: faixas[round(h / 3) * 3] = faixas.get(round(h / 3) * 3, 0) + 1
        print('POR ALTURA', {k: round(v * passo * passo) for k, v in sorted(faixas.items())})
        for k, v in ruins.items():
            print('SEM ACESSO' if k in ('posto', 'caixa', 'saque', 'papel', 'folha', 'vendedor') else 'PROBLEMA', k, len(v))
            for q in v[:40]: print('   ', q)
    return a, vistos, ruins


def rota(vistos, alvo_, cada=3):
    x, y, z = alvo_
    perto = [(math.hypot(k[0] * passo - x, k[1] * passo - z) + abs(k[2] - y) * 2, k) for k in vistos if abs(k[2] - y) < 1.2 and abs(k[0] * passo - x) < 3 and abs(k[1] * passo - z) < 3]
    if not perto: return None
    k, linha = min(perto)[1], []
    while k:
        linha.append((round(k[0] * passo, 2), k[2], round(k[1] * passo, 2)))
        k = vistos[k]
    linha.reverse()
    return linha[::cada] + ([linha[-1]] if (len(linha) - 1) % cada else [])


def grava_rotas(vistos, alvos, caminho):
    with open(caminho, 'w', encoding='utf8') as f:
        for nome, p in alvos.items():
            r = rota(vistos, p)
            if r is None: print('SEM ROTA', nome, p)
            else: f.write(nome + ';' + ';'.join('%.2f;%.2f;%.2f' % q for q in r) + '\n')


def desenha_mapa(vistos, caminho, escala=4, faixa=None):
    import struct as st, zlib
    cel = [(i, j, h) for i, j, h in vistos if faixa is None or faixa[0] <= h <= faixa[1]]
    if not cel: return
    i0, i1, j0, j1 = min(c[0] for c in cel), max(c[0] for c in cel), min(c[1] for c in cel), max(c[1] for c in cel)
    w, h_ = (i1 - i0 + 1) * escala, (j1 - j0 + 1) * escala
    img = bytearray(b'\x18\x20\x28' * (w * h_))
    alto = max(c[2] for c in cel) + 0.01
    for i, j, h in sorted(cel, key=lambda c: c[2]):
        t = max(0, min(1, h / alto))
        cor = (int(60 + 190 * t), int(110 + 100 * (1 - abs(t - 0.5) * 2)), int(220 - 180 * t))
        for a in range(escala):
            for b in range(escala):
                o = ((j1 - j) * escala + b) * w + (i - i0) * escala + a
                img[o * 3:o * 3 + 3] = bytes(cor)
    bruto = b''.join(b'\0' + bytes(img[y * w * 3:(y + 1) * w * 3]) for y in range(h_))
    bloco_ = lambda t, d: st.pack('>I', len(d)) + t + d + st.pack('>I', zlib.crc32(t + d) & 0xffffffff)
    open(caminho, 'wb').write(b'\x89PNG\r\n\x1a\n' + bloco_(b'IHDR', st.pack('>IIBBBBB', w, h_, 8, 2, 0, 0, 0)) + bloco_(b'IDAT', zlib.compress(bruto)) + bloco_(b'IEND', b''))
