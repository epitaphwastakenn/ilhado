from ZM_ossos import *


def risco(p, pts, w, z, cor, em='k'):
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        d = math.hypot(x1 - x0, y1 - y0) or 1e-6
        a, b = -(y1 - y0) / d * w / 2, (x1 - x0) / d * w / 2
        q = [(x0 - a, y0 - b, z), (x1 - a, y1 - b, z), (x1 + a, y1 + b, z), (x0 + a, y0 + b, z)]
        p.face(q, cor, em)


def moldura(p, w, h, larg, z0, z1, cor, y=0.0):
    for s in (-1, 1): p.bloco(min(s * w / 2, s * (w / 2 - larg)), y - h / 2, z0, max(s * w / 2, s * (w / 2 - larg)), y + h / 2, z1, cor, 0.004)
    for s in (-1, 1): p.bloco(-w / 2 + larg, min(y + s * h / 2, y + s * (h / 2 - larg)), z0, w / 2 - larg, max(y + s * h / 2, y + s * (h / 2 - larg)), z1, cor)


@peca
def quadro_negro(p, rng, w=2.4, h=1.2, textos=None, conteudo='formulas', rodas=False, cor='PaintGreen', moldura_='WoodDark'):
    def quadro(verso=False):
        p.bloco(-w / 2 + 0.03, -h / 2 + 0.03, -0.0 if not verso else -0.012, w / 2 - 0.03, h / 2 - 0.03, 0.018, cor)
        moldura(p, w, h, 0.05, 0.0 if not verso else -0.018, 0.034, moldura_)
        p.bloco(-w * 0.32, -h / 2 - 0.012, 0.026, w * 0.32, -h / 2 + 0.004, 0.105, tom(moldura_))
        p.bloco(-w * 0.32, -h / 2 + 0.002, 0.095, w * 0.32, -h / 2 + 0.016, 0.105, tom(moldura_))
        for i, c in enumerate(('EyeWhite', 'HotSpark', 'EyeWhite')): p.barra((-0.3 + i * 0.12, -h / 2 + 0.0105, 0.05 + 0.01 * (i % 2)), (-0.24 + i * 0.12, -h / 2 + 0.0105, 0.056), 0.012, 0.013, c)
        p.bloco(0.2, -h / 2 + 0.003, 0.04, 0.33, -h / 2 + 0.035, 0.085, 'ClothNavy', 0.005)
        z, giz = 0.0245, 'EyeWhite'
        a, b = w / 2 - 0.14, h / 2 - 0.14
        if textos:
            alto = min(0.13, (h - 0.3) / (len(textos) * 1.7))
            for i, t in enumerate(textos): p.texto(t, (a - rng.uniform(0, 0.06), b - alto / 2 - i * alto * 1.7, z), alto, giz, largura=w - 0.3, alinha='esquerda')
        elif conteudo == 'formulas':
            p.texto('E = h . f - W', (a * 0.98 - 0.45, b - 0.06, z), 0.1, giz, largura=0.95)
            p.texto('t = 11 s', (a * 0.98 - 0.32, b - 0.27, z), 0.085, giz, largura=0.6)
            p.texto('3 > 14 ?', (a * 0.98 - 0.36, b - 0.46, z), 0.11, 'HotSpark', largura=0.7)
            risco(p, [(a - 0.02, b - 0.56), (a - 0.75, b - 0.545)], 0.012, z, 'HotSpark')
            x0, y0 = -a * 0.12, -b * 0.75
            risco(p, [(x0, b * 0.75), (x0, y0), (-a * 0.95, y0)], 0.012, z, giz)
            curva = [(x0 - 0.05 - i * (a * 0.76) / 9, y0 + 0.08 + b * 1.25 * math.exp(-((i - 5) / 1.7) ** 2) + 0.03 * math.sin(i)) for i in range(10)]
            risco(p, curva, 0.014, z, 'PlasterSky')
            risco(p, [(x0 - a * 0.42, y0 + 0.02), (x0 - a * 0.42, b * 0.6)], 0.007, z, 'HotSpark')
        elif conteudo == 'diagrama':
            for r, c in ((0.42, 'EyeWhite'), (0.28, 'PlasterSky'), (0.12, 'HotSpark')): risco(p, [(0.1 + math.cos(math.tau * i / 12) * r * h / 1.2, math.sin(math.tau * i / 12) * r * 0.9 * h / 1.2) for i in range(13)], 0.012, z, c)
            for k in range(4):
                t = math.tau * k / 4 + 0.5
                risco(p, [(0.1 + math.cos(t) * 0.44 * h / 1.2, math.sin(t) * 0.4 * h / 1.2), (0.1 + math.cos(t) * 0.62 * h / 1.2, math.sin(t) * 0.5 * h / 1.2)], 0.01, z, giz)
            p.texto('NÃO OLHAR', (-a * 0.68, b * 0.45, z), 0.09, 'HotSpark', largura=a * 0.6)
            p.texto('03:12', (-a * 0.68, b * 0.1, z), 0.12, giz, largura=a * 0.5)
            risco(p, [(a, -b * 0.6), (a * 0.62, -b * 0.62), (a * 0.62, b * 0.5), (a, b * 0.52)], 0.01, z, giz)
    if not rodas:
        quadro()
        return
    y = 1.35
    with p.frame(0, y, 0): quadro(True)
    for s in (-1, 1):
        x = s * (w / 2 + 0.017)
        p.bloco(x - 0.02, 0.1, -0.02, x + 0.02, y + h / 2 + 0.03, 0.02, 'MetalPlateDark')
        p.barra((x, 0.105, -0.32), (x, 0.105, 0.32), 0.045, 0.035, 'MetalPlateDark')
        p.barra((x, 0.34, 0.0), (x, 0.11, 0.24), 0.02, 0.02, 'MetalPlateDark')
        for z in (-0.29, 0.29): rodizio(p, x, z, 0.09, 30 * s, 0.032)
    p.bloco(-w / 2 - 0.01, 0.4, -0.012, w / 2 + 0.01, 0.44, 0.012, 'MetalPlateDark')
    p.solido(-w / 2 - 0.05, 0, -0.06, w / 2 + 0.05, y + h / 2, 0.08)


