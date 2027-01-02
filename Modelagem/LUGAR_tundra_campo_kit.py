from LUGAR_ilha_campo_kit import *
import re, ABISMO_obra, OFICINA_acervo_tundra_campo, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_pesca
from OFICINA_acervo_tundra_estilo import estilosDoFrio
from OFICINA_acervo_tundra_campo import malhaLisa, neveEm, boleado

for modulo_ in (OFICINA_acervo_tundra_campo, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_pesca):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

estilos.update(estilosDoFrio)
telhas = []
aguaSemNeve, coneSemNeve = ABISMO_obra.agua_, ABISMO_obra.cone_


def aguaAnotada(b, p0, p1, p2, p3, *r, **op):
    telhas.append([b.mat @ Vector(q) for q in (p0, p1, p2, p3)])
    return aguaSemNeve(b, p0, p1, p2, p3, *r, **op)


def coneAnotado(b, x, y, z, r, h, n=None, e='ardosia', beiral=0.35, barriga=0.12, *resto, **op):
    telhas.append(('cone', b.mat.copy(), x, y, z, r, h, beiral, barriga, n))
    return coneSemNeve(b, x, y, z, r, h, n, e, beiral, barriga, *resto, **op)


ABISMO_obra.agua_, ABISMO_obra.cone_ = aguaAnotada, coneAnotado

estilos['tora_dentro'] = dict(estilos['tabua'], base='LogLight', tons=('LogLight', 'BarkLight', 'LogLight'), raros=('BarkLight',), moldura='PlankLight', topo='WoodDark', vao='WoodLight', fiada=0.32, pedra=(2.6, 5.5), tinta=0.45, relevo=0.15, alto=0.025)
estilos['estufa'] = dict(estilos['tabua'], base='PlasterWhite', tons=('PlasterWhite',), raros=('PlasterWhite',), moldura='PaintGreen', topo='PaintGreen', vao='PlasterWhite', tinta=0.0, relevo=0.0)
estilos['estufa_dentro'] = dict(estilos['estufa'], meia=(0.72, 'campo_tijolo'))
estilos['neve_pedra'] = dict(estilos['campo_pedra'], raros=('ConcreteDark',), moldura='WoodDark')
estilos['ardosia_fria'] = dict(estilos['ardosia'], raros=('RoofSlateDark',))
pinho, ferroFrio = 'WoodDark', 'SteelGrayDark'


def perto_da_borda(q, a, c):
    d = c - a
    if d.length < 0.05: return (q - a).length < 0.16
    t = max(0.0, min(1.0, (q - a).dot(d) / d.length_squared))
    return (q - a - d * t).length < 0.16


def neve_nos_telhados(o, T=0.25, pingentes=0.55, sem=()):
    def faz():
        lista = [q for q in telhas if q[0] != 'cone']
        boas = []
        for p in lista:
            n = (p[1] - p[0]).cross(p[3] - p[0] if (p[3] - p[0]).length > 1e-4 else p[2] - p[0]).normalized()
            if n.y > 0.655: boas.append(p)
        for i, p in enumerate(boas):
            meio = sum(p, Vector()) / 4
            if any(math.hypot(meio.x - x, meio.z - z) < r for x, z, r in sem): continue
            pares = [(p[0], p[1]), (p[1], p[2]), (p[2], p[3]), (p[3], p[0])]
            livres_ = [not any(perto_da_borda((a + c) / 2, *q) and abs((c - a).normalized().dot((q[1] - q[0]).normalized())) > 0.97 for j, k in enumerate(boas) if j != i for q in ((k[0], k[1]), (k[1], k[2]), (k[2], k[3]), (k[3], k[0])) if (q[1] - q[0]).length > 0.05) if (c - a).length > 0.05 else False for a, c in pares]
            b = bloco('neve_%d_%d' % (round(meio.x / 20), round(meio.z / 20)))
            with de_telhado(b): neveEm(b.k, Matrix(), p, T, tuple(livres_), livres_[0], 0.75)
            if livres_[0] and pingentes: gelo_no_beiral(b, p[0], p[1], pingentes, i)
        for q in telhas:
            if q[0] != 'cone': continue
            _, m, x, y, z, r, h, beiral, barriga, n = q
            n = 28
            perfil = [((r + beiral) * 0.95, y - 0.1), (r + beiral, y - 0.17), (r + beiral + 0.09, y - 0.2), (r + beiral + 0.14, y - 0.06), (r + beiral + 0.02, y + 0.16)]
            for t in (0.06, 0.3, 0.55, 0.8, 0.97):
                rr, yy = np_interp(t, [(0, r + beiral), (barriga * 1.0, r * 0.9), (0.52, r * 0.48), (1.0, 0.02)]), y - 0.12 + (h + 0.12) * t
                perfil.append((rr + 0.1, yy + T * 1.15))
            perfil.append((0.0, y + h + T * 0.9))
            grade = [[(x + math.sin(math.tau * k / n) * rr * (1 + 0.012 * math.sin(k * 2.7)), yy + 0.04 * math.sin(k * 1.9 + yy) * (j > 4), z + math.cos(math.tau * k / n) * rr * (1 + 0.012 * math.sin(k * 2.7))) for k in range(n + 1)] for j, (rr, yy) in enumerate(perfil)]
            grade = [linha[:-1] + [linha[0]] for linha in grade]
            b = bloco('neve_cone_%d' % round(m.translation.x))
            with de_telhado(b): malhaLisa(b.k, m, grade, 'Snow')
            for k in range(12):
                a0, a1 = math.tau * (k + 0.5) / 12, math.tau * (k + 1.5) / 12
                gelo_no_beiral(b, m @ Vector((x + math.sin(a0) * (r + beiral), y - 0.1, z + math.cos(a0) * (r + beiral))), m @ Vector((x + math.sin(a1) * (r + beiral), y - 0.1, z + math.cos(a1) * (r + beiral))), pingentes, k)
    o.depois.append(faz)


