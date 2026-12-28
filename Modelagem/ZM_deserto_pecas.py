from ZM_props import *
import ZM_molde
from ZM_molde import peca, encosta, assenta, fixo, letras, catalogo
import ZM_moveis as mv

molda_cheia = ZM_molde.molda
apagadas = {'crescimento', 'fungo', 'computador_antigo', 'painel_controle', 'cristal', 'placa', 'tanque_especime', 'estante_amostras', 'servidor', 'torre_luz', 'holofote'}
inteiras = {'contrato', 'relogio', 'papeis', 'quadro_memoria', 'emblema', 'vitrine', 'quadro_mapa', 'rack', 'poca_agua', 'cadeira_madeira', 'mesa_antiga', 'placa', 'estante_perfeita', 'armario_metal', 'carro_queimado', 'helicoptero_caido', 'container', 'empilhadeira'}


dois_lados = {'helicoptero_caido': {'v': ()}, 'carro_queimado': {'k': ('Soot', 'ClothBlack', 'MetalDark')}}


def alivia(m, menor=0.052):
    novas = {}
    for tag, verts, faces in ZM_molde.ilhas(m):
        usados = sorted({i for f in faces for i in f[0]})
        tam = max(max(verts[i][q] for i in usados) - min(verts[i][q] for i in usados) for q in range(3))
        if tam < menor: continue
        vs, fs = novas.setdefault(tag, ([], []))
        troca = {}
        for i in usados:
            troca[i] = len(vs)
            vs.append(verts[i])
        fs += [([troca[i] for i in ids], cor, liso) for ids, cor, liso in faces]
    m.camadas = novas


def molda_leve(nome, desenha, seed, variacao):
    m = molda_cheia(nome, desenha, seed, variacao)
    if not getattr(m, 'revista', False):
        m.revista = True
        if nome in apagadas: m.luzes = []
        if nome not in inteiras: alivia(m)
        for tag, cores in dois_lados.get(nome, {}).items():
            if tag not in m.camadas: continue
            verts, faces = m.camadas[tag]
            m.camadas[tag] = (verts + [q.copy() for q in verts], faces + [([i + len(verts) for i in ids[::-1]], cor, liso) for ids, cor, liso in faces if not cores or cor in cores])
    return m


ZM_molde.molda = molda_leve
Kit.entram = {'tapete_vivo', 'emblema_piso', 'segmento_anel', 'grampo_anel', 'berco_anel', 'tronco_alien', 'monte_areia'}
from ZM_tecnica import medidor


def arco(r, a0, a1, n, cx=0.0, cy=0.0): return [(cx + math.cos(math.radians(a0 + (a1 - a0) * i / n)) * r, cy + math.sin(math.radians(a0 + (a1 - a0) * i / n)) * r) for i in range(n + 1)]


def marca_meridiano(p, r, z0, z1, cor='Brass', eixo_cor=None):
    n = 28
    fora, den = arco(r, 0, 360, n)[:-1], arco(r * 0.88, 0, 360, n)[:-1]
    linhas = [[(x, y, z) for x, y in pol] for pol, z in ((den, z0), (fora, z0), (fora, z1), (den, z1))]
    p.laco(linhas, cor)
    for s in (-1, 1):
        a = [(math.cos(t) * r * 0.42 * s, math.sin(t) * r * 0.89) for t in [math.radians(-88 + 176 * i / 12) for i in range(13)]]
        b = [(math.cos(t) * r * 0.33 * s, math.sin(t) * r * 0.89) for t in [math.radians(-88 + 176 * i / 12) for i in range(13)]]
        p.aneis([[(q[0], q[1], z0), (q[0], q[1], z1), (w[0], w[1], z1), (w[0], w[1], z0)] for q, w in zip(a, b)], cor)
    p.bloco(-r * 0.045, -r * 1.16, z0 - 0.0, r * 0.045, r * 1.16, z1 + 0.012, eixo_cor or cor)
    p.bloco(-r * 0.89, -r * 0.035, z0, -r * 0.05, r * 0.035, z1 - 0.007, cor)
    p.bloco(r * 0.05, -r * 0.035, z0, r * 0.89, r * 0.035, z1 - 0.007, cor)


@peca
def emblema(p, rng, r=0.9, cor='Brass', eixo='JumpOrange', fundo=None):
    if fundo: p.torno([(r * 1.24, 0), (r * 1.24, 0.03)], fundo, 32, (0, 0, 0), 'z', liso=False)
    marca_meridiano(p, r, 0.024 if fundo else 0.0, 0.075, cor, eixo)


@peca
def balcao_recepcao(p, rng, w=5.6, cor='PlankDark', tampo='Marble', filete='Brass'):
    a, b = w / 2, w / 2 - 0.5
    fora = [(-a, -0.75), (-a, 0.0), (-b, 0.5), (b, 0.5), (a, 0.0), (a, -0.75)]
    den = [(a - 0.12, -0.75), (a - 0.12, -0.05), (b - 0.05, 0.38), (-b + 0.05, 0.38), (-a + 0.12, -0.05), (-a + 0.12, -0.75)]
    p.prisma([(x * 0.985, z * 0.985 if z > 0 else z) for x, z in fora] + den, 'y', 0.0, 0.1, 'CharLeatherDark')
    p.prisma(fora + den, 'y', 0.1, 0.34, cor)
    p.prisma([(x * 0.995, z * 0.99 if z > 0 else z) for x, z in fora] + den, 'y', 0.34, 0.37, filete)
    p.prisma(fora + den, 'y', 0.37, 1.06, cor)
    aba = [(-a - 0.05, -0.78), (-a - 0.05, 0.03), (-b - 0.03, 0.56), (b + 0.03, 0.56), (a + 0.05, 0.03), (a + 0.05, -0.78)]
    ad = [(a - 0.26, -0.78), (a - 0.26, -0.1), (b - 0.14, 0.22), (-b + 0.14, 0.22), (-a + 0.26, -0.1), (-a + 0.26, -0.78)]
    p.prisma(aba + ad, 'y', 1.06, 1.11, tampo)
    p.bloco(-b + 0.0, 0.72, -0.32, b - 0.0, 0.755, 0.375, 'WoodLight', 0.006)
    for s in (-1, 1): p.bloco(s * (b - 0.06) - 0.02, 0.1, -0.3, s * (b - 0.06) + 0.02, 0.72, 0.37, 'WoodDark')
    n = max(3, int(w / 0.7))
    for i in range(1, n): p.bloco(-b + 2 * b * i / n - 0.012, 0.4, 0.495, -b + 2 * b * i / n + 0.012, 1.02, 0.512, filete)
    p.casco([(x, y, z) for x, z in ((-a, 0), (-b, 0.5), (b, 0.5), (a, 0), (b, 0.1), (-b, 0.1)) for y in (0, 1.1)])
    for s in (-1, 1): p.solido(s * a - (0.12 if s > 0 else 0), 0, -0.75, s * a + (0 if s > 0 else 0.12), 1.1, 0.02)
    p.solido(-b, 0.68, -0.32, b, 0.76, 0.3)
    p.ponto('tampo', b * 0.45, 1.115, 0.38)
    p.ponto('mesa', -b * 0.4, 0.76, -0.02)
    p.ponto('mesa2', b * 0.35, 0.76, -0.02)


@peca
def catraca(p, rng, n=3, cor='MetalLight', passo=0.95):
    for i in range(n + 1):
        x = (i - n / 2) * passo
        p.bloco(x - 0.14, 0, -0.6, x + 0.14, 0.04, 0.6, 'MetalDark')
        p.bloco(x - 0.115, 0.04, -0.57, x + 0.115, 0.93, 0.57, cor, 0.02)
        p.bloco(x - 0.13, 0.93, -0.59, x + 0.13, 0.98, 0.59, 'MetalDark', 0.012)
        p.bloco(x - 0.05, 0.98, 0.36, x + 0.05, 0.992, 0.5, 'HullRed')
        p.solido(x - 0.13, 0, -0.59, x + 0.13, 0.98, 0.59)
        if i < n:
            p.torno([(0.07, 0.115), (0.075, 0.16), (0.045, 0.2)], 'MetalDark', 10, (x, 0.8, 0), 'x')
            solto = rng.random() < 0.34
            for a in range(3):
                t = math.radians(90 + a * 120 + (25 if solto else 0))
                p.cano([(x + 0.17, 0.8 + math.sin(t) * 0.03, math.cos(t) * 0.03), (x + 0.52, 0.8 + math.sin(t) * 0.34, math.cos(t) * 0.34)], 0.017, 'MetalPlate', 6)


@peca
def banco_espera(p, rng, n=4, cor='JumpOrange', w=0.56):
    total = n * w
    p.bloco(-total / 2, 0.33, -0.05, total / 2, 0.39, 0.03, 'MetalDark', 0.008)
    for s in (-1, 1):
        x = s * (total / 2 - 0.35)
        p.bloco(x - 0.03, 0.03, -0.035, x + 0.03, 0.335, 0.015, 'MetalDark')
        p.bloco(x - 0.035, 0, -0.3, x + 0.035, 0.035, 0.28, 'MetalDark', 0.008)
    for i in range(n):
        x = (i - (n - 1) / 2) * w
        linhas = []
        for z, y in ((0.27, 0.44), (0.0, 0.43), (-0.2, 0.47), (-0.29, 0.86)): linhas.append([(x + u * (w / 2 - 0.025), y + 0.035 * abs(u) ** 2 * (1 if z > -0.2 else 0.2), z + (0.03 * abs(u) ** 2 if z < -0.2 else 0)) for u in (-1, 0, 1)])
        p.folha(linhas, cor, 0.016, avesso=mv.tom(cor))
        p.bloco(x - 0.1, 0.385, -0.08, x + 0.1, 0.424, 0.06, 'MetalDark')
    p.casco([(s * total / 2, y, z) for s in (-1, 1) for y, z in ((0, 0.26), (0, -0.28), (0.45, 0.26), (0.88, -0.3), (0.5, -0.12))])


