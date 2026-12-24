from ZM_ilha_pecas import *
from ZM_ilha_planta import *
from ZONAS_carros import ambulancia
from ZM_props import *
from ZM_molde import letras
import ZM_obra, ZM_ferro, ZM_ilha_pecas

for modulo in (ZM_obra, ZM_ferro, ZM_ilha_pecas): globals().update({n: f for n, f in vars(modulo).items() if getattr(f, '__module__', None) == modulo.__name__})
from ZM_historia import *


class Sala:
    def __init__(self, o, de, nome):
        a, b, c, d, e, f = o.salas[nome]['caixa']
        self.o, self.nome, self.x0, self.x1, self.y, self.teto, self.z0, self.z1 = o, nome, a, b, c, d, e, f
        self.c = de(nome)
        self.k, self.g, self.v, self.m, self.mg = self.c.k, self.c.g, self.c.v, self.c.m, self.c.mg
        usar(self.c.m, self.c.mg, self.c.mv, self.c.mc)

    def canto(self, lado, u): return {'n': (u, self.z1, 180), 's': (u, self.z0, 0), 'o': (self.x0, u, 90), 'l': (self.x1, u, 270)}[lado]

    def par(self, f, lado, u, seed=0, y=None, **v):
        x, z, yaw = self.canto(lado, u)
        return encosta(f, x, self.y if y is None else y, z, yaw, seed, **v)

    def na(self, f, lado, u, y=None, seed=0, **v):
        x, z, yaw = self.canto(lado, u)
        return f(x, self.y if y is None else self.y + y, z, yaw, seed, **v)

    def peca(self, f, lado, u, *resto, y=0.0, longe=0.0, kits=1, **v):
        x, z, yaw = self.canto(lado, u)
        a = math.radians(yaw)
        x, z = x + math.sin(a) * longe, z + math.cos(a) * longe
        return f(self.m, x, self.y + y, z, yaw, *resto, **v) if kits == 1 else f(self.m, self.mg, x, self.y + y, z, yaw, *resto, **v)

    def placa(self, lado, u, y, texto, **v): return self.na(placa, lado, u, y, texto=texto, **v)

    def cartao(self, p, yaw=0, cor='qualquer'): spot('cartao', p[0], p[1] + 0.012, p[2], yaw, (0, 0, 0), cor)


def trilho_piso(k, x, z0, z1, y, bitola=0.6):
    for s_ in (-1, 1): bloco(k, (x + s_ * bitola / 2 - 0.035, y, z0), (x + s_ * bitola / 2 + 0.035, y + 0.034, z1), 'Rust', solido=False)


def letras_parede(k, texto, x, y, z, yaw, h, cor, larg=None, fundo=0.05):
    verts, faces, w, alto = letras(texto, 0.02)
    e = h / 0.7
    if larg and w * e > larg: e = larg / w
    with k.frame(x, y, z, yaw):
        p = [((w / 2 - u) * e, (v - 0.35) * e) for u, v in verts]
        lados = {}
        for f in faces:
            q = f[::-1]
            k.face([(*p[i], fundo) for i in q], cor)
            for a, b in zip(q, q[1:] + q[:1]): lados[a, b] = lados.get((a, b), 0) + 1
        for a, b in lados:
            if (b, a) not in lados: k.face([(*p[b], fundo), (*p[a], fundo), (*p[a], 0.0), (*p[b], 0.0)], cor)


def vaso_planta(k, x, y, z, seed=1):
    rng = random.Random(seed)
    torno_y(k, [(0.15, y), (0.2, y + 0.34), (0.22, y + 0.34), (0.22, y + 0.38), (0.17, y + 0.38), (0.165, y + 0.33)], 'Clay', 12, x, z)
    for i in range(6):
        a = i * 1.05 + rng.random()
        l = rng.uniform(0.25, 0.5)
        k.path([(x + math.sin(a) * 0.04, y + 0.32, z + math.cos(a) * 0.04), (x + math.sin(a) * l * 0.5, y + 0.38 + l * 0.9, z + math.cos(a) * l * 0.5), (x + math.sin(a) * l, y + 0.4 + l * rng.uniform(0.4, 0.9), z + math.cos(a) * l)], [0.012, 0.01, 0.004], 4, rng.choice(('DryBush', 'DeadWood')))


