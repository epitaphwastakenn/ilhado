from OCOS_lanceiro import *


def arqueiro():
    b = Oco('arqueiro_oco')
    for q, e in lados: b.bone('fralda' + e, (q * 0.09, 1.02, 0.0), 'quadril')
    b.corrente(('tabF1', 'tabF2'), [(0, 1.02, 0.16), (0, 0.79, 0.19)], 'quadril')
    b.corrente(('tabT1', 'tabT2'), [(0, 1.02, -0.15), (0, 0.79, -0.18)], 'quadril')
    b.corrente(('capa1', 'capa2', 'capa3'), [(0, 1.38, -0.18), (0, 1.12, -0.21), (0, 0.86, -0.23)], 'peito')
    b.corrente(('pluma1', 'pluma2'), [(0.02, 1.88, -0.26), (0.03, 1.74, -0.285)], 'cabeca')
    b.corrente(('elo1', 'elo2'), [(0.2, 1.03, 0.02), (0.22, 0.88, 0.02)], 'quadril')
    b.bone('arco', b.punho('E'), 'maoE')
    b.bone('arcoC', b.punho('E') + (0, 0, 0.05), 'arco')
    b.bone('arcoB', b.punho('E') + (0, 0, -0.05), 'arco')
    b.bone('corda', b.punho('E') + (0, 0.17, 0), 'arco')
    b.bone('flecha', b.punho('D'), 'maoD')
    b.bone('besta', b.punho('D'), 'maoD')
    b.bone('ramoE', b.punho('D') + (-0.03, 0.045, 0.47), 'besta')
    b.bone('ramoD', b.punho('D') + (0.03, 0.045, 0.47), 'besta')
    b.bone('fiobesta', b.punho('D') + (0, 0.066, 0.33), 'besta')
    b.bone('virote', b.punho('D') + (0, 0.066, 0.33), 'besta')
    return b


def acolchoado(pile, tone, dark, y1=0.62, trim=None, sleeves=None):
    for back in (False, True):
        grid = []
        for i, y in enumerate((1.05, 1.13, 1.22, 1.32, 1.41, 1.47, 1.515)):
            half = (92, 92, 92, 90, 80, 64, 50)[i]
            grid.append([torso((180 if back else 0) + v * half, y - (0.03 * (1 - abs(v)) if i == 6 else 0), 0.012 + 0.009 * (j % 2)) for j, v in enumerate(np.linspace(-1, 1, 17))])
        casca(pile, grid, 0.014, lambda u, v: tone if int(v * 16) % 4 < 2 else dark, 'peito', False, None, 24, breu, trim or dark)
    grid = []
    for i, t in enumerate(np.linspace(0, 1, 5)):
        grid.append([corte((a + 180) % 360 - 180, (0.178 + 0.008 * (j % 2)) * (1 + 0.36 * t), (0.144 + 0.008 * (j % 2)) * (1 + 0.42 * t), (0.13 + 0.008 * (j % 2)) * (1 + 0.42 * t), 2.2) + vec(0, 1.07 + (y1 - 1.07) * t + (0.014 * (j % 2) if i == 4 else 0), 0) for j, a in enumerate(np.linspace(0, 360, 25)[:-1])])

    def pele(points):
        d = np.clip(points[:, 0] / 0.07 * 0.5 + 0.5, 0, 1)
        up = np.clip((1.07 - points[:, 1]) / 0.12, 0, 1)
        return {'quadril': 1 - up, 'fraldaE': up * (1 - d), 'fraldaD': up * d}

    casca(pile, grid, 0.014, lambda u, v: tone if int(v * 24) % 4 < 2 else dark, pele, True, lambda i, j: not (i > 0 and j in (0, 23)), 24, breu, trim or dark)
    return pile


def manga_acolchoada(pile, b, e, tone, dark, low=1.0, bone='braco'):
    a, c = b.at('braco' + e), b.at('antebraco' + e)
    tubo(pile, a, c, [(-0.1, 0.06, 0.066), (0.08, 0.088, 0.092), (0.24, 0.082, 0.085), (0.4, 0.092, 0.095), (0.56, 0.082, 0.085), (0.72, 0.09, 0.093), (0.86, 0.078, 0.081), (low, 0.082, 0.085)], lambda u, v: tone if int(u * 7) % 2 else dark, bone + e, 10, 0.012, smooth_=24)


