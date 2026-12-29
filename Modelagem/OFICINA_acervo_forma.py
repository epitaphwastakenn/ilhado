from contextlib import contextmanager
from functools import wraps
from mathutils.geometry import tessellate_polygon
from OFICINA_acervo_cidade_kit import *
from ABISMO_base import Bloco

__all__ = ['Livre', 'livre', 'quadros', 'seccoes', 'escama', 'plumagem', 'plumaLonga', 'olho', 'dentro', 'forma', 'lamina', 'dupla', 'chanfrado', 'torneado', 'tubo', 'pele', 'pano', 'corda', 'rebite', 'folhaViva', 'petala', 'pena', 'leque', 'folhudo', 'capimLongo', 'palma', 'coqueiroDe', 'copaCheia', 'arvoreDe', 'bananeiraDe',
           'florDe', 'especies', 'flores', 'forracao', 'canteiro_de', 'estilosCanteiro', 'arbusto', 'cerca_viva', 'trepadeira', 'cascata', 'touceira', 'vasoPlanta', 'vasoBarro', 'fruta', 'peixeDe', 'rosto', 'cacho', 'balde', 'buque', 'alho', 'pimenta', 'maco', 'melancia', 'abacaxi', 'cesta', 'queijoDe', 'paoDe', 'linguica', 'pernil', 'bife', 'repolho', 'enraiza', 'manta', 'penca', 'casca', 'figura', 'mao', 'coroa', 'aureola', 'mecha', 'vela']

crua = ZM_molde.Peca


class Livre(Objeto):
    def cano(self, *a, **op): return crua.cano(self, *a, **op)

    def torno(self, *a, **op): return crua.torno(self, *a, **op)


def livre(p):
    p.__class__ = Livre
    if not hasattr(p, 'd'): p.d = p.k
    return p


@contextmanager
def dentro(b, fora=True):
    antes = len(Kit.solids)
    p = Livre()
    yield p
    del Kit.solids[antes:]
    poeMolde(b, guardaMolde(p), fora)


def forma(faz):
    @wraps(faz)
    def chama(b, *a, **op):
        if not isinstance(b, Bloco): return faz(b, *a, **op)
        with dentro(b) as p: return faz(p, *a, **op)
    return chama


def rumo(giro):
    g = math.radians(giro)
    return Vector((math.sin(g), 0, math.cos(g))), Vector((math.cos(g), 0, -math.sin(g)))


def lamina(p, linhas, cor, em='k', avesso=None, liso=True):
    cam, feitas = p.camada(em), []
    for lado in (0, 1):
        tons = cor if lado == 0 or avesso is None else avesso
        g = [[cam.vert(q) for q in l] for l in linhas]
        for i, (a, c) in enumerate(zip(g, g[1:])):
            for j in range(max(len(a), len(c)) - 1):
                u, v = [min(j, len(a) - 1), min(j + 1, len(a) - 1)], [min(j, len(c) - 1), min(j + 1, len(c) - 1)]
                q = list(dict.fromkeys((a[u[0]], c[v[0]], c[v[1]], a[u[1]])))
                if len(q) < 3: continue
                f = cam.bm.faces.new(q if lado == 0 else [q[0], *q[:0:-1]])
                f.material_index = cam.slot(tons(i, j) if callable(tons) else tons)
                feitas.append(f)
    if liso: p.marca(feitas, cam)
    return feitas


@forma
def chanfrado(p, x0, y0, z0, x1, y1, z1, cor, r=0.02, n=2, em='k', topo=None):
    w, h, d = x1 - x0, y1 - y0, z1 - z0
    r = min(r, w * 0.49, h * 0.49, d * 0.49)
    niveis = [(r * (1 - math.sin(math.pi / 2 * q / n)), r * (1 - math.cos(math.pi / 2 * q / n))) for q in range(n + 1)]
    niveis += [(e, h - t) for e, t in reversed(niveis)]
    linhas = [[((x0 + x1) / 2 + u, y0 + t, (z0 + z1) / 2 + v) for u, v in redondo(w - 2 * e, d - 2 * e, max(r - e, 0.0006) if e < r else 0.0006, 2 if n < 2 else 3)] for e, t in niveis]
    return p.aneis(linhas, (lambda i, q: topo if i >= n + 1 else cor) if topo else cor, liso=True, em=em)


@forma
def torneado(p, perfil, cor, lados=16, c=(0, 0, 0), eixo='y', em='k', tampas=(True, True)):
    return crua.torno(p, perfil, cor, lados, c, eixo, tampas, em)


@forma
def tubo(p, pts, r, cor, lados=10, curva=0.0, em='k', tampas=(True, True), fechado=False, achata=1.0):
    return crua.cano(p, pts, r, cor, lados, curva, tampas, em, True, fechado, achata)


def dupla(cam, pol, cor):
    for q in (pol, [pol[0], *pol[:0:-1]]): cam.face(q, cor)


def suaviza(pts, vezes=1):
    pts = [Vector(q) for q in pts]
    for _ in range(vezes): pts = [pts[0]] + [q for a, c in zip(pts, pts[1:]) for q in (a.lerp(c, 0.25), a.lerp(c, 0.75))][1:-1] + [pts[-1]]
    return pts


def quadros(centros):
    saida, antes = [], Vector((1, 0, 0))
    for i in range(len(centros)):
        eixo = (centros[min(i + 1, len(centros) - 1)] - centros[max(i - 1, 0)]).normalized()
        lado = Vector((0, 1, 0)).cross(eixo)
        lado = lado.normalized() if lado.length > 0.12 else (antes - eixo * antes.dot(eixo)).normalized()
        if i and lado.dot(antes) < 0: lado = -lado
        saida.append((eixo, lado, eixo.cross(lado).normalized()))
        antes = lado
    return saida


def seccoes(chaves, n=3):
    linhas = [[*Vector(c[0]), c[1], c[2], c[3] if len(c) > 3 else c[2]] for c in chaves]
    saida = []
    for i in range(len(linhas) - 1):
        a, b_, c, d = linhas[max(0, i - 1)], linhas[i], linhas[i + 1], linhas[min(len(linhas) - 1, i + 2)]
        for q in range(n):
            t = q / n
            v = [0.5 * (2 * y + (z - x) * t + (2 * x - 5 * y + 4 * z - w) * t * t + (3 * y - x - 3 * z + w) * t ** 3) for x, y, z, w in zip(a, b_, c, d)]
            saida.append((Vector(v[:3]), *(max(0.002, k) for k in v[3:])))
    u = linhas[-1]
    return saida + [(Vector(u[:3]), *u[3:])]


@forma
def pele(p, secoes, cor, lados=14, em='k', liso=True, tampas=(True, True), quina=2.0):
    centros, linhas = [Vector(s[0]) for s in secoes], []
    for (_, lado, alto), c, s in zip(quadros(centros), centros, secoes):
        meia, cima, baixo, anel = s[1], s[2], s[3] if len(s) > 3 else s[2], []
        for q in range(lados):
            a = math.tau * (q + 0.5) / lados
            u, v = math.cos(a), math.sin(a)
            u, v = math.copysign(abs(u) ** (2 / quina), u), math.copysign(abs(v) ** (2 / quina), v)
            anel.append(c + lado * u * meia + alto * v * (cima if v > 0 else baixo))
        linhas.append(anel)
    return p.aneis(linhas, cor, tampas, liso, em)


def naPele(secoes, t, ang):
    k = max(0.0, min(len(secoes) - 1.001, t * (len(secoes) - 1)))
    i, f = int(k), k % 1
    q = quadros([Vector(s[0]) for s in secoes])
    a, c = secoes[i], secoes[i + 1]
    eixo, lado, alto = ((q[i][j].lerp(q[i + 1][j], f)).normalized() for j in range(3))
    meia, cima, baixo = (a[j] + (c[j] - a[j]) * f for j in (1, 2, 3)) if len(a) > 3 else (a[1] + (c[1] - a[1]) * f, a[2] + (c[2] - a[2]) * f, a[2] + (c[2] - a[2]) * f)
    u, v = math.cos(math.radians(ang)), math.sin(math.radians(ang))
    alt = cima if v > 0 else baixo
    ponto = Vector(a[0]).lerp(Vector(c[0]), f) + lado * u * meia + alto * v * alt
    return ponto, (lado * u / max(meia, 1e-4) + alto * v / max(alt, 1e-4)).normalized(), eixo


@forma
def escama(p, c, n, d, comp, larg, cor, levanta=0.12, redonda=False, ponta=None, em='k', gomo=0.12):
    c, n, d = Vector(c), Vector(n).normalized(), Vector(d)
    d = (d - n * d.dot(n)).normalized()
    l, linhas = n.cross(d).normalized(), []
    passos = ((0.0, 0.62), (0.45, 1.0), (0.8, 0.78), (1.0, 0)) if redonda else ((0.0, 0.6), (0.5, 1.0), (1.0, 0))
    for t, w in passos:
        m = c + d * comp * t + n * comp * (levanta * t - 0.02)
        linhas.append([m] if w == 0 else [m - l * larg / 2 * w, m + n * larg * gomo * w, m + l * larg / 2 * w])
    f = len(linhas) - 2
    return lamina(p, linhas, (lambda i, j: ponta if i >= f else cor) if ponta else cor, em)


@forma
def plumagem(p, secoes, t0, t1, filas, n, a0, a1, comp, larg, cores, levanta=0.12, redonda=False, frente=False, ponta=None, em='k'):
    for f in range(filas):
        t = t0 + (t1 - t0) * (f / max(1, filas - 1))
        m, k = (n if isinstance(n, int) else round(n[0] + (n[1] - n[0]) * f / max(1, filas - 1))), f / max(1, filas - 1)
        c_, w_ = (v if not isinstance(v, tuple) else v[0] + (v[1] - v[0]) * k for v in (comp, larg))
        for q in range(m):
            volta_ = abs(a1 - a0) >= 359
            a = a0 + (a1 - a0) * ((q + (0.5 if f % 2 else 0)) / m if volta_ else (q + (0.75 if f % 2 else 0.25)) / m)
            c, nor, eixo = naPele(secoes, t, a)
            cor = cores(f, q) if callable(cores) else cores[(f + q % 2) % len(cores)]
            escama(p, c, nor, eixo if frente else -eixo, c_, w_, cor, levanta, redonda, ponta, em)


@forma
def plumaLonga(p, base, yaw, sobe, arco, comp, larg, cor, cor2=None, n=7, em='k', talo=None, ponta=0.0):
    d, l = rumo(yaw)
    c, linhas, passo = Vector(base), [], comp / n
    for i in range(n + 1):
        t = i / n
        a = math.radians(sobe - arco * t ** 1.25)
        eixo = d * math.cos(a) + Vector((0, math.sin(a), 0))
        lado = eixo.cross(l).normalized()
        w = larg / 2 * (0.35 + 0.75 * math.sin(math.pi * min(1, 0.08 + 0.8 * t)))
        linhas.append([c.copy()] if i == n else [c - lado * w, c + l * larg * 0.1, c + lado * w])
        c = c + eixo * passo
    lamina(p, linhas, (lambda i, j: cor2 if j or i >= n - 2 else cor) if cor2 else cor, em)
    if talo: crua.cano(p, [q[1] + l * larg * 0.03 for q in linhas[:-1]], [larg * 0.07 * (1 - 0.7 * i / n) for i in range(n)], talo, 4, em=em)


@forma
def olho(p, c, r, lado, iris='BruteLight', em='k', aro=None):
    c, s = Vector(c), 1 if lado > 0 else -1
    if aro: crua.torno(p, [(r * 1.5, -s * r * 0.4), (r * 1.45, s * r * 0.12), (r * 1.0, s * r * 0.25)], aro, 12, tuple(c), 'x', em=em)
    crua.torno(p, [(r, -s * r * 0.4), (r, s * r * 0.25), (r * 0.8, s * r * 0.5)], iris, 12, tuple(c), 'x', em=em)
    crua.torno(p, [(r * 0.6, s * r * 0.4), (r * 0.52, s * r * 0.62), (r * 0.2, s * r * 0.72)], 'EyeBlack', 10, tuple(c), 'x', em=em)
    crua.torno(p, [(r * 0.16, s * r * 0.6), (r * 0.1, s * r * 0.76)], 'White', 6, (c.x, c.y + r * 0.25, c.z + r * 0.2), 'x', em=em)


@forma
def pano(p, ponto, nu, nv, cor, em='k', esp=0.008, avesso=None):
    return p.folha([[ponto(u / nu, v / nv) for u in range(nu + 1)] for v in range(nv + 1)], cor, esp, True, em, avesso)