def cortina(k, x, z, yaw, w, y, h=2.0, cor='PlasterMint', seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for s in (-1, 1):
            k.tube((s * w / 2, 0.02, 0), (s * w / 2, h, 0), 0.018, None, 6, 'MetalLight')
            k.box((s * w / 2, 0.02, 0), (0.05, 0.04, 0.5), 'MetalLight', bevel=0.008)
        k.tube((-w / 2, h, 0), (w / 2, h, 0), 0.016, None, 6, 'MetalLight')
        fecha_ = rng.uniform(0.6, 0.95)
        n = 14
        pts = [(-w / 2 + 0.04 + (w - 0.08) * fecha_ * i / n, 0.035 * math.sin(i * 1.7 + seed)) for i in range(n + 1)]
        for lado in (1, -1):
            for (a, b), (c, d) in zip(pts, pts[1:]): k.face([(a, 0.32, b), (c, 0.32, d), (c, h - 0.03, d * 0.6), (a, h - 0.03, b * 0.6)][::lado], cor, True)
        k.solid(k.m, [(sx * w / 2, yy, sz * 0.05) for sx in (-1, 1) for yy in (0, h) for sz in (-1, 1)])


def soro_(k, x, y, z, seed=0):
    k.tube((x, y + 0.05, z), (x, y + 1.8, z), 0.014, None, 6, 'MetalLight')
    for i in range(4):
        a, b = giro(i, 4, 0.22, 0.5)
        k.tube((x, y + 0.07, z), (x + a, y + 0.03, z + b), 0.014, None, 5, 'MetalPlateDark')
        k.blob((x + a, y + 0.025, z + b), 0.025, 'Rubber', 0)
    k.tube((x - 0.13, y + 1.79, z), (x + 0.13, y + 1.79, z), 0.01, None, 5, 'MetalLight')
    k.box((x + 0.12, y + 1.63, z), (0.11, 0.22, 0.045), 'PlasterSky', bevel=0.014)
    k.path([(x + 0.12, y + 1.52, z), (x + 0.13, y + 1.2, z + 0.05), (x + 0.03, y + 0.9, z + 0.05), (x + 0.02, y + 0.6, z + 0.03)], 0.006, 4, 'IceDark')


def varal(k, x0, x1, z, y, h, seed=1):
    rng = random.Random(seed)
    k.tube((x0, y + h, z), (x1, y + h, z), 0.012, None, 5, 'MetalLight', (False, False))
    u = x0 + 0.5
    while u < x1 - 1.4:
        w, c = rng.uniform(0.8, 1.15), rng.uniform(1.1, 1.5)
        cor = rng.choice(('EyeWhite', 'LabWhite', 'PlasterSky', 'PlasterMint'))
        n = 6
        for lado in (1, -1):
            for i in range(n):
                a, b = i / n, (i + 1) / n
                f = lambda t, q: 0.03 * math.sin(t * 9 + seed + u) * q
                k.face([(u + a * w, y + h - c, z + f(a, 1) + lado * 0.004), (u + b * w, y + h - c, z + f(b, 1) + lado * 0.004), (u + b * w, y + h + 0.02, z + lado * 0.02), (u + a * w, y + h + 0.02, z + lado * 0.02)][::lado], cor, True)
        u += w + rng.uniform(0.25, 0.9)


def sacaria(k, x, y, z, yaw=0, n=3, seed=1, cor='Paper', marca='AirlinerTeal'):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for q in range(5): k.box((-0.5 + q * 0.25, 0.128, 0), (0.19, 0.022, 1.1), 'PlankLight' if q % 3 else 'PlankDark')
        for q in (-0.46, 0, 0.46): k.box((0, 0.058, q), (1.18, 0.116, 0.09), 'PlankDark')
        for c in range(n):
            for i in range(2):
                for j in range(3):
                    if c == n - 1 and rng.random() < 0.3: continue
                    k.box((-0.29 + i * 0.58, 0.14 + 0.075 + c * 0.146, -0.36 + j * 0.36), (0.54, 0.145, 0.34), cor, (rng.uniform(-4, 4), 0, 0), 0.05)
                    if c == n - 1: k.box((-0.29 + i * 0.58, 0.14 + 0.151 + c * 0.146, -0.36 + j * 0.36), (0.26, 0.006, 0.12), marca)
        solido_caixa(k, -0.6, 0.6, 0, 0.14 + n * 0.146, -0.56, 0.56)


def tubos_teto(o, sala_, pontos, itens):
    for i, (dx, dz, dy, r, cor, valv) in enumerate(itens): tubulacao([(x + dx, y + dy, z + dz) for x, y, z in pontos], i, raio=r, cor=cor, valvulas=valv, colide=False, cada=4.6)


def saguao(o, de):
    s = Sala(o, de, 'saguao')
    k, m, g, y = s.k, s.m, s.g, s.y
    k.rings([roda_de(1.25, y, 16, 0, 26.4), roda_de(1.25, y + 0.14, 16, 0, 26.4), roda_de(1.0, y + 0.14, 16, 0, 26.4), roda_de(0.95, y + 0.62, 16, 0, 26.4), roda_de(1.03, y + 0.62, 16, 0, 26.4), roda_de(1.03, y + 0.72, 16, 0, 26.4)], lambda i, q: 'Marble' if i != 2 else 'LabTeal', (True, True))
    k.solid(k.m, [p for h, r in ((y, 1.25), (y + 0.14, 1.25)) for p in roda_de(r, h, 12, 0, 26.4)])
    k.solid(k.m, [p for h, r in ((y, 1.0), (y + 0.72, 1.0)) for p in roda_de(r, h, 12, 0, 26.4)])
    broca(k, 0, y + 0.72, 26.4, 15, 1.75, True)
    k.box((0, y + 0.4, 27.39), (0.62, 0.22, 0.03), 'Brass', bevel=0.006)
    letras_parede(k, 'PERFURAÇÃO MARULHO', 0, 3.62, 20.4, 0, 0.5, 'AirlinerTeal', 6.4)
    relogio(m, -3.95, y + 2.95, 20.4, 0, 3, 12, 0.26)
    balcao(k, -3.6, -3.0, 28.0, 30.5, y, 1.05, 'LabTeal', 'Marble', frente='x+')
    balcao(k, -4.96, -3.64, 28.0, 28.55, y, 1.05, 'LabTeal', 'Marble')
    computador_antigo(-3.32, y + 1.05, 29.0, 270, 2, quebrado=True)
    cadeira_giratoria(-4.35, y, 29.5, 90, 2)
    for z in (23.7, 24.45, 25.2): encosta(cadeira, 5.0, y, z, 270, 3, folga=0.05, cor='LabTeal')
    vaso_planta(m, 4.62, y, 21.0, 4)
    vaso_planta(m, -4.6, y, 21.0, 9)
    mala(2.4, y, 29.6, 30, 1, cor='ClothRed')
    mala(3.3, y, 29.0, 110, 2, cor='ClothNavy', estado='aberta')
    s.placa('s', 3.4, 2.35, 'SONDA\nOFICINA', seta=('dir', 'dir'), cor='LabTeal')
    s.placa('s', -3.4, 2.35, 'REFEITÓRIO\nENFERMARIA', seta=('dir', 'dir'), cor='LabTeal')
    entulho_teto(3.7, y, 31.0, 10, 4, r=0.7, h=0.3)


def seguranca(o, de):
    s = Sala(o, de, 'seguranca')
    y = s.y
    balcao(s.k, 5.34, 5.9, 26.05, 28.35, y, 0.96, 'WoodLight', 'WoodDark')
    s.par(painel_controle, 'l', 28.2, 3, w=2.4, ligado=True, cor='SteelGrayLight', tela='CoreBlue')
    cadeira_giratoria(10.35, y, 28.2, 90, 4)
    f = esqueleto(10.35, y, 28.2, 90, 8, pose='sentado', roupa='guarda', assento=0.49)
    s.par(armario_metal, 'n', 6.6, 4, n=3, portas='fea', cor='ClothNavy')
    s.par(quadro_avisos, 's', 7.2, 3, y=y + 1.6, w=1.4, titulo='ESCALA')
    relogio(s.m, 11.0, y + 2.6, 25.4, 0, 3, 12)
    s.par(arquivo_gaveta, 's', 11.4, 2, n=1)
    return s


def administracao(o, de):
    s = Sala(o, de, 'administracao')
    y = s.y
    f = s.par(mesa_escritorio, 'l', 22.3, 3, itens=('papel', 'telefone', 'computador'), loot=True)
    computador_antigo(*f.ponto('computador'), 270, 3)
    cadeira_giratoria(10.6, y, 22.3, 80, 5, cor='Leather')
    f = s.par(mesa_escritorio, 's', 7.6, 5, itens=('papel', 'caneca', 'pasta', 'computador'), aberta=1)
    computador_antigo(*f.ponto('computador'), 0, 4, ligado=True)
    cadeira_giratoria(7.6, y, 21.9, 60, 7, caida=True, cor='Leather')
    s.par(arquivo_gaveta, 'n', 7.6, 4, n=3)
    s.par(quadro_avisos, 's', 10.4, 5, y=y + 1.6, w=1.3, titulo='TURNOS')
    vaso_planta(s.m, 11.6, y, 24.7, 5)


def treinamento(o, de):
    s = Sala(o, de, 'treinamento')
    y = s.y
    s.par(quadro_negro, 'l', 26.4, 2, y=y + 1.65, w=3.0, textos=('412 M', 'NÃO É CAVERNA'))
    for i in range(2):
        for j in range(4):
            if (i, j) in ((0, 3), (1, 0)): continue
            cadeira(17.6 + i * 0.95, y, 24.6 + j * 1.0, 90 + (7 if (i + j) % 3 == 0 else -4), i * 4 + j, cor='LabTeal', caida=(i, j) == (1, 2))
    f = s.par(mesa_escritorio, 'l', 22.4, 9, itens=('papel', 'livro', 'caneca'))
    s.placa('n', 17.0, 2.2, 'CAPACETE\nSEMPRE', cor='Hazard', letra='Black')


def cobre_espelho(k, x, y, z, yaw, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.012), (0.42, 0.56, 0.024), 'MetalLight')
        for i, (u, v, g_) in enumerate(((-0.1, 0.15, 4), (0.11, 0.13, -7), (-0.09, -0.13, -5), (0.1, -0.15, 9), (0.0, 0.0, 3))): k.box((u, v, 0.03 + i * 0.006), (0.25, 0.33, 0.005), rng.choice(('Paper', 'PlasterCream', 'EyeWhite')), (0, 0, g_))
        for u, v, g_ in ((-0.2, 0.3, 40), (0.2, 0.3, -40), (-0.2, -0.3, -40), (0.2, -0.3, 40)): k.box((u, v, 0.064), (0.13, 0.035, 0.004), 'Hazard', (0, 0, g_))


