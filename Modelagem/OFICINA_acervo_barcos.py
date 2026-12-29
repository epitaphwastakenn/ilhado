from OFICINA_acervo_mecanica import *


@cid('bote', 1.45, 3.68, 0.78, 'bote a remo de 3,6 m; ponha a água em y 0,25', solido=[(-0.7, 0, -1.7, 0.7, 0.3, 1.4)], centra='', fora=True, variantes=3, inteiro=True)
def bote(p, rng, i):
    cor, faixa, fundo = (('EyeWhite', 'HullRed', 'BossReserved07'), ('AirlinerTeal', 'EyeWhite', 'HullRed'), ('DrillPaint', 'BossReserved05', 'PineDark'))[i]
    c = Casco(3.52, 1.33, 0.5, popa=0.76, bico=0.2, lanca=0.24, pe=0.17, alca=0.05, cheio=0.6, base=0.064)
    c.monta(p, lambda j: fundo if j < 2 else faixa if j == 6 else cor, 0.146, 16, 7, 0.013, 0.035, 'WoodLight', 'WoodDark')
    c.espelho(p, cor, 0.045, 0.03, topo='WoodDark')
    c.roda_proa(p, 'WoodDark', 0.06, 0.08, sobe=0.06, ferro='SteelGrayLight')
    c.verdugo(p, 'WoodDark', 0.055, 0.035, sobe=0.012)
    c.verdugo(p, 'PlankLight', 0.022, 0.03, v=0.86, sai=0.016)
    c.cavernas(p, [0.12 + q * 0.093 for q in range(9)], 0.146, 'WoodDark', 0.028, 0.035)
    c.tabuado(p, 0.156, 6, ('PlankLight', 'WoodLight'), 0.04, 0.86, 0.014, 0.035, 8, meia=0.82)
    for z, l in ((-1.22, 0.3), (-0.2, 0.25), (0.76, 0.24)): c.banco(p, z, 0.35, l, 'PlankLight', 0.032, 'WoodDark', 0.035)
    for z in (-0.2, 0.76): p.cano([(0, 0.14, z), (0, 0.35, z)], 0.022, 'WoodDark', 8)
    for s in (-1, 1):
        remo(p, (s * 0.3, 0.408, -1.36), (s * 0.2, 0.408, 0.98), pa=faixa, r=0.02, giro=4 * s)
        t = c.t_de(-0.02)
        forqueta(p, s * (c.meia(t) - 0.012), c.borda(t) + 0.03, -0.02, s)
    balde(p, 0.24, 0.164, -0.72, 0.105, 0.19, ('BossReserved07', 'HullRed', 'EyeWhite')[i])
    rolo(p, -0.02, 0.166, 1.1, 0.14, 3, 1, 0.013, sobra=False)
    argola_proa(p, 0.5, c.z(1, 0.5) + 0.05)


amarracao('bote', (0, 0.446, 1.729), (0.3, 0.55, -1.72))


@cid('barco_pequeno', 1.44, 3.7, 0.86, solido=[(-0.66, 0, -1.7, 0.66, 0.4, 1.5)], centra='', familia='vila', inteiro=True)
def barcoPequeno(p, rng, i):
    c = Casco(3.5, 1.32, 0.52, popa=0.7, bico=0.26, lanca=0.2, pe=0.2, alca=0.08, base=0.072)
    c.monta(p, lambda j: ('WoodLight', 'BarkLight', 'WoodLight', 'Rust', 'WoodLight', 'BarkLight', 'WoodDark')[j], 0.154, 14, 7, 0.016, 0.035, 'WoodLight', 'WoodDark')
    c.espelho(p, 'BarkLight', 0.045, 0.03, topo='WoodDark')
    c.roda_proa(p, 'WoodDark', 0.065, 0.09, sobe=0.05)
    c.verdugo(p, 'WoodDark', 0.06, 0.04, sobe=0.014)
    c.cavernas(p, [0.12 + q * 0.12 for q in range(7)], 0.154, 'WoodDark', 0.032, 0.035)
    c.tabuado(p, 0.163, 5, ('PlankDark', 'WoodLight'), 0.04, 0.86, 0.014, 0.035, 8, meia=0.82)
    for z, l in ((-1.15, 0.28), (-0.2, 0.25), (0.75, 0.24)): c.banco(p, z, 0.35, l, 'PlankLight', 0.035, 'WoodDark', 0.035)
    for s in (-1, 1):
        remo(p, (s * 0.31, 0.408, -1.3), (s * 0.19, 0.408, 0.98), 'LogLight', 'PlankLight', r=0.021, giro=3 * s)
        t = c.t_de(0.0)
        forqueta(p, s * (c.meia(t) - 0.012), c.borda(t) + 0.03, 0.0, s, 'MetalDark')
    rolo(p, 0, 0.17, 1.06, 0.15, 3, 2, 0.015, sobra=False)


amarracao('barco_pequeno', (0, 0.7, 1.7))


@cid('barco_virado', 1.5, 3.6, 0.8, solido='caixa', centra='', familia='vila')
def barcoVirado(p, rng, i):
    for z in (-0.95, 0.8):
        lenho(p, (-0.72, 0.075, z), (0.72, 0.075, z), 0.075, 'BarkDark', lados=9, seed=int(z * 10) + 20, nos=1)
    c = Casco(3.45, 1.32, 0.52, popa=0.7, bico=0.12, lanca=0.18, pe=0.16, alca=0.03)
    with p.frame(0, 0.71, 0, 0, 0, 180):
        c.monta(p, lambda j: ('PlankDark', 'BarkLight', 'WoodDark', 'PlankDark', 'WoodDark', 'BarkLight', 'DiverCanvasDark')[j], 0.13, 14, 7, 0.018, 0.035, 'WoodLight', 'WoodDark')
        c.espelho(p, 'PlankDark', 0.045, 0.0)
        c.roda_proa(p, 'WoodDark', 0.065, 0.085, sobe=0.0)
        c.verdugo(p, 'WoodDark', 0.055, 0.04, sobe=-0.02)
        c.cavernas(p, [0.2 + q * 0.15 for q in range(5)], 0.13, 'WoodDark', 0.03, 0.035)
        for z in (-1.1, 0.6): c.banco(p, z, 0.33, 0.24, 'PlankLight', 0.035, 'WoodDark', 0.035)
        for t, v, g in ((0.35, 0.42, 1), (0.62, 0.5, -1)):
            a, d, e = c.ponto(t, v - 0.09, g, 0.014), c.ponto(t, v + 0.09, g, 0.014), c.ponto(t + 0.11, v + 0.09, g, 0.014)
            f = c.ponto(t + 0.11, v - 0.09, g, 0.014)
            n = (d - a).cross(f - a).normalized() * (0.012 if ((d - a).cross(f - a)).x * g > 0 else -0.012)
            p.aneis([[a, d, e, f], [q + n for q in (a, d, e, f)]], 'MetalPlateDark')
            for q in (a, d, e, f):
                m = q.lerp((a + e) / 2, 0.16) + n
                p.bola(tuple(m), 0.011, 'SteelGrayLight', 0, em='d')


