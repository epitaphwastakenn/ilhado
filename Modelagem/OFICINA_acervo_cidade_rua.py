from OFICINA_acervo_cidade_kit import *


@cid('poste_luz', 0.49, 3.19, 5.50, 'poste de rua, braço para +z; luz em luz=', solido=[(-0.13, 0, -0.13, 0.13, 5.4, 0.13)], pegada=(-0.25, 0, -0.25, 0.25, 5.4, 0.25), fora=True, luz=(0, 5.2, 1.35), variantes=2)
def posteLuz(p, rng, i):
    cor = ('PaintGreen', 'SteelGrayDark')[i]
    p.torno([(0.2, 0), (0.2, 0.05), (0.15, 0.08), (0.13, 0.5), (0.15, 0.54), (0.15, 0.6), (0.085, 0.66)], cor, 12)
    p.cano([(0, 0.6, 0), (0, 5.3, 0)], [0.075, 0.05], cor, 10)
    p.torno([(0.06, 5.28), (0.075, 5.33), (0.05, 5.42), (0.01, 5.5)], cor, 10)
    p.cano([(0, 4.85, 0), (0, 5.36, 0.5), (0, 5.4, 1.1)], 0.032, cor, 8, 0.35)
    p.cano([(0, 4.4, 0), (0, 4.95, 0.35), (0, 5.36, 0.62)], 0.014, cor, 6, 0.2, em='d')
    p.bloco(-0.07, 0.15, 0.12, 0.07, 0.4, 0.155, cor, 0.008, em='d')
    p.torno([(0.06, 3.2), (0.064, 3.23), (0.06, 3.26)], 'MetalLight', 10, em='d')
    p.torno([(0.05, 5.46), (0.09, 5.43), (0.12, 5.37), (0.24, 5.3), (0.25, 5.27), (0.22, 5.28)], cor, 16, (0, 0, 1.35))
    p.torno([(0.17, 5.29), (0.16, 5.22), (0.1, 5.16), (0.02, 5.14)], 'HotSpark', 14, (0, 0, 1.35), em='g')


def caixaFoco(p, x, y, z, cores, aceso, r=0.095, cor='MechaYellow'):
    n = len(cores)
    alto = n * 0.27 + 0.06
    with p.frame(x, y, z):
        p.bloco(-0.15, 0, -0.1, 0.15, alto, 0.1, 'ClothBlack', 0.02)
        p.bloco(-0.2, -0.04, -0.03, 0.2, alto + 0.04, -0.005, cor, 0.008)
        for q, c in enumerate(cores):
            yy = alto - 0.165 - q * 0.27
            p.torno([(r, 0.098), (r * 0.98, 0.112), (r * 0.6, 0.124)], c if q == aceso else {'LightBladeRed': 'CharMouth', 'HotSpark': 'Ichor', 'LightBladeGreen': 'PineDark'}[c], 12, (0, yy, 0), 'z', em='g' if q == aceso else 'd')
            aba = [[(math.cos(math.radians(a)) * r * 1.16, yy + math.sin(math.radians(a)) * r * 1.16, z0 + (0 if z0 < 0.15 else (abs(a - 90) / 110) * -0.07)) for a in range(-20, 201, 20)] for z0 in (0.095, 0.25)]
            p.folha(aba, 'ClothBlack', 0.008, em='d')


