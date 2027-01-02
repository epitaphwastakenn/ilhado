from OFICINA_rua import *
from OFICINA_escada_cor import escada_cor, pinta_folhas
import OFICINA, OFICINA_acervo_cidade_comercio, OFICINA_acervo_cidade_bordo, OFICINA_acervo_cidade_navio, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_campo, OFICINA_acervo_tundra_cidade
from OFICINA_mapas import *
from ABISMO_base import de_telhado
from LUGAR_vila_kit import alpendre, em_volta, esteios, guarda, posta

for modulo in (OFICINA_acervo_cidade_comercio, OFICINA_acervo_cidade_bordo, OFICINA_acervo_cidade_navio, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_campo, OFICINA_acervo_tundra_cidade):
    if modulo not in OFICINA.modulos: OFICINA.modulos.append(modulo)

for nome_, base_, raro_ in (('azul', 'GlacierBlue', 'GlacierBlue'), ('amarelo', 'BirchLeafGold', 'BirchLeafGold'), ('creme', 'MushroomCream', 'MushroomCream'), ('vermelho', 'TimberRed', 'TimberRed'), ('verde', 'PaintGreen', 'PaintGreen'), ('rosa', 'CharBlush', 'CharBlush'), ('tora', 'LogLight', 'LogLight')):
    estilos['pf_' + nome_] = dict(estilos['tabua'], base=base_, tons=(base_,), raros=(raro_,), moldura='PlasterWhite' if nome_ != 'creme' else 'WoodDark', topo='WoodDark', vao='WoodDark', tinta=0.0, relevo=0.0)
