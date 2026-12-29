from OFICINA_mer_base import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, parafs, quatro, telaFina, farpado, argolaCano, chapaR, cabecaRefletor, tamborAco, redondo


def pallet(p, w=1.2, d=1.2):
    for z in (-1, 0, 1):
        for x in (-1, 0, 1): p.bloco(x * (w / 2 - 0.06) - 0.06, 0.02, z * (d / 2 - 0.055) - 0.05, x * (w / 2 - 0.06) + 0.06, 0.1, z * (d / 2 - 0.055) + 0.05, 'WoodDark')
        p.bloco(-w / 2, 0, z * (d / 2 - 0.055) - 0.045, w / 2, 0.021, z * (d / 2 - 0.055) + 0.045, 'WoodLight')
    n = 7
    for q in range(n):
        x = -w / 2 + (q + 0.5) * w / n
        p.bloco(x - w / n * 0.4, 0.1, -d / 2, x + w / n * 0.4, 0.14, d / 2, 'WoodLight' if q % 3 else 'PlankLight')


def saco(p, x, y, z, giro, cor='PlasterCream', w=0.6, h=0.16, d=0.4, faixa=None):
    with p.frame(x, y + h / 2, z, giro):
        anel = lambda u, a, c: [(u, math.sin(math.tau * (s + 0.5) / 10) * a, math.cos(math.tau * (s + 0.5) / 10) * c) for s in range(10)]
        us = ((-0.5, 0.2, 0.42), (-0.4, 0.46, 0.49), (-0.16, 0.5, 0.5), (0.16, 0.5, 0.5), (0.4, 0.46, 0.49), (0.5, 0.2, 0.42))
        p.aneis([anel(u * w, a * h, c * d) for u, a, c in us], lambda q, s: faixa if faixa and q == 2 else cor, liso=True)


@mer('gerador', 1.90, 0.98, 1.50, frente=0.6)
def gerador(p, rng, i): velha(p, rng, ZM_patio.gerador, ligado=True)


@mer('painel_eletrico', 1.66, 0.73, 2.17, frente=0.7, variantes=2)
def painelEletrico(p, rng, i): velha(p, rng, ZM_tundra_pecas.quadro_eletrico, n=2, cor=('SteelGrayLight', 'PlasterMint')[i])


@mer('caixa_disjuntor', 0.40, 0.15, 0.66, onde='parede', solido=None)
def caixaDisjuntor(p, rng, i):
    p.bloco(-0.2, 0, 0, 0.2, 0.56, 0.1, 'SteelGrayLight', 0.01)
    p.bloco(-0.18, 0.02, 0.095, 0.18, 0.54, 0.116, 'SteelGrayDark', 0.007)
    for f in range(2):
        p.bloco(-0.14, 0.32 - f * 0.12, 0.11, 0.14, 0.4 - f * 0.12, 0.124, 'ClothBlack')
        for q in range(5): p.bloco(-0.12 + q * 0.052, 0.335 - f * 0.12 + 0.02 * ((q + f) % 4 > 0), 0.12, -0.09 + q * 0.052, 0.365 - f * 0.12 + 0.02 * ((q + f) % 4 > 0), 0.143, 'EyeWhite' if (q + f) % 4 else 'HullRed')
    p.prisma([(-0.05, 0.45), (0.05, 0.45), (0.0, 0.525)], 'z', 0.11, 0.124, 'MechaYellow')
    p.bloco(-0.006, 0.462, 0.12, 0.006, 0.5, 0.1295, 'Black')
    p.bloco(-0.12, 0.07, 0.11, 0.12, 0.13, 0.123, 'PlasterWhite')
    p.cano([(-0.1, 0.55, 0.045), (-0.1, 0.66, 0.045)], 0.02, 'MetalLight', 8)
    p.cano([(0.1, 0.55, 0.045), (0.1, 0.66, 0.045)], 0.02, 'MetalLight', 8)


def flange(p, c, eixo, r=0.1):
    p.torno([(r * 1.5, -0.028), (r * 1.5, 0.028)], 'SteelGrayDark', 14, c, eixo)


def apoioTubo(p, x, z, giro=0, y=0.4, r=0.1):
    with p.frame(x, 0, z, giro):
        p.bloco(-0.03, 0, -0.16, 0.03, 0.05, 0.16, 'MetalDark', 0.008)
        p.bloco(-0.025, 0.04, -0.035, 0.025, y - r * 0.8, 0.035, 'MetalDark')
        p.prisma([(-0.12, y - 0.13), (0.12, y - 0.13), (0.12, y - 0.02), (0.09, y - 0.02), (0.06, y - 0.08), (-0.06, y - 0.08), (-0.09, y - 0.02), (-0.12, y - 0.02)], 'x', -0.035, 0.035, 'MetalDark')


@refaz('tubo_reto', 2.00, 0.34, 0.57, 'tubo flangeado de 2 m em berços', familia='meridiano')
def tuboReto(p, rng, i):
    p.torno([(0.1, -0.96), (0.1, 0.96)], 'LabTeal', 18, (0, 0.4, 0), 'x')
    for s in (-1, 1):
        p.torno([(0.1, s * 0.86), (0.112, s * 0.875), (0.125, s * 0.94), (0.17, s * 0.945), (0.17, s * 0.985), (0.115, s * 0.99), (0.115, s * 1.0), (0.085, s * 1.0), (0.08, s * 0.9)], lambda a, q: 'CharLens' if a >= 7 else 'SteelGrayDark', 18, (0, 0.4, 0), 'x')
        for q in range(8):
            a = math.tau * (q + 0.5) / 8
            p.torno([(0.013, s * 0.925), (0.013, s * 0.945)], 'SteelGrayLight', 6, (0, 0.4 + math.cos(a) * 0.145, math.sin(a) * 0.145), 'x', em='d', liso=False)
            p.torno([(0.013, s * 0.984), (0.013, s * 0.997)], 'SteelGrayLight', 6, (0, 0.4 + math.cos(a) * 0.145, math.sin(a) * 0.145), 'x', em='d', liso=False)
        x = s * 0.58
        p.bloco(x - 0.05, 0, -0.17, x + 0.05, 0.025, 0.17, 'SteelGrayDark', 0.006)
        p.prisma([(-0.13, 0.02), (0.13, 0.02), (0.1, 0.24), (0.13, 0.36), (0.1, 0.385), (0.075, 0.33), (0.0, 0.298), (-0.075, 0.33), (-0.1, 0.385), (-0.13, 0.36), (-0.1, 0.24)], 'x', x - 0.018, x + 0.018, 'SteelGrayDark')
        p.bloco(x - 0.04, 0.025, -0.012, x + 0.04, 0.3, 0.012, 'SteelGrayDark')
        p.cano([(x, 0.4 + math.sin(math.radians(a)) * 0.108, math.cos(math.radians(a)) * 0.108) for a in range(-10, 191, 20)], 0.009, 'SteelGrayLight', 6)
        for z in (-0.14, 0.14): paraf(p, x + 0.03, 0.025, z, 0.013, 'SteelGrayLight', 'y')
    for x in (0.18, 0.3): p.torno([(0.104, -0.035), (0.104, 0.035)], 'MechaYellow', 18, (x, 0.4, 0), 'x')
    p.torno([(0.1, 0.0), (0.107, 0.004), (0.107, 0.016), (0.1, 0.02)], 'SteelGrayLight', 18, (-0.1, 0.4, 0), 'x', em='d')
    p.torno([(0.022, 0.49), (0.022, 0.53), (0.03, 0.532), (0.03, 0.55)], 'Brass', 8, (-0.3, 0, 0))


@mer('tubo_curva', 0.70, 0.70, 0.55)
def tuboCurva(p, rng, i):
    p.cano([(-0.55, 0.4, 0), (-0.3, 0.4, 0), (-0.15, 0.4, 0.04), (-0.04, 0.4, 0.15), (0, 0.4, 0.3), (0, 0.4, 0.55)], 0.1, 'LabTeal', 14)
    flange(p, (-0.522, 0.4, 0), 'x')
    flange(p, (0, 0.4, 0.522), 'z')
    apoioTubo(p, -0.09, 0.09, 45)


@mer('tubo_valvula', 1.00, 0.35, 0.92)
def tuboValvula(p, rng, i):
    p.torno([(0.1, -0.5), (0.1, 0.5)], 'LabTeal', 14, (0, 0.4, 0), 'x')
    for x in (-0.472, -0.19, 0.19, 0.472): flange(p, (x, 0.4, 0), 'x')
    p.torno([(0.13, -0.17), (0.165, -0.06), (0.165, 0.06), (0.13, 0.17)], 'SteelGrayLight', 14, (0, 0.4, 0), 'x')
    p.torno([(0.085, 0.5), (0.085, 0.62), (0.11, 0.62), (0.11, 0.66), (0.04, 0.68)], 'SteelGrayLight', 12)
    p.torno([(0.02, 0.66), (0.02, 0.92)], 'MetalLight', 8)
    volante(p, (0, 0.88, 0), (0, 1, 0), 0.16)
    apoioTubo(p, 0, 0, 0, 0.36)


