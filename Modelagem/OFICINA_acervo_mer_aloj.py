from OFICINA_mer_base import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, venezianas, dobradica, puxador, chapaR, inox


@mer('beliche_aco', 2.07, 1.15, 1.77, frente=0.7, variantes=2)
def belicheAco(p, rng, i):
    velha(p, rng, ZM_moveis.beliche, yaw=90, manta=('ClothOlive', 'ClothNavy')[i], arrumada=True)
    manta = p.k.slots.index(('ClothOlive', 'ClothNavy')[i])
    for v in {v for f in p.k.bm.faces if f.material_index == manta for v in f.verts}: v.co.y -= 0.005


@refaz('armario_vestiario', 0.88, 0.54, 1.92, 'armário de vestiário com duas portas, venezianas e cadeado', frente=0.7, variantes=4, familia='meridiano')
def armarioVestiario(p, rng, i):
    cor, lado = (('LabTeal', 'VerdigrisDark'), ('JumpOrange', 'RoofTileDark'), ('SteelGrayLight', 'SteelGrayDark'), ('RoofBlue', 'BossReserved05'))[i]
    for x in (-0.4, 0.4):
        for z in (-0.215, 0.19): p.bloco(x - 0.022, 0, z - 0.022, x + 0.022, 0.1, z + 0.022, 'SteelGrayDark')
    p.bloco(-0.43, 0.09, -0.25, 0.43, 1.88, 0.22, cor, 0.008)
    p.prisma([(-0.255, 1.875), (0.245, 1.875), (0.245, 1.893), (-0.255, 1.92)], 'x', -0.44, 0.44, lado)
    p.bloco(-0.42, 0.12, 0.215, 0.42, 1.865, 0.2235, 'CharLens')
    for s in (-1, 1):
        x = s * 0.212
        chapaR(p, x, 0.993, 0.222, 0.414, 0.02, 1.73, 0.012, cor, 0.006, 2, eixo='z')
        z = 0.242
        for y0 in (1.52, 0.22): venezianas(p, x - 0.12, x + 0.12, y0, y0 + 0.19, z, 5, cor, lado)
        p.bloco(x - 0.15, 0.5, z - 0.003, x + 0.15, 0.506, z + 0.003, lado, em='d')
        p.bloco(x - 0.15, 1.38, z - 0.003, x + 0.15, 1.386, z + 0.003, lado, em='d')
        p.bloco(x - 0.045, 1.42, z - 0.002, x + 0.045, 1.48, z + 0.005, 'EyeWhite', em='d')
        p.texto('%02d' % (1 + i * 2 + (s < 0)), (x, 1.45, z + 0.0065), 0.036, 'Rubber', em='d')
        h = x - s * 0.155
        chapaR(p, h, 0.98, z - 0.002, 0.045, 0.01, 0.19, 0.012, 'MetalLight', 0.003, 2, eixo='z', liso=False)
        puxador(p, h, 1.02, z + 0.008, 0.075, 'SteelGrayDark', True, 0.006, 0.02)
        for y in (0.3, 0.98, 1.68): dobradica(p, x + s * 0.212, y, z - 0.006, lado, 0.08, 0.008)
        if (i + s) % 2 or i == 3:
            p.cano([(h - 0.012, 0.935, z + 0.012), (h - 0.012, 0.96, z + 0.012), (h + 0.012, 0.96, z + 0.012), (h + 0.012, 0.935, z + 0.012)], 0.003, 'MetalLight', 5, 0.008, em='d')
            p.bloco(h - 0.02, 0.9, z + 0.004, h + 0.02, 0.938, z + 0.021, 'Brass', 0.006, em='d')
    p.bloco(-0.0045, 0.13, 0.22, 0.0045, 1.86, 0.236, lado)
    if i == 1: p.bloco(0.13, 1.1, 0.241, 0.29, 1.3, 0.2445, 'Paper', em='d')
    if i in (0, 2): p.bloco(-0.3, 1.12, 0.241, -0.18, 1.24, 0.2445, 'Hazard', em='d')


@mer('banco_vestiario', 1.60, 0.39, 0.45)
def bancoVestiario(p, rng, i): velha(p, rng, ZM_sala.banco_vestiario, coisas=False)


@mer('mesa_refeitorio', 2.00, 1.54, 0.76, tampos=[(0.76, -0.95, 0.95, -0.35, 0.35)], frente=0.4, variantes=2)
def mesaRefeitorio(p, rng, i): velha(p, rng, ZM_tundra_pecas.mesa_cantina, posta=0, cor=('PlasterMint', 'PlasterWhite')[i], banco=('JumpOrange', 'LabTeal')[i])


@mer('fogao_industrial', 1.40, 0.91, 0.92, frente=0.8)
def fogaoIndustrial(p, rng, i): velha(p, rng, ZM_deserto_pecas.fogao_industrial)


