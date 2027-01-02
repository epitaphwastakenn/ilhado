from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_cidade_kit import trabalha, chamas
from OFICINA_acervo_mecanica import motor_eletrico, engrenagem

chamas.update({'lareira_redonda_vale': (0, 0.78, 0)})
coresEsqui = (('HullRed', 'EyeWhite'), ('BossReserved05', 'BlossomYellow'), ('JumpOrange', 'Black'), ('TrinitMid', 'EyeWhite'), ('BlossomYellow', 'HullRed'), ('EyeWhite', 'BossReserved05'))


def esqui(p, x, y, z, comp, cor, faixa, em='k', larg=0.085):
    n = 9
    linhas = []
    for i, t in enumerate((0.0, 0.2, 0.33, 0.5, 0.66, 0.83, 0.88, 0.93, 0.97, 1.0)):
        sai = 0.17 * max(0.0, (t - 0.84) / 0.16) ** 2
        w = larg * (0.62 if t < 0.02 else 1.0 - 0.22 * math.sin(math.pi * t) if t < 0.88 else 0.98 - 0.75 * (t - 0.88) / 0.12)
        linhas.append([(x + a * w / 2, y + comp * t, z + sai + b) for a, b in ((-1, 0), (1, 0), (1, 0.017), (-1, 0.017))])
    for i in range(3):
        k0, k1 = ((0, 3), (3, 6), (6, n))[i]
        p.aneis(linhas[k0:k1 + 1], (cor, faixa, cor)[i], (k0 == 0, k1 == n), em=em)
    p.bloco(x - 0.035, y + comp * 0.4, z + 0.016, x + 0.035, y + comp * 0.47, z + 0.07, 'Black', 0.008, em)
    p.bloco(x - 0.032, y + comp * 0.52, z + 0.016, x + 0.032, y + comp * 0.565, z + 0.085, 'SteelGrayLight', 0.008, em)


def bastao(p, a, b, cor):
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    p.cano([a, b], 0.011, 'SteelGrayLight', 6)
    p.cano([b - d * 0.13, b], 0.019, cor, 7)
    c = a + d * 0.09
    lado = d.orthogonal().normalized()
    outro = d.cross(lado)
    p.aneis([[c + (lado * math.cos(math.tau * k / 9) + outro * math.sin(math.tau * k / 9)) * r + d * h for k in range(9)] for r, h in ((0.02, 0.014), (0.052, 0.0), (0.02, -0.01))], 'Black')


@fino('tv_rack_esqui', 2.04, 0.60, 1.96, 'suporte de madeira com seis pares de esqui e bastões', fora=True, variantes=3)
def rackEsqui(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.96, 0.0, -0.24), (s * 0.96, 1.3, -0.06), 0.09, 0.07, 'WoodDark', 0.01)
        p.barra((s * 0.96, 0.05, 0.27), (s * 0.96, 1.05, -0.08), 0.08, 0.06, 'WoodDark', 0.01)
        p.bloco(s * 0.96 - 0.05, 0.0, -0.3, s * 0.96 + 0.05, 0.07, 0.3, 'WoodDark', 0.012)
    p.bloco(-1.02, 1.1, -0.115, 1.02, 1.2, -0.05, 'PlankLight', 0.012)
    p.bloco(-0.92, 0.07, 0.02, 0.92, 0.12, 0.26, 'PlankDark', 0.012)
    p.bloco(-0.92, 0.12, 0.23, 0.92, 0.17, 0.26, 'WoodDark')
    for k in range(6):
        x = -0.78 + k * 0.31
        cor, faixa = coresEsqui[(k + i * 2) % 6]
        comp = 1.62 + 0.05 * ((k * 3 + i) % 5)
        with p.frame(x, 0.125, 0.16, 0, 0, 0):
            with p.frame(0, 0, 0, 0, -6.4):
                for s in (-1, 1): esqui(p, s * 0.049, 0, 0, comp, cor, faixa)
                p.bloco(-0.1, comp * 0.62, -0.012, 0.1, comp * 0.62 + 0.035, 0.03, 'Black', 0.006, 'd')
        for s in (-1, 1): p.cano([(x + s * 0.03 + 0.155, 1.195, -0.085), (x + s * 0.03 + 0.155, 1.205, 0.02)], 0.008, 'SteelGrayDark', 5, em='d')
        if k < 5: bastao(p, (x + 0.155, 0.125, 0.12), (x + 0.155, 1.3, 0.0), faixa)


@fino('tv_esquis_neve', 0.82, 0.84, 1.79, 'par de esquis e bastões fincados num montinho de neve', fora=True, variantes=3)
def esquisNeve(p, rng, i):
    p.torno([(0.42, 0.0), (0.4, 0.06), (0.27, 0.14), (0.12, 0.18), (0.02, 0.19)], 'Snow', 14)
    cor, faixa = coresEsqui[(i * 2) % 6]
    for s in (-1, 1):
        with p.frame(s * 0.1, 0.02, s * 0.02, 0, 0, s * 8): esqui(p, 0, 0, 0, 1.78, cor, faixa)
    bastao(p, (-0.3, 0.02, 0.05), (-0.36, 1.18, 0.02), faixa), bastao(p, (0.3, 0.02, 0.02), (0.38, 1.16, 0.06), faixa)


def bota(p, x, y, z, yaw, cor, fecho='EyeWhite'):
    with p.frame(x, y, z, yaw):
        p.aneis([[(u * w, h, c + v * d) for u, v in cantosFina(1, 1, 0.3, 1)] for h, w, d, c in ((0.0, 0.1, 0.29, 0.02), (0.03, 0.105, 0.3, 0.02), (0.075, 0.105, 0.29, 0.015), (0.12, 0.1, 0.2, -0.03), (0.19, 0.105, 0.155, -0.045), (0.3, 0.115, 0.15, -0.03), (0.33, 0.1, 0.13, -0.028))], cor, liso=True)
        p.aneis([[(u * w, h, c + v * d) for u, v in cantosFina(1, 1, 0.3, 1)] for h, w, d, c in ((0.325, 0.085, 0.11, -0.028), (0.36, 0.09, 0.115, -0.028), (0.365, 0.07, 0.09, -0.028))], 'Black', liso=True)
        for h, c in ((0.105, 0.09), (0.2, 0.034), (0.275, 0.046)): p.bloco(-0.045, h - 0.011, c - 0.02, 0.058, h + 0.011, c + 0.014, fecho, 0.0, 'd')


@fino('tv_estante_botas', 1.71, 0.40, 1.92, 'estante de aluguel com botas de esqui e capacetes', variantes=2)
def estanteBotas(p, rng, i):
    for s in (-1, 1): p.bloco(s * 0.83 - 0.025, 0, -0.2, s * 0.83 + 0.025, 1.7, 0.2, 'PlankDark', 0.008)
    p.bloco(-0.81, 0.1, -0.2, 0.81, 1.68, -0.18, 'WoodDark')
    for k in range(4): p.bloco(-0.806, 0.1 + 0.5 * k, -0.18, 0.806, 0.135 + 0.5 * k, 0.2, 'PlankLight', 0.006)
    cores = ('HullRed', 'BossReserved05', 'Black', 'EyeWhite', 'JumpOrange', 'TrinitMid')
    for k in range(3):
        for j in range(5):
            if (j + k * 2 + i) % 7 == 6: continue
            c = cores[(j + k * 2 + i) % 6]
            for s in (-1, 1): bota(p, -0.64 + j * 0.32 + s * 0.066, 0.136 + 0.5 * k, 0.02, rng.uniform(-5, 5), c, 'SteelGrayLight' if c == 'EyeWhite' else 'EyeWhite')
    for j in range(5):
        x, c = -0.62 + j * 0.31, cores[(j * 2 + i) % 6]
        p.torno([(0.105, 1.64), (0.125, 1.7), (0.125, 1.78), (0.1, 1.86), (0.05, 1.905), (0.004, 1.915)], c, 14, (x, 0, 0.0))
        p.cano([(x + math.sin(a) * 0.129, 1.735, math.cos(a) * 0.129) for a in (-1.2, -0.7, 0, 0.7, 1.2)], 0.03, 'Black', 6, em='d'), p.cano([(x + math.sin(a) * 0.142, 1.735, math.cos(a) * 0.142) for a in (-0.7, -0.35, 0, 0.35, 0.7)], 0.022, 'LumeCyan', 6, em='d')