@cid('semaforo', 5.60, 0.83, 4.99, 'semáforo com braço para +x; foco virado para +z', solido=[(-0.12, 0, -0.12, 0.12, 4.6, 0.12)], pegada=(-0.25, 0, -0.25, 0.25, 4.9, 0.35), fora=True, variantes=2, luz=(2.6, 4.4, 0.5))
def semaforo(p, rng, i):
    p.torno([(0.17, 0), (0.17, 0.04), (0.11, 0.09), (0.085, 0.14)], 'SteelGrayDark', 12)
    p.cano([(0, 0.1, 0), (0, 4.5, 0), (0.7, 4.85, 0), (2.62, 4.95, 0)], [0.075, 0.07, 0.05, 0.04], 'SteelGrayDark', 10, 0.4)
    trio = ('LightBladeRed', 'HotSpark', 'LightBladeGreen')
    p.cano([(2.6, 4.96, 0), (2.6, 4.72, 0)], 0.025, 'SteelGrayDark', 8, em='d')
    caixaFoco(p, 2.6, 3.92, 0, trio, (0, 2)[i])
    caixaFoco(p, 0, 2.5, 0.17, trio, (0, 2)[i])
    for y in (2.65, 3.2): p.bloco(-0.05, y, 0.03, 0.05, y + 0.05, 0.1, 'SteelGrayDark', em='d')
    p.bloco(-0.09, 1.05, 0.055, 0.09, 1.38, 0.13, 'MechaYellow', 0.012, em='d')
    p.torno([(0.035, 0.128), (0.03, 0.145)], claro, 12, (0, 1.15, 0), 'z', em='d')
    p.texto('PARE', (0, 1.3, 0.1355), 0.045, 'ClothBlack', em='d')


@cid('orelhao', 1.07, 1.03, 2.18, 'telefone público de concha; entra por +z', solido=[(-0.08, 0, -0.3, 0.08, 2.0, -0.1), (-0.5, 1.2, -0.5, 0.5, 2.15, -0.25)], frente=0.7, fora=True, variantes=2)
def orelhao(p, rng, i):
    cor, dentro = (('JumpOrange', 'PlasterOchre'), ('ClothBlue', 'PlasterSky'))[i]
    p.torno([(0.15, 0), (0.15, 0.03), (0.07, 0.07)], 'MetalDark', 12, (0, 0, -0.2))
    p.cano([(0, 0, -0.2), (0, 1.6, -0.2)], 0.05, 'SteelGrayLight', 10)
    n, m = 9, 14
    linhas = []
    for q in range(n + 1):
        t = q / n
        fi = math.radians(-32 + 122 * t)
        y = 1.5 + math.sin(fi) * 0.66
        r = math.cos(fi) * 0.53 + 0.004
        abre = 124 if t < 0.62 else 124 + 56 * ((t - 0.62) / 0.38) ** 0.7
        linhas.append([(math.sin(math.radians(a)) * r, y, -math.cos(math.radians(a)) * r * 1.02 + 0.03) for a in [(-abre + 2 * abre * s / m) for s in range(m + 1)]])
    p.folha(linhas, cor, 0.03, avesso=dentro)
    frente = [l[0] for l in linhas] + [l[-1] for l in reversed(linhas[:-1])]
    p.cano([(x, y, z) for x, y, z in frente], 0.018, dentro, 6)
    p.bloco(-0.15, 1.12, -0.33, 0.15, 1.66, -0.14, 'SteelGrayDark', 0.02)
    p.bloco(-0.13, 1.32, -0.145, 0.13, 1.63, -0.125, 'ClothNavy', 0.008, em='d')
    for a in range(3):
        for c in range(4): p.bloco(0.02 + a * 0.032, 1.36 + c * 0.034, -0.127, 0.044 + a * 0.032, 1.384 + c * 0.034, -0.117, claro, em='d')
    p.bloco(-0.03, 1.55, -0.127, 0.1, 1.6, -0.119, 'ToxicDark', em='d')
    for y in (1.38, 1.58): p.torno([(0.032, -0.125), (0.034, -0.09), (0.028, -0.075)], 'ClothBlack', 10, (-0.08, y, 0), 'z', em='d')
    p.bloco(-0.1, 1.38, -0.083, -0.06, 1.58, -0.05, 'ClothBlack', 0.01, em='d')
    p.cano([(-0.08, 1.36, -0.08), (-0.1, 1.05, -0.02), (0.02, 0.98, -0.05), (0.03, 1.13, -0.15)], 0.008, inox, 6, 0.08, em='d')
    p.bloco(-0.17, 1.09, -0.2, 0.17, 1.115, 0.0, 'SteelGrayDark', 0.006)


