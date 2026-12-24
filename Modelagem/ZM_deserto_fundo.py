from ZM_deserto_salas import *

cy, cz, ro, ri = L3 + 5.4, -20.0, 5.1, 4.05


@P.peca
def segmento_anel(p, rng, abre=26.0, ro=5.1, ri=4.05, z=0.72, vivo=False, cor='SteelGrayLight', quebrado=False):
    n = 4
    perfil = [(ri + 0.12, -z * 0.55), (ri + 0.28, -z), (ro - 0.2, -z), (ro, -z * 0.7), (ro, z * 0.7), (ro - 0.2, z), (ri + 0.28, z), (ri + 0.12, z * 0.55)]
    ponto = lambda r, a, zz: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r, zz)
    p.aneis([[ponto(r, -abre / 2 + abre * i / n, zz) for r, zz in perfil] for i in range(n + 1)], lambda i, s: cor if s in (1, 3, 5) else 'SteelGrayDark' if s in (2, 0, 6, 4) else 'MetalDark')
    for s in (-1, 1):
        for q in (0.3, 0.72):
            r = ri + (ro - ri) * q
            p.aneis([[ponto(r + dr, -abre * 0.42 + abre * 0.84 * i / n, s * (z + dz)) for dr, dz in ((-0.05, -0.02), (0.05, -0.02), (0.05, 0.035), (-0.05, 0.035))] for i in range(n + 1)], 'JumpOrange' if q > 0.5 else 'MetalDark')
    for i in range(3):
        a = -abre * 0.32 + i * abre * 0.32
        with p.frame(*ponto(ri + 0.12, a, 0), 0, 0, -a):
            p.torno([(0.17, 0.06), (0.17, -0.04), (0.1, -0.1), (0.05, -0.24)], 'MetalDark', 8, liso=False)
            p.torno([(0.045, -0.23), (0.03, -0.34), (0.004, -0.38)], 'CoreBlue' if vivo else 'CharLens', 6, em='g' if vivo else 'k', liso=False)
    if quebrado:
        for i in range(6):
            r, zz = ri + 0.3 + 0.12 * i, (-0.4 + 0.16 * i)
            a = ponto(r, abre / 2 - 0.4, zz)
            b = ponto(r + rng.uniform(-0.2, 0.2), abre / 2 + 4, zz + rng.uniform(-0.1, 0.1))
            c = ponto(r + rng.uniform(-0.5, 0.4), abre / 2 + 7, zz + rng.uniform(-0.4, 0.4))
            p.cano([a, b, (c[0], c[1] - rng.uniform(0.1, 0.5), c[2])], 0.035, rng.choice(('Brass', 'Brass', 'HullRed', 'ClothBlue')), 5)


@P.peca
def grampo_anel(p, rng, ro=5.1, ri=4.05, z=0.72):
    p.bloco(-0.2, ri + 0.02, -z - 0.14, 0.2, ro + 0.2, z + 0.14, 'JumpOrange', 0.045)
    p.bloco(-0.13, ri - 0.1, -z * 0.7, 0.13, ri + 0.04, z * 0.7, 'MetalDark', 0.02)
    p.bloco(-0.28, ro + 0.18, -0.4, 0.28, ro + 0.34, 0.4, 'MetalPlateDark', 0.03)
    for s in (-1, 1):
        for y in (ri + 0.24, ro - 0.12): p.torno([(0.07, z + 0.13), (0.07, z + 0.18)] if s > 0 else [(0.07, -z - 0.18), (0.07, -z - 0.13)], 'MetalLight', 6, (0, y, 0), 'z', liso=False)
        p.bloco(-0.09, ri + 0.36, s * (z + 0.14) - 0.015, 0.09, ro - 0.26, s * (z + 0.14) + 0.015, 'Black')


@P.peca
def berco_anel(p, rng, h=1.7):
    for zz in (-1.12, 1.12):
        p.prisma([(-1.5, 0.0), (1.1, 0.0), (1.1, 0.5), (0.55, h * 1.25), (-0.1, h * 1.25), (-1.5, 0.55)], 'z', zz - 0.17, zz + 0.17, 'MetalPlateDark', encolhe=0.03)
        for q in range(3): p.torno([(0.09, zz + 0.16), (0.09, zz + 0.22)] if zz > 0 else [(0.09, zz - 0.22), (0.09, zz - 0.16)], 'MetalLight', 6, (-1.0 + q * 0.8, 0.28, 0), 'z', liso=False)
    p.bloco(-1.3, 0.12, -0.95, 0.9, 0.42, 0.95, 'MetalDark')
    p.cano([(0.1, h * 1.05, -1.1), (0.1, h * 1.05, 1.1)], 0.13, 'MetalLight', 10)
    p.casco([(x, y, z) for x, y in ((-1.5, 0), (1.1, 0), (1.1, 0.5), (0.55, h * 1.25), (-0.1, h * 1.25), (-1.5, 0.55)) for z in (-1.3, 1.3)])


