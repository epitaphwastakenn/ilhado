from LUGAR_mar_kit import *

areia_ = dict(base='Sandstone', tons=('Sandstone', 'Sandstone', 'DesertSandDark'), raros=('SandstoneDark',), topo='Sandstone', moldura='SandstoneDark', vao='SandstoneDark')
estilos['ruina_mar'], estilos['ruina_mar_dentro'] = dict(estilos['castelo'], **areia_), dict(estilos['sala'], **areia_)
tintas = ('AquaDeep', 'HullRed', 'AgedGold', 'LabTeal')


def glifo(b, qual, x, y, z, s, cor, outra):
    d = b.d

    def forma(pts, tom=None, h=0.02): d.rings([[(x + u * s, y + v * s, z - 0.03) for u, v in pts], [(x + u * s, y + v * s, z + h) for u, v in pts]], tom or cor, (False, True))
    roda = lambda u, v, r, n=12, a=1.0: [(u + math.cos(math.tau * j / n) * r, v + math.sin(math.tau * j / n) * r * a) for j in range(n)]
    faixa = lambda a, c, w: (lambda p, q: [(p.x + (q - p).normalized().y * w, p.y - (q - p).normalized().x * w), (q.x + (q - p).normalized().y * w, q.y - (q - p).normalized().x * w), (q.x - (q - p).normalized().y * w, q.y + (q - p).normalized().x * w), (p.x - (q - p).normalized().y * w, p.y + (q - p).normalized().x * w)])(Vector((*a, 0)), Vector((*c, 0)))
    if qual == 'olho':
        forma([(-0.48, 0.05), (-0.2, -0.12), (0.15, -0.14), (0.46, 0.06), (0.2, 0.22), (-0.15, 0.22)])
        forma(roda(0.0, 0.05, 0.12), outra, 0.035)
        forma([(-0.5, 0.3), (-0.48, 0.24), (0.1, 0.33), (0.5, 0.2), (0.5, 0.27), (0.1, 0.42)])
        forma(faixa((0.0, -0.14), (-0.06, -0.44), 0.04))
        forma(faixa((0.12, -0.14), (0.42, -0.4), 0.035))
    elif qual == 'sol':
        forma(roda(0, 0.1, 0.24, 16), 'AgedGold')
        for u in (-1, 1): forma([(u * 0.2, 0.16), (u * 0.2, 0.02), (u * 0.5, 0.1), (u * 0.5, 0.26)][::u])
        for u in (-0.16, 0, 0.16): forma(faixa((u * 0.8, -0.16), (u * 1.7, -0.44), 0.025), 'AgedGold')
    elif qual == 'onda':
        for v in (-0.26, 0.0, 0.26):
            pts = [(-0.46 + 0.115 * k, v + (0.07 if k % 2 else -0.07)) for k in range(9)]
            for a, c in zip(pts, pts[1:]): forma(faixa(a, c, 0.035))
    elif qual == 'vida':
        d.rings([[(x + u * s, y + v * s, h) for u, v in roda(0, 0.24, r, 14, 1.25)] for r, h in ((0.17, z - 0.02), (0.17, z + 0.02), (0.1, z + 0.02), (0.1, z - 0.02))], cor, (False, False))
        forma(faixa((0, 0.06), (0, -0.46), 0.05))
        forma(faixa((-0.26, 0.0), (0.26, 0.0), 0.05), outra, 0.03)
    elif qual == 'ave':
        forma([(-0.42, -0.22), (-0.1, -0.2), (0.16, 0.0), (0.2, 0.22), (0.02, 0.24), (-0.14, 0.08)])
        forma(roda(0.14, 0.3, 0.12), outra, 0.03)
        forma([(0.24, 0.34), (0.24, 0.25), (0.42, 0.24)])
        for u in (-0.06, 0.06): forma(faixa((u, -0.14), (u + 0.02, -0.46), 0.025), outra)
    elif qual == 'junco':
        forma(faixa((0, -0.46), (0, 0.1), 0.035))
        forma([(-0.03, 0.05), (0.05, 0.05), (0.2, 0.3), (0.1, 0.46), (-0.06, 0.34)], outra)
        forma(faixa((-0.2, -0.46), (0.2, -0.46), 0.03))


