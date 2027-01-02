from OFICINA_acervo import *
import ZM_molde

chamas = {}
prontos = {}


def solta(b, molde):
    m = b.mat
    for tag, (verts, faces) in molde.camadas.items():
        kit = getattr(b, {'k': 'm', 'g': 'mg', 'v': 'mv', 'c': 'mc'}[tag])
        bm = kit.bm
        liso = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
        novos = [bm.verts.new(m @ v) for v in verts]
        for ids, cor, l in faces:
            f = bm.faces.new([novos[i] for i in ids])
            f.material_index = kit.slot(cor)
            f[liso], f.smooth = l, bool(l & 1)


def apruma(p, onde, centra):
    camadas = [getattr(p, t).bm for t in 'kgvc']
    pts = [v.co for bm in camadas for v in bm.verts if v.link_faces]
    lo, hi = [min(q[i] for q in pts) for i in range(3)], [max(q[i] for q in pts) for i in range(3)]
    dx = -(lo[0] + hi[0]) / 2 if 'x' in centra else 0.0
    dz = 0.0 if 'z' not in centra else -lo[2] if onde == 'parede' else -(lo[2] + hi[2]) / 2
    dy = 0.0 if 'y' not in centra else -hi[1] if onde == 'teto' else -lo[1]
    for bm in camadas:
        for v in bm.verts: v.co += Vector((dx, dy, dz))
    return dx, dy, dz


def mer(nome, w, d, h, onde='chao', centra='xyz', luz=None, familia='meridiano', variantes=1, **op):
    def guarda(faz):
        def desenha_mer(b, i=0):
            if (nome, i) not in prontos:
                antes = len(Kit.solids)
                p = ZM_molde.Peca()
                faz(p, random.Random(i * 7919 + sum(ord(c) * (q + 3) for q, c in enumerate(nome))), i)
                del Kit.solids[antes:]
                if centra: apruma(p, onde, centra)
                prontos[nome, i] = ZM_molde.Molde(nome, p)
            solta(b, prontos[nome, i])
        if luz: chamas[nome] = luz
        peca(nome, w, d, h, onde=onde, familia=familia, variantes=variantes, **op)(desenha_mer)
        return faz
    return guarda


def velha(p, rng, coloca, x=0, y=0, z=0, yaw=0, **op):
    with p.frame(x, y, z, yaw): coloca.desenha(p, rng, **op)


def relata(nomes):
    for n in nomes:
        erros = confere_peca(n)
        comeca()
        b = bloco('peca')
        desenha(b, n, 0, 0, 0)
        m = medida(b)
        p = acervo[n]
        print('%-20s %.2f %.2f %.2f  medida %.2f %.2f %.2f  tri %d %s' % (n, p.w, p.d, p.h, m[3] - m[0], m[5] - m[2], m[4] - m[1], b.triangulos(), '; '.join(erros[:5])))


def pagina(p, w=0.21, d=0.29, linhas=5, cor='Paper', tinta='StoneDust', titulo=True, esp=0.004, curva=0.006, seed=1, fator=1.0):
    rng = random.Random(seed)
    grosso = min(0.008, d * 0.03) * fator
    m = w * 0.13
    fins = [w / 2 - m - (w - 2 * m) * f for f in (0.6, 0.86)]
    xs = [w / 2, w / 2 - m, fins[0], fins[1], -w / 2 + m, -w / 2]
    faixas = []
    topo = -d / 2 + d * 0.11
    if titulo:
        faixas.append((topo, topo + grosso * 1.25, 0))
        topo += d * 0.12
    passo = (d / 2 - d * 0.11 - topo) / max(1, linhas - 0.4)
    for i in range(linhas): faixas.append((topo + i * passo, topo + i * passo + grosso, 0 if i == linhas - 1 else 2 - (i + seed) % 2))
    zs, pinta = [-d / 2], {}
    for a, b, f in faixas:
        pinta[len(zs)] = f
        zs += [a, b]
    zs.append(d / 2)
    canto = rng.choice((0, 1, 2, 3))
    def alto(x, z):
        u, v = -x / w * 2, z / d * 2
        a, b = (u if canto & 1 else -u), (v if canto & 2 else -v)
        return esp + max(0.0, a + b - 1.1) ** 2 * curva * 1.25
    em = p.k
    g = [[em.vert((x, alto(x, z), z)) for x in xs] for z in zs]
    baixo = [[em.vert((x, 0, z)) for x in (xs[0], xs[-1])] for z in (zs[0], zs[-1])]
    faces = []
    for r in range(len(zs) - 1):
        for c in range(len(xs) - 1):
            f = em.bm.faces.new((g[r][c], g[r + 1][c], g[r + 1][c + 1], g[r][c + 1]))
            f.material_index = em.slot(tinta if r in pinta and 1 <= c <= pinta[r] + 1 else cor)
            faces.append(f)
    lados = [[g[0][i] for i in range(len(xs))] + [baixo[0][1], baixo[0][0]], [g[-1][i] for i in reversed(range(len(xs)))] + [baixo[1][0], baixo[1][1]], [g[i][0] for i in reversed(range(len(zs)))] + [baixo[0][0], baixo[1][0]], [g[i][-1] for i in range(len(zs))] + [baixo[1][1], baixo[0][1]], [baixo[0][0], baixo[0][1], baixo[1][1], baixo[1][0]]]
    for pts in lados:
        faces.append(em.bm.faces.new(pts))
        faces[-1].material_index = em.slot(cor)
    em.closed(faces)
    return zs


