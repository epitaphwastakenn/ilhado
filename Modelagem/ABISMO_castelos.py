from ABISMO_sentinela import *
import ABISMO_anda

soterrado[0] = -43.5

estilos['castelo'].update(fiada=0.9, pedra=(1.2, 2.7), tinta=0.27, relevo=0.11)
estilos['forte'].update(fiada=1.0, pedra=(1.3, 2.8), tinta=0.22, relevo=0.24)
estilos['sala'].update(fiada=0.8, pedra=(1.1, 2.3), tinta=0.2, relevo=0.03)
estilos['fundacao'].update(raros=('RockDark', 'CavernRockLight', 'SlateRock'), relevo=0.36)
pisos['rua'] = dict(lado=(1.0, 0.8), tons=('ConcreteDark', 'StoneBlockDark', 'CastleStoneDark', 'RockMid'), chance=0.5)
pisos['patio'] = dict(lado=(1.3, 1.0), tons=('StoneBlockDark', 'ConcreteDark', 'RockMid', 'SlateRock'), chance=0.36)
ronda, muralha = 7.2, 2.4
madeira = dict(cor='WoodDark', cor_dentro='WoodDark')
furo_do_kit = furo


def furo(x, z, w, lo, hi, tipo='vao', **op):
    if tipo in ('janela', 'janela_arco'): op.setdefault('vidro_dentro', 'DeepBlue')
    return furo_do_kit(x, z, w, lo, hi, tipo, **op)


def escada(b, x, z, yaw, y0, y1, w=2.0, cor='CastleStoneLight', lado='CastleStone', guarda=(None, None), piso=0.3, cheia=True, espelho=0.2, base=None, corrimao='CastleStone', alto=0.95):
    n = max(1, math.ceil((y1 - y0) / espelho - 1e-6))
    r = (y1 - y0) / n
    L, H = n * piso, y1 - y0
    solo = 0.0 if base is None else base - y0
    aba_ = 0.035
    with b.frame(x, y0, z, yaw):
        k = b.k
        for i in range(n):
            y, a, c = (i + 1) * r, i * piso, (i + 1) * piso
            k.quad((-w / 2, y, a - aba_), (-w / 2, y, c), (w / 2, y, c), (w / 2, y, a - aba_), cor)
            k.quad((w / 2, y - 0.06, a - aba_), (-w / 2, y - 0.06, a - aba_), (-w / 2, y, a - aba_), (w / 2, y, a - aba_), cor)
            k.quad((w / 2, y - r, a), (-w / 2, y - r, a), (-w / 2, y - 0.055, a), (w / 2, y - 0.055, a), lado)
            baixo = (solo, solo) if cheia else (r * i - r - 0.24, r * i - 0.24)
            for s in (-1, 1):
                q = [(s * w / 2, baixo[0], a), (s * w / 2, baixo[1], c), (s * w / 2, y, c), (s * w / 2, y, a)]
                k.quad(*(q[::-1] if s > 0 else q), lado)
        if cheia: k.quad((-w / 2, solo, L), (w / 2, solo, L), (w / 2, H, L), (-w / 2, H, L), lado)
        else: k.quad((w / 2, -r - 0.24, 0), (w / 2, H - r - 0.24, L), (-w / 2, H - r - 0.24, L), (-w / 2, -r - 0.24, 0), tom(lado))
        if not cheia: k.quad((-w / 2, H - r - 0.24, L), (w / 2, H - r - 0.24, L), (w / 2, H, L), (-w / 2, H, L), lado)
        b.casco([(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -0.1), (H, L - piso * 0.45), (H, L), (H - 0.4, L) if not cheia else (min(-0.05, solo), L), (-0.05, 0.4) if not cheia else (min(-0.05, solo), 0.0))])
        for s, g in zip((-1, 1), guarda):
            if not g: continue
            if g == 'muro':
                gx = s * (w / 2 + 0.14)
                q = [(0.0, solo), (L, solo if cheia else H - 0.5), (L, H + alto), (0.0, r + alto)]
                for lado_x, vira in ((gx - 0.14, False), (gx + 0.14, True)):
                    f = [(lado_x, yy, zz) for zz, yy in q]
                    k.quad(*(f[::-1] if vira else f), corrimao)
                k.quad((gx - 0.19, r + alto, -0.05), (gx - 0.19, H + alto, L), (gx + 0.19, H + alto, L), (gx + 0.19, r + alto, -0.05), cor)
                for u, vira in ((gx - 0.19, False), (gx + 0.19, True)):
                    f = [(u, r + alto - 0.14, -0.05), (u, H + alto - 0.14, L), (u, H + alto, L), (u, r + alto, -0.05)]
                    b.d.quad(*(f[::-1] if vira else f), cor)
                k.quad((gx + 0.14, solo, 0), (gx - 0.14, solo, 0), (gx - 0.14, r + alto, 0), (gx + 0.14, r + alto, 0), corrimao)
                b.casco([(gx + e * 0.14, yy, zz) for e in (-1, 1) for zz, yy in q])
                for zz, yy in ((-0.1, 0.0), (L + 0.1, H)):
                    k.tijolo(gx - 0.24, yy + min(0, solo if zz < 0 else 0), zz - 0.24, gx + 0.24, yy + alto + 0.35, zz + 0.24, corrimao, sem='b')
                    b.d.tijolo(gx - 0.3, yy + alto + 0.35, zz - 0.3, gx + 0.3, yy + alto + 0.47, zz + 0.3, cor)
            else:
                gx, metal = s * (w / 2 - 0.1), 'MetalDark' if g == 'ferro' else 'WoodDark'
                passo = max(2, round(1.0 / piso))
                for i in range(0, n + 1, passo):
                    yy, zz = min(H, (i + 0.5) * r), min(L - 0.05, (i + 0.5) * piso)
                    b.d.tijolo(gx - 0.03, yy, zz - 0.03, gx + 0.03, yy + alto, zz + 0.03, metal, sem='bc')
                b.d.tube((gx, r + alto, 0.1), (gx, H + alto, L), 0.05, None, 4, metal)
                b.d.tube((gx, r + alto * 0.5, 0.1), (gx, H + alto * 0.5, L), 0.03, None, 4, metal, (False, False))
                b.casco([(gx + e * 0.05, yy, zz) for e in (-1, 1) for zz, yy in ((0, r * 0.5), (L, H), (L, H + alto), (0, r + alto))])
    return L