@fino('tv_treno', 0.59, 1.37, 0.45, 'trenó de madeira com ferro curvo e corda', fora=True, variantes=2)
def treno(p, rng, i):
    for s in (-1, 1):
        x = s * 0.27
        pts = suaveFina([(x, 0.03, -0.66), (x, 0.02, -0.2), (x, 0.03, 0.35), (x, 0.13, 0.58), (x, 0.32, 0.66), (x, 0.41, 0.55)], 3)
        varreFina(p, pts, 0.045, 0.045, 'WoodLight')
        varreFina(p, [q - Vector((0, 0.026, 0)) if k < 9 else q + Vector((0, -0.012, 0.024)) for k, q in enumerate(pts[:12])], 0.03, 0.012, 'SteelGrayDark')
        for z in (-0.48, -0.05, 0.36): p.barra((x, 0.04, z), (x * 0.92, 0.285, z - 0.02), 0.035, 0.035, 'WoodDark', 0.006)
        p.bloco(x * 0.92 - 0.025, 0.265, -0.62, x * 0.92 + 0.025, 0.3, 0.47, 'WoodDark', 0.006)
    for z in (-0.5, -0.07, 0.34): p.bloco(-0.27, 0.235, z - 0.022, 0.27, 0.27, z + 0.022, 'WoodDark', 0.006)
    for k in range(5): p.bloco(-0.265 + k * 0.108, 0.3, -0.68, -0.265 + k * 0.108 + 0.092, 0.325, 0.5, ('PlankLight', 'HullRed', 'PlankLight', 'HullRed', 'PlankLight')[k] if i else 'PlankLight', 0.007)
    p.cano([(-0.27, 0.41, 0.55), (0.27, 0.41, 0.55)], 0.018, 'WoodDark', 7)
    p.cano(suaveFina([(-0.2, 0.41, 0.56), (-0.17, 0.2, 0.68), (0.0, 0.345, 0.42), (0.17, 0.2, 0.68), (0.2, 0.41, 0.56)], 3), 0.009, 'Rope', 5)


@fino('tv_bandeira', 0.61, 0.15, 1.70, 'bandeirinha de pista em vara flexível', fora=True, solido=None, variantes=3)
def bandeira(p, rng, i):
    cor = ('HullRed', 'BossReserved05', 'JumpOrange')[i]
    p.torno([(0.075, 0.0), (0.055, 0.05), (0.02, 0.09)], 'Snow', 9)
    p.cano([(0, 0.02, 0), (0.0, 1.0, 0), (0.012, 1.7, 0)], [0.018, 0.016, 0.012], cor, 7)
    malhaFina(p, lambda u, v: (0.008 + 0.52 * u * (1 - 0.12 * abs(v - 0.5)), 1.2 + 0.42 * v * (1 - 0.3 * u) + 0.06 * u, 0.045 * math.sin(u * 5.2 + v * 0.8) * u), 7, 2, cor, 0.008)


def paredeDe(p, cont, y0, y1, esp, cor, em='k', desl=0.0):
    n = len(cont)
    linhas = []
    for i, (x, z) in enumerate(cont):
        a, b = Vector(cont[max(0, i - 1)]), Vector(cont[min(n - 1, i + 1)])
        d = (b - a).normalized()
        f = Vector((d.y, -d.x))
        if f.x * x + f.y * z < 0: f = -f
        linhas.append([(x + f.x * q, y, z + f.y * q) for q, y in ((desl, y0), (desl, y1), (desl - esp, y1), (desl - esp, y0))])
    p.aneis(linhas, cor, em=em)


def cabineDe(p, cor, faixa, aberta=False, haste=4.1, numero='7'):
    w, d = 2.06, 2.5
    volta = cantosFina(w, d, 0.42, 5)
    fecha_ = lambda e, y: [(x * e, y, z * e) for x, z in volta]
    p.aneis([fecha_(0.86, 0.0), fecha_(0.97, 0.05), fecha_(0.985, 0.13)], 'SteelGrayDark', em='k')
    porta = 0.62
    anel = []
    m = len(volta)
    for i in range(m):
        a, b = Vector(volta[i]), Vector(volta[(i + 1) % m])
        q = max(1, round((b - a).length / 0.5))
        anel += [tuple(a.lerp(b, k / q)) for k in range(q)]
    direita = [q for q in anel if q[0] > w / 2 - 0.02 and abs(q[1]) < d / 2 - 0.43]
    resto = [q for q in anel if q not in direita]
    ordenado = sorted(resto, key=lambda q: (math.atan2(q[1], -q[0])))
    ordenado = [(w / 2, -porta)] + [q for q in ordenado if not (q[0] > w / 2 - 0.02 and abs(q[1]) < porta)] + [(w / 2, porta)]
    paredeDe(p, ordenado, 0.12, 0.92, 0.06, cor)
    paredeDe(p, ordenado, 0.92, 1.0, 0.075, faixa, desl=0.012)
    paredeDe(p, ordenado, 1.0, 2.1, 0.016, 'Glass', 'v', -0.022)
    paredeDe(p, ordenado, 2.1, 2.36, 0.06, cor)
    for x, z in ((w / 2 - 0.03, porta), (w / 2 - 0.03, -porta), (w / 2 - 0.13, d / 2 - 0.13), (w / 2 - 0.13, -d / 2 + 0.13), (-w / 2 + 0.13, d / 2 - 0.13), (-w / 2 + 0.13, -d / 2 + 0.13), (-w / 2 + 0.032, 0)): p.bloco(x - 0.034, 0.98, z - 0.034, x + 0.034, 2.12, z + 0.034, 'EyeWhite', 0.008)
    p.bloco(w / 2 - 0.06, 2.12, -porta, w / 2, 2.36, porta, cor)
    for s in (-1, 1):
        k0, k1 = (0.0, porta) if s > 0 else (-porta, 0.0)
        z = s * (porta + 0.02) if aberta else 0.0
        x = w / 2 + 0.05 if aberta else w / 2 + 0.012
        p.bloco(x - 0.022, 0.14, k0 + z + 0.004, x + 0.022, 1.0, k1 + z - 0.004, cor, 0.008)
        for a, b, c, e in ((k0, k0 + 0.06, 1.0, 2.08), (k1 - 0.06, k1, 1.0, 2.08), (k0, k1, 2.08, 2.16)): p.bloco(x - 0.02, c, a + z + 0.004, x + 0.02, e, b + z - 0.004, 'EyeWhite')
        p.bloco(x - 0.006, 1.0, k0 + z + 0.05, x + 0.006, 2.09, k1 + z - 0.05, 'Glass', 0, 'v')
        p.cano([(x + 0.02, 0.85, z + s * 0.1), (x + 0.055, 0.87, z + s * 0.1), (x + 0.055, 1.13, z + s * 0.1), (x + 0.02, 1.15, z + s * 0.1)], 0.012, 'SteelGrayDark', 6, 0.02, em='d')
    p.bloco(w / 2 + 0.0, 2.16, -porta * (2.05 if aberta else 1.05), w / 2 + 0.085, 2.23, porta * (2.05 if aberta else 1.05), 'SteelGrayDark', 0.01)
    p.aneis([fecha_(1.0, 2.33), fecha_(1.035, 2.36), fecha_(1.035, 2.42), fecha_(0.93, 2.52), fecha_(0.6, 2.6), fecha_(0.2, 2.62)], faixa, liso=True)
    for s in (-1, 1):
        p.bloco(-0.74, 0.44, s * 1.02 - 0.17, 0.62, 0.5, s * 1.02 + 0.17, 'WoodLight', 0.012), p.bloco(-0.74, 0.12, s * 1.02 - 0.03, 0.62, 0.44, s * 1.02 + 0.03, 'SteelGrayDark')
        p.barra((-0.7, 0.62, s * 1.165), (0.6, 0.62, s * 1.165), 0.03, 0.2, 'WoodLight', 0.0)
        for x in (-0.5, 0.0, 0.5): p.bloco(x - 0.02, 0.13, s * 1.17 - 0.015, x + 0.02, 0.74, s * 1.17 + 0.015, 'SteelGrayDark', em='d')
    with p.frame(-w / 2 + 0.0, 0.56, 0, -90): p.texto('VALE BRANCO', (0, 0, 0.004), 0.17, faixa, largura=1.4), p.texto(numero, (0, -0.24, 0.004), 0.2, faixa)
    p.bloco(-0.2, 2.58, -0.32, 0.2, 2.72, 0.32, 'SteelGrayDark', 0.02)
    p.cano([(0, 2.66, 0), (0.36, 3.0, 0), (0.4, haste - 0.5, 0), (0.02, haste - 0.16, 0)], 0.06, 'EyeWhite', 9, 0.18)
    for s in (-1, 1): p.cano([(0, 2.7, s * 0.24), (0.2, 2.92, s * 0.03)], 0.028, 'SteelGrayDark', 6)
    p.bloco(-0.085, haste - 0.24, -0.24, 0.085, haste + 0.02, 0.24, 'SteelGrayDark', 0.02), p.bloco(-0.07, haste + 0.02, -0.17, 0.07, haste + 0.07, 0.17, 'JumpOrange', 0.015)


