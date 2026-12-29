from OFICINA_mer_base import *
import OFICINA_mer_base as base
from OFICINA_acervo_cidade_kit import Enxuta, sem_avesso


def mer(nome, *medidas, onde='chao', **op):
    guarda = base.mer(nome, *medidas, onde=onde, **op)

    def recebe(faz):
        def limpa(p, rng, i):
            p.__class__ = Enxuta
            faz(p, rng, i)
            if onde == 'chao': sem_avesso(p)
            elif onde == 'tampo': semFundo(p)
        guarda(limpa)
        return faz
    return recebe


def pes(p, w, d, h, cor, g=0.05, recuo=0.03):
    for sx in (-1, 1):
        for sz in (-1, 1):
            x, z = sx * (w / 2 - recuo - g / 2), sz * (d / 2 - recuo - g / 2)
            p.bloco(x - g / 2, 0, z - g / 2, x + g / 2, h, z + g / 2, cor)


def garrafa(p, x, y, z, cor, s=1.0, rotulo='PlasterCream'):
    p.torno([(0.036 * s, y), (0.036 * s, y + 0.15 * s), (0.013 * s, y + 0.2 * s), (0.013 * s, y + 0.27 * s)], cor, 5, (x, 0, z), tampas=(False, True))
    if rotulo: p.bloco(x - 0.026 * s, y + 0.05 * s, z + 0.02 * s, x + 0.026 * s, y + 0.115 * s, z + 0.037 * s, rotulo)


def lata_(p, x, y, z, cor, r=0.04, h=0.11):
    p.torno([(r, y), (r, y + h)], cor, 6, (x, 0, z), tampas=(False, True))


def semBaixo(p, novas, em='k'): bmesh.ops.delete(p.camada(em).bm, geom=[f for f in novas if (f.normal_update() or f.normal.y) < -0.25], context='FACES')


def monte(p, rng, x0, x1, z0, z1, y, sobe, r, cores, passo=2.15, treme=0.12):
    nx, nz = max(1, int((x1 - x0) / (r * passo))), max(1, int((z1 - z0) / (r * passo)))
    for i in range(nx):
        for j in range(nz):
            v = (j + 0.5) / nz
            semBaixo(p, p.bola((x0 + (x1 - x0) * (i + 0.5) / nx + rng.uniform(-treme, treme) * r, y + sobe * (1 - v) + r * 0.7 + rng.uniform(0, 0.5) * r, z0 + (z1 - z0) * v), r, rng.choice(cores)))


def peixe(p, x, y, z, comp, cor, barriga, giro=0):
    with p.frame(x, y, z, giro):
        s = comp
        p.aneis([[(-u * s, a * s * math.sin(t) * 0.62 + 0.085 * s, a * s * math.cos(t)) for t in (math.tau * k / 6 for k in range(6))] for u, a in ((-0.5, 0.02), (-0.34, 0.085), (-0.1, 0.12), (0.16, 0.09), (0.34, 0.03))], cor, liso=True)
        p.prisma([(-0.33 * s, 0.0), (-0.52 * s, 0.13 * s), (-0.47 * s, 0.0), (-0.52 * s, -0.13 * s)], 'y', 0.07 * s, 0.1 * s, barriga)
        p.bola((0.38 * s, 0.13 * s, 0.03 * s), 0.018 * s, 'EyeBlack')


@mer('com_piano', 1.54, 1.04, 1.25, solido=[(-0.75, 0, -0.5, 0.75, 1.27, 0.12), (-0.36, 0, 0.16, 0.36, 0.5, 0.52)], frente=0.5)
def piano(p, rng, i):
    m, e = 'WoodDark', 'RootDark'
    p.bloco(-0.74, 0.06, -0.3, 0.74, 1.2, 0.02, m, 0.012)
    p.bloco(-0.77, 1.2, -0.31, 0.77, 1.25, 0.06, e, 0.015)
    p.bloco(-0.74, 0, -0.3, 0.74, 0.08, 0.06, e, 0.01)
    p.bloco(-0.74, 0.62, 0.0, 0.74, 0.7, 0.32, m, 0.012)
    for s in (-1, 1):
        p.bloco(s * 0.705 - 0.035, 0.7, 0.0, s * 0.705 + 0.035, 0.86, 0.32, m, 0.012)
        p.torno([(0.05, 0.0), (0.035, 0.08), (0.05, 0.3), (0.032, 0.55), (0.055, 0.62)], e, 8, (s * 0.68, 0, 0.26))
        p.bloco(s * 0.4 - 0.22, 0.76, 0.018, s * 0.4 + 0.22, 1.14, 0.036, e, 0.008)
        p.cano([(s * 0.42, 0.95, 0.03), (s * 0.42, 0.95, 0.1), (s * 0.42, 1.0, 0.1)], 0.012, 'Brass')
        p.torno([(0.02, 1.0), (0.02, 1.1)], 'PlasterCream', 6, (s * 0.42, 0, 0.1))
    p.bloco(-0.665, 0.7, 0.12, 0.665, 0.73, 0.3, 'PlasterWhite')
    for k in range(1, 40): p.bloco(-0.665 + k * 1.33 / 40 - 0.0015, 0.7295, 0.12, -0.665 + k * 1.33 / 40 + 0.0015, 0.7315, 0.301, 'SteelGrayDark')
    for k in range(39):
        if k % 7 in (2, 6): continue
        x = 0.665 - (k + 1) * 1.33 / 40
        p.bloco(x - 0.01, 0.728, 0.12, x + 0.01, 0.748, 0.225, 'ClothBlack')
    p.bloco(-0.3, 0.8, 0.04, 0.3, 0.82, 0.13, e)
    with p.frame(0, 0.82, 0.075, 0, -14):
        for s in (-1, 1):
            p.bloco(s * 0.115 - 0.11, 0, 0, s * 0.115 + 0.11, 0.3, 0.008, 'Paper')
            for q in range(5): p.bloco(s * 0.115 - 0.085, 0.05 + q * 0.048, 0.008, s * 0.115 + 0.085, 0.056 + q * 0.048, 0.0105, 'StoneDust')
    for k in range(2): p.bloco(-0.07 + k * 0.1, 0.05, 0.06, -0.03 + k * 0.1, 0.065, 0.16, 'Brass')
    for sx in (-1, 1):
        for sz in (0.42, 0.7): p.bloco(sx * 0.3 - 0.022, 0, sz - 0.022, sx * 0.3 + 0.022, 0.42, sz + 0.022, e)
    p.bloco(-0.35, 0.4, 0.39, 0.35, 0.45, 0.73, m, 0.01)
    p.almofada((0, 0.475, 0.56), 0.66, 0.08, 0.31, 'ClothRed')


@mer('com_sinuca', 2.60, 1.49, 0.94, tampos=[(0.84, -1.1, 1.1, -0.55, 0.55)])
def sinuca(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.1, 0), (0.1, 0.06), (0.06, 0.12), (0.085, 0.4), (0.06, 0.52), (0.1, 0.58)], 'WoodDark', 10, (sx * 1.02, 0, sz * 0.5))
    p.bloco(-1.2, 0.56, -0.64, 1.2, 0.78, 0.64, 'WoodDark', 0.02)
    p.bloco(-1.16, 0.78, -0.6, 1.16, 0.84, 0.6, 'PaintGreen')
    for s in (-1, 1):
        p.bloco(-1.3, 0.76, s * 0.67 - 0.075, 1.3, 0.9, s * 0.67 + 0.075, 'TimberRedDark', 0.02)
        p.bloco(s * 1.225 - 0.075, 0.761, -0.6, s * 1.225 + 0.075, 0.899, 0.6, 'TimberRedDark', 0.02)
        p.bloco(-1.05, 0.84, s * 0.57 - 0.03, 1.05, 0.885, s * 0.57 + 0.03, 'ClothGreen')
        p.bloco(s * 1.125 - 0.03, 0.84, -0.48, s * 1.125 + 0.03, 0.885, 0.48, 'ClothGreen')
        for x in (-1.12, 0, 1.12): p.torno([(0.062, 0.86), (0.062, 0.903)], 'ClothBlack', 10, (x, 0, s * 0.58))
        for k in (-0.75, -0.4, 0.4, 0.75): p.torno([(0.012, 0.9), (0.012, 0.903)], 'PlasterCream', 6, (k, 0, s * 0.69))
    cores = ('ClothRed', 'ClothYellow', 'ClothBlue', 'ClothOrange', 'ClothBlack', 'ClothPink', 'ClothGreen', 'TimberRedDark')
    n = 0
    for f in range(4):
        for g in range(f + 1):
            if (f, g) in ((3, 0), (2, 2)): continue
            p.bola((0.45 + f * 0.052, 0.868, (g - f / 2) * 0.06), 0.028, cores[n % 8], 1)
            n += 1
    for x, z, c in ((-0.6, 0.12, 'EyeWhite'), (0.1, -0.35, 'ClothBlue'), (-0.2, 0.32, 'ClothYellow')): p.bola((x, 0.868, z), 0.028, c, 1)
    p.cano([(-0.75, 0.885, 0.2), (-1.0, 0.915, 0.42), (-1.28, 0.915, 0.66)], (0.007, 0.01, 0.016), 'WoodLight', 6)
    p.bloco(0.7, 0.9, 0.65, 0.74, 0.93, 0.69, 'ClothBlue')


@mer('com_jukebox', 1.00, 0.66, 1.52, frente=0.7, luz=(0, 0.95, 0.6))
def jukebox(p, rng, i):
    arco = lambda r, y=0.98: [(math.cos(math.radians(a)) * r, y + math.sin(math.radians(a)) * r * 1.12) for a in range(0, 181, 18)]
    fora = [(0.48, 0.0)] + arco(0.48) + [(-0.48, 0.0)]
    p.prisma(fora, 'z', -0.3, 0.2, 'WoodDark')
    for r0, r1, cor in ((0.33, 0.39, 'Fire'), (0.41, 0.465, 'Neon')):
        a, b = [(r0, 0.45)] + arco(r0) + [(-r0, 0.45)], [(r1, 0.45)] + arco(r1) + [(-r1, 0.45)]
        for k in range(len(a) - 1): p.prisma([a[k], b[k], b[k + 1], a[k + 1]], 'z', 0.2, 0.255 if cor == 'Fire' else 0.245, cor, em='g')
    p.prisma([(0.315, 0.84)] + arco(0.315, 0.95) + [(-0.315, 0.84)], 'z', 0.2, 0.215, 'TorchGlow', em='g')
    for k in range(5): p.torno([(0.1, -0.006), (0.1, 0.006)], 'ClothBlack', 10, (-0.2 + k * 0.1, 0.98, 0.235), 'x')
    p.barra((-0.28, 1.12, 0.235), (0.28, 1.12, 0.235), 0.02, 0.02, 'MetalLight')
    with p.frame(0, 0.72, 0.2, 0, -28):
        p.bloco(-0.31, -0.01, 0, 0.31, 0.12, 0.05, 'MetalLight', 0.008)
        for k in range(6):
            p.bloco(-0.285 + k * 0.097, 0.03, 0.05, -0.2 + k * 0.097, 0.1, 0.055, 'PlasterCream')
            p.bloco(-0.27 + k * 0.097, 0.002, 0.05, -0.215 + k * 0.097, 0.022, 0.062, ('ClothRed', 'EyeWhite')[k % 2])
    p.bloco(-0.33, 0.12, 0.2, 0.33, 0.62, 0.225, 'BrassDark')
    for k in range(9): p.bloco(-0.31 + k * 0.072, 0.14, 0.22, -0.275 + k * 0.072, 0.6, 0.24, 'MetalLight')
    p.prisma([(0, 0.24), (0.11, 0.37), (0, 0.5), (-0.11, 0.37)], 'z', 0.235, 0.265, 'HullRed')
    p.bloco(-0.5, 0, -0.32, 0.5, 0.1, 0.28, 'MetalLight', 0.02)


