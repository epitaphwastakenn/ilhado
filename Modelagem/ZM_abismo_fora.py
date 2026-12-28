from ZM_abismo_marcas import *
from ZM_abismo_rocha import macico
from ZM_abismo_obra import terreno as solo, longe_das_salas, longe_da_mina

ordem = []


def quarto(f):
    ordem.append(f)
    return f


def terreno(x, z):
    d = min(longe_das_salas(x, z), longe_da_mina(x, z))
    if d > 7.6: return 0.0
    return max(0.0, solo(x, z) * (1 - step(4.6, 6.8, d)) - 0.45 * step(5.4, 7.4, d))


def topo_rocha(x, z, alto=32.0):
    ys = np.arange(alto, -1.0, -0.12)
    f = macico(np.full(ys.shape, x), ys, np.full(ys.shape, z))
    dentro_ = np.nonzero(f > 0)[0]
    return float(ys[dentro_[0]]) if len(dentro_) else terreno(x, z)


@peca
def letreiro_lume(p, rng, texto='ESTAÇÃO NADIR', h=1.0, cor='LumeCyan', fundo=0.12, faltam=()):
    larguras = [0.45 * h if c == ' ' else P.letras(c, 0.03)[2] * h / 0.7 + 0.16 * h for c in texto]
    u = (sum(larguras) - 0.16 * h) / 2
    s = h / 0.7
    for i, (c, w) in enumerate(zip(texto, larguras)):
        if c != ' ':
            aceso = i not in faltam
            verts, faces, larg, _ = P.letras(c, 0.03)
            for alvo, z0, z1, tinta, lateral, cresce in ((p.k, 0.0, fundo * 0.6, 'MetalDark', 'MetalDark', 0.0), (p.g if aceso else p.k, fundo * 0.6, fundo, cor if aceso else 'SteelGrayDark', cor if aceso else 'SteelGrayDark', 0.0)):
                frente = [alvo.vert((u - a * s, (b - 0.35) * s, z1)) for a, b in verts]
                tras = [alvo.vert((u - a * s, (b - 0.35) * s, z0)) for a, b in verts]
                conta = {}
                for f in faces:
                    g = alvo.bm.faces.new([frente[q] for q in f][::-1])
                    g.material_index = alvo.slot(tinta)
                    for a, b in zip(f, f[1:] + f[:1]): conta[(a, b)] = 1
                for a, b in conta:
                    if (b, a) in conta: continue
                    g = alvo.bm.faces.new([frente[a], frente[b], tras[b], tras[a]])
                    g.material_index = alvo.slot(lateral)
        u -= w
    p.soltos = True


@peca
def poste_nadir(p, rng, h=5.2, aceso=False, cor='CastleRoofDark'):
    p.torno([(0.24, -0.3), (0.24, 0.05), (0.21, 0.08), (0.17, 0.09), (0.17, 0.55), (0.13, 0.62), (0.1, 0.66), (0.085, 1.2), (0.06, h - 0.32)], lambda i, s: 'Concrete' if i < 3 else cor, 10, liso=False)
    for i in range(4): p.torno([(0.022, 0.05), (0.022, 0.1), (0.012, 0.11)], 'MetalLight', 6, (math.cos(i * 1.571 + 0.78) * 0.2, 0, math.sin(i * 1.571 + 0.78) * 0.2), liso=False)
    p.bloco(-0.07, 0.2, 0.145, 0.07, 0.48, 0.182, mv.tom(cor), 0.008)
    p.torno([(0.012, 0), (0.012, 0.01)], 'MetalLight', 6, (0.045, 0.34, 0.182), 'z', liso=False)
    for y in (1.2, h - 0.34): p.torno([(0.084 if y < 2 else 0.062, y - 0.04), (0.105 if y < 2 else 0.082, y - 0.03), (0.105 if y < 2 else 0.082, y + 0.03), (0.084 if y < 2 else 0.062, y + 0.04)], 'AgedGoldDark', 10, liso=False)
    p.cano([(0, h - 0.38, 0), (0, h + 0.02, 0.12), (0, h + 0.14, 0.42), (0, h + 0.1, 0.9)], (0.056, 0.05, 0.045, 0.042), cor, 8)
    p.cano([(0, h - 0.75, 0.04), (0, h - 0.35, 0.3), (0, h + 0.1, 0.5)], 0.018, cor, 5)
    p.torno([(0.05, h + 0.17), (0.075, h + 0.13), (0.09, h + 0.06), (0.3, h - 0.02), (0.33, h - 0.05), (0.33, h - 0.085), (0.3, h - 0.09), (0.26, h - 0.05)], cor, 14, (0, 0, 0.95), liso=False)
    p.torno([(0.2, h - 0.06), (0.19, h - 0.16), (0.13, h - 0.24), (0.04, h - 0.27)], 'TorchGlow' if aceso else 'EyeWhite', 10, (0, 0, 0.95), em='g' if aceso else 'k')
    p.solido(-0.12, 0, -0.12, 0.12, 3, 0.12)
    if aceso: p.luz(0, h - 0.8, 1.0, 'TorchGlow', 14, 2.6, 0.3, 5)
    p.soltos = True


