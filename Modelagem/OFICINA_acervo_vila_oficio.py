from OFICINA_acervo_vila_kit import *
import OFICINA_acervo_forma as fm


@peca('fogao_lenha', 1.5, 0.84, 1.0, tampos=[(0.9, -0.7, -0.34, -0.3, 0.3)], frente=0.7)
def fogaoLenha(b):
    k = b.m
    k.quina(-0.7, 0, -0.38, 0.7, 0.8, 0.33, 'CastleStoneDark', 'b')
    k.quina(-0.74, 0, -0.41, 0.74, 0.1, 0.4, 'StoneBlockDark')
    k.quina(-0.75, 0.8, -0.42, 0.75, 0.9, 0.41, 'CastleStoneLight')
    for x0, x1 in ((-0.7, -0.52), (0.52, 0.7)): pedras(k, x0, x1, 0.1, 0.8, 0.33, 0.175, (0.4, 0.5), semente=2)
    pedras(k, -0.52, 0.52, 0.62, 0.8, 0.33, 0.18, (0.2, 0.3), semente=5)
    pedras(k, -0.06, 0.06, 0.1, 0.62, 0.33, 0.175, (0.4, 0.5), semente=4)
    for l in (-1, 1):
        k.quina(l * 0.29 - 0.225, 0.12, 0.33, l * 0.29 + 0.225, 0.6, 0.345, 'Soot', 't', None, 0)
        for y in (0.12, 0.565): cx(k, l * 0.29, y, 0.352, 0.45, 0.035, 0.044, ferro)
        for x in (-0.21, 0.21): cx(k, l * 0.29 + x, 0.12, 0.352, 0.035, 0.47, 0.044, ferro)
    b.mg.quina(0.1, 0.16, 0.344, 0.48, 0.25, 0.352, 'Ember', 't', None, 0)
    for i, (x, h) in enumerate(((0.15, 0.09), (0.25, 0.14), (0.35, 0.1), (0.43, 0.07))): b.mg.chapa([(x - 0.045, 0.24), (x + 0.045, 0.24), (x + 0.01, 0.24 + h)], 0.345, 0.356 + 0.002 * i, 'Fire')
    for x in (0.17, 0.29, 0.41): cx(k, x, 0.15, 0.366, 0.018, 0.42, 0.014, ferro, ch=0)
    for i in range(3): lenha(k, (-0.47 + 0.18 * i, 0.2, 0.3), (-0.47 + 0.18 * i, 0.2, 0.39), 0.075)
    for i in range(2): lenha(k, (-0.38 + 0.18 * i, 0.335, 0.3), (-0.38 + 0.18 * i, 0.335, 0.385), 0.075, 'BarkDark')
    k.quina(-0.32, 0.9, -0.3, 0.68, 0.915, 0.3, ferro, 'b', None, 0)
    k.torneia([(0.13, 0), (0.165, 0.03), (0.165, 0.08), (0.15, 0.08), (0.145, 0.06)], lambda i, _: 'CopperWorn' if i < 3 else 'Clay', 12, (0.4, 0.915, 0.02))
    k.torneia([(0.14, 0), (0.15, 0.018), (0.142, 0.03), (0.13, 0.008)], 'MetalLight', 12, (-0.02, 0.915, 0.02))
    k.viga((-0.02, 0.93, 0.16), (-0.04, 0.95, 0.38), 0.03, 0.016, 'MetalLight', 0)


@peca('pia_pedra', 1.3, 0.64, 0.92, tampos=[(0.86, 0.1, 0.62, -0.26, 0.26)])
def piaPedra(b):
    k = b.m
    for x in (-0.48, 0.48):
        k.quina(x - 0.13, 0, -0.26, x + 0.13, 0.62, 0.22, 'CastleStoneDark')
        pedras(k, x - 0.13, x + 0.13, 0, 0.62, 0.22, 0.2, (0.3, 0.4), semente=3)
    k.quina(-0.65, 0.62, -0.32, 0.65, 0.68, 0.32, 'CastleStone', 'c')
    for z0, z1 in ((-0.32, -0.25), (0.25, 0.32)): k.quina(-0.65, 0.68, z0, 0.65, 0.86, z1, 'CastleStoneLight', 'b')
    k.quina(-0.65, 0.68, -0.25, -0.58, 0.86, 0.25, 'CastleStoneLight', 'btf', None, 0)
    k.quina(0.06, 0.68, -0.25, 0.65, 0.86, 0.25, 'CastleStoneLight', 'btf', None, 0)
    k.quad((-0.58, 0.68, 0.25), (0.06, 0.68, 0.25), (0.06, 0.68, -0.25), (-0.58, 0.68, -0.25), 'CastleStone')
    k.quad((-0.58, 0.79, 0.25), (0.06, 0.79, 0.25), (0.06, 0.79, -0.25), (-0.58, 0.79, -0.25), 'WaterShallow')
    vaso(k, 0.0, 0, 0.0, [(0.12, 0.01), (0.16, 0.2), (0.17, 0.3)], 'PlankDark', 12, 'Soot')
    k.torneia([(0.12, 0), (0.125, 0.012)], 'PlasterWhite', 12, (0.36, 0.86, 0.0))
    k.torneia([(0.12, 0.012), (0.125, 0.024)], 'PlasterCream', 12, (0.365, 0.86, 0.005))


@peca('mesa_cozinha', 1.6, 0.8, 0.94, tampos=[(0.88, -0.75, 0.05, -0.34, 0.34)])
def mesaCozinha(b):
    k = b.m
    tabuas(k, -0.8, 0.77, -0.4, 0.8, 0.84, 0.4, 3, 'z', claras, 1)
    for x in (-0.7, 0.7):
        for z in (-0.3, 0.3): cx(k, x, 0, z, 0.1, 0.77, 0.1, 'WoodDark')
        cx(k, x, 0.64, 0, 0.05, 0.13, 0.5, 'WoodDark')
    for z in (-0.3, 0.3): cx(k, 0, 0.64, z, 1.3, 0.13, 0.05, 'WoodDark')
    tabuas(k, -0.74, 0.17, -0.33, 0.74, 0.21, 0.33, 3, 'z', medias, 2)
    vaso(k, -0.42, 0.21, 0, [(0.15, 0), (0.21, 0.08), (0.2, 0.2), (0.215, 0.24)], 'CopperWorn', 12)
    pote(k, 0.05, 0.21, 0.02, 0.13, 0.32, 'AdobeDark', 'Canvas')
    pote(k, 0.4, 0.21, -0.05, 0.11, 0.26, 'PlasterCream', 'Leather')
    cx(k, 0.4, 0.84, 0.0, 0.5, 0.035, 0.32, 'LogEnd')
    k.torneia([(0.012, 0), (0.028, 0.02), (0.032, 0.11), (0.008, 0.2)], 'ClothOrange', 7, (0.24, 0.905, 0.05), 'x')
    k.blob((0.38, 0.905, -0.08), (0.05, 0.035, 0.05), 'CharTeeth', 0)
    k.viga((0.52, 0.881, 0.1), (0.5, 0.881, -0.06), 0.032, 0.01, 'SteelGrayLight', 0)
    k.viga((0.52, 0.884, 0.1), (0.53, 0.884, 0.19), 0.026, 0.02, 'BarkDark', 0)


@peca('barril', 0.66, 0.66, 0.92, tampos=[(0.89, -0.2, 0.2, -0.2, 0.2)])
def barril(b): barrilEm(b.m, (0, 0, 0), 0.32, 0.92)


@peca('barril_deitado', 0.7, 0.96, 0.8)
def barrilDeitado(b):
    k = b.m
    barrilEm(k, (0, 0.46, -0.45), 0.32, 0.9, 'z')
    for z in (-0.26, 0.26):
        cx(k, 0, 0, z, 0.66, 0.1, 0.1, 'WoodDark')
        for l in (-1, 1): k.chapa([(l * 0.15, 0.09), (l * 0.33, 0.09), (l * 0.33, 0.27), (l * 0.29, 0.27)], z - 0.045, z + 0.045, 'WoodDark')
    k.tube((0, 0.27, 0.41), (0, 0.27, 0.475), 0.018, sides=8, color=latao)
    k.tube((0, 0.24, 0.455), (0, 0.32, 0.455), 0.012, sides=6, color=latao)
    k.torneia([(0.03, 0), (0.024, 0.03)], 'PlankLight', 8, (0, 0.772, 0))