@forma
def corda(p, a, c, r=0.012, cor='Rope', cai=0.0, n=None, em='k', torcida=True, lados=6):
    a, c = Vector(a), Vector(c)
    n = n or max(2, min(24, int((c - a).length / (r * 14)) + 2))
    pts = [a.lerp(c, i / n) - Vector((0, cai * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
    raios = [r * (1.0 if not torcida else 1.12 if i % 2 else 0.9) for i in range(n + 1)]
    return crua.cano(p, pts, raios, cor, lados, em=em)


@forma
def rebite(p, c, r=0.012, cor='SteelGrayLight', eixo='z', sai=0.6, em='d'):
    return crua.torno(p, [(r, 0), (r * 0.92, r * sai * 0.5), (r * 0.5, r * sai)], cor, 8, c, eixo, (False, True), em)


def largura(t, gordo=0.75): return max(0.0, math.sin(math.pi * min(1.0, t ** gordo))) ** 0.8


@forma
def folhaViva(p, base, giro, comp, larg, cor, cor2=None, sobe=0.9, cai=0.9, n=4, vinco=0.35, em='k', gordo=0.75, cabo=0.12, torce=0.0, avesso=None):
    base, (d, l) = Vector(base), rumo(giro)
    linhas = []
    for i in range(n + 1):
        t = i / n
        c = base + d * comp * t * (1 - 0.12 * t) + Vector((0, comp * (sobe * t - cai * t * t), 0))
        if i == n:
            linhas.append([c])
            break
        w = larg / 2 * max(cabo, largura(t, gordo))
        lado = l * math.cos(torce * t) + Vector((0, math.sin(torce * t), 0))
        linhas.append([c - lado * w + Vector((0, w * vinco, 0)), c, c + lado * w + Vector((0, w * vinco, 0))])
    return lamina(p, linhas, (lambda i, j: cor2 if j else cor) if cor2 else cor, em, avesso)


@forma
def petala(p, giro, perfil, cor, em='k', vinco=0.25, avesso=None, ponta=None, rasa=False):
    d, l = rumo(giro)
    linhas = []
    for r, y, w in perfil:
        c = d * r + Vector((0, y, 0))
        linhas.append([c] if w <= 0 else [c - l * w, c + l * w] if rasa else [c - l * w + Vector((0, w * vinco, 0)), c, c + l * w + Vector((0, w * vinco, 0))])
    n = len(perfil) - 2
    return lamina(p, linhas, (lambda i, j: ponta if i == n else cor) if ponta else cor, em, avesso)


@forma
def pena(p, base, ponta, larg, cor, em='k', lado=None, curva=0.0, n=3, cor2=None, esp=0.5):
    a, c = Vector(base), Vector(ponta)
    eixo = c - a
    lado = Vector(lado).normalized() if lado is not None else eixo.cross(Vector((0, 1, 0))).normalized()
    fora = eixo.cross(lado).normalized()
    linhas = []
    for i in range(n + 1):
        t = i / n
        m = a.lerp(c, t) + fora * curva * math.sin(math.pi * t)
        w = larg / 2 * (0.45 + 0.75 * math.sin(math.pi * min(1, 0.1 + t * 0.75)))
        linhas.append([m] if i == n else [m - lado * w, m + fora * w * esp, m + lado * w])
    return lamina(p, linhas, (lambda i, j: cor2 if i == n - 1 else cor) if cor2 else cor, em)


@forma
def leque(p, c, giro, n, abre, comp, larg, cor, em='k', sobe=0.6, cai=0.6, **op):
    for q in range(n): folhaViva(p, c, giro + (q / max(1, n - 1) - 0.5) * abre, comp, larg, cor if isinstance(cor, str) else cor[q % len(cor)], sobe=sobe, cai=cai, em=em, **op)


@forma
def folhudo(p, x, y, z, r, h, n, cores, rng, em='k', larg=0.32, linhas=3, sobe=None, cai=None):
    for q in range(n):
        t = (q + 0.5) / n
        folhaViva(p, (x, y, z), q * 137.5 + rng.uniform(-12, 12), r * rng.uniform(0.8, 1.05), r * larg, cores[q % len(cores)], sobe=(h / r) * (2.1 - 1.2 * t) if sobe is None else sobe, cai=(h / r) * (1.5 - 0.2 * t) if cai is None else cai, n=linhas, em=em)


@forma
def capimLongo(p, x, y, z, r, h, n, cores, rng, em='k', larg=0.035):
    for q in range(n): folhaViva(p, (x + rng.uniform(-0.03, 0.03), y, z + rng.uniform(-0.03, 0.03)), q * 137.5, r * rng.uniform(0.6, 1.0), larg, cores[q % len(cores)], sobe=h / r * 2.2, cai=h / r * 1.5, n=2, em=em, cabo=0.8, vinco=0.6)


def caule(p, a, c, r, cor, em, bojo=0.0, lados=4):
    a, c = Vector(a), Vector(c)
    m = a.lerp(c, 0.55) + Vector((0, (c - a).length * 0.12, 0)) * (1 if bojo == 0 else bojo)
    crua.cano(p, [a, m, c], [r, r * 0.85, r * 0.7], cor, lados, em=em, tampas=(False, False))
    return c - m


@contextmanager
def cabeca(p, c, d, extra=0.0):
    d = Vector(d).normalized()
    yaw, pitch = math.degrees(math.atan2(d.x, d.z)), math.degrees(math.acos(max(-1, min(1, d.y))))
    with p.frame(c[0], c[1], c[2], yaw, pitch + extra): yield


tonsFlor = {
    'margarida': (('White', 'Gold'), ('BlossomPink', 'BlossomYellow'), ('BlossomYellow', 'BarkLight')),
    'hibisco': (('Red', 'Gold'), ('BlossomPink', 'BlossomYellow'), ('BruteLight', 'Red'), ('EyeWhite', 'Berry')),
    'lavanda': (('FleaLight', 'FleaDark'), ('FleaDark', 'LichPurple')),
    'tulipa': (('Red', 'Berry'), ('BlossomYellow', 'BlossomYellowDark'), ('BlossomPink', 'BlossomPinkDark'), ('White', 'PlasterPink')),
    'heliconia': (('Red', 'BlossomYellow'), ('BruteLight', 'Gold')),
    'geranio': (('Red', 'Berry'), ('BlossomPink', 'BlossomPinkDark'), ('White', 'PlasterPink')),
    'girassol': (('Gold', 'BarkDark'),),
    'bromelia': (('Red', 'BlossomYellow'), ('BlossomPink', 'FleaLight')),
    'rosa': (('Red', 'Berry'), ('BlossomPink', 'BlossomPinkDark'), ('BlossomYellow', 'BlossomYellowDark')),
    'agapanto': (('SlimeLight', 'SlimeDark'), ('White', 'SnowShadow'))}
verdes = ('LeafMid', 'JungleGrass', 'BushGreen')


def margarida(p, rng, s, cor, em, n=3):
    folhudo(p, 0, 0, 0, 0.15 * s, 0.07 * s, 5, verdes, rng, em, 0.36, 2)
    for q in range(n):
        a = q * 2.4 + rng.uniform(-0.4, 0.4)
        r, h = (0.02 + 0.045 * q) * s, rng.uniform(0.26, 0.4) * s
        c = Vector((math.cos(a) * r * 1.6, h, math.sin(a) * r * 1.6))
        d = caule(p, (math.cos(a) * 0.01, 0, math.sin(a) * 0.01), c, 0.007 * s, 'LeafMid', em)
        with cabeca(p, c, d + Vector((math.cos(a), 0.2, math.sin(a))) * 0.05 * s):
            m, w = 10, 0.018 * s
            for k in range(m): petala(p, 360 * k / m, [(0.008 * s, 0.002 * s, 0), (0.05 * s, 0.012 * s, w), (0.074 * s, 0.003 * s, 0)], cor[0], em)
            crua.torno(p, [(0.012 * s, -0.012 * s), (0.026 * s, 0.004 * s), (0.02 * s, 0.018 * s), (0.006 * s, 0.024 * s)], lambda i, _: 'LeafMid' if i == 0 else cor[1], 7, em=em)


def florHibisco(p, s, cor, em):
    for k in range(5):
        d, l = rumo(72 * k)
        linhas = [[d * 0.012 * s], [d * 0.05 * s - l * 0.034 * s + Vector((0, 0.028 * s, 0)), d * 0.05 * s + Vector((0, 0.02 * s, 0)), d * 0.05 * s + l * 0.034 * s + Vector((0, 0.03 * s, 0))], [d * 0.094 * s - l * 0.036 * s + Vector((0, 0.03 * s, 0)), d * 0.108 * s + Vector((0, 0.022 * s, 0)), d * 0.09 * s + l * 0.042 * s + Vector((0, 0.04 * s, 0))]]
        lamina(p, linhas, lambda i, j: 'Berry' if i == 0 and cor[0] != 'Red' else 'Blood' if i == 0 else cor[0], em)
    crua.cano(p, [(0, 0, 0), (0.004 * s, 0.05 * s, 0), (0.016 * s, 0.1 * s, 0)], [0.007 * s, 0.006 * s, 0.009 * s], cor[1], 5, em=em)
    crua.torno(p, [(0.006 * s, -0.03 * s), (0.018 * s, -0.006 * s), (0.02 * s, 0.012 * s)], 'JungleGrass', 5, em=em)


def hibisco(p, rng, s, cor, em, n=4):
    moita(p, 0, 0, 0, 0.24 * s, 0.4 * s, ('JungleGrass', 'LeafDark', 'JungleGrassDark'), rng, em, 34)
    for q in range(n):
        a, e = q * 2.4 + rng.uniform(-0.3, 0.3), rng.uniform(0.35, 1.2)
        d = Vector((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)))
        c = Vector((d.x * 0.23, 0.22 + d.y * 0.2, d.z * 0.23)) * s
        with cabeca(p, c, d): florHibisco(p, s * 0.95, cor, em)


def lavanda(p, rng, s, cor, em, n=8):
    capimLongo(p, 0, 0, 0, 0.16 * s, 0.16 * s, 9, ('FrozenGrass', 'Cactus', 'TundraMoss'), rng, em, 0.022 * s)
    for q in range(n):
        a, r = q * 2.4, 0.035 * math.sqrt(q) * s
        h = rng.uniform(0.34, 0.46) * s
        b0, t = Vector((math.cos(a) * r * 0.4, 0, math.sin(a) * r * 0.4)), Vector((math.cos(a) * r * 1.7, h, math.sin(a) * r * 1.7))
        crua.cano(p, [b0, b0.lerp(t, 0.55)], 0.005 * s, 'Cactus', 3, em=em, tampas=(False, False))
        e = [b0.lerp(t, 0.52 + 0.48 * k / 6) for k in range(7)]
        crua.cano(p, e, [0.008 * s, 0.021 * s, 0.012 * s, 0.02 * s, 0.011 * s, 0.015 * s, 0.003 * s], cor[q % 2], 5, em=em, liso=False)


def tulipa(p, rng, s, cor, em, n=3):
    for q in range(4): folhaViva(p, (0, 0, 0), q * 100 + rng.uniform(-15, 15), 0.2 * s, 0.06 * s, ('Cactus', 'LeafMid')[q % 2], sobe=1.9, cai=1.3, n=3, em=em, cabo=0.5, vinco=0.7)
    for q in range(n):
        a = q * 2.4 + rng.uniform(-0.3, 0.3)
        c = Vector((math.cos(a) * 0.06 * q * s, rng.uniform(0.3, 0.42) * s, math.sin(a) * 0.06 * q * s))
        d = caule(p, (0, 0, 0), c, 0.009 * s, 'Cactus', em, 0.4)
        with cabeca(p, c, Vector((d.x * 0.6, d.y, d.z * 0.6))):
            for k in range(6):
                f = 1.0 if k % 2 else 0.86
                petala(p, 60 * k, [(0.004 * s, 0, 0.012 * s), (0.036 * f * s, 0.03 * s, 0.028 * s), (0.032 * f * s, 0.066 * s, 0.021 * s), (0.026 * f * s, 0.096 * s, 0)], cor[k % 2], em, vinco=-0.3)


def heliconia(p, rng, s, cor, em, n=2):
    for q in range(6):
        a = q * 2.4 + rng.uniform(-0.3, 0.3)
        h, g = rng.uniform(0.32, 0.6) * s, 90 - math.degrees(a)
        c = Vector((math.cos(a) * 0.08 * s, h, math.sin(a) * 0.08 * s))
        crua.cano(p, [(math.cos(a) * 0.03 * s, 0, math.sin(a) * 0.03 * s), c], [0.016 * s, 0.009 * s], 'CropGreen', 5, em=em, tampas=(False, False))
        folhaViva(p, c, g, 0.6 * s, 0.17 * s, ('JungleLeafLight', 'JungleGrass', 'LeafMid')[q % 3], ('LeafLight', 'LeafMid', 'BushGreen')[q % 3], sobe=1.5, cai=1.35, n=5, em=em, gordo=0.85)
    for q in range(n):
        a, h = q * 3.1 + 0.6, (1.05 - 0.16 * q) * s
        ex, lado = Vector((math.cos(a), 0, math.sin(a))), Vector((-math.sin(a), 0, math.cos(a)))
        pt = lambda t: ex * 0.1 * s * t + Vector((0, h * t, 0)) + lado * (0.012 * s * (1 if int(t * 12) % 2 else -1) if t > 0.5 else 0)
        crua.cano(p, [pt(t) for t in (0, 0.3, 0.55, 0.64, 0.73, 0.82, 0.91, 1.0)], [0.013 * s, 0.012 * s] + [0.012 * s] * 4 + [0.009 * s, 0.005 * s], lambda i, _: 'CropGreen' if i < 2 else cor[0], 5, em=em)
        for k in range(6):
            t, w = 0.54 + 0.085 * k, (0.17 - 0.018 * k) * s
            c, sinal = pt(t), 1 if k % 2 else -1
            v = lado * sinal
            linhas = [[c + ex * e * 0.022 * s * f + v * u + Vector((0, y - abs(e) * 0.0, 0)) for e in (-1, 0, 1)] if f else [c + v * u + Vector((0, y, 0))] for u, y, f in ((0, 0, 1), (w * 0.4, 0.012 * s, 1), (w * 0.8, 0.05 * s, 0.7), (w * 1.08, 0.095 * s, 0))]
            for l in linhas[:-1]: l[1] = l[1] - Vector((0, 0.028 * s, 0))
            lamina(p, linhas, lambda i, j: cor[1] if i == 2 else cor[0], em)


def geranio(p, rng, s, cor, em, n=4):
    for q in range(5 + n): folhaRedonda(p, q * 137.5, rng.uniform(0.07, 0.17) * s, rng.uniform(0.09, 0.2) * s, 0.055 * s, verdes[q % 3], em)
    for q in range(n):
        a = q * 2.4 + 0.5
        c = Vector((math.cos(a) * 0.05 * q * s, rng.uniform(0.25, 0.34) * s, math.sin(a) * 0.05 * q * s))
        d = caule(p, (0, 0.02 * s, 0), c, 0.006 * s, 'LeafMid', em)
        with cabeca(p, c, d):
            for k in range(7):
                b, e = k * 2.4, 1.45 - 0.2 * k
                v = Vector((math.cos(b) * math.cos(e), math.sin(e), math.sin(b) * math.cos(e)))
                with cabeca(p, v * 0.034 * s, v):
                    for j in range(5): petala(p, 72 * j, [(0.0, -0.006 * s, 0), (0.019 * s, 0.004 * s, 0.014 * s), (0.029 * s, 0.002 * s, 0)], cor[(k + 1) % 2 if k % 3 == 0 else 0], em, rasa=True)


def folhaRedonda(p, giro, r, y, raio, cor, em):
    d, l = rumo(giro)
    c = d * r + Vector((0, y, 0))
    crua.cano(p, [d * 0.01, d * r * 0.8 + Vector((0, y * 0.8, 0)), c], 0.0045, 'LeafMid', 3, em=em, tampas=(False, False))
    borda = [(-0.35, 0.55), (0.35, 0.95), (0.95, 0.62), (1.12, 0.0)]
    pt = lambda u, v: c + d * u * raio + l * v * raio + Vector((0, raio * (0.28 * abs(v) - 0.25 * u), 0))
    lamina(p, [[pt(u, -v), pt(u * 0.75, 0), pt(u, v)] if v else [pt(u, 0)] for u, v in borda], cor, em)


def girassol(p, rng, s, cor, em, n=1):
    h = rng.uniform(1.15, 1.5) * s
    a = rng.uniform(0, 6.28)
    d, _ = rumo(math.degrees(a))
    c = d * 0.1 * s + Vector((0, h, 0))
    crua.cano(p, [(0, 0, 0), d * 0.01 * s + Vector((0, h * 0.5, 0)), d * 0.03 * s + Vector((0, h * 0.93, 0)), c], [0.017 * s, 0.015 * s, 0.012 * s, 0.012 * s], 'LeafMid', 6, em=em)
    for q in range(6): folhaViva(p, d * 0.01 * s + Vector((0, h * (0.2 + 0.11 * q), 0)), q * 137.5, 0.3 * s * (1 - 0.06 * q), 0.17 * s, verdes[q % 3], sobe=0.5, cai=0.8, n=4, em=em, gordo=0.6)
    with cabeca(p, c, d + Vector((0, 0.35, 0))):
        for k in range(16): petala(p, 22.5 * k, [(0.075 * s, 0.004 * s, 0.014 * s), (0.125 * s, (0.02 if k % 2 else 0.006) * s, 0.024 * s), (0.18 * s, (0.012 if k % 2 else -0.006) * s, 0)], cor[0] if k % 2 else 'BlossomYellowDark', em)
        crua.torno(p, [(0.03 * s, -0.03 * s), (0.085 * s, -0.012 * s), (0.092 * s, 0.01 * s), (0.07 * s, 0.026 * s), (0.045 * s, 0.022 * s), (0.02 * s, 0.03 * s)], lambda i, _: 'LeafDark' if i == 0 else cor[1] if i < 3 else 'WoodDark', 12, em=em)


def bromelia(p, rng, s, cor, em, n=1):
    for q in range(14):
        t = q / 14
        folhaViva(p, (0, 0, 0), q * 137.5, (0.32 - 0.12 * t) * s, 0.06 * s, ('JungleGrass', 'LeafMid', 'BushGreen')[q % 3], sobe=0.9 + 1.5 * t, cai=1.0 + 0.4 * t, n=3, em=em, cabo=0.7, vinco=0.7)
    for q in range(12):
        t = q / 12
        folhaViva(p, (0, (0.06 + 0.14 * t) * s, 0), q * 137.5 + 40, (0.13 - 0.05 * t) * s, 0.045 * s, cor[0] if t < 0.75 else cor[1], sobe=1.3 + 1.6 * t, cai=0.9, n=2, em=em, cabo=0.7, vinco=0.6)
    crua.cano(p, [(0, 0, 0), (0, 0.24 * s, 0)], [0.022 * s, 0.014 * s], cor[0], 5, em=em)


def florRosa(p, s, cor, em):
    for volta_, (r, y, n, w) in enumerate(((0.014, 0.052, 3, 0.017), (0.027, 0.047, 4, 0.024), (0.044, 0.036, 5, 0.03))):
        for k in range(n): petala(p, 360 * k / n + volta_ * 40, [(0.004 * s, -0.004 * s, 0), (r * 0.9 * s, y * 0.5 * s, w * s), (r * (1.0 + 0.12 * volta_) * s, y * s, w * 0.75 * s), (r * (1.05 + 0.2 * volta_) * s, y * 1.08 * s, 0)], cor[(volta_ + k) % 2], em, rasa=True)
    crua.torno(p, [(0.005 * s, -0.022 * s), (0.014 * s, -0.006 * s), (0.01 * s, 0.01 * s)], 'JungleGrass', 5, em=em)


def rosa(p, rng, s, cor, em, n=3):
    moita(p, 0, 0, 0, 0.19 * s, 0.34 * s, ('LeafDark', 'BushGreen', 'JungleGrassDark'), rng, em, 34)
    for q in range(n):
        a = q * 2.4 + rng.uniform(-0.3, 0.3)
        c = Vector((math.cos(a) * 0.1 * s, rng.uniform(0.4, 0.5) * s, math.sin(a) * 0.1 * s))
        d = caule(p, (math.cos(a) * 0.04 * s, 0.15 * s, math.sin(a) * 0.04 * s), c, 0.007 * s, 'LeafDark', em)
        with cabeca(p, c, d): florRosa(p, 1.15 * s, cor, em)


def agapanto(p, rng, s, cor, em, n=2):
    capimLongo(p, 0, 0, 0, 0.26 * s, 0.17 * s, 10, ('JungleGrass', 'LeafMid', 'JungleGrassDark'), rng, em, 0.036 * s)
    for q in range(n):
        a = q * 3.0 + rng.uniform(-0.4, 0.4)
        c = Vector((math.cos(a) * 0.07 * s, rng.uniform(0.46, 0.6) * s, math.sin(a) * 0.07 * s))
        d = caule(p, (0, 0, 0), c, 0.008 * s, 'LeafMid', em, 0.4)
        with cabeca(p, c, d):
            for k in range(13):
                b, e = k * 2.39996, math.asin(1 - 1.25 * (k + 0.5) / 13)
                v = Vector((math.cos(b) * math.cos(e), math.sin(e), math.sin(b) * math.cos(e)))
                crua.cano(p, [(0, 0, 0), v * 0.055 * s], 0.0035 * s, 'LeafMid', 3, em=em, tampas=(False, False))
                with cabeca(p, v * 0.05 * s, v):
                    for j in range(4): petala(p, 90 * j, [(0.0, 0, 0), (0.016 * s, 0.022 * s, 0.011 * s), (0.029 * s, 0.032 * s, 0)], cor[(k + j) % 2], em, rasa=True)


especies = dict(margarida=margarida, hibisco=hibisco, lavanda=lavanda, tulipa=tulipa, heliconia=heliconia, geranio=geranio, girassol=girassol, bromelia=bromelia, rosa=rosa, agapanto=agapanto)


@forma
def florDe(p, x, y, z, especie='margarida', cor=0, s=1.0, semente=1, giro=0, em='d', n=None):
    rng = random.Random(semente * 101 + len(especie))
    tons = tonsFlor[especie][cor % len(tonsFlor[especie])] if isinstance(cor, int) else cor
    with p.frame(x, y, z, giro): especies[especie](p, rng, s, tons, em, **({'n': n} if n else {}))


@forma
def flores(p, pontos, especie='margarida', cores=None, s=1.0, semente=1, em='d', n=None):
    rng = random.Random(semente)
    for q, c in enumerate(pontos):
        x, y, z = c if len(c) == 3 else (c[0], 0.0, c[1])
        qual = especie if isinstance(especie, str) else especie[q % len(especie)]
        cor = (cores[q % len(cores)] if cores else rng.randrange(8))
        florDe(p, x, y - 0.01, z, qual, cor, s * rng.uniform(0.88, 1.14), semente * 37 + q, rng.uniform(0, 360), em, n)


@forma
def forracao(p, x, y, z, r=0.22, cores=verdes, flor=None, semente=1, em='d', n=9):
    rng = random.Random(semente)
    for q in range(n):
        t = (q + 0.5) / n
        a, d = q * 2.4, r * 0.75 * math.sqrt(t)
        folhaViva(p, (x + math.cos(a) * d * 0.55, y, z + math.sin(a) * d * 0.55), 90 - math.degrees(a) + rng.uniform(-25, 25), r * 0.55, r * 0.34, cores[q % len(cores)], sobe=1.0 + 0.7 * (1 - t), cai=0.9, n=2, em=em, gordo=0.6)
    if not flor: return
    for q in range(max(2, n // 3)):
        a, d = q * 2.4 + 1, r * 0.5 * math.sqrt((q + 0.5) / 3)
        c = Vector((x + math.cos(a) * d, y + r * 0.44 + rng.uniform(0, 0.03), z + math.sin(a) * d))
        crua.cano(p, [(x + math.cos(a) * d * 0.7, y, z + math.sin(a) * d * 0.7), c], 0.005, 'LeafMid', 3, em=em, tampas=(False, False))
        with cabeca(p, c, (math.cos(a) * 0.4, 1, math.sin(a) * 0.4)):
            for k in range(5): petala(p, 72 * k, [(0.0, 0.0, 0.008), (0.026, 0.01, 0.016), (0.044, 0.004, 0)], flor, em)
            crua.torno(p, [(0.011, 0.002), (0.006, 0.014)], 'Gold' if flor != 'BlossomYellow' else 'BruteLight', 5, em=em, tampas=(False, True))


def moita(p, x, y, z, r, h, cores, rng, em='k', folhas=40, nucleo=True, comp=None):
    c, raio_ = Vector((x, y + h * 0.5, z)), Vector((r, h * 0.52, r))
    comp = comp or max(0.08, min(0.17, r * 0.58))
    if nucleo: p.bola(tuple(c - Vector((0, h * 0.02, 0))), (r * 0.7, h * 0.42, r * 0.7), lambda d: cores[-1], 1 if r > 0.3 else 0, em=em, liso=False, treme=0.09, seed=rng.randrange(999), chao=-h * 0.46)
    for q in range(folhas):
        a, sobe = q * 2.39996, 1 - 1.55 * (q + 0.5) / folhas
        e = math.asin(max(-0.98, sobe))
        d = Vector((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)))
        m = c + Vector((d.x * raio_.x, d.y * raio_.y, d.z * raio_.z)) * (0.66 if q % 2 else 0.8)
        if m.y < y + 0.02: m.y = y + 0.02
        n = (d + Vector((0, 0.35, 0)) + Vector((rng.uniform(-0.35, 0.35), rng.uniform(-0.3, 0.3), rng.uniform(-0.35, 0.35)))).normalized()
        l = n.cross(Vector((0, 1, 0)))
        l = l.normalized() if l.length > 0.05 else Vector((1, 0, 0))
        fora = l.cross(n).normalized()
        if fora.y < 0: fora = -fora
        k = comp * rng.uniform(0.85, 1.2)
        meio = m + n * k * 0.5
        lamina(p, [[m], [meio - l * k * 0.33 + fora * k * 0.08, meio + fora * k * 0.0, meio + l * k * 0.33 + fora * k * 0.08], [m + n * k - fora * k * 0.18]], cores[(q + (0 if d.y > 0.1 else 1)) % len(cores)], em)


@forma
def arbusto(p, x, y, z, r=0.5, h=0.7, cores=('LeafMid', 'JungleGrass', 'LeafDark'), flor=None, especie='hibisco', semente=1, em='k', n=None):
    rng = random.Random(semente * 13 + 5)
    partes = [(0, 0, 1.0, 1.0)] if r < 0.32 else [(0, 0, 0.74, 1.0)] + [(math.cos(q * math.tau / 4 + semente) * 0.4, math.sin(q * math.tau / 4 + semente) * 0.4, rng.uniform(0.5, 0.6), rng.uniform(0.66, 0.84)) for q in range(4)]
    folhas = n or int(46 + 60 * r)
    for u, v, k, a in partes: moita(p, x + u * r, y, z + v * r, r * k, h * a, cores, rng, em, max(14, int(folhas * k * 0.8)), comp=max(0.09, min(0.17, r * 0.3)))
    if not flor: return
    for q in range(int(7 + 9 * r)):
        a, e = q * 2.39996 + semente, math.asin(0.95 - 0.8 * (q + 0.5) / (7 + 9 * r))
        d = Vector((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)))
        c = Vector((x + d.x * r * 0.86, y + h * (0.46 + 0.52 * d.y), z + d.z * r * 0.86))
        with cabeca(p, c, d):
            if especie == 'rosa': florRosa(p, 1.3, flor if isinstance(flor, tuple) else (flor, flor), 'd')
            else: florHibisco(p, 0.95, flor if isinstance(flor, tuple) else (flor, 'Gold'), 'd')


@forma
def cerca_viva(p, pts, h=0.9, w=0.5, cores=('LeafMid', 'BushGreen', 'LeafDark'), flor=None, semente=1, y=0.0, folhas=60):
    rng = random.Random(semente)
    pts = [Vector((q[0], 0, q[1])) for q in pts]
    linha, corre = [pts[0]], 0.0
    for a, c in zip(pts, pts[1:]):
        n = max(1, round((c - a).length / 0.55))
        linha += [a.lerp(c, (i + 1) / n) for i in range(n)]
    corte = ((-1, 0.0), (-1.04, 0.35), (-1, 0.82), (-0.8, 0.98), (0, 1.03), (0.8, 0.98), (1, 0.82), (1.04, 0.35), (1, 0.0))
    aneis_ = []
    for i, c in enumerate(linha):
        d = (linha[min(i + 1, len(linha) - 1)] - linha[max(i - 1, 0)]).normalized()
        l = Vector((d.z, 0, -d.x))
        f = 0.86 if i in (0, len(linha) - 1) else 1.0
        aneis_.append([c + l * u * w / 2 * f * (1 + 0.3 * ruido(i * 1.7 + semente, k * 0.9)) + Vector((0, y + h * v * (0.97 if f < 1 else 1.0) + (0.16 * h * ruido(i * 1.3, k * 1.1 + semente) if v > 0.5 else 0), 0)) for k, (u, v) in enumerate(corte)])
    p.aneis(aneis_, lambda i, k: cores[2], liso=False)
    for i, (a, c) in enumerate(zip(linha, linha[1:])):
        d = (c - a).normalized()
        l = Vector((d.z, 0, -d.x))
        for q in range(folhas):
            t, k = rng.random(), rng.uniform(0.06, 2.94)
            lado = -1 if k < 1 else 1 if k > 2 else 0
            fora = l * lado if lado else Vector((0, 1, 0))
            u = (k - 1.5) * 1.7 if not lado else lado
            v = 1.0 if not lado else (k % 1 if k < 1 else 3 - k) * 0.9 + 0.05
            m = a.lerp(c, t) + l * u * w / 2 * 0.95 + Vector((0, y + h * v * 0.985, 0))
            n = (fora * (0.42 if lado else 0.4) + d * rng.uniform(-0.7, 0.7) + Vector((0, rng.uniform(-0.2, 0.9), 0)) * abs(lado) + l * rng.uniform(-0.7, 0.7) * (1 - abs(lado))).normalized()
            s = n.cross(fora + Vector((0.01, 0.02, 0.01)))
            s = s.normalized() if s.length > 0.05 else d
            comp = rng.uniform(0.15, 0.22)
            o = m - n * comp * 0.12 - fora * 0.03
            lamina(p, [[o], [o + n * comp * 0.55 - s * comp * 0.34, o + n * comp * 0.6 - fora * comp * 0.06, o + n * comp * 0.55 + s * comp * 0.34], [o + n * comp]], cores[0 if q % 5 < 3 else 1], 'd')
            if flor and q % 7 == 0:
                with cabeca(p, m + fora * 0.01, fora + Vector((0, 0.3, 0))): florHibisco(p, 0.8, (flor, 'Gold'), 'd')


@forma
def trepadeira(p, pts, fora=(0, 0, 1), larg=0.45, cores=('LeafMid', 'LeafDark', 'BushGreen'), flor='BlossomPink', semente=1, folhas=26, em='d'):
    rng = random.Random(semente * 7 + 1)
    pts, fora = [Vector(q) for q in pts], Vector(fora).normalized()
    total = sum((c - a).length for a, c in zip(pts, pts[1:]))

    def em_(s):
        for a, c in zip(pts, pts[1:]):
            m = (c - a).length
            if s <= m or c is pts[-1]: return a.lerp(c, min(1, s / max(m, 1e-6))), (c - a).normalized()
            s -= m
    ramos = []
    for r in range(3):
        fase, amp = rng.uniform(0, 6.28), larg * (0.12, 0.3, 0.34)[r]
        ramo, passos = [], max(3, int(total / 0.22))
        for i in range(passos + 1):
            c, d = em_(total * i / passos * (1.0, 0.9, 0.78)[r])
            ramo.append(c + d.cross(fora).normalized() * amp * math.sin(i * 0.9 + fase) * min(1, i / 2 + 0.15) + fora * (0.03 + 0.025 * math.sin(i * 1.7 + r)))
        crua.cano(p, ramo, [0.02 - 0.013 * i / passos for i in range(passos + 1)], 'BarkLight' if r == 0 else 'MossGreen', 4, em='k')
        ramos.append(ramo)
    quantas = int(folhas * total)
    for q in range(quantas):
        ramo = ramos[q % 3]
        t = rng.uniform(0, len(ramo) - 1.001)
        a, c = ramo[int(t)], ramo[int(t) + 1]
        o, lado = a.lerp(c, t % 1), (c - a).cross(fora).normalized() * rng.choice((-1, 1))
        n = (lado * rng.uniform(0.3, 1.0) + fora * rng.uniform(0.35, 0.8) + Vector((0, rng.uniform(-0.6, 0.35), 0))).normalized()
        s, k = n.cross(fora).normalized(), rng.uniform(0.1, 0.16)
        if flor and q % 4 == 0:
            with cabeca(p, o + n * k * 0.55, n):
                crua.cano(p, [(0, -k * 0.55, 0), (0, 0.01, 0)], 0.004, 'MossGreen', 3, em=em, tampas=(False, False))
                for j in range(4): petala(p, 90 * j, [(0, 0, 0.01), (0.032, 0.022, 0.024), (0.06, 0.03, 0)], flor if q % 8 else {'BlossomPink': 'BlossomPinkDark'}.get(flor, flor), em)
            continue
        lamina(p, [[o], [o + n * k * 0.4 - s * k * 0.4, o + n * k * 0.42 + fora * k * 0.06, o + n * k * 0.4 + s * k * 0.4], [o + n * k - fora * k * 0.1]], cores[q % len(cores)], em)


@forma
def cascata(p, x, y, z, yaw=0, w=1.6, h=2.0, cores=('LeafMid', 'LeafDark', 'BushGreen'), flor='BlossomPink', semente=1, em='d', cheia=1.0, folga=0.02):
    rng = random.Random(semente * 19 + 3)
    n = max(3, round(w / 0.24))
    escura = {'BlossomPink': 'BlossomPinkDark', 'BlossomYellow': 'BlossomYellowDark', 'Red': 'HullRed'}.get(flor, flor)
    with p.frame(x, y, z, yaw):
        crua.cano(p, [(-w / 2 + w * q / 8, 0.03 * math.sin(q * 1.7 + semente), folga + 0.03 + 0.015 * math.sin(q * 2.3)) for q in range(9)], [0.012, 0.02, 0.024, 0.026, 0.026, 0.026, 0.024, 0.02, 0.012], 'BarkLight', 5, em=em)
        for i in range(n):
            u0 = -w / 2 + w * (i + 0.5) / n
            comp = h * rng.uniform(0.45, 1.0) * (1 - 0.5 * (2 * u0 / w) ** 2)
            passos, fase = max(3, round(comp / 0.16)), rng.uniform(0, 6.28)
            pt = lambda t: Vector((u0 + 0.07 * math.sin(t * comp * 4 + fase), 0.03 - comp * t, folga + 0.035 + 0.07 * math.sin(math.pi * min(1, t * 1.6)) * (1 - 0.5 * t)))
            crua.cano(p, [pt(q / 5) for q in range(6)], [0.014, 0.012, 0.01, 0.008, 0.006, 0.003], 'MossGreen', 3, em=em, tampas=(False, False))
            for q in range(int(passos * 2.6 * cheia)):
                t = (q + rng.random()) / (passos * 2.6 * cheia)
                o, lado = pt(t), rng.choice((-1, 1))
                d = Vector((lado * rng.uniform(0.35, 1.0), rng.uniform(-0.9, 0.35), rng.uniform(0.25, 0.8))).normalized()
                l = d.cross(Vector((0, 0, 1))).normalized()
                k = rng.uniform(0.11, 0.17) * (1 - 0.25 * t)
                if flor and rng.random() < 0.34:
                    with cabeca(p, o + d * k * 0.6, d):
                        crua.cano(p, [(0, -k * 0.6, 0), (0, 0.01, 0)], 0.004, 'MossGreen', 3, em=em, tampas=(False, False))
                        for j in range(3): petala(p, 120 * j, [(0, 0, 0), (0.036, 0.03, 0.034), (0.07, 0.038, 0)], flor if q % 3 else escura, em)
                    continue
                lamina(p, [[o], [o + d * k * 0.42 - l * k * 0.36, o + d * k * 0.45 + Vector((0, 0, k * 0.09)), o + d * k * 0.42 + l * k * 0.36], [o + d * k - Vector((0, k * 0.12, 0))]], cores[q % len(cores)], em)


@forma
def touceira(p, x, y, z, r=0.42, h=0.5, cores=('LeafMid', 'BushGreen', 'LeafDark'), flor=None, semente=1, em='d', folhas=32):
    rng = random.Random(semente * 41 + 7)
    moita(p, x, y, z, r, h, cores, rng, em, folhas, comp=max(0.1, r * 0.4))
    if not flor: return
    for q in range(6):
        a, e = q * 2.39996 + semente, 0.35 + 0.17 * q
        d = Vector((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)))
        with cabeca(p, (x + d.x * r * 0.92, y + h * (0.5 + 0.5 * d.y), z + d.z * r * 0.92), d): florHibisco(p, 0.72, (flor, 'Gold' if flor != 'BlossomYellow' else 'BruteLight'), em)


@forma
def vasoBarro(p, x, y, z, r, h, cor='Clay', faixa=None, lados=18, prato_=True, terra=True, em='k'):
    faixa = faixa or cor
    if prato_: crua.torno(p, [(r * 0.8, y), (r * 0.98, y + 0.012), (r * 1.02, y + 0.035), (r * 0.94, y + 0.035), (r * 0.86, y + 0.016)], faixa, lados, (x, 0, z), em=em)
    y0 = y + (0.014 if prato_ else 0)
    perfil = [(r * 0.62, y0), (r * 0.68, y0 + 0.01), (r * 0.8, y + h * 0.42), (r * 0.9, y + h * 0.76), (r * 0.985, y + h * 0.79), (r * 1.0, y + h * 0.82), (r * 1.0, y + h * 0.96), (r * 0.97, y + h), (r * 0.87, y + h), (r * 0.84, y + h * 0.97), (r * 0.82, y + h * 0.88)]
    crua.torno(p, perfil, lambda i, _: faixa if 3 <= i <= 8 else cor, lados, (x, 0, z), em=em, tampas=(True, not terra))
    if terra: crua.torno(p, [(r * 0.835, y + h * 0.885), (r * 0.5, y + h * 0.92), (r * 0.12, y + h * 0.935)], 'Soil', lados, (x, 0, z), em=em, tampas=(False, True))
    return y + h * 0.92


@forma
def vasoPlanta(p, x, y, z, r=0.2, h=0.34, planta='samambaia', cor='Clay', faixa=None, semente=1, s=1.0, tom=0):
    rng = random.Random(semente * 31 + len(planta))
    t = vasoBarro(p, x, y, z, r, h, cor, faixa)
    if planta == 'samambaia':
        for q in range(15): fronde(p, (x, t - 0.02, z), q * 137.5, (0.52 - 0.012 * q) * s, 0.11 * s, ('FernGreen', 'LeafMid', 'JungleLeafLight')[q % 3], 1.0 + 0.1 * q, 1.35 + 0.03 * q, 7)
    elif planta == 'espada':
        for q in range(11):
            a, k = q * 2.4, 0.022 * math.sqrt(q)
            folhaViva(p, (x + math.cos(a) * k * 2, t - 0.02, z + math.sin(a) * k * 2), 90 - math.degrees(a), 0.12 * s, 0.075 * s, ('JungleGrassDark', 'JungleGrass')[q % 2], 'BlossomYellowDark' if q % 3 == 0 else 'Cactus', sobe=(5.4 - 0.25 * q), cai=0.4, n=4, cabo=0.75, vinco=0.5, torce=0.8)
    elif planta == 'costela': costelas(p, x, t, z, 9, 0.62 * s, rng)
    elif planta == 'palmeirinha':
        for q in range(9):
            g, c = q * 137.5, Vector((x, t, z))
            d, _ = rumo(g)
            m = c + d * 0.1 * s + Vector((0, (0.5 - 0.03 * q) * s, 0))
            crua.cano(p, [c - Vector((0, 0.03, 0)), c + d * 0.03 * s + Vector((0, 0.25 * s, 0)), m], [0.011, 0.009, 0.006], 'CropGreen', 5, tampas=(False, False))
            fronde(p, m, g, 0.5 * s, 0.17 * s, ('PalmLeaf', 'JungleLeafLight', 'LeafMid')[q % 3], 0.9, 1.15, 8)
    else: florDe(p, x, t - 0.02, z, planta, tom, s, semente, em='k')


def fronde(p, base, giro, comp, larg, cor, sobe, cai, n=8, em='k', cor2=None):
    base, (d, l) = Vector(base), rumo(giro)
    q = lambda t: base + d * comp * t * (1 - 0.1 * t) + Vector((0, comp * (sobe * t - cai * t * t), 0))
    crua.cano(p, [q(t) for t in (0, 0.33, 0.66, 1)], [0.006, 0.005, 0.004, 0.002], cor, 3, em=em, tampas=(False, False))
    for s in (-1, 1):
        linhas = []
        for i in range(n):
            t = 0.12 + 0.88 * i / n
            w = larg * math.sin(math.pi * min(1, 0.22 + 0.78 * t)) ** 0.8
            a, c, m = q(t), q(min(1, t + 0.8 / n)), q(min(1, t + 0.75 / n)) + l * s * w - Vector((0, w * 0.35, 0))
            linhas.append((a, c, m))
        cam = p.camada(em)
        for i, (a, c, m) in enumerate(linhas): dupla(cam, [a, c, m] if s > 0 else [a, m, c], cor2 if cor2 and i % 3 == 0 else cor)


def costelas(p, x, y, z, n, alto, rng, em='k', escuro=('JungleGrassDark', 'JungleGrass', 'LeafDark')):
    corte = ((0.0, 0.0), (-0.12, 0.34), (0.1, 0.6), (0.22, 0.26), (0.32, 0.62), (0.44, 0.24), (0.55, 0.55), (0.68, 0.2), (0.78, 0.38), (1.0, 0.0))
    for q in range(n):
        g, h = q * 137.5, alto * (1.0 - 0.6 * q / n)
        d, l = rumo(g)
        c = Vector((x, y, z)) + d * (0.08 + 0.2 * q / n) + Vector((0, h, 0))
        crua.cano(p, [(x, y - 0.03, z), Vector((x, y, z)) + d * 0.04 + Vector((0, h * 0.6, 0)), c], [0.011, 0.009, 0.007], 'CropGreen', 5, em=em, tampas=(False, False))
        t = 0.36 * min(1.0, alto / 0.55) * rng.uniform(0.85, 1.05) * (1 - 0.02 * q)
        pt = lambda u, v: c + d * u * t + l * v * t + Vector((0, t * (0.34 * u - 0.75 * max(0, u) ** 2 + 0.14 * abs(v)), 0))
        cam = p.camada(em)
        for s in (-1, 1):
            for (u0, v0), (u1, v1) in zip(corte, corte[1:]):
                a, b_, e, f = pt(max(0, u0), 0), pt(max(0, u1), 0), pt(u1, v1 * s), pt(u0, v0 * s)
                pol = list(dict.fromkeys(tuple(w) for w in ((a, b_, e, f) if s > 0 else (a, f, e, b_))))
                if len(pol) > 2: dupla(cam, pol, escuro[q % 3])


def palma(p, base, giro, comp, sobe, cai, cor, cor2, n=10, larg=0.6, em='k', dobra=0.5, talo='CropGreen', grosso=0.035):
    d, l = rumo(giro)
    base = Vector(base)
    q = lambda t: base + d * comp * t * (1 - 0.14 * t * t) + Vector((0, sobe * math.sin(min(1.0, t * 1.2) * math.pi * 0.6) - cai * t ** 2.3, 0))
    crua.cano(p, [q(i / 5) for i in range(6)], [grosso, grosso * 0.8, grosso * 0.6, grosso * 0.45, grosso * 0.3, grosso * 0.12], talo, 4, em=em, tampas=(False, False))
    cam = p.camada(em)
    passo = 0.84 / n
    for i in range(n):
        t = 0.15 + passo * i
        a, c = q(t), q(min(1.0, t + passo * 0.86))
        eixo = (c - a).normalized()
        w = larg * (math.sin(math.pi * min(0.95, 0.24 + 0.72 * t)) ** 0.65)
        for s in (-1, 1):
            f = l * s * 0.82 + eixo * 0.55
            m0 = a + f * w * 0.5 + Vector((0, w * (0.12 - 0.16 * dobra), 0))
            m1 = c + f * w * 0.46 + Vector((0, w * (0.05 - 0.16 * dobra), 0))
            fim = (a + c) / 2 + f * w * 1.02 - Vector((0, w * (0.12 + 0.62 * dobra), 0))
            tom = cor if (i + (s > 0)) % 3 else cor2
            for pol in ([a, c, m1, m0], [m0, m1, fim]): dupla(cam, pol if s > 0 else pol[::-1], tom)
    ponta = q(1.0)
    for s in (-1, 1): dupla(cam, [q(0.95) , ponta + (ponta - q(0.9)).normalized() * larg * 0.45, q(0.97) + l * s * larg * 0.12][:: s], cor)


def tronco(p, curva, h, r0, r1, n, tons, lados=9, pe=1.55, em='k'):
    linhas = []
    for q in range(n):
        for t, k in ((q / n, 1.1), ((q + 0.84) / n, 0.93)):
            c = curva(t)
            r = (r0 + (r1 - r0) * t) * k * (1 + (pe - 1) * max(0, 1 - t * 7) ** 2)
            linhas.append([(c.x + math.cos(math.tau * (s + 0.5) / lados) * r, c.y, c.z + math.sin(math.tau * (s + 0.5) / lados) * r) for s in range(lados)])
    c = curva(1.0)
    linhas.append([(c.x + math.cos(math.tau * (s + 0.5) / lados) * r1 * 1.15, c.y, c.z + math.sin(math.tau * (s + 0.5) / lados) * r1 * 1.15) for s in range(lados)])
    p.aneis(linhas, lambda i, s: tons[1] if i % 2 else tons[2 if i % 8 == 4 else 0], liso=False, em=em)


@forma
def coqueiroDe(p, alto=6.5, torto=1.0, giro=0.0, semente=1, folhas=12, comp=2.7, foliolos=9, cocos=6, seca=1, x=0.0, y=0.0, z=0.0, r=0.17, tons=('BarkGray', 'BarkDark', 'DeadWood'), verdesDaPalma=('PalmLeaf', 'JungleLeafLight', 'JungleGrass'), aneis_=11, lados=9):
    rng = random.Random(semente * 17 + 3)
    a = math.radians(giro)
    curva = lambda t: Vector((x + math.sin(a) * torto * t ** 1.8, y - 0.12 + (alto + 0.12) * t, z + math.cos(a) * torto * t ** 1.8))
    tronco(p, curva, alto, r, r * 0.68, aneis_, tons, lados)
    topo = curva(1.0)
    crua.torno(p, [(r * 0.75, -0.16), (r * 1.15, 0.02), (r * 0.9, 0.2), (r * 0.3, 0.42)], 'CropGreen', 7, tuple(topo))
    for q in range(folhas):
        camada_ = q % 3
        g = 360 * q / folhas + rng.uniform(-9, 9)
        palma(p, topo + Vector((0, 0.05 + 0.07 * camada_, 0)), g, comp * rng.uniform(0.92, 1.08) * (1.0, 1.02, 0.88)[camada_], (0.35, 0.95, 1.55)[camada_] * comp / 2.7, (1.9, 1.75, 1.35)[camada_] * comp / 2.7, verdesDaPalma[camada_], verdesDaPalma[(camada_ + 1) % 3], foliolos, comp * 0.25, dobra=(0.95, 0.75, 0.5)[camada_])
    for q in range(seca): palma(p, topo - Vector((0, 0.1, 0)), giro + 70 + q * 160, comp * 0.62, 0.08, 1.9 * comp / 2.7, 'HayDark', 'DryBush', max(5, foliolos - 3), comp * 0.17, dobra=1.0, talo='DryBush')
    tonsCoco = (('CropGreen', 'LeafMid', 'BarkLight'), ('BlossomYellowDark', 'BarkLight', 'CropGreen'))[semente % 2]
    for q in range(cocos):
        b, d = math.tau * q / cocos + 0.3, 0.24 + 0.05 * (q % 2)
        c = topo + Vector((math.cos(b) * d, -0.2 - 0.1 * (q % 2), math.sin(b) * d))
        crua.cano(p, [topo - Vector((0, 0.02, 0)) + (c - topo) * 0.3, topo + (c - topo) * 0.55 + Vector((0, 0.1, 0)), c + Vector((0, 0.1, 0))], 0.014, 'DryBush', 3, tampas=(False, False))
        crua.torno(p, [(0.03, -0.14), (0.1, -0.08), (0.118, 0.0), (0.09, 0.08), (0.03, 0.12)], tonsCoco[q % 3], 7, tuple(c))
    return topo


@forma
def copaCheia(p, c, r, cores, semente=1, n=9, achata=0.62, em='k', miolo=True):
    rng = random.Random(semente * 11 + 1)
    luz_, meio_, sombra_ = cores
    tom = lambda d: luz_ if d.y > 0.5 else meio_ if d.y > -0.12 else sombra_
    if miolo: p.bola(c, (r * 0.72, r * achata * 0.82, r * 0.72), tom, 1, em=em, liso=False, treme=0.08, seed=semente)
    for q in range(n):
        a = q * 2.39996 + semente
        e = math.asin(0.92 - 1.22 * (q + 0.5) / n)
        d = Vector((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)))
        k = rng.uniform(0.4, 0.5) * r
        m = Vector(c) + Vector((d.x * r * 0.64, d.y * r * achata * 0.72, d.z * r * 0.64))
        p.bola(tuple(m), (k * 1.12, k * 0.8, k * 1.12), tom, 1, em=em, liso=False, treme=0.1, seed=semente * 50 + q)


