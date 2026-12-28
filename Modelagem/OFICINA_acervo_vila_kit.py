from OFICINA_acervo import *
import ABISMO_defesa

chamas = {'fogueira': (0, 0.06, 0), 'forja': (-0.05, 1.0, -0.02), 'lareira_pedra': (0, 0.28, 0.31), 'lareira_nobre': (0, 0.3, 0.31), 'tocha_parede': (0, 0.72, 0.24), 'braseiro': (0, 0.95, 0), 'lanterna_parede': (0, 0.17, 0.27), 'lanterna_teto': (0, -0.8, 0), 'lanterna_poste': (0.28, 2.17, 0), 'lampiao': (0, 0.15, 0), 'vela_mesa': (0, 0.2, 0), 'castical_alto': (0, 1.84, 0), 'pilar_vela': (0, 1.34, 0), 'velas_grupo': (0, 0.36, 0), 'lustre_ferro': (0, -1.05, 0), 'lustre_nobre': (0, -1.2, 0), 'cristal_lume_a': (0, 1.4, 0), 'cristal_lume_b': (0, 1.15, 0), 'cristal_lume_c': (0, 0.55, 0)}
semFogo = {'lanterna_parede', 'lanterna_teto', 'lanterna_poste', 'lampiao', 'vela_mesa', 'castical_alto', 'pilar_vela', 'velas_grupo', 'lustre_ferro', 'lustre_nobre', 'cristal_lume_a', 'cristal_lume_b', 'cristal_lume_c'}
claras, medias, escuras = ('PlankLight', 'LogLight', 'PlankLight'), ('PlankDark', 'RoofShingle', 'PlankDark', 'TreantBark'), ('WoodDark', 'BarkDark', 'WoodDark', 'RoofShingleDark')
ferro, latao = 'MetalDark', 'Brass'
capas = ('CastleBanner', 'ClothNavy', 'PineDark', 'Leather', 'CastleRoof', 'TimberRedDark', 'AgedGoldDark', 'VerdigrisDark', 'WoodDark')
quadrado = math.sqrt(0.5)


def cx(k, x, y, z, w, h, d, cor, sem='', topo=None, ch=None, eixo=None): k.quina(x - w / 2, y, z - d / 2, x + w / 2, y + h, z + d / 2, cor, sem, topo, ch, eixo)


def fofo(k, x, y, z, w, h, d, cor, quina=0.32, rot=(0, 0, 0)): k.box((x, y + h / 2, z), (w, h, d), cor, rot, min(w, h, d) * quina)


def tabuas(k, x0, y0, z0, x1, y1, z1, n, lado='z', cores=medias, semente=1, ondula=0.003, ch=None):
    rng = random.Random(semente)
    lo, hi = [x0, y0, z0], [x1, y1, z1]
    i = 'xyz'.index(lado)
    fino = min((j for j in range(3) if j != i), key=lambda j: hi[j] - lo[j])
    eixo = 3 - i - fino
    passo = (hi[i] - lo[i]) / n
    for q in range(n):
        a, c = list(lo), list(hi)
        a[i], c[i] = lo[i] + passo * q, lo[i] + passo * (q + 1)
        c[fino] -= rng.random() * ondula
        k.quina(*a, *c, cores[(q + semente) % len(cores)], '', None, ch, eixo)


def perna(k, x, z, h, s0, s1, cor, y=0.0, n=4): k.torneia([(s0 * (quadrado if n == 4 else 0.5), 0), (s1 * (quadrado if n == 4 else 0.5), h)], cor, n, (x, y, z))


def torneada(k, x, z, h, r, cor, y=0.0, n=8): k.torneia([(r * 0.8, 0), (r, h * 0.05), (r * 0.6, h * 0.14), (r * 0.72, h * 0.3), (r * 1.05, h * 0.5), (r * 0.66, h * 0.7), (r * 0.6, h * 0.78), (r, h * 0.84), (r, h)], cor, n, (x, y, z))


def cavalete(k, x, h, d, cor, topo=0.07):
    cx(k, x, 0, 0, 0.12, 0.09, d, cor)
    cx(k, x, 0.09, 0, 0.09, h - 0.17, d * 0.36, cor)
    cx(k, x, h - 0.08, 0, 0.1, 0.08, d * 0.94, cor)