def painel(b, x0, x1, y0, y1, z, semente=1, s=0.62):
    nomes = ('olho', 'ave', 'sol', 'onda', 'vida', 'junco')
    nx, ny = max(1, int((x1 - x0) / (s * 1.15))), max(1, int((y1 - y0) / (s * 1.2)))
    for i in range(nx):
        for j in range(ny):
            k = (i * 5 + j * 3 + semente * 7 + (i * j)) % 6
            if (i * 7 + j * 11 + semente) % 9 == 0: continue
            glifo(b, nomes[k], x0 + (i + 0.5) * (x1 - x0) / nx, y0 + (j + 0.5) * (y1 - y0) / ny, z, s, tintas[(i + j + semente) % 4], tintas[(i + j + semente + 1) % 4])
    for i in range(nx + 1):
        u = x0 + i * (x1 - x0) / nx
        b.d.rings([[(u - 0.025, y0, z - 0.02), (u + 0.025, y0, z - 0.02), (u + 0.025, y1, z - 0.02), (u - 0.025, y1, z - 0.02)], [(u - 0.02, y0, z + 0.015), (u + 0.02, y0, z + 0.015), (u + 0.02, y1, z + 0.015), (u - 0.02, y1, z + 0.015)]], 'SandstoneDark', (False, True))


def cornija(b, x0, x1, z0, z1, y, h=0.8, sai=0.45):
    ret = lambda g, v: [(x0 - g, v, z0 - g), (x1 + g, v, z0 - g), (x1 + g, v, z1 + g), (x0 - g, v, z1 + g)]
    b.k.rings([ret(g, v) for g, v in ((0.02, y - 0.3), (0.16, y - 0.26), (0.16, y - 0.06), (0.03, y), (0.05, y + h * 0.35), (0.16, y + h * 0.65), (sai, y + h * 0.92), (sai, y + h * 1.12))], lambda i, j: 'HullRed' if i == 1 else 'Sandstone' if i != 6 else 'AgedGold', (False, True))


def pilono(b, x, z, w, d, y0, h, semente, quebra=0.0):
    b0 = [(x - w / 2, z - d / 2), (x + w / 2, z - d / 2), (x + w / 2, z + d / 2), (x - w / 2, z + d / 2)]
    k = 0.13
    nivel = lambda t: [(u - (u - x) * k * t * 1.1, y0 + h * t, v - (v - z) * k * t * 2.4) for u, v in b0]
    n = 9
    cor = lambda i, j: 'MossRock' if y0 + h * (i + 1) / n < 0.5 else ('Sandstone', 'DesertSandDark', 'Sandstone', 'Sandstone')[(i * 3 + semente) % 4]
    topo = nivel(1)
    if quebra: topo = [(p[0], p[1] - (quebra if q in (1, 2) else quebra * 0.25), p[2]) for q, p in enumerate(topo)]
    b.k.rings([nivel(i / n) for i in range(n)] + [topo], cor, (True, True))
    for i in range(1, n):
        q = nivel(i / n)
        b.d.rings([[(u + (u - x) * g, v + s_, t + (t - z) * g) for u, v, t in q] for g, s_ in ((0.001, -0.03), (0.006, -0.02), (0.006, 0.02), (0.001, 0.03))], 'SandstoneDark', (False, False))
    b.casco(nivel(0) + topo)
    if not quebra:
        xs, zs = [p[0] for p in topo], [p[2] for p in topo]
        cornija(b, min(xs), max(xs), min(zs), max(zs), y0 + h, 0.85, 0.5)
    for lado in (0, 180):
        sobe = h * 0.62 - (1.3 if quebra else 0)
        incl = math.degrees(math.atan2(k * 1.2 * d, h))
        with b.frame(x, y0 + 1.4, z, lado):
            with b.frame(0, 0, d / 2 - k * 1.2 * d * (1.4 / h) + 0.012, 0, -incl): painel(b, -w * 0.36, w * 0.36, 0, sobe, 0, semente + lado, 0.78)