@mer('bomba', 1.50, 0.60, 0.91)
def bomba(p, rng, i): velha(p, rng, ZM_patio.bomba_agua, cor='LabTeal')


@mer('tanque_diesel', 2.36, 1.06, 1.58, frente=0.5)
def tanqueDiesel(p, rng, i):
    r, y = 0.52, 0.92
    p.torno([(0.2, -1.18), (0.4, -1.12), (r, -0.98), (r, 0.98), (0.4, 1.12), (0.2, 1.18)], 'JumpOrange', 20, (0, y, 0), 'x')
    p.torno([(r + 0.007, -0.62), (r + 0.007, -0.5)], 'EyeWhite', 20, (0, y, 0), 'x')
    p.torno([(r + 0.007, 0.5), (r + 0.007, 0.62)], 'EyeWhite', 20, (0, y, 0), 'x')
    for x in (-0.78, 0.78):
        p.prisma([(-0.46, 0.06), (0.46, 0.06), (0.4, 0.72), (0.3, 0.56), (0.0, 0.45), (-0.3, 0.56), (-0.4, 0.72)], 'x', x - 0.05, x + 0.05, 'MetalPlateDark')
        p.bloco(x - 0.09, 0, -0.5, x + 0.09, 0.07, 0.5, 'MetalDark', 0.01)
    for z in (-0.4, 0.4): p.bloco(-0.75, 0.08, z - 0.03, 0.75, 0.14, z + 0.03, 'MetalPlateDark')
    p.torno([(0.13, 1.4), (0.13, 1.49), (0.15, 1.49), (0.15, 1.53), (0.05, 1.55)], 'MetalDark', 14)
    p.cano([(0.42, 1.4, 0), (0.42, 1.56, 0), (0.55, 1.56, 0), (0.55, 1.5, 0)], 0.022, 'MetalLight', 8, 0.03)
    p.bloco(-0.42, y - 0.12, 0.4, 0.42, y + 0.12, 0.532, 'EyeWhite', 0.008)
    p.texto('DIESEL', (0, y, 0.5385), 0.15, 'HullRed', largura=0.7)
    p.cano([(-0.95, 0.5, 0.0), (-0.95, 0.3, 0.0), (-0.95, 0.3, 0.42), (-0.95, 0.02, 0.42)], 0.03, 'MetalLight', 8, 0.05)
    volante(p, (-0.95, 0.42, 0.34), (0, 1, 0), 0.07)


@refaz('tambor', 0.60, 0.60, 0.88, 'tambor de 200 litros com nervuras, aro, bujões e rótulo', tampos=[(0.88, -0.18, 0.18, -0.18, 0.18)], variantes=4, familia='meridiano')
def tambor(p, rng, i): tamborAco(p, 0, 0, 0, 25 * i, ('LabTeal', 'JumpOrange', 'BossReserved05', 'MechaYellow')[i], (None, 'fogo', 'gota', 'listra')[i])


@refaz('tambores_pallet', 1.23, 1.24, 1.03, 'quatro tambores cintados no pallet', familia='meridiano')
def tamboresPallet(p, rng, i):
    for z in (-0.54, 0.0, 0.54): p.bloco(-0.61, 0, z - 0.05, 0.61, 0.022, z + 0.05, 'PlankDark')
    for x in (-0.54, 0.0, 0.54):
        for z in (-0.54, 0.0, 0.54): p.bloco(x - 0.055, 0.02, z - 0.045, x + 0.055, 0.1, z + 0.045, 'WoodLight')
        p.bloco(x - 0.05, 0.098, -0.61, x + 0.05, 0.12, 0.61, 'PlankDark')
    for q in range(7): p.bloco(-0.61, 0.119, -0.61 + q * 0.186, 0.61, 0.142, -0.506 + q * 0.186, ('PlankLight', 'WoodLight')[q % 2])
    for q, (x, z) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1))): tamborAco(p, x * 0.302, 0.141, z * 0.302, (10, -14, 6, -4)[q], ('LabTeal', 'LabTeal', 'JumpOrange', 'LabTeal')[q], ('gota', None, 'fogo', None)[q])
    a, c = 0.602, 0.302
    for y in (0.5, 0.86):
        pts = []
        for sx, sz, g0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)): pts += [(sx * c + math.cos(math.radians(g0 + g)) * 0.304, y, sz * c + math.sin(math.radians(g0 + g)) * 0.304) for g in (0, 22, 45, 68, 90)]
        p.cano(pts, 0.009, 'Rubber', 5, fechado=True)
    p.bloco(-0.04, 0.84, 0.6, 0.04, 0.88, 0.617, 'SteelGrayLight', em='d')