def cavalete_banca(p, w, d, frente, tras, cor):
    for sx in (-1, 1):
        x = sx * (w / 2 - 0.07)
        p.bloco(x - 0.04, 0, d / 2 - 0.12, x + 0.04, frente, d / 2 - 0.04, 'WoodDark')
        p.bloco(x - 0.04, 0, -d / 2 + 0.04, x + 0.04, tras, -d / 2 + 0.12, 'WoodDark')
        p.barra((x, frente - 0.05, d / 2 - 0.08), (x, tras - 0.05, -d / 2 + 0.08), 0.07, 0.08, 'WoodDark')
    p.prisma([(d / 2 - 0.02, frente - 0.04), (d / 2 - 0.02, frente), (-d / 2 + 0.02, tras), (-d / 2 + 0.02, tras - 0.04)], 'x', -w / 2, w / 2, 'PlankLight')
    p.bloco(-w / 2, 0.1, d / 2 - 0.035, w / 2, frente - 0.02, d / 2, cor)
    for k in range(1, round(w / 0.3)): p.bloco(-w / 2 + k * w / round(w / 0.3) - 0.006, 0.1, d / 2, -w / 2 + k * w / round(w / 0.3) + 0.006, frente - 0.02, d / 2 + 0.004, 'WoodDark')


@mer('com_banca_fruta', 2.40, 1.15, 1.26, frente=0.8, variantes=2)
def bancaFruta(p, rng, i):
    w, d = 2.4, 1.15
    cavalete_banca(p, w, d, 0.62, 0.98, ('PaintGreen', 'TimberRed')[i])
    tipos = ((('ClothOrange', 'JumpOrange'), 0.045), (('LeafLight', 'LeafMid'), 0.05), (('ClothRed', 'HullRed'), 0.042), (('ClothYellow', 'Hazard'), 0.045), (('LeafDark', 'LeafMid'), 0.075), (('ClothBrown', 'BarkLight'), 0.05), (('PlasterPeach', 'ClothOrange'), 0.055), (('ClothPink', 'ClothRed'), 0.04))
    incl = math.degrees(math.atan2(0.36, d - 0.04))
    for c in range(4):
        for l in range(2):
            x = -w / 2 + 0.3 + c * 0.6
            with p.frame(x, 0.8 + (0.18 if l else -0.18), -0.28 if l else 0.28, 0, incl):
                for a in ((-0.28, -0.25, -0.26, 0.26), (0.25, 0.28, -0.26, 0.26)): p.bloco(a[0], 0, a[2], a[1], 0.16, a[3], 'PlankLight')
                for s in (-1, 1): p.bloco(-0.25, 0, s * 0.245 - 0.015, 0.25, 0.14, s * 0.245 + 0.015, 'WoodLight')
                p.bloco(-0.25, 0.0, -0.23, 0.25, 0.09, 0.23, tipos[(c + l * 4 + i * 3) % 8][0][1])
                cores, r = tipos[(c + l * 4 + i * 3) % 8]
                monte(p, rng, -0.24, 0.24, -0.22, 0.22, 0.09, 0.03, r, cores)
        with p.frame(-w / 2 + 0.3 + c * 0.6, 0.56, d / 2 + 0.006):
            p.bloco(-0.12, -0.08, 0, 0.12, 0.04, 0.012, 'PlasterWhite')
            p.texto(('2,50', '1,80', '3,00', '0,90')[c], (0, -0.02, 0.0135), 0.06, 'HullRed')


