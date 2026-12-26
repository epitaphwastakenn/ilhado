from ABISMO_flora_cristais import *


def liquens(b, pontos, seed, lume='LumeTeal'):
    for k, (p, n, r) in enumerate(pontos):
        n = uni(n)
        x = uni(np.cross(n, v3(0.2, 0.1, 1)))
        y = np.cross(x, n)
        m = 6
        ids = [v3(p) + n * 0.012 + (x * math.cos(math.tau * s / m) + y * math.sin(math.tau * s / m)) * r * (0.7 + 0.5 * sorte(k, s, seed)) for s in range(m)]
        t = np.cross(ids[1] - ids[0], ids[2] - ids[0]) @ n
        b.face(ids if t > 0 else ids[::-1], mistura(lume, 'CavernMoss', 0.45), 0.42, lume)


def rochedo(b, seed=1, lista=((2.0, 1.25, 1.7, 0, 0, 0.55), (1.0, 0.8, 0.95, 1.9, 0.7, 0.2), (0.7, 0.5, 0.65, -1.5, 1.1, 0.12)), musgo=0.95, tons=('CavernRockLight', 'CavernRock', 'CavernRockDark'), cortes=14, afina=0.12):
    b.lume = 'LumeTeal'
    cor = rocha(seed, *tons, musgo)
    for k, (sx, sy, sz, x, z, y) in enumerate(lista):
        if b.nivel == 2 and k > 1: continue
        pts = b.pedra((x, y, z), (sx, sy, sz), cor, seed * 11 + k, b.lados(cortes, 10, 7), 0.42, afina)
        b.casco(pts[:60])
    if b.nivel == 0 and musgo:
        pr = []
        for k in range(5):
            sx, sy, sz, x, z, y = lista[k % len(lista)]
            a = k * ouro + seed
            d = uni(v3(math.cos(a), 0.35, math.sin(a)))
            pr.append((v3(x, y, z) + d * v3(sx, sy, sz) * 0.93, d, 0.09 + 0.1 * sorte(k, seed)))
        liquens(b, pr[:0], seed)
    sx, sy, sz, x, z, y = lista[0]
    b.info.update(tronco=round(max(math.hypot(q[3], q[4]) * 0.55 + max(q[0], q[2]) * 0.9 for q in lista), 2))


def laje(b, seed=1, L=3.4, camadas=4):
    cor = rocha(seed, 'CavernRockLight', 'CavernRock', 'CavernRockDark', 0.85)
    y = -0.3
    for k in range(camadas):
        f = 1 - 0.17 * k
        h = 0.34 + 0.2 * sorte(k, seed)
        pts = b.pedra((0.25 * math.sin(k * 2.1 + seed), y + h * 0.5, 0.2 * math.cos(k * 1.7)), (L * 0.55 * f, h * 0.62, L * 0.4 * f), cor, seed * 5 + k, b.lados(11, 8, 6), 0.62)
        b.casco(pts[:60])
        y += h * 0.86
    b.info.update(tronco=round(L * 0.52, 2))


