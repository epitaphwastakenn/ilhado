from BICHOS_gente import *
import ilhado_blender

ilhado_blender.glowing.clear()
farol = np.array((0.0, 1.735, 0.262))
no_tronco = lambda q: torso_skin(q, 0.22)
no_quadril = lambda q: torso_skin(q, 0, 0.2)


def lampada(p, aro='BrassDark', caixa='MetalDark'):
    p.tube([farol + (0, 0, -0.05), farol + (0, 0, -0.012), farol + (0, 0, 0.012), farol + (0, 0, 0.016)], [0.05, 0.058, 0.061, 0.054], aro, 'Head', 12, 40)
    p.block(farol + (0, 0.058, -0.02), (0.03, 0.022, 0.05), caixa, 'Head', 0.005)
    p.block(farol + (0, -0.02, -0.055), (0.11, 0.1, 0.03), caixa, 'Head', 0.01)


def cinta_cabeca(p, y, lift, half, tom, tilt=0.0): band(p, y, lift, half, tom, 'Head', True, tilt)


def cinto(p, y=0.955, lift=0.034, half=0.032, tom='Leather', fivela='Brass'):
    band(p, y, lift, half, tom, no_quadril, thickness=0.014)
    p.block(around(0, y, lift + 0.012), (0.078, 0.07, 0.014), fivela, 'Hips', 0.006)
    p.block(around(0, y, lift + 0.018), (0.046, 0.04, 0.014), tom, 'Hips', 0.004)


def alca(p, lado, tom, lift=0.03, wide=0.045, cruza=0.0):
    frente = [around(lado * 22, 0.97, lift), around(lado * (24 + cruza * 10), 1.1, lift), around(lado * (30 + cruza * 16), 1.24, lift), around(lado * 40, 1.325, lift) + (0, 0.012, 0)]
    topo = [np.array((lado * 0.15, 1.385, 0.0))]
    tras = [around(lado * 142, 1.32, lift) + (0, 0.01, 0), around(lado * (152 + cruza * 14), 1.2, lift), around(lado * (158 + cruza * 10), 1.08, lift), around(lado * 160, 0.97, lift)]
    path = np.array(frente + topo + tras)
    rows = []
    for i in range(len(path)):
        t = unit(path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)])
        n = unit(path[i] - np.array((path[i][0] * 0.4, 1.12, 0.0)))
        w = unit(np.cross(t, n)) * wide / 2
        rows.append([path[i] - w, path[i] + w])
    p.sheet(rows, tom, no_tronco, 0.013, 60)
    return path


def bolso(p, a, y, tom, tampa, size=(0.066, 0.085, 0.042), lift=0.052):
    turn = facing(outward(a, y))
    p.block(around(a, y, lift), size, tom, 'Hips', 0.01, turn)
    p.block(around(a, y + size[1] * 0.3, lift + 0.005), (size[0] * 1.08, size[1] * 0.42, size[2] * 1.05), tampa, 'Hips', 0.008, turn)


def joelheira(p, tom, casco):
    for side in (-1, 1):
        cuff(p, side, 0.53, 0.35, 0.016, 0.018, tom, 'leg', steps=2, thickness=0.012)
        c, w, d = leg_at(0.44)
        both = lambda q: leg_skin(np.asarray(q) * (1, 0, 1) + (0, 0.44, 0))
        p.sphere((side * 0.135, 0.445, d + 0.005), (0.086, 0.05, 0.095), casco, both, euler(90), 5, 10, bottom=0.5, shell=0.16)
        p.block((side * 0.135, 0.385, d + 0.036), (0.07, 0.03, 0.018), casco, both, 0.006)


def luvas(p, tom, punho):
    for side in (-1, 1):
        cuff(p, side, 0.9, 0.8, 0.016, 0.02, tom, steps=2, thickness=0.012)
        cuff(p, side, 0.905, 0.878, 0.021, 0.021, punho, steps=1, thickness=0.01)


