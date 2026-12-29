from LUGAR_ilha_balneario_kit import *
from LUGAR_ilha_balneario_casas import boate, chales, recepcao, restaurante
from OFICINA_chao import Chao


def covas(o):
    for i in range(-9, 9):
        for j in range(-6, 7):
            x, z = px + i * 2.0 + 1.0, pz + j * 2.0
            a, r = polar(x, z)
            if r < margem(a) + 0.4: o.cova(round(x, 2), z, 1.2, 1.2, -1.75, 1.7)
    o.cova(0, -62.0, 90, 21.0, -4.0, 21.0)


def terreno(o):
    grade, passo = {}, 0.25
    velho = type(o).terreno

    def solo(x, z):
        chave = (round(x / passo), round(z / passo))
        if chave not in grade: grade[chave] = velho(o, chave[0] * passo, chave[1] * passo)
        return grade[chave]

    def chao(x, z):
        y = piso_em(x, z)
        return solo(x, z) if y is None else y
    return solo, chao


def piscina(o):
    def faz():
        rng = random.Random(3)
        n = lados
        for i in range(n):
            a, c = math.tau * i / n, math.tau * (i + 1) / n
            ma, mc = margem(a), margem(c)
            b = bloco('piscina_%d' % (i * 6 // n))
            p = lambda t, r, y: na_piscina(t, r, y)
            b.k.pol([(q[0], fundo_piscina, q[1]) for q in horario([(px, pz), p(a, ma - 0.9, 0)[::2], p(c, mc - 0.9, 0)[::2]])], 'LabTeal')
            for r0, r1, y in ((0.9, 0.45, -0.7), (0.45, 0.0, -0.35)):
                tampa(b, [p(a, ma - r0, 0)[::2], p(c, mc - r0, 0)[::2], p(c, mc - r1, 0)[::2], p(a, ma - r1, 0)[::2]], y, 'White')
                f = [p(a, ma - r0, y - 0.35), p(a, ma - r0, y), p(c, mc - r0, y), p(c, mc - r0, y - 0.35)]
                b.k.quad(*f, 'PlasterSky')
                b.casco([p(t, m - q, h) for t, m in ((a, ma), (c, mc)) for q in (r0, r1) for h in (fundo_piscina - 0.5, y)])
            b.k.quad(p(a, ma, -0.35), p(a, ma, 0.02), p(c, mc, 0.02), p(c, mc, -0.35), ('PlasterSky', 'LabTeal')[i % 2])
            b.casco([(px, h, pz) for h in (fundo_piscina - 0.5, fundo_piscina)] + [p(t, m - 0.9, h) for t, m in ((a, ma), (c, mc)) for h in (fundo_piscina - 0.5, fundo_piscina)])
            da, dc = deque(a), deque(c)
            for r0, r1, y, cor in ((-0.06, 0.42, deque_y + 0.05, 'White'),):
                q = [p(a, ma + r0, y), p(c, mc + r0, y), p(c, mc + r1, y), p(a, ma + r1, y)]
                tampa(b, [k[::2] for k in q], y, cor)
                b.k.quad(p(a, ma + r0, y - 0.1), p(a, ma + r0, y), p(c, mc + r0, y), p(c, mc + r0, y - 0.1), cor)
                b.k.quad(p(c, mc + r1, y - 0.1), p(c, mc + r1, y), p(a, ma + r1, y), p(a, ma + r1, y - 0.1), cor)
            m = 4
            for j in range(m):
                e = lambda t, w, d, k: p(t, w + 0.4 + (d - w - 0.4) * k / m, 0)[::2]
                onda = (i // 3 + (j + (1 if (i // 3) % 2 else 0))) % 2
                tampa(b, [e(a, ma, da, j), e(c, mc, dc, j), e(c, mc, dc, j + 1), e(a, ma, da, j + 1)], deque_y, ('PlasterPeach', 'PlasterCream')[onda])
            b.k.quad(p(c, dc, -0.4), p(c, dc, deque_y), p(a, da, deque_y), p(a, da, -0.4), 'White')
            b.casco([p(t, w, h) for t, m_, d in ((a, ma, da), (c, mc, dc)) for w in (m_, d) for h in (-1.6, deque_y)])
        b = bloco('piscina_agua')
        for i in range(n):
            a, c = math.tau * i / n, math.tau * (i + 1) / n
            b.a.pol([(q[0], agua_piscina, q[1]) for q in horario([(px, pz), na_piscina(a, margem(a))[::2], na_piscina(c, margem(c))[::2]])], 'WaterShallow')
        tanque(b, px, agua_piscina, pz, 14.4, 8.4, agua_piscina - fundo_piscina)
        for x, z in ((-8, 2.5), (6, -3.5), (-4, -5), (9, 3)): b.marca('luz', 'LumeCyan', x, 0.7, z, 0, 8.5, 1.5, 1.5)
        for k in range(26):
            a = math.tau * k / 26
            m = margem(a) - 0.47
            q = na_piscina(a, m, -0.52)
            with b.frame(*q, math.degrees(math.atan2(px - q[0], pz - q[2]))): b.g.tijolo(-0.12, -0.06, 0.0, 0.12, 0.06, 0.03, 'LumeCyan') if k % 2 else None
        estrela(b, -7.5, 0.5, 2.6)
        roda = [math.radians(g) for g in (50, 78, 104, 150, 186, 222, 258, 300, 328)]
        varais = [Vector((*na_piscina(a, deque(a) + 0.15)[:1], 3.3, na_piscina(a, deque(a) + 0.15)[2])) for a in roda]
        for i, p in enumerate(varais[:-1]):
            f = bloco('varais')
            f.k.tube((p.x, -0.2, p.z), (p.x, 3.35, p.z), 0.05, sides=7, color='White')
            f.solido(p.x - 0.05, -0.2, p.z - 0.05, p.x + 0.05, 3.3, p.z + 0.05)
            gambiarra_festa(f, [p, varais[i + 1]], 0.55, ('TorchGlow', 'Neon', 'LumeCyan', 'HotSpark'), 0.06, 0.55)
        ilhota()
    o.depois.append(faz)


def estrela(b, x, z, r):
    y = fundo_piscina + 0.012
    for k in range(16):
        a, c = math.tau * k / 16, math.tau * (k + 1) / 16
        ra, rc = (r, r * 0.45) if k % 2 == 0 else (r * 0.45, r)
        tampa(b, [(x, z), (x + math.cos(a) * ra, z + math.sin(a) * ra), (x + math.cos(c) * rc, z + math.sin(c) * rc)], y, ('White', 'ClothPink')[k % 2], 'd')


def ilhota():
    b = bloco('ilhota')
    x, z, r = ilha
    roda = lambda r_, n=18: [(x + math.cos(math.tau * i / n) * r_, z + math.sin(math.tau * i / n) * r_) for i in range(n)]
    for r_, y0, y1, cor in ((r + 0.9, -1.4, -0.7, 'White'), (r + 0.45, -1.4, -0.35, 'White'), (r, -1.4, 0.15, 'White')): prisma_(b, roda(r_), y0, y1, cor, 'PlasterSky')
    tampa(b, roda(r - 0.18), 0.165, 'Sand')
    fim = na_piscina(math.radians(-62), margem(math.radians(-62)) + 0.7, deque_y)
    p, q = Vector((x + 0.7, 0.16, z - r + 0.35)), Vector((fim[0], deque_y + 0.06, fim[2]))
    n, L = 16, (q - p).length
    alto = lambda t: p.lerp(q, t) + Vector((0, math.sin(math.pi * t) * 0.62, 0))
    d = (q - p).normalized()
    s = Vector((d.z, 0, -d.x)) * 0.85
    for i in range(n):
        a, c = alto(i / n), alto((i + 1) / n)
        viga3(b, (a + c) / 2 - s, (a + c) / 2 + s, L / n - 0.04, 0.07, ('PlankLight', 'WoodLight')[i % 2])
    for i in range(0, n, 2):
        a, c = alto(i / n), alto((i + 2) / n)
        b.casco([k + e + Vector((0, h, 0)) for k in (a, c) for e in (s, -s) for h in (0.07, -0.15)])
    guardas(b, [[alto(i / 6) + s * e + Vector((0, 0.07, 0)) for i in range(7)] for e in (-0.94, 0.94)], 'navio')


def torre_escorrega(o):
    c = o.corpo('torre', torreX, 16.8, 0, fora=[(3.32, 'bl_rosa'), (6.42, 'bl_amarelo'), (None, 'bl_celeste')], te=0.3, moderno=True, cor_soco='White')
    s = [c.sala('andar%d' % i, -1.8, 1.8, -2.8, 2.8, 0.2 + 3.1 * i, 2.65, piso='bl_mar', parede=('ch_rosa', 'ch_pessego', 'ch_celeste')[i], teto='White', cobre=0.45) for i in range(3)]
    topo = c.sala('mirante', -2.1, 2.1, -3.1, 3.1, 9.5, ceu=True, piso='bl_mar', laje=0.45)
    c.parapeito(topo, 1.05, 0.16, cor='White', abre=[('s', 0.0, 1.62)])
    c.soco(-1.8, 1.8, -2.8, 2.8, y1=0.18, sai=0.06)
    c.abre('andar0', 'fora', 's', 0.0, 1.5, 2.4, 'vao')
    for i in range(3):
        c.escada('andar%d' % i, 'andar%d' % (i + 1) if i < 2 else 'mirante', -0.98, -1.6, 'n', 1.5, 'U', 'concreto', 'd', 'navio')
        if i: c.janela('andar%d' % i, 's', 0.0, 1.5, 1.5, 0.95, 'vazia', coluna=False, flecha=0.75, cor='White', cor_dentro='White')
        c.janela('andar%d' % i, 'n', 0.0, 1.3, 0.75, 1.75, 'vazia', coluna=False, flecha=0.37, cor='White', cor_dentro='White')
        for l in 'ol': c.janela('andar%d' % i, l, -2.1, 0.8, 0.8, 1.45, 'vazia', coluna=False, flecha=0.4, cor='White', cor_dentro='White')
        s[i].teto('luminaria_teto', 0.0, -2.2, 0, alcance=8, forca=1.8)
    def quinas(b):
        for x in (-2.13, 2.13):
            for z in (-3.13, 3.13): b.g.tube((x, 0.4, z), (x, 9.3, z), 0.045, sides=6, color='Neon' if x * z > 0 else 'LumeCyan')
    depois(c, quinas)
    for y in (3.32, 6.42, 9.48): friso80(c, (-1.8, 1.8, -2.8, 2.8), y, ('White', 'ClothPink', 'White'), 0.1, 0.05)
    for x in (-1.95, 1.95):
        for z in (-2.95, 2.95): c.solido(x - 0.09, x + 0.09, z - 0.09, z + 0.09, 9.5, 12.3, 'White')

    def chapeu(b):
        n = 10
        for i in range(n):
            u0, u1 = -2.9 + 5.8 * i / n, -2.9 + 5.8 * (i + 1) / n
            h = lambda u: 12.35 + 1.25 * math.cos(u / 2.9 * math.pi / 2)
            q = [(u0, h(u0), 3.7), (u1, h(u1), 3.7), (u1, h(u1), -3.7), (u0, h(u0), -3.7)]
            cor = ('ClothPink', 'White', 'LabTeal', 'White')[i % 4]
            b.k.quad(*q, cor)
            b.k.quad(*[(x, y - 0.1, z) for x, y, z in q[::-1]], 'White')
            for z, f in ((3.7, 1), (-3.7, -1)):
                k = [(u0, h(u0) - 0.1, z), (u1, h(u1) - 0.1, z), (u1, h(u1), z), (u0, h(u0), z)]
                b.k.quad(*(k if f > 0 else k[::-1]), 'ClothPink')
        for z in (-3.1, 3.1): b.k.tube((-2.0, 12.33, z), (2.0, 12.33, z), 0.07, sides=6, color='White')
        for x in (-1.95, 1.95): b.k.tube((x, 12.2, -3.6), (x, 12.75, 3.6), 0.06, sides=6, color='White')
        b.solido(-2.8, 12.7, -3.6, 2.8, 13.2, 3.6)
        with b.frame(2.12, 7.95, 0.6, 90):
            sol80(b, 0, 0.1, 0.02, 1.15)
        with b.frame(-2.12, 7.95, 0.6, -90): sol80(b, 0, 0.1, 0.02, 1.15)
        b.marca('luz', 'ClothPink', 0, 11.6, 0, 0, 10, 1.8, 1.5)
    depois(c, chapeu)
    topo.saque(1.3, -1.9, 'General')
    o.caixa(topo, 'vila', -1.42, -2.28, 90)
    s[1].saque(-0.9, -2.2, 'Outdoor')
    return c


def trilha_escorrega():
    cx, cz, r = circulo
    y0, y1 = 9.44, 0.18
    pts = [Vector((torreX, 0, z)) for z in (13.62, 12.4, 10.6, 8.8)]
    n = 44
    for i in range(n + 1):
        a = math.pi + math.radians(450) * i / n
        pts.append(Vector((cx + math.cos(a) * r, 0, cz + math.sin(a) * r)))
    pts += [Vector((cx + 1.2, 0, cz - r)), Vector((cx + 2.5, 0, cz - r)), Vector((cx + 3.4, 0, cz - r))]
    comp = [0.0]
    for p, q in zip(pts, pts[1:]): comp.append(comp[-1] + (q - p).length)
    for p, s in zip(pts, comp):
        t = s / comp[-1]
        p.y = y0 + (y1 - y0) * (t if t < 0.94 else 0.94 + (t - 0.94) * 0.999)
    return pts


def escorrega(o):
    def faz():
        pts = trilha_escorrega()
        lados_ = []
        for i in range(len(pts)):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)])
            lados_.append(Vector((d.z, 0, -d.x)).normalized())
        perfil = [(-0.98, 0.78), (-0.86, 0.32), (-0.55, 0.04), (0.0, 0.0), (0.55, 0.04), (0.86, 0.32), (0.98, 0.78)]
        for i in range(len(pts) - 1):
            b = bloco('escorrega_%d' % (i // 12))
            p, q, l, g = pts[i], pts[i + 1], lados_[i], lados_[i + 1]
            em = lambda k, s, u, h: k + s * u + Vector((0, h, 0))
            for (u0, h0), (u1, h1) in zip(perfil, perfil[1:]):
                f = [em(p, l, u0, h0), em(p, l, u1, h1), em(q, g, u1, h1), em(q, g, u0, h0)]
                normal = (f[1] - f[0]).cross(f[2] - f[0])
                if normal.y < 0 or abs(normal.y) < 1e-6 and normal.dot(l * -u0) < 0: f = f[::-1]
                b.k.quad(*f, 'ClothYellow' if i // 4 % 2 else 'PlasterCream')
                b.k.quad(*[k - Vector((0, 0.05, 0)) - (l * (0.05 if u0 + u1 < 0 else -0.05) if abs(u0 + u1) > 1.0 else Vector()) for k in f[::-1]], 'ClothOrange')
            for s in (-1, 1): b.g.tube(em(p, l, s * 0.98, 0.79), em(q, g, s * 0.98, 0.79), 0.06, sides=6, color='Neon', caps=(False, False))
            a = [em(p, l, -0.5, 0.075), em(p, l, 0.5, 0.075), em(q, g, 0.5, 0.075), em(q, g, -0.5, 0.075)]
            b.a.quad(*(a if (a[1] - a[0]).cross(a[2] - a[0]).y > 0 else a[::-1]), 'WaterShallow')
            b.casco([em(k, s, u, h) for k, s in ((p, l), (q, g)) for u in (-0.8, 0.8) for h in (0.03, -0.2)])
            for s in (-1, 1): b.casco([em(k, e, s * u, h) for k, e in ((p, l), (q, g)) for u in (0.8, 1.02) for h in (-0.2, 0.82)])
        for i in range(len(pts) - 1):
            p, q, l, g = pts[i], pts[i + 1], lados_[i], lados_[i + 1]
            if min(p.y, q.y) > 2.35 or i < 20: continue
            b = bloco('escorrega_base')
            v = [p - l * 0.72, p + l * 0.72, q + g * 0.72, q - g * 0.72]
            pes = [min(fundo_piscina if (piso_em(k.x, k.z) or 0) < 0 else 0.0, 0.0) - 0.15 for k in v]
            topo = [k.y - 0.03 for k in v]
            for a, c in ((1, 2), (3, 0)):
                f = [(v[a].x, pes[a], v[a].z), (v[a].x, topo[a], v[a].z), (v[c].x, topo[c], v[c].z), (v[c].x, pes[c], v[c].z)]
                b.k.quad(*f, ('LabTeal', 'White')[i // 2 % 2])
            if i == len(pts) - 2: b.k.quad((v[2].x, pes[2], v[2].z), (v[2].x, topo[2], v[2].z), (v[3].x, topo[3], v[3].z), (v[3].x, pes[3], v[3].z), 'White')
            if i == 20 or min(pts[i - 1].y, p.y) > 2.35: b.k.quad((v[0].x, pes[0], v[0].z), (v[0].x, topo[0], v[0].z), (v[1].x, topo[1], v[1].z), (v[1].x, pes[1], v[1].z), 'White')
            b.casco([(k.x, h, k.z) for k, a, c in zip(v, pes, topo) for h in (a, c)])
        b = bloco('escorrega_pe')
        for i in range(7, len(pts) - 3, 5):
            p, l = pts[i], lados_[i]
            if any(abs(math.hypot(w.x - p.x, w.z - p.z)) < 1.3 and w.y < p.y - 1.5 for w in pts):
                e = Vector((circulo[0], p.y - 0.35, circulo[1]))
                viga3(b, e, p + Vector((0, -0.25, 0)), 0.14, 0.18, 'White')
                continue
            base = piso_em(p.x, p.z)
            y = -0.4 if base is None else base - 0.1
            b.k.tube((p.x, y, p.z), (p.x, p.y - 0.04, p.z), 0.11, sides=8, color='White', caps=(False, False))
            b.solido(p.x - 0.1, y, p.z - 0.1, p.x + 0.1, p.y - 0.25, p.z + 0.1)
        b.k.tube((circulo[0], -0.4, circulo[1]), (circulo[0], 9.2, circulo[1]), 0.26, sides=12, color='ClothPink')
        for h in range(5): b.k.tube((circulo[0], 0.6 + h * 1.8, circulo[1]), (circulo[0], 1.4 + h * 1.8, circulo[1]), 0.275, sides=12, color='White', caps=(True, True))
        b.solido(circulo[0] - 0.2, -0.4, circulo[1] - 0.2, circulo[0] + 0.2, 9.2, circulo[1] + 0.2)
        f = pts[-1]
        queda(b, f.x, f.y + 0.07, f.z, 90, 1.0, 0.5)
    o.depois.append(faz)


def bar_molhado(o):
    a = math.radians(4)
    x, _, z = na_piscina(a, margem(a) + 1.9)

    def faz():
        b = bloco('bar_molhado')
        with b.frame(x, 0, z, 90 - math.degrees(a)):
            for i in range(9):
                t0, t1 = math.radians(130 + 100 * i / 9), math.radians(130 + 100 * (i + 1) / 9)
                q = lambda t, r: (math.sin(t) * r, math.cos(t) * r)
                prisma_(b, [q(t0, 1.7), q(t0, 2.1), q(t1, 2.1), q(t1, 1.7)], -0.3, 1.02, 'White', ('ClothPink', 'LabTeal')[i % 2])
                prisma_(b, [q(t0, 1.55), q(t0, 2.35), q(t1, 2.35), q(t1, 1.55)], 1.02, 1.09, 'WoodLight', 'WoodDark', False, 'k', True)
            for i in range(5):
                t = math.radians(136 + 22 * i)
                u, v = math.sin(t) * 3.0, math.cos(t) * 3.0
                b.k.tube((u, fundo_piscina - 0.1, v), (u, 0.22, v), 0.13, sides=10, color='White', caps=(False, False))
                b.k.tube((u, 0.22, v), (u, 0.32, v), 0.24, 0.24, 12, 'ClothPink')
                b.solido(u - 0.17, fundo_piscina - 0.1, v - 0.17, u + 0.17, 0.32, v + 0.17)
            for g in range(45, 360, 90):
                u, v = math.sin(math.radians(g)) * 3.7, math.cos(math.radians(g)) * 3.7
                b.k.tube((u, -1.3, v), (u, 2.9, v), 0.13, 0.11, 9, 'WoodDark', (False, False))
                b.solido(u - 0.12, -1.3, v - 0.12, u + 0.12, 2.9, v + 0.12)
            cone(b, 0, 2.85, 0, 4.3, 2.9, 16, 'palha', 0.5, 0.12, 5, False)
            desenha(b, 'com_garrafeira', 0, deque_y, 1.4, 180, 0)
            desenha(b, 'com_freezer', 1.75, deque_y, 0.6, -90, 1)
            b.marca('luz', 'TorchGlow', 0, 2.5, -0.6, 0, 9.5, 2.0, 1.5)
            for i in range(10):
                t = math.tau * i / 10
                b.g.blob((math.sin(t) * 4.2, 2.78, math.cos(t) * 4.2), 0.07, ('Neon', 'LumeCyan', 'HotSpark')[i % 3])
            with b.frame(0, 3.35, -4.35, 180): escrita(b, 'BAR MOLHADO', 0, 0, 0, 0, 0.55, 'Neon', 'g', 4.4)
        with b.frame(x, 0, z, 90 - math.degrees(a)): b.marca('saque', 'Bar', -0.6, deque_y + 0.01, -0.4, 0, 0.5, 0)
    o.depois.append(faz)
    return x, z


def portico(o):
    def faz():
        b = bloco('portico')
        for s in (-1, 1):
            for k, (u, h, cor) in enumerate(((5.0, 6.6, 'PlasterPink'), (5.9, 5.4, 'White'), (6.8, 4.2, 'LabTeal'))):
                prisma_(b, [(s * u - 0.32, 54.6), (s * u + 0.32, 54.6), (s * u + 0.32, 56.6), (s * u - 0.32, 56.6)], -0.5, h, 'White', cor)
                for y in (0.8, 1.1, 1.4): b.d.tijolo(s * u - 0.34, y, 54.58, s * u + 0.34, y + 0.1, 56.62, 'White' if cor != 'White' else 'ClothPink')
            prisma_(b, [(s * 7.3, 55.3), (s * 14.0, 54.0), (s * 14.0, 54.35), (s * 7.3, 55.65)], -0.5, 1.7, 'White', 'PlasterPeach')
        n = 16
        em = lambda t, r, h: (-5.0 + 10.0 * t, 5.2 + math.sin(math.pi * t) * 1.5 + h, r)
        for i in range(n):
            q = [em(i / n, 55.0, 0), em((i + 1) / n, 55.0, 0), em((i + 1) / n, 55.0, 1.3), em(i / n, 55.0, 1.3)]
            for z, f in ((56.2, 1), (55.0, -1)):
                k = [(x, y, z) for x, y, _ in q]
                b.k.quad(*(k if f > 0 else k[::-1]), 'LabTeal')
            b.k.quad((q[3][0], q[3][1], 56.3), (q[2][0], q[2][1], 56.3), (q[2][0], q[2][1], 54.9), (q[3][0], q[3][1], 54.9), 'White')
            b.k.quad((q[0][0], q[0][1], 54.9), (q[1][0], q[1][1], 54.9), (q[1][0], q[1][1], 56.3), (q[0][0], q[0][1], 56.3), 'White')
            for z in (56.24, 54.96): b.g.tube((q[3][0], q[3][1] - 0.12, z), (q[2][0], q[2][1] - 0.12, z), 0.035, sides=5, color='Neon', caps=(False, False))
        for z, yaw in ((56.22, 0), (54.98, 180)):
            with b.frame(0, 0, z, yaw):
                escrita(b, 'BALNEÁRIO', 0, 7.15, 0, 0, 0.62, 'EyeWhite', 'g', 5.2)
                escrita(b, 'SÃO BENTO', 0, 6.35, 0, 0, 0.74, 'HotSpark', 'g', 6.0)
        with b.frame(0, 8.2, 55.6):
            sol80(b, 0, 0, 0.12, 1.25)
            with b.frame(0, 0, 0, 180): sol80(b, 0, 0, 0.12, 1.25)
        for x in (-3.0, 3.0): b.marca('luz', 'ClothPink', x, 5.0, 57.4, 0, 12, 2.0, 1.5)
        b.marca('luz', 'LumeCyan', 0, 5.0, 53.6, 0, 11, 1.6, 1.5)
    o.depois.append(faz)
    o.poe('bl_guarita', 9.4, 52.2, 0)


def rotatoria(o):
    x0, z0 = 0.0, 43.4

    def faz():
        b, n = bloco('rotatoria'), 32
        q = lambda i, r: (x0 + math.cos(math.tau * i / n) * r, z0 + math.sin(math.tau * i / n) * r)
        for i in range(n):
            prisma_(b, [q(i, 3.9), q(i, 4.3), q(i + 1, 4.3), q(i + 1, 3.9)], -0.3, 0.34, 'White')
        rng = random.Random(4)
        for i in range(34):
            a, r = math.tau * i / 34, rng.uniform(2.5, 3.6)
            p = (x0 + math.cos(a) * r, 0.0, z0 + math.sin(a) * r)
            b.d.tube(p, (p[0], 0.26, p[2]), 0.05, sides=4, color='LeafMid')
            b.d.blob((p[0], 0.34, p[2]), 0.12, ('ClothPink', 'ClothYellow', 'White')[i % 3])
    o.depois.append(faz)
    o.poe('chafariz', x0, z0, 0, y=0.0, livre=True)
    for a in (40, 160, 280): o.poe('bl_flamingo', x0 + math.sin(math.radians(a)) * 2.6, z0 + math.cos(math.radians(a)) * 2.6, a - 90, y=0.0, livre=True, semente=a % 2)
    o.poe('bl_carrinho_golfe', 6.2, 46.6, 150, y=0.08, livre=True)
    o.poe('bl_carrinho_golfe', -6.4, 40.6, 20, y=0.08, livre=True)


def balizas(o, linhas, chao):
    def faz():
        for pts, w in linhas:
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                L = math.hypot(x1 - x0, z1 - z0)
                n = max(1, round(L / 5.0))
                for i in range(n):
                    t, s = (i + 0.5) / n, 1 if i % 2 else -1
                    x, z = x0 + (x1 - x0) * t + (z1 - z0) / L * s * (w / 2 + 0.4), z0 + (z1 - z0) * t - (x1 - x0) / L * s * (w / 2 + 0.4)
                    if chao.dono_em(x, z) is not None: continue
                    b = bloco('balizas_%d' % round(x / 30))
                    b.k.tube((x, -0.1, z), (x, 0.5, z), 0.07, sides=8, color='White', caps=(False, False))
                    b.g.tube((x, 0.5, z), (x, 0.66, z), 0.085, 0.085, 8, 'TorchGlow')
                    b.k.tube((x, 0.66, z), (x, 0.72, z), 0.12, 0.06, 8, 'LabTeal')
    o.depois.append(faz)


def tenis(o):
    x0, z0, L, W = -27.0, 38.5, 10.6, 5.6

    def faz():
        b = bloco('tenis')
        ln = lambda a, c, e, f: tampa(b, [(x0 + a, z0 + e), (x0 + c, z0 + e), (x0 + c, z0 + f), (x0 + a, z0 + f)], 0.072, 'White', 'd')
        for e in (-3.9, -2.95, 2.88, 3.83): ln(-8.6, 8.6, e, e + 0.07)
        for a in (-8.6, -4.6, 4.53, 8.53): ln(a, a + 0.07, -3.9 if abs(a) > 5 else -2.95, 3.9 if abs(a) > 5 else 2.95)
        ln(-4.6, 4.6, -0.035, 0.035)
        for s in (-1, 1):
            b.k.tube((x0, 0, z0 + s * 4.4), (x0, 1.12, z0 + s * 4.4), 0.05, sides=8, color='White')
        for i in range(30): b.d.tijolo(x0 - 0.008, 0.12, z0 - 4.4 + 8.8 * i / 30, x0 + 0.008, 1.0, z0 - 4.4 + 8.8 * i / 30 + 0.02, 'ClothWhite', sem='bc')
        for y in (0.14, 0.42, 0.7): b.d.tijolo(x0 - 0.008, y, z0 - 4.4, x0 + 0.008, y + 0.02, z0 + 4.4, 'ClothWhite')
        b.k.tijolo(x0 - 0.025, 0.98, z0 - 4.4, x0 + 0.025, 1.08, z0 + 4.4, 'White')
        b.solido(x0 - 0.05, 0, z0 - 4.4, x0 + 0.05, 1.05, z0 + 4.4)
        postes = [(x0 - L + 2 * L * i / 6, z0 + W) for i in range(7)] + [(x0 - L, z0 + W - 2 * W * i / 3) for i in range(1, 4)] + [(x0 - L + 2 * L * i / 6, z0 - W) for i in range(1, 3)]
        for x, z in postes: b.k.tube((x, 0, z), (x, 3.0, z), 0.045, sides=6, color='PaintGreen')
        for (xa, za), (xc, zc) in (((x0 - L, z0 + W), (x0 + L, z0 + W)), ((x0 - L, z0 + W), (x0 - L, z0 - W)), ((x0 - L, z0 - W), (x0 - L / 3, z0 - W))):
            for y in (0.08, 1.5, 2.96): b.k.tube((xa, y, za), (xc, y, zc), 0.03, sides=5, color='PaintGreen')
            n = round(math.hypot(xc - xa, zc - za) / 0.45)
            for i in range(n):
                p, q = [Vector((xa + (xc - xa) * t, 0, za + (zc - za) * t)) for t in (i / n, (i + 1) / n)]
                b.d.tube(p + Vector((0, 0.1, 0)), q + Vector((0, 2.95, 0)), 0.008, sides=3, color='ClothGreen', caps=(False, False))
                b.d.tube(q + Vector((0, 0.1, 0)), p + Vector((0, 2.95, 0)), 0.008, sides=3, color='ClothGreen', caps=(False, False))
            b.solido(min(xa, xc) - 0.05, 0, min(za, zc) - 0.05, max(xa, xc) + 0.05, 3.0, max(za, zc) + 0.05)
    o.depois.append(faz)
    o.poe('bl_cadeira_juiz', x0, z0 + 4.95, 180, y=0.05)
    o.poe('banco_cidade', x0 + 4.0, z0 - 5.0, 0, y=0.05)
    o.poe('bebedouro', x0 + 6.2, z0 - 5.1, 0, y=0.05)
    o.poe('com_engradado', x0 + 2.2, z0 - 5.0, 0, y=0.05)
    o.saques.append((x0 + 5.0, 0.05, z0 - 4.2, 'Outdoor'))
    for x in (x0 - 7.0, x0 + 7.0): o.poe('poste_luz', x, z0 + 4.8 if x < x0 else z0 - 5.1, 180 if x < x0 else 0, y=0.05)


def minigolfe(o):
    pistas = [((25.6, 21.8), (25.6, 13.6), None), ((28.8, 12.6), (28.8, 21.4), 'bl_moinho'), ((32.0, 21.8), (32.0, 13.0), None), ((35.2, 12.6), (35.2, 21.4), 'bl_baleia'), ((38.4, 21.8), (38.4, 13.0), 'bl_castelinho')]

    def faz():
        b = bloco('minigolfe')
        prisma_(b, [(23.6, 11.0), (40.4, 11.0), (40.4, 23.6), (23.6, 23.6)], -0.4, 0.05, 'PlasterCream', 'White')
        for i, ((x, z0), (_, z1), peca_) in enumerate(pistas):
            a, c = min(z0, z1) - 0.6, max(z0, z1) + 0.6
            tampa(b, [(x - 0.6, a), (x + 0.6, a), (x + 0.6, c), (x - 0.6, c)], 0.075, 'ClothGreen' if i % 2 else 'PaintGreen')
            cor = ('ClothPink', 'LabTeal', 'ClothYellow', 'ClothOrange', 'ClothPink')[i]
            for q in ((x - 0.74, x - 0.6, a - 0.14, c + 0.14), (x + 0.6, x + 0.74, a - 0.14, c + 0.14), (x - 0.6, x + 0.6, a - 0.14, a), (x - 0.6, x + 0.6, c, c + 0.14)):
                b.k.tijolo(q[0], 0.03, q[2], q[1], 0.24, q[3], cor, sem='b')
                b.solido(q[0], 0.0, q[2], q[1], 0.24, q[3])
            b.d.tube((x, 0.076, z1), (x, 0.08, z1), 0.09, sides=12, color='Black')
            b.d.tube((x, 0.07, z1), (x, 1.5, z1), 0.018, sides=6, color='White')
            b.d.pol([(x + 0.02, 1.48, z1 + 0.012), (x + 0.02, 1.18, z1 + 0.012), (x + 0.42, 1.33, z1 + 0.012)], cor)
            b.d.pol([(x + 0.42, 1.33, z1 - 0.012), (x + 0.02, 1.18, z1 - 0.012), (x + 0.02, 1.48, z1 - 0.012)], cor)
            for p_, q_ in (((x + 0.02, 1.48), (x + 0.42, 1.33)), ((x + 0.42, 1.33), (x + 0.02, 1.18))): b.d.quad((*q_, z1 - 0.012), (*p_, z1 - 0.012), (*p_, z1 + 0.012), (*q_, z1 + 0.012), cor)
            b.d.blob((x + 0.1, 0.12, z0), 0.045, 'White')
            with b.frame(x + 0.95, 0.05, z0, 0 if z0 > z1 else 180):
                b.d.tijolo(-0.03, 0, -0.03, 0.03, 0.7, 0.03, 'WoodDark')
                b.d.tijolo(-0.2, 0.6, 0.03, 0.2, 0.95, 0.06, 'White')
                escrita(b, str(i + 1), 0, 0.78, 0.066, 0, 0.26, cor if cor != 'White' else 'Black')
        for z, h in ((16.4, 0.3), (17.0, 0.42), (17.6, 0.3)): b.k.tijolo(31.42, 0.07, z - 0.3, 32.58, 0.07 + h * 0.4, z + 0.3, 'PaintGreen', sem='b')
        for s in (-1, 1): b.k.tijolo(25.6 + s * 0.4 - 0.2, 0.07, 17.4, 25.6 + s * 0.4 + 0.2, 0.42, 17.8, 'ClothPink', sem='b')
    o.depois.append(faz)
    for (x, z0), (_, z1), nome in pistas:
        if nome: o.poe(nome, x, 17.0, {'bl_baleia': 90, 'bl_moinho': 0, 'bl_castelinho': 0}[nome], y=0.07, livre=True)
    o.poe('bl_mesa_praia', 30.4, 23.0, y=0.05, livre=True)
    o.poe('com_jardineira', 39.8, 22.9, 180, y=0.05, livre=True)
    o.saques.append((33.6, 0.05, 12.0, 'Outdoor'))


def praia(o, solo):
    def faz():
        rng = random.Random(8)
        xs, zs = [-48 + 3.2 * i for i in range(31)], [areia0 - 2.4 * j for j in range(9)]
        for i in range(30):
            for j in range(8):
                a, c, d, e = xs[i], xs[i + 1], zs[j + 1], zs[j]
                if math.hypot((a + c) / 2, (d + e) / 2) > 59: continue
                y = lambda x, z: solo(x, z) + 0.05
                b = bloco('areia_%d' % (i // 6))
                cor = 'Sand' if (d + e) / 2 > -34 else 'SandWet'
                b.k.pol([(a, y(a, d), d), (a, y(a, e), e), (c, y(c, e), e)], cor)
                b.k.pol([(a, y(a, d), d), (c, y(c, e), e), (c, y(c, d), d)], cor)
        b = bloco('calcadao')
        z0, z1, n = -20.4, -17.2, 58
        for k in range(4):
            meio = z0 + (k + 0.5) * (z1 - z0) / 4
            for i in range(n):
                x, y_ = -40.8 + 68.2 * i / n, -40.8 + 68.2 * (i + 1) / n
                if y_ > 21.6 and meio < -18.6: continue
                f = lambda v: meio + math.sin(v * 0.95 + k * 0.0) * 0.27
                tampa(b, [(x, f(x) - 0.2), (y_, f(y_) - 0.2), (y_, f(y_) + 0.2), (x, f(x) + 0.2)], 0.062, 'ClothBlack', 'd')
        for x in range(-40, 21, 4):
            b.d.tijolo(x - 0.12, 0.05, z0 + 0.02, x + 0.12, 0.42, z0 + 0.26, 'White', sem='b')
    o.depois.append(faz)
    base = lambda x, z: solo(x, z) + 0.05
    for i, (x, z) in enumerate(((-34, -25.5), (-25.5, -27.6), (-16.5, -25.2), (-7.5, -28.0), (2.5, -25.6), (11.5, -28.2), (19.5, -25.4))):
        o.poe('bl_ombrelone', x, z, 0, y=base(x, z), semente=i, livre=True)
        for s in (-1, 1): o.poe('com_espreguicadeira', x + s * 1.25, z - 0.4, 180, y=base(x, z - 0.4) - 0.03, semente=i + (s > 0), livre=True)
        o.poe('bl_mesa_praia', x + 0.1, z + 1.5, 0, y=base(x, z + 1.5), semente=i, livre=True)
    for x, z, i in ((-21, -22.8, 0), (7.0, -22.9, 1)): o.poe('bl_quiosque', x, z, 180, y=base(x, z), semente=i, livre=True)
    o.poe('bl_salva_vidas', -3.0, -31.0, 180, y=base(-3, -31.0) - 0.1, livre=True)
    o.poe('bl_pranchas', 14.6, -22.0, 180, y=base(14.6, -22), livre=True)
    o.poe('bl_ducha', -12.0, -21.6, 180, y=base(-12, -21.6), livre=True)
    for i, (x, z) in enumerate(((-38.5, -22.6), (-29.5, -22.2), (-11.2, -23.6), (0.5, -22.3), (16.8, -23.6), (-44, -27.0))): o.poe('bl_coqueiro', x, z, 40 * i, y=solo(x, z) - 0.05, semente=i, livre=True)

    def rede():
        b = bloco('volei')
        x0, x1, z = -18.5, -10.5, -31.4
        for x in (x0, x1): b.k.tube((x, solo(x, z) - 0.4, z), (x, 1.2, z), 0.06, sides=7, color='ClothYellow')
        for i in range(24):
            x = x0 + (x1 - x0) * i / 24
            b.d.tijolo(x, 0.25, z - 0.007, x + 0.018, 1.1, z + 0.007, 'ClothWhite', sem='bc')
        for y, h in ((0.22, 0.05), (0.5, 0.02), (0.8, 0.02), (1.08, 0.07)): b.d.tijolo(x0, y, z - 0.012, x1, y + h, z + 0.012, 'ClothYellow' if h > 0.03 else 'ClothWhite')
        b.k.blob((-13.0, solo(-13, -30.0) + 0.17, -30.0), 0.12, 'White')
    o.depois.append(rede)
    o.saques += [(-19.2, base(-19.2, -24.9), -24.9, 'Bar'), (4.6, base(4.6, -24.8), -24.8, 'Bar'), (-9.2, base(-9.2, -26.4), -26.4, 'Outdoor')]


def marina(o, solo):
    baixo = -1.25

    def faz():
        rng = random.Random(5)

        def trecho(x0, x1, z0, z1, y0, y1, nome):
            b, n = bloco(nome), max(1, round((z1 - z0) / 0.26))
            y = lambda z: y0 + (y1 - y0) * (z - z0) / (z1 - z0)
            for i in range(n):
                a, c = z0 + (z1 - z0) * i / n + 0.012, z0 + (z1 - z0) * (i + 1) / n - 0.012
                f = [(x0, y(a), a), (x0, y(c), c), (x1, y(c), c), (x1, y(a), a)]
                b.k.quad(*f, rng.choice(('PlankLight', 'WoodLight', 'DeadWood', 'PlankLight')))
                b.k.quad((x0, y(a) - 0.08, a), (x0, y(a), a), (x1, y(a), a), (x1, y(a) - 0.08, a), 'WoodDark')
            b.casco([(x, y(z) - h, z) for x in (x0, x1) for z in (z0, z1) for h in (0.0, 0.3)])
            for x in (x0 + 0.08, x1 - 0.08): viga3(b, (x, y(z0) - 0.34, z0 + 0.03), (x, y(z1) - 0.34, z1 - 0.03), 0.15, 0.24, 'White')
            m = max(1, round((z1 - z0) / 4.5))
            for i in range(m + 1):
                z = z0 + 0.3 + (z1 - z0 - 0.6) * i / m
                for x in (x0 + 0.12, x1 - 0.12):
                    b.k.tube((x, solo(x, z) - 0.6, z), (x, y(z) + 0.55, z), 0.13, sides=8, color='WoodDark')
                    b.k.tube((x, y(z) + 0.5, z), (x, y(z) + 0.6, z), 0.15, sides=8, color='White')
                    b.solido(x - 0.1, solo(x, z) - 0.6, z - 0.1, x + 0.1, y(z) + 0.5, z + 0.1)
        trecho(39.6, 42.4, -33.0, -21.5, baixo, 0.06, 'marina_a')
        trecho(39.6, 42.4, -47.6, -33.0, baixo, baixo, 'marina_b')
        b = bloco('molhe')
        nivel = lambda z: baixo + (0.06 - baixo) * max(0.0, (z + 33.0) / 11.5) - 0.36
        for i in range(10):
            za, zc = -21.4 - i * 2.05, -21.4 - (i + 1) * 2.05
            for x, s in ((39.75, -1), (42.25, 1)):
                f = [(x + s * 0.5, solo(x, za) - 0.6, za), (x, nivel(za), za), (x, nivel(zc), zc), (x + s * 0.5, solo(x, zc) - 0.6, zc)]
                b.k.quad(*(f if s < 0 else f[::-1]), 'CastleStoneDark' if i % 2 else 'CastleStone')
            b.casco([(x, h, z) for z in (za, zc) for x, h in ((39.75, nivel(z)), (42.25, nivel(z)), (39.25, solo(39.25, z) - 0.6), (42.75, solo(42.75, z) - 0.6))])
        f = [(39.25, solo(39.25, -41.9) - 0.6, -41.9), (39.75, nivel(-41.9), -41.9), (42.25, nivel(-41.9), -41.9), (42.75, solo(42.75, -41.9) - 0.6, -41.9)]
        b.k.quad(*f[::-1], 'CastleStone')
        trecho(30.0, 46.0, -50.4, -47.6, baixo, baixo, 'marina_c')
        b = bloco('marina_c')
        for i, x in enumerate((31.0, 45.0, 41.0)):
            z = -49.0 if i < 2 else -40.5
            b.k.tube((x if i < 2 else 42.25, baixo, z), (x if i < 2 else 42.25, baixo + 2.4, z), 0.05, sides=6, color='White')
            b.g.blob((x if i < 2 else 42.25, baixo + 2.5, z), 0.14, 'TorchGlow')
            b.marca('luz', 'TorchGlow', x, baixo + 2.4, z, 0, 9, 1.8, 1.5)
        degraus_agua(bloco('marina_d'), 37.9, -45.6, baixo, solo)
        b = bloco('marina_d')
        for x, s in ((38.9, -1), (39.9, 1)):
            k = [(x, -6.0, -46.6), (x, baixo - 0.36, -46.6), (x, baixo - 0.36, -44.6), (x, -6.0, -44.6)]
            b.k.quad(*(k[::-1] if s < 0 else k), 'CastleStone')
        for z, s in ((-46.6, -1), (-44.6, 1)):
            k = [(38.9, -6.0, z), (39.9, -6.0, z), (39.9, baixo - 0.36, z), (38.9, baixo - 0.36, z)]
            b.k.quad(*(k if s > 0 else k[::-1]), 'CastleStone')
        b.solido(38.9, -6.0, -46.6, 39.9, baixo - 0.36, -44.6)
    o.depois.append(faz)
    for i, (x, z, g) in enumerate(((36.4, -40.6, 180), (45.2, -41.6, 180), (35.2, -52.6, 90))): o.poe('bl_lancha', x, z, g, y=agua_y - 0.55, semente=i, livre=True)
    for i, (x, z, g) in enumerate(((30.6, -45.6, 30), (33.0, -46.0, -10), (27.6, -36.9, 200), (24.8, -36.2, 160))): o.poe('bl_pedalinho', x, z, g, y=agua_y - 0.3 if i < 2 else max(solo(x, z), agua_y - 0.3), semente=i, livre=True)
    o.poe('boia_mar', 24.0, -52.0, y=agua_y - 0.45, livre=True)


def degraus_agua(b, x, z, topo, solo):
    n, p, w = 14, 0.34, 1.9
    for i in range(1, n):
        y = topo - i * 0.2
        x1 = x + 1.7 - (i - 1) * p
        b.k.tijolo(x1 - p, y - 0.1, z - w / 2 + 0.1, x1, y, z + w / 2 - 0.1, 'PlankLight' if y > agua_y else 'DeadWood')
        b.k.tijolo(x1 - p, y - 0.3, z - w / 2 + 0.13, x1 - p + 0.05, y - 0.1, z + w / 2 - 0.13, 'WoodDark')
    b.casco([(x + 1.7, topo, z + s * w / 2) for s in (-1, 1)] + [(x + 1.7, topo - 0.5, z + s * w / 2) for s in (-1, 1)] + [(x + 1.7 - (n - 1) * p, topo - (n - 1) * 0.2 - h, z + s * w / 2) for s in (-1, 1) for h in (0.0, 0.3)])
    for s in (-1, 1): viga3(b, (x + 1.7, topo - 0.42, z + s * (w / 2 - 0.06)), (x + 1.7 - (n - 1) * p, topo - (n - 1) * 0.2 - 0.42, z + s * (w / 2 - 0.06)), 0.12, 0.3, 'White')


def deque_movel(o):
    for i, g in enumerate((38, 62, 88, 118, 238, 262, 286)):
        a = math.radians(g)
        r = margem(a) + 2.0
        x, _, z = na_piscina(a, r)
        yaw = math.degrees(math.atan2(px - x, pz - z))
        for s in (-0.75, 0.75):
            u, v = x + math.cos(math.radians(yaw)) * s, z - math.sin(math.radians(yaw)) * s
            o.poe('com_espreguicadeira', u, v, yaw, y=deque_y, semente=i + (s > 0), livre=True)
        if i % 2 == 0: o.poe('com_guarda_sol', *na_piscina(a + 0.13, margem(a + 0.13) + 2.6)[::2], yaw, y=deque_y, semente=i, livre=True)
        else: o.poe('bl_mesa_praia', *na_piscina(a + 0.13, margem(a + 0.13) + 1.6)[::2], yaw, y=deque_y, semente=i, livre=True)
    a = math.radians(200)
    q = na_piscina(a, margem(a) + 0.75)
    o.poe('bl_trampolim', q[0], q[2], math.degrees(math.atan2(px - q[0], pz - q[2])), y=deque_y, livre=True)
    o.poe('bl_coqueiro', ilha[0], ilha[1] + 0.9, 0, y=0.15, semente=2, livre=True)
    o.poe('com_espreguicadeira', ilha[0] - 0.9, ilha[1] - 0.4, 200, y=0.16, semente=1, livre=True)
    for i, g in enumerate((50, 104, 150, 222, 300, 330)):
        a = math.radians(g)
        q = na_piscina(a, deque(a) + 1.0)
        o.poe('bl_coqueiro', q[0], q[2], 60 * i, y=0.0, semente=i, livre=True)
    o.saques += [(*na_piscina(math.radians(75), margem(math.radians(75)) + 2.6, deque_y), 'Outdoor'), (*na_piscina(math.radians(250), margem(math.radians(250)) + 2.7, deque_y), 'Clothing')]
    o.poe('bl_ducha', *na_piscina(math.radians(135), margem(math.radians(135)) + 2.8)[::2], 0, y=deque_y, livre=True)


def passeios(o, solo):
    chao = Chao(o, raio=2.4, solo=solo)
    praia_, chega = 'faixas_praia', lambda pts, w, **op: chao.calcada(pts, w, 'faixas_praia', curva=6, raio=1.8, **op)
    chao.rua([(0, 58), (0, 48)], 6.4, 'asfalto', solta=(1,))
    chao.portao(0, 58, 0, 6.4)
    chao.praca((0, 43.4, 8.5), 'xadrez_praia', radial=32, nome='rotatoria')
    chao.canteiro((0, 43.4, 4.1))
    chao.fura([na_piscina(math.tau * i / lados, deque(math.tau * i / lados) - 0.02)[::2] for i in range(lados)], 'deque da piscina')
    chao.fura((23.6, 40.4, 11.0, 23.6), 'minigolfe')
    chao.fura((39.6, 42.4, -47.0, -21.5), 'marina')
    chao.praca((-37.6, -16.4, 32.9, 44.1), 'concreto', raio=0.0, nome='quadra de fora', alto=0.05, tons=('LabTeal',), malha=None, guia=('White', 'White'))
    chao.praca((-35.6, -18.4, 34.6, 42.4), 'saibro', raio=0.0, nome='saibro', alto=0.055, guia=None)
    chao.praca((-41.0, 27.6, -20.4, -17.2), 'concreto', raio=0.0, nome='calcadao', alto=0.05, tons=('White',), malha=None, guia=('White', 'White'))
    linhas = (([(0, 35.6), (0, 33.6)], 3.4, (1,)), ([(0, 20.4), (0, 15.6), (-1.0, 10.6)], 3.4, (0,)), ([(7.6, 43.4), (14, 41), (18.0, 37), (20.95, 37)], 3.0, ()), ([(-7.8, 43.0), (-12.5, 41.0), (-17.2, 38.5)], 2.6, ()),
            ([(-6.8, 27.0), (-10.4, 26.8), (-17, 25.4), (-30, 23.6), (-40.7, 22)], 2.4, ()), ([(-24, 14.2), (-31, 11.0), (-43.7, 9)], 2.2, ()), ([(-31.5, 10.8), (-34.5, 2.0), (-38.6, -5.2), (-41.5, -5.2)], 2.2, ()),
            ([(6.8, 27.0), (10.2, 27.0), (14, 25.6), (24.2, 20.6)], 2.4, ()), ([(14.0, 25.4), (18.5, 15.0), (20.4, 4.0), (22.6, -4.0), (27.4, -5.6), (27.4, -9.6)], 2.4, ()), ([(20.0, 6.4), (30, 8.2), (39, 6), (43.7, 6)], 2.2, ()),
            ([(26.0, 7.4), (36, 0.0), (39.6, -9.4), (42.6, -9.4)], 2.0, ()), ([(22.0, -2.0), (18.6, -9.5), (17.4, -17.6)], 2.4, ()), ([(-34.4, 1.6), (-36.6, -9.6), (-37.4, -17.6)], 2.2, ()), ([(39.2, -8.0), (41, -16), (41, -21.7)], 2.2, ()), ([(-29.6, -15.2), (-29.6, -17.6)], 2.2, ()))
    for pts, w, solta in linhas: chega(pts, w, solta=solta)
    for x, z in ((0, 33.9), (0, 20.2), (20.6, 37), (-6.9, 27), (6.9, 27), (27.4, -9.4)): chao.abre(x, z, 1.6)
    balizas(o, [(pts, w) for pts, w, _ in linhas], chao)
    return chao


def poucos_postos(o, salas, fora):
    guarda_, soltos = {}, 0
    for q in o.pontos[:]:
        if q[1] != 'posto': continue
        chave = (q[0].nome if q[0] else '', q[-1])
        if chave == ('', ''):
            soltos += 1
            if soltos <= fora: continue
        elif chave in salas and chave not in guarda_:
            guarda_[chave] = 1
            continue
        o.pontos.remove(q)


def balneario():
    o = Obra('balneario', 'ILHA/', 'Balneário São Bento')
    o.agua, o.alcance, o.saques = agua_y, 64.0, []
    covas(o)
    solo, chao = terreno(o)
    o.terreno, o.relevo = chao, lambda *a: None
    feito = passeios(o, chao)
    chao = o.terreno
    piscina(o)
    torre_escorrega(o)
    escorrega(o)
    bar_molhado(o)
    portico(o)
    rotatoria(o)
    tenis(o)
    minigolfe(o)
    praia(o, solo)
    marina(o, solo)
    deque_movel(o)
    recepcao(o)
    restaurante(o)
    boate(o)
    chales(o)
    for i, (x, z) in enumerate(((-12, 51), (12.6, 50.2), (-13, 32.5), (13.4, 32), (20, 45), (-33, 30.5), (-37, 15.8), (-38.5, 1.0), (44, 14.8), (42.5, -2.2), (20.8, 25.5), (-50, 15.6), (36.6, 27.0), (-23, -13.4))): o.poe('bl_coqueiro', x, z, 47 * i, semente=i, livre=True)
    for x, z, g in ((-4.6, 50.4, 90), (-13.8, 23.4, 0), (-27.6, 21.0, 0), (17.0, 27.4, 180), (23.2, 9.8, 0), (-36.8, 6.4, 90), (37.6, -5.2, 0), (-8.6, 16.4, 0), (12.0, 12.6, 180)): o.poe('poste_luz', x, z, g, livre=True)
    for x, y, z, tag in o.saques: o.ponto(None, 'saque', tag, x, y, z, 0, 0.5, 0)
    aligeira_resort(o)
    sitio(o, 'nivelado', 60, 14)
    mar(o, 44, 100, 3, agua_y, 180)
    ronda(o, (0, 0.06, 54), (7.5, 0.06, 43), (-7.5, 0.06, 43), (-14, 0.05, 25.6), (14, 0.05, 25.6), (19, 0.05, 13), (21, 0.05, 2), (-33, 0.05, 8), (0, 0.06, 13), (-24, 0.05, -18.8), (-8, 0.05, -18.8), (8, 0.05, -18.8), (22, 0.05, -18.8))
    for x, z, g, quem in ((-6.8, 47.6, 0, 'guarda'), (13.6, 25.8, 0, 'convidado'), (-29.6, 23.6, 90, 'guarda'), (-10.5, -19.0, 180, 'convidado'), (24.5, 9.0, 0, 'guarda'), (36.5, 11.8, 0, 'bicho'), (-22.5, 36.4, 0, 'convidado')): o.posto(x, z, g, quem, y=chao(x, z))
    veiculo(o, 'carro', 10.6, 47.4, 60)
    poucos_postos(o, (('boate', 'cassino'), ('boate', 'pista'), ('restaurante', 'salao'), ('recepcao', 'saguao'), ('chale_b2', 'terraco'), ('chale_a1', 'sala')), 0)
    o.posto(36.5, 11.8, 0, 'bicho', y=0.05)
    o.posto(-10.5, -19.0, 180, 'convidado', y=0.05)
    o.caixa(None, 'ferramentas', 44.8, -19.6, 180, y=solo(44.8, -19.6))
    o.vistas += [('chegada', (-2.0, 1.8, 66), (1.0, 5, 40)), ('piscina', (15.5, 2.2, 12.0), (-10, 3.5, 2)), ('piscina_b', (-3, 1.7, -13.4), (-14, 5, 12)), ('escorrega', (torreX, 11.2, 14.9), (-14, 5, -2)), ('mirante', (-22.6, 11.2, 18.6), (22, 0, -8)), ('bar', (3.0, 1.0, -4.6), (13, 2.2, 1.0)), ('praia', (-32, 1.0, -33.5), (6, 2.5, -14)), ('marina', (30, 1.4, -29), (42, -1, -48)), ('boate', (12.6, 1.7, 41), (28, 4, 36)), ('mar', (4, 5, -76), (0, 5, 0)), ('alto_mar', (52, 44, -70), (0, 0, 4)), ('alto_norte', (-46, 46, 78), (0, 0, 4)), ('planta', (0.5, 118, 2), (0, 0, 2)), ('minigolfe', (22.4, 1.8, 26), (33, 0.8, 16)), ('tenis', (-15, 2.0, 30.6), (-29, 1, 39)), ('longe', (60, 6, 180), (0, 6, 0), 45), ('chales_oeste', (-26, 1.7, 9), (-46, 3, 12)), ('chales_leste', (30, 1.7, 3), (48, 3, 0))]
    o.saque_nas_salas({'restaurante/cozinha': ('Kitchen', 3), 'restaurante/despensa': ('Market', 5), 'restaurante/salao': ('Living', 4), 'recepcao/saguao': ('General', 5), 'boate/cassino': ('Bar', 3), 'chale_b1/quarto': ('Bedroom', 3), 'chale_b2/quarto': ('Bedroom', 3)})
    o.termina()


def aligeira_resort(o):
    pesados = {'bl_coqueiro': 0.45, 'bl_mesa_boate': 0.6, 'bl_dj': 0.6, 'bl_cama_redonda': 0.7, 'bl_quiosque': 0.8, 'bl_mesa_praia': 0.6, 'bl_caca_niquel': 0.7}
    for q in o.itens:
        if q.nome not in pesados: continue
        foco, q.nome = chama_de(q.nome), leve(q.nome, pesados[q.nome])
        if foco: chamas[q.nome] = foco
        q.p = acervo[q.nome]
    todos, o.itens = o.itens, [q for q in o.itens if q.nome in acervo and not q.nome.startswith(('bl_', 'com_box'))]
    aligeira(o)
    o.itens = todos


if 'balneario' in args() or not args(): balneario()
