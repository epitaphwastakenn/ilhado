from OFICINA_acervo_vila_kit import *


@peca('trono', 1.3, 1.24, 2.6, frente=1.2)
def trono(b):
    k = b.m
    k.quina(-0.65, 0, -0.5, 0.65, 0.12, 0.62, 'CastleStoneDark')
    k.quina(-0.56, 0.12, -0.5, 0.56, 0.24, 0.42, 'CastleStone')
    k.quina(-0.44, 0.24, -0.4, 0.44, 0.58, 0.3, 'BarkDark')
    k.almofada(-0.38, 0.38, 0.29, 0.53, 0.3, 0.02, 0.04, 1, 'CastleBannerDark', 'AgedGoldDark')
    fofo(k, 0, 0.57, -0.02, 0.74, 0.13, 0.68, 'CastleBanner')
    for l in (-1, 1):
        cx(k, l * 0.45, 0.24, 0.24, 0.13, 0.66, 0.13, 'BarkDark')
        cx(k, l * 0.45, 0.24, -0.4, 0.15, 2.0, 0.14, 'BarkDark')
        k.quina(l * 0.45 - 0.075, 0.88, -0.33, l * 0.45 + 0.075, 0.96, 0.32, 'AgedGoldDark')
        k.quina(l * 0.45 - 0.03, 0.58, -0.33, l * 0.45 + 0.03, 0.88, 0.18, 'CastleBannerDark', 'bctf', None, 0)
        k.blob((l * 0.45, 0.95, 0.31), (0.08, 0.075, 0.08), 'AgedGold', 1)
        k.rings([[(l * 0.45 + math.cos(math.tau * i / 6) * r, y, -0.4 + math.sin(math.tau * i / 6) * r) for i in range(6)] for r, y in ((0.06, 2.24), (0.09, 2.31), (0.07, 2.42), (0.002, 2.58))], 'AgedGold')
    k.quina(-0.375, 0.58, -0.46, 0.375, 1.95, -0.35, 'BarkDark')
    fofo(k, 0, 0.78, -0.33, 0.6, 1.02, 0.09, 'CastleBanner', 0.35)
    for x in (-0.15, 0.15):
        for y in (1.0, 1.28, 1.56): k.cravo(x, y, -0.286, 0.02, 0.012, 'z', 1, 'AgedGold')
    k.chapa([(-0.42, 1.88), (0.42, 1.88), (0.42, 2.02), (0.2, 2.2), (0, 2.44), (-0.2, 2.2), (-0.42, 2.02)], -0.46, -0.32, 'AgedGoldDark', None, 0.015)
    brasao(k, 0, 2.13, -0.32, 0.66, 'AgedGold', 0.02)
    b.mc.rings([[(math.cos(math.tau * i / 6) * r * 0.055, 2.13 + h * 0.12, -0.3 + math.sin(math.tau * i / 6) * r * 0.03) for i in range(6)] for r, h in ((0.05, -1), (1, -0.2), (1, 0.2), (0.05, 1))], 'LumeCyan')


@peca('estandarte', 0.96, 0.16, 2.7, onde='parede', solido=None)
def estandarte(b):
    k = b.m
    for x in (-0.3, 0.3): cx(k, x, 2.54, 0.05, 0.05, 0.08, 0.1, ferro)
    k.torneia([(0.022, -0.44), (0.022, 0.44)], 'WoodDark', 8, (0, 2.58, 0.09), 'x')
    for l in (-1, 1): k.blob((l * 0.445, 2.58, 0.09), 0.036, 'AgedGold', 0)
    k.chapa([(-0.38, 2.6), (-0.38, 0.2), (0, 0.0), (0.38, 0.2), (0.38, 2.6)], 0.056, 0.07, 'AgedGold', 'AgedGoldDark')
    k.chapa([(-0.34, 2.6), (-0.34, 0.235), (0, 0.055), (0.34, 0.235), (0.34, 2.6)], 0.07, 0.078, 'CastleBanner')
    k.chapa([(-0.34, 2.3), (0.34, 2.3), (0.34, 2.36), (-0.34, 2.36)], 0.078, 0.086, 'AgedGold')
    for l in (-1, 1): k.chapa([(0, 0.32), (l * 0.34, 0.5), (l * 0.34, 0.56), (0, 0.38)], 0.078, 0.086, 'AgedGold')
    brasao(k, 0, 1.4, 0.078, 1.5, 'AgedGold', 0.01)


def tapecaria(k, w, h, fundo, borda, fio='AgedGold'):
    k.torneia([(0.02, -w / 2 - 0.05), (0.02, w / 2 + 0.05)], 'WoodDark', 8, (0, h - 0.03, 0.045), 'x')
    for l in (-1, 1):
        k.blob((l * (w / 2 + 0.05), h - 0.03, 0.045), 0.032, 'AgedGold', 0)
        cx(k, l * w * 0.4, h - 0.05, 0.02, 0.04, 0.05, 0.05, ferro, ch=0)
    k.quina(-w / 2, 0.08, 0.012, w / 2, h - 0.02, 0.026, borda, '', None, 0)
    k.quina(-w / 2 + 0.07, 0.15, 0.026, w / 2 - 0.07, h - 0.13, 0.034, fio, 't', None, 0)
    k.quina(-w / 2 + 0.1, 0.18, 0.034, w / 2 - 0.1, h - 0.16, 0.042, fundo, 't', None, 0)
    n = round(w / 0.12)
    for i in range(n): k.quina(-w / 2 + w * (i + 0.2) / n, 0.0, 0.014, -w / 2 + w * (i + 0.8) / n, 0.08, 0.024, fio, 'c', None, 0)


@peca('tapecaria_a', 2.2, 0.09, 1.6, onde='parede', solido=None)
def tapecariaA(b):
    k = b.m
    tapecaria(k, 2.04, 1.6, 'ClothNavy', 'CastleBannerDark')
    z = 0.042
    k.chapa([(-0.92, 0.18), (0.92, 0.18), (0.92, 0.42), (0.5, 0.5), (0.1, 0.4), (-0.4, 0.52), (-0.92, 0.42)], z, z + 0.008, 'CavernMoss')
    k.chapa([(-0.3, 0.44), (0.3, 0.44), (0.3, 0.86), (-0.3, 0.86)], z, z + 0.006, 'CastleStone')
    for l in (-1, 1):
        k.chapa([(l * 0.24, 0.44), (l * 0.44, 0.44), (l * 0.44, 1.05), (l * 0.24, 1.05)], z, z + 0.026, 'CastleStoneLight')
        k.chapa([(l * 0.2, 1.05), (l * 0.48, 1.05), (l * 0.34, 1.32)], z, z + 0.026, 'CastleRoof')
    k.chapa([(-0.12, 0.8), (0.12, 0.8), (0.12, 1.12), (-0.12, 1.12)], z, z + 0.016, 'CastleStoneLight')
    k.chapa([(-0.17, 1.12), (0.17, 1.12), (0, 1.4)], z, z + 0.016, 'CastleBanner')
    k.chapa([(-0.09, 0.44), (0.09, 0.44), (0.09, 0.62), (0, 0.72), (-0.09, 0.62)], z + 0.012, z + 0.02, 'BarkDark')
    for x, y, s in ((-0.7, 0.5, 1), (0.72, 0.5, 1.2), (-0.56, 0.46, 0.6)): k.chapa([(x - 0.06 * s, y), (x + 0.06 * s, y), (x + 0.09 * s, y + 0.2 * s), (x, y + 0.36 * s), (x - 0.09 * s, y + 0.2 * s)], z, z + 0.012, 'LumeCyan')
    for x, y in ((-0.75, 1.2), (-0.5, 1.32), (0.62, 1.26), (0.8, 1.1), (-0.62, 1.0)): losango(k, x, y, z, 0.05, 0.08, 'AgedGold', 0.007)


@peca('tapecaria_b', 1.36, 0.09, 2.1, onde='parede', solido=None)
def tapecariaB(b):
    k = b.m
    tapecaria(k, 1.2, 2.1, 'CastleBanner', 'ClothNavy')
    brasao(k, 0, 1.1, 0.042, 1.75, 'AgedGold', 0.01)
    for y in (0.36, 1.78):
        for x in (-0.3, 0, 0.3): losango(k, x, y, 0.042, 0.12, 0.17, 'AgedGold', 0.008)


@peca('tapecaria_c', 1.76, 0.09, 1.7, onde='parede', solido=None)
def tapecariaC(b):
    k = b.m
    tapecaria(k, 1.6, 1.7, 'PineDark', 'AgedGoldDark')
    z = 0.042
    k.chapa([(-0.05, 0.25), (0.05, 0.25), (0.035, 0.85), (-0.035, 0.85)], z, z + 0.01, 'PlankLight')
    for l in (-1, 1):
        k.chapa([(0, 0.62), (l * 0.3, 0.86), (l * 0.28, 0.92), (0, 0.74)], z, z + 0.009, 'PlankLight')
        for x, y, r in ((0.32, 0.98, 0.17), (0.17, 1.22, 0.17), (0.48, 0.76, 0.12)): k.chapa([(l * x + math.cos(math.tau * i / 8) * r, y + math.sin(math.tau * i / 8) * r) for i in range(8)], z, z + 0.016 + r * 0.02, 'MossGreen' if y > 1 else 'FernGreen')
        k.chapa([(l * 0.06, 0.25), (l * 0.4, 0.22), (l * 0.36, 0.27), (l * 0.05, 0.32)], z, z + 0.008, 'PlankLight')
        for x, y in ((0.3, 1.0), (0.15, 1.24), (0.48, 0.77)): losango(k, l * x, y, z + 0.02, 0.06, 0.09, 'AgedGold', 0.008)
    k.chapa([(math.cos(math.tau * i / 8) * 0.18, 1.02 + math.sin(math.tau * i / 8) * 0.18) for i in range(8)], z, z + 0.022, 'FernGreen')
    losango(k, 0, 1.03, z + 0.022, 0.09, 0.14, 'AgedGold', 0.008)


