from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from ABISMO_base import ruido

aco, acoEscuro, latao = 'SteelGrayLight', 'SteelGrayDark', 'Brass'


def caixinha(p, c, s, cor, yaw=0, ch=0.008, em='k', roll=0):
    with p.frame(c[0], c[1], c[2], yaw, 0, roll): cx(p, -s[0] / 2, -s[1] / 2, -s[2] / 2, s[0] / 2, s[1] / 2, s[2] / 2, cor, ch, em)


@fino('pf_espreguicadeira', 0.76, 1.86, 1.0, 'cama de repouso do sanatório: madeira, colchonete e manta xadrez; pés em +z', variantes=4, frente=0.5)
def espreguicadeira(p, rng, i):
    pano, faixa, linha = (('ClothRed', 'ClothNavy', 'EyeWhite'), ('PineMid', 'BossReserved02', 'EyeWhite'), ('BossReserved02', 'ClothRed', 'EyeWhite'), ('Leather', 'PineDark', 'EyeWhite'))[i % 4]
    perfil = [(-0.86, 0.94), (-0.62, 0.72), (-0.36, 0.47), (-0.16, 0.36), (0.12, 0.35), (0.4, 0.4), (0.66, 0.37), (0.88, 0.33)]
    alto = lambda z: next((y0 + (y1 - y0) * (z - z0) / (z1 - z0) for (z0, y0), (z1, y1) in zip(perfil, perfil[1:]) if z0 <= z <= z1), perfil[-1][1])
    for s in (-1, 1):
        varreFina(p, [(s * 0.33, y, z) for z, y in perfil], 0.035, 0.07, 'WoodLight', (1, 0, 0), n=1)
        for z, topo in ((-0.42, 0.52), (0.62, 0.37)): varreFina(p, [(s * 0.33, 0.0, z + (0.06 if z > 0 else -0.08)), (s * 0.33, topo, z)], 0.04, 0.05, 'WoodDark', (1, 0, 0))
        varreFina(p, [(s * 0.35, 0.3, 0.36), (s * 0.35, 0.56, 0.3), (s * 0.35, 0.6, 0.0), (s * 0.35, 0.6, -0.5)], 0.055, 0.03, 'WoodDark', (1, 0, 0))
    for z in (-0.46, 0.64): cx(p, -0.33, 0.16, z - 0.02, 0.33, 0.21, z + 0.02, 'WoodDark')
    n = 12
    for k in range(n):
        z = -0.83 + 1.68 * k / (n - 1)
        cx(p, -0.32, alto(z) + 0.012, z - 0.04, 0.32, alto(z) + 0.04, z + 0.04, 'WoodLight', 0.0, 'd')
    g = lambda z: alto(z) + 0.045 + 0.05 * abs(math.sin((z + 0.86) / 1.74 * math.pi * 6)) ** 0.5
    malhaFina(p, lambda u, v: Vector((-0.28 + 0.56 * u, g(-0.85 + 1.7 * v) - 0.03 * (2 * u - 1) ** 6, -0.85 + 1.7 * v)), 4, 24, 'EyeWhite', 0.05)
    macio(p, -0.22, alto(-0.72) + 0.06, -0.86, 0.22, alto(-0.72) + 0.2, -0.6, 'EyeWhite', 0.05)
    nu, nv = 12, 10
    cor = lambda a, b: linha if a % 4 == 3 and b % 4 == 3 else faixa if a % 4 == 3 or b % 4 == 3 else pano
    dobra = lambda u, v: Vector((-0.37 + 0.74 * u, (lambda x, z: alto(z) + 0.165 + 0.012 * math.sin(z * 14 + x * 7) - max(0, abs(x) - 0.29) * 2.6)(-0.37 + 0.74 * u, 0.02 + 0.82 * v), 0.02 + 0.82 * v))
    pontos = [[dobra(a / nu, b / nv) for b in range(nv + 1)] for a in range(nu + 1)]
    for a in range(nu):
        for b in range(nv):
            q = [pontos[a][b], pontos[a][b + 1], pontos[a + 1][b + 1], pontos[a + 1][b]]
            p.face(q, cor(a, b))
            p.face([v - Vector((0, 0.02, 0)) for v in reversed(q)], cor(a, b))
    borda = [pontos[a][0] for a in range(nu + 1)] + [pontos[nu][b] for b in range(1, nv + 1)] + [pontos[a][nv] for a in range(nu - 1, -1, -1)] + [pontos[0][b] for b in range(nv - 1, 0, -1)]
    for a, b in zip(borda, borda[1:] + borda[:1]): p.face([a, b, b - Vector((0, 0.02, 0)), a - Vector((0, 0.02, 0))], faixa)


