from LUGAR_ilha_mato_kit import *
from LUGAR_ilha_ninhos import gosma, poca_gosma, quem_tentou, cores_de, planta_fora
from OFICINA_gruta import *
from OFICINA_acervo_forma import arbusto, trepadeira

corLimo[0] = 'MossGreen'
meio_, fundo_ = -4.2, -8.4
folhagem = ('JungleGrassDark', 'JungleGrass', 'LeafMid')
ossada_ = ('OldBone', 'Bone', 'Bone')
frente_ = 11.215
alto_ledge = 0.06


def verde(b, nome, x, y, z, yaw=0, s=1.0, **op):
    cores = ossada_ if nome.startswith(('cranio', 'costela', 'ossinhos', 'vertebra')) else folhagem if nome.startswith(('samambaia', 'musgo', 'orelha')) else None
    flora(b, nome, x, y, z, yaw, s, op.pop('nivel', 'medio'), solido=op.pop('solido', nome.startswith(('cranio', 'costela'))), cores_=op.pop('cores_', cores), luzes=op.pop('luzes', 0), **op)


def monta_salas(c):
    op = dict(piso='batido', parede='m_musgo', teto='MossRock')
    s = {}

    def sala(nome, *m, **q): s[nome] = c.sala(nome, *m, **dict(op, **q))
    sala('boca', -6.6, 1.6, 3.4, 10.2, 0.06, 4.2, cobre=0.6)
    sala('saida', 2.8, 6.0, 6.8, 10.2, 0.06, 3.3, cobre=0.6)
    sala('garganta', -4.6, -0.2, -8.4, 2.4, meio_, 8.6, cobre=0.6, chega=(-2.4, -7.4))
    sala('jardim', -13.4, -5.6, -9.2, -1.6, meio_, 3.6, cobre=0.4)
    sala('bercario', -14.2, -6.2, -0.6, 6.2, meio_, 3.6, cobre=0.4)
    sala('descida', -9.2, 2.6, -14.0, -10.2, fundo_, 7.6, cobre=0.4, chega=(1.3, -12.1))
    sala('ossario', -6.0, 1.8, -9.2, -0.6, fundo_, 3.3, cobre=0.4)
    sala('salao', 2.6, 14.4, -8.0, 5.8, fundo_, 11.7, cobre=0.5)
    sala('camara', 4.8, 10.2, -13.4, -9.0, fundo_, 3.4, cobre=0.4)
    vao = dict(tipo='vao')
    c.abre('boca', 'fora', 'n', -2.4, 3.6, 3.3, **vao)
    c.abre('boca', 'garganta', 's', -2.4, 3.2, 2.9, **vao)
    c.abre('garganta', 'jardim', 'o', -7.3, 1.9, 2.6, **vao)
    c.abre('jardim', 'bercario', 'n', -12.0, 2.2, 2.7, **vao)
    c.abre('jardim', 'bercario', 'n', -7.7, 2.2, 2.7, **vao)
    c.abre('jardim', 'descida', 's', -8.0, 2.0, 2.7, **vao)
    c.abre('descida', 'ossario', 'n', 0.55, 1.9, 2.7, **vao)
    c.abre('ossario', 'salao', 'l', -3.2, 2.5, 2.7, **vao)
    c.abre('salao', 'camara', 's', 7.6, 2.4, 2.7, **vao)
    c.abre('salao', 'saida', 'n', 4.4, 2.0, 2.95, y=alto_ledge - fundo_, **vao)
    c.porta('saida', 'fora', 'n', 4.4, 1.4, 2.45, folha='tranca')
    return s


def cava(o, c, s):
    comum = dict(tons=umida, pele=PeleVerde, solo=humus)
    escava(o, s['boca'], (2.4, 1.7), 1.2, 0.22, 0.17, 0.72, brita_=0.4, **comum)
    escava(o, s['saida'], (1.0, 0.8), 0.5, 0.14, 0.1, 0.7, brita_=0.3, **comum)
    escava(o, s['garganta'], (1.6, 2.6), 0.9, 0.16, 0.12, 0.8, brita_=0.3, sobe=8.6, **comum)
    escava(o, s['jardim'], (1.7, 1.3), 1.2, 0.22, 0.15, 0.75, brita_=0.3, **comum)
    escava(o, s['bercario'], (1.8, 1.3), 1.3, 0.22, 0.15, 0.75, brita_=0.3, **comum)
    escava(o, s['descida'], (1.3, 2.4), 0.8, 0.15, 0.12, 0.8, brita_=0.3, sobe=7.6, **comum)
    escava(o, s['ossario'], (1.7, 1.2), 1.1, 0.2, 0.15, 0.75, brita_=0.8, **comum)
    escava(o, s['salao'], (2.4, 2.2), 1.6, 0.24, 0.2, 0.85, brita_=0.4, sobe=11.0, livres=[(2.7, 6.4, 0.0, 2.9, 3.9, 5.9)], **comum)
    escava(o, s['camara'], (1.5, 1.2), 1.0, 0.18, 0.13, 0.75, brita_=0.3, **comum)


def rampas(o, c, s):
    ladeira(o, s['garganta'], 'z', 1.1, -6.3, -4.6, -0.2, 0.06, meio_, 1)
    c.solido(-4.6, -0.2, 1.1, 2.4, meio_, 0.06, humus[0])
    ladeira(o, s['descida'], 'x', -6.8, -0.45, -14.0, -10.2, meio_, fundo_, 2)
    c.solido(-9.2, -6.8, -14.0, -10.2, fundo_, meio_, humus[0])
    canto = -3.5
    ladeira(o, s['salao'], 'z', -5.0, 3.6, 12.2, 14.4, fundo_, canto, 3)
    c.solido(12.2, 14.4, 3.6, 5.8, fundo_, canto, humus[0])
    nivel = ladeira(o, s['salao'], 'x', 12.2, 10.0, 3.6, 5.8, canto, canto + 1.22, 4)
    c.solido(2.6, 6.2, 3.6, 5.8, fundo_, alto_ledge, humus[0])
    ponte_de_raizes(o, s['salao'], (10.1, canto + 1.22, 4.7), (6.1, alto_ledge, 4.7), 1.9, 0.12, 5)
    for x0, x1, z0, z1, y, semente in ((-4.6, -0.2, 1.0, 2.4, 0.06, 1), (-9.25, -6.7, -14.0, -10.15, meio_, 2), (12.15, 14.4, 3.5, 5.8, canto, 3), (2.62, 6.2, 3.6, 5.8, alto_ledge, 4)): patamar(o, s['salao'], x0, x1, z0, z1, y, semente)
    talude(o, s['salao'], [(12.2, 3.6, canto), (12.2, -5.0, fundo_)], fundo_, 1)
    talude(o, s['salao'], [(10.0, 5.8, canto + 1.2), (10.0, 3.6, canto + 1.2), (12.2, 3.6, canto)], fundo_, 2)
    talude(o, s['salao'], [(2.6, 3.6, alto_ledge), (6.2, 3.6, alto_ledge), (6.2, 5.8, alto_ledge)], fundo_, 3)
    beirada(o, s['salao'], [(12.36, -3.4, -7.75), (12.36, 3.5, canto)], 1)
    beirada(o, s['salao'], [(12.2, 3.76, canto), (10.2, 3.76, canto + 1.15)], 2)
    beirada(o, s['salao'], [(6.0, 3.76, alto_ledge), (2.9, 3.76, alto_ledge)], 3)


