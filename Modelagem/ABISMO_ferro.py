from ABISMO_meridiano import *
import ZM_ilha_pecas as ilha
import ZM_ilha_fora as ilha_fora
import ZM_tundra_pecas, ZM_tundra_historias, ZM_deserto_pecas

estilos['chapa'] = dict(estilos['liso'], base='SteelGrayLight', topo='SteelGrayDark', vao='SteelGrayDark')
estilos['chapa_branca'] = dict(estilos['liso'], base='LabWhite', topo='SteelGrayLight', vao='SteelGrayLight')
estilos['concreto'] = dict(estilos['liso'], base='Concrete', topo='ConcreteDark', vao='ConcreteDark')
estilos['dentro_mer'] = dict(estilos['liso'], base='PlasterCream', topo='SteelGrayLight', vao='SteelGrayLight')
perimetro = [(-6.5, 54), (-16, 54), (-40, 38), (-54, 16), (-55, -10), (-44, -36), (-20, -53), (12, -55), (40, -42), (54, -16), (54, 14), (40, 40), (16, 54), (6.5, 54)]


def tubo(b, p, q, r=0.05, cor='SteelGrayDark', camada='k', lados=4): getattr(b, camada).tube(p, q, r, None, lados, cor, (False, False), False, twist=math.pi / 4 if lados == 4 else 0)


def cerca_tela(b, a, c, h=2.6, arame=True, cor='SteelGrayDark'):
    L = math.dist(a, c)
    n = max(1, round(L / 3.0))
    with b.frame(a[0], 0, a[1], vento(a, c)):
        for i in range(n + 1):
            u = L * i / n
            b.k.tube((u, -0.2, 0), (u, h, 0), 0.05, None, 5, cor)
            if arame: b.d.tube((u, h, 0), (u, h + 0.4, 0.3), 0.025, None, 4, cor)
        for v in (0.1, h - 0.02): b.k.tube((0, v, 0), (L, v, 0), 0.028, None, 4, 'SteelGrayLight', (False, False))
        m = round(L / 0.42)
        for i in range(m):
            u0, u1 = L * i / m, min(L, L * i / m + 0.9)
            for x0, x1 in ((u0, u1), (u1, u0)):
                d = Vector((x1 - x0, h - 0.12)).normalized()
                o = Vector((-d.y, d.x)) * 0.011
                f = [(x0 - o.x, 0.1 - o.y), (x1 - o.x, h - 0.02 - o.y), (x1 + o.x, h - 0.02 + o.y), (x0 + o.x, 0.1 + o.y)]
                f = f if (f[1][0] - f[0][0]) * (f[2][1] - f[0][1]) > (f[1][1] - f[0][1]) * (f[2][0] - f[0][0]) else f[::-1]
                b.d.pol([(*q, 0.004) for q in f], 'SteelGrayLight')
                b.d.pol([(*q, -0.004) for q in f[::-1]], 'SteelGrayLight')
        if arame:
            for v, z in ((h + 0.14, 0.1), (h + 0.38, 0.29)): b.d.tube((0, v, z), (L, v, z), 0.012, None, 3, 'SteelGrayLight', (False, False))
        b.solido(0, 0, -0.05, L, h, 0.05)


def guarda_corpo(b, pts, y, h=1.05, cor='Hazard', poste='SteelGrayDark', camada='d', solido=True, passo=1.8, meio=True):
    k = getattr(b, camada)
    for p, q in zip(pts, pts[1:]):
        p, q = Vector((p[0], y if len(p) == 2 else p[1], p[-1])), Vector((q[0], y if len(q) == 2 else q[1], q[-1]))
        L = (q - p).length
        n = max(1, round(L / passo))
        for i in range(n + 1): k.tube(p.lerp(q, i / n), p.lerp(q, i / n) + Vector((0, h, 0)), 0.03, None, 4, poste, (False, False))
        for v in ((h, h * 0.55) if meio else (h,)): k.tube(p + Vector((0, v, 0)), q + Vector((0, v, 0)), 0.032 if v == h else 0.022, None, 5, cor if v == h else poste, (False, False))
        if solido: b.casco([w + Vector((dx, v, dz)) for w in (p, q) for v in (0, h) for dx, dz in ((0.04, 0.04), (-0.04, -0.04))])


def viga_i(b, p, q, w=0.24, h=0.3, cor='SteelGrayDark', camada='k'):
    p, q = Vector(p), Vector(q)
    d = q - p
    yaw = math.degrees(math.atan2(d.x, d.z))
    pitch = -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
    with b.frame(p.x, p.y, p.z, yaw, pitch):
        k = getattr(b, camada)
        L = d.length
        k.tijolo(-w / 2, h / 2 - 0.05, 0, w / 2, h / 2, L, cor)
        k.tijolo(-w / 2, -h / 2, 0, w / 2, -h / 2 + 0.05, L, cor)
        k.tijolo(-0.03, -h / 2 + 0.05, 0, 0.03, h / 2 - 0.05, L, cor, sem='bc')


def trelica(b, x0, x1, z0, z1, y0, y1, passo=2.4, r=0.13, fino=0.055, cor='SteelGrayDark', camada='k', faces='ftde', claro='SteelGrayLight'):
    cantos = [(x0, z0), (x1, z0), (x1, z1), (x0, z1)]
    for x, z in cantos: tubo(b, (x, y0, z), (x, y1, z), r, cor, camada)
    n = max(1, round((y1 - y0) / passo))
    nomes = 'tdfe'
    for i in range(4):
        if nomes[i] not in faces: continue
        a, c = cantos[i], cantos[(i + 1) % 4]
        for j in range(n):
            ya, yc = y0 + (y1 - y0) * j / n, y0 + (y1 - y0) * (j + 1) / n
            tubo(b, (a[0], ya, a[1]), (c[0], yc, c[1]), fino, claro, 'd' if j % 2 else camada)
            tubo(b, (c[0], ya, c[1]), (a[0], yc, a[1]), fino, claro, 'd' if j % 2 else camada)
            tubo(b, (a[0], yc, a[1]), (c[0], yc, c[1]), fino * 1.3, cor, camada)


def faixa_perigo(b, x0, x1, z0, z1, y, passo=0.5, camada='d', cores=('Hazard', 'ClothBlack')):
    longo = x1 - x0 > z1 - z0
    n = max(1, round((x1 - x0 if longo else z1 - z0) / passo))
    for i in range(n):
        if longo: q = (x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n, z0, z1)
        else: q = (x0, x1, z0 + (z1 - z0) * i / n, z0 + (z1 - z0) * (i + 1) / n)
        getattr(b, camada).quad((q[0], y, q[2]), (q[0], y, q[3]), (q[1], y, q[3]), (q[1], y, q[2]), cores[i % 2])


def holofote_alto(b, x, z, yaw=0, h=8.5, y=0.0, alcance=24.0, forca=3.0, cor='Frost', n=4):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-0.5, -0.1, -0.5, 0.5, 0.5, 0.5, 'Concrete', sem='b')
        b.solido(-0.4, 0, -0.4, 0.4, h * 0.5, 0.4)
        trelica(b, -0.18, 0.18, -0.18, 0.18, 0.5, h, 0.8, 0.045, 0.02, camada='d')
        b.k.tube((0, 0.5, 0), (0, h, 0), 0.05, None, 4, 'SteelGrayDark', (False, False))
        b.k.tijolo(-1.1, h, -0.1, 1.1, h + 0.12, 0.1, 'SteelGrayDark')
        for i in range(n):
            u = -0.9 + 1.8 * i / max(1, n - 1)
            with b.frame(u, h + 0.36, 0.1, 0, 32):
                b.k.box((0, 0, 0), (0.42, 0.42, 0.24), 'JumpOrange', bevel=0.04)
                b.g.tijolo(-0.17, -0.17, 0.12, 0.17, 0.17, 0.135, cor, sem='t')
        luz(b, 0, h + 0.05, 0.9, cor, alcance, forca, 0.02, 0.6)


def container_mer(b, x, y, z, yaw=0, cor='AirlinerTeal', comp=6.0, aberto=True, texto='NADIR', seed=1):
    w, h, t = 2.5, 2.6, 0.07
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        for s in (-1, 1):
            b.k.tijolo(min(s * (w / 2 - 0.006), s * (w / 2 - t)), 0.12, -comp / 2 + 0.006, max(s * (w / 2 - 0.006), s * (w / 2 - t)), h - 0.1, comp / 2 - 0.006, cor, sem='bc')
            n = 14
            for i in range(n):
                if i % 2: continue
                z0 = -comp / 2 + 0.15 + (comp - 0.3) * i / n
                b.d.tijolo(min(s * w / 2, s * (w / 2 + 0.045)), 0.2, z0, max(s * w / 2, s * (w / 2 + 0.045)), h - 0.2, z0 + (comp - 0.3) / n, cor, sem='b' + ('e' if s > 0 else 'd'))
            b.d.tijolo(min(s * w / 2, s * (w / 2 + 0.052)), h * 0.55 - 0.42, -comp * 0.33, max(s * w / 2, s * (w / 2 + 0.052)), h * 0.55 + 0.42, comp * 0.33, cor, sem='e' if s > 0 else 'd')
            with b.frame(s * (w / 2 + 0.056), h * 0.55, 0, s * 90): escrita(b, texto, 0, 0, 0, 0, 0.62, 'EyeWhite', largura=comp * 0.6)
            b.solido(min(s * w / 2, s * (w / 2 - 0.12)), 0, -comp / 2, max(s * w / 2, s * (w / 2 - 0.12)), h, comp / 2)
        b.k.tijolo(-w / 2, 0.0, -comp / 2, w / 2, 0.14, comp / 2, 'SteelGrayDark')
        b.k.tijolo(-w / 2, h - 0.12, -comp / 2, w / 2, h, comp / 2, tom(cor) if cor in sombras else cor)
        b.solido(-w / 2, 0, -comp / 2, w / 2, 0.14, comp / 2)
        b.solido(-w / 2, h - 0.12, -comp / 2, w / 2, h, comp / 2)
        b.k.tijolo(-w / 2 + 0.006, 0.12, -comp / 2 + 0.006, w / 2 - 0.006, h - 0.1, -comp / 2 + t, cor, sem='bc')
        b.solido(-w / 2, 0, -comp / 2, w / 2, h, -comp / 2 + 0.12)
        for sx in (-1, 1):
            for sz in (-1, 1): b.d.quina(sx * w / 2 - 0.09, -0.004, sz * comp / 2 - 0.09, sx * w / 2 + 0.09, h + 0.02, sz * comp / 2 + 0.09, 'SteelGrayDark', ch=0.016, eixo=1)
        for s in (-1, 1):
            giro_ = (100 if s > 0 else -100) if aberto and (s > 0 or rng.random() < 0.5) else 0
            with b.frame(s * (w / 2 - 0.04), 0, comp / 2, giro_ * 1):
                a, c = sorted((0, -s * (w / 2 - 0.042)))
                b.k.tijolo(a, 0.14, -0.05, c, h - 0.12, 0.05, cor)
                for q in (0.3, 0.75): b.d.tube(((a + c) / 2 + (q - 0.5) * 0.8, 0.2, 0.08), ((a + c) / 2 + (q - 0.5) * 0.8, h - 0.2, 0.08), 0.025, None, 5, 'MetalLight')
                b.solido(a, 0.14, -0.06, c, h - 0.12, 0.06)
    return h


def heliponto(b, x, z, r=8.5, y=0.25):
    n = 12
    anel = lambda q, v: [(x + math.sin(math.tau * (i + 0.5) / n) * q, v, z + math.cos(math.tau * (i + 0.5) / n) * q) for i in range(n)]
    b.k.rings([anel(r + 0.8, -0.3), anel(r + 0.8, 0.02), anel(r, y)], 'ConcreteDark', (False, False))
    b.k.pol(anel(r, y), 'Asphalt')
    b.casco(anel(r + 0.8, -0.3) + anel(r + 0.8, 0.02) + anel(r, y))
    for i in range(n * 2):
        a0, a1 = math.tau * i / (n * 2), math.tau * (i + 0.72) / (n * 2)
        q = lambda a, rr: (x + math.sin(a) * rr, y + 0.012, z + math.cos(a) * rr)
        b.d.quad(q(a0, r * 0.76), q(a0, r * 0.82), q(a1, r * 0.82), q(a1, r * 0.76), 'EyeWhite')
    for u0, u1, v0, v1 in ((-2.0, -1.2, -2.6, 2.6), (1.2, 2.0, -2.6, 2.6), (-1.2, 1.2, -0.4, 0.4)): b.d.quad((x + u0, y + 0.012, z + v0), (x + u0, y + 0.012, z + v1), (x + u1, y + 0.012, z + v1), (x + u1, y + 0.012, z + v0), 'Hazard')
    for i in range(n):
        p = anel(r * 0.95, y)[i]
        b.d.tube(p, (p[0], y + 0.1, p[2]), 0.1, 0.08, 6, 'MetalDark')
        b.g.blob((p[0], y + 0.13, p[2]), 0.075, 'LightBladeGreen' if i % 2 else 'Frost', 0)
    luz(b, x, y + 1.2, z, 'LightBladeGreen', 13, 1.2, 0.0, 0.5)


