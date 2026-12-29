from OFICINA_acervo_cidade_kit import *


def barras(p, x0, x1, y0, y1, passo=0.125, r=0.012, cor='MetalDark'):
    n = max(1, round((x1 - x0) / passo))
    for q in range(1, n):
        x = x0 + (x1 - x0) * q / n
        p.cano([(x, y0, 0), (x, y1, 0)], r, cor, 6)


def quadroGrade(p, x0, x1, y0, y1, e=0.05, cor='SteelGrayDark', meio=()):
    armacao(p, x0, x1, y0, y1, -e / 2, e / 2, e, cor)
    for y in meio: p.bloco(x0 + e * 0.5, y - 0.025, -0.018, x1 - e * 0.5, y + 0.025, 0.018, cor, 0.006)
    barras(p, x0 + e * 0.5, x1 - e * 0.5, y0 + e * 0.5, y1 - e * 0.5)


@cid('grade_cela', 2.00, 0.05, 2.60, 'módulo de grade, 2 x 2,6 m; enfileire em x')
def gradeCela(p, rng, i): quadroGrade(p, -1.0, 1.0, 0, 2.6, meio=(0.9, 1.75))


def portaCela(p, giro):
    for x in (-0.69, 0.69): p.bloco(x - 0.03, 0, -0.03, x + 0.03, 2.6, 0.03, 'SteelGrayDark', 0.006)
    p.bloco(-0.67, 2.3, -0.028, 0.67, 2.36, 0.028, 'SteelGrayDark', 0.006)
    p.bloco(-0.67, 2.54, -0.028, 0.67, 2.6, 0.028, 'SteelGrayDark', 0.006)
    barras(p, -0.66, 0.66, 2.35, 2.55)
    with p.frame(-0.65, 0, 0, giro):
        with p.frame(0.65, 0, 0):
            quadroGrade(p, -0.64, 0.64, 0.03, 2.28, 0.045, 'MetalPlateDark', (1.55,))
            p.bloco(0.36, 0.95, -0.03, 0.64, 1.25, 0.03, 'MetalPlateDark', 0.008)
            for s in (-1, 1):
                p.torno([(0.035, 0.028), (0.03, 0.036)], 'Brass', 10, (0.53, 1.1, 0), 'z') if s > 0 else p.torno([(0.035, -0.028), (0.03, -0.036)], 'Brass', 10, (0.53, 1.1, 0), 'z')
                p.bloco(0.525, 1.075, s * 0.036 - 0.004, 0.535, 1.105, s * 0.036 + 0.004, 'ClothBlack')
            alca(p, 0.42, 1.1, 0.028, 0.18, 'MetalLight', True, 0.01, 0.05)
    for y in (0.35, 1.95): p.cano([(-0.66, y, 0.03), (-0.66, y + 0.14, 0.03)], 0.02, 'MetalLight', 8)


@cid('porta_cela', 1.44, 0.13, 2.60, 'porta de cela trancada, 1,44 m; encaixa em grade_cela')
def portaCelaFechada(p, rng, i): portaCela(p, 0)


@cid('porta_cela_aberta', 1.56, 2.58, 2.60, 'porta de cela aberta para +z, passagem de 1,3 m', centra='', solido=[(-0.72, 0, -0.03, -0.62, 2.6, 0.03), (0.66, 0, -0.03, 0.72, 2.6, 0.03), (-0.72, 0, 0.02, -0.58, 2.3, 1.32)], pegada=(-0.72, 0, -0.05, 0.72, 2.6, 1.32), frente=0.5)
def portaCelaAberta(p, rng, i): portaCela(p, -92)


@cid('mesa_policial', 1.72, 0.84, 1.22, 'mesa de delegado; quem trabalha senta em +z', tampos=[(0.76, -0.3, 0.3, -0.05, 0.32)], frente=0.8)
def mesaPolicial(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.56 - 0.22, 0, -0.34, s * 0.56 + 0.22, 0.06, 0.3, 'ClothBlack')
        p.bloco(s * 0.56 - 0.24, 0.055, -0.36, s * 0.56 + 0.24, 0.72, 0.33, 'WoodDark', 0.01)
        for q in range(3): folhaPorta(p, s * 0.56 - 0.23, 0.07 + q * 0.212, s * 0.56 + 0.23, 0.282 + q * 0.212, 0.328, 'WoodLight', puxa=(s * 0.56, 0.176 + q * 0.212, 0.12, False, 'Brass'))
    p.bloco(-0.34, 0.2, -0.35, 0.34, 0.7, -0.32, 'WoodDark')
    p.bloco(-0.86, 0.72, -0.42, 0.86, 0.762, 0.42, 'WoodLight', 0.012)
    p.bloco(-0.42, 0.759, -0.12, 0.42, 0.768, 0.36, 'PaintGreen')
    ZM_moveis.telefone(p, 0.62, 0.762, 0.05, 10, 'ClothBlack')
    ZM_moveis.luminaria(p, -0.64, 0.762, -0.12, 200, 'PaintGreen', True)
    for q in range(3):
        with p.frame(0.6, 0.762 + q * 0.022, -0.24, 4 - q * 5): p.bloco(-0.13, 0, -0.1, 0.13, 0.021, 0.1, ('KhakiLight', 'PlasterPeach', 'KhakiLight')[q])
    with p.frame(-0.12, 0.762, -0.28, 180):
        p.prisma([(-0.03, 0), (0.04, 0), (0.0, 0.085), (-0.02, 0.085)], 'x', -0.17, 0.17, 'WoodDark')
        with p.frame(0, 0.042, 0.0215, 0, -25): p.texto('DELEGADO', (0, 0, 0.0035), 0.038, 'Brass', largura=0.28)
    papel(p, 0.05, 0.769, 0.14, 8)
    p.cano([(-0.2, 0.775, 0.2), (-0.1, 0.775, 0.1)], 0.005, 'ClothNavy', 5)


