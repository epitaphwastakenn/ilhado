import sys, time
from ZM_ferro import *
from ZM_ilha_planta import *
import ZM_ilha_salas
import ZM_ilha_fora
from ZM_ilha_mar import Vagas
from ZM_rocha import onda
import ZM_molde

molda_cheia = ZM_molde.molda
inteiras = {'placa_ar', 'esqueleto', 'gravata', 'barco_pequeno', 'placa', 'capim', 'quadro_avisos'}
poupados = {}
minimos = {'torre_luz': 0.09, 'servidor': 0.16, 'armario_metal': 0.075, 'barril': 0.075, 'mesa_escritorio': 0.075, 'tubulacao': 0.07, 'arquivo_gaveta': 0.07, 'caixote': 0.075, 'cadeira': 0.07, 'container': 0.13, 'cilindro_gas': 0.085, 'cama_hospital': 0.085, 'cadeira_giratoria': 0.075, 'estante_amostras': 0.08, 'mesa_lab': 0.075, 'banco_vestiario': 0.075, 'beliche': 0.11, 'maca': 0.075, 'empilhadeira': 0.1, 'bomba_agua': 0.09, 'vagonete': 0.1, 'prateleira_industrial': 0.09, 'quadro_avisos': 0.06, 'entulho_teto': 0.1, 'alga': 0.1, 'gerador': 0.08, 'chuveiro': 0.075, 'mala': 0.075, 'painel_controle': 0.036, 'cabide_parede': 0.075}


def molda_leve(nome, desenha, seed, variacao):
    m = molda_cheia(nome, desenha, seed, variacao)
    m.luzes = [l for l in m.luzes if l[3] > 0.55]
    if nome in ('cadeira', 'cadeira_giratoria', 'beliche', 'mesa_escritorio', 'painel_controle') and len(m.solidos) > 1: m.solidos = [[q for s in m.solidos for q in s]]
    if nome in inteiras or getattr(m, 'revista', False): return m
    m.revista = True
    antes = m.triangulos
    novas = {}
    for tag, verts, faces in ZM_molde.ilhas(m):
        usados = sorted({i for f in faces for i in f[0]})
        if max(max(verts[i][q] for i in usados) - min(verts[i][q] for i in usados) for q in range(3)) < minimos.get(nome, 0.052): continue
        vs, fs = novas.setdefault(tag, ([], []))
        troca = {i: len(vs) + n for n, i in enumerate(usados)}
        vs += [verts[i] for i in usados]
        fs += [([troca[i] for i in ids], cor, liso) for ids, cor, liso in faces]
    m.camadas = novas
    q = poupados.setdefault(nome, [0, 0])
    q[0] += antes - m.triangulos
    q[1] += antes
    return m


ZM_molde.molda = molda_leve

kits, olhares = {}, {}
compridas = {'sonda', 'hastes', 'bombas', 'cisterna', 'doca', 'controle', 'saguao', 'corr_n', 'corr_s', 'corr_o', 'corr_l', 'corr_1', 'corr1_s', 'corr1_n', 'gal_n', 'gal_s', 'gal_o', 'gal_l', 'poco'}
setores = {
    'saguao': ('saguao', 'seguranca', 'administracao'), 'refeitorio': ('refeitorio', 'cozinha', 'camara_fria'), 'treino': ('treinamento', 'banheiro'), 'escada_n': ('escada_n',),
    'corredores': ('corr_n', 'corr_o', 'corr_s', 'corr_l'), 'acesso': ('vestiario', 'chuveiros', 'eclusa', 'ferramentaria'), 'saude': ('enfermaria', 'cirurgia', 'farmacia', 'limpo_a'),
    'servico': ('ambulancia', 'lavanderia', 'necroterio', 'almoxarifado'), 'lama': ('lama',), 'hastes': ('hastes',), 'oficina': ('oficina',), 'forca': ('forca',), 'sonda': ('sonda',), 'poco': ('poco',),
    'dormitorios': ('corr_1', 'convivio', 'dorm_a', 'dorm_b', 'banheiro_1'), 'chefia': ('gerencia', 'radio'), 'controle': ('controle', 'passarela_s'),
    'amostras': ('estacao', 'corr1_s', 'laboratorio', 'mapas', 'limpo_b'), 'arquivo': ('arquivo',), 'azul': ('azul',), 'doca': ('doca',), 'rampa': ('rampa',), 'ventilacao': ('ventilacao',), 'cabos': ('corr1_n', 'eletrica', 'compressores'),
    'galerias': ('gal_o', 'gal_l', 'gal_n', 'gal_s'), 'bombas': ('bombas',), 'cisterna': ('cisterna',), 'mergulho': ('valvulas', 'mergulho'), 'noite': ('noite',), 'amarelo': ('amarelo',),
    'fundo': ('escada_f', 'camera', 'limpo_c', 'antecamara'), 'rocha': ('rocha',), 'vermelha': ('vermelha', 'umbral')}
setor_de = {sala: nome for nome, salas in setores.items() for sala in salas}


class Casa:
    def __init__(self, nome):
        self.nome = nome
        cheio = setor_de[nome] + '.' + nome
        self.k, self.g, self.v = Kit('malha;' + cheio), Kit('brilho;' + cheio), Kit('vidro;' + cheio)
        self.m, self.mg, self.mv, self.mc = (Kit(tipo + ';' + cheio + ('_moveis_longe' if nome in compridas else '_moveis')) for tipo in ('malha', 'brilho', 'vidro', 'cristal'))


def de(nome):
    if nome not in kits: kits[nome] = Casa(nome)
    return kits[nome]


def cascas(o):
    for nome in o.grupos():
        c = Kit('malha;' + setor_de[nome] + '.obra_' + nome)
        o.pele(c, nome)
        c.bake()
    c = Kit('malha;marco_casca')
    for nome in o.fachadas(): o.pele(c, nome, True)
    c.bake()


def molduras(o):
    cores = {'azul': None, 'amarelo': None, 'vermelho': None, 'rocha': None}
    for p in o.portas:
        if p['tipo'] in cores: continue
        c = de(p['grupo'])
        cor = {'portao': 'Hazard', 'selada': 'LabTeal', 'dupla': 'AirlinerTeal', 'frio': 'MetalLight'}.get(p['tipo'], 'MetalPlateDark')
        moldura(c.k, p, cor, 0.16 if p['tipo'] in ('portao', 'vao') else 0.1)


def folhas(o):
    metal = {'aco': 'metal', 'dupla': 'metal', 'selada': 'limpa', 'frio': 'metal'}
    for i, p in enumerate(o.portas):
        if p['tipo'] in ('azul', 'amarelo', 'vermelho'):
            spot('porta', p['x'], p['y'], p['z'], p.get('yaw', 0 if p['eixo'] == 'x' else 90), (p['larg'], p['alt'], 0), p['tipo'])
        elif p['tipo'] == 'selada' or p.get('folha'):
            spot('folha', p['x'], p['y'] + 0.012, p['z'], p.get('yaw', 0 if p['eixo'] == 'x' else 90), (p['larg'] - 0.06, p['alt'] - 0.05, 0), p.get('folha') or metal[p['tipo']])


def vidraca(c, p, seed=1):
    rng = random.Random(seed)
    k, v = c.k, c.v
    w, h = p['larg'], p['alt']
    with k.frame(p['x'], p['y'], p['z'], 0 if p['eixo'] == 'x' else 90):
        e = p['esp'] + 0.07
        cor = 'MetalPlateDark'
        for s in (-1, 1): k.box((s * (w / 2 + 0.02), h / 2, 0), (0.1, h - 0.06, e), cor, bevel=0.012)
        k.box((0, h + 0.02, 0), (w + 0.14, 0.1, e + 0.01), cor, bevel=0.012)
        k.box((0, -0.02, 0), (w + 0.2, 0.1, e + 0.08), cor, bevel=0.012)
        if p['tipo'] in ('balcao', 'guiche'): return
        n = max(1, round(w / 1.1))
        for i in range(1, n): k.box((-w / 2 + i * w / n, h / 2, 0), (0.05, h - 0.06, 0.07), cor)
        k.solid(k.m, [(x, y, z) for x in (-w / 2, w / 2) for y in (0, h) for z in (-0.04, 0.04)])
        v.push(k.m)
        for i in range(n):
            a, b = -w / 2 + i * w / n + 0.03, -w / 2 + (i + 1) * w / n - 0.03
            y0, y1 = 0.03, h - 0.03
            q = rng.random()
            if p.get('inteiro') or q < 0.5: v.face([(a, y0, 0), (b, y0, 0), (b, y1, 0), (a, y1, 0)], 'Glass', False, True)
            elif q < 0.85:
                m = (a + b) / 2
                v.face([(a, y0, 0), (b, y0, 0), (b, y0 + (y1 - y0) * rng.uniform(0.2, 0.5), 0), (m + 0.1, y0 + 0.12, 0), (m - 0.12, y0 + (y1 - y0) * 0.35, 0), (a, y1 * rng.uniform(0.5, 0.9), 0)], 'Glass', False, True)
                v.face([(a, y1, 0), (a + 0.2, y1, 0), (a, y1 - 0.35, 0)][::-1], 'Glass', False, True)
        v.stack.pop()