def pisos_fundos(self, i, j):
    chave = (i, j)
    if chave in self.colunas: return self.colunas[chave]
    x, z = i * ABISMO_anda.passo, j * ABISMO_anda.passo
    saida, y = [], self.topo
    for _ in range(140):
        hit = self.tree.ray_cast(Vector((x, y, z)), Vector((0, -1, 0)), 200)
        if hit[0] is None: break
        h = hit[0].y
        y = h - 0.02
        if hit[1].y < 0.62: continue
        acima = self.tree.ray_cast(Vector((x, h + 0.05, z)), Vector((0, 1, 0)), ABISMO_anda.cabeca + 0.3)
        if acima[0] is not None and acima[0].y - h < ABISMO_anda.cabeca: continue
        if not self.dentro(x, h + 0.4, z): saida.append(h)
    self.colunas[chave] = saida
    return saida


ABISMO_anda.Andador.pisos = pisos_fundos


class Nadador:
    def __init__(self, a, agua, fundo_, caixa_):
        self.a, self.agua, self.fundo, self.q, self.livres, self.caixa = a, agua, fundo_, 0.5, {}, caixa_

    def cabe(self, i, j, k):
        chave = (i, j, k)
        if chave not in self.livres:
            c = Vector((i * ABISMO_anda.passo, self.agua - 0.5 - k * self.q, j * ABISMO_anda.passo))
            livre = c.y > self.fundo and self.caixa[0] < c.x < self.caixa[1] and self.caixa[2] < c.z < self.caixa[3]
            if livre: livre = self.a.tree.find_nearest(c, 0.34)[0] is None and not self.a.dentro(*c)
            self.livres[chave] = livre
        return self.livres[chave]

    def espalha(self, vistos):
        passo_ = ABISMO_anda.passo
        fila, molhado_, ordem = [], {}, []
        for (i, j, h) in list(vistos):
            if h < self.agua - 1.1: ordem.append((i, j, h))
        for i, j, h in ordem:
            k = max(0, int((self.agua - 0.5 - (h + 0.6)) / self.q))
            if (i, j, k) not in molhado_ and self.cabe(i, j, k):
                molhado_[i, j, k] = (i, j, h)
                fila.append((i, j, k))
        novos = []
        n = 0
        while n < len(fila):
            i, j, k = fila[n]
            n += 1
            for di, dj, dk in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1)):
                c = (i + di, j + dj, k + dk)
                if c[2] < 0 or c in molhado_ or not self.cabe(*c): continue
                molhado_[c] = (i, j, k)
                fila.append(c)
            y = self.agua - 0.5 - k * self.q
            for h in self.a.pisos(i, j):
                if y - 1.5 < h < y + 0.1 and (i, j, round(h, 2)) not in vistos:
                    vistos[i, j, round(h, 2)] = None
                    novos.append((i, j, h))
        return novos


