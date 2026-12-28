from ZM_sala import *


@peca
def container(p, rng, comp=6.0, cor='AirlinerTeal', portas=(105, 0), texto='', letra='EyeWhite', dentro='WinterShade', piso='PlankDark'):
    w, h = 2.44, 2.59
    a, b = w / 2, comp / 2
    escura = tom(cor)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * a, 0, sz * b, sx * (a - 0.14), h, sz * (b - 0.14), escura)
    for sx in (-1, 1):
        for y0, y1 in ((0.0, 0.16), (h - 0.1, h)): p.bloco(sx * a, y0, -b + 0.14, sx * (a - 0.07), y1, b - 0.14, escura)
    for sz in (-1, 1):
        for y0, y1 in ((0.0, 0.16), (h - 0.12, h)): p.bloco(-a + 0.14, y0, sz * b, a - 0.14, y1, sz * (b - 0.1), escura)
    p.bloco(-a + 0.07, 0.1, -b + 0.1, a - 0.07, 0.165, b - 0.1, piso)
    n = round((comp - 0.28) / 0.26)
    passo = (comp - 0.28) / n
    for sx in (-1, 1):
        perfil = []
        for i in range(n):
            z = -b + 0.14 + i * passo
            perfil += [(z, 0.0), (z + passo * 0.36, 0.0), (z + passo * 0.5, 0.036), (z + passo * 0.86, 0.036)]
        perfil.append((b - 0.14, 0.0))
        linhas = [[(sx * (a - 0.022 - q), y, z) for z, q in perfil] for y in ((0.15, h - 0.09) if sx > 0 else (h - 0.09, 0.15))]
        p.folha(linhas, cor, 0.008, False, avesso=dentro)
    m = round((w - 0.28) / 0.26)
    perfil = []
    for i in range(m):
        x = -a + 0.14 + i * (w - 0.28) / m
        k = (w - 0.28) / m
        perfil += [(x, 0.0), (x + k * 0.36, 0.0), (x + k * 0.5, 0.036), (x + k * 0.86, 0.036)]
    perfil.append((a - 0.14, 0.0))
    p.folha([[(x, y, -b + 0.022 + q) for x, q in perfil] for y in (0.15, h - 0.09)], cor, 0.008, False, avesso=dentro)
    nt = round((comp - 0.2) / 0.5)
    perfil = []
    for i in range(nt):
        z, k = -b + 0.1 + i * (comp - 0.2) / nt, (comp - 0.2) / nt
        perfil += [(z, 0.0), (z + k * 0.4, 0.0), (z + k * 0.5, 0.025), (z + k * 0.9, 0.025)]
    perfil.append((b - 0.1, 0.0))
    p.folha([[(x, h - 0.022 - q, z) for z, q in perfil] for x in (a - 0.05, -a + 0.05)], cor, 0.008, False, avesso=dentro)
    for sx in (-1, 1):
        for sz in (-1, 1):
            for y in (0.0, h): p.caixa((sx * (a - 0.075), min(max(y, 0.0605), h - 0.05), sz * (b - 0.085)), (0.17, 0.12, 0.19), 'MetalDark')
    larg = a - 0.075
    for s, ang in zip((-1, 1), portas):
        with p.frame(s * (a - 0.07), 0.17, b + 0.03, s * ang):
            x = lambda u: -s * u
            bl = lambda u0, y0, z0, u1, y1, z1, c, ch=0.0: p.bloco(min(x(u0), x(u1)), y0, z0, max(x(u0), x(u1)), y1, z1, c, ch)
            alto = h - 0.3
            bl(0.0, 0, -0.05, larg, alto, -0.01, cor)
            for u in (0.02, larg * 0.36, larg * 0.7): bl(u, 0.08, -0.015, u + larg * 0.24, alto - 0.08, 0.004, escura)
            for u in (larg * 0.3, larg * 0.76):
                p.cano([(x(u), 0.0, 0.036), (x(u), alto, 0.036)], 0.016, 'MetalLight', 6)
                for y in (0.12, 0.75, alto - 0.6, alto - 0.12): bl(u - 0.035, y - 0.03, -0.012, u + 0.035, y + 0.03, 0.03, 'MetalPlateDark')
                p.barra((x(u), 0.95, 0.055), (x(u - 0.24), 0.93, 0.055), 0.022, 0.03, 'MetalLight')
            for y in (0.2, 0.9, 1.6, alto - 0.15): p.cano([(x(-0.004), y - 0.07, -0.008), (x(-0.004), y + 0.07, -0.008)], 0.034, 'MetalDark', 6)
            p.k.solid(p.m, [(x(u), y, z) for u in (0.03, larg) for y in (0, alto) for z in (-0.05, 0.02)])
            if texto and s < 0:
                partes = texto.split(' ', 1) if ' ' in texto else [texto]
                for i, t in enumerate(partes): p.texto(t, (x(larg * 0.53), alto - 0.42 - i * 0.2, 0.0105), 0.14, letra, largura=larg * 0.36)
    if texto:
        for sx in (-1, 1):
            with p.frame(sx * (a - 0.022), h * 0.62, 0, sx * 90):
                largo = p.texto(texto, (0, 0, 0.0165), 0.42, letra, largura=comp * 0.6)
                p.bloco(-largo / 2 - 0.14, -0.33, -0.004, largo / 2 + 0.14, 0.33, 0.01, escura)
    p.solido(-a, 0, -b, -a + 0.07, h, b)
    p.solido(a - 0.07, 0, -b, a, h, b)
    p.solido(-a, 0, -b, a, h, -b + 0.08)
    p.solido(-a, 0, -b, a, 0.165, b)
    p.solido(-a, h - 0.09, -b, a, h, b)
    p.ponto('dentro', 0, 0.167, -b * 0.4)


