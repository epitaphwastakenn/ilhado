from OCOS_arqueiro import *


def capitao():
    b = Oco('capitao_oco', 1.0, 1.08)
    for q, e in lados: b.bone('fralda' + e, (q * 0.09, 1.02, 0.0), 'quadril')
    b.corrente(('tabF1', 'tabF2'), [(0, 1.02, 0.16), (0, 0.79, 0.19)], 'quadril')
    b.corrente(('tabT1', 'tabT2'), [(0, 1.02, -0.15), (0, 0.79, -0.18)], 'quadril')
    for name, x in (('capaE', -0.17), ('capaD', 0.17)): b.corrente((name + '1', name + '2', name + '3', name + '4'), [(x, 1.36, -0.19), (x * 1.1, 1.08, -0.225), (x * 1.2, 0.8, -0.25), (x * 1.3, 0.52, -0.27)], 'peito')
    b.corrente(('pluma1', 'pluma2'), [(0, 1.98, -0.02), (0, 2.08, -0.03)], 'cabeca')
    b.corrente(('elo1', 'elo2'), [(0.2, 1.03, 0.02), (0.22, 0.88, 0.02)], 'quadril')
    grip = b.punho('E')
    b.bone('haste', grip, 'maoE')
    b.corrente(('pano1', 'pano2', 'pano3', 'pano4'), [grip + (0, 0.055, 1.7 - 0.22 * k) for k in range(4)], 'haste')
    return b


def manto(pile, tone, dark, trim, y0=1.52, y1=0.24, wide=(0.2, 0.42), seed=3, torn=0.1, cols=14):
    tops = [vec(x, y0 - 0.25 * x * x, -0.165 + 1.1 * x * x) for x in np.linspace(-wide[0], wide[0], cols)]
    falls = [vec(x, y1 + 0.02 * math.sin(x * 14), -0.27 + 0.42 * x * x - 0.02 * math.cos(x * 21)) for x in np.linspace(-wide[1], wide[1], cols)]
    random = sorte.Random(seed)
    grid, rows = [], 13
    drops = [random.uniform(-0.6, 1) * torn for _ in range(cols)]
    for i in range(rows):
        t = i / (rows - 1)
        grid.append([mix(tops[j], falls[j], t) + vec(0, drops[j] * t ** 3, -0.045 * math.sin(math.pi * t) + 0.02 * math.sin(j * 1.9) * t) for j in range(cols)])
    gone = {(rows - 2, j) for j in range(cols - 1) if random.random() < 0.4}
    gone |= {(rows - 3, j) for (i, j) in list(gone) if random.random() < 0.35}
    limits = [1.36, 1.08, 0.8, 0.52]

    def pele(points):
        side = np.clip(points[:, 0] / 0.2 * 0.5 + 0.5, 0, 1)
        y, table, rest = points[:, 1], {}, np.ones(len(points))
        for k, mark in enumerate(limits):
            inside_ = np.clip((mark + 0.05 - y) / 0.1, 0, 1)
            below = np.clip((limits[k + 1] + 0.05 - y) / 0.1, 0, 1) if k + 1 < len(limits) else np.zeros(len(points))
            w = inside_ - below
            table['capaE%d' % (k + 1)], table['capaD%d' % (k + 1)] = w * (1 - side), w * side
            if k == 0: rest = 1 - inside_
        table['peito'] = rest
        return table

    before = len(pile.faces)
    casca(pile, grid, 0.014, lambda u, v: trim if trim and abs(v - 0.5) > 0.445 else tone, pele, False, lambda i, j: (i, j) not in gone, 55, dark, dark, (0, 0, -1))
    suja(pile, before, tone, dark, 0.6, seed, 0.3, 0.16)
    return grid


def gola_pele(pile, tones=('BorealFurDark', 'SteelGrayLight', 'BorealFur'), seed=4, r=0.2):
    random = sorte.Random(seed)
    for row, (rad, y, lean) in enumerate(((1.0, 1.51, 0.5), (0.86, 1.545, 0.9), (0.72, 1.57, 1.3))):
        count = 26 - row * 4
        for k in range(count):
            a = math.tau * (k + 0.5 * (row % 2)) / count
            if abs(math.degrees(a) % 360 - 180) > 148 and row == 0: continue
            c = vec(math.sin(a) * (r + 0.03) * rad * 1.12, y, math.cos(a) * r * rad * 0.94)
            out = unit(c * vec(1, 0, 1))
            tip = c + out * random.uniform(0.05, 0.075) + vec(0, random.uniform(-0.05, -0.02) + 0.012 * row, 0)
            pile.spike(c - out * 0.02, tip, 0.03, tones[random.randrange(3)], 'peito', 4, (0, 0.012, 0), 70, False, 2, 0.6, 0.1)
    return pile


