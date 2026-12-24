from ZM_ferro import *

giro = lambda i, n, r=1.0, f=0.0: (math.sin(math.tau * (i + f) / n) * r, math.cos(math.tau * (i + f) / n) * r)


def roda_de(r, y, n, cx=0.0, cz=0.0, f=0.0): return [(cx + math.sin(math.tau * (i + f) / n) * r, y, cz + math.cos(math.tau * (i + f) / n) * r) for i in range(n)]


def torno_y(k, perfil, cor, n=16, cx=0.0, cz=0.0, tampas=(True, True), liso=True): return k.rings([roda_de(r, y, n, cx, cz) for r, y in perfil], cor, tampas, liso)


def cilindro(k, a, b, r, cor, n=14, r1=None): k.tube(a, b, r, r1, n, cor)


def solido_caixa(k, x0, x1, y0, y1, z0, z1): k.solid(k.m, [(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)])


def broca(k, x, y, z, yaw=0, s=1.0, cima=False, colide=True, fina=True):
    lados = 12 if fina else 9
    with k.frame(x, y + (s if cima else 0), z, yaw, 180 if cima else 0, 0, s):
        torno_y(k, [(0.13, 1.0), (0.155, 0.93), (0.135, 0.92), (0.165, 0.86), (0.145, 0.85), (0.175, 0.79), (0.175, 0.76), (0.27, 0.75), (0.27, 0.66), (0.35, 0.58), (0.35, 0.47), (0.2, 0.4)], lambda i, s_: 'MetalLight' if i < 6 else 'SteelGrayDark', lados + 6 if fina else lados)
        for q in range(3):
            with k.frame(0, 0, 0, q * 120):
                k.hull([(sx * w, h, r) for sx in (-1, 1) for w, h, r in ((0.16, 0.6, 0.2), (0.16, 0.6, 0.33), (0.1, 0.3, 0.42), (0.07, 0.2, 0.42), (0.07, 0.22, 0.34))], 'SteelGrayDark')
                a, b = Vector((0, 0.27, 0.35)), Vector((0, 0.1, 0.03))
                e = (b - a).normalized()
                u = Vector((1, 0, 0))
                w = e.cross(u)
                raios = ((0.0, 0.1), (0.05, 0.2), (0.17, 0.19), (0.27, 0.12), (0.34, 0.05))
                k.rings([[a + e * t + (u * math.cos(math.tau * i / lados) + w * math.sin(math.tau * i / lados)) * r for i in range(lados)] for t, r in raios], 'SteelGrayLight', (True, True), True)
                for t, r, n, h in ((0.075, 0.198, 11, 0.055), (0.165, 0.19, 9, 0.05), (0.25, 0.133, 6, 0.045)):
                    for i in range(n):
                        d = u * math.cos(math.tau * i / n) + w * math.sin(math.tau * i / n)
                        l = e.cross(d)
                        p = a + e * t + d * (r - 0.012)
                        k.hull([p + l * sx * 0.026 + e * sy * 0.022 for sx in (-1, 1) for sy in (-1, 1)] + ([p + d * h + l * sx * 0.006 + e * sy * 0.016 for sx in (-1, 1) for sy in (-1, 1)] if fina else [p + d * h]), 'Brass')
        if colide: k.solid(k.m, [(sx * 0.3, h, sz * 0.3) for sx in (-1, 1) for sz in (-1, 1) for h in (0.0, 1.0)])


def relogio(k, x, y, z, yaw, h=3, m=12, r=0.19):
    with k.frame(x, y, z, yaw):
        disco = lambda q, t, n=20: [(math.sin(math.tau * i / n) * q, math.cos(math.tau * i / n) * q, t) for i in range(n)]
        k.rings([disco(r, 0.0), disco(r, 0.045), disco(r - 0.02, 0.055), disco(r - 0.024, 0.036)], 'ClothBlack', (True, False), True)
        k.face(disco(r - 0.024, 0.036)[::-1], 'EyeWhite')
        for i in range(12):
            a = math.tau * i / 12
            with k.frame(-math.sin(a) * (r - 0.05), math.cos(a) * (r - 0.05), 0.04, 0, 0, math.degrees(a)): k.box((0, 0, 0), (0.008 if i % 3 else 0.014, 0.022, 0.004), 'Black')
        for a, l, w in ((math.tau * ((h % 12) + m / 60) / 12, 0.085, 0.014), (math.tau * m / 60, 0.125, 0.009)):
            with k.frame(0, 0, 0.044 if l < 0.1 else 0.05, 0, 0, math.degrees(a)): k.box((0, l / 2 - 0.012, 0), (w, l, 0.004), 'Black')


def prato(k, x, y, z, comida=None, talher=True, yaw=0, cor='EyeWhite'):
    with k.frame(x, y, z, yaw):
        torno_y(k, [(0.058, 0.0), (0.12, 0.02), (0.117, 0.025), (0.06, 0.01)], cor, 9, tampas=(False, True))
        if comida: k.blob((0.01, 0.014, 0), (0.05, 0.022, 0.04), comida, 0, 0.1, 3, False, False, 0, -0.002)
        if talher:
            for s, c in ((-1, 0.012), (1, 0.016)): k.box((s * 0.16, 0.004, 0), (c, 0.005, 0.19), 'MetalLight')


def copo(k, x, y, z, cor='PlasterSky'): torno_y(k, [(0.026, y), (0.034, y + 0.095), (0.029, y + 0.095), (0.023, y + 0.012)], cor, 9, x, z)


def bandeja(k, x, y, z, yaw=0, seed=0):
    cor = ('PlasterOchre', 'LabTeal', 'ClothRed')[seed % 3]
    with k.frame(x, y, z, yaw):
        k.box((0, 0.006, 0), (0.42, 0.012, 0.3), cor)
        for s in (-1, 1):
            k.box((s * 0.205, 0.016, 0), (0.012, 0.022, 0.3), cor)
            k.box((0, 0.016, s * 0.145), (0.398, 0.022, 0.012), cor)
        prato(k, -0.06, 0.0125, 0, ('Mud', 'MossGreen', None)[seed % 3], False)
        copo(k, 0.13, 0.0125, 0.07)
        k.box((0.1, 0.0165, -0.05), (0.014, 0.006, 0.16), 'MetalLight', (8, 0, 0))


def mesa_refeitorio(k, x, y, z, yaw=0, w=3.0, tampo='PlasterCream', banco='LabTeal', caida=False, coisas=2, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y + (0.832 if caida else 0), z, yaw, 90 if caida else 0):
        k.box((0, 0.745, 0), (w, 0.05, 0.78), tampo, bevel=0.012)
        k.box((0, 0.71, 0), (w - 0.1, 0.03, 0.66), 'MetalPlateDark')
        for s in (-1, 1): k.box((0, 0.44, s * 0.68), (w, 0.045, 0.3), banco, bevel=0.012)
        for q in (-1, 1):
            u = q * (w / 2 - 0.4)
            k.box((u, 0.375, 0), (0.07, 0.64, 0.07), 'MetalPlateDark')
            k.box((u, 0.03, 0), (0.09, 0.06, 1.5), 'MetalPlateDark', bevel=0.01)
            for s in (-1, 1):
                k.box((u, 0.24, s * 0.68), (0.06, 0.36, 0.06), 'MetalPlateDark')
                k.box((u, 0.2, s * 0.35), (0.05, 0.05, 0.6), 'MetalPlateDark')
        if not caida:
            for i in range(coisas): bandeja(k, -w / 2 + (i + 0.6) * w / (coisas + 0.2), 0.771, rng.choice((-0.18, 0.18)), rng.uniform(-14, 14), rng.randrange(9))
        solido_caixa(k, -w / 2, w / 2, 0.0, 0.77, -0.4, 0.4)
        for s in (-1, 1): solido_caixa(k, -w / 2, w / 2, 0.0, 0.46, s * 0.53, s * 0.83)


def balcao(k, x0, x1, z0, z1, y, h=1.0, cor='LabTeal', topo='Marble', base='MetalDark', frente=None, passo=0.8):
    k.box(((x0 + x1) / 2, y + 0.05, (z0 + z1) / 2), (x1 - x0 - 0.08, 0.1, z1 - z0 - 0.08), base)
    k.box(((x0 + x1) / 2, y + (h - 0.05 + 0.1) / 2, (z0 + z1) / 2), (x1 - x0, h - 0.15, z1 - z0), cor)
    k.box(((x0 + x1) / 2, y + h - 0.025, (z0 + z1) / 2), (x1 - x0 + 0.08, 0.05, z1 - z0 + 0.08), topo, bevel=0.012)
    if frente:
        ex = x1 - x0 > z1 - z0
        L = (x1 - x0) if ex else (z1 - z0)
        n = max(1, round(L / passo))
        for i in range(n):
            u = -L / 2 + (i + 0.5) * L / n
            with k.frame((x0 + x1) / 2, y, (z0 + z1) / 2, 0 if ex else 90):
                meio = (z1 - z0) / 2 if ex else (x1 - x0) / 2
                s = 1 if frente in ('z+', 'x+') else -1
                k.box((u, h * 0.52, s * (meio + 0.008)), (L / n - 0.08, h - 0.32, 0.022), 'PlasterWhite' if cor != 'PlasterWhite' else 'LabTeal', bevel=0.006)
                k.box((u + L / n * 0.36, h * 0.62, s * (meio + 0.034)), (0.02, 0.14, 0.03), 'MetalLight')
    solido_caixa(k, x0 - 0.04, x1 + 0.04, y, y + h, z0 - 0.04, z1 + 0.04)


