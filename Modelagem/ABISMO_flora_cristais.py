from ABISMO_flora_fungos import *

gemas = {
    'ciano': dict(fundo=('LumeBlueDeep', 'DeepBlue', 0.35), meio='LumeBlue', ponta='LumeCyan', lume='LumeCyan', faixas=('IceDark', 'LumeWhite', 'LumeBlue', 'DeepBlue')),
    'violeta': dict(fundo=('BossReserved06', 'GeodePurple', 0.4), meio='GeodePurple', ponta='LumeViolet', lume='LumeViolet', faixas=('AlienShellLight', 'White', 'GeodePurple', 'BossReserved06')),
    'rosa': dict(fundo=('GeodePurple', 'FungusCapDark', 0.4), meio=('GeodePink', 'GeodePurple', 0.45), ponta='GeodePink', lume='GeodePink', faixas=('PlasterPink', 'White', 'GeodePink', 'GeodePurple')),
    'gelo': dict(fundo=('LumeTeal', 'CavernMossDark', 0.45), meio=('LumeTeal', 'LumeWhite', 0.3), ponta='LumeWhite', lume='LumeTeal', faixas=('CavernGrassTip', 'White', 'LumeTeal', 'CavernMossDark')),
}


def rocha(seed, claro='CavernRockLight', meio='CavernRock', escuro='CavernRockDark', musgo=0.0):
    claro, meio, escuro = mistura(claro, 'CastleStoneLight', 0.3), mistura(meio, claro, 0.5), mistura(escuro, meio, 0.6)

    def pinta(u, v, c, nn):
        q = nn[1] + 0.16 * ruido(c[0] * 0.5, c[1] * 0.5, c[2] * 0.5, seed + 17)
        base = mistura(meio, claro, sobe(0.15, 0.85, q)) if q > 0.15 else mistura(escuro, meio, sobe(-0.6, 0.15, q))
        if musgo: base = mistura(base, mistura('CavernMossDark', 'CavernMoss', sobe(-0.5, 0.5, ruido(c[0] * 0.9, c[1] * 0.9, c[2] * 0.9, seed + 31))), musgo * sobe(0.35, 0.85, nn[1] + 0.4 * ruido(c[0] * 1.4, c[1] * 1.4, c[2] * 1.4, seed)))
        return base
    return pinta


def corGema(g, k, seed):
    a, m, p = c_(g['fundo']), c_(g['meio']), c_(g['ponta'])
    claro = 0.86 + 0.28 * sorte(k, seed, 9)
    return lambda u, v, c, nn: tom(mistura(a, m, sobe(0.0, 0.5, u)) if u < 0.5 else mistura(m, p, sobe(0.5, 1.0, u)), claro * (0.9 + 0.2 * sorte(round(v * 6), k, seed)))


def luzGema(k, seed, quente=False):
    f = 1.0 if quente else 0.4 + 0.5 * sorte(k, seed, 11)
    return lambda u, v, p, nn: f * (0.05 + 0.7 * u ** 1.7 + 0.1 * (1 if round(v * 12) % 4 == 0 else 0))