@peca
def torre_luz(p, rng, h=4.2, acesa=True, cor='MechaYellow', alcance=13.0, forca=2.4, luz='Flash', giro=0):
    for k in range(4):
        a = math.radians(45 + 90 * k)
        x, z = math.sin(a), math.cos(a)
        p.barra((x * 0.16, 0.42, z * 0.16), (x * 0.95, 0.07, z * 0.95), 0.06, 0.05, 'MetalPlateDark')
        p.barra((x * 0.1, 0.95, z * 0.1), (x * 0.6, 0.23, z * 0.6), 0.035, 0.035, 'MetalPlateDark')
        p.cano([(x * 0.93, 0.02, z * 0.93), (x * 0.93, 0.24, z * 0.93)], 0.022, 'MetalLight', 6)
        p.bloco(x * 0.93 - 0.09, 0, z * 0.93 - 0.09, x * 0.93 + 0.09, 0.022, z * 0.93 + 0.09, 'MetalDark')
    p.bloco(-0.17, 0.32, -0.17, 0.17, 0.5, 0.17, 'MetalPlateDark', 0.02)
    p.cano([(0, 0.1, 0), (0, h * 0.42, 0)], 0.062, cor, 8)
    p.cano([(0, h * 0.4, 0), (0, h * 0.72, 0)], 0.048, 'MetalLight', 8)
    p.cano([(0, h * 0.7, 0), (0, h, 0)], 0.036, cor, 8)
    for t, r in ((0.42, 0.075), (0.72, 0.06)): p.torno([(r, h * t - 0.05), (r, h * t + 0.02)], 'MetalDark', 8)
    p.cano([(0.04, 0.95, 0), (0.17, 0.95, 0), (0.17, 0.83, 0)], 0.012, 'MetalLight', 5)
    with p.frame(0, h, 0, giro):
        p.bloco(-0.72, -0.03, -0.035, 0.72, 0.03, 0.035, 'MetalPlateDark')
        for i in range(4):
            x = (i - 1.5) * 0.42
            p.bloco(x - 0.02, 0.0, -0.01, x + 0.02, 0.12, 0.05, 'MetalDark')
            with p.frame(x, 0.24, 0.04, 0, 22):
                p.aneis([[(sx * a, sy * b, z) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for z, a, b in ((-0.1, 0.08, 0.06), (0.02, 0.175, 0.13), (0.075, 0.175, 0.13), (0.075, 0.155, 0.11), (0.052, 0.15, 0.105))], 'MetalPlateDark')
                p.bloco(-0.151, -0.106, 0.044, 0.151, 0.106, 0.0585, luz if acesa else 'WinterShade', em='g' if acesa else 'k')
                for q in (-1, 0, 1): p.bloco(q * 0.08 - 0.003, -0.115, 0.068, q * 0.08 + 0.003, 0.115, 0.078, 'MetalDark')
    p.cano([(0.05, h - 0.02, -0.03), (0.075, h * 0.6, -0.04), (0.08, h * 0.2, -0.05), (0.2, 0.5, -0.05)], 0.011, 'ClothBlack', 4)
    if acesa: p.luz(math.sin(math.radians(giro)) * 0.5, h - 0.1, math.cos(math.radians(giro)) * 0.5, luz, alcance, forca, 0.08)
    p.solido(-0.2, 0, -0.2, 0.2, h * 0.6, 0.2)


@peca
def barreira_concreto(p, rng, comp=2.6, faixa=True, cor='Concrete', quebrada=False):
    perfil = [(-0.32, 0), (0.32, 0), (0.32, 0.1), (0.29, 0.14), (0.14, 0.36), (0.1, 0.9), (0.075, 0.93), (-0.075, 0.93), (-0.1, 0.9), (-0.14, 0.36), (-0.29, 0.14), (-0.32, 0.1)]
    b = comp / 2
    if not quebrada: p.prisma(perfil, 'x', -b, b, cor, encolhe=0.015)
    else:
        linhas = []
        for x, alto, f in ((-b, 0.93, 1), (-b * 0.2, 0.93, 1), (0.0, 0.8, 0.96), (b * 0.22, 0.45, 0.93), (b * 0.42, 0.3, 0.9)): linhas.append([(x + 0.05 * math.sin(i * 2.7) * (f < 1), min(y, alto + 0.05 * math.sin(i * 1.9)), z * f) for i, (z, y) in enumerate(perfil)])
        p.aneis(linhas, lambda i, s: cor if i < 2 else 'ConcreteDark')
        for z, y in ((0.03, 0.62), (-0.03, 0.4), (0.12, 0.2)): p.cano([(0.0, y - 0.1, z), (b * 0.5, y, z), (b * 0.62, y + 0.16, z * 2)], 0.012, 'Rust', 4)
        for k in range(5):
            s = rng.uniform(0.07, 0.17)
            p.caixa((b * rng.uniform(0.5, 0.95), s * 0.36, rng.uniform(-0.3, 0.3)), (s * 1.4, s * 0.72, s), 'ConcreteDark', 0.012, (rng.random() * 90, 0, 0))
        p.soltos = True
    lim = b if not quebrada else -0.02
    if faixa:
        k = round((lim + b - 0.2) / 0.42)
        inclina = lambda y: 0.14 - 0.04 * (y - 0.36) / 0.54 + 0.0065
        for i in range(k):
            u = -b + 0.16 + i * 0.42
            for s in (-1, 1):
                q = [(u, 0.44, s * inclina(0.44)), (u + 0.17, 0.44, s * inclina(0.44)), (u + 0.32, 0.82, s * inclina(0.82)), (u + 0.15, 0.82, s * inclina(0.82))]
                p.face(q if s > 0 else q[::-1], 'Hazard')
    for x in ((-b * 0.55, b * 0.55) if not quebrada else (-b * 0.55,)): p.cano([(x - 0.07, 0.92, 0), (x - 0.07, 1.0, 0), (x + 0.07, 1.0, 0), (x + 0.07, 0.92, 0)], 0.012, 'Rust', 5)
    p.casco([(sx * b if sx < 0 or not quebrada else b * 0.4, y, sz * w) for sx in (-1, 1) for y, w in ((0, 0.32), (0.36, 0.15), (0.93, 0.09)) for sz in (-1, 1)])


@trecho
def sacos_areia(p, rng, pontos, fileiras=4, cor='ClothKhaki', cor2='KhakiDark', fundo=1):
    pts = [Vector(q) for q in pontos]
    comp = 0.56
    for a, b in zip(pts, pts[1:]):
        d = b - a
        yaw = rotacao(a, b)
        n = max(1, round(d.length / comp))
        passo = d.length / n
        for f in range(fileiras):
            meia = f % 2
            for i in range(n + meia):
                t = (i + (0.5 if not meia else 0.0)) * passo
                metade = meia and i in (0, n)
                if meia and i == 0: t = passo * 0.25
                if meia and i == n: t = d.length - passo * 0.25
                if f == fileiras - 1 and rng.random() < 0.14: continue
                w = passo * (0.52 if metade else 1.03)
                o = a + d.normalized() * t
                with p.frame(o.x, o.y + 0.075 + f * 0.128, o.z, yaw + rng.uniform(-4, 4), 0, rng.uniform(-2.5, 2.5)):
                    c = cor if rng.random() < 0.75 else cor2
                    anel = lambda x, ry, rz: [(x, math.sin(math.tau * (s + 0.5) / 8) * ry * (1.0 if math.sin(math.tau * (s + 0.5) / 8) > 0 else 0.92), math.cos(math.tau * (s + 0.5) / 8) * rz) for s in range(8)]
                    p.aneis([anel(-w * 0.5, 0.03, 0.1), anel(-w * 0.4, 0.074, 0.165), anel(0, 0.084, 0.18), anel(w * 0.4, 0.074, 0.165), anel(w * 0.5, 0.03, 0.1)], c, liso=True)
                    if not metade and i % 2 == 0: p.bloco(w * 0.5 - 0.012, -0.02, -0.07, w * 0.5 + 0.03, 0.02, 0.07, tom(c))
        lado = Vector((d.z, 0, -d.x)).normalized() * 0.17
        p.casco([q + lado * s + Vector((0, y, 0)) for q in (a, b) for s in (-1, 1) for y in (0, fileiras * 0.128 + 0.02)])


@peca
def gerador(p, rng, cor='MechaYellow', ligado=False, comp=1.9, luz=True):
    b = comp / 2
    for sz in (-1, 1): p.bloco(-b, 0, sz * 0.4 - 0.05, b, 0.12, sz * 0.4 + 0.05, 'MetalDark', 0.012)
    p.bloco(-b + 0.03, 0.12, -0.45, b - 0.03, 0.2, 0.45, 'MetalPlateDark')
    p.caixa((0, 0.68, 0), (comp - 0.1, 0.97, 0.88), cor, 0.045)
    p.caixa((0, 1.185, 0), (comp - 0.2, 0.05, 0.74), tom(cor), 0.012)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            for i in range(2):
                x0, x1 = -b + 0.14 + i * (comp * 0.31), -b + 0.14 + i * (comp * 0.31) + comp * 0.28
                p.bloco(x0, 0.3, 0.43, x1, 1.04, 0.449, tom(cor), 0.006)
                persiana(p, x0 + 0.05, x1 - 0.05, 0.94, 0.449, 7, 0.07, cor, 0.035, 0.018)
                p.bloco(x1 - 0.05, 0.62 - 0.27, 0.445, x1 - 0.02, 0.45, 0.468, 'MetalLight')
            if s > 0:
                with p.frame(b - 0.37, 0.76, 0.44):
                    p.bloco(-0.24, -0.26, -0.01, 0.24, 0.26, 0.014, 'MetalPlateDark', 0.006)
                    for k in range(2): medidor(p, 0.1 - k * 0.2, 0.13, 0.014, 0.065, rng.uniform(20, 160))
                    for k in range(4): p.torno([(0.018, 0.012), (0.015, 0.03)], ('HullRed', 'PaintGreen', 'MechaYellow', 'EyeWhite')[k], 6, (0.15 - k * 0.1, -0.02, 0), 'z')
                    p.bloco(-0.17, -0.2, 0.012, 0.0, -0.09, 0.02, 'Black')
                    if ligado: p.bloco(-0.15, -0.155, 0.018, -0.04, -0.135, 0.0275, 'ToxicGlow', em='g')
                    p.barra((0.12, -0.15, 0.02), (0.12, -0.12, 0.06), 0.02, 0.02, 'HullRed')
            else:
                for k in range(3):
                    p.torno([(0.05, 0.435), (0.05, 0.465), (0.036, 0.47)], 'ClothBlack', 8, (-b + 0.24 + k * 0.17 + comp * 0.31 * 2, 0.45, 0), 'z')
    p.cano([(b - 0.3, 1.2, -0.2), (b - 0.3, 1.42, -0.2), (b - 0.3, 1.46, -0.1), (b - 0.3, 1.46, 0.02)], 0.042, 'Rust', 8)
    p.torno([(0.065, 1.2), (0.065, 1.225)], 'MetalDark', 8, (b - 0.3, 0, -0.2))
    p.torno([(0.05, 1.205), (0.05, 1.24), (0.04, 1.25)], 'MetalDark', 8, (-b + 0.35, 0, 0.18))
    for x in (-b * 0.55, b * 0.3): p.cano([(x - 0.05, 1.2, 0), (x - 0.05, 1.27, 0), (x + 0.05, 1.27, 0), (x + 0.05, 1.2, 0)], 0.014, 'MetalDark', 5)
    if ligado and luz: p.luz(b - 0.37, 0.75, 0.8, 'ToxicGlow', 2.0, 0.4, 0.2, 4)
    p.solido(-b, 0, -0.46, b, 1.2, 0.46)
    p.ponto('cabo', -b + 0.24 + comp * 0.62, 0.45, -0.47)


@peca
def bomba_agua(p, rng, cor='ClothBlue', escala=1.0, tubo='MetalPlate'):
    with p.frame(0, 0, 0, 0, 0, 0, escala):
        p.bloco(-0.78, 0, -0.3, 0.72, 0.06, 0.3, 'Concrete', 0.012)
        for z in (-0.17, 0.17): p.bloco(-0.7, 0.06, z - 0.04, 0.45, 0.13, z + 0.04, 'MetalDark')
        y = 0.42
        p.torno([(0.12, -0.72), (0.2, -0.7), (0.2, -0.6), (0.185, -0.6), (0.185, -0.17), (0.2, -0.17), (0.2, -0.1), (0.1, -0.06)], cor, 12, (0, y, 0), 'x')
        for k in range(12):
            if k in (3, 8, 9): continue
            a = math.tau * k / 12
            p.barra((-0.585, y + math.cos(a) * 0.196, math.sin(a) * 0.196), (-0.185, y + math.cos(a) * 0.196, math.sin(a) * 0.196), 0.03 if abs(math.cos(a)) < 0.5 else 0.014, 0.014 if abs(math.cos(a)) < 0.5 else 0.03, tom(cor))
        p.bloco(-0.5, y + 0.17, -0.08, -0.28, y + 0.29, 0.08, tom(cor), 0.012)
        p.torno([(0.15, -0.735), (0.15, -0.715)], 'MetalDark', 10, (0, y, 0), 'x')
        for x in (-0.52, -0.24): p.bloco(x - 0.04, 0.13, -0.16, x + 0.04, y - 0.12, 0.16, cor)
        p.cano([(-0.08, y, 0), (0.16, y, 0)], 0.04, 'MetalLight', 8)
        p.torno([(0.085, 0.0), (0.085, 0.035)], 'MetalDark', 8, (0, y, 0), 'x')
        p.bloco(-0.03, 0.13, -0.09, 0.05, y - 0.02, 0.09, 'MetalDark')
        p.torno([(0.13, 0.12), (0.245, 0.16), (0.27, 0.22), (0.27, 0.32), (0.245, 0.38), (0.12, 0.42)], cor, 14, (0, y, 0), 'x')
        p.bloco(0.2, 0.06, -0.14, 0.34, y - 0.16, 0.14, tom(cor))
        p.cano([(0.4, y, 0), (0.62, y, 0)], 0.105, tubo, 10)
        for x in (0.48, 0.62): p.cano([(x - 0.02, y, 0), (x + 0.02, y, 0)], 0.15, 'MetalDark', 10)
        p.cano([(0.27, y + 0.08, -0.16), (0.27, y + 0.48, -0.16)], 0.085, tubo, 10)
        for yy in (y + 0.33, y + 0.47): p.cano([(0.27, yy - 0.018, -0.16), (0.27, yy + 0.018, -0.16)], 0.125, 'MetalDark', 10)
        p.torno([(0.04, 0.0), (0.04, 0.02)], 'Brass', 8, (0.27, y + 0.0, 0.272), 'z')
        p.cano([(0.27, y + 0.24, 0.02), (0.27, y + 0.36, 0.06)], 0.012, 'Brass', 5)
        with p.frame(0.27, y + 0.4, 0.06): medidor(p, 0, 0, 0, 0.06, rng.uniform(30, 180))
        p.solido(-0.75, 0, -0.27, 0.65, y + 0.27, 0.27)
        p.ponto('entrada', 0.64, y, 0)
        p.ponto('saida', 0.27, y + 0.49, -0.16)


def perfil_corrido(p, pts, quad, cor, tampas=(True, True), em='k'):
    pts = [Vector(q) for q in pts]
    u = (pts[1] - pts[0]).normalized()
    lado = u.cross(Vector((0, 1, 0)))
    lado = lado.normalized() if lado.length > 0.01 else Vector((1, 0, 0))
    cima = lado.cross(u).normalized()
    anel = [pts[0] + lado * a + cima * b for a, b in quad]
    linhas = [anel]
    for i in range(1, len(pts)):
        u = (pts[i] - pts[i - 1]).normalized()
        w = (pts[i + 1] - pts[i]).normalized() if i < len(pts) - 1 else u
        n = (u + w).normalized()
        anel = [q + u * ((pts[i] - q).dot(n) / u.dot(n)) for q in anel]
        linhas.append(anel)
    p.aneis(linhas, cor, tampas, False, em)
    return linhas


@trecho
def duto_ar(p, rng, pontos, w=0.5, h=0.4, cor='SteelGrayLight', teto=None, grelhas=(), cada=1.2, aberto=(False, False), colide=False):
    pts = [Vector(q) for q in pontos]
    quad = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]
    linhas = perfil_corrido(p, pts, quad, cor)
    g = 0.022
    for i in range(len(pts) - 1):
        a, b = linhas[i], linhas[i + 1]
        d = pts[i + 1] - pts[i]
        u = d.normalized()
        folga = max(w, h) * 0.55
        ini, fim = folga if i else 0.02, folga if i < len(pts) - 2 else 0.02
        util = d.length - ini - fim
        if util <= 0.05: continue
        n = max(1, round(util / cada))
        for k in range(n + 1):
            q = pts[i] + u * (ini + util * k / n)
            centro_a = sum(a, Vector()) / 4
            base = [c - centro_a for c in a]
            base = [c - u * c.dot(u) for c in base]
            p.aneis([[q + c * (1 + 2 * g / max(0.01, c.length)) + u * t for c in base] for t in (-0.016, 0.016)], tom(cor))
            if teto is not None and abs(u.y) < 0.4 and k % 2 == 0:
                lado = Vector((u.z, 0, -u.x)).normalized() * (w / 2 + 0.012)
                for s in (-1, 1): p.cano([q + lado * s - Vector((0, h / 2, 0)), Vector((q.x, teto - 0.004, q.z)) + lado * s], 0.007, 'MetalDark', 4)
        if i in grelhas and abs(u.y) < 0.4:
            q = pts[i] + u * (ini + util * 0.5 / n)
            yaw = math.degrees(math.atan2(u.x, u.z)) - 90
            with p.frame(q.x, q.y - h / 2, q.z, yaw, 90):
                moldura(p, 0.42, w * 0.7, 0.03, -0.004, 0.014, 'MetalLight')
                p.bloco(-0.185, -w * 0.31, -0.004, 0.185, w * 0.31, 0.0055, 'Black')
                for k in range(4): p.bloco(-0.185, -w * 0.31 + (k + 0.7) * w * 0.62 / 4.4, 0.004, 0.185, -w * 0.31 + (k + 1.0) * w * 0.62 / 4.4, 0.0125, 'MetalLight')
        if colide: p.casco(list(a) + list(b))
    for ponta, on in zip((0, -1), aberto):
        if not on: continue
        anel = linhas[ponta]
        c = sum(anel, Vector()) / 4
        u = (pts[1] - pts[0]).normalized() * -1 if ponta == 0 else (pts[-1] - pts[-2]).normalized()
        vs = [c + (q - c) * 0.93 + u * 0.0065 for q in anel]
        f = p.face([tuple(q) for q in vs], 'Black')
        f.normal_update()
        if f.normal.dot(u) < 0: f.normal_flip()