def em_cima_de_telha(q):
    for p in telhas:
        if p[0] == 'cone': continue
        n = (p[1] - p[0]).cross(p[3] - p[0] if (p[3] - p[0]).length > 1e-4 else p[2] - p[0])
        if abs(n.y) < 1e-5 or not dentro_de([(v.x, v.z) for v in p], q.x, q.z): continue
        y = p[0].y - (n.x * (q.x - p[0].x) + n.z * (q.z - p[0].z)) / n.y
        if q.y - 0.9 < y < q.y - 0.02: return True
    return False


def gelo_no_beiral(b, a, c, chance=0.55, semente=1, maior=0.5):
    rng = random.Random(semente * 17 + round(a.x * 7))
    L = (c - a).length
    u = 0.3
    while u < L - 0.3:
        q = a.lerp(c, u / L)
        if not em_cima_de_telha(q) and noise.noise(Vector((q.x * 0.5, 7.7, q.z * 0.5))) + rng.uniform(-0.3, 0.3) < chance - 0.5:
            h, r = rng.uniform(0.12, maior) * rng.uniform(0.5, 1.0), rng.uniform(0.018, 0.036)
            pts = [[(q.x + math.cos(math.tau * k / 5) * r * w, q.y - 0.1 - h * t, q.z + math.sin(math.tau * k / 5) * r * w) for k in range(6)] for t, w in ((-0.25, 1.0), (0.05, 1.0), (0.45, 0.55), (1.0, 0.03))]
            malhaLisa(bloco('verde_gelo_%d_%d' % (round(q.x / 24), round(q.z / 24))).d, Matrix(), [linha[:-1] + [linha[0]] for linha in pts], 'Ice')
        u += rng.uniform(0.13, 0.42)


def vazio_em(o, x, z, r):
    if pisado(o, x, z, r): return False
    for c in o.corpos:
        v = c.volta @ Vector((x, 0, z))
        for s in c.salas.values():
            if s.y + c.y0 > 1.2: continue
            if c.polar and math.hypot(v.x, v.z) < s.caixa[3] + r + c.te + 0.1 or not c.polar and s.caixa[0] - r - c.te < v.x < s.caixa[1] + r + c.te and s.caixa[2] - r - c.te < v.z < s.caixa[3] + r + c.te: return False
    return not any(q.lim[0] - r < x < q.lim[1] + r and q.lim[2] - r < z < q.lim[3] + r and q.y0 < 0.6 for q in o.itens)


def bermas(o, linhas, alto=0.32, menos=()):
    def faz():
        for n_, (pts, w, *fecha) in enumerate(linhas):
            pts = [Vector((x, 0, z)) for x, z in pts]
            if fecha: pts.append(pts[0])
            for s in ((1, -1) if not fecha else (fecha[0],)):
                trechos, atual = [], []
                for a, c in zip(pts, pts[1:]):
                    d = (c - a).normalized()
                    lado = Vector((d.z, 0, -d.x)) * s
                    m = max(1, round((c - a).length / 0.85))
                    for i in range(m):
                        q = a.lerp(c, i / m)
                        achou = None
                        for k in range(14):
                            t = (w / 2 - 0.5 if not fecha else -2.0) + k * 0.25 * (1 if not fecha else 1.4)
                            v = q + lado * t
                            if not pisado(o, v.x, v.z, 0.0):
                                achou = q + lado * (t + 0.62)
                                break
                        if achou is not None and (not vazio_em(o, achou.x, achou.z, 0.5) or any(math.hypot(achou.x - x, achou.z - z) < r for x, z, r in menos)): achou = None
                        if achou is None or atual and (achou - atual[-1][0]).length > 1.9:
                            if len(atual) > 2: trechos.append(atual)
                            atual = []
                        if achou is not None: atual.append((achou, lado))
                if len(atual) > 2: trechos.append(atual)
                for trecho in trechos:
                    grade, n = [], len(trecho)
                    for i, (q, lado) in enumerate(trecho):
                        ponta = min(1.0, (min(i, n - 1 - i) + 0.06) / 1.8) ** 0.6
                        h = alto * ponta * (1 + 0.5 * noise.noise(Vector((q.x * 0.35, 2.0, q.z * 0.35))))
                        g = 0.55 * (0.6 + 0.4 * ponta) * (1 + 0.3 * noise.noise(Vector((q.x * 0.5, 9.0, q.z * 0.5))))
                        grade.append([q + lado * u * g + Vector((0, h * v - 0.03 + o.terreno(q.x, q.z), 0)) for u, v in ((-1, 0), (-0.8, 0.45), (-0.45, 0.85), (0, 1.0), (0.45, 0.8), (0.85, 0.35), (1.15, 0))])
                    b = bloco('berma_%d_%d' % (round(trecho[0][0].x / 24), round(trecho[0][0].z / 24)))
                    malhaLisa(b.k, Matrix(), grade, 'Snow')
    o.depois.append(faz)