@fino('tv_cabine', 2.23, 2.60, 4.18, 'cabine fechada do teleférico; o cabo passa a 4,1 m do fundo', fora=True, variantes=3, centra='')
def cabine(p, rng, i): cabineDe(p, *(('HullRed', 'EyeWhite'), ('BlossomYellow', 'SteelGrayDark'), ('BossReserved05', 'EyeWhite'))[i], numero=('3', '7', '12')[i])


@fino('tv_cabine_aberta', 2.3, 2.6, 4.18, 'cabine do teleférico de porta aberta, dá para entrar', fora=True, variantes=2, centra='', solido=[(-1.03, 0, -1.25, 1.03, 0.13, 1.25), (-1.05, 0.1, -1.27, -0.96, 2.4, 1.27), (-1.03, 0.1, -1.27, 1.0, 2.4, -1.17), (-1.03, 0.1, 1.17, 1.0, 2.4, 1.27), (0.96, 0.1, 0.62, 1.12, 2.4, 1.25), (0.96, 0.1, -1.25, 1.12, 2.4, -0.62), (-1.03, 2.36, -1.25, 1.03, 2.62, 1.25), (-0.74, 0.1, 0.86, 0.62, 0.5, 1.2), (-0.74, 0.1, -1.2, 0.62, 0.5, -0.86)])
def cabineAberta(p, rng, i): cabineDe(p, *(('JumpOrange', 'EyeWhite'), ('HullRed', 'EyeWhite'))[i], aberta=True, numero=('9', '1')[i])


def rodaCanal(p, c, r, larg, cor, eixo='x', raios=6, n=24):
    c = Vector(c)
    p.laco([[c + {'x': Vector((h, math.cos(a) * q, math.sin(a) * q)), 'y': Vector((math.cos(a) * q, h, math.sin(a) * q))}[eixo] for a in [math.tau * s / n for s in range(n)]] for q, h in ((r * 0.86, -larg / 2), (r, -larg / 2), (r * 0.95, -larg * 0.14), (r * 0.95, larg * 0.14), (r, larg / 2), (r * 0.86, larg / 2))], cor)
    p.torno([(r * 0.2, -larg * 0.7), (r * 0.22, 0), (r * 0.2, larg * 0.7)], 'SteelGrayDark', 12, c, eixo)
    for k in range(raios):
        a = math.tau * k / raios
        v = {'x': Vector((0, math.cos(a), math.sin(a))), 'y': Vector((math.cos(a), 0, math.sin(a)))}[eixo]
        p.barra(c + v * r * 0.15, c + v * r * 0.89, larg * 0.5, larg * 0.5, cor)


@fino('tv_roda_teleferico', 4.80, 4.10, 5.60, 'roda motriz do teleférico no cavalete; o cabo passa a 4,12 m, em x de 1,6 para cada lado', centra='', solido=[(s * 2.2 - 0.13, 0, z * 1.8 - 0.13, s * 2.2 + 0.13, 5.4, z * 1.8 + 0.13) for s in (-1, 1) for z in (-1, 1)] + [(-1.7, 3.9, -1.7, 1.7, 5.5, 1.7)])
def rodaTeleferico(p, rng, i):
    for s in (-1, 1):
        for z in (-1.8, 1.8):
            p.bloco(s * 2.2 - 0.1, 0.06, z - 0.1, s * 2.2 + 0.1, 5.0, z + 0.1, 'JumpOrange', 0.015)
            p.bloco(s * 2.2 - 0.2, 0.0, z - 0.2, s * 2.2 + 0.2, 0.07, z + 0.2, 'SteelGrayDark', 0.01)
            for a in (-1, 1):
                for b in (-1, 1): p.torno([(0.022, 0.07), (0.018, 0.1)], 'SteelGrayLight', 6, (s * 2.2 + a * 0.15, 0, z + b * 0.15), em='d')
        p.bloco(s * 2.2 - 0.11, 5.0, -2.05, s * 2.2 + 0.11, 5.24, 2.05, 'JumpOrange', 0.015)
        p.barra((s * 2.2, 3.9, -1.75), (s * 2.2, 5.02, -0.7), 0.1, 0.1, 'JumpOrange'), p.barra((s * 2.2, 3.9, 1.75), (s * 2.2, 5.02, 0.7), 0.1, 0.1, 'JumpOrange')
    for z in (-0.42, 0.42): p.bloco(-2.12, 5.0, z - 0.09, 2.12, 5.22, z + 0.09, 'JumpOrange', 0.012)
    p.bloco(-0.5, 5.2, -0.6, 0.5, 5.27, 0.6, 'SteelGrayDark', 0.01)
    p.torno([(0.36, 5.27), (0.4, 5.32), (0.4, 5.5), (0.3, 5.6)], 'BossReserved05', 16)
    p.torno([(0.11, 3.82), (0.12, 3.86), (0.12, 5.27)], 'SteelGrayLight', 14)
    p.torno([(0.2, 3.82), (0.2, 3.88)], 'SteelGrayDark', 12)
    rodaCanal(p, (0, 4.12, 0), 1.6, 0.2, 'BlossomYellow', 'y', 8, 40)


@fino('tv_polias_saida', 3.46, 1.56, 0.36, 'dois trens de roldanas presos na viga; o cabo passa a 0,4 m acima da base, em x de 1,6', centra='', solido=None)
def poliasSaida(p, rng, i): trens(p, 0.2, 1.6, 0.0)


def trens(p, y, x0, teto):
    for s in (-1, 1):
        x = s * x0
        for k in range(4): rodaCanal(p, (x, y - 0.02, -0.6 + k * 0.4), 0.18, 0.1, 'SteelGrayLight', 'x', 5, 16)
        for q in (-1, 1):
            p.bloco(x + q * 0.1 - 0.018, y - 0.09, -0.72, x + q * 0.1 + 0.018, y + 0.05, 0.72, 'JumpOrange', 0.0)
        for k in range(4): p.cano([(x - 0.13, y - 0.02, -0.6 + k * 0.4), (x + 0.13, y - 0.02, -0.6 + k * 0.4)], 0.025, 'SteelGrayDark', 7)


