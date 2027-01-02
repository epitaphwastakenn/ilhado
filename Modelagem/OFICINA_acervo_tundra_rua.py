from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma import pele as corpoPele, seccoes, corda, dentro, enraiza
from OFICINA_acervo_mecanica import lenho
from OFICINA_acervo_ferragem import tamborAco, farol, retrovisor
from OFICINA_acervo_tundra_neve import bolo_neve, lombada, monte_neve, pingentes, torrao
from OFICINA_acervo_tundra_casa import lenhaRachada, cachecol
from ABISMO_base import Bloco

__all__ = ['guirlanda', 'cerca_neve', 'pinheiro_neve', 'festao', 'esteiraNeve', 'lampada']
enraiza('tu_pinheiro', 'tu_pinheiro_luz')
coresLuz = ('TorchGlow', 'LightBladeRed', 'LightBladeGreen', 'LightBlade', 'BlossomYellow')


def lampada(p, x, y, z, cor, r=0.022, base='PineDark'):
    tor(p, [(r * 0.55, 0.0), (r * 0.6, -r * 0.9)], base, 6, (x, y, z), em='d')
    tor(p, [(r * 0.6, -r * 0.8), (r, -r * 1.7), (r * 0.7, -r * 2.7), (0.001, -r * 3.3)], cor, 7, (x, y, z), em='g')


def guirlanda(b, a, c, cai=0.35, passo=0.42, cores=('TorchGlow',), r=0.03, fio='PineDark'):
    def faz(p):
        A, C = Vector(a), Vector(c)
        n = max(3, round((C - A).length / passo))
        pts = [A.lerp(C, i / (n * 2)) - Vector((0, cai * 4 * (i / (n * 2)) * (1 - i / (n * 2)), 0)) for i in range(n * 2 + 1)]
        tubo(p, pts, 0.007, fio, 5)
        for i in range(n): lampada(p, *(pts[i * 2 + 1] + Vector((0, 0.004, 0))), cores[i % len(cores)], r)
    if isinstance(b, Bloco):
        with dentro(b) as p: faz(p)
    else: faz(b)


def ramo(p, base, d, comp, rng, cores=('PineDark', 'PineMid', 'PineLight'), em='k'):
    d = Vector(d).normalized()
    lado = d.cross(Vector((0.31, 0.92, 0.2))).normalized()
    nor = lado.cross(d)
    base = Vector(base)
    pts = [base - lado * comp * 0.1, base + d * comp * 0.5 - lado * comp * 0.17, base + d * comp, base + d * comp * 0.5 + lado * comp * 0.17, base + lado * comp * 0.1]
    cor = rng.choice(cores)
    meio = base + d * comp * 0.45 + nor * comp * 0.09
    for i in range(5):
        q = [pts[i], pts[(i + 1) % 5], meio]
        p.face(q, cor, em), p.face(q[::-1], cor, em)


def festao(b, pts, semente=1, r=0.07, lacos=True, luzes=True):
    def faz(p):
        rng = random.Random(semente)
        linha = spline(pts, 6)
        tubo(p, linha, r * 0.42, 'PineDark', 6)
        comp = sum((c - a).length for a, c in zip(linha, linha[1:]))
        n = max(4, round(comp / 0.026))
        for i in range(n):
            t = (i + 0.5) / n * (len(linha) - 1)
            k = min(len(linha) - 2, int(t))
            q, d = linha[k].lerp(linha[k + 1], t - k), (linha[k + 1] - linha[k]).normalized()
            for _ in range(3):
                v = Vector((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-0.2, 1)))
                v = (v - d * v.dot(d)).normalized()
                ramo(p, q + v * r * 0.25, v + d * rng.uniform(-0.5, 0.8), r * rng.uniform(1.0, 1.4), rng)
            if luzes and i % 9 == 0: lampada(p, *(q + Vector((0, -r * 0.4, r * 0.6))), 'TorchGlow', 0.012)
            if i % 14 == 6: bolha(p, tuple(q + Vector((0, -r * 0.2, r * 0.7))), 0.02, 'HullRed', 7, 5)
        if lacos:
            for q in (linha[0], linha[-1]): lacoFita(p, q.x, q.y, q.z + r * 0.6)
    if isinstance(b, Bloco):
        with dentro(b) as p: faz(p)
    else: faz(b)


def lacoFita(p, x, y, z, s=1.0, cor='HullRed'):
    for l in (-1, 1):
        tubo(p, [Vector((x, y, z)) + Vector(q) * s for q in ((0, 0, 0), (l * 0.07, 0.05, 0.02), (l * 0.12, 0.02, 0.02), (l * 0.08, -0.025, 0.02), (0, 0, 0.0))], [0.012, 0.026, 0.03, 0.026, 0.012], cor, 6, achata=0.5)
        varreFina(p, [Vector((x, y, z)) + Vector(q) * s for q in ((0, 0, 0), (l * 0.03, -0.07, 0.015), (l * 0.055, -0.16, 0.01))], 0.036, 0.008, cor, (1, 0, 0))
    bolha(p, (x, y, z + 0.012), 0.022 * s, cor, 8, 5)