@trecho
def passarela(p, rng, pontos, w=1.4, guardas=(True, True), cor='MetalPlateDark', deque='MetalPlate', corrimao_='MechaYellow', piso=None, pes=3.0, esp=0.12):
    pts = [Vector(q) for q in pontos]
    meia = w / 2
    perfil_corrido(p, [q - Vector((0, esp / 2 + 0.028, 0)) for q in pts], [(-meia + 0.05, -esp / 2 + 0.03), (meia - 0.05, -esp / 2 + 0.03), (meia - 0.05, esp / 2), (-meia + 0.05, esp / 2)], tom(cor))
    perfil_corrido(p, [q - Vector((0, 0.014, 0)) for q in pts], [(-meia + 0.045, -0.014), (meia - 0.045, -0.014), (meia - 0.045, 0.014), (-meia + 0.045, 0.014)], deque)
    lados = {}
    for s in (-1, 1): lados[s] = perfil_corrido(p, [q - Vector((0, esp / 2 - 0.02, 0)) for q in pts], sorted_quad(s, meia, esp), cor)
    for a, b in zip(pts, pts[1:]):
        d = b - a
        u = d.normalized()
        yaw = rotacao(a, b)
        n = max(1, round(d.length / 0.3))
        for k in range(1, n):
            q = a + d * k / n
            with p.frame(q.x, q.y, q.z, yaw, 0, math.degrees(math.asin(u.y))): p.bloco(-0.006, -0.004, -meia + 0.06, 0.006, 0.007, meia - 0.06, tom(deque))
        lado = Vector((d.z, 0, -d.x)).normalized() * meia
        p.casco([q + lado * s + Vector((0, y, 0)) for q in (a, b) for s in (-1, 1) for y in (-esp, 0)])
        if piso is not None:
            k = max(1, round(d.length / pes))
            for i in range(k):
                q = a + d * (i + 0.5) / k
                if q.y - piso < 0.6: continue
                for s in (-1, 1):
                    o = q + lado * s * 0.9
                    p.barra(Vector((o.x, piso + 0.01, o.z)), Vector((o.x, q.y - esp + 0.01, o.z)), 0.09, 0.09, cor)
                    p.bloco(o.x - 0.11, piso, o.z - 0.11, o.x + 0.11, piso + 0.016, o.z + 0.11, 'MetalDark')
                    p.casco([(o.x + sx * 0.05, y, o.z + sz * 0.05) for sx in (-1, 1) for sz in (-1, 1) for y in (piso, q.y - esp)])
                p.barra(q + lado * 0.9 - Vector((0, 0.5 + esp, 0)), q - lado * 0.9 - Vector((0, esp, 0)), 0.03, 0.03, cor)
                p.barra(q - lado * 0.9 - Vector((0, 0.5 + esp, 0)), q + lado * 0.9 - Vector((0, esp + 0.001, 0)), 0.03, 0.026, cor)
    for s, tem in zip((-1, 1), guardas):
        if not tem: continue
        borda = []
        for i, q in enumerate(pts):
            u = (q - pts[i - 1]).normalized() if i else (pts[1] - pts[0]).normalized()
            v = (pts[i + 1] - q).normalized() if i < len(pts) - 1 else u
            m = (Vector((u.z, 0, -u.x)).normalized() + Vector((v.z, 0, -v.x)).normalized()).normalized()
            c = m.dot(Vector((u.z, 0, -u.x)).normalized())
            borda.append(q + m * s * (meia - 0.022) / max(0.3, c) + Vector((0, 0.0, 0)))
        corrimao.desenha(p, rng, borda, 1.0, corrimao_, True, 1.4, False, True, 2)


