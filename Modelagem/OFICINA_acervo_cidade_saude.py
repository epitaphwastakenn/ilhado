from OFICINA_acervo_cidade_kit import *


@cid('leito_cortina', 2.38, 2.27, 2.16, 'leito com cortina no trilho, criado e campainha; cabeceira em -z', solido=[(-0.5, 0, -1.08, 0.5, 0.75, 1.08), (0.62, 0, -1.08, 1.04, 0.8, -0.66)], centra='', variantes=3)
def leitoCortina(p, rng, i):
    ZM_moveis.cama_hospital.desenha(p, rng, cor=claro, manta=('PlasterSky', 'PlasterMint', 'PlasterPeach')[i])
    pano, topo = ('PlasterMint', 'PlasterSky', 'PlasterCream')[i], 2.12
    trilho = [(-0.8, topo, -1.08), (-0.8, topo, 1.12), (1.15, topo, 1.12), (1.15, topo, -1.08)]
    p.cano(trilho, 0.016, inox, 8, 0.25)
    for x in (-0.8, 1.15): p.torno([(0.04, -1.1), (0.04, -1.08)], inox, 8, (x, topo, 0), 'z')
    for x, z in ((-0.8, 1.0), (1.15, 1.0)): p.cano([(x, 0, z), (x, topo, z)], 0.016, inox, 8)
    n = 14
    p.folha([[(-0.8 + 0.035 * (1 if q % 2 else -1), y, -1.04 + q * (1.35 if y > 1 else 1.3) / n) for q in range(n + 1)] for y in (0.3, 1.2, topo - 0.03)], pano, 0.012, liso=False)
    p.folha([[(-0.8 + 0.036 * (1 if q % 2 else -1), y, -1.04 + q * 1.3 / n) for q in range(n + 1)] for y in (0.34, 0.42)], claro, 0.02, liso=False)
    p.bloco(0.64, 0.08, -1.06, 1.02, 0.74, -0.68, claro, 0.01)
    p.bloco(0.62, 0.735, -1.08, 1.04, 0.77, -0.66, 'WoodLight', 0.008)
    folhaPorta(p, 0.65, 0.52, 1.01, 0.72, -0.682, 'PlasterMint', puxa=(0.83, 0.62, 0.1, False))
    folhaPorta(p, 0.65, 0.1, 1.01, 0.52, -0.682, 'PlasterMint', puxa=(0.72, 0.4, 0.1, True))
    for x in (0.68, 0.98):
        for z in (-1.02, -0.72): p.torno([(0.018, 0), (0.018, 0.085)], 'Rubber', 8, (x, 0, z))
    p.torno([(0.028, 0.77), (0.034, 0.87), (0.03, 0.87), (0.024, 0.785)], 'Glass', 10, (0.76, 0, -0.9))
    p.torno([(0.03, 0.77), (0.03, 0.83), (0.02, 0.84), (0.02, 0.86)], 'BrassDark', 10, (0.92, 0, -0.85))


@cid('cadeiras_espera', 1.68, 0.59, 0.92, 'três cadeiras presas numa barra', frente=0.5, variantes=3)
def cadeirasEspera(p, rng, i):
    cor = ('AirlinerTeal', 'JumpOrange', 'PlasterCream')[i]
    p.bloco(-0.84, 0.33, -0.03, 0.84, 0.38, 0.03, 'SteelGrayDark', 0.006)
    for x in (-0.6, 0.6):
        p.bloco(x - 0.025, 0.03, -0.025, x + 0.025, 0.34, 0.025, 'SteelGrayDark', 0.006)
        p.bloco(x - 0.03, 0, -0.27, x + 0.03, 0.04, 0.27, 'SteelGrayDark', 0.008)
    for q in (-1, 0, 1):
        x = q * 0.56
        p.bloco(x - 0.1, 0.375, -0.1, x + 0.1, 0.41, 0.1, 'MetalDark')
        perfil = [(0.27, 0.4, 0.92), (0.24, 0.435, 1.0), (0.1, 0.42, 1.0), (-0.1, 0.412, 1.0), (-0.2, 0.44, 0.98), (-0.235, 0.52, 0.96), (-0.27, 0.7, 0.98), (-0.3, 0.85, 0.9), (-0.305, 0.88, 0.75)]
        p.folha([[(x + u * f, y + abs(u / 0.25) ** 2.4 * 0.035, z + abs(u / 0.25) ** 2.4 * (0.03 if y > 0.5 else 0)) for u in (-0.25, -0.17, 0, 0.17, 0.25)] for z, y, f in perfil], cor, 0.018)