@peca
def mastro_nadir(p, rng, h=8.0, bandeira='CastleBanner'):
    p.torno([(0.3, -0.3), (0.3, 0.12), (0.2, 0.18)], 'ConcreteDark', 10, liso=False)
    p.torno([(0.055, 0.15), (0.035, h)], 'MetalLight', 7)
    p.bola((0, h + 0.05, 0), 0.09, 'AgedGold', 0)
    p.folha([[(0.05 + 1.6 * u, h - 0.2 - 1.0 * v - 0.9 * u - 0.06 * math.sin(u * 5), 0.14 * math.sin(u * 6 + v * 2)) for v in (0, 0.5, 1)] for u in (0, 0.25, 0.5, 0.75, 1.0)], bandeira, 0.012)
    p.solido(-0.2, 0, -0.2, 0.2, 2.5, 0.2)


@quarto
def fachada_fora():
    y = em('patio', 'casca', 0.07)
    letreiro_lume(0, 9.12, 36.21, 0, seed=1, h=1.12, faltam=(3, 10))
    for i in range(4): poe('estandarte', -32.02 + i * 4.7, 5.0, 33.0, 0, w=1.4, h=4.0, seed=i, cor='CastleBanner' if i % 2 == 0 else 'CastleRoof', tipo='lume' if i % 2 == 0 else 'tres')
    for i, (x, c) in enumerate(((7.4, 'CastleRoof'), (9.4, 'JumpOrange'), (11.4, 'CastleBanner'))): mastro_nadir(x, terreno(x, 42.0), 42.0, 20, seed=i, bandeira=c, h=8.0 - 0.6 * (i % 2))
    for x, z, a, on in ((-4.2, 40.6, 90, True), (4.4, 48.4, 270, False), (-4.4, 52.6, 90, False), (28.4, 21.6, 180, True)): poste_nadir(x, terreno(x, z), z, a, aceso=on)
    kit('malha', 'casca').box((-46.3, -0.13, 9.52), (2.0, 0.56, 0.62), 'ConcreteDark', bevel=0.03, solid=True)