def fogao(k, x, y, z, yaw=0, w=1.6):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.06, 0), (w - 0.1, 0.12, 0.72), 'MetalDark')
        k.box((0, 0.5, 0), (w, 0.76, 0.8), 'MetalPlate', bevel=0.02)
        k.box((0, 0.9, 0), (w + 0.02, 0.04, 0.82), 'MetalDark', bevel=0.008)
        k.box((0, 1.05, -0.385), (w, 0.26, 0.05), 'MetalPlate', bevel=0.01)
        n = round(w / 0.8)
        for i in range(n):
            u = -w / 2 + (i + 0.5) * w / n
            k.box((u, 0.44, 0.412), (w / n - 0.12, 0.42, 0.03), 'ClothBlack', bevel=0.01)
            k.tube((u - 0.24, 0.7, 0.45), (u + 0.24, 0.7, 0.45), 0.014, None, 6, 'MetalLight')
            for q in (-1, 1): k.tube((u + q * 0.22, 0.7, 0.42), (u + q * 0.22, 0.7, 0.452), 0.01, None, 5, 'MetalLight')
            for a in (-0.18, 0.18):
                k.tube((u + a, 0.82, 0.4), (u + a, 0.82, 0.435), 0.028, None, 8, 'ClothRed')
                for b in (-0.19, 0.17):
                    k.tube((u + a, 0.92, b), (u + a, 0.935, b), 0.07, None, 10, 'SteelGrayDark')
                    for c in range(2): k.box((u + a, 0.945, b), (0.26, 0.016, 0.018), 'Black', (45 + 90 * c, 0, 0))
        solido_caixa(k, -w / 2, w / 2, 0, 0.95, -0.4, 0.4)


def panela(k, x, y, z, r=0.15, h=0.2, cor='MetalPlate'):
    torno_y(k, [(r * 0.96, y), (r, y + 0.02), (r, y + h), (r + 0.012, y + h + 0.008), (r - 0.012, y + h), (r - 0.012, y + 0.03)], cor, 12, x, z)
    for s in (-1, 1): k.box((x + s * (r + 0.03), y + h * 0.8, z), (0.05, 0.02, 0.08), 'Black')


def coifa(k, x, y, z, yaw, w, teto):
    with k.frame(x, 0, z, yaw):
        k.rings([[(sx * w / 2 * f, h, zz) for sx, zz in ((-1, d0), (1, d0), (1, d1), (-1, d1))] for f, d0, d1, h in ((1.0, -0.42, 0.5, y), (1.0, -0.42, 0.5, y + 0.14), (0.4, -0.42, 0.0, y + 0.6), (0.4, -0.42, 0.0, teto - 0.002))], 'MetalPlate', (True, False))
        k.box((0, y + 0.07, 0.51), (w - 0.1, 0.05, 0.02), 'MetalLight')


def lavadora(k, g, x, y, z, yaw=0, aberta=False, ligada=False, cor='LabWhite'):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.06, 0), (0.84, 0.12, 0.8), 'ConcreteDark')
        k.box((0, 0.7, 0), (0.8, 1.14, 0.76), cor, bevel=0.03)
        k.box((0, 1.14, 0.385), (0.72, 0.17, 0.02), 'LabTeal', bevel=0.006)
        for i in range(3): k.tube((-0.24 + i * 0.11, 1.14, 0.392), (-0.24 + i * 0.11, 1.14, 0.42), 0.03, None, 8, 'MetalDark')
        alvo = g if ligada else k
        alvo.push(k.m)
        alvo.box((0.22, 1.14, 0.4), (0.16, 0.06, 0.008), 'ToxicGlow' if ligada else 'Black')
        alvo.stack.pop()
        aro = lambda r, t: [(math.sin(math.tau * i / 16) * r, 0.64 + math.cos(math.tau * i / 16) * r, t) for i in range(16)]
        k.rings([aro(0.31, 0.375), aro(0.31, 0.42), aro(0.24, 0.42), aro(0.22, 0.385)], 'MetalPlate', (False, False), True)
        k.face(aro(0.23, 0.386)[::-1], 'Black')
        if aberta:
            with k.frame(0.3, 0.64, 0.43, 0, 0, 0):
                with k.frame(0, 0, 0, 105):
                    d = lambda r, t: [(-0.28 + math.sin(math.tau * i / 16) * r, math.cos(math.tau * i / 16) * r, t) for i in range(16)]
                    k.rings([d(0.27, -0.03), d(0.27, 0.03), d(0.2, 0.05), d(0.2, -0.03)], 'MetalLight', (False, False), True)
                    k.face(d(0.205, 0.02)[::-1], 'Glass', False, True)
        else:
            k.rings([aro(0.255, 0.42), aro(0.25, 0.45), aro(0.18, 0.455)], 'MetalLight', (False, False), True)
            k.face(aro(0.185, 0.45)[::-1], 'IceDark')
            k.box((0.27, 0.64, 0.445), (0.05, 0.12, 0.03), 'MetalDark', bevel=0.006)
        solido_caixa(k, -0.42, 0.42, 0, 1.28, -0.4, 0.42)


