from ABISMO_kit import *
import numpy as np
from BICHOS_kit import Clay, euler, unit

guardadas = {}


def despeja(k, pontos, faces, cores):
    m, vs = k.stack[-1], []
    for p in pontos: vs.append(k.bm.verts.new(m @ Vector(p)))
    for (a, c, d), cor in zip(faces, cores):
        if a == c or c == d or a == d: continue
        try: f = k.bm.faces.new((vs[a], vs[c], vs[d]))
        except ValueError: continue
        f.material_index = k.slot(cor)


def tinge(barro_, pontos, faces, normais, cores, seed=1):
    centro = pontos[faces].mean(axis=1)
    perto, longe = barro_.value(centro + normais * 0.22) / 0.22, barro_.value(centro + normais * 0.6) / 0.6
    sombra = np.minimum(perto * 0.9, longe)
    saida = []
    for i, (c, n) in enumerate(zip(centro, normais)):
        if cores[i] != 'x':
            saida.append(cores[i])
            continue
        g = ruido(c[0] * 0.34 + seed, c[1] * 0.3, c[2] * 0.34 + seed * 2)
        if n[1] > 0.42 and g > -0.05 and c[1] > 1.5: cor = 'CavernMoss' if sombra[i] > 0.75 else 'CavernMossDark'
        elif sombra[i] < 0.34: cor = 'RockDark'
        elif sombra[i] < 0.6: cor = 'CastleStoneDark'
        elif n[1] < -0.45: cor = 'CastleStoneDark'
        elif n[1] > 0.3 or sombra[i] > 0.97 and n[2] > 0.55: cor = 'CastleStoneLight'
        else: cor = 'CastleStone' if g > -0.3 else 'StoneBlock'
        saida.append(cor)
    return saida


def barro(tipo, voxel):
    c = Clay(voxel, 0.05)
    c.crisp = 0
    pele, capa = 0.16, 0.2
    c.cone((0, 0.5, 0.05), (0, 6.3, 0.05), 1.35, 0.86, k=0.3)
    for i in range(13):
        a = math.radians(-118 + 236 * i / 12)
        s, q = math.sin(a), math.cos(a)
        vai = 1.0 + 0.1 * math.sin(i * 2.7)
        joelho = 0.2 if tipo == 'espada' and 2 <= i <= 4 else 0.0
        c.chain([(s * 0.78, 6.15, q * 0.68), (s * (1.05 + joelho * 0.4), 3.6, q * (1.0 + joelho)), (s * 1.62 * vai, 0.12, q * 1.42 * vai)], [0.17, 0.23 + 0.05 * (i % 2), 0.3 + 0.06 * (i % 3)], k=pele)
    c.ball((0, 7.35, 0.1), (1.02, 1.3, 0.8), k=0.35)
    c.ball((0, 8.45, 0.12), (1.38, 1.05, 0.95), k=0.3)
    c.box((0, 6.35, 0.08), (0.98, 0.16, 0.8), k=0.05, round=0.12)
    c.box((0, 6.35, 0.86), (0.3, 0.27, 0.14), k=0.03, round=0.07)
    c.cone((0, 6.1, 0.95), (0, 1.0, 1.42), 0.34, 0.5, k=0.12)
    for l in (-1, 1): c.ball((l * 1.5, 8.95, 0.0), (0.86, 0.62, 0.86), k=0.3)
    for i in range(17):
        a = math.radians(-160 + 320 * i / 16)
        s, q = math.sin(a), math.cos(a)
        cai = 7.35 + 0.55 * abs(s) + 0.16 * (i % 2)
        c.chain([(s * 0.72, 9.5, q * 0.72), (s * 1.85, 8.75, q * 1.12 + 0.05), (s * 2.3, cai, q * 1.42 + 0.05)], [0.2, 0.25 + 0.05 * (i % 2), 0.13], k=0.17)
    dorso = 11
    for i in range(dorso):
        a = math.radians(180 - 100 + 200 * i / (dorso - 1))
        s, q = math.sin(a), math.cos(a)
        borda = i in (0, dorso - 1)
        abre = 1 + 0.08 * math.sin(i * 1.9 + 1)
        c.chain([(s * 1.75, 9.25, q * 0.75 - 0.1), (s * 2.0 * abre, 5.6, q * 1.15 - 0.2), (s * 2.35 * abre, 0.1, q * 1.75 - 0.3)], [0.32, 0.36 + 0.07 * (i % 2), 0.4 + 0.1 * (i % 2)] if not borda else [0.3, 0.3, 0.36], k=capa)
    c.cone((0, 9.35, -0.1), (0, 10.0, -0.05), 1.5, 0.92, k=0.25)
    c.ball((0, 10.72, -0.02), (0.98, 1.16, 1.06), k=0.2)
    c.cone((0, 11.45, -0.1), (0, 11.62, 0.55), 0.5, 0.26, k=0.35)
    c.cone((0, 11.3, -0.55), (0, 10.1, -1.05), 0.6, 0.5, k=0.3)
    c.ball((0, 10.42, 1.0), (0.62, 0.98, 0.86), k=0.06, cut=True)
    for l in (-1, 1):
        c.chain([(l * 0.62, 11.3, 0.62), (l * 0.8, 10.5, 0.82), (l * 0.66, 9.72, 0.98), (l * 0.2, 9.3, 1.08)], [0.17, 0.18, 0.19, 0.2], k=0.12)
    return c