def rolo(p, centro, raio, voltas, tom, bone, eixo=(1, 0, 0), grosso=0.017, seed=1):
    frame = facing(eixo)
    for v in range(voltas):
        r = raio + 0.01 * math.sin(v * 2.3)
        d = (v - (voltas - 1) / 2) * grosso * 1.55
        path = [np.asarray(centro) + frame @ np.array((math.cos(a) * r, math.sin(a) * r * 1.25, d + 0.006 * math.sin(a * 3 + v))) for a in np.linspace(0, math.tau, 13)]
        p.tube(path, [grosso] * 13, tom, bone, 6, 70, caps=False)
    p.tube([np.asarray(centro) + frame @ np.array((0, raio * 1.25 - 0.045, 0)), np.asarray(centro) + frame @ np.array((0, raio * 1.25 + 0.04, 0))], [(voltas * grosso * 0.95, 0.03)] * 2, tom, bone, 8, 60)


def picareta(p, base, topo, bone, cabo='WoodDark', aco='MetalLight', scale=1.0):
    base, topo = np.asarray(base, float), np.asarray(topo, float)
    d = unit(topo - base)
    lado = unit(np.cross(d, (0, 0, 1)))
    p.tube([base, base + (topo - base) * 0.5, topo], [0.016 * scale, 0.0145 * scale, 0.019 * scale], cabo, bone, 7, 50)
    p.block(topo - d * 0.02, (0.052 * scale, 0.056 * scale, 0.048 * scale), 'MetalDark', bone, 0.008, np.stack([lado, d, np.cross(lado, d)], axis=1))
    for s, longo in ((-1, 0.2), (1, 0.17)):
        path = [topo - d * 0.02 + lado * s * k * longo * scale - d * (0.09 * k * k) * scale for k in (0.1, 0.4, 0.75, 1.0)]
        p.tube(path, [0.022 * scale, 0.02 * scale, 0.014 * scale, 0.003], aco, bone, 6, 50, 0.7)


def mosquetao(p, spot, bone, tom='MetalLight', size=0.03):
    p.tube([np.asarray(spot) + (math.cos(a) * size * 0.6, math.sin(a) * size, 0.004) for a in np.linspace(0, math.tau, 9)], [0.0055] * 9, tom, bone, 5, 70, caps=False)