def cesto(k, x, y, z, cor='PlasterSky', roupa='EyeWhite'):
    k.rings([[(x + sx * w, y + h, z + sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, d, h in ((0.24, 0.17, 0), (0.31, 0.23, 0.32), (0.33, 0.25, 0.33), (0.29, 0.21, 0.32), (0.27, 0.19, 0.18))], cor)
    if roupa: k.blob((x, y + 0.3, z), (0.24, 0.12, 0.16), roupa, 1, 0.16, 5, True, False, 0.9)


def gavetoes(k, x, y, z, yaw, cols=3, lins=3, aberta=None, w=0.86, h=0.78, d=2.1, funda=0.5):
    with k.frame(x, y, z, yaw):
        W, H = cols * w + 0.16, lins * h + 0.2
        k.box((0, H / 2, funda / 2), (W, H, funda), 'MetalPlate')
        for i in range(cols):
            for j in range(lins):
                u, v = -W / 2 + 0.08 + (i + 0.5) * w, 0.12 + (j + 0.5) * h
                if (i, j) == aberta:
                    k.box((u, v, funda + 0.008), (w - 0.1, h - 0.1, 0.016), 'Black')
                    L = 1.45
                    k.box((u, v - 0.24, funda + 0.02 + L / 2), (w - 0.18, 0.03, L - 0.02), 'MetalLight')
                    for s in (-1, 1): k.box((u + s * (w - 0.18) / 2, v - 0.21, funda + 0.02 + L / 2), (0.02, 0.07, L - 0.02), 'MetalLight')
                    k.box((u, v, funda + L + 0.03), (w - 0.06, h - 0.06, 0.05), 'MetalPlateDark', bevel=0.012)
                    k.box((u, v - 0.02, funda + L + 0.08), (0.24, 0.03, 0.03), 'MetalLight', bevel=0.008)
                    k.rings([[(u + a * r, v - 0.222 + b, funda + t) for a, b in ((-1, 0.0), (-0.86, 0.12 * q), (-0.4, 0.23 * q), (0.0, 0.26 * q), (0.4, 0.23 * q), (0.86, 0.12 * q), (1, 0.0))] for t, r, q in ((0.06, 0.2, 0.7), (0.3, 0.24, 1.0), (0.62, 0.27, 1.05), (0.95, 0.24, 0.85), (1.2, 0.2, 0.6), (1.38, 0.17, 0.85))], 'ClothWhite', (True, True), True, closed=True)
                    k.solid(k.m, [(u + sx * w * 0.42, yy, zz) for sx in (-1, 1) for yy in (v - 0.26, v + 0.05) for zz in (funda, funda + L + 0.06)])
                    continue
                k.box((u, v, funda + 0.02), (w - 0.06, h - 0.06, 0.04), 'SteelGrayLight', bevel=0.012)
                k.box((u, v - 0.02, funda + 0.06), (0.24, 0.03, 0.04), 'MetalDark', bevel=0.008)
                k.box((u, v + 0.18, funda + 0.045), (0.16, 0.08, 0.008), 'Paper')
        solido_caixa(k, -W / 2, W / 2, 0, H, 0, funda + 0.04)


def mesa_inox(k, x, y, z, yaw=0, w=0.8, d=2.0, h=0.88, lencol=False):
    with k.frame(x, y, z, yaw):
        k.box((0, h - 0.03, 0), (w, 0.04, d), 'MetalLight')
        for s in (-1, 1):
            k.box((s * (w / 2 - 0.015), h + 0.015, 0), (0.03, 0.05, d), 'MetalLight')
            k.box((0, h + 0.015, s * (d / 2 - 0.015)), (w - 0.06, 0.05, 0.03), 'MetalLight')
            k.box((0, (h - 0.05) / 2 + 0.03, s * d * 0.3), (0.22, h - 0.11, 0.22), 'MetalPlate', bevel=0.02)
            k.box((0, 0.03, s * d * 0.3), (0.5, 0.06, 0.4), 'MetalPlateDark', bevel=0.014)
        if not lencol: k.tube((0, h - 0.012, d * 0.42), (0, h - 0.004, d * 0.42), 0.035, None, 10, 'Black')
        if lencol: k.rings([[(a * r, h - 0.008 + b, t) for a, b in ((-1, 0.0), (-0.86, 0.12 * q), (-0.4, 0.23 * q), (0.0, 0.26 * q), (0.4, 0.23 * q), (0.86, 0.12 * q), (1, 0.0))] for t, r, q in ((-0.88, 0.2, 0.7), (-0.6, 0.24, 1.0), (-0.2, 0.27, 1.05), (0.2, 0.24, 0.85), (0.6, 0.2, 0.6), (0.86, 0.17, 0.85))], 'ClothWhite', (True, True), True)
        solido_caixa(k, -w / 2, w / 2, 0, h + 0.03, -d / 2, d / 2)


def foco(k, g, x, z, y, teto, aceso=True):
    k.tube((x, teto + 0.01, z), (x, teto - 0.06, z), 0.14, 0.12, 12, 'MetalPlateDark')
    k.path([(x, teto - 0.05, z), (x, teto - 0.35, z), (x + 0.55, teto - 0.45, z + 0.1), (x + 0.6, y + 0.5, z + 0.1), (x + 0.32, y + 0.24, z + 0.05)], 0.03, 8, 'LabWhite')
    with k.frame(x, y, z, 0, 0, 10):
        torno_y(k, [(0.1, 0.22), (0.3, 0.16), (0.42, 0.02), (0.42, -0.02), (0.38, -0.02), (0.3, 0.02)], 'LabWhite', 18, tampas=(True, True))
        alvo = g if aceso else k
        alvo.push(k.m)
        for i in range(6): alvo.tube((*[giro(i, 6, 0.23)[0]], 0.012, giro(i, 6, 0.23)[1]), (giro(i, 6, 0.23)[0], -0.012, giro(i, 6, 0.23)[1]), 0.07, None, 10, 'Flash' if aceso else 'EyeWhite')
        alvo.stack.pop()
    if aceso:
        q = k.m @ Vector((x, y - 0.3, z))
        spot('luz', q.x, q.y, q.z, 5, (6, 2.0, 1), 'Flash')


def tanque_lama(k, x0, x1, z0, z1, y, h=1.9, nivel=0.45, cor='AirlinerTeal', lama='Mud', eixo='x'):
    e = 0.1
    for a, b, c, d in ((x0, x1, z0, z0 + e), (x0, x1, z1 - e, z1), (x0, x0 + e, z0 + e, z1 - e), (x1 - e, x1, z0 + e, z1 - e)):
        bloco(k, (a, y, c), (b, y + h, d), cor)
    for a, b, c, d in ((x0 - 0.06, x1 + 0.06, z0 - 0.06, z0 + e + 0.03), (x0 - 0.06, x1 + 0.06, z1 - e - 0.03, z1 + 0.06), (x0 - 0.06, x0 + e + 0.03, z0 + e + 0.03, z1 - e - 0.03), (x1 - e - 0.03, x1 + 0.06, z0 + e + 0.03, z1 - e - 0.03)): bloco(k, (a, y + h, c), (b, y + h + 0.09, d), 'MetalPlateDark', solido=False)
    n = max(2, round((x1 - x0) / 1.1))
    for i in range(1, n):
        u = x0 + (x1 - x0) * i / n
        for zz, s in ((z0, -1), (z1, 1)): k.box((u, y + h / 2, zz + s * 0.035), (0.09, h - 0.02, 0.07), 'MetalPlateDark')
    n = max(2, round((z1 - z0) / 1.1))
    for i in range(1, n):
        u = z0 + (z1 - z0) * i / n
        for xx, s in ((x0, -1), (x1, 1)): k.box((xx + s * 0.035, y + h / 2, u), (0.07, h - 0.02, 0.09), 'MetalPlateDark')
    yy = y + h - nivel
    nx, nz = max(3, round((x1 - x0) / 0.7)), max(3, round((z1 - z0) / 0.7))
    px = lambda i, j: (x0 + e + (x1 - x0 - 2 * e) * i / nx, yy + (0.0 if i in (0, nx) or j in (0, nz) else 0.09 * noise.noise(Vector((i * 0.6 + x0, j * 0.6, 1.3)))), z0 + e + (z1 - z0 - 2 * e) * j / nz)
    for i in range(nx):
        for j in range(nz): k.face([px(i, j), px(i, j + 1), px(i + 1, j + 1), px(i + 1, j)], lama, True)
    solido_caixa(k, x0, x1, y, yy, z0, z1)
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    if eixo == 'x': viga(k, (cx, y + h + 0.2, z0 - 0.04), (cx, y + h + 0.2, z1 + 0.04), 0.22, 0.3, 'Hazard')
    else: viga(k, (x0 - 0.04, y + h + 0.2, cz), (x1 + 0.04, y + h + 0.2, cz), 0.22, 0.3, 'Hazard')
    k.tube((cx, yy - 0.1, cz), (cx, y + h + 0.32, cz), 0.05, None, 8, 'MetalLight')
    k.tube((cx, y + h + 0.32, cz), (cx, y + h + 0.5, cz), 0.2, 0.2, 12, 'MetalDark')
    k.tube((cx, y + h + 0.5, cz), (cx, y + h + 1.0, cz), 0.17, None, 12, 'ClothBlue')
    for i in range(8):
        a, b = giro(i, 8, 0.18)
        k.box((cx + a, y + h + 0.75, cz + b), (0.012, 0.4, 0.05), 'ClothNavy', (math.degrees(math.atan2(a, b)), 0, 0))
    k.tube((cx, y + h + 1.0, cz), (cx, y + h + 1.07, cz), 0.19, 0.1, 12, 'ClothNavy')


def feixe_hastes(k, x, y, z, yaw=0, comp=9.0, n=9, camadas_=3, r=0.085, cor='SteelGrayDark', bercos=3, seed=1):
    rng = random.Random(seed)
    larg = n * (2 * r + 0.012)
    with k.frame(x, y, z, yaw):
        for i in range(bercos):
            u = -comp / 2 + 0.9 + (comp - 1.8) * i / (bercos - 1)
            k.box((u, 0.17, 0), (0.24, 0.34, larg + 0.34), 'ConcreteDark', bevel=0.02)
            for s in (-1, 1): k.box((u, 0.34 + camadas_ * r, s * (larg / 2 + 0.06)), (0.1, camadas_ * 2 * r + 0.24, 0.08), 'Hazard', bevel=0.01)
            for c in range(1, camadas_): k.box((u, 0.34 + c * (2 * r + 0.035) - 0.012, 0), (0.12, 0.074, larg), 'PlankDark')
        for c in range(camadas_):
            for i in range(n):
                if c == camadas_ - 1 and rng.random() < 0.3: continue
                w = -larg / 2 + (i + 0.5) * larg / n
                h = 0.34 + c * (2 * r + 0.035) + r + 0.002
                d = rng.uniform(-0.12, 0.12)
                tom = 'Rust' if rng.random() < 0.16 else cor
                dentro = 0 < i < n - 1 and c < camadas_ - 2
                k.tube((-comp / 2 + d, h, w), (comp / 2 + d - 0.35, h, w), r - 0.018, None, 4 if dentro else 5, tom, (True, False))
                k.tube((comp / 2 + d - 0.35, h, w), (comp / 2 + d, h, w), r - 0.002, None, 6, 'MetalLight', (False, True))
        solido_caixa(k, -comp / 2 - 0.1, comp / 2 + 0.1, 0, 0.4 + camadas_ * (2 * r + 0.035), -larg / 2 - 0.12, larg / 2 + 0.12)


def ponte_rolante(k, x0, x1, z, y, gancho_y, carro=0.0, cor='Hazard'):
    for d in (-0.42, 0.42): viga(k, (x0, y, z + d), (x1, y, z + d), 0.5, 0.24, cor, 0.07, 0.07)
    for x in (x0, x1):
        k.box((x, y - 0.44, z), (0.3, 0.38, 1.7), 'MetalPlateDark', bevel=0.03)
        for d in (-0.6, 0.6): k.tube((x - 0.06, y - 0.62, z + d), (x + 0.06, y - 0.62, z + d), 0.14, None, 12, 'MetalDark')
    c = (x0 + x1) / 2 + carro
    k.box((c, y + 0.36, z), (1.0, 0.2, 1.24), 'MetalPlateDark', bevel=0.02)
    k.tube((c - 0.42, y + 0.62, z), (c + 0.42, y + 0.62, z), 0.2, None, 14, 'HullRed')
    k.box((c + 0.62, y + 0.6, z), (0.36, 0.34, 0.34), 'ClothBlue', bevel=0.03)
    for d in (-0.14, 0.14): k.tube((c + d, y + 0.42, z), (c + d * 0.6, gancho_y + 0.42, z), 0.016, None, 5, 'MetalDark', (False, False))
    k.box((c, gancho_y + 0.28, z), (0.34, 0.36, 0.2), cor, bevel=0.05)
    k.path([(c, gancho_y + 0.12, z), (c, gancho_y - 0.04, z), (c + 0.12, gancho_y - 0.16, z), (c + 0.1, gancho_y - 0.3, z), (c - 0.03, gancho_y - 0.36, z), (c - 0.14, gancho_y - 0.27, z)], [0.045, 0.05, 0.055, 0.05, 0.045, 0.025], 7, 'MetalDark')


def trilho_ponte(k, x, z0, z1, y, lado, passo=4.0):
    viga(k, (x, y, z0), (x, y, z1), 0.36, 0.22, 'MetalPlateDark', 0.06, 0.05)
    n = max(1, round((z1 - z0) / passo))
    for i in range(n):
        z = z0 + (i + 0.5) * (z1 - z0) / n
        k.hull([(x + lado * a, y - 0.18 - b, z + s * 0.08) for a, b in ((-0.1, 0.0), (0.3, 0.0), (0.3, 0.75), (0.22, 0.75), (-0.1, 0.12)) for s in (-1, 1)], 'MetalPlateDark')


def guincho(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.12, 0), (3.6, 0.24, 2.0), 'MetalPlateDark', bevel=0.03)
        for s in (-1, 1):
            k.hull([(s * 1.05 + q * 0.09, h, d) for q in (-1, 1) for h, d in ((0.24, -0.8), (0.24, 0.8), (1.25, 0.45), (1.55, 0.0), (1.25, -0.45))], 'HullRed')
            k.tube((s * 0.86, 1.1, 0), (s * 0.94, 1.1, 0), 0.86, None, 22, 'HullRed')
            k.tube((s * 1.14, 1.1, 0), (s * 1.3, 1.1, 0), 0.2, None, 12, 'MetalLight')
        k.tube((-0.86, 1.1, 0), (0.86, 1.1, 0), 0.5, None, 18, 'MetalDark')
        for i in range(15): k.tube((-0.78 + i * 0.108, 1.1, 0), (-0.78 + i * 0.108 + 0.1, 1.1, 0), 0.57 if i < 9 else 0.63, None, 16, 'Rust' if i % 5 == 2 else 'SteelGrayDark')
        k.box((1.62, 0.72, 0.1), (0.5, 0.96, 0.9), 'AirlinerTeal', bevel=0.05)
        k.tube((1.62, 0.78, -0.35), (1.62, 0.78, -1.2), 0.34, None, 14, 'ClothBlue')
        for i in range(5): k.tube((1.62, 0.78, -0.45 - i * 0.15), (1.62, 0.78, -0.49 - i * 0.15), 0.38, None, 14, 'ClothNavy')
        k.path([(-1.5, 0.24, 0.6), (-1.5, 1.0, 0.7), (-1.42, 1.45, 0.95)], 0.03, 6, 'MetalLight')
        k.blob((-1.42, 1.48, 0.97), 0.06, 'Black', 1)
        k.solid(k.m, [(sx * 1.85, h, sz * 1.0) for sx in (-1, 1) for h in (0, 1.5) for sz in (-1, 1)])


def torno_mecanico(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        for s in (-0.95, 0.85): k.box((s, 0.36, 0), (0.62, 0.72, 0.62), 'PaintGreen', bevel=0.03)
        k.box((0, 0.2, 0), (1.3, 0.05, 0.6), 'MetalDark')
        k.box((0, 0.8, 0), (2.6, 0.16, 0.5), 'PaintGreen', bevel=0.02)
        for s in (-0.15, 0.15): k.box((0.25, 0.896, s), (2.0, 0.048, 0.07), 'MetalLight')
        k.box((-0.95, 1.12, 0), (0.66, 0.48, 0.56), 'PaintGreen', bevel=0.04)
        k.tube((-0.62, 1.12, 0), (-0.46, 1.12, 0), 0.2, None, 14, 'MetalLight')
        for i in range(3):
            a, b = giro(i, 3, 0.12)
            k.box((-0.43, 1.12 + a, b), (0.07, 0.06, 0.06), 'MetalDark')
        k.tube((-0.42, 1.12, 0), (0.62, 1.12, 0), 0.065, None, 10, 'MetalLight')
        k.tube((0.62, 1.12, 0), (0.86, 1.12, 0), 0.012, 0.05, 8, 'MetalDark')
        k.box((1.0, 1.05, 0), (0.34, 0.32, 0.34), 'PaintGreen', bevel=0.03)
        k.box((0.2, 0.98, 0.02), (0.4, 0.12, 0.56), 'MetalPlateDark', bevel=0.02)
        k.box((0.2, 1.08, 0.14), (0.12, 0.112, 0.2), 'MetalLight')
        k.tube((0.2, 0.92, 0.3), (0.2, 0.92, 0.4), 0.1, None, 12, 'MetalLight')
        for i, c in enumerate(('HullRed', 'Hazard', 'PaintGreen')): k.tube((-1.12 + i * 0.12, 1.18, 0.28), (-1.12 + i * 0.12, 1.18, 0.31), 0.03, None, 8, c)
        solido_caixa(k, -1.3, 1.3, 0, 1.3, -0.34, 0.36)


def bancada(k, x, y, z, yaw=0, w=2.4, coisas=True, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        k.box((0, 0.87, 0), (w, 0.07, 0.75), 'WoodDark', bevel=0.01)
        for s in (-1, 1):
            for d in (-0.3, 0.3): k.box((s * (w / 2 - 0.09), 0.415, d), (0.08, 0.83, 0.08), 'MetalPlateDark')
        k.box((0, 0.22, 0), (w - 0.24, 0.035, 0.6), 'MetalPlate')
        if coisas:
            k.box((w / 2 - 0.4, 0.99, 0.18), (0.18, 0.16, 0.26), 'ClothBlue', bevel=0.02)
            for q in (-1, 1): k.box((w / 2 - 0.4, 1.1, 0.24 + q * 0.055), (0.2, 0.07, 0.06), 'ClothBlue' if q < 0 else 'MetalLight', bevel=0.008)
            k.tube((w / 2 - 0.4, 1.02, 0.31), (w / 2 - 0.4, 1.02, 0.44), 0.014, None, 6, 'MetalLight')
            k.tube((w / 2 - 0.5, 1.02, 0.44), (w / 2 - 0.3, 1.02, 0.44), 0.01, None, 5, 'MetalLight')
            for i in range(3): torno_y(k, [(0.05, 0.906), (0.05, 1.03 + 0.03 * i), (0.044, 1.035 + 0.03 * i)], ('HullRed', 'Hazard', 'PaintGreen')[i], 10, -w / 2 + 0.22 + i * 0.14, -0.2)
            k.box((-0.1, 0.92, 0.1), (0.34, 0.025, 0.045), 'MetalLight', (24, 0, 0))
            k.box((0.12, 0.918, -0.12), (0.26, 0.02, 0.04), 'MetalDark', (-38, 0, 0))
        for i in range(2): k.box((-w * 0.25 + i * w * 0.42, 0.36, 0), (0.42, 0.24, 0.34), ('Rust', 'ClothOlive')[i], (rng.uniform(-12, 12), 0, 0), 0.02)
        solido_caixa(k, -w / 2, w / 2, 0, 0.91, -0.38, 0.38)


def painel_ferramentas(k, x, y, z, yaw=0, w=2.2, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.02), (w, 1.0, 0.04), 'PlankLight', bevel=0.006)
        for i in range(int(w / 0.2)):
            u = -w / 2 + 0.16 + i * 0.2
            q = rng.random()
            if q < 0.2: continue
            k.tube((u, 0.372, 0.035), (u, 0.372, 0.1), 0.008, None, 5, 'MetalDark')
            c = rng.uniform(0.24, 0.5)
            if q < 0.55:
                k.box((u, 0.36 - c / 2, 0.056), (0.028, c, 0.014), 'MetalLight')
                k.tube((u, 0.34, 0.047), (u, 0.34, 0.069), 0.035, None, 8, 'MetalLight')
                k.tube((u, 0.36 - c, 0.047), (u, 0.36 - c, 0.069), 0.03, None, 6, 'MetalLight')
            elif q < 0.8:
                k.tube((u, 0.36, 0.062), (u, 0.36 - c, 0.062), 0.016, None, 6, rng.choice(('ClothRed', 'WoodLight', 'Hazard')))
                k.box((u, 0.37 - c, 0.062), (0.12, 0.05, 0.046), 'MetalDark', bevel=0.006)
            else:
                k.box((u, 0.34 - c / 2, 0.049), (0.078, c, 0.008), 'MetalLight')
                k.box((u, 0.3, 0.0575), (0.1, 0.13, 0.045), 'WoodLight', bevel=0.008)


def gerador_grande(k, g, x, y, z, yaw=0, teto=6.6, cor='AirlinerTeal', aberto=False, ligado=False):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.14, 0), (1.9, 0.28, 5.4), 'ConcreteDark', bevel=0.03)
        for s in (-1, 1): k.box((s * 0.62, 0.38, 0), (0.18, 0.2, 5.0), 'MetalPlateDark')
        k.box((0, 1.0, 0.5), (1.1, 1.05, 2.5), cor, bevel=0.07)
        k.box((0, 1.66, 0.5), (0.7, 0.28, 2.2), 'MetalPlateDark', bevel=0.05)
        for i in range(5):
            for s in (-1, 1):
                k.tube((s * 0.44, 1.5, -0.42 + i * 0.46), (s * 0.44, 1.72, -0.42 + i * 0.46), 0.13, 0.11, 10, 'SteelGrayDark')
                k.tube((s * 0.5, 1.3, -0.42 + i * 0.46), (s * 0.68, 1.16, -0.42 + i * 0.46), 0.045, None, 7, 'Rust')
        for s in (-1, 1): k.tube((s * 0.7, 1.12, -0.6), (s * 0.7, 1.12, 1.7), 0.1, None, 9, 'Rust')
        k.box((0, 1.15, 2.05), (1.5, 1.6, 0.42), 'MetalPlateDark', bevel=0.04)
        for i in range(9): k.box((0, 0.5 + i * 0.16, 2.28), (1.3, 0.05, 0.03), 'MetalLight')
        k.tube((0, 1.0, -0.86), (0, 1.0, -2.2), 0.62, None, 18, 'Hazard')
        for i in range(6): k.tube((0, 1.0, -1.05 - i * 0.18), (0, 1.0, -1.1 - i * 0.18), 0.66, None, 18, 'MetalPlateDark')
        k.tube((0, 1.0, -2.2), (0, 1.0, -2.42), 0.5, 0.36, 18, 'MetalPlateDark')
        k.box((0.0, 1.86, -1.645), (0.7, 0.5, 0.8), cor, bevel=0.03)
        k.box((0, 1.0, -0.8), (0.9, 0.7, 0.14), 'MetalDark')
        with k.frame(0.36, 1.86, -1.6, 90):
            for i in range(3):
                k.tube((-0.2 + i * 0.2, 0.08, 0.0), (-0.2 + i * 0.2, 0.08, 0.02), 0.07, None, 12, 'EyeWhite')
                k.box((-0.2 + i * 0.2 + 0.012, 0.1, 0.023), (0.008, 0.06, 0.004), 'ClothRed', (0, 0, 30 - i * 40))
            alvo = g if ligado else k
            alvo.push(k.m)
            for i, c in enumerate(('ToxicGlow', 'Hazard', 'Red')): alvo.box((-0.2 + i * 0.2, -0.12, 0.012), (0.05, 0.05, 0.02), c)
            alvo.stack.pop()
        k.tube((0.7, 1.12, 1.55), (0.7, 1.9, 1.55), 0.1, None, 10, 'Rust')
        k.tube((0.7, 1.9, 1.55), (0.7, 2.9, 1.55), 0.24, None, 14, 'SteelGrayDark')
        k.tube((0.7, 2.9, 1.55), (0.7, teto - y, 1.55), 0.13, None, 10, 'Rust', (True, False))
        k.tube((0.7, teto - y - 0.08, 1.55), (0.7, teto - y - 0.002, 1.55), 0.26, None, 14, 'MetalPlateDark')
        solido_caixa(k, -0.95, 0.95, 0, 0.4, -2.7, 2.7)
        solido_caixa(k, -0.76, 0.76, 0.4, 1.9, -2.45, 2.3)