@P.peca
def tronco_alien(p, rng, h=6.2, r=1.0, cor='LichPurple', escura='BossReserved06', brilho='LichGlow'):
    n = 10
    cores_ = (cor, escura)
    linhas = []
    for i in range(9):
        t = i / 8
        q = r * (1.5 - 1.75 * t + 1.75 * t * t) * (1 + 0.1 * math.sin(i * 1.7))
        ox, oz = math.sin(t * 5.1) * 0.35, math.cos(t * 4.3) * 0.3
        linhas.append([(ox + math.cos(math.tau * s / n + t * 1.4) * q * (1 + 0.16 * (-1) ** s), t * h - 0.05 + (0.1 if i == 8 else 0), oz + math.sin(math.tau * s / n + t * 1.4) * q * (1 + 0.16 * (-1) ** s)) for s in range(n)])
    p.aneis(linhas, lambda i, s: cores_[s % 2], (True, True), True)
    for i in range(9):
        a, d = i * 0.75 + 0.2, r * rng.uniform(2.4, 4.2)
        c, s = math.cos(a), math.sin(a)
        p.cano([(c * r * 1.0, 0.75, s * r * 1.0), (c * r * 1.7, 0.42, s * r * 1.7), (c * d * 0.75, 0.16, s * d * 0.75 + 0.2 * math.sin(i)), (c * d, 0.02, s * d)], [r * 0.24, r * 0.2, r * 0.13, 0.03], cores_[i % 2], 7)
    for i in range(7):
        a, d = i * 0.95 + 0.5, r * rng.uniform(1.8, 3.4)
        c, s = math.cos(a), math.sin(a)
        p.cano([(c * r * 0.9, h - 0.7, s * r * 0.9), (c * r * 1.6, h - 0.32, s * r * 1.6), (c * d, h - 0.03, s * d)], [r * 0.2, r * 0.15, 0.03], cores_[(i + 1) % 2], 6)
    for i in range(11):
        a, t = i * 2.4, 0.16 + 0.066 * i
        q = r * (1.5 - 1.75 * t + 1.75 * t * t) * 1.06
        x, z = math.sin(t * 5.1) * 0.35 + math.cos(a) * q, math.cos(t * 4.3) * 0.3 + math.sin(a) * q
        k = rng.uniform(0.13, 0.26)
        p.bola((x, t * h, z), (k, k * 1.25, k), brilho, 1, 'g')
        p.torno([(k * 0.98, t * h - k * 0.55), (k * 1.22, t * h - k * 0.95), (k * 0.6, t * h - k * 1.35)], escura, 7, (x, 0, z))
    p.casco([(math.cos(math.tau * s / 8) * r * q, y, math.sin(math.tau * s / 8) * r * q) for s in range(8) for y, q in ((0, 1.5), (h * 0.3, 1.0))])
    p.casco([(math.cos(math.tau * s / 8) * r * q, y, math.sin(math.tau * s / 8) * r * q) for s in range(8) for y, q in ((h * 0.3, 1.0), (h, 1.3))])


def cresce(x, y, z, yaw, **op): return P.crescimento(x, y, z, yaw, ramos=6, casulos=2, **op)


