from LUGAR_ilha_mato_kit import *
import OFICINA_acervo_forma as jardim

corLimo[0] = 'MossGreen'
barro = ('Dirt', 'Soil')
pedra_mato = ('MossRock', 'RockMid')
turmas = {'gosma': ('gosma', 'sapo_cuspidor', 'gosma', 'pulga', 'gosma', 'sapo_cuspidor'), 'pulga': ('pulga', 'coco_bomba', 'pulga', 'brutamonte', 'pulga', 'coco_bomba'), 'brutamonte': ('brutamonte', 'gosma', 'caranguejo_escudeiro', 'gosma', 'brutamonte')}


def bando(o, tema, *lugares, coleira=14):
    for quem, (x, z) in zip(turmas[tema], lugares): o.posto(x, z, math.degrees(math.atan2(x, z)), quem, coleira)


def quem_tentou(o, x, z, yaw=0, semente=0):
    s, c = math.sin(math.radians(yaw)), math.cos(math.radians(yaw))
    o.poe('fogueira', x, z)
    o.poe('mato_roupas', x + 1.7 * c, z - 1.7 * s, yaw, semente=semente)
    o.poe('mato_catre', x - 1.9 * c, z + 1.9 * s, yaw + 10, semente=semente)
    mancha(o, x, z, 2.4, 2.2, 'Dirt', 20 + semente)


def gosma(b, x, y, z, r, seed=1, claro='SlimeLight', escuro='SlimeDark', solido=True, detalhe=2): b.k.blob((x, y, z), r, lambda d: claro if d.y > 0.35 else 'Goo' if d.y > -0.15 else escuro, detalhe, 0.05, seed, True, solido, 1.3)


def poca_gosma(b, x, z, rx, rz, seed=1, cor='Goo', borda='SlimeDark', y=0.035):
    rng, n = random.Random(seed), 20
    f = [rng.uniform(0.75, 1.1) for _ in range(n)]
    pt = lambda i, q, h: (x + math.sin(math.tau * i / n) * rx * f[i % n] * q, y + h, z + math.cos(math.tau * i / n) * rz * f[i % n] * q)
    for i in range(n):
        b.d.quad(pt(i, 1, -y - 0.02), pt(i + 1, 1, -y - 0.02), pt(i + 1, 0.94, 0.05), pt(i, 0.94, 0.05), borda)
        b.d.quad(pt(i, 0.94, 0.05), pt(i + 1, 0.94, 0.05), pt(i + 1, 0.82, 0.03), pt(i, 0.82, 0.03), 'SlimeLight')
        b.d.tri(pt(i, 0.82, 0.03), pt(i + 1, 0.82, 0.03), (x, y + 0.03, z), cor)


def escorre(b, pts, r=0.2, cor='Goo', seed=1):
    pts = [Vector(p) for p in pts]
    raios = [r * (1.25, 1.0, 0.7, 0.85, 0.6)[min(4, i)] for i in range(len(pts))]
    b.k.path(pts, raios, 7, cor, (True, True), True)
    b.k.blob(pts[-1], (r * 0.95, r * 1.35, r * 0.95), 'SlimeLight', 1, 0.05, seed, True)


def ninhada(b, x, y, z, r, n, seed, casca='SlimeLight', nucleo='ToxicGlow', acesa=True):
    rng = random.Random(seed)
    for i in range(n):
        a, d = i * 2.4, r * math.sqrt((i + 0.4) / n)
        s = rng.uniform(0.2, 0.36)
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        (b.g if acesa and i % 2 == 0 else b.k).blob((px, y + s * 0.95, pz), (s * 0.8, s * 1.15, s * 0.8), casca if i % 2 else 'SlimeLight', 1, 0.03, seed + i, True)
        b.d.torneia([(s * 1.05, 0), (s * 0.75, s * 0.35)], 'SlimeDark', 8, (px, y, pz))