def papel(p, x, y, z, giro=0, n=1, cor='Paper', w=0.21, d=0.29, linhas=True):
    with p.frame(x, y, z, giro):
        alto = (n - 1) * 0.004
        if alto > 0.006:
            with p.frame(0.004, 0, 0.003, 2.5): p.bloco(-w / 2, 0, -d / 2, w / 2, alto, d / 2, 'FloorTile')
        else: alto = 0
        with p.frame(0, alto, 0): pagina(p, w, d, 5 if linhas else 0, cor, seed=int(abs(x * 97 + z * 31)) + n)


def prancheta(p, x=0, y=0, z=0, giro=0):
    with p.frame(x, y, z, giro):
        p.prisma([(-0.125, -0.165), (-0.115, -0.175), (0.115, -0.175), (0.125, -0.165), (0.125, 0.165), (0.115, 0.175), (-0.115, 0.175), (-0.125, 0.165)], 'y', 0, 0.01, 'WoodLight')
        with p.frame(0.002, 0.01, 0.014, 0.8): pagina(p, 0.212, 0.297, 6, 'PlasterWhite', seed=3, curva=0.008)
        p.bloco(-0.055, 0.009, -0.17, 0.055, 0.021, -0.128, 'SteelGrayLight', 0.006)
        p.torno([(0.008, -0.045), (0.008, 0.045)], 'SteelGrayDark', 8, (0, 0.024, -0.132), 'x')


def pasta(p, x=0, y=0, z=0, giro=0, cor='KhakiLight', n=1):
    with p.frame(x, y, z, giro):
        for i in range(n):
            c = (cor, 'PlasterPeach', 'PlasterMint', 'ClothKhaki')[i % 4]
            with p.frame(0.006 * ((i * 7) % 3 - 1), i * 0.02, 0.006 * ((i * 5) % 3 - 1), ((i * 11) % 7 - 3) * 1.5):
                p.bloco(-0.125, 0, -0.165, 0.125, 0.006, 0.165, c)
                p.bloco(-0.112, 0.006, -0.152, 0.117, 0.014, 0.155, 'PlasterWhite')
                p.bloco(-0.125, 0.014, -0.165, 0.125, 0.02, 0.165, c)
                p.prisma([(0.125, -0.1), (0.14, -0.09), (0.14, -0.02), (0.125, -0.01)], 'y', 0.0, 0.006, c)
                p.bloco(-0.131, 0.001, -0.163, -0.122, 0.019, 0.163, c)
        p.bloco(-0.055, n * 0.02 - 0.0012, -0.1, 0.055, n * 0.02 + 0.0055, -0.04, 'PlasterWhite')


import ZM_moveis, ZM_tecnica, ZM_sala, ZM_patio, ZM_deserto_pecas, ZM_tundra_pecas, ZM_abismo_tecnica, ZM_abismo_moveis, ZM_ilha_pecas

for modulo in (ZM_moveis, ZM_tecnica, ZM_sala, ZM_patio, ZM_deserto_pecas, ZM_tundra_pecas, ZM_abismo_tecnica, ZM_abismo_moveis):
    for nome_, nova in (('papel', papel), ('prancheta', prancheta), ('pasta', pasta)):
        if hasattr(modulo, nome_): setattr(modulo, nome_, nova)
from ZM_moveis import tom, gaveta, telefone, caneca, luminaria, livro, microscopio, erlenmeyer, becker, tubos, rodizio, roda, persiana, casaco, bota, capacete
from ZM_tecnica import led, medidor, volante, galao, lata, caixa_papelao, ferramentas
from ZM_sala import moldura, risco
from ZM_deserto_pecas import marca_meridiano


def semFundo(p):
    baixo = [f for f in p.k.bm.faces if all(abs(v.co.y) < 0.002 for v in f.verts)]
    bmesh.ops.delete(p.k.bm, geom=baixo, context='FACES_ONLY')


def espelha(p):
    for t in 'kgvc':
        bm = getattr(p, t).bm
        for v in bm.verts: v.co.x = -v.co.x
        bmesh.ops.reverse_faces(bm, faces=bm.faces)


def frasco(p, x, y, z, r=0.04, h=0.14, cor='BrassDark', rotulo=True):
    p.torno([(r, y), (r, y + h * 0.65), (r * 0.42, y + h * 0.82), (r * 0.42, y + h * 0.9)], cor, 8, (x, 0, z))
    p.torno([(r * 0.55, y + h * 0.88), (r * 0.55, y + h)], 'ClothBlack', 6, (x, 0, z))
    if rotulo: p.bloco(x - r * 0.62, y + h * 0.15, z + r * 0.4, x + r * 0.62, y + h * 0.5, z + r * 1.06, 'PlasterWhite')


