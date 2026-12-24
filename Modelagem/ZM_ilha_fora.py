from ZM_ilha_terreo import *

forradas = ('seguranca', 'administracao', 'treinamento', 'banheiro', 'corr_n', 'refeitorio', 'cozinha', 'vestiario', 'chuveiros', 'enfermaria', 'cirurgia', 'farmacia', 'lavanderia', 'necroterio', 'corr_1', 'convivio', 'dorm_a', 'dorm_b', 'gerencia', 'banheiro_1', 'radio', 'controle', 'laboratorio', 'limpo_a', 'limpo_b', 'limpo_c')
vigadas = ('eclusa', 'ferramentaria', 'almoxarifado', 'corr_l', 'corr_s', 'ambulancia', 'mapas', 'arquivo', 'eletrica', 'compressores', 'valvulas', 'mergulho', 'camera', 'antecamara', 'passarela_s', 'corr1_s', 'corr1_n', 'noite')


def tetos(o, de):
    for nome in forradas:
        k = de(nome).k
        a, b, c, d, e, f = o.salas[nome]['caixa']
        nx, nz = max(1, round((b - a) / 1.25)), max(1, round((f - e) / 1.25))
        for i in range(1, nx): k.box((a + (b - a) * i / nx, d - 0.007, (e + f) / 2), (0.035, 0.022, f - e - 0.024), 'SteelGrayLight')
        for i in range(1, nz): k.box(((a + b) / 2, d - 0.007, e + (f - e) * i / nz), (b - a - 0.024, 0.022, 0.035), 'SteelGrayLight')
    for nome in vigadas:
        k = de(nome).k
        a, b, c, d, e, f = o.salas[nome]['caixa']
        ex = b - a > f - e
        L = max(b - a, f - e)
        n = max(1, round(L / 3.4))
        luzes = [p for p in lustres if p[0] == nome]
        for i in range(n):
            t = (a if ex else e) + (i + 0.5) * L / n
            if any(abs((p[1] if ex else p[2]) - t) < 0.85 for p in luzes): t += 1.4
            if ex: k.box((t, d - 0.1, (e + f) / 2), (0.24, 0.24, f - e), 'ConcreteDark')
            else: k.box(((a + b) / 2, d - 0.1, t), (b - a, 0.24, 0.24), 'ConcreteDark')


lustres = []


def placa_fina(k, ang, r):
    a = math.radians(ang)
    with k.frame(math.sin(a) * (r + 0.05), s3 + 0.66, math.cos(a) * (r + 0.05), ang):
        k.box((0, 0, 0), (0.56, 0.2, 0.014), 'Brass', bevel=0.004)
        letras_parede(k, '412 M', 0, 0, 0.0, 0, 0.1, 'Black', None, 0.016)


def canelado(o, k, x0, x1, z, sentido, y0, y1, cor, eixo='x', passo=1.15, esp=0.05):
    furos = [(p['x' if eixo == 'x' else 'z'], p['larg'] / 2 + 0.12, p['y'] - 0.14, p['y'] + p['alt'] + 0.14) for p in o.portas + o.janelas if p['eixo'] == eixo and abs(p['z' if eixo == 'x' else 'x'] - z) < 0.6]
    n = round((x1 - x0) / passo)
    for i in range(n):
        u = x0 + (i + 0.5) * (x1 - x0) / n
        y = y0
        partes = []
        for c, w, lo, hi in sorted(furos, key=lambda q: q[2]):
            if abs(u - c) > w + 0.1: continue
            if lo > y + 0.1: partes.append((y, lo))
            y = max(y, hi)
        if y1 > y + 0.1: partes.append((y, y1))
        for a, b in partes:
            pts = [(u + s * w, h, d) for h in (a, b) for s, w, d in ((-1, 0.13, 0.0), (1, 0.13, 0.0), (-1, 0.07, esp), (1, 0.07, esp))]
            q = [Vector((p[0], p[1], z + sentido * p[2]) if eixo == 'x' else (z + sentido * p[2], p[1], p[0])) for p in pts]
            faces = ((0, 2, 6, 4), (2, 3, 7, 6), (3, 1, 5, 7), (4, 6, 7, 5), (0, 1, 3, 2))
            fora_ = Vector((0, 0, sentido)) if eixo == 'x' else Vector((sentido, 0, 0))
            centro = sum(q, Vector()) / 8 - fora_ * 0.05
            for f in faces:
                g = k.face([q[j] for j in f], cor(q[f[0]].y, q[f[-1]].y) if callable(cor) else cor)
                g.normal_update()
                if g.normal.dot(g.calc_center_median() - centro) < 0: g.normal_flip()


