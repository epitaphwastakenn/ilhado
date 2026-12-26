from ZM_abismo_lugares import *
from ZONAS_kit import fence, assa
from ZM_entulho import cruzes, ourico, tronco_caido
import DEADZONE_base as base_

itens = {}
rochoso = [None]
crosta, cacho, espinho, lume = [ZM_molde.catalogo[q].crua for q in ('crosta', 'cacho', 'espinho', 'lume')]


def item(nome, alcance, peso, reto=False, vira=0):
    def liga(f):
        itens[nome] = (f, alcance, peso, reto, vira)
        return f
    return liga


def em_pedra(g, v, c):
    usar(rochoso[0], g, v, c)
    return rochoso[0]


def funde(camada, destino):
    if not len(camada.bm.faces): return
    novos = {}
    for f in camada.bm.faces:
        vs = []
        for v in f.verts:
            if v not in novos: novos[v] = destino.bm.verts.new(v.co)
            vs.append(novos[v])
        try: g = destino.bm.faces.new(vs)
        except ValueError: continue
        g.material_index = destino.slot(camada.slots[f.material_index])
        g.smooth = f.smooth


def pedra_castelo(k, g, v, c, desenha):
    b = K.bloco('entulho_%d' % len(K.blocos))
    desenha(b)
    for tag, camada in b.kits.items(): funde(camada, {'k': k, 'd': k, 'm': k, 'g': g, 'mg': g, 'v': v, 'mv': v, 'c': c, 'mc': c}[tag])


perfil_pedra = ((0.0, 1.3), (0.05, 1.04), (0.17, 0.8), (0.2, 0.87), (0.36, 0.6), (0.39, 0.67), (0.58, 0.4), (0.61, 0.45), (0.81, 0.21), (1.0, 0.025))


@peca
def estalagmite(p, rng, h=6.0, r=1.1, n=8, torta=0.1, cor='CavernRock', escura='CavernRockDark', clara='CavernRockLight', doente=0.0):
    gomo = [rng.uniform(0.78, 1.2) for _ in range(n)]
    dx, dz, giro = rng.uniform(-torta, torta) * h, rng.uniform(-torta, torta) * h, rng.uniform(-0.25, 0.25)
    linhas, m = [], len(perfil_pedra)
    for i, (t, f) in enumerate(perfil_pedra):
        t += rng.uniform(-0.012, 0.012) if 0 < i < m - 1 else 0
        linhas.append([(dx * t * t + math.cos(math.tau * s / n + giro * t * 3) * r * f * (gomo[s] * (1 - t * 0.5) + t * 0.5) * rng.uniform(0.95, 1.05), -0.25 + (h + 0.25) * (t + (rng.uniform(-0.012, 0.012) if 0 < i < m - 1 else 0)), dz * t * t + math.sin(math.tau * s / n + giro * t * 3) * r * f * (gomo[s] * (1 - t * 0.5) + t * 0.5) * rng.uniform(0.95, 1.05)) for s in range(n)])
    beira = [perfil_pedra[i + 1][1] > perfil_pedra[i][1] for i in range(m - 1)]
    p.aneis(linhas, lambda i, s: 'NadirCrust' if i * 0.14 < doente * gomo[s] else escura if beira[i] else clara if i and beira[i - 1] and gomo[s] > 0.9 else escura if gomo[s] < 0.86 else cor, (False, True))
    p.casco([q for l in (linhas[0], linhas[4]) for q in l])
    p.soltos = True