def mesa(k, w, d, h, n, cavaletes, tons=medias, pe='WoodDark', semente=1):
    tabuas(k, -w / 2, h - 0.07, -d / 2, w / 2, h, d / 2, n, 'z', tons, semente)
    for x in cavaletes: cavalete(k, x, h - 0.07, d * 0.8, pe)
    a, c = cavaletes[0], cavaletes[-1]
    k.quina(a - 0.13, h * 0.36, -0.035, c + 0.13, h * 0.36 + 0.11, 0.035, pe)
    for x, s in ((a, -1), (c, 1)): cx(k, x + s * 0.085, h * 0.36 - 0.03, 0, 0.035, 0.17, 0.045, 'PlankLight')


def puxador(k, x, y, z, r=0.018, cor=latao): k.torneia([(r * 0.6, 0), (r * 0.6, r), (r, r * 1.5), (r * 0.5, r * 2.2)], cor, 6, (x, y, z), 'z')


def garrafa(k, x, y, z, cor='JungleGrassDark', s=1.0, rolha='PlankLight', n=8):
    k.torneia([(0.04 * s, 0), (0.043 * s, 0.02 * s), (0.043 * s, 0.15 * s), (0.017 * s, 0.205 * s), (0.017 * s, 0.26 * s)], cor, n, (x, y, z))
    k.torneia([(0.012 * s, 0.259 * s), (0.013 * s, 0.285 * s)], rolha, 6, (x, y, z), tampas=(False, True))


def caneca(k, x, y, z, s=1.0, giro=0.0, cor='PlankLight', cheia=True, n=8):
    k.torneia([(0.043 * s, 0), (0.046 * s, 0.03 * s), (0.043 * s, 0.115 * s), (0.036 * s, 0.115 * s), (0.036 * s, 0.095 * s)], lambda i, _: ferro if i == 0 else cor, n, (x, y, z))
    if cheia: k.torneia([(0.0355 * s, 0.09 * s), (0.034 * s, 0.112 * s)], 'MushroomCream', 8, (x, y, z), tampas=(False, True))
    with k.frame(x, y + 0.058 * s, z, giro): k.argola((0.046 * s, 0, 0), 0.034 * s, 0.0075 * s, cor, 6 if n > 6 else 4, 'z', 4 if n > 6 else 3, -90, 90)


def pote(k, x, y, z, r, h, cor, tampa='Canvas', n=8):
    k.torneia([(r * 0.72, 0), (r, h * 0.3), (r, h * 0.62), (r * 0.66, h * 0.84), (r * 0.7, h * 0.88)], cor, n, (x, y, z))
    if tampa: k.torneia([(r * 0.82, h * 0.87), (r * 0.8, h * 0.94), (r * 0.5, h)], tampa, n, (x, y, z))


def vaso(k, x, y, z, perfil, cor, n=10, dentro=None, esp=0.02):
    interno = [(max(r - esp, 0.004), h) for r, h in reversed(perfil)]
    interno[-1] = (interno[-1][0], perfil[0][1] + esp)
    m = len(perfil)
    k.torneia(perfil + interno, lambda i, _: cor if i < m or not dentro else dentro, n, (x, y, z))


def livros(k, x0, x1, y, z0, z1, alto, rng, cheio=0.92, grosso=(0.035, 0.07)):
    x = x0
    while x < x0 + (x1 - x0) * cheio:
        w = min(rng.uniform(*grosso), x1 - x)
        if w < 0.02: break
        h, f, cor = alto * rng.uniform(0.7, 0.97), z1 - rng.uniform(0.0, 0.025), rng.choice(capas)
        k.quina(x, y, z0, x + w - 0.002, y + h, f, cor, 'bt', None, 0)
        if rng.random() < 0.5: k.quad((x + 0.002, y + h * 0.72, f + 0.003), (x + w - 0.004, y + h * 0.72, f + 0.003), (x + w - 0.004, y + h * 0.8, f + 0.003), (x + 0.002, y + h * 0.8, f + 0.003), 'AgedGold')
        x += w


