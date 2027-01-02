from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import fino
from OFICINA_acervo_forma_carro import paralama, farolRedondo
from mathutils import noise
import OFICINA_acervo_forma as fm

pedra, pedraClara, pedraEscura, ferro, ouro = 'CastleStone', 'CastleStoneLight', 'CastleStoneDark', 'DrillIron', 'AgedGold'


def sopro(*q): return noise.noise(Vector(q))


def monteNeve(p, x, y, z, rx, rz, h, n=9, seed=0, cor='Snow', em='k'):
    f = [1 + 0.22 * sopro(math.cos(math.tau * q / n) * 1.3 + seed * 3.1, math.sin(math.tau * q / n) * 1.3, x + z) for q in range(n)]
    anel = lambda r, t: [(x + math.cos(math.tau * q / n) * rx * r * f[q], y + t, z + math.sin(math.tau * q / n) * rz * r * f[q]) for q in range(n)]
    p.aneis([anel(0.98, -0.02), anel(0.97, h * 0.42), anel(0.55, h * 0.96)], cor, liso=True, em=em)


def faixaNeve(p, x0, x1, y, z0, z1, h, seed=0, passo=0.75, em='k', desce=0.03):
    n = max(2, round((x1 - x0) / passo))
    linhas = []
    for q in range(n + 1):
        x, t = x0 + (x1 - x0) * q / n, h * (0.95 + 0.5 * sopro(q * 0.8, seed * 5.3, 0.4)) * (0.8 if q in (0, n) else 1)
        a, c = z0 - 0.03 * (1 + sopro(q, seed, 2)), z1 + 0.03 * (1 + sopro(q, seed, 7))
        m = c - a
        linhas.append([(x, y - desce, a + 0.02), (x, y + t * 0.45, a - 0.02), (x, y + t * 0.85, a + m * 0.14), (x, y + t, a + m * 0.38), (x, y + t * 0.97, a + m * 0.66), (x, y + t * 0.8, c - m * 0.12), (x, y + t * 0.4, c + 0.02), (x, y - desce, c - 0.02)])
    p.aneis(linhas, 'Snow', liso=True, em=em)


def tampaNeve(p, r, y, h, seed=0, n=1):
    anel = lambda k, t: [(u * (1 + 0.03 * sopro(q, seed, 1)), y + t, v * (1 + 0.03 * sopro(q, seed, 6))) for q, (u, v) in enumerate(quinas(r * 2 * k, r * 2 * k, r * (0.35 if k > 0.7 else 0.5), n))]
    p.aneis([anel(1.0, -0.03), anel(1.0, h * 0.5), anel(0.68, h * 1.02)], 'Snow', liso=True)


def pingente(p, x, y, z, h, r, cor='GlacierIce', n=5, em='k', torto=0.0): p.torno([(r, 0.02), (r * 0.92, -h * 0.12), (r * 0.55, -h * 0.5), (r * 0.2, -h * 0.85), (0.003, -h)], cor, n, (x, y, z), em=em)


def lanca(p, x, y0, y1, z, r=0.018, em='k'):
    tubo(p, [(x, y0, z), (x, y1 - 0.2, z)], r, ferro, 4, em=em, liso=False, tampas=(False, False))
    p.torno([(r * 2.1, y1 - 0.2), (0.002, y1)], ouro, 4, (x, 0, z), em=em, liso=False)