@mer('geladeira', 0.68, 0.71, 1.68, frente=0.7, variantes=2)
def geladeira(p, rng, i):
    cor = ('PlasterMint', 'EyeWhite')[i]
    p.bloco(-0.3, 0, -0.29, 0.3, 0.09, 0.24, 'MetalDark')
    p.bloco(-0.34, 0.07, -0.33, 0.34, 1.68, 0.25, cor, 0.04)
    for y0, y1 in ((0.1, 1.12), (1.145, 1.655)):
        p.bloco(-0.32, y0, 0.24, 0.32, y1, 0.262, 'ClothBlack')
        p.bloco(-0.335, y0, 0.26, 0.335, y1, 0.33, cor, 0.028)
    for a, b in ((0.78, 1.05), (1.21, 1.44)):
        p.bloco(-0.285, a, 0.32, -0.25, b, 0.372, 'MetalLight', 0.01)
        for y in (a + 0.02, b - 0.02): p.torno([(0.012, 0.318), (0.012, 0.35)], 'MetalDark', 6, (-0.267, y, 0), 'z')
    p.bloco(0.12, 1.53, 0.322, 0.28, 1.57, 0.338, 'MetalLight')
    for x, y, c, g in ((0.05, 0.86, 'PlasterWhite', 4), (0.2, 0.92, 'HotSpark', -6)):
        with p.frame(x, y, 0.3335, 0, 90):
            with p.frame(0, 0, 0, g): pagina(p, 0.13, 0.17, 4, c, seed=3)


@refaz('pia_inox', 2.00, 0.72, 1.23, 'bancada de inox com cuba, torneira, prateleira e espelho', tampos=[(0.9, -0.95, 0.1, -0.28, 0.3)], frente=0.7, familia='meridiano')
def piaInox(p, rng, i):
    m, e = 'SteelGrayLight', 'SteelGrayDark'
    for x in (-0.94, 0.0, 0.94):
        for z in (-0.29, 0.29):
            p.cano([(x, 0.04, z), (x, 0.87, z)], 0.019, m, 10)
            p.torno([(0.03, 0), (0.03, 0.01), (0.014, 0.018), (0.014, 0.05)], 'Rubber', 12, (x, 0, z))
    p.bloco(-0.96, 0.28, -0.31, 0.96, 0.3, 0.31, m)
    for z in (-0.31, 0.31): p.bloco(-0.96, 0.262, z - 0.006, 0.96, 0.3, z + 0.006, m)
    x0, x1, z0, z1 = 0.3, 0.8, -0.22, 0.24
    for a, c, b, d in ((-1.0, x0, -0.35, 0.35), (x1, 1.0, -0.35, 0.35), (x0, x1, -0.35, z0), (x0, x1, z1, 0.35)): p.bloco(a, 0.868, b, c, 0.9, d, m)
    p.bloco(-1.0, 0.85, 0.335, 1.0, 0.898, 0.356, m, 0.0)
    q4 = lambda k, y: [(x, y, z) for x, z in ((x0 + k, z0 + k), (x1 - k, z0 + k), (x1 - k, z1 - k), (x0 + k, z1 - k))]
    p.aneis([q4(0.19, 0.655), q4(0.036, 0.663), q4(-0.012, 0.862), q4(-0.012, 0.9045), q4(0.006, 0.9045), q4(0.016, 0.89), q4(0.045, 0.68), q4(0.18, 0.672)], m)
    p.torno([(0.03, 0.674), (0.03, 0.679), (0.012, 0.677)], e, 14, (0.55, 0, 0.01))
    p.cano([(0.55, 0.66, 0.01), (0.55, 0.5, 0.01), (0.55, 0.44, -0.08), (0.55, 0.5, -0.17), (0.55, 0.5, -0.33)], 0.024, 'EyeWhite', 10, 0.06)
    p.bloco(-1.0, 0.89, -0.355, 1.0, 1.1, -0.335, m, 0.0)
    p.bloco(-1.0, 1.09, -0.36, 1.0, 1.11, -0.32, m, 0.006)
    p.torno([(0.03, 0.9), (0.03, 0.915), (0.018, 0.925), (0.016, 0.98)], m, 14, (0.55, 0, -0.27))
    p.cano([(0.55, 0.96, -0.27), (0.55, 1.18, -0.27), (0.55, 1.22, -0.2), (0.55, 1.2, -0.1), (0.55, 1.12, -0.07)], 0.013, m, 10, 0.07)
    for s in (-1, 1):
        p.torno([(0.022, 0.9), (0.02, 0.94), (0.014, 0.95), (0.014, 0.965)], m, 12, (0.55 + s * 0.11, 0, -0.27))
        for g in (0, 90): p.cano([(0.55 + s * 0.11 - 0.03 * math.cos(math.radians(g)), 0.963, -0.27 - 0.03 * math.sin(math.radians(g))), (0.55 + s * 0.11 + 0.03 * math.cos(math.radians(g)), 0.963, -0.27 + 0.03 * math.sin(math.radians(g)))], 0.0065, m, 6)
        p.torno([(0.008, 0.963), (0.007, 0.972)], ('LightBlade', 'Red')[s > 0], 8, (0.55 + s * 0.11, 0, -0.27), em='d')
    for x, r, h in ((-0.6, 0.15, 0.16), (-0.18, 0.12, 0.12)):
        p.torno([(r * 0.92, 0.3), (r, 0.315), (r, 0.3 + h), (r * 1.05, 0.303 + h), (r * 0.96, 0.303 + h), (r * 0.94, 0.33)], m, 20, (x, 0, 0))
        for s in (-1, 1): p.cano([(x + s * (r - 0.005), 0.27 + h, -0.03), (x + s * (r + 0.04), 0.27 + h, -0.03), (x + s * (r + 0.04), 0.27 + h, 0.03), (x + s * (r - 0.005), 0.27 + h, 0.03)], 0.007, e, 6, 0.012, em='d')


