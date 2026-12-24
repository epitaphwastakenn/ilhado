from ZM_ilha_mar import *
from ZM_molde import peca
import ZM_molde


def lampiao(k, g, x, y, z, cor='HullRed', luz=(5.5, 1.7)):
    torno_y(k, [(0.085, y), (0.085, y + 0.05), (0.05, y + 0.07)], cor, 10, x, z)
    g.push(k.m)
    torno_y(g, [(0.044, y + 0.07), (0.06, y + 0.13), (0.044, y + 0.21)], 'Fire', 8, x, z)
    g.stack.pop()
    for i in range(4):
        a, b = giro(i, 4, 0.076, 0.5)
        k.tube((x + a, y + 0.05, z + b), (x + a, y + 0.23, z + b), 0.006, None, 4, 'MetalDark', (False, False))
    torno_y(k, [(0.085, y + 0.215), (0.05, y + 0.26), (0.015, y + 0.28)], cor, 10, x, z)
    k.path([(x - 0.07, y + 0.23, z), (x - 0.05, y + 0.35, z), (x + 0.05, y + 0.35, z), (x + 0.07, y + 0.23, z)], 0.006, 4, 'MetalDark')
    if luz:
        q = k.m @ Vector((x, y + 0.45, z))
        spot('luz', q.x, q.y, q.z, 30, (luz[0], luz[1], 2.5), 'Fire')


def bota(k, x, y, z, yaw=0, cor='BasaltDark', lado=1, tomba=0):
    with k.frame(x, y + (0.055 if tomba else 0), z, yaw, 0, tomba):
        k.hull([(sx * w, h, zz) for sx in (-1, 1) for w, h, zz in ((0.045, 0.0, -0.09), (0.05, 0.0, 0.16), (0.045, 0.022, -0.095), (0.052, 0.022, 0.165))], 'Black')
        k.hull([(sx * w, h, zz) for sx in (-1, 1) for w, h, zz in ((0.046, 0.022, -0.088), (0.048, 0.022, 0.15), (0.04, 0.085, 0.12), (0.03, 0.1, 0.06), (0.044, 0.13, -0.06), (0.042, 0.13, 0.03))], cor)
        aro = lambda r, h, dz: [(math.sin(math.tau * i / 8) * r, h, dz + math.cos(math.tau * i / 8) * r * 1.2) for i in range(8)]
        k.rings([aro(0.044, 0.12, -0.022), aro(0.05, 0.27, -0.03), aro(0.054, 0.285, -0.03), aro(0.042, 0.285, -0.03), aro(0.038, 0.2, -0.026)], lambda i, s: cor if i < 2 else 'Black', (False, True), True)


def par_de_botas(k, x, y, z, yaw=0, cor='BasaltDark', seed=1):
    rng = random.Random(seed)
    a = math.radians(yaw)
    for s in (-1, 1): bota(k, x + math.cos(a) * s * 0.075, y, z - math.sin(a) * s * 0.075, yaw + rng.uniform(-7, 7) + s * 3, cor, s)


def frasco(k, x, y, z, cor='PlasterOchre', deitado=None):
    with k.frame(x, y, z, 0 if deitado is None else deitado):
        eixo = (lambda h: (0, h, 0)) if deitado is None else (lambda h: (0, 0.03, h - 0.05))
        k.tube(eixo(0.0), eixo(0.075), 0.03, None, 7, cor)
        k.tube(eixo(0.075), eixo(0.1), 0.022, None, 7, 'EyeWhite')


def trapos(k, x, y, z, r=0.6, seed=1, cores=('ClothNavy', 'JumpOrange', 'ClothOlive', 'ClothKhaki')):
    rng = random.Random(seed)
    for i in range(7):
        a, d = rng.random() * math.tau, r * 0.55 * math.sqrt(rng.random())
        k.blob((x + math.cos(a) * d, y + 0.07 + 0.045 * i, z + math.sin(a) * d), (rng.uniform(0.24, 0.36), rng.uniform(0.07, 0.11), rng.uniform(0.2, 0.3)), cores[i % len(cores)], 1, 0.22, seed * 11 + i, True, False, 0.9)