def marechal(b, look='a'):
    p, g = b.par(look)
    placa_frente(p, aco, ouro, keel=0.03, point=0.05, half=(90, 90, 86, 48), flange=0.024)
    face = lambda x, y: torso(x * 30, 1.33 + y * 0.092, 0.022, keel=0.03)
    emblema(p, face, ouro, sombra, 'peito', 0.006)
    placa_frente(p, aco, ouro, back=True)
    alcas(p, couro, buckle=ouro)
    gola(p, aco, ouro)
    aros_cintura(p, aco, ouro, 3)
    saia(p, y1=0.68, flare=1.34)
    before = len(p.faces)
    tabardo(p, chest=False, low=(0.42, 0.5), seed=6, wide=0.12)
    cinto(p, couro, ouro, 1.08, 0.058, 0.036, drop=False)
    for q, e in lados:
        manga(p, b, e, low=0.6)
        tubo(p, b.at('braco' + e), b.at('antebraco' + e), [(0.32, 0.092, 0.094), (0.6, 0.09, 0.092), (0.86, 0.086, 0.088)], aco, 'braco' + e, 9, 0.011, edge=ouro, ridge=0.008)
        ombreira(p, b, e, aco, ouro, 4, 1.32, (88, 88), -44, 96, 0.0, 0.1, ouro, ridge=0.016)
        guarda_pescoco(p, b, e, aco, ouro, 1.2)
        cotoveleira(p, b, e, aco, ouro, 0.088)
        antebraco(p, b, e, aco, ouro, ridge=0.012)
        manopla(p, b, e, aco, ouro, cuff=1.35, point=0.04, knuckles=ouro)
        escarcelas(p, e, aco, ouro, 4, 1.08)
        calca(p, b, e, malha, sombra)
        coxote(p, b, e, aco, ouro, ridge=0.012)
        joelheira(p, b, e, aco, ouro, 0.07, 0.04)
        greva(p, b, e, aco, ouro, ridge=0.014)
        sapato(p, b, e, aco, ouro, 0.1, lames=5)
    manto(p, pano, panoescuro, ouro)
    before = len(p.faces)
    armete(p, g, aco, ouro)
    patina(p, before, sombra, (aco,), 1.05, 0.13, 4)
    nucleo(g, 1.3)
    juntas(b, g, True, (0.06, 0.0))
    arma_na_mao(b, look, lambda x, y: espada(x, y, 1.06, 0.037, 0.16, long_=0.13, pommel='gota', quillon=0.034, tip=0.17, notches=(4,)))
    x, y = Pile(), Pile()
    estandarte(x, y)
    b.pilha(look, 'haste').join(x.moved(np.eye(3), b.at('haste')))
    b.pilha(look, 'brilhohaste').join(y.moved(np.eye(3), b.at('haste')))


def condestavel(b, look='b'):
    p, g = b.par(look)
    negro, claro = sombra, ouro
    placa_frente(p, negro, claro, keel=0.026, point=0.04, flute=0.01, cols=15)
    placa_frente(p, negro, claro, back=True)
    alcas(p, couro, buckle=ouro)
    gola(p, negro, claro)
    aros_cintura(p, negro, claro, 3)
    saia(p, y1=0.62, flare=1.36, tones=(malha, 'LeadGray'))
    tabardo(p, 'CastleRoof', 'CastleRoofDark', ouro, chest=False, low=(0.4, 0.48), seed=16, wide=0.12)
    cinto(p, couro, ouro, 1.08, 0.06, 0.036, drop=False)
    for q, e in lados:
        manga(p, b, e, (malha, 'LeadGray'), low=0.96)
        ombreira(p, b, e, negro, claro, 4, 1.3, (84, 84), -40, 98, 0.0, 0.16, ouro, ridge=0.018)
        cotoveleira(p, b, e, negro, claro, 0.08, 0.05)
        antebraco(p, b, e, negro, claro, ridge=0.012)
        manopla(p, b, e, negro, claro, cuff=1.35, point=0.04, knuckles=ouro)
        escarcelas(p, e, negro, claro, 4, 1.08)
        calca(p, b, e, malha, 'LeadGray')
        coxote(p, b, e, negro, claro, ridge=0.012)
        joelheira(p, b, e, negro, claro, 0.066, 0.05)
        greva(p, b, e, negro, claro, ridge=0.014)
        sapato(p, b, e, negro, claro, 0.12, lames=5)
    manto(p, 'CastleRoof', 'CastleRoofDark', ouro, seed=8)
    gola_pele(p)
    armete(p, g, negro, claro, crest=False, wings=True)
    nucleo(g, 1.3)
    juntas(b, g, True, (0.04, 0.0))
    arma_na_mao(b, look, lambda x, y: espada(x, y, 1.02, 0.041, 0.17, 'SteelGrayLight', long_=0.13, pommel='disco', quillon=-0.03, tip=0.14, notches=(2, 5), seed=5))
    x, y = Pile(), Pile()
    estandarte(x, y, tone='CastleRoof', dark='CastleRoofDark')
    b.pilha(look, 'haste').join(x.moved(np.eye(3), b.at('haste')))
    b.pilha(look, 'brilhohaste').join(y.moved(np.eye(3), b.at('haste')))


def completo(looks='ab'):
    b = capitao()
    for look, make in zip('ab', (marechal, condestavel)):
        if look in looks: make(b, look)
    b.fecha().conta()
    return b


if __name__ == '__main__':
    looks = next((a[7:] for a in sys.argv if a.startswith('-looks=')), 'ab')
    b = completo(looks)
    for look in looks: giro('cap_' + look, aparencia(b, look), (18, 60, 125, 198), 1.6, 1.05)
    if '-sai' in sys.argv: b.finish()
