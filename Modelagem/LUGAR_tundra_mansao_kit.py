from OFICINA import *
from OFICINA_mapas import *
import OFICINA_acervo_tundra_estilo

pedraVila = dict(topo='CastleStoneLight', moldura='CastleStone', vao='CastleStoneLight', descasca=False)
estilos['villa'] = dict(estilos['nave'], base='CastleStoneLight', tons=('CastleStoneLight',), raros=('CastleStoneLight',), tinta=0.0, relevo=0.0, **pedraVila)
estilos['villa_reboco'] = dict(estilos['villa'], base='PlasterCream', tons=('PlasterCream',), raros=('PlasterCream',), vao='CastleStoneLight')
estilos['villa_base'] = dict(estilos['castelo'], base='CastleStone', tons=('CastleStone', 'StoneDust', 'StoneBlock'), raros=('CastleStone',), tinta=0.0, relevo=0.0, **pedraVila)
estilos['ardosia_villa'] = dict(estilos['ardosia'], base='RoofSlateDark', tons=('RoofSlateDark', 'RoofSlate'), raros=('RoofSlateDark',), topo='RoofSlateDark', moldura='RoofSlateDark', cume='RoofSlateDark', tinta=0.12, relevo=0.12)
lambriEscuro = dict(estilos['reboco_creme'], base='WoodDark', tons=('WoodDark',), raros=('WoodDark',), vao='WoodDark', moldura='WoodDark', topo='WoodDark', descasca=False, relevo=0.0, tinta=0.0)
estilos['casa_lambri'] = lambriEscuro
for nome_, cor_, meia_ in (('creme', 'PlasterCream', 1.15), ('vinho', 'Velvet', 1.15), ('verde', 'PaintGreen', 1.35), ('ocre', 'PlasterOchre', 1.15), ('azul', 'ClothNavy', 1.15), ('branco', 'PlasterWhite', 0)):
    estilos['casa_' + nome_] = dict(lambriEscuro, base=cor_, tons=(cor_,), raros=(cor_,), vao='WoodDark')
    if meia_: estilos['casa_' + nome_]['meia'] = (meia_, 'casa_lambri')
estilos['casa_azulejo'] = dict(estilos['casa_branco'], meia=(1.5, 'azulejo'))
for nome_, cor_, flor_ in (('creme', 'PlasterCream', 'PlasterOchre'), ('vinho', 'BossReserved04', 'Blood'), ('verde', 'PineDark', 'PineMid'), ('ocre', 'PlasterOchre', 'PlasterCream'), ('azul', 'SlateDark', 'SteelGrayDark')): estilos['casa_' + nome_] = dict(estilos['vinho'], base=cor_, tons=(cor_,), flor=flor_)
estilos['casa_hall'] = dict(estilos['vinho'], baixo=('RoofShingleDark', 2.5))
pisos['casa_xadrez'] = dict(lado=(1.0, 1.0), xadrez=('Marble', 'SlateDark'), falta=0.0)
pisos['casa_parque'] = dict(lado=(1.8, 0.22), tons=('WoodDark', 'PlankDark', 'WoodDark', 'RoofShingleDark'), chance=1.0)
pisos['casa_cozinha'] = dict(lado=(0.6, 0.6), xadrez=('Marble', 'TimberRedDark'), falta=0.0)
cor_piso.update(casa_xadrez='Marble', casa_parque='WoodDark', casa_cozinha='Marble')
borda_piso.update(casa_xadrez='SlateDark', casa_parque='PlankDark', casa_cozinha='SlateDark')


def suave(t): return t * t * (3 - 2 * t)


def ondas(u, semente): return 0.5 + 0.26 * math.sin(u * 1.31 + semente) + 0.17 * math.sin(u * 2.93 + semente * 2.1) + 0.07 * math.sin(u * 6.1 + semente * 0.7)


