from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_cidade_kit import args
import ZM_molde

vinho, vinhoClaro, nogueira, nogueiraClara, ouro, ouroVelho, feltro, feltroClaro = 'CharMouth', 'BossReserved04', 'CharLeatherDark', 'Leather', 'CharBrass', 'BrassDark', 'PineDark', 'PineMid'
marfim, preto, rubro = 'CharTeeth', 'Black', 'HullRed'
vermelhos = (1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36)
ordemRoda = (0, 32, 15, 19, 4, 21, 2, 25, 17, 34, 6, 27, 13, 36, 11, 30, 8, 23, 10, 5, 24, 16, 33, 1, 20, 14, 31, 9, 22, 18, 29, 7, 28, 12, 35, 3, 26)
naipes = ('ouros', 'copas', 'paus', 'espadas')


torCheio, tuboCheio, aroCheio, bolhaCheia, macioCheio = tor, tubo, aro, bolha, macio


def tor(p, perfil, cor, n=16, *a, **op):
    raio = max(abs(q[0]) for q in perfil)
    return torCheio(p, perfil, cor, max(5, min(n, round(6 + raio * 42))) if n > 4 else n, *a, **op)


def tubo(p, pts, r, cor, n=8, *a, **op):
    raio = max(r) if hasattr(r, '__len__') else r
    return tuboCheio(p, pts, r, cor, min(n, 3 if raio < 0.004 else 4 if raio < 0.012 else 5 if raio < 0.02 else 6 if raio < 0.03 else n), *a, **op)


def aro(p, c, R, r, cor, eixo='y', n=20, m=8, *a, **op): return aroCheio(p, c, R, r, cor, eixo, min(n, round(9 + R * 34)), min(m, 4 if r < 0.012 else 5), *a, **op)


def bolha(p, c, r, cor, n=14, m=8, *a, **op):
    raio = max(r) if hasattr(r, '__len__') else r
    return bolhaCheia(p, c, r, cor, *((min(n, 5), min(m, 2)) if raio < 0.012 else (min(n, 6), min(m, 3)) if raio < 0.03 else (min(n, 8), min(m, 4)) if raio < 0.06 else (n, m)), *a, **op)


def macio(p, x0, y0, z0, x1, y1, z1, cor, r=0.03, ch=None, n=3, seg=2, *a, **op): return macioCheio(p, x0, y0, z0, x1, y1, z1, cor, r, ch, 1 if r <= 0.03 else min(n, 2), 1, *a, **op)


def textoLeve(p, *a, **op): return ZM_molde.Peca.texto(p, *a, **op)


def ficha(p, x, y, z, n, cor, r=0.021, lados=8):
    linhas = []
    for q in range(n + 1):
        dx, dz = math.sin(q * 2.4 + x * 40) * 0.0012, math.cos(q * 1.7 + z * 40) * 0.0012
        linhas.append([(x + dx + math.cos(math.tau * (s + 0.5) / lados) * r, y + q * 0.0082, z + dz + math.sin(math.tau * (s + 0.5) / lados) * r) for s in range(lados)])
    p.aneis(linhas, lambda k, s: marfim if k < n and (s + k) % 4 == 0 else cor, (False, True))


def pilhas(p, x, y, z, lista, r=0.021):
    for dx, dz, n, cor in lista: ficha(p, x + dx, y, z + dz, n, cor, r)


def naipe(t, tipo, u, v, s, cor):
    k = t.w / t.h
    q = lambda pts: [(u + a * s, v + b * s * k) for a, b in pts]
    if tipo == 'ouros': t.pol(q(((0, -1), (0.7, 0), (0, 1), (-0.7, 0))), cor)
    if tipo in ('copas', 'espadas'):
        e = 1 if tipo == 'copas' else -1
        t.pol(q([(0, -1 * e), (0.62, -0.25 * e), (0.9, 0.2 * e), (0.82, 0.6 * e), (0.5, 0.8 * e), (0.18, 0.68 * e), (0, 0.38 * e), (-0.18, 0.68 * e), (-0.5, 0.8 * e), (-0.82, 0.6 * e), (-0.9, 0.2 * e), (-0.62, -0.25 * e)]), cor)
    if tipo == 'paus':
        for a, b in ((0, 0.5), (-0.48, -0.15), (0.48, -0.15)): t.bola(u + a * s, v + b * s * k, s * 0.42, cor, 10)
    if tipo in ('paus', 'espadas'): t.pol(q(((-0.36, -1), (0.36, -1), (0.08, -0.35), (0.08, 0.1), (-0.08, 0.1), (-0.08, -0.35))), cor)


def carta(p, x, y, z, yaw, tipo=0, valor='A', virada=False, s=1.0):
    with p.frame(x, y, z, yaw, -90):
        w, h = 0.034 * s, 0.047 * s
        p.prisma([(w * a, h * b) for a, b in ((-0.86, -1), (0.86, -1), (1, -0.88), (1, 0.88), (0.86, 1), (-0.86, 1), (-1, 0.88), (-1, -0.88))], 'z', 0, 0.0016, marfim, 'k')
        t = Pintura(p, -w * 0.86, -h * 0.88, w * 0.86, h * 0.88, 0.0036)
        if virada: t.ret(0, 0, 1, 1, vinho), naipe(t, 'ouros', 0.5, 0.5, 0.36, ouro), naipe(t, 'ouros', 0.5, 0.5, 0.2, vinho)
        else:
            t.ret(0, 0, 1, 1, marfim)
            cor = rubro if tipo < 2 else preto
            naipe(t, naipes[tipo], 0.5, 0.42, 0.24, cor)
            textoLeve(p, valor, (w * 0.56, h * 0.62, 0.0056), 0.022 * s, cor)


def leque(p, x, y, z, yaw, cartas, s=1.0):
    n = len(cartas)
    for i, (tipo, valor) in enumerate(cartas):
        a = (i - (n - 1) / 2) * -14
        g = math.radians(yaw + a)
        carta(p, x + math.sin(g) * -0.05 * s, y + i * 0.006, z + math.cos(g) * -0.05 * s, yaw + a, tipo, valor, tipo < 0, s)


def garrafaRica(p, x, y, z, tipo, h=0.3, n=10):
    perfis = {
        'champanhe': ([(0.041, 0), (0.044, 0.02), (0.044, 0.5), (0.036, 0.62), (0.018, 0.78), (0.015, 0.9)], 'KelpDark', ouro, marfim),
        'vinho': ([(0.034, 0), (0.037, 0.02), (0.037, 0.6), (0.03, 0.68), (0.014, 0.76), (0.013, 0.95)], 'DeepBlack', vinho, 'Bone'),
        'uisque': ([(0.042, 0), (0.046, 0.03), (0.046, 0.5), (0.038, 0.6), (0.016, 0.68), (0.016, 0.88)], 'BruteDark', preto, 'Bone'),
        'licor': ([(0.03, 0), (0.05, 0.12), (0.052, 0.3), (0.036, 0.5), (0.014, 0.66), (0.014, 0.9)], 'BushGreen', ouro, None),
        'gim': ([(0.036, 0), (0.038, 0.02), (0.038, 0.62), (0.02, 0.72), (0.017, 0.92)], 'BossReserved00', ouroVelho, 'Airliner'),
        'anis': ([(0.026, 0), (0.028, 0.02), (0.03, 0.55), (0.014, 0.8), (0.012, 0.94)], 'Meat', ouro, marfim)}
    perfil, vidro, tampa, rotulo = perfis[tipo]
    tor(p, [(r, y + t * h) for r, t in perfil], vidro, n, (x, 0, z), tampas=(False, False))
    topo = perfil[-1][0]
    tor(p, [(topo * 1.25, y + h * (perfil[-1][1] - 0.12)), (topo * 1.25, y + h)], tampa, n, (x, 0, z), tampas=(False, True))
    if rotulo:
        r = max(q[0] for q in perfil) * 1.06
        tor(p, [(r, y + h * 0.17), (r, y + h * 0.43)], rotulo, n, (x, 0, z), tampas=(False, False))


def tacaRasa(p, x, y, z, bebida=ouro, h=0.13, r=0.045, n=10):
    tor(p, [(r * 0.62, y), (r * 0.6, y + 0.004), (0.005, y + 0.012), (0.004, y + h * 0.58), (r * 0.7, y + h * 0.74), (r, y + h), (r * 0.94, y + h), (r * 0.66, y + h * 0.8)], 'Frost', n, (x, 0, z), tampas=(True, False))
    tor(p, [(r * 0.7, y + h * 0.81), (r * 0.86, y + h * 0.9)], bebida, n, (x, 0, z))


def peTorneado(p, x, z, h, r=0.07, cor=nogueira, n=12, anel=ouro):
    tor(p, [(r * 0.55, 0), (r * 0.75, 0.03), (r * 0.5, 0.08), (r * 0.62, h * 0.18), (r * 0.72, h * 0.22), (r * 1.15, h * 0.42), (r * 1.2, h * 0.56), (r * 0.7, h * 0.74), (r * 0.62, h * 0.8), (r, h * 0.86), (r, h)], cor, n, (x, 0, z))
    tor(p, [(r * 0.6, 0), (r * 0.8, 0.012), (r * 0.8, 0.04), (r * 0.6, 0.05)], anel, n, (x, 0, z))
    tor(p, [(r * 0.72, h * 0.765), (r * 0.8, h * 0.78), (r * 0.72, h * 0.795)], anel, n, (x, 0, z), em='d')


def contornoOval(w, d, r, n=6): return quinas(w, d, r, n)


def aneisDe(contorno, niveis):
    saida = []
    if sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(contorno, contorno[1:] + contorno[:1])) < 0: contorno = contorno[::-1]
    for e, y in niveis:
        linha = []
        n = len(contorno)
        for i in range(n):
            a, b, c = Vector(contorno[i - 1]), Vector(contorno[i]), Vector(contorno[(i + 1) % n])
            t = ((b - a).normalized() + (c - b).normalized()).normalized()
            linha.append((b.x - t.y * e, y, b.y + t.x * e))
        saida.append(linha)
    return saida


def tampoFeltro(p, contorno, y, cor=feltro, couro=vinho, madeira=nogueira, borda=0.12):
    p.aneis(aneisDe(contorno, ((0.1, y - 0.2), (0.05, y - 0.19), (0.035, y - 0.09), (0.0, y - 0.075), (-0.012, y - 0.04), (0.0, y - 0.004), (0.02, y + 0.002))), lambda k, q: ouro if k == 2 else madeira, (True, False), True)
    p.aneis(aneisDe(contorno, ((0.018, y - 0.004), (0.022, y + 0.022), (0.045, y + 0.04), (0.08, y + 0.04), (borda - 0.012, y + 0.02), (borda, y - 0.001))), couro, (False, False), True)
    p.aneis(aneisDe(contorno, ((borda - 0.004, y + 0.0005), (borda + 0.008, y + 0.004), (borda + 0.016, y + 0.0005))), ouro, (False, False), True, 'd')
    pts = aneisDe(contorno, ((borda - 0.006, y),))[0]
    return [(x, z) for x, _, z in pts]


def deitada(p, x0, z0, x1, z1, y):
    return p.frame(0, y, 0, 0, -90), (x0, -z1, x1, -z0)