def poco(o):
    c = de('poco')
    k, g = c.k, c.g
    faixas = [(0.5, 'BasaltDark'), (3.9, 'Basalt'), (4.2, 'Hazard'), (8.4, 'StoneBlockDark'), (99, 'Concrete')]
    tubo_redondo(o, k, 0, 0, rp, s2, t0, faixas, [(180, s1, 2.5)] + [(a, s2, 2.5) for a in (0, 90, 180, 270)])
    boca_redonda(k, 0, 0, rp, 180, s1, 2.5, 7.2)
    for a in (0, 90, 180, 270): boca_redonda(k, 0, 0, rp, a, s2, 2.5, 7.2, 'ConcreteDark', 'StoneBlockDark', 'BasaltDark')
    k.face(list(anel(rp, s2)), 'BasaltDark')
    k.solid(k.m, [p for y in (s2 - 0.4, s2) for p in anel(rp + 0.3, y)])
    chao = tampa_redonda(k, 0, 0, rp, -7.2, 7.2, -7.2, 7.2, t0, 'MetalPlateDark')
    for i in range(24):
        a, b = chao[i], chao[(i + 1) % 24]
        q = [p * (7.2 / max(abs(p.x), abs(p.z))) if False else Vector((p.x, 0, p.z)) * (7.2 / max(abs(p.x), abs(p.z))) for p in (a, b)]
        pts = [(a.x, a.z), (b.x, b.z), (q[1].x, q[1].z), (q[0].x, q[0].z)]
        if abs(abs(q[0].x) - 7.2) < 1e-3 and abs(abs(q[1].z) - 7.2) < 1e-3 or abs(abs(q[0].z) - 7.2) < 1e-3 and abs(abs(q[1].x) - 7.2) < 1e-3: pts.append((math.copysign(7.2, a.x), math.copysign(7.2, a.z)))
        k.solid(k.m, [(x, y, z) for x, z in pts for y in (t0 - 0.35, t0)])
    for y in (t0 - 0.35, s1 + 3.2, s2 + 3.5):
        for i in range(24): setor(k, rp - 0.1, rp + 0.05, (i - 0.5) * 15, (i + 0.5) * 15, y, y + 0.22, 'MetalPlateDark', solido=False)
    r0 = 4.55
    helice(k, 0, 0, r0, rp - 0.03, -36, 157.5, t0, s1)
    for a in (-51, -43.5): setor(k, r0, rp - 0.03, a, a + 7.5, t0 - 0.28, t0, 'MetalPlate', lado='MetalPlateDark')
    beira = lambda a, r=r0 + 0.1: (math.sin(math.radians(a)) * r, t0, math.cos(math.radians(a)) * r)
    guarda_corpo(k, [beira(-50.2, 6.7), beira(-50.2), beira(-43.5), beira(-36.6)], 1.05, 'Hazard')
    for i in range(3): setor(k, r0, rp - 0.03, 157.5 + i * 15, 172.5 + i * 15, s1 - 0.28, s1, 'MetalPlate', lado='MetalPlateDark')
    guarda_corpo(k, [(math.sin(math.radians(a)) * (r0 + 0.1), s1, math.cos(math.radians(a)) * (r0 + 0.1)) for a in (157.5, 165, 172.5)], 1.05, 'Hazard')
    guarda_corpo(k, [(math.sin(math.radians(a)) * (r0 + 0.1), s1, math.cos(math.radians(a)) * (r0 + 0.1)) for a in (187.5, 195, 202.5)], 1.05, 'Hazard')
    helice(k, 0, 0, r0, rp - 0.03, 202.5, 340, s1, s2)
    rim = lambda a: (math.sin(math.radians(a)) * 6.85, t0, math.cos(math.radians(a)) * 6.85)
    guarda_corpo(k, [rim(104.8)] + [rim(a) for a in range(112, 252, 9)] + [rim(255.2)], 1.1, 'Hazard')
    guarda_corpo(k, [rim(284.8), rim(292), rim(300), rim(308.4)], 1.1, 'Hazard')
    guarda_corpo(k, [rim(325)] + [rim(a) for a in range(333, 435, 8)] + [rim(435.2)], 1.1, 'Hazard')
    for s in (-1, 1):
        for q in (-1, 1): viga(k, (-6.62, t0 - 0.24, q * 1.45), (6.62, t0 - 0.24, q * 1.45), 0.36, 0.2, 'HullRed', 0.05, 0.05) if s > 0 else None
    for i in range(13):
        x = -6.7 + (i + 0.5) * 13.4 / 13
        if abs(x) < 1.1: continue
        k.box((x, t0 - 0.018, 0), (13.4 / 13 - 0.02, 0.06, 3.1), 'MetalPlate' if i % 2 else 'SteelGrayDark')
    for q in (-1, 1): k.box((0, t0 - 0.018, q * 1.25), (2.05, 0.06, 0.6), 'SteelGrayDark')
    k.solid(k.m, [(x, y, z) for x in (-6.7, 6.7) for y in (t0 - 0.35, t0) for z in (-1.55, 1.55)])
    for q in (-1, 1): guarda_corpo(k, [(-6.45, t0 + 0.012, q * 1.44), (6.45, t0 + 0.012, q * 1.44)], 1.1, 'Hazard')
    k.tube((0, t0 - 0.3, 0), (0, t0 + 0.1, 0), 0.94, None, 24, 'HullRed')
    k.tube((0, t0 + 0.1, 0), (0, t0 + 0.19, 0), 0.74, 0.7, 24, 'MetalDark')
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        with k.frame(math.sin(a) * 0.36, t0 + 0.25, math.cos(a) * 0.36, math.degrees(a), 12): k.box((0, 0, 0), (0.3, 0.16, 0.34), 'MetalPlateDark', bevel=0.03)
    k.solid(k.m, [(math.sin(math.tau * i / 10) * 0.9, y, math.cos(math.tau * i / 10) * 0.9) for i in range(10) for y in (t0, t0 + 0.3)])
    return c


