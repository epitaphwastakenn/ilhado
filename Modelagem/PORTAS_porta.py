from DEADZONE_base import *

tons = {'azul': ('ClothBlue', 'LightBlade'), 'amarelo': ('Hazard', 'Gold'), 'vermelho': ('Red', 'LightBladeRed')}
meia, alto, boca = 0.95, 2.55, 1.66


def prisma(k, pts, z0, z1, cor, frente=None):
    a = [(x, y, z0) for x, y in pts]
    b = [(x, y, z1) for x, y in pts]
    area = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1]))
    if area < 0: a, b = a[::-1], b[::-1]
    k.rings([a, b], cor)


def chapa(k, x0, x1, y0, y1, z0, z1, cor, bevel=0.012): k.box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (abs(x1 - x0), abs(y1 - y0), abs(z1 - z0)), cor, bevel=bevel)


def parafuso(k, x, y, z, s, r=0.022, cor='SteelGrayLight'): k.tube((x, y, z - s * 0.004), (x, y, z + s * 0.016), r, r * 0.8, 6, cor, (True, True), False)


def simbolo(k, nome, x, y, z, s, r, cor, grossura=0.012):
    if nome == 'azul': pts = [(math.cos(math.tau * i / 20) * r * 0.92, math.sin(math.tau * i / 20) * r * 0.92) for i in range(20)]
    elif nome == 'amarelo': pts = [(math.sin(math.tau * i / 3) * r * 1.18, math.cos(math.tau * i / 3) * r * 1.18 - r * 0.22) for i in range(3)]
    else: pts = [(-r * 0.84, -r * 0.84), (r * 0.84, -r * 0.84), (r * 0.84, r * 0.84), (-r * 0.84, r * 0.84)]
    prisma(k, [(x + a, y + b) for a, b in pts], min(z, z + s * grossura), max(z, z + s * grossura), cor)


def listras(k, x0, x1, y0, y1, z, s, passo=0.13, cor='Hazard', fundo='Black'):
    chapa(k, x0, x1, y0, y1, z, z + s * 0.008, fundo, 0.0)
    h = y1 - y0
    u = x0 - h
    while u < x1:
        q = [(u, y0), (u + passo * 0.5, y0), (u + passo * 0.5 + h, y1), (u + h, y1)]
        q = corta(q, x0, x1)
        if len(q) > 2: prisma(k, q, min(z + s * 0.004, z + s * 0.014), max(z + s * 0.004, z + s * 0.014), cor)
        u += passo


def corta(q, x0, x1):
    for lado, limite in ((1, x0), (-1, -x1)):
        out = []
        for p, r in zip(q, q[1:] + q[:1]):
            a, b = p[0] * lado - limite, r[0] * lado - limite
            if a >= 0: out.append(p)
            if (a >= 0) != (b >= 0):
                t = a / (a - b)
                out.append((p[0] + (r[0] - p[0]) * t, p[1] + (r[1] - p[1]) * t))
        q = [p for i, p in enumerate(out) if math.hypot(p[0] - out[i - 1][0], p[1] - out[i - 1][1]) > 1e-4]
        if len(q) < 3: return []
    return q


