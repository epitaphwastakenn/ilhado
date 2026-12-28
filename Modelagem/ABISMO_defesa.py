from ABISMO_obra import *


def chama(b, x, y, z, s=1.0, camada='pv', seed=1):
    if camada == 'pv': chama(b, x, y - 0.03 * s, z, s * 0.42, 'g', seed)
    rng = random.Random(seed)
    k = getattr(b, camada)
    for r, h, cor, t in ((0.11, 0.36, 'Fire', 0.0), (0.07, 0.25, 'Flash', 0.4)):
        n = 5
        base = [(x + math.cos(math.tau * (i + t) / n) * r * s, y + 0.05 * s, z + math.sin(math.tau * (i + t) / n) * r * s) for i in range(n)]
        meio = [(x + math.cos(math.tau * (i + t + 0.2) / n) * r * 0.85 * s, y + h * 0.45 * s, z + math.sin(math.tau * (i + t + 0.2) / n) * r * 0.85 * s) for i in range(n)]
        k.rings([base, meio, [(x + rng.uniform(-0.02, 0.02) * s, y + h * s, z)] * n], cor, (True, False), True)


def tocha(b, x, y, z, yaw=0, alcance=9.0, acesa=True, seed=1):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'tocha', 0.2, -0.4, 0.3)
        k = b.d
        k.chapa([(-0.055, -0.46), (0.055, -0.46), (0.075, -0.34), (0.075, 0.0), (0.045, 0.07), (0, 0.11), (-0.045, 0.07), (-0.075, 0.0), (-0.075, -0.34)], 0.0, 0.026, 'MetalDark')
        for v in (-0.36, 0.0): k.cravo(0, v, 0.026, 0.02, 0.013, 'z', cor='AgedGoldDark')
        k.path([(0, -0.3, 0.02), (0, -0.31, 0.1), (0, -0.24, 0.17)], 0.02, 3, 'MetalDark', (False, False), False)
        k.path([(0, -0.03, 0.02), (0, -0.05, 0.12), (0, -0.02, 0.185)], 0.02, 3, 'MetalDark', (False, False), False)
        with b.frame(0, -0.13, 0.205, 0, 11):
            for h in (-0.1, 0.11): k.torneia([(0.036, -0.02), (0.06, 0), (0.036, 0.02)], 'MetalDark', 6, (0, h, 0), tampas=(False, False), liso=False)
            k.torneia([(0.02, -0.34), (0.03, -0.24), (0.042, 0.19)], 'WoodDark', 6, tampas=(True, False), liso=False)
            k.torneia([(0.046, 0.15), (0.064, 0.18), (0.112, 0.295), (0.104, 0.31), (0.07, 0.245)], 'MetalDark', 7, tampas=(True, False), liso=False)
            k.torneia([(0.075, 0.24), (0.05, 0.325)], 'Soot', 6, tampas=(False, True), liso=False)
        if acesa:
            for i in range(2): b.g.blob((math.cos(i * 1.7) * 0.045, 0.165, 0.262 + math.sin(i * 1.7) * 0.045), 0.03, ('Ember', 'Fire')[i % 2], 0)
            chama(b, 0, 0.1, 0.265, 1.0, 'pv', seed)
            b.marca('tocha', '', 0, 0.17, 0.27, 0, alcance)


def braseiro(b, x, y, z, s=1.0, alcance=11.0, aceso=True, alto=0.85, cor='MetalDark', solido=True):
    with b.frame(x, y, z, 0, 0, 0, s):
        k = b.d
        for i in range(3):
            a = math.tau * i / 3
            k.path([(math.cos(a) * 0.34, 0, math.sin(a) * 0.34), (math.cos(a) * 0.12, alto * 0.45, math.sin(a) * 0.12), (math.cos(a) * 0.3, alto, math.sin(a) * 0.3)], 0.032, 3, cor, (False, False), False)
        k.tube((0, alto * 0.42, 0), (0, alto * 0.48, 0), 0.15, None, 6, cor, (False, True))
        k.tube((0, alto - 0.18, 0), (0, alto + 0.1, 0), 0.2, 0.42, 9, cor, (True, False))
        k.tube((0, alto + 0.06, 0), (0, alto + 0.061, 0), 0.38, 0.38, 9, 'Soot', (False, True))
        if aceso:
            for i in range(4): b.g.blob((math.cos(i * 1.7) * 0.18, alto + 0.08, math.sin(i * 1.7) * 0.18), 0.1, 'Ember' if i % 2 else 'Fire', 0)
            chama(b, 0.02, alto + 0.05, 0, 1.7, 'pv', 3)
            b.marca('tocha', '', 0, alto + 0.12, 0, 0, alcance)
        if solido: b.casco([(math.cos(math.tau * i / 6) * 0.36, yy, math.sin(math.tau * i / 6) * 0.36) for i in range(6) for yy in (0, alto + 0.1)])