def capacete(k, y, s=1.0, cor='HollowSteel', escuro='HollowSteelDark'):
    k.torneia([(0.075 * s, y - 0.02), (0.112 * s, y + 0.02), (0.125 * s, y + 0.13 * s), (0.1 * s, y + 0.22 * s), (0.03 * s, y + 0.27 * s)], cor, 10)
    k.quina(-0.1 * s, y + 0.105 * s, 0.03, 0.1 * s, y + 0.13 * s, 0.128 * s, 'Soot', '', None, 0)
    k.hull([(-0.105 * s, y + 0.1 * s, 0.04), (0.105 * s, y + 0.1 * s, 0.04), (-0.07 * s, y - 0.01, 0.04), (0.07 * s, y - 0.01, 0.04), (0, y + 0.1 * s, 0.155 * s), (0, y, 0.12 * s)], escuro)
    k.quina(-0.011, y + 0.13 * s, 0.05, 0.011, y + 0.2 * s, 0.128 * s, 'AgedGold', '', None, 0)


def corpoArmadura(k, base, cor='HollowSteel', escuro='HollowSteelDark', ouro='AgedGold'):
    for l in (-1, 1):
        k.hull([(l * x, base + y, z) for x, y, z in ((0.05, 0, -0.09), (0.17, 0, -0.09), (0.06, 0, 0.17), (0.15, 0, 0.17), (0.06, 0.1, -0.08), (0.16, 0.1, -0.08), (0.07, 0.08, 0.06), (0.15, 0.08, 0.06))], escuro)
        k.torneia([(0.055, 0.07), (0.07, 0.3), (0.062, 0.42)], cor, 8, (l * 0.11, base, 0))
        k.blob((l * 0.11, base + 0.46, 0.02), (0.07, 0.065, 0.075), ouro, 0)
        k.torneia([(0.065, 0.46), (0.09, 0.62), (0.095, 0.8)], cor, 8, (l * 0.11, base, 0))
        k.hull([(l * x, base + y, z) for x, y, z in ((0.02, 0.86, 0.12), (0.21, 0.86, 0.06), (0.03, 0.66, 0.125), (0.19, 0.68, 0.1), (0.21, 0.86, -0.1), (0.02, 0.86, -0.1))], escuro)
        k.blob((l * 0.265, base + 1.33, 0), (0.115, 0.095, 0.12), cor, 1)
        k.tube((l * 0.29, base + 1.3, 0), (l * 0.32, base + 1.06, 0.02), 0.06, 0.055, 8, escuro)
        k.blob((l * 0.32, base + 1.05, 0.02), 0.064, ouro, 0)
        k.tube((l * 0.32, base + 1.04, 0.03), (l * 0.2, base + 0.94, 0.2), 0.052, 0.062, 8, cor)
        k.blob((l * 0.12, base + 0.93, 0.215), (0.07, 0.055, 0.055), escuro, 0)
    k.rings([[(math.cos(math.tau * i / 10) * w, base + y, math.sin(math.tau * i / 10) * d) for i in range(10)] for w, d, y in ((0.2, 0.13, 0.8), (0.17, 0.115, 0.95), (0.22, 0.165, 1.2), (0.2, 0.14, 1.36), (0.09, 0.09, 1.43))], cor)
    k.rings([[(math.cos(math.tau * i / 10) * w, base + y, math.sin(math.tau * i / 10) * d) for i in range(10)] for w, d, y in ((0.187, 0.13, 0.93), (0.19, 0.135, 0.965))], ouro)
    losango(k, 0, base + 1.2, 0.145, 0.08, 0.13, ouro, 0.03)


@peca('armadura_pe', 0.84, 0.66, 2.02)
def armaduraPe(b):
    k = b.m
    k.quina(-0.36, 0, -0.32, 0.36, 0.14, 0.32, 'WoodDark')
    k.quina(-0.31, 0.14, -0.27, 0.31, 0.19, 0.27, 'BarkDark')
    corpoArmadura(k, 0.19)
    with k.frame(0, 1.6, 0):
        capacete(k, 0.02, 1.0)
        k.hull([(0, 0.27, 0.05), (0, 0.4, -0.02), (0, 0.38, -0.12), (0, 0.2, -0.17), (0.02, 0.26, -0.03), (-0.02, 0.26, -0.03), (0.02, 0.22, -0.13), (-0.02, 0.22, -0.13)], 'CastleBanner')
    espada(k, 0, 0.19, 0.27, 1.08, pomo=True)


def espada(k, x, y, z, h, giro=0, cor='SteelGrayLight', pomo=True):
    with k.frame(x, y, z, 0, 0, giro):
        lam = h * 0.76
        k.rings([[(0.004, 0, 0), (0, 0, 0.003), (-0.004, 0, 0), (0, 0, -0.003)], [(0.026, h * 0.08, 0), (0, h * 0.08, 0.009), (-0.026, h * 0.08, 0), (0, h * 0.08, -0.009)], [(0.034, lam, 0), (0, lam, 0.011), (-0.034, lam, 0), (0, lam, -0.011)]], cor)
        cx(k, 0, lam, 0, 0.24, 0.032, 0.036, 'AgedGold')
        k.tube((0, lam + 0.03, 0), (0, h - 0.03, 0), 0.016, sides=6, color='Leather')
        k.blob((0, h - 0.02, 0), 0.03, 'AgedGold', 0)


def lanca(k, x, z, h, x1=None, z1=None):
    a, c = Vector((x, 0, z)), Vector((x if x1 is None else x1, h * 0.88, z if z1 is None else z1))
    k.tube(a, c, 0.016, sides=6, color='PlankDark')
    d = (c - a).normalized()
    p = c + d * h * 0.12
    m = c + d * h * 0.035
    k.hull([c - d * 0.03, m + Vector((0.035, 0, 0)), m - Vector((0.035, 0, 0)), m + Vector((0, 0, 0.012)), m - Vector((0, 0, 0.012)), p], 'SteelGrayLight')
    k.tube(c - d * 0.09, c - d * 0.01, 0.022, sides=6, color='AgedGoldDark')


@peca('suporte_armas', 1.5, 0.5, 2.0, frente=0.6)
def suporteArmas(b):
    k = b.m
    for x in (-0.7, 0.7):
        cx(k, x, 0, 0, 0.09, 0.09, 0.48, 'BarkDark')
        cx(k, x, 0.09, -0.08, 0.08, 1.25, 0.08, 'WoodDark')
        k.viga((x, 0.08, 0.17), (x, 0.55, -0.06), 0.055, 0.055, 'WoodDark')
    k.quina(-0.66, 0.1, -0.12, 0.66, 0.2, 0.12, 'WoodDark')
    for y in (0.72, 1.24): k.quina(-0.66, y, -0.12, 0.66, y + 0.08, -0.04, 'WoodDark')
    for x in (-0.56, -0.42):
        with k.frame(0, 0.18, 0): lanca(k, x, 0.05, 1.8, x, -0.01)
    for x in (-0.2, 0.0): espada(k, x, 0.19, 0.012, 1.12)
    k.tube((0.24, 0.19, 0.03), (0.24, 1.34, 0.0), 0.018, sides=6, color='PlankLight')
    for l in (-1, 1): k.chapa([(0.24, 1.16), (0.24 + l * 0.07, 1.14), (0.24 + l * 0.17, 1.05), (0.24 + l * 0.17, 1.35), (0.24 + l * 0.07, 1.26), (0.24, 1.24)], -0.014, 0.018, 'SteelGrayLight')
    k.tube((0.52, 0.19, 0.03), (0.52, 1.1, 0.0), 0.018, sides=6, color='PlankLight')
    k.torneia([(0.05, 1.05), (0.085, 1.1), (0.085, 1.2), (0.05, 1.25)], 'MetalLight', 8, (0.52, 0, 0.0))
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        k.tube((0.52 + math.cos(a) * 0.075, 1.15, math.sin(a) * 0.075), (0.52 + math.cos(a) * 0.125, 1.15, math.sin(a) * 0.125), 0.02, 0.001, 5, 'SteelGrayLight')


@peca('escudo_parede', 0.96, 0.18, 1.1, onde='parede', solido=None)
def escudoParede(b):
    k = b.m
    for g, x in ((-42, -0.3), (42, 0.3)): espada(k, x * 1.42, 0.06, 0.035 if g < 0 else 0.055, 1.24, g)
    forma = lambda s: [(x * s, 0.52 + (y - 0.52) * s) for x, y in ((0, 0.14), (0.17, 0.27), (0.27, 0.46), (0.29, 0.86), (0.15, 0.82), (0, 0.88), (-0.15, 0.82), (-0.29, 0.86), (-0.27, 0.46), (-0.17, 0.27))]
    k.chapa(forma(1), 0.05, 0.12, 'AgedGold', 'AgedGoldDark', 0.012)
    k.chapa(forma(0.86), 0.119, 0.135, 'CastleBanner', None, 0.006)
    brasao(k, 0, 0.56, 0.135, 0.92, 'AgedGold', 0.012)
    cx(k, 0, 0.42, 0.025, 0.12, 0.2, 0.05, 'WoodDark')


@peca('mesa_mapa', 2.2, 1.4, 1.06, tampos=[(0.9, -1.02, -0.72, -0.6, 0.6)], frente=0.6)
def mesaMapa(b):
    k = b.m
    k.quina(-1.1, 0.82, -0.7, 1.1, 0.9, 0.7, 'WoodDark')
    k.quina(-0.95, 0.68, -0.55, 0.95, 0.82, 0.55, 'BarkDark')
    for x in (-0.9, 0.9):
        for z in (-0.5, 0.5): torneada(k, x, z, 0.7, 0.07, 'WoodDark')
        cx(k, x, 0.14, 0, 0.07, 0.07, 0.95, 'WoodDark')
    k.quina(-0.87, 0.14, -0.035, 0.87, 0.21, 0.035, 'WoodDark')
    k.rings([[(-0.66, 0.9, 0.52), (0.94, 0.9, 0.54), (0.92, 0.9, -0.53), (-0.67, 0.9, -0.5)], [(-0.66, 0.908, 0.52), (0.94, 0.908, 0.54), (0.92, 0.908, -0.53), (-0.67, 0.908, -0.5)]], 'Paper')
    ilha = lambda pts, y, cor: k.pol([(x, y, z) for x, z in sorted(pts, key=lambda p: -math.atan2(p[1] - sum(q[1] for q in pts) / len(pts), p[0] - sum(q[0] for q in pts) / len(pts)))], cor)
    ilha([(-0.5, 0.1), (-0.42, 0.33), (-0.1, 0.4), (0.12, 0.28), (0.1, 0.0), (-0.08, -0.12), (-0.36, -0.1)], 0.912, 'KhakiLight')
    ilha([(0.3, -0.05), (0.42, 0.2), (0.7, 0.22), (0.78, -0.04), (0.62, -0.3), (0.38, -0.28)], 0.912, 'KhakiLight')
    ilha([(-0.3, -0.42), (-0.06, -0.3), (0.12, -0.4), (0.0, -0.46)], 0.912, 'KhakiLight')
    for x, z in ((-0.32, 0.12), (-0.22, 0.2), (-0.2, 0.08), (0.52, -0.02), (0.6, -0.1)): k.torneia([(0.045, 0.912), (0.001, 0.96)], 'CastleStoneDark', 5, (x, 0, z))
    for i in range(6): k.quina(-0.02 + i * 0.07, 0.909, 0.13 - i * 0.02, 0.02 + i * 0.07, 0.915, 0.142 - i * 0.02, 'CastleBanner', 'b', None, 0)
    for x, z, cor in ((-0.06, 0.18, 'CastleBanner'), (0.46, 0.08, 'ClothNavy'), (0.66, 0.1, 'ClothNavy')):
        k.torneia([(0.03, 0), (0.03, 0.012), (0.012, 0.02), (0.012, 0.055), (0.022, 0.07), (0.001, 0.095)], cor, 7, (x, 0.908, z))
    k.torneia([(0.035, 0), (0.035, 0.26)], 'Paper', 8, (-0.9, 0.935, -0.35), 'z')
    k.torneia([(0.036, 0.1), (0.036, 0.13)], 'CastleBanner', 8, (-0.9, 0.935, -0.35), 'z', (False, False))
    vela(b, -0.88, 0.915, 0.3, 0.09, 0.026)
    k.torneia([(0.07, 0), (0.075, 0.015), (0.03, 0.02)], latao, 10, (-0.88, 0.9, 0.3))