def no_arco(b, look, two=False):
    pile, glow = b.par(look)
    p, g = Pile(), Pile()
    arco(p, g)
    b.pilha(look, 'arma').join(p.moved(np.eye(3), b.punho('E')))
    b.pilha(look, 'fio').join(g.moved(np.eye(3), b.punho('E')))
    p, g = Pile(), Pile()
    flecha(p, g)
    b.pilha(look, 'arma').join(p.moved(np.eye(3), b.at('flecha')))
    b.pilha(look, 'fio').join(g.moved(np.eye(3), b.at('flecha')))


def renomeia(pile, table):
    pile.skins = {table.get(k, k): v for k, v in pile.skins.items()}
    return pile


def batedor(b, look='a'):
    p, g = b.par(look)
    lona, escura, verde, verdes = 'DiverCanvas', 'DiverCanvasDark', 'CavernMossDark', 'TrinitDark'
    acolchoado(p, lona, escura, 0.7, couro)
    cinto(p, couro, latao, 1.075, 0.055, 0.034)
    for q, e in lados:
        manga_acolchoada(p, b, e, lona, escura)
        antebraco(p, b, e, couro, courovelho, courovelho, ridge=0)
        manopla(p, b, e, couro, bronze, hour=False)
        calca(p, b, e, 'DeepBlue', None, True)
        greva(p, b, e, couro, courovelho, (-140, 140), straps=courovelho, ridge=0)
        sapato(p, b, e, couro, courovelho, 0.01, lames=2)
    joelheira(p, b, 'E', aco, sombra, 0.0)
    ombreira(p, b, 'E', aco, ouro, 4, 1.12, (76, 76), -38, 94, ridge=0.01)
    ombreira(p, b, 'D', couro, courovelho, 2, 0.94, (56, 56), -24, 50, rivets=bronze)
    capa(p, ('capa1', 'capa2', 'capa3'), verde, verdes, None, 1.5, 0.66, (0.17, 0.27), 4, 0.1, 10)
    aljava(p, g, center=(0.1, 1.27, -0.27))
    capuz(p, g, verde, verdes, ouro)
    p.block((-0.19, 0.99, 0.03), (0.05, 0.11, 0.09), courovelho, 'fraldaE', 0.012)
    p.block((-0.215, 1.02, 0.03), (0.02, 0.045, 0.096), couro, 'fraldaE', 0.006)
    nucleo(g)
    juntas(b, g, True, (0.02, 0.02), True)
    no_arco(b, look)


def vigia(b, look='b'):
    p, g = b.par(look)
    placa_frente(p, aco, sombra, rim=False)
    placa_frente(p, aco, sombra, back=True, rim=False)
    gola(p, aco, latao, lames=1)
    saia(p, y1=0.72, flare=1.28)
    before = len(p.faces)
    tabardo(p, low=(0.6, 0.62), seed=12)
    patina(p, before, panoescuro, (pano,), 0.9, 0.16, 7)
    cinto(p, couro, latao, 1.075, 0.052, 0.03)
    for q, e in lados:
        manga(p, b, e, low=0.94)
        ombreira(p, b, e, aco, latao, 3, 0.98, (62, 62), -28, 74)
        antebraco(p, b, e, couro, courovelho, courovelho, ridge=0)
        manopla(p, b, e, couro, latao, hour=False)
        calca(p, b, e, malha, sombra)
        joelheira(p, b, e, aco, latao, 0.0)
        greva(p, b, e, couro, courovelho, (-140, 140), straps=courovelho, ridge=0)
        sapato(p, b, e, couro, courovelho, 0.02, lames=2)
    aljava(p, g, center=(0.1, 1.27, -0.24), tone=courovelho)
    before = len(p.faces)
    barbuta(p, g, aco, sombra, crest=True)
    patina(p, before, sombra, (aco,), 1.0, 0.13, 4)
    nucleo(g)
    juntas(b, g, True, (0.05, 0.02), True)
    no_arco(b, look)