def cipos(b, x, y, z, w, h, seed=1):
    rng = random.Random(seed)
    for i in range(max(3, round(w / 0.5))):
        u, cai = x - w / 2 + w * (i + 0.5) / max(3, round(w / 0.5)), h * rng.uniform(0.45, 1.0)
        pts = [Vector((u + 0.08 * math.sin(q * 1.7 + i), y - cai * q / 5, z + 0.09 * (i % 3) + 0.12 * math.sin(math.pi * q / 5))) for q in range(6)]
        b.d.path(pts, 0.03, 4, 'JungleGrassDark', (False, True), False)
        with jardim.dentro(b) as p:
            for q in range(16):
                c = pts[1 + q // 4].lerp(pts[min(5, 2 + q // 4)], (q % 4) / 4)
                jardim.folhaViva(p, c, q * 137.5 + i * 40, rng.uniform(0.14, 0.22), 0.11, ('JungleGrass', 'MossGreen', 'LeafMid', 'JungleGrassDark')[(q + i) % 4], sobe=0.35, cai=1.1, n=3, em='d')


ossada = ('OldBone', 'Bone', 'Bone')


def cores_de(nome): return ossada if nome.startswith(('cranio', 'costela', 'ossinhos', 'vertebra')) else ('JungleGrassDark', 'JungleGrass', 'LeafMid') if nome.startswith(('samambaia', 'musgo', 'capim')) else ('BarkDark', 'BarkGray') if nome.startswith('seca') else None


def planta_fora(o, itens, nome='mata'):
    def faz():
        for peca_, x, z, yaw, s, *resto in itens: flora(bloco('%s_%d_%d' % (nome, round(x / 13), round(z / 13))), peca_, x, resto[0] if resto else o.terreno(x, z), z, yaw, s, luzes=0, solido=peca_.startswith(('rochedo', 'cranio', 'seca')), tintas=6, cores_=cores_de(peca_))
    o.depois.append(faz)


@predio
def ninho_a():
    o = Obra('ninho_a', 'ILHA/')
    c = o.corpo('capela', 0, -3.4, 8, fora=[(0.9, 'faixa_mar'), (None, 'm_cal')], te=0.45, moderno=True, cor_soco='CastleStoneDark')
    y = 0.25
    nave = c.sala('nave', -3.2, 3.2, -5.6, 4.4, y, 4.2, piso='ladrilho', parede='q_branco', cobre=0)
    sac = c.sala('sacristia', 3.6, 7.0, -5.6, -1.4, y, 3.0, piso='ladrilho', parede='q_branco', teto='PlasterWhite', cobre=0.2)
    c.soco(-3.2, 3.2, -5.6, 4.4, -1.4, 0.24, 0.1)
    c.telhado(-3.2, 3.2, -5.6, 4.4, y + 4.2, 2.6, 'z', 'telha_barro', 0.45, tesouras=2.8)
    depois(c, lambda b: agua(b, (7.8, 3.62, -0.8), (7.8, 3.62, -6.3), (3.5, 4.35, -6.3), (3.5, 4.35, -0.8), 'telha_barro', seed=6))
    c.abre('nave', 'fora', 'n', 0, 1.9, 2.8, tipo='arco')
    c.porta('nave', 'sacristia', 'l', -3.4, 1.25, 2.45)
    c.porta('sacristia', 'fora', 'n', 5.4, 1.25, 2.45)
    for u in (-3.6, -0.6, 2.4): c.janela('nave', 'o', u, 1.1, 1.9, 1.3, tipo='janela_arco')
    c.janela('nave', 'l', 1.6, 1.1, 1.9, 1.3, tipo='janela_arco')
    c.janela('sacristia', 'l', -3.6, 1.3, 1.2, 1.0)
    pinta_portas(c, 'ClothBlue', 'PlasterWhite')
    c.solido(-1.5, 1.5, 4.85, 5.35, 4.3, 8.4, 'PlasterWhite', fora=True)

    def sineira(b):
        placa(b, [(-1.75, 8.4), (1.75, 8.4), (0.0, 9.9)], 4.8, 5.4, 'PlasterSky')
        b.k.box((0, 10.35, 5.1), (0.13, 1.1, 0.13), 'WoodDark')
        b.k.box((0, 10.5, 5.1), (0.62, 0.13, 0.13), 'WoodDark')
        b.k.tijolo(-0.65, 5.7, 5.35, 0.65, 7.7, 5.37, 'Soot', sem='t')
        for s in (-1, 1): b.k.tijolo(s * 0.72 - 0.09, 5.6, 5.35, s * 0.72 + 0.09, 7.8, 5.47, 'PlasterSky', sem='t')
        b.k.tijolo(-0.9, 7.7, 5.35, 0.9, 7.9, 5.5, 'PlasterSky', sem='t')
        b.k.rings([[(math.cos(math.tau * i / 10) * r, h, 5.42 + math.sin(math.tau * i / 10) * r * 0.5) for i in range(10)] for r, h in ((0.42, 6.1), (0.36, 6.25), (0.27, 6.8), (0.16, 7.1), (0.05, 7.2))], 'BrassDark', (True, True))
        escrita(b, 'NOSSA SENHORA DAS ÁGUAS', 0, 3.62, 4.87, 0, 0.26, 'ClothNavy')
    depois(c, sineira)
    nave.poe('altar', 0, -4.7, 0)
    for z, k in ((-1.6, 1), (0.2, 1), (2.0, 0)):
        nave.poe('banco_capela', -1.9, z, 180 if k else 160)
    nave.poe('banco_capela', 1.9, -1.6, 180)
    nave.poe('velas_grupo', -2.4, -4.6)
    nave.luz(0, 3.0, -3.0, 'LumeCyan', 10, 1.8)
    nave.luz(0, 2.6, 2.2, 'TorchGlow', 8, 1.1)
    sac.canto('armario', 'sl', 's')
    sac.encosta('mesa_pequena', 'l', -1.85)
    sac.teto('com_globo', 5.3, -3.4, cor='PlasterCream', alcance=7, forca=1.4)
    sac.caixa_saque('farmacia', 's', 4.5)
    sac.saque(5.2, -3.0, 'Church')
    nave.saque(0, -2.6, 'Church')
    nave.saque(-0.2, 1.0, 'Camp')
    nave.posto(0.2, -1.0, 0, 'gosma', 12)

    def tomada(b):
        gosma(b, -2.4, 6.0, -4.6, (2.6, 1.7, 2.9), 3)
        gosma(b, 0.6, 7.0, -3.4, (1.9, 1.0, 2.1), 4)
        gosma(b, -4.3, 1.1, -5.0, (1.7, 2.2, 2.1), 5)
        gosma(b, -4.5, 0.4, -1.6, (1.2, 1.0, 1.4), 6)
        gosma(b, 1.8, 4.3, 5.0, (0.9, 0.8, 0.5), 8, solido=False)
        for i, (x, z, a, e) in enumerate(((-3.9, -2.4, 5.2, 0.9), (-4.05, -0.9, 4.6, 2.1), (-3.95, 1.0, 4.4, 1.2), (-4.1, -4.1, 4.9, 0.4), (3.0, 4.95, 4.0, 1.1), (2.3, 4.98, 4.2, 2.3))): escorre(b, [(x, a, z), (x * 1.02, a - (a - e) * 0.3, z + (0.08 if x > 0 else 0)), (x * 1.03, a - (a - e) * 0.7, z + 0.05), (x * 1.02, e, z)], 0.24 - 0.02 * (i % 3), seed=i)
        for i, (x, z, h) in enumerate(((-2.0, -3.4, 1.5), (1.2, -4.0, 1.1), (-0.8, 0.6, 1.3), (2.2, 0.8, 0.9), (0.6, -2.0, 0.8))): escorre(b, [(x, 5.0, z), (x + 0.05, 4.6, z), (x, 4.45 - h * 0.6, z), (x, 4.45 - h, z)], 0.15, seed=20 + i)
        gosma(b, 2.45, y + 0.3, -4.6, (0.9, 0.8, 1.0), 12)
        gosma(b, 2.5, y + 0.2, 3.5, (0.8, 0.6, 0.9), 14)
        poca = lambda *a, **k: poca_gosma(b, *a, y=y + 0.03, **k)
        poca(0.3, -0.6, 1.5, 2.2, 5)
        ninhada(b, -2.2, y, -3.3, 0.7, 7, 31)
        ninhada(b, 2.3, y, 1.6, 0.6, 5, 41)

    def tomada_fora():
        b = bloco('gosma_telhado')
        with b.frame(c.x, c.y0, c.z, c.yaw): tomada(b)
    o.depois.append(tomada_fora)

    def fora():
        b = bloco('gosmas')
        for i, (x, z, rx, rz) in enumerate(((-7.6, 4.6, 2.6, 1.9), (6.4, 7.0, 2.2, 1.7), (-9.6, -7.2, 2.2, 2.6), (1.4, 9.0, 1.7, 1.3), (11.2, -2.6, 1.8, 2.2))): poca_gosma(b, x, z, rx, rz, i + 1)
        for i, (x, z, r) in enumerate(((-8.8, 5.6, 1.0), (7.6, 7.8, 0.8), (-11.0, -6.0, 1.5), (12.4, -4.0, 1.2), (-10.2, -9.0, 1.0), (3.4, -13.6, 1.3))): gosma(b, x, r * 0.35, z, (r, r * 0.85, r * 1.1), 50 + i)
        for i, (x, z, n) in enumerate(((-6.8, 3.6, 7), (5.4, 6.6, 6), (-9.0, -8.2, 8), (10.4, -1.4, 6), (6.0, -12.0, 7))):
            ninhada(b, x, 0.02, z, 0.95, n, 60 + i * 9)
            if i % 2 == 0: luz(b, x, 1.3, z, 'LumeCyan', 8, 1.5, 0.04, 0.5)
        for i, (x, z, a) in enumerate(((-12.6, 1.2, 40), (9.6, 4.0, -30), (-4.6, 8.4, 10))):
            with b.frame(x, 0, z, a, (i - 1) * 5, 6):
                b.k.tijolo(-0.07, -0.2, -0.07, 0.07, 1.25, 0.07, 'WoodDark')
                b.k.tijolo(-0.36, 0.78, -0.06, 0.36, 0.92, 0.06, 'WoodDark')
    o.depois.append(fora)
    quem_tentou(o, 8.4, 11.4, 30, 0)
    o.caixa(None, 'roupas', -5.6, 9.6, 150)
    o.caixa(None, 'ferramentas', 9.4, -8.8, -60)
    bando(o, 'gosma', (-6.4, 7.0), (4.4, 9.6), (10.0, 1.2), (-9.4, -1.6), (6.8, -11.2))
    for q in ((-3.4, 6.8), (3.6, 6.4), (11.6, 1.8), (-8.0, -10.6), (5.0, 12.4)): achado(o, 'Camp', *q)
    coloca(o, ('p_arvore_rua', -13.4, 8.4, 0, {'semente': 2}), ('p_arvore_rua', 13.6, 8.0, 0, {'semente': 0}))
    planta_fora(o, (('seca_a', -14.4, -3.4, 0, 0.8), ('seca_b', 14.2, -9.4, 90, 0.8)))
    tora_caida(o, -5.6, -14.2, 60, 4.2)
    for x, z in ((0, -6), (0, 0), (6, -6)): tronco(o, x, z, 4)
    mapa(o, 'Goo', 0, -2, 18, 18)
    o.calcada([(0.4, 14.5), (0.2, 6.4)], 1.7)
    sitio(o, 'nivelado')
    portao(o, 0.6, 15.6, 0, 4)
    o.vistas += [('chegada', (-7, 1.8, 17.5), (0, 3.4, -2)), ('longe', (26, 6, 42), (0, 4, 0)), ('nave', (0.2, 1.95, 4.0), (-0.4, 2.4, -7), 15), ('costas', (-13, 2.2, -13), (0, 3.6, -4))]
    o.termina()


@predio
def ninho_b():
    o = Obra('ninho_b', 'ILHA/')
    c = o.corpo('toca', 0, -3.0, fora='m_terra', te=1.3)
    op = dict(piso='batido', parede='m_terra', teto='Dirt', cobre=1.2)
    sala = c.sala('sala', -4.4, 3.6, -5.4, 2.0, 0.06, 3.7, **op)
    fundo = c.sala('despensa', 4.9, 8.4, -4.8, -1.2, 0.06, 3.0, **op)
    c.abre('sala', 'fora', 'n', -1.4, 2.6, 2.9, 'vao')
    c.abre('sala', 'despensa', 'l', -3.2, 1.9, 2.6, 'vao')
    c.abre('despensa', 'fora', 'n', 6.8, 1.9, 2.6, 'vao')
    for s, raio, quina in ((sala, (2.4, 1.6), 1.0), (fundo, (1.3, 1.0), 0.5)): escava(o, s, raio, quina, 0.2, 0.16, 0.72, tons=('Dirt', 'Soil', 'Mud'), brita_=0.4, baixo=0.22)

    testeira(o, 2, 1, (-5.7, 4.9, -0.1, 4.9, -3, 0.315), ((-2.7, -0.1), (0.06, 2.96)), 4, tons=('Dirt', 'Soil', 'Mud'))
    testeira(o, 2, 1, (4.95, 9.7, -0.1, 4.2, -5, -2.885), ((5.85, 7.75), (0.06, 2.66)), 5, tons=('Dirt', 'Soil', 'Mud'))

    def morro():
        b = bloco('morro')
        rng = random.Random(8)
        alto = lambda x, z: 5.0 if x < 4.4 else 4.2
        colina(b, -6.0, 9.9, -9.9, 0.4, alto, (('n', -1.4, 1.9), ('n', 6.8, 1.6)), 9, pico=8.2, verde=0.62, tons=barro)
        for i in range(16):
            a = rng.uniform(0, math.tau)
            x, z = 1.9 + math.cos(a) * rng.uniform(2, 6.5), -4.8 + math.sin(a) * rng.uniform(1, 3.6)
            capim(bloco('grama'), x, 7.2 - 0.05 * ((x - 1.9) ** 2 + (z + 4.8) ** 2), z, 0.7, 6, i, 0.5, mata)
        for i in range(5): raiz(b, [(-2.6 + i * 0.6, 3.9, 0.55), (-2.65 + i * 0.6 + rng.uniform(-0.1, 0.1), 3.3, 0.75), (-2.6 + i * 0.6 + rng.uniform(-0.15, 0.15), rng.uniform(2.5, 2.95), 0.6)], 0.05, 'RootDark')
    o.depois.append(morro)

    def buraco(b, x, z, r, seed):
        rng, n = random.Random(seed), 9
        for i in range(n):
            a = math.tau * i / n
            if math.cos(a - math.atan2(-x, -z)) > 0.72: continue
            pedregulho(b, (x + math.sin(a) * r * 1.15, 0.12, z + math.cos(a) * r * 1.15), (r * 0.55, r * rng.uniform(0.5, 0.8), r * 0.5), seed * 20 + i, 14, tons=barro, solido=i % 2 == 0, verde=0.3)
        b.d.pol([(x + math.sin(math.tau * i / 12) * r * 0.95, 0.06, z + math.cos(math.tau * i / 12) * r * 0.95) for i in range(12)], 'Soot')
        b.d.pol([(x + math.sin(math.tau * i / 12) * r * 1.5, 0.035, z + math.cos(math.tau * i / 12) * r * 1.5) for i in range(12)], 'Soil')

    def dentro():
        b = bloco('ossos')
        for i, (x, z, r) in enumerate(((-9.6, 4.6, 0.9), (8.8, 5.6, 1.0), (-10.8, -6.8, 1.0), (13.0, -8.4, 0.9), (2.8, 10.6, 0.8), (-6.2, 11.0, 0.9))): buraco(b, x, z, r, i + 1)
        for nome, x, z, yaw, s in (('cranio_a', 3.9, 3.4, -30, 0.5), ('costela_a', -7.4, 8.0, 40, 0.42), ('ossinhos_a', -3.2, -6.8, 0, 1.0), ('ossinhos_a', 1.8, -3.8, 60, 1.0), ('ossinhos_a', 7.4, 8.8, 20, 1.1), ('vertebra_a', -6.2, 3.6, 70, 0.6), ('ossinhos_a', -9.0, 0.2, 90, 1.0), ('costela_b', 11.2, 1.8, -50, 0.4)): flora(b, nome, x, 0.03, z, yaw, s, luzes=0, solido=nome.startswith('cranio'), tintas=5, cores_=ossada)
        for i in range(12):
            a = i * 0.55
            raiz(b, [(-0.4 + math.cos(a) * 2.4, 3.95, -4.7 + math.sin(a) * 2.2), (-0.4 + math.cos(a) * 2.2, 3.3, -4.7 + math.sin(a) * 2.0), (-0.3 + math.cos(a) * 2.3, 2.9 - 0.2 * (i % 3), -4.6 + math.sin(a) * 1.9)], 0.05, 'RootDark')
        for x, z in ((-2.6, -7.0), (2.2, -5.0)): luz(b, x, 1.9, z, 'TorchGlow', 8, 1.5)
        luz(b, 6.6, 2.0, -6.0, 'TorchGlow', 7, 1.4)
        for i, (x, z) in enumerate(((-3.5, 0.95), (0.9, 0.95))):
            b.k.tube((x, -0.2, z), (x + 0.1, 2.3, z + 0.1), 0.06, 0.04, 6, 'BarkDark', solid=True)
            dupla(b.k, [(x - 0.35, 2.2, z + 0.12), (x + 0.4, 2.15, z + 0.12), (x + 0.3, 1.5, z + 0.2), (x + 0.05, 1.7, z + 0.2), (x - 0.25, 1.35, z + 0.2)], ('ClothRed', 'ClothYellow')[i])
    o.depois.append(dentro)
    sala.poe('mato_ovos', -3.1, -3.6, 0, semente=0)
    sala.poe('mato_ovos', 2.5, -1.0, 40, semente=1)
    sala.poe('mato_ovos', -3.4, -0.8, 70, semente=1)
    sala.poe('mato_roupas', 0.0, -4.4, 0, semente=0)
    sala.poe('mato_roupas', 2.2, 0.8, 80, semente=2)
    sala.poe('lampiao', -1.0, -3.0)
    sala.luz(-0.6, 2.2, -1.8, 'TorchGlow', 9, 1.6)
    fundo.luz(6.6, 1.9, -3.0, 'TorchGlow', 7, 1.4)
    o.caixa(fundo, 'roupas', 7.5, -4.0, -40)
    o.caixa(None, 'mercado', -8.2, 12.2, 160)
    o.caixa(None, 'ferramentas', 11.4, 4.0, -100)
    sala.saque(0.6, -1.4, 'Clothing')
    sala.saque(-1.6, -4.4, 'Camp')
    fundo.saque(6.0, -4.2, 'Camp')
    bando(o, 'pulga', (-7.6, 6.0), (6.2, 7.4), (0.4, 7.6), (9.4, 3.2), (-9.8, 2.6))
    sala.posto(-0.8, -1.0, 0, 'coco_bomba', 10)
    for q in ((-4.6, 4.8), (4.6, 5.4), (-11.4, 7.0), (10.6, 8.6), (0.6, 13.0), (-12.4, -3.0)): achado(o, 'Camp', *q)
    quem_tentou(o, 9.0, 12.4, -20, 1)
    coloca(o, ('mato_roupas', -4.8, 7.8, 30, {'semente': 2}), ('mato_ovos', -11.6, 1.2, 0, {'semente': 0}), ('p_arvore_rua', -13.8, 10.0, 0, {'semente': 0}), ('p_arvore_rua', 14.4, 0.2, 0, {'semente': 2}), ('mato_bananeira', -13.4, -9.8, 0))
    mancha(o, 0.6, 5.6, 7.4, 5.2, 'Dirt', 25)
    mato(o, (-14.0, 4.0, 1.1), (13.6, 6.8, 1.0), (-4.0, 13.4, 1.0), (4.8, 14.0, 1.0), (14.0, -12.0, 1.1))
    for x, z in ((-3, -5), (2, -7), (7, -6)): tronco(o, x, z, 4)
    mapa(o, 'Dirt', 1.5, -4.8, 17, 13)
    placas_no_poste(o, -2.6, 14.8, 10, (('VOLTE', 'PlankLight', 'ClothRed', -6), ('ELAS PULAM', 'PlankDark', 'PlasterCream', 5)))
    sitio(o, 'nivelado')
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('chegada', (6, 1.8, 17.5), (0, 2.4, -2)), ('longe', (-26, 6, 42), (0, 3, 0)), ('boca', (-1.0, 1.75, 5.4), (-1.4, 1.5, -3)), ('fundo', (2.6, 1.75, -1.4), (-2.6, 1.0, -8), 15)]
    o.termina()