def pratoVela(b, x, y, z, h=0.11, r=0.02):
    b.m.torneia([(0.016, -0.05), (0.05, -0.01), (0.055, 0)], latao, 7, (x, y, z))
    vela(b, x, y - 0.002, z, h, r)


@peca('castical_alto', 0.54, 0.56, 1.86, solido=[(-0.2, 0, -0.2, 0.2, 1.6, 0.2)])
def casticalAlto(b):
    k = b.m
    chamas['castical_alto'] = (0, 1.82, 0)
    for i in range(3):
        a = math.tau * i / 3 + math.pi / 2
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.01, 0.18), (0.12, 0.15), (0.22, 0.03), (0.27, 0.022))], 0.022, 6, latao)
    k.torneia([(0.03, 0.12), (0.05, 0.2), (0.022, 0.28), (0.02, 0.75), (0.045, 0.8), (0.02, 0.85), (0.02, 1.35), (0.05, 1.42), (0.025, 1.5), (0.025, 1.64)], latao, 8)
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.01, 1.42), (0.12, 1.36), (0.22, 1.4), (0.24, 1.5))], 0.014, 5, latao)
        pratoVela(b, math.cos(a) * 0.24, 1.54, math.sin(a) * 0.24)
    pratoVela(b, 0, 1.68, 0, 0.13, 0.024)


def lustre(b, raio, y0, n, cor, tubo, nome):
    k = b.m
    k.torneia([(0.09, -0.04), (0.09, 0)], cor, 10)
    k.argola((0, y0, 0), raio, tubo, cor, 20, 'y', 6)
    for i in range(n):
        a = math.tau * (i + 0.5) / n
        pratoVela(b, math.cos(a) * raio, y0 + tubo + 0.045, math.sin(a) * raio, 0.1)
    chamas[nome] = (0, y0 + 0.15, 0)


@peca('lustre_ferro', 1.3, 1.3, 1.3, onde='teto', solido=None)
def lustreFerro(b):
    k = b.m
    lustre(b, 0.58, -1.24, 8, ferro, 0.028, 'lustre_ferro')
    for g in (0, 90):
        with k.frame(0, -1.24, 0, g): k.quina(-0.58, -0.02, -0.02, 0.58, 0.02, 0.02, ferro, ch=0)
    corrente(k, (0, -0.03, 0), (0, -0.56, 0), 0.024)
    k.argola((0, -0.58, 0), 0.05, 0.012, ferro, 8, 'x', 4)
    for i in range(4):
        a = math.tau * i / 4
        corrente(k, (math.cos(a) * 0.03, -0.62, math.sin(a) * 0.03), (math.cos(a) * 0.57, -1.22, math.sin(a) * 0.57), 0.018)


@peca('lustre_nobre', 2.0, 2.0, 1.8, onde='teto', solido=None)
def lustreNobre(b):
    k = b.m
    corrente(k, (0, -0.03, 0), (0, -0.5, 0), 0.03, 'AgedGoldDark')
    k.torneia([(0.02, -1.78), (0.07, -1.7), (0.13, -1.6), (0.06, -1.48), (0.05, -1.2), (0.12, -1.08), (0.05, -0.94), (0.04, -0.7), (0.09, -0.6), (0.03, -0.48)], 'AgedGold', 10)
    lustre(b, 0.9, -1.4, 12, 'AgedGold', 0.03, 'lustre_nobre')
    k.argola((0, -0.95, 0), 0.46, 0.024, 'AgedGold', 16, 'y', 6)
    for i in range(6):
        a = math.tau * i / 6
        c, s = math.cos(a), math.sin(a)
        k.path([(c * r, y, s * r) for r, y in ((0.06, -1.55), (0.4, -1.62), (0.75, -1.55), (0.9, -1.4))], 0.018, 5, 'AgedGold')
        k.path([(c * r, y, s * r) for r, y in ((0.05, -1.08), (0.25, -1.08), (0.46, -0.95))], 0.015, 5, 'AgedGold')
        pratoVela(b, c * 0.46, -0.88, s * 0.46, 0.1)
        k.tube((c * 0.9, -1.4, s * 0.9), (c * 0.46, -0.95, s * 0.46), 0.008, sides=4, color='AgedGoldDark')
        b.mc.rings([[(c * 0.75 + math.cos(math.tau * j / 6) * r, y, s * 0.75 + math.sin(math.tau * j / 6) * r) for j in range(6)] for r, y in ((0.004, -1.76), (0.032, -1.66), (0.018, -1.57), (0.004, -1.55))], 'LumeCyan')


def pedestal(k, w, h, cor='CastleStone', borda='CastleStoneLight'):
    k.quina(-w / 2, 0, -w / 2, w / 2, h * 0.24, w / 2, borda)
    k.quina(-w * 0.41, h * 0.24, -w * 0.41, w * 0.41, h * 0.82, w * 0.41, cor)
    k.quina(-w * 0.47, h * 0.82, -w * 0.47, w * 0.47, h, w * 0.47, borda)
    k.almofada(-w * 0.32, w * 0.32, h * 0.32, h * 0.74, w * 0.41, 0.015, 0.03, 1, borda, cor)


@peca('estatua_guarda', 1.0, 1.0, 2.75)
def estatuaGuarda(b):
    k = b.m
    pedestal(k, 0.96, 0.62)
    with k.frame(0, 0.62, 0):
        corpoArmadura(k, 0, 'CastleStoneLight', 'CastleStone', 'CastleStone')
        with k.frame(0, 1.42, 0): capacete(k, 0.02, 1.02, 'CastleStoneLight', 'CastleStone')
        k.rings([[(-0.2, 0.05, -0.2), (0.2, 0.05, -0.2), (0.17, 0.05, -0.11), (-0.17, 0.05, -0.11)], [(-0.24, 1.38, -0.17), (0.24, 1.38, -0.17), (0.2, 1.38, -0.1), (-0.2, 1.38, -0.1)]], 'CastleStoneDark')
        with k.frame(0, 0, 0.27):
            k.rings([[(0.005, 0, 0), (0, 0, 0.01), (-0.005, 0, 0), (0, 0, -0.01)], [(0.045, 0.1, 0), (0, 0.1, 0.02), (-0.045, 0.1, 0), (0, 0.1, -0.02)], [(0.05, 0.84, 0), (0, 0.84, 0.024), (-0.05, 0.84, 0), (0, 0.84, -0.024)]], 'CastleStone')
            cx(k, 0, 0.83, 0, 0.32, 0.05, 0.05, 'CastleStoneDark')
            k.tube((0, 0.87, 0), (0, 1.05, 0), 0.025, sides=6, color='CastleStone')
            k.blob((0, 1.07, 0), 0.042, 'CastleStoneDark', 0)


@peca('estatua_rainha', 1.1, 1.1, 3.2)
def estatuaRainha(b):
    k = b.m
    pedestal(k, 1.06, 0.7, 'CastleStone', 'CastleStoneLight')
    with k.frame(0, 0.7, 0):
        n = 16
        saia = [[(math.cos(math.tau * i / n) * r * (1 + (0.07 if i % 2 else -0.03) * f), y, math.sin(math.tau * i / n) * r * q * (1 + (0.07 if i % 2 else -0.03) * f)) for i in range(n)] for r, y, q, f in ((0.42, 0, 0.95, 1), (0.36, 0.35, 0.9, 1), (0.25, 0.85, 0.85, 0.7), (0.17, 1.1, 0.8, 0), (0.2, 1.3, 0.75, 0), (0.21, 1.45, 0.65, 0), (0.08, 1.56, 0.8, 0), (0.06, 1.66, 0.95, 0))]
        k.rings(saia, 'CastleStoneLight', smooth=True)
        k.blob((0, 1.78, 0.015), (0.105, 0.135, 0.12), 'CastleStoneLight', 1, smooth=True)
        k.rings([[(math.cos(math.tau * i / 10) * r, y, math.sin(math.tau * i / 10) * d - 0.045) for i in range(10)] for r, d, y in ((0.2, 0.07, 1.15), (0.17, 0.085, 1.5), (0.13, 0.1, 1.72), (0.12, 0.1, 1.86), (0.05, 0.05, 1.93))], 'CastleStone')
        k.torneia([(0.112, 1.87), (0.125, 1.93)], 'AgedGold', 10, liso=False)
        for i in range(5):
            a = math.pi / 2 + math.tau * i / 5
            k.tube((math.cos(a) * 0.105, 1.92, math.sin(a) * 0.105), (math.cos(a) * 0.13, 2.06 if i == 0 else 2.0, math.sin(a) * 0.13), 0.028, 0.002, 4, 'AgedGold')
        for l in (-1, 1):
            k.path([(l * 0.19, 1.43, 0), (l * 0.27, 1.2, 0.06), (l * 0.2, 1.12, 0.22), (l * 0.05, 1.18, 0.3)], [0.07, 0.065, 0.055, 0.04], 7, 'CastleStoneLight')
        k.torneia([(0.178, 1.08), (0.182, 1.12)], 'AgedGoldDark', 12, tampas=(False, False))
        k.rings([[(-0.24, 0.02, -0.52), (0.24, 0.02, -0.52), (0.3, 0.02, -0.34), (-0.3, 0.02, -0.34)], [(-0.24, 1.42, -0.17), (0.24, 1.42, -0.17), (0.2, 1.46, -0.06), (-0.2, 1.46, -0.06)]], 'CastleStoneDark')
        b.mc.rings([[(math.cos(math.tau * i / 6) * r, 1.26 + y, 0.32 + math.sin(math.tau * i / 6) * r) for i in range(6)] for r, y in ((0.004, -0.13), (0.06, -0.02), (0.055, 0.06), (0.004, 0.2))], 'LumeCyan')


