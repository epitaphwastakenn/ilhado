from OFICINA_navio import *
from ZONAS_carros import carcaca


def baleeira(b, x, y, z, yaw=0, pitch=0, roll=0, lona='JumpOrange'):
    with b.frame(x, y, z, yaw, pitch, roll):
        ts = [i / 7 * 2 - 1 for i in range(8)]
        meia = lambda t: 1.05 * (1 - abs(t) ** 2.6) + 0.05
        sobe = lambda t: 0.28 * t * t
        perfil = ((0.0, 0.0), (0.62, 0.14), (0.95, 0.5), (1.0, 0.95), (1.07, 0.97), (1.07, 1.05), (0.93, 1.05))
        aneis = [[Vector((s * u * meia(t), v * 1.0 + sobe(t) * (0.4 + v * 0.6), t * 3.05)) for u, v in perfil] for t in ts for s in (1,)]
        for s in (-1, 1):
            for a, c in zip(aneis, aneis[1:]):
                for i in range(len(perfil) - 1):
                    f = [Vector((s * q.x, q.y, q.z)) for q in (a[i], a[i + 1], c[i + 1], c[i])]
                    m = sum(f, Vector()) / 4
                    vira(b.k, f, 'Airliner' if i in (0, 1, 2) else 'JumpOrange' if i == 3 else 'WoodDark', (s * 1.0, 0.3 if i > 3 else -0.4, m.z * 0.15))
        for a, c in zip(ts, ts[1:]):
            for s in (-1, 1):
                p, q = meia(a) * 0.96, meia(c) * 0.96
                f = [(s * p, 1.04 + sobe(a), a * 3.05), (0, 1.42 + sobe(a) * 0.6, a * 3.0), (0, 1.42 + sobe(c) * 0.6, c * 3.0), (s * q, 1.04 + sobe(c), c * 3.05)]
                vira(b.k, f, lona, (s, 1.6, 0))
        for t in (-0.62, 0.62): b.d.tube((0, 1.2, t * 3.05), (0, 1.75, t * 3.05), 0.05, None, 6, 'MetalDark')
        ganchos = [b.pilha[-1] @ Vector((0, 1.72, t * 3.05)) for t in (-0.62, 0.62)]
        b.casco([(s * u, v, w) for s in (-1, 1) for u, v in ((0.2, 0.05), (1.05, 0.7), (1.05, 1.1)) for w in (-2.3, 2.3)] + [(0, 1.42, -2.3), (0, 1.42, 2.3), (0, 0.7, -3.1), (0, 0.7, 3.1)])
    return ganchos


def turco(b, x, y, z, lado, alcance=1.35):
    pts = [Vector((x, y + v, z + lado * u)) for u, v in ((0, 0), (0, 1.9), (0.15, 2.6), (0.6, 3.05), (alcance, 3.1))]
    b.k.path(pts, 0.1, 7, 'Airliner', (True, True), True)
    b.k.tijolo(x - 0.2, y, z - 0.2, x + 0.2, y + 0.3, z + 0.2, 'SteelGrayDark', 'b')
    b.solido(x - 0.14, y, z - 0.14, x + 0.14, y + 2.2, z + 0.14)
    return pts[-1]


def par_de_turcos(b, x, y, lado, caida=False):
    a, c = turco(b, x - 1.95, y, lado * 8.62, lado), turco(b, x + 1.95, y, lado * 8.62, lado)
    if not caida:
        ganchos = baleeira(b, x, y + 0.42, lado * 9.97, 90)
        for p in (a, c): b.d.tube(p, min(ganchos, key=lambda g: (g - p).length), 0.035, None, 5, 'MetalDark')
        return
    ganchos = baleeira(b, x + 0.2, y - 1.6, lado * 10.2, 90, 42, 6)
    b.d.tube(c, max(ganchos, key=lambda g: g.y), 0.035, None, 5, 'MetalDark')
    cabo(b, a, (a.x + 0.3, y - 3.4, a.z + lado * 0.1), 0.0)


def conteiner(b, x, y, z, yaw=0, cor='RoofTile', comp=6.1, pitch=0, roll=0, aberto=(), solido=True, chao='PlankDark', nome=None):
    w, h, t = 1.22, 2.6, 0.09
    with b.frame(x, y, z, yaw, pitch, roll):
        k, L = b.k, comp / 2
        lateral = [(u, 0.0) for u in ()]
        n = round((comp - 0.3) / 0.36)
        passo = (comp - 0.3) / n
        for s in (-1, 1):
            onda = []
            for i in range(n):
                p = -L + 0.15 + i * passo
                onda += [(p, 0.0), (p + passo * 0.32, 0.0), (p + passo * 0.5, 0.045), (p + passo * 0.82, 0.045)]
            onda.append((L - 0.15, 0.0))
            for (a, d0), (c, d1) in zip(onda, onda[1:]):
                f = [(a, 0.16, s * (w - 0.05 + d0)), (c, 0.16, s * (w - 0.05 + d1)), (c, h - 0.12, s * (w - 0.05 + d1)), (a, h - 0.12, s * (w - 0.05 + d0))]
                vira(b.k, f, cor, (0, 0, s))
                if aberto: vira(b.k, [(u, v, q - s * 0.03) for u, v, q in f], cor, (0, 0, -s))
            for y0, y1 in ((0, 0.17), (h - 0.13, h)): k.tijolo(-L, y0, s * (w - 0.07) - 0.07, L, y1, s * (w - 0.07) + 0.07, cor)
            for u in (-L + 0.075, L - 0.075): k.tijolo(u - 0.08, 0, s * (w - 0.07) - 0.075, u + 0.08, h + 0.01, s * (w - 0.07) + 0.075, cor)
        k.tijolo(-L + 0.05, h - 0.06, -w + 0.05, L - 0.05, h - 0.01, w - 0.05, cor)
        k.tijolo(-L + 0.05, 0.05, -w + 0.05, L - 0.05, 0.16, w - 0.05, chao)
        for ponta in (-1, 1):
            if ponta in aberto: continue
            u = ponta * (L - 0.06)
            k.tijolo(min(u, u - ponta * 0.05), 0.12, -w + 0.1, max(u, u - ponta * 0.05), h - 0.08, w - 0.1, cor)
            for v in (-0.75, -0.3, 0.3, 0.75): b.d.tube((u + ponta * 0.03, 0.2, v), (u + ponta * 0.03, h - 0.2, v), 0.025, None, 5, 'SteelGrayLight')
        for ponta in aberto:
            for s in (-1, 1):
                with b.frame(ponta * L, 0, s * (w - 0.04), 0, 0, 0):
                    with b.frame(0, 0, 0, (-s if ponta > 0 else s) * 18):
                        b.k.tijolo(min(0, ponta * 1.1), 0.14, -0.03, max(0, ponta * 1.1), h - 0.1, 0.03, cor)
                        for v in (0.35, 0.8): b.d.tube((ponta * v, 0.2, s * 0.05), (ponta * v, h - 0.2, s * 0.05), 0.022, None, 5, 'SteelGrayLight')
        if nome:
            for s in (-1, 1): escrita(b, nome, 0, 1.5, s * (w + 0.012), 0 if s > 0 else 180, 0.55, 'PlasterWhite')
        if not solido: return
        if not aberto: return b.solido(-L, 0, -w, L, h, w)
        b.solido(-L, 0, -w, L, 0.16, w)
        b.solido(-L, h - 0.1, -w, L, h, w)
        for s in (-1, 1): b.solido(-L, 0, min(s * w, s * (w - 0.12)), L, h, max(s * w, s * (w - 0.12)))
        for ponta in (-1, 1):
            if ponta not in aberto: b.solido(min(ponta * L, ponta * (L - 0.12)), 0, -w, max(ponta * L, ponta * (L - 0.12)), h, w)