@peca('pipa_suporte', 1.5, 1.7, 1.78)
def pipaSuporte(b):
    k = b.m
    barrilEm(k, (0, 1.02, -0.82), 0.74, 1.62, 'z', 20, topo=0.06)
    for z in (-0.5, 0.5):
        cx(k, 0, 0, z, 1.42, 0.16, 0.18, 'BarkDark')
        for l in (-1, 1):
            k.chapa([(l * 0.3, 0.15), (l * 0.7, 0.15), (l * 0.7, 0.62), (l * 0.6, 0.62)], z - 0.08, z + 0.08, 'WoodDark')
    for x in (-0.55, 0.55): cx(k, x, 0.03, 0, 0.12, 0.1, 0.9, 'BarkDark')
    cx(k, 0, 0.98, 0.76, 1.08, 0.11, 0.07, 'WoodDark')
    losango(k, 0, 1.3, 0.74, 0.2, 0.32, 'AgedGold', 0.02)
    k.tube((0, 0.62, 0.72), (0, 0.62, 0.84), 0.035, sides=8, color=latao)
    k.tube((0, 0.55, 0.81), (0, 0.72, 0.81), 0.022, sides=8, color=latao)
    cx(k, 0, 0.7, 0.81, 0.12, 0.025, 0.025, latao, ch=0)