def esfinge(b, x, y, z, yaw, rosto=True, semente=1):
    with b.frame(x, y, z, yaw):
        b.k.rings([[(-w, h, -a), (w, h, -a), (w, h, c), (-w, h, c)] for w, h, a, c in ((1.15, -0.3, 2.1, 2.2), (1.15, 0.45, 2.1, 2.2), (1.05, 0.5, 2.0, 2.1), (1.05, 0.72, 2.0, 2.1))], lambda i, j: 'SandstoneDark' if i != 1 else 'AgedGold', (True, True))
        b.solido(-1.1, -0.3, -2.05, 1.1, 0.72, 2.15)
        corpo_ = ((-1.85, 0.3, 1.05, 0.72), (-1.7, 0.6, 1.5, 0.72), (-1.3, 0.78, 1.75, 0.72), (-0.7, 0.72, 1.7, 0.72), (0.0, 0.66, 1.72, 0.72), (0.5, 0.7, 1.95, 0.72), (0.85, 0.66, 2.1, 0.74), (1.1, 0.45, 1.95, 0.85))
        b.k.rings([[(math.sin(math.tau * j / 16) * w, (c + d) / 2 + math.copysign(abs(math.cos(math.tau * j / 16)) ** 0.8, math.cos(math.tau * j / 16)) * (c - d) / 2, q) for j in range(16)] for q, w, c, d in corpo_], 'Sandstone', (True, True), True)
        b.solido(-0.65, 0.7, -1.7, 0.65, 1.75, 1.0)
        for s in (-1, 1):
            varre(b, [(s * 0.5, 1.0, 0.75), (s * 0.52, 0.94, 1.2), (s * 0.5, 0.92, 1.75), (s * 0.5, 0.9, 2.02)], [0.27, 0.23, 0.2, 0.16], 'Sandstone', 12)
            varre(b, [(s * 0.66, 1.2, -1.25), (s * 0.82, 1.0, -0.8), (s * 0.84, 0.9, -0.35), (s * 0.8, 0.88, 0.1)], [0.42, 0.36, 0.22, 0.17], 'Sandstone', 12)
        varre(b, [(0, 1.1, -1.8), (0.45, 0.9, -1.95), (0.86, 0.86, -1.5), (0.95, 0.86, -0.9)], [0.1, 0.09, 0.08, 0.1], 'Sandstone', 8)
        if not rosto:
            b.k.rings([[(math.sin(math.tau * j / 9) * r, h + 0.1 * math.sin(j * 2.3) * (r < 0.5), 0.72 + math.cos(math.tau * j / 9) * r) for j in range(9)] for r, h in ((0.52, 1.75), (0.44, 2.2), (0.3, 2.4))], 'DesertSandDark', (True, True))
            return
        varre(b, [(0, 1.7, 0.68), (0, 2.2, 0.82), (0, 2.45, 0.86)], [0.5, 0.36, 0.33], 'Sandstone', 14)
        bola(b.k, (0, 2.72, 0.92), 0.46, 'Sandstone', 2, forma=(0.84, 1.08, 0.95), liso=True)
        nemes = [[(0.0, 3.3, 0.62), (0.3, 3.24, 0.66), (0.52, 3.0, 0.72), (0.66, 2.66, 0.78), (0.78, 2.3, 0.86), (0.7, 1.9, 1.08), (0.44, 1.84, 1.16)]]
        for s in (-1, 1):
            fora_ = nemes[0]
            grade = [[(s * u * g, v, q + r) for u, v, q in fora_] for g, r in ((1.0, 0.16), (1.06, 0.0), (1.0, -0.3), (0.55, -0.48), (0.0, -0.52))]
            casca(b, grade, 0.07, lambda i, j: 'AquaDeep' if j % 2 else 'AgedGold', lambda i, j: 'SandstoneDark', eixo=lambda i, j: (0, 2.5, 0.75), colide=False)
        b.k.rings([[(math.sin(math.radians(a)) * 0.47, h, 0.9 + math.cos(math.radians(a)) * (0.49 + g)) for a in range(-80, 81, 20)] + [(math.sin(math.radians(a)) * 0.4, h, 0.9 + math.cos(math.radians(a)) * 0.38) for a in range(80, -81, -40)] for h, g in ((2.98, 0), (3.0, 0.03), (3.12, 0.03), (3.14, 0))], 'AgedGold', (True, True))
        varre(b, [(0, 3.1, 1.38), (0, 3.28, 1.46), (0, 3.34, 1.56)], [0.06, 0.07, 0.03], 'AgedGold', 8)
        for s in (-1, 1):
            bola(b.k, (s * 0.15, 2.8, 1.3), 0.075, 'MetalDark', 1, forma=(1.5, 0.6, 0.6), liso=True)
            bola(b.g, (s * 0.15, 2.8, 1.335), 0.035, 'LumeTeal', 1)
            varre(b, [(s * 0.05, 2.9, 1.33), (s * 0.16, 2.93, 1.32), (s * 0.29, 2.88, 1.24)], [0.014, 0.022, 0.01], 'AquaDeep', 6)
        varre(b, [(0, 2.87, 1.32), (0, 2.72, 1.4), (0, 2.66, 1.42)], [0.035, 0.05, 0.065], 'Sandstone', 9)
        bola(b.k, (0, 2.52, 1.31), 0.1, 'SandstoneDark', 1, forma=(1.25, 0.35, 0.6), liso=True)
        varre(b, [(0, 2.36, 1.26), (0, 2.1, 1.34), (0, 1.98, 1.42)], [0.07, 0.08, 0.05], 'AquaDeep', 8)


