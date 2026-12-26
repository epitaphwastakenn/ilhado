from CIDADELA_planta import *
import CIDADELA_muralha, CIDADELA_salao, CIDADELA_saber, CIDADELA_aposentos, CIDADELA_torre, CIDADELA_alto, CIDADELA_capela, CIDADELA_patio, CIDADELA_mapa, time

partes = {'muralha': CIDADELA_muralha.muralha, 'salao': CIDADELA_salao.salao, 'saber': CIDADELA_saber.saber, 'aposentos': CIDADELA_aposentos.aposentos_, 'torre': CIDADELA_torre.torre_, 'alto': CIDADELA_alto.alto_, 'capela': CIDADELA_capela.capela_, 'patio': CIDADELA_patio.patio_}
vistas = {
    'lago': ((-60, -60, 300), (0, 22, 0), 40), 'ilhota': ((0, -78, 440), (0, 26, 0), 62), 'ar': ((-120, 95, 150), (0, 16, 0), 30), 'ar2': ((130, 80, 120), (0, 16, 0), 30), 'tras': ((90, 90, -150), (0, 16, 0), 30),
    'portao': ((4, 1.7, 96), (0, 12, 60), 22), 'patio': ((-6, 1.7, 56), (3, 18, 10), 18), 'topo': ((0, 260, 0.1), (0, 0, 0), 46), 'vila': ((-260, -30, 60), (0, 22, 0), 50), 'geodo': ((250, -20, 190), (0, 22, 0), 50), 'cruzeiro': ((-30, 62, 70), (4, 34, -14), 30), 'dentro': ((34, 40, 58), (-6, 18, -12), 24)}
for modulo in (CIDADELA_muralha, CIDADELA_salao, CIDADELA_saber, CIDADELA_aposentos, CIDADELA_torre, CIDADELA_alto, CIDADELA_capela, CIDADELA_patio): vistas.update(getattr(modulo, 'vistas', {}))