@peca
def cogumelo_seco(p, rng, h=3.4, r=1.5, cor='CavernRockLight', baixo='CavernRock', pe_='FungusStem'):
    n = 11
    torto = rng.uniform(-0.3, 0.3)
    p.aneis([[(torto * t * t + math.cos(math.tau * s / 8) * q, h * t - (0.2 if t == 0 else 0), math.sin(math.tau * s / 8) * q) for s in range(8)] for t, q in ((0, r * 0.3), (0.2, r * 0.2), (0.7, r * 0.15), (1.0, r * 0.2))], pe_, (False, True), liso=True)
    falha = -1
    for a, b, tinta in (((0.98, 0.0), (1.0, 0.1), cor), ((1.0, 0.1), (0.72, 0.36), cor), ((0.72, 0.36), (0.05, 0.5), cor), ((0.18, -0.02), (0.98, 0.0), baixo)):
        for s in range(n):
            if s == falha and b[0] >= 0.7: continue
            q = lambda e, k: (torto + math.cos(math.tau * (s + k) / n) * r * e[0], h + r * e[1] - 0.06 * r, math.sin(math.tau * (s + k) / n) * r * e[0])
            g = math.tau * (s + 0.5) / n
            para_frente(p, [q(a, 0), q(a, 1), q(b, 1), q(b, 0)], tinta, normal=(math.cos(g), 0.6, math.sin(g)) if tinta == cor else (0, -1, 0))
    p.casco([(torto * (y / h) + math.cos(math.tau * s / 6) * r * 0.24, y, math.sin(math.tau * s / 6) * r * 0.24) for s in range(6) for y in (0, h)])
    p.soltos = True


@peca
def tubo_quebrado(p, rng, comp=5.0, raio=0.42):
    for s, l in ((-1, comp * 0.42), (1, comp * 0.34)):
        a, b = Vector((0, 0.5, s * 0.7)), Vector((s * 0.12, 0.5 if s > 0 else 0.42, s * (0.7 + l)))
        p.cano([a, b], raio * 0.6, 'LumeBlueDeep' if s > 0 else 'NadirRed', 6, em='k' if s > 0 else 'g')
        p.cano([a, b], raio, 'Glass', 9, tampas=(False, False), em='v')
        for t in (0.12, 0.92):
            c = a.lerp(b, t)
            p.cano([c - Vector((0, 0, 0.1)), c + Vector((0, 0, 0.1))], raio * 1.2, 'SteelGrayDark', 9)
            p.bloco(c.x - 0.1, -0.1, c.z - 0.1, c.x + 0.1, c.y - raio * 0.9, c.z + 0.1, 'MetalPlateDark')
        p.casco([tuple(q + Vector((dx, dy, 0))) for q in (a, b) for dx in (-raio, raio) for dy in (-raio, raio)])
    for i in range(5): lasca(p, rng, (rng.uniform(-0.2, 0.2), 0.1, -0.6 + i * 0.12), (rng.uniform(-0.8, 0.8), 1, rng.uniform(-0.2, 0.9)), 0.1, rng.uniform(0.6, 1.3), brasa=1)
    p.soltos = True


@peca
def cavaleiro_caido(p, rng, cor='HollowSteelDark'):
    with p.frame(0, 0.2, 0.8, 0, -90): armadura_em(p, rng, 'solta', cor, 'AgedGoldDark', False, False, 'CastleBannerDark', faltam=('elmo',))
    elmo_em(p, (0.5, 0.13, -1.05), 1.0, cor, 'AgedGoldDark', False, False, (40, 70, 0))
    espada_em(p, (-0.7, 0.03, -0.4), (0.3, 0, 1), 1.0, (1, 0, 0.0), cor)
    p.soltos = True


@item('estalagmite_a', 1.3, 8, True)
def _(k, g, v, c):
    em_pedra(g, v, c)
    estalagmite(0, 0, 0, 0, seed=1, h=6.4, r=1.15, n=9, doente=0.12)
    estalagmite(1.0, 0, 0.5, 0, seed=2, h=2.6, r=0.6)
    spot('tronco', 0, 0, 0, 0, (0.9, 0, 0))


@item('estalagmite_b', 1.5, 6, True)
def _(k, g, v, c):
    em_pedra(g, v, c)
    estalagmite(0, 0, 0, 0, seed=3, h=9.4, r=1.35, n=9, doente=0.34)
    estalagmite(-1.1, 0, -0.6, 0, seed=4, h=3.4, r=0.7)
    estalagmite(0.9, 0, -1.0, 0, seed=5, h=1.8, r=0.5)
    spot('tronco', 0, 0, 0, 0, (1.0, 0, 0))