def monte_neve(o, lista):
    def faz():
        for i, (x, z, w, d, h, *g) in enumerate(lista):
            b = bloco('monte_%d_%d' % (round(x / 24), round(z / 24)))
            with b.frame(x, o.terreno(x, z), z, g[0] if g else 0):
                n = 16
                grade = []
                for t in (1.0, 0.94, 0.8, 0.6, 0.35, 0.0):
                    linha = [(math.sin(math.tau * k / n) * w / 2 * t * (1 + 0.1 * math.sin(k * 1.3 + i)), h * (1 - t * t) ** 0.8 * (1 + 0.08 * math.sin(k * 2.1 + i * 3) * (t > 0)) - 0.04, math.cos(math.tau * k / n) * d / 2 * t * (1 + 0.1 * math.cos(k * 1.7 + i))) for k in range(n)]
                    grade.append(linha + [linha[0]])
                malhaLisa(b.k, b.mat, grade, 'Snow')
    o.depois.append(faz)


def cerca(o, pts, nome='curral'):
    cerca_linha(o, pts, 'curral', nome=nome)

    def faz():
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            L = math.hypot(x1 - x0, z1 - z0)
            if L < 0.3: continue
            b = bloco('%s_neve_%d_%d' % (nome, round((x0 + x1) / 48), round((z0 + z1) / 48)))
            with b.frame(x0, 0, z0, math.degrees(math.atan2(x1 - x0, z1 - z0))):
                n = max(1, round(L / 2.4))
                for i in range(n):
                    v0, v1 = L * i / n + 0.09, L * (i + 1) / n - 0.09
                    if (i * 7 + round(x0)) % 5 == 0: v0 += 0.7
                    h = 0.07 + 0.03 * math.sin(i * 2.3 + x0)
                    malhaLisa(b.d, b.mat, [[(u, 1.421 + y * k, v0 + (v1 - v0) * t) for u, y in ((0.04, 0), (0.046, h * 0.7), (0.075, h), (0.104, h * 0.7), (0.11, 0))] for t, k in ((0, 0.05), (0.06, 0.85), (0.5, 1.1), (0.94, 0.8), (1, 0.05))], 'Snow')
                    malhaLisa(b.d, b.mat, [[(math.sin(math.tau * k / 8) * r, 1.45 + y, L * i / n + math.cos(math.tau * k / 8) * r) for k in range(9)] for r, y in ((0.06, -0.01), (0.1, 0.0), (0.105, 0.05), (0.06, 0.1), (0.0, 0.115))], 'Snow')
    o.depois.append(faz)


def cancela(o, x, z, yaw, w=3.2, abre=100, lado=1, nome='cancela'):
    def faz():
        b = bloco(nome)
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1):
                a = s * (w / 2 + 0.12)
                b.k.tijolo(a - 0.11, -0.4, -0.11, a + 0.11, 1.85, 0.11, 'WoodDark')
                b.solido(a - 0.12, -0.3, -0.12, a + 0.12, 1.85, 0.12)
                malhaLisa(b.d, b.mat, [[(a + math.sin(math.tau * k / 10) * r, 1.85 + y, math.cos(math.tau * k / 10) * r) for k in range(11)] for r, y in ((0.1, -0.01), (0.15, 0.0), (0.16, 0.06), (0.09, 0.13), (0.0, 0.15))], 'Snow')
            with b.frame(lado * (w / 2 + 0.02), 0, 0.1, (abre if lado > 0 else -abre)):
                s, L = -lado, w - 0.12
                for h in (0.3, 0.66, 1.02, 1.36): b.k.tijolo(min(0, s * L), h - 0.06, -0.03, max(0, s * L), h + 0.06, 0.03, 'PlankLight')
                for u in (0.05, L / 2, L - 0.05): b.k.tijolo(s * u - 0.05, 0.16, 0.03, s * u + 0.05, 1.46, 0.07, 'WoodDark')
                b.k.viga((s * 0.08, 0.3, 0.05), (s * (L - 0.08), 1.36, 0.05), 0.09, 0.035, 'WoodDark', 0)
                for h in (0.45, 1.2): b.k.tijolo(-0.1, h - 0.03, -0.07, 0.1, h + 0.03, -0.03, 'MetalDark')
                b.solido(min(0, s * L), 0.15, -0.05, max(0, s * L), 1.45, 0.08)
    o.depois.append(faz)
    o.passagem(nome, x, 0, z, yaw, w - 0.3)