def chao_real():
    me = bpy.data.meshes.new('chaofoto')
    bm = bmesh.new()
    n, rng = 72, random.Random(4)
    jit = [rng.uniform(-6, 6) for _ in range(n)]
    cova = lambda x, z: -5.2 * (1 - block(x, z, 0, 73.6, 17, 2.6, 2.4)) if abs(z - 73.6) < 6 and abs(x) < 21 else 0.0
    grade = {}
    passo = 2.0
    m = 44
    for i in range(-m, m + 1):
        for j in range(-m, m + 1):
            x, z = i * passo, j * passo
            if math.hypot(x, z) <= 88: grade[i, j] = bm.verts.new(flip @ Vector((x, cova(x, z) - 0.02, z)))
    for (i, j), v in grade.items():
        q = [grade.get(p) for p in ((i, j), (i, j + 1), (i + 1, j + 1), (i + 1, j))]
        if all(q): bm.faces.new(q[::-1])
    aneis = [[bm.verts.new(flip @ Vector((math.sin(math.tau * i / n) * (r + jit[i] * f), y + jit[(i * 7) % n] * f * .3, math.cos(math.tau * i / n) * (r + jit[i] * f)))) for i in range(n)] for r, y, f in ((85.5, -0.05, 0), (92, -0.6, 0.5), (97, -9, 1), (101, -34, 1), (108, -60, 1), (140, -90, 1), (520, -92, 0))]
    for a, c in zip(aneis, aneis[1:]):
        for i in range(n): bm.faces.new((a[i], c[i], c[(i + 1) % n], a[(i + 1) % n])[::-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:
        if f.normal.z < 0: f.normal_flip()
    bm.to_mesh(me)
    bm.free()
    me.materials.append(swatch('CavernRock'))
    o = bpy.data.objects.new('chaofoto', me)
    bpy.context.scene.collection.objects.link(o)


def conta(limite=60):
    total, linhas = 0, []
    for b in blocos.values():
        t = {tag: sum(len(f.verts) - 2 for f in k.bm.faces) for tag, k in b.kits.items() if tag != 'pv'}
        total += sum(t.values())
        linhas.append((sum(t.values()), b.nome, t))
    for q in sorted(linhas, reverse=True)[:limite]: print('%6d %s %s' % q)
    soma = lambda tags: sum(sum(len(f.verts) - 2 for f in b.kits[t].bm.faces) for b in blocos.values() for t in tags if t in b.kits)
    print('TOTAL', total, 'casca', soma('k'), 'brilho', soma('g'), 'detalhe', soma('d'), 'moveis', soma(('m', 'mg', 'mv', 'mc')), 'solidos', len(Kit.solids), 'pontos', Kit.count)


def grava_vistas():
    with open(os.path.join(root, 'shots', 'vistas.txt'), 'w', encoding='utf8') as f:
        for nome, (olho, alvo_, lente) in vistas.items(): f.write(';'.join([nome] + ['%.2f' % v for v in (*olho, *alvo_)] + ['%.1f' % (2 * math.degrees(math.atan(18 / lente * 9 / 16)))]) + '\n')


def massas(sem=()):
    b = bloco('massas')
    paredes(b, podio, 0, alto, 1.0, (), fora='forte', dentro='liso', cunhal=1.2)
    talude(b, desloca(podio, 0.5), 0, 3.2, 1.3)
    laje_pol(b, podio, alto, 0.5, 'CastleStoneDark')
    if 'salao' not in sem: pass
    for q in (biblioteca, aposentos):
        paredes(b, ret(*q), alto, 13, 0.8, (), fora='paredao')
        telhado(b, q[0] - .3, q[1] + .3, q[2] - .3, q[3] + .3, 22, 10, 'x', oitoes='paredao')
    torre(b, mirante[0], mirante[1], mirante[2], alto, 41, 0.9, topo='ameias', fora='paredao')
    m = menagem
    paredes(b, ret(m[0] - m[2], m[0] + m[2], m[1] - m[2], m[1] + m[2]), alto, n6 - alto, 1.4, (), cunhal=1.3, fora='paredao')
    ameias(b, ret(m[0] - m[2] - .7, m[0] + m[2] + .7, m[1] - m[2] - .7, m[1] + m[2] + .7), n6, 0.4)
    torre(b, m[0] + m[2], m[1] + m[2], 2.9, alto, 58, 0.6, 8, topo='cone', h_telhado=13, bandeira='CastleBanner', fora='paredao')
    c = capela
    paredes(b, ret(*c), 0, 11, 0.8, (), fora='paredao')
    telhado(b, c[0] - .3, c[1] + .3, c[2] - .3, c[3] + .3, 11, 9, 'x', oitoes='paredao')
    paredes(b, ret(23, 28.4, 38, 43.4), 0, 30, 0.8, (), cunhal=0.8, fora='paredao')
    piramide(b, 23, 28.4, 38, 43.4, 30, 15)
    for q in (quartel, estabulo):
        paredes(b, ret(*q), 0, 7, 0.6, (), fora='paredao')
        telhado(b, *q, 7, 5.5, 'z', oitoes='paredao')
    escada_ate(b, 0, 14.6, 180, 0, alto, 10, piso=0.34, espelho=0.18, guarda=('muro', 'muro'))


if __name__ == '__main__':
    t = time.time()
    pedidos = args()
    comeca()
    if 'perfil' in pedidos:
        import ABISMO_perfil
        ABISMO_perfil.liga()
    quais = [a for a in pedidos if a in partes] or list(partes)
    for q in quais: partes[q]()
    CIDADELA_mapa.mapa()
    CIDADELA_mapa.mostras(vistas)
    if 'massas' in pedidos: massas(quais)
    conta(0 if 'perfil' in pedidos else 60)
    if 'perfil' in pedidos:
        ABISMO_perfil.mostra()
        raise SystemExit
    if 'orcamento' in pedidos:
        import ABISMO_orcamento
        ABISMO_orcamento.mostra(vistas)
        raise SystemExit
    if 'anda' in pedidos:
        import ABISMO_anda
        cova = lambda x, z: min(-5.2 * (1 - block(x, z, 0, 73.6, 17, 2.6, 2.4)), *[-4.6 * (1 - block(x, z, s * 20, 73.6, 1.6, 1.4, 9.5)) for s in (-1, 1)])
        a, vistos, ruins = ABISMO_anda.confere((0, 0, 84), cova, 95.0)
        for q in ((0, -45, -1, 4), (6, 0, -1, 4), (0, 0, 9, 10)): ABISMO_anda.rastro(vistos, *q)
        for nome, qx, qz, raio in (('observatorio', 38.5, -29, 5), ('menagem', -14, -35.5, 3), ('sineiro', 25.8, 40.5, 2.2), ('cupula', 0, -22.3, 8), ('passeio', 8.6, -10, 2)):
            hs = {}
            for i, j, h in vistos:
                if math.hypot(i * ABISMO_anda.passo - qx, j * ABISMO_anda.passo - qz) < raio: hs[round(h)] = hs.get(round(h), 0) + 1
            print('ALTURAS', nome, sorted(hs.items()))
        ABISMO_anda.grava_rotas(vistos, {'farol': (-22, 47.1, -38), 'mirante': (38, 34.4, -29), 'sino': (24.4, 23.6, 42), 'cupula': (-4, 36, -26), 'tumba': (21.0, 0.3, -12), 'gabinete': (-22, 15.8, -21), 'adega': (-40, 0.3, -26), 'sotao': (-30, 22, -15), 'torre_fundo': (-52, 13.8, -60), 'biblioteca': (24, 15.8, -25)}, os.path.join(root, 'shots', 'rotas.txt'))
        for nome, faixa in (('0', (-6, 4)), ('1', (4.1, 11.5)), ('2', (11.6, 18.5)), ('3', (18.6, 60))): ABISMO_anda.desenha_mapa(vistos, os.path.join(shots, 'cidadela', 'anda_%s.png' % nome), 3, faixa)
        raise SystemExit
    grava_vistas()
    fecha('cidadela', exporta='exporta' in pedidos, remata=True)
    print('MONTOU em %.1f s' % (time.time() - t))
    fotos = [a for a in pedidos if a in vistas] + [v for a in pedidos if a.endswith('_*') for v in vistas if v.startswith(a[:-1])]
    if fotos:
        acende_materiais()
        chao_real()
        if 'claro' in pedidos or 'escuro' not in pedidos:
            ambiente('estudio')
            for v in fotos: foto('cidadela/%s' % v, *vistas[v])
        if 'escuro' in pedidos:
            ambiente('caverna', 0.0016)
            for v in fotos: foto('cidadela/%s_escuro' % v, *vistas[v])