@peca
def quadro_avisos(p, rng, w=1.6, h=1.0, fios=False, titulo='AVISOS', n=9):
    p.bloco(-w / 2 + 0.03, -h / 2 + 0.03, 0, w / 2 - 0.03, h / 2 - 0.03, 0.016, 'KhakiDark')
    moldura(p, w, h, 0.045, 0.0, 0.03, 'WoodDark')
    topo = h / 2 - 0.07
    if titulo:
        p.bloco(-0.24, topo - 0.1, 0.014, 0.24, topo - 0.005, 0.022, 'ClothNavy')
        p.texto(titulo, (0, topo - 0.0525, 0.028), 0.055, 'EyeWhite', largura=0.42)
        topo -= 0.12
    colunas = max(2, round(w / 0.33))
    linhas = max(1, round((topo + h / 2 - 0.07) / 0.36))
    cw, ch = (w - 0.14) / colunas, (topo + h / 2 - 0.06) / linhas
    lugares = [(i, j) for i in range(colunas) for j in range(linhas)]
    rng.shuffle(lugares)
    pinos = []
    for q, (i, j) in enumerate(lugares[:n]):
        x, y = -w / 2 + 0.07 + (i + 0.5) * cw + rng.uniform(-0.02, 0.02), topo - (j + 0.5) * ch + rng.uniform(-0.015, 0.015)
        foto = q % 3 == 1
        pw, ph = (0.16, 0.13) if foto else (min(0.21, cw - 0.06), min(0.28, ch - 0.06))
        z = 0.022
        with p.frame(x, y, z, 0, 0, rng.uniform(-7, 7)):
            p.bloco(-pw / 2, -ph / 2, -0.008, pw / 2, ph / 2, 0.0, 'EyeWhite' if foto else ('Paper', 'Paper', 'HotSpark', 'PlasterSky')[q % 4])
            if foto:
                p.face([(-pw * 0.42, -ph * 0.3, 0.0055), (pw * 0.42, -ph * 0.3, 0.0055), (pw * 0.42, ph * 0.4, 0.0055), (-pw * 0.42, ph * 0.4, 0.0055)], ('PlasterSky', 'KhakiLight', 'WinterShade')[q % 3])
                p.face([(-pw * 0.42, -ph * 0.3, 0.0105), (pw * 0.42, -ph * 0.3, 0.0105), (pw * 0.2, ph * 0.02, 0.0105), (-pw * 0.15, -ph * 0.08, 0.0105)], 'PaintGreen')
            else:
                risco(p, [(pw * 0.36, ph * 0.3), (-pw * 0.2, ph * 0.3)], 0.016, 0.0055, 'HullRed' if q % 4 == 0 else 'MetalPlateDark')
                for k in range(4): risco(p, [(pw * 0.36, ph * (0.16 - k * 0.13)), (-pw * (0.36 - 0.2 * (k % 2)), ph * (0.16 - k * 0.13))], 0.008, 0.0055, 'MetalLight')
            p.torno([(0.0085, -0.002), (0.0075, 0.012)], ('HullRed', 'MechaYellow', 'ClothBlue')[q % 3], 6, (0, ph * 0.42, 0), 'z')
            v = p.m @ Vector((0, ph * 0.42, 0.012))
            pinos.append(v)
    if fios:
        for a, b in zip(pinos, pinos[1:]): p.barra(a, b, 0.004, 0.004, 'HullRed')


@peca
def arquivo_gaveta(p, rng, n=1, gavetas=4, cor='ClothKhaki', abertas=None, w=0.46, d=0.62):
    h, total = 0.08 + gavetas * 0.31, n * w
    p.bloco(-total / 2 + 0.015, 0, -d / 2 + 0.015, total / 2 - 0.015, 0.05, d / 2 - 0.04, 'MetalDark')
    p.solido(-total / 2, 0, -d / 2, total / 2, h, d / 2)
    for i in range(n):
        x0 = -total / 2 + i * w
        x1 = x0 + w
        p.bloco(x0 + 0.001, 0.05, -d / 2, x1 - 0.001, h, d / 2 - 0.02, cor, 0.006)
        abre = abertas[i % len(abertas)] if abertas is not None else rng.choice((None, None, rng.randrange(gavetas)))
        for g in range(gavetas):
            y0, y1 = 0.065 + g * 0.31, 0.065 + g * 0.31 + 0.295
            z, puxa = d / 2 - 0.02, rng.uniform(0.26, 0.4) if g == abre else 0.0
            f = z + puxa
            p.bloco(x0 + 0.014, y0, f - (0.004 if not puxa else 0.0), x1 - 0.014, y1, f + 0.018, tom(cor), 0.005)
            m = (x0 + x1) / 2
            p.bloco(m - 0.075, y1 - 0.095, f + 0.016, m + 0.075, y1 - 0.035, f + 0.0245, 'MetalLight')
            p.bloco(m - 0.06, y1 - 0.086, f + 0.0225, m + 0.06, y1 - 0.044, f + 0.031, 'Paper')
            p.prisma([(f + 0.014, y0 + 0.09), (f + 0.044, y0 + 0.1), (f + 0.044, y0 + 0.125), (f + 0.014, y0 + 0.135)], 'x', m - 0.07, m + 0.07, 'MetalLight')
            if puxa:
                for x in (x0 + 0.03, x1 - 0.038): p.bloco(x, y0 + 0.02, z - 0.03, x + 0.008, y1 - 0.08, f + 0.002, cor)
                p.bloco(x0 + 0.036, y0 + 0.02, z - 0.03, x1 - 0.036, y0 + 0.03, f + 0.002, cor)
                for k in range(int(puxa / 0.045)):
                    if rng.random() < 0.15: continue
                    q = z + 0.03 + k * 0.045
                    alto = y1 - 0.055 + rng.uniform(-0.02, 0.012)
                    p.barra((m, y0 + 0.03, q), (m, alto, q + rng.uniform(-0.006, 0.014)), x1 - x0 - 0.1, 0.012, ('KhakiLight', 'ClothKhaki', 'PlasterPeach')[k % 3])
                    p.bloco(m - 0.13 + 0.09 * (k % 3), alto - 0.012, q - 0.003, m - 0.07 + 0.09 * (k % 3), alto + 0.016, q + 0.004, 'Paper')
                p.ponto('gaveta%d' % i, m, y1 - 0.02, z + puxa * 0.5)
        if rng.random() < 0.45: pasta(p, (x0 + x1) / 2, h, -0.08, rng.uniform(-20, 20), n=rng.randrange(1, 4))
    p.ponto('topo', 0, h + 0.002, 0.12)