@mer('com_banca_peixe', 2.44, 1.12, 1.02, frente=0.8)
def bancaPeixe(p, rng, i):
    w, d = 2.4, 1.1
    p.bloco(-w / 2 + 0.01, 0.01, -d / 2 + 0.01, w / 2 - 0.01, 0.72, d / 2 - 0.08, 'LabWhite')
    p.bloco(-w / 2 - 0.02, 0, -d / 2 - 0.02, w / 2 + 0.02, 0.1, d / 2 - 0.05, 'LabTeal')
    p.bloco(-w / 2 - 0.01, 0.42, d / 2 - 0.09, w / 2 + 0.01, 0.52, d / 2 - 0.07, 'ClothBlue')
    p.prisma([(d / 2, 0.7), (d / 2, 0.76), (-d / 2, 0.94), (-d / 2, 0.7)], 'x', -w / 2, w / 2, 'SteelGrayLight')
    p.prisma([(d / 2 - 0.05, 0.76), (d / 2 - 0.05, 0.8), (-d / 2 + 0.05, 0.98), (-d / 2 + 0.05, 0.9)], 'x', -w / 2 + 0.05, w / 2 - 0.05, 'WinterShade')
    sobe = math.degrees(math.atan2(0.18, d - 0.1))
    y = lambda z: 0.8 + (d / 2 - 0.05 - z) * 0.18 / (d - 0.1)
    for k in range(30): semBaixo(p, p.bola((rng.uniform(-1.1, 1.1), y(z := rng.uniform(-0.46, 0.46)) + 0.004, z), rng.uniform(0.03, 0.06), 'PlasterWhite', liso=False))
    for k in range(6):
        x = -0.98 + k * 0.2
        peixe(p, x, y(0.18), 0.18, 0.46, 'SteelGrayLight', 'PlasterWhite', 80 + rng.uniform(-6, 6))
        peixe(p, x + 0.05, y(-0.25), -0.25, 0.42, ('ClothRed', 'PlasterPeach')[k % 2], 'PlasterPeach', 84 + rng.uniform(-6, 6))
    peixe(p, 0.72, y(0.05), 0.05, 0.92, 'SteelGrayDark', 'SteelGrayLight', 12)
    for k in range(9): p.bola((0.42 + (k % 5) * 0.14, y(-0.32) + 0.03, -0.36 + (k // 5) * 0.09), (0.05, 0.028, 0.03), 'ClothOrange')
    for x, t in ((-0.85, 'TAINHA'), (0.0, 'VERMELHO'), (0.75, 'ROBALO')):
        p.bloco(x - 0.2, 0.55, d / 2 - 0.08, x + 0.2, 0.69, d / 2 - 0.055, 'PlasterWhite')
        p.texto(t, (x, 0.62, d / 2 - 0.0535), 0.065, 'ClothNavy', largura=0.36)


@mer('com_banca_tempero', 2.20, 1.07, 1.60, frente=0.8, solido=[(-1.12, 0, -0.55, 1.12, 0.8, 0.55)])
def bancaTempero(p, rng, i):
    w, d = 2.2, 1.05
    cavalete_banca(p, w, d, 0.6, 0.74, 'ClothYellow')
    cores = ('ClothRed', 'ClothOrange', 'ClothYellow', 'ClothBrown', 'LeafDark', 'BarkDark', 'PlasterOchre', 'HullRed')
    for c in range(4):
        for l in range(2):
            x, z = -0.81 + c * 0.54, 0.24 - l * 0.46
            y = 0.62 + l * 0.065
            p.torno([(0.17, y - 0.03), (0.225, y + 0.06), (0.215, y + 0.2), (0.24, y + 0.23), (0.205, y + 0.235)], ('Canvas', 'Rope')[(c + l) % 2], 8, (x, 0, z), tampas=(False, True))
            p.torno([(0.205, y + 0.2), (0.12, y + 0.28), (0.004, y + 0.335)], cores[(c + l * 4) % 8], 8, (x, 0, z), tampas=(False, True))
            p.barra((x + 0.05, y + 0.27, z + 0.02), (x + 0.16, y + 0.37, z + 0.07), 0.02, 0.02, 'WoodLight')
    for sx in (-1, 1): p.bloco(sx * 1.05 - 0.03, 0.7, -0.5, sx * 1.05 + 0.03, 1.6, -0.44, 'WoodDark')
    p.bloco(-1.08, 1.54, -0.5, 1.08, 1.6, -0.44, 'WoodDark')
    for k in range(9):
        x = -0.92 + k * 0.23
        p.cano([(x, 1.54, -0.47), (x, 1.46, -0.47)], 0.006, 'Rope', 4)
        if k % 3 == 1:
            for q in range(4): p.bola((x + (0.03 if q % 2 else -0.03), 1.42 - q * 0.06, -0.47), 0.034, 'PlasterCream')
        elif k % 3: p.aneis([[(x + math.cos(a) * r, y, -0.47 + math.sin(a) * r) for a in (math.tau * q / 6 for q in range(6))] for y, r in ((1.15, 0.075), (1.3, 0.05), (1.46, 0.012))], ('LeafMid', 'LeafDark', 'DryBush')[k % 3], liso=False)
        else:
            for q in range(5): p.aneis([[(x + math.cos(a) * r + 0.025 * (q % 2), y - q * 0.05, -0.47 + math.sin(a) * r) for a in (math.tau * v / 5 for v in range(5))] for y, r in ((1.33, 0.004), (1.4, 0.02), (1.44, 0.012))], 'ClothRed', liso=False)


@mer('com_balcao_acougue', 2.43, 0.87, 1.32, frente=0.8, tampos=[(1.0, -1.1, 1.1, -0.42, -0.1)])
def balcaoAcougue(p, rng, i):
    w = 2.4
    p.bloco(-w / 2, 0, -0.42, w / 2, 0.55, 0.42, 'LabWhite')
    p.bloco(-w / 2 - 0.015, 0, -0.43, w / 2 + 0.015, 0.12, 0.435, 'SteelGrayDark')
    p.bloco(-w / 2 - 0.012, 0.36, 0.4, w / 2 + 0.012, 0.46, 0.434, 'HullRed')
    p.bloco(-w / 2, 0.55, -0.42, w / 2, 1.0, -0.1, 'SteelGrayLight', 0.012)
    p.prisma([(0.4, 0.56), (0.4, 0.6), (-0.1, 0.7), (-0.1, 0.56)], 'x', -w / 2 + 0.02, w / 2 - 0.02, 'PlasterWhite')
    for sx in (-1, 0, 1): p.barra((sx * (w / 2 - 0.02), 0.56, 0.4), (sx * (w / 2 - 0.02), 1.3, 0.12), 0.03, 0.03, 'MetalLight')
    p.barra((-w / 2, 1.3, 0.12), (w / 2, 1.3, 0.12), 0.03, 0.03, 'MetalLight')
    p.prisma([(0.405, 0.56), (0.125, 1.3), (0.117, 1.3), (0.397, 0.56)], 'x', -w / 2 + 0.03, w / 2 - 0.03, 'Glass', em='v')
    for k in range(7):
        x = -1.02 + k * 0.34
        y = 0.645
        if k % 3 == 0:
            for q in range(3): p.bloco(x - 0.12, y - 0.01 + q * 0.035, 0.0 + q * 0.05, x + 0.12, y + 0.02 + q * 0.035, 0.2 + q * 0.04, ('HullRed', 'ClothRed')[q % 2], 0.008)
            p.bloco(x - 0.12, y + 0.095, 0.1, x + 0.12, y + 0.104, 0.125, 'PlasterPeach')
        elif k % 3 == 1:
            for q in range(4): p.cano([(x - 0.12, y + 0.02 + 0.03 * (q % 2), 0.05 + q * 0.055), (x, y + 0.035 + 0.03 * (q % 2), 0.07 + q * 0.055), (x + 0.12, y + 0.02 + 0.03 * (q % 2), 0.05 + q * 0.055)], 0.026, 'TimberRedDark', 6)
        else: p.bola((x, y + 0.07, 0.13), (0.13, 0.085, 0.12), 'TimberRed', 1, treme=0.1)


@mer('com_arara', 1.56, 0.50, 1.59, frente=0.6, variantes=3)
def arara(p, rng, i):
    for s in (-1, 1):
        p.cano([(s * 0.74, 0.03, 0), (s * 0.74, 1.58, 0)], 0.018, 'MetalLight', 8)
        p.cano([(s * 0.74, 0.03, -0.25), (s * 0.74, 0.03, 0.25)], 0.02, 'MetalLight', 8)
    p.cano([(-0.78, 1.58, 0), (0.78, 1.58, 0)], 0.018, 'MetalLight', 8)
    cores = (('ClothRed', 'PlasterSky', 'ClothYellow', 'PlasterPink', 'ClothWhite', 'ClothBlue'), ('ClothNavy', 'ClothKhaki', 'ClothBrown', 'ClothOlive', 'ClothGray', 'ClothBlack'), ('PlasterMint', 'ClothOrange', 'ClothPink', 'PlasterCream', 'LabTeal', 'ClothYellow'))[i]
    for k in range(12):
        if (k * 5 + i) % 11 == 7: continue
        x, cor = -0.64 + k * 0.116, cores[(k * 5 + i) % 6]
        fim, meia = 0.78 - 0.12 * ((k * 3) % 4), 0.21
        with p.frame(x, 0, 0, rng.uniform(-9, 9)):
            p.cano([(0, 1.6, 0), (0, 1.5, 0)], 0.006, 'MetalDark', 4)
            p.aneis([[(sx * e, y, sz * m) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, e, m in ((fim, 0.034, meia * 1.05), (1.1, 0.026, meia * 0.92), (1.4, 0.03, meia), (1.5, 0.012, 0.05))], cor)


@mer('com_manequim', 0.55, 0.38, 1.78, variantes=3)
def manequim(p, rng, i):
    p.torno([(0.17, 0), (0.17, 0.025), (0.02, 0.04), (0.02, 0.85)], 'MetalLight', 12)
    pele, roupa = 'PlasterPeach', ('ClothRed', 'PlasterSky', 'ClothYellow')[i]
    oval = lambda y, a, b, n=10: [(math.cos(math.tau * k / n) * a, y, math.sin(math.tau * k / n) * b) for k in range(n)]
    p.aneis([oval(*q) for q in ((0.85, 0.15, 0.11), (0.98, 0.18, 0.125), (1.14, 0.125, 0.09), (1.33, 0.165, 0.115), (1.45, 0.17, 0.09), (1.49, 0.06, 0.055), (1.56, 0.045, 0.045))], pele, liso=True)
    p.aneis([oval(*q) for q in ((1.56, 0.05, 0.055), (1.63, 0.085, 0.1), (1.7, 0.09, 0.105), (1.76, 0.05, 0.06))], pele, liso=True)
    p.aneis([oval(*q) for q in ((0.62 if i != 1 else 0.86, 0.27 if i != 1 else 0.19, 0.2 if i != 1 else 0.135), (0.98, 0.19, 0.135), (1.14, 0.135, 0.1), (1.33, 0.175, 0.125), (1.44, 0.165, 0.095))], roupa, liso=True)
    p.torno([(0.137, -0.018), (0.142, 0), (0.137, 0.018)], 'PlasterCream', 10, (0, 1.14, 0))
    for s in (-1, 1): p.cano([(s * 0.17, 1.42, 0), (s * 0.25, 1.18, 0.03), (s * 0.21, 0.98, 0.11)], (0.045, 0.034, 0.026), pele, 8, 0.05)
    p.torno([(0.17, 1.73), (0.165, 1.742), (0.09, 1.745), (0.08, 1.78)], 'Hay', 12)


def bens(p, rng, x0, x1, y, z, fundo, tipo):
    x = x0 + 0.05
    cores = ('HullRed', 'ClothYellow', 'ClothBlue', 'PaintGreen', 'ClothOrange', 'LabTeal')
    while x < x1 - 0.05:
        cor = cores[int((x - x0) * 2.6 + tipo) % 6]
        if rng.random() < 0.1:
            x += 0.12
            continue
        if tipo % 4 == 0:
            lata_(p, x, y, z + fundo / 2 - 0.06, cor)
            if rng.random() < 0.6: lata_(p, x, y + 0.112, z + fundo / 2 - 0.07, cor)
            x += 0.095
        elif tipo % 4 == 1:
            h = 0.2 + 0.05 * (int(x * 9) % 2)
            p.bloco(x - 0.045, y, z - 0.08, x + 0.065, y + h, z + fundo / 2 - 0.03, cor)
            if int(x * 8) % 2: p.bloco(x - 0.03, y + h * 0.45, z + fundo / 2 - 0.031, x + 0.05, y + h * 0.8, z + fundo / 2 - 0.02, 'PlasterCream')
            x += 0.125
        elif tipo % 4 == 2:
            garrafa(p, x, y, z + fundo / 2 - 0.07, ('LeafDark', 'BarkDark', 'WaterShallow', 'ClothOrange')[int(x * 4) % 4], 1.0)
            x += 0.09
        else:
            p.bloco(x - 0.03, y, z - 0.09, x + 0.11, y + 0.13, z + 0.15, ('PlasterCream', 'PlasterWhite', 'ClothKhaki')[int(x * 5) % 3], 0.02)
            x += 0.175


@mer('com_gondola', 1.80, 0.44, 1.93, frente=0.7, variantes=2)
def gondola(p, rng, i):
    w, d = 1.8, 0.44
    p.bloco(-w / 2 + 0.006, 0.006, -d / 2 + 0.006, w / 2 - 0.006, 1.924, -d / 2 + 0.03, ('PlasterMint', 'PlasterCream')[i])
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 1.93, d / 2, 'WoodLight', 0.008)
    for k in range(5):
        y = 0.12 + k * 0.4
        p.bloco(-w / 2 + 0.04, y - 0.03, -d / 2 + 0.03, w / 2 - 0.04, y, d / 2 - 0.01, 'WoodLight')
        p.bloco(-w / 2 + 0.04, y - 0.045, d / 2 - 0.012, w / 2 - 0.04, y + 0.008, d / 2, 'PlasterCream')
        if k < 4: bens(p, rng, -w / 2 + 0.05, w / 2 - 0.05, y, 0, d - 0.04, k * 3 + i)
    p.bloco(-w / 2, 0, d / 2 - 0.05, w / 2, 0.09, d / 2 - 0.02, 'WoodDark')


@mer('com_vitrine', 1.82, 0.59, 1.04, frente=0.8, tampos=[(1.04, -0.85, 0.85, -0.27, 0.27)], variantes=3)
def vitrineBalcao(p, rng, i):
    w, d = 1.8, 0.58
    p.bloco(-w / 2, 0.08, -d / 2, w / 2, 0.42, d / 2, 'WoodLight', 0.01)
    p.bloco(-w / 2 - 0.01, 0, -d / 2, w / 2 + 0.01, 0.08, d / 2 + 0.01, 'WoodDark')
    p.bloco(-w / 2, 1.0, -d / 2, w / 2, 1.04, d / 2, 'WoodDark', 0.01)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.015) - 0.015, 0.42, sz * (d / 2 - 0.015) - 0.015, sx * (w / 2 - 0.015) + 0.015, 1.0, sz * (d / 2 - 0.015) + 0.015, 'Brass')
    p.bloco(-w / 2 + 0.03, 0.42, d / 2 - 0.018, w / 2 - 0.03, 1.0, d / 2 - 0.01, 'Glass', em='v')
    p.bloco(-w / 2 + 0.03, 0.42, -d / 2 + 0.01, w / 2 - 0.03, 1.0, -d / 2 + 0.03, 'WoodLight')
    p.bloco(-w / 2 + 0.03, 0.7, -d / 2 + 0.03, w / 2 - 0.03, 0.715, d / 2 - 0.08, 'PlasterCream')
    for k in range(8):
        x = -0.77 + k * 0.22
        for y in (0.42, 0.715):
            if i == 0: p.torno([(0.04, y), (0.04, y + 0.06), (0.015, y + 0.065)], ('ClothRed', 'ClothBlue', 'ClothYellow', 'PaintGreen')[(k + int(y * 9)) % 4], 8, (x, 0, 0.12))
            elif i == 1: p.torno([(0.075, y), (0.085, y + 0.03), (0.05, y + 0.075), (0.004, y + 0.085)], ('PlasterOchre', 'ClothBrown', 'Hay')[(k + int(y * 9)) % 3], 8, (x, 0, 0.1))
            else:
                p.torno([(0.018, y), (0.018, y + 0.05), (0.034, y + 0.055), (0.028, y + 0.12), (0.004, y + 0.135)], 'PlasterWhite', 8, (x, 0, 0.14))
                p.bloco(x - 0.045, y, -0.12, x + 0.045, y + 0.1, -0.02, ('ClothOrange', 'ClothNavy')[k % 2])


@mer('com_registradora', 0.44, 0.42, 0.48, onde='tampo')
def registradora(p, rng, i):
    p.bloco(-0.22, 0, -0.2, 0.22, 0.12, 0.2, 'BrassDark', 0.01)
    p.bloco(-0.19, 0.025, 0.2, 0.19, 0.1, 0.212, 'Brass', 0.006)
    p.prisma([(0.2, 0.12), (0.17, 0.17), (-0.03, 0.34), (-0.18, 0.36), (-0.2, 0.12)], 'x', -0.2, 0.2, 'BrassDark')
    for l in range(4):
        for c in range(6):
            with p.frame(-0.135 + c * 0.054, 0.185 + l * 0.037, 0.153 - l * 0.044, 0, -50): p.torno([(0.013, 0), (0.013, 0.03)], ('PlasterCream', 'HullRed')[c == 5], 6)
    p.bloco(-0.16, 0.36, -0.17, 0.16, 0.48, -0.06, 'BrassDark', 0.01)
    p.bloco(-0.13, 0.385, -0.062, 0.13, 0.455, -0.055, 'PlasterCream')
    p.texto('12,50', (0, 0.42, -0.0535), 0.05, 'ClothBlack')


def tv(p, x, y, z, w=0.6, h=0.46, d=0.42, cor='WoodDark', tela='TrinitDark', acesa=False, giro=0):
    with p.frame(x, y, z, giro):
        p.bloco(-w / 2, 0.04, -d / 2, w / 2, h, d / 2 - 0.02, cor, 0.015)
        p.bloco(-w / 2 + 0.02, 0.06, d / 2 - 0.022, w / 2 - 0.02, h - 0.02, d / 2, 'KhakiLight', 0.006)
        tw = w * 0.66
        p.aneis([[(-w / 2 + 0.045 + tw / 2 + sx * tw / 2 * f, h / 2 + 0.02 + sy * (h - 0.13) / 2 * f, d / 2 + q) for sx, sy in ((-1, -0.85), (-0.85, -1), (0.85, -1), (1, -0.85), (1, 0.85), (0.85, 1), (-0.85, 1), (-1, 0.85))] for f, q in ((1.0, 0.0), (0.93, 0.012), (0.5, 0.02))], 'CoreBlue' if acesa else tela, liso=True, em='g' if acesa else 'k')
        for k in range(2): p.torno([(0.024, d / 2), (0.02, d / 2 + 0.025)], 'MetalDark', 8, (w / 2 - 0.075, h - 0.1 - k * 0.075, 0), 'z')
        for k in range(4): p.bloco(w / 2 - 0.115, 0.1 + k * 0.025, d / 2, w / 2 - 0.035, 0.11 + k * 0.025, d / 2 + 0.004, 'MetalDark')
        for sx in (-1, 1): p.torno([(0.015, 0), (0.02, 0.045)], 'MetalDark', 6, (sx * w * 0.38, 0, 0))


def radio(p, x, y, z, cor='WoodLight', s=1.0, giro=0):
    with p.frame(x, y, z, giro, 0, 0, s):
        p.bloco(-0.19, 0, -0.08, 0.19, 0.22, 0.08, cor, 0.015)
        p.bloco(-0.17, 0.03, 0.08, 0.03, 0.19, 0.084, 'Canvas')
        for k in range(5): p.bloco(-0.165 + k * 0.045, 0.03, 0.084, -0.157 + k * 0.045, 0.19, 0.09, cor)
        p.bloco(0.05, 0.12, 0.08, 0.17, 0.19, 0.086, 'PlasterCream')
        p.bloco(0.1, 0.12, 0.086, 0.104, 0.19, 0.089, 'HullRed')
        for k in range(2): p.torno([(0.022, 0.08), (0.018, 0.105)], 'PlasterCream', 8, (0.08 + k * 0.06, 0.07, 0), 'z')


@mer('com_tv', 0.60, 0.45, 0.80, onde='tampo', variantes=2)
def televisao(p, rng, i):
    tv(p, 0, 0, 0, cor=('WoodDark', 'HullRed')[i])
    for s in (-1, 1): p.cano([(0, 0.46, -0.05), (s * 0.18, 0.79, -0.05)], 0.004, 'MetalLight', 4)


@mer('com_radio', 0.38, 0.19, 0.22, onde='tampo', variantes=3)
def radinho(p, rng, i): radio(p, 0, 0, 0, ('WoodLight', 'HullRed', 'PlasterMint')[i])


@mer('com_estante_tv', 1.90, 0.53, 2.08, frente=0.7, variantes=2)
def estanteTv(p, rng, i):
    w, d = 1.9, 0.52
    for s in (-1, 0, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 2.08, d / 2, 'WoodLight', 0.008)
    p.bloco(-w / 2 + 0.006, 0.02, -d / 2 + 0.006, w / 2 - 0.006, 2.03, -d / 2 + 0.02, 'PlasterCream')
    for y in (0.1, 0.72, 1.34, 2.04): p.bloco(-w / 2 + 0.01, y - 0.035, -d / 2 + 0.02, w / 2 - 0.01, y, d / 2 - 0.01, 'WoodLight')
    for l, y in enumerate((0.1, 0.72, 1.34)):
        for c in (-1, 1):
            x = c * 0.47
            if (l * 2 + (c > 0) + i) % 5 != 3: tv(p, x, y, 0.02, 0.64 if l == 0 else 0.56, 0.5 if l == 0 else 0.44, 0.4, ('WoodDark', 'PlasterCream', 'HullRed', 'BarkDark')[(l + (c > 0) * 2 + i) % 4], giro=rng.uniform(-5, 5))
            else:
                for q in range(2): radio(p, x - 0.21 + q * 0.42, y, 0.06, ('PlasterMint', 'WoodDark')[q], giro=rng.uniform(-8, 8))


@mer('com_bancada_radio', 1.86, 0.74, 1.60, frente=0.7, tampos=[(0.86, 0.3, 0.9, -0.1, 0.36)])
def bancadaRadio(p, rng, i):
    w, d = 1.86, 0.74
    pes(p, w, d, 0.8, 'WoodDark', 0.08)
    p.bloco(-w / 2, 0.8, -d / 2, w / 2, 0.86, d / 2, 'PlankLight', 0.01)
    p.bloco(-w / 2 + 0.05, 0.22, -d / 2 + 0.05, w / 2 - 0.05, 0.25, d / 2 - 0.1, 'PlankLight')
    p.bloco(-w / 2, 0.86, -d / 2, w / 2, 1.6, -d / 2 + 0.03, 'WoodLight')
    with p.frame(-0.45, 0.86, -0.02, 14):
        p.bloco(-0.3, 0, -0.16, 0.3, 0.04, 0.16, 'MetalLight')
        p.bloco(-0.3, 0.04, 0.12, 0.3, 0.44, 0.15, 'WoodDark')
        p.aneis([[(math.cos(a) * r, 0.24 + math.sin(a) * r * 0.75, z) for a in (math.tau * k / 10 for k in range(10))] for z, r in ((0.12, 0.2), (0.04, 0.17), (-0.08, 0.05), (-0.17, 0.04))], 'SteelGrayDark', liso=True)
        for k in range(5): p.torno([(0.018, 0.04), (0.018, 0.11), (0.006, 0.13)], ('Brass', 'WaterShallow')[k % 2], 8, (-0.24 + k * 0.1, 0, -0.1))
        p.cano([(-0.1, 0.26, -0.16), (0.1, 0.3, -0.24), (0.24, 0.12, -0.12)], 0.008, 'HullRed', 5, 0.08)
    for k in range(6):
        x = -0.75 + k * 0.17
        p.torno([(0.008, 1.5), (0.008, 1.52)], 'MetalDark', 6, (x, 0, -d / 2 + 0.035))
        p.bloco(x - 0.012, 1.36, -d / 2 + 0.03, x + 0.012, 1.5, -d / 2 + 0.05, ('HullRed', 'ClothYellow', 'ClothBlue')[k % 3])
        p.bloco(x - 0.005, 1.2, -d / 2 + 0.034, x + 0.005, 1.36, -d / 2 + 0.044, 'MetalLight')
    p.bloco(0.3, 1.2, -d / 2 + 0.03, w / 2 - 0.02, 1.23, -d / 2 + 0.2, 'WoodDark')
    for k in range(5): p.bloco(0.32 + k * 0.115, 1.23, -d / 2 + 0.04, 0.42 + k * 0.115, 1.33 + 0.03 * (k % 2), -d / 2 + 0.17, ('PlasterMint', 'ClothOrange', 'PlasterCream')[k % 3])
    p.torno([(0.05, 0.86), (0.05, 0.875), (0.012, 0.88), (0.02, 1.0)], 'MetalDark', 8, (0.18, 0, 0.12))
    p.barra((0.18, 0.99, 0.1), (0.2, 1.06, 0.2), 0.02, 0.02, 'HullRed')
    radio(p, -0.5, 0.25, 0, 'BarkDark')
    tv(p, 0.35, 0.25, 0, 0.56, 0.42, 0.4, 'PlasterCream')


@mer('com_espreguicadeira', 0.66, 1.86, 0.94, variantes=3)
def espreguicadeira(p, rng, i):
    cor = ('ClothBlue', 'ClothYellow', 'PlasterPink')[i]
    for s in (-1, 1):
        p.barra((s * 0.31, 0.3, -0.45), (s * 0.31, 0.3, 0.92), 0.04, 0.05, 'WoodLight')
        p.barra((s * 0.31, 0.3, -0.45), (s * 0.31, 0.88, -0.92), 0.04, 0.05, 'WoodLight')
        for z in (-0.35, 0.8): p.bloco(s * 0.31 - 0.02, 0, z - 0.025, s * 0.31 + 0.02, 0.28, z + 0.025, 'WoodLight')
    for z in (-0.35, 0.8): p.bloco(-0.3, 0.14, z - 0.015, 0.3, 0.18, z + 0.015, 'WoodLight')
    n = 11
    for k in range(n):
        a, b = 0.9 - 1.33 * k / n, 0.9 - 1.33 * (k + 1) / n
        p.bloco(-0.29, 0.325, b, 0.29, 0.365, a, cor if k % 2 else 'PlasterWhite')
    for k in range(6):
        t0, t1 = k / 6, (k + 1) / 6
        q = lambda t, e: (-0.44 - 0.47 * t + e * 0.026, 0.325 + 0.575 * t + e * 0.02)
        p.prisma([q(t0, 0), q(t1, 0), q(t1, 1.6), q(t0, 1.6)], 'x', -0.29, 0.29, cor if k % 2 == 0 else 'PlasterWhite')


def gomos(p, y, r, h, n, cores, abas=0.14):
    for k in range(n):
        a, b = math.tau * k / n, math.tau * (k + 1) / n
        q = lambda t, f, v: (math.cos(t) * r * f, y + v, math.sin(t) * r * f)
        meio = (a + b) / 2
        c = cores[k % len(cores)]
        for lado in (0, 1):
            e = -0.02 * lado
            f0, f1, f2 = (q(a, 0.02, h + e), q(a, 0.55, h * 0.58 + e), q(a, 1.0, e)), (q(b, 0.02, h + e), q(b, 0.55, h * 0.58 + e), q(b, 1.0, e)), None
            for u, v in ((0, 1), (1, 2)):
                pts = [f0[u], f0[v], f1[v], f1[u]]
                p.face(pts[::-1] if lado == 0 else pts, c)
            s = [q(a, 1.0, e), q(a, 1.0, -abas * 0.6), q(meio, 0.985, -abas), q(b, 1.0, -abas * 0.6), q(b, 1.0, e)]
            p.face(s[::-1] if lado == 0 else s, c)


@mer('com_guarda_sol', 2.60, 2.60, 2.55, solido=[(-0.24, 0, -0.24, 0.24, 0.3, 0.24), (-0.05, 0.3, -0.05, 0.05, 2.3, 0.05)], variantes=3)
def guardaSol(p, rng, i):
    p.torno([(0.24, 0), (0.24, 0.1), (0.07, 0.16), (0.05, 0.3)], 'Concrete', 12)
    p.torno([(0.026, 0.1), (0.026, 2.5), (0.004, 2.55)], 'WoodLight', 8)
    gomos(p, 2.12, 1.3, 0.36, 8, (('ClothRed', 'PlasterWhite'), ('ClothBlue', 'PlasterWhite'), ('ClothYellow', 'PlasterWhite'))[i])
    for k in range(4):
        a = math.tau * k / 4
        p.barra((0.02 * math.cos(a), 1.8, 0.02 * math.sin(a)), (0.7 * math.cos(a), 2.27, 0.7 * math.sin(a)), 0.014, 0.014, 'WoodLight')


@mer('com_mesa_bar', 0.72, 0.72, 0.74, tampos=[(0.74, -0.34, 0.34, -0.34, 0.34)], variantes=2)
def mesaBar(p, rng, i):
    cor = ('ClothYellow', 'HullRed')[i]
    for s in (-1, 1):
        for q in (-1, 1): p.barra((s * 0.31, 0.012, q * 0.3), (s * 0.31, 0.7, -q * 0.27), 0.028, 0.028, 'MetalLight')
        p.barra((-0.31, 0.25, s * 0.195), (0.31, 0.25, s * 0.195), 0.02, 0.02, 'MetalLight')
    p.bloco(-0.36, 0.7, -0.36, 0.36, 0.735, 0.36, cor, 0.012)
    p.bloco(-0.2, 0.73, -0.2, 0.2, 0.741, 0.2, 'PlasterWhite')
    p.bloco(-0.17, 0.735, -0.05, 0.17, 0.747, 0.05, cor)


@mer('com_cadeira_bar', 0.43, 0.48, 0.83, familia='assento', variantes=2)
def cadeiraBar(p, rng, i):
    cor = ('ClothYellow', 'HullRed')[i]
    for s in (-1, 1):
        p.barra((s * 0.2, 0.012, 0.22), (s * 0.2, 0.82, -0.23), 0.026, 0.026, 'MetalLight')
        p.barra((s * 0.175, 0.012, -0.22), (s * 0.175, 0.44, 0.17), 0.026, 0.026, 'MetalLight')
    for k in range(4): p.bloco(-0.2, 0.44, -0.16 + k * 0.095, 0.2, 0.462, -0.08 + k * 0.095, cor)
    for k in range(2):
        with p.frame(0, 0.62 + k * 0.12, -0.13 - k * 0.066, 0, -29): p.bloco(-0.21, 0, 0, 0.21, 0.085, 0.02, cor)


@mer('com_garrafeira', 2.00, 0.41, 2.20, frente=0.6, variantes=2)
def garrafeira(p, rng, i):
    p.bloco(-1.0, 0, -0.19, 1.0, 0.92, 0.17, 'WoodDark', 0.01)
    for k in range(4):
        p.bloco(-0.97 + k * 0.49, 0.08, 0.17, -0.5 + k * 0.49, 0.84, 0.186, 'WoodLight', 0.008)
        p.torno([(0.014, 0.186), (0.014, 0.205)], 'Brass', 6, (-0.55 + k * 0.49, 0.48, 0), 'z')
    p.bloco(-1.0, 0.92, -0.19, 1.0, 0.96, 0.19, 'Marble')
    p.bloco(-0.994, 0.96, -0.184, 0.994, 2.14, -0.165, 'WoodLight')
    p.bloco(-0.9, 1.0, -0.166, 0.9, 2.06, -0.16, 'PlasterSky')
    for s in (-1, 1): p.bloco(s * 0.98 - 0.02, 0.96, -0.19, s * 0.98 + 0.02, 2.14, 0.12, 'WoodDark')
    p.bloco(-1.0, 2.14, -0.2, 1.0, 2.2, 0.15, 'WoodDark')
    cores = ('LeafDark', 'BarkDark', 'ClothOrange', 'WaterShallow', 'HullRed', 'BrassDark', 'PlasterCream')
    for l, y in enumerate((0.96, 1.36, 1.74)):
        if l: p.bloco(-0.96, y - 0.025, -0.16, 0.96, y, 0.1, 'WoodDark')
        x = -0.88
        while x < 0.9:
            if rng.random() > 0.14: garrafa(p, x, y, -0.02 + rng.uniform(-0.03, 0.04), cores[int(rng.random() * 7)], rng.uniform(0.92, 1.2), rng.choice(('PlasterCream', 'PlasterWhite', 'ClothYellow', None)))
            x += 0.12


@mer('com_carrinho_mala', 1.14, 0.64, 1.79, variantes=2)
def carrinhoMala(p, rng, i):
    p.bloco(-0.55, 0.16, -0.3, 0.55, 0.21, 0.3, 'ClothRed', 0.012)
    p.bloco(-0.57, 0.15, -0.32, 0.57, 0.19, 0.32, 'Brass', 0.01)
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.07, -0.02), (0.07, 0.02)], 'Rubber', 12, (sx * 0.45, 0.07, sz * 0.24), 'x')
        p.cano([(sx * 0.53, 0.19, -0.28), (sx * 0.53, 1.3, -0.28), (sx * 0.4, 1.68, -0.12), (0, 1.8, 0), (-sx * 0.4, 1.68, 0.12), (-sx * 0.53, 1.3, 0.28), (-sx * 0.53, 0.19, 0.28)], 0.018, 'Brass', 8, 0.2)
    for x, y, z, w, h, d, cor in ((-0.18, 0.21, 0, 0.62, 0.26, 0.42, 'ClothBrown'), (-0.22, 0.47, 0.02, 0.5, 0.2, 0.36, 'ClothBlue'), (0.33, 0.21, 0, 0.22, 0.52, 0.4, 'BarkDark')):
        p.bloco(x - w / 2, y, z - d / 2, x + w / 2, y + h, z + d / 2, cor, 0.025)
        for s in (-1, 1): p.bloco(x + s * w * 0.28 - 0.02, y - 0.001, z - d / 2 - 0.004, x + s * w * 0.28 + 0.02, y + h + 0.004, z + d / 2 + 0.004, 'Leather')


