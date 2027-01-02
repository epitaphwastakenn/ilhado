from LUGAR_tundra_vale_kit import *

topo = 12.0
chuteLinha = [(27.0, -32.5), (31.0, -24.5), (36.6, -16.0), (37.8, -7.0), (35.4, 0.0), (33.6, 6.5), (33.4, 13.0)]
beco1 = [(-10.4, 0.05, 0.6), (-15.6, 2.0, -5.6), (-19.6, 4.6, -11.4)]
beco2 = [(-19.4, 4.6, -16.4), (-22.4, 6.2, -20.8), (-26.8, 8.0, -24.6)]
beco3 = [(-26.8, 8.0, -28.4), (-21.0, 9.9, -32.6), (-13.4, 12.0, -37.0)]
patios = [(-13.0, 25.0, -44.0, -33.0, topo, 7.0), (-34.6, -20.4, -20.0, -6.8, 4.6, 4.2), (-38.4, -26.6, -33.4, -23.2, 8.0, 3.6), (11.0, 29.0, -3.6, 12.0, 0.0, 4.0)]


def suaves(pts, k=6): return [tuple(q) for q in OFICINA_acervo_tundra_vale.suaveFina([(x, 0, z) for x, z in pts], k)]


def chute():
    p = [Vector(q) for q in suaves(chuteLinha)]
    comp = [0.0]
    for a, b in zip(p, p[1:]): comp.append(comp[-1] + (b - a).length)
    L = comp[-1]
    for q, s in zip(p, comp):
        t = s / L
        k = 0.84
        q.y = 0.08 + (topo + 0.03 - 0.08) * (1 - t / k * (1 - 0.12 * (1 - t / k)) if t < k else 0.0)
    for i in range(2, len(p) - 1): p[i].y = (p[i - 1].y + p[i].y * 2 + p[i + 1].y) / 4
    return p, comp


chutePts, chuteComp = chute()
chuteChao = [(q.x, q.y - 0.04 - 0.28 * min(1.0, s / 2.5, (chuteComp[-1] - s) / 2.5), q.z) for q, s in zip(chutePts, chuteComp)]


def perto_fita(pts, x, z):
    menor = (99.0, 0.0)
    for (x0, y0, z0), (x1, y1, z1) in zip(pts, pts[1:]):
        dx, dz = x1 - x0, z1 - z0
        k = min(1, max(0, ((x - x0) * dx + (z - z0) * dz) / max(1e-6, dx * dx + dz * dz)))
        d = math.hypot(x - x0 - dx * k, z - z0 - dz * k)
        if d < menor[0]: menor = (d, y0 + (y1 - y0) * k)
    return menor


def encosta_nua(x, z):
    s, r = macio_((2.0 - z) / 33.0), math.hypot(x, z)
    f = 1 - macio_((r - 45.0) / 13.0)
    fora = min(1.0, max(0.0, abs(x - 1.0) - 13.0) / 6.0)
    return topo * s * f + s * f * fora * (0.9 * ruido(x * 0.13, z * 0.13, 3.1) + 0.3 * ruido(x * 0.37, z * 0.37, 1.1))


def forma_do_morro(x, z):
    h = encosta_nua(x, z)
    for pts, meia, borda in ((beco1, 1.6, 4.6), (beco2, 1.6, 4.6), (beco3, 1.6, 4.6)):
        d, y = perto_fita(pts, x, z)
        w = 1 - macio_((d - meia) / borda)
        h = h * (1 - w) + y * w
    for x0, x1, z0, z1, y, borda in patios:
        d = math.hypot(max(0, x0 - x, x - x1), max(0, z0 - z, z - z1))
        w = 1 - macio_(d / borda)
        h = h * (1 - w) + y * w
    d, y = perto_fita(chuteChao, x, z)
    w = 1 - macio_((d - 2.6) / 4.0)
    return h * (1 - w) + y * w


alturas = {}


def M(x, z):
    i, j = math.floor(x * 2), math.floor(z * 2)
    u, v = x * 2 - i, z * 2 - j
    q = []
    for a, b in ((i, j), (i + 1, j), (i, j + 1), (i + 1, j + 1)):
        if (a, b) not in alturas: alturas[a, b] = forma_do_morro(a / 2, b / 2)
        q.append(alturas[a, b])
    return (q[0] * (1 - u) + q[1] * u) * (1 - v) + (q[2] * (1 - u) + q[3] * u) * v


def chamine_pedra(c, x, z, y0, y1, w=0.55):
    c.solido(x - w, x + w, z - w, z + w, y0, y1, 'StoneBlockDark')
    c.solido(x - w - 0.12, x + w + 0.12, z - w - 0.12, z + w + 0.12, y1, y1 + 0.2, 'CastleStoneDark')
    depois(c, lambda b: b.marca('fumaca', '', x, y1 + 0.3, z, 0, 0.5, 6))