def descalco(k, pontos, y, cor='BasaltDark', passo=0.6):
    pts = [Vector((p[0], 0, p[1])) for p in pontos]
    lado = 1
    for a, b in zip(pts, pts[1:]):
        d = b - a
        n = max(1, round(d.length / passo))
        yaw = math.degrees(math.atan2(d.x, d.z))
        for i in range(n):
            p = a + d * i / n
            with k.frame(p.x, y, p.z, yaw + lado * 6):
                sola = [(-0.02, -0.12), (0.02, -0.12), (0.032, -0.09), (0.028, -0.03), (0.04, 0.04), (0.045, 0.08), (0.02, 0.1), (-0.03, 0.098), (-0.042, 0.06), (-0.02, 0.0), (-0.03, -0.08)]
                k.face([(lado * 0.085 + u * lado, 0.009, v) for u, v in sola][::-lado], cor)
                for q in range(4): k.face([(lado * 0.085 + lado * (-0.03 + q * 0.021) + math.cos(math.tau * j / 6) * 0.0095 * lado, 0.009, 0.122 - q * 0.007 + math.sin(math.tau * j / 6) * 0.012) for j in range(6)][::-lado], cor)
            lado = -lado


def mural(k, ox, oz, y0, w, h, yaw, canto_no_fim=False):
    e = 0.006
    onda_ = lambda d: 0.36 + 0.014 * math.sin(d * 2.6) + 0.007 * math.sin(d * 6.1 + 1)
    praia = lambda d: 0.16 + 0.02 * math.sin(d * 1.6 + 2)
    topo = lambda d: 0.9 - 0.05 * math.sin(d * 0.9) - 0.03 * math.sin(d * 3.1 + 1) - 0.5 * max(0.0, (d / w - 0.8) / 0.2) ** 2
    faixas_ = [(lambda d: 0.0, praia, 'Sand'), (praia, onda_, 'WaterDeep'), (onda_, lambda d: 0.5, 'ClothBlue'), (lambda d: 0.5, topo, 'PlasterSky')]
    n = 24
    with k.frame(ox, y0, oz, yaw):
        for baixo, cima, cor in faixas_:
            for i in range(n):
                a, b = w * i / n, w * (i + 1) / n
                da, db = (w - a, w - b) if canto_no_fim else (a, b)
                pts = [(a, baixo(da) * h, e), (b, baixo(db) * h, e), (b, max(cima(db), baixo(db)) * h, e), (a, max(cima(da), baixo(da)) * h, e)]
                pts = [p for q, p in enumerate(pts) if all(math.dist(p, r) > 1e-4 for r in pts[:q])]
                if len(pts) > 2: k.face(pts, cor)


@peca
def placa_ar(p, rng, seta=None, h=0.13, montagem='parede', haste=0.3):
    p.luz = lambda *a, **op: None
    ZM_molde.catalogo['placa'].desenha(p, rng, texto='AR LIMPO', cor='ClothBlue', h=h, seta=seta, simbolo='mascara', luminosa=True, montagem=montagem, haste=haste)


def tracejado(k, pontos, cor='EyeWhite', d=0.013, traco=0.09, vao=0.06, g=0.013):
    pts = []
    for a, b in zip(pontos, pontos[1:]):
        m = max(1, round(math.dist(a, b) / 0.03))
        pts += [(a[0] + (b[0] - a[0]) * i / m, a[1] + (b[1] - a[1]) * i / m) for i in range(m)]
    passo = round((traco + vao) / 0.03)
    for i in range(0, len(pts) - 4, passo):
        a, b = pts[i], pts[min(len(pts) - 1, i + round(traco / 0.03))]
        l = math.dist(a, b)
        if l < 0.02: continue
        nx, ny = -(b[1] - a[1]) / l * g, (b[0] - a[0]) / l * g
        k.face([(a[0] - nx, a[1] - ny, d), (b[0] - nx, b[1] - ny, d), (b[0] + nx, b[1] + ny, d), (a[0] + nx, a[1] + ny, d)][::-1], cor)