@cid('cadeira_rodas', 0.66, 0.96, 0.94, 'cadeira de rodas', frente=0.5)
def cadeiraRodas(p, rng, i):
    for s in (-1, 1):
        x = s * 0.29
        p.cano([(x + math.cos(0) * 0, 0.3 + math.sin(math.tau * q / 20) * 0.285, -0.12 + math.cos(math.tau * q / 20) * 0.285) for q in range(20)], 0.016, 'Rubber', 6, fechado=True)
        p.cano([(x + s * 0.03, 0.3 + math.sin(math.tau * q / 20) * 0.25, -0.12 + math.cos(math.tau * q / 20) * 0.25) for q in range(20)], 0.008, inox, 5, fechado=True)
        p.torno([(0.035, x - 0.03), (0.035, x + 0.03)], inox, 10, (0, 0.3, -0.12), 'x')
        for q in range(8):
            a = math.tau * q / 8
            p.cano([(x, 0.3, -0.12), (x, 0.3 + math.sin(a) * 0.28, -0.12 + math.cos(a) * 0.28)], 0.004, 'MetalLight', 4)
        u = s * 0.23
        p.cano([(u, 0.92, -0.42), (u, 0.92, -0.3), (u, 0.5, -0.24), (u, 0.22, -0.2)], 0.013, inox, 8, 0.05)
        p.torno([(0.018, -0.44), (0.018, -0.35)], 'ClothBlack', 8, (u, 0.92, 0), 'z')
        p.cano([(u, 0.68, -0.27), (u, 0.68, 0.12), (u, 0.48, 0.18), (u, 0.14, 0.4)], 0.013, inox, 8, 0.06)
        p.bloco(u - 0.025, 0.685, -0.24, u + 0.025, 0.71, 0.08, 'ClothBlack', 0.008)
        p.cano([(u, 0.47, -0.24), (u, 0.47, 0.18)], 0.012, inox, 8)
        p.cano([(u, 0.47, 0.13), (u, 0.17, 0.17)], 0.012, inox, 8)
        p.torno([(0.075, u - 0.014), (0.075, u + 0.014)], 'Rubber', 12, (0, 0.0752, 0.17), 'x')
        p.bloco(u - 0.02, 0.07, 0.16, u + 0.02, 0.18, 0.18, inox)
        with p.frame(s * 0.12, 0.13, 0.42, 0, -12): p.bloco(-0.09, 0, -0.07, 0.09, 0.012, 0.1, 'MetalDark', 0.0)
    coxim(p, 0, 0.47, -0.03, 0.43, 0.045, 0.42, 'ClothNavy', None, 0.04, 0.2)
    p.folha([[(u, y, z - 0.02 * (1 - (u / 0.21) ** 2)) for u in (-0.22, -0.1, 0.1, 0.22)] for y, z in ((0.52, -0.245), (0.7, -0.27), (0.88, -0.3))], 'ClothNavy', 0.02)


grupos = {'saude_a': ['leito_cortina', 'cadeiras_espera', 'cadeira_rodas']}

@cid('maca_rodas', 0.68, 2.18, 0.93, 'maca de corredor; comprida em z', frente=0.4, variantes=2)
def macaRodas(p, rng, i): ZM_moveis.maca.desenha(p, rng, cor=('JumpOrange', 'PlasterMint')[i], manta=(None, 'PlasterSky')[i])