estratos = (('Sandstone', 'RedRock', 'PaleRock', 'BasaltLight', 'Clay', 'Basalt'), ('BasaltLight', 'Mud', 'Basalt', 'BasaltDark', 'SlateRock', 'Soot'), ('SlateRock', 'IceDark', 'Gravel', 'SlateDark', 'TundraRock', 'BasaltDark'))


@peca
def estante_amostras(p, rng, tipo='testemunhos', n=8, acesas=0, w=None, h=2.05, cor='MetalPlateDark', camada=1, liquido='ToxicLight', luz=True):
    if tipo == 'testemunhos':
        passo = 0.2
        w = w or n * passo + 0.16
        for s in (-1, 1):
            p.bloco(s * w / 2 - 0.03, 0.0, -0.17, s * w / 2 + 0.03, h, 0.17, cor, 0.006)
        p.bloco(-w / 2 + 0.03, 0, -0.17, w / 2 - 0.03, 0.16, 0.17, cor)
        p.bloco(-w / 2 + 0.03, h - 0.12, -0.17, w / 2 - 0.03, h - 0.01, 0.17, cor)
        p.bloco(-w / 2 + 0.03, 0.16, -0.17, w / 2 - 0.03, h - 0.12, -0.15, 'MechaGray')
        p.bloco(-w / 2 + 0.03, h * 0.52, 0.09, w / 2 - 0.03, h * 0.52 + 0.035, 0.11, cor)
        cores = estratos[camada % 3]
        for i in range(n):
            x = (n - 1) / 2 * passo - i * passo
            y0, y1 = 0.16, h - 0.12
            p.torno([(0.078, y0 - 0.002), (0.078, y0 + 0.035), (0.066, y0 + 0.035)], 'MetalLight', 8, (x, 0, 0))
            p.torno([(0.066, y1 - 0.035), (0.078, y1 - 0.035), (0.078, y1 + 0.002)], 'MetalLight', 8, (x, 0, 0))
            vazio = i >= n - acesas
            if not vazio:
                y, k, linhas, quais = y0 + 0.034, rng.randrange(6), [], []
                while y < y1 - 0.036:
                    passo_y = rng.uniform(0.12, 0.36)
                    r = rng.uniform(0.042, 0.048)
                    fim = min(y1 - 0.035, y + passo_y)
                    linhas += [(r, y), (r, fim)]
                    quais += [cores[k % 6], cores[(k + 1) % 6]]
                    k += 1 + rng.randrange(2)
                    y = fim
                p.torno(linhas, lambda a, s: quais[a], 8, (x, 0, 0))
            else:
                p.torno([(0.02, y0 + 0.034), (0.02, y1 - 0.034)], 'CoreBlue', 6, (x, 0, 0), em='g')
            p.torno([(0.062, y0 + 0.03), (0.062, y1 - 0.03)], 'Glass', 8, (x, 0, 0), em='v')
            p.bloco(x - 0.055, 0.06, 0.168, x + 0.055, 0.125, 0.1765, 'Paper')
            p.texto('%dm' % (412 - (n - 1 - i) * 13 if acesas else 40 + i * 24), (x, 0.0925, 0.1825), 0.032, 'Black', largura=0.09)
        if acesas and luz: p.luz((n - 1) / 2 * -passo + (acesas - 1) * passo / 2, h * 0.5, 0.5, 'CoreBlue', 4.5, 1.4, 0.12, 0.8)
        p.solido(-w / 2 - 0.03, 0, -0.17, w / 2 + 0.03, h, 0.17)
        return
    w = w or 1.4
    d = 0.42
    for s in (-1, 1): p.bloco(s * w / 2 - 0.02, 0, -d / 2, s * w / 2 + 0.02, h, d / 2, cor, 0.005)
    p.bloco(-w / 2 + 0.02, 0.06, -d / 2, w / 2 - 0.02, h - 0.02, -d / 2 + 0.014, 'MechaGray')
    ys = [0.08 + k * (h - 0.13) / 4 for k in range(5)]
    for k, y in enumerate(ys):
        p.bloco(-w / 2 + 0.02, y, -d / 2 + 0.014, w / 2 - 0.02, y + 0.026, d / 2 - 0.006, cor)
        if k == 4: continue
        x = -w / 2 + 0.13
        while x < w / 2 - 0.1:
            r = rng.uniform(0.07, 0.1)
            if rng.random() < 0.82:
                a, z = rng.uniform(0.2, 0.3), rng.uniform(-0.03, 0.05)
                b = y + 0.0255
                suco = rng.choice((liquido, liquido, 'HotSpark', 'LabTeal'))
                p.torno([(r * 0.96, b + 0.001), (r * 0.96, b + a * 0.78)], suco, 6, (x, 0, z), em='v', tampas=(False, True))
                p.torno([(r + 0.006, b), (r + 0.006, b + a)], 'Glass', 6, (x, 0, z), em='v', tampas=(False, False))
                p.torno([(r * 1.02, b + a - 0.004), (r * 1.02, b + a + 0.035)], 'ClothBlack', 6, (x, 0, z))
                c = rng.choice(('RotFlesh', 'RotSkin', 'Bone', 'FleaDark'))
                p.bola((x, b + a * 0.24, z), (r * 0.6, a * 0.24, r * 0.5), c, 0, treme=0.2, seed=rng.randrange(99))
                p.cano([(x, b + a * 0.4, z), (x + r * 0.3, b + a * 0.58, z + 0.01), (x + r * 0.05, b + a * 0.7, z)], [r * 0.24, r * 0.16, r * 0.05], c, 4)
                p.bloco(x - 0.035, b + a * 0.16, z + r, x + 0.035, b + a * 0.4, z + r + 0.0095, 'Paper')
            x += r * 2 + 0.05
        p.ponto('nivel%d' % k, 0, y + 0.028, d / 2 - 0.08)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def criatura_tanque(p, rng, y0, y1, r, cor='RotPale'):
    meio = (y0 + y1) / 2
    escura = 'RotSkinDark' if cor == 'RotPale' else tom(cor)
    with p.frame(0, meio + 0.08, 0, 0, 0, 0, 1.18):
        p.bola((0, 0.3, 0.02), (0.17, 0.21, 0.19), cor, 1)
        for s in (-1, 1):
            p.bola((s * 0.075, 0.29, 0.155), (0.045, 0.06, 0.03), 'Black', 0)
            p.cano([(s * 0.06, 0.0, 0.05), (s * 0.24, -0.04, 0.1), (s * 0.2, -0.24, 0.2), (s * 0.07, -0.16, 0.26)], [0.045, 0.034, 0.028, 0.014], cor, 6, 0.05)
            p.cano([(s * 0.07, -0.26, 0.02), (s * 0.17, -0.2, 0.22), (s * 0.12, -0.48, 0.12), (s * 0.05, -0.58, 0.2)], [0.06, 0.05, 0.034, 0.018], cor, 6, 0.06)
            for q in range(3): p.cano([(s * 0.07, -0.165, 0.255), (s * (0.05 - q * 0.02), -0.13 + q * 0.028, 0.31), (s * (0.03 - q * 0.02), -0.17 + q * 0.03, 0.34)], [0.013, 0.01, 0.004], cor, 4)
        p.cano([(0, 0.16, 0.0), (0, 0.03, -0.05), (0, -0.13, -0.07), (0, -0.28, -0.02)], [0.055, 0.12, 0.125, 0.085], cor, 8)
        for k in range(5): p.barra((0, 0.05 - k * 0.075, -0.15 + abs(k - 2) * 0.012), (0, 0.03 - k * 0.075, -0.2 + abs(k - 2) * 0.012), 0.02, 0.03, escura)
        p.cano([(0, -0.26, -0.06), (0.05, -0.46, -0.14), (-0.06, -0.62, -0.05), (0.0, -0.72, 0.08)], [0.05, 0.036, 0.022, 0.006], escura, 6)
        p.cano([(0, 0.42, -0.1), (0.08, 0.6, -0.12), (0.02, (y1 - meio - 0.06) / 1.18, 0)], 0.018, 'ClothBlack', 5)