def patamar(o, s, x0, x1, z0, z1, y, semente):
    def faz():
        b, rng = bloco(s.bloco), random.Random(semente)
        X, Z = linhas((), x0, x1, 0.7), linhas((), z0, z1, 0.7)
        g = {(i, j): Vector((x + (rng.uniform(-0.15, 0.15) if 0 < i < len(X) - 1 else 0), y + (0.034 + 0.02 * onda((x, 0, z), 1.1, semente) if 0 < i < len(X) - 1 and 0 < j < len(Z) - 1 else 0.012), z + (rng.uniform(-0.15, 0.15) if 0 < j < len(Z) - 1 else 0))) for i, x in enumerate(X) for j, z in enumerate(Z)}
        for i in range(len(X) - 1):
            for j in range(len(Z) - 1):
                q = [g[i, j], g[i, j + 1], g[i + 1, j + 1], g[i + 1, j]]
                for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))): b.k.tri(*(q[k] for k in t), humus[manchado(sum((q[k] for k in t), Vector()) / 3, 5) > 0.14])
    o.depois.append(faz)


def agua_do_salao(o, c, s, morro, fenda):
    borda = lambda x: -4.0 + 0.9 * math.sin((x - 3.2) / 8.6 * math.pi) - 1.6 * suave((x - 9.8) / 1.6) - 2.0 * suave((5.4 - x) / 1.6) + 0.25 * math.sin(x * 2.1)
    y = s['salao'].y
    poca_viva(o, c, borda, y, 0.42, 3.2, 11.2, -6.6, 10, semente=3, abre=((3.2, 4.8, -7.95),))
    c.vazio(3.3, 4.75, -8.95, -7.9, y - 0.42, y + 0.75)

    def sumidouro():
        b = bloco('sumidouro')
        b.k.tijolo(3.2, y - 0.5, -8.94, 4.8, y + 0.8, -8.9, 'Soot')
        b.a.quad((3.3, y - 0.1, -8.95), (3.3, y - 0.1, -6.65), (4.75, y - 0.1, -6.65), (4.75, y - 0.1, -8.95), 'LumeTeal')
        b.casco([(x, h, z) for x in (3.3, 4.75) for h in (y - 0.42, y + 0.75) for z in (-8.9, -8.05)])
        for i in range(6): raiz_grossa(b, [(3.25 + i * 0.3, y + 1.1, -8.02), (3.3 + i * 0.29, y + 0.5, -7.72 + 0.05 * (i % 2)), (3.28 + i * 0.3, y - 0.3, -7.8)], 0.05, 0.6, 700 + i, 0, 0.3)
        for i, (x, h, r) in enumerate(((3.05, 0.25, 0.45), (5.0, 0.2, 0.42), (4.0, 1.05, 0.5))): penedo(b, (x, y + h, -7.95), (r, r * 0.8, 0.35), 710 + i, 0, ('RockDark',), 16, 0.6, False)
        tanque(b, 7.2, y - 0.1, -5.2, 4.2, 1.9, 0.42)
        tanque(b, 4.0, y - 0.1, -7.4, 0.8, 1.3, 0.42)
        for i, x in enumerate((5.1, 5.9, 9.3, 10.1, 10.8)): penedo(b, (x, y + 0.02, -6.62 + 0.06 * (i % 2)), (0.3 + 0.06 * (i % 3), 0.16, 0.2), 730 + i, i * 25, ('RockDark',), 14, 0.55, False)
        x0, x1, z0, z1 = fenda
        topo = morro.altura((x0 + x1) / 2, z1 + 0.3) + 0.08
        queda(b, (x0 + x1) / 2, topo, z1 + 0.02, 180, x1 - x0 - 0.5, 0.22)
        luz(b, 7.6, y + 1.3, -5.6, 'LumeCyan', 11, 2.2, 0.05, 0.8)
        luz(b, 7.6, 1.2, -6.2, 'EyeWhite', 9, 1.6)
    o.depois.append(sumidouro)
    x0, x1, z0, z1 = fenda
    c.vazio(x0, x1, z0, z1, 3.2, 3.85)

    def chamine():
        b, rng = bloco('chamine'), random.Random(8)
        p = PeleVerde((x0, x1, 3.3, 9.0, z0, z1), semente=6, tons=umida)
        anel, m = [], 12
        lados = [(x0 + (x1 - x0) * i / m, z0, (0, -1)) for i in range(m)] + [(x1, z0, (1, 0)), (x1, (z0 + z1) / 2, (1, 0))] + [(x1 - (x1 - x0) * i / m, z1, (0, 1)) for i in range(m)] + [(x0, z1, (-1, 0)), (x0, (z0 + z1) / 2, (-1, 0))]
        for x, z, f in lados:
            alto = morro.altura(x + f[0] * 0.3, z + f[1] * 0.3) + 0.02
            anel.append([(Vector((x + f[0] * w, h, z + f[1] * w)), Vector((-f[0], 0, -f[1]))) for h, w in ((3.2, 0.25), (3.8, 0.02), (4.6, 0.14 + 0.1 * rng.random()), (5.5, 0.2 + 0.1 * rng.random()), (max(5.7, alto - 0.5), 0.1), (max(5.8, alto), 0.0))])
        for i in range(len(anel)):
            j = (i + 1) % len(anel)
            for k in range(5): p.quatro(b.k, [anel[i][k][0], anel[j][k][0], anel[j][k + 1][0], anel[i][k + 1][0]], anel[i][k][1] + anel[j][k][1], rng, (i + k) % 2)
        for a, d, e, f in ((x0 - 0.6, x1 + 0.6, z0 - 0.6, z0), (x0 - 0.6, x1 + 0.6, z1, z1 + 0.6), (x0 - 0.6, x0, z0, z1), (x1, x1 + 0.6, z0, z1)): b.solido(a, 3.8, e, d, morro.altura((a + d) / 2, (e + f) / 2) - 0.1, f)
    o.depois.append(chamine)