def aglomerado(b, tema='ciano', H=2.4, seed=1, n=9, base=True, lascas=8):
    g = gemas[tema]
    b.lume = g['lume']
    n = b.lados(n, max(4, round(n * 0.7)), 4)
    maior = 0.0
    for k in range(n):
        a = k * ouro + seed
        if k == 0: d, L, R, o = v3(0.12 * math.cos(seed), 1, 0.12 * math.sin(seed)), H, H * 0.125, v3(0, 0, 0)
        else:
            abre = 0.28 + 0.75 * math.sqrt(k / n) + 0.25 * sorte(k, seed)
            d = v3(math.cos(a) * abre, 1.0, math.sin(a) * abre)
            L = H * (0.86 - 0.52 * math.sqrt(k / n)) * (0.72 + 0.5 * sorte(k, seed, 1)) if k > 2 else H * (0.8 - 0.15 * k + 0.12 * sorte(k, seed, 1))
            R = H * (0.1 - 0.045 * math.sqrt(k / n)) * (0.8 + 0.5 * sorte(k, seed, 2))
            if k < 3: d = v3(math.cos(a) * (0.2 + 0.12 * k), 1.0, math.sin(a) * (0.2 + 0.12 * k))
            o = v3(math.cos(a), 0, math.sin(a)) * H * (0.1 + 0.13 * math.sqrt(k / n))
        b.cristal(o, d, L, R, corGema(g, k, seed), luzGema(k, seed, k % 4 == 1), None, 6 if k % 3 else 5, 0.2 + 0.16 * sorte(k, seed, 3), sorte(k, 4), 0.14, seed + k * 3, 1.0, H * 0.12)
        maior = max(maior, math.hypot(*(o + uni(d) * L)[[0, 2]]))
        if k < 4 and H > 1.2: b.casco([q for p in (o - v3(0, 0.2, 0), o + uni(d) * L * 0.72, o + uni(d) * L) for q in [p + v3(math.cos(t), 0, math.sin(t)) * R * (1.0 if p[1] < L * 0.9 * uni(d)[1] else 0.2) for t in (0.3, 1.9, 3.4, 5.0)]])
    if base:
        for k in range(b.lados(5, 4, 2)):
            a = k * 1.32 + seed * 0.7
            s = H * (0.16 + 0.1 * sorte(k, seed, 5))
            b.lume = g['lume']
            b.pedra(v3(math.cos(a), 0, math.sin(a)) * H * 0.2 + v3(0, s * 0.12, 0), (s * 1.25, s * 0.62, s), rocha(seed + k, musgo=0.5), seed * 7 + k, 9)
    if b.nivel == 0:
        for k in range(lascas):
            a = k * ouro * 1.3 + seed
            r = H * (0.34 + 0.24 * sorte(k, seed, 6))
            L = H * (0.07 + 0.1 * sorte(k, seed, 7))
            b.cristal(v3(math.cos(a) * r, 0, math.sin(a) * r), v3(math.cos(a) * 0.6, 1, math.sin(a) * 0.6), L, L * 0.24, corGema(g, k + 20, seed), luzGema(k + 20, seed), None, 5, 0.35, 0, 0.1, seed + k, 1.0, L * 0.4)
    b.halo((0, H * 0.45, 0), H * 0.62, 0.9)
    b.casco([v3(math.cos(t) * H * 0.3, y, math.sin(t) * H * 0.3) for t in [math.tau * s / 7 for s in range(7)] for y in (-0.15 * H, H * 0.1)] + [v3(0, H * 0.35, 0)])
    b.info.update(tronco=round(H * 0.3, 2), copa=round(max(maior, H * 0.35), 2), luz=dict(raio=round(H * 1.25 + 1.0, 2), forca=round(min(1.0, 0.45 + H * 0.12), 2), tom=lumes.index(g['lume'])))


def arco(b, tema='rosa', H=9.5, seed=1, vao=7.0):
    g = gemas[tema]
    b.lume = g['lume']
    partes = [(v3(-vao / 2 - 0.6, 0, 0.2), v3(0.62, 1, 0.05), H * 1.22, 0.85), (v3(vao / 2 + 0.6, 0, -0.2), v3(-0.7, 1, -0.06), H * 1.08, 0.95), (v3(-vao / 2 - 1.5, 0, 0.7), v3(0.12, 1, 0.16), H * 0.62, 0.6), (v3(vao / 2 + 1.6, 0, 0.5), v3(-0.05, 1, 0.22), H * 0.52, 0.62), (v3(vao / 2 + 1.3, 0, -1.2), v3(0.3, 1, -0.3), H * 0.4, 0.45), (v3(-vao / 2 - 1.4, 0, -0.9), v3(-0.34, 1, -0.3), H * 0.44, 0.5)]
    for k, (o, d, L, R) in enumerate(partes):
        b.cristal(o, d, L, R, corGema(g, k, seed), luzGema(k, seed, k < 2), None, 6, 0.16, sorte(k, 4), 0.13, seed + k, 1.0, 1.1)
        if k < 4:
            for i in range(3 if k < 2 else 1):
                t0, t1 = i / 3 * L if k < 2 else 0, (i + 1) / 3 * L if k < 2 else L
                b.casco([o + uni(d) * t + v3(math.cos(a), 0, math.sin(a)) * R * f for t, f in ((t0 - (0.4 if i == 0 else 0), 1.0), (t1, 0.95 if i < 2 and k < 2 else 0.3)) for a in (0.2, 1.3, 2.4, 3.5, 4.6, 5.7)])
    for s, lado in enumerate((-1, 1)):
        for k in range(b.lados(7, 4, 2)):
            a = k * ouro + s * 2 + seed
            L = 0.9 + 1.5 * sorte(k, s, seed)
            o = v3(lado * (vao / 2 + 1.0), 0, 0) + v3(math.cos(a), 0, math.sin(a)) * (0.9 + 0.8 * sorte(k, seed, s))
            b.cristal(o, v3(math.cos(a) * 0.7, 1, math.sin(a) * 0.7), L, L * 0.15, corGema(g, k + 10, seed), luzGema(k + 10, seed), None, 5, 0.3, 0, 0.12, seed + k, 1.0, 0.3)
        for k in range(b.lados(4, 3, 1)):
            a = k * 1.7 + s
            w = 0.8 + 0.5 * sorte(k, s, seed)
            b.pedra(v3(lado * (vao / 2 + 1.0) + math.cos(a) * 1.1, 0.05, math.sin(a) * 1.0), (w * 1.2, w * 0.55, w), rocha(seed + k, musgo=0.4), seed + k * 5 + s, 9)
        b.halo((lado * (vao / 2 + 0.6), 2.2, 0), 2.6, 0.8)
    b.halo((0, H * 0.86, 0), 2.8, 0.7)
    b.info.update(tronco=round(vao / 2 + 2.2, 2), vao=vao, copa=round(vao / 2 + 2.6, 2), luz=dict(raio=8.5, forca=0.9, tom=lumes.index(g['lume'])))


