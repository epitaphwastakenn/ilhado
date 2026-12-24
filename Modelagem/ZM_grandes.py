from ZM_natureza import *
from ZONAS_carros import carcaca, leve, racha
from ZONAS_confere import load


@peca
def carro_queimado(p, rng, modelo='carro', queimado=True, cor='ClothBlue', batida=0.35, tomba=0, falta=((0, 1),), lona=False, detalhe=0.7):
    antes, leve[0] = leve[0], detalhe
    carcaca(p.k, 0, 0, 0, modelo, cor, queimado, batida, tomba, 0.0, falta, 0, rng.randrange(1, 9999), lona)
    leve[0] = antes
    p.tomba()


def limpa(parte, taxa, minimo=0.13, grande=70, tira=None):
    solda, pontos, volta, tris = {}, [], [], []
    for q in parte.points:
        chave = tuple(round(c * 400) for c in q)
        if chave not in solda:
            solda[chave] = len(pontos)
            pontos.append(q.copy())
        volta.append(solda[chave])
    for t in parte.tris:
        r = tuple(volta[i] for i in t)
        if len(set(r)) == 3: tris.append((r, parte.colors[parte.paint[t[0]]]))
    if taxa >= 1: return pontos, tris
    return seca(pontos, tris, taxa, minimo, grande, tira)


def seca(pontos, tris, taxa, minimo, grande, tira=None):
    pai = list(range(len(pontos)))

    def raiz(i):
        while pai[i] != i:
            pai[i] = pai[pai[i]]
            i = pai[i]
        return i
    for t, _ in tris:
        for i in t[1:]: pai[raiz(i)] = raiz(t[0])
    grupos = {}
    for t, c in tris: grupos.setdefault(raiz(t[0]), []).append((t, c))
    saidaP, saidaT = [], []
    for ts in grupos.values():
        ids = sorted({i for t, _ in ts for i in t})
        novo = {i: n for n, i in enumerate(ids)}
        pts = [pontos[i] for i in ids]
        lado = max(max(q[k] for q in pts) - min(q[k] for q in pts) for k in range(3))
        if lado < minimo or tira and tira([min(q[k] for q in pts) for k in range(3)], [max(q[k] for q in pts) for k in range(3)]): continue
        ts = [(tuple(novo[i] for i in t), c) for t, c in ts]
        if len(ts) > grande:
            borda, dono = set(), {}
            for t, c in ts:
                for x, y in zip(t, t[1:] + t[:1]):
                    e = (min(x, y), max(x, y))
                    if dono.setdefault(e, c) != c: borda |= set(e)
            mesh = bpy.data.meshes.new('seca')
            mesh.from_pydata(pts, [], [t for t, _ in ts])
            nomes = sorted({c for _, c in ts})
            for n in nomes: mesh.materials.append(bpy.data.materials.get('x' + n) or bpy.data.materials.new('x' + n))
            for f, (_, c) in zip(mesh.polygons, ts): f.material_index = nomes.index(c)
            obj = bpy.data.objects.new('seca', mesh)
            bpy.context.scene.collection.objects.link(obj)
            solto = obj.vertex_groups.new(name='solto')
            solto.add([i for i in range(len(pts)) if i not in borda], 1.0, 'REPLACE')
            d = obj.modifiers.new('d', 'DECIMATE')
            d.ratio, d.vertex_group, d.vertex_group_factor = taxa, 'solto', 4.0
            feito = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
            feito.calc_loop_triangles()
            pts, ts = [v.co.copy() for v in feito.vertices], [(tuple(t.vertices), nomes[t.material_index]) for t in feito.loop_triangles]
            bpy.data.objects.remove(obj, do_unlink=True)
            bpy.data.meshes.remove(mesh)
        base_ = len(saidaP)
        saidaP += pts
        saidaT += [(tuple(i + base_ for i in t), c) for t, c in ts]
    return saidaP, saidaT


naves = {}


def nave(modelo):
    if modelo not in naves: naves[modelo] = {q.name: q for q in load(modelo) if q.tris}
    return naves[modelo]