def cruzetas(c, x0, x1, z0, z1, y0, y1, r=0.15, cor='LogLight', sai=0.42):
    def faz(b):
        X0, X1, Z0, Z1 = x0 - c.te, x1 + c.te, z0 - c.te, z1 + c.te
        n = round((y1 - y0) / (2 * r))
        for i in range(n):
            y = y0 + r + 2 * r * i
            for x, sx in ((X0, -1), (X1, 1)):
                for z, sz in ((Z0, -1), (Z1, 1)):
                    if i % 2: p, q = (x - sx * 0.05, y, z - sz * 0.16), (x + sx * sai, y, z - sz * 0.16)
                    else: p, q = (x - sx * 0.16, y, z - sz * 0.05), (x - sx * 0.16, y, z + sz * sai)
                    b.k.tube(p, q, r, sides=8, color=cor)
                    d = (Vector(q) - Vector(p)).normalized()
                    b.d.tube(Vector(q) - d * 0.01, Vector(q) + d * 0.012, r * 0.84, sides=8, color='LogEnd')
    depois(c, faz)


def telhado_vidro(o, c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.18, cor='PlasterWhite', abas=(True, True), neve=0.3, semente=1):
    def corpo_(b, x0, x1, z0, z1):
        t = c.te
        cz, meia = (z0 + z1) / 2, (z1 - z0) / 2 + t
        a0, a1 = x0 - (t + beiral if abas[0] else 0), x1 + (t + beiral if abas[1] else 0)
        baixo, alto = y - h / meia * beiral, y + h
        L = a1 - a0
        n = max(2, round(L / 1.15))
        for s in (1, -1):
            e, r = lambda u: Vector((u, baixo, cz + s * (meia + beiral))), lambda u: Vector((u, alto, cz))
            p = [e(a0), e(a1), r(a1), r(a0)]
            if s < 0: p = [p[1], p[0], p[3], p[2]]
            ABISMO_base.aguas_feitas.append([b.mat @ q for q in p])
            with de_telhado(b):
                b.v.quad(*p, 'Glass')
                b.v.quad(*p[::-1], 'Glass')
                for i in range(n + 1):
                    u = a0 + 0.04 + (L - 0.08) * i / n
                    b.k.viga(e(u) + Vector((0, 0.02, 0)), r(u) + Vector((0, 0.02, 0)), 0.07, 0.1, cor, 0)
                for k in (0.01, 0.34, 0.67):
                    q0, q1 = e(a0).lerp(r(a0), k), e(a1).lerp(r(a1), k)
                    b.k.viga(q0 + Vector((0, 0.02, 0)), q1 + Vector((0, 0.02, 0)), 0.08, 0.07, 'PaintGreen' if k < 0.1 else cor, 0)
            b.casco([q + Vector((0, d, 0)) for q in p for d in (0.03, -0.09)])
            rng = random.Random(semente * 5 + s)
            i = 0
            while i < n:
                m = min(n - i, rng.choice((2, 3, 4)))
                if rng.random() < 0.82:
                    k = neve * rng.uniform(0.6, 1.3)
                    u0, u1 = a0 + L * i / n + 0.05, a0 + L * (i + m) / n - 0.05
                    f = [e(u0), e(u1), e(u1).lerp(r(u1), k), e(u0).lerp(r(u0), k * rng.uniform(0.7, 1.1))]
                    f = [q + Vector((0, 0.06, 0)) for q in f]
                    if s < 0: f = [f[1], f[0], f[3], f[2]]
                    with de_telhado(b): neveEm(b.k, b.mat, f, 0.17, (True, True, True, True), True, 0.7)
                i += m
            w0, w1 = (b.mat @ e(a0)), (b.mat @ e(a1))
            gelo_no_beiral(bloco('gelo_estufa'), w0, w1, 0.5, semente + s, 0.4)
        with de_telhado(b):
            b.k.tube((a0, alto + 0.05, cz), (a1, alto + 0.05, cz), 0.09, sides=8, color='PaintGreen')
            for q in range(round(L / 0.32)): b.d.tube((a0 + 0.16 + q * 0.32, alto + 0.1, cz), (a0 + 0.16 + q * 0.32, alto + 0.3, cz), 0.02, 0.006, 5, 'PaintGreen')
        for u, s, on in ((x0 - t / 2, -1, abas[0]), (x1 + t / 2, 1, abas[1])):
            if not on: continue
            tri = [Vector((u, y, cz + meia)), Vector((u, y, cz - meia)), Vector((u, alto - 0.04, cz))]
            b.v.tri(*tri, 'Glass')
            b.v.tri(*tri[::-1], 'Glass')
            b.casco([q + Vector((d, 0, 0)) for q in tri for d in (-0.05, 0.05)])
            b.k.viga((u, y, cz - meia + 0.16), (u, y, cz + meia - 0.16), 0.12, 0.12, cor, 0)
            k = max(2, round(meia * 2 / 1.1))
            for i in range(1, k):
                z = cz - meia + 2 * meia * i / k
                b.k.viga((u, y + 0.05, z), (u, y + h * (1 - abs(z - cz) / meia) - 0.03, z), 0.07, 0.07, cor, 0)
            f = 0.45
            b.k.viga((u, y + h * f, cz - meia * (1 - f)), (u, y + h * f, cz + meia * (1 - f)), 0.07, 0.07, cor, 0)
        b.d.tube((x0 - 0.1, y + 0.02, cz), (x1 + 0.1, y + 0.02, cz), 0.022, sides=6, color=ferroFrio)
        for i in range(1, max(2, round((x1 - x0) / 3.0))):
            u = x0 + (x1 - x0) * i / max(2, round((x1 - x0) / 3.0))
            b.d.tube((u, y + 0.02, cz - meia + 0.05), (u, y + 0.02, cz + meia - 0.05), 0.022, sides=6, color=ferroFrio)
            b.d.tube((u, y + 0.02, cz), (u, alto - 0.02, cz), 0.016, sides=5, color=ferroFrio)

    def faz(b):
        if eixo == 'x': corpo_(b, x0, x1, z0, z1)
        else:
            with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): corpo_(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2)
    depois(c, faz)