def capacete():
    g = Gear('escavador_capacete')
    p = Pile()
    c = np.array((0, 1.7, -0.008))
    p.sphere(c, (0.279, 0.215, 0.268), 'ClothYellow', 'Head', None, 7, 20, False, 0.0, 0.5, 0.07)
    aba = []
    for i in range(25):
        a = math.tau * i / 24 + math.pi
        frente = max(0.0, math.cos(a)) ** 3
        largo = 1.09 + 0.17 * frente
        aba.append([c + (math.sin(a) * 0.272, 0.008, math.cos(a) * 0.262), c + (math.sin(a) * 0.274 * largo, -0.014 - 0.012 * frente, math.cos(a) * 0.264 * largo)])
    p.sheet(aba, 'ClothYellow', 'Head', 0.014, 60)
    for x in (-0.062, 0.0, 0.062):
        arc = [c + (x, math.cos(a) * 0.215 * math.sqrt(1 - (x / 0.28) ** 2) + 0.002, math.sin(a) * 0.268 * math.sqrt(1 - (x / 0.28) ** 2)) for a in np.radians([-78, -52, -26, 0, 26, 50])]
        p.tube(arc, [0.008, 0.016, 0.018, 0.018, 0.016, 0.008], 'BlossomYellowDark' if x else 'ClothYellow', 'Head', 6, 70, 0.7)
    for a, y, s_ in ((130, 0.12, 0.05), (-100, 0.09, 0.06), (60, 0.13, 0.04)):
        d = np.array((math.sin(math.radians(a)), 0.6, math.cos(math.radians(a))))
        spot = c + unit(d) * np.array((0.281, 0.217, 0.27))
        p.block(spot, (s_, 0.016, 0.006), 'Soot', 'Head', 0.002, facing(unit(d)) @ euler(0, 0, a))
    lampada(p, 'MetalDark', 'Rubber')
    fio = [farol + (0.05, 0.03, -0.05), c + (0.2, 0.13, 0.16), c + (0.272, 0.08, 0.0), c + (0.2, 0.09, -0.19), c + (0.05, 0.05, -0.27)]
    p.tube(fio, [0.007] * 5, 'Rubber', 'Head', 5, 70)
    p.block(c + (0, 0.05, -0.29), (0.1, 0.08, 0.05), 'Rubber', 'Head', 0.012)
    p.block(c + (0, 0.05, -0.317), (0.06, 0.02, 0.01), 'Red', 'Head', 0.003)
    for side in (-1, 1): p.tube([around(side * 74, 1.68, 0.012, True), around(side * 76, 1.55, 0.008, True), around(side * 52, 1.44, 0.01, True), around(side * 12, 1.418, 0.012, True)], [(0.004, 0.012)] * 4, 'Leather', 'Head', 5, 70)
    for side in (-1, 1): alca(p, side, 'ClothOrange', 0.03, 0.05)
    band(p, 1.18, 0.03, 0.022, 'ClothOrange', no_tronco)
    cinto(p, 0.955, 0.036, 0.034, 'ClothOrange', 'MetalLight')
    p.block(around(0, 1.18, 0.044), (0.07, 0.056, 0.014), 'MetalLight', 'Torso', 0.006)
    for a, y in ((-22, 1.09), (24, 1.05)): mosquetao(p, around(a, y, 0.05), 'Torso')
    for side in (-1, 1):
        for k in range(1): cuff(p, side, 0.74, 0.69, 0.016, 0.016, 'ClothOrange', 'leg', steps=1, thickness=0.012)
        p.tube([around(side * 36, 0.93, 0.045), (side * 0.2, 0.83, 0.13), (side * 0.2, 0.73, 0.125)], [(0.018, 0.006)] * 3, 'ClothOrange', no_quadril, 5, 60)
    rolo(p, around(-92, 0.84, 0.07), 0.075, 4, 'Rope', 'Hips', (1, 0, 0.1))
    for a in (62, 82): bolso(p, a, 0.93, 'Canvas', 'Leather')
    h = around(104, 0.9, 0.06)
    p.tube([h + (0, 0.05, 0), h + (0.01, -0.17, 0)], [0.013, 0.015], 'WoodDark', 'Hips', 6, 50)
    p.block(h + (0, 0.06, 0.012), (0.03, 0.036, 0.1), 'MetalDark', 'Hips', 0.007)
    p.block((0, 1.15, -0.27), (0.32, 0.36, 0.17), 'Canvas', 'Torso', 0.045, euler(-2), taper=(0.9, 0.86))
    p.block((0, 1.335, -0.262), (0.31, 0.075, 0.19), 'Leather', 'Torso', 0.028)
    p.block((0, 1.06, -0.372), (0.2, 0.15, 0.05), 'Canvas', 'Torso', 0.018)
    p.block((0, 1.12, -0.378), (0.21, 0.05, 0.052), 'Leather', 'Torso', 0.012)
    p.tube([(-0.19, 1.42, -0.27), (0.19, 1.42, -0.27)], [0.062, 0.062], 'HullRed', 'Torso', 10, 50)
    for x in (-0.1, 0.1): p.tube([(x - 0.012, 1.42, -0.27), (x + 0.012, 1.42, -0.27)], [0.067, 0.067], 'Leather', 'Torso', 10, 50)
    picareta(p, (-0.19, 0.86, -0.39), (0.12, 1.54, -0.37), 'Torso')
    joelheira(p, 'Rubber', 'MetalDark')
    luvas(p, 'Leather', 'ClothOrange')
    g.part('Corpo', p)
    g.finish(mannequin('ClothKhaki', 'ClothKhaki'), 1.25)