estilos['pf_dentro'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight',), raros=('PlankLight',), moldura='WoodDark', topo='WoodDark', vao='WoodDark', tinta=0.0, relevo=0.0)
estilos['pf_papel'] = dict(estilos['reboco_creme'], base='PlasterCream', tons=('PlasterCream',), raros=('PlasterCream',), moldura='WoodDark', topo='WoodDark', vao='WoodDark', tinta=0.0, relevo=0.0)
quente = dict(piso='tabua', parede='pf_dentro', teto='PlankDark')
claro = dict(piso='tabua', parede='pf_papel', teto='PlankLight')
molhado = dict(piso='xadrez', parede='azulejo', teto='PlasterWhite')
corNeve, corSombra = 'Snow', 'SnowShadow'


def espessura(d, alto, raio):
    return alto if d >= raio else alto * math.sqrt(max(0.0, 1 - (1 - d / raio) ** 2))


def amostra(w0, w1, raio, passo):
    L = w1 - w0
    bordas = [0.0, raio * 0.06, raio * 0.25, raio * 0.6, raio]
    n = max(1, round((L - 2 * raio) / passo))
    return [w0 + q for q in bordas[:-1]] + [w0 + raio + (L - 2 * raio) * i / n for i in range(n + 1)] + [w1 - q for q in bordas[:-1]][::-1]


def manta(b, x0, x1, linha, alto=0.26, raio=0.42, sobra=0.09, semente=1, pontas=True, camada='k'):
    k = getattr(b, camada)
    vs, ys = [q[0] for q in linha], [q[1] for q in linha]
    chao = lambda v: float(np.interp(v, vs, ys))
    w0, w1 = vs[0] - (sobra if pontas else 0), vs[-1] + sobra
    V = sorted({round(v, 3) for v in amostra(w0, w1, min(raio, (w1 - w0) * 0.3), 1.1)} | {round(v + d, 3) for v in vs[1:-1] for d in (-0.22, 0.0, 0.22)})
    U = amostra(x0, x1, min(raio * 0.7, (x1 - x0) * 0.3), 1.25)

    def topo(u, v):
        e = min(espessura(min(v - w0, w1 - v), 1.0, raio), espessura(min(u - x0, x1 - u), 1.0, raio * 0.7))
        arredonda = sum(0.07 * max(0.0, 1 - abs(v - q) / 0.24) for q in vs[1:-1])
        return chao(v) - 0.02 + alto * e * (1 + 0.34 * ruido(u * 0.42 + semente * 3.1, v * 0.6)) - arredonda * e

    def baixo(v): return chao(v) - (0.09 if v < vs[0] or v > vs[-1] else 0.03)
    P = [[(u, max(topo(u, v), baixo(v) + 0.004), v) for v in V] for u in U]
    B = [[(u, baixo(v), v) for v in V] for u in U]
    for i in range(len(U) - 1):
        for j in range(len(V) - 1):
            k.face([P[i][j], P[i][j + 1], P[i + 1][j + 1], P[i + 1][j]], corNeve, True)
            if w1 - w0 < 1.3 or V[j] < vs[0] + 0.05 or V[j + 1] > vs[-1] - 0.05: k.face([B[i + 1][j], B[i + 1][j + 1], B[i][j + 1], B[i][j]], corSombra)
        for j, giro in ((0, 1), (len(V) - 1, -1)): k.face([B[i][j], P[i][j], P[i + 1][j], B[i + 1][j]][::giro], corSombra)
    for i, giro in ((0, -1), (len(U) - 1, 1)):
        for j in range(len(V) - 1): k.face([B[i][j], P[i][j], P[i][j + 1], B[i][j + 1]][::giro], corSombra)


def pingentes(b, x0, x1, y, z, semente=1, denso=0.55, livre=None):
    rng = random.Random(semente * 17 + round(x0 * 10))
    x = x0 + 0.2
    while x < x1 - 0.2:
        if ruido(x * 0.8, semente * 5.3) > -0.12 and (livre is None or livre(b.mat @ Vector((x, y - 0.2, z)))):
            h = rng.uniform(0.12, 0.42) * (1.5 if rng.random() < 0.15 else 1.0)
            r = 0.014 + h * 0.05
            b.d.tube((x, y + 0.03, z), (x + rng.uniform(-0.01, 0.01), y - h, z), r, 0.003, 5, 'Ice' if rng.random() < 0.6 else 'Frost', (True, True), True)
        x += rng.uniform(0.13, 0.36) / denso * 0.6


def neve_no_telhado(b, X0, X1, Z0, Z1, y, h, eixo, beiral, alto=0.28, semente=1, abas=(True, True), livre=None):
    if eixo == 'z':
        with b.frame((X0 + X1) / 2, 0, (Z0 + Z1) / 2, 90): neve_no_telhado(b, -(Z1 - Z0) / 2, (Z1 - Z0) / 2, -(X1 - X0) / 2, (X1 - X0) / 2, y, h, 'x', beiral, alto, semente, abas, livre)
        return
    cz, meia = (Z0 + Z1) / 2, (Z1 - Z0) / 2
    ergue = h / meia * 0.07 + 0.02
    baixo_, cume = y + ergue - h / meia * beiral, y + ergue + h
    a0, a1 = X0 - (beiral if abas[0] else 0) + 0.07, X1 + (beiral if abas[1] else 0) - 0.07
    manta(b, a0, a1, [(cz - meia - beiral, baixo_ + 0.05), (cz, cume + 0.05), (cz + meia + beiral, baixo_ + 0.05)], alto, semente=semente)
    for s in (-1, 1): pingentes(b, a0, a1, baixo_ - 0.1, cz + s * (meia + beiral - 0.01), semente + s, livre=livre)


def fora_da_casa(c):
    volta = (Matrix.Translation(Vector((c.x, c.y0, c.z))) @ Matrix.Rotation(math.radians(c.yaw), 4, 'Y')).inverted()

    def livre(p):
        q = volta @ p
        return all(c.em(q.x + a, q.y, q.z + e) == 0 for a in (-0.15, 0.15) for e in (-0.15, 0.15))
    return livre


def cobre(o, c, x0, x1, z0, z1, y, h, eixo='x', telha='ardosia', beiral=0.55, alto=0.36, **op):
    c.telhado(x0, x1, z0, z1, y, h, eixo, telha, beiral, **op)
    t, n = c.te, len(c.telhados)
    caixa = (x0 - t, x1 + t, z0 - t + t / 2, z1 + t - t / 2) if eixo == 'z' else (x0 - t + t / 2, x1 + t - t / 2, z0 - t, z1 + t)
    abas = op.get('abas', (True, True))

    def faz():
        b = bloco(c.nome + '_neve')
        with b.frame(c.x, c.y0, c.z, c.yaw), de_telhado(b): neve_no_telhado(b, *caixa, y, h, eixo, beiral, alto, n + round(abs(c.x * 3 + c.z)), abas if eixo == 'x' else abas[::-1], fora_da_casa(c))
    o.depois.append(faz)


def varanda_coberta(o, c, x0, x1, z0, z1, lado, alto, baixo, telha, pilares, cor='WoodDark', recuo=0.2, sai=0.35):
    alpendre(c, x0, x1, z0, z1, lado, alto, baixo, telha, pilares, recuo=recuo, sai=sai, cor=cor, piso=min(s.y for s in c.salas.values()))
    a, d, fundo = x0 - 0.1, x1 + 0.1, z1 - z0

    def faz():
        b = bloco(c.nome + '_neve')
        yaw = {'n': 0, 's': 180}[lado]
        parede = z0 if lado == 'n' else z1
        with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(0, 0, parede, yaw), de_telhado(b):
            e, f = (a, d) if yaw == 0 else (-d, -a)
            manta(b, e, f, [(0.06, alto - 0.02), (fundo + sai, baixo + 0.03)], 0.2, 0.34, semente=len(c.telhados), pontas=False)
            pingentes(b, e, f, baixo - 0.12, fundo + sai - 0.01, 7)
    o.depois.append(faz)


def travesseiro(b, x0, x1, y, z0, z1, alto=0.1, semente=1): manta(b, x0, x1, [(z0, y + 0.02), (z1, y + 0.02)], alto, min(0.16, (z1 - z0) * 0.45), 0.02, semente)


def neve_nas_janelas(o, c):
    def faz():
        b = bloco(c.nome + '_neve')
        for i, f in enumerate(c.furadas):
            s = c.salas.get(f['de'])
            if f['para'] != 'fora' or f['passagem'] or s is None or s.ceu: continue
            x, z, yaw = f['frente']
            t = f.get('t', c.te)
            with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(x, 0, z, yaw): travesseiro(b, -f['w'] / 2 - 0.02, f['w'] / 2 + 0.02, f['lo'], t / 2 - 0.1, t / 2 + 0.12, 0.09, i)
    o.depois.append(faz)


def neve_na_chamine(o, c, x, z, y):
    def faz():
        b = bloco(c.nome + '_neve')
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for q in ((-0.38, 0.38, -0.72, -0.4), (-0.38, 0.38, 0.4, 0.72)): travesseiro(b, x + q[0], x + q[1], y, z + q[2], z + q[3], 0.1, 3)
    o.depois.append(faz)


def lampada(s, x=None, z=None, nome='com_globo', yaw=0, forca=1.35): return s.teto(nome, x, z, yaw, cor='PlasterCream', alcance=8.0, forca=forca)


def espalha(s, tag, n=3):
    x, z = s.centro
    s.c.obra.ponto(s, 'sala', tag, x, s.y, z, 0, s.caixa[1] - s.caixa[0] - 0.8, n, s.caixa[3] - s.caixa[2] - 0.8)


def vestibulo(o, c, sala, x0, x1, z0, z1, piso, telha='ardosia', fora=None, u=None, para='l'):
    v = c.sala('vestibulo', x0, x1, z0, z1, piso, 2.75, piso='lajota', parede='pf_dentro', teto='PlankDark', cobre=0.2)
    meio = (x0 + x1) / 2
    c.porta('vestibulo', 'fora', 'n', meio, 1.4, 2.45)
    c.porta('vestibulo', sala, 's', meio, 1.3, 2.45)
    cobre(o, c, x0, x1, z0, z1, piso + 2.95, 1.5, 'z', telha, 0.4, 0.22, abas=(False, True))
    v.luz(meio, 2.1, (z0 + z1) / 2, 'TorchGlow', 6, 1.0)
    return v


def banho(s, louca, u, chuveiro, pia, v, y=0.43):
    s.encosta('vaso_sanitario', louca, u)
    s.canto('chuveiro_box', chuveiro)
    s.encosta('pia_banheiro', pia, v, y=y)
    lampada(s)


def cortinas(s, *lista):
    for lado, u, i in lista: s.encosta('cortina_cidade', lado, u, y=0.75, semente=i)


def empena(o, c, u, z, y, h, meia, lado=1, cor='PlasterWhite', luz='TorchGlow'):
    def faz():
        b = bloco(c.nome + '_empena')
        with b.frame(c.x, c.y0, c.z, c.yaw), b.frame(u, y, z, 0 if lado > 0 else 180):
            na = lambda v: meia * (1 - v / h)
            for v in (0.34 * h,): b.k.tijolo(-na(v) + 0.12, v - 0.09, 0.0, na(v) - 0.12, v + 0.09, 0.09, cor)
            b.k.tijolo(-0.09, 0.34 * h + 0.09, 0.0, 0.09, h * 0.93, 0.085, cor)
            for s in (-1, 1): b.k.hull([(s * q, w, d) for q, w in ((0.1, 0.42 * h), (0.1, 0.42 * h + 0.2), (na(0.62 * h) - 0.16, 0.62 * h), (na(0.62 * h) - 0.16, 0.62 * h - 0.2)) for d in (0.0, 0.075)], cor)
            b.k.tijolo(-0.55, 0.05 * h, 0.0, 0.55, 0.05 * h + 1.0, 0.1, cor)
            b.k.tijolo(-0.43, 0.05 * h + 0.12, 0.1, 0.43, 0.05 * h + 0.88, 0.105, 'EyeBlack')
            b.gn.tijolo(-0.43, 0.05 * h + 0.12, 0.1, 0.43, 0.05 * h + 0.88, 0.112, luz)
            b.k.tijolo(-0.03, 0.05 * h + 0.12, 0.1, 0.03, 0.05 * h + 0.88, 0.13, cor)
            b.k.tijolo(-0.43, 0.05 * h + 0.47, 0.1, 0.43, 0.05 * h + 0.53, 0.13, cor)
            travesseiro(b, -0.6, 0.6, 0.05 * h + 1.0, 0.0, 0.2, 0.11, 2)
    o.depois.append(faz)


def monte(b, pts, w, h, y=0.0, semente=1, camada='k'):
    linha = []
    for p, q in zip(pts, pts[1:]):
        L = math.hypot(q[0] - p[0], q[1] - p[1])
        n = max(1, round(L / 0.9))
        linha += [(p[0] + (q[0] - p[0]) * i / n, p[1] + (q[1] - p[1]) * i / n) for i in range(n)]
    linha.append(pts[-1])
    total = len(linha) - 1
    k, aneis, solo = getattr(b, camada), [], y if callable(y) else lambda *_: y
    for i, (x, z) in enumerate(linha):
        a, c = linha[max(0, i - 1)], linha[min(total, i + 1)]
        L = math.hypot(c[0] - a[0], c[1] - a[1]) or 1
        nx, nz = (c[1] - a[1]) / L, -(c[0] - a[0]) / L
        ponta = math.sqrt(max(0.0, 1 - (1 - min(1.0, min(i, total - i) / max(1.0, min(2.2, total / 2)))) ** 2))
        alto = h * (1 + 0.45 * ruido(x * 0.5 + semente, z * 0.5)) * ponta
        meia = w / 2 * (0.35 + 0.65 * ponta) * (1 + 0.2 * ruido(x * 0.7, z * 0.7 + semente))
        aneis.append([(x + nx * u * meia, solo(x + nx * u * meia, z + nz * u * meia) - 0.05 + (alto + 0.05) * f, z + nz * u * meia) for u, f in ((-1, 0), (-0.86, 0.42), (-0.5, 0.86), (0.05, 1.0), (0.55, 0.8), (0.88, 0.36), (1, 0))])
    for a, c in zip(aneis, aneis[1:]):
        k.face([a[6], c[6], c[0], a[0]], corSombra)
        for j in range(6): k.face([a[j], c[j], c[j + 1], a[j + 1]], corNeve, True)
    for anel, giro in ((aneis[0], 1), (aneis[-1], -1)): k.face(anel[::giro], corNeve, True)


def paredes_de(x0, x1, z0, z1):
    return (('n', x0, x1, lambda u, d: (u, z1 + d), 0), ('s', x0, x1, lambda u, d: (u, z0 - d), 180), ('l', z0, z1, lambda u, d: (x1 + d, u), 90), ('o', z0, z1, lambda u, d: (x0 - d, u), -90))


def furos_no_lado(c, pos, a0, a1, folga):
    saida = []
    for f in c.furadas:
        if f['para'] != 'fora': continue
        x, z, yaw = f['frente']
        for u in (x, z):
            if a0 <= u <= a1 and math.hypot(pos(u, 0)[0] - x, pos(u, 0)[1] - z) < 0.5: saida.append((u - f['w'] / 2 - folga, u + f['w'] / 2 + folga, f['lo'] - folga, f['hi'] + folga, f['passagem']))
    return saida


def veste(o, c, x0, x1, z0, z1, y0, y1, cor='PlasterWhite', passo=0.92, neve=True, canos=True, livres=(), oitao=False):
    t = c.te

    def faz():
        b, n = bloco(c.nome + '_ripas'), bloco(c.nome + '_neve')
        solta = lambda x, y, z: c.em(x, y, z) == 0
        with b.frame(c.x, c.y0, c.z, c.yaw), n.frame(c.x, c.y0, c.z, c.yaw):
            for lado, a0, a1, pos, yaw in paredes_de(x0 - t, x1 + t, z0 - t, z1 + t):
                furos = furos_no_lado(c, pos, a0, a1, 0.2)
                m = max(1, round((a1 - a0) / passo))
                for i in range(m + 1):
                    u = min(max(a0 + (a1 - a0) * i / m, a0 + 0.07), a1 - 0.07)
                    larg = 0.075 if i in (0, m) else 0.04
                    cortes = sorted({y0, y1} | {min(max(v, y0), y1) for q in furos if q[0] < u < q[1] for v in q[2:4]})
                    for ya, yb in zip(cortes, cortes[1:]):
                        if yb - ya < 0.25 or any(q[0] < u < q[1] and q[2] < (ya + yb) / 2 < q[3] for q in furos): continue
                        if not all(solta(*(lambda p: (p[0], y, p[1]))(pos(u, 0.1))) for y in (ya + 0.1, (ya + yb) / 2, yb - 0.1)): continue
                        x, z = pos(u, 0)
                        with b.frame(x, 0, z, yaw): b.k.tijolo(-larg, ya, -0.02, larg, yb, 0.05 if i in (0, m) else 0.032, cor)
                if canos and lado in 'nso':
                    u = a1 - 0.25 if lado != 'n' else a0 + 0.25
                    x, z = pos(u, 0.09)
                    if solta(x, 1.0, z) and not any(q[0] < u < q[1] for q in furos):
                        b.k.tube((x, 0.12, z), (x, y1 + (0.15 if oitao and lado in 'ns' else 0.03), z), 0.045, None, 8, 'SteelGrayDark')
                        fora_ = pos(u, 0.3)
                        b.k.tube((x, 0.15, z), (fora_[0], 0.04, fora_[1]), 0.045, None, 8, 'SteelGrayDark')
                        for y in (0.7, (0.7 + y1) / 2, y1 - 0.6): b.d.tube((x, y, z), (x, y + 0.05, z), 0.062, None, 8, 'SteelGrayDark')
                if not neve: continue
                portas_ = sorted([(q[0] - 0.55, q[1] + 0.55) for q in furos if q[4]] + [(q[1], q[2]) for q in livres if q[0] == lado])
                u = a0 + 0.1
                for pa, pb in portas_ + [(a1 - 0.1, a1 + 9)]:
                    if pa - u > 1.3:
                        meio = (u + pa) / 2
                        pontos_ = [v for v in np.linspace(u, pa, 9)]
                        if all(solta(pos(v, 0.5)[0], 0.15, pos(v, 0.5)[1]) for v in pontos_): monte(n, [pos(u, 0.22), pos(meio, 0.24), pos(pa, 0.22)], 0.95, 0.4, 0.0, round(abs(u * 3 + yaw)))
                    u = max(u, pb)
    o.depois.append(faz)
