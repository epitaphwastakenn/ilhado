from PORTAS_porta import *

letras = random.Random(7)


def arredonda(w, h, r, n=4, cx=0.0, cz=0.0):
    pts = []
    for qx, qz, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        for i in range(n + 1):
            a = math.radians(a0 + 90 * i / n)
            pts.append((cx + qx * (w / 2 - r) + math.cos(a) * r, cz + qz * (h / 2 - r) + math.sin(a) * r))
    return pts


def deitado(k, pts, y0, y1, cor):
    a, b = [(x, y0, z) for x, z in pts], [(x, y1, z) for x, z in pts]
    k.rings([a, b], cor)


def tira(k, x0, x1, z0, z1, y0, y1, cor): k.box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (abs(x1 - x0), abs(y1 - y0), abs(z1 - z0)), cor)


def fita(k, pontos, largura, cor, y=0.004, grosso=0.003):
    pts = [Vector((x, 0, z)) for x, z in pontos]
    fila = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(0, i - 1)]).normalized()
        n = Vector((d.z, 0, -d.x)) * largura / 2
        lift = y + 0.0035 * math.sin(i * 0.9) ** 2
        fila.append([tuple(p - n + Vector((0, lift, 0))), tuple(p + n + Vector((0, lift, 0))), tuple(p + n + Vector((0, lift + grosso, 0))), tuple(p - n + Vector((0, lift + grosso, 0)))])
    k.rings(fila, cor)


def cartao(cor):
    pinta, brilha = tons[cor]
    k = Kit('cartao_' + cor)
    w, h = 0.104, 0.158
    laco = []
    for i in range(23):
        t = i / 22
        a = math.pi * (0.84 - 1.68 * t)
        laco.append((math.sin(a) * 0.046 * (1 + 0.14 * math.cos(a * 2)), 0.166 + math.cos(a) * 0.036))
    laco = [(0.004, 0.106)] + [(x, z) for x, z in laco[::-1]] + [(-0.004, 0.106)]
    fita(k, laco, 0.013, pinta, 0.002)
    k.tube((0, 0.0045, 0.128), (0, 0.0045, 0.1), 0.0065, None, 8, 'SteelGrayLight')
    tira(k, -0.013, 0.013, 0.082, 0.104, 0.002, 0.0105, 'SteelGrayLight')
    tira(k, -0.009, 0.009, 0.054, 0.086, 0.0085, 0.0115, 'CharCanvas')
    deitado(k, arredonda(w, h, 0.011, 4), 0.0, 0.006, 'LabWhite')
    deitado(k, arredonda(w - 0.006, 0.05, 0.008, 4, 0, h / 2 - 0.028), 0.005, 0.0075, pinta)
    deitado(k, arredonda(0.03, 0.009, 0.0042, 3, 0, 0.066), 0.0065, 0.0085, 'Black')
    simb = {'azul': [(math.cos(math.tau * i / 18) * 0.0125, math.sin(math.tau * i / 18) * 0.0125) for i in range(18)], 'amarelo': [(math.sin(math.tau * i / 3) * 0.0165, math.cos(math.tau * i / 3) * 0.0165 - 0.0035) for i in range(3)], 'vermelho': [(-0.0115, -0.0115), (0.0115, -0.0115), (0.0115, 0.0115), (-0.0115, 0.0115)]}[cor]
    deitado(k, [(x - 0.031, z + 0.047) for x, z in simb], 0.0068, 0.0092, 'White' if cor != 'amarelo' else 'Black')
    tira(k, -0.043, -0.004, -0.036, 0.018, 0.005, 0.0074, 'SteelGrayLight')
    tira(k, -0.041, -0.006, -0.034, 0.016, 0.0065, 0.0082, 'WinterShade')
    tira(k, -0.037, -0.010, -0.034, -0.018, 0.0075, 0.009, 'SlateDark')
    deitado(k, [(-0.0235 + math.cos(math.tau * i / 12) * 0.0078, -0.006 + math.sin(math.tau * i / 12) * 0.0098) for i in range(12)], 0.0075, 0.0094, 'SlateDark')
    for i, (a, b) in enumerate(((0.004, 0.043), (0.004, 0.036), (0.004, 0.04))): tira(k, a, b, 0.011 - i * 0.012, 0.0155 - i * 0.012, 0.005, 0.0072, 'SlateRock')
    deitado(k, arredonda(0.024, 0.018, 0.003, 2, 0.016, -0.0245), 0.005, 0.0078, 'Brass')
    tira(k, 0.0152, 0.0168, -0.0325, -0.0165, 0.007, 0.0086, 'BrassDark')
    for z in (-0.021, -0.028): tira(k, 0.0055, 0.0265, z - 0.0007, z + 0.0007, 0.007, 0.0086, 'BrassDark')
    x = -0.042
    while x < 0.04:
        g = letras.choice((0.0016, 0.0016, 0.003))
        tira(k, x, x + g, -0.064, -0.047, 0.005, 0.0072, 'Black')
        x += g + letras.choice((0.0018, 0.003))
    for i in range(2): tira(k, 0.02, 0.045 - i * 0.008, 0.045 - i * 0.011, 0.0495 - i * 0.011, 0.0068, 0.0088, 'White' if cor != 'amarelo' else 'Black')
    tira(k, -0.041, 0.041, -0.076, -0.071, 0.005, 0.0072, pinta)
    return k