def nascente(o, morro, leito, fenda):
    riacho(o, morro, leito, 1.0, 3)
    x, z = leito[0]
    o.correntes.append(dict(tipo='nascente', p=[x - 0.1, morro.altura(x, z) + 0.95, z + 0.68], w=0.6))
    o.correntes.append(dict(tipo='ralo', p=[4.0, fundo_ - 0.1, -8.0], w=1.4))

    def faz():
        b = bloco('nascente')
        x, z = leito[0]
        y = morro.altura(x, z)
        for i in range(9):
            a = math.tau * i / 9 + 0.2
            if 2.6 < a < 3.7: continue
            penedo(b, (x + math.sin(a) * 1.05, y + 0.12, z + math.cos(a) * 1.0), (0.5, 0.38 + 0.12 * (i % 3), 0.42), 800 + i, i * 40, ('RockMid',), 18, 0.55)
        penedo(b, (x - 0.1, y + 0.55, z + 1.15), (0.95, 0.85, 0.55), 820, 10, ('RockMid',), 24, 0.55)
        b.a.pol([(x + math.sin(math.tau * i / 14) * 0.95, y + 0.17, z + math.cos(math.tau * i / 14) * 0.9) for i in range(14)], 'LumeTeal')
        tanque(b, x, y + 0.17, z, 0.9, 0.85, 0.3)
        queda(b, x - 0.1, y + 0.95, z + 0.68, 180, 0.5, 0.3)
        for i, (nome, dx, dz, s) in enumerate((('samambaia_a', 1.5, 0.8, 0.6), ('samambaia_b', -1.6, 0.5, 0.55), ('florsino_b', 1.4, -0.6, 0.9), ('florsino_b', -1.3, -0.9, 0.8))): verde(b, nome, x + dx, morro.altura(x + dx, z + dz), z + dz, i * 70, s)
        x0, x1, z0, z1 = fenda
        for i, (px, pz, r) in enumerate(((x0 - 0.35, z0 - 0.1, 0.45), (x1 + 0.4, z0 + 0.1, 0.5), (x0 - 0.3, z1 + 0.3, 0.42), (x1 + 0.35, z1 + 0.35, 0.46), (x0 + 0.7, z0 - 0.4, 0.4), (x1 - 0.8, z0 - 0.45, 0.5))): penedo(b, (px, morro.altura(px, pz) + 0.08, pz), (r, r * 0.75, r * 0.8), 840 + i, i * 50, ('RockMid',), 18, 0.55)
    o.depois.append(faz)


def fachada(o, morro):
    topo = lambda x: morro.altura(x, frente_)
    largo = next(x for x in np.arange(6, 24, 0.1) if topo(x) < 0.15)
    esquerdo = next(x for x in np.arange(-6, -24, -0.1) if topo(x) < 0.15)
    paredao(o, float(esquerdo), float(largo), frente_, topo, (((-4.2, -0.6), (0.06, 3.36)), ((3.55, 5.25), (0.06, 2.72))), 5)

    def faz():
        b = bloco('fachada')
        with b.frame(0, 0, frente_):
            raiz_grossa(b, [(-6.6, 5.3, -0.4), (-5.6, 4.6, 0.7), (-4.9, 2.4, 0.75), (-5.3, 0.6, 0.95), (-6.3, -0.15, 1.7)], 0.3, 0.75, 11, 5, 0.5, True)
            raiz_grossa(b, [(-5.6, 4.9, 0.4), (-3.6, 4.35, 0.85), (-1.2, 4.2, 0.8), (0.4, 3.4, 0.75), (0.5, 1.2, 0.8), (1.3, -0.1, 1.3)], 0.27, 0.6, 12, 7, 0.5)
            raiz_grossa(b, [(1.7, 5.4, -0.3), (1.0, 4.3, 0.7), (0.1, 2.6, 0.95), (0.2, 0.9, 1.05), (-0.1, -0.1, 1.7)], 0.2, 0.6, 13, 4, 0.5)
            raiz_grossa(b, [(-3.4, 5.6, -0.2), (-3.5, 4.6, 0.75), (-4.5, 3.6, 0.75), (-4.7, 1.2, 0.7), (-4.75, -0.1, 0.9)], 0.17, 0.6, 14, 4, 0.5)
            for i, (x, y, z, yaw, w, h) in enumerate(((-9.2, 4.2, 0.3, 0, 2.4, 2.6), (-2.2, 4.35, 0.82, 0, 2.6, 1.0), (8.6, 4.2, 0.3, 0, 2.2, 2.6), (-13.0, 2.6, 0.3, 0, 1.6, 1.6))): [trepadeira(b, [(x + w * (q - 1.5) / 3.4, y + 0.3 - 0.12 * abs(q - 1.5), z), (x + w * (q - 1.5) / 3.1 + 0.12, y - h * 0.4, z + 0.08), (x + w * (q - 1.5) / 3.2 - 0.08, y - h * (0.72 + 0.09 * ((q * 2 + i) % 4)), z + 0.05)], (0, 0, 1), 0.42, flor='EyeWhite' if i % 2 else 'BlossomPink', semente=i * 7 + q, folhas=30) for q in range(4)]
        for i, (x, z, r) in enumerate(((-7.6, 12.6, 1.15), (-9.4, 12.3, 0.8), (2.2, 12.4, 0.75), (7.2, 12.6, 1.25), (9.3, 12.2, 0.85), (-14.6, 12.2, 1.1), (14.2, 11.9, 1.0))): penedo(b, (x, r * 0.35, z), (r * 1.2, r, r * 0.9), 300 + i, i * 35, ('RockMid',), 28, 0.55)
        for i, (x, y, z, comp) in enumerate(((-4.3, 4.5, 11.95, 0.85), (-0.6, 4.0, 12.0, 0.7))): ramo_lume(b, x, y, z, comp, 3, 430 + i, 'TorchGlow', 1.9, 10)
        luz(b, -6.4, 1.1, 13.7, 'BorealGreen', 8, 1.5, 0.03, 0.4)
        luz(b, 2.3, 1.1, 13.4, 'LumeTeal', 8, 1.5, 0.03, 0.5)
        for i, (x, z, r, flor) in enumerate(((-11.2, 12.7, 1.0, 'EyeWhite'), (11.6, 12.4, 1.0, None), (-16.6, 12.0, 0.9, None), (8.4, 13.4, 0.6, 'ClothYellow'))): arbusto(b, x, -0.04, z, r, r * 1.05, semente=420 + i)
        for i, (nome, x, z, yaw, s) in enumerate((('samambaia_a', -6.3, 13.2, 0, 0.8), ('samambaia_b', 1.7, 13.0, 50, 0.7), ('samambaia_a', 6.0, 13.0, 90, 0.7), ('samambaia_c', -10.6, 12.9, 0, 0.9), ('florsino_b', -5.3, 13.0, 0, 1.0), ('florsino_b', 0.9, 13.4, 80, 0.9), ('miudo_d', -7.0, 13.7, 0, 1.4), ('miudo_d', 2.9, 12.9, 60, 1.2), ('samambaia_c', 10.6, 12.8, 30, 0.8))): verde(b, nome, x, 0, z, yaw, s, luzes=1 if nome.startswith(('flor', 'miudo')) else 0, forca=1.4)
    o.depois.append(faz)