def hotel(o):
    c = o.corpo('hotel', -27, 15, 0, fora=[(1.0, 'vl_pedra'), (3.6, 'vl_reboco'), (None, 'vl_tabua')], te=0.4, moderno=True, madeira=True, cor_soco='StoneBlockDark')
    sag = c.sala('saguao', -6, 6, -7, 7, 0.2, 6.6, piso='tabuao', parede='vl_saguao', teto='PlankLight', vigas='x')
    gal = c.sala('galeria', -6, 6, -7, -3.4, 3.8, 3.0, piso='tabuao', parede='vl_quente', dentro=True, laje=0.3, teto='PlankLight', cobre=0)
    c.solido(-6, 6, -7, -3.4, 3.5, 3.8, 'WoodDark')
    for x in (-1.4, 5.86): c.solido(x - 0.14, x + 0.14, -3.7, -3.42, 0.2, 3.5, 'WoodDark')
    alt = c.sala('sala_alta', -6, 6, -7, 0.0, 7.3, 3.2, piso='tabuao', parede='vl_saguao', teto='PlankLight', vigas='x', cobre=0.2)
    sui = c.sala('suite', -6, 6, 0.4, 7, 7.3, 3.2, piso='tabuao', parede='vl_quarto', teto='PlankLight', vigas='x', cobre=0.2)
    ves = c.sala('vestibulo', -2.4, 2.4, 7.4, 10.2, 0.2, 2.9, piso='tijoleira', parede='vl_lambri', teto='PlankLight', cobre=0.4)
    jog = c.sala('jogos', -16, -6.4, -7, 5.2, 0.2, 3.1, piso='tabuao', parede='vl_quente', teto='PlankLight', vigas='z')
    res = c.sala('restaurante', 6.4, 16, -2.4, 5.2, 0.2, 3.1, piso='tabuao', parede='vl_quente', teto='PlankLight', vigas='z')
    coz = c.sala('cozinha', 6.4, 16, -7, -2.8, 0.2, 3.1, piso='tijoleira', parede='duas_azulejo', teto='PlasterWhite')
    pis = c.sala('piscina', -16, -2, -15, -7.4, 0.2, 3.4, piso='vl_piscina', parede='duas_azulejo', teto='PlankLight', vigas='z', fundo=2.0, cobre=0.4)
    c.vazio(-13.2, -5.0, -13.6, -9.4, -1.15, 0.2)
    for i, y in enumerate((-0.18, -0.55, -0.88)): c.solido(-13.2 + 0.5 * i, -12.7 + 0.5 * i, -13.6, -9.4, -1.15, y, 'LabTeal')
    cors = {}
    for lado, x0, x1 in (('o', -16, -6.4), ('l', 6.4, 16)):
        cors[lado] = c.sala('corredor_' + lado, x0, x1, -7, -4.9, 3.8, 3.0, piso='tabuao', parede='vl_quente', teto='PlankLight', cobre=0.2)
        varanda_madeira(c, 'varanda_' + lado, x0 + (0 if lado == 'o' else 0.45), x1 - (0.45 if lado == 'o' else 0), 5.61, 7.4, 3.8, postes=[(x, 7.2, -0.6) for x in ((-15.8, -11.4, -7.05) if lado == 'o' else (7.05, 11.4, 15.8))])
    q = {}
    for nome, x0, x1, par in (('quarto_a', -16, -11.4, 'vl_quarto'), ('quarto_b', -11, -6.4, 'duas_verde'), ('quarto_c', 6.4, 11, 'vl_quarto'), ('quarto_d', 11.4, 16, 'duas_vinho')): q[nome] = c.sala(nome, x0, x1, -4.5, 5.2, 3.8, 3.0, piso='tabuao', parede=par, teto='PlankLight', cobre=0.2)
    c.soco(-16, 16, -7, 5.2, y1=0.18, sai=0.06)
    c.porta('vestibulo', 'fora', 'n', 0, 1.9, 2.5)
    c.porta('saguao', 'vestibulo', 'n', 0, 1.9, 2.5)
    c.abre('saguao', 'jogos', 'o', 4.15, 1.6, 2.6, 'vao')
    c.abre('saguao', 'restaurante', 'l', 3.6, 2.6, 2.7, 'vao')
    c.porta('saguao', 'piscina', 's', -3.2, 1.4, 2.5)
    c.porta('jogos', 'piscina', 's', -11.0, 1.5, 2.5)
    c.porta('restaurante', 'cozinha', 's', 14.6, 1.3, 2.5)
    c.porta('cozinha', 'fora', 'l', -5.2, 1.3, 2.5)
    c.porta('restaurante', 'fora', 'l', 1.4, 1.8, 2.5)
    c.porta('piscina', 'fora', 'l', -12.6, 1.4, 2.5)

    def degrau_da_piscina(b):
        b.k.quina(-1.58, -0.9, -13.55, -0.62, -0.03, -11.65, 'StoneBlock')
        b.solido(-1.58, -0.9, -13.55, -0.62, -0.03, -11.65)
    depois(c, degrau_da_piscina)
    c.escada('saguao', 'galeria', -5.1, 2.0, 's', 1.6, material='madeira')
    c.escada('galeria', 'sala_alta', -0.9, -6.2, 'l', 1.5, material='madeira')
    c.guardas.append(('madeira', [[(-4.2, 3.8, -3.48), (5.95, 3.8, -3.48)]]))
    c.abre('galeria', 'corredor_o', 'o', -5.9, 1.5, 2.5, 'vao')
    c.abre('galeria', 'corredor_l', 'l', -5.9, 1.5, 2.5, 'vao')
    for nome, u, v, w in (('quarto_a', -13.7, -12.2, -14.6), ('quarto_b', -8.7, -10.1, -7.8), ('quarto_c', 8.7, 10.1, 7.8), ('quarto_d', 13.7, 12.2, 14.6)):
        c.porta('corredor_o' if u < 0 else 'corredor_l', nome, 'n', u, 1.3, 2.4)
        c.porta(nome, 'varanda_o' if u < 0 else 'varanda_l', 'n', v, 1.3, 2.4)
        c.janela(nome, 'n', w, 1.5, 1.4, 0.9)
    c.janela('quarto_a', 'o', 0.6, 1.7, 1.5, 0.9), c.janela('quarto_d', 'l', 0.6, 1.7, 1.5, 0.9)
    c.janela('corredor_o', 'o', -5.95, 1.2, 1.4, 0.95), c.janela('corredor_l', 'l', -5.95, 1.2, 1.4, 0.95), c.janela('corredor_l', 's', 9.0, 1.6, 1.4, 0.95), c.janela('corredor_l', 's', 13.4, 1.6, 1.4, 0.95)
    for x in (-4.3, 4.3): c.janela('saguao', 'n', x, 2.0, 2.0, 0.8)
    for x in (-4.2, 4.2): c.janela('saguao', 'n', x, 1.8, 1.9, 4.2)
    for x in (-14.0, -11.2, -8.4): c.janela('jogos', 'n', x, 1.8, 1.7, 0.85)
    for z in (-4.2, -0.6, 3.0): c.janela('jogos', 'o', z, 1.8, 1.7, 0.85)
    for x in (8.4, 11.2, 14.0): c.janela('restaurante', 'n', x, 1.8, 1.7, 0.85)
    c.janela('restaurante', 'l', 4.0, 1.4, 1.7, 0.85), c.janela('cozinha', 's', 9.0, 1.6, 1.2, 1.15), c.janela('cozinha', 's', 13.0, 1.6, 1.2, 1.15)
    for x in (-14.4, -11.7, -9.0, -6.3, -3.6): c.janela('piscina', 's', x, 2.1, 2.4, 0.5)
    for z in (-13.0, -9.8): c.janela('piscina', 'o', z, 2.1, 2.4, 0.5)
    c.porta('suite', 'sacada', 'n', 0, 1.8, 2.5)
    for x in (-3.8, 3.8): c.janela('suite', 'n', x, 1.8, 1.6, 0.85)
    c.porta('sala_alta', 'suite', 'n', 3.2, 1.5, 2.4)
    for x in (-3.4, 1.2): c.janela('sala_alta', 's', x, 1.8, 1.5, 0.9)
    c.janela('suite', 'o', 4.8, 1.5, 1.4, 1.1), c.janela('suite', 'l', 4.8, 1.5, 1.4, 1.1)
    varanda_madeira(c, 'sacada', -4.6, 4.6, 7.41, 9.3, 7.3)

    def bracos(b):
        for x in (-2.85, 2.85): b.k.viga((x, 5.65, 7.36), (x, 7.04, 8.95), 0.16, 0.18, 'WoodDark', 0)
    depois(c, bracos)
    telhado_nevado(c, -6, 6, -7, 7, 10.7, 4.9, 'z', 0.9, semente=2, tesouras=2.9, pingos=False)
    telhado_nevado(c, -16, -6.41, -7, 5.2, 7.0, 2.6, 'x', 0.75, (True, False), semente=3, recua=1.3)
    telhado_nevado(c, 6.41, 16, -7, 5.2, 7.0, 2.6, 'x', 0.75, (False, True), semente=4, recua=1.3)
    telhado_nevado(c, -2.4, 2.4, 7.41, 10.2, 3.5, 1.5, 'z', 0.5, (False, True), semente=5)
    telhado_nevado(c, -16, -2, -15, -7.41, 4.0, 2.2, 'z', 0.6, (True, False), semente=6)
    c.solido(-1.2, 1.2, -0.4, 0.8, 7.3, 10.5, 'StoneBlockDark')
    pedra_vestida(c, -1.2, 1.2, -0.4, 0.8, 7.32, 10.48, 7)
    chamine_pedra(c, 0, 0.3, 10.5, 17.2)
    pedra_vestida(c, -0.55, 0.55, -0.25, 0.85, 14.6, 17.1, 8)
    pinta_portas(c, 'TimberRed', 'WoodDark')
    letreiro(c, 'HOTEL VALE BRANCO', 0, 6.62, 7.42, 0, 5.0, 0.6, 'TimberRedDark', 'PlasterCream', moldura='AgedGold', luz=False)
    for x in (-3.0, 3.0): arandela(c, x, 2.5, 7.42, 0, 9, 1.2)
    for x in (-13.0, 13.0): arandela(c, x, 2.5, 5.62, 0, 9, 1.1)
    arandela(c, 16.42, 2.7, 2.9, 90, 9, 1.1)

    ves.encosta('tv_rack_esqui', 'o', 8.7, semente=0)
    ves.encosta('tv_estante_botas', 'l', 8.7, semente=0)
    lustra(ves, ((0, 8.8),), 'com_globo')
    sag.poe('lareira_redonda_vale', 0, 0.6, 0)
    sag.poe('sofa_saguao', 3.0, 0.7, -90)
    sag.poe('sofa_saguao', 0, -2.4, 0)
    for x, z, g in ((-2.35, -1.35, 50), (-2.9, 1.0, 97), (2.3, -1.5, -47), (2.2, 2.9, -136)): sag.poe('poltrona_sala', x, z, g, semente=1)
    sag.encosta('mato_trofeu', 'l', 0.6, y=1.9, semente=0)
    sag.encosta('mato_trofeu', 'l', 5.9, y=2.2, semente=1)
    sag.encosta('relogio', 'l', -1.4)
    b_ = sag.poe('balcao_hotel', 3.2, -5.0, 0)
    sag.encosta('escaninho_chaves', 's', 2.6, y=1.35)
    sag.poe('com_carrinho_mala', 2.3, 6.1, 90)
    for x, z in ((-3.4, 3.4), (3.4, 3.4)): sag.teto('est_lustre_roda', x, z, alcance=11, forca=2.2)
    sag.encosta('com_mural', 'l', -0.9, y=3.9)
    sag.encosta('tapecaria_a', 'o', 0.6, y=4.3), sag.encosta('tapecaria_b', 'o', 4.6, y=3.9)

    def tapete(b):
        for r0, r1, cor in ((1.38, 1.62, 'ClothNavy'), (1.62, 2.5, 'TimberRedDark'), (2.5, 2.66, 'Bone'), (2.66, 3.3, 'ClothRed'), (3.3, 3.46, 'ClothNavy')):
            for i in range(40):
                p = lambda a, q, y: (math.sin(a) * q, 0.2 + y, 0.6 + math.cos(a) * q)
                a0, a1 = math.tau * i / 40, math.tau * (i + 1) / 40
                b.d.quad(p(a0, r0, 0.022), p(a0, r1, 0.022), p(a1, r1, 0.022), p(a1, r0, 0.022), cor)
                if r1 > 3.4: b.d.quad(p(a0, r1, 0.022), p(a0, r1, 0.0), p(a1, r1, 0.0), p(a1, r1, 0.022), cor)
    depois(c, tapete)
    sag.luz(3.0, 2.6, -4.6, 'TorchGlow', 7, 1.3)
    sag.saque(1.8, 4.6, 'Living'), sag.saque(3.0, -6.2, 'Office')
    sag.posto(-1.2, 4.6, 0, 'convidado')
    gal.luz(1.0, 2.4, -4.5, 'TorchGlow', 8, 1.3)
    gal.saque(4.4, -4.4, 'Living')

    m = jog.poe('com_sinuca', -11.2, 0.4, 90)
    jog.teto('com_pendente', -11.2, 0.4, alcance=8, forca=2.0)
    for i, z in enumerate((-1.6, -2.7)): jog.encosta('bl_flipper', 's', -15.3 + i * 0.95, semente=i)
    jog.encosta('com_jukebox', 'l', -5.8)
    mz = jog.poe('mesa_redonda', -14.2, 3.4, 0)
    volta(jog, mz, ('t', 'd', 'f'), 'cadeira_simples')
    jog.encosta('sofa_sala', 'l', -2.6, semente=2)
    jog.poe('mesa_centro', -8.1, -2.6, 90)
    jog.encosta('com_quadro', 'l', -2.6, y=1.6, semente=2)
    lustra(jog, ((-14, -4.4), (-8.2, -3.6), (-8.2, 3.4)))
    jog.encosta('barril', 'l', 0.4), jog.encosta('barril', 'l', 1.2)
    jog.saque(-9.4, 2.6, 'Living'), jog.saque(-12.8, -4.6, 'General')
    jog.posto(-13.0, -2.8, 90, 'convidado')

    for i, (x, z) in enumerate(((9.4, 3.6), (12.4, 3.4), (8.6, -0.1), (11.8, 0.2))):
        t = res.poe('com_mesa_restaurante', x, z, 0)
        volta(res, t, ('d', 'e'), 'cadeira_simples')
    lustra(res, ((9.8, 1.4), (13.8, 1.4)))
    res.encosta('com_garrafeira', 's', 8.4)
    res.saque(14.4, -1.0, 'Kitchen')
    cozinha(coz, 's', 6.6, ('geladeira_cidade', 'pia_cozinha', 'armario_cozinha_baixo', 'armario_cozinha_baixo', 'fogao_industrial'), 1)
    coz.poe('mesa_cozinha', 10.4, -4.2, 0)
    coz.encosta('panelas_parede', 'n', 10.4, y=1.7)
    lustra(coz, ((8.6, -4.8), (13.0, -4.8)))
    coz.saque(12.6, -4.6, 'Kitchen'), coz.saque(8.0, -4.4, 'Kitchen')
    coz.caixa_saque('mercado', 'n', 7.6)

    for x, z, g in ((-3.5, -14.0, -90), (-3.5, -10.2, -90)): pis.poe('com_espreguicadeira', x, z, g, semente=int(-z) % 3)
    pis.canto('planta_vaso', 'no')
    lustra(pis, ((-13.4, -11.4), (-9.0, -11.4), (-4.4, -11.4)), 'com_globo', alcance=9)
    pis.saque(-3.6, -8.4, 'Clothing')
    pis.posto(-14.2, -8.5, 90, 'bicho')

    def bacia(b):
        x0, x1, z0, z1, y0, y1 = -13.2, -5.0, -13.6, -9.4, -1.15, 0.2
        xs = [x0 + 0.5 * i for i in range(4)] + [x1]
        e = 0.012
        for i in range(6):
            for j in range(3):
                u0, u1 = (x0 + 1.5) + (x1 - x0 - 1.5) * i / 6, (x0 + 1.5) + (x1 - x0 - 1.5) * (i + 1) / 6
                w0, w1 = z0 + (z1 - z0) * j / 3, z0 + (z1 - z0) * (j + 1) / 3
                b.k.quad((u0, y0 + e, w0), (u0, y0 + e, w1), (u1, y0 + e, w1), (u1, y0 + e, w0), ('LabTeal', 'PlasterSky')[(i + j) % 2])
        n = 12
        for i in range(n):
            u0, u1 = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            cor = ('PlasterSky', 'LabTeal')[i % 2]
            b.k.quad((u1, y0, z0 + e), (u1, y1 - 0.02, z0 + e), (u0, y1 - 0.02, z0 + e), (u0, y0, z0 + e), cor)
            b.k.quad((u0, y0, z1 - e), (u0, y1 - 0.02, z1 - e), (u1, y1 - 0.02, z1 - e), (u1, y0, z1 - e), cor)
        for x, s in ((x0 + e, 1), (x1 - e, -1)):
            f = [(x, y0, z0), (x, y1 - 0.02, z0), (x, y1 - 0.02, z1), (x, y0, z1)]
            b.k.quad(*(f if s > 0 else f[::-1]), 'LabTeal')
        for a, c_, d, g in ((x0 - 0.3, x1 + 0.3, z0 - 0.3, z0 + 0.02), (x0 - 0.3, x1 + 0.3, z1 - 0.02, z1 + 0.3), (x0 - 0.3, x0 + 0.02, z0 + 0.02, z1 - 0.02), (x1 - 0.02, x1 + 0.3, z0 + 0.02, z1 - 0.02)): b.k.tijolo(a, y1 - 0.06, d, c_, y1 + 0.035, g, 'LabTeal')
        b.a.quad((x0 + 0.02, -0.02, z0 + 0.02), (x0 + 0.02, -0.02, z1 - 0.02), (x1 - 0.02, -0.02, z1 - 0.02), (x1 - 0.02, -0.02, z0 + 0.02), 'WaterShallow')
        tanque(b, (x0 + x1) / 2, -0.02, (z0 + z1) / 2, (x1 - x0) / 2 - 0.03, (z1 - z0) / 2 - 0.03, 1.1, 0, False)
        for i, y in enumerate((-0.18, -0.55, -0.88)): b.k.tijolo(x0 + 0.5 * i, y - 0.34, z0 + 0.02, x0 + 0.5 * i + 0.53, y + 0.02, z1 - 0.02, 'LabTeal')
        b.k.tijolo(x0 + 1.4, y0 - 0.02, z0 + 0.02, x0 + 1.56, y0 + 0.24, z1 - 0.02, 'LabTeal')
        for z in (z1 - 0.45, z1 - 3.75):
            curva = OFICINA_acervo_tundra_vale.suaveFina([(x0 - 0.36, y1 - 0.05, z), (x0 - 0.36, y1 + 0.55, z), (x0 - 0.24, y1 + 0.9, z), (x0 + 0.06, y1 + 0.93, z), (x0 + 0.5, y1 + 0.66, z), (x0 + 0.82, y1 + 0.3, z), (x0 + 0.92, y1 - 0.2, z), (x0 + 0.92, -0.9, z)], 4)
            for p, q in zip(curva, curva[1:]): b.k.tube(p, q, 0.026, sides=8, color='SteelGrayLight', caps=(False, False))
            b.k.torneia([(0.07, y1 + 0.0), (0.07, y1 + 0.05), (0.03, y1 + 0.065)], 'SteelGrayDark', 12, (x0 - 0.36, 0, z))
        for i, (x, z) in enumerate(((-11.0, -12.3), (-8.6, -10.8), (-6.4, -12.4))): b.marca('fumaca', '', x, 0.05, z, 0, 0.55, 1.8)
        b.marca('luz', 'LumeCyan', (x0 + x1) / 2, -0.5, (z0 + z1) / 2, 0, 7, 1.4, 1.5)
    depois(c, bacia)

    for i, (nome, x) in enumerate((('quarto_a', -13.7), ('quarto_b', -8.7), ('quarto_c', 8.7), ('quarto_d', 13.7))):
        s = q[nome]
        fora_, dentro_ = ('o', 'l') if nome in ('quarto_a', 'quarto_c') else ('l', 'o')
        if nome == 'quarto_c': fora_, dentro_ = 'l', 'o'
        if nome == 'quarto_d': fora_, dentro_ = 'o', 'l'
        s.encosta('cama_casal_cidade', dentro_ if nome in ('quarto_a', 'quarto_d') else fora_, -0.6 if nome in ('quarto_b', 'quarto_c') else -2.0, semente=i)
        s.encosta('guarda_roupa', fora_ if nome in ('quarto_a', 'quarto_d') else dentro_, -2.4, semente=i)
        s.poe('com_tapete', x, 2.0, 90, semente=i)
        s.poe('poltrona_sala', x + (1.5 if x < -10 or 0 < x < 10 else -1.5), 2.2, -90 if x < -10 or 0 < x < 10 else 90, semente=i)
        lustra(s, ((x, 0.4),))
        s.saque(x, 1.2, 'Bedroom')
    q['quarto_d'].caixa_saque('roupas', 'l', 3.6)
    for l, x in (('o', -11.2), ('l', 11.2)): lustra(cors[l], ((x - 2.6, -5.95), (x + 2.6, -5.95)), 'com_globo')
    cors['l'].posto(12.0, -5.95, -90, 'convidado')

    alt.poe('lareira_pedra', 0, -0.85, 180, livre='encostada na chaminé de pedra')
    alt.poe('com_tapete_grande', 0, -2.9, 0, livre='tapete por baixo do sofá')
    alt.poe('sofa_sala', 0, -4.1, 0, semente=0)
    alt.poe('poltrona_sala', -2.3, -2.6, 70, semente=1), alt.poe('poltrona_sala', 2.3, -2.6, -70, semente=1)
    alt.poe('mesa_centro', 0, -2.9, 0, livre='em cima do tapete, entre o sofá e a lareira')
    alt.encosta('estante_livros', 'o', -1.2), alt.encosta('estante_livros', 'o', -2.5)
    alt.encosta('mato_vitrola', 'o', -4.6)
    alt.encosta('escrivaninha', 'l', -1.4), alt.poe('cadeira_escritorio', 4.55, -1.4, 90)
    alt.encosta('mato_trofeu', 'n', -3.2, y=1.9, semente=0)
    alt.encosta('com_quadro', 'l', -1.4, y=1.9, semente=4)
    lustra(alt, ((-3.4, -3.4), (3.4, -3.4)), 'com_globo')
    alt.saque(-4.2, -3.4, 'Living'), alt.saque(4.0, -2.8, 'Office')
    alt.posto(-3.6, -1.2, 180, 'guarda')
    sui.encosta('cama_casal_cidade', 'o', 2.3, semente=2)
    for z in (1.0, 3.6): sui.encosta('com_criado', 'o', z, semente=1, cor='TorchGlow', alcance=4, forca=0.6)
    sui.encosta('com_quadro', 'o', 2.3, y=1.6, semente=3)
    sui.poe('com_tapete', -2.6, 4.4, 0, semente=1)
    sui.poe('com_tapete_grande', 1.9, 3.6, 0, livre='tapete no meio do quarto')
    sui.canto('planta_vaso', 'no')
    sui.encosta('comoda_espelho', 's', -3.4)
    sui.encosta('com_banheira', 'l', 2.6)
    sui.encosta('guarda_roupa', 's', 5.0, semente=1)
    sui.poe('poltrona_sala', 2.4, 5.6, -140, semente=0), sui.poe('mesa_pequena', 3.5, 6.0)
    sui.poe('lareira_pedra', 0, 1.25, 0, livre='encostada na chaminé de pedra')
    lustra(sui, ((-3.0, 4.2), (3.0, 4.2)), 'com_globo')
    sui.caixa_saque('nobre', 'l', 5.9)
    sui.saque(-1.8, 3.0, 'Bedroom'), sui.saque(1.6, 3.4, 'Clothing')
    o.vistas += [('hotel_frente', (-14, 2.2, 47), (-27, 7, 16)), ('saguao_b', (-22.0, 2.1, 21.2), (-28.0, 2.6, 11)), ('piscina_b', (-41.8, 2.0, 6.6), (-32, 0.2, 2.6)), ('suite_b', (-21.6, 9.1, 21.2), (-31, 8.3, 16)), ('sala_alta_b', (-31.8, 9.1, 9.2), (-25, 8.3, 14.6))]
    return c