def tomo(k, x, y, z, w, h, d, yaw, cor):
    with k.frame(x, y, z, yaw):
        cx(k, 0, 0, 0, w, h * 0.16, d, cor, ch=0)
        cx(k, 0.001, h * 0.16, 0, w - 0.026, h * 0.68, d - 0.026, 'Paper', ch=0)
        cx(k, 0, h * 0.84, 0, w, h * 0.16, d, cor, ch=0)
        cx(k, -w / 2 + 0.004, h * 0.16, 0, 0.008, h * 0.68, d, cor, 'bc', ch=0)


def perfilBarril(r, h, topo=0.03): return [(r * 0.74, topo), (r * 0.74, 0), (r * 0.82, 0), (r * 0.865, h * 0.07), (r * 0.9, h * 0.07), (r * 0.925, h * 0.14), (r * 0.895, h * 0.14), (r * 0.955, h * 0.3), (r * 0.985, h * 0.3), (r, h * 0.37), (r * 0.975, h * 0.37), (r * 0.985, h * 0.5), (r * 0.975, h * 0.63), (r, h * 0.63), (r * 0.985, h * 0.7), (r * 0.955, h * 0.7), (r * 0.895, h * 0.86), (r * 0.925, h * 0.86), (r * 0.9, h * 0.93), (r * 0.865, h * 0.93), (r * 0.82, h), (r * 0.74, h), (r * 0.74, h - topo)]


def barrilEm(k, c, r, h, eixo='y', n=14, tons=('PlankDark', 'RoofShingle'), aro=ferro, tampa='PlankLight', topo=0.03, simples=False):
    if simples: return k.torneia([(r * 0.76, topo), (r * 0.76, 0), (r * 0.86, 0), (r * 0.92, h * 0.14), (r * 0.97, h * 0.28), (r, h * 0.5), (r * 0.97, h * 0.72), (r * 0.92, h * 0.86), (r * 0.86, h), (r * 0.76, h), (r * 0.76, h - topo)], lambda i, q: tampa if i in (0, 9) else aro if i in (3, 6) else tons[q % 2], n, c, eixo)
    aros = {3, 4, 5, 8, 9, 12, 13, 16, 17, 18}
    k.torneia(perfilBarril(r, h, topo), lambda i, q: tampa if i in (0, 21) else aro if i in aros else tons[q % 2], n, c, eixo)


def saco(k, x, y, z, s=1.0, cor='Canvas', corda='Rope', giro=0.0, gordo=1.0):
    with k.frame(x, y, z, giro, scale=s):
        k.rings([[(math.cos(math.tau * i / 10) * r * gordo * (1 + 0.05 * (i % 2)), h, math.sin(math.tau * i / 10) * r * (1 + 0.05 * (i % 2)) * 0.88) for i in range(10)] for r, h in ((0.15, 0), (0.205, 0.05), (0.218, 0.2), (0.19, 0.38), (0.1, 0.49), (0.05, 0.525), (0.085, 0.6), (0.08, 0.605))], cor, smooth=True)
        k.torneia([(0.056, 0.508), (0.068, 0.522), (0.056, 0.538)], corda, 8)


def almofadaPano(k, x, y, z, w, h, d, cor, yaw=0, pitch=0): fofo(k, x, y, z, w, h, d, cor, 0.42, (yaw, pitch, 0))


def cortina(k, x0, x1, y0, y1, z, amp, ondas, cor, esp=0.022, aperto=None, n=None):
    n = n or ondas * 4
    alturas = [0, 1] if aperto is None else [0, aperto[0] * 0.55, aperto[0] - 0.03, aperto[0] + 0.03, aperto[0] + 0.22, 1]
    linhas = []
    for t in alturas:
        s, puxa = 1.0, 0.0
        if aperto is not None:
            q = max(0.0, 1 - abs(t - aperto[0]) / 0.42) ** 1.5
            s = 1 - (1 - aperto[1]) * q
            puxa = aperto[2] * q
        m = (x0 + x1) / 2 + puxa
        frente = [(m + (i / n - 0.5) * (x1 - x0) * s, y0 + (y1 - y0) * t, z + math.sin(math.tau * ondas * i / n) * amp) for i in range(n + 1)]
        linhas.append(frente + [(px, py, pz - esp) for px, py, pz in reversed(frente)])
    k.rings(linhas, cor, smooth=False)


def losango(k, x, y, z, w, h, cor, esp=0.006): k.chapa([(x, y - h / 2), (x + w / 2, y), (x, y + h / 2), (x - w / 2, y)], z, z + esp, cor)