def crista(o, morro):
    def faz():
        b, rng = bloco('crista'), random.Random(9)
        for i, (x, y_, z, rx, ry, rz, g) in enumerate(((10.6, 0.8, 1.4, 2.7, 2.6, 2.2, 20), (12.4, 0.2, -1.6, 2.3, 2.2, 2.0, 60), (9.0, 1.1, 2.9, 1.7, 1.6, 1.5, 100), (11.4, 0.6, 4.6, 2.0, 1.5, 1.7, 140), (13.6, -0.2, 0.9, 1.8, 1.9, 1.6, 0), (10.9, 2.9, 0.2, 1.7, 1.9, 1.5, 35), (12.2, 2.0, 2.4, 1.5, 1.4, 1.3, 75))):
            chao_ = morro.altura(x, z)
            penedo(b, (x, chao_ + y_ + 0.4, z), (rx, ry, rz), 260 + i, g, ('RockMid',), 34, 0.5)
        for i, (x, z, r, flor) in enumerate(((8.6, 0.4, 0.7, 'EyeWhite'), (-13.4, -4.2, 1.0, None), (-15.6, -0.6, 0.8, None), (-6.4, -15.4, 1.0, None), (4.4, -16.0, 0.9, None), (-3.0, -13.0, 0.7, None), (15.4, -10.6, 1.0, None), (17.6, 0.4, 0.9, None), (-11.6, 2.0, 0.7, None), (13.6, 4.4, 0.9, None), (9.8, -3.4, 0.8, 'ClothYellow'), (-9.4, 4.4, 1.0, None), (-1.4, -9.0, 0.9, 'EyeWhite'), (-10.6, -6.6, 1.0, None), (3.4, 8.8, 0.8, 'ClothYellow'), (-9.6, 9.6, 0.9, None))): arbusto(b, x, morro.altura(x, z) - 0.08, z, r, r * 1.05, semente=400 + i)
        lugares = ((-14.4, -8.8, 1.5), (-3.6, -17.4, 1.3), (-17.0, -2.6, 1.2), (6.6, -16.8, 1.1), (-10.4, -4.2, 0.9), (15.6, -3.2, 2.0), (16.2, 2.6, 1.8), (13.6, -9.4, 2.1), (9.2, -14.0, 1.6), (17.4, -7.0, 1.3), (12.2, 7.6, 1.5), (-7.8, -13.8, 1.3), (-15.8, 5.0, 1.2), (-12.0, -11.0, 1.0), (2.0, -16.6, 1.4), (15.0, 7.8, 1.2), (4.6, 7.4, 1.1), (-7.4, 6.6, 1.2), (-9.0, 8.8, 1.0))
        for i, (x, z, r) in enumerate(lugares):
            y = min(morro.altura(x + a, z + e) for a in (-r * 0.6, 0, r * 0.6) for e in (-r * 0.6, 0, r * 0.6))
            penedo(b, (x, y + r * 0.45, z), (r * rng.uniform(1.1, 1.35), r * rng.uniform(0.85, 1.1), r * rng.uniform(0.85, 1.05)), 200 + i, rng.uniform(0, 180), ('RockMid',), 30, 0.5)
            penedo(b, (x + r * 1.15, morro.altura(x + r * 1.15, z + 0.5) + r * 0.1, z + 0.5), (r * 0.5, r * 0.42, r * 0.5), 240 + i, i * 30, ('RockMid',), 18, 0.5)
        for i, (nome, x, z, s) in enumerate((('samambaia_a', 11.4, 6.0, 0.8), ('samambaia_c', -14.8, -7.0, 0.9), ('samambaia_a', -8.6, -9.4, 0.7), ('samambaia_b', 7.6, -13.0, 0.8), ('samambaia_c', 16.6, -4.6, 0.8), ('samambaia_a', -16.8, 2.6, 0.7), ('florsino_b', -9.0, -4.0, 0.9), ('florsino_b', -2.6, -10.6, 0.9), ('samambaia_b', -6.0, -12.4, 0.8), ('samambaia_c', 10.6, -11.6, 0.9), ('samambaia_a', -13.6, 6.6, 0.7), ('samambaia_b', 13.0, -5.6, 0.7), ('samambaia_c', -10.2, 7.6, 0.8), ('samambaia_a', 0.4, -14.6, 0.8))): verde(b, nome, x, morro.altura(x, z) - 0.05, z, i * 50, s)
    o.depois.append(faz)
    x, z = -4.2, 5.4
    y = morro.altura(x, z)

    def figueira():
        b, rng = bloco('figueira'), random.Random(4)
        base = Vector((x, y, z))
        raiz_grossa(b, [base + Vector(q) for q in ((0, -0.6, 0), (0.15, 1.2, 0.1), (-0.2, 2.6, -0.1), (0.1, 4.2, 0.2))], 0.62, 0.55, 21, 0, 0.5, True)
        for i in range(7):
            a = math.tau * i / 7 + 0.3
            px, pz = x + math.sin(a) * 2.3, z + math.cos(a) * 2.3
            pz = min(pz, frente_ + 0.1)
            raiz_grossa(b, [base + Vector((0, 1.0, 0)), base + Vector((math.sin(a) * 0.75, 0.35, math.cos(a) * 0.75)), (x + math.sin(a) * 1.5, morro.altura(x + math.sin(a) * 1.5, z + math.cos(a) * 1.5) + 0.08, z + math.cos(a) * 1.5), (px, morro.altura(px, pz) - 0.15, pz)], 0.27, 0.35, 30 + i, 0, 0.5)
        copas = ((0.2, 6.0, 0.4, 2.0), (-2.2, 5.3, 0.6, 1.6), (2.3, 5.5, -0.2, 1.7), (0.4, 5.2, 2.2, 1.5), (-0.4, 5.5, -2.1, 1.6), (0.3, 7.0, -0.2, 1.4))
        for i, (dx, dy, dz, r) in enumerate(copas):
            ponta = base + Vector((dx, dy - 0.3, dz))
            raiz_grossa(b, [base + Vector((0, 3.2, 0)), base + Vector((dx * 0.4, 4.0, dz * 0.4)), ponta], 0.3, 0.3, 50 + i, 0, 0.3)
            for q in range(6):
                a, k = q * 2.4 + i, r * rng.uniform(0.5, 0.66)
                centro = base + Vector((dx + math.cos(a) * r * 0.62 * (q > 0), dy + (0.32 * r if q == 0 else rng.uniform(-0.2, 0.22) * r), dz + math.sin(a) * r * 0.62 * (q > 0)))
                claro = ('LeafMid', 'JungleGrass', 'LeafMid')[(i + q) % 3]
                b.k.blob(centro, (k * 1.12, k * 0.74, k * 1.12), lambda d, t=claro: t if d.y > -0.15 else 'JungleGrassDark', 1, 0.17, i * 11 + q)
            for q in range(3):
                p = base + Vector((dx + rng.uniform(-0.8, 0.8) * r * 0.6, dy - 0.3, dz + rng.uniform(-0.8, 0.8) * r * 0.6))
                L = rng.uniform(0.7, 1.7)
                b.d.path([p, p + Vector((0.07, -L * 0.5, 0.04)), p + Vector((-0.02, -L, 0.06))], [0.035, 0.025, 0.012], 5, 'Soil', (False, True), False)
    o.depois.append(figueira)