@peca('pilar_vela', 0.52, 0.52, 1.36)
def pilarVela(b):
    k = b.m
    chamas['pilar_vela'] = (0, 1.34, 0)
    k.quina(-0.25, 0, -0.25, 0.25, 0.12, 0.25, 'CastleStone')
    k.torneia([(0.2, 0.12), (0.15, 0.2), (0.13, 0.85), (0.2, 0.95)], 'CastleStoneLight', 8, liso=False)
    k.quina(-0.23, 0.95, -0.23, 0.23, 1.03, 0.23, 'CastleStone')
    k.torneia([(0.16, 0), (0.17, 0.012)], 'MushroomCream', 9, (0, 1.03, 0))
    for x, z, h, r in ((0, 0, 0.27, 0.05), (0.09, 0.06, 0.16, 0.036), (-0.08, 0.08, 0.12, 0.036), (-0.05, -0.1, 0.18, 0.036)): vela(b, x, 1.04, z, h, r)


@peca('alvo', 1.1, 1.0, 1.78, frente=1.0)
def alvo(b):
    with b.frame(0, 0, -0.09): alvoPalha(b.m)


def alvoPalha(k):
    for l in (-1, 1): k.viga((l * 0.48, 0.02, 0.18), (l * 0.12, 1.72, -0.06), 0.075, 0.075, 'WoodDark')
    k.viga((0, 0.02, -0.36), (0, 1.62, -0.08), 0.07, 0.07, 'WoodDark')
    cx(k, 0, 0.44, 0.15, 0.86, 0.07, 0.07, 'WoodDark')
    with k.frame(0, 1.06, 0.12, 0, -8):
        k.torneia([(0.5, 0), (0.52, 0.03), (0.52, 0.11), (0.5, 0.14)], 'HayDark', 20, eixo='z')
        for i, (r, cor) in enumerate(((0.46, 'ClothWhite'), (0.36, 'CastleBanner'), (0.26, 'ClothWhite'), (0.16, 'CastleBanner'), (0.07, 'Gold'))): k.torneia([(r, 0.138 + i * 0.006), (r - 0.004, 0.144 + i * 0.006)], cor, 20, eixo='z', tampas=(False, True), liso=False)
        for x, y in ((0.08, 0.05), (-0.14, 0.12)):
            k.tube((x, y, 0.15), (x * 1.1, y + 0.04, 0.45), 0.009, sides=5, color='PlankLight')
            for g in (0, 90):
                with k.frame(x * 1.1, y + 0.04, 0.42, 0, 0, g): k.quina(-0.03, -0.003, -0.05, 0.03, 0.003, 0.04, 'ClothRed', '', None, 0)


@peca('boneco_treino', 1.26, 0.62, 1.84, solido=[(-0.3, 0, -0.3, 0.3, 1.84, 0.3)])
def bonecoTreino(b):
    k = b.m
    for g in (0, 90):
        with k.frame(0, 0, 0, g): k.quina(-0.3, 0, -0.05, 0.3, 0.08, 0.05, 'BarkDark')
    k.tube((0, 0.05, 0), (0, 1.6, 0), 0.05, sides=8, color='WoodDark')
    k.tube((-0.58, 1.32, 0), (0.58, 1.32, 0), 0.04, sides=8, color='WoodDark')
    k.torneia([(0.13, 0.72), (0.19, 0.8), (0.17, 1.0), (0.21, 1.25), (0.17, 1.42), (0.07, 1.48)], 'Canvas', 10)
    for y in (0.86, 1.14): k.torneia([(0.19, y), (0.205, y + 0.02), (0.195, y + 0.04)], 'Rope', 10, tampas=(False, False))
    for l in (-1, 1): k.torneia([(0.05, 0.2), (0.075, 0.24), (0.075, 0.44), (0.045, 0.47)] if l > 0 else [(0.045, -0.47), (0.075, -0.44), (0.075, -0.24), (0.05, -0.2)], 'Canvas', 8, (0, 1.32, 0), 'x')
    k.blob((0, 1.61, 0), (0.125, 0.145, 0.125), 'Canvas', 1)
    k.torneia([(0.135, 1.62), (0.13, 1.7), (0.08, 1.79), (0.02, 1.82)], 'MetalLight', 10)
    k.torneia([(0.15, 1.605), (0.15, 1.63)], 'MetalDark', 10)
    k.torneia([(0.12, 0), (0.115, 0.012)], 'CastleBanner', 12, (0, 1.12, 0.19), 'z', liso=False)
    k.torneia([(0.055, 0.012), (0.05, 0.02)], 'ClothWhite', 10, (0, 1.12, 0.19), 'z', liso=False)
    k.torneia([(0.19, 0), (0.205, 0.015), (0.205, 0.035), (0.18, 0.05), (0.06, 0.055), (0.04, 0.09)], lambda i, _: ferro if i in (0, 1, 2) else 'PlankDark' if i == 3 else 'MetalLight', 14, (0.42, 1.24, 0.045), 'z', liso=False)


@peca('balista', 2.3, 2.6, 1.5, solido=[(-0.45, 0, -1.3, 0.45, 1.2, 1.3), (-1.15, 0.8, 0.3, 1.15, 1.3, 1.1)])
def balista(b):
    k = b.m
    for x in (-0.36, 0.36):
        k.quina(x - 0.07, 0, -0.75, x + 0.07, 0.16, 0.8, 'BarkDark')
        for z in (-0.55, 0.6): k.viga((x, 0.12, z), (x * 0.42, 0.88, z * 0.12), 0.11, 0.11, 'WoodDark')
    for z in (-0.6, 0.65): k.quina(-0.42, 0.03, z - 0.06, 0.42, 0.13, z + 0.06, 'WoodDark')
    cx(k, 0, 0.8, 0.0, 0.42, 0.16, 0.34, 'WoodDark')
    k.torneia([(0.14, 0.95), (0.14, 1.0)], ferro, 10)
    with k.frame(0, 1.06, 0, 0, -5):
        k.quina(-0.11, -0.06, -1.25, 0.11, 0.07, 1.12, 'PlankDark')
        for x in (-0.075, 0.075): k.quina(x - 0.025, 0.07, -1.2, x + 0.025, 0.12, 1.1, 'WoodDark')
        k.quina(-0.42, -0.12, 0.72, 0.42, 0.24, 0.92, 'BarkDark')
        for l in (-1, 1):
            k.quina(l * 0.42 - 0.05, -0.16, 0.68, l * 0.42 + 0.05, 0.28, 0.96, ferro, ch=0.02)
            k.torneia([(0.055, -0.2), (0.075, -0.17), (0.055, -0.13), (0.055, 0.26), (0.075, 0.29), (0.055, 0.32)], 'Rope', 8, (l * 0.32, 0.0, 0.95))
            k.path([(l * 0.32, 0.06, 0.95), (l * 0.72, 0.06, 0.82), (l * 1.1, 0.06, 0.42)], [0.06, 0.052, 0.034], 6, 'WoodLight')
            k.tube((l * 1.09, 0.06, 0.43), (0, 0.11, -0.5), 0.011, sides=5, color='Rope')
            k.blob((l * 1.1, 0.06, 0.42), 0.045, ferro, 0)
        k.tube((0, 0.115, -0.52), (0, 0.115, 1.12), 0.022, sides=6, color='PlankLight')
        k.tube((0, 0.115, 1.1), (0, 0.115, 1.32), 0.045, 0.002, 4, 'SteelGrayLight')
        for g in (45, 135):
            with k.frame(0, 0.115, -0.4, 0, 0, g): k.quina(-0.085, -0.004, -0.1, 0.085, 0.004, 0.1, 'CastleBanner', '', None, 0)
        cx(k, 0, 0.07, -0.53, 0.09, 0.1, 0.08, ferro)
        k.tube((-0.26, 0.0, -1.1), (0.26, 0.0, -1.1), 0.05, sides=8, color='WoodDark')
        for l in (-1, 1):
            for g in (0, 90):
                with k.frame(l * 0.26, 0, -1.1, 0, g): k.quina(-0.018, -0.2, -0.018, 0.018, 0.2, 0.018, 'PlankLight', ch=0)