def malha(k, linhas, cor, fecha=False):
    for a, c in zip(linhas, linhas[1:] + (linhas[:1] if fecha else [])):
        for i in range(len(a) - 1): k.quad(a[i], a[i + 1], c[i + 1], c[i], cor(a[i], c[i + 1]) if callable(cor) else cor)


def tomNeve(p, q): return 'Snow' if (int(p[0] * 0.7) + int(p[2] * 0.6)) % 5 else 'SnowMid'


def neveDuasAguas(b, x0, x1, z0, z1, y, h, beiral, base=0.12, esp=0.26, semente=1, recuo=0.0, nua=0.2):
    cx, meia = (x0 + x1) / 2, (x1 - x0) / 2
    sobe = h / meia
    n, m = max(4, round((z1 - z0) / 0.8)), 9
    linhas = []
    for i in range(n + 1):
        z = z0 + recuo + (z1 - z0 - 2 * recuo) * i / n
        bordaZ = suave(min(1.0, min(i, n - i) / 1.0))
        linha = []
        for lado in (-1, 1):
            fim = (meia + beiral) * (1 - nua * ondas(z + lado * 7, semente + lado))
            for j in range(m + 1):
                f = 1 - j / m if lado < 0 else j / m
                if lado > 0 and j == 0: continue
                d = fim * f
                perto = min(1.0, (1 - f) * m / 2.0)
                grosso = esp * math.sqrt(perto) * (0.35 + 0.65 * bordaZ) * (0.85 + 0.3 * ondas(z * 0.6 + d, semente + 3))
                topo = y + h - sobe * math.sqrt(d * d + 0.09) + sobe * 0.1
                linha.append((cx + lado * d, topo + base * bordaZ * min(1, perto + 0.0) + (base * 0.2) + grosso, z))
        linhas.append(linha)
    malha(b.k, [l[::-1] for l in linhas], tomNeve)
    for i, sinal in ((0, 1), (n, -1)):
        l = linhas[i]
        baixo = [(p[0], y + h - sobe * abs(p[0] - cx) - 0.12, p[2]) for p in l]
        for j in range(len(l) - 1):
            q = (l[j], l[j + 1], baixo[j + 1], baixo[j]) if sinal < 0 else (l[j + 1], l[j], baixo[j], baixo[j + 1])
            b.k.quad(*q[::-1], 'SnowShadow')
    for coluna, sinal in ((0, 1), (-1, -1)):
        l = [linha[coluna] for linha in linhas]
        baixo = [(p[0], y + h - sobe * abs(p[0] - cx) - 0.12, p[2]) for p in l]
        for j in range(n):
            q = (l[j], l[j + 1], baixo[j + 1], baixo[j]) if sinal < 0 else (l[j + 1], l[j], baixo[j], baixo[j + 1])
            b.k.quad(*q, 'SnowShadow')