@cid('banco_cidade', 1.64, 0.63, 0.89, 'banco de praça de ripa e ferro', frente=0.5, fora=True, variantes=2)
def bancoCidade(p, rng, i):
    ferro_, ripa = (('PaintGreen', 'WoodLight'), ('ClothBlack', 'PlasterWhite'))[i]
    for x in (-0.72, 0.72):
        p.cano([(x, 0.02, 0.27), (x, 0.4, 0.22), (x, 0.42, -0.14), (x, 0.88, -0.3)], 0.024, ferro_, 8, 0.07)
        p.cano([(x, 0.4, -0.08), (x, 0.02, -0.28)], 0.024, ferro_, 8)
        p.cano([(x, 0.4, 0.2), (x, 0.63, 0.24), (x, 0.64, -0.2)], 0.018, ferro_, 8, 0.08)
        for z in (0.27, -0.28): p.torno([(0.04, 0), (0.035, 0.03)], ferro_, 8, (x, 0, z))
    for q in range(4): p.bloco(-0.82, 0.43, -0.12 + q * 0.093, 0.82, 0.462, -0.04 + q * 0.093, ripa, 0.007)
    for q in range(3):
        y = 0.56 + q * 0.115
        p.barra((-0.82, y, -0.178 - q * 0.039), (0.82, y, -0.178 - q * 0.039), 0.028, 0.085, ripa, 0.007, giro=0)


@cid('lixeira_rua', 0.43, 0.45, 1.15, 'lixeira de calçada em poste', fora=True, variantes=3)
def lixeiraRua(p, rng, i):
    cor = ('JumpOrange', 'PaintGreen', 'ClothBlue')[i]
    p.torno([(0.08, 0), (0.08, 0.025), (0.035, 0.05)], 'MetalDark', 10, (0, 0, -0.2))
    p.cano([(0, 0, -0.2), (0, 1.12, -0.2)], 0.028, 'SteelGrayDark', 8)
    p.torno([(0.032, 1.1), (0.036, 1.13), (0.01, 1.15)], 'SteelGrayDark', 8, (0, 0, -0.2))
    linhas = [[(u, y, v) for u, v in redondo(w, d, 0.06, 3)] for w, d, y in ((0.32, 0.24, 0.42), (0.35, 0.26, 0.45), (0.4, 0.31, 0.95), (0.43, 0.34, 0.96), (0.43, 0.34, 1.0), (0.37, 0.28, 1.0), (0.34, 0.24, 0.6))]
    p.aneis(linhas, lambda q, s: 'ClothBlack' if q > 4 else cor, liso=True)
    for y in (0.55, 0.88): p.bloco(-0.05, y, -0.2, 0.05, y + 0.035, -0.12, 'SteelGrayDark', em='d')
    p.bloco(-0.09, 0.66, 0.135, 0.09, 0.8, 0.154, claro, 0.006, em='d')
    p.texto('LIXO', (0, 0.73, 0.16), 0.055, cor, em='d')
    p.bola((0.05, 0.94, 0.02), (0.09, 0.07, 0.08), 'Paper', 0, treme=0.2)
    p.torno([(0.03, 0.9), (0.03, 1.03)], 'ClothRed', 8, (-0.09, 0, -0.02))