def torre(c):
    k, g = c.k, c.g
    marco = Kit('malha;marco_sonda')
    topo, base, alto = 1.35, 8.25, 38.0
    meia = lambda y: base + (topo - base) * (y - t0) / (alto - t0)
    niveis = [t0, 4.7, 9.0, 13.4, 17.6, 21.6, 25.4, 29.0, 32.3, 35.3, alto]
    for i, (a, b) in enumerate(zip(niveis, niveis[1:])):
        alvo = marco if i >= 3 else k
        cor = 'HullRed' if i % 2 else 'EyeWhite'
        esp = 0.34 - 0.014 * i
        p, q = meia(a), meia(b)
        cantos = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
        for sx, sz in cantos:
            alvo.hull([(sx * p + u, a + (0.12 if i == 0 else 0), sz * p + w) for u in (-esp / 2, esp / 2) for w in (-esp / 2, esp / 2)] + [(sx * q + u, b, sz * q + w) for u in (-esp / 2, esp / 2) for w in (-esp / 2, esp / 2)], cor, solid=i < 3)
        for j in range(4):
            (ax, az), (bx, bz) = cantos[j], cantos[(j + 1) % 4]
            e = 0.09
            alvo.tube((ax * q, b - 0.05, az * q), (bx * q, b - 0.05, bz * q), 0.085, None, 6, cor)
            if i == 0: continue
            alvo.tube((ax * p, a + 0.05, az * p), (bx * q, b - 0.1, bz * q), 0.05, None, 6, cor)
            alvo.tube((bx * p, a + 0.05, bz * p), (ax * q, b - 0.1, az * q), 0.05, None, 6, cor)
    for sx in (-1, 1):
        for sz in (-1, 1):
            k.box((sx * base, t0 + 0.09, sz * base), (0.8, 0.18, 0.8), 'MetalDark', bevel=0.02)
            for u in (-0.3, 0.3):
                for w in (-0.3, 0.3): k.tube((sx * base + u, t0 + 0.18, sz * base + w), (sx * base + u, t0 + 0.25, sz * base + w), 0.04, None, 6, 'MetalLight')
    marco.box((0, alto + 0.12, 0), (3.4, 0.24, 3.4), 'MetalPlateDark', bevel=0.03)
    guarda_corpo(marco, [(-1.6, alto + 0.24, -1.6), (1.6, alto + 0.24, -1.6), (1.6, alto + 0.24, 1.6), (-1.6, alto + 0.24, 1.6), (-1.6, alto + 0.24, -1.6)], 1.0, 'Hazard', colide=False)
    for s in (-0.55, 0.0, 0.55): marco.tube((s - 0.09, alto + 0.75, 0), (s + 0.09, alto + 0.75, 0), 0.5, None, 18, 'Rust')
    for s in (-0.85, 0.85): marco.box((s, alto + 0.55, 0), (0.12, 0.7, 0.9), 'MetalDark')
    marco.tube((-0.95, alto + 0.75, 0), (0.95, alto + 0.75, 0), 0.07, None, 8, 'MetalLight')
    luzes = Kit('brilho;marco_sonda')
    marco.tube((1.4, alto + 0.24, 1.4), (1.4, alto + 1.7, 1.4), 0.04, None, 6, 'MetalDark')
    luzes.blob((1.4, alto + 1.82, 1.4), 0.17, 'Red', 1)
    spot('luz', 1.4, alto + 2.2, 1.4, 60, (26, 3.0, 0.9), 'Red')
    y = 9.2
    for s in (-0.42, -0.14, 0.14, 0.42):
        for q in (-0.36, 0.36): k.tube((s, y + 0.7, q * 0.7), (s * 1.0, 13.3, q * 0.9), 0.016, None, 4, 'MetalDark', (False, False))
        for q in (-0.36, 0.36): marco.tube((s, 13.3, q * 0.9), (s, alto + 0.3, q * 1.25), 0.016, None, 4, 'MetalDark', (False, False))
    k.box((0, y + 0.25, 0), (1.3, 1.1, 0.75), 'Hazard', bevel=0.12)
    for i in range(3): k.box((0, y + 0.0 + i * 0.25, 0.385), (1.02, 0.09, 0.02), 'Black')
    k.tube((0, y - 0.3, 0), (0, y - 0.75, 0), 0.16, 0.12, 10, 'MetalDark')
    gancho = [(0.0, y - 0.7, 0), (0.0, y - 0.95, 0), (0.22, y - 1.15, 0), (0.24, y - 1.4, 0), (0.0, y - 1.58, 0), (-0.24, y - 1.42, 0), (-0.2, y - 1.22, 0)]
    k.path(gancho, [0.09, 0.1, 0.12, 0.12, 0.11, 0.08, 0.04], 8, 'Hazard')
    k.tube((0, y - 1.5, 0), (0, y - 2.5, 0), 0.24, 0.19, 12, 'HullRed')
    k.path([(0.0, y - 1.8, 0.2), (0.05, y - 1.6, 0.8), (0.3, y - 2.6, 1.6), (0.8, y - 4.6, 2.4), (2.6, y - 5.0, 4.4), (4.9, y - 3.5, 6.0)], 0.09, 8, 'Rubber')
    haste = [(y - 2.5, 0.075), (t0 + 2.2, 0.075), (t0 + 2.2, 0.12), (t0 + 1.8, 0.12), (t0 + 1.8, 0.085), (s2 + 2.3, 0.085)]
    k.rings([[(math.sin(math.tau * i / 10) * r, h, math.cos(math.tau * i / 10) * r) for i in range(10)] for h, r in haste], 'MetalLight', (False, False), True)
    for q in range(4): k.tube((0, t0 - 1.6 - q * 1.9, 0), (0, t0 - 1.95 - q * 1.9, 0), 0.125, None, 10, 'SteelGrayDark')
    k.solid(k.m, [(sx * 0.1, h, sz * 0.1) for sx in (-1, 1) for h in (s2, y) for sz in (-1, 1)])
    marco.bake(34)
    luzes.bake()


def cabeca(k, g):
    y = s2
    spot('gota', 0, y + 0.02, 0, 0, (4.2, 8.3, 30), 'poco.reto')
    k.tube((0, y, 0), (0, y + 0.3, 0), 1.35, 1.25, 16, 'ConcreteDark', solid=True)
    blocos = ((0.3, 0.45, 0.42, 'MetalPlateDark'), (0.75, 0.35, 0.62, 'HullRed'), (1.1, 0.5, 0.46, 'HullRed'), (1.6, 0.35, 0.62, 'HullRed'), (1.95, 0.45, 0.4, 'MetalPlateDark'))
    for b, h, r, cor in blocos:
        k.tube((0, y + b, 0), (0, y + b + h, 0), r, None, 14, cor)
        if r > 0.5:
            for i in range(10):
                a = math.tau * i / 10
                k.tube((math.sin(a) * (r - 0.08), y + b - 0.05, math.cos(a) * (r - 0.08)), (math.sin(a) * (r - 0.08), y + b + h + 0.05, math.cos(a) * (r - 0.08)), 0.035, None, 6, 'MetalLight')
    for s in (-1, 1):
        k.box((s * 0.85, y + 1.35, 0), (0.95, 0.34, 0.4), 'HullRed', bevel=0.05)
        k.tube((s * 1.3, y + 1.35, 0), (s * 1.62, y + 1.35, 0), 0.24, None, 12, 'MetalDark')
    cano(k, [(0, y + 0.93, 0.5), (0, y + 0.93, 1.6), (0.0, y + 0.18, 1.6), (0, y + 0.18, 2.5)], 0.08, 'Hazard')
    valvula(k, (0, y + 1.02, 1.15), 0.16)
    k.solid(k.m, [(math.sin(math.tau * i / 8) * 0.75, h, math.cos(math.tau * i / 8) * 0.75) for i in range(8) for h in (y + 0.3, y + 2.4)])
    k.solid(k.m, [(sx * 1.6, h, sz * 0.26) for sx in (-1, 1) for h in (y + 1.0, y + 1.7) for sz in (-1, 1)])


def aguas(o):
    def plano(nome, x0, x1, z0, z1, y):
        a = Kit('agua;%s.agua%d' % (nome, len(bpy.data.objects)))
        nx, nz = max(1, round((x1 - x0) / 6)), max(1, round((z1 - z0) / 6))
        for i in range(nx):
            for j in range(nz):
                xs, zs = (x0 + (x1 - x0) * i / nx, x0 + (x1 - x0) * (i + 1) / nx), (z0 + (z1 - z0) * j / nz, z0 + (z1 - z0) * (j + 1) / nz)
                a.face([(xs[0], y, zs[0]), (xs[0], y, zs[1]), (xs[1], y, zs[1]), (xs[1], y, zs[0])], 'Black')
        a.bake()
    plano('bombas', -38, -23.4, -14.4, 11.4, s2 - 0.2)
    plano('bombas', -38, -32, 11.4, 14.4, s2 - 0.2)
    plano('cisterna', 22.8, 38, 1.3, 14.4, s2 - 0.24)
    plano('cisterna', 22.8, 38, -14.4, -1.3, s2 - 0.24)
    plano('galerias', -20, 20, 11, 14.4, s2 + 0.04)
    plano('galerias', -20, 20, -14.4, -11, s2 + 0.04)
    for x0, x1 in ((-20, -7.2), (7.2, 20)): plano('galerias', x0, x1, -1.7, 1.7, s2 + 0.04)