def brasao(k, x, y, z, s, cor='AgedGold', esp=0.007):
    losango(k, x, y, z, 0.17 * s, 0.4 * s, cor, esp)
    for l in (-1, 1): k.chapa([(x + l * 0.12 * s, y - 0.1 * s), (x + l * 0.2 * s, y + 0.02 * s), (x + l * 0.15 * s, y + 0.18 * s), (x + l * 0.1 * s, y + 0.03 * s)], z, z + esp, cor)
    k.chapa([(x - 0.17 * s, y - 0.27 * s), (x + 0.17 * s, y - 0.27 * s), (x + 0.12 * s, y - 0.215 * s), (x - 0.12 * s, y - 0.215 * s)], z, z + esp, cor)


def corrente(k, a, c, r=0.02, cor=ferro):
    a, c = Vector(a), Vector(c)
    n = max(2, round((c - a).length / (r * 4)))
    for i in range(n):
        p, q = a.lerp(c, i / n), a.lerp(c, (i + 1.12) / n)
        k.viga(p, q, r * (1.5 if i % 2 else 0.5), r * (0.5 if i % 2 else 1.5), cor, 0)


def vela(b, x, y, z, h=0.12, r=0.02, nome=None):
    b.m.torneia([(r, 0), (r * 0.88, h)], 'MushroomCream', 6 if r < 0.028 else 8, (x, y, z), tampas=(False, True))
    b.mg.torneia([(0.003, 0), (r * 0.42, 0.018), (0.001, 0.055)], 'Flash', 5, (x, y + h, z), tampas=(False, False))


def lenha(k, a, c, r=0.055, cor='BarkLight', n=7):
    k.tube(a, c, r, r * 0.92, n, cor, (False, False), False)
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized() * 0.001
    k.tube(a, a + d * 0.5, r, r, n, 'LogEnd', (True, False), False)
    k.tube(c - d * 0.5, c, r * 0.92, r * 0.92, n, 'LogEnd', (False, True), False)


def pedras(k, x0, x1, y0, y1, z, fiada=0.2, larga=(0.22, 0.42), cores=('CastleStone', 'StoneBlock', 'Concrete', 'CastleStoneDark'), semente=1, alto=0.025, lado='f'):
    rng = random.Random(semente)
    n = max(1, round((y1 - y0) / fiada))
    for i in range(n):
        a, c = y0 + (y1 - y0) * i / n, y0 + (y1 - y0) * (i + 1) / n
        x = x0
        w = rng.uniform(*larga) * (0.6 if i % 2 else 1)
        while x < x1 - 0.01:
            e = x1 if x1 - x - w < larga[0] * 0.6 else x + w
            k.almofada(x + 0.008, e - 0.008, a + 0.008, c - 0.008, z, alto * rng.uniform(0.7, 1.2), 0.02, 1, rng.choice(cores))
            x, w = e, rng.uniform(*larga)


def rocha(k, x, z, r, cor, semente=1, alto=0.75, y=0.0, afunda=0.35):
    s = random.Random(semente)
    k.blob((x, y + r * alto * afunda, z), (r, r * alto, r * (0.8 + 0.4 * s.random())), cor, 1, 0.14, semente, False, False, 1.4, -r * alto * afunda)


def folhinha(k, x, y, z, w, d, yaw=0, cor='Paper', linhas=5, esp=0.004, entorta=0.004):
    with k.frame(x, y, z, yaw):
        k.rings([[(-w / 2, 0, d / 2), (w / 2, 0, d / 2), (w / 2, 0, -d / 2), (-w / 2, 0, -d / 2)], [(-w / 2, esp + entorta, d / 2), (w / 2, esp, d / 2), (w / 2, esp + entorta, -d / 2), (-w / 2, esp, -d / 2)]], cor)
        for i in range(linhas):
            t = -d / 2 + d * (0.16 + 0.7 * i / max(1, linhas - 1))
            r = w * (0.2 if i == linhas - 1 else 0.36)
            alt = esp + entorta + 0.0012
            k.quad((-w * 0.36, alt, t + 0.004), (r, alt, t + 0.004), (r, alt, t - 0.004), (-w * 0.36, alt, t - 0.004), 'StoneDust')
