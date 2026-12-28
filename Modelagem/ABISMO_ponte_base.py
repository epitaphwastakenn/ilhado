from ABISMO_castelos import *
for nome in ('sala', 'nobre'): estilos[nome] = dict(estilos[nome], relevo=0.0, tinta=0.0)
for nome in ('reboco', 'reboco_creme'): estilos[nome] = dict(estilos[nome], relevo=0.0, tinta=0.0)
ruina_quebrada[0] = True

fundo, aba, meia = -42.0, 26.0, 6.2
galeria, teto_galeria = -3.3, -0.5
torre_x, torre_z = 7.6, 7.0
rocha_grande = dict(estilo('fundacao'), base='CastleStoneDark', tons=('StoneBlockDark', 'CastleStoneDark', 'RockMid'), raros=('ConcreteDark', 'SlateRock'), fiada=1.25, pedra=(1.7, 3.6), tinta=0.22, relevo=0.2, alto=0.14)
pedra_ponte = dict(estilo('castelo'), fiada=0.9, pedra=(1.1, 2.5), tinta=0.28, relevo=0.24, alto=0.09)
poco_dentro = dict(estilo('cripta'), base='CastleStoneDark', tons=('StoneBlockDark', 'ConcreteDark', 'RockMid'), raros=('CavernRockLight', 'SlateRock'), fiada=1.1, pedra=(1.5, 3.2), tinta=0.24, relevo=0.05)


def meia_largura(w, alto, y):
    curva = curva_arco('ogiva', w, alto, 16)
    if y <= 0: return w / 2
    if y >= alto: return 0.0
    for (a, p), (c, q) in zip(curva, curva[1:]):
        if p <= y <= q: return -(a + (c - a) * (y - p) / max(1e-6, q - p))
    return 0.0


def aduelas_grandes(k, w, alto, mola, z, larg, sai, passo, cores, rng, chave='CastleStoneLight'):
    fino = curva_arco('ogiva', w, alto, 40)
    comp = [0.0]
    for p, q in zip(fino, fino[1:]): comp.append(comp[-1] + math.dist(p, q))
    n = round(comp[-1] / passo) | 1

    def em(d):
        for i in range(len(fino) - 1):
            if comp[i + 1] >= d - 1e-6: return Vector(fino[i]).lerp(Vector(fino[i + 1]), (d - comp[i]) / max(1e-6, comp[i + 1] - comp[i]))
        return Vector(fino[-1])
    centro = Vector((0, -w * 0.1))
    for i in range(n):
        a, c = em(comp[-1] * i / n), em(comp[-1] * (i + 1) / n)
        g = (c - a).normalized() * 0.018
        a, c = a + g, c - g
        meio = i == n // 2
        l = larg * (1.7 if meio else 1.0 if i % 2 else 1.22)
        fa, fc = (a - centro).normalized(), (c - centro).normalized()
        pts = [a, c, c + fc * l, a + fa * l]
        pedra(k, [(p.x, p.y + mola) for p in pts], z, sai * (1.8 if meio else 1.0 if i % 2 else 1.25), 0.05, chave if meio else cores[i % len(cores)])


def vao_pedra(b, z0, z1, mola, apice, topo, e=pedra_ponte, seed=1, larg=meia, nervuras=(-4.4, 0.0, 4.4), anel=1.15, corta=(0.0, 1.0)):
    rng = random.Random(seed)
    zc, w, alto = (z0 + z1) / 2, z1 - z0, apice - mola
    curva = [(zc + u, mola + v) for u, v in curva_arco('ogiva', w, alto, 8)]
    n = len(curva) - 1
    usa = [i for i in range(n) if corta[0] <= (i + 0.5) / n <= corta[1]]
    k = b.k
    for i in usa:
        (za, ya), (zc_, yc) = curva[i], curva[i + 1]
        for s in (-1, 1):
            q = [(s * larg, ya, za), (s * larg, topo, za), (s * larg, topo, zc_), (s * larg, yc, zc_)]
            k.quad(*(q if s > 0 else q[::-1]), e['base'])
        k.quad((-larg, ya, za), (larg, ya, za), (larg, yc, zc_), (-larg, yc, zc_), 'StoneBlockDark')
        b.casco([(s * larg, y, z) for s in (-1, 1) for y, z in ((ya, za), (yc, zc_), (topo, za), (topo, zc_))])
    livres = [curva[i] for i in usa] + [curva[usa[-1] + 1]]
    for x in nervuras: nervura(b, [(x, y - 0.02, z) for z, y in livres], 0.85, 0.5, 'CastleStone', 'k')
    for s in (-1, 1):
        with b.frame(s * larg, 0, zc, 90 * s):
            lado = -s
            if corta == (0.0, 1.0): aduelas_grandes(b.d, w, alto, mola, 0, anel, 0.16, 0.92, ('CastleStoneLight', 'CastleStone'), rng)

            def livre(lo, hi):
                m = meia_largura(w + anel * 2, alto + anel, lo - mola)
                faixas = [(-w / 2, -m), (m, w / 2)] if m > 0.05 else [(-w / 2, w / 2)]
                u0, u1 = sorted((lado * (corta[0] - 0.5) * w, lado * (corta[1] - 0.5) * w))
                return [(max(a, u0), min(c, u1)) for a, c in faixas if min(c, u1) - max(a, u0) > 0.3]
            cantaria(b.d, -w / 2, w / 2, mola, topo, livre, 0, 1, e, rng, seed * 3.7 + s)


def solo(x, z, prof=-fundo, seed=1):
    r, d = math.hypot(x, z), abs(z)
    solto = min(1.0, max(0.0, (r - 64) / 30))
    meia_ = 19.5 + 3 * ruido(x * 0.045 + seed, z * 0.045, 0.3) * 1.6 * solto
    f = min(1.0, max(0.0, (d - meia_) / 6.5))
    f = f * f * (3 - 2 * f)
    leito = 1.15 * (1 - min(1.0, max(0.0, (d - 2.6) / 4.4)))
    y = -prof * (1 - f) + 0.5 * ruido(x * 0.09, z * 0.09, seed) * (1 - f) * solto - leito
    return y + solto * solto * 14 * ruido(x * 0.02, z * 0.02, seed + 3) * f


def chao_garganta(raio=130, passo=2.5, altura=solo, nome='chaofoto', cores=('CavernRock', 'CavernRockDark', 'CavernMossDark', 'CavernRockLight')):
    n = int(raio / passo)
    bm = bmesh.new()
    vs = {(i, j): bm.verts.new(flip @ Vector((i * passo, altura(i * passo, j * passo) - 0.02, j * passo))) for i in range(-n, n + 1) for j in range(-n, n + 1)}
    for i in range(-n, n):
        for j in range(-n, n):
            for tri in (((i, j), (i + 1, j + 1), (i + 1, j)), ((i, j), (i, j + 1), (i + 1, j + 1))):
                f = bm.faces.new([vs[q] for q in tri][::-1])
                f.normal_update()
                g = ruido(i * 0.13, j * 0.13, 5)
                f.material_index = 1 if abs(f.normal.z) < 0.55 else 2 if g > 0.12 else 3 if g < -0.3 else 0
    me = bpy.data.meshes.new(nome)
    bm.to_mesh(me)
    bm.free()
    for c in cores: me.materials.append(swatch(c))
    o = bpy.data.objects.new(nome, me)
    bpy.context.scene.collection.objects.link(o)
    return o
