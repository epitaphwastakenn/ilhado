import json
from ZONAS_confere import *

nome = 'DEADZONE/ilha'
ground = relevo(nome)
plano = json.load(open(os.path.join(root, 'shots', 'blender', 'planta.json'), encoding='utf8'))
for turn, shift in ((0, (0, 0)), (27, (1.2, 0.7)), (45, (0.4, 1.9))):
    w = World(nome, ground, 56, turn, shift)
    livres = {'azul', 'amarelo', 'umbral'}
    for rotulo, body in (('gente', slim), ('grande', wide)):
        celas = list(w.flood([(0, 40)], body).values())
        print('(%d) %s %d pontos' % (turn, rotulo, len(celas)))
        falta = []
        for sala, s in plano['salas'].items():
            a, b, c, d, e, f = s['caixa']
            n = sum(1 for x, y, z in celas if a < x < b and e < z < f and c - 0.6 < y < d - 1)
            if n < (b - a) * (f - e) * 8.1 * 0.25: falta.append('%s %d%%' % (sala, 100 * n / ((b - a) * (f - e) * 8.1)))
        print('   POUCO:', ', '.join(falta))
        if body is slim: w.cells = celas
    chao = BVHTree.FromPolygons(*ground_mesh(ground, 70, 2.5, turn, shift))
    for sala, s in plano['salas'].items():
        a, b, c, d, e, f = s['caixa']
        pior = 0
        for i in range(25):
            for j in range(25):
                hit = chao.ray_cast(Vector((a + (b - a) * i / 24, 30, e + (f - e) * j / 24)), Vector((0, -1, 0)), 60)
                if hit[0] is not None and c < hit[0].y < d + 0.3 and hit[0].y > c: pior = max(pior, hit[0].y - c)
        if pior > 0: print('   TERRA EM', sala, '%.2f' % pior)
    if turn == 0:
        for l in w.reach_report([(0, 40)]): print(l)
        for l in w.backs(1200, 110): print(l)
        if 'solto' in sys.argv:
            for l in w.floating(): print(l)