def sorted_quad(s, meia, esp):
    a, b = sorted((-s * meia, -s * (meia - 0.045)))
    return [(a, -esp / 2 - 0.02), (b, -esp / 2 - 0.02), (b, esp / 2 - 0.012), (a, esp / 2 - 0.012)]


@peca
def porta_corta_fogo(p, rng, w=1.2, h=2.2, parede=0.24, abre=0, lado=1, cor='HullRed', moldura='MetalPlateDark', texto='PORTA CORTA-FOGO', colide=True):
    e = 0.085
    batente(p, w, h, parede, moldura, e, 0.075)
    larg, alto, t = w - e * 2 - 0.012, h - e - 0.022, 0.07
    with p.frame(lado * (w / 2 - e - 0.005), 0.012, parede / 2 + 0.034, lado * abre):
        x = lambda u: -lado * u
        bl = lambda u0, y0, z0, u1, y1, z1, c, ch=0.0: p.bloco(min(x(u0), x(u1)), y0, z0, max(x(u0), x(u1)), y1, z1, c, ch)
        bl(0, 0, -t, larg, alto, 0, cor, 0.008)
        for f, z0, z1 in ((1, -0.003, 0.0105), (-1, -t - 0.0105, -t + 0.003)):
            bl(0.07, 0.1, z0, larg - 0.07, 0.8, z1, tom(cor), 0.005)
            bl(0.07, 1.22, z0, larg - 0.07, alto - 0.1, z1, tom(cor), 0.005)
        bl(0.09, 0.98, 0.0, larg - 0.05, 1.06, 0.04, 'MetalLight', 0.008)
        p.cano([(x(0.12), 1.02, 0.03), (x(0.14), 1.02, 0.085), (x(larg - 0.1), 1.02, 0.085), (x(larg - 0.08), 1.02, 0.03)], 0.018, 'MetalDark', 6)
        bl(larg - 0.12, 0.95, -t - 0.012, larg - 0.05, 1.11, -t + 0.002, 'MetalDark')
        p.cano([(x(larg - 0.085), 1.05, -t - 0.004), (x(larg - 0.085), 1.05, -t - 0.06), (x(larg - 0.22), 1.05, -t - 0.06)], 0.012, 'MetalLight', 6)
        for y in (0.28, alto / 2, alto - 0.28): p.cano([(x(-0.002), y - 0.08, 0.004), (x(-0.002), y + 0.08, 0.004)], 0.02, 'MetalLight', 8)
        bl(0.05, alto - 0.085, 0.0, 0.32, alto - 0.02, 0.05, 'MetalLight', 0.008)
        if texto:
            bl(larg * 0.5 - 0.34, alto - 0.5, 0.008, larg * 0.5 + 0.34, alto - 0.2, 0.0165, 'EyeWhite')
            p.texto(texto, (x(larg * 0.5), alto - 0.28, 0.0225), 0.055, 'HullRed', largura=0.6)
            p.texto('MANTENHA FECHADA', (x(larg * 0.5), alto - 0.41, 0.0225), 0.045, 'Black', largura=0.6)
        if colide: p.k.solid(p.m, [(x(u), y, z) for u in (0.03, larg) for y in (0, alto) for z in (-t, 0)])