@peca('mesa_banquete', 4.0, 1.1, 1.12, solido=[(-2.0, 0, -0.55, 2.0, 0.8, 0.55)], frente=0.6)
def mesaBanquete(b):
    k = b.m
    k.quina(-1.98, 0.7, -0.52, 1.98, 0.78, 0.52, 'WoodDark')
    for x in (-1.6, 0, 1.6): cavalete(k, x, 0.71, 0.85, 'BarkDark')
    k.quina(-1.7, 0.24, -0.04, 1.7, 0.34, 0.04, 'BarkDark')
    k.quina(-2.0, 0.778, -0.55, 2.0, 0.79, 0.55, 'ClothWhite', 'b', None, 0)
    for l in (-1, 1):
        with k.frame(0, 0, 0, 0 if l > 0 else 180): cortina(k, -2.0, 2.0, 0.5, 0.779, 0.538, 0.012, 9, 'ClothWhite', 0.012, n=27)
        with k.frame(0, 0, 0, l * 90): cortina(k, -0.53, 0.53, 0.5, 0.779, 1.985, 0.012, 4, 'ClothWhite', 0.012, n=12)
    k.quina(-1.99, 0.79, -0.18, 1.99, 0.796, 0.18, 'CastleBanner', 'b', None, 0)
    for l in (-1, 1):
        for i in range(5):
            x = -1.55 + 0.775 * i
            prato(k, x, 0.79, l * 0.38, 0.11, 'AgedGold')
            taca(k, x + 0.17 * l, 0.79, l * 0.3)
    k.torneia([(0.2, 0), (0.24, 0.02), (0.235, 0.025)], 'AgedGold', 14, (0, 0.796, 0))
    k.rings([[(-0.02 + math.cos(math.tau * i / 9) * r * 0.15, 0.83 + y, math.sin(math.tau * i / 9) * r * 0.1) for i in range(9)] for r, y in ((0.7, 0), (1, 0.04), (0.85, 0.11), (0.3, 0.145))], 'CopperWorn', smooth=True)
    for l in (-1, 1):
        k.blob((0.08, 0.875, l * 0.085), (0.075, 0.045, 0.04), 'CopperWorn', 0, smooth=True)
        k.tube((0.13, 0.89, l * 0.08), (0.2, 0.93, l * 0.09), 0.012, sides=5, color='Bone')
    for x in (-0.95, 0.95):
        k.torneia([(0.09, 0), (0.1, 0.02), (0.03, 0.04), (0.025, 0.12), (0.17, 0.15), (0.19, 0.19), (0.17, 0.18)], 'AgedGold', 12, (x, 0.796, 0))
        for i in range(8):
            a = i * 2.4
            r = 0.045 * math.sqrt(i)
            k.blob((x + math.cos(a) * r, 0.99 + (0.05 if i < 3 else 0), math.sin(a) * r), 0.045, ('MushroomRed', 'CropGreen', 'GeodePurple')[i % 3], 0, smooth=True)
    for x in (-0.5, 0.5):
        k.torneia([(0.07, 0), (0.05, 0.03), (0.018, 0.06), (0.018, 0.15), (0.04, 0.17), (0.04, 0.18)], 'AgedGold', 8, (x, 0.796, 0))
        vela(b, x, 0.97, 0, 0.1, 0.02)
    for x in (-1.45, 1.45): paesTabua(k, x)


def paesTabua(k, x):
    cx(k, x, 0.796, 0, 0.36, 0.02, 0.2, 'PlankLight')
    for i in (-1, 1): k.blob((x + i * 0.08, 0.845, 0.01 * i), (0.085, 0.05, 0.065), 'DesertSandDark', 1, smooth=True)


def prato(k, x, y, z, r=0.11, cor='PlasterWhite'): k.torneia([(r * 0.6, 0), (r, 0.019), (r * 0.62, 0.007)], cor, 11, (x, y, z))


def taca(k, x, y, z, cor='AgedGold', vinho='CastleBannerDark'):
    k.torneia([(0.032, 0), (0.009, 0.014), (0.009, 0.07), (0.036, 0.11), (0.034, 0.155)], cor, 7, (x, y, z))
    k.torneia([(0.029, 0.154), (0.028, 0.157)], vinho, 7, (x, y, z), tampas=(False, True))


@peca('globo', 0.82, 0.82, 1.24)
def globo(b):
    k = b.m
    for i in range(3):
        a = math.tau * i / 3 + 0.5
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.03, 0.3), (0.16, 0.22), (0.3, 0.012))], [0.035, 0.03, 0.03], 6, 'WoodDark')
    k.torneia([(0.04, 0.2), (0.06, 0.3), (0.03, 0.38), (0.05, 0.47)], 'WoodDark', 8)
    c = (0, 0.82, 0)
    terra = lambda d: 'KhakiLight' if noise.noise(Vector(d) * 1.9 + Vector((3.3, 1.2, 0))) > 0.06 else 'IceDark'
    k.blob(c, 0.31, terra, 2, smooth=True)
    with k.frame(*c, 0, 0, 20):
        k.argola((0, 0, 0), 0.352, 0.018, latao, 20, 'z', 4)
        k.tube((0, -0.37, 0), (0, 0.37, 0), 0.012, sides=6, color=latao)
        for l in (-1, 1): k.blob((0, l * 0.375, 0), 0.028, latao, 0)
    linhas = [[(math.cos(math.tau * i / 20) * r, 0.82 + h, math.sin(math.tau * i / 20) * r) for r, h in ((0.33, -0.02), (0.4, -0.02), (0.4, 0.02), (0.33, 0.02))] for i in range(20)]
    k.rings(linhas + [linhas[0]], 'PlankDark', (False, False))
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.03, 0.46), (0.25, 0.5), (0.36, 0.66), (0.375, 0.81))], 0.016, 5, 'WoodDark')


@peca('telescopio', 1.2, 1.5, 1.9, solido=[(-0.45, 0, -0.45, 0.45, 1.6, 0.45)])
def telescopio(b):
    k = b.m
    for i in range(3):
        a = math.tau * i / 3 + math.pi / 2
        k.viga((math.cos(a) * 0.52, 0.02, math.sin(a) * 0.52), (math.cos(a) * 0.06, 1.14, math.sin(a) * 0.06), 0.06, 0.05, 'WoodDark')
        k.viga((math.cos(a) * 0.3, 0.52, math.sin(a) * 0.3), (0, 0.52, 0), 0.03, 0.03, latao, 0)
    k.torneia([(0.09, 1.08), (0.11, 1.12), (0.07, 1.2), (0.05, 1.3)], latao, 10)
    with k.frame(0, 1.36, 0, 0, -32):
        for l in (-1, 1): cx(k, l * 0.1, -0.12, 0, 0.025, 0.22, 0.08, latao)
        k.torneia([(0.045, -0.72), (0.05, -0.7), (0.05, -0.62), (0.035, -0.61), (0.045, -0.6), (0.045, -0.3), (0.07, -0.29), (0.07, -0.25), (0.062, -0.24), (0.062, 0.2), (0.09, 0.21), (0.09, 0.26), (0.085, 0.27), (0.085, 0.72), (0.105, 0.73), (0.105, 0.8), (0.085, 0.8), (0.085, 0.77)], lambda i, _: latao if i in (0, 1, 2, 5, 6, 7, 9, 10, 11, 13, 14, 15) else 'CastleBannerDark' if i > 6 else 'BrassDark', 12, eixo='z')
        k.torneia([(0.084, 0.771), (0.083, 0.775)], 'GlacierIce', 12, eixo='z', tampas=(False, True))
        k.tube((-0.14, 0, 0), (0.14, 0, 0), 0.025, sides=8, color=latao)


@peca('escrivaninha', 1.5, 0.78, 1.14, tampos=[(0.78, -0.35, 0.68, -0.05, 0.34)], frente=0.7)
def escrivaninha(b):
    k = b.m
    k.quina(-0.75, 0.72, -0.38, 0.75, 0.78, 0.38, 'PlankDark')
    k.quina(-0.5, 0.778, -0.02, 0.5, 0.783, 0.32, 'PineDark', 'b', None, 0)
    for l in (-1, 1):
        x0, x1 = (0.32, 0.72) if l > 0 else (-0.72, -0.32)
        k.quina(x0, 0.06, -0.35, x1, 0.72, 0.31, 'WoodDark')
        k.quina(x0 - 0.01, 0, -0.36, x1 + 0.01, 0.07, 0.33, 'BarkDark')
        for y0, y1 in ((0.1, 0.36), (0.39, 0.52), (0.55, 0.68)): gavetinha(k, x0 + 0.03, x1 - 0.03, y0, y1, 0.31)
    k.quina(-0.32, 0.58, -0.35, 0.32, 0.72, 0.26, 'WoodDark')
    gavetinha(k, -0.28, 0.28, 0.6, 0.7, 0.26)
    k.quina(-0.32, 0.1, -0.35, 0.32, 0.58, -0.32, 'BarkDark')
    k.quina(-0.72, 0.78, -0.37, 0.72, 1.08, -0.34, 'WoodDark')
    k.quina(-0.75, 1.08, -0.38, 0.75, 1.13, -0.12, 'PlankDark')
    for x in (-0.7, -0.35, 0, 0.35, 0.7): k.quina(x - 0.018, 0.78, -0.34, x + 0.018, 1.08, -0.14, 'WoodDark')
    rng = random.Random(8)
    livros(k, -0.68, -0.37, 0.78, -0.33, -0.15, 0.26, rng)
    livros(k, 0.37, 0.68, 0.78, -0.33, -0.15, 0.26, rng, 0.7)
    for i, (x, y) in enumerate(((-0.27, 0.815), (-0.19, 0.815), (-0.23, 0.875))): k.torneia([(0.032, 0), (0.032, 0.2)], ('Paper', 'MummyCloth', 'Paper')[i], 8, (x, y, -0.33), 'z')
    k.quina(0.02, 0.92, -0.34, 0.33, 0.94, -0.15, 'WoodDark')
    pote(k, 0.12, 0.78, -0.23, 0.045, 0.1, 'ClothNavy', None)


def gavetinha(k, x0, x1, y0, y1, z):
    k.almofada(x0, x1, y0, y1, z, 0.018, 0.018, 1, 'PlankDark', 'RoofShingle')
    puxador(k, (x0 + x1) / 2, (y0 + y1) / 2, z + 0.018, 0.015)


@peca('altar', 2.2, 1.16, 1.06, tampos=[(1.06, -1.0, 1.0, -0.42, 0.42)], frente=1.0)
def altar(b):
    k = b.m
    k.quina(-1.05, 0, -0.52, 1.05, 0.14, 0.52, 'CastleStoneDark')
    k.quina(-0.88, 0.14, -0.38, 0.88, 0.92, 0.38, 'CastleStone')
    for x in (-0.84, 0.84):
        for z in (-0.36, 0.36): k.torneia([(0.09, 0.14), (0.065, 0.2), (0.06, 0.84), (0.09, 0.92)], 'CastleStoneLight', 8, (x, 0, z))
    k.quina(-1.1, 0.92, -0.55, 1.1, 1.05, 0.55, 'CastleStoneLight')
    k.quina(-0.36, 1.05, -0.565, 0.36, 1.06, 0.565, 'CastleBanner', 'b', None, 0)
    for l in (-1, 1):
        with k.frame(0, 0, 0, 0 if l > 0 else 180):
            k.chapa([(-0.36, 1.055), (-0.36, 0.42), (0, 0.26), (0.36, 0.42), (0.36, 1.055)], 0.553, 0.565, 'CastleBanner')
            for s in (-1, 1): k.chapa([(0, 0.3), (s * 0.33, 0.445), (s * 0.33, 0.5), (0, 0.355)], 0.565, 0.572, 'AgedGold')
            brasao(k, 0, 0.75, 0.565, 0.8, 'AgedGold', 0.008)
    for x in (-0.62, 0.62): k.almofada(x - 0.17, x + 0.17, 0.24, 0.82, 0.38, 0.02, 0.04, 1, 'CastleStoneLight', 'CastleStoneDark')