def cupula_vidro(t, r, y, h, n=12, cor='PlasterWhite'):
    def faz(b):
        g = 180 / n
        perfil = [(r + 0.34, y - 0.08), (r * 0.9, y + h * 0.34), (r * 0.62, y + h * 0.68), (r * 0.26, y + h * 0.9)]
        p = lambda i, j: Vector((math.sin(math.radians(360 * i / n + g)) * perfil[j][0], perfil[j][1], math.cos(math.radians(360 * i / n + g)) * perfil[j][0]))
        with de_telhado(b):
            for i in range(n):
                for j in range(3):
                    f = [p(i, j), p(i + 1, j), p(i + 1, j + 1), p(i, j + 1)]
                    ABISMO_base.aguas_feitas.append([b.mat @ q for q in f])
                    b.v.quad(*f, 'Glass')
                    b.v.quad(*f[::-1], 'Glass')
                    b.k.viga(p(i, j), p(i, j + 1), 0.08, 0.1, cor, 0)
                    b.k.viga(p(i, j), p(i + 1, j), 0.09 if j else 0.13, 0.09, 'PaintGreen' if j == 0 else cor, 0)
                b.k.viga(p(i, 3), p(i + 1, 3), 0.1, 0.1, 'PaintGreen', 0)
                if i % 3 != 1: neveEm(b.k, b.mat, [q + Vector((0, 0.05, 0)) for q in (p(i, 0), p(i + 1, 0), p(i + 1, 0).lerp(p(i + 1, 1), 0.34), p(i, 0).lerp(p(i, 1), 0.3))], 0.16, (True, True, True, True), True, 0.6)
                gelo_no_beiral(b, b.mat @ p(i, 0), b.mat @ p(i + 1, 0), 0.5, i, 0.35)
            b.k.torneia([(r - 0.3, y - 0.05), (r + 0.36, y - 0.13), (r + 0.36, y - 0.03), (r - 0.3, y + 0.05), (r - 0.3, y - 0.05)], cor, n, (0, 0, 0), fase=0.5, liso=False, tampas=(False, False))
            topo = perfil[3]
            b.k.torneia([(topo[0] + 0.05, topo[1] - 0.04), (topo[0] + 0.05, topo[1] + 0.06), (topo[0] * 0.8, topo[1] + 0.1), (topo[0] * 0.8, topo[1] + 0.55), (topo[0] + 0.12, topo[1] + 0.6), (0.3, topo[1] + 0.95), (0.06, topo[1] + 1.15), (0.05, topo[1] + 1.8), (0.01, topo[1] + 1.9)], 'PaintGreen', n)
            malhaLisa(b.k, b.mat, [[(math.sin(math.tau * (k % 14) / 14) * a, c_, math.cos(math.tau * (k % 14) / 14) * a) for k in range(15)] for a, c_ in ((topo[0] + 0.15, topo[1] + 0.6), (topo[0] + 0.13, topo[1] + 0.72), (0.34, topo[1] + 1.07), (0.08, topo[1] + 1.2))], 'Snow')
        for j in range(3): b.casco([p(i, q) for i in range(n) for q in (j, j + 1)])
    depois(t, faz)


def cano_no_chao(o, pts, r=0.17, cor='JumpOrange', passo=2.6, y=0.62):
    def faz():
        b = bloco('cano_termal')
        for n_, (a, c) in enumerate(zip(pts, pts[1:])):
            a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
            L, d = (c - a).length, (c - a).normalized()
            b.k.tube(a, c, r, sides=14, color=cor)
            if n_ < len(pts) - 2: b.k.blob(tuple(c), r * 1.28, cor, 2, smooth=True)
            b.casco([q + Vector((u, v, w)) for q in (a, c) for u in (-r, r) for v in (-r, r) for w in (-r, r)])
            m = max(1, round(L / passo))
            for i in range(m):
                q = a.lerp(c, (i + 0.5) / m)
                b.k.tube(q - d * 0.07, q + d * 0.07, r + 0.035, sides=14, color=ferroFrio)
                lado = Vector((d.z, 0, -d.x)) * 0.16
                for s in (-1, 1): b.k.tube(q + lado * s * 0.8, (q.x + lado.x * s * 1.6, -0.2, q.z + lado.z * s * 1.6), 0.035, sides=6, color=ferroFrio)
                b.k.tijolo(q.x - 0.32, -0.3, q.z - 0.32, q.x + 0.32, 0.08, q.z + 0.32, 'Concrete')
                e = 0.85 * L / m / 2 - 0.12
                u, v = d, Vector((d.z, 0, -d.x))
                if (i + n_) % 4 != 2: malhaLisa(b.d, Matrix(), [[q + u * e * t + v * math.sin(w) * r * (0.96 + 0.3 * k * g) + Vector((0, math.cos(w) * r * (0.96 + 0.5 * k * g), 0)) for w, g in ((-1.1, 0), (-0.8, 0.7), (0, 1), (0.8, 0.7), (1.1, 0))] for t, k in ((-1, 0.02), (-0.85, 0.8), (0, 1), (0.85, 0.75), (1, 0.02))], 'Snow')
    o.depois.append(faz)