def torreDe(p, i, topo):
    y1 = topo - 0.72
    p.aneis([[(x * w, y, z * w) for x, z in cantosFina(1, 1, 0.12, 2)] for y, w in ((0.0, 1.9), (0.16, 1.9), (0.3, 1.7))], 'Concrete')
    p.torno([(0.44, 0.3), (0.44, 0.38), (0.34, 0.4), (0.24, y1 - 0.1), (0.24, y1 + 0.1)], 'EyeWhite', 14)
    for k in range(8): p.torno([(0.035, 0.38), (0.03, 0.46)], 'SteelGrayDark', 6, (math.cos(math.tau * k / 8) * 0.39, 0, math.sin(math.tau * k / 8) * 0.39), em='d')
    raio = lambda y: 0.34 - 0.1 * (y - 0.4) / (y1 - 0.5)
    for y in (2.2, 2.7, 3.2): p.torno([(raio(y - 0.02) + 0.006, y - 0.02), (raio(y + 0.22) + 0.006, y + 0.22)], 'HullRed', 14)
    p.bloco(-2.25, y1 - 0.02, -0.13, 2.25, y1 + 0.26, 0.13, 'EyeWhite', 0.02)
    for s in (-1, 1):
        p.barra((s * 0.2, y1 - 0.8, 0), (s * 1.15, y1, 0), 0.12, 0.12, 'EyeWhite')
        p.bloco(s * 1.6 - 0.14, y1 + 0.24, -0.1, s * 1.6 + 0.14, y1 + 0.5, 0.1, 'SteelGrayDark', 0.015)
        p.cano([(s * 0.17, 0.32, -0.62), (s * 0.17, y1 - 0.05, -0.46)], 0.02, 'SteelGrayDark', 6)
    trens(p, topo - 0.2, 1.6, 0)
    fim = lambda y: -0.62 + 0.16 * (y - 0.32) / (y1 - 0.37)
    for k in range(int((y1 - 0.9) / 0.33)): p.cano([(-0.17, 0.6 + k * 0.33, fim(0.6 + k * 0.33)), (0.17, 0.6 + k * 0.33, fim(0.6 + k * 0.33))], 0.014, 'SteelGrayDark', 5, em='d')
    for y in (1.0, y1 * 0.5, y1 - 0.9): p.barra((0, y, -0.2), (0, y, fim(y)), 0.05, 0.05, 'SteelGrayDark'), p.bloco(-0.19, y - 0.02, fim(y) - 0.02, 0.19, y + 0.02, fim(y) + 0.02, 'SteelGrayDark')
    with p.frame(0, 1.55, 0.315): p.bloco(-0.24, -0.24, -0.06, 0.24, 0.24, 0.02, 'BlossomYellow', 0.01), p.texto(str(1 + i), (0, 0, 0.024), 0.3, 'Black')


@fino('tv_torre', 4.50, 1.90, 6.1, 'torre do teleférico com roldanas; o cabo passa a 6 m, em x de 1,6', fora=True, centra='', variantes=2, solido=[(-0.4, 0, -0.4, 0.4, 5.5, 0.4), (-0.95, 0, -0.95, 0.95, 0.3, 0.95)])
def torreTeleferico(p, rng, i): torreDe(p, i, 6.0)


@fino('tv_motor', 2.82, 1.40, 1.72, 'motor, redutor de engrenagens e freio do teleférico', centra='xz', solido='caixa')
def motorTeleferico(p, rng, i):
    for z in (-0.55, 0.55): p.bloco(-1.4, 0, z - 0.09, 1.4, 0.16, z + 0.09, 'SteelGrayDark', 0.012)
    for x in (-1.1, 0.0, 1.1): p.bloco(x - 0.08, 0.02, -0.7, x + 0.08, 0.14, 0.7, 'SteelGrayDark')
    motor_eletrico(p, -0.95, 0.62, 0.0, 0.36, 0.9, 'BossReserved05', 'x')
    p.bloco(-1.3, 0.16, -0.3, -0.55, 0.32, 0.3, 'SteelGrayDark', 0.02)
    p.cano([(-0.6, 0.62, 0), (0.1, 0.62, 0)], 0.055, 'SteelGrayLight', 10)
    p.torno([(0.3, -0.35), (0.3, -0.31)], 'SteelGrayLight', 20, (0, 0.62, 0), 'x')
    p.bloco(-0.42, 0.72, -0.12, -0.24, 0.98, 0.12, 'HullRed', 0.02)
    p.bloco(0.0, 0.16, -0.5, 0.95, 1.1, 0.5, 'TrinitMid', 0.05), p.bloco(0.1, 1.09, -0.4, 0.85, 1.2, 0.4, 'TrinitDark', 0.03)
    for x in (0.07, 0.88):
        for z in (-0.4, 0.0, 0.4): p.torno([(0.024, 1.1), (0.02, 1.125)], 'SteelGrayLight', 6, (x, 0, z), em='d')
    p.cano([(0.9, 0.62, 0), (1.25, 0.62, 0)], 0.06, 'SteelGrayLight', 10)
    engrenagem(p, (1.16, 0.62, 0), 0.44, 22, 0.12, 'JumpOrange', 'x')
    for z in (-0.12, 0.12): p.bloco(1.26, 0.16, z - 0.05, 1.36, 0.74, z + 0.05, 'SteelGrayDark')
    p.bloco(1.25, 0.54, -0.17, 1.37, 0.7, 0.17, 'SteelGrayDark', 0.01)
    p.cano([(-1.25, 0.98, 0.1), (-1.25, 1.4, 0.1), (0.3, 1.4, 0.1), (0.3, 1.19, 0.1)], 0.03, 'Black', 7, 0.12)
    p.cano([(0.65, 1.19, -0.15), (0.65, 1.6, -0.15)], 0.05, 'SteelGrayDark', 8), p.torno([(0.08, 1.58), (0.08, 1.68), (0.03, 1.72)], 'BlossomYellow', 10, (0.65, 0, -0.15))
    p.cano([(0.36, 0.95, 0.5), (0.36, 0.95, 0.6)], 0.1, 'EyeWhite', 14), p.barra((0.36, 0.95, 0.605), (0.41, 1.0, 0.605), 0.012, 0.008, 'HullRed', em='d')