def anda_e_nada(a, vistos, agua, fundo_, caixa_):
    nadador = Nadador(a, agua, fundo_, caixa_)
    livre = a.livre
    for volta in range(4):
        novos = nadador.espalha(vistos)
        fila = list(novos)
        while fila:
            i, j, h = fila.pop()
            for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                for alvo_ in a.pisos(i + di, j + dj):
                    chave = (i + di, j + dj, round(alvo_, 2))
                    if chave in vistos or alvo_ - h > ABISMO_anda.degrau or h - alvo_ > ABISMO_anda.queda: continue
                    if not livre((i * ABISMO_anda.passo, h, j * ABISMO_anda.passo), ((i + di) * ABISMO_anda.passo, alvo_, (j + dj) * ABISMO_anda.passo)): continue
                    vistos[chave] = (i, j, round(h, 2))
                    fila.append((i + di, j + dj, alvo_))
                    novos.append((i + di, j + dj, alvo_))
        print('NADOU volta', volta, 'celulas de agua', len(nadador.livres), 'pisos novos', len(novos))
        if not novos: break


def confere_tudo(inicio, relevo, pasta_, faixas, raio=80.0, agua=None, caixa_=(-44, 30, -62, 5), rotas=None):
    if agua is not None:
        original = ABISMO_anda.Andador.espalha

        def com_nado(self, ponto_):
            vistos = original(self, ponto_)
            anda_e_nada(self, vistos, agua, -16.0, caixa_)
            return vistos
        ABISMO_anda.Andador.espalha = com_nado
    a, vistos, ruins = ABISMO_anda.confere(inicio, relevo, raio)
    for nome, faixa in faixas: ABISMO_anda.desenha_mapa(vistos, os.path.join(shots, pasta_, 'anda_%s.png' % nome), 4, faixa)
    if rotas: ABISMO_anda.grava_rotas(vistos, rotas, os.path.join(root, 'Logs', 'rotas_%s.txt' % pasta_))
    return a, vistos, ruins


def grava_vistas(pasta_, fotos_):
    with open(os.path.join(root, 'Logs', 'vistas_%s.txt' % pasta_), 'w') as f:
        for nome, (olho, alvo_, mm) in fotos_.items(): f.write(';'.join([nome] + ['%.2f' % v for v in (*olho, *alvo_, math.degrees(2 * math.atan(18 / mm * 9 / 16)))]) + '\n')


def relevo_do_jogo(nome, reserva):
    caminho = os.path.join(root, 'Logs', nome)
    if not os.path.exists(caminho): return reserva
    with open(caminho) as f: linhas = f.read().split('\n')
    n, passo_, raio = int(linhas[0].split()[0]), float(linhas[0].split()[1]), float(linhas[0].split()[2])
    alturas = [[float(v) for v in linhas[1 + j].split()] for j in range(n)]

    def altura(x, z):
        u, w = (x + raio) / passo_, (z + raio) / passo_
        if u < 0 or w < 0 or u >= n - 1 or w >= n - 1: return reserva(x, z)
        i, j = int(u), int(w)
        fu, fw = u - i, w - j
        return (alturas[j][i] * (1 - fu) + alturas[j][i + 1] * fu) * (1 - fw) + (alturas[j + 1][i] * (1 - fu) + alturas[j + 1][i + 1] * fu) * fw
    return altura