@mer('chuveiro_box', 1.02, 1.02, 2.13, solido=[(-0.5, 0, -0.5, 0.5, 2.1, -0.44), (-0.5, 0, -0.5, -0.44, 2.1, 0.5), (0.44, 0, -0.5, 0.5, 2.1, 0.5), (-0.5, 0, -0.5, 0.5, 0.08, 0.5)], frente=0.6)
def chuveiroBox(p, rng, i):
    p.bloco(-0.5, 0, -0.5, 0.5, 0.05, 0.5, 'EyeWhite', 0.008)
    p.bloco(-0.44, 0.045, -0.44, 0.44, 0.056, 0.43, 'WinterShade')
    p.torno([(0.05, 0.05), (0.045, 0.063)], 'MetalDark', 12)
    for x0, z0, x1, z1 in ((-0.5, -0.5, 0.5, -0.455), (-0.5, -0.455, -0.455, 0.5), (0.455, -0.455, 0.5, 0.5)):
        p.bloco(x0, 0.049, z0, x1, 2.1, z1, 'PlasterMint')
    for y in (0.55, 1.05, 1.55):
        p.bloco(-0.456, y - 0.006, -0.456, 0.456, y + 0.006, -0.449, 'EyeWhite')
        for s in (-1, 1): p.bloco(s * 0.4525 - 0.0035, y - 0.006, -0.449, s * 0.4525 + 0.0035, y + 0.006, 0.46, 'EyeWhite')
    for x0, z0, x1, z1 in ((-0.507, -0.507, 0.507, -0.447), (-0.507, -0.447, -0.447, 0.507), (0.447, -0.447, 0.507, 0.507)): p.bloco(x0, 2.1, z0, x1, 2.13, z1, 'SteelGrayLight')
    p.cano([(-0.48, 2.115, 0.48), (0.48, 2.115, 0.48)], 0.013, 'MetalLight', 8)
    velha(p, rng, ZM_sala.chuveiro, z=-0.458, altura=1.98, ralo=False)
    n = 13
    linhas = [[(-0.44 + k * 0.032, y, 0.48 + (0.022 if k % 2 else -0.022) * f) for k in range(n)] for y, f in ((2.105, 0.7), (1.2, 0.9), (0.2, 1.1))]
    p.folha(linhas, 'PlasterSky', 0.008)


@mer('vaso_sanitario', 0.45, 0.68, 0.88, frente=0.6)
def vasoSanitario(p, rng, i): velha(p, rng, ZM_sala.vaso)


@mer('pia_banheiro', 0.56, 0.44, 1.40, onde='parede', frente=0.6, solido=[(-0.28, 0, 0, 0.28, 0.45, 0.44)])
def piaBanheiro(p, rng, i): velha(p, rng, ZM_sala.pia)


