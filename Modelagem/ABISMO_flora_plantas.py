from ABISMO_flora_fungos import *


def casca(claro, escuro, H, seed, lados, musgo=0.8, alto=0.3):
    def pinta(u, v, c, nn):
        faixa = 0.5 + 0.5 * math.cos(math.tau * v * 3 + 0.6)
        q = mistura(claro, escuro, 0.1 + 0.45 * faixa + 0.18 * sorte(round(v * lados), round(u * 14), seed))
        return mistura(q, 'CavernMoss' if sorte(c[0], c[2], seed) > 0.4 else 'CavernMossDark', musgo * sobe(H * alto, 0.0, c[1] + H * 0.08 * ruido(c[0] * 1.3, c[1], c[2] * 1.3, seed)) * (0.7 + 0.5 * max(0, nn[1])))
    return pinta


def tronco(b, pontos, raios, lados, cor, torce=1.6, gomo=0.2, n=None, balanco=0.0, H=6.0, topo=True, seed=1, raiz=0.0):
    n = n or b.lados(12, 6, 3)
    linha = curva(pontos, n)
    q = quadros(linha)
    rodas = []
    for i in range(n):
        t = i / (n - 1)
        r = rampa(raios, t)
        y = linha[i][1]
        abre = raiz * max(0.0, 1 - max(0.0, y) / (H * 0.16)) ** 2
        fase = torce * t * math.tau
        rodas.append(b.anel(q[i], lambda s, r=r, fase=fase, abre=abre: r * (1 + gomo * math.cos(math.tau * s * 3 + fase) + 0.4 * gomo * math.cos(math.tau * s * 7 - fase + seed) + abre * (0.35 + 0.9 * max(0, math.cos(math.tau * s * 5 / 2 + seed)) ** 2)), lados, 0, 1, (balanco * max(0, y / H) ** 1.6, 0)))
    b.liga(rodas, (lambda u, v, p, nn: carvao(p)) if b.queimado else cor)
    if topo: b.tampa(rodas[-1], (lambda u, v, p, nn: carvao(p)) if b.queimado else cor, 0.0, None, False, q[-1][0], (1, 0), (balanco, 0))
    return linha, q


def fioFolhas(b, a, comp, lume, cor, seed, balanco, larg=0.085, curvaX=(0, 0, 0), passos=6, brilho=1.0):
    pts = []
    for i in range(passos + 1):
        t = i / passos
        pts.append(v3(a) + v3(curvaX) * (t * t) - v3(0, comp * t, 0) + v3(0.05 * math.sin(t * 5 + seed), 0, 0.05 * math.cos(t * 4 + seed * 2)) * t)
    ang = sorte(seed, 1) * math.pi
    larguras = lambda u: larg * (0.45 + 0.75 * (0.5 + 0.5 * math.cos(u * passos * math.pi))) * (1.0 - 0.55 * u)
    b.fita(pts, larguras, cor, (lambda u, v, p, nn: brilho * (0.04 + 0.85 * u ** 2.2)), lume, lambda u: v3(math.cos(ang + u), 0, math.sin(ang + u)), True, lambda t: (balanco * (1 + 1.4 * t), 0.0))


def fitao(b, pts, lado, largura, cor, brilho, seed, move):
    passos = len(pts) - 1
    esq, dir_ = [], []
    for i, p in enumerate(pts):
        u = i / passos
        w = largura(u)
        torce = v3(0, 0, 0) + lado
        esq.append(p - torce * w * (0.72 + 0.56 * sorte(i, seed, 1)))
        dir_.append(p + torce * w * (0.72 + 0.56 * sorte(i, seed, 2)))
    for i in range(passos):
        u0, u1 = i / passos, (i + 1) / passos
        f = 0.9 + 0.2 * sorte(i, seed, 3)
        c0, c1 = tom(cor(u0), f), tom(cor(u1), f)
        g0, g1 = brilho(u0), brilho(u1)
        if i == passos - 1: b.face([esq[i], dir_[i], pts[-1]], [c0, c0, c1], [g0, g0, g1], None, 0, True, move((u0 + u1) / 2))
        else: b.face([esq[i], dir_[i], dir_[i + 1], esq[i + 1]], [c0, c0, c1, c1], [g0, g0, g1, g1], None, 0, True, move((u0 + u1) / 2))