@peca('banco_capela', 2.2, 0.66, 1.0, frente=0.3)
def bancoCapela(b):
    k = b.m
    for x in (-1.06, 1.06):
        with k.frame(x, 0, 0, -90): k.chapa([(-0.31, 0), (0.31, 0), (0.31, 0.94), (0.24, 1.0), (0.17, 0.96), (0.08, 0.66), (-0.2, 0.62), (-0.27, 0.5)], -0.04, 0.04, 'WoodDark')
    k.quina(-1.02, 0.4, -0.22, 1.02, 0.46, 0.24, 'PlankDark')
    k.quina(-1.02, 0.28, 0.16, 1.02, 0.4, 0.2, 'WoodDark')
    k.rings([[(-1.02, 0.46, -0.13), (1.02, 0.46, -0.13), (1.02, 0.46, -0.18), (-1.02, 0.46, -0.18)], [(-1.02, 0.92, -0.2), (1.02, 0.92, -0.2), (1.02, 0.92, -0.25), (-1.02, 0.92, -0.25)]], 'PlankDark')
    k.quina(-1.02, 0.9, -0.29, 1.02, 0.96, -0.17, 'WoodDark')
    k.quina(-1.02, 0.12, -0.28, 1.02, 0.17, -0.14, 'WoodDark')


@peca('leitoril', 0.68, 0.56, 1.38, frente=0.6)
def leitoril(b):
    k = b.m
    k.quina(-0.26, 0, -0.24, 0.26, 0.08, 0.24, 'WoodDark')
    k.torneia([(0.12, 0.08), (0.07, 0.18), (0.05, 0.3), (0.05, 0.8), (0.09, 0.9), (0.05, 1.0), (0.07, 1.1)], 'WoodDark', 8)
    with k.frame(0, 1.16, 0, 0, 30):
        k.quina(-0.32, -0.025, -0.23, 0.32, 0.015, 0.23, 'PlankDark')
        k.quina(-0.32, 0.015, 0.19, 0.32, 0.05, 0.23, 'WoodDark')
        livroAberto(k, 0, 0.015, -0.02, 0.5, 0.34)


def livroAberto(k, x, y, z, w, d, capa='CastleBanner', texto=True):
    with k.frame(x, y, z):
        k.quina(-w / 2, 0, -d / 2, w / 2, 0.01, d / 2, capa, '', None, 0)
        for l in (-1, 1):
            p = [(0.0, 0.01), (0.0, 0.03), (0.12, 0.052), (0.42, 0.04), (0.94, 0.022), (0.94, 0.01)]
            k.rings([[(l * u * w / 2, v, t) for u, v in p] for t in (-d / 2 + 0.012, d / 2 - 0.012)], 'Paper')
            if not texto: continue
            for i in range(6):
                t = -d * 0.36 + d * 0.13 * i
                a, c = 0.18, 0.62 if i == 5 else 0.84
                h = lambda u: 0.0535 - 0.0125 * (u - 0.12) / 0.3 if u < 0.42 else 0.0415 - 0.018 * (u - 0.42) / 0.52
                for q0, q1 in ((a, 0.42), (0.42, c)):
                    pts = [(l * q0 * w / 2, h(q0), t + 0.004), (l * q1 * w / 2, h(q1), t + 0.004), (l * q1 * w / 2, h(q1), t - 0.004), (l * q0 * w / 2, h(q0), t - 0.004)]
                    k.pol(pts if l > 0 else pts[::-1], 'StoneDust')
        k.quina(-0.008, 0.03, -d / 2, 0.008, 0.036, d / 2 + 0.05, 'AgedGold', '', None, 0)


def caixaSarcofago(k, w, d, h, aberto=False):
    k.quina(-w / 2, 0, -d / 2, w / 2, 0.12, d / 2, 'CastleStoneDark')
    i = 0.07
    if aberto:
        for x in (-w / 2 + i + 0.06, w / 2 - i - 0.06): k.quina(x - 0.06, 0.12, -d / 2 + i, x + 0.06, h, d / 2 - i, 'CastleStone', 'b')
        for z in (-d / 2 + i + 0.06, d / 2 - i - 0.06): k.quina(-w / 2 + i + 0.12, 0.12, z - 0.06, w / 2 - i - 0.12, h, z + 0.06, 'CastleStone', 'bed', None, 0)
        k.quad((-w / 2 + i + 0.12, 0.2, d / 2 - i - 0.12), (w / 2 - i - 0.12, 0.2, d / 2 - i - 0.12), (w / 2 - i - 0.12, 0.2, -d / 2 + i + 0.12), (-w / 2 + i + 0.12, 0.2, -d / 2 + i + 0.12), 'BasaltDark')
    else: k.quina(-w / 2 + i, 0.12, -d / 2 + i, w / 2 - i, h, d / 2 - i, 'CastleStone', 'b')
    for giro, larg, prof, n in ((0, w, d, 1), (180, w, d, 1), (90, d, w, 3), (270, d, w, 3)):
        with k.frame(0, 0, 0, giro):
            passo = (larg - 2 * i - 0.1) / n
            for q in range(n):
                x = -larg / 2 + i + 0.05 + passo * q
                k.almofada(x + 0.04, x + passo - 0.04, 0.2, h - 0.08, prof / 2 - i, 0.018, 0.035, 1, 'CastleStoneLight', 'CastleStoneDark')


@peca('sarcofago', 1.1, 2.3, 1.12)
def sarcofago(b):
    k = b.m
    caixaSarcofago(k, 1.06, 2.26, 0.74)
    k.quina(-0.53, 0.74, -1.13, 0.53, 0.84, 1.13, 'CastleStoneLight')
    with k.frame(0, 0.84, 0):
        fofo(k, 0, 0, -0.85, 0.46, 0.09, 0.26, 'CastleStone', 0.4)
        k.blob((0, 0.15, -0.82), (0.095, 0.11, 0.125), 'CastleStoneLight', 1, smooth=True)
        k.rings([[(x * w, max(0.0, y) * h, z) for x, y in ((1, 0), (0.92, 0.6), (0.5, 1), (-0.5, 1), (-0.92, 0.6), (-1, 0))] for w, h, z in ((0.1, 0.1, -0.7), (0.24, 0.19, -0.6), (0.25, 0.22, -0.3), (0.2, 0.18, 0.1), (0.22, 0.16, 0.7), (0.19, 0.17, 0.92))], 'CastleStoneLight')
        k.quina(-0.12, 0.1, 0.92, 0.12, 0.22, 1.0, 'CastleStone')
        with k.frame(0, 0.215, 0.92, 0, -90): espada(k, 0, 0, 0, 1.2, 0, 'CastleStoneDark')
        for l in (-1, 1): k.path([(l * 0.23, 0.12, -0.52), (l * 0.25, 0.15, -0.28), (l * 0.05, 0.23, -0.14)], [0.055, 0.05, 0.04], 6, 'CastleStone')


@peca('sarcofago_aberto', 1.66, 2.3, 0.8)
def sarcofagoAberto(b):
    k = b.m
    with k.frame(-0.29, 0, 0):
        caixaSarcofago(k, 1.06, 2.26, 0.74, True)
        ossada(k, 0, 0.2, 0)
    with k.frame(0.36, 0.02, 0.1, 4, 0, 65): k.quina(0.0, -0.05, -1.02, 0.84, 0.06, 1.02, 'CastleStoneLight')


def ossada(k, x, y, z):
    with k.frame(x, y, z):
        caveira(k, 0, 0.0, -0.75, 1.0, 0)
        k.tube((0, 0.05, -0.62), (0, 0.05, -0.1), 0.02, sides=6, color='OldBone')
        for i in range(4): k.path([(-0.15 + 0.01 * i, 0.03, -0.5 + 0.09 * i), (-0.1, 0.1, -0.52 + 0.09 * i), (0, 0.12, -0.53 + 0.09 * i), (0.1, 0.1, -0.52 + 0.09 * i), (0.15 - 0.01 * i, 0.03, -0.5 + 0.09 * i)], 0.012, 4, 'Bone')
        k.hull([(-0.14, 0.02, -0.08), (0.14, 0.02, -0.08), (-0.1, 0.09, -0.06), (0.1, 0.09, -0.06), (-0.06, 0.02, 0.06), (0.06, 0.02, 0.06)], 'OldBone')
        for l in (-1, 1):
            k.tube((l * 0.09, 0.04, 0.02), (l * 0.11, 0.05, 0.42), 0.02, 0.018, 6, 'Bone')
            k.blob((l * 0.11, 0.045, 0.44), 0.03, 'OldBone', 0)
            k.tube((l * 0.11, 0.045, 0.45), (l * 0.1, 0.03, 0.82), 0.017, 0.014, 6, 'Bone')
            k.tube((l * 0.2, 0.05, -0.54), (l * 0.25, 0.03, -0.24), 0.016, sides=6, color='Bone')
            k.tube((l * 0.25, 0.03, -0.23), (l * 0.18, 0.03, 0.02), 0.014, sides=6, color='Bone')


def caveira(k, x, y, z, s=1.0, yaw=0, cor='Bone'):
    with k.frame(x, y, z, yaw, scale=s):
        k.blob((0, 0.115, -0.015), (0.078, 0.075, 0.095), cor, 1, smooth=True)
        k.hull([(-0.055, 0.09, 0.03), (0.055, 0.09, 0.03), (-0.045, 0.03, 0.055), (0.045, 0.03, 0.055), (-0.045, 0.09, 0.077), (0.045, 0.09, 0.077), (-0.038, 0.035, 0.078), (0.038, 0.035, 0.078), (-0.045, 0.035, 0.0), (0.045, 0.035, 0.0)], cor)
        k.hull([(-0.045, 0.0, 0.0), (0.045, 0.0, 0.0), (-0.032, 0.0, 0.074), (0.032, 0.0, 0.074), (-0.048, 0.024, 0.0), (0.048, 0.024, 0.0), (-0.034, 0.024, 0.076), (0.034, 0.024, 0.076)], 'OldBone')
        for l in (-1, 1): k.hull([(l * 0.032 + math.cos(t) * 0.019, 0.098 + math.sin(t) * 0.02, q) for t in [math.tau * i / 6 for i in range(6)] for q in (0.05, 0.0815)], 'Soot')
        k.hull([(-0.01, 0.055, 0.07), (0.01, 0.055, 0.07), (0, 0.075, 0.07), (-0.01, 0.055, 0.081), (0.01, 0.055, 0.081), (0, 0.075, 0.081)], 'Soot')