@peca
def vaso_seco(p, rng, r=0.27, h=0.5, cor='Clay', alto=1.0):
    p.torno([(r * 0.72, 0), (r * 0.95, h * 0.8), (r, h * 0.82), (r, h), (r * 0.86, h), (r * 0.84, h * 0.88)], cor, 12)
    p.disco_chao((0, h * 0.89, 0), r * 0.85, 'Soil', 12)
    for i in range(6):
        a, d = i * 1.05 + rng.random(), rng.uniform(0.3, 0.55)
        base = Vector((math.cos(a) * 0.05, h * 0.86, math.sin(a) * 0.05))
        q = base + Vector((math.cos(a) * d, alto * rng.uniform(0.55, 0.85), math.sin(a) * d))
        p.cano([base, base + Vector((math.cos(a) * d * 0.35, alto * 0.5, math.sin(a) * d * 0.35)), q], [0.014, 0.01, 0.005], 'DeadWood', 5)
        if i % 2 == 0:
            q = q + Vector((0, 0.02, 0))
            p.folha([[q + Vector((-math.sin(a) * w, -t * 0.34, math.cos(a) * w)) + Vector((math.cos(a), 0, math.sin(a))) * 0.03 * t for w in (-0.05 * (1 - abs(2 * t - 0.8) * 0.6), 0.05 * (1 - abs(2 * t - 0.8) * 0.6))] for t in (0, 0.4, 1.0)], 'DryBush', 0.006)
    p.casco([(math.cos(math.tau * i / 8) * r, y, math.sin(math.tau * i / 8) * r) for i in range(8) for y in (0, h)])


@peca
def vitrine(p, rng, w=1.2, d=0.8, h=1.95, dentro='anel', cor='PlankDark', quebrada=False, texto='1987'):
    b = 0.85
    p.bloco(-w / 2 + 0.04, 0, -d / 2 + 0.04, w / 2 - 0.04, 0.08, d / 2 - 0.04, 'CharLeatherDark')
    p.bloco(-w / 2, 0.08, -d / 2, w / 2, b, d / 2, cor, 0.012)
    p.bloco(-w / 2 - 0.02, b, -d / 2 - 0.02, w / 2 + 0.02, b + 0.035, d / 2 + 0.02, 'Brass', 0.008)
    p.bloco(-0.22, 0.52, d / 2 - 0.002, 0.22, 0.7, d / 2 + 0.012, 'Brass')
    p.texto(texto, (0, 0.61, d / 2 + 0.019), 0.085, 'CharLeatherDark')
    y0 = b + 0.035
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.015) - 0.015, y0, sz * (d / 2 - 0.015) - 0.015, sx * (w / 2 - 0.015) + 0.015, h - 0.05, sz * (d / 2 - 0.015) + 0.015, 'Brass')
    p.bloco(-w / 2, h - 0.05, -d / 2, w / 2, h, d / 2, 'Brass', 0.008)
    if not quebrada: p.bloco(-w / 2 + 0.031, y0 + 0.002, d / 2 - 0.02, w / 2 - 0.031, h - 0.052, d / 2 - 0.01, 'Glass', em='v')
    p.bloco(-w / 2 + 0.031, y0 + 0.002, -d / 2 + 0.01, w / 2 - 0.031, h - 0.052, -d / 2 + 0.02, 'Glass', em='v')
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.015) - 0.005, y0 + 0.002, -d / 2 + 0.031, s * (w / 2 - 0.015) + 0.005, h - 0.052, d / 2 - 0.031, 'Glass', em='v')
    p.bloco(-w * 0.3, y0, -d * 0.26, w * 0.3, y0 + 0.05, d * 0.26, 'ClothBlack', 0.006)
    y = y0 + 0.05
    if dentro == 'anel':
        p.bloco(-0.12, y, -0.05, 0.12, y + 0.07, 0.05, 'MetalDark', 0.008)
        with p.frame(0, y + 0.33, 0):
            n = 20
            p.laco([[(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, z) for i in range(n)] for q, z in ((0.22, -0.035), (0.29, -0.035), (0.29, 0.035), (0.22, 0.035))], 'MetalLight')
            for i in range(8):
                with p.frame(math.cos(math.tau * i / 8) * 0.29, math.sin(math.tau * i / 8) * 0.29, 0, 0, 0, 45 * i): p.bloco(-0.012, -0.04, -0.045, 0.03, 0.04, 0.045, 'JumpOrange', 0.006)
    elif dentro == 'rocha':
        p.bola((0, y + 0.16, 0), (0.24, 0.2, 0.18), 'TrinitDark', 1, liso=False, treme=0.16, seed=4, chao=-0.155)
        for i in range(5):
            a = i * 1.3
            with p.frame(math.cos(a) * 0.1, y + 0.24, math.sin(a) * 0.07, i * 70, 16 * math.sin(a), 18 * math.cos(a)): p.torno([(0.035, -0.06), (0.03, 0.1), (0.004, 0.17)], 'TrinitLight', 6, em='c', liso=False)
    elif dentro == 'capacete':
        p.torno([(0.05, y), (0.045, y + 0.16)], 'MetalDark', 8)
        p.bola((0, y + 0.31, 0), (0.17, 0.18, 0.19), 'EyeWhite', 1)
        p.bloco(-0.12, y + 0.25, 0.1, 0.12, y + 0.38, 0.198, 'CharLens', 0.03)
        p.torno([(0.13, y + 0.13), (0.14, y + 0.17)], 'JumpOrange', 12)
    elif dentro == 'maquete':
        p.bloco(-w * 0.28, y, -d * 0.24, w * 0.28, y + 0.03, d * 0.24, 'DesertSand')
        p.bloco(-0.14, y + 0.03, 0.02, 0.1, y + 0.1, 0.12, 'PlasterCream')
        p.torno([(0.09, y + 0.03), (0.08, y + 0.07), (0.045, y + 0.11), (0.012, y + 0.12)], 'Concrete', 12, (0.05, 0, -0.08))
        p.bloco(0.16, y + 0.03, -0.1, 0.27, y + 0.11, 0.06, 'Sandstone')
        p.cano([(-0.2, y + 0.045, -0.12), (-0.05, y + 0.045, -0.14), (0.2, y + 0.045, -0.12), (0.22, y + 0.045, 0.1)], 0.008, 'JumpOrange', 4)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def divisoria_baia(p, rng, w=1.8, h=1.5, cor='PlasterMint', recado=True):
    p.bloco(-w / 2, 0.06, -0.025, w / 2, h - 0.04, 0.025, cor)
    p.bloco(-w / 2, h - 0.04, -0.032, w / 2, h, 0.032, 'MetalLight', 0.006)
    p.bloco(-w / 2, 0.02, -0.032, w / 2, 0.06, 0.032, 'MetalLight')
    for s in (-1, 1):
        p.bloco(s * w / 2 - 0.022, 0.0, -0.036, s * w / 2 + 0.022, h + 0.006, 0.036, 'MetalLight', 0.006)
        p.bloco(s * w / 2 - 0.03, 0, -0.16, s * w / 2 + 0.03, 0.022, 0.16, 'MetalDark')
    if recado:
        for i in range(3):
            x, y = rng.uniform(-w * 0.34, w * 0.34), h - 0.32 - 0.09 * (i % 2)
            if i and abs(x - antes) < 0.24: x = antes + 0.26
            antes = x
            if abs(x) > w / 2 - 0.15: continue
            with p.frame(x, y, 0.025, 0, 0, rng.uniform(-6, 6)):
                p.bloco(-0.09, -0.12, 0, 0.09, 0.12, 0.007, ('Paper', 'ClothYellow', 'PlasterSky')[i])
                p.bloco(-0.012, 0.085, 0.007, 0.012, 0.108, 0.018, 'HullRed')
    p.solido(-w / 2, 0, -0.035, w / 2, h, 0.035)


@peca
def mesa_reuniao(p, rng, w=3.4, d=1.3, cor='WoodLight', pe='CharLeatherDark', h=0.75):
    c = 0.32
    tampo = [(-w / 2 + c, -d / 2), (w / 2 - c, -d / 2), (w / 2, -d / 2 + c), (w / 2, d / 2 - c), (w / 2 - c, d / 2), (-w / 2 + c, d / 2), (-w / 2, d / 2 - c), (-w / 2, -d / 2 + c)]
    p.prisma(tampo, 'y', h - 0.05, h, cor, encolhe=0.008)
    p.prisma([(x * 0.985, z * 0.965) for x, z in tampo], 'y', h - 0.085, h - 0.05, 'WoodDark')
    for s in (-1, 1):
        p.bloco(s * w * 0.29 - 0.05, 0.05, -d * 0.24, s * w * 0.29 + 0.05, h - 0.085, d * 0.24, pe, 0.012)
        p.bloco(s * w * 0.29 - 0.12, 0, -d * 0.34, s * w * 0.29 + 0.12, 0.05, d * 0.34, pe, 0.012)
    p.bloco(-w * 0.29 + 0.05, 0.3, -0.025, w * 0.29 - 0.05, 0.44, 0.025, pe)
    p.casco([(x, y, z) for x, z in tampo for y in (h - 0.1, h)])
    for s in (-1, 1): p.solido(s * w * 0.29 - 0.12, 0, -d * 0.34, s * w * 0.29 + 0.12, h - 0.08, d * 0.34)
    p.ponto('tampo', 0.2, h, 0.1)


@peca
def mesa_refeitorio(p, rng, w=2.4, cor='EyeWhite', banco='JumpOrange', lugares=4, h=0.74, bandejas=2):
    p.bloco(-w / 2, h - 0.045, -0.38, w / 2, h, 0.38, cor, 0.014)
    p.bloco(-w / 2 + 0.03, h - 0.075, -0.35, w / 2 - 0.03, h - 0.045, 0.35, 'MetalLight')
    for s in (-1, 1):
        x = s * w * 0.3
        p.bloco(x - 0.035, 0.04, -0.035, x + 0.035, h - 0.075, 0.035, 'MetalDark')
        p.bloco(x - 0.04, 0, -0.42, x + 0.04, 0.04, 0.42, 'MetalDark', 0.008)
    p.bloco(-w * 0.3 + 0.035, 0.24, -0.03, w * 0.3 - 0.035, 0.3, 0.03, 'MetalDark')
    for i in range(lugares):
        x = (i - (lugares - 1) / 2) * w / lugares
        for s in (-1, 1):
            p.cano([(x, 0.27, s * 0.025), (x, 0.2, s * 0.4), (x, 0.24, s * 0.62), (x, 0.42, s * 0.62)], 0.022, 'MetalDark', 6)
            p.torno([(0.14, 0.415), (0.165, 0.435), (0.15, 0.468)], banco, 9, (x, 0, s * 0.62))
    for i in range(bandejas):
        x, s = rng.uniform(-w * 0.36, w * 0.36) * 0.4 + (i - (bandejas - 1) / 2) * w * 0.42, rng.choice((-1, 1))
        with p.frame(x, h, s * 0.19, 90 + rng.uniform(-14, 14)):
            p.bloco(-0.14, 0, -0.2, 0.14, 0.012, 0.2, 'MetalLight')
            for a, b, c, e in ((-0.14, -0.13, -0.2, 0.2), (0.13, 0.14, -0.2, 0.2)): p.bloco(a, 0.012, c, b, 0.024, e, 'MetalPlate')
            p.torno([(0.05, 0.012), (0.085, 0.034), (0.075, 0.034), (0.045, 0.02)], 'EyeWhite', 10, (0, 0, 0.06))
            p.torno([(0.03, 0.012), (0.034, 0.09), (0.028, 0.09), (0.026, 0.03)], 'PlasterSky', 8, (0.02, 0, -0.12))
    p.solido(-w / 2, 0, -0.38, w / 2, h, 0.38)
    for s in (-1, 1): p.solido(-w / 2 + 0.05, 0.38, s * 0.62 - 0.15, w / 2 - 0.05, 0.47, s * 0.62 + 0.15)
    p.ponto('tampo', 0.15, h, 0.05)