def caixoteCorpo(k, w, h, d, aberto=False, tons=claras, canto='PlankDark'):
    e = 0.035
    for giro, larg, prof in ((0, w, d), (180, w, d), (90, d, w), (270, d, w)):
        with k.frame(0, 0, 0, giro): tabuas(k, -larg / 2 + e, 0.03, prof / 2 - e - 0.02, larg / 2 - e, h - 0.03, prof / 2 - 0.02, 4, 'y', tons, giro // 90, 0.004)
    for x in (-w / 2 + 0.045, w / 2 - 0.045):
        for z in (-d / 2 + 0.045, d / 2 - 0.045): cx(k, x, 0, z, 0.09, h, 0.09, canto)
    for y in (0.0, h - 0.08):
        for z in (-d / 2 + 0.022, d / 2 - 0.022): cx(k, 0, y, z, w - 0.18, 0.08, 0.044, canto)
        for x in (-w / 2 + 0.022, w / 2 - 0.022): cx(k, x, y, 0, 0.044, 0.08, d - 0.18, canto)
    k.quina(-w / 2 + e, 0.02, -d / 2 + e, w / 2 - e, 0.05, d / 2 - e, 'WoodDark', 'edtf', None, 0)


@peca('caixote', 0.76, 0.76, 0.7, tampos=[(0.7, -0.32, 0.32, -0.32, 0.32)])
def caixote(b):
    k = b.m
    caixoteCorpo(k, 0.72, 0.68, 0.72)
    tabuas(k, -0.35, 0.655, -0.35, 0.35, 0.7, 0.35, 4, 'z', claras, 3)
    for giro in (0, 90, 180, 270):
        with k.frame(0, 0, 0, giro): k.viga((-0.26, 0.1, 0.345), (0.26, 0.58, 0.345), 0.075, 0.03, 'PlankDark', 0) if giro % 180 == 0 else k.viga((0, 0.08, 0.345), (0, 0.6, 0.345), 0.08, 0.03, 'PlankDark', 0)


@peca('caixote_aberto', 0.74, 0.74, 0.7, variantes=3)
def caixoteAberto(b, i):
    with fm.dentro(b, False) as p:
        w, h = 0.36, 0.6
        for s in (-1, 1):
            for t in (-1, 1): fm.chanfrado(p, s * (w - 0.045) - 0.03, 0, t * (w - 0.045) - 0.03, s * (w - 0.045) + 0.03, h, t * (w - 0.045) + 0.03, 'WoodDark', 0.006)
            for q in range(4):
                y, tom = 0.035 + q * 0.145, ('PlankLight', 'WoodLight', 'PlankDark')[(q + i + (s > 0)) % 3]
                fm.chanfrado(p, -w, y, s * (w - 0.009) - 0.011, w, y + 0.125, s * (w - 0.009) + 0.011, tom, 0.005)
                fm.chanfrado(p, s * (w - 0.009) - 0.011, y, -w + 0.022, s * (w - 0.009) + 0.011, y + 0.125, w - 0.022, ('WoodLight', 'PlankLight', 'PlankDark')[(q + i) % 3], 0.005)
                for x in (-1, 1): fm.rebite(p, (x * (w - 0.045), y + 0.0625, s * (w + 0.002)), 0.008 * s if s > 0 else 0.008, 'SteelGrayDark', em='k', sai=0.5 * s)
        p.bloco(-w + 0.02, 0.02, -w + 0.02, w - 0.02, 0.05, w - 0.02, 'WoodDark')
        fm.manta(p, [[(-0.33 + 0.66 * k / 6, 0.45 + 0.035 * ruido(k * 1.7 + i, j * 2.1), -0.33 + 0.66 * j / 6) for k in range(7)] for j in range(7)], 'HayDark')
        rng = random.Random(6 + i)
        for q in range(26): fm.folhaViva(p, (rng.uniform(-0.17, 0.17), 0.455, rng.uniform(-0.17, 0.17)), rng.uniform(0, 360), rng.uniform(0.1, 0.17), 0.014, ('Hay', 'HayDark', 'DryBush')[q % 3], sobe=0.7, cai=0.6, n=2)
        qual, r, cores = (('maca', 0.062, ('Red', 'MushroomRed', 'Berry')), ('laranja', 0.066, ('BruteLight', 'JumpOrange')), ('manga', 0.064, ('BlossomYellow', 'LeafLight', 'BruteLight')))[i]
        for a in range(5):
            for c in range(5): fm.fruta(p, -0.255 + a * 0.1275 + rng.uniform(-0.008, 0.008), 0.5 + rng.uniform(0, 0.012), -0.255 + c * 0.1275 + rng.uniform(-0.008, 0.008), qual, r, rng.uniform(0, 360), cor=cores[(a + c * 2) % len(cores)], tomba=rng.uniform(-22, 22), lados=8, seed=a * 5 + c)
        for q, (x, z) in enumerate(((-0.12, -0.05), (0.02, 0.09), (0.12, -0.1), (-0.05, -0.18), (0.16, 0.12), (-0.17, 0.13))): fm.fruta(p, x, 0.6, z, qual, r, q * 67, cor=cores[q % len(cores)], tomba=18 * (-1) ** q, seed=4 * q)


@peca('saco_farinha', 0.48, 0.42, 0.62)
def sacoFarinha(b):
    saco(b.m, 0, 0, 0, 1.0)
    b.m.chapa([(-0.05, 0.2), (0.0, 0.13), (0.05, 0.2), (0.0, 0.31)], 0.185, 0.197, 'HayDark')


@peca('sacos_pilha', 1.25, 0.85, 0.78)
def sacosPilha(b):
    k = b.m
    for x, z, s, c, g in ((-0.38, -0.16, 1.05, 'Canvas', 10), (0.08, -0.18, 1.1, 'MummyCloth', 40), (0.4, 0.0, 0.95, 'ClothKhaki', 80)): saco(k, x, 0, z, s, c, 'Rope', g)
    for x, y, z, yaw, c in ((-0.18, 0.13, 0.2, 80, 'Canvas'),):
        with k.frame(x, y, z, yaw): k.rings([[(math.cos(math.tau * i / 8) * r, max(-0.13, math.sin(math.tau * i / 8) * r * 0.75), h) for i in range(8)] for r, h in ((0.05, -0.33), (0.045, -0.28), (0.15, -0.22), (0.19, -0.02), (0.17, 0.18), (0.08, 0.25))], c, smooth=True)


def cesto(k, r, h, cor='Rope', aro='LogLight', n=14):
    p = [(r * 0.72, 0), (r * 0.8, h * 0.25), (r * 0.88, h * 0.25), (r * 0.9, h * 0.5), (r * 0.94, h * 0.5), (r * 0.96, h * 0.82), (r, h * 0.82), (r, h), (r * 0.88, h), (r * 0.84, h * 0.6)]
    k.torneia(p, lambda i, q: aro if i in (6, 7) else (cor, 'DuneShadow')[(q + i) % 2], n, liso=False)


@peca('cesto_frutas', 0.56, 0.56, 0.42)
def cestoFrutas(b):
    with fm.dentro(b, False) as p:
        fm.cesta(p, 0, 0, 0, 0.255, 0.28)
        for s in (-1, 1): p.cano([(s * 0.25, 0.22, -0.07), (s * 0.272, 0.27, -0.055), (s * 0.272, 0.315, 0.0), (s * 0.272, 0.27, 0.055), (s * 0.25, 0.22, 0.07)], 0.011, 'LogLight', 7)
        lista = ('maca', 'laranja', 'manga', 'limao', 'maca', 'goiaba', 'laranja', 'maca', 'limao', 'laranja', 'manga', 'maca', 'laranja', 'limao')
        for q, n in enumerate(lista):
            a, r = q * 2.39996, 0.054 * math.sqrt(q) + 0.012
            fm.fruta(p, math.cos(a) * r, 0.318 - r * 0.34, math.sin(a) * r, n, {'manga': 0.056, 'limao': 0.043}.get(n, 0.053), q * 47, tomba=(q * 31) % 50 - 20, seed=q + 1)
        fm.penca(p, 0.13, 0.392, 0.06, 5, 0.17, 235, -8)


def paozinho(k, x, y, z, w, h, d, yaw=0, cor='DesertSandDark'):
    with k.frame(x, y, z, yaw):
        k.rings([[(math.cos(math.tau * i / 8) * r * d / 2, max(-0.12, math.sin(math.tau * i / 8)) * r * h + 0.12 * h, t * w / 2) for i in range(8)] for r, t in ((0.3, -1), (0.8, -0.8), (1, -0.35), (1, 0.35), (0.8, 0.8), (0.3, 1))], cor, smooth=True)
        for t in (-0.45, 0, 0.45): k.viga((-d * 0.15, h * 1.105, t * w / 2 - 0.014), (d * 0.15, h * 1.105, t * w / 2 + 0.014), 0.022, 0.012, 'DuneLight', 0)


@peca('cesto_pao', 0.44, 0.44, 0.32, onde='tampo', solido=None)
def cestoPao(b):
    with fm.dentro(b, False) as p:
        fm.cesta(p, 0, 0, 0, 0.19, 0.15, filas=5, fundo=0.5)
        n = 20
        pano_ = lambda f, y, o: [(math.cos(math.tau * k / n) * (f + o * math.cos(k * math.pi / 2.5)), y + 0.012 * math.sin(k * 1.9), math.sin(math.tau * k / n) * (f + o * math.cos(k * math.pi / 2.5))) for k in range(n)]
        volta_ = lambda *q: (lambda r: r + r[:1])(pano_(*q))
        fm.lamina(p, [volta_(0.02, 0.09, 0), volta_(0.13, 0.098, 0), volta_(0.176, 0.13, 0.003), volta_(0.192, 0.163, 0.004), volta_(0.207, 0.15, 0.006), volta_(0.21, 0.12, 0.008), volta_(0.211, 0.107, 0.008)], lambda a, k: 'Red' if a == 5 or a == 4 and k % 2 else 'EyeWhite')
        for x, y, z, g, c, l in ((-0.065, 0.1, 0.03, 12, 0.27, 0.115), (0.07, 0.1, -0.02, -14, 0.27, 0.11), (0.0, 0.165, 0.0, 62, 0.24, 0.1)): fm.paoDe(p, x, y, z, c, l, 0.088, 90 + g, ('DesertSandDark', 'LogLight')[g > 50], 4)
        for s in (-1, 1): p.cano([(math.cos(a) * 0.196 * 1.0, 0.13 + math.sin(a) * 0.17, s * 0.012 + 0.006 * math.sin(a * 9 + s)) for a in (math.pi * k / 14 for k in range(15))], 0.0095, ('LogLight', 'WoodLight')[s > 0], 6)


@peca('prateleira_parede', 1.2, 0.28, 0.5, onde='parede', solido=None, tampos=[(0.42, -0.55, 0.55, 0.05, 0.24)])
def prateleiraParede(b):
    k = b.m
    for y in (0.08, 0.38): k.quina(-0.6, y, 0, 0.6, y + 0.04, 0.27, 'PlankDark')
    for x in (-0.45, 0.45):
        k.quina(x - 0.025, 0, 0, x + 0.025, 0.5, 0.03, 'WoodDark')
        for y in (0.0, 0.3): k.viga((x, y + 0.0, 0.025) if y else (x, 0.012, 0.012), (x, y + 0.08, 0.22), 0.035, 0.035, 'WoodDark')
    for i, x in enumerate((-0.32, -0.16, 0.0)): pote(k, x, 0.12, 0.13, 0.068, 0.2, ('Clay', 'PlasterCream', 'CastleRoof')[i])
    for i in range(3): k.torneia([(0.08, 0), (0.09, 0.012)], ('PlasterWhite', 'PlasterCream')[i % 2], 10, (0.24, 0.12 + i * 0.012, 0.13))


@peca('panelas_parede', 1.24, 0.15, 0.63, onde='parede', solido=None)
def panelasParede(b):
    with b.frame(0, -0.14, 0): varalPanelas(b.m)


def varalPanelas(k):
    k.quina(-0.6, 0.66, 0, 0.6, 0.76, 0.035, 'WoodDark')
    k.torneia([(0.012, -0.58), (0.012, 0.58)], ferro, 6, (0, 0.67, 0.09), 'x')
    for x in (-0.5, 0, 0.5): cx(k, x, 0.655, 0.055, 0.03, 0.03, 0.09, ferro, ch=0)
    for x, r, cor in ((-0.4, 0.16, 'CopperWorn'), (0.02, 0.13, ferro), (0.36, 0.11, 'CopperWorn')):
        y = 0.62 - r * 2.1 - 0.06
        cy = y + r
        k.torneia([(r, 0.03), (r, 0.045), (r * 0.8, 0.13)], cor, 14, (x, cy, 0), 'z')
        k.torneia([(r * 1.05, 0.02), (r * 1.05, 0.035)], cor, 14, (x, cy, 0), 'z')
        k.viga((x, cy + r * 0.95, 0.04), (x, 0.645, 0.04), 0.03, 0.014, 'BarkDark', 0)
        k.argola((x, 0.655, 0.075), 0.03, 0.006, ferro, 8, 'x', 3)
    k.tube((0.54, 0.24, 0.06), (0.54, 0.65, 0.08), 0.01, 0.012, 6, 'BarkDark')
    k.blob((0.54, 0.2, 0.065), (0.05, 0.06, 0.03), 'MetalLight', 0)


@peca('carnes_teto', 1.3, 0.34, 1.0, onde='teto', solido=None)
def carnesTeto(b):
    with fm.dentro(b, False) as p:
        for x in (-0.5, 0.5):
            p.torno([(0.045, -0.02), (0.045, -0.005), (0.04, 0)], ferro, 12, (x, 0, 0))
            p.cano([(x, -0.015, 0), (x, -0.045, 0)], 0.012, ferro, 8)
            for q in range(6):
                c = Vector((x, -0.062 - q * 0.034, 0))
                g = lambda t: Vector((math.cos(t) * 0.013, math.sin(t) * 0.023, 0)) if q % 2 else Vector((0, math.sin(t) * 0.023, math.cos(t) * 0.013))
                p.cano([c + g(math.tau * k / 8) for k in range(8)], 0.0045, ferro, 5, fechado=True)
        p.cano([(-0.64, -0.28, 0), (-0.62, -0.28, 0), (0.62, -0.28, 0), (0.64, -0.28, 0)], [0.022, 0.03, 0.03, 0.022], 'WoodDark', 12)
        for x in (-0.5, 0.5): p.torno([(0.032, -0.02), (0.035, -0.012), (0.035, 0.012), (0.032, 0.02)], ferro, 14, (x, -0.28, 0), 'x')

        def gancho(x, y): p.cano([(x, -0.262, 0.034), (x, -0.246, 0.012), (x, -0.25, -0.018), (x, -0.285, -0.036), (x, y + 0.045, -0.02), (x, y + 0.012, 0.0), (x, y - 0.012, 0.012), (x, y + 0.004, 0.026)], [0.004, 0.006, 0.006, 0.006, 0.006, 0.006, 0.005, 0.002], ferro, 6)
        for x, s in ((-0.43, 1.0), (0.42, 0.88)):
            gancho(x, -0.36)
            fm.pernil(p, x, -0.345, 0, s, giro=12 if x < 0 else -20)
        for q, x in enumerate((-0.2, -0.09)):
            gancho(x, -0.35)
            p.cano([(x, -0.33, 0.012), (x, -0.36, 0.0)], 0.006, 'Rope', 5)
            fm.linguica(p, (x, -0.355, 0), (x + 0.008, -0.92 + 0.1 * q, 0.01), 4 - q, 0.033, (('Brick', 'RotFlesh'), ('HullRed', 'BossReserved04'))[q], lados=10)
        gancho(0.05, -0.35)
        for q in range(7):
            t = q / 6
            linhaZ = 0.012 * math.sin(q * 1.9)
            if q < 6: p.aneis([[(0.05 + u * 0.062, y, linhaZ + v) for u, v in ((-1, -0.018), (-0.9, -0.026), (0.9, -0.026), (1, -0.018), (1, 0.018), (0.9, 0.026), (-0.9, 0.026), (-1, 0.018))] for y in (-0.37 - t * 0.42, -0.375 - (t + 1 / 6) * 0.42)], ('RotFlesh', 'PlasterPeach', 'Meat', 'PlasterPeach', 'RotFlesh', 'CharMouth')[q], (True, True), True)
        p.cano([(0.05, -0.33, 0.012), (0.05, -0.378, 0.0)], 0.006, 'Rope', 5)
        gancho(0.2, -0.35)
        p.torno([(0.012, -0.35), (0.04, -0.37), (0.062, -0.42), (0.066, -0.5), (0.062, -0.6), (0.04, -0.645), (0.012, -0.66)], 'Brick', 14, (0.2, 0, 0))
        for q in range(6): p.torno([(0.063, -0.415 - q * 0.036), (0.0695, -0.42 - q * 0.036), (0.063, -0.425 - q * 0.036)], 'Rope', 14, (0.2, 0, 0), tampas=(False, False))
        for q in range(4): p.cano([(0.2 + math.cos(q * 1.57 + 0.8) * 0.03, -0.366, math.sin(q * 1.57 + 0.8) * 0.03), (0.2 + math.cos(q * 1.57 + 0.8) * 0.068, -0.44, math.sin(q * 1.57 + 0.8) * 0.068), (0.2 + math.cos(q * 1.57 + 0.8) * 0.068, -0.59, math.sin(q * 1.57 + 0.8) * 0.068), (0.2 + math.cos(q * 1.57 + 0.8) * 0.03, -0.652, math.sin(q * 1.57 + 0.8) * 0.03)], 0.0045, 'Rope', 4)


@peca('ervas_teto', 1.3, 0.22, 0.86, onde='teto', solido=None)
def ervasTeto(b):
    with fm.dentro(b, False) as p:
        for x in (-0.5, 0.5):
            p.torno([(0.035, -0.025), (0.035, -0.006), (0.03, 0)], 'WoodDark', 12, (x, 0, 0))
            fm.corda(p, (x, -0.01, 0), (x, -0.25, 0), 0.011)
            for q in range(3): p.torno([(0.027, -0.006), (0.032, 0), (0.027, 0.006)], 'Rope', 10, (x - 0.012 + q * 0.012, -0.25, 0), 'x', tampas=(False, False))
        p.cano([(-0.64, -0.255, 0.004), (-0.3, -0.248, 0), (0.1, -0.252, -0.004), (0.4, -0.247, 0), (0.64, -0.252, 0.003)], [0.021, 0.025, 0.024, 0.026, 0.02], 'BarkLight', 10)

        def laco(x):
            p.torno([(0.026, -0.005), (0.031, 0), (0.026, 0.005)], 'Rope', 10, (x, -0.25, 0), 'x', tampas=(False, False))
            p.cano([(x, -0.27, 0), (x, -0.35, 0)], 0.006, 'Rope', 5)
        for q, (x, tipo, cores, h) in enumerate(((-0.52, 'folha', ('MossGreen', 'Cactus'), 0.42), (-0.17, 'espiga', ('FleaLight', 'FleaDark'), 0.42), (0.18, 'folha', ('JungleGrassDark', 'JungleGrass'), 0.46), (0.52, 'espiga', ('HayDark', 'Hay'), 0.4))):
            laco(x)
            fm.maco(p, x, -0.37, 0, h, 0.098, tipo, cores, q + 2)
        for x, s in ((-0.345, 0), (0.0, 1), (0.35, 0)):
            laco(x)
            p.cano([(x, -0.34, 0), (x, -0.72, 0)], [0.008, 0.004], 'KhakiLight' if s == 0 else 'Rope', 5)
            if s == 0:
                for q in range(8): fm.alho(p, x + (0.024 if q % 2 else -0.024), -0.385 - q * 0.043, 0.012 * (q % 3 - 1), 0.028, giro=q * 45)
            else:
                for q in range(15): fm.pimenta(p, x, -0.36 - q * 0.023, 0, 0.09, q * 137.5, ('Red', 'HullRed', 'MushroomRed')[q % 3], cai=50)


@peca('forja', 1.9, 1.16, 1.5, frente=0.8, solido=[(-0.95, 0, -0.58, 0.95, 0.9, 0.5), (-0.62, 0.9, -0.58, 0.62, 1.5, -0.36)])
def forja(b):
    k = b.m
    k.quina(-0.62, 0, -0.56, 0.62, 0.78, 0.44, 'CastleStoneDark')
    pedras(k, -0.62, 0.62, 0.0, 0.26, 0.44, 0.26, semente=4)
    pedras(k, -0.62, -0.28, 0.26, 0.78, 0.44, 0.26, (0.3, 0.5), semente=5)
    pedras(k, 0.28, 0.62, 0.26, 0.78, 0.44, 0.26, (0.3, 0.5), semente=6)
    k.chapa([(-0.28, 0.26), (0.28, 0.26), (0.28, 0.55), (0.17, 0.7), (-0.17, 0.7), (-0.28, 0.55)], 0.44, 0.452, 'Soot')
    k.quina(-0.3, 0.7, 0.43, 0.3, 0.78, 0.48, 'CastleStone')
    for z0, z1 in ((-0.58, -0.36), (0.3, 0.5)): k.quina(-0.68, 0.78, z0, 0.68, 0.94, z1, 'CastleStoneLight')
    for x in (-0.56, 0.56): k.quina(x - 0.12, 0.78, -0.36, x + 0.12, 0.94, 0.3, 'CastleStoneLight')
    k.quina(-0.62, 0.94, -0.58, 0.62, 1.42, -0.38, 'CastleStoneDark')
    k.quina(-0.68, 1.41, -0.58, 0.68, 1.5, -0.33, 'CastleStone')
    pedras(k, -0.62, 0.62, 0.94, 1.41, -0.38, 0.235, semente=8)
    k.quad((-0.44, 0.84, 0.3), (0.44, 0.84, 0.3), (0.44, 0.84, -0.36), (-0.44, 0.84, -0.36), 'Soot')
    rng = random.Random(3)
    for i in range(24):
        x, z = -0.35 + 0.14 * (i % 6) + rng.uniform(-0.03, 0.03), -0.27 + 0.16 * (i // 6) + rng.uniform(-0.03, 0.03)
        quente = math.hypot(x + 0.03, z + 0.03) < 0.23
        (b.mg if quente else k).blob((x, 0.855 + (0.04 if quente else 0), z), rng.uniform(0.05, 0.08), ('Ember', 'Fire', 'Ember')[i % 3] if quente else 'Soot', 0, 0.2, i)
    k.viga((0.05, 0.93, 0.0), (0.3, 1.0, 0.56), 0.04, 0.014, ferro, 0)
    for x in (0.72, 0.92):
        for z in (-0.32, 0.26): cx(k, x, 0, z, 0.05, 0.95, 0.05, 'WoodDark')
        cx(k, x, 0.85, -0.03, 0.045, 0.08, 0.6, 'WoodDark')
    gota = lambda s, y: [(0.82 + math.cos(t) * 0.115 * s, y, -0.02 + math.sin(t) * 0.3 * s) for t in [math.tau * i / 12 for i in range(12)]]
    k.rings([gota(1, 0.66), gota(1, 0.7)], 'WoodLight')
    k.rings([gota(0.95, 0.7), gota(0.8, 0.74), gota(0.95, 0.79), gota(0.8, 0.84), gota(0.95, 0.89)], 'Leather')
    k.rings([gota(1, 0.89), gota(1, 0.93)], 'WoodLight')
    k.tube((0.76, 0.78, -0.02), (0.5, 0.86, -0.02), 0.04, 0.03, 8, ferro)
    k.viga((0.82, 0.94, 0.0), (0.82, 1.02, 0.5), 0.045, 0.045, 'PlankDark')


@peca('bigorna', 0.8, 0.5, 0.88)
def bigorna(b):
    k = b.m
    k.torneia([(0.24, 0), (0.22, 0.05), (0.21, 0.5)], 'BarkDark', 10, liso=False)
    k.torneia([(0.2, 0.499), (0.19, 0.512)], 'LogEnd', 10, tampas=(False, True), liso=False)
    k.torneia([(0.222, 0.4), (0.226, 0.45)], ferro, 10, liso=False)
    k.quina(-0.17, 0.51, -0.12, 0.17, 0.57, 0.12, ferro)
    k.rings([[(-0.13, 0.57, 0.1), (0.13, 0.57, 0.1), (0.13, 0.57, -0.1), (-0.13, 0.57, -0.1)], [(-0.08, 0.65, 0.055), (0.08, 0.65, 0.055), (0.08, 0.65, -0.055), (-0.08, 0.65, -0.055)], [(-0.15, 0.73, 0.075), (0.15, 0.73, 0.075), (0.15, 0.73, -0.075), (-0.15, 0.73, -0.075)]], ferro)
    k.quina(-0.24, 0.73, -0.085, 0.2, 0.83, 0.085, 'MetalDark', '', 'SteelGrayLight')
    k.rings([[(0.2, 0.73 + 0.09 * (0.5 + math.sin(t) * 0.5), math.cos(t) * 0.075) for t in [math.tau * i / 8 for i in range(8)]], [(0.3, 0.775 + 0.035 * math.sin(t), math.cos(t) * 0.05) for t in [math.tau * i / 8 for i in range(8)]], [(0.4, 0.805 + 0.008 * math.sin(t), math.cos(t) * 0.01) for t in [math.tau * i / 8 for i in range(8)]]], 'MetalLight')
    k.quina(-0.4, 0.78, -0.06, -0.24, 0.83, 0.06, 'MetalLight')
    cx(k, -0.06, 0.83, 0.0, 0.05, 0.05, 0.11, 'MetalLight')
    k.viga((-0.07, 0.855, 0.05), (-0.02, 0.855, 0.24), 0.022, 0.022, 'PlankLight', 0)


def bancada(k, w, d, h, tons=medias, pe='WoodDark', semente=1):
    tabuas(k, -w / 2, h - 0.09, -d / 2, w / 2, h, d / 2, 3, 'z', tons, semente)
    for x in (-w / 2 + 0.12, w / 2 - 0.12):
        for z in (-d / 2 + 0.09, d / 2 - 0.09): cx(k, x, 0, z, 0.11, h - 0.09, 0.11, pe)
        cx(k, x, h - 0.2, 0, 0.06, 0.11, d - 0.29, pe)
    for z in (-d / 2 + 0.09, d / 2 - 0.09): cx(k, 0, h - 0.2, z, w - 0.35, 0.11, 0.06, pe)
    tabuas(k, -w / 2 + 0.03, 0.18, -d / 2 + 0.05, w / 2 - 0.03, 0.22, d / 2 - 0.05, 3, 'z', escuras, semente)


@peca('bancada_ferreiro', 1.8, 0.72, 1.14, tampos=[(0.9, -0.1, 0.8, -0.3, 0.3)], frente=0.7)
def bancadaFerreiro(b):
    k = b.m
    bancada(k, 1.8, 0.68, 0.9, escuras, 'BarkDark')
    cx(k, -0.62, 0.9, 0.1, 0.18, 0.05, 0.18, ferro)
    cx(k, -0.62, 0.95, 0.03, 0.2, 0.15, 0.06, 'MetalLight')
    cx(k, -0.62, 0.95, 0.17, 0.2, 0.15, 0.06, 'MetalLight')
    k.tube((-0.62, 1.0, 0.2), (-0.62, 1.0, 0.34), 0.018, sides=6, color=ferro)
    k.tube((-0.7, 1.0, 0.33), (-0.54, 1.0, 0.33), 0.01, sides=5, color='SteelGrayLight')
    cx(k, -0.28, 0.9, -0.02, 0.07, 0.07, 0.14, 'MetalLight')
    k.viga((-0.28, 0.935, 0.05), (-0.22, 0.915, 0.32), 0.028, 0.028, 'PlankLight', 0)
    for i in range(3):
        for j in range(3 - i): cx(k, -0.45 + j * 0.13 + i * 0.065, 0.22 + i * 0.05, 0.02, 0.11, 0.05, 0.3, ('SteelGrayDark', 'MetalLight')[(i + j) % 2])
    vaso(k, 0.35, 0.22, 0, [(0.16, 0), (0.19, 0.26), (0.2, 0.28)], 'PlankDark', 10, 'Soot')
    for x, z, t in ((0.3, 0.03, -0.05), (0.38, -0.04, 0.07), (0.42, 0.05, 0.03)): k.tube((x, 0.25, z), (x + t, 0.68, z), 0.012, sides=5, color='MetalLight')


@peca('mo_moinho', 1.5, 1.5, 1.35)
def moMoinho(b, giro=16):
    k = b.m
    k.torneia([(0.74, 0), (0.72, 0.06), (0.7, 0.5), (0.74, 0.54), (0.74, 0.6)], lambda i, q: 'CastleStoneLight' if i > 1 else ('CastleStone', 'StoneBlock', 'CastleStoneDark')[(q * 2 + i) % 3], 14, liso=False)
    k.torneia([(0.6, 0.6), (0.6, 0.78), (0.57, 0.8)], 'StoneDust', 18)
    nome = 'mo_gira_%d' % sum(n.startswith('mo_gira_') for n in blocos)
    q = bloco(nome)
    q.pilha.append(b.mat)
    b.marca('gira', nome, 0, 0, 0, 0, giro, 0)
    k = q.m
    k.torneia([(0.6, 0.82), (0.6, 0.99), (0.56, 1.02), (0.12, 1.02), (0.1, 0.96)], 'CastleStoneLight', 18)
    k.torneia([(0.58, 0.79), (0.58, 0.83)], 'CastleStoneDark', 18, tampas=(False, False))
    for r0, a in [(0.18, i * 60) for i in range(6)]:
        with k.frame(0, 1.02, 0, a): k.quina(r0, 0, -0.012, 0.54, 0.004, 0.012, 'CastleStoneDark', 'b', None, 0)
    k.tube((0, 0.95, 0), (0, 1.35, 0), 0.05, sides=8, color='WoodDark')
    k.viga((-0.7, 1.15, 0), (0.7, 1.15, 0), 0.09, 0.09, 'PlankDark')
    for x in (-0.48, 0.48): cx(k, x, 1.02, 0, 0.06, 0.09, 0.06, ferro)
    q.pilha.pop()


@peca('roda_moinho', 1.3, 3.0, 3.17)
def rodaMoinho(b):
    k = b.m
    n, eixo = 12, 1.67
    ponto = lambda a, r, x: (x, eixo + math.cos(a) * r, math.sin(a) * r)
    for x in (-0.3, 0.3):
        for i in range(n):
            a, c = math.tau * i / n, math.tau * (i + 1) / n
            k.rings([[ponto(q, r, x + s) for r, s in ((1.2, -0.04), (1.42, -0.04), (1.42, 0.04), (1.2, 0.04))] for q in (a, c)], 'PlankDark', (False, False))
        for i in range(6):
            a = math.tau * i / 6
            k.viga(ponto(a, 0.1, x), ponto(a, 1.24, x), 0.09, 0.07, 'WoodDark')
    for i in range(n):
        a = math.tau * (i + 0.5) / n
        d = 0.16
        k.rings([[ponto(a + s, r, x) for r, s in ((1.12, 0.0), (1.47, d), (1.485, d + 0.03), (1.14, 0.035))] for x in (-0.262, 0.262)], 'PlankLight')
    k.tube((-0.62, eixo, 0), (0.62, eixo, 0), 0.1, sides=10, color='BarkDark')
    k.tube((-0.4, eixo, 0), (0.4, eixo, 0), 0.17, sides=12, color='WoodDark')
    for x in (-0.55, 0.55):
        for l in (-1, 1): k.viga((x, 0.04, l * 0.75), (x, eixo - 0.05, l * 0.04), 0.14, 0.14, 'BarkDark')
        cx(k, x, 0, 0, 0.16, 0.12, 1.9, 'BarkDark')
        cx(k, x, eixo - 0.24, 0, 0.17, 0.14, 0.4, 'WoodDark')
        cx(k, x, 0.55, 0, 0.1, 0.12, 1.1, 'WoodDark')


@peca('tear', 1.5, 1.1, 1.75, frente=0.7)
def tear(b):
    k = b.m
    for x in (-0.68, 0.68):
        cx(k, x, 0, -0.45, 0.1, 1.75, 0.1, 'WoodDark')
        cx(k, x, 0, 0.42, 0.1, 0.95, 0.1, 'WoodDark')
        for y in (0.14, 0.72): cx(k, x, y, -0.015, 0.06, 0.1, 0.79, 'WoodDark')
        k.viga((x, 1.6, -0.42), (x, 1.6, 0.18), 0.08, 0.08, 'WoodDark')
        k.viga((x, 1.56, 0.12), (x, 1.15, -0.4), 0.06, 0.06, 'WoodDark')
    for y, z, r in ((0.9, 0.42, 0.055), (0.42, 0.36, 0.09), (1.05, -0.45, 0.075), (1.6, 0.12, 0.035)): k.tube((-0.66, y, z), (0.66, y, z), r, sides=8, color='PlankDark')
    cx(k, 0, 1.66, -0.45, 1.27, 0.09, 0.08, 'WoodDark')
    k.rings([[(-0.5, 0.95, 0.44), (0.5, 0.95, 0.44), (0.5, 0.965, 0.44), (-0.5, 0.965, 0.44)], [(-0.5, 1.0, 0.0), (0.5, 1.0, 0.0), (0.5, 1.015, 0.0), (-0.5, 1.015, 0.0)]], 'CastleBanner')
    for z0, y0, z1, y1, cor in ((0.4, 0.971, 0.33, 0.979, 'AgedGold'), (0.25, 0.989, 0.21, 0.993, 'ClothWhite'), (0.12, 1.003, 0.05, 1.011, 'AgedGold')): k.pol([(-0.5, y0 + 0.003, z0), (0.5, y0 + 0.003, z0), (0.5, y1 + 0.003, z1), (-0.5, y1 + 0.003, z1)], cor)
    k.rings([[(-0.5, 0.44, 0.455), (0.5, 0.44, 0.455), (0.5, 0.44, 0.47), (-0.5, 0.44, 0.47)], [(-0.5, 0.93, 0.478), (0.5, 0.93, 0.478), (0.5, 0.93, 0.49), (-0.5, 0.93, 0.49)]], 'CastleBanner')
    k.torneia([(0.11, -0.5), (0.11, 0.5)], 'CastleBanner', 10, (0, 0.42, 0.36), 'x')
    for i in range(17):
        x = -0.48 + 0.06 * i
        k.viga((x, 1.007, 0.0), (x, 1.11, -0.44), 0.012, 0.008, 'MushroomCream', 0)
    k.torneia([(0.09, -0.5), (0.09, 0.5)], 'MushroomCream', 10, (0, 1.05, -0.45), 'x')
    for y in (0.86, 1.22): cx(k, 0, y, 0.0, 1.16, 0.06, 0.05, 'PlankLight')
    for i in range(16): cx(k, -0.5 + i * 0.0667, 0.92, 0.0, 0.012, 0.3, 0.012, 'PlankLight', ch=0)
    for x in (-0.4, 0.4): k.tube((x, 1.28, 0), (x, 1.6, 0.12), 0.007, sides=4, color='Rope')


@peca('bancada_carpinteiro', 1.9, 0.74, 1.05, tampos=[(0.88, 0.0, 0.85, -0.3, 0.3)], frente=0.7)
def bancadaCarpinteiro(b):
    k = b.m
    bancada(k, 1.8, 0.7, 0.88, claras, 'PlankDark', 2)
    cx(k, -0.92, 0.74, 0.12, 0.06, 0.13, 0.4, 'WoodDark')
    cx(k, -0.55, 0.88, 0.0, 0.34, 0.075, 0.09, 'WoodLight')
    k.chapa([(-0.62, 0.95), (-0.55, 0.95), (-0.585, 1.03)], -0.02, 0.02, 'SteelGrayLight')
    k.torneia([(0.018, 0), (0.028, 0.05), (0.01, 0.08)], 'BarkDark', 6, (-0.44, 0.95, 0))
    with k.frame(-0.12, 0.885, 0.1, 25, 90):
        k.chapa([(0, -0.06), (0.36, -0.02), (0.36, 0.03), (0, 0.06)], -0.004, 0.005, 'SteelGrayLight')
        k.chapa([(-0.12, -0.07), (0.0, -0.06), (0.0, 0.06), (-0.11, 0.075), (-0.13, 0.0)], -0.014, 0.014, 'WoodDark')
    rng = random.Random(4)
    for i in range(3): k.quina(-0.7, 0.22 + i * 0.045, -0.2 + i * 0.03, 0.65 - i * 0.1, 0.265 + i * 0.045, 0.12, claras[i % 2])
    for i in range(6): k.argola((-0.7 + rng.random() * 0.45, 0.905, 0.12 + rng.random() * 0.15), 0.022, 0.006, 'LogEnd', 6, 'zx'[i % 2], 3, 0, 260)


@peca('serra_tronco', 1.9, 0.86, 1.2)
def serraTronco(b):
    k = b.m
    for x in (-0.55, 0.55):
        for l in (-1, 1): k.viga((x, 0.02, l * 0.36), (x, 0.96, l * -0.27), 0.08, 0.08, 'WoodDark')
        cx(k, x, 0.22, 0, 0.05, 0.07, 0.52, 'WoodDark')
    k.quina(-0.62, 0.225, -0.03, 0.62, 0.285, 0.03, 'PlankDark')
    lenha(k, (-0.95, 0.73, 0), (0.93, 0.73, 0), 0.165, 'BarkLight', 10)
    k.torneia([(0.168, 0), (0.168, 0.012)], 'LogEnd', 10, (0.17, 0.73, 0), 'x', liso=False)
    with k.frame(0.176, 0.82, 0, 90):
        k.chapa([(-0.36, 0.05), (-0.2, 0.0), (0.2, 0.0), (0.36, 0.05), (0.36, 0.12), (-0.36, 0.12)], -0.005, 0.005, 'SteelGrayLight')
        for l in (-1, 1): k.tube((l * 0.34, 0.1, 0), (l * 0.36, 0.34, 0), 0.018, sides=6, color='PlankLight')
    k.box((0.15, 0.012, 0.0), (0.4, 0.024, 0.3), 'LogEnd', (20, 0, 0))


@peca('pilha_lenha', 1.6, 0.56, 1.06)
def pilhaLenha(b):
    k = b.m
    for x in (-0.76, 0.76): cx(k, x, 0, 0, 0.07, 1.06, 0.4, 'WoodDark')
    for z in (-0.13, 0.13): k.quina(-0.72, 0, z - 0.035, 0.72, 0.07, z + 0.035, 'WoodDark')
    rng = random.Random(9)
    r = 0.09
    for i in range(6):
        m = 8 - i % 2
        for j in range(m):
            x = -(m - 1) * r + j * 2 * r
            if i == 5 and j in (0, 1, 5): continue
            d = rng.uniform(0.0, 0.03)
            lenha(k, (x, 0.155 + i * r * 1.74, -0.25 + d), (x, 0.155 + i * r * 1.74, 0.25 + d - 0.01), r * rng.uniform(0.94, 1.0), rng.choice(('BarkLight', 'BarkDark', 'RoofShingle')), 6)


def rodaCarroca(k, c, r, larg=0.08, raios=8, eixo='x'):
    n = 16
    x, y, z = c
    p = lambda a, q, s: (x + s, y + math.cos(a) * q, z + math.sin(a) * q)
    linhas = [[p(math.tau * i / n, q, s) for q, s in ((r - 0.09, -larg / 2), (r - 0.015, -larg / 2), (r - 0.015, larg / 2), (r - 0.09, larg / 2))] for i in range(n)]
    k.rings(linhas + [linhas[0]], 'WoodDark', (False, False))
    linhas = [[p(math.tau * i / n, q, s) for q, s in ((r - 0.02, -larg * 0.4), (r, -larg * 0.4), (r, larg * 0.4), (r - 0.02, larg * 0.4))] for i in range(n)]
    k.rings(linhas + [linhas[0]], ferro, (False, False))
    for i in range(raios): k.viga(p(math.tau * i / raios, 0.05, 0), p(math.tau * i / raios, r - 0.08, 0), 0.045, 0.045, 'PlankDark', 0)
    k.tube((x - larg * 0.9, y, z), (x + larg * 0.9, y, z), 0.085, 0.075, 8, 'BarkDark')
    k.tube((x - larg * 1.1, y, z), (x + larg * 1.1, y, z), 0.035, sides=6, color=ferro)


@peca('carroca', 1.72, 3.24, 1.4, solido=[(-0.85, 0, -1.55, 0.85, 1.4, 0.55), (-0.55, 0, 0.55, 0.55, 0.85, 1.62)])
def carroca(b):
    k = b.m
    for x in (-0.76, 0.76): rodaCarroca(k, (x, 0.55, -0.45), 0.55, 0.08)
    k.tube((-0.8, 0.55, -0.45), (0.8, 0.55, -0.45), 0.045, sides=8, color='BarkDark')
    tabuas(k, -0.6, 0.72, -1.5, 0.6, 0.78, 0.5, 5, 'x', medias, 1)
    for x in (-0.4, 0.4):
        k.quina(x - 0.05, 0.6, -1.45, x + 0.05, 0.72, 0.5, 'WoodDark')
        k.viga((x, 0.68, 0.45), (x * 1.1, 0.52, 1.6), 0.08, 0.08, 'WoodDark')
    k.viga((-0.52, 0.535, 1.52), (0.52, 0.535, 1.52), 0.06, 0.06, 'WoodDark')
    for x in (-0.4, 0.4): k.viga((x * 1.08, 0.0, 1.35), (x * 1.08, 0.56, 1.35), 0.07, 0.07, 'WoodDark')
    for x in (-0.6, 0.6):
        for z in (-1.45, -0.5, 0.45): cx(k, x, 0.7, z, 0.07, 0.6, 0.07, 'WoodDark')
        tabuas(k, x - 0.02, 0.82, -1.48, x + 0.02, 1.22, 0.48, 2, 'y', medias, 2, 0)
    tabuas(k, -0.57, 0.82, 0.43, 0.57, 1.22, 0.47, 2, 'y', medias, 3, 0)
    for x, z, s, c, g in ((-0.28, -0.05, 1.0, 'Canvas', 20), (0.28, 0.08, 0.95, 'MummyCloth', 50), (0.05, -0.45, 0.9, 'ClothKhaki', 0)): saco(k, x, 0.78, z, s, c, 'Rope', g)
    with k.frame(0.05, 0.78, -1.08):
        caixoteCorpo(k, 0.6, 0.45, 0.5)
        tabuas(k, -0.29, 0.43, -0.24, 0.29, 0.465, 0.24, 3, 'z', claras, 1)


@peca('barraca_mercado', 2.5, 1.7, 2.6, frente=0.8, tampos=[(0.95, -1.05, -0.45, 0.1, 0.6)], solido=[(-1.2, 0, 0.0, 1.2, 0.95, 0.7), (-1.2, 0, -0.75, -1.05, 2.3, -0.6), (1.05, 0, -0.75, 1.2, 2.3, -0.6), (-1.2, 0.95, 0.6, -1.08, 2.3, 0.72), (1.08, 0.95, 0.6, 1.2, 2.3, 0.72)])
def barracaMercado(b):
    k = b.m
    for x in (-1.13, 1.13):
        cx(k, x, 0, -0.68, 0.09, 2.4, 0.09, 'WoodDark')
        cx(k, x, 0, 0.65, 0.09, 2.1, 0.09, 'WoodDark')
        k.viga((x, 2.425, -0.72), (x, 2.035, 0.78), 0.07, 0.07, 'WoodDark')
    for y, z in ((2.34, -0.68), (2.02, 0.65)): cx(k, 0, y, z, 2.17, 0.08, 0.07, 'WoodDark')
    tabuas(k, -1.2, 0.89, 0.02, 1.2, 0.95, 0.72, 3, 'z', claras, 1)
    tabuas(k, -1.08, 0.08, 0.62, 1.08, 0.89, 0.66, 4, 'y', medias, 2, 0)
    for x in (-1.13, 1.13): k.quina(x - 0.045, 0, 0.05, x + 0.045, 0.89, 0.12, 'WoodDark')
    n, pontos = 10, ((-0.8, 2.5), (-0.1, 2.33), (0.8, 2.09))
    for i in range(n):
        x0, x1 = -1.25 + 0.25 * i, -1.0 + 0.25 * i
        cor = ('CastleBanner', 'MushroomCream')[i % 2]
        k.rings([[(x0, y, z), (x1, y, z), (x1, y + 0.022, z), (x0, y + 0.022, z)] for z, y in pontos], cor, (True, True))
        for z, y, e in ((0.8, 2.11, 1), (-0.8, 2.52, -1)):
            with k.frame((x0 + x1) / 2, y, z, 0 if e > 0 else 180): k.chapa([(-0.125, 0), (-0.125, -0.14), (-0.06, -0.21), (0.06, -0.21), (0.125, -0.14), (0.125, 0)], 0, 0.02, cor)
    rng = random.Random(3)
    for x, cores in ((-0.05, ('Red', 'MushroomRed')), (0.42, ('Gold', 'BlossomYellowDark')), (0.88, ('CropGreen', 'LeafMid'))):
        with k.frame(x, 0.95, 0.36):
            for z in (-0.2, 0.2): k.quina(-0.21, 0, z - 0.015, 0.21, 0.11, z + 0.015, 'PlankDark')
            for l in (-0.195, 0.195): k.quina(l - 0.015, 0, -0.185, l + 0.015, 0.11, 0.185, 'PlankDark')
            k.quad((-0.18, 0.06, 0.185), (0.18, 0.06, 0.185), (0.18, 0.06, -0.185), (-0.18, 0.06, -0.185), 'HayDark')
            for i in range(9): k.blob((-0.115 + 0.115 * (i % 3), 0.1 + rng.random() * 0.02, -0.115 + 0.115 * (i // 3)), 0.06, cores[i % 2], 0, smooth=True)


@peca('poco', 1.9, 1.7, 2.75)
def poco(b):
    k = b.m
    n = 12
    tons = ('CastleStone', 'StoneBlock', 'CastleStoneDark', 'Concrete')
    for f in range(3):
        for i in range(n):
            a, c = math.tau * (i + (f % 2) * 0.5) / n + 0.02, math.tau * (i + 1 + (f % 2) * 0.5) / n - 0.02
            y0, y1, r = f * 0.25, f * 0.25 + 0.24, 0.8 - 0.02 * f
            k.hull([(math.cos(t) * q, y, math.sin(t) * q) for t in (a, c) for q in (0.58, r) for y in (y0, y1)], tons[(i * 3 + f) % 4])
    k.torneia([(0.585, 0.739), (0.84, 0.74), (0.86, 0.77), (0.86, 0.84), (0.83, 0.87), (0.59, 0.87), (0.58, 0.745)], 'CastleStoneLight', 16, tampas=(False, False), liso=False)
    k.torneia([(0.6, 0.3), (0.6, 0.45)], 'DeepBlue', 14, tampas=(False, True), liso=False)
    for x in (-0.72, 0.72):
        cx(k, x, 0.8, 0, 0.12, 1.5, 0.12, 'WoodDark')
        k.viga((x, 1.95, 0), (x, 2.28, 0.32), 0.06, 0.06, 'WoodDark')
        k.viga((x, 1.95, 0), (x, 2.28, -0.32), 0.06, 0.06, 'WoodDark')
    k.quina(-0.92, 2.56, -0.05, 0.92, 2.66, 0.05, 'WoodDark')
    for l in (-1, 1):
        for i in range(4):
            t0, t1 = i / 4, (i + 1.12) / 4
            p = lambda t: (2.7 - 0.55 * t, l * 0.8 * t)
            (y0, z0), (y1, z1) = p(t0), p(min(t1, 1.04))
            k.hull([(x, y + s, z) for x in (-0.94, 0.94) for (y, z, s) in ((y0, z0, 0.0), (y0, z0, 0.035), (y1, z1, 0.02), (y1, z1, 0.06))], ('CastleRoof', 'ClothNavy')[i % 2])
    k.tube((-0.78, 1.5, 0), (0.86, 1.5, 0), 0.05, sides=8, color='PlankDark')
    k.torneia([(0.075, -0.16), (0.085, 0), (0.075, 0.16)], 'Rope', 10, (0, 1.5, 0), 'x')
    k.viga((0.86, 1.5, 0), (0.86, 1.24, 0.08), 0.04, 0.04, ferro, 0)
    k.tube((0.84, 1.25, 0.08), (0.95, 1.25, 0.08), 0.02, sides=6, color='PlankLight')
    k.tube((0.08, 1.5, 0.0), (0.08, 1.24, 0), 0.012, sides=5, color='Rope')
    vaso(k, 0.08, 0.93, 0, [(0.09, 0), (0.125, 0.2)], 'PlankDark', 10, 'WoodDark')
    k.torneia([(0.123, 0.13), (0.128, 0.17)], ferro, 10, (0.08, 0.93, 0), tampas=(False, False))
    k.argola((0.08, 1.12, 0), 0.12, 0.008, ferro, 8, 'z', 4, 0, 180)


@peca('chafariz', 3.0, 3.0, 2.45, solido=[(-1.2, 0, -1.2, 1.2, 0.2, 1.2), *[(-0.75 if e else s * 1.32 - 0.16, 0, s * 1.32 - 0.16 if e else -0.75, 0.75 if e else s * 1.32 + 0.16, 0.62, s * 1.32 + 0.16 if e else 0.75) for e in (0, 1) for s in (-1, 1)], *[(u * 0.98 - 0.23, 0, v * 0.98 - 0.23, u * 0.98 + 0.23, 0.62, v * 0.98 + 0.23) for u in (-1, 1) for v in (-1, 1)], (-0.3, 0, -0.3, 0.3, 2.4, 0.3), (-0.6, 1.36, -0.6, 0.6, 1.54, 0.6)])
def chafariz(b):
    k = b.m
    n = 16
    k.torneia([(1.5, 0), (1.5, 0.12), (1.38, 0.16), (1.34, 0.46), (1.44, 0.52), (1.44, 0.6), (1.4, 0.62), (1.18, 0.62), (1.16, 0.2)], lambda i, q: 'CastleStoneLight' if i in (0, 1, 4, 5, 6) else ('CastleStone', 'StoneBlock')[q % 2], n, liso=False)
    espelho = lambda r, y: b.ma.pol([(math.sin(math.tau * i / n) * r, y, math.cos(math.tau * i / n) * r) for i in range(n)], 'WaterShallow')
    espelho(1.175, 0.5)
    tanque(b, 0, 0.5, 0, 1.16, fundo=0.3)
    k.torneia([(0.34, 0.2), (0.34, 0.62), (0.22, 0.7), (0.17, 1.0), (0.24, 1.25), (0.3, 1.3)], 'CastleStone', 12)
    k.torneia([(0.26, 1.28), (0.72, 1.44), (0.76, 1.5), (0.74, 1.54), (0.64, 1.54), (0.3, 1.42)], 'CastleStoneLight', n, liso=False)
    espelho(0.66, 1.515)
    tanque(b, 0, 1.515, 0, 0.64, fundo=0.12)
    k.torneia([(0.13, 1.4), (0.1, 1.75), (0.16, 1.85), (0.28, 1.92), (0.29, 1.97), (0.2, 1.97)], 'CastleStone', 12)
    k.rings([[(math.cos(math.tau * i / 6) * r, y, math.sin(math.tau * i / 6) * r) for i in range(6)] for r, y in ((0.08, 1.95), (0.13, 2.1), (0.12, 2.25), (0.01, 2.44))], 'CastleStoneLight')
    for i in range(6):
        a = math.tau * (i + 0.5) / 6
        cx(k, math.cos(a) * 0.71, 1.5, math.sin(a) * 0.71, 0.11, 0.05, 0.11, 'CastleStone', ch=0)
        queda(b, math.cos(a) * 0.74, 1.56, math.sin(a) * 0.74, 90 - math.degrees(a), 0.11, 0.2, estilo='fio')
    queda(b, 0, 1.975, 0, 0, 0.29, 0.15, estilo='sino')
    luz(b, 0, 0.85, 0, 'LumeTeal', 5.0, 0.9, 0.04, 0.6)


def bocaLareira(b, w, h, fundo, y0, centro=0.0):
    k = b.m
    k.quina(centro - w / 2, y0, 0.03, centro + w / 2, y0 + h, 0.06, 'Soot', 'edbct', None, 0)
    for l in (-1, 1):
        x = centro + l * (w / 2 - 0.006)
        k.quad(*[(x, y, z) for y, z in (((y0, fundo), (y0, 0.03), (y0 + h, 0.03), (y0 + h, fundo)) if l < 0 else ((y0, 0.03), (y0, fundo), (y0 + h, fundo), (y0 + h, 0.03)))], 'BasaltDark')
    k.quad(*[(centro + x, y0 + h - 0.006, z) for x, z in ((-w / 2, 0.03), (w / 2, 0.03), (w / 2, fundo - 0.004), (-w / 2, fundo - 0.004))], 'Soot')
    for x in (-0.24, 0.24):
        cx(k, centro + x, y0 + 0.05, 0.3, 0.03, 0.035, 0.36, ferro, ch=0)
        cx(k, centro + x, y0, 0.46, 0.035, 0.2, 0.035, ferro, ch=0)
        cx(k, centro + x, y0, 0.16, 0.035, 0.07, 0.035, ferro, ch=0)
        k.blob((centro + x, y0 + 0.215, 0.46), 0.03, latao, 0)
    k.quina(centro - 0.34, y0, 0.12, centro + 0.34, y0 + 0.03, 0.5, 'AshBark', 'b')
    lenha(k, (centro - 0.36, y0 + 0.14, 0.24), (centro + 0.34, y0 + 0.14, 0.22), 0.058, 'BarkDark')
    lenha(k, (centro - 0.33, y0 + 0.14, 0.38), (centro + 0.36, y0 + 0.14, 0.39), 0.055, 'BarkLight')
    lenha(k, (centro - 0.3, y0 + 0.24, 0.33), (centro + 0.28, y0 + 0.25, 0.29), 0.052, 'BarkDark')
    rng = random.Random(5)
    for i in range(9): b.mg.blob((centro - 0.26 + 0.065 * i, y0 + 0.045, 0.24 + rng.random() * 0.16), 0.035, ('Ember', 'Fire')[i % 3 == 1], 0, 0.2, i)


@peca('lareira_pedra', 2.0, 0.86, 1.5, onde='parede', frente=0.8, tampos=[(1.5, -0.95, 0.95, 0.08, 0.5)])
def lareiraPedra(b):
    k = b.m
    k.quina(-0.98, 0, 0, 0.98, 0.08, 0.85, 'CastleStoneDark')
    for l in (-1, 1):
        k.quina(min(l * 0.5, l * 0.9), 0.08, 0, max(l * 0.5, l * 0.9), 0.94, 0.52, 'CastleStoneDark', 'b')
        pedras(k, min(l * 0.5, l * 0.9), max(l * 0.5, l * 0.9), 0.08, 0.94, 0.52, 0.215, (0.2, 0.34), semente=3 + l, alto=0.035)
        with k.frame(l * 0.9, 0, 0.26, l * 90): pedras(k, -0.26, 0.26, 0.08, 0.94, 0, 0.215, (0.2, 0.34), semente=7 + l, alto=0.03)
    k.quina(-0.9, 0.94, 0, 0.9, 1.4, 0.52, 'CastleStoneDark')
    for i in range(7):
        x = -0.6 + 0.2 * i
        k.rings([[(x - 0.092, 0.88 if 0 < i < 6 else 0.9, z), (x + 0.092, 0.88 if 0 < i < 6 else 0.9, z), (x + 0.097, 1.12 + (0.05 if i == 3 else 0), z), (x - 0.097, 1.12 + (0.05 if i == 3 else 0), z)] for z in (0.4, 0.575 + (0.03 if i == 3 else 0))], ('CastleStoneLight', 'CastleStone')[i % 2])
    for x0, x1 in ((-0.9, -0.7), (0.7, 0.9)): pedras(k, x0, x1, 0.94, 1.17, 0.52, 0.23, (0.3, 0.4), semente=9, alto=0.035)
    pedras(k, -0.9, 0.9, 1.17, 1.4, 0.52, 0.23, (0.24, 0.4), semente=11, alto=0.035)
    k.quina(-1.0, 1.39, 0, 1.0, 1.5, 0.64, 'WoodDark')
    bocaLareira(b, 1.0, 0.8, 0.52, 0.08)


@peca('lareira_nobre', 2.6, 0.95, 2.0, onde='parede', frente=1.0, tampos=[(1.62, -1.2, 1.2, 0.36, 0.62)])
def lareiraNobre(b):
    k = b.m
    k.quina(-1.28, 0, 0, 1.28, 0.1, 0.94, 'CastleStone')
    for l in (-1, 1):
        k.quina(min(l * 0.62, l * 1.12), 0.1, 0, max(l * 0.62, l * 1.12), 1.1, 0.5, 'CastleStoneLight', 'b')
        cx(k, l * 0.88, 0.1, 0.57, 0.36, 0.16, 0.24, 'CastleStone')
        k.torneia([(0.11, 0), (0.125, 0.03), (0.1, 0.06), (0.09, 0.64), (0.12, 0.7), (0.12, 0.74)], 'CastleStoneLight', 10, (l * 0.88, 0.26, 0.58))
        cx(k, l * 0.88, 0.99, 0.57, 0.34, 0.13, 0.25, 'CastleStone')
    k.quina(-1.12, 1.1, 0, 1.12, 1.5, 0.56, 'CastleStoneLight')
    k.almofada(-0.68, 0.68, 1.16, 1.45, 0.56, 0.02, 0.04, 1, 'CastleStone', 'CastleStoneDark')
    brasao(k, 0, 1.32, 0.579, 0.55, esp=0.012)
    for l in (-1, 1): losango(k, l * 0.45, 1.305, 0.579, 0.1, 0.16, 'AgedGold', 0.012)
    k.quina(-1.22, 1.5, 0, 1.22, 1.55, 0.64, 'CastleStone')
    k.quina(-1.3, 1.55, 0, 1.3, 1.62, 0.72, 'CastleStoneLight')
    k.rings([[(-1.05, 1.62, 0.32), (1.05, 1.62, 0.32), (1.05, 1.62, 0), (-1.05, 1.62, 0)], [(-0.85, 2.0, 0.26), (0.85, 2.0, 0.26), (0.85, 2.0, 0), (-0.85, 2.0, 0)]], 'CastleStoneLight')
    bocaLareira(b, 1.24, 1.0, 0.5, 0.1)