@peca
def tanque_especime(p, rng, h=2.4, r=0.55, liquido='ToxicLight', especime='criatura', estado='cheio', aceso=True, cor='SteelGrayLight', numero='07'):
    y0, y1 = 0.42, h - 0.34
    p.torno([(r + 0.13, 0), (r + 0.13, 0.08), (r + 0.09, 0.12), (r + 0.09, 0.3), (r + 0.05, y0 - 0.04), (r + 0.05, y0 + 0.02), (r - 0.02, y0 + 0.02), (r - 0.02, y0 - 0.01)], lambda i, s: 'MetalDark' if i in (0, 1) else 'MetalPlateDark' if i >= 4 else cor, 16)
    p.torno([(r - 0.02, y1 + 0.01), (r - 0.02, y1 - 0.02), (r + 0.05, y1 - 0.02), (r + 0.05, y1 + 0.05), (r + 0.08, y1 + 0.09), (r + 0.08, h - 0.08), (r * 0.7, h)], lambda i, s: 'MetalPlateDark' if i < 4 else cor, 16)
    for k in range(4):
        a = math.tau * (k + 0.5) / 4
        p.cano([(math.sin(a) * (r + 0.03), y0, math.cos(a) * (r + 0.03)), (math.sin(a) * (r + 0.03), y1, math.cos(a) * (r + 0.03))], 0.022, 'MetalPlateDark', 6)
    em = 'g' if aceso else 'k'
    p.torno([(r - 0.03, y0 - 0.014), (r - 0.03, y0 + 0.004), (r - 0.09, y0 + 0.004), (r - 0.09, y0 - 0.005)], 'LichGlow' if aceso else 'MetalLight', 14, em=em)
    with p.frame(0, 0.2, r + 0.085):
        p.bloco(-0.17, -0.075, -0.03, 0.17, 0.085, 0.03, 'MetalDark', 0.008)
        p.bloco(-0.145, -0.02, 0.028, 0.0, 0.06, 0.0355, 'TrinitDark')
        if aceso:
            for k in range(3): p.bloco(-0.13, 0.035 - k * 0.02, 0.034, -0.03 - 0.02 * k, 0.043 - k * 0.02, 0.0415, 'ToxicGlow', em='g')
        for k in range(3): p.torno([(0.013, 0.028), (0.011, 0.042)], ('HullRed', 'MechaYellow', 'PaintGreen')[k], 6, (0.05 + k * 0.042, 0.02, 0), 'z')
    p.bloco(-0.1, y1 + 0.115, r + 0.06, 0.1, y1 + 0.215, r + 0.0855, 'Paper')
    p.texto(numero, (0, y1 + 0.165, r + 0.092), 0.06, 'Black', largura=0.16)
    for s in (-1, 1):
        p.cano([(s * 0.2, h - 0.03, -0.1), (s * 0.2, h + 0.1, -0.1), (s * 0.24, h + 0.12, -r - 0.12), (s * 0.24, 0.3, -r - 0.14), (s * 0.24, 0.2, -r - 0.02)], 0.032, ('Rubber', 'HullRed')[s > 0], 7, 0.08)
    if estado == 'cheio':
        for q in (0.045, 0.13, 0.23): p.torno([(r - q, y0 + 0.006), (r - q, y1 - 0.16)], liquido, 14, em='v')
        for k in range(5): p.bola((rng.uniform(-0.3, 0.3), rng.uniform(y0 + 0.2, y1 - 0.3), rng.uniform(-0.3, 0.3)), rng.uniform(0.012, 0.028), 'Glass', 0, em='v')
    if estado == 'quebrado':
        n = 14
        topo = [y0 + 0.12 + rng.random() * 0.5 for _ in range(n)]
        for s in range(n):
            a0, a1 = math.tau * (s + 0.5) / n, math.tau * (s + 1.5) / n
            q = lambda a, y: (math.cos(a) * r, y, math.sin(a) * r)
            pts = [q(a0, y0), q(a1, y0), q(a1, topo[(s + 1) % n]), q(a0, topo[s])]
            p.v.face(pts[::-1], 'Glass', False, True)
        for k in range(7):
            a, d = rng.uniform(-0.9, 0.9), rng.uniform(0.8, 1.5)
            with p.frame(math.sin(a) * d, 0.0045, math.cos(a) * d, rng.random() * 360): p.v.face([(-0.09, 0, -0.05), (-0.03, 0, 0.1), (0.1, 0, 0.02)], 'Glass', False, True)
        p.soltos = True
    else:
        p.torno([(r, y0), (r, y1)], 'Glass', 16, em='v', tampas=(False, False))
        if especime == 'criatura': criatura_tanque(p, rng, y0, y1, r)
    if aceso: p.luz(0, (y0 + y1) / 2, r + 0.45, 'LichGlow' if liquido != 'CoreBlue' else 'CoreBlue', 4.5, 1.5, 0.15, 0.7)
    p.casco([(math.cos(math.tau * s / 8) * (r + 0.1), y, math.sin(math.tau * s / 8) * (r + 0.1)) for s in range(8) for y in (0, h)])