@item('estalagmite_c', 1.6, 6)
def _(k, g, v, c):
    em_pedra(g, v, c)
    for i, (x, z, h, r) in enumerate(((0, 0, 3.0, 0.7), (1.0, 0.3, 1.9, 0.5), (-0.8, 0.7, 1.4, 0.45), (0.2, -1.0, 2.2, 0.5))): estalagmite(x, 0, z, 0, seed=i + 6, h=h, r=r, n=6)


@item('pedras_a', 1.5, 6)
def _(k, g, v, c):
    k = em_pedra(g, v, c)
    for i, (x, z, r) in enumerate(((0, 0, 0.8), (1.0, 0.4, 0.45), (-0.8, 0.7, 0.36))): k.rock(x, r * 0.15, z, r, rocha_cores[i % 3], 300 + i)


@item('pedras_b', 2.3, 4)
def _(k, g, v, c):
    k = em_pedra(g, v, c)
    for i, (x, z, r) in enumerate(((0, 0, 1.4), (1.6, -0.5, 0.8), (-1.4, 0.8, 0.7), (0.4, 1.6, 0.5))): k.rock(x, r * 0.15, z, r, rocha_cores[(i + 1) % 3], 320 + i, True)


@item('lume_a', 1.6, 3)
def _(k, g, v, c):
    lume(0, -0.05, 0, 0, seed=21, h=2.8, n=9)
    spot('luz', 0, 1.6, 0.9, 12, (8, 1.8, 0.8), 'LumeCyan')


@item('lume_b', 1.0, 5)
def _(k, g, v, c): lume(0, -0.05, 0, 0, seed=22, h=1.4, n=7, cor='LumeCyan')


@item('espinho_a', 1.9, 5)
def _(k, g, v, c):
    espinho(0, -0.05, 0, 0, seed=23, h=5.0, n=6, r=0.55)
    crosta(1.1, 0, 0.8, 0, seed=24, r=1.0, n=9)
    spot('luz', 0, 1.8, 1.2, 35, (9, 2.2, 0.7), 'NadirRed')


@item('espinho_b', 1.4, 7)
def _(k, g, v, c): espinho(0, -0.05, 0, 0, seed=25, h=3.0, n=6, r=0.36)


@item('crosta', 2.1, 8)
def _(k, g, v, c):
    crosta(0, 0, 0, 0, seed=26, r=2.0, n=18, alto=0.24)
    cacho(0.5, 0, 0.3, 0, seed=27, h=0.9, n=5, base=False)


@item('cogumelo_a', 1.7, 5)
def _(k, g, v, c):
    cogumelo_seco(0, 0, 0, 0, seed=1, h=3.8, r=1.6)
    cogumelo_seco(1.2, 0, 0.8, 0, seed=2, h=1.5, r=0.7)


@item('cogumelo_b', 1.2, 5)
def _(k, g, v, c):
    cogumelo_seco(0, 0, 0, 0, seed=3, h=2.4, r=1.0)
    cogumelo_seco(-0.8, 0, 0.5, 0, seed=4, h=1.1, r=0.5)
    cogumelo_seco(0.6, 0, -0.7, 0, seed=5, h=0.8, r=0.4)


@item('capim', 1.2, 8)
def _(k, g, v, c): pedra_castelo(k, g, v, c, lambda b: (K.capim(b, 0, 0, 0, r=0.9, n=9, seed=3, alto=0.4, cores=('AshBark', 'CavernRockLight', 'CavernMossDark')), K.musgo(b, 0.3, 0.01, 0.2, r=0.9, seed=4, cores=('CavernMossDark', 'AshBark', 'CavernMossDark'), tufos=3)))


@item('ossada', 1.0, 2.4)
def _(k, g, v, c): P.esqueleto(0, 0, 0, 0, 3, roupa='LabWhite')