def agulha(b, base, eixo, w, h, raiz, bico, brilho, lados, seed):
    d = uni(eixo)
    lado = uni(np.cross(d, v3(0, 0, 1) if abs(d[2]) < 0.9 else v3(1, 0, 0)))
    outro = np.cross(lado, d)
    fase = sorte(seed, 3) * math.tau
    roda = [b.ponto(base - d * w * 0.3 + (lado * math.cos(math.tau * s / lados + fase) + outro * math.sin(math.tau * s / lados + fase)) * w * (0.86 + 0.28 * sorte(s, seed, 4))) for s in range(lados)]
    topo = b.ponto(base + d * h + (lado * (sorte(seed, 5) - 0.5) + outro * (sorte(seed, 6) - 0.5)) * w * 0.5)
    for s in range(lados):
        claro = tom(bico, 0.8 + 0.4 * sorte(s, seed, 7))
        b.poli([roda[s], topo, roda[(s + 1) % lados]], [raiz, claro, raiz], [0.0, brilho, 0.0])


def geodo(b, tema='rosa', R=5.6, seed=1, boca=52.0, dentes=1.0, baixa=0.34, fatia=False):
    g = gemas[tema]
    b.lume = g['lume']
    na, ne = (b.lados(16, 10, 8), b.lados(8, 5, 4)) if fatia else (b.lados(26, 16, 10), b.lados(13, 8, 5))
    cy = R * baixa
    olho = uni(v3(0, 0.12 if not fatia else 1.05, 1))
    ex = uni(np.cross(v3(0, 1, 0.001), olho))
    ey = np.cross(olho, ex)
    abre = math.radians(boca)
    esp = 0.13 * R
    alonga = v3(1.0, 0.92, 1.12)

    def raio(d, fora=True): return R * (1 + 0.10 * ruido(d[0] * 1.7, d[1] * 1.7, d[2] * 1.7, seed) + 0.045 * ruido(d[0] * 4.1, d[1] * 4.1, d[2] * 4.1, seed + 3)) if fora else (R - esp) * (1 + 0.06 * ruido(d[0] * 1.7, d[1] * 1.7, d[2] * 1.7, seed))

    def direcao(i, s, borda):
        f = borda + (math.pi - borda) * (i / ne) ** 0.92
        a = math.tau * s / na
        if i == 0: f += 0.16 * ruido(math.cos(a) * 2.1, math.sin(a) * 2.1, seed, 5) + 0.07 * (s % 2)
        return uni(olho * math.cos(f) + (ex * math.cos(a) + ey * math.sin(a)) * math.sin(f))

    def anel(i, fora):
        ids = []
        for s in range(na):
            d = direcao(i, s, abre)
            p = d * raio(d, fora) * alonga + v3(0, cy, 0)
            ids.append(b.ponto(p))
        return ids

    fora_, dentro = [anel(i, True) for i in range(ne)], [anel(i, False) for i in range(ne)]
    fundoF, fundoD = -olho * raio(-olho) * alonga + v3(0, cy, 0), -olho * raio(-olho, False) * alonga + v3(0, cy, 0)
    casca_ = rocha(seed, musgo=0.75)
    b.liga(fora_, casca_, 0.0, None, 0, False)
    b.tampa(fora_[-1], casca_, 0.0, None, False, fundoF)
    escuro = mistura(c_(g['fundo']), 'DeepBlack', 0.25)
    b.liga(dentro, lambda u, v, p, nn: mistura(escuro, c_(g['fundo']), 0.6 * mancha(p, 0)), 0.0, None, 0, True)
    b.tampa(dentro[-1], escuro, 0.0, None, True, fundoD)
    camadas = [fora_[0]]
    cortes = (0.24, 0.42, 0.66) if b.nivel == 0 else (0.45,) if b.nivel == 1 else ()
    for t in cortes: camadas.append([b.ponto((b.p[i] - b.origem) * (1 - t) + (b.p[j] - b.origem) * t + olho * R * 0.012 * math.sin(t * 9)) for i, j in zip(fora_[0], dentro[0])])
    camadas.append(dentro[0])
    faixas = [c_(q) for q in g['faixas']]
    for i in range(len(camadas) - 1): b.liga([camadas[i], camadas[i + 1]], ('CavernRock' if i == 0 and len(camadas) > 3 else faixas[(i - 1) % 4 if len(camadas) > 3 else 2]), 0.0 if i == 0 else 0.015 if i < 3 else 0.12, None, 0, True)
    meio_, ponta_ = c_(g['meio']), c_(g['ponta'])
    raiz = mistura(escuro, 'DeepBlack', 0.3)
    total = b.lados(170, 60, 0) if fatia else b.lados(860, 300, 90)
    vao_ = math.sqrt(4 * math.pi / max(1, total)) * (R - esp)
    for k in range(total):
        y = 1 - 2 * (k + 0.5) / total
        r = math.sqrt(1 - y * y)
        a = k * ouro
        d = uni(olho * y + (ex * math.cos(a) + ey * math.sin(a)) * r)
        d = uni(d + v3(sorte(k, seed, 1) - 0.5, sorte(k, seed, 2) - 0.5, sorte(k, seed, 3) - 0.5) * vao_ / R * 0.55)
        f = math.acos(max(-1, min(1, d @ olho)))
        if f < abre + 0.1: continue
        p = d * raio(d, False) * alonga + v3(0, cy, 0)
        if p[1] < -0.2 and not fatia: continue
        borda = 0.35 + 0.65 * sobe(abre + 0.08, abre + 0.5, f)
        rente = 1.0 if fatia else 1 - 0.5 * sobe(1.6, 0.2, p[1])
        w = vao_ * (0.62 + 0.22 * sorte(k, seed, 4)) * (0.6 + 0.4 * borda)
        h = w * (0.95 + 1.15 * sorte(k, seed, 5) ** 1.6) * borda * rente * dentes
        eixo = uni(-d + v3(sorte(k, 1) - 0.5, sorte(k, 2) - 0.4, sorte(k, 3) - 0.5) * 0.7)
        vivo = sorte(k, seed, 8)
        agulha(b, p, eixo, w, h, raiz, mistura(meio_, ponta_, 0.25 + 0.75 * vivo), 0.05 + 0.3 * vivo ** 3, b.lados(6, 4, 3) if not fatia else b.lados(5, 3, 3), k + seed * 1000)
    grandes = b.lados(16, 9, 0) if fatia else b.lados(74, 40, 14)
    for k in range(grandes):
        y = 1 - 2 * (k + 0.5) / grandes
        r = math.sqrt(1 - y * y)
        a = k * ouro + 1.1
        d = uni(olho * y + (ex * math.cos(a) + ey * math.sin(a)) * r)
        f = math.acos(max(-1, min(1, d @ olho)))
        if f < abre + 0.36: continue
        p = d * raio(d, False) * alonga + v3(0, cy, 0)
        if p[1] < -0.25 and not fatia: continue
        baixo = 0.0 if fatia else sobe(1.7, 0.2, p[1])
        if baixo > 0.6 and abs(p[0]) < R * 0.42: continue
        fundo = (f - abre) / (math.pi - abre)
        irmaos = 1 if b.nivel or fatia else 1 + round(2.4 * sorte(k, seed, 12))
        for i in range(irmaos):
            q = k * 7 + i
            L = R * (0.15 + 0.27 * fundo * (0.35 + 0.9 * sorte(q, seed))) * dentes * (1 - 0.5 * baixo) * (1.0 if i == 0 else 0.55)
            eixo = uni(-d + v3(sorte(q, 1) - 0.5, sorte(q, 2) - 0.3, sorte(q, 3) - 0.5) * (0.75 if i == 0 else 1.25))
            b.cristal(p - eixo * L * 0.12, eixo, L, L * (0.13 + 0.06 * sorte(q, seed, 4)), corGema(g, q, seed), luzGema(q, seed, q % 5 == 0), None, 6 if b.nivel == 0 else 4, 0.3, sorte(q, 5), 0.12, seed + q, 1.0, L * 0.06)
    for k in range(b.lados(7, 4, 0)):
        a = k * ouro + seed
        r = R * (1.05 + 0.3 * sorte(k, seed, 7))
        q = v3(math.cos(a) * r, 0, math.sin(a) * r)
        if uni(q) @ v3(0, 0, 1) > 0.55: continue
        s = R * (0.1 + 0.08 * sorte(k, seed, 8))
        b.pedra(q + v3(0, s * 0.2, 0), (s * 1.3, s * 0.8, s), rocha(seed + k, musgo=0.6), seed * 3 + k, 9)
    if b.nivel == 0:
        nl, nn_ = 12, 6
        pts, tri = [], []
        for casco_, sentido in ((True, 1), (False, -1)):
            base = len(pts)
            for i in range(nn_ + 1):
                for s in range(nl):
                    f = abre + 0.05 + (math.pi - abre - 0.05) * i / nn_
                    aa = math.tau * s / nl
                    d = uni(olho * math.cos(f) + (ex * math.cos(aa) + ey * math.sin(aa)) * math.sin(f))
                    pts.append(b.mundo(d * (raio(d, casco_) * (1.0 if casco_ else 0.93)) * alonga + v3(0, cy, 0)))
            for i in range(nn_):
                for s in range(nl):
                    q = (base + i * nl + s, base + i * nl + (s + 1) % nl, base + (i + 1) * nl + (s + 1) % nl, base + (i + 1) * nl + s)
                    t = [(q[0], q[1], q[2]), (q[0], q[2], q[3])]
                    tri += t if sentido > 0 else [x[::-1] for x in t]
        meio = nl * (nn_ + 1)
        for s in range(nl):
            q = (s, meio + s, meio + (s + 1) % nl, (s + 1) % nl)
            tri += [(q[0], q[1], q[2]), (q[0], q[2], q[3])]
        P = np.array(pts)
        certo = []
        for t in tri:
            n = np.cross(P[t[1]] - P[t[0]], P[t[2]] - P[t[0]])
            c = P[list(t)].mean(axis=0) - v3(0, cy, 0)
            dentroFace = all(i >= meio for i in t)
            quer = -1 if dentroFace else 1
            if len({i >= meio for i in t}) == 2: certo.append(t if n @ olho > 0 else t[::-1])
            else: certo.append(t if (n @ c) * quer > 0 else t[::-1])
        b.malhas.append((pts, certo))
    b.halo(v3(0, cy + R * 0.1, 0) - olho * R * 0.25, R * 0.7, 0.8)
    b.halo(v3(0, cy, 0) + olho * R * 0.75, R * 0.8, 0.5)
    b.info.update(tronco=round(R * 1.02, 2), copa=round(R * 1.12, 2), luz=dict(raio=round(R * 1.7, 2), forca=0.95, tom=lumes.index(g['lume'])))