def penedo(b, x, y, z, rx, ry, rz, semente, neve=True, cor='RockMid'):
    rng = random.Random(semente)
    n, m = 10, 5
    t = [[1 + rng.uniform(-0.16, 0.16) for _ in range(n)] for _ in range(m + 1)]
    g = []
    for j in range(m + 1):
        a = math.pi * (0.62 - 0.62 * j / m)
        linha = [(x + math.cos(math.tau * k / n) * math.sin(a) * rx * t[j][k], y + math.cos(a) * ry * (1 + (t[j][k] - 1) * 0.6), z + math.sin(math.tau * k / n) * math.sin(a) * rz * t[j][k]) for k in range(n)]
        g.append(linha + [linha[0]])
    for j in range(m):
        for k in range(n):
            q = [Vector(v) for v in (g[j][k], g[j + 1][k], g[j + 1][k + 1], g[j][k + 1])]
            q = [v for i, v in enumerate(q) if (v - q[i - 1]).length > 1e-4]
            if len(q) < 3: continue
            nn = (q[1] - q[0]).cross(q[2] - q[0])
            if nn.dot(sum(q, Vector()) / len(q) - Vector((x, y, z))) < 0: q = q[::-1]
            (b.k.quad if len(q) == 4 else b.k.tri)(*q, cor if (j * 3 + k) % 4 else 'StoneBlockDark')
    b.casco([v for j in (0, 2, 4) for v in g[j][:-1]])
    if neve: malhaLisa(b.k, b.mat, [[(x + (vx - x) * f, y + (vy - y) + s, z + (vz - z) * f) for vx, vy, vz in g[j]] for j, f, s in ((3, 1.03, -0.02), (3, 1.0, 0.09), (4, 0.96, 0.13), (5, 0.9, 0.13))], 'Snow')


def pinheiros(o, lista):
    for i, (x, z, *v) in enumerate(lista):
        k = min(1.0, 42.6 / math.hypot(x, z))
        o.poe('tc_pinheiro', x * k, z * k, i * 73 % 360, semente=v[0] if v else i)


def porteira_neve(o, x, z, yaw, w, nome, tinta='TimberRed', enfeite=None):
    def faz():
        b = bloco('porteira')
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1):
                a = s * (w / 2 + 0.35)
                b.k.torneia([(0.62, -0.4), (0.62, 0.5), (0.5, 0.62), (0.46, 0.95), (0.3, 1.05)], 'StoneBlock', 9, (a, 0, 0), liso=False)
                b.k.tube((a, 0.9, 0), (a, 4.7, 0), 0.24, 0.2, 12, 'BarkLight')
                b.d.tube((a, 4.69, 0), (a, 4.72, 0), 0.17, sides=12, color='LogEnd')
                b.solido(a - 0.45, -0.3, -0.45, a + 0.45, 4.7, 0.45)
                b.k.viga((a, 3.0, 0), (a - s * 0.85, 3.95, 0), 0.16, 0.14, 'WoodDark', 0)
                malhaLisa(b.d, b.mat, [[(a + math.sin(math.tau * (k % 10) / 10) * r, 4.71 + y, math.cos(math.tau * (k % 10) / 10) * r) for k in range(11)] for r, y in ((0.18, -0.03), (0.27, 0.0), (0.29, 0.1), (0.17, 0.24), (0.0, 0.28))], 'Snow')
            b.k.tube((-w / 2 - 0.95, 4.1, 0), (w / 2 + 0.95, 4.1, 0), 0.19, 0.19, 12, 'BarkLight')
            for s in (-1, 1): b.d.tube((s * (w / 2 + 0.95), 4.1, 0), (s * (w / 2 + 0.965), 4.1, 0), 0.16, sides=12, color='LogEnd')
            malhaLisa(b.k, b.mat, [[(-w / 2 - 0.9 + (w + 1.8) * t, 4.1 + math.cos(a) * (0.17 + 0.15 * k * g), math.sin(a) * (0.17 + 0.05 * k * g)) for a, g in ((-1.15, 0), (-0.85, 0.7), (-0.4, 1), (0.4, 1), (0.85, 0.7), (1.15, 0))] for t, k in ((0, 0.02), (0.03, 0.8), (0.3, 1.1), (0.6, 0.85), (0.97, 0.9), (1, 0.02))], 'Snow')
            L = w * 0.42
            b.k.tijolo(-L, 2.98, -0.06, L, 3.66, 0.06, tinta)
            for u0, v0, u1, v1 in ((-L - 0.06, 2.9, L + 0.06, 2.98), (-L - 0.06, 3.66, L + 0.06, 3.74), (-L - 0.06, 2.98, -L, 3.66), (L, 2.98, L + 0.06, 3.66)): b.k.tijolo(u0, v0, -0.08, u1, v1, 0.08, 'PlankLight')
            for s in (-1, 1):
                b.d.tube((s * L * 0.8, 3.72, 0), (s * L * 0.8, 3.95, 0), 0.022, sides=6, color='MetalDark')
            for g in (0, 180):
                with b.frame(0, 0, 0, g): escrita(b, nome, 0, 3.32, 0.066, 0, 0.36, 'PlasterCream', placa=(L * 1.9, 0.62))
            b.solido(-w / 2 - 0.9, 2.95, -0.12, w / 2 + 0.9, 4.25, 0.12)
            for s in (-1, 1): desenha(b, 'tc_arandela', s * (w / 2 + 0.35), 2.35, 0.22, 0)
            b.marca('luz', 'TorchGlow', 0, 2.6, 1.6, 0, 11, 1.8, 1.5)
            if enfeite: enfeite(b)
    o.depois.append(faz)