@cid('p_barco_pesca', 3.4, 9.0, 4.6, 'traineira de casaria na popa; proa em +z; água em y 0,62; convés em 1,3', familia='cais', variantes=3, centra='', fora=True, inteiro=True, solido=[(-1.45, 0.0, -4.2, 1.45, 1.3, 2.2), (-0.9, 0.2, 2.2, 0.9, 1.35, 3.7), (-0.98, 1.3, -2.9, 0.98, 3.4, -0.6), (-1.55, 1.2, -4.2, -1.38, 1.62, 1.8), (1.38, 1.2, -4.2, 1.55, 1.62, 1.8)])
def barcoPescaPorto(p, rng, i):
    cor, faixa, fundo = (('BossReserved07', 'EyeWhite', 'RotFlesh'), ('PineMid', 'BlossomYellow', 'RotFlesh'), ('HullRed', 'EyeWhite', 'BossReserved05'))[i]
    c = Casco(8.7, 3.02, 1.56, popa=0.82, bico=0.62, lanca=0.6, pe=0.42, alca=0.1, base=0.12, poapa=0.34)
    traineira(p, rng, c, cor, faixa, fundo, 'EyeWhite', 1.3, (-2.85, -0.75, 0.94, 1.95), 0.35, 4.6, 1.0, 2.05, ('ESTRELA', 'DONA LUZ', 'VENTANIA')[i])


amarracao('p_barco_pesca', (1.127, 1.9, 2.436), (-1.127, 1.9, 2.436), (1.326, 1.695, -3.306), (-1.326, 1.695, -3.306))


@cid('barco_pesca', 3.40, 9.08, 6.30, 'traineira de 9 m; proa em +z; ponha a água em y 0,75; conves em 1,0', solido=[(-1.45, 0, -4.4, 1.45, 1.02, 2.2), (-0.9, 0.3, 2.2, 0.9, 1.02, 3.6), (-1.55, 0.9, -4.4, -1.35, 1.55, 2.0), (1.35, 0.9, -4.4, 1.55, 1.55, 2.0), (-1.4, 0.9, -4.5, 1.4, 1.6, -4.3), (-0.95, 1.0, 0.1, 0.95, 3.1, 2.1)], centra='', fora=True, variantes=3, inteiro=True)
def barcoPesca(p, rng, i):
    cor, faixa, fundo = (('BossReserved05', 'EyeWhite', 'RotFlesh'), ('VerdigrisDark', 'BlossomYellowDark', 'RotFlesh'), ('HullRed', 'EyeWhite', 'BossReserved05'))[i]
    c = Casco(8.8, 3.02, 1.5, popa=0.82, bico=0.72, lanca=0.6, pe=0.42, alca=0.12, base=0.12, poapa=0.34)
    traineira(p, rng, c, cor, faixa, fundo, 'WoodLight', 1.0, (0.1, 2.05, 0.93, 2.0), -0.3, 6.25, -1.35, -2.75, ('ESTRELA', 'BOA MARÉ', 'ANDORINHA')[i])


amarracao('barco_pesca', (1.127, 1.88, 2.464), (-1.127, 1.88, 2.464), (1.326, 1.643, -3.344), (-1.326, 1.643, -3.344))