def amassa(b, i, x, y, z, yaw=0, alto=0.5, pitch=0, roll=0):
    with b.frame(x, y, z, yaw, pitch, roll):
        b.pilha.append(b.pilha[-1] @ Matrix.Diagonal((1.06, alto, 0.94, 1.0)))
        desenha(b, 'p_carcaca_carro', 0, 0, 0, 0, i)
        b.pilha.pop()


@predio
def ninho_c():
    leve('p_carcaca_carro', 0.55)
    leve('mato_pneus', 0.5)
    o = Obra('ninho_c', 'ILHA/')
    giro_ = lambda a, r: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r)

    def ferro_velho():
        b, rng = bloco('ferro_velho'), random.Random(4)
        for i, a in enumerate((38, 72, 108, 142, 176, 214, 250, 290, 326)):
            x, z = giro_(a, 11.2)
            g = bloco('carros_%d' % (i // 2))
            amassa(g, i % 4, x, 0, z, a + 90 + rng.uniform(-7, 7), rng.uniform(0.62, 0.8))
            if i in (1, 4, 7): amassa(g, (i + 1) % 4, x * 1.02, 1.8, z * 1.02, a + 90 + rng.uniform(-5, 5), 0.52, 0, rng.uniform(-3, 3))
            if i in (1, 3, 4, 6, 7): amassa(g, (i + 2) % 4, x * 1.01, 0.98, z * 1.01, a + 90 + rng.uniform(-6, 6), rng.uniform(0.5, 0.62), 0, rng.uniform(-4, 4))
        with b.frame(4.2, 0.12, -3.05, 40, -62): desenha(b, 'p_carcaca_carro', 0, 0, 0, 0, 3)
        x, z = giro_(180, 7.4)
        for s in (-1, 1): b.k.tube((s * 2.6, -0.3, z - 0.4), (s * 2.6, 4.6, z - 0.4), 0.13, 0.1, 8, 'Rust', solid=True)
        b.k.tube((-3.0, 4.5, z - 0.4), (3.0, 4.5, z - 0.4), 0.1, None, 8, 'Rust')
        for i in range(5):
            px = -2.0 + i
            b.d.tube((px, 4.45, z - 0.4), (px, 3.6 - 0.25 * (i % 2), z - 0.4), 0.02, None, 4, 'SteelGrayDark')
            b.k.rings([[(px + math.cos(math.tau * k / 12) * r, 3.25 - 0.25 * (i % 2) + math.sin(math.tau * k / 12) * r, z - 0.4 + w) for k in range(12)] for r, w in ((0.19, -0.09), (0.35, -0.09), (0.35, 0.09), (0.19, 0.09), (0.19, -0.09))], ('Rubber', 'SteelGrayLight')[i % 2], (False, False))
        flora(b, 'cranio_a', 0, 4.55, z - 0.4, 0, 0.42, luzes=0, solido=False, tintas=4, cores_=ossada)
        for i, a in enumerate((20, 58, 92, 160, 198, 232, 270, 308, 344)):
            q = giro_(a, 13.6 if i % 2 else 9.0)
            if a in (20, 344): q = giro_(a, 11.0)
            desenha(bloco('pneus_%d' % (i // 3)), 'mato_pneus', q[0], 0, q[1], a * 1.7, i)
        for i, a in enumerate((52, 128, 236, 304)):
            q = giro_(a, 7.6)
            with b.frame(q[0], 0, q[1], a):
                b.k.tube((0, 0, 0), (0, 0.88, 0), 0.3, None, 11, ('Rust', 'ClothBlue')[i % 2], (False, True), False)
                b.solido(-0.27, 0, -0.27, 0.27, 0.88, 0.27)
                for h in (0.3, 0.6): b.d.tube((0, h - 0.02, 0), (0, h + 0.02, 0), 0.32, None, 11, 'SteelGrayDark', (False, False))
                for k in range(6): b.g.blob((math.cos(k * 1.05) * 0.14, 0.92, math.sin(k * 1.05) * 0.14), 0.1, ('Fire', 'Ember')[k % 2], 0, 0.2, k)
                luz(b, 0, 1.5, 0, 'Fire', 9, 1.7, 0.12, 3)
        b.k.tube((3.4, -0.3, -2.8), (3.4, 3.9, -2.8), 0.1, 0.08, 7, 'Rust', solid=True)
        b.k.tube((3.4, 3.8, -2.8), (1.8, 3.9, -2.8), 0.07, None, 6, 'Rust')
        b.d.tube((1.9, 3.88, -2.8), (1.9, 2.7, -2.8), 0.02, None, 4, 'SteelGrayDark')
        b.k.rings([[(1.9 + math.cos(math.tau * k / 10) * r, h, -2.8 + math.sin(math.tau * k / 10) * r) for k in range(10)] for r, h in ((0.1, 2.72), (0.27, 2.6), (0.3, 1.5), (0.24, 1.15))], 'TimberRed', (True, True))
        b.solido(1.65, 1.15, -3.05, 2.15, 2.7, -2.55)
    o.depois.append(ferro_velho)
    p = o.corpo('trono', 0, -7.6, fora='chapa', te=0.2, alto=True, moderno=True)
    alto = p.sala('trono', -2.3, 2.3, -1.6, 1.6, 1.52, ceu=True, piso='grade', laje=0.2)
    for x in (-1.6, 1.6): p.solido(x - 0.6, x + 0.6, -1.4, 1.4, -0.3, 1.32, 'Rust')
    p.solido(-1.0, 1.0, -1.3, 1.1, -0.3, 1.32, 'MetalPlateDark')
    p.escada('fora', 'trono', 0, 1.6 + 2.1, 's', 1.8, material='ferro', guarda=None)
    alto.poe('sofa_saguao', 0, -0.95, 0, semente=0)
    alto.saque(-1.7, 0.6, 'Camp')
    o.caixa(alto, 'ferramentas', 1.6, 0.8, -140)
    g = o.corpo('barraco', -4.8, -14.0, 14, fora='m_zinco_parede', te=0.15, moderno=True, alto=True)
    sala = g.sala('barraco', -2.2, 2.2, -1.7, 1.7, 0.12, 2.7, piso='cimento_liso', parede='m_zinco_parede', teto='Rust', laje=0.4, cobre=0.1)
    g.telhado(-2.2, 2.2, -1.7, 1.7, 2.92, 0.9, 'x', 'm_zinco', 0.35)
    g.abre('barraco', 'fora', 'l', 0.2, 1.5, 2.45, tipo='vao')
    g.abre('barraco', 'fora', 'n', -0.8, 1.4, 2.45, tipo='vao')
    sala.encosta('bancada_oficina', 's', -0.6)
    sala.luz(0, 2.1, 0, 'TorchGlow', 7, 1.4)
    sala.caixa_saque('mercado', 's', 1.4)
    sala.saque(0.9, 0.7, 'Garage')
    o.caixa(None, 'roupas', 6.4, 5.2, -130)
    mancha(o, 0, 0, 10.4, 10.4, 'Dirt', 25, n=30)
    mancha(o, 0.4, 0.6, 4.4, 4.0, 'Soil', 26)
    planta_fora(o, (('ossinhos_a', 2.6, 2.4, 0, 1.2), ('ossinhos_a', -3.4, -2.0, 60, 1.2), ('costela_a', -5.4, 4.0, 30, 0.42)), 'ossos')
    bando(o, 'brutamonte', (1.2, -1.6), (-5.2, 1.0), (5.4, 1.4), (-1.6, 6.2), (-3.4, -5.0))
    for q in ((4.4, -4.6), (-6.0, -3.4), (2.6, 5.8), (-3.8, 3.0), (7.0, -1.4), (0.4, 13.0), (-7.6, 5.4)): achado(o, 'Camp', *q)
    quem_tentou(o, 9.2, 13.4, 200, 2)
    placas_no_poste(o, -3.2, 14.6, 12, (('OFICINA DO NECO', 'PlasterCream', 'ClothNavy', 0), ('ELE NÃO SAI', 'Rust', 'EyeWhite', -7)))
    coloca(o, ('p_arvore_rua', -14.2, 9.4, 0, {'semente': 2}), ('p_arvore_rua', 15.0, -7.4, 0, {'semente': 0}))
    for a in range(20, 341, 40): tronco(o, *giro_(a, 11.2), 3)
    mapa(o, 'Rust', 0, 0, 22, 22)
    sitio(o, 'nivelado')
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('chegada', (4.5, 1.8, 18), (0, 2.2, -2)), ('longe', (-26, 7, 42), (0, 2.4, 0)), ('arena', (4.6, 1.8, 5.6), (-1, 1.8, -8)), ('trono', (0.6, 3.2, -7.0), (0, 1.0, 8))]
    o.termina()


@predio
def ninho_d():
    o = Obra('ninho_d', 'ILHA/')
    lagoas = ((-1.0, -1.0, 8.4, 7.2), (6.6, 4.6, 3.8, 3.2), (-8.2, 5.6, 3.4, 2.8))

    def lama():
        b, rng = bloco('lama'), random.Random(6)
        for i, (x, z, rx, rz) in enumerate(lagoas):
            n = 28
            f = [1 + 0.1 * math.sin(k * 1.7 + i) + rng.uniform(-0.05, 0.05) for k in range(n)]
            pt = lambda k, q, h: (x + math.sin(math.tau * k / n) * rx * f[k % n] * q, h, z + math.cos(math.tau * k / n) * rz * f[k % n] * q)
            faixas_ = ((1.16, -0.03, 'Dirt'), (1.06, 0.13, 'Dirt'), (0.98, 0.1, 'Soil'), (0.9, 0.045, 'Mud'), (0.5, 0.05, 'Mud'))
            for (q0, h0, _), (q1, h1, cor) in zip(faixas_, faixas_[1:]):
                for k in range(n):
                    b.k.quad(pt(k, q0, h0 + i * 0.007), pt(k + 1, q0, h0 + i * 0.007), pt(k + 1, q1, h1 + i * 0.007), pt(k, q1, h1 + i * 0.007), cor if (k + int(q1 * 10)) % 9 else 'Soil')
            for k in range(n): b.k.tri(pt(k, 0.5, 0.05 + i * 0.007), pt(k + 1, 0.5, 0.05 + i * 0.007), (x, 0.055 + i * 0.007, z), 'Mud')
            for k in range(round(rx * 3)):
                a, d = rng.uniform(0, math.tau), rng.uniform(0.15, 0.8)
                r = rng.uniform(0.1, 0.32)
                b.d.blob((x + math.sin(a) * rx * d, 0.04, z + math.cos(a) * rz * d), (r, r * 0.6, r), ('Mud', 'Soil', 'Dirt')[k % 3], 1, 0.02, k + i * 40, True)
    o.depois.append(lama)

    def atolado():
        b = bloco('atolado')
        with b.frame(-1.6, -0.42, -0.6, 32, 13, -11): desenha(b, 'mato_trator', 0, 0, 0)
        with b.frame(6.4, -0.32, 4.2, -60, -12, 9): desenha(b, 'carroca', 0, 0, 0)
        for i, (x, z, h) in enumerate(((-0.4, 1.6, 0.5), (-3.2, -2.4, 0.6), (0.6, -2.2, 0.42), (5.4, 5.6, 0.36))): b.k.blob((x, -0.02, z), (h * 2.2, h, h * 1.8), 'Mud', 1, 0.12, i, True)
        b.d.path([(0.5, 0.75, 1.6), (2.6, 0.4, 5.0), (3.2, 0.9, 8.6)], 0.035, 5, 'Rope', (False, False), True)
        b.k.tube((3.2, -0.3, 8.7), (3.1, 1.3, 8.8), 0.13, 0.1, 7, 'BarkDark', solid=True)
        rng = random.Random(2)
        for i in range(17):
            t = i / 16
            x, z = -9.8 + 7.0 * t, 1.6 - 9.6 * t + 1.2 * math.sin(t * 3)
            with b.frame(x, 0.15 + rng.uniform(-0.02, 0.03), z, -36 + rng.uniform(-9, 9), 0, rng.uniform(-3, 3)):
                b.k.tijolo(-0.75, -0.12, -0.24, 0.75, 0.03, 0.24, ('PlankDark', 'DeadWood', 'PlankLight')[i % 3])
                b.solido(-0.75, -0.2, -0.32, 0.75, 0.03, 0.32)
        for i, (x, z, a) in enumerate(((9.6, -2.4, 20), (10.4, -4.6, 5), (10.2, -6.8, -8), (9.0, -8.8, -30))):
            with b.frame(x, 0, z, a, 0, (6, -9, 14, -5)[i]): b.k.tube((0, -0.3, 0), (0, 1.25, 0), 0.075, 0.06, 6, 'BarkDark', solid=True)
        for h in (0.5, 0.95): b.d.path([(9.6, h, -2.4), (10.4, h - 0.1, -4.6), (10.2, h - 0.2, -6.8), (9.0, h - 0.05, -8.8)], 0.02, 4, 'Rust', (False, False), False)
    o.depois.append(atolado)
    c = o.corpo('palafita', -2.0, -10.6, 6, fora='m_ripa_amarela', te=0.18, alto=True, moderno=True)
    y = 1.15
    casa = c.sala('casa', -3.0, 2.2, -2.2, 1.8, y, 2.7, piso='tabua', parede='q_ripa_mar', teto='PlankDark', laje=0.25, cobre=0.12)
    var = c.sala('varanda', -3.0, 4.2, 1.98, 3.7, y, ceu=True, piso='tabua', laje=0.22)
    c.telhado(-3.0, 2.2, -2.2, 1.8, y + 2.82, 1.4, 'x', 'm_zinco', 0.5)
    c.escada('fora', 'varanda', 5.74, 2.85, 'o', 1.5, material='madeira', guarda=None)
    c.porta('casa', 'varanda', 'n', 1.0, 1.3, 2.45)
    c.janela('casa', 'n', -1.5, 1.6, 1.2, 0.95)
    c.janela('casa', 'o', -0.2, 1.5, 1.2, 0.95)
    c.janela('casa', 's', 0.2, 1.7, 1.2, 0.95)
    c.guardas.append(('madeira', [[(4.1, y, 3.55), (4.1, y, 3.6), (-2.9, y, 3.6), (-2.9, y, 2.1)]]))
    for x in (-2.8, 0, 2.0, 3.85):
        for z in (-2.1, 1.7, 3.5):
            if x == 3.85 and z == -2.1: continue
            c.solido(x - 0.1, x + 0.1, z - 0.1, z + 0.1, -0.6, y - 0.22, 'BarkDark')
    pinta_portas(c, 'ClothBlue', 'PlasterWhite')
    casa.canto('cama_solteiro', 'so', 's')
    casa.canto('fogao_gas', 'sl', 's', semente=2)
    casa.encosta('mato_roupas', 'l', -0.4, semente=1)
    casa.poe('mesa_pequena', -0.5, 0.0)
    lustra(casa, ((-0.4, -0.3),))
    casa.saque(-1.2, 0.9, 'Kitchen')
    casa.saque(0.6, -0.6, 'Bedroom')
    casa.caixa_saque('mercado', 'o', 1.18)
    var.luz(0.6, 2.2, 2.8, 'TorchGlow', 9, 1.5)
    o.caixa(None, 'ferramentas', 9.4, 9.6, -140)
    o.caixa(None, 'roupas', -11.4, 9.0, 130)
    bando(o, 'pulga', (3.6, -3.4), (-6.8, 1.0), (4.8, 8.8), (0.6, 5.4), (-10.6, 7.6), (9.2, 1.0))
    for q in ((1.4, 3.4), (-4.8, -4.2), (7.4, 7.4), (-9.0, 9.4), (11.6, 5.4), (3.0, -7.2), (-4.4, 8.2)): achado(o, 'Camp', *q)
    planta_fora(o, (('seca_a', -13.6, -6.6, 0, 0.9), ('seca_b', 13.4, -10.4, 50, 0.9), ('ossinhos_a', 2.4, -0.6, 0, 1.2, 0.08)))
    coloca(o, ('mato_ovos', -7.6, 8.8, 0, {'semente': 1}), ('mato_ovos', 8.4, 7.4, 0, {'semente': 1}), ('mato_ovos', 6.0, -6.8, 0, {'semente': 0}), ('p_arvore_rua', -14.2, 11.0, 0, {'semente': 0}))
    quem_tentou(o, 0.6, 12.4, 160, 1)
    poste(o, 4.4, 11.6, 180, False)
    juncos(o, (-10.0, -3.4, 1.3), (8.8, -0.6, 1.1), (-5.2, 8.2, 0.9), (-11.8, 3.6, 1.2), (10.8, 3.4, 1.0), (4.0, -8.8, 1.0))
    tora_caida(o, 13.0, 9.2, 40, 4.6)
    placas_no_poste(o, -3.2, 14.8, 14, (('ESTRADA DO BREJO', 'PlasterCream', 'WoodDark', 9), ('ATOLEIRO', 'BlossomYellow', 'Black', -6)))
    mato(o, (-12.8, 0.4, 1.1), (12.6, 0.0, 1.1), (6.8, 13.4, 1.0), (-7.6, 13.0, 1.0), (4.4, -13.6, 1.1))
    for x, z in ((-2, -10), (-1, -1), (6.6, 4.6), (-8, 5.6)): tronco(o, x, z, 4)
    mapa(o, 'Mud', -1, -1, 17, 15)
    sitio(o, 'nivelado')
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('chegada', (7, 2.2, 17.5), (-0.6, 1.4, -2)), ('longe', (26, 8, 42), (0, 2, 0)), ('trator', (3.6, 1.7, 4.0), (-1.6, 0.9, -0.8)), ('pinguela', (-10.6, 1.9, 3.4), (-2, 1.4, -9))]
    o.termina()


@predio
def ninho_e():
    o = Obra('ninho_e', 'ILHA/')
    c = o.corpo('gruta', 0, -2.6, fora='m_musgo', te=1.5)
    op = dict(piso='batido', parede='m_musgo', teto='MossRock', cobre=1.4)
    tons_ = ('MossRock', 'RockMid', 'RockDark')
    sala = c.sala('salao', -5.4, 4.6, -7.2, 1.6, 0.06, 4.8, **op)
    lado = c.sala('nicho', 6.1, 9.8, -4.4, -0.4, 0.06, 3.3, **op)
    c.abre('salao', 'fora', 'n', -1.0, 3.2, 3.2, 'vao')
    c.abre('salao', 'nicho', 'l', -2.4, 2.0, 2.7, 'vao')
    c.abre('nicho', 'fora', 'n', 8.0, 2.0, 2.7, 'vao')
    for s, raio, quina in ((sala, (2.8, 1.9), 1.2), (lado, (1.4, 1.1), 0.6)): escava(o, s, raio, quina, 0.22, 0.17, 0.72, tons=tons_, brita_=0.5, baixo=0.24)

    testeira(o, 2, 1, (-6.9, 6.1, -0.1, 6.2, -3, 0.515), ((-2.6, 0.6), (0.06, 3.26)), 4, tons=tons_)
    testeira(o, 2, 1, (6.15, 11.3, -0.1, 4.7, -5, -1.485), ((7.0, 9.0), (0.06, 2.76)), 5, tons=tons_)

    def morro():
        b = bloco('morro')
        colina(b, -7.0, 11.4, -11.6, 0.2, lambda x, z: 6.4 if x < 5.4 else 4.8, (('n', -1.0, 2.3), ('n', 8.0, 1.7)), 12, pico=10.8, verde=0.95, tons=pedra_mato)
        for i, (x, z, r) in enumerate(((-9.6, 3.4, 1.3), (3.7, 1.9, 1.3), (12.8, 2.0, 1.2), (-11.0, -6.0, 1.8), (13.4, -8.2, 1.7))): pedregulho(b, (x, r * 0.4, z), (r * 1.15, r, r), 400 + i, 20, tons=pedra_mato, verde=0.9)
        for i, (x, y, z, yaw, w, h) in enumerate(((-3.4, 4.6, 1.15, 0, 1.6, 2.2), (1.7, 4.8, 1.1, 0, 1.5, 2.4), (5.7, 4.4, 0.9, 0, 1.4, 2.0), (10.6, 4.0, 1.0, 0, 1.2, 1.8))): cipos(b, x, y, z, w, h, i + 1)
        rng = random.Random(3)
        for i in range(14):
            x, z = rng.uniform(-6, 10), rng.uniform(-10, -1.5)
            raio_ = max(abs(x - 2.2) / 9.2, abs(z + 5.7) / 5.9)
            capim(bloco('grama'), x, 7.4 + 3.0 * max(0, 1 - raio_ ** 1.6) - 0.5, z, 0.8, 6, i, 0.55, mata)
    o.depois.append(morro)

    def brilha():
        b = bloco('brilho')
        for i, (nome, x, z, yaw, s) in enumerate((('miudo_a', -4.6, -8.6, 0, 1.3), ('miudo_b', -4.9, -4.4, 40, 1.3), ('miudo_c', 3.6, -8.9, 0, 1.2), ('jovem_a', -3.6, -9.0, 0, 0.7), ('bufa_a', 3.7, -3.9, 90, 0.7), ('samambaia_a', -4.7, -1.9, 0, 0.6), ('samambaia_b', 3.9, -1.7, 90, 0.55), ('miudo_d', 8.9, -6.4, 0, 1.3), ('miudo_a', 6.8, -6.3, 60, 1.1), ('orelha_a', 0.2, -9.5, 0, 0.7))): flora(b, nome, x, 0.05, z, yaw, s, 'medio', solido=False, cores_=cores_de(nome), luzes=1 if i in (0, 2, 7) else 0, forca=1.3)
        rng = random.Random(7)
        for i in range(46):
            lado_ = i % 4
            u, h = rng.uniform(-0.9, 0.9), rng.uniform(0.5, 3.0)
            p = {0: (-0.4 + u * 4.2, h, -9.55), 1: (-5.15, h, -5.4 + u * 3.4), 2: (4.35, h, -6.9 + u * 1.8), 3: (-3.9 + abs(u) * 0.8, h, -1.25)}[lado_]
            r = rng.uniform(0.07, 0.18)
            b.g.blob(p, (r * (0.4 if lado_ in (1, 2) else 1), r, r * (0.4 if lado_ in (0, 3) else 1)), ('BorealGreen', 'LumeTeal', 'SlimeLight')[i % 3], 0, 0.15, i)
        for i in range(13):
            x, z = rng.uniform(-3.6, 2.8), rng.uniform(-8.4, -2.4)
            h = rng.uniform(0.5, 1.3)
            b.d.path([(x, 4.9, z), (x + 0.06, 4.7 - h * 0.5, z), (x, 4.7 - h, z + 0.05)], [0.04, 0.03, 0.015], 4, 'MossGreen', (False, True), False)
            b.g.blob((x, 4.65 - h, z + 0.05), 0.06, 'BorealGreen', 0)
        luz(b, -2.6, 2.6, -7.0, 'BorealGreen', 11, 2.1, 0.03, 0.4)
        luz(b, 2.2, 2.6, -4.2, 'LumeTeal', 10, 1.7, 0.03, 0.5)
        luz(b, 8.0, 1.9, -5.0, 'BorealGreen', 8, 1.5, 0.03, 0.4)
    o.depois.append(brilha)

    def fonte():
        b = bloco('fonte')
        x, z, r = 1.9, -7.6, 1.75
        n = 14
        for i in range(n):
            a = math.tau * i / n
            pedregulho(b, (x + math.sin(a) * r, 0.1, z + math.cos(a) * r), (0.42, 0.27, 0.34), 500 + i, 12, (math.degrees(a), 0, 0), tons=pedra_mato, verde=0.6, solido=True)
        b.k.pol([(x + math.sin(math.tau * i / 16) * r, 0.07, z + math.cos(math.tau * i / 16) * r) for i in range(16)], 'LabTeal')
        b.a.pol([(x + math.sin(math.tau * i / 16) * r * 0.96, 0.22, z + math.cos(math.tau * i / 16) * r * 0.96) for i in range(16)], 'LumeTeal')
        tanque(b, x, 0.22, z, r * 0.9, r * 0.9, 0.15)
        pedregulho(b, (x + 0.5, 2.6, z - 2.0), (1.1, 0.4, 0.8), 530, 16, tons=pedra_mato, verde=0.9, chao=None)
        queda(b, x + 0.3, 2.85, z - 1.35, 0, 0.8, 0.45)
        luz(b, x, 0.9, z, 'LumeCyan', 6, 1.1)
    o.depois.append(fonte)
    sala.luz(-0.6, 3.0, -0.4, 'BorealGreen', 9, 1.5)
    o.depois.append(lambda: [luz(bloco('frente'), x, 1.7, z, cor, 13, 2.6, 0.03, 0.4) for x, z, cor in ((-3.6, 4.6, 'BorealGreen'), (1.9, 4.8, 'LumeTeal'), (8.4, 4.4, 'BorealGreen'))])
    o.depois.append(lambda: [flora(bloco('frente'), nome, x, 0.0, z, g, s, 'medio', solido=False, cores_=cores_de(nome), luzes=0) for nome, x, z, g, s in (('miudo_a', -3.7, 3.7, 0, 2.2), ('miudo_c', 2.0, 3.6, 70, 2.2), ('jovem_a', 9.6, 2.9, 20, 1.0))])
    lado.luz(8.0, 2.0, -2.0, 'BorealGreen', 7, 1.3)
    sala.poe('mato_roupas', -3.4, -0.4, 30, semente=2)
    o.caixa(sala, 'farmacia', -4.2, -3.6, 90)
    o.caixa(lado, 'ferramentas', 8.9, -3.6, -45)
    sala.saque(-2.0, -5.2, 'Pharmacy')
    sala.saque(2.4, -0.4, 'Camp')
    lado.saque(7.2, -2.4, 'Camp')
    sala.posto(-0.6, -2.6, 0, 'gosma', 10)
    o.caixa(None, 'roupas', -7.8, 6.6, 140)
    tora_caida(o, -9.4, 11.4, 20, 5.0, 0.5, 3)
    bando(o, 'gosma', (-4.8, 5.6), (5.6, 6.6), (0.6, 8.4), (10.6, 4.0), (-10.0, 0.6))
    for q in ((3.0, 5.4), (-6.8, 8.8), (12.0, 5.8), (-11.8, 3.2), (6.0, 11.6), (-1.6, 12.2)): achado(o, 'Camp', *q)
    planta_fora(o, (('samambaia_a', -7.4, 2.8, 0, 0.8), ('samambaia_b', 5.8, 2.6, 60, 0.7), ('samambaia_c', -12.6, -1.2, 0, 1.0), ('samambaia_a', 13.6, -2.6, 90, 0.9), ('miudo_b', 2.7, 2.2, 0, 1.4), ('miudo_c', -4.2, 2.4, 0, 1.4), ('miudo_a', 10.8, 2.4, 0, 1.3), ('musgo_a', 0.6, 4.4, 0, 1.0), ('musgo_b', -2.6, 6.4, 40, 1.0)))
    quem_tentou(o, 7.8, 10.8, -30, 0)
    arvorona(o, -13.2, 7.6, 8.0, 0.55, ((-13.2, 8.8, 7.6, 2.2), (-11.6, 7.8, 9.2, 1.7), (-14.4, 7.6, 6.0, 1.6)), semente=11)
    coloca(o, ('mato_bananeira', 14.2, 7.6, 0, {'semente': 1}), ('mato_bananeira', -14.0, -8.6, 0, {'semente': 1}))
    mancha(o, -0.8, 4.4, 4.2, 3.8, 'Dirt', 28)
    mato(o, (-5.8, 11.8, 1.1), (11.8, 9.4, 1.0), (3.6, 13.6, 1.0), (-10.6, 5.4, 1.0), (15.0, 1.6, 1.0), (1.8, 9.8, 0.8))
    for x, z in ((-4, -5), (2, -5), (8, -5), (-4, -10), (3, -10)): tronco(o, x, z, 4)
    mapa(o, 'MossGreen', 2.0, -5.6, 19, 13)
    placas_no_poste(o, 3.4, 14.8, -12, (('GRUTA VERDE', 'PaintGreen', 'EyeWhite', 0), ('A LUZ MORDE', 'PlankLight', 'WoodDark', 5)))
    sitio(o, 'nivelado')
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('chegada', (-6, 1.8, 17.5), (0.6, 3.0, -2)), ('longe', (26, 6, 42), (0, 4, 0)), ('salao', (-1.2, 1.75, -1.8), (0.8, 1.7, -9), 15), ('nicho', (8.2, 1.75, -2.4), (6.8, 1.2, -7), 15)]
    o.termina()


if __name__ == '__main__': monta_pedida()