def tralha(o, s):
    boca, jardim, berc, ossos, salao, camara, saida = (s[n] for n in ('boca', 'jardim', 'bercario', 'ossario', 'salao', 'camara', 'saida'))
    boca.poe('mato_catre', -5.4, 5.4, 78, semente=2)
    boca.poe('mato_roupas', -5.2, 8.0, 20, semente=1)
    boca.poe('lampiao', -4.3, 5.0, 0, alcance=9, forca=2.0)
    boca.poe('caixote_aberto', 0.6, 8.6, 30)
    camara.poe('sacos_pilha', 5.8, -12.5, 30)
    camara.poe('arca', 9.4, -12.6, -25)
    camara.poe('barril', 9.6, -10.9, 0)
    camara.poe('caixote_aberto', 5.5, -10.6, 70)
    o.caixa(berc, 'tesouro', -13.2, 5.1, 135)
    o.caixa(jardim, 'tesouro', -12.6, -8.1, 45)
    o.caixa(ossos, 'tesouro', -5.1, -1.6, 135)
    o.caixa(salao, 'tesouro', 8.0, 5.0, 180)
    o.caixa(camara, 'tesouro_final', 7.6, -12.7, 0)
    o.caixa(boca, 'farmacia', 0.7, 4.4, -45)
    ouro = ((jardim, -6.6, -5.2), (jardim, -12.6, -3.0), (berc, -7.4, 5.0), (berc, -10.4, 3.4), (ossos, -5.2, -8.2), (ossos, 0.6, -1.5), (salao, 11.2, 2.4), (salao, 4.0, 2.4), (camara, 6.7, -11.8), (camara, 8.5, -11.7), (camara, 6.6, -10.3), (camara, 8.7, -10.0))
    for sala, x, z in ouro: sala.saque(x, z, 'Gold')
    o.ponto(s['garganta'], 'saque', 'Gold', -0.9, meio_, -7.6, 0, 0.6, 0)
    o.ponto(salao, 'saque', 'Gold', 13.6, -3.5, 5.1, 0, 0.6, 0)
    for sala, x, z, tag in ((boca, -4.0, 8.8, 'Camp'), (boca, -0.6, 6.4, 'Camp'), (jardim, -9.6, -3.0, 'Pharmacy'), (jardim, -10.4, -7.6, 'Hunting'), (berc, -13.0, 1.4, 'Camp'), (berc, -9.0, 0.8, 'Hunting'), (ossos, -3.0, -8.0, 'Hunting'), (ossos, -1.2, -5.0, 'Camp'), (salao, 5.0, 0.6, 'Hunting'), (salao, 9.6, 0.2, 'Camp'), (salao, 3.6, 5.0, 'Pharmacy'), (camara, 7.6, -11.0, 'Pharmacy')):
        if sala is salao and z == 5.0: o.ponto(salao, 'saque', tag, x, alto_ledge, z, 0, 0.6, 0)
        else: sala.saque(x, z, tag)
    posto = lambda sala, x, z, yaw, quem, coleira, y=None, forte=0: o.ponto(sala, 'posto', quem, x, sala.y if y is None else y, z, yaw, coleira, forte)
    posto(boca, -4.6, 6.6, 20, 'pulga', 12)
    posto(boca, -1.0, 5.0, 0, 'pulga', 12)
    posto(boca, -5.0, 7.4, 60, 'gosma', 10)
    posto(s['garganta'], -3.4, -7.4, 0, 'morcegao', 13)
    posto(s['garganta'], -1.4, -7.4, 0, 'morcegao', 13)
    posto(s['garganta'], -2.6, -6.9, 0, 'morcegao', 13)
    for x, z, quem in ((-9.4, -5.4, 'sapo_cuspidor'), (-11.8, -6.0, 'coco_bomba'), (-11.4, -3.4, 'coco_bomba'), (-7.2, -7.6, 'coco_bomba'), (-8.6, -3.2, 'sapo_cuspidor')): posto(jardim, x, z, 90, quem, 11)
    for x, z in ((-11.6, 2.2), (-8.2, 3.2), (-12.0, 4.6), (-8.8, 4.8), (-10.0, 2.6), (-7.6, 2.8)): posto(berc, x, z, 180, 'pulga', 11)
    for x, z, quem in ((-3.6, -5.4, 'caranguejo_escudeiro'), (-2.4, -2.4, 'gosma'), (-4.2, -3.2, 'gosma'), (-0.6, -6.6, 'caranguejo_escudeiro')): posto(ossos, x, z, 90, quem, 12)
    posto(salao, 7.6, 1.2, 200, 'brutamonte', 17, None, 2.2)
    posto(salao, 4.6, 0.0, 200, 'caranguejo_escudeiro', 16)
    posto(salao, 10.8, 0.6, 200, 'caranguejo_escudeiro', 16)
    posto(salao, 6.0, 2.0, 180, 'morcegao', 16)
    posto(salao, 9.0, -1.6, 180, 'morcegao', 16)
    posto(salao, 10.6, -1.2, 220, 'gosma', 16)
    posto(salao, 9.6, 2.2, 220, 'gosma', 16)
    posto(salao, 13.3, 4.7, 225, 'sapo_cuspidor', 15, -3.5)
    posto(salao, 4.4, 4.9, 180, 'sapo_cuspidor', 13, alto_ledge)