def tesouras(b, x0, x1, z0, z1, y, h, eixo='x', passo=2.3):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): tesouras(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, h, 'x', passo)
        return
    n = max(2, round((x1 - x0) / passo))
    for i in range(1, n): tesoura(b, x0 + (x1 - x0) * i / n, z0 + 0.35, z1 - 0.35, y - 0.12, h - 0.55)


def rastrilho(b, x, y, z, yaw=0, w=4.0, h=5.0, erguido=0.0, cor='MetalDark', madeira='WoodDark', passo=0.5):
    with b.frame(x, y + erguido, z, yaw):
        k, n = b.k, max(2, round(w / passo))
        for i in range(n + 1):
            u = -w / 2 + w * i / n
            k.tijolo(u - 0.06, 0.12, -0.06, u + 0.06, h, 0.06, madeira if i % 2 else cor, sem='bc')
            b.d.rings([[(u + a * 0.06, 0.12, c * 0.06) for a, c in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(u, -0.14, 0)] * 4], cor, (False, False))
        m = max(2, round(h / 0.7))
        for j in range(1, m): k.tijolo(-w / 2, h * j / m - 0.055, -0.085, w / 2, h * j / m + 0.055, 0.085, cor, sem='ed')
        b.solido(-w / 2, 0, -0.08, w / 2, h, 0.08)


def corrente_ferro(b, p, q, elo=0.16, cor='MetalDark', camada='d', folga=0.0, cada=1):
    p, q = Vector(p), Vector(q)
    n = max(1, round((q - p).length / (elo * 0.82)))
    k = getattr(b, camada)
    pos = lambda t: p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
    for i in range(0, n, cada):
        a, c = pos(i / n), pos((i + 1) / n)
        d = (c - a).normalized()
        lado = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.95 else Vector((1, 0, 0))).normalized()
        if i % 2: lado = d.cross(lado).normalized()
        o, meio = lado * elo * 0.3, (a + c) / 2
        a, c = a - d * elo * 0.14, c + d * elo * 0.14
        fora = [a, a.lerp(c, 0.28) + o, a.lerp(c, 0.72) + o, c, a.lerp(c, 0.72) - o, a.lerp(c, 0.28) - o]
        miolo = [meio + (v - meio) * 0.56 for v in fora]
        e = d.cross(lado).normalized() * elo * 0.07
        for s in (1, -1):
            for j in range(6):
                v = [fora[j] + e * s, fora[(j + 1) % 6] + e * s, miolo[(j + 1) % 6] + e * s, miolo[j] + e * s]
                k.quad(*(v if s < 0 else v[::-1]), cor)


def gradil(b, a, c, y, h=1.0, cor='MetalDark', passo=0.42):
    L = math.dist(a, c)
    n = max(1, round(L / passo))
    with b.frame(a[0], y, a[1], vento(a, c)):
        for i in range(n + 1): b.d.tube((L * i / n, 0, 0), (L * i / n, h, 0), 0.028 if i % 4 else 0.045, None, 4, cor, (False, False))
        for yy in (0.14, h): b.d.tube((0, yy, 0), (L, yy, 0), 0.04, None, 4, cor, (False, False))
        b.solido(0, 0, -0.05, L, h, 0.05)


def caixa_casa(b, x0, x1, z0, z1, y, h, t, furos, fora, dentro='reboco', **op): paredes(b, ret(x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2), y, h, t, furos, fora=fora, dentro=dentro, **op)


def andar_enxaimel(b, x0, x1, z0, z1, y, h, furos, fora='reboco_creme', dentro='reboco', t=0.3, seed=1, passo=1.3):
    p = ret(x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2)
    paredes(b, p, y, h, t, furos, fora=fora, dentro=dentro, seed=seed)
    enxaimel(b, p, y, h, t, furos, passo, seed=seed)