def poeira():
    g = Gear('escavador_poeira')
    p = Pile()
    gorro = Clay(0.0135, 0.05)
    gorro.box((0, 1.662, -0.018), (0.277, 0.212, 0.256), 'Head', 0.02, None, 0.118)
    for side in (-1, 1): gorro.cone((side * 0.258, 1.6, 0.0), (side * 0.262, 1.47, 0.03), 0.07, 0.045, 'Head', 0.04)
    gorro.box((0, 1.54, 0.16), (0.226, 0.175, 0.3), 'Head', 0.02, None, 0.07, cut=True)
    gorro.box((0, 1.6, -0.02), (0.251, 0.236, 0.231), 'Head', 0.01, None, 0.09, cut=True)
    gorro.box((0, 1.33, 0), (0.5, 0.09, 0.5), 'Head', 0.02, None, 0.02, cut=True)
    gorro.crisp = 0
    p.join(gorro.mesh(560, 'CharLeatherDark').reskin('Head'))
    for x in (-0.09, 0.09): p.tube([(x, 1.7, 0.243), (x * 1.02, 1.83, 0.16), (x, 1.878, 0.0), (x * 1.02, 1.8, -0.2), (x, 1.62, -0.272)], [0.006] * 5, 'Leather', 'Head', 5, 70)
    for side in (-1, 1):
        o = np.array((side * 0.088, 1.655, 0.262))
        giro = euler(-6, side * 12)
        p.tube([o - giro @ np.array((0, 0, 0.035)), o + giro @ np.array((0, 0, 0.014)), o + giro @ np.array((0, 0, 0.02))], [0.066, 0.064, 0.054], 'Brass', 'Head', 12, 40)
        p.sphere(o + giro @ np.array((0, 0, 0.008)), (0.05, 0.05, 0.02), 'CharLens', 'Head', giro, 4, 10)
    p.block((0, 1.655, 0.264), (0.04, 0.016, 0.014), 'BrassDark', 'Head', 0.004)
    cinta_cabeca(p, 1.66, 0.042, 0.018, 'Leather')
    lampada(p, 'Brass', 'BrassDark')
    m = Clay(0.0115, 0.04)
    m.ball((0, 1.475, 0.2), (0.105, 0.078, 0.085), 'Head')
    m.cone((0, 1.545, 0.225), (0, 1.5, 0.262), 0.035, 0.05, 'Head', 0.04)
    m.box((0, 1.5, 0.0), (0.24, 0.12, 0.215), 'Head', 0.01, None, 0.08, cut=True)
    p.join(m.mesh(300, 'Rubber').reskin('Head'))
    for side in (-1, 1):
        q = np.array((side * 0.088, 1.452, 0.246))
        d = unit(np.array((side * 0.75, -0.18, 0.62)))
        p.tube([q - d * 0.03, q + d * 0.035, q + d * 0.045], [0.046, 0.05, 0.044], 'MetalDark', 'Head', 11, 40)
        p.tube([q + d * 0.045, q + d * 0.05], [0.032, 0.03], 'ClothOlive', 'Head', 11, 40)
        p.tube([around(side * 40, 1.5, 0.02, True), around(side * 86, 1.55, 0.03, True), around(side * 140, 1.57, 0.034, True)], [(0.004, 0.012)] * 3, 'Rubber', 'Head', 5, 70)
    p.tube([(0, 1.445, 0.278), (0, 1.44, 0.302)], [0.024, 0.021], 'MetalLight', 'Head', 9, 40)
    rows = []
    for i in range(13):
        a = -64 + 128 * i / 12
        rows.append([around(a, y if y > 0.76 else 0.76, 0.024 + (0.012 if y < 1.0 else 0)) * (1, 0, 1) + (0, y, 0.012 if y < 0.8 else 0) for y in (1.27 - 0.09 * (abs(a) / 64) ** 2, 1.12, 0.98, 0.84, 0.68, 0.54)])
    p.sheet(rows[::-1], lambda u, v: 'Leather' if v < 0.75 else 'CharLeatherDark', lambda q: torso_skin(q, 0, 0.62, 0.9, 0.55), 0.014, 60, 'CharLeatherDark')
    for side in (-1, 1): p.tube([around(side * 40, 1.24, 0.034), (side * 0.13, 1.35, 0.13), (side * 0.12, 1.405, 0.0), around(side * 150, 1.28, 0.03)], [(0.006, 0.02)] * 4, 'CharLeatherDark', no_tronco, 5, 70)
    cinto(p, 0.965, 0.044, 0.028, 'CharLeatherDark')
    for k in range(3):
        a = -30 - k * 10
        spot = around(a, 0.93, 0.075)
        p.tube([spot + (0, -0.09, 0), spot + (0, 0.07, 0)], [0.019, 0.019], 'HullRed', 'Hips', 8, 40)
        p.tube([spot + (0, 0.07, 0), spot + (0.004, 0.092, 0.004), spot + (0.018, 0.112, 0.01)], [0.0045, 0.004, 0.004], 'Rope', 'Hips', 4, 60)
    p.tube([around(-26, 0.93, 0.1), around(-40, 0.93, 0.104), around(-56, 0.93, 0.094)], [(0.006, 0.016)] * 3, 'Rope', 'Hips', 5, 70)
    la = around(58, 0.86, 0.1)
    p.tube([la + (0, 0.1, 0), la + (0, 0.075, 0)], [0.012, 0.03], 'Brass', 'Hips', 9, 40)
    p.tube([la + (0, 0.055, 0), la + (0, -0.055, 0)], [0.034, 0.034], 'Flash', 'Hips', 9, 40)
    p.tube([la + (0, -0.055, 0), la + (0, -0.078, 0)], [0.044, 0.044], 'BrassDark', 'Hips', 9, 40)
    p.tube([la + (0, 0.078, 0), la + (0, 0.055, 0)], [0.036, 0.044], 'BrassDark', 'Hips', 9, 40)
    for k in range(4):
        t = math.tau * k / 4 + 0.4
        p.tube([la + (math.cos(t) * 0.041, 0.06, math.sin(t) * 0.041), la + (math.cos(t) * 0.041, -0.06, math.sin(t) * 0.041)], [0.004, 0.004], 'Brass', 'Hips', 4, 60)
    bolso(p, 100, 0.9, 'Canvas', 'Leather', (0.1, 0.12, 0.06), 0.06)
    p.sheet([[around(100 + 0, 0.95, 0.05), around(100, 0.98, 0.05)]] * 1 + [[around(a, y - 0.018, 0.034), around(a, y + 0.018, 0.034)] for a, y in ((70, 1.02), (30, 1.12), (-10, 1.22), (-40, 1.31))], 'Leather', no_tronco, 0.012, 60)
    joelheira(p, 'Canvas', 'CharLeatherDark')
    luvas(p, 'CharLeatherDark', 'Leather')
    picareta(p, (0.16, 0.9, -0.23), (-0.1, 1.46, -0.225), 'Torso', 'WoodDark', 'MetalLight', 0.9)
    g.part('Corpo', p)
    g.finish(mannequin('ClothRed', 'Denim'), 1.25)


