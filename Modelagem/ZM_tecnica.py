from ZM_moveis import *

luzinhas = ('ToxicGlow', 'ToxicGlow', 'HotSpark', 'CoreBlue', 'LightBladeRed')


def led(p, x, y, z, cor, ligado=True, r=0.006): p.face([(x - r, y - r, z), (x + r, y - r, z), (x + r, y + r, z), (x - r, y + r, z)], cor if ligado else 'MetalPlateDark', 'g' if ligado else 'k')


def caixa_papelao(p, x, y, z, w, h, d, giro=0, cor='KhakiDark', fita='KhakiLight'):
    with p.frame(x, y, z, giro):
        p.bloco(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor)
        p.bloco(-0.03, h - 0.06, -d / 2 - 0.005, 0.03, h + 0.005, d / 2 + 0.005, fita)


def lata(p, x, y, z, r=0.09, h=0.2, cor='MetalLight', faixa='HullRed'):
    p.torno([(r, y), (r, y + h * 0.25), (r, y + h * 0.75), (r * 0.94, y + h)], lambda i, s: faixa if i == 1 else cor, 8, (x, 0, z), tampas=(False, True))


def galao(p, x, y, z, giro=0, cor='HullRed'):
    with p.frame(x, y, z, giro):
        p.prisma([(-0.12, 0), (0.12, 0), (0.12, 0.29), (0.06, 0.36), (-0.12, 0.36)], 'z', -0.07, 0.07, cor, encolhe=0.014)
        p.cano([(0.005, 0.355, 0), (0.005, 0.4, 0), (-0.1, 0.4, 0), (-0.1, 0.355, 0)], 0.012, cor, 5)
        p.torno([(0.024, 0.31), (0.024, 0.365)], 'ClothBlack', 6, (0.088, 0, 0))
        for f in (-1, 1): p.barra((-0.085, 0.05, f * 0.0705), (0.085, 0.26, f * 0.0705), 0.012, 0.022, tom(cor))