def geodoSolto(b, tema='rosa', seed=1, lista=((1.15, 0, 0, 0, 60), (0.75, 1.75, 0.75, 70, 72))):
    for i, (R, x, z, yaw, boca) in enumerate(lista):
        with b.em((x, 0, z), yaw): geodo(b, tema, R, seed + i, boca, 1.25, 0.42, True)
    b.malhas.clear()
    b.halos = b.halos[::2]
    for R, x, z, yaw, boca in lista: b.casco([v3(x, R * 0.42, z) + v3(math.cos(t) * math.sin(f), math.cos(f) * 0.9, math.sin(t) * math.sin(f)) * R for f in (0.9, 1.5, 2.4) for t in [math.tau * s / 7 for s in range(7)]])
    g = gemas[tema]
    b.info.update(tronco=round(lista[0][0] * 1.05, 2), copa=round(max(math.hypot(q[1], q[2]) + q[0] for q in lista), 2), luz=dict(raio=3.4, forca=0.6, tom=lumes.index(g['lume'])))


def veio(b, tema='ciano', seed=1, W=2.4, n=11):
    g = gemas[tema]
    b.lume = g['lume']
    n = b.lados(n, n - 4, 4)
    for k in range(n):
        x = -W / 2 + W * (k + 0.5) / n
        y = 0.35 * math.sin(x * 1.7 + seed) + 0.25 * (sorte(k, seed) - 0.5)
        L = 0.3 + 0.75 * sorte(k, seed, 1) * math.sin(math.pi * (k + 0.5) / n)
        b.cristal((x, y, -0.12), (0.5 * (sorte(k, 2) - 0.5), 0.35 * (sorte(k, 3) - 0.35), 1), L, L * 0.17 + 0.03, corGema(g, k, seed), luzGema(k, seed, k % 3 == 0), None, 5, 0.32, 0, 0.14, seed + k, 1.0, 0.15)
    b.halo((0, 0, 0.4), W * 0.5, 0.5)
    b.info.update(luz=dict(raio=3.0, forca=0.45, tom=lumes.index(g['lume'])))