@mer('com_sineta', 0.12, 0.12, 0.09, onde='tampo')
def sineta(p, rng, i):
    p.torno([(0.058, 0), (0.058, 0.014), (0.05, 0.016)], 'WoodDark', 12)
    p.torno([(0.05, 0.022), (0.046, 0.045), (0.026, 0.066), (0.004, 0.072)], 'Brass', 12)
    p.torno([(0.006, 0.07), (0.009, 0.082), (0.004, 0.09)], 'Brass', 6)


@mer('com_tecidos', 1.60, 0.48, 2.01, frente=0.7, variantes=2)
def tecidos(p, rng, i):
    w, d = 1.6, 0.48
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 2.0, d / 2 - 0.04, 'WoodDark')
    p.bloco(-w / 2 + 0.006, 0.006, -d / 2 + 0.006, w / 2 - 0.006, 1.99, -d / 2 + 0.02, 'WoodLight')
    cores = ('ClothRed', 'PlasterSky', 'ClothYellow', 'PlasterMint', 'ClothPink', 'ClothNavy', 'ClothOrange', 'PlasterCream', 'LabTeal', 'ClothGreen')
    for l in range(5):
        y = 0.08 + l * 0.38
        p.bloco(-w / 2 + 0.04, y - 0.035, -d / 2 + 0.02, w / 2 - 0.04, y, d / 2 - 0.05, 'WoodDark')
        n = 9
        for k in range(n):
            if rng.random() < 0.08: continue
            x, cor = -0.7 + k * 0.175, cores[(k * 3 + l * 4 + i) % 10]
            p.torno([(0.078, -0.17), (0.078, 0.22)], cor, 7, (x, y + 0.08, 0), 'z', tampas=(False, True))
            p.torno([(0.024, 0.2), (0.024, 0.235)], 'PlasterCream', 5, (x, y + 0.08, 0), 'z', tampas=(False, True))
            if k % 2 and l < 4 and rng.random() < 0.8: p.torno([(0.068, -0.18), (0.068, 0.17)], cores[(k + l * 5) % 10], 7, (x - 0.087, y + 0.205, 0), 'z', tampas=(False, True))
    p.bloco(-w / 2, 1.96, -d / 2, w / 2, 2.01, d / 2 - 0.03, 'WoodDark')