@fino('cs_roleta', 3.46, 1.66, 1.17, 'mesa de roleta: roda em -x, clientes em volta, crupiê em -z', frente=0.6, familia='tundra', solido=[(-1.7, 0, -0.8, 1.7, 0.92, 0.8), (-1.6, 0.9, -0.5, -0.6, 1.05, 0.5)])
def roletaRica(p, rng, i):
    y, c = 0.88, (-1.06, 0, 0)
    for x in (-1.28, 1.28):
        for z in (-0.48, 0.48): peTorneado(p, x, z, 0.7, 0.075)
    for z in (-0.48, 0.48): ripa(p, (-1.28, 0.2, z), (1.28, 0.2, z), 0.05, 0.05, nogueira, 0.01)
    ripa(p, (0, 0.2, -0.48), (0, 0.2, 0.48), 0.05, 0.05, nogueira, 0.01)
    tor(p, [(0.05, 0.225), (0.09, 0.24), (0.06, 0.28), (0.02, 0.32), (0.035, 0.36), (0.005, 0.4)], ouro, 12)
    contorno = contornoOval(3.4, 1.6, 0.5, 7)
    dentro_ = tampoFeltro(p, contorno, y)
    for x in (-0.95, -0.32, 0.32, 0.95):
        for s in (-1, 1):
            with p.frame(x, y - 0.14, s * 0.765, 0 if s > 0 else 180, 0): laminaFina(p, [(-0.2, -0.03), (0.2, -0.03), (0.23, 0), (0.2, 0.03), (-0.2, 0.03), (-0.23, 0)], 0.012, nogueiraClara, lambda u, v, t: (u, v, t)), prego(p, 0, 0, 0.012, 0.014, ouro)
    x0, z0, lx, lz = -0.3, -0.42, 0.122, 0.17
    with p.frame(0, y, 0, 0, -90):
        t = Pintura(p, -1.7, -0.8, 1.7, 0.8, 0.0)
        uv = lambda x, z: ((x + 1.7) / 3.4, (-z + 0.8) / 1.6)
        ret = lambda a, b, a2, b2, cor: t.pol([uv(a, b), uv(a2, b), uv(a2, b2), uv(a, b2)], cor)
        t.pol([uv(x, z) for x, z in dentro_], feltro)
        ret(x0 - 0.13, z0 - 0.008, x0 + lx * 12 + 0.13, z0 + lz * 3 + 0.008, marfim)
        ret(x0 - 0.122, z0, x0 - 0.004, z0 + lz * 3, 'LeafDark')
        for a in range(12):
            for b in range(3):
                num = a * 3 + 3 - b
                ret(x0 + a * lx + 0.004, z0 + b * lz + 0.004, x0 + (a + 1) * lx - 0.004, z0 + (b + 1) * lz - 0.004, rubro if num in vermelhos else preto)
        for b in range(3): ret(x0 + lx * 12 + 0.004, z0 + b * lz + 0.004, x0 + lx * 12 + 0.122, z0 + (b + 1) * lz - 0.004, feltroClaro)
        for a in range(3):
            u = x0 + a * lx * 4
            ret(u, z0 + lz * 3 + 0.008, u + lx * 4, z0 + lz * 3 + 0.124, marfim), ret(u + 0.005, z0 + lz * 3 + 0.008, u + lx * 4 - 0.005, z0 + lz * 3 + 0.118, feltroClaro)
        for a in range(6):
            u = x0 + a * lx * 2
            ret(u, z0 + lz * 3 + 0.124, u + lx * 2, z0 + lz * 3 + 0.24, marfim), ret(u + 0.005, z0 + lz * 3 + 0.124, u + lx * 2 - 0.005, z0 + lz * 3 + 0.234, (feltroClaro, feltroClaro, rubro, preto, feltroClaro, feltroClaro)[a])
        for a in range(12):
            for b in range(3): textoLeve(p, str(a * 3 + 3 - b), (x0 + (a + 0.5) * lx, -(z0 + (b + 0.5) * lz), 0.005), 0.075, marfim, largura=0.09)
        p.texto('0', (x0 - 0.062, -(z0 + lz * 1.5), 0.005), 0.11, marfim)
        for a in range(3): p.texto(('1 A 12', '13 A 24', '25 A 36')[a], (x0 + (a * 4 + 2) * lx, -(z0 + lz * 3 + 0.064), 0.005), 0.06, ouro, largura=0.4)
        for a in (0, 1, 4, 5): p.texto(('1-18', 'PAR', '', '', 'ÍMPAR', '19-36')[a], (x0 + (a * 2 + 1) * lx, -(z0 + lz * 3 + 0.18), 0.005), 0.055, ouro, largura=0.2)
    tor(p, [(0.5, y - 0.002), (0.515, y + 0.01), (0.5, y + 0.03), (0.5, y + 0.07), (0.52, y + 0.09), (0.515, y + 0.115), (0.49, y + 0.12), (0.475, y + 0.108), (0.44, y + 0.06), (0.4, y + 0.04)], lambda k, q: ouro if k == 0 else nogueiraClara if k in (5, 6) else nogueira, 44, c, tampas=(False, False))
    n = 37
    ponto = lambda a, r, h: (c[0] + math.sin(a) * r, h, math.cos(a) * r)
    for r0, r1, h0, h1, pinta in ((0.402, 0.33, y + 0.042, y + 0.034, 1), (0.33, 0.235, y + 0.034, y + 0.024, 2)):
        for q in range(n):
            a, b = math.tau * (q - 0.5) / n, math.tau * (q + 0.5) / n
            p.k.face([ponto(a, r0, h0), ponto(b, r0, h0), ponto(b, r1, h1), ponto(a, r1, h1)], 'LeafDark' if q == 0 else rubro if ordemRoda[q] in vermelhos else preto)
    for q in range(n):
        a = math.tau * q / n
        with p.frame(*ponto(a, 0.366, y + 0.0415), math.degrees(a), -90 + 6): textoLeve(p, str(ordemRoda[q]), (0, 0, 0.001), 0.04, marfim, largura=0.045)
        b = math.tau * (q + 0.5) / n
        ripa(p, ponto(b, 0.238, y + 0.03), ponto(b, 0.33, y + 0.039), 0.004, 0.012, ouro, 0, 'd')
    aro(p, (c[0], y + 0.037, 0), 0.331, 0.005, ouro, 'y', 44, 5)
    aro(p, (c[0], y + 0.043, 0), 0.403, 0.005, ouro, 'y', 44, 5)
    tor(p, [(0.238, y + 0.024), (0.232, y + 0.032), (0.15, y + 0.06), (0.07, y + 0.082), (0.055, y + 0.095), (0.05, y + 0.12), (0.026, y + 0.135), (0.02, y + 0.17), (0.034, y + 0.19), (0.03, y + 0.21), (0.014, y + 0.225), (0.022, y + 0.25), (0.003, y + 0.28)], lambda k, q: ouro if k == 0 or k > 3 else nogueiraClara if (q // 3) % 2 else nogueira, 24, c, tampas=(False, True))
    for q in range(4):
        a = math.tau * q / 4 + 0.35
        tubo(p, [ponto(a, 0.01, y + 0.2), ponto(a, 0.1, y + 0.2)], 0.008, ouro, 6), bolha(p, ponto(a, 0.105, y + 0.2), 0.017, ouro, 8, 5)
    for q in range(8):
        a = math.tau * q / 8 + 0.2
        with p.frame(*ponto(a, 0.459, y + 0.087), math.degrees(a), -52): laminaFina(p, [(0, -0.028), (0.012, 0), (0, 0.028), (-0.012, 0)], 0.008, ouro, lambda u, v, t: (u, v, t), em='d')
    bolha(p, ponto(0.62, 0.285, y + 0.044), 0.012, marfim, 8, 6)
    cores = ('BossReserved07', rubro, ouro, 'LichPurple', preto)
    for x, z, k, cor in ((-0.05, -0.33, 4, 0), (0.33, -0.15, 7, 1), (0.93, -0.36, 3, 2), (0.62, 0.02, 5, 3), (0.2, 0.155, 6, 4), (0.55, 0.28, 3, 0), (1.05, 0.02, 9, 2), (1.23, -0.34, 5, 1), (-0.36, -0.1, 3, 3), (0.86, 0.16, 2, 1)): ficha(p, x, y, z, k, cores[cor], 0.024)
    for a in range(5):
        for b in range(2): ficha(p, 0.55 + a * 0.056, y, -0.51 - b * 0.054, 9 - a - b * 2, cores[a], 0.024)
    with p.frame(-0.18, y + 0.006, -0.47, 100):
        tubo(p, [(0, 0.008, -0.42), (0, 0.008, 0.36)], 0.008, nogueiraClara, 7)
        ripa(p, (-0.1, 0.012, 0.36), (0.1, 0.012, 0.36), 0.012, 0.03, nogueira, 0.003)


@fino('cs_mesa_cartas', 2.12, 1.24, 1.02, 'mesa de vinte e um em meia-lua: jogadores em +z, crupiê em -z', frente=0.0, familia='tundra', solido=[(-0.95, 0, -0.6, 0.95, 0.92, 0.6)], variantes=2)
def mesaCartas(p, rng, i):
    y, pano = 0.86, (feltro, 'BossReserved02')[i]
    arco = [(math.cos(math.radians(a)) * 1.03, -0.42 + math.sin(math.radians(a)) * 1.0) for a in range(8, 173, 11)]
    contorno = [(1.0, -0.56)] + arco + [(-1.0, -0.56)]
    dentro_ = tampoFeltro(p, contorno, y, pano, borda=0.1)
    for s in (-1, 1):
        with p.frame(s * 0.42, 0, -0.1):
            macio(p, -0.1, 0.06, -0.24, 0.1, 0.68, 0.24, nogueira, 0.05, 0.012, 3, 1)
            macio(p, -0.15, 0, -0.34, 0.15, 0.07, 0.34, nogueiraClara, 0.06, 0.02, 3, 1)
            for z in (-0.243, 0.243): frisaP(p, z, 0.066, 0.16, 0.58)
            macio(p, -0.12, 0.655, -0.27, 0.12, 0.675, 0.27, ouro, 0.05, 0.006, 3, 1)
    ripa(p, (-0.34, 0.2, -0.1), (0.34, 0.2, -0.1), 0.06, 0.05, nogueira, 0.012)
    with p.frame(0, y, 0, 0, -90):
        t = Pintura(p, -1.05, -0.6, 1.05, 0.6, 0.0)
        uv = lambda x, z: ((x + 1.05) / 2.1, (-z + 0.6) / 1.2)
        t.pol([uv(x, z) for x, z in dentro_], pano)
        faixa = lambda r0, r1, a0, a1, cor: [t.pol([uv(math.cos(math.radians(a)) * r, -0.42 + math.sin(math.radians(a)) * r) for a, r in ((q, r0), (q + 5, r0), (q + 5, r1), (q, r1))], cor, False) for q in range(a0, a1, 5)] and t.sobe()
        faixa(0.4, 0.408, 20, 160, ouro), faixa(0.56, 0.568, 20, 160, ouro)
        for k in range(5):
            a = math.radians(26 + 32 * k)
            u, z = math.cos(a) * 0.72, -0.42 + math.sin(a) * 0.72
            t.bola(*uv(u, z), 0.034, marfim, 20), t.bola(*uv(u, z), 0.03, pano, 20)
            naipe(t, naipes[k % 4], *uv(u, z), 0.014, ouro)
    for k, ch in enumerate('VINTE E UM'):
        a = math.radians(44 + k * 10.2)
        if ch != ' ':
            with p.frame(math.cos(a) * 0.484, y, -0.42 + math.sin(a) * 0.484, 90 - math.degrees(a), -90): p.texto(ch, (0, 0, 0.005), 0.075, ouro)
    macio(p, -0.34, y + 0.0005, -0.45, 0.34, y + 0.03, -0.3, nogueira, 0.02, 0.006, 2, 1)
    for k in range(7):
        x = -0.27 + k * 0.09
        with p.frame(x, y + 0.036, -0.435, 0, 0): tor(p, [(0.024, 0), (0.024, 0.02 + 0.09 * ((k * 5) % 4 + 1) / 4)], lambda a, s: marfim if s % 4 == 0 else ('BossReserved07', rubro, ouro, preto, 'LichPurple', 'LeafDark', rubro)[k], 12, (0, 0, 0), 'z', liso=False)
    with p.frame(0.62, y, -0.38, -24):
        p.prisma([(-0.1, 0), (0.12, 0), (0.12, 0.028), (-0.02, 0.1), (-0.1, 0.1)], 'x', -0.055, 0.055, preto)
        p.prisma([(0.02, 0.079), (0.121, 0.029), (0.121, 0.032), (0.02, 0.084)], 'x', -0.04, 0.04, marfim)
        for s in (-1, 1): ripa(p, (s * 0.057, 0.1, -0.1), (s * 0.057, 0.1, -0.02), 0.006, 0.006, ouro, 0)
    for k, mao in enumerate((((1, 'A'), (3, 'K')), ((0, '9'), (2, '7'), (1, '3')), ((2, 'Q'), (0, '8')))):
        a = math.radians((58, 90, 154)[k])
        leque(p, math.cos(a) * 0.6, y + 0.001, -0.42 + math.sin(a) * 0.6, 90 - math.degrees(a), mao)
    carta(p, -0.06, y + 0.001, -0.15, 6, 1, 'K'), carta(p, 0.05, y + 0.001, -0.15, -4, 0, 'A', True)
    for k in range(4):
        a = math.radians(26 + 32 * k)
        pilhas(p, math.cos(a) * 0.79, y, -0.42 + math.sin(a) * 0.79, ((0, 0, 4 + k, 'BossReserved07'), (0.05, 0.01, 7 - k, rubro), (-0.048, 0.006, 3, ouro)))
    copoUisque(p, -0.36, y, 0.36), tacaRasa(p, 0.78, y, 0.13)


def frisaP(p, z, w, y0, y1):
    s = 1 if z > 0 else -1
    with p.frame(0, 0, z, 0 if s > 0 else 180): frisa(p, -w, y0, w, y1, ((0, -0.002), (0.004, 0.008), (0.014, 0.008), (0.018, -0.002)), ouro, 'd')


def copoUisque(p, x, y, z, h=0.085, r=0.036):
    tor(p, [(r * 0.86, y), (r, y + h), (r * 0.9, y + h), (r * 0.78, y + h * 0.5)], 'Frost', 10, (x, 0, z), tampas=(True, False), liso=False)
    tor(p, [(r * 0.8, y + h * 0.5), (r * 0.84, y + h * 0.56)], 'BruteDark', 10, (x, 0, z))
    cx(p, x - 0.012, y + h * 0.5, z - 0.014, x + 0.012, y + h * 0.78, z + 0.008, 'Frost', 0.003, 'd')


@fino('cs_poquer', 2.62, 1.52, 0.9, 'mesa oval de pôquer com mãos, pilhas de fichas e abajur apagado; oito lugares', frente=0.5, familia='tundra', solido=[(-1.25, 0, -0.55, 1.25, 0.88, 0.55), (-0.9, 0, -0.74, 0.9, 0.88, 0.74)], variantes=2)
def mesaPoquer(p, rng, i):
    y, pano = 0.8, (vinhoClaro, feltro)[i]
    contorno = contornoOval(2.58, 1.48, 0.7, 8)
    dentro_ = tampoFeltro(p, contorno, y, pano, preto, nogueira, 0.16)
    for x in (-0.62, 0.62):
        tor(p, [(0.12, 0.09), (0.09, 0.14), (0.075, 0.2), (0.14, 0.36), (0.15, 0.44), (0.08, 0.54), (0.12, 0.6), (0.2, 0.63)], nogueira, 16, (x, 0, 0))
        tor(p, [(0.142, 0.385), (0.156, 0.4), (0.152, 0.42)], ouro, 16, (x, 0, 0))
        for s in (-1, 1): varreFina(p, suaveFina([(x, 0.15, s * 0.06), (x, 0.16, s * 0.2), (x, 0.07, s * 0.36), (x, 0.03, s * 0.46)], 3), 0.09, 0.06, nogueira, escala=lambda t: 1 - t * 0.35), bolha(p, (x, 0.035, s * 0.465), (0.034, 0.035, 0.04), ouro, 8, 5)
    ripa(p, (-0.55, 0.3, 0), (0.55, 0.3, 0), 0.06, 0.08, nogueiraClara, 0.015)
    with p.frame(0, y, 0, 0, -90):
        t = Pintura(p, -1.3, -0.75, 1.3, 0.75, 0.0)
        uv = lambda q, f=1.0: ((q[0] * f + 1.3) / 2.6, (-q[1] * f + 0.75) / 1.5)
        t.pol([uv(q) for q in dentro_], pano)
        for f, cor in ((0.8, ouro), (0.785, pano)): t.pol([uv(q, f) for q in dentro_], cor)
        for k in range(4): naipe(t, naipes[k], 0.38 + k * 0.08, 0.27, 0.017, ouro)
    for k, (tp, v) in enumerate(((3, '10'), (3, 'J'), (3, 'Q'), (3, 'K'), (1, '2'))): carta(p, 0.17 - k * 0.083, y + 0.001, 0.0, rng.uniform(-3, 3), tp, v, s=1.05)
    pilhas(p, 0.03, y, -0.2, ((0, 0, 6, ouro), (0.06, 0.02, 9, preto), (-0.055, 0.01, 4, rubro), (0.02, -0.055, 7, 'LichPurple'), (0.1, -0.04, 2, rubro), (-0.1, -0.03, 3, ouro)))
    for k in range(8):
        a = math.tau * (k + 0.5) / 8
        x, z = math.sin(a) * 0.92, math.cos(a) * 0.45
        yaw = math.degrees(math.atan2(x * 0.4, z))
        if k % 3 == 2: leque(p, x, y + 0.001, z, yaw, ((1, 'A'), (2, '4')), 0.95)
        else: leque(p, x, y + 0.001, z, yaw, ((-1, ''), (-1, '')), 0.95)
        pilhas(p, x * 0.93 + 0.12 * math.cos(a), y, z * 0.92, ((0, 0, 3 + k % 5, ('BossReserved07', rubro, ouro, preto)[k % 4]), (0.05, 0.012, 2 + (k * 3) % 6, (ouro, preto, rubro)[k % 3])))
    for x, z in ((-0.98, 0.1), (0.52, 0.44)): copoUisque(p, x, y, z)
    tor(p, [(0.05, y), (0.055, y + 0.012), (0.045, y + 0.022), (0.036, y + 0.01)], 'VisorShine', 14, (-0.5, 0, 0.45), tampas=(True, True))
    tubo(p, [(-0.5, y + 0.02, 0.44), (-0.43, y + 0.034, 0.46)], 0.008, nogueira, 7), tubo(p, [(-0.508, y + 0.017, 0.4377), (-0.5, y + 0.02, 0.44)], 0.0082, 'Smoke', 7, em='d')


@fino('cs_dados', 3.06, 1.5, 1.12, 'mesa de dados de borda alta; jogadores em volta, crupiê em -z', frente=0.6, familia='tundra', solido=[(-1.5, 0, -0.72, 1.5, 1.08, 0.72)])
def mesaDados(p, rng, i):
    y = 0.8
    for x in (-1.12, 0, 1.12):
        for z in (-0.42, 0.42): peTorneado(p, x, z, 0.68, 0.075)
    fora_ = contornoOval(3.0, 1.44, 0.42, 7)
    p.aneis(aneisDe(fora_, ((0.06, 0.66), (0.015, 0.68), (0.0, 0.72), (0.012, 0.76), (0.012, 1.0), (0.0, 1.02), (-0.02, 1.05), (-0.01, 1.085), (0.03, 1.1), (0.08, 1.1), (0.11, 1.08), (0.11, 1.03), (0.12, 1.02), (0.12, y))), lambda k, q: ouro if k == 2 else nogueiraClara if 6 <= k <= 8 else feltroClaro if k >= 11 else nogueira, (True, False), True)
    dentro_ = [(x, z) for x, _, z in aneisDe(fora_, ((0.118, y),))[0]]
    m = len(dentro_)
    for q in range(0, m):
        a, b = Vector(dentro_[q]), Vector(dentro_[(q + 1) % m])
        L = (b - a).length
        k = max(1, round(L / 0.12))
        for w in range(k):
            c = a.lerp(b, (w + 0.5) / k)
            d = (b - a).normalized()
            with p.frame(c.x, 0.93, c.y, math.degrees(math.atan2(-d.y, d.x)) + 180, 0):
                meia = min(0.05, L / k * 0.46)
                p.aneis([[(-meia, 0, 0), (0, -0.06, 0), (meia, 0, 0), (0, 0.06, 0)], [(-0.003, 0, 0.016), (0, -0.003, 0.016), (0.003, 0, 0.016), (0, 0.003, 0.016)]], 'LeafDark', (False, True), em='d')
    with p.frame(0, y, 0, 0, -90):
        t = Pintura(p, -1.5, -0.72, 1.5, 0.72, 0.0)
        uv = lambda x, z: ((x + 1.5) / 3.0, (-z + 0.72) / 1.44)
        ret = lambda a, b, a2, b2, cor: t.pol([uv(a, b), uv(a2, b), uv(a2, b2), uv(a, b2)], cor)
        t.pol([uv(x, z) for x, z in dentro_], feltro)
        for s in (-1, 1):
            a, b = sorted((s * 0.25, s * 1.22))
            ret(a, -0.42, b, 0.42, marfim), ret(a + 0.006, -0.414, b - 0.006, 0.414, feltro)
            for k in range(6):
                u = a + 0.006 + (b - a - 0.012) * k / 6
                ret(u, -0.414, u + (b - a - 0.012) / 6 - 0.005, -0.2, (feltroClaro, vinhoClaro)[k % 2])
            ret(a + 0.006, -0.194, b - 0.006, -0.19, marfim), ret(a + 0.006, -0.02, b - 0.006, -0.016, marfim), ret(a + 0.006, 0.2, b - 0.006, 0.204, marfim)
        ret(-0.2, -0.42, 0.2, 0.42, marfim), ret(-0.194, -0.414, 0.194, 0.414, vinhoClaro)
        for s in (-1, 1):
            for k, txt in enumerate(('4', '5', '6', '8', '9', '10')): p.texto(txt, (s * 0.735 + 0.404 - k * 0.1617, 0.307, 0.005), 0.1, marfim, largura=0.12)
            p.texto('VEM', (s * 0.735, 0.105, 0.005), 0.12, rubro), p.texto('CAMPO', (s * 0.735, -0.092, 0.005), 0.12, ouro), p.texto('LINHA DA SORTE', (s * 0.735, -0.31, 0.005), 0.085, marfim, largura=0.8)
        for k, txt in enumerate(('SETE', 'ONZE', 'DOZE')): p.texto(txt, (0, 0.27 - k * 0.27, 0.005), 0.1, ouro, largura=0.32)
    for x, z, yaw, f in ((-0.44, 0.1, 24, 5), (-0.3, -0.02, -38, 2)): dado(p, x, y, z, yaw, f, 0.036)
    pilhas(p, 0.55, y, 0.31, ((0, 0, 6, rubro), (0.06, 0.02, 4, ouro), (-0.055, 0.0, 8, preto)), 0.024)
    pilhas(p, -0.9, y, 0.1, ((0, 0, 3, 'BossReserved07'), (0.055, -0.01, 5, rubro)), 0.024)
    pilhas(p, 0.0, y, -0.5, tuple(((k % 6 - 2.5) * 0.056, -0.03 * (k // 6), 10 - k % 6, (rubro, ouro, preto, 'LichPurple', 'BossReserved07', 'LeafDark')[k % 6]) for k in range(6)), 0.024)


def dado(p, x, y, z, yaw, topo, s=0.03, cor=rubro):
    with p.frame(x, y, z, yaw):
        macio(p, -s / 2, 0, -s / 2, s / 2, s, s / 2, cor, s * 0.16, s * 0.1, 2, 1)
        pintas = {1: ((0, 0),), 2: ((-1, -1), (1, 1)), 3: ((-1, -1), (0, 0), (1, 1)), 4: ((-1, -1), (1, 1), (-1, 1), (1, -1)), 5: ((-1, -1), (1, 1), (-1, 1), (1, -1), (0, 0)), 6: ((-1, -1), (1, 1), (-1, 1), (1, -1), (-1, 0), (1, 0))}
        for f, yw, pt in ((topo, 0, -90), (topo % 3 + 1, 0, 0), (topo % 4 + 2, 90, 0), ((topo + 1) % 6 + 1, -90, 0), (6 - topo % 3, 180, 0)):
            with p.frame(0, s / 2, 0, yw, pt):
                for u, v in pintas[f]: p.disco((u * s * 0.25, v * s * 0.25, s / 2 + 0.0012), s * 0.09, marfim, 7, 'd')


@fino('cs_caca_niquel', 0.72, 0.72, 1.83, 'caça-níquel antigo de ferro fundido em coluna de nogueira, com rolos, alavanca e moedas; deixe 0,8 m na frente para banqueta', frente=0.2, familia='tundra', variantes=3, luz=(0, 1.55, 0.5), brilho=('LureGlow', 2.6, 0.7), centra='')
def cacaNiquelVelho(p, rng, i):
    cor, claro, nome = ((vinhoClaro, rubro, 'SORTE'), ('BossReserved02', 'BossReserved07', 'AURORA'), ('PineDark', 'LeafDark', 'FORTUNA'))[i]
    macio(p, -0.3, 0, -0.29, 0.3, 0.07, 0.27, preto, 0.04, 0.02, 2, 1)
    macio(p, -0.26, 0.07, -0.26, 0.26, 0.74, 0.23, nogueira, 0.04, 0.01, 3, 1)
    with p.frame(0, 0, 0.23):
        laminaFina(p, [(-0.19, 0.14), (0.19, 0.14), (0.19, 0.58), (0.12, 0.66), (0, 0.69), (-0.12, 0.66), (-0.19, 0.58)][::-1], 0.012, nogueiraClara, lambda u, v, t: (u, v, t))
        t = Pintura(p, -0.15, 0.2, 0.15, 0.6, 0.0175)
        t.bola(0.5, 0.5, 0.36, ouro, 24), t.bola(0.5, 0.5, 0.33, cor, 24), naipe(t, naipes[(i * 2 + 1) % 4], 0.5, 0.5, 0.2, ouro)
    macio(p, -0.3, 0.74, -0.28, 0.3, 0.79, 0.26, ouroVelho, 0.04, 0.012, 3, 1)
    perfil = [(-0.25, 0.783), (0.25, 0.783), (0.25, 0.99), (0.2, 1.03), (0.17, 1.42), (0.12, 1.52), (-0.02, 1.58), (-0.2, 1.58), (-0.25, 1.52)]
    p.prisma(perfil, 'x', -0.245, 0.245, cor, 'k', False, 0.01)
    for s in (-1, 1): varreFina(p, [(s * 0.247, h, z) for z, h in perfil[1:8]], 0.026, 0.022, ouro)
    with p.frame(0, 1.225, 0.185, 0, -4.4):
        frisa(p, -0.2, -0.1, 0.2, 0.1, ((0, 0), (0.004, 0.024), (0.022, 0.024), (0.03, 0.002)), ouro)
        cx(p, -0.18, -0.08, -0.004, 0.18, 0.08, 0.0075, preto, 0)
        for k in range(3):
            x = 0.115 - k * 0.115
            m = 9
            linhas = [[(x + e, math.sin(math.radians(-60 + 120 * q / m)) * 0.092, -0.036 + math.cos(math.radians(-60 + 120 * q / m)) * 0.055) for q in range(m + 1)] for e in (-0.05, 0.05)]
            for q in range(m): p.k.face([linhas[0][q], linhas[1][q], linhas[1][q + 1], linhas[0][q + 1]], marfim)
            for g, v in ((0, 0.0225), (-1, 0.014), (1, 0.014)):
                with p.frame(x, g * 0.058, v - 0.001, 0, -g * 28): simbolo(p, (k * 2 + g + i) % 4, 0.032 if g == 0 else 0.024)
        for s in (-1, 1): p.prisma([(s * 0.2, 0.012), (s * 0.2, -0.012), (s * 0.176, 0)][::s], 'z', 0.02, 0.03, rubro, 'd')
    with p.frame(0, 1.42, 0.172, 0, -26):
        macio(p, -0.19, -0.045, 0, 0.19, 0.075, 0.018, ouro, 0.02, 0.005, 2, 1, 'z')
        macio(p, -0.175, -0.03, 0.012, 0.175, 0.06, 0.022, 'LureGlow', 0.014, 0.003, 2, 1, 'z', 'g')
        letreiro(p, nome, (0, 0.015, 0.0275), 0.062, vinhoClaro, em='k', largura=0.31, fina=2)
    varreFina(p, suaveFina([(-0.2, 1.56, 0.02), (-0.16, 1.66, 0.02), (-0.06, 1.71, 0.02), (0, 1.79, 0.02), (0.06, 1.71, 0.02), (0.16, 1.66, 0.02), (0.2, 1.56, 0.02)], 2), 0.05, 0.03, ouro, lado=(0, 0, 1))
    p.prisma([(-0.17, 1.575), (0.17, 1.575), (0.13, 1.65), (0.05, 1.69), (0, 1.75), (-0.05, 1.69), (-0.13, 1.65)], 'z', 0.004, 0.034, claro)
    bolha(p, (0, 1.655, 0.036), (0.034, 0.034, 0.016), 'LureGlow', 10, 5, 'g')
    for q in range(5): bolha(p, (math.sin(math.radians(-60 + 30 * q)) * 0.105, 1.6 + math.cos(math.radians(-60 + 30 * q)) * 0.05, 0.036), 0.0095, 'HotSpark', 6, 4, 'g')
    macio(p, -0.17, 0.83, 0.235, 0.17, 0.96, 0.262, ouro, 0.03, 0.008, 3, 1, 'z')
    macio(p, -0.13, 0.86, 0.255, 0.13, 0.935, 0.2645, preto, 0.02, 0.002, 2, 1, 'z')
    n = 9
    bandeja = [[(math.cos(math.pi * q / n) * 0.16 * e, 0.8 + h, 0.25 + math.sin(math.pi * q / n) * 0.095 * e) for q in range(n + 1)] for e, h in ((0.8, 0.0), (1.0, 0.045), (0.93, 0.045), (0.76, 0.012))]
    p.aneis(bandeja, ouroVelho, (True, True))
    for q in range(9): tor(p, [(0.016, 0), (0.016, 0.004)], (ouro, 'Coin')[q % 2], 8, (rng.uniform(-0.085, 0.085), 0.8135 + 0.0042 * (q % 4), 0.27 + rng.uniform(-0.004, 0.028)), em='d')
    macio(p, 0.11, 1.03, 0.2, 0.17, 1.1, 0.222, ouro, 0.012, 0.004, 2, 1, 'z'), cx(p, 0.137, 1.045, 0.221, 0.143, 1.085, 0.2255, preto, 0, 'd')
    tor(p, [(0.06, 0.24), (0.06, 0.262), (0.035, 0.272), (0.035, 0.3), (0.02, 0.305)], ouro, 14, (0, 1.1, 0), 'x')
    tubo(p, suaveFina([(0.286, 1.1, 0), (0.3, 1.2, 0.02), (0.31, 1.36, 0.03), (0.31, 1.47, 0.03)], 3), 0.013, 'SteelGrayLight', 7)
    bolha(p, (0.31, 1.49, 0.03), 0.034, rubro, 10, 7)


def simbolo(p, k, s):
    if k == 0:
        p.texto('7', (0, 0, 0.002), s * 2.0, rubro)
        return
    t = Pintura(p, -s, -s, s, s, 0.002)
    if k == 1:
        t.traco([(0.32, 0.4), (0.4, 0.75), (0.62, 0.95)], 0.1 * s, 'LeafDark'), t.traco([(0.7, 0.38), (0.66, 0.7), (0.62, 0.95)], 0.1 * s, 'LeafDark')
        t.bola(0.3, 0.3, 0.2, rubro, 10), t.bola(0.7, 0.26, 0.2, rubro, 10)
    if k == 2: t.pol([(0.12, 0.16), (0.88, 0.16), (0.74, 0.32), (0.7, 0.62), (0.58, 0.82), (0.42, 0.82), (0.3, 0.62), (0.26, 0.32)], ouroVelho), t.bola(0.5, 0.1, 0.09, nogueira, 8)
    if k == 3: naipe(t, 'ouros', 0.5, 0.5, 0.46, 'BossReserved07'), naipe(t, 'ouros', 0.5, 0.5, 0.22, 'BossReserved03')


@fino('cs_gaiola', 4.24, 0.86, 2.86, 'gaiola do caixa: dois guichês de latão; cliente em +z, caixa atende em -z', frente=1.2, familia='tundra', luz=(0, 2.4, 0.7), brilho=('LureGlow', 6.0, 1.6), solido=[(-2.1, 0, -0.36, 2.1, 1.12, 0.36), (-2.1, 1.1, -0.06, 2.1, 2.84, 0.06)])
def gaiolaCaixa(p, rng, i):
    macio(p, -2.08, 0, -0.3, 2.08, 0.1, 0.3, preto, 0.02, 0.012, 2, 1)
    macio(p, -2.05, 0.1, -0.27, 2.05, 1.02, 0.27, nogueira, 0.02, 0.008, 2, 1)
    for k in range(5):
        x = -1.62 + 0.81 * k
        almofadaPorta(p, x - 0.31, 0.2, x + 0.31, 0.92, 0.268, 0.03, nogueiraClara, 0.05)
        with p.frame(0, 0, 0.268): frisa(p, x - 0.36, 0.15, x + 0.36, 0.97, ((0, 0), (0.004, 0.016), (0.02, 0.016), (0.03, 0)), ouro)
    macio(p, -2.11, 1.02, -0.4, 2.11, 1.07, 0.4, 'Marble', 0.04, 0.014, 3, 2)
    tubo(p, [(-2.0, 0.17, 0.38), (2.0, 0.17, 0.38)], 0.02, ouro, 9)
    for x in (-1.98, -1.0, 0, 1.0, 1.98): tubo(p, [(x, 0.2, 0.26), (x, 0.17, 0.32), (x, 0.17, 0.38)], 0.013, ouro, 7), tor(p, [(0.032, 0), (0.026, 0.012)], ouro, 10, (x, 0.2, 0.268), 'z', em='d')
    guiches = (-1.0, 1.0)
    for x in (-2.03, 0, 2.03):
        macio(p, x - 0.055, 1.07, -0.055, x + 0.055, 2.42, 0.055, nogueira, 0.012, 0.004, 2, 1)
        for h in (1.064, 2.33): macio(p, x - 0.07, h, -0.07, x + 0.07, h + 0.085, 0.07, ouro, 0.014, 0.02, 2, 2)
    for gx in guiches:
        meia = 0.94
        for q in range(17):
            x = gx - meia + 2 * meia * q / 16
            dentro_ = abs(x - gx) < 0.33
            y0 = 1.07 if not dentro_ else 1.5 + math.sqrt(max(0, 0.33 ** 2 - (x - gx) ** 2)) * 0.62
            tubo(p, [(x, y0, 0), (x, 2.42, 0)], 0.0095, ouro, 6)
            if not dentro_ and q % 2: bolha(p, (x, 1.42, 0), 0.02, ouro, 6, 4, 'd')
        for y in (1.2, 1.78, 2.2):
            if y > 1.72: ripa(p, (gx - meia, y, 0), (gx + meia, y, 0), 0.03, 0.014, ouro, 0.003)
            else:
                for s in (-1, 1): ripa(p, (gx + s * 0.34, y, 0), (gx + s * meia, y, 0), 0.03, 0.014, ouro, 0.003)
        arco = [(gx + s_, y_, 0) for s_, y_ in [(-0.34, 1.07), (-0.34, 1.5)] + [(-math.cos(math.radians(a)) * 0.34, 1.5 + math.sin(math.radians(a)) * 0.215) for a in range(20, 161, 20)] + [(0.34, 1.5), (0.34, 1.07)]]
        tubo(p, arco, 0.019, ouro, 8)
        n = 18
        for k in range(3): aro(p, (gx + (-0.62, 0, 0.62)[k], 1.99, 0), 0.15, 0.009, ouro, 'z', n, 6)
        for k in range(3):
            c = gx + (-0.62, 0, 0.62)[k]
            for q in range(4):
                a = math.tau * q / 4 + math.pi / 4
                tubo(p, suaveFina([(c, 1.99, 0), (c + math.cos(a) * 0.06 - math.sin(a) * 0.03, 1.99 + math.sin(a) * 0.06 + math.cos(a) * 0.03, 0), (c + math.cos(a) * 0.15, 1.99 + math.sin(a) * 0.15, 0)], 2), 0.007, ouro, 5, em='d')
            bolha(p, (c, 1.99, 0), (0.026, 0.026, 0.02), ouro, 8, 5)
        macio(p, gx - 0.24, 1.0705, -0.2, gx + 0.24, 1.082, 0.24, ouroVelho, 0.03, 0.004, 3, 1), macio(p, gx - 0.19, 1.076, -0.15, gx + 0.19, 1.0845, 0.19, preto, 0.02, 0.001, 2, 1)
        for q in range(4): cedulas(p, gx - 0.1 + 0.07 * (q % 2) * 2, 1.0855 + 0.016 * (q // 2), 0.02, 4 * q)
        pilhas(p, gx + 0.52, 1.07, 0.16, ((0, 0, 9, rubro), (0.055, 0, 6, ouro), (0.11, 0.004, 11, preto), (0.03, 0.05, 4, 'BossReserved07')), 0.024)
        tor(p, [(0.04, 1.07), (0.04, 1.078), (0.008, 1.082), (0.007, 1.1), (0.032, 1.104), (0.034, 1.12), (0.02, 1.138), (0.004, 1.143)], ouro, 12, (gx - 0.55, 0, 0.2))
    macio(p, -2.1, 2.42, -0.11, 2.1, 2.52, 0.11, nogueira, 0.02, 0.012, 2, 1)
    macio(p, -2.12, 2.52, -0.13, 2.12, 2.56, 0.13, ouro, 0.02, 0.01, 2, 1)
    laminaFina(p, [(-1.0, 2.55), (1.0, 2.55), (0.94, 2.72), (0.5, 2.78), (0, 2.85), (-0.5, 2.78), (-0.94, 2.72)], 0.08, nogueira, lambda u, v, t: (u, v, t - 0.04), 0.012)
    macio(p, -0.8, 2.575, 0.036, 0.8, 2.72, 0.056, 'LureGlow', 0.03, 0.004, 3, 1, 'z', 'g')
    letreiro(p, 'CAIXA', (0, 2.648, 0.0615), 0.1, vinho, em='k', largura=1.2)
    for s in (-1, 1): bolha(p, (s * 1.98, 2.62, 0), (0.06, 0.07, 0.06), 'LureGlow', 10, 7, 'g'), tor(p, [(0.05, 2.555), (0.03, 2.57)], ouro, 10, (s * 1.98, 0, 0))


def cedulas(p, x, y, z, yaw=0, cor='CactusDark', n=1, h=0.015):
    with p.frame(x, y, z, yaw):
        for q in range(n):
            cx(p, -0.036, q * h, -0.075, 0.036, q * h + h - 0.001, 0.075, cor, 0, topo='TrinitLight')
            cx(p, -0.0375, q * h - 0.0002, -0.016, 0.0375, q * h + h + 0.001, 0.016, marfim, 0, 'd')


def pingo(p, x, y, z, s=0.03, em='c', n=5): p.aneis([[(x + math.cos(math.tau * q / n) * r, y - h, z + math.sin(math.tau * q / n) * r) for q in range(n)] for r, h in ((0.001, 0), (s * 0.42, s * 0.75), (s * 0.34, s * 1.35), (0.001, s * 2.0))], 'Frost', em=em)


def fioCristal(p, a, b, cai, n, s=0.018):
    a, b = Vector(a), Vector(b)
    for q in range(n):
        t = (q + 0.5) / n
        c = a.lerp(b, t) + Vector((0, -cai * 4 * t * (1 - t), 0))
        bolha(p, tuple(c), s * 0.8, 'Frost', 4, 2, 'c', liso=False)
    tubo(p, [tuple(a.lerp(b, q / 4) + Vector((0, -cai * 4 * (q / 4) * (1 - q / 4), 0))) for q in range(5)], 0.003, ouro, 3, em='d')


@fino('cs_lustre', 2.44, 2.44, 3.5, 'lustre de cristal do salão alto: 0 tem dois andares, 1 tem um; pé-direito de 7 m', onde='teto', variantes=2, solido=None, familia='tundra', luz=(0, -2.6, 0), brilho=('LureGlow', 17.0, 3.4), centra='')
def lustreGrande(p, rng, i):
    tor(p, [(0.004, 0), (0.24, 0), (0.26, -0.03), (0.2, -0.07), (0.08, -0.12), (0.03, -0.18)][::-1], ouro, 20)
    m = 5
    for q in range(m):
        y = -0.16 - q * 0.19
        aro(p, (0, y - 0.05, 0), 0.034, 0.009, ouro, 'z' if q % 2 else 'x', 8, 5, ex=0.75, em='d')
    tubo(p, [(0, -0.1, 0), (0, -1.25, 0)], 0.012, ouro, 6)
    tor(p, [(0.02, -3.2), (0.05, -3.17), (0.09, -3.1), (0.05, -3.02), (0.04, -2.94), (0.13, -2.86), (0.2, -2.74), (0.18, -2.66), (0.06, -2.56), (0.05, -2.3), (0.09, -2.22), (0.06, -2.12), (0.05, -1.9), (0.13, -1.8), (0.11, -1.7), (0.04, -1.6), (0.035, -1.36), (0.08, -1.28), (0.015, -1.2)], ouro, 16)
    pingo(p, 0, -3.18, 0, 0.13, n=8)
    bandas = ((10, 1.12, -2.66, -2.42), (6, 0.66, -1.76, -1.55))
    for n, r, y0, y1 in bandas[:2 - i]:
        pontas = []
        for q in range(n):
            a = math.tau * q / n + (0.3 if n == 6 else 0)
            c, s = math.cos(a), math.sin(a)
            P = lambda e, h: (c * e, h, s * e)
            tubo(p, suaveFina([P(0.06, y0), P(r * 0.35, y0 - 0.16), P(r * 0.72, y0 - 0.12), P(r * 0.98, y1 - 0.13), P(r, y1)], 2), [0.022, 0.02, 0.018, 0.017, 0.016], ouro, 6)
            tubo(p, suaveFina([P(r * 0.55, y0 - 0.15), P(r * 0.62, y0 + 0.02), P(r * 0.5, y0 + 0.08), P(r * 0.44, y0 + 0.01)], 2), 0.009, ouro, 5, em='d')
            tor(p, [(0.015, y1 - 0.015), (0.08, y1 + 0.03)], ouro, 8, (c * r, 0, s * r))
            tor(p, [(0.017, y1 + 0.03), (0.017, y1 + 0.14)], marfim, 7, (c * r, 0, s * r))
            tor(p, [(0.014, y1 + 0.135), (0.024, y1 + 0.17), (0.002, y1 + 0.25)], 'LureGlow', 5, (c * r, 0, s * r), em='g')
            for g in range(2):
                b = a + math.pi * (g + 0.5)
                pingo(p, c * r + math.cos(b) * 0.074, y1 + 0.018, s * r + math.sin(b) * 0.074, 0.03, n=4)
            pontas.append(P(r, y1 - 0.02))
        for q in range(n): fioCristal(p, pontas[q], pontas[(q + 1) % n], 0.17, 4, 0.027)
        for q in range(n): fioCristal(p, (pontas[q][0] * 0.98, pontas[q][1], pontas[q][2] * 0.98), (pontas[q][0] * 0.07, y1 + 0.42, pontas[q][2] * 0.07), 0.1, 4, 0.023)
    for r, y, n in ((0.2, -2.73, 9), (0.125, -1.8, 6)):
        for q in range(n): pingo(p, math.cos(math.tau * q / n) * r, y, math.sin(math.tau * q / n) * r, 0.05, n=4)


@fino('cs_pendente', 0.76, 0.84, 1.0, 'pendente de três globos sobre mesa de jogo ou bar', onde='teto', solido=None, familia='tundra', luz=(0, -0.95, 0), brilho=('LureGlow', 8.0, 1.9), centra='')
def pendenteDeco(p, rng, i):
    tor(p, [(0.02, -0.06), (0.09, -0.04), (0.1, 0.0), (0.004, 0.0)], ouro, 14)
    tubo(p, [(0, -0.03, 0), (0, -0.8, 0)], 0.013, ouro, 7)
    tor(p, [(0.01, -0.98), (0.03, -0.92), (0.055, -0.84), (0.03, -0.77), (0.013, -0.74)], ouro, 12)
    for q in range(3):
        a = math.tau * q / 3
        c, s = math.cos(a), math.sin(a)
        tubo(p, suaveFina([(c * 0.03, -0.85, s * 0.03), (c * 0.16, -0.94, s * 0.16), (c * 0.3, -0.88, s * 0.3), (c * 0.33, -0.8, s * 0.33)], 2), 0.012, ouro, 6)
        tor(p, [(0.015, -0.82), (0.066, -0.785), (0.05, -0.78)], ouro, 12, (c * 0.33, 0, s * 0.33))
        tor(p, [(0.05, -0.785), (0.112, -0.72), (0.112, -0.61), (0.002, -0.545)], 'LureGlow', 9, (c * 0.33, 0, s * 0.33), em='g')


@fino('cs_arandela', 0.5, 0.17, 0.6, 'arandela em leque de latão e vidro leitoso; base a 1,9 m', onde='parede', solido=None, familia='tundra', luz=(0, 0.4, 0.3), brilho=('LureGlow', 6.5, 1.4))
def arandelaDeco(p, rng, i):
    laminaFina(p, [(-0.05, 0.02), (0.05, 0.02), (0.075, 0.2), (0.05, 0.36), (-0.05, 0.36), (-0.075, 0.2)], 0.024, ouro, lambda u, v, t: (u, v, t))
    tor(p, [(0.01, 0.0), (0.035, 0.03), (0.03, 0.06), (0.05, 0.12), (0.06, 0.15)], ouro, 12, (0, 0, 0.09))
    ripa(p, (0, 0.11, 0.01), (0, 0.11, 0.09), 0.03, 0.03, ouro, 0.006)
    for q in range(5):
        a = math.radians(-46 + 23 * q)
        e = lambda r, w: [(math.sin(a) * r + math.cos(a) * w, 0.14 + math.cos(a) * r - math.sin(a) * w)]
        alto = 0.44 - abs(q - 2) * 0.055
        laminaFina(p, e(0.0, -0.012) + e(0.0, 0.012) + e(alto * 0.8, 0.05) + e(alto, 0.0) + e(alto * 0.8, -0.05), 0.03, 'LureGlow', lambda u, v, t: (u, v, 0.075 + t + (2 - abs(q - 2)) * 0.013), 0.006, 'g')


@fino('cs_cabine', 2.36, 1.86, 1.5, 'cabine de veludo em meia-lua com mesinha; abre para +z', frente=0.5, familia='tundra', centra='', solido=[(-1.16, 0, -0.92, 1.16, 1.4, -0.5), (-1.16, 0, -0.5, -0.62, 1.2, 0.62), (0.62, 0, -0.5, 1.16, 1.2, 0.62), (-0.3, 0, -0.16, 0.3, 0.76, 0.44)], tampos=((0.76, -0.24, 0.24, -0.1, 0.38),))
def cabineVeludo(p, rng, i):
    n = 14
    pontos = []
    for q in range(n + 1):
        t = q / n
        if t < 0.2: pontos.append((1.0, 0.72 - t / 0.2 * 0.8, (1, 0)))
        elif t > 0.8: pontos.append((-1.0, -0.08 + (t - 0.8) / 0.2 * 0.8, (-1, 0)))
        else:
            a = math.pi * (t - 0.2) / 0.6
            pontos.append((math.cos(a) * 1.0, -0.08 - math.sin(a) * 0.72, (math.cos(a), -math.sin(a))))
    alto = lambda q: 1.42 - 0.2 * abs(q / n * 2 - 1) ** 2.2
    anel = lambda q, f: [(pontos[q][0] + pontos[q][2][0] * d, h, pontos[q][1] + pontos[q][2][1] * d) for d, h in f(q)]
    base_ = lambda q: ((0.12, 0.0), (0.12, 0.16), (-0.5, 0.16), (-0.5, 0.0))
    costas = lambda q: ((0.12, 0.14), (0.14, 0.7), (0.13, alto(q) - 0.06), (0.09, alto(q)), (0.0, alto(q)), (-0.03, alto(q) - 0.05), (-0.02, 0.9), (-0.06, 0.45), (-0.06, 0.14))
    assento_ = lambda q: ((-0.02, 0.16), (-0.02, 0.46), (-0.12, 0.49), (-0.4, 0.49), (-0.5, 0.46), (-0.53, 0.4), (-0.52, 0.18), (-0.5, 0.16))
    p.aneis([anel(q, base_) for q in range(n + 1)], nogueira)
    p.aneis([anel(q, costas) for q in range(n + 1)], lambda k, s: nogueira if s in (0, 1) else vinhoClaro if s in (4, 3) else vinho, liso=True)
    p.aneis([anel(q, assento_) for q in range(n + 1)], vinhoClaro, liso=True)
    fio = lambda f: [anel(q, lambda _: (f(q),))[0] for q in range(n + 1)]
    tubo(p, fio(lambda q: (0.045, alto(q) + 0.004)), 0.016, ouro, 7)
    tubo(p, fio(lambda q: (-0.505, 0.165)), 0.012, ouro, 6)
    tubo(p, fio(lambda q: (-0.505, 0.462)), 0.008, vinho, 5, em='d')
    for q in range(1, n):
        for h, impar in ((0.68, 0), (0.92, 1), (1.14, 0)):
            if q % 2 == impar and h < alto(q) - 0.14:
                x, y, z = anel(q, lambda _: ((-0.024 - (0.035 * (0.92 - h) / 0.45 if h < 0.9 else 0), h),))[0]
                bolha(p, (x, y, z), 0.017, ouro, 6, 4, 'd')
        x, _, z = anel(q, lambda _: ((-0.03, 0.9),))[0]
        if q % 2: tubo(p, [anel(q, lambda _: ((d, h),))[0] for d, h in ((-0.062, 0.5), (-0.022, 0.9), (-0.032, alto(q) - 0.06))], 0.006, vinhoClaro, 4, em='d')
    for s in (-1, 1):
        with p.frame(s * 0.8, 0, 0.72): macio(p, -0.33, 0, -0.02, 0.33, 0.5, 0.05, nogueira, 0.03, 0.01, 2, 1), macio(p, -0.25 + s * 0.0, 0.1, 0.04, 0.25, 0.4, 0.058, vinho, 0.03, 0.006, 2, 1, 'z')
        macio(p, s * 0.86 if s > 0 else s * 1.14, 0.48, 0.7, s * 1.14 if s > 0 else s * 0.86, 1.23, 0.77, nogueira, 0.04, 0.01, 2, 1)
        bolha(p, (s * 1.0, 1.27, 0.735), 0.045, ouro, 10, 7)
    with p.frame(0, 0, 0.14):
        tor(p, [(0.22, 0), (0.23, 0.02), (0.1, 0.05), (0.04, 0.1), (0.035, 0.4), (0.06, 0.46), (0.035, 0.54), (0.05, 0.68), (0.16, 0.715)], ouro, 16)
        tor(p, [(0.33, 0.715), (0.345, 0.73), (0.345, 0.75), (0.335, 0.76)], preto, 24)
        tor(p, [(0.347, 0.728), (0.352, 0.74), (0.347, 0.752)], ouro, 24, tampas=(False, False), em='d')


@fino('cs_cadeira', 0.56, 0.6, 0.98, 'cadeira de cassino de veludo com pés dourados, encosto em -z', familia='assento', variantes=2)
def cadeiraVeludo(p, rng, i):
    cor, viva = ((vinho, ouro), ('PineDark', ouro))[i]
    for x in (-0.2, 0.2):
        tubo(p, [(x * 1.08, 0, 0.23), (x, 0.4, 0.19)], [0.013, 0.02], nogueira, 7), tubo(p, suaveFina([(x * 1.1, 0, -0.27), (x, 0.4, -0.225), (x * 1.02, 0.7, -0.305)], 2), [0.013, 0.02, 0.018], nogueira, 7)
        for z, e in ((0.23, 1.08), (-0.268, 1.1)): tor(p, [(0.0165, 0), (0.018, 0.05), (0.0165, 0.07)], ouro, 7, (x * e, 0, z), em='d')
    contorno = quinas(0.5, 0.48, 0.14, 2)
    almofadao(p, contorno, 0.38, 0.11, cor, viva)
    n, m = 6, 3
    larg = lambda v: 0.235 + 0.03 * math.sin(v * math.pi * 0.8)
    f = lambda u, v, e: ((u * 2 - 1) * larg(v), 0.5 + v * 0.44 * (1 - 0.12 * abs(u * 2 - 1) ** 3), -0.235 - v * 0.05 + (1 - (u * 2 - 1) ** 2) * -0.05 + e)
    frente_, tras = [[f(q / n, w / m, 0.03) for q in range(n + 1)] for w in range(m + 1)], [[f(q / n, w / m, -0.018) for q in range(n + 1)] for w in range(m + 1)]
    volta = lambda w: frente_[w] + tras[w][::-1]
    topo = [((a[0] + b[0]) / 2, a[1] + 0.014, (a[2] + b[2]) / 2) for a, b in zip(frente_[m], tras[m])]
    p.aneis([volta(w) for w in range(m + 1)] + [[(x, y, z + 0.004) for x, y, z in topo] + [(x, y, z - 0.004) for x, y, z in topo[::-1]]], cor, liso=True)
    borda = [frente_[w][0] for w in range(m + 1)] + frente_[m][1:-1] + [frente_[w][n] for w in range(m, -1, -1)]
    tubo(p, [(x, y + (0.006 if y > 0.8 else 0), z - 0.024) for x, y, z in borda], 0.0195, nogueira, 5)
    for x, y in ((-0.1, 0.66), (0.1, 0.66), (0, 0.78)): bolha(p, (x, y, f(x / 0.5 + 0.5, (y - 0.5) / 0.44, 0.032)[2]), 0.011, ouro, 6, 4, 'd')


@fino('cs_banqueta', 0.46, 0.5, 1.06, 'banqueta alta de bar com encosto baixo e aro para os pés', familia='assento')
def banquetaVeludo(p, rng, i):
    tor(p, [(0.21, 0), (0.215, 0.018), (0.19, 0.035), (0.05, 0.055), (0.03, 0.09), (0.028, 0.6), (0.05, 0.66), (0.12, 0.69)], ouro, 18)
    aro(p, (0, 0.27, 0), 0.165, 0.011, ouro, 'y', 20, 6)
    for q in range(3): tubo(p, [(math.cos(math.tau * q / 3) * 0.02, 0.27, math.sin(math.tau * q / 3) * 0.02), (math.cos(math.tau * q / 3) * 0.165, 0.27, math.sin(math.tau * q / 3) * 0.165)], 0.008, ouro, 5)
    tor(p, [(0.17, 0.685), (0.2, 0.7), (0.212, 0.74), (0.205, 0.775), (0.16, 0.795), (0.004, 0.8)], lambda k, q: nogueira if k == 0 else vinho, 20)
    aro(p, (0, 0.705, 0), 0.203, 0.007, ouro, 'y', 20, 5, 'd')
    n = 10
    P = lambda a, r, y: (math.sin(a) * r, y, -math.cos(a) * r)
    ang = lambda q: math.radians(-72 + 144 * q / n)
    alto = lambda q: 1.04 - 0.09 * abs(q / n * 2 - 1) ** 2
    p.aneis([[P(ang(q), 0.2, 0.84), P(ang(q), 0.225, 0.85), P(ang(q), 0.232, alto(q) - 0.02), P(ang(q), 0.215, alto(q)), P(ang(q), 0.195, alto(q) - 0.02)] for q in range(n + 1)], vinho, liso=True)
    for q in (1, 5, 9): tubo(p, [P(ang(q), 0.19, 0.73), P(ang(q), 0.213, 0.86)], 0.009, ouro, 6)


@fino('cs_piano', 1.62, 2.44, 1.96, 'piano de cauda com tampa aberta e banqueta; pianista em +z', familia='tundra', centra='xz', solido=[(-0.76, 0, -1.2, 0.76, 1.05, 0.52), (-0.36, 0, 0.78, 0.36, 0.5, 1.14)])
def pianoCauda(p, rng, i):
    perna = lambda x, z: (tor(p, [(0.03, 0.05), (0.045, 0.1), (0.035, 0.16), (0.075, 0.4), (0.085, 0.56), (0.05, 0.6), (0.07, 0.66)], preto, 12, (x, 0, z)), tor(p, [(0.02, 0.03), (0.034, 0.045), (0.034, 0.07), (0.028, 0.08)], ouro, 10, (x, 0, z)), tor(p, [(0.03, -0.014), (0.03, 0.014)], ouroVelho, 10, (x, 0.03, z), 'x'))
    for x, z in ((-0.6, 0.3), (0.6, 0.3), (0.28, -0.98)): perna(x, z)
    curva_ = suaveFina([(0.75, 0.1, 0), (0.74, -0.6, 0), (0.66, -1.0, 0), (0.42, -1.2, 0), (0.12, -1.13, 0), (-0.1, -0.82, 0), (-0.36, -0.5, 0), (-0.66, -0.24, 0), (-0.75, 0.1, 0)], 3)
    contorno = [(0.75, 0.24), *[(q.x, q.y) for q in curva_], (-0.75, 0.24)]
    contorno = contorno[::-1]
    area = sum(contorno[k - 1][0] * contorno[k][1] - contorno[k][0] * contorno[k - 1][1] for k in range(len(contorno)))
    if area < 0: contorno = contorno[::-1]
    p.aneis(aneisDe(contorno, ((0.04, 0.64), (0.0, 0.66), (0.0, 0.98), (0.008, 0.99), (0.04, 0.99), (0.045, 0.93))), preto, (True, False))
    dentro_ = [(x, z) for x, _, z in aneisDe(contorno, ((0.042, 0),))[0]]
    with p.frame(0, 0.93, 0, 0, -90):
        t = Pintura(p, -0.8, -0.4, 0.8, 1.3, 0.0)
        uv = lambda x, z: ((x + 0.8) / 1.6, (-z + 0.4) / 1.7)
        t.pol([uv(x, z) for x, z in dentro_], 'LogEnd')
        for x, z in ((0.55, -0.55), (0.35, -0.9), (0.56, -0.82)): t.bola(*uv(x, z), 0.035, preto, 12)
    placa = [(x * 0.9, z * 0.92 + 0.0) for x, z in dentro_]
    for q in range(26):
        x = 0.66 - q * 0.051
        fundo_ = min((z for x_, z in placa if abs(x_ - x) < 0.09), default=-0.3)
        tubo(p, [(x, 0.952, 0.1), (x + 0.03, 0.952, max(fundo_ + 0.06, -1.05))], 0.0022, 'SteelGrayLight', 3, em='d')
    macio(p, -0.7, 0.93, 0.08, 0.7, 0.97, 0.14, ouro, 0.01, 0.006, 2, 1)
    varreFina(p, [(0.64, 0.95, 0.06), (0.63, 0.95, -0.6), (0.52, 0.95, -0.98)], 0.05, 0.02, ouro)
    ripa(p, (0.2, 0.952, 0.08), (0.36, 0.952, -1.06), 0.03, 0.03, ouro, 0.006), ripa(p, (-0.25, 0.952, 0.08), (-0.1, 0.952, -0.72), 0.03, 0.03, ouro, 0.006)
    cx(p, -0.75, 0.64, 0.24, 0.75, 0.71, 0.52, preto, 0.012)
    for s in (-1, 1): p.prisma([(0.235, 0.7), (0.52, 0.7), (0.52, 0.79), (0.42, 0.83), (0.36, 0.98), (0.235, 0.985)], 'x', s * 0.75, s * 0.685, preto)
    cx(p, -0.685, 0.7, 0.236, 0.685, 0.98, 0.262, preto, 0)
    cx(p, -0.684, 0.71, 0.265, 0.684, 0.742, 0.49, marfim, 0)
    m = 42
    for q in range(1, m): cx(p, -0.684 + 1.368 * q / m - 0.0012, 0.742, 0.268, -0.684 + 1.368 * q / m + 0.0012, 0.7475, 0.4895, 'SteelGrayDark', 0, 'd')
    for q in range(1, m):
        if (m - q) % 7 not in (3, 0): cx(p, -0.684 + 1.368 * q / m - 0.0085, 0.742, 0.266, -0.684 + 1.368 * q / m + 0.0085, 0.76, 0.4, preto, 0)
    letreiro(p, 'BELLACORTE', (0, 0.88, 0.268), 0.045, ouro, em='d', largura=0.5)
    with p.frame(0, 0.985, 0.16, 0, 16):
        laminaFina(p, [(-0.34, 0), (0.34, 0), (0.34, 0.2), (0.2, 0.25), (-0.2, 0.25), (-0.34, 0.2)], 0.018, preto, lambda u, v, t: (u, v, t))
        cx(p, -0.33, -0.004, 0.012, 0.33, 0.012, 0.05, preto, 0.004)
        for s in (-1, 1): p.folha([[(s * (0.005 + 0.19 * u), 0.012 + 0.23 * v, 0.03 - 0.012 * math.sin(math.pi * u)) for v in (0, 1)] for u in (0, 0.33, 0.66, 1)][::s], marfim, 0.003)
        for s in (-1, 1):
            for k in range(4): cx(p, s * 0.03, 0.05 + 0.047 * k, 0.0225, s * 0.17, 0.056 + 0.047 * k, 0.031, 'SteelGrayDark', 0, 'd')
    a = math.radians(38)
    tampa = [(x, z) for x, _, z in aneisDe(contorno, ((-0.012, 0),))[0]]
    giro = lambda x, y, z: (0.75 + (x - 0.75) * math.cos(a) - y * math.sin(a), 0.995 + -(x - 0.75) * math.sin(a) + y * math.cos(a), z)
    laminaFina(p, [(x, min(z, 0.07)) for x, z in tampa], 0.024, preto, lambda u, v, t: giro(u, t, v), 0.005)
    tubo(p, [(-0.62, 0.985, -0.1), giro(-0.42, 0.004, -0.14)], 0.011, preto, 7)
    for z in (-0.05, -0.55): tubo(p, [(0.757, 0.99, z - 0.05), (0.757, 0.99, z + 0.05)], 0.009, ouro, 6, em='d')
    tubo(p, [(0.0, 0.66, 0.2), (0.0, 0.14, 0.2)], 0.018, preto, 7), macio(p, -0.12, 0.09, 0.14, 0.12, 0.16, 0.24, preto, 0.02, 0.01, 2, 1)
    for x in (-0.07, 0, 0.07): macio(p, x - 0.018, 0.1, 0.23, x + 0.018, 0.115, 0.34, ouro, 0.014, 0.004, 2, 1)
    with p.frame(0, 0, 0.96):
        for x in (-0.28, 0.28):
            for z in (-0.12, 0.12): tor(p, [(0.02, 0), (0.028, 0.06), (0.02, 0.1), (0.036, 0.34), (0.03, 0.4)], preto, 9, (x, 0, z))
        cx(p, -0.34, 0.37, -0.17, 0.34, 0.42, 0.17, preto, 0.01)
        almofadao(p, quinas(0.68, 0.34, 0.04, 2), 0.42, 0.08, vinho, ouro)


@fino('cs_champanhe', 0.44, 0.44, 1.02, 'champanheira de pé com gelo e duas garrafas', familia='tundra')
def champanheira(p, rng, i):
    for q in range(3):
        a = math.tau * q / 3
        tubo(p, suaveFina([(math.cos(a) * 0.2, 0.012, math.sin(a) * 0.2), (math.cos(a) * 0.07, 0.24, math.sin(a) * 0.07), (math.cos(a) * 0.06, 0.4, math.sin(a) * 0.06), (math.cos(a) * 0.135, 0.63, math.sin(a) * 0.135)], 3), 0.01, ouro, 7)
        bolha(p, (math.cos(a) * 0.2, 0.014, math.sin(a) * 0.2), 0.016, ouro, 7, 5)
    aro(p, (0, 0.3, 0), 0.058, 0.009, ouro, 'y', 16, 6), aro(p, (0, 0.63, 0), 0.138, 0.01, ouro, 'y', 22, 6)
    baldeGelo(p, 0.55)


def baldeGelo(p, y, garrafas=2):
    tor(p, [(0.085, y), (0.095, y + 0.01), (0.125, y + 0.12), (0.142, y + 0.2), (0.152, y + 0.205), (0.15, y + 0.217), (0.136, y + 0.215), (0.125, y + 0.15)], 'SteelGrayLight', 22, tampas=(True, False))
    tor(p, [(0.128, y + 0.115), (0.132, y + 0.125), (0.133, y + 0.14), (0.131, y + 0.148)], ouro, 22, tampas=(False, False), em='d')
    tor(p, [(0.127, y + 0.17), (0.09, y + 0.19), (0.004, y + 0.195)], 'BossReserved00', 14, tampas=(False, True))
    for q in range(11):
        a, r = q * 2.39, 0.03 + 0.024 * (q % 4)
        with p.frame(math.cos(a) * r, y + 0.195, math.sin(a) * r, q * 37, q * 23): cx(p, -0.019, -0.015, -0.017, 0.019, 0.02, 0.017, 'Frost', 0.004)
    for s in (-1, 1): tubo(p, suaveFina([(s * 0.139, y + 0.18, -0.035), (s * 0.166, y + 0.15, 0), (s * 0.139, y + 0.18, 0.035)], 3), 0.008, ouro, 6)
    for k in range(garrafas):
        with p.frame((-0.03, 0.05)[k], y + 0.07, (0.0, 0.03)[k], 40 + 170 * k, 17): garrafaRica(p, 0, 0, 0, 'champanhe', 0.33, 12)


@fino('cs_balde', 0.52, 0.36, 0.42, 'balde de gelo com champanhe e duas taças; para tampo', onde='tampo', solido=None, familia='tundra')
def baldeMesa(p, rng, i):
    baldeGelo(p, 0, 1)
    tacaRasa(p, 0.2, 0, 0.08, h=0.14), tacaRasa(p, -0.2, 0, 0.1, h=0.14)


@fino('cs_torre_tacas', 0.9, 0.9, 1.62, 'mesinha com torre de taças de champanhe', familia='tundra')
def torreTacas(p, rng, i):
    tor(p, [(0.26, 0), (0.27, 0.025), (0.09, 0.06), (0.045, 0.14), (0.07, 0.36), (0.045, 0.55), (0.09, 0.7), (0.2, 0.735)], ouro, 18)
    tor(p, [(0.42, 0.735), (0.435, 0.75), (0.435, 0.775), (0.425, 0.785)], 'Marble', 28)
    for k in range(5):
        lado = 5 - k
        if k == 4: tacaRasa(p, 0, 0.785 + 4 * 0.148, 0, ouro, 0.148, 0.054, 9)
        else:
            r = 0.055 / math.sin(math.pi / max(3, (lado - 1) * 3)) if lado > 2 else 0.063
            n = {5: 12, 4: 9, 3: 6, 2: 3}[lado]
            for q in range(n): tacaRasa(p, math.cos(math.tau * q / n + k * 0.4) * r, 0.785 + k * 0.148, math.sin(math.tau * q / n + k * 0.4) * r, ouro, 0.148, 0.054, 6)
    macio(p, -0.12, 0.785, -0.12, 0.12, 0.79, 0.12, ouroVelho, 0.05, 0.001, 3, 1)


@fino('cs_bar_fundo', 3.0, 0.5, 2.96, 'fundo de bar em nogueira: espelho, arcos de latão e garrafas acesas por trás', familia='tundra', luz=(0, 2.0, 0.55), brilho=('LureGlow', 7.5, 1.8), variantes=2, centra='xy')
def barFundo(p, rng, i):
    macio(p, -1.49, 0, -0.25, 1.49, 0.1, 0.2, preto, 0.02, 0.01, 2, 1)
    cx(p, -1.47, 0.1, -0.25, 1.47, 0.9, 0.2, nogueira, 0.01)
    for k in range(6):
        x = -1.215 + 0.486 * k
        almofadaPorta(p, x - 0.2, 0.17, x + 0.2, 0.82, 0.198, 0.022, nogueiraClara, 0.03)
        bolha(p, (x + (0.15 if k % 2 == 0 else -0.15), 0.52, 0.232), 0.015, ouro, 8, 5)
    macio(p, -1.5, 0.9, -0.25, 1.5, 0.945, 0.24, 'Marble', 0.02, 0.012, 2, 1)
    cx(p, -1.47, 0.94, -0.25, 1.47, 2.66, -0.2, nogueira, 0)
    for k in range(3):
        c = -0.965 + 0.965 * k
        arco = [(c - 0.4, 1.0), (c + 0.4, 1.0), (c + 0.4, 2.1)] + [(c + math.cos(math.radians(a)) * 0.4, 2.1 + math.sin(math.radians(a)) * 0.36) for a in range(18, 163, 18)] + [(c - 0.4, 2.1)]
        laminaFina(p, arco, 0.008, 'VisorShine', lambda u, v, t: (u, v, -0.202 + t), 0.002)
        for e0, w in ((0.0, 0.05),): varreFina(p, [(u, v, -0.19) for u, v in arco], w, 0.03, ouro, lado=(0, 0, 1), fechado=True)
        t = Pintura(p, c - 0.39, 1.02, c + 0.39, 2.44, -0.1885)
        for u, larg in ((0.1, 0.06), (0.24, 0.025)): t.pol([(u, 0.02), (u + larg, 0.02), (u + larg + 0.45, 0.72), (u + 0.45, 0.72)], 'BossReserved00')
        for y in (1.36, 1.74, 2.1):
            macio(p, c - 0.39, y - 0.022, -0.185, c + 0.39, y, 0.02, 'Frost', 0.01, 0.004, 2, 1)
            cx(p, c - 0.385, y - 0.034, -0.183, c + 0.385, y - 0.024, -0.168, 'LureGlow', 0, 'g')
        tipos = ('uisque', 'gim', 'licor', 'vinho', 'anis', 'champanhe')
        for w, y in enumerate((0.945, 1.36, 1.74, 2.1)):
            n = 5 if w < 3 else 3
            for q in range(n):
                if (q * 7 + w * 3 + k * 5 + i) % 11 == 4: continue
                x = c + (q - (n - 1) / 2) * 0.14
                garrafaRica(p, x, y, -0.07 + 0.03 * ((q + w) % 2), tipos[(q // 2 + w * 2 + k + i) % 6], (0.29, 0.28, 0.26, 0.24)[w], 5)
    for x in (-1.45, -0.4825, 0.4825, 1.45):
        macio(p, x - 0.045, 0.945, -0.22, x + 0.045, 2.6, -0.1, nogueiraClara, 0.02, 0.004, 2, 1)
        for y in (0.945, 2.52): macio(p, x - 0.055, y, -0.22, x + 0.055, y + 0.07, -0.085, ouro, 0.015, 0.008, 2, 1)
    macio(p, -1.5, 2.66, -0.25, 1.5, 2.8, -0.04, nogueira, 0.02, 0.03, 2, 2), macio(p, -1.5, 2.63, -0.25, 1.5, 2.665, -0.07, ouro, 0.01, 0.008, 2, 1)
    laminaFina(p, [(-0.7, 2.79), (0.7, 2.79), (0.5, 2.87), (0.2, 2.9), (0, 2.95), (-0.2, 2.9), (-0.5, 2.87)], 0.05, nogueira, lambda u, v, t: (u, v, -0.2 + t), 0.008)
    tor(p, [(0.05, -0.155), (0.045, -0.14)], ouro, 16, (0, 2.86, 0), 'z')


@fino('cs_balcao', 2.0, 0.74, 1.12, 'módulo de balcão de bar com tampo de mármore e trilho de latão; freguês em +z', familia='tundra', tampos=((1.12, -0.98, 0.98, -0.32, 0.32),), variantes=2, frente=0.7)
def balcaoRico(p, rng, i):
    cx(p, -1.0, 0, -0.26, 1.0, 0.1, 0.18, preto, 0)
    cx(p, -1.0, 0.1, -0.28, 1.0, 1.06, 0.2, nogueira, 0)
    for k in range(3):
        x = -0.6667 + 0.6667 * k
        with p.frame(0, 0, 0.198):
            frisa(p, x - 0.3, 0.19, x + 0.3, 0.97, ((0, 0), (0.004, 0.024), (0.022, 0.024), (0.03, 0)), ouro)
            laminaFina(p, [(x, 0.27), (x + 0.23, 0.58), (x, 0.89), (x - 0.23, 0.58)], 0.03, nogueiraClara, lambda u, v, t: (u, v, t), 0.02)
            t = Pintura(p, x - 0.1, 0.45, x + 0.1, 0.71, 0.0355)
            naipe(t, naipes[(k + i * 2) % 4], 0.5, 0.5, 0.36, ouro)
    macio(p, -1.0, 1.06, -0.36, 1.0, 1.12, 0.36, 'Marble', 0.004, 0.014, 1, 2)
    tubo(p, [(-1.0, 0.2, 0.33), (1.0, 0.2, 0.33)], 0.022, ouro, 9)
    for x in (-0.75, 0.75): tubo(p, [(x, 0.28, 0.19), (x, 0.21, 0.26), (x, 0.2, 0.33)], 0.014, ouro, 7), tor(p, [(0.032, 0.196), (0.027, 0.21)], ouro, 10, (x, 0.28, 0), 'z', em='d')
    cx(p, -0.98, 0.5, -0.3, 0.98, 0.53, -0.275, nogueiraClara, 0)


@fino('cs_monitores', 2.5, 0.95, 1.98, 'mesa de vigilância com oito televisores de tubo mostrando o cassino; operador em +z', frente=0.9, familia='tundra', luz=(0, 1.4, 0.7), brilho=('VisorShine', 6.0, 1.5), centra='xy')
def mesaMonitores(p, rng, i):
    cinza, escuro = 'LeadGray', 'DrillIron'
    for x in (-1.0, 1.0): cx(p, x - 0.2, 0, -0.42, x + 0.2, 0.7, 0.38, cinza, 0.012)
    for x in (-1.0, 1.0):
        for y in (0.06, 0.28, 0.5): cx(p, x - 0.18, y, 0.375, x + 0.18, y + 0.19, 0.392, escuro, 0.004), tubo(p, [(x - 0.05, y + 0.13, 0.405), (x + 0.05, y + 0.13, 0.405)], 0.007, ouro, 6, em='d')
    macio(p, -1.23, 0.7, -0.45, 1.23, 0.75, 0.45, nogueira, 0.03, 0.012, 2, 1)
    cx(p, -1.22, 0.75, -0.45, 1.22, 0.8, -0.42, escuro, 0)
    p.prisma([(-0.02, 0.75), (0.3, 0.75), (0.3, 0.785), (-0.02, 0.87)], 'x', -0.85, 0.85, cinza)
    with p.frame(0, 0.828, 0.14, 0, -75):
        for q in range(14):
            for w in range(3): cx(p, -0.6 + q * 0.052, -0.08 + w * 0.052, 0.0, -0.565 + q * 0.052, -0.045 + w * 0.052, 0.012, (marfim, 'Smoke', rubro, 'LeafDark')[(q * 5 + w * 3) % 7 % 4], 0, 'd')
        for x in (0.3, 0.45, 0.6): tor(p, [(0.03, 0), (0.028, 0.014), (0.008, 0.02), (0.008, 0.05), (0.018, 0.06), (0.014, 0.075)], escuro, 10, (x, 0, 0), 'z')
    for x in (-1.2, 1.2): cx(p, x - 0.03, 0.75, -0.42, x + 0.03, 1.98, -0.36, cinza, 0)
    for y in (0.86, 1.4): cx(p, -1.2, y, -0.44, 1.2, y + 0.03, -0.02, cinza, 0)
    for k in range(8):
        x, y = 0.87 - (k % 4) * 0.58, (1.43 if k < 4 else 0.89)
        macio(p, x - 0.26, y, -0.18, x + 0.26, y + 0.46, 0.0, escuro, 0.03, 0.012, 2, 1, 'z')
        p.aneis([[(x + sx * e, y + 0.23 + sy * e * 0.8, z) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for e, z in ((0.2, -0.4), (0.24, -0.17))], escuro)
        frisa_ = [(0, 0.0), (0.004, 0.012), (0.03, 0.012), (0.04, 0.0)]
        frisa(p, x - 0.24, y + 0.08, x + 0.24, y + 0.44, frisa_, cinza)
        t = Pintura(p, x - 0.2, y + 0.12, x + 0.2, y + 0.4, 0.004, em='g')
        cenaCamera(t, k)
        for q in range(3): tor(p, [(0.011, 0), (0.009, 0.012)], (ouro, 'Smoke', 'Smoke')[q], 8, (x + 0.2 - q * 0.04, y + 0.04, 0.0), 'z', em='d')
        p.texto('CAM %d' % (k + 1), (x - 0.13, y + 0.04, 0.0045), 0.034, marfim, em='d')
    tor(p, [(0.032, 0.75), (0.036, 0.84), (0.031, 0.84), (0.028, 0.77)], marfim, 12, (0.98, 0, 0.18)), tor(p, [(0.03, 0.82), (0.03, 0.825)], nogueira, 12, (0.98, 0, 0.18))
    with p.frame(-1.02, 0.75, 0.16, 18): cx(p, -0.13, 0, -0.17, 0.13, 0.012, 0.17, marfim, 0), cx(p, -0.1, 0.012, -0.1, 0.1, 0.0175, -0.09, preto, 0, 'd'), cx(p, -0.1, 0.012, -0.05, 0.06, 0.0175, -0.04, preto, 0, 'd'), tubo(p, [(-0.06, 0.018, 0.08), (0.07, 0.018, 0.02)], 0.006, rubro, 6)


def cenaCamera(t, k):
    ceu, meio, claro, forte = 'VisorGlass', 'DeepSkinDark', 'VisorShine', 'DeepPale'
    t.ret(0, 0, 1, 1, ceu)
    t.pol([(0, 0), (1, 0), (0.78, 0.48), (0.22, 0.48)], meio)
    if k == 0: t.bola(0.5, 0.26, 0.2, claro, 16, 0.6), t.bola(0.4, 0.28, 0.08, forte, 12, 0.6)
    if k == 1:
        for q in range(4): t.ret(0.14 + q * 0.2, 0.2, 0.26 + q * 0.2, 0.62, claro), t.ret(0.16 + q * 0.2, 0.46, 0.24 + q * 0.2, 0.56, forte)
    if k == 2: t.ret(0.1, 0.12, 0.9, 0.36, claro), [t.ret(0.12 + q * 0.09, 0.44, 0.16 + q * 0.09, 0.66, forte) for q in range(9)]
    if k == 3: [t.ret(0.12 + q * 0.08, 0.22, 0.14 + q * 0.08, 0.86, claro) for q in range(10)], t.ret(0.1, 0.12, 0.9, 0.24, forte)
    if k == 4: t.pol([(0.36, 0), (0.64, 0), (0.6, 0.74), (0.4, 0.74)], claro), t.ret(0.485, 0.02, 0.515, 0.72, ceu)
    if k == 5: t.ret(0.12, 0.14, 0.88, 0.3, claro), t.pol([(0.3, 0.3), (0.66, 0.3), (0.7, 0.58), (0.42, 0.52)], forte)
    if k == 6: t.bola(0.5, 0.62, 0.09, forte, 12), t.pol([(0.34, 0.06), (0.66, 0.06), (0.6, 0.5), (0.4, 0.5)], claro)
    if k == 7:
        for q in range(9): t.ret(0, q / 9, 1, q / 9 + 0.05, (claro, meio)[q % 2])
    t.ret(0.04, 0.88, 0.1, 0.95, rubro)


@fino('cs_contagem', 2.1, 0.96, 1.08, 'mesa de contagem: pilhas de cédulas, fichas, balança e máquina de somar', frente=0.8, familia='tundra')
def mesaContagem(p, rng, i):
    for x in (-0.92, 0.92):
        for z in (-0.36, 0.36): peTorneado(p, x, z, 0.72, 0.055, nogueira, 10)
    cx(p, -0.98, 0.62, -0.42, 0.98, 0.72, 0.42, nogueira, 0.01)
    macio(p, -1.04, 0.72, -0.47, 1.04, 0.765, 0.47, nogueiraClara, 0.03, 0.012, 2, 1)
    macio(p, -0.96, 0.7655, -0.39, 0.96, 0.771, 0.39, feltro, 0.02, 0.002, 2, 1)
    for a in range(5):
        for b in range(3): cedulas(p, 0.86 - a * 0.085, 0.771, -0.28 + b * 0.165, 0, ('CactusDark', 'TrinitMid')[(a + b) % 2], (4, 3, 5, 2, 3, 1)[(a * 2 + b) % 6], 0.032)
    for a in range(5):
        for b in range(3): ficha(p, 0.22 - a * 0.055, 0.771, -0.32 + b * 0.055, 7 + (a * 3 + b * 5) % 9, (rubro, ouro, preto, 'BossReserved07', 'LichPurple')[a], 0.024, 10)
    with p.frame(-0.5, 0.771, 0.02, 0):
        p.prisma([(-0.16, 0), (0.18, 0), (0.18, 0.05), (0.0, 0.16), (-0.16, 0.18)], 'x', -0.15, 0.15, 'TrinitDark', 'k', False, 0.008)
        with p.frame(0, 0.102, 0.092, 0, -58):
            for u in range(5):
                for v in range(4): tor(p, [(0.014, 0.0), (0.012, 0.014)], marfim if u else rubro, 8, (0.09 - u * 0.045, -0.06 + v * 0.04, 0.0), 'z', em='d')
        tor(p, [(0.03, -0.13), (0.03, 0.13)], marfim, 12, (0, 0.205, -0.1), 'x')
        for s in (-1, 1): cx(p, s * 0.135 - 0.006, 0.17, -0.125, s * 0.135 + 0.006, 0.22, -0.075, 'SteelGrayDark', 0)
        p.folha([[(x, 0.234 - 0.1 * t * t, -0.09 - 0.12 * t) for x in (-0.1, 0.1)] for t in (0, 0.35, 0.7, 1)], marfim, 0.003)
        tubo(p, [(-0.15, 0.1, 0), (-0.19, 0.1, 0), (-0.19, 0.2, 0.05)], 0.008, 'SteelGrayLight', 6, 0.02), bolha(p, (-0.19, 0.21, 0.055), 0.018, preto, 8, 5)
    with p.frame(-0.84, 0.771, -0.2):
        tor(p, [(0.08, 0), (0.085, 0.02), (0.03, 0.04), (0.014, 0.08), (0.014, 0.24), (0.025, 0.26), (0.004, 0.29)], ouro, 12)
        ripa(p, (0, 0.235, -0.16), (0, 0.235, 0.16), 0.016, 0.02, ouro, 0.003)
        for s in (-1, 1):
            tor(p, [(0.03, 0.09), (0.062, 0.105), (0.064, 0.11), (0.03, 0.1)], ouro, 12, (0, 0, s * 0.155))
            for q in range(3): tubo(p, [(math.cos(math.tau * q / 3) * 0.058, 0.106, s * 0.155 + math.sin(math.tau * q / 3) * 0.058), (0, 0.23, s * 0.155)], 0.002, ouro, 3, em='d')
    with p.frame(-0.12, 0.771, 0.24, -8): cx(p, -0.17, 0, -0.11, 0.17, 0.014, 0.11, vinho, 0.003), [p.folha([[(s * (0.004 + 0.15 * u), 0.018 + 0.012 * math.sin(math.pi * u), -0.1 + 0.2 * v) for u in (0, 0.33, 0.66, 1)] for v in (0, 1)][::s], marfim, 0.006) for s in (-1, 1)]


@fino('cs_roda_sorte', 2.0, 0.74, 2.62, 'roda da fortuna de pé, dezoito casas, com ponteiro e lâmpadas', frente=0.8, familia='tundra', luz=(0, 1.5, 0.6), brilho=('LureGlow', 5.0, 1.0), centra='')
def rodaSorte(p, rng, i):
    c, r = (0, 1.48, 0), 0.86
    macio(p, -0.62, 0, -0.34, 0.62, 0.1, 0.34, nogueira, 0.06, 0.025, 3, 1), macio(p, -0.5, 0.1, -0.26, 0.5, 0.18, 0.26, nogueiraClara, 0.05, 0.02, 3, 1)
    for s in (-1, 1): varreFina(p, suaveFina([(s * 0.36, 0.16, -0.12), (s * 0.24, 0.55, -0.13), (s * 0.12, 1.0, -0.13), (s * 0.05, 1.5, -0.13)], 3), 0.1, 0.07, nogueira, lado=(0, 0, 1)), varreFina(p, suaveFina([(s * 0.3, 0.17, -0.12), (s * 0.44, 0.34, -0.12), (s * 0.34, 0.5, -0.12), (s * 0.26, 0.42, -0.12)], 3), 0.05, 0.03, ouro, lado=(0, 0, 1))
    tor(p, [(0.09, -0.2), (0.09, -0.06), (0.05, -0.05), (0.05, 0.05)], ouroVelho, 14, c, 'z')
    n = 18
    tor(p, [(r - 0.02, -0.035), (r + 0.03, -0.03), (r + 0.05, 0.0), (r + 0.04, 0.045), (r - 0.0, 0.05), (r - 0.02, 0.032)], lambda k, q: ouro if k in (3,) else nogueira, 40, c, 'z', tampas=(True, False))
    premios = ('10', '2', '5', '1', '20', '2', '5', '1', '10', '3', '50', '1', '5', '2', '20', '1', '100', '3')
    cores = (rubro, marfim, 'BossReserved02', ouro, 'LeafDark', marfim)
    with p.frame(*c):
        t = Pintura(p, -r, -r, r, r, 0.034)
        for q in range(n):
            a0, a1 = math.tau * (q - 0.5) / n, math.tau * (q + 0.5) / n
            t.pol([(0.5, 0.5)] + [(0.5 + math.sin(a) * 0.4995, 0.5 + math.cos(a) * 0.4995) for a in (a0, (a0 + a1) / 2, a1)], cores[q % 6], False)
        t.sobe()
        for q in range(n):
            a = math.tau * (q - 0.5) / n
            t.traco([(0.5 + math.sin(a) * 0.1, 0.5 + math.cos(a) * 0.1), (0.5 + math.sin(a) * 0.499, 0.5 + math.cos(a) * 0.499)], 0.012, ouro, False)
        for q in range(n):
            a = math.tau * q / n
            with p.frame(-math.sin(a) * -0.66, math.cos(a) * 0.66, 0.0395, 0, 0, math.degrees(-a)): p.texto(premios[q], (0, 0, 0), 0.15, preto if q % 6 in (1, 3, 5) else marfim, largura=0.2)
            b = math.tau * (q + 0.5) / n
            tor(p, [(0.012, 0.03), (0.012, 0.075), (0.006, 0.082)], 'SteelGrayLight', 7, (math.sin(b) * (r - 0.05), math.cos(b) * (r - 0.05), 0), 'z')
            bolha(p, (math.sin(b) * (r + 0.015), math.cos(b) * (r + 0.015), 0.05), 0.016, 'LureGlow', 7, 4, 'g')
        tor(p, [(0.17, 0.033), (0.165, 0.05), (0.12, 0.062), (0.06, 0.09), (0.05, 0.11), (0.004, 0.125)], lambda k, q: ouro if k != 1 else vinho, 24, (0, 0, 0), 'z')
    varreFina(p, suaveFina([(0, 1.45, -0.16), (0, 2.1, -0.17), (0, 2.44, -0.12), (0, 2.5, 0.02), (0, 2.46, 0.08)], 3), 0.07, 0.04, nogueira)
    p.prisma([(-0.05, 2.5), (0.05, 2.5), (0.035, 2.4), (0, 2.27), (-0.035, 2.4)][::-1], 'z', 0.07, 0.095, rubro, 'k', False, 0.005)
    tor(p, [(0.02, 0.09), (0.016, 0.11)], ouro, 10, (0, 2.45, 0), 'z')
    laminaFina(p, [(-0.09, 2.49), (0.09, 2.49), (0.06, 2.56), (0, 2.61), (-0.06, 2.56)], 0.06, ouro, lambda u, v, t: (u, v, -0.01 + t), 0.008)


@fino('cs_lavatorio', 2.0, 0.62, 2.24, 'bancada de mármore com duas cubas, torneiras douradas e espelhos redondos com luz', frente=0.7, familia='tundra', luz=(0, 1.9, 0.5), brilho=('LureGlow', 6.0, 1.5), centra='xy', solido=[(-1.0, 0, -0.31, 1.0, 0.95, 0.31)])
def lavatorioRico(p, rng, i):
    cx(p, -0.96, 0, -0.29, 0.96, 0.1, 0.2, preto, 0), cx(p, -0.98, 0.1, -0.3, 0.98, 0.76, 0.25, nogueira, 0.008)
    for k in range(4):
        x = -0.72 + 0.48 * k
        almofadaPorta(p, x - 0.2, 0.17, x + 0.2, 0.69, 0.248, 0.02, nogueiraClara, 0.03), bolha(p, (x + (0.15 if k % 2 == 0 else -0.15), 0.45, 0.28), 0.014, ouro, 8, 5)
    contorno = quinas(1.98, 0.6, 0.03, 2)
    furos_ = (-0.5, 0.5)
    macio(p, -0.99, 0.76, -0.3, 0.99, 0.83, 0.3, 'Marble', 0.03, 0.012, 2, 1)
    cx(p, -0.98, 0.83, -0.3, 0.98, 1.0, -0.275, 'Marble', 0.004)
    for x in furos_:
        tor(p, [(0.17, 0.829), (0.19, 0.85), (0.21, 0.88), (0.2, 0.885), (0.17, 0.86), (0.1, 0.838), (0.004, 0.834)], marfim, 24, (x, 0, 0.03), tampas=(False, True))
        aro(p, (x, 0.8835, 0.03), 0.205, 0.006, ouro, 'y', 24, 5, 'd'), tor(p, [(0.02, 0.836), (0.016, 0.84)], ouro, 10, (x, 0, 0.03), em='d')
        tor(p, [(0.032, 0.83), (0.026, 0.845), (0.016, 0.85), (0.016, 0.94)], ouro, 10, (x, 0, -0.22))
        tubo(p, suaveFina([(x, 0.93, -0.22), (x, 1.05, -0.21), (x, 1.07, -0.13), (x, 1.0, -0.07)], 3), 0.014, ouro, 8)
        for s in (-1, 1): tor(p, [(0.026, 0.83), (0.02, 0.85), (0.012, 0.87)], ouro, 9, (x + s * 0.12, 0, -0.22)), ripa(p, (x + s * 0.12 - 0.03, 0.876, -0.22), (x + s * 0.12 + 0.03, 0.876, -0.22), 0.014, 0.012, ouro, 0.003), ripa(p, (x + s * 0.12, 0.876, -0.25), (x + s * 0.12, 0.876, -0.19), 0.014, 0.012, ouro, 0.003)
        cx(p, x - 0.025, 0.98, -0.3, x + 0.025, 1.26, -0.28, ouro, 0.005)
        tor(p, [(0.4, -0.3), (0.4, -0.272), (0.385, -0.262), (0.355, -0.266)], ouro, 36, (x, 1.62, 0), 'z', tampas=(True, False))
        tor(p, [(0.358, -0.27), (0.36, -0.2665)], 'VisorShine', 36, (x, 1.62, 0), 'z', tampas=(False, True))
        t = Pintura(p, x - 0.3, 1.36, x + 0.3, 1.88, -0.2615)
        t.pol([(0.1, 0.2), (0.2, 0.1), (0.85, 0.8), (0.78, 0.9)], 'BossReserved00'), t.pol([(0.3, 0.1), (0.34, 0.08), (0.9, 0.68), (0.88, 0.74)], 'BossReserved00')
    for x in (0, -0.955, 0.955):
        cx(p, x - 0.014, 0.98, -0.3, x + 0.014, 1.52, -0.285, ouro, 0)
        cx(p, x - 0.03, 1.5, -0.3, x + 0.03, 1.72, -0.28, ouro, 0.006), ripa(p, (x, 1.6, -0.29), (x, 1.6, -0.21), 0.02, 0.02, ouro, 0.004)
        tor(p, [(0.02, 1.58), (0.035, 1.6), (0.03, 1.62)], ouro, 10, (x, 0, -0.2)), tor(p, [(0.028, 1.62), (0.045, 1.7), (0.04, 1.8), (0.02, 1.84), (0.002, 1.845)], 'LureGlow', 10, (x, 0, -0.2), em='g')
    tor(p, [(0.03, 0.83), (0.034, 0.9), (0.012, 0.93), (0.012, 0.96), (0.02, 0.965), (0.004, 0.99)], vinhoClaro, 10, (0.0, 0, 0.0))
    for q in range(3): macio(p, -0.12, 0.83 + q * 0.028, -0.2, 0.1, 0.856 + q * 0.028, -0.08, marfim, 0.012, 0.01, 2, 1)


@fino('cs_reservado', 1.36, 1.56, 2.16, 'reservado de nogueira com vaso e papel; entra por +z', familia='tundra', centra='', frente=0.8, solido=[(-0.68, 0.1, -0.78, -0.62, 2.1, 0.78), (0.62, 0.1, -0.78, 0.68, 2.1, 0.78), (-0.26, 0, -0.72, 0.26, 0.8, 0.0)])
def reservado(p, rng, i):
    for s in (-1, 1):
        cx(p, s * 0.62, 0.14, -0.78, s * 0.68, 2.06, 0.74, nogueira, 0.006)
        for z in (-0.4, 0.36):
            for l in (-1, 1): p.aneis([[(s * 0.65 + l * h, y, z + w) for y, w in ((0.3 + e, -0.28 + e), (0.3 + e, 0.28 - e), (1.9 - e, 0.28 - e), (1.9 - e, -0.28 + e))] for h, e in ((0.028, 0), (0.042, 0.03))], nogueiraClara, (False, True), em='d')
        for z in (-0.7, 0.68): tor(p, [(0.03, 0), (0.022, 0.02), (0.016, 0.15)], ouro, 8, (s * 0.65, 0, z))
        cx(p, s * 0.67, 0, 0.72, s * 0.6, 2.1, 0.78, nogueira, 0.008)
    cx(p, -0.68, 2.06, 0.71, 0.68, 2.13, 0.78, ouro, 0.008)
    macio(p, -0.17, 0.0, -0.36, 0.17, 0.16, -0.02, marfim, 0.12, 0.02, 4, 1)
    p.aneis([[(math.cos(math.tau * q / 20) * a, y, -0.21 + math.sin(math.tau * q / 20) * b) for q in range(20)] for a, b, y in ((0.12, 0.14, 0.14), (0.13, 0.16, 0.24), (0.19, 0.24, 0.38), (0.2, 0.25, 0.41), (0.14, 0.18, 0.41), (0.1, 0.13, 0.3), (0.05, 0.06, 0.24))], marfim, liso=True)
    p.aneis([[(math.cos(math.tau * q / 20) * a, y, -0.21 + math.sin(math.tau * q / 20) * b) for q in range(20)] for a, b, y in ((0.205, 0.255, 0.412), (0.21, 0.26, 0.43), (0.13, 0.17, 0.43), (0.13, 0.17, 0.412))], nogueira, (False, False), liso=True)
    macio(p, -0.2, 0.4, -0.72, 0.2, 0.78, -0.5, marfim, 0.04, 0.02, 3, 1), macio(p, -0.21, 0.78, -0.73, 0.21, 0.81, -0.49, marfim, 0.04, 0.012, 3, 1)
    cx(p, -0.12, 0.2, -0.6, 0.12, 0.42, -0.4, marfim, 0.02)
    bolha(p, (0.0, 0.82, -0.61), (0.03, 0.018, 0.03), ouro, 10, 5)
    ripa(p, (-0.62, 0.72, -0.15), (-0.57, 0.72, -0.15), 0.02, 0.02, ouro, 0.004), tor(p, [(0.055, -0.06), (0.055, 0.06)], marfim, 14, (-0.555, 0.72, -0.15), 'z')


@fino('cs_cortina_palco', 6.6, 0.4, 5.4, 'boca de cena de veludo com franja dourada, sanefa em ondas e colunas', onde='parede', solido=None, familia='tundra', centra='')
def cortinaPalco(p, rng, i):
    pregas = lambda u, fr, am: am * math.sin(u * math.tau * fr) + am * 0.35 * math.sin(u * math.tau * fr * 2.3 + 1)
    cx(p, -3.2, 0.0, 0.0, 3.2, 5.1, 0.03, 'CastleRoofDark', 0)
    t = Pintura(p, -3.19, 0.01, 3.19, 5.08, 0.036)
    t.ret(0, 0, 1, 1, 'CastleRoofDark')
    for q in range(13):
        a = math.radians(-84 + 14 * q)
        t.pol([(0.5, 0.16), (0.5 + math.sin(a - 0.045) * 1.2, 0.16 + math.cos(a - 0.045) * 1.5), (0.5 + math.sin(a + 0.045) * 1.2, 0.16 + math.cos(a + 0.045) * 1.5)], ('CastleRoof', ouroVelho)[q % 2], False)
    t.sobe(), t.bola(0.5, 0.16, 0.17, ouro, 30), t.bola(0.5, 0.16, 0.155, 'NadirRedDark', 30), naipe(t, 'espadas', 0.5, 0.19, 0.07, ouro), t.ret(0, 0, 1, 0.03, ouroVelho)
    for s in (-1, 1):
        n, m = 36, 4
        f = lambda u, v: (s * (3.12 - u * (1.55 - 0.75 * math.sin(min(1, v * 1.25) * math.pi) ** 1.5 * (1 if v < 0.8 else 1)) ), 0.03 + (1 - v) * 0.0 + v * 4.95, 0.16 + pregas(u, 9, 0.055))
        linhas = [[f(q / n, w / m) for w in range(m + 1)] for q in range(n + 1)]
        p.folha(linhas if s < 0 else linhas[::-1], 'Blood', 0.02, avesso=vinho)
        y = 0.39 * 4.95
        abraca = [f(q / 10, 0.4) for q in range(11)]
        tubo(p, [(x, h, z + 0.05) for x, h, z in abraca], 0.035, ouro, 7)
        bolha(p, (abraca[-1][0], abraca[-1][1] - 0.02, 0.26), 0.05, ouro, 8, 6)
        tor(p, [(0.03, 0), (0.05, -0.04), (0.055, -0.1), (0.075, -0.32), (0.06, -0.33)][::-1], ouro, 10, (abraca[-1][0], abraca[-1][1] - 0.05, 0.27))
        linha = [f(q / n, 0) for q in range(n + 1)]
        tubo(p, [(x, 0.09, z + 0.004) for x, _, z in linha[::2]], 0.03, ouro, 5)
    gomos = 6
    for g in range(gomos):
        x0, x1 = -3.16 + 6.32 * g / gomos, -3.16 + 6.32 * (g + 1) / gomos
        cai = lambda u: 0.62 + 0.34 * math.sin(u * math.pi)
        linhas = [[(x0 + (x1 - x0) * u, 5.12 - cai(u) * v, 0.28 + 0.05 * math.sin(v * math.pi * 3.0) * math.sin(u * math.pi)) for v in (0, 0.25, 0.5, 0.75, 1)] for u in (q / 6 for q in range(7))]
        p.folha(linhas, 'Blood' if g % 2 else 'NadirRedDark', 0.018, avesso=vinho)
        tubo(p, [(l[-1][0], l[-1][1], l[-1][2]) for l in linhas], 0.026, ouro, 6)
        for q in range(1, 12):
            u = q / 12
            x, y = x0 + (x1 - x0) * u, 5.12 - cai(u)
            tor(p, [(0.004, y), (0.013, y - 0.09)][::-1], ouro, 4, (x, 0, 0.28), em='d')
    for g in range(gomos + 1):
        x = -3.16 + 6.32 * g / gomos
        tor(p, [(0.03, 5.14), (0.06, 5.0), (0.05, 4.8), (0.09, 4.38), (0.07, 4.36)][::-1], ouro, 8, (x, 0, 0.29))
    macio(p, -3.24, 5.08, 0.0, 3.24, 5.26, 0.34, nogueira, 0.02, 0.03, 2, 1), macio(p, -3.27, 5.26, 0.0, 3.27, 5.32, 0.36, ouro, 0.02, 0.015, 2, 1)
    laminaFina(p, [(-0.8, 5.3), (0.8, 5.3), (0.55, 5.36), (0, 5.4), (-0.55, 5.36)], 0.06, ouro, lambda u, v, t: (u, v, 0.2 + t), 0.01)


def tapeteNobre(p, w, d, nx, nz, campo='NadirRedDark', miolo=vinhoClaro):
    bordaTapete(p, w, d, ouroVelho, 0.014)
    with p.frame(0, 0.014, 0, 0, -90):
        t = Pintura(p, -w / 2, -d / 2, w / 2, d / 2, 0.0)
        ret = lambda e, cor: t.ret(e / w, e / d, 1 - e / w, 1 - e / d, cor)
        t.ret(0, 0, 1, 1, ouroVelho), ret(0.05, 'DeepBlack'), ret(0.2, ouro), ret(0.235, campo)
        for a in range(nx):
            for b in range(nz):
                u, v, e, f = (0.3 + (w - 0.6) * (a + 0.5) / nx) / w, (0.3 + (d - 0.6) * (b + 0.5) / nz) / d, (w - 0.6) / nx / w * 0.42, (d - 0.6) / nz / d * 0.42
                for g, cor in ((1, ouroVelho), (0.86, miolo), (0.34, ouro)): t.pol([(u - e * g, v), (u, v - f * g), (u + e * g, v), (u, v + f * g)], cor, False)


@fino('cs_pilar', 0.64, 0.64, 3.9, 'coluna de mármore do salão com base e capitel dourados; do piso ao mezanino (3,9 m)', familia='tundra', solido=[(-0.2, 0, -0.2, 0.2, 3.9, 0.2)])
def pilarSalao(p, rng, i):
    cx(p, -0.3, 0, -0.3, 0.3, 0.22, 0.3, nogueira, 0.02), cx(p, -0.27, 0.22, -0.27, 0.27, 0.27, 0.27, ouro, 0.008)
    tor(p, [(0.25, 0.265), (0.26, 0.3), (0.21, 0.35), (0.19, 0.4)], ouro, 14)
    n = 12
    p.aneis([[(math.cos(math.tau * q / (n * 2)) * (r - (0.014 if q % 2 else 0)), y, math.sin(math.tau * q / (n * 2)) * (r - (0.014 if q % 2 else 0))) for q in range(n * 2)] for r, y in ((0.185, 0.39), (0.188, 1.6), (0.16, 3.38))], 'CharLace')
    tor(p, [(0.165, 3.34), (0.19, 3.37), (0.19, 3.41), (0.165, 3.44), (0.18, 3.5), (0.27, 3.66), (0.28, 3.7)], ouro, 14)
    for q in range(8):
        a = math.tau * q / 8
        with p.frame(math.sin(a) * 0.185, 3.45, math.cos(a) * 0.185, math.degrees(a), 24): laminaFina(p, [(-0.045, 0), (0.045, 0), (0.05, 0.12), (0, 0.22), (-0.05, 0.12)], 0.016, ouroVelho, lambda u, v, t: (u, v, t), em='d')
    cx(p, -0.3, 3.69, -0.3, 0.3, 3.9, 0.3, nogueira, 0.015), cx(p, -0.312, 3.77, -0.312, 0.312, 3.81, 0.312, ouro, 0.004)


@fino('cs_tapete', 5.6, 3.6, 0.03, 'tapete grande de losangos dourados para mesa de jogo', solido=None, familia='tundra', variantes=2)
def tapeteJogo(p, rng, i): tapeteNobre(p, 5.58, 3.58, 7, 4, ('NadirRedDark', 'BossReserved02')[i], (vinhoClaro, 'CastleRoofDark')[i])


@fino('cs_passadeira', 1.8, 2.7, 0.03, 'passadeira de entrada, comprida em z', solido=None, familia='tundra')
def passadeira(p, rng, i): tapeteNobre(p, 1.78, 2.68, 2, 4)


@fino('cs_poster', 1.0, 0.09, 1.5, 'cartaz emoldurado de noite de gala; base a 1 m', onde='parede', solido=None, familia='tundra', variantes=3)
def tapeteNobre(p, w, d, nx, nz, campo='NadirRedDark', miolo=vinhoClaro):
    bordaTapete(p, w, d, ouroVelho, 0.014)
    with p.frame(0, 0.014, 0, 0, -90):
        t = Pintura(p, -w / 2, -d / 2, w / 2, d / 2, 0.0)
        ret = lambda e, cor: t.ret(e / w, e / d, 1 - e / w, 1 - e / d, cor)
        t.ret(0, 0, 1, 1, ouroVelho), ret(0.05, 'DeepBlack'), ret(0.2, ouro), ret(0.235, campo)
        for a in range(nx):
            for b in range(nz):
                u, v, e, f = (0.3 + (w - 0.6) * (a + 0.5) / nx) / w, (0.3 + (d - 0.6) * (b + 0.5) / nz) / d, (w - 0.6) / nx / w * 0.42, (d - 0.6) / nz / d * 0.42
                for g, cor in ((1, ouroVelho), (0.86, miolo), (0.34, ouro)): t.pol([(u - e * g, v), (u, v - f * g), (u + e * g, v), (u, v + f * g)], cor, False)


@fino('cs_pilar', 0.64, 0.64, 3.9, 'coluna de mármore do salão com base e capitel dourados; do piso ao mezanino (3,9 m)', familia='tundra', solido=[(-0.2, 0, -0.2, 0.2, 3.9, 0.2)])
def pilarSalao(p, rng, i):
    cx(p, -0.3, 0, -0.3, 0.3, 0.22, 0.3, nogueira, 0.02), cx(p, -0.27, 0.22, -0.27, 0.27, 0.27, 0.27, ouro, 0.008)
    tor(p, [(0.25, 0.265), (0.26, 0.3), (0.21, 0.35), (0.19, 0.4)], ouro, 14)
    n = 12
    p.aneis([[(math.cos(math.tau * q / (n * 2)) * (r - (0.014 if q % 2 else 0)), y, math.sin(math.tau * q / (n * 2)) * (r - (0.014 if q % 2 else 0))) for q in range(n * 2)] for r, y in ((0.185, 0.39), (0.188, 1.6), (0.16, 3.38))], 'CharLace')
    tor(p, [(0.165, 3.34), (0.19, 3.37), (0.19, 3.41), (0.165, 3.44), (0.18, 3.5), (0.27, 3.66), (0.28, 3.7)], ouro, 14)
    for q in range(8):
        a = math.tau * q / 8
        with p.frame(math.sin(a) * 0.185, 3.45, math.cos(a) * 0.185, math.degrees(a), 24): laminaFina(p, [(-0.045, 0), (0.045, 0), (0.05, 0.12), (0, 0.22), (-0.05, 0.12)], 0.016, ouroVelho, lambda u, v, t: (u, v, t), em='d')
    cx(p, -0.3, 3.69, -0.3, 0.3, 3.9, 0.3, nogueira, 0.015), cx(p, -0.312, 3.77, -0.312, 0.312, 3.81, 0.312, ouro, 0.004)


@fino('cs_tapete', 5.6, 3.6, 0.03, 'tapete grande de losangos dourados para mesa de jogo', solido=None, familia='tundra', variantes=2)
def tapeteJogo(p, rng, i): tapeteNobre(p, 5.58, 3.58, 7, 4, ('NadirRedDark', 'BossReserved02')[i], (vinhoClaro, 'CastleRoofDark')[i])


@fino('cs_passadeira', 1.8, 2.7, 0.03, 'passadeira de entrada, comprida em z', solido=None, familia='tundra')
def passadeira(p, rng, i): tapeteNobre(p, 1.78, 2.68, 2, 4)


@fino('cs_poster', 1.0, 0.09, 1.5, 'cartaz emoldurado de noite de gala; base a 1 m', onde='parede', solido=None, familia='tundra', variantes=3)
def posterGala(p, rng, i):
    cx(p, -0.48, 0.02, 0, 0.48, 1.48, 0.02, nogueira, 0)
    frisa(p, -0.5, 0, 0.5, 1.5, ((0, 0), (0.0, 0.05), (0.02, 0.07), (0.05, 0.06), (0.07, 0.03), (0.075, 0.018)), ouro)
    t = Pintura(p, -0.43, 0.07, 0.43, 1.43, 0.0235)
    t.ret(0, 0, 1, 1, (vinhoClaro, 'BossReserved02', 'PineDark')[i])
    for q in range(9):
        a = math.radians(-80 + 20 * q)
        t.pol([(0.5, 0.3), (0.5 + math.sin(a - 0.06) * 1.6, 0.3 + math.cos(a - 0.06) * 1.1), (0.5 + math.sin(a + 0.06) * 1.6, 0.3 + math.cos(a + 0.06) * 1.1)], (vinho, 'CastleRoof', 'PineMid')[i], False)
    t.sobe()
    t.bola(0.5, 0.52, 0.31, ouro, 28)
    if i == 0: t.bola(0.5, 0.52, 0.28, rubro, 28), [t.pol([(0.5, 0.52)] + [(0.5 + math.sin(math.tau * (q + e) / 12) * 0.28, 0.52 + math.cos(math.tau * (q + e) / 12) * 0.28 * 0.632) for e in (0, 0.5, 1)], preto, False) for q in range(0, 12, 2)], t.sobe(), t.bola(0.5, 0.52, 0.1, ouro, 18), t.bola(0.5, 0.52, 0.07, vinho, 18)
    if i == 1: t.pol([(0.34, 0.42), (0.52, 0.38), (0.6, 0.62), (0.42, 0.66)], marfim), t.pol([(0.5, 0.38), (0.68, 0.43), (0.6, 0.67), (0.42, 0.62)], marfim), naipe(t, 'copas', 0.55, 0.525, 0.07, rubro)
    if i == 2: t.pol([(0.36, 0.38), (0.64, 0.38), (0.53, 0.47), (0.53, 0.55), (0.72, 0.67), (0.28, 0.67), (0.47, 0.55), (0.47, 0.47)], marfim), t.pol([(0.36, 0.63), (0.64, 0.63), (0.52, 0.56), (0.48, 0.56)], 'LureGlow')
    t.ret(0.06, 0.04, 0.94, 0.16, preto)
    p.texto(('NOITE DA ROLETA', 'NOITE DAS CARTAS', 'BRINDE DA CASA')[i], (0, 0.206, 0.0275), 0.07, ouro, largura=0.7)
    p.texto('BELLACORTE', (0, 1.26, 0.0275), 0.11, marfim, largura=0.74)
    p.texto(('A casa sempre agradece', 'Traga dinheiro, leve lembrança', 'Saúde, enquanto há')[i], (0, 1.13, 0.0275), 0.036, marfim, largura=0.7)


@fino('cs_marquise', 9.28, 2.96, 1.2, 'marquise acesa da porta do cassino, com letreiro nas três faces; base a 3,2 m', onde='parede', fora=True, familia='tundra', luz=(0, -0.3, 1.5), brilho=('LureGlow', 11.0, 2.6), centra='')
def marquiseCassino(p, rng, i):
    p.fundo = True
    w, d = 4.5, 2.8
    corpo_ = lambda e, h: [(-w + e, h, 0.0), (-w + e, h, d * 0.72), (-w * 0.72, h, d - e), (w * 0.72, h, d - e), (w - e, h, d * 0.72), (w - e, h, 0.0)]
    p.aneis([corpo_(0.1, 0.06), corpo_(0.0, 0.12), corpo_(0.0, 0.92), corpo_(0.12, 1.0)], nogueira)
    p.aneis([corpo_(-0.05, 0.1), corpo_(-0.09, 0.13), corpo_(-0.09, 0.19), corpo_(-0.03, 0.22)], ouro), p.aneis([corpo_(-0.03, 0.84), corpo_(-0.09, 0.87), corpo_(-0.09, 0.94), corpo_(-0.03, 0.97)], ouro)
    p.aneis([[(x, y, z) for x, y, z in corpo_(0.14, 0.03)], [(x, y, z) for x, y, z in corpo_(0.14, 0.062)]], 'BossReserved04')
    p.aneis([corpo_(0.16, 0.99), corpo_(0.13, 1.07), corpo_(0.22, 1.15), corpo_(0.6, 1.2)], 'Snow', liso=True)
    faces_ = [((-w, d * 0.72), (-w * 0.72, d)), ((-w * 0.72, d), (w * 0.72, d)), ((w * 0.72, d), (w, d * 0.72)), ((-w, 0.0), (-w, d * 0.72)), ((w, d * 0.72), (w, 0.0))]
    for k, (a, b) in enumerate(faces_):
        L = math.dist(a, b)
        m = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)
        yaw = (-math.degrees(math.atan2(d * 0.28, w * 0.28)), 0, math.degrees(math.atan2(d * 0.28, w * 0.28)), -90, 90)[k]
        with p.frame(m[0], 0, m[1], yaw):
            cx(p, -L / 2 + 0.12, 0.27, -0.01, L / 2 - 0.12, 0.79, 0.02, 'LureGlow', 0, 'g')
            if k == 1: letreiro(p, 'CASSINO BELLACORTE', (0, 0.53, 0.05), 0.42, vinhoClaro, vinho, 0.03, 'k', largura=L - 0.7, fina=2)
            elif k > 2: letreiro(p, 'ROLETA  CARTAS', (0, 0.53, 0.04), 0.24, vinhoClaro, vinho, 0.02, 'k', largura=L - 0.4, fina=2)
            else: letreiro(p, 'GALA', (0, 0.53, 0.04), 0.26, vinhoClaro, vinho, 0.02, 'k', largura=L - 0.4, fina=2)
            n = max(2, round(L / 0.36))
            for q in range(n):
                for h in (0.16, 0.905): bolha(p, (-L / 2 + L * (q + 0.5) / n, h, 0.1), 0.034, 'HotSpark', 6, 4, 'g')
    for a in range(9):
        for b in range(4):
            x, z = -3.6 + a * 0.9, 0.45 + b * 0.62
            if abs(x) > w * 0.72 and z > d * 0.72: continue
            tor(p, [(0.085, 0.02), (0.085, 0.034)], ouro, 8, (x, 0, z)), bolha(p, (x, 0.04, z), (0.05, 0.035, 0.05), 'HotSpark', 8, 4, 'g')


@fino('cs_coluna', 0.7, 0.7, 3.2, 'coluna de mármore negro com base e capitel dourados, para a marquise', fora=True, familia='tundra', solido=[(-0.24, 0, -0.24, 0.24, 3.2, 0.24)])
def colunaMarquise(p, rng, i):
    cx(p, -0.34, 0, -0.34, 0.34, 0.2, 0.34, preto, 0.02)
    tor(p, [(0.31, 0.2), (0.32, 0.25), (0.27, 0.31), (0.24, 0.34)], ouro, 20)
    n = 16
    p.aneis([[(math.cos(math.tau * q / (n * 2)) * (r - (0.018 if q % 2 else 0)), y, math.sin(math.tau * q / (n * 2)) * (r - (0.018 if q % 2 else 0))) for q in range(n * 2)] for r, y in ((0.225, 0.33), (0.205, 2.8))], 'CharStrap')
    tor(p, [(0.21, 2.78), (0.25, 2.81), (0.25, 2.85), (0.21, 2.88), (0.24, 2.96), (0.32, 3.06), (0.33, 3.1)], ouro, 20)
    cx(p, -0.35, 3.09, -0.35, 0.35, 3.2, 0.35, preto, 0.012)


@fino('cs_letreiro', 7.4, 0.5, 2.3, 'letreiro de lâmpadas com armação de ferro, para cima do telhado ou terraço', onde='chao', fora=True, familia='tundra', luz=(0, 1.2, 1.0), brilho=('LureGlow', 12.0, 2.2), centra='x', solido=[(-3.6, 0, -0.2, 3.6, 0.1, 0.2)])
def letreiroTelhado(p, rng, i):
    p.fundo = True
    for y in (0.35, 1.72): ripa(p, (-3.66, y, -0.08), (3.66, y, -0.08), 0.05, 0.05, 'DrillIron', 0.008)
    for q in range(7):
        x = -3.3 + 1.1 * q
        ripa(p, (x, 0, -0.08), (x, 1.78, -0.08), 0.05, 0.05, 'DrillIron', 0.008), ripa(p, (x, 1.0, -0.1), (x, 0.03, -0.24), 0.035, 0.035, 'DrillIron', 0.006)
    letreiro(p, 'BELLACORTE', (0, 1.02, 0.14), 1.05, ouro, vinho, 0.17, 'k', largura=7.0, gordo=0.05)
    letreiro(p, 'BELLACORTE', (0, 1.02, 0.155), 1.05, 'LureGlow', None, 0.0, 'g', largura=7.0, gordo=0.0)
    cx(p, -3.6, 0.4, -0.058, 3.6, 1.64, -0.026, vinho, 0.01), frisa(p, -3.64, 0.36, 3.64, 1.68, ((0, -0.06), (0.0, 0.01), (0.03, 0.01), (0.05, -0.03)), ouro)
    cx(p, -3.64, 0.36, -0.078, 3.64, 1.68, -0.058, 'DrillIron', 0)
    for q in range(26):
        x = -3.56 + 7.12 * q / 25
        y = 1.86 + 0.34 * (1 - abs(q / 25 * 2 - 1) ** 1.6)
        bolha(p, (x, y, 0.02), 0.045, 'LureGlow', 7, 5, 'g')
    varreFina(p, [(-3.62 + 7.24 * q / 20, 1.86 + 0.34 * (1 - abs(q / 20 * 2 - 1) ** 1.6), -0.03) for q in range(21)], 0.07, 0.09, ouro, lado=(0, 0, 1))
    for q in range(1, 6): x = -3.3 + 1.1 * q; ripa(p, (x, 1.72, -0.06), (x, 1.84 + 0.34 * (1 - abs(x / 3.62) ** 1.6), -0.04), 0.03, 0.03, 'DrillIron', 0)


mostra = {'cassino_a': ['cs_roleta', 'cs_mesa_cartas', 'cs_poquer', 'cs_dados', 'cs_caca_niquel', 'cs_gaiola'], 'cassino_b': ['cs_lustre', 'cs_pendente', 'cs_arandela', 'cs_cabine', 'cs_cadeira', 'cs_banqueta', 'cs_piano', 'cs_champanhe'], 'cassino_c': ['cs_balde', 'cs_torre_tacas', 'cs_bar_fundo', 'cs_balcao', 'cs_monitores', 'cs_contagem', 'cs_roda_sorte'], 'cassino_d': ['cs_lavatorio', 'cs_reservado', 'cs_cortina_palco', 'cs_poster', 'cs_tapete', 'cs_passadeira', 'cs_letreiro', 'cs_marquise', 'cs_coluna']}

if __name__ == '__main__': confereFina(args() or [n for q in mostra.values() for n in q])
