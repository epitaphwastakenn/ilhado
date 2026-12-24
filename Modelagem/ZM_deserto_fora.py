from ZM_deserto_fundo import *


@P.peca
def letreiro_grande(p, rng, texto='INSTITUTO MERIDIANO', h=0.8, cor='SteelGrayDark', fundo=0.09, lateral='MetalDark', faltam=()):
    x = None
    larguras = []
    for c in texto: larguras.append(0.45 * h if c == ' ' else P.letras(c, 0.03)[2] * h / 0.7 + 0.13 * h)
    total = sum(larguras) - 0.13 * h
    u = total / 2
    for i, (c, w) in enumerate(zip(texto, larguras)):
        if c != ' ' and i not in faltam:
            verts, faces, larg, _ = P.letras(c, 0.03)
            s = h / 0.7
            torto = 0.0 if i % 7 else 0.0
            frente = [p.k.vert((u - a * s, (b - 0.35) * s, fundo)) for a, b in verts]
            tras = [p.k.vert((u - a * s, (b - 0.35) * s, 0.0)) for a, b in verts]
            conta = {}
            for f in faces:
                g = p.k.bm.faces.new([frente[q] for q in f][::-1])
                g.material_index = p.k.slot(cor)
                for a, b in zip(f, f[1:] + f[:1]): conta[(a, b)] = 1
            for a, b in conta:
                if (b, a) in conta: continue
                g = p.k.bm.faces.new([frente[a], frente[b], tras[b], tras[a]])
                g.material_index = p.k.slot(lateral)
        u -= w


@P.peca
def ar_condicionado(p, rng, w=1.8, d=1.2, h=1.0, cor='SteelGrayLight'):
    p.bloco(-w / 2 + 0.1, 0, -d / 2 + 0.1, w / 2 - 0.1, 0.12, d / 2 - 0.1, 'MetalDark')
    p.bloco(-w / 2, 0.12, -d / 2, w / 2, h, d / 2, cor, 0.03)
    for s in (-1, 1):
        p.torno([(0.36, h - 0.01), (0.36, h + 0.09), (0.31, h + 0.09), (0.31, h + 0.02)], 'MetalPlateDark', 14, (s * w * 0.24, 0, 0), liso=False)
        for k in range(3):
            with p.frame(s * w * 0.24, h + 0.05, 0, k * 60 + 15 * s): p.bloco(-0.3, 0, -0.05, 0.3, 0.012, 0.05, 'MetalDark')
    for i in range(5): p.bloco(-w / 2 + 0.12, 0.26 + i * 0.12, d / 2 - 0.004, w / 2 - 0.12, 0.31 + i * 0.12, d / 2 + 0.02, 'MetalPlateDark')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@P.peca
def torre_ar(p, rng, w=2.4, h=3.6, cor='Concrete', faixa='JumpOrange'):
    p.bloco(-w / 2, -0.25, -w / 2, w / 2, h - 0.9, w / 2, cor, 0.05)
    p.bloco(-w / 2 - 0.02, h - 1.35, -w / 2 - 0.02, w / 2 + 0.02, h - 1.15, w / 2 + 0.02, faixa)
    p.bloco(-w / 2 + 0.16, h - 0.9, -w / 2 + 0.16, w / 2 - 0.16, h - 0.2, w / 2 - 0.16, 'Black')
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.12) - 0.12, h - 0.92, sz * (w / 2 - 0.12) - 0.12, sx * (w / 2 - 0.12) + 0.12, h - 0.18, sz * (w / 2 - 0.12) + 0.12, cor)
    for i in range(4):
        y = h - 0.82 + i * 0.17
        for s in (-1, 1):
            with p.frame(0, y, s * (w / 2 - 0.12), 0, s * 32): p.bloco(-w / 2 + 0.24, -0.008, -0.1, w / 2 - 0.24, 0.008, 0.1, 'MetalPlateDark')
            with p.frame(s * (w / 2 - 0.12), y, 0, 90, s * 32): p.bloco(-w / 2 + 0.24, -0.008, -0.1, w / 2 - 0.24, 0.008, 0.1, 'MetalPlateDark')
    p.bloco(-w / 2 - 0.14, h - 0.2, -w / 2 - 0.14, w / 2 + 0.14, h, w / 2 + 0.14, 'ConcreteDark', 0.04)
    p.solido(-w / 2, -0.25, -w / 2, w / 2, h, w / 2)


