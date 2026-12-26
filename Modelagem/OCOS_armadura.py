from OCOS_armas import *


def armadura():
    b = Oco('armadura_oca')
    for q, e in lados: b.bone('fralda' + e, (q * 0.09, 1.02, 0.0), 'quadril')
    b.corrente(('tabF1', 'tabF2'), [(0, 1.02, 0.16), (0, 0.79, 0.19)], 'quadril')
    b.corrente(('tabT1', 'tabT2'), [(0, 1.02, -0.15), (0, 0.79, -0.18)], 'quadril')
    b.corrente(('capa1', 'capa2', 'capa3'), [(0, 1.38, -0.18), (0, 1.12, -0.21), (0, 0.86, -0.23)], 'peito')
    b.corrente(('pluma1', 'pluma2'), [(0, 1.93, -0.17), (0, 1.8, -0.24)], 'cabeca')
    b.corrente(('elo1', 'elo2'), [(0.2, 1.03, 0.02), (0.22, 0.88, 0.02)], 'quadril')
    return b


def nucleo(glow, size=1.0):
    c = vec(0, 1.34, 0.0)
    glow.crystal(c + (0, -0.02, 0), c + (0, 0.17 * size, 0), 0.042 * size, luz, 'nucleo', 6, 0.3)
    glow.crystal(c + (0, 0.0, 0), c + (0, -0.12 * size, 0), 0.042 * size, 'LumeBlue', 'nucleo', 6, 0.3)


def arma_na_mao(b, look, make):
    pile, edge = Pile(), Pile()
    make(pile, edge)
    at = b.at('arma')
    b.pilha(look, 'arma').join(pile.moved(np.eye(3), at))
    b.pilha(look, 'fio').join(edge.moved(np.eye(3), at))


def escudo_no_braco(b, look, make):
    whole, broken = Pile(), Pile()
    make(whole, broken)
    at = b.at('escudo')
    b.pilha(look, 'escudo').join(whole.moved(de_lado, at))
    b.pilha(look, 'escudoq').join(broken.moved(de_lado, at))


def juntas(b, g, neck=True, elbow=(0.1, 0.0), wrist=False, knee=False, seed=1):
    if neck: tendao(g, vec(0, 1.5, 0), vec(0, 1.68, 0.01), 'peito', 'cabeca', 4, 0.055, 0.006, seed)
    for q, e in lados:
        a, c, h = b.at('braco' + e), b.at('antebraco' + e), b.at('mao' + e)
        if elbow: tendao(g, mix(a, c, 1 - elbow[0] * 2.2), mix(c, h, 0.22 + elbow[1]), 'braco' + e, 'antebraco' + e, 3, 0.026, 0.0055, seed + 3)
        if wrist: tendao(g, mix(c, h, 0.74), mix(c, h, 1.12), 'antebraco' + e, 'mao' + e, 3, 0.02, 0.005, seed + 5)
        if knee: tendao(g, mix(b.at('coxa' + e), b.at('canela' + e), 0.8), mix(b.at('canela' + e), b.at('pe' + e), 0.2), 'coxa' + e, 'canela' + e, 3, 0.03, 0.0055, seed + 7)