@mer('com_costura', 1.00, 0.54, 1.07, frente=0.7)
def costura(p, rng, i):
    for s in (-1, 1):
        for z in (-0.2, 0.2): p.barra((s * 0.42, 0, z), (s * 0.36, 0.7, z * 0.5), 0.03, 0.03, 'MetalDark')
        p.barra((s * 0.39, 0.35, -0.15), (s * 0.39, 0.35, 0.15), 0.025, 0.025, 'MetalDark')
    p.torno([(0.17, -0.012), (0.17, 0.012)], 'MetalDark', 14, (0.3, 0.38, 0), 'x')
    p.bloco(-0.22, 0.1, -0.12, 0.2, 0.125, 0.14, 'MetalDark')
    p.bloco(-0.5, 0.7, -0.26, 0.5, 0.75, 0.26, 'WoodLight', 0.01)
    p.bloco(-0.24, 0.75, -0.09, 0.26, 0.785, 0.09, 'ClothBlack', 0.01)
    p.bloco(0.13, 0.785, -0.055, 0.25, 0.97, 0.055, 'ClothBlack', 0.015)
    p.bloco(-0.22, 0.94, -0.05, 0.25, 1.03, 0.05, 'ClothBlack', 0.02)
    p.bloco(-0.22, 0.83, -0.04, -0.13, 0.95, 0.04, 'ClothBlack', 0.012)
    p.torno([(0.065, 0.25), (0.065, 0.275)], 'MetalLight', 12, (0, 0.96, 0), 'x')
    p.torno([(0.02, 1.03), (0.02, 1.06)], 'ClothRed', 8, (0.1, 0, 0))
    p.folha([[(x, y, z) for x in (-0.46, -0.3, -0.12)] for y, z in ((0.754, -0.2), (0.8, 0.02), (0.76, 0.2), (0.7, 0.275), (0.5, 0.28))], 'PlasterSky')


@mer('com_boia', 0.77, 0.14, 0.77, onde='parede', solido=None)
def boia(p, rng, i):
    c = 0.4
    for k in range(4):
        for cor, a0, n in (('EyeWhite', 0, 4), ('HullRed', 58, 2)):
            graus = [k * 90 + a0 + q * (58 / 4 if n == 4 else 32 / 2) for q in range(n + 1)]
            p.aneis([[(math.cos(math.radians(g)) * (0.31 + math.cos(t) * 0.075), c + math.sin(math.radians(g)) * (0.31 + math.cos(t) * 0.075), 0.072 + math.sin(t) * 0.07) for t in (math.tau * w / 8 for w in range(8))] for g in graus], cor, liso=True)


@mer('com_peixe_parede', 1.24, 0.21, 0.58, onde='parede', solido=None)
def peixeParede(p, rng, i):
    p.prisma([(-0.6, 0.12), (-0.5, 0.02), (0.5, 0.02), (0.6, 0.12), (0.6, 0.48), (0.5, 0.58), (-0.5, 0.58), (-0.6, 0.48)], 'z', 0, 0.04, 'WoodDark')
    p.aneis([[(u, 0.32 + math.sin(t) * a, 0.13 + math.cos(t) * a * 0.5) for t in (math.tau * k / 8 for k in range(8))] for u, a in ((-0.38, 0.02), (-0.28, 0.05), (-0.05, 0.13), (0.2, 0.14), (0.36, 0.08), (0.42, 0.03), (0.64, 0.006))], 'ClothNavy', liso=True)
    p.prisma([(-0.34, 0.32), (-0.58, 0.55), (-0.48, 0.32), (-0.58, 0.09)], 'z', 0.12, 0.14, 'ClothNavy')
    p.prisma([(-0.1, 0.42), (0.1, 0.6), (0.26, 0.6), (0.28, 0.43)], 'z', 0.12, 0.14, 'ClothBlue')
    p.bola((0.33, 0.35, 0.185), 0.02, 'EyeWhite')


@mer('com_ar', 0.64, 0.43, 0.44, onde='parede', solido=None)
def arCondicionado(p, rng, i):
    p.bloco(-0.32, 0.03, 0, 0.32, 0.42, 0.4, 'KhakiLight', 0.015)
    p.bloco(-0.28, 0.07, 0.4, 0.28, 0.38, 0.406, 'SteelGrayDark')
    for k in range(8): p.bloco(-0.28, 0.085 + k * 0.037, 0.405, 0.28, 0.1 + k * 0.037, 0.425, 'KhakiLight')
    for s in (-1, 1): p.barra((s * 0.25, 0.03, 0.36), (s * 0.25, 0.0, 0.0), 0.03, 0.03, 'MetalDark')


@mer('com_antena', 1.04, 1.44, 3.02, solido=[(-0.05, 0, -0.05, 0.05, 3.0, 0.05)])
def antenaTv(p, rng, i):
    p.torno([(0.09, 0), (0.09, 0.03), (0.022, 0.05), (0.022, 3.02)], 'MetalLight', 8)
    p.barra((0, 2.85, -0.72), (0, 2.85, 0.72), 0.03, 0.03, 'MetalLight')
    for k in range(7): p.barra((-0.52 + k * 0.045, 2.88, -0.68 + k * 0.22), (0.52 - k * 0.045, 2.88, -0.68 + k * 0.22), 0.016, 0.016, 'MetalLight')
    for k in range(3):
        a = math.tau * k / 3 + 0.5
        p.cano([(0, 2.0, 0), (math.cos(a) * 0.42, 0.01, math.sin(a) * 0.42)], 0.006, 'MetalDark', 4)


@mer('com_caixa_dagua', 1.67, 1.68, 1.74, variantes=2)
def caixaDagua(p, rng, i):
    for x in (-0.5, 0.5): p.bloco(x - 0.11, 0, -0.75, x + 0.11, 0.35, 0.75, 'Concrete')
    p.torno([(0.64, 0.35), (0.7, 0.6), (0.79, 1.42), (0.79, 1.48)], ('ClothBlue', 'Concrete')[i], 18)
    p.torno([(0.84, 1.46), (0.84, 1.53), (0.5, 1.63), (0.3, 1.66), (0.3, 1.72), (0.004, 1.74)], ('ClothBlue', 'ConcreteDark')[i], 18)
    p.cano([(0.66, 0.46, 0), (0.81, 0.46, 0), (0.81, 0.02, 0)], 0.028, 'EyeWhite', 8, 0.06)


@mer('com_freezer', 1.42, 0.75, 0.92, tampos=[(0.93, -0.65, 0.65, -0.3, 0.3)], frente=0.7, variantes=2)
def freezer(p, rng, i):
    p.bloco(-0.7, 0.06, -0.35, 0.7, 0.84, 0.34, 'EyeWhite', 0.02)
    p.bloco(-0.68, 0, -0.32, 0.68, 0.07, 0.3, 'SteelGrayDark')
    p.bloco(-0.71, 0.84, -0.36, 0.71, 0.92, 0.36, ('HullRed', 'ClothBlue')[i], 0.015)
    p.bloco(-0.7, 0.32, 0.34, 0.7, 0.56, 0.346, ('HullRed', 'ClothBlue')[i])
    p.texto(('GELADA', 'SORVETE')[i], (0, 0.44, 0.3475), 0.15, 'EyeWhite')
    for s in (-1, 1): p.bloco(s * 0.35 - 0.08, 0.85, 0.36, s * 0.35 + 0.08, 0.88, 0.385, 'MetalLight')


@mer('com_engradado', 0.46, 0.34, 0.34, variantes=3)
def engradado(p, rng, i):
    cor = ('HullRed', 'ClothYellow', 'ClothBlue')[i]
    p.bloco(-0.23, 0, -0.17, 0.23, 0.03, 0.17, cor)
    for y in (0.03, 0.17):
        for s in (-1, 1):
            p.bloco(-0.23, y, s * 0.16 - 0.01, 0.23, y + 0.08, s * 0.16 + 0.01, cor)
            p.bloco(s * 0.22 - 0.01, y, -0.15, s * 0.22 + 0.01, y + 0.08, 0.15, cor)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * 0.215 - 0.015, 0.03, sz * 0.155 - 0.015, sx * 0.215 + 0.015, 0.25, sz * 0.155 + 0.015, cor)
    for c in range(4):
        for l in range(3):
            if (c * 3 + l * 5 + i) % 7 != 2: garrafa(p, -0.165 + c * 0.11, 0.03, -0.1 + l * 0.1, ('BarkDark', 'LeafDark', 'BarkDark')[i], 1.12, None)


@mer('com_balanca', 0.32, 0.32, 0.60, onde='tampo')
def balanca(p, rng, i):
    p.bloco(-0.15, 0, -0.14, 0.15, 0.08, 0.14, 'HullRed', 0.015)
    p.bloco(-0.13, 0.08, -0.12, 0.13, 0.5, -0.02, 'HullRed', 0.02)
    p.torno([(0.125, -0.02), (0.125, 0.0)], 'EyeWhite', 16, (0, 0.36, 0), 'z')
    p.barra((0, 0.36, 0.004), (0.05, 0.44, 0.004), 0.008, 0.006, 'HullRed')
    for k in range(12): p.bloco(math.cos(k * math.tau / 12) * 0.105 - 0.005, 0.36 + math.sin(k * math.tau / 12) * 0.105 - 0.005, 0, math.cos(k * math.tau / 12) * 0.105 + 0.005, 0.36 + math.sin(k * math.tau / 12) * 0.105 + 0.005, 0.003, 'ClothBlack')
    p.torno([(0.02, 0.5), (0.02, 0.56), (0.15, 0.57), (0.16, 0.6), (0.145, 0.6), (0.14, 0.58)], 'MetalLight', 14, (0, 0, -0.02))