@forma
def arvoreDe(p, h=3.0, r=2.0, cores=('LeafLight', 'LeafMid', 'LeafDark'), casca='BarkDark', semente=1, n=9, achata=0.62, grosso=0.2, galhos=5, x=0.0, y=0.0, z=0.0):
    rng = random.Random(semente * 23 + 7)
    c = Vector((x, y + h + r * achata * 0.62, z))
    base = Vector((x, y, z))
    lados, linhas = 10, []
    for t, k in ((-0.05, 1.75), (0.04, 1.4), (0.16, 1.05), (0.45, 0.88), (0.75, 0.84), (1.0, 0.9)):
        m = base + Vector((0.06 * math.sin(t * 4 + semente), h * t, 0.06 * math.cos(t * 3 + semente) - 0.06))
        linhas.append([m + Vector((math.cos(math.tau * s / lados), 0, math.sin(math.tau * s / lados))) * grosso * k * (1 + (0.22 if s % 2 else -0.05) * max(0, 1 - t * 5)) for s in range(lados)])
    p.aneis(linhas, casca, (False, True), False)
    topo = base + Vector((0, h * 0.86, 0))
    for q in range(galhos):
        a = math.tau * q / galhos + semente
        d = Vector((math.cos(a), 0, math.sin(a)))
        fim = c + Vector((d.x * r * 0.62, -r * achata * 0.28 + 0.12 * r * (q % 2), d.z * r * 0.62))
        ini = base + Vector((d.x * grosso * 0.3, h * (0.66 + 0.07 * (q % 3)), d.z * grosso * 0.3))
        crua.cano(p, [ini, ini.lerp(fim, 0.5) + Vector((0, -0.08 * r, 0)), fim], [grosso * 0.6, grosso * 0.42, grosso * 0.2], casca, 6, tampas=(False, True))
    copaCheia(p, tuple(c), r, cores, semente, n, achata)
    return c