def chamine(c, x, z, y0, y1, r=0.11, cor='MetalDark'):
    def faz(b):
        with de_telhado(b):
            b.k.tube((x, y0, z), (x, y1, z), r, sides=12, color=cor)
            b.k.torneia([(r + 0.12, y1 + 0.06), (r + 0.13, y1 + 0.09), (0.02, y1 + 0.26)], cor, 12, (x, 0, z))
            for q in range(4): b.d.tube((x + math.cos(q * math.pi / 2) * r * 0.9, y1 - 0.02, z + math.sin(q * math.pi / 2) * r * 0.9), (x + math.cos(q * math.pi / 2) * r * 0.9, y1 + 0.1, z + math.sin(q * math.pi / 2) * r * 0.9), 0.012, sides=4, color=cor)
        b.marca('fumaca', '', x, y1 + 0.3, z, 0, 0.4, 7)
    depois(c, faz)


def conta(o):
    if '-conta' not in args(): return

    def faz():
        soma, porItem = {}, {}
        for nome, b in ABISMO_base.blocos.items():
            for tag, k in b.kits.items():
                if k.bm.is_valid: soma[re.sub(r'[-_\d]+$', '', nome) + '.' + tag] = soma.get(re.sub(r'[-_\d]+$', '', nome) + '.' + tag, 0) + sum(len(f.verts) - 2 for f in k.bm.faces)
        for nome, _, partes, *_r in ABISMO_base.postos_:
            for k, a, c in partes:
                k.bm.faces.ensure_lookup_table()
                n, t = porItem.get(nome, (0, 0))
                porItem[nome] = (n + 1, t + sum(len(k.bm.faces[i].verts) - 2 for i in range(a, c)))
        print('CONTA blocos', sorted(soma.items(), key=lambda q: -q[1])[:26])
        print('CONTA itens', sorted(((n, t) for n, (_, t) in porItem.items()), key=lambda q: -q[1])[:26])
    o.depois.append(faz)


def oitao_interno(c, x, z0, z1, y, h, cor='PlankLight', t=0.1):
    def faz(b):
        with b.frame(x, 0, (z0 + z1) / 2, 90):
            m = (z1 - z0) / 2
            pol = [(-m, y - 0.3), (m, y - 0.3), (m, y - 0.1), (0, y + h - 0.16), (-m, y - 0.1)]
            b.k.chapa(pol, -t / 2, t / 2, cor)
            b.casco([(u, v, w) for u, v in pol for w in (-t / 2, t / 2)])
            n = round(m / 0.6)
            for i in range(-n + 1, n):
                u = m * i / n
                for s in (-1, 1): b.d.tijolo(u - 0.04, y - 0.1, min(s * t / 2, s * (t / 2 + 0.025)), u + 0.04, y + h * (1 - abs(u) / m) - 0.2, max(s * t / 2, s * (t / 2 + 0.025)), 'WoodDark')
    depois(c, faz)


def estradinha(o, pts, w=4.0, semente=1, sulcos=True, solta=(), curva=8.0):
    chao_de(o).rua(pts, w, 'terra', curva=curva, raio=3.0, solta=solta, nome='pisada', tons=('SnowShadow',), ordem=2.5)


def irregular(pts, semente=1, treme=0.55):
    pts, saida = redondo(pts, 3.4, 4), []
    for a, c in zip(pts, pts[1:] + pts[:1]):
        L = math.dist(a, c)
        n = max(1, round(L / 1.9))
        for i in range(n):
            x, z = a[0] + (c[0] - a[0]) * i / n, a[1] + (c[1] - a[1]) * i / n
            d = treme * (noise.noise(Vector((x * 0.37, semente * 3.1, z * 0.37))) + 0.5 * noise.noise(Vector((x * 1.1, semente * 5.3, z * 1.1))))
            saida.append((x + (c[1] - a[1]) / max(L, 0.01) * d, z - (c[0] - a[0]) / max(L, 0.01) * d))
    return saida