def estalagmite(b, seed=1, lista=((3.2, 0.62, 0, 0), (2.0, 0.42, 1.0, 0.35), (1.3, 0.32, -0.8, 0.5), (0.8, 0.24, 0.2, -0.85)), lume='LumeCyan'):
    b.lume = lume
    for k, (H, r, x, z) in enumerate(lista):
        if b.nivel == 2 and k > 2: continue
        antes = len(b.polis)
        n = b.lados(11, 7, 4)
        lados = b.lados(10, 7, 5)
        o = v3(x, 0, z)
        torto = v3(math.cos(seed + k), 0, math.sin(seed + k)) * H * 0.04
        rodas = []
        for i in range(n):
            t = i / (n - 1)
            y = -0.35 * r * 2 + (H + 0.35 * r * 2) * t
            onda_ = 1 + (0.13 if b.nivel < 2 else 0) * (1 if i % 2 else -0.4) * (1 - t)
            raio = r * (1.25 * (1 - t) ** 1.15 + 0.10 * (1 - t * 0.7)) * onda_ * (1 + 0.55 * max(0, 1 - t * 7))
            rodas.append([b.ponto(o + torto * math.sin(t * 3) + v3(math.cos(math.tau * (s + 0.5 * (i % 2)) / lados) * raio * (1 + 0.14 * (sorte(s, seed, k) - 0.5)), y, math.sin(math.tau * (s + 0.5 * (i % 2)) / lados) * raio)) for s in range(lados)])

        def cor(u, v, c, nn, H=H, k=k):
            q = mistura('CavernRock', 'CavernRockLight', 0.75 * sobe(0.0, 0.6, u) + 0.3 * (sorte(round(u * n), k, seed) - 0.5))
            q = mistura(q, 'CastleStoneLight', 0.55 * sobe(0.45, 1.0, u))
            return mistura(q, 'CavernMossDark', 0.7 * sobe(0.22, 0.0, u))

        b.liga(rodas, cor, lambda u, v, p, nn: 0.0)
        b.tampa(rodas[-1], mistura('CavernRockLight', lume, 0.5), 0.75, None, False, o + torto * math.sin(3) + v3(0, H + r * 0.12, 0), (1, 0))
        if b.nivel == 0 and H > 1.0:
            toca = b.pele(antes)
            for j in range(3):
                a = j * 2.1 + k + seed
                pts = []
                for i in range(9):
                    t = 0.985 - i * 0.075
                    an = a + 0.22 * math.sin(i * 0.8 + j)
                    hit = toca(o + torto * math.sin(t * 3) + v3(0, H * t, 0), v3(math.cos(an), 0, math.sin(an)), 0.012 + 0.008 * r)
                    if hit: pts.append(hit[0])
                if len(pts) > 3: b.fita(pts, lambda u, r=r: r * 0.12 * (1 - u) + 0.004, 'LumeWhite', lambda u, v, p, nn: 0.8 * (1 - u) ** 1.2, None, lambda u, a=a: v3(math.cos(a), 0.3, math.sin(a)), True)
        b.casco([o + v3(math.cos(math.tau * s / 7) * r * f, y, math.sin(math.tau * s / 7) * r * f) for s in range(7) for y, f in ((-0.2, 1.5), (H * 0.45, 0.72))] + [o + torto * math.sin(3) + v3(0, H, 0)])
    H = lista[0][0]
    b.info.update(tronco=round(lista[0][1] * 1.5 + 0.35 * max(math.hypot(q[2], q[3]) for q in lista), 2), luz=dict(raio=round(1.2 + H * 0.35, 2), forca=0.22, tom=lumes.index(lume)))


def minerio(b, seed=1, tipo='pedra', s=(0.95, 0.72, 0.88)):
    b.lume = 'LumeCyan'
    cor = rocha(seed, 'CavernRockLight', 'CavernRock', 'CavernRockDark', 0.55 if tipo == 'pedra' else 0.25)
    pts = b.pedra((0, s[1] * 0.42, 0), s, cor, seed * 13, b.lados(14, 9, 7), 0.4, 0.1)
    toca = b.pele(0)
    b.casco(pts[:60])
    if b.nivel < 2:
        for k in range(2):
            a = k * 2.6 + seed
            w = 0.34 + 0.12 * sorte(k, seed)
            b.pedra((math.cos(a) * s[0] * 1.02, w * 0.3, math.sin(a) * s[2] * 1.02), (w, w * 0.7, w * 0.9), cor, seed * 17 + k, 8)
    if tipo == 'metal':
        n = b.lados(12, 7, 4)
        for k in range(n):
            a = k * ouro + 0.3 * sorte(k, seed)
            y = 0.86 - 0.78 * k / max(1, n - 1)
            r = math.sqrt(max(0.05, 1 - y * y))
            d = v3(math.cos(a) * r, y, math.sin(a) * r)
            w = 0.12 + 0.06 * sorte(k, seed, 2)
            hit = toca((0, s[1] * 0.42, 0), d * v3(*s), -w * 0.12)
            if hit is None: continue
            p = hit[0]
            b.pedra(p, (w, w * 0.85, w * 1.15), 'Gold' if k % 3 == 0 else 'MetalLight' if k % 3 == 1 else 'Rust', seed + k * 5, 5, 0.3)
    elif b.nivel == 0:
        for k in range(3):
            a = k * 2.3 + seed
            b.cristal((math.cos(a) * s[0] * 0.8, s[1] * 0.25, math.sin(a) * s[2] * 0.8), (math.cos(a), 0.9, math.sin(a)), 0.24, 0.05, mistura('LumeBlue', 'LumeCyan', 0.4), lambda u, v, p, nn: 0.2 + 0.5 * u, None, 5, 0.4, 0, 0.1, k, 1.0, 0.08)
    b.info.update(tronco=round(s[0] * 1.25, 2))