@peca
def bancada_inox(p, rng, w=2.0, d=0.7, h=0.9, coisas='panelas', cuba=False, prateleira=True):
    p.bloco(-w / 2, h - 0.05, -d / 2, w / 2, h, d / 2, 'MetalLight', 0.008)
    p.bloco(-w / 2, h, -d / 2, w / 2, h + 0.1, -d / 2 + 0.02, 'MetalLight')
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.05) - 0.022, 0, sz * (d / 2 - 0.05) - 0.022, sx * (w / 2 - 0.05) + 0.022, h - 0.05, sz * (d / 2 - 0.05) + 0.022, 'MetalPlate')
    if prateleira: p.bloco(-w / 2 + 0.03, 0.22, -d / 2 + 0.03, w / 2 - 0.03, 0.25, d / 2 - 0.03, 'MetalPlate')
    if cuba:
        p.laco([[(x * q + w * 0.2, y, z * r) for x, z in ((-0.26, -0.2), (0.26, -0.2), (0.26, 0.2), (-0.26, 0.2))] for q, r, y in ((1.0, 1.0, h), (1.0, 1.0, h + 0.012), (0.9, 0.88, h + 0.012), (0.88, 0.86, h + 0.006))], 'MetalPlate')
        p.face([(w * 0.2 + x, h + 0.0065, z) for x, z in ((-0.23, 0.17), (0.23, 0.17), (0.23, -0.17), (-0.23, -0.17))], 'MetalDark')
        p.cano([(w * 0.2, h, -0.26), (w * 0.2, h + 0.26, -0.26), (w * 0.2, h + 0.28, -0.12), (w * 0.2, h + 0.2, -0.08)], 0.014, 'MetalPlate', 6, 0.05)
    if coisas == 'panelas':
        for i in range(max(2, int(w / 0.55))):
            x = -w / 2 + 0.3 + i * 0.5
            if x > w / 2 - 0.2 or (cuba and abs(x - w * 0.2) < 0.45): continue
            r, a = rng.uniform(0.11, 0.17), rng.uniform(0.12, 0.26)
            y = h if i % 2 == 0 else 0.25
            if y < h and not prateleira: continue
            z = rng.uniform(-0.05, 0.08)
            p.torno([(r * 0.92, y), (r, y + 0.015), (r, y + a), (r * 1.05, y + a), (r * 0.94, y + a + 0.003), (r * 0.93, y + 0.04)], ('MetalPlate', 'MetalDark', 'HullRed')[i % 3], 12, (x, 0, z))
            for s in (-1, 1): p.cano([(x + s * r, y + a * 0.75, z - 0.03), (x + s * (r + 0.035), y + a * 0.75, z - 0.02), (x + s * (r + 0.035), y + a * 0.75, z + 0.02), (x + s * r, y + a * 0.75, z + 0.03)], 0.008, 'MetalDark', 4)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('tampo', -w * 0.25, h, 0.1)