def salgueiro(b, H=8.5, seed=1, abre=3.6, fios=74, tema='anil'):
    b.lume = 'LumeCyan'
    rng = random.Random(seed)
    lados = b.lados(10, 7, 5)
    cor = casca('OldBone', 'CavernRockLight', H, seed, lados)
    bal = 0.03 * H
    a0 = rng.random() * 6
    d = v3(math.cos(a0), 0, math.sin(a0))
    r = H * 0.05
    meio = v3(0, H * 0.46, 0) + d * H * 0.07
    tronco(b, [(0, -0.9, 0), (0, 0, 0), tuple(d * -H * 0.06 + v3(0, H * 0.2, 0)), tuple(meio)], [(0, r * 1.35), (0.25, r * 1.15), (0.6, r * 0.85), (1, r * 0.8)], lados, cor, 0.9, 0.2, b.lados(11, 6, 3), bal, H, True, seed, 1.0)
    galhos = []
    n = 5
    for k in range(n):
        a = a0 + math.tau * k / n + 0.5 * (sorte(k, seed) - 0.5)
        f = v3(math.cos(a), 0, math.sin(a))
        sobe_ = H * (0.27 + 0.11 * sorte(k, seed, 2))
        vai = abre * (0.62 + 0.4 * sorte(k, seed, 3))
        pts = [meio - v3(0, H * 0.03, 0), meio + f * vai * 0.22 + v3(0, sobe_ * 0.55, 0), meio + f * vai * 0.62 + v3(0, sobe_ * 0.98, 0), meio + f * vai + v3(0, sobe_ * 0.78, 0)]
        linha, _ = tronco(b, [tuple(p) for p in pts], [(0, r * 0.62), (0.4, r * 0.42), (1, r * 0.1)], b.lados(6, 4, 3), cor, 0.7, 0.14, b.lados(8, 5, 3), bal, H, True, seed + k)
        galhos.append(linha)
        for j in range(2 if b.nivel < 2 else 0):
            t = 0.45 + 0.28 * j
            i = int(t * (len(linha) - 1))
            lado = gira(f, (0, 1, 0), 48 * (1 if (j + k) % 2 else -1))
            q = linha[i]
            c = vai * 0.5
            sub, _ = tronco(b, [tuple(q), tuple(q + lado * c * 0.5 + v3(0, c * 0.32, 0)), tuple(q + lado * c + v3(0, c * 0.1, 0))], [(0, r * 0.26), (1, r * 0.07)], b.lados(5, 4), cor, 0.4, 0.1, b.lados(5, 3), bal, H, True, seed + k * 3 + j)
            galhos.append(sub)
    b.casco([v3(math.cos(math.tau * s / 7) * r * f, y, math.sin(math.tau * s / 7) * r * f) + (d * -H * 0.02 if y > 0 else 0) for s in range(7) for y, f in ((-0.5, 1.7), (H * 0.46, 1.05))])
    b.info.update(tronco=round(r * 2.1, 2), copa=round(abre * 1.05, 2), luz=dict(raio=round(abre * 1.7, 2), forca=0.75, tom=lumes.index('LumeCyan')))
    if b.queimado: return
    if b.nivel < 2:
        topo = meio + v3(0, H * 0.47, 0)
        escuro, claro = mistura('VeilBlue', 'CavernMossDark', 0.62), mistura('VeilBlue', 'LumeCyan', 0.62)
        panos = b.lados(30, 15)
        for k in range(panos):
            a = a0 + math.tau * k / panos + 0.35 * (sorte(k, seed, 21) - 0.5)
            camada = k % 3
            f = v3(math.cos(a), 0, math.sin(a))
            longe = abre * ((1.0, 0.78, 0.55)[camada] + 0.16 * sorte(k, seed, 22))
            alto = topo[1] + H * (0.03 * camada - 0.05 * sorte(k, seed, 23))
            fim = max(1.1, H * ((0.2, 0.3, 0.4)[camada] + 0.16 * sorte(k, seed, 24)))
            guia = curva([tuple(topo + f * longe * 0.08 + v3(0, alto - topo[1] - H * 0.02, 0)), tuple(v3(topo[0], alto + H * 0.012, topo[2]) + f * longe * 0.52), tuple(v3(topo[0], alto - H * 0.1, topo[2]) + f * longe * 0.94), tuple(v3(topo[0], (alto * 0.45 + fim * 0.55), topo[2]) + f * longe * 1.06), tuple(v3(topo[0], fim, topo[2]) + f * longe * 1.02)], b.lados(9, 6))
            largo = (0.36 + 0.16 * sorte(k, seed, 25)) * (H / 8.5) * b.lados(1.0, 1.7)
            fitao(b, guia, v3(-f[2], 0, f[0]), lambda u: largo * (0.35 + 0.75 * math.sin(math.pi * min(1.0, 0.12 + u * 0.88)) ** 0.8), lambda u: mistura(escuro, claro, sobe(0.1, 0.95, u)), lambda u: 0.03 + 0.42 * sobe(0.35, 1.0, u) ** 1.6, seed * 50 + k, lambda u: (bal * (0.3 + 0.9 * u), 0))
    total = b.lados(round(fios * 0.6), 18, 0)
    for k in range(total):
        g = galhos[k % len(galhos)]
        t = 0.3 + 0.7 * ((k * 0.618) % 1)
        x = t * (len(g) - 1)
        i = min(int(x), len(g) - 2)
        p = g[i] + (g[i + 1] - g[i]) * (x - i)
        fora = p - meio
        fora = uni(v3(fora[0], 0, fora[2]))
        comp = min(p[1] - 0.9, H * (0.26 + 0.34 * sorte(k, seed, 7)))
        fioFolhas(b, p + v3(0.12 * (sorte(k, 3) - 0.5), 0.02, 0.12 * (sorte(k, 5) - 0.5)), comp, 'LumeCyan' if k % 5 else 'LumeWhite', mistura('VeilBlue', 'LumeCyan', 0.25 + 0.5 * sorte(k, seed)), seed + k, bal * 0.9, (0.1 if b.nivel == 0 else 0.2) * (H / 8.5) ** 0.5, tuple(fora * 0.25), b.lados(7, 4))
    if b.nivel == 2:
        eixo = meio * v3(1, 0, 1)
        escuro, claro = mistura('VeilBlue', 'CavernMossDark', 0.62), mistura('VeilBlue', 'LumeCyan', 0.62)
        gomos = 11
        for k in range(gomos):
            a, meia = a0 + math.tau * k / gomos, math.pi / gomos * 1.12
            fim = H * (0.24 + 0.24 * sorte(k, seed, 24))
            longe = abre * (0.86 + 0.26 * sorte(k, seed, 22))
            linhas = []
            for f, y, w in ((0.1, H * 0.985, 1.0), (0.62, H * 0.95, 1.0), (1.0, H * 0.78, 1.0), (1.06, H * 0.5, 0.94)): linhas.append([eixo + v3(math.cos(a + l * meia * w), 0, math.sin(a + l * meia * w)) * longe * f + v3(0, y, 0) for l in (-1, 1)])
            bico = eixo + v3(math.cos(a), 0, math.sin(a)) * longe * 1.02 + v3(0, fim, 0)
            tons_ = [mistura(escuro, claro, q) for q in (0.05, 0.12, 0.45, 0.8, 1.0)]
            luzes_ = (0.02, 0.03, 0.1, 0.28, 0.42)
            for i in range(3):
                quina = [linhas[i][0], linhas[i][1], linhas[i + 1][1], linhas[i + 1][0]]
                b.face(quina[::-1], [tons_[i + 1], tons_[i + 1], tons_[i], tons_[i]], [luzes_[i + 1], luzes_[i + 1], luzes_[i], luzes_[i]], None, 0, i == 2, (bal, 0))
            b.face([bico, linhas[3][1], linhas[3][0]], [tons_[4], tons_[3], tons_[3]], [luzes_[4], luzes_[3], luzes_[3]], None, 0, True, (bal, 0))
    else:
        for k in range(b.lados(26, 12)):
            g = galhos[k % len(galhos)]
            p = g[min(len(g) - 1, 2 + int(sorte(k, seed, 9) * (len(g) - 2)))]
            s_ = 0.42 + 0.4 * sorte(k, 2)
            a = k * ouro
            for j in range(3):
                an = a + j * 2.1
                f = v3(math.cos(an), 0.35, math.sin(an)) * s_
                w = v3(-math.sin(an), 0, math.cos(an)) * s_ * 0.3
                b.face([p, p + f * 0.55 + w, p + f, p + f * 0.55 - w], mistura('VeilBlue', 'CavernMoss', 0.45 + 0.3 * sorte(k, j)), [0.0, 0.05, 0.35, 0.05], 'LumeCyan', 0, True, (bal, 0))
    b.halo(d * H * 0.07 + v3(0, H * 0.5, 0), abre * 1.15, 0.75)