@item('ossada_b', 1.0, 1.8)
def _(k, g, v, c): P.esqueleto(0, 0, 0, 0, 4, pose='bracos', roupa='JumpOrange', capacete='MechaYellow')


@item('cavaleiro', 1.3, 2.4)
def _(k, g, v, c): cavaleiro_caido(0, 0, 0, 0, seed=1)


@item('barris', 1.4, 2.0)
def _(k, g, v, c):
    P.barril(0, -0.02, 0, 20, seed=1, cor='CastleRoof', faixa='Hazard', lados=10)
    P.barril(0.75, -0.02, 0.3, 80, seed=2, cor='CastleRoof', lados=10)
    P.barril(-0.5, 0.0, 0.9, 40, seed=3, cor='CastleRoof', deitado=True, lados=10)


@item('caixotes', 1.5, 1.8)
def _(k, g, v, c):
    P.caixote(0, -0.02, 0, 10, seed=1, s=0.95, texto='REINO')
    P.caixote(1.05, -0.02, 0.2, -16, seed=2, s=0.8, texto='FRÁGIL')
    poe('pedra_numerada', -1.0, 0, 0.3, 84, seed=3, n=3)


@item('abrigo', 2.7, 1.2)
def _(k, g, v, c): barraca(0, -0.02, 0, 0, 1, cor='CastleRoof')


@item('cova', 1.6, 1.4)
def _(k, g, v, c): cruzes(0, 0, 0, 0, 1, terra='CavernRockDark')


@item('ruina', 2.8, 2.2)
def _(k, g, v, c): pedra_castelo(k, g, v, c, lambda b: (K.muro(b, (2.4, -0.3), (-2.4, -0.3), -0.3, 3.0, 0.7, [], fora='castelo', dentro='castelo', ruina=[(0, 0.6), (0.3, 2.2), (0.55, 3.0), (0.8, 1.4), (1.0, 0.5)], seed=4), K.entulho(b, 1.2, 0, 1.1, r=1.0, n=6, seed=2)))


@item('arco', 2.8, 1.4)
def _(k, g, v, c): pedra_castelo(k, g, v, c, lambda b: K.muro(b, (2.3, 0.35), (-2.3, 0.35), -0.3, 4.4, 0.7, [(2.3, 1.7, -0.3, 3.0, 'portal')], fora='castelo', dentro='castelo', ruina=[(0, 1.4), (0.2, 3.6), (0.7, 4.4), (0.86, 2.2), (1.0, 0.8)], seed=6))


@item('estatua', 1.4, 1.4, True)
def _(k, g, v, c): pedra_castelo(k, g, v, c, lambda b: K.estatua(b, 0, -0.05, 0, 0, s=1.7, arma='espada', h_base=0.8, quebrada=True, capa=False))


@item('tubo', 2.7, 1.6)
def _(k, g, v, c): tubo_quebrado(0, 0, 0, 0, seed=1)


@item('ourico', 1.9, 0, True)
def _(k, g, v, c): ourico(0, -0.02, 0)


@item('trincheira', 3.2, 0, True)
def _(k, g, v, c): P.sacos_areia([(-2.8, -0.02, 0.2), (0.0, -0.02, 0.7), (2.8, -0.02, 0.2)], 1, fileiras=4)


@item('vigia', 2.0, 0, True)
def _(k, g, v, c): poe('torre_vigia', 0, 0, 0, 180, seed=2)


@item('estrada_poste', 0.7, -8, True, 1)
def _(k, g, v, c): poste_nadir(0, -0.02, 0, 0, seed=1)


@item('estrada_poste_aceso', 0.7, -5, True, 1)
def _(k, g, v, c): poste_nadir(0, -0.02, 0, 0, seed=2, aceso=True)


@item('estrada_placa', 0.9, -6, True, 1)
def _(k, g, v, c): P.placa(0, -0.02, 0, 0, texto='PERIGO\nVOLTE', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.16)