def moldura(cor):
    pinta, brilha = tons[cor]
    k = Kit('moldura')
    for s in (-1, 1):
        for z in (-1, 1):
            chapa(k, s * meia, s * boca, 0, alto + 0.02, z * 0.2, z * 0.27, 'SteelGrayDark', 0.016)
            chapa(k, s * (meia + 0.005), s * (meia + 0.085), 0.03, alto, z * 0.262, z * 0.315, 'MetalPlateDark', 0.018)
            chapa(k, s * (boca - 0.09), s * (boca + 0.01), 0.0, alto + 0.02, z * 0.255, z * 0.305, 'MetalPlateDark', 0.018)
            listras(k, min(s * 1.05, s * 1.55), max(s * 1.05, s * 1.55), 0.1, 0.42, z * 0.268, z, 0.17)
            for y in (0.52, 2.4): chapa(k, s * 1.04, s * 1.565, y - 0.035, y + 0.035, z * 0.262, z * 0.3, 'MetalPlate', 0.012)
            for y in (0.06, 0.62, 2.3, 2.5):
                parafuso(k, s * 0.995, y, z * 0.315, z)
                parafuso(k, s * 1.615, y, z * 0.305, z)
        for z in (-1, 1): chapa(k, s * meia, s * (meia + 0.03), 0.03, alto, z * 0.178, z * 0.204, 'Rubber', 0.0)
        chapa(k, s * (boca - 0.05), s * boca, 0, alto + 0.02, -0.205, 0.205, 'SteelGrayDark', 0.0)
        k.tube((s * 1.5, 0.6, 0.312), (s * 1.5, 1.5, 0.312), 0.036, None, 10, 'MetalDark')
        k.tube((s * 1.5, 1.48, 0.312), (s * 1.5, 2.3, 0.312), 0.02, None, 8, 'SteelGrayLight')
        for y in (0.6, 1.44, 2.26): chapa(k, s * 1.445, s * 1.555, y, y + 0.07, 0.262, 0.36, 'MetalPlateDark', 0.012)
        k.tube((s * 1.5, 0.6, -0.312), (s * 1.5, 2.3, -0.312), 0.03, None, 10, 'MetalDark')
        for y in (0.6, 1.44, 2.26): chapa(k, s * 1.45, s * 1.55, y, y + 0.06, -0.352, -0.262, 'MetalPlateDark', 0.012)
    largo = boca + 0.03
    for z in (-1, 1):
        chapa(k, -largo, largo, alto, 3.0, z * 0.32, z * 0.38, 'SteelGrayDark', 0.02)
        for s in (-1, 1): chapa(k, s * 0.34, s * largo, alto - 0.0, alto + 0.05, z * 0.195, z * 0.33, 'MetalDark', 0.0)
        chapa(k, -0.33, 0.33, alto + 0.32, alto + 0.36, z * 0.195, z * 0.33, 'MetalDark', 0.0)
        chapa(k, -0.52, 0.52, 2.62, 2.94, z * 0.372, z * 0.4, 'MetalPlateDark', 0.016)
        for s in (-1, 1):
            chapa(k, s * 0.6, s * 1.02, 2.64, 2.92, z * 0.372, z * 0.392, pinta, 0.008)
            for i in range(5): chapa(k, s * 1.13, s * 1.5, 2.655 + i * 0.056, 2.685 + i * 0.056, z * 0.37, z * 0.398, 'MetalDark', 0.006)
            for x in (0.56, 1.08, 1.6): parafuso(k, s * x, 2.6, z * 0.38, z)
            for x in (0.56, 1.08, 1.6): parafuso(k, s * x, 2.955, z * 0.38, z)
    chapa(k, -largo, largo, 2.96, 3.03, -0.38, 0.38, 'MetalPlateDark', 0.02)
    for s in (-1, 1): chapa(k, s * (largo - 0.05), s * largo, alto, 2.99, -0.335, 0.335, 'SteelGrayDark', 0.0)
    prisma_x(k, -0.98, 0.98, [(-0.33, 0.0), (-0.24, 0.03), (0.24, 0.03), (0.33, 0.0)], 'MetalPlateDark')
    for z in (0.088, -0.082): chapa(k, -0.97, 0.97, 0.026, 0.036, z - 0.015, z + 0.015, 'MetalDark', 0.0)
    k.solid(Matrix(), [(x, y, z) for x in (meia, boca) for y in (0, 3.0) for z in (-0.3, 0.3)])
    k.solid(Matrix(), [(x, y, z) for x in (-meia, -boca) for y in (0, 3.0) for z in (-0.3, 0.3)])
    k.solid(Matrix(), [(x, y, z) for x in (-largo, largo) for y in (alto, 3.03) for z in (-0.38, 0.38)])
    k.solid(Matrix(), [(x, y, z) for x in (-0.98, 0.98) for y, z in ((0, -0.33), (0.03, -0.24), (0.03, 0.24), (0, 0.33))])
    return k


def prisma_x(k, x0, x1, zy, cor): k.rings([[(x0, y, z) for z, y in zy], [(x1, y, z) for z, y in zy]], cor)