@cid('hidrante', 0.42, 0.39, 0.76, 'hidrante de calçada', fora=True, variantes=2)
def hidrante(p, rng, i):
    cor, tampa = (('ClothRed', 'EyeWhite'), ('MechaYellow', 'ClothRed'))[i]
    p.torno([(0.17, 0), (0.17, 0.035), (0.115, 0.045), (0.105, 0.09), (0.105, 0.52), (0.14, 0.53), (0.14, 0.565), (0.115, 0.575), (0.105, 0.64), (0.06, 0.7), (0.03, 0.715)], lambda q, s: tampa if q > 6 else cor, 14)
    p.torno([(0.03, 0.71), (0.03, 0.755)], cor, 5)
    for a in range(6): p.torno([(0.014, 0.03), (0.012, 0.055)], 'MetalDark', 6, (math.cos(a * math.pi / 3) * 0.145, 0, math.sin(a * math.pi / 3) * 0.145), em='d')
    for s, r, y in ((-1, 0.05, 0.42), (1, 0.05, 0.42)):
        p.torno([(r, s * 0.09), (r, s * 0.15), (r + 0.016, s * 0.152), (r + 0.016, s * 0.185), (0.022, s * 0.187), (0.02, s * 0.21)], lambda q, w: tampa if q > 1 else cor, 10, (0, y, 0), 'x')
    p.torno([(0.066, 0.09), (0.066, 0.145), (0.085, 0.147), (0.085, 0.185), (0.025, 0.187), (0.022, 0.215)], lambda q, w: tampa if q > 1 else cor, 12, (0, 0.36, 0), 'z')
    p.cano([(0.06, 0.4, 0.18), (0.1, 0.52, 0.15), (0.09, 0.56, 0.1)], 0.006, 'MetalLight', 5, em='d')


def coqueiro(p, x, y, z, h, seed, inclina=0.6, folhas=14):
    rng = random.Random(seed)
    a = rng.uniform(0, math.tau)
    curva = lambda t: (x + math.cos(a) * inclina * t * t, y + h * t, z + math.sin(a) * inclina * t * t)
    n = 11
    pts, raios = [], []
    for q in range(n + 1):
        t = q / n
        r = 0.17 - 0.07 * t + (0.07 if q == 0 else 0)
        pts.append(curva(t))
        raios.append(r)
        if q < n:
            pts.append(curva(t + 0.72 / n))
            raios.append(r * 0.86)
    p.aneis([[(c[0] + math.cos(math.tau * s / 9) * r, c[1], c[2] + math.sin(math.tau * s / 9) * r) for s in range(9)] for c, r in zip(pts, raios)], lambda q, s: 'DeadWood' if q % 2 == 0 else 'BarkLight')
    tx, ty, tz = curva(1.0)
    for q in range(6):
        b = math.tau * q / 6 + 0.4
        p.bola((tx + math.cos(b) * 0.17, ty - 0.12 - 0.05 * (q % 2), tz + math.sin(b) * 0.17), (0.11, 0.13, 0.11), ('PalmLeaf', 'BarkLight', 'GrassDark')[q % 3], 1)
    for q in range(folhas):
        b = math.tau * q / folhas + rng.uniform(-0.15, 0.15)
        sobe, comp = (0.85, 0.35, 0.6)[q % 3] + rng.uniform(-0.1, 0.1), rng.uniform(1.75, 2.2)
        c, s = math.cos(b), math.sin(b)
        linhas = []
        m = 16
        for k in range(m + 1):
            t = k / m
            u, v = comp * (t - 0.12 * t * t), sobe * t * 1.5 - 1.75 * t * t
            l = (0.04 + 0.27 * math.sin(math.pi * min(1, t * 0.92 + 0.06)) ** 0.7) * (1.0 if k % 2 else 0.42) if k < m else 0.02
            cai = 0.45 * l
            linhas.append([(tx + c * u - s * l * e, ty + v - abs(e) * cai - (0.05 if k % 2 else 0) * abs(e), tz + s * u + c * l * e) for e in (-1, 0, 1)])
        p.folha(linhas, ('PalmLeaf', 'JungleGrass', 'PalmLeaf', 'GrassDark')[q % 4], 0.012, liso=False)


