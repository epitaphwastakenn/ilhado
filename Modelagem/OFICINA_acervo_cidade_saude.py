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

if __name__ == '__main__': trabalha(__file__, grupos)