def besteiro(b, look='c'):
    p, g = b.par(look)
    for back in (False, True):
        grid = [[torso((180 if back else 0) + v * (90, 90, 90, 88, 78, 52)[i], y - (0.03 * (1 - abs(v)) if i == 5 else 0), 0.014) for v in np.linspace(-1, 1, 11)] for i, y in enumerate((1.03, 1.13, 1.24, 1.35, 1.44, 1.515))]
        casca(p, grid, 0.014, lambda u, v: panoescuro if int(u * 5) % 2 else pano, 'peito', False, None, 40, breu, courovelho)
        for i, y in enumerate((1.08, 1.19, 1.3, 1.4)):
            for k in range(7):
                v = (k - 3) / 3.4
                spot = torso((180 if back else 0) + v * 86, y, 0.016)
                rebite(p, spot, spot * vec(1, 0, 1), 0.0105, latao, 'peito', 4)
    alcas(p, couro)
    gola(p, aco, sombra, lames=1)
    saia(p, y1=0.72, flare=1.26)
    cinto(p, couro, latao, 1.05, 0.055, 0.032)
    for q, e in lados:
        manga(p, b, e, low=0.92)
        ombreira(p, b, e, aco, sombra, 2, 1.0, (62, 62), -28, 56)
        antebraco(p, b, e, aco, sombra, couro)
        manopla(p, b, e, aco, sombra)
        calca(p, b, e, panoescuro, None, True)
        joelheira(p, b, e, aco, sombra, 0.0)
        greva(p, b, e, aco, sombra, (-120, 120), straps=couro)
        sapato(p, b, e, couro, courovelho, 0.02, lames=2)
    before = len(p.faces)
    chapeu(p, g, aco, latao, 6, 0.285)
    patina(p, before, sombra, (aco,), 0.95, 0.13, 8)
    whole, broken = Pile(), Pile()
    spot = torre(whole, broken, (panoescuro, pano), latao, ouro, 5, 0.25, 0.4)
    p.join(broken.moved(euler(8, 180, 5), vec(0, 1.24, -0.235), 'peito'))
    for k in range(5): p.tube([(0.2 + 0.012 * (k % 2), 0.86, 0.02 + 0.022 * k - 0.05), (0.205 + 0.012 * (k % 2), 1.07, 0.02 + 0.022 * k - 0.05)], [0.0075, 0.0075], 'GhostWood' if k % 2 else pano, 'fraldaD', 4)
    p.block((0.205, 0.95, 0.01), (0.045, 0.16, 0.125), courovelho, 'fraldaD', 0.012)
    nucleo(g)
    juntas(b, g, True, (0.05, 0.02))
    p, g = Pile(), Pile()
    besta(p, g, g)
    table = {'arma': 'besta', 'arcoB': 'ramoE', 'arcoC': 'ramoD', 'corda': 'fiobesta'}
    b.pilha(look, 'arma').join(renomeia(p.moved(np.eye(3), b.punho('D')), table))
    b.pilha(look, 'fio').join(renomeia(g.moved(np.eye(3), b.punho('D')), table))
    p, g = Pile(), Pile()
    virote(p, g, 'virote')
    b.pilha(look, 'arma').join(p.moved(np.eye(3), b.at('virote')))
    b.pilha(look, 'fio').join(g.moved(np.eye(3), b.at('virote')))


def completo(looks='abc'):
    b = arqueiro()
    for look, make in zip('abc', (batedor, vigia, besteiro)):
        if look in looks: make(b, look)
    b.fecha().conta()
    return b


if __name__ == '__main__':
    looks = next((a[7:] for a in sys.argv if a.startswith('-looks=')), 'abc')
    b = completo(looks)
    for look in looks: giro('arq_' + look, aparencia(b, look, None, ()), (18, 60, 125, 198), 1.5, 1.0)
    if '-sai' in sys.argv: b.finish()
