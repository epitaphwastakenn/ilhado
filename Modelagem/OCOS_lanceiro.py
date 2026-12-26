from OCOS_armadura import *


def lanceiro():
    b = Oco('lanceiro_oco')
    for q, e in lados: b.bone('fralda' + e, (q * 0.09, 1.02, 0.0), 'quadril')
    b.corrente(('tabF1', 'tabF2'), [(0, 1.02, 0.16), (0, 0.79, 0.19)], 'quadril')
    b.corrente(('tabT1', 'tabT2'), [(0, 1.02, -0.15), (0, 0.79, -0.18)], 'quadril')
    b.corrente(('capa1', 'capa2', 'capa3'), [(0, 1.38, -0.18), (0, 1.12, -0.21), (0, 0.86, -0.23)], 'peito')
    b.corrente(('pluma1', 'pluma2'), [(-0.1, 1.86, -0.1), (-0.14, 1.93, -0.26)], 'cabeca')
    b.corrente(('elo1', 'elo2'), [(0.2, 1.03, 0.02), (0.22, 0.88, 0.02)], 'quadril')
    return b


def bufante(pile, a, c, bone, tones, r=0.105, t0=0.0, t1=0.8, strips=8, seed=1):
    rows = [(0.0, 0.62), (0.16, 0.95), (0.42, 1.08), (0.7, 0.98), (0.92, 0.7), (1.0, 0.58)]
    sides = strips * 2
    grid = tubo(pile, a, c, [(t0 + (t1 - t0) * t, r * k, r * k) for t, k in rows], lambda u, v: tones[0] if int(v * sides) % 2 == 0 else tones[1], bone, sides, 0.012, smooth_=22, dentro=False)
    axis = unit(vec(*c) - vec(*a))
    return grid


def pena(pile, spine, wide, tones, bones=('cabeca', 'pluma1', 'pluma2')):
    spine = [vec(*p) for p in spine]
    n = len(spine)
    ts = np.linspace(0, n - 1, 13)
    rows = []
    for i, t in enumerate(ts):
        p, way = spl(t, range(n), spine), unit(spl(min(n - 1, t + 0.1), range(n), spine) - spl(max(0, t - 0.1), range(n), spine))
        k = i / 12
        w = wide * math.sin(math.pi * min(1, k * 0.86 + 0.1)) ** 0.7 * (1.0 if i % 2 else 0.8)
        side = unit(np.cross(way, vec(0.35, 0.2, 1)))
        back = way * w * 0.55
        rows.append([p - side * w - back, p, p + side * w - back])

    def pele(points):
        d = np.stack([np.linalg.norm(points - p, axis=1) for p in spine], axis=1).argmin(axis=1) / (n - 1) * (len(bones) - 1)
        table = {name: np.clip(1 - np.abs(d - k), 0, 1) for k, name in enumerate(bones)}
        total = sum(table.values())
        return {k: v / np.maximum(total, 1e-9) for k, v in table.items()}

    casca(pile, rows, 0.008, lambda u, v: tones[int(u * 12) % 2], pele, False, None, 30, tones[1], tones[0], (0, 0.4, 1))
    return pile