def folha_guia(s, cor):
    pinta, brilha = tons[cor]
    k = Kit('folha_guia_' + ('d' if s > 0 else 'e'))
    y0, y1 = 0.04, 2.6
    z0, z1 = 0.034, 0.152
    borda = [(x + s * 0.004, y) for x, y in ([(0.07, y0), (0.07, 0.62), (-0.07, 0.72), (-0.07, 1.24), (0.07, 1.34), (0.07, 1.86), (-0.07, 1.96), (-0.07, y1)])]
    prisma(k, borda + [(s * 0.52, y1), (s * 0.52, y0)], z0, z1, 'MetalPlate')
    dentro = [(x + s * 0.035, y) for x, y in borda]
    dentro[0], dentro[-1] = (dentro[0][0], y0 + 0.03), (dentro[-1][0], y1 - 0.28)
    aro = [(x + s * 0.028, y) for x, y in dentro]
    for i in range(len(dentro) - 1):
        a, b, c, e = dentro[i], dentro[i + 1], aro[i + 1], aro[i]
        prisma(k, [a, b, c, e], z1 - 0.002, z1 + 0.014, 'MetalDark')
    for lo, hi in ((0.12, 0.5), (1.98, 2.24)):
        x0 = 0.17 if s > 0 else -0.17
        chapa(k, x0, s * 0.48, lo, hi, z1 - 0.004, z1 + 0.014, 'SteelGrayDark', 0.012)
        for x, y in ((x0 + s * 0.035, lo + 0.035), (s * 0.445, lo + 0.035), (x0 + s * 0.035, hi - 0.035), (s * 0.445, hi - 0.035)): parafuso(k, x, y, z1 + 0.012, 0.6, 0.014)
    chapa(k, s * 0.165, s * 0.516, 0.62, 0.70, z1 - 0.004, z1 + 0.01, pinta, 0.0)
    chapa(k, s * 0.165, s * 0.516, 1.80, 1.88, z1 - 0.004, z1 + 0.01, pinta, 0.0)
    for y in (0.9, 1.25, 1.6): chapa(k, s * 0.40, s * 0.5, y - 0.06, y + 0.06, z1 - 0.004, z1 + 0.016, 'MetalPlateDark', 0.01)
    chapa(k, s * 0.498, s * 0.52, y0, y1, 0.002, z0 + 0.004, 'Rubber', 0.0)
    for lo, hi in ((0.12, 0.62), (0.74, 1.76), (1.88, 2.24)): chapa(k, s * 0.12, s * 0.42, lo, hi, z0 - 0.016, z0 + 0.004, 'SteelGrayDark', 0.012)
    chapa(k, s * 0.12, s * 0.42, 1.19, 1.31, z0 - 0.021, z0 - 0.012, pinta, 0.0)
    for y in (0.68, 1.82): chapa(k, s * 0.12, s * 0.42, y - 0.02, y + 0.02, z0 - 0.012, z0 + 0.004, 'MetalPlateDark', 0.0)
    k.solid(Matrix(), [(x, y, z) for x in (0, s * 0.52) for y in (0.0, y1) for z in (z0, z1)])
    return k


def folha_fundo(s, cor):
    pinta, brilha = tons[cor]
    k = Kit('folha_fundo_' + ('d' if s > 0 else 'e'))
    y0, y1 = 0.04, 2.6
    z0, z1 = -0.152, -0.034
    chapa(k, s * 0.46, s * 1.0, y0, y1, z0, z1, 'MetalPlateDark', 0.012)
    chapa(k, s * 0.465, s * 0.5, y0 + 0.02, y1 - 0.02, z0 - 0.012, z0 + 0.004, 'MetalDark', 0.0)
    for lo, hi in ((0.12, 0.62), (0.74, 1.76), (1.88, 2.4)): chapa(k, s * 0.54, s * 0.93, lo, hi, z0 - 0.014, z0 + 0.004, 'SteelGrayDark', 0.012)
    for lo, hi in ((0.12, 0.62), (0.74, 1.76), (1.88, 2.4)): chapa(k, s * 0.56, s * 0.93, lo, hi, z1 - 0.004, z1 + 0.012, 'SteelGrayDark', 0.012)
    chapa(k, s * 0.56, s * 0.93, 1.19, 1.31, z1 + 0.008, z1 + 0.018, pinta, 0.0)
    chapa(k, s * 0.54, s * 0.93, 1.19, 1.31, z0 - 0.02, z0 - 0.01, pinta, 0.0)
    chapa(k, s * 0.46, s * 0.482, y0, y1, z1 - 0.004, 0.0, 'Rubber', 0.0)
    k.solid(Matrix(), [(x, y, z) for x in (s * 0.46, s * 1.0) for y in (0.0, y1) for z in (z0, z1)])
    return k