def chao_batido(o, pts, cor='Gravel', semente=1, **muda): return chao_de(o).praca(irregular(pts, semente), 'terra', raio=1.2, nome='pisada', tons=('SnowShadow',), ordem=2.5)


def rastros(o, *linhas):
    for pts, bitola in linhas:
        lisos = [Vector((x, 0, z)) for x, z in pts]
        for _ in range(3): lisos = [lisos[0]] + [q for a, c in zip(lisos, lisos[1:]) for q in (a.lerp(c, 0.25), a.lerp(c, 0.75))] + [lisos[-1]]
        for s in (-1, 1):
            lado = []
            for i, p in enumerate(lisos):
                d = (lisos[min(i + 1, len(lisos) - 1)] - lisos[max(i - 1, 0)]).normalized()
                lado.append((p.x + d.z * s * bitola / 2, p.z - d.x * s * bitola / 2))
            chao_de(o).risca(lado, 0.42, 'Gravel')


def arandela(c, x, y, z, yaw, alcance=9.0, forca=1.0):
    def faz(b):
        with b.frame(x, y - 0.2, z, yaw):
            desenha(b, 'tc_arandela', 0, 0, 0, 0)
            b.marca('luz', 'TorchGlow', 0, 0.0, 1.3, 0, alcance, min(forca, 1.1), 1.5)
    depois(c, faz)


def dentro_de_casa(o, p, folga):
    for c in o.corpos:
        v = c.volta @ p
        for s in c.salas.values():
            if s.y + c.y0 > 1.2 or s.y < -0.5 or s.ceu: continue
            if c.polar and math.hypot(v.x, v.z) < (s.caixa[3] + c.te) * math.cos(math.pi / c.n) + folga: return True
            if not c.polar and s.caixa[0] - c.te - folga < v.x < s.caixa[1] + c.te + folga and s.caixa[2] - c.te - folga < v.z < s.caixa[3] + c.te + folga: return True
    return False


def pe_de_neve(o, alto=0.34, largo=0.95):
    def linhas(c):
        for s in c.salas.values():
            if s.ceu or s.y + c.y0 > 1.2 or s.y < -0.5: continue
            if c.polar:
                r = (s.caixa[3] + c.te) / 1.0
                cantos = [(math.sin(math.radians(360 * (i + 0.5) / c.n)) * r, math.cos(math.radians(360 * (i + 0.5) / c.n)) * r) for i in range(c.n)]
            else:
                x0, x1, z0, z1 = s.caixa[0] - c.te, s.caixa[1] + c.te, s.caixa[2] - c.te, s.caixa[3] + c.te
                cantos = [(x0, z1), (x1, z1), (x1, z0), (x0, z0)]
            for a, d in zip(cantos, cantos[1:] + cantos[:1]): yield a, d

    def faz():
        for c in o.corpos:
            portas = [Vector(c.mundo(f['frente'][0], 0, f['frente'][1])) for f in c.furadas if f['passagem'] and f['lo'] < 1.2]
            larguras = [f['w'] / 2 + 0.55 for f in c.furadas if f['passagem'] and f['lo'] < 1.2]
            for a, d in linhas(c):
                a, d = Vector(c.mundo(a[0], 0, a[1])), Vector(c.mundo(d[0], 0, d[1]))
                a.y = d.y = 0
                L = (d - a).length
                rumo = (d - a).normalized()
                fora = Vector((-rumo.z, 0, rumo.x))
                if dentro_de_casa(o, (a + d) / 2 + fora * 0.3, 0.0): fora = -fora
                m = max(2, round((L + 0.7) / 0.5))
                trechos, atual = [], []
                for i in range(m + 1):
                    q = a + rumo * (-0.35 + (L + 0.7) * i / m)
                    livre_ = not pisado(o, q.x + fora.x * 0.5, q.z + fora.z * 0.5, 0.3) and not dentro_de_casa(o, q + fora * 0.35, -0.02) and all(Vector((p.x - q.x, 0, p.z - q.z)).length > w for p, w in zip(portas, larguras))
                    if livre_: atual.append(q)
                    else:
                        if len(atual) > 2: trechos.append(atual)
                        atual = []
                if len(atual) > 2: trechos.append(atual)
                for trecho in trechos:
                    grade, n = [], len(trecho)
                    for i, q in enumerate(trecho):
                        ponta = min(1.0, (min(i, n - 1 - i) + 0.05) / 2.2) ** 0.7
                        h = alto * ponta * (1 + 0.75 * noise.noise(Vector((q.x * 0.42, 5.0, q.z * 0.42))))
                        g = largo * (0.45 + 0.55 * ponta) * (1 + 0.55 * noise.noise(Vector((q.x * 0.33, 8.0, q.z * 0.33))))
                        y = o.terreno(q.x, q.z)
                        grade.append([q + fora * u * g + Vector((0, y + h * v - 0.05, 0)) for u, v in ((-0.06, 0), (-0.06, 1.0), (0.14, 0.97), (0.38, 0.68), (0.68, 0.3), (1.0, 0))])
                    malhaLisa(bloco('pe_%d_%d' % (round(trecho[0].x / 24), round(trecho[0].z / 24))).k, Matrix(), grade, 'Snow')
    o.depois.append(faz)