@peca
def fogao_industrial(p, rng, bocas=3, h=0.88):
    w, d = bocas * 0.46, 0.86
    p.bloco(-w / 2, 0.12, -d / 2, w / 2, h - 0.03, d / 2 - 0.03, 'MetalPlate', 0.01)
    p.bloco(-w / 2 - 0.01, h - 0.03, -d / 2, w / 2 + 0.01, h, d / 2, 'MetalDark', 0.008)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.06) - 0.025, 0, sz * (d / 2 - 0.1) - 0.025, sx * (w / 2 - 0.06) + 0.025, 0.12, sz * (d / 2 - 0.1) + 0.025, 'MetalDark')
    p.bloco(-w / 2 + 0.05, 0.2, d / 2 - 0.032, w / 2 - 0.05, 0.62, d / 2 - 0.012, 'MetalLight', 0.008)
    p.bloco(-w / 2 + 0.14, 0.27, d / 2 - 0.014, w / 2 - 0.14, 0.5, d / 2 - 0.005, 'Black')
    p.cano([(-w / 2 + 0.12, 0.57, d / 2 - 0.013), (-w / 2 + 0.12, 0.57, d / 2 + 0.035), (w / 2 - 0.12, 0.57, d / 2 + 0.035), (w / 2 - 0.12, 0.57, d / 2 - 0.013)], 0.012, 'MetalDark', 6)
    for i in range(bocas):
        x = (i - (bocas - 1) / 2) * 0.46
        for k in (-0.1, 0.1): p.torno([(0.024, d / 2 - 0.031), (0.02, d / 2 + 0.006)], 'HullRed' if k < 0 else 'EyeWhite', 8, (x + k, 0.74, 0), 'z')
        for z in (-0.2, 0.2):
            p.torno([(0.07, h), (0.06, h + 0.018)], 'Black', 10, (x, 0, z))
            for a in range(2):
                with p.frame(x, 0, z, a * 90): p.bloco(-0.17, h + 0.022 + a * 0.0, -0.01, 0.17, h + 0.038 + a * 0.001, 0.01, 'MetalPlateDark')
            p.laco([[(x + u * q, y, z + w_ * q) for u, w_ in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for q, y in ((0.165, h), (0.185, h), (0.185, h + 0.034), (0.165, h + 0.034))], 'MetalPlateDark')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def coifa(p, rng, w=2.0, d=0.95, alto=0.9):
    linhas = [[(sx * w / 2 * q, y, sz * d / 2 * r + o) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for q, r, y, o in ((1.0, 1.0, 0.0, 0), (1.0, 1.0, 0.14, 0), (0.35, 0.42, 0.5, -0.2), (0.35, 0.42, alto, -0.2))]
    p.aneis(linhas, 'MetalLight', (False, True))
    p.aneis([[(x * 0.97, y + 0.004, z * 0.95 + (0.0)) for x, y, z in linhas[0]], [(x * 0.9, y + 0.12, z * 0.88) for x, y, z in linhas[0]]], 'MetalPlateDark', (False, True), avesso=True)
    p.laco([[(x * q, 0.0 + k, z * r) for x, z in ((-w / 2, -d / 2), (w / 2, -d / 2), (w / 2, d / 2), (-w / 2, d / 2))] for q, r, k in ((1.0, 1.0, 0.0), (1.0, 1.0, 0.002), (0.97, 0.95, 0.004), (0.97, 0.95, 0.0))], 'MetalPlate')


@peca
def geladeira_industrial(p, rng, portas=2, h=2.0, aberta=False, cor='MetalLight'):
    w, d = portas * 0.66, 0.72
    p.bloco(-w / 2 + 0.03, 0, -d / 2 + 0.03, w / 2 - 0.03, 0.1, d / 2 - 0.08, 'MetalDark')
    p.bloco(-w / 2, 0.1, -d / 2, w / 2, h, d / 2 - 0.05, 'MetalPlate', 0.012)
    for i in range(portas):
        x = (i - (portas - 1) / 2) * 0.66
        p.bloco(x - 0.32, 0.13, d / 2 - 0.05, x + 0.32, h - 0.24, d / 2, cor, 0.012)
        s = 1 if i % 2 == 0 else -1
        p.cano([(x + s * 0.26, 0.95, d / 2 - 0.002), (x + s * 0.26, 0.95, d / 2 + 0.05), (x + s * 0.26, 1.35, d / 2 + 0.05), (x + s * 0.26, 1.35, d / 2 - 0.002)], 0.013, 'MetalDark', 6)
    p.bloco(-w / 2 + 0.02, h - 0.22, d / 2 - 0.05, w / 2 - 0.02, h - 0.02, d / 2 - 0.02, 'MetalPlateDark', 0.008)
    mv.persiana(p, -w / 2 + 0.1, w / 2 - 0.1, h - 0.07, d / 2 - 0.02, 4, 0.035, 'MetalPlate')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def relogio(p, rng, r=0.19, cor='EyeWhite', aro='ClothBlack'):
    p.torno([(r, 0), (r, 0.05), (r * 0.9, 0.05), (r * 0.9, 0.03)], aro, 14, (0, 0, 0), 'z')
    p.disco((0, 0, 0.031), r * 0.89, cor, 14)
    for i in range(12):
        a = math.radians(30 * i)
        q0, q1 = r * (0.66 if i % 3 == 0 else 0.74), r * 0.82
        c_, s_ = math.cos(a), math.sin(a)
        p.face([(c_ * q0 + s_ * 0.007, s_ * q0 - c_ * 0.007, 0.0385), (c_ * q1 + s_ * 0.007, s_ * q1 - c_ * 0.007, 0.0385), (c_ * q1 - s_ * 0.007, s_ * q1 + c_ * 0.007, 0.0385), (c_ * q0 - s_ * 0.007, s_ * q0 + c_ * 0.007, 0.0385)], 'Black')
    for grau, comp, larg, z in ((90 - 96, 0.46, 0.016, 0.0435), (90 - 72, 0.7, 0.011, 0.0495)):
        a = math.radians(180 - grau)
        p.barra((-math.cos(a) * r * 0.1, -math.sin(a) * r * 0.1, z), (math.cos(a) * r * comp, math.sin(a) * r * comp, z), 0.004, larg, 'Black')
    p.torno([(0.012, 0.03), (0.012, 0.055)], 'HullRed', 8, (0, 0, 0), 'z')


@peca
def telao(p, rng, w=2.4, h=1.5, pe=False, rasgado=False):
    y = 0.0
    p.torno([(0.045, -w / 2 - 0.06), (0.045, w / 2 + 0.06)], 'MetalDark', 8, (0, h, 0.05), 'x')
    p.bloco(-w / 2, 0.02, 0.045, w / 2, h - 0.03, 0.053, 'EyeWhite')
    for x0, x1, y0, y1 in ((-w / 2, -w / 2 + 0.05, 0.02, h - 0.03), (w / 2 - 0.05, w / 2, 0.02, h - 0.03), (-w / 2 + 0.05, w / 2 - 0.05, 0.02, 0.07)): p.bloco(x0, y0, 0.053, x1, y1, 0.0605, 'Black')
    p.bloco(-w / 2 - 0.02, -0.01, 0.035, w / 2 + 0.02, 0.025, 0.066, 'MetalDark', 0.006)
    for s in (-1, 1): p.bloco(s * w / 2 - 0.03, h - 0.04, -0.0, s * w / 2 + 0.03, h + 0.06, 0.06, 'MetalDark')


@peca
def quadro_luz(p, rng, w=1.1, h=0.8, aceso=True):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.07, 'MetalPlate', 0.012)
    p.bloco(-w / 2 + 0.05, -h / 2 + 0.05, 0.062, w / 2 - 0.05, h / 2 - 0.05, 0.0765, 'EyeWhite' if not aceso else 'PlasterSky', em='g' if aceso else 'k')
    for i in range(2):
        x = (i - 0.5) * w * 0.44
        p.bloco(x - 0.17, -0.25, 0.076, x + 0.17, 0.25, 0.0835, 'CharLens')
        p.bola((x, 0.1, 0.084), (0.07, 0.08, 0.008), 'EyeWhite', 0)
        for k in range(4): p.bloco(x - 0.09 + 0.012 * k, -0.02 - k * 0.055, 0.0835, x + 0.09 - 0.012 * k, 0.005 - k * 0.055, 0.0905, 'EyeWhite')


@peca
def maquina_lanche(p, rng, cor='HullRed', caida=False, acesa=False):
    w, d, h = 0.92, 0.8, 1.85
    p.bloco(-w / 2, 0.05, -d / 2, w / 2, h, d / 2 - 0.05, cor, 0.015)
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.05, d / 2 - 0.12, 'Black')
    p.bloco(-w / 2, 0.05, d / 2 - 0.05, w / 2, 0.42, d / 2, cor, 0.01)
    p.bloco(-w / 2, h - 0.22, d / 2 - 0.05, w / 2, h, d / 2, cor, 0.01)
    p.bloco(w / 2 - 0.26, 0.42, d / 2 - 0.05, w / 2, h - 0.22, d / 2, mv.tom(cor), 0.008)
    p.bloco(-w / 2, 0.42, d / 2 - 0.05, -w / 2 + 0.05, h - 0.22, d / 2, cor)
    p.bloco(-w / 2 + 0.05, 0.42, d / 2 - 0.05, w / 2 - 0.26, h - 0.22, d / 2 - 0.042, 'Black')
    for i in range(4):
        y = 0.48 + i * 0.28
        p.bloco(-w / 2 + 0.06, y, d / 2 - 0.043, w / 2 - 0.27, y + 0.02, d / 2 - 0.014, 'MetalPlate')
        for j in range(4):
            if rng.random() < 0.55: continue
            x = -w / 2 + 0.12 + j * 0.14
            p.bloco(x - 0.045, y + 0.02, d / 2 - 0.043, x + 0.045, y + 0.17, d / 2 - 0.018, rng.choice(('ClothYellow', 'ClothBlue', 'JumpOrange', 'ClothGreen')))
    p.texto('LANCHES', (0, h - 0.11, d / 2 + 0.007), 0.1, 'EyeWhite', largura=0.75)
    p.bloco(w / 2 - 0.2, 1.1, d / 2, w / 2 - 0.06, 1.28, d / 2 + 0.012, 'Black', 0.004)
    for i in range(6): p.bloco(w / 2 - 0.19 + (i % 3) * 0.045, 0.98 - (i // 3) * 0.05, d / 2, w / 2 - 0.16 + (i % 3) * 0.045, 1.012 - (i // 3) * 0.05, d / 2 + 0.01, 'EyeWhite')
    p.bloco(-w / 2 + 0.14, 0.16, d / 2 - 0.002, w / 2 - 0.32, 0.34, d / 2 + 0.01, 'Black', 0.004)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    if caida: p.tomba(0, 90, 0)


@peca
def extintor(p, rng, cor='HullRed'):
    p.bloco(-0.07, 0.36, 0.0, 0.07, 0.4, 0.03, 'MetalDark')
    p.torno([(0.07, 0), (0.078, 0.02), (0.078, 0.36), (0.055, 0.43), (0.025, 0.46), (0.025, 0.5)], cor, 12, (0, 0, 0.105))
    p.bloco(-0.03, 0.49, 0.07, 0.03, 0.53, 0.16, 'Black', 0.006)
    p.bloco(-0.012, 0.54, 0.05, 0.012, 0.555, 0.2, 'MetalLight')
    p.bloco(-0.012, 0.525, 0.13, 0.012, 0.545, 0.155, 'MetalDark')
    p.cano([(0.03, 0.51, 0.115), (0.11, 0.47, 0.12), (0.12, 0.3, 0.12), (0.105, 0.16, 0.12)], 0.012, 'Black', 6, 0.05)
    p.bloco(-0.045, 0.16, 0.176, 0.045, 0.28, 0.186, 'EyeWhite')


@peca
def lixeira(p, rng, cor='SteelGrayDark', caida=False, r=0.19, h=0.5):
    p.torno([(r * 0.8, 0), (r, h), (r * 1.06, h), (r * 1.06, h + 0.025), (r * 0.92, h + 0.025), (r * 0.74, 0.03)], cor, 12)
    for i in range(3): p.bola((rng.uniform(-0.05, 0.05), h * 0.55 + i * 0.05, rng.uniform(-0.05, 0.05)), 0.07, 'Paper', 0, liso=False, treme=0.2, seed=i + 1)
    if caida: p.tomba(0, 90, 0)


@peca
def cabideiro(p, rng, n=4, cor='LabWhite', passo=0.42, vazios=(), tabua='WoodDark', gancho='Brass', comprido=0.98):
    w = n * passo
    p.bloco(-w / 2, 0.0, 0, w / 2, 0.13, 0.025, tabua, 0.006)
    for i in range(n):
        x = (i - (n - 1) / 2) * passo
        p.cano([(x, 0.08, 0.02), (x, 0.045, 0.085), (x, 0.03, 0.11), (x, 0.065, 0.13)], 0.009, gancho, 5)
        if i in vazios: continue
        with p.frame(x, 0.05, 0.118, rng.uniform(-6, 6)): mv.casaco(p, cor, comprido * rng.uniform(0.96, 1.04), i + 3, 0.36, 0.13, i % 3 != 1)


@peca
def porta_guarda_chuva(p, rng, r=0.13, h=0.52, poca=0.42):
    p.torno([(r, 0), (r * 1.03, 0.02), (r * 1.03, 0.05), (r, 0.06), (r, h - 0.05), (r * 1.06, h - 0.04), (r * 1.06, h), (r * 0.94, h), (r * 0.92, 0.05)], lambda i, s: 'Brass' if i in (1, 5, 6) else 'ClothBlack', 16)
    p.disco_chao((0, 0.052, 0), r * 0.92, 'CharLens', 16)


@peca
def cadeira_madeira(p, rng, cor='WoodDark', assento='Velvet', h=0.46):
    for sx in (-1, 1):
        p.barra((sx * 0.19, 0, 0.19), (sx * 0.19, h - 0.03, 0.18), 0.036, 0.036, cor)
        p.barra((sx * 0.18, 0, -0.21), (sx * 0.18, h, -0.18), 0.036, 0.036, cor)
        p.barra((sx * 0.18, h, -0.18), (sx * 0.175, 0.96, -0.235), 0.034, 0.03, cor)
        p.bloco(sx * 0.19 - 0.011, 0.18, -0.18, sx * 0.19 + 0.011, 0.205, 0.17, cor)
    p.bloco(-0.215, h - 0.045, -0.2, 0.215, h - 0.01, 0.215, cor, 0.008)
    p.almofada((0, h - 0.002, 0.01), 0.4, 0.05, 0.39, assento)
    for y in (0.62, 0.74, 0.87): p.bloco(-0.165, y, -0.212 - (y - 0.62) * 0.1, 0.165, y + 0.06, -0.19 - (y - 0.62) * 0.1, cor, 0.006)
    p.casco([(s * 0.21, y, z) for s in (-1, 1) for y, z in ((0, 0.21), (0, -0.22), (h, 0.21), (0.98, -0.25), (0.98, -0.2))])


@peca
def mesa_antiga(p, rng, w=1.6, d=0.8, cor='WoodDark', couro='PaintGreen', h=0.76):
    p.bloco(-w / 2, h - 0.04, -d / 2, w / 2, h, d / 2, cor, 0.012)
    p.bloco(-w / 2 + 0.09, h, -d / 2 + 0.09, w / 2 - 0.09, h + 0.0072, d / 2 - 0.09, couro)
    p.bloco(-w / 2 + 0.06, h - 0.16, -d / 2 + 0.05, w / 2 - 0.06, h - 0.04, d / 2 - 0.05, cor)
    for i in range(3):
        x = (i - 1) * (w - 0.2) / 3
        p.bloco(x - w / 7.6, h - 0.145, -d / 2 + 0.034, x + w / 7.6, h - 0.055, -d / 2 + 0.052, cor, 0.006)
        p.bola((x, h - 0.1, -d / 2 + 0.026), 0.016, 'Brass', 0)
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.02, 0), (0.032, 0.06), (0.024, 0.12), (0.038, h - 0.3), (0.042, h - 0.16)], cor, 8, (sx * (w / 2 - 0.1), 0, sz * (d / 2 - 0.1)))
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('tampo', 0, h + 0.0075, 0)


@peca
def contrato(p, rng):
    p.bloco(-0.15, 0, -0.21, 0.15, 0.004, 0.21, 'Paper')
    for i in range(9): p.face([(x, 0.0102, z) for x, z in ((-0.11, -0.13 + i * 0.03), (-0.11, -0.12 + i * 0.03), (0.11 - 0.04 * (i % 3 == 2), -0.12 + i * 0.03), (0.11 - 0.04 * (i % 3 == 2), -0.13 + i * 0.03))], 'MetalPlateDark')
    p.face([(x, 0.0102, z) for x, z in ((-0.06, -0.18), (-0.06, -0.165), (0.06, -0.165), (0.06, -0.18))], 'Black')
    with p.frame(0.2, 0, 0.05, 28):
        p.torno([(0.004, -0.085), (0.008, -0.06), (0.0095, 0.03), (0.007, 0.075)], 'ClothBlack', 8, (0, 0.0115, 0), 'z')
        p.torno([(0.0103, -0.012), (0.0103, 0.0)], 'Brass', 8, (0, 0.0115, 0), 'z')
    p.bola((0.16, 0.0025, -0.04), (0.014, 0.004, 0.011), 'ClothNavy', 0)


