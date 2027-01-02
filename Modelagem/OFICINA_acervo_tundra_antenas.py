from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_ferragem import refaz, paraf, parafs, quatro, placaFina, manometro, argolaCano, venezianas, puxador, etiqueta, rodado
from OFICINA_acervo_forma_lazer import macio, cx, ripa, tor as torno_, tubo as mangueira_, aro as aro_, spline as spline_, letreiro as letras_, arte, bolha, garrafa, rebites, pele

laranja, branco, grafite, prata = 'AirlinerOrange', 'EyeWhite', 'SteelGrayDark', 'SteelGrayLight'
neve_, sombra_ = 'Snow', 'SnowMid'


def tor(p, perfil, cor, n=16, c=(0, 0, 0), eixo='y', tampas=(True, True), em='k', **op):
    r = max(q[0] for q in perfil)
    return torno_(p, perfil, cor, min(n, 6 if r < 0.02 else 8 if r < 0.04 else 10 if r < 0.08 else n), c, eixo, tampas, em, **op)


def mangueira(p, pts, r, cor, n=8, **op): return mangueira_(p, pts, r, cor, min(n, 3 if r < 0.006 else 4 if r < 0.01 else 5 if r < 0.03 else n), **op)


def aro(p, c, R, r, cor, eixo='y', n=20, m=8, **op): return aro_(p, c, R, r, cor, eixo, min(n, 10 if R < 0.06 else 14 if R < 0.2 else n), min(m, 4 if r < 0.012 else 5 if r < 0.02 else m), **op)


def spline(pts, passos=4, fechado=False): return spline_(pts, min(passos, 3), fechado)


def circ(cx_, cy, r, n=20, giro=0.0): return [(cx_ + math.cos(math.tau * i / n + giro) * r, cy + math.sin(math.tau * i / n + giro) * r) for i in range(n)]


def tela(p, x, y, z, w, h, onda_=0, cor='LightBladeGreen'):
    cx(p, x - w / 2 - 0.045, y - h / 2 - 0.045, z - 0.05, x + w / 2 + 0.045, y + h / 2 + 0.045, z + 0.02, grafite, 0.012)
    arte(p, [([(x - w / 2, y - h / 2), (x + w / 2, y - h / 2), (x + w / 2, y + h / 2), (x - w / 2, y + h / 2)], 'DeepBlack')] + [([(x - w / 2, y + v * h - 0.0025), (x + w / 2, y + v * h - 0.0025), (x + w / 2, y + v * h + 0.0025), (x - w / 2, y + v * h + 0.0025)], 'PaintGreen') for v in (-0.25, 0, 0.25)] + [([(x + u * w - 0.0025, y - h / 2), (x + u * w + 0.0025, y - h / 2), (x + u * w + 0.0025, y + h / 2), (x + u * w - 0.0025, y + h / 2)], 'PaintGreen') for u in (-0.3, -0.1, 0.1, 0.3)], z + 0.026)
    pts = []
    for i in range(19):
        u = i / 18 - 0.5
        v = (math.sin(u * 22) * 0.3 * math.exp(-u * u * 9), math.sin(u * 38) * 0.22, 0.34 * math.exp(-((u + 0.18) * 15) ** 2) + 0.22 * math.exp(-((u - 0.2) * 20) ** 2) - 0.3 + 0.03 * math.sin(i * 5.1))[onda_ % 3]
        pts.append((x + u * w * 0.94, y + v * h, z + 0.032))
    mangueira(p, pts, 0.0045, cor, 4, em='g')


def botao(p, x, y, z, r=0.022, cor=grafite):
    tor(p, [(r * 1.15, 0), (r * 0.9, r * 1.0), (r * 0.6, r * 1.2)], cor, 12, (x, y, z), 'z', (False, True))
    p.face([(x - r * 0.1, y, z + r * 1.23), (x + r * 0.1, y, z + r * 1.23), (x + r * 0.1, y + r * 0.6, z + r * 1.23), (x - r * 0.1, y + r * 0.6, z + r * 1.23)], branco, 'd')


def lampada_(p, x, y, z, cor, r=0.016):
    tor(p, [(r * 1.4, 0), (r * 1.4, r * 0.4), (r, r * 0.45)], prata, 10, (x, y, z), 'z', (False, False), 'd')
    tor(p, [(r, r * 0.3), (r * 0.85, r * 0.9), (r * 0.4, r * 1.2)], cor, 10, (x, y, z), 'z', (False, True), 'g')


def fone(p, x, y, z, yaw=0):
    with p.frame(x, y, z, yaw):
        aro(p, (0, 0.0, 0), 0.085, 0.009, 'CharStrap', 'z', 16, 6, de=5, ate=175)
        for s in (-1, 1): tor(p, [(0.03, -0.02), (0.042, -0.014), (0.042, 0.008), (0.03, 0.02)], 'CharStrap' if s < 0 else laranja, 12, (s * 0.085, -0.01, 0), 'x')


@refaz('ant_console', 2.30, 0.95, 1.42, 'mesa de escuta com osciloscópios, fones e microfone; operador em +z', frente=0.8, variantes=3, luz=(0, 1.2, 0.5), brilho=('LightBladeGreen', 3.0, 0.5))
def antConsole(p, rng, i):
    for s in (-1, 1):
        cx(p, s * 0.86 - 0.26, 0.06, -0.42, s * 0.86 + 0.26, 0.72, 0.16, laranja, 0.012)
        cx(p, s * 0.86 - 0.23, 0, -0.38, s * 0.86 + 0.23, 0.06, 0.12, grafite)
        for q in range(3):
            cx(p, s * 0.86 - 0.235, 0.09 + q * 0.21, 0.16, s * 0.86 + 0.235, 0.28 + q * 0.21, 0.178, branco, 0.006)
            puxador(p, s * 0.86, 0.22 + q * 0.21, 0.178, 0.16, prata)
    cx(p, -0.6, 0.12, -0.42, 0.6, 0.72, -0.38, branco)
    macio(p, -1.15, 0.72, -0.44, 1.15, 0.77, 0.46, branco, 0.06, 0.012)
    p.prisma([(-0.44, 0.77), (-0.02, 0.77), (-0.02, 0.83), (-0.24, 1.38), (-0.44, 1.38)], 'x', -1.1, 1.1, laranja)
    for s in (-1, 1): p.prisma([(-0.45, 0.768), (0.0, 0.768), (0.0, 0.84), (-0.235, 1.41), (-0.45, 1.41)], 'x', s * 1.12 - 0.02, s * 1.12 + 0.02, branco)
    with p.frame(0, 1.105, -0.127, 0, -21.8):
        for q, x in enumerate((-0.76, -0.2, 0.36)): tela(p, x, 0.06, 0.02, 0.4, 0.28, q + i, ('LightBladeGreen', 'LumeCyan', 'HotSpark')[(q + i) % 3])
        for q in range(4): botao(p, -0.95 + q * 0.13, -0.2, 0.004, 0.02)
        for q in range(4): botao(p, -0.36 + q * 0.11, -0.2, 0.004, 0.016, 'HullRed' if q == 3 else grafite)
        manometro(p, 0.72, 0.13, 0.006, 0.075, 30 + i * 50)
        manometro(p, 0.92, 0.13, 0.006, 0.075, -60 + i * 40)
        for q in range(6): lampada_(p, 0.68 + q * 0.06, -0.02, 0.004, ('NadirRed', 'LightBladeGreen', 'HotSpark')[(q * 2 + i) % 3], 0.013)
        for q in range(8): cx(p, 0.18 + q * 0.105, -0.24, 0.0, 0.2 + q * 0.105, -0.16, 0.014, prata), tor(p, [(0.007, 0), (0.01, 0.05)], prata, 6, (0.19 + q * 0.105, -0.2 + 0.01 * ((q + i) % 2), 0.014), 'z', em='d')
    for q in range(3): placaFina(p, ('BANDA A', 'GELO', 'BARCOS')[(q + i) % 3], -0.76 + q * 0.56, 1.44 - 0.09, -0.21, 0.3, 0.055, branco, 'CharStrap', parafuso=False)
    tor(p, [(0.05, 0.0), (0.05, 0.014), (0.02, 0.02)], grafite, 14, (0.72, 0.77, 0.26))
    mangueira(p, spline([(0.72, 0.785, 0.26), (0.7, 0.92, 0.24), (0.6, 1.02, 0.28), (0.5, 1.01, 0.34)], 4), 0.007, prata, 6)
    tor(p, [(0.014, -0.02), (0.024, 0.0), (0.024, 0.045), (0.012, 0.058)], grafite, 12, (0.49, 1.01, 0.335), 'z')
    with p.frame(-0.62, 0.783, 0.25, 25, -90): fone(p, 0, 0, 0)
    mangueira(p, spline([(-0.7, 0.778, 0.22), (-0.86, 0.778, 0.16), (-0.9, 0.778, 0.02), (-0.8, 0.8, -0.03)], 4), 0.006, 'CharStrap', 5)
    cx(p, -0.2, 0.77, 0.08, 0.14, 0.776, 0.36, 'Paper')
    for q in range(6): cx(p, -0.17, 0.776, 0.31 - q * 0.04, 0.08 - 0.05 * (q % 3), 0.7768, 0.318 - q * 0.04, 'ClothNavy', 0, 'd')
    mangueira(p, [(0.02, 0.786, 0.12), (0.14, 0.786, 0.3)], 0.006, 'HullRed', 6)
    tor(p, [(0.032, 0), (0.038, 0.01), (0.038, 0.09), (0.032, 0.09), (0.03, 0.02)], 'HullRed' if i == 1 else branco, 14, (0.98, 0.77, 0.24), tampas=(True, True))
    aro(p, (1.025, 0.82, 0.24), 0.024, 0.006, 'HullRed' if i == 1 else branco, 'z', 12, 5)