@quarto
def praca():
    y = em('praca', 'casca', 0.07)
    q = (-13.2, 45.2)
    carreta(q[0], terreno(*q), q[1], 72, seed=1)
    d = giro(72, 0, -1.1)
    cabeca_rei(q[0] + d[0], terreno(*q) + 1.32, q[1] + d[1], 40, seed=1, s=1.42)
    poe('amarras', q[0] + d[0], terreno(*q) + 1.15, q[1] + d[1], 72, seed=1)
    for i in range(12):
        t = i / 11
        x, z = 2.5 + 5.6 * t ** 1.6, 37.6 + 13.6 * t
        P.mala_leve(x, terreno(x, z), z, 90 + (i * 53) % 50 - 25, cor=('Leather', 'ClothNavy', 'CastleBanner', 'KhakiDark', 'PaintGreen', 'ClothBrown')[i % 6], seed=i % 3)
    for i, (x, z, a) in enumerate(((-6.2, 38.4, 0), (6.4, 38.2, 0), (-7.2, 50.4, 70))): poe('banco_espera', x, terreno(x, z), z, a, n=4, cor='CastleRoof', seed=i)
    for i, (x, z, a) in enumerate(((20.4, 41.6, 10), (23.4, 42.4, 24), (-21.6, 40.2, -8))): P.barreira_concreto(x, terreno(x, z), z, a, seed=i, quebrada=i == 1)
    for i, (x, z, h, r) in enumerate(((16.0, 39.0, 3.4, 0.42), (-26.0, 37.4, 2.6, 0.32))): espinho(x, terreno(x, z), z, i * 60, seed=i + 90, h=h, n=6, r=r)
    crosta(14.6, terreno(14.6, 38.0), 38.0, 0, seed=121, r=1.8, n=18)
    poe('pedra_numerada', -19.6, terreno(-19.6, 44.0), 44.0, 20, seed=21)
    poe('pedra_numerada', -20.4, terreno(-20.4, 46.0), 46.0, 14, seed=22, n=5)
    titulo_solto(3.9, 41.0, 200, 'LOTAÇÃO DO ELEVADOR: 40', 'ESTAMOS EM 212')


def titulo_solto(x, z, yaw, texto, sub):
    y = terreno(x, z)
    poe('totem', x, y, z, yaw, texto=texto, sub=sub, seed=1)


@peca
def totem(p, rng, texto='ESTAÇÃO', sub='', w=2.6):
    t = 0.17
    precisa = max(largura_texto(texto, t), largura_texto(sub, t * 0.85) if sub else 0) + 0.4
    if precisa > w:
        t *= max(0.7, w / precisa)
        w = max(w, (precisa - 0.4) * t / 0.17 + 0.4)
    for s in (-1, 1):
        x = s * (w / 2 - 0.12)
        p.bloco(x - 0.055, -0.3, -0.1, x + 0.055, 2.02, 0.01, 'SteelGrayDark', 0.014)
        p.bloco(x - 0.065, 2.015, -0.11, x + 0.065, 2.045, 0.02, 'MetalDark', 0.01)
        p.bloco(x - 0.12, 0.0, -0.165, x + 0.12, 0.05, 0.075, 'Concrete', 0.014)
        for y in (1.25, 1.75): p.bloco(x - 0.045, y - 0.03, -0.002, x + 0.045, y + 0.03, 0.028, 'MetalLight', 0.005)
    p.bloco(-w / 2, 1.1, 0.02, w / 2, 1.9, 0.065, 'ClothNavy', 0.014)
    p.bloco(-w / 2 + 0.035, 1.8, 0.055, w / 2 - 0.035, 1.865, 0.073, 'AgedGold', 0.004)
    p.bloco(-w / 2 + 0.035, 1.13, 0.055, w / 2 - 0.035, 1.145, 0.073, 'AgedGold')
    p.texto(texto, (0, 1.62 if sub else 1.47, 0.0715), t, 'EyeWhite', largura=w - 0.3)
    if sub: p.texto(sub, (0, 1.32, 0.0715), t * 0.85, 'AgedGold', largura=w - 0.3)
    p.solido(-w / 2, 0, -0.08, w / 2, 1.9, 0.08)
    p.soltos = True


@peca
def amarras(p, rng):
    for s in (-1, 1):
        for z in (-1.25, 1.25): p.cano([(s * 1.4, 0.0, z * 1.5), (s * 0.9, 1.5, z * 0.72), (0, 2.1 if z < 0 else 1.6, z * 0.98)], 0.035, 'Rope', 4)
    for s in (-1, 1): p.prisma([(-1.5, 0.0), (-0.75, 0.0), (-0.85, 0.42)] if s < 0 else [(0.75, 0.0), (1.5, 0.0), (0.85, 0.42)], 'z', -0.5, 0.5, 'PlankDark')
    p.soltos = True


