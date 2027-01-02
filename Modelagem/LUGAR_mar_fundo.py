from LUGAR_mar_kit import *


def aviao_afundado():
    o = Obra('aviao_afundado', 'MAR/', 'Cargueiro Perdido')
    fundo_do_mar(o, 11.0, 32)
    o.alcance = 34
    giro, nariz, tomba = 28, 5, 8
    lugar = (0, 2.5, 0, giro, nariz, tomba)
    m = at(*lugar)
    R, lados = 2.3, 24
    zs = [-13.5 + 0.9 * i for i in range(25)] + [8.9, 9.6, 10.3, 11, 11.6, 12.1, 12.55, 12.85, 13.02]
    raio = lambda z: (R if z < 8.6 else R * math.sqrt(max(0.0025, 1 - ((z - 8.6) / 4.45) ** 2))) * (1 - 0.66 * suave(-4.5, -15.0, z))
    sobe = lambda z: 1.35 * suave(-4.5, -14, z) - 0.5 * suave(8.6, 13, z)
    grade = [[(math.sin(math.tau * (j + 0.5) / lados) * raio(z), sobe(z) + math.cos(math.tau * (j + 0.5) / lados) * raio(z), z) for j in range(lados)] for z in zs]
    porta_ = lambda z, j: -4.9 < z < -1.4 and 3 <= j <= 8
    rampa_ = lambda z, j: z < -7.6 and 9 <= j <= 13

    def tem(i, j):
        z = (zs[i] + zs[i + 1]) / 2
        if porta_(z, j) or rampa_(z, j): return False
        if 0.2 < z < 3 and (j >= 21 or j <= 0) and not (z > 2.4 and j == 21): return False
        if 9.5 < z < 11.2 and (j >= 20 or j <= 2): return False
        if 4.2 < z < 6 and 15 <= j <= 17: return False
        return True

    def cor(i, j):
        z = (zs[i] + zs[i + 1]) / 2
        if z > 11.9: return 'MetalDark'
        if (i * 7 + j * 13) % 47 == 0: return 'Rust'
        return 'JumpOrange' if j in (5, 17) else 'SteelGrayLight' if 6 <= j <= 16 else 'EyeWhite'

    def perfil_asa(x, z, corda, grosso, y): return [(x, y + grosso * h, z + corda * f) for f, h in ((0.5, 0), (0.47, 0.2), (0.38, 0.4), (0.22, 0.52), (0.02, 0.5), (-0.2, 0.33), (-0.38, 0.14), (-0.5, 0.02), (-0.5, -0.02), (-0.3, -0.14), (-0.05, -0.3), (0.2, -0.4), (0.38, -0.34), (0.47, -0.18))]

    def asa(b, secoes, cor_='SteelGrayLight', inverte=False):
        aneis = [perfil_asa(*s) for s in secoes]
        b.k.rings(aneis if inverte else [a[::-1] for a in aneis], lambda i, j: 'JumpOrange' if i == len(aneis) - 2 and len(aneis) > 2 else cor_, (True, True), True)
        for a, c in zip(aneis, aneis[1:]): b.casco(a + c)

    def motor(b, x, y, z, falta=(), cai=0):
        with b.frame(x, y, z, 0, cai):
            anel = lambda r, h: [(math.cos(math.tau * j / 18) * r, math.sin(math.tau * j / 18) * r, h) for j in range(18)]
            b.k.rings([anel(r, h) for r, h in ((0.06, -2.5), (0.3, -2.0), (0.52, -1.2), (0.66, -0.3), (0.7, 0.3), (0.69, 0.75), (0.62, 0.98), (0.5, 1.04), (0.45, 0.9), (0.42, 0.55))], lambda i, j: 'MetalDark' if i > 7 else 'JumpOrange' if i in (5, 6) else 'SteelGrayLight', (True, True), True)
            b.k.rings([anel(r, h) for r, h in ((0.24, 0.5), (0.25, 1.08), (0.21, 1.28), (0.11, 1.46), (0.02, 1.52))], 'HullRed', (True, True), True)
            for q in range(9):
                a = math.tau * q / 9
                b.d.tube((math.cos(a) * 0.24, math.sin(a) * 0.24, 0.72), (math.cos(a) * 0.43, math.sin(a) * 0.43, 0.72), 0.05, 0.05, 6, 'SteelGrayDark', (True, True))
            b.solido(-0.62, -0.62, -1.8, 0.62, 0.62, 1.0)
            for q in range(4):
                if q in falta: continue
                torce = 0.5 if q == 2 else 0.0
                with b.frame(0, 0, 1.16, 0, 0, q * 90 + 25): b.k.rings([[(-w, r, g + t_), (-w * 0.3, r, g + 0.05 + t_ * 0.3), (w, r, g - t_), (w * 0.3, r, g - 0.05 - t_ * 0.3)] for r, w, t_, g in ((0.2, 0.07, 0.07, 0), (0.55, 0.13, 0.09, 0), (1.0, 0.16, 0.06, -torce * 0.15), (1.4, 0.15, 0.04, -torce * 0.5), (1.68, 0.1, 0.02, -torce), (1.76, 0.03, 0.01, -torce * 1.15))], lambda i, j: 'Hazard' if i >= 3 else 'MetalDark', (True, True), True)

    def aviao():
        b = bloco('cargueiro')
        with b.frame(*lugar):
            casca(b, grade, 0.13, cor, lambda i, j: 'TrinitMid' if (i * 5 + j * 11) % 23 else 'Rust', tem, eixo=lambda i, j: (0, sobe(zs[i]), zs[i]), volta=True, petala=0.55)
            b.k.pol([tuple(q) for q in grade[-1]][::-1], 'MetalDark')
            b.k.rings([[(x * k, (y - sobe(-13.5)) * k + sobe(-13.5) + 0.12 * (1 - k), -13.5 - d) for x, y, z in grade[0]] for k, d in ((1, 0), (0.88, 0.35), (0.6, 0.7), (0.25, 0.95), (0.04, 1.02))], 'JumpOrange', (True, True), True)
            for s in (1, -1):
                for z in (-6.6, -5.2, 0.7, 2.1, 3.5, 4.9, 6.3, 7.7):
                    a, rr = math.radians(66), raio(z)
                    c_ = Vector((s * math.sin(a) * rr, sobe(z) + math.cos(a) * rr, z))
                    f_ = Vector((s * math.sin(a), math.cos(a), 0))
                    if s > 0 and -4.9 < z < -1.4 or s < 0 and 4.2 < z < 6: continue
                    u_, v_ = Vector((0, 0, 1)), f_.cross(Vector((0, 0, 1)))
                    roda_ = lambda q_, h_: [tuple(c_ + f_ * h_ + u_ * math.cos(math.tau * j / 14) * q_ + v_ * math.sin(math.tau * j / 14) * q_) for j in range(14)]
                    b.k.rings([roda_(q_, h_) for q_, h_ in ((0.35, -0.1), (0.35, 0.05), (0.31, 0.075), (0.26, 0.05), (0.26, -0.1))], 'SteelGrayDark', (False, False), True)
                    b.k.rings([roda_(0.27, -0.08), roda_(0.27, 0.012), roda_(0.02, 0.02)], 'AquaDeep' if (z > 3) == (s > 0) else 'MetalDark', (True, True))
            for z in (-8.9, -6.3, 0.0, 3.15, 6.75, 8.6):
                giro_ = [(j + 0.5) for j in range(lados + 1)]
                pts = [(math.sin(math.tau * j / lados) * (raio(z) + 0.012), sobe(z) + math.cos(math.tau * j / lados) * (raio(z) + 0.012), z) for j in giro_]
                sentido = [(math.sin(math.tau * (j + 0.5) / lados), math.cos(math.tau * (j + 0.5) / lados), 0) for j in giro_]
                trechos = [q for q in range(lados) if not (rampa_(z, q) or porta_(z, q) or 0 <= z < 3 and (q >= 21 or q == 0))]
                for q in trechos: rebites(b, [pts[q], pts[q + 1]], [sentido[q]], 'SteelGrayDark', 0.03, 0.2)
            for a0 in (-50, -17, 17, 50):
                a = math.radians(a0)
                varre(b, [(math.sin(a) * raio(z) * 0.985, sobe(z) + math.cos(a) * raio(z) * 0.985, z) for z in (9.5, 9.95, 10.4, 10.8, 11.1)], lambda t_: 0.055, 'SteelGrayDark', 8)
            with b.frame(0, sobe(-8) - raio(-8) + 0.1, -7.9, 180, 20):
                b.k.rings([[(-w_, y_, z_), (w_, y_, z_), (w_, y_ - 0.12, z_), (-w_, y_ - 0.12, z_)] for w_, y_, z_ in ((1.25, 0, 0), (1.2, 0.02, 2.4), (1.1, 0, 4.4))], 'MetalPlateDark', (True, True))
                for q in range(9): b.d.tijolo(-1.05, 0.02, 0.3 + q * 0.45, 1.05, 0.05, 0.36 + q * 0.45, 'Hazard' if q % 2 else 'SteelGrayLight')
                b.casco([(x, y, z) for x in (-1.15, 1.15) for y in (-0.12, 0.02) for z in (0, 4.4)])
            dobra = lambda u, v: 0.16 * math.sin(u * 9 + v * 2) + 0.1 * math.sin(u * 17)
            lona = [[(2.34 + 0.35 * v + dobra(u, v) * v, 1.55 - v * (2.5 + 0.5 * math.sin(u * 13) + 0.35 * math.sin(u * 29)), -5.2 + 2.2 * u) for u in [q / 16 for q in range(17)]] for v in [q / 8 for q in range(9)]]
            casca(b, lona, 0.03, lambda i, j: 'TrinitMid' if j % 4 else 'TrinitDark', lambda i, j: 'TrinitDark', lambda i, j: not (i > 4 and j in (5, 6, 11)) and not (i == 7 and j % 3 == 0), eixo=lambda i, j: (-3, 0, -4), colide=False)
            seda = [[(0.2 + (u - 0.45) * (1.0 + 7.5 * v) + 0.25 * math.sin(u * 21) * v, 5.9 - v * 5.6 + 0.35 * abs(math.sin(u * math.pi * 7)) * (0.3 + v), -14.0 - v * 5.5 + 0.9 * math.sin(u * 5) * v) for u in [q / 42 for q in range(43)]] for v in [q / 10 for q in range(11)]]
            casca(b, seda, 0.03, lambda i, j: 'JumpOrange' if (j // 6) % 2 else 'EyeWhite', lambda i, j: 'AirlinerOrange' if (j // 6) % 2 else 'PlasterCream', lambda i, j: not (i > 6 and j in (20, 21, 33)) and not (i > 8 and j % 7 == 2), eixo=lambda i, j: (0, -6, -8), colide=False)
            for q in range(8): b.k.tube(seda[-1][q * 6], (0.3, 2.1, -13.2), 0.012, 0.012, 5, 'Rope', (True, True))
            b.k.tijolo(-1.72, -1.5, -7.2, 1.72, -1.38, 8.2, 'MetalPlateDark')
            b.solido(-1.72, -1.6, -7.2, 1.72, -1.38, 8.2)
            for x in (-1.0, 1.0): b.d.tijolo(x - 0.05, -1.38, -7.0, x + 0.05, -1.34, 8.0, 'Hazard')
            for z in (-6, -3, 0, 3, 6):
                arco_ = [(math.sin(a) * (raio(z) - 0.16), sobe(z) + math.cos(a) * (raio(z) - 0.16), z) for a in [math.radians(-130 + 260 * q / 12) for q in range(13)]]
                if z in (-3, 0): arco_ = arco_[7:] if z == 0 else arco_[:7]
                varre(b, arco_, lambda t: 0.055, 'SteelGrayDark', 6)
            asa(b, [(1.5, 2.0, 4.6, 0.66, 1.3), (3.4, 1.95, 4.2, 0.6, 1.38), (6.6, 1.8, 3.6, 0.5, 1.52)])
            for f_, c_ in ((0.9, 0.9), (0.1, 1.5), (-0.8, 0.7)):
                b.k.rings([[(6.5, 1.36, 1.8 + f_ - 0.35), (6.5, 1.72, 1.8 + f_ - 0.3), (6.5, 1.72, 1.8 + f_ + 0.3), (6.5, 1.36, 1.8 + f_ + 0.35)], [(6.6 + c_ * 0.6, 1.35, 1.8 + f_ - 0.2), (6.6 + c_ * 0.6, 1.5, 1.8 + f_ - 0.2), (6.6 + c_ * 0.6, 1.5, 1.8 + f_ + 0.1), (6.6 + c_ * 0.6, 1.35, 1.8 + f_ + 0.15)], [(6.6 + c_, 1.1, 1.8 + f_ - 0.05), (6.6 + c_, 1.14, 1.8 + f_ - 0.05), (6.6 + c_, 1.14, 1.8 + f_), (6.6 + c_, 1.1, 1.8 + f_)]], 'Rust', (True, True))
            asa(b, [(-1.5, 2.0, 4.6, 0.66, 1.3), (-5.0, 1.9, 3.9, 0.56, 1.44), (-9.5, 1.55, 3.0, 0.42, 1.66), (-13.0, 1.25, 2.2, 0.3, 1.82), (-14.0, 1.0, 1.1, 0.14, 1.88)], inverte=True)
            motor(b, 5.0, 1.15, 3.9, (1,), 8)
            motor(b, -5.0, 1.15, 3.9)
            for s in (1, -1): asa(b, [(s * 0.7, -12.3, 2.5, 0.26, 2.0), (s * 4.6, -12.8, 1.5, 0.18, 2.1)], inverte=s < 0)
            leme = [[(g, y, -12.3 - recuo + corda * f) for f, g in ((0.5, 0), (0.4, 0.09), (0.1, 0.15), (-0.25, 0.09), (-0.5, 0.015), (-0.5, -0.015), (-0.25, -0.09), (0.1, -0.15), (0.4, -0.09))] for y, corda, recuo in ((1.9, 4.2, -0.3), (2.6, 3.4, 0), (4.2, 2.6, 0.7), (5.7, 1.9, 1.3), (6.3, 1.2, 1.7), (6.45, 0.5, 1.9))]
            b.k.rings(leme, lambda i, j: 'JumpOrange' if i >= 2 else 'EyeWhite', (True, True), True)
            b.casco([q for a in leme for q in a])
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
        with bloco('asa_caida').frame(12.5, 0.55, -6.5, 64, 4, -6) as b:
            asa(b, [(-2.9, 0.1, 3.4, 0.46, 0), (0.5, 0, 2.7, 0.36, 0.05), (3.6, -0.25, 1.9, 0.26, 0.1), (4.5, -0.5, 0.9, 0.12, 0.12)])
            motor(b, -1.2, -0.25, 1.9, (0, 3), 14)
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
    for x, z in ((-12, 8), (13, 12), (2, -20)): o.luzes.append((None, x, 3.5, z, 'HotSpark', 14, 2.2))
    cima = [tuple(m @ Vector(p)) for p in ((-1.0, 1.95, -6.5), (0.8, 2.05, 5.6), (-4.0, 1.75, 1.6), (-9.5, 1.95, 1.4), (-12.6, 2.0, 1.1), (7.2, 1.85, 1.6), (0.2, 2.2, -2.2), (0.6, 2.5, -10.4), (-0.6, 1.65, 7.6), (-7.2, 1.85, 2.0))]
    jardim(o, cima, 'casco', 0.75, 5)
    jardim(o, [(-9, 12), (11.5, 14), (15, -2), (-14, -2), (-17, 9), (4, 20), (-3, -19), (9, -14), (19, 8), (-18, -14), (22, -6), (-8, -20)], 'chao', 1.2, 2)
    mata_de_algas(o, [(-13, 15), (17, 16), (18, -12), (-20, 2), (-12, -18), (8, 23), (25, 2)], 3.6, 3)
    cabo_guia(o, [(7.6, 1.5, -2.6), tuple(m @ Vector((2.4, 0.6, -3.0))), tuple(m @ Vector((0.9, 1.3, 0))), tuple(m @ Vector((0.9, 1.3, 7.6)))])
    boia_de_marca(o, 9.5, -4, 11)
    rede_de_luz(o, (7.6, 5.6, -2.6), (9.5, -4), 11)
    o.luzes.append((None, 3, 7.0, 3, 'EyeWhite', 17, 3.8))
    cacadores(o, (-9, 5, 10, 90))
    olhares(o, ('chegada', (20, 6, 21), (0, 2, 2), 22), ('lado', (17, 3.5, -13), (0, 2.4, -2), 22), ('carga', tuple(m @ Vector((0.3, 0.4, 6.8))), tuple(m @ Vector((0, -0.6, -6))), 20), ('cabine', tuple(m @ Vector((0.9, 0.7, 7.2))), tuple(m @ Vector((-0.3, -0.4, 10.4))), 22), ('rabo', (-13, 5, -19), (-3, 3, -8), 22))
    o.termina()


def ossada():
    o = Obra('ossada', 'MAR/', 'Cemitério da Baleia')
    fundo_do_mar(o, 13.0, 34)
    o.alcance = 36
    c0 = Vector((-1.2, 2.4, -9.5))
    eixo_ = lambda t: Vector((3.2 * math.sin(t * 2.4) - 1.2, 3.5 - 2.9 * suave(0.45, 1, t) - 1.1 * (1 - suave(0, 0.11, t)), -9.5 + 29 * t))

    def rocha_toca(b):
        linhas, n, aneis = [], 18, 7
        ruido_ = random.Random(8)
        tab = [[ruido_.uniform(0.88, 1.12) for _ in range(n)] for _ in range(aneis + 1)]
        for i in range(aneis + 1):
            f = math.pi / 2 * i / aneis
            linhas.append([(math.sin(math.tau * j / n) * math.cos(f) * 7.2 * tab[i][j] + 0.01, -0.9 + math.sin(f) * 6.4 * (tab[i][j] if i < aneis else 1), math.cos(math.tau * j / n) * math.cos(f) * 6.4 * tab[i][j]) for j in range(n)])
        boca = lambda i, j: i < 3 and j in (8, 9, 10) or i < 2 and j in (3, 4)
        casca(b, linhas, 0.8, lambda i, j: ('RockDark', 'RockMid', 'MossRock')[(i * 3 + j * 5) % 7 % 3], lambda i, j: 'RockDark' if (i + j) % 3 else 'CavernMossDark', lambda i, j: not boca(i, j), eixo=lambda i, j: (0, 1.5, 0), volta=True)

    def esqueleto_baleia():
        b = bloco('ossada')
        n = 27
        for i in range(n):
            t = i / (n - 1)
            p, q = eixo_(t), eixo_(min(1, t + 0.01))
            r = 0.52 * (1 - 0.72 * t)
            d = (q - p).normalized() if t < 1 else (p - eixo_(t - 0.01)).normalized()
            varre(b, [p - d * 0.42, p - d * 0.3, p + d * 0.3, p + d * 0.42], [r * 1.12, r * 0.94, r * 0.94, r * 1.12], 'Bone' if i % 3 else 'OldBone', 12, solido=True)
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
                varre(b, pts, lambda k: 0.13 + 0.11 * math.sin(math.pi * min(1, k * 1.15 + 0.12)) * (1 - 0.3 * k), 'Bone' if (i + s) % 3 else 'OldBone', 10, chato=0.7, solido=True)
        for k, (x, z, g) in enumerate(((5.2, 1.6, 40), (-6.4, 7.5, 110))): varre(b, [(x + math.sin(math.radians(g)) * u, 0.16 + 0.5 * math.sin(u * 0.75 + 0.3), z + math.cos(math.radians(g)) * u) for u in [q * 0.5 for q in range(9)]], lambda v: 0.19 * (1 - 0.4 * v), 'OldBone', 7, solido=True)
        c = eixo_(0)
        osso = lambda i, j: 'Bone' if j % 20 < 6 or j % 20 > 14 else 'OldBone'
        with b.frame(c.x, c.y - 1.15, c.z - 0.2, 188, 4):
            secoes = ((-0.1, 0.55, 0.75, 0.55, 0.15), (0.15, 1.0, 1.0, 0.75, 0.1), (0.55, 1.45, 1.22, 0.85, 0.05), (1.1, 1.7, 1.25, 0.9, 0), (1.7, 1.68, 1.1, 0.88, -0.02), (2.3, 1.45, 0.92, 0.8, -0.05), (2.9, 1.2, 0.78, 0.66, -0.06), (3.6, 1.06, 0.62, 0.5, -0.05), (4.5, 0.94, 0.48, 0.38, -0.02), (5.5, 0.8, 0.36, 0.29, -0.06), (6.5, 0.62, 0.27, 0.22, -0.18), (7.4, 0.42, 0.2, 0.17, -0.36), (8.1, 0.22, 0.14, 0.12, -0.54), (8.5, 0.05, 0.05, 0.04, -0.66))

            def anel_(z, w, cima, baixo, y):
                pts = []
                for j in range(20):
                    a = math.tau * j / 20
                    s_, c_ = math.sin(a), math.cos(a)
                    pts.append((w * math.copysign(abs(s_) ** 0.85, s_), y + (cima * max(0, c_) ** (1.5 if z > 2.5 else 1.0) if c_ > 0 else -baixo * (-c_) ** 0.6), z))
                return pts
            aneis = [anel_(*q) for q in secoes]
            b.k.rings(aneis, osso, (True, True), True)
            for a, c_ in zip(aneis[::2], aneis[2::2]): b.casco(a + c_)
            for s in (-1, 1):
                varre(b, [(s * 1.35, 0.25, 0.75), (s * 1.95, 0.2, 0.95), (s * 2.42, 0.02, 1.5), (s * 2.4, -0.02, 2.15), (s * 2.0, 0.08, 2.75), (s * 1.3, 0.1, 3.1), (s * 0.8, 0.05, 3.3)], [0.38, 0.33, 0.27, 0.24, 0.25, 0.27, 0.2], 'Bone', 12, solido=True)
                bola(b.k, (s * 1.34, 0.12, 2.15), 0.5, 'BarkDark', 2, forma=(0.9, 0.85, 0.95), liso=True)
                bola(b.k, (s * 0.24, 0.66, 3.35), 0.24, 'BarkDark', 2, forma=(0.62, 0.4, 1.9), liso=True)
            for y_ in (0.12,): varre(b, [(0, 1.16, 0.7), (0, 1.28, 1.5), (0, 1.05, 2.4), (0, 0.84, 3.0)], [0.08, 0.16, 0.14, 0.05], 'Bone', 10)
        with b.frame(c.x, 0, c.z - 0.2, 188):
            for s in (-1, 1):
                pts = [(2.0, 0.45, 0.5), (2.55, 0.42, 1.6), (2.85, 0.36, 3.2), (2.65, 0.3, 5.0), (2.0, 0.26, 6.8), (1.15, 0.24, 8.2), (0.35, 0.24, 9.0)]
                if s < 0: pts = [(x + 1.3 + 0.16 * z, y * 0.75, z - 1.4) for x, y, z in pts]
                varre(b, [(s * x, y, z) for x, y, z in pts], [0.3, 0.42, 0.36, 0.31, 0.28, 0.24, 0.14], 'Bone', 12, chato=0.75, solido=True)
                bola(b.k, (s * pts[0][0], pts[0][1] + 0.18, pts[0][2] + 0.2), 0.36, 'OldBone', 2, liso=True)
        for s, px, pz, g in ((1, 5.4, -5.2, 70), (-1, -6.6, -4.4, -62)):
            with b.frame(px, 0.14, pz, g):
                b.k.rings([[(math.sin(math.radians(a)) * r, h, -1.3 + math.cos(math.radians(a)) * r) for a in range(-52, 53, 13)] + [(math.sin(math.radians(a)) * r * 0.2, h, -1.3 + math.cos(math.radians(a)) * r * 0.2) for a in range(52, -53, -26)] for r, h in ((1.15, -0.1), (1.2, 0.0), (1.05, 0.1))], 'OldBone', (True, True))
                varre(b, [(0, 0.1, 0.1), (0, 0.16, 0.5), (0, 0.1, 1.0)], [0.26, 0.19, 0.24], 'Bone', 10)
                for x_ in (-0.17, 0.17): varre(b, [(x_, 0.08, 1.15), (x_ * 1.2, 0.1, 1.9), (x_ * 1.4, 0.06, 2.7)], [0.17, 0.11, 0.15], 'Bone', 9)
                for d_ in range(4):
                    for e_ in range(5 - (d_ == 0) - (d_ == 3)):
                        x0_, z0_ = (d_ - 1.5) * 0.24 * (1 + e_ * 0.22), 3.0 + e_ * 0.52
                        varre(b, [(x0_, 0.06, z0_), (x0_ * 1.06, 0.07, z0_ + 0.2), (x0_ * 1.14, 0.06, z0_ + 0.42)], [0.09 - e_ * 0.009, 0.06 - e_ * 0.006, 0.08 - e_ * 0.009], 'Bone' if e_ % 2 else 'OldBone', 7)
        p = eixo_(0.34) + Vector((0.2, 0.35, 0))
        varre(b, [p, p + Vector((1.1, 2.3, -0.8)), p + Vector((1.25, 2.6, -0.9))], [0.045, 0.05, 0.02], 'Rust', 7)
        varre(b, [p + Vector((1.1, 2.3, -0.8)), (4.4, 0.7, -3.4), (6.5, 0.08, -4.2), (8.6, 0.06, -3.0)], [0.03, 0.03, 0.03, 0.03], 'Rope', 6)
        with bloco('toca').frame(10.5, 0, 13.5, 35): rocha_toca(bloco('toca'))
        for i, (x, z, rx, rz, h) in enumerate(((-6, 1, 2.2, 7, 0.9), (4.6, 7, 2, 5, 0.7), (-1, -18, 6, 3, 1.2), (10, 21, 8, 3, 1.5), (18, 12, 3, 6, 1.5), (-15, 12, 6, 5, 1.1), (16, -12, 6, 5, 0.9))): duna(bloco('areia'), x, z, rx, rz, h, i + 3, i * 11)
    o.depois.append(esqueleto_baleia)
    bolsa_de_ar(o, 'toca', 8.3, 12.7, 11.4, 15.6, 3.15, 4.9)
    o.ponto(None, 'caixa', 'tesouro_final', 12.2, 0.02, 14.8, 215, 1, 1, 1)
    for x, z, t in ((9.0, 14.8, 'Gold'), (11.5, 12.0, 'Gold'), (10.3, 15.6, 'Gold'), (-1.4, 1, 'Outdoor'), (-0.4, 4.6, 'Gold'), (7.8, -3.6, 'Hunting'), (-3.4, -14.5, 'Outdoor')): o.ponto(None, 'saque', t, x, 0.05, z, 0)
    o.ponto(None, 'caixa', 'tesouro', 0.6, 0.02, 2.2, 20, 1, 1, 1)
    for x, y, z, c_, al in ((10.5, 2.4, 13.5, 'HotSpark', 9), (10.5, 4.0, 13.5, 'TorchGlow', 8), (-0.6, 1.6, 1, 'HotSpark', 11), (1, 1.4, 8, 'LumeViolet', 11), (-9, 3, -6, 'HotSpark', 14), (9, 3, -12, 'LumeViolet', 13), (-10, 3, 15, 'TorchGlow', 13)): o.luzes.append((None, x, y, z, c_, al, 2.6))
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
    sino_de_ar(o, -10.5, 0, -6.5, 30)
    rede_de_luz(o, (-10.5, 5.6, -6.5), (-11, -9), 13)
    cabo_guia(o, [(-10.5, 1.6, -6.5), (-4.2, 2.6, 0), (2.8, 4.4, 6.5), (7.4, 2.6, 9.0), (9.4, 2.2, 12.2)])
    o.luzes.append((None, c0.x, 5.4, c0.z - 4.0, 'EyeWhite', 17, 4.2))
    o.luzes.append((None, 0.4, 2.2, -2.2, 'TorchGlow', 12, 3.0))
    olhares(o, ('chegada', (-17, 7, -18), (0, 2.6, 2), 22), ('cabeca', (-7, 2.2, -17), (-1, 2.2, -10), 22), ('costelas', (-1.2, 1.5, -4), (1.6, 2.2, 9), 18), ('toca', (4.5, 2.6, 4.5), (10.5, 2.2, 13.5), 22), ('toca_dentro', (11.9, 3.9, 12.3), (9, 1.6, 15), 18), ('alto', (14, 12, -8), (0, 1, 4), 24))
    o.termina()


if __name__ == '__main__':
    for nome in args():
        if nome in ('aviao_afundado', 'ossada'): globals()[nome]()