def pinheiro_neve(b, x, y, z, h=3.2, r=1.1, semente=1, neve=0.8, luzes=0, estrela=False, enfeite=False):
    def faz(p):
        rng = random.Random(semente * 17)
        tor(p, [(r * 0.13, -0.12), (r * 0.1, 0.1), (r * 0.06, h * 0.5), (0.01, h * 0.96)], 'BarkDark', 8, (x, y, z))
        camadas = max(5, round(h / 0.42))
        for k in range(camadas):
            t = k / camadas
            y0, R = y + h * (0.1 + 0.84 * t), r * (1 - t) ** 0.85 + 0.05
            alto, n, gira = h * 0.84 / camadas * 1.9, max(7, round(15 * (1 - t * 0.55))) * 2, rng.uniform(0, 3)
            raio = [R * ((1.0 if i % 2 == 0 else 0.72) + rng.uniform(-0.08, 0.08)) for i in range(n)]
            pt = lambda i, f, dy: (x + math.cos(math.tau * i / n + gira) * raio[i] * f, y0 + dy, z + math.sin(math.tau * i / n + gira) * raio[i] * f)
            queda = [-0.16 * R if i % 2 == 0 else 0.03 * R for i in range(n)]
            topo_ = min(alto, y + h - y0)
            p.aneis([[pt(i, 0.1, topo_ * 0.35) for i in range(n)], [pt(i, 0.8, queda[i] * 0.6 - 0.02) for i in range(n)], [pt(i, 1.0, queda[i]) for i in range(n)], [pt(i, 0.55, topo_ * 0.42) for i in range(n)], [pt(i, 0.05, topo_) for i in range(n)]], lambda a, i, k=k: 'PineDark' if a < 2 else ('PineMid', 'PineLight', 'PineMid')[(i // 2 + k) % 3] if a == 2 else 'PineMid', liso=False)
            if neve > 0:
                f = [neve * (0.92 if i % 2 == 0 else 1.02) * rng.uniform(0.86, 1.04) for i in range(n)]
                g = 0.05 + 0.03 * R
                p.aneis([[pt(i, f[i], queda[i] * f[i] ** 2 + topo_ * 0.42 * max(0, 1 - f[i]) / 0.45 - 0.01) for i in range(n)], [pt(i, f[i] * 0.94, queda[i] * f[i] ** 2 + topo_ * 0.42 * max(0, 1 - f[i] * 0.94) / 0.45 + g * 0.8) for i in range(n)], [pt(i, 0.52, topo_ * 0.45 + g) for i in range(n)], [pt(i, 0.04, topo_ + g * 0.6) for i in range(n)]], 'Snow', liso=True)
            if luzes:
                for i in range(0, n, 2):
                    if rng.random() < luzes: lampada(p, *pt(i, 0.99, queda[i] + 0.0), coresLuz[(i // 2 + k) % 5], 0.026)
            if enfeite:
                for i in range(1, n, 4):
                    q = pt(i, 0.98, queda[i] - 0.05)
                    bolha(p, q, 0.055, ('HullRed', 'AgedGold', 'EyeWhite')[(i // 4 + k) % 3], 9, 6)
                    tor(p, [(0.012, 0.05), (0.012, 0.07)], 'AgedGold', 6, q, em='d')
        if estrela:
            pts = [(x + math.sin(math.tau * i / 10) * (0.17 if i % 2 == 0 else 0.07), y + h + 0.1 + math.cos(math.tau * i / 10) * (0.17 if i % 2 == 0 else 0.07)) for i in range(10)]
            for s in (-1, 1):
                for i in range(10):
                    q = [(*pts[i], z), (*pts[(i + 1) % 10], z), (x, y + h + 0.1, z + s * 0.05)]
                    p.face(q if s < 0 else q[::-1], 'Gold', 'g')
    if isinstance(b, Bloco):
        with dentro(b) as p: faz(p)
        b.solido(x - r * 0.12, y, z - r * 0.12, x + r * 0.12, y + min(2.4, h), z + r * 0.12)
    else: faz(b)


@fino('tu_pinheiro', 2.5, 2.5, 3.6, 'pinheiro nevado', fora=True, variantes=2, solido=[(-0.16, 0, -0.16, 0.16, 2.4, 0.16)], pegada=(-0.5, 0, -0.5, 0.5, 2.4, 0.5))
def tuPinheiro(p, rng, i=0): pinheiro_neve(p, 0, 0, 0, 3.45, 1.12, 3 + i * 4)


@fino('tu_pinheiro_luz', 3.0, 3.0, 5.5, 'pinheiro de praca com luzes, bolas e estrela', fora=True, luz=(0, 3.0, 0), brilho=('TorchGlow', 11.0, 2.4), solido=[(-0.25, 0, -0.25, 0.25, 2.6, 0.25)], pegada=(-0.9, 0, -0.9, 0.9, 2.6, 0.9))
def tuPinheiroLuz(p, rng, i=0): pinheiro_neve(p, 0, 0, 0, 5.1, 1.35, 5, 0.6, 0.5, True, True)


@fino('tu_poste', 0.62, 0.62, 3.5, 'poste de ferro com lanterna acesa, neve no topo e pingentes; op lado nao tem', fora=True, luz=(0, 2.95, 0), brilho=('TorchGlow', 11.0, 2.4), solido=[(-0.14, 0, -0.14, 0.14, 3.0, 0.14)], pegada=(-0.22, 0, -0.22, 0.22, 3.4, 0.22))
def tuPoste(p, rng, i=0):
    F, V = 'PineDark', 'TrinitDark'
    tor(p, [(0.2, 0), (0.2, 0.06), (0.17, 0.09), (0.16, 0.16), (0.11, 0.24), (0.1, 0.52), (0.13, 0.55), (0.13, 0.59), (0.075, 0.64), (0.058, 0.9), (0.05, 2.35), (0.075, 2.37), (0.08, 2.42), (0.05, 2.45), (0.045, 2.56), (0.1, 2.62), (0.12, 2.66)], F, 16)
    for k in range(8):
        a = math.tau * k / 8
        ripa(p, (math.cos(a) * 0.102, 0.27, math.sin(a) * 0.102), (math.cos(a) * 0.1, 0.5, math.sin(a) * 0.1), 0.02, 0.02, V, 0.004)
    for s in (-1, 1):
        tubo(p, spline([(0, 2.28, 0), (s * 0.12, 2.3, 0), (s * 0.24, 2.36, 0), (s * 0.27, 2.45, 0), (s * 0.21, 2.49, 0), (s * 0.17, 2.44, 0)], 3), 0.014, F, 7)
    ring = lambda r, y: [(math.cos(math.tau * (k + 0.5) / 6) * r, y, math.sin(math.tau * (k + 0.5) / 6) * r) for k in range(6)]
    p.aneis([ring(0.12, 2.655), ring(0.15, 2.675), ring(0.15, 2.7), ring(0.12, 2.7)], F, liso=False)
    p.aneis([ring(0.122, 2.7), ring(0.205, 3.09)], 'PlasterPeach', em='g', liso=False)
    for k in range(6):
        a = math.tau * (k + 0.5) / 6
        ripa(p, (math.cos(a) * 0.128, 2.69, math.sin(a) * 0.128), (math.cos(a) * 0.213, 3.1, math.sin(a) * 0.213), 0.02, 0.02, F, 0.004)
    p.aneis([ring(0.2, 3.08), ring(0.245, 3.09), ring(0.25, 3.12), ring(0.15, 3.24), ring(0.06, 3.3), ring(0.05, 3.34)], F, liso=False)
    p.aneis([ring(0.262, 3.115), ring(0.275, 3.14), ring(0.22, 3.23), ring(0.12, 3.35), ring(0.03, 3.41)], 'Snow', liso=True)
    tor(p, [(0.02, 3.38), (0.032, 3.42), (0.02, 3.46), (0.002, 3.5)], F, 9)
    for k in (0, 1, 3, 4):
        a = math.tau * (k + 0.5 + rng.uniform(-0.2, 0.2)) / 6
        q = (math.cos(a) * 0.245, 3.1, math.sin(a) * 0.245)
        tor(p, [(0.0005, -rng.uniform(0.09, 0.2)), (0.007, -0.05), (0.013, 0.01)], 'GlacierIce', 6, q, em='d')
    bolo_neve(p, 0, 0.0, 0, 0.56, 0.56, 0.11, semente=3, redondo=True, n=16, fundo=0.0, aba=0.0)


@fino('tu_banco', 1.75, 0.72, 1.02, 'banco de praca de ferro e madeira com neve no encosto e meio assento limpo', fora=True, familia='assento', frente=0.6)
def tuBanco(p, rng, i=0):
    F = 'PineDark'
    for s in (-1, 1):
        x = s * 0.7
        varreFina(p, spline([(x, 0.02, 0.27), (x, 0.08, 0.24), (x, 0.3, 0.2), (x, 0.42, 0.24)], 4), 0.04, 0.045, F, (1, 0, 0))
        varreFina(p, spline([(x, 0.02, -0.29), (x, 0.1, -0.24), (x, 0.4, -0.19), (x, 0.65, -0.24), (x, 0.92, -0.31)], 4), 0.04, 0.045, F, (1, 0, 0))
        ripa(p, (x, 0.41, -0.21), (x, 0.41, 0.26), 0.04, 0.04, F, 0.006)
        varreFina(p, spline([(x, 0.62, -0.25), (x, 0.655, -0.05), (x, 0.645, 0.15), (x, 0.59, 0.25), (x, 0.42, 0.24)], 4), 0.045, 0.03, F, (1, 0, 0))
        aro(p, (x, 0.525, 0.02), 0.075, 0.012, F, 'x', 14, 6)
        for z in (0.28, -0.3): cx(p, x - 0.04, 0, z - 0.05, x + 0.04, 0.025, z + 0.05, F, 0.006)
    for k in range(5): ripa(p, (-0.82, 0.445 - 0.008 * abs(k - 2), -0.17 + k * 0.095), (0.82, 0.445 - 0.008 * abs(k - 2), -0.17 + k * 0.095), 0.08, 0.03, ('PlankLight', 'PlankDark')[k % 2], 0.007)
    for k in range(4):
        t = k / 3
        ripa(p, (-0.82, 0.56 + t * 0.32, -0.2 - t * 0.075), (0.82, 0.56 + t * 0.32, -0.2 - t * 0.075), 0.03, 0.085, ('PlankDark', 'PlankLight')[k % 2], 0.007)
    lombada(p, [(-0.83, 0.92, -0.285), (0.83, 0.92, -0.285)], 0.05, 0.075, 3, abas=0.025, passo=0.2)
    bolo_neve(p, -0.5, 0.455, 0.0, 0.62, 0.42, 0.13, semente=5, n=20, fundo=0.02)
    lombada(p, [(0.7, 0.66, -0.2), (0.7, 0.665, 0.14)], 0.035, 0.04, 4, abas=0.012, passo=0.12)
    lombada(p, [(-0.7, 0.66, -0.2), (-0.7, 0.665, 0.14)], 0.035, 0.05, 5, abas=0.012, passo=0.12)


def moirao(p, x, y, z, h, rng, r=0.065):
    n = 9
    sul = [1 + rng.uniform(-0.08, 0.08) for _ in range(n)]
    anel = lambda yy, f: [(x + math.cos(math.tau * k / n) * r * f * sul[k], y + yy, z + math.sin(math.tau * k / n) * r * f * sul[k]) for k in range(n)]
    p.aneis([anel(-0.25, 1.05), anel(0, 1.05), anel(h * 0.6, 0.97), anel(h, 0.93), anel(h + 0.012, 0.8)], lambda a, k: 'LogEnd' if a > 2 else 'BarkGray' if k % 3 else 'DeadWood')
    bolo_neve(p, x, y + h + 0.005, z, r * 1.9, r * 1.9, 0.1, semente=rng.randrange(99), redondo=True, n=10, aba=0.02, fundo=0.015)


def cerca_neve(b, pts, solo=None, alto=1.05, vao=2.0, semente=1, travessas=2, vaos=()):
    solo = solo or (lambda x, z: 0.0)
    rng = random.Random(semente)
    pts = [Vector((q[0], 0, q[-1])) for q in pts]
    postes = [pts[0]]
    for a, c in zip(pts, pts[1:]):
        n = max(1, round((c - a).length / vao))
        postes += [a.lerp(c, i / n) for i in range(1, n + 1)]
    for q in postes: q.y = solo(q.x, q.z)

    def faz(p):
        aberto = [any(math.hypot((a.x + c.x) / 2 - x, (a.z + c.z) / 2 - z) < r for x, z, r in vaos) for a, c in zip(postes, postes[1:])]
        for i, q in enumerate(postes):
            if (i == 0 or aberto[i - 1]) and (i == len(postes) - 1 or aberto[i]): continue
            moirao(p, q.x, q.y, q.z, alto + rng.uniform(-0.03, 0.05), rng)
        for (a, c), falta in zip(zip(postes, postes[1:]), aberto):
            if falta: continue
            for k in range(travessas):
                y = alto * (0.86 if k == 0 else 0.86 - 0.42 * k / max(1, travessas - 1))
                q0, q1 = a + Vector((0, y + rng.uniform(-0.03, 0.03), 0)), c + Vector((0, y + rng.uniform(-0.03, 0.03), 0))
                tubo(p, [q0, q0.lerp(q1, 0.5) - Vector((0, 0.015, 0)), q1], [0.042, 0.047, 0.04], rng.choice(('BarkGray', 'DeadWood', 'BarkLight')), 7)
                e = (q1 - q0).normalized() * 0.09
                lombada(p, [q0 + e + Vector((0, 0.028, 0)), q0.lerp(q1, 0.5) + Vector((0, 0.016, 0)), q1 - e + Vector((0, 0.028, 0))], 0.055, 0.075 if k == 0 else 0.045, semente + k, abas=0.008, passo=0.5)
    if isinstance(b, Bloco):
        with dentro(b) as p: faz(p)
        for a, c in zip(postes, postes[1:]):
            if any(math.hypot((a.x + c.x) / 2 - x, (a.z + c.z) / 2 - z) < r for x, z, r in vaos): continue
            d = Vector((c.z - a.z, 0, a.x - c.x)).normalized() * 0.07
            b.casco([q + d * s + Vector((0, h, 0)) for q in (a, c) for s in (-1, 1) for h in (-0.2, alto)])
    else: faz(b)


@fino('tu_cerca', 2.2, 0.26, 1.3, 'um vao de cerca de tronco com neve (em linha use cerca_neve)', fora=True)
def tuCerca(p, rng, i=0):
    for x in (-1, 1):
        with p.frame(0, 0, 0): pass
    cerca_neve(p, [(-1.0, 0), (1.0, 0)], None, 1.05)
    for em in (p.k, p.d):
        for v in em.bm.verts: v.co.y = max(0.0, v.co.y)


@fino('tu_placa', 1.25, 0.4, 2.45, 'poste de setas de madeira com neve; texto pela op textos=(cima, meio, baixo)', fora=True, solido=[(-0.09, 0, -0.09, 0.09, 2.3, 0.09)], pegada=(-0.2, 0, -0.2, 0.2, 2.3, 0.2))
def tuPlaca(p, rng, i=0, textos=('PEDRA FRIA', 'ANTENAS', 'VOLTE CEDO')):
    lenho(p, (0, 0.016, 0), (0, 2.28, 0), 0.075, 'BarkGray', r1=0.06, lados=10, seed=4, nos=2)
    bolo_neve(p, 0, 2.28, 0, 0.13, 0.13, 0.13, semente=3, redondo=True, n=10, aba=0.025)
    for k, txt in enumerate(textos[:3]):
        y, s, cor = 1.95 - k * 0.34, (1, -1, 1)[k], ('PlankLight', 'PlankDark', 'LogLight')[k]
        q = [(-0.5, -0.12), (0.4, -0.125), (0.56, 0.0), (0.4, 0.125), (-0.5, 0.12), (-0.46, 0.0)]
        q = [(u * s, v) for u, v in q]
        if s < 0: q = q[::-1]
        g = (3, -4, 2)[k]
        with p.frame(0, y, 0.062, 0, 0, g):
            laminaFina(p, q, 0.036, cor, lambda u, v, t: (u, v, t), 0.008)
            letreiro(p, txt, (0.0, 0, 0.0385), 0.105, 'EyeWhite' if k == 1 else 'RootDark', em='d', largura=0.72)
            for v in (-0.05, 0.05): prego(p, 0.0, v * 1.8, 0.036, 0.011, 'SteelGrayDark')
            lombada(p, [(-0.47, 0.112, 0.018), (0.38, 0.115, 0.018)], 0.036, 0.055, 2 + k, abas=0.014, passo=0.25)


@fino('tu_arvore_luz', 3.8, 3.8, 4.6, 'arvore de inverno sem folha, com neve nos galhos e luzinhas quentes', fora=True, luz=(0, 2.6, 0), brilho=('TorchGlow', 12.0, 2.2), solido=[(-0.2, 0, -0.2, 0.2, 2.4, 0.2)], pegada=(-0.35, 0, -0.35, 0.35, 2.2, 0.35))
def tuArvoreLuz(p, rng, i=0):
    luzes = []

    def galho(a, d, comp, r, nivel):
        pts, q = [a], a
        for k in range(4):
            d = (d + Vector((rng.uniform(-0.22, 0.22), rng.uniform(-0.05, 0.2), rng.uniform(-0.22, 0.22)))).normalized()
            q = q + d * comp / 4
            q = Vector((max(-1.8, min(1.8, q.x)), min(4.45, q.y), max(-1.8, min(1.8, q.z))))
            pts.append(q)
        rs = [r, r * 0.88, r * 0.76, r * 0.64, r * 0.5 if nivel < 3 else 0.004]
        tubo(p, pts, rs, 'BarkDark' if nivel < 2 else 'RootDark', 9 if nivel == 0 else 7 if nivel == 1 else 5)
        if nivel in (1, 2):
            for u, v, ru in ((pts[1], pts[2], rs[1]), (pts[2], pts[3], rs[2])):
                if abs((v - u).normalized().y) < 0.82: lombada(p, [u + Vector((0, ru * 0.75, 0)), v + Vector((0, ru * 0.7, 0))], ru * 1.3, ru * 0.9 + 0.012, nivel + len(luzes), abas=0.006, passo=0.3, em='k' if nivel == 1 else 'd')
        if nivel: luzes.extend(pts[1:])
        if nivel >= 3: return
        n = (6, 3, 2)[nivel]
        for k in range(n):
            t = 1 if k == 0 and nivel else rng.uniform(0.55, 1.0) if nivel else 0.72 + 0.28 * k / (n - 1)
            w = t * 4
            j = min(3, int(w))
            b0 = pts[j].lerp(pts[j + 1], w - j)
            g = math.tau * (k + rng.uniform(-0.2, 0.2)) / n + nivel
            lado = Vector((math.cos(g), 0, math.sin(g)))
            abre = (0.85, 0.75, 0.7)[nivel]
            galho(b0, (d * (1 - abre * 0.45) + lado * abre + Vector((0, 0.28, 0))).normalized(), comp * (0.72, 0.62, 0.55)[nivel] * rng.uniform(0.85, 1.1), rs[min(4, j + 1)] * (0.66 if nivel == 0 else 0.72), nivel + 1)
    galho(Vector((0, 0.05, 0)), Vector((0.03, 1, 0.02)), 2.0, 0.15, 0)
    tor(p, [(0.25, 0), (0.19, 0.08), (0.155, 0.25), (0.14, 0.4)], 'BarkDark', 10)
    for k in range(40):
        t = k / 40
        a, r = t * math.tau * 9, 0.158 - 0.045 * t
        if k % 2 == 0: lampada(p, math.cos(a) * r, 0.5 + t * 1.3, math.sin(a) * r, 'TorchGlow', 0.013)
    tubo(p, [(math.cos(t / 60 * math.tau * 9) * (0.153 - 0.045 * t / 60), 0.5 + t / 60 * 1.3, math.sin(t / 60 * math.tau * 9) * (0.153 - 0.045 * t / 60)) for t in range(61)], 0.005, 'PineDark', 4, em='d')
    for k, q in enumerate(luzes):
        if k % 2 == 0: lampada(p, q.x, q.y - 0.01, q.z, 'TorchGlow', 0.02)
    bolo_neve(p, 0, 0, 0, 0.9, 0.9, 0.13, semente=4, redondo=True, n=18, fundo=0.0, aba=0.0)


@fino('tu_boneco', 1.58, 1.34, 1.92, 'boneco de neve: 0 com gorro e vassoura, 1 disfarcado de capanga (chapeu, gravata, charuto de cenoura)', fora=True, variantes=2)
def tuBoneco(p, rng, i=0):
    def bolaNeve(y, r, achata=0.93):
        n, m = 18, 10
        linhas = [[(math.cos(math.tau * k / n) * math.cos(a) * r * (1 + 0.025 * math.sin(k * 2.1 + q)), max(0.0, y + math.sin(a) * r * achata), math.sin(math.tau * k / n) * math.cos(a) * r * (1 + 0.025 * math.sin(k * 1.7 + q * 2))) for k in range(n)] for q, a in ((q, math.radians(-88 + 176 * q / m)) for q in range(m + 1))]
        p.aneis(linhas, 'Snow', liso=True)
    bolaNeve(0.36, 0.46), bolaNeve(0.95, 0.335), bolaNeve(1.4, 0.235, 1.0)
    monte_neve(p, 0, 0, 0, 0.62, 0.12, 3, 1.0, enterra=0.0, n=18)
    z = lambda y, r, c: math.sqrt(max(0.0, r * r - (y - c) ** 2))
    for s in (-1, 1): bolha(p, (s * 0.085, 1.46, 0.212), 0.026, 'EyeBlack', 8, 6, liso=False)
    tubo(p, [(0, 1.4, 0.2), (0.01, 1.395, 0.32), (0.02, 1.38, 0.44)], [0.036, 0.024, 0.003], 'AirlinerOrange', 9)
    for k in range(5):
        a = math.radians(-42 + k * 21)
        bolha(p, (math.sin(a) * 0.125, 1.335 - math.cos(a) * 0.045 + (0.02 if i else 0), 0.198 + 0.01 * math.cos(a)), 0.0135, 'EyeBlack', 6, 5, liso=False)
    for y in (0.82, 0.96, 1.09): bolha(p, (0, y, z(y, 0.335, 0.95) + 0.005), 0.025, 'EyeBlack', 8, 5, liso=False)
    for s in (-1, 1):
        q = [(s * 0.27, 1.04, 0.05), (s * 0.48, 1.12 + (0.05 if s > 0 else -0.12), 0.08), (s * 0.68, 1.22 + (0.1 if s > 0 else -0.3), 0.14)]
        tubo(p, q, [0.021, 0.017, 0.012], 'BarkDark', 7)
        for d in ((0.06, 0.07, 0.02), (0.075, 0.0, 0.03), (0.02, 0.08, -0.03)): tubo(p, [q[2], (q[2][0] + s * d[0], q[2][1] + d[1], q[2][2] + d[2])], [0.011, 0.004], 'BarkDark', 5)
    if i == 0:
        aro(p, (0, 1.2, 0), 0.215, 0.05, 'HullRed', 'y', 20, 8)
        cachecol(p, 0.1, 1.21, 0.225, ('HullRed', 'CharFur'), 0.42)
        tor(p, [(0.225, 1.5), (0.24, 1.52), (0.235, 1.6), (0.19, 1.7), (0.1, 1.76), (0.02, 1.775)], 'PineMid', 18)
        tor(p, [(0.232, 1.49), (0.262, 1.505), (0.262, 1.56), (0.236, 1.575)], 'CharFur', 18)
        bolha(p, (0, 1.805, 0), 0.055, 'CharFur', 10, 7)
        tubo(p, [(-0.7, 0.02, 0.18), (-0.66, 1.5, 0.12)], 0.015, 'LogLight', 7)
        tor(p, [(0.1, 0.0), (0.09, 0.04), (0.035, 0.26), (0.02, 0.3)], 'HayDark', 11, (-0.7, 0, 0.18), liso=False)
        tor(p, [(0.05, 0.19), (0.044, 0.215)], 'HullRed', 11, (-0.697, 0, 0.18), tampas=(False, False))
    else:
        tor(p, [(0.36, 1.57), (0.365, 1.58), (0.2, 1.6), (0.195, 1.575)], 'CharStrap', 24)
        tor(p, [(0.205, 1.585), (0.207, 1.66)], 'HullRed', 24)
        tor(p, [(0.2, 1.65), (0.2, 1.74), (0.175, 1.79), (0.1, 1.77), (0.01, 1.755)], 'CharStrap', 24)
        for s in (-1, 1): laminaFina(p, [(0, 1.17), (s * 0.13, 1.22), (s * 0.13, 1.11)][::s], 0.03, 'HullRed', lambda u, v, t: (u, v, 0.225 + t), 0.008)
        bolha(p, (0, 1.166, 0.25), 0.028, 'HullRed', 8, 6)
        tubo(p, [(0.05, 1.31, 0.21), (0.13, 1.3, 0.34)], [0.013, 0.015], 'CharLeatherDark', 8)
        tubo(p, [(0.13, 1.3, 0.34), (0.137, 1.299, 0.351)], [0.014, 0.009], 'Ember', 8, em='g')
        for s in (-1, 1):
            tor(p, [(0.05, 0), (0.05, 0.012)], 'CharStrap', 14, (s * 0.085, 1.462, 0.232), 'z')
        ripa(p, (-0.04, 1.47, 0.24), (0.04, 1.47, 0.24), 0.012, 0.012, 'CharStrap', 0.003)
        bolo_neve(p, 0, 1.77, 0, 0.27, 0.27, 0.06, semente=2, redondo=True, n=14, aba=0)


def esteiraNeve(p, x, z0, z1, y0, y1, w, cor='CharStrap', dentes=None, rodas=4, cubo='WolfGray'):
    r, m = (y1 - y0) / 2, (y0 + y1) / 2
    volta = [(z1 - r + math.sin(math.pi * k / 8) * r, m + math.cos(math.pi * k / 8) * r) for k in range(9)] + [(z0 + r - math.sin(math.pi * k / 8) * r, m - math.cos(math.pi * k / 8) * r) for k in range(9)]
    f = (r - 0.03) / r
    dentro_ = [((z0 + z1) / 2 + (z - (z0 + z1) / 2) * (1 - 0.06 / (z1 - z0)), m + (y - m) * f) for z, y in volta]
    linhas = [[(x + s * w / 2, y, z) for z, y in q] for q, s in ((dentro_, -1), (volta, -1), (volta, 1), (dentro_, 1))]
    p.laco(linhas, cor)
    comp = [0.0]
    for a, c in zip(volta, volta[1:] + volta[:1]): comp.append(comp[-1] + math.dist(a, c))
    n = dentes or round(comp[-1] / 0.11)
    for k in range(n):
        alvo = comp[-1] * k / n
        j = next(q for q in range(len(volta)) if comp[q + 1] >= alvo - 1e-9)
        a, c = volta[j], volta[(j + 1) % len(volta)]
        t = (alvo - comp[j]) / max(1e-6, comp[j + 1] - comp[j])
        z, y = a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t
        with p.frame(x, y, z, 0, -math.degrees(math.atan2(c[1] - a[1], c[0] - a[0]))): cx(p, -w / 2 - 0.004, -0.016, -0.014, w / 2 + 0.004, 0.016, 0.014, cor, 0.003)
    for k in range(rodas):
        z = z0 + r + (z1 - z0 - 2 * r) * k / (rodas - 1)
        rr = r - 0.035 if k in (0, rodas - 1) else r * 0.62
        y = m if k in (0, rodas - 1) else y0 + 0.032 + rr
        tor(p, [(rr, -w / 2 + 0.01), (rr, w / 2 - 0.01)], 'Rubber', 14, (x, y, z), 'x')
        for s in (-1, 1): tor(p, [(rr * 0.72, 0), (rr * 0.66, 0.012), (rr * 0.2, 0.012), (rr * 0.16, 0.03), (0.005, 0.032)] if s > 0 else [(0.005, -0.032), (rr * 0.16, -0.03), (rr * 0.2, -0.012), (rr * 0.66, -0.012), (rr * 0.72, 0)], cubo, 14, (x + s * (w / 2 - 0.012), y, z), 'x')


@fino('tu_moto_neve', 1.2, 2.85, 1.35, 'moto de neve parada, com esquis, esteira, farol e neve no banco; frente em +z', fora=True, variantes=2, solido=[(-0.35, 0, -1.3, 0.35, 0.95, 0.9)])
def tuMotoNeve(p, rng, i=0):
    cor, faixa = (('HullRed', 'EyeWhite'), ('AirlinerOrange', 'CharStrap'))[i]
    esteiraNeve(p, 0, -1.33, 0.1, 0.018, 0.34, 0.38)
    secao = lambda z, w, y0, y1, e=2.6: [(math.copysign(abs(math.cos(a)) ** (2 / e), math.cos(a)) * w, (y0 + y1) / 2 + math.copysign(abs(math.sin(a)) ** (2 / e), math.sin(a)) * (y1 - y0) / 2, z) for a in (math.tau * k / 20 for k in range(20))]
    casco = [secao(-0.45, 0.2, 0.3, 0.52), secao(-0.25, 0.25, 0.28, 0.66), secao(0.0, 0.3, 0.24, 0.82), secao(0.3, 0.34, 0.2, 0.88), secao(0.62, 0.34, 0.2, 0.8), secao(0.9, 0.29, 0.24, 0.66), secao(1.08, 0.2, 0.3, 0.52), secao(1.15, 0.1, 0.36, 0.45)]
    p.aneis(casco, lambda a, k: faixa if k in (2, 7) else 'CharStrap' if 11 <= k <= 18 else cor, liso=True)
    corpoPele(p, seccoes([((0, 0.47, -1.3), 0.16, 0.05, 0.06), ((0, 0.52, -1.22), 0.2, 0.09, 0.12), ((0, 0.55, -0.85), 0.19, 0.1, 0.16), ((0, 0.56, -0.5), 0.17, 0.09, 0.16), ((0, 0.62, -0.2), 0.14, 0.1, 0.16), ((0, 0.7, -0.05), 0.1, 0.08, 0.12)], 2), 'Rubber', 14, quina=2.8)
    for s in (-1, 1):
        varreFina(p, spline([(s * 0.18, 0.4, -1.3), (s * 0.23, 0.39, -0.9), (s * 0.25, 0.38, -0.4)], 3), 0.03, 0.09, cor, (1, 0, 0))
        cx(p, s * 0.2, 0.2, -0.62, s * 0.4, 0.225, 0.12, 'CharStrap', 0.006)
        for k in range(5): cx(p, s * 0.23, 0.224, -0.56 + k * 0.13, s * 0.39, 0.236, -0.52 + k * 0.13, 'SteelGrayDark', 0.002, 'd')
        with p.frame(s * 0.44, 0, 0):
            pts = spline([(0, 0.035, 0.35), (0, 0.02, 0.6), (0, 0.022, 1.0), (0, 0.06, 1.25), (0, 0.17, 1.4)], 4)
            varreFina(p, pts, 0.15, 0.024, cor, (1, 0, 0))
            varreFina(p, [q - Vector((0, 0.012, 0)) for q in pts], 0.02, 0.016, 'SteelGrayDark', (1, 0, 0), r=0.003)
            tubo(p, spline([(-0.03, 0.045, 0.98), (-0.03, 0.15, 1.14), (-0.03, 0.24, 1.3), (0, 0.23, 1.4), (0.03, 0.24, 1.3), (0.03, 0.15, 1.14), (0.03, 0.045, 0.98)], 3), 0.011, 'CharStrap', 6)
            cx(p, -0.035, 0.03, 0.68, 0.035, 0.12, 0.84, 'SteelGrayDark', 0.01)
        tubo(p, [(s * 0.44, 0.1, 0.76), (s * 0.4, 0.42, 0.7)], 0.022, 'SteelGrayLight', 9)
        for y0, y1 in ((0.14, 0.28), (0.36, 0.42)): tubo(p, [(s * 0.43, y0, 0.76), (s * 0.24, y1, 0.62)], 0.016, 'CharStrap', 7)
        tubo(p, [(s * 0.41, 0.2 + k * 0.012, 0.735) for k in range(2)], 0.03, cor, 9)
        for k in range(5): aro(p, (s * 0.415 - s * k * 0.003, 0.2 + k * 0.032, 0.742 - k * 0.006), 0.034, 0.006, cor, 'y', 12, 5, em='d')
        with p.frame(s * 0.15, 0.665, 0.955, s * 16, -28): macio(p, -0.07, -0.035, -0.02, 0.07, 0.035, 0.03, 'Flash', 0.025, 0.012, eixo='z', em='g')
        for k in range(3): cx(p, s * (0.335 - 0.002 * k), 0.44 + k * 0.05, 0.36, s * 0.346, 0.465 + k * 0.05, 0.56, 'CharStrap', 0.003, 'd')
    para = [[(math.sin(math.radians(g)) * r, y, zc + math.cos(math.radians(g)) * r * 0.62) for g in (-62, -40, -20, 0, 20, 40, 62)] for r, y, zc in ((0.3, 0.8, 0.36), (0.29, 0.94, 0.27), (0.26, 1.06, 0.2), (0.21, 1.14, 0.16))]
    pele(p, para, 'VisorGlass', 0.01)
    tubo(p, [(0, 0.76, 0.12), (0, 0.98, -0.02)], 0.03, 'CharStrap', 9)
    tubo(p, spline([(-0.36, 1.0, -0.16), (-0.2, 1.02, -0.06), (0, 1.0, -0.02), (0.2, 1.02, -0.06), (0.36, 1.0, -0.16)], 3), 0.015, 'SteelGrayDark', 8)
    for s in (-1, 1):
        tubo(p, [(s * 0.25, 1.016, -0.095), (s * 0.375, 0.998, -0.17)], 0.023, 'Rubber', 9)
        tubo(p, [(s * 0.24, 1.0, -0.06), (s * 0.35, 0.985, -0.115)], 0.006, 'SteelGrayLight', 6)
    macio(p, -0.075, 0.99, -0.06, 0.075, 1.04, 0.03, 'CharStrap', 0.02, 0.012)
    macio(p, -0.12, 0.44, -1.375, 0.12, 0.5, -1.32, 'LightBladeRed', 0.02, 0.01, em='g')
    tubo(p, [(-0.16, 0.42, -1.3), (-0.16, 0.42, -1.4), (0.16, 0.42, -1.4), (0.16, 0.42, -1.3)], 0.013, 'SteelGrayDark', 7, 0.04)
    bolo_neve(p, 0, 0.635, -0.92, 0.3, 0.62, 0.09, semente=6, n=20, sag=0.03, fundo=0.05)
    bolo_neve(p, 0, 0.845, 0.45, 0.42, 0.42, 0.09, semente=2, n=18, sag=0.07, fundo=0.07)


@fino('tu_trator_neve', 3.0, 4.6, 2.75, 'trator de limpar neve: duas esteiras, cabine e lamina na frente (+z)', fora=True, solido=[(-1.2, 0, -1.9, 1.2, 2.5, 1.35), (-1.5, 0, 1.35, 1.5, 1.0, 2.25)])
def tuTratorNeve(p, rng, i=0):
    C, E = 'AirlinerOrange', 'CharStrap'
    for s in (-1, 1): esteiraNeve(p, s * 0.9, -1.85, 1.25, 0.018, 0.78, 0.56, rodas=5, dentes=40, cubo='AirlinerOrange')
    macio(p, -0.6, 0.35, -1.75, 0.6, 0.95, 1.25, E, 0.05, 0.02)
    macio(p, -1.2, 0.86, -1.85, 1.2, 0.98, 0.1, E, 0.04, 0.02)
    macio(p, -0.78, 0.95, 0.15, 0.78, 1.45, 1.35, C, 0.12, 0.08, n=4, seg=3)
    for k in range(5): cx(p, -0.5, 1.03 + k * 0.07, 1.33, 0.5, 1.065 + k * 0.07, 1.365, E, 0.005)
    for s in (-1, 1): farol(p, s * 0.62, 1.2, 1.35, 0.09)
    base = [(-0.82, 0.95), (0.82, 0.95), (0.82, 1.45), (-0.82, 1.45)]
    macio(p, -0.88, 0.95, -1.2, 0.88, 1.5, 0.2, C, 0.06, 0.02)
    canto = [(s * 0.84, z0, s * 0.72, z1) for s in (-1, 1) for z0, z1 in ((0.14, -0.08), (-1.14, -1.02))]
    for x0, z0, x1, z1 in canto: ripa(p, (x0, 1.48, z0), (x1, 2.34, z1), 0.08, 0.08, C, 0.012)
    vidro = lambda a, b, c, d: p.camada('k').face([a, b, c, d], 'CharLens')
    q = {(s, f): ((s * 0.835, 1.49, 0.13 if f else -1.13), (s * 0.725, 2.33, -0.085 if f else -1.02)) for s in (-1, 1) for f in (0, 1)}
    for a, b in (((-1, 1), (1, 1)), ((1, 1), (1, 0)), ((1, 0), (-1, 0)), ((-1, 0), (-1, 1))):
        (a0, a1), (b0, b1) = q[a], q[b]
        n = (Vector(b0) - Vector(a0)).cross(Vector(a1) - Vector(a0))
        fora = Vector(((a0[0] + b0[0]), 0, (a0[2] + b0[2]) + 1.0))
        vidro(*((a0, b0, b1, a1) if n.dot(fora) > 0 else (b0, a0, a1, b1)))
    macio(p, -0.8, 2.32, -1.12, 0.8, 2.44, 0.04, C, 0.1, 0.05, n=4)
    bolo_neve(p, 0, 2.42, -0.54, 1.45, 1.02, 0.2, semente=4, n=26, fundo=0.02)
    for s in (-1, 1):
        cx(p, s * 0.84, 1.42, -0.95, s * 0.895, 1.46, -0.25, E, 0.006)
        tubo(p, [(s * 0.885, 1.3, -0.35), (s * 0.915, 1.3, -0.35), (s * 0.915, 1.3, -0.2), (s * 0.885, 1.3, -0.2)], 0.012, 'SteelGrayLight', 6, 0.01)
        cx(p, s * 0.88, 0.6 + 0.24, 0.12, s * 1.2, 0.88, 0.5, E, 0.008)
        ripa(p, (s * 0.76, 2.0, 0.0), (s * 1.1, 2.06, 0.18), 0.026, 0.026, E, 0.004)
        macio(p, s * 1.05, 1.86, 0.15, s * 1.2, 2.14, 0.2, E, 0.03, 0.012, eixo='z')
        ripa(p, (s * 0.52, 0.62, 1.2), (s * 0.62, 0.42, 1.95), 0.13, 0.16, C, 0.014)
        tubo(p, [(s * 0.3, 0.75, 1.25), (s * 0.34, 0.7, 1.6)], 0.05, E, 10)
        tubo(p, [(s * 0.33, 0.71, 1.55), (s * 0.4, 0.6, 1.96)], 0.028, 'SteelGrayLight', 9)
    ripa(p, (-0.5, 1.72, 0.95), (-0.79, 1.72, 0.06), 0.03, 0.02, E, 0.004)
    tubo(p, [(-0.5, 1.4, 0.95), (-0.5, 1.95, 0.95), (-0.5, 2.05, 0.85)], 0.05, 'SteelGrayDark', 10, 0.04)
    tor(p, [(0.09, 2.44), (0.09, 2.49), (0.075, 2.5), (0.075, 2.58), (0.05, 2.62), (0.01, 2.63)], 'AirlinerOrange', 14, (0.52, 0, -0.9), em='k')
    tor(p, [(0.078, 2.5), (0.078, 2.575)], 'FilterBand', 14, (0.52, 0, -0.9), tampas=(False, False), em='g')
    perfil = [(0.05, 2.17), (0.25, 2.05), (0.5, 2.0), (0.75, 2.04), (0.95, 2.13), (1.0, 2.2), (1.02, 2.14), (0.94, 2.06), (0.74, 1.96), (0.5, 1.92), (0.24, 1.96), (0.05, 2.08)]
    linhas = [[(x, y, z + 0.0) for y, z in perfil] for x in (-1.46, -1.45, 1.45, 1.46)]
    p.aneis(linhas, C)
    cx(p, -1.46, 0.0, 2.12, 1.46, 0.09, 2.2, 'SteelGrayLight', 0.008)
    for x in (-1.0, -0.35, 0.35, 1.0): laminaFina(p, [(0.1, 2.0), (0.9, 2.05), (0.7, 1.86), (0.3, 1.84)], 0.05, C, lambda u, v, t, x=x: (x - 0.025 + t, u, v), 0.006)
    for x in (-1.0, 0.1, 0.9): torrao(p.k, p.k.m, x, 0.1, 2.12, 0.13, rng)
    for s in (-1, 1): lombada(p, [(s * 1.06, 0.975, -1.75), (s * 1.06, 0.975, 0.0)], 0.2, 0.1, 3, passo=0.4)
    lombada(p, [(-1.4, 0.99, 2.155), (1.4, 0.99, 2.155)], 0.07, 0.06, 5, abas=0.01, passo=0.4)


@fino('fogueira_tambor', 1.08, 0.95, 1.2, 'tambor de aco furado com fogo, lenha para fora e grelha; esquenta a rua', fora=True, luz=(0, 0.86, 0), solido=[(-0.31, 0, -0.31, 0.31, 0.95, 0.31)])
def fogueiraTambor(p, rng, i=0):
    r, n = 0.29, 24
    perfil = [(r - 0.01, 0.0), (r + 0.008, 0.01), (r, 0.03), (r, 0.28), (r + 0.013, 0.295), (r, 0.31), (r, 0.56), (r + 0.013, 0.575), (r, 0.59), (r, 0.86), (r + 0.012, 0.87), (r + 0.012, 0.89), (r - 0.012, 0.89), (r - 0.016, 0.6), (0.01, 0.6)]
    tons = lambda a, k: 'CharStrap' if a >= 11 else 'DesertVarnish' if a in (0, 1, 3, 6, 8, 9, 10) else 'Rust'
    p.aneis([[(math.cos(math.tau * k / n) * q, y, math.sin(math.tau * k / n) * q) for k in range(n)] for q, y in perfil], tons, liso=True)
    for k in range(10):
        a = math.tau * k / 10
        for y in (0.17, 0.43):
            g = a + (0.3 if y > 0.3 else 0)
            with p.frame(math.sin(g) * (r + 0.001), y, math.cos(g) * (r + 0.001), math.degrees(g)):
                p.disco((0, 0, 0.0055), 0.034, 'CharStrap', 8)
                p.disco((0, -0.004, 0.0085), 0.024, 'Ember', 8, 'g')
    for k in range(6):
        a = math.tau * k / 6 + 0.2
        c = Vector((math.cos(a) * 0.1, 0.66, math.sin(a) * 0.1))
        f = Vector((math.cos(a + 2.7) * 0.2, 1.02 + 0.05 * (k % 3), math.sin(a + 2.7) * 0.2))
        lenho(p, tuple(c), tuple(f), 0.035, 'BarkDark', lados=7, seed=k + 2, nos=0, trechos=2)
    for k in range(12): bolha(p, (rng.uniform(-0.18, 0.18), 0.625, rng.uniform(-0.18, 0.18)), rng.uniform(0.03, 0.055), rng.choice(('Ember', 'Fire', 'Ember')), 6, 4, 'g', liso=False)
    for x, z, g in ((0.36, 0.2, 30), (0.38, -0.16, 110)):
        with p.frame(x, 0.052, z, g): lenhaRachada(p, 0, 0, 0, 0.26, 0.055, rng)
    for a in (2.2, 3.6, 4.4):
        with p.frame(math.cos(a) * 0.36, 0, math.sin(a) * 0.36): bolo_neve(p, 0, 0.0, 0, 0.2, 0.16, 0.06, semente=int(a * 5), redondo=True, n=9, fundo=0.0, aba=0)


@fino('tu_festao', 2.28, 0.26, 0.42, 'festao de pinho com luzes, bagas e lacos; y=2.4 em cima de porta ou lareira', onde='parede')
def tuFestao(p, rng, i=0):
    festao(p, [(-0.98, 0.44, 0.07), (-0.5, 0.24, 0.08), (0, 0.4, 0.08), (0.5, 0.24, 0.08), (0.98, 0.44, 0.07)], 3)


@fino('tu_coroa', 0.74, 0.24, 0.8, 'coroa de pinho de porta, com laco e bagas; y=1.3', onde='parede')
def tuCoroa(p, rng, i=0):
    festao(p, [(math.sin(math.tau * k / 12) * 0.26, 0.38 + math.cos(math.tau * k / 12) * 0.26, 0.06) for k in range(13)], 5, 0.068, False)
    lacoFita(p, 0, 0.13, 0.13, 1.2)


@fino('tu_pa_neve', 1.82, 1.58, 1.38, 'monte de neve com a pa cravada', fora=True)
def tuPaNeve(p, rng, i=0):
    monte_neve(p, 0, 0, 0, 0.72, 0.55, 7, 1.05, enterra=0.0)
    a, b = Vector((0.05, 0.42, 0.12)), Vector((0.38, 1.22, 0.42))
    tubo(p, [a, b], 0.017, 'LogLight', 8)
    d = (b - a).normalized()
    s = d.cross(Vector((0, 0, 1))).normalized()
    tubo(p, spline([b - d * 0.02, b + d * 0.05 + s * 0.055, b + d * 0.11 + s * 0.055, b + d * 0.12, b + d * 0.11 - s * 0.055, b + d * 0.05 - s * 0.055, b - d * 0.02], 2), 0.012, 'HullRed', 7)
    n = d.cross(s)
    linhas = [[a + d * (0.12 - 0.36 * v) + s * (u * 0.15 * (1 if v < 0.9 else 0.92)) + n * (0.03 * (1 - u * u)) for u in (-1, -0.5, 0, 0.5, 1)] for v in (0, 0.25, 0.6, 1)]
    pele(p, linhas, 'BossReserved05', 0.008)