def ar_condicionado(k, x, y, z, yaw=0, w=2.2):
    with k.frame(x, y, z, yaw):
        for s in (-1, 1): k.box((s * (w / 2 - 0.2), 0.08, 0), (0.16, 0.16, 1.3), 'MetalPlateDark')
        k.box((0, 0.78, 0), (w, 1.24, 1.3), 'SteelGrayLight', bevel=0.03)
        for i in range(7): k.box((0, 0.42 + i * 0.12, 0.655), (w - 0.3, 0.05, 0.03), 'MetalPlateDark')
        for s in (-1, 1):
            k.tube((s * w * 0.23, 1.4, 0), (s * w * 0.23, 1.47, 0), 0.44, None, 16, 'MetalPlateDark')
            for i in range(3): k.box((s * w * 0.23, 1.485, 0), (0.8, 0.02, 0.1), 'MetalLight', (60 * i, 0, 0))
        solido_caixa(k, -w / 2, w / 2, 0, 1.45, -0.65, 0.65)


def exaustor(k, x, y, z, r=0.32):
    k.tube((x, y, z), (x, y + 0.34, z), r * 0.8, None, 12, 'MetalPlateDark')
    k.rings([roda_de(q, y + h, 14, x, z) for q, h in ((r * 0.8, 0.34), (r * 1.15, 0.5), (r * 1.2, 0.72), (r * 0.9, 0.9), (r * 0.3, 0.98))], lambda i, s: 'MetalLight' if s % 2 else 'SteelGrayLight', (True, True), False)


def tanque_deitado(k, x, y, z, yaw=0, r=1.3, comp=6.0, cor='EyeWhite', faixa='HullRed'):
    with k.frame(x, y, z, yaw):
        for u in (-comp * 0.3, comp * 0.3): k.hull([(u + s * 0.2, h, d) for s in (-1, 1) for h, d in ((0, -r * 0.9), (0, r * 0.9), (r * 0.75, r * 0.95), (r * 0.75, -r * 0.95))], 'ConcreteDark', solid=True)
        c = r + 0.42
        k.rings([[(u, c + math.sin(math.tau * i / 22) * q, math.cos(math.tau * i / 22) * q) for i in range(22)] for u, q in ((-comp / 2 - 0.32, 0.2), (-comp / 2 - 0.22, r * 0.62), (-comp / 2, r * 0.94), (-comp / 2 + 0.16, r), (-0.5, r), (0.5, r), (comp / 2 - 0.16, r), (comp / 2, r * 0.94), (comp / 2 + 0.22, r * 0.62), (comp / 2 + 0.32, 0.2))], lambda i, s: faixa if i == 4 else cor, (True, True), True)
        for u in (-comp * 0.3, comp * 0.3): k.tube((u - 0.06, c, 0), (u + 0.06, c, 0), r + 0.025, None, 22, 'MetalPlateDark')
        k.tube((0.9, c + r - 0.05, 0), (0.9, c + r + 0.2, 0), 0.26, None, 14, 'MetalPlateDark')
        cano(k, [(comp / 2 - 0.6, 0.85, r * 0.6), (comp / 2 - 0.6, 0.3, r + 0.3), (comp / 2 + 1.2, 0.3, r + 0.3)], 0.07, 'Hazard')
        for s in (-0.2, 0.2): k.tube((s - 0.9, 0.0, r + 0.12), (s - 0.9, c + r + 0.1, r * 0.35), 0.022, None, 6, 'Hazard')
        for i in range(9):
            t = (i + 0.6) / 10
            k.tube((-1.1, (c + r) * t, r + 0.12 + (r * 0.35 - r - 0.12) * t), (-0.7, (c + r) * t, r + 0.12 + (r * 0.35 - r - 0.12) * t), 0.016, None, 5, 'Hazard')
        k.solid(k.m, [(sx * comp / 2, c + math.sin(math.tau * i / 8) * r, math.cos(math.tau * i / 8) * r) for sx in (-1, 1) for i in range(8)])