@peca
def entulho_teto(p, rng, r=1.5, h=0.75, cor='Concrete', forro='PlasterWhite', ferro=True, telhas=False, solido=True):
    n = 14
    raios = [r * rng.uniform(0.78, 1.08) for _ in range(n)]
    linhas = []
    for f, alto in ((1.0, 0.0), (0.93, 0.05), (0.7, 0.34), (0.42, 0.62), (0.16, 0.76)):
        linhas.append([(math.cos(math.tau * s / n) * raios[s] * f, max(0.0, h * alto * (1 + rng.uniform(-0.16, 0.16))) + (0.012 if alto else -0.0), math.sin(math.tau * s / n) * raios[s] * f) for s in range(n)])
    p.aneis(linhas, 'ConcreteDark')
    topo = lambda d: h * 0.76 * max(0.0, 1 - (d / r) ** 1.35)
    for i in range(9):
        a, d = math.tau * i / 9 + rng.uniform(-0.3, 0.3), r * rng.uniform(0.12, 0.78)
        s = rng.uniform(0.38, 0.72) * (1.15 - 0.5 * d / r) * min(1.15, r / 1.5)
        x, z = math.cos(a) * d, math.sin(a) * d
        grosso = rng.uniform(0.09, 0.14)
        yaw = -math.degrees(a) + rng.uniform(-25, 25)
        with p.frame(x, max(grosso * 0.4, topo(d) + 0.015), z, yaw, rng.uniform(-12, 12), -rng.uniform(10, 28)):
            pol = [(math.cos(math.tau * (k + 0.5) / 5) * s * rng.uniform(0.75, 1.1), math.sin(math.tau * (k + 0.5) / 5) * s * 0.75 * rng.uniform(0.75, 1.1)) for k in range(5)]
            p.prisma(pol, 'y', -grosso / 2, grosso / 2, cor if i % 3 else 'ConcreteDark')
            if i % 3 == 1: p.prisma([(u * 0.985, v * 0.985) for u, v in pol], 'y', grosso / 2 - 0.004, grosso / 2 + 0.016, forro)
            if ferro and i % 2 == 0:
                for q in (-0.3, 0.2): p.cano([(s * 0.4, 0, q * s), (s * 1.05, 0.02, q * s), (s * 1.3, 0.12 + 0.1 * abs(q), q * s * 1.4), (s * 1.38, 0.3, q * s * 1.7)], 0.011, 'Rust', 4)
    for i in range(12):
        a, d = rng.random() * math.tau, r * rng.uniform(0.75, 1.18)
        s = rng.uniform(0.05, 0.13)
        p.caixa((math.cos(a) * d, s * 0.33, math.sin(a) * d), (s * 1.5, s * 0.66, s), rng.choice((cor, 'ConcreteDark', forro)), 0, (rng.random() * 90, 0, 0))
    for v in p.k.bm.verts: v.co.y = max(v.co.y, 0.0)
    p.soltos = True
    if solido: p.casco([(math.cos(math.tau * s / 8) * r * f, y, math.sin(math.tau * s / 8) * r * f) for s in range(8) for f, y in ((0.95, 0.0), (0.45, h * 0.62))])