def cruzado(b, look='a'):
    p, g = b.par(look)
    placa_frente(p, aco, sombra, rim=False)
    placa_frente(p, aco, sombra, back=True, rim=False)
    gola(p, aco, ouro)
    saia(p, y1=0.66, flare=1.34)
    before = len(p.faces)
    tabardo(p)
    patina(p, before, panoescuro, (pano,), 1.0, 0.16, 5)
    cinto(p, couro, latao, 1.075, 0.052, 0.03)
    for q, e in lados:
        manga(p, b, e)
        ombreira(p, b, e, aco, ouro, 2, 1.0, (66, 66), -30, 62)
        cotoveleira(p, b, e, aco, ouro, 0.0)
        antebraco(p, b, e, aco, sombra, couro)
        manopla(p, b, e, aco, ouro)
        calca(p, b, e, malha, sombra)
        joelheira(p, b, e, aco, ouro, 0.0)
        greva(p, b, e, aco, sombra, (-128, 128), straps=couro)
        sapato(p, b, e, malha, sombra, 0.03, lames=3)
    before = len(p.faces)
    spot = elmo_grande(p, g)
    riscos(p, before, [(spot(-62, 0.12), spot(-34, 0.29)), (spot(-70, 0.13), spot(-46, 0.26)), (spot(80, 0.05), spot(118, 0.16)), (spot(150, 0.24), spot(172, 0.08))], brilhoso, (aco,))
    patina(p, before, sombra, (aco,), 1.05, 0.13, 8, lambda q: 2.2 * np.maximum(0, 0.03 - (q[:, 1] - base)))
    nucleo(g)
    juntas(b, g)
    arma_na_mao(b, look, lambda x, y: espada(x, y))
    escudo_no_braco(b, look, triangular)


def legionario(b, look='b'):
    p, g = b.par(look)
    saia(p, y1=0.74, flare=1.22, tones=(panoescuro, pano), rows=5, jag=0.0)
    for back in (False, True):
        for k in range(6):
            y0 = 1.075 + 0.058 * k
            grid = [[torso((180 if back else 0) + v * (90 - (22 if k == 5 else 6 if k == 4 else 0)), y, 0.018 + 0.006 * (1 - i) + 0.002 * k) for v in np.linspace(-1, 1, 11)] for i, y in enumerate((y0, y0 + 0.066))]
            casca(p, grid, 0.011, 'SteelGrayLight' if k % 2 else aco, 'peito' if k > 1 else 'tronco', False, None, 40, breu, sombra)
            for v in (-0.12, 0.12): rebite(p, torso((180 if back else 0) + v * 90, y0 + 0.034, 0.024 + 0.002 * k), torso((180 if back else 0) + v * 90, y0 + 0.034, 1) - torso((180 if back else 0) + v * 90, y0 + 0.034), 0.012, latao, 'peito' if k > 1 else 'tronco', 4)
    tiras_ombro(p, aco, sombra)
    lenco(p, pano, panoescuro)
    cinto(p, couro, latao, 1.07, 0.06, 0.028, drop=False)
    for k in range(9):
        a = -84 + 21 * k
        bone = 'tabF1' if abs(a) < 40 else 'fraldaE' if a < 0 else 'fraldaD'
        top_, low_ = corte(a, 0.2, 0.17, 0.15, 2.2) + vec(0, 1.04, 0), corte(a, 0.25, 0.222, 0.19, 2.2) + vec(0, 0.735 - 0.02 * (k % 2), 0)
        strap(p, [top_, mix(top_, low_, 0.5) + unit(top_ * vec(1, 0, 1)) * 0.006, low_], 0.052, couro if k % 2 else courovelho, bone, 0.012, lambda q: vec(q[0], 0, q[2]))
        for t in (0.3, 0.62): rebite(p, mix(top_, low_, t) + unit(top_ * vec(1, 0, 1)) * 0.013, top_ * vec(1, 0, 1), 0.0135, latao, bone, 4)
        c = low_ + unit(low_ * vec(1, 0, 1)) * 0.004
        p.slab([(-0.028, 0.02), (0.028, 0.02), (0.022, -0.02), (0, -0.036), (-0.022, -0.02)], 0.016, latao, bone, facing(low_ * vec(1, 0, 1)), c, 0.2)
    for q, e in lados:
        manga(p, b, e, (panoescuro, pano), 0.5)
        ombreira(p, b, e, aco, latao, 4, 1.04, (70, 70), -40, 84, tones=(aco, 'SteelGrayLight'))
        manopla(p, b, e, couro, latao, hour=False)
        antebraco(p, b, e, latao, bronze, couro)
        calca(p, b, e, panoescuro, None, False, 0.92)
        greva(p, b, e, latao, bronze, (-140, 140), straps=couro, ridge=0.014)
        joelheira(p, b, e, latao, bronze, 0.0, size=0.92)
        sapato(p, b, e, couro, courovelho, 0.0, lames=3)
    before = len(p.faces)
    barbuta(p, g, latao, bronze, crest=False, plume=(pano, panoescuro))
    patina(p, before, zinabre, (latao,), 0.92, 0.15, 4, lambda q: 0.6 * np.maximum(0, (q[:, 1] - base - 0.24) / 0.12))
    patina(p, before, 'BrassDark', (latao,), 1.0, 0.09, 14)
    nucleo(g)
    juntas(b, g, True, (0.26, 0.04), True)
    arma_na_mao(b, look, gladio)
    escudo_no_braco(b, look, torre)