def papiro(b, x, y, z, h, inteira=True, semente=1):
    n = 16
    anel = lambda r, v, g=0.0: [(x + math.sin(math.tau * j / n) * r * (1 + g * (j % 2)), v, z + math.cos(math.tau * j / n) * r * (1 + g * (j % 2))) for j in range(n)]
    linhas = [(0.8, y - 0.4), (0.8, y + 0.2), (0.72, y + 0.28), (0.52, y + 0.3), (0.6, y + 0.7), (0.58, y + h * 0.35), (0.53, y + h * 0.6)]
    if inteira: linhas += [(0.5, y + h - 1.15), (0.56, y + h - 1.1), (0.56, y + h - 0.95), (0.5, y + h - 0.9), (0.56, y + h - 0.6), (0.8, y + h - 0.25), (0.98, y + h - 0.16), (0.6, y + h - 0.12), (0.6, y + h)]
    else: linhas += [(0.52, y + h - 0.2)]
    m = len(linhas)

    def cor(i, j):
        v = linhas[i + 1][1]
        if v < 0.45: return 'MossRock' if (j + i) % 3 else 'SandstoneDark'
        if inteira and i == 8: return 'HullRed'
        if inteira and i in (11, 12): return 'LabTeal' if j % 2 else 'AgedGold'
        if i in (4,): return 'AquaDeep' if j % 2 else 'Sandstone'
        return 'Sandstone'
    b.k.rings([anel(r, v) for r, v in linhas], cor, (True, inteira), True)
    if not inteira: b.k.rings([anel(0.52, y + h - 0.2), [(x + math.sin(math.tau * j / n) * 0.5, y + h + 0.16 * math.sin(j * 1.9 + semente), z + math.cos(math.tau * j / n) * 0.5) for j in range(n)], anel(0.1, y + h - 0.05)], 'DesertSandDark', (False, True))
    b.solido(x - 0.52, y - 0.4, z - 0.52, x + 0.52, y + h, z + 0.52)