def amarelo_(o, de):
    s = Sala(o, de, 'amarelo')
    y, k, g, m = s.y, s.k, s.g, s.m
    cx, cz = -5.6, 25.8
    mural(m, 2.0, 30.5, y + 0.12, 5.6, 2.4, 180)
    mural(m, 2.0, 25.2, y + 0.12, 5.3, 2.4, 270, True)
    m.box((cx, y + 0.005, cz), (7.7, 0.01, 3.7), 'Velvet')
    for s_ in (-1, 1):
        m.box((cx, y + 0.012, cz + s_ * 1.72), (7.4, 0.006, 0.09), 'Brass')
        m.box((cx + s_ * 3.71, y + 0.012, cz), (0.09, 0.006, 3.34), 'Brass')
    with m.frame(2.0, y + 0.12, 30.5, 180):
        casa = (0.9, 0.36)
        for i, (lx, ly) in enumerate(((1.5, 0.75), (2.5, 1.15), (3.6, 0.95))):
            volta = [(casa[0] + lx * (0.5 - 0.5 * math.cos(t)) , casa[1] + ly * math.sin(t) * 0.86 + 0.06 * i) for t in np.linspace(0.02, math.pi * 1.0, 22)]
            tracejado(m, volta, ('EyeWhite', 'PlasterOchre', 'HullRed')[i], 0.0125 + 0.004 * i)
            fim = volta[-1]
            tracejado(m, [fim, ((fim[0] + casa[0]) / 2, 0.2 - 0.03 * i), (casa[0] + 0.05, casa[1] - 0.03)], ('EyeWhite', 'PlasterOchre', 'HullRed')[i], 0.0125 + 0.004 * i)
        m.face([(casa[0] + math.cos(math.tau * i / 14) * 0.075, casa[1] + math.sin(math.tau * i / 14) * 0.075, 0.03) for i in range(14)][::-1], 'HullRed')
    letras_parede(m, '1  2  3', -1.6, y + 2.14, 30.5, 180, 0.2, 'ClothNavy', 1.2, 0.012)
    balcao(m, -6.9, -4.9, 20.82, 21.28, y, 0.86, 'WoodDark', 'WoodLight', frente='z+')
    rng = random.Random(12)
    for i in range(6):
        alto = rng.randrange(6, 14)
        px, pz = -6.66 + i * 0.31, 21.05 + rng.uniform(-0.05, 0.05)
        for q in range(alto): torno_y(m, [(0.055, y + 0.861 + q * 0.0185), (0.115, y + 0.8775 + q * 0.0185)], 'EyeWhite' if (i + q) % 7 else 'PlasterSky', 8, px + rng.uniform(-0.004, 0.004), pz + rng.uniform(-0.004, 0.004))
    cama_ferro(-12.36, y, 21.95, 180, 14, manta='PlasterMint', arrumada=True, cor='MetalLight')
    for i, z in enumerate((25.4, 27.82)):
        m.box((-12.68, y + 0.24, z), (0.42, 0.48, 0.3), 'WoodDark', bevel=0.012)
        solido_caixa(m, -12.89, -12.47, y, y + 0.48, z - 0.15, z + 0.15)
        vela(m, s.mg, -12.72, y + 0.48, z, 0.12)
    for i, z in enumerate((21.95, 24.2, 26.6)):
        par_de_botas(m, -11.55, y, z - 0.25, 270, ('ClothBrown', 'BasaltDark', 'ClothOlive')[i], i + 3)
        letras_parede(m, str(i + 1), -13.0, y + 1.62, z + 0.5, 90, 0.24, 'ClothBrown', 0.3, 0.012)
    spot('luz', -12.0, y + 0.95, 25.2, 20, (4.5, 1.1, 2.0), 'Fire')
    descalco(m, [(-0.2, 27.9), (-1.0, 27.4), (-1.55, 27.1)], y, 'SandWet')
    descalco(m, [(-0.1, 25.9), (-0.8, 25.4), (-1.5, 24.9)], y, 'SandWet')
    for x, z, r in ((0.9, 26.6, 0.24), (-0.4, 29.7, 0.2), (1.5, 25.5, 0.16)): m.rock(x, y + 0.12, z, r, 'BasaltLight', round(z * 7), False)
    for i, (x, z) in enumerate(((-0.2, 29.9), (1.6, 27.0))): concha(m, x, y + 0.172, z, 70 * i, 0.075, ('PlasterPink', 'Bone', 'PlasterPeach')[i])
    lampiao(m, s.mg, -1.35, y + 0.11, 28.75, 'HullRed', None)


def passarela_(o, de):
    s = Sala(o, de, 'passarela_s')
    y, k, m, g = s.y, s.k, s.m, s.mg
    colchao(m, -3.5, y, -13.35, 0, 'ClothNavy', 81)
    caixote(-2.62, y, -14.52, 4, 82, w=0.62, h=0.5, d=0.5)
    lampiao(m, g, -2.72, y + 0.52, -14.55, 'PaintGreen', (6.5, 2.0))
    copo(m, -2.45, y + 0.52, -14.42, 'Hazard')
    cadeira(-1.85, y, -13.2, 62, 83, tipo='ripa', cor='WoodDark')
    for sx in (-0.045, 0.045): m.tube((-1.85 + sx, y + 0.462, -13.28), (-1.85 + sx * 1.5, y + 0.462 + 0.03, -13.08), 0.036, 0.046, 8, 'Black')
    m.box((-1.85, y + 0.5, -13.2), (0.05, 0.03, 0.07), 'MetalDark')
    for i, (x, z, d) in enumerate(((-2.15, -14.68, None), (-2.02, -14.55, None), (-1.75, -14.72, None), (-1.58, -14.5, 50), (-2.05, -14.25, 130))): 
        with m.frame(x, y, z, d or 0):
            if d is None: m.tube((0, 0, 0), (0, 0.11, 0), 0.036, None, 9, ('Rust', 'MetalLight', 'PaintGreen')[i % 3])
            else: m.tube((0, 0.036, -0.055), (0, 0.036, 0.055), 0.036, None, 9, 'MetalLight')
    riscos(m, -4.0, y + 1.72, -13.25, 90, 12, 'ClothBlack', 14)
    letras_parede(m, 'TODA NOITE', -4.0, y + 2.62, -13.6, 90, 0.2, 'ClothBlack', 1.5, 0.012)
    letras_parede(m, '03:12', -4.0, y + 2.25, -13.6, 90, 0.34, 'HullRed', 1.2, 0.012)
    s.par(cabide_parede, 'l', -13.65, 85, n=3, casacos='010', cor='LifeVest')
    par_de_botas(m, 3.72, y, -14.2, 270, 'ClothBrown', 6)