@P.peca
def poste_luz(p, rng, h=5.0, aceso=False, cor='MetalPlateDark'):
    p.torno([(0.16, -0.3), (0.16, 0.25), (0.085, 0.4), (0.06, h - 0.3)], cor, 8)
    p.cano([(0, h - 0.35, 0), (0, h, 0.1), (0, h + 0.05, 0.9)], 0.045, cor, 7, 0.2)
    p.bloco(-0.13, h - 0.03, 0.75, 0.13, h + 0.1, 1.45, 'MetalDark', 0.03)
    p.bloco(-0.09, h - 0.05, 0.85, 0.09, h - 0.026, 1.38, 'Flash' if aceso else 'EyeWhite', em='g' if aceso else 'k')
    p.solido(-0.1, 0, -0.1, 0.1, 3, 0.1)
    if aceso: p.luz(0, h - 0.4, 1.1, 'Flash', 12, 2.2, 0.72, 5)


@P.peca
def mastro(p, rng, h=7.0, bandeira='JumpOrange'):
    p.torno([(0.28, -0.3), (0.28, 0.12), (0.2, 0.18)], 'ConcreteDark', 10, liso=False)
    p.torno([(0.05, 0.15), (0.035, h)], 'MetalLight', 8)
    p.bola((0, h + 0.05, 0), 0.08, 'Brass', 0)
    if bandeira: p.folha([[(0.05 + 1.3 * u, h - 0.2 - 0.75 * v - 0.75 * u - 0.05 * math.sin(u * 5), 0.12 * math.sin(u * 6 + v * 2)) for v in (0, 0.5, 1)] for u in (0, 0.25, 0.5, 0.75, 1.0)], bandeira, 0.012)


@P.peca
def antena(p, rng, h=6.0):
    for i in range(3):
        a = math.tau * i / 3
        p.cano([(math.cos(a) * 0.45, 0, math.sin(a) * 0.45), (math.cos(a) * 0.12, h, math.sin(a) * 0.12)], 0.035, 'HullRed', 5)
    for k in range(7):
        y0, y1 = h * k / 7, h * (k + 1) / 7
        r0, r1 = 0.45 - 0.33 * k / 7, 0.45 - 0.33 * (k + 1) / 7
        for i in range(3):
            a, b = math.tau * i / 3, math.tau * (i + 1) / 3
            p.cano([(math.cos(a) * r0, y0, math.sin(a) * r0), (math.cos(b) * r1, y1, math.sin(b) * r1)], 0.016, 'EyeWhite' if k % 2 else 'HullRed', 4)
    p.torno([(0.14, h - 0.04), (0.14, h + 0.02), (0.02, h + 0.04), (0.012, h + 1.4)], 'MetalLight', 6)
    p.bola((0, h + 1.42, 0), 0.07, 'Red', 0, 'g')
    p.cano([(0, h * 0.72, 0), (0.12, h * 0.72, 0.2)], 0.09, 'MetalPlateDark', 6)
    with p.frame(0.1, h * 0.72, 0.1, 30, -10): p.torno([(0.05, 0.12), (0.1, 0.14), (0.42, 0.34), (0.44, 0.34), (0.12, 0.1), (0.05, 0.08)], 'EyeWhite', 14, eixo='z')