def lustre(b, x, y, z, r=1.1, velas=10, corda=2.0, alcance=13.0, forca=2.4, cor='MetalDark', aceso=True, dois=False):
    k = b.d
    for yy, raio, n in (((y, r, velas), (y + 0.7, r * 0.55, max(5, velas // 2))) if dois else ((y, r, velas),)):
        m = max(8, n)
        q = lambda i, rr, h: (x + math.cos(math.tau * i / m) * rr, h, z + math.sin(math.tau * i / m) * rr)
        for i in range(m):
            k.quad(q(i, raio + 0.05, yy - 0.05), q(i, raio + 0.05, yy + 0.05), q(i + 1, raio + 0.05, yy + 0.05), q(i + 1, raio + 0.05, yy - 0.05), cor)
            k.quad(q(i + 1, raio - 0.03, yy - 0.05), q(i + 1, raio - 0.03, yy + 0.05), q(i, raio - 0.03, yy + 0.05), q(i, raio - 0.03, yy - 0.05), cor)
            k.quad(q(i, raio - 0.03, yy + 0.05), q(i + 1, raio - 0.03, yy + 0.05), q(i + 1, raio + 0.05, yy + 0.05), q(i, raio + 0.05, yy + 0.05), cor)
            k.quad(q(i, raio + 0.05, yy - 0.05), q(i + 1, raio + 0.05, yy - 0.05), q(i + 1, raio - 0.03, yy - 0.05), q(i, raio - 0.03, yy - 0.05), cor)
        for i in range(n):
            a = math.tau * (i + 0.5) / n
            px, pz = x + math.cos(a) * raio, z + math.sin(a) * raio
            k.tube((px, yy + 0.04, pz), (px, yy + 0.09, pz), 0.05, 0.075, 5, 'AgedGold', (False, True), False)
            b.g.tube((px, yy + 0.09, pz), (px, yy + 0.25, pz), 0.03, None, 4, 'KhakiDark', (False, True), False)
            if aceso: chama_vela(b, px, yy + 0.25, pz, 1.5, 'g', 'd')
        for i in range(4):
            a = math.tau * i / 4
            k.tube((x + math.cos(a) * raio, yy + 0.04, z + math.sin(a) * raio), (x, yy + 0.95, z), 0.014, None, 3, cor, (False, False), False)
    topo = y + (1.65 if dois else 0.95)
    k.blob((x, topo, z), 0.09, 'AgedGold', 0)
    if dois: k.tube((x, y + 0.9, z), (x, topo, z), 0.022, None, 4, cor, (False, False), False)
    k.tube((x, topo, z), (x, topo + corda, z), 0.022, None, 4, cor, (False, False), False)
    if aceso: luz(b, x, y - 0.75, z, 'TorchGlow', alcance, forca, 0.12, 1.6)


def lanterna(b, x, y, z, yaw=0, tipo='parede', cor='TorchGlow', alcance=8.0, forca=1.8, s=1.0, acesa=True, haste=0.6):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.d
        fora = 0.42 if tipo == 'parede' else 0.0
        if tipo == 'parede':
            k.tijolo(-0.06, 0.1, 0, 0.06, 0.55, 0.03, 'MetalDark', sem='t')
            k.path([(0, 0.45, 0.02), (0, 0.52, 0.22), (0, 0.46, fora)], 0.02, 4, 'MetalDark', smooth=False)
        elif tipo == 'teto': k.tube((0, 0.4, 0), (0, 0.4 + haste, 0), 0.015, None, 4, 'MetalDark', (False, False))
        elif tipo == 'poste':
            k.tube((0, -2.6, 0), (0, 0.6, 0), 0.07, 0.05, 6, 'WoodDark')
            k.path([(0, 0.5, 0), (0, 0.62, 0.25), (0, 0.46, 0.42)], 0.025, 4, 'MetalDark', smooth=False)
            k.tijolo(-0.16, -2.6, -0.16, 0.16, -2.42, 0.16, 'CastleStoneDark', sem='b')
            b.solido(-0.1, -2.6, -0.1, 0.1, 0.4, 0.1)
            fora = 0.42
        k.tube((0, 0.3, fora), (0, 0.44, fora), 0.16, 0.03, 6, 'MetalDark')
        k.tube((0, -0.03, fora), (0, 0.02, fora), 0.14, None, 6, 'MetalDark')
        for i in range(6):
            a = math.tau * (i + 0.5) / 6
            k.tube((math.cos(a) * 0.125, 0, fora + math.sin(a) * 0.125), (math.cos(a) * 0.125, 0.3, fora + math.sin(a) * 0.125), 0.012, None, 3, 'MetalDark', (False, False))
        if acesa:
            b.g.tube((0, 0.02, fora), (0, 0.29, fora), 0.1, 0.085, 6, cor)
            luz(b, 0, -0.05 if tipo == 'parede' else -0.32, fora + (0.32 if tipo == 'parede' else 0), cor, alcance, forca, 0.08, 1.4)


def chama_vela(b, x, y, z, s=1.0, camada='mg', pavio_em='m'):
    getattr(b, pavio_em).tube((x, y - 0.006 * s, z), (x, y + 0.02 * s, z), 0.005 * s, 0.004 * s, 4, 'Soot', (False, True))
    k, n = getattr(b, camada), 6
    anel = lambda yy, rr, t: [(x + math.cos(math.tau * (i + t) / n) * rr * s, y + yy * s, z + math.sin(math.tau * (i + t) / n) * rr * s) for i in range(n)]
    k.rings([anel(0.008, 0.007, 0.0), anel(0.03, 0.019, 0.15), anel(0.058, 0.015, 0.3), anel(0.085, 0.007, 0.45), [(x, y + 0.115 * s, z)] * n], 'Fire', (True, False), True)
    k.rings([anel(0.002, 0.009, 0.5), anel(0.022, 0.0205, 0.65), anel(0.042, 0.012, 0.8), [(x, y + 0.062 * s, z)] * n], 'Flash', (True, False), True)


def velas(b, x, y, z, n=5, r=0.22, seed=1, acesas=True, alcance=0.0, cor='KhakiDark'):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        px, pz, h, g = x + math.cos(a) * d, z + math.sin(a) * d, rng.uniform(0.08, 0.3), rng.uniform(0.025, 0.045)
        (b.mg if acesas else b.m).tube((px, y, pz), (px, y + 0.012, pz), g * 1.9, g * 1.5, 6, cor)
        (b.mg if acesas else b.m).tube((px, y, pz), (px, y + h, pz), g, g * 0.9, 6, cor)
        (b.mg if acesas else b.m).tube((px, y + h - 0.012, pz), (px, y + h, pz), g * 0.9, g * 0.55, 6, cor, (False, True))
        if acesas: chama_vela(b, px, y + h, pz, max(0.8, g / 0.035))
    if acesas and alcance > 0: luz(b, x, y + 0.45, z, 'TorchGlow', alcance, 1.5, 0.15, 1.8)


def rastrilho(b, x, y, z, yaw=0, w=4.0, h=5.0, erguido=0.0, cor='MetalDark', madeira='WoodDark', solido=None, passo=0.42):
    with b.frame(x, y + erguido, z, yaw):
        k = b.k
        n = max(2, round(w / passo))
        for i in range(n + 1):
            u = -w / 2 + w * i / n
            k.tijolo(u - 0.055, 0.12, -0.055, u + 0.055, h, 0.055, madeira if i % 2 else cor, sem='b')
            b.d.rings([[(u + a * 0.055, 0.12, c * 0.055) for a, c in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(u, -0.12, 0)] * 4], cor, (False, False))
        m = max(2, round(h / 0.55))
        for j in range(1, m): k.tijolo(-w / 2, h * j / m - 0.05, -0.075, w / 2, h * j / m + 0.05, 0.075, cor, sem='ed')
        for i in range(n + 1):
            for j in range(1, m, 2): b.d.blob((-w / 2 + w * i / n, h * j / m, 0.085), 0.045, 'HollowSteelDark', 0)
        b.solido(-w / 2, 0, -0.08, w / 2, h, 0.08)


def folhas_portao(b, x, y, z, yaw=0, w=4.0, h=5.0, abre=82, tipo='arco', cor='WoodDark', claro='PlankDark', ferro='MetalDark', solido=True, uma=False):
    r = w / 2
    with b.frame(x, y, z, yaw):
        for lado in (-1, 1):
            with b.frame(lado * r, 0, 0, lado * abre):
                k = b.k
                curva = [(-lado * r * (1 - math.cos(math.pi / 2 * i / 5)), h - r + r * math.sin(math.pi / 2 * i / 5)) for i in range(6)] if tipo == 'arco' else [(0, h), (-lado * r, h)]
                pts = [(0, 0.04)] + curva + [(-lado * r, 0.04)]
                limpo = [p for i, p in enumerate(pts) if i == 0 or math.dist(p, pts[i - 1]) > 0.01]
                for zz, s in ((0.07, 1), (-0.07, -1)):
                    q = [(px, py, zz) for px, py in limpo]
                    horizontal = (lado > 0) == (s > 0)
                    k.pol(q if horizontal else q[::-1], cor)
                for (a, ya), (c, yc) in zip(limpo, limpo[1:] + limpo[:1]):
                    q = [(a, ya, 0.07), (a, ya, -0.07), (c, yc, -0.07), (c, yc, 0.07)]
                    k.quad(*(q if lado > 0 else q[::-1]), claro)
                topo = lambda u: h - r + math.sqrt(max(0.0, r * r - (r - u) ** 2)) if tipo == 'arco' else h
                n = max(3, round(r / 0.32))
                for i in range(n):
                    u0, u1 = r * i / n + 0.015, r * (i + 1) / n - 0.015
                    alto = min(topo(u0), topo(u1)) - 0.03
                    a, c = sorted((-lado * u0, -lado * u1))
                    if i % 2 == 0 and alto > 0.3:
                        for z0, z1, sem in ((0.07, 0.095, 't'), (-0.095, -0.07, 'f')): b.d.tijolo(a, 0.08, z0, c, alto, z1, claro, sem=sem)
                for yy in (0.55, h * 0.42, h * 0.7):
                    fim = r - math.sqrt(max(0.0, r * r - max(0.0, yy + 0.1 - (h - r)) ** 2)) if tipo == 'arco' and yy + 0.1 > h - r else 0.0
                    a, c = sorted((-lado * (fim + 0.05), -lado * (r - 0.12)))
                    for z0, z1, sem in ((0.09, 0.12, 't'), (-0.12, -0.09, 'f')): b.d.tijolo(a, yy - 0.08, z0, c, yy + 0.08, z1, ferro, sem=sem)
                    for q in range(max(2, round(r / 0.4))):
                        u = -lado * (fim + 0.2 + q * 0.4)
                        if abs(u) < r - 0.15: b.d.blob((u, yy, 0.125), 0.035, 'HollowSteel', 0)
                b.d.path([(-lado * (r - 0.25), 1.15, 0.1), (-lado * (r - 0.25), 1.12, 0.2), (-lado * (r - 0.25), 0.95, 0.18), (-lado * (r - 0.25), 1.0, 0.1)], 0.022, 5, ferro)
                if solido: b.solido(min(0, -lado * r), 0, -0.09, max(0, -lado * r), h - (r * 0.4 if tipo == 'arco' else 0), 0.09)
            if uma: break


def corrente_ferro(b, p, q, elo=0.2, cor='MetalDark', camada='d', folga=0.0, cada=1):
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    n = max(1, round(L / (elo * 0.82)))
    k = getattr(b, camada)
    pos = lambda t: p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
    for i in range(0, n, cada):
        a, c = pos(i / n), pos((i + 1) / n)
        d = (c - a).normalized()
        lado = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.95 else Vector((1, 0, 0))).normalized()
        if i % 2: lado = d.cross(lado).normalized()
        o = lado * elo * 0.28
        a, c = a - d * elo * 0.1, c + d * elo * 0.1
        pts = [a + o * 0.5, a + d * elo * 0.25 + o, c - d * elo * 0.25 + o, c + o * 0.5, c - o * 0.5, c - d * elo * 0.25 - o, a + d * elo * 0.25 - o, a - o * 0.5]
        fora = d.cross(lado).normalized() * elo * 0.09
        dentro = [((v - (a + c) / 2) * 0.62 + (a + c) / 2) for v in pts]
        for s in (1, -1):
            for j in range(8):
                v = [pts[j] + fora * s, pts[(j + 1) % 8] + fora * s, dentro[(j + 1) % 8] + fora * s, dentro[j] + fora * s]
                k.quad(*(v if s < 0 else v[::-1]), cor)


def corda(b, p, q, r=0.03, folga=0.4, cor='Rope', n=6, camada='d'):
    p, q = Vector(p), Vector(q)
    getattr(b, camada).path([p.lerp(q, i / n) - Vector((0, folga * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)], r, 4, cor, smooth=False)


def ponte_levadica(b, x, y, z, yaw=0, w=4.4, comp=8.0, inclina=0.0, alto_corrente=5.0, cor='PlankDark', ferro='MetalDark', correntes=True, solido=True):
    with b.frame(x, y, z, yaw):
        with b.frame(0, 0, 0, 0, -inclina):
            k = b.k
            n = max(3, round(comp / 0.42))
            rng = random.Random(7)
            for i in range(n):
                a, c = comp * i / n + 0.012, comp * (i + 1) / n - 0.012
                d = rng.uniform(-0.02, 0.015)
                k.tijolo(-w / 2 + rng.uniform(-0.04, 0.04), -0.2 + d, a, w / 2 + rng.uniform(-0.04, 0.04), d, c, rng.choice((cor, 'WoodDark', cor, 'RoofShingleDark')))
            for s in (-1, 0, 1): k.tijolo(s * (w / 2 - 0.3) - 0.14, -0.45, 0, s * (w / 2 - 0.3) + 0.14, -0.2, comp, 'WoodDark')
            for s in (-1, 1):
                b.d.tijolo(s * (w / 2 - 0.12) - 0.1, 0.0, 0.05, s * (w / 2 - 0.12) + 0.1, 0.035, comp - 0.05, ferro, sem='b')
                b.d.tube((s * (w / 2 - 0.12), 0.0, comp - 0.7), (s * (w / 2 - 0.12), 0.14, comp - 0.7), 0.09, None, 6, ferro)
            for q in (0.12, 0.5, 0.88): b.d.tijolo(-w / 2, 0.005, comp * q - 0.09, w / 2, 0.03, comp * q + 0.09, ferro, sem='b')
            if solido: b.solido(-w / 2, -0.4, 0, w / 2, 0.0, comp)
        if correntes:
            t = math.radians(inclina)
            for s in (-1, 1): corrente_ferro(b, (s * (w / 2 - 0.12), 0.12 + math.sin(t) * (comp - 0.7), (comp - 0.7) * math.cos(t)), (s * (w / 2 - 0.12), alto_corrente, 0.1), 0.42, ferro, 'd')


def sacada(b, x, y, z, yaw, w=3.0, sai=1.5, cor='CastleStone', topo='CastleStoneLight', cheia=False, seed=1):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-w / 2, -0.28, -0.05, w / 2, 0, sai, cor, sem='t', topo='CastleStoneDark')
        b.d.tijolo(-w / 2 - 0.08, -0.1, 0, w / 2 + 0.08, 0.03, sai + 0.08, topo, sem='tb')
        b.solido(-w / 2, -0.28, -0.05, w / 2, 0, sai)
        for u in (-w / 2 + 0.3, w / 2 - 0.3):
            p = [(0, -1.1), (sai * 0.35, -0.95), (sai * 0.7, -0.6), (sai * 0.85, -0.28), (0, -0.28)]
            for (z0, y0), (z1, y1) in zip(p[:-2], p[1:-1]): b.k.quad((u - 0.16, y0, z0), (u + 0.16, y0, z0), (u + 0.16, y1, z1), (u - 0.16, y1, z1), topo)
            b.k.pol([(u - 0.16, yy, zz) for zz, yy in p], topo)
            b.k.pol([(u + 0.16, yy, zz) for zz, yy in reversed(p)], topo)
        balaustrada(b, [(-w / 2 + 0.1, 0), (-w / 2 + 0.1, sai - 0.1), (w / 2 - 0.1, sai - 0.1), (w / 2 - 0.1, 0)], 0, cor, topo, cheia)


def balaustrada(b, pts, y, cor='CastleStone', topo='CastleStoneLight', cheia=False, h=1.0, passo=0.46, solido=True, camada='d'):
    for (ax, az), (cx, cz) in zip(pts, pts[1:]):
        L = math.hypot(cx - ax, cz - az)
        with b.frame(ax, y, az, vento((ax, az), (cx, cz))):
            b.k.tijolo(-0.11, h - 0.13, -0.13, L + 0.11, h, 0.13, topo)
            getattr(b, camada).tijolo(0, 0, -0.11, L, 0.12, 0.11, cor, sem='b')
            if cheia: b.k.tijolo(0, 0, -0.09, L, h - 0.13, 0.09, cor, sem='bc')
            else:
                n = max(1, round(L / passo))
                for i in range(n):
                    u = L * (i + 0.5) / n
                    getattr(b, camada).rings([[(u + math.cos(math.tau * s / 5) * r, yy, math.sin(math.tau * s / 5) * r) for s in range(5)] for r, yy in ((0.06, 0.12), (0.12, 0.36), (0.055, h - 0.13))], cor, (False, False), True)
            for u in (0, L): b.k.tijolo(u - 0.13, 0, -0.13, u + 0.13, h + 0.08, 0.13, cor, sem='b', topo=topo)
            if solido: b.solido(-0.1, 0, -0.12, L + 0.1, h, 0.12)


def guarita(b, x, y, z, r=1.25, h=2.6, n=8, giro=0.0, e='castelo', telhado_='ardosia', portas=(), seed=1, pe=2.2, bandeira=None, janelas=(0, 90, 180, 270)):
    anel = lambda raio, yy: [(x + math.sin(math.radians(giro) + math.tau * (i + 0.5) / n) * raio, yy, z + math.cos(math.radians(giro) + math.tau * (i + 0.5) / n) * raio) for i in range(n)]
    R = r / math.cos(math.pi / n)
    for r0, y0, r1, y1, cor in ((R * 0.12, y - pe, R * 0.55, y - pe * 0.55, 'CastleStone'), (R * 0.66, y - pe * 0.55, R * 0.8, y - pe * 0.22, 'CastleStoneLight'), (R * 0.92, y - pe * 0.22, R * 1.04, y, 'CastleStone')):
        a, c = anel(r0, y0), anel(r1, y1)
        for i in range(n): b.k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], cor)
        b.k.pol(list(reversed(a)), 'CastleStoneDark')
    furos = [furo(*ponto_em(x, z, a, r - 0.15), min(0.95, r * 0.66), y, y + 2.15, 'arco', ornado=False) for a in portas]
    furos += [furo(*ponto_em(x, z, a, r - 0.15), 0.22, y + 1.0, y + 2.0, 'seteira') for a in janelas if a not in portas]
    paredes(b, poligono(x, z, (r - 0.15) / math.cos(math.pi / n), n, giro), y, h, 0.3, furos, fora=e, dentro='liso', seed=seed)
    piso_redondo(b, x, z, r - 0.02, y + 0.02, 0.2, 'CastleStoneDark', n, giro=giro)
    cone(b, x, y + h, z, r, r * 2.4, n, telhado_, 0.25, seed=seed, bandeira=bandeira, giro=giro, solido=True)


def chamine(b, x, y, z, h=2.4, w=0.9, d=0.7, e='castelo', yaw=0, vasos=2, fumo=False, seed=1):
    with b.frame(x, y, z, yaw):
        rng = random.Random(seed)
        b.k.tijolo(-w / 2, 0, -d / 2, w / 2, h, d / 2, estilo(e)['base'], sem='b')
        for lado, (a, c) in enumerate((((-w / 2, d / 2), (w / 2, d / 2)), ((w / 2, d / 2), (w / 2, -d / 2)), ((w / 2, -d / 2), (-w / 2, -d / 2)), ((-w / 2, -d / 2), (-w / 2, d / 2)))): reveste(b, [(a[0], 0, a[1]), (c[0], 0, c[1]), (c[0], h, c[1]), (a[0], h, a[1])], dict(estilo(e), pedra=(0.35, 0.8), fiada=0.4, relevo=0.4), rng, seed + lado)
        b.d.tijolo(-w / 2 - 0.1, h - 0.35, -d / 2 - 0.1, w / 2 + 0.1, h - 0.2, d / 2 + 0.1, 'CastleStoneLight')
        b.d.tijolo(-w / 2 - 0.12, h - 0.02, -d / 2 - 0.12, w / 2 + 0.12, h + 0.12, d / 2 + 0.12, 'CastleStoneLight')
        for i in range(vasos): b.d.tube((-w / 2 + w * (i + 0.5) / vasos, h + 0.1, 0), (-w / 2 + w * (i + 0.5) / vasos, h + 0.55, 0), 0.15, 0.11, 7, 'RoofTileDark')
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def lareira(b, x, y, z, yaw=0, w=2.4, h=3.2, sai=0.75, acesa=True, cor='CastleStoneLight', brasao=True, teto=None, camada='d'):
    with b.frame(x, y, z, yaw):
        na_parede(b, 'lareira', w, 0, h)
        k = getattr(b, camada)
        boca, alto = w * 0.62, 1.35
        for s in (-1, 1):
            a, c = sorted((s * boca / 2, s * w / 2))
            k.tijolo(a, 0, 0, c, alto, sai, cor, sem='bt')
            k.tijolo(a - 0.04, 0, 0, c + 0.04, 0.22, sai + 0.06, 'CastleStone', sem='bt')
            b.solido(a, 0, 0, c, alto, sai)
        k.tijolo(-w / 2 - 0.12, alto, 0, w / 2 + 0.12, alto + 0.32, sai + 0.12, cor, sem='t')
        topo = teto or h
        p = [(-w / 2, alto + 0.32, 0), (w / 2, alto + 0.32, 0), (w / 2, alto + 0.32, sai), (-w / 2, alto + 0.32, sai)]
        q = [(-w * 0.28, topo, 0), (w * 0.28, topo, 0), (w * 0.28, topo, sai * 0.5), (-w * 0.28, topo, sai * 0.5)]
        for f in ((p[3], p[2], q[2], q[3]), (p[2], p[1], q[1], q[2]), (p[0], p[3], q[3], q[0])):
            k.quad(*f, 'CastleStone')
            reveste(b, f, dict(estilo('sala'), relevo=0.3, fiada=0.36, pedra=(0.4, 0.9)), random.Random(7), 3)
        b.solido(-w / 2, alto, 0, w / 2, min(topo, alto + 1.6), sai * 0.7)
        k.quad((-boca / 2, 0, 0.015), (boca / 2, 0, 0.015), (boca / 2, alto, 0.015), (-boca / 2, alto, 0.015), 'Soot')
        e, d = -boca / 2 + 0.01, boca / 2 - 0.01
        k.quad((e, 0, sai), (e, 0, 0), (e, alto, 0), (e, alto, sai), 'Soot')
        k.quad((d, 0, 0), (d, 0, sai), (d, alto, sai), (d, alto, 0), 'Soot')
        k.quad((-boca / 2, 0.02, 0), (-boca / 2, 0.02, sai + 0.35), (boca / 2, 0.02, sai + 0.35), (boca / 2, 0.02, 0), 'CastleStoneDark')
        for i, (u, r, a) in enumerate(((-0.2, 0.09, 14), (0.18, 0.1, -20), (0.0, 0.08, 4))):
            with b.frame(u, 0.16 + (0.14 if i == 2 else 0), sai * 0.45, 90 + a): k.tube((0, 0, -boca * 0.3), (0, 0, boca * 0.3), r, None, 6, 'BarkDark')
        for u in (-boca * 0.36, boca * 0.36): k.path([(u, 0, sai * 0.75), (u, 0.42, sai * 0.75), (u, 0.5, sai * 0.8)], 0.03, 4, 'MetalDark', smooth=False)
        if acesa:
            for i in range(5): b.g.blob((math.cos(i * 1.3) * boca * 0.24, 0.07, sai * 0.45 + math.sin(i * 1.3) * 0.14), 0.09, 'Ember' if i % 3 else 'Fire', 0)
            for i, (u, s) in enumerate(((0.0, 2.0), (-0.22, 1.5), (0.24, 1.4))): chama(b, u, 0.2, sai * 0.45, s, 'pv', i + 2)
            b.marca('fogo', '', 0, 0.16, sai * 0.45, 0, 11)
        if brasao: escudo(b, 0, alto + 0.32 + (topo - alto - 0.32) * 0.46, sai * 0.77 + 0.02, 0, 0.72, camada=camada, inclina=-math.degrees(math.atan2(sai * 0.5, topo - alto - 0.32)))


def escudo(b, x, y, z, yaw=0, s=0.6, cor='CastleBanner', segunda='CastleRoof', orla='AgedGold', emblema='AgedGold', camada='d', inclina=0, tipo='lume'):
    with b.frame(x, y, z, yaw, inclina, 0, s):
        k = getattr(b, camada)
        contorno = [(-0.5, 0.55), (0.5, 0.55), (0.5, 0.02), (0.34, -0.38), (0.0, -0.68), (-0.34, -0.38), (-0.5, 0.02)]
        maior = [(u * 1.14, v * 1.12) for u, v in contorno]
        frente = lambda pts, zz: [(u, v, zz) for u, v in reversed(pts)]
        k.pol(frente(maior, 0.05), orla)
        n = len(maior)
        for i in range(n):
            a, c = maior[i], maior[(i + 1) % n]
            k.quad((c[0], c[1], -0.02), (a[0], a[1], -0.02), (a[0], a[1], 0.05), (c[0], c[1], 0.05), orla)
        k.pol([(u, v, 0.066) for u, v in reversed(((-0.5, 0.55), (0, 0.55), (0, -0.68), (-0.34, -0.38), (-0.5, 0.02)))], cor)
        k.pol([(u, v, 0.066) for u, v in reversed(((0, 0.55), (0.5, 0.55), (0.5, 0.02), (0.34, -0.38), (0, -0.68)))], segunda)
        emblema_lume(k, 0, 0.0, 0.08, 0.34, emblema)


def emblema_lume(k, x, y, z, s, cor='AgedGold'):
    gota = [(0, 1.05), (0.32, 0.38), (0.4, -0.05), (0.26, -0.42), (0, -0.58), (-0.26, -0.42), (-0.4, -0.05), (-0.32, 0.38)]
    k.pol([(x + u * s, y + v * s, z) for u, v in reversed(gota)], cor)
    for i in (-1, 1):
        k.pol([(x + (u * i) * s, y + v * s, z) for u, v in (((0.56, 0.75), (0.72, 0.2), (0.62, -0.35), (0.86, 0.2)) if i > 0 else reversed(((0.56, 0.75), (0.72, 0.2), (0.62, -0.35), (0.86, 0.2))))][::-1], cor)


def estandarte(b, x, y, z, yaw=0, w=1.1, h=3.2, cor='CastleBanner', faixa='AgedGold', vara=True, rasgado=0.0, seed=1, camada='d', emblema=True, ponta='v'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        na_parede(b, 'estandarte', w, -h, 0)
        k = getattr(b, camada)
        if vara:
            k.torneia([(0.028, -w / 2 - 0.16), (0.034, 0), (0.028, w / 2 + 0.16)], 'WoodDark', 7, (0, 0, 0.12), 'x', liso=False)
            for s in (-1, 1): k.torneia([(0.03, 0), (0.06, 0.03), (0.05, 0.07), (0.022, 0.09), (0.004, 0.15)] if s > 0 else [(0.004, -0.15), (0.022, -0.09), (0.05, -0.07), (0.06, -0.03), (0.03, 0)], 'AgedGold', 7, (s * (w / 2 + 0.14), 0, 0.12), 'x', liso=False)
            for s in (-0.3, 0.3):
                k.chapa([(s * w - 0.035, -0.09), (s * w + 0.035, -0.09), (s * w + 0.035, 0.07), (s * w - 0.035, 0.07)], 0.0, 0.016, 'MetalDark')
                k.path([(s * w, -0.05, 0.012), (s * w, -0.06, 0.09), (s * w, -0.045, 0.125), (s * w, 0.0, 0.165)], 0.014, 4, 'MetalDark', (False, True), False)
        n, m, e = 4, 4, 0.007
        fim = []
        for i in range(n + 1):
            t = abs(i / n * 2 - 1)
            corte = 0.26 * (1 - t) if ponta == 'v' else 0.0
            fim.append(h * (1 - corte - rng.random() * rasgado * (0.4 if i in (0, n) else 0.7)))

        def pt(u, v, q=0.0):
            i = min(n - 1, int(u * n))
            f = u * n - i
            baixo = fim[i] * (1 - f) + fim[i + 1] * f
            onda = 0.03 * math.cos(u * math.pi * 3.0 + seed) * (0.35 + 0.65 * v) + 0.022 * v * math.sin(v * 3.1 + seed * 2)
            return (-w / 2 + w * u, -baixo * v, 0.12 + 0.036 * (1 if v == 0 else 0.0) + onda * (0 if v == 0 else 1) + q)
        us, vs = [i / n for i in range(n + 1)], [j / m for j in range(m + 1)]
        for i in range(n):
            for j in range(m):
                a, c0, d, g = pt(us[i], vs[j], e), pt(us[i], vs[j + 1], e), pt(us[i + 1], vs[j + 1], e), pt(us[i + 1], vs[j], e)
                k.quad(a, c0, d, g, cor)
                a, c0, d, g = pt(us[i], vs[j], -e), pt(us[i], vs[j + 1], -e), pt(us[i + 1], vs[j + 1], -e), pt(us[i + 1], vs[j], -e)
                k.quad(g, d, c0, a, tom(cor))
            k.quad(pt(us[i], 1, -e), pt(us[i + 1], 1, -e), pt(us[i + 1], 1, e), pt(us[i], 1, e), tom(faixa) if rasgado == 0 else tom(cor))
        for j in range(m):
            for u, s in ((0.0, 1), (1.0, -1)):
                q = [pt(u, vs[j], -e), pt(u, vs[j + 1], -e), pt(u, vs[j + 1], e), pt(u, vs[j], e)]
                k.quad(*(q if s > 0 else q[::-1]), tom(faixa))
                l = 0.085 / w
                a, c0 = (u, u + l) if s > 0 else (u - l, u)
                f = e + 0.009
                k.quad(pt(a, vs[j], f), pt(a, vs[j + 1], f), pt(c0, vs[j + 1], f), pt(c0, vs[j], f), faixa)
        if rasgado == 0:
            for i in range(n):
                a, c0 = Vector(pt(us[i], 1, e + 0.0125)), Vector(pt(us[i + 1], 1, e + 0.0125))
                sobe = Vector((0, 0.085, 0))
                k.quad(a, c0, c0 + sobe, a + sobe, faixa)
        if emblema: emblema_lume(k, 0, -h * 0.36, 0.12 + e + 0.045, w * 0.34, faixa)


def mastro(b, x, y, z, h=6.0, yaw=0, cor='CastleBanner', solto=True):
    with b.frame(x, y, z, yaw):
        b.k.tube((0, 0, 0), (0, h, 0), 0.075, 0.045, 6, 'WoodDark')
        b.d.blob((0, h + 0.08, 0), 0.12, 'AgedGold', 0, smooth=True)
        b.d.tijolo(-0.22, 0, -0.22, 0.22, 0.3, 0.22, 'CastleStoneDark', sem='b')
        if solto: b.marca('mastro', '', 0, h - 0.1, 0, 0)
        else:
            for s in (1, -1): b.k.pol([(0.04, h - 0.1, 0), (0.04, h - 1.3, 0), (1.1, h - 1.15, 0.12), (2.3, h - 0.85, -0.05), (1.2, h - 0.2, 0.1)][::s], cor)


def poco(b, x, y, z, r=0.95, telha='ardosia', agua_='LumeTeal', balde=True, camada='d', brilha=True):
    from ABISMO_marcenaria import alvenaria
    with b.frame(x, y, z):
        n = 10
        anel = lambda raio, yy: [(math.sin(math.tau * i / n) * raio, yy, math.cos(math.tau * i / n) * raio) for i in range(n)]
        fora, topo, dentro = anel(r, 0), anel(r, 0.85), anel(r - 0.26, 0.85)
        fundo = anel(r - 0.26, 0.2)
        rng = random.Random(3)
        for i in range(n):
            j = (i + 1) % n
            b.k.quad(fora[i], fora[j], topo[j], topo[i], 'CastleStoneDark')
            b.k.quad(dentro[i], dentro[j], fundo[j], fundo[i], 'SlateDark')
            alvenaria(b.d, (fora[i][0], fora[i][2]), (fora[j][0], fora[j][2]), 0.0, 0.84, 0.21, (0.26, 0.4), ('CastleStone', 'StoneBlock', 'CastleStoneDark'), i + 3, 0.03)
            a, c = anel(r + 0.07, 0.85), anel(r - 0.3, 0.85)
            a2, c2 = anel(r + 0.07, 0.98), anel(r - 0.3, 0.98)
            b.k.quad(a[i], a[j], a2[j], a2[i], 'CastleStoneLight')
            b.k.quad(a2[i], a2[j], c2[j], c2[i], 'CastleStoneLight')
            b.k.quad(c[j], c[i], c2[i], c2[j], 'CastleStoneLight')
        (b.g if brilha else b.k).pol([(p[0], 0.4, p[2]) for p in anel(r - 0.24, 0)], agua_)
        b.casco([p for q in (anel(r, 0), anel(r + 0.05, 0.98)) for p in q])
        for s in (-1, 1): b.d.quina(s * (r - 0.08) - 0.08, 0.95, -0.08, s * (r - 0.08) + 0.08, 3.1, 0.08, 'WoodDark', sem='b', ch=0.018, eixo=1)
        b.d.torneia([(0.05, -r - 0.06), (0.05, -r * 0.7), (0.1, -r * 0.68), (0.1, r * 0.68), (0.05, r * 0.7), (0.05, r + 0.25)], 'WoodLight', 8, (0, 1.75, 0), 'x', liso=False)
        for i in range(6): b.d.torneia([(0.095, -0.03), (0.118, 0), (0.095, 0.03)], 'Rope', 8, (-0.12 + i * 0.056, 1.75, 0), 'x', (False, False), False)
        b.d.path([(r + 0.25, 1.75, 0), (r + 0.25, 1.45, 0), (r + 0.5, 1.45, 0)], 0.03, 4, 'MetalDark', smooth=False)
        telhado(b, -r - 0.15, r + 0.15, -0.8, 0.8, 2.45, 0.8, 'x', telha, 0.2, ponta=False, seed=5)
        if balde:
            b.d.tube((0.1, 1.72, 0), (0.1, 1.44, 0), 0.015, None, 4, 'Rope', (False, False))
            b.d.torneia([(0.12, 1.0), (0.155, 1.27), (0.135, 1.27), (0.11, 1.06)], 'WoodDark', 9, (0.1, 0, 0), liso=False)
            for h in (1.05, 1.2): b.d.torneia([(0.128 + (h - 1.0) * 0.13 - 0.004, h - 0.016), (0.128 + (h - 1.0) * 0.13 + 0.004, h), (0.128 + (h - 1.0) * 0.13 - 0.001, h + 0.016)], 'MetalDark', 9, (0.1, 0, 0), tampas=(False, False), liso=False)
            b.d.path([(-0.05, 1.26, 0), (0.0, 1.4, 0), (0.1, 1.45, 0), (0.2, 1.4, 0), (0.25, 1.26, 0)], 0.009, 4, 'MetalDark', smooth=False)


def fonte(b, x, y, z, r=2.4, cor='CastleStoneLight', agua_='LumeCyan', andares=2, estatua=False, luz_=True):
    with b.frame(x, y, z):
        n = 12
        anel = lambda raio, yy: [(math.sin(math.tau * (i + 0.5) / n) * raio, yy, math.cos(math.tau * (i + 0.5) / n) * raio) for i in range(n)]

        def bacia(raio, y0, h, borda, pe):
            a, c, d, e = anel(raio * pe, y0), anel(raio, y0 + h), anel(raio - borda, y0 + h), anel(raio - borda * 1.3, y0 + h * 0.45)
            for i in range(n):
                j = (i + 1) % n
                b.k.quad(a[i], a[j], c[j], c[i], cor)
                b.k.quad(c[i], c[j], d[j], d[i], 'CastleStone')
                b.k.quad(d[i], d[j], e[j], e[i], 'CastleStoneDark')
            if pe < 0.9: b.k.pol(list(reversed(a)), 'CastleStoneDark')
            b.a.pol(anel(raio - borda * 1.1, y0 + h * 0.78), agua_)
        bacia(r, 0, 0.62, 0.3, 1.03)
        b.k.tube((0, 0, 0), (0, 1.3, 0), 0.34, 0.24, 8, cor, (False, False))
        alto = 1.25
        for i in range(andares):
            raio = r * (0.52 - i * 0.22)
            bacia(raio, alto, 0.3, 0.14, 0.35)
            for q in range(6):
                t = math.tau * (q + 0.5 * i) / 6
                b.a.path([(math.sin(t) * raio * 0.97, alto + 0.26, math.cos(t) * raio * 0.97), (math.sin(t) * raio * 1.08, alto + 0.1, math.cos(t) * raio * 1.08), (math.sin(t) * raio * 1.14, 0.5 if i == 0 else alto - 0.45, math.cos(t) * raio * 1.14)], (0.045, 0.04, 0.025), 4, 'LumeWhite' if q % 2 else agua_, smooth=False)
            b.k.tube((0, alto + 0.2, 0), (0, alto + 0.85, 0), 0.2 - i * 0.05, 0.14 - i * 0.04, 8, cor, (False, False))
            alto += 0.8
        b.a.blob((0, alto + 0.12, 0), (0.16, 0.3, 0.16), 'LumeWhite', 0)
        b.casco([p for q in (anel(r, 0), anel(r, 0.62)) for p in q])
        b.casco([p for q in (anel(r * 0.4, 0.62), anel(0.3, alto)) for p in q])
        if luz_: luz(b, 0, 1.6, 0, agua_, 12, 2.2, 0.05, 1.0)


def brasoes(b, x, y, z, yaw, n=3, passo=1.6, s=0.7):
    for i in range(n):
        with b.frame(x, y, z, yaw): escudo(b, (i - (n - 1) / 2) * passo, 0, 0.02, 0, s, *(('CastleBanner', 'CastleRoof'), ('CastleRoof', 'CastleStoneLight'), ('ClothNavy', 'CastleBanner'))[i % 3])


def portaria(b, x, z, yaw, y0=0.0, vao=4.2, alto=5.2, fundo=8.0, r=3.6, h=13.0, folga=0.6, h_meio=10.0, aberto=1.0, grade=3.4, bandeira='CastleBanner', topo='cone', seed=1, portas_dentro=True, sala_=True, pe=None, estandartes=True):
    with b.frame(x, 0, z, yaw):
        larg = vao / 2 + folga
        cx = larg + r
        for s in (-1, 1):
            furos = [dict(furo(0, 0, 0.24, y0 + yy, y0 + yy + 1.3, 'seteira'), ang=a) for yy in (2.2, 6.4) for a in (0, s * 60)] + [dict(furo(0, 0, 0.8, y0 + h - 3.0, y0 + h - 1.2, 'janela'), ang=0)]
            if portas_dentro: furos += [dict(furo(0, 0, 1.4, y0, y0 + 2.5, 'porta'), ang=180), dict(furo(0, 0, 1.3, y0 + alto + 1.3, y0 + alto + 3.6, 'arco'), ang=-s * 90)]
            torre(b, s * cx, 0, r, y0, y0 + h, 0.8, 12, furos=furos, fora='forte', topo=topo, pe=pe or dict(alto=1.8, sai=0.7, fundo=0.3), frisos=(y0 + 5.4, y0 + h - 3.6), bandeira=bandeira, seed=seed + s)
            if portas_dentro: escada_torre(b, s * cx, 0, r - 0.82, [y0, y0 + alto + 1.3, y0 + h - 3.9], 180 + s * 40, s, 1.35, 12)
        m = fundo / 2
        for s, za, zc in ((1, m - 1.0, 0), (-1, -m + 1.0, 180)):
            with b.frame(0, 0, za, zc): muro(b, (-larg - r * 0.42, 0), (larg + r * 0.42, 0), y0, h_meio, 1.0, [(larg + r * 0.42, vao, y0, y0 + alto, 'portal')], fora='forte', dentro='escuro', seed=seed + 5 + s)
        for s in (-1, 1): muro(b, (s * larg, m - 1.5) if s < 0 else (larg, -m + 1.5), (s * larg, -m + 1.5) if s < 0 else (larg, m - 1.5), y0, alto + 0.6, 0.8, (), fora='escuro', dentro='escuro', seed=seed + 9 + s, lados='fd')
        berco(b, -larg + 0.4, larg - 0.4, -m + 1.4, m - 1.4, y0 + alto - vao * 0.42, vao * 0.42, 'z', 'CastleStoneDark', 'CastleStone', 8, 2.4)
        laje(b, -larg - r * 0.4, larg + r * 0.4, -m + 0.56, m - 0.56, y0 + alto + 1.3, 0.35, 'CastleStoneDark', piso='laje')
        laje(b, -larg - r * 0.3, larg + r * 0.3, -m + 0.56, m - 0.56, y0 + h_meio, 0.35, 'CastleStoneDark', piso='laje')
        for zz, vira in ((m, 1), (-m, -1)):
            p = [(-larg - r * 0.36, zz), (larg + r * 0.36, zz)]
            if vira < 0: p = p[::-1]
            matacaes(b, p, y0 + h_meio, 0.45, 0.85, 0.9, fechado=False)
            ameias(b, p, y0 + h_meio + 0.2, 0.2, 0.45, fechado=False, seed=seed)
        rastrilho(b, 0, y0, m - 1.9, 0, vao + 0.3, alto + 0.3, grade)
        folhas_portao(b, 0, y0, m - 2.9, 180, vao, alto - 0.1, 86 * aberto)
        if estandartes:
            for s in (-1, 1): estandarte(b, s * (vao / 2 + folga * 0.5 + r * 0.24), y0 + h_meio - 0.9, m, 0, 0.9, 3.6, bandeira or 'CastleBanner', seed=seed + s)
            escudo(b, 0, y0 + h_meio - 2.1, m + 0.03, 0, 1.25)
        for s in (-1, 1):
            perto = raio(b.mat @ Vector((s * (vao / 2 + 0.75), y0 + 2.4, m + 0.4)), (b.mat.to_3x3() @ Vector((0, 0, -1))).normalized(), 1.4)
            tocha(b, s * (vao / 2 + 0.75), y0 + 2.5, m + 0.4 - perto + 0.006 if perto else m + 0.02, 0, 10, seed=seed + s)
        luz(b, 0, y0 + alto - 1.2, 0, 'TorchGlow', 9, 1.6, 0.1)


def balista(b, x, y, z, yaw=0, s=1.0, armada=True):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.m
        for q in (-1, 1):
            k.tijolo(q * 0.75 - 0.1, 0, -1.1, q * 0.75 + 0.1, 0.18, 1.0, 'WoodDark')
            k.tube((q * 0.75, 0.15, 0.7), (q * 0.35, 1.0, 0.1), 0.08, None, 4, 'WoodDark')
            k.tube((q * 0.75, 0.15, -0.8), (q * 0.35, 1.0, 0.0), 0.08, None, 4, 'WoodDark')
        k.tijolo(-0.75, 0.05, -0.1, 0.75, 0.2, 0.1, 'PlankDark')
        k.tijolo(-0.44, 0.93, -0.12, 0.44, 1.05, 0.22, 'WoodDark')
        with b.frame(0, 1.12, 0, 0, -9):
            k.tijolo(-0.14, -0.1, -1.6, 0.14, 0.1, 1.7, 'PlankDark')
            k.tijolo(-0.05, 0.1, -1.4, 0.05, 0.14, 1.7, 'MetalDark')
            for q in (-1, 1):
                k.path([(q * 0.14, 0.02, 1.25), (q * 0.9, 0.06, 1.3), (q * 1.65, 0.1, 0.75)], (0.1, 0.075, 0.04), 5, 'WoodLight', smooth=False)
                k.tube((q * 1.65, 0.1, 0.75), (0, 0.13, -0.9 if armada else 0.7), 0.014, None, 3, 'Rope', (False, False))
                k.tube((q * 0.28, 0.1, -1.35), (q * 0.42, 0.1, -1.35), 0.2, None, 7, 'WoodDark')
            k.tijolo(-0.22, -0.16, 1.1, 0.22, 0.26, 1.38, 'MetalDark')
            k.tube((-0.3, 0.1, -1.35), (0.3, 0.1, -1.35), 0.05, None, 5, 'MetalDark', (False, False))
            if armada:
                k.tube((0, 0.18, -0.85), (0, 0.18, 1.75), 0.03, None, 5, 'WoodLight')
                k.tube((0, 0.18, 1.75), (0, 0.18, 2.1), 0.07, 0.003, 4, 'HollowSteel')
        b.solido(-0.8, 0, -1.1, 0.8, 1.2, 1.0)


def sino(b, x, y, z, r=0.9, cor='AgedGold', viga=2.4):
    k = b.d
    n = 14
    with b.frame(x, y, z, 0, 0, 0, r):
        k.torneia([(0.94, 0.02), (1.0, 0.0), (1.02, 0.04), (0.96, 0.14), (0.84, 0.32), (0.7, 0.6), (0.62, 0.9), (0.585, 1.12), (0.5, 1.3), (0.34, 1.42), (0.12, 1.48)], lambda i, q: 'AgedGoldDark' if i in (0, 1, 2) and cor == 'AgedGold' else tom(cor) if i in (0, 1, 2) else cor, n, tampas=(False, True))
        k.rings([[(math.cos(math.tau * (i + 0.5) / n) * q, h, math.sin(math.tau * (i + 0.5) / n) * q) for i in range(n)] for q, h in ((0.94, 0.02), (0.78, 0.3), (0.56, 0.9), (0.44, 1.2))], tom(cor), (False, True), True, True)
        for h, q in ((0.42, 0.79), (0.5, 0.75), (1.08, 0.595), (1.16, 0.58)): k.torneia([(q - 0.012, h - 0.02), (q + 0.028, h), (q - 0.03, h + 0.02)], 'AgedGoldDark' if cor == 'AgedGold' else tom(cor), n, tampas=(False, False), liso=False)
        for g in (0, 90):
            with b.frame(0, 0, 0, g): k.path([(-0.13, 1.45, 0), (-0.15, 1.58, 0), (0, 1.68, 0), (0.15, 1.58, 0), (0.13, 1.45, 0)], 0.045, 5, tom(cor), smooth=False)
    k.torneia([(0.03, 0.1), (0.035, r * 1.1)], 'MetalDark', 6, (x, y, z), liso=False)
    k.torneia([(0.04, -0.2), (0.1, -0.15), (0.13, -0.05), (0.09, 0.06), (0.03, 0.12)], 'MetalDark', 8, (x, y, z), liso=False)
    k.quina(x - viga / 2, y + r * 1.5 + 0.04, z - 0.13, x + viga / 2, y + r * 1.5 + 0.34, z + 0.13, 'WoodDark', ch=0.03, eixo=0)
    for s in (-1, 1): k.rings([[(x + s * 0.24 + q, yy, zz) for yy, zz in ((y + r * 1.5 - 0.03, z - 0.17), (y + r * 1.5 - 0.03, z + 0.17), (y + r * 1.5 + 0.38, z + 0.17), (y + r * 1.5 + 0.38, z - 0.17))] for q in (-0.045, 0.045)], 'MetalDark')


def andaime(b, x, y, z, yaw=0, h=9.0, w=5.4, d=1.9, cor='SteelGrayLight', deque='PlankLight'):
    with b.frame(x, y, z, yaw):
        n = max(1, round(h / 2.25))
        r = h / n
        for i in range(3):
            u = -w / 2 + w * i / 2
            for q in (0, d): b.k.tube((u, 0, q), (u, h + 1.05, q), 0.04, None, 5, cor)
        for j in range(1, n + 1):
            yy = j * r
            lado = 1 if j % 2 else -1
            b.k.tijolo(-w / 2, yy - 0.06, d * 0.5 + 0.05, w / 2, yy, d, deque)
            b.solido(-w / 2, yy - 0.1, d * 0.5 + 0.05, w / 2, yy, d)
            a, c = (lado * (w / 2 - 0.9), lado * -(w / 2 - 0.9))
            for q in (0, 1):
                p0, p1 = sorted((a, lado * w / 2)) if q == 0 else sorted((c, -lado * w / 2))
                if q == 0 and j > 1 or q == 1:
                    b.k.tijolo(p0, yy - 0.06 - (r if q == 0 else 0), 0, p1, yy - (r if q == 0 else 0), d * 0.5 + 0.05, deque)
                    b.solido(p0, yy - 0.1 - (r if q == 0 else 0), 0, p1, yy - (r if q == 0 else 0), d * 0.5 + 0.05)
            m = max(3, round(r / 0.21))
            for q in range(m):
                t = (q + 0.5) / m
                u, v = a + (c - a) * t, yy - r + r * (q + 1) / m
                b.d.tijolo(u - 0.15, v - 0.04, 0.08, u + 0.15, v, d * 0.5 - 0.04, 'MetalPlate')
            for zz in (0.06, d * 0.5 - 0.02): b.k.tube((a, yy - r, zz), (c, yy, zz), 0.035, None, 4, cor, (False, False))
            b.casco([(u, v + dv, zz) for u, v in ((a, yy - r), (c, yy)) for dv in (0, -0.15) for zz in (0.04, d * 0.5)])
            for q in (0, d):
                for alt in (0.55, 1.05): b.d.tube((-w / 2, yy + alt, q), (w / 2, yy + alt, q), 0.022, None, 4, 'JumpOrange' if alt > 1 else cor, (False, False))
            b.solido(-w / 2, yy, -0.04, w / 2, yy + 1.0, 0.04) if j < n else None
            b.d.tube((-w / 2, yy - r, d), (0, yy, d), 0.022, None, 4, cor, (False, False))
            b.d.tube((w / 2, yy - r, d), (0, yy, d), 0.022, None, 4, cor, (False, False))


def tenda(b, x, y, z, yaw=0, w=3.0, comp=4.0, h=2.3, cor='JumpOrange', aberta=True, dentro=True, seed=1):
    with b.frame(x, y, z, yaw):
        k, rng = b.m, random.Random(seed)
        beira, m = 1.55, comp / 2

        def pano(q, c, avesso=None):
            k.pol(q, c), k.pol(q[::-1], avesso or tom(c))

        n = max(2, round(comp / 1.3))
        for s in (-1, 1):
            parede = lambda v, zz: (s * (w / 2 - 0.09 * v / beira), v, zz)
            for i in range(n):
                z0, z1 = -m + comp * i / n, -m + comp * (i + 1) / n
                for v0, v1, c in ((0, 0.36, cor), (0.36, beira, 'LabWhite')): pano([parede(v0, z0), parede(v0, z1), parede(v1, z1), parede(v1, z0)][::-s], c, 'Canvas')
                k.tube((s * (w / 2 + 0.005), 0, z0), (s * (w / 2 - 0.085), beira, z0), 0.018, None, 4, 'MetalDark', (False, False))
            zc = -m + comp * (n // 2 + 0.5) / n
            k.tijolo(min(s * (w / 2 - 0.07), s * (w / 2 - 0.02)), 0.72, zc - 0.36, max(s * (w / 2 - 0.07), s * (w / 2 - 0.02)), 1.22, zc + 0.36, 'DeepBlue')
            for i in range(n):
                z0, z1 = -m - 0.3 + (comp + 0.6) * i / n, -m - 0.3 + (comp + 0.6) * (i + 1) / n
                e = s * (w / 2 + 0.24)
                pano([(e, beira - 0.13, z0), (0, h, z0), (0, h, z1), (e, beira - 0.13, z1)][::s], cor if i % 2 == 0 else tom(cor), 'Canvas')
                pano([(e, beira - 0.13, z0), (e, beira - 0.13, z1), (e, beira - 0.3, (z0 + z1) / 2)][::s], cor)
            for zz in (-m, 0, m):
                corda(b, (s * (w / 2 + 0.24), beira - 0.13, zz), (s * (w / 2 + 1.15), 0.02, zz * 1.12), 0.011, 0, 'Rope', 1, 'm')
                k.tube((s * (w / 2 + 1.1), 0.16, zz * 1.12), (s * (w / 2 + 1.2), 0, zz * 1.12), 0.022, None, 4, 'MetalDark')
            b.solido(s * w / 2 - 0.08, 0, -m, s * w / 2 + 0.08, 1.7, m)
        k.tube((0, h + 0.01, -m - 0.42), (0, h + 0.01, m + 0.42), 0.035, None, 5, 'MetalDark')
        empena = [(-w / 2, 0), (w / 2, 0), (w / 2 - 0.09, beira), (0, h - 0.02), (-w / 2 + 0.09, beira)]
        k.pol([(u, v, -m) for u, v in empena[::-1]], 'LabWhite'), k.pol([(u, v, -m + 0.01) for u, v in empena], 'Canvas')
        k.pol([(u, v, -m - 0.008) for u, v in ((-w / 2, 0), (-w / 2 + 0.02, 0.36), (w / 2 - 0.02, 0.36), (w / 2, 0))], cor)
        if not aberta: k.pol([(u, v, m) for u, v in empena], 'LabWhite')
        else:
            for s in (-1, 1):
                aba = [(s * w / 2, 0), (s * 0.66, 0), (s * 0.46, 1.72), (0, 1.72), (0, h - 0.02), (s * (w / 2 - 0.09), beira)]
                k.pol([(u, v, m) for u, v in aba[::-s]], 'LabWhite'), k.pol([(u, v, m - 0.01) for u, v in aba[::s]], 'Canvas')
                k.tube((s * 0.76, 0.04, m + 0.07), (s * 0.55, 1.66, m + 0.05), 0.085, 0.06, 6, 'LabWhite')
                k.tube((s * 0.69, 0.66, m + 0.07), (s * 0.68, 0.74, m + 0.07), 0.1, None, 6, cor, (False, False))
                b.solido(min(s * w / 2, s * 0.62), 0, m - 0.05, max(s * w / 2, s * 0.62), 1.7, m + 0.05)
        k.pol([(u, 0.025, v) for u, v in ((-w / 2 + 0.05, m + 0.5), (w / 2 - 0.05, m + 0.5), (w / 2 - 0.05, -m + 0.05), (-w / 2 + 0.05, -m + 0.05))], 'Canvas')
        b.solido(-w / 2, 0, -m - 0.05, w / 2, 1.7, -m + 0.05)
        if dentro and aberta:
            u = -w / 2 + 0.52
            for zz in (-m + 0.35, -m + 1.95): k.tube((u - 0.34, 0, zz), (u + 0.34, 0.4, zz), 0.018, None, 4, 'MetalDark'), k.tube((u + 0.34, 0, zz), (u - 0.34, 0.4, zz), 0.018, None, 4, 'MetalDark')
            k.box((u, 0.44, -m + 1.15), (0.74, 0.09, 1.9), 'ClothOlive', bevel=0.03), k.box((u, 0.53, -m + 0.42), (0.5, 0.12, 0.32), 'ClothWhite', bevel=0.04), k.box((u, 0.52, -m + 1.5), (0.78, 0.08, 1.1), 'ClothNavy', bevel=0.03)
            b.solido(u - 0.37, 0, -m + 0.2, u + 0.37, 0.5, -m + 2.1)
            caixa_da_tenda = (w / 2 - 0.5, -m + 0.55)
            k.box((caixa_da_tenda[0], 0.26, caixa_da_tenda[1]), (0.62, 0.52, 0.5), cor, bevel=0.03), b.mg.box((caixa_da_tenda[0], 0.66, caixa_da_tenda[1]), (0.13, 0.2, 0.13), 'TorchGlow', bevel=0.02), k.box((caixa_da_tenda[0], 0.79, caixa_da_tenda[1]), (0.17, 0.05, 0.17), 'MetalDark', bevel=0.01)
            luz(b, 0.1, 1.5, -m + 1.0, 'TorchGlow', 7, 1.6, 0.03)


def pavilhao(b, x, y, z, yaw=0, r=2.8, h=5.0, cores=('CastleBanner', 'CastleStoneLight'), topo='AgedGold', seed=1, alcance=9.0):
    with b.frame(x, y, z, yaw):
        k, n, alto_ = b.d, 12, 2.25
        q = lambda i, raio, v: (math.sin(math.tau * i / n) * raio, v, math.cos(math.tau * i / n) * raio)
        for i in range(n):
            c = cores[i % 2]
            if i not in (0, n - 1):
                f = [q(i, r, 0), q(i, r * 0.985, alto_), q(i + 1, r * 0.985, alto_), q(i + 1, r, 0)]
                k.pol(f[::-1], c), k.pol(f, tom(c))
                b.casco([q(j, raio, v) for j in (i, i + 1) for raio in (r - 0.05, r + 0.05) for v in (0, alto_)])
            meio, ponta = [q(j, r * 0.42, alto_ + (h - alto_) * 0.52) for j in (i, i + 1)], (0, h, 0)
            e0, e1 = q(i, r + 0.22, alto_ - 0.05), q(i + 1, r + 0.22, alto_ - 0.05)
            for f in ([e0, e1, meio[1], meio[0]], [meio[0], meio[1], ponta]): k.pol(f, c), k.pol(f[::-1], tom(c))
            d = q(i + 0.5, r + 0.24, alto_ - 0.45)
            k.pol([e1, e0, d], cores[(i + 1) % 2]), k.pol([e0, e1, d], tom(cores[(i + 1) % 2]))
        for s, i in ((1, 1), (-1, n - 1)):
            a = q(i, r, 0)
            k.tube((a[0], 0.04, a[2]), (a[0] * 0.98, alto_ - 0.05, a[2] * 0.98), 0.13, 0.09, 6, cores[1] if s > 0 else cores[0])
            k.tube((a[0], 1.0, a[2]), (a[0], 1.12, a[2]), 0.16, None, 6, topo, (False, False))
        k.tube((0, 0, 0), (0, h + 0.5, 0), 0.06, None, 6, 'WoodDark')
        k.blob((0, h + 0.55, 0), 0.13, topo, 1)
        k.pol([(0, h + 1.15, 0), (0.95, h + 0.98, 0), (0, h + 0.78, 0)], cores[0]), k.pol([(0, h + 0.78, 0), (0.95, h + 0.98, 0), (0, h + 1.15, 0)], tom(cores[0]))
        k.tube((0, h + 0.5, 0), (0, h + 1.2, 0), 0.03, None, 5, 'WoodDark')
        for i in range(0, n, 2):
            p, g = q(i + 0.5, (r + 0.22) * math.cos(math.pi / n), alto_ - 0.07), q(i + 0.5, r + 1.5, 0)
            corda(b, p, g, 0.014, 0, 'Rope', 1, 'd'), k.tube((g[0], 0.2, g[2]), (g[0] * 1.03, 0, g[2] * 1.03), 0.03, None, 4, 'WoodDark')
        b.m.pol([q(i, r - 0.3, 0.03) for i in range(n)], 'CastleRoof'), b.m.pol([q(i, r - 0.75, 0.036) for i in range(n)], 'CastleBannerDark')
        luz(b, 0, 2.4, 0.5, 'TorchGlow', alcance, 2.0, 0.08)


def picadeiro(b, x, z, r=7.5, y=0.0, abre=(0, 180), seed=1, n=16):
    rng = random.Random(seed)
    borda = [(math.sin(math.tau * i / 22) * r * rng.uniform(0.9, 0.99), math.cos(math.tau * i / 22) * r * rng.uniform(0.9, 0.99)) for i in range(22)]
    with b.frame(x, y, z):
        b.d.pol([(u, 0.03, v) for u, v in borda], 'Sandstone')
        for i in range(5):
            a, d, q = rng.random() * math.tau, r * rng.uniform(0.1, 0.55), rng.uniform(1.0, 2.0)
            b.d.pol([(math.cos(a) * d + math.sin(math.tau * j / 9) * q * rng.uniform(0.7, 1.1), 0.036 + i * 0.002, math.sin(a) * d + math.cos(math.tau * j / 9) * q * rng.uniform(0.7, 1.1)) for j in range(9)], ('SandstoneDark', 'Sand')[i % 2])
        pos = lambda g, raio=r: (math.sin(math.radians(g)) * raio, math.cos(math.radians(g)) * raio)
        for i in range(n):
            g0, g1 = i * 360 / n, (i + 1) * 360 / n
            p, q = pos(g0), pos(g1)
            b.d.tube((p[0], 0, p[1]), (p[0], 1.15, p[1]), 0.075, 0.06, 5, 'WoodDark')
            if any(abs(((g0 + g1) / 2 - a + 180) % 360 - 180) < 190 / n for a in abre): continue
            for v in (0.5, 0.95): b.d.tube((p[0], v + rng.uniform(-0.05, 0.05), p[1]), (q[0], v + rng.uniform(-0.05, 0.05), q[1]), 0.045, None, 4, rng.choice(('WoodLight', 'PlankDark')), (False, False))
            b.casco([(c[0] * f, v, c[1] * f) for c in (p, q) for f in (0.99, 1.01) for v in (0, 1.05)])


def pilha_lenha(b, x, y, z, yaw=0, n=5, linhas=3, comp=1.5, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        for j in range(linhas):
            for i in range(n - j):
                u, v, r = (i - (n - j - 1) / 2) * 0.27, 0.125 + j * 0.21, rng.uniform(0.125, 0.14)
                b.m.tube((u, v, -comp / 2 + rng.uniform(-0.08, 0.08)), (u, v, comp / 2 + rng.uniform(-0.08, 0.08)), r, None, 6, rng.choice(('WoodDark', 'BarkDark', 'PlankDark')))
        b.solido(-n * 0.135, 0, -comp / 2, n * 0.135, linhas * 0.24, comp / 2)


runas_ = {
    'A': ((0, 0, 0.5, 1), (0.5, 1, 1, 0)), 'B': ((0, 0, 0, 1), (0, 1, 1, 0.5), (1, 0.5, 0, 0)), 'C': ((1, 1, 0, 0.5), (0, 0.5, 1, 0)), 'D': ((0, 0, 0, 1), (0, 0.5, 1, 0.5)), 'E': ((0, 0, 0, 1), (1, 0, 1, 1), (0, 0.5, 1, 0.5)),
    'F': ((0, 0, 0, 1), (0, 1, 1, 0.7)), 'G': ((0, 0, 1, 1), (0, 1, 1, 0)), 'H': ((0.5, 0, 0.5, 1), (0, 0.7, 1, 0.3)), 'I': ((0.5, 0, 0.5, 1),), 'J': ((0.5, 0, 0.5, 1), (0, 0, 0.5, 0.3)), 'L': ((0.2, 0, 0.2, 1), (0.2, 0, 1, 0.4)),
    'M': ((0, 0, 0, 1), (0, 1, 0.5, 0.5), (0.5, 0.5, 1, 1), (1, 1, 1, 0)), 'N': ((0, 0, 0, 1), (0, 0.8, 1, 0.2), (1, 0, 1, 1)), 'O': ((0.5, 0, 1, 0.5), (1, 0.5, 0.5, 1), (0.5, 1, 0, 0.5), (0, 0.5, 0.5, 0)), 'P': ((0, 0, 0, 1), (0, 1, 0.8, 0.7), (0.8, 0.7, 0, 0.45)),
    'Q': ((0.5, 0, 1, 0.5), (1, 0.5, 0.5, 1), (0.5, 1, 0, 0.5), (0, 0.5, 0.5, 0), (0.5, 0.5, 0.5, -0.2)), 'R': ((0, 0, 0, 1), (0, 1, 1, 0)), 'S': ((0, 1, 1, 0.65), (1, 0.65, 0, 0.35), (0, 0.35, 1, 0)), 'T': ((0.5, 0, 0.5, 1), (0, 0.7, 0.5, 1), (0.5, 1, 1, 0.7)),
    'U': ((0, 1, 0.5, 0), (0.5, 0, 1, 1)), 'V': ((0, 1, 0.5, 0), (0.5, 0, 1, 1), (0.5, 0, 0.5, 1)), 'X': ((0, 0, 1, 1), (0, 1, 1, 0), (0.5, 0, 0.5, 1)), 'Z': ((0, 1, 1, 1), (1, 1, 0, 0), (0, 0, 1, 0))}


def runas(b, texto, x, y, z, yaw=0, h=0.32, cor='Soot', camada='d', traco=0.13, brilha=None, alinha_=0.5):
    with b.frame(x, y, z, yaw):
        k = b.g if brilha else getattr(b, camada)
        passo, larg = h * 0.86, h * 0.56
        total = sum(passo if c != ' ' else passo * 0.7 for c in texto) - (passo - larg)
        u = total * alinha_
        for c in texto:
            if c == ' ':
                u -= passo * 0.7
                continue
            for x0, y0, x1, y1 in runas_[c]:
                p, q = Vector((u - x0 * larg, y0 * h)), Vector((u - x1 * larg, y1 * h))
                d = (q - p).normalized()
                o = Vector((-d.y, d.x)) * h * traco * 0.5
                e = d * h * traco * 0.35
                f = [p - e + o, p - e - o, q + e - o, q + e + o]
                if sum(f[i - 1].x * f[i].y - f[i].x * f[i - 1].y for i in range(4)) < 0: f = f[::-1]
                k.pol([(v.x, v.y, 0.012) for v in f], brilha or cor)
            u -= passo


def lapide(b, linhas, x, y, z, yaw=0, h=0.3, w=None, cor='CastleStoneLight', letra='Soot', moldura_='CastleStone', raspada=False, brilha=None):
    maior = max(len(l) for l in linhas) * h * 0.86
    w = w or maior + h * 1.6
    alto = (len(linhas) + (1 if raspada else 0)) * h * 1.55 + h * 0.9
    with b.frame(x, y, z, yaw):
        b.d.tijolo(-w / 2 - 0.09, -0.09, 0, w / 2 + 0.09, alto + 0.09, 0.05, moldura_, sem='t')
        b.d.tijolo(-w / 2, 0, 0.05, w / 2, alto, 0.075, cor, sem='t')
        for i, l in enumerate(linhas): runas(b, l, 0, alto - h * 1.45 - i * h * 1.55, 0.08, 0, h, letra, brilha=brilha)
        if raspada:
            rng = random.Random(7)
            yy = h * 0.62
            for i in range(13):
                u = -maior * 0.44 + maior * 0.88 * i / 12
                p, q = Vector((u + rng.uniform(-0.1, 0.1), yy + rng.uniform(-0.25, 0.1) * h)), Vector((u + rng.uniform(-0.16, 0.16), yy + rng.uniform(0.5, 1.0) * h))
                o = Vector(((q - p).y, -(q - p).x)).normalized() * 0.014
                b.d.pol([(v.x, v.y, 0.09) for v in (p + o, q + o, q - o, p - o)][::-1], 'CastleStoneDark')


import ABISMO_marcenaria