def templo_raso():
    o = Obra('templo_raso', 'MAR/', 'Templo da Maré')
    tona(o, 0.0, 32, 6)
    o.alcance = 38
    c = o.corpo('templo', 0, 0, 0, fora='ruina_mar', te=0.7)
    pedra_ = dict(piso='laje', parede='ruina_mar_dentro', teto='SandstoneDark')
    patio = c.sala('patio', -10, 10, -4, 16, -0.6, ceu=True, piso='laje', laje=0.7, fundo=6)
    terr = c.sala('terraco', -10, 10, -9.0, -4.0, 1.0, ceu=True, piso='laje', laje=0.6, fundo=8)
    san = c.sala('santuario', -6, 6, -19.5, -9.7, 1.0, 5.4, laje=0.7, fundo=1, **pedra_)
    cri = c.sala('cripta', -6, 6, -19.5, -9.7, -4.6, 4.9, laje=0.8, **pedra_)
    c.sala('soleira', -3.2, 3.2, -24, -20.2, -4.6, ceu=True, piso='laje', laje=0.6, fundo=3)
    cri.luz(0, 3.9, -14.6, 'HotSpark', 11, 2.4)
    c.abre('santuario', 'terraco', 'n', 0, 3.6, 4.2, 'vao')
    c.abre('cripta', 'fora', 's', 0, 3.0, 2.8, 'vao')
    for l in 'lo': c.janela('santuario', l, -14.6, 1.6, 2.2, 1.6, 'vazia')
    c.escada('patio', 'terraco', 0, -1.7, 's', 6.0, material='pedra', guarda=None)
    c.vazio(-4.9, -2.1, -18.6, -15.8, 0.2, 1.1, c.salas['cripta'])
    bolsa_de_ar(o, 'cripta', -5.9, 5.9, -19.4, -9.8, -1.5, 0.3, c)

    def ruina():
        b = bloco('ruina')
        for s in (-1, 1):
            for i, z in enumerate((-1.4, 2.6, 6.6)):
                inteira = (i, s) not in ((2, -1), (1, 1))
                papiro(b, s * 8.4, -0.6, z, 6.0 if inteira else 2.2 + i * 0.4, inteira, i)
        for s, z0, z1 in ((-1, -1.4, 2.6),):
            b.k.tijolo(s * 8.4 - 0.62, 5.4, z0 - 0.8, s * 8.4 + 0.62, 6.2, z1 + 0.8, 'Sandstone')
            b.solido(s * 8.4 - 0.62, 5.4, z0 - 0.8, s * 8.4 + 0.62, 6.2, z1 + 0.8)
            cornija(b, s * 8.4 - 0.62, s * 8.4 + 0.62, z0 - 0.8, z1 + 0.8, 6.2, 0.5, 0.3)
        for x, z, g, t in ((-4.6, 7.4, 68, 4.0), (5.2, 3.4, 15, 3.0)):
            with b.frame(x, -0.1, z, g):
                anel = lambda r, v: [(math.cos(math.tau * j / 16) * r, math.sin(math.tau * j / 16) * r, v) for j in range(16)]
                b.k.rings([anel(r, v) for r, v in ((0.46, 0), (0.5, 0.06), (0.53, t * 0.33), (0.55, t * 0.66), (0.52, t - 0.06), (0.46, t))], lambda i, j: 'MossRock' if j in (9, 10, 11, 12, 13, 14) else 'Sandstone', (True, True), True)
                for f in (0.33, 0.66): b.d.rings([anel(r, t * f + e) for r, e in ((0.53, -0.03), (0.575, 0), (0.53, 0.03))], 'SandstoneDark', (False, False))
                b.solido(-0.44, -0.44, 0, 0.44, 0.44, t)
        p = bloco('pilonos')
        pilono(p, -6.6, 13.6, 6.4, 2.8, -1.2, 9.6, 1)
        pilono(p, 6.6, 13.6, 6.4, 2.8, -1.2, 9.6, 2, 3.4)
        p.k.tijolo(-3.75, 5.0, 12.7, 3.5, 6.0, 14.5, 'Sandstone')
        p.solido(-3.75, 5.0, 12.7, 3.5, 6.0, 14.5)
        cornija(p, -3.6, 3.4, 12.7, 14.5, 6.0, 0.6, 0.35)
        for z_, g in ((14.5, 0), (12.7, 180)):
            with p.frame(0, 5.5, z_, g):
                glifo(p, 'sol', 0, 0, 0.0, 0.95, 'AquaDeep', 'AgedGold')
                for s in (-1, 1): glifo(p, 'olho', s * 1.5, 0, 0.0, 0.8, 'LabTeal', 'AgedGold')
        e = bloco('esfinges')
        for s in (-1, 1): esfinge(e, s * 4.2, 1.0, -6.2, 0, True, 1)
        e2 = bloco('esfinges_fora')
        for s, z, rosto in ((-1, 19.4, True), (1, 19.4, True), (-1, 25.0, True), (1, 25.0, False)):
            e2.k.rings([[(s * 4.0 - w, h, z - a), (s * 4.0 + w, h, z - a), (s * 4.0 + w, h, z + a), (s * 4.0 - w, h, z + a)] for w, a, h in ((1.9, 2.9, -6.4), (1.45, 2.45, -0.6), (1.4, 2.4, -0.2))], lambda i, j: 'MossRock', (True, True))
            e2.casco([(s * 4.0 + u * 1.45, h, z + v * 2.45) for u in (-1, 1) for v in (-1, 1) for h in (-6.4, -0.2)])
            esfinge(e2, s * 4.0, 0.05, z, -90 * s, rosto, 2)
        f = bloco('fachada')
        for s in (-1, 1):
            with f.frame(s * 4.55, 1.0, -8.995): painel(f, -1.8, 1.8, 0.6, 5.0, 0, 4 + s, 0.72)
        with f.frame(0, 6.05, -8.995):
            glifo(f, 'sol', 0, 0.05, 0, 1.0, 'AquaDeep', 'AgedGold')
            for s in (-1, 1): glifo(f, 'vida', s * 1.2, 0.05, 0, 0.85, 'AgedGold', 'HullRed')
        cornija(f, -6.7, 6.7, -20.2, -9.0, 7.1, 0.9, 0.5)
        f.casco([(x, y, z) for x in (-6.9, 6.9) for z in (-20.4, -8.8) for y in (7.0, 8.0)])
        for s in (-1, 1):
            with f.frame(s * 5.99, 1.0, -14.6, -90 * s):
                painel(f, 1.4, 4.4, 0.8, 4.4, 0, 2, 0.7)
                painel(f, -4.4, -1.4, 0.8, 4.4, 0, 5, 0.7)
            with f.frame(s * 5.99, -4.6, -12.2, -90 * s): painel(f, -1.9, 1.9, 1.0, 4.0, 0, 3, 0.7)
        n = 24
        cup = bloco('cupula')

        def cupula_(x, y, z, r, yaw, pitch, roll, tem, sobe):
            with cup.frame(x, y, z, yaw, pitch, roll):
                linhas = [[(math.sin(math.tau * j / n) * r * math.cos(t), math.sin(t) * r * sobe, math.cos(math.tau * j / n) * r * math.cos(t)) for j in range(n)] for t in [math.radians(a) for a in (0, 9, 20, 31, 42, 53, 64, 75, 86)]]
                casca(cup, linhas, 0.28, lambda i, j: 'AgedGold' if i == 0 or j % 4 == 0 else 'LabTeal' if (i + j) % 7 else 'AquaDeep', lambda i, j: 'DesertSandDark' if (i + j) % 4 else 'AquaDeep', tem, eixo=lambda i, j: (0, -0.5, 0), volta=True)
        cupula_(0, 8.05, -14.6, 4.9, 0, 0, 0, lambda i, j: i < 1 or 8 <= j <= 19 and i < (7 if j % 5 else 5) or i < 3 and j in (6, 7, 20, 21, 22), 0.82)
        cupula_(1.2, 0.75, 8.6, 3.3, 30, 38, 162, lambda i, j: not (i < 3 and j in (1, 2, 3, 4)) and not (i < 2 and j in (11, 12, 17)) and i < 7, 0.85)
        p = bloco('altar')
        p.k.rings([[(-w, h, -17.3 - d_), (w, h, -17.3 - d_), (w, h, -17.3 + d_), (-w, h, -17.3 + d_)] for w, d_, h in ((1.5, 1.1, 0.9), (1.5, 1.1, 1.3), (1.15, 0.8, 1.38), (1.05, 0.72, 1.95), (1.35, 0.95, 2.1), (1.35, 0.95, 2.22))], lambda i, j: 'AgedGold' if i == 4 else 'Sandstone', (True, True))
        p.solido(-1.5, 0.9, -18.4, 1.5, 2.2, -16.2)
        p.k.rings([[(math.sin(math.tau * j / 20) * r, h, -17.3 + math.cos(math.tau * j / 20) * r) for j in range(20)] for r, h in ((0.34, 2.22), (0.14, 2.4), (0.14, 2.52), (0.52, 2.76), (0.58, 2.86), (0.48, 2.84), (0.1, 2.66))], 'AgedGold', (True, True), True)
        bola(p.g, (0, 3.0, -17.3), 0.24, 'LumeTeal', 2, liso=True)
        for i, (x, z, rx, rz, h) in enumerate(((14, 4, 4, 8, 6.9), (-14, -2, 4, 9, 7.2), (-10, 22, 4, 4, 4.4), (11.5, 23, 4, 5, 5.2), (-9, -22, 6, 5, 5.5), (12, -17, 4, 6, 6.6))):
            with bloco('areia').frame(0, -6, 0) as a: duna(a, x, z, rx, rz, h, i + 2)
        for i, (x, z) in enumerate(((6.9, 9.6), (3.4, 10.6), (-2.4, 4.4), (2.8, -0.4))): bola(b.k, (x, -0.45, z), 0.42 + 0.1 * i, 'Sandstone', 1, 0.16, i + 1, (1, 0.7, 1.2))
    o.depois.append(ruina)
    cri.caixa_saque('tesouro_final', 'l', -14.6)
    cri.encosta('sarcofago', 'o', -14.6)
    cri.saque(3.5, -17.8, 'Gold')
    cri.saque(-1.0, -12, 'Gold')
    san.caixa_saque('tesouro', 'l', -17.4)
    san.saque(4.6, -11.2, 'Church')
    san.saque(-4.4, -12, 'Church')
    for x in (-5.2, 5.2): san.encosta('tocha_parede', 's', x, 2.0)
    for x, y, z, k, f in ((0, 4, -16, 'LumeTeal', 2.4), (0, 3.6, -12, 'TorchGlow', 2.2), (0, -2.6, -14.6, 'HotSpark', 2.4), (4, -0.9, -17, 'TorchGlow', 2.4), (0, -2.6, -22, 'HotSpark', 3.0), (0, 3.4, -5.2, 'TorchGlow', 2.2), (0, 2.5, 16.5, 'TorchGlow', 1.8)): o.luzes.append((None, x, y, z, k, 12, f))
    for x, z, g in ((-1.6, -6.5, 0), (1.6, -7.4, 0)): o.posto(x, z, g, 'bicho', 14, y=1.0)
    san.posto(2.6, -13.4, 0, 'bicho', 10)
    terr.saque(8, -6, 'Outdoor')
    patio.saque(-5.5, 10.4, 'Outdoor')
    desce_agua(o, 0, 16, 0, -0.6, ate=-2.4, w=5, cor='Sandstone', lado='SandstoneDark', guarda=False)
    o.ponto(None, 'veiculo', 'barco', 0, 0, 30, 180)
    jardim(o, [(12.5, -5.9, -14), (-15, -5.9, 14), (15, -5.9, 18), (-3, -5.9, -26), (4, -5.9, -25), (-9, -5.9, -28)], 'fundo', 1.2, 2)
    cabo_guia(o, [(0, -0.3, -28), (1.5, -2.0, -20.8), (1.6, -1.6, -14)], 'HotSpark')
    boia_de_marca(o, 0, -28.5, 0, 'JumpOrange', -6)
    olhares(o, ('chegada', (17, 4.5, 33), (0, 3.2, 6), 24), ('mar', (-28, 3, -18), (0, 3, -6), 26), ('avenida', (0, 2.2, 30), (0, 3.4, 10), 20), ('patio', (2.6, 2.4, 11.6), (-1, 3, -10), 20), ('santuario', (0, 3.2, -10.4), (0, 2.6, -18), 20), ('cripta', (4.8, -0.8, -10.6), (-2, -2.2, -18), 20), ('esfinge', (1.2, 2.9, -2.4), (4.2, 2.8, -6), 24))
    o.termina()


if __name__ == '__main__': templo_raso()