def conteiner_peca(cor, nome):
    def faz(b): conteiner(b, 0, 0, 0, 0, cor, 6.1, solido=False, nome=nome)
    return faz


for nome_, cor_, texto_ in (('conteiner_azul', 'RoofBlue', 'MARE ALTA'), ('conteiner_ocre', 'PlasterOchre', 'COCO BOM'), ('conteiner_verde', 'PaintGreen', 'BOA CARGA')): peca(nome_, 6.12, 2.44, 2.62, familia='cidade')(conteiner_peca(cor_, texto_))



def conteiner_vazio(b): conteiner(b, -0.55, 0, 0, 0, 'HullRed', 5.6, aberto=(1,), solido=False, nome='ROTA AZUL')


peca('conteiner_vazio', 6.8, 2.9, 2.62, familia='cidade', solido=((-3.35, 0, -1.22, 2.25, 0.16, 1.22), (-3.35, 2.5, -1.22, 2.25, 2.6, 1.22), (-3.35, 0, -1.22, 2.25, 2.6, -1.1), (-3.35, 0, 1.1, 2.25, 2.6, 1.22), (-3.35, 0, -1.22, -3.23, 2.6, 1.22)))(conteiner_vazio)


def mastro_carga(b, x, y, lancas):
    k = b.k
    for z in (-3.0, 3.0):
        k.tube((x, y, z), (x, y + 12.2, z * 0.86), 0.36, 0.24, 10, 'MechaYellow')
        k.tube((x, y, z), (x, y + 0.5, z), 0.56, 0.5, 10, 'SteelGrayDark')
        b.casco([(x + u, v, w + s) for u in (-0.33, 0.33) for s in (-0.33, 0.33) for v, w in ((y, z), (y + 12, z * 0.86))])
        for v in (3, 6, 9): k.tube((x, y + v, z * (1 - 0.14 * v / 12.2)), (x, y + v + 0.16, z * (1 - 0.14 * v / 12.2)), 0.42, None, 10, 'SteelGrayDark')
        b.d.tube((x, y + 12.2, z * 0.86), (x, y + 12.7, z * 0.86), 0.12, 0.05, 6, 'SteelGrayDark')
    k.tijolo(x - 0.3, y + 11.1, -3.3, x + 0.3, y + 11.7, 3.3, 'MechaYellow')
    k.tijolo(x - 0.22, y + 6.6, -2.8, x + 0.22, y + 7.0, 2.8, 'MechaYellow')
    for s in (-1, 1): k.tube((x, y + 7.0, s * 2.6), (x, y + 11.1, 0), 0.09, None, 6, 'MechaYellow')
    k.tijolo(x - 0.6, y + 11.7, -1.1, x + 0.6, y + 11.85, 1.1, 'SteelGrayDark')
    for z, ponta, cor in lancas:
        pe, p = Vector((x + math.copysign(0.4, ponta[0] - x), y + 1.5, z)), Vector(ponta)
        k.tube(pe, pe.lerp(p, 0.5), 0.13, 0.19, 8, 'MechaYellow')
        k.tube(pe.lerp(p, 0.5), p, 0.19, 0.11, 8, 'MechaYellow')
        k.tijolo(pe.x - 0.25, pe.y - 0.35, pe.z - 0.22, pe.x + 0.25, pe.y + 0.15, pe.z + 0.22, 'SteelGrayDark')
        if p.y > y + 4:
            topo = Vector((x, y + 11.4, z * 0.87))
            for s in (-0.12, 0.12): b.d.tube(topo + Vector((0, 0, s)), p + Vector((0, 0, s)), 0.03, None, 5, 'MetalDark')
            fim = cor
            b.d.tube(p, (p.x, fim, p.z), 0.028, None, 5, 'MetalDark')
            b.k.tijolo(p.x - 0.14, fim - 0.55, p.z - 0.1, p.x + 0.14, fim, p.z + 0.1, 'Hazard')
            b.d.path([(p.x, fim - 0.55, p.z), (p.x, fim - 0.8, p.z), (p.x + 0.14, fim - 0.95, p.z), (p.x + 0.2, fim - 0.78, p.z)], 0.04, 6, 'MetalDark')