@peca
def helicoptero_caido(p, rng, cor='ClothOlive', queimado=False, tomba=16, detalhe=1.0, cauda=26):
    partes = nave('AR/heli_militar')
    quebra = -3.1
    amassa = lambda q, forca: q + Vector((noise.noise(q * 1.3 + Vector((3, 0, 0))), noise.noise(q * 1.3 + Vector((0, 7, 0))), noise.noise(q * 1.3 + Vector((0, 0, 11))))) * forca
    dobra_ = math.radians(cauda)
    giro = turn(0, rng.uniform(-3, 3), tomba)
    afunda = 0.93

    def lugar(q, solta=0.0):
        q = Vector(q)
        t = step(quebra + 0.25, quebra - 0.35, q.z)
        q = amassa(q, 0.05 + 0.08 * step(1.6, 0.6, q.y) + 0.12 * step(2.4, 3.8, q.z))
        if t > 0:
            a = Vector((q.x, q.y - 2.2, q.z - quebra))
            c, s = math.cos(dobra_ * t), math.sin(dobra_ * t)
            a = Vector((a.x * c + a.z * s, a.y, -a.x * s + a.z * c))
            d = math.radians(15) * t
            a = Vector((a.x, a.y * math.cos(d) + a.z * math.sin(d), -a.y * math.sin(d) + a.z * math.cos(d)))
            q = Vector((a.x, a.y + 2.2 - 0.22 * t, a.z + quebra))
        q = giro @ q
        q.y -= afunda
        if q.y < 0.022: q.y = 0.022 + 0.012 * abs(noise.noise(q * 3))
        return q

    def poe(nome, taxa, em='k', troca=None, fica=None, mexe=lugar, minimo=0.13, grande=70, tira=None):
        pontos, tris = limpa(partes[nome], taxa * detalhe if taxa < 1 else 1, minimo, grande, tira)
        if nome == 'Corpo' or queimado: pontos, tris = racha(pontos, tris, mancha, (0.0,) if queimado else (0.4,))
        em = p.camada(em)
        feitos = {}
        for t, c in tris:
            meio = sum((pontos[i] for i in t), Vector()) / 3
            if fica and not fica(meio): continue
            for i in t:
                if i not in feitos: feitos[i] = em.bm.verts.new(em.m @ mexe(pontos[i]))
            suja = mancha(meio)
            c = (troca or {}).get(c, c)
            if queimado and c not in ('Black', 'Glass'): c = 'Soot' if suja < 0.0 else 'Rust'
            elif c == cor and suja > 0.4: c = 'Rust'
            vs = [feitos[i] for i in t]
            if len({v.co.to_tuple(4) for v in vs}) < 3: continue
            try: f = em.bm.faces.new(vs)
            except ValueError: continue
            f.material_index = em.slot(c)
            f[em.liso] = 0
    mancha = lambda q: noise.noise(Vector(q) * 1.05 + Vector((5, 0, 2)))
    pinta = {'ClothOlive': cor, 'Flash': 'EyeWhite'}
    poe('Corpo', 0.3, troca=pinta, minimo=0.05, grande=300, tira=lambda lo, hi: lo[1] < 0.95 and (abs(lo[0] + hi[0]) > 0.7 or hi[2] < -3) and hi[2] - lo[2] < 2.5)
    poe('Interior', 0.25, fica=lambda q: q.y < 2.7)
    poe('Torre', 1, troca=pinta)
    poe('Cano', 0.6)
    poe('Vidro', 0.5, 'v', fica=lambda q: noise.noise(q * 1.4 + Vector((9, 1, 0))) < 0.12)
    poe('Rotor', 0.7)
    poe('RotorCauda', 0.6)
    eixo = Vector((0.02, 3.72, -0.55))
    pontos, tris = limpa(partes['Pa'], 1)
    for k in range(4):
        a = math.radians(90 * k + 32)
        quebrada = k in (1, 2)
        limite = (1.7, 2.6)[k - 1] if quebrada else 9
        cai = (0.05, 0.16, 0.1, 0.075)[k]

        def pa(q):
            z = min(q.z - eixo.z, limite)
            x, y = q.x - eixo.x, q.y - eixo.y
            y -= cai * z * z * 0.34 + (0.1 * z if quebrada else 0)
            v = Vector((x * math.cos(a) + z * math.sin(a), y, -x * math.sin(a) + z * math.cos(a)))
            v = giro @ (eixo + v)
            v.y = max(0.03, v.y - afunda)
            return v
        em = p.k
        feitos = [em.bm.verts.new(em.m @ pa(q)) for q in pontos]
        for t, c in tris:
            vs = [feitos[i] for i in t]
            if len({v.co.to_tuple(4) for v in vs}) < 3 or (vs[1].co - vs[0].co).cross(vs[2].co - vs[0].co).length < 1e-6: continue
            f = em.bm.faces.new(vs)
            f.material_index = em.slot('Rust' if queimado and c != 'White' else c)
    solda = [v for v in p.k.bm.verts if not v.link_faces]
    for v in solda: p.k.bm.verts.remove(v)
    with p.frame(2.6, 0.13, 2.5, 70, 0, 78): roda(p, (0, 0, 0), 0.3, 0.2, lados=14, cor='Soot' if queimado else 'Rubber')
    with p.frame(-2.9, 0.022, 1.6, 50):
        p.aneis([[(sx * 0.15, y, z) for sx, y in ((-1, 0.0), (1, 0.0), (0.4, 0.04), (-1, 0.03))] for z in (-1.1, 1.0)], 'CharLens' if not queimado else 'Soot')
    p.soltos = True
    corpo_ = [(sx * w, y, z) for sx in (-1, 1) for w, y, z in ((0.75, 0.4, -2.9), (0.75, 0.4, 2.2), (0.6, 2.9, -2.4), (0.45, 2.7, 1.6), (0.3, 1.2, 3.6))]
    p.casco([lugar(q) for q in corpo_])
    p.casco([lugar(q) for q in [(sx * 0.3, y, z) for sx in (-1, 1) for y in (1.9, 2.7) for z in (-3.0, -6.4)]])
    p.casco([lugar((sx * 0.12, y, z)) for sx in (-1, 1) for y, z in ((2.2, -6.0), (2.2, -6.7), (3.5, -6.5), (3.5, -6.75))])
    p.ponto('cabine', *lugar((1.3, 0.4, 1.4)))