@cid('mato_caiaque', 1.00, 3.48, 1.37, 'dois caiaques no suporte; compridos em z', fora=True)
def matoCaiaque(p, rng, i):
    for z in (-0.9, 0.9):
        for s in (-1, 1):
            chanfro(p, s * 0.45 - 0.045, 0, z - 0.045, s * 0.45 + 0.045, 1.12, z + 0.045, 'WoodDark', 0.01)
            barrote(p, (s * 0.45, 0.42, z + 0.03 * s), (s * 0.45, 0.04, z + (0.28 if z > 0 else -0.28)), 0.05, 0.05, 'PlankDark')
        for y in (0.3, 0.94):
            chanfro(p, -0.5, y - 0.04, z - 0.03, 0.5, y + 0.035, z + 0.03, 'WoodLight')
            for s in (-1, 1):
                p.cano([(s * 0.36, y + 0.1, z), (s * 0.24, y + 0.045, z), (0, y + 0.036, z)], 0.028, 'Rubber', 8, 0.05, tampas=(True, False))
                parafuso(p, (s * 0.45, y, z + 0.045 if z > 0 else z - 0.045), 'z', 0.014, 0.012, 'SteelGrayLight', 'd', 1 if z > 0 else -1)
    for s in (-1, 1): chanfro(p, s * 0.45 - 0.03, 0.02, -0.9, s * 0.45 + 0.03, 0.09, 0.9, 'WoodDark')
    for y, cor, fita, g in ((0.332, 'JumpOrange', 'EyeWhite', 0), (0.972, 'BlossomYellow', 'BossReserved07', 180)):
        with p.frame(0, y, 0, g):
            def secao(z, m=14):
                t = abs(z) / 1.72
                w = 0.315 * max(0.0, 1 - t ** 2.3) ** 0.72 + 0.012
                sobe = 0.13 * t ** 2.6
                f, topo = 0.0 + sobe, 0.27 + 0.045 * t ** 2 + 0.03 * (z > 0) * (1 - t)
                meio = 0.17 + sobe * 0.45
                if t > 0.995: f, topo = meio - (meio - f) * 0.45, meio + (topo - meio) * 0.45
                pts = []
                for k in range(m):
                    a = math.tau * k / m
                    c_, s_ = math.cos(a), math.sin(a)
                    x = w * math.copysign(abs(c_) ** 0.8, c_)
                    pts.append((x, meio + (topo - meio) * abs(s_) ** 0.95 if s_ > 0 else meio - (meio - f) * abs(s_) ** 0.75, z))
                return pts
            zs = [-1.735, -1.7, -1.63, -1.5, -1.2, -0.85, -0.45, 0.0, 0.45, 0.85, 1.2, 1.5, 1.63, 1.7, 1.735]
            p.aneis([secao(z) for z in zs], lambda q, k: cor if k < 7 else fita, liso=True)
            for s in (-1, 1): p.cano([(q[0 if s > 0 else 7][0] * 1.005, q[0][1], q[0][2]) for q in map(secao, zs)], 0.009, 'DrillIron', 5, em='d')
            boca = [(math.cos(math.tau * k / 20) * 0.215, 0.285 + 0.012 * math.cos(math.tau * k / 20) ** 2 * -1, -0.12 + math.sin(math.tau * k / 20) * 0.4) for k in range(20)]
            p.cano(boca, 0.024, 'Rubber', 7, fechado=True)
            dentro_ = lambda f, dy: [(x * f, yy + dy, -0.12 + (z + 0.12) * f) for x, yy, z in boca]
            p.aneis([dentro_(0.95, -0.04), dentro_(0.97, 0.004), dentro_(0.9, -0.004), dentro_(0.6, -0.012)], 'DrillIron', (True, True))
            gomo(p, [(0, 0.262, -0.2, 0.28, 0.26, 0.07), (0, 0.292, -0.2, 0.3, 0.28, 0.08), (0, 0.3, -0.2, 0.2, 0.18, 0.06)], 'SteelGrayDark')
            gomo(p, [(0, 0.28, -0.4, 0.26, 0.05, 0.02), (0, 0.33, -0.41, 0.24, 0.045, 0.02)], 'SteelGrayDark')
            for z, r in ((1.02, 0.1), (-1.02, 0.1)):
                yy = max(q[1] for q in secao(z))
                torneado(p, [(r * 1.12, -0.02), (r * 1.12, 0.008), (r, 0.014), (r * 0.3, 0.02)], 'DrillIron', (0, yy, z), 'y', 14, liso=True)
            for a, d in ((0.42, 0.78), (0.78, 0.42)):
                pt = lambda z, s: (s * 0.17, secao(z)[2][1] + 0.012, z)
                p.cano([pt(a, -1), (0, max(q[1] for q in secao((a + d) / 2)) + 0.012, (a + d) / 2), pt(d, 1)], 0.006, 'DrillIron', 4, em='d')
            for z in (-1.7, 1.7): p.cano([(-0.03, 0.31, z * 0.985), (0, 0.355, z * 0.985), (0.03, 0.31, z * 0.985)], 0.009, 'DrillIron', 5, em='d')
    with p.frame(0.47, 0.7, 0):
        p.cano([(0.0, 0, -0.95), (0.0, 0, 0.95)], 0.015, 'SteelGrayLight', 8)
        for s in (-1, 1): p.aneis([[(-0.016 * e, 0, s * z), (0, w, s * z), (0.016 * e, 0, s * z), (0, -w, s * z)] for z, w, e in ((0.9, 0.018, 1), (0.98, 0.06, 0.7), (1.12, 0.085, 0.5), (1.28, 0.08, 0.4), (1.36, 0.04, 0.3))], 'JumpOrange')
    for z in (-0.9, 0.9): p.cano([(0.44, 0.67, z), (0.485, 0.672, z), (0.49, 0.71, z)], 0.011, 'SteelGrayDark', 6)