@forma
def bananeiraDe(p, pes_, semente=1, folhas=8, cacho_=0, n=7):
    rng = random.Random(semente * 29 + 1)
    for q, (x, z, h) in enumerate(pes_):
        inclina = Vector((x, 0, z)) * 0.35 + Vector((0, h, 0))
        base = Vector((x, -0.06, z))
        topo = base + inclina
        crua.cano(p, [base, base + inclina * 0.12, base + inclina * 0.6, topo], [0.17, 0.135, 0.105, 0.075], ('CropGreen', 'MossGreen')[q % 2], 9)
        for k in range(3):
            g = k * 120 + 40 * q
            d, l = rumo(g)
            r = 0.137
            a, c = base + inclina * 0.04 + d * r, base + inclina * (0.34 + 0.1 * k) + d * (r * 0.86)
            lamina(p, [[a - l * 0.075, a + d * 0.018, a + l * 0.075], [a.lerp(c, 0.6) - l * 0.05, a.lerp(c, 0.6) + d * 0.014, a.lerp(c, 0.6) + l * 0.05], [c + d * 0.05]], ('DryBush', 'HayDark')[k % 2])
        m = folhas - q
        for k in range(m):
            g = k * 137.5 + q * 50
            novo = k >= m - 2
            comp = h * rng.uniform(0.62, 0.74) * (0.8 if novo else 1.0)
            folhaRasgada(p, topo - Vector((0, 0.04, 0)), g, comp, comp * 0.3, 2.0 if novo else rng.uniform(1.15, 1.5), 1.0 if novo else rng.uniform(1.25, 1.75), (('LeafLight', 'CropGreen') if novo else (('JungleLeafLight', 'LeafMid'), ('PalmLeaf', 'JungleGrass'), ('LeafMid', 'JungleLeafLight'))[k % 3]), n, rng)
        if q == cacho_:
            d, _ = rumo(semente * 70)
            c = topo + d * 0.42 + Vector((0, -0.1, 0))
            crua.cano(p, [topo - Vector((0, 0.1, 0)), topo + d * 0.2 + Vector((0, 0.16, 0)), c, c - Vector((0, 0.75, 0))], [0.045, 0.04, 0.035, 0.022], 'CropGreen', 7, 0.12)
            cacho(p, c - Vector((0, 0.03, 0)), 5, 9, 0.15)
            b = c - Vector((0, 0.72, 0))
            crua.torno(p, [(0.02, 0.02), (0.06, -0.03), (0.075, -0.1), (0.05, -0.19), (0.008, -0.26)], 'LichPurple', 9, tuple(b))
            for k in range(3): petala_ = lamina(p, [[b + Vector((0, 0.01, 0))], [b + rumo(k * 120 + 90)[0] * 0.075 + rumo(k * 120)[0] * 0.04 + Vector((0, -0.03, 0)), b + rumo(k * 120)[0] * 0.1 + Vector((0, -0.02, 0)), b - rumo(k * 120 + 90)[0] * 0.075 + rumo(k * 120)[0] * 0.04 + Vector((0, -0.03, 0))], [b + rumo(k * 120)[0] * 0.17 + Vector((0, 0.03, 0))]], 'BlossomPinkDark')