def cascalho(b, seed=1, n=11, R=0.7):
    n = b.lados(n, n - 4, 4)
    for k in range(n):
        a, f = k * ouro + seed, math.sqrt((k + 0.4) / n)
        w = 0.045 + 0.1 * sorte(k, seed) ** 2.2
        b.pedra((math.cos(a) * R * f, w * 0.12, math.sin(a) * R * f), (w * (1.0 + 0.5 * sorte(k, 5)), w * 0.62, w * (0.8 + 0.4 * sorte(k, 6))), rocha(seed + k, musgo=0.45), seed + k * 3, 9, 0.2)


def tambor(b, r=0.62, h=1.1, seed=1, canal=16):
    n = b.lados(canal, 10, 6)
    f = lambda s: r * (1 - (0.07 if s % 2 else 0.0) * (1 if b.nivel == 0 else 0))
    rodas = [[b.ponto((math.cos(math.tau * s / n) * f(s) * k, y, math.sin(math.tau * s / n) * f(s) * k)) for s in range(n)] for y, k in ((-h / 2, 0.93), (-h / 2 + 0.05, 1.0), (h / 2 - 0.05, 1.0), (h / 2, 0.93))]
    cor = lambda u, v, c, nn: mistura(mistura('CastleStone', 'CastleStoneDark', 0.25 + 0.5 * (round(v * n - 0.5) % 2) + 0.2 * sorte(round(v * n), seed)), 'CavernMoss' if sorte(c[0], c[2]) > 0.5 else 'CavernMossDark', 0.85 * sobe(0.45, 0.95, nn[1] + 0.35 * ruido(c[0] * 2, c[1] * 2, c[2] * 2, seed)))
    b.liga(rodas, cor)
    b.tampa(rodas[0], cor, 0.0, None, True)
    b.tampa(rodas[-1], cor)
    b.casco([v3(math.cos(math.tau * s / 8) * r, y, math.sin(math.tau * s / 8) * r) for s in range(8) for y in (-h / 2, h / 2)])