def tumuloBase(k, d=1.9, cor='Soil'):
    with k.frame(0, 0, 0.1): k.rings([[(-0.42, 0, -d / 2 + 0.2), (0.42, 0, -d / 2 + 0.2), (0.42, 0, d / 2 - 0.1), (-0.42, 0, d / 2 - 0.1)][::-1], [(-0.27, 0.16, -d / 2 + 0.24), (0.27, 0.16, -d / 2 + 0.24), (0.25, 0.14, d / 2 - 0.3), (-0.25, 0.14, d / 2 - 0.3)][::-1]], cor)
    rng = random.Random(4)
    for i in range(10):
        l, z = (1 if i % 2 else -1), -0.6 + 0.16 * i
        rocha(k, l * rng.uniform(0.38, 0.42), z, 0.075 + rng.random() * 0.03, rng.choice(('CastleStoneDark', 'SlateRock')), i)


def inscricao(k, y, w, z, n=3):
    for i in range(n): k.quina(-w / 2 * (1 if i < n - 1 else 0.6), y - i * 0.07, z, w / 2 * (1 if i < n - 1 else 0.6), y - i * 0.07 + 0.014, z + 0.003, 'CastleStoneDark', 't', None, 0)


@peca('tumulo_a', 1.05, 2.1, 1.12)
def tumuloA(b):
    k = b.m
    tumuloBase(k)
    k.quina(-0.38, 0, -1.0, 0.38, 0.12, -0.72, 'CastleStoneDark')
    k.chapa([(-0.3, 0.1), (0.3, 0.1), (0.3, 0.8), (0.23, 0.98), (0.1, 1.09), (-0.1, 1.09), (-0.23, 0.98), (-0.3, 0.8)], -0.93, -0.79, 'CastleStoneLight', 'CastleStone', 0.018)
    brasao(k, 0, 0.84, -0.79, 0.5, 'CastleStoneDark', 0.006)
    inscricao(k, 0.56, 0.36, -0.79)


@peca('tumulo_b', 1.05, 2.1, 1.42)
def tumuloB(b):
    k = b.m
    tumuloBase(k)
    k.quina(-0.4, 0, -1.02, 0.4, 0.16, -0.66, 'CastleStoneDark')
    k.quina(-0.29, 0.16, -0.96, 0.29, 0.3, -0.72, 'CastleStone')
    k.quina(-0.08, 0.3, -0.9, 0.08, 1.4, -0.78, 'CastleStoneLight')
    k.quina(-0.32, 0.94, -0.9, -0.08, 1.1, -0.78, 'CastleStoneLight', 'd')
    k.quina(0.08, 0.94, -0.9, 0.32, 1.1, -0.78, 'CastleStoneLight', 'e')
    k.argola((0, 1.02, -0.84), 0.21, 0.035, 'CastleStone', 14, 'z', 4)
    losango(k, 0, 1.02, -0.78, 0.09, 0.13, 'CastleStoneDark', 0.012)


@peca('tumulo_c', 1.05, 2.1, 0.62)
def tumuloC(b):
    k = b.m
    k.quina(-0.5, 0, -1.02, 0.5, 0.2, 1.02, 'CastleStoneDark')
    k.quina(-0.42, 0.2, -0.94, 0.42, 0.34, 0.94, 'CastleStone')
    k.rings([[(-0.42, 0.34, 0.94), (0.42, 0.34, 0.94), (0.42, 0.34, -0.94), (-0.42, 0.34, -0.94)], [(-0.36, 0.42, 0.88), (0.36, 0.42, 0.88), (0.36, 0.42, -0.88), (-0.36, 0.42, -0.88)]], 'CastleStoneLight')
    k.quina(-0.05, 0.42, -0.55, 0.05, 0.47, 0.6, 'CastleStone', 'b')
    k.quina(-0.22, 0.42, -0.3, -0.05, 0.47, -0.2, 'CastleStone', 'bd')
    k.quina(0.05, 0.42, -0.3, 0.22, 0.47, -0.2, 'CastleStone', 'be')
    for x, z, h in ((-0.24, 0.72, 0.1), (0.25, 0.7, 0.07)): vela(b, x, 0.42, z, h, 0.03)
    for i in range(5):
        a = i * 1.3
        k.tube((0.2, 0.43, -0.62), (0.2 + math.cos(a) * 0.05, 0.53, -0.62 + math.sin(a) * 0.05), 0.005, sides=4, color='MossGreen')
        k.blob((0.2 + math.cos(a) * 0.055, 0.54, -0.62 + math.sin(a) * 0.055), 0.028, ('CactusFlower', 'EyeWhite')[i % 2], 0)


@peca('nicho_ossos', 1.4, 0.36, 1.3, onde='parede')
def nichoOssos(b):
    k = b.m
    for y, h in ((0, 0.12), (0.6, 0.08), (1.18, 0.12)): k.quina(-0.7, y, 0, 0.7, y + h, 0.36, 'CastleStone')
    for x in (-0.63, 0.63): k.quina(x - 0.055, 0.12, 0, x + 0.055, 1.18, 0.33, 'CastleStoneDark', 'bc')
    k.quina(-0.56, 0.12, 0, 0.56, 1.18, 0.03, 'BasaltDark', 'edbct', None, 0)
    for i, x in enumerate((-0.4, -0.13, 0.14, 0.41)): caveira(k, x, 0.68, 0.16, 1.25, (12, -8, 5, -14)[i])
    rng = random.Random(3)
    for f in range(4):
        for i in range(8 - f):
            x = -0.42 + 0.115 * i + f * 0.057
            y = 0.155 + f * 0.085
            k.tube((x, y, 0.05), (x, y, 0.29), 0.032, sides=6, color=('OldBone', 'Bone')[(i + f) % 2])
            for s in (-1, 1): k.blob((x + s * 0.02, y, 0.295), 0.03, ('Bone', 'OldBone')[(i + f) % 2], 0) if i % 2 == 0 and f % 2 == 0 else None


@peca('velas_grupo', 0.56, 0.5, 0.4, solido=None)
def velasGrupo(b):
    chamas['velas_grupo'] = (0, 0.36, 0)
    b.m.torneia([(0.23, 0), (0.24, 0.008), (0.17, 0.018)], 'MushroomCream', 11, liso=False)
    for x, z, h, r in ((0, 0, 0.32, 0.05), (0.13, 0.05, 0.2, 0.042), (-0.12, 0.07, 0.24, 0.04), (0.05, 0.15, 0.12, 0.045), (-0.07, -0.13, 0.17, 0.042), (0.12, -0.11, 0.1, 0.04), (-0.19, -0.03, 0.08, 0.035)): vela(b, x, 0.008, z, h, r)


@peca('sino_grande', 2.1, 1.5, 2.6, solido=[(-1.05, 0, -0.75, -0.8, 2.6, 0.75), (0.8, 0, -0.75, 1.05, 2.6, 0.75), (-0.8, 0.75, -0.55, 0.8, 2.6, 0.55), (-0.5, 0, -0.5, 0.5, 0.8, 0.5)])
def sinoGrande(b):
    k = b.m
    for x in (-0.92, 0.92):
        k.quina(x - 0.09, 0, -0.75, x + 0.09, 0.16, 0.75, 'BarkDark')
        k.quina(x - 0.08, 0.16, -0.08, x + 0.08, 2.4, 0.08, 'WoodDark')
        for l in (-1, 1): k.viga((x, 0.14, l * 0.62), (x, 1.5, l * 0.06), 0.11, 0.11, 'WoodDark')
    k.quina(-1.04, 2.38, -0.13, 1.04, 2.6, 0.13, 'BarkDark')
    for x in (-0.12, 0.12): cx(k, x, 2.14, 0, 0.05, 0.27, 0.09, ferro)
    k.torneia([(0.58, 0.8), (0.6, 0.84), (0.58, 0.92), (0.46, 1.1), (0.4, 1.4), (0.38, 1.75), (0.34, 1.95), (0.2, 2.08), (0.1, 2.12), (0.1, 2.24)], lambda i, _: 'AgedGold' if i in (0, 1, 3) else 'AgedGoldDark' if i in (2, 5) else 'Brass', 18, tampas=(False, True))
    k.rings([[(math.cos(math.tau * i / 18) * r, y, math.sin(math.tau * i / 18) * r) for i in range(18)] for r, y in ((0.58, 0.8), (0.42, 1.1), (0.34, 1.8), (0.02, 1.98))], 'BrassDark', (False, True), True, True)
    k.tube((0, 0.9, 0), (0, 1.95, 0), 0.03, sides=6, color=ferro)
    k.blob((0, 0.88, 0), 0.1, ferro, 1)
    k.tube((0, 0.18, 0), (0, 0.8, 0), 0.02, sides=6, color='Rope')
    k.torneia([(0.028, 0.15), (0.04, 0.2), (0.025, 0.25)], 'Rope', 7)
    k.quina(-0.83, 0, -0.06, 0.83, 0.12, 0.06, 'BarkDark')


def cristal(b, x, z, h, r, inclina=0, giro=0, cor='LumeCyan', y=0.0, n=6):
    with b.frame(x, y, z, giro, inclina): b.mc.rings([[(math.cos(math.tau * i / n) * q * r, t * h, math.sin(math.tau * i / n) * q * r) for i in range(n)] for q, t in ((0.7, 0), (1, 0.18), (0.82, 0.72), (0.05, 1))], cor)


def pedestalLume(k, h, r=0.3):
    k.torneia([(r, 0), (r, h * 0.16), (r * 0.72, h * 0.26), (r * 0.66, h * 0.74), (r * 0.95, h * 0.88), (r * 0.95, h)], lambda i, _: 'CastleStone' if i in (0, 4) else 'CastleStoneLight', 8, liso=False)
    k.torneia([(r * 0.96, h * 0.9), (r * 1.0, h * 0.93), (r * 0.96, h * 0.96)], 'AgedGold', 8, liso=False, tampas=(False, False))