def varanda(b, x, y, z, yaw, w=3.0, sai=1.4, cor='WoodDark', claro='PlankDark', teto=False):
    with b.frame(x, y, z, yaw):
        k = b.k
        n = round(sai / 0.28)
        for i in range(n): k.tijolo(-w / 2, -0.09, sai * i / n + 0.008, w / 2, 0, sai * (i + 1) / n - 0.008, claro if i % 2 else 'WoodLight')
        for u in (-w / 2 + 0.2, 0, w / 2 - 0.2):
            k.tijolo(u - 0.08, -0.28, -0.05, u + 0.08, -0.09, sai, cor)
            b.d.tube((u, -1.1, 0.02), (u, -0.24, sai * 0.8), 0.075, None, 4, cor, (False, False), False, twist=math.pi / 4)
        for a, c in (((-w / 2, 0.0), (-w / 2, sai)), ((-w / 2, sai), (w / 2, sai)), ((w / 2, sai), (w / 2, 0.0))):
            L = math.dist(a, c)
            m = max(2, round(L / 0.3))
            for i in range(m + 1):
                px, pz = a[0] + (c[0] - a[0]) * i / m, a[1] + (c[1] - a[1]) * i / m
                g = 0.05 if i in (0, m) else 0.028
                b.d.tijolo(px - g, 0, pz - g, px + g, 0.95 if g < 0.05 else (2.35 if teto and pz > 0.1 else 1.02), pz + g, cor, sem='b')
            b.k.tube((a[0], 0.95, a[1]), (c[0], 0.95, c[1]), 0.05, None, 4, cor, (True, True), False, twist=math.pi / 4)
            x0, x1 = sorted((a[0], c[0]))
            z0, z1 = sorted((a[1], c[1]))
            b.solido(x0 - 0.05, 0, z0 - 0.05, x1 + 0.05, 1.0, z1 + 0.05)
        b.solido(-w / 2, -0.2, 0, w / 2, 0, sai)
        if teto:
            p = [(-w / 2 - 0.25, 2.3, sai + 0.3), (w / 2 + 0.25, 2.3, sai + 0.3), (w / 2 + 0.25, 2.95, 0), (-w / 2 - 0.25, 2.95, 0)]
            agua(b, *p, 'telha_madeira', 0.1, 'forro', True, 7)


def varal(b, p, q, n=5, folga=0.55, cores=('TorchGlow', 'Fire', 'TorchGlow'), s=0.8, camada='d'):
    corda(b, p, q, 0.018, folga, 'Rope', 8, camada)
    p, q = Vector(p), Vector(q)
    for i in range(n):
        t = (i + 0.5) / n
        c = p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
        b.d.tube(c, c - Vector((0, 0.12, 0)), 0.008, None, 3, 'MetalDark', (False, False))
        b.d.tube(c - Vector((0, 0.12, 0)), c - Vector((0, 0.17, 0)), 0.03 * s, 0.09 * s, 6, 'MetalDark')
        b.g.tube(c - Vector((0, 0.17, 0)), c - Vector((0, 0.36, 0)), 0.075 * s, 0.06 * s, 6, cores[i % len(cores)])
        b.d.tube(c - Vector((0, 0.36, 0)), c - Vector((0, 0.4, 0)), 0.08 * s, 0.05 * s, 6, 'MetalDark')


def placa_rua(b, x, y, z, yaw, figura='caneca', cor='CastleBannerDark'):
    with b.frame(x, y, z, yaw):
        k = b.d
        k.path([(0, 0.5, 0), (0, 0.55, 0.3), (0, 0.42, 0.95)], 0.025, 4, 'MetalDark', smooth=False)
        k.tube((0, 0.08, 0.02), (0, 0.45, 0.5), 0.016, None, 4, 'MetalDark', (False, False))
        for zz in (0.35, 0.8): k.tube((0, 0.05, zz), (0, 0.48, zz), 0.01, None, 3, 'MetalDark', (False, False))
        k.box((0, -0.2, 0.58), (0.07, 0.52, 0.72), 'WoodDark', bevel=0.02)
        for s in (-1, 1):
            with b.frame(s * 0.037, -0.2, 0.58, 90 * s):
                k.quad((-0.31, -0.21, 0.001), (0.31, -0.21, 0.001), (0.31, 0.21, 0.001), (-0.31, 0.21, 0.001), cor)
                f = lambda pts, c: k.pol([(u, v, 0.006) for u, v in pts], c)
                if figura == 'caneca':
                    f([(-0.12, -0.14), (0.08, -0.14), (0.08, 0.1), (-0.12, 0.1)], 'AgedGold')
                    f([(-0.14, 0.1), (0.1, 0.1), (0.08, 0.16), (-0.02, 0.18), (-0.12, 0.16)], 'EyeWhite')
                    f([(0.08, -0.08), (0.17, -0.08), (0.17, 0.05), (0.08, 0.05)], 'AgedGoldDark')
                elif figura == 'vela':
                    f([(-0.05, -0.16), (0.05, -0.16), (0.05, 0.05), (-0.05, 0.05)], 'MushroomCream')
                    f([(-0.05, 0.07), (0, 0.05), (0.05, 0.07), (0, 0.19)], 'TorchGlow')
                elif figura == 'moeda': f([(math.cos(math.tau * i / 10) * 0.14, math.sin(math.tau * i / 10) * 0.14) for i in range(10)], 'AgedGold')
                elif figura == 'bigorna': f([(-0.2, 0.08), (-0.1, 0.02), (-0.05, -0.1), (-0.12, -0.15), (0.12, -0.15), (0.05, -0.1), (0.08, 0.02), (0.18, 0.02), (0.18, 0.1)], 'HollowSteel')