@peca
def cilindro_gas(p, rng, n=1, cores=('PaintGreen', 'ClothBlue', 'HullRed'), suporte=True, carrinho=False, deitado=False, h=1.3):
    r, passo = 0.115, 0.27
    for i in range(n):
        x = (i - (n - 1) / 2) * passo
        c = cores[i % len(cores)] if not isinstance(cores, str) else cores
        with p.frame(x, 0.13 if carrinho else 0, 0):
            p.torno([(r - 0.01, 0), (r, 0.02), (r, h - 0.14), (r * 0.82, h - 0.05), (r * 0.38, h), (r * 0.38, h + 0.02)], lambda q, s: 'WinterShade' if q in (2, 3) else c, 12)
            p.torno([(0.026, h + 0.018), (0.026, h + 0.05), (0.018, h + 0.055), (0.018, h + 0.1)], 'Brass', 6)
            p.cano([(0, h + 0.06, 0), (0, h + 0.06, 0.065)], 0.014, 'Brass', 6)
            p.torno([(0.036, h + 0.098), (0.036, h + 0.116)], 'ClothBlack', 8)
            if n == 1 or i % 2 == 0:
                p.torno([(0.032, 0.062), (0.032, 0.085)], 'MetalLight', 8, (0, h + 0.06, 0), 'z')
                p.disco((0, h + 0.06, 0.0905), 0.025, 'EyeWhite', 8)
            p.bloco(-0.05, h * 0.52, r - 0.02, 0.05, h * 0.62, r + 0.0075, 'Paper')
    w = n * passo
    if carrinho:
        p.bloco(-0.17, 0.1, -0.12, 0.17, 0.13, 0.15, 'MetalDark')
        for s in (-1, 1):
            p.cano([(s * 0.15, 0.115, -0.13), (s * 0.15, 1.15, -0.16), (s * 0.12, 1.3, -0.27)], 0.016, 'HullRed', 6)
            roda(p, (s * 0.21, 0.13, -0.12), 0.13, 0.05)
        p.cano([(-0.225, 0.13, -0.12), (0.225, 0.13, -0.12)], 0.012, 'MetalLight', 6)
        p.cano([(-0.12, 1.3, -0.27), (0.12, 1.3, -0.27)], 0.016, 'ClothBlack', 6)
        for y in (0.45, 0.95): p.cano([(-0.15, y, -0.14 + 0.0), (-0.135, y, 0.05), (-0.06, y, 0.125), (0.06, y, 0.125), (0.135, y, 0.05), (0.15, y, -0.14)], 0.009, 'MetalLight', 4)
        p.solido(-0.24, 0, -0.27, 0.24, 1.4, 0.15)
    elif suporte and not deitado:
        for y in (0.42, 0.98):
            p.bloco(-w / 2 - 0.03, y - 0.03, -r - 0.045, w / 2 + 0.03, y + 0.03, -r + 0.008, 'MetalPlateDark')
            for s in (-1, 1): p.bloco(s * (w / 2 + 0.012) - 0.018, y - 0.03, -r - 0.004, s * (w / 2 + 0.012) + 0.018, y + 0.03, r * 0.6, 'MetalPlateDark')
            p.cano([(-w / 2 - 0.012, y, r * 0.55), (-w / 2 + 0.05, y - 0.012, r + 0.012), (w / 2 - 0.05, y - 0.012, r + 0.012), (w / 2 + 0.012, y, r * 0.55)], 0.009, 'MetalLight', 4)
    if not carrinho: p.solido(-w / 2, 0, -r - 0.04, w / 2, h + 0.06, r + 0.02)
    if deitado: p.tomba(0, 90, 0)


def torneira(p, x, y, z, cor='MetalLight'):
    p.torno([(0.024, y), (0.024, y + 0.02), (0.014, y + 0.03)], cor, 8, (x, 0, z))
    p.cano([(x, y + 0.02, z), (x, y + 0.13, z), (x, y + 0.15, z + 0.08), (x, y + 0.11, z + 0.12)], 0.012, cor, 6)
    for s in (-1, 1):
        p.torno([(0.013, y - 0.002), (0.013, y + 0.035)], cor, 6, (x + s * 0.075, 0, z))
        p.barra((x + s * 0.052, y + 0.038, z), (x + s * 0.108, y + 0.038, z), 0.013, 0.012, cor)