def faixa_piso(k, x0, x1, z0, z1, y, cor='EyeWhite'): k.box(((x0 + x1) / 2, y + 0.004, (z0 + z1) / 2), (x1 - x0, 0.008, z1 - z0), cor)


def fachada(o):
    k = Kit('malha;marco_fachada')
    v, g = Kit('vidro;marco_fachada'), Kit('brilho;marco_fachada')
    for x0, x1, z, s in ((-14.0, 14.0, 12.4, 1), (-14.0, 14.0, -12.4, -1)): canelado(o, k, x0, x1, z, s, 8.5, 12.3, 'LabTeal')
    for z0, z1, x, s in ((-12.0, 12.0, -14.4, -1), (-12.0, 12.0, 14.4, 1)): canelado(o, k, z0, z1, x, s, 7.7 if s > 0 else 4.8, 12.3, 'LabTeal', 'z')
    canelado(o, k, 22.8, 37.6, 17.7, 1, 1.45, 5.9, 'SteelGrayLight')
    canelado(o, k, 22.8, 37.6, -12.4, -1, 1.45, 5.9, 'SteelGrayLight')
    canelado(o, k, -12.0, 17.3, 38.0, 1, 1.45, 5.9, 'SteelGrayLight', 'z')
    canelado(o, k, -22.0, 22.0, -32.4, -1, 1.45, 5.9, 'SteelGrayLight')
    for x, s in ((-22.4, -1), (22.4, 1)): canelado(o, k, -32.0, -14.8, x, s, 1.45, 5.9, 'SteelGrayLight', 'z')
    for x0, x1, z0, z1, y in ((-38, -14.4, -14.4, 17.7, 4.75), (-26, 22.4, 12.4, 32, 8.45), (14.4, 38, -12.4, 17.7, 7.65), (-22.4, 22.4, -32.4, -12.4, 8.85), (-14.4, 14.4, -12.4, 12.4, 14.05)):
        e = 0.05
        for a, b, c, d in ((x0 - e, x1 + e, z1 - 0.3 - e, z1 + e), (x0 - e, x1 + e, z0 - e, z0 + 0.3 + e), (x0 - e, x0 + 0.3 + e, z0 + 0.3 + e, z1 - 0.3 - e), (x1 - 0.3 - e, x1 + e, z0 + 0.3 + e, z1 - 0.3 - e)): bloco(k, (a, y, c), (b, y + 0.07, d), 'MetalPlateDark', solido=False)
    for x in (-25.6, -5.6, 5.6, 22.0):
        k.tube((x, 0.5, 32.09), (x, 7.7, 32.09), 0.07, None, 8, 'AirlinerTeal')
        for h in (1.6, 4.2, 6.8): k.box((x, h, 32.06), (0.2, 0.05, 0.12), 'MetalPlateDark')
        k.path([(x, 0.52, 32.09), (x, 0.34, 32.12), (x, 0.24, 32.34)], 0.07, 8, 'AirlinerTeal')
    k.box((0, 3.45, 33.35), (6.4, 0.2, 2.7), 'AirlinerTeal', bevel=0.03, solid=True)
    k.box((0, 3.57, 33.35), (6.1, 0.05, 2.4), 'MetalPlateDark')
    for s in (-1, 1):
        k.box((s * 2.85, 1.77, 34.4), (0.22, 3.15, 0.22), 'MetalPlateDark', bevel=0.02, solid=True)
        k.box((s * 2.85, 0.2, 34.4), (0.5, 0.2, 0.5), 'ConcreteDark', bevel=0.03)
        k.tube((s * 2.85, 3.55, 34.2), (s * 2.85, 5.0, 32.02), 0.03, None, 6, 'MetalPlateDark')
        k.box((s * 1.2, 3.32, 33.4), (0.9, 0.06, 0.2), 'MetalPlate')
        g.box((s * 1.2, 3.28, 33.4), (0.8, 0.03, 0.12), 'Flash')
    spot('luz', 0, 2.9, 33.6, 12, (9, 2.2, 1.2), 'Flash')
    letras_parede(k, 'PERFURAÇÃO MARULHO', 0, 7.62 - 0.12, 32.0, 0, 0.62, 'AirlinerTeal', 9.5, 0.08)
    letras_parede(k, 'MARULHO', 0, 12.0, 12.4, 0, 1.15, 'EyeWhite', 9.0, 0.14)
    for x, y, w, lista in ((-11.4, 1.2, 2.0, ((0.3, 3), (0.75, -4), (1.18, 2))), (19.2, 1.2, 3.2, ((0.35, -2), (1.05, 3))), (-20.8, 5.3, 1.8, ((0.5, -5), (1.0, 4)))):
        for h, g_ in lista: k.box((x + 0.08 * g_ / 4, y + h, 32.05), (w + 0.5, 0.2, 0.11), 'PlankDark' if g_ > 0 else 'PlankLight', (0, 0, g_), 0.006)
    with k.frame(13.9, 6.05, 32.0, 0, 0, -3.5):
        borda = [(-2.75, 0.62), (2.75, 0.62), (2.72, -0.1), (2.3, -0.66), (0.9, -0.62), (-0.6, -0.68), (-1.9, -0.61), (-2.72, -0.66)]
        for lado, e in ((1, 0.05), (-1, 0.035)): k.face([(-u, v, e) for u, v in borda][::lado], 'EyeWhite' if lado > 0 else 'PlasterCream')
        for u in (-2.6, 0, 2.6): k.tube((u, 0.56, 0.0), (u, 0.56, 0.075), 0.03, None, 6, 'MetalDark')
        k.path([(-2.72, 0.62, 0.042), (0, 0.6, 0.042), (2.72, 0.62, 0.042)], 0.014, 5, 'Rope')
        letras_parede(k, 'QUARENTENA', 0, -0.02, 0.03, 0, 0.62, 'HullRed', 4.7, 0.03)
    for x, y, z, yaw, w in ((-20, 8.0, 25, 0, 2.2), (9.5, 8.0, 22, 90, 2.0), (-24, 4.3, 0, 90, 2.2), (30, 7.2, 12, 0, 2.6), (-12, 8.4, -21, 0, 2.6), (13, 8.4, -28, 90, 2.4)): ar_condicionado(k, x, y, z, yaw, w)
    for x, y, z in ((-8, 8.0, 20), (15.5, 8.0, 26), (-20, 4.3, 14), (-35, 4.3, -9), (35, 7.2, 8), (2, 8.4, -17)): exaustor(k, x, y, z)
    for x in (22.3, 27.3, 32.3):
        k.tube((x, 7.19, -5.05), (x, 10.2, -5.05), 0.17, None, 12, 'Rust', (False, False))
        k.tube((x, 7.2, -5.05), (x, 7.34, -5.05), 0.34, None, 12, 'MetalPlateDark')
        k.path([(x, 10.2, -5.05), (x, 10.45, -5.05), (x, 10.6, -5.3)], 0.17, 12, 'Rust')
    cano(k, [(16.2, 8.05, -14.0), (16.2, 9.3, -14.0), (6.0, 9.3, -14.0), (6.0, 9.3, -20.0), (6.0, 8.5, -20.0)], 0.22, 'AirlinerTeal', lados=12)
    for x, z in ((-3.0, 24.0), (-3.0, 28.0)):
        k.box((x, 8.16, z), (2.2, 0.32, 2.2), 'MetalPlateDark', bevel=0.02)
        k.box((x, 8.36, z), (2.0, 0.09, 2.0), 'IceDark', bevel=0.03)
    k.tube((20.6, 8.0, 30.2), (20.6, 16.4, 30.2), 0.07, 0.04, 8, 'MetalLight')
    for i in range(4): k.tube((20.6 - 0.9 + 0.15 * i, 11.6 + i * 1.2, 30.2), (20.6 + 0.9 - 0.15 * i, 11.6 + i * 1.2, 30.2), 0.022, None, 6, 'MetalLight')
    for a in range(3):
        u, w = giro(a, 3, 2.6)
        k.tube((20.6, 14.4, 30.2), (max(-25.5, min(21.9, 20.6 + u)), 8.0, max(12.7, min(31.5, 30.2 + w))), 0.012, None, 4, 'MetalDark')
    g.blob((20.6, 16.5, 30.2), 0.1, 'Red', 1)
    for x, y, z, yaw in ((-10, 4.3, 32.0, 0), (12.5, 4.3, 32.0, 0), (38.0, 4.9, 4.6, 90), (12.0, 5.0, -32.4, 180), (-38.0, 3.9, 0.2, 270)):
        with k.frame(x, y, z, yaw):
            k.path([(0, 0, 0), (0, 0.22, 0.2), (0, 0.2, 0.55)], 0.028, 6, 'MetalDark')
            k.tube((0, 0.2, 0.55), (0, 0.06, 0.55), 0.06, 0.17, 12, 'PaintGreen')
            g.push(k.m)
            g.blob((0, 0.05, 0.55), 0.07, 'Flash', 0)
            g.stack.pop()
    spot('luz', -38.8, 3.4, 1.2, 14, (9, 2.0, 1.4), 'Flash')
    spot('luz', 12.0, 4.4, -33.4, 14, (10, 2.0, 1.4), 'Flash')
    k.bake(34)
    g.bake()
    v.bake()