def rotunda(o):
    c = de('vermelha')
    k, g = c.k, c.g
    y = s3
    lados = 24
    tubo_redondo(o, k, 0, 0, rv, y, y + 2.9, [(0.18, 'BasaltDark'), (1.3, 'RockMid'), (99, 'SteelGrayLight')], [(0, y, 2.5)])
    boca_redonda(k, 0, 0, rv, 0, y, 2.5, 6.9, 'BasaltDark', 'BasaltDark', 'BasaltDark')
    aneis = [anel(r, h, lados) for r, h in ((rv, y + 2.9), (6.0, y + 4.0), (5.0, y + 4.85), (3.6, y + 5.4), (2.0, y + 5.65), (0.62, y + 5.7))]
    cupula = Kit('malha;vermelha.cupula')
    cupula.rings(aneis, lambda i, s: ('SteelGrayLight', 'RockLight', 'RockMid', 'SlateRock', 'SlateDark')[i], (False, False), False, True, True)
    cupula.bake(34)
    shell(None, 'vermelha.cupula')
    k.solid(k.m, [p for h in (y + 5.75, y + 5.9) for p in anel(rv, h)])
    k.tube((0, y + 5.55, 0), (0, y + 5.95, 0), 0.72, None, 16, 'MetalDark', (True, False))
    for i in range(12):
        a = i * 30 + 15
        with k.frame(0, 0, 0, a):
            pts = [(rv + 0.02, y), (rv + 0.02, y + 2.95), (6.02, y + 4.05), (5.02, y + 4.9), (3.62, y + 5.45), (2.0, y + 5.7), (0.6, y + 5.75)]
            dentro = [(rv - 0.34, y), (rv - 0.34, y + 2.85), (5.74, y + 3.78), (4.82, y + 4.6), (3.5, y + 5.16), (1.96, y + 5.42), (0.6, y + 5.48)]
            for j in range(len(pts) - 1): k.hull([(sx * 0.13, h, r) for sx in (-1, 1) for r, h in (pts[j], pts[j + 1], dentro[j], dentro[j + 1])], 'TundraRock' if j < 3 else 'SlateDark')
            k.solid(k.m, [(sx * 0.13, h, r) for sx in (-1, 1) for r in (rv, rv - 0.34) for h in (y, y + 2.9)])
    r = 4.7
    for i in range(lados): setor(k, r, rv + 0.05, (i - 0.5) * 15, (i + 0.5) * 15, y - 0.45, y, 'SlateRock', lado='BasaltDark')
    for i in range(lados): setor(k, r - 0.1, r + 0.14, (i - 0.5) * 15, (i + 0.5) * 15, y + 0.001, y + 0.05, 'Brass', solido=False)
    ceu = Kit('ceu;vermelha.ceu')
    ceu.face(anel(r, y - 0.22), 'Glass')
    ceu.bake()
    k.solid(k.m, [p for h in (y - 0.6, y - 0.22) for p in anel(r + 0.2, h)])
    for i in range(6):
        a = math.tau * i / 6
        with k.frame(0, y - 0.2, 0, math.degrees(a)): k.box((0, 0, 2.7), (0.09, 0.05, 3.9), 'BrassDark')
    k.rings([[(math.sin(math.tau * i / 24) * q, h, math.cos(math.tau * i / 24) * q) for i in range(24)] for q, h in ((0.72, y - 0.215), (0.72, y - 0.17), (0.86, y - 0.17), (0.86, y - 0.215))], 'BrassDark', (False, False))
    for a0, a1 in ((14, 93), (107, 166), (194, 253), (267, 346)): guarda_corpo(k, [(math.sin(math.radians(a)) * (r + 0.02), y + 0.05, math.cos(math.radians(a)) * (r + 0.02)) for a in np.linspace(a0, a1, round((a1 - a0) / 11) + 1)], 1.0, 'Brass', 'BrassDark', rodape=False, pes=False)
    k.rings([[(math.sin(math.tau * i / 10) * q, h, math.cos(math.tau * i / 10) * q) for i in range(10)] for h, q in ((y + 5.6, 0.085), (y + 3.12, 0.085), (y + 3.12, 0.125), (y + 2.84, 0.125))], 'MetalLight', (False, True), True)
    ZM_ilha_fora.broca(k, 0, y + 2.06, 0, 24, 0.8, colide=False)
    for q in range(3): ZM_ilha_fora.placa_fina(k, (148.3, 211.7, 329.07)[q], r)
    with k.frame(0.36, y - 0.205, -0.3, 40, 24, 70):
        k.hull([(sx * a_, h, z_) for sx in (-1, 1) for a_, h, z_ in ((0.05, 0.0, -0.09), (0.06, 0.02, 0.06), (0.03, 0.09, -0.05), (0.035, 0.08, 0.05))], 'SteelGrayDark')
        for i in range(3): k.hull([(sx * 0.022, 0.05 + 0.02 * q, -0.06 + i * 0.055 + sz * 0.02) for sx in (-1, 1) for q in (0, 1) for sz in (-1, 1)] + [(0, 0.125, -0.06 + i * 0.055)], 'Brass')
    spot('luz', 0, y - 1.5, 0, 3, (11.5, 5.4, 0.3), 'Frost')
    spot('gota', 0, y - 0.21, 0, 0, (4.4, 5.75, 62), 'vermelha.cupula')
    spot('raios', 0, y - 0.2, 0, 0, (4.6, 5.5, 0.3), 'vermelha')
    return c


def covas_do_poco():
    for x0, x1, z0, z1, y in ((-20, 26, -25.5, -9, s1), (-20, -9, -34.5, -25.5, s1), (-20, 32, -9, 17.5, s1), (12.3, 16.1, 17, 28.6, s1), (-38, 38, -14.4, 14.4, s2 - 0.7), (-12, 10.5, -22.5, -14, s2), (-13, 2, 14, 30.5, s2), (-7, 7, -7, 9.2, -15.7), (-9, 17.8, 9, 23.2, s3), (-21, -4, -9, 13.5, -15.7)): cova(x0, x1, z0, z1, y)
    for x1, y in ((36.5, s1 - 0.12), (40.6, -3.3), (44, -2.35), (47, -1.45), (49.5, -0.7), (51, -0.35)): covas.append(((30 + x1) / 2, -1.5, (x1 - 30) / 2, 5.8, y, 0.0, 0.4))