@cid('bl_lancha', 2.46, 7.90, 2.02, 'lancha de passeio; proa em +z; ponha a água em y 0,55', fora=True, variantes=3, centra='', inteiro=True, solido=[(-1.15, 0, -3.5, 1.15, 0.85, 1.6), (-0.7, 0, 1.6, 0.7, 1.2, 3.2)])
def lancha(p, rng, i):
    cor, estofo = (('HullRed', 'Bone'), ('AirlinerTeal', 'EyeWhite'), ('JumpOrange', 'Bone'))[i]
    casca, piso = 'Airliner', 0.83
    c = Casco(7.0, 2.36, 1.12, popa=0.88, bico=0.26, lanca=1.0, pe=0.5, alca=0.0, cheio=0.5, meio=0.4, afina=2.0, poapa=0.05, corte=0.6)
    with p.frame(0, 0, 0.22):
        c.monta(p, lambda j: (casca, casca, casca, 'EyeWhite', cor, cor, 'EyeWhite')[j], piso - 0.02, 22, 7, 0.0, 0.2, 'EyeWhite', 'EyeWhite', 'WoodLight')
        with p.frame(0, 0.007, 0): c.espelho(p, casca, 0.07, 0.0)
        for v in (0.3, 0.44): c.verdugo(p, casca, 0.05, 0.028, v=v, t0=0.0, t1=0.9, sai=0.012)
        c.verdugo(p, 'SteelGrayLight', 0.03, 0.05, v=0.9, sai=0.02, t1=0.99)
        linhas = []
        for q in range(11):
            t = 0.56 + 0.43 * q / 10
            w, y = max(0.02, c.meia(t) - 0.02), c.borda(t)
            z = c.z(t, y)
            linhas.append([(-w, y - 0.03, z)] + [(w * k / 4, y + 0.012 + 0.085 * (1 - (k / 4) ** 2) * min(1, w * 1.4), z) for k in range(-4, 5)] + [(w, y - 0.03, z), (0, y - 0.05, z)])
        p.aneis(linhas, 'EyeWhite', liso=True)
        for s in (-1, 1):
            gomo(p, [(s * 0.34, c.borda(0.7) + 0.06, 1.25, 0.54, 1.15, 0.12), (s * 0.34, c.borda(0.7) + 0.125, 1.25, 0.6, 1.2, 0.14), (s * 0.34, c.borda(0.7) + 0.15, 1.25, 0.5, 1.1, 0.13)], estofo)
            p.cano([(s * 0.34 - 0.24, c.borda(0.7) + 0.147, 1.25), (s * 0.34 + 0.24, c.borda(0.7) + 0.147, 1.25)], 0.008, cor, 5, em='d')
        zp = 0.36
        c.tabuado(p, piso, 9, ('WoodLight', 'PlankLight', 'WoodLight'), 0.02, 0.55, 0.014, 0.2, 6, 0.014)
        yb = 1.1
        p.prisma([(zp - 0.05, piso - 0.02), (zp + 0.36, piso - 0.02), (zp + 0.36, 1.22), (zp + 0.12, 1.32), (zp - 0.2, 1.24), (zp - 0.2, 1.16), (zp - 0.05, 1.08)], 'x', -c.dentro(zp, 1.05, 0.19), c.dentro(zp, 1.05, 0.19), 'EyeWhite')
        with p.frame(0, 1.285, zp - 0.045, 180, -15.5):
            p.bloco(-0.85, 0, -0.14, 0.85, 0.012, 0.13, 'DrillIron')
            for q, x in enumerate((-0.68, -0.5, -0.32)):
                torneado(p, [(0.075, 0.01), (0.075, 0.025), (0.063, 0.03), (0.062, 0.02)], 'SteelGrayLight', (x, 0, 0), 'y', 14, (True, True), 'd')
                torneado(p, [(0.062, 0.02), (0.061, 0.023)], 'EyeWhite', (x, 0, 0), 'y', 14, (False, True), 'd')
                barrote(p, (x, 0.026, 0), (x + 0.03, 0.026, -0.045), 0.008, 0.004, 'HullRed', em='d')
        with p.frame(0.5, 1.2, zp - 0.24, 180, 28):
            torneado(p, [(0.03, -0.1), (0.045, 0.02)], 'DrillIron', (0, 0, 0), 'z', 10)
            manopla(p, (0, 0, 0.03), 0.165, 'z', 'DrillIron', 0.016, 3, cubo=0.04)
        chanfro(p, 0.86, 1.1, zp - 0.3, 0.94, 1.18, zp - 0.12, 'DrillIron')
        p.cano([(0.9, 1.17, zp - 0.21), (0.9, 1.33, zp - 0.24)], 0.012, 'SteelGrayLight', 7)
        p.bola((0.9, 1.34, zp - 0.24), 0.028, 'HullRed', 0)
        base = [Vector((x, y_, z)) for x, y_, z in ((-1.0, 1.16, -0.16), (-0.98, 1.24, 0.4), (-0.62, 1.3, 0.78), (0, 1.33, 0.88), (0.62, 1.3, 0.78), (0.98, 1.24, 0.4), (1.0, 1.16, -0.16))]
        topo = [Vector((x, y_, z)) for x, y_, z in ((-0.92, 1.3, -0.3), (-0.84, 1.68, 0.05), (-0.52, 1.8, 0.32), (0, 1.83, 0.4), (0.52, 1.8, 0.32), (0.84, 1.68, 0.05), (0.92, 1.3, -0.3))]
        b2, t2 = curvado(base, 3), curvado(topo, 3)
        for q in range(len(b2) - 1): p.v.face([b2[q], b2[q + 1], t2[q + 1], t2[q]], 'Glass', both=True)
        p.cano(t2, 0.019, 'SteelGrayLight', 7)
        p.cano(b2, 0.024, 'DrillIron', 6)
        for q in (1, 2, 4, 5): p.cano([base[q], topo[q]], 0.015, 'SteelGrayLight', 7)
        for s in (-1, 1):
            with p.frame(s * 0.5, piso, -0.55):
                torneado(p, [(0.17, 0.0), (0.17, 0.02), (0.05, 0.035), (0.045, 0.24), (0.12, 0.26)], 'SteelGrayLight', (0, 0, 0), 'y', 14, liso=True)
                gomo(p, [(0, 0.25, 0, 0.42, 0.42, 0.1), (0, 0.3, 0, 0.5, 0.5, 0.12), (0, 0.38, 0, 0.5, 0.5, 0.12), (0, 0.415, 0, 0.4, 0.4, 0.1)], estofo)
                linhas = []
                for yy, d, w, e in ((0.36, -0.2, 0.44, 0.12), (0.5, -0.24, 0.5, 0.12), (0.72, -0.27, 0.48, 0.11), (0.82, -0.28, 0.38, 0.08)): linhas.append([(u, yy, d + v) for u, v in redondo(w, e, 0.05, 3)])
                p.aneis(linhas, lambda q, k: cor if q == 1 else estofo, liso=True)
                for x in (-0.23, 0.23): gomo(p, [(x, 0.42, 0.0, 0.05, 0.3, 0.02), (x, 0.5, 0.0, 0.06, 0.34, 0.025), (x, 0.52, 0.0, 0.05, 0.3, 0.02)], cor)
        zb = -2.62
        larg = c.dentro(zb, piso + 0.1, 0.2)
        gomo(p, [(0, piso + 0.003, zb, larg * 2, 0.56, 0.04), (0, piso + 0.24, zb, larg * 2, 0.56, 0.04)], 'EyeWhite', liso=False)
        for x in (-larg * 0.66, 0, larg * 0.66):
            gomo(p, [(x, piso + 0.235, zb + 0.02, larg * 0.6, 0.52, 0.08), (x, piso + 0.3, zb + 0.02, larg * 0.655, 0.58, 0.1), (x, piso + 0.35, zb + 0.02, larg * 0.56, 0.48, 0.08)], estofo)
            p.aneis([[(x + u, yy, zb - 0.25 + d + v) for u, v in redondo(w, e, 0.045, 3)] for yy, d, w, e in ((piso + 0.28, 0.0, larg * 0.56, 0.1), (piso + 0.4, -0.02, larg * 0.65, 0.13), (piso + 0.58, -0.05, larg * 0.62, 0.11), (piso + 0.66, -0.06, larg * 0.5, 0.07))], lambda q, k: cor if q == 1 else estofo, liso=True)
        zt = c.z(0, 1.0)
        for s in (-1, 1):
            chanfro(p, s * 0.72 - 0.36, 0.7, zt - 0.36, s * 0.72 + 0.36, 0.76, zt - 0.03, 'EyeWhite', 0.015)
            for q in range(3): p.bloco(s * 0.72 - 0.3, 0.757, zt - 0.32 + q * 0.09, s * 0.72 + 0.3, 0.768, zt - 0.26 + q * 0.09, 'WoodLight', em='d')
            barrote(p, (s * 0.72, 0.7, zt - 0.28), (s * 0.72, 0.5, zt - 0.03), 0.05, 0.04, 'SteelGrayLight')
            for t in (0.1, 0.5, 0.82):
                o = c.ponto(t, 1.0, s, -0.07)
                cunho(p.k, (o.x, o.y + (0.035 if t > 0.55 else 0.0), o.z), -s * 12 if t > 0.55 else 0, 0.95)
            pts = []
            for q in range(7):
                t = 0.6 + q * 0.062
                o = c.ponto(t, 1.0, s, -0.08)
                pts.append(o + Vector((0, 0.3 if 0 < q else 0.02, 0)))
                if q: p.cano([o, o + Vector((0, 0.3, 0))], 0.012, 'SteelGrayLight', 6)
            p.cano(pts + [Vector((0, pts[-1].y + 0.01, c.z(1, c.borda(1)) - 0.12))], 0.016, 'SteelGrayLight', 7, 0.08)
            c.texto(p, ('SOL DA ILHA', 'BRISA', 'CORAL')[i], s, -1.0, 0.72, 0.19, 'EyeWhite', 1.7, 0.022)
        with p.frame(0, 1.12, zt - 0.02, 180): motor_popa(p, 'EyeWhite', cor, 1.12, cana=False, perna=0.86, nome='MARÉ 150')
        p.cano([(-0.78, piso + 0.55, zb - 0.3), (-0.78, 1.95, zb - 0.36)], [0.012, 0.007], 'SteelGrayLight', 6)
        torneado(p, [(0.03, 0), (0.03, 0.05), (0.02, 0.065)], 'Flash', (-0.78, 1.93, zb - 0.36), 'y', 10, em='g')