def gotico(b, look='c'):
    p, g = b.par(look)
    negro, fio_ = sombra, aco
    placa_frente(p, negro, fio_, flute=0.011, keel=0.02, point=0.05, cols=17, rows=8)
    placa_frente(p, negro, fio_, back=True, flute=0.009, cols=13, rows=7)
    alcas(p, couro, buckle=ouro)
    gola(p, negro, fio_)
    aros_cintura(p, negro, fio_, 3)
    saia(p, y1=0.72, flare=1.3, tones=(malha, 'LeadGray'))
    cinto(p, pano, ouro, 1.08, 0.05, 0.034, 0.012, drop=True)
    for q, e in lados:
        manga(p, b, e, (malha, 'LeadGray'), low=0.62)
        antebraco(p, b, e, negro, fio_, ridge=0.012)
        cotoveleira(p, b, e, negro, fio_, 0.082, 0.0)
        manopla(p, b, e, negro, fio_, cuff=1.25, point=0.035, knuckles=ouro)
        escarcelas(p, e, negro, fio_, 3)
        calca(p, b, e, malha, 'LeadGray')
        coxote(p, b, e, negro, fio_, ridge=0.012)
        joelheira(p, b, e, negro, fio_, 0.066)
        greva(p, b, e, negro, fio_, ridge=0.012)
        sapato(p, b, e, negro, fio_, 0.12, lames=5)
        tubo(p, b.at('braco' + e), b.at('antebraco' + e), [(0.32, 0.09, 0.092), (0.6, 0.088, 0.09), (0.86, 0.084, 0.086)], negro, 'braco' + e, 9, 0.011, edge=fio_, ridge=0.008)
    ombreira(p, b, 'E', negro, fio_, 4, 1.26, (88, 86), -44, 96, 0.0, 0.0, ouro, ridge=0.014)
    guarda_pescoco(p, b, 'E', negro, fio_, 1.15)
    ombreira(p, b, 'D', negro, fio_, 4, 1.06, (76, 82), -36, 96, ridge=0.012, rivets=ouro)
    before = len(p.faces)
    salada(p, g, negro, fio_)
    dome = lambda a, y: topo(corte(a, 0.166, 0.196, 0.18) + vec(0, y, 0))
    riscos(p, before, [(dome(-60, 0.24), dome(-30, 0.33)), (dome(-70, 0.23), dome(-44, 0.31)), (dome(100, 0.14), dome(130, 0.24)), (dome(110, 0.13), dome(138, 0.21))], fio_, (negro,), 0.0045)
    capa(p, ('capa1', 'capa2', 'capa3'), pano, panoescuro, None, 1.5, 0.74, (0.15, 0.24), 8, 0.12, 9, 0.04)
    nucleo(g)
    juntas(b, g, True, (0.1, 0.0))
    arma_na_mao(b, look, lambda x, y: espada(x, y, 0.88, 0.03, 0.135, long_=0.05, pommel='gota', quillon=0.022, trim=ouro))
    escudo_no_braco(b, look, gota)