@cid('suporte_soro', 0.48, 0.54, 1.99, 'suporte de soro com bolsa e mangueira')
def suporteSoro(p, rng, i):
    for q in range(5):
        a = math.tau * q / 5
        x, z = math.cos(a) * 0.25, math.sin(a) * 0.25
        p.cano([(0, 0.13, 0), (x, 0.085, z)], 0.013, inox, 6)
        p.torno([(0.03, -0.012), (0.03, 0.012)], 'Rubber', 10, (x, 0.0302, z), 'x')
        p.cano([(x, 0.09, z), (x, 0.03, z)], 0.008, 'MetalDark', 6)
    p.cano([(0, 0.1, 0), (0, 1.0, 0)], 0.016, inox, 8)
    p.cano([(0, 0.98, 0), (0, 1.95, 0)], 0.01, inox, 8)
    p.torno([(0.024, 0.96), (0.024, 1.02)], 'ClothBlack', 8)
    p.cano([(-0.17, 1.98, 0), (-0.13, 1.94, 0), (0.13, 1.94, 0), (0.17, 1.98, 0)], 0.007, inox, 6)
    p.aneis([[(-0.14 + u, y, v) for u, v in redondo(w, d, 0.02, 2)] for w, d, y in ((0.05, 0.015, 1.56), (0.11, 0.05, 1.6), (0.12, 0.06, 1.72), (0.11, 0.03, 1.86), (0.1, 0.012, 1.9))], 'PlasterSky', liso=True)
    p.cano([(-0.14, 1.89, 0), (-0.14, 1.945, 0)], 0.005, inox, 5)
    p.bloco(-0.18, 1.67, 0.027, -0.1, 1.79, 0.034, claro)
    p.bloco(-0.17, 1.735, 0.033, -0.11, 1.755, 0.0395, 'ClothRed')
    p.torno([(0.012, 1.47), (0.014, 1.55), (0.008, 1.57)], claro, 8, (-0.14, 0, 0))
    p.cano([(-0.14, 1.48, 0), (-0.13, 1.1, 0.04), (0.02, 0.86, 0.08), (0.08, 1.05, 0.04), (0.03, 1.2, 0.0)], 0.004, claro, 5, 0.1)


@cid('armario_remedios', 0.92, 0.45, 1.95, 'armário de vidro com cruz e frascos', frente=0.7)
def armarioRemedios(p, rng, i):
    for x in (-0.4, 0.4):
        for z in (-0.15, 0.15): p.torno([(0.018, 0), (0.022, 0.13)], inox, 8, (x, 0, z))
    p.bloco(-0.45, 0.12, -0.2, 0.45, 0.72, 0.18, claro, 0.01)
    for s in (0, 1): folhaPorta(p, -0.44 + s * 0.44, 0.13, s * 0.44, 0.71, 0.178, 'PlasterMint', puxa=(-0.05 + s * 0.1, 0.45, 0.12, True))
    p.bloco(-0.45, 0.72, -0.2, 0.45, 1.78, -0.17, claro)
    for x in (-0.45, 0.42): p.bloco(x, 0.72, -0.17, x + 0.03, 1.78, 0.18, claro)
    p.bloco(-0.46, 1.77, -0.21, 0.46, 1.95, 0.2, claro, 0.01)
    p.bloco(-0.02, 1.8, 0.198, 0.02, 1.92, 0.207, 'ClothRed')
    p.bloco(-0.06, 1.84, 0.198, 0.06, 1.88, 0.2065, 'ClothRed')
    for y in (0.72, 1.07, 1.42):
        if y > 0.8: p.bloco(-0.42, y - 0.012, -0.17, 0.42, y, 0.13, 'PlasterSky')
        x = -0.4
        while x < 0.34:
            r = rng.uniform(0.028, 0.042)
            h = rng.uniform(0.11, 0.2)
            c = rng.choice(('BrassDark', claro, 'PaintGreen', 'PlasterSky', 'BrassDark'))
            p.torno([(r, y), (r, y + h * 0.7), (r * 0.5, y + h * 0.84), (r * 0.5, y + h)], c, 8, (x + r, 0, rng.uniform(-0.06, 0.03)))
            x += r * 2 + rng.uniform(0.012, 0.05)
    for s in (0, 1):
        x0 = -0.42 + s * 0.422
        for a, c, d, e in ((x0, 0.73, x0 + 0.025, 1.76), (x0 + 0.393, 0.73, x0 + 0.418, 1.76), (x0 + 0.025, 0.73, x0 + 0.393, 0.755), (x0 + 0.025, 1.735, x0 + 0.393, 1.76)): p.bloco(a, c, 0.155, d, e, 0.18, inox)
        p.bloco(x0 + 0.025, 0.755, 0.164, x0 + 0.393, 1.735, 0.17, 'Glass', em='v')
        alca(p, x0 + (0.405 if s == 0 else 0.013), 1.2, 0.178, 0.12, 'MetalDark')