@mer('pallet_sacos', 1.23, 1.23, 0.73)
def palletSacos(p, rng, i):
    pallet(p, 1.22, 1.22)
    for c in range(4):
        for q in range(6):
            if c == 3 and q in (1, 4, 5): continue
            x, z = (-0.305 + (q % 2) * 0.61, -0.4 + (q // 2) * 0.4)
            if c % 2: x, z = z, x
            saco(p, x, 0.135 + c * 0.145, z, (90 if c % 2 else 0) + rng.uniform(-3, 3), ('PlasterCream', 'FloorTile')[(q + c) % 2], faixa='LabTeal')


@mer('empilhadeira', 1.25, 3.20, 2.21, frente=0.5)
def empilhadeira(p, rng, i): velha(p, rng, ZM_patio.empilhadeira)


@mer('vagonete_mer', 1.06, 1.63, 0.97)
def vagoneteMer(p, rng, i): velha(p, rng, ZM_patio.vagonete)


@mer('trilho_mer', 1.24, 2.00, 0.21, solido=None)
def trilhoMer(p, rng, i):
    velha(p, rng, ZM_patio.trilho, pontos=((0, 0, -1), (0, 0, 1)), dormente=0.5)
    semFundo(p)


@mer('guincho', 2.30, 1.60, 1.44, frente=0.5)
def guincho(p, rng, i): velha(p, rng, ZM_abismo_tecnica.guincho_mina, cor='LabTeal', cabo=False)


@mer('broca_reserva', 1.10, 1.00, 1.14)
def brocaReserva(p, rng, i):
    pallet(p, 1.1, 1.0)
    ZM_ilha_pecas.broca(p.k, 0, 0.14, 0)


@mer('compressor', 1.95, 0.66, 1.62)
def compressor(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.84): ZM_ilha_pecas.compressor(p.k, 0, 0, 0)


@refaz('bobina_cabo', 1.42, 0.73, 1.43, 'bobina de madeira com cabo enrolado e calços', familia='meridiano')
def bobinaCabo(p, rng, i):
    R, cy = 0.7, 0.72
    for s in (-1, 1):
        for q in range(9):
            y0, y1 = -R + q * 2 * R / 9 + 0.004, -R + (q + 1) * 2 * R / 9 - 0.004
            pts = [(math.sqrt(max(0.0, R * R - y * y)), y) for y in [y0 + (y1 - y0) * k / 4 for k in range(5)]]
            p.prisma([(x, cy + y) for x, y in pts] + [(-x, cy + y) for x, y in pts[::-1]], 'z', s * 0.27, s * 0.315, ('PlankLight', 'LogLight')[q % 2])
        for g in (0, 90):
            with p.frame(0, cy, 0, 0, 0, g + 45): p.bloco(-0.62, -0.05, ordena(s * 0.314, s * 0.35)[0] + (0.0 if g else 0.002) * s, 0.62, 0.05, ordena(s * 0.314, s * 0.35)[1] + (0.0 if g else 0.002) * s, 'WoodDark')
        p.torno([(R + 0.002, s * 0.275), (R + 0.008, s * 0.28), (R + 0.008, s * 0.305), (R + 0.002, s * 0.31)], 'SteelGrayDark', 36, (0, cy, 0), 'z', (False, False))
        p.torno([(0.1, s * 0.34), (0.1, s * 0.362), (0.055, s * 0.362), (0.05, s * 0.3)], 'SteelGrayDark', 18, (0, cy, 0), 'z', (False, True))
        for q in range(8): paraf(p, math.cos(math.tau * q / 8) * 0.38, cy + math.sin(math.tau * q / 8) * 0.38, s * 0.315, 0.018, 'SteelGrayLight', 'z', s)
    n = 11
    perfil = []
    for q in range(n):
        z = -0.265 + (q + 0.5) * 0.53 / n
        perfil += [(0.485, z - 0.53 / n * 0.48), (0.505, z - 0.53 / n * 0.25), (0.51, z), (0.505, z + 0.53 / n * 0.25)]
    p.torno([(0.4, -0.272)] + perfil + [(0.4, 0.272)], 'Rubber', 26, (0, cy, 0), 'z')
    p.cano([(0.0, cy + 0.51, 0.1), (0.35, cy + 0.42, 0.1), (0.55, cy + 0.12, 0.09), (0.545, 0.42, 0.1)], 0.024, 'Rubber', 8, 0.2)
    p.torno([(0.026, 0.38), (0.026, 0.44)], 'Red', 8, (0.545, 0, 0.1), em='d')
    for s in (-1, 1): p.prisma([(s * 0.2, 0), (s * 0.5, 0), (s * 0.5, 0.17), (s * 0.44, 0.19), (s * 0.3, 0.09)], 'z', -0.33, 0.33, 'WoodDark')


@refaz('caixa_ferramentas', 0.48, 0.30, 0.37, 'caixa de ferramentas de aço com alça e trincos; a terceira está aberta', onde='tampo', solido=None, variantes=3, familia='meridiano')
def caixaFerramentas(p, rng, i):
    cor, escura = (('HullRed', 'BossReserved04'), ('BossReserved07', 'BossReserved02'), ('HullRed', 'BossReserved04'))[i]
    aberta = i == 2
    q4 = lambda w, d, y: [(a, y, c) for a, c in redondo(w, d, 0.012, 2)]
    p.aneis([q4(0.46, 0.2, 0.0), q4(0.47, 0.21, 0.008), q4(0.47, 0.21, 0.13), q4(0.478, 0.218, 0.135), q4(0.478, 0.218, 0.148)] + ([q4(0.45, 0.19, 0.148), q4(0.445, 0.185, 0.03)] if aberta else []), lambda a, q: escura if a >= 4 else cor, liso=False)
    p.bloco(-0.2, 0.045, 0.1035, 0.2, 0.05, 0.1085, escura, em='d')
    p.bloco(-0.2, 0.095, 0.1035, 0.2, 0.1, 0.1085, escura, em='d')
    tampa = [(-0.108, 0.0), (0.108, 0.0), (0.108, 0.025), (0.055, 0.082), (0.03, 0.088), (-0.03, 0.088), (-0.055, 0.082), (-0.108, 0.025)]
    if not aberta:
        with p.frame(0, 0.15, 0):
            p.prisma(tampa, 'x', -0.237, 0.237, cor, encolhe=0.006)
            for s in (-1, 1): p.torno([(0.013, 0.086), (0.013, 0.096)], 'SteelGrayDark', 8, (s * 0.09, 0, 0), em='d')
            p.cano([(-0.09, 0.088, 0), (-0.09, 0.132, 0), (0.09, 0.132, 0), (0.09, 0.088, 0)], 0.007, 'SteelGrayLight', 8, 0.02)
            p.cano([(-0.062, 0.132, 0), (0.062, 0.132, 0)], 0.0125, 'Rubber', 10)
    else:
        with p.frame(0, 0.153, -0.106, 0, -80):
            with p.frame(0, 0, 0.108): p.aneis([[(x, y * e, z * e) for z, y in tampa] for x, e in ((-0.237, 0.95), (-0.232, 1), (0.232, 1), (0.237, 0.95))], cor)
        p.bloco(-0.226, 0.105, -0.085, 0.226, 0.112, 0.02, 'SteelGrayDark')
        p.cano([(-0.17, 0.125, -0.05), (0.02, 0.125, -0.02)], 0.007, 'SteelGrayLight', 6)
        p.cano([(0.02, 0.125, -0.02), (0.13, 0.125, -0.003)], 0.014, 'Hazard', 8)
        p.cano([(-0.15, 0.122, 0.0), (0.08, 0.122, -0.055)], 0.009, 'SteelGrayLight', 6)
        p.torno([(0.02, 0.112), (0.02, 0.128)], 'SteelGrayLight', 6, (-0.15, 0, 0.0), liso=False)
        p.cano([(-0.16, 0.036, 0.06), (0.1, 0.13, 0.062)], 0.01, 'WoodLight', 8)
        p.bloco(0.08, 0.11, 0.045, 0.115, 0.152, 0.082, 'SteelGrayDark', 0.006)
    for x in (-0.15, 0.15):
        p.bloco(x - 0.02, 0.085, 0.105, x + 0.02, 0.135 if aberta else 0.17, 0.115, 'SteelGrayLight')
        p.bloco(x - 0.012, 0.075, 0.112, x + 0.012, 0.115, 0.12, 'SteelGrayDark', em='d')
        p.cano([(x - 0.03, 0.15, -0.109), (x + 0.03, 0.15, -0.109)], 0.007, 'SteelGrayDark', 6, em='d')
    chapaR(p, 0, 0.072, 0.105, 0.13, 0.005, 0.034, 0.006, 'WinterShade', 0.001, 1, 'd', 'z', False)


@mer('bancada_oficina', 2.20, 0.86, 1.85, tampos=[(0.9, -0.9, 0.5, -0.1, 0.36)], frente=0.8)
def bancadaOficina(p, rng, i): velha(p, rng, ZM_tundra_pecas.bancada)


@mer('escada_mao', 0.48, 0.55, 2.70, onde='parede', solido=None)
def escadaMao(p, rng, i):
    a, b = Vector((0, 0.0, 0.5)), Vector((0, 2.68, 0.045))
    for s in (-1, 1):
        x = Vector((s * 0.21, 0, 0))
        p.barra(a + x, b + x, 0.032, 0.07, 'MechaYellow')
        p.bloco(s * 0.21 - 0.028, 0, 0.45, s * 0.21 + 0.028, 0.05, 0.56, 'Rubber')
    for q in range(9):
        c = a.lerp(b, 0.08 + q * 0.105)
        p.torno([(0.016, -0.205), (0.016, 0.205)], 'MetalLight', 8, c, 'x')


@refaz('torre_luz', 1.78, 1.35, 4.64, 'torre de luz com quatro refletores, tripé, guincho e cabo', centra='', solido=[(-0.45, 0, -0.45, 0.45, 1.1, 0.45), (-0.1, 1.1, -0.1, 0.1, 4.2, 0.1)], luz=(0, 4.2, 0.6), familia='meridiano')
def torreLuz(p, rng, i):
    cor = 'MechaYellow'
    p.bloco(-0.17, 0.3, -0.17, 0.17, 0.5, 0.17, 'MetalPlateDark', 0.015)
    for k in range(4):
        a = math.radians(45 + 90 * k)
        x, z = math.sin(a), math.cos(a)
        p.barra((x * 0.14, 0.42, z * 0.14), (x * 0.82, 0.13, z * 0.82), 0.055, 0.055, cor, 0.006)
        p.barra((x * 0.08, 0.98, z * 0.08), (x * 0.52, 0.27, z * 0.52), 0.03, 0.03, 'SteelGrayDark')
        p.cano([(x * 0.82, 0.03, z * 0.82), (x * 0.82, 0.3, z * 0.82)], 0.018, 'SteelGrayLight', 8)
        p.barra((x * 0.82 - 0.05, 0.3, z * 0.82), (x * 0.82 + 0.05, 0.3, z * 0.82), 0.014, 0.014, 'SteelGrayLight', em='d')
        p.torno([(0.095, 0), (0.095, 0.012), (0.05, 0.03), (0.03, 0.05)], 'SteelGrayDark', 14, (x * 0.82, 0, z * 0.82))
    lado = lambda h0, h1, w, c: p.bloco(-w, h0, -w, w, h1, w, c, 0.008)
    lado(0.12, 1.8, 0.06, cor)
    lado(1.7, 3.06, 0.045, 'SteelGrayLight')
    lado(2.98, 4.22, 0.032, cor)
    for y, w in ((1.76, 0.075), (3.02, 0.06)):
        lado(y, y + 0.09, w, 'SteelGrayDark')
        p.torno([(0.012, w), (0.012, w + 0.05), (0.026, w + 0.052), (0.026, w + 0.066)], 'Red', 8, (0, y + 0.045, 0), 'x', em='d')
    p.bloco(-0.07, 0.98, 0.05, 0.07, 1.14, 0.09, 'SteelGrayDark', 0.006)
    for s in (-1, 1): p.torno([(0.07, s * 0.055), (0.07, s * 0.065)], 'SteelGrayDark', 14, (0, 1.06, 0.14), 'x')
    p.torno([(0.045, -0.055), (0.045, 0.055)], 'SteelGrayLight', 12, (0, 1.06, 0.14), 'x')
    for s in (-1, 1): p.bloco(s * 0.07 - 0.005, 1.0, 0.05, s * 0.07 + 0.005, 1.12, 0.16, 'SteelGrayDark')
    p.cano([(0.06, 1.06, 0.14), (0.13, 1.06, 0.14), (0.13, 0.93, 0.18), (0.2, 0.93, 0.18)], 0.009, 'SteelGrayLight', 6, em='d')
    p.cano([(0.15, 0.93, 0.18), (0.21, 0.93, 0.18)], 0.017, 'Rubber', 8, em='d')
    p.cano([(0, 1.1, 0.12), (0, 1.85, 0.085), (0, 3.0, 0.066)], 0.005, 'SteelGrayDark', 5, em='d')
    p.bloco(-0.86, 4.2, -0.035, 0.86, 4.27, 0.035, 'SteelGrayDark', 0.008)
    for s in (-1, 1): p.barra((s * 0.03, 3.95, 0), (s * 0.42, 4.21, 0), 0.022, 0.022, 'SteelGrayDark')
    for q in range(4):
        x = (q - 1.5) * 0.45
        cabecaRefletor(p, x, 4.48, 0.05, 24, 0.34, 0.27)
        p.torno([(0.016, 4.265), (0.016, 4.29)], 'SteelGrayLight', 8, (x, 0, 0.03), em='d')
        p.cano([(x, 4.44, -0.1), (x * 0.9, 4.3, -0.09), (x * 0.4, 4.25, -0.05), (0, 4.2, -0.045)], 0.007, 'Rubber', 5, em='d')
    p.cano([(0, 4.2, -0.04), (0.03, 3.6, -0.06), (0.02, 2.4, -0.075), (0.03, 1.2, -0.09), (0.12, 0.6, -0.2)], 0.009, 'Rubber', 5, em='d')
    p.bloco(0.02, 0.5, -0.24, 0.24, 0.76, -0.08, 'SteelGrayDark', 0.012)
    p.bloco(0.06, 0.55, -0.252, 0.2, 0.71, -0.238, 'Hazard', em='d')


@mer('refletor', 0.65, 0.79, 0.65, luz=(0, 0.6, 0.5))
def refletor(p, rng, i): velha(p, rng, ZM_patio.holofote)


@refaz('cone', 0.39, 0.39, 0.69, 'cone de sinalização com faixas', solido=None, familia='meridiano', variantes=2)
def cone(p, rng, i):
    q8 = lambda r, y: [(a, y, c) for a, c in redondo(r * 2, r * 2, 0.05, 2)]
    p.aneis([q8(0.185, 0), q8(0.195, 0.008), q8(0.195, 0.028), q8(0.17, 0.042), q8(0.15, 0.045)], 'Rubber')
    r = lambda y: 0.142 - (y - 0.04) * 0.178
    p.torno([(0.155, 0.043), (0.15, 0.052), (r(0.08), 0.08), (r(0.24), 0.24), (r(0.6), 0.6), (r(0.67), 0.67), (0.026, 0.688), (0.02, 0.69), (0.016, 0.66)], 'JumpOrange', 20)
    for y0, y1 in ((0.24, 0.36), (0.45, 0.53)): p.torno([(r(y0) - 0.001, y0), (r(y0) + 0.0035, y0 + 0.004), (r(y1) + 0.0035, y1 - 0.004), (r(y1) - 0.001, y1)], 'EyeWhite', 20, tampas=(False, False))
    if i: p.torno([(r(0.12) + 0.001, 0.12), (r(0.12) + 0.003, 0.125), (r(0.15) + 0.003, 0.145), (r(0.15) + 0.001, 0.15)], 'Rubber', 20, tampas=(False, False), em='d')


@mer('cavalete', 1.40, 0.54, 1.13)
def cavalete(p, rng, i):
    for s in (-1, 1):
        for z in (-1, 1): p.barra((s * 0.56, 0.0, z * 0.25), (s * 0.56, 1.0, z * 0.03), 0.05, 0.035, 'MetalPlateDark')
        p.barra((s * 0.56, 0.3, -0.18), (s * 0.56, 0.3, 0.18), 0.03, 0.03, 'MetalPlateDark')
    for z in (-1, 1):
        for y, zz in ((0.86, 0.092), (0.52, 0.166)):
            with p.frame(0, y, z * zz, 0 if z > 0 else 180, -12.4):
                n = 7
                for q in range(n):
                    a, b = -0.7 + q * 1.4 / n, -0.7 + (q + 1) * 1.4 / n
                    k = 0.05
                    pol = [(a - (k if q else 0), -0.09), (b - (k if q < n - 1 else 0), -0.09), (b + (k if q < n - 1 else 0), 0.09), (a + (k if q else 0), 0.09)]
                    p.prisma(pol, 'z', 0.006 * (q % 2), 0.028 - 0.006 * (q % 2), 'JumpOrange' if q % 2 == 0 else 'EyeWhite')
    p.torno([(0.05, 0.98), (0.06, 1.0), (0.06, 1.08), (0.03, 1.12)], 'HotSpark', 10, (0.45, 0, 0), em='g')
    p.bloco(0.38, 0.93, -0.04, 0.52, 0.99, 0.04, 'ClothBlack')


@refaz('barreira_concreto', 2.01, 0.65, 1.04, 'barreira de concreto com faixas, encaixe e alças', familia='meridiano', variantes=2)
def barreiraConcreto(p, rng, i):
    perfil = [(-0.31, 0), (0.31, 0), (0.32, 0.015), (0.32, 0.09), (0.3, 0.13), (0.15, 0.36), (0.135, 0.42), (0.098, 0.88), (0.075, 0.915), (-0.075, 0.915), (-0.098, 0.88), (-0.135, 0.42), (-0.15, 0.36), (-0.3, 0.13), (-0.32, 0.09), (-0.32, 0.015)]
    p.aneis([[(x, y * (0.985 if e else 1), z * (0.95 if e else 1)) for z, y in perfil] for x, e in ((-1.0, 1), (-0.98, 0), (0.98, 0), (1.0, 1))], 'Concrete')
    incl = lambda y: 0.135 - 0.037 * (y - 0.42) / 0.46
    for s in (-1, 1):
        for q in range(5):
            u = -0.86 + q * 0.38
            pts = [(u, 0.47), (u + 0.17, 0.47), (u + 0.3, 0.82), (u + 0.13, 0.82)]
            p.aneis([[(x, y, s * (incl(y) + e)) for x, y in pts] for e in (-0.004, 0.0035)], ('Hazard', 'Red')[i])
        for x in (-0.5, 0.5): p.bloco(x - 0.13, 0, ordena(s * 0.2, s * 0.323)[0], x + 0.13, 0.075, ordena(s * 0.2, s * 0.323)[1], 'CharLens', em='d')
        p.bloco(*ordena(s * 0.99, s * 1.0015)[:1], 0.2, -0.045, ordena(s * 0.99, s * 1.0015)[1], 0.8, 0.045, 'ConcreteDark', em='d')
    for x in (-0.55, 0.55): p.cano([(x - 0.075, 0.9, 0), (x - 0.075, 0.99, 0), (x - 0.03, 1.02, 0), (x + 0.03, 1.02, 0), (x + 0.075, 0.99, 0), (x + 0.075, 0.9, 0)], 0.0125, 'Rust', 6)


def telaArame(p, x0, x1, y0, y1, z=0.0, passo=0.2, r=0.0075):
    w, h = x1 - x0, y1 - y0
    for s in (-1, 1):
        t = -h + passo / 2
        while t < w:
            a, b = max(0.0, t), min(w, t + h)
            if b - a > 0.03:
                pts = [(a, a - t), (b, b - t)]
                pts = [(x0 + u if s > 0 else x1 - u, y0 + v, z + s * r) for u, v in pts]
                p.cano(pts, r, 'MetalLight', 3, tampas=(False, False), liso=False)
            t += passo


@refaz('cerca_tela', 3.04, 0.10, 2.31, 'módulo de cerca de tela com três postes e arame farpado; uma variante tem placa', variantes=4, familia='meridiano')
def cercaTela(p, rng, i):
    claro_ = 'SteelGrayLight'
    for x in (-1.47, 0, 1.47):
        p.torno([(0.052, 0), (0.052, 0.02), (0.031, 0.03), (0.029, 2.02), (0.036, 2.025), (0.036, 2.06), (0.016, 2.075)], claro_, 8, (x, 0, 0))
        p.bloco(x - 0.012, 2.05, -0.012, x + 0.012, 2.3, 0.012, claro_)
        for y in (0.42, 0.78, 1.42, 1.76): p.torno([(0.037, y), (0.037, y + 0.022)], 'SteelGrayDark', 8, (x, 0, 0), em='d')
    for y in (0.1, 1.08, 2.0): p.cano([(-1.5, y, 0), (1.5, y, 0)], 0.019, claro_, 6)
    telaFina(p, -1.46, 1.46, 0.1, 2.0, 0.0, 0.145, 0.0065)
    for y in (2.13, 2.205, 2.28): farpado(p, -1.5, 1.5, y, 0.0, 8)
    if i == 3:
        for s in (-1, 1):
            with p.frame(0.735, 0, 0, 0 if s > 0 else 180):
                chapaR(p, 0, 1.4, 0.014, 0.62, 0.014, 0.44, 0.03, 'EyeWhite', 0.003, 2, eixo='z', liso=False)
                p.bloco(-0.28, 1.47, 0.026, 0.28, 1.59, 0.0305, 'HullRed')
                p.texto('PERIGO', (0, 1.53, 0.033), 0.075, 'EyeWhite', em='d', largura=0.44)
                p.texto('NÃO ENTRE', (0, 1.375, 0.03), 0.06, 'Rubber', em='d', largura=0.46)
                p.bloco(-0.17, 1.26, 0.026, 0.17, 1.275, 0.0295, 'Rubber', em='d')
                parafs(p, quatro(0, 1.4, 0.028, 0.28, 0.19), 0.011, 'SteelGrayDark')


@mer('portao_tela', 3.01, 0.13, 2.30, frente=0.5)
def portaoTela(p, rng, i):
    for x in (-1.44, 1.44):
        p.bloco(x - 0.055, 0, -0.055, x + 0.055, 2.28, 0.055, 'SteelGrayDark', 0.008)
        p.bloco(x - 0.065, 2.27, -0.065, x + 0.065, 2.3, 0.065, 'MetalDark')
    for s in (-1, 1):
        a, b = sorted((s * 0.02, s * 1.35))
        for x in (a + 0.022, b - 0.022): p.bloco(x - 0.022, 0.08, -0.022, x + 0.022, 2.2, 0.022, 'JumpOrange')
        for y in (0.102, 1.1, 2.178): p.bloco(a + 0.044, y - 0.022, -0.022, b - 0.044, y + 0.022, 0.022, 'JumpOrange')
        telaArame(p, a + 0.044, b - 0.044, 0.12, 2.16)
        for y in (0.4, 1.8): p.torno([(0.02, y - 0.06), (0.02, y + 0.06)], 'MetalDark', 8, (s * 1.368, 0, 0.0))
    p.bloco(-0.12, 1.0, 0.02, 0.12, 1.06, 0.05, 'MetalLight')
    p.bloco(-0.04, 0.9, 0.028, 0.04, 1.0, 0.062, 'Brass', 0.008)
    p.bloco(0.4, 1.3, 0.02, 0.98, 1.7, 0.034, 'MechaYellow')
    p.prisma([(0.69 - 0.12, 1.4), (0.69 + 0.12, 1.4), (0.69, 1.62)], 'z', 0.03, 0.0405, 'Black')


@mer('container', 6.11, 2.46, 2.60, variantes=3)
def container(p, rng, i):
    velha(p, rng, ZM_patio.container, yaw=90, comp=6.0, cor=('AirlinerTeal', 'JumpOrange', 'SteelGrayLight')[i], portas=(0, 0), texto='MERIDIANO', letra='EyeWhite')
    semFundo(p)
    avesso = p.k.slots.index('WinterShade')
    bmesh.ops.delete(p.k.bm, geom=[f for f in p.k.bm.faces if f.material_index == avesso], context='FACES')
    dentro = p.k.slots.index('WinterShade')
    bmesh.ops.delete(p.k.bm, geom=[f for f in p.k.bm.faces if f.material_index == dentro], context='FACES_ONLY')


@mer('sinal_perigo', 0.60, 0.04, 0.52, onde='parede', solido=None, variantes=2)
def sinalPerigo(p, rng, i):
    tri = lambda f: [(-0.3 * f, 0.18 - 0.17 * f), (0.3 * f, 0.18 - 0.17 * f), (0.0, 0.18 + 0.35 * f)]
    p.prisma(tri(1.0), 'z', 0.0, 0.018, 'Black')
    p.prisma(tri(0.86), 'z', 0.012, 0.026, 'MechaYellow')
    if i == 0:
        p.prisma([(-0.016, 0.17), (0.016, 0.17), (0.03, 0.33), (-0.03, 0.33)], 'z', 0.02, 0.0335, 'Black')
        p.torno([(0.024, 0.02), (0.024, 0.0335)], 'Black', 10, (0, 0.115, 0), 'z')
    else: p.prisma([(-0.015, 0.08), (0.045, 0.23), (0.005, 0.22), (0.03, 0.36), (-0.05, 0.19), (-0.005, 0.2)], 'z', 0.02, 0.0335, 'Black')


@refaz('extintor', 0.21, 0.24, 0.68, 'extintor no suporte com mangueira, manômetro e rótulo', onde='parede', solido=None, familia='meridiano')
def extintor(p, rng, i):
    p.bloco(-0.045, 0.4, 0, 0.045, 0.62, 0.012, 'SteelGrayDark')
    p.bloco(-0.03, 0.5, 0.008, 0.03, 0.53, 0.06, 'SteelGrayDark')
    z = 0.13
    p.torno([(0.066, 0.0), (0.072, 0.008), (0.072, 0.03), (0.076, 0.035), (0.078, 0.05), (0.078, 0.44), (0.072, 0.485), (0.052, 0.52), (0.03, 0.535), (0.028, 0.555)], lambda a, q: 'Rubber' if a < 3 else 'Red', 18, (0, 0, z))
    p.folha([[(math.sin(math.radians(a)) * 0.0832, y, z + math.cos(math.radians(a)) * 0.0832) for a in range(-60, 61, 20)] for y in (0.37, 0.17)], 'EyeWhite', 0.003)
    p.folha([[(math.sin(math.radians(a)) * 0.0815, y, z + math.cos(math.radians(a)) * 0.0868) for a in range(-60, 61, 20)] for y in (0.36, 0.325)], 'BossReserved02', 0.003, em='d')
    for q in range(4): p.folha([[(math.sin(math.radians(a)) * 0.0862, y, z + math.cos(math.radians(a)) * 0.0862) for a in (-42, -14, 14, 42 - q * 9)] for y in (0.3 - q * 0.03, 0.29 - q * 0.03)], 'StoneDust', 0.002, em='d')
    argolaCano(p, (0, 0.42, z), 0.08, 0.005, 'SteelGrayDark', 'y', 16, 5)
    p.torno([(0.03, 0.55), (0.034, 0.556), (0.034, 0.585), (0.022, 0.59), (0.022, 0.61)], 'Brass', 14, (0, 0, z))
    p.prisma([(z - 0.03, 0.6), (z + 0.09, 0.612), (z + 0.1, 0.622), (z - 0.03, 0.622)], 'x', -0.014, 0.014, 'Rubber')
    p.prisma([(z - 0.03, 0.625), (z + 0.04, 0.64), (z + 0.105, 0.668), (z + 0.1, 0.678), (z - 0.03, 0.65)], 'x', -0.014, 0.014, 'Rubber')
    p.bloco(-0.016, 0.6, z - 0.035, 0.016, 0.652, z - 0.018, 'SteelGrayDark')
    p.torno([(0.02, 0.03), (0.02, 0.048), (0.015, 0.052)], 'Brass', 12, (0, 0.572, z), 'z')
    p.torno([(0.0155, 0.05), (0.015, 0.0535)], 'EyeWhite', 12, (0, 0.572, z), 'z', (False, True), em='d')
    argolaCano(p, (0.026, 0.618, z + 0.01), 0.011, 0.0025, 'Hazard', 'z', 8, 4, 'd')
    p.cano([(0.03, 0.572, z), (0.075, 0.57, z + 0.01), (0.108, 0.5, z + 0.02), (0.1, 0.32, z + 0.02), (0.093, 0.2, z + 0.01)], 0.0095, 'Rubber', 8, 0.05)
    p.cano([(0.0935, 0.22, z + 0.011), (0.092, 0.15, z + 0.008), (0.091, 0.09, z + 0.006)], [0.012, 0.015, 0.022], 'Rubber', 12)
    p.bloco(0.068, 0.29, z - 0.005, 0.114, 0.305, z + 0.035, 'SteelGrayDark', em='d')


@mer('hidrante_parede', 0.70, 0.24, 0.80, onde='parede', solido=None)
def hidranteParede(p, rng, i):
    for x0, y0, x1, y1 in ((-0.35, 0, 0.35, 0.05), (-0.35, 0.75, 0.35, 0.8), (-0.35, 0.05, -0.3, 0.75), (0.3, 0.05, 0.35, 0.75)): p.bloco(x0, y0, 0, x1, y1, 0.2, 'HullRed')
    p.bloco(-0.3, 0.05, 0.0, 0.3, 0.75, 0.02, 'CharMouth')
    p.torno([(0.23, 0.07), (0.23, 0.075), (0.23, 0.08)], 'HullRed', 18, (0, 0.38, 0), 'z')
    for q in range(3): p.torno([(0.16 + q * 0.028, 0.075), (0.175 + q * 0.028, 0.13), (0.16 + q * 0.028, 0.15), (0.145 + q * 0.028, 0.13)], 'PlasterCream', 18, (0, 0.38, 0), 'z')
    p.torno([(0.14, 0.05), (0.14, 0.13), (0.05, 0.135), (0.05, 0.16)], lambda q, s: 'HullRed' if q < 2 else 'Brass', 14, (0, 0.38, 0), 'z')
    p.cano([(-0.2, 0.7, 0.06), (-0.2, 0.62, 0.1)], 0.03, 'Brass', 8)
    p.cano([(0.18, 0.28, 0.14), (0.22, 0.14, 0.13)], [0.022, 0.012], 'Brass', 8)
    for x0, y0, x1, y1 in ((-0.345, 0.005, 0.345, 0.06), (-0.345, 0.74, 0.345, 0.795), (-0.345, 0.06, -0.29, 0.74), (0.29, 0.06, 0.345, 0.74)): p.bloco(x0, y0, 0.195, x1, y1, 0.222, 'HullRed')
    p.bloco(-0.291, 0.059, 0.2, 0.291, 0.741, 0.207, 'Glass', em='v')
    p.bloco(0.265, 0.36, 0.215, 0.3, 0.46, 0.236, 'MetalLight')


@mer('alto_falante', 0.32, 0.43, 0.32, onde='parede', solido=None)
def altoFalante(p, rng, i):
    p.bloco(-0.05, 0.1, 0, 0.05, 0.26, 0.02, 'MetalDark')
    p.cano([(0, 0.18, 0.01), (0, 0.18, 0.12)], 0.016, 'MetalDark', 8)
    with p.frame(0, 0.17, 0.2, 0, 8):
        p.torno([(0.05, -0.12), (0.065, -0.1), (0.065, 0.0), (0.045, 0.02), (0.07, 0.08), (0.155, 0.19), (0.16, 0.205), (0.145, 0.205), (0.055, 0.08), (0.02, 0.05)], lambda q, s: 'SteelGrayDark' if q < 3 else 'KhakiLight' if q < 6 else 'KhakiDark', 16, eixo='z')
        p.torno([(0.035, 0.05), (0.03, 0.14), (0.012, 0.155)], 'KhakiLight', 12, eixo='z')


@mer('antena', 1.29, 1.21, 4.40, solido=[(-0.14, 0, -0.14, 0.14, 4.2, 0.14)])
def antena(p, rng, i):
    topo = 3.5
    for k in range(3):
        a = math.tau * k / 3
        c, s = math.cos(a), math.sin(a)
        p.cano([(c * 0.62, 0.03, s * 0.62), (c * 0.06, 1.3, s * 0.06)], 0.024, 'MetalPlateDark', 6)
        p.torno([(0.07, 0), (0.07, 0.03)], 'MetalDark', 8, (c * 0.62, 0, s * 0.62))
        p.cano([(c * 0.34, 0.66, s * 0.34), (0, 0.66, 0)], 0.014, 'MetalPlateDark', 5)
    p.cano([(0, 0, 0), (0, topo * 0.6, 0)], 0.045, 'JumpOrange', 10)
    p.cano([(0, topo * 0.58, 0), (0, topo, 0)], 0.034, 'EyeWhite', 10)
    p.cano([(0, topo - 0.02, 0), (0, 4.4, 0)], [0.016, 0.007], 'MetalLight', 6)
    for y, l, g in ((3.35, 0.6, 0), (3.0, 0.5, 90)):
        with p.frame(0, y, 0, g):
            p.cano([(-l, 0, 0), (l, 0, 0)], 0.014, 'SteelGrayLight', 6)
            for q in range(5): p.cano([(-l + 0.04 + q * (l * 2 - 0.08) / 4, 0, -0.26 + q * 0.03), (-l + 0.04 + q * (l * 2 - 0.08) / 4, 0, 0.26 - q * 0.03)], 0.009, 'MetalLight', 5)
    with p.frame(0, 2.45, 0.05, 0, -12): p.torno([(0.05, 0.0), (0.2, 0.05), (0.31, 0.16), (0.3, 0.17), (0.18, 0.075), (0.02, 0.04)], 'EyeWhite', 16, eixo='z')
    p.cano([(0, 2.46, 0.08), (0, 2.53, 0.36)], 0.012, 'MetalDark', 6)
    p.bola((0, 2.53, 0.36), 0.032, 'HullRed', 1)
    p.bloco(-0.1, 1.4, 0.035, 0.1, 1.68, 0.14, 'SteelGrayDark', 0.01)
    p.torno([(0.02, 4.34), (0.03, 4.37), (0.015, 4.4)], 'LightBladeRed', 8, em='g')


@mer('radio_mesa', 0.96, 0.65, 0.40, onde='tampo')
def radioMesa(p, rng, i): ZM_ilha_pecas.radio_mesa(p.k, p.g, 0, 0, 0)


@mer('radio_mochila', 0.39, 0.32, 1.10, onde='tampo')
def radioMochila(p, rng, i):
    p.bloco(-0.17, 0, -0.1, 0.17, 0.42, 0.1, 'ClothOlive', 0.02)
    p.bloco(-0.15, 0.24, 0.09, 0.15, 0.4, 0.114, 'OliveDark', 0.007)
    for q in range(3): p.torno([(0.02, 0.11), (0.017, 0.135)], 'ClothBlack', 10, (-0.1 + q * 0.055, 0.285, 0), 'z')
    p.bloco(0.045, 0.265, 0.108, 0.13, 0.31, 0.122, 'HotSpark', em='g')
    p.bloco(-0.12, 0.05, 0.09, 0.12, 0.2, 0.13, 'OliveDark', 0.012)
    for s in (-1, 1):
        p.cano([(s * 0.1, 0.4, -0.09), (s * 0.115, 0.36, -0.16), (s * 0.12, 0.14, -0.15), (s * 0.1, 0.06, -0.09)], 0.016, 'KhakiDark', 5)
        p.bloco(s * 0.13 - 0.018, 0.405, -0.1, s * 0.13 + 0.018, 0.432, 0.105, 'KhakiDark')
    p.torno([(0.018, 0.41), (0.018, 0.46)], 'ClothBlack', 8, (-0.1, 0, 0))
    p.cano([(-0.1, 0.45, 0), (-0.1, 1.1, 0)], [0.007, 0.004], 'MetalDark', 6)
    p.cano([(0.15, 0.38, 0.06), (0.21, 0.32, 0.08), (0.2, 0.12, 0.09), (0.19, 0.1, 0.05)], 0.008, 'ClothBlack', 5)
    p.bloco(0.165, 0.18, -0.03, 0.2, 0.38, 0.03, 'ClothBlack', 0.01)
    for y in (0.18, 0.34): p.bloco(0.165, y, -0.034, 0.22, y + 0.045, 0.034, 'ClothBlack', 0.01)


@mer('sacos_areia', 2.03, 0.34, 0.54, variantes=2)
def sacosAreia(p, rng, i): velha(p, rng, ZM_patio.sacos_areia, pontos=((-1, 0, 0), (1, 0, 0)), fileiras=4)


arcoSacos = [(math.sin(math.radians(a)) * 1.3, 0, -math.cos(math.radians(a)) * -1.3) for a in (-52, -17.3, 17.3, 52)]


@mer('sacos_areia_curva', 2.18, 0.72, 0.54, solido=[(-1.09, 0, -0.36, -0.6, 0.5, 0.15), (0.6, 0, -0.36, 1.09, 0.5, 0.15), (-0.7, 0, 0.0, 0.7, 0.5, 0.36)])
def sacosAreiaCurva(p, rng, i): velha(p, rng, ZM_patio.sacos_areia, pontos=arcoSacos)


def caixote(p, w, h, d, cor='ClothOlive', tinta='KhakiLight', texto=''):
    p.bloco(-w / 2, 0.03, -d / 2, w / 2, h * 0.74, d / 2, cor, 0.008)
    p.bloco(-w / 2 - 0.008, h * 0.74, -d / 2 - 0.008, w / 2 + 0.008, h, d / 2 + 0.008, cor, 0.01)
    for s in (-1, 1):
        p.bloco(s * w * 0.32 - 0.035, 0, -d / 2 - 0.012, s * w * 0.32 + 0.035, h * 0.72, d / 2 + 0.012, 'OliveDark')
        p.bloco(s * w * 0.32 - 0.02, h * 0.62, d / 2 + 0.006, s * w * 0.32 + 0.02, h * 0.84, d / 2 + 0.024, 'MetalLight')
        p.cano([(s * (w / 2 - 0.004), h * 0.5, -d * 0.2), (s * (w / 2 + 0.03), h * 0.44, -d * 0.16), (s * (w / 2 + 0.03), h * 0.44, d * 0.16), (s * (w / 2 - 0.004), h * 0.5, d * 0.2)], 0.011, 'KhakiDark', 5)
    if texto: p.texto(texto, (0, h * 0.4, d / 2 + 0.0065), h * 0.2, tinta, largura=w * 0.46)


@mer('caixa_municao', 0.42, 0.19, 0.27, onde='tampo')
def caixaMunicao(p, rng, i):
    p.bloco(-0.19, 0, -0.085, 0.19, 0.19, 0.085, 'ClothOlive', 0.008)
    p.bloco(-0.2, 0.185, -0.095, 0.2, 0.225, 0.095, 'ClothOlive', 0.01)
    p.cano([(-0.09, 0.22, 0), (-0.09, 0.26, 0), (0.09, 0.26, 0), (0.09, 0.22, 0)], 0.009, 'OliveDark', 6, 0.02)
    p.bloco(-0.215, 0.09, -0.03, -0.185, 0.2, 0.03, 'MetalDark')
    p.bloco(-0.14, 0.11, 0.075, 0.14, 0.135, 0.0915, 'MechaYellow')
    p.texto('7,62', (0, 0.06, 0.0915), 0.05, 'KhakiLight', largura=0.2)


@mer('caixas_militares', 1.24, 0.64, 1.04, variantes=2)
def caixasMilitares(p, rng, i):
    caixote(p, 1.15, 0.38, 0.6, texto='MERIDIANO')
    with p.frame(-0.1, 0.38, 0, 4): caixote(p, 0.95, 0.36, 0.5, 'KhakiDark', 'OliveDark', 'LOTE 14')
    with p.frame(0.12 - 0.3 * i, 0.74, -0.02, -11 + 20 * i): caixote(p, 0.6, 0.3, 0.4, ('ClothOlive', 'KhakiDark')[i], ('KhakiLight', 'OliveDark')[i])


def fuzil(p):
    p.cano([(0, 0.36, 0), (0, 1.02, 0)], 0.011, 'MetalDark', 6)
    p.bloco(-0.016, 0.34, -0.03, 0.016, 0.6, 0.022, 'MetalDark', 0.006)
    p.bloco(-0.02, 0.56, -0.026, 0.02, 0.82, 0.022, 'WoodDark', 0.007)
    p.prisma([(0.0, 0.0), (0.1, 0.015), (0.045, 0.34), (-0.02, 0.36), (-0.026, 0.28)], 'x', -0.018, 0.018, 'WoodDark')
    p.prisma([(0.02, 0.44), (0.1, 0.4), (0.13, 0.46), (0.02, 0.51)], 'x', -0.013, 0.013, 'MetalDark')
    p.prisma([(0.02, 0.33), (0.09, 0.27), (0.1, 0.31), (0.02, 0.38)], 'x', -0.012, 0.012, 'WoodDark')
    p.bloco(-0.004, 0.96, 0.008, 0.004, 1.0, 0.03, 'MetalDark')


@mer('arara_fuzis', 1.47, 0.48, 1.25, frente=0.7)
def araraFuzis(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.7 - 0.035, 0.05, -0.2, s * 0.7 + 0.035, 1.25, -0.13, 'OliveDark', 0.008)
        p.bloco(s * 0.7 - 0.035, 0, -0.24, s * 0.7 + 0.035, 0.06, 0.24, 'OliveDark', 0.008)
    p.bloco(-0.7, 0.05, -0.18, 0.7, 0.12, 0.2, 'ClothOlive', 0.008)
    p.bloco(-0.7, 0.98, -0.18, 0.7, 1.05, -0.05, 'ClothOlive', 0.008)
    p.bloco(-0.7, 0.5, -0.185, 0.7, 0.56, -0.15, 'ClothOlive')
    p.bloco(-0.3, 1.12, -0.19, 0.3, 1.24, -0.16, 'MechaYellow')
    p.bloco(-0.67, 1.16, -0.18, 0.67, 1.2, -0.15, 'OliveDark')
    for q in range(6):
        x = -0.55 + q * 0.22
        if q == 4: continue
        with p.frame(x, 0.115, 0.06, 0, -6): fuzil(p)
        for s in (-1, 1): p.bloco(x + s * 0.04 - 0.01, 1.0, -0.06, x + s * 0.04 + 0.01, 1.035, 0.0, 'MetalDark')


@mer('mesa_mapa_mer', 2.20, 1.30, 1.12, frente=0.7)
def mesaMapa(p, rng, i):
    p.bloco(-1.0, 0.08, -0.55, 1.0, 0.72, 0.55, 'LabTeal', 0.012)
    p.bloco(-0.95, 0, -0.5, 0.95, 0.09, 0.5, 'MetalDark')
    for q in range(4): p.bloco(-0.93 + q * 0.47, 0.16, 0.54, -0.5 + q * 0.47, 0.66, 0.562, 'AirlinerTeal', 0.006)
    p.bloco(-1.08, 0.72, -0.63, 1.08, 0.78, 0.63, 'WoodLight', 0.012)
    for x0, z0, x1, z1 in ((-1.1, -0.65, 1.1, -0.57), (-1.1, 0.57, 1.1, 0.65), (-1.1, -0.57, -1.02, 0.57), (1.02, -0.57, 1.1, 0.57)): p.bloco(x0, 0.73, z0, x1, 0.86, z1, 'WoodDark')
    n, m = 14, 8
    def alto(a, b):
        u, v = -1.02 + a * 2.04 / n, -0.57 + b * 1.14 / m
        d = math.hypot(u / 0.85, v / 0.45)
        return 0.79 + 0.2 * min(1, max(0, d - 0.55) * 1.9) * (0.72 + 0.42 * math.sin(u * 7 + 1) * math.cos(v * 8 + 0.6))
    em = p.k
    g = [[em.vert((-1.02 + a * 2.04 / n, alto(a, b), -0.57 + b * 1.14 / m)) for b in range(m + 1)] for a in range(n + 1)]
    for a in range(n):
        for b in range(m):
            y = (alto(a, b) + alto(a + 1, b + 1)) / 2
            for tri in ((g[a][b], g[a][b + 1], g[a + 1][b + 1]), (g[a][b], g[a + 1][b + 1], g[a + 1][b])):
                f = em.bm.faces.new(tri)
                f.normal_update()
                if f.normal.y < 0: f.normal_flip()
                f.material_index = em.slot('LumeTeal' if y < 0.797 else 'CavernMoss' if y < 0.85 else 'CavernRock' if y < 0.92 else 'CavernRockLight')
    borda = [(a, 0) for a in range(n + 1)] + [(n, b) for b in range(1, m + 1)] + [(a, m) for a in range(n - 1, -1, -1)] + [(0, b) for b in range(m - 1, -1, -1)]
    lado = lambda a, b: (-1.02 + a * 2.04 / n, -0.57 + b * 1.14 / m)
    for (a, b), (a1, b1) in zip(borda, borda[1:]):
        (x, z), (x1, z1) = lado(a, b), lado(a1, b1)
        f = em.bm.faces.new([em.vert(q) for q in ((x, alto(a, b), z), (x1, alto(a1, b1), z1), (x1, 0.775, z1), (x, 0.775, z))])
        f.normal_update()
        if f.normal.x * (x + x1) + f.normal.z * (z + z1) < 0: f.normal_flip()
        f.material_index = em.slot('CavernRockDark')
    for x, z, c, h in ((-0.5, 0.05, 'JumpOrange', 0.2), (0.25, -0.18, 'JumpOrange', 0.2), (0.62, 0.22, 'HullRed', 0.24), (-0.1, 0.3, 'EyeWhite', 0.2)):
        p.cano([(x, 0.79, z), (x, 0.88 + h, z)], 0.006, 'MetalLight', 5)
        p.prisma([(x, 0.8 + h), (x + 0.1, 0.835 + h), (x, 0.87 + h)], 'z', z - 0.004, z + 0.004, c)
    p.torno([(0.05, 0.79), (0.05, 0.93), (0.03, 0.95)], 'EyeWhite', 10, (0.05, 0, 0.08))


@mer('barricada', 2.00, 0.88, 1.13)
def barricada(p, rng, i):
    for x in (-0.72, 0.72):
        for s in (-1, 1): p.barra((x, 0.03, s * 0.4), (x + 0.004 * s, 1.1, -s * 0.34), 0.09, 0.09, 'WoodDark')
    p.barra((-1.0, 0.56, 0), (1.0, 0.56, 0), 0.12, 0.12, 'PlankDark')
    p.barra((-0.9, 0.16, 0.33), (0.9, 0.16, 0.33), 0.05, 0.12, 'PlankLight')
    voltas = 9
    pts = []
    for q in range(voltas * 8 + 1):
        a = math.tau * q / 8
        pts.append((-0.95 + 1.9 * q / (voltas * 8), 0.72 + math.sin(a) * 0.24, math.cos(a) * 0.24))
    p.cano(pts, 0.012, 'MetalLight', 4, liso=False)
    for q in range(3, len(pts), 4):
        c = Vector(pts[q])
        p.barra(c - Vector((0.04, 0.03, 0)), c + Vector((0.04, 0.03, 0)), 0.014, 0.014, 'MetalLight')


@mer('holofote', 1.02, 0.91, 1.58, luz=(0, 1.2, 0.8))
def holofote(p, rng, i):
    for k in range(3):
        a = math.tau * k / 3 + math.pi / 2
        c, s = math.cos(a), math.sin(a)
        p.barra((c * 0.52, 0.04, s * 0.52), (c * 0.05, 0.74, s * 0.05), 0.05, 0.05, 'OliveDark')
        p.torno([(0.06, 0), (0.06, 0.035)], 'MetalDark', 8, (c * 0.52, 0, s * 0.52))
    p.torno([(0.09, 0.66), (0.09, 0.8), (0.13, 0.8), (0.13, 0.84)], 'OliveDark', 12)
    p.cano([(-0.37, 1.2, 0), (-0.37, 0.86, 0), (0.37, 0.86, 0), (0.37, 1.2, 0)], 0.03, 'OliveDark', 8, 0.05)
    with p.frame(0, 1.18, 0, 0, -14):
        p.torno([(0.1, -0.32), (0.2, -0.28), (0.3, -0.12), (0.32, 0.18), (0.345, 0.18), (0.345, 0.24), (0.3, 0.24), (0.29, 0.19)], 'ClothOlive', 18, eixo='z')
        p.torno([(0.295, 0.16), (0.295, 0.2)], 'Flash', 18, eixo='z', em='g')
        for q in range(3): p.torno([(0.265 + q * 0.02, -0.2 + q * 0.06), (0.305 + q * 0.012, -0.17 + q * 0.06)], 'OliveDark', 18, eixo='z')
        for q in (-1, 0, 1): p.bloco(q * 0.14 - 0.006, -0.3 + abs(q) * 0.03, 0.21, q * 0.14 + 0.006, 0.3 - abs(q) * 0.03, 0.228, 'MetalDark')
        for s in (-1, 1): p.torno([(0.05, s * 0.36 - 0.03), (0.05, s * 0.36 + 0.03)], 'MetalDark', 10, eixo='x')


@mer('tenda_campanha', 3.23, 4.19, 2.98, solido=[(-1.55, 0, -2.0, -1.45, 2.05, 2.0), (1.45, 0, -2.0, 1.55, 2.05, 2.0), (-1.5, 0, -2.05, 1.5, 2.4, -1.95), (-1.5, 0, 1.95, -0.78, 2.4, 2.05), (0.78, 0, 1.95, 1.5, 2.4, 2.05), (-0.5, 2.7, -2.0, 0.5, 2.95, 2.0)], frente=0.8)
def tendaCampanha(p, rng, i):
    beira, cume, b = 2.05, 2.95, 2.0
    alt = lambda x: cume - abs(x) * (cume - beira) / 1.55
    cor, dentro = 'ClothOlive', 'OliveLight'
    zs = [-b + q * b / 4 for q in range(9)]
    for s in (-1, 1):
        fila = [[(s * x, alt(x) - 0.03 * math.sin(math.pi * x / 1.6) * (0.4 + 0.6 * (q % 2)), z * 1.03) for q, z in enumerate(zs)] for x in (0.0, 0.52, 1.05, 1.6)]
        if s < 0: fila = [l[::-1] for l in fila]
        faces = p.folha(fila, cor, 0.03, avesso=dentro)
        p.barra((s * 1.6, alt(1.6) - 0.05, -b), (s * 1.6, alt(1.6) - 0.05, b), 0.02, 0.13, 'OliveDark')
        parede = [[(s * (1.5 + 0.025 * (q % 2)), y, z) for q, z in enumerate(zs)] for y in (0.0, 1.0, 2.04)]
        if s < 0: parede = [l[::-1] for l in parede]
        p.folha(parede, cor, 0.03, avesso=dentro)
        for z in (-1.0, 1.0): p.bloco(min(s * 1.51, s * 1.545), 0.9, z - 0.35, max(s * 1.51, s * 1.545), 1.5, z + 0.35, 'OliveDark', 0.007)
    for z, sinal in ((-b, -1), (b, 1)):
        z0, z1 = sorted((z, z - sinal * 0.035))
        if sinal < 0: p.prisma([(-1.5, 0), (1.5, 0), (1.5, alt(1.5) - 0.02), (0, cume - 0.03), (-1.5, alt(1.5) - 0.02)], 'z', z0, z1, cor)
        else:
            p.prisma([(-0.78, 2.42), (0.78, 2.42), (0.78, alt(0.78) - 0.02), (0, cume - 0.03), (-0.78, alt(0.78) - 0.02)], 'z', z0, z1, cor)
            for s in (-1, 1):
                p.prisma([(s * 0.78, 0), (s * 1.5, 0), (s * 1.5, alt(1.5) - 0.02), (s * 0.78, alt(0.78) - 0.02)], 'z', z0, z1, cor)
                p.cano([(s * 0.86, 0.12, b + 0.03), (s * 0.88, 1.2, b + 0.045), (s * 0.86, 2.36, b + 0.03)], [0.055, 0.075, 0.055], 'OliveLight', 8)
                for y in (0.7, 1.7): p.torno([(0.084, y - 0.025), (0.084, y + 0.025)], 'KhakiDark', 8, (s * 0.88, 0, b + 0.043))
        for s in (-1, 1): p.cano([(s * 0.76, 0, z - sinal * 0.07), (s * 0.76, alt(0.76) - 0.05, z - sinal * 0.07)], 0.025, 'MetalLight', 8)
        for s in (-1, 1): p.cano([(s * 1.44, 0, z - sinal * 0.07), (s * 1.44, 2.0, z - sinal * 0.07)], 0.025, 'MetalLight', 8)
    p.cano([(0, cume - 0.055, -b + 0.04), (0, cume - 0.055, b - 0.04)], 0.025, 'MetalLight', 8)
    for z in (-1.0, 1.0):
        for s in (-1, 1): p.cano([(0, cume - 0.07, z), (s * 1.45, alt(1.45) - 0.09, z)], 0.02, 'MetalLight', 6)
    p.bloco(-0.3, 2.5, b - 0.004, 0.3, 2.74, b + 0.014, 'EyeWhite')
    with p.frame(0, 2.62, 0): marca_meridiano(p, 0.085, b + 0.008, b + 0.021, 'LabTeal', 'JumpOrange')


familias = dict(
    maquinas=['gerador', 'painel_eletrico', 'tanque_diesel', 'compressor', 'bomba', 'guincho', 'bancada_oficina', 'tubo_reto', 'tubo_curva', 'tubo_valvula', 'tambor', 'tambores_pallet', 'pallet_sacos', 'broca_reserva', 'bobina_cabo', 'caixa_disjuntor', 'caixa_ferramentas'],
    patio=['container', 'empilhadeira', 'vagonete_mer', 'trilho_mer', 'torre_luz', 'antena', 'cerca_tela', 'portao_tela', 'barreira_concreto', 'cavalete', 'cone', 'refletor', 'escada_mao', 'sinal_perigo', 'extintor', 'hidrante_parede', 'alto_falante', 'radio_mesa', 'radio_mochila'],
    militar=['tenda_campanha', 'mesa_mapa_mer', 'arara_fuzis', 'caixas_militares', 'caixa_municao', 'sacos_areia', 'sacos_areia_curva', 'barricada', 'holofote'])

if __name__ == '__main__': oficina(__file__, familias)