def biruta(b, x, y, z, h=5.0):
    b.k.tube((x, y, z), (x, y + h, z), 0.06, 0.04, 5, 'EyeWhite')
    for s in (-1, 1): b.d.tube((x, y + h - 0.12, z), (x + 0.12, y + h - 0.12 + s * 0.23, z), 0.012, None, 4, 'MetalLight')
    pts = [(x + 0.1 + i * 0.42, y + h - 0.12 - (i / 5) ** 2 * 0.7, z) for i in range(6)]
    b.d.path(pts, [0.24 - i * 0.026 for i in range(6)], 7, 'JumpOrange', (False, False), smooth=True)
    b.d.path(pts, [0.225 - i * 0.026 for i in range(6)], 7, 'EyeWhite', (False, False), smooth=True)
    b.solido(x - 0.08, y, z - 0.08, x + 0.08, y + h, z + 0.08)


def radar_teto(b, r_, x, z, yaw=0):
    with b.frame(x, 0, z, yaw):
        b.k.tijolo(-2.4, -0.3, -2.4, 2.4, 2.8, 2.4, 'Concrete', sem='b')
        b.solido(-2.4, -0.3, -2.4, 2.4, 2.8, 2.4)
        b.d.tijolo(-2.55, 2.6, -2.55, 2.55, 2.85, 2.55, 'ConcreteDark')
        for s in (-1, 1): faixa_perigo(b, -2.4, 2.4, s * 2.6 - 0.12, s * 2.6 + 0.12, 0.03)
        placa_mer(b, 'SONDAGEM DO TETO', 0, 1.7, 2.43, 0, 2.6, 0.6, sub='NÃO PERMANECER SOB A ANTENA')
        trelica(b, -1.2, 1.2, -1.2, 1.2, 2.85, 6.4, 1.8, 0.12, 0.05)
        b.k.tijolo(-1.5, 6.4, -1.5, 1.5, 6.6, 1.5, 'SteelGrayDark')
        b.solido(-1.5, 2.85, -1.5, 1.5, 6.6, 1.5)
        guarda_corpo(b, [(-1.45, 1.45), (1.45, 1.45), (1.45, -1.45), (-1.45, -1.45), (-1.45, 1.45)], 6.6)
        escada_marinheiro(b, 1.36, 0.0, 2.85, 6.7, 90)
        escada(b, -2.36 - comprimento_escada(0.0, 2.85, 0.27), -1.7, 90, 0.0, 2.85, 1.2, 'MetalPlate', 'SteelGrayDark', ('ferro', 'ferro'), 0.27, False)
        saque(b, -0.9, 2.86, 1.98, 0, 'Tools', 0.7)
        r_.pilha[:] = b.pilha
        with r_.frame(0, 6.6, 0):
            k = r_.k
            k.tube((0, 0, 0), (0, 1.3, 0), 0.62, 0.5, 10, 'SteelGrayDark')
            for s in (-1, 1): k.tijolo(s * 1.0 - 0.14, 1.03, -0.4, s * 1.0 + 0.14, 2.9, 0.4, 'JumpOrange', sem='b')
            k.tijolo(-1.18, 1.0, -0.5, 1.18, 1.4, 0.5, 'SteelGrayDark')
            with r_.frame(0, 2.6, 0, 0, -58):
                n = 18
                perfil = [(0.1, 0.35), (1.3, 0.5), (2.7, 1.05), (4.2, 2.1)]
                anel = lambda q, d: [(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, d) for i in range(n)]
                for (q0, d0), (q1, d1) in zip(perfil, perfil[1:]):
                    a, c, e, f = anel(q0, d0), anel(q1, d1), anel(q0, d0 - 0.1), anel(q1, d1 - 0.1)
                    for i in range(n):
                        j = (i + 1) % n
                        k.quad(a[i], a[j], c[j], c[i], 'LabWhite')
                        k.quad(e[j], e[i], f[i], f[j], 'SteelGrayLight')
                a, c = anel(4.2, 2.1), anel(4.2, 2.0)
                for i in range(n): k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], 'HullRed')
                for i in range(0, n, 3): r_.d.path([Vector(anel(q, d - 0.16)[i]) for q, d in perfil], 0.05, 4, 'SteelGrayDark', smooth=False)
                for i in (1, 7, 13): k.tube(anel(3.4, 1.55)[i], (0, 0, 3.7), 0.05, None, 4, 'SteelGrayDark', (False, False))
                k.tube((0, 0, 3.45), (0, 0, 4.1), 0.22, 0.14, 8, 'HullRed')
                r_.g.blob((0, 0, 4.2), 0.12, 'LightBladeRed', 0)
                k.tube((0, 0, -0.5), (0, 0, 0.4), 0.45, 0.8, 10, 'SteelGrayDark')


def escada_marinheiro(b, x, z, y0, y1, yaw=0, cor='Hazard'):
    with b.frame(x, 0, z, yaw):
        for s in (-1, 1): b.d.tube((s * 0.24, y0, 0.12), (s * 0.24, y1 + 0.9, 0.12), 0.025, None, 4, cor)
        n = round((y1 - y0) / 0.3)
        for i in range(n): b.d.tube((-0.24, y0 + 0.2 + i * 0.3, 0.12), (0.24, y0 + 0.2 + i * 0.3, 0.12), 0.018, None, 4, 'MetalLight', (False, False))


def torre_guarda(b, x, z, yaw=0, h=5.0, quem='escavador', seed=1):
    with b.frame(x, 0, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): b.k.tijolo(sx * 1.4 - 0.3, -0.2, sz * 1.4 - 0.3, sx * 1.4 + 0.3, 0.25, sz * 1.4 + 0.3, 'Concrete', sem='b')
        trelica(b, -1.4, 1.4, -1.4, 1.4, 0.2, h, 2.4, 0.1, 0.045)
        for sx in (-1, 1):
            for sz in (-1, 1): b.solido(sx * 1.4 - 0.12, 0, sz * 1.4 - 0.12, sx * 1.4 + 0.12, h, sz * 1.4 + 0.12)
        b.k.tijolo(-1.8, h - 0.16, -1.8, 1.8, h + 0.14, 1.8, 'MetalPlateDark', topo='MetalPlate')
        b.solido(-1.8, h, -1.8, 1.8, h + 0.14, 1.8)
        for (a, c) in (((-1.75, 1.75), (1.75, 1.75)), ((1.75, 1.75), (1.75, -1.75)), ((-1.75, -1.75), (-1.75, 1.75)), ((1.75, -1.75), (0.5, -1.75))):
            muro(b, a, c, h + 0.14, 1.0, 0.07, [], fora='chapa', dentro='chapa', pedras=False, fecha=(True, True))
        for sx in (-1, 1):
            for sz in (-1, 1): tubo(b, (sx * 1.7, h, sz * 1.7), (sx * 1.7, h + 2.5, sz * 1.7), 0.05)
        piramide(b, -1.7, 1.7, -1.7, 1.7, h + 2.5, 0.7, estilo('liso', base='SteelGrayDark', tons=('SteelGrayDark',), raros=('SteelGrayDark',), topo='SteelGrayLight'), 0.3, 0, seed, False, None, estilo('liso', base='SteelGrayDark'))
        with b.frame(1.2, h + 1.25, 1.7, 0, 20):
            b.d.box((0, 0.12, 0.1), (0.4, 0.4, 0.36), 'SteelGrayDark', bevel=0.04)
            b.g.tijolo(-0.15, -0.03, 0.28, 0.15, 0.27, 0.295, 'Frost', sem='t')
        luz(b, 1.2, h + 1.2, 2.6, 'Frost', 16, 2.2)
        L = comprimento_escada(0, h + 0.14, 0.26, 0.21)
        escada(b, -1.1, -1.8 - L, 0, 0, h + 0.14, 1.15, 'MetalPlate', 'SteelGrayDark', ('ferro', 'ferro'), 0.26, False, 0.21)
        if quem: posto(b, 0.2, h + 0.14, 0.8, 0, quem, 4)
        caixa(b, -1.2, h + 0.14, 1.1, 180, 'militar') if seed % 2 else saque(b, -1.1, h + 0.14, 1.0, 180, 'Military', 0.7)