def lansquenete(b, look='a'):
    p, g = b.par(look)
    faixas = (pano, ouro)
    placa_frente(p, aco, ouro, keel=0.028, point=0.03, half=(90, 90, 84, 46))
    placa_frente(p, aco, sombra, back=True)
    alcas(p, couro)
    gola(p, aco, ouro)
    aros_cintura(p, aco, ouro, 2)
    cinto(p, couro, latao, 1.08, 0.05, 0.034)
    for q, e in lados:
        escarcelas(p, e, aco, ouro, 4, 1.05)
        bufante(p, b.at('braco' + e) + vec(0, 0.02, 0), b.at('antebraco' + e), 'braco' + e, faixas, 0.112, 0.0, 0.86, 7)
        ombreira(p, b, e, aco, ouro, 2, 1.02, (62, 62), -34, 44)
        tubo(p, b.at('antebraco' + e), b.at('mao' + e), [(-0.04, 0.068, 0.07), (0.3, 0.07, 0.072), (0.62, 0.058, 0.06)], lambda u, v: pano if int(v * 10) % 2 else panoescuro, 'antebraco' + e, 10, 0.012, smooth_=22)
        manopla(p, b, e, aco, ouro, cuff=1.35)
        bufante(p, b.at('coxa' + e), b.at('canela' + e), 'coxa' + e, faixas, 0.138, -0.05, 0.86, 8)
        tubo(p, b.at('canela' + e), b.at('pe' + e), [(-0.02, 0.066, 0.068), (0.3, 0.074, 0.08), (0.7, 0.06, 0.064), (1.0, 0.05, 0.054)], panoescuro if e == 'E' else ourovelho, 'canela' + e, 10, 0.012)
        c = b.at('canela' + e)
        tubo(p, c + vec(0, 0.02, 0), c - vec(0, 0.06, 0), [(0, 0.074, 0.077), (1, 0.077, 0.082)], pano, 'canela' + e, 10, 0.01)
        sapato(p, b, e, couro, pano, -0.02, lames=2, wide=1.22)
    greva(p, b, 'D', aco, ouro, (-110, 110), straps=couro)
    before = len(p.faces)
    morriao(p, g, aco, ouro)
    patina(p, before, sombra, (aco,), 1.0, 0.12, 5)
    pena(p, [(-0.13, 1.8, -0.06), (-0.17, 1.92, -0.12), (-0.19, 1.98, -0.24), (-0.19, 1.94, -0.36), (-0.18, 1.84, -0.44)], 0.05, (pano, panoescuro))
    nucleo(g)
    juntas(b, g, True, None, False)
    arma_na_mao(b, look, lambda x, y: alabarda(x, y))


def capelo(b, look='b'):
    p, g = b.par(look)
    placa_frente(p, aco, sombra, rim=False)
    placa_frente(p, aco, sombra, back=True, rim=False)
    gola(p, aco, sombra, lames=1)
    saia(p, y1=0.7, flare=1.3)
    before = len(p.faces)
    tabardo(p, 'CastleRoof', 'CastleRoofDark', 'AgedGold', low=(0.62, 0.66), seed=9)
    patina(p, before, 'CastleRoofDark', ('CastleRoof',), 0.95, 0.15, 5)
    cinto(p, courovelho, latao, 1.075, 0.055, 0.03)
    for q, e in lados:
        manga(p, b, e, low=0.7)
        ombreira(p, b, e, aco, latao, 3, 1.02, (70, 70), -34, 86, rivets=latao)
        cotoveleira(p, b, e, aco, latao, 0.064)
        antebraco(p, b, e, aco, sombra, couro)
        manopla(p, b, e, aco, sombra)
        calca(p, b, e, malha, sombra)
        coxote(p, b, e, aco, sombra)
        joelheira(p, b, e, aco, latao, 0.05)
        greva(p, b, e, aco, sombra)
        sapato(p, b, e, aco, sombra, 0.07, lames=4)
    before = len(p.faces)
    bacinete(p, g, aco, latao)
    patina(p, before, sombra, (aco,), 1.05, 0.1, 5)
    nucleo(g)
    juntas(b, g, True, (0.05, 0.0))
    arma_na_mao(b, look, lambda x, y: alabarda(x, y, latao, kind='glaive', tassel=('CastleRoof', 'CastleRoofDark')))