def patio_(o):
    m, g, v, c = Kit('malha;patio_a'), Kit('brilho;patio_a'), Kit('vidro;patio_a'), Kit('cristal;patio_a')
    usar(m, g, v, c)
    y = 0.1
    cx, cz = -34.2, 27.0
    n = 32
    for r0, r1, cor in ((5.0, 5.25, 'EyeWhite'),):
        for i in range(n):
            a, b, c_, d = giro(i, n, r0), giro(i + 1, n, r0), giro(i + 1, n, r1), giro(i, n, r1)
            m.face([(cx + p[0], y + 0.008, cz + p[1]) for p in (a, b, c_, d)][::-1], cor)
    for s in (-1, 1): faixa_piso(m, cx + s * 1.1 - 0.2, cx + s * 1.1 + 0.2, cz - 1.8, cz + 1.8, y)
    faixa_piso(m, cx - 0.9, cx + 0.9, cz - 0.2, cz + 0.2, y)
    helicoptero_caido(cx + 0.6, y, cz + 0.3, 132, 4, cor='ClothOlive', tomba=14, detalhe=0.25)
    torre_luz(-27.6, y, 33.9, 0, 5, giro=150)
    from ZM_ilha_patio import cofre_carga
    cofre_carga(m, 30.6, y, 22.6, 92, 'HullRed')
    for i, (x, z, q, t) in enumerate(((26.4, 25.2, 1.0, 'BROCAS'), (27.5, 25.0, 0.9, ''), (26.9, 25.1, 0.8, ''))): caixote(x, y + (1.03 if i == 2 else 0), z, i * 14 - 6, i + 40, s=q, texto=t)
    tanque_deitado(m, 41.0, y, -7.0, 90, 1.2, 5.6)
    tanque_deitado(m, 41.0, y, 17.4, 90, 1.2, 5.6, 'EyeWhite', 'AirlinerTeal')
    broca(m, 23.9, y, -26.2, 30, 0.9, fina=False)
    maca(-40.2, y, 6.4, 40, 12)
    esqueleto(-40.9, y, 5.0, 210, 121, roupa='jaleco')
    barreira_concreto(-3.9, y, 35.4, 8, 3)
    barreira_concreto(4.1, y, 35.2, -12, 4, quebrada=True)
    cone(-2.2, y, 34.9, 0, 9)
    cone(6.4, y, 34.6, 0, 10, caido=True)
    for x, z, e in ((-25.4, -18.5, 1), (24.4, 19.6, 2)): barril(x - 0.4 * e, y, z, e * 50, e + 20, cor=('Rust', 'ClothBlue', 'HullRed')[e], simbolo='', deitado=e == 1)
    for i, (x, z, t, d) in enumerate(((-6.4, 34.6, 'PERFURAÇÃO MARULHO\nPOÇO 1', 0),)): placa(x, y, z, d, 2, texto=t, cor='AirlinerTeal', montagem='poste', h=0.16)
    rng = random.Random(17)
    for i in range(30):
        a = rng.random() * math.tau
        lado = rng.randrange(4)
        x, z = ((rng.uniform(-41, 41), 35.8), (rng.uniform(-41, 41), -35.8), (-41.8, rng.uniform(-20, 20)), (41.8, rng.uniform(-20, 20)))[lado]
        if abs(x) < 12 and z > 0 or 9 < x < 15 and z < 0 or abs(x) > 41 and (0 < z < 13 or -9.5 < z < 6): continue
        capim(m, x, z, 4, i, y=y - 0.02)
    m.bake(34)
    g.bake()
    v.bake()
    c.bake(34)


def tudo(o, de):
    from ZM_ilha_patio import patio_novo
    tetos(o, de)
    fachada(o)
    patio_(o)
    patio_novo(o)