def guincho_conves(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.k
        k.tijolo(-1.1, 0, -0.75, 1.1, 0.16, 0.75, 'SteelGrayDark', 'b')
        for s in (-1, 1):
            k.tijolo(s * 0.82 - 0.09, 0.16, -0.5, s * 0.82 + 0.09, 0.95, 0.5, 'PaintGreen', 'b')
            k.tube((s * 0.91, 0.68, 0), (s * 1.3, 0.68, 0), 0.24, 0.17, 10, 'SteelGrayLight')
        k.tube((-0.73, 0.68, 0), (0.73, 0.68, 0), 0.34, None, 12, 'MetalDark')
        for s in (-0.7, 0.62): k.tube((s, 0.68, 0), (s + 0.08, 0.68, 0), 0.52, None, 12, 'PaintGreen')
        k.tijolo(-0.35, 0.16, 0.5, 0.35, 0.6, 0.95, 'PaintGreen', 'b')
        b.solido(-1.2, 0, -0.75, 1.2, 1.15, 0.9)


def cabeco(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-0.6, 0, -0.24, 0.6, 0.08, 0.24, 'SteelGrayDark', 'b')
        for s in (-0.36, 0.36):
            b.k.tube((s, 0.08, 0), (s, 0.55, 0), 0.15, None, 10, 'SteelGrayDark')
            b.k.tube((s, 0.55, 0), (s, 0.64, 0), 0.2, None, 10, 'SteelGrayDark')
        b.solido(-0.55, 0, -0.2, 0.55, 0.64, 0.2)


def rolo_cabo(b, x, y, z, r=0.5, cor='Rope'):
    for i in range(3):
        n = 14
        pts = [(x + math.cos(math.tau * j / n) * (r - i * 0.02), y + 0.05 + i * 0.09, z + math.sin(math.tau * j / n) * (r - i * 0.02)) for j in range(n + 1)]
        b.d.path(pts, 0.05, 5, cor, (False, False), True)


def ancora(b, p, lado, yaw):
    with b.frame(p[0], p[1], p[2], yaw):
        k = b.k
        k.tube((0, 0.2, 0.16), (0, -1.5, 0.22), 0.1, 0.12, 8, 'MetalDark')
        k.tijolo(-0.55, -1.75, 0.08, 0.55, -1.42, 0.4, 'MetalDark')
        for s in (-1, 1): k.hull([(s * 0.35, -1.7, 0.1), (s * 0.35, -1.7, 0.38), (s * 0.75, -1.7, 0.14), (s * 0.75, -1.7, 0.34), (s * 0.62, -0.55, 0.3), (s * 0.7, -0.55, 0.26)], 'MetalDark')
        k.tube((0, 0.42, -0.1), (0, 0.42, 0.14), 0.42, 0.36, 12, 'SteelGrayDark')
        k.tube((0, 0.42, 0.13), (0, 0.42, 0.15), 0.25, None, 12, 'DeepBlack')


def molinete(b, x, y, z):
    with b.frame(x, y, z, 90):
        k = b.k
        k.tijolo(-1.9, 0, -0.7, 1.9, 0.14, 0.8, 'SteelGrayDark', 'b')
        for s in (-1, 1):
            k.tube((s * 0.55, 0.85, 0), (s * 1.0, 0.85, 0), 0.58, None, 12, 'MetalDark')
            for q in (0.5, 1.0): k.tube((s * q, 0.85, 0), (s * (q + 0.09), 0.85, 0), 0.72, None, 12, 'PaintGreen')
            k.tijolo(s * 1.32 - 0.12, 0.14, -0.45, s * 1.32 + 0.12, 1.2, 0.45, 'PaintGreen', 'b')
            k.tube((s * 1.44, 0.85, 0), (s * 1.95, 0.85, 0), 0.34, 0.26, 12, 'SteelGrayLight')
        k.tijolo(-0.4, 0.14, -0.55, 0.4, 1.35, 0.55, 'PaintGreen', 'b')
        b.solido(-2.0, 0, -0.75, 2.0, 1.5, 0.8)


def corrente_ferro(b, a, c, folga=0.05, passo=0.24):
    a, c, r = Vector(a), Vector(c), 0.032
    n = max(2, round((c - a).length / passo))
    pts = [a.lerp(c, i / n) - Vector((0, folga * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
    for i, (p, q) in enumerate(zip(pts, pts[1:])):
        d = (q - p).normalized()
        lado = Vector((0, 1, 0)).cross(d).normalized()
        u = lado if i % 2 else d.cross(lado).normalized()
        m, reta, volta = (p + q) / 2, (q - p).length / 2 + r - 0.075, 0.075
        elo = [m + d * (s * reta + s * math.sin(g) * volta) + u * (s * math.cos(g) * volta) for s in (1, -1) for g in (0, math.pi / 4, math.pi / 2, math.pi * 3 / 4, math.pi)]
        for e, f in zip(elo, elo[1:] + elo[:1]): b.d.tube(e, f, r, None, 6, 'MetalDark', (True, True), True)


def suspiro(b, x, y, z, yaw=0, h=1.9, r=0.26, cor='Airliner'):
    with b.frame(x, y, z, yaw):
        b.k.tube((0, 0, 0), (0, 0.12, 0), r * 1.35, None, 10, 'SteelGrayDark')
        pts = [Vector(q) for q in ((0, 0.1, 0), (0, h - 0.5, 0), (0, h - 0.18, 0.06), (0, h + 0.05, 0.28), (0, h + 0.1, 0.55))]
        b.k.path(pts, [r, r, r * 1.08, r * 1.35, r * 1.75], 12, cor, (False, False), True)
        eixo = (pts[4] - pts[3]).normalized()
        alto = Vector((1, 0, 0)).cross(eixo).normalized()
        roda = lambda c, raio: [c + (Vector((1, 0, 0)) * math.cos(math.tau * i / 24) + alto * math.sin(math.tau * i / 24)) * raio for i in range(24)]
        fora_, boca, fundo = roda(pts[4], r * 1.8), roda(pts[4] + eixo * 0.012, r * 1.62), roda(pts[4] - eixo * 0.24, r * 1.12)
        for i in range(24):
            j = (i + 1) % 24
            vira(b.k, (fora_[i], fora_[j], boca[j], boca[i]), cor, eixo)
            vira(b.k, (boca[i], boca[j], fundo[j], fundo[i]), 'HullRed', pts[4] - (boca[i] + boca[j]) / 2)
        vira(b.k, fundo, 'HullRed', eixo)
        b.solido(-r, 0, -r, r, h, r)


def exterior(o, c, h):
    b, d = bloco('casco'), bloco('conves')
    p = Pele(h, c)
    h.desenha(b)
    h.tabuado(d, -29, -24, 6.4, 8.2)
    h.tabuado(d, -40.4, -34.5, 9.4, 0.0)
    h.tabuado(d, -34.5, -32, 9.4, 5.7)
    h.tabuado(d, -32, -29, 9.4, 6.5)
    h.tabuado(d, 33, 38.5, 6.4, 6.3)
    h.tabuado(d, 38.5, 41.7, 6.4, 0.0)
    for lado in (1, -1):
        for y0, y1 in ((6.4, 7.9), (7.9, 9.4)): vira(b.k, [(-28.985, y0, lado * 5.7), (-28.985, y0, lado * (h.planta(-29, y0) - 0.1)), (-28.985, y1, lado * (h.planta(-29, y1) - 0.1)), (-28.985, y1, lado * 5.7)], 'Airliner', (1, 0, 0))
        b.solido(-29.3, 6.4, min(lado * 5.7, lado * 8.5), -29.0, 9.4, max(lado * 5.7, lado * 8.5))
    pele(b, c, h, p)
    rasgao(b)
    ponte_de_acesso(o)
    aparelho(d, h)
    mastros(d)
    destrocos(b, o)
    luzes_de_festa(d)


emendas = (-23.2, -16.2, -9.4, -2.6, 2.6, 8.6, 13.6, 23.0, 28.0, 32.4)


def pele(b, c, h, p):
    noite = bloco('navio_noite')
    p.cinta(b, 4.86, 0.2, 0.1)
    p.cinta(b, 6.2, 0.16, 0.06, 'Airliner')
    p.cinta(b, 0.3, 0.1, 0.03, 'Airliner')
    for y in (4.66, 5.22, 1.7): p.rebites(b, y, 0.95, 0.055)
    for x in emendas: p.emenda(b, x, 0.45, 6.15)
    p.chapas(b, (-24, *emendas, 33), 0.5, 4.6)
    p.limo(b, -3.0, 2.0, 0.9, 'Rust', 7, 0.012)
    p.limo(b, -3.0, 1.45, 0.75, 'MossRock', 3, 0.024)
    p.limo(b, -3.0, 0.95, 0.4, 'KelpDark', 5, 0.036, 1.2)
    p.cracas(b, -2.6, -0.5, 34)
    rng = random.Random(12)
    for i in range(12):
        x, lado = rng.uniform(-34, 31), rng.choice((-1, 1))
        p.ferrugem(b, x, 4.84, rng.uniform(0.7, 1.7), rng.uniform(1.4, 3.2), lado, i)
    for lado in (-1, 1):
        for i, x in enumerate((-21.2, -13.0, -6.2, 5.6, 11.2, 18.6, 25.4, 30.6)):
            z = lado * (h.boca + 0.012)
            vira(b.d, [(x - 0.3, 6.42, z), (x + 0.3, 6.42, z), (x + 0.3, 6.6, z), (x - 0.3, 6.6, z)], 'DeepBlack', (0, 0, lado))
            p.ferrugem(b, x, 6.18, 0.8 + 0.3 * (i % 3), 0.95, lado, 40 + i)
            p.ferrugem(b, x + 0.1, 4.83, 0.9 + 0.3 * (i % 2), 2.2 + 0.7 * (i % 3), lado, 60 + i)
        for i, x in enumerate((14.9, 16.9, 19.4, 21.8, 24.2, 26.2, 28.8, 31.2, 1, 7, 12.4, -4.6, -11)):
            if (i + lado) % 3 == 0: continue
            p.ferrugem(b, x, 3.86, 0.75, 1.0 + 0.6 * (i % 4), lado, 80 + i, 0.03)
        p.ferrugem(b, -36.9, 4.85, 1.7, 4.2, lado, 121 + lado, 0.06)
        p.risco(b, -31.5, -23.6, 1.0, 1.5, 0.09, lado, 'SteelGrayLight', 0.035)
        for x, y in ((-26.4, 3.2), (-29.6, 3.5), (-32.8, 3.8), (35.4, 3.6), (38.0, 3.7), (-31.0, 7.9), (-33.4, 8.1), (-35.8, 8.3)):
            z = h.planta(x, y)
            g = Vector((h.planta(x + 0.1, y) - h.planta(x - 0.1, y), h.planta(x, y + 0.1) - h.planta(x, y - 0.1), 0))
            if not (lado > 0 and x < -24 and y < 4): vigia_solta(b, (x, y, lado * z), (-g.x / 0.2, -g.y / 0.2, lado), aceso=True, noite=noite)
        p.nome(b, 'DONA MARESIA', -34.2, 6.9, lado, 0.95, 'ClothNavy')
        x, y = -37.0, 6.0
        q = [Vector((x + s, y, lado * h.planta(x + s, y))) for s in (-0.1, 0.1)]
        ancora(b, (x, y - 0.4, lado * (h.planta(x, y - 1.0) + 0.02)), lado, math.degrees(math.atan2(-(q[1].z - q[0].z), q[1].x - q[0].x)) + (180 if lado < 0 else 0))
    for x0, x1, y0, y1, alto in ((-24.0, -4.0, 0.9, 1.35, 0.16), (-23.9, -9.5, 2.1, 1.95, 0.1), (-16.5, 5.0, 0.75, 1.1, 0.12), (-17.2, -8.0, 2.6, 2.45, 0.07), (-13.0, 1.0, 3.2, 2.9, 0.06), (-6.0, 9.0, 1.45, 1.2, 0.08)):
        p.risco(b, x0, x1, y0, y1, alto * 1.1, 1, 'MangeDeep', 0.028)
        p.risco(b, x0 + 0.3, x1 - 0.5, y0 + 0.01, y1 + 0.01, alto * 0.7, 1, 'SteelGrayLight', 0.036)
    for x, y, w, alto, dobra, gira in ((-15.6, 3.0, 1.9, 1.7, 88, 84), (-24.4, 3.6, 2.2, 1.6, 70, -96), (-27.4, 4.7, 1.7, 1.9, 62, 16), (-12.0, 1.9, 1.3, 1.5, 105, 97), (-30.8, 2.6, 1.8, 1.4, 75, -78)):
        z = h.pele(x, y, 1)
        placa_solta(b, (x, y, z), w, alto, dobra, gira, 1)
        co, se = math.cos(math.radians(gira)), math.sin(math.radians(gira))
        gira_ = lambda a, e: (x + a * co - e * se, y + a * se + e * co)
        pts = [gira_(a * w * 0.44, e * alto * 0.7 - 0.05) for a, e in ((-1, 0), (1, 0), (0.9, -0.9), (0.2, -1), (-0.95, -0.85))]
        vira(b.d, [(p_, q_, h.pele(p_, q_, 1) + 0.045) for p_, q_ in pts], 'DeepBlack', (0, 0, 1))
    nome_popa(b, h)


def nome_popa(b, h):
    for texto, y, alto in (('DONA MARESIA', 5.75, 0.62), ('PORTO COQUEIRO', 4.2, 0.36)):
        w = sum(medida_texto(q, alto) + alto * 0.12 if q != ' ' else alto * 0.5 for q in texto)
        u = -w / 2
        for q in texto:
            g = medida_texto(q, alto) if q != ' ' else alto * 0.38
            v = -u - g / 2
            u += g + alto * 0.12
            if q == ' ': continue
            ang = v / 7.6
            leva = lambda s, t, ang=ang, y=y: (lambda c: (Vector((33, y + t, 0)) + c * 20, -c))(Vector((math.cos(ang - s / 7.6), 0, -math.sin(ang - s / 7.6))))
            pinta_letra(b, q, alto, 'Airliner' if y < 4.8 else 'ClothNavy', leva)


def rasgao(b):
    k = b.k
    z = 8.97
    for pts in (((-22.42, 4.32), (-22.42, 2.2), (-21.9, 2.9), (-21.5, 3.7), (-20.7, 4.32)), ((-17.58, 4.32), (-19.4, 4.32), (-18.7, 3.85), (-18.35, 3.0), (-17.58, 2.55)), ((-20.7, 4.32), (-20.3, 3.95), (-19.9, 4.15), (-19.4, 4.32)), ((-22.42, 0.1), (-22.42, 1.15), (-22.05, 0.55), (-21.75, 0.1)), ((-17.58, 0.1), (-17.95, 0.1), (-17.8, 0.7), (-17.58, 1.0))):
        placa_rasgada(k, [(x, y, z) for x, y in pts], (0, 0, 1), 0.06, 'AquaDeep', 'Rust')
        placa_rasgada(k, [(x, y, 8.53) for x, y in pts], (0, 0, -1), 0.06, 'MetalPlate', 'Rust')
    for (a, e, ponta) in (((-22.42, 2.2), (-22.42, 1.15), (-22.9, 1.5, 9.9)), ((-21.9, 2.9), (-22.42, 2.2), (-22.6, 2.5, 9.8)), ((-20.7, 4.32), (-21.5, 3.7), (-21.3, 4.6, 9.9)), ((-18.7, 3.85), (-19.4, 4.32), (-19.1, 4.8, 9.75)), ((-18.35, 3.0), (-18.7, 3.85), (-17.9, 3.7, 9.8)), ((-17.58, 1.0), (-17.58, 2.55), (-17.0, 1.7, 9.7))):
        a, e, q = Vector((*a, z)), Vector((*e, z)), Vector(ponta)
        for s, cor in ((1, 'Rust'), (-1, 'AquaDeep')):
            n = (e - a).cross(q - a).normalized() * s
            vira(k, [v + n * 0.02 for v in (a, e, q)], cor if n.z > 0 else 'Rust', n)
            if s > 0:
                for g, h in ((a, e), (e, q), (q, a)): vira(k, [g + n * 0.02, h + n * 0.02, h - n * 0.02, g - n * 0.02], 'Rust', (g + h) / 2 - (a + e + q) / 3)
        b.d.tube(a.lerp(e, 0.5), a.lerp(e, 0.5).lerp(q, 0.75), 0.05, 0.03, 5, 'Rust')
    for x, y in ((-22.1, 4.0), (-17.9, 3.9)): b.d.tube((x, y, 8.8), (x + 0.6 * (1 if x < -20 else -1), y - 0.5, 9.2), 0.07, 0.04, 6, 'Rust')


def ponte_de_acesso(o):
    b = bloco('acesso')
    beira = lambda x: 13.1 + 0.1763 * x
    pol = [(-22.2, 8.45), (-17.8, 8.45), (-17.4, beira(-17.4) + 1.0), (-22.6, beira(-22.6) + 1.0)]
    for y, cor, n in ((0.15, 'MetalPlateDark', 1), (0.02, 'SteelGrayDark', -1)): vira(b.k, [(x, y, z) for x, z in pol], cor, (0, n, 0))
    for p, q in zip(pol, pol[1:] + pol[:1]): vira(b.k, [(p[0], 0.02, p[1]), (q[0], 0.02, q[1]), (q[0], 0.15, q[1]), (p[0], 0.15, p[1])], 'Rust', ((p[0] + q[0]) / 2 + 20, 0, (p[1] + q[1]) / 2 - 9.6))
    b.casco([(x, y, z) for x, z in pol for y in (-0.05, 0.15)])
    pol = [(0.5, 8.8), (3.5, 8.8), (3.42, 14.66), (0.3, 14.11)]
    for i in range(12):
        t0, t1 = i / 12, (i + 1) / 12
        f = [(p[0] + (q[0] - p[0]) * t, 6.43, p[1] + (q[1] - p[1]) * t) for p, q, t in ((pol[0], pol[3], t0), (pol[1], pol[2], t0), (pol[1], pol[2], t1), (pol[0], pol[3], t1))]
        vira(b.k, f, ('PlankLight', 'WoodLight', 'DeadWood')[i % 3], (0, 1, 0))
    vira(b.k, [(x, 6.2, z) for x, z in pol], 'SteelGrayDark', (0, -1, 0))
    for p, q in zip(pol, pol[1:] + pol[:1]): vira(b.k, [(p[0], 6.2, p[1]), (q[0], 6.2, q[1]), (q[0], 6.4, q[1]), (p[0], 6.4, p[1])], 'MechaYellow', ((p[0] + q[0]) / 2 - 2, 0, (p[1] + q[1]) / 2 - 11.6))
    b.casco([(x, y, z) for x, z in pol for y in (6.15, 6.41)])
    guardas(b, [[Vector((0.6, 6.4, 8.95)), Vector((0.46, 6.4, 13.6))], [Vector((3.4, 6.4, 8.95)), Vector((3.36, 6.4, 14.1))]], 'amarelo')
    conteiner(b, 21.3, 6.36, 12.9, 90, 'HullRed', 9.1, aberto=(-1, 1), nome='ROTA AZUL')
    with b.frame(21.3, 0, 12.9, 90):
        for u in (-4.48, 4.48): b.k.tijolo(u - 0.1, 6.38, -1.05, u + 0.1, 6.55, 1.05, 'Hazard', 'b')
    with b.frame(25.0, 0.1, beira(25.0) + 0.3, -10):
        conteiner(b, 4.55, 0, 1.65, 0, 'PaintGreen', 6.1, nome='BOA CARGA')
        for i, cor in enumerate(('RoofBlue', 'PlasterOchre')): conteiner(b, -1.65, i * 2.62, 1.65, 0, cor, 6.1, nome=('MARE ALTA', 'COCO BOM')[i])
    for lado in (-1, 1):
        for x in (16.4, 21.0):
            for y in (-1.9,): b.d.tube((x, y + 0.6, lado * 9.0), (x, y + 0.6, lado * 9.08), 0.0 + 0.14, None, 8, 'SteelGrayDark')
        for x in (16.0, 21.4):
            b.k.tube((x, -2.7, lado * 11.55), (x, -0.4, lado * 11.55), 0.1, None, 8, 'Hazard')
            cabo(b, (x, -0.5, lado * 11.55), (x + (0.2 if x < 18 else -0.2), 0.9, lado * 9.03), 0.15, 0.03)


def aparelho(b, h):
    mastro_carga(b, -12.4, 6.4, [(-2.6, (-20.6, 15.2, -4.4), 11.2), (2.6, (-19.6, 14.6, 5.6), 9.4), (2.6, (-4.6, 15.6, 2.0), 3.4), (-2.6, (-4.4, 15.0, -5.4), 9.8)])
    for x, z, y in ((-12.4, 0.95, 0), (-12.4, -0.95, 0)): guincho_conves(b, x, 6.4, z * 0 + (6.0 if z > 0 else -6.0), 0 if z > 0 else 180)
    molinete(b, -35.4, 9.4, 0)
    for s in (-1, 1):
        corrente_ferro(b, (-35.92, 10.2, s * 0.78), (-38.02, 9.62, s * 1.3))
        b.k.tube((-38.1, 9.36, s * 1.32), (-37.98, 9.62, s * 1.29), 0.24, 0.2, 14, 'SteelGrayDark', (True, False))
        b.k.tube((-37.98, 9.61, s * 1.29), (-37.976, 9.62, s * 1.289), 0.2, None, 14, 'DeepBlack')
        cabeco(b, -31.6, 9.4, s * 6.2, 90 + s * 14)
        cabeco(b, 38.6, 6.4, s * 5.4, 90 - s * 40)
        cabeco(b, -26.6, 6.4, s * 7.7, 0)
        cabeco(b, 30.6, 6.4, s * 8.3, 0) if s < 0 else None
        suspiro(b, -22.9, 6.4, s * 6.4, -90, 2.0)
        suspiro(b, -4.0, 6.4, s * 8.2, -90, 1.8)
        suspiro(b, 22.8, 11.2, s * 8.3, -90, 1.9)
    rolo_cabo(b, -32.9, 9.4, -3.6)
    rolo_cabo(b, 36.6, 6.4, -3.0, 0.6)
    b.d.tube((-40.2, 9.4, 0), (-40.6, 13.4, 0), 0.07, 0.04, 6, 'Airliner')
    guincho_conves(b, 37.6, 6.4, 1.2, 90)
    b.k.tube((41.3, 6.4, 0), (42.6, 10.6, 0), 0.06, 0.04, 6, 'WoodLight')
    for x, caida in ((4.0, 0), (13.6, 'torta')): par_de_turcos(b, x, 11.2, 1, caida)
    for x, caida in ((4.0, 0), (13.6, 0)): par_de_turcos(b, x, 11.2, -1, caida)
    for x in (-2.9, 6.3, 12.6, 18.9, 25.6, 31.8):
        for s in (-1, 1):
            b.k.tube((x, 6.4, s * 8.55), (x, 10.9, s * 8.55), 0.1, None, 8, 'Airliner')
            b.k.tube((x, 10.55, s * 8.55), (x, 10.9, s * 8.55), 0.1, 0.24, 8, 'Airliner')
            b.solido(x - 0.1, 6.4, s * 8.55 - 0.1, x + 0.1, 10.9, s * 8.55 + 0.1)
    for s in (-1, 1):
        for x in (2.4, 4.68): b.k.tube((x, 13.2, s * 6.46), (x, 14.55, s * 8.5), 0.09, None, 6, 'Airliner')
    n = 9
    for y, s in ((18.4, 0),):
        b.k.tijolo(-1.9, 18.18, -6.9, 13.4, 18.46, 6.9, 'Airliner', topo='SteelGrayDark')
        for i in range(1, 6): b.d.tijolo(-1.8 + i * 2.53, 18.46, -6.8, -1.72 + i * 2.53, 18.49, 6.8, 'SteelGrayLight', 'b')
    for y in (10.92,): b.k.tijolo(-3.46, y, -9.05, -3.4, y + 0.26, 9.05, 'AquaDeep')
    for s in (-1, 1): b.k.tijolo(-3.46, 10.92, min(s * 9.0, s * 9.06), 33.05, 11.18, max(s * 9.0, s * 9.06), 'AquaDeep')
    b.k.tijolo(33.0, 10.92, -9.0, 33.06, 11.18, 9.0, 'AquaDeep')
    tanque(b, 24.6, 10.22, 0, 1.96, 3.96, 0.44, redondo=False)
    b.a.quad((22.62, 10.22, -3.98), (22.62, 10.22, 3.98), (26.58, 10.22, 3.98), (26.58, 10.22, -3.98), 'WaterShallow')
    for q in ((22.3, 26.9, -4.3, -4), (22.3, 26.9, 4, 4.3), (22.3, 22.6, -4, 4), (26.6, 26.9, -4, 4)): b.k.tijolo(q[0], 11.21, q[2], q[1], 11.27, q[3], 'LabTeal', 'b')


def mastros(b):
    k = b.k
    k.tube((5.4, 18.4, 0), (5.4, 23.2, 0), 0.3, 0.16, 10, 'Airliner')
    k.tijolo(4.6, 21.0, -1.9, 5.0, 21.16, 1.9, 'Airliner')
    for s in (-1, 1):
        k.tube((5.4, 21.1, s * 0.1), (4.8, 21.1, s * 1.8), 0.07, None, 6, 'Airliner')
        k.tube((3.4, 18.4, s * 1.9), (5.3, 22.0, s * 0.1), 0.09, 0.07, 6, 'Airliner')
        for x, z in ((-0.4, 5.9), (13.0, 5.9)): cabo(b, (5.4, 22.9, 0), (x, 18.46, s * z), 0.12, 0.025)
        cabo(b, (4.8, 21.1, s * 1.8), (-12.4, 18.5, s * 2.5), 0.7, 0.025)
    k.tijolo(4.7, 22.0, -0.5, 5.2, 22.12, 0.5, 'SteelGrayDark')
    with b.frame(4.9, 22.25, 0, 35):
        k.tijolo(-0.15, -0.13, -0.15, 0.15, 0.1, 0.15, 'SteelGrayDark')
        k.tijolo(-1.5, 0.1, -0.12, 1.5, 0.42, 0.12, 'Airliner')
    for x, z, a in ((2.0, 3.4, 2.6), (10.4, -3.8, 3.2), (11.4, 4.0, 2.2)): b.d.tube((x, 18.46, z), (x, 18.46 + a, z), 0.035, 0.012, 5, 'SteelGrayLight')
    with b.frame(9.4, 18.46, 1.6): k.tube((0, 0, 0), (0, 0.5, 0), 0.2, None, 8, 'SteelGrayDark'), k.blob((0, 0.85, 0), 0.5, 'Airliner', 2, smooth=True)
    k.tube((17.2, 14.82, 0), (17.2, 21.9, 0), 0.62, None, 16, 'SteelGrayDark', (False, False))
    k.tube((17.2, 21.9, 0), (17.2, 22.25, 0), 0.62, 0.95, 16, 'Soot', (False, True))
    k.tube((17.2, 22.25, 0), (17.2, 22.27, 0), 0.72, None, 16, 'DeepBlack')
    k.tube((17.2, 22.2, 0), (17.2, 24.4, 0), 0.05, 0.04, 8, 'SteelGrayLight')
    b.solido(16.75, 14.8, -0.45, 17.65, 22.2, 0.45)
    b.solido(16.58, 14.8, -0.24, 17.82, 22.2, 0.24)
    b.solido(16.96, 14.8, -0.62, 17.44, 22.2, 0.62)


def luzes_de_festa(b):
    pontos = [Vector(q) for q in ((-40.6, 13.3, 0), (-12.4, 18.35, 0), (5.4, 23.05, 0), (17.2, 24.35, 0), (33.0, 14.2, 0), (42.55, 10.5, 0))]
    b.k.tube((32.9, 11.2, 0), (32.9, 14.3, 0), 0.05, 0.035, 6, 'Airliner')
    for a, c in zip(pontos, pontos[1:]):
        folga = (c - a).length * 0.035
        cabo(b, a, c, folga, 0.018, 'MetalDark', 10)
        n = max(2, round((c - a).length / 1.25))
        for i in range(1, n):
            p = a.lerp(c, i / n) - Vector((0, folga * 4 * (i / n) * (1 - i / n) + 0.1, 0))
            b.g.tube(p + Vector((0, 0.09, 0)), p - Vector((0, 0.1, 0)), 0.05, 0.11, 5, 'LureGlow', (False, True))
            if hasattr_noite(b): bloco('navio_noite').gn.tube(p + Vector((0, 0.25, 0)), p - Vector((0, 0.25, 0)), 0.26, 0.26, 4, 'TorchGlow', (True, True), False)
    for x, z in ((-36.4, 8.2), (-36.4, -8.2)): luz(b, x, 8.6, z, 'PlasterCream', 11, 3.0)
    luz(b, 44.6, 7.4, 0, 'PlasterCream', 11, 3.0)
    for z in (-6.0, 6.0): luz(b, 17.2, 17.0, z, 'PlasterCream', 10, 2.6)
    luz(b, -12.4, 14.5, 0, 'LureGlow', 20, 3.4)
    luz(b, 2.0, 9.6, 14.0, 'LureGlow', 14, 2.6)
    b.k.tijolo(-12.6, 12.74, -0.2, -12.2, 13.02, 0.2, 'SteelGrayDark')
    b.g.tijolo(-12.55, 12.69, -0.15, -12.25, 12.74, 0.15, 'LureGlow')


def laje_quebrada(b, o, x, y, z, w, h, d, yaw, pitch, roll, seed):
    rng = random.Random(seed)
    pts = [(-w / 2, -d / 2 + rng.uniform(0, 0.3)), (w * rng.uniform(-0.2, 0.2), -d / 2 - 0.1), (w / 2, -d / 2 + rng.uniform(0, 0.3)), (w / 2 - rng.uniform(0, 0.25), d / 2), (-w / 2 + rng.uniform(0, 0.3), d / 2)]
    with b.frame(x, y, z, yaw, pitch, roll):
        vira(b.k, [(u, h, v) for u, v in pts], 'Concrete', (0, 1, 0))
        vira(b.k, [(u, 0, v) for u, v in pts], 'ConcreteDark', (0, -1, 0))
        for p, q in zip(pts, pts[1:] + pts[:1]): vira(b.k, [(p[0], 0, p[1]), (q[0], 0, q[1]), (q[0], h, q[1]), (p[0], h, p[1])], 'StoneDust', ((p[0] + q[0]) / 2, 0, (p[1] + q[1]) / 2))
        b.casco([(u, v, s) for u, s in pts for v in (0, h)])
        for i in range(4):
            u = -w * 0.38 + w * 0.25 * i
            fim = rng.uniform(0.3, 0.75)
            ponta = (u + rng.uniform(-0.2, 0.2), h * 0.5 + fim * rng.uniform(0.1, 0.6), -d / 2 - fim)
            b.k.path([(u, h * 0.5, -d / 2 + 0.25), (u + 0.03, h * 0.55, -d / 2 - fim * 0.5), ponta], 0.025, 6, 'Rust')
            o.ponta_livre(*(b.pilha[-1] @ Vector(ponta)))


def destrocos(b, o):
    rng = random.Random(31)
    borda = lambda x: 13.1 + 0.1763 * x
    for i, (x, dz, w, d, g, p, r, y) in enumerate(((-31.7, 0.6, 2.1, 1.7, 33, -16, 6, -0.05), (-29.0, 0.75, 2.4, 1.9, -8, -24, -5, 0.0), (-26.8, 0.9, 2.2, 1.8, 6, -19, 8, 0.0), (-24.9, 0.8, 1.8, 1.5, -14, -13, -9, 0.0), (-28.0, 2.5, 1.9, 1.5, 24, 9, 4, -0.02), (-30.4, 2.2, 1.6, 1.4, -18, 7, -6, -0.02), (-25.6, 2.5, 1.5, 1.3, 38, 6, 7, -0.02))): laje_quebrada(b, o, x, y, borda(x) + dz, w, 0.34, d, g - 10, p, r, i)
    for i in range(22):
        x = rng.uniform(-32.5, -23.4)
        r = rng.uniform(0.12, 0.42)
        b.k.rock(x, 0.1 + r * 0.2, borda(x) + rng.uniform(1.6, 5.0), r, rng.choice(('Concrete', 'ConcreteDark', 'StoneDust')), i + 3, r > 0.25)
    for i in range(9):
        x, a = -31.5 + i * 0.95, rng.uniform(-0.5, 0.5)
        p, w = Vector((x, 0.108, borda(x) + 1.5)), 0.07
        for _ in range(4):
            q = p + Vector((math.sin(a) * 1.0, 0, math.cos(a) * rng.uniform(0.7, 1.2)))
            vira(b.d, [p + Vector((-w, 0, 0)), p + Vector((w, 0, 0)), q + Vector((w * 0.6, 0, 0)), q + Vector((-w * 0.6, 0, 0))], 'SteelGrayDark', (0, 1, 0))
            p, w, a = q, w * 0.6, a + rng.uniform(-0.7, 0.7)
    cabo_solto = [(-26.6, 6.98, 7.75), (-26.7, 7.62, 8.6), (-26.4, 7.45, 9.05), (-25.9, 4.6, 9.2), (-25.2, 1.6, 9.6), (-24.4, 0.17, 10.6), (-23.6, 0.15, 11.6), (-23.9, 0.15, 12.5), (-24.7, 0.15, 12.4), (-24.8, 0.15, 11.7)]
    b.k.path(cabo_solto, 0.06, 6, 'Rope')
    for a in range(5): b.d.tube((-24.8, 0.17, 11.7), (-24.8 + math.sin(a * 1.2) * 0.22, 0.2 + 0.05 * a, 11.45 - 0.05 * (a % 2)), 0.014, 0.006, 4, 'Rope')
    b.k.path([(38.6, 7.0, 5.4), (38.9, 7.72, 6.95), (39.0, 7.0, 7.4), (39.1, 2.0, 7.7), (39.4, -2.6, 8.2)], 0.06, 6, 'Rope')



def trapo(k, rng, cor, s=0.27, n=4):
    g = [[Vector(((i / n - 0.5) * 2 * s * rng.uniform(0.75, 1.1), 0.004 if i in (0, n) or j in (0, n) else rng.uniform(0.03, 0.13), (j / n - 0.5) * 2 * s * rng.uniform(0.75, 1.1))) for j in range(n + 1)] for i in range(n + 1)]
    for i in range(n):
        for j in range(n): vira(k, (g[i][j], g[i + 1][j], g[i + 1][j + 1], g[i][j + 1]), cor, (0, 1, 0))


def carga_no_cais(o):
    borda = lambda x: 13.1 + 0.1763 * x
    for i, (nome, x, dz, g) in enumerate((('caixa_carga', -16.2, 1.6, 20), ('caixa_carga', -15.0, 2.2, -14), ('malas', -14.6, 3.6, 40), ('mala_aberta', -16.4, 3.5, 70), ('caixa_carga', -21.8, 3.0, 48), ('barril', -20.6, 4.2, 0), ('mala_aberta', -3.0, 2.4, 200), ('malas', -2.2, 3.8, 110), ('sacos_pilha', -18.4, 5.4, 25))): o.poe(nome, x, borda(x) + dz, g, 0.1, semente=i)

    def espalha():
        b, rng = bloco('carga_cais'), random.Random(77)
        for i in range(16):
            x = rng.uniform(-21, -13)
            with b.frame(x, 0.105, borda(x) + rng.uniform(1.6, 6.4), rng.uniform(0, 360)):
                if i % 3: trapo(b.m, rng, rng.choice(('ClothRed', 'PlasterCream', 'ClothBlue', 'PlasterMint', 'ClothYellow')))
                else: b.m.tijolo(-0.45, 0, -0.06, 0.45, 0.03, 0.06, 'PlankLight', 'b')
        with b.frame(-20.5, 0.0, borda(-20.5) + 9.6, 34):
            conteiner(b, 0, 0.12, 0, 0, 'PaintGreen', 6.1, 0, 0, solido=False, nome='COCO BOM')
            b.solido(-3.05, 0.1, -1.22, 3.05, 2.72, 1.22)
    o.depois.append(espalha)


chapadas = ('oficina', 'despensa', 'corredor', 'hall_b1', 'hall', 'refeitorio', 'hall_b2', 'corredor3', 'radio', 'hall3', 'enfermaria', 'paiol', 'cab_n0', 'cab_n1', 'cab_n2', 'cab_s0', 'cab_s1', 'cab_s2')
nobres = ('salao', 'capitao', 'luxo', 'ponte', 'hall4')


def antepara(c, s, nobre):
    d = bloco(s.bloco).d
    claro, trilho_ = ('WoodDark', 'WoodDark') if nobre else ('Airliner', 'SteelGrayLight')
    baixo = estilo(s.op['parede']).get('baixo', ('SteelGrayLight', 1.15))[0]
    tem_escada = any(s in (q['de'], q['para']) for q in c.escadas)
    for a, e, sai, cor in ((0.0, 0.13, 0.03, 'WoodDark' if nobre else 'SteelGrayDark'), (1.12, 1.19, 0.035, trilho_), (s.h - 0.12, s.h - 0.02, 0.05, trilho_)):
        if a == 0 and tem_escada: continue
        for x, z, yaw, u0, u1 in c.tira(s, s.y + a, s.y + e, sai):
            with d_quadro(bloco(s.bloco), x, z, yaw): d.tijolo(u0, s.y + a, 0, u1, s.y + e, sai, cor, 'tb' if a == 0 else 't')
    passo = 0.62 if nobre else 1.5
    for a, e, cor in ((0.13, 1.12, 'PlankDark' if nobre else baixo), (1.19, s.h - 0.12, claro)):
        if nobre and a > 1: continue
        for x, z, yaw, u0, u1 in c.tira(s, s.y + a, s.y + e, 0):
            n = max(1, round((u1 - u0) / passo))
            with d_quadro(bloco(s.bloco), x, z, yaw):
                for i in range(1, n):
                    u = u0 + (u1 - u0) * i / n
                    d.tijolo(u - 0.035, s.y + a, 0, u + 0.035, s.y + e, 0.014, cor, 'tbc')
                    if not nobre:
                        for v in (0.15, 0.85): d.pol([(u + g * 0.024, s.y + a + (e - a) * v + q * 0.024, 0.02) for g, q in ((-1, 0), (0, -1), (1, 0), (0, 1))], 'SteelGrayLight')


class d_quadro:
    def __init__(self, b, x, z, yaw): self.b, self.x, self.z, self.yaw = b, x, z, yaw

    def __enter__(self): return self.b.frame(self.x, 0, self.z, self.yaw)

    def __exit__(self, *_): self.b.pilha.pop()


def teto_de_navio(c, s, nobre):
    m = bloco(s.bloco).m
    x0, x1, z0, z1 = s.caixa
    y, longo = s.y + s.h, x1 - x0 >= z1 - z0
    a, e = (x0, x1) if longo else (z0, z1)
    p = (lambda u, v, t: (u, t, v)) if longo else (lambda u, v, t: (v, t, u))
    lado = z1 if longo else x0
    s_ = -1 if longo else 1
    if not nobre:
        for off, r, cor in ((0.2, 0.065, 'Airliner'), (0.4, 0.045, 'HullRed'), (0.54, 0.035, 'CopperWorn')): m.tube(p(a, lado + s_ * off, y - 0.17), p(e, lado + s_ * off, y - 0.17), r, None, 6, cor, (False, False), True)
        n = max(2, round((e - a) / 2.2))
        for i in range(1, n):
            u = a + (e - a) * i / n
            q, w = p(u - 0.03, lado + s_ * 0.1, y - 0.26), p(u + 0.03, lado + s_ * 0.62, y)
            m.tijolo(*(min(g, h) for g, h in zip(q, w)), *(max(g, h) for g, h in zip(q, w)), 'SteelGrayDark', 'c')
        outro = z0 if longo else x1
        q, w = p(a, outro - s_ * 0.12, y - 0.2), p(e, outro - s_ * 0.42, y - 0.14)
        m.tijolo(*(min(g, h) for g, h in zip(q, w)), *(max(g, h) for g, h in zip(q, w)), 'SteelGrayDark')
        q, w = p(a, outro - s_ * 0.16, y - 0.14), p(e, outro - s_ * 0.38, y - 0.09)
        m.tijolo(*(min(g, h) for g, h in zip(q, w)), *(max(g, h) for g, h in zip(q, w)), 'DeepBlack', 'b')
    n = max(2, round((e - a) / (2.4 if nobre else 1.6)))
    b0, b1 = (z0, z1) if longo else (x0, x1)
    for i in range(1, n):
        u = a + (e - a) * i / n
        q, w = p(u - 0.05, b0, y - 0.09), p(u + 0.05, b1, y)
        if c.em(*p(u, (b0 + b1) / 2, y + 0.05)) <= 0 or any(c.em(*p(u, b0 + (b1 - b0) * k / 8, y + 0.05)) <= 0 for k in range(1, 8)): continue
        m.tijolo(*(min(g, h) for g, h in zip(q, w)), *(max(g, h) for g, h in zip(q, w)), 'WoodDark' if nobre else 'Airliner', 'c')


def faixa_no_piso(s, cor='Hazard', recuo=0.42, w=0.07):
    x0, x1, z0, z1 = s.caixa
    d, y = bloco(s.bloco).d, s.y + 0.012
    x0, x1, z0, z1 = x0 + recuo, x1 - recuo, z0 + recuo, z1 - recuo
    for a, b_, e, f in ((x0, x1, z0, z0 + w), (x0, x1, z1 - w, z1), (x0, x0 + w, z0 + w, z1 - w), (x1 - w, x1, z0 + w, z1 - w)): d.quad((a, y, e), (a, y, f), (b_, y, f), (b_, y, e), cor)


def vao_estanque(b, w, hi, m):
    r, n = 0.32, 4
    for lado in (-1, 1):
        for s in (-1, 1):
            c = (s * (w / 2 - r), hi - r)
            arco = [(c[0] + s * math.sin(math.pi / 2 * i / n) * r, c[1] + math.cos(math.pi / 2 * i / n) * r) for i in range(n + 1)]
            pts = [(s * w / 2, hi)] + arco
            vira(b.k, [(u, v, lado * (m + 0.004)) for u, v in pts], 'SteelGrayDark', (0, 0, lado))
            if lado > 0:
                for p, q in zip(arco, arco[1:]): vira(b.k, [(*p, -m), (*q, -m), (*q, m), (*p, m)], 'SteelGrayDark', (c[0] - p[0], c[1] - p[1], 0))
        dentro = [(-w / 2, 0.0), (-w / 2, hi - r)] + [(-w / 2 + r - math.cos(math.pi / 2 * i / n) * r, hi - r + math.sin(math.pi / 2 * i / n) * r) for i in range(1, n)] + [(-w / 2 + r, hi)]
        dentro = dentro + [(-u, v) for u, v in dentro[::-1]]
        meio = Vector((0, hi * 0.45, 0))
        for p, q in zip(dentro, dentro[1:]):
            fora_ = [Vector((u * (1 + 0.2 / w) if abs(u) > 1e-3 else u, v + (0.1 if v > hi - r - 0.01 else 0.0), 0)) for u, v in (p, q)]
            f = [Vector((*p, lado * (m + 0.05))), Vector((*q, lado * (m + 0.05))), fora_[1] + Vector((0, 0, lado * (m + 0.05))), fora_[0] + Vector((0, 0, lado * (m + 0.05)))]
            vira(b.d, f, 'SteelGrayLight', (0, 0, lado))
            vira(b.d, [f[0], f[1], Vector((*q, lado * m)), Vector((*p, lado * m))], 'SteelGrayLight', meio - Vector(((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, 0)))
            g = [f[3], f[2], Vector((f[2].x, f[2].y, lado * m)), Vector((f[3].x, f[3].y, lado * m))]
            vira(b.d, g, 'SteelGrayLight', sum(g, Vector()) / 4 - meio - Vector((0, 0, lado * m)))


def reveste_salas(o, c):
    for nome in chapadas + nobres:
        s = c.salas[nome]
        antepara(c, s, nome in nobres)
        teto_de_navio(c, s, nome in nobres)
        if s.op['piso'].startswith('linoleo') and not nome.startswith('hall'): faixa_no_piso(s)
    for f in c.furadas:
        if f['tipo'] == 'vao' and f['w'] < 2.5 and f['para'] != 'fora':
            x, z, yaw = f['frente']
            base = f['lo']
            with c.b.frame(x, base, z, yaw): vao_estanque(c.b, f['w'], f['hi'] - base, f['t'] / 2)