def folha(k, w, h, papel='Paper', tinta='StoneDust', linhas=9, margem=0.12, curva=0.012, seed=1, altura=0.0, titulo='ConcreteDark', extra=None, pauta=None, espessura=0.0026):
    rng = random.Random(seed)
    fina = min(0.0048, h * 0.018)
    pauta_ = [margem * 0.72, margem * 0.72 + 0.0022 / w] if pauta else []
    us = [0.0] + pauta_ + [margem, 0.42, 0.58, 0.72, 1 - margem, 1.0]
    primeira = len(us) - 6
    vs, pinta = [0.0], {}
    v = 0.075

    def risca(alto, ate, cor):
        nonlocal v
        pinta[len(vs)] = (ate, cor)
        vs.extend((v, v + alto / h))
    if extra:
        vs += [0.03, 0.055]
        v = 0.105
    if titulo:
        risca(fina * 1.45, 2, titulo)
        v += 0.075
    passo = (0.93 - v) / (linhas - 0.5)
    for i in range(linhas):
        fim = i == linhas - 1 or i % 4 == 3
        risca(fina, rng.choice((1, 2)) if fim else rng.choice((3, 4, 4)), tinta)
        v += passo
    vs.append(1.0)
    canto = rng.choice((-1, 1))

    def y(u, q): return altura + espessura + curva * max(0.0, (u * 2 - 1) * canto + (q * 2 - 1) - 0.95) ** 2 * 0.9 + curva * 0.25 * max(0.0, -(u * 2 - 1) * canto - (q * 2 - 1) - 1.2) ** 2
    cima = [[k.vert((u * w - w / 2, y(u, q), h / 2 - q * h)) for u in us] for q in vs]
    baixo = [[k.vert((u * w - w / 2, y(u, q) - espessura, h / 2 - q * h)) for u in us] for q in vs]
    faces = []

    def quadro(pts, cor):
        f = k.bm.faces.new(pts)
        f.material_index = k.slot(cor)
        f.smooth = True
        faces.append(f)
    nl, nc = len(vs) - 1, len(us) - 1
    for r in range(nl):
        for c in range(nc):
            cor = pauta if pauta and c == 1 else papel
            if r in pinta and primeira <= c < primeira + pinta[r][0]: cor = pinta[r][1]
            if extra and r == 1 and primeira <= c < nc - 1: cor = extra
            quadro((cima[r][c], cima[r][c + 1], cima[r + 1][c + 1], cima[r + 1][c]), cor)
            quadro((baixo[r][c], baixo[r + 1][c], baixo[r + 1][c + 1], baixo[r][c + 1]), papel)
    for c in range(nc):
        for r in (0, nl): quadro((cima[r][c], cima[r][c + 1], baixo[r][c + 1], baixo[r][c]), papel)
    for r in range(nl):
        for c in (0, nc): quadro((cima[r][c], cima[r + 1][c], baixo[r + 1][c], baixo[r][c]), papel)
    k.closed(faces)
    return y