@peca
def vagonete(p, rng, cor='MechaYellow', carga=None, bitola=0.6, tombado=False):
    y = 0.36
    for s in (-1, 1): p.bloco(s * (bitola / 2 - 0.03) - 0.04, y - 0.08, -0.72, s * (bitola / 2 - 0.03) + 0.04, y + 0.02, 0.72, 'MetalDark')
    for z in (-0.4, 0.4):
        p.bloco(-bitola / 2 + 0.07, y - 0.07, z - 0.05, bitola / 2 - 0.07, y + 0.01, z + 0.05, 'MetalDark')
        p.cano([(-bitola / 2 - 0.05, 0.225, z), (bitola / 2 + 0.05, 0.225, z)], 0.03, 'MetalLight', 6)
        for s in (-1, 1):
            p.torno([(0.13, -0.045), (0.13, 0.035), (0.165, 0.045), (0.165, 0.065), (0.06, 0.07)] if s < 0 else [(0.06, -0.07), (0.165, -0.065), (0.165, -0.045), (0.13, -0.035), (0.13, 0.045)], 'Rust', 12, (s * bitola / 2, 0.225, z), 'x')
            p.bloco(s * (bitola / 2 - 0.02) - 0.035, 0.18, z - 0.06, s * (bitola / 2 - 0.02) + 0.035, y - 0.07, z + 0.06, 'MetalDark')
    for sz in (-1, 1):
        p.bloco(-0.31, y - 0.1, sz * 0.735 - 0.018, 0.31, y + 0.04, sz * 0.735 + 0.018, 'MetalPlateDark')
        p.torno([(0.055, 0.0), (0.05, 0.07)] if sz > 0 else [(0.05, -0.07), (0.055, 0.0)], 'MetalLight', 8, (0, y - 0.03, sz * 0.745), 'z')
    q = lambda yy, a, b: [(-a + 0.06, yy, -b), (a - 0.06, yy, -b), (a, yy, -b + 0.06), (a, yy, b - 0.06), (a - 0.06, yy, b), (-a + 0.06, yy, b), (-a, yy, b - 0.06), (-a, yy, -b + 0.06)]
    base = y + 0.02
    p.aneis([q(base, 0.26, 0.5), q(base + 0.2, 0.44, 0.66), q(base + 0.62, 0.5, 0.74), q(base + 0.62, 0.465, 0.705), q(base + 0.25, 0.41, 0.63), q(base + 0.05, 0.24, 0.48)], lambda i, s: cor if i < 3 else tom(cor))
    p.laco([q(base + 0.59, 0.505, 0.745), q(base + 0.59, 0.53, 0.77), q(base + 0.65, 0.53, 0.77), q(base + 0.65, 0.455, 0.695), q(base + 0.61, 0.455, 0.695)], 'MetalPlateDark')
    for sz in (-1, 1):
        for x in (-0.25, 0.25): p.barra((x, base + 0.21, sz * 0.672), (x, base + 0.6, sz * 0.746), 0.05, 0.03, 'MetalPlateDark')
    for sx in (-1, 1):
        for z in (-0.42, 0.0, 0.42): p.barra((sx * 0.455, base + 0.22, z), (sx * 0.505, base + 0.6, z), 0.03, 0.045, 'MetalPlateDark')
    if carga:
        cores = {'minerio': ('Basalt', 'BasaltLight', 'BasaltDark'), 'terra': ('Mud', 'Dirt', 'BarkDark'), 'cristal': ('SlateRock', 'SlateDark', 'Basalt')}[carga]
        p.aneis([q(base + 0.42, 0.44, 0.68), q(base + 0.6, 0.38, 0.6), q(base + 0.7, 0.18, 0.32)], cores[2], (False, True))
        for i in range(9):
            x, z = rng.uniform(-0.3, 0.3), rng.uniform(-0.55, 0.55)
            f = max(abs(x) / 0.44, abs(z) / 0.68)
            topo = 0.7 if f < 0.45 else 0.7 - (f - 0.45) * 0.24 if f < 0.87 else 0.6 - (f - 0.87) * 1.4
            p.bola((x, base + topo - 0.02, z), rng.uniform(0.09, 0.16), cores[i % 3], 0, liso=False, treme=0.22, seed=rng.randrange(99))
        if carga == 'cristal':
            for i in range(5):
                x, z = rng.uniform(-0.22, 0.22), rng.uniform(-0.45, 0.45)
                p.torno([(0.05, base + 0.5), (0.055, base + 0.85), (0.004, base + 0.98)], 'Crystal', 6, (x, 0, z), em='c', liso=False)
    p.solido(-0.5, 0, -0.76, 0.5, base + 0.65, 0.76)
    p.ponto('dentro', 0, base + 0.055 if not carga else base + 0.72, 0)
    if tombado: p.tomba(0, 0, 96)