@mer('com_relogio', 1.10, 0.42, 1.90, onde='teto', solido=None, luz=(0, -1.35, 0.5))
def relogioPublico(p, rng, i):
    for s in (-1, 1): p.cano([(s * 0.3, 0, 0), (s * 0.3, -0.72, 0), (s * 0.22, -0.95, 0)], 0.022, 'MetalDark', 8, 0.1)
    p.torno([(0.5, -0.17), (0.55, -0.14), (0.55, 0.14), (0.5, 0.17)], 'PaintGreen', 24, (0, -1.35, 0), 'z')
    for s in (-1, 1):
        with p.frame(0, -1.35, 0, 0 if s > 0 else 180):
            p.torno([(0.46, 0.17), (0.46, 0.18)], 'PlasterCream', 24, eixo='z', em='k')
            for k in range(12):
                a = math.tau * k / 12
                with p.frame(math.sin(a) * 0.38, math.cos(a) * 0.38, 0.18, 0, 0, -math.degrees(a)): p.bloco(-0.012 if k % 3 else -0.02, -0.04, 0, 0.012 if k % 3 else 0.02, 0.04, 0.006, 'ClothBlack')
            p.barra((0, 0, 0.19), (-0.2 * s, 0.14, 0.19), 0.03, 0.01, 'ClothBlack')
            p.barra((0, 0, 0.196), (0.06 * s, -0.34, 0.196), 0.02, 0.01, 'ClothBlack')
            p.torno([(0.03, 0.18), (0.03, 0.21)], 'Brass', 8, eixo='z')


@mer('com_pendente', 0.43, 0.44, 0.91, onde='teto', solido=None, luz=(0, -0.95, 0), variantes=3)
def pendente(p, rng, i):
    p.torno([(0.06, -0.03), (0.06, 0)], 'MetalLight', 10)
    p.cano([(0, -0.02, 0), (0, -0.62, 0)], 0.008, 'ClothBlack', 5)
    p.torno([(0.22, -0.86), (0.2, -0.78), (0.06, -0.64), (0.03, -0.6)], ('ClothOrange', 'PaintGreen', 'PlasterWhite')[i], 14)
    p.bola((0, -0.83, 0), 0.075, 'TorchGlow', 1, em='g')


@mer('com_globo', 0.39, 0.41, 0.34, onde='teto', solido=None, luz=(0, -0.45, 0))
def globo(p, rng, i):
    p.torno([(0.13, -0.05), (0.13, 0)], 'Brass', 8, tampas=(True, False))
    p.torno([(0.1, -0.34), (0.21, -0.2), (0.11, -0.05)], 'PlasterCream', 8, em='g', tampas=(True, False))


@mer('com_lustre', 1.69, 1.78, 1.18, onde='teto', solido=None, luz=(0, -1.1, 0))
def lustre(p, rng, i):
    p.torno([(0.09, -0.05), (0.09, 0)], 'Brass', 12)
    p.cano([(0, 0, 0), (0, -0.7, 0)], 0.018, 'Brass', 8)
    p.torno([(0.02, -0.86), (0.11, -0.78), (0.11, -0.7), (0.03, -0.64)], 'Brass', 12)
    for k in range(10):
        a = math.tau * k / 10
        r, y = (0.8, -1.05) if k % 2 else (0.5, -0.86)
        p.cano([(math.cos(a) * 0.09, -0.74, math.sin(a) * 0.09), (math.cos(a) * r, y + 0.12, math.sin(a) * r)], 0.011, 'Brass', 6)
        p.bola((math.cos(a) * r, y, math.sin(a) * r), 0.125, 'TorchGlow', 1, em='g')


@mer('com_banheira', 1.70, 0.78, 0.97, frente=0.6)
def banheira(p, rng, i):
    oval = lambda y, a, b: [(math.cos(math.tau * k / 16) * a, y, math.sin(math.tau * k / 16) * b) for k in range(16)]
    p.aneis([oval(*q) for q in ((0.1, 0.55, 0.2), (0.2, 0.72, 0.32), (0.58, 0.85, 0.39), (0.62, 0.85, 0.39), (0.6, 0.78, 0.33), (0.46, 0.74, 0.3))], 'EyeWhite', (True, False), liso=True)
    p.aneis([oval(0.46, 0.75, 0.31), oval(0.462, 0.75, 0.31)], 'WaterShallow')
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.05, 0), (0.03, 0.05), (0.06, 0.17)], 'Brass', 8, (sx * 0.48, 0, sz * 0.18))
    p.cano([(0.74, 0.0, -0.36), (0.74, 0.92, -0.36), (0.66, 0.96, -0.3), (0.6, 0.86, -0.2)], 0.018, 'Brass', 8, 0.05)


@mer('com_tapete', 2.60, 1.80, 0.04, solido=None, variantes=4)
def tapete(p, rng, i):
    a, b, c = (('ClothRed', 'PlasterCream', 'ClothNavy'), ('LabTeal', 'PlasterCream', 'ClothOrange'), ('ClothYellow', 'ClothBrown', 'PlasterCream'), ('ClothPink', 'PlasterWhite', 'ClothRed'))[i]
    p.bloco(-1.06, 0, -0.66, 1.06, 0.02, 0.66, a)
    for m, n, g, cor in ((1.14, 0.74, 0.08, b), (1.3, 0.9, 0.16, a)):
        for s in (-1, 1):
            p.bloco(-m, 0, min(s * n, s * (n - g)), m, 0.02, max(s * n, s * (n - g)), cor)
            p.bloco(min(s * m, s * (m - g)), 0, -n + g, max(s * m, s * (m - g)), 0.02, n - g, cor)
    for k in range(4): p.prisma([(-0.78 + k * 0.52 - 0.22, 0), (-0.78 + k * 0.52, 0.42), (-0.78 + k * 0.52 + 0.22, 0), (-0.78 + k * 0.52, -0.42)], 'y', 0.006, 0.04, (c, b)[k % 2])


@mer('cortina_praia', 2.62, 0.14, 2.39, onde='parede', solido=None, variantes=4)
def cortinaPraia(p, rng, i):
    cor = ('PlasterMint', 'ClothYellow', 'PlasterPink', 'PlasterSky')[i]
    p.cano([(-1.28, 2.4, 0.09), (1.28, 2.4, 0.09)], 0.016, 'Brass', 8)
    for s in (-1, 1):
        p.bola((s * 1.28, 2.4, 0.09), 0.03, 'Brass')
        p.barra((s * 1.1, 2.4, 0.0), (s * 1.1, 2.4, 0.09), 0.025, 0.025, 'Brass')
        x0, x1 = s * 0.92, s * 1.25
        p.folha([[(x0 + (x1 - x0) * k / 10, y, 0.09 + (0.035 if k % 2 else -0.03)) for k in range(11)][::-s] for y in (2.42, 1.3, 0.04)], cor, 0.01)


@mer('com_quadro', 1.00, 0.05, 0.72, onde='parede', solido=None, variantes=5)
def quadroPraia(p, rng, i):
    ceu, mar, chao = (('PlasterSky', 'WaterShallow', 'Sand'), ('PlasterPeach', 'WaterDeep', 'SandWet'), ('ClothNavy', 'WaterDeep', 'RockDark'), ('ClothYellow', 'ClothOrange', 'ClothRed'), ('PlasterCream', 'LabTeal', 'PlasterCream'))[i]
    p.bloco(-0.46, 0.04, 0, 0.46, 0.68, 0.012, ceu)
    p.bloco(-0.46, 0.2, 0.008, 0.46, 0.36, 0.018, mar)
    p.bloco(-0.46, 0.04, 0.008, 0.46, 0.2, 0.02, chao)
    for x0, y0, x1, y1 in ((-0.5, 0, 0.5, 0.045), (-0.5, 0.675, 0.5, 0.72), (-0.5, 0.045, -0.455, 0.675), (0.455, 0.045, 0.5, 0.675)): p.bloco(x0, y0, 0, x1, y1, 0.045, 'WoodDark' if i % 2 else 'PlasterWhite')
    if i in (0, 1):
        p.prisma([(-0.14, 0.27), (0.16, 0.27), (0.1, 0.2), (-0.08, 0.2)], 'z', 0.012, 0.026, 'HullRed')
        p.prisma([(0.0, 0.29), (0.0, 0.58), (0.15, 0.31)], 'z', 0.01, 0.022, 'PlasterWhite')
    elif i == 3: p.disco((0.1, 0.4, 0.022), 0.13, 'HullRed', 16)
    else: p.disco((-0.2, 0.54, 0.016), 0.06, 'EyeWhite', 14)