@cid('canteiro_coqueiro', 3.90, 4.75, 6.08, 'canteiro de alvenaria com coqueiro de 5 m e flores', solido=[(-0.8, 0, -0.8, 0.8, 0.5, 0.8), (-0.2, 0.4, -0.2, 0.2, 3.4, 0.2)], pegada=(-0.85, 0, -0.85, 0.85, 4.6, 0.85), centra='', fora=True, variantes=3)
def canteiroCoqueiro(p, rng, i):
    fora_ = redondo(1.6, 1.6, 0.3, 4)
    anel = lambda f, y: [(u * f, y, v * f) for u, v in fora_]
    p.aneis([anel(0.97, 0), anel(0.97, 0.36), anel(1.04, 0.365), anel(1.04, 0.45), anel(0.84, 0.455), anel(0.84, 0.38)], lambda q, s: ('PlasterWhite', 'Concrete', 'Concrete', 'Concrete', 'Soil')[min(q, 4)])
    p.aneis([anel(0.985, 0.0), anel(0.985, 0.1)], 'BossReserved05', em='d')
    p.torno([(0.6, 0.36), (0.45, 0.42), (0.1, 0.45)], 'Soil', 14)
    coqueiro(p, 0, 0.38, 0, 4.7 + i * 0.35, 3 + i * 5, 0.5)
    for q in range(8):
        a = math.tau * q / 8 + 0.2
        planta(p, math.cos(a) * 0.5, 0.37, math.sin(a) * 0.5, 0.17, 0.2, 5, seed=q + i, larg=0.05, em='d')
        if q % 2 == 0:
            for t in range(3): p.bola((math.cos(a + t * 0.2) * (0.47 + t * 0.05), 0.55 + t * 0.03, math.sin(a + t * 0.2) * (0.47 + t * 0.05)), 0.035, ('BlossomPink', 'BlossomYellow', 'ClothRed')[(q // 2 + i) % 3], 0, em='d')


coresConteiner = ('ClothBlue', 'RoofTile', 'PaintGreen', 'PlasterOchre')


@cid('conteiner_fechado', 2.46, 6.11, 2.60, 'contêiner de 6 m; comprido em z, portas em +z', fora=True, variantes=4)
def conteinerFechado(p, rng, i): ZM_patio.container.desenha(p, rng, cor=coresConteiner[i], portas=(0, 0), texto=('MARÉ SUL', 'ROTA 9', 'ATLÂNTIDA', 'CARGA LESTE')[i])


@cid('conteiner_aberto', 4.57, 6.48, 2.60, 'contêiner em que se entra; portas abertas em +z', centra='', fora=True, variantes=4, solido=[(-1.22, 0, -3.0, -1.1, 2.59, 3.0), (1.1, 0, -3.0, 1.22, 2.59, 3.0), (-1.22, 0, -3.0, 1.22, 2.59, -2.88), (-1.22, 2.47, -3.0, 1.22, 2.59, 3.0), (-1.2, 0, -3.0, 1.2, 0.165, 3.0), (-2.28, 0.17, 3.0, -1.2, 2.45, 3.24), (1.2, 0.17, 3.0, 2.28, 2.45, 3.24)])
def conteinerAberto(p, rng, i): ZM_patio.container.desenha(p, rng, cor=coresConteiner[i], portas=(172, 172), texto='')


@cid('amarrador', 0.67, 0.68, 0.65, 'cabeço de amarração do cais, com cabo', fora=True)
def amarrador(p, rng, i):
    p.torno([(0.34, 0), (0.34, 0.05), (0.21, 0.09), (0.17, 0.16), (0.16, 0.42), (0.2, 0.47), (0.27, 0.5), (0.27, 0.57), (0.22, 0.62), (0.05, 0.65)], lambda q, s: 'MechaYellow' if q > 5 else 'MetalDark', 14)
    for a in range(6): p.torno([(0.025, 0.045), (0.022, 0.075)], 'Rust', 6, (math.cos(a * math.pi / 3) * 0.28, 0, math.sin(a * math.pi / 3) * 0.28), em='d')
    for q in range(3): p.cano([(math.cos(math.tau * s / 14) * (0.2 + 0.01 * q), 0.2 + q * 0.055, math.sin(math.tau * s / 14) * (0.2 + 0.01 * q)) for s in range(14)], 0.028, 'Rope', 6, fechado=True)


grupos = {'rua_a': ['poste_luz', 'semaforo', 'orelhao', 'banco_cidade', 'lixeira_rua', 'hidrante', 'amarrador'], 'rua_b': ['canteiro_coqueiro', 'conteiner_fechado', 'conteiner_aberto']}

if __name__ == '__main__': trabalha(__file__, grupos)