@cid('balcao_hotel', 2.72, 0.86, 1.18, 'recepção de hotel com campainha e livro, 2,6 m; hóspede em +z', tampos=[(1.12, -1.2, -0.2, -0.05, 0.3)], frente=0.9)
def balcaoHotel(p, rng, i):
    p.bloco(-1.28, 0, -0.36, 1.28, 0.1, 0.3, 'ClothBlack')
    p.bloco(-1.3, 0.095, -0.38, 1.3, 1.06, 0.3, 'WoodDark', 0.012)
    p.bloco(-1.36, 1.05, -0.12, 1.36, 1.12, 0.4, 'Marble', 0.014)
    p.bloco(-1.33, 0.78, -0.46, 1.33, 0.82, -0.36, 'WoodLight', 0.01)
    for q in range(5):
        x = -1.04 + q * 0.52
        p.bloco(x - 0.22, 0.2, 0.298, x + 0.22, 0.94, 0.318, 'WoodLight', 0.008)
        p.bloco(x - 0.17, 0.25, 0.316, x + 0.17, 0.89, 0.328, 'WoodDark', 0.006)
    for x in (-1.3, -0.78, -0.26, 0.26, 0.78, 1.3): p.bloco(x - 0.018, 0.1, 0.29, x + 0.018, 1.055, 0.334, 'Brass', 0.006)
    p.torno([(0.05, 1.12), (0.05, 1.128), (0.045, 1.14), (0.03, 1.162), (0.008, 1.17), (0.008, 1.18)], lambda q, s: 'ClothBlack' if q == 0 else 'Brass', 14, (0.3, 0, 0.2))
    with p.frame(0.75, 1.121, 0.12, 180):
        p.bloco(-0.24, 0, -0.16, 0.24, 0.012, 0.16, 'TimberRed')
        for s in (-1, 1):
            with p.frame(s * 0.115, 0.012, 0): pagina(p, 0.22, 0.29, 7, seed=4 + s)


@cid('escaninho_chaves', 1.56, 0.18, 1.03, 'escaninho com chaves numeradas; base a 1,1 m', onde='parede')
def escaninhoChaves(p, rng, i):
    p.bloco(-0.75, 0, 0, 0.75, 0.95, 0.03, 'WoodDark')
    armacao(p, -0.78, 0.78, -0.03, 1.0, 0, 0.18, 0.035, 'WoodLight')
    for q in range(1, 6): p.bloco(-0.78 + q * 0.26 - 0.008, 0, 0.02, -0.78 + q * 0.26 + 0.008, 0.97, 0.165, 'WoodLight')
    for q in range(1, 4): p.bloco(-0.75, q * 0.243 - 0.008, 0.02, 0.75, q * 0.243 + 0.008, 0.168, 'WoodLight')
    for a in range(6):
        for c in range(4):
            x, y = 0.65 - a * 0.26, 0.77 - c * 0.243
            p.bloco(x - 0.03, y + 0.165, 0.168, x + 0.03, y + 0.195, 0.175, 'Brass')
            if rng.random() < 0.72:
                p.cano([(x, y + 0.14, 0.03), (x, y + 0.14, 0.07), (x, y + 0.155, 0.075)], 0.005, 'Brass', 5)
                p.bloco(x - 0.022, y + 0.045, 0.056, x + 0.022, y + 0.12, 0.066, ('TimberRed', 'ClothNavy')[c % 2], 0.0)
                p.bloco(x - 0.004, y + 0.0, 0.058, x + 0.004, y + 0.05, 0.064, 'MetalLight')
            elif rng.random() < 0.7:
                with p.frame(x, y + 0.012, 0.09, 0, 0, 6): p.bloco(-0.07, 0, -0.05, 0.07, 0.006, 0.05, 'PlasterCream')


grupos = {'ordem_a': ['grade_cela', 'porta_cela', 'porta_cela_aberta', 'mesa_policial', 'balcao_hotel', 'escaninho_chaves']}

if __name__ == '__main__': trabalha(__file__, grupos)