def balcao(b, x0, x1, z0, z1, y, h=1.05, cor='WoodDark'):
    b.m.tijolo(x0 + 0.06, y, z0 + 0.06, x1 - 0.06, y + h - 0.07, z1 - 0.06, 'PlankDark', sem='b')
    b.m.tijolo(x0, y + h - 0.07, z0, x1, y + h, z1, 'WoodLight')
    longo = x1 - x0 > z1 - z0
    n = max(2, round(max(x1 - x0, z1 - z0) / 0.7))
    for i in range(n + 1):
        if longo:
            u = x0 + 0.06 + (x1 - x0 - 0.12) * i / n
            for zz in (z0 + 0.045, z1 - 0.045): b.m.tijolo(u - 0.04, y, zz - 0.02, u + 0.04, y + h - 0.07, zz + 0.02, cor, sem='bc')
        else:
            u = z0 + 0.06 + (z1 - z0 - 0.12) * i / n
            for xx in (x0 + 0.045, x1 - 0.045): b.m.tijolo(xx - 0.02, y, u - 0.04, xx + 0.02, y + h - 0.07, u + 0.04, cor, sem='bc')
    b.solido(x0, y, z0, x1, y + h, z1)


def mesinha(b, x, y, z, r=0.55, seed=1, bancos=3):
    rng = random.Random(seed)
    b.m.tube((x, y + 0.7, z), (x, y + 0.77, z), r, None, 10, 'WoodLight')
    b.m.tube((x, y, z), (x, y + 0.7, z), 0.08, None, 6, 'WoodDark')
    b.m.tube((x, y, z), (x, y + 0.06, z), 0.26, 0.18, 6, 'WoodDark')
    for i in range(rng.randint(1, 3)): caneco(b, x + rng.uniform(-0.3, 0.3), y + 0.77, z + rng.uniform(-0.3, 0.3), rng.choice(('HollowSteel', 'WoodDark')), 1.0, rng.random() < 0.3, 90 if rng.random() < 0.25 else 0)
    castical(b, x + 0.05, y + 0.77, z - 0.05, 1)
    for i in range(bancos):
        a = math.tau * (i + rng.random() * 0.4) / bancos
        banqueta(b, x + math.cos(a) * (r + 0.35), y, z + math.sin(a) * (r + 0.35), seed=i)
    b.casco([(x + math.cos(math.tau * i / 6) * r, yy, z + math.sin(math.tau * i / 6) * r) for i in range(6) for yy in (y, y + 0.77)])


def desloca_linha(pts, d): return abre_fita(pts, d)


def lanco_muro(b, a, c, h=ronda, t=muralha, seteiras=4, seed=1, ruina=None, furos=(), falhas=0.0, dentro_='castelo', fundacao=1.0, merlao=1.3, musgo=1.6):
    L = math.dist(a, c)
    fs = list(furos) + [((i + 0.5) * L / seteiras, 0.24, 1.3, 2.8, 'seteira') for i in range(seteiras) if not any(abs((i + 0.5) * L / seteiras - f[0]) < f[1] / 2 + 0.6 for f in furos)]
    muro(b, a, c, 0, h, t, fs, fora='forte', dentro=dentro_, seed=seed, ruina=ruina, topo='CastleStoneDark', musgo=musgo)
    if fundacao > 0: talude(b, desloca_linha([a, c], t / 2), -0.6, 1.2, 0.55, 'fundacao', fechado=False, seed=seed, abre=[(a[0] + (c[0] - a[0]) * f[0] / L, a[1] + (c[1] - a[1]) * f[0] / L, f[1] + 0.8) for f in furos])
    if ruina: return
    fita(b, desloca_linha([a, c], t / 2), h - 0.5, 0.3, 0.16, 'CastleStoneLight', False, 'd')
    ameias(b, [a, c], h, t / 2 - 0.12, 0.5, merlao=merlao, fechado=False, seed=seed, falhas=falhas)