amarracao('bl_lancha', (0.777, 1.32, 2.461), (-0.777, 1.32, 2.461), (1.023, 1.157, -2.58), (-1.023, 1.157, -2.58))


@cid('p_amarrador', 0.68, 0.68, 0.62, 'cabeço de ferro do cais com três voltas de cabo; a corda até o barco é a função amarra', familia='cais', fora=True, centra='')
def amarradorPorto(p, rng, i):
    cabecoCais(p)
    tranca(p.k, (0, 0.16, 0), 0.128, 3, 0.026, abre=0.4, saida=[(0.19, 0.245, 0.1), (0.2, 0.12, 0.17), (0.12, 0.066, 0.23), (-0.06, 0.066, 0.24), (-0.2, 0.066, 0.13)])


@cid('amarrador', 0.67, 0.68, 0.65, 'cabeço de amarração do cais, com cabo', fora=True, centra='')
def amarrador(p, rng, i):
    cabecoCais(p, 'SteelGrayDark', 'HullRed', 0.245, 0.65)
    p.cano([(-0.2, 0.33, 0), (0.2, 0.33, 0)], 0.026, 'SteelGrayDark', 10)
    tranca(p.k, (0, 0.13, 0), 0.128, 3, 0.026, abre=2.2, saida=[(-0.17, 0.2, -0.1), (-0.22, 0.11, -0.03), (-0.22, 0.066, 0.1), (-0.08, 0.066, 0.23), (0.1, 0.066, 0.22)])


@cid('p_corda_rolo', 0.9, 0.9, 0.3, 'rolo de cabo grosso do cais', familia='cais', solido=None, centra='xyz', variantes=2)
def cordaRoloPorto(p, rng, i): rolo(p, -0.01, 0, 0.03, 0.35, 4, 3, 0.044, ('Rope', 'KhakiLight')[i])


@cid('p_ancora', 1.7, 0.84, 2.5, 'âncora almirantado de pé no pedestal de concreto, com corrente', familia='cais', solido=[(-0.6, 0, -0.32, 0.6, 2.4, 0.32)], centra='', fora=True, pegada=(-0.85, 0, -0.4, 0.85, 2.5, 0.4))
def ancoraPorto(p, rng, i):
    for w, d, y0, y1 in ((1.3, 0.72, 0, 0.12), (1.1, 0.54, 0.12, 0.24)): chanfro(p, -w / 2, y0, -d / 2, w / 2, y1, d / 2, 'ConcreteDark' if y0 == 0 else 'Concrete', 0.02)
    with p.frame(0, 0.16, 0): ferroAncora(p, 2.12, 1.62, 0.1)
    for s in (-1, 1): p.cano([(s * 0.25, 0.23, -0.12), (s * 0.25, 0.42, -0.1), (s * 0.25, 0.42, 0.1), (s * 0.25, 0.23, 0.12)], 0.02, 'SteelGrayDark', 7, 0.05)
    corrente(p, [(0, 2.2, 0.03), (0.1, 1.9, 0.12), (0.13, 1.4, 0.15), (-0.06, 1.0, 0.17), (0.02, 0.6, 0.2), (0.14, 0.33, 0.21), (0.32, 0.27, 0.16), (0.44, 0.265, -0.02)], 0.075, 0.013, 'Rust', 'k')


@cid('ancora', 1.67, 1.16, 2.01, 'âncora grande encostada, com corrente', fora=True)
def ancora(p, rng, i):
    with p.frame(0, 0.04, 0.12, 0, -13): ferroAncora(p, 1.82, 1.6, 0.088, 'SlateDark')
    corrente(p, [(0.0, 1.9, -0.36), (0.18, 1.5, -0.2), (0.45, 0.8, -0.02), (0.62, 0.25, 0.1), (0.7, 0.03, 0.22), (0.62, 0.03, 0.42), (0.3, 0.03, 0.5), (0.0, 0.03, 0.4), (-0.3, 0.03, 0.45)], 0.075, 0.014, 'Rust', 'k')