@peca
def pia(p, rng, w=0.56, d=0.44, espelho=True, cor='EyeWhite', quebrado=False, suja=False):
    y = 0.84
    h = lambda f, yy: [(sx * a * f, yy, zz) for sx, a, zz in ((-1, w / 2, 0.012), (1, w / 2, 0.012), (1, w / 2, d * 0.62), (1, w / 2 - 0.07, d), (-1, w / 2 - 0.07, d), (-1, w / 2, d * 0.62))]
    enc = lambda f, yy: [(x * f, yy, 0.012 + (z - 0.012) * f) for x, _, z in h(1, 0)]
    c = d * 0.53
    den = lambda f, yy: [(sx * (w / 2 - 0.055) * f, yy, c + zz * f) for sx, zz in ((-0.7, -0.15), (0.7, -0.15), (1, -0.05), (1, 0.09), (0.6, 0.17), (-0.6, 0.17), (-1, 0.09), (-1, -0.05))]
    p.aneis([enc(0.72, y - 0.18), enc(0.94, y - 0.07), enc(1, y - 0.035), enc(1, y)], cor)
    p.aneis([den(1.09, y - 0.003), den(1.09, y + 0.0125), den(1.0, y + 0.0125), den(0.82, y - 0.0)], cor, (True, False))
    p.face(list(reversed([(x, y + 0.0065, z) for x, _, z in den(0.86, 0)])), 'WinterShade' if not suja else 'Ichor')
    p.disco_chao((0, y + 0.0125, c), 0.022, 'MetalDark', 8)
    torneira(p, 0, y, 0.06)
    p.cano([(0, y - 0.17, c * 0.8), (0, y - 0.32, c * 0.8), (0, y - 0.38, c * 0.5), (0, y - 0.32, 0.1), (0, y - 0.32, 0.0)], 0.02, 'MetalLight', 7, 0.04)
    p.torno([(0.036, 0.0), (0.036, 0.012)], 'MetalLight', 8, (0, y - 0.32, 0), 'z')
    if espelho:
        p.bloco(-w / 2 + 0.02, 1.25, 0, w / 2 - 0.02, 1.85, 0.016, 'MetalLight', 0.004)
        p.bloco(-w / 2 + 0.035, 1.265, 0.01, w / 2 - 0.035, 1.835, 0.0225, 'WinterShade')
        if quebrado:
            for a, b in (((0.02, 1.6), (0.17, 1.82)), ((0.02, 1.6), (-0.2, 1.7)), ((0.02, 1.6), (-0.08, 1.28)), ((0.02, 1.6), (0.2, 1.4)), ((0.1, 1.72), (0.2, 1.62))): risco(p, [a, b], 0.006, 0.0285, 'MetalPlateDark')
        else: p.face([(0.03, 1.3, 0.0285), (0.1, 1.3, 0.0285), (-0.07, 1.8, 0.0285), (-0.14, 1.8, 0.0285)], 'EyeWhite')
        p.bloco(-w / 2 + 0.05, 1.17, 0, w / 2 - 0.05, 1.185, 0.11, 'Glass')
    p.solido(-w / 2, y - 0.18, 0, w / 2, y, d)


@peca
def vaso(p, rng, tampa='aberta', cor='EyeWhite', caixa=True, sujo=False):
    oval = lambda y, rx, rz, cz: [(math.cos(math.tau * (s + 0.5) / 12) * rx, y, cz + math.sin(math.tau * (s + 0.5) / 12) * rz) for s in range(12)]
    p.aneis([oval(0, 0.115, 0.17, 0.02), oval(0.05, 0.1, 0.15, 0.02), oval(0.2, 0.11, 0.15, 0.03), oval(0.33, 0.175, 0.22, 0.07), oval(0.385, 0.19, 0.24, 0.08), oval(0.385, 0.135, 0.18, 0.09), oval(0.3, 0.11, 0.15, 0.085), oval(0.24, 0.05, 0.07, 0.06)], lambda i, s: cor if i < 6 else ('WinterShade' if not sujo else 'Ichor'), liso=True)
    p.laco([oval(0.38, 0.198, 0.248, 0.08), oval(0.402, 0.198, 0.248, 0.08), oval(0.402, 0.128, 0.172, 0.09), oval(0.38, 0.128, 0.172, 0.09)], 'WinterShade')
    if tampa == 'fechada': p.aneis([oval(0.401, 0.2, 0.25, 0.08), oval(0.425, 0.195, 0.245, 0.08)], cor)
    else:
        with p.frame(0, 0.405, -0.165, 0, -80): p.aneis([[(x, y, z + 0.245) for x, y, z in oval(yy, 0.19, 0.235, 0.0)] for yy in (0.004, 0.024)], cor)
    for s in (-1, 1): p.cano([(s * 0.07 - 0.025, 0.406, -0.165), (s * 0.07 + 0.025, 0.406, -0.165)], 0.013, 'MetalLight', 6)
    if caixa:
        p.caixa((0, 0.24, -0.2), (0.2, 0.34, 0.16), cor, 0.02)
        p.caixa((0, 0.56, -0.265), (0.4, 0.34, 0.16), cor, 0.022)
        p.caixa((0, 0.742, -0.265), (0.42, 0.03, 0.18), cor, 0.01)
        p.torno([(0.026, 0.755), (0.024, 0.767)], 'MetalLight', 8, (0, 0, -0.265))
        p.cano([(0.17, 0.46, -0.27), (0.23, 0.44, -0.3), (0.23, 0.2, -0.33), (0.23, 0.2, -0.345)], 0.01, 'MetalLight', 5)
    p.solido(-0.2, 0, -0.345, 0.2, 0.4, 0.32)