def tranca(cor):
    pinta, brilha = tons[cor]
    k = Kit('tranca')
    for z in (-1, 1):
        a, b = z * 0.19, z * 0.29
        prisma(k, [(-0.29, 2.58), (-0.29, 2.42), (-0.2, 2.3), (0.2, 2.3), (0.29, 2.42), (0.29, 2.58), (0.29, 2.64), (-0.29, 2.64)], min(a, b), max(a, b), 'SteelGrayLight')
        listras(k, -0.2, 0.2, 2.44, 2.535, b, z, 0.1)
        for x in (-0.13, 0.13): parafuso(k, x, 2.365, b, z, 0.02)
    return k


def leitor(cor):
    pinta, brilha = tons[cor]
    k = Kit('leitor')
    with k.frame(1.27, 1.33, 0.27):
        chapa(k, -0.16, 0.16, -0.27, 0.27, -0.01, 0.03, 'MetalDark', 0.01)
        prisma_x(k, -0.14, 0.14, [(0.02, -0.25), (0.02, 0.25), (0.07, 0.25), (0.095, -0.02), (0.14, -0.25)], 'SteelGrayLight')
        chapa(k, -0.155, 0.155, 0.24, 0.275, 0.0, 0.12, 'MetalPlateDark', 0.008)
        with k.frame(0, 0.115, 0.083, 0, -5.3):
            chapa(k, -0.115, 0.115, -0.105, 0.1, -0.004, 0.006, 'Black', 0.004)
        with k.frame(0, -0.135, 0.118, 0, -11):
            chapa(k, -0.12, 0.12, 0.02, 0.085, -0.006, 0.016, 'MetalDark', 0.006)
            chapa(k, -0.085, 0.085, 0.046, 0.058, 0.01, 0.0175, 'Black', 0.0)
            for x in (-0.1, 0.1): chapa(k, x - 0.012, x + 0.012, 0.012, 0.093, 0.0, 0.034, pinta, 0.004)
            for i in range(4):
                for j in range(2): chapa(k, -0.1 + i * 0.036, -0.073 + i * 0.036, -0.022 - j * 0.036, 0.005 - j * 0.036, -0.004, 0.01, 'MetalPlateDark', 0.004)
            chapa(k, 0.05, 0.112, -0.06, 0.005, -0.004, 0.006, 'MetalDark', 0.004)
    k.path([(1.2, 1.6, 0.29), (1.2, 1.9, 0.29), (1.2, 2.2, 0.29), (1.2, 2.56, 0.31)], 0.017, 8, 'Rubber')
    k.path([(1.34, 1.6, 0.29), (1.34, 1.95, 0.29), (1.34, 2.56, 0.31)], 0.011, 8, pinta)
    for y in (1.8, 2.15): chapa(k, 1.165, 1.37, y - 0.018, y + 0.018, 0.262, 0.314, 'MetalPlateDark', 0.006)
    with k.frame(-1.27, 1.25, -0.27, 180):
        chapa(k, -0.12, 0.12, -0.16, 0.16, -0.01, 0.05, 'MetalPlateDark', 0.012)
        chapa(k, -0.095, 0.095, -0.135, 0.075, 0.045, 0.058, 'Hazard', 0.004)
        k.tube((0, -0.03, 0.05), (0, -0.03, 0.075), 0.07, None, 16, 'MetalDark')
    return k