def escadas(o):
    c = de('escada_n')
    k = c.k
    escada_dobrada(k, 14.2, 22.0, 0, s1, t0, 1.75, 0.3, patamar=0)
    escada_dobrada(k, 14.2, 22.0, 0, t0, t1, 1.75, 0.3, patamar=0)
    guarda_corpo(k, [(12.36, t1, 21.94), (14.0, t1, 21.94)], 1.0, 'Hazard')
    c = de('escada_f')
    escada_dobrada(c.k, 15.9, 16.3, 0, s3, s2, 1.75, 0.3, patamar=0, lado=-1)
    guarda_corpo(c.k, [(16.1, s2, 16.24), (17.74, s2, 16.24)], 1.0, 'Hazard')
    k = de('sonda').k
    lance(k, 10.95, -6.5, 0, t0, t1, 1.3, 'metal', cor='MetalPlate', cor2='MetalPlateDark')
    guarda_corpo(k, [(11.86, t1, 11.88), (11.86, t1, 1.44), (10.26, t1, 1.44), (10.26, t1, -0.02)], 1.05)
    guarda_corpo(k, [(11.65, t1, -0.12), (11.86, t1, -0.12), (11.86, t1, -9.86), (-11.86, t1, -9.86), (-11.86, t1, 11.88)], 1.05)
    for z in np.arange(-10.5, 11.6, 3.6):
        for s in (-1, 1):
            k.hull([(s * (13.96 if q else 11.95), y, z + w * 0.06) for q, y in ((0, t1 - 0.12), (0, t1 - 0.24), (1, t1 - 0.12), (1, t1 - 1.2)) for w in (-1, 1)], 'MetalPlateDark')
    for x in np.arange(-10.8, 10.9, 3.6): k.hull([(x + w * 0.06, y, -11.96 if q else -9.95) for q, y in ((0, t1 - 0.12), (0, t1 - 0.24), (1, t1 - 0.12), (1, t1 - 1.2)) for w in (-1, 1)], 'MetalPlateDark')
    k = de('hastes').k
    lance(k, 6.0 + 23 * 0.28, -16.2, -90, t0, t1, 1.5, 'metal', cor='MetalPlate', cor2='MetalPlateDark')
    guarda_corpo(k, [(-4.0, t1, -17.14), (5.96, t1, -17.14)], 1.05)
    guarda_corpo(k, [(5.96, t1, -15.26), (5.96, t1, -15.42)], 1.05)
    for x in (-3.4, 2.9, 5.6): k.tube((x, t0, -17.0), (x, t1 - 0.12, -17.0), 0.07, None, 8, 'Hazard', solid=True)
    k = de('lama').k
    lance(k, -21.2, -17.2 - 23 * 0.28, 0, t0, t1, 1.5, 'metal', cor='MetalPlate', cor2='MetalPlateDark')
    guarda_corpo(k, [(-4.5, t1, -17.14), (-20.36, t1, -17.14)], 1.05)
    for x in (-5.4, -8.3, -11.3, -14.9, -20.3): k.tube((x, t0, -17.0), (x, t1 - 0.12, -17.0), 0.07, None, 8, 'Hazard', solid=True)
    k = de('bombas').k
    lance(k, -22.4 - 23 * 0.28, 13.4, 90, s2, s1, 1.5, 'metal', cor='MetalPlate', cor2='MetalPlateDark')
    guarda_corpo(k, [(-20.36, s1, -1.44), (-22.34, s1, -1.44), (-22.34, s1, 12.55)], 1.05)
    for z in (0.6, 5.2, 9.8): k.hull([(-20.32 if q else -22.36, y, z + w * 0.06) for q, y in ((0, s1 - 0.12), (0, s1 - 0.24), (1, s1 - 0.12), (1, s1 - 1.1)) for w in (-1, 1)], 'MetalPlateDark')
    guarda_corpo(k, [(-23.34, s2, -14.3), (-23.34, s2, -10.5)], 1.0)
    guarda_corpo(k, [(-23.34, s2, -7.3), (-23.34, s2, -2.1)], 1.0)
    guarda_corpo(k, [(-23.34, s2, 2.1), (-23.34, s2, 11.46), (-29.2, s2, 11.46)], 1.0)
    k = de('cisterna').k
    for a, b in ((-14.3, -9.5), (-6.9, -1.36), (1.36, 6.9), (9.5, 14.3)): guarda_corpo(k, [(22.74, s2, a), (22.74, s2, b)], 1.0)
    for q in (-1, 1):
        guarda_corpo(k, [(22.9, s2, q * 1.24), (34.5, s2, q * 1.24)], 1.0)
        guarda_corpo(k, [(37.3, s2, q * 1.24), (37.94, s2, q * 1.24)], 1.0)
    k = de('saguao').k
    guarda_corpo(k, [(-4.64, t1, 20.25), (4.64, t1, 20.25)], 1.05, 'Brass', 'BrassDark')
    k = de('rampa').k
    x0, x1 = 32.4, 48.6
    k.rings([[(x, y, z) for x, y in ((x0, s1), (x1, 0.1), (x1, s1))] for z in (-3.999, 0.999)], 'Concrete')
    k.solid(k.m, [(x, y, z) for x, y in ((x0, s1), (x1, 0.1), (x0, s1 - 0.4), (x1, -0.4)) for z in (-4, 1)])
    incl = math.degrees(math.atan2(0.1 - s1, x1 - x0))
    for i in range(1, 30):
        x = x0 + (x1 - x0) * i / 30
        with k.frame(x, s1 + (0.1 - s1) * i / 30, -1.5, 90, -incl): k.box((0, 0.012, 0), (4.6, 0.024, 0.07), 'ConcreteDark')


def velha(o):
    c = de('rocha')
    k = Kit('rocha;rocha.tunel')
    rng = random.Random(8)
    pts = [Vector(p) for p in rocha]
    linha = []
    for a, b in zip(pts, pts[1:]):
        n = max(1, round((b - a).length / 1.3))
        linha += [a + (b - a) * i / n for i in range(n)]
    linha.append(pts[-1])
    for _ in range(2): linha = [linha[0], linha[1]] + [linha[i - 1] * 0.25 + linha[i] * 0.5 + linha[i + 1] * 0.25 for i in range(2, len(linha) - 2)] + linha[-2:]
    forma = [(-1.0, 0.0), (-0.45, 0.0), (0.0, 0.0), (0.45, 0.0), (1.0, 0.0), (1.12, 0.32), (1.1, 0.62), (0.86, 0.88), (0.42, 1.0), (0.0, 1.03), (-0.42, 1.0), (-0.86, 0.88), (-1.1, 0.62), (-1.12, 0.32)]
    reta = [(-1.0, 0.0), (-0.45, 0.0), (0.0, 0.0), (0.45, 0.0), (1.0, 0.0), (1.0, 0.35), (1.0, 0.7), (1.0, 1.0), (0.42, 1.0), (0.0, 1.0), (-0.42, 1.0), (-1.0, 1.0), (-1.0, 0.7), (-1.0, 0.35)]
    aneis = []
    for i, p in enumerate(linha):
        ponta = i in (0, len(linha) - 1)
        d = Vector((1, 0, 0)) if ponta else (linha[i + 1] - linha[i - 1])
        if ponta: d = Vector((-1, 0, 0))
        d.y = 0
        d.normalize()
        lado = Vector((d.z, 0, -d.x))
        larg, alto = (1.0, 2.6) if ponta else (rng.uniform(1.15, 1.5), rng.uniform(2.6, 3.0))
        anel_ = []
        for j, (u, h) in enumerate(reta if ponta else forma):
            q = p + lado * u * larg + Vector((0, h * alto, 0))
            if not ponta:
                f = 0.05 if j in (1, 2, 3) else 0.16
                q += Vector((rng.uniform(-f, f), rng.uniform(-f, f) * (0.4 if j < 5 else 1), rng.uniform(-f, f)))
            anel_.append(tuple(q))
        aneis.append(anel_)
    for i in range(len(aneis) - 1):
        for j in range(14):
            a, b, cc, d = aneis[i][j], aneis[i][(j + 1) % 14], aneis[i + 1][(j + 1) % 14], aneis[i + 1][j]
            piso = j < 4
            for tri in ((a, b, cc), (a, cc, d)):
                c0 = (Vector(tri[0]) + Vector(tri[1]) + Vector(tri[2])) / 3
                mancha = onda(c0.x, c0.y, c0.z, 0.3, 3)
                f = k.face(tri, ('Mud' if mancha < 0.12 else 'BasaltDark') if piso else 'BasaltDark' if c0.y < linha[i].y + 0.55 + 0.5 * mancha else 'BasaltLight' if mancha > 0.2 else 'Basalt', True)
                f.normal_update()
                meio = (linha[i] + linha[i + 1]) / 2 + Vector((0, 1.3, 0))
                if f.normal.dot(meio - f.calc_center_median()) < 0: f.normal_flip()
    k.bake(180)
    shell(None, 'rocha.tunel')
    for i in range(3, len(linha) - 3, 4):
        p, d = linha[i], (linha[i + 1] - linha[i - 1]).normalized()
        with c.k.frame(p.x, p.y - 0.05, p.z, math.degrees(math.atan2(d.x, d.z))):
            for s in (-1, 1): c.k.box((s * 0.98, 1.2, 0), (0.17, 2.5, 0.17), 'WoodDark', (0, 0, s * 2.5), 0.02, solid=True)
            c.k.box((0, 2.42, 0), (2.3, 0.2, 0.2), 'WoodDark', (0, 0, rng.uniform(-2, 2)), 0.02)
    lampada(c.k, c.g, linha[7].x, linha[7].y + 2.45, linha[7].z, 0, 'Fire', 7, 1.8, 0.4, 5, 'gaiola')
    lampada(c.k, c.g, linha[18].x, linha[18].y + 2.45, linha[18].z, 0, 'Fire', 7, 1.8, 0.7, 6, 'gaiola')


def galerias(o):
    for nome, eixo, a, b, x0, x1 in (('gal_n', 'z', -20, 20, 11, 14.4), ('gal_s', 'z', -20, 20, -14.4, -11), ('gal_o', 'z', -20, -7.4, -1.7, 1.7), ('gal_l', 'z', 7.4, 20, -1.7, 1.7)):
        k = de(nome).k
        portas = [(p['x'], p['larg'] / 2 + 0.45) for p in o.portas if p['eixo'] == 'x' and x0 - 0.4 < p['z'] < x1 + 0.4 and abs(p['y'] - s2) < 0.1]
        if nome in ('gal_n', 'gal_s'): portas.append((0.0, 1.95))
        n = max(2, round((b - a) / 3.3))
        for i in range(n + 1):
            t = a + 0.35 + (b - a - 0.7) * i / n
            if any(abs(t - c) < w for c, w in portas): continue
            costela(k, x0, x1, t, s2, -5.2, 'z', 0.42, 0.16, 0.75, 'StoneBlockDark' if i % 2 else 'BasaltLight')