@mer('varal_macacoes', 1.76, 0.55, 1.78, frente=0.5)
def varalMacacoes(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.85 - 0.025, 0.05, -0.025, s * 0.85 + 0.025, 1.76, 0.025, 'MetalPlateDark')
        p.bloco(s * 0.85 - 0.03, 0, -0.27, s * 0.85 + 0.03, 0.055, 0.27, 'MetalPlateDark', 0.008)
    p.cano([(-0.88, 1.74, 0), (0.88, 1.74, 0)], 0.02, 'MetalLight', 8)
    p.bloco(-0.83, 0.2, -0.14, 0.83, 0.225, 0.14, 'MetalPlateDark')
    p.bloco(-0.85, 0.16, -0.02, 0.85, 0.2, 0.02, 'MetalPlateDark')
    for q in range(4):
        x, cor = -0.6 + q * 0.4, ('JumpOrange', 'JumpOrange', 'LabTeal', 'JumpOrange')[q]
        with p.frame(x, 0, 0, (58, 66, 54, 62)[q]):
            p.cano([(0, 1.62, 0), (0, 1.7, 0), (0, 1.755, 0.018), (0, 1.77, 0), (0, 1.75, -0.018)], 0.006, 'MetalLight', 5)
            anel = lambda y, a, c, cx=0.0: [(cx + math.cos(math.tau * (k + 0.5) / 10) * a, y, math.sin(math.tau * (k + 0.5) / 10) * c) for k in range(10)]
            p.cano([(-0.16, 1.585, 0), (0, 1.65, 0), (0.16, 1.585, 0)], 0.011, 'WoodLight', 6)
            p.aneis([anel(1.585, 0.09, 0.06), anel(1.645, 0.085, 0.062), anel(1.645, 0.066, 0.045), anel(1.6, 0.06, 0.04)], 'ClothBlack')
            p.aneis([anel(1.605, 0.075, 0.052), anel(1.57, 0.165, 0.07), anel(1.52, 0.2, 0.08), anel(1.2, 0.175, 0.085), anel(1.0, 0.185, 0.09), anel(0.92, 0.19, 0.09)], cor, liso=True)
            p.aneis([anel(1.14, 0.185, 0.094), anel(1.1, 0.188, 0.096)], 'ClothBlack')
            for s in (-1, 1):
                p.aneis([anel(0.96, 0.095, 0.085, s * 0.092), anel(0.65, 0.082, 0.072, s * 0.1), anel(0.36, 0.08, 0.075, s * 0.105)], cor, liso=True)
                p.aneis([anel(0.47, 0.085, 0.079, s * 0.103), anel(0.42, 0.085, 0.079, s * 0.104)], 'PlasterWhite')
                p.cano([(s * 0.17, 1.55, 0), (s * 0.225, 1.45, 0.005), (s * 0.24, 1.2, 0.015), (s * 0.235, 0.98, 0.035)], [0.055, 0.058, 0.05, 0.046], cor, 8)
            p.barra((0, 1.56, 0.066), (0, 1.0, 0.093), 0.016, 0.01, 'MetalLight')
            p.bloco(0.06, 1.34, 0.066, 0.14, 1.42, 0.088, 'PlasterWhite')
        if q != 2:
            for s in (-1, 1): bota(p, x + s * 0.065, 0.0, 0, 'Rubber', 0.225)


@mer('luminaria_teto', 1.34, 0.30, 0.16, onde='teto', solido=None, luz=(0, -0.45, 0))
def luminariaTeto(p, rng, i): velha(p, rng, ZM_tecnica.lampada_teto, haste=0.02, w=1.3)


@mer('luminaria_parede', 0.26, 0.30, 0.23, onde='parede', solido=None, luz=(0, 0.05, 0.4))
def luminariaParede(p, rng, i):
    p.torno([(0.06, 0), (0.06, 0.018), (0.045, 0.028)], 'SteelGrayDark', 12, (0, 0.24, 0), 'z')
    p.cano([(0, 0.24, 0.02), (0, 0.3, 0.09), (0, 0.29, 0.155), (0, 0.235, 0.165)], 0.012, 'SteelGrayDark', 8, 0.03)
    p.torno([(0.024, 0.25), (0.04, 0.215), (0.125, 0.12), (0.13, 0.1), (0.118, 0.1), (0.034, 0.2)], lambda q, s: 'JumpOrange' if q < 3 else 'EyeWhite', 14, (0, 0, 0.165))
    p.torno([(0.02, 0.2), (0.045, 0.15), (0.05, 0.115), (0.03, 0.08)], 'HotSpark', 10, (0, 0, 0.165), em='g')


@mer('lampada_gaiola', 0.19, 0.19, 0.34, onde='teto', solido=None, luz=(0, -0.45, 0))
def lampadaGaiola(p, rng, i):
    p.torno([(0.05, 0.0), (0.05, -0.03), (0.02, -0.04)], 'MetalDark', 10)
    p.cano([(0, -0.03, 0), (0, -0.09, 0)], 0.012, 'MetalDark', 6)
    p.torno([(0.04, -0.08), (0.06, -0.1), (0.06, -0.14), (0.045, -0.145)], 'MechaYellow', 10)
    p.torno([(0.03, -0.14), (0.055, -0.19), (0.055, -0.24), (0.03, -0.28)], 'HotSpark', 10, em='g')
    for q in range(3):
        a = math.pi * q / 3
        c, s, baixo = math.cos(a), math.sin(a), -0.315 - q * 0.006
        p.cano([(c * 0.055, -0.135, s * 0.055), (c * 0.085, -0.19, s * 0.085), (c * 0.08, -0.27, s * 0.08), (c * 0.035, baixo, s * 0.035), (-c * 0.035, baixo, -s * 0.035), (-c * 0.08, -0.27, -s * 0.08), (-c * 0.085, -0.19, -s * 0.085), (-c * 0.055, -0.135, -s * 0.055)], 0.006, 'MetalLight', 5)
    p.cano([(math.cos(math.tau * k / 12) * 0.086, -0.22, math.sin(math.tau * k / 12) * 0.086) for k in range(12)], 0.006, 'MetalLight', 5, fechado=True)