def luzes(nome, cor, desenho, tela):
    k = Kit(nome)
    for z in (-1, 1):
        chapa(k, -0.46, 0.46, 2.665, 2.70, z * 0.398, z * 0.41, cor, 0.0)
        if desenho: simbolo(k, desenho, 0, 2.815, z * 0.398, z, 0.085, cor)
        for s in (-1, 1): chapa(k, s * 0.18, s * 0.46, 2.795, 2.835, z * 0.398, z * 0.41, cor, 0.0)
        if not desenho: chapa(k, -0.12, 0.12, 2.795, 2.835, z * 0.398, z * 0.41, cor, 0.0)
        for s in (-1, 1): chapa(k, s * 1.043, s * 1.06, 0.6, 2.34, z * 0.266, z * 0.28, cor, 0.0)
    with k.frame(1.27, 1.33, 0.27):
        with k.frame(0, 0.115, 0.083, 0, -5.3):
            if tela == 'cartao':
                chapa(k, -0.07, 0.07, -0.045, 0.045, 0.0062, 0.008, cor, 0.0)
                chapa(k, -0.095, 0.095, -0.09, -0.075, 0.0062, 0.008, cor, 0.0)
                chapa(k, -0.095, 0.095, 0.075, 0.085, 0.0062, 0.008, cor, 0.0)
            elif tela == 'certo': 
                prisma(k, [(0.07, 0.0), (0.046, 0.024), (-0.004, -0.028), (0.02, -0.052)], 0.0062, 0.008, cor)
                prisma(k, [(0.02, -0.052), (0.044, -0.028), (-0.05, 0.066), (-0.074, 0.042)], 0.0062, 0.0088, cor)
            elif tela == 'xis':
                prisma(k, [(-0.066, 0.046), (-0.046, 0.066), (0.066, -0.046), (0.046, -0.066)], 0.0062, 0.008, cor)
                prisma(k, [(0.066, 0.046), (0.046, 0.066), (-0.066, -0.046), (-0.046, -0.066)], 0.0062, 0.0088, cor)
        with k.frame(0, -0.135, 0.118, 0, -11):
            for y in (0.036, 0.068): chapa(k, -0.08, 0.08, y - 0.003, y + 0.003, 0.0162, 0.0185, cor, 0.0)
            for i in range(3): chapa(k, 0.06 + i * 0.017, 0.069 + i * 0.017, -0.045, -0.012, 0.0062, 0.009, cor, 0.0)
    with k.frame(-1.27, 1.25, -0.27, 180): k.tube((0, -0.03, 0.074), (0, -0.03, 0.092), 0.054, 0.048, 16, cor)
    return k


def miolo_tela(cor):
    k = Kit('miolo')
    with k.frame(1.27, 1.33, 0.27):
        with k.frame(0, 0.115, 0.083, 0, -5.3):
            simbolo(k, cor, -0.032, 0.0, 0.0084, 1, 0.024, 'Black', 0.001)
            for i in range(3): chapa(k, 0.008, 0.058, 0.018 - i * 0.016, 0.024 - i * 0.016, 0.0084, 0.0094, 'Black', 0.0)
    return k


def monta(cor):
    reset()
    Kit.solids.clear()
    Kit.count = 0
    pecas = [moldura(cor), leitor(cor), miolo_tela(cor)] + [folha_guia(s, cor) for s in (-1, 1)] + [folha_fundo(s, cor) for s in (-1, 1)] + [tranca(cor)]
    pecas += [luzes('luz_fechada', tons[cor][1], cor, 'cartao'), luzes('luz_aberta', 'LightBladeGreen', None, 'certo'), luzes('luz_negada', 'Ember', None, 'xis')]
    return {k.name: k.bake(38) for k in pecas}


if __name__ == '__main__':
    quais = args() or list(tons)
    for cor in tons:
        if cor not in quais: continue
        objetos = monta(cor)
        export('PORTAS/porta_' + cor, list(objetos.values()))
        if 'foto' not in quais: continue
        for nome in ('luz_aberta', 'luz_negada'): objetos[nome].hide_render = True
        parede = Kit('parede')
        chapa(parede, -4, -1, 0, 3.6, -0.15, 0.15, 'Concrete', 0)
        chapa(parede, 1, 4, 0, 3.6, -0.15, 0.15, 'Concrete', 0)
        chapa(parede, -1, 1, 2.6, 3.6, -0.15, 0.15, 'Concrete', 0)
        chapa(parede, -4, 4, -0.1, 0, -4, 4, 'ConcreteDark', 0)
        parede.bake()
        studio((0.5, 0.55, 0.6), 0.7, 2.6, (50, 30))
        photo('porta_' + cor + '_frente', (0.6, 1.7, 4.4), (0, 1.45, 0), 26, (1000, 760))
        photo('porta_' + cor + '_leitor', (1.7, 1.75, 1.35), (1.2, 1.35, 0.2), 30, (800, 700))
        photo('porta_' + cor + '_tras', (-1.2, 1.7, -3.6), (0, 1.4, 0), 26, (1000, 760))
        for s, l in ((-1, 'e'), (1, 'd')):
            objetos['folha_guia_' + l].location.x -= s * 1.045
            objetos['folha_fundo_' + l].location.x -= s * 0.5
        objetos['tranca'].location.z += 0.3
        objetos['luz_aberta'].hide_render = False
        objetos['luz_fechada'].hide_render = True
        photo('porta_' + cor + '_aberta', (-1.3, 1.7, 3.2), (0.2, 1.4, 0), 24, (1000, 760))