@cid('mesa_cirurgia', 2.08, 1.94, 2.27, 'mesa de operação e foco de braço aceso', solido=[(-0.35, 0, -1.0, 0.35, 0.95, 1.0), (0.72, 0, -0.75, 1.02, 2.2, -0.45)], centra='', frente=0.6, luz=(0, 1.8, 0))
def mesaCirurgia(p, rng, i):
    p.bloco(-0.28, 0, -0.42, 0.28, 0.1, 0.42, 'SteelGrayDark', 0.02)
    p.bloco(-0.13, 0.09, -0.16, 0.13, 0.76, 0.16, inox, 0.02)
    p.bloco(-0.15, 0.4, -0.18, 0.15, 0.44, 0.18, 'SteelGrayDark', 0.008)
    p.bloco(-0.27, 0.75, -0.95, 0.27, 0.8, 0.95, 'SteelGrayDark', 0.01)
    for z0, z1 in ((-0.97, -0.62), (-0.6, 0.18), (0.2, 0.97)): coxim(p, 0, 0.8, (z0 + z1) / 2, 0.54, 0.075, z1 - z0, 'PaintGreen', None, 0.04, 0.1)
    for s in (-1, 1):
        p.bloco(s * 0.295 - 0.012, 0.765, -0.8, s * 0.295 + 0.012, 0.79, 0.8, inox)
        with p.frame(s * 0.29, 0.82, -0.3, s * 62): p.bloco(-0.05, 0, 0, 0.05, 0.045, 0.45, 'PaintGreen', 0.012)
    p.folha([[(x, y, z) for x, y in ((-0.3, 0.7), (-0.285, 0.885), (0, 0.893), (0.285, 0.885), (0.3, 0.7))][::-1] for z in (0.0, 0.35, 0.7)][::-1], 'PlasterSky', 0.008)
    p.torno([(0.17, 0), (0.17, 0.04), (0.05, 0.08)], 'SteelGrayDark', 16, (0.87, 0, -0.6))
    p.cano([(0.87, 0.06, -0.6), (0.87, 2.1, -0.6), (0.5, 2.25, -0.35), (0, 2.2, 0)], 0.028, claro, 10, 0.2)
    p.cano([(0, 2.21, 0), (0, 2.08, 0)], 0.03, inox, 10)
    p.torno([(0.08, 2.1), (0.3, 2.05), (0.34, 1.98), (0.33, 1.96), (0.06, 1.99)], claro, 22)
    for q in range(7):
        a = math.tau * q / 6
        x, z = (0, 0) if q == 6 else (math.cos(a) * 0.2, math.sin(a) * 0.2)
        p.torno([(0.065, 1.975), (0.06, 1.945), (0.02, 1.94)], 'Flash', 12, (x, 0, z), em='g')
    p.cano([(0, 1.96, 0), (0, 1.86, 0)], 0.014, inox, 8)


@cid('mesa_instrumentos', 0.62, 0.41, 0.88, 'bandeja de instrumentos com rodízio', variantes=1)
def mesaInstrumentos(p, rng, i):
    for x in (-0.28, 0.28):
        for z in (-0.17, 0.17):
            p.cano([(x, 0.07, z), (x, 0.84, z)], 0.012, inox, 8)
            p.torno([(0.032, x - 0.011), (0.032, x + 0.011)], 'Rubber', 10, (0, 0.0322, z), 'x')
            p.cano([(x, 0.03, z), (x, 0.08, z)], 0.008, 'MetalDark', 6)
    for y in (0.28, 0.82):
        p.bloco(-0.3, y, -0.19, 0.3, y + 0.015, 0.19, inox)
        for x0, z0, x1, z1 in ((-0.31, -0.2, 0.31, -0.19), (-0.31, 0.19, 0.31, 0.2), (-0.31, -0.19, -0.3, 0.19), (0.3, -0.19, 0.31, 0.19)): p.bloco(x0, y, z0, x1, y + 0.04, z1, inox)
    p.bloco(-0.28, 0.834, -0.17, 0.28, 0.842, 0.17, 'PaintGreen')
    for q in range(6):
        x = -0.23 + q * 0.065
        p.bloco(x, 0.841, -0.12, x + 0.01, 0.849, 0.06, 'MetalLight')
        if q % 2: p.torno([(0.016, 0.842), (0.016, 0.85)], 'MetalLight', 10, (x + 0.005, 0, 0.07))
        else: p.prisma([(x - 0.004, -0.12), (x + 0.014, -0.12), (x + 0.005, -0.155)], 'y', 0.842, 0.849, 'MetalLight')
    p.aneis([[(0.2 + u, y, v) for u, v in redondo(w, d, 0.05, 4)] for w, d, y in ((0.08, 0.14, 0.842), (0.12, 0.2, 0.88), (0.11, 0.19, 0.88), (0.07, 0.13, 0.85))], 'MetalLight', liso=True)
    p.bloco(-0.22, 0.295, -0.12, 0.02, 0.4, 0.1, claro, 0.008)
    p.bloco(-0.13, 0.33, 0.098, -0.07, 0.35, 0.1055, 'ClothRed')
    for q in range(3): p.torno([(0.035, 0.295), (0.035, 0.42), (0.02, 0.44)], ('BrassDark', claro, 'PlasterSky')[q], 10, (0.1 + q * 0.075, 0, 0))