def sanitario(o, de, nome):
    s = Sala(o, de, nome)
    if nome == 'banheiro_1':
        s.par(vaso, 'o', 31.0, 14, tampa='aberta')
        s.na(divisoria, 'o', 30.32, seed=3, comp=1.25)
        s.na(pia, 'n', 14.0, seed=12, espelho=False)
        s.na(pia, 'n', 15.0, seed=13, espelho=False, suja=True)
        for x in (14.0, 15.0): cobre_espelho(s.m, x, s.y + 1.42, s.z1, 180, round(x))
        return
    s.par(vaso, 'o', 29.7, 2, sujo=True)
    s.na(divisoria, 'o', 30.32, seed=1, comp=1.25)
    s.par(vaso, 'o', 31.0, 4, tampa='fechada')
    s.na(pia, 'n', 14.6, seed=2, quebrado=True)
    s.na(pia, 'n', 15.5, seed=3, suja=True)


def corredores(o, de):
    s = Sala(o, de, 'corr_n')
    y = s.y
    linha_guia(s.k, [(21.6, 18.2), (-15.2, 18.2), (-15.2, -13.9), (-1.9, -13.9)], y, 'ClothBlue')
    linha_guia(s.k, [(21.6, 18.4), (-2.2, 18.4), (-2.2, 18.3)], y, 'ClothRed')
    s.placa('s', -5.2, 1.9, 'ACESSO À SONDA', seta='esq', cor='HullRed')
    s.placa('n', 6.9, 1.9, 'ADMINISTRAÇÃO', cor='LabTeal')
    s.placa('n', -9.0, 1.9, 'REFEITÓRIO', cor='LabTeal')
    s.placa('n', 12.35, 1.9, '', simbolo='escada', cor='PaintGreen')
    s.placa('s', 18.4, 1.9, 'OFICINA\nCASA DE FORÇA', seta=('dir', 'dir'), cor='LabTeal')
    s.placa('s', -19.6, 1.9, 'ENFERMARIA', seta='esq', cor='LabTeal')
    s.par(armario_metal, 's', -21.2, 3, n=2, portas='ef')
    entulho_teto(20.6, y, 17.75, 70, 6, r=0.5, h=0.3)
    s = Sala(o, de, 'corr_o')
    tubulacao([(-16.7, 3.4, -12.0), (-16.7, 3.4, 17.2)], 1, raio=0.07, cor='AirlinerTeal', teto=3.7, lados=8, colide=False, cada=4.6)
    tubulacao([(-16.45, 3.45, -12.0), (-16.45, 3.45, 17.2)], 2, raio=0.045, cor='HullRed', teto=3.7, lados=8, colide=False, cada=4.6)
    s.placa('l', 3.0, 1.9, 'SONDA', cor='HullRed', seta='dir')
    s.placa('o', 0.3, 1.9, 'DESCONTAMINAÇÃO', cor='PaintGreen', simbolo='chuveiro', seta='dir')
    s.placa('o', 13.0, 1.9, 'ENFERMARIA', simbolo='cruz', cor='PaintGreen')
    s.placa('l', -6.4, 1.9, 'LAMA\nHASTES', cor='LabTeal', seta=('dir', 'dir'))
    esqueleto(-14.78, y, 6.6, 4, 31, pose='bracos', roupa='jaleco')
    s = Sala(o, de, 'corr_l')
    tubulacao([(16.65, 3.35, -12.0), (16.65, 3.35, 17.2)], 3, raio=0.09, cor='Hazard', teto=3.7, lados=8, colide=False, cada=4.6)
    eletrocalha(s.m, (14.62, 3.3, -11.9), (14.62, 3.3, 17.2), 3.7, 0.36, 4, 2)
    s.placa('o', -2.0, 1.9, 'SONDA', cor='HullRed', seta='dir')
    s.placa('l', 12.4, 1.9, 'OFICINA', cor='LabTeal')
    s.placa('l', -1.75, 1.9, 'CASA DE FORÇA', simbolo='raio', cor='Hazard', letra='Black')
    caixote(14.76, y, -9.0, 3, 3, s=0.8, texto='BROCAS')
    s.par(armario_metal, 'l', 2.2, 7, n=2, portas='ff', cor='Hazard')
    s = Sala(o, de, 'corr_s')
    s.par(barril, 'l', -12.7, 2, cor='ClothBlue', simbolo='')
    tubulacao([(-16.7, 3.35, -14.6), (21.8, 3.35, -14.6)], 4, raio=0.11, cor='AirlinerTeal', teto=3.7, lados=8, colide=False, cada=4.6)
    trilho_piso(s.k, 0, -14.85, -12.35, y)
    s.placa('s', -10.9, 1.9, 'SALA DA LAMA', cor='LabTeal')
    s.placa('s', 3.6, 1.9, 'DEPÓSITO DE HASTES', cor='LabTeal')
    s.placa('n', 3.4, 1.9, 'SONDA', cor='HullRed')