def carimbo_(k, x, z, y, giro, cor='HullRed', w=0.064, h=0.026):
    with k.frame(x, y, z, giro):
        for s in (-1, 1):
            tira(k, -w / 2, w / 2, s * h / 2 - 0.0011, s * h / 2 + 0.0011, -0.001, 0.0016, cor)
            tira(k, s * w / 2 - 0.0011, s * w / 2 + 0.0011, -h / 2, h / 2, -0.001, 0.0016, cor)
        tira(k, -w * 0.36, w * 0.36, -0.0024, 0.0024, -0.001, 0.0016, cor)


def grampo(k, x, z, y, yaw=0):
    with k.frame(x, y, z, yaw):
        k.path([(0.006, 0, -0.02), (0.006, 0, 0.018), (0, 0, 0.026), (-0.006, 0, 0.018), (-0.006, 0, -0.014), (-0.001, 0, -0.02), (0.003, 0, -0.012), (0.003, 0, 0.012)], 0.0012, 5, 'SteelGrayLight')


def papel_folha():
    k = Kit('folha')
    folha(k, 0.24, 0.32, 'PlasterWhite', linhas=10, seed=3, curva=0.022)
    return k


def papel_bilhete():
    k = Kit('bilhete')
    folha(k, 0.15, 0.15, 'KhakiLight', 'ConcreteDark', 5, seed=5, curva=0.022, titulo=None)
    k.tube((0, 0.001, 0.058), (0, 0.012, 0.064), 0.004, None, 8, 'HullRed')
    k.blob((0, 0.014, 0.064), 0.009, 'HullRed', 1, smooth=True)
    return k


def papel_caderno():
    k = Kit('caderno')
    tira(k, -0.2, 0.2, -0.14, 0.14, 0.0, 0.007, 'CharLeatherDark')
    tira(k, -0.012, 0.012, -0.14, 0.14, 0.0, 0.0085, 'Leather')
    for s in (-1, 1):
        for i in range(3):
            passo = i * 0.0025
            k.box((s * (0.098 - passo * 0.4), 0.0095 + i * 0.004, 0), (0.186 - passo, 0.004, 0.264 - passo), 'PlasterWhite' if i % 2 else 'CharLace')
        with k.frame(s * 0.0965, 0.0195, 0): folha(k, 0.182, 0.258, 'CharLace', 'SteelGrayLight', 11, 0.13, 0.004, 11 + s, titulo='ConcreteDark' if s < 0 else None, pauta='PlasterPink')
    fita(k, [(0.012, 0.13), (0.016, 0.05), (0.013, -0.04), (0.02, -0.12), (0.034, -0.172)], 0.009, 'HullRed', 0.021, 0.0012)
    k.tube((0.06, 0.0275, -0.09), (0.165, 0.0275, 0.03), 0.0048, None, 8, 'ClothNavy')
    k.tube((0.06, 0.0275, -0.09), (0.05, 0.0275, -0.1015), 0.0045, 0.001, 8, 'Brass')
    k.tube((0.137, 0.0275, -0.002), (0.139, 0.0275, 0.0003), 0.0058, None, 8, 'Brass')
    return k


def papel_carta():
    k = Kit('carta')
    with k.frame(-0.05, 0, -0.03, 14):
        tira(k, -0.12, 0.12, -0.075, 0.075, 0.0, 0.004, 'CharCanvas')
        k.rings([[(-0.12, 0.0038, 0.075), (0.12, 0.0038, 0.075), (0.0, 0.0038, -0.012)], [(-0.114, 0.0062, 0.073), (0.114, 0.0062, 0.073), (0.0, 0.0062, -0.006)]], 'KhakiLight')
        tira(k, 0.078, 0.108, -0.066, -0.028, 0.0036, 0.0058, 'ClothBlue')
    with k.frame(0.035, 0.0068, 0.02, -9): folha(k, 0.19, 0.25, 'MushroomCream', 'StoneDust', 9, seed=8, curva=0.024, titulo=None)
    return k