@peca
def chuveiro(p, rng, cor='MetalLight', ralo=True, altura=2.15):
    y = altura
    p.cano([(0, 1.05, 0.03), (0, y, 0.03), (0, y + 0.06, 0.12), (0, y, 0.3)], 0.014, cor, 6, 0.05)
    p.torno([(0.02, 0.03), (0.032, 0.0), (0.095, -0.045), (0.095, -0.06), (0.085, -0.062)], cor, 12, (0, y, 0.305))
    for k in range(7):
        a = math.tau * k / 6
        d = 0.0 if k == 6 else 0.055
        p.torno([(0.008, -0.068), (0.008, -0.058)], 'MetalDark', 5, (math.cos(a) * d, y, 0.305 + math.sin(a) * d))
    for yy in (1.35, 1.85): p.bloco(-0.025, yy - 0.015, 0, 0.025, yy + 0.015, 0.045, 'MetalPlateDark')
    for s, c in ((-1, 'ClothBlue'), (1, 'HullRed')):
        p.torno([(0.032, 0), (0.032, 0.012), (0.018, 0.018), (0.018, 0.05)], cor, 8, (s * 0.11, 1.05, 0), 'z')
        for g in (0, 90):
            a = math.radians(g + 20 * s)
            p.barra((s * 0.11 - math.cos(a) * 0.038, 1.05 - math.sin(a) * 0.038, 0.054 + g * 0.00002), (s * 0.11 + math.cos(a) * 0.038, 1.05 + math.sin(a) * 0.038, 0.054 + g * 0.00002), 0.012, 0.014 + g * 0.00003, cor)
        p.disco((s * 0.11, 1.05, 0.0685), 0.011, c, 6)
    p.cano([(-0.11, 1.05, 0.03), (0.11, 1.05, 0.03)], 0.012, cor, 6)
    p.bloco(0.18, 1.12, 0, 0.32, 1.135, 0.1, cor)
    p.bloco(0.2, 1.134, 0.025, 0.28, 1.16, 0.075, 'PlasterPeach', 0.008)
    if ralo:
        p.bloco(-0.09, 0, 0.27, 0.09, 0.007, 0.45, cor)
        for k in range(4): p.face([(-0.07, 0.013, 0.295 + k * 0.038), (-0.07, 0.013, 0.31 + k * 0.038), (0.07, 0.013, 0.31 + k * 0.038), (0.07, 0.013, 0.295 + k * 0.038)], 'Black')
        p.soltos = True


@peca
def divisoria(p, rng, comp=1.2, h=1.95, cor='LabTeal', porta_=None, w=0.95, trilho=True):
    p.bloco(-0.016, 0.16, 0.0, 0.016, h, comp - 0.045, cor, 0.004)
    p.bloco(-0.024, 0.1, comp - 0.045, 0.024, h + 0.02, comp, 'MetalLight', 0.004)
    p.cano([(0, 0.0, comp - 0.0225), (0, 0.11, comp - 0.0225)], 0.016, 'MetalLight', 6)
    p.torno([(0.035, 0), (0.035, 0.01)], 'MetalDark', 8, (0, 0, comp - 0.0225))
    for y in (0.5, h - 0.3): p.bloco(-0.026, y - 0.04, 0, 0.026, y + 0.04, 0.035, 'MetalLight')
    if trilho: p.bloco(-0.03, h - 0.006, 0.0, 0.03, h + 0.034, comp + 0.006, 'MetalLight')
    p.solido(-0.03, 0, 0, 0.03, h, comp)
    if porta_ is not None:
        with p.frame(0.024, 0, comp - 0.022, -porta_):
            p.bloco(0.012, 0.18, -0.014, w - 0.08, h - 0.05, 0.014, cor, 0.004)
            p.bloco(w - 0.17, 0.98, 0.012, w - 0.1, 1.04, 0.03, 'MetalLight', 0.004)
            for y in (0.4, h - 0.35): p.cano([(0.0, y - 0.04, 0), (0.0, y + 0.04, 0)], 0.017, 'MetalLight', 6)


@peca
def banco_vestiario(p, rng, w=1.6, cor='WoodLight', cabideiro=False, coisas=True):
    for i in range(3): p.bloco(-w / 2, 0.42, -0.17 + i * 0.117, w / 2, 0.45, -0.065 + i * 0.117, cor, 0.006)
    n = max(2, round(w / 1.1) + 1)
    for i in range(n):
        x = -w / 2 + 0.15 + i * (w - 0.3) / (n - 1)
        p.cano([(x, 0.008, -0.17), (x, 0.4, -0.13), (x, 0.4, 0.13), (x, 0.008, 0.17)], 0.0175, 'MetalPlateDark', 6, 0.03)
        for z in (-0.17, 0.17): p.torno([(0.025, 0), (0.023, 0.025)], 'Rubber', 6, (x, 0, z))
        p.bloco(x - 0.02, 0.405, -0.16, x + 0.02, 0.421, 0.16, 'MetalPlateDark')
    p.cano([(-w / 2 + 0.15, 0.14, 0), (w / 2 - 0.15, 0.14, 0)], 0.012, 'MetalPlateDark', 5)
    for i in range(n):
        x = -w / 2 + 0.15 + i * (w - 0.3) / (n - 1)
        p.cano([(x, 0.14, -0.158), (x, 0.14, 0.158)], 0.012, 'MetalPlateDark', 5)
    if cabideiro:
        for s in (-1, 1): p.bloco(s * (w / 2 - 0.1) - 0.02, 0.0, -0.23, s * (w / 2 - 0.1) + 0.02, 1.8, -0.19, 'MetalPlateDark')
        p.bloco(-w / 2 + 0.02, 1.6, -0.198, w / 2 - 0.02, 1.7, -0.165, cor)
        for i in range(int(w / 0.25)): p.cano([(-w / 2 + 0.16 + i * 0.25, 1.65, -0.18), (-w / 2 + 0.15 + i * 0.25, 1.64, -0.11), (-w / 2 + 0.15 + i * 0.25, 1.68, -0.1)], 0.008, 'MetalLight', 4)
    if coisas:
        x = rng.uniform(-w * 0.3, w * 0.1)
        for q in range(2): p.bloco(x - 0.14 + q * 0.01, 0.4495 + q * 0.04, -0.1, x + 0.12 - q * 0.01, 0.49 + q * 0.04, 0.1, ('EyeWhite', 'PlasterSky')[q], 0.01)
        x = min(x + 0.35, w / 2 - 0.5)
        bota(p, x, 0.02, 12, 'Rubber')
        bota(p, x + 0.13, 0.05, -14, 'Rubber')
    p.solido(-w / 2, 0, -0.18, w / 2, 0.45, 0.18)