def tenda_militar(b, x, z, yaw=0, w=6.0, d=9.0, h=3.1, cor='ClothOlive', seed=1, camas=4):
    with b.frame(x, 0, z, yaw):
        lado = 1.3
        perfil = [(-w / 2, 0.0), (-w / 2, lado), (0.0, h), (w / 2, lado), (w / 2, 0.0)]
        n = 4
        for (xa, ya), (xb, yb) in zip(perfil, perfil[1:]):
            for i in range(n):
                z0, z1 = -d / 2 + d * i / n, -d / 2 + d * (i + 1) / n
                cc = cor if (i + (xa < 0)) % 2 else 'OliveDark' if cor == 'ClothOlive' else tom(cor)
                b.k.quad((xa, ya, z1), (xb, yb, z1), (xb, yb, z0), (xa, ya, z0), cc)
                b.k.quad((xa * 0.99, ya - 0.02, z0), (xb * 0.99, yb - 0.02, z0), (xb * 0.99, yb - 0.02, z1), (xa * 0.99, ya - 0.02, z1), 'OliveDark')
            b.casco([(xx * f, yy, zz) for xx, yy in ((xa, ya), (xb, yb)) for f in (1.0, 0.97) for zz in (-d / 2, d / 2)])
        for s in (-1, 1):
            z_ = s * d / 2
            meio = 1.0
            tri = [(-w / 2, 0.0), (-w / 2, lado), (0.0, h), (0.0, 2.35), (-meio, 2.2), (-meio, 0.0)]
            for m in (-1, 1):
                q = [(px * m, py, z_) for px, py in tri]
                b.k.pol(q if (m > 0) == (s < 0) else q[::-1], cor)
                b.k.pol([(px, py, z_ - s * 0.02) for px, py, _ in (q[::-1] if (m > 0) == (s < 0) else q)], 'OliveDark')
                b.casco([(px, py, z_ + e) for px, py, _ in (q[0], q[1], q[4], q[5]) for e in (-0.03, 0.03)])
                b.casco([(px, py, z_ + e) for px, py, _ in (q[1], q[2], q[3], q[4]) for e in (-0.03, 0.03)])
                f = [(m * meio, 0.02, z_ + s * 0.02), (m * meio, 2.2, z_ + s * 0.02), (m * (meio + 0.5), 1.9, z_ + s * 0.35), (m * (meio + 0.45), 0.02, z_ + s * 0.4)]
                b.d.pol(f, 'OliveLight')
                b.d.pol(f[::-1], 'OliveDark')
        b.d.tube((0, 0.06, 0), (0, h - 0.03, 0), 0.065, None, 10, 'WoodDark', (False, False), True)
        b.d.tube((0, 0.06, 0), (0, 0.2, 0), 0.11, 0.09, 10, 'MetalDark', (False, True), True)
        b.solido(-0.08, 0, -0.08, 0.08, h - 0.1, 0.08)
        for s in (-1, 1):
            for i in range(4):
                z_ = -d / 2 + 0.4 + (d - 0.8) * i / 3
                b.d.tube((s * w / 2, lado, z_), (s * (w / 2 + 1.1), 0.02, z_), 0.012, None, 3, 'Rope', (False, False))
                b.d.tube((s * (w / 2 + 1.1), -0.05, z_), (s * (w / 2 + 1.0), 0.2, z_), 0.025, None, 4, 'WoodLight')
        laje(b, -w / 2 + 0.15, w / 2 - 0.15, -d / 2 + 0.1, d / 2 - 0.1, 0.06, 0.1, 'PlankDark', piso='tabua', sem_teto=True)
        for i in range(camas):
            s = -1 if i % 2 else 1
            mer(b, 'cama_ferro', s * (w / 2 - 0.85), 0.06, -d / 2 + 1.5 + (i // 2) * 2.5, 0, i + seed, manta=('ClothOlive', 'ClothKhaki')[i % 2])
        mer(b, 'armario_metal', 1.55, 0.06, d / 2 - 0.32, 180, seed, n=2, cor='ClothOlive', h=1.62)
        mer(b, 'caixote', -1.7, 0.06, d / 2 - 0.6, 8, seed + 1, s=0.7)
        b.mg.tube((0, h - 0.75, 1.2), (0, h - 0.6, 1.2), 0.12, 0.05, 7, 'Flash')
        luz(b, 0, h - 0.95, 1.2, 'Flash', 7.5, 1.7, 0.06)
        sala(b, 0, 0.06, 0, w - 1.6, d - 2.0, 3, 'Military')


def rack_cilindros(b, x, z, yaw=0, n=7, andares=2, brilho='LumeCyan', y=0.0, vazios=0.2, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        w = n * 0.42 + 0.2
        for sx in (-1, 0, 1):
            for sz in (-1, 1): b.k.tijolo(sx * w / 2 - 0.04, 0, sz * 0.62 - 0.04, sx * w / 2 + 0.04, andares * 0.9 + 0.2, sz * 0.62 + 0.04, 'JumpOrange', sem='b')
        for j in range(andares):
            v = 0.2 + j * 0.9
            for sz in (-1, 1): b.k.tijolo(-w / 2, v - 0.06, sz * 0.62 - 0.05, w / 2, v, sz * 0.62 + 0.05, 'SteelGrayDark')
            for i in range(n):
                if rng.random() < vazios: continue
                u = -w / 2 + 0.31 + i * 0.42
                b.d.tube((u, v + 0.18, -0.78), (u, v + 0.18, 0.78), 0.17, None, 10, 'SteelGrayLight', (True, True))
                for q in (-0.46, 0.46): b.d.tube((u, v + 0.18, q - 0.04), (u, v + 0.18, q + 0.04), 0.19, None, 10, 'SteelGrayDark')
                b.g.tube((u, v + 0.18, -0.2), (u, v + 0.18, 0.2), 0.178, None, 10, brilho, (False, False))
                b.d.tube((u, v + 0.18, 0.78), (u, v + 0.18, 0.92), 0.06, 0.04, 6, 'HullRed')
        b.solido(-w / 2, 0, -0.8, w / 2, andares * 0.9 + 0.2, 0.8)
        luz(b, 0, andares * 0.9 + 0.7, 0.4, brilho, 8, 1.6, 0.05, 0.7)


def guindaste_portico(b, x, z, yaw=0, w=9.0, h=6.2, carro=1.6, gancho=2.4):
    with b.frame(x, 0, z, yaw):
        for s in (-1, 1):
            for d in (-1, 1):
                viga_i(b, (s * w / 2, 0.2, d * 1.7), (s * w / 2, h, d * 0.35), 0.24, 0.24, 'JumpOrange')
                b.k.tijolo(s * w / 2 - 0.3, -0.1, d * 1.7 - 0.3, s * w / 2 + 0.3, 0.25, d * 1.7 + 0.3, 'ConcreteDark', sem='b')
                b.solido(s * w / 2 - 0.2, 0, d * 1.7 - 0.2, s * w / 2 + 0.2, 2.5, d * 1.7 + 0.2)
            tubo(b, (s * w / 2, 2.4, -1.1), (s * w / 2, 2.4, 1.1), 0.07, 'JumpOrange')
        for d in (-0.35, 0.35): viga_i(b, (-w / 2 - 0.6, h, d), (w / 2 + 0.6, h, d), 0.24, 0.4, 'JumpOrange')
        b.k.box((carro, h + 0.32, 0), (0.9, 0.4, 1.1), 'SteelGrayDark', bevel=0.04)
        for d in (-0.08, 0.08): b.d.tube((carro, h + 0.2, d), (carro, gancho + 0.4, d), 0.015, None, 4, 'MetalLight', (False, False))
        b.d.box((carro, gancho + 0.3, 0), (0.24, 0.3, 0.2), 'Hazard', bevel=0.03)
        b.d.path([(carro, gancho + 0.15, 0), (carro, gancho - 0.08, 0), (carro + 0.12, gancho - 0.16, 0), (carro + 0.17, gancho - 0.02, 0)], 0.03, 5, 'MetalLight', smooth=False)
        placa_mer(b, 'CARGA MÁX. 8 T', 0, h, 0.5, 0, 2.2, 0.4, 'ClothBlack', 'Hazard')


def boca_mina(b, x, z, yaw=0, fundo=9.0, seed=1, w=3.4, h=3.2, saida=False, rocha='CavernRock', loot='mina', aceso=True):
    rng = random.Random(seed)
    with b.frame(x, 0, z, yaw):
        for i in range(17):
            a = math.pi * i / 16
            for camada, dx, dy, r in ((0, w / 2 + 2.0, h + 1.4, 1.75), (1, w / 2 + 3.9, h + 2.7, 2.6)):
                q = Vector((math.cos(a) * dx, math.sin(a) * dy))
                if q.y < 0.5 and camada: continue
                zz = -1.5 - camada * 2.4 + rng.uniform(-0.5, 0.5)
                b.k.blob((q.x, max(0.5, q.y), zz), (r * rng.uniform(0.85, 1.05), r * rng.uniform(0.8, 1.05), r * rng.uniform(0.9, 1.2)), rng.choice((rocha, 'CavernRockDark', 'SlateDark')), 0, 0.16, rng.randrange(999))
        for i in range(8):
            zz = -3.4 - i * (fundo - 1.6) / 8
            for s in (-1, 1): b.k.blob((s * (w / 2 + 2.0), 1.5, zz), (2.1, 2.7, 1.9), rng.choice((rocha, 'CavernRockDark')), 0, 0.18, rng.randrange(999))
            b.k.blob((rng.uniform(-0.6, 0.6), h + 1.9, zz), (3.0, 1.9, 1.9), rng.choice((rocha, 'CavernRockDark')), 0, 0.18, rng.randrange(999))
        for s in (-1, 1):
            b.solido(s * (w / 2 + 0.05) - (0 if s > 0 else 3.4), 0, -fundo - 1.0, s * (w / 2 + 0.05) + (3.4 if s > 0 else 0), h + 2.2, -0.9)
            b.k.quad(*[(s * (w / 2 + 0.05), y_, z_) for y_, z_ in (((-0.1, -fundo), (-0.1, -0.6), (h, -0.6), (h, -fundo)) if s > 0 else ((-0.1, -0.6), (-0.1, -fundo), (h, -fundo), (h, -0.6)))], 'CavernRockDark')
        b.solido(-w / 2 - 3.4, h, -fundo - 1.0, w / 2 + 3.4, h + 2.4, -0.9)
        b.k.quad((-w / 2 - 0.1, h, -fundo), (w / 2 + 0.1, h, -fundo), (w / 2 + 0.1, h, -0.6), (-w / 2 - 0.1, h, -0.6), 'CavernRockDark')
        for i in range(4):
            zz = -0.5 - i * (fundo - 1.4) / 3.4
            for s in (-1, 1):
                b.k.tijolo(s * (w / 2 - 0.16) - 0.15, 0, zz - 0.15, s * (w / 2 - 0.16) + 0.15, h - 0.2, zz + 0.15, 'WoodDark', sem='bc')
                b.solido(s * (w / 2 - 0.16) - 0.13, 0, zz - 0.13, s * (w / 2 - 0.16) + 0.13, h - 0.2, zz + 0.13)
                b.d.tube((s * (w / 2 - 0.2), h - 0.95, zz), (s * (w / 2 - 0.85), h - 0.25, zz), 0.07, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
            b.k.tijolo(-w / 2 - 0.15, h - 0.3, zz - 0.17, w / 2 + 0.15, h, zz + 0.17, 'WoodDark')
        if not saida:
            entulho(b, 0, 0, -fundo + 0.7, 1.8, 16, 0.9, seed, (rocha, 'CavernRockDark', 'SlateDark'), True, True, 'CavernRockDark', 'k')
            b.k.quad((-w / 2 - 0.1, -0.1, -fundo + 0.1), (w / 2 + 0.1, -0.1, -fundo + 0.1), (w / 2 + 0.1, h, -fundo + 0.1), (-w / 2 - 0.1, h, -fundo + 0.1), 'Black')
            b.solido(-w / 2 - 0.1, 0, -fundo - 0.6, w / 2 + 0.1, h, -fundo + 0.3)
        cristais(b, -w / 2 + 0.3, 0, -fundo * 0.55, 0.5, 1.1, 6, seed=seed, alcance=5.0)
        cristais(b, w / 2 - 0.1, 1.7, -fundo * 0.38, 0.4, 0.8, 5, seed=seed + 3, yaw=-90, pitch=0, roll=70)
        if aceso:
            with interno(b): lanterna(b, 0.5, h - 1.0, -2.6, 0, 'teto', alcance=8, forca=1.8, haste=0.62)
        if loot: caixa(b, -w / 2 + 0.72, 0.02, -fundo + 2.9, 90, loot)


def comando(b):
    y0, y1, t = 0.2, 3.7, 0.22
    cx = (-7.0, 7.0, -4.4, 4.4)
    laje(b, *cx, y0, 0.5, 'ConcreteDark', piso=None, sem_teto=True)
    fs = [furo(-3.0, 4.4, 1.3, y0, y0 + 2.3, 'vao'), furo(3.0, 4.4, 4.2, 1.2, 2.6, 'vao'), furo(-7.0, 0.6, 2.4, 1.2, 2.6, 'vao'), furo(7.0, -1.2, 1.2, y0, y0 + 2.3, 'vao'), furo(-1.0, -4.4, 2.2, 1.4, 2.5, 'vao')]
    paredes(b, ret(*cx), y0, y1 - y0 - 0.25, t, fs, fora='concreto', dentro='dentro_mer', pedras=False, tampa=False, seed=3)
    vao = (-6.7, -5.4, -3.0, 1.7)
    laje(b, cx[0] - 0.15, cx[1] + 0.15, cx[2] - 0.15, cx[3] + 0.15, y1, 0.25, 'FloorTile', [vao], teto='ConcreteDark', lado='ConcreteDark')
    fs2 = [furo(0.0, 4.4, 10.8, y1 + 0.95, y1 + 2.3, 'vao'), furo(-7.0, 1.0, 4.8, y1 + 0.95, y1 + 2.3, 'vao'), furo(7.0, 1.0, 1.2, y1, y1 + 2.3, 'vao'), furo(2.0, -4.4, 3.0, y1 + 1.2, y1 + 2.2, 'vao')]
    paredes(b, ret(*cx), y1, 2.9, t, fs2, fora='chapa_branca', dentro='dentro_mer', pedras=False, tampa=False, seed=4)
    for (x, z, w, lo, hi, yaw) in ((3.0, 4.4, 4.2, 1.2, 2.6, 0), (-7.0, 0.6, 2.4, 1.2, 2.6, -90), (-1.0, -4.4, 2.2, 1.4, 2.5, 180), (0.0, 4.4, 10.8, y1 + 0.95, y1 + 2.3, 0), (-7.0, 1.0, 4.8, y1 + 0.95, y1 + 2.3, -90), (2.0, -4.4, 3.0, y1 + 1.2, y1 + 2.2, 180)): vidraca_mer(b, x, z, w, lo, hi, yaw)
    laje(b, cx[0] - 0.6, cx[1] + 0.6, cx[2] - 0.6, cx[3] + 0.9, y1 + 3.12, 0.24, 'SteelGrayLight', teto='PlasterWhite', lado='SteelGrayDark')
    for z, yaw in ((4.4 + t / 2 + 0.006, 0), (-4.4 - t / 2 - 0.006, 180)):
        with b.frame(0, 0, z, yaw):
            b.d.quad((-7.1, y1 + 0.2, 0), (7.1, y1 + 0.2, 0), (7.1, y1 + 0.62, 0), (-7.1, y1 + 0.62, 0), 'AirlinerTeal')
            b.d.quad((-7.1, y1 + 0.1, 0), (7.1, y1 + 0.1, 0), (7.1, y1 + 0.15, 0), (-7.1, y1 + 0.15, 0), 'JumpOrange')
            escrita(b, 'MERIDIANO', -3.4 if yaw == 0 else 0, y1 + 0.41, 0.008, 0, 0.3, 'EyeWhite')
            if yaw == 0: escrita(b, 'TERRAÇO DE FERRO', 3.2, y1 + 0.41, 0.008, 0, 0.26, 'EyeWhite')
    for x, z, yaw, kind in ((-3.0, 4.4, 0, 'ferro'), (7.0, -1.2, 90, 'ferro')):
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1): b.d.tijolo(s * 0.7 - 0.05, y0, -0.15, s * 0.7 + 0.05, y0 + 2.3, 0.17, 'SteelGrayDark')
            b.d.tijolo(-0.75, y0 + 2.3, -0.15, 0.75, y0 + 2.4, 0.17, 'SteelGrayDark')
            b.marca('folha', kind, 0, y0 + 0.012, 0, 0, 1.24, 2.26)
            b.k.tijolo(-1.0, 0, 0.1, 1.0, y0, 1.4, 'ConcreteDark', sem='bt')
            b.solido(-1.0, 0, 0.1, 1.0, y0, 1.4)
            b.k.tijolo(-1.2, y0 + 2.55, 0, 1.2, y0 + 2.65, 1.3, 'SteelGrayDark')
            b.g.tijolo(-0.2, y0 + 2.46, 0.5, 0.2, y0 + 2.54, 0.7, 'Flash', sem='c')
            luz(b, 0, y0 + 2.2, 0.9, 'Flash', 7, 1.6)
    with b.frame(7.0, y1, 1.0, 90):
        for s in (-1, 1): b.d.tijolo(s * 0.65 - 0.05, 0, -0.15, s * 0.65 + 0.05, 2.3, 0.17, 'SteelGrayDark')
        b.marca('folha', 'ferro', 0, 0.012, 0, 0, 1.14, 2.26)
    b.k.tijolo(7.0, y1 - 0.16, -3.4, 9.6, y1, 3.6, 'MetalPlateDark', topo='MetalPlate')
    b.solido(7.0, y1 - 0.42, -3.4, 9.6, y1, 3.6)
    for x0, x1, z0, z1 in ((9.47, 9.585, -3.385, 3.585), (7.11, 9.47, 3.47, 3.585), (7.11, 8.15, -3.385, -3.27)): b.k.tijolo(x0, y1 - 0.42, z0, x1, y1 - 0.13, z1, 'SteelGrayDark', sem='c')
    for z in (-3.2, 3.4): tubo(b, (9.4, 0, z), (9.4, y1 - 0.16, z), 0.09)
    guarda_corpo(b, [(7.15, 3.5), (9.5, 3.5), (9.5, -2.0)], y1)
    guarda_corpo(b, [(8.2, -3.3), (7.15, -3.3)], y1)
    escada_ate(b, 8.85, -3.4, 0, 0, y1, 1.2, cor='MetalPlate', lado='SteelGrayDark', guarda=('ferro', 'ferro'), piso=0.27, cheia=False)
    escada(b, -6.05, 2.7, 180, y0, y1, 1.2, 'MetalPlate', 'SteelGrayDark', ('ferro', None), 0.27, False)
    guarda_corpo(b, [(vao[1] + 0.06, vao[2]), (vao[1] + 0.06, vao[3] + 0.06), (vao[0] - 0.1, vao[3] + 0.06)], y1, camada='m')
    mer(b, 'painel_controle', 1.25, y0, -3.9, 0, 3, ligado=True, w=2.0, tela='LumeCyan')
    mer(b, 'servidor', 3.6, y0, -3.8, 0, 2, n=3)
    f = mer(b, 'mesa_escritorio', 5.4, y0, 2.9, 180, 5, itens=('papel', 'telefone', 'computador'))
    mer(b, 'computador_antigo', *f.ponto('computador'), 180, 2, ligado=True, tela='LumeCyan')
    mer(b, 'cadeira_giratoria', 5.3, y0, 1.9, 10, 3)
    mesa_mapa_teto(b, 1.8, y0, 0.6)
    mesa_campo(b, -4.0, y0, -3.85, 0, 1.4, 0.75, 0.76, ('radio', 'cafe', 'papeis'), 11)
    mer(b, 'cadeira_giratoria', -4.0, y0, -2.95, 185, 6)
    mer(b, 'quadro_avisos', -4.0, y0 + 1.75, -4.28, 0, 4, w=1.4, h=0.9, titulo='ESCALA')
    mer(b, 'arquivo_gaveta', -2.72, y0, -3.95, 0, 2, n=2)
    mer(b, 'mesa_reuniao', -3.4, y0, -0.6, 0, 5, w=2.2, d=1.0)
    for i, (x, z, yaw) in enumerate(((-3.95, -1.55, 0), (-2.85, -1.55, 8), (-3.95, 0.35, 176), (-2.85, 0.35, 186))): mer(b, 'cadeira', x, y0, z, yaw, 20 + i)
    mer(b, 'quadro_mapa', 6.86, y0 + 1.65, 1.9, -90, 3, w=2.4, h=1.2)
    mer(b, 'extintor', 6.87, y0, 0.05, -90, 2)
    mer(b, 'cabideiro', -0.95, y0 + 1.55, 4.28, 180, 4, n=4, cor='ClothOlive')
    mer(b, 'bebedouro', 0.45, y0, 4.12, 180, 2)
    mer(b, 'relogio_parede', -3.0, y0 + 2.85, 4.28, 180, 3, hora=4, minuto=40)
    mer(b, 'armario_metal', 6.5, y0, -3.2, -90, 4, n=3, cor='LabTeal')
    cz = y1 - 0.26
    for x in (-3.0, 2.4):
        b.mg.tijolo(x - 0.7, cz - 0.05, -0.14, x + 0.7, cz, 0.14, 'Flash', sem='c')
        luz(b, x, cz - 0.4, 0, 'Flash', 9, 1.9, 0.03)
        b.mg.tijolo(x - 0.7, y1 + 2.83, -0.14, x + 0.7, y1 + 2.88, 0.14, 'Flash', sem='c')
        luz(b, x, y1 + 2.45, 0, 'Flash', 9, 1.8, 0.03)
    f = mer(b, 'mesa_escritorio', 3.4, y1, 2.6, 180, 7, itens=('papel', 'telefone', 'caneca', 'pasta'), w=1.9, tampo='WoodDark')
    papel(b, 3.0, y1 + 0.765, 2.5, 185, 'abismo_ferro', 0)
    mer(b, 'cadeira_giratoria', 3.4, y1, 1.6, 20, 5, cor='CharLeatherDark')
    quarto_comandante(b, y1)
    for sx, sz in ((1, 1), (1, -1), (-1, 1), (-1, -1)):
        x0, x1 = sorted((sx * 6.89, sx * 6.84))
        z0, z1 = sorted((sz * 4.29, sz * 4.24))
        b.k.tijolo(x0, y1, z0, x1, y1 + 2.88, z1, 'PlasterCream', sem='bc' + ('d' if sx > 0 else 'e') + ('f' if sz > 0 else 't'))
    mer(b, 'cama_ferro', 5.8, y1, -3.78, 90, 6, manta='ClothOlive')
    mer(b, 'armario_simples', 6.62, y1, -1.6, -90, 4, n=2, cor='ClothOlive')
    mer(b, 'cabideiro', 6.88, y1 + 1.55, 2.9, -90, 5, n=3, cor='ClothOlive')
    mer(b, 'arquivo_gaveta', 0.55, y1, -3.95, 0, 4, n=2, gavetas=3, abertas=(None, 1))
    mer(b, 'quadro_negro', -3.4, y1 + 0.95, -4.27, 0, 3, textos=['ESCALA DO ELEVADOR', 'TURNO A  06h às 14h', 'TURNO B  14h às 22h', 'TURNO C  22h às 06h', 'Ninguém desce sozinho'], w=2.4)
    mer(b, 'armario_metal', 3.54, y1, -3.3, -90, 8, n=2, cor='ClothOlive')
    mer(b, 'quadro_avisos', 3.839, y1 + 1.6, -1.65, -90, 6, w=1.4, h=0.9, titulo='ORDENS')
    mesa_campo(b, -1.0, y1, 3.86, 180, 1.6, 0.75, 0.76, ('radio', 'papeis', 'cafe'), 21)
    mer(b, 'cadeira_giratoria', -1.0, y1, 2.95, 8, 9)
    mer(b, 'prateleira_industrial', -0.9, y1, -3.95, 0, 5, w=1.6)
    mer(b, 'mesa_reuniao', -2.9, y1, 1.0, 0, 6, w=2.2, d=1.0, cor='WoodDark')
    for i, (x, z, yaw) in enumerate(((-3.45, 0.05, 4), (-2.35, 0.05, -6), (-3.45, 1.95, 180), (-2.35, 1.95, 172))): mer(b, 'cadeira_madeira', x, y1, z, yaw, 30 + i, assento='ClothOlive')
    luz(b, 8.6, y1 + 2.2, 2.6, 'Flash', 7, 1.4)
    sala(b, 0.6, y0, 0.2, 11.0, 6.4, 4, 'Military')
    sala(b, -0.4, y1, 0.4, 7.6, 6.0, 4, 'Office')
    caixa(b, 4.8, y0, -1.0, -90, 'militar')
    caixa(b, -4.9, y1, -3.7, 45, 'militar')
    posto(b, -1.2, y0, 1.8, 0, 'escavador', 6)
    posto(b, 1.0, y1, -1.8, 90, 'escavador', 5)
    c = bloco('comando_teto')
    c.pilha[:] = b.pilha
    yt = y1 + 3.12
    mastro_antena(c, 5.6, yt, -3.0, 6.5, 2, seed=4, estais=False)
    prato_antena(c, -4.6, yt, -2.0, 160, 48, 0.9, camada='k')
    for x in (-1.6, 1.0): ilha_fora.ar_condicionado(c.d, x, yt, -2.4, 0, 1.8)
    guarda_corpo(c, [(-7.4, 5.1), (7.4, 5.1)], yt, solido=False)
    b.solido(5.3, yt, -3.3, 5.9, yt + 6, -2.7)


def quarto_comandante(b, y1, px=3.9, pz=-0.6, porta=(4.2, 5.2)):
    teto, e = y1 + 2.92, 0.06
    for x0, x1, z0, z1 in ((px - e, px + e, -4.29, pz + e), (px + e, porta[0], pz - e, pz + e), (porta[1], 6.89, pz - e, pz + e)):
        b.k.tijolo(x0, y1, z0, x1, teto, z1, 'PlasterCream', sem='bc')
        b.solido(x0, y1, z0, x1, teto, z1)
    b.k.tijolo(porta[0], y1 + 2.12, pz - e, porta[1], teto, pz + e, 'PlasterCream', sem='bc')
    b.solido(porta[0], y1 + 2.12, pz - e, porta[1], teto, pz + e)
    for x in porta: b.d.tijolo(x - 0.05, y1, pz - 0.09, x + 0.05, y1 + 2.12, pz + 0.09, 'SteelGrayDark', sem='bc')
    b.d.tijolo(porta[0] - 0.05, y1 + 2.12, pz - 0.09, porta[1] + 0.05, y1 + 2.22, pz + 0.09, 'SteelGrayDark')
    tapete(b, 4.3, 6.1, -2.85, -1.05, y1, 'ClothNavy', 'ClothKhaki', seed=3)
    mer(b, 'arquivo_gaveta', 4.5, y1, -3.95, 0, 9, n=1, gavetas=2)
    mer(b, 'mala', 6.15, y1, -2.66, 4, 7, cor='ClothOlive')
    b.mg.tijolo(4.95, y1 + 2.83, -2.6, 5.85, y1 + 2.88, -2.32, 'Flash', sem='c')
    luz(b, 5.4, y1 + 2.4, -2.46, 'Flash', 6, 1.3, 0.03)
    b.marca('passa', 'quarto', (porta[0] + porta[1]) / 2, y1, pz, 0, porta[1] - porta[0] - 0.1, 2.05, 1.6)


def vidraca_mer(b, x, z, w, lo, hi, yaw):
    with b.frame(x, 0, z, yaw):
        for s in (1, -1): b.v.pol([(-w / 2, lo, 0), (w / 2, lo, 0), (w / 2, hi, 0), (-w / 2, hi, 0)][::s], 'Glass')
        for v in (lo, hi): b.d.tijolo(-w / 2 - 0.06, v - 0.05, -0.14, w / 2 + 0.06, v + 0.05, 0.16, 'SteelGrayDark')
        n = max(1, round(w / 1.4))
        for i in range(n + 1): b.d.tijolo(-w / 2 + w * i / n - 0.035, lo, -0.1, -w / 2 + w * i / n + 0.035, hi, 0.12, 'SteelGrayDark', sem='bc')
        b.solido(-w / 2, lo, -0.03, w / 2, hi, 0.03)


def mesa_mapa_teto(b, x, y, z):
    with b.frame(x, y, z):
        b.m.tijolo(-1.5, 0.75, -0.95, 1.5, 0.86, 0.95, 'SteelGrayDark')
        for sx in (-1, 1):
            for sz in (-1, 1): b.m.tijolo(sx * 1.35 - 0.05, 0, sz * 0.8 - 0.05, sx * 1.35 + 0.05, 0.75, sz * 0.8 + 0.05, 'SteelGrayLight', sem='bc')
        b.mg.quad((-1.4, 0.868, -0.85), (-1.4, 0.868, 0.85), (1.4, 0.868, 0.85), (1.4, 0.868, -0.85), 'DeepBlue')
        for i in range(5): b.mg.pol([(math.sin(math.tau * q / 14) * (0.16 + i * 0.15) * 1.3, 0.872, math.cos(math.tau * q / 14) * (0.16 + i * 0.15)) for q in range(14)], ('LumeWhite', 'LumeCyan', 'AlienGlowDeep', 'DeepBlue', 'AlienGlowDeep')[i]) if i == 0 else None
        for i in range(4):
            r = 0.26 + i * 0.17
            for q in range(18):
                a0, a1 = math.tau * q / 18, math.tau * (q + 0.8) / 18
                p = lambda a, rr: (math.sin(a) * rr * 1.35, 0.874, math.cos(a) * rr)
                b.mg.quad(p(a0, r), p(a0, r + 0.018), p(a1, r + 0.018), p(a1, r), 'LumeCyan')
        for px, pz, c in ((0.9, 0.35, 'JumpOrange'), (-0.8, 0.45, 'TorchGlow'), (0.1, -0.62, 'LightBladeRed'), (-0.6, -0.3, 'LumeWhite'), (0.55, -0.35, 'NadirRed')): b.mg.tube((px, 0.87, pz), (px, 0.99, pz), 0.035, 0.01, 5, c)
        b.solido(-1.5, 0, -0.95, 1.5, 0.86, 0.95)
        luz(b, 0, 1.5, 0, 'LumeCyan', 5, 1.1)


def oficina(b, x, z, yaw=0):
    with b.frame(x, 0, z, yaw):
        w, d, h = 5.0, 4.4, 4.2
        b.k.tijolo(-w - 0.4, -0.2, -d - 0.4, w + 0.4, 0.08, d + 0.6, 'ConcreteDark', sem='b', topo='Concrete')
        b.solido(-w - 0.4, -0.2, -d - 0.4, w + 0.4, 0.08, d + 0.6)
        for sx in (-1, 0, 1):
            for sz in (-1, 1):
                if sx == 0 and sz == 1: continue
                viga_i(b, (sx * w, 0.08, sz * d), (sx * w, h, sz * d), 0.26, 0.26)
                b.solido(sx * w - 0.15, 0, sz * d - 0.15, sx * w + 0.15, h, sz * d + 0.15)
        for a, c in (((-w, -d), (-w, d)), ((w, -d), (-w, -d)), ((w, d), (w, -d))): muro(b, a, c, 0.08, h - 0.6, 0.08, [], fora='chapa', dentro='chapa', pedras=False, seed=2, fecha=(True, True))
        for s in (-1, 1): agua(b, *([(-w - 0.7, h - 0.1, d + 0.9), (w + 0.7, h - 0.1, d + 0.9), (w + 0.7, h + 1.2, 0), (-w - 0.7, h + 1.2, 0)] if s > 0 else [(w + 0.7, h - 0.1, -d - 0.9), (-w - 0.7, h - 0.1, -d - 0.9), (-w - 0.7, h + 1.2, 0), (w + 0.7, h + 1.2, 0)]), estilo('liso', base='AirlinerTeal', tons=('AirlinerTeal', 'LabTeal'), raros=('Rust',), tinta=0.3, fiada=1.4, pedra=(0.9, 1.4), topo='SteelGrayDark'), 0.1, 'forro', True, 4)
        for sx in (-w, 0.0, w):
            viga_i(b, (sx, h, -d), (sx, h + 1.0, 0), 0.2, 0.24)
            viga_i(b, (sx, h, d), (sx, h + 1.0, 0), 0.2, 0.24)
            viga_i(b, (sx, h, -d), (sx, h, d), 0.2, 0.26)
        ilha.bancada(b.m, -2.6, 0.08, -d + 0.5, 0, 2.8)
        ilha.painel_ferramentas(b.m, -2.6, 1.5, -d + 0.08, 0, 2.4)
        mer(b, 'prateleira_industrial', 2.2, 0.08, -d + 0.4, 0, 6, w=2.2)
        mer(b, 'cilindro_gas', 4.4, 0.08, -2.6, -90, 2, n=3)
        mer(b, 'gerador', 3.6, 0.08, 1.6, 90, 4, cor='JumpOrange')
        mer(b, 'barril', -4.4, 0.08, 2.4, 0, 2, cor='LabTeal')
        mer(b, 'barril', -4.5, 0.08, 3.1, 40, 3, cor='HullRed', simbolo='fogo')
        for q in (-2.4, 2.4):
            b.g.tijolo(q - 0.7, h - 0.02, -0.14, q + 0.7, h + 0.03, 0.14, 'Flash', sem='c')
            b.d.tijolo(q - 0.74, h + 0.03, -0.17, q + 0.74, h + 0.1, 0.17, 'SteelGrayDark')
            for s in (-1, 1): b.d.tube((q + s * 0.6, h + 0.08, 0), (q + s * 0.6, h + 1.15, 0), 0.02, None, 4, 'SteelGrayDark', (False, False))
            luz(b, q, h - 0.4, 0.4, 'Flash', 10, 2.0, 0.05)
        b.marca('veiculo', 'carro', 0.2, 0.1, 1.2, 0)
        caixa(b, 4.3, 0.08, -0.6, -90, 'militar')
        sala(b, -0.6, 0.08, -1.6, 7.6, 3.6, 5, 'Garage')


def recorta(pol, a, c):
    for lado, lim in ((1, a), (-1, c)):
        saida = []
        for i, p in enumerate(pol):
            q = pol[(i + 1) % len(pol)]
            dp, dq = (p[0] - lim) * lado, (q[0] - lim) * lado
            if dp >= 0: saida.append(p)
            if dp * dq < 0:
                t = dp / (dp - dq)
                saida.append((p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t))
        pol = saida
        if not pol: break
    return pol


def pilar_portao(b, x, z, para=1):
    with b.frame(x, 0, z):
        b.k.box((0, 0.1, 0), (1.3, 0.6, 1.3), 'ConcreteDark', bevel=0.04)
        b.k.box((0, 1.85, 0), (1.0, 2.9, 1.0), 'Concrete', bevel=0.05)
        b.k.box((0, 3.45, 0), (1.22, 0.3, 1.22), 'ConcreteDark', bevel=0.04)
        b.k.box((0, 3.63, 0), (0.42, 0.06, 0.42), 'SteelGrayDark', bevel=0.01)
        for a in range(4):
            with b.frame(0, 0, 0, a * 90):
                b.k.box((0, 2.05, 0.515), (0.64, 1.9, 0.03), 'StoneBlock', bevel=0.012)
                for i in range(-6, 10):
                    u0 = -0.5 + i * 0.11
                    faixa = recorta([(u0, 0.42), (u0 + 0.11, 0.42), (u0 + 0.11 - 0.42, 0.84), (u0 - 0.42, 0.84)], -0.46, 0.46)
                    if len(faixa) >= 3: b.d.pol([(u, v, 0.51) for u, v in faixa], 'Hazard' if i % 2 else 'ClothBlack')
        with b.frame(para * 0.5, 2.95, 0, 90 * para):
            b.k.box((0, 0, 0.07), (0.24, 0.3, 0.14), 'SteelGrayDark', bevel=0.015)
            b.g.tijolo(-0.08, -0.1, 0.141, 0.08, 0.1, 0.16, 'JumpOrange', sem='c')
            for v in (-0.06, 0.0, 0.06): b.d.tijolo(-0.1, v - 0.008, 0.16, 0.1, v + 0.008, 0.175, 'SteelGrayDark')
        b.solido(-0.65, -0.2, -0.65, 0.65, 0.4, 0.65)
        b.solido(-0.5, 0.4, -0.5, 0.5, 3.6, 0.5)


def guarita_mer(b, x, z, yaw=0):
    with b.frame(x, 0, z, yaw):
        cx = (-1.3, 1.3, -1.2, 1.2)
        laje(b, -1.5, 1.5, -1.4, 1.4, 0.14, 0.3, 'ConcreteDark', sem_teto=True)
        paredes(b, ret(*cx), 0.14, 2.6, 0.1, [furo(0, 1.2, 1.7, 1.15, 2.2, 'vao'), furo(-1.3, 0, 1.6, 1.15, 2.2, 'vao'), furo(1.3, 0.0, 1.0, 0.14, 2.35, 'vao')], fora='chapa_branca', dentro='dentro_mer', pedras=False, tampa=False)
        vidraca_mer(b, 0, 1.2, 1.7, 1.15, 2.2, 0)
        vidraca_mer(b, -1.3, 0, 1.6, 1.15, 2.2, -90)
        b.k.tijolo(-1.8, 2.74, -1.7, 1.8, 2.9, 1.7, 'AirlinerTeal')
        b.solido(-1.8, 2.74, -1.7, 1.8, 2.9, 1.7)
        b.m.tijolo(-1.2, 0.9, 0.6, 1.0, 0.95, 1.12, 'SteelGrayLight')
        mer(b, 'cadeira', -0.2, 0.14, 0.1, 180, 4)
        b.mg.tijolo(-0.4, 2.66, -0.1, 0.4, 2.7, 0.1, 'Flash', sem='c')
        luz(b, 0, 2.3, 0, 'Flash', 6, 1.6)
        saque(b, 0.6, 0.96, 0.8, 0, 'Office', 0.6, 1)


def cancela(b, x, z, comp=6.4, yaw=0, sobe=68):
    with b.frame(x, 0, z, yaw):
        b.k.box((0, 0.55, 0), (0.45, 1.1, 0.4), 'JumpOrange', bevel=0.03)
        b.solido(-0.24, 0, -0.22, 0.24, 1.1, 0.22)
        with b.frame(0, 1.0, 0.26, 0, 0, sobe):
            n = 8
            for i in range(n): b.d.tijolo(comp * i / n, -0.06, -0.03, comp * (i + 1) / n, 0.06, 0.03, 'HullRed' if i % 2 else 'EyeWhite', sem='ed')
            b.d.tijolo(-0.7, -0.14, -0.05, 0, 0.14, 0.05, 'MetalDark')


def ferro():
    b = bloco('patio')
    for i, (a, c) in enumerate(zip(perimetro, perimetro[1:])):
        if 2 <= i <= 3: continue
        if i == 4:
            cerca_tela(b, a, (-50.6, -20.4))
            cerca_tela(b, (-45.5, -32.4), c)
        else: cerca_tela(b, a, c)
    guarda_corpo(b, [perimetro[2], perimetro[3], perimetro[4]], 0, 1.1, camada='k')
    with externo(b):
        for i, t in enumerate((0.12, 0.3, 0.48, 0.66, 0.84)):
            p = Vector(perimetro[2]).lerp(Vector(perimetro[3]), t)
            mer(b, 'barreira_concreto', p.x + 0.9, 0, p.y - 0.8, vento(perimetro[2], perimetro[3]), i, quebrada=i == 3)
        for x, z, yaw, s in ((-9.6, 51.0, 90, 1), (10.8, 48.0, 90, 2)): mer(b, 'barreira_concreto', x, 0, z, yaw, s)
        mer_linha(b, 'sacos_areia', [(-8.6, 0, 46.8), (-5.6, 0, 46.0), (-5.0, 0, 44.4)], 2)
        mer_linha(b, 'sacos_areia', [(9.8, 0, 45.4), (6.6, 0, 44.8)], 3)
    for s in (-1, 1): pilar_portao(b, s * 5.9, 54.0, -s)
    viga_i(b, (-5.9, 5.0, 54.0), (5.9, 5.0, 54.0), 0.4, 0.5, 'SteelGrayDark')
    for s in (-1, 1): tubo(b, (s * 5.9, 3.6, 54.0), (s * 5.9, 5.1, 54.0), 0.12)
    placa_mer(b, 'TERRAÇO DE FERRO', 0, 5.75, 54.1, 0, 7.6, 1.3, sub='ESTAÇÃO NADIR  ACESSO RESTRITO')
    guarita_mer(b, 8.2, 50.0, 180)
    cancela(b, -4.6, 51.4, 9.0, 0, 70)
    posto(b, 2.6, 0, 49.0, 0, 'escavador', 14)
    posto(b, -6.6, 0, 45.6, 0, 'escavador', 12)
    heliponto(b, -31.0, 18.0)
    b.marca('veiculo', 'helicoptero', -31.0, 0.26, 18.0, 135)
    biruta(b, -21.0, 0, 27.0, 5.2)
    with externo(b):
        mer(b, 'barril', -20.6, 0, 11.0, 0, 7, cor='HullRed', simbolo='fogo')
        mer(b, 'barril', -20.0, 0, 11.7, 30, 8, cor='HullRed', simbolo='fogo')
        mer(b, 'bomba_agua', -19.4, 0, 9.6, 90, 2, cor='JumpOrange')
    for x, z, yaw, h in ((-18, 34, 200, 8.5), (18, 34, 200, 8.5), (-44, 6, 80, 8.5), (12.6, 4.0, -110, 8.5), (-16, -8, 40, 8.5), (40, -30, -60, 8.5), (-34, -40, 30, 8.5), (18, -48, -10, 8.5)): holofote_alto(b, x, z, yaw, h)
    c = bloco('comando')
    with c.frame(27.0, 0, 16.0, -90): comando(c)
    r = bloco('radar_prato')
    q = bloco('radar')
    radar_teto(q, r, 38.0, -14.0, -60)
    q.marca('gira', 'radar_prato', 38.0, 6.6, -14.0, 0, 6.0)
    o = bloco('oficina')
    oficina(o, -39.5, -5.0, 60)
    t = bloco('tendas')
    tenda_militar(t, 21.0, 41.0, 205, seed=3)
    tenda_militar(t, 34.6, 31.6, 235, seed=8, camas=3)
    with externo(t):
        mesa_campo(t, 24.6, 0, 33.0, 25, 2.2, 0.8, 0.76, ('radio', 'cafe', 'papeis'), 6)
        for x, z, yaw in ((23.6, 32.2, 40), (25.4, 34.2, 200)): mer(t, 'cadeira', x, 0, z, yaw, round(x), cor='ClothOlive')
    t.marca('fogo', '', 28.0, 0.0, 36.0, 0, 1, 1, 1)
    posto(t, 26.6, 0, 34.6, 200, 'escavador', 14)
    p = bloco('pilhas')
    for x, y, z, yaw, cor, aberto, s in ((-22, 0, -37, 78, 'AirlinerTeal', True, 1), (-21.4, 0, -40.0, 78, 'JumpOrange', False, 2), (-22.2, 2.6, -38.4, 84, 'HullRed', False, 3), (-34.4, 0, -29.6, 20, 'SteelGrayLight', True, 4), (-12.4, 0, -44.0, 160, 'AirlinerTeal', True, 5), (-31.2, 0, -30.4, 20, 'JumpOrange', False, 6), (-34.4, 2.6, -29.6, 24, 'AirlinerTeal', False, 7)): container_mer(p, x, y, z, yaw, cor, 6.0, aberto, 'NADIR' if s % 2 else 'MERIDIANO', s)
    escada_ate(p, -19.0, -35.75, -102, 0, 2.6, 1.1, cor='MetalPlate', lado='SteelGrayDark', guarda=('ferro', None), piso=0.27, cheia=False)
    ponte_aco(p, (-24.7, 2.61, -36.95), (-31.7, 2.61, -32.7), 1.3)
    caixa(p, -23.6, 0.16, -37.4, -102, 'militar')
    caixa(p, -34.8, 0.16, -30.8, 200, 'militar')
    saque(p, -12.0, 0.16, -45.0, 0, 'Military', 0.8)
    saque(p, -30.4, 2.62, -29.0, 30, 'Military', 0.8)
    posto(p, -16.6, 0, -33.0, 40, 'escavador', 16)
    m = bloco('mina')
    boca_mina(m, -46.0, -25.6, 68, 10.0, 4)
    trilhos = [(-44.4, 0, -25.0), (-34.0, 0, -21.0), (-22.0, 0, -13.4), (-12.0, 0, -11.4), (9.0, 0, -11.4)]
    with externo(m):
        mer_linha(m, 'trilho', trilhos, 2, bitola=0.7)
        for x, z, yaw, carga in ((-29.6, -18.2, 57, 'cristal'), (-27.9, -17.1, 57, 'cristal'), (-3.0, -11.4, 90, 'minerio'), (-5.2, -11.4, 90, 'cristal'), (-41.2, -23.8, 68, None)): mer(m, 'vagonete', x, 0.06, z, yaw, round(x) + 50, carga=carga, cor='JumpOrange', bitola=0.7)
        m.k.tijolo(9.0, 0, -12.2, 9.6, 0.9, -10.6, 'Hazard', sem='b')
        m.solido(9.0, 0, -12.2, 9.6, 0.9, -10.6)
    guindaste_portico(m, -4.0, -11.4, 0, 9.0, 6.0)
    for i, (x, z, yaw, n) in enumerate(((13.6, -34.0, 0, 8), (13.6, -37.0, 0, 8), (18.8, -36.0, 90, 6))): rack_cilindros(m, x, z, yaw, n, 2, seed=i + 2)
    fita_zebrada(m, (9.0, 0, -31.6), (17.6, 0, -31.4))
    placa_mer(m, 'CILINDROS N', 8.6, 1.5, -33.0, 0, 1.6, 0.5, sub='REMESSA SEMANAL  40 UN.')
    m.d.tube((8.0, 0, -33.04), (8.0, 1.7, -33.04), 0.03, None, 5, 'MetalLight')
    m.d.tube((9.2, 0, -33.04), (9.2, 1.7, -33.04), 0.03, None, 5, 'MetalLight')
    caixa(m, 22.0, 0, -40.0, -40, 'mina')
    posto(m, -10.0, 0, -16.6, 0, 'escavador', 16)
    g = bloco('energia')
    ilha.gerador_grande(g.d, g.g, 28.0, 0, -32.0, 20, 4.6, 'JumpOrange', False, True)
    ilha.gerador_grande(g.d, g.g, 31.6, 0, -33.4, 20, 4.6, 'AirlinerTeal', False, True)
    ilha_fora.tanque_deitado(g.d, 27.6, 0, -43.4, 24, 1.2, 5.0, 'EyeWhite', 'HullRed')
    som(g, 30.0, 1.5, -32.0, 'GeneratorBigLoop', 20, 0.4)
    for a, c in (((24.6, -28.4), (34.6, -28.0)), ((34.6, -28.0), (36.4, -36.2))): guarda_corpo(g, [a, c], 0)
    cabo(g, [(26.65, 0.3, -33.53), (26.3, 0.04, -33.4), (20.0, 0.04, -24.0), (15.0, 0.04, -17.2), (12.6, 0.04, -17.2), (12.2, 0.04, -19.6)], 0.06, camada='d', seed=3)
    cabo(g, [(31.81, 0.3, -35.18), (32.13, 0.04, -35.3), (33.3, 0.04, -32.0), (34.0, 0.04, -22.0), (36.6, 0.04, -17.0), (36.97, 0.06, -16.38)], 0.05, camada='d', seed=5)
    with g.frame(38.0, 0, -14.0, -60):
        g.d.tijolo(-2.55, 0.0, -0.6, -2.4, 0.7, 0.0, 'SteelGrayDark', sem='bd')
        g.d.tijolo(-2.555, 0.42, -0.5, -2.55, 0.58, -0.1, 'Hazard', sem='d')
    cabo(g, [(26.7, 0.3, -33.23), (26.37, 0.04, -33.11), (24.0, 0.04, -6.0), (24.4, 0.04, 8.62)], 0.05, camada='d', seed=7)
    g.d.tijolo(24.05, 0.0, 8.6, 24.75, 0.75, 8.95, 'SteelGrayDark', sem='b')
    g.d.tijolo(24.15, 0.48, 8.585, 24.65, 0.64, 8.6, 'Hazard', sem='f')
    v = bloco('envase')
    galpao(v, -15.4, 13.0, 0, 9.0, 15.0)
    for i, (x, z, yaw_) in enumerate(((-18.4, 15.6, 90), (-12.4, 15.6, 90), (-18.4, 9.4, 90))): rack_cilindros(v, x, z, yaw_, 9, 1, seed=i + 12, y=0.06)
    with externo(v):
        mer_linha(v, 'tubulacao', [(-12.6, 1.2, 0.35), (-12.2, 1.2, 1.0), (-12.2, 1.2, 9.0), (-12.2, 0.95, 11.0)], 2, raio=0.12, cor='LabTeal', valvulas=(2,))
    v.k.tijolo(-12.6, 0.06, 10.75, -11.8, 1.05, 11.55, 'SteelGrayDark', topo='SteelGrayLight')
    v.solido(-12.6, 0.06, 10.75, -11.8, 1.05, 11.55)
    v.g.tijolo(-12.62, 0.7, 11.0, -12.6, 0.85, 11.3, 'LightBladeGreen', sem='d')
    tanque_lume(v, -14.4, 0.2)
    tanque_lume(v, -18.6, 0.6, 5.0, 1.3)
    posto(v, -15.4, 0.06, 6.0, 0, 'escavador', 14)
    caixa(v, -11.6, 0.06, 19.4, 180, 'militar')
    saque(v, -18.8, 0.06, 19.2, 160, 'Tools', 0.9)
    k = bloco('carga')
    estalactite_caida(k, 8.6, 34.0, seed=4)
    fita_zebrada(k, (4.6, 0, 37.2), (4.4, 0, 30.6))
    fita_zebrada(k, (4.6, 0, 37.2), (12.0, 0, 38.6))
    refletor(k, 4.0, 0, 28.6, 25, 2.2, alcance=14, forca=2.4)
    sensor(k, 12.6, 0, 32.4, -60)
    import ZM_ilha_patio as patio_ilha
    with k.frame(11.6, -0.06, 14.6, 8): patio_ilha.carreta(k.d, 0, 0, 0, 'JumpOrange', True, 3)
    for x, y, z, yaw, cor, aberto, s in ((12.6, 0, -1.2, 4, 'SteelGrayLight', False, 8), (15.4, 0, 0.4, 0, 'AirlinerTeal', True, 9), (12.4, 2.6, -1.0, 9, 'JumpOrange', False, 10)): container_mer(k, x, y, z, yaw, cor, 6.0, aberto, 'MERIDIANO' if s % 2 else 'NADIR', s)
    saque(k, 15.4, 0.16, -1.0, 0, 'Military', 0.9)
    with externo(k):
        mer_linha(k, 'sacos_areia', [(-7.4, 0, 26.6), (-3.6, 0, 27.2), (-2.6, 0, 25.2)], 5)
        mer_linha(k, 'sacos_areia', [(5.4, 0, 6.6), (8.6, 0, 7.4)], 6)
        mer(k, 'holofote', -6.0, 0, 28.0, 20, 2, alcance=11.0)
        for i, (x, z, s) in enumerate(((18.6, 20.0, 0.9), (18.4, 21.2, 0.8), (18.8, 20.6, 0.7), (-7.8, 2.8, 0.9), (-8.8, 3.6, 0.8))): mer(k, 'caixote', x, 0.8 if i == 2 else 0, z, i * 31, i + 40, s=s, texto='N' if i % 2 else '')
        for i, (x, z) in enumerate(((-8.2, 5.4), (-8.9, 6.0), (17.4, 9.0))): mer(k, 'cilindro_gas', x, 0, z, i * 60, i + 3, n=1, suporte=False)
    manchas(k, [(2.0, 18.0, 1.6, 'ConcreteDark'), (-4.6, 8.0, 1.2, 'ConcreteDark'), (11.0, 20.0, 1.1, 'BasaltDark'), (13.0, 10.8, 0.9, 'BasaltDark'), (-26.0, 5.0, 1.5, 'ConcreteDark'), (5.6, -6.0, 1.4, 'ConcreteDark'), (20.0, -12.0, 1.8, 'ConcreteDark'), (-36.0, 2.2, 1.3, 'BasaltDark'), (22.0, 27.6, 1.7, 'ConcreteDark'), (-2.6, 34.0, 1.2, 'ConcreteDark')], 5)
    for x, z, r, s in ((-50.0, -18.0, 2.4, 1), (-49.0, -33.0, 2.8, 2), (49.6, 24.6, 2.6, 3), (-24.0, -50.4, 2.2, 4), (47.0, -34.4, 2.4, 5), (3.0, -50.6, 2.6, 6)):
        pedras(k, x, 0, z, r, 6, 1.5, s, camada='k')
        if s % 2: cristais(k, x + 1.0, 0, z + 0.8, 0.6, 1.7, 6, seed=s, alcance=7.0)
    w = bloco('guarda')
    torre_guarda(w, 44.0, 33.0, 40, 5.0, seed=1)
    torre_guarda(w, 46.0, -28.0, 130, 5.0, seed=2)
    torre_guarda(w, -26.0, 43.0, -30, 5.0, seed=3)
    l = bloco('base_elevador')
    base_elevador(l)
    rng = random.Random(9)
    e = bloco('miudos')
    with externo(e):
        for i, (x, z, s) in enumerate(((-13.0, -20.6, 0.9), (-12.2, -21.4, 0.8), (16.0, -6.0, 0.9), (17.0, -5.2, 0.7), (-24.0, 2.0, 0.9), (10.0, 28.0, 0.9), (38.4, 4.4, 0.8), (39.2, 5.2, 0.9))): mer(e, 'caixote', x, 0, z, rng.uniform(0, 90), i, s=s, texto='NADIR' if i % 3 == 0 else '')
        for i, (x, z) in enumerate(((15.4, -25.4), (14.6, -26.2), (-8.6, 30.2), (40.6, 6.0))): mer(e, 'barril', x, 0, z, i * 40, i + 20, cor=('LabTeal', 'MechaYellow', 'JumpOrange', 'LabTeal')[i])
        mer(e, 'empilhadeira', 14.0, 0, -28.6, 200, 3, cor='JumpOrange', carga=True)
        for x, z in ((-3.6, 40.0), (3.6, 40.0), (-3.6, 32.0), (3.6, 32.0)): mer(e, 'cone', x, 0, z, 0, round(z))
    for s in (-1, 1):
        for i in range(9): e.d.quad((s * 3.6 - 0.09, 0.03, 44.0 - i * 5.6), (s * 3.6 - 0.09, 0.03, 47.0 - i * 5.6), (s * 3.6 + 0.09, 0.03, 47.0 - i * 5.6), (s * 3.6 + 0.09, 0.03, 44.0 - i * 5.6), 'Hazard')
    posto(e, -10.0, 0, 10.0, 0, 'escavador', 20)
    posto(e, 14.0, 0, 26.0, 180, 'escavador', 18)
    saque(e, 16.8, 0, -7.4, 0, 'Tools', 0.9)
    for (x, z, w_, d_, cor) in ((27, 16, 9, 14, 'LabWhite'), (-39.5, -5, 11, 9, 'AirlinerTeal'), (0, -20, 13, 8, 'SteelGrayDark'), (21, 41, 6, 9, 'ClothOlive'), (34.6, 31.6, 6, 9, 'ClothOlive')): e.marca('marca', cor, x, 0, z, 0, w_, 0, d_)
    e.marca('marca', 'Asphalt', -31, 0, 18, 0, 17, 1, 17)


def estalactite_caida(b, x, z, h=8.0, r=2.1, tomba=14, yaw=40, seed=1):
    rng = random.Random(seed)
    with b.frame(x, 0, z, yaw, tomba):
        n = 9
        linhas = []
        for j, (q, v) in enumerate(((0.12, -1.8), (0.45, 0.0), (0.7, 1.6), (0.92, 3.6), (1.0, 5.6), (1.08, 7.2), (0.8, h), (0.1, h + 0.2))):
            linhas.append([(math.cos(math.tau * i / n) * r * q * rng.uniform(0.84, 1.14), v + rng.uniform(-0.25, 0.25) * (j > 5), math.sin(math.tau * i / n) * r * q * rng.uniform(0.84, 1.14)) for i in range(n)])
        b.k.rings(linhas, lambda i, k: ('CavernRock', 'CavernRockDark', 'SlateDark', 'CavernRockLight')[(i * 3 + k * 5) % 4], (True, True))
        b.casco([p for l in linhas[1:4] for p in l[::2]])
        b.casco([p for l in linhas[3:7] for p in l[::2]])
        for i in range(4): cristais(b, math.cos(i * 1.9) * r * 0.75, 1.6 + i * 1.3, math.sin(i * 1.9) * r * 0.75, 0.3, 0.9, 4, seed=seed + i, yaw=90 - i * 109, roll=-72, solido=False, alcance=6.0 if i == 1 else 0)
    for i in range(15):
        a = math.tau * i / 15 + rng.uniform(-0.15, 0.15)
        d, s = rng.uniform(1.5, 2.6), rng.uniform(0.7, 1.4)
        with b.frame(x + math.sin(a) * d, rng.uniform(0.0, 0.16), z + math.cos(a) * d, math.degrees(a), rng.uniform(-34, -12)): b.k.tijolo(-s * 0.6, -0.2, -s * 0.5, s * 0.6, 0.06, s * 0.5, rng.choice(('Concrete', 'ConcreteDark')), sem='b')
    entulho(b, x + 2.4, 0, z - 1.0, 1.4, 10, 0.5, seed, ('CavernRock', 'CavernRockDark', 'ConcreteDark'), False, False)


def galpao(b, x, z, yaw=0, w=9.0, d=15.0, h=4.8, seed=1, nome='ENVASE'):
    with b.frame(x, 0, z, yaw):
        n = 10
        reto = 1.4
        perfil = [(-w / 2, 0.0)] + [(-w / 2 * math.cos(math.pi * i / n), reto + (h - reto) * math.sin(math.pi * i / n)) for i in range(n + 1)] + [(w / 2, 0.0)]
        m = 8
        rng = random.Random(seed)
        for i, ((xa, ya), (xb, yb)) in enumerate(zip(perfil, perfil[1:])):
            for j in range(m):
                z0, z1 = -d / 2 + d * j / m, -d / 2 + d * (j + 1) / m
                cor = 'SteelGrayLight' if (j + i) % 5 else rng.choice(('WinterShade', 'MetalPlate', 'Rust'))
                b.k.quad((xa, ya, z1), (xb, yb, z1), (xb, yb, z0), (xa, ya, z0), cor)
                b.k.quad((xa * 0.985, ya - 0.03, z0), (xb * 0.985, yb - 0.03, z0), (xb * 0.985, yb - 0.03, z1), (xa * 0.985, ya - 0.03, z1), 'SteelGrayDark')
            b.casco([(px * f, py, pz) for px, py in ((xa, ya), (xb, yb)) for f in (1.0, 0.975) for pz in (-d / 2, d / 2)])
        for j in range(m + 1):
            zz = -d / 2 + d * j / m
            b.d.path([(px * 0.975, py - 0.05, zz) for px, py in perfil], 0.07, 4, 'JumpOrange' if j in (0, m) else 'SteelGrayDark', smooth=False)
        b.k.tijolo(-w / 2 - 0.2, -0.2, -d / 2 - 0.3, w / 2 + 0.2, 0.06, d / 2 + 0.3, 'ConcreteDark', sem='b', topo='Concrete')
        for s in (-1, 1): faixa_perigo(b, -2.6, 2.6, s * (d / 2 - 0.05) - 0.16, s * (d / 2 - 0.05) + 0.16, 0.072)
        for s, zz in ((1, d / 2 + 0.1), (-1, -d / 2 - 0.1)):
            with b.frame(0, 0, zz, 0 if s > 0 else 180): placa_mer(b, nome, 0, h + 0.2, 0, 0, 3.6, 0.8)
        for j in range(3):
            zz = -d / 3 + j * d / 3
            b.g.tijolo(-0.8, h - 0.35, zz - 0.14, 0.8, h - 0.3, zz + 0.14, 'Flash', sem='c')
            b.d.tijolo(-0.84, h - 0.3, zz - 0.17, 0.84, h - 0.02, zz + 0.17, 'SteelGrayDark')
            luz(b, 0, h - 0.8, zz, 'Flash', 9, 1.9, 0.05)


def tanque_lume(b, x, z, h=6.4, r=1.7, brilho='LumeCyan'):
    with b.frame(x, 0, z):
        n = 14
        anel = lambda q, v: [(math.cos(math.tau * i / n) * q, v, math.sin(math.tau * i / n) * q) for i in range(n)]
        b.k.rings([anel(r + 0.5, 0), anel(r + 0.5, 0.5), anel(r + 0.15, 0.7), anel(r + 0.15, 1.3)], 'ConcreteDark', (False, True))
        b.g.rings([anel(r - 0.15, 1.3), anel(r - 0.15, h * 0.78)], brilho, (False, False))
        b.g.pol(anel(r - 0.15, h * 0.78)[::-1], 'LumeWhite')
        b.v.rings([anel(r, 1.3), anel(r, h)], 'Glass', (False, False))
        for i in range(0, n, 2):
            p = anel(r + 0.06, 0)[i]
            tubo(b, (p[0], 1.3, p[2]), (p[0], h, p[2]), 0.06, 'SteelGrayDark')
        for v in (1.3, h * 0.5, h): b.k.rings([anel(r + 0.14, v - 0.08), anel(r + 0.14, v + 0.08)], 'JumpOrange' if v == h else 'SteelGrayDark', (True, True) if v == h else (False, False))
        b.k.rings([anel(r + 0.1, h), anel(r * 0.7, h + 0.6), anel(0.4, h + 0.9)], 'SteelGrayLight', (False, True), True)
        b.casco(anel(r + 0.5, 0) + anel(r + 0.3, h + 0.6))
        guarda_corpo(b, [(math.cos(math.tau * i / 8) * (r + 0.05), math.sin(math.tau * i / 8) * (r + 0.05)) for i in range(9)], h, 0.8, solido=False)
        for s, yy in ((-1, 1.0), (1, 1.5)):
            b.d.path([(s * r, yy, 0), (s * (r + 0.9), yy, 0), (s * (r + 0.9), 0.3, 0.0)], 0.12, 8, 'LabTeal')
            b.k.tijolo(s * (r + 0.9) - 0.32, 0, -0.32, s * (r + 0.9) + 0.32, 0.42, 0.32, 'ConcreteDark', sem='b', topo='SteelGrayDark')
            b.solido(s * (r + 0.9) - 0.32, 0, -0.32, s * (r + 0.9) + 0.32, 0.42, 0.32)
            roda(b, s * (r + 0.9), 0.78, 0.17, 0.16, 6, 'HullRed', 'MetalDark', 'd')
        luz(b, 0, h * 0.5, r + 1.4, brilho, 13, 2.4, 0.04, 0.6)
        luz(b, 0, h * 0.5, -r - 1.4, brilho, 13, 2.4, 0.04, 0.6)
        placa_mer(b, 'LUME BRUTO', 0, 0.98, (r + 0.15) * 0.975 + 0.035, 0, 1.6, 0.4, 'Hazard', 'ClothBlack')


def manchas(b, pontos, seed=1, y=0.022):
    rng = random.Random(seed)
    for x, z, r, cor in pontos:
        n = 11
        b.d.pol([(x + math.sin(math.tau * i / n) * r * (f := rng.uniform(0.6, 1.1)), y + rng.random() * 0.004, z + math.cos(math.tau * i / n) * r * f * 0.8) for i in range(n)], cor)


def ponte_aco(b, p, q, w=1.3):
    p, q = Vector(p), Vector(q)
    d = q - p
    L = math.hypot(d.x, d.z)
    with b.frame(p.x, 0, p.z, math.degrees(math.atan2(d.x, d.z))):
        b.k.tijolo(-w / 2, p.y - 0.1, 0, w / 2, p.y, L, 'MetalPlateDark', topo='MetalPlate')
        b.solido(-w / 2, p.y - 0.1, 0, w / 2, p.y, L)
        for s in (-1, 1): guarda_corpo(b, [(s * (w / 2 - 0.04), p.y, 0.3), (s * (w / 2 - 0.04), p.y, L - 0.3)], p.y)


cab, vao_l, prof = 2.75, 4.7, 4.9


def base_elevador(b):
    piso = 0.42
    with b.frame(0, 0, -20.0):
        xs = (-cab - vao_l / 2 - 0.06, -cab + vao_l / 2 + 0.06, cab - vao_l / 2 - 0.06, cab + vao_l / 2 + 0.06)
        zf = prof / 2 - 0.12
        for x0, x1, z0, z1 in ((-7.4, 7.4, zf, 4.2), (-7.4, 7.4, -4.4, -zf), (-7.4, xs[0], -zf, zf), (xs[1], xs[2], -zf, zf), (xs[3], 7.4, -zf, zf)):
            b.k.tijolo(x0, -0.4, z0, x1, piso, z1, 'ConcreteDark', sem='b', topo='Concrete')
            b.solido(x0, -0.4, z0, x1, piso, z1)
        for s in (-1, 1):
            x0, x1 = sorted((s * cab - s * vao_l / 2, s * cab + s * vao_l / 2))
            b.k.quad((x0, 0.05, -zf), (x0, 0.05, zf), (x1, 0.05, zf), (x1, 0.05, -zf), 'BasaltDark')
            b.k.pol([(s * cab - 1.9, 0.0, 5.9), (s * cab + 1.9, 0.0, 5.9), (s * cab + 1.9, piso, 4.2), (s * cab - 1.9, piso, 4.2)], 'Concrete')
            for q in (-1, 1): b.k.pol([(s * cab + q * 1.9, y, z) for y, z in (((0.0, 5.9), (0.0, 4.2), (piso, 4.2)) if q > 0 else ((0.0, 5.9), (piso, 4.2), (0.0, 4.2)))], 'ConcreteDark')
            b.casco([(s * cab + e * 1.9, y, z) for e in (-1, 1) for y, z in ((0.0, 5.9), (piso, 4.2), (-0.2, 4.2))])
            faixa_perigo(b, s * cab - 2.2, s * cab + 2.2, zf + 0.02, zf + 0.36, piso + 0.012)
            b.d.tijolo(s * 5.4 - 0.16, piso, 3.2, s * 5.4 + 0.16, 1.6, 3.5, 'JumpOrange', sem='b')
            b.g.tijolo(s * 5.4 - 0.08, 1.25, 3.5, s * 5.4 + 0.08, 1.45, 3.515, 'LightBladeGreen', sem='t')
        placa_mer(b, 'ELEVADOR DE CARGA', 0, 3.6, 2.95, 0, 4.4, 0.9, sub='TETO  SOMENTE PESSOAL AUTORIZADO')
        with b.frame(11.6, 0, -0.6):
            cx = (-2.6, 2.6, -2.6, 2.6)
            laje(b, *cx, 0.12, 0.3, 'ConcreteDark', sem_teto=True)
            paredes(b, ret(*cx), 0.12, 3.6, 0.2, [furo(0, 2.6, 3.6, 0.12, 3.1, 'vao'), furo(2.6, 0, 1.6, 1.2, 2.4, 'vao')], fora='chapa', dentro='chapa', pedras=False, tampa=True)
            vidraca_mer(b, 2.6, 0, 1.6, 1.2, 2.4, 90)
            b.k.tijolo(-3.0, 3.7, -3.0, 3.0, 3.9, 3.0, 'SteelGrayDark')
            b.solido(-3.0, 3.7, -3.0, 3.0, 3.9, 3.0)
            b.d.tube((-1.4, 1.2, -0.6), (1.4, 1.2, -0.6), 0.75, None, 14, 'SteelGrayDark')
            for i in range(9): b.d.tube((-1.2 + i * 0.3, 1.2, -0.6), (-1.05 + i * 0.3, 1.2, -0.6), 0.82, None, 14, 'MetalDark', (True, True))
            for s in (-1, 1): b.d.tijolo(s * 1.6 - 0.14, 0.12, -1.3, s * 1.6 + 0.14, 1.7, 0.1, 'JumpOrange', sem='b')
            b.solido(-1.75, 0.12, -1.4, 1.75, 2.0, 0.25)
            b.g.tijolo(-0.6, 3.62, 0.8, 0.6, 3.68, 1.0, 'Flash', sem='c')
            luz(b, 0, 3.2, 1.0, 'Flash', 8, 1.8, 0.05)
            caixa(b, 1.9, 0.12, 1.6, 200, 'militar')
        for s in (-1, 1): viga_i(b, (9.0, 3.95, -0.6 + s * 0.4), (4.6, 3.95, -0.6 + s * 0.4), 0.14, 0.2)
        b.marca('elevador', '', 0, 0.42, 0, 0, cab, vao_l, prof)


def ferro_lance():
    comeca()
    b = bloco('lance')
    H = 32.0
    for x0, x1 in ((-cab - vao_l / 2, -cab + vao_l / 2), (cab - vao_l / 2, cab + vao_l / 2)): trelica(b, x0, x1, -prof / 2, prof / 2, 0, H, 4.0, 0.14, 0.06, faces='td' if x0 > 0 else 'te')
    for x in (-cab - vao_l / 2, -cab + vao_l / 2, cab - vao_l / 2, cab + vao_l / 2):
        for z in (-0.5, 0.5): b.d.tijolo(x - 0.05, 0, z - 0.05, x + 0.05, H, z + 0.05, 'MetalLight', sem='bc')
    for i in range(4):
        viga_i(b, (-cab - vao_l / 2, 7.9 + i * 8, prof / 2), (cab + vao_l / 2, 7.9 + i * 8, prof / 2), 0.18, 0.26)
        for s in (-1, 1): b.g.blob((s * (cab + vao_l / 2 + 0.16), 4.0 + i * 8, prof / 2 + 0.05), 0.13, 'JumpOrange', 0)
    for s in (-1, 1): luz(b, s * (cab + vao_l / 2 + 0.8), 20.0, prof / 2 + 0.8, 'JumpOrange', 11, 1.3)
    for x in (-cab - vao_l / 2, cab + vao_l / 2, -0.4, 0.4):
        for z in (-prof / 2, prof / 2): b.solido(x - 0.15, 0, z - 0.15, x + 0.15, H, z + 0.15)
    fecha('ferro_lance')


def ferro_cabine():
    comeca()
    b = bloco('cabine')
    w, d = vao_l / 2 - 0.22, prof / 2 - 0.22
    b.k.tijolo(-w, -0.3, -d, w, 0.0, d, 'SteelGrayDark', topo='MetalPlate')
    for caixa_ in ((-w, -0.3, -d, w, 0.0, d), (-w, 3.0, -d, w, 3.14, d), (-w, 0.0, -d, -w + 0.1, 1.1, d), (w - 0.1, 0.0, -d, w, 1.1, d), (-w, 0.0, -d, w, 1.1, -d + 0.1)): b.solido(*caixa_)
    faixa_perigo(b, -w, w, d - 0.3, d, 0.012)
    faixa_perigo(b, -w, w, -d, -d + 0.3, 0.012)
    for sx in (-1, 1):
        for sz in (-1, 1): tubo(b, (sx * (w - 0.08), 0, sz * (d - 0.08)), (sx * (w - 0.08), 3.0, sz * (d - 0.08)), 0.08, 'JumpOrange')
    b.k.tijolo(-w, 3.0, -d, w, 3.14, d, 'SteelGrayDark')
    guarda_corpo(b, [(-w + 0.06, d - 0.1), (-w + 0.06, -d + 0.1), (w - 0.06, -d + 0.1), (w - 0.06, d - 0.1)], 0, 1.1, camada='k', solido=False)
    for s in (-1, 1):
        b.d.box((s * 1.1, 3.02, 0), (0.7, 0.08, 0.24), 'LabWhite')
        b.g.tijolo(s * 1.1 - 0.3, 2.95, -0.08, s * 1.1 + 0.3, 2.98, 0.08, 'Flash', sem='c')
    b.d.tijolo(w - 0.3, 0.9, 0.5, w - 0.12, 1.45, 0.85, 'JumpOrange')
    b.g.tijolo(w - 0.315, 1.2, 0.58, w - 0.3, 1.3, 0.68, 'LightBladeGreen', sem='d')
    b.g.tijolo(w - 0.315, 1.02, 0.58, w - 0.3, 1.12, 0.68, 'LightBladeRed', sem='d')
    for s in (-1, 1): b.d.tube((s * 0.4, 3.14, 0), (s * 0.4, 3.5, 0), 0.18, None, 8, 'MetalDark')
    luz(b, 0, 2.6, 0, 'Flash', 9, 1.8)
    fecha('ferro_cabine')


def ferro_topo():
    comeca()
    b = bloco('topo')
    zf = prof / 2
    b.k.tijolo(-7.4, -0.3, zf + 0.12, 7.4, 0.0, zf + 5.4, 'MetalPlateDark', topo='MetalPlate')
    b.solido(-7.4, -0.3, zf + 0.12, 7.4, 0.0, zf + 5.4)
    for s in (-1, 1):
        b.k.tijolo(s * cab - 2.05, -0.12, zf - 0.16, s * cab + 2.05, 0.0, zf + 0.12, 'MetalPlateDark', topo='MetalPlate')
        b.solido(s * cab - 2.05, -0.12, zf - 0.16, s * cab + 2.05, 0.0, zf + 0.12)
    for x in (-6.8, 0.0, 6.8):
        for z in (zf + 0.5, zf + 5.0) if x > -6 else (zf + 0.5,): tubo(b, (x, 0, z), (x, 12.0, z), 0.09, 'SteelGrayDark')
        viga_i(b, (x, -0.45, zf + 0.1), (x, -0.45, zf + 5.4), 0.2, 0.3)
    guarda_corpo(b, [(-7.3, zf + 0.2), (-7.3, zf + 5.3), (7.3, zf + 5.3), (7.3, zf + 0.2)], 0, 1.15, camada='k')
    guarda_corpo(b, [(-0.3, zf + 0.2), (0.3, zf + 0.2)], 0, 1.15)
    for s in (-1, 1):
        guarda_corpo(b, [(s * (cab + vao_l / 2 - 0.1), zf + 0.2), (s * 7.3, zf + 0.2)], 0, 1.15)
        faixa_perigo(b, s * cab - 2.05, s * cab + 2.05, zf - 0.14, zf + 0.2, 0.012)
    trelica(b, -cab - vao_l / 2, cab + vao_l / 2, -zf, zf, 0, 12.0, 4.0, 0.14, 0.06, faces='tde')
    for s in (-1, 1):
        b.d.tube((s * cab, 7.2, -0.7), (s * cab, 7.2, 0.7), 0.6, None, 14, 'JumpOrange')
        viga_i(b, (s * cab - 2.3, 6.4, 0), (s * cab + 2.3, 6.4, 0), 0.3, 0.4)
        for q in (-2.2, 2.2): viga_i(b, (s * cab + q, 6.1, -zf), (s * cab + q, 6.1, zf), 0.2, 0.24)
    L = comprimento_escada(0, 5.0, 0.3, 0.2)
    escada(b, 4.8, zf + 4.4, -90, 0, 5.0, 1.6, 'MetalPlate', 'SteelGrayDark', ('ferro', 'ferro'), 0.3, False)
    x1 = 4.8 - L
    b.k.tijolo(x1 - 2.6, 4.7, zf + 3.4, x1, 5.0, zf + 5.4, 'MetalPlateDark', topo='MetalPlate')
    b.solido(x1 - 2.6, 4.7, zf + 3.4, x1, 5.0, zf + 5.4)
    guarda_corpo(b, [(x1, zf + 3.45), (x1 - 2.55, zf + 3.45)], 5.0)
    guarda_corpo(b, [(x1 - 2.55, zf + 5.35), (x1, zf + 5.35)], 5.0)
    xg = x1 - 2.6
    rng = random.Random(5)
    for i in range(22):
        a = math.tau * i / 11
        q = i // 11
        b.k.blob((xg - 1.4 - q * 1.9 + rng.uniform(-0.3, 0.3), 6.2 + math.sin(a) * 2.6, zf + 4.4 + math.cos(a) * 2.5), (1.7, 1.25, 1.25), rng.choice(('CavernRock', 'CavernRockDark', 'SlateDark')), 0, 0.2, i + 3)
    for i in range(26): b.k.blob((rng.uniform(-9, 9), rng.uniform(10.6, 13.5), rng.uniform(-5, 9)), (rng.uniform(2, 3.4), rng.uniform(1.2, 2.2), rng.uniform(2, 3.4)), rng.choice(('CavernRock', 'CavernRockDark', 'SlateDark')), 0, 0.2, i + 40)
    b.k.quad((xg - 3.6, 4.6, zf + 6.2), (xg - 3.6, 4.6, zf + 2.6), (xg - 3.6, 8.2, zf + 2.6), (xg - 3.6, 8.2, zf + 6.2), 'Black')
    b.k.tijolo(xg - 4.0, 4.7, zf + 3.2, xg, 5.0, zf + 5.6, 'CavernRockDark')
    b.solido(xg - 4.0, 4.7, zf + 3.0, xg, 5.0, zf + 5.8)
    n = 11
    for i in range(n):
        a0, a1 = math.tau * i / n, math.tau * (i + 1) / n
        p = lambda a, r, x: (x, 6.2 + math.sin(a) * r, zf + 4.4 + math.cos(a) * r)
        b.g.quad(p(a0, 1.62, xg + 0.02), p(a1, 1.62, xg + 0.02), p(a1, 1.4, xg + 0.02), p(a0, 1.4, xg + 0.02), 'JumpOrange')
    placa_mer(b, 'COTA -400', xg + 0.75, 8.35, zf + 4.4, 90, 2.2, 0.7, 'JumpOrange', 'ClothBlack')
    for s in (-1, 1): b.d.tube((xg + 0.7, 8.7, zf + 4.4 + s * 0.8), (xg + 0.7, 10.8, zf + 4.4 + s * 0.8), 0.02, None, 4, 'MetalDark')
    b.marca('volta', '', xg - 1.0, 5.0, zf + 4.4, 0, 1.0, 3.2, 1.8)
    with externo(b):
        mer(b, 'caixote', 6.4, 0, zf + 1.2, 20, 3, s=0.8, texto='NADIR')
        mer(b, 'cilindro_gas', -6.6, 0, zf + 4.6, 0, 2, n=2)
        mer(b, 'torre_luz', -5.6, 0, zf + 1.6, 40, 2, h=3.2, alcance=16.0, forca=2.4)
        mesa_campo(b, -2.6, 0, zf + 4.8, 180, 1.7, 0.7, 0.76, ('papeis', 'cafe', 'lampada'), 4)
        quadro_notas(b, -4.6, 0, zf + 4.9, 180, tema='nada', seed=7)
    for i, z in enumerate((zf + 3.8, zf + 4.9)):
        with b.frame(x1 - 0.9 - i * 0.5, 5.0, z, 20 + i * 50, 70): b.d.tube((0, 0, 0), (0, 1.1, 0), 0.05, 0.03, 6, 'DrillSteel')
    luz(b, x1 - 1.6, 7.3, zf + 4.4, 'JumpOrange', 7, 1.6, 0.1)
    caixa(b, 5.6, 0, zf + 4.6, 200, 'militar')
    saque(b, -1.0, 0, zf + 3.4, 0, 'Military', 0.9)
    saque(b, 1.4, 0, zf + 1.6, 0, 'Military', 0.9)
    b.marca('vista', '', 0, 1.7, zf + 5.0, 0, 0)
    fecha('ferro_topo')


vistas_ferro = {
    'cima': ('claro', (0, 120, 60), (0, 0, 0), 24), 'portao': ('noite', (3, 1.75, 66), (-2, 5, 40), 18), 'patio': ('dia', (-2, 1.75, 36), (4, 9, -10), 18), 'heli': ('dia', (-14, 1.75, 30), (-34, 2, 10), 18), 'elevador': ('noite', (-9, 1.75, 2), (2, 7, -20), 18),
    'pilhas': ('dia', (-12, 1.75, -26), (-26, 2.4, -36), 18), 'comando': ('noite', (10, 1.75, 24), (28, 4, 15), 18), 'comando_dentro': ('dentro', (26.0, 1.95, 12.6), (27.4, 1.4, 19), 14), 'comando_alto': ('dentro', (30.4, 5.4, 9.8), (25.4, 4.8, 18), 14), 'radar': ('dia', (22, 1.75, -4), (38, 7, -14), 20), 'oficina': ('noite', (-26, 1.75, 4), (-40, 2, -5), 18), 'mina': ('noite', (-33, 1.75, -16), (-46, 2, -26), 18), 'cilindros': ('noite', (6, 1.75, -28), (16, 1.4, -37), 20), 'longe': ('dia', (-80, 30, 70), (0, 12, -8), 26), 'tendas': ('noite', (17, 1.75, 29), (28, 1.8, 40), 18), 'envase': ('noite', (-4, 1.75, 24), (-16, 3, 6), 18), 'avenida': ('noite', (0.4, 1.75, 40), (0, 7, 0), 18)}


if __name__ == '__main__':
    foto_ = 'foto' in args()
    comeca()
    ferro()
    for q in blocos.values(): print('TRI', q.nome, {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in q.kits.items()}, q.triangulos())
    print('SOMA', sum(q.triangulos() for q in blocos.values()), 'solidos', len(Kit.solids))
    if foto_:
        l = bloco('elevador')
        for i in range(8):
            with l.frame(0, 0.3 + i * 8.0, -20.0):
                for x0, x1 in ((-cab - vao_l / 2, -cab + vao_l / 2), (cab - vao_l / 2, cab + vao_l / 2)): trelica(l, x0, x1, -prof / 2, prof / 2, 0, 8.0, 4.0, 0.14, 0.06, faces='td' if x0 > 0 else 'te')
    if not foto_:
        anda_por('ferro', (0.0, 0.0, 60.0), 66.0)
    fecha('ferro', exporta=not foto_)
    if foto_:
        acende_materiais()
        chao_foto(0.0, 66, 'Concrete')
        for nome in [a for a in args() if a in vistas_ferro] or vistas_ferro:
            tipo, olho, alvo_, lente = vistas_ferro[nome]
            clima(tipo, perto=olho, limite=70, sol=(58, 315), nevoa=0.0022 if nome != 'cima' else 0)
            foto('ferro/' + nome, olho, alvo_, lente, (1280, 720))
    else:
        for f in (ferro_lance, ferro_cabine, ferro_topo): f()
        if 'topo' in args():
            acende_materiais()
            for i, (olho, alvo_) in enumerate((((10, 5, 18), (-2, 4, 3)), ((6.4, 1.7, 7.0), (-6, 6, 6)), ((-1.0, 6.7, 6.2), (-8, 6.2, 6.9)))):
                clima('noite', perto=olho)
                foto('ferro/topo%d' % i, olho, alvo_, 20, (1280, 720))
