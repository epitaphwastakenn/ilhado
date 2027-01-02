from LUGAR_mar_kit import *


def aviao_afundado():
    o = Obra('aviao_afundado', 'MAR/', 'Cargueiro Perdido')
    fundo_do_mar(o, 11.0, 32)
    o.alcance = 34
    giro, nariz, tomba = 28, 5, 8
    lugar = (0, 2.5, 0, giro, nariz, tomba)
    m = at(*lugar)
    R = 2.3
    zs = [-13.5, -12, -10.5, -9, -7.5, -6, -4.5, -3, -1.5, 0, 1.5, 3, 4.5, 6, 7.5, 8.8, 10, 11, 11.7, 12.1]
    raio = lambda z: R * (1 - 0.72 * suave(6.5, 12.9, z)) * (1 - 0.66 * suave(-4.5, -15.0, z))
    sobe = lambda z: 1.35 * suave(-4.5, -14, z) - 0.55 * suave(7, 12.5, z)
    lados = 16
    grade = [[(math.sin(math.tau * (j + 0.5) / lados) * raio(z), sobe(z) + math.cos(math.tau * (j + 0.5) / lados) * raio(z), z) for j in range(lados)] for z in zs]

    def tem(i, j):
        z = (zs[i] + zs[i + 1]) / 2
        if -4.5 < z < -1.5 and j in (2, 3, 4, 5): return False
        if z < -7.5 and j in (6, 7, 8): return False
        if 0 < z < 3 and j in (14, 15, 0): return False
        if 8.5 < z < 10.2 and j in (14, 15, 0, 13, 1): return False
        if 4.4 < z < 6 and j in (11, 12): return False
        return True

    def cor(i, j):
        if (i * 5 + j * 11) % 13 == 0: return 'SteelGrayDark'
        return 'JumpOrange' if j in (3, 11) else 'SteelGrayLight' if j in (4, 5, 6, 7, 8, 9, 10) else 'EyeWhite'

    def perfil_asa(x, z, corda, grosso, y): return [(x, y + grosso * h, z + corda * f) for f, h in ((0.5, 0), (0.36, 0.42), (0.05, 0.5), (-0.3, 0.2), (-0.5, 0.0), (-0.3, -0.2), (0.05, -0.38), (0.36, -0.34))]

    def asa(b, secoes, cor_='SteelGrayLight', inverte=False):
        aneis = [perfil_asa(*s) for s in secoes]
        b.k.rings(aneis if inverte else [a[::-1] for a in aneis], lambda i, j: 'JumpOrange' if i == len(aneis) - 2 else cor_, (True, True))
        for a, c in zip(aneis, aneis[1:]): b.casco(a + c)

    def motor(b, x, y, z, falta=()):
        with b.frame(x, y, z):
            anel = lambda r, h: [(math.cos(math.tau * j / 12) * r, math.sin(math.tau * j / 12) * r, h) for j in range(12)]
            b.k.rings([anel(r, h) for r, h in ((0.18, -2.0), (0.5, -1.2), (0.66, 0.2), (0.62, 0.9), (0.5, 1.0), (0.44, 0.7))], lambda i, j: 'JumpOrange' if i == 2 else 'SteelGrayLight', (True, True))
            b.k.rings([anel(r, h) for r, h in ((0.2, 0.6), (0.2, 1.05), (0.12, 1.25), (0.02, 1.32))], 'SteelGrayDark', (True, True))
            b.solido(-0.6, -0.6, -1.6, 0.6, 0.6, 1.0)
            for q in range(3):
                if q in falta: continue
                with b.frame(0, 0, 1.05, 0, 0, q * 120 + 25): b.k.rings([[(-w, r, 0.03 + t), (w, r, -t), (w, r, -t - 0.05), (-w, r, t - 0.02)] for r, w, t in ((0.12, 0.08, 0.05), (0.7, 0.13, 0.05), (1.25, 0.12, 0.03), (1.55, 0.06, 0.02))], 'MetalDark', (True, True))

    def aviao():
        b = bloco('cargueiro')
        with b.frame(*lugar):
            casca(b, grade, 0.13, cor, lambda i, j: 'TrinitMid' if (i * 5 + j * 11) % 9 else 'Rust', tem, eixo=lambda i, j: (0, sobe(zs[i]), zs[i]), volta=True)
            b.k.rings([[(x * k, y * k + sobe(12.1) * (1 - k), z + d) for x, y, z in grade[-1]] for k, d in ((1, 0), (0.7, 0.3), (0.1, 0.42))], 'MetalDark', (True, True))
            b.k.rings([[(x * k, y * k + sobe(-13.5) * (1 - k), z - d) for x, y, z in grade[0]] for k, d in ((1, 0), (0.6, 0.5), (0.1, 0.7))][::-1], 'JumpOrange', (True, True))
            b.k.tijolo(-1.72, -1.5, -7.2, 1.72, -1.38, 8.2, 'MetalPlateDark')
            b.solido(-1.72, -1.6, -7.2, 1.72, -1.38, 8.2)
            for x in (-1.0, 1.0): b.d.tijolo(x - 0.05, -1.38, -7.0, x + 0.05, -1.34, 8.0, 'Hazard')
            for z in (-6, -3, 0, 3, 6):
                arco_ = [(math.sin(a) * (raio(z) - 0.16), sobe(z) + math.cos(a) * (raio(z) - 0.16), z) for a in [math.radians(-130 + 260 * q / 12) for q in range(13)]]
                if z in (-3, 0): arco_ = arco_[7:] if z == 0 else arco_[:7]
                varre(b, arco_, lambda t: 0.055, 'SteelGrayDark', 6)
            asa(b, [(1.9, 2.0, 4.4, 0.62, 1.25), (6.5, 1.8, 3.6, 0.5, 1.5), (8.6, 1.6, 3.2, 0.4, 1.62)])
            asa(b, [(-1.9, 2.0, 4.4, 0.62, 1.25), (-6.5, 1.8, 3.6, 0.5, 1.5), (-13.5, 1.2, 2.0, 0.28, 1.85)], inverte=True)
            motor(b, 5.0, 1.15, 3.9, (1,))
            motor(b, -5.0, 1.15, 3.9)
            for s in (1, -1): asa(b, [(s * 0.7, -12.3, 2.5, 0.26, 2.0), (s * 4.6, -12.8, 1.5, 0.18, 2.1)], inverte=s < 0)
            leme = [[(g, y, -12.4 - recuo + corda * f) for f, g in ((0.5, 0), (0.1, 0.14), (-0.5, 0), (0.1, -0.14))] for y, corda, recuo in ((1.9, 3.4, 0), (4.2, 2.5, 0.8), (6.0, 1.7, 1.5))]
            b.k.rings(leme, lambda i, j: 'JumpOrange' if i else 'EyeWhite', (True, True))
            for a, c in zip(leme, leme[1:]): b.casco(a + c)
            b.k.tijolo(-2.36, -0.42, -2.9, -2.2, 0.46, 0.5, 'EyeWhite')
            escrita(b, 'PT-ZEU', -2.365, 0.02, -1.2, -90, 0.62, 'MetalDark', 'k', placa=(3.2, 0.8))
            b.marca('saque', 'Military', 0, -0.53, 1.2, 0, 0.5, 1)
            for x in (-0.75, 0.75):
                b.k.tijolo(x - 0.32, -0.95, 8.7, x + 0.32, -0.75, 9.35, 'WoodDark')
                b.k.tijolo(x - 0.32, -0.75, 8.6, x + 0.32, 0.25, 8.76, 'WoodDark')
                b.k.tijolo(x - 0.2, -1.6, 8.8, x + 0.2, -0.95, 9.2, 'SteelGrayDark')
            b.k.tijolo(-1.15, -0.8, 10.1, 1.15, -0.1, 10.5, 'SteelGrayDark')
            for q in range(6): b.g.tijolo(-0.9 + q * 0.32, -0.42, 10.07, -0.74 + q * 0.32, -0.26, 10.105, 'LumeTeal' if q % 2 else 'BlossomYellow')
            esqueleto(b, -0.75, -0.75, 9.05, 0, 'senta', 'AirlinerTeal')
            for z in (-5.6, 4.0): b.k.tijolo(-0.75, -1.38, z - 0.6, 0.75, -1.22, z + 0.6, 'PlankLight')
            b.k.tijolo(-0.7, -1.38, 0.5, 0.7, -0.55, 1.9, 'PlankDark')
            b.solido(-0.7, -1.38, 0.5, 0.7, -0.55, 1.9)
            for x in (-0.45, 0.45): b.k.tijolo(x - 0.05, -1.37, 0.47, x + 0.05, -0.53, 1.93, 'Hazard')
        with bloco('asa_caida').frame(12.5, 0.55, -6.5, 64, 4, -6) as b: asa(b, [(-2.6, 0, 3.0, 0.4, 0), (2.8, -0.2, 2.0, 0.28, 0.1)])
        for x, z, cor_, yaw in ((-7.5, -12, 'JumpOrange', 20), (9.0, 10, 'TrinitMid', 70), (-11, 5, 'JumpOrange', -30)):
            b = bloco('carga_%d' % x)
            with b.frame(x, 0, z, yaw, 6, 8):
                b.k.tijolo(-0.8, -0.3, -0.8, 0.8, 1.1, 0.8, cor_)
                b.solido(-0.8, -0.3, -0.8, 0.8, 1.1, 0.8)
                for s in (-0.5, 0.5):
                    b.k.tijolo(s - 0.05, -0.3, -0.83, s + 0.05, 1.13, 0.83, 'SteelGrayDark')
                    b.k.tijolo(-0.83, 0.35 + s * 0.6, -0.83, 0.83, 0.43 + s * 0.6, 0.83, 'SteelGrayDark')
            for i in range(5): duna(bloco('areia'), m.translation.x - 5.2 * math.cos(math.radians(giro)) + i * 0.5, -2 + i * 3.4, 1.6, 2.6, 0.8 + 0.1 * (i % 3), i + 2, giro)
        for i, (x, z, rx, rz, h) in enumerate(((6.4, 12.4, 4.6, 3.2, 1.6), (3.4, -4.6, 2, 3.4, 0.7), (-15, -9, 6, 4, 1.0), (16, 4, 5, 6, 1.1), (-4, 18, 5, 3, 0.9))): duna(bloco('areia'), x, z, rx, rz, h, i + 11, giro)
    o.depois.append(aviao)
    for z, tipo in ((-5.6, 'tesouro_final'), (4.0, 'militar')):
        q = m @ Vector((0, -1.2, z))
        o.ponto(None, 'caixa', tipo, q.x, q.y, q.z, giro, 1, 1, 1)
    for x, z, t in ((-9.4, -11, 'Military'), (10.8, 9.2, 'Outdoor'), (-12.6, 6.2, 'Military'), (2, 15.5, 'Gold'), (13, -9.4, 'Garage')): o.ponto(None, 'saque', t, x, 0.05, z, 0)
    o.ponto(None, 'caixa', 'farmacia', -5.4, 0.02, -14.6, 30, 1, 1, 1)
    sino_de_ar(o, 7.6, 0, -2.6, 0)
    for z, c_ in ((-5, 'TorchGlow'), (1, 'LumeTeal'), (6.5, 'TorchGlow'), (9.4, 'LumeTeal')):
        q = m @ Vector((0, 0.8, z))
        o.luzes.append((None, q.x, q.y, q.z, c_, 9, 2.6))
    for x, z in ((-12, 8), (13, 12), (2, -20)): o.luzes.append((None, x, 3.5, z, 'LumeTeal', 14, 2.2))
    cima = [tuple(m @ Vector(p)) for p in ((-1.0, 1.95, -6.5), (0.8, 2.05, 5.6), (-4.0, 1.75, 1.6), (-9.5, 1.95, 1.4), (-12.6, 2.0, 1.1), (7.2, 1.85, 1.6), (0.2, 2.2, -2.2), (0.6, 2.5, -10.4), (-0.6, 1.65, 7.6), (-7.2, 1.85, 2.0))]
    jardim(o, cima, 'casco', 0.75, 5)
    jardim(o, [(-9, 12), (11.5, 14), (15, -2), (-14, -2), (-17, 9), (4, 20), (-3, -19), (9, -14), (19, 8), (-18, -14), (22, -6), (-8, -20)], 'chao', 1.2, 2)
    mata_de_algas(o, [(-13, 15), (17, 16), (18, -12), (-20, 2), (-12, -18), (8, 23), (25, 2)], 3.6, 3)
    cabo_guia(o, [(7.6, 1.5, -2.6), tuple(m @ Vector((2.4, 0.6, -3.0))), tuple(m @ Vector((0.9, 1.3, 0))), tuple(m @ Vector((0.9, 1.3, 7.6)))])
    boia_de_marca(o, 9.5, -4, 11)
    cacadores(o, (-9, 5, 10, 90))
    olhares(o, ('chegada', (20, 6, 21), (0, 2, 2), 22), ('lado', (17, 3.5, -13), (0, 2.4, -2), 22), ('carga', tuple(m @ Vector((0.3, 0.4, 6.8))), tuple(m @ Vector((0, -0.6, -6))), 20), ('cabine', tuple(m @ Vector((0.9, 0.7, 7.2))), tuple(m @ Vector((-0.3, -0.4, 10.4))), 22), ('rabo', (-13, 5, -19), (-3, 3, -8), 22))
    o.termina()