def cilindro_lume(b, x, y, z, yaw=0, deitado=False, cheio=True, s=1.0, camada='m'):
    with b.frame(x, y, z, yaw, 90 if deitado else 0, 0, s):
        k, g = getattr(b, camada), b.mg if camada == 'm' else b.g
        k.tube((0, 0, 0), (0, 0.12, 0), 0.17, None, 7, 'DrillIron', (deitado, True))
        k.tube((0, 0.88, 0), (0, 1.0, 0), 0.17, 0.11, 7, 'DrillIron')
        k.tube((0, 1.0, 0), (0, 1.1, 0), 0.05, None, 5, 'Brass', (False, True))
        for i in range(3): k.quad(*[(math.cos(math.tau * i / 3 + g_) * 0.148, yy, math.sin(math.tau * i / 3 + g_) * 0.148) for g_, yy in ((0.13, 0.12), (-0.13, 0.12), (-0.13, 0.88), (0.13, 0.88))], 'DrillSteel')
        (g if cheio else k).tube((0, 0.12, 0), (0, 0.88, 0), 0.13, None, 7, 'LumeCyan' if cheio else 'VisorGlass', (False, False))


def trilhos(b, pontos, bitola=0.76, y=0.05, dormentes=0.0, camada='d'):
    k = getattr(b, camada)
    for (ax, az), (cx, cz) in zip(pontos, pontos[1:]):
        L = math.dist((ax, az), (cx, cz))
        with b.frame(ax, y, az, math.degrees(math.atan2(cx - ax, cz - az))):
            for s in (-1, 1): k.tijolo(s * bitola / 2 - 0.035, 0, -0.03, s * bitola / 2 + 0.035, 0.045, L + 0.03, 'DrillWorn', sem='b')
            if dormentes:
                for i in range(max(1, round(L / dormentes))): k.tijolo(-bitola * 0.8, -0.05, (i + 0.5) * dormentes - 0.09, bitola * 0.8, 0.008, (i + 0.5) * dormentes + 0.09, 'WoodDark', sem='b')


def piso_torre(b, x, z, r, y, tipo='tabua', furos=(), seed=1): pavimento(b, x - r, x + r, z - r, z + r, y, tipo, furos, seed, dentro=lambda u, w: math.hypot(u - x, w - z) < r)


def torreao(b, x, z, r, y0, y1, h=6.0, janelas=(), seed=1, fora='castelo', bandeira=None, pe=0.0, portas=(), n=10, giro=0.0):
    fs = [dict(furo(0, 0, 0.22, y, y + 1.3, 'seteira'), ang=a) for a, y in janelas] + [dict(furo(0, 0, w, y, y + 2.3, 'arco'), ang=a) for a, y, w in portas]
    torre(b, x, z, r, y0, y1, 0.45, n, giro=giro, furos=fs, fora=fora, dentro='liso', topo='cone', frisos=(y1 - 2.4,), seed=seed, h_telhado=h, bandeira=bandeira)
    if pe > 0:
        anel = lambda q, y: [(x + math.sin(math.radians(giro) + math.tau * (i + 0.5) / n) * q / math.cos(math.pi / n), y, z + math.cos(math.radians(giro) + math.tau * (i + 0.5) / n) * q / math.cos(math.pi / n)) for i in range(n)]
        for a, c, cor in ((anel(r * 0.1, y0 - pe), anel(r * 0.6, y0 - pe * 0.5), 'CastleStone'), (anel(r * 0.72, y0 - pe * 0.5), anel(r, y0), 'CastleStoneLight')):
            for i in range(n): b.k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], cor)