def saqueador():
    g = Gear('escavador_saqueador')
    p = Pile()
    capuz = Clay(0.0145, 0.05)
    capuz.box((0, 1.665, -0.03), (0.295, 0.225, 0.272), 'Head', 0.02, None, 0.125)
    capuz.cone((0, 1.84, -0.16), (0, 1.76, -0.345), 0.14, 0.035, 'Head', 0.09)
    capuz.cone((-0.2, 1.46, -0.04), (0.2, 1.46, -0.04), 0.12, 0.12, 'Head', 0.08)
    capuz.box((0, 1.575, 0.17), (0.218, 0.2, 0.3), 'Head', 0.02, None, 0.085, cut=True)
    capuz.box((0, 1.6, -0.02), (0.256, 0.24, 0.236), 'Head', 0.01, None, 0.09, cut=True)
    capuz.box((0, 1.28, 0), (0.6, 0.1, 0.6), 'Head', 0.02, None, 0.02, cut=True)
    capuz.crisp = 0
    p.join(capuz.mesh(760, 'Velvet').reskin('Head'))
    borda = []
    for i in range(21):
        a = math.radians(-128 + 256 * i / 20)
        borda.append(np.array((math.sin(a) * 0.236, 1.59 + math.cos(a) * 0.214, 0.232 - 0.09 * (1 - math.cos(a)) * 0.35)))
    p.tube(borda, [0.0145] * 21, 'Gold', 'Head', 6, 70)
    lampada(p, 'BrassDark', 'Leather')
    lenco = Clay(0.0125, 0.05)
    lenco.box((0, 1.49, 0.03), (0.262, 0.082, 0.236), 'Head', 0.02, None, 0.075)
    lenco.cone((0, 1.45, 0.22), (0, 1.36, 0.2), 0.1, 0.03, 'Head', 0.06)
    lenco.box((0, 1.52, -0.03), (0.243, 0.12, 0.216), 'Head', 0.01, None, 0.09, cut=True)
    lenco.crisp = 0
    p.join(lenco.mesh(360, 'ClothBlack').reskin('Head'))
    capa = []
    for i in range(15):
        a = 96 + 168 * i / 14
        prega = 0.018 * (1 if i % 2 else -1)
        linha = []
        for k, y in enumerate((1.345, 1.24, 1.08, 0.9, 0.7, 0.5)):
            corte = 0.06 * (1 if i in (3, 9, 10) else 0) * (k == 5) + 0.035 * math.sin(i * 1.7) * (k == 5)
            linha.append(around(a, max(y, 0.8), 0.05 + 0.022 * k + prega * (k / 5)) * (1, 0, 1) + (0, y + corte, 0))
        capa.append(linha)
    p.sheet(capa[::-1], lambda u, v: 'Gold' if v > 0.9 or u < 0.05 or u > 0.95 else 'Velvet', lambda q: torso_skin(q, 0.12, 0.45, 0.8, 0.45), 0.014, 60, 'HullRed')
    brasao = around(180, 1.0, 0.128)
    for k in range(3): p.spike(brasao + ((k - 1) * 0.05, -0.03, -0.004), brasao + ((k - 1) * 0.072, 0.06 + 0.025 * (k == 1), -0.006), 0.026, 'Gold', no_tronco, 5, steps=1, flat=0.35)
    p.block(brasao + (0, -0.045, -0.004), (0.16, 0.03, 0.012), 'Gold', no_tronco, 0.004)
    aco = lambda q: {'ArmL': np.full(len(q), 0.72), 'Torso': np.full(len(q), 0.28)}
    ombro = np.array((-0.318, 1.27, 0))
    for k, (drop, out, size) in enumerate(((0.052, -0.01, 0.134), (-0.002, -0.028, 0.126), (-0.056, -0.036, 0.114))): p.sphere(ombro + (out, drop - 0.018, 0), (size, 0.07, size * 1.02), 'MetalLight' if k % 2 == 0 else 'MetalDark', aco, euler(0, 0, 30 + k * 12), 5, 14, bottom=0.55, shell=0.12)
    p.sheet([[ombro + (0.0 + 0.02 * math.cos(a), 0.1 + 0.0, math.sin(a) * 0.12), ombro + (0.05 + 0.02 * math.cos(a), 0.16, math.sin(a) * 0.115)] for a in np.linspace(-1.35, 1.35, 7)], 'MetalLight', aco, 0.012, 60, 'MetalDark')
    p.sphere(ombro + (-0.1, 0.075, 0.0), (0.02, 0.02, 0.02), 'Gold', aco, None, 4, 8)
    p.tube([around(-52, 1.27, 0.03), around(-10, 1.2, 0.034), around(30, 1.16, 0.034), around(80, 1.12, 0.03), around(130, 1.14, 0.034), around(172, 1.22, 0.034)], [(0.007, 0.022)] * 6, 'CharLeatherDark', no_tronco, 5, 70)
    cinto(p, 0.955, 0.036, 0.032, 'CharLeatherDark', 'Gold')
    cor = around(48, 0.87, 0.085)
    giro = facing(outward(48, 0.87)) @ euler(18, 0, -16)
    for i in range(12):
        a, b = math.tau * i / 12, math.tau * (i + 1) / 12
        alto = 0.045 if i % 2 else 0.075
        A, B = np.array((math.cos(a), 0, math.sin(a))) * 0.062, np.array((math.cos(b), 0, math.sin(b))) * 0.062
        p.sheet([[cor + giro @ (A + (0, -0.03, 0)), cor + giro @ (A * 1.08 + (0, 0.02, 0)), cor + giro @ (A * 1.14 + (0, alto if i % 2 else 0.02, 0))], [cor + giro @ (B + (0, -0.03, 0)), cor + giro @ (B * 1.08 + (0, 0.02, 0)), cor + giro @ (B * 1.14 + (0, 0.02 if i % 2 else alto, 0))]], 'Gold', 'Hips', 0.007, 40)
        if i % 3 == 0: p.sphere(cor + giro @ (A * 1.1 + (0, -0.004, 0)), 0.011, 'Red' if i % 2 else 'Crystal', 'Hips', None, 3, 6)
    taca = around(-64, 0.86, 0.075)
    p.tube([taca + (0, 0.07, 0), taca + (0, 0.01, 0), taca + (0, -0.012, 0), taca + (0, -0.05, 0), taca + (0, -0.06, 0)], [0.042, 0.034, 0.009, 0.01, 0.032], 'Gold', 'Hips', 9, 50)
    saco = Clay(0.0125, 0.04)
    saco.ball(around(104, 0.82, 0.085), (0.075, 0.09, 0.075), 'Hips')
    saco.cone(around(104, 0.88, 0.08), around(104, 0.94, 0.06), 0.035, 0.022, 'Hips', 0.03)
    p.join(saco.mesh(180, 'Canvas', symmetric=False).reskin('Hips'))
    p.tube([around(104, 0.905, 0.045), around(104, 0.905, 0.108)], [0.036, 0.036], 'Rope', 'Hips', 8, 60)
    for a, h in ((92, 0.0), (112, 0.01)): p.sphere(around(a, 0.9 + h, 0.12), (0.018, 0.018, 0.006), 'Coin', 'Hips', facing(outward(a, 0.9)), 3, 8)
    espada = [np.array((-0.2, 0.62, -0.27)), np.array((0.16, 1.42, -0.29))]
    d = unit(espada[1] - espada[0])
    p.tube([espada[0], espada[1] - d * 0.2], [(0.034, 0.012), (0.036, 0.014)], 'CharLeatherDark', 'Torso', 6, 40, up=(0, 0, 1))
    p.block(espada[1] - d * 0.18, (0.19, 0.026, 0.03), 'Gold', 'Torso', 0.007, np.stack([unit(np.cross(d, (0, 0, 1))), d, np.array((0, 0, 1.0))], axis=1))
    p.tube([espada[1] - d * 0.18, espada[1] - d * 0.02], [0.014, 0.0145], 'Leather', 'Torso', 7, 60)
    p.sphere(espada[1], 0.026, 'Gold', 'Torso', None, 5, 8)
    joelheira(p, 'CharLeatherDark', 'MetalLight')
    luvas(p, 'ClothBlack', 'BrassDark')
    g.part('Corpo', p)
    g.finish(mannequin('ClothBlack', 'ClothBrown'), 1.25)