def dentro_(o, c, s):
    y1, y2 = meio_, fundo_

    def boca_():
        b = bloco(s['boca'].bloco)
        teia_de_raizes(b, -6.6, 1.6, 3.4, 10.2, 4.0, 8, 2, 0.12, (0.4, 1.2))
        raiz_de_parede(b, -6.6, 6.0, 'o', 3.9, 0.06, 0.2, 61)
        raiz_de_parede(b, 1.6, 7.0, 'l', 3.9, 0.06, 0.2, 62)
        raiz_de_parede(b, -5.0, 3.4, 's', 3.9, 0.06, 0.17, 63)
        for i, (nome, x, z, yaw, k) in enumerate((('samambaia_a', -6.0, 9.4, 0, 0.6), ('samambaia_b', 1.0, 9.6, 90, 0.5), ('miudo_d', -6.0, 6.9, 0, 1.3), ('florsino_b', 0.9, 5.4, 40, 0.8), ('orelha_b', -6.45, 4.4, 90, 0.16))): verde(b, nome, x, 0.08 if nome != 'orelha_b' else 0.9, z, yaw, k, luzes=1 if i in (2, 3) else 0, forca=1.5)

    def garganta_():
        b = bloco(s['garganta'].bloco)
        nivel = lambda z: 0.06 + (y1 - 0.06) * min(1, max(0, (1.1 - z) / 7.4))
        teia_de_raizes(b, -4.6, -0.2, -8.4, 2.4, 4.1, 9, 3, 0.15, (0.8, 2.6))
        teia_de_raizes(b, -4.6, -0.2, -8.2, -3.0, 2.2, 4, 4, 0.13, (0.5, 1.4))
        for i, (x, z, lado) in enumerate(((-4.6, -0.2, 'o'), (-0.2, -1.6, 'l'), (-4.6, -3.6, 'o'), (-0.2, -5.0, 'l'), (-3.4, -8.4, 's'), (-1.0, -8.4, 's'))): raiz_de_parede(b, x, z, lado, 4.1, nivel(z) + 0.02, 0.22, 80 + i, 0.7, 0.24, piso=lambda x, z: nivel(z) + 0.02)
        for i, (nome, x, z, k) in enumerate((('samambaia_a', -2.3, -7.9, 0.45), ('miudo_d', -0.6, -6.9, 1.2), ('samambaia_b', -0.7, 0.6, 0.45), ('miudo_d', -4.2, -2.2, 1.0))): verde(b, nome, x, nivel(z) - 0.05, z, i * 80, k, luzes=1 if 'miudo' in nome else 0, forca=1.4)

    def jardim_():
        b = bloco(s['jardim'].bloco)
        for i, (x, z, lado) in enumerate(((-13.4, -7.9, 'o'), (-10.9, -9.2, 's'), (-9.8, -1.6, 'n'))): raiz_de_parede(b, x, z, lado, y1 + 3.4, y1, 0.2, 280 + i, 0.6)
        for i, (x, z, h, r) in enumerate(((-12.7, -5.2, 1.7, 0.75), (-9.8, -8.4, 1.3, 0.6), (-6.4, -5.3, 0.75, 0.4), (-9.9, -2.5, 0.9, 0.42))): cogumelo(b, x, y1, z, h, r, 290 + i, 'MushroomRed' if i != 1 else 'PlasterOchre')
        for i, (x, z, rx, rz) in enumerate(((-8.4, -4.4, 1.3, 0.9), (-11.4, -7.2, 1.1, 0.8), (-7.0, -8.4, 0.8, 0.5))): tapete_de_musgo(b, x, y1 + 0.02, z, rx, rz, 295 + i)
        teia_de_raizes(b, -13.4, -5.6, -9.2, -1.6, y1 + 3.4, 7, 5, 0.12, (0.4, 1.1))
        for i, (nome, x, z, yaw, k) in enumerate((('orelha_b', -13.3, -4.0, 90, 0.2), ('orelha_b', -13.25, -6.6, 90, 0.22), ('miudo_d', -12.9, -4.3, 0, 1.6), ('miudo_d', -6.2, -8.6, 30, 1.6), ('miudo_d', -10.9, -8.7, 70, 1.3), ('florsino_b', -6.1, -3.8, 0, 1.1), ('florsino_b', -10.3, -2.0, 45, 1.0), ('florsino_b', -13.0, -7.4, 45, 1.1), ('samambaia_a', -12.8, -8.9, 0, 0.6), ('samambaia_b', -6.0, -4.7, 0, 0.4))):
            alto_ = {0: 1.0, 1: 0.7}.get(i, 0.04)
            verde(b, nome, x, y1 + alto_, z, yaw, k, luzes=1 if i in (2, 3, 5, 7) else 0, forca=2.0)

    def bercario_():
        b = bloco(s['bercario'].bloco)
        for i, (x, z, lado) in enumerate(((-14.2, 1.4, 'o'), (-8.8, 6.2, 'n'), (-6.2, 3.6, 'l'))): raiz_de_parede(b, x, z, lado, y1 + 3.4, y1, 0.2, 300 + i, 0.6)
        teia_de_raizes(b, -14.2, -6.2, -0.6, 6.2, y1 + 3.4, 7, 6, 0.12, (0.4, 1.0))
        for i, (x, z, r, n) in enumerate(((-13.0, 3.0, 0.9, 6), (-10.6, 5.3, 0.95, 7), (-7.2, 1.4, 0.75, 5), (-10.2, 1.2, 0.6, 3))): ninho(b, x, y1 + 0.03, z, r, n, 110 + i, brilho=2)
        for i, (x, z) in enumerate(((-13.0, 3.0), (-10.6, 5.3), (-7.2, 1.4))): luz(b, x, y1 + 0.95, z, 'VenomLimeLight', 7, 1.8, 0.06, 0.7)
        for i, (nome, x, z, k) in enumerate((('ossinhos_a', -8.4, 5.4, 0.7), ('samambaia_b', -9.85, -0.1, 0.35), ('miudo_d', -6.6, 5.7, 1.3), ('miudo_d', -13.8, 5.9, 1.0))): verde(b, nome, x, y1 + 0.04, z, i * 60, k, luzes=1 if i == 2 else 0)

    def descida_():
        b = bloco(s['descida'].bloco)
        nivel = lambda x: y1 + (y2 - y1) * min(1, max(0, (x + 6.8) / 6.35))
        teia_de_raizes(b, -9.2, 2.6, -14.0, -10.2, -1.2, 10, 7, 0.15, (0.8, 2.4))
        for i, (x, z, lado) in enumerate(((-5.4, -14.0, 's'), (-3.0, -10.2, 'n'), (-0.8, -14.0, 's'), (2.6, -12.6, 'l'), (-9.2, -12.4, 'o'))): raiz_de_parede(b, x, z, lado, -1.2, nivel(x) + 0.02, 0.22, 130 + i, 0.7, 0.24, piso=lambda x, z: nivel(x) + 0.02)
        for i, (nome, x, z, k) in enumerate((('miudo_d', 2.1, -13.5, 1.4), ('samambaia_a', 2.0, -10.8, 0.4), ('miudo_d', -8.8, -13.5, 1.1))): verde(b, nome, x, nivel(x) - 0.04, z, i * 60, k, luzes=1 if i != 1 else 0, forca=1.6)

    def ossario_():
        b = bloco(s['ossario'].bloco)
        for i, (x, z, lado) in enumerate(((-6.0, -4.6, 'o'), (-1.4, -9.2, 's'), (-3.0, -0.6, 'n'))): raiz_de_parede(b, x, z, lado, y2 + 3.1, y2, 0.18, 260 + i, 0.5)
        teia_de_raizes(b, -6.0, 1.8, -9.2, -0.6, y2 + 3.12, 5, 8, 0.11, (0.3, 0.7))
        for i, (nome, x, z, yaw, k) in enumerate((('cranio_a', -4.9, -4.9, 100, 0.36), ('ossinhos_a', -2.6, -1.3, 0, 0.9), ('ossinhos_a', -5.2, -6.8, 70, 0.8), ('ossinhos_a', 1.1, -5.6, 20, 0.5), ('ossinhos_a', -0.8, -8.5, 30, 0.7), ('miudo_d', 1.3, -6.4, 0, 1.2), ('miudo_d', -5.6, -3.0, 40, 1.2))): verde(b, nome, x, y2 + 0.05, z, yaw, k, luzes=1 if 'miudo' in nome else 0, forca=1.8, nivel='perto')
        for i in range(4):
            x = -4.3 + i * 0.95
            for s_ in (-1, 1): raiz_osso(b, x, y2, -7.3, s_, 1.5 - 0.14 * abs(i - 1.2))
        b.k.path([(-4.9, y2 + 1.42, -7.3), (-3.5, y2 + 1.62, -7.3), (-2.2, y2 + 1.55, -7.3), (-1.0, y2 + 1.2, -7.2)], [0.1, 0.12, 0.11, 0.07], 7, 'OldBone', (True, True), False)
        luz(b, -3.4, y2 + 1.2, -6.6, 'BorealGreen', 6, 1.2, 0.04, 0.6)

    def salao_():
        b = bloco(s['salao'].bloco)
        for i, (x, z, h, r) in enumerate(((3.4, 2.7, 1.9, 0.85), (9.2, 5.2, 1.0, 0.5), (11.7, 1.6, 0.8, 0.42), (13.5, -7.2, 1.2, 0.6))): cogumelo(b, x, y2, z, h, r, 320 + i, 'MushroomRed' if i % 2 == 0 else 'PlasterOchre')
        for i, (x, z, rx, rz) in enumerate(((8.0, 3.4, 1.5, 0.8), (3.5, -0.9, 0.7, 1.2), (11.4, -1.2, 0.6, 1.1))): tapete_de_musgo(b, x, y2 + 0.02, z, rx, rz, 330 + i)
        teia_de_raizes(b, 2.6, 14.4, -2.0, 5.8, 3.0, 12, 9, 0.17, (0.8, 2.6))
        for i, (x, z, lado) in enumerate(((14.4, -6.3, 'l'), (2.6, -6.2, 'o'), (2.6, 1.2, 'o'), (12.2, -8.0, 's'), (5.4, -8.0, 's'), (10.2, -8.0, 's'))): raiz_de_parede(b, x, z, lado, 3.15, y2, 0.4 if i in (0, 2, 3) else 0.3, 160 + i, 1.1, 0.3)
        for i, (nome, x, z, yaw, k) in enumerate((('miudo_d', 3.3, -0.6, 0, 1.6), ('miudo_d', 11.6, 3.0, 50, 1.6), ('florsino_b', 3.4, -1.6, 0, 1.2), ('florsino_b', 11.8, -2.3, 60, 1.2), ('samambaia_b', 6.8, 5.2, 0, 0.6), ('samambaia_c', 3.1, 1.6, 0, 0.45), ('miudo_d', 9.4, 5.2, 50, 1.5), ('ossinhos_a', 8.8, 2.8, 50, 0.9), ('ossinhos_a', 6.2, 2.6, 0, 0.7))): verde(b, nome, x, y2 + 0.05, z, yaw, k, luzes=1 if 'miudo' in nome or 'flor' in nome else 0, forca=2.0)
        for i, (x, z, k) in enumerate(((5.6, -4.9, 0.5), (9.9, -5.0, 0.42), (8.6, -4.0, 0.36), (6.4, -5.8, 0.36))): verde(b, ('ninfeia_a', 'ninfeia_b')[i % 2], x, y2 - 0.09, z, i * 70, k * 0.6)

    def camara_():
        b = bloco(s['camara'].bloco)
        for i, (x, z, lado) in enumerate(((4.8, -11.4, 'o'), (10.2, -11.8, 'l'), (6.3, -13.4, 's'), (8.9, -13.4, 's'))): raiz_de_parede(b, x, z, lado, y2 + 3.2, y2, 0.2, 310 + i, 0.5)
        teia_de_raizes(b, 4.8, 10.4, -13.6, -9.0, y2 + 3.2, 5, 10, 0.12, (0.3, 0.8))
        for i, (nome, x, z, k) in enumerate((('miudo_d', 5.2, -13.2, 1.3), ('miudo_d', 10.0, -13.2, 1.3), ('florsino_b', 6.4, -13.2, 1.0), ('florsino_b', 8.8, -13.2, 1.0), ('samambaia_b', 10.0, -9.7, 0.4))): verde(b, nome, x, y2 + 0.05, z, i * 60, k, luzes=1 if i < 4 else 0, forca=1.6)

    def saida_():
        b = bloco(s['saida'].bloco)
        teia_de_raizes(b, 2.8, 6.0, 6.8, 10.2, 2.9, 4, 11, 0.09, (0.2, 0.5))
    o.depois += [boca_, garganta_, jardim_, bercario_, descida_, ossario_, salao_, camara_, saida_]