def portal():
    y = em('portal')
    k = kit('malha', 'portal')
    topo = y + 0.8
    pts = [(-6.4, -22.6), (-5.4, -23.6), (5.4, -23.6), (6.4, -22.6), (6.4, -17.8), (5.4, -16.8), (-5.4, -16.8), (-6.4, -17.8)]
    k.rings([[(x, yy, z) for x, z in pts] for yy in (y - 0.02, topo - 0.12)], 'ConcreteDark', (False, True))
    k.rings([[(x * 1.015, yy, cz + (z - cz) * 1.02) for x, z in pts] for yy in (topo - 0.12, topo)], lambda i, s: 'Hazard' if s % 2 else 'Black', (True, False))
    P.piso_placa(k, pts, topo, 'MetalPlateDark', 'MetalPlate')
    k.solid(k.m, [(x, yy, z) for x, z in pts for yy in (y, topo)])
    k.hull([(sx * 1.6, yy, z) for sx in (-1, 1) for yy, z in ((y - 0.02, -14.2), (y - 0.02, -16.748), (topo - 0.008, -16.8), (topo - 0.008, -16.748))], 'MetalPlateDark', solid=True)
    for i in range(6): k.box((0, y + 0.02 + 0.8 * (i + 0.6) / 6.6, -14.2 - 2.5 * (i + 0.6) / 6.6), (3.0, 0.02, 0.1), 'Hazard', (0, 17.7, 0))
    for s in (-1, 1):
        P.corrimao([(s * 6.2, topo, -22.5), (s * 6.2, topo, -18.0)], cor='Hazard')
    for i in range(12):
        a = i * 30.0 + 15
        if i == 1: continue
        with_ = dict(vivo=False, quebrado=i == 0)
        obra(P.assenta_giro, 'segmento_anel', 0, cy, cz, -a, seed=i % 3 + (10 if i == 0 else 0), **with_)
    for i in range(12): obra(P.assenta_giro, 'grampo_anel', 0, cy, cz, -i * 30.0, seed=0)
    for s in (-1, 1): obra('berco_anel', s * 3.55, topo - 0.02, cz, 0 if s > 0 else 180, h=1.6)
    obra(P.assenta_giro, 'segmento_anel', 7.9, y + 0.72, -13.2 - 0.6, 0, pitch=90, yaw=140, seed=11, desce=4.6, quebrado=True)
    queimado(k, y)
    for x, z, a, s in ((-2.6, -15.2, 200, 1), (5.6, -11.2, 150, 2), (-4.6, -11.6, 235, 3)): P.esqueleto(x, y + 0.031, z, a, seed=s, roupa='jaleco', pose='bracos' if s in (2, 5) else 'deitado')
    P.esqueleto(9.7, y + 0.009, -24.6, 300, seed=6, roupa='guarda')
    cartas[14] = (9.0, y + 0.012, -24.0)
    P.entulho_teto(8.8, y, -28.0, 20, seed=3, r=1.9, h=0.9)
    P.torre_luz(-9.4, y, -10.6, 130, h=4.0, acesa=True, alcance=12, forca=2.0)
    P.torre_luz(-6.2, y, -28.6, 40, h=4.0, acesa=False)
    for s in (-1, 1):
        for q, r in ((0, 0.2), (0.5, 0.12)): cabo(k, [(s * (3.0 + q), y + 0.9 - q, -5.9), (s * (3.05 + q), y + 0.4 + r, -6.7), (s * (3.2 + q), y + r, -8.4 - q), (s * (3.6 + q * 0.6), y + r, -12.0), (s * (4.6 + q * 0.6), y + r, -15.6), (s * (4.9 + q * 0.6), y + 0.5, -16.7)], r, 'Rubber' if q else 'HullRed')
    for x, z in ((-9.62, -9.38), (9.62, -28.62), (-9.62, -28.62)):
        P.tubulacao([(x, y + 0.05, z), (x, y + 14.8, z)], raio=0.34, cor='MetalPlateDark', cada=3.4, lados=12)
    cresce(-11.2, y, -24.4, 60, seed=1, r=1.6)
    cresce(4.6, topo, -22.0, 20, seed=3, r=1.0)
    cresce(-12.99, y + 4.6, -21.6, 90, seed=4, r=1.7, superficie='parede')
    cresce(-12.99, y + 8.4, -23.4, 90, seed=5, r=1.3, superficie='parede')
    P.cristal(-1.6, y, -26.2, 0, seed=1, n=7, h=1.4)
    P.cristal(3.4, y, -26.8, 60, seed=2, n=6, h=1.1)
    P.cristal(-7.6, y, -17.2, 100, seed=3, n=6, h=1.0)
    P.holofote(-7.6, y, -9.2, 160, tipo='chao', aceso=False)
    obra('placa', 0.0, y + 4.32, -6.015, 180, texto='CAPACITORES', cor='HullRed', h=0.28)


def queimado(k, y):
    rng = random.Random(5)
    n = 36
    fora = []
    for i in range(n):
        a = math.tau * i / n
        r = (8.6 if i % 2 else 6.9) * rng.uniform(0.86, 1.08)
        fora.append((math.sin(a) * r * 1.02, -16.4 + math.cos(a) * r * 0.86))
    for escala, cor, dy in ((1.0, 'Soot', 0.0), (0.78, 'TrinitDark', 0.007), (0.5, 'TrinitMid', 0.014)):
        pol = [(x * escala, -16.4 + (z + 16.4) * escala) for x, z in fora]
        pol = [(max(-12.6, min(12.6, x)), max(-24.0, min(-8.0, z))) for x, z in pol]
        centro_ = k.vert((0, y + 0.007 + dy, -16.4))
        vs = [k.vert((x, y + 0.007 + dy, z)) for x, z in pol]
        for i in range(n):
            f = k.bm.faces.new((vs[i - 1], vs[i], centro_))
            f.material_index = k.slot(cor)
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()