def remendado(b, look='d'):
    p, g = b.par(look)
    cobre, velho = 'CopperWorn', bronze
    hole = {(3, 10), (4, 10), (4, 9), (5, 10), (4, 11), (5, 11), (3, 11), (5, 9)}
    placa_frente(p, cobre, velho, hole=hole, keel=0.02)
    before = 0
    placa_frente(p, aco, sombra, back=True)
    patina(p, 0, sombra, (aco,), 0.9, 0.16, 21)
    alcas(p, couro)
    gola(p, sombra, malha, lames=1)
    saia(p, y1=0.6, flare=1.36, torn=4)
    cinto(p, courovelho, bronze, 1.08, 0.055, 0.03, -0.014)
    cristais(p, g, (0.115, 1.35, 0.17), (0.5, 0.42, 0.9), 0.17, 'peito', 5, 7)
    for q, e in lados: manga(p, b, e, torn=6 if e == 'D' else 0, low=1.06 if e == 'D' else 0.92)
    ombreira(p, b, 'E', aco, ourovelho, 4, 1.3, (92, 88), -46, 98, ridge=0.014)
    guarda_pescoco(p, b, 'E', aco, ourovelho, 1.2)
    ombreira(p, b, 'D', couro, courovelho, 3, 0.94, (58, 58), -24, 72, rivets=bronze)
    cotoveleira(p, b, 'E', aco, ourovelho, 0.08)
    antebraco(p, b, 'E', aco, sombra, couro)
    manopla(p, b, 'E', aco, ourovelho)
    antebraco(p, b, 'D', couro, courovelho, courovelho, ridge=0)
    manopla(p, b, 'D', couro, courovelho, hour=False)
    calca(p, b, 'E', malha, sombra)
    calca(p, b, 'D', courovelho, None)
    coxote(p, b, 'D', cobre, velho)
    joelheira(p, b, 'D', cobre, velho, 0.056)
    greva(p, b, 'D', cobre, velho, (-120, 120), straps=courovelho)
    joelheira(p, b, 'E', aco, sombra, 0.0, 0.05)
    greva(p, b, 'E', aco, sombra, None)
    sapato(p, b, 'E', aco, sombra, 0.06)
    sapato(p, b, 'D', couro, courovelho, 0.0, lames=3)
    before = len(p.faces)
    nasal(p, g, aco, ourovelho, True)
    patina(p, 0, zinabre, (cobre, velho), 0.42, 0.14, 3)
    patina(p, 0, 'VerdigrisDark', (zinabre,), 0.5, 0.08, 6)
    patina(p, 0, ferrugem, (aco,), 1.02, 0.12, 11)
    cristais(p, g, (-0.29, 1.585, -0.03), (-0.5, 0.9, -0.2), 0.12, 'ombreiraE', 9, 5)
    corrente_solta(p, [(0.19, 1.05, 0.04), (0.215, 0.95, 0.05), (0.22, 0.84, 0.03), (0.222, 0.76, 0.03)], ('quadril', 'elo1', 'elo2'), sombra, 7)
    nucleo(g, 1.2)
    juntas(b, g, True, (0.05, 0.02), True, True)
    arma_na_mao(b, look, lambda x, y: espada(x, y, 0.76, 0.036, 0.1, trim=bronze, pommel='disco', notches=(2, 4, 7), seed=9))
    escudo_no_braco(b, look, redondo)


def completa(looks='abcd'):
    b = armadura()
    for look, make in zip('abcd', (cruzado, legionario, gotico, remendado)):
        if look in looks: make(b, look)
    b.fecha().conta()
    return b


if __name__ == '__main__':
    looks = next((a[7:] for a in sys.argv if a.startswith('-looks=')), 'abcd')
    b = completa(looks)
    for look in looks: giro('arm_' + look, aparencia(b, look), (18, 60, 125, 198), 1.5, 1.0)
    if '-gruta' in sys.argv:
        for look in looks: giro('arm_%s_gruta' % look, aparencia(b, look), (18, 60, 125, 198), 1.5, 1.0, mood='gruta')
    if '-sai' in sys.argv: b.finish()