def caixa_plastica(p, x, y, z, w, h, d, giro=0, cor='ClothBlue'):
    with p.frame(x, y, z, giro):
        p.aneis([[(sx * w / 2 * f, yy, sz * d / 2 * f) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for yy, f in ((0, 0.9), (h, 1.0), (h, 0.93), (h * 0.55, 0.9))], cor)
        p.bloco(-w / 2 - 0.006, h - 0.03, -d / 2 - 0.006, w / 2 + 0.006, h - 0.012, -d / 2 + 0.006, tom(cor))
        p.bloco(-w / 2 - 0.006, h - 0.03, d / 2 - 0.006, w / 2 + 0.006, h - 0.012, d / 2 + 0.006, tom(cor))


def ferramentas(p, x, y, z, giro=0, cor='HullRed'):
    with p.frame(x, y, z, giro):
        p.prisma([(-0.11, 0), (0.11, 0), (0.11, 0.14), (0.05, 0.2), (-0.05, 0.2), (-0.11, 0.14)], 'x', -0.24, 0.24, cor, encolhe=0.008)
        p.cano([(-0.09, 0.195, 0), (-0.09, 0.25, 0), (0.09, 0.25, 0), (0.09, 0.195, 0)], 0.01, 'MetalDark', 5)
        for s in (-1, 1): p.bloco(s * 0.14 - 0.02, 0.105, 0.105, s * 0.14 + 0.02, 0.155, 0.122, 'MetalLight')


def bobina(p, x, y, z, r=0.17, w=0.16, cor='Rust', fio='ClothBlack'):
    p.torno([(r, 0), (r, 0.02), (r * 0.72, 0.02), (r * 0.72, w - 0.02), (r, w - 0.02), (r, w), (0.03, w), (0.03, w - 0.03)], lambda i, s: fio if i == 2 else cor, 10, (x, y, z))


@peca
def servidor(p, rng, n=1, ligado=True, cor='ClothBlack', portas=None, cabos=True, h=2.0, w=0.62, d=0.9):
    total = n * w
    portas = portas or '-' * n
    fundo, frente = -d / 2, d / 2
    p.bloco(-total / 2 + 0.03, 0, fundo + 0.04, total / 2 - 0.03, 0.07, frente - 0.05, 'MetalDark')
    p.bloco(-total / 2, 0.07, fundo, total / 2, 0.11, frente, cor, 0.006)
    p.bloco(-total / 2, h - 0.05, fundo, total / 2, h, frente, cor, 0.008)
    p.solido(-total / 2, 0, fundo, total / 2, h, frente)
    for i in range(n + 1):
        x = -total / 2 + i * w
        x0, x1 = (x, x + 0.024) if i == 0 else (x - 0.024, x) if i == n else (x - 0.018, x + 0.018)
        p.bloco(x0, 0.11, fundo, x1, h - 0.05, frente, cor)
    for i in range(n):
        x = -total / 2 + (i + 0.5) * w
        a, b = x - w / 2 + 0.024, x + w / 2 - 0.024
        p.bloco(a, 0.11, fundo, b, h - 0.05, fundo + 0.014, 'MechaGray')
        for q in range(3):
            y = 0.35 + q * 0.55
            p.bloco(a + 0.08, y, fundo - 0.006, b - 0.08, y + 0.3, fundo + 0.002, 'Black')
            for e in range(4): p.bloco(a + 0.08, y + 0.05 + e * 0.065, fundo - 0.014, b - 0.08, y + 0.062 + e * 0.065, fundo - 0.004, 'MetalPlateDark')
        for s in (-1, 1): p.bloco(x + s * 0.12 - 0.06, h - 0.002, -0.2, x + s * 0.12 + 0.06, h + 0.016, 0.05, 'MechaGray', 0.005)
        f = frente - 0.07
        p.face([(a, 0.11, f - 0.16), (b, 0.11, f - 0.16), (b, h - 0.05, f - 0.16), (a, h - 0.05, f - 0.16)], 'Black')
        for s, q in ((-1, a), (1, b - 0.022)): p.bloco(q, 0.11, f - 0.02, q + 0.022, h - 0.05, f - 0.002, 'MetalLight')
        y, tomadas = 0.13, []
        antes = None
        while y < h - 0.16:
            tipo = rng.choice([t for t in ('discos', 'lamina', 'lamina2', 'rede', 'fonte', 'vazio', 'tela') if t != antes])
            antes = tipo
            u = {'discos': 0.178, 'lamina': 0.089, 'lamina2': 0.134, 'rede': 0.089, 'fonte': 0.222, 'vazio': 0.134, 'tela': 0.267}[tipo]
            if y + u > h - 0.06: break
            y0, y1 = y + 0.003, y + u - 0.003
            y += u
            if tipo == 'vazio': continue
            chapa = {'discos': 'MetalDark', 'lamina': 'MechaGray', 'lamina2': 'SteelGrayDark', 'rede': 'ClothNavy', 'fonte': 'MechaGray', 'tela': 'KhakiLight'}[tipo]
            p.bloco(a + 0.002, y0, f - 0.012, b - 0.002, y1, f + 0.016, chapa)
            z = f + 0.0155
            for s in (-1, 1): p.bloco(x + s * (w / 2 - 0.05) - 0.008, y0 + 0.016, z - 0.002, x + s * (w / 2 - 0.05) + 0.008, y1 - 0.016, z + 0.022, 'MetalLight')
            c0, c1 = a + 0.06, b - 0.06
            if tipo == 'discos':
                for k in range(6):
                    for j in range(2):
                        q0, q1 = c0 + k * (c1 - c0) / 6 + 0.004, c0 + (k + 1) * (c1 - c0) / 6 - 0.004
                        r0, r1 = y0 + 0.012 + j * 0.076, y0 + 0.08 + j * 0.076
                        p.face([(q0, r0, z + 0.0055), (q1, r0, z + 0.0055), (q1, r1, z + 0.0055), (q0, r1, z + 0.0055)], 'SteelGrayDark' if (k * 3 + j) % 5 else 'MechaGray')
                        led(p, q1 - 0.012, r1 - 0.012, z + 0.0095, rng.choice(luzinhas), ligado and rng.random() < 0.8, 0.005)
            elif tipo in ('lamina', 'lamina2'):
                p.bloco(c0, y0 + 0.02, z - 0.002, c0 + (c1 - c0) * 0.62, y1 - 0.02, z + 0.006, 'Black')
                for k in range(7): p.face([(c0 + (k + 0.7) * (c1 - c0) * 0.08, y0 + 0.02, z + 0.0115), (c0 + (k + 0.95) * (c1 - c0) * 0.08, y0 + 0.02, z + 0.0115), (c0 + (k + 0.95) * (c1 - c0) * 0.08, y1 - 0.02, z + 0.0115), (c0 + (k + 0.7) * (c1 - c0) * 0.08, y1 - 0.02, z + 0.0115)], chapa)
                for k in range(3): led(p, c1 - 0.02 - k * 0.026, (y0 + y1) / 2, z + 0.0035, luzinhas[(k + int(y * 20)) % 5], ligado, 0.0065)
            elif tipo == 'rede':
                for k in range(8):
                    q = c0 + (k + 0.5) * (c1 - c0) / 8
                    p.bloco(q - 0.016, y0 + 0.02, z - 0.002, q + 0.016, y0 + 0.052, z + 0.005, 'Black')
                    led(p, q, y1 - 0.016, z + 0.0035, 'ToxicGlow' if k % 3 else 'HotSpark', ligado, 0.0045)
                    if rng.random() < 0.6: tomadas.append((q, y0 + 0.036, z + 0.004))
            elif tipo == 'fonte':
                for s in (-1, 1):
                    p.torno([(0.075, z - 0.008), (0.075, z + 0.012), (0.062, z + 0.012), (0.062, z - 0.002)], 'MetalLight', 8, (x + s * 0.13, (y0 + y1) / 2, 0), 'z', (True, True))
                    p.disco((x + s * 0.13, (y0 + y1) / 2, z + 0.006), 0.06, 'Black', 8)
                    for k in range(3):
                        g = math.pi * k / 3 + 0.3
                        a_, b_ = math.cos(g), math.sin(g)
                        p.face([(x + s * 0.13 + u * a_ - v * b_, (y0 + y1) / 2 + u * b_ + v * a_, z + 0.0115 + k * 0.0008) for u, v in ((-0.066, -0.004), (0.066, -0.004), (0.066, 0.004), (-0.066, 0.004))], 'MetalLight')
                led(p, x, y1 - 0.03, z + 0.0035, 'HotSpark', ligado, 0.008)
                led(p, x, y1 - 0.06, z + 0.0035, 'ToxicGlow', ligado, 0.008)
            else:
                p.bloco(c0 + 0.03, y0 + 0.03, z - 0.002, c1 - 0.03, y1 - 0.03, z + 0.006, 'TrinitDark')
                for k in range(5): p.bloco(c1 - 0.05 - (0.2, 0.28, 0.12, 0.24, 0.17)[k], y1 - 0.062 - k * 0.032, z + 0.003, c1 - 0.05, y1 - 0.052 - k * 0.032, z + 0.0105, 'ToxicGlow' if ligado else 'TrinitMid', em='g' if ligado else 'k')
        if cabos:
            for k, (q, yy, z) in enumerate(tomadas[:5]):
                desce = max(0.16, yy - rng.uniform(0.25, 0.8))
                lado = a + 0.03 + 0.012 * (k % 3) if q < x else b - 0.03 - 0.012 * (k % 3)
                p.cano([(q, yy, z), (q, yy - 0.01, z + 0.05), (lado, yy - 0.14, z + 0.05), (lado, desce, z + 0.04), (lado + (0.05 if q < x else -0.05), desce - 0.04, z - 0.01)], 0.0055, ('ClothBlue', 'ClothYellow', 'HullRed', 'ClothGray')[k % 4], 4)
        estado = portas[i % len(portas)]
        if estado in 'va':
            for y in (0.3, h - 0.3): p.cano([(x - w / 2 + 0.006, y - 0.04, frente + 0.016), (x - w / 2 + 0.006, y + 0.04, frente + 0.016)], 0.0195, 'MetalLight', 6)
            with p.frame(x - w / 2 + 0.006, 0, frente + 0.028, -100 if estado == 'a' else 0):
                pw = w - 0.012
                for x0, x1, y0, y1 in ((0, 0.045, 0.1, h - 0.03), (pw - 0.045, pw, 0.1, h - 0.03), (0.045, pw - 0.045, 0.1, 0.16), (0.045, pw - 0.045, h - 0.09, h - 0.03)): p.bloco(x0, y0, -0.026, x1, y1, 0, cor)
                p.bloco(0.04, 0.155, -0.016, pw - 0.04, h - 0.085, -0.01, 'Glass', em='v')
                p.bloco(pw - 0.034, 0.98, -0.004, pw - 0.012, 1.14, 0.02, 'MetalLight', 0.004)


def medidor(p, x, y, z, r, giro, cor='EyeWhite'):
    p.torno([(r, z - 0.004), (r, z + 0.018), (r * 0.86, z + 0.018), (r * 0.84, z + 0.006)], 'ClothBlack', 10, (x, y, 0), 'z', (False, False))
    p.disco((x, y, z + 0.0085), r * 0.86, cor, 10)
    for k in range(5):
        g = math.radians(-30 + k * 60)
        p.face([(x + math.cos(g + o) * r * q, y + math.sin(g + o) * r * q, z + 0.0145) for o, q in ((-0.06, 0.6), (-0.06, 0.78), (0.06, 0.78), (0.06, 0.6))], 'HullRed' if k == 0 else 'Black')
    g = math.radians(giro)
    a, b = math.cos(g), math.sin(g)
    p.face([(x + u * a - v * b, y + u * b + v * a, z + 0.0155) for u, v in ((-r * 0.15, -0.0045), (r * 0.58, -0.002), (r * 0.58, 0.002), (-r * 0.15, 0.0045))], 'HullRed')


@peca
def painel_controle(p, rng, w=2.4, cor='PlasterMint', ligado=False, modulos=None, tela='ToxicGlow'):
    escura = tom(cor)
    perfil = [(-0.36, 0.09), (0.16, 0.09), (0.2, 0.6), (0.42, 0.7), (0.42, 0.75), (0.0, 0.83), (-0.14, 1.27), (-0.2, 1.3), (-0.36, 1.3)]
    p.prisma(perfil, 'x', -w / 2 + 0.03, w / 2 - 0.03, cor)
    fora = [(-0.375, 0.0), (0.18, 0.0), (0.225, 0.585), (0.445, 0.685), (0.445, 0.77), (0.018, 0.85), (-0.12, 1.285), (-0.19, 1.325), (-0.375, 1.325)]
    for s in (-1, 1): p.prisma(fora, 'x', s * (w / 2 - 0.03), s * w / 2, escura)
    p.bloco(-w / 2 + 0.03, 0, -0.33, w / 2 - 0.03, 0.09, 0.12, 'MetalDark')
    n = max(1, round((w - 0.06) / 0.6))
    passo = (w - 0.06) / n
    escolha = list(modulos) if modulos else []
    while len(escolha) < n:
        lote = ['medidores', 'tela', 'luzes', 'registro']
        rng.shuffle(lote)
        escolha += lote
    a = math.degrees(math.atan2(0.14, 0.44))
    b = math.degrees(math.atan2(0.42, 0.08))
    for i in range(n):
        x = -w / 2 + 0.03 + (i + 0.5) * passo
        if i: p.barra((x - passo / 2, 0.832, 0.002), (x - passo / 2, 1.268, -0.137), 0.012, 0.014, escura)
        p.bloco(x - passo / 2 + 0.04, 0.16, 0.05, x + passo / 2 - 0.04, 0.52, 0.2105, escura, 0.006)
        for q in range(3): p.bloco(x - 0.12, 0.4 + q * 0.03, 0.2, x + 0.12, 0.412 + q * 0.03, 0.2175, 'Black')
        with p.frame(x, 0.83, 0.0, 0, -a):
            tipo = escolha[i]
            if tipo == 'medidores':
                for k in range(3): medidor(p, (k - 1) * 0.17, 0.32, 0, 0.07, rng.uniform(20, 200))
                for k in range(2): medidor(p, (k - 0.5) * 0.24, 0.14, 0, 0.09, rng.uniform(20, 200), 'KhakiLight')
            elif tipo == 'tela':
                for x0, x1, y0, y1 in ((-0.24, -0.19, 0.05, 0.42), (0.19, 0.24, 0.05, 0.42), (-0.19, 0.19, 0.05, 0.1), (-0.19, 0.19, 0.37, 0.42)): p.bloco(x0, y0, -0.004, x1, y1, 0.026, 'KhakiLight')
                p.bloco(-0.192, 0.098, -0.009, 0.192, 0.372, 0.009, 'TrinitDark')
                for k in range(6): p.bloco(0.16 - (0.2, 0.27, 0.14, 0.3, 0.09, 0.22)[k], 0.33 - k * 0.036, 0.006, 0.16, 0.341 - k * 0.036, 0.0145, tela if ligado else 'TrinitMid', em='g' if ligado else 'k')
                if ligado: p.luz(0, 0.22, 0.4, tela, 2.4, 0.5, 0.2, 2.5)
            elif tipo == 'luzes':
                p.bloco(-0.25, 0.06, -0.004, 0.25, 0.42, 0.008, 'MetalDark', 0.003)
                for k in range(5):
                    for j in range(4):
                        c = ('HotSpark', 'ToxicGlow', 'LightBladeRed', 'CoreBlue', 'EyeWhite')[(k * 2 + j * 3 + int(rng.random() * 2)) % 5]
                        aceso = ligado and rng.random() < 0.55
                        p.bloco((k - 2) * 0.095 - 0.036, 0.085 + j * 0.083, 0.004, (k - 2) * 0.095 + 0.036, 0.143 + j * 0.083, 0.018, c if aceso else ('KhakiDark', 'PaintGreen', 'CharMouth', 'ClothNavy', 'MetalPlateDark')[(k * 2 + j * 3) % 5], em='g' if aceso else 'k')
            else:
                for k in range(2):
                    q = (k - 0.5) * 0.25
                    p.bloco(q - 0.11, 0.06, -0.004, q + 0.11, 0.42, 0.014, 'MetalDark', 0.004)
                    p.bloco(q - 0.085, 0.09, 0.008, q + 0.085, 0.36, 0.0205, 'Paper')
                    for j, cc in enumerate(('HullRed', 'ClothBlue')):
                        anda = [q - 0.03 + j * 0.055 + 0.03 * noise.noise(Vector((t * 0.9 + k * 7, j * 5, i))) for t in range(7)]
                        for t in range(6): p.face([(anda[t] - 0.003, 0.1 + t * 0.042, 0.0245), (anda[t] + 0.003, 0.1 + t * 0.042, 0.0245), (anda[t + 1] + 0.003, 0.142 + t * 0.042, 0.0245), (anda[t + 1] - 0.003, 0.142 + t * 0.042, 0.0245)], cc)
                    p.bloco(q - 0.1, 0.355, 0.006, q + 0.1, 0.4, 0.034, 'MetalLight', 0.004)
        with p.frame(x, 0.7485, 0.42, 0, -b):
            p.bloco(-passo / 2 + 0.05, 0.05, -0.004, passo / 2 - 0.05, 0.36, 0.007, 'MetalPlate', 0.002)
            tipo = rng.choice(('alavancas', 'botoes', 'chaves'))
            if tipo == 'alavancas':
                for k in range(4):
                    q = (k - 1.5) * 0.115
                    p.bloco(q - 0.02, 0.09, 0.004, q + 0.02, 0.31, 0.013, 'Black')
                    t = 0.14 + 0.12 * rng.random()
                    p.cano([(q, t, 0.01), (q, t + 0.012, 0.075)], 0.006, 'MetalLight', 5)
                    p.bola((q, t + 0.015, 0.085), 0.018, ('HullRed', 'ClothBlack', 'MechaYellow')[k % 3], 0)
            elif tipo == 'botoes':
                for k in range(5):
                    for j in range(3): p.torno([(0.022, 0.004), (0.018, 0.021)], ('HullRed', 'MechaYellow', 'PaintGreen', 'EyeWhite', 'ClothBlack')[(k + j * 2) % 5], 6, ((k - 2) * 0.085, 0.11 + j * 0.095, 0), 'z')
                p.bloco(-0.2, 0.335, 0.004, 0.2, 0.352, 0.0115, 'Paper')
            else:
                for k in range(6):
                    q = (k - 2.5) * 0.075
                    p.bloco(q - 0.014, 0.21, 0.004, q + 0.014, 0.27, 0.013, 'Black')
                    p.barra((q, 0.24, 0.01), (q, 0.24 + rng.choice((-0.02, 0.02)), 0.045), 0.01, 0.01, 'MetalLight')
                    p.bloco(q - 0.02, 0.29, 0.004, q + 0.02, 0.305, 0.0115, 'Paper')
                for k in range(3):
                    p.torno([(0.032, 0.004), (0.028, 0.028)], 'ClothBlack', 9, ((k - 1) * 0.14, 0.125, 0), 'z')
                    p.barra(((k - 1) * 0.14, 0.115, 0.03), ((k - 1) * 0.14 + 0.012, 0.15, 0.03), 0.007, 0.009, 'EyeWhite')
    p.casco([(x, y, z) for x in (-w / 2, w / 2) for z, y in ((-0.37, 0), (0.42, 0), (0.44, 0.76), (0.0, 0.85))])
    p.casco([(x, y, z) for x in (-w / 2, w / 2) for z, y in ((-0.37, 0.8), (0.01, 0.8), (-0.13, 1.32), (-0.37, 1.32))])


@peca
def prateleira_industrial(p, rng, w=1.8, d=0.6, h=2.1, niveis=4, carga='mista', cheia=0.8, cor='ClothBlue', viga='JumpOrange', deque='MetalPlate'):
    for sx in (-1, 1):
        x = sx * (w / 2 - 0.025)
        for sz in (-1, 1):
            z = sz * (d / 2 - 0.02)
            p.bloco(x - 0.025, 0.012, z - 0.02, x + 0.025, h, z + 0.02, cor)
            p.bloco(x - 0.045, 0, z - 0.035, x + 0.045, 0.014, z + 0.035, 'MetalDark')
        for i in range(3):
            y = 0.18 + i * (h - 0.4) / 3
            t = y + (h - 0.4) / 3
            p.barra((x, y, -d / 2 + 0.04), (x, t, d / 2 - 0.04) if i % 2 == 0 else (x, y, d / 2 - 0.04), 0.012, 0.028, tom(cor))
            if i % 2: p.barra((x, y, d / 2 - 0.04), (x, t, -d / 2 + 0.04), 0.012, 0.028, tom(cor))
    ys = [0.12 + i * (h - 0.3) / (niveis - 1) for i in range(niveis)]
    for i, y in enumerate(ys):
        for sz in (-1, 1): p.bloco(-w / 2 + 0.05, y - 0.06, sz * (d / 2 - 0.02) - 0.017, w / 2 - 0.05, y + 0.012, sz * (d / 2 - 0.02) + 0.017, viga)
        p.bloco(-w / 2 + 0.05, y - 0.012, -d / 2 + 0.037, w / 2 - 0.05, y + 0.006, d / 2 - 0.037, deque)
        for q in (-0.3, 0.3): p.bloco(q * w - 0.02, y - 0.045, -d / 2 + 0.037, q * w + 0.02, y - 0.012, d / 2 - 0.037, 'MetalPlateDark')
        p.ponto('nivel%d' % i, 0, y + 0.014, 0)
        if carga == 'vazia': continue
        vao = (ys[1] - ys[0] if i < niveis - 1 else 0.55) - 0.12
        x, topo = -w / 2 + 0.09, y + 0.0125
        while x < w / 2 - 0.2:
            if rng.random() > cheia:
                x += rng.uniform(0.15, 0.3)
                continue
            tipo = rng.choice({'mista': ('papelao', 'papelao', 'latas', 'plastica', 'galao', 'ferramentas', 'bobina'), 'caixas': ('papelao', 'papelao', 'plastica'), 'oficina': ('latas', 'galao', 'ferramentas', 'bobina', 'plastica'), 'mantimentos': ('latas', 'latas', 'papelao', 'galao')}[carga])
            resto = w / 2 - 0.06 - x
            if tipo == 'papelao':
                a, b, c = min(resto, rng.uniform(0.3, 0.46)), min(vao, rng.uniform(0.2, 0.34)), min(d - 0.1, rng.uniform(0.34, 0.46))
                caixa_papelao(p, x + a / 2, topo, 0, a, b, c, rng.uniform(-3, 3))
                if b * 2 < vao and rng.random() < 0.4: caixa_papelao(p, x + a / 2, topo + b + 0.0055, 0, a * 0.8, b * 0.8, c * 0.85, rng.uniform(-9, 9))
                x += a + 0.05
            elif tipo == 'latas':
                k = max(1, min(3, int(resto / 0.2)))
                faixa = rng.choice(('HullRed', 'LabTeal', 'PaintGreen', 'JumpOrange'))
                for q in range(k):
                    lata(p, x + 0.095 + q * 0.2, topo, 0.09, 0.085, 0.19, 'MetalLight', faixa)
                    if rng.random() < 0.6: lata(p, x + 0.095 + q * 0.2, topo, -0.12, 0.085, 0.19, 'MetalLight', faixa)
                x += k * 0.2 + 0.03
            elif tipo == 'plastica' and resto > 0.42:
                caixa_plastica(p, x + 0.2, topo, 0, 0.38, 0.2, 0.42, rng.uniform(-3, 3), rng.choice(('ClothBlue', 'PaintGreen', 'ClothGray')))
                x += 0.44
            elif tipo == 'galao' and vao > 0.4:
                galao(p, x + 0.1, topo, 0.04, 90 + rng.uniform(-8, 8), rng.choice(('HullRed', 'OliveDark', 'ClothBlue')))
                x += 0.21
            elif tipo == 'ferramentas' and resto > 0.52 and vao > 0.26:
                ferramentas(p, x + 0.26, topo, 0, rng.uniform(-6, 6), rng.choice(('HullRed', 'ClothBlue')))
                x += 0.56
            elif tipo == 'bobina' and resto > 0.36:
                bobina(p, x + 0.18, topo, 0, 0.17, 0.16, 'WoodLight', rng.choice(('ClothBlack', 'HullRed', 'Rust')))
                x += 0.4
            else: x += 0.12
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def caixote(p, rng, s=0.9, w=None, h=None, d=None, aberto=False, cor='PlankLight', canto='WoodDark', texto=''):
    w, h, d = w or s, h or s, d or s
    t = 0.022
    if aberto: p.aneis([[(sx * (w / 2 - t) * f, y, sz * (d / 2 - t) * f) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, f in ((0.03, 1), (h - 0.012, 1), (h - 0.012, 0.965), (h * 0.62, 0.965))], 'RootDark')
    else: p.bloco(-w / 2 + t, 0.03, -d / 2 + t, w / 2 - t, h - t, d / 2 - t, 'RootDark')
    n = max(3, round(h / 0.2))
    passo = (h - 0.03) / n
    for i in range(n):
        y0, y1 = 0.03 + i * passo + 0.006, 0.03 + (i + 1) * passo - 0.006
        for sz in (-1, 1): p.bloco(-w / 2 + 0.004, y0, sz * (d / 2 - t) - (0 if sz > 0 else t), w / 2 - 0.004, y1, sz * (d / 2 - t) + (t if sz > 0 else 0), cor if (i + sz) % 3 else 'PlankDark')
        for sx in (-1, 1): p.bloco(sx * (w / 2 - t) - (0 if sx > 0 else t), y0, -d / 2 + t, sx * (w / 2 - t) + (t if sx > 0 else 0), y1, d / 2 - t, cor if (i * 2 + sx) % 3 else 'PlankDark')
    e = 0.075
    for sz in (-1, 1):
        for sx in (-1, 1):
            q = sx * (w / 2 - e / 2 + 0.012)
            p.bloco(q - e / 2, 0, sz * (d / 2) - (0 if sz > 0 else 0.022), q + e / 2, h, sz * (d / 2) + (0.022 if sz > 0 else 0), canto, 0.004)
    for sx in (-1, 1):
        for sz in (-1, 1):
            q = sz * (d / 2 - e / 2 - 0.004)
            p.bloco(sx * (w / 2) - (0 if sx > 0 else 0.02), 0.03, q - e / 2, sx * (w / 2) + (0.02 if sx > 0 else 0), h - 0.01, q + e / 2, canto)
    tampa = max(3, round(d / 0.22))
    if aberto:
        for k in range(16):
            a, r = rng.random() * math.tau, rng.uniform(0.1, 0.38)
            x, z = math.cos(a) * r * w, math.sin(a) * r * d
            q = rng.uniform(0, 3.14)
            p.barra((x - math.cos(q) * 0.07, h * 0.62 + rng.uniform(0.006, 0.012), z - math.sin(q) * 0.07), (x + math.cos(q) * 0.07, h * 0.62 + rng.uniform(-0.01, 0.03), z + math.sin(q) * 0.07), 0.02, 0.008, 'Hay' if k % 2 else 'HayDark')
        with p.frame(w / 2 + 0.05 + h * 0.18, 0.012, 0, 0, 0, 90 + 12):
            for i in range(tampa): p.bloco(0.0, 0, -d / 2 + i * d / tampa + 0.006, w, t, -d / 2 + (i + 1) * d / tampa - 0.006, cor)
            for x in (0.16, w - 0.16): p.bloco(x - 0.035, t, -d / 2 + 0.01, x + 0.035, t + 0.02, d / 2 - 0.01, canto)
    else:
        for i in range(tampa): p.bloco(-w / 2 + 0.01, h - t, -d / 2 + i * d / tampa + 0.006, w / 2 - 0.01, h + 0.002 - (i % 2) * 0.003, -d / 2 + (i + 1) * d / tampa - 0.006, cor if i % 3 else 'PlankDark')
        for x in (-w / 2 + 0.14, w / 2 - 0.14): p.bloco(x - 0.035, h, -d / 2 + 0.01, x + 0.035, h + 0.022, d / 2 - 0.01, canto)
    if texto: p.texto(texto, (0, h * 0.5, d / 2 + 0.0055), min(0.14, h * 0.18), 'Black', largura=w - 0.24)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('topo', 0, h + 0.024, 0)


@peca
def barril(p, rng, cor='MechaYellow', faixa=None, simbolo='trevo', deitado=False, aberto=False, vaza=None, amassado=0.0, lados=14):
    r, h = 0.29, 0.88
    escura = faixa or tom(cor)
    linhas = [(r - 0.012, 0.0), (r, 0.012), (r, 0.03), (r - 0.012, 0.045), (r - 0.012, 0.285), (r + 0.006, 0.3), (r - 0.012, 0.315), (r - 0.012, 0.565), (r + 0.006, 0.58), (r - 0.012, 0.595), (r - 0.012, h - 0.045), (r, h - 0.03), (r, h - 0.002), (r - 0.012, h), (r - 0.026, h), (r - 0.026, h - (0.5 if aberto else 0.022))]
    faces = p.torno(linhas, lambda i, s: ('RootDark' if aberto and i == 14 else escura if i in (0, 1, 2, 11, 12, 13, 14) or faixa and i in (6,) else cor), lados)
    if aberto: p.disco_chao((0, h - 0.4, 0), r - 0.022, vaza or 'ToxicDark', lados)
    else:
        p.torno([(0.034, h - 0.024), (0.034, h - 0.008), (0.024, h - 0.004)], 'MetalLight', 8, (0.15, 0, 0.08))
        p.torno([(0.02, h - 0.024), (0.02, h - 0.01)], 'MetalLight', 6, (-0.16, 0, -0.06))
    if simbolo:
        m = [(math.sin(a) * (r - 0.0135), math.cos(a) * (r - 0.0135)) for a in (-0.42, -0.21, 0, 0.21, 0.42)]
        for f, y0, y1, c in ((0, 0.335, 0.545, 'Paper'),):
            linhas = [[(x * 1.0, y, z) for x, z in m] for y in (y0, y1)]
            p.folha(linhas, c, 0.006, True)
        with p.frame(0, 0.44, r - 0.0012):
            if simbolo == 'trevo': p.trevo((0, 0, 0), 0.088, 'Black')
            elif simbolo == 'fogo': p.face([(-0.05, -0.08, 0), (0.05, -0.08, 0), (0.075, -0.02, 0), (0.035, 0.035, 0), (0.0, 0.09, 0), (-0.03, 0.03, 0), (-0.07, -0.01, 0)], 'HullRed')
            elif simbolo == 'gota': p.face([(-0.045, -0.075, 0), (0.045, -0.075, 0), (0.065, -0.03, 0), (0.0, 0.09, 0), (-0.065, -0.03, 0)], 'ClothBlue')
            else: p.texto(simbolo, (0, 0, 0), 0.06, 'Black', largura=0.2)
    if amassado:
        a = rng.random() * math.tau
        d = Vector((math.sin(a), 0, math.cos(a)))
        for v in p.k.bm.verts:
            q = v.co.dot(d)
            if q > r * 0.45: v.co -= d * (q - r * 0.45) * amassado * max(0, 1 - ((v.co.y - 0.55) / 0.3) ** 2)
    p.casco([(math.cos(math.tau * s / 8) * r, y, math.sin(math.tau * s / 8) * r) for s in range(8) for y in (0, h)])
    if deitado: p.tomba(0, 90, 0)


def volante(p, c, eixo, r=0.11, cor='HullRed'):
    e = Vector(eixo).normalized()
    u = e.cross(Vector((0, 1, 0)) if abs(e.y) < 0.9 else Vector((1, 0, 0))).normalized()
    w = e.cross(u)
    c = Vector(c)
    p.cano([c + (u * math.cos(math.tau * k / 10) + w * math.sin(math.tau * k / 10)) * r for k in range(10)], r * 0.11, cor, 5, fechado=True)
    for k in range(3):
        g = math.pi * k / 3
        o = u * math.cos(g) + w * math.sin(g)
        p.barra(c - o * r, c + o * r, r * 0.13, r * 0.09 + k * 0.0015, cor)
    p.cano([c - e * r * 0.16, c + e * r * 0.2], r * 0.2, cor, 6)


@trecho
def tubulacao(p, rng, pontos, raio=0.08, cor='MetalPlate', junta=None, lados=10, valvulas=(), piso=None, teto=None, cada=2.4, pontas=True, gelo=False, colide=True):
    junta = junta or tom(cor)
    pts = [Vector(q) for q in pontos]
    curva = raio * 2.4
    p.cano(pts, raio, cor, lados, curva, (pontas, pontas))
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        d = b - a
        comp = d.length
        u = d.normalized()
        ini, fim = (curva if i else 0.0), (curva if i < len(pts) - 2 else 0.0)
        marcas = []
        util = comp - ini - fim
        if i: marcas.append(ini)
        if fim: marcas.append(comp - fim)
        if i == 0 and pontas: marcas.append(raio * 0.25)
        if i == len(pts) - 2 and pontas: marcas.append(comp - raio * 0.25)
        meio = max(0, round(util / cada) - 1)
        marcas += [ini + util * (q + 1) / (meio + 1) for q in range(meio)]
        for t in marcas:
            q = a + u * t
            g = max(0.02, raio * 0.22)
            p.cano([q - u * g, q + u * g], raio * 1.32, junta, lados)
        if i in valvulas and util > raio * 5:
            q = a + u * (ini + util * 0.5 + (cada * 0.25 if meio % 2 else 0))
            for s in (-1, 1): p.cano([q + u * s * raio * 1.5, q + u * s * raio * 2.0], raio * 1.42, junta, lados)
            p.cano([q - u * raio * 1.55, q - u * raio * 0.8, q + u * raio * 0.8, q + u * raio * 1.55], [raio * 1.1, raio * 1.45, raio * 1.45, raio * 1.1], junta, lados)
            eixo = Vector((0, 1, 0)) if abs(u.y) < 0.7 else Vector((0, 0, 1))
            p.cano([q + eixo * raio, q + eixo * (raio * 1.6 + 0.12)], max(0.012, raio * 0.22), 'MetalLight', 6)
            volante(p, q + eixo * (raio * 1.6 + 0.12), eixo, max(0.085, raio * 1.25))
        if abs(u.y) < 0.3 and util > 0.5 and (piso is not None or teto is not None):
            k = max(1, round(util / cada))
            for j in range(k):
                q = a + u * (ini + util * (j + 0.5) / k) + u * raio * (3.2 if i in valvulas and j == k // 2 else 0)
                lado = Vector((u.z, 0, -u.x)).normalized()
                yaw = math.degrees(math.atan2(lado.x, lado.z)) - 90
                p.cano([q - u * 0.022, q + u * 0.022], raio * 1.14, 'MetalDark', lados)
                if teto is not None and teto - q.y > raio:
                    p.cano([q + Vector((0, raio * 1.1, 0)), Vector((q.x, teto - 0.01, q.z))], 0.01, 'MetalDark', 5)
                    with p.frame(q.x, teto - 0.014, q.z, yaw): p.bloco(-0.06, 0, -0.04, 0.06, 0.014, 0.04, 'MetalDark')
                elif piso is not None and q.y - piso > raio * 1.1:
                    with p.frame(q.x, piso, q.z, yaw):
                        alto = q.y - piso - raio * 1.08
                        p.bloco(-0.09, 0, -0.07, 0.09, 0.014, 0.07, 'MetalDark')
                        p.bloco(-0.028, 0.014, -0.028, 0.028, alto, 0.028, 'MetalDark')
                        p.bloco(-raio * 0.9, alto - 0.03, -0.034, raio * 0.9, alto + raio * 0.14, 0.034, 'MetalDark')
        if gelo and abs(u.y) < 0.5:
            for j in range(int(util / 0.4)):
                q = a + u * (ini + util * rng.random())
                p.cano([q - Vector((0, raio * 0.9, 0)), q - Vector((0, raio + rng.uniform(0.12, 0.45), 0))], [0.035, 0.003], 'Ice', 5, liso=False)
        if colide and raio >= 0.05:
            v = u.cross(Vector((0, 1, 0)) if abs(u.y) < 0.9 else Vector((1, 0, 0))).normalized() * raio
            o = u.cross(v)
            p.casco([z + v * sx + o * sy for z in (a, b) for sx in (-1, 1) for sy in (-1, 1)])


@peca
def lampada_teto(p, rng, tipo='calha', acesa=True, haste=0.35, cor='Flash', alcance=8.0, forca=2.0, pisca=0.0, caida=False, w=1.3):
    em = 'g' if acesa else 'k'
    if tipo == 'pendente':
        p.torno([(0.05, -0.03), (0.05, 0)], 'MetalDark', 8)
        p.cano([(0, -0.02, 0), (0, -haste, 0)], 0.012, 'MetalDark', 5)
        y = -haste
        p.torno([(0.04, y + 0.02), (0.055, y - 0.05), (0.075, y - 0.08), (0.23, y - 0.2), (0.235, y - 0.225), (0.222, y - 0.225), (0.07, y - 0.09)], lambda i, s: 'PaintGreen' if i < 4 else 'EyeWhite', 12)
        p.torno([(0.02, y - 0.08), (0.055, y - 0.13), (0.062, y - 0.17), (0.035, y - 0.21)], cor if acesa else 'WinterShade', 8, em=em)
        for k in range(4):
            g = math.pi * k / 4
            if k % 2 == 0: p.cano([(math.cos(g) * 0.228, y - 0.222, math.sin(g) * 0.228), (math.cos(g) * 0.12, y - 0.27, math.sin(g) * 0.12), (-math.cos(g) * 0.12, y - 0.27 - k * 0.003, -math.sin(g) * 0.12), (-math.cos(g) * 0.228, y - 0.222, -math.sin(g) * 0.228)], 0.005, 'MetalLight', 4)
        if acesa: p.luz(0, y - 0.85, 0, cor, alcance, forca, pisca)
        return
    y = -haste - 0.09

    def corpo():
        p.prisma([(-0.14, 0.0), (0.14, 0.0), (0.075, 0.07), (0.05, 0.085), (-0.05, 0.085), (-0.075, 0.07)], 'x', -w / 2, w / 2, 'LabWhite')
        for s in (-1, 1): p.prisma([(-0.148, -0.05), (0.148, -0.05), (0.148, 0.004), (0.08, 0.077), (0.05, 0.093), (-0.05, 0.093), (-0.08, 0.077), (-0.148, 0.004)], 'x', s * w / 2, s * (w / 2 + 0.02), 'SteelGrayLight')
        for s in (-1, 1): p.cano([(-w / 2 - 0.004, -0.024, s * 0.062), (w / 2 + 0.004, -0.024, s * 0.062)], 0.018, cor if acesa else 'WinterShade', 6, em=em)
        for s in (-1, 1): p.barra((-w / 2, -0.03, s * 0.138), (w / 2, -0.03, s * 0.138), 0.006, 0.036, 'SteelGrayLight')
        for k in range(5): p.bloco(-w / 2 + (k + 1) * w / 6 - 0.003, -0.046, -0.135, -w / 2 + (k + 1) * w / 6 + 0.003, -0.0005, 0.135, 'SteelGrayLight')
    if caida:
        a = 38
        with p.frame(-w * 0.38, y + 0.085, 0, 0, 0, -a):
            with p.frame(w * 0.38, -0.085, 0): corpo()
        p.cano([(-w * 0.38, y + 0.08, 0), (-w * 0.38, -0.008, 0)], 0.012, 'MetalDark', 5)
        fim = Vector((-w * 0.38, y + 0.085, 0)) + Vector((math.cos(math.radians(a)), -math.sin(math.radians(a)), 0)) * w * 0.76
        p.cano([(w * 0.38, -0.008, 0), (w * 0.38, -0.12, 0.01), (w * 0.36, -haste * 0.8, 0.02), (w * 0.3, y - 0.12, 0.01), (fim.x, fim.y, 0)], 0.012, 'ClothBlack', 4)
    else:
        with p.frame(0, y, 0): corpo()
        for s in (-1, 1): p.cano([(s * w * 0.38, y + 0.08, 0), (s * w * 0.38, -0.008, 0)], 0.007, 'MetalDark', 5)
    for s in (-1, 1): p.torno([(0.035, -0.02), (0.035, 0)], 'SteelGrayLight', 8, (s * w * 0.38, 0, 0))
    if acesa: p.luz(0, y - 0.35, 0, cor, alcance, forca, pisca)


@peca
def lampada_emergencia(p, rng, cor='LightBladeRed', acesa=True, alcance=6.0, forca=1.6, pisca=0.35, vel=1.0, eletroduto=0.0):
    p.torno([(0.11, 0), (0.11, 0.03), (0.095, 0.045)], 'MetalDark', 10, eixo='z')
    p.torno([(0.072, 0.04), (0.072, 0.1), (0.055, 0.14), (0.02, 0.155)], cor if acesa else 'CharMouth', 8, eixo='z', em='g' if acesa else 'k')
    for k in range(2):
        g = math.pi * k / 2 + math.pi / 4
        c, s = math.cos(g), math.sin(g)
        p.cano([(c * 0.092, s * 0.092, 0.04), (c * 0.09, s * 0.09, 0.11), (c * 0.05, s * 0.05, 0.17 + k * 0.004), (-c * 0.05, -s * 0.05, 0.17 + k * 0.004), (-c * 0.09, -s * 0.09, 0.11), (-c * 0.092, -s * 0.092, 0.04)], 0.006, 'MetalLight', 4)
    p.cano([(math.cos(math.tau * k / 10) * 0.09, math.sin(math.tau * k / 10) * 0.09, 0.098) for k in range(10)], 0.006, 'MetalLight', 4, fechado=True)
    if eletroduto > 0:
        p.cano([(0, 0.1, 0.022), (0, eletroduto, 0.022)], 0.012, 'MetalPlateDark', 6)
        for t in (0.35, 0.8): p.bloco(-0.028, eletroduto * t - 0.012, 0, 0.028, eletroduto * t + 0.012, 0.037, 'MetalDark')
    if acesa: p.luz(0, 0, 0.35, cor, alcance, forca, pisca, vel)


def desenha_seta(p, c, r, lado, cor, em='k'):
    g = {'esq': 0, 'cima': 90, 'dir': 180, 'baixo': -90}[lado]
    a, b = math.cos(math.radians(g)), math.sin(math.radians(g))
    for pol in (((-1, -0.24), (0.1, -0.24), (0.1, 0.24), (-1, 0.24)), ((0.1, -0.72), (1, 0), (0.1, 0.72))): p.face([(c[0] + (x * a - y * b) * r, c[1] + (x * b + y * a) * r, c[2]) for x, y in pol], cor, em)


simbolos = ('trevo', 'raio', 'cruz', 'atencao', 'mascara', 'escada', 'chuveiro')


def simbolo_placa(p, tipo, c, r, cor, em='k'):
    x, y, z = c
    if tipo == 'trevo': p.trevo(c, r, cor, em)
    elif tipo == 'raio':
        for q in (((0.15, -1), (0.55, 0.2), (-0.12, 0.2)), ((-0.55, -0.1), (0.15, -0.1), (0.4, 1), (-0.1, 1))): p.face([(x + u * r, y + v * r, z) for u, v in q], cor, em)
    elif tipo == 'cruz':
        p.face([(x + u * r, y + v * r, z) for u, v in ((-0.3, -0.9), (0.3, -0.9), (0.3, 0.9), (-0.3, 0.9))], cor, em)
        for s in (-1, 1): p.face([(x + u * r, y + v * r, z) for u, v in (((0.3, -0.3), (0.9, -0.3), (0.9, 0.3), (0.3, 0.3)) if s > 0 else ((-0.9, -0.3), (-0.3, -0.3), (-0.3, 0.3), (-0.9, 0.3)))], cor, em)
    elif tipo == 'atencao':
        p.face([(x + u * r, y + v * r, z) for u, v in ((-0.12, -0.25), (0.12, -0.25), (0.18, 0.9), (-0.18, 0.9))], cor, em)
        p.disco((x, y - 0.65 * r, z), r * 0.2, cor, 8, em)
    elif tipo == 'mascara':
        p.face([(x + u * r, y + v * r, z) for u, v in ((-0.4, -0.55), (0.4, -0.55), (0.75, 0.1), (0.7, 0.7), (0.3, 1), (-0.3, 1), (-0.7, 0.7), (-0.75, 0.1))], cor, em)
        for s in (-1, 1): p.disco((x + s * 0.34 * r, y + 0.35 * r, z + 0.0065), r * 0.24, 'Hazard', 8, em)
        p.disco((x, y - 0.35 * r, z + 0.0065), r * 0.25, 'Hazard', 8, em)
    elif tipo == 'escada':
        for k in range(4): p.face([(x + u * r, y + v * r, z) for u, v in ((0.9 - k * 0.45, -0.9), (0.9 - k * 0.45, -0.45 + k * 0.45), (0.45 - k * 0.45, -0.45 + k * 0.45), (0.45 - k * 0.45, -0.9))][::-1], cor, em)
    elif tipo == 'chuveiro':
        p.face([(x + u * r, y + v * r, z) for u, v in ((-0.5, 0.3), (0.5, 0.3), (0.25, 0.8), (-0.25, 0.8))], cor, em)
        for k in range(3): p.face([(x + (k - 1) * 0.35 * r + u * r, y + v * r, z) for u, v in ((-0.06, -0.8), (0.06, -0.8), (0.06, 0.1), (-0.06, 0.1))], cor, em)


@peca
def placa(p, rng, texto='SAÍDA', cor='ClothNavy', letra='EyeWhite', h=0.12, seta=None, simbolo=None, montagem='parede', luminosa=False, borda=None, w=None, haste=0.35):
    em = 'g' if luminosa else 'k'
    linhas = texto.split('\n') if texto else []
    setas = (seta,) * len(linhas) if isinstance(seta, str) or seta is None else seta
    larg = [letras(t, 0.012)[2] * h / 0.7 for t in linhas]
    ladoSeta = h * 1.9 if any(setas) else 0
    ladoSimbolo = (h * 1.7 * max(1, len(linhas)) + h * 0.4) if simbolo else 0
    conteudo = max(larg or [0])
    total = w or conteudo + ladoSeta + ladoSimbolo + h * 1.3
    alto = max(h * 1.75 * max(1, len(linhas)) + h * 0.35, ladoSimbolo)
    fundo = {'parede': 0.0, 'teto': -0.0175, 'poste': 0.03}[montagem]
    centro = {'parede': 0.0, 'teto': -haste - alto / 2, 'poste': 1.75}[montagem]
    grosso = 0.07 if luminosa else 0.022 if montagem != 'teto' else 0.035
    if luminosa and montagem == 'teto': fundo = -0.035
    if montagem == 'teto' or luminosa: p.caixa((0, centro, fundo + grosso / 2), (total, alto, grosso), 'MetalDark' if luminosa else (borda or letra), 0.006)
    else:
        p.bloco(-total / 2, centro - alto / 2, fundo + grosso * 0.45, total / 2, centro + alto / 2, fundo + grosso, borda or letra)
        p.bloco(-total / 2, centro - alto / 2, fundo, total / 2, centro + alto / 2, fundo + grosso * 0.45, 'SteelGrayLight')
    for f in ((1, -1) if montagem == 'teto' else (1,)):
        with p.frame(0, centro, fundo + grosso / 2, 0 if f > 0 else 180):
            z = grosso / 2
            m = 0.014 if h < 0.2 else 0.022
            p.bloco(-total / 2 + m, -alto / 2 + m, z - 0.003, total / 2 - m, alto / 2 - m, z + 0.006, cor, em=em)
            z += 0.0115
            esquerda = total / 2 - h * 0.65
            if simbolo:
                r = min(alto * 0.36, ladoSimbolo * 0.42)
                simbolo_placa(p, simbolo, (esquerda - r, 0, z), r, letra, em)
                esquerda -= ladoSimbolo
            for i, t in enumerate(linhas):
                y = ((len(linhas) - 1) / 2 - i) * h * 1.75
                s = setas[i]
                x0, x1 = esquerda, -total / 2 + h * 0.65
                if s:
                    if s == 'dir':
                        desenha_seta(p, (x1 + h * 0.6, y, z), h * 0.6, s, letra, em)
                        x1 += ladoSeta
                    else:
                        desenha_seta(p, (x0 - h * 0.6, y, z), h * 0.6, s, letra, em)
                        x0 -= ladoSeta
                if len(linhas) > 1 or s or simbolo: p.texto(t, (x0 - min(larg[i], x0 - x1) / 2, y, z), h, letra, em, x0 - x1)
                else: p.texto(t, (0, y, z), h, letra, em, total - h * 0.8)
    if montagem == 'teto':
        for s in (-1, 1): p.cano([(s * total * 0.36, centro + alto / 2 - 0.004, fundo + grosso / 2), (s * total * 0.36, 0, fundo + grosso / 2)], 0.006, 'MetalDark', 5)
    if montagem == 'poste':
        p.bloco(-0.03, 0, -0.03, 0.03, centro + alto / 2 - 0.04, 0.0302, 'MetalPlateDark', 0.005)
        p.solido(-0.05, 0, -0.05, 0.05, centro, 0.05)
    if montagem == 'parede':
        for sx in (-1, 1):
            for sy in (-1, 1): p.torno([(0.006, grosso - 0.012), (0.004, grosso + 0.013)], 'MetalLight', 5, (sx * (total / 2 - 0.028), centro + sy * (alto / 2 - 0.028), 0), 'z') if alto > 0.2 and not luminosa else None
    if luminosa: p.luz(0, centro, fundo + 0.4, cor, 3.0, 0.7, 0.1)


def batente(p, w, h, parede, cor, e=0.07, vista=0.065):
    z = parede / 2
    for s in (-1, 1):
        a, b = sorted((s * w / 2, s * (w / 2 - e)))
        p.bloco(a, 0, -z, b, h, z, cor)
        for f in (-1, 1):
            a, b = sorted((s * (w / 2 - e - 0.012), s * (w / 2 + vista)))
            c, d = sorted((f * z, f * (z + 0.028)))
            p.bloco(a, 0, c, b, h + vista, d, cor, 0.006)
    p.bloco(-w / 2 + e, h - e, -z, w / 2 - e, h, z, cor)
    for f in (-1, 1):
        c, d = sorted((f * z, f * (z + 0.028)))
        p.bloco(-w / 2 + e + 0.012, h - e - 0.012, c, w / 2 - e - 0.012, h + vista, d, cor)


def folha_porta(p, larg, alto, cor, lado, visor='redondo', chapa=True, barra=True, macaneta=True, colide=True, t=0.045, texto=''):
    x = lambda u: -lado * u
    bl = lambda u0, v0, z0, u1, v1, z1, c, ch=0.0, em='k': p.bloco(min(x(u0), x(u1)), v0, z0, max(x(u0), x(u1)), v1, z1, c, ch, em)
    escura = tom(cor)
    m, r = larg * 0.5, 0.13
    cy = alto - 0.56
    if visor == 'redondo':
        furo = [(m + math.cos(math.tau * (k + 0.5) / 10) * r, cy + math.sin(math.tau * (k + 0.5) / 10) * r) for k in range(10)]
    elif visor == 'faixa': furo = [(larg * 0.62, cy - 0.35), (larg * 0.86, cy - 0.35), (larg * 0.86, cy + 0.3), (larg * 0.62, cy + 0.3)]
    else: furo = None
    if furo:
        q0, q1 = min(q[0] for q in furo), max(q[0] for q in furo)
        v0, v1 = min(q[1] for q in furo), max(q[1] for q in furo)
        bl(0, 0, -t, q0 - 0.02, alto, 0, cor)
        bl(q1 + 0.02, 0, -t, larg, alto, 0, cor)
        bl(q0 - 0.02, 0, -t, q1 + 0.02, v0 - 0.02, 0, cor)
        bl(q0 - 0.02, v1 + 0.02, -t, q1 + 0.02, alto, 0, cor)
        n = len(furo)
        if visor == 'redondo': borda = [(q0 - 0.021, v0 - 0.021), (q1 + 0.021, v0 - 0.021), (q1 + 0.021, v1 + 0.021), (q0 - 0.021, v1 + 0.021)]
        aro = [[(x(m + (u - m) * f if visor == 'redondo' else u + (0.028 if u > larg * 0.7 else -0.028) * (f > 1)), (cy + (v - cy) * f) if visor == 'redondo' else v + (0.028 if v > cy else -0.028) * (f > 1), z) for u, v in furo] for f, z in ((1.45, -t - 0.008), (1.45, 0.008), (1.0, 0.012), (1.0, -t - 0.012))]
        p.laco(aro, 'MetalLight')
        bl(q0 + 0.001, v0 + 0.001, -t / 2 - 0.003, q1 - 0.001, v1 - 0.001, -t / 2 + 0.003, 'Glass', em='v')
    else: bl(0, 0, -t, larg, alto, 0, cor, 0.004)
    for f in (0, 1):
        z0, z1 = (-0.002, 0.0065) if f == 0 else (-t - 0.0065, -t + 0.002)
        if chapa: bl(0.03, 0.02, z0, larg - 0.03, 0.26, z1, 'MetalLight')
        s = 1 if f == 0 else -1
        base = 0 if f == 0 else -t
        if barra:
            p.cano([(x(0.07), 1.0, base + s * 0.05), (x(larg - 0.06), 1.0, base + s * 0.05)], 0.014, 'MetalLight', 6)
            for u in (0.09, larg - 0.08): bl(u - 0.025, 0.97, min(base, base + s * 0.05), u + 0.025, 1.03, max(base, base + s * 0.05), 'MetalDark')
        elif macaneta:
            bl(larg - 0.1, 0.96, min(base, base + s * 0.01), larg - 0.055, 1.12, max(base, base + s * 0.01), 'MetalDark')
            p.cano([(x(larg - 0.078), 1.05, base + s * 0.004), (x(larg - 0.078), 1.05, base + s * 0.05), (x(larg - 0.19), 1.05, base + s * 0.05)], 0.009, 'MetalLight', 5)
    if texto: p.texto(texto, (x(larg * 0.31 if visor == 'faixa' else m), alto - (0.98 if visor == 'redondo' else 0.42), 0.0065), 0.06, 'Black' if cor in ('LabWhite', 'PlasterCream', 'MechaYellow', 'PlasterMint', 'SteelGrayLight') else 'EyeWhite', largura=larg * (0.46 if visor == 'faixa' else 0.8))
    for y in (0.22, alto / 2, alto - 0.22): p.cano([(x(0.0), y - 0.05, 0.004), (x(0.0), y + 0.05, 0.004)], 0.011, 'MetalDark', 6)
    if colide: p.k.solid(p.m, [(x(u), v, z) for u in (0.04, larg) for v in (0, alto) for z in (-t, 0)])


@peca
def porta_dupla(p, rng, w=1.8, h=2.2, parede=0.22, abre=(92, 78), cor='LabTeal', moldura='SteelGrayLight', visor='redondo', barra=True, textos=('', ''), colide=True):
    e = 0.07
    batente(p, w, h, parede, moldura, e)
    larg = (w - e * 2) / 2 - 0.007
    for s, a, t in zip((-1, 1), abre, textos):
        with p.frame(s * (w / 2 - e - 0.004), 0.012, parede / 2 + 0.03, s * a): folha_porta(p, larg, h - e - 0.02, cor, s, visor, True, barra, True, colide, texto=t)


@peca
def porta(p, rng, w=1.0, h=2.15, parede=0.22, abre=88, lado=1, cor='SteelGrayLight', moldura='SteelGrayDark', visor=None, barra=False, texto='', chapa=False, colide=True):
    e = 0.06
    batente(p, w, h, parede, moldura, e)
    with p.frame(lado * (w / 2 - e - 0.004), 0.012, parede / 2 + 0.03, lado * abre): folha_porta(p, w - e * 2 - 0.01, h - e - 0.02, cor, lado, visor, chapa, barra, True, colide, texto=texto)


@peca
def escada_metal(p, rng, h=3.0, w=1.1, guarda=(True, True), cor='MetalPlateDark', degrau='MetalPlate', corrimao='MechaYellow', espelho=False):
    n = max(2, math.ceil(h / 0.19))
    sobe, passo = h / n, 0.27
    comp = n * passo
    incl = sobe / passo
    for s in (-1, 1):
        x0, x1 = sorted((s * w / 2, s * (w / 2 - 0.035)))
        p.prisma([(0.02, 0), (0.24, 0), (comp, h - 0.27), (comp, h), (comp - 0.04, h), (0.02, 0.1)], 'x', x0, x1, cor)
    for i in range(n):
        y, z = (i + 1) * sobe, i * passo
        p.bloco(-w / 2 + 0.035, y - 0.035, z + 0.004, w / 2 - 0.035, y, z + passo + (0.018 if i < n - 1 else 0), degrau)
        p.bloco(-w / 2 + 0.042, y - 0.042, z - 0.008, w / 2 - 0.042, y + 0.0045, z + 0.034, 'MechaYellow' if i % 2 == 0 or n < 8 else tom(degrau))
        if espelho and i: p.bloco(-w / 2 + 0.042, y - sobe, z + 0.012, w / 2 - 0.036, y - 0.04, z + 0.02, cor)
    for s, tem in zip((-1, 1), guarda):
        if not tem: continue
        x = s * (w / 2 - 0.0175)
        pe = [i for i in range(0, n, 4)]
        if pe[-1] != n - 1: pe = [round(k * (n - 1) / max(1, round((n - 1) / 4))) for k in range(max(1, round((n - 1) / 4)) + 1)]
        for i in pe: p.cano([(x, (i + 1) * sobe - 0.05, (i + 0.5) * passo), (x, (i + 1) * sobe + 0.93, (i + 0.5) * passo)], 0.018, corrimao, 6)
        a, b = Vector((x, sobe + 0.93, 0.5 * passo)), Vector((x, h + 0.93, comp - 0.5 * passo))
        p.cano([a + Vector((0, -0.16, -0.16)), a + Vector((0, -0.02, -0.12)), a, b, b + Vector((0, 0, 0.11))], 0.022, corrimao, 6, 0.05)
        m = Vector((0, -0.45, 0))
        p.cano([a + m, b + m], 0.013, corrimao, 6)
        p.casco([(x + q * 0.03, yy + t, zz) for q in (-1, 1) for yy, zz in ((sobe, 0.5 * passo), (h, comp - 0.5 * passo)) for t in (0, 0.95)])
    p.casco([(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -0.12), (h, comp - passo * 0.4), (h, comp), (max(-0.02, h - 0.5), comp), (-0.02, 0.5))])
    p.ponto('topo', 0, h, comp)


@trecho
def corrimao(p, rng, pontos, h=1.0, cor='MechaYellow', rodape=True, cada=1.3, fechado=False, colide=True, meia=2):
    pts = [Vector(q) for q in pontos]
    volta = pts + [pts[0]] if fechado else pts
    alto = Vector((0, h, 0))
    p.cano([q + alto for q in pts], 0.024, cor, 6, 0.0, (True, True), fechado=fechado)
    for k in range(1, meia): p.cano([q + alto * (k / meia) for q in pts], 0.015, cor, 5, fechado=fechado)
    feitos = []
    for a, b in zip(volta, volta[1:]):
        d = b - a
        n = max(1, math.ceil(math.hypot(d.x, d.z) / cada))
        for i in range(n + 1):
            q = a.lerp(b, i / n)
            if any((q - r).length < 0.05 for r in feitos): continue
            feitos.append(q)
            p.cano([q + Vector((0, 0.008, 0)), q + alto], 0.018, cor, 6)
            p.torno([(0.045, 0), (0.045, 0.01), (0.026, 0.016)], tom(cor), 6, q)
        lado = Vector((d.z, 0, -d.x)).normalized()
        if rodape: p.barra(a + Vector((0, 0.065, 0)), b + Vector((0, 0.065, 0)), 0.01, 0.11, tom(cor))
        if colide: p.casco([q + lado * 0.035 * s + Vector((0, y, 0)) for q in (a, b) for s in (-1, 1) for y in (0, h)])