@peca
def poca_agua(p, rng, r=0.5, cor='SteelGrayDark', brilho='PlasterSky'):
    n = 18
    raios = [r * (0.82 + 0.18 * math.sin(i * 1.7 + 0.4) * math.cos(i * 0.6)) for i in range(n)]
    anel = lambda q, y: [(math.cos(math.tau * i / n) * raios[i] * q, y, math.sin(math.tau * i / n) * raios[i] * q) for i in range(n)]
    p.aneis([anel(1.0, 0.0), anel(0.985, 0.0075)], cor, (False, True))
    p.aneis([[(q[0] * 0.5 - r * 0.2, 0.0142, q[2] * 0.22 + r * 0.25) for q in anel(1.0, 0)], [(q[0] * 0.48 - r * 0.2, 0.0146, q[2] * 0.2 + r * 0.25) for q in anel(1.0, 0)]], brilho, (False, True))


@peca
def mesa_necropsia(p, rng, corpo=False):
    p.bloco(-0.42, 0.82, -1.05, 0.42, 0.86, 1.05, 'MetalLight', 0.01)
    for a, b, c, e in ((-0.42, -0.385, -1.05, 1.05), (0.385, 0.42, -1.05, 1.05), (-0.385, 0.385, -1.05, -1.015), (-0.385, 0.385, 1.015, 1.05)): p.bloco(a, 0.86, c, b, 0.895, e, 'MetalPlate')
    p.disco_chao((0, 0.8665, 0.7), 0.05, 'Black', 10)
    for i in range(5): p.bloco(-0.34, 0.86, -0.85 + i * 0.3, 0.34, 0.868, -0.835 + i * 0.3, 'MetalPlate')
    p.bloco(-0.17, 0.06, -0.3, 0.17, 0.82, 0.3, 'MetalPlate', 0.012)
    p.bloco(-0.3, 0, -0.5, 0.3, 0.06, 0.5, 'MetalPlateDark', 0.012)
    p.cano([(0.3, 0.86, 0.98), (0.3, 1.16, 0.98), (0.3, 1.18, 0.82), (0.3, 1.1, 0.76)], 0.014, 'MetalPlate', 6, 0.05)
    p.solido(-0.42, 0, -1.05, 0.42, 0.89, 1.05)


@peca
def foco_cirurgico(p, rng, alto=0.95, aceso=True):
    p.torno([(0.09, 0.0), (0.09, -0.04), (0.035, -0.05), (0.035, -alto + 0.35)], 'MetalLight', 10)
    p.cano([(0, -alto + 0.38, 0), (0.28, -alto + 0.38, 0), (0.28, -alto + 0.12, 0)], 0.022, 'MetalLight', 8, 0.08)
    with p.frame(0.28, -alto, 0, 0, 10):
        p.torno([(0.05, 0.12), (0.12, 0.1), (0.31, 0.0), (0.29, -0.012), (0.26, 0.01)], 'EyeWhite', 16)
        for i in range(6):
            a = math.tau * i / 6
            p.torno([(0.055, 0.018), (0.055, -0.002)], 'Flash' if aceso else 'EyeWhite', 10, (math.cos(a) * 0.16, 0, math.sin(a) * 0.16), em='g' if aceso else 'k')
    if aceso: p.luz(0.28, -alto - 0.25, 0, 'Flash', 6, 1.9, 0.12, 2)


@peca
def gavetas_frias(p, rng, colunas=3, linhas=3, aberta=None, w=0.78, h=0.66, d=0.9):
    total, alto = colunas * w, linhas * h + 0.16
    p.bloco(-total / 2 - 0.04, 0, -d / 2, total / 2 + 0.04, alto + 0.04, d / 2 - 0.03, 'MetalPlate', 0.01)
    for i in range(colunas):
        for j in range(linhas):
            x, y = (i - (colunas - 1) / 2) * w, 0.12 + (j + 0.5) * h
            if aberta == (i, j):
                p.bloco(x - w / 2 + 0.05, y - h / 2 + 0.05, d / 2 - 0.032, x + w / 2 - 0.05, y + h / 2 - 0.05, d / 2 - 0.022, 'Black')
                p.bloco(x - 0.28, y - 0.16, d / 2 - 0.03, x + 0.28, y - 0.12, d / 2 + 1.35, 'MetalLight', 0.008)
                for s in (-1, 1): p.bloco(x + s * 0.28 - 0.012, y - 0.12, d / 2 - 0.02, x + s * 0.28 + 0.012, y - 0.07, d / 2 + 1.35, 'MetalPlate')
                with p.frame(x + w / 2 - 0.03, y, d / 2 - 0.0, 100): p.bloco(-w + 0.06, -h / 2 + 0.03, 0, 0, h / 2 - 0.03, 0.045, 'MetalLight', 0.01)
                p.solido(x - 0.28, 0, d / 2, x + 0.28, y - 0.07, d / 2 + 1.35)
                continue
            p.bloco(x - w / 2 + 0.03, y - h / 2 + 0.03, d / 2 - 0.032, x + w / 2 - 0.03, y + h / 2 - 0.03, d / 2 + 0.012, 'MetalLight', 0.01)
            p.bloco(x + w * 0.2, y - 0.03, d / 2 + 0.01, x + w * 0.36, y + 0.03, d / 2 + 0.05, 'MetalDark', 0.008)
            p.bloco(x - 0.1, y + 0.1, d / 2 + 0.01, x + 0.1, y + 0.19, d / 2 + 0.0195, 'Paper')
            for q in (-1, 1): p.bloco(x - w / 2 + 0.02, y + q * 0.17 - 0.035, d / 2 - 0.02, x - w / 2 + 0.05, y + q * 0.17 + 0.035, d / 2 + 0.03, 'MetalDark')
    p.solido(-total / 2 - 0.04, 0, -d / 2, total / 2 + 0.04, alto + 0.04, d / 2 + 0.02)


@peca
def capacitor(p, rng, h=3.0, r=0.62, aceso=True, tombado=False, cor='MechaGray'):
    p.torno([(r * 1.25, 0), (r * 1.25, 0.16), (r * 1.05, 0.22)], 'MetalDark', 16, liso=False)
    for i in range(8):
        a = math.tau * (i + 0.5) / 8
        p.bloco(math.cos(a) * r * 1.14 - 0.03, 0.15, math.sin(a) * r * 1.14 - 0.03, math.cos(a) * r * 1.14 + 0.03, 0.2, math.sin(a) * r * 1.14 + 0.03, 'MetalLight')
    p.torno([(r * 0.62, 0.2), (r * 0.62, h * 0.8)], 'JumpOrange', 14)
    n = max(5, int((h * 0.8 - 0.4) / 0.24))
    for i in range(n):
        y = 0.34 + i * (h * 0.8 - 0.5) / (n - 1)
        p.torno([(r * 0.6, y - 0.05), (r, y - 0.03), (r * 1.02, y), (r, y + 0.03), (r * 0.6, y + 0.05)], cor if i % 3 else 'Brass', 12)
    for a in range(3):
        t = math.tau * a / 3 + 0.4
        p.bloco(math.cos(t) * r * 0.72 - 0.03, 0.2, math.sin(t) * r * 0.72 - 0.03, math.cos(t) * r * 0.72 + 0.03, h * 0.82, math.sin(t) * r * 0.72 + 0.03, 'Brass')
    p.torno([(r * 0.95, h * 0.8), (r * 0.95, h * 0.84), (r * 0.4, h * 0.88)], 'MetalDark', 16, liso=False)
    p.bola((0, h * 0.94, 0), (r * 0.55, r * 0.42, r * 0.55), 'CoreBlue' if aceso else 'MetalLight', 1, 'g' if aceso else 'k')
    p.casco([(math.cos(math.tau * i / 8) * r * 1.1, y, math.sin(math.tau * i / 8) * r * 1.1) for i in range(8) for y in (0, h * 0.95)])
    if tombado: p.tomba(0, 90, 0)