@quarto
def patio_doca():
    y = em('patio_doca', 'casca', 0.07)
    P.container(27.6, terreno(27.6, 27.4), 27.4, 96, seed=4, comp=6.0, cor='CastleRoof', portas=(0, 0), texto='NADIR 01')
    P.container(48.4, terreno(48.4, 1.4), 1.4, 0, seed=5, comp=5.0, cor='CastleBanner', portas=(100, 20), texto='NADIR 03')
    for i, (x, z, a) in enumerate(((39.6, 22.8, 4), (42.8, 22.6, -3), (39.9, 25.6, 2), (43.0, 25.4, 6), (36.3, 26.2, 3))): poe('pilha_cilindros', x, terreno(x, z), z, a, seed=i, estados=('aaafaaa', 'aafaaav', 'afaavaa')[i % 3], base=4 if i in (1, 3, 4) else 5)
    placa_patio(38.0, 21.0)
    for i, (x, z) in enumerate(((23.6, 20.4), (24.5, 20.0), (24.0, 21.2))): P.barril(x, terreno(x, z), z, i * 50, seed=i + 11, cor='CastleRoof', faixa='Hazard', lados=10)
    for i, (x, z, a) in enumerate(((25.2, 23.2, 4), (31.6, 23.4, -6))): P.barreira_concreto(x, terreno(x, z), z, a, seed=i + 5)
    pts = ((47.6, -13.0, 2.2), (50.2, -9.4, 2.4), (51.2, -4.8, 2.2), (49.6, 7.6, 2.0), (50.6, 12.0, 1.9), (47.6, 15.2, 1.7), (44.0, 18.6, 1.6))
    for i, (x, z, r) in enumerate(pts): crosta(x, terreno(x, z), z, i * 40, seed=130 + i, r=r, n=15, alto=0.24)
    for i, (x, z, h, r) in enumerate(((49.4, -11.2, 4.6, 0.55), (51.6, 10.0, 3.6, 0.44))): espinho(x, terreno(x, z), z, i * 60, seed=140 + i, h=h, n=7, r=r)


def placa_patio(x, z): poe('totem', x, terreno(x, z), z, 0, texto='AGUARDANDO A CABINE', sub='212 CILINDROS CHEIOS', seed=2)


@quarto
def terraco_fora():
    y = em('terraco', 'casca', A1)
    for i, (x, a) in enumerate(((-31.6, 0), (-25.8, 0), (-19.0, 0))): poe('luneta', x, y, 31.7, a, seed=i + 3)
    for i, (x, z) in enumerate(((-28.4, 27.6),)): poe('mesa_refeitorio', x, y, z, i * 60, seed=i + 30, bandejas=1, banco='LabTeal')
    for i, (x, z) in enumerate(((-32.6, 19.0), (-15.2, 31.4))): poe('vaso_seco', x, y, z, i * 70, seed=i + 40)
    cacho(-15.4, y, 20.0, 0, seed=30, h=1.6, n=8)
    crosta(-16.2, y, 20.8, 0, seed=145, r=1.2)
    poe('banco_espera', -24.6, y, 19.2, 0, n=4, cor='CastleRoof')


@quarto
def crista():
    em('coroa', 'marco_crista', 0.0)
    for i, (x, z, h, r) in enumerate(((-10.2, -23.0, 8.5, 1.0), (15.0, -17.0, 9.5, 1.15), (16.2, -27.6, 6.4, 0.8), (-6.4, -32.0, 7.0, 0.85), (6.6, -10.6, 5.6, 0.7), (-11.6, -14.6, 5.2, 0.62))):
        y = topo_rocha(x, z)
        espinho(x, y - 0.6, z, i * 50, seed=150 + i, h=h, n=5, r=r, solido=False, aberto=32, base=False, raiz=2.6)
    for i, (x, z, r) in enumerate(((17.4, -41.6, 2.0), (20.2, -44.6, 2.0), (13.8, -37.0, 1.8))): crosta(x, topo_rocha(x, z) - 0.12, z, i * 40, seed=160 + i, r=r * 0.8, n=14, alto=0.36)