@mer('luz_emergencia', 0.21, 0.18, 0.22, onde='parede', solido=None, luz=(0, 0.11, 0.35))
def luzEmergencia(p, rng, i): velha(p, rng, ZM_tecnica.lampada_emergencia)


@mer('luz_mesa_portatil', 0.20, 0.21, 0.42, onde='tampo', solido=None, luz=(0, 0.3, 0.0))
def luzPortatil(p, rng, i):
    p.torno([(0.09, 0), (0.1, 0.02), (0.1, 0.1), (0.08, 0.12)], 'MechaYellow', 12)
    p.torno([(0.06, 0.12), (0.06, 0.29)], 'Flash', 12, em='g')
    p.torno([(0.085, 0.29), (0.09, 0.31), (0.05, 0.35)], 'ClothBlack', 12)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        p.cano([(math.cos(a) * 0.085, 0.11, math.sin(a) * 0.085), (math.cos(a) * 0.085, 0.3, math.sin(a) * 0.085)], 0.007, 'MetalDark', 5)
    p.cano([(-0.075, 0.3, 0), (-0.075, 0.41, 0), (0.075, 0.41, 0), (0.075, 0.3, 0)], 0.009, 'MetalDark', 6, 0.03)
    p.torno([(0.016, 0.095), (0.014, 0.112)], 'HullRed', 8, (0, 0.06, 0), 'z')


@mer('prancheta', 0.25, 0.35, 0.04, onde='tampo', solido=None)
def pranchetaMesa(p, rng, i): prancheta(p)


@mer('pasta_papeis', 0.30, 0.36, 0.07, onde='tampo', solido=None, variantes=2)
def pastaPapeis(p, rng, i): pasta(p, cor=('KhakiLight', 'PlasterPeach')[i], n=(3, 1)[i])


@mer('folhas_soltas', 0.43, 0.36, 0.03, onde='tampo', solido=None, variantes=2)
def folhasSoltas(p, rng, i):
    for q, (x, z, g, c) in enumerate(((-0.09, 0.02, -9, 'Paper'), (0.08, -0.015, 12, 'PlasterWhite'), (0.0, 0.03, -2, 'Paper'))[i:]):
        with p.frame(x, q * 0.0055, z, g * (1 - 2 * i)): pagina(p, 0.21, 0.29, 6, c, seed=q + i * 5, curva=0.008)