lumes = {
    'boca': ((-4.2, 3.9, 4.6, 0.7, 3, 1.8, 9), (-0.4, 3.9, 4.3, 0.7, 3, 1.8, 9)),
    'garganta': ((-3.6, 3.6, 0.4, 0.9, 3, 2.0, 10), (-1.2, 3.2, -2.6, 1.2, 3, 2.0, 10), (-3.4, 2.6, -5.2, 1.5, 3, 2.0, 10), (-1.6, 1.6, -7.2, 1.8, 3, 2.2, 10)),
    'jardim': ((-9.4, -0.9, -5.4, 0.7, 4, 2.0, 10),),
    'bercario': ((-9.2, -0.9, 3.0, 0.7, 3, 1.7, 9),),
    'descida': ((-7.4, -1.7, -12.1, 0.8, 3, 2.0, 10), (-3.6, -2.6, -11.6, 1.1, 3, 2.0, 10), (0.6, -4.0, -12.1, 1.4, 3, 2.2, 10)),
    'ossario': ((-2.2, -5.4, -4.6, 0.4, 4, 2.2, 10),),
    'salao': ((5.2, 3.0, 1.6, 5.7, 4, 3.0, 11), (9.4, 3.0, 1.0, 4.9, 4, 3.0, 11), (7.4, 3.0, -2.4, 6.3, 4, 3.0, 11), (11.4, 3.0, -3.0, 5.9, 4, 3.0, 11), (4.2, 3.0, 4.6, 0.6, 3, 1.8, 8), (12.9, 3.0, 4.2, 2.6, 4, 1.7, 10)),
    'camara': ((7.6, -5.3, -11.6, 0.5, 5, 2.4, 10),),
    'saida': ((4.4, 2.95, 8.4, 0.3, 3, 1.8, 8),)}


