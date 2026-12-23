import sys, math, importlib, bmesh
from mathutils import Vector
import DEADZONE_base as alicerce
import ZONAS_kit as kit

estrutura = {'parede', 'casa', 'laje', 'escada', 'escada_ate', 'escada_u', 'grade', 'telhado', 'parapeito', 'container_sala', 'barraca', 'pilar', 'terra', 'cobertura'}
meio = {'solid', 'registra', 'box', 'bloco', 'tube', 'path', 'blob', 'stand', 'frame', '<lambda>', '<listcomp>', 'rock', 'lathe', 'acende'}
vaos, moveis, paredes = [], [], []
parede_antiga, solido_antigo = kit.parede, alicerce.Kit.solid


def parede(k, a, b, h, t=0.22, furos=(), y0=0.0, *resto, **mais):
    d = Vector((b[0] - a[0], 0, b[1] - a[1]))
    yaw = math.degrees(math.atan2(d.x, d.z)) - 90
    with k.frame(a[0], y0, a[1], yaw):
        for c, w, lo, hi, *r in furos: vaos.append((k.m.copy(), c, w, lo, hi, t, r[0] if r else 'porta'))
    return parede_antiga(k, a, b, h, t, furos, y0, *resto, **mais)


def registra(self, matrix, points):
    solido_antigo(self, matrix, points)
    quadro = sys._getframe(1)
    nome = ''
    while quadro and quadro.f_code.co_name in meio: quadro = quadro.f_back
    if quadro: nome = quadro.f_code.co_name + ':%d' % quadro.f_lineno
    (paredes if nome.split(':')[0] in estrutura else moveis).append((nome, [matrix @ Vector(p) for p in points]))


def planos(points):
    bm = bmesh.new()
    vs = [bm.verts.new(p) for p in points]
    bmesh.ops.convex_hull(bm, input=vs)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    out = [(f.normal.copy(), f.calc_center_median()) for f in bm.faces if f.calc_area() > 1e-6]
    bm.free()
    return out


def caixa(points): return [min(p[i] for p in points) for i in range(3)], [max(p[i] for p in points) for i in range(3)]


def confere(nome):
    linhas = []
    for m, c, w, lo, hi, t, tipo in vaos:
        inv = m.inverted()
        porta = tipo in ('porta', 'vao', 'portao')
        for dono, points in paredes:
            if not dono.startswith(('parede', 'escada')): continue
            a, b = caixa([inv @ p for p in points])
            fora = max(b[2] - t / 2, -t / 2 - a[2])
            x = min(b[0], c + w / 2 - 0.04) - max(a[0], c - w / 2 + 0.04)
            y = min(b[1], hi) - max(a[1], lo + (0.35 if porta else 0.1))
            if fora < 0.5 or x < 0.04 or y < 0.3 or a[2] > t / 2 + 0.3 or b[2] < -t / 2 - 0.3 or x > w * 0.9 and dono.startswith('escada'): continue
            p = m @ Vector((c, lo, 0))
            linhas.append('PAREDE NO VAO %s %s em (%.1f %.1f %.1f) por %s: %.2f m de %.2f' % (nome, tipo, p.x, p.y, p.z, dono, x, w))
        for lado in (-1, 1):
            coberto = {}
            for dono, points in moveis:
                q = [inv @ p for p in points]
                a, b = caixa(q)
                z0, z1 = (a[2], b[2]) if lado > 0 else (-b[2], -a[2])
                if z1 < t / 2 - 0.05 or z0 > t / 2 + (0.6 if porta else 0.45): continue
                x = min(b[0], c + w / 2) - max(a[0], c - w / 2)
                y = min(b[1], hi) - max(a[1], lo + (0.35 if porta else 0.12))
                if x <= 0 or y <= 0: continue
                coberto[dono] = coberto.get(dono, 0) + x * y / (w * (hi - lo))
            for dono, parte in coberto.items():
                if parte > (0.2 if porta else 0.4):
                    p = m @ Vector((c, lo, 0))
                    linhas.append('VAO TAPADO %s %s em (%.1f %.1f %.1f) por %s: %d%%' % (nome, tipo, p.x, p.y, p.z, dono, parte * 100))
    todos = [(d, p, planos(p), caixa(p), True) for d, p in moveis] + [(d, p, planos(p), caixa(p), False) for d, p in paredes]
    vistos = set()
    for i, (dono, points, _, (a, b), movel) in enumerate(todos):
        if not movel: continue
        centro = sum(points, Vector()) / len(points)
        amostra = [centro + (p - centro) * f for p in points for f in (0.35, 0.6, 0.85)] + [centro + ((p + q) / 2 - centro) * 0.85 for p in points for q in points if p is not q]
        for j, (outro, _, lados, (c, d), tambem) in enumerate(todos):
            if i == j or outro == dono or any(b[n] < c[n] + 0.05 or a[n] > d[n] - 0.05 for n in range(3)): continue
            dentro = sum(all((p - o).dot(n) < -0.03 for n, o in lados) for p in amostra) / len(amostra)
            chave = tuple(sorted((dono, outro))) + (round(centro.x), round(centro.z))
            if dentro < 0.12 or chave in vistos: continue
            vistos.add(chave)
            linhas.append('ATRAVESSA %s %s em (%.1f %.1f %.1f) entra %d%% em %s' % (nome, dono, centro.x, centro.y, centro.z, dentro * 100, outro))
    return linhas


kit.parede = parede
alicerce.Kit.solid = registra
if __name__ == '__main__':
    comum = importlib.import_module('ZONAS_comum')
    comum.parede = parede
    fecha = kit.export
    kit.export = lambda *a, **b: None
    for item in kit.args():
        tema, qual = item.split('_', 1)
        modulo = comum if qual == 'portaria' else importlib.import_module('ZONAS_' + tema)
        modulo.parede = parede
        vaos.clear(), moveis.clear(), paredes.clear()
        (comum.portaria(tema) if qual == 'portaria' else getattr(modulo, qual)())
        print('== %s: %d vaos, %d moveis' % (item, len(vaos), len(moveis)))
        for linha in confere(item): print(linha)