modelosCristais = {}
for tema in gemas:
    modelosCristais['cristal_p_%s' % tema] = (aglomerado, dict(tema=tema, H=0.85, seed=2 + len(tema), n=6, lascas=4), dict(niveis=(0, 1)))
    modelosCristais['cristal_m_%s' % tema] = (aglomerado, dict(tema=tema, H=2.5, seed=5 + len(tema), n=9), dict())
    modelosCristais['cristal_g_%s' % tema] = (aglomerado, dict(tema=tema, H=6.4, seed=11 + len(tema), n=13, lascas=14), dict())
modelosCristais['cristal_l_ciano'] = (aglomerado, dict(tema='ciano', H=3.6, seed=31, n=11), dict())
modelosCristais['cristal_l_rosa'] = (aglomerado, dict(tema='rosa', H=3.6, seed=37, n=11), dict())
modelosCristais['geodo_g_rosa'] = (geodo, dict(tema='rosa', R=6.2, seed=1), dict(luz=0.55))
modelosCristais['geodo_g_violeta'] = (geodo, dict(tema='violeta', R=5.0, seed=5, boca=58.0), dict(luz=0.55))
modelosCristais['geodo_g_ciano'] = (geodo, dict(tema='ciano', R=7.4, seed=9, boca=48.0), dict(luz=0.55))
modelosCristais['geodo_p_rosa'] = (geodoSolto, dict(), dict(luz=0.55))
modelosCristais['geodo_p_violeta'] = (geodoSolto, dict(tema='violeta', seed=8, lista=((1.55, 0, 0, 20, 64), (0.7, -1.9, 0.9, 310, 70))), dict(luz=0.55))
modelosCristais['geodo_p_ciano'] = (geodoSolto, dict(tema='ciano', seed=14, lista=((0.95, 0, 0, 340, 66),)), dict(luz=0.55))
modelosCristais['arco_rosa'] = (arco, dict(), dict())
modelosCristais['arco_violeta'] = (arco, dict(tema='violeta', H=12.0, seed=6, vao=8.5), dict())
modelosCristais['veio_ciano'] = (veio, dict(), dict(niveis=(0, 1), chao=False))
modelosCristais['veio_rosa'] = (veio, dict(tema='rosa', seed=4), dict(niveis=(0, 1), chao=False))


if __name__ == '__main__':
    alvo = pedido()
    modelos.clear()
    modelos.update(modelosCristais)
    lista = [n for n in modelos if not alvo or any(n.startswith(a) for a in alvo)]
    modela(lista)
    fotos([n for n in lista if not n.startswith('veio')], 'c', 180.0)
    if 'geodo_g_rosa' in feitos and comFoto:
        cena()
        objeto('geodo_g_rosa', 'perto', (0, 0, 0), 180)
        gente(1.2, -4.0)
        foto('shots/c_dentro.png', (0.8, 1.7, -9.5), (0, 2.4, 0), 60, (1300, 760))
        foto('shots/c_fundo.png', (0.3, 1.7, -3.2), (0, 2.2, 3), 75, (1300, 760))