def lamelar(b, look='c'):
    p, g = b.par(look)
    for back in (False, True):
        for k in range(7):
            y0 = 1.06 + 0.056 * k
            half = 88 if k < 5 else 74 if k == 5 else 52
            grid = [[torso((180 if back else 0) + v * half, y, 0.014 + 0.008 * (1 - i)) - vec(0, 0.012 * (j % 2) * (1 - i), 0) for j, v in enumerate(np.linspace(-1, 1, 15))] for i, y in enumerate((y0, y0 + 0.064))]
            casca(p, grid, 0.011, lambda u, v, k=k: (ourovelho if (int(v * 14) + k) % 2 else bronze) if k != 3 else pano, 'peito' if k > 1 else 'tronco', False, None, 24, breu, courovelho)
    alcas(p, couro)
    gola(p, bronze, latao, lames=1)
    cinto(p, pano, latao, 1.055, 0.07, 0.03, drop=False)
    for k in range(6):
        a = -150 + 60 * k
        bone = 'fraldaE' if a < 0 else 'fraldaD'
        for row in range(4):
            y0 = 1.02 - 0.078 * row
            grid = [[corte(a + v * 27, 0.186 + 0.018 * (row + i), 0.156 + 0.018 * (row + i), 0.142 + 0.018 * (row + i), 2.2) + vec(0, y0 - 0.088 * i - 0.01 * (j % 2) * i, 0) for j, v in enumerate(np.linspace(-1, 1, 6))] for i in (0, 1)]
            casca(p, grid, 0.011, lambda u, v, row=row: (ourovelho if (int(v * 5) + row) % 2 else bronze) if row != 3 else pano, bone, False, None, 24, breu, courovelho, corte(a, 1, 1))
    for q, e in lados:
        manga(p, b, e, (panoescuro, pano), 0.8)
        for k in range(4):
            c = ombro(e, 1.462, 0.243, b.wide)
            phi0, phi1 = math.radians(-30 + 28 * k), math.radians(-30 + 28 * (k + 1) + 6)
            r = 0.15 + 0.006 * k
            grid = [[c + vec(q * math.sin(phi) * r * (1 - 0.12 * v * v), math.cos(phi) * r - 0.004 * (j % 2) * i, v * 0.13) for j, v in enumerate(np.linspace(-1, 1, 8))] for i, phi in enumerate((phi0, phi1))]
            casca(p, grid, 0.011, lambda u, v, k=k: (ourovelho if (int(v * 7) + k) % 2 else bronze) if k != 3 else pano, 'ombreira' + e, False, None, 24, breu, courovelho, (q, 0.6, 0))
        antebraco(p, b, e, bronze, latao, couro, ridge=0)
        manopla(p, b, e, couro, bronze, hour=False)
        calca(p, b, e, panoescuro, None, True)
        joelheira(p, b, e, bronze, latao, 0.0, size=0.94)
        greva(p, b, e, bronze, latao, (-104, 104), straps=couro, ridge=0)
        sapato(p, b, e, couro, courovelho, 0.02, lames=2)
    patina(p, 0, zinabre, (bronze, latao, ourovelho), 0.95, 0.17, 15)
    patina(p, 0, 'VerdigrisDark', (zinabre,), 0.5, 0.09, 6)
    before = len(p.faces)
    chapeu(p, g, bronze, latao, 5, 0.29, (panoescuro, pano))
    patina(p, before, zinabre, (bronze,), 0.8, 0.13, 8)
    cristais(p, g, (0.27, 1.6, -0.02), (0.5, 0.9, -0.1), 0.13, 'ombreiraD', 4, 5)
    nucleo(g)
    juntas(b, g, True, (0.05, 0.02), True)
    arma_na_mao(b, look, lambda x, y: alabarda(x, y, latao, kind='partasana', tone='SteelGrayLight'))


def completo(looks='abc'):
    b = lanceiro()
    for look, make in zip('abc', (lansquenete, capelo, lamelar)):
        if look in looks: make(b, look)
    b.fecha().conta()
    return b


if __name__ == '__main__':
    looks = next((a[7:] for a in sys.argv if a.startswith('-looks=')), 'abc')
    b = completo(looks)
    for look in looks: giro('lan_' + look, aparencia(b, look), (18, 60, 125, 198), 1.5, 1.0)
    if '-sai' in sys.argv: b.finish()