def nevePiramide(b, x0, x1, z0, z1, y, h, beiral, esp=0.24, semente=1, nua=0.22, topo=0.93):
    cx, cz, ax, az = (x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2 + beiral, (z1 - z0) / 2 + beiral
    cantos_ = [(-1, 1), (1, 1), (1, -1), (-1, -1)]
    pts = []
    for (a, c), (d, e) in zip(cantos_, cantos_[1:] + cantos_[:1]): pts += [(a + (d - a) * t / 8, c + (e - c) * t / 8) for t in range(8)]
    n, m = len(pts), 7
    aneis = []
    for j in range(m + 1):
        anel = []
        for i in range(n + 1):
            u, v = pts[i % n]
            s0 = 0.02 + nua * ondas((i % n) * 0.55, semente) * 0.8
            s = s0 + (topo - s0) * j / m
            grosso = 0.05 + esp * math.sqrt(min(1.0, j / 1.6)) * (0.8 + 0.4 * ondas(i % n * 0.8 + j, semente + 2))
            anel.append((cx + u * ax * (1 - s), y - 0.1 + (h + 0.1) * s + grosso, cz + v * az * (1 - s)))
        aneis.append(anel)
    pe = [(p[0], y - 0.1 + (h + 0.1) * (1 - max(abs(p[0] - cx) / ax, abs(p[2] - cz) / az)) - 0.3, p[2]) for p in aneis[0]]
    malha(b.k, [pe] + aneis[:1], 'SnowShadow')
    malha(b.k, aneis, tomNeve)
    alto = (cx, max(p[1] for p in aneis[-1]) + 0.12, cz)
    for p, q in zip(aneis[-1], aneis[-1][1:]): b.k.tri(p, q, alto, 'Snow')


def neveBorda(b, a, c, y, larg=0.34, alto=0.13, semente=1):
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    d = c - a
    n = max(2, round(d.length / 0.7))
    lado = Vector((d.z, 0, -d.x)).normalized()
    perfil = [(math.cos(math.pi * i / 5), math.sin(math.pi * i / 5)) for i in range(6)]
    linhas = []
    for i in range(n + 1):
        t = i / n
        cresce = 0.35 if i in (0, n) else 0.75 + 0.5 * ondas(t * d.length, semente)
        linhas.append([tuple(a.lerp(c, t) + lado * (u * larg / 2 * (0.9 + 0.1 * cresce)) + Vector((0, -0.01 + v * alto * cresce, 0))) for u, v in perfil])
    malha(b.k, [l[::-1] for l in linhas], 'Snow')
    for p, q in zip(linhas, linhas[1:]): b.k.quad(p[-1], p[0], q[0], q[-1], 'SnowShadow')
    for l, s in ((linhas[0], -1), (linhas[-1], 1)): b.k.pol(l if s > 0 else l[::-1], 'SnowShadow')


def pingentes(b, a, c, y, n, semente=1):
    rng = random.Random(semente * 31)
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    for i in range(n):
        p = a.lerp(c, (i + rng.uniform(0.2, 0.8)) / n)
        L, r, g = rng.uniform(0.18, 0.7) * (1.2 if i % 4 == 0 else 0.7), rng.uniform(0.03, 0.055), rng.uniform(0, 1.5)
        roda = [(p.x + math.cos(g + math.tau * j / 4) * r, y + 0.04, p.z + math.sin(g + math.tau * j / 4) * r) for j in range(4)]
        ponta = (p.x, y - L, p.z)
        for q, s in zip(roda, roda[1:] + roda[:1]): b.d.tri(q, s, ponta, 'Ice' if i % 3 else 'GlacierIce')


def coluna(b, x, z, y0, y1, r=0.46, cor='Marble', n=14):
    k = b.k
    k.tijolo(x - r * 1.5, y0, z - r * 1.5, x + r * 1.5, y0 + 0.28, z + r * 1.5, 'CastleStoneLight', sem='b')
    perfil = [(r * 1.32, y0 + 0.28), (r * 1.36, y0 + 0.36), (r * 1.3, y0 + 0.44), (r * 1.08, y0 + 0.5), (r * 1.14, y0 + 0.58), (r, y0 + 0.66), (r * 0.98, (y0 + y1) / 2 - 0.6), (r * 0.86, y1 - 0.95), (r * 0.98, y1 - 0.9), (r * 0.98, y1 - 0.82), (r * 0.88, y1 - 0.78), (r * 0.92, y1 - 0.6), (r * 1.3, y1 - 0.34), (r * 1.36, y1 - 0.26)]
    aneis = [[(x + math.sin(math.tau * i / n) * q, y, z + math.cos(math.tau * i / n) * q) for i in range(n + 1)] for q, y in perfil]
    for j, (a, c) in enumerate(zip(aneis, aneis[1:])):
        for i in range(n): k.quad(a[i], a[i + 1], c[i + 1], c[i], 'AgedGold' if j == 8 else cor)
    k.tijolo(x - r * 1.45, y1 - 0.26, z - r * 1.45, x + r * 1.45, y1 + 0.01, z + r * 1.45, 'CastleStoneLight', sem='c')
    b.solido(x - r, y0, z - r, x + r, y1, z + r)


def ripaFina(k, a, c, larg, z0, z1, cor):
    a, c = Vector((*a, 0)), Vector((*c, 0))
    d = (c - a).normalized()
    n = Vector((-d.y, d.x, 0)) * larg / 2
    f = [a - n, c - n, c + n, a + n]
    p = [Vector((q.x, q.y, z1)) for q in f]
    t = [Vector((q.x, q.y, z0)) for q in f]
    k.quad(*p, cor)
    for i in range(4): k.quad(t[i], t[(i + 1) % 4], p[(i + 1) % 4], p[i], cor)


def frontao(b, x, y, z, meia, h, miolo):
    with b.frame(x, y, z):
        k = b.k
        sobe = h / meia
        ripaFina(k, (-meia + 0.35, 0.2), (meia - 0.35, 0.2), 0.36, 0.0, 0.12, 'WoodDark')
        alto = h * 0.62
        ripaFina(k, (-(h - alto) / sobe + 0.1, alto), ((h - alto) / sobe - 0.1, alto), 0.3, 0.0, 0.11, 'WoodDark')
        ripaFina(k, (0, alto), (0, h - 0.25), 0.3, 0.0, 0.1, 'WoodDark')
        for s in (-1, 1):
            ripaFina(k, (s * (meia - 0.2), 0.02), (s * 0.05, h - 0.3), 0.34, 0.0, 0.14, 'WoodDark')
            for u in (0.36, 0.68): ripaFina(k, (s * meia * u, 0.36), (s * meia * u, (1 - u) * h - 0.3), 0.22, 0.0, 0.08, 'WoodDark')
            ripaFina(k, (s * meia * 0.36, 0.42), (s * meia * 0.66, (1 - 0.68) * h * 0.8), 0.18, 0.0, 0.07, 'WoodDark')
        r, cy = (0.86, 0.36 + (alto - 0.36) / 2) if miolo else (0.72, 0.36 + (alto - 0.36) / 2)
        n = 20
        roda = lambda q, zz: [(math.cos(math.tau * i / n) * q, cy + math.sin(math.tau * i / n) * q, zz) for i in range(n + 1)]
        aneis = [roda(r + 0.24, 0.0), roda(r + 0.24, 0.12), roda(r + 0.16, 0.18), roda(r, 0.14), roda(r, 0.03)]
        for p, q in zip(aneis, aneis[1:]):
            for i in range(n): k.quad(p[i], p[i + 1], q[i + 1], q[i], 'CastleStoneLight' if not miolo else 'AgedGold')
        if miolo:
            k.pol(roda(r, 0.04)[:n], 'CastleBannerDark')
            escrita(b, 'B', 0, cy, 0.05, 0, 1.15, 'AgedGold')
        else:
            b.g.pol(roda(r, 0.04)[:n], 'TorchGlow')
            for g in (0, 90):
                a = math.radians(g)
                ripaFina(k, (-math.cos(a) * r, cy - math.sin(a) * r), (math.cos(a) * r, cy + math.sin(a) * r), 0.07, 0.04, 0.09, 'WoodDark')


def lucarna(b, x, y, z, yaw, sobe, pe=-0.27, w=1.7, h=1.55):
    m = w / 2
    fundo = lambda v: -(v - pe) / sobe
    with de_telhado(b), b.frame(x, y, z, yaw):
        k = b.k
        cume = h + 0.95
        k.quad((-m, pe, 0), (m, pe, 0), (m, h, 0), (-m, h, 0), 'PlasterCream')
        k.tri((-m, h, 0), (m, h, 0), (0, cume, 0), 'PlasterCream')
        for s in (-1, 1):
            q = [(s * m, pe, 0), (s * m, h, fundo(h)), (s * m, h, 0)]
            k.tri(*(q[::-1] if s < 0 else q), 'PlasterCream')
            bx, by = m + 0.26, h - 0.95 / m * 0.26
            topo = [(s * bx, by, 0.28), (s * bx, by, fundo(by)), (0, cume, fundo(cume)), (0, cume, 0.28)]
            k.quad(*(topo if s > 0 else topo[::-1]), 'RoofSlateDark')
            sob = [(p[0], p[1] - 0.1, p[2]) for p in topo]
            sob[1], sob[2] = (s * bx, by - 0.1, fundo(by - 0.1)), (0, cume - 0.1, fundo(cume - 0.1))
            k.quad(*(sob[::-1] if s > 0 else sob), 'WoodDark')
            frente = (sob[0], topo[0], topo[3], sob[3])
            k.quad(*(frente[::-1] if s < 0 else frente), 'WoodDark')
            beira = (sob[0], sob[1], topo[1], topo[0])
            k.quad(*(beira if s > 0 else beira[::-1]), 'WoodDark')
            ya = by + (cume - by) * 0.18
            nv = [(s * bx * 0.82, ya + 0.02, 0.2), (s * bx * 0.82, ya + 0.02, fundo(ya)), (0, cume + 0.16, fundo(cume + 0.1)), (0, cume + 0.16, 0.2)]
            k.quad(*(nv if s > 0 else nv[::-1]), 'Snow')
            borda = ((s * bx * 0.82, ya - 0.02, 0.2), nv[0], nv[3], (0, cume - 0.02, 0.2))
            k.quad(*(borda if s > 0 else borda[::-1]), 'SnowShadow')
        for a, c in (((-0.5, 0.1), (0.5, 0.1)), ((-0.5, h - 0.05), (0.5, h - 0.05)), ((-0.5, 0.04), (-0.5, h + 0.01)), ((0.5, 0.04), (0.5, h + 0.01))): ripaFina(k, a, c, 0.13, 0.0, 0.08, 'WoodDark')
        b.g.quad((-0.44, 0.16, 0.02), (0.44, 0.16, 0.02), (0.44, h - 0.1, 0.02), (-0.44, h - 0.1, 0.02), 'TorchGlow')
        ripaFina(k, (0, 0.1), (0, h - 0.05), 0.05, 0.02, 0.05, 'WoodDark')
        ripaFina(k, (-0.44, h * 0.5), (0.44, h * 0.5), 0.05, 0.02, 0.05, 'WoodDark')


def cimalhas(c):
    b = bloco('villa_cimalha')
    with c.quadro():
        for i, f in enumerate(c.aber):
            if f['para'] != 'fora' or f['tipo'] != 'janela_reta' or f['lado'] in 'lo' and c.salas[f['de']].op.get('cobre') == 0: continue
            s = c.salas[f['de']]
            eixo, sinal = lados_ret[f['lado']]
            borda = {'n': s.caixa[3], 's': s.caixa[2], 'l': s.caixa[1], 'o': s.caixa[0]}[f['lado']] + sinal * c.te
            topo, m = s.y + f['hi'] + 0.2, f['w'] / 2 + 0.34
            with b.frame(f['u'] if eixo else borda, topo, borda if eixo else f['u'], giros[f['lado']]):
                b.d.tijolo(-m + 0.08, 0, 0, m - 0.08, 0.1, 0.12, 'CastleStone', sem='t')
                b.d.tijolo(-m, 0.1, 0, m, 0.22, 0.22, 'CastleStoneLight', sem='t')
                if i % 3: neveBorda(b, (-m + 0.05, 0.11), (m - 0.05, 0.11), 0.22, 0.2, 0.1, i)


def calhas(b, s, x, y, z0, z1, baixo):
    k, cor = b.d, 'CopperWorn'
    k.tube((s * x, y, z0), (s * x, y, z1), 0.085, None, 8, cor)
    for z, chao in baixo:
        pts = [(s * x, y, z), (s * (x - 0.05), y - 0.3, z), (s * 23.1, y - 0.75, z), (s * 23.1, chao + 0.25, z), (s * 23.35, chao + 0.08, z)]
        for a, c in zip(pts, pts[1:]): k.tube(a, c, 0.06, None, 8, cor)
        for v in range(int(chao) + 2, int(y), 3): k.tijolo(min(s * 22.98, s * 23.18), v, z - 0.09, max(s * 22.98, s * 23.18), v + 0.06, z + 0.09, 'VerdigrisDark')


def heraSeca(b, x, y, z, yaw, larg, alto, semente=1):
    rng = random.Random(semente * 101)
    with b.frame(x, y, z, yaw):
        k = b.d
        for i in range(max(3, round(larg / 0.55))):
            u, v, r = rng.uniform(-0.35, 0.35) * larg, 0.0, rng.uniform(0.03, 0.05)
            rumo, fim = rng.uniform(-0.25, 0.25), alto * rng.uniform(0.55, 1.0)
            p = (u, -0.05, 0.05)
            while v < fim:
                v += 0.55
                rumo = max(-0.6, min(0.6, rumo + rng.uniform(-0.35, 0.35)))
                u = max(-larg / 2, min(larg / 2, u + rumo * 0.55))
                q, rr = (u, v, 0.045), max(0.01, r * (1 - v / fim * 0.75))
                k.tube(p, q, rr / 0.9, rr, 5, 'DeadWood' if i % 2 else 'BarkGray')
                if rng.random() < 0.75:
                    s = rng.choice((-1, 1))
                    e = (u + s * rng.uniform(0.3, 0.7), v + rng.uniform(0.25, 0.55), 0.035)
                    k.tube(q, e, rr * 0.6, 0.006, 4, 'DeadWood')
                    for w in range(4):
                        t = rng.uniform(0.3, 1.0)
                        a, c, t2 = q[0] + (e[0] - q[0]) * t, q[1] + (e[1] - q[1]) * t, rng.uniform(0.07, 0.12)
                        g = rng.uniform(-0.6, 0.6)
                        f = [(a + math.cos(g + h) * t2 * m, c + math.sin(g + h) * t2 * m, 0.05 + 0.02 * n) for h, m, n in ((-1.57, 1.1, 0), (-0.3, 0.75, 1), (1.57, 0.6, 0), (3.44, 0.75, 1))]
                        k.pol(f, ('HullRed', 'RootDark', 'CastleBannerDark', 'BirchLeafGold')[w % 4])
                p = q


def ripaLado(k, s, a, c, z, w):
    (xa, ya), (xc, yc) = a, c
    k.tijolo(min(s * 23.0, s * 23.14), ya - 0.25, z - w / 2, max(s * 23.0, s * 23.14), 5.62, z + w / 2, 'WoodDark')
    k.tijolo(min(s * 23.0, s * 24.6), 5.46, z - w / 2, max(s * 23.0, s * 24.6), 5.62, z + w / 2, 'WoodDark')
    m = w / 2
    for lado in (-1, 1):
        q = [(s * xa, ya, z + lado * m), (s * (xa + 0.18), ya, z + lado * m), (s * xc, yc, z + lado * m), (s * (xc - 0.2), yc, z + lado * m)]
        k.quad(*(q if lado * s > 0 else q[::-1]), 'WoodDark')
    for u, v, dentro in (((xa + 0.18, ya), (xc, yc), False), ((xa, ya), (xc - 0.2, yc), True)):
        q = [(s * u[0], u[1], z - m), (s * u[0], u[1], z + m), (s * v[0], v[1], z + m), (s * v[0], v[1], z - m)]
        k.quad(*(q if (s > 0) == dentro else q[::-1]), 'WoodDark')