@fino('lareira_redonda_vale', 2.8, 2.8, 6.62, 'lareira redonda de pedra com coifa de cobre até o teto do saguão', centra='', solido=[(-1.1, 0, -1.1, 1.1, 0.62, 1.1), (-0.45, 0.6, -0.45, 0.45, 6.4, 0.45)], frente=0.9)
def lareiraRedonda(p, rng, i):
    p.torno([(1.36, 0.0), (1.4, 0.03), (1.4, 0.14), (1.34, 0.17)], 'CastleStoneDark', 28)
    n = 14
    for fila in range(2):
        for k in range(n):
            a0, a1 = math.tau * (k + fila * 0.5) / n + 0.012, math.tau * (k + 1 + fila * 0.5) / n - 0.012
            y0, y1 = 0.17 + fila * 0.2, 0.36 + fila * 0.2
            cor = ('CastleStone', 'StoneBlockDark', 'CastleStoneDark', 'StoneBlock')[(k * 5 + fila * 3) % 4]
            sai = 1.17 + 0.02 * ((k * 7 + fila) % 3)
            q = lambda a, r, y: (math.sin(a) * r, y, math.cos(a) * r)
            m = (a0 + a1) / 2
            p.aneis([[q(a, r, y) for a, r in ((a0, 0.8), (a0, sai), (m, sai + 0.02), (a1, sai), (a1, 0.8))] for y in (y0, y1)], cor)
    p.laco([[(math.sin(math.tau * s / 28) * r, y, math.cos(math.tau * s / 28) * r) for s in range(28)] for r, y in ((0.78, 0.5), (0.78, 0.65), (1.28, 0.65), (1.3, 0.6), (1.28, 0.55), (0.9, 0.5))], 'CastleStoneLight')
    p.torno([(0.82, 0.3), (0.82, 0.5), (0.6, 0.56), (0.02, 0.6)], 'BasaltDark', 20)
    for k in range(6):
        a = math.tau * k / 6 + 0.2
        p.cano([(math.cos(a) * 0.5, 0.6, math.sin(a) * 0.5), (-math.cos(a) * 0.12, 0.72 + 0.05 * (k % 3), -math.sin(a) * 0.12)], [0.075, 0.065], 'BarkDark', 8)
    for k in range(9): p.bola((math.cos(k * 2.4) * 0.05 * k, 0.6, math.sin(k * 2.4) * 0.05 * k), 0.06, ('HotSpark', 'JumpOrange')[k % 2], 0, 'g', seed=k)
    p.aneis([[(math.sin(math.tau * s / 24) * r, y, math.cos(math.tau * s / 24) * r) for s in range(24)] for r, y in ((1.0, 1.98), (1.22, 1.9), (1.26, 1.93), (1.26, 2.08), (1.1, 2.24), (0.72, 2.75), (0.42, 3.4), (0.34, 4.0), (0.34, 6.62))], 'BrassDark', liso=True)
    p.torno([(0.94, 1.99), (0.3, 2.6)], 'Black', 20)
    for k in range(12):
        a = math.tau * k / 12
        p.bola((math.sin(a) * 1.262, 2.0, math.cos(a) * 1.262), 0.026, 'AgedGold', 0, 'd')
    for y in (4.0, 5.1, 6.1): p.torno([(0.35, y - 0.05), (0.375, y - 0.03), (0.375, y + 0.03), (0.35, y + 0.05)], 'AgedGold', 20)
    for k in range(3):
        a = math.tau * k / 3 + 0.5
        p.cano([(math.sin(a) * 1.05, 0.65, math.cos(a) * 1.05), (math.sin(a) * 1.13, 2.0, math.cos(a) * 1.13)], 0.035, 'SteelGrayDark', 8)


gelos = ('Ice', 'GlacierIce', 'Ice')


@fino('tv_bar_gelo', 4.37, 2.24, 1.32, 'balcão curvo esculpido em gelo com copos e garrafas presas dentro', fora=True, centra='', solido=[(-0.95, 0, 0.42, 0.95, 1.12, 1.15), (0.9, 0, 0.0, 1.75, 1.12, 0.95), (-1.75, 0, 0.0, -0.9, 1.12, 0.95), (1.55, 0, -0.75, 2.25, 1.12, 0.3), (-2.25, 0, -0.75, -1.55, 1.12, 0.3)])
def barGelo(p, rng, i):
    n = 9
    ang = lambda k: math.radians(-68 + 136 * k / n)
    q = lambda a, r, y: (math.sin(a) * r * 1.12, y, math.cos(a) * r - 0.98)
    for k in range(n):
        a0, a1 = ang(k) + 0.006, ang(k + 1) - 0.006
        p.aneis([[q(a, r + f, y) for a, r, f in ((a0, 1.5, -e), (a0, 1.98, e), ((a0 + a1) / 2, 2.0, e), (a1, 1.98, e), (a1, 1.5, -e))] for y, e in ((0.0, 0.05), (0.1, 0.05), (0.16, 0.0), (0.96, 0.0))], gelos[k % 3], em='k')
        c = (a0 + a1) / 2
        for s, h in ((-0.045, 0.34), (0.045, 0.52)): p.aneis([[q(c + s + w, 1.985 + f, y) for w, f in ((-0.026, 0.0), (0, 0.045), (0.026, 0.0))] for y in (0.26, h, 0.86)], 'GlacierBlue' if s < 0 else 'EyeWhite', em='d')
    linhas = [[q(ang(k * n / 18), r, y) for r, y in ((1.42, 0.96), (1.42, 1.1), (1.46, 1.13), (2.06, 1.13), (2.1, 1.1), (2.1, 1.0), (2.06, 0.96))] for k in range(19)]
    p.aneis(linhas, 'Ice')
    p.aneis([[q(ang(k * n / 18), r, y) for r, y in ((1.5, 1.131), (1.5, 1.14), (2.0, 1.14), (2.0, 1.131))] for k in range(19)], 'EyeWhite', em='d')
    for k, g in enumerate((0.7, 1.6, 2.4, 3.8, 5.2, 6.3, 7.5, 8.3)):
        x, _, z = q(ang(g), 1.8 - 0.12 * (k % 2), 0)
        cor = ('LumeCyan', 'HotSpark', 'BlossomPink', 'LumeTeal')[k % 4]
        if k % 3 < 2:
            p.torno([(0.032, 1.14), (0.03, 1.15), (0.007, 1.16), (0.007, 1.22), (0.045, 1.27), (0.05, 1.32)], 'Ice', 10, (x, 0, z), em='d'), p.torno([(0.012, 1.235), (0.046, 1.29)], cor, 10, (x, 0, z), em='g')
        else: p.torno([(0.042, 1.14), (0.042, 1.2), (0.046, 1.27)], cor, 10, (x, 0, z), em='g')


@fino('tv_banco_gelo', 0.52, 0.52, 0.8, 'banqueta de gelo com pelego', fora=True, variantes=2)
def bancoGelo(p, rng, i):
    p.aneis([[(x * w, y, z * w) for x, z in cantosFina(1, 1, 0.12, 2)] for y, w in ((0.0, 0.46), (0.06, 0.46), (0.36, 0.3), (0.6, 0.44), (0.7, 0.44))], gelos[i], liso=False)
    almofadao(p, [(math.cos(math.tau * k / 14) * (0.23 + 0.03 * (k % 2)), math.sin(math.tau * k / 14) * (0.23 + 0.03 * (k % 2))) for k in range(14)], 0.69, 0.08, ('Bone', 'BarkLight')[i])


@fino('tv_prateleira_gelo', 3.0, 0.62, 2.5, 'fundo de bar em arco de gelo com garrafas e letreiro', fora=True, solido='caixa', frente=0.9)
def prateleiraGelo(p, rng, i):
    p.bloco(-1.45, 0, -0.3, 1.45, 0.72, 0.28, 'Ice', 0.03)
    for s in (-1, 1): p.bloco(s * 1.24 - 0.2, 0.72, -0.28, s * 1.24 + 0.2, 1.72, 0.2, 'GlacierIce', 0.03)
    p.bloco(-1.05, 0.72, -0.28, 1.05, 1.74, -0.14, 'GlacierBlue')
    n = 12
    arco = [(math.cos(math.pi * k / n) * 1.45, 1.7 + math.sin(math.pi * k / n) * 0.78) for k in range(n + 1)]
    p.prisma(arco, 'z', -0.28, 0.2, 'Ice', encolhe=0.02)
    p.texto('ZERO GRAU', (0, 2.04, 0.205), 0.27, 'LumeCyan', em='g', largura=2.0)
    for y in (1.14,): p.bloco(-1.05, y, -0.2, 1.05, y + 0.05, 0.16, 'Ice')
    for fila, y in enumerate((0.72, 1.19)):
        for k in range(8):
            x, c = -0.86 + k * 0.245 + rng.uniform(-0.02, 0.02), ('TrinitMid', 'HullRed', 'BossReserved05', 'BlossomYellow', 'EyeWhite', 'BarkDark')[(k * 5 + fila) % 6]
            h = 0.27 + 0.03 * ((k * 3 + fila) % 4)
            p.torno([(0.042, y), (0.045, y + 0.02), (0.045, y + h * 0.58), (0.018, y + h * 0.76), (0.016, y + h * 0.95), (0.02, y + h * 0.96), (0.02, y + h)], c, 10, (x, 0, -0.02)), p.torno([(0.0465, y + 0.06), (0.0465, y + h * 0.42)], 'Bone', 10, (x, 0, -0.02), em='d')