def carcaca(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        perfil = ((0.0, 0.026, 0.026, 0.0), (-0.16, 0.034, 0.034, 0.01), (-0.24, 0.075, 0.08, 0.02), (-0.42, 0.135, 0.15, 0.03), (-0.62, 0.12, 0.13, 0.02), (-0.78, 0.1, 0.12, 0.0), (-1.0, 0.13, 0.18, -0.01), (-1.24, 0.125, 0.19, 0.0), (-1.42, 0.09, 0.12, 0.03), (-1.52, 0.05, 0.06, 0.05))
        k.rings([[(math.sin(math.tau * i / 12) * a if math.sin(math.tau * i / 12) > 0 else math.sin(math.tau * i / 12) * a * 0.3, h, c + math.cos(math.tau * i / 12) * b) for i in range(12)] for h, a, b, c in perfil], lambda r, i: 'EyeWhite' if r < 2 else 'PlasterCream' if 1 <= i <= 4 else 'Meat', (True, True), True)
        for q in range(5): k.path([(-0.047, -0.86 - q * 0.105, 0.13), (-0.066, -0.89 - q * 0.105, 0.0), (-0.047, -0.85 - q * 0.105, -0.13)], 0.014, 5, 'Bone')


def cozinha(o, de):
    s = Sala(o, de, 'cozinha')
    y, k, m = s.y, s.k, s.m
    for z in (22.9, 24.55): fogao(m, -25.15, y, z, 90)
    coifa(m, -25.16, y + 1.95, 23.72, 90, 3.4, s.teto)
    panela(m, -25.1, y + 0.95, 22.6, 0.17, 0.24)
    panela(m, -25.05, y + 0.95, 24.8, 0.14, 0.14, 'HullRed')
    balcao(m, -22.7, -21.8, 23.0, 25.4, y, 0.92, 'MetalPlate', 'MetalLight', frente='x+')
    panela(m, -22.3, y + 0.92, 23.5, 0.16, 0.2)
    for i in range(4): prato(m, -22.2, y + 0.921 + i * 0.012, 24.6, None, False, i * 20)
    m.box((-22.35, y + 0.935, 24.1), (0.34, 0.03, 0.22), 'PlankLight', (12, 0, 0), 0.006)
    balcao(m, -17.9, -17.24, 24.4, 28.8, y, 0.94, 'MetalPlate', 'MetalLight', frente='x-')
    for i, z in enumerate((25.0, 25.9, 26.8)): m.box((-17.57, y + 0.965, z), (0.5, 0.05, 0.7), 'MetalPlateDark', bevel=0.01)
    estante_caixas(m, -17.52, y, 30.4, 270, 1.8, 2.2, 4, 0.6, 6, 0.2, False)
    balcao(m, -24.9, -22.9, 20.42, 21.0, y, 0.92, 'MetalPlate', 'MetalLight', frente='z+')
    encosta(pia, -19.4, y, 20.4, 0, 6, espelho=False, w=0.7, d=0.5)
    barril(-18.6, y, 31.1, 30, 5, cor='ClothGreen', simbolo='', aberto=True)
    s = Sala(o, de, 'camara_fria')
    m = s.m
    s.par(prateleira_industrial, 's', -24.3, 11, carga='mista', w=1.8, cor='SteelGrayLight', viga='SteelGrayLight')
    for x in (-24.0, -22.2):
        m.tube((x, s.teto - 0.14, 27.4), (x, s.teto - 0.14, 31.5), 0.03, None, 8, 'MetalLight')
        for z in (28.9, 30.3): m.tube((x, s.teto, z), (x, s.teto - 0.14, z), 0.02, None, 6, 'MetalPlateDark')
        for i, z in enumerate((29.4, 30.1, 30.8)):
            if (x, i) == (-22.2, 0): continue
            m.path([(x, s.teto - 0.1, z), (x, s.teto - 0.3, z), (x + 0.05, s.teto - 0.42, z), (x + 0.09, s.teto - 0.36, z)], 0.012, 5, 'MetalLight')
            if (x, i) in ((-24.0, 1), (-22.2, 2)): carcaca(m, x + 0.05, s.teto - 0.38, z, 90 if x < -23 else 250)
    gelo(-24.0, s.teto, 27.5, 0, 3, w=2.0)
    gelo(-21.2, s.teto, 31.3, 90, 4, w=1.4)
    s.par(neve_monte, 'n', -22.4, 3, r=0.8, h=0.35, encosto='parede')


def refeitorio(o, de):
    s = Sala(o, de, 'refeitorio')
    y, m = s.y, s.k
    for i, (x, z, caida) in enumerate(((-14.1, 22.9, False), (-8.0, 22.9, False), (-14.0, 27.9, False), (-8.6, 28.6, False), (-13.6, 30.3, False))): mesa_refeitorio(m, x, y, z, (2, -3, 0, 24, 0)[i], coisas=(2, 3, 2, 1, 2)[i], seed=i + 3)
    esqueleto(-14.5, y, 22.15, 2, 41, pose='sentado', roupa='operario', assento=0.46)
    s.placa('o', 26.6, 2.6, 'REFEITÓRIO', cor='LabTeal')
    s.par(quadro_avisos, 's', -14.3, 9, y=y + 1.6, w=1.8, titulo='CARDÁPIO')
    relogio(m, -5.3, y + 2.7, 23.4, 270, 3, 12, 0.24)
    entulho_teto(-7.6, y, 25.4, 40, 8, r=0.75, h=0.35)
    lampada_teto(-7.6, s.teto, 25.4, 90, 3, caida=True, acesa=False)
    cadeira(-10.6, y, 24.9, 130, 8, caida=True)


def acesso(o, de):
    s = Sala(o, de, 'vestiario')
    y = s.y
    s.par(armario_metal, 'o', 14.7, 2, n=5, portas='fefaf')
    s.par(armario_metal, 's', -11.8, 5, n=3, portas='fef')
    banco_vestiario(-11.2, y, 14.5, 0, 3, w=1.8)
    s = Sala(o, de, 'chuveiros')
    for i, x in enumerate((-7.65, -6.35, -5.05)): s.na(chuveiro, 'n', x, seed=i)
    for x in (-7.0, -5.7, -4.4): s.na(divisoria, 'n', x, seed=2, comp=1.3)
    banco_vestiario(-5.6, y, 12.75, 0, 6, w=1.6)
    s.placa('s', -6.9, 1.9, 'TROQUE DE ROUPA', simbolo='chuveiro', cor='PaintGreen')
    s = Sala(o, de, 'eclusa')
    q = s.par(quadro_avisos, 'l', 15.7, 13, y=y + 1.62, w=1.6, h=1.0, n=5)
    spot('documento', 2.7 - 0.05, y + 1.5, 15.45, 270, (1, 0, 0), 'ilha_solto')
    s.na(cabide_parede, 'l', 13.6, seed=4, n=3, cor='JumpOrange')
    s.placa('s', 0, 3.1, 'USO DE CAPACETE OBRIGATÓRIO', cor='Hazard', letra='Black')
    s = Sala(o, de, 'ferramentaria')
    estante_caixas(s.m, 3.32, y, 14.8, 90, 1.8, 2.2, 4, 0.6, 34, 0.2, False)
    s.peca(bancada, 's', 5.0, 2.4, y=0.0, longe=0.42)
    s.peca(painel_ferramentas, 's', 5.0, 2.2, y=1.75)
    estante_caixas(s.m, 5.6, y, 16.8, 180, 1.8, 2.2, 4, 0.6, 9, 0.3, False)
    caixote(12.4, y, 13.0, 12, 6, s=0.85, texto='CABOS')
    s.par(cilindro_gas, 'n', 12.0, 7, n=3)


def saude(o, de):
    s = Sala(o, de, 'enfermaria')
    y, m = s.y, s.m
    for i, x in enumerate((-28.7, -26.1, -23.5)):
        cama_hospital(x, y, 16.2, 180, i, reclina=0 if i in (1, 3) else 28, arrumada=i not in (1, 2), manta=('PlasterSky', 'PlasterMint')[i % 2])
        if i in (0, 1): soro_(m, x + 0.75, y, 16.7)
    for i, x in enumerate((-27.4, -24.8, -22.2)): cortina(m, x, 16.0, 90, 2.0, y, 2.0, ('PlasterMint', 'PlasterSky', 'PlasterMint')[i], i)
    esqueleto(-26.1, y + 0.69, 16.2, 180, 51, roupa='paciente')
    for x in (-24.7, -22.9): cama_hospital(x, y, 6.55, 0, round(-x), arrumada=x < -24, cor='PlasterSky')
    maca(-18.4, y, 7.4, 10, 5, manta='PlasterMint')
    f = s.par(mesa_escritorio, 'l', 14.2, 11, itens=('papel', 'pasta', 'telefone'), cor='LabWhite', tampo='PlasterMint', loot=True)
    cadeira(-18.5, y, 14.3, 80, 4, cor='LabWhite')
    s.placa('n', -21.6, 2.3, '', simbolo='cruz', cor='PaintGreen')
    s = Sala(o, de, 'cirurgia')
    m = s.m
    mesa_inox(m, -34.2, y, 12.8, 0, 0.8, 2.0)
    foco(m, s.mg, -34.2, 12.2, y + 2.05, s.teto)
    esqueleto(-34.2, y + 0.872, 12.8, 0, 53, roupa='paciente')
    s.par(mesa_lab, 'n', -34.6, 8, w=2.4, microscopios=0)
    s.par(cilindro_gas, 's', -36.8, 4, n=3)
    s.na(pia, 's', -34.4, seed=8)
    s.na(pia, 's', -33.5, seed=9, suja=True)
    soro_(m, -33.4, y, 11.7)
    s = Sala(o, de, 'farmacia')
    m = s.m
    s.par(estante_amostras, 's', -27.4, 3, tipo='potes', cor='LabWhite')
    s.par(armario_metal, 'l', 2.6, 9, n=2, cor='LabWhite', portas='ea')
    balcao(m, -29.9, -28.4, 3.4, 3.95, y, 1.0, 'PlasterMint', 'Marble')
    cadeira(-29.2, y, 4.5, 190, 3, cor='LabWhite', caida=True)
    limpa(o, de, 'limpo_a', banco=('s', -19.0), armario=('o', 3.9), ducha=('n', (-22.9, -22.2)))


def limpa(o, de, nome, banco, armario, ducha):
    s = Sala(o, de, nome)
    m = s.m
    s.par(banco_vestiario, banco[0], banco[1], 9, w=1.6, cor='LabTeal')
    s.par(armario_metal, armario[0], armario[1], 4, n=2, cor='LabWhite', portas='fe')
    for u in ducha[1]: s.na(chuveiro, ducha[0], u, seed=5)
    s.placa(banco[0], banco[1], 2.1, 'SALA LIMPA\nPODE TIRAR A MÁSCARA', simbolo='mascara', cor='PaintGreen')
    for x in np.linspace(s.x0 + 0.5, s.x1 - 0.5, 3):
        m.box((x, s.teto - 0.02, (s.z0 + s.z1) / 2 + 1.2), (0.7, 0.08, 0.7), 'MetalLight', bevel=0.012)
        for q in range(5): m.box((x, s.teto - 0.066, (s.z0 + s.z1) / 2 + 0.96 + q * 0.12), (0.58, 0.012, 0.05), 'MetalPlateDark')


def servico(o, de):
    s = Sala(o, de, 'ambulancia')
    y, k, m = s.y, s.k, s.m
    maca(-35.6, y, 6.6, 84, 8, manta='PlasterSky')
    caixote(-36.9, y, 7.3, 6, 9, s=0.8, texto='SORO')
    maca(-32.4, y, 2.4, 66, 7)
    s.par(cilindro_gas, 's', -36.6, 9, n=3)
    s.par(prateleira_industrial, 's', -31.6, 8, carga='mista', w=1.8)
    cone(-34.9, y, 1.5, 0, 1)
    s.placa('l', 4.4, 2.2, 'ENFERMARIA', seta='esq', simbolo='cruz', cor='PaintGreen')
    s = Sala(o, de, 'lavanderia')
    m = s.k
    for i in range(6): lavadora(m, s.mg, -28.9 + i * 0.98, y, -0.14, 180, i in (1, 4), i == 3)
    for i, x in enumerate((-22.2, -21.0)): cesto(m, x, y, -0.4, ('PlasterSky', 'PlasterMint')[i])
    balcao(m, -27.8, -24.4, -3.6, -2.7, y, 0.92, 'LabTeal', 'PlasterWhite')
    for i in range(3): m.box((-27.3 + i * 0.7, y + 1.0 + 0.04 * i, -3.15), (0.5, 0.15 + 0.08 * i, 0.4), ('EyeWhite', 'PlasterSky', 'PlasterMint')[i], (4 * i, 0, 0), 0.03)
    varal(m, -30.0, -17.2, -4.7, y, 2.55, 2)
    estante_caixas(s.m, -20.4, y, -5.68, 0, 1.8, 2.2, 4, 0.6, 14, 0.3, False)
    s = Sala(o, de, 'necroterio')
    m = s.m
    gavetoes(m, -34.9, y, -14.0, 0, 3, 3, (1, 1))
    mesa_inox(m, -35.9, y, -8.0, 0, lencol=True)
    mesa_inox(m, -33.4, y, -8.0, 0)
    foco(m, s.mg, -33.4, -8.0, y + 2.1, s.teto, False)
    s.par(mesa_lab, 'l', -6.2, 12, w=1.8, microscopios=1)
    s.na(pia, 'o', -5.4, seed=5, espelho=False)
    s.placa('n', -31.6, 2.1, 'CONTAR SEMPRE\nDUAS VEZES', cor='LabWhite', letra='HullRed')
    s = Sala(o, de, 'almoxarifado')
    for i, (x, z, c) in enumerate(((-26.6, -7.7, 'mista'), (-22.4, -7.7, 'oficina'), (-26.6, -12.7, 'oficina'), (-22.4, -12.7, 'mista'))): prateleira_industrial(x, y, z, 90, i + 20, carga=c, w=1.8, cheia=(0.9, 0.5, 0.7)[i % 3]) if i in (0, 3) else estante_caixas(s.m, x, y, z, 90, 1.8, 2.2, 4, 0.7, i, 0.25, True)
    caixote(-18.2, y, -13.2, 8, 3, s=0.9, texto='LUVAS')
    caixote(-29.2, y, -7.2, 10, 5, s=0.8, aberto=True)


def lama(o, de):
    s = Sala(o, de, 'lama')
    y, k, m = s.y, s.k, s.m
    tanques = ((-18.2, -14.2, -22.6, -18.8, 'Mud'), (-11.0, -6.8, -22.6, -18.8, 'BasaltDark'), (-18.2, -14.2, -30.8, -26.8, 'BasaltDark'))
    for i, (a, b, c, d, cor) in enumerate(tanques): tanque_lama(k, a, b, c, d, y, 1.95, 0.42 + 0.1 * i, lama=cor)
    cano(k, [(-14.26, y + 1.2, -20.7), (-13.85, y + 1.2, -20.7), (-13.85, y + 2.75, -20.7), (-11.35, y + 2.75, -20.7), (-11.35, y + 1.2, -20.7), (-10.94, y + 1.2, -20.7)], 0.16, 'MetalPlate')
    cano(k, [(-15.6, y + 1.2, -22.53), (-15.6, y + 1.2, -23.0), (-15.6, y + 2.75, -23.0), (-15.6, y + 2.75, -26.4), (-15.6, y + 1.2, -26.4), (-15.6, y + 1.2, -26.87)], 0.16, 'MetalPlate')
    f = bomba_agua(-8.6, y, -25.2, 0, 3, escala=1.5)
    bomba_agua(-8.6, y, -26.9, 0, 4, escala=1.5, cor='PaintGreen')
    sacaria(s.k, -20.6, y, -25.4, 6, 4, 2)
    sacaria(s.k, -20.7, y, -27.0, -4, 3, 3)
    sacaria(m, -12.4, y, -31.0, 90, 4, 5)
    sacaria(m, -10.8, y, -31.0, 88, 2, 6)
    for x in (-15.6, -9.0): trelica(k, (x, 7.76, -31.9), (x, 7.76, -15.3), 0.9, 10)
    tubulacao([(-4.62, y + 0.0, -23.4), (-4.62, 6.4, -23.4), (-4.62, 6.4, -18.0)], 6, raio=0.13, cor='AirlinerTeal', colide=False, cada=4.6)
    barril(-5.2, y, -20.0, 10, 4, cor='ClothBlue', simbolo='')
    esqueleto(-16.2, y, -17.95, 96, 61, roupa='operario')
    s.placa('l', -25.6, 2.0, 'HASTES', seta='dir', cor='LabTeal')


def hastes(o, de):
    s = Sala(o, de, 'hastes')
    y, k, m = s.y, s.k, s.m
    feixe_hastes(k, 3.4, y, -24.4, 90, 9.0, 9, 4, seed=2)
    feixe_hastes(k, 6.6, y, -24.4, 90, 9.0, 8, 3, seed=3)
    for x, l in ((-4.1, 1), (22.0, -1)): trilho_ponte(k, x + l * 0.16, -31.9, -17.6, 6.42, -l)
    ponte_rolante(k, -3.94, 21.84, -24.4, 7.36, 3.6, -4.0)
    trilho_piso(k, 0, -26.5, -15.25, y)
    vagonete(0, y - 0.058, -23.6, 0, 3, cor='AirlinerTeal')
    container(18.9, y, -28.4, 0, 3, cor='JumpOrange', texto='MARULHO', portas=(100, 12))
    empilhadeira(16.6, y, -19.6, 200, 2)
    for i, (x, z, q, t) in enumerate(((20.9, -19.2, 0.95, 'BROCAS'), (20.9, -20.4, 0.85, ''), (19.8, -18.6, 0.8, 'JUNTAS'))): caixote(x, y, z, 7 * i - 5, i, s=q, texto=t)
    for i, x in enumerate((-2.7,)): broca(k, x, y + 0.16, -19.4 - i * 1.2, 30 * i, 0.62, True, fina=False)
    k.box((-2.7, y + 0.08, -20.0), (1.1, 0.16, 2.4), 'PlankDark', bevel=0.02)
    s.placa('n', 14.6, 2.1, 'CORREDOR', cor='LabTeal')


def oficina(o, de):
    s = Sala(o, de, 'oficina')
    y, k, m = s.y, s.k, s.m
    s.peca(bancada, 'n', 20.2, 2.6, longe=0.42, seed=2)
    s.peca(bancada, 'n', 23.3, 2.6, longe=0.42, seed=3)
    s.peca(painel_ferramentas, 'n', 20.2, 2.4, y=1.75, seed=4)
    s.peca(painel_ferramentas, 'n', 23.3, 2.4, y=1.75, seed=6)
    torno_mecanico(m, 27.4, y, 16.7, 180)
    estante_caixas(m, 37.28, y, 15.6, 270, 1.8, 2.2, 4, 0.6, 26, 0.2, False)
    estante_caixas(m, 20.4, y, 4.62, 0, 1.8, 2.2, 4, 0.6, 16, 0.2, False)
    carro_queimado(31.4, y, 8.4, 74, 3, modelo='picape', queimado=False, cor='AirlinerTeal', batida=0.1, falta=((0, 1), (1, 1)), detalhe=0.45)
    for i, (x, e) in enumerate(((18.3, 0.9), (18.3, 0.65))): broca(k, x, y + 0.14, 14.9 - i * 1.0, 40 * i, e, True, fina=False)
    k.box((18.3, y + 0.07, 14.0), (1.1, 0.14, 3.0), 'PlankDark', bevel=0.02)
    for x in (24.6, 25.9):
        k.tube((x, y, 7.7), (x, y + 2.7, 8.2), 0.05, None, 8, 'Hazard')
        k.tube((x, y, 8.9), (x, y + 2.7, 8.4), 0.05, None, 8, 'Hazard')
        k.solid(k.m, [(x + q * 0.06, h, z) for q in (-1, 1) for h, z in ((y, 7.6), (y, 9.0), (y + 2.7, 8.2), (y + 2.7, 8.4))])
    viga(k, (24.4, y + 2.76, 8.3), (26.1, y + 2.76, 8.3), 0.16, 0.12, 'Hazard')
    k.tube((25.25, y + 2.68, 8.3), (25.25, y + 1.75, 8.3), 0.014, None, 5, 'MetalDark')
    k.box((25.25, y + 1.32, 8.3), (0.55, 0.62, 0.5), 'SteelGrayDark', bevel=0.05)
    for i in range(4): k.tube((25.05 + i * 0.13, y + 1.62, 8.3), (25.05 + i * 0.13, y + 1.72, 8.3), 0.05, None, 8, 'Rust')
    k.tube((25.55, y + 1.2, 8.3), (25.62, y + 1.2, 8.3), 0.17, None, 12, 'MetalDark')
    for x in (23.4, 30.6): trelica(k, (x, 6.56, 4.4), (x, 6.56, 17.2), 0.8, 8)
    for i in range(3): wheel_pilha(m, 34.6 + 0.1 * (i % 2), y + i * 0.24, 16.4)
    barril(33.6, y, 16.6, 20, 7, cor='HullRed', simbolo='fogo')
    s.placa('o', 12.4, 2.0, 'SONDA', seta='esq', cor='HullRed')


def wheel_pilha(k, x, y, z, r=0.36, w=0.24):
    k.rings([roda_de(q, y + h, 16, x, z) for q, h in ((r - 0.12, 0.02), (r - 0.04, 0.0), (r, 0.05), (r, w - 0.05), (r - 0.04, w), (r - 0.12, w - 0.02))], 'Rubber', (False, False), True)
    k.rings([roda_de(q, y + h, 16, x, z) for q, h in ((r - 0.12, 0.02), (r - 0.12, w - 0.02))], 'Rubber', (False, False), True, True)
    k.solid(k.m, [p for h in (y, y + w) for p in roda_de(r, h, 8, x, z)])


def forca(o, de):
    s = Sala(o, de, 'forca')
    y, k, g, m = s.y, s.k, s.g, s.m
    for i, x in enumerate((21.6, 26.6, 31.6)): gerador_grande(k, g, x, y, -6.6, 0, 6.6, ('AirlinerTeal', 'AirlinerTeal', 'ClothOlive')[i], ligado=i == 0)
    s.peca(quadro_eletrico, 'n', 21.4, 5, 2, kits=2, teto=6.6, seed=2)
    s.peca(quadro_eletrico, 'n', 32.0, 4, 1, kits=2, teto=6.6, seed=3, ligado=False)
    transformador(k, g, 35.8, y, -1.4, 90)
    transformador(k, g, 35.8, y, -4.0, 90)
    eletrocalha(k, (21.6, 5.2, 3.2), (36.6, 5.2, 3.2), 6.6, 0.5, 6, 3)
    for x in (24.1, 29.1): trelica(k, (x, 6.56, -11.9), (x, 6.56, 3.9), 0.8, 9)
    barril(18.0, y, -11.2, 0, 6, cor='HullRed', simbolo='fogo')
    barril(18.4, y, -10.4, 0, 8, cor='HullRed', simbolo='fogo', deitado=True)
    poca('forca', 26.8, -2.4, 1.1, y, 4)
    s.placa('o', -1.9, 2.2, 'ALTA TENSÃO', simbolo='raio', cor='Hazard', letra='Black')


def sonda(o, de):
    s = Sala(o, de, 'sonda')
    y, k, m = s.y, s.k, s.m
    guincho(k, -10.7, y, 6.0, 90)
    for q in (-0.2, 0.2): k.tube((-10.6, y + 1.7, 6.0 + q), (-0.4, 13.35, q), 0.016, None, 5, 'MetalDark', (False, False))
    k.box((-9.9, y + 0.1, -7.4), (1.5, 0.2, 2.6), 'PlankDark', bevel=0.02)
    rng = random.Random(9)
    for i in range(4):
        for j in range(7):
            if rng.random() < 0.14: continue
            x, z = -10.4 + i * 0.32, -8.4 + j * 0.32
            k.tube((x, y + 0.2, z), (x - 0.25, 10.6, z + 0.03), 0.075, None, 7, 'Rust' if rng.random() < 0.2 else 'SteelGrayDark')
    k.solid(k.m, [(x, h, z) for x, h in ((-10.6, y), (-9.2, y), (-10.85, 10.6), (-9.45, 10.6)) for z in (-8.55, -6.3)])
    for z in (-8.7, -6.15): k.box((-10.6, 9.2, z), (2.7, 0.12, 0.12), 'Hazard')
    for x in (-9.25, -11.9): k.box((x, 9.2, -7.42), (0.11, 0.11, 2.47), 'Hazard')
    for z in (-8.7, -6.15): k.box((-12.96, 9.2, z), (2.12, 0.1, 0.1), 'MetalPlateDark')
    f = painel_controle(4.6, y, 9.6, 200, 5, w=1.8, ligado=True, cor='SteelGrayLight')
    cadeira_giratoria(4.5, y, 11.0, 20, 9, caida=True)
    bomba_agua(11.4, y, 9.8, 90, 6, escala=1.5, cor='HullRed')
    bomba_agua(9.6, y, 9.8, 90, 7, escala=1.5, cor='HullRed')
    trilho_piso(k, 0, -11.95, -8.0, y)
    vagonete(0, y - 0.058, -9.0, 0, 5, cor='HullRed')
    barril(12.6, y, -11.0, 10, 3, cor='AirlinerTeal', simbolo='')
    caixote(-12.9, y, 10.9, 6, 2, s=0.95, texto='SONDA')
    caixote(6.6, y, -10.9, 12, 5, s=0.9, texto='TUBOS')
    esqueleto(-5.2, y, 9.6, 210, 71, roupa='operario')
    holofote(7.4, y, 7.5, 215, 3, alcance=12.0, forca=2.6)
    cone(1.9, y, 9.4, 0, 3)
    cone(-1.7, y, 8.6, 0, 4, caido=True)
    poca('sonda', 2.6, -9.6, 1.2, y, 7)
    poca('sonda', -7.4, 1.2, 0.9, y, 8)
    s.placa('n', 5.0, 2.2, 'POÇO MESTRE\n412 M', cor='HullRed')
    s.placa('o', 2.0, 2.2, 'ENFERMARIA', simbolo='cruz', seta='esq', cor='PaintGreen')
    s.placa('l', -2.0, 2.2, 'OFICINA', seta='esq', cor='LabTeal')


def terreo(o, de):
    for f in (saguao, seguranca, administracao, treinamento, corredores, cozinha, refeitorio, acesso, saude, servico, lama, hastes, oficina, forca, sonda): f(o, de)
    sanitario(o, de, 'banheiro')