@fino('tj_muro', 5.3, 0.86, 4.0, 'módulo de 5,2 m do muro da Villa: pedra, capa de neve e pontas de ferro', fora=True, centra='', solido=[(-2.65, 0, -0.27, 2.65, 3.9, 0.27)], variantes=3)
def muro(p, rng, i, comp=5.2):
    m = comp / 2 + 0.05
    cx(p, -m, -0.35, -0.36, m, 0.42, 0.36, pedraEscura, 0.03)
    cx(p, -m, 0.4, -0.24, m, 2.7, 0.24, pedra, 0)
    for s in (-1, 1):
        frisa = lambda e, t: [(u * (m - 0.55 - e), 1.55 + v * (0.86 - e), s * t) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        p.aneis([frisa(0, 0.23), frisa(0.03, 0.275), frisa(0.1, 0.275), frisa(0.13, 0.25)], pedraClara)
    p.aneis([[(x, y, z) for y, z in ((2.62, -0.24), (2.74, -0.33), (2.8, -0.38), (2.92, -0.38), (3.0, -0.2), (3.0, 0.2), (2.92, 0.38), (2.8, 0.38), (2.74, 0.33), (2.62, 0.24))] for x in (-m, m)], pedraClara)
    faixaNeve(p, -m + 0.03, m - 0.03, 2.97, -0.34, 0.34, 0.2, i + 1)
    n = round(comp / 0.46)
    for q in range(n): lanca(p, -comp / 2 + comp * (q + 0.5) / n, 2.95, 3.98, 0)
    for y in (3.36, 3.68): cx(p, -m, y, -0.014, m, y + 0.035, 0.014, ferro, 0)
    for q in range(3):
        x = rng.uniform(-m + 0.2, m - 0.2)
        pingente(p, x, 2.8, rng.choice((-0.35, 0.35)), rng.uniform(0.15, 0.42), 0.03, n=4, em='d')


@fino('tj_pilar', 1.0, 1.0, 4.4, 'pilar do muro da Villa; segunda variante com bola de pedra', fora=True, centra='', solido=[(-0.42, 0, -0.42, 0.42, 3.6, 0.42)], variantes=2)
def pilar(p, rng, i):
    q = lambda r, y: [(-r, y, -r), (r, y, -r), (r, y, r), (-r, y, r)]
    p.aneis([q(0.48, -0.35), q(0.48, 0.5), q(0.42, 0.56), q(0.4, 0.58), q(0.4, 3.05), q(0.47, 3.15), q(0.5, 3.2), q(0.5, 3.34), q(0.44, 3.42)], lambda a, k: pedraEscura if a < 2 else pedra if a < 4 else pedraClara)
    for y in (1.0, 1.7, 2.4): p.aneis([q(0.4, y - 0.02), q(0.425, y), q(0.425, y + 0.28), q(0.4, y + 0.3)], pedraClara, (False, False))
    tampaNeve(p, 0.49, 3.36, 0.24, i)
    if i:
        p.torno([(0.14, 3.42), (0.13, 3.68), (0.27, 3.8), (0.32, 3.98), (0.25, 4.18), (0.1, 4.28)], pedraClara, 9)
        monteNeve(p, 0, 4.16, 0, 0.27, 0.27, 0.18, 7, 4)


@fino('tj_muro_quebrado', 2.6, 1.1, 2.7, 'ponta do muro que caiu; a parte alta fica em -x', fora=True, centra='', solido=[(-1.3, 0, -0.27, -0.4, 2.2, 0.27), (-0.4, 0, -0.27, 0.6, 1.1, 0.27), (0.6, 0, -0.3, 1.2, 0.4, 0.3)])
def muroQuebrado(p, rng, i):
    degraus = ((-1.3, 2.62), (-0.95, 2.62), (-0.95, 2.2), (-0.62, 2.2), (-0.62, 1.7), (-0.2, 1.7), (-0.2, 1.22), (0.18, 1.22), (0.18, 0.8), (0.62, 0.8), (0.62, 0.42), (1.15, 0.42), (1.15, -0.3), (-1.3, -0.3))
    p.prisma(degraus, 'z', -0.24, 0.24, pedra)
    cx(p, -1.3, -0.35, -0.36, 1.2, 0.4, 0.36, pedraEscura, 0.03)
    for (x0, y), (x1, _) in zip(degraus[::2], degraus[1::2]):
        if y > 0.5: faixaNeve(p, x0 + 0.03, x1 - 0.03, y, -0.2, 0.2, 0.13, x0 * 3, 0.25)
    for x, y in ((-0.78, 1.95), (-0.4, 1.46), (0.0, 1.0), (0.4, 0.6)): cx(p, x, y - 0.2, -0.27, x + 0.42, y + 0.03, 0.27, pedraClara if x < 0 else pedra, 0.03)
    tubo(p, [(-1.25, 2.55, 0), (-0.8, 2.9, 0.04), (-0.2, 2.45, 0.1), (0.3, 1.5, 0.1), (0.42, 0.72, 0.1)], 0.02, ferro, 5)


@fino('tj_pedras', 2.2, 1.8, 0.5, 'pedras do muro caídas, com neve', fora=True, centra='', solido=[(-0.7, 0, -0.6, 0.7, 0.34, 0.6)], variantes=3)
def pedrasCaidas(p, rng, i):
    for q in range(9):
        a, r = q * 2.4 + i, 0.25 + 0.72 * (q / 9) ** 0.7
        w, h, d = rng.uniform(0.24, 0.42), rng.uniform(0.18, 0.28), rng.uniform(0.22, 0.34)
        x, z = math.cos(a) * r, math.sin(a) * r * 0.8
        with p.frame(x, -0.05, z, rng.uniform(0, 90), rng.uniform(-14, 14), rng.uniform(-14, 14)):
            cx(p, -w, 0, -d, w, h, d, (pedra, pedraClara, pedraEscura)[q % 3], 0.035)
            if q % 3 != 1: monteNeve(p, 0, h - 0.01, 0, w * 0.86, d * 0.86, 0.1, 7, q)


def escudo(w, h, n=5):
    lado = [(w / 2, h * 0.5), (w / 2, h * 0.02)] + [(w / 2 * math.cos(math.radians(90 * q / n)) ** 0.8 if q < n else 0.0, h * 0.02 - h * 0.52 * math.sin(math.radians(90 * q / n))) for q in range(1, n + 1)]
    return lado + [(-x, y) for x, y in lado[-2::-1]] + [(-w * 0.25, h * 0.56), (0, h * 0.5), (w * 0.25, h * 0.56)]


def brasaoDe(p, x, y, z, w, fundo='Velvet', costas=True):
    h = w * 1.2
    with p.frame(x, y, z):
        c = escudo(w, h)
        p.aneis([[(u * f, v * f, t) for u, v in c] for f, t in ((0.94, -0.05), (1.0, -0.03), (1.0, 0.03), (0.94, 0.05), (0.86, 0.05), (0.84, 0.035))], ouro)
        p.aneis([[(u * f, v * f, t) for u, v in c] for f, t in ((0.835, 0.03), (0.835, 0.042))], fundo)
        p.texto('B', (0, -h * 0.03, 0.05), h * 0.56, 'Gold', em='k', grosso=0.02)
        if costas:
            with p.frame(0, 0, 0, 180): p.aneis([[(u * f, v * f, t) for u, v in c] for f, t in ((0.86, 0.04), (0.84, 0.056))], fundo), p.texto('B', (0, -h * 0.03, 0.064), h * 0.56, 'Gold', em='k', grosso=0.02)
        for s in (-1, 1):
            for q in range(3): fm.folhaViva(p, (s * w * (0.44 + 0.04 * q), -h * 0.34 + q * h * 0.22, 0), 90 * s, w * 0.42, w * 0.17, ouro, sobe=1.1, cai=0.5, n=3)
        for q in range(5): p.torno([(w * 0.045, 0), (w * 0.02, w * 0.13), (w * 0.035, w * 0.17), (0.002, w * 0.21)], 'Gold', 6, ((q - 2) * w * 0.19, h * 0.53 + 0.02 * (2 - abs(q - 2)), 0))
        cx(p, -w * 0.46, h * 0.5, -0.04, w * 0.46, h * 0.555, 0.04, ouro, 0.01)


@fino('tj_brasao', 1.6, 0.16, 1.5, 'brasão da Família para fachada', onde='parede', fora=True, centra='z', solido=None)
def brasao(p, rng, i): brasaoDe(p, 0, 0.72, 0.05, 1.05, costas=False)


def folhaPortao(p, s, L=3.45, h=4.0):
    alto = lambda u: h + 0.65 * (u / L) ** 1.6
    for x in (0.05, L - 0.05): cx(p, s * x - 0.045, 0.1, -0.045, s * x + 0.045, alto(x), 0.045, ferro, 0)
    for y in (0.16, 1.3, 1.62): cx(p, min(0, s * L), y, -0.03, max(0, s * L), y + 0.07, 0.03, ferro, 0)
    tubo(p, [(s * L * q / 10, alto(L * q / 10), 0) for q in range(11)], 0.045, ferro, 6)
    n = 14
    for q in range(1, n):
        x = L * q / n
        lanca(p, s * x, 0.18, alto(x) + 0.34, 0, 0.017)
    for q in range(6): aro(p, (s * (0.34 + q * 0.555), 1.495, 0), 0.115, 0.017, ouro, 'z', 12, 5)
    aro(p, (s * L * 0.5, 2.9, 0), 0.62, 0.028, ouro, 'z', 24, 6), aro(p, (s * L * 0.5, 2.9, 0), 0.42, 0.018, ouro, 'z', 20, 5)
    for lado in (0, 180):
        with p.frame(s * L * 0.5, 2.9, 0, lado): p.torno([(0.3, 0.0), (0.3, 0.03), (0.26, 0.045)], 'Velvet', 18, eixo='z'), p.texto('B', (0, 0, 0.05), 0.36, 'Gold', grosso=0.016)
    for y in (0.7, 3.6): p.torno([(0.07, y - 0.12), (0.07, y + 0.12)], ferro, 8, (0, 0, 0))


@fino('tj_portao', 11.3, 4.7, 8.6, 'portão monumental da Villa Bellacorte, folhas abertas para dentro (-z), vão de 7,2 m', fora=True, centra='', solido=[(-5.6, 0, -0.95, -3.7, 6.3, 0.95), (3.7, 0, -0.95, 5.6, 6.3, 0.95), (-3.72, 0, -3.5, -3.6, 4.4, 0), (3.6, 0, -3.5, 3.72, 4.4, 0)], luz=None)
def portao(p, rng, i):
    for s in (-1, 1):
        with p.frame(s * 4.65, 0, 0):
            q = lambda r, y: [(-r, y, -r), (r, y, -r), (r, y, r), (-r, y, r)]
            p.aneis([q(1.0, -0.35), q(1.0, 0.7), q(0.92, 0.82), q(0.84, 0.86), q(0.84, 5.2), q(0.92, 5.3), q(0.96, 5.42), q(1.08, 5.52), q(1.08, 5.74), q(0.98, 5.86), q(0.8, 5.9)], lambda a, k: pedraEscura if a < 2 else pedra if a < 4 else pedraClara)
            for y in (0.95, 1.65, 3.95, 4.6): p.aneis([q(0.83, y - 0.02), q(0.89, y + 0.02), q(0.89, y + 0.46), q(0.83, y + 0.5)], pedraClara, (False, False))
            for g in (0, 180):
                with p.frame(0, 0, 0, g):
                    cx(p, -0.5, 2.35, 0.8, 0.5, 3.75, 0.875, pedraClara, 0.02)
                    brasaoDe(p, 0, 3.02, 0.92, 0.66, costas=False)
            tampaNeve(p, 1.06, 5.76, 0.32, s + 2, 3)
            p.torno([(0.3, 5.9), (0.24, 6.15), (0.13, 6.25), (0.12, 6.42), (0.3, 6.55), (0.34, 6.6)], pedraClara, 14)
            for k in range(6):
                a = math.tau * k / 6
                tubo(p, [(math.cos(a) * 0.3, 6.58, math.sin(a) * 0.3), (math.cos(a) * 0.36, 7.25, math.sin(a) * 0.36)], 0.022, ferro, 4)
            p.torno([(0.2, 6.6), (0.27, 6.85), (0.26, 7.1), (0.2, 7.24)], 'TorchGlow', 10, em='g')
            p.torno([(0.44, 7.22), (0.46, 7.3), (0.24, 7.5), (0.07, 7.62), (0.05, 7.72), (0.09, 7.78), (0.01, 7.92)], ferro, 12)
            for k in range(7): pingente(p, rng.uniform(-0.95, 0.95), 5.52, rng.choice((-1, 1)) * 1.02, rng.uniform(0.2, 0.6), 0.04, em='d')
        with p.frame(s * 3.66, 0, 0, 90 * s if s > 0 else -90): folhaPortao(p, 1 if s > 0 else -1)
    arco = lambda r, y0, z: [(-3.82 + 7.64 * q / 20, y0 + r * math.sin(math.pi * q / 20), z) for q in range(21)]
    for r, y in ((1.35, 5.0), (0.95, 4.72)): tubo(p, arco(r, y, 0), 0.055, ferro, 6)
    for q in range(1, 20):
        x, t = -3.82 + 7.64 * q / 20, math.sin(math.pi * q / 20)
        if abs(x) > 0.75: tubo(p, [(x, 4.72 + 0.95 * t, 0), (x, 5.0 + 1.35 * t, 0)], 0.018, ferro, 4)
        if 0.8 < abs(x): p.torno([(0.035, 0), (0.05, 0.08), (0.002, 0.3)], ouro, 5, (x, 5.03 + 1.35 * t, 0))
    brasaoDe(p, 0, 6.24, 0, 1.4)
    faixaNeve(p, -0.5, 0.5, 7.09, -0.06, 0.06, 0.08, 3, 0.25)
    for k in range(12):
        x = rng.uniform(-3.2, 3.2)
        if abs(x) > 0.8: pingente(p, x, 4.7 + 0.95 * math.sin(math.pi * (x + 3.82) / 7.64), 0, rng.uniform(0.15, 0.4), 0.03, em='d')


@fino('tj_cipreste', 1.9, 1.9, 7.0, 'cipreste de alameda com neve presa nos galhos; três alturas', fora=True, centra='', solido=[(-0.3, 0, -0.3, 0.3, 5.0, 0.3)], variantes=3)
def cipreste(p, rng, i):
    H, R = (6.9, 6.0, 5.1)[i], (0.86, 0.8, 0.74)[i]
    raio = lambda t: R * (0.5 + 0.5 * min(1, t / 0.22)) * max(0.0, 1 - max(0, t - 0.22) / 0.78) ** 0.72
    p.torno([(0.17, -0.12), (0.13, 0.5)], 'BarkDark', 8)
    n = 12
    p.aneis([[(math.cos(math.tau * q / n) * raio(t) * (0.8 + 0.16 * sopro(q * 2.1, t * 9, i)), 0.32 + t * (H - 0.5), math.sin(math.tau * q / n) * raio(t) * (0.8 + 0.16 * sopro(q * 2.1 + 9, t * 9, i))) for q in range(n)] for t in (0, 0.07, 0.2, 0.36, 0.52, 0.68, 0.82, 0.93, 0.985)], 'PineDark')
    total = 104
    for q in range(total):
        t = ((q + 0.5) / total) ** 0.9 * 0.97
        a = q * 2.39996
        r = raio(t) * rng.uniform(0.78, 0.98)
        d = Vector((math.cos(a), 0, math.sin(a)))
        l = Vector((-d.z, 0, d.x))
        o = d * r * 0.72 + Vector((0, 0.3 + t * (H - 0.6), 0))
        comp = rng.uniform(0.6, 0.9) * (1 - 0.35 * t)
        alvo = (d * rng.uniform(0.32, 0.5) + Vector((0, 1, 0)) + l * rng.uniform(-0.15, 0.15)).normalized()
        w = comp * 0.24
        nevada = rng.random() < 0.2
        fm.lamina(p, [[o], [o + alvo * comp * 0.42 - l * w, o + alvo * comp * 0.42 + d * 0.07, o + alvo * comp * 0.42 + l * w], [o + alvo * comp]], ('PineMid', 'PineDark', 'TrinitMid')[q % 3], 'k')
        if nevada:
            c = o + alvo * comp * 0.55 + d * 0.05
            s = rng.uniform(0.15, 0.25) * (1.25 - 0.6 * t)
            monteNeve(p, c.x, c.y - 0.03, c.z, s * 1.2, s * 1.2, s * 0.6, 5, q)
    p.torno([(0.15, H - 0.75), (0.13, H - 0.55), (0.05, H - 0.2), (0.003, H)], 'Snow', 7)
    monteNeve(p, 0, 0, 0, 0.75, 0.75, 0.2, 10, i)


@fino('tj_sebe', 3.0, 1.0, 2.35, 'parede de 3 m do labirinto de sebe com capa de neve', fora=True, centra='', solido=[(-1.5, 0, -0.36, 1.5, 2.1, 0.36)], variantes=3)
def sebe(p, rng, i, comp=3.0):
    m, corte = comp / 2, ((-0.38, 0.0), (-0.42, 0.45), (-0.39, 0.95), (-0.42, 1.45), (-0.36, 1.94), (0.36, 1.94), (0.42, 1.45), (0.39, 0.95), (0.42, 0.45), (0.38, 0.0))
    n, folhagem = 10, ('PineDark', 'TrinitMid', 'PineDark', 'PineMid', 'PineDark')
    p.aneis([[(-m + comp * q / n, y, z * (1 + 0.24 * sopro(q * 1.7, k * 1.3, i * 4 + 0.5))) for k, (z, y) in enumerate(corte)] for q in range(n + 1)], lambda a, k: folhagem[(a * 7 + k * 3 + i) % 5])
    for q in range(78):
        s, x, y = (-1, 1)[q % 2], -m + comp * ((q * 0.618) % 1), 0.08 + 1.8 * ((q * 0.755) % 1)
        o = Vector((x, y, s * 0.37))
        d = Vector((rng.uniform(-0.8, 0.8), rng.uniform(0.1, 1.0), s * 0.5)).normalized()
        l = d.cross(Vector((0, 0, s))).normalized()
        c = rng.uniform(0.24, 0.36)
        fm.lamina(p, [[o], [o + d * c * 0.5 - l * c * 0.36, o + d * c * 0.5 + l * c * 0.36], [o + d * c]], ('PineMid', 'PineLight', 'TrinitMid', 'PineMid')[q % 4], 'd')
    faixaNeve(p, -m, m, 1.92, -0.38, 0.38, 0.27, i + 11, 0.5, desce=0.06)
    for q in range(2): monteNeve(p, rng.uniform(-m + 0.3, m - 0.3), -0.02, (-1, 1)[q % 2] * 0.4, rng.uniform(0.3, 0.5), 0.2, 0.15, 8, q)


@fino('tj_sebe_no', 1.0, 1.0, 3.0, 'canto do labirinto: pilar de sebe; a segunda variante leva uma bola podada', fora=True, centra='', solido=[(-0.42, 0, -0.42, 0.42, 2.2, 0.42)], variantes=2)
def sebeNo(p, rng, i):
    anel = lambda r, y: [(u * (1 + 0.06 * sopro(k, y * 2, i)), y, v * (1 + 0.06 * sopro(k + 5, y * 2, i))) for k, (u, v) in enumerate(quinas(r * 2, r * 2, 0.14, 1))]
    p.aneis([anel(0.43, 0), anel(0.46, 0.8), anel(0.45, 1.6), anel(0.42, 2.06)], 'PineDark')
    for q in range(38):
        a, y = q * 2.4, 0.08 + 1.9 * ((q * 0.755) % 1)
        d = Vector((math.cos(a), 0, math.sin(a)))
        o = d * 0.42 / max(abs(d.x), abs(d.z)) * 0.96 + Vector((0, y, 0))
        u = (d * 0.5 + Vector((rng.uniform(-0.6, 0.6), rng.uniform(0.2, 1), rng.uniform(-0.6, 0.6)))).normalized()
        l = u.cross(d).normalized()
        fm.lamina(p, [[o], [o + u * 0.11 - l * 0.08, o + u * 0.11 + l * 0.08], [o + u * 0.21]], ('PineMid', 'PineLight', 'TrinitMid')[q % 3], 'd')
    monteNeve(p, 0, 2.02, 0, 0.55, 0.55, 0.24, 10, i + 2)
    if i:
        p.bola((0, 2.55, 0), 0.36, 'PineDark', 1, treme=0.05)
        for q in range(26):
            d = Vector((math.cos(q * 2.4) * math.cos(q * 0.11 - 0.9), math.sin(q * 0.11 - 0.9), math.sin(q * 2.4) * math.cos(q * 0.11 - 0.9)))
            l = d.cross(Vector((0.1, 1, 0.2))).normalized()
            o = Vector((0, 2.55, 0)) + d * 0.32
            u = (d + l.cross(d) * 0.9).normalized()
            fm.lamina(p, [[o], [o + u * 0.1 - l * 0.07, o + u * 0.1 + l * 0.07], [o + u * 0.19]], ('PineMid', 'PineLight')[q % 2], 'd')
        monteNeve(p, 0, 2.74, 0, 0.31, 0.31, 0.2, 9, 5)


def bacia(p, y, r, h, cor=pedraClara, n=28): p.torno([(r * 0.22, y - h), (r * 0.5, y - h * 0.82), (r * 0.82, y - h * 0.42), (r * 0.97, y - 0.06), (r, y - 0.05), (r, y), (r * 0.93, y + 0.01), (r * 0.9, y - 0.05)], cor, n)


def cortina(p, r, y0, y1, seed, n=26, cheia=0.62):
    for q in range(n):
        s = sopro(q * 1.31, seed * 2.7, 0.3) * 0.5 + 0.5 + 0.2 * math.sin(q * 2.399 + seed)
        a = math.tau * (q + 0.35 * sopro(q, seed, 8)) / n
        x, z, alto = math.cos(a) * r, math.sin(a) * r, y0 - y1
        cor = ('GlacierIce', 'Ice', 'Frost', 'GlacierBlue')[(q * 3 + seed) % 4]
        if s > cheia:
            w = 0.075 + 0.085 * s
            p.torno([(w * 0.9, y0 + 0.03), (w * 1.25, y0 - 0.06), (w, y0 - alto * 0.3), (w * 0.62, y0 - alto * 0.62), (w * 0.85, y1 + alto * 0.14), (w * 1.9, y1 + 0.05), (w * 2.3, y1 - 0.03)], cor, 7, (x * 1.01, 0, z * 1.01))
        else: pingente(p, x, y0 - 0.01, z, alto * (0.18 + 0.75 * s), 0.05 + 0.03 * s, cor, 6)


@fino('tj_fonte', 7.6, 7.6, 5.0, 'fonte congelada do pátio: três bacias de mármore com cortina de gelo e pingentes', fora=True, centra='', solido=[(-3.4, 0, -1.5, 3.4, 0.75, 1.5), (-1.5, 0, -3.4, 1.5, 0.75, 3.4), (-2.65, 0, -2.65, 2.65, 0.75, 2.65), (-0.9, 0.7, -0.9, 0.9, 3.6, 0.9)])
def fonte(p, rng, i):
    n = 40
    p.torno([(3.75, -0.1), (3.75, 0.12), (3.6, 0.16), (3.45, 0.17), (3.4, 0.24), (3.36, 0.5), (3.5, 0.56), (3.56, 0.62), (3.56, 0.72), (3.48, 0.76), (3.14, 0.76), (3.08, 0.7), (3.08, 0.3)], pedraClara, n, tampas=(True, False))
    for q in range(16):
        with p.frame(0, 0, 0, 360 * q / 16): cx(p, -0.09, 0.2, 3.32, 0.09, 0.55, 3.44, 'Marble', 0.012)
    anel = lambda r, y, t: [(math.cos(math.tau * q / n) * r, y + t * sopro(math.cos(math.tau * q / n) * r, math.sin(math.tau * q / n) * r, 1), math.sin(math.tau * q / n) * r) for q in range(n)]
    p.aneis([anel(3.1, 0.3, 0), anel(3.1, 0.52, 0), anel(2.4, 0.55, 0.05), anel(1.5, 0.6, 0.09), anel(0.7, 0.72, 0.06), anel(0.3, 0.8, 0)], lambda a, q: 'GlacierIce' if a < 2 or (q * 7 + a * 3) % 5 else 'Frost' if a < 4 else 'Ice', liso=True)
    for a in (45, 165, 285):
        x, z = math.sin(math.radians(a)) * 2.45, math.cos(math.radians(a)) * 2.45
        p.torno([(0.2, 0.5), (0.2, 0.64), (0.16, 0.68)], 'BrassDark', 12, (x, 0, z)), p.torno([(0.155, 0.66), (0.14, 0.7), (0.05, 0.72)], 'LumeCyan', 12, (x, 0, z), em='g')
    for q in range(9):
        a, r = q * 2.4, 1.9 + 0.8 * ((q * 0.618) % 1)
        monteNeve(p, math.cos(a) * r, 0.5, math.sin(a) * r, rng.uniform(0.35, 0.65), rng.uniform(0.3, 0.5), rng.uniform(0.1, 0.2), 9, q)
    for q in range(22):
        a0, a1 = math.tau * q / 22, math.tau * (q + 1.04) / 22
        if q % 5 == 3: continue
        t = 0.13 + 0.07 * sopro(q * 0.9, 3, 3)
        linhas = [[(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((3.1, 0.75), (3.12, 0.75 + t * 0.7), (3.25, 0.75 + t), (3.42, 0.75 + t * 0.95), (3.54, 0.75 + t * 0.6), (3.55, 0.74))] for a in (a0, (a0 + a1) / 2, a1)]
        p.aneis(linhas, 'Snow', liso=True)
    p.torno([(0.75, 0.55), (0.72, 0.85), (0.5, 0.95), (0.36, 1.15), (0.42, 1.45), (0.3, 1.6)], pedraClara, 18)
    for q in range(8):
        a = math.tau * q / 8
        fm.folhaViva(p, (math.cos(a) * 0.36, 0.98, math.sin(a) * 0.36), 90 - math.degrees(a), 0.34, 0.24, 'Marble', sobe=1.5, cai=0.7, n=4)
    bacia(p, 2.1, 1.9, 0.62)
    p.aneis([anel(1.74, 2.0, 0), anel(1.74, 2.09, 0), anel(1.2, 2.13, 0.05), anel(0.4, 2.2, 0)], 'Ice', liso=True)
    p.torno([(0.4, 2.1), (0.34, 2.35), (0.2, 2.5), (0.26, 2.8), (0.18, 2.95)], pedraClara, 16)
    bacia(p, 3.3, 1.08, 0.42, n=24)
    p.torno([(0.98, 3.22), (0.95, 3.31), (0.5, 3.36), (0.2, 3.42)], 'GlacierIce', 20)
    p.torno([(0.26, 3.3), (0.2, 3.48), (0.12, 3.58), (0.2, 3.72), (0.27, 3.86), (0.2, 4.02), (0.06, 4.12)], pedraClara, 14)
    cortina(p, 1.86, 2.04, 0.58, 1, 36, 0.46)
    cortina(p, 1.05, 3.24, 2.12, 2, 22, 0.42)
    for q in range(11):
        a, alto, longe = math.tau * q / 11 + 0.2, 4.45 + 0.35 * sopro(q, 2, 2), 0.62 + 0.24 * (q % 2)
        curva = [(math.cos(a) * longe * t, 3.98 + (alto - 3.98) * 4 * t * (1 - t) * 1.1 - 0.62 * t * t, math.sin(a) * longe * t) for t in [k / 7 for k in range(8)]]
        tubo(p, curva, [0.07, 0.065, 0.06, 0.055, 0.05, 0.05, 0.06, 0.09], ('GlacierIce', 'Frost', 'Ice')[q % 3], 7)
        for k in (4, 5, 6): pingente(p, *curva[k], 0.16 + 0.09 * ((q + k) % 3), 0.03, 'GlacierIce', 5)
        tubo(p, [curva[-1], (curva[-1][0] * 1.03, 3.3, curva[-1][2] * 1.03)], [0.07, 0.11], 'Ice', 6)
    monteNeve(p, 0, 4.06, 0, 0.17, 0.17, 0.16, 8, 1)
    for q in range(8):
        a = q * 0.8 + 0.3
        monteNeve(p, math.cos(a) * 1.35, 2.08, math.sin(a) * 1.35, 0.3, 0.26, 0.13, 8, q + 20)


@fino('tj_estatua', 1.9, 1.9, 4.6, 'estátua da Nonna no meio do labirinto, com bandeja e neve', fora=True, centra='', solido=[(-0.9, 0, -0.9, 0.9, 1.9, 0.9), (-0.35, 1.9, -0.35, 0.35, 4.2, 0.35)])
def estatua(p, rng, i):
    q = lambda r, y: [(-r, y, -r), (r, y, -r), (r, y, r), (-r, y, r)]
    p.aneis([q(0.95, -0.2), q(0.95, 0.2), q(0.8, 0.22), q(0.8, 0.42), q(0.66, 0.52), q(0.62, 0.56), q(0.62, 1.52), q(0.68, 1.58), q(0.78, 1.7), q(0.78, 1.84), q(0.7, 1.88)], lambda a, k: pedraEscura if a < 4 else pedraClara)
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            cx(p, -0.5, 0.72, 0.61, 0.5, 1.4, 0.65, 'Basalt', 0.01)
            p.texto('NONNA', (0, 1.2, 0.653), 0.15, 'Gold', largura=0.8), p.texto('BELLACORTE', (0, 1.0, 0.653), 0.1, 'Gold', largura=0.84), p.texto('ELA AVISOU', (0, 0.83, 0.653), 0.075, 'AgedGold', largura=0.7)
    with p.frame(0, 1.87, 0, 0, 0, 0, 2.35):
        fm.figura(p, 'EyeWhite', 'CharLace', None, 'EyeWhite', 'EyeWhite', 'EyeWhite', cru=True, pose='bandeja', n=26)
        p.torno([(0.03, 0.615), (0.12, 0.622), (0.135, 0.635), (0.125, 0.637), (0.03, 0.63)], 'WinterShade', 18, (0, 0, 0.17))
        for k in range(5): p.cano([(-0.075 + 0.036 * k, 0.65, 0.13), (-0.075 + 0.036 * k, 0.652, 0.215)], 0.016, 'EyeWhite', 7)
        monteNeve(p, 0, 0.95, 0.0, 0.052, 0.052, 0.035, 9, 1), monteNeve(p, 0, 0.66, 0.175, 0.085, 0.05, 0.03, 9, 2)
        for s in (-1, 1): monteNeve(p, s * 0.095, 0.775, 0.0, 0.035, 0.04, 0.022, 7, s + 3)
    for a in (0, 180): monteNeve(p, 0.3 if a else -0.35, 0.36, 0.72 if a else -0.72, 0.4, 0.13, 0.1, 9, a)


@fino('tj_carro', 1.96, 5.1, 1.82, 'automóvel de luxo antigo da Família, capô comprido e estepe; quatro cores', fora=True, centra='', solido=[(-0.9, 0, -2.4, 0.9, 1.05, 2.4), (-0.72, 1.05, -1.95, 0.72, 1.76, 0.5)], variantes=4)
def carro(p, rng, i):
    cor, saia, faixa = (('EyeBlack', 'EyeBlack', 'EyeWhite'), ('BossReserved04', 'EyeBlack', 'EyeWhite'), ('TrinitDark', 'DrillIron', 'EyeWhite'), ('Bone', 'BossReserved04', 'EyeWhite'))[i]
    p.fundo = True
    cromo = 'WinterShade'
    sec = lambda z, w, y0, y1, r: [(u, (y0 + y1) / 2 + v, z) for u, v in quinas(w * 2, y1 - y0, r, 4)]
    cx(p, -0.5, 0.36, -2.15, 0.5, 0.5, 2.1, 'DrillIron', 0.02)
    p.aneis([sec(0.55, 0.62, 0.46, 1.2, 0.2), sec(1.2, 0.52, 0.48, 1.18, 0.2), sec(1.9, 0.38, 0.5, 1.13, 0.17), sec(2.02, 0.36, 0.52, 1.1, 0.15)], cor, liso=True)
    p.aneis([sec(1.98, 0.4, 0.46, 1.17, 0.17), sec(2.1, 0.39, 0.47, 1.16, 0.17), sec(2.13, 0.35, 0.52, 1.1, 0.15)], cromo, liso=True)
    p.aneis([sec(2.125, 0.33, 0.54, 1.08, 0.13), sec(2.137, 0.33, 0.54, 1.08, 0.13)], 'EyeBlack')
    for k in range(9): cx(p, -0.29 + k * 0.0725 - 0.008, 0.55, 2.13, -0.29 + k * 0.0725 + 0.008, 1.07, 2.152, cromo, 0)
    tubo(p, [(0, 1.215, 0.6), (0, 1.2, 1.2), (0, 1.16, 2.05)], 0.014, cromo, 5)
    p.torno([(0.05, 1.15), (0.035, 1.19), (0.02, 1.22)], cromo, 8, (0, 0, 2.05))
    for s in (-1, 1): fm.lamina(p, [[(0, 1.21, 2.1)], [(s * 0.05, 1.27, 2.0), (s * 0.02, 1.33, 2.0)], [(s * 0.13, 1.33, 1.84)]], cromo)
    p.aneis([sec(-2.05, 0.5, 0.55, 1.0, 0.18), sec(-1.95, 0.6, 0.47, 1.14, 0.22), sec(-1.5, 0.68, 0.44, 1.18, 0.12), sec(0.45, 0.68, 0.44, 1.2, 0.1), sec(0.62, 0.63, 0.46, 1.2, 0.16)], cor, liso=True)
    p.aneis([sec(-1.86, 0.5, 0.95, 1.3, 0.14), sec(-1.7, 0.59, 0.95, 1.6, 0.2), sec(-1.4, 0.63, 0.95, 1.73, 0.2), sec(-0.5, 0.64, 0.95, 1.77, 0.2), sec(0.2, 0.62, 0.95, 1.74, 0.2), sec(0.33, 0.6, 0.95, 1.68, 0.18), sec(0.5, 0.6, 0.95, 1.2, 0.05)], cor, liso=True)
    with p.frame(0, 1.2, 0.505, 0, -19.5):
        cx(p, -0.545, 0.02, -0.012, 0.545, 0.43, 0.022, cromo, 0.008), cx(p, -0.515, 0.045, 0.0, 0.515, 0.405, 0.028, 'VisorGlass', 0)
        for s in (-1, 1): ripa(p, (s * 0.3, 0.05, 0.04), (s * 0.3 - 0.2, 0.3, 0.04), 0.012, 0.012, 'EyeBlack', 0, 'd')
    with p.frame(0, 1.32, -1.8, 180, -27): p.prisma([(math.cos(math.tau * k / 14) * 0.3, 0.1 + math.sin(math.tau * k / 14) * 0.1) for k in range(14)], 'z', -0.03, 0.03, 'VisorGlass')
    for s in (-1, 1):
        for z0, z1 in ((-1.42, -0.98), (-0.92, -0.3), (-0.22, 0.24)):
            macio(p, s * 0.622, 1.24, z0, s * 0.657, 1.6, z1, cromo, 0.05, 0.004, 3, 1, eixo='x'), macio(p, s * 0.63, 1.262, z0 + 0.022, s * 0.662, 1.578, z1 - 0.022, 'VisorGlass', 0.04, 0.003, 3, 1, eixo='x')
        for z in (-0.95, -0.26, 0.38): tubo(p, [(s * 0.684, y, z) for y in (0.5, 0.8, 1.13)], 0.006, 'EyeBlack', 4, em='d')
        for z in (-0.82, -0.12): tubo(p, [(s * 0.67, 1.08, z), (s * 0.73, 1.085, z + 0.01), (s * 0.73, 1.085, z + 0.13), (s * 0.67, 1.08, z + 0.14)], 0.012, cromo, 5)
        tubo(p, [(s * 0.684, 1.0, -1.5), (s * 0.684, 1.0, 0.42), (s * 0.632, 0.99, 0.62), (s * 0.522, 0.95, 1.2), (s * 0.382, 0.91, 1.9)], 0.012, cromo, 5)
        for k in range(7): cx(p, s * (0.575 - k * 0.018) - 0.02, 0.72, 0.86 + k * 0.1, s * (0.575 - k * 0.018) + 0.02, 0.89, 0.89 + k * 0.1, 'EyeBlack', 0, 'd')
        paralama(p, s, 0.48, 0.94, 1.5, 0.36, 0.42, saia, -24, 192, (1.1, 1.35), 14), paralama(p, s, 0.5, 0.94, -1.45, 0.36, 0.42, saia, -14, 208, (1.3, 1.1), 14)
        cx(p, s * 0.55, 0.33, -0.98, s * 0.93, 0.385, 1.02, saia, 0.012)
        for k in range(4): cx(p, s * (0.66 + k * 0.07) - 0.012, 0.38, -0.9, s * (0.66 + k * 0.07) + 0.012, 0.392, 0.94, cromo, 0, 'd')
        for z in (1.5, -1.45): pneuBom(p, s * 0.78, 0.36, z, 0.36, 0.17, s, cromo, faixa, 14, 'calota')
        farolRedondo(p, s * 0.52, 0.92, 2.0, 0.13, 1, 'Flash', aroCor=cromo)
        p.torno([(0.02, -0.26), (0.09, -0.18), (0.135, -0.04), (0.138, 0.0)], cromo, 14, (s * 0.52, 0.92, 1.97), 'z')
        tubo(p, [(s * 0.52, 0.8, 1.9), (s * 0.4, 0.66, 1.9)], 0.022, cromo, 6)
        p.torno([(0.05, 0.03), (0.055, -0.01), (0.03, -0.04)], 'ClothRed', 10, (s * 0.72, 0.72, -1.93), 'z')
        pneuBom(p, s * 0.8, 0.74, 0.86, 0.31, 0.15, s, cromo, faixa, 12, 'calota')
    for z, s in ((2.32, 1), (-2.3, -1)):
        for y in (0.42, 0.52): tubo(p, [(-0.92, y, z - s * 0.12), (-0.7, y, z), (0.7, y, z), (0.92, y, z - s * 0.12)], 0.024, cromo, 7, 0.1)
        for t in (-0.36, 0.36): cx(p, t - 0.03, 0.38, min(z, z - s * 0.32), t + 0.03, 0.46, max(z, z - s * 0.32), 'DrillIron', 0), cx(p, t - 0.03, 0.36, z - 0.03, t + 0.03, 0.6, z + 0.035, cromo, 0.01)
    macio(p, -0.42, 0.56, -2.24, 0.42, 1.0, -1.98, 'Leather', 0.05, 0.03, 3)
    for t in (-0.22, 0.22): cx(p, t - 0.02, 0.55, -2.252, t + 0.02, 1.012, -1.98, 'CharBrass', 0.004)
    with p.frame(0, 0.46, 2.35): cx(p, -0.17, -0.05, 0, 0.17, 0.05, 0.012, 'EyeWhite', 0), p.texto(('B 1', 'B 7', 'B 13', 'B 0')[i], (0, 0, 0.014), 0.075, 'EyeBlack')


@fino('tj_carro_capa', 2.1, 5.0, 1.8, 'carro da Família debaixo da capa de veludo, com o brasão no capô', fora=True, centra='', solido=[(-0.95, 0, -2.4, 0.95, 1.05, 2.4), (-0.7, 1.05, -1.9, 0.7, 1.72, 0.5)], variantes=2)
def carroCapa(p, rng, i):
    cor = ('Velvet', 'WolfDark')[i]
    perfil = ((-2.42, 0.62, 0.8), (-2.34, 0.95, 0.88), (-1.95, 1.18, 0.95), (-1.7, 1.62, 0.96), (-1.35, 1.78, 0.97), (-0.5, 1.81, 0.97), (0.2, 1.78, 0.97), (0.42, 1.68, 0.97), (0.66, 1.27, 0.98), (1.2, 1.22, 0.99), (1.9, 1.17, 0.97), (2.22, 1.08, 0.92), (2.42, 0.7, 0.82))
    linhas = []
    for q, (z, y, w) in enumerate(perfil):
        cab = 0.68 if y > 1.5 else 0.6
        meia = [(0, y + 0.012), (cab * 0.6, y), (cab, y - 0.09), (max(cab + 0.05, w * 0.8), max(0.86, y * 0.62)), (w * 0.95, 0.74), (w * 0.965, 0.4), (w * (1.02 + 0.05 * (-1) ** q), 0.03)]
        linhas.append([(-x, h + 0.012 * sopro(q * 1.7, k, 1), z + (0.05 * (1 if z > 0 else -1) if k > 4 else 0)) for k, (x, h) in enumerate(meia[:0:-1])] + [(x, h + 0.012 * sopro(q * 1.3, k, 5), z + (0.05 * (1 if z > 0 else -1) if k > 4 else 0)) for k, (x, h) in enumerate(meia)])
    for ponta in (0, -1): linhas.insert(0 if ponta == 0 else len(linhas), [(x, min(y, 0.02 + 0.012 * (k % 2)), z + (-0.06 if ponta == 0 else 0.06)) for k, (x, y, z) in enumerate(linhas[ponta])])
    p.aneis(linhas, cor, liso=True)
    for s in (-1, 1):
        linha = [(s * (q[2] * (1.02 + 0.05 * (-1) ** k) + 0.006), 0.045, q[0]) for k, q in enumerate(perfil)]
        tubo(p, linha, 0.016, 'AgedGold', 5)
    with p.frame(0, 1.235, 1.45, 0, -86.5): p.aneis([[(u * f, v * f, t) for u, v in escudo(0.6, 0.72)] for f, t in ((1.0, 0.0), (0.97, 0.012))], 'AgedGold'), p.texto('B', (0, 0, 0.014), 0.4, cor)


@fino('tj_citro', 1.3, 1.3, 2.4, 'laranjeira em vaso de terracota, com fruta', centra='', solido=[(-0.34, 0, -0.34, 0.34, 1.0, 0.34)], variantes=2)
def citro(p, rng, i):
    fm.vasoBarro(p, 0, 0, 0, 0.36, 0.6, 'Clay', faixa='Brick')
    tubo(p, [(0, 0.5, 0), (0.03, 0.95, 0.02), (-0.02, 1.4, 0)], [0.05, 0.04, 0.035], 'BarkDark', 7)
    fm.moita(p, 0, 1.15, 0, 0.55, 1.05, ('LeafMid', 'BushGreen', 'LeafDark'), rng, folhas=90)
    for q in range(11):
        a, h = q * 2.4, 1.35 + 0.6 * ((q * 0.618) % 1)
        r = 0.56 * math.sqrt(max(0.1, 1 - ((h - 1.67) / 0.55) ** 2))
        p.bola((math.cos(a) * r, h, math.sin(a) * r), 0.052, ('BruteLight', 'BlossomYellow')[i], 1)


@fino('tj_urna', 1.0, 1.0, 1.75, 'urna de pedra do jardim com pinheirinho podado e neve', fora=True, centra='', solido=[(-0.36, 0, -0.36, 0.36, 1.2, 0.36)])
def urna(p, rng, i):
    cx(p, -0.36, -0.1, -0.36, 0.36, 0.16, 0.36, pedraEscura, 0.02)
    p.torno([(0.26, 0.16), (0.24, 0.22), (0.12, 0.3), (0.12, 0.38), (0.24, 0.46), (0.36, 0.62), (0.4, 0.8), (0.46, 0.84), (0.46, 0.9), (0.38, 0.91), (0.37, 0.84)], pedraClara, 16)
    p.torno([(0.4, 0.82), (0.3, 1.1), (0.16, 1.45), (0.004, 1.75)], 'PineDark', 9)
    for q in range(54):
        t, a = (q / 54) ** 0.85, q * 2.4
        d, r = Vector((math.cos(a), 0, math.sin(a))), 0.38 * (1 - t) + 0.02
        o, l = d * r + Vector((0, 0.88 + t * 0.72, 0)), Vector((-d.z, 0, d.x))
        u = (d + Vector((0, 0.35, 0))).normalized()
        fm.lamina(p, [[o - d * 0.05], [o + u * 0.06 - l * 0.05, o + u * 0.06 + l * 0.05], [o + u * 0.16]], ('PineMid', 'PineLight', 'TrinitMid')[q % 3], 'd')
        if rng.random() < 0.22: monteNeve(p, o.x + d.x * 0.06, o.y + 0.02, o.z + d.z * 0.06, 0.09, 0.09, 0.055, 6, q)
    p.torno([(0.09, 1.5), (0.07, 1.62), (0.003, 1.78)], 'Snow', 6)


grupos = {'tj_a': ['tj_muro', 'tj_pilar', 'tj_muro_quebrado', 'tj_pedras', 'tj_portao', 'tj_brasao'], 'tj_b': ['tj_cipreste', 'tj_sebe', 'tj_sebe_no', 'tj_fonte', 'tj_estatua', 'tj_urna'], 'tj_c': ['tj_carro', 'tj_carro_capa', 'tj_citro']}

if __name__ == '__main__': trabalha(__file__, grupos)