@fino('telefone', 0.23, 0.19, 0.14, onde='tampo', solido=None, variantes=3, familia='meridiano')
def telefoneMesa(p, rng, i):
    cor = ('ClothBlack', 'CrabShell', 'MummyCloth')[i]
    f = lambda y, w, d, z, r=0.03: [(u, y, z + v) for u, v in cantosFina(w, d, r, 3)]
    p.aneis([f(0.004, 0.17, 0.16, 0.0), f(0.01, 0.182, 0.172, 0.0), f(0.022, 0.182, 0.172, 0.0), f(0.045, 0.165, 0.145, -0.008), f(0.07, 0.135, 0.09, -0.03), f(0.084, 0.118, 0.062, -0.04), f(0.088, 0.105, 0.05, -0.04)], cor, liso=True)
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.01, 0), (0.01, 0.006)], 'Rubber', 8, (sx * 0.068, 0, sz * 0.062), em='d')
        for z in (-0.056, -0.024): p.torno([(0.006, 0.08), (0.007, 0.1), (0.004, 0.106)], cor, 8, (sx * 0.042, 0, z))
    with p.frame(0, 0.0635, 0.037, 0, 27):
        p.torno([(0.05, -0.03), (0.052, -0.012), (0.052, 0.002), (0.048, 0.005)], cromado, 24)
        p.torno([(0.047, 0.004), (0.046, 0.0065), (0.018, 0.0068)], 'EyeWhite', 24)
        for k in range(10):
            a = math.radians(-60 + k * 30)
            c = (math.sin(a) * 0.035, 0, math.cos(a) * 0.035)
            p.torno([(0.0075, 0.0066), (0.0075, 0.0092), (0.0052, 0.0092), (0.005, 0.0072)], lambda q, w: cor if q < 2 else 'EyeWhite', 9, c, em='d')
        p.torno([(0.02, 0.0065), (0.018, 0.0105), (0.008, 0.0115)], cromado, 16)
        p.torno([(0.0135, 0.0112), (0.012, 0.0122)], ('Bone', 'EyeWhite', 'CrabShell')[i], 14, em='d')
        p.cano([(0.036, 0.006, 0.028), (0.03, 0.011, 0.022)], 0.0025, cromado, 5, em='d')
    varreFina(p, suaveFina([(-0.082, 0.106, -0.04), (-0.05, 0.118, -0.04), (0, 0.123, -0.04), (0.05, 0.118, -0.04), (0.082, 0.106, -0.04)], 3), 0.024, 0.02, cor, (0, 0, 1), 0.008, n=3, liso=True)
    for s in (-1, 1): p.torno([(0.022, 0.082), (0.0255, 0.086), (0.0255, 0.094), (0.02, 0.104), (0.012, 0.114)], cor, 16, (s * 0.088, 0, -0.04))
    m = 44
    eixo = suaveFina([(-0.1, 0.086, -0.045), (-0.108, 0.04, -0.05), (-0.103, 0.011, -0.06), (-0.075, 0.009, -0.088), (-0.04, 0.012, -0.086)], m // 4)
    p.cano([(q.x + math.cos(k * 1.9) * 0.0045, q.y + (math.sin(k * 1.9) * 0.0045 if q.y > 0.02 else abs(math.sin(k * 1.9)) * 0.005), q.z + math.sin(k * 1.9) * 0.0045) for k, q in enumerate(eixo)], 0.0018, cor, 4, em='d')


@mer('maquina_escrever', 0.42, 0.36, 0.28, onde='tampo')
def maquinaEscrever(p, rng, i):
    p.prisma([(-0.17, 0.012), (0.18, 0.012), (0.19, 0.035), (0.03, 0.085), (0.0, 0.14), (-0.17, 0.14)], 'x', -0.17, 0.17, 'LabTeal', encolhe=0.01)
    for sx in (-1, 1):
        for z in (-0.12, 0.13): p.torno([(0.018, 0), (0.018, 0.02)], 'Rubber', 8, (sx * 0.12, 0, z))
    a = math.degrees(math.atan2(0.05, 0.16))
    for f in range(4):
        z = 0.168 - f * 0.034
        y = 0.036 + (0.188 - z) * 0.3
        for k in range(9): p.bloco(-0.135 + k * 0.0305 + 0.005 * (f % 2), y, z - 0.011, -0.113 + k * 0.0305 + 0.005 * (f % 2), y + 0.017, z + 0.011, 'EyeWhite' if (k + f) % 11 else 'HullRed')
    p.torno([(0.032, -0.19), (0.032, 0.19)], 'ClothBlack', 12, (0, 0.158, -0.08), 'x')
    for s in (-1, 1): p.torno([(0.024, 0.19 if s > 0 else -0.208), (0.024, 0.208 if s > 0 else -0.19)], 'MetalLight', 10, (0, 0.158, -0.08), 'x')
    p.bloco(-0.105, 0.15, -0.121, 0.105, 0.28, -0.113, 'PlasterWhite')
    for q in range(3): p.bloco(-0.075 + 0.03 * (q == 2), 0.255 - q * 0.02, -0.114, 0.08, 0.261 - q * 0.02, -0.1085, 'StoneDust')
    p.cano([(0.19, 0.165, -0.06), (0.2, 0.19, -0.02)], 0.006, 'MetalLight', 6)


@fino('luminaria_mesa', 0.17, 0.23, 0.42, onde='tampo', solido=None, luz=(0, 0.26, 0.09), variantes=4, familia='meridiano')
def luminariaMesa(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.9):
        if i < 2:
            cor = ('PaintGreen', 'JumpOrange')[i]
            p.torno([(0.078, 0), (0.08, 0.006), (0.078, 0.018), (0.06, 0.026), (0.02, 0.032), (0.016, 0.05)], cor, 20, (0, 0, -0.045))
            cot, om = (0, 0.24, -0.105), (0, 0.05, -0.045)
            topo = (0, 0.415, 0.0)
            for s in (-1, 1):
                p.barra((s * 0.011, om[1], om[2]), (s * 0.011, cot[1], cot[2]), 0.006, 0.01, cromado)
                p.barra((s * 0.011, cot[1], cot[2]), (s * 0.011, topo[1], topo[2]), 0.006, 0.01, cromado)
                p.cano([(s * 0.02, 0.075, -0.03), (s * 0.02, 0.17, -0.068)], 0.0045, 'SteelGrayDark', 6, em='d')
            for c in (om, cot, topo): p.torno([(0.013, -0.021), (0.015, -0.017), (0.015, 0.017), (0.013, 0.021)], 'SteelGrayDark', 12, c, 'x')
            with p.frame(0, 0.41, 0.012, 0, -28):
                p.torno([(0.014, 0.045), (0.024, 0.036), (0.028, 0.0), (0.03, -0.02), (0.052, -0.045), (0.073, -0.085), (0.08, -0.108), (0.076, -0.11), (0.066, -0.085), (0.025, -0.03)], lambda q, k: cor if q < 6 else 'EyeWhite', 20)
                p.torno([(0.02, -0.03), (0.032, -0.058), (0.028, -0.085), (0.002, -0.096)], 'TorchGlow', 12, em='g')
        else:
            vidro, metal = (('PineLight', 'Brass'), ('BossReserved07', 'BrassDark'))[i - 2]
            p.torno([(0.074, 0), (0.078, 0.008), (0.07, 0.016), (0.03, 0.026), (0.014, 0.045), (0.02, 0.06), (0.011, 0.078), (0.0095, 0.2), (0.016, 0.215), (0.0095, 0.23), (0.0085, 0.33)], metal, 18, (0, 0, -0.035))
            p.cano(suaveFina([(0, 0.33, -0.035), (0, 0.385, -0.03), (0, 0.4, 0.005), (0, 0.392, 0.025)], 3), 0.0075, metal, 8)
            m = 10
            arco = [(math.cos(math.pi * k / m), math.sin(math.pi * k / m)) for k in range(m + 1)]
            p.folha([[(x, 0.29 + s_ * 0.095 * e, 0.03 + c * 0.082 * e) for c, s_ in arco] for x, e in ((-0.094, 0.72), (-0.09, 0.93), (-0.08, 1.0), (0.08, 1.0), (0.09, 0.93), (0.094, 0.72))], vidro, 0.005, avesso='EyeWhite')
            for z in (-0.052, 0.112): p.cano([(-0.08, 0.289, z), (0.08, 0.289, z)], 0.004, metal, 6)
            p.cano([(-0.055, 0.325, 0.03), (0.055, 0.325, 0.03)], 0.016, 'TorchGlow', 10, em='g')
            p.torno([(0.012, 0.372), (0.012, 0.39), (0.006, 0.4)], metal, 10, (0, 0, 0.026))
            p.cano([(0.03, 0.31, 0.06), (0.03, 0.235, 0.06)], 0.0014, metal, 4, em='d')
            p.torno([(0.002, 0.24), (0.006, 0.232), (0.004, 0.222)], metal, 8, (0.03, 0, 0.06), em='d')


@mer('caneca_mer', 0.11, 0.09, 0.10, onde='tampo', solido=None, variantes=3)
def canecaMer(p, rng, i):
    caneca(p, 0, 0, 0, 0, ('EyeWhite', 'LabTeal', 'JumpOrange')[i])
    p.torno([(0.0412, 0.034), (0.0412, 0.05)], ('JumpOrange', 'EyeWhite', 'EyeWhite')[i], 10, tampas=(False, False))


@mer('garrafa_termica', 0.16, 0.12, 0.32, onde='tampo', solido=None, variantes=2)
def garrafaTermica(p, rng, i):
    cor = ('HullRed', 'LabTeal')[i]
    p.torno([(0.05, 0), (0.055, 0.012), (0.055, 0.21), (0.04, 0.245), (0.04, 0.25)], lambda q, s: 'MetalLight' if q == 0 else cor, 14)
    p.torno([(0.0565, 0.06), (0.0565, 0.075)], 'EyeWhite', 14)
    p.torno([(0.043, 0.247), (0.043, 0.3), (0.036, 0.312)], 'EyeWhite', 14)
    p.cano([(-0.05, 0.2, 0), (-0.09, 0.195, 0), (-0.09, 0.08, 0), (-0.05, 0.07, 0)], 0.01, 'ClothBlack', 6, 0.02)


@mer('bandeja_amostras', 0.43, 0.29, 0.17, onde='tampo', solido=None)
def bandejaAmostras(p, rng, i):
    p.bloco(-0.21, 0, -0.14, 0.21, 0.012, 0.14, 'SteelGrayLight')
    for x0, z0, x1, z1 in ((-0.215, -0.145, 0.215, -0.13), (-0.215, 0.13, 0.215, 0.145), (-0.215, -0.13, -0.2, 0.13), (0.2, -0.13, 0.215, 0.13), (-0.007, -0.13, 0.007, 0.13), (-0.2, -0.007, -0.007, 0.007), (0.007, -0.007, 0.2, 0.007)): p.bloco(x0, 0.001, z0, x1, 0.04, z1, 'SteelGrayDark')
    cristal_lume(p, -0.1, 0.012, -0.065, 0.38)
    p.bola((0.1, 0.04, -0.065), (0.06, 0.034, 0.042), 'CavernRock', 1, liso=False, treme=0.14, seed=2)
    p.bola((-0.1, 0.036, 0.065), (0.055, 0.03, 0.04), 'Sandstone', 1, liso=False, treme=0.14, seed=5)
    cristal_lume(p, 0.1, 0.012, 0.065, 0.3, 'LumeViolet')


@mer('fitas_rolo', 0.35, 0.23, 0.06, onde='tampo', solido=None)
def fitasRolo(p, rng, i):
    for x, y, z, c in ((-0.075, 0.0, 0.0, 'MetalLight'), (-0.07, 0.028, 0.006, 'JumpOrange'), (0.09, 0.0, 0.045, 'MetalLight')):
        p.torno([(0.09, y), (0.09, y + 0.006), (0.078, y + 0.006), (0.078, y + 0.02), (0.09, y + 0.02), (0.09, y + 0.026)], lambda q, s, c=c: 'RootDark' if q == 2 else c, 16, (x, 0, z))
        p.torno([(0.026, y + 0.02), (0.026, y + 0.0325)], 'ClothBlack', 10, (x, 0, z))
        for k in range(3):
            a = math.tau * k / 3
            p.torno([(0.015, y + 0.02), (0.015, y + 0.0325)], 'RootDark', 8, (x + math.cos(a) * 0.053, 0, z + math.sin(a) * 0.053))


@mer('porta_lapis', 0.09, 0.09, 0.19, onde='tampo', solido=None)
def portaLapis(p, rng, i):
    p.torno([(0.038, 0), (0.042, 0.1), (0.035, 0.1), (0.032, 0.03)], 'LabTeal', 12)
    for q, c in enumerate(('MechaYellow', 'HullRed', 'ClothBlue', 'MechaYellow')):
        a = math.tau * q / 4 + 0.4
        x, z = math.cos(a), math.sin(a)
        p.cano([(x * 0.01, 0.03, z * 0.01), (x * 0.034, 0.155 + 0.01 * (q % 2), z * 0.034)], 0.0048, c, 6)
        p.cano([(x * 0.034, 0.155 + 0.01 * (q % 2), z * 0.034), (x * 0.0385, 0.178 + 0.01 * (q % 2), z * 0.0385)], [0.0048, 0.001], 'PlankLight', 6)


@mer('calculadora', 0.18, 0.22, 0.10, onde='tampo', solido=None)
def calculadora(p, rng, i):
    p.prisma([(-0.11, 0), (0.11, 0), (0.11, 0.02), (-0.04, 0.05), (-0.055, 0.075), (-0.11, 0.075)], 'x', -0.09, 0.09, 'KhakiLight', encolhe=0.006)
    with p.frame(0, 0.021, 0.107, 0, 11.3):
        for f in range(4):
            for k in range(4): p.bloco(-0.07 + k * 0.037, -0.004, -0.032 - f * 0.032, -0.042 + k * 0.037, 0.01, -0.008 - f * 0.032, 'HullRed' if k == 0 and f > 1 else 'MechaGray' if k == 0 else 'EyeWhite')
    with p.frame(0, 0.0625, -0.0465, 0, 59): p.bloco(-0.07, -0.004, -0.01, 0.07, 0.006, 0.01, 'TrinitDark')
    p.torno([(0.02, -0.035), (0.02, 0.035)], 'PlasterWhite', 10, (0, 0.078, -0.085), 'x')


@mer('marmita', 0.23, 0.16, 0.15, onde='tampo', solido=None)
def marmita(p, rng, i):
    p.bloco(-0.1, 0, -0.07, 0.1, 0.06, 0.07, 'MetalLight', 0.016)
    p.bloco(-0.106, 0.055, -0.076, 0.106, 0.068, 0.076, 'SteelGrayLight', 0.006)
    p.bloco(-0.1, 0.064, -0.07, 0.1, 0.11, 0.07, 'MetalLight', 0.016)
    p.bloco(-0.104, 0.105, -0.074, 0.104, 0.12, 0.074, 'JumpOrange', 0.0065)
    for s in (-1, 1): p.bloco(s * 0.108 - 0.006, 0.03, -0.018, s * 0.108 + 0.006, 0.126, 0.018, 'MetalDark')
    p.cano([(-0.108, 0.115, 0), (-0.09, 0.135, 0), (0.09, 0.135, 0), (0.108, 0.115, 0)], 0.007, 'MetalDark', 6)


familias = dict(
    alojamento=['beliche_aco', 'armario_vestiario', 'mesa_refeitorio', 'fogao_industrial', 'geladeira', 'banco_vestiario', 'pia_inox', 'varal_macacoes', 'chuveiro_box', 'vaso_sanitario', 'pia_banheiro'],
    luz=['luminaria_teto', 'luminaria_parede', 'lampada_gaiola', 'luz_emergencia', 'luz_mesa_portatil'],
    tampo=['prancheta', 'pasta_papeis', 'folhas_soltas', 'telefone', 'maquina_escrever', 'luminaria_mesa', 'caneca_mer', 'garrafa_termica', 'bandeja_amostras', 'fitas_rolo', 'porta_lapis', 'calculadora', 'marmita'])

if __name__ == '__main__': oficina(__file__, familias)