def escada_fundo_(o, de):
    s = Sala(o, de, 'escada_f')
    y, m, g = s.y, s.m, s.mg
    for i in range(9):
        z = 17.55 + i * 0.52
        par_de_botas(m, 14.22, y, z, 90, ('BasaltDark', 'ClothBrown', 'ClothOlive')[i % 3], i + 21)
        if i in (1, 4, 7):
            vela(m, g, 14.12, y, z + 0.26, 0.13)
            vela(m, g, 14.2, y, z + 0.3, 0.07)
    spot('luz', 14.75, y + 0.55, 19.6, 22, (7.0, 2.1, 3.0), 'Fire')
    letras_parede(m, 'QUEM DESCE', 14.0, y + 2.0, 19.6, 90, 0.27, 'EyeWhite', 2.3, 0.012)
    letras_parede(m, 'DESCE DESCALÇO', 14.0, y + 1.6, 19.6, 90, 0.27, 'EyeWhite', 2.3, 0.012)
    descalco(m, [(15.0, 21.9), (15.05, 19.0), (14.9, 17.2), (14.45, 16.3)], y, 'BasaltDark')


def chuveiros_(o, de):
    s = Sala(o, de, 'chuveiros')
    y, k, m = s.y, s.k, s.m
    s.par(esqueleto, 'n', -6.35, 131, pose='encostado', roupa='operario')
    trapos(m, -3.58, y, 16.5, 0.34, 5)
    trapos(m, -7.75, y, 13.0, 0.5, 9, ('ClothKhaki', 'JumpOrange', 'EyeWhite'))
    mancha(m, -6.35, y, 15.5, 0.62, 'BasaltDark', 4)
    mancha(m, -7.62, y, 16.2, 0.3, 'BasaltDark', 7, 0.013)
    for i, (x, z, c) in enumerate(((-5.9, 14.95, 'ClothBlue'), (-7.1, 14.8, 'MetalPlate'))): balde(m, x, y, z, c)
    for i, (x, z, r) in enumerate(((-5.55, 14.6, 30), (-6.7, 14.45, 100), (-4.6, 15.2, 70))):
        with m.frame(x, y, z, r):
            m.box((0, 0.04, 0), (0.07, 0.03, 0.2), 'WoodLight', bevel=0.008)
            m.box((0, 0.013, 0), (0.055, 0.025, 0.17), 'EyeWhite')
    for i, (x, z) in enumerate(((-5.2, 14.75), (-6.95, 15.25), (-5.75, 15.35))): m.box((x, y + 0.02, z), (0.08, 0.04, 0.055), ('PlasterPink', 'PlasterMint', 'PlasterCream')[i], (35 * i, 0, 0), 0.012)
    letras_parede(m, 'NÃO SAI', -4.45, y + 1.72, 12.3, 0, 0.42, 'ClothBlack', 1.9, 0.012)
    letras_parede(m, 'NÃO SAI', -8.3, y + 1.5, 15.2, 90, 0.26, 'ClothBlack', 1.2, 0.012)