def folhaRasgada(p, base, giro, comp, larg, sobe, cai, tons, n, rng, em='k'):
    base, (d, l) = Vector(base), rumo(giro)
    q = lambda t: base + d * comp * t * (1 - 0.16 * t * t) + Vector((0, comp * (sobe * t * 0.8 - cai * t ** 1.9 * 0.8), 0))
    crua.cano(p, [q(t) for t in (0, 0.2, 0.5, 0.8, 1.0)], [0.035, 0.026, 0.018, 0.011, 0.003], 'CropGreen', 4, em=em, tampas=(False, False))
    larguras = lambda t: larg * math.sin(math.pi * min(1, max(0, (t - 0.12) / 0.88)) ** 0.8) ** 0.55
    cam = p.camada(em)
    for s in (-1, 1):
        for i in range(n):
            t0, t1 = 0.13 + 0.87 * i / n, 0.13 + 0.87 * (i + 1) / n
            fresta = rng.choice((0.0, 0.0, 0.012, 0.03))
            u0, u1 = t0 + 0.012, t1 - fresta
            w0, w1 = larguras(t0 + 0.02), larguras(t1 - 0.01)
            quebra = 0.42 + rng.uniform(0, 0.3)
            pt = lambda t, w, f: q(t) + l * s * w * f + d * w * 0.16 * f + Vector((0, w * (0.24 * f - quebra * 1.1 * f * f), 0))
            a, c, m1, m0, f1, f0 = q(t0), q(t1), pt(u1, w1, 0.55), pt(u0, w0, 0.55), pt(u1, w1, 1.0), pt(u0, w0, 1.0)
            for pol, tom in (([a, c, m1, m0], tons[0]), ([m0, m1, f1, f0], tons[i % 2])):
                pol = list(dict.fromkeys(tuple(v) for v in pol))
                if len(pol) > 2: dupla(cam, pol if s > 0 else pol[::-1], tom)


def cacho(p, c, pencas, dedos, r, em='k', tons=('CropGreen', 'BlossomYellow')):
    c = Vector(c)
    for i in range(pencas):
        k = 1.0 - 0.12 * i
        cor = tons[1] if i < pencas - 2 else tons[0]
        for q in range(dedos):
            d, _ = rumo(360 * (q + 0.5 * (i % 2)) / dedos)
            o = c - Vector((0, 0.12 * i, 0))
            crua.cano(p, [o + d * 0.02, o + d * r * 0.75 * k + Vector((0, -0.01, 0)), o + d * r * k + Vector((0, 0.05, 0)), o + d * r * 0.93 * k + Vector((0, 0.115, 0))], [0.018, 0.024, 0.022, 0.007], cor, 5, em=em)


@forma
def fruta(p, x, y, z, qual='laranja', r=0.045, giro=0, em='k', cor=None, tomba=0.0, seed=1, lados=8):
    perfis = {'laranja': ('BruteLight', ((0.25, -0.97), (0.75, -0.68), (1.0, 0.0), (0.78, 0.66), (0.3, 0.95))), 'maca': ('Red', ((0.35, -0.86), (0.8, -0.66), (1.0, 0.12), (0.82, 0.7), (0.42, 0.88), (0.1, 0.72))),
              'limao': ('LeafLight', ((0.12, -1.18), (0.45, -0.9), (0.95, -0.35), (1.0, 0.2), (0.6, 0.8), (0.14, 1.12))), 'manga': ('BlossomYellow', ((0.3, -1.1), (0.85, -0.7), (1.08, 0.0), (0.85, 0.75), (0.3, 1.1))),
              'tomate': ('MushroomRed', ((0.45, -0.72), (0.9, -0.5), (1.05, 0.05), (0.88, 0.52), (0.4, 0.68), (0.12, 0.58))), 'goiaba': ('PlasterPeach', ((0.3, -0.95), (0.85, -0.55), (1.0, 0.1), (0.7, 0.8), (0.3, 1.05))),
              'coco': ('BarkLight', ((0.3, -0.95), (0.85, -0.6), (1.0, 0.0), (0.8, 0.65), (0.25, 1.0))), 'caju': ('BruteLight', ((0.35, -1.0), (0.75, -0.75), (0.95, -0.1), (0.78, 0.7), (0.4, 1.0))), 'batata': ('BarkLight', ((0.35, -1.1), (0.85, -0.6), (0.9, 0.2), (0.7, 0.85), (0.2, 1.15))),
              'cebola': ('BlossomPinkDark', ((0.2, -0.86), (0.8, -0.6), (1.05, 0.0), (0.75, 0.55), (0.25, 0.95), (0.08, 1.3)))}
    tom, perfil = perfis[qual]
    tom = cor or tom
    with p.frame(x, y, z, giro, tomba):
        crua.torno(p, [(a * r, b * r) for a, b in perfil], tom, lados, em=em)
        alto = perfil[-1][1] * r
        if lados > 6 and qual in ('laranja', 'maca', 'tomate', 'manga', 'goiaba'): crua.cano(p, [(0, alto - 0.004, 0), (0.004, alto + r * 0.28, 0)], 0.0035, 'BarkDark' if qual != 'tomate' else 'LeafMid', 4, em=em)
        if qual == 'tomate' and lados > 6:
            for k in range(5): petala(p, 72 * k, [(0.0, alto + 0.003, 0.004), (r * 0.45, alto + 0.002, 0.005), (r * 0.8, alto - 0.004, 0)], 'LeafMid', em)
        if qual in ('laranja', 'maca') and seed % 4 == 0: folhaViva(p, (0.002, alto + r * 0.15, 0), seed * 50, r * 1.2, r * 0.6, 'LeafMid', n=2, em=em, sobe=0.6, cai=0.8)