@trecho
def trilho(p, rng, pontos, bitola=0.6, dormente=0.62, brita=True, cor='Rust', madeira='WoodDark', pedra='Gravel'):
    pts = [Vector(q) for q in pontos]
    if brita: perfil_corrido(p, [q + Vector((0, 0.02, 0)) for q in pts], [(-bitola * 0.5 - 0.32, -0.02), (bitola * 0.5 + 0.32, -0.02), (bitola * 0.5 + 0.16, 0.035), (-bitola * 0.5 - 0.16, 0.035)], pedra)
    for s in (-1, 1):
        o = s * bitola / 2
        perfil_corrido(p, [q + Vector((0, 0.09, 0)) for q in pts], [(o - 0.045, 0.0), (o + 0.045, 0.0), (o + 0.045, 0.012), (o + 0.012, 0.022), (o + 0.012, 0.075), (o + 0.028, 0.085), (o + 0.028, 0.115), (o - 0.028, 0.115), (o - 0.028, 0.085), (o - 0.012, 0.075), (o - 0.012, 0.022), (o - 0.045, 0.012)], cor)
    anda = 0.0
    for a, b in zip(pts, pts[1:]):
        d = b - a
        yaw = rotacao(a, b)
        t = dormente * 0.5 - anda if anda < dormente * 0.5 else dormente * 1.5 - anda
        while t < d.length:
            q = a + d.normalized() * t
            with p.frame(q.x, q.y, q.z, yaw + rng.uniform(-2.5, 2.5)):
                p.bloco(-0.09, 0.0, -bitola / 2 - 0.2, 0.09, 0.095, bitola / 2 + 0.2, madeira if rng.random() < 0.8 else 'RootDark', 0.0)
                for s in (-1, 1):
                    for e in (-1, 1): p.bloco(-0.02, 0.09, s * bitola / 2 + e * 0.055 - 0.012, 0.02, 0.113, s * bitola / 2 + e * 0.055 + 0.012, 'MetalDark')
            t += dormente
        anda = (anda + d.length) % dormente