@mer('com_mala_aberta', 0.72, 0.72, 0.54, variantes=2)
def malaAberta(p, rng, i):
    cor = ('ClothBrown', 'ClothBlue')[i]
    p.bloco(-0.36, 0, -0.1, 0.36, 0.17, 0.42, cor, 0.02)
    p.bloco(-0.32, 0.15, -0.06, 0.32, 0.176, 0.38, 'PlasterCream')
    with p.frame(0, 0.17, -0.12, 0, -14): p.bloco(-0.36, 0, -0.09, 0.36, 0.38, 0.0, cor, 0.02)
    for k, c in enumerate(('ClothRed', 'PlasterSky', 'PlasterWhite', 'ClothYellow')): p.caixa((-0.17 + (k % 2) * 0.33, 0.2 + 0.03 * (k // 2), 0.05 + (k // 2) * 0.2), (0.27, 0.07, 0.17), c, 0.015, (k * 9 - 14, 0, 0))


@mer('com_mesa_restaurante', 1.08, 1.08, 1.00, tampos=[(0.77, -0.38, 0.38, -0.38, 0.38)], variantes=2)
def mesaRestaurante(p, rng, i):
    p.torno([(0.26, 0), (0.24, 0.03), (0.05, 0.07), (0.05, 0.72)], 'MetalDark', 12)
    n = 20
    pano = ('PlasterWhite', 'PlasterCream')[i]
    p.torno([(0.54, 0.755), (0.545, 0.768), (0.0, 0.77)], pano, n, tampas=(True, False))
    p.aneis([[(math.cos(math.tau * k / n) * r * (1 + (0.03 if k % 2 else -0.02) * q), y, math.sin(math.tau * k / n) * r * (1 + (0.03 if k % 2 else -0.02) * q)) for k in range(n)] for y, r, q in ((0.44, 0.52, 1), (0.76, 0.54, 0))], pano, liso=True)
    p.aneis([[(math.cos(math.tau * k / n) * r * (1 + (0.03 if k % 2 else -0.02) * q), y, math.sin(math.tau * k / n) * r * (1 + (0.03 if k % 2 else -0.02) * q)) for k in range(n)][::-1] for y, r, q in ((0.44, 0.515, 1), (0.755, 0.535, 0))], pano, (False, False), liso=True)
    p.torno([(0.035, 0.77), (0.05, 0.84), (0.02, 0.87), (0.03, 0.9)], 'ClothBlue', 8)
    for k in range(3): p.bola((math.cos(k * 2.1) * 0.03, 0.93 + 0.02 * k, math.sin(k * 2.1) * 0.03), 0.03, ('ClothRed', 'ClothYellow', 'ClothPink')[k])


@mer('com_estante_livros', 1.22, 0.32, 1.95, frente=0.6, variantes=2)
def estanteDeLivros(p, rng, i):
    for s in (-1, 1): p.bloco(s * 0.59 - 0.02, 0, -0.16, s * 0.59 + 0.02, 1.95, 0.16, 'WoodLight')
    p.bloco(-0.57, 0, -0.155, 0.57, 1.94, -0.14, 'WoodDark')
    for l in range(6):
        y = 0.06 + l * 0.372
        p.bloco(-0.57, y - 0.03, -0.14, 0.57, y, 0.155, 'WoodLight')
        if l == 5: continue
        x = -0.54
        while x < 0.5:
            w, h = rng.uniform(0.06, 0.11), rng.uniform(0.2, 0.29)
            if rng.random() < 0.86: p.bloco(x, y, -0.1, x + w - 0.003, y + h, 0.09, rng.choice(('HullRed', 'ClothNavy', 'PaintGreen', 'PlasterOchre', 'ClothBrown', 'LabTeal', 'PlasterCream')))
            elif rng.random() < 0.5: x += 0.12
            x += w


@mer('com_frade', 0.37, 0.37, 0.91)
def frade(p, rng, i): p.torno([(0.19, 0), (0.19, 0.1), (0.13, 0.16), (0.115, 0.62), (0.16, 0.68), (0.16, 0.74), (0.1, 0.86), (0.004, 0.91)], 'Concrete', 12)


@mer('com_cadeira_barbeiro', 0.72, 1.04, 1.17, familia='assento')
def cadeiraBarbeiro(p, rng, i):
    p.torno([(0.3, 0), (0.3, 0.04), (0.08, 0.1), (0.07, 0.4)], 'MetalLight', 14)
    p.bloco(-0.27, 0.4, -0.26, 0.27, 0.46, 0.28, 'MetalLight', 0.012)
    p.almofada((0, 0.5, 0.0), 0.54, 0.16, 0.56, 'HullRed')
    with p.frame(0, 0.5, -0.27, 0, -12):
        p.bloco(-0.26, 0, -0.05, 0.26, 0.5, 0.0, 'HullRed', 0.02)
        p.bloco(-0.15, 0.54, -0.05, 0.15, 0.68, 0.01, 'HullRed', 0.02)
    for s in (-1, 1):
        p.bloco(s * 0.32 - 0.04, 0.66, -0.24, s * 0.32 + 0.04, 0.72, 0.22, 'EyeWhite', 0.015)
        p.barra((s * 0.3, 0.44, 0.1), (s * 0.32, 0.67, 0.1), 0.03, 0.04, 'MetalLight')
        p.barra((s * 0.16, 0.42, 0.26), (s * 0.16, 0.18, 0.48), 0.025, 0.025, 'MetalLight')
    p.bloco(-0.2, 0.15, 0.4, 0.2, 0.18, 0.58, 'MetalLight', 0.01)


@mer('com_penteadeira', 1.28, 0.42, 2.00, frente=0.7, tampos=[(0.86, -0.6, 0.6, -0.15, 0.15)])
def penteadeira(p, rng, i):
    p.bloco(-0.64, 0.5, -0.2, 0.64, 0.86, 0.2, 'PlasterCream', 0.012)
    for s in (-1, 1): p.bloco(s * 0.31 - 0.28, 0.56, 0.2, s * 0.31 + 0.28, 0.8, 0.214, 'PlasterSky', 0.008)
    for s in (-1, 1): p.bloco(s * 0.56 - 0.05, 0, -0.18, s * 0.56 + 0.05, 0.5, 0.12, 'WoodDark')
    p.bloco(-0.55, 0.98, -0.2, 0.55, 2.0, -0.17, 'WoodDark')
    p.bloco(-0.49, 1.04, -0.172, 0.49, 1.94, -0.16, 'PlasterSky')
    for k in range(5): garrafa(p, -0.5 + k * 0.1, 0.86, -0.08, ('ClothOrange', 'LabTeal', 'PaintGreen', 'EyeWhite', 'HullRed')[k], 0.8)
    p.bloco(0.2, 0.86, -0.1, 0.5, 0.9, 0.08, 'PlasterWhite', 0.008)


@mer('com_sapatos', 1.60, 0.38, 1.88, frente=0.7)
def sapatos(p, rng, i):
    w, d = 1.6, 0.38
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 1.88, d / 2, 'WoodLight')
    p.bloco(-w / 2 + 0.006, 0.01, -d / 2 + 0.006, w / 2 - 0.006, 1.86, -d / 2 + 0.02, 'PlasterCream')
    for l in range(5):
        y = 0.1 + l * 0.37
        p.prisma([(d / 2 - 0.02, y - 0.06), (d / 2 - 0.02, y - 0.03), (-d / 2 + 0.02, y + 0.05), (-d / 2 + 0.02, y + 0.02)], 'x', -w / 2 + 0.04, w / 2 - 0.04, 'WoodLight')
        for k in range(6):
            x, cor = -0.64 + k * 0.255, ('ClothBrown', 'ClothBlack', 'HullRed', 'ClothNavy', 'PlasterCream')[(k * 2 + l) % 5]
            if (k + l * 2) % 7 == 3: continue
            for s in (-1, 1):
                p.bloco(x + s * 0.05 - 0.038, y - 0.006, -0.1, x + s * 0.05 + 0.038, y + 0.045, 0.13, cor)
                p.bloco(x + s * 0.05 - 0.034, y + 0.04, -0.1, x + s * 0.05 + 0.034, y + 0.1, 0.0, cor)


@mer('com_cadeira', 0.43, 0.47, 0.89, familia='assento', variantes=3)
def cadeiraBistro(p, rng, i):
    cor, assento = (('WoodDark', 'ClothRed'), ('PlasterWhite', 'LabTeal'), ('WoodLight', 'PlasterCream'))[i]
    for s in (-1, 1):
        p.barra((s * 0.19, 0, 0.2), (s * 0.18, 0.44, 0.18), 0.035, 0.035, cor)
        p.barra((s * 0.19, 0, -0.22), (s * 0.18, 0.45, -0.18), 0.035, 0.035, cor)
        p.barra((s * 0.18, 0.44, -0.18), (s * 0.17, 0.88, -0.225), 0.035, 0.035, cor)
    p.bloco(-0.215, 0.42, -0.2, 0.215, 0.45, 0.215, cor)
    p.bloco(-0.19, 0.45, -0.17, 0.19, 0.48, 0.19, assento, 0.012)
    for y, h, z in ((0.78, 0.1, -0.215), (0.62, 0.05, -0.2)): p.bloco(-0.17, y, z - 0.012, 0.17, y + h, z + 0.012, cor)


@mer('com_espelho', 0.66, 0.04, 0.86, onde='parede', solido=None)
def espelhoParede(p, rng, i):
    p.bloco(-0.33, 0, 0, 0.33, 0.86, 0.025, 'Brass', 0.008)
    p.bloco(-0.29, 0.04, 0.02, 0.29, 0.82, 0.04, 'PlasterSky')


@mer('com_mural', 4.20, 0.06, 2.20, onde='parede', solido=None)
def mural(p, rng, i):
    p.bloco(-2.1, 0, 0, 2.1, 2.2, 0.03, 'PlasterCream')
    cores = ('LabTeal', 'ClothNavy', 'PlasterSky', 'WaterShallow')
    for l in range(3):
        for k in range(7):
            x, y = -2.02 + k * 0.578 + (0.289 if l % 2 else 0), 0.08 + l * 0.32
            fim = min(x + 0.578, 2.04)
            p.prisma([(x, y), (fim, y), (fim, y + 0.12), ((x + fim) / 2 + 0.1, y + 0.3), (x + 0.12, y + 0.24)], 'z', 0.02, 0.042 + 0.004 * ((k + l) % 3), cores[(k + l * 2) % 4])
    p.prisma([(0.9 + math.cos(math.tau * k / 16) * 0.42, 1.58 + math.sin(math.tau * k / 16) * 0.42) for k in range(16)], 'z', 0.02, 0.045, 'ClothOrange')
    p.prisma([(0.9 + math.cos(math.tau * k / 14) * 0.27, 1.58 + math.sin(math.tau * k / 14) * 0.27) for k in range(14)], 'z', 0.03, 0.054, 'ClothYellow')
    for x, y, s in ((-1.3, 1.25, 1.0), (-0.35, 1.45, 0.65)):
        p.prisma([(x - 0.45 * s, y), (x + 0.5 * s, y), (x + 0.33 * s, y - 0.17 * s), (x - 0.3 * s, y - 0.17 * s)], 'z', 0.02, 0.05, 'HullRed')
        p.prisma([(x, y + 0.04), (x, y + 0.8 * s), (x + 0.45 * s, y + 0.04)], 'z', 0.02, 0.046, 'PlasterWhite')
        p.prisma([(x - 0.05 * s, y + 0.04), (x - 0.36 * s, y + 0.04), (x - 0.05 * s, y + 0.62 * s)], 'z', 0.02, 0.046, 'PlasterPink')


@mer('com_criado', 0.44, 0.43, 0.98, luz=(0, 0.92, 0.05), variantes=3)
def criadoLeve(p, rng, i):
    pes(p, 0.44, 0.4, 0.24, 'WoodDark', 0.04)
    p.bloco(-0.22, 0.22, -0.2, 0.22, 0.58, 0.19, 'WoodLight', 0.01)
    p.bloco(-0.19, 0.38, 0.19, 0.19, 0.54, 0.202, 'WoodDark')
    p.torno([(0.014, 0.2), (0.014, 0.222)], 'Brass', 6, (0, 0.46, 0), 'z')
    p.torno([(0.06, 0.58), (0.05, 0.6), (0.018, 0.63), (0.018, 0.78)], 'Brass', 8, (-0.06, 0, -0.02))
    p.torno([(0.14, 0.76), (0.08, 0.98)], ('ClothYellow', 'PlasterPink', 'PlasterCream')[i], 10, (-0.06, 0, -0.02))
    p.bloco(0.07, 0.58, 0.0, 0.18, 0.61, 0.15, 'HullRed')


@mer('com_vaso', 0.42, 0.67, 0.80, variantes=3)
def vasoLeve(p, rng, i):
    cor = ('PlasterMint', 'PlasterPink', 'EyeWhite')[i]
    oval = lambda y, a, b, z: [(math.cos(math.tau * k / 10) * a, y, z + math.sin(math.tau * k / 10) * b) for k in range(10)]
    p.aneis([oval(*q) for q in ((0.0, 0.11, 0.17, 0.02), (0.18, 0.1, 0.15, 0.03), (0.38, 0.19, 0.24, 0.1), (0.4, 0.2, 0.25, 0.1))], cor, liso=True)
    p.aneis([oval(*q) for q in ((0.4, 0.2, 0.25, 0.1), (0.435, 0.2, 0.25, 0.1))], 'EyeWhite')
    p.bloco(-0.2, 0.36, -0.32, 0.2, 0.76, -0.14, cor, 0.025)
    p.bloco(-0.21, 0.76, -0.33, 0.21, 0.795, -0.13, cor, 0.01)


@mer('com_pia', 0.55, 0.45, 0.97, variantes=3)
def piaLeve(p, rng, i):
    cor = ('PlasterMint', 'PlasterPink', 'EyeWhite')[i]
    p.torno([(0.11, 0), (0.075, 0.12), (0.075, 0.62), (0.12, 0.72)], cor, 10, (0, 0, -0.08))
    oval = lambda y, a, b: [(math.cos(math.tau * k / 12) * a, y, math.sin(math.tau * k / 12) * b) for k in range(12)]
    p.aneis([oval(*q) for q in ((0.7, 0.14, 0.12), (0.8, 0.27, 0.22), (0.84, 0.275, 0.225), (0.835, 0.22, 0.16), (0.76, 0.12, 0.09))], cor, liso=True)
    p.cano([(0, 0.83, -0.18), (0, 0.95, -0.18), (0, 0.93, -0.06)], 0.013, 'MetalLight', 6)


@mer('com_box', 0.99, 1.00, 2.04, solido=[(-0.5, 0, -0.5, 0.5, 0.1, 0.5), (0.46, 0.1, -0.5, 0.5, 2.0, 0.5)], variantes=2)
def boxLeve(p, rng, i):
    p.bloco(-0.49, 0, -0.49, 0.49, 0.08, 0.49, 'EyeWhite', 0.012)
    p.bloco(-0.44, 0.075, -0.44, 0.44, 0.084, 0.44, 'PlasterSky')
    for x, z in ((0.475, -0.475), (0.475, 0.475), (-0.475, 0.475)): p.bloco(x - 0.018, 0.08, z - 0.018, x + 0.018, 2.0, z + 0.018, 'MetalLight')
    p.bloco(0.457, 1.96, -0.49, 0.493, 2.0, 0.49, 'MetalLight')
    p.bloco(-0.49, 1.96, 0.457, 0.49, 2.0, 0.493, 'MetalLight')
    p.bloco(0.47, 0.09, -0.455, 0.48, 1.96, 0.455, 'Glass', em='v')
    p.folha([[(-0.46 + k * 0.06, y, 0.47 + (0.03 if k % 2 else -0.02)) for k in range(7)] for y in (1.94, 0.12)], ('PlasterSky', 'ClothYellow')[i], 0.01)
    p.cano([(-0.2, 1.1, -0.48), (-0.2, 2.02, -0.48), (-0.2, 2.02, -0.24)], 0.014, 'MetalLight', 6, 0.05)
    p.torno([(0.09, 1.94), (0.03, 2.01)], 'MetalLight', 10, (-0.2, 0, -0.24))
    p.torno([(0.04, -0.49), (0.04, -0.44)], 'MetalLight', 8, (-0.2, 1.1, 0), 'z')


@mer('com_porta_elevador', 1.74, 0.09, 2.66, onde='parede')
def portaElevador(p, rng, i):
    p.bloco(-0.8, 0, 0, 0.8, 2.34, 0.03, 'SteelGrayDark')
    for s in (-1, 1):
        p.bloco(min(s * 0.012, s * 0.76), 0.02, 0.03, max(s * 0.012, s * 0.76), 2.24, 0.055, 'SteelGrayLight')
        p.bloco(s * 0.82 - 0.05, 0, 0.012, s * 0.82 + 0.05, 2.36, 0.08, 'Brass')
        for k in range(3): p.bloco(min(s * 0.12, s * 0.66), 0.25 + k * 0.7, 0.055, max(s * 0.12, s * 0.66), 0.29 + k * 0.7, 0.064, 'Brass')
    p.bloco(-0.87, 2.3, 0.012, 0.87, 2.4, 0.085, 'Brass')
    p.torno([(0.24, 0.0), (0.24, 0.05)], 'Brass', 14, (0, 2.42, 0), 'z', volta=1.0)
    p.torno([(0.2, 0.05), (0.2, 0.058)], 'PlasterCream', 14, (0, 2.42, 0), 'z')
    p.barra((0, 2.42, 0.066), (0.12, 2.52, 0.066), 0.02, 0.01, 'HullRed')
    p.bloco(-0.34, 1.22, 0.055, 0.34, 1.5, 0.075, 'PlasterCream')
    p.texto('PARADO', (0, 1.36, 0.0765), 0.11, 'HullRed', largura=0.58)


@mer('com_banca_flores', 2.16, 1.04, 1.15, frente=0.8, solido=[(-1.08, 0, -0.52, 1.08, 0.75, 0.52)])
def bancaFlores(p, rng, i):
    for z, y in ((0.32, 0.22), (-0.04, 0.42), (-0.38, 0.62)):
        p.bloco(-1.08, 0, z - 0.17, 1.08, y, z + 0.17, 'WoodLight')
        for k in range(6):
            x, cor = -0.9 + k * 0.36, ('ClothRed', 'ClothYellow', 'ClothPink', 'PlasterWhite', 'ClothOrange', 'LumeViolet')[(k + int(y * 10)) % 6]
            p.torno([(0.08, y), (0.11, y + 0.2)], ('SteelGrayLight', 'ClothBlue')[k % 2], 8, (x, 0, z), tampas=(False, True))
            for q in range(6):
                a = math.tau * q / 6 + k
                r = 0.1 if q else 0.0
                semBaixo(p, p.bola((x + math.cos(a) * r, y + 0.42 + 0.04 * (q % 2), z + math.sin(a) * r), 0.055, cor))
            p.bola((x, y + 0.3, z), (0.13, 0.12, 0.13), 'LeafMid')


@mer('com_balcao', 2.00, 0.68, 1.10, frente=0.8, tampos=[(1.1, -0.95, 0.95, -0.3, 0.3)], variantes=3)
def balcaoBar(p, rng, i):
    az, faixa = (('LabWhite', 'ClothBlue'), ('PlasterMint', 'LabTeal'), ('PlasterCream', 'HullRed'))[i]
    p.bloco(-0.99, 0.1, -0.05, 0.99, 1.04, 0.238, 'WoodDark')
    p.bloco(-0.98, 0, -0.2, 0.98, 0.1, 0.2, 'SteelGrayDark')
    for l in range(4):
        for c in range(10):
            x, y = -1.0 + c * 0.2, 0.12 + l * 0.225
            p.bloco(x + 0.006, y + 0.006, 0.23, x + 0.194, y + 0.216, 0.25, faixa if l == 3 or l == 1 and c % 2 else az)
    for s in (-1, 1):
        p.bloco(s * 0.98 - 0.02, 0.1, -0.27, s * 0.98 + 0.02, 1.04, 0.26, 'WoodLight')
        p.bloco(s * 1.0 - 0.008, 0.2, -0.18, s * 1.0 + 0.008, 0.52, 0.17, 'WoodDark')
        p.bloco(s * 1.0 - 0.008, 0.6, -0.18, s * 1.0 + 0.008, 0.94, 0.17, 'WoodDark')
    p.bloco(-0.02, 0.1, -0.27, 0.02, 1.04, -0.04, 'WoodLight')
    for y in (0.1, 0.56, 1.0): p.bloco(-0.96, y, -0.265, 0.96, y + 0.04, -0.04, 'WoodLight')
    for k in range(6):
        if k != 2: garrafa(p, -0.85 + k * 0.13, 0.6, -0.16, ('BarkDark', 'LeafDark', 'ClothOrange')[k % 3], 1.0, None)
    p.bloco(0.2, 0.14, -0.24, 0.85, 0.34, -0.07, 'ClothRed')
    for k in range(4): p.torno([(0.035, 0.6), (0.04, 0.7)], 'PlasterWhite', 6, (0.2 + k * 0.12, 0, -0.16))
    p.bloco(-1.0, 1.04, -0.32, 1.0, 1.1, 0.33, 'WoodDark', 0.0)
    p.cano([(-1.0, 0.2, 0.31), (1.0, 0.2, 0.31)], 0.024, 'Brass', 8)
    for x in (-0.7, 0.0, 0.7): p.barra((x, 0.2, 0.24), (x, 0.2, 0.31), 0.024, 0.024, 'Brass')


@mer('com_ervas', 1.24, 0.42, 1.92, frente=0.6)
def estanteErvas(p, rng, i):
    for s in (-1, 1): p.bloco(s * 0.59 - 0.02, 0, -0.2, s * 0.59 + 0.02, 1.9, 0.19, 'WoodDark')
    p.bloco(-0.57, 0.02, -0.195, 0.57, 1.88, -0.17, 'WoodLight')
    cores = ('PaintGreen', 'ClothOrange', 'HullRed', 'PlasterOchre', 'ClothBrown', 'LabTeal')
    for l in range(5):
        y = 0.1 + l * 0.37
        p.bloco(-0.57, y - 0.035, -0.17, 0.57, y, 0.18, 'WoodLight')
        for k in range(6):
            x, r = -0.47 + k * 0.188, 0.07 if (k + l) % 3 else 0.055
            p.torno([(r, y), (r, y + 0.16), (r * 0.7, y + 0.19)], cores[(k * 2 + l) % 6], 5, (x, 0, 0.05), tampas=(False, False))
            p.torno([(r * 0.8, y + 0.185), (r * 0.8, y + 0.225)], 'WoodLight', 5, (x, 0, 0.05), tampas=(False, True))
            if k % 2: p.bloco(x - 0.04, y + 0.05, 0.05 + r * 0.8, x + 0.04, y + 0.11, 0.05 + r * 1.02, 'Paper')


@mer('com_rouparia', 1.44, 0.48, 1.96, frente=0.7, variantes=2)
def rouparia(p, rng, i):
    for s in (-1, 0, 1): p.bloco(s * 0.68 - 0.02, 0, -0.22, s * 0.68 + 0.02, 1.94, 0.2, 'PlasterWhite')
    p.bloco(-0.7, 0.02, -0.225, 0.7, 1.92, -0.205, 'PlasterCream')
    cores = (('PlasterWhite', 'PlasterSky', 'PlasterWhite', 'PlasterPink'), ('PlasterCream', 'PlasterMint', 'PlasterWhite', 'ClothYellow'))[i]
    for l in range(5):
        y = 0.08 + l * 0.38
        p.bloco(-0.68, y - 0.03, -0.2, 0.68, y, 0.19, 'PlasterWhite')
        for c in range(4):
            x = -0.52 + c * 0.345
            for q in range(1 + (c * 3 + l * 2 + i) % 4): p.bloco(x - 0.14, y + q * 0.07, -0.15, x + 0.14, y + 0.064 + q * 0.07, 0.17 - 0.01 * (q % 2), cores[(c + l + q) % 4])


@mer('com_tapete_grande', 4.40, 3.20, 0.04, solido=None, variantes=2)
def tapeteGrande(p, rng, i):
    a, b, c = (('ClothRed', 'PlasterCream', 'LabTeal'), ('LabTeal', 'PlasterCream', 'ClothOrange'))[i]
    p.bloco(-1.8, 0, -1.2, 1.8, 0.02, 1.2, a)
    for m, n, g, cor in ((1.92, 1.32, 0.12, b), (2.2, 1.6, 0.28, c)):
        for s in (-1, 1):
            p.bloco(-m, 0, min(s * n, s * (n - g)), m, 0.02, max(s * n, s * (n - g)), cor)
            p.bloco(min(s * m, s * (m - g)), 0, -n + g, max(s * m, s * (m - g)), 0.02, n - g, cor)
    for r, cor, y in ((0.95, b, 0.028), (0.72, c, 0.034), (0.42, b, 0.04)): p.torno([(r, 0.005), (r, y)], cor, 18, tampas=(False, True))
    for sx in (-1, 1):
        for sz in (-1, 1): p.prisma([(sx * 1.5 - 0.16, sz * 0.9), (sx * 1.5, sz * 0.9 + 0.16), (sx * 1.5 + 0.16, sz * 0.9), (sx * 1.5, sz * 0.9 - 0.16)], 'y', 0.004, 0.03, b)


@mer('com_jardineira', 1.10, 0.42, 0.85, variantes=2)
def jardineira(p, rng, i):
    p.bloco(-0.52, 0, -0.17, 0.52, 0.36, 0.17, ('Clay', 'PlasterWhite')[i])
    p.bloco(-0.55, 0.32, -0.2, 0.55, 0.39, 0.2, ('RoofTile', 'LabTeal')[i])
    for k in range(5):
        x = -0.42 + k * 0.21
        p.bola((x, 0.48, (-1) ** k * 0.03), (0.16, 0.14, 0.15), ('LeafMid', 'LeafDark')[k % 2])
        for q in range(2): p.bola((x + 0.07 * (-1) ** q, 0.62 + 0.05 * q, 0.06 * (-1) ** (q + k)), 0.05, ('ClothPink', 'ClothRed', 'ClothYellow')[(k + q) % 3])
    p.bola((0.0, 0.7, 0), (0.12, 0.13, 0.12), 'LeafLight')


@mer('com_arandela', 0.24, 0.62, 0.52, onde='parede', solido=None)
def arandela(p, rng, i):
    p.torno([(0.06, 0), (0.06, 0.02)], 'MetalDark', 8, (0, 0.2, 0), 'z')
    p.cano([(0, 0.2, 0.01), (0, 0.46, 0.1), (0, 0.48, 0.36), (0, 0.36, 0.48)], 0.014, 'MetalDark', 6)
    p.torno([(0.12, 0.2), (0.05, 0.34), (0.03, 0.38)], 'PaintGreen', 10, (0, 0, 0.5))
    p.bola((0, 0.23, 0.5), 0.055, 'TorchGlow', em='g')


familias = dict(
    hotel=['com_piano', 'com_carrinho_mala', 'com_sineta', 'com_espreguicadeira', 'com_guarda_sol', 'com_ar', 'com_antena', 'com_caixa_dagua'],
    quarto=['com_pendente', 'com_globo', 'com_lustre', 'com_banheira', 'com_tapete', 'cortina_praia', 'com_quadro', 'com_mala_aberta', 'com_mesa_restaurante', 'com_estante_livros', 'com_cadeira', 'com_mural', 'com_espelho', 'com_ervas', 'com_rouparia', 'com_tapete_grande', 'com_jardineira', 'com_arandela', 'com_criado', 'com_vaso', 'com_pia', 'com_box', 'com_porta_elevador', 'com_banca_flores'],
    mercado=['com_banca_fruta', 'com_banca_peixe', 'com_banca_tempero', 'com_balcao_acougue', 'com_balanca', 'com_relogio', 'com_freezer', 'com_engradado', 'com_gondola', 'com_frade', 'com_cadeira_barbeiro', 'com_penteadeira', 'com_sapatos'],
    loja=['com_arara', 'com_manequim', 'com_tecidos', 'com_costura', 'com_vitrine', 'com_registradora', 'com_tv', 'com_radio', 'com_estante_tv', 'com_bancada_radio'],
    bar=['com_sinuca', 'com_jukebox', 'com_balcao', 'com_garrafeira', 'com_mesa_bar', 'com_cadeira_bar', 'com_boia', 'com_peixe_parede'])

if __name__ == '__main__': oficina(__file__, familias)