def ventilador(k, x, y, z, yaw, r=1.9, pas=7, motor=True, fundo='Black', angulo=11):
    with k.frame(x, y, z, yaw):
        n = 28
        aro = lambda q, t: [(math.sin(math.tau * i / n) * q, math.cos(math.tau * i / n) * q, t) for i in range(n)]
        k.rings([aro(r + 0.34, 0.0), aro(r + 0.34, 0.14), aro(r + 0.22, 0.6), aro(r + 0.06, 0.6), aro(r + 0.02, 0.16), aro(r + 0.02, 0.03)], 'MetalPlateDark', (True, False), True)
        k.face(aro(r + 0.03, 0.032)[::-1], fundo)
        for i in range(14):
            a, b = giro(i, 14, r + 0.28)
            k.tube((a, b, 0.12), (a, b, 0.18), 0.035, None, 6, 'MetalLight')
        k.tube((0, 0, 0.1), (0, 0, 0.5), 0.36, 0.3, 14, 'HullRed')
        k.tube((0, 0, 0.5), (0, 0, 0.6), 0.2, 0.05, 12, 'HullRed')
        for i in range(pas):
            with k.frame(0, 0, 0.3, 0, 0, angulo + 360 * i / pas):
                pts = []
                for q, w, t in ((0.3, 0.2, 34), (r * 0.45, 0.34, 26), (r * 0.75, 0.42, 18), (r * 0.96, 0.4, 12)):
                    c, s = math.cos(math.radians(t)), math.sin(math.radians(t))
                    pts.append([(sx * w * c, q, sx * w * s + e * 0.018) for sx, e in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
                k.rings(pts, 'SteelGrayLight', (True, True))
        if motor:
            for i in range(3):
                a, b = giro(i, 3, r + 0.12, 0.5)
                k.tube((a, b, 0.56), (0, 0, 0.8), 0.045, None, 7, 'Hazard')
            k.tube((0, 0, 0.66), (0, 0, 1.15), 0.22, None, 12, 'ClothBlue')
        k.solid(k.m, [(sx * (r + 0.3) * u, (r + 0.3) * v, t) for sx in (-1, 1) for u, v in ((0.4, 1), (1, 0.4), (1, -0.4), (0.4, -1)) for t in (0, 0.62)])


def bomba_gigante(k, x, y, z, yaw=0, cor='AirlinerTeal', s=1.0, ate=None):
    with k.frame(x, y, z, yaw, 0, 0, s):
        k.box((0, 0.22, 0), (3.3, 0.44, 3.3), 'ConcreteDark', bevel=0.08)
        torno_y(k, [(1.0, 0.44), (1.3, 0.52), (1.48, 0.8), (1.48, 1.1), (1.3, 1.4), (0.95, 1.52), (0.7, 1.55)], cor, 22)
        for i in range(12):
            a, b = giro(i, 12, 0.83)
            k.tube((a, 1.5, b), (a, 1.64, b), 0.05, None, 6, 'MetalLight')
        torno_y(k, [(0.62, 1.55), (0.62, 1.95), (0.72, 1.95), (0.72, 2.06), (0.55, 2.06)], 'MetalPlateDark', 18, tampas=(False, True))
        for i in range(4):
            a, b = giro(i, 4, 0.5, 0.5)
            k.box((a, 2.32, b), (0.16, 0.54, 0.16), cor, (math.degrees(math.atan2(a, b)), 0, 0), 0.02)
        k.tube((0, 2.06, 0), (0, 2.6, 0), 0.12, None, 10, 'MetalLight')
        torno_y(k, [(0.7, 2.58), (0.7, 2.68), (0.6, 2.7), (0.6, 3.75), (0.5, 3.9), (0.24, 3.98)], 'Hazard', 20)
        for i in range(20):
            a, b = giro(i, 20, 0.63)
            k.box((a, 3.2, b), (0.025, 0.92, 0.08), 'MetalPlateDark', (math.degrees(math.atan2(a, b)), 0, 0))
        k.box((0, 3.1, 0.72), (0.4, 0.5, 0.26), 'MetalPlateDark', bevel=0.03)
        k.tube((0.75, 0.95, 0.75), (0.75, 0.95, 2.1), 0.46, None, 16, cor)
        k.tube((0.75, 0.95, 1.95), (0.75, 0.95, 2.09), 0.6, None, 16, 'MetalPlateDark')
        for q in range(3): solido_caixa(k, *((-1.65, 1.65, 0, 0.44, -1.65, 1.65), (-1.25, 1.25, 0.44, 1.6, -1.25, 1.25), (-0.65, 0.65, 1.6, 3.9, -0.65, 0.65))[q])


def quadro_eletrico(k, g, x, y, z, yaw=0, n=3, aberto=1, cor='SteelGrayLight', ligado=True, seed=1, w=0.8, h=2.1, teto=None):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        W = n * w
        k.box((0, 0.05, 0.25), (W - 0.04, 0.1, 0.46), 'MetalDark')
        for i in range(n):
            u = -W / 2 + (i + 0.5) * w
            if i == aberto:
                for lo, hi in (((u - w / 2, 0.1, 0.0), (u - w / 2 + 0.03, h, 0.5)), ((u + w / 2 - 0.03, 0.1, 0.0), (u + w / 2, h, 0.5)), ((u - w / 2 + 0.03, h - 0.03, 0.0), (u + w / 2 - 0.03, h, 0.5)), ((u - w / 2 + 0.03, 0.1, 0.0), (u + w / 2 - 0.03, h - 0.03, 0.05))): bloco(k, lo, hi, cor, solido=False)
                for r in range(4):
                    yy = 0.5 + r * 0.38
                    k.box((u, yy, 0.09), (w - 0.14, 0.2, 0.08), 'ClothBlack')
                    for c in range(7):
                        on = rng.random() < 0.7
                        k.box((u - w / 2 + 0.13 + c * (w - 0.26) / 6, yy + (0.03 if on else -0.03), 0.145), (0.035, 0.07, 0.03), 'EyeWhite' if on else 'ClothRed')
                    k.path([(u - 0.3, yy - 0.1, 0.12), (u - 0.32, yy - 0.2, 0.17), (u - 0.2 + 0.1 * r, yy - 0.26, 0.15)], 0.009, 4, rng.choice(('ClothRed', 'ClothYellow', 'ClothBlue')))
                with k.frame(u - w / 2 + 0.01, 0.12, 0.5, 72 + 180): k.box((-(w - 0.04) / 2, (h - 0.14) / 2, 0), (w - 0.04, h - 0.14, 0.025), cor, bevel=0.006)
                continue
            k.box((u, (h + 0.1) / 2, 0.25), (w - 0.006, h - 0.1, 0.5), cor, bevel=0.01)
            k.box((u, (h + 0.1) / 2, 0.506), (w - 0.08, h - 0.22, 0.016), 'WinterShade', bevel=0.005)
            k.box((u + w * 0.36, h * 0.52, 0.528), (0.03, 0.16, 0.03), 'Black', bevel=0.006)
            for q in range(4): k.box((u, 0.36 + q * 0.04, 0.5175), (w * 0.5, 0.014, 0.006), 'MetalDark')
            alvo = g if ligado else k
            alvo.push(k.m)
            for q in range(3): alvo.box((u - 0.16 + q * 0.12, h - 0.28, 0.522), (0.045, 0.045, 0.016), rng.choice(('Red', 'ToxicGlow', 'Hazard')))
            alvo.stack.pop()
            for q in range(2):
                k.tube((u - 0.14 + q * 0.28, h - 0.5, 0.512), (u - 0.14 + q * 0.28, h - 0.5, 0.53), 0.085, None, 14, 'EyeWhite')
                k.box((u - 0.13 + q * 0.28, h - 0.48, 0.533), (0.008, 0.07, 0.004), 'Black', (0, 0, rng.uniform(-50, 50)))
        if teto:
            for i in range(n):
                u = -W / 2 + (i + 0.5) * w
                k.tube((u, h - 0.02, 0.2), (u, teto - y, 0.2), 0.045, None, 8, 'MetalPlate', (False, False))
        solido_caixa(k, -W / 2, W / 2, 0, h, 0, 0.53)


def transformador(k, g, x, y, z, yaw=0, faisca=False):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.1, 0), (1.9, 0.2, 1.3), 'ConcreteDark', bevel=0.03)
        k.box((0, 0.9, 0), (1.3, 1.4, 0.74), 'PaintGreen', bevel=0.04)
        for i in range(8):
            for s in (-1, 1): k.box((-0.56 + i * 0.16, 0.86, s * 0.45), (0.05, 1.16, 0.2), 'PaintGreen')
        k.box((0, 1.64, 0), (1.42, 0.09, 0.86), 'OliveDark', bevel=0.015)
        for i in range(3):
            u = -0.42 + i * 0.42
            torno_y(k, [(0.09, 1.68), (0.05, 1.74), (0.09, 1.79), (0.05, 1.85), (0.08, 1.9), (0.045, 1.96), (0.07, 2.01), (0.03, 2.08)], 'TimberRed', 10, u, 0)
            k.tube((u, 2.08, 0), (u, 2.18, 0), 0.02, None, 6, 'Brass')
        k.box((0.4, 1.0, 0.565), (0.3, 0.3, 0.015), 'Hazard')
        with k.frame(0.4, 1.0, 0.578): k.face([(-0.02, 0.11, 0), (0.05, 0.11, 0), (0.02, 0.02, 0), (0.06, 0.02, 0), (-0.03, -0.12, 0), (-0.005, -0.01, 0), (-0.05, -0.01, 0)][::-1], 'Black')
        solido_caixa(k, -0.95, 0.95, 0, 0.2, -0.65, 0.65)
        solido_caixa(k, -0.72, 0.72, 0.2, 2.1, -0.56, 0.56)