@forma
def peixeDe(p, x, y, z, comp=0.4, giro=0, tomba=0.0, dorso='SteelGrayDark', meio='SteelGrayLight', barriga='EyeWhite', barbatana=None, em='k', deitado=True, lados=10, alto=0.24, empina=0.0, boca=False, inclina=0.0):
    barbatana, L = barbatana or dorso, comp
    with p.frame(x, y, z, giro, inclina, 90 if deitado else tomba):
        s = lambda t: Vector((0, empina * L * (t - 0.4) ** 2, (0.5 - t) * L))
        corpo_ = ((0.0, 0.1, 0.1), (0.04, 0.3, 0.32), (0.14, 0.66, 0.68), (0.3, 1.0, 1.0), (0.46, 0.92, 0.94), (0.64, 0.62, 0.62), (0.78, 0.34, 0.33), (0.86, 0.22, 0.2))
        pele(p, [(s(t), alto * 0.27 * a * L * 1.05, alto * 0.5 * a * L, alto * 0.5 * c * L) for t, a, c in corpo_], lambda i, k: barriga if lados * 0.5 <= k and k not in (lados // 2, lados - 1) else dorso if 1 <= k < lados * 0.5 - 1 and k not in (0, lados // 2 - 1) else meio, lados, em)
        a = alto * L
        r = s(0.84)
        lamina(p, [[r + Vector((0, a * 0.1, 0)), r - Vector((0, a * 0.1, 0))], [r + Vector((0, a * 0.32, -0.07 * L)), r + Vector((0, -a * 0.32, -0.07 * L))]], barbatana, em)
        for v in (-1, 1): lamina(p, [[r + Vector((0, 0, -0.05 * L)), r + Vector((0, v * a * 0.32, -0.07 * L))], [r + Vector((0, v * a * 0.16, -0.1 * L)), r + Vector((0, v * a * 0.62, -0.17 * L))]], barbatana, em)
        c0, c1 = s(0.3) + Vector((0, a * 0.48, 0)), s(0.62) + Vector((0, a * 0.28, 0))
        lamina(p, [[c0, c0 + Vector((0, a * 0.06, 0.0))], [c0.lerp(c1, 0.35), c0.lerp(c1, 0.35) + Vector((0, a * 0.32, -0.02 * L))], [c0.lerp(c1, 0.7), c0.lerp(c1, 0.7) + Vector((0, a * 0.18, -0.03 * L))], [c1, c1 + Vector((0, a * 0.05, -0.02 * L))]], barbatana, em)
        v0 = s(0.6) - Vector((0, a * 0.3, 0))
        lamina(p, [[v0 + Vector((0, 0, 0.05 * L)), v0 + Vector((0, 0.02 * a, -0.05 * L))], [v0 + Vector((0, -a * 0.2, -0.04 * L))]], barbatana, em)
        for l in (-1, 1):
            g = s(0.27) + Vector((l * alto * 0.255 * L, -a * 0.1, 0))
            lamina(p, [[g + Vector((0, 0.03 * L, 0)), g - Vector((0, 0.02 * L, 0))], [g + Vector((l * 0.035 * L, 0.0, -0.1 * L)), g + Vector((l * 0.03 * L, -0.05 * L, -0.08 * L))]], barbatana, em)
            o = s(0.09) + Vector((l * alto * 0.165 * L, a * 0.13, 0))
            crua.torno(p, [(0.021 * L, 0), (0.021 * L, l * 0.008 * L), (0.012 * L, l * 0.014 * L)], lambda i, _: 'EyeBlack' if i > 0 else 'EyeWhite', 8, tuple(o), 'x', em=em, tampas=(False, True))
            q0 = s(0.185) + Vector((l * alto * 0.232 * L, 0, 0))
            crua.cano(p, [q0 + Vector((0, a * 0.26, 0.0)), q0 + Vector((l * 0.004 * L, 0, -0.016 * L)), q0 + Vector((-l * 0.004 * L, -a * 0.26, 0.0))], 0.0045 * L, dorso, 3, em=em)


def rosto(p, r, pele_='Skin', olhos=True, em='k', cabelo=None, boca='Meat', lados=16, sorri=True, sobrancelha='BarkDark', aberto=True):
    secao = ((-1.18, 0.16, 0.2), (-1.08, 0.42, 0.5), (-0.82, 0.66, 0.76), (-0.45, 0.83, 0.9), (0.0, 0.92, 0.97), (0.4, 0.93, 1.0), (0.75, 0.78, 0.86), (1.0, 0.45, 0.52), (1.1, 0.12, 0.14))
    linhas = []
    for y, w, d in secao:
        anel = []
        for q in range(lados):
            a = math.tau * (q + 0.5) / lados
            u, v = math.sin(a), math.cos(a)
            frente = 0.06 if v > 0.5 and -1.1 < y < -0.6 else 0.0
            funda = -0.09 if v > 0.55 and abs(u) > 0.25 and abs(y) < 0.1 else 0.0
            anel.append((u * w * r, y * r, (v * d + frente + funda) * r))
        linhas.append(anel)
    p.aneis(linhas, pele_, liso=True, em=em)
    nariz = [[(s * w * r, y * r, z * r) for s in (-1, 1)] + [(0, y * r, (z + f) * r)] for y, w, z, f in ((0.12, 0.07, 0.86, 0.1), (-0.2, 0.1, 0.86, 0.22), (-0.38, 0.17, 0.8, 0.32), (-0.46, 0.12, 0.8, 0.14))]
    p.aneis(nariz, pele_, liso=True, em=em)
    for s in (-1, 1):
        crua.torno(p, [(0.17 * r, -0.03 * r), (0.2 * r, 0.05 * r), (0.1 * r, 0.12 * r)], pele_, 8, (s * 0.88 * r, -0.08 * r, 0.02 * r), 'x', em=em) if not cabelo else None
        if not olhos: continue
        with p.frame(s * 0.34 * r, 0.02 * r, 0.83 * r, s * 18):
            if aberto:
                crua.torno(p, [(0.15 * r, -0.05 * r), (0.13 * r, 0.05 * r), (0.05 * r, 0.075 * r)], 'EyeWhite', 10, eixo='z', em=em)
                crua.torno(p, [(0.075 * r, 0.05 * r), (0.065 * r, 0.085 * r)], 'BarkDark', 8, eixo='z', em=em)
            crua.cano(p, [(-0.18 * r, -0.01 * r, 0.02 * r), (0, (0.13 if aberto else -0.06) * r, 0.07 * r), (0.18 * r, -0.01 * r, 0.02 * r)], [0.02 * r, 0.032 * r, 0.02 * r], pele_ if aberto else sobrancelha, 5, em=em)
            crua.cano(p, [(-0.2 * r, 0.24 * r, 0.03 * r), (0.02 * r, 0.33 * r, 0.1 * r), (0.22 * r, 0.26 * r, 0.03 * r)], [0.015 * r, 0.035 * r, 0.015 * r], sobrancelha, 5, em=em)
    canto = 0.04 if sorri else 0.0
    crua.cano(p, [(-0.24 * r, (-0.7 + canto) * r, 0.72 * r), (-0.1 * r, -0.71 * r, 0.83 * r), (0.1 * r, -0.71 * r, 0.83 * r), (0.24 * r, (-0.7 + canto) * r, 0.72 * r)], [0.02 * r, 0.055 * r, 0.055 * r, 0.02 * r], boca, 6, em=em)


@forma
def manta(p, linhas, cor, em='k', liso=True):
    cam, feitas = p.camada(em), []
    g = [[cam.vert(q) for q in l] for l in linhas]
    for i in range(len(g) - 1):
        for j in range(len(g[0]) - 1):
            f = cam.bm.faces.new((g[i][j], g[i + 1][j], g[i + 1][j + 1], g[i][j + 1]))
            f.material_index = cam.slot(cor(i, j) if callable(cor) else cor)
            f.normal_update()
            feitas.append(f)
    cima = (cam.m.to_3x3() @ Vector((0, 1, 0)))
    if sum(f.normal.dot(cima) * f.calc_area() for f in feitas) < 0:
        for f in feitas: f.normal_flip()
    if liso: p.marca(feitas, cam)
    return feitas


@forma
def penca(p, x, y, z, n=5, comp=0.16, giro=0, tomba=0.0, tons=('BlossomYellow', 'BlossomYellowDark'), em='k', lados=6):
    with p.frame(x, y, z, giro, tomba):
        crua.torno(p, [(0.012, -0.012), (0.016, 0.004), (0.011, 0.03), (0.009, 0.036)], 'BlossomYellowDark', 6, em=em)
        for q in range(n):
            u = (q / max(1, n - 1) - 0.5)
            d, l = rumo(u * 62)
            o = l * u * 0.022
            pt = lambda t: o + d * comp * (1.02 * t - 0.12 * t * t) + Vector((0, comp * (0.34 * t - 0.62 * t * t) - 0.004, 0))
            r = comp * 0.115
            crua.cano(p, [pt(t) for t in (0, 0.14, 0.32, 0.62, 0.86, 0.95, 1.02)], [r * 0.4, r * 0.55, r, r * 1.06, r * 0.72, r * 0.32, r * 0.2], lambda i, k, q=q: 'BarkDark' if i >= 6 else tons[(k + q) % 5 == 0], lados, em=em)


def enraiza(*nomes): raizes.update(nomes)


@forma
def balde(p, x, y, z, r=0.1, h=0.22, cor='SteelGrayLight', faixa=None, agua=True, lados=14, em='k'):
    crua.torno(p, [(r * 0.74, y), (r * 0.76, y + 0.008), (r * 0.8, y + h * 0.28), (r * 0.835, y + h * 0.3), (r * 0.835, y + h * 0.36), (r * 0.82, y + h * 0.38), (r * 0.96, y + h * 0.93), (r * 1.02, y + h * 0.95), (r * 1.02, y + h), (r * 0.94, y + h), (r * 0.9, y + h * 0.84)], lambda i, _: faixa if faixa and 2 <= i <= 4 else cor, lados, (x, 0, z), em=em, tampas=(True, False))
    if agua: crua.torno(p, [(r * 0.91, y + h * 0.86), (r * 0.3, y + h * 0.862)], 'WaterDeep' if agua is True else agua, lados, (x, 0, z), em=em, tampas=(False, True))


def cabecaFlor(p, c, d, especie, cor, s, em):
    with cabeca(p, c, d):
        if especie == 'margarida':
            for k in range(9): petala(p, 40 * k, [(0.006 * s, 0.002 * s, 0), (0.045 * s, 0.012 * s, 0.017 * s), (0.068 * s, 0.004 * s, 0)], cor[0], em, rasa=True)
            crua.torno(p, [(0.012 * s, -0.012 * s), (0.026 * s, 0.004 * s), (0.02 * s, 0.018 * s)], lambda i, _: 'LeafMid' if i == 0 else cor[1], 7, em=em)
        elif especie == 'tulipa':
            for k in range(6): petala(p, 60 * k, [(0.004 * s, 0, 0.012 * s), (0.036 * (1.0 if k % 2 else 0.86) * s, 0.03 * s, 0.028 * s), (0.032 * (1.0 if k % 2 else 0.86) * s, 0.066 * s, 0.021 * s), (0.024 * s, 0.096 * s, 0)], cor[k % 2], em, rasa=True)
        elif especie == 'girassol':
            for k in range(13): petala(p, 360 * k / 13, [(0.03 * s, 0.002 * s, 0.01 * s), (0.062 * s, 0.01 * s, 0.016 * s), (0.092 * s, 0.0, 0)], cor[0], em, rasa=True)
            crua.torno(p, [(0.014 * s, -0.014 * s), (0.04 * s, 0.0), (0.036 * s, 0.014 * s), (0.012 * s, 0.018 * s)], lambda i, _: 'LeafMid' if i == 0 else 'BarkDark', 9, em=em)
        else: florRosa(p, s, cor, em)


@forma
def buque(p, x, y, z, h, especie='rosa', cor=0, n=6, r=0.1, semente=1, s=0.9, em='k'):
    rng = random.Random(semente * 17 + 3)
    tons = tonsFlor[especie][cor % len(tonsFlor[especie])] if especie != 'lavanda' else tonsFlor['lavanda'][0]
    for q in range(n):
        a, d = q * 2.39996 + semente, r * math.sqrt((q + 0.3) / n)
        c = Vector((x + math.cos(a) * d, y + h * rng.uniform(0.86, 1.02) * (1.0 - 0.28 * (d / r) ** 2), z + math.sin(a) * d))
        crua.cano(p, [(x + math.cos(a) * d * 0.25, y, z + math.sin(a) * d * 0.25), c], 0.005, 'LeafMid', 3, em=em, tampas=(False, False))
        if especie == 'lavanda':
            o = Vector((x, y, z))
            crua.cano(p, [o.lerp(c, 0.7 + 0.3 * k / 4 * 1.2) for k in range(5)], [0.006, 0.018, 0.012, 0.016, 0.003], tons[q % 2], 5, em=em, liso=False)
        else: cabecaFlor(p, c, Vector((math.cos(a) * d * 5, 1, math.sin(a) * d * 5)), especie, tons, s, em)
    for q in range(6): folhaViva(p, (x, y + h * 0.18, z), q * 60 + 20 * semente, r * 1.5, 0.05, ('LeafMid', 'JungleGrass')[q % 2], sobe=h / r * 0.55, cai=h / r * 0.32, n=2, em=em)


@forma
def alho(p, x, y, z, r=0.03, em='k', giro=0):
    with p.frame(x, y, z, giro): crua.torno(p, [(r * 0.3, -r * 0.8), (r * 0.9, -r * 0.55), (r * 1.05, 0.0), (r * 0.72, r * 0.6), (r * 0.25, r * 1.0), (r * 0.16, r * 1.7)], lambda i, k: ('CharFur', 'Bone')[k % 2] if i < 4 else 'KhakiLight', 8, em=em)


@forma
def pimenta(p, x, y, z, comp=0.1, giro=0, cor='Red', em='k', cai=80):
    d, _ = rumo(giro)
    a = math.radians(cai)
    o, v = Vector((x, y, z)), d * math.cos(a) - Vector((0, math.sin(a), 0))
    crua.cano(p, [o, o + v * comp * 0.3, o + v * comp * 0.7 + d * comp * 0.06, o + v * comp + d * comp * 0.2], [comp * 0.1, comp * 0.13, comp * 0.09, comp * 0.01], cor, 6, em=em)
    crua.cano(p, [o - v * comp * 0.16, o + v * comp * 0.03], [comp * 0.03, comp * 0.1], 'LeafMid', 5, em=em)


@forma
def maco(p, x, y, z, h, r, tipo='folha', cores=('LeafMid', 'JungleGrass'), semente=1, em='k', laco_='Rope'):
    rng = random.Random(semente * 7)
    crua.torno(p, [(r * 0.2, y - h * 0.16), (r * 0.22, y - h * 0.05), (r * 0.17, y), (r * 0.34, y + h * 0.11)], 'DryBush' if tipo != 'folha' else 'CropGreen', 7, (x, 0, z), em=em)
    crua.torno(p, [(r * 0.24, y - h * 0.075), (r * 0.3, y - h * 0.055), (r * 0.24, y - h * 0.035)], laco_, 8, (x, 0, z), em=em, tampas=(False, False))
    n = 15 if tipo == 'folha' else 11
    for q in range(n):
        a, k = q * 2.4, math.sqrt((q + 0.4) / n)
        d = Vector((math.cos(a), 0, math.sin(a)))
        o, fim = Vector((x, y - h * 0.04, z)) + d * r * 0.12, Vector((x, y - h * rng.uniform(0.72, 0.98) * (1 - 0.18 * k), z)) + d * r * k * 0.9
        if tipo == 'folha':
            m = o.lerp(fim, 0.5) + d * r * 0.3
            l = Vector((-d.z, 0, d.x))
            w = r * 0.32
            lamina(p, [[o], [m - l * w, m + d * w * 0.35, m + l * w], [o.lerp(fim, 0.82) - l * w * 0.7, o.lerp(fim, 0.82) + d * w * 0.5, o.lerp(fim, 0.82) + l * w * 0.7], [fim]], cores[q % len(cores)], em)
        else:
            e = [o.lerp(fim, 0.5 + 0.5 * k_ / 5) for k_ in range(6)]
            crua.cano(p, [o, e[1]], r * 0.05, 'Cactus', 3, em=em, tampas=(False, False))
            crua.cano(p, e, [r * 0.08, r * 0.2, r * 0.13, r * 0.19, r * 0.12, r * 0.02], cores[q % len(cores)], 5, em=em, liso=False)


@forma
def melancia(p, x, y, z, r=0.13, giro=0, em='k', fatia=False):
    with p.frame(x, y, z, giro):
        if fatia:
            arco = [(math.cos(math.radians(a)) * r, -math.sin(math.radians(a)) * r) for a in range(0, 181, 18)]
            for f, z0, z1, cor in ((1.0, -0.022, 0.022, 'LeafDark'), (0.94, -0.0225, 0.0225, 'MeadowGrass'), (0.88, -0.023, 0.023, 'Red')): p.aneis([[(u * f, v * f + r, w) for u, v in arco] for w in (z0, z1)], cor, liso=False, em=em)
            for s in (-1, 1):
                for q in range(7): crua.torno(p, [(0.006, 0), (0.003, s * 0.003)], 'EyeBlack', 5, (math.cos(0.35 + q * 0.41) * r * 0.6, r - math.sin(0.35 + q * 0.41) * r * 0.6, s * 0.0228), 'z', em=em)
            return
        pele(p, [((0, 0, r * u), r * w, r * w) for u, w in ((-1.3, 0.12), (-1.2, 0.42), (-0.85, 0.78), (-0.35, 0.98), (0.2, 1.0), (0.75, 0.84), (1.15, 0.48), (1.3, 0.12))], lambda i, k: ('LeafDark', 'MeadowGrass', 'LeafDark')[k % 3], 15, em)


@forma
def abacaxi(p, x, y, z, r=0.055, em='k'):
    linhas = [[(x + math.cos(math.tau * (k + 0.5 * (i % 2)) / 9) * r * w * (1.05 if i % 2 else 0.95), y + r * 2.6 * i / 8, z + math.sin(math.tau * (k + 0.5 * (i % 2)) / 9) * r * w * (1.05 if i % 2 else 0.95)) for k in range(9)] for i, w in enumerate((0.55, 0.86, 1.0, 1.04, 1.04, 1.0, 0.92, 0.75, 0.42))]
    p.aneis(linhas, lambda i, k: ('BlossomYellowDark', 'ScorpionAmber', 'HayDark')[(i + k) % 3], liso=False, em=em)
    for q in range(9): folhaViva(p, (x, y + r * 2.45 + 0.004 * q, z), q * 137.5, r * (1.5 - 0.07 * q), r * 0.42, ('Cactus', 'JungleGrass')[q % 2], sobe=1.2 + 0.14 * q, cai=0.7, n=2, em=em, cabo=0.8)


@forma
def repolho(p, x, y, z, r=0.13, cores=('MeadowGrass', 'LeafLight', 'CropGreen'), n=13, alto=0.8, em='k', semente=1, miolo='MeadowGrass'):
    rng = random.Random(semente)
    if miolo: p.bola((x, y + r * alto * 0.42, z), (r * 0.42, r * 0.45 * alto, r * 0.42), miolo, 0, em=em)
    for q in range(n):
        t = q / n
        g, comp = q * 137.5 + rng.uniform(-10, 10), r * (1.12 - 0.5 * t)
        d, l = rumo(g)
        w, o = comp * 0.52, Vector((x, y, z)) + d * r * 0.06
        sobe = 0.55 + 1.15 * t
        pt = lambda u, v, a=0.0: o + d * u * comp + l * v * w + Vector((0, comp * (sobe * u - 0.55 * u * u * (1.2 - t)) * alto + abs(v) * w * 0.3 + a * comp, 0))
        lamina(p, [[pt(0, 0)], [pt(0.4, -0.85), pt(0.42, 0, -0.03), pt(0.4, 0.85)], [pt(0.8, -1.0, 0.05), pt(0.82, -0.45, -0.04), pt(0.86, 0, 0.02), pt(0.82, 0.45, -0.04), pt(0.8, 1.0, 0.05)], [pt(1.0, -0.6, -0.02), pt(1.04, 0, 0.03), pt(1.0, 0.6, -0.02)]] if n < 1 else [[pt(0, 0)], [pt(0.45, -0.9), pt(0.45, 0, -0.03), pt(0.45, 0.9)], [pt(0.88, -0.75, 0.05), pt(0.98, 0, -0.02), pt(0.88, 0.75, 0.05)]], cores[q % len(cores)], em)


@forma
def cesta(p, x, y, z, r, h, cor=('Rope', 'DuneShadow'), aro='LogLight', lados=20, filas=7, em='k', boca=1.0, pe=0.74, fundo=0.72):
    perfil, tons = [(r * pe * 0.96, y), (r * pe, y + 0.008)], []
    for i in range(filas):
        t0, t1 = i / filas, (i + 1) / filas
        r0 = r * (pe + (boca - pe) * (t0 ** 0.7))
        perfil += [(r0 * 1.02, y + 0.008 + (h * 0.9) * (t0 + 0.12 / filas)), (r * (pe + (boca - pe) * (t1 ** 0.7)) * 1.02, y + 0.008 + (h * 0.9) * (t1 - 0.12 / filas)), (r * (pe + (boca - pe) * (t1 ** 0.7)) * 0.975, y + 0.008 + h * 0.9 * t1)]
    linhas = []
    for i, (a, b_) in enumerate(perfil): linhas.append([(x + math.cos(math.tau * k / lados) * a * (1 + (0.018 if ((i - 2) // 3 + k) % 2 else -0.018) * (i > 1)), b_, z + math.sin(math.tau * k / lados) * a * (1 + (0.018 if ((i - 2) // 3 + k) % 2 else -0.018) * (i > 1))) for k in range(lados)])
    linhas += [[(x + math.cos(math.tau * k / lados) * r * f, y + h * g, z + math.sin(math.tau * k / lados) * r * f) for k in range(lados)] for f, g in ((0.9, 0.92), (0.8, fundo))]
    p.aneis(linhas, lambda i, k: cor[((i - 1) // 3 + k) % 2], (True, True), False, em)
    for j in range(2):
        pts = [(x + math.cos(math.tau * k / (lados + 4)) * r * boca, y + h * 0.955 + (0.009 if (k + j) % 2 else -0.009), z + math.sin(math.tau * k / (lados + 4)) * r * boca) for k in range(lados + 4)]
        crua.cano(p, pts, r * 0.042, aro if j == 0 else 'WoodLight', 6, em=em, fechado=True)


@forma
def paoDe(p, x, y, z, comp=0.28, larg=0.13, alto=0.1, giro=0, cor='DesertSandDark', cortes=4, em='k', base='LogLight', fino=True):
    with p.frame(x, y, z, giro):
        secs = seccoes([((-comp / 2, alto * 0.42, 0), larg * 0.16, alto * 0.2, alto * 0.2), ((-comp * 0.4, alto * 0.45, 0), larg * 0.37, alto * 0.42, alto * 0.42), ((-comp * 0.15, alto * 0.46, 0), larg * 0.49, alto * 0.54, alto * 0.46), ((comp * 0.15, alto * 0.46, 0), larg * 0.49, alto * 0.54, alto * 0.46), ((comp * 0.4, alto * 0.45, 0), larg * 0.37, alto * 0.42, alto * 0.42), ((comp / 2, alto * 0.42, 0), larg * 0.16, alto * 0.2, alto * 0.2)], 2 if fino else 1)
        pele(p, secs, lambda i, k: base if (7 <= k <= 10 if fino else 4 <= k <= 7) else cor, 14 if fino else 8, em, quina=2.3)
        for q in range(cortes):
            t = (q + 0.5) / cortes * 0.76 - 0.38
            topo = alto * (0.985 - 0.55 * t * t)
            m = [(t * comp + u * comp * 0.075, topo - abs(u) ** 2 * alto * 0.13 + 0.004, u * larg * 0.26) for u in (-1.0, -0.5, 0, 0.5, 1.0)]
            crua.cano(p, m, [0.002, larg * 0.05, larg * 0.065, larg * 0.05, 0.002], 'DuneLight', 6, em=em, achata=0.45)


@forma
def linguica(p, a, c, n=3, r=0.03, cor=('RotFlesh', 'Brick'), cai=0.0, em='k', lados=8):
    a, c = Vector(a), Vector(c)
    for q in range(n):
        k = lambda t: a.lerp(c, t) - Vector((0, cai * 4 * t * (1 - t), 0))
        t0, t1 = q / n, (q + 1) / n
        pts = [k(t0 + (t1 - t0) * f) for f in (0.0, 0.05, 0.16, 0.5, 0.84, 0.95, 1.0)]
        crua.cano(p, pts, [r * 0.18, r * 0.55, r * 0.95, r, r * 0.95, r * 0.55, r * 0.18], cor[q % len(cor)], lados, em=em)


@forma
def pernil(p, x, y, z, s=1.0, cor='RotFlesh', giro=0, em='k', gordura='PlasterPeach'):
    with p.frame(x, y, z, giro, 0, 0, s):
        secs = seccoes([((0, -0.1, 0), 0.03, 0.03), ((0, -0.18, 0.0), 0.05, 0.045), ((0.005, -0.3, 0.0), 0.11, 0.085), ((0.01, -0.43, 0), 0.14, 0.11), ((0.0, -0.54, 0), 0.115, 0.095), ((-0.01, -0.6, 0), 0.05, 0.045)], 2)
        pele(p, secs, lambda i, k: gordura if k in (3, 4, 5) and 2 < i < 9 else 'CharMouth' if i > 9 else cor, 14, em)
        crua.torno(p, [(0.018, -0.13), (0.016, -0.05), (0.026, -0.03), (0.024, -0.005), (0.01, 0.004)], 'Bone', 8, em=em)
        for h, w, d in ((-0.3, 0.113, 0.088), (-0.44, 0.143, 0.113)): crua.cano(p, [(math.cos(math.tau * k / 14) * w, h + 0.02 * math.sin(math.tau * k / 14), -math.sin(math.tau * k / 14) * d) for k in range(14)], 0.0045, 'Rope', 4, em=em, fechado=True)
        crua.cano(p, [(0.0, -0.17, 0.05), (0.005, -0.3, 0.091), (0.01, -0.43, 0.116), (0, -0.55, 0.097)], 0.0045, 'Rope', 4, em=em)


@forma
def bife(p, x, y, z, s=0.1, giro=0, cor='Meat', em='k', osso=True, esp=0.02):
    borda = ((1.0, 0.1), (0.85, 0.5), (0.4, 0.72), (-0.1, 0.62), (-0.5, 0.42), (-0.95, 0.3), (-1.08, -0.05), (-0.8, -0.32), (-0.3, -0.34), (0.1, -0.55), (0.6, -0.6), (0.95, -0.3))
    with p.frame(x, y, z, giro):
        anel = lambda f, h: [(u * s * f, h, v * s * f) for u, v in borda]
        p.aneis([anel(0.96, 0), anel(1.02, esp * 0.3), anel(1.02, esp * 0.75), anel(0.97, esp)], 'PlasterPeach', (True, True), True, em)
        cam = p.camada(em)
        dentro_ = [(u * s * 0.86 + 0.02 * s, esp + 0.0015, v * s * 0.84) for u, v in borda]
        cam.face(dentro_[::-1], cor)
        if osso:
            crua.torno(p, [(s * 0.13, esp + 0.0015), (s * 0.12, esp + 0.005)], 'Bone', 8, (-0.62 * s, 0, 0.02 * s), em=em, tampas=(False, True))
            crua.cano(p, [(-0.5 * s, esp + 0.002, 0.05 * s), (0.0, esp + 0.002, -0.08 * s), (0.45 * s, esp + 0.002, 0.1 * s)], [0.0035, 0.004, 0.002], 'PlasterPeach', 4, em=em)


@forma
def queijoDe(p, x, y, z, r=0.12, h=0.09, cor='Hay', casca='ScorpionAmber', falta=58, giro=0, em='k', furos=True):
    with p.frame(x, y, z, giro):
        n = 24
        ang = [math.radians(falta / 2 + (360 - falta) * q / n) for q in range(n + 1)]
        c = 0.1
        borda = lambda f, y_: [(math.sin(a) * r * f, y_, math.cos(a) * r * f) for a in ang] + [(0, y_, 0)]
        p.aneis([borda(1 - c, 0), borda(1, h * 0.12), borda(1, h * 0.88), borda(1 - c * 0.7, h)], lambda i, k: cor if k >= n else casca, (True, True), False, em)
        if not furos: return
        for s in (-1, 1):
            a = math.radians(falta / 2) * s
            d, l = Vector((math.sin(a), 0, math.cos(a))), Vector((-math.cos(a) * s, 0, math.sin(a) * s))
            for t, v, w in ((0.3, 0.6, 0.011), (0.55, 0.3, 0.014), (0.72, 0.68, 0.009), (0.86, 0.35, 0.007)):
                m = d * r * t + Vector((0, h * v, 0)) + l * 0.0012
                pol = [m + d * math.cos(math.tau * k / 8) * w + Vector((0, math.sin(math.tau * k / 8) * w * 0.85, 0)) for k in range(8)]
                nor = (pol[1] - pol[0]).cross(pol[2] - pol[1])
                p.camada(em).face(pol if nor.dot(l) > 0 else pol[::-1], 'HayDark')


@forma
def casca(p, niveis, n, esp, cor, forro=None, em='k', barra=None, grosso=0.004):
    linhas, pontas = [], ([], [])
    for y, rx, rz, zc, abre, dobra in niveis:
        fora_, dentro_ = [], []
        for k in range(n + 1):
            a = math.radians(abre + (360 - 2 * abre) * k / n)
            f = 1 + dobra * math.cos(k * math.pi * 0.5 + 0.4)
            fora_.append((math.sin(a) * rx * f, y, zc + math.cos(a) * rz * f))
            dentro_.append((math.sin(a) * (rx * f - esp), y, zc + math.cos(a) * (rz * f - esp)))
        linhas.append(fora_ + dentro_[::-1])
        pontas[0].append(fora_[0])
        pontas[1].append(fora_[-1])
    p.aneis(linhas, lambda i, k: (forro or cor) if n < k < 2 * n + 1 else cor, (True, True), True, em)
    if barra:
        for lista in pontas: crua.cano(p, lista, grosso, barra, 5, em=em)
        crua.cano(p, linhas[0][:n + 1], grosso, barra, 5, em=em)


@forma
def mao(p, pulso, ponta, palma_, r, cor, em='k', lado=1, dedos=4):
    a, c = Vector(pulso), Vector(ponta)
    d = (c - a).normalized()
    n = Vector(palma_).normalized()
    l = d.cross(n).normalized() * lado
    comp = (c - a).length
    e = lambda u, v, w: a + d * comp * u + l * r * v + n * r * w
    linhas = []
    for u, w, t in ((0.0, 0.5, 0.45), (0.22, 0.85, 0.42), (0.5, 1.05, 0.36), (0.58, 0.98, 0.3)): linhas.append([e(u, math.cos(math.tau * k / 8) * w, math.sin(math.tau * k / 8) * t) for k in range(8)])
    p.aneis(linhas, cor, liso=True, em=em)
    for q in range(dedos):
        v = (q - (dedos - 1) / 2) * 1.7 / dedos
        crua.cano(p, [e(0.52, v * 0.95, 0), e(0.78, v * 1.08, 0.12), e(1.0 - 0.09 * abs(q - 1.3), v * 1.1, 0.4)], [r * 0.25, r * 0.22, r * 0.14], cor, 5, em=em)
    crua.cano(p, [e(0.16, 0.7, 0.1), e(0.42, 1.35, 0.35), e(0.62, 1.25, 0.65)], [r * 0.27, r * 0.24, r * 0.15], cor, 5, em=em)


@forma
def coroa(p, x, y, z, r, h, cor='AgedGold', joia='Red', pontas=8, em='k'):
    crua.torno(p, [(r * 0.97, y), (r * 1.06, y + h * 0.04), (r * 1.06, y + h * 0.2), (r * 1.0, y + h * 0.24), (r * 0.93, y + h * 0.22), (r * 0.92, y)], cor, max(12, pontas * 2), (x, 0, z), em=em)
    for q in range(pontas):
        a = math.tau * q / pontas
        d, l = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
        o, alto = Vector((x, y + h * 0.2, z)) + d * r * 0.99, h * (0.62 if q % 2 else 0.8)
        w = r * 0.36
        lamina(p, [[o - l * w, o + d * r * 0.05, o + l * w], [o - l * w * 0.42 + d * r * 0.08 + Vector((0, alto * 0.45, 0)), o + d * r * 0.14 + Vector((0, alto * 0.45, 0)), o + l * w * 0.42 + d * r * 0.08 + Vector((0, alto * 0.45, 0))], [o + d * r * 0.17 + Vector((0, alto, 0))]], cor, em)
        p.bola(tuple(o + d * r * 0.17 + Vector((0, alto, 0))), r * 0.1, cor, 0, em=em)
        if joia: p.bola(tuple(Vector((x, y + h * 0.12, z)) + d * r * 1.05), r * 0.085, joia if q % 2 else 'EyeWhite', 0, em=em)


@forma
def aureola(p, x, y, z, r, cor='Gold', cor2='AgedGold', raios=16, em='k', esp=0.006):
    crua.cano(p, [(x + math.cos(math.tau * k / 24) * r * 0.78, y + math.sin(math.tau * k / 24) * r * 0.78, z) for k in range(24)], r * 0.05, cor, 6, em=em, fechado=True)
    for q in range(raios):
        a = math.tau * (q + 0.5) / raios
        d, l = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
        comp = r * (1.0 if q % 2 else 1.18)
        c = Vector((x, y, z))
        lamina(p, [[c + d * r * 0.74 - l * r * 0.05, c + d * r * 0.74 + Vector((0, 0, r * 0.05)), c + d * r * 0.74 + l * r * 0.05], [c + d * r * 0.86 - l * r * 0.06, c + d * r * 0.86 + Vector((0, 0, r * 0.05)), c + d * r * 0.86 + l * r * 0.06], [c + d * comp]], cor if q % 2 else cor2, em)


@forma
def mecha(p, pts, r, cor, lados=6, em='k', achata=0.6):
    pts = suaviza(pts, 1)
    n = len(pts) - 1
    crua.cano(p, pts, [max(r * 0.06, r * (0.55 + 0.75 * math.sin(math.pi * min(1, 0.12 + 0.8 * i / n)))) if i < n else r * 0.06 for i in range(n + 1)], cor, lados, em=em, achata=achata)


@forma
def vela(p, x, y, z, h=0.15, r=0.022, cor='CharFur', em='k', acesa=True):
    crua.torno(p, [(r * 1.5, y), (r * 1.55, y + r * 0.2), (r * 1.05, y + r * 0.5), (r, y + h * 0.6), (r * 1.02, y + h), (r * 0.75, y + h * 0.97), (r * 0.2, y + h * 0.965)], cor, 12, (x, 0, z), em=em)
    for q in range(3):
        a = q * 2.3 + x * 20
        d = Vector((math.cos(a), 0, math.sin(a))) * r * 0.98
        crua.cano(p, [Vector((x, y + h * 0.99, z)) + d * 0.95, Vector((x, y + h * (0.72 - 0.12 * q), z)) + d, Vector((x, y + h * (0.6 - 0.14 * q), z)) + d], [r * 0.16, r * 0.17, r * 0.24], cor, 5, em=em)
    crua.cano(p, [(x, y + h * 0.95, z), (x + 0.002, y + h + r * 0.55, z)], r * 0.09, 'Soot', 4, em=em)
    if acesa: crua.torno(p, [(r * 0.08, y + h + r * 0.35), (r * 0.36, y + h + r * 0.85), (r * 0.26, y + h + r * 1.6), (0.0006, y + h + r * 2.7)], 'TorchGlow', 7, (x, 0, z), em='g')


@forma
def figura(p, veste='PlasterWhite', manto='SlimeDark', forro=None, pele_='Skin', cabelo='BarkDark', barra='Gold', cinto=None, veu=True, pose='bandeja', cru=False, n=36, gola=None, barba=False, tunica=None):
    voltas = 9 if n >= 36 else 8
    niveis = ((0.012, 0.142, 0.128, 0.09), (0.03, 0.15, 0.135, 0.1), (0.2, 0.127, 0.113, 0.09), (0.4, 0.1, 0.087, 0.06), (0.55, 0.078, 0.064, 0.02), (0.6, 0.079, 0.064, 0.0), (0.69, 0.094, 0.071, 0.0), (0.757, 0.098, 0.057, 0.0), (0.79, 0.063, 0.044, 0.0), (0.812, 0.034, 0.033, 0.0))
    p.aneis([[(math.sin(math.tau * k / n) * rx * (1 + f * math.cos(math.tau * k * voltas / n + y * 1.5)), y, math.cos(math.tau * k / n) * rz * (1 + f * math.cos(math.tau * k * voltas / n + y * 1.5))) for k in range(n)] for y, rx, rz, f in niveis], lambda i, k: barra if i == 0 and barra else veste, (True, True), True)
    for s in (-1, 1): pele(p, [((s * 0.045, 0.012, 0.09), 0.02, 0.016, 0.012), ((s * 0.05, 0.014, 0.135), 0.024, 0.017, 0.013), ((s * 0.052, 0.01, 0.168), 0.012, 0.008, 0.009)], pele_ if not cru else veste, 8)
    if cinto:
        crua.cano(p, [(math.sin(math.tau * k / 16) * 0.081, 0.575 + 0.004 * math.cos(math.tau * k / 16), math.cos(math.tau * k / 16) * 0.067) for k in range(16)], 0.009, cinto, 6, fechado=True)
        for s in (-1, 1): crua.cano(p, [(0.004 * s, 0.575, 0.071), (0.016 * s, 0.5, 0.083), (0.024 * s, 0.38, 0.1)], [0.007, 0.007, 0.01], cinto, 5)
    if gola: crua.cano(p, [(math.sin(math.tau * k / 14) * 0.052, 0.795 - 0.012 * math.cos(math.tau * k / 14), math.cos(math.tau * k / 14) * 0.042) for k in range(14)], 0.007, gola, 5, fechado=True)
    crua.cano(p, [(0, 0.8, 0.0), (0, 0.85, 0.006)], [0.031, 0.027], pele_, 10)
    with p.frame(0, 0.882, 0.012, 0, 6): rosto(p, 0.047, pele_, lados=14 if n >= 36 else 10, cabelo=True, boca='Meat' if not cru else pele_, sobrancelha=cabelo if not cru else pele_, aberto=not cru)
    fio = cabelo if not cru else pele_
    casca(p, ((0.80, 0.044, 0.05, -0.01, 70, 0.04), (0.84, 0.05, 0.052, -0.004, 62, 0.04), (0.885, 0.0515, 0.053, 0.008, 56, 0.02), (0.918, 0.0485, 0.051, 0.01, 40, 0.0), (0.938, 0.032, 0.036, 0.01, 12, 0.0), (0.944, 0.012, 0.014, 0.01, 4, 0.0)), 14 if n >= 36 else 8, 0.01, fio)
    if barba:
        for q in range(7): mecha(p, [((q - 3) * 0.012, 0.86 - 0.004 * abs(q - 3), 0.05 - 0.005 * abs(q - 3)), ((q - 3) * 0.013, 0.835, 0.06 - 0.005 * abs(q - 3)), ((q - 3) * 0.006, 0.8 + 0.006 * abs(q - 3), 0.056)], 0.009, fio, 5)
    if manto:
        niv = [(0.035, 0.172, 0.152, -0.014, 58, 0.055), (0.2, 0.15, 0.134, -0.012, 60, 0.055), (0.42, 0.128, 0.11, -0.01, 62, 0.04), (0.6, 0.119, 0.09, -0.008, 62, 0.02), (0.72, 0.123, 0.077, -0.006, 58, 0.0), (0.775, 0.108, 0.066, -0.004, 52, 0.0)]
        if veu: niv += [(0.812, 0.072, 0.06, -0.004, 52, 0.0), (0.85, 0.064, 0.063, 0.0, 50, 0.0), (0.89, 0.063, 0.064, 0.006, 46, 0.0), (0.93, 0.053, 0.056, 0.008, 34, 0.0), (0.953, 0.03, 0.034, 0.008, 14, 0.0), (0.958, 0.01, 0.012, 0.008, 4, 0.0)]
        else: niv += [(0.8, 0.06, 0.048, -0.004, 48, 0.0)]
        casca(p, niv, 20 if n >= 36 else 14, 0.009, manto, forro or manto, barra=barra)
    poses = {'bandeja': ((0.13, 0.615, 0.035), (0.07, 0.612, 0.118), (0.035, 0.612, 0.17), (0, 1, 0)), 'oracao': ((0.128, 0.625, 0.045), (0.035, 0.675, 0.118), (0.007, 0.735, 0.14), (-1, 0, 0)), 'abertos': ((0.135, 0.63, 0.03), (0.165, 0.56, 0.1), (0.182, 0.525, 0.145), (0, 0.6, 0.8)), 'segura': ((0.13, 0.62, 0.03), (0.06, 0.63, 0.115), (0.02, 0.645, 0.145), (0, 0.4, 1))}
    cotovelo, pulso, ponta, palma_ = poses[pose]
    for s in (-1, 1):
        e = lambda v: Vector((v[0] * s, v[1], v[2]))
        ombro, c, w = Vector((s * 0.085, 0.752, 0.0)), e(cotovelo), e(pulso)
        pele(p, seccoes([(ombro, 0.034, 0.03), (ombro.lerp(c, 0.55), 0.034, 0.034), (c, 0.036, 0.036), (c.lerp(w, 0.55), 0.034, 0.036), (c.lerp(w, 0.96), 0.03, 0.04)], 2), lambda i, k: barra if i == 7 and barra else (tunica or veste), 12 if n >= 36 else 8)
        crua.cano(p, [c.lerp(w, 0.85), w], [0.017, 0.0145], pele_, 8)
        mao(p, w, e(ponta), (palma_[0] * s, palma_[1], palma_[2]), 0.0165, pele_, lado=s, dedos=4 if n >= 36 else 2)


estilosCanteiro = {
    'tropical': dict(alto=('heliconia', 'hibisco'), meio=('hibisco', 'bromelia'), beira=('bromelia', 'geranio'), forro=('LeafMid', 'JungleGrass', 'BushGreen'), flor='BlossomPink', cores=(0, 1)),
    'praca': dict(alto=('rosa', 'agapanto'), meio=('margarida', 'rosa'), beira=('margarida', 'geranio'), forro=('LeafMid', 'BushGreen', 'LeafLight'), flor='White', cores=(0, 1, 2)),
    'resort': dict(alto=('hibisco', 'agapanto'), meio=('margarida', 'hibisco'), beira=('geranio', 'margarida'), forro=('LeafMid', 'LeafLight', 'JungleGrass'), flor='BlossomYellow', cores=(1, 0, 3)),
    'lavanda': dict(alto=('lavanda',), meio=('lavanda',), beira=('margarida',), forro=('Cactus', 'LeafMid', 'FrozenGrass'), flor='White', cores=(0, 1)),
    'tulipas': dict(alto=('tulipa',), meio=('tulipa',), beira=('tulipa',), forro=('LeafMid', 'LeafLight', 'BushGreen'), flor=None, cores=(0, 1, 2, 3), faixas=True),
    'sitio': dict(alto=('girassol', 'rosa'), meio=('margarida', 'geranio'), beira=('margarida', 'geranio'), forro=('LeafMid', 'CropGreen', 'LeafDark'), flor='BlossomYellow', cores=(0, 1, 2))}


def ateBorda(pol, x, z):
    perto = 1e9
    for (x0, z0), (x1, z1) in zip(pol, pol[1:] + pol[:1]):
        u, v = x1 - x0, z1 - z0
        t = max(0, min(1, ((x - x0) * u + (z - z0) * v) / max(1e-9, u * u + v * v)))
        perto = min(perto, math.hypot(x - x0 - u * t, z - z0 - v * t))
    return perto


def tampaDe(p, contornos, y, cor, em='k'):
    pts = [Vector((x, y, z)) for c in contornos for x, z in c]
    cam = p.camada(em)
    for t in tessellate_polygon([[Vector((x, z, 0)) for x, z in c] for c in contornos]):
        a, c, d = (pts[i] for i in t)
        n = (c - a).cross(d - a)
        if n.length < 1e-9: continue
        cam.face([a, c, d] if n.y > 0 else [a, d, c], cor)


@forma
def canteiro_de(p, contorno, estilo='praca', borda='pedra', h=0.22, larg=0.16, buraco=None, y=0.0, semente=1, cheio=1.0, terra='Soil', em='d', livre=()):
    e = estilosCanteiro[estilo] if isinstance(estilo, str) else estilo
    rng = random.Random(semente * 71 + 9)
    fora_ = horario(contorno)
    dentro_ = desloca(fora_, -larg) if borda else fora_
    if ateBorda(fora_, *dentro_[0]) > 0 and not dentro_de(fora_, *dentro_[0]): dentro_ = desloca(fora_, larg)
    solo = y + (h - 0.05 if borda else 0.03)
    if borda:
        cores = {'pedra': ('CastleStoneLight', 'CastleStone'), 'tijolo': ('Brick', 'TimberRed'), 'concreto': ('Concrete', 'ConcreteDark'), 'branco': ('EyeWhite', 'WinterShade'), 'madeira': ('PlankDark', 'WoodDark')}[borda]
        meio = lambda f: [(a[0] + (c[0] - a[0]) * f, a[1] + (c[1] - a[1]) * f) for a, c in zip(fora_, dentro_)]
        aba = [(a[0] - (c[0] - a[0]) * 0.16, a[1] - (c[1] - a[1]) * 0.16) for a, c in zip(fora_, dentro_)]
        perfil = [(fora_, y - 0.25), (fora_, y + h * 0.62), (aba, y + h * 0.66), (aba, y + h - 0.018), (meio(-0.02), y + h), (meio(0.9), y + h), (dentro_, y + h - 0.018), (dentro_, y - 0.02)]
        p.aneis([[(x, a, z) for x, z in c] for c, a in perfil], lambda i, k: cores[0] if i else cores[1], (False, False), True)
    buraco = horario(buraco) if buraco else None
    monte = desloca(dentro_, -0.3)
    if not dentro_de(dentro_, *monte[0]): monte = desloca(dentro_, 0.3)
    tampaDe(p, [dentro_] + ([buraco] if buraco else []), solo, terra)
    xs, zs = [q[0] for q in dentro_], [q[1] for q in dentro_]
    serve = lambda x, z, m: dentro_de(dentro_, x, z) and ateBorda(dentro_, x, z) > m and not (buraco and (dentro_de(buraco, x, z) or ateBorda(buraco, x, z) < m)) and all(math.hypot(x - a, z - c) > r for a, c, r in livre)
    postas = []

    def espalha(passo, margem, faz, cola=1.0):
        n = int((max(xs) - min(xs)) * (max(zs) - min(zs)) / (passo * passo) * 9 * cheio) + 30
        for _ in range(n):
            x, z = rng.uniform(min(xs), max(xs)), rng.uniform(min(zs), max(zs))
            if not serve(x, z, margem) or any(math.hypot(x - a, z - c) < (passo + s) / 2 * cola for a, c, s in postas): continue
            if faz(x, z, ateBorda(dentro_, x, z) if not buraco else min(ateBorda(dentro_, x, z), ateBorda(buraco, x, z))): postas.append((x, z, passo))

    def planta_(faixa):
        def faz(x, z, longe):
            if faixa == 'alto' and longe < 0.42: return False
            if faixa == 'meio' and longe < 0.2: return False
            grupo = e[faixa]
            v = ruido(x * 0.9 + semente, z * 0.9 - semente) + 0.5
            qual = grupo[int(max(0, min(0.999, v)) * len(grupo))]
            cor = e['cores'][int(((x if max(xs) - min(xs) > max(zs) - min(zs) else z) / 0.62 + 50 if e.get('faixas') else (ruido(x * 1.3 - semente, z * 1.3) + 0.5) * 2.99)) % len(e['cores'])]
            florDe(p, x, solo - 0.01, z, qual, cor, rng.uniform(0.95, 1.2), rng.randrange(9999), rng.uniform(0, 360), em)
            return True
        return faz
    if not e.get('faixas'): espalha(0.62, 0.3, planta_('alto'))
    espalha(0.27 if e.get('faixas') else 0.42, 0.12, planta_('meio'))
    espalha(0.34, 0.1, planta_('beira'))

    def forra(x, z, longe):
        forracao(p, x, solo - 0.012, z, rng.uniform(0.17, 0.22), e['forro'], e['flor'] if e['flor'] and rng.random() < 0.3 else None, rng.randrange(9999), em, 7)
        return True
    espalha(0.24, 0.09, forra, 0.72)


enraiza('p_coqueiro', 'bl_coqueiro', 'ic_coqueiro', 'pesca_coqueiro', 'p_arvore_rua', 'ic_arvore', 'ic_bananeira', 'mato_bananeira')