@refaz('ant_console_mestre', 3.10, 1.18, 2.10, 'console central da Rede Aurora: alavanca, volante de alinhar a antena e três luzes dos retransmissores; operador em +z', frente=1.5, luz=(0, 1.6, 0.6), brilho=('HotSpark', 4.0, 0.7))
def antMestre(p, rng, i):
    cx(p, -1.45, 0, -0.5, 1.45, 0.08, 0.3, grafite)
    cx(p, -1.5, 0.08, -0.55, 1.5, 0.8, 0.22, laranja, 0.015)
    for x in (-1.0, 0.0, 1.0):
        cx(p, x - 0.42, 0.16, 0.22, x + 0.42, 0.74, 0.236, branco, 0.006)
        venezianas(p, x - 0.3, x + 0.3, 0.24, 0.42, 0.24, 5, prata)
        parafs(p, quatro(x, 0.45, 0.236, 0.38, 0.25))
    macio(p, -1.55, 0.8, -0.57, 1.55, 0.85, 0.56, branco, 0.08, 0.014)
    p.prisma([(-0.57, 0.85), (-0.1, 0.85), (-0.1, 0.9), (-0.34, 1.5), (-0.57, 1.5)], 'x', -1.5, 1.5, grafite)
    cx(p, -1.5, 1.5, -0.57, 1.5, 2.02, -0.36, laranja, 0.015)
    macio(p, -1.3, 1.56, -0.4, 1.3, 1.97, -0.35, branco, 0.03, 0.008, eixo='z')
    formas = [([(-1.24, 1.6), (1.24, 1.6), (1.24, 1.93), (-1.24, 1.93)], 'ClothNavy')]
    for a, b in (((-0.9, 1.68), (0, 1.86)), ((0.05, 1.67), (0, 1.86)), ((0.95, 1.72), (0, 1.86))):
        d = Vector((b[0] - a[0], b[1] - a[1])).normalized() * 0.006
        formas.append(([(a[0] - d.y, a[1] + d.x), (a[0] + d.y, a[1] - d.x), (b[0] + d.y, b[1] - d.x), (b[0] - d.y, b[1] + d.x)], 'HotSpark', 'g'))
    formas.append((circ(0, 1.86, 0.045), 'HotSpark', 'g'))
    for x, y in ((-0.9, 1.68), (0.05, 1.67), (0.95, 1.72)): formas += [(circ(x, y, 0.06), branco), (circ(x, y, 0.045), 'NadirRed', 'g')]
    arte(p, formas, -0.345)
    letras_(p, 'REDE AURORA', (0.62, 1.86, -0.342), 0.07, branco, em='d', largura=0.8)
    with p.frame(0, 1.2, -0.215, 0, -21.8):
        for q, x in enumerate((-1.12, -0.62)): tela(p, x, 0.06, 0.02, 0.36, 0.3, q, ('LightBladeGreen', 'HotSpark')[q])
        for q in range(3): manometro(p, 0.72 + q * 0.26, 0.12, 0.006, 0.1, -50 + q * 40)
        for q in range(5): botao(p, 0.62 + q * 0.16, -0.14, 0.004, 0.026, 'HullRed' if q == 0 else 'CharStrap')
        for q in range(6): lampada_(p, -1.26 + q * 0.13, -0.18, 0.004, ('LightBladeGreen', 'HotSpark', 'NadirRed')[q % 3], 0.016)
        placaFina(p, 'ALINHAR', 0.0, 0.19, 0.004, 0.42, 0.09, branco, 'CharStrap', parafuso=False)
        tor(p, [(0.05, 0), (0.05, 0.05), (0.03, 0.06), (0.03, 0.1)], prata, 14, (0, -0.02, 0.0), 'z')
        aro(p, (0, -0.02, 0.1), 0.15, 0.014, 'HullRed', 'z', 24, 8)
        for q in range(5):
            a = math.tau * q / 5
            mangueira(p, [(0, -0.02, 0.09), (math.cos(a) * 0.15, -0.02 + math.sin(a) * 0.15, 0.1)], 0.009, prata, 6)
        tor(p, [(0.012, 0.0), (0.016, 0.05), (0.01, 0.06)], 'CharStrap', 10, (0.15, -0.02, 0.1), 'z')
    cx(p, 0.62, 0.85, 0.02, 0.98, 0.9, 0.42, grafite)
    cx(p, 0.77, 0.9, 0.06, 0.83, 0.905, 0.38, 'DeepBlack')
    mangueira(p, [(0.8, 0.88, 0.2), (0.8, 1.16, 0.1)], 0.016, prata, 8)
    macio(p, 0.74, 1.14, 0.05, 0.86, 1.22, 0.13, 'HullRed', 0.03, 0.02)
    with p.frame(0, 0, -0.55, 180):
        for x in (-1.0, 0.0, 1.0):
            cx(p, x - 0.42, 0.18, 0, x + 0.42, 0.74, 0.016, branco, 0.006)
            venezianas(p, x - 0.3, x + 0.3, 0.3, 0.6, 0.02, 6, prata)
        cx(p, -1.35, 0.95, 0, 1.35, 1.42, 0.03, prata, 0.008)
        for x in (-0.9, -0.3, 0.3, 0.9): mangueira(p, spline([(x, 1.2, 0.02), (x, 1.1, 0.08), (x + 0.1, 0.5, 0.07), (x + 0.1, 0.0, 0.06)], 3), 0.024, 'CharStrap' if x < 0 else laranja, 6)
        letras_(p, 'NÃO DESLIGUE', (0, 1.74, 0.03), 0.16, branco, em='d', largura=1.9)
    for q in range(10): cx(p, -1.1 + q * 0.12, 0.85, 0.16, -1.02 + q * 0.12, 0.875, 0.24, (branco, 'HotSpark', 'HullRed')[q % 5 // 2], 0.005)
    with p.frame(-1.25, 0.863, 0.38, -30, -90): fone(p, 0, 0, 0)
    tor(p, [(0.07, 0), (0.09, 0.012), (0.09, 0.02), (0.05, 0.014)], branco, 16, (0.32, 0.85, 0.3))
    for q in range(3): mangueira(p, [(0.3 + q * 0.03, 0.872, 0.28), (0.34 + q * 0.02, 0.874, 0.33)], 0.005, 'Paper', 5, em='d')


def carretel(p, x, y, z, r, cheio, cor=prata):
    tor(p, [(r * cheio, 0), (r * cheio, 0.03)], 'WoodDark', 24, (x, y, z), 'z', (False, True))
    for z0 in (z - 0.004, z + 0.034):
        n = 24
        for q in range(3):
            a = math.tau * q / 3
            pts = [(x + math.cos(a + t) * w, y + math.sin(a + t) * w) for t, w in ((-0.42, r * 0.3), (-0.42, r), (-0.2, r), (0, r), (0.2, r), (0.42, r), (0.42, r * 0.3))]
            p.prisma(pts, 'z', z0, z0 + 0.005, cor)
        aro(p, (x, y, z0 + 0.0025), r, 0.007, cor, 'z', 20, 4)
    tor(p, [(r * 0.32, -0.004), (r * 0.32, 0.042), (r * 0.16, 0.05), (r * 0.16, 0.075), (r * 0.1, 0.08)], cor, 16, (x, y, z), 'z')


@refaz('ant_fitas', 1.24, 0.72, 2.24, 'armário de gravação com dois carretéis grandes de fita, cabeçote e medidores; enfileire em x para fazer a parede de fitas', frente=0.8, variantes=3, luz=(0, 1.5, 0.6), brilho=('HotSpark', 2.6, 0.35))
def antFitas(p, rng, i):
    cx(p, -0.6, 0, -0.36, 0.6, 0.1, 0.22, grafite)
    cx(p, -0.62, 0.1, -0.36, 0.62, 2.2, 0.24, (branco, laranja, branco)[i], 0.015)
    cx(p, -0.55, 1.0, 0.24, 0.55, 2.12, 0.255, grafite, 0.006)
    cheio = ((0.9, 0.5), (0.62, 0.82), (0.45, 0.94))[i]
    for s, q in zip((-1, 1), cheio): carretel(p, s * 0.265, 1.78, 0.262, 0.23, q)
    cx(p, -0.24, 1.2, 0.255, 0.24, 1.42, 0.31, prata, 0.01)
    for s in (-1, 1):
        tor(p, [(0.028, 0), (0.028, 0.05), (0.02, 0.055)], prata, 12, (s * 0.36, 1.34, 0.255), 'z')
        mangueira(p, [(s * 0.265 + s * 0.23 * cheio[0 if s < 0 else 1], 1.78, 0.28), (s * 0.388, 1.34, 0.285), (s * 0.24, 1.31, 0.29)], 0.004, 'WoodDark', 4)
    for q in range(3): cx(p, -0.17 + q * 0.13, 1.25, 0.31, -0.09 + q * 0.13, 1.36, 0.325, 'CharStrap', 0.004)
    for q in range(6): lampada_(p, -0.4 + q * 0.16, 1.1, 0.255, ('HotSpark', 'NadirRed', 'LightBladeGreen')[(q + i) % 3], 0.014)
    for q in range(2):
        manometro(p, -0.36 + q * 0.2, 0.86, 0.24, 0.075, -40 + 60 * q + i * 20)
    for q in range(5): botao(p, 0.1 + q * 0.1, 0.86, 0.24, 0.024, 'HullRed' if q == 4 else 'CharStrap')
    for q in range(3):
        cx(p, -0.54, 0.16 + q * 0.2, 0.24, 0.54, 0.33 + q * 0.2, 0.256, (laranja, branco, laranja)[i], 0.006)
        cx(p, -0.46, 0.22 + q * 0.2, 0.256, -0.26, 0.28 + q * 0.2, 0.264, 'Paper', 0)
        puxador(p, 0.2, 0.25 + q * 0.2, 0.256, 0.3, prata)


@refaz('ant_mapa_escuta', 5.00, 0.90, 3.24, 'painel de pé com o mapa de escuta: alfinetes, barbante e raios das antenas; leitor em +z', centra='x', frente=1.5, solido=[(-2.5, 0, -0.1, 2.5, 3.2, 0.1)], luz=(0, 1.5, 0.9), brilho=('PlasterCream', 5.0, 0.8))
def antMapa(p, rng, i):
    for x in (-1.9, 1.9):
        cx(p, x - 0.05, 0.05, -0.05, x + 0.05, 3.2, 0.0, grafite, 0.008)
        cx(p, x - 0.06, 0, -0.45, x + 0.06, 0.06, 0.45, grafite, 0.01)
        ripa(p, (x, 0.05, -0.4), (x, 1.2, -0.03), 0.05, 0.04, grafite)
    for y in (0.75, 2.9): cx(p, -1.9, y, -0.04, 1.9, y + 0.07, 0.0, grafite)
    with p.frame(0, 0.5, 0): mapa_(p, rng)
    with p.frame(0, 0, 0.0, 180):
        for x, y, w, h, cor, t in ((-0.9, 1.9, 1.3, 0.9, 'Paper', 'ESCUTE MAIS'), (0.75, 2.0, 1.5, 0.7, 'MechaYellow', 'FALE MENOS'), (0.7, 1.25, 1.2, 0.5, laranja, 'CHÁ ÀS CINCO')):
            cx(p, x - w / 2, y - h / 2, 0, x + w / 2, y + h / 2, 0.06, cor, 0.006)
            letras_(p, t, (x, y, 0.064), 0.18, 'CharStrap', em='d', largura=w * 0.84)


def mapa_(p, rng):
    cx(p, -2.5, 0, 0, 2.5, 2.7, 0.05, 'WoodDark', 0.015)
    for a, b, c, d in ((-2.5, 0, 2.5, 0.09), (-2.5, 2.61, 2.5, 2.7), (-2.5, 0.09, -2.41, 2.61), (2.41, 0.09, 2.5, 2.61)): cx(p, a, b, 0.05, c, d, 0.085, 'WoodDark', 0.01)
    forma = lambda cx_, cy, rx, ry, k, n=30: [(cx_ + math.cos(math.tau * a / n) * rx * (1 + 0.13 * math.sin(a * 0.84 + k) + 0.07 * math.sin(a * 2.3 + k * 3)), cy + math.sin(math.tau * a / n) * ry * (1 + 0.12 * math.sin(a * 1.05 + k * 2) + 0.06 * math.sin(a * 2.9 + k))) for a in range(n)]
    f = [([(-2.41, 0.09), (2.41, 0.09), (2.41, 2.61), (-2.41, 2.61)], 'IceDark')]
    for q in range(1, 9): f.append(([(-2.41 + q * 0.54, 0.09), (-2.404 + q * 0.54, 0.09), (-2.404 + q * 0.54, 2.61), (-2.41 + q * 0.54, 2.61)], 'Ice'))
    for q in range(1, 5): f.append(([(-2.41, 0.09 + q * 0.5), (2.41, 0.09 + q * 0.5), (2.41, 0.096 + q * 0.5), (-2.41, 0.096 + q * 0.5)], 'Ice'))
    f += [(forma(-0.15, 1.36, 1.35, 0.86, 1), 'SnowMid'), (forma(-0.15, 1.38, 1.24, 0.76, 1), neve_), (forma(-0.5, 1.62, 0.5, 0.3, 4), 'PaintGreen'), (forma(0.45, 1.05, 0.42, 0.22, 7), 'PaintGreen'), (forma(-0.05, 1.42, 0.18, 0.12, 3), 'WolfGray')]
    for cx_, cy, rx, ry, k in ((1.85, 2.05, 0.36, 0.24, 2), (1.9, 0.62, 0.4, 0.22, 5), (-1.95, 0.5, 0.3, 0.2, 9), (-1.95, 2.2, 0.28, 0.2, 6)): f.append((forma(cx_, cy, rx, ry, k, 18), 'SnowMid'))
    arte(p, f, 0.056)
    centro = (-0.05, 1.42)
    alvos = ((-0.95, 1.05, 'HotSpark'), (0.55, 1.75, 'HotSpark'), (0.75, 0.95, 'HotSpark'))
    for q, r in enumerate((0.42, 0.78, 1.12)):
        for k in range(28):
            if k % 2: continue
            a0, a1 = math.tau * k / 28, math.tau * (k + 1) / 28
            p.face([(centro[0] + math.cos(a) * w, centro[1] + math.sin(a) * w, 0.068 + q * 0.002) for a, w in ((a0, r), (a0, r + 0.012), (a1, r + 0.012), (a1, r))], 'HullRed', 'd')
    def alfinete(x, y, cor, em='k'):
        mangueira(p, [(x, y, 0.055), (x, y, 0.1)], 0.004, prata, 5, em='d')
        bolha(p, (x, y, 0.108), 0.022, cor, 10, 6, em)
    alfinete(*centro, 'NadirRed', 'g')
    for x, y, c in alvos:
        alfinete(x, y, c, 'g')
        mangueira(p, [(*centro, 0.092), (x, y, 0.092)], 0.004, 'Red', 4)
    rota = [(2.2, 1.3), (1.75, 1.5), (1.5, 1.05), (1.2, 0.62), (0.4, 0.42), (-0.5, 0.36), (-1.3, 0.6)]
    for a, b in zip(rota, rota[1:]): mangueira(p, [(*a, 0.088), (*b, 0.088)], 0.004, 'MechaYellow', 4)
    for x, y in rota: alfinete(x, y, 'MechaYellow')
    for x, y, g in ((1.55, 2.2, 6), (-2.0, 1.4, -5), (2.05, 1.05, 4), (-1.35, 2.25, -8)):
        with p.frame(x, y, 0.064, 0, 0, g):
            cx(p, -0.15, -0.1, 0, 0.15, 0.1, 0.006, 'Paper', 0)
            for q in range(4): cx(p, -0.12, 0.055 - q * 0.035, 0.006, 0.1 - 0.04 * (q % 2), 0.063 - q * 0.035, 0.0145, 'ClothNavy', 0, 'd')
            bolha(p, (0, 0.085, 0.014), 0.012, 'HullRed', 8, 5)
    placaFina(p, 'MAPA DE ESCUTA', 0, 2.44, 0.066, 1.5, 0.2, branco, 'ClothNavy', parafuso=False)


@refaz('ant_quadro_barcos', 2.20, 0.13, 1.56, 'lousa com os horários dos barcos da Família, bilhete e giz; base a 0,85 m', onde='parede', solido=None)
def antQuadro(p, rng, i):
    cx(p, -1.1, 0.06, 0, 1.1, 1.56, 0.03, 'WoodDark', 0.01)
    cx(p, -1.03, 0.13, 0.03, 1.03, 1.49, 0.036, 'BossReserved02', 0)
    for a, b, c, d in ((-1.1, 0.06, 1.1, 0.13), (-1.1, 1.49, 1.1, 1.56), (-1.1, 0.13, -1.03, 1.49), (1.03, 0.13, 1.1, 1.49)): cx(p, a, b, 0.03, c, d, 0.06, 'PlankLight', 0.008)
    letras_(p, 'BARCOS DA FAMÍLIA', (0, 1.34, 0.04), 0.13, 'MechaYellow', em='d', largura=1.8)
    cx(p, -0.95, 1.255, 0.036, 0.95, 1.262, 0.039, branco, 0, 'd')
    for q, (hora, nome, obs) in enumerate((('02:10', 'DONA CARLOTA', 'UÍSQUE'), ('03:40', 'BEIJA-MÃO', 'NÃO PERGUNTE'), ('04:25', 'TIO GELADO', 'PEIXE (DE VERDADE)'), ('05:00', 'BOA VIAGEM', 'ATRASADO'))):
        y = 1.12 - q * 0.21
        letras_(p, hora, (-0.8, y, 0.04), 0.085, branco, em='d', largura=0.32)
        letras_(p, nome, (-0.26, y, 0.04), 0.075, branco, em='d', largura=0.62)
        letras_(p, obs, (0.55, y, 0.04), 0.07, 'BlossomPink' if q % 2 else 'Ice', em='d', largura=0.78)
    letras_(p, 'LUZ VERMELHA = NÃO VEM', (0, 0.25, 0.04), 0.075, 'HullRed', em='d', largura=1.5)
    cx(p, -1.0, 0.02, 0.0, 1.0, 0.06, 0.12, 'PlankLight', 0.006)
    for q, c in enumerate((branco, 'MechaYellow', 'BlossomPink')): mangueira(p, [(-0.7 + q * 0.14, 0.072, 0.09), (-0.62 + q * 0.14, 0.072, 0.095)], 0.011, c, 8)
    macio(p, 0.45, 0.06, 0.05, 0.62, 0.105, 0.11, 'WolfGray', 0.012, 0.008)


@refaz('ant_painel_rele', 1.34, 0.75, 2.12, 'painel do retransmissor: alavanca grande, chave, mostradores e luz de sinal; operador em +z', frente=1.5, variantes=3, luz=(0, 1.9, 0.5), brilho=('NadirRed', 3.4, 0.7))
def antRele(p, rng, i):
    cor = (laranja, branco, laranja)[i]
    cx(p, -0.64, 0, -0.29, 0.64, 0.1, 0.16, grafite)
    cx(p, -0.66, 0.1, -0.3, 0.66, 1.92, 0.18, cor, 0.018)
    cx(p, -0.58, 0.92, 0.18, 0.58, 1.82, 0.196, branco if cor == laranja else 'WinterShade', 0.006)
    for q, x in enumerate((-0.38, 0.0, 0.38)): manometro(p, x, 1.62, 0.196, 0.11, (-70, 20, 60)[(q + i) % 3])
    placaFina(p, ('NORTE', 'LAGO', 'SERRA')[i], -0.24, 1.4, 0.196, 0.56, 0.12, 'CharStrap', branco)
    for q in range(3): lampada_(p, 0.2 + q * 0.13, 1.4, 0.196, ('NadirRed', 'HotSpark', 'LightBladeGreen')[q], 0.024)
    cx(p, -0.5, 0.98, 0.196, -0.18, 1.3, 0.225, grafite, 0.01)
    cx(p, -0.36, 1.02, 0.22, -0.32, 1.26, 0.24, 'DeepBlack', 0)
    mangueira(p, [(-0.34, 1.22, 0.2), (-0.34, 1.1, 0.4)], 0.016, prata, 8)
    mangueira(p, [(-0.42, 1.09, 0.41), (-0.26, 1.09, 0.41)], 0.022, 'HullRed', 10)
    for q in range(4): botao(p, 0.0 + q * 0.14, 1.2, 0.196, 0.028, 'CharStrap')
    for q in range(4): cx(p, -0.02 + q * 0.14, 1.02, 0.196, 0.02 + q * 0.14, 1.08, 0.208, prata, 0.003), tor(p, [(0.008, 0), (0.012, 0.045)], prata, 8, (q * 0.14, 1.05 + 0.012 * (q % 2), 0.208), 'z', em='d')
    cx(p, -0.58, 0.18, 0.18, 0.58, 0.84, 0.196, cor, 0.006)
    venezianas(p, -0.44, 0.44, 0.26, 0.56, 0.2, 8, prata)
    puxador(p, 0.44, 0.7, 0.196, 0.16, prata)
    parafs(p, quatro(0, 0.51, 0.196, 0.55, 0.3))
    for s in (-1, 1): mangueira(p, spline([(s * 0.5, 1.92, -0.1), (s * 0.5, 2.02, -0.12), (s * 0.44, 2.06, -0.24), (s * 0.44, 2.1, -0.28)], 3), 0.022, 'CharStrap', 8)
    tor(p, [(0.07, 0), (0.07, 0.03), (0.05, 0.035)], grafite, 14, (0, 1.92, 0.0))
    tor(p, [(0.05, 0.03), (0.05, 0.12), (0.03, 0.15)], 'NadirRed', 14, (0, 1.92, 0.0), em='g')


@refaz('ant_baterias', 1.72, 0.62, 1.42, 'estante de baterias grandes ligadas em série com cabo grosso e relógio de carga', frente=0.6, variantes=2)
def antBaterias(p, rng, i):
    for x in (-0.83, 0.83):
        for z in (-0.27, 0.27): cx(p, x - 0.03, 0, z - 0.03, x + 0.03, 1.4, z + 0.03, grafite, 0.006)
    for y in (0.12, 0.76):
        cx(p, -0.86, y, -0.3, 0.86, y + 0.05, 0.3, grafite)
        for q in range(5):
            x = -0.64 + q * 0.32
            cor = ('CharStrap', branco, 'CharStrap', laranja)[(q + i) % 4]
            cx(p, x - 0.13, y + 0.05, -0.21, x + 0.13, y + 0.38, 0.21, cor, 0.014)
            cx(p, x - 0.125, y + 0.38, -0.2, x + 0.125, y + 0.41, 0.2, 'WolfGray' if cor != branco else grafite, 0.006)
            for s, c in ((-1, 'HullRed'), (1, 'CharStrap')): tor(p, [(0.024, 0), (0.024, 0.035), (0.015, 0.04)], c, 10, (x + s * 0.07, y + 0.41, 0.1))
            if q < 4: mangueira(p, spline([(x + 0.07, y + 0.44, 0.1), (x + 0.11, y + 0.5, 0.1), (x + 0.21, y + 0.5, 0.1), (x + 0.25, y + 0.44, 0.1)], 3), 0.012, 'HullRed', 6)
            cx(p, x - 0.09, y + 0.16, 0.21, x + 0.09, y + 0.28, 0.213, 'MechaYellow', 0, 'd')
    mangueira(p, spline([(-0.71, 1.2, 0.1), (-0.78, 1.28, 0.1), (-0.9 + 0.1, 1.0, 0.14), (-0.79, 0.62, 0.12), (-0.71, 0.56, 0.1)], 4), 0.014, 'CharStrap', 6)
    cx(p, 0.42, 1.24, -0.29, 0.8, 1.42, -0.2, branco, 0.01)
    manometro(p, 0.61, 1.33, -0.2, 0.07, 10 + 60 * i)


def pratoCheio(p, x, y, z, comida):
    tor(p, [(0.06, 0), (0.13, 0.018), (0.075, 0.01)], branco, 14, (x, y, z))
    if comida == 0:
        for q in range(7): bolha(p, (x + math.cos(q * 2.4) * 0.03 * (q % 3), y + 0.018, z + math.sin(q * 2.4) * 0.03 * (q % 3)), 0.016, 'BlossomYellow', 7, 4)
        macio(p, x - 0.05, y + 0.012, z - 0.06, x + 0.03, y + 0.034, z - 0.015, 'Leather', 0.014, 0.008)
    elif comida == 1:
        bolha(p, (x, y + 0.012, z), (0.07, 0.03, 0.06), 'MechaYellow', 12, 6)
        for q in range(4): bolha(p, (x + math.cos(q * 1.7) * 0.045, y + 0.034, z + math.sin(q * 1.7) * 0.035), 0.01, 'BushGreen', 6, 4)
    elif comida == 2: tor(p, [(0.09, 0.013), (0.0, 0.017)], 'HullRed', 16, (x, y, z), tampas=(False, False))
    for s, c in ((-0.17, 0), (0.17, 1)):
        mangueira(p, [(x + s, y + 0.006, z - 0.08), (x + s, y + 0.006, z + 0.03)], 0.005, prata, 5, em='d')
        macio(p, x + s - 0.012, y, z + 0.03, x + s + 0.012, y + 0.008, z + 0.09, prata, 0.008, 0.002, em='d')


@refaz('ant_mesa_posta', 2.58, 1.16, 1.07, 'mesa do alojamento com o jantar posto e coberto de geada: seis pratos, panela, vela e jarra', centra='xz')
def antMesa(p, rng, i):
    for x in (-1.12, 1.12):
        for z in (-0.42, 0.42): cx(p, x - 0.035, 0, z - 0.035, x + 0.035, 0.72, z + 0.035, 'WoodDark', 0.008)
        cx(p, x - 0.025, 0.6, -0.42, x + 0.025, 0.72, 0.42, 'WoodDark')
    for z in (-0.44, 0.44): cx(p, -1.12, 0.6, z - 0.02, 1.12, 0.72, z + 0.02, 'WoodDark')
    for q in range(6): cx(p, -1.28, 0.72, -0.555 + q * 0.185, 1.28, 0.76, -0.555 + (q + 1) * 0.185 - 0.006, ('PlankLight', 'WoodLight')[q % 2], 0.006)
    pele(p, [[(-0.95 + u * 1.9 / 10, 0.768 + 0.003 * math.sin(u * 2 + v), -0.2 + v * 0.1) for u in range(11)] for v in range(5)], lambda a, b: 'HullRed' if (a + b) % 2 else branco, 0.005)
    for q, (x, z) in enumerate(((-0.8, 0.37), (0.0, 0.37), (0.8, 0.37), (-0.8, -0.37), (0.0, -0.37), (0.8, -0.37))):
        pratoCheio(p, x, 0.762, z, (0, 1, 2, 1, 3, 0)[q])
        tor(p, [(0.026, 0), (0.034, 0.02), (0.034, 0.1), (0.029, 0.1), (0.024, 0.012)], 'Ice' if q % 2 else 'BossReserved05', 12, (x + 0.24, 0.762, z * 0.62))
    tor(p, [(0.13, 0), (0.16, 0.02), (0.165, 0.15), (0.172, 0.156), (0.155, 0.156), (0.15, 0.1)], laranja, 22, (0.36, 0.776, 0.0))
    tor(p, [(0.15, 0.1), (0.05, 0.12), (0.0, 0.125)], 'MechaYellow', 18, (0.36, 0.776, 0.0), tampas=(False, False))
    for s in (-1, 1): aro(p, (0.36 + s * 0.175, 0.88, 0), 0.03, 0.007, 'CharStrap', 'x', 10, 6)
    mangueira(p, [(0.4, 0.86, 0.02), (0.55, 1.05, 0.06)], 0.009, 'WoodLight', 6)
    tor(p, [(0.055, 0), (0.06, 0.012), (0.018, 0.02), (0.018, 0.06), (0.03, 0.075)], 'Brass', 14, (-0.12, 0.776, 0.0))
    tor(p, [(0.02, 0.07), (0.021, 0.2), (0.012, 0.215)], branco, 12, (-0.12, 0.776, 0.0))
    for q in range(4): mangueira(p, [(-0.12 + math.cos(q * 1.8) * 0.02, 0.975, math.sin(q * 1.8) * 0.02), (-0.12 + math.cos(q * 1.8) * 0.024, 0.94 - 0.02 * q, math.sin(q * 1.8) * 0.024)], 0.006, branco, 5)
    tor(p, [(0.06, 0), (0.085, 0.05), (0.08, 0.14), (0.045, 0.2), (0.055, 0.25), (0.048, 0.25), (0.04, 0.2)], 'Ice', 18, (-0.55, 0.776, 0.02))
    aro(p, (-0.64, 0.92, 0.02), 0.055, 0.009, 'Ice', 'z', 14, 6)
    macio(p, -1.02, 0.776, -0.1, -0.76, 0.85, 0.04, 'Leather', 0.05, 0.03)
    for q in range(12):
        x, z = rng.uniform(-1.24, 1.24), rng.choice((-1, 1)) * rng.uniform(0.5, 0.55)
        bolha(p, (x, 0.759, z), (rng.uniform(0.04, 0.12), 0.012, rng.uniform(0.02, 0.04)), neve_, 8, 4, de=0)


@refaz('ant_champanhe', 0.96, 0.62, 0.62, 'caixa de champanhe da Família com o selo da Rede Aurora, palha e garrafas', variantes=2)
def antChampanhe(p, rng, i):
    for z in (-0.29, 0.29):
        for q in range(3): cx(p, -0.46, 0.02 + q * 0.13, z - 0.012, 0.46, 0.14 + q * 0.13, z + 0.012, ('PlankLight', 'WoodLight', 'PlankLight')[q], 0.004)
        for x in (-0.43, 0.43): cx(p, x - 0.035, 0, z * 1.06 - 0.01, x + 0.035, 0.42, z * 1.06 + 0.01, 'WoodDark', 0.004)
    for x in (-0.46, 0.46):
        for q in range(3): cx(p, x - 0.012, 0.02 + q * 0.13, -0.28, x + 0.012, 0.14 + q * 0.13, 0.28, 'WoodLight', 0.004)
    cx(p, -0.46, 0.01, -0.29, 0.46, 0.04, 0.29, 'WoodDark')
    cx(p, -0.44, 0.04, -0.27, 0.44, 0.24, 0.27, 'HayDark', 0.01)
    for q in range(26):
        x, z = rng.uniform(-0.42, 0.42), rng.uniform(-0.25, 0.25)
        a = rng.uniform(0, 6.3)
        mangueira(p, [(x, 0.24, z), (x + math.cos(a) * 0.05, 0.275, z + math.sin(a) * 0.05), (x + math.cos(a) * 0.1, 0.25, z + math.sin(a) * 0.1)], 0.0035, ('Hay', 'HayDark')[q % 2], 3, em='d')
    for q in range(8):
        if i and q in (2, 5): continue
        x, z = -0.33 + (q % 4) * 0.22, -0.13 + (q // 4) * 0.26
        tor(p, [(0.045, 0), (0.048, 0.02), (0.048, 0.2), (0.02, 0.29), (0.018, 0.34)], 'CactusDark', 14, (x, 0.22, z))
        tor(p, [(0.022, 0.27), (0.02, 0.35), (0.014, 0.37)], 'AgedGold', 12, (x, 0.22, z))
        tor(p, [(0.0492, 0.07), (0.0492, 0.16)], 'PlasterCream', 14, (x, 0.22, z), tampas=(False, False))
    arte(p, [(circ(0, 0.21, 0.13, 26), laranja), (circ(0, 0.21, 0.11, 26), branco), (circ(0, 0.235, 0.07, 20)[:11], laranja), ([(-0.012, 0.12), (0.012, 0.12), (0.006, 0.24), (-0.006, 0.24)], laranja), ([(-0.05, 0.12), (0.05, 0.12), (0.05, 0.135), (-0.05, 0.135)], laranja)], 0.312)


@refaz('ant_balao', 1.62, 1.64, 3.55, 'balão de sondagem meio cheio preso no carrinho, com a caixinha de instrumentos', variantes=2, solido=[(-0.4, 0, -0.4, 0.4, 1.0, 0.4)])
def antBalao(p, rng, i):
    for x, z in ((-0.32, -0.32), (0.32, -0.32), (0.32, 0.32), (-0.32, 0.32)): rodado(p, x, 0.08, z, 0.08, 0.05)
    cx(p, -0.4, 0.14, -0.4, 0.4, 0.2, 0.4, grafite, 0.01)
    for s in (-1, 1): tor(p, [(0.12, 0), (0.13, 0.04), (0.13, 0.62), (0.08, 0.72), (0.04, 0.74), (0.04, 0.8)], ('HullRed', 'BossReserved05')[s > 0], 16, (s * 0.2, 0.2, -0.16))
    macio(p, -0.18, 0.2, 0.08, 0.18, 0.5, 0.34, branco, 0.03, 0.015)
    manometro(p, 0, 0.36, 0.34, 0.06, 40)
    mangueira(p, spline([(-0.2, 1.0, -0.16), (-0.1, 1.12, -0.1), (0, 1.02, -0.05), (0, 1.3, 0)], 4), 0.014, 'CharStrap', 8)
    n, m = 22, 14
    perfil = [(0.03, 1.3), (0.05, 1.42), (0.12, 1.58), (0.32, 1.85), (0.56, 2.15), (0.74, 2.48), (0.81, 2.8), (0.76, 3.1), (0.58, 3.36), (0.3, 3.51), (0.0, 3.55)]
    for a, b in zip(perfil, perfil[1:]): tor(p, [(a[0], a[1]), (b[0], b[1])], (branco, 'PlasterPeach')[i], n, tampas=(False, False))
    aro(p, (0, 1.4, 0), 0.05, 0.012, laranja, 'y', 14, 6)
    mangueira(p, spline([(0.04, 1.38, 0.02), (0.24, 1.2, 0.2), (0.3, 0.92, 0.26)], 4), 0.004, branco, 4)
    macio(p, 0.24, 0.72, 0.2, 0.38, 0.92, 0.32, laranja, 0.02, 0.01)
    mangueira(p, [(0.31, 0.72, 0.26), (0.31, 0.55, 0.26)], 0.004, prata, 5)


@refaz('ant_secador', 2.20, 0.64, 2.06, 'cabideiro aquecido com parcas laranja, luvas e botas a secar', frente=0.6, variantes=2)
def antSecador(p, rng, i):
    for x in (-1.04, 1.04):
        cx(p, x - 0.03, 0, -0.03, x + 0.03, 2.02, 0.03, grafite, 0.006)
        cx(p, x - 0.035, 0, -0.3, x + 0.035, 0.05, 0.3, grafite, 0.006)
    for y, z in ((2.0, 0), (0.34, -0.16), (0.34, 0.0), (0.34, 0.16)): mangueira(p, [(-1.04, y, z), (1.04, y, z)], 0.018, prata if y > 1 else 'CopperWorn', 8)
    for x in (-1.04, 1.04): mangueira(p, [(x, 0.34, -0.16), (x, 0.34, 0.16)], 0.018, 'CopperWorn', 8)
    for q in range(4):
        x, cor = -0.76 + q * 0.5, (laranja, laranja, 'BossReserved02', laranja)[(q + i) % 4]
        mangueira(p, spline([(x, 1.92, 0), (x, 1.98, 0.02), (x, 2.02, 0), (x, 2.0, -0.02)], 3), 0.006, prata, 5)
        n = 14
        corpo_ = [[(x + math.cos(math.tau * k / n) * w * (1 + 0.05 * math.sin(k * 3 + y * 9)), y, math.sin(math.tau * k / n) * d * (1 + 0.08 * math.sin(k * 4 + q))) for k in range(n)] for y, w, d in ((0.98, 0.215, 0.115), (1.1, 0.22, 0.12), (1.32, 0.205, 0.115), (1.55, 0.215, 0.115), (1.74, 0.2, 0.1), (1.84, 0.1, 0.07), (1.9, 0.075, 0.06))]
        p.aneis(corpo_, cor, (True, True), True)
        for s in (-1, 1): mangueira(p, spline([(x + s * 0.16, 1.74, 0), (x + s * 0.23, 1.6, 0.02), (x + s * 0.245, 1.35, 0.04), (x + s * 0.23, 1.12, 0.05)], 2), 0.052, cor, 7)
        aro(p, (x, 1.88, 0.01), 0.085, 0.034, 'CharFur', 'y', 12, 6)
        cx(p, x - 0.008, 1.02, 0.112, x + 0.008, 1.8, 0.13, prata, 0, 'd')
        for y in (1.18, 1.42): cx(p, x - 0.21, y, -0.0, x + 0.21, y + 0.035, 0.127, branco, 0, 'd')
        for s in (-1, 1):
            b = x + s * 0.09
            cor_ = ('CharStrap', 'Leather')[(q + i) % 2]
            tor(p, [(0.05, 0), (0.052, 0.2), (0.06, 0.24), (0.046, 0.24)], cor_, 12, (b, 0.4, -0.06))
            macio(p, b - 0.05, 0.358, -0.12, b + 0.05, 0.44, 0.15, cor_, 0.04, 0.025)


@refaz('ant_horta', 1.70, 0.62, 1.96, 'prateleira de tomateiros criados com luz roxa e muita teimosia', frente=0.6, luz=(0, 1.2, 0.5), brilho=('LumeViolet', 4.0, 0.9))
def antHorta(p, rng, i):
    for x in (-0.82, 0.82):
        for z in (-0.27, 0.27): cx(p, x - 0.025, 0, z - 0.025, x + 0.025, 1.94, z + 0.025, branco, 0.005)
    for y in (0.3, 1.1):
        cx(p, -0.84, y, -0.3, 0.84, y + 0.035, 0.3, branco)
        cx(p, -0.7, y + 0.76, -0.1, 0.7, y + 0.82, 0.1, grafite, 0.008)
        for z in (-0.27, 0.27): cx(p, -0.82, y + 0.78, z - 0.015, 0.82, y + 0.81, z + 0.015, branco)
        for x in (-0.5, 0.5): cx(p, x - 0.02, y + 0.785, -0.27, x + 0.02, y + 0.805, 0.27, branco)
        mangueira(p, [(-0.68, y + 0.745, 0), (0.68, y + 0.745, 0)], 0.018, 'LumeViolet', 8, em='g')
        for q in range(4):
            x = -0.6 + q * 0.4
            tor(p, [(0.075, 0), (0.1, 0.15), (0.108, 0.155), (0.108, 0.17), (0.09, 0.17), (0.085, 0.14)], ('Clay', laranja)[(q + (y > 1)) % 2], 14, (x, y + 0.035, 0))
            tor(p, [(0.088, 0.15), (0.0, 0.158)], 'Soil', 12, (x, y + 0.035, 0), tampas=(False, False))
            h = 0.36 + 0.1 * rng.random()
            mangueira(p, spline([(x, y + 0.18, 0), (x + 0.02, y + 0.35, 0.01), (x - 0.01, y + 0.18 + h, 0)], 3), 0.007, 'BushGreen', 5)
            for k in range(7):
                a, v = k * 2.4 + q, y + 0.26 + k * h / 8.5
                d = Vector((math.cos(a), 0.25, math.sin(a)))
                b, w = Vector((x, v, 0)), Vector((-math.sin(a), 0, math.cos(a))) * 0.045
                pele(p, [[b - w * 0.2, b + w * 0.2], [b + d * 0.07 - w, b + d * 0.07 + w], [b + d * 0.15 - Vector((0, 0.03, 0)) - w * 0.15, b + d * 0.15 - Vector((0, 0.03, 0)) + w * 0.15]], ('CropGreen', 'BushGreen')[k % 2], 0.004)
            for k in range(3): bolha(p, (x + math.cos(k * 2.1 + q) * 0.075, y + 0.3 + k * 0.08, math.sin(k * 2.1 + q) * 0.075 + 0.02), 0.028, ('Red', 'HullRed', 'BlossomYellow')[k], 7, 4)


@refaz('ant_boneco', 1.10, 1.00, 1.98, 'boneco de neve operador, com fone de ouvido e antena', fora=True, centra='', solido=[(-0.4, 0, -0.4, 0.4, 1.8, 0.4)])
def antBoneco(p, rng, i):
    bolha(p, (0, 0.38, 0), (0.48, 0.44, 0.48), neve_, 22, 12, de=-60)
    bolha(p, (0, 1.0, 0), (0.35, 0.33, 0.35), neve_, 20, 12)
    bolha(p, (0, 1.5, 0), 0.25, neve_, 20, 12)
    for s in (-1, 1):
        bolha(p, (s * 0.085, 1.56, 0.228), 0.026, 'CharStrap', 10, 6)
        mangueira(p, spline([(s * 0.3, 1.08, 0.02), (s * 0.42, 1.14, 0.06), (s * 0.54, 1.32, 0.08)], 3), 0.016, 'BarkDark', 6)
        mangueira(p, [(s * 0.47, 1.21, 0.07), (s * 0.5, 1.3, 0.16)], 0.01, 'BarkDark', 5)
        tor(p, [(0.05, -0.03), (0.075, -0.02), (0.075, 0.02), (0.05, 0.03)], laranja, 16, (s * 0.25, 1.52, 0), 'x')
    aro(p, (0, 1.52, 0), 0.265, 0.016, 'CharStrap', 'z', 20, 6, de=0, ate=180)
    tor(p, [(0.034, 0), (0.0, 0.2)], laranja, 10, (0, 1.49, 0.235), 'z', (True, False))
    for q in range(5): bolha(p, (-0.09 + q * 0.045, 1.4 - 0.018 * (1 - ((q - 2) / 2) ** 2), 0.226), 0.013, 'CharStrap', 8, 5)
    for q in range(3): bolha(p, (0, 0.88 + q * 0.13, 0.33 + 0.015 * (q == 1)), 0.026, 'CharStrap', 10, 6)
    aro(p, (0, 1.27, 0), 0.24, 0.05, 'HullRed', 'y', 22, 8)
    pele(p, [[(0.12 + u * 0.1, 1.27 - v * 0.09, 0.27 + 0.05 * math.sin(v * 0.6)) for u in range(2)] for v in range(6)], lambda a, b: 'HullRed' if a % 2 else branco, 0.03)
    mangueira(p, [(0.18, 1.7, 0), (0.24, 1.95, 0)], 0.006, prata, 6)
    bolha(p, (0.24, 1.96, 0), 0.02, 'HullRed', 10, 6)


@refaz('ant_monte', 2.40, 1.60, 0.74, 'monte de neve tirada da pá, macio e com sombra azulada', fora=True, variantes=3, centra='', solido=None)
def antMonte(p, rng, i):
    n, m = 26, 9
    f = lambda a, t: 1 + 0.1 * math.sin(a * 3 + i * 2) + 0.06 * math.sin(a * 5 + i)
    linhas = []
    for k in range(m + 1):
        t = k / m
        r = math.sqrt(max(0.0, 1 - t ** 1.7))
        linhas.append([(math.cos(math.tau * q / n) * 1.05 * r * f(math.tau * q / n, t) + 0.16 * t * math.cos(i), t * (0.7 - 0.08 * i) + 0.03 * math.sin(q * 2.3 + k) * t * (1 - t) * 3, math.sin(math.tau * q / n) * 0.72 * r * f(math.tau * q / n, t)) for q in range(n)])
    p.aneis(linhas[:-1] + [[tuple(v * (0.35 if j != 1 else 1) + (0.16 * math.cos(i) * 0.65 if j == 0 else 0) for j, v in enumerate(linhas[-2][q])) for q in range(n)]], neve_, (True, True), True)
    if i == 1:
        mangueira(p, [(0.2, 0.42, 0.1), (0.62, 1.4, 0.3)], 0.018, 'WoodLight', 8)
        aro(p, (0.65, 1.46, 0.31), 0.06, 0.013, 'HullRed', 'z', 12, 6)


@refaz('ant_radome', 3.56, 3.56, 4.06, 'bola branca de radar em gomos sobre base laranja', fora=True, centra='', solido=[(-1.3, 0, -1.3, 1.3, 3.8, 1.3)])
def antRadome(p, rng, i):
    tor(p, [(1.2, 0), (1.2, 0.5), (1.32, 0.56), (1.32, 0.7), (1.1, 0.74)], laranja, 24)
    for q in range(12):
        a = math.tau * q / 12
        ripa(p, (math.cos(a) * 1.2, 0, math.sin(a) * 1.2), (math.cos(a) * 1.2, 0.52, math.sin(a) * 1.2), 0.08, 0.05, grafite)
    me = bmesh.new()
    bmesh.ops.create_icosphere(me, subdivisions=2, radius=1.75)
    c = Vector((0, 2.28, 0))
    for f in me.faces:
        q = [Vector((v.co.x, v.co.z, v.co.y)) + c for v in f.verts]
        n_ = (sum(q, Vector()) / 3 - c).normalized()
        if (q[1] - q[0]).cross(q[2] - q[0]).dot(n_) < 0: q = q[::-1]
        p.face(q, branco if (round(n_.x * 9) + round(n_.y * 7) + round(n_.z * 5)) % 4 else 'WinterShade')
    for e in me.edges:
        a, b = [Vector((v.co.x, v.co.z, v.co.y)) * 1.004 + c for v in e.verts]
        mangueira(p, [a, b], 0.018, 'WolfGray', 4, liso=False)
    me.free()


@refaz('ant_prato', 3.25, 2.10, 4.15, 'antena parabólica de três metros em pedestal, prato para +z', fora=True, centra='', variantes=2, solido=[(-0.35, 0, -0.35, 0.35, 2.2, 0.35), (-1.3, 1.2, -0.5, 1.3, 3.4, 0.7)])
def antPrato(p, rng, i):
    tor(p, [(0.55, 0), (0.55, 0.12), (0.3, 0.16), (0.22, 0.24), (0.2, 1.7), (0.3, 1.74), (0.3, 1.9)], grafite, 18)
    for q in range(8): tor(p, [(0.03, 0.12), (0.03, 0.16)], prata, 6, (math.cos(q * math.pi / 4) * 0.45, 0, math.sin(q * math.pi / 4) * 0.45))
    for s in (-1, 1): cx(p, s * 0.32 - 0.04, 1.78, -0.24, s * 0.32 + 0.04, 2.42, 0.18, laranja, 0.01)
    cx(p, -0.36, 1.78, -0.24, 0.36, 1.9, 0.18, laranja, 0.01)
    mangueira(p, [(-0.42, 2.3, -0.06), (0.42, 2.3, -0.06)], 0.06, prata, 12)
    with p.frame(0, 2.3, -0.06, 0, (-28, -12)[i]):
        cx(p, -0.27, -0.2, -0.12, 0.27, 0.2, 0.2, grafite, 0.01)
        n, R = 32, 1.55
        z = lambda r: 0.26 + r * r / 3.6
        frente_ = [[(math.cos(math.tau * q / n) * r, math.sin(math.tau * q / n) * r, z(r)) for q in range(n)] for r in (0.02, 0.4, 0.8, 1.2, R)]
        tras = [[(x, y, w - 0.05) for x, y, w in l] for l in frente_[::-1]]
        for k in range(4):
            for q in range(n):
                u = (q + 1) % n
                p.face([frente_[k][q], frente_[k + 1][q], frente_[k + 1][u], frente_[k][u]], branco if k != 2 else 'WinterShade')
                p.face([tras[k][q], tras[k + 1][q], tras[k + 1][u], tras[k][u]], 'WolfGray')
        aro(p, (0, 0, z(R) - 0.02), R + 0.01, 0.045, laranja, 'z', n, 8)
        for q in range(8):
            a = math.tau * q / 8
            ripa(p, (math.cos(a) * 0.24, math.sin(a) * 0.24, 0.16), (math.cos(a) * 1.42, math.sin(a) * 1.42, z(1.42) - 0.08), 0.05, 0.06, grafite)
        for q in range(3):
            a = math.tau * (q + 0.25) / 3
            mangueira(p, [(math.cos(a) * 1.35, math.sin(a) * 1.35, z(1.35)), (math.cos(a) * 0.07, math.sin(a) * 0.07, 1.42)], 0.02, prata, 6)
        tor(p, [(0.05, 1.3), (0.12, 1.34), (0.12, 1.5), (0.07, 1.56)], 'HullRed', 14, eixo='z')
    mangueira(p, spline([(0.1, 2.24, -0.12), (0.12, 1.94, -0.36), (0.16, 1.5, -0.13), (0.16, 0.3, -0.14), (0.3, 0.13, -0.2)], 4), 0.022, 'CharStrap', 7)


@refaz('ant_ninho', 2.10, 2.00, 0.56, 'ninho de bicho feito de cabo roubado, galho, pelo e ossos', fora=True, centra='', solido=None)
def antNinho(p, rng, i):
    for q in range(26):
        a, r, y = rng.uniform(0, 6.28), rng.uniform(0.72, 0.98), rng.uniform(0.05, 0.42)
        L = rng.uniform(0.35, 0.6)
        pts = [(math.cos(a + t * L) * (r + 0.05 * math.sin(t * 5 + q)), max(0.05, y * 0.8 + 0.1 * math.sin(t * 3 + q)), math.sin(a + t * L) * (r * 0.92 + 0.05 * math.cos(t * 4 + q))) for t in (-0.7, -0.35, 0, 0.35, 0.7)]
        cor = ('CharStrap', laranja, 'BarkDark', 'BarkLight', 'BossReserved02', 'TreantBark')[q % 6]
        mangueira(p, spline(pts, 2), 0.022 if cor in ('CharStrap', laranja, 'BossReserved02') else 0.034, cor, 6)
    aro(p, (0, 0.12, 0), 0.84, 0.15, 'TreantBark', 'y', 24, 8)
    bolha(p, (0, 0.02, 0), (0.78, 0.14, 0.72), 'CharFur', 20, 6, de=0)
    for q in range(3):
        a = q * 2.0 + 0.6
        c = Vector((math.cos(a) * 0.34, 0.2, math.sin(a) * 0.3))
        d = Vector((math.cos(a + 1.2), 0.12, math.sin(a + 1.2))) * 0.2
        mangueira(p, [c - d, c + d], 0.022, 'Bone', 8)
        for s in (-1, 1):
            for w in (-1, 1): bolha(p, tuple(c + d * s * 1.04 + Vector((-d.z, 0, d.x)).normalized() * w * 0.022), 0.03, 'Bone', 8, 5)
    with p.frame(-0.3, 0.26, -0.3, 30, 40): fone(p, 0, 0, 0)


@refaz('ant_calha', 1.24, 0.17, 0.13, 'luminária comprida de estação, com refletor e duas pontas', onde='teto', solido=None, luz=(0, -0.3, 0), brilho=('LabWhite', 8.0, 1.6))
def antCalha(p, rng, i):
    p.prisma([(-0.05, 0.0), (0.05, 0.0), (0.085, -0.07), (-0.085, -0.07)], 'x', -0.6, 0.6, grafite)
    mangueira(p, [(-0.56, -0.09, 0), (0.56, -0.09, 0)], 0.03, 'LabWhite', 8, em='g')
    for s in (-1, 1): cx(p, s * 0.59 - 0.03, -0.13, -0.05, s * 0.59 + 0.03, 0, 0.05, laranja, 0.01)


@refaz('ant_placa', 2.60, 0.30, 2.70, 'placa da Rede Aurora em dois postes, com seta e aviso', fora=True, centra='', variantes=3, solido=[(-1.05, 0, -0.08, 1.05, 2.4, 0.08)])
def antPlaca(p, rng, i):
    for s in (-1, 1):
        mangueira(p, [(s * 0.95, 0, 0), (s * 0.95, 2.4, 0)], 0.05, grafite, 10)
        bolha(p, (s * 0.95, 2.41, 0), (0.1, 0.09, 0.1), neve_, 12, 6, de=-20)
    macio(p, -1.28, 1.2, 0.05, 1.28, 2.2, 0.11, laranja, 0.08, 0.012, eixo='z')
    macio(p, -1.2, 1.28, 0.1, 1.2, 2.12, 0.122, branco, 0.06, 0.005, eixo='z')
    nome, sub = (('REDE AURORA', 'SILÊNCIO: ESTAMOS OUVINDO'), ('ALTA TENSÃO', 'O GELO CONDUZ. O BOM SENSO TAMBÉM.'), ('CAMPO DE MASTROS', 'NÃO PENDURE ROUPA NOS CABOS'))[i]
    letras_(p, nome, (0, 1.82, 0.126), 0.26, laranja if i != 1 else 'HullRed', em='d', largura=2.0)
    letras_(p, sub, (0, 1.46, 0.126), 0.1, 'CharStrap', em='d', largura=2.0)
    cx(p, -1.0, 1.62, 0.12, 1.0, 1.635, 0.126, grafite, 0, 'd')
    n = 24
    linhas = [[(-1.3 + 2.6 * q / n, 2.17 + h * (0.09 + 0.03 * math.sin(q * 1.3 + i)) * min(1, q / 2, (n - q) / 2) ** 0.5, 0.08 + math.cos(a) * 0.1) for q in range(n + 1)] for a, h in ((0, 0), (0.5, 0.55), (1.1, 0.95), (1.57, 1.0), (2.1, 0.95), (2.7, 0.55), (3.14, 0))]
    for a, b in zip(linhas, linhas[1:]):
        for q in range(n): p.face([a[q], a[q + 1], b[q + 1], b[q]], neve_)
    for q in range(n): p.face([linhas[-1][q], linhas[-1][q + 1], linhas[0][q + 1], linhas[0][q]], sombra_)


if __name__ == '__main__':
    trabalha(__file__, {'ant_a': ['ant_console', 'ant_console_mestre', 'ant_fitas', 'ant_mapa_escuta', 'ant_quadro_barcos', 'ant_painel_rele', 'ant_baterias', 'ant_mesa_posta', 'ant_champanhe'], 'ant_b': ['ant_balao', 'ant_secador', 'ant_horta', 'ant_boneco', 'ant_monte', 'ant_radome', 'ant_prato', 'ant_ninho', 'ant_placa']})