def candeia(b, H=6.8, seed=1, abre=2.6, n=6):
    b.lume = 'TorchGlow'
    lados = b.lados(10, 7, 5)
    cor = casca('BirchBark', 'BarkGray', H, seed, lados, 0.85, 0.28)
    bal = 0.018 * H
    r = H * 0.045
    a0 = seed * 1.31
    d = v3(math.cos(a0), 0, math.sin(a0))
    meio = v3(0, H * 0.42, 0) + d * H * 0.04
    tronco(b, [(0, -0.8, 0), (0, 0, 0), tuple(d * -H * 0.05 + v3(0, H * 0.18, 0)), tuple(meio)], [(0, r * 1.5), (0.25, r * 1.2), (0.6, r * 0.86), (1, r * 0.82)], lados, cor, 1.3, 0.24, b.lados(11, 6, 3), bal, H, True, seed, 1.1)
    b.casco([v3(math.cos(math.tau * s / 7) * r * f, y, math.sin(math.tau * s / 7) * r * f) for s in range(7) for y, f in ((-0.5, 1.7), (H * 0.42, 1.1))])
    b.info.update(tronco=round(r * 2.2, 2), copa=round(abre * 1.05, 2), luz=dict(raio=round(abre * 1.9, 2), forca=0.8, tom=lumes.index('TorchGlow')))
    pontas = []
    for k in range(n):
        a = a0 + math.tau * k / n + 0.35 * (sorte(k, seed) - 0.5)
        f = v3(math.cos(a), 0, math.sin(a))
        vai = abre * (0.6 + 0.42 * sorte(k, seed, 3))
        alto = H * (0.42 + 0.15 * sorte(k, seed, 5))
        pts = [meio - v3(0, H * 0.03, 0), meio + f * vai * 0.55 + v3(0, alto * 0.14, 0), meio + f * vai * 0.98 + v3(0, alto * 0.48, 0), meio + f * vai * 0.9 + v3(0, alto, 0)]
        linha, _ = tronco(b, [tuple(p) for p in pts], [(0, r * 0.66), (0.5, r * 0.4), (1, r * 0.18)], b.lados(6, 4, 3), cor, 0.8, 0.16, b.lados(8, 5, 3), bal, H, True, seed + k)
        pontas.append((linha[-1], uni(linha[-1] - linha[-2]), 1.0))
        for j in range(2 if b.nivel < 2 else 1):
            i = max(1, int((0.45 + 0.27 * j) * (len(linha) - 1)))
            lado = gira(f, (0, 1, 0), 62 * (1 if (j + k) % 2 else -1))
            q, c = linha[i], vai * (0.42 - 0.08 * j)
            sub, _ = tronco(b, [tuple(q), tuple(q + lado * c * 0.75 + v3(0, c * 0.2, 0)), tuple(q + lado * c * 0.9 + v3(0, c * 1.15, 0))], [(0, r * 0.3), (1, r * 0.13)], b.lados(5, 4, 3), cor, 0.4, 0.1, b.lados(6, 4, 3), bal, H, True, seed + k * 3 + j)
            pontas.append((sub[-1], v3(0, 1, 0), 0.78))
    if b.queimado: return
    for k, (p, t, escala) in enumerate(pontas):
        g = 0.115 * escala * (H / 6.8) ** 0.5 * (1.0 if b.nivel == 0 else 1.25 if b.nivel == 1 else 1.7)
        t = uni(t * 0.4 + v3(0, 1, 0))
        n2 = b.lados(6, 4, 4)
        x = uni(np.cross(t, v3(0, 0, 1)))
        z = np.cross(x, t)
        perfil = [(0.55, 0.0), (1.0, 0.7), (0.86, 1.5), (0.42, 2.4)] if b.nivel == 0 else [(0.7, 0.0), (1.0, 1.0)]
        rodas = [[b.ponto(p + (x * math.cos(math.tau * s / n2) + z * math.sin(math.tau * s / n2)) * g * f + t * g * h, (bal, 0)) for s in range(n2)] for f, h in perfil]
        b.liga(rodas, lambda u, v, q, nn: mistura('Flash', 'TorchGlow', 0.25 + 0.3 * u), lambda u, v, q, nn: 1.0 - 0.12 * u, 'TorchGlow')
        b.tampa(rodas[-1], 'Flash', 1.0, 'TorchGlow', False, p + t * g * 3.4, (1, 0), (bal, 0))
        if b.nivel == 0:
            for s in range(4):
                an = math.tau * (s + 0.5) / 4
                f = x * math.cos(an) + z * math.sin(an)
                w = np.cross(t, f)
                b.face([p + f * g * 0.45 - w * g * 0.5 - t * g * 0.2, p + f * g * 1.55 + t * g * 1.0, p + f * g * 0.45 + w * g * 0.5 - t * g * 0.2], mistura('CavernMoss', 'CavernGrassTip', 0.35), [0.0, 0.25, 0.0], 'TorchGlow', 0, True, (bal, 0))
        if b.nivel < 2:
            for j in range(b.lados(5, 2)):
                an = j * ouro + k
                q = p - t * g * (0.6 + 1.9 * j / 5)
                s_ = (0.24 + 0.14 * sorte(k, j)) * (H / 6.8) ** 0.5
                f = v3(math.cos(an), -0.1 + 0.3 * sorte(j, k), math.sin(an)) * s_
                w = v3(-math.sin(an), 0, math.cos(an)) * s_ * 0.32
                b.face([q, q + f * 0.5 + w, q + f, q + f * 0.5 - w], mistura('CavernMoss', 'CavernMossDark', 0.7 * sorte(k, j, 2)), [0.0, 0.0, 0.12, 0.0], 'TorchGlow', 0, True, (bal, 0))
        if k % 3 == 0: b.halo(p + t * g * 1.5, g * 7.5, 0.8)