def papel_pasta(nome='pasta', capa='CharCanvas', carimbo='HullRed'):
    k = Kit(nome)
    deitado(k, [(-0.15, -0.19), (0.15, -0.19), (0.15, 0.19), (0.11, 0.19), (0.1, 0.208), (0.02, 0.208), (0.01, 0.19), (-0.15, 0.19)], 0.0, 0.004, capa)
    with k.frame(-0.004, 0.0042, -0.004, 2.5): tira(k, -0.13, 0.13, -0.175, 0.175, 0.0, 0.0022, 'CharLace')
    with k.frame(0.002, 0.0068, 0, -1.5): folha(k, 0.255, 0.345, 'PlasterWhite', linhas=10, seed=21, curva=0.012)
    carimbo_(k, 0.07, 0.148, 0.0068 + 0.0026, -7, carimbo)
    grampo(k, -0.085, 0.165, 0.014)
    return k


def papel_prancheta():
    k = Kit('prancheta')
    deitado(k, arredonda(0.27, 0.38, 0.016, 3), 0.0, 0.007, 'WoodLight')
    with k.frame(0, 0.0078, -0.018): folha(k, 0.232, 0.315, 'PlasterWhite', linhas=9, seed=31, curva=0.01, extra='LabTeal')
    tira(k, -0.065, 0.065, 0.138, 0.176, 0.006, 0.017, 'SteelGrayLight')
    k.tube((-0.05, 0.019, 0.142), (0.05, 0.019, 0.142), 0.0075, None, 10, 'SteelGrayDark')
    k.path([(-0.03, 0.014, 0.17), (-0.03, 0.02, 0.192), (0.03, 0.02, 0.192), (0.03, 0.014, 0.17)], 0.0035, 6, 'SteelGrayLight')
    k.path([(0.05, 0.018, 0.16), (0.12, 0.011, 0.13), (0.128, 0.011, 0.02), (0.123, 0.0115, -0.05)], 0.0018, 5, 'Rope')
    k.tube((0.123, 0.0125, -0.05), (0.119, 0.0125, -0.155), 0.0045, None, 8, 'ClothBlue')
    return k


def papel_etiqueta(brilho):
    k = Kit('etiqueta')
    with k.frame(-0.055, 0, 0.02):
        k.tube((0, 0.0, 0), (0, 0.012, 0), 0.046, 0.043, 14, 'MetalDark')
        k.tube((0, 0.118, 0), (0, 0.142, 0), 0.043, 0.041, 14, 'MetalDark')
        for i in range(3):
            a = math.tau * i / 3 + 0.5
            k.tube((math.cos(a) * 0.039, 0.01, math.sin(a) * 0.039), (math.cos(a) * 0.039, 0.12, math.sin(a) * 0.039), 0.0035, None, 6, 'SteelGrayLight')
    brilho.push(k.m)
    with brilho.frame(-0.055, 0, 0.02):
        brilho.tube((0, 0.0115, 0), (0, 0.075, 0), 0.032, None, 14, 'WaterShallow')
        brilho.blob((0.004, 0.098, 0.002), 0.008, 'CoreBlue', 1, smooth=True)
    brilho.stack.pop()
    k.path([(-0.02, 0.112, 0.0), (0.0, 0.075, -0.02), (0.01, 0.022, -0.028), (0.018, 0.006, -0.03)], 0.0016, 5, 'Rope')
    with k.frame(0.075, 0.0, -0.035, 12):
        deitado(k, [(-0.07, -0.04), (0.075, -0.04), (0.075, 0.04), (-0.07, 0.04), (-0.088, 0.02), (-0.088, -0.02)], 0.0, 0.003, 'PlasterCream')
        k.tube((-0.074, 0.002, 0), (-0.074, 0.0052, 0), 0.0065, None, 10, 'HullRed')
        for i, b in enumerate((0.055, 0.03, 0.062, 0.04)): tira(k, -0.055, b, 0.022 - i * 0.016, 0.0252 - i * 0.016, 0.0022, 0.0038, 'ConcreteDark' if i == 0 else 'StoneDust')
    return k