def capitel(b, r=0.62, seed=1):
    cor = lambda u, v, c, nn: mistura(mistura('CastleStoneLight', 'CastleStone', 0.4 * sorte(c[0], c[1], c[2], seed)), 'CavernMossDark', 0.6 * sobe(0.6, 1.0, nn[1]))
    n = b.lados(12, 8, 6)
    rodas = [[b.ponto((math.cos(math.tau * s / n) * r * k, y, math.sin(math.tau * s / n) * r * k)) for s in range(n)] for y, k in ((-0.42, 0.95), (-0.36, 1.1), (-0.28, 0.98), (0.05, 1.28))]
    b.liga(rodas, cor)
    b.tampa(rodas[0], cor, 0.0, None, True)
    w = r * 1.42
    q = [[b.ponto((x * w * k, y, z * w * k)) for x, z in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for y, k in ((0.03, 0.94), (0.08, 1.0), (0.24, 1.0), (0.28, 0.95))]
    b.liga(q, cor)
    b.tampa(q[0], cor, 0.0, None, True)
    b.tampa(q[-1], cor)
    b.casco([v3(x * w, y, z * w) for x in (-1, 1) for z in (-1, 1) for y in (0.05, 0.27)] + [v3(math.cos(math.tau * s / 6) * r, -0.4, math.sin(math.tau * s / 6) * r) for s in range(6)])


def coluna(b, tipo='caida', seed=1):
    b.lume = 'TorchGlow'
    if tipo == 'caida':
        x = -3.1
        for k in range(4):
            h = 1.35 - 0.18 * sorte(k, seed)
            with b.em((x + h / 2, 0.5 - 0.06 * k, 0.28 * math.sin(k * 1.9 + seed)), 6 * math.sin(k * 2.3), 0, 90 + 3 * math.sin(k)): tambor(b, 0.62 - 0.015 * k, h, seed + k)
            x += h + 0.16 + 0.3 * sorte(k, seed, 2)
        with b.em((x + 0.75, 0.52, 0.5), 25, 0, 62): capitel(b, 0.6, seed)
        for k in range(b.lados(5, 3, 0)): b.pedra((-2.8 + k * 1.4, 0.05, 1.0 - 0.3 * (k % 2) * 7), (0.24, 0.16, 0.2), 'CastleStoneDark', seed + k, 7)
        b.info.update(tronco=0.7, comprimento=7.2)
    elif tipo == 'quebrada':
        w = 0.98
        base = lambda u, v, c, nn: mistura(mistura('CastleStone', 'CastleStoneDark', 0.3 + 0.5 * sorte(c[0], c[1], c[2])), 'CavernMoss', 0.7 * sobe(0.5, 1.0, nn[1]))
        q = [[b.ponto((x * w * k, y, z * w * k)) for x, z in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for y, k in ((-0.7, 1.0), (0.26, 1.0), (0.32, 0.94))]
        b.liga(q, base)
        b.tampa(q[-1], base)
        b.casco([v3(x * w, y, z * w) for x in (-1, 1) for z in (-1, 1) for y in (-0.5, 0.3)])
        y = 0.32
        for k in range(3):
            h = 0.95 - 0.1 * k
            with b.em((0.03 * k, y + h / 2, 0.02 * k), k * 17, 1.5 * k, 0): tambor(b, 0.62 - 0.015 * k, h, seed + k)
            y += h
        n = b.lados(16, 10, 6)
        aro = [b.ponto((0.06 + math.cos(math.tau * s / n) * 0.56, y - 0.02, 0.05 + math.sin(math.tau * s / n) * 0.56)) for s in range(n)]
        dente = [b.ponto((0.06 + math.cos(math.tau * s / n) * 0.42, y + 0.12 + 0.55 * max(0, ruido(math.cos(math.tau * s / n) * 1.6, math.sin(math.tau * s / n) * 1.6, seed)), 0.05 + math.sin(math.tau * s / n) * 0.42)) for s in range(n)]
        b.liga([aro, dente], base)
        b.tampa(dente, base, 0.0, None, False, (0.06, y + 0.1, 0.05))
        with b.em((1.75, 0.34, 0.8), 40, 0, 84): tambor(b, 0.58, 0.8, seed + 9)
        b.info.update(tronco=1.35)
    b.info.setdefault('copa', 1.5)


def arcoRuina(b, seed=1, vao=3.6, H=4.6):
    pedra = lambda u, v, c, nn: mistura(mistura('CastleStone', 'CastleStoneDark', 0.7 * sorte(round(c[0] * 1.3), round(c[1] * 1.9), round(c[2]), seed)), 'CavernMoss' if sorte(c[0], c[2]) > 0.5 else 'CavernMossDark', 0.9 * sobe(0.45, 0.95, nn[1] + 0.3 * ruido(c[0], c[1], c[2], seed)))

    def bloco(c, s, giro=0.0, inclina=0.0):
        with b.em(c, giro, 0, inclina):
            x, y, z = (q / 2 for q in s)
            e = 0.045
            q = [[b.ponto((sx * (x - f), yy, sz * (z - f))) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for yy, f in ((-y, e), (-y + e, 0), (y - e, 0), (y, e))] if b.nivel == 0 else [[b.ponto((sx * x, yy, sz * z)) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for yy in (-y, y)]
            b.liga(q, pedra)
            b.tampa(q[0], pedra, 0.0, None, True)
            b.tampa(q[-1], pedra)

    for lado in (-1, 1):
        y = -0.6
        k = 0
        alto = H * (0.62 if lado < 0 else 0.62)
        while y < alto:
            h = 0.5 + 0.12 * sorte(k, lado, seed)
            bloco((lado * (vao / 2 + 0.45) + 0.03 * math.sin(k * 3), y + h / 2, 0.02 * math.cos(k * 2)), (0.95 - 0.02 * k, h * 0.98, 0.9), 3 * math.sin(k * 1.7))
            y += h
            k += 1
        b.casco([v3(lado * (vao / 2 + 0.45) + sx * 0.48, yy, sz * 0.46) for sx in (-1, 1) for sz in (-1, 1) for yy in (-0.6, alto)])
    n = 9
    c = v3(0, H * 0.62, 0)
    for k in range(n):
        a = math.pi * (k + 0.5) / n
        if k in (5, 6) and seed % 2: continue
        r = vao / 2 + 0.42
        p = c + v3(math.cos(a) * r, math.sin(a) * r * 0.92, 0)
        bloco(tuple(p), (math.pi * r / n * 1.02, 0.78, 0.84), 0, math.degrees(a) - 90)
    if seed % 2:
        for k in range(3): bloco((0.3 - k * 0.9, 0.22, 1.2 + 0.4 * k), (0.62, 0.6, 0.8), 35 * k + 10, 14 * k)
    b.casco([c + v3(math.cos(a) * r, math.sin(a) * r * 0.92, z) for a in ((0.7, 1.1, 1.571, 2.0, 2.45) if not seed % 2 else (1.9, 2.2, 2.6, 3.0)) for r in (vao / 2 + 0.05, vao / 2 + 0.85) for z in (-0.42, 0.42)])
    b.lume = 'LumeCyan'
    b.info.update(tronco=round(vao / 2 + 1.0, 2), copa=round(vao / 2 + 1.0, 2))


def marco(b, seed=1, H=1.7):
    b.lume = 'TorchGlow'
    pedra = lambda u, v, c, nn: mistura(mistura('CastleStoneLight', 'CastleStoneDark', 0.25 + 0.5 * sorte(c[0], c[1], c[2], seed)), 'CavernMossDark', 0.75 * sobe(0.5, 0.0, c[1]) + 0.3 * sobe(0.7, 1.0, nn[1]))

    def bloco(y0, y1, w0, w1, z=1.0, cor=pedra, brilho=0.0):
        q = [[b.ponto((sx * w, y, sz * w * z)) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for y, w in ((y0, w0), (y1, w1))]
        b.liga(q, cor, brilho)
        b.tampa(q[0], cor, brilho, None, True)
        b.tampa(q[1], cor, brilho)

    bloco(-0.5, 0.16, 0.42, 0.4)
    bloco(0.16, 0.26, 0.33, 0.29)
    bloco(0.26, H * 0.62, 0.2, 0.17)
    bloco(H * 0.62, H * 0.68, 0.27, 0.31)
    for x, z in ((1, 1), (-1, 1), (-1, -1), (1, -1)):
        with b.em((x * 0.235, 0, z * 0.235)): bloco(H * 0.68, H * 0.92, 0.042, 0.042)
    bloco(H * 0.92, H * 0.965, 0.34, 0.36)
    q = [b.ponto((sx * 0.37, H * 0.965, sz * 0.37)) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
    b.tampa(q, 'CastleRoof', 0.0, None, False, (0, H * 1.2, 0))
    b.tubo([(0, H * 0.67, 0), (0, H * 0.76, 0)], 0.075, b.lados(7, 5, 4), 'MushroomCream', 0.35)
    b.bola((0, H * 0.815, 0), (0.05, 0.09, 0.05), 'Flash', 1.0, None, b.lados(6, 5, 4), 3, 1)
    b.halo((0, H * 0.82, 0), 1.15, 0.9)
    b.casco([v3(x * 0.4, y, z * 0.4) for x in (-1, 1) for z in (-1, 1) for y in (-0.4, 0.2)] + [v3(x * 0.33, H * 0.97, z * 0.33) for x in (-1, 1) for z in (-1, 1)])
    b.info.update(tronco=0.6, luz=dict(raio=5.2, forca=0.75, tom=lumes.index('TorchGlow')))


def elmo(b, seed=1, s=1.5):
    b.lume = 'HollowGlow' if 'HollowGlow' in lumes else 'LumeCyan'
    pedra = lambda u, v, c, nn: mistura(mistura('CastleStoneLight', 'CastleStoneDark', 0.2 + 0.4 * sorte(c[0], c[1], c[2], seed)), 'CavernMoss' if sorte(c[0], c[2]) > 0.5 else 'CavernMossDark', 0.95 * sobe(0.55, 1.0, nn[1] + 0.35 * ruido(c[0] * 1.2, c[1], c[2] * 1.2, seed)))
    with b.em((0, s * 0.55, 0), 20, -16, 13, s):
        n = b.lados(14, 10, 7)
        perfil = [(-0.75, 0.62), (-0.62, 0.7), (-0.2, 0.66), (0.25, 0.69), (0.62, 0.52), (0.84, 0.2)]
        frente = lambda a, y: 1 + (0.2 * max(0, math.sin(a)) ** 6 if -0.6 < y < 0.5 else 0)
        rodas = [[b.ponto((math.cos(math.tau * i / n) * r * 0.92, y, math.sin(math.tau * i / n) * r * frente(math.tau * i / n, y))) for i in range(n)] for y, r in perfil]
        b.liga(rodas, pedra)
        b.tampa(rodas[-1], pedra, 0.0, None, False, (0, 0.92, 0))
        b.tampa(rodas[0], pedra, 0.0, None, True)
        toca = b.pele(0)

        def fenda(a0, a1, y0, y1, y2, y3, partes=3):
            linhas = [[toca((0, y, 0), (math.sin(a0 + (a1 - a0) * i / partes), 0, math.cos(a0 + (a1 - a0) * i / partes)), 0.014) for i in range(partes + 1) for y in [ya + (yb - ya) * i / partes]] for ya, yb in ((y0, y1), (y3, y2))]
            if any(h is None for linha in linhas for h in linha): return
            for i in range(partes): b.face([linhas[0][i][0], linhas[0][i + 1][0], linhas[1][i + 1][0], linhas[1][i][0]], 'DeepBlack', 0.0, dupla=True)

        for x in (-1, 1):
            fenda(x * 0.1, x * 0.82, 0.06, 0.16, 0.29, 0.2)
            for k in range(b.lados(4, 2, 0)):
                a = x * (0.15 + 0.15 * k)
                fenda(a, a + x * 0.055, -0.16, -0.16, -0.48, -0.48, 1)
        crista = [(0, 0.5, 0.62), (0, 1.02, 0.42), (0, 1.2, 0.0), (0, 1.0, -0.5), (0, 0.45, -0.78)]
        dentro = [(0, 0.45, 0.52), (0, 0.78, 0.3), (0, 0.88, 0.0), (0, 0.74, -0.38), (0, 0.4, -0.6)]
        for x in (-0.05, 0.05):
            for i in range(4):
                q = [v3(crista[i]) + v3(x, 0, 0), v3(crista[i + 1]) + v3(x, 0, 0), v3(dentro[i + 1]) + v3(x, 0, 0), v3(dentro[i]) + v3(x, 0, 0)]
                b.face(q if np.cross(q[1] - q[0], q[2] - q[0])[0] * x > 0 else q[::-1], pedra)
        for i in range(4):
            q = [v3(crista[i]) + v3(-0.05, 0, 0), v3(crista[i]) + v3(0.05, 0, 0), v3(crista[i + 1]) + v3(0.05, 0, 0), v3(crista[i + 1]) + v3(-0.05, 0, 0)]
            b.face(q if np.cross(q[1] - q[0], q[2] - q[0]) @ v3(0, 1, 0.4 - 0.3 * i) > 0 else q[::-1], pedra)
        b.casco([v3(math.cos(math.tau * i / 8) * r * 0.95, y, math.sin(math.tau * i / 8) * r * 1.1) for i in range(8) for y, r in ((-0.72, 0.66), (0.25, 0.7), (0.8, 0.25))])
    b.info.update(tronco=round(s * 0.85, 2))


modelosRochas = {
    'rochedo_a': (rochedo, dict(), dict()),
    'rochedo_b': (rochedo, dict(seed=4, lista=((1.5, 2.1, 1.35, 0, 0, 1.1), (1.1, 1.0, 1.0, 1.5, -0.5, 0.35)), afina=0.3), dict()),
    'rochedo_c': (rochedo, dict(seed=8, lista=((3.2, 1.7, 2.5, 0, 0, 0.6), (1.6, 1.1, 1.5, 2.9, 1.3, 0.3), (1.2, 0.8, 1.1, -2.7, 1.2, 0.2), (0.8, 0.55, 0.8, 1.2, -2.6, 0.12))), dict()),
    'rochedo_d': (rochedo, dict(seed=13, lista=((1.9, 4.2, 1.6, 0, 0, 2.5), (1.6, 2.2, 1.5, 1.7, 0.4, 1.1), (1.2, 1.1, 1.2, -1.3, 1.0, 0.3)), afina=0.38), dict()),
    'laje_a': (laje, dict(), dict()),
    'laje_b': (laje, dict(seed=5, L=5.4, camadas=5), dict()),
    'estalagmite_a': (estalagmite, dict(), dict()),
    'estalagmite_b': (estalagmite, dict(seed=5, lista=((7.4, 1.25, 0, 0), (4.6, 0.85, 2.0, 0.8), (3.0, 0.62, -1.7, 1.1), (2.0, 0.5, 0.6, -1.9), (1.2, 0.36, -1.2, -1.2))), dict()),
    'estalagmite_c': (estalagmite, dict(seed=9, lista=((1.5, 0.34, 0, 0), (1.0, 0.27, 0.6, 0.25), (0.7, 0.2, -0.45, 0.4)), lume='LumeTeal'), dict()),
    'estalagmite_d': (estalagmite, dict(seed=12, lista=((12.5, 1.9, 0, 0), (7.0, 1.2, 2.9, 1.0), (4.0, 0.85, -2.4, 1.6), (3.0, 0.7, 0.4, -2.8))), dict()),
    'pedra_a': (minerio, dict(), dict()),
    'pedra_b': (minerio, dict(seed=6, s=(1.15, 0.52, 0.85)), dict()),
    'metal_a': (minerio, dict(seed=3, tipo='metal', s=(1.05, 0.82, 0.95)), dict()),
    'metal_b': (minerio, dict(seed=9, tipo='metal', s=(0.85, 1.02, 0.85)), dict()),
    'cascalho_a': (cascalho, dict(), dict(niveis=(0, 1))),
    'cascalho_b': (cascalho, dict(seed=7, n=7, R=1.2), dict(niveis=(0, 1))),
    'coluna_a': (coluna, dict(), dict()),
    'coluna_b': (coluna, dict(tipo='quebrada', seed=4), dict()),
    'ruina_a': (arcoRuina, dict(), dict()),
    'ruina_b': (arcoRuina, dict(seed=4, vao=4.4, H=5.6), dict()),
    'marco_a': (marco, dict(), dict()),
    'elmo_a': (elmo, dict(), dict()),
}


if __name__ == '__main__':
    alvo = pedido()
    modelos.clear()
    modelos.update(modelosRochas)
    lista = [n for n in modelos if not alvo or any(n.startswith(a) for a in alvo)]
    modela(lista)
    fotos(lista, 'r', 180.0)