def bracos(c, tipo):
    if tipo == 'espada':
        for l in (-1, 1):
            c.chain([(l * 1.98, 8.8, 0.1), (l * 2.2, 7.35, 0.45), (l * 0.52, 6.62, 1.62)], [0.46, 0.44, 0.3], k=0.12)
            for j, (f, cai, r) in enumerate(((0.12, 1.5, 0.3), (0.4, 1.9, 0.32), (0.68, 1.35, 0.26))):
                p = np.array([l * 2.2, 7.35, 0.45]) * (1 - f) + np.array([l * 0.52, 6.62, 1.62]) * f
                c.cone(p, p + np.array([l * 0.12, -cai, -0.05]), 0.36, r * 0.55, k=0.2)
            c.box((l * 0.72, 6.72, 1.5), (0.16, 0.36, 0.36), rot=euler(0, l * -55, 0), k=0.05, round=0.08)
            c.ball((l * 0.24, 6.62 + (0.16 if l > 0 else 0), 1.72), (0.34, 0.26, 0.32), k=0.06)
            for q in range(4): c.cone((l * 0.3, 6.78 - q * 0.13 + (0.16 if l > 0 else 0), 1.95), (l * -0.08, 6.74 - q * 0.13 + (0.16 if l > 0 else 0), 2.02), 0.085, 0.075, k=0.03)
    else:
        c.chain([(-1.98, 8.8, 0.1), (-2.25, 7.3, 0.3), (-1.5, 6.5, 1.5)], [0.46, 0.44, 0.3], k=0.12)
        for f, cai in ((0.2, 1.5), (0.6, 1.3)):
            p = np.array([-2.25, 7.3, 0.3]) * (1 - f) + np.array([-1.5, 6.5, 1.5]) * f
            c.cone(p, p + np.array([-0.1, -cai, -0.05]), 0.36, 0.17, k=0.2)
        c.ball((-1.42, 6.46, 1.66), (0.33, 0.3, 0.33), k=0.06)
        for q in range(4): c.cone((-1.62, 6.62 - q * 0.13, 1.9), (-1.22, 6.6 - q * 0.13, 1.96), 0.085, 0.075, k=0.03)
        c.chain([(1.98, 8.95, 0.15), (2.5, 9.3, 1.75), (1.75, 11.05, 3.05)], [0.48, 0.44, 0.29], k=0.12)
        for f, cai, r in ((0.06, 2.3, 0.2), (0.28, 2.6, 0.22), (0.5, 2.2, 0.2), (0.72, 1.5, 0.16)):
            p = np.array([2.5, 9.3, 1.75]) * (1 - f) + np.array([1.75, 11.05, 3.05]) * f
            c.cone(p, p + np.array([0.1, -cai, -0.15]), 0.38 - f * 0.08, r, k=0.24)
        c.ball((1.68, 11.22, 3.2), (0.3, 0.34, 0.3), k=0.06)
        for q in range(4): c.cone((1.86, 11.4 - q * 0.13, 3.36), (1.45, 11.4 - q * 0.13, 3.42), 0.085, 0.075, k=0.03)