def papel_contrato():
    k = Kit('contrato')
    tira(k, -0.17, 0.17, -0.215, 0.215, 0.0, 0.006, 'CharLeatherDark')
    with k.frame(0, 0.0064, 0): folha(k, 0.27, 0.37, 'MushroomCream', linhas=10, seed=41, curva=0.01, margem=0.14)
    deitado(k, [(0.078 + math.cos(math.tau * i / 16) * (0.02 + 0.0022 * (i % 2)), -0.135 + math.sin(math.tau * i / 16) * (0.02 + 0.0022 * (i % 2))) for i in range(16)], 0.0075, 0.0135, 'HullRed')
    deitado(k, [(0.078 + math.cos(math.tau * i / 14) * 0.0125, -0.135 + math.sin(math.tau * i / 14) * 0.0125) for i in range(14)], 0.013, 0.0155, 'Blood')
    k.path([(-0.1, 0.0098, -0.142), (-0.085, 0.0098, -0.128), (-0.075, 0.0098, -0.145), (-0.06, 0.0098, -0.13), (-0.045, 0.0098, -0.143), (-0.01, 0.0098, -0.137)], 0.0012, 4, 'ClothNavy')
    return k


def cofre():
    c, t, g, f = Kit('corpo'), Kit('tampa'), Kit('brilho'), Kit('conteudo')
    w, d, h = 1.06, 0.62, 0.46
    c.box((0, 0.035, 0), (w + 0.04, 0.07, d + 0.04), 'MetalDark', bevel=0.012)
    for x in (-1, 1):
        c.box((x * (w / 2 - 0.03), 0.26, 0), (0.06, h - 0.06, d), 'SteelGrayLight', bevel=0.012)
        c.box((x * (w / 2 + 0.008), 0.25, 0), (0.03, 0.2, d * 0.56), 'SteelGrayDark', bevel=0.01)
        c.path([(x * (w / 2 + 0.02), 0.31, -0.11), (x * (w / 2 + 0.055), 0.3, -0.11), (x * (w / 2 + 0.055), 0.3, 0.11), (x * (w / 2 + 0.02), 0.31, 0.11)], 0.013, 8, 'Rubber')
        for z in (-1, 1):
            c.box((x * (w / 2 - 0.045), 0.27, z * (d / 2 - 0.045)), (0.13, h - 0.03, 0.13), 'MetalPlateDark', bevel=0.022)
            c.box((x * (w / 2 - 0.045), 0.03, z * (d / 2 - 0.045)), (0.16, 0.06, 0.16), 'Rubber', bevel=0.012)
    for z in (-1, 1): c.box((0, 0.26, z * (d / 2 - 0.03)), (w - 0.1, h - 0.06, 0.06), 'SteelGrayLight', bevel=0.012)
    c.box((0, 0.09, 0), (w - 0.1, 0.05, d - 0.1), 'MetalDark')
    for x in (-0.29, 0.29): c.box((x, 0.25, d / 2 + 0.002), (0.2, 0.25, 0.022), 'SteelGrayDark', bevel=0.01)
    c.box((0, 0.27, d / 2 + 0.012), (0.27, 0.3, 0.05), 'MetalPlateDark', bevel=0.018)
    c.box((0, 0.315, d / 2 + 0.04), (0.17, 0.1, 0.014), 'Black', bevel=0.004)
    for i in range(4): c.box((-0.06 + i * 0.04, 0.215, d / 2 + 0.04), (0.027, 0.027, 0.016), 'SteelGrayLight', bevel=0.004)
    g.box((0, 0.335, d / 2 + 0.049), (0.14, 0.012, 0.008), 'CoreBlue')
    for i in range(5): g.box((-0.056 + i * 0.028, 0.305, d / 2 + 0.049), (0.016, 0.022, 0.008), 'CoreBlue')
    for x in (-1, 1): g.box((x * 0.29, 0.392, d / 2 + 0.004), (0.2, 0.014, 0.016), 'CoreBlue')
    with t.frame(0, 0, 0):
        t.box((0, 0.045, 0), (w + 0.01, 0.07, d + 0.01), 'MetalPlateDark', bevel=0.018)
        t.box((0, 0.095, 0), (w - 0.14, 0.05, d - 0.12), 'SteelGrayLight', bevel=0.02)
        for x in (-1, 1):
            t.box((x * 0.3, 0.075, 0), (0.09, 0.105, d + 0.03), 'SteelGrayDark', bevel=0.016)
            t.box((x * 0.3, 0.02, d / 2 + 0.028), (0.075, 0.12, 0.03), 'SteelGrayLight', bevel=0.01)
        t.box((0, 0.125, 0), (0.3, 0.018, 0.2), 'SteelGrayDark', bevel=0.008)
        for i in range(3): t.box((-0.07 + i * 0.07, 0.1365, 0), (0.035, 0.01, 0.12), 'CoreBlue')
        t.box((0, 0.004, 0), (w - 0.14, 0.02, d - 0.14), 'Rubber')
    f.box((0, 0.27, 0), (w - 0.18, 0.2, d - 0.17), 'Black', bevel=0.012)
    f.box((-0.17, 0.385, 0.06), (0.42, 0.05, 0.09), 'MetalDark', bevel=0.012)
    f.tube((0.04, 0.395, 0.06), (0.3, 0.395, 0.06), 0.02, None, 8, 'SteelGrayDark')
    for i in range(4):
        f.tube((-0.32 + i * 0.1, 0.36, -0.13), (-0.32 + i * 0.1, 0.43, -0.13), 0.03, None, 10, 'LabTeal')
        f.tube((-0.32 + i * 0.1, 0.43, -0.13), (-0.32 + i * 0.1, 0.446, -0.13), 0.033, None, 10, 'SteelGrayLight')
    f.box((0.26, 0.4, -0.11), (0.2, 0.07, 0.14), 'LabWhite', bevel=0.01)
    f.box((0.26, 0.437, -0.11), (0.08, 0.006, 0.026), 'Red')
    f.box((0.26, 0.4375, -0.11), (0.026, 0.0075, 0.08), 'Red')
    return c, t, g, f