def compressor(k, x, y, z, yaw=0, cor='HullRed'):
    with k.frame(x, y, z, yaw):
        for s in (-0.7, 0.7):
            for d in (-0.26, 0.26): k.box((s, 0.16, d), (0.1, 0.32, 0.08), 'MetalPlateDark')
        k.rings([[(u, 0.66 + math.sin(math.tau * i / 16) * r, math.cos(math.tau * i / 16) * r) for i in range(16)] for u, r in ((-1.16, 0.12), (-1.08, 0.3), (-0.95, 0.38), (0.95, 0.38), (1.08, 0.3), (1.16, 0.12))], cor, (True, True), True)
        for u in (-0.6, 0.6): k.tube((u - 0.03, 0.66, 0), (u + 0.03, 0.66, 0), 0.395, None, 16, 'MetalPlateDark')
        k.box((0, 1.08, 0), (1.5, 0.08, 0.5), 'MetalPlateDark')
        k.box((-0.42, 1.34, 0), (0.44, 0.44, 0.4), 'SteelGrayDark', bevel=0.04)
        for i in range(4): k.box((-0.42, 1.6 + i * 0.05, 0), (0.34, 0.02, 0.34), 'MetalLight')
        k.tube((0.2, 1.32, 0), (0.72, 1.32, 0), 0.2, None, 12, 'ClothBlue')
        k.tube((0.02, 1.32, 0.0), (0.1, 1.32, 0.0), 0.3, None, 16, 'MetalDark')
        k.path([(-0.42, 1.78, 0.1), (-0.42, 1.9, 0.2), (-0.1, 1.86, 0.32), (0.1, 1.3, 0.34), (0.1, 1.02, 0.2)], 0.022, 6, 'Brass')
        solido_caixa(k, -1.12, 1.12, 0, 1.6, -0.38, 0.38)