def cristais():
    g = Gear('escavador_cristais')
    p = Pile()
    faixa = Clay(0.0125, 0.05)
    faixa.box((0, 1.745, -0.012), (0.276, 0.072, 0.254), 'Head', 0.02, None, 0.07)
    faixa.box((0, 1.6, -0.01), (0.25, 0.24, 0.228), 'Head', 0.01, None, 0.09, cut=True)
    faixa.cone((0, 1.71, -0.25), (0.04, 1.58, -0.31), 0.05, 0.03, 'Head', 0.04)
    faixa.cone((0, 1.71, -0.25), (-0.06, 1.56, -0.3), 0.045, 0.025, 'Head', 0.04)
    faixa.crisp = 0
    p.join(faixa.mesh(360, 'TimberRed', symmetric=False).reskin('Head'))
    lampada(p, 'Brass', 'MetalDark')
    cinta_cabeca(p, 1.735, 0.05, 0.014, 'Rubber')
    cinta = [around(a, 1.28 - 0.2 * math.cos(math.radians(a - 40)) * 0.9, 0.03) for a in np.linspace(-180, 180, 25)]
    for k in range(3): p.tube([q + (0, k * 0.032 - 0.03, 0) * np.array((1, 1, 1)) + unit(q * (1, 0, 1)) * 0.006 * (k % 2) for q in cinta], [0.0165] * 25, 'Rope', no_tronco, 6, 80, caps=False)
    for side in (-1, 1): alca(p, side, 'Leather', 0.032, 0.05)
    cinto(p, 0.955, 0.038, 0.034, 'Leather')
    for a in (-44, -62): bolso(p, a, 0.93, 'Leather', 'CharLeatherDark')
    for k in range(3):
        q = around(40 + 14 * k, 0.9, 0.06)
        p.spike(q + (0, 0.05, 0), q + (0, -0.12, 0.004), 0.012, 'MetalLight', 'Hips', 5, steps=1)
        p.sphere(q + (0, 0.055, 0), 0.016, 'MetalDark', 'Hips', None, 3, 6)
    for x in (-0.15, 0.15): p.tube([(x, 0.86, -0.22), (x, 1.2, -0.225), (x * 0.9, 1.52, -0.25)], [0.0145] * 3, 'WoodDark', 'Torso', 6, 60)
    for y in (0.9, 1.14, 1.42): p.tube([(-0.16, y, -0.226), (0.16, y, -0.226)], [0.0125] * 2, 'WoodDark', 'Torso', 6, 60)
    p.block((0, 0.92, -0.33), (0.36, 0.035, 0.24), 'LogLight', 'Torso', 0.01)
    cesto = []
    for i in range(17):
        a = math.tau * i / 16
        cesto.append([np.array((math.cos(a) * (0.165 + 0.03 * t), 0.94 + 0.27 * t, -0.335 + math.sin(a) * (0.105 + 0.022 * t))) for t in (0, 0.33, 0.66, 1.0)])
    p.sheet(cesto, lambda u, v: 'Hay' if (int(u * 16) + int(v * 3)) % 2 else 'HayDark', 'Torso', 0.018, 30, 'HayDark')
    random = np.random.default_rng(4)
    for i in range(11):
        a, r = i * 2.4, 0.1 * math.sqrt((i + 0.4) / 11)
        base = np.array((math.cos(a) * r * 1.3, 1.1, -0.335 + math.sin(a) * r * 0.8))
        way = unit(np.array((math.cos(a) * r * 5 + random.normal(0, 0.12), 1.0, math.sin(a) * r * 4 + random.normal(0, 0.12))))
        long = random.uniform(0.2, 0.42) * (1.25 - r * 4)
        p.crystal(base, base + way * long, 0.034 + 0.016 * random.uniform(), 'Crystal', 'Torso', 6, 0.7, i, cap='Snow')
    p.tube([(-0.2, 1.17, -0.44), (0.0, 1.19, -0.475), (0.2, 1.17, -0.44)], [0.011] * 3, 'Rope', 'Torso', 5, 70)
    picareta(p, (0.24, 0.72, -0.2), (0.265, 1.24, -0.31), 'Torso', 'WoodDark', 'MetalLight', 0.85)
    for side in (-1, 1):
        for k in range(4): cuff(p, side, 0.94 - k * 0.032, 0.915 - k * 0.032, 0.013, 0.013, 'Canvas' if k % 2 else 'PlasterCream', steps=1, thickness=0.01)
        cuff(p, side, 0.33, 0.12, 0.014, 0.022, 'CharLeatherDark', 'leg', steps=2, thickness=0.014)
        for k in range(2): p.tube([(side * 0.135 + math.sin(a) * 0.098, 0.27 - k * 0.09, math.cos(a) * 0.1 - 0.006) for a in np.linspace(0, math.tau, 11)], [0.008] * 11, 'Rope', lambda q: leg_skin(q), 5, 70, caps=False)
        for k in (-1, 1): p.spike((side * 0.135 + k * 0.045, 0.03, 0.17), (side * 0.135 + k * 0.05, -0.0, 0.255), 0.014, 'MetalLight', 'FootL' if side < 0 else 'FootR', 5, steps=1)
        p.block((side * 0.135, 0.028, 0.07), (0.17, 0.02, 0.16), 'MetalDark', 'FootL' if side < 0 else 'FootR', 0.006)
    joelheira(p, 'Leather', 'CharLeatherDark')
    g.part('Corpo', p)
    g.finish(mannequin('ClothWhite', 'ClothOlive'), 1.25)


if __name__ == '__main__':
    escolha = [a for a in sys.argv if a in ('capacete', 'poeira', 'saqueador', 'cristais')] or ['capacete', 'poeira', 'saqueador', 'cristais']
    for n in escolha: globals()[n]()