@item('estrada_malas', 1.1, -6)
def _(k, g, v, c):
    P.mala_leve(0, -0.01, 0, 20, cor='CastleBanner', seed=1)
    P.mala_leve(0.55, -0.01, 0.4, 70, cor='ClothNavy', seed=2)
    P.mala_leve(-0.5, -0.01, 0.35, 130, cor='Leather', seed=0)


@item('estrada_barreira', 1.9, -4, False, 1)
def _(k, g, v, c): P.barreira_concreto(0, -0.02, 0, 6, 1)


@item('estrada_marco', 1.0, -7, True, 1)
def _(k, g, v, c): marco_reino(0, 0, 0, 0, seed=1)


@item('estrada_cerca', 1.9, -6, True, 1)
def _(k, g, v, c): pedra_castelo(k, g, v, c, lambda b: K.muro(b, (1.7, 0.2), (-1.7, 0.2), -0.3, 1.1, 0.5, [], fora='castelo', dentro='castelo', ruina=[(0, 0.7), (0.4, 1.1), (0.7, 0.8), (1.0, 0.4)], seed=8))


@peca
def marco_reino(p, rng):
    p.prisma([(-0.36, -0.2), (0.36, -0.2), (0.3, 1.25), (0.0, 1.55), (-0.3, 1.25)], 'z', -0.16, 0.14, 'CastleStone')
    clausulas(p, 0, 0.84, 0.1465, 0.17, 'AgedGold', quais=(0,))
    p.torno([(0.05, 0.0), (0.07, 0.03), (0.04, 0.14), (0.05, 0.16)], 'AgedGoldDark', 7, (0, 1.5, 0))
    p.torno([(0.04, 1.64), (0.05, 1.72), (0.01, 1.84)], 'LumeCyan', 6, em='g')
    p.solido(-0.36, 0, -0.16, 0.36, 1.4, 0.14)
    p.soltos = True


def borda(k, g, v, c, qual):
    quebra = {'a': 0.0, 'b': 0.35, 'c': 0.15}[qual]
    fence(k, (-4.0, 0.0), (4.0, 0.0), quebra, {'a': 2, 'b': 9, 'c': 4}[qual])
    if qual == 'b': crosta(0.6, 0, 0.5, 0, seed=32, r=1.2, n=9)
    if qual == 'c': P.placa(0.4, -0.02, 0.5, 0, texto='ZONA MORTA', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.14)


def faz(qual):
    comeca('abismo')
    K.blocos.clear()
    Kit.pecas.clear()
    k, g, v, c = Kit('malha;peca'), Kit('brilho;peca'), Kit('vidro;peca'), Kit('cristal;peca')
    usar(k, g, v, c)
    rochoso[0] = Kit('rocha;peca')
    nome = qual[2:]
    if qual.startswith('b_'):
        borda(k, g, v, c, nome[-1])
        spot('entulho', 0, 0, 0, 0, (4.0, 1, 0), nome)
    else:
        f, alcance, peso, reto, vira = itens[nome]
        f(k, g, v, c)
        spot('entulho', 0, 0, 0, 0 if reto else 1, (alcance, peso, vira), nome)
    tri = sum(sum(len(f.verts) - 2 for f in q.bm.faces) for q in (k, g, v, c, rochoso[0]))
    assa(k, g, v, c)
    if len(rochoso[0].bm.faces): rochoso[0].bake(None)
    solids_to_objects()
    export('DEADZONE/abismo_' + qual)
    print('ITEM %-22s tri %5d solidos %d' % (qual, tri, len(Kit.solids)))


if __name__ == '__main__':
    opcoes = args()
    so = [a for a in opcoes if a in itens]
    for nome in itens:
        if so and nome not in so: continue
        faz('l_' + nome)
        if 'foto' in opcoes:
            r = max(2.2, itens[nome][1] * 1.7)
            abismo.fotografa('ent', [(nome, (r * 1.3, r * 0.9 + 0.8, r * 2.0), (0, r * 0.55, 0), 26)], (480, 400), inteiro=True)
    if not so:
        for q in 'abc': faz('b_cerca_' + q)