@fino('tv_coruja_gelo', 1.24, 0.98, 2.42, 'coruja das neves esculpida em gelo sobre pedestal', fora=True, solido='caixa')
def corujaGelo(p, rng, i):
    p.aneis([[(x * w, y, z * w) for x, z in cantosFina(1, 1, 0.16, 2)] for y, w in ((0, 0.96), (0.1, 0.96), (0.18, 0.8), (0.66, 0.74), (0.72, 0.86), (0.8, 0.86))], 'GlacierIce')
    corpo = [(0.8, 0.26, 0.24, 0.0), (0.92, 0.36, 0.32, 0.01), (1.2, 0.42, 0.36, 0.03), (1.5, 0.39, 0.33, 0.02), (1.72, 0.3, 0.27, 0.02), (1.82, 0.31, 0.28, 0.04), (2.0, 0.36, 0.31, 0.06), (2.16, 0.32, 0.28, 0.05), (2.28, 0.2, 0.18, 0.03), (2.33, 0.04, 0.04, 0.02)]
    p.aneis([[(math.cos(math.tau * s / 18) * w, y, c + math.sin(math.tau * s / 18) * d) for s in range(18)] for y, w, d, c in corpo], 'Ice', liso=True)
    for s in (-1, 1):
        for k, (comp, fora_) in enumerate(((1.0, 0.0), (0.74, 0.035), (0.46, 0.07))):
            def asa(u, v, comp=comp, fora_=fora_):
                y = 1.7 - 0.84 * comp * u
                larg = 0.42 - 0.9 * (y - 1.25) ** 2
                fim = 0.5 - abs(v - 0.5)
                a = (v - 0.58) * 1.55 * (1.0 - 0.55 * u ** 2)
                return (s * (larg * math.cos(a) + 0.03 + fora_ * (1 - 0.3 * u)), y - 0.1 * fim * u, 0.02 - 0.16 * u + larg * 0.86 * math.sin(a))
            malhaFina(p, asa if s > 0 else (lambda u, v, g=asa: g(u, 1 - v)), 7, 6, ('GlacierIce', 'Ice', 'EyeWhite')[k], 0.045)
        for r, y, c in ((0.135, -0.012, 'EyeWhite'), (0.075, 0.0, 'GlacierBlue')): p.torno([(r, 0.0), (r * 0.94, 0.03 + y), (0.01, 0.04 + y)], c, 16, (s * 0.145, 2.02, 0.33), 'z')
        p.torno([(0.04, 0.03), (0.027, 0.055), (0.004, 0.062)], 'LumeCyan', 10, (s * 0.145, 2.02, 0.33), 'z', em='g')
        p.aneis([[(s * (0.2 + 0.05 * t) + math.cos(math.tau * q / 6) * 0.085 * (1 - t), 2.2 + 0.24 * t, 0.06 + math.sin(math.tau * q / 6) * 0.07 * (1 - t)) for q in range(6)] for t in (0, 0.5, 0.94)], 'Ice')
        for k in (-1, 0, 1): p.cano([(s * 0.16 + k * 0.055, 0.88, 0.24), (s * 0.16 + k * 0.06, 0.86, 0.38), (s * 0.16 + k * 0.06, 0.8, 0.42)], [0.04, 0.035, 0.012], 'GlacierIce', 7)
    p.aneis([[(math.cos(math.tau * q / 6) * r, y + math.sin(math.tau * q / 6) * r * 1.3, z) for q in range(6)] for r, y, z in ((0.06, 1.93, 0.34), (0.045, 1.9, 0.43), (0.006, 1.83, 0.47))], 'GlacierBlue')
    for fila in range(4):
        for k in range(5 - fila % 2):
            a = math.radians((k - (4 - fila % 2) / 2) * 17)
            w, d = 0.42 - 0.02 * abs(fila - 1), 0.36 - 0.01 * abs(fila - 1)
            x, z, y = math.sin(a) * w, 0.025 + math.cos(a) * d, 1.16 + fila * 0.14
            p.aneis([[(x - 0.05 * e, y + h, z), (x, y + h - 0.045 * e, z + 0.026), (x + 0.05 * e, y + h, z), (x, y + h + 0.05 * e, z - 0.05)] for e, h in ((1.0, 0.0), (0.3, 0.03))], ('EyeWhite', 'GlacierIce')[(fila + k) % 2], em='d')
    p.texto('CORUJA', (0, 0.4, 0.396), 0.1, 'GlacierBlue', em='d', largura=0.44)