@P.peca
def folha_correr(p, rng, w=3.6, h=5.5, cor='JumpOrange'):
    p.bloco(-w / 2, 0.04, -0.06, w / 2, h, 0.06, cor)
    n = 8
    for i in range(n): p.bloco(-w / 2 + (i + 0.3) * w / n, 0.1, 0.055, -w / 2 + (i + 0.7) * w / n, h - 0.06, 0.1, cor)
    for y in (0.12, h * 0.5, h - 0.1): p.bloco(-w / 2 + 0.01, y - 0.09, 0.09, w / 2 - 0.01, y + 0.09, 0.125, 'MetalPlateDark')
    for s in (-1, 1):
        p.bloco(s * w * 0.32 - 0.07, h - 0.02, -0.03, s * w * 0.32 + 0.07, h + 0.42, 0.03, 'MetalDark')
    p.solido(-w / 2, 0.04, -0.08, w / 2, h, 0.12)


def fora():
    g = 'fora_detalhes'
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    atual[0] = g
    k = kit('malha', 'casca')
    z = 36.4
    P.catalogo['letreiro_grande'](0, 5.82, z + 0.004, 0, texto='INSTITUTO MERIDIANO', h=0.74)
    P.emblema(13.4, 3.35, 35.404, 0, r=0.5, cor='SteelGrayDark')
    k.box((0, 3.62, 37.7), (6.0, 0.26, 2.7), 'PlasterCream', bevel=0.04, solid=True)
    k.box((0, 3.62, 39.08), (6.06, 0.34, 0.1), 'JumpOrange', bevel=0.02)
    for s in (-1, 1): coluna(k, s * 2.6, 38.6, -0.2, 3.5, 0.32, 'Concrete', 'ConcreteDark')
    spot('luz', 0, 3.2, 38.0, 72, (8, 1.8, 5), 'Flash')
    for x, z_, a, on in ((-4.6, 41.2, 90, True), (4.8, 44.6, 270, False), (-4.8, 48.6, 90, False), (24.0, 21.4, 180, True)): poste_luz(x, altura_chao(x, z_), z_, a, aceso=on)
    for i, x in enumerate((8.2, 9.8, 11.4)): mastro(x, altura_chao(x, 42.4), 42.4, 20 * i, seed=i, bandeira=(None, 'JumpOrange', None)[i])
    y = altura_chao(-10.6, 45.6)
    with kit('malha', g).frame(-10.6, y + 1.3, 45.6, 28, 0, 14):
        kk = kit('malha', g)
        for a, q in ((0, 1.0), (60, 0.985), (120, 0.97)):
            with kk.frame(0, 0, 0, a): P.anel_solto(kk, 2.3 * q, 0.26, 0.09, 'Rust')
        with kk.frame(0, 0, 0, 0, 90): P.anel_solto(kk, 2.5, 0.32, 0.09, 'Brass')
        kk.blob((0, 0, 0), 0.5, 'JumpOrange', 2, 0, 1, True)
        kk.tube((0, -2.5, 0), (0, 2.6, 0), 0.05, None, 8, 'Rust')
        kk.solid(kk.m, [(sx * 0.4, sy * 0.4, sz * 0.4) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
    for x, z_, a, m, c, d in ((17.6, 43.6, 14, 'carro', 'ClothBlue', 0), (21.4, 41.4, 24, 'picape', 'EyeWhite', 1), (13.6, 46.6, 196, 'carro', 'ClothRed', 0)): P.carro_queimado(x, altura_chao(x, z_) - 0.04, z_, a, seed=int(x), modelo=m, cor=c, queimado=False, detalhe=0.4, batida=0.0, falta=((d, 1),))
    P.mala(2.4, altura_chao(2.4, 43.2), 43.2, 40, seed=5)
    P.mala(-2.2, altura_chao(-2.2, 46.0), 46.0, 110, seed=6, cor='ClothNavy', estado='aberta')
    P.esqueleto(1.6, altura_chao(1.6, 45.0), 45.0, 160, seed=81, roupa='jaleco', pose='bracos')
    for x, z_, yy, a in ((3.8, 27.0, 6.15, 0), (-4.6, 25.4, 6.15, 90), (14.0, 30.4, 4.0, 0), (30.0, 12.4, 8.6, 90), (38.6, -4.6, 8.6, 0), (-15.0, 29.0, 4.4, 0)): ar_condicionado(x, yy, z_, a, seed=int(x))
    antena(40.6, 8.6, 13.6, 0)
    for x, z_, h in ((-25.6, -24.8, 3.4), (-20.8, -1.6, 3.0), (24.0, -18.6, 3.2), (-31.6, 18.4, 3.6), (22.0, 4.0 - 14.4, 2.6)): torre_ar(x, altura_chao(x, z_), z_, 0, h=h, seed=int(h * 10))
    for s, x in ((-1, 28.2), (1, 39.8)): folha_correr(x, 0.12, 17.63, 0, seed=s + 2, h=5.6)
    k.box((34.0, 6.02, 17.495), (16.2, 0.16, 0.23), 'MetalDark', bevel=0.02)
    P.catalogo['letreiro_grande'](34.0, 7.45, 17.404, 0, texto='CARGA 2', h=1.1, cor='EyeWhite', lateral='SteelGrayDark')
    for x in (24.2, 42.8):
        for zz in (17.42,): k.box((x, 4.0, zz), (0.5, 9.6, 0.24), 'SandstoneDark', bevel=0.03)
    for zz in (-6.0, 0.0, 6.0, 12.0): k.box((43.42, 4.0, zz), (0.24, 9.6, 0.5), 'SandstoneDark', bevel=0.03)
    for zz in (0.6, 6.0, 12.0): k.box((23.58, 4.0, zz), (0.24, 9.6, 0.5), 'SandstoneDark', bevel=0.03)
    for x in (28.4, 33.5, 38.6): k.box((x, 4.0, -10.42), (0.5, 9.6, 0.24), 'SandstoneDark', bevel=0.03)
    for x in (-9.0, 9.0): k.box((x, 2.9, 36.42), (0.5, 7.4, 0.2), 'Concrete', bevel=0.03)
    for i, (x, z_, a) in enumerate(((-48.6, -9.2, 60), (-47.4, 2.6, 120), (-40.6, 3.6, 170), (-36.0, -9.8, 20))): P.barreira_concreto(x, altura_chao(x, z_) - 0.05, z_, a, seed=i, quebrada=i == 2)
    P.placa(-49.2, altura_chao(-49.2, -2.6) - 0.05, -2.6, 270, texto='SOLO INSTÁVEL', simbolo='atencao', cor='Hazard', letra='Black', montagem='poste')
    P.cone(-48.0, altura_chao(-48.0, -7.0), -7.0, 0, seed=1)
    P.cone(-47.6, altura_chao(-47.6, 0.6), 0.6, 0, seed=2, caido=True)
    spot('luz', -11.4, 3.2, -34.9, 30, (7, 1.6, 2), 'Fire')
    for i, (x, z_) in enumerate(((-4.0, -39.8), (19.4, -30.0), (-37.6, -21.0), (6.4, 1.8), (-27.6, 33.6))): kit('malha', g).rock(x, altura_chao(x, z_) + 0.05, z_, 0.9 + 0.35 * (i % 3), ('RedRock', 'Sandstone', 'RedRockDark')[i % 3], 60 + i)


def altura_chao(x, z):
    d = max(longe(x, z), math.hypot(x, z) - 48.2)
    if d > 7.6: return 0.0
    return max(0.0, terreno_[0](x, z) * (1 - step(4.6, 7.0, d)) - 0.5 * step(5.6, 7.6, d))


terreno_, medidor_ = [None], [None]


def longe(x, z): return medidor_[0](x, z)


ordem.append(fora)