@peca
def bonde(p, rng, tipo='carga', cor='JumpOrange', comp=6.4, w=2.3, sujo=True):
    for s in (-1, 1):
        for z in (-comp * 0.3, comp * 0.3):
            for q in (-0.42, 0.42): mv.roda(p, (s * 0.72, 0.3, z + q), 0.27, 0.12, 'x', 'MetalDark', 'MetalLight', 12)
            p.bloco(s * 0.86 - 0.05, 0.22, z - 0.72, s * 0.86 + 0.05, 0.42, z + 0.72, 'MetalPlateDark', 0.012)
    p.bloco(-0.62, 0.34, -comp / 2 + 0.2, 0.62, 0.55, comp / 2 - 0.2, 'MetalDark')
    p.bloco(-w / 2, 0.55, -comp / 2, w / 2, 0.72, comp / 2, cor, 0.02)
    p.bloco(-w / 2 + 0.03, 0.72, -comp / 2 + 0.03, w / 2 - 0.03, 0.745, comp / 2 - 0.03, 'MetalPlateDark')
    for s in (-1, 1):
        p.bloco(-0.12, 0.42, s * (comp / 2 + 0.12) - 0.13, 0.12, 0.56, s * (comp / 2 + 0.12) + 0.13, 'MetalDark', 0.012)
        for q in (-0.75, 0.75): p.torno([(0.05, -0.12), (0.05, 0.06), (0.13, 0.08), (0.13, 0.11)][::1 if s > 0 else 1], 'MetalLight', 10, (q, 0.5, s * (comp / 2) + (0.06 if s > 0 else -0.06)), 'z') if s > 0 else p.torno([(0.13, -0.11), (0.13, -0.08), (0.05, -0.06), (0.05, 0.12)], 'MetalLight', 10, (q, 0.5, -comp / 2 - 0.06), 'z')
    for i in range(8): p.face([(s_, 0.59, z) for s_, z in ()] or [(w / 2 + 0.0065, 0.58, -comp / 2 + 0.3 + i * comp / 8), (w / 2 + 0.0065, 0.58, -comp / 2 + 0.1 + i * comp / 8), (w / 2 + 0.0065, 0.69, -comp / 2 + 0.25 + i * comp / 8), (w / 2 + 0.0065, 0.69, -comp / 2 + 0.45 + i * comp / 8)], 'Black')
    p.solido(-w / 2, 0.1, -comp / 2, w / 2, 0.745, comp / 2)
    if tipo == 'carga':
        for s in (-1, 1):
            for i in range(5):
                z = -comp / 2 + 0.12 + i * (comp - 0.24) / 4
                p.bloco(s * (w / 2 - 0.05) - 0.03, 0.74, z - 0.03, s * (w / 2 - 0.05) + 0.03, 1.36, z + 0.03, 'MetalPlateDark')
            for y in (0.95, 1.3): p.bloco(s * (w / 2 - 0.05) - 0.014, y, -comp / 2 + 0.1, s * (w / 2 - 0.05) + 0.014, y + 0.1, comp / 2 - 0.1, 'MetalPlate')
            p.solido(s * (w / 2 - 0.05) - 0.04, 0.74, -comp / 2 + 0.08, s * (w / 2 - 0.05) + 0.04, 1.4, comp / 2 - 0.08)
    if tipo == 'passageiro':
        h = 2.75
        piso, z0, z1 = 0.745, -comp / 2 + 0.06, comp / 2 - 0.06
        for s in (-1, 1):
            x = s * (w / 2 - 0.05)
            vaos = [(z0, z0 + 0.12), (z1 - 0.12, z1)] + [(z0 + (z1 - z0) * f - 0.05, z0 + (z1 - z0) * f + 0.05) for f in (0.33, 0.67)] if s > 0 else [(z0, z0 + 0.12), (z1 - 0.12, z1), (-0.78, -0.68), (0.68, 0.78)] + [(z0 + 1.2, z0 + 1.3), (z1 - 1.3, z1 - 1.2)]
            for a, b in vaos: p.bloco(x - 0.04, 1.62, a, x + 0.04, h - 0.14, b, cor)
            if s > 0: p.bloco(x - 0.04, piso, z0, x + 0.04, 1.62, z1, cor, 0.01)
            else:
                for a, b in ((z0, -0.68), (0.68, z1)): p.bloco(x - 0.04, piso, a, x + 0.04, 1.62, b, cor, 0.01)
            p.bloco(x - 0.04, h - 0.14, z0, x + 0.04, h, z1, cor)
            for a, b in ((z0, -0.7), (0.7, z1)) if s < 0 else ((z0, z1),): p.solido(x - 0.05, piso, a, x + 0.05, h, b)
        for s, z in ((-1, z0), (1, z1)):
            p.bloco(-w / 2 + 0.09, piso, z - 0.04, w / 2 - 0.09, 1.62, z + 0.04, cor, 0.01)
            p.bloco(-w / 2 + 0.09, h - 0.14, z - 0.04, w / 2 - 0.09, h, z + 0.04, cor)
            p.bloco(-0.05, 1.62, z - 0.03, 0.05, h - 0.14, z + 0.03, cor)
            for q in (-0.62, 0.62): p.torno([(0.13, s * 0.03), (0.13, s * 0.075)] if s > 0 else [(0.13, -0.075), (0.13, -0.03)], 'EyeWhite', 12, (q, 1.12, z), 'z')
            p.solido(-w / 2, piso, z - 0.05, w / 2, h, z + 0.05)
            p.bloco(-w / 2 + 0.1, 1.62, z - 0.008, -0.055, h - 0.145, z + 0.008, 'Glass', em='v')
        p.prisma([(-w / 2, h), (w / 2, h), (w / 2 - 0.12, h + 0.12), (-w / 2 + 0.12, h + 0.12)], 'z', z0 - 0.04, z1 + 0.04, 'EyeWhite')
        p.solido(-w / 2, h - 0.02, z0, w / 2, h + 0.12, z1)
        for s in (-1, 1):
            for z in ((-1.9, 1.9) if s < 0 else (-1.9, 0.0, 1.9)):
                x = s * (w / 2 - 0.36)
                p.bloco(x - 0.22, piso + 0.36, z - 0.62, x + 0.22, piso + 0.44, z + 0.62, 'ClothNavy', 0.02)
                p.bloco(x + s * 0.2 - 0.04, piso + 0.5, z - 0.62, x + s * 0.2 + 0.04, piso + 0.92, z + 0.62, 'ClothNavy', 0.02)
                for q in (-0.5, 0.5): p.bloco(x - 0.16, piso, z + q - 0.02, x + 0.16, piso + 0.36, z + q + 0.02, 'MetalDark')
        p.cano([(0, h - 0.18, z0 + 0.3), (0, h - 0.18, z1 - 0.3)], 0.016, 'MetalLight', 6)
        for z in (z0 + 0.5, 0, z1 - 0.5): p.cano([(0, h, z), (0, h - 0.18, z)], 0.012, 'MetalLight', 5)


@peca
def turbogerador(p, rng, comp=5.2, r=0.95, cor='PaintGreen'):
    p.bloco(-comp / 2 - 0.2, 0, -r - 0.15, comp / 2 + 0.2, 0.35, r + 0.15, 'ConcreteDark', 0.03)
    c = (0, 0.35 + r * 0.92, 0)
    meio = lambda a, b, q0, q1, cor_, lados=18: p.torno([(q0, a), (q1, a + 0.06), (q1, b - 0.06), (q0, b)], cor_, lados, c, 'x')
    meio(-comp / 2, -comp * 0.12, r * 0.86, r * 0.92, cor)
    meio(-comp * 0.09, comp * 0.22, r * 0.66, r * 0.72, 'MetalPlate')
    meio(comp * 0.25, comp / 2 - 0.35, r * 0.78, r * 0.84, cor)
    p.torno([(0.22, -comp * 0.13), (0.22, comp * 0.26)], 'MetalDark', 10, c, 'x')
    p.torno([(0.3, comp / 2 - 0.36), (0.3, comp / 2 + 0.05), (0.12, comp / 2 + 0.12)], 'MetalDark', 12, c, 'x')
    for x in (-comp * 0.46, -comp * 0.31, -comp * 0.16, comp * 0.29, comp * 0.4): p.torno([(r * (0.95 if x < 0 else 0.87), x - 0.05), (r * (0.95 if x < 0 else 0.87), x + 0.05)], mv.tom(cor), 18, c, 'x')
    for x in (-comp * 0.4, -comp * 0.2, comp * 0.02, comp * 0.34):
        for s in (-1, 1): p.casco([(x + q, y, z) for q in (-0.12, 0.12) for y, z in ((0.3, s * r * 0.9), (0.3, s * r * 0.4), (0.85, s * r * 0.5))])
        p.prisma([(-r * 0.9, 0.34), (r * 0.9, 0.34), (r * 0.62, 0.72), (-r * 0.62, 0.72)], 'x', x - 0.12, x + 0.12, 'MetalPlateDark')
    for k in range(3): p.bloco(-comp * 0.42 + k * 0.3, c[1] + r * 0.84, -0.16, -comp * 0.42 + k * 0.3 + 0.2, c[1] + r * 1.08, 0.16, 'MetalPlateDark', 0.012)
    with p.frame(comp * 0.06, 0.35, r * 0.95, 0):
        p.bloco(-0.3, 0, -0.1, 0.3, 0.95, 0.12, 'MetalPlate', 0.012)
        for i in range(3): medidor(p, -0.18 + i * 0.18, 0.76, 0.12, 0.07, 200 - i * 60)
        for i in range(4): p.bloco(-0.2 + i * 0.12, 0.42, 0.12, -0.14 + i * 0.12, 0.48, 0.14, ('HullRed', 'ToxicDark', 'JumpOrange', 'Black')[i], 0.005)
    p.casco([(s * comp / 2, y, z) for s in (-1, 1) for y, z in ((0, -r - 0.15), (0, r + 0.15), (c[1], -r * 0.95), (c[1], r * 0.95), (c[1] + r * 0.8, -r * 0.5), (c[1] + r * 0.8, r * 0.5))])


@peca
def canteiro(p, rng, w=2.4, d=0.8, morto=True, luz=True, niveis=2):
    alto = niveis * 0.95 + 0.25
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.03) - 0.025, 0, sz * (d / 2 - 0.03) - 0.025, sx * (w / 2 - 0.03) + 0.025, alto, sz * (d / 2 - 0.03) + 0.025, 'MetalLight')
    for n in range(niveis):
        y = 0.35 + n * 0.95
        p.bloco(-w / 2 + 0.06, y, -d / 2 + 0.06, w / 2 - 0.06, y + 0.03, d / 2 - 0.06, 'MetalPlate')
        for a, b, c, e in ((-w / 2 + 0.055, w / 2 - 0.055, -d / 2 + 0.055, -d / 2 + 0.085), (-w / 2 + 0.055, w / 2 - 0.055, d / 2 - 0.085, d / 2 - 0.055), (-w / 2 + 0.055, -w / 2 + 0.085, -d / 2 + 0.085, d / 2 - 0.085), (w / 2 - 0.085, w / 2 - 0.055, -d / 2 + 0.085, d / 2 - 0.085)): p.bloco(a, y + 0.03, c, b, y + 0.24, e, 'EyeWhite')
        p.bloco(-w / 2 + 0.085, y + 0.03, -d / 2 + 0.085, w / 2 - 0.085, y + 0.17, d / 2 - 0.085, 'Soil')
        for i in range(4):
            x, z = -w / 2 + 0.3 + i * (w - 0.6) / 3, rng.uniform(-0.12, 0.12)
            for k in range(2):
                a = rng.random() * math.tau
                q = Vector((x, y + 0.165, z))
                t = q + Vector((math.cos(a) * 0.14, rng.uniform(0.18, 0.34), math.sin(a) * 0.12))
                p.cano([q, q.lerp(t, 0.6) + Vector((0, 0.05, 0)), t], [0.009, 0.007, 0.003], 'DeadWood' if morto else 'RotFleshDark', 3)
        if n < niveis - 1 or luz:
            p.bloco(-w / 2 + 0.2, y + 0.84, -0.06, w / 2 - 0.2, y + 0.88, 0.06, 'MetalPlateDark')
            for s in (-1, 1):
                p.bloco(s * (w / 2 - 0.03) - 0.015, y + 0.85, -d / 2 + 0.05, s * (w / 2 - 0.03) + 0.015, y + 0.872, d / 2 - 0.05, 'MetalPlateDark')
                p.bloco(min(s * (w / 2 - 0.2), s * (w / 2 - 0.045)), y + 0.854, -0.02, max(s * (w / 2 - 0.2), s * (w / 2 - 0.045)), y + 0.868, 0.02, 'MetalPlateDark')
            p.bloco(-w / 2 + 0.24, y + 0.825, -0.035, w / 2 - 0.24, y + 0.842, 0.035, 'Magic' if luz else 'EyeWhite', em='g' if luz else 'k')
    p.solido(-w / 2, 0, -d / 2, w / 2, alto, d / 2)


@peca
def cortina_tiras(p, rng, w=2.0, h=2.4, cor='PlasterSky'):
    n = int(w / 0.2)
    p.bloco(-w / 2, h - 0.05, -0.03, w / 2, h, 0.03, 'MetalPlate')
    for i in range(n):
        if rng.random() < 0.25: continue
        x = -w / 2 + (i + 0.5) * w / n
        p.bloco(x - 0.085, 0.05 + rng.random() * 0.3, -0.006 + 0.014 * (i % 2 - 0.5), x + 0.085, h - 0.05, 0.006 + 0.014 * (i % 2 - 0.5), 'Glass', em='v')