@fino('tv_pisa_neve', 4.1, 6.9, 3.05, 'máquina de pisar neve com esteiras, pá e rolo', fora=True, centra='', solido=[(-1.85, 0, -1.9, 1.85, 1.1, 1.9), (-1.05, 1.0, -0.3, 1.05, 2.95, 1.75), (-2.05, 0, 2.3, 2.05, 1.1, 3.2), (-1.9, 0, -3.3, 1.9, 0.75, -2.2)])
def pisaNeve(p, rng, i):
    for s in (-1, 1):
        x0, x1 = sorted((s * 0.86, s * 1.82))
        rodas = [(-1.45, 0.5, 0.36), (1.45, 0.52, 0.36), (-0.88, 0.36, 0.28), (-0.3, 0.36, 0.28), (0.3, 0.36, 0.28), (0.88, 0.36, 0.28)]
        for z, y, r in rodas:
            p.torno([(r * 0.7, 0), (r, 0.03), (r, 0.2), (r * 0.7, 0.23)], 'Black', 16, (s * 1.24 - 0.115, y, z), 'x'), p.torno([(r * 0.62, -0.02), (r * 0.5, 0.0), (r * 0.2, 0.03)], 'EyeWhite', 14, (s * 1.24 + s * 0.115 if s > 0 else s * 1.24 - 0.115 - 0.01, y, z), 'x')
        volta = []
        for k in range(9): volta.append((-1.45 - math.sin(math.pi * k / 8) * 0.45, 0.5 + math.cos(math.pi * k / 8) * 0.45))
        volta = volta[:7] + [(-1.0, 0.045), (1.0, 0.045)]
        for k in range(7): volta.append((1.45 + math.sin(math.pi * (k + 2) / 8) * 0.45, 0.52 - math.cos(math.pi * (k + 2) / 8) * 0.45))
        comp = sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(volta, volta[1:] + volta[:1]))
        p.laco([[(x, y + ny * e, z + nz * e) for x, e in ((x0, 0), (x1, 0), (x1, 0.035), (x0, 0.035))] for (z, y), (nz, ny) in ((q, ((q[0]) / 2.2, (q[1] - 0.5) / 0.5)) for q in volta)], 'Rubber')
        alvo, passo, feito = 0.12, comp / 30, 0.0
        for a, b in zip(volta, volta[1:] + volta[:1]):
            L = math.hypot(b[0] - a[0], b[1] - a[1])
            while alvo < feito + L:
                t = (alvo - feito) / L
                z, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
                g = math.degrees(math.atan2(-(b[1] - a[1]), b[0] - a[0]))
                with p.frame((x0 + x1) / 2, y, z, 0, g): p.bloco(-0.5, -0.035, -0.03, 0.5, 0.055, 0.03, 'SteelGrayLight', em='k')
                alvo += passo
            feito += L
        p.bloco(min(x0, x1) + 0.02, 1.02, -1.75, max(x0, x1), 1.1, 1.8, 'HullRed', 0.03)
        for z in (-1.3, 1.2): p.bloco(*((s * 0.8, 0.98, z - 0.05, s * 1.0, 1.05, z + 0.05) if s > 0 else (-1.0, 0.98, z - 0.05, -0.8, 1.05, z + 0.05)), 'SteelGrayDark')
    p.bloco(-0.86, 0.38, -1.9, 0.86, 1.05, 1.9, 'SteelGrayDark', 0.05)
    p.aneis([[(x * w, y, zc + z * d) for x, z in cantosFina(1, 1, 0.1, 2)] for y, w, d, zc in ((1.05, 1.9, 1.7, -1.05), (1.5, 1.9, 1.7, -1.05), (1.62, 1.8, 1.6, -1.05))], 'HullRed')
    for k in range(5): p.bloco(-0.6, 1.16 + k * 0.075, -1.925, 0.6, 1.2 + k * 0.075, -1.89, 'Black', em='d')
    cab = [(1.05, 2.0, 1.95, 0.72), (1.62, 2.08, 2.0, 0.72), (2.5, 1.86, 1.66, 0.62), (2.72, 1.8, 1.6, 0.6)]
    an = lambda f, y0=None: [[(x * (w + f), y, zc + z * (d + f)) for x, z in cantosFina(1, 1, 0.1, 2)] for y, w, d, zc in cab]
    base = an(0)
    p.aneis(base[:2], 'HullRed', liso=True), p.aneis(base[1:3], 'Glass', em='v'), p.aneis([base[2], base[3], [(x * 1.5, 2.8, 0.6 + z * 1.3) for x, z in cantosFina(1, 1, 0.1, 2)]], 'HullRed', liso=True)
    for x, z in ((1, 1), (-1, 1), (1, -1), (-1, -1), (1, 0.05), (-1, 0.05)):
        p.barra((x * 0.985, 1.6, 0.72 + z * 0.945), (x * 0.875, 2.52, 0.62 + z * 0.775), 0.075, 0.075, 'Black')
    p.bloco(-0.35, 1.2, 0.3, 0.35, 1.5, 0.7, 'Black', 0.05), p.bloco(-0.33, 1.5, 0.24, 0.33, 2.15, 0.38, 'Black', 0.05)
    p.cano([(0, 1.5, 1.3), (0, 1.85, 1.12)], 0.03, 'Black', 7), aro(p, (0, 1.87, 1.1), 0.17, 0.018, 'Black', 'y'), p.barra((-0.17, 1.87, 1.1), (0.17, 1.87, 1.1), 0.03, 0.03, 'Black')
    for x in (-0.7, -0.25, 0.25, 0.7): p.torno([(0.09, 0.0), (0.11, 0.06), (0.11, 0.09)], 'SteelGrayDark', 12, (x, 2.84, 1.12), 'z'), p.torno([(0.095, 0.085), (0.06, 0.105)], 'HotSpark', 12, (x, 2.84, 1.12), 'z', em='g'), p.bloco(x - 0.03, 2.72, 1.1, x + 0.03, 2.8, 1.18, 'SteelGrayDark')
    p.torno([(0.09, 2.78), (0.09, 2.86), (0.075, 2.98), (0.03, 3.03)], 'JumpOrange', 12, (0, 0, 0.3), em='g')
    p.cano([(0.8, 1.6, -0.55), (0.8, 2.6, -0.55), (0.8, 2.72, -0.68)], 0.065, 'SteelGrayLight', 10, 0.08)
    for s in (-1, 1):
        p.barra((s * 0.55, 0.62, 1.85), (s * 0.7, 0.5, 2.62), 0.13, 0.16, 'SteelGrayDark'), p.cano([(s * 0.3, 0.95, 1.85), (s * 0.42, 0.85, 2.74)], 0.05, 'SteelGrayLight', 9)
        p.barra((s * 0.6, 0.62, -1.85), (s * 0.6, 0.42, -2.6), 0.12, 0.14, 'SteelGrayDark')
        p.cano([(s * 1.02, 1.55, 1.55), (s * 1.42, 1.75, 1.7)], 0.02, 'Black', 6), p.bloco(s * 1.42 - 0.09, 1.72, 1.67, s * 1.42 + 0.09, 2.05, 1.73, 'Black', 0.015)
    perfil = [(2.98, 0.05), (2.76, 0.22), (2.66, 0.5), (2.68, 0.8), (2.82, 1.05)]
    def lam(u, v):
        k = v * (len(perfil) - 1)
        a, b = perfil[int(min(k, len(perfil) - 2))], perfil[int(min(k, len(perfil) - 2)) + 1]
        t = k - int(min(k, len(perfil) - 2))
        x = -2.0 + 4.0 * u
        return (x, a[1] + (b[1] - a[1]) * t, a[0] + (b[0] - a[0]) * t + 0.3 * max(0, abs(x) - 1.35) / 0.65)
    malhaFina(p, lam, 12, 4, 'HullRed', 0.05)
    for x in (-1.0, 0.0, 1.0): p.bloco(x - 0.04, 0.3, 2.56, x + 0.04, 0.9, 2.68, 'SteelGrayDark')
    p.bloco(-1.1, 0.42, 2.52, 1.1, 0.6, 2.63, 'SteelGrayDark', 0.02)
    p.cano([(-1.85, 0.3, -2.75), (1.85, 0.3, -2.75)], 0.2, 'SteelGrayDark', 14)
    for k in range(16): p.bloco(-1.78 + k * 0.234, 0.05, -2.8, -1.75 + k * 0.234, 0.55, -2.7, 'SteelGrayLight', em='d')
    malhaFina(p, lambda u, v: (-1.88 + 3.76 * u, 0.58 - 0.55 * v * v, -2.62 - 0.62 * v), 8, 5, 'Black', 0.03)
    p.bloco(-1.0, 0.5, -2.68, 1.0, 0.64, -2.54, 'SteelGrayDark', 0.02)
    with p.frame(0, 1.32, -0.2 + 0, 90): p.texto('VALE BRANCO', (0.86, 0, 0.955), 0.18, 'EyeWhite', largura=1.4)
    with p.frame(0, 1.32, -0.2 + 0, -90): p.texto('VALE BRANCO', (-0.86, 0, 0.955), 0.18, 'EyeWhite', largura=1.4)


@fino('tv_mapa_pista', 2.7, 0.5, 2.75, 'mapa da estação em quadro de madeira com telhadinho nevado', fora=True, solido='caixa', frente=1.0)
def mapaPista(p, rng, i):
    for s in (-1, 1): p.bloco(s * 1.16 - 0.08, 0, -0.08, s * 1.16 + 0.08, 2.5, 0.08, 'WoodDark', 0.015)
    p.bloco(-1.08, 0.75, -0.04, 1.08, 2.15, 0.03, 'PlankDark')
    for a, b, c, d in ((-1.08, 0.72, 1.08, 0.8), (-1.08, 2.1, 1.08, 2.18)): p.bloco(a, b, -0.06, c, d, 0.07, 'WoodDark', 0.01)
    t = Pintura(p, -1.02, 0.84, 1.02, 2.06, 0.036)
    t.pol([(0, 0), (1, 0), (1, 1), (0, 1)], 'PlasterSky')
    t.pol([(0.0, 0.2), (0.12, 0.5), (0.24, 0.62), (0.36, 0.84), (0.46, 0.9), (0.62, 0.78), (0.75, 0.6), (0.9, 0.48), (1, 0.25), (1, 0), (0, 0)], 'EyeWhite')
    t.pol([(0.36, 0.84), (0.46, 0.9), (0.62, 0.78), (0.54, 0.74), (0.48, 0.8), (0.42, 0.74)], 'SnowShadow')
    t.pol([(0.47, 0.72), (0.52, 0.72), (0.6, 0.48), (0.55, 0.3), (0.56, 0.14), (0.47, 0.14), (0.46, 0.3), (0.5, 0.48)], 'BossReserved05')
    t.pol([(0.7, 0.62), (0.73, 0.62), (0.82, 0.46), (0.79, 0.34), (0.84, 0.18), (0.8, 0.18), (0.75, 0.34), (0.78, 0.46)], 'HullRed')
    t.pol([(0.615, 0.74), (0.63, 0.74), (0.685, 0.16), (0.67, 0.16)], 'Black')
    for x, y in ((0.14, 0.3), (0.2, 0.4), (0.27, 0.32), (0.33, 0.46), (0.92, 0.26), (0.9, 0.36), (0.38, 0.26)): t.pol([(x - 0.022, y), (x + 0.022, y), (x, y + 0.11)], 'PineDark')
    for x, y, c in ((0.1, 0.12, 'HullRed'), (0.26, 0.14, 'BarkDark'), (0.9, 0.1, 'BlossomYellow')): t.pol([(x - 0.03, y), (x + 0.03, y), (x + 0.03, y + 0.05), (x, y + 0.09), (x - 0.03, y + 0.05)], c)
    p.bloco(-0.9, 2.2, -0.04, 0.9, 2.46, 0.05, 'HullRed', 0.01), p.texto('PISTAS DO VALE', (0, 2.33, 0.053), 0.16, 'EyeWhite', largura=1.6)
    for s in (-1, 1):
        p.barra((s * 1.3, 2.45, 0), (0, 2.66, 0), 0.5, 0.05, 'PlankDark')
        p.aneis([[(s * x, y + e, z) for z, e in ((-0.26, 0.0), (0.26, 0.0), (0.24, 0.08), (0.0, 0.12), (-0.24, 0.08))] for x, y in ((1.32, 2.47), (0.7, 2.57), (0.0, 2.68))], 'Snow', liso=True)