@cid('nav_lancha', 4.03, 12.96, 5.56, 'lancha de patrulha cinza; proa em +z; ponha a água em y 0,9', fora=True, solido=[(-1.8, 0, -6.3, 1.8, 1.68, 2.8), (-1.2, 0.4, 2.8, 1.2, 1.9, 5.2), (-1.15, 1.6, -1.8, 1.15, 4.0, 1.6)], centra='', inteiro=True)
def navLancha(p, rng, i):
    cz, esc, deck = 'LeadGray', 'DrillSteel', 1.62
    claroN = 'WolfGray'
    c = Casco(12.6, 3.86, 1.74, popa=0.9, bico=0.56, lanca=1.5, pe=0.7, alca=0.0, cheio=0.5, meio=0.4, afina=2.1, poapa=0.1, corte=0.62)
    c.monta(p, lambda j: ('RotFleshDark', 'RotFleshDark', 'RotFleshDark', 'DrillIron', claroN, claroN, claroN)[j], deck - 0.01, 24, 7, 0.0, 0.07, claroN, esc, esc)
    c.espelho(p, claroN, 0.07, 0.0)
    c.verdugo(p, 'Rubber', 0.1, 0.13, v=0.9, sai=0.03, t1=0.99)
    c.verdugo(p, claroN, 0.05, 0.03, v=0.3, sai=0.01, t1=0.9)
    linhas = []
    for q in range(17):
        t = 0.004 + 0.985 * (1 - (1 - q / 16) ** 1.3)
        y = max(deck, c.borda(t) - 0.14)
        w = c.dentro(c.z(t, y), y, 0.06)
        z = c.z(t, y)
        linhas.append([(-w, y - 0.03, z), (w, y - 0.03, z), (w, y + 0.012, z), (0, y + 0.035, z), (-w, y + 0.012, z)])
    p.aneis(linhas, esc)
    for q in range(12):
        z = -5.7 + q * 0.42
        for s in (-1, 1): p.bloco(s * 1.5 - 0.16, deck + 0.014, z - 0.12, s * 1.5 + 0.16, deck + 0.022, z + 0.12, 'WolfDark', em='d')
    pts = {-1: [], 1: []}
    for s in (-1, 1):
        for q in range(13):
            t = 0.02 + 0.93 * q / 12
            o = c.ponto(t, 1.0, s, -0.08)
            alto = Vector((0, 0.66, 0))
            pts[s].append(o + alto)
            p.cano([o - Vector((0, 0.03, 0)), o + alto], 0.018, 'SteelGrayLight', 7)
            torneado(p, [(0.045, -0.004), (0.04, 0.012)], 'SteelGrayDark', tuple(o), 'y', 8, em='d')
        fim = Vector((0, c.borda(1) + 0.6, c.z(1, c.borda(1)) - 0.1))
        p.cano(pts[s] + [fim], 0.019, 'SteelGrayLight', 7)
        p.cano([q - Vector((0, 0.32, 0)) for q in pts[s]] + [fim - Vector((0, 0.3, 0))], 0.011, 'SteelGrayLight', 6)
        c.texto(p, 'P-21', s, 3.0, 1.28, 0.5, 'EyeWhite', sai=0.016)
        for q, t in enumerate((0.07, 0.4, 0.74)):
            o = c.ponto(t, 1.0, s, -0.17)
            cunho(p.k, (o.x, max(deck + 0.02, c.borda(t) - 0.1), o.z), 0, 1.5, 'SteelGrayDark')
    p.cano([(0, c.borda(1) - 0.1, c.z(1, c.borda(1)) - 0.12), (0, c.borda(1) + 0.62, c.z(1, c.borda(1)) - 0.1)], 0.02, 'SteelGrayLight', 7)
    p.prisma([(-1.9, deck - 0.02), (1.75, deck - 0.02), (1.62, 2.55), (-1.85, 2.55)], 'x', -1.2, 1.2, claroN, encolhe=0.035)
    p.aneis([[(-w, y, a), (w, y, a), (w, y, b_), (-w, y, b_)] for w, y, a, b_ in ((1.16, 2.53, -1.7, 1.56), (1.04, 3.5, -1.62, 1.02))], claroN)
    p.aneis([[(-w, y, a), (w, y, a), (w, y, b_), (-w, y, b_)] for w, y, a, b_ in ((1.16, 3.49, -1.82, 1.24), (1.22, 3.53, -1.88, 1.32), (1.22, 3.59, -1.88, 1.32), (1.12, 3.64, -1.78, 1.2))], esc)
    giro = math.degrees(math.atan2(0.54, 0.97))
    for x in (-0.7, 0.0, 0.7):
        with p.frame(x, 3.04, 1.283, 0, -giro): janela(p, 0.56, 0.62, 'CharLens', 'DrillIron', 0.035, 0.03)
        with p.frame(x + 0.1, 3.27, 1.21, 0, -giro): p.cano([(0, 0.05, -0.03), (0, 0.05, 0.03), (-0.16, -0.33, 0.012)], 0.007, 'DrillIron', 5, em='d')
    for s in (-1, 1):
        for z in (-0.35, 0.5):
            with p.frame(s * 1.098, 3.05, z, s * 90, -7): janela(p, 0.6, 0.55, 'CharLens', 'DrillIron', 0.035, 0.03)
        with p.frame(s * 1.2, deck, -0.9, s * 90):
            chanfro(p, -0.36, 0.06, -0.02, 0.36, 0.9, 0.04, claroN, 0.015)
            chanfro(p, -0.31, 0.11, 0.03, 0.31, 0.85, 0.055, 'DrillSteel', 0.01)
            manopla(p, (0, 0.5, 0.085), 0.1, 'z', 'SteelGrayLight', 0.012, 4)
            p.cano([(0, 0.5, 0.04), (0, 0.5, 0.09)], 0.016, 'SteelGrayLight', 7)
        for z in (0.35, 1.05): vigia(p, (s * 1.2, 2.15, z), 'x', 0.13, 'SteelGrayDark', s)
        p.cano([(s * 1.23, 2.45, -1.6), (s * 1.28, 2.45, -1.55), (s * 1.28, 2.45, 1.4), (s * 1.22, 2.45, 1.45)], 0.015, 'SteelGrayLight', 6)
    with p.frame(0.55, deck, -1.86, 180):
        chanfro(p, -0.38, 0.05, -0.02, 0.38, 1.7, 0.03, claroN, 0.015)
        chanfro(p, -0.32, 0.12, 0.02, 0.32, 1.63, 0.05, 'DrillSteel', 0.01)
        vigia(p, (0, 1.32, 0.045), 'z', 0.12, 'SteelGrayDark')
        p.cano([(0.24, 0.8, 0.045), (0.24, 0.8, 0.1), (0.12, 0.8, 0.1)], 0.013, 'SteelGrayLight', 7)
    for q in range(6): p.cano([(-0.85, 1.85 + q * 0.3, -1.7 - (0.13 if q < 3 else -0.1)), (-0.85, 1.85 + q * 0.3, -1.96), (-0.45, 1.85 + q * 0.3, -1.96), (-0.45, 1.85 + q * 0.3, -1.7 - (0.13 if q < 3 else -0.1))], 0.014, 'SteelGrayLight', 6)
    for x in (-0.35, 0.35): p.cano([(x, 3.62, -1.55), (0, 4.75, -1.25)], 0.035, 'SteelGrayLight', 8)
    p.cano([(0, 3.62, -0.55), (0, 4.75, -1.25)], 0.035, 'SteelGrayLight', 8)
    p.cano([(0, 4.7, -1.25), (0, 5.5, -1.25)], [0.045, 0.018], 'SteelGrayLight', 9)
    torneado(p, [(0.09, 4.52), (0.13, 4.56), (0.13, 4.7), (0.09, 4.74)], 'EyeWhite', (0, 0, -1.25), 'y', 14)
    p.aneis([[(x, 4.76 + y_, -1.25 + z_) for y_, z_ in ((0, -0.06), (0, 0.06), (0.09, 0.085), (0.12, 0.03), (0.12, -0.05))] for x in (-0.72, 0.72)], 'EyeWhite')
    p.cano([(-0.5, 5.02, -1.25), (0.5, 5.02, -1.25)], 0.018, 'SteelGrayLight', 7)
    for s in (-1, 1):
        p.cano([(s * 0.46, 5.02, -1.25), (s * 0.46, 5.5, -1.27)], [0.01, 0.005], 'EyeWhite', 5)
        torneado(p, [(0.05, 0), (0.06, 0.02), (0.06, 0.1), (0.04, 0.13)], 'LightBladeRed' if s < 0 else 'LightBladeGreen', (s * 1.05, 3.63, 0.95), 'y', 10, em='g')
    p.cano([(0.72, 3.6, 0.3), (0.72, 3.86, 0.3)], 0.03, 'SteelGrayDark', 8)
    torneado(p, [(0.09, -0.12), (0.16, -0.08), (0.19, 0.08), (0.17, 0.1)], 'SteelGrayDark', (0.72, 3.98, 0.32), 'z', 14, liso=True)
    torneado(p, [(0.165, 0.09), (0.05, 0.11)], 'Flash', (0.72, 3.98, 0.32), 'z', 14, (False, True), em='g')
    torneado(p, [(0.25, 0), (0.27, 0.03), (0.27, 0.12), (0.22, 0.2), (0.01, 0.26)], 'EyeWhite', (-0.6, 3.62, 0.2), 'y', 16, liso=True)
    zc, yc = 3.35, 0
    base = max(deck, c.borda(c.t_de(zc, 1.7)) - 0.14) + 0.02
    torneado(p, [(0.5, -0.03), (0.5, 0.04), (0.42, 0.06), (0.36, 0.34), (0.42, 0.38), (0.42, 0.43), (0.1, 0.45)], esc, (0, base, zc), 'y', 20)
    for q in range(10): parafuso(p, (math.cos(math.tau * q / 10) * 0.455, base + 0.045, zc + math.sin(math.tau * q / 10) * 0.455), 'y', 0.016, 0.014)
    for s in (-1, 1): p.prisma([(zc - 0.24, base + 0.42), (zc + 0.18, base + 0.42), (zc + 0.08, base + 0.86), (zc - 0.1, base + 0.86)], 'x', s * 0.27 - 0.025, s * 0.27 + 0.025, claroN)
    yg = base + 0.76
    p.cano([(-0.31, yg, zc), (0.31, yg, zc)], 0.05, 'DrillIron', 12)
    chanfro(p, -0.2, yg - 0.12, zc - 0.5, 0.2, yg + 0.12, zc + 0.3, 'DrillIron', 0.02)
    for x in (-0.09, 0.09):
        torneado(p, [(0.05, 0), (0.05, 0.4), (0.028, 0.44), (0.028, 1.2), (0.045, 1.22), (0.045, 1.36), (0.022, 1.36), (0.02, 1.3)], 'MetalDark', (x, yg, zc + 0.28), 'z', 12)
        for q in range(5): p.torno([(0.054, 0.05 + q * 0.07), (0.054, 0.08 + q * 0.07)], 'DrillIron', 12, (x, yg, zc + 0.28), 'z', em='d')
        p.cano([(x * 1.6, yg - 0.04, zc - 0.48), (x * 2.4, yg - 0.06, zc - 0.72)], 0.02, 'DrillIron', 8)
    p.aneis([[(sx * w, yg + y_, zc + 0.34 + d) for sx, w, y_ in ((-1, 0.62, -0.3), (-1, 0.62, 0.22), (-1, 0.42, 0.46), (-1, 0.22, 0.46), (-1, 0.22, 0.08), (1, 0.22, 0.08), (1, 0.22, 0.46), (1, 0.42, 0.46), (1, 0.62, 0.22), (1, 0.62, -0.3))] for d in (0, 0.03)], claroN)
    chanfro(p, 0.21, yg - 0.172, zc - 0.36, 0.46, yg + 0.107, zc + 0.06, 'OliveDark', 0.015)
    for x, w in ((-0.72, 0.8), (0.72, 0.8)):
        chanfro(p, x - w / 2, deck + 0.01, -5.55, x + w / 2, deck + 0.44, -4.3, 'OliveDark', 0.025)
        chanfro(p, x - w / 2 - 0.02, deck + 0.42, -5.57, x + w / 2 + 0.02, deck + 0.5, -4.28, 'KelpDark', 0.02)
        for z in (-5.3, -4.55):
            p.bloco(x + math.copysign(w / 2, x) - 0.02, deck + 0.34, z - 0.05, x + math.copysign(w / 2, x) + 0.03, deck + 0.46, z + 0.05, 'SteelGrayDark')
    chanfro(p, -0.75, deck, -3.75, 0.75, deck + 0.16, -2.55, claroN, 0.025)
    for x in (-0.38, 0.38):
        chanfro(p, x - 0.34, deck + 0.15, -3.68, x + 0.34, deck + 0.2, -2.62, esc, 0.015)
        p.cano([(x - 0.12, deck + 0.19, -2.74), (x - 0.12, deck + 0.245, -2.74), (x + 0.12, deck + 0.245, -2.74), (x + 0.12, deck + 0.19, -2.74)], 0.011, 'SteelGrayLight', 6)
    for s in (-1, 1):
        torneado(p, [(0.09, 0), (0.09, 0.42), (0.15, 0.44), (0.17, 0.52), (0.13, 0.6)], claroN, (s * 1.05, deck, -2.2), 'y', 14)
    with p.frame(0, deck + 0.2, -6.2 + 0.5): torneado(p, [(0.24, -0.62), (0.29, -0.58), (0.29, 0.58), (0.24, 0.62)], 'EyeWhite', (0, 0.13, 0.05), 'x', 16)
    for x in (-0.36, 0.36):
        torneado(p, [(0.296, -0.03), (0.296, 0.03)], 'SteelGrayDark', (x, deck + 0.33, -5.65), 'x', 16)
        chanfro(p, x - 0.044, deck, -5.95, x + 0.044, deck + 0.14, -5.58, 'SteelGrayDark')
    for s in (-1, 1):
        torneado(p, [(0.01, 0.06), (0.085, 0.06), (0.095, 0.0), (0.12, 0.0), (0.12, 0.12)], 'DrillIron', (s * 0.75, 1.05, c.z(0, 1.05) - 0.13), 'z', 12, (True, False))