def lampadas(o):
    def l(sala, x, y, z, yaw=0, cor='Flash', alcance=9, forca=2.0, pisca=0.12, ritmo=1.4, tipo='calha', acesa=True):
        ZM_ilha_fora.lustres.append((sala, x, z))
        lampada(de(sala).k, de(sala).g, x, y, z, yaw, cor, alcance, forca, pisca, ritmo, tipo, acesa)
    l('saguao', 0, 7.6, 27, 90, alcance=13, forca=2.6)
    l('seguranca', 8.6, 3.7, 28.5, 0, 'CoreBlue', 7, 1.6, 0.3)
    l('administracao', 8.6, 3.7, 22.8, 0, pisca=0.75, ritmo=6, alcance=7)
    l('chuveiros', -5.7, 3.7, 14.8, 0, 'Frost', 7, 1.7, 0.7, 6)
    l('escada_n', 14.2, 7.6, 24.6, 90, alcance=8)
    l('escada_n', 14.2, -1.2, 16, 90, 'Fire', 8, 1.8, tipo='gaiola')
    l('treinamento', 19.2, 3.7, 26, 90, alcance=9)
    l('corr_n', -14, 3.7, 18.85, 0, alcance=11)
    l('corr_n', 9, 3.7, 18.85, 0, alcance=11)
    l('cozinha', -19.4, 3.7, 24.4, 0, 'Frost', 8, 1.8, 0.3)
    l('camara_fria', -23.1, 3.2, 29.4, 90, 'GhostBlue', 6, 1.8, 0.1)
    l('refeitorio', -11.1, 3.7, 26, 90, alcance=11, forca=2.2)
    l('vestiario', -11.3, 3.7, 14.8, 0, alcance=7, pisca=0.5)
    l('eclusa', 0, 3.7, 14.8, 0, 'Fire', 8, 2.0, tipo='gaiola')
    l('ferramentaria', 8.5, 3.7, 14.8, 0, alcance=8)
    l('corr_o', -15.6, 3.7, -5, 90, alcance=10)
    l('corr_l', 15.6, 3.7, 8, 90, alcance=10)
    l('corr_s', 0, 3.7, -13.6, 0, 'Fire', 10, 2.0, tipo='gaiola')
    l('enfermaria', -20.6, 3.7, 11.4, 90, 'Frost', 9, 2.0)
    l('enfermaria', -26.6, 3.7, 11.4, 90, 'Frost', 9, 2.0, 0.8, 7)
    l('cirurgia', -34, 3.7, 12.8, 0, 'Frost', 8, 2.2)
    l('limpo_a', -20.5, 3.4, 2.8, 0, 'CoreBlue', 7, 2.2, 0.02)
    l('lavanderia', -23.6, 3.7, -2.8, 0, alcance=9, pisca=0.6, ritmo=5)
    l('necroterio', -34, 3.7, -8.6, 90, 'Frost', 9, 1.8, 0.4)
    l('almoxarifado', -23.6, 3.7, -10.2, 0, 'Fire', 8, 1.8, tipo='gaiola')
    l('lama', -12.6, 7.8, -24.6, 0, 'Flash', 15, 2.6, tipo='sino')
    l('hastes', 3, 7.8, -20.4, 0, 'Flash', 15, 2.6, tipo='sino')
    l('hastes', 15, 7.8, -28.2, 0, 'Flash', 15, 2.6, 0.5, tipo='sino')
    l('oficina', 26, 6.6, 11.6, 0, 'Flash', 16, 2.9, tipo='sino')
    l('forca', 24.1, 6.6, -1.4, 0, 'Flash', 13, 2.4, tipo='sino')
    l('forca', 33.6, 6.6, -9, 0, 'Red', 13, 2.6, 0.5, 2, tipo='sino')
    for x, z in ((-11.6, 9), (11.6, -7)): l('sonda', x, 13.0, z, 0, 'Flash', 18, 3.0, tipo='sino')
    l('corr_1', -3, 7.6, 18.85, 0, alcance=12)
    l('convivio', -20.8, 7.6, 26, 90, 'Fire', 10, 2.0)
    l('dorm_b', -7.8, 7.6, 26, 90, alcance=8, pisca=0.6)
    l('gerencia', 8.6, 7.6, 25, 90, alcance=9)
    l('radio', 19.2, 7.6, 25, 90, 'ToxicLight', 8, 1.8)
    l('controle', -6, 7.6, 14.8, 0, 'CoreBlue', 9, 2.0)
    l('controle', 6, 7.6, 14.8, 0, 'CoreBlue', 9, 2.0, 0.7, 6)
    l('corr1_s', -8, -1.2, -10.3, 0, alcance=10)
    l('corr1_s', 10, -1.2, -10.3, 0, 'Fire', 10, 2.0, tipo='gaiola')
    l('arquivo', -15, -0.9, -17.8, 90, 'Fire', 9, 1.8, tipo='sino')
    l('arquivo', -7, -0.9, -21, 90, 'Fire', 9, 1.8, 0.75, 6, tipo='sino')
    l('laboratorio', 4, -1.0, -17, 0, 'Frost', 10, 2.2)
    l('mapas', 15.6, -1.0, -17, 0, 'Fire', 9, 2.0, tipo='sino')
    l('limpo_b', 23.2, -1.2, -15, 0, 'CoreBlue', 7, 2.2, 0.02)
    l('doca', 24, -0.9, 6, 0, 'Flash', 12, 2.2)
    l('doca', 24, -0.9, -4, 0, 'Fire', 12, 2.2, 0.3, tipo='gaiola')
    l('ventilacao', -11, -0.9, 0, 90, 'Fire', 11, 2.2, tipo='gaiola')
    l('corr1_n', -4, -1.2, 10.3, 0, 'Red', 10, 2.0, 0.4, 2, tipo='gaiola')
    l('eletrica', 0, -1.0, 14.7, 0, 'Electric', 8, 2.0, 0.5, 4)
    for sala, x, z in (('gal_o', -13.6, 0), ('gal_l', 13.6, 0), ('gal_n', -9.5, 12.7), ('gal_n', 9.6, 12.7), ('gal_s', -13, -12.7), ('gal_s', 9.4, -12.7)): l(sala, x, -5.2, z, 0, 'Red' if x < -12 else 'Fire', 12, 2.6, 0.35, 3, tipo='gaiola')
    l('bombas', -28, -1.0, -6, 0, 'Flash', 18, 3.4, tipo='sino')
    l('bombas', -29, -1.0, 3, 0, 'Flash', 18, 3.2, 0.7, 6, tipo='sino')
    l('cisterna', 28, -5.4, 0, 0, 'GhostBlue', 16, 3.2, 0.15, tipo='gaiola')
    l('cisterna', 32.8, -5.4, -8, 0, 'ToxicLight', 13, 2.8, 0.4, tipo='gaiola')
    l('valvulas', -7, -5.2, -18, 0, 'Red', 8, 2.0, 0.4, 2, tipo='gaiola')
    l('mergulho', 4.4, -5.2, -18.6, 0, 'GhostBlue', 10, 2.0)
    l('noite', -7.5, -5.2, 17.6, 0, 'Fire', 8, 1.8, 0.3, tipo='sino')
    l('escada_f', 15.9, -5.2, 19, 90, 'Red', 10, 2.0, 0.3, 2, tipo='gaiola')
    l('camera', 9, -11.4, 13.4, 0, 'CoreBlue', 9, 2.0, 0.3)
    l('limpo_c', 7.6, -11.8, 20.4, 0, 'CoreBlue', 7, 2.2, 0.02)
    l('antecamara', 0, -11.4, 12.4, 0, 'Red', 9, 2.2, 0.2, 1.2, tipo='gaiola')


def monta_tudo(o):
    molduras(o)
    folhas(o)
    for i, j in enumerate(o.janelas): vidraca(de(j['grupo']), j, i + 3)
    c = poco(o)
    torre(c)
    cabeca(c.k, c.g)
    rotunda(o)
    aguas(o)
    escadas(o)
    velha(o)
    galerias(o)
    lampadas(o)
    for x, b in ((39.4, Kit('malha;rampa_b.seta_a')), (41.4, Kit('malha;rampa_b.seta_b')), (44.2, Kit('malha;rampa_c.seta'))):
        y = s1 + (0.1 - s1) * (x - 32.4) / 16.2
        for s in (-1, 1):
            with b.frame(x, y + 0.6, -1.5 + s * 2.49, 0 if s < 0 else 180): b.rings([[(q * s * -1, h, d) for q, h in ((-0.32, 0.2), (0.0, 0.2), (0.32, 0.0), (0.0, -0.2), (-0.32, -0.2), (0.0, 0.0))] for d in (0.0, 0.02)], 'Hazard')
        b.bake()
    ZM_ilha_salas.salas(o, de)
    ZM_ilha_fora.tudo(o, de)