def estante_caixas(k, x, y, z, yaw=0, w=2.4, h=3.0, niveis=6, d=0.9, seed=1, falta=0.12, dupla=True):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w / 2 - 0.03), h / 2, sz * (d / 2 - 0.03)), (0.06, h, 0.06), 'MetalPlateDark')
            for i in range(3):
                a, b = 0.2 + i * h / 3.2, 0.2 + (i + 1) * h / 3.2 - 0.1
                k.tube((sx * (w / 2 - 0.03), a if i % 2 else b, -d / 2 + 0.05), (sx * (w / 2 - 0.03), b if i % 2 else a, d / 2 - 0.05), 0.012, None, 4, 'MetalPlateDark')
        for n in range(niveis):
            yy = 0.12 + n * (h - 0.35) / (niveis - 1)
            k.box((0, yy - 0.02, 0), (w - 0.13, 0.04, d - 0.02), 'MetalPlate')
            m = 3
            for i in range(m):
                if rng.random() < falta: continue
                u = -w / 2 + 0.07 + (i + 0.5) * (w - 0.14) / m
                puxa = rng.choice((0, 0, 0, 0.05, 0.12))
                for s in ((-1, 1) if dupla else (1,)):
                    prof = d / 2 - 0.04 if dupla else d - 0.08
                    cz = s * (d / 4 + 0.005 + (puxa if s > 0 else 0)) if dupla else puxa
                    cor = rng.choice(('PlankLight', 'PlankLight', 'WoodLight', 'PlankDark'))
                    k.box((u, yy + 0.09, cz), ((w - 0.14) / m - 0.05, 0.18, prof), cor)
                    f = cz + s * (prof / 2 + 0.004)
                    for a, b, c, e, cor2 in ((0.1, 0.05, 0.13, 0.004, 'Paper'), (0.05, 0.094, 0.106, 0.01, 'ClothRed' if rng.random() < 0.3 else 'ClothBlack')): k.face([(u - a, yy + b, f + s * e), (u + a, yy + b, f + s * e), (u + a, yy + c, f + s * e), (u - a, yy + c, f + s * e)][::s], cor2)
        solido_caixa(k, -w / 2, w / 2, 0, h, -d / 2, d / 2)


def testemunho(k, a, b, r, seed=1, cores=('Sandstone', 'Clay', 'Basalt', 'BasaltLight', 'Mud', 'Gravel', 'RockMid')):
    rng = random.Random(seed)
    a, b = Vector(a), Vector(b)
    t = 0.0
    while t < 0.999:
        q = min(1.0, t + rng.uniform(0.08, 0.24))
        if q > 0.94: q = 1.0
        k.tube(a + (b - a) * (t + 0.002), a + (b - a) * (q - 0.004), r, None, 7, rng.choice(cores), (t == 0.0, q >= 0.999))
        t = q


def corte_geologico(k, x, y, z, yaw=0, w=4.6, h=2.3):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.025), (w, h, 0.05), 'WoodDark', bevel=0.012)
        W, H = w - 0.16, h - 0.16
        ponto = lambda u, v, t: (-(u - 0.5) * W, (v - 0.5) * H, 0.05 + t)
        k.face([ponto(0, 0, 0.007), ponto(0, 1, 0.007), ponto(1, 1, 0.007), ponto(1, 0, 0.007)], 'Paper')
        n, mar = 26, 0.7
        terra_ = lambda u: 0.44 + 0.46 * max(0.0, 1 - abs(u - 0.5) / 0.44) ** 0.8 + 0.012 * math.sin(u * 31)
        rasgo = lambda i: 0.2 + 0.035 * math.sin(i * 2.4) + 0.03 * math.sin(i * 5.1 + 1)
        def faixa(baixo, cima, cor, t):
            for i in range(n):
                a, b, c, d = baixo(i), baixo(i + 1), cima(i + 1), cima(i)
                if d - a < 0.003 and c - b < 0.003: continue
                pts = [ponto(i / n, a, t), ponto(i / n, d, t), ponto((i + 1) / n, c, t), ponto((i + 1) / n, b, t)]
                if d - a < 0.003: pts = [pts[0], pts[2], pts[3]]
                elif c - b < 0.003: pts = pts[:3]
                k.face(pts, cor)
        solo = lambda i: terra_(i / n)
        faixa(lambda i: max(mar, solo(i)), lambda i: 0.985, 'PlasterSky', 0.013)
        faixa(solo, lambda i: max(mar, solo(i)), 'WaterDeep', 0.013)
        niveis = ((0.0, 0.26, 'BasaltDark'), (0.26, 0.5, 'Basalt'), (0.5, 0.72, 'Clay'), (0.72, 0.93, 'Sandstone'), (0.93, 1.0, 'GrassDark'))
        for a, b, cor in niveis: faixa(lambda i, q=a: rasgo(i) + (solo(i) - rasgo(i)) * q, lambda i, q=b: rasgo(i) + (solo(i) - rasgo(i)) * q, cor, 0.013)
        k.box((0, (0.93 + 0.13) / 2 * H - H / 2, 0.069), (0.014, (0.93 - 0.13) * H, 0.006), 'ClothRed')
        volta = [ponto(0.5, 0.1, 0.0)[0:2]]
        k.path([(volta[0][0] + math.cos(math.tau * i / 20) * 0.17, volta[0][1] + math.sin(math.tau * i / 20) * 0.09, 0.066) for i in range(21)], 0.007, 5, 'ClothRed')
        for i in range(4): k.box((-(0.87 - 0.5) * W + 0.02 * i, 0.4 * H - i * 0.09, 0.07), (0.34 - 0.06 * i, 0.02, 0.006), 'ClothBlack')


def mesa_mapa(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.39, 0), (2.5, 0.78, 1.5), 'WoodDark', bevel=0.02)
        for s in (-1, 1):
            for i in range(4): k.box((-0.9 + i * 0.6, 0.42, s * 0.758), (0.54, 0.6, 0.02), 'WoodLight', bevel=0.006)
        k.box((0, 0.8, 0), (2.7, 0.06, 1.7), 'WoodLight', bevel=0.014)
        for a, b, c, d in ((-1.33, 1.33, 0.79, 0.85), (-1.33, 1.33, -0.85, -0.79)): bloco(k, (a, 0.82, c), (b, 0.93, d), 'WoodDark', solido=False)
        for a, b in ((-1.35, -1.29), (1.29, 1.35)): bloco(k, (a, 0.82, -0.8), (b, 0.93, 0.8), 'WoodDark', solido=False)
        k.box((0, 0.838, 0), (2.56, 0.016, 1.56), 'WaterDeep')
        rng = random.Random(4)
        raio = [0.62 + 0.13 * math.sin(i * 1.3) + rng.uniform(-0.05, 0.05) for i in range(16)]
        anel_ = lambda q, h: [(math.sin(math.tau * i / 16) * raio[i] * q * 1.35, h, math.cos(math.tau * i / 16) * raio[i] * q * 0.85) for i in range(16)]
        k.rings([anel_(1.12, 0.842), anel_(1.0, 0.862), anel_(0.8, 0.885), anel_(0.52, 0.94), anel_(0.3, 1.03), anel_(0.1, 1.11)], lambda i, s: ('WaterShallow', 'Sand', 'GrassMid', 'GrassDark', 'RockMid')[i], (False, True), False)
        k.tube((0.05, 0.95, 0.02), (0.05, 1.3, 0.02), 0.006, None, 5, 'HullRed')
        k.blob((0.05, 1.3, 0.02), 0.018, 'HullRed', 0)
        solido_caixa(k, -1.35, 1.35, 0, 0.92, -0.85, 0.85)


def capacete_mergulho(k, x, y, z, yaw=0, s=1.0):
    with k.frame(x, y, z, yaw, 0, 0, s):
        torno_y(k, [(0.2, 0.0), (0.22, 0.03), (0.2, 0.06), (0.15, 0.08)], 'Brass', 14, tampas=(True, False))
        k.blob((0, 0.24, 0), 0.19, 'Brass', 1, smooth=True)
        for a, r in ((0, 0.085), (90, 0.065), (-90, 0.065)):
            with k.frame(0, 0.25, 0, a):
                k.tube((0, 0, 0.16), (0, 0, 0.205), r, None, 12, 'BrassDark')
                k.tube((0, 0, 0.2), (0, 0, 0.213), r * 0.78, None, 12, 'IceDark')
                for i in range(3): k.box((-r * 0.5 + i * r * 0.5, 0, 0.218), (0.008, r * 1.7, 0.008), 'BrassDark')
        k.tube((0, 0.42, -0.02), (0, 0.46, -0.02), 0.04, None, 8, 'BrassDark')