amarracao('nav_lancha', (1.619, 1.695, -5.418), (-1.619, 1.695, -5.418), (1.545, 1.875, 3.025), (-1.545, 1.875, 3.025))


@cid('serra_tronco', 1.9, 0.86, 1.2, 'cavalete de serrar lenha com traçador', centra='')
def serraTronco(p, rng, i):
    for x in (-0.55, 0.55):
        for l in (-1, 1): barrote(p, (x + l * 0.02, 0.02, l * 0.37), (x + l * 0.02, 1.0, l * -0.26), 0.05, 0.085, ('WoodDark', 'PlankDark')[l > 0], 0.01)
        parafuso(p, (x + 0.045, 0.59, 0.0), 'x', 0.022, 0.02, 'Rust', 'k')
        chanfro(p, x - 0.018, 0.2, -0.27, x + 0.018, 0.27, 0.27, 'WoodLight')
    for z in (-0.27, 0.27): chanfro(p, -0.63, 0.2, z - 0.02, 0.63, 0.265, z + 0.02, 'PlankDark')
    lenho(p, (-0.94, 0.775, 0), (0.93, 0.77, 0.0), 0.165, 'BarkLight', 0.155, 14, seed=11, nos=3, trechos=5, torto=0.01)
    torneado(p, [(0.169, -0.008), (0.169, 0.008)], 'RootDark', (0.18, 0.772, 0), 'x', 14)
    with p.frame(0.18, 0.79, 0.0, 90):
        dentes = []
        for q in range(26):
            u = -0.4 + 0.8 * q / 26
            y = 0.06 * abs(u / 0.4) ** 2
            dentes += [(u, y), (u + 0.8 / 52, y - 0.018)]
        p.prisma(dentes + [(0.4, 0.06), (0.41, 0.15), (0.0, 0.13), (-0.41, 0.15)], 'z', -0.003, 0.003, 'SteelGrayLight')
        for l in (-1, 1):
            p.cano([(l * 0.39, 0.09, 0), (l * 0.395, 0.38, 0)], [0.013, 0.017], 'WoodLight', 9)
            p.cano([(l * 0.39, 0.09, 0), (l * 0.39, 0.16, 0)], 0.019, 'SteelGrayDark', 9)
    monte(p, 0.6, 0.46, 0.06, ('PlankLight', 'DesertSandDark'), ('LogLight', 'PlankLight'), rng, 14, 4, 18, grao=(0.03, 0.006, 0.02))
    for q, (x, z, g) in enumerate(((-0.35, 0.02, 80), (-0.1, -0.1, 10))):
        with p.frame(x, 0, z, g): lenho(p, (-0.17, 0.075, 0), (0.17, 0.075, 0), 0.075, 'BarkLight', 0.072, 10, seed=q + 30, nos=0, trechos=2)