def ramada(p, y, r, cai, n, cor, rng, cheia, alto):
    pontas = []
    for q in range(n * 2):
        a = math.tau * q / (n * 2)
        f = rng.uniform(0.92, 1.08) if q % 2 == 0 else 0.66
        pontas.append((math.cos(a), math.sin(a), f, (1.0 if q % 2 == 0 else 0.45)))
    anel = lambda k, dy, puxa=1.0: [(c * r * f * k, y + dy - cai * d * puxa, s * r * f * k) for c, s, f, d in pontas]
    p.aneis([[(c * r * 0.12, y + 0.02, s * r * 0.12) for c, s, *_ in pontas], anel(0.96, -0.07), anel(1.0, 0.0), anel(0.62, alto * 0.42, 0.5), [(c * r * 0.13, y + alto, s * r * 0.13) for c, s, *_ in pontas]], lambda i, q: 'PineDark' if i < 2 else cor, liso=True)
    if cheia: p.aneis([anel(0.86, 0.035, 0.96), anel(0.9, 0.11, 0.92), anel(0.6, alto * 0.42 + 0.1, 0.5), [(c * r * 0.17, y + alto + 0.03, s * r * 0.17) for c, s, *_ in pontas], [(c * r * 0.1, y + alto, s * r * 0.1) for c, s, *_ in pontas]], lambda i, q: 'SnowShadow' if i == 0 else 'Snow', liso=True)


@fino('tv_pinheiro', 4.0, 4.0, 9.0, 'pinheiro carregado de neve', fora=True, variantes=3, centra='', solido=[(-0.22, 0, -0.22, 0.22, 3.0, 0.22)], pegada=(-0.5, 0, -0.5, 0.5, 9, 0.5))
def pinheiro(p, rng, i):
    H, R = ((8.6, 1.9), (7.0, 1.7), (5.4, 1.45))[i]
    p.cano([(0, -0.3, 0), (0.0, H * 0.3, 0), (0, H * 0.97, 0)], [0.21, 0.15, 0.03], 'BarkDark', 8)
    for q in range(5):
        a = math.tau * q / 5 + 0.3
        p.cano([(math.cos(a) * 0.12, 0.2, math.sin(a) * 0.12), (math.cos(a) * 0.36, -0.16, math.sin(a) * 0.36)], [0.1, 0.05], 'BarkDark', 5)
    m = 7 if i < 2 else 6
    for q in range(m):
        t = q / (m - 1)
        y = H * (0.2 + 0.7 * t)
        ramada(p, y, R * (1 - t) ** 0.85 + 0.24, 0.42 * (1 - t * 0.6), 8 if t < 0.5 else 6, ('PineDark', 'PineMid', 'PineDark')[q % 3], rng, True, H * 0.17 * (1 - 0.5 * t))


@fino('tv_boneco_neve', 1.3, 0.9, 1.78, 'boneco de neve com cartola, cachecol e braços de galho', fora=True, solido='caixa')
def bonecoNeve(p, rng, i):
    for y, r in ((0.36, 0.44), (0.93, 0.32), (1.36, 0.22)): p.bola((0, y, 0), r, 'Snow', 2, treme=0.02, seed=int(y * 9))
    p.torno([(0.27, 1.5), (0.27, 1.525), (0.165, 1.53), (0.155, 1.76), (0.165, 1.78)], 'Black', 16), p.torno([(0.168, 1.535), (0.166, 1.585)], 'HullRed', 16)
    p.cano([(math.cos(a) * 0.235, 1.175 + 0.02 * math.sin(a * 2), math.sin(a) * 0.235) for a in [math.tau * k / 12 for k in range(12)]], 0.052, 'HullRed', 7, fechado=True)
    p.cano([(0.12, 1.16, 0.24), (0.16, 0.98, 0.335), (0.17, 0.8, 0.345)], [0.05, 0.05, 0.055], 'HullRed', 7)
    p.aneis([[(math.cos(math.tau * q / 8) * r + 0.02 * k, 1.35 - 0.01 * k + math.sin(math.tau * q / 8) * r, 0.19 + 0.08 * k) for q in range(8)] for k, r in enumerate((0.04, 0.03, 0.016, 0.003))], 'JumpOrange')
    for s in (-1, 1): p.bola((s * 0.085, 1.43, 0.195), 0.026, 'Black', 1)
    for k in range(5): p.bola(((k - 2) * 0.045, 1.265 + 0.016 * abs(k - 2), 0.198), 0.014, 'Black', 0, 'd')
    for y in (0.82, 0.95, 1.06): p.bola((0, y, 0.31 - 0.5 * (y - 0.93) ** 2), 0.027, 'Black', 0)
    for s in (-1, 1):
        p.cano([(s * 0.26, 0.98, 0), (s * 0.48, 1.12, 0.05), (s * 0.63, 1.3, 0.04)], [0.022, 0.018, 0.009], 'BarkDark', 6), p.cano([(s * 0.5, 1.14, 0.05), (s * 0.62, 1.14, 0.1)], [0.012, 0.006], 'BarkDark', 5)


@fino('tv_monte_neve', 2.4, 1.5, 0.62, 'monte de neve empurrada pela pá', fora=True, solido=None, variantes=3)
def monteNeve(p, rng, i):
    n, m = 14, 5
    linhas = []
    for k in range(m + 1):
        t = k / m
        linhas.append([(math.cos(math.tau * s / n) * 1.18 * (1 - t ** 1.7) * (1 + 0.13 * math.sin(s * 2.1 + i * 2)), 0.58 * math.sin(math.pi / 2 * t) * (1 + 0.08 * math.sin(s * 1.3 + k)), math.sin(math.tau * s / n) * 0.72 * (1 - t ** 1.7) * (1 + 0.12 * math.cos(s * 1.7 + i))) if k < m else (math.cos(math.tau * s / n) * 0.02 + 0.1, 0.6, math.sin(math.tau * s / n) * 0.02) for s in range(n)])
    p.aneis(linhas, 'Snow', liso=True)
    for k in range(4): p.bola((rng.uniform(-0.9, 0.9), 0.08, rng.choice((-1, 1)) * rng.uniform(0.5, 0.66)), rng.uniform(0.09, 0.16), 'Snow', 1, treme=0.15, seed=k + i)


grupos = {'tv_a': ['tv_rack_esqui', 'tv_esquis_neve', 'tv_estante_botas', 'tv_treno', 'tv_bandeira', 'tv_cabine', 'tv_cabine_aberta', 'tv_roda_teleferico', 'tv_polias_saida', 'tv_torre', 'tv_motor'], 'tv_b': ['lareira_redonda_vale', 'tv_bar_gelo', 'tv_banco_gelo', 'tv_prateleira_gelo', 'tv_coruja_gelo', 'tv_pisa_neve', 'tv_mapa_pista', 'tv_pinheiro', 'tv_boneco_neve', 'tv_monte_neve']}

if __name__ == '__main__': trabalha(__file__, grupos)