def estacao_baixa(o):
    c = o.corpo('estacao', 17, 6, 0, fora=[(1.0, 'vl_pedra'), (None, 'vl_vermelha')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    e = c.sala('embarque', -5, 5, -7, 5, 0.2, 6.0, piso='concreto', parede='vl_lambri', teto='PlankLight', cobre=0.4)
    m = c.sala('maquinas', 5.4, 11, -2, 5, 0.2, 3.3, piso='concreto', parede='vl_verde', teto='PlankLight', cobre=0.3)
    c.soco(-5, 11, -2, 5, y1=0.18, sai=0.06)
    c.abre('embarque', 'fora', 's', 0, 7.6, 5.1, 'vao')
    c.porta('embarque', 'fora', 'n', -3.7, 1.9, 2.6)
    c.porta('embarque', 'maquinas', 'l', 2.0, 1.4, 2.5)
    c.porta('maquinas', 'fora', 's', 9.6, 1.3, 2.5)
    c.janela('embarque', 'n', 2.0, 2.2, 1.8, 0.9), c.janela('embarque', 'n', -2.0, 2.2, 1.4, 4.0), c.janela('embarque', 'n', 2.0, 2.2, 1.4, 4.0)
    for z in (-4.0, 0.4): c.janela('embarque', 'o', z, 2.2, 1.8, 0.9)
    c.janela('maquinas', 'l', 1.6, 1.8, 1.4, 1.0), c.janela('maquinas', 'n', 8.2, 1.8, 1.4, 1.0)
    telhado_nevado(c, -5, 5, -7, 5, 6.6, 3.4, 'z', 0.8, semente=11)
    telhado_nevado(c, 5.41, 11, -2, 5, 3.8, 2.0, 'x', 0.6, (False, True), semente=12)
    pinta_portas(c, 'BossReserved05', 'WoodDark')
    letreiro(c, 'TELEFÉRICO', -0.3, 3.55, 5.42, 0, 4.4, 0.62, 'ClothNavy', 'PlasterCream', 'SUBIDA A CADA 3 MINUTOS, QUANDO SOBE')
    maquinario(o, c, e, 2.0, -7.2, (('tv_cabine_aberta', 1.6, -3.6, 0), ('tv_cabine', -1.6, -3.6, 1)))
    e.encosta('banco', 'o', -1.8), e.encosta('quadro_avisos', 'o', 2.6, y=1.4)
    e.luz(-1.6, 5.2, -4.0, 'TorchGlow', 11, 2.0), e.luz(1.6, 5.2, 3.6, 'TorchGlow', 11, 1.8)
    e.saque(-3.6, -1.4, 'General'), e.saque(3.6, 4.2, 'Outdoor')
    e.posto(0, -5.6, 180, 'guarda')
    m.poe('tv_motor', 8.0, 2.2, 0)
    m.encosta('painel_eletrico', 'l', 3.6), m.encosta('bancada_oficina', 's', 7.5)
    m.encosta('tambor', 's', 5.95)
    lustra(m, ((8.2, 0.2),), 'com_pendente')
    m.caixa_saque('ferramentas', 'o', 4.2), m.saque(7.0, 0.6, 'Garage')

    def dutos(b):
        for z in (1.86, 2.14): b.k.tube((5.44, 5.32, z), (0.3, 5.5, z), 0.05, sides=8, color='Black')
        b.k.tijolo(5.0 - 0.02, 5.1, 1.66, 5.06, 5.56, 2.34, 'SteelGrayDark')
    depois(c, dutos)
    return c


def maquinario(o, c, s, zRoda, zSaida, cabines):
    s.poe('tv_roda_teleferico', 0, zRoda, 0, livre='cavalete da roda: as cabines passam por dentro dele')
    dir_ = 1 if zSaida < zRoda else -1

    def faz(b):
        desenha(b, 'tv_polias_saida', 0, s.y + 4.12 - 0.4, zSaida, 0)
        for q in (-1, 1):
            for f in (-1, 1): b.k.tijolo(q * 1.6 + f * 0.118 - 0.02, s.y + 4.1, zSaida - 0.09, q * 1.6 + f * 0.118 + 0.02, s.y + 5.2, zSaida + 0.09, 'JumpOrange')
        for nome, x, z, i in cabines: desenha(b, nome, x, s.y + 0.02, z, 0, i)
    depois(c, faz)


def estacao_alta(o):
    c = o.corpo('topo', 17, -38.5, 0, y=topo, fora=[(1.0, 'vl_pedra'), (None, 'vl_vermelha')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    e = c.sala('desembarque', -5, 5, -4.6, 4.0, 0.2, 6.0, piso='concreto', parede='vl_lambri', teto='PlankLight', cobre=0.4)
    c.soco(-5, 5, -4.6, 4.0, y1=0.18, sai=0.06)
    c.abre('desembarque', 'fora', 'n', 0, 7.6, 5.1, 'vao')
    c.porta('desembarque', 'fora', 'o', 2.0, 1.9, 2.6)
    c.porta('desembarque', 'fora', 'l', 2.0, 1.9, 2.6)
    for x in (-2.6, 2.6): c.janela('desembarque', 's', x, 2.0, 1.7, 1.0)
    c.janela('desembarque', 's', 0, 2.4, 1.4, 4.0)
    telhado_nevado(c, -5, 5, -4.6, 4.0, 6.6, 3.4, 'z', 0.8, semente=13)
    pinta_portas(c, 'BossReserved05', 'WoodDark')
    letreiro(c, 'ESTAÇÃO DO CUME', -5.42, 3.6, 2.0, -90, 3.4, 0.5, 'ClothNavy', 'PlasterCream', luz=False)
    maquinario(o, c, e, -2.4, 4.2, (('tv_cabine', 1.6, 1.4, 2),))
    e.luz(0, 5.2, 1.6, 'TorchGlow', 11, 2.0)
    e.caixa_saque('familia', 'o', -3.4)
    e.saque(-3.4, 0.4, 'Outdoor')
    e.posto(-3.6, -0.8, 90, 'guarda')
    arandela(c, -5.42, 2.5, 0.6, -90, 9, 1.2)
    return c


def cabos(o):
    yb, yt = 0.2 + 4.12, topo + 0.2 + 4.12
    torres = [(z, encosta_nua(17, z), i) for i, z in enumerate((-9.4, -26.0))]

    def faz():
        b = bloco('teleferico')
        nos = [(8.0, yb), (-1.2, yb)] + [(z, y + 0.25 + 6.0) for z, y, _ in torres] + [(-34.3, yt), (-40.9, yt)]
        for s in (-1, 1):
            pts = []
            for (z0, y0), (z1, y1) in zip(nos, nos[1:]):
                n = 8 if abs(z1 - z0) > 5 and abs(y1 - y0) > 0.5 else 1
                pts += [Vector((17 + s * 1.6, y0 + (y1 - y0) * i / n - 0.22 * math.sin(math.pi * i / n) * (n > 1), z0 + (z1 - z0) * i / n)) for i in range(n)]
            pts.append(Vector((17 + s * 1.6, nos[-1][1], nos[-1][0])))
            for p, q in zip(pts, pts[1:]): b.k.tube(p, q, 0.03, sides=6, color='SteelGrayDark', caps=(False, False))
            o.cabo = pts
        for z, y, f in ((8.0, yb, 1), (-40.9, yt, -1)):
            arco = [Vector((17 + math.cos(math.pi * k / 14) * 1.6, y, z + f * math.sin(math.pi * k / 14) * 1.6)) for k in range(15)]
            for p, q in zip(arco, arco[1:]): b.k.tube(p, q, 0.03, sides=6, color='SteelGrayDark', caps=(False, False))
        for z, y, i in torres:
            desenha(b, 'tv_torre', 17, y + 0.25, z, 0, i)
            b.k.tijolo(17 - 1.05, y - 1.6, z - 1.05, 17 + 1.05, y + 0.25, z + 1.05, 'Concrete')
            b.solido(17 - 1.05, y - 1.6, z - 1.05, 17 + 1.05, y + 0.25, z + 1.05)
        altura = lambda z: next(p.lerp(q, (z - p.z) / (q.z - p.z)).y for p, q in zip(o.cabo, o.cabo[1:]) if min(p.z, q.z) <= z <= max(p.z, q.z) and p.z != q.z)
        for s, z, i in ((1, -15.6, 0), (-1, -6.0 + 0.2, 2), (-1, -20.4, 1), (1, -30.6, 1)): desenha(b, 'tv_cabine', 17 + s * 1.6, altura(z) - 4.13, z, 0 if s > 0 else 180, i)
    o.depois.append(faz)


def loja(o):
    c = o.corpo('loja', 28, 28.4, 0, fora=[(0.9, 'vl_pedra'), (None, 'vl_reboco')], te=0.35, moderno=True, madeira=True, cor_soco='StoneBlockDark')
    a = c.sala('vendas', -6.8, 1.2, -4, 4, 0.2, 3.3, piso='tabuao', parede='vl_quente', teto='PlankLight', vigas='z', cobre=0.4)
    b_ = c.sala('aluguel', 1.55, 7, -4, 4, 0.2, 3.3, piso='tabuao', parede='duas_mar', teto='PlankLight', cobre=0.4)
    c.soco(-6.8, 7, -4, 4, y1=0.18, sai=0.06)
    c.porta('vendas', 'fora', 'o', 0, 1.9, 2.5)
    c.abre('vendas', 'aluguel', 'l', 1.8, 1.8, 2.5, 'vao')
    c.porta('aluguel', 'fora', 's', 4.4, 1.7, 2.5)
    for z in (-2.6, 2.6): c.janela('vendas', 'o', z, 1.7, 1.8, 0.6)
    for x in (-5.2, -2.6): c.janela('vendas', 's', x, 1.7, 1.5, 0.95)
    c.janela('vendas', 'n', -3.2, 1.8, 1.4, 1.0), c.janela('aluguel', 'l', 0, 1.8, 1.4, 1.0)
    telhado_nevado(c, -6.8, 7, -4, 4, 3.9, 3.4, 'x', 0.8, semente=21)
    pinta_portas(c, 'TimberRed', 'WoodDark')
    letreiro(c, 'NEVE & CIA', -7.17, 3.15, 0, -90, 4.2, 0.6, 'TimberRed', 'PlasterCream', 'ESQUI, TRENÓ E ARREPENDIMENTO')
    letreiro(c, 'ALUGUEL', 4.4, 3.1, -4.37, 180, 2.4, 0.44, 'ClothNavy', 'PlasterCream')
    q = a.poe('com_balcao', -1.0, 1.9, 180, semente=1)
    a.o = o
    o.sobre(q, 'com_registradora', 0.5, 0, 180)
    a.encosta('com_arara', 'n', -5.2, semente=0)
    a.poe('com_manequim', -5.9, 1.55, -60, semente=0)
    a.poe('com_vitrine', -3.4, -1.0, 90)
    a.encosta('tv_rack_esqui', 'n', 0.0, semente=1)
    a.encosta('com_sapatos', 's', -0.7, semente=0)
    a.encosta('com_quadro', 'l', 0.0, y=1.6, semente=5)
    lustra(a, ((-4.4, 0), (-0.8, -0.4)))
    a.caixa_saque('roupas', 'l', -1.5)
    a.saque(-2.2, 0.2, 'Clothing'), a.saque(-4.6, -2.4, 'Clothing')
    a.poe('com_arara', -4.5, 1.9, 0, semente=1), a.poe('com_arara', -1.9, -1.2, 90, semente=0)
    a.posto(-2.7, 3.2, -90, 'convidado')
    o.ponto(a, 'gancho', 'entrega', -1.0, a.y, 0.6, 180)
    b_.encosta('tv_estante_botas', 'n', 3.0, semente=1), b_.encosta('tv_estante_botas', 'n', 5.4, semente=0)
    b_.encosta('tv_rack_esqui', 'l', -2.7, semente=2), b_.encosta('tv_rack_esqui', 'l', 2.4, semente=0)
    b_.encosta('banco', 'o', -2.0)
    lustra(b_, ((4.2, 0),))
    b_.saque(4.0, 1.4, 'Outdoor')
    return c


def chale_raposa(o):
    c = o.corpo('raposa', -27.4, -14.2, 0, y=4.6, fora='m_tora', te=0.35, moderno=True, cor_soco='StoneBlockDark')
    s = c.sala('sala', -4, 4, -3.4, 3.0, 0.3, 3.0, piso='tabuao', parede='vl_lambri', cobre=0)
    v = c.sala('deque', -4.2, 4.2, 3.35, 5.4, 0.3, ceu=True, piso='tabuao', laje=0.3, fundo=1.2)
    c.soco(-4, 4, -3.4, 3.0, y1=0.28, sai=0.08)
    toras(c, -4, 4, -3.4, 3.0, 0.32, 3.0)
    c.porta('sala', 'deque', 'n', 1.6, 1.4, 2.5)
    c.janela('sala', 'n', -1.8, 2.2, 1.7, 0.8), c.janela('sala', 'l', 1.2, 1.6, 1.4), c.janela('sala', 'o', 0.6, 1.6, 1.4), c.janela('sala', 's', 2.4, 1.5, 1.2, 1.1)
    telhado_nevado(c, -4, 4, -3.4, 3.0, 3.3, 5.2, 'x', 0.4, semente=31, tesouras=2.7, pingos=False)
    c.guardas.append(('madeira', [[(4.1, 0.3, 3.5), (4.1, 0.3, 5.3), (3.0, 0.3, 5.3)], [(0.6, 0.3, 5.3), (-4.1, 0.3, 5.3), (-4.1, 0.3, 3.5)]]))
    c.escada('fora', 'deque', 1.8, 5.8, 's', 2.0, material='madeira', guarda=None)
    pinta_portas(c, 'TimberRed', 'WoodDark')
    s.lareira('s', -1.0, ate=9.6)
    s.poe('sofa_sala', -1.0, 0.9, 180, semente=1)
    s.encosta('cama_solteiro', 's', -3.3)
    s.canto('fogao_lenha', 'sl', 's')
    t = s.poe('mesa_pequena', 2.9, 0.4)
    s.poe('banqueta', 2.9, 1.2)
    s.encosta('mato_trofeu', 'o', -1.2, y=1.7, semente=1)
    s.viga_lustre('est_lustre_roda', 0, 0.4, y=3.2, alcance=10, forca=2.0)
    s.saque(1.2, -1.2, 'Living')
    s.poe('com_tapete', -1.0, -0.9, 0, semente=2)
    s.encosta('arca', 'o', 2.3)
    s.encosta('mato_trofeu', 'l', -0.4, y=1.7, semente=0)
    s.saque(-2.8, 1.4, 'Bedroom')
    v.poe('tv_treno', 3.4, 4.2, 30)
    v.poe('banco', -2.6, 3.62, 0)
    arandela(c, 0.45, 2.4, 3.36, 0, 8, 1.1)
    return c


def chale_mirante(o):
    c = o.corpo('mirante', -33.2, -28.0, 90, y=8.0, fora=[(3.5, 'vl_pedra'), (None, 'vl_verde')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    a = c.sala('baixo', -4.0, 4.0, -3.0, 3.0, 0.2, 3.0, piso='tijoleira', parede='vl_quente', teto='PlankLight', cobre=0.3)
    s = c.sala('alto_', -4.0, 4.0, -3.0, 3.0, 3.7, 3.0, piso='tabuao', parede='vl_quarto', cobre=0)
    c.soco(-4.0, 4.0, -3.0, 3.0, y1=0.18, sai=0.08)
    c.porta('baixo', 'fora', 'n', -1.6, 1.4, 2.5)
    c.janela('baixo', 'n', 1.4, 1.7, 1.4), c.janela('baixo', 'l', 1.0, 1.5, 1.3), c.janela('baixo', 'o', 1.0, 1.5, 1.3)
    c.escada('baixo', 'alto_', 2.8, -2.2, 'o', 1.4, material='madeira')
    varanda_madeira(c, 'sacada', -4.2, 4.2, 3.41, 5.0, 3.7, postes=[(-4.0, 4.8, -0.8), (4.0, 4.8, -0.8)])
    c.porta('alto_', 'sacada', 'n', 1.4, 1.4, 2.5)
    c.janela('alto_', 'n', -1.6, 1.5, 1.4), c.janela('alto_', 'l', 0.8, 1.5, 1.4)
    telhado_nevado(c, -4.0, 4.0, -3.0, 3.0, 6.7, 3.8, 'z', 0.7, semente=41, tesouras=2.6)
    pinta_portas(c, 'BossReserved05', 'WoodDark')
    a.encosta('fogao_lenha', 'o', -0.6)
    m = a.poe('mesa_pequena', 0.2, 0.6)
    a.poe('banqueta', 0.2, 1.4), a.poe('banqueta', -0.6, 0.6)
    a.canto('cabide', 'nl')
    lustra(a, ((0, 0.8),), 'com_pendente')
    a.saque(-2.6, -0.4, 'Kitchen')
    s.poe('com_tapete', 0.6, 1.0, 0, semente=2)
    s.viga_lustre('est_lustre_roda', 0.6, 0.6, y=3.0, alcance=9, forca=1.8)
    s.encosta('cama_casal_cidade', 'o', 1.5, semente=1), s.encosta('com_criado', 'o', 0.35, semente=1, cor='TorchGlow', alcance=4, forca=0.6)
    s.encosta('com_quadro', 'o', 1.5, y=1.6, semente=6)
    s.caixa_saque('vila', 'l', 2.0), s.saque(0.8, 1.6, 'Bedroom')
    arandela(c, 0.0, 2.5, 3.42, 0, 8, 1.1)
    return c


def chale_familia(o):
    c = o.corpo('familia', 28, 42.6, 0, fora=[(0.7, 'vl_pedra'), (None, 'vl_vermelha')], te=0.35, moderno=True, cor_soco='StoneBlockDark')
    a = c.sala('sala', -4.6, 1.0, -3, 3, 0.2, 3.0, piso='tabuao', parede='vl_quente', cobre=0)
    b_ = c.sala('quarto', 1.35, 4.8, -3, 3, 0.2, 3.0, piso='tabuao', parede='duas_ceu', cobre=0)
    c.soco(-4.6, 4.8, -3, 3, y1=0.18, sai=0.06)
    c.porta('sala', 'fora', 'o', 0, 1.4, 2.5)
    c.porta('sala', 'quarto', 'l', 1.6, 1.3, 2.4)
    for x in (-3.0, -0.6): c.janela('sala', 's', x, 1.5, 1.4)
    c.janela('sala', 'n', -3.2, 1.4, 1.3), c.janela('quarto', 's', 3.0, 1.5, 1.4), c.janela('quarto', 'l', 0.8, 1.4, 1.3)
    telhado_nevado(c, -4.6, 4.8, -3, 3, 3.2, 2.6, 'x', 0.8, semente=51, tesouras=2.8)
    pinta_portas(c, 'PaintGreen', 'WoodDark')
    a.lareira('n', -1.3, ate=7.4)
    a.poe('sofa_sala', -0.9, -0.6, 0, semente=2)
    a.encosta('armario_cozinha_baixo', 'o', -2.4), a.canto('geladeira_cidade', 'no', 'o')
    a.viga_lustre('est_lustre_roda', -2.0, 0, y=2.9, alcance=9, forca=1.8)
    a.saque(-2.6, 1.2, 'Living')
    b_.encosta('beliche', 'l', -1.7), b_.poe('brinquedos', 2.3, -0.4, 90)
    b_.viga_lustre('lanterna_teto', 3.0, 0.4, y=2.9)
    b_.caixa_saque('vila', 'n', 3.8), b_.saque(3.2, 1.0, 'Bedroom')
    arandela(c, -4.96, 2.5, 1.2, -90, 8, 1.1)
    return c


def salto(o):
    x, zd = -4.0, -39.4
    c = o.corpo('salto', x, zd, 0, y=topo, fora='vl_tabua', te=0.2, alto=True, moderno=True)
    p = c.sala('plataforma', -1.9, 1.9, -1.9, 1.9, 2.9, ceu=True, piso='tabuao', laje=0.3)
    for a in (-1.7, 1.7):
        for b_ in (-1.7, 1.7): c.solido(a - 0.13, a + 0.13, b_ - 0.13, b_ + 0.13, -0.8, 2.6 if a * b_ > 99 else 2.6, 'WoodDark')
    c.escada('fora', 'plataforma', -6.4, 0.0, 'l', 1.7, material='madeira')
    c.guardas.append(('madeira', [[(-1.8, 2.9, 1.0), (-1.8, 2.9, 1.8), (-1.6, 2.9, 1.8)]]))
    c.guardas.append(('madeira', [[(1.6, 2.9, 1.8), (1.8, 2.9, 1.8), (1.8, 2.9, -1.8), (-1.8, 2.9, -1.8), (-1.8, 2.9, -1.0)]]))
    o.excecao('CAMINHO', x - 6.4, topo, zd, 1.5, 'o pé da escada do salto pisa na neve do cume')
    z0, z1 = zd + 1.9, -18.0
    yi, yf = topo + 2.9, encosta_nua(x, z1) + 1.15
    alto = lambda t: yf + (yi - yf) * (1 - t) ** 1.7
    o.salto = (x, z0, z1, alto)

    def faz():
        b, n = bloco('salto_pista'), 20
        em = lambda t: (alto(t), z0 + (z1 - z0) * t)
        aneis = []
        for i in range(n + 1):
            y, z = em(i / n)
            aneis.append([(x + u, y + h, z) for u, h in ((-1.62, -0.3), (-1.62, 0.2), (-1.42, 0.26), (-1.26, 0.03), (0, 0.0), (1.26, 0.03), (1.42, 0.26), (1.62, 0.2), (1.62, -0.3))])
        b.k.rings(aneis, lambda i, k: 'WoodDark' if k in (0, 7, 8) else 'Snow' if k in (1, 2, 5, 6) else 'Ice', (True, True), True)
        for i in range(n):
            (ya, za), (yb, zb) = em(i / n), em((i + 1) / n)
            b.casco([(x + u, y + h, z) for y, z in ((ya, za), (yb, zb)) for u in (-1.6, 1.6) for h in (0, -0.3)])
            for s in (-1, 1): b.casco([(x + s * u, y + h, z) for y, z in ((ya, za), (yb, zb)) for u, h in ((1.28, 0.0), (1.42, 0.26), (1.62, 0.2), (1.62, -0.3))])
        saia = []
        for i in range(n + 1):
            y, z = em(i / n)
            pe = lambda u: M(x + u, z) - 0.45
            abre = lambda s: 0.25 + 0.42 * max(0.0, y - 0.25 - M(x + s * 1.6, z))
            saia.append([(x - 1.45, y - 0.24, z), (x + 1.45, y - 0.24, z), (x + 1.55 + abre(1), pe(1.55 + abre(1)), z), (x - 1.55 - abre(-1), pe(-1.55 - abre(-1)), z)])
        b.k.rings(saia, 'Snow', (True, True), True)
        for p, q in zip(saia, saia[1:]): b.casco([*p, *q])
    o.depois.append(faz)
    o.vistas += [('salto', (-11.5, 9.6, -9.0), (-4, 11, -27)), ('salto_alto', (-4, topo + 4.6, -39.0), (-1, 5, -8))]
    return c


def toboga(o):
    def faz():
        p = chutePts
        n = len(p)
        lado = []
        for i in range(n):
            d = p[min(i + 1, n - 1)] - p[max(i - 1, 0)]
            lado.append(Vector((d.z, 0, -d.x)).normalized())
        perfil = ((-2.5, -0.9), (-2.05, 0.62), (-1.72, 0.74), (-1.42, 0.3), (-0.85, 0.03), (0, 0), (0.85, 0.03), (1.42, 0.3), (1.72, 0.74), (2.05, 0.62), (2.5, -0.9))
        em = lambda i, u, h: p[i] + lado[i] * u + Vector((0, h, 0))
        alt = lambda i, h: h * (0.12 if i in (0, n - 1) else 0.55 if i in (1, n - 2) else 1.0) if h > 0.05 else h
        for a in range(0, n - 1, 12):
            z = min(n - 1, a + 12)
            b = bloco('toboga_%d' % (a // 12))
            b.k.rings([[em(i, u, alt(i, h)) for u, h in perfil] for i in range(a, z + 1)], lambda i, k, a=a: 'Snow' if k in (0, 1, 8, 9, 10) else 'GlacierIce' if k in (2, 7) else 'Ice', (a == 0, z == n - 1), True)
            for i in range(a, z):
                b.casco([em(j, u, h) for j in (i, i + 1) for u in (-0.95, 0.95) for h in (0.0, -0.5)])
                for s in (-1, 1):
                    b.casco([em(j, s * u, alt(j, h)) for j in (i, i + 1) for u, h in ((0.8, 0.02), (1.42, 0.3), (1.42, -0.5), (0.8, -0.5))])
                    b.casco([em(j, s * u, alt(j, h)) for j in (i, i + 1) for u, h in ((1.4, 0.28), (1.72, 0.74), (2.05, 0.62), (2.4, -0.5), (1.4, -0.5))])
    o.depois.append(faz)
    a, b_ = chutePts[0], chutePts[-1]
    q = o.corpo('largada', a.x - 0.6, a.z - 1.6, 26, y=topo, fora='vl_tabua', te=0.2, alto=True, moderno=True)
    letreiro_portico(o, a.x - 0.9, topo - 0.1, a.z - 2.0, 26, 4.6, 'TOBOGÃ')
    o.poe('tv_treno', 23.6, -33.6, 30, semente=1), o.poe('tv_treno', 29.4, 16.0, 200)
    o.vistas += [('toboga', (a.x - 0.6, topo + 2.2, a.z - 1.6), (35, 5, -14)), ('toboga_lado', (26.5, 8.0, -9.0), (37, 4.5, -10)), ('toboga_fim', (33.4, 1.9, 17.6), (35, 3, -2))]


def letreiro_portico(o, x, y, z, yaw, w, texto):
    if o.corpos[-1].nome == 'largada': o.corpos.pop()

    def faz():
        b = bloco('portico')
        with b.frame(x, y, z, yaw):
            for s in (-1, 1):
                b.k.tijolo(s * w / 2 - 0.12, -0.6, -0.12, s * w / 2 + 0.12, 3.5, 0.12, 'WoodDark')
                b.solido(s * w / 2 - 0.12, -0.6, -0.12, s * w / 2 + 0.12, 3.5, 0.12)
                b.k.viga((s * w / 2, 2.4, 0), (s * (w / 2 - 0.9), 3.54, 0), 0.12, 0.14, 'WoodDark', 0)
            b.k.tijolo(-w / 2 - 0.4, 3.5, -0.14, w / 2 + 0.4, 3.72, 0.14, 'WoodDark')
            b.k.tijolo(-1.5, 2.85, -0.05, 1.5, 3.5, 0.05, 'TimberRed')
            for g in (0, 180):
                with b.frame(0, 0, 0, g): escrita(b, texto, 0, 3.17, 0.062, 0, 0.36, 'PlasterCream', placa=(2.8, 0.58))
            monte(b, [(-w / 2 - 0.36 + (w + 0.72) * i / 5, 3.72, 0) for i in range(6)], 0.3, 0.17, 3)
    o.depois.append(faz)


def bar_de_gelo(o):
    bx, bz, g = 6.6, 20.4, -90
    pt = lambda u, v: (bx + u * math.cos(math.radians(g)) + v * math.sin(math.radians(g)), bz - u * math.sin(math.radians(g)) + v * math.cos(math.radians(g)))
    o.poe('tv_bar_gelo', *pt(0, 0), g)
    o.poe('tv_prateleira_gelo', *pt(0, -2.5), g)
    for i, a in enumerate((-46, -18, 18, 46)):
        u, v = math.sin(math.radians(a)) * 2.05 * 1.18, math.cos(math.radians(a)) * 2.05 - 0.62
        o.poe('tv_banco_gelo', *pt(u, v), g, semente=i, livre='banqueta encostada no balcão')
    o.ponto(None, 'luz', 'LumeCyan', *(lambda q: (q[0], 2.0, q[1]))(pt(0, -0.8)), 0, 8, 1.8, 1.5)
    o.vistas.append(('bar_gelo', (0.6, 1.9, 23.4), (7, 1.1, 20.2)))


def chao_do_vale(o, cs):
    chao = Chao(o, raio=1.8, arrimo='Snow')
    chao.rua([(0, 57), (0, 27)], 6, 'rua_limpa', calcada=1.8, piso_calcada='pedra_limpa', nome='entrada')
    chao.portao(0, 57, 0, 6)
    chao.praca((1.6, 19.6, 9.6), 'pedra_limpa', nome='praca')
    chao.rua([(0, 33.6), (-26, 33.6), (-43, 33.6)], 5, 'rua_limpa', nome='rua do hotel', solta=(1,), curva=4)
    chao.praca((7.5, 20.5, 35.6, 46.4), 'rua_limpa', nome='estacionamento')
    chao.rua([(0, 41), (9, 41)], 5, 'rua_limpa', nome='boca do estacionamento')
    chao.liga(cs['hotel'], 'vestibulo', 'n', 0, piso='pedra_limpa', w=2.6)
    chao.liga(cs['hotel'], 'restaurante', 'l', 1.4, piso='pedra_limpa', w=2.4)
    chao.liga(cs['estacao'], 'embarque', 'n', -3.7, piso='pedra_limpa', w=2.6)
    chao.liga(cs['loja'], 'vendas', 'o', 0, piso='pedra_limpa', w=2.6)
    chao.liga(cs['familia'], 'sala', 'o', 0, piso='pedra_limpa', w=1.8)
    chao.beco([*beco1, *beco2, *beco3], 1.8, 'laje_rasa', solta=(0, 1), nome='subida do morro')
    chao.liga(cs['mirante'], 'baixo', 'n', -1.6, piso='laje_rasa', w=1.6)
    chao.trilha([(-7.0, 0.05, 13.4), (-10.0, 0.05, 6.0), (-10.4, 0.05, 0.9)], 1.9, 'neve_batida', solta=(0, 1), nome='trilha do pé')
    chao.trilha([(33.4, 0.05, 15.2), (33.0, 0.05, 19.0), (32.4, 0.05, 23.2)], 2.2, 'neve_batida', solta=(0, 1), nome='volta do tobogã')
    casas = [(-43.4, -10.6, 7.6, 20.6, 0.02), (-33.4, -20.6, 20.6, 25.4, 0.02), (-43.4, -28.6, -0.4, 7.6, 0.02), (-40.6, -31.6, 1.0, 6.0, -1.5), (11.6, 28.4, -1.8, 11.4, 0.02), (11.6, 22.4, -43.5, -33.8, topo + 0.02), (20.8, 35.4, 24, 32.8, 0.02), (23.0, 33.2, 39.2, 46.0, 0.02), (-31.8, -23.0, -18.0, -8.4, 4.62), (-36.6, -28.0, -32.4, -23.6, 8.02)]
    assenta(o, chao, M, casas)
    return chao


def pista(o):
    esq = lambda z: -8.6 + 7.2 * macio_((-11.0 - z) / 6.0)
    dir_ = lambda z: 10.6 + 0.5 * math.sin(z * 0.17)

    def faz():
        b, nz, nx = bloco('pista'), 28, 12
        g = []
        for j in range(nz + 1):
            z = -33.4 + 36.2 * j / nz
            a, c = esq(z), dir_(z)
            fila = []
            for i in range(nx + 1):
                x = a + (c - a) * i / nx
                beira = i in (0, nx) or j in (0, nz)
                fila.append((x, M(x, z) + (-0.16 if beira else 0.09), z))
            g.append(fila)
        v, cor = [[b.k.vert(p) for p in fila] for fila in g], b.k.slot('Snow')
        for j in range(nz):
            for i in range(nx):
                f = b.k.bm.faces.new((v[j][i], v[j + 1][i], v[j + 1][i + 1], v[j][i + 1]))
                f.material_index, f.smooth = cor, True
    o.depois.append(faz)


def solta(o, chao):
    pista(o)
    y = lambda x, z: o.terreno(x, z)
    b = 'tv_bandeira'
    for i, z in enumerate((-31, -26, -21, -16, -11, -6, -1)):
        e = dict(livre='vara fincada na neve da encosta')
        o.poe(b, 10.9 if z > -14 else 10.5, z, 0, semente=0, y=M(10.9 if z > -14 else 10.5, z) - 0.06, **e)
        o.poe(b, -8.3 if z > -12 else -1.0, z, 180, semente=1, y=M(-8.3 if z > -12 else -1.0, z) - 0.06, **e)
    for i, (x, z) in enumerate(((3.0, -27), (6.6, -21.5), (2.6, -16), (6.4, -10.5), (2.4, -5))): o.poe(b, x, z, 0, y=M(x, z) + 0.05, semente=i % 2, **e), o.poe(b, x + 1.5, z, 0, y=M(x + 1.5, z) + 0.05, semente=i % 2, **e)
    o.poe('tv_pisa_neve', 4.6, 6.0, 90)
    o.poe('tv_mapa_pista', -5.6, 9.6, 20)
    o.poe('tv_coruja_gelo', -4.6, 19.0, 90)
    o.poe('tv_boneco_neve', -10.6, 27.0 + 0.6, 40)
    [o.poe('tv_esquis_neve', x, z, g, semente=s, livre='fincado num montinho de neve') for x, z, g, s in ((-9.0, 25.6, 0, 0), (14.0, 31.6, 60, 1), (8.8, -36.4, 20, 2))]
    for x, z in ((-3.9, 27.6 + 2.0), (4.1, 47.0), (-4.1, 52.0), (-12.6, 28.8), (-39.6, 30.2)): o.poe('p_poste_praca', x, z, 0, y=y(x, z) - 0.06)
    for x, z, g in ((0.4, 11.4, 0), (5.2, 27.6, 200)): o.poe('banco_jardim', x, z, g)
    o.poe('braseiro', -2.6, 23.6, 0)
    for x, z, s in ((-14.5, 40.5, 0), (-31.5, 40.0, 1), (-40.0, 38.6, 2), (-47.8, 25.0, 0), (-49.0, 12.0, 2), (-44.5, -17.0, 1), (-18.6, -25.4, 0), (24.0, -14.0, 2), (28.4, -9.0, 1), (43.6, -20.0, 0), (45.6, -4.0, 2), (42.6, 22.0, 0), (22.6, -25.4, 1), (-9.6, 47.5, 1)): o.poe('tv_pinheiro', x, z, (x * 37) % 360, y=y(x, z) - 0.15, semente=s, livre='árvore plantada, com o pé enterrado na neve')
    for x, z, g, s in ((-6.2, 38.6, 0, 0), (9.4, 32.6, 40, 1), (22.6, 36.0, 90, 2), (-16.4, 38.0, 10, 1), (12.0, 48.4, 0, 0), (8.6, 10.2, 20, 2)): o.poe('tv_monte_neve', x, z, g, y=y(x, z) - 0.08, semente=s, livre='monte de neve assentado no chão')
    cerca_linha(o, [(-12.4, -42.4), (-6.0, -43.2), (2.0, -43.4), (10.4, -43.4)], 'rustica', y=topo)
    o.poe('aero_telescopio', 6.6, -41.8, 180, y=topo), o.poe('banco_jardim', 2.6, -41.6, 180, y=topo)
    veiculo(o, 'carro', 11.4, 39.4, 0), veiculo(o, 'carro', 17.2, 43.4, 180)
    for x, z, g, quem, h in ((-1.0, 24.4, 0, 'guarda', 0.2), (-22.0, 33.4, 90, 'guarda', 0.1), (4.0, 0.4, 180, 'bicho', 0.1), (-6.8, -36.0, 0, 'guarda', topo), (6.8, -38.6, 0, 'convidado', topo), (14.0, 44.6, 180, 'convidado', 0.1)): o.posto(x, z, g, quem, y=h)
    for tag, x, z, h in (('Outdoor', 7.6, -36.8, topo), ('Outdoor', 9.2, 23.8, 0.2), ('Garage', 18.6, 38.0, 0.1), ('Outdoor', -8.6, -33.6, topo)): o.ponto(None, 'saque', tag, x, h, z, 0, 0.6, 0)
    ronda(o, (0, 0, 50), (0, 0, 40), (0, 0, 33), (-12, 0, 33.6), (-26, 0, 33.6), (-38, 0, 33.6), (1, 0, 24), (3, 0, 14))
    letreiro_portico_grande(o)


def letreiro_portico_grande(o):
    def faz():
        b = bloco('portico_entrada')
        with b.frame(0, 0, 52.6):
            for s in (-1, 1):
                b.k.tijolo(s * 5.7 - 0.5, -0.5, -0.5, s * 5.7 + 0.5, 1.5, 0.5, 'StoneBlockDark'), b.k.tijolo(s * 5.7 - 0.56, 1.5, -0.56, s * 5.7 + 0.56, 1.62, 0.56, 'CastleStoneLight')
                b.solido(s * 5.7 - 0.5, -0.5, -0.5, s * 5.7 + 0.5, 5.3, 0.5)
                b.k.tijolo(s * 5.7 - 0.2, 1.62, -0.2, s * 5.7 + 0.2, 5.3, 0.2, 'WoodDark')
                b.k.viga((s * 5.6, 3.9, 0), (s * 4.4, 5.3, 0), 0.18, 0.2, 'WoodDark', 0)
            b.k.tijolo(-6.4, 5.3, -0.22, 6.4, 5.62, 0.22, 'WoodDark')
            b.k.tijolo(-6.4, 5.62, -0.09, 6.4, 5.96, 0.09, 'WoodDark')
            b.k.tijolo(-3.6, 4.3, -0.08, 3.6, 5.3, 0.08, 'TimberRedDark')
            for g in (0, 180):
                with b.frame(0, 0, 0, g): escrita(b, 'VALE BRANCO', 0, 4.8, 0.092, 0, 0.6, 'PlasterCream', placa=(6.9, 0.94))
            for s in (-1, 1): aguaDeNeve(b, (-6.6, 5.56, s * 0.72) if s > 0 else (6.6, 5.56, -0.72), (6.6, 5.56, 0.72) if s > 0 else (-6.6, 5.56, -0.72), (-6.6, 6.0, 0) if s > 0 else (6.6, 6.0, 0), (6.6, 6.0, 0) if s > 0 else (-6.6, 6.0, 0), 0.22, 60 + s)
            for s in (-1, 1): b.k.quad(*([(6.6, 5.55, 0.72), (6.6, 5.99, 0), (-6.6, 5.99, 0), (-6.6, 5.55, 0.72)][::-1] if s > 0 else [(-6.6, 5.55, -0.72), (-6.6, 5.99, 0), (6.6, 5.99, 0), (6.6, 5.55, -0.72)][::-1]), 'WoodDark')
            for s in (-1, 1): b.marca('luz', 'TorchGlow', s * 3.0, 4.0, 1.4, 0, 9, 1.2, 1.5)
    o.depois.append(faz)


def fachadas(cs):
    h, e, t, l, f, r, m = (cs[k] for k in ('hotel', 'estacao', 'topo', 'loja', 'familia', 'raposa', 'mirante'))
    h.friso(-16, 16, -7, 5.2, 3.72, alto=0.2, sai=0.07, cor='WoodDark')
    l.friso(-6.8, 7, -4, 4, 3.5, alto=0.18, sai=0.07, cor='WoodDark')
    for c, nome, lado, u, borda, n in ((h, 'pilha_lenha', 'o', -2.4, -16.4, 0), (h, 'pilha_lenha', 'o', 1.2, -16.4, 0), (h, 'ic_lenha', 'l', -9.4, -1.6, 0), (h, 'pilha_lenha', 's', 11.0, -7.4, 0), (h, 'botijao', 's', 15.2, -7.4, 0), (h, 'botijao', 's', 14.7, -7.4, 1), (h, 'com_engradado', 's', 7.2, -7.4, 0), (h, 'tv_rack_esqui', 'n', -9.8, 5.6, 1), (h, 'pilha_lenha', 'n', 9.8, 5.6, 0), (e, 'banco', 'o', -1.8, -5.4, 0), (e, 'tambor', 'l', -0.9, 11.4, 0), (e, 'pilha_lenha', 'l', 3.6, 11.4, 0), (t, 'pilha_lenha', 's', 0.0, -5.0, 0), (l, 'tv_rack_esqui', 's', 1.0, -4.35, 2), (l, 'tv_rack_esqui', 'l', 2.6, 7.35, 0), (l, 'pilha_lenha', 'l', -2.4, 7.35, 0), (l, 'pilha_lenha', 'n', 3.6, 4.35, 0), (f, 'pilha_lenha', 's', 1.2, -3.35, 0), (f, 'tv_treno', 'l', -1.6, 5.15, 1), (r, 'pilha_lenha', 'l', -1.5, 4.35, 0), (m, 'pilha_lenha', 's', -2.4, -3.4, 0)):
        por_fora(c, nome, lado, u, borda, semente=n)
    venezianas(h, 'TimberRed', ('quarto_a', 'quarto_b', 'quarto_c', 'quarto_d', 'suite'))
    venezianas(m, 'TimberRed', ('baixo', 'alto_'))
    venezianas(f, 'PaintGreen', ('sala', 'quarto'))
    venezianas(l, 'TimberRed', ('vendas',))


def nasce_do_morro(o, chao, cs):
    n, s_, l, e = (0, 1), (0, -1), (1, 0), (-1, 0)
    caixa_ = lambda x0, x1, z0, z1, lados='nslo': [q for k, q in (('n', ((x0, z1), (x1, z1), n)), ('s', ((x0, z0), (x1, z0), s_)), ('l', ((x1, z0), (x1, z1), l)), ('o', ((x0, z0), (x0, z1), e))) if k in lados]
    pe_de_neve(o, cs['hotel'], chao, [((-16.4, -15.4), (-16.4, 5.6), e), ((-16.4, -15.4), (-1.6, -15.4), s_), ((-1.6, -15.4), (-1.6, -7.6), l), ((-1.4, -7.4), (16.4, -7.4), s_), ((16.4, -7.4), (16.4, 5.6), l), ((-6.4, 7.4), (-2.9, 7.4), n), ((2.9, 7.4), (6.4, 7.4), n), ((-2.8, 7.6), (-2.8, 10.6), e), ((2.8, 7.6), (2.8, 10.6), l)], semente=1)
    pe_de_neve(o, cs['estacao'], chao, [*caixa_(-5.4, 5.4, -7.4, 5.4, 'no'), ((5.4, 5.4), (11.4, 5.4), n), ((11.4, -2.4), (11.4, 5.4), l), ((5.6, -2.4), (11.4, -2.4), s_), ((5.4, -7.4), (5.4, -2.6), l)], semente=2)
    pe_de_neve(o, cs['topo'], chao, caixa_(-5.4, 5.4, -5.0, 4.4, 'slo'), 0.5, 1.3, semente=3)
    pe_de_neve(o, cs['loja'], chao, caixa_(-7.15, 7.35, -4.35, 4.35), semente=4)
    pe_de_neve(o, cs['familia'], chao, caixa_(-4.95, 5.15, -3.35, 3.35), semente=5)
    pe_de_neve(o, cs['raposa'], chao, caixa_(-4.35, 4.35, -3.75, 3.35, 'slo'), 0.5, 1.3, semente=6)
    pe_de_neve(o, cs['mirante'], chao, caixa_(-4.4, 4.4, -3.4, 3.4), 0.5, 1.3, semente=7)
    rochas_nevadas(o, ((-22.6, -35.6, 1.5), (-35.0, -38.4, 1.9), (-44.6, -26.0, 1.6), (-45.5, -9.5, 1.3), (-16.6, -16.4, 1.1), (-6.0, -48.6, 2.0), (6.5, -49.4, 1.7), (20.0, -48.4, 2.1), (30.6, -41.0, 1.6), (42.6, -27.0, 1.8), (43.8, -12.0, 1.4), (25.0, -19.0, 1.3), (12.9, -29.0, 1.0), (22.8, -6.6, 0.9), (41.6, 4.0, 1.2), (-38.6, -19.4, 1.1)), 4)


def vale_branco():
    o = Obra('vale_branco', 'TUNDRA/', 'Vale Branco')
    o.alcance = 64.0
    cs = dict(hotel=hotel(o), estacao=estacao_baixa(o), topo=estacao_alta(o), loja=loja(o), familia=chale_familia(o), raposa=chale_raposa(o), mirante=chale_mirante(o))
    fachadas(cs)
    salto(o)
    chao = chao_do_vale(o, cs)
    toboga(o)
    cabos(o)
    bar_de_gelo(o)
    solta(o, chao)
    nasce_do_morro(o, chao, cs)
    o.depois.append(lambda: (neve_guardas(o), neve_peitoris(o)))
    sitio(o, 'nivelado', 58, 14)
    o.vistas += [('chegada', (1.5, 1.8, 60), (-4, 7, 10)), ('praca', (-6, 2.0, 27), (8, 4, 0)), ('aerea', (34, 38, 62), (-2, 4, -4), 24), ('aerea_b', (-60, 30, -30), (0, 5, 0), 24), ('longe', (20, 6, 120), (0, 7, 0), 35), ('cume', (10, topo + 1.8, -34.6), (-6, 2, 20)), ('chales', (-14, 6.2, -8), (-32, 9, -22)), ('teleferico', (10.4, 3.6, -5.0), (19, 8.5, -16)), ('piscina_fora', (-30, 3.4, -7.0), (-34, 2, 6))]
    for x, z in ((-39.9, 6.7), (-34.7, 6.7), (-36.0, 7.0)): o.excecao('VAO', x, 5.6, z, 3.0, 'o beiral nevado da ala passa por cima do telhado da piscina, que encosta na parede embaixo dele')
    o.termina()


if __name__ == '__main__' and (not args() or 'vale_branco' in args()): vale_branco()