def escafandro(k, x, y, z, yaw=0, cor='ClothKhaki'):
    with k.frame(x, y, z, yaw):
        k.box((0, 1.82, 0.05), (0.5, 0.05, 0.1), 'WoodDark')
        k.path([(0, 1.84, 0.05), (0, 1.94, 0.05), (0, 1.98, -0.02)], 0.012, 5, 'MetalDark')
        k.rings([[(sx * w, h, 0.05 + sz * d) for sx, sz in ((-1, -0.6), (-0.6, -1), (0.6, -1), (1, -0.6), (1, 0.6), (0.6, 1), (-0.6, 1), (-1, 0.6))] for w, d, h in ((0.24, 0.1, 0.72), (0.25, 0.12, 0.95), (0.23, 0.11, 1.2), (0.27, 0.12, 1.5), (0.24, 0.11, 1.72), (0.12, 0.08, 1.79))], cor, (True, True), True)
        for s in (-1, 1):
            k.path([(s * 0.2, 1.7, 0.05), (s * 0.31, 1.52, 0.06), (s * 0.34, 1.15, 0.08), (s * 0.33, 0.95, 0.1)], [0.09, 0.09, 0.08, 0.06], 8, cor)
            k.blob((s * 0.33, 0.88, 0.1), (0.06, 0.08, 0.05), 'Rubber', 1, smooth=True)
            k.path([(s * 0.12, 0.8, 0.05), (s * 0.13, 0.45, 0.06), (s * 0.13, 0.16, 0.06)], [0.12, 0.11, 0.09], 8, cor)
            k.box((s * 0.13, 0.08, 0.1), (0.16, 0.14, 0.32), 'LeadGray', bevel=0.03)
        k.box((0, 1.28, 0.18), (0.3, 0.2, 0.06), 'LeadGray', bevel=0.02)


def bacia(k, a, x, y, z, yaw=0, w=4.0, d=3.0, h=0.5):
    with k.frame(x, y, z, yaw):
        for lo, hi in (((-w / 2, 0, -d / 2), (w / 2, h, -d / 2 + 0.35)), ((-w / 2, 0, d / 2 - 0.35), (w / 2, h, d / 2)), ((-w / 2, 0, -d / 2 + 0.35), (-w / 2 + 0.35, h, d / 2 - 0.35)), ((w / 2 - 0.35, 0, -d / 2 + 0.35), (w / 2, h, d / 2 - 0.35))): bloco(k, lo, hi, 'StoneBlockDark', topo='Hazard')
        k.face([(-w / 2 + 0.34, 0.02, -d / 2 + 0.34), (-w / 2 + 0.34, 0.02, d / 2 - 0.34), (w / 2 - 0.34, 0.02, d / 2 - 0.34), (w / 2 - 0.34, 0.02, -d / 2 + 0.34)], 'Black')
        a.push(k.m)
        a.face([(-w / 2 + 0.35, h - 0.1, -d / 2 + 0.35), (-w / 2 + 0.35, h - 0.1, d / 2 - 0.35), (w / 2 - 0.35, h - 0.1, d / 2 - 0.35), (w / 2 - 0.35, h - 0.1, -d / 2 + 0.35)], 'Black')
        a.stack.pop()
        solido_caixa(k, -w / 2, w / 2, 0, h - 0.16, -d / 2, d / 2)


def sonda_camera(k, g, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.05, 0), (0.9, 0.1, 0.6), 'MetalPlateDark', bevel=0.02)
        for s in (-0.3, 0.3): k.hull([(s + q * 0.03, h, d) for q in (-1, 1) for h, d in ((0.1, -0.2), (0.1, 0.2), (0.62, 0.05), (0.62, -0.05))], 'Hazard')
        k.tube((-0.62, 0.72, 0), (0.5, 0.72, 0), 0.13, None, 14, 'LabWhite')
        k.tube((0.5, 0.72, 0), (0.62, 0.72, 0), 0.15, None, 14, 'MetalDark')
        k.tube((0.62, 0.72, 0), (0.64, 0.72, 0), 0.09, None, 12, 'IceDark')
        for i in range(5):
            a, b = giro(i, 5, 0.12)
            k.tube((0.61, 0.72 + a, b), (0.632, 0.72 + a, b), 0.02, None, 6, 'EyeWhite')
        k.tube((-0.62, 0.72, 0), (-0.78, 0.72, 0), 0.08, 0.04, 10, 'MetalDark')
        k.path([(-0.78, 0.72, 0), (-0.98, 0.7, 0.05), (-1.06, 0.4, 0.2), (-1.0, 0.03, 0.4), (-0.6, 0.025, 0.62), (0.1, 0.025, 0.7)], 0.022, 6, 'Rubber')
        solido_caixa(k, -0.8, 0.66, 0, 0.88, -0.3, 0.3)


def carretel(k, x, y, z, yaw=0, r=0.75, w=1.1, cabo='Rubber'):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.07, 0), (w + 0.7, 0.14, 1.3), 'MetalPlateDark', bevel=0.02)
        for s in (-1, 1):
            k.hull([(s * (w / 2 + 0.16) + q * 0.04, h, d) for q in (-1, 1) for h, d in ((0.14, -0.5), (0.14, 0.5), (r + 0.3, 0.1), (r + 0.3, -0.1))], 'MetalPlate')
            k.tube((s * w / 2, r + 0.2, 0), (s * (w / 2 + 0.05), r + 0.2, 0), r, None, 20, 'HullRed')
        k.tube((-w / 2 - 0.3, r + 0.2, 0), (w / 2 + 0.3, r + 0.2, 0), 0.05, None, 8, 'MetalLight')
        n = round(w / 0.07)
        for i in range(n): k.tube((-w / 2 + i * w / n, r + 0.2, 0), (-w / 2 + (i + 0.94) * w / n, r + 0.2, 0), r * 0.72, None, 16, cabo)
        solido_caixa(k, -w / 2 - 0.35, w / 2 + 0.35, 0, r * 2 + 0.2, -r, r)


def monitor_nuvem(k, g, x, y, z, yaw=0, w=0.62, h=0.48, aceso=True, suporte=False):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, -0.16), (w, h, 0.36), 'MetalPlateDark', bevel=0.03)
        k.box((0, 0, 0.024), (w - 0.05, h - 0.05, 0.012), 'Black', bevel=0.004)
        if aceso:
            g.push(k.m)
            a, b = w / 2 - 0.05, h / 2 - 0.05
            g.face([(-a, -b, 0.038), (a, -b, 0.038), (a, b, 0.038), (-a, b, 0.038)], 'WaterShallow')
            for cx, cy, r in ((-0.1, 0.02, 0.09), (0.02, 0.05, 0.1), (0.12, 0.01, 0.07), (-0.02, -0.1, 0.06), (0.09, -0.11, 0.05)):
                g.face([(cx * w / 0.62 + math.cos(math.tau * i / 10) * r, cy + math.sin(math.tau * i / 10) * r * 0.6, 0.046 + 0.004 * (round(cx * 100) % 5)) for i in range(10)], 'EyeWhite')
            g.stack.pop()


def pegadas(k, pontos, y, cor='BasaltDark', passo=0.62):
    pts = [Vector((p[0], 0, p[1])) for p in pontos]
    lado = 1
    for a, b in zip(pts, pts[1:]):
        d = b - a
        n = max(1, round(d.length / passo))
        yaw = math.degrees(math.atan2(d.x, d.z))
        for i in range(n):
            p = a + d * i / n
            with k.frame(p.x, y, p.z, yaw + lado * 5):
                k.face([(lado * 0.09 + u, 0.008, v) for u, v in ((-0.035, -0.02), (-0.045, 0.05), (-0.035, 0.12), (0.0, 0.145), (0.035, 0.12), (0.045, 0.05), (0.03, -0.02))], cor)
                k.face([(lado * 0.09 + u, 0.008, v) for u, v in ((-0.03, -0.12), (-0.034, -0.06), (0.034, -0.06), (0.03, -0.12), (0.0, -0.14))], cor)
            lado = -lado


def poca(o_nome, x, z, r, y, seed=1):
    a = Kit('agua;%s.poca_%d' % (o_nome, round(abs(x * 37 + z * 91)) % 9973))
    n = 22
    raio = lambda t: r * (1 + 0.17 * math.sin(2 * t + seed) + 0.1 * math.sin(3 * t + seed * 2.3) + 0.05 * math.sin(5 * t + seed))
    a.face([(x + math.sin(math.tau * i / n) * raio(math.tau * i / n), y + 0.024, z + math.cos(math.tau * i / n) * raio(math.tau * i / n)) for i in range(n)], 'Black')
    a.bake()


def linha_guia(k, pontos, y, cor, w=0.1):
    pts = [Vector((p[0], y + 0.007, p[1])) for p in pontos]
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        d = (b - a).normalized()
        s = Vector((d.z, 0, -d.x)) * w / 2
        a2 = a - d * (w / 2 if i else 0)
        b2 = b - d * (w / 2 if i < len(pts) - 2 else 0) if i < len(pts) - 2 else b
        k.face([a2 - s, a2 + s, b2 + s, b2 - s][::-1], cor)