def pendura(o, s):
    for i, nome in enumerate(lumes):
        for q, (x, y, z, comp, n, forca, alcance) in enumerate(lumes[nome]):
            teto = s[nome].y + s[nome].h - 0.02
            y, comp = teto, comp + teto - y
            s[nome].luz(x, y - comp - 0.25 - s[nome].y, z, 'TorchGlow', alcance, forca)
            o.depois.append(lambda x=x, y=y, z=z, comp=comp, n=n, k=70 + i * 10 + q, b=s[nome].bloco: ramo_lume(bloco(b), x, y, z, comp, n, k))


def raiz_osso(b, x, y, z, lado, h):
    pts = [(x, y + h, z), (x + 0.03, y + h * 0.98, z + lado * h * 0.35), (x + 0.05, y + h * 0.62, z + lado * h * 0.62), (x + 0.02, y + h * 0.2, z + lado * h * 0.52), (x, y - 0.05, z + lado * h * 0.4)]
    b.k.path(pts, [0.07, 0.085, 0.08, 0.06, 0.03], 7, 'OldBone', (True, True), False)
    b.casco([(x + a, h_, z + lado * h * q) for a in (-0.08, 0.08) for h_, q in ((y, 0.35), (y, 0.62), (y + h * 0.7, 0.62), (y + h * 0.7, 0.45))])


@predio
def ninho_e():
    o = Obra('ninho_e', 'ILHA/')
    o.alcance = 40
    fenda = (6.3, 8.9, -6.55, -5.93)
    leito = [(6.4, -0.6), (6.9, -2.2), (7.9, -3.8), (7.6, -5.9)]
    gira = lambda a: 1.5 + 1.75 * max(0.0, math.cos(math.radians(a - 114))) ** 0.7
    morro = Morro(0, -0.9, 21.3, 7.7, frente_, gira, 0.75, 3, (fenda,), ((leito, 1.1, 0.34),))
    c = o.corpo('gruta', 0, 0, fora='m_musgo', te=1.0)
    s = monta_salas(c)
    cava(o, c, s)
    rampas(o, c, s)
    cova_das_salas(o, c)
    o.ponto(None, 'seco', 'gruta', 0, -14, -1.5, 0, 37, 20, 30)
    o.excecao('NADA SEGURA', 7.6, -8.5, -4.9, 3.5, 'vitoria-regia boia na agua do lago')
    o.excecao('FACE QUE FALTA', 10.1, 11.2, 2.1, 1.5, 'base da pedra, enterrada na encosta')
    o.excecao('FACE QUE FALTA', -4.4, -7.7, -4.9, 0.8, 'caveira oca: o avesso e o ceu da boca e a nuca encostada na raiz')
    o.excecao('PILAR NAO CHEGA NO TETO', 13.7, 2.6, 3.9, 1.5, 'pele de rocha da parede, que emenda na abobada (visto em foto)')
    morro.confere(o)
    confere_cova(o, morro)
    morro.desenha(o)
    agua_do_salao(o, c, s, morro, fenda)
    nascente(o, morro, leito, fenda)
    fachada(o, morro)
    crista(o, morro)
    dentro_(o, c, s)
    pendura(o, s)
    tralha(o, s)
    o.poe('fogueira', 9.6, 16.0)
    o.poe('mato_roupas', 11.7, 17.1, -30, semente=0)
    o.poe('mato_catre', 7.7, 15.0, -20, semente=0)
    mancha(o, 9.6, 16.0, 2.6, 2.4, 'Dirt', 20)
    o.posto(-9.6, 14.6, 0, 'gosma', 12)
    achado(o, 'Camp', 6.6, 14.4)
    achado(o, 'Camp', -4.6, 15.2)
    for x, z in ((0, -14), (-10, -10), (10, -10), (-13, 0), (13, 0), (-10, 8), (10, 8), (0, 6), (0, -5), (-7, -1), (7, -1), (-16, -6), (16, -6), (-17, 6), (17, 6), (-6, -18), (6, -18)): tronco(o, x, z, 4)
    mapa(o, 'MossGreen', 0, -2, 38, 30)
    placas_no_poste(o, 1.6, 17.2, -12, (('GRUTA VERDE', 'PaintGreen', 'EyeWhite', 0), ('A LUZ MORDE', 'PlankLight', 'WoodDark', 5)))
    sitio(o, 'nivelado')
    portao(o, -2.4, 18.6, 0, 4)
    y2 = fundo_
    o.vistas += [('z_caveira', (-5.4, y2 + 1.6, -3.4), (-4.6, y2 + 0.5, -5.0), 18), ('z_quina', (12.6, -1.8, 4.2), (13.9, 2.4, 1.0), 16), ('z_moldura', (-1.4, 1.7, 13.4), (-3.9, 2.4, 11.0), 24), ('z_teto', (6.6, y2 + 1.7, -10.4), (9.6, y2 + 3.2, -12.0), 22), ('z_beira', (-17, 1.7, -19), (-11, 0.4, -14), 24), ('z_soleira', (-1.4, 1.7, 4.6), (-3.6, 0.0, 2.2), 24), ('z_ponte', (8.4, y2 + 1.7, 0.6), (8.0, -2.0, 5.4), 18), ('z_sumidouro', (5.6, y2 + 1.7, -4.6), (3.8, y2 + 0.3, -8.2), 22), ('z_fenda', (10.0, 11.2, -4.0), (7.4, 7.0, -5.6), 20), ('z_nasce', (3.6, 9.6, -2.6), (6.8, 7.4, -0.8), 20), ('z_porta', (6.4, 1.7, 14.6), (4.4, 1.3, 11.2), 20), ('z_figueira', (-9.5, 8.2, 1.0), (-4.2, 8.2, 5.4), 18), ('chegada', (-7, 1.8, 24), (-0.6, 3.0, 8)), ('longe', (30, 9, 44), (0, 3, 0)), ('costas', (-24, 9, -30), (0, 3, 0)), ('alto', (16, 16, 6), (6, 5, -4)), ('boca', (-2.4, 1.75, 17), (-2.2, 1.4, 6), 18), ('garganta', (-2.4, 1.7, 2.0), (-2.4, -3.2, -7), 15), ('garganta_sobe', (-2.2, meio_ + 1.6, -7.9), (-2.4, 1.6, 2), 15), ('salao_a', (3.4, y2 + 1.7, -2.6), (10, y2 + 2.6, 1.5), 14), ('salao_b', (4.4, 1.7, 5.0), (8.5, y2 + 1.5, -6), 14), ('salao_c', (11.4, y2 + 1.7, 2.8), (6.6, y2 + 2.0, -7), 14), ('salao_d', (13.4, -1.8, 4.9), (6.0, -3.5, -3), 14), ('queda', (7.4, y2 + 1.7, -1.0), (7.6, y2 + 3.4, -8), 14), ('atras', (10.8, y2 + 1.7, -7.3), (6, y2 + 1.3, -7.6), 14)]
    o.termina()


if __name__ == '__main__': monta_pedida()