def areas(o):
    por = {}
    for op in o.ops:
        if op.tipo == ar and op.grupo: por.setdefault(setor_de[op.grupo], []).append(op.caixa)
    por['poco'] = [(-7.4, 7.4, s2, t0, -7.4, 7.4)]
    por['vermelha'].append((-7, 7, -15.5, -9.3, -7, 7))
    por['rampa'] = [(32, 38.3, s1, -0.35, -4, 1)]
    por['rampa_b'] = [(38.3, 43.3, -1.7, 0.1, -4, 1)]
    por['rampa_c'] = [(43.3, 46.0, -0.7, 0.1, -4, 1)]
    por['rocha'] = [(-20, -4.3, s3 - 0.3, s2 + 2.8, -8.6, 14)]
    aberto = {'saguao', 'sonda', 'poco', 'rampa', 'rampa_b', 'rampa_c', 'hastes', 'servico', 'oficina'}
    for nome, cs in por.items():
        a, b, c, d, e, f = (min(q[0] for q in cs), max(q[1] for q in cs), min(q[2] for q in cs), max(q[3] for q in cs), min(q[4] for q in cs), max(q[5] for q in cs))
        spot('area', (a + b) / 2, c, (e + f) / 2, 0, (b - a, d - c, f - e), nome + ('*' if nome in aberto else ''))
    print('AREAS', len(por))


def vistas_das_salas(o):
    vagas = Vagas()
    olhares.clear()
    for nome, sl in o.salas.items():
        a, b, c, d, e, f = sl['caixa']
        if nome in ('umbral', 'estacao', 'rampa'): continue
        y = t0 if nome == 'escada_n' else c
        livres = [(x, z) for x in np.arange(a + 0.6, b - 0.55, 0.4) for z in np.arange(e + 0.6, f - 0.55, 0.4) if all(vagas.livre(x, y + h, z, 0.34) for h in (0.75, 1.2, 1.65))]
        if not livres: continue
        canto = lambda px, pz: min(livres, key=lambda q: abs(q[0] - px) + abs(q[1] - pz))
        melhor = max(((canto(a, e), canto(b, f)), (canto(a, f), canto(b, e))), key=lambda q: math.dist(*q))
        olhares[nome] = [(x, y + 1.65, z) for x, z in melhor]
        for (x, z), (u, v) in (melhor, melhor[::-1]): spot('vista', x, y + 1.65, z, math.degrees(math.atan2(u - x, v - z)), (0, 0, 0), nome)