@fino('termometro_pf', 0.3, 0.07, 0.95, 'termômetro de parede do sanatório; base a 1,4 m', onde='parede', solido=None)
def termometroPf(p, rng, i):
    laminaFina(p, [(-0.14, 0), (0.14, 0), (0.14, 0.82), (0.07, 0.93), (-0.07, 0.93), (-0.14, 0.82)], 0.025, 'WoodDark', lambda u, v, t: (u, v, t), 0.006)
    t = Pintura(p, -0.115, 0.03, 0.115, 0.8, 0.0305)
    t.ret(0, 0, 1, 1, 'EyeWhite')
    for k in range(17): t.ret(0.62, 0.2 + k * 0.045, 0.78 if k % 4 else 0.9, 0.205 + k * 0.045, 'CharLens', False)
    t.sobe()
    t.ret(0.1, 0.2 + 5 * 0.045, 0.34, 0.26 + 5 * 0.045, 'BossReserved07')
    p.cano([(0, 0.16, 0.034), (0, 0.76, 0.034)], 0.012, 'GlacierIce', 8)
    p.cano([(0, 0.13, 0.037), (0, 0.3, 0.037)], 0.0135, 'CrabRed', 8)
    p.torno([(0.0, 0.0), (0.02, 0.008), (0.028, 0.026), (0.02, 0.044), (0.0, 0.052)], 'CrabRed', 10, (0, 0.1, 0.034))
    for y in (0.17, 0.72): cx(p, -0.022, y, 0.024, 0.022, y + 0.018, 0.05, latao, 0.003, 'd')