@peca('cristal_lume_a', 0.66, 0.66, 1.9)
def cristalLumeA(b):
    chamas['cristal_lume_a'] = (0, 1.4, 0)
    pedestalLume(b.m, 0.9)
    cristal(b, 0, 0, 1.0, 0.13, y=0.88)
    for i in range(4): cristal(b, math.cos(i * 1.6 + 0.4) * 0.12, math.sin(i * 1.6 + 0.4) * 0.12, 0.34 + 0.1 * (i % 2), 0.06, 16, 90 - math.degrees(i * 1.6 + 0.4), ('LumeBlue', 'LumeCyan')[i % 2], 0.88)


@peca('cristal_lume_b', 0.6, 0.6, 1.5)
def cristalLumeB(b):
    chamas['cristal_lume_b'] = (0, 1.18, 0)
    k = b.m
    pedestalLume(k, 0.8)
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.24, 0.79), (0.31, 0.95), (0.24, 1.12), (0.16, 1.16))], [0.024, 0.022, 0.018, 0.01], 5, 'AgedGold')
    b.mc.rings([[(math.cos(math.tau * i / 8) * r, y, math.sin(math.tau * i / 8) * r) for i in range(8)] for r, y in ((0.01, 0.84), (0.17, 1.06), (0.17, 1.2), (0.01, 1.48))], 'LumeTeal')


@peca('cristal_lume_c', 0.9, 0.8, 0.95)
def cristalLumeC(b):
    chamas['cristal_lume_c'] = (0, 0.55, 0)
    for i, (x, z, r) in enumerate(((0, 0, 0.26), (0.24, 0.12, 0.17), (-0.24, 0.08, 0.18), (0.05, -0.2, 0.18), (-0.02, 0.24, 0.13))): rocha(b.m, x, z, r, ('CavernRock', 'CavernRockLight')[i % 2], i + 2, 0.55)
    for x, z, h, r, inc, g, cor in ((0, 0, 0.8, 0.11, 0, 0, 'LumeCyan'), (0.17, 0.04, 0.52, 0.075, 20, 78, 'LumeBlue'), (-0.16, 0.05, 0.6, 0.08, 18, -72, 'LumeCyan'), (0.03, 0.17, 0.36, 0.06, 26, 10, 'LumeWhite'), (0.02, -0.15, 0.48, 0.07, 20, 175, 'LumeBlue')): cristal(b, x, z, h, r, inc, g, cor, 0.1)


@peca('incensario', 0.46, 0.46, 1.3, solido=[(-0.15, 0, -0.15, 0.15, 1.3, 0.15)])
def incensario(b):
    k = b.m
    for i in range(3):
        a = math.tau * i / 3 + 0.5
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.01, 0.2), (0.1, 0.12), (0.2, 0.02))], 0.018, 5, latao)
    k.torneia([(0.02, 0.12), (0.035, 0.2), (0.016, 0.28), (0.016, 0.78), (0.04, 0.84), (0.02, 0.9)], latao, 8)
    k.torneia([(0.05, 0.88), (0.15, 0.96), (0.17, 1.04), (0.16, 1.06), (0.12, 1.03)], latao, 12)
    b.mg.torneia([(0.125, 1.035), (0.12, 1.045)], 'Ember', 12, tampas=(False, True))
    for i in range(4):
        a = math.tau * i / 4
        k.tube((math.cos(a) * 0.145, 1.05, math.sin(a) * 0.145), (math.cos(a) * 0.09, 1.17, math.sin(a) * 0.09), 0.012, sides=5, color=latao)
    k.torneia([(0.12, 1.15), (0.1, 1.2), (0.05, 1.24), (0.02, 1.26), (0.025, 1.28), (0.005, 1.3)], latao, 12)


@peca('tocha_parede', 0.2, 0.36, 0.72, onde='parede', solido=None)
def tochaParede(b):
    k = b.m
    chamas['tocha_parede'] = (0, 0.72, 0.235)
    k.quina(-0.05, 0.06, 0, 0.05, 0.36, 0.022, ferro)
    for y in (0.1, 0.32): k.cravo(0, y, 0.022, 0.014, 0.01)
    k.viga((0, 0.12, 0.015), (0, 0.18, 0.13), 0.028, 0.028, ferro, 0)
    k.viga((0, 0.3, 0.015), (0, 0.32, 0.17), 0.028, 0.028, ferro, 0)
    k.argola((0, 0.32, 0.17), 0.045, 0.012, ferro, 8, 'y', 4)
    k.tube((0, 0.0, 0.105), (0, 0.56, 0.22), 0.022, 0.032, 7, 'WoodDark')
    k.tube((0, 0.5, 0.208), (0, 0.66, 0.24), 0.045, 0.062, 8, 'Leather')
    k.tube((0, 0.6, 0.228), (0, 0.625, 0.233), 0.066, 0.068, 8, ferro)
    b.mg.torneia([(0.045, 0.655), (0.035, 0.695), (0.012, 0.72)], 'Ember', 7, (0, 0, 0.24))


def lanterna(b, y, s=1.0, z=0.0):
    k = b.m
    with b.frame(0, y, z, scale=s):
        k.quina(-0.085, 0, -0.085, 0.085, 0.03, 0.085, ferro)
        for x in (-0.072, 0.072):
            for q in (-0.072, 0.072): k.quina(x - 0.01, 0.03, q - 0.01, x + 0.01, 0.23, q + 0.01, ferro, 'bc', None, 0)
        k.rings([[(l * r, h, m * r) for l, m in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for r, h in ((0.105, 0.23), (0.105, 0.245), (0.04, 0.3), (0.03, 0.32))], ferro)
        k.torneia([(0.03, 0.03), (0.028, 0.11)], 'MushroomCream', 7)
        b.mg.torneia([(0.008, 0.11), (0.024, 0.135), (0.002, 0.19)], 'Flash', 6)
        for g in (0, 90, 180, 270):
            with b.frame(0, 0, 0, g): b.mv.quad((-0.062, 0.03, 0.072), (0.062, 0.03, 0.072), (0.062, 0.23, 0.072), (-0.062, 0.23, 0.072), 'TorchGlow')


@peca('lanterna_parede', 0.28, 0.42, 0.62, onde='parede', solido=None)
def lanternaParede(b):
    k = b.m
    chamas['lanterna_parede'] = (0, 0.17, 0.27)
    k.quina(-0.05, 0.28, 0, 0.05, 0.6, 0.022, ferro)
    k.path([(0, 0.52, 0.015), (0, 0.56, 0.14), (0, 0.55, 0.24), (0, 0.5, 0.275)], 0.014, 6, ferro)
    k.viga((0, 0.34, 0.015), (0, 0.55, 0.17), 0.02, 0.02, ferro, 0)
    k.argola((0, 0.45, 0.27), 0.04, 0.009, ferro, 8, 'z', 4)
    lanterna(b, 0.0, 1.3, 0.27)


@peca('lanterna_teto', 0.3, 0.3, 1.0, onde='teto', solido=None)
def lanternaTeto(b):
    k = b.m
    chamas['lanterna_teto'] = (0, -0.8, 0)
    k.torneia([(0.06, -0.03), (0.06, 0)], ferro, 8)
    corrente(k, (0, -0.02, 0), (0, -0.5, 0), 0.02)
    k.argola((0, -0.53, 0), 0.04, 0.01, ferro, 8, 'z', 4)
    lanterna(b, -1.0, 1.38)


@peca('lanterna_poste', 0.96, 0.5, 2.9, solido=[(-0.4, 0, -0.2, 0.0, 2.9, 0.2)])
def lanternaPoste(b):
    k = b.m
    chamas['lanterna_poste'] = (0.28, 2.17, 0)
    with b.frame(-0.2, 0, 0):
        k.quina(-0.2, 0, -0.2, 0.2, 0.2, 0.2, 'CastleStoneDark')
        k.quina(-0.065, 0.2, -0.065, 0.065, 2.86, 0.065, 'WoodDark')
        k.torneia([(0.11, 2.85), (0.02, 2.9)], 'BarkDark', 4)
        k.quina(-0.2, 2.58, -0.04, 0.66, 2.67, 0.04, 'WoodDark')
        k.viga((0.04, 2.2, 0), (0.36, 2.59, 0), 0.06, 0.06, 'WoodDark')
        corrente(k, (0.48, 2.585, 0), (0.48, 2.46, 0), 0.016)
        k.argola((0.48, 2.435, 0), 0.036, 0.009, ferro, 8, 'z', 4)
        with b.frame(0.48, 0, 0): lanterna(b, 2.0, 1.28)


@peca('vela_mesa', 0.24, 0.17, 0.26, onde='tampo', solido=None)
def velaMesa(b):
    chamas['vela_mesa'] = (0, 0.24, 0)
    b.m.torneia([(0.055, 0), (0.08, 0.018), (0.075, 0.02), (0.05, 0.01), (0.028, 0.012), (0.028, 0.04), (0.02, 0.04)], latao, 12)
    b.m.argola((0.09, 0.02, 0), 0.02, 0.006, latao, 8, 'z', 4)
    vela(b, 0, 0.03, 0, 0.15, 0.02)


@peca('braseiro', 0.84, 0.84, 1.02)
def braseiro(b):
    k = b.m
    chamas['braseiro'] = (0, 0.95, 0)
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        c, s = math.cos(a), math.sin(a)
        k.path([(c * r, y, s * r) for r, y in ((0.38, 0.02), (0.27, 0.3), (0.26, 0.55), (0.36, 0.84))], [0.026, 0.022, 0.022, 0.026], 6, ferro)
    k.argola((0, 0.36, 0), 0.26, 0.014, ferro, 14, 'y', 4)
    k.torneia([(0.12, 0.58), (0.3, 0.68), (0.39, 0.84), (0.41, 0.85), (0.41, 0.89), (0.36, 0.89), (0.3, 0.78)], ferro, 14, liso=False)
    k.torneia([(0.33, 0.8), (0.32, 0.83)], 'Soot', 12, tampas=(False, True), liso=False)
    rng = random.Random(6)
    for i in range(15):
        a, r = i * 2.4, 0.075 * math.sqrt(i)
        (b.mg if i % 3 else k).blob((math.cos(a) * r, 0.86 + 0.05 * (1 - r / 0.3), math.sin(a) * r), 0.06, ('Soot', 'Ember', 'Fire')[i % 3], 0, 0.2, i)