def malha_sentinela(tipo, triangulos, voxel, seed):
    seed = 1 if tipo == 'espada' else 2
    chave = (tipo, triangulos)
    if chave in guardadas: return guardadas[chave]
    c = barro(tipo, voxel)
    bracos(c, tipo)
    pilha = c.mesh(triangulos, 'x', symmetric=False, relax=1, tighten=2)
    pontos, faces = pilha.points, pilha.faces
    n = unit(np.cross(pontos[faces[:, 1]] - pontos[faces[:, 0]], pontos[faces[:, 2]] - pontos[faces[:, 0]]))
    centro = pontos[faces].mean(axis=1)
    cores = ['x'] * len(faces)
    for i, q in enumerate(centro):
        d = np.array([q[0] / 0.66, (q[1] - 10.42) / 1.02, (q[2] - 1.0) / 0.92])
        if np.dot(d, d) < 1.0: cores[i] = 'RockDark' if n[i][2] > 0.55 else 'CastleStoneDark'
    guardadas[chave] = pontos, faces, tinge(c, pontos, faces, n, cores, seed)
    return guardadas[chave]


def espadao(b, camada, comp=6.0, cor='CastleStoneLight', escura='CastleStone'):
    k = getattr(b, camada)
    w, g = 0.3, 0.12
    secao = lambda y, s: [(-w * s, y, 0), (0, y, g * s), (w * s, y, 0), (0, y, -g * s)]
    linhas = [secao(0.0, 0.5), secao(0.5, 0.92), secao(comp - 0.75, 1.0)]
    for a, c in zip(linhas, linhas[1:]):
        for i in range(4): k.quad(a[i], a[(i + 1) % 4], c[(i + 1) % 4], c[i], cor if i % 2 else escura)
    k.box((0, comp - 0.62, 0), (2.1, 0.26, 0.32), cor, bevel=0.06)
    for s in (-1, 1): k.blob((s * 1.08, comp - 0.62, 0), (0.2, 0.22, 0.22), cor, 0)
    k.tube((0, comp - 0.5, 0), (0, comp + 0.95, 0), 0.13, 0.12, 6, escura, (False, False))
    k.blob((0, comp + 1.08, 0), (0.25, 0.25, 0.22), cor, 1)


def lampiao(b, x, y, z, s=1.0, cor='LumeCyan', alcance=22.0, forca=3.2, ferro='VerdigrisDark', corrente_=1.2):
    with b.frame(x, y, z, 0, 0, 0, s):
        k = b.k
        n = 8
        anel = lambda r, yy: [(math.cos(math.tau * (i + 0.5) / n) * r, yy, math.sin(math.tau * (i + 0.5) / n) * r) for i in range(n)]
        k.rings([anel(0.16, -corrente_ + 0.02), anel(0.52, -corrente_ - 0.42), anel(0.62, -corrente_ - 0.5), anel(0.62, -corrente_ - 0.6)], ferro, (True, True))
        k.rings([anel(0.6, -corrente_ - 2.05), anel(0.64, -corrente_ - 1.95), anel(0.5, -corrente_ - 1.92)], ferro, (True, True))
        k.rings([anel(0.5, -corrente_ - 2.05), anel(0.2, -corrente_ - 2.35), anel(0.03, -corrente_ - 2.7)], ferro, (False, True))
        for p in anel(0.55, 0):
            b.k.tube((p[0], -corrente_ - 1.95, p[2]), (p[0], -corrente_ - 0.55, p[2]), 0.035, None, 4, ferro, (False, False))
        b.g.rings([anel(0.36, -corrente_ - 1.9), anel(0.44, -corrente_ - 1.5), anel(0.4, -corrente_ - 0.9), anel(0.22, -corrente_ - 0.6)], cor, (True, True))
        b.d.tube((0, -corrente_ + 0.02, 0), (0, -corrente_ + 0.16, 0), 0.1, 0.05, 6, ferro)
        corrente_ferro(b, (0, 0.05, 0), (0, -corrente_ + 0.1, 0), 0.24, ferro, 'd')
        if alcance > 0: luz(b, 0, -corrente_ - 1.3, 0, cor, alcance, forca, 0.03, 0.5)


