from ABISMO_lugares import *
import ABISMO_anda

ondes = {'capela': ('vila_capela', (5.25, 10.35)), 'mestre': ('casa_mestre', (7.2, 2.7))}
alvo_ = args()[0]
comeca()
if alvo_ in ondes:
    nome, centro = ondes[alvo_]
    casas[nome]['f'](bloco('casa'), 0)
    inicio = (0.0, 0.0, casas[nome]['d'] + 3.0)
elif alvo_ in lugares:
    nome = alvo_
    v = int(args()[1]) if len(args()) > 1 else 0
    lugares[nome]['f'](v) if nome in variantes else lugares[nome]['f']()
    inicio, centro = (0.0, 0.0, lugares[nome]['raio'] * 0.96), (0, 0)
else:
    v = 0
    nome = alvo_
    casas[nome]['f'](bloco('casa'), 0)
    inicio, centro = (0.0, 0.0, casas[nome]['d'] + 3.0), ((4.4, -0.4) if nome == 'estabulo' else (0, 0))
andar_fino()
a, vistos, ruins = ABISMO_anda.confere(inicio, terreno=30.0)
alturas = {}
for i, j, h in vistos:
    x, z = i * ABISMO_anda.passo, j * ABISMO_anda.passo
    if math.hypot(x - centro[0], z - centro[1]) < 3.4: alturas.setdefault(round(h, 1), []).append((round(x, 1), round(z, 1)))
for h in sorted(alturas): print('NIVEL', h, len(alturas[h]), alturas[h][:7])
if len(args()) > 3:
    x, z = float(args()[-2]), float(args()[-1])
    for i in range(round((x - 1.3) / ABISMO_anda.passo), round((x + 1.3) / ABISMO_anda.passo) + 1): print('COL', round(i * ABISMO_anda.passo, 2), [(round(j * ABISMO_anda.passo, 2), [round(h, 2) for h in a.pisos(i, j)], ['S' if (i, j, round(h, 2)) in vistos else '-' for h in a.pisos(i, j)]) for j in range(round((z - 1.3) / ABISMO_anda.passo), round((z + 1.3) / ABISMO_anda.passo) + 1)])
import os
if os.environ.get('PONTO'):
    for texto in os.environ['PONTO'].split('/'):
        p = Vector([float(q) for q in texto.split(',')])
        print('PONTO', tuple(p))
        for n, s in enumerate(Kit.solids):
            lo, hi = [min(q[i] for q in s) for i in range(3)], [max(q[i] for q in s) for i in range(3)]
            if all(lo[i] - 0.02 <= p[i] <= hi[i] + 0.02 for i in range(3)): print('   SOLIDO', n, [round(q, 2) for q in lo], [round(q, 2) for q in hi], len(s))
if os.environ.get('RAIO'):
    P = ABISMO_anda.passo
    for texto in os.environ['RAIO'].split('/'):
        x, z, y0, y1 = [float(q) for q in texto.split(',')]
        i, j = round(x / P), round(z / P)
        x, z = i * P, j * P
        y = y1
        for _ in range(12):
            hit = a.tree.ray_cast(Vector((x, y, z)), Vector((0, -1, 0)), 40)
            if hit[0] is None or hit[0].y < y0: break
            h, ny = hit[0].y, hit[1].y
            ac = a.tree.ray_cast(Vector((x, h + 0.05, z)), Vector((0, 1, 0)), 2.08)
            print('RAIO', round(x, 2), round(z, 2), 'h', round(h, 2), 'ny', round(ny, 2), 'acima', None if ac[0] is None else round(ac[0].y - h, 2), 'dentro', a.dentro(x, h + 0.4, z), (i, j, round(h, 2)) in vistos)
            y = h - 0.02
if os.environ.get('LIVRE'):
    tree, donos = ABISMO_anda.arvore(30.0, None)
    for texto in os.environ['LIVRE'].split('/'):
        x0, y0, z0, x1, y1, z1 = [float(q) for q in texto.split(',')]
        for alto in (0.55, 1.25):
            p, q = Vector((x0, y0 + alto, z0)), Vector((x1, y1 + alto, z1))
            d = q - p
            hit = tree.ray_cast(p, d.normalized(), d.length + 0.18)
            if hit[0] is None: print('LIVRE', texto, alto, 'ok')
            else:
                s = Kit.solids[donos[hit[2]]]
                print('LIVRE', texto, alto, 'bate', [round(v, 2) for v in hit[0]], 'solido', donos[hit[2]], [round(min(v[i] for v in s), 2) for i in range(3)], [round(max(v[i] for v in s), 2) for i in range(3)])