def seca(b, H=7.0, seed=1, abre=2.4):
    b.lume = 'LumeViolet'
    lados = b.lados(9, 6, 4)
    cor = casca(('OldBone'), 'GhostWood', H, seed, lados, 0.7, 0.24)
    r = H * 0.05
    a0 = seed * 2.1
    d = v3(math.cos(a0), 0, math.sin(a0))
    topo = v3(0, H * 0.62, 0) + d * H * 0.12
    linha, _ = tronco(b, [(0, -0.8, 0), (0, 0, 0), tuple(d * -H * 0.05 + v3(0, H * 0.26, 0)), tuple(topo), tuple(topo + v3(0, H * 0.36, 0) - d * H * 0.02)], [(0, r * 1.5), (0.2, r * 1.2), (0.6, r * 0.8), (1, r * 0.08)], lados, cor, 1.5, 0.26, b.lados(13, 7, 4), 0.02 * H, H, True, seed, 1.2)
    for k in range(b.lados(8, 6, 4)):
        t = 0.36 + 0.5 * k / 8
        i = min(len(linha) - 2, int(t * (len(linha) - 1)))
        a = a0 + k * ouro
        f = v3(math.cos(a), 0, math.sin(a))
        c = abre * (1.05 - 0.6 * (k / 8)) * (0.75 + 0.45 * sorte(k, seed))
        q = linha[i]
        g, _ = tronco(b, [tuple(q), tuple(q + f * c * 0.4 + v3(0, c * 0.05, 0)), tuple(q + f * c * 0.75 + v3(0, c * 0.42, 0)), tuple(q + f * c * 0.95 + v3(0, c * 0.95, 0))], [(0, r * 0.42), (0.5, r * 0.24), (1, r * 0.04)], b.lados(5, 4, 3), cor, 0.7, 0.12, b.lados(7, 4, 3), 0.02 * H, H, True, seed + k)
        if b.nivel < 2:
            lado = gira(f, (0, 1, 0), 55 if k % 2 else -55)
            q2 = g[len(g) // 2]
            tronco(b, [tuple(q2), tuple(q2 + lado * c * 0.3 + v3(0, c * 0.12, 0)), tuple(q2 + lado * c * 0.42 + v3(0, c * 0.45, 0))], [(0, r * 0.2), (1, r * 0.04)], b.lados(4, 3), cor, 0.3, 0.1, b.lados(5, 3), 0.02 * H, H, True, seed + k + 20)
    b.casco([v3(math.cos(math.tau * s / 7) * r * f, y, math.sin(math.tau * s / 7) * r * f) for s in range(7) for y, f in ((-0.5, 1.7), (H * 0.5, 1.0))])
    b.info.update(tronco=round(r * 2.2, 2), copa=round(abre, 2))
    if b.queimado or b.nivel == 2: return
    for k in range(b.lados(5, 3)):
        y = H * (0.18 + 0.09 * k)
        i = min(len(linha) - 1, 2 + k)
        a = a0 + k * 1.9
        aba(b, linha[i] * v3(1, 0, 1) + v3(0, linha[i][1], 0), r * 1.0, a, 0.34 + 0.2 * sorte(k, seed), 0.8, 'violeta', seed + k, 0.12, 9)


def tombado(b, L=9.0, r=0.62, tema='magenta', seed=1, R=3.2):
    t = temas[tema]
    b.lume = t['lume']
    lados = b.lados(12, 8, 5)
    pts = [(-L * 0.5, r * 0.7, 0), (-L * 0.2, r * 0.62, 0.18), (L * 0.15, r * 0.5, -0.1), (L * 0.5, r * 0.42, 0.1)]

    def pinta(u, v, c, nn):
        q = mistura(c_(t['haste']), 'BarkGray', 0.15 + 0.35 * (round(v * lados - 0.5) % 2) + 0.12 * sorte(round(v * lados), round(u * 9), seed))
        return mistura(q, 'CavernMoss' if sorte(c[0], c[2]) > 0.45 else 'CavernMossDark', 0.9 * sobe(0.25, 0.9, nn[1] + 0.35 * ruido(c[0] * 1.2, c[2] * 2, 0, seed)))

    aneis, q = b.tubo(curva(pts, b.lados(12, 6, 3)), [r * (0.78 + 0.05 * math.sin(i * 1.3)) + r * 0.45 * sobe(0.82, 1.0, i / (b.lados(12, 6, 3) - 1)) for i in range(b.lados(12, 6, 3))], lados, pinta, topo=False, ref=(0, 0, 1))
    b.tampa(aneis[-1], mistura('BarkDark', 'DeadWood', 0.4), 0.0, None, False, q[-1][0] - v3(0.35, 0, 0))
    copa = Copa(b, v3(-L * 0.5 - 0.1, r * 1.0, 0), v3(-0.93, 0.36, 0.1), R, [(0.12, 0.3), (0.45, 0.24), (0.8, 0.04), (1.0, -0.2)] if b.nivel < 2 else [(0.4, 0.26), (1.0, -0.2)], [(0.93, -0.2), (0.5, -0.02), (0.14, 0.02)], b.lados(18, 11, 7), 4, 0.12, 0.10, seed)
    lam = c_(t['lamela'])
    copa.faz(pintaCopa(b, tema, copa.lados, seed), lambda u, v, p, n: mistura(lam, c_(t['meio']), 0.4), lambda u, v, p, n: 0.05 + 0.2 * u, lambda u, v, p, n: 0.05 * u, None, t['corpo'])
    if b.nivel == 0: lamelas(copa, 26, 0.2, 0.92, 0.07, lam, lambda u: 0.5 - 0.25 * u, True, 2)
    b.casco([v3(x, y, z) for x in (-L * 0.45, 0, L * 0.5) for y, z in ((-0.2, 0.5 * r), (-0.2, -0.5 * r), (r * 1.3, 0.45 * r), (r * 1.3, -0.45 * r), (r * 0.6, r * 0.85), (r * 0.6, -r * 0.85))])
    b.casco([copa.onde(f, copa.casca(f), math.tau * s / 9) for f in (0.3, 0.75, 1.0) for s in range(9)])
    if b.nivel < 2:
        for k in range(6):
            x = -L * 0.38 + L * 0.8 * (k + 0.3) / 6
            jovem(b, 0.35 + 0.35 * sorte(k, seed), 'anil' if k % 2 else tema, seed + 50 + k, (x, r * 0.85, 0.18 * (1 if k % 2 else -1)))
    b.halos.clear()
    b.halo((-L * 0.42, 1.2, 0), R * 0.8, 0.4)
    b.info.update(tronco=round(r * 1.1, 2), comprimento=round(L, 2), copa=round(L * 0.5, 2), luz=dict(raio=4.0, forca=0.45, tom=lumes.index(t['lume'])))


def samambaia(b, H=1.0, seed=1, n=9, lume='LumeTeal', cor='CavernMoss', escura='CavernMossDark', viva='CavernGrassTip'):
    b.lume = lume
    n = b.lados(n, n - 2, 5)
    for k in range(n):
        a = math.tau * k / n + 0.45 * (sorte(k, seed) - 0.5)
        f = v3(math.cos(a), 0, math.sin(a))
        L = H * (0.95 + 0.7 * sorte(k, seed, 2))
        ergue = (0.6 if k % 2 else 0.98) + 0.36 * sorte(k, seed, 3)
        passos = b.lados(11, 6, 4)
        pts = []
        for i in range(passos + 1):
            t = i / passos
            pts.append(f * L * (0.05 + 0.92 * t ** 1.2) + v3(0, H * ergue * (math.sin(min(1.0, t * 1.2) * math.pi * 0.5) - 1.5 * max(0, t - 0.5) ** 1.6) - 0.05 * (i == 0), 0))
        lado = v3(-f[2], 0, f[0])
        mv = lambda t: (0.07 * H * t ** 1.4, 0.03 * H * t)
        haste_ = max(2, round(passos * 0.32)) + 1
        b.fita(pts[:haste_], lambda u: 0.028 * H * (1 - 0.35 * u), mistura(escura, cor, 0.4), 0.0, None, None, True, mv)
        for i in range(passos):
            t = (i + 0.5) / passos
            if t < 0.13: continue
            eixo = uni(pts[i + 1] - pts[i])
            w = L * 0.33 * (math.sin(math.pi * min(1.0, (t - 0.06) / 0.94) ** 0.66) * 0.94 + 0.07)
            raiz_, clara = mistura(escura, cor, 0.12 + 0.3 * t), mistura(cor, viva, 0.12 + 0.5 * t)
            for s in (-1, 1):
                claro = tom(clara, 0.86 + 0.26 * sorte(k, i, s, seed))
                ponta = pts[i + 1] + lado * s * w + eixo * w * 0.34 - v3(0, w * (0.12 + 0.3 * t), 0)
                b.face([pts[i] - eixo * w * 0.1, ponta, pts[i + 1]], [raiz_, claro, raiz_], [0.0, 0.05 + 0.4 * t ** 1.8, 0.0], None, 0, True, mv(t))
    if b.nivel == 0:
        for k in range(3):
            a = k * ouro + seed
            pts = [v3(math.cos(a) * 0.05, 0, math.sin(a) * 0.05) * H]
            for i in range(9):
                an = i * 0.75
                rr = 0.13 * H * (1 - i / 9)
                pts.append(v3(math.cos(a), 0, math.sin(a)) * (0.09 * H + math.sin(an) * rr) + v3(0, H * (0.62 + 0.12 * k) - math.cos(an) * rr + 0.05 * H, 0))
            b.fita(pts, lambda u: 0.05 * H * (1 - 0.5 * u), mistura(cor, 'CavernGrassTip', 0.5), lambda u, v, p, nn: 0.9 * u ** 2, None, None, True, (0.03 * H, 0))
    b.info.update(luz=dict(raio=round(H * 1.7, 2), forca=0.28, tom=lumes.index(lume)))


def musgo(b, R=1.5, seed=1, lume='LumeTeal', brotos=15):
    b.lume = lume
    n = b.lados(13, 9, 6)
    borda = [R * (0.72 + 0.4 * abs(ruido(math.cos(math.tau * s / n) * 1.6, math.sin(math.tau * s / n) * 1.6, seed))) for s in range(n)]
    rodas = []
    for f, h in ((1.0, -0.07), (0.86, 0.05), (0.55, 0.12), (0.22, 0.15)):
        rodas.append([b.ponto(v3(math.cos(math.tau * s / n) * borda[s] * f, h * (0.75 + 0.5 * sorte(s, round(f * 9), seed)), math.sin(math.tau * s / n) * borda[s] * f)) for s in range(n)])
    cor = lambda u, v, p, nn: mistura('CavernMossDark', 'CavernMoss', 0.2 + 0.8 * sorte(round(v * n), round(u * 4), seed) + 0.2 * u)
    b.liga(rodas, cor, lambda u, v, p, nn: 0.0)
    b.tampa(rodas[-1], cor, 0.0, None, False, (0, 0.17, 0))
    for k in range(b.lados(brotos, brotos // 2, 0)):
        f = math.sqrt((k + 0.5) / brotos) * 0.78
        a = k * ouro + seed
        s = int(((a / math.tau) % 1) * n) % n
        p = v3(math.cos(a) * borda[s] * f, 0.09, math.sin(a) * borda[s] * f)
        h = 0.13 + 0.16 * sorte(k, seed)
        q = p + v3(0.04 * math.sin(k), h, 0.04 * math.cos(k * 2))
        b.fita([p, q], 0.014, 'CavernGrassTip', lambda u, v, p_, nn: 0.5 * u, None, v3(math.cos(k), 0, math.sin(k)), True, lambda t: (0.02 * t, 0))
        g = 0.022 + 0.018 * sorte(k, 3)
        b.bola(q, (g, g * 1.35, g), 'LumeWhite', 1.0, None, 4, 1, 0, (0.02, 0))
    b.info.update(luz=dict(raio=round(R * 1.3, 2), forca=0.22, tom=lumes.index(lume)))


def capim(b, H=0.95, seed=1, n=13, lume='LumeTeal', espalha=0.3):
    b.lume = lume
    n = b.lados(n, n - 5, 5)
    for k in range(n):
        f = math.sqrt((k + 0.4) / n)
        a = k * ouro + seed
        o = v3(math.cos(a), 0, math.sin(a)) * espalha * f
        h = H * (1.05 - 0.45 * f) * (0.75 + 0.45 * sorte(k, seed))
        d = v3(math.cos(a), 0, math.sin(a)) * h * (0.16 + 0.42 * f * sorte(k, seed, 2))
        pts = [o - v3(0, 0.05, 0), o + d * 0.22 + v3(0, h * 0.5, 0), o + d * 0.62 + v3(0, h * 0.86, 0), o + d + v3(0, h * 0.98, 0)] if b.nivel == 0 else [o - v3(0, 0.05, 0), o + d * 0.4 + v3(0, h * 0.7, 0), o + d + v3(0, h * 0.98, 0)]
        b.fita(pts, lambda u: 0.055 * H * (1 - u) ** 0.8 + 0.002, mistura('CavernGrass', 'CavernMoss', 0.6 * sorte(k, seed, 4)), lambda u, v, p, nn: 0.85 * sobe(0.5, 1.0, u), None, lambda u, a=a: v3(math.cos(a), 0.2, math.sin(a)), True, lambda t: (0.1 * H * t ** 1.5, 0))
    b.info.update(luz=dict(raio=round(H * 1.4, 2), forca=0.16, tom=lumes.index(lume)))


def junco(b, H=2.0, seed=1, n=9, lume='LumeCyan'):
    b.lume = lume
    n = b.lados(n, n - 3, 4)
    for k in range(n):
        f = math.sqrt((k + 0.4) / n)
        a = k * ouro + seed
        o = v3(math.cos(a), 0, math.sin(a)) * 0.42 * f
        h = H * (0.62 + 0.45 * sorte(k, seed))
        d = v3(math.cos(a), 0, math.sin(a)) * h * 0.12 * (0.3 + f)
        mv = lambda t, h=h: (0.055 * h * t ** 1.5, 0)
        if k % 3 == 2:
            b.fita([o - v3(0, 0.3, 0), o + d * 0.5 + v3(0, h * 0.5, 0), o + d * 2.2 + v3(0, h * 0.86, 0)], lambda u: 0.06 * (1 - u) + 0.003, mistura('CavernGrass', 'CavernMossDark', 0.4), lambda u, v, p, nn: 0.4 * u ** 2, None, lambda u, a=a: v3(math.cos(a), 0, math.sin(a)), True, mv)
            continue
        b.tubo([o - v3(0, 0.3, 0), o + d * 0.4 + v3(0, h * 0.5, 0), o + d + v3(0, h, 0)], lambda u: 0.016 * (1.3 - 0.5 * u), 3, mistura('CavernGrass', 'CavernMoss', 0.5), lambda u, v, p, nn: 0.2 * u ** 2, None, 0, False, False, move=mv)
        c = o + d + v3(0, h, 0)
        b.tubo([c - v3(0, 0.02, 0), c + v3(0, 0.05, 0) + d * 0.02, c + d * 0.07 + v3(0, 0.2 * H / 2, 0), c + d * 0.1 + v3(0, 0.27 * H / 2, 0)], [0.016, 0.04, 0.034, 0.008], b.lados(6, 4, 3), mistura('LumeCyan', 'CavernGrass', 0.35), lambda u, v, p, nn: 0.22 + 0.5 * u, None, 0, False, True, move=(0.055 * h, 0))
    b.info.update(luz=dict(raio=1.9, forca=0.32, tom=lumes.index(lume)))


def florsino(b, H=0.62, seed=1, n=5, lume='LumeWhite', cor=('LumeWhite', 'VeilBlue', 0.35)):
    b.lume = lume
    n = b.lados(n, n - 1, 3)
    for k in range(n):
        a = k * ouro + seed
        f = math.sqrt((k + 0.3) / n)
        o = v3(math.cos(a), 0, math.sin(a)) * 0.24 * f
        h = H * (0.7 + 0.45 * sorte(k, seed))
        d = v3(math.cos(a + 0.6), 0, math.sin(a + 0.6)) * h * 0.4
        pts = [o - v3(0, 0.04, 0), o + d * 0.1 + v3(0, h * 0.55, 0), o + d * 0.4 + v3(0, h * 0.95, 0), o + d * 0.8 + v3(0, h * 0.98, 0), o + d + v3(0, h * 0.86, 0)]
        mv = lambda t, h=h: (0.08 * h * t ** 1.5, 0)
        b.fita(pts, lambda u: 0.022 * (1 - 0.5 * u), mistura('CavernMoss', 'CavernGrass', 0.5), 0.05, None, lambda u, a=a: v3(-math.sin(a + 0.6), 0, math.cos(a + 0.6)), True, mv)
        c = pts[-1]
        R = 0.075 * (0.8 + 0.5 * sorte(k, 5)) * H / 0.62
        copa = Copa(b, c, v3(0, 1, 0), R, [(0.35, 0.0), (0.72, -0.55), (0.86, -1.2), (1.15, -1.7)] if b.nivel == 0 else [(0.5, 0.0), (1.1, -1.7)], [(0.7, -1.4), (0.2, -0.2)] if b.nivel == 0 else [(0.2, -0.2)], 6 if b.nivel == 0 else 4, 3, 0.02, 0.0, seed + k, mv(1.0))
        copa.faz(c_(cor), 'LumeWhite', 1.0, lambda u, v, p, nn: 0.25 + 0.55 * u, None, None, 0.1)
        if b.nivel == 0:
            for j in range(2):
                an = a + 2 + j * 2.4
                q = v3(math.cos(an), 0, math.sin(an))
                b.fita([o, o + q * 0.09 + v3(0, 0.16 * H, 0), o + q * 0.2 + v3(0, 0.2 * H, 0)], lambda u: 0.05 * math.sin(math.pi * (0.15 + 0.85 * u)) + 0.002, mistura('CavernMoss', 'CavernMossDark', 0.4), 0.0, None, None, True, mv(0.2))
    b.info.update(luz=dict(raio=1.3, forca=0.26, tom=lumes.index(lume)))


def amora(b, seed=1, frutos=False, H=1.0):
    b.lume = 'GeodePink'
    ramos = 9
    for k in range(ramos):
        a = math.tau * k / ramos + 0.5 * (sorte(k, seed) - 0.5)
        f = v3(math.cos(a), 0, math.sin(a))
        L = 0.62 + 0.3 * sorte(k, seed, 2)
        h = H * (0.72 + 0.34 * sorte(k, seed, 3)) * (1.0 if k % 2 else 0.72)
        pts = curva([(0, -0.08, 0), tuple(f * L * 0.25 + v3(0, h * 0.7, 0)), tuple(f * L * 0.7 + v3(0, h, 0)), tuple(f * L + v3(0, h * 0.62, 0))], 7)
        if not frutos:
            b.fita(pts, lambda u: 0.04 * (1 - 0.7 * u), mistura('BarkGray', 'CavernMossDark', 0.4), 0.0, None, None, True, lambda t: (0.03 * t, 0))
            for j in range(1, 7):
                p = pts[j]
                for s in range(b.lados(4, 3, 1)):
                    an = a + s * 1.6 + j * 1.3
                    w = b.lados(0.27, 0.34, 0.5) * (1.15 - 0.35 * j / 6) * (0.75 + 0.5 * sorte(k, j, s))
                    q = v3(math.cos(an), 0.55 - 0.5 * sorte(j, s, k), math.sin(an)) * w
                    l = v3(-math.sin(an), 0.18, math.cos(an)) * w * 0.44
                    b.face([p, p + q * 0.5 + l, p + q, p + q * 0.5 - l], mistura(mistura('CavernMoss', 'CavernMossDark', 0.8 * sorte(k, j, s, 2)), 'CavernGrass', 0.45 * j / 6), [0, 0.02, 0.2, 0.02], 'LumeTeal', 0, True, (0.03, 0))
        else:
            for j in (3, 4, 5, 6):
                if sorte(k, j, seed, 8) < 0.25: continue
                p = pts[j] - v3(0, 0.07, 0) + v3(0.05 * math.cos(j * 3 + k), 0, 0.05 * math.sin(j * 3 + k))
                g = 0.062 + 0.026 * sorte(j, k)
                b.bola(p, (g, g * 1.1, g), mistura('GeodePink', 'Berry', 0.45), 0.85, None, 6, 3, 1, (0.03, 0))
    folhas = 0 if frutos else b.lados(30, 20, 9)
    for k in range(folhas):
        an = k * ouro + seed
        f = (k + 0.5) / folhas
        r = 0.08 + 0.34 * math.sqrt(f)
        p = v3(math.cos(an) * r, 0.05 + 0.5 * (1 - f) * (0.7 + 0.5 * sorte(k, seed, 4)), math.sin(an) * r)
        w = b.lados(0.3, 0.36, 0.52) * (0.8 + 0.4 * sorte(k, seed, 5))
        q = v3(math.cos(an) * 0.85, 0.75 - 0.75 * f, math.sin(an) * 0.85) * w
        l = v3(-math.sin(an), 0.12, math.cos(an)) * w * 0.42
        b.face([p, p + q * 0.5 + l, p + q, p + q * 0.5 - l], mistura('CavernMossDark', 'CavernMoss', 0.15 + 0.75 * sorte(k, seed, 6)), [0, 0.0, 0.1, 0.0], 'LumeTeal', 0, True, (0.02, 0))
    b.info.update(altura=H, tronco=0.55, copa=0.95, luz=dict(raio=2.0, forca=0.4, tom=lumes.index('GeodePink')))


def raizes(b, L=6.0, seed=1, n=7, larga=0.9, gotas_=10, folhas=0):
    b.lume = 'LumeCyan'
    n = b.lados(n, n - 2, 3)
    for k in range(n):
        a = k * ouro + seed
        f = math.sqrt((k + 0.2) / n)
        o = v3(math.cos(a), 0, math.sin(a)) * larga * 0.55 * f
        c = L * (1.0 - 0.55 * f) * (0.75 + 0.4 * sorte(k, seed))
        pts = [o + v3(0, 0.5, 0)]
        for i in range(1, 7):
            t = i / 6
            pts.append(o + v3(math.cos(a), 0, math.sin(a)) * 0.3 * math.sin(t * 2.4) + v3(0.13 * math.sin(t * 7 + k), -c * t, 0.13 * math.cos(t * 6 + k * 2)) * (1 if i else 0))
        r = 0.09 * (0.7 + 0.7 * sorte(k, seed, 2)) * (L / 6) ** 0.5
        b.tubo(curva([tuple(p) for p in pts], b.lados(9, 5, 3)), lambda u: r * (1.25 - 1.12 * u), b.lados(5, 4, 3), lambda u, v, p, nn: mistura(mistura('RootDark', 'BarkGray', 0.3 + 0.5 * sorte(round(v * 5), k)), 'CavernMossDark', 0.35 * (1 - u)), lambda u, v, p, nn: 0.5 * sobe(0.75, 1.0, u), None, 0, False, True, move=lambda t, c=c: (0.05 * c * t ** 1.3, 0))
    for k in range(b.lados(gotas_, gotas_ // 2, 0)):
        a = k * 1.9 + seed
        o = v3(math.cos(a), 0, math.sin(a)) * larga * (0.25 + 0.5 * sorte(k, seed))
        c = L * (0.25 + 0.6 * sorte(k, seed, 6))
        b.fita([o + v3(0, 0.3, 0), o - v3(0, c * 0.5, 0) + v3(0.06, 0, 0), o - v3(0, c, 0)], 0.022, 'CavernGrassTip', lambda u, v, p, nn: 0.1 + 0.4 * u, None, v3(math.cos(k), 0, math.sin(k)), True, lambda t, c=c: (0.07 * c * t, 0))
        g = 0.05
        b.bola(o - v3(0, c + g, 0), (g * 0.75, g * 1.4, g * 0.75), 'LumeWhite', 1.0, None, 5, 2, 1, (0.07 * c, 0))
    b.halo((0, -L * 0.6, 0), larga * 1.5, 0.35)
    b.info.update(altura=0.5, copa=round(larga, 2), comprimento=L)


def cortina(b, W=4.5, L=4.5, seed=1, n=17, lume='LumeTeal', flor='GeodePink'):
    b.lume = lume
    n = b.lados(n, n - 6, 6)
    for k in range(n):
        x = -W / 2 + W * (k + 0.5) / n + 0.16 * (sorte(k, seed) - 0.5)
        c = L * (0.32 + 0.68 * (0.5 + 0.5 * math.sin(k * 1.27 + seed)) ** 0.8) * (0.8 + 0.3 * sorte(k, seed, 2))
        passos = max(3, round(c / b.lados(0.42, 0.85, 1.6)))
        fundo = 0.12 + 0.2 * sorte(k, seed, 5)
        pts = [v3(x, 0.35, -0.5), v3(x, 0.06, 0.0)] + [v3(x + 0.09 * math.sin(i * 0.9 + k), -c * i / passos, fundo + 0.07 * math.sin(i + k * 1.7)) for i in range(1, passos + 1)]
        mv = lambda t, c=c: (0.05 * c * max(0, t - 0.15), 0)
        b.fita(pts, lambda u: 0.055 * (1 - 0.5 * u), mistura('RootDark', 'CavernMossDark', 0.55), 0.0, None, v3(0, 0.1, 1), True, mv)
        for i in range(1, len(pts)):
            p, t = pts[i], i / len(pts)
            for s in range(b.lados(3, 3, 2)):
                sinal = (-1, 1, 0.12)[s] * (1 if i % 2 else 0.8)
                w = b.lados(0.31, 0.5, 0.9) * (1.2 - 0.5 * t) * (0.75 + 0.5 * sorte(k, i, s))
                o = p + v3(0, 0.12 * (s - 1), 0.03 + 0.05 * s)
                q = uni(v3(0.85 * sinal, -0.75 - 0.35 * sorte(k, i, s, 4), 0.28)) * w
                l = uni(np.cross(q, v3(0.25 * (sorte(i, k, s) - 0.5), 0.12, 1))) * w * 0.33
                b.face([o, o + q * 0.42 + l, o + q, o + q * 0.42 - l], mistura(mistura('CavernMoss', 'CavernMossDark', sorte(k, i, s, 3)), 'CavernGrassTip', 0.3 * t * sorte(i, s, k)), [0, 0.03, 0.1 + 0.35 * t, 0.03], None, 0, b.nivel == 0, mv(t))
        if k % 2 == 0 and b.nivel < 2:
            p = pts[-1] - v3(0, 0.06, 0)
            for s in range(5):
                an = math.tau * s / 5 + k
                q = v3(math.cos(an) * 0.17, -0.07, 0.06 + math.sin(an) * 0.17)
                l = v3(-math.sin(an), 0, math.cos(an)) * 0.07
                b.face([p, p + q * 0.6 + l, p + q, p + q * 0.6 - l], flor, [1.0, 0.7, 0.55, 0.7], flor, 0, True, mv(1.0))
    b.halo((0, -L * 0.45, 0.3), W * 0.4, 0.3)
    b.info.update(altura=0.35, copa=round(W / 2, 2), comprimento=L)


def ninfeia(b, R=1.3, seed=1, flor=False, lume='LumeTeal', cor=('CavernMossDark', 'DeepBlue', 0.4)):
    b.lume = lume
    n = b.lados(20, 13, 8)
    corte = 0.09
    ang = [seed + math.tau * (corte / 2 + (1 - corte) * s / (n - 1)) for s in range(n)]
    verde = c_(cor)

    def arco(f, y): return [b.ponto(v3(math.cos(a) * R * f, y, math.sin(a) * R * f), (0.0, 0.03)) for a in ang]

    niveis_ = [(1.02, 0.13), (0.97, 0.035), (0.6, 0.03), (0.08, 0.02)]
    rodas = [arco(f, y) for f, y in niveis_]
    b.liga(rodas, lambda u, v, p, nn: tom(mistura(verde, 'CavernMoss', 0.25 + 0.5 * u), 0.88 + 0.24 * (round(v * n) % 2)), lambda u, v, p, nn: 0.35 * (1 - u) ** 6, None, 0, False, True)
    fora = [rodas[0], arco(0.99, -0.02), arco(0.5, -0.05)]
    b.liga(fora, mistura('FungusCapDark', verde, 0.4), lambda u, v, p, nn: 0.12, None, 0, True, True)
    if b.nivel < 2:
        for k in range(b.lados(11, 7)):
            a = seed + math.tau * (corte / 2 + (1 - corte) * (k + 0.5) / b.lados(11, 7))
            pts = [v3(math.cos(a) * R * f, 0.045 + 0.075 * sobe(0.93, 1.02, f), math.sin(a) * R * f) for f in (0.1, 0.5, 0.95)]
            b.fita(pts, lambda u: R * 0.03 * (1 - 0.55 * u), 'CavernGrassTip', lambda u, v, p, nn: 0.8 - 0.45 * u, None, v3(0, 1, 0), False, (0.0, 0.03))
    if flor:
        for camada, (m, abre, alto, L) in enumerate(((9, 1.0, 0.25, 0.36), (8, 0.68, 0.6, 0.32), (6, 0.34, 0.95, 0.27))):
            if b.nivel == 2 and camada == 1: continue
            for s in range(m):
                a = math.tau * (s + 0.5 * camada) / m + seed
                f = v3(math.cos(a), 0, math.sin(a))
                o = v3(0, 0.07, 0) + f * 0.05
                ponta = o + (f * abre + v3(0, alto, 0)) * L * R / 1.3
                w = v3(-f[2], 0, f[0]) * L * 0.24
                meio = o + (f * abre * 0.6 + v3(0, alto * 0.42, 0)) * L * R / 1.3
                b.face([o, meio + w, ponta, meio - w], mistura('GeodePink', 'White', 0.25 + 0.25 * camada), [0.85, 0.35, 0.55, 0.35], 'GeodePink', 0, True, (0.0, 0.03))
        b.bola((0, 0.16, 0), 0.06, 'Flash', 1.0, 'TorchGlow', 6, 2, 1, (0, 0.03))
        b.halo((0, 0.25, 0), 0.8, 0.5, 'GeodePink')
    b.casco([v3(math.cos(math.tau * s / 10) * R * 0.99, y, math.sin(math.tau * s / 10) * R * 0.99) for s in range(10) for y in (0.045, -0.12)])
    b.info.update(copa=R, tronco=R, luz=dict(raio=round(R * 1.5, 2), forca=0.3, tom=lumes.index(lume)))


modelosPlantas = {
    'salgueiro_a': (salgueiro, dict(), dict(queima=True)),
    'salgueiro_b': (salgueiro, dict(H=11.5, seed=6, abre=4.8, fios=92), dict(queima=True)),
    'salgueiro_c': (salgueiro, dict(H=6.0, seed=11, abre=2.6, fios=54), dict(queima=True)),
    'candeia_a': (candeia, dict(), dict(queima=True)),
    'candeia_b': (candeia, dict(H=9.2, seed=4, abre=3.4, n=7), dict(queima=True)),
    'candeia_c': (candeia, dict(H=4.6, seed=8, abre=1.8, n=5), dict(queima=True)),
    'seca_a': (seca, dict(), dict(queima=True)),
    'seca_b': (seca, dict(H=9.5, seed=5, abre=3.1), dict(queima=True)),
    'tombado_a': (tombado, dict(), dict()),
    'tombado_b': (tombado, dict(L=6.5, r=0.45, tema='violeta', seed=5, R=2.3), dict()),
    'samambaia_a': (samambaia, dict(), dict(niveis=(0, 1))),
    'samambaia_b': (samambaia, dict(H=1.55, seed=4, n=11, lume='LumeCyan'), dict(niveis=(0, 1))),
    'samambaia_c': (samambaia, dict(H=0.7, seed=7, n=8, lume='LumeViolet', cor=('AlienShellLight'), escura='AlienShell'), dict(niveis=(0, 1))),
    'musgo_a': (musgo, dict(), dict(niveis=(0, 1), chao=False)),
    'musgo_b': (musgo, dict(R=2.3, seed=5, brotos=20, lume='LumeCyan'), dict(niveis=(0, 1), chao=False)),
    'capim_a': (capim, dict(), dict(niveis=(0, 1))),
    'capim_b': (capim, dict(H=1.35, seed=5, n=15, lume='LumeCyan', espalha=0.38), dict(niveis=(0, 1))),
    'junco_a': (junco, dict(), dict(niveis=(0, 1))),
    'junco_b': (junco, dict(H=2.7, seed=6, n=11), dict(niveis=(0, 1))),
    'florsino_a': (florsino, dict(), dict(niveis=(0, 1))),
    'florsino_b': (florsino, dict(H=0.5, seed=4, n=4, lume='TorchGlow', cor=('Flash', 'TorchGlow', 0.45)), dict(niveis=(0, 1))),
    'florsino_c': (florsino, dict(H=0.8, seed=9, n=6, lume='LumeViolet', cor=('LumeViolet', 'White', 0.35)), dict(niveis=(0, 1))),
    'amora_a': (amora, dict(), dict(niveis=(0, 1))),
    'amora_frutos': (amora, dict(frutos=True), dict(niveis=(0,), chao=False)),
    'raiz_a': (raizes, dict(L=3.2, n=6, larga=0.6, gotas_=6), dict(chao=False)),
    'raiz_b': (raizes, dict(L=6.5, seed=3), dict(chao=False)),
    'raiz_c': (raizes, dict(L=12.0, seed=7, n=9, larga=1.4, gotas_=14), dict(chao=False)),
    'cortina_a': (cortina, dict(), dict(chao=False)),
    'cortina_b': (cortina, dict(W=6.5, L=7.5, seed=5, n=21, lume='LumeCyan', flor='LumeWhite'), dict(chao=False)),
    'ninfeia_a': (ninfeia, dict(), dict(chao=False)),
    'ninfeia_b': (ninfeia, dict(R=2.0, seed=3, flor=True), dict(chao=False)),
    'ninfeia_c': (ninfeia, dict(R=0.8, seed=5, lume='LumeCyan'), dict(chao=False)),
}


if __name__ == '__main__':
    alvo = pedido()
    modelos.clear()
    modelos.update(modelosPlantas)
    lista = [n for n in modelos if not alvo or any(n.startswith(a) for a in alvo)]
    modela(lista)
    pendura = [n for n in lista if n.startswith(('raiz', 'cortina'))]
    fotos([n for n in lista if n not in pendura and not n.startswith('amora')], 'p')
    if 'amora_frutos' in feitos and comFoto:
        cena()
        objeto('amora_a')
        objeto('amora_frutos')
        gente(-1.6)
        foto('shots/p_amora.png', (0.4, 1.5, -4.2), (0, 0.6, 0), 42, (1300, 760))
    if pendura and comFoto:
        cena(chao=None)
        x = 0
        for n in pendura:
            x += feitos[n][1]['copa']
            objeto(n, 'perto', (x, 0, 0), 180.0 if n.startswith('cortina') else 0.0)
            x += feitos[n][1]['copa'] + 1.2
        gente(-1.5, 0, -8)
        foto('shots/p_pendura.png', (x / 2 - 1, -4.5, -21), (x / 2 - 1, -5, 0), 38, (1300, 760))