def sentinela(b, x, y, z, yaw=0, tipo='espada', seed=1, s=1.0, luz_capuz=True, pedestal=2.0, larg=5.4, solido=True, lampiao_vivo=False):
    with b.frame(x, y, z, yaw):
        if pedestal > 0:
            m = larg / 2
            pts = [(-m, m * 0.86), (m, m * 0.86), (m, -m * 0.86), (-m, -m * 0.86)]
            talude(b, ret(-m * 0.9, m * 0.9, -m * 0.78, m * 0.78), -0.4, pedestal - 0.45, 0.25, 'forte', seed=seed)
            for yy, h, f, cor in ((pedestal - 0.45, 0.2, 0.92, 'CastleStoneDark'), (pedestal - 0.25, 0.25, 1.0, 'CastleStoneLight')):
                b.k.tijolo(-m * f, yy, -m * 0.86 * f, m * f, yy + h, m * 0.86 * f, cor, sem='')
            b.solido(-m, pedestal - 0.45, -m * 0.86, m, pedestal, m * 0.86)
            escudo(b, 0, pedestal * 0.44, m * 0.83, 0, 0.85, 'CastleStoneDark', 'CastleStone', 'CastleStoneLight', 'AgedGoldDark')
        with b.frame(0, max(0, pedestal), 0, 0, 0, 0, s):
            despeja(b.d, *malha_sentinela(tipo, 4300, 0.075, seed))
            pontos, faces, cores = malha_sentinela(tipo, 640, 0.16, seed)
            with b.frame(0, 0.1, 0, 0, 0, 0, 0.965): despeja(b.k, pontos, faces, cores)
            with b.frame(0, 9.12, 1.52, 0, -10):
                b.d.tube((0, 0, -0.12), (0, 0, 0.0), 0.42, 0.36, 8, 'CastleStoneLight')
                emblema_lume(b.d, 0, -0.03, 0.02, 0.26, 'AgedGoldDark')
            if tipo == 'espada':
                with b.frame(0, 0.06, 1.95): espadao(b, 'k')
            else:
                with b.frame(-1.42, 0.06, 1.95): espadao(b, 'k', 5.75)
                if lampiao_vivo: b.marca('movel', 'cast_lampiao', 1.65, 11.0, 3.45, 0, 1, 1.8, 6.4)
                else: lampiao(b, 1.65, 11.0, 3.45, 1.35)
            if luz_capuz:
                for l in (-1, 1): b.g.rings([[(l * 0.2 - 0.12, 10.46, 0.42), (l * 0.2, 10.38 + l * 0.0, 0.47), (l * 0.2 + 0.12, 10.46, 0.42), (l * 0.2, 10.56, 0.44)], [(l * 0.2, 10.47, 0.6)] * 4], 'HollowGlow', (True, False))
            if solido:
                b.casco([(sx * w, yy, zz) for sx in (-1, 1) for w, yy, z0, z1 in ((2.2, 0, -1.9, 1.7), (1.7, 5.0, -1.4, 1.3), (2.2, 8.0, -1.0, 1.0), (2.2, 9.3, -0.8, 0.8)) for zz in (z0, z1)])
                b.casco([(sx * w, yy, zz) for sx in (-1, 1) for w, yy, z0, z1 in ((1.2, 9.3, -1.0, 1.1), (0.9, 10.5, -1.0, 1.0), (0.4, 11.9, -0.4, 0.4)) for zz in (z0, z1)])


if __name__ == '__main__':
    comeca()
    b = bloco('sentinelas')
    sentinela(b, -5, 0, 0, 0, 'espada', 1)
    sentinela(b, 5, 0, 0, 0, 'lume', 2)
    print('TRIANGULOS', {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in b.kits.items()})
    fecha('sentinelas', exporta=False)
    acende_materiais()
    chao_foto(-0.01)
    ambiente('estudio')
    foto('sentinela/a', (0, 5, 26), (0, 7, 0), 26, (1100, 900))
    foto('sentinela/b', (-12, 1.7, 9), (-5, 8, 0), 20, (900, 900))
    foto('sentinela/c', (13, 2, 10), (5, 8, 0), 20, (900, 900))
    foto('sentinela/d', (-16, 8, -14), (0, 7, 0), 24, (1100, 900))
    foto('sentinela/e', (-5, 11, 7), (-5, 11.6, 0), 26, (900, 700))
    ambiente('caverna')
    foto('sentinela/f', (0, 1.7, 17), (0, 7.5, 0), 18, (1100, 900))