def cristal_lume(p, x, y, z, s=1.0, cor='LumeCyan', base='CavernRock'):
    p.bola((x, y + 0.02 * s, z), (0.12 * s, 0.06 * s, 0.1 * s), base, 1, liso=False, treme=0.12, seed=4)
    for dx, dz, h, r, a, g in ((0, 0, 0.36, 0.05, 4, 0), (0.06, 0.02, 0.24, 0.036, 24, 90), (-0.06, 0.015, 0.27, 0.04, 20, 250), (0.01, 0.055, 0.18, 0.03, 28, 10), (-0.01, -0.055, 0.2, 0.032, 24, 180)):
        with p.frame(x + dx * s, y + 0.03 * s, z + dz * s, g, a): p.torno([(r * 0.8 * s, -0.02 * s), (r * s, h * 0.62 * s), (0.002, h * s)], cor, 6, em='c', liso=False)


def ajusta(arquivo, nomes):
    texto = open(arquivo, encoding='utf8').read()
    for n in nomes:
        p = acervo[n]
        t = [0, 0, 0]
        for s in range(p.variantes):
            comeca()
            b = bloco('peca')
            desenha(b, n, 0, 0, 0, 0, s)
            m = medida(b)
            meio = p.onde != 'parede'
            lado = lambda i: 2 * max(abs(m[i]), abs(m[i + 3]))
            t = [max(a, c) for a, c in zip(t, (lado(0), lado(2) if meio else m[5], -m[1] if p.onde == 'teto' else m[4]))]
        p.w, p.d, p.h = (math.ceil(q * 100 - 0.05) / 100 for q in t)
        texto = re.sub(r"(@mer\('%s', )[\d.]+, [\d.]+, [\d.]+" % n, lambda q: q.group(1) + '%.2f, %.2f, %.2f' % (p.w, p.d, p.h), texto)
    open(arquivo, 'w', encoding='utf8', newline='\n').write(texto)


import re


def mostra(nomes, arquivo, colunas=6, tam=(2000, 1250), perto=1.0):
    comeca()
    b = bloco('vitrine')
    linhas = [nomes[i:i + colunas] for i in range(0, len(nomes), colunas)]
    folga = 0.16 if all(acervo[n].onde == 'tampo' for n in nomes) else 0.55
    z, largo, alto = 0.0, 0.0, 0.0
    for i, fila in enumerate(linhas):
        total = sum(acervo[n].w + folga for n in fila)
        largo = max(largo, total)
        x = total / 2
        if i: z -= max(acervo[n].d for n in fila) / 2 + folga * 1.3 + (max(acervo[n].h for n in fila) * 0.25)
        for n in fila:
            p = acervo[n]
            x -= (p.w + folga) / 2
            y, zz = 0.0, z
            if p.onde == 'parede':
                y = 0.0 if p.h > 1.5 else 0.8 if p.h > 0.5 else 1.0
                b.k.tijolo(x - p.w / 2 - 0.12, 0, z - 0.1, x + p.w / 2 + 0.12, y + p.h + 0.12, z, 'PlasterCream')
            elif p.onde == 'teto':
                y = p.h + 0.9
                b.k.tijolo(x - p.w / 2 - 0.1, y, z - 0.15, x + p.w / 2 + 0.1, y + 0.05, z + 0.15, 'PlasterCream')
            elif p.onde == 'tampo' and folga > 0.2:
                y = 0.75
                b.k.tijolo(x - p.w / 2 - 0.08, 0, z - p.d / 2 - 0.05, x + p.w / 2 + 0.08, y, z + p.d / 2 + 0.05, 'WinterShade')
            alto = max(alto, y + p.h)
            desenha(b, n, x, y, zz, 0, i)
            x -= (p.w + folga) / 2
        z -= max(acervo[n].d for n in fila) / 2
    if folga > 0.2:
        x = largo / 2 + 0.25
        b.k.tijolo(x - 0.22, 0, -0.12, x + 0.22, 1.45, 0.12, 'ClothBlue')
        b.k.blob((x, 1.63, 0), 0.15, 'PlasterCream')
    fecha('vitrine', exporta=False)
    acende_materiais()
    chao_foto(cor='CastleStoneDark')
    ambiente('estudio')
    meio = Vector((0, alto * 0.3, z / 2))
    dist = max(largo * 0.98 + abs(z) * 0.32, (abs(z) * 0.8 + alto) * 1.5) * perto + 0.15
    o = meio + Vector((0.1, 0.62, 0.9)).normalized() * dist
    foto(arquivo, tuple(o), tuple(meio), 34, tam)


def oficina(arquivo, familias):
    a = args()
    for nome, nomes in familias.items():
        if a and nome not in a: continue
        ajusta(arquivo, nomes)
        relata(nomes)
        if 'semfoto' not in a: mostra(nomes, 'acervo/mer_' + nome)