def cabo(k, pts, r, cor):
    pts = [Vector(p) for p in pts]
    suave = []
    for i in range(len(pts) - 1):
        a, b, c, d = pts[max(0, i - 1)], pts[i], pts[i + 1], pts[min(len(pts) - 1, i + 2)]
        for q in range(4):
            t = q / 4
            suave.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    suave.append(pts[-1])
    k.path(suave, r, 8, cor)


def fissura():
    s = salas['antessala']
    g = 'fissura.gruta_moveis'
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    y = L3
    cresce(-20.4, y, -0.2, 190, seed=11, r=1.7)
    cresce(-28.6, y, -7.0, 40, seed=12, r=1.5)
    P.cristal(-26.8, y, 0.4, 0, seed=11, n=8, h=1.7)
    P.cristal(-17.9, y, -4.4, 80, seed=12, n=7, h=1.2)
    P.cristal(-29.6, y, -1.0, 40, seed=13, n=6, h=1.0)
    P.fungo(-24.8, y, -9.4, 0, seed=11, n=6)
    P.esqueleto(-25.6, y + 0.009, -5.4, 70, seed=21, roupa='jaleco')
    for i, (x, z) in enumerate(((-31.6, -2.6), (-32.7, -3.3), (-33.8, -2.8))): P.poca_agua(x, y + 0.05, z, i * 50, r=0.2, seed=i)


def ninho_vivo():
    y = em('ninho')
    obra('tronco_alien', -29.4, y, -21.4 + 0.0, 0, seed=1, h=6.2, r=0.95)
    cresce(-32.4, y, -17.6, 80, seed=31, r=1.4)
    cresce(-21.8, y, -22.35, 10, seed=32, r=0.85)
    cresce(-25.6, y + 6.2, -27.4, 0, seed=34, r=1.6, superficie='teto')
    P.fungo(-22.4, y, -26.2, 0, seed=31, n=6)
    P.fungo(-31.4, y, -29.0, 70, seed=32, n=7)
    P.esqueleto(-22.6, y + 0.009, -30.0, 40, seed=31, roupa='jaleco')


def vida():
    em('corredor_norte')
    y = L1
    cresce(11.6, y, -33.7, 200, seed=41, r=1.0)
    em('corredor_fundo')
    cresce(-3.4, L2, -35.0, 20, seed=42, r=1.1)
    cresce(5.4, L2 + 3.0, -35.1, 0, seed=52, r=0.85, superficie='teto')
    cresce(16.6, L2, -35.2, 20, seed=53, r=1.1)
    em('maquinas')
    cresce(-16.6, L2, -11.8, 220, seed=44, r=1.5)
    P.fungo(-19.6, L2, -12.4, 0, seed=44, n=5)
    em('celas')
    cresce(21.6, L2 + 4.2, -22.6, 0, seed=54, r=1.4, superficie='teto')
    cresce(15.2, L2, -20.6, 80, seed=46, r=1.1)
    em('lab_contencao')
    cresce(26.2, L1, -18.2, 250, seed=47, r=0.9)
    em('capacitores')
    cresce(10.6, L3, 6.6, 220, seed=48, r=1.0)
    em('tunel')
    

def ossadas():
    e = P.esqueleto
    def f(nome, *a, **b):
        em(nome)
        x, y, *resto = a
        return e(x, y + 0.009, *resto, **b)
    f('seguranca', 15.0, L0, 28.0, 70, seed=52, roupa='guarda')
    f('galeria', 7.6, L1, -1.93, 180, seed=55, roupa='jaleco', pose='sentado', assento=0.44)
    f('lab_contencao', 22.6, L1, -21.0, 130, seed=60, roupa='jaleco')
    f('celas', 21.2, L2, -14.0, 15, seed=62, roupa='guarda', pose='bracos')
    f('tunel', 16.4, trilho, 21.75, 95, seed=64, roupa='operario')
    f('maquinas', -21.6, L2, 2.6, 60, seed=66, roupa='operario')
    f('capacitores', 1.8, L3, 0.8, 20, seed=67, roupa='operario')


ordem += [portal, fissura, ninho_vivo, vida, ossadas]