@peca
def tapume(p, rng, w=2.0, h=2.2, n=5, cor='PlankLight'):
    for i in range(n):
        y = 0.18 + i * (h - 0.3) / (n - 1)
        with p.frame(rng.uniform(-0.04, 0.04), y, 0.02 + 0.026 * (i % 2), 0, 0, rng.uniform(-7, 7)): p.bloco(-w / 2, -0.09, 0, w / 2, 0.09, 0.024, cor if i % 3 else 'PlankDark', 0.006)
    p.solido(-w / 2, 0, 0, w / 2, h, 0.08)


@peca
def papeis(p, rng, r=1.0, n=10):
    postos = []
    for _ in range(n * 12):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        q = (math.cos(a) * d, math.sin(a) * d)
        if len(postos) < n and all(math.hypot(q[0] - w[0], q[1] - w[1]) > 0.37 for w in postos): postos.append(q)
    for i, (x, z) in enumerate(postos):
        with p.frame(x, 0.0, z, rng.random() * 360): p.bloco(-0.105, 0, -0.148, 0.105, 0.0075, 0.148, 'Paper' if i % 4 else 'KhakiLight')


@peca
def monte_areia(p, rng, rx=2.0, rz=1.4, h=0.5, cor='DesertSand'):
    n = 18
    anel = lambda q: [(math.cos(math.tau * i / n) * rx * q * (1 + 0.12 * math.sin(i * 2.1 + rx)), h * (1 - q * q) ** 2 * (1 + 0.1 * math.sin(i * 1.3) * q) - (0.03 if q > 0.99 else 0), math.sin(math.tau * i / n) * rz * q * (1 + 0.12 * math.sin(i * 2.1 + rx))) for i in range(n)]
    p.aneis([anel(q) for q in (1.0, 0.8, 0.58, 0.36, 0.16)], cor, (False, True), True)


@peca
def quadro_memoria(p, rng, texto='FUNDAÇÃO', n=0, w=1.9, h=1.25):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.035, 'PlankDark', 0.008)
    p.bloco(-w / 2 + 0.05, -h / 2 + 0.05, 0.03, w / 2 - 0.05, h / 2 - 0.05, 0.0425, 'PlasterCream')
    p.texto(texto, (0, h / 2 - 0.17, 0.049), 0.1, 'CharLeatherDark', largura=w - 0.3)
    y0, y1, x0, x1 = -h / 2 + 0.12, h / 2 - 0.3, -w / 2 + 0.72, w / 2 - 0.12
    p.bloco(x0 - 0.02, y0 - 0.02, 0.041, x1 + 0.02, y1 + 0.02, 0.052, 'ClothBlack')
    z = 0.0585
    meio = (x0 + x1) / 2
    f = lambda pts, cor, k=0: p.face([(x, y, z + k * 0.0065) for x, y in pts], cor)
    f([(x0, y0), (x1, y0), (x1, y1), (x0, y1)], 'KhakiLight' if n != 2 else 'WinterShade')
    f([(x0, y0), (x1, y0), (x1, y0 + 0.2), (x0, y0 + 0.2)], 'KhakiDark' if n != 2 else 'SteelGrayDark', 1)
    if n == 0:
        f([(meio - 0.3, y0 + 0.2), (meio + 0.3, y0 + 0.2), (meio + 0.3, y0 + 0.36), (meio - 0.3, y0 + 0.36)], 'CharLeatherDark', 1)
        for i in range(5): f([(meio - 0.4 + i * 0.18, y0 + 0.06), (meio - 0.33 + i * 0.18, y0 + 0.06), (meio - 0.33 + i * 0.18, y0 + 0.24), (meio - 0.4 + i * 0.18, y0 + 0.24)], 'RootDark', 2)
    elif n == 1:
        p.anel((meio, y0 + 0.42, z + 0.0065), 0.15, 0.21, 'CharLeatherDark', 16)
        for i in range(3): f([(meio - 0.32 + i * 0.09, y0 + 0.1), (meio - 0.27 + i * 0.09, y0 + 0.1), (meio - 0.27 + i * 0.09, y0 + 0.26), (meio - 0.32 + i * 0.09, y0 + 0.26)], 'RootDark', 2)
    else:
        b = (x1 - x0) / 2 - 0.03
        for i in range(5): f([(meio - b + i * 0.13, y0 + 0.08), (meio - b + 0.07 + i * 0.13, y0 + 0.08), (meio - b + 0.07 + i * 0.13, y0 + 0.27), (meio - b + i * 0.13, y0 + 0.27)], 'RootDark', 2)
        f([(meio + b - 0.12, y0 + 0.08), (meio + b - 0.07, y0 + 0.08), (meio + b - 0.07, y0 + 0.33), (meio + b - 0.12, y0 + 0.33)], 'Black', 2)
        f([(meio + b - 0.22, y0 + 0.36), (meio + b, y0 + 0.36), (meio + b - 0.05, y0 + 0.43), (meio + b - 0.095, y0 + 0.455), (meio + b - 0.17, y0 + 0.43)], 'Black', 2)
    for i in range(7): p.face([(x, y, 0.049) for x, y in ((-w / 2 + 0.14, h / 2 - 0.38 - i * 0.1), (-w / 2 + 0.6 - 0.14 * (i % 3 == 2), h / 2 - 0.38 - i * 0.1), (-w / 2 + 0.6 - 0.14 * (i % 3 == 2), h / 2 - 0.355 - i * 0.1), (-w / 2 + 0.14, h / 2 - 0.355 - i * 0.1))], 'KhakiDark')


@peca
def bebedouro(p, rng, vazio=True):
    p.bloco(-0.16, 0.03, -0.16, 0.16, 0.95, 0.14, 'EyeWhite', 0.015)
    p.bloco(-0.14, 0, -0.14, 0.14, 0.03, 0.12, 'MetalDark')
    p.bloco(-0.13, 0.62, 0.135, 0.13, 0.86, 0.15, 'PlasterSky', 0.006)
    p.bloco(-0.12, 0.6, 0.14, 0.12, 0.625, 0.25, 'MetalLight', 0.006)
    for s, c in ((-1, 'ClothBlue'), (1, 'HullRed')):
        p.bloco(s * 0.06 - 0.018, 0.76, 0.148, s * 0.06 + 0.018, 0.8, 0.2, 'MetalLight', 0.004)
        p.bloco(s * 0.06 - 0.016, 0.8, 0.165, s * 0.06 + 0.016, 0.812, 0.2, c)
    p.torno([(0.05, 0.945), (0.055, 1.0), (0.135, 1.05), (0.14, 1.12), (0.133, 1.2), (0.14, 1.28), (0.135, 1.36), (0.05, 1.4)], 'PlasterSky', 14)
    p.solido(-0.16, 0, -0.16, 0.16, 1.38, 0.15)


@peca
def estante_livros(p, rng, w=1.8, h=2.2, d=0.36, cor='WoodDark'):
    p.bloco(-w / 2, 0, -d / 2, w / 2, h, -d / 2 + 0.02, 'RootDark')
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.0175) - 0.0175, 0, -d / 2 + 0.02, s * (w / 2 - 0.0175) + 0.0175, h, d / 2, cor)
    p.bloco(-w / 2 - 0.02, h, -d / 2, w / 2 + 0.02, h + 0.05, d / 2 + 0.02, cor, 0.01)
    p.bloco(-w / 2 + 0.035, 0, -d / 2 + 0.02, w / 2 - 0.035, 0.09, d / 2 - 0.01, cor)
    n = 5
    for i in range(n):
        y = 0.09 + i * (h - 0.09) / n
        p.bloco(-w / 2 + 0.035, y, -d / 2 + 0.02, w / 2 - 0.035, y + 0.025, d / 2 - 0.01, cor)
        x = -w / 2 + 0.05
        while x < w / 2 - 0.12:
            if rng.random() < 0.18:
                x += rng.uniform(0.08, 0.26)
                continue
            larg, alto, fundo = rng.uniform(0.03, 0.06), rng.uniform(0.22, 0.33), rng.uniform(0.17, 0.23)
            if x + larg > w / 2 - 0.05: break
            c = rng.choice(('ClothRed', 'PaintGreen', 'ClothNavy', 'Leather', 'KhakiDark', 'PlasterCream', 'CharLeatherDark'))
            p.bloco(x, y + 0.025, -d / 2 + 0.05, x + larg - 0.004, y + 0.025 + alto, -d / 2 + 0.05 + fundo, c)
            if larg > 0.045: p.bloco(x + 0.004, y + 0.06, -d / 2 + 0.05 + fundo - 0.002, x + larg - 0.008, y + 0.09, -d / 2 + 0.057 + fundo, 'Brass')
            x += larg
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def chuveiro_descon(p, rng, cor='ClothBlue'):
    for s in (-1, 1): p.cano([(s * 0.55, 0.02, 0.09), (s * 0.55, 2.2, 0.09), (s * 0.55, 2.35, 0.24), (s * 0.55, 2.35, 0.7)], 0.03, 'MetalLight', 8, 0.08)
    p.cano([(-0.55, 2.35, 0.66), (0.55, 2.35, 0.66)], 0.024, 'MetalLight', 8)
    for y in (0.6, 1.1, 1.6, 2.0):
        for s in (-1, 1):
            p.cano([(s * 0.55, y, 0.09), (s * 0.47, y, 0.17)], 0.014, 'MetalLight', 6)
            p.bola((s * 0.455, y, 0.185), 0.032, cor, 0)
    for x in (-0.28, 0.0, 0.28): p.torno([(0.02, 2.33), (0.07, 2.27), (0.07, 2.255), (0.02, 2.255)], cor, 10, (x, 0, 0.66))
    p.bloco(-0.62, 0.0, 0.0, 0.62, 0.02, 1.0, 'PlasterSky')
    for i in range(6): p.bloco(-0.5, 0.0195, 0.14 + i * 0.14, 0.5, 0.0265, 0.18 + i * 0.14, 'MetalPlateDark')
    p.bloco(-0.12, 1.15, 0.0, 0.12, 1.4, 0.06, 'MetalPlate', 0.01)
    p.torno([(0.05, 0.06), (0.05, 0.085)], 'ToxicLight', 10, (0, 1.3, 0), 'z', em='g')
    p.bloco(-0.07, 1.18, 0.058, 0.07, 1.22, 0.072, cor)