@cid('raio_x', 1.52, 2.00, 2.20, 'aparelho de raio X com mesa e coluna', solido=[(-0.4, 0, -1.0, 0.4, 0.8, 1.0), (-0.75, 0, -0.35, -0.45, 2.2, 0.35)], centra='', frente=0.6)
def raioX(p, rng, i):
    p.bloco(-0.28, 0, -0.75, 0.28, 0.62, 0.75, 'PlasterMint', 0.02)
    p.bloco(-0.3, 0.12, -0.5, 0.3, 0.5, 0.5, claro, 0.01)
    p.bloco(-0.38, 0.62, -1.0, 0.38, 0.72, 1.0, claro, 0.02)
    p.bloco(-0.34, 0.715, -0.96, 0.34, 0.735, 0.96, 'ClothBlack', 0.008)
    with p.frame(0, 0.735, -0.75): p.almofada((0, 0.05, 0), 0.42, 0.12, 0.3, claro, nx=5, nz=5)
    p.bloco(-0.72, 0, -0.9, -0.48, 0.06, 0.9, 'SteelGrayDark', 0.01)
    p.bloco(-0.7, 0.05, -0.12, -0.5, 2.2, 0.12, claro, 0.015)
    p.bloco(-0.74, 0.05, -0.22, -0.46, 0.35, 0.22, 'PlasterMint', 0.02)
    for z in (-0.08, 0.08): p.bloco(-0.502, 0.4, z - 0.01, -0.494, 2.1, z + 0.01, inox)
    p.bloco(-0.76, 1.52, -0.17, -0.44, 1.82, 0.17, 'PlasterMint', 0.02)
    p.cano([(-0.46, 1.67, 0), (0.05, 1.67, 0)], 0.05, inox, 12)
    p.torno([(0.1, -0.3), (0.13, -0.27), (0.13, 0.27), (0.1, 0.3)], claro, 16, (0.05, 1.67, 0), 'z')
    p.bloco(-0.08, 1.35, -0.13, 0.18, 1.58, 0.13, 'SteelGrayDark', 0.02)
    p.prisma([(-0.07, 1.36), (0.17, 1.36), (0.13, 1.24), (-0.03, 1.24)], 'z', -0.1, 0.1, 'ClothBlack')
    p.bloco(-0.01, 1.232, -0.05, 0.11, 1.242, 0.05, 'HotSpark', em='g')
    for s in (-1, 1): p.cano([(0.17, 1.42, s * 0.09), (0.3, 1.4, s * 0.09)], 0.012, 'ClothBlack', 8)
    p.cano([(0.05, 1.76, -0.25), (-0.1, 2.05, -0.3), (-0.5, 2.15, -0.1)], 0.02, 'ClothBlack', 8, 0.2)
    p.torno([(0.05, 0.3), (0.045, 0.306)], 'MechaYellow', 14, (0.05, 1.67, 0), 'z')
    p.trevo((0.05, 1.67, 0.3105), 0.04, 'ClothBlack')