def jaleco_no_gancho(p, x, y, seed=0, cor='LabWhite', comprido=1.0):
    p.bloco(x - 0.025, y - 0.03, 0, x + 0.025, y + 0.03, 0.012, 'MetalLight', 0.003)
    p.cano([(x, y, 0.01), (x, y - 0.01, 0.07), (x, y + 0.03, 0.085)], 0.0075, 'MetalLight', 5)
    with p.frame(x, y - 0.03, 0.088): casaco(p, cor, comprido, seed, 0.36, 0.14)


@peca
def cabide_parede(p, rng, n=5, passo=0.42, casacos=None, cor='LabWhite', tabua='WoodDark', altura=1.75):
    y = altura
    w = n * passo
    p.bloco(-w / 2, y - 0.05, 0, w / 2, y + 0.05, 0.022, tabua, 0.005)
    casacos = '1' * n if casacos is None else casacos
    for i in range(n):
        x = (i - (n - 1) / 2) * passo
        with p.frame(0, 0, 0.02):
            if casacos[i % len(casacos)] == '1': jaleco_no_gancho(p, x, y, rng.randrange(999), cor, rng.uniform(0.95, 1.05))
            else:
                p.bloco(x - 0.025, y - 0.03, 0, x + 0.025, y + 0.03, 0.012, 'MetalLight', 0.003)
                p.cano([(x, y, 0.01), (x, y - 0.01, 0.07), (x, y + 0.03, 0.085)], 0.0075, 'MetalLight', 5)


@peca
def mala(p, rng, cor='ClothRed', estado='deitada', couro='Leather', etiqueta=True):
    w, h, d = 0.68, 0.22, 0.46

    def casca(y0, y1, tampa=False):
        p.caixa((0, (y0 + y1) / 2, 0), (w, y1 - y0, d), cor, 0.035)
        for sx in (-1, 1):
            for sz in (-1, 1): p.caixa((sx * (w / 2 - 0.043), (y0 + y1) / 2 + 0.0005, sz * (d / 2 - 0.043)), (0.1, y1 - y0 - 0.001, 0.1), couro, 0.03)
    if estado == 'aberta':
        with p.frame(0, 0, 0):
            p.aneis([[(sx * (w / 2 - e), y, sz * (d / 2 - e)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, e in ((0, 0.02), (0.02, 0.0), (0.14, 0.0), (0.14, 0.018), (0.03, 0.022))], lambda i, s: cor if i < 3 else 'PlasterPeach')
            for i, (x, z, a, b, c) in enumerate(((-0.17, 0.06, 0.26, 0.2, 'ClothBlue'), (0.12, -0.07, 0.3, 0.22, 'EyeWhite'), (0.16, 0.12, 0.22, 0.14, 'ClothKhaki'), (-0.18, -0.13, 0.22, 0.12, 'ClothRed'))): p.caixa((x, 0.072 + 0.015 * (i % 2), z), (a, 0.1 + 0.03 * (i % 2), b), c, 0.022, (rng.uniform(-10, 10), 0, 0))
            with p.frame(0, 0.14, -d / 2 + 0.004, 0, -102):
                p.aneis([[(sx * (w / 2 - e), y, 0.004 + (sz + 1) / 2 * d * 0.98 + (e if sz < 0 else -e)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))][::1] for y, e in ((0.09, 0.02), (0.075, 0.0), (0.0, 0.0), (0.0, 0.018), (0.06, 0.022))], lambda i, s: cor if i < 3 else 'PlasterPeach')
            for s in (-1, 1): p.cano([(s * 0.2 - 0.03, 0.138, -d / 2 - 0.003), (s * 0.2 + 0.03, 0.138, -d / 2 - 0.003)], 0.01, 'Brass', 6)
        p.solido(-w / 2, 0, -d / 2, w / 2, 0.14, d / 2)
        return
    casca(0, h)
    for x in (-0.17, 0.17):
        p.bloco(x - 0.02, -0.0 + 0.001, -d / 2 - 0.007, x + 0.02, h + 0.007, d / 2 + 0.007, couro)
        p.bloco(x - 0.026, h * 0.5 - 0.02, d / 2 + 0.004, x + 0.026, h * 0.5 + 0.02, d / 2 + 0.016, 'Brass', 0.004)
    a, b, q = w / 2 + 0.003, d / 2 + 0.0035, 0.04
    p.prisma([(-a + q, -b), (a - q, -b), (a, -b + q), (a, b - q), (a - q, b), (-a + q, b), (-a, b - q), (-a, -b + q)], 'y', h * 0.5 - 0.006, h * 0.5 + 0.006, 'MetalDark')
    p.cano([(-0.09, h * 0.5, d / 2), (-0.085, h * 0.5, d / 2 + 0.05), (0.085, h * 0.5, d / 2 + 0.05), (0.09, h * 0.5, d / 2)], 0.012, couro, 6)
    if etiqueta: p.bloco(0.2, h - 0.004, 0.02, 0.3, h + 0.0065, 0.16, 'Paper')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    if estado == 'em_pe': p.tomba(0, -90, 0)


@peca
def cone(p, rng, caido=False, cor='JumpOrange', h=0.7):
    p.prisma([(sx * 0.19 if q else sx * 0.15, sz * 0.15 if q else sz * 0.19) for sx, sz, q in ((-1, -1, 0), (1, -1, 0), (1, -1, 1), (1, 1, 1), (1, 1, 0), (-1, 1, 0), (-1, 1, 1), (-1, -1, 1))], 'y', 0, 0.035, 'ClothBlack', encolhe=0.008)
    r = lambda t: 0.145 + (0.026 - 0.145) * t
    p.torno([(r(t), 0.034 + (h - 0.034) * t) for t in (0, 0.3, 0.5, 0.64, 0.8, 1.0)] + [(0.014, h), (0.012, h - 0.05)], lambda i, s: ('LabWhite' if i in (1, 3) else 'ClothBlack' if i > 5 else cor), 12)
    p.casco([(math.cos(math.tau * s / 6) * q, y, math.sin(math.tau * s / 6) * q) for s in range(6) for y, q in ((0, 0.18), (h, 0.03))])
    if caido: p.tomba(0, 0, 101.5)