@peca
def camera_tripe(p, rng, h=1.35):
    for i in range(3):
        a = math.tau * i / 3 + math.pi / 2
        p.barra((math.cos(a) * 0.05, h - 0.2, math.sin(a) * 0.05), (math.cos(a) * 0.42, 0.0, math.sin(a) * 0.42), 0.028, 0.028, 'MetalDark')
    p.torno([(0.06, h - 0.24), (0.06, h - 0.18), (0.022, h - 0.17), (0.022, h - 0.02), (0.07, h)], 'MetalDark', 10)
    p.bloco(-0.1, h, -0.2, 0.1, h + 0.2, 0.2, 'ClothBlack', 0.014)
    p.torno([(0.06, 0.195), (0.06, 0.3), (0.08, 0.31), (0.08, 0.36), (0.06, 0.36), (0.055, 0.33)], 'MetalDark', 12, (0, h + 0.09, 0), 'z')
    p.disco((0, h + 0.09, 0.335), 0.055, 'CharLens', 12)
    for z in (-0.1, 0.08): p.torno([(0.095, -0.03), (0.095, 0.03)], 'MetalPlateDark', 14, (0, h + 0.29, z), 'x')
    p.bloco(0.1, h + 0.06, -0.12, 0.14, h + 0.16, 0.0, 'MetalPlate', 0.008)
    p.solido(-0.12, 0, -0.2, 0.12, h + 0.3, 0.2)


@peca
def quadro_mapa(p, rng, w=2.6, h=1.2):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.06, 'MetalPlateDark', 0.012)
    p.bloco(-w / 2 + 0.05, -h / 2 + 0.05, 0.055, w / 2 - 0.05, h / 2 - 0.05, 0.067, 'CharLens')
    z = 0.0745
    linha = lambda a, b, cor, em='k': p.camada(em).box(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, z), (abs(a[0] - b[0]) + 0.014, abs(a[1] - b[1]) + 0.014, 0.004), cor)
    for x0, x1, y0, y1, c in ((-0.35, 0.35, -0.42, 0.14, 'CoreBlue'), (-1.1, -0.5, 0.18, 0.42, 'LabTeal'), (-0.42, 0.42, 0.24, 0.42, 'LabTeal'), (0.52, 1.12, 0.12, 0.42, 'Hazard'), (-1.12, -0.52, -0.4, 0.04, 'JumpOrange'), (0.52, 1.12, -0.42, -0.02, 'JumpOrange')):
        for a, b in (((x0, y0), (x1, y0)), ((x0, y1), (x1, y1)), ((x0, y0), (x0, y1)), ((x1, y0), (x1, y1))):
            vertical = a[0] == b[0]
            linha((a[0], a[1] + (0.02 if vertical else 0)), (b[0], b[1] - (0.02 if vertical else 0)), c, 'g')
    p.torno([(0.2, z), (0.2, z + 0.004), (0.17, z + 0.004), (0.17, z)], 'CoreBlue', 16, (0, -0.14, 0), 'z', em='g')
    for i in range(14): p.bloco(-1.0 + i * 0.15, -h / 2 + 0.07, 0.066, -0.97 + i * 0.15, -h / 2 + 0.1, 0.0745, ('Red', 'Hazard', 'ToxicGlow')[i % 3], em='g' if i % 4 else 'k')


@peca
def estante_perfeita(p, rng, w=1.8, h=2.2, d=0.45):
    n = 5
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.02) - 0.02, 0, sz * (d / 2 - 0.02) - 0.02, sx * (w / 2 - 0.02) + 0.02, h, sz * (d / 2 - 0.02) + 0.02, 'EyeWhite')
    cores = ('HullRed', 'PaintGreen', 'ClothBlue', 'JumpOrange', 'ClothYellow')
    for i in range(n):
        y = 0.12 + i * (h - 0.2) / n
        p.bloco(-w / 2 + 0.041, y, -d / 2 + 0.01, w / 2 - 0.041, y + 0.03, d / 2 - 0.01, 'WoodLight')
        k = int((w - 0.2) / 0.14)
        for q in range(k):
            x = -(k - 1) * 0.07 + q * 0.14
            if i in (1, 3): mv_lata(p, x, y + 0.03, d / 2 - 0.09, cores[(i + 0) % 5])
            elif q % 2 == 0: p.bloco(x + 0.07 - 0.12, y + 0.03, -0.1, x + 0.07 + 0.12, y + 0.25, d / 2 - 0.05, 'KhakiLight'), p.bloco(x + 0.07 - 0.06, y + 0.11, d / 2 - 0.052, x + 0.07 + 0.06, y + 0.19, d / 2 - 0.0435, 'EyeWhite')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def mv_lata(p, x, y, z, faixa): p.torno([(0.05, y), (0.052, y + 0.03), (0.052, y + 0.11), (0.05, y + 0.145)], lambda i, s: faixa if i == 1 else 'MetalLight', 8, (x, 0, z))


@peca
def rack(p, rng, n=5, ligado=True, cor='ClothBlack', h=2.0, w=0.62, d=0.9):
    total, frente = n * w, d / 2
    p.bloco(-total / 2 + 0.03, 0, -d / 2 + 0.04, total / 2 - 0.03, 0.08, frente - 0.06, 'MetalDark')
    p.bloco(-total / 2, 0.08, -d / 2, total / 2, h, frente - 0.12, cor)
    p.bloco(-total / 2, h - 0.07, frente - 0.12, total / 2, h, frente, cor)
    p.bloco(-total / 2, 0.08, frente - 0.12, total / 2, 0.15, frente, cor)
    p.solido(-total / 2, 0, -d / 2, total / 2, h, frente)
    f = frente - 0.12
    quad = lambda x0, x1, y0, y1, z, c, em='k': p.face([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], c, em)
    for i in range(n + 1):
        x = -total / 2 + i * w
        p.bloco(max(-total / 2, x - 0.022), 0.15, f, min(total / 2, x + 0.022), h - 0.07, frente, cor)
    for i in range(n):
        a, b = -total / 2 + i * w + 0.05, -total / 2 + (i + 1) * w - 0.05
        y = 0.2
        q = rng.randrange(4)
        while y < h - 0.2:
            u = (0.13, 0.2, 0.26, 0.09)[q % 4]
            if y + u > h - 0.1: break
            c = ('SteelGrayDark', 'MechaGray', 'SteelGrayLight', 'ClothNavy')[q % 4]
            sai = f + (0.05, 0.075, 0.06, 0.045)[q % 4]
            p.bloco(a, y, f - 0.01, b, y + u - 0.014, sai, c)
            z = sai + 0.0065
            if q % 4 == 0:
                for k in range(4): quad(a + 0.03 + k * 0.075, a + 0.09 + k * 0.075, y + 0.025, y + u - 0.04, z, 'Black')
            elif q % 4 == 1:
                for k in range(4): quad(a + 0.04, b - 0.16, y + 0.03 + k * 0.038, y + 0.048 + k * 0.038, z, 'Black')
                quad(b - 0.13, b - 0.04, y + 0.03, y + u - 0.045, z, 'Black')
            elif q % 4 == 2:
                p.bloco(a + 0.03, y + 0.03, sai - 0.004, b - 0.03, y + u - 0.045, z + 0.006, 'MetalDark')
                quad(a + 0.05, b - 0.05, y + 0.05, y + u - 0.065, z + 0.0125, 'ToxicDark' if ligado else 'Black', 'g' if ligado else 'k')
                for k in range(3): quad(a + 0.07, b - 0.1 - 0.07 * ((k * 2 + i) % 3), y + 0.075 + k * 0.04, y + 0.09 + k * 0.04, z + 0.019, 'ToxicGlow' if ligado else 'ToxicDark', 'g' if ligado else 'k')
            for k in range(3 if q % 4 != 2 else 0):
                aceso = ligado and rng.random() < 0.8
                x = b - 0.03 - k * 0.028
                quad(x - 0.009, x + 0.009, y + u - 0.034, y + u - 0.02, z, rng.choice(('ToxicGlow', 'CoreBlue', 'HotSpark', 'LightBladeRed')) if aceso else 'MetalDark', 'g' if aceso else 'k')
            y += u
            q += 1 + rng.randrange(2)
        if rng.random() < 0.5: p.cano([(b - 0.02, h - 0.3, f + 0.085), (b - 0.05, 1.2, f + 0.1), (b - 0.015, 0.6, f + 0.085), (b - 0.03, 0.17, f + 0.06)], 0.009, rng.choice(('ClothBlue', 'ClothYellow', 'HullRed')), 4)
        x = -total / 2 + (i + 0.5) * w
        for k in range(5): p.face([(x + 0.2, 0.5 + k * 0.05, -d / 2 - 0.0065), (x - 0.2, 0.5 + k * 0.05, -d / 2 - 0.0065), (x - 0.2, 0.525 + k * 0.05, -d / 2 - 0.0065), (x + 0.2, 0.525 + k * 0.05, -d / 2 - 0.0065)], 'Black')


def assenta_giro(nome, x, y, z, roll=0, pitch=0, yaw=0, seed=0, desce=0.0, **op):
    m = molda_leve(nome, ZM_molde.catalogo[nome].desenha, seed, op)
    k = ZM_molde.alvo['k']
    if desce:
        chaves = ('k', 'g', 'v', 'c')
        kits_ = {id(ZM_molde.alvo[c]): ZM_molde.alvo[c] for c in chaves if ZM_molde.alvo[c]}
        with k.frame(x, y, z, yaw, pitch, roll): return assenta(m, 0, -desce, 0)
    return assenta(m, x, y, z, yaw, pitch, roll)


def piso_placa(k, pts, y, cor, claro):
    from ZM_arq import recorta, plana
    x0, x1, z0, z1 = min(p[0] for p in pts), max(p[0] for p in pts), min(p[1] for p in pts), max(p[1] for p in pts)
    nx, nz = max(1, round((x1 - x0) / 1.3)), max(1, round((z1 - z0) / 1.3))
    for i in range(nx):
        for j in range(nz):
            a, b, c, d = x0 + (x1 - x0) * i / nx, x0 + (x1 - x0) * (i + 1) / nx, z0 + (z1 - z0) * j / nz, z0 + (z1 - z0) * (j + 1) / nz
            q = recorta(pts, a, b, c, d)
            if q: plana(k, [(x, y, z) for x, z in q], claro if (i + j) % 2 else cor, (0, 1, 0))


def anel_solto(k, r, larg, esp, cor, n=28):
    linhas = [[(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, z) for i in range(n)] for q, z in ((r - esp, -larg / 2), (r, -larg / 2), (r, larg / 2), (r - esp, larg / 2))]
    k.rings(linhas + [linhas[0]], cor, (False, False), True)
    for i in range(12): k.solid(k.m, [(math.cos(math.tau * (i + q) / 12) * u, math.sin(math.tau * (i + q) / 12) * u, z) for q in (0, 1) for u in (r - esp - 0.03, r + 0.03) for z in (-larg / 2, larg / 2)])