def faz(exporta=True):
    comeca('ilha')
    kits.clear()
    Kit.pecas.clear()
    t = time.time()
    o = volumes()
    o.monta()
    o.sobrepostas()
    cascas(o)
    monta_tudo(o)
    covas_do_poco()
    areas(o)
    o.colisores()
    spot('sombra', 0, -8.7, 0, 0, (84, 17, 84))
    for x0, x1, z0, z1, y0, y1 in ((-38, -14.2, -14.4, 17.6, -4, 8), (-26, 22.4, 11.2, 20.9, -4, 3.55), (-26, 22.4, 20.2, 32.4, -4, 2.95), (-22.4, 22.4, -32.4, -12.2, -4, 3.3), (13.6, 38.4, -12.6, 17.8, -4, 3.3), (-26, 22.4, 11.6, 32.4, 3.9, 7.4)): spot('sombra', (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2, 0, (x1 - x0, y1 - y0, z1 - z0))
    spot('nucleo', 0, s2, 0, 0)
    for nome, x, y, z, raio, volume in (('WellSkyWind', 0, -14.6, 0, 9, 0.9), ('WellDeep', 0, -4.5, 0, 24, 0.8), ('BlackWaterHall', 29, -8.2, 0, 20, 0.7), ('BlackWaterHall', 0, -7.4, 12.7, 16, 0.45), ('BlackWaterHall', 0, -7.4, -12.7, 16, 0.45), ('PumpHall', -28.6, -7, -3, 22, 0.7), ('DerrickGroan', 0, 12.4, 0, 38, 0.8)): spot('som', x, y, z, 0, (raio, volume, 0), nome)
    for x, z, yaw, w, nome in ((0, 32.6, 0, 3.4, 'frente'), (-38.6, 3.0, 270, 3.8, 'ambulancia'), (12.0, -32.8, 180, 5.0, 'hastes'), (38.6, 10.8, 90, 4.4, 'oficina'), (49.0, -1.5, 90, 4.8, 'rampa')): spot('entrada', x, 0.1, z, yaw, (w, 0, 0), nome)
    vistas_das_salas(o)
    for nome in ('limpo_a', 'limpo_b', 'limpo_c'):
        a, b, c, d, e, f = o.salas[nome]['caixa']
        spot('limpo', (a + b) / 2, c, (e + f) / 2, 0, (b - a, d - c, f - e), o.salas[nome]['titulo'])
    for nome, cor in (('azul', 'azul'), ('amarelo', 'amarelo')):
        a, b, c, d, e, f = o.salas[nome]['caixa']
        spot('segredo', (a + b) / 2, c, (e + f) / 2, 0, (b - a, d - c, f - e), cor)
    spot('segredo', 0, s3 - 0.4, 1.2, 0, (13.0, 6.0, 15.4), 'vermelho')
    for c in kits.values(): assa(c.k, c.g, c.v, c.m, c.mg, c.mv, c.mc)
    fecha('ilha', 'Perfuração Marulho', 3, raio=56, exporta=exporta)
    print('TRIANGULOS %d SOLIDOS %d' % (sum(len(p.vertices) - 2 for ob in bpy.context.scene.objects if ob.type == 'MESH' and not ob.name.startswith('solido') for p in ob.data.polygons), len(Kit.solids)))
    print('TEMPO %.1f' % (time.time() - t))
    return o


def fotografa(vistas, nome='marulho', size=(900, 520), sol=2.4, forca=0.35, luzes=1.0):
    studio((0.44, 0.5, 0.44), forca, sol)
    for m in bpy.data.materials: m.use_backface_culling = True
    for e in [e for e in bpy.context.scene.objects if e.type == 'EMPTY' and e.name.startswith('luz;')]:
        f = e.name.split(';')
        d = bpy.data.lights.new('p', 'POINT')
        d.energy = float(f[4]) * float(f[3]) * 9 * luzes
        d.color = tuple(linear(c) for c in palette[f[1]])
        d.shadow_soft_size = 0.12
        d.use_custom_distance = True
        d.cutoff_distance = float(f[3]) * 1.3
        l = bpy.data.objects.new('p', d)
        l.location = e.location
        bpy.context.scene.collection.objects.link(l)
    pontos = [l for l in bpy.context.scene.objects if l.type == 'LIGHT' and l.data.type == 'POINT']
    caixas = []
    for ob in bpy.context.scene.objects:
        if ob.type != 'MESH': continue
        q = [ob.matrix_world @ Vector(c) for c in ob.bound_box]
        caixas.append((ob, [min(p[i] for p in q) for i in range(3)], [max(p[i] for p in q) for i in range(3)], ob.hide_render))
    for tag, eye, look, lens in vistas:
        olho = flip @ Vector(eye)
        for l in pontos: l.hide_render = (l.location - olho).length > 17
        for ob, lo, hi, antes in caixas: ob.hide_render = antes or math.sqrt(sum(max(lo[i] - olho[i], 0, olho[i] - hi[i]) ** 2 for i in range(3))) > (26 if nome == 'sala' else 400)
        photo(nome + '_' + tag, eye, look, lens, size)


vistas = {
    'pv1': ((-52.5, 2.2, 15.5), (-48.9, 1.2, 10.6), 24), 'pv2': ((-14.5, 2.4, 49), (-20.8, 1.2, 43.9), 24), 'pv3': ((27, 2.4, -48.5), (22.4, 1.2, -42), 24), 'pv4': ((14, 2.0, 46.5), (17.5, 1.0, 39.6), 22), 'pv5': ((-4.8, 1.9, 46.5), (-8.6, 1.2, 41.6), 24),
    'pn': ((3, 1.8, 55), (-1, 3, 34), 15), 'pn2': ((-30, 14, 62), (0, 0, 40), 24), 'pn3': ((24, 1.8, 48), (-2, 1.5, 40), 16), 'po': ((-55, 1.8, 3), (-38, 2, 4), 15), 'ps': ((12, 1.8, -54), (13, 2.5, -32), 15), 'ps2': ((34, 12, -58), (14, 0, -42), 24), 'pl': ((55, 1.8, 12), (38, 2, 10), 15), 'pl2': ((66, 14, 24), (49, 0, 6), 24),
    'topo': ((-6.4, 1.85, 6.6), (-1.5, -1.2, 5.2), 14), 'viga': ((4.4, 0.2, 3.6), (5.0, -2.2, -1.5), 14), 'cruza': ((12.0, 1.85, 18.85), (18.5, 1.4, 18.6), 14),
    'fora': ((52, 30, 62), (0, 5, 0), 26), 'fora2': ((-60, 26, -50), (0, 5, 0), 26), 'frente': ((8, 1.8, 50), (0, 6, 20), 20),
    'cat': ((-13, 6.1, -11), (8, 1, 6), 15), 'escada': ((13, 1.8, 20.8), (14.6, 1.0, 28), 14), 'rampa': ((47.5, 1.4, -1.5), (30, -4, -1.5), 18), 'doca': ((17, -2.7, 10), (31, -3.4, -6), 15), 'rocha': ((-8, -13.5, 12.2), (-14, -12.6, 9.6), 16), 'rocha2': ((-15.6, -11.7, 1.6), (-14.4, -10.9, -4.0), 16), 'hastes': ((-3, 6.1, -16), (12, 1, -28), 15), 'escadaf': ((14.6, -6.9, 15), (16, -11, 22), 14),
    'saguao': ((0, 1.8, 30.8), (0, 2.4, 20), 16), 'sonda': ((-12, 1.9, 11), (4, 2.5, -4), 15), 'sonda2': ((9, 6.1, -11), (-3, -1, 3), 15),
    'poco': ((5.6, 1.4, 1.0), (-2, -8, -1), 14), 'poco2': ((0.5, -2.7, -5.9), (-1, -6, 6), 14), 'fundo': ((3.4, -7.0, 3.6), (-2, -5.0, -3), 14),
    'vermelha': ((0.2, -13.5, 6.0), (0, -14.4, -2), 14), 'vermelha2': ((-4.8, -13.4, -2.4), (3, -13.6, 2), 14), 'bombas': ((-21.5, -6.6, 12), (-34, -6, -6), 15),
    'cisterna': ((21.5, -7, 12), (34, -8, -8), 15), 'galeria': ((-18, -7.0, 12.7), (10, -7.2, 12.7), 18), 'arquivo': ((-4, -2.8, -12.8), (-18, -3.4, -24), 15), 'corredor': ((-16, 1.8, 18.8), (12, 1.8, 18.8), 18)}

if __name__ == '__main__':
    pede = args()
    o = faz('exporta' in pede)
    o.planta(os.path.join(shots, 'planta.json'), [t1, t0, s1, s2, s3])
    escolhidas = [v for v in pede if v in vistas] or (list(vistas) if 'fotos' in pede else [])
    if escolhidas: fotografa([(v, *vistas[v]) for v in escolhidas])
    quais = [q for q in pede if q.startswith('@')]
    if quais:
        pedidos = []
        for nome, sl in o.salas.items():
            if not any(q == '@tudo' or q[1:] == setor_de[nome] or q[1:] == nome for q in quais): continue
            a, b, c, d, e, f = sl['caixa']
            pontos = olhares.get(nome, [])
            for i, (x, h, z) in enumerate(pontos):
                u, _, v = pontos[1 - i]
                pedidos.append(('%s_%d' % (nome, i), (x, h, z), (x + (u - x) * 0.6, h - 0.3 - 0.03 * math.dist((x, z), (u, v)), z + (v - z) * 0.6), 15 if min(b - a, f - e) > 3 else 18))
        fotografa(pedidos, 'sala', (640, 384))
    if 'pecas' in pede:
        print('POUPADOS', sorted(poupados.items(), key=lambda q: -q[1][0])[:20])
        soma = {}
        for f in Kit.pecas:
            q = soma.setdefault(f.nome, [0, 0])
            q[0] += 1
            q[1] += f.molde.triangulos
        massa_ = {}
        for f in Kit.pecas: massa_[f.nome] = massa_.get(f.nome, 0) + len(f.molde.solidos)
        print('SOLIDOS DE PECA', sum(massa_.values()), sorted(massa_.items(), key=lambda q: -q[1])[:24])
        for n, q in sorted(soma.items(), key=lambda q: -q[1][1]): print('%6d %4d x %s' % (q[1], q[0], n))
    if 'cabeca' in pede:
        from mathutils.bvhtree import BVHTree
        verts, faces = [], []
        for s in Kit.solids:
            m = bmesh.new()
            vs = [m.verts.new(Vector(p)) for p in s]
            bmesh.ops.convex_hull(m, input=vs)
            m.verts.index_update()
            base = len(verts)
            verts += [v.co.copy() for v in m.verts]
            faces += [[base + v.index for v in f.verts] for f in m.faces]
            m.free()
        for ob in bpy.context.scene.objects:
            if ob.type != 'MESH' or ob.name.startswith('solido'): continue
            base = len(verts)
            verts += [flip.inverted() @ (ob.matrix_world @ v.co) for v in ob.data.vertices]
            faces += [[base + i for i in p.vertices] for p in ob.data.polygons]
        arvore = BVHTree.FromPolygons(verts, faces)
        pior = {}
        def olha(nome, x, y, z):
            chao = arvore.ray_cast(Vector((x, y + 0.6, z)), Vector((0, -1, 0)), 1.2)
            if chao[0] is None:
                pior.setdefault(nome, []).append((-1, x, y, z))
                return
            alto = arvore.ray_cast(chao[0] + Vector((0, 0.3, 0)), Vector((0, 1, 0)), 3.0)
            pior.setdefault(nome, []).append((3.3 if alto[0] is None else alto[0].y - chao[0].y, x, chao[0].y, z))
        for nome, a0, a1, ya, yb in (('helice1', -50, 157.5, t0, s1), ('helice2', 202.5, 339, s1, s2)):
            for i in range(161):
                a = a0 + (a1 - a0) * i / 160
                f = max(0, (a + 36) / 193.5) if nome == 'helice1' else i / 160
                for r in (4.95, 5.55, 6.2): olha(nome, math.sin(math.radians(a)) * r, ya + (yb - ya) * f, math.cos(math.radians(a)) * r)
        for nome, x, z, yaw, ya, yb, n in (('sonda', 10.95, -6.5, 0, t0, t1, 23), ('hastes', 12.44, -16.2, -90, t0, t1, 23), ('lama', -21.2, -23.64, 0, t0, t1, 23), ('bombas', -28.84, 13.4, 90, s2, s1, 23), ('norte1', 13.175, 22, 0, s1, (s1 + t0) / 2, 13), ('norte2', 15.225, 25.6, 180, (s1 + t0) / 2, t0, 13), ('norte3', 13.175, 22, 0, t0, (t0 + t1) / 2, 12), ('norte4', 15.225, 25.3, 180, (t0 + t1) / 2, t1, 12), ('fundo1', 16.925, 16.3, 0, s3, (s2 + s3) / 2, 18), ('fundo2', 14.875, 21.3, 180, (s2 + s3) / 2, s2, 18)):
            L = n * 0.28
            for i in range(-3, 4 * n + 4):
                t = i / (4 * n)
                for w in (-0.45, 0, 0.45):
                    c_, s_ = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
                    olha(nome, x + w * c_ + t * L * s_, ya + (yb - ya) * min(1, max(0, t)), z - w * s_ + t * L * c_)
        for nome, lista in pior.items(): print('CABECA %-8s menor %.2f em %.1f %.1f %.1f; sem chao %d; baixos %d de %d' % (nome, *min(q for q in lista if q[0] >= 0), sum(q[0] < 0 for q in lista), sum(0 <= q[0] < 2.05 for q in lista), len(lista)))
    if 'conta' in pede:
        por = {}
        for ob in bpy.context.scene.objects:
            if ob.type == 'MESH' and not ob.name.startswith('solido'): por[ob.name] = sum(len(p.vertices) - 2 for p in ob.data.polygons)
        for n, q in sorted(por.items(), key=lambda q: -q[1]): print('%7d %s' % (q, n))
    if 'fora3' in pede:
        fotografa([('patio', (10, 26, 52), (4, 0, 34), 30)])