@fino('pf_gavetas_frias', 2.5, 1.5, 2.06, 'câmara fria do necrotério com seis gavetas de aço, geada e uma gaveta aberta; costas em -z', centra='xy', variantes=3, frente=0.8, solido=[(-1.25, 0, -0.45, 1.25, 2.06, 0.45)])
def gavetasFrias(p, rng, i):
    cx(p, -1.24, 0.0, -0.44, 1.24, 0.14, 0.38, acoEscuro, 0.01)
    cx(p, -1.25, 0.14, -0.45, 1.25, 2.0, 0.4, aco, 0.015)
    cx(p, -1.25, 2.0, -0.45, 1.25, 2.06, 0.44, 'SteelGrayDark', 0.01)
    aberta = (4, 1, 3)[i % 3]
    for k in range(6):
        x, y = -0.8 + (k % 3) * 0.8, 0.2 + (k // 3) * 0.9
        if k == aberta:
            cx(p, x - 0.35, y + 0.03, 0.395, x + 0.35, y + 0.82, 0.41, 'CharLens', 0.0)
            cx(p, x - 0.3, y + 0.24, 0.36, x + 0.3, y + 0.28, 0.98, aco, 0.008)
            for s in (-1, 1):
                cx(p, x + s * 0.3 - 0.012, y + 0.24, 0.36, x + s * 0.3 + 0.012, y + 0.33, 0.98, aco, 0.004)
                p.cano([(x + s * 0.27, y + 0.23, 0.4), (x + s * 0.27, y + 0.23, 0.96)], 0.014, acoEscuro, 6, em='d')
            macio(p, x - 0.24, y + 0.285, 0.42, x + 0.24, y + 0.36, 0.95, 'EyeWhite', 0.05)
            with p.frame(x + 0.36, y + 0.42, 0.41, 100): portinha(p, 0, 0, 0, rng)
            continue
        portinha(p, x, y + 0.42, 0.4, rng)
        if k == (aberta + 2) % 6:
            for q in range(7): p.torno([(0.02 + 0.01 * (q % 3), 0), (0.0, -0.1 - 0.05 * (q % 4))], 'GlacierIce', 6, (x - 0.3 + q * 0.1, y + 0.04, 0.47), em='d')
    p.torno([(0.1, 0), (0.1, 0.02), (0.085, 0.03)], latao, 18, (0, 1.96, 0.4), 'z')
    p.cano([(-1.2 + 0.2 * k, 2.045, 0.36 + 0.03 * math.sin(k * 2.2)) for k in range(13)], [0.03 + 0.035 * abs(math.sin(k * 1.9 + 0.4)) for k in range(13)], 'Snow', 8)
    p.cano([(-1.18, 2.05, -0.3 + 0.12 * k) for k in range(6)], [0.03 + 0.03 * abs(math.sin(k * 1.4 + 1)) for k in range(6)], 'Snow', 8)


def portinha(p, x, y, z, rng):
    macio(p, x - 0.36, y - 0.4, z, x + 0.36, y + 0.4, z + 0.06, 'MetalPlate', 0.04, n=2)
    t = Pintura(p, x - 0.33, y - 0.37, x + 0.33, y + 0.37, z + 0.0655)
    t.ret(0, 0, 1, 1, aco)
    fase = rng.uniform(0, 9)
    t.onda(0, [(u / 10, 0.12 + 0.07 * math.sin(u * 1.3 + fase) + 0.03 * math.sin(u * 3.1 + fase)) for u in range(11)], 'GlacierIce')
    t.onda(0, [(u / 10, 0.05 + 0.04 * math.sin(u * 1.7 + fase * 2)) for u in range(11)], 'Snow')
    t.ret(0.3, 0.7, 0.7, 0.86, 'EyeWhite')
    t.ret(0.35, 0.79, 0.62, 0.815, 'CharLens')
    t.ret(0.35, 0.74, 0.55, 0.765, 'CharLens')
    p.cano([(x + 0.25, y - 0.12, z + 0.055), (x + 0.25, y - 0.12, z + 0.115), (x + 0.25, y + 0.14, z + 0.115), (x + 0.25, y + 0.14, z + 0.055)], 0.014, acoEscuro, 8)
    for v in (-0.28, 0.28): p.cano([(x - 0.365, y + v - 0.05, z + 0.035), (x - 0.365, y + v + 0.05, z + 0.035)], 0.022, acoEscuro, 8)


@fino('pf_mesa_autopsia', 0.95, 2.3, 1.75, 'mesa de autópsia de louça com calha, balança e luz; cabeceira em -z', frente=0.6, solido=[(-0.45, 0, -1.1, 0.45, 0.95, 1.1)])
def mesaAutopsia(p, rng, i):
    for z in (-0.6, 0.6): p.torno([(0.26, 0), (0.26, 0.05), (0.14, 0.12), (0.11, 0.5), (0.16, 0.72), (0.26, 0.8)], 'EyeWhite', 20, (0, 0, z))
    macio(p, -0.44, 0.78, -1.1, 0.44, 0.86, 1.1, 'EyeWhite', 0.12, n=4)
    contorno = cantosFina(0.88, 2.2, 0.12, 4)
    for a, b in ((contorno, 0),): p.cano([(u, 0.89, v) for u, v in a], 0.036, 'EyeWhite', 10, fechado=True)
    for x in (-0.3, 0.3): p.cano([(x, 0.866, -0.9), (x, 0.866, 0.9)], 0.012, acoEscuro, 6, em='d')
    for z in (-0.7, -0.35, 0, 0.35, 0.7): p.cano([(-0.3, 0.866, z), (0.3, 0.866, z)], 0.009, acoEscuro, 6, em='d')
    p.torno([(0.05, 0.86), (0.05, 0.872), (0.035, 0.876)], latao, 14, (0, 0, 0.95))
    p.cano([(0.3, 0.86, -1.02), (0.3, 1.16, -1.02), (0.3, 1.2, -0.96), (0.3, 1.14, -0.88)], 0.018, latao, 8)
    p.cano([(-0.3, 0.86, -1.02), (-0.3, 1.7, -1.02), (-0.18, 1.72, -1.0), (0.0, 1.7, -0.95)], 0.016, acoEscuro, 8)
    p.torno([(0.09, 1.66), (0.09, 1.7), (0.04, 1.74)], latao, 16, (0, 0, -0.95))
    for a in range(3): p.cano([(math.cos(a * 2.1) * 0.07, 1.67, -0.95 + math.sin(a * 2.1) * 0.07), (math.cos(a * 2.1) * 0.12, 1.42, -0.95 + math.sin(a * 2.1) * 0.12)], 0.004, acoEscuro, 5, em='d')
    p.torno([(0.05, 1.37), (0.13, 1.41), (0.14, 1.43), (0.12, 1.42), (0.04, 1.385)], aco, 18, (0, 0, -0.95))


@fino('pf_gelo_invade', 2.6, 1.5, 2.7, 'parede de gelo que arrebentou o azulejo e entrou; costas em -z', centra='x', variantes=2, frente=0.3, brilho=('LumeBlue', 5.0, 0.9), luz=(0, 1.1, 0.9), solido=[(-1.2, 0, -0.7, 1.2, 2.0, 0.1), (-0.8, 0, 0.1, 0.8, 0.7, 0.5)])
def geloInvade(p, rng, i):
    nu, nv, fase = 13, 11, 3.7 + i * 5.1

    def ponto(a, b):
        u, v = a / nu, b / nv
        k = abs(2 * u - 1)
        alto_, sai = 2.62 * (1 - 0.5 * k ** 2.4), 1.35 * (1 - 0.55 * k ** 2.2)
        q = Vector((-1.27 + 2.54 * u, alto_ * max(0.0, math.cos(v * math.pi / 2)) ** 0.75, -0.75 + sai * math.sin(v * math.pi / 2) ** 0.85))
        if 0 < a < nu and 0 < b < nv: q += Vector((0.09 * ruido(a * 1.7 + fase, b * 1.3), 0.26 * ruido(a * 0.9 + fase, b * 1.1, 2.0), 0.3 * ruido(a * 0.8, b * 0.9 + fase, 5.0)))
        q.y = max(q.y, 0.0)
        return q
    g = [[ponto(a, b) for b in range(nv + 1)] for a in range(nu + 1)]
    for a in range(nu):
        for b in range(nv):
            for tri in ((g[a][b], g[a][b + 1], g[a + 1][b + 1]), (g[a][b], g[a + 1][b + 1], g[a + 1][b])):
                n = (tri[1] - tri[0]).cross(tri[2] - tri[0])
                if n.length < 1e-6: continue
                n.normalize()
                p.face(list(tri), 'Snow' if n.y > 0.78 else ('IceDark', 'Ice', 'Ice', 'GlacierIce')[min(3, int(2 + 5 * ruido(a * 0.6 + fase, b * 0.6, 9.0)) % 4)])
    fundo = [Vector((q[0].x, q[0].y, -0.75)) for q in g]
    for a in range(nu): p.face([Vector((g[a][0].x, 0, -0.75)), fundo[a], fundo[a + 1], Vector((g[a + 1][0].x, 0, -0.75))], 'IceDark')
    for a, vira in ((0, False), (nu, True)):
        volta = [Vector((g[a][0].x, 0, -0.75))] + g[a][::-1]
        for q, r in zip(volta[1:], volta[2:]): p.face([volta[0], q, r] if vira else [volta[0], r, q], 'IceDark')
    for x, z, r, h, tomba, vira_, cor in ((-0.62, 0.12, 0.24, 1.35, 24, -14, 'GlacierIce'), (0.5, 0.05, 0.28, 1.7, 20, 12, 'Ice'), (0.05, 0.42, 0.19, 0.72, 32, 4, 'GlacierIce')):
        with p.frame(x, 0, z, vira_, tomba): p.aneis([[(math.cos(math.tau * k / 6 + 0.3) * r * f * (1 + 0.16 * math.sin(k * 2.3 + x)), y, math.sin(math.tau * k / 6 + 0.3) * r * f) for k in range(6)] for f, y in ((1.0, -0.1), (1.05, h * 0.45), (0.7, h * 0.86), (0.12, h))], cor, (True, True), False)
    for k in range(9):
        a = -1.05 + k * 0.26
        with p.frame(a, 0.012, 0.66 - 0.3 * abs(a) + rng.uniform(-0.05, 0.12), rng.uniform(0, 90)): cx(p, -0.075, -0.012, -0.075, 0.075, 0.012, 0.075, 'LabWhite' if k % 3 else 'PlasterMint', 0.003, 'd')


@fino('pf_banheira', 0.86, 2.0, 1.25, 'banheira de pés de bicho para banho quente, torneira em -z', frente=0.5, variantes=2)
def banheira(p, rng, i):
    n = 28
    anel = lambda w, d, y: [(math.cos(math.tau * k / n) * w * (1 if abs(math.cos(math.tau * k / n)) < 0.3 else 1), y, 0.08 + math.copysign(abs(math.sin(math.tau * k / n)) ** 0.8, math.sin(math.tau * k / n)) * d) for k in range(n)]
    p.aneis([anel(0.2, 0.6, 0.17), anel(0.3, 0.72, 0.22), anel(0.36, 0.82, 0.4), anel(0.39, 0.87, 0.6), anel(0.42, 0.9, 0.63), anel(0.41, 0.89, 0.66), anel(0.36, 0.84, 0.64), anel(0.33, 0.79, 0.45)], 'EyeWhite', (True, False), True)
    p.face(list(reversed([Vector(q) for q in anel(0.34, 0.81, 0.5)])), ('AquaShallow', 'GlacierIce')[i % 2])
    for x in (-0.24, 0.24):
        for z in (-0.5, 0.66): varreFina(p, [(x, 0.24, z), (x * 1.3, 0.16, z * 1.04), (x * 1.22, 0.06, z * 1.03), (x * 1.42, 0.02, z * 1.08)], 0.06, 0.05, latao, (1, 0, 0), n=1, liso=True)
    for x in (-0.12, 0.12):
        p.cano([(x, 0.0, -0.93), (x, 0.8, -0.93), (x * 0.8, 0.84, -0.86)], 0.017, latao, 8)
        p.torno([(0.035, 0), (0.035, 0.012), (0.012, 0.02)], latao, 10, (x, 0.0, -0.93))
        for a in (0, 90):
            with p.frame(x, 0.92, -0.86, a): p.cano([(-0.045, 0, 0), (0.045, 0, 0)], 0.009, 'EyeWhite', 6, em='d')
        p.cano([(x, 0.84, -0.86), (x, 0.92, -0.86)], 0.011, latao, 6)
    p.cano([(-0.12, 0.84, -0.86), (0.12, 0.84, -0.86)], 0.022, latao, 8)
    p.cano([(0, 0.84, -0.86), (0, 1.2, -0.86), (0, 1.24, -0.8), (0, 1.2, -0.7)], 0.015, latao, 8)
    p.torno([(0.012, 0.04), (0.05, 0.01), (0.055, 0), (0.0, -0.002)], latao, 14, (0, 1.17, -0.69))
    cx(p, -0.43, 0.665, 0.2, 0.43, 0.69, 0.42, 'WoodLight', 0.005)
    macio(p, 0.08, 0.69, 0.25, 0.2, 0.73, 0.34, 'BlossomPink', 0.02)


@fino('pf_toalheiro', 1.3, 0.34, 1.5, 'cavalete aquecido com toalhas brancas', frente=0.4)
def toalheiro(p, rng, i):
    for x in (-0.6, 0.6):
        for z in (-0.13, 0.13): p.cano([(x, 0.02, z), (x, 1.36, z * 0.6)], 0.018, latao, 8)
        p.cano([(x, 1.36, -0.08), (x, 1.42, 0), (x, 1.36, 0.08)], 0.018, latao, 8)
        p.torno([(0.03, 0), (0.0, 0.05)], latao, 10, (x, 1.42, 0))
    for y in (0.3, 0.85, 1.36):
        for z in (-1, 1): p.cano([(-0.6, y, z * (0.13 - 0.04 * y)), (0.6, y, z * (0.13 - 0.04 * y))], 0.014, latao, 8)
    for x, y, h, cor in ((-0.32, 1.36, 0.5, 'EyeWhite'), (0.28, 1.36, 0.62, 'AlienPale'), (0.0, 0.85, 0.45, 'EyeWhite')):
        z = 0.13 - 0.04 * y
        caminho = [(y - h, z + 0.03), (y - 0.05, z + 0.024), (y + 0.02, z + 0.012), (y + 0.024, 0.0), (y + 0.02, -z - 0.012), (y - 0.05, -z - 0.024), (y - h * 0.8, -z - 0.03)]
        varreFina(p, [(x, a, b) for a, b in caminho], 0.44, 0.02, cor, (1, 0, 0), n=1, liso=True)


@fino('pf_mural_bellacorte', 3.0, 0.09, 1.7, 'mural do caso Bellacorte: fotos, mapa, recortes e barbante vermelho; base a 0,9 m', onde='parede', solido=None)
def muralBellacorte(p, rng, i):
    cx(p, -1.5, 0, 0, 1.5, 1.7, 0.03, 'DuneShadow', 0.006)
    for a in ((-1.5, 0, 1.5, 0.07), (-1.5, 1.63, 1.5, 1.7), (-1.5, 0.07, -1.43, 1.63), (1.43, 0.07, 1.5, 1.63)): cx(p, a[0], a[1], 0, a[2], a[3], 0.055, 'WoodDark', 0.008)
    folhas = ((-1.05, 1.28, 0.34, 0.42, 0, -4), (-0.62, 0.86, 0.34, 0.42, 1, 5), (-1.12, 0.52, 0.34, 0.42, 2, 3), (0.0, 1.27, 0.46, 0.54, 3, 0), (0.62, 1.3, 0.34, 0.42, 4, -5), (1.12, 1.2, 0.34, 0.42, 5, 4), (0.15, 0.48, 0.78, 0.6, 'mapa', -2), (1.02, 0.55, 0.5, 0.62, 'jornal', 3), (-0.55, 0.32, 0.4, 0.3, 'nota', -6))
    for x, y, w, h, tipo, giro in folhas:
        with p.frame(x, y, 0.0315, 0, 0, giro):
            cx(p, -w / 2, -h / 2, 0, w / 2, h / 2, 0.005, 'EyeWhite', 0.0)
            t = Pintura(p, -w / 2 + 0.02, -h / 2 + 0.02, w / 2 - 0.02, h / 2 - 0.02, 0.0105)
            if tipo == 'mapa':
                t.ret(0, 0, 1, 1, 'GlacierIce')
                t.pol([(0.05, 0.1), (0.5, 0.04), (0.92, 0.3), (0.86, 0.8), (0.5, 0.95), (0.16, 0.8), (0.22, 0.45)], 'Snow')
                t.traco([(0.2, 0.2), (0.45, 0.4), (0.5, 0.62), (0.8, 0.7)], 0.016, 'WormSkin')
                t.pol([(0.6, 0.72), (0.68, 0.86), (0.76, 0.72)], 'SlateRock')
                for u, v in ((0.68, 0.7), (0.44, 0.4), (0.24, 0.22)): t.bola(u, v, 0.045, 'CrabRed')
            elif tipo == 'jornal':
                t.ret(0, 0, 1, 1, 'Bone')
                t.ret(0.06, 0.84, 0.94, 0.95, 'CharLens')
                t.ret(0.06, 0.45, 0.6, 0.78, 'WolfGray')
                t.pol([(0.2, 0.45), (0.24, 0.62), (0.33, 0.7), (0.42, 0.62), (0.46, 0.45)], 'CharLens')
                for k in range(9): t.ret(0.06, 0.05 + k * 0.042, 0.94 if k % 3 else 0.7, 0.068 + k * 0.042, 'WolfGray', False)
            elif tipo == 'nota':
                t.ret(0, 0, 1, 1, 'BlossomYellow')
                for k in range(4): t.ret(0.1, 0.18 + k * 0.18, 0.9 if k != 0 else 0.5, 0.24 + k * 0.18, 'BossReserved02', False)
            else:
                chapeu, pele, terno = (('CharLens', 'WormSkin', 'CharLens'), ('BarkDark', 'DeepSkin', 'BossReserved02'), ('WolfGray', 'WormSkin', 'BarkDark'), ('CharLens', 'WormSkin', 'CastleBannerDark'), (None, 'DeepSkin', 'CastleBanner'), ('Bone', 'BruteLight', 'CharLens'))[tipo]
                t.faixas(0, 1, ('WolfGray', 'StoneDust', 'Bone'))
                t.pol([(0.08, 0), (0.14, 0.24), (0.36, 0.34), (0.64, 0.34), (0.86, 0.24), (0.92, 0)], terno)
                t.pol([(0.4, 0.34), (0.5, 0.1), (0.6, 0.34)], 'EyeWhite')
                t.pol([(0.47, 0.31), (0.44, 0.06), (0.5, 0.0), (0.56, 0.06), (0.53, 0.31)], 'CrabRed')
                t.bola(0.5, 0.52, 0.17, pele, achata=1.25)
                for u in (0.43, 0.57): t.bola(u, 0.55, 0.02, 'CharLens', 8, sobe=False)
                t.sobe()
                if tipo in (0, 2, 3): t.pol([(0.4, 0.45), (0.5, 0.48), (0.6, 0.45), (0.56, 0.425), (0.44, 0.425)], 'BarkDark')
                if chapeu:
                    t.pol([(0.2, 0.64), (0.8, 0.64), (0.76, 0.7), (0.24, 0.7)], chapeu)
                    t.pol([(0.31, 0.7), (0.69, 0.7), (0.64, 0.88), (0.5, 0.84), (0.36, 0.88)], chapeu)
                    t.ret(0.31, 0.7, 0.69, 0.735, 'CrabRed')
                else: t.pol([(0.3, 0.4), (0.27, 0.66), (0.38, 0.8), (0.62, 0.8), (0.73, 0.66), (0.7, 0.4), (0.66, 0.6), (0.5, 0.72), (0.34, 0.6)], 'BarkDark')
    pinos = [(x, y + h / 2 - 0.035) for x, y, w, h, *_ in folhas]
    for q, (x, y) in enumerate(pinos): p.torno([(0.012, 0), (0.01, 0.012), (0.016, 0.02), (0.012, 0.028)], ('CrabRed', 'BossReserved07', 'BlossomYellow')[q % 3], 8, (x, y, 0.036), 'z', em='d')
    for a, c in ((0, 3), (1, 3), (2, 1), (3, 4), (4, 5), (3, 6), (5, 7), (6, 8), (6, 7)):
        (x0, y0), (x1, y1) = pinos[a], pinos[c]
        p.cano([(x0, y0, 0.054), ((x0 + x1) / 2, (y0 + y1) / 2 - 0.02, 0.052), (x1, y1, 0.054)], 0.0045, 'CrabRed', 5, em='d')


@fino('pf_caixa_familia', 1.0, 0.72, 0.86, 'engradado apreendido da Família: selo dourado, garrafas na palha e etiqueta de prova', variantes=3, tampos=[(0.62, -0.48, 0.48, -0.34, 0.34)])
def caixaFamilia(p, rng, i):
    h = 0.6
    for x in (-1, 1):
        for z in (-1, 1): cx(p, x * 0.49, 0, z * 0.35, x * 0.42, h, z * 0.28, 'WoodDark', 0.006)
    for k in range(4):
        y0, y1 = 0.03 + k * 0.143, 0.16 + k * 0.143
        for z in (-1, 1): cx(p, -0.47, y0, z * 0.345, 0.47, y1, z * 0.32, 'WoodLight' if (k + i) % 2 else 'PlankLight', 0.005)
        for x in (-1, 1): cx(p, x * 0.485, y0, -0.33, x * 0.46, y1, 0.33, 'PlankLight' if (k + i) % 2 else 'WoodLight', 0.005)
    cx(p, -0.46, 0.02, -0.32, 0.46, 0.05, 0.32, 'WoodDark', 0.0)
    t = Pintura(p, -0.2, 0.14, 0.2, 0.5, 0.3512)
    t.bola(0.5, 0.5, 0.48, 'AgedGold', 26)
    t.bola(0.5, 0.5, 0.41, 'CastleBannerDark', 26)
    t.pol([(1 - u, v) for u, v in ((0.36, 0.26), (0.36, 0.74), (0.58, 0.74), (0.66, 0.66), (0.66, 0.56), (0.59, 0.51), (0.68, 0.45), (0.68, 0.33), (0.6, 0.26))], 'AgedGold')
    for y in (0.33, 0.56): t.ret(0.43, y, 0.55, y + 0.11, 'CastleBannerDark')
    if i % 3 == 0:
        for k in range(6): cx(p, -0.49 + k * 0.165, h, -0.35, -0.335 + k * 0.165, h + 0.025, 0.35, 'WoodLight' if k % 2 else 'PlankLight', 0.005)
    else:
        p.folha([[Vector((-0.45 + 0.9 * a / 8, 0.47 + 0.03 * math.sin(a * 2.1 + b * 1.7), -0.31 + 0.62 * b / 6)) for b in range(7)] for a in range(9)], 'Hay', 0.02, False)
        for k in range(6):
            x, z = -0.32 + (k % 3) * 0.32, -0.14 + (k // 3) * 0.28
            p.torno([(0.05, 0.42), (0.052, 0.62), (0.045, 0.68), (0.019, 0.75)], 'PineDark', 12, (x, 0, z), tampas=(True, False))
            p.torno([(0.02, 0.745), (0.019, 0.8), (0.024, 0.805), (0.022, 0.85), (0.0, 0.86)], 'AgedGold', 10, (x, 0, z), tampas=(True, False))
    with p.frame(0.33, 0.44, 0.353, 0, 0, -8):
        cx(p, -0.09, -0.12, 0, 0.09, 0.07, 0.006, 'BlossomYellow', 0.0)
        t = Pintura(p, -0.08, -0.11, 0.08, 0.06, 0.0115)
        t.ret(0, 0.72, 1, 1, 'CrabRed')
        for k in range(3): t.ret(0.1, 0.14 + k * 0.18, 0.9, 0.2 + k * 0.18, 'CharLens', False)


@fino('pf_relogio_torre', 2.3, 0.3, 2.3, 'mostrador de relógio de torre parado às 3:47, com geada', onde='parede', solido=None, fora=True)
def relogioTorre(p, rng, i):
    with p.frame(0, 1.15, 0):
        p.torno([(1.14, 0), (1.15, 0.1), (1.09, 0.17), (1.0, 0.18), (0.97, 0.1)], 'AgedGold', 48, (0, 0, 0), 'z', (False, False))
        p.torno([(1.0, 0.06), (0.0, 0.0601)], 'EyeWhite', 48, (0, 0, 0), 'z', (True, False))
        t = Pintura(p, -0.96, -0.96, 0.96, 0.96, 0.108)
        t.bola(0.5, 0.5, 0.5, 'EyeWhite', 48)
        t.bola(0.5, 0.5, 0.33, 'Bone', 40)
        t.bola(0.5, 0.5, 0.315, 'EyeWhite', 40)
        for k in range(60):
            a, l = math.tau * k / 60, 0.44 if k % 5 else 0.36
            t.traco([(0.5 + math.sin(a) * l, 0.5 + math.cos(a) * l), (0.5 + math.sin(a) * 0.47, 0.5 + math.cos(a) * 0.47)], 0.016 if k % 5 else 0.06, 'CharLens', False)
        t.sobe()
        for a, l, w in ((-3.783 / 12 * math.tau, 0.52, 0.05), (-47 / 60 * math.tau, 0.82, 0.036)):
            s, c = math.sin(a), math.cos(a)
            laminaFina(p, [(-w * 0.5, -0.16), (w * 0.5, -0.16), (w, l * 0.6), (0, l), (-w, l * 0.6)], 0.012, 'CharLens', lambda u, v, q, s=s, c=c, z=0.113 if w > 0.04 else 0.1255: (u * c + v * s, -u * s + v * c, z + q), 0.004)
        p.torno([(0.075, 0.1), (0.07, 0.2), (0.0, 0.215)], 'AgedGold', 16, (0, 0, 0), 'z')
        arco_ = [math.pi * (1.16 + 0.68 * k / 16) for k in range(17)]
        p.cano([(math.cos(a) * 1.0, math.sin(a) * 1.0 + 0.02, 0.13) for a in arco_], [0.03 + 0.085 * math.sin(k / 16 * math.pi) ** 0.7 * (1 + 0.2 * math.sin(k * 2.1)) for k in range(17)], 'Snow', 10)
        for k in range(2, 15, 2): p.torno([(0.035, 0.02), (0.0, -0.2 - 0.2 * abs(math.sin(k * 1.3)))], 'GlacierIce', 6, (math.cos(arco_[k]) * 1.08, math.sin(arco_[k]) * 1.08, 0.12), em='d')


@fino('pf_brasao', 1.3, 0.16, 1.55, 'brasão de Pedra Fria: pinheiro, antena e rio; base a 1,3 m', onde='parede', solido=None)
def brasaoPf(p, rng, i):
    forma = [(0, 0), (0.34, 0.2), (0.56, 0.52), (0.62, 0.95), (0.6, 1.4), (0.3, 1.36), (0, 1.46), (-0.3, 1.36), (-0.6, 1.4), (-0.62, 0.95), (-0.56, 0.52), (-0.34, 0.2)]
    laminaFina(p, [(u * 1.05, 0.73 + (v - 0.73) * 1.05 + 0.04) for u, v in forma], 0.05, 'AgedGold', lambda u, v, t: (u, v, t), 0.012)
    laminaFina(p, [(u * 0.95, 0.73 + (v - 0.73) * 0.95 + 0.04) for u, v in forma], 0.03, 'BossReserved02', lambda u, v, t: (u, v, 0.045 + t), 0.008)
    z = 0.076
    laminaFina(p, [(-0.52, 0.52), (0.52, 0.52), (0.36, 0.3), (0, 0.1), (-0.36, 0.3)], 0.012, 'GlacierIce', lambda u, v, t: (u, v + 0.02, z + t), 0.003)
    laminaFina(p, [(-0.55, 0.56), (-0.3, 0.86), (-0.1, 0.7), (0.16, 0.98), (0.55, 0.56)], 0.014, 'Snow', lambda u, v, t: (u, v, z + t), 0.003)
    for k, (w, y) in enumerate(((0.17, 0.62), (0.14, 0.78), (0.1, 0.93))): laminaFina(p, [(-0.3 - w, y), (-0.3 + w, y), (-0.3, y + 0.24)], 0.022, 'PineMid', lambda u, v, t, k=k: (u, v, z + 0.013 + k * 0.006 + t), 0.004)
    p.cano([(0.26, 0.72, z + 0.02), (0.26, 1.16, z + 0.02)], 0.014, 'AgedGold', 6)
    for y, w in ((0.84, 0.09), (0.98, 0.07), (1.12, 0.05)): p.cano([(0.26 - w, y, z + 0.022), (0.26 + w, y, z + 0.022)], 0.009, 'AgedGold', 6, em='d')
    p.torno([(0.0, -0.02), (0.03, 0), (0.0, 0.03)], 'CrabRed', 8, (0.26, 1.2, z + 0.02))


@fino('pf_moto_neve', 1.24, 2.96, 1.32, 'moto de neve da polícia: esquis, esteira, para-brisa e baú; frente em +z', fora=True, centra='xy', frente=0.6, solido=[(-0.4, 0, -1.35, 0.4, 0.85, 1.05)])
def motoNeve(p, rng, i):
    corpo, faixa, borracha = 'BossReserved02', 'EyeWhite', 'CharLens'
    voltas = [(-1.28, 0.2), (-1.2, 0.05), (-1.0, 0.0), (0.05, 0.0), (0.22, 0.05), (0.3, 0.17), (0.22, 0.32), (0.05, 0.4), (-1.05, 0.42), (-1.24, 0.36)]
    laminaFina(p, voltas, 0.44, borracha, lambda z, y, t: (-0.22 + t, y, z), 0.01)
    for (z0, y0), (z1, y1) in zip(voltas, voltas[1:] + voltas[:1]):
        n = max(1, round(math.hypot(z1 - z0, y1 - y0) / 0.11))
        dx, dy = z1 - z0, y1 - y0
        l = math.hypot(dx, dy)
        for q in range(n):
            t = (q + 0.5) / n
            z, y = z0 + dx * t, y0 + dy * t
            nz, ny = dy / l, -dx / l
            if ny > 0.3: continue
            p.face([Vector((s * 0.2, y + ny * a + dy / l * b, z + nz * a + dx / l * b)) for s, a, b in ((-1, 0.022, -0.02), (1, 0.022, -0.02), (1, 0.022, 0.02), (-1, 0.022, 0.02))][::-1], 'WolfGray')
    for s in (-1, 1):
        for z, r in ((-1.06, 0.15), (-0.72, 0.1), (-0.4, 0.1), (-0.1, 0.1), (0.1, 0.15)): p.torno([(r, 0), (r, 0.02), (r * 0.5, 0.035), (r * 0.3, 0.05)], acoEscuro if r < 0.12 else aco, 16, (s * 0.22, r + 0.03 if r < 0.12 else 0.2, z), 'x') if s > 0 else p.torno([(r * 0.3, -0.05), (r * 0.5, -0.035), (r, -0.02), (r, 0)], acoEscuro if r < 0.12 else aco, 16, (s * 0.22, r + 0.03 if r < 0.12 else 0.2, z), 'x')
        cx(p, s * 0.23, 0.36, -1.22, s * 0.47, 0.41, 0.42, corpo, 0.012)
        cx(p, s * 0.45, 0.4, -1.1, s * 0.47, 0.44, 0.3, faixa, 0.0, 'd')
        varreFina(p, [(s * 0.5, 0.06, -0.02 + 0.3), (s * 0.5, 0.03, 0.6), (s * 0.5, 0.03, 1.15), (s * 0.5, 0.1, 1.38), (s * 0.5, 0.24, 1.5)], 0.15, 0.028, 'JumpOrange', (1, 0, 0), n=2, liso=True)
        p.cano([(s * 0.5, 0.05, 0.62), (s * 0.5, 0.22, 0.86), (s * 0.5, 0.05, 1.12)], 0.016, aco, 8)
        p.cano([(s * 0.5, 0.2, 0.86), (s * 0.44, 0.48, 0.8)], 0.035, borracha, 10)
        for q in range(6): p.torno([(0.05, -0.012), (0.056, 0), (0.05, 0.012)], 'JumpOrange', 12, (s * (0.49 - q * 0.0075), 0.24 + q * 0.037, 0.853 - q * 0.008), em='d')
        p.cano([(s * 0.5, 0.16, 0.86), (s * 0.2, 0.3, 0.55)], 0.02, aco, 8)
        p.cano([(s * 0.44, 0.46, 0.8), (s * 0.2, 0.48, 0.66)], 0.02, aco, 8)
    secoes = [(-0.12, 0.26, 0.4, 0.66), (0.1, 0.33, 0.34, 0.78), (0.35, 0.37, 0.28, 0.82), (0.65, 0.37, 0.26, 0.78), (0.92, 0.32, 0.27, 0.66), (1.1, 0.22, 0.31, 0.54), (1.16, 0.12, 0.35, 0.47)]
    perfil = lambda w, y0, y1: [(-w * 0.75, y0), (-w, y0 + (y1 - y0) * 0.25), (-w, y0 + (y1 - y0) * 0.62), (-w * 0.72, y0 + (y1 - y0) * 0.92), (-w * 0.25, y1), (w * 0.25, y1), (w * 0.72, y0 + (y1 - y0) * 0.92), (w, y0 + (y1 - y0) * 0.62), (w, y0 + (y1 - y0) * 0.25), (w * 0.75, y0)]
    p.aneis([[(x, y, z) for x, y in perfil(w, a, b)] for z, w, a, b in secoes], corpo, (True, True), True)
    for s in (-1, 1):
        p.torno([(0.075, 0), (0.08, 0.02), (0.06, 0.035)], 'EyeWhite', 14, (s * 0.14, 0.53, 1.06), 'z')
        for q in range(3): cx(p, s * 0.366, 0.46 + q * 0.05, 0.42, s * 0.378, 0.48 + q * 0.05, 0.62, borracha, 0.0, 'd')
    malhaFina(p, lambda u, v: Vector(((u - 0.5) * 0.6 * (1 - 0.35 * v), 0.77 + 0.42 * v, 0.62 - 0.28 * v - 0.28 * (2 * u - 1) ** 2)), 8, 4, 'GlacierIce', 0.014)
    macio(p, -0.17, 0.4, -1.0, 0.17, 0.6, -0.02, borracha, 0.06, n=3)
    macio(p, -0.18, 0.58, -0.98, 0.18, 0.68, -0.08, 'CharStrap', 0.07, n=3)
    p.cano([(0, 0.72, 0.18), (0, 0.98, 0.08)], 0.022, acoEscuro, 8)
    p.cano([(-0.34, 0.98, -0.06), (-0.2, 1.0, 0.07), (0.2, 1.0, 0.07), (0.34, 0.98, -0.06)], 0.016, acoEscuro, 8)
    for s in (-1, 1): p.cano([(s * 0.3, 0.985, -0.02), (s * 0.37, 0.975, -0.09)], 0.024, borracha, 8)
    cx(p, -0.22, 0.42, -1.34, 0.22, 0.5, -0.98, acoEscuro, 0.008)
    macio(p, -0.21, 0.5, -1.34, 0.21, 0.82, -1.03, faixa, 0.04, n=2)
    cx(p, -0.214, 0.6, -1.345, 0.214, 0.68, -1.025, corpo, 0.0, 'd')
    p.cano([(0.17, 0.8, -1.3), (0.17, 1.12, -1.3)], 0.012, acoEscuro, 6)
    p.torno([(0.05, 1.1), (0.052, 1.2), (0.03, 1.225)], 'BossReserved07', 12, (0.17, 0, -1.3))
    for s in (-1, 1): p.torno([(0.03, 0), (0.03, 0.012)], 'CrabRed', 10, (s * 0.12, 0.56, -1.36), 'z')


if __name__ == '__main__': trabalha(__file__, {'predios': [n for n in acervo if n.startswith('pf_') or n == 'termometro_pf']})