@cid('negatoscopio', 1.10, 0.12, 0.62, 'quadro de luz com chapas; base a 1,2 m', onde='parede', solido=None, luz=(0, 0.3, 0.4))
def negatoscopio(p, rng, i):
    p.bloco(-0.55, 0, 0, 0.55, 0.62, 0.09, claro, 0.012)
    p.bloco(-0.51, 0.06, 0.088, 0.51, 0.58, 0.0965, 'Frost', em='g')
    for x in (-0.27, 0.24):
        p.bloco(x - 0.2, 0.09, 0.096, x + 0.2, 0.56, 0.101, 'CharLens')
    z = 0.1075
    osso = 'PlasterSky'
    p.bloco(-0.28, 0.14, 0.1, -0.26, 0.52, z, osso)
    for q in range(6):
        y = 0.46 - q * 0.045
        l = 0.09 + 0.05 * math.sin((q + 1) * 0.55)
        for s in (-1, 1): p.cano([(-0.27, y + 0.01, z - 0.003), (-0.27 + s * l, y, z - 0.003), (-0.27 + s * l * 0.95, y - 0.035, z - 0.003), (-0.27 + s * 0.03, y - 0.05, z - 0.003)], 0.004, osso, 4)
    for q in range(4): p.barra((0.18 + q * 0.035, 0.32, z - 0.002), (0.15 + q * 0.055, 0.5 - abs(q - 1.5) * 0.02, z - 0.002), 0.016, 0.006, osso)
    p.barra((0.17, 0.3, z - 0.002), (0.1, 0.4, z - 0.002), 0.016, 0.006, osso)
    p.bloco(0.18, 0.24, 0.1, 0.3, 0.32, z, osso)
    for x in (0.2, 0.265): p.bloco(x, 0.11, 0.1, x + 0.024, 0.235, z, osso)


@cid('balcao_triagem', 2.48, 0.74, 2.24, 'recepção de hospital com vidro e fichas, 2,4 m; público em +z', tampos=[(1.08, -1.1, -0.5, -0.05, 0.25)], frente=0.9, luz=(0, 2.2, 0.4))
def balcaoTriagem(p, rng, i):
    p.bloco(-1.18, 0, -0.32, 1.18, 0.1, 0.24, 'ClothBlack')
    p.bloco(-1.2, 0.095, -0.35, 1.2, 1.03, 0.25, claro, 0.012)
    p.bloco(-1.205, 0.62, -0.355, 1.205, 0.76, 0.256, 'PaintGreen')
    p.bloco(-0.03, 0.3, 0.248, 0.03, 0.52, 0.258, 'ClothRed')
    p.bloco(-0.11, 0.38, 0.248, 0.11, 0.44, 0.2575, 'ClothRed')
    p.bloco(-1.24, 1.02, -0.38, 1.24, 1.08, 0.36, 'WoodLight', 0.012)
    for x in (-1.18, -0.4, 0.4, 1.18): p.bloco(x - 0.02, 1.08, 0.0, x + 0.02, 1.95, 0.04, inox)
    for x0, x1, y0 in ((-1.16, -0.42, 1.08), (-0.38, 0.38, 1.32), (0.42, 1.16, 1.08)): p.bloco(x0, y0, 0.016, x1, 1.95, 0.024, 'Glass', em='v')
    p.bloco(-0.38, 1.3, 0.005, 0.38, 1.325, 0.035, inox)
    p.bloco(-1.22, 1.94, -0.04, 1.22, 2.24, 0.08, 'PaintGreen', 0.01)
    p.texto('TRIAGEM', (0, 2.09, 0.0835), 0.16, claro)
    for q in range(4): p.bloco(-0.98 + q * 0.035, 1.08, -0.28, -0.95 + q * 0.035, 1.33, -0.08, ('KhakiLight', 'PlasterPeach', 'PlasterMint', 'KhakiLight')[q])
    ZM_moveis.telefone(p, 0.75, 1.08, -0.2, 180, 'PlasterCream')
    papel(p, -0.05, 1.081, -0.2, 176, 3)
    p.torno([(0.05, 1.08), (0.05, 1.088), (0.03, 1.115), (0.008, 1.125)], 'Brass', 14, (0.28, 0, 0.2))


grupos['saude_b'] = ['maca_rodas', 'suporte_soro', 'armario_remedios', 'mesa_cirurgia', 'mesa_instrumentos', 'raio_x', 'negatoscopio', 'balcao_triagem']


if __name__ == '__main__': trabalha(__file__, grupos)