@cid('saco_farinha', 0.48, 0.42, 0.62, 'saco de farinha amarrado', familia='vila', centra='xz')
def sacoFarinha(p, rng, i):
    sacoEmPe(p, (0, 0, 0), 0.21, 0.62, 'Canvas', 'HullRed')
    texto_curvo(p, 'FARINHA', 0.235, 0.036, 0.2195, 'BossReserved07', 0.87, em='k')


@cid('sacos_pilha', 1.25, 0.85, 0.80, 'sacos em pé e deitados', familia='vila')
def sacosPilha(p, rng, i):
    for x, z, r, h, c, g, ab in ((-0.36, -0.17, 0.21, 0.66, 'Canvas', 10, None), (0.06, -0.19, 0.215, 0.6, 'KhakiLight', 40, 'BlossomYellowDark'), (0.42, -0.1, 0.19, 0.6, 'CharCanvas', 80, None)): sacoEmPe(p, (x, 0, z), r, h, c, ('Rope', 'Rope', 'HullRed')[round(x + 0.6)] if x < 0.6 else 'Rope', g, aberto=ab, seed=round(x * 50) + 60)
    saca(p, (-0.22, 0.1, 0.225), 0.62, 0.2, 0.32, 'KhakiLight', 3, seed=5)
    saca(p, (0.36, 0.095, 0.235), 0.5, 0.19, 0.32, 'Canvas', -12, seed=8)