def cena(nome, olho, alvo, lente=40, tam=(900, 640)):
    studio((0.55, 0.6, 0.65), 0.7, 2.6, (42, 30))
    photo(nome, olho, alvo, lente, tam)


if __name__ == '__main__':
    foto = 'foto' in args()
    soPapeis = 'papeis' in args()
    reset()
    cartas = [cartao(c).bake(35) for c in tons]
    for o in [] if soPapeis else cartas: export('PORTAS/' + o.name, [o])
    if foto and not soPapeis:
        for i, o in enumerate(cartas): o.location.x -= (i - 1) * 0.15
        cena('cartoes', (0.02, 0.42, -0.3), (0, 0, 0.06), 45)
    reset()
    b = Kit('etiqueta_brilho')
    papeis = [papel_folha(), papel_bilhete(), papel_caderno(), papel_carta(), papel_pasta(), papel_prancheta(), papel_etiqueta(b), papel_contrato(), b]
    papeis = [p.bake(35) for p in papeis]
    export('PORTAS/papeis', papeis)
    if foto:
        for i, o in enumerate(papeis):
            j = 6 if i == 8 else i
            o.location.x -= (j % 4 - 1.5) * 0.44
            o.location.y -= (j // 4) * -0.5 - 0.0
        cena('papeis', (0, 1.25, -1.15), (0, 0, 0.0 - 0.22), 38, (1500, 1000))
    if soPapeis: sys.exit()
    reset()
    c, t, g, f = cofre()
    c, t, g, f = c.bake(35), t.bake(35), g.bake(35), f.bake(35)
    t.location = flip @ Vector((0, 0.5, 0))
    t.location = flip @ Vector((0, 0.47, -0.3))
    t.data.transform(Matrix.Translation(flip @ Vector((0, 0, 0.3))))
    export('PORTAS/cofre', [c, t, g, f])
    if foto:
        cena('cofre', (0.9, 1.1, 1.5), (0, 0.3, 0), 38)
        t.rotation_euler.x = math.radians(-70)
        photo('cofre2', (0.7, 1.35, 1.4), (0, 0.35, 0), 38, (900, 640))