def eletrocalha(k, a, b, teto, w=0.4, cabos=5, seed=1):
    rng = random.Random(seed)
    a, b = Vector(a), Vector(b)
    d = b - a
    yaw = math.degrees(math.atan2(d.x, d.z))
    m = (a + b) / 2
    with k.frame(m.x, m.y, m.z, yaw):
        L = d.length
        for s in (-1, 1): k.box((s * w / 2, 0.03, 0), (0.02, 0.09, L), 'MetalPlate')
        for i in range(round(L / 0.5)): k.box((0, 0.0, -L / 2 + (i + 0.5) * L / round(L / 0.5)), (w - 0.02, 0.016, 0.04), 'MetalPlate')
        for i in range(cabos):
            u = -w / 2 + 0.05 + i * (w - 0.1) / max(1, cabos - 1)
            k.tube((u, 0.03, -L / 2 + 0.01), (u, 0.03, L / 2 - 0.01), rng.uniform(0.014, 0.024), None, 5, rng.choice(('Rubber', 'Rubber', 'ClothRed', 'ClothNavy', 'ClothOlive')))
        n = max(1, round(L / 2.4))
        for i in range(n):
            for s in (-1, 1): k.box((s * (w / 2 + 0.018), (teto - m.y) / 2, -L / 2 + (i + 0.5) * L / n), (0.018, teto - m.y, 0.018), 'MetalDark')


def mesa_longa(k, x, y, z, yaw=0, w=6.4, d=1.1, pano='EyeWhite'):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.74, 0), (w, 0.05, d), 'WoodDark', bevel=0.012)
        for sx in (-1, 0, 1):
            for s in (-1, 1): k.box((sx * (w / 2 - 0.25), 0.36, s * (d / 2 - 0.16)), (0.09, 0.71, 0.09), 'WoodDark', bevel=0.012)
        n = 24
        borda = lambda i, s: (-w / 2 - 0.02 + (w + 0.04) * i / n, 0.5 + 0.03 * math.sin(i * 1.9 + s), s * (d / 2 + 0.03 + 0.02 * math.sin(i * 2.6)))
        k.box((0, 0.7695, 0), (w + 0.03, 0.009, d + 0.03), pano)
        for s in (-1, 1):
            for i in range(n):
                p, q = borda(i, s), borda(i + 1, s)
                a, b = (p[0], 0.773, s * (d / 2 + 0.014)), (q[0], 0.773, s * (d / 2 + 0.014))
                f = k.face([a, p, q, b], pano)
                f.normal_update()
                if (k.m.inverted().to_3x3() @ f.normal).z * s < 0: f.normal_flip()
        for s in (-1, 1):
            m = 5
            for i in range(m):
                z0, z1 = -d / 2 + d * i / m, -d / 2 + d * (i + 1) / m
                f = lambda zz, j: (s * (w / 2 + 0.03 + 0.02 * math.sin(j * 2.1)), 0.52 + 0.03 * math.cos(j * 1.7), zz)
                a, b = (s * (w / 2 + 0.014), 0.773, z0), (s * (w / 2 + 0.014), 0.773, z1)
                q = k.face([b, f(z1, i + 1), f(z0, i), a], pano)
                q.normal_update()
                if (k.m.inverted().to_3x3() @ q.normal).x * s < 0: q.normal_flip()
        solido_caixa(k, -w / 2, w / 2, 0, 0.78, -d / 2, d / 2)


def vela(k, g, x, y, z, h=0.2):
    k.tube((x, y, z), (x, y + 0.015, z), 0.05, None, 10, 'Brass')
    k.tube((x, y + 0.015, z), (x, y + h, z), 0.018, 0.015, 8, 'EyeWhite')
    g.push(k.m)
    g.blob((x, y + h + 0.03, z), (0.012, 0.032, 0.012), 'Fire', 0)
    g.stack.pop()


def sofa_velho(k, x, y, z, yaw=0, w=2.0, cor='ClothGreen', cor2='PaintGreen'):
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w / 2 - 0.12), 0.05, sz * 0.32), (0.07, 0.1, 0.07), 'WoodDark')
        k.box((0, 0.23, 0), (w, 0.26, 0.86), cor2, bevel=0.03)
        n = max(1, round((w - 0.4) / 0.8))
        for i in range(n):
            u = -(w - 0.44) / 2 + (i + 0.5) * (w - 0.44) / n
            k.box((u, 0.43, 0.06), ((w - 0.44) / n - 0.015, 0.15, 0.7), cor, bevel=0.045)
            k.box((u, 0.7, -0.27), ((w - 0.44) / n - 0.015, 0.44, 0.17), cor, (0, -9, 0), 0.05)
        k.box((0, 0.6, -0.37), (w - 0.02, 0.56, 0.12), cor2, (0, -6, 0), 0.03)
        for s in (-1, 1): k.box((s * (w / 2 - 0.1), 0.48, 0.02), (0.2, 0.3, 0.86), cor2, bevel=0.05)
        k.solid(k.m, [(sx * w / 2, h, d) for sx in (-1, 1) for h, d in ((0, 0.44), (0, -0.44), (0.62, 0.42), (0.92, -0.44))])


def sinuca(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * 0.92, 0.32, sz * 0.46), (0.15, 0.64, 0.15), 'WoodDark', bevel=0.03)
        k.box((0, 0.7, 0), (2.2, 0.16, 1.24), 'WoodDark', bevel=0.02)
        k.box((0, 0.79, 0), (2.02, 0.02, 1.06), 'ClothGreen')
        for s in (-1, 1):
            k.box((0, 0.82, s * 0.575), (2.24, 0.09, 0.09), 'WoodLight', bevel=0.012)
            k.box((s * 1.075, 0.82, 0), (0.09, 0.09, 1.06), 'WoodLight', bevel=0.012)
        rng = random.Random(3)
        for i, c in enumerate(('ClothRed', 'ClothYellow', 'EyeWhite', 'ClothBlue', 'Black', 'ClothOrange')): k.blob((rng.uniform(-0.85, 0.85), 0.828, rng.uniform(-0.42, 0.42)), 0.028, c, 1, smooth=True)
        k.tube((-0.5, 0.815, -0.35), (0.75, 0.88, 0.3), 0.008, 0.014, 6, 'WoodLight')
        solido_caixa(k, -1.12, 1.12, 0, 0.86, -0.62, 0.62)


def cofre_parede(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.5, 0.32), (0.8, 1.0, 0.64), 'MetalPlateDark', bevel=0.03)
        k.box((0, 0.5, 0.65), (0.62, 0.8, 0.03), 'SteelGrayDark', bevel=0.01)
        k.tube((0.1, 0.58, 0.66), (0.1, 0.58, 0.7), 0.09, None, 16, 'MetalLight')
        k.box((-0.14, 0.5, 0.69), (0.03, 0.2, 0.04), 'Brass', bevel=0.008)
        solido_caixa(k, -0.4, 0.4, 0, 1.0, 0, 0.66)


def estante_livros(k, x, y, z, yaw=0, w=1.6, h=2.1, seed=1, cor='WoodDark'):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for lo, hi in (((-w / 2, 0, 0), (-w / 2 + 0.04, h, 0.34)), ((w / 2 - 0.04, 0, 0), (w / 2, h, 0.34)), ((-w / 2 + 0.04, 0, 0), (w / 2 - 0.04, h, 0.025)), ((-w / 2 + 0.04, h - 0.04, 0.025), (w / 2 - 0.04, h, 0.34))): bloco(k, lo, hi, cor, solido=False)
        n = 5
        for i in range(n):
            yy = 0.08 + i * (h - 0.14) / n
            bloco(k, (-w / 2 + 0.04, yy - 0.03, 0.025), (w / 2 - 0.04, yy, 0.33), cor, solido=False)
            u = -w / 2 + 0.06
            while u < w / 2 - 0.12:
                g_ = rng.uniform(0.045, 0.1)
                if rng.random() < 0.12:
                    u += rng.uniform(0.08, 0.25)
                    continue
                al = rng.uniform(0.2, 0.31)
                cor2, p0, p1, q0, q1 = rng.choice(('ClothRed', 'ClothNavy', 'PaintGreen', 'ClothBrown', 'ClothKhaki', 'ClothBlack')), u + 0.002, u + g_ - 0.002, yy + 0.001, yy + 0.001 + al
                for q in ([(p0, q0, 0.26), (p1, q0, 0.26), (p1, q1, 0.26), (p0, q1, 0.26)], [(p0, q1, 0.26), (p1, q1, 0.26), (p1, q1, 0.06), (p0, q1, 0.06)], [(p1, q0, 0.26), (p1, q0, 0.06), (p1, q1, 0.06), (p1, q1, 0.26)], [(p0, q0, 0.06), (p0, q0, 0.26), (p0, q1, 0.26), (p0, q1, 0.06)]): k.face(q, cor2)
                u += g_
        solido_caixa(k, -w / 2, w / 2, 0, h, 0, 0.34)


def radio_mesa(k, g, x, y, z, yaw=0, ligado=True):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.2, 0), (0.9, 0.4, 0.4), 'OliveDark', bevel=0.02)
        k.box((0, 0.2, 0.203), (0.84, 0.34, 0.012), 'ClothOlive', bevel=0.004)
        for i in range(4):
            k.tube((-0.32 + i * 0.13, 0.1, 0.208), (-0.32 + i * 0.13, 0.1, 0.24), 0.035, None, 10, 'Black')
            k.box((-0.32 + i * 0.13, 0.12, 0.243), (0.006, 0.026, 0.004), 'EyeWhite')
        k.tube((0.29, 0.13, 0.208), (0.29, 0.13, 0.245), 0.065, None, 14, 'Black')
        alvo = g if ligado else k
        alvo.push(k.m)
        alvo.box((-0.12, 0.27, 0.212), (0.5, 0.09, 0.008), 'Fire' if ligado else 'KhakiLight')
        alvo.stack.pop()
        k.box((-0.05, 0.27, 0.219), (0.006, 0.09, 0.004), 'ClothRed')
        k.path([(0.42, 0.06, 0.2), (0.5, 0.02, 0.32), (0.4, 0.015, 0.42), (0.22, 0.02, 0.4)], 0.008, 4, 'Rubber')
        k.box((0.16, 0.03, 0.4), (0.1, 0.05, 0.07), 'Black', (20, 0, 0), 0.01)