@peca
def empilhadeira(p, rng, cor='MechaYellow', garfo=0.12, carga=False, quebrada=False):
    escura = 'MetalDark'
    perfil = [(-1.02, 0.36), (-0.95, 0.26), (0.62, 0.26), (0.74, 0.4), (0.74, 0.62), (0.3, 0.64), (0.22, 0.58), (-0.22, 0.58), (-0.3, 0.98), (-0.92, 1.0), (-1.04, 0.86)]
    p.prisma(perfil, 'x', -0.52, 0.52, cor, encolhe=0.03)
    p.prisma([(-1.1, 0.4), (-0.9, 0.34), (-0.86, 0.95), (-1.0, 0.95), (-1.1, 0.84)], 'x', -0.5, 0.5, escura, encolhe=0.03)
    for i in range(5): p.bloco(-0.32, 0.52 + i * 0.07, -1.112, 0.32, 0.545 + i * 0.07, -1.06, 'Black')
    for s in (-1, 1):
        roda(p, (s * 0.5, 0.31, 0.56), 0.31, 0.2, lados=14, calota=cor)
        roda(p, (s * 0.48, 0.25, -0.72), 0.25, 0.18, lados=14, calota=cor)
        p.cano([(s * 0.46, 0.55, 0.64), (s * 0.44, 1.98, 0.36), (s * 0.44, 2.06, 0.2), (s * 0.44, 2.06, -0.62), (s * 0.45, 1.98, -0.76), (s * 0.46, 0.95, -0.9)], 0.034, 'MetalDark', 6)
        p.torno([(0.05, 0.0), (0.05, 0.05), (0.04, 0.06)], 'EyeWhite', 8, (s * 0.405, 1.86, 0.4), 'z')
    for z in (0.12, -0.12, -0.36, -0.58): p.bloco(-0.44, 2.05, z - 0.03, 0.44, 2.075, z + 0.03, 'MetalDark')
    p.bloco(-0.25, 0.97, -0.62, 0.25, 1.08, -0.2, 'ClothBlack', 0.03)
    p.caixa((0, 1.3, -0.62), (0.48, 0.48, 0.1), 'ClothBlack', 0.03, (0, -8, 0))
    p.cano([(0, 0.6, 0.42), (0, 1.12, 0.2)], 0.03, 'ClothBlack', 6)
    volante(p, (0, 1.14, 0.19), (0, 0.9, -0.42), 0.17, 'ClothBlack')
    p.bloco(-0.42, 0.62, 0.36, 0.42, 1.0, 0.56, cor, 0.03)
    for k in range(3):
        p.cano([(-0.2 - k * 0.07, 0.98, 0.42), (-0.2 - k * 0.07, 1.16, 0.37)], 0.009, 'MetalLight', 5)
        p.bola((-0.2 - k * 0.07, 1.17, 0.366), 0.022, ('HullRed', 'ClothBlack', 'PaintGreen')[k], 0)
    for s in (-1, 1):
        p.bloco(s * 0.34 - 0.045, 0.1, 0.79, s * 0.34 + 0.045, 2.2, 0.87, 'MetalPlateDark')
        p.bloco(s * 0.25 - 0.035, 0.12, 0.8, s * 0.25 + 0.035, 2.05, 0.9, 'MetalDark')
        p.bloco(s * 0.3 - 0.04, 0.44, 0.7, s * 0.3 + 0.04, 0.6, 0.8, 'MetalDark')
    for y in (0.16, 1.1, 2.14): p.bloco(-0.3, y, 0.795, 0.3, y + 0.07, 0.86, 'MetalPlateDark')
    p.cano([(0, 0.2, 0.84), (0, 1.12, 0.84)], 0.04, 'MetalLight', 8)
    y = garfo
    for yy in (y + 0.1, y + 0.42): p.bloco(-0.48, yy, 0.89, 0.48, yy + 0.08, 0.95, 'MetalDark')
    for i in range(5): p.bloco(-0.46 + i * 0.22, y + 0.48, 0.9, -0.42 + i * 0.22, y + 1.0, 0.93, 'MetalDark')
    p.bloco(-0.48, y + 0.98, 0.895, 0.48, y + 1.03, 0.935, 'MetalDark')
    for s in (-1, 1):
        p.bloco(s * 0.27 - 0.06, y - 0.045, 0.945, s * 0.27 + 0.06, y + 0.56, 0.99, 'SteelGrayDark')
        p.prisma([(0.985, y - 0.045), (2.05, y - 0.045), (2.08, y - 0.035), (0.985, y + 0.005)], 'x', s * 0.27 - 0.06, s * 0.27 + 0.06, 'SteelGrayDark')
    p.prisma([(-0.62, 2.068), (-0.5, 2.068), (-0.53, 2.17), (-0.59, 2.17)], 'x', -0.05, 0.05, 'JumpOrange')
    p.solido(-0.55, 0, -1.1, 0.55, 1.05, 0.95)
    p.casco([(sx * 0.48, yy, zz) for sx in (-1, 1) for yy, zz in ((1.0, -0.9), (1.0, 0.95), (2.1, -0.7), (2.1, 0.92))])
    if garfo < 0.4: p.solido(-0.34, max(0, y - 0.045), 0.95, 0.34, y + 0.005, 2.05)
    p.ponto('garfo', 0, y + 0.006, 1.5)


@peca
def holofote(p, rng, tipo='chao', aceso=True, luz='Flash', alcance=9.0, forca=2.0, cor='MechaYellow', inclina=-18):
    def cabeca():
        p.torno([(0.09, -0.14), (0.14, -0.1), (0.2, 0.06), (0.215, 0.06), (0.215, 0.1), (0.19, 0.1), (0.18, 0.07)], cor, 12, eixo='z')
        p.torno([(0.183, 0.055), (0.183, 0.079)], luz if aceso else 'WinterShade', 12, eixo='z', em='g' if aceso else 'k')
        for g in (0, 90):
            a = math.radians(g + 45)
            p.barra((-math.cos(a) * 0.2, -math.sin(a) * 0.2, 0.094 + g * 0.00004), (math.cos(a) * 0.2, math.sin(a) * 0.2, 0.094 + g * 0.00004), 0.012, 0.012, 'MetalDark')
        for s in (-1, 1): p.torno([(0.032, -0.02), (0.032, 0.02)], 'MetalDark', 8, (s * 0.222, 0, 0), 'x')
        for k in range(4): p.torno([(0.125 + k * 0.012, -0.118 + k * 0.03), (0.145 + k * 0.012, -0.108 + k * 0.03)], tom(cor), 10, eixo='z')
    if tipo == 'chao':
        for s in (-1, 1):
            p.cano([(s * 0.27, 0.018, -0.28), (s * 0.27, 0.018, 0.28)], 0.018, 'MetalDark', 6)
            p.cano([(s * 0.27, 0.02, 0), (s * 0.25, 0.42, 0)], 0.016, 'MetalDark', 6)
        for z in (-0.25, 0.25): p.cano([(-0.27, 0.018, z), (0.27, 0.018, z)], 0.0165, 'MetalDark', 6)
        with p.frame(0, 0.42, 0, 0, inclina): cabeca()
        p.cano([(0, 0.4, -0.12), (0.04, 0.2, -0.24), (0.1, 0.014, -0.34), (0.35, 0.012, -0.5)], 0.011, 'ClothBlack', 4)
        p.solido(-0.27, 0, -0.27, 0.27, 0.62, 0.27)
        if aceso:
            a = math.radians(-inclina)
            p.luz(0, 0.42 + math.sin(a) * 0.5, math.cos(a) * 0.5, luz, alcance, forca, 0.05)
    else:
        p.torno([(0.09, 0), (0.09, 0.02)], 'MetalDark', 8, eixo='z')
        p.cano([(0, 0, 0.01), (0, 0, 0.16)], 0.022, 'MetalDark', 6)
        p.cano([(-0.225, 0, 0.3), (-0.225, 0, 0.16), (0.225, 0, 0.16), (0.225, 0, 0.3)], 0.016, 'MetalDark', 6)
        with p.frame(0, 0, 0.3, 0, inclina if inclina > 0 else 35): cabeca()
        if aceso: p.luz(0, -0.35, 0.7, luz, alcance, forca, 0.05)