def farmacia_(o, de):
    s = Sala(o, de, 'farmacia')
    y, k, m, g = s.y, s.k, s.m, s.mg
    s.par(estante_amostras, 's', -25.35, 17, tipo='potes', cor='LabWhite')
    s.na(placa, 's', -29.0, 2.35, seed=3, texto='FARMÁCIA', cor='PaintGreen', simbolo='cruz', h=0.13)
    with m.frame(-26.5, y, 2.55, 14):
        with m.frame(0, 0.31, 0, 0, 90):
            for sx in (-1, 1): m.box((sx * 0.72, 0.0, 0.14), (0.05, 1.7, 0.28), 'LabWhite')
            for q in range(5): m.box((0, -0.82 + q * 0.41, 0.14), (1.39, 0.03, 0.28), 'LabWhite')
            m.box((0, 0, 0.0), (1.36, 1.6, 0.03), 'LabTeal')
        solido_caixa(m, -0.76, 0.76, 0, 0.32, -0.86, 0.86)
    rng = random.Random(33)
    cores = ('PlasterOchre', 'PaintGreen', 'ClothOrange', 'EyeWhite', 'PlasterOchre')
    feitos = []
    for i in range(60):
        if len(feitos) >= 16: break
        x, z = rng.uniform(-28.0, -24.8), rng.uniform(1.4, 4.4)
        if abs(x + 26.5) < 1.05 and abs(z - 2.55) < 1.12 or any(math.hypot(x - a, z - b) < 0.24 for a, b in feitos) or abs(x + 27) < 0.75 and z > 3.7: continue
        feitos.append((x, z))
        frasco(m, x, y, z, cores[len(feitos) % 5], None if len(feitos) % 4 == 0 else rng.uniform(0, 360))
    for i, x in enumerate((-29.6, -29.35, -28.75)): frasco(m, x, y + 1.0, 3.66 + 0.05 * (i % 2), cores[i])
    lampiao(m, g, -29.1, y + 1.0, 3.7, 'HullRed', (6.5, 1.9))
    letras_parede(m, 'NÃO DURMA', -24.2, y + 1.9, 4.1, 270, 0.3, 'HullRed', 1.4, 0.012)
    s.par(esqueleto, 'o', 2.62, 141, pose='encostado', roupa='jaleco')


def banheiro_alto_(o, de):
    s = Sala(o, de, 'banheiro_1')
    y, m, g = s.y, s.m, s.mg
    colchao(m, 13.42, y, 29.42, 90, 'ClothBrown', 93)
    vela(m, g, 14.62, y, 29.2, 0.12)
    spot('luz', 14.55, y + 0.6, 29.4, 25, (4.5, 1.6, 3.0), 'Fire')
    letras_parede(m, 'NÃO OLHE', 13.7, y + 1.95, 28.9, 0, 0.26, 'ClothBlack', 1.6, 0.012)


def andares_(o, de):
    s = Sala(o, de, 'escada_n')
    k = s.k
    for y, texto in ((s1, 'SUBSOLO 1'), (t0, 'TÉRREO'), (t1, 'ANDAR 1')):
        letras_parede(k, texto, 12.3, y + 2.1, 21.15, 90, 0.26, 'AirlinerTeal', 1.35, 0.012)
    for y, texto in ((s2, 'SUBSOLO 2'), (s3, 'SUBSOLO 3')):
        s = Sala(o, de, 'escada_f')
        letras_parede(s.k, texto, 14.0, y + 2.45, 15.25 if y == s2 else 18.0, 90, 0.24, 'EyeWhite', 0.95 if y == s2 else 1.3, 0.012)


def ar_limpo(o, de):
    def p(nome, lado, u, y, seta=None, h=0.13): Sala(o, de, nome).na(placa_ar, lado, u, y, seed=7, h=h, seta=seta)
    def teto_(nome, x, z, yaw, haste=0.3):
        s = Sala(o, de, nome)
        placa_ar(x, s.teto, z, yaw, 7, montagem='teto', haste=haste)
    p('enfermaria', 's', -20.4, 2.72)
    p('corr_o', 'o', 2.8, 2.72)
    teto_('corr_o', -15.55, 3.6, 0)
    p('corr_n', 's', -13.25, 2.0, 'dir')
    p('corr_n', 's', 2.75, 2.0, 'dir')
    p('corr_s', 'n', -10.4, 2.0, 'esq')
    p('mapas', 'l', -15.0, 2.68)
    p('corr1_s', 's', -0.55, 2.0, 'esq')
    teto_('corr1_s', 22.2, -10.15, 90, 0.12)
    p('camera', 'n', 8.0, 2.72)
    p('escada_f', 'o', 16.0, 2.78, 'cima')
    p('gal_n', 'n', 2.2, 1.85, 'dir')
    p('gal_n', 'n', 18.2, 1.85, 'esq')


def revisao(o, de):
    global colchao, mancha
    from ZM_ilha_denso import colchao, mancha
    for f in (amarelo_, passarela_, escada_fundo_, chuveiros_, farmacia_, banheiro_alto_, andares_, ar_limpo): f(o, de)