def ossada():
    o = Obra('ossada', 'MAR/', 'Cemitério da Baleia')
    fundo_do_mar(o, 13.0, 34)
    o.alcance = 36
    eixo_ = lambda t: Vector((3.2 * math.sin(t * 2.4) - 1.2, 3.5 - 2.9 * suave(0.45, 1, t) - 1.1 * (1 - suave(0, 0.11, t)), -9.5 + 29 * t))

    def rocha_toca(b):
        linhas, n, aneis = [], 18, 7
        ruido_ = random.Random(8)
        tab = [[ruido_.uniform(0.88, 1.12) for _ in range(n)] for _ in range(aneis + 1)]
        for i in range(aneis + 1):
            f = math.pi / 2 * i / aneis
            linhas.append([(math.sin(math.tau * j / n) * math.cos(f) * 7.2 * tab[i][j] + 0.01, -0.9 + math.sin(f) * 6.4 * (tab[i][j] if i < aneis else 1), math.cos(math.tau * j / n) * math.cos(f) * 6.4 * tab[i][j]) for j in range(n)])
        boca = lambda i, j: i < 3 and j in (8, 9, 10) or i < 2 and j in (3, 4) or i in (4, 5) and j in (14, 15)
        casca(b, linhas, 0.8, lambda i, j: ('RockDark', 'RockMid', 'MossRock')[(i * 3 + j * 5) % 7 % 3], lambda i, j: 'RockDark' if (i + j) % 3 else 'CavernMossDark', lambda i, j: not boca(i, j), eixo=lambda i, j: (0, 1.5, 0), volta=True)

    def esqueleto_baleia():
        b = bloco('ossada')
        n = 27
        for i in range(n):
            t = i / (n - 1)
            p, q = eixo_(t), eixo_(min(1, t + 0.01))
            r = 0.52 * (1 - 0.72 * t)
            d = (q - p).normalized() if t < 1 else (p - eixo_(t - 0.01)).normalized()
            varre(b, [p - d * 0.42, p - d * 0.3, p + d * 0.3, p + d * 0.42], [r * 0.9, r * 1.08, r * 1.08, r * 0.9], 'OldBone' if i % 4 else 'Bone', 9, solido=True)
            if i < n - 1: varre(b, [p, eixo_((i + 1) / (n - 1))], [r * 0.6, r * 0.55], 'MummyCloth', 7)
            if t < 0.9:
                varre(b, [p, p + Vector((0, 0.8 * (1 - 0.5 * t), 0)) + d * 0.2, p + Vector((0, 1.5 * (1 - 0.6 * t), 0)) + d * 0.55], [0.2, 0.14, 0.06], 'OldBone', 6, chato=0.6)
                if t > 0.05:
                    lado = d.cross(Vector((0, 1, 0))).normalized()
                    for s in (-1, 1): varre(b, [p, p + lado * s * 1.25 * (1 - 0.6 * t)], [0.17, 0.07], 'OldBone', 6, chato=0.5)
        for i in range(11):
            t = 0.07 + i * 0.041
            p, d = eixo_(t), (eixo_(t + 0.01) - eixo_(t)).normalized()
            lado = d.cross(Vector((0, 1, 0))).normalized()
            larg = 3.5 * math.sin(math.radians(50 + i * 11))
            for s in (-1, 1):
                if (i, s) in ((4, 1), (8, -1)): continue
                pts = [p + lado * s * larg * math.sin(a) ** 0.8 + Vector((0, -(p.y + 0.5) * (1 - math.cos(a)) / 2, 0)) + d * 0.9 * (a / math.pi) for a in [0.06 + (math.pi * 0.93 - 0.06) * k / 9 for k in range(10)]]
                varre(b, pts, lambda k: 0.2 * (1 - 0.45 * k), 'OldBone' if (i + s) % 3 else 'Bone', 7, solido=True)
        for k, (x, z, g) in enumerate(((5.2, 1.6, 40), (-6.4, 7.5, 110))): varre(b, [(x + math.sin(math.radians(g)) * u, 0.16 + 0.5 * math.sin(u * 0.75 + 0.3), z + math.cos(math.radians(g)) * u) for u in [q * 0.5 for q in range(9)]], lambda v: 0.19 * (1 - 0.4 * v), 'OldBone', 7, solido=True)
        c = eixo_(0)
        with b.frame(c.x, c.y - 1.15, c.z - 0.6, 190, 7):
            secoes = ((0.0, 1.0, 1.2, -0.4), (0.9, 1.75, 1.35, -0.7), (1.9, 1.65, 1.1, -0.65), (3.2, 1.0, 0.65, -0.4), (5.0, 0.85, 0.28, -0.35), (6.6, 0.5, -0.05, -0.45), (7.3, 0.22, -0.25, -0.5))
            aneis = [[(math.sin(math.tau * j / 12) * w, (cima + baixo) / 2 + math.cos(math.tau * j / 12) * (cima - baixo) / 2, z) for j in range(12)] for z, w, cima, baixo in secoes]
            b.k.rings([a[::-1] for a in aneis], lambda i, j: 'Bone' if (i + j) % 5 else 'OldBone', (True, True))
            for a, c_ in zip(aneis, aneis[1:]): b.casco(a + c_)
            for s in (-1, 1):
                b.k.rings([[(s * (1.52 + d), 0.15 + math.sin(math.tau * j / 10) * r, 1.35 + math.cos(math.tau * j / 10) * r) for j in range(10)][::s] for r, d in ((0.52, 0.1), (0.5, 0.34), (0.34, 0.34), (0.3, 0.16))], lambda i, j: 'OldBone' if i < 2 else 'MetalDark', (True, True))
                varre(b, [(s * 1.55, -0.6, 0.3), (s * 2.25, -0.85, 1.8), (s * 2.3, -0.95, 3.8), (s * 1.6, -0.85, 5.8), (s * 0.3, -0.7, 7.5)], [0.2, 0.3, 0.27, 0.22, 0.14], 'OldBone', 8, solido=True)
        p = eixo_(0.34) + Vector((0.2, 0.35, 0))
        varre(b, [p, p + Vector((1.1, 2.3, -0.8)), p + Vector((1.25, 2.6, -0.9))], [0.045, 0.05, 0.02], 'Rust', 7)
        varre(b, [p + Vector((1.1, 2.3, -0.8)), (4.4, 0.7, -3.4), (6.5, 0.08, -4.2), (8.6, 0.06, -3.0)], [0.03, 0.03, 0.03, 0.03], 'Rope', 6)
        with bloco('toca').frame(10.5, 0, 13.5, 215): rocha_toca(bloco('toca'))
        for i, (x, z, rx, rz, h) in enumerate(((-6, 1, 2.2, 7, 0.9), (4.6, 7, 2, 5, 0.7), (-1, -18, 6, 3, 1.2), (10, 21, 8, 3, 1.5), (18, 12, 3, 6, 1.5), (-15, 12, 6, 5, 1.1), (16, -12, 6, 5, 0.9))): duna(bloco('areia'), x, z, rx, rz, h, i + 3, i * 11)
    o.depois.append(esqueleto_baleia)
    bolsa_de_ar(o, 'toca', 8.3, 12.7, 11.4, 15.6, 3.15, 4.9)
    o.ponto(None, 'caixa', 'tesouro_final', 12.2, 0.02, 14.8, 215, 1, 1, 1)
    for x, z, t in ((9.0, 14.8, 'Gold'), (11.5, 12.0, 'Gold'), (10.3, 15.6, 'Gold'), (-1.4, 1, 'Outdoor'), (-0.4, 4.6, 'Gold'), (7.8, -3.6, 'Hunting'), (-3.4, -14.5, 'Outdoor')): o.ponto(None, 'saque', t, x, 0.05, z, 0)
    o.ponto(None, 'caixa', 'tesouro', 0.6, 0.02, 2.2, 20, 1, 1, 1)
    for x, y, z, c_, al in ((10.5, 2.4, 13.5, 'LumeTeal', 9), (10.5, 4.0, 13.5, 'TorchGlow', 8), (-0.6, 1.6, 1, 'LumeTeal', 11), (1, 1.4, 8, 'LumeViolet', 11), (-9, 3, -6, 'LumeTeal', 14), (9, 3, -12, 'LumeViolet', 13), (-10, 3, 15, 'TorchGlow', 13)): o.luzes.append((None, x, y, z, c_, al, 2.6))
    jardim(o, [(-4.6, -3), (-5.5, 3), (4.4, -1.5), (4.8, 4.4), (-4, 9.5), (5, 11), (-7, 13), (-10, -2), (-11, 7), (8.5, 2), (11, -3), (-3, 16), (4, 18), (-8, -11), (6, -12), (14, 4), (-15, 2), (0, -21), (-13, 18), (16, 20), (4.2, 21), (19, -4), (-18, -9)], 'jardim', 1.45, 1)
    jardim(o, [(-2.4, -6.2), (0.5, -1), (-1.6, 6.4), (1.0, 12.5), (-5.0, -15), (2.4, -14.6)], 'perto', 0.9, 4)
    jardim(o, [(6.8, 3.4, 10.0), (11.5, 5.4, 11.6), (13.5, 3.5, 15.6)], 'toca', 0.9, 2)
    mata_de_algas(o, [(-16, 8), (-14, -14), (17, 3), (13, -16), (-6, 22), (22, 16), (2, -25), (-20, 14), (20, -14)], 4.6, 5)

    def ancora_velha():
        with bloco('ancora_velha').frame(8.6, 0.12, -2.6, 50, -66, 10) as b:
            varre(b, [(0, 0, 0), (0, 3.0, 0)], [0.15, 0.12], 'Rust', 8, solido=True)
            varre(b, [(math.sin(a) * 1.35, 1.2 - math.cos(a) * 1.25, 0) for a in [math.radians(-75 + 150 * q / 10) for q in range(11)]], lambda t: 0.07 + 0.11 * math.sin(math.pi * t), 'Rust', 8, solido=True)
            varre(b, [(-0.9, 2.65, 0), (0.9, 2.65, 0)], [0.09, 0.09], 'WoodDark', 8)
            b.k.rings([[((0.26 + math.cos(math.tau * i / 8) * 0.055) * math.cos(math.tau * j / 12), 3.22 + (0.26 + math.cos(math.tau * i / 8) * 0.055) * math.sin(math.tau * j / 12), math.sin(math.tau * i / 8) * 0.055) for j in range(12)] for i in range(9)], 'Rust', (False, False))
    o.depois.append(ancora_velha)
    cacadores(o, (-8, 6, 6, 0))
    boia_de_marca(o, -11, -9, 13, 'HullRed')
    olhares(o, ('chegada', (-17, 7, -18), (0, 2.6, 2), 22), ('cabeca', (-7, 2.2, -17), (-1, 2.2, -10), 22), ('costelas', (-1.2, 1.5, -4), (1.6, 2.2, 9), 18), ('toca', (4.5, 2.6, 4.5), (10.5, 2.2, 13.5), 22), ('toca_dentro', (11.9, 3.9, 12.3), (9, 1.6, 15), 18), ('alto', (14, 12, -8), (0, 1, 4), 24))
    o.termina()


if __name__ == '__main__':
    for nome in args():
        if nome in ('aviao_afundado', 'ossada'): globals()[nome]()
