import sys, time, ABISMO_base
if hasattr(sys.stdout, 'reconfigure'): sys.stdout.reconfigure(line_buffering=True)
from LUGAR_tundra_cidade_kit import *
from OFICINA_acervo_cidade_porto import *
from ABISMO_leitor import le
from OFICINA_chao import Chao, distancia

ruaX, rioN, rioS, gelo, fundoRio, altoBairro = -16.0, -30.0, -42.0, -2.6, -3.5, 5.0
meiaRio = 80.0
calcadaAlta = 0.16
pecas = {
    'pf_prefeitura': (-37, 6, 90, 11, 'TimberRed'), 'pf_hospital': (58, 56, 180, 12, 'PlasterWhite'), 'pf_delegacia': (-70, 1, 180, 9, 'Brick'),
    'pf_hotel': (10, 56, 180, 13, 'MushroomCream'), 'pf_mercado': (-40, 42, 90, 9, 'PaintGreen'), 'pf_cinema': (62, 4, -90, 11, 'GlacierBlue')}
casas = [
    ('pf_casa_b', 36.5, 52.4, 180, 0), ('pf_casa_e', 80, 50.4, 180, 0), ('pf_casa_c', 83, 20.2, 0, 0), ('pf_casa_a', -41.4, 74, 90, 0), ('pf_casa_e', -14, 78, -90, 0),
    ('pf_casa_a', -32, -76.6, 0, 0), ('pf_casa_d', -47, -75.4, 0, 0),
    ('pf_casa_d', 10, -73.2, 0, altoBairro), ('pf_casa_b', 26.5, -74.2, 0, altoBairro), ('pf_casa_a', 41.5, -74.2, 0, altoBairro)]
tamanho = {'pf_casa_a': (10.4, 12.6, (0, 0.4)), 'pf_casa_b': (10.4, 12.6, (0, 0.3)), 'pf_casa_c': (11.2, 12.2, (0, 0.6)), 'pf_casa_d': (12.0, 11.0, (0, -0.1)), 'pf_casa_e': (10.4, 11.8, (0, 0.4))}
portas = {'pf_casa_a': [(-2.4, 6.35, 0, 1.9)], 'pf_casa_b': [(2.8, 6.35, 0, 1.9)], 'pf_casa_c': [(1.85, 6.55, 0, 2.2), (-3.3, 4.2, 0, 1.6)], 'pf_casa_d': [(-3.0, 5.0, 0, 2.4), (1.4, 5.0, 0, 1.9)], 'pf_casa_e': [(3.0, 6.15, 0, 1.9)]}
fundos = {'pf_casa_a': (5.06, 1.3, 90), 'pf_casa_b': (0.05, -5.46, 180), 'pf_casa_c': (5.46, -3.0, 90), 'pf_casa_d': (-1.7, -5.46, 180), 'pf_casa_e': (-0.2, -5.06, 180)}
rinque = (12.0, 7.0, 25.0, 18.0)


def redondo_(x, z, w, d, raio, n=8):
    pts = []
    for sx, sz, a0 in ((1, 1, 0), (1, -1, 90), (-1, -1, 180), (-1, 1, 270)):
        for i in range(n + 1):
            a = math.radians(a0 + 90 * i / n)
            pts.append((x + sx * (w / 2 - raio) + math.sin(a) * raio, z + sz * (d / 2 - raio) + math.cos(a) * raio))
    return pts


def no_mundo(casa, u, v, vira=0):
    x, z, yaw = casa
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    return x + u * c + v * s, z - u * s + v * c, yaw + vira


def existe(nome): return os.path.exists(os.path.join(root, 'Assets', 'Ilhado', 'Modelos', 'TUNDRA', nome + '.bytes'))


def junta(o):
    for nome, (x, z, yaw, h, cor) in pecas.items():
        if existe(nome): o.peca(nome, x, z, yaw, 30, 24, y=0.0)
        else: massa(o, nome, x, z, yaw, 28, 22, h, cor)
        o.ponto(None, 'marca', 'RoofSlate', x, 0, z, yaw, 27, 0, 21)
    for nome, x, z, yaw, y in casas:
        w, d, meio = tamanho[nome]
        o.peca(nome, x, z, yaw, w, d, y=y - 0.08 * (y > 0), meio=meio)
        o.ponto(None, 'marca', 'RoofSlateDark', x, 0, z, yaw, 9.5, 0, 9)


def campo_da_cidade(o, chao, raio=99.0, passo=1.5):
    n = int(raio * 2 / passo) + 1
    e = -raio + np.arange(n) * passo
    X, Z = (q.ravel() for q in np.meshgrid(e, e, indexing='ij'))

    def longe(x0, x1, z0, z1): return np.hypot(np.maximum(0, np.maximum(x0 - X, X - x1)), np.maximum(0, np.maximum(z0 - Z, Z - z1)))
    alto = np.zeros(len(X))
    altos = [(1.2, 53.0, -66.0, -57.4), (19.0, 33.0, -60.0, -55.6)] + [(x - 6.8, x + 8.6, z - 9.2, z + 8.0) for _, x, z, _, y in casas if y]
    for i, q in enumerate(altos): alto = np.maximum(alto, altoBairro - 0.12 - 0.1 * (i < 2) - 0.66 * np.maximum(0, longe(*q) - 0.5))
    morro = alto + 0.5 * np.array([ruido(x * 0.16, z * 0.16) for x, z in zip(X, Z)]) * np.clip(alto * (altoBairro - 0.3 - alto), 0, 1) * (np.hypot(X - 25, Z + 51) > 9)
    fundo = np.minimum(np.maximum(morro, 0), fundoRio + 1.35 * np.maximum(0, longe(-meiaRio, meiaRio, rioS + 0.8, rioN - 0.8) - 0.9))
    fim = np.clip((raio - 1.0 - np.hypot(X, Z)) / 5.0, 0, 1)
    chao.campo = dict(x0=-raio, z0=-raio, passo=passo, y=fundo.reshape(n, n) * (fim * fim * (3 - 2 * fim)).reshape(n, n))
    chao.solo = chao.no_campo
    o.relevo = lambda *a: dict(chao.campo, y=[[round(float(v), 2) for v in linha] for linha in chao.campo['y']])
    o.chao = chao.em


class ChaoDaCidade(Chao):
    def nivel(self, x, z):
        y, tem = np.zeros(len(x)), np.zeros(len(x), bool)
        altas = [f for f in self.formas if f.y is not None and (callable(f.y) or f.eixo is not None and np.abs(f.eixo[:, 2]).max() > 0.01 or f.eixo is None and f.y)]
        for f in sorted(altas, key=lambda f: 9 if f.tipo == 'escada' else self.grupos[f.grupo]['ordem'] if f.grupo else 0):
            perto = (x > f.lim[0] - 0.1) & (x < f.lim[2] + 0.1) & (z > f.lim[1] - 0.1) & (z < f.lim[3] + 0.1)
            if not perto.any(): continue
            i = np.where(perto)[0]
            borda = distancia(f.bordas(), x[i], z[i])
            m = f.tem(x[i], z[i]) | (borda < 0.01)
            i, borda = i[m], borda[m]
            if not len(i): continue
            t = np.where(tem[i], np.clip(borda / 1.2, 0, 1) if f.tipo != 'escada' else 1.0, 1.0)
            t = t * t * (3 - 2 * t)
            y[i] = y[i] * (1 - t) + f.nivel(x[i], z[i]) * t
            tem[i] = True
        return y


def covas_das_filhas(o):
    cavadas = []
    for nome, (x, z, yaw, *_) in pecas.items():
        if not existe(nome): continue
        for q in le('TUNDRA/' + nome):
            if q.campos[0] != 'cova': continue
            giro, hx, borda, hz = map(float, q.campos[2:6])
            m = at(x, 0, z, yaw) @ Vector((q.pivo[0], 0, q.pivo[2]))
            o.ponto(None, 'cova', '', m.x, float(q.pivo[1]), m.z, giro + yaw, hx, borda, hz)
            cavadas.append((m.x, m.z, hx, hz, float(q.pivo[1]), borda, giro + yaw))
    o.depois.append(lambda: o.covas.extend(cavadas))


def ruas(o):
    chao = ChaoDaCidade(o, raio=4.0, arrimo='CastleStone', guarda='ferro')
    norte = chao.rua([(-30, 93), (-30, 78), (ruaX, 57), (ruaX, rioN)], 8, calcada=2.5, piso_calcada='laje', curva=22, nome='rua principal')
    sul = chao.rua([(ruaX, rioS), (ruaX, -86)], 8, calcada=2.5, piso_calcada='laje', nome='rua principal sul')
    chao.rua([(ruaX, 34), (92, 34)], 8, calcada=2.5, piso_calcada='laje', nome='rua do sino')
    chao.rua([(40, 34), (40, -16.2)], 7, calcada=2.5, piso_calcada='laje', nome='rua do cinema')
    chao.rua([(-94, -20), (43.4, -20)], 8, calcada=2.5, piso_calcada='laje', curva=8, nome='rua do rio')
    chao.rua([(ruaX, -62), (-58, -62)], 6, calcada=2.2, piso_calcada='laje', nome='rua da mina')
    chao.praca((ruaX, -87, 8.6), 'laje', nome='largo do sul')
    chao.praca((ruaX, -87, 2.2), 'laje', nome='roda do largo', alto=0.3)
    for x, z, yaw, w, nome in ((-30, 93, 0, 8, 'principal'), (92, 34, 90, 8, 'leste'), (-94, -20, -90, 8, 'oeste')): chao.portao(x, z, yaw, w, nome)
    chao.chega(ruaX, rioN, 7.5)
    chao.chega(ruaX, rioS, 7.5)
    chao.abre(ruaX, rioN, 6.7)
    chao.abre(ruaX, rioS, 6.7)
    chao.praca((-9.7, 33.8, -13.7, 27.7), 'laje', raio=0.0, nome='praca')
    x, z, w, d = rinque
    chao.fura(redondo_(x, z, w, d, 7.0), 'rinque')
    chao.praca((-meiaRio - 5.5, meiaRio + 5.5, rioN, -26.3), 'laje', raio=0.0, nome='beira norte')
    chao.praca((46.0, meiaRio + 5.5, -26.4, -22.5), 'laje', raio=0.0, nome='beira norte')
    chao.praca((-meiaRio - 5.5, meiaRio + 5.5, -47.2, rioS), 'laje', raio=0.0, nome='beira sul')
    for s in (-1, 1): chao.praca((min(s * meiaRio, s * (meiaRio + 5.5)), max(s * meiaRio, s * (meiaRio + 5.5)), rioS - 0.2, rioN + 0.2), 'laje', raio=0.0, nome='ponta do rio')
    chao.praca((-83, -57.5, -79, -51), 'brita', raio=3.0, nome='patio da mina')
    chao.praca((-25.4, -22.3, -9, 21), 'laje', raio=0.0, nome='frente da prefeitura')
    chao.praca((-28.4, -22.3, 27, 55), 'laje', raio=0.0, nome='frente do mercado')
    chao.praca((-5, 25, 40.3, 44.4), 'laje', raio=0.0, nome='frente do hotel')
    chao.praca((43, 73, 40.3, 44.4), 'laje', raio=0.0, nome='frente do hospital')
    chao.praca((-85, -55, -13.7, -10.6), 'laje', raio=0.0, nome='frente da delegacia')
    chao.praca((45.8, 50.4, -11, 19), 'laje', raio=0.0, nome='frente do cinema')
    for q in ((73.98, 76.8, -12.8, 20.8), (50.2, 74.2, 18.98, 20.8), (50.2, 74.2, -12.8, -10.98)): chao.praca(q, 'laje_rasa', raio=0.0, nome='volta do cinema')
    chao.beco([(-22.0, 0.0, 24.0), (-55.0, 0.0, 24.0)], 3.4, 'laje_rasa', solta=(1,), nome='beco do mercado', alto=calcadaAlta)
    chao.trilha([(-54.4, 0.0, 24.0), (-55.6, 0.0, 34.0), (-54.8, 0.0, 50.0), (-55.4, 0.0, 62.0), (-49.0, 0.0, 69.0)], 1.6, 'terra', solta=(1,), nome='trilha do pinhal')
    chao.beco([(28.4, 0.0, 40.2), (28.4, 0.0, 66.0)], 2.8, 'laje_rasa', solta=(1,), nome='beco do hotel', alto=calcadaAlta)
    y = altoBairro
    chao.praca((2.0, 52.0, -65.5, -59.0), 'laje', y=y, raio=0.0, nome='rua alta', alto=0.0)
    chao.praca((3.8, 13.6, -68.2, -65.3), 'laje', y=y, raio=0.0, nome='terreiro da oficina', alto=0.0)
    chao.praca((19.0, 33.0, -60.0, -55.6), 'laje', y=y, raio=0.0, nome='mirante', alto=0.0)
    chao.escada([(22.6, calcadaAlta, -46.9), (22.6, y, -56.0)], 3.2, cor='CastleStone', guarda='ferro', muro=0.0, nome='escadaria')
    chao.beco([(-10.2, calcadaAlta, -66.0), (-6.5, calcadaAlta, -66.0), (2.4, y, -63.0)], 2.6, 'laje', muro=0.7, nome='ladeira', alto=0.0)
    chao.abre(22.6, -56, 2.0)
    chao.abre(28.6, -56, 1.7)
    for nome, x, z, yaw, yc in casas:
        u, v, g = fundos[nome]
        ate = 4.9 if (x, z) == (-32, -76.6) else 2.0
        cs, sn = math.cos(math.radians(g)), math.sin(math.radians(g))
        quina = [no_mundo((x, z, yaw), u + a * cs + e * sn, v - a * sn + e * cs)[:2] for a, e in ((-1.3, 0.05), (1.3, 0.05), (1.3, ate), (-1.3, ate))]
        chao.praca(quina, 'laje', y=float(yc), raio=0.0, nome='patio dos fundos', **(dict(alto=0.0) if yc else {}))
        for u, v, g, w in portas[nome]: chao.liga((*no_mundo((x, z, yaw), u, v, g), w), piso='laje', y=float(yc), **(dict(alto=0.0) if yc else {}))
    for x, z, w, yaw in ((ruaX, 27.2, 7.4, 0), (ruaX, 10.0, 7.4, 0), (ruaX, -12.6, 7.4, 0), (ruaX, 40.8, 7.4, 0), (-9.2, 34, 7.4, 90), (33.0, 34, 7.4, 90), (47, 34, 7.4, 90), (40, 26.6, 6.4, 0), (40, 4, 6.4, 0), (-23, -20, 7.4, 90), (-9.0, -20, 7.4, 90), (-70, -20, 7.4, 90), (ruaX, -55, 7.4, 0)): chao.pedestre(x, z, w, yaw)
    for f, corte in ((norte, None), (sul, None)):
        for lado in (-2.66, -1.34): chao.risca([(px + n[0] * lado, pz + n[1] * lado) for (px, pz), n in zip(f.eixo[:, :2], f.lados)], 0.075, 'SteelGrayLight')
    campo_da_cidade(o, chao)
    chao.grupos['laje']['malha'] = ('fiada', 2.7, 1.8)
    chao.prepara()
    eixo = np.arange(-99.0, 99.2, 0.2)
    X, Z = np.meshgrid(eixo, eixo, indexing='ij')
    chao.raster = (-99.0, -99.0, 0.2, chao.topos(X.ravel(), Z.ravel()).reshape(X.shape))
    return chao


def rio(o):
    def faz():
        rng = random.Random(8)
        n = 40
        for i in range(n):
            a, c = -meiaRio + 2 * meiaRio * i / n, -meiaRio + 2 * meiaRio * (i + 1) / n
            b = bloco('gelo_%d' % (i // 8))
            for j in range(4):
                z0, z1 = rioS - 0.02 + 12.04 * j / 4, rioS - 0.02 + 12.04 * (j + 1) / 4
                b.k.quad((a, gelo, z0), (a, gelo, z1), (c, gelo, z1), (c, gelo, z0), 'Ice')
            b.solido(a, gelo - 0.6, rioS, c, gelo, rioN)
        for i in range(34):
            x, z, r0 = rng.uniform(-74, 74), rng.uniform(-40, -32), rng.uniform(0.7, 2.2)
            b, n = bloco('gelo_%d' % int((x + 80) / 32)), 18
            anel = lambda f, h: [(x + math.cos(math.tau * q / n) * r0 * 1.7 * f * (1 + 0.3 * ruido(i * 3.7 + math.cos(math.tau * q / n), math.sin(math.tau * q / n))), gelo + h, min(rioN - 0.1, max(rioS + 0.1, z + math.sin(math.tau * q / n) * r0 * f * (1 + 0.3 * ruido(i * 3.7 + math.cos(math.tau * q / n), math.sin(math.tau * q / n)))))) for q in range(n)]
            fora_, dentro_ = anel(1.0, 0.004), anel(0.72, 0.05)
            for q in range(n):
                b.k.face([fora_[q], dentro_[q], dentro_[(q + 1) % n], fora_[(q + 1) % n]], corNeve, True, both=True)
                b.k.face([dentro_[q], (x, gelo + 0.07, min(rioN - 0.1, max(rioS + 0.1, z))), dentro_[(q + 1) % n]], corNeve, True, both=True)
        for i in range(26):
            x, z, g = rng.uniform(-76, 76), rng.uniform(-40.4, -31.6), rng.uniform(0, 180)
            b = bloco('gelo_%d' % int((x + 80) / 32))
            pts = [(x, z)]
            for _ in range(5):
                g += rng.uniform(-38, 38)
                pts.append((pts[-1][0] + math.cos(math.radians(g)) * 1.1, min(rioN - 0.5, max(rioS + 0.5, pts[-1][1] + math.sin(math.radians(g)) * 1.1))))
            for p, q in zip(pts, pts[1:]):
                L = math.hypot(q[0] - p[0], q[1] - p[1]) or 1
                nx, nz = (q[1] - p[1]) / L * 0.03, -(q[0] - p[0]) / L * 0.03
                b.d.face([(p[0] - nx, gelo + 0.012, p[1] - nz), (q[0] - nx, gelo + 0.012, q[1] - nz), (q[0] + nx, gelo + 0.012, q[1] + nz), (p[0] + nx, gelo + 0.012, p[1] + nz)], 'White', both=True)
        for s, z in ((1, rioS), (-1, rioN)):
            x = -meiaRio + 1
            while x < meiaRio - 6:
                L = rng.uniform(5, 13)
                fim = min(meiaRio - 1, x + L)
                if not any(x < q + 4.2 and fim > q - 4.2 for q in (ruaX,)) and not any(x < b_ and fim > a_ for a_, b_, lado in vaosEscada if lado == s):
                    b = bloco('gelo_%d' % int((x + 80) / 32))
                    monte(b, [(x, z + s * 0.35), ((x + fim) / 2, z + s * (0.5 + rng.uniform(0, 0.25))), (fim, z + s * 0.35)], 1.5, rng.uniform(0.35, 0.6), gelo - 0.02, round(x))
                x = fim + rng.uniform(1, 5)
        for s in (-1, 1):
            b = bloco('gelo_boca_%d' % s)
            with b.frame(s * meiaRio, gelo, -36, -90 * s):
                arco_ = [(math.cos(math.pi * q / 16) * 2.6, 0.55 + math.sin(math.pi * q / 16) * 1.75) for q in range(17)]
                pol = [(2.6, -0.02)] + arco_ + [(-2.6, -0.02)]
                b.k.face([(u, v, 0.03) for u, v in pol], 'EyeBlack', both=True)
                for (u0, v0), (u1, v1) in zip(pol, pol[1:]):
                    L = math.hypot(u1 - u0, v1 - v0)
                    f = 1.16
                    p = [(u0, v0), (u1, v1), (u1 * f, max(-0.02, (v1 - 0.55) * 1.24 + 0.55)), (u0 * f, max(-0.02, (v0 - 0.55) * 1.24 + 0.55))]
                    b.k.hull([(u, v, w) for u, v in p for w in (0.0, 0.42)], 'CastleStoneLight' if round(u0 * 7) % 2 else 'CastleStoneDark')
                for q in range(9):
                    u = -2.2 + q * 0.55
                    h = 0.55 + 1.75 * math.sqrt(max(0, 1 - (u / 2.6) ** 2))
                    b.k.tube((u, -0.05, 0.2), (u, h + 0.05, 0.2), 0.035, None, 6, 'Rust')
                b.k.tube((-2.6, 1.0, 0.2), (2.6, 1.0, 0.2), 0.04, None, 6, 'Rust')
                b.solido(-3.1, 0, 0, 3.1, 2.6, 0.42)
    o.depois.append(faz)


vaosEscada = [(-52.0, -45.4, -1), (3.4, 10.0, 1), (54.0, 60.6, -1)]


def escadas_do_gelo(o, chao):
    for x0, x1, lado in vaosEscada: chao.abre(x1 - 0.8, rioN if lado < 0 else rioS, 1.0)

    def faz():
        for x0, x1, lado in vaosEscada:
            b = bloco('escada_gelo_%d' % round(x0))
            parede = rioN if lado < 0 else rioS
            z0, z1 = sorted((parede, parede + lado * 1.7))
            topo, n = calcadaAlta, 15
            e, p = (topo - gelo) / n, 0.34
            b.k.tijolo(x1 - 1.6, gelo - 0.4, z0, x1, topo, z1, 'CastleStone', sem='b')
            b.solido(x1 - 1.6, gelo - 0.4, z0, x1, topo, z1)
            for i in range(1, n):
                a, c, y = x1 - 1.6 - i * p, x1 - 1.6 - (i - 1) * p, topo - i * e
                b.k.tijolo(a, gelo - 0.4, z0, c, y, z1, 'CastleStone', sem='b')
                b.d.tijolo(a - 0.03, y - 0.05, z0, c, y + 0.012, z1, 'CastleStoneLight', sem='b')
            L = (n - 1) * p
            b.casco([(x1 - 1.6 + 0.0, topo, z) for z in (z0, z1)] + [(x1 - 1.6 - L, topo - (n - 1) * e, z) for z in (z0, z1)] + [(x, gelo - 0.4, z) for x in (x1 - 1.6, x1 - 1.6 - L) for z in (z0, z1)])
            fora = parede + lado * 1.6
            linha = [Vector((x1 - 0.1, topo, parede + lado * 0.1)), Vector((x1 - 0.1, topo, fora)), Vector((x1 - 1.6, topo, fora)), Vector((x1 - 1.6 - L, topo - (n - 1) * e, fora))]
            guardas(b, [linha], 'ferro')
    o.depois.append(faz)


def montes(o):
    lista = []
    def beira(eixo, fixo, trechos, h=0.42):
        for a, c in trechos: lista.append(([(a, fixo), ((a + c) / 2, fixo), (c, fixo)] if eixo == 'x' else [(fixo, a), (fixo, (a + c) / 2), (fixo, c)], h))
    beira('z', ruaX - 3.45, [(-10.5, -4.0), (13.4, 22.0), (50.4, 55.0)])
    beira('z', ruaX + 3.45, [(-10.2, 2.0), (3.5, 7.2), (13.2, 24.8), (43.5, 54.0)])
    beira('x', 30.55, [(-5.4, 9.0), (10.5, 28.6), (51, 63), (66, 74)])
    beira('x', 37.45, [(-5.6, 4.0), (16, 24), (31, 33), (40.4, 44.6), (64, 76)])
    beira('z', 37.0, [(-13, 0.5), (7.4, 22.6)])
    beira('z', 43.0, [(-13, -4), (10, 23)])
    beira('x', -16.55, [(-89, -84), (-52, -28), (-5.4, 18), (20, 33)])
    beira('x', -23.45, [(-89, -76), (-64, -28), (-5.4, 33)])
    beira('z', ruaX - 3.45, [(-54, -48.5), (-78, -70.5)])
    beira('z', ruaX + 3.45, [(-51, -46), (-61, -57.8), (-78, -70)])
    beira('x', -59.5, [(-54, -23)], 0.36)
    beira('x', -64.45, [(-43.5, -36.5)], 0.36)

    def faz():
        for i, (pts, h) in enumerate(lista): monte(bloco('montes_%d_%d' % (round(pts[1][0] / 30), round(pts[1][1] / 30))), pts, 1.0, h, 0.05, i * 3)
        for i, (x, z, w, d, h) in enumerate(((-7.2, 25.4, 3.6, 2.2, 1.15), (31.6, -11.6, 3.4, 2.4, 1.2), (31.2, 25.6, 3.2, 2.0, 1.0), (48.4, 21.6, 4.2, 2.6, 1.3), (-53, -12, 3.2, 1.6, 0.95), (-24, 58.6, 2.4, 2.4, 1.0))):
            monte(bloco('montes_%d_%d' % (round(x / 30), round(z / 30))), [(x - w / 2, z), (x, z), (x + w / 2, z)], d, h + 0.08, 0.03, 50 + i)
            bloco('montes_%d_%d' % (round(x / 30), round(z / 30))).casco([(x + a * w * 0.3, y, z + c * d * f) for a in (-1, 1) for c in (-1, 1) for y, f in ((0.0, 0.36), (h * 0.8, 0.14))])
    o.depois.append(faz)


def ponte(o):
    def faz():
        b = bloco('ponte')
        z0, z1 = rioS - 0.35, rioN + 0.35
        with b.frame(ruaX, 0, 0):
            b.k.tijolo(-4.0, -0.3, z0 + 0.33, 4.0, 0.06, z1 - 0.33, 'Asphalt')
            for s in (-1, 1):
                a, c = sorted((s * 4.0, s * 6.5))
                n = 9
                for i in range(n): b.k.tijolo(a, -0.3, z0 + 0.33 + (z1 - z0 - 0.66) * i / n, c, calcadaAlta, z0 + 0.33 + (z1 - z0 - 0.66) * (i + 1) / n, ('CastleStoneLight', 'CastleStone')[i % 2], sem='' )
            b.solido(-4.0, -0.35, z0, 4.0, 0.06, z1)
            for s in (-1, 1): b.solido(*(sorted((s * 4.0, s * 6.8))[0], -0.35, z0), *(sorted((s * 4.0, s * 6.8))[1], calcadaAlta, z1))
            for x in (-2.66, -1.34): b.d.tijolo(x - 0.0375, 0.05, z0 + 0.33, x + 0.0375, 0.068, z1 - 0.33, 'SteelGrayLight')
            for i in range(9):
                z = z0 + 0.6 + (z1 - z0 - 1.2) * i / 8
                b.k.tijolo(-6.5, -0.42, z - 0.09, 6.5, -0.29, z + 0.09, 'TrinitDark')
            for s in (-1, 1):
                x = s * 6.72
                b.k.tijolo(x - 0.16, -0.5, z0, x + 0.16, 0.34, z1, 'TrinitDark')
                b.k.tijolo(x - 0.24, 0.34, z0, x + 0.24, 0.42, z1, 'TrinitMid')
                m = 16
                alto = lambda t: 0.4 + 3.5 * (1 - (2 * t - 1) ** 2)
                pts = [(x, alto(i / m), z0 + 0.25 + (z1 - z0 - 0.5) * i / m) for i in range(m + 1)]
                for p, q in zip(pts, pts[1:]):
                    b.k.tube(p, q, 0.17, None, 4, 'TrinitMid', (True, True), False, twist=math.pi / 4)
                    if min(p[1], q[1]) > 1.2: b.k.hull([(x + u * w, v[1] + h, v[2]) for v in (p, q) for u, w, h in ((-1, 0.17, 0.1), (1, 0.17, 0.1), (-1, 0.1, 0.24), (1, 0.1, 0.24))], corNeve)
                for i in range(2, m - 1, 2):
                    p = pts[i]
                    b.k.tube((x, 0.4, p[2]), p, 0.055, None, 6, 'TrinitDark')
                    if i + 2 <= m - 2: b.d.tube((x, 0.45, p[2]), (x, pts[i + 2][1] - 0.05, pts[i + 2][2]), 0.025, None, 5, 'TrinitDark')
                for h in (0.72, 1.16): b.k.tube((x, h, z0 + 0.45), (x, h, z1 - 0.45), 0.035, None, 6, 'TrinitDark')
                b.solido(x - 0.16, -0.5, z0, x + 0.16, 1.2, z1)
                for z in (z0 + 0.1, z1 - 0.1):
                    b.k.quina(x - 0.42, -0.6, z - 0.42, x + 0.42, 1.5, z + 0.42, 'CastleStone')
                    b.k.quina(x - 0.5, 1.5, z - 0.5, x + 0.5, 1.64, z + 0.5, 'CastleStoneLight')
                    travesseiro(b, x - 0.43, x + 0.43, 1.63, z - 0.43, z + 0.43, 0.2, round(z))
                    b.solido(x - 0.42, -0.6, z - 0.42, x + 0.42, 1.64, z + 0.42)
            for s in (-1, 1):
                rng = random.Random(s)
                for q in range(24):
                    z, h = z0 + 0.8 + (z1 - z0 - 1.6) * q / 23, rng.uniform(0.12, 0.45)
                    b.d.tube((s * 6.72, -0.48, z), (s * 6.72, -0.5 - h, z), 0.03, 0.004, 5, 'Ice', (True, True), True)
    o.depois.append(faz)


def rinque_(o):
    x, z, w, d = rinque
    volta = redondo_(x, z, w, d, 7.0)

    def faz():
        b = bloco('rinque')
        centro = [(x, 0.17, z)]
        p = [(u, 0.17, v) for u, v in volta]
        for a, c in zip(p, p[1:] + p[:1]):
            if math.hypot(a[0] - c[0], a[2] - c[2]) < 0.01: continue
            m = [tuple(centro[0][k] + (q[k] - centro[0][k]) * 0.55 for k in range(3)) for q in (a, c)]
            b.k.face([centro[0], m[0], m[1]], 'Ice', both=True)
            b.k.face([m[0], a, c, m[1]], 'Ice', both=True)
        b.casco([(u, y, v) for u, v in volta for y in (-0.4, 0.17)])
        for r, cor in ((0.9, 'ClothRed'), (0.62, 'White')):
            pts = redondo_(x, z, w * r, d * r, 7.0 * r, 6)
            for a, c in zip(pts, pts[1:] + pts[:1]):
                L = math.hypot(c[0] - a[0], c[1] - a[1])
                if L < 0.01: continue
                nx, nz = (c[1] - a[1]) / L * 0.04, -(c[0] - a[0]) / L * 0.04
                b.d.face([(a[0] - nx, 0.183, a[1] - nz), (c[0] - nx, 0.183, c[1] - nz), (c[0] + nx, 0.183, c[1] + nz), (a[0] + nx, 0.183, a[1] + nz)], cor, both=True)
        fora = redondo_(x, z, w + 0.3, d + 0.3, 7.15, 5)
        for a, c in zip(fora, fora[1:] + fora[:1]):
            L = math.hypot(c[0] - a[0], c[1] - a[1])
            if L < 0.05: continue
            n = max(1, round(L / 2.4))
            for i in range(n):
                p, q = [(a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t) for t in (i / n, (i + 1) / n)]
                mx, mz = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2
                if abs(mz - z) < 1.3 and abs(mx - x) > 8 or abs(mx - x) < 1.3 and mz > z: continue
                l = math.hypot(q[0] - p[0], q[1] - p[1])
                with b.frame(mx, 0.1, mz, math.degrees(math.atan2(q[0] - p[0], q[1] - p[1])) - 90):
                    b.k.tijolo(-l / 2 - 0.03, 0, -0.07, l / 2 + 0.03, 0.78, 0.07, 'PlasterWhite')
                    b.d.tijolo(-l / 2 - 0.03, 0.02, -0.085, l / 2 + 0.03, 0.2, 0.085, 'HullRed')
                    b.k.tijolo(-l / 2 - 0.05, 0.78, -0.1, l / 2 + 0.05, 0.86, 0.1, 'WoodDark')
                    b.solido(-l / 2, 0, -0.07, l / 2, 0.86, 0.07)
                    if i % 2 == 0 or l > 2: travesseiro(b, -l / 2, l / 2, 0.84, -0.1, 0.1, 0.09, round(mx * 3 + mz))
    o.depois.append(faz)
    o.poe('pf_arvore', x, z, 0, y=0.17, livre='plantada no gelo do rinque, laje desenhada a mao')


def poste_de_fio(b, x, z, y, h=5.6):
    with b.frame(x, y, z):
        b.k.tube((0, -0.4, 0), (0, h, 0), 0.11, 0.085, 8, 'WoodDark')
        b.k.tube((0, h - 0.02, 0), (0, h + 0.12, 0), 0.14, 0.03, 8, corNeve)
        b.d.tube((0, h - 0.35, 0), (0, h - 0.25, 0), 0.115, None, 8, 'SteelGrayDark')
        b.solido(-0.1, -0.4, -0.1, 0.1, h, 0.1)


def fio_de_luz(b, p, q, cai, semente=1):
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    n = max(4, round(L / 0.75))
    pts = [p.lerp(q, i / n) - Vector((0, cai * (1 - (2 * i / n - 1) ** 2), 0)) for i in range(n + 1)]
    for a, c in zip(pts, pts[1:]): b.k.tube(a, c, 0.014, None, 4, 'EyeBlack', (False, False))
    for i, a in enumerate(pts[1:-1]):
        b.d.tube(a, a - Vector((0, 0.07, 0)), 0.024, None, 5, 'EyeBlack')
        b.gn.tube(a - Vector((0, 0.06, 0)), a - Vector((0, 0.2, 0)), 0.055, 0.02, 6, ('TorchGlow', 'Flash', 'TorchGlow', 'LightBladeRed')[(i + semente) % 4] if semente % 2 else 'TorchGlow')
        b.d.tube(a - Vector((0, 0.06, 0)), a - Vector((0, 0.195, 0)), 0.05, 0.018, 6, 'Hay')


def varais(o):
    pares = [((-22.0, z), (-10.0, z + d)) for z, d in ((52, 0), (25.4, 0), (14.6, 0), (3.0, 0), (-8.6, 0))]
    rua2 = [((x, 28.2), (x, 39.8)) for x in (-3.0, 12.0, 27.0, 66.0)]
    mina = [((x, -58.4), (x, -65.6)) for x in (-24.4, -40.0)]
    volta = [(-2.4, -3.8), (-2.4, 17.8), (26.4, 17.8), (26.4, -3.8)]

    def faz():
        for i, (a, c) in enumerate(pares + rua2 + mina):
            b = bloco('varal_%d_%d' % (round(a[0] / 30), round(a[1] / 30)))
            ya, yc = o.terreno(*a), o.terreno(*c)
            poste_de_fio(b, *a, ya)
            poste_de_fio(b, *c, yc)
            fio_de_luz(b, (a[0], ya + 5.3, a[1]), (c[0], yc + 5.3, c[1]), 0.75, i)
        b = bloco('varal_praca')
        for x, z in volta: poste_de_fio(b, x, z, calcadaAlta, 5.0)
        for i, (x, z) in enumerate(volta):
            u, v = volta[(i + 1) % 4]
            fio_de_luz(b, (x, 4.85, z), (u, 4.85, v), 1.0, 1)
            a = Vector((rinque[0] - x, 0, rinque[1] - z)).normalized()
            fio_de_luz(b, (x, 4.85, z), (rinque[0] - a.x * 0.55, 7.4, rinque[1] - a.z * 0.55), 0.8, 2)
    o.depois.append(faz)
    for (x0, z0), (x1, z1) in pares + rua2 + mina: o.ponto(None, 'luz', 'TorchGlow', (x0 + x1) / 2, 4.4, (z0 + z1) / 2, 0, 11.0, 2.0)
    for x, z in volta: o.ponto(None, 'luz', 'TorchGlow', x, 4.0, z, 0, 10.0, 1.6)


def bairro_alto(o):
    y = altoBairro
    xf, z0, z1 = 28.6, -47.2, -55.7

    def faz():
        b = bloco('funicular')
        L = z0 - z1
        cota = lambda t: calcadaAlta + (y - calcadaAlta) * t
        for s in (-1, 1):
            b.k.hull([(xf + s * 1.25 + u, cota(t) + h, z0 - L * t) for u in (-0.16, 0.16) for t in (0, 1) for h in (-0.5, 0.1)], 'Concrete')
            b.k.hull([(xf + s * 0.55 + u, cota(t) + h, z0 - L * t) for u in (-0.035, 0.035) for t in (0, 1) for h in (0.1, 0.17)], 'SteelGrayLight')
        for i in range(14):
            t = (i + 0.5) / 14
            b.k.hull([(xf + u, cota(t) + 0.02 + h - (y - calcadaAlta) * d / L, z0 - L * t + d) for u in (-1.12, 1.12) for h in (0, 0.09) for d in (-0.1, 0.1)], 'WoodDark')
        b.k.hull([(xf + u, cota(t) + h, z0 - L * t) for u in (-1.12, 1.12) for t in (0, 1) for h in (-0.6, 0.0)], 'Gravel')
        b.casco([(xf + u, cota(t) + h, z0 - L * t) for u in (-1.41, 1.41) for t in (0, 1) for h in (-0.6, 0.1)])
        b.k.tube((xf, cota(0.0) + 0.24, z0 + 0.5), (xf, cota(1.0) + 0.24, z1 + 0.1), 0.025, None, 6, 'SteelGrayDark')
        b.k.tube((xf, cota(1.0) + 0.24, z1 + 0.1), (xf, y + 0.5, z1 - 0.5), 0.025, None, 6, 'SteelGrayDark')
        with b.frame(xf, y, z1 - 0.55):
            for s in (-1, 1): b.k.quina(s * 0.42 - 0.08, 0, -0.35, s * 0.42 + 0.08, 0.78, 0.35, 'TrinitDark')
            b.k.tube((-0.5, 0.5, 0), (0.5, 0.5, 0), 0.05, None, 8, 'SteelGrayLight')
            b.k.tube((-0.12, 0.5, 0), (0.12, 0.5, 0), 0.38, None, 20, 'HullRed')
            b.solido(-0.5, 0, -0.38, 0.5, 0.9, 0.38)
    o.depois.append(faz)
    o.poe('pf_funicular', xf, -45.3, 0, y=calcadaAlta, livre='parado no pe do trilho')
    o.poe('telescopio', 20.4, -56.8, 0, y=y)
    for x, z in ((19.9, -58.6), (32.2, -58.4), (4.4, -60.2), (48.6, -60.2), (36, -65.0)): o.poe('pf_poste', x, z, y=y)
    for x, z, g in ((25.6, -57.0, 0), (43.0, -59.9, 0), (14.4, -59.9, 0)): o.poe('pf_banco', x, z, g, y=y)
    o.poe('pf_boneco_neve', 18.0, -65.0, 20, y=y, semente=2)


def mina(o):
    def faz():
        b = bloco('torre_mina')
        with b.frame(-70, 0, -65, 90):
            pes = [(-2.4, -2.4), (2.4, -2.4), (2.4, 2.4), (-2.4, 2.4)]
            topo = [(x * 0.42, z * 0.42) for x, z in pes]
            H = 11.0
            em = lambda q, t: (pes[q][0] + (topo[q][0] - pes[q][0]) * t, H * t, pes[q][1] + (topo[q][1] - pes[q][1]) * t)
            for q in range(4):
                b.k.quina(pes[q][0] - 0.4, -0.6, pes[q][1] - 0.4, pes[q][0] + 0.4, 0.3, pes[q][1] + 0.4, 'Concrete')
                b.k.tube((pes[q][0], 0.1, pes[q][1]), em(q, 1.0), 0.17, 0.15, 4, 'WoodDark', (True, True), False, twist=math.pi / 4)
                b.solido(pes[q][0] - 0.35, -0.6, pes[q][1] - 0.35, pes[q][0] + 0.35, 3.0, pes[q][1] + 0.35)
                r = (q + 1) % 4
                for t in (0.32, 0.6, 0.85, 1.0): b.k.tube(em(q, t), em(r, t), 0.11, None, 4, 'WoodDark', (True, True), False, twist=math.pi / 4)
                for t0, t1 in ((0.32, 0.6), (0.6, 0.85)):
                    b.k.tube(em(q, t0), em(r, t1), 0.06, None, 4, 'PlankDark', (True, True), False)
                    b.k.tube(em(r, t0), em(q, t1), 0.06, None, 4, 'PlankDark', (True, True), False)
            b.k.tijolo(-1.5, H, -1.5, 1.5, H + 0.14, 1.5, 'PlankDark')
            for s in (-1, 1): b.k.tijolo(s * 0.5 - 0.07, H + 0.14, -0.3, s * 0.5 + 0.07, H + 1.3, 0.3, 'WoodDark')
            b.k.tube((-0.62, H + 1.15, 0), (0.62, H + 1.15, 0), 0.06, None, 8, 'SteelGrayDark')
            for a, c in ((i, i + 1) for i in range(20)):
                f = lambda i, r: (0, H + 1.15 + math.cos(math.tau * i / 20) * r, math.sin(math.tau * i / 20) * r)
                b.k.tube(f(a, 0.95), f(c, 0.95), 0.075, None, 6, 'Rust')
            for i in range(6): b.k.tube((0, H + 1.15, 0), (0, H + 1.15 + math.cos(math.tau * i / 6) * 0.95, math.sin(math.tau * i / 6) * 0.95), 0.035, None, 5, 'Rust')
            for s in (-1, 1): b.k.tijolo(s * 1.35 - 0.09, H + 0.14, -0.09, s * 1.35 + 0.09, H + 2.5, 0.09, 'WoodDark')
            for s in (-1, 1): b.k.hull([(x, H + 2.45 + v, z) for x in (-1.9, 1.9) for z, v in ((0, 1.0), (0, 0.88), (s * 1.6, 0.0), (s * 1.6, -0.12))], 'RoofSlateDark')
            b.k.tijolo(-1.45, H + 2.4, -0.08, 1.45, H + 2.56, 0.08, 'WoodDark')
            b.k.tijolo(-0.07, H + 2.5, -0.07, 0.07, H + 3.36, 0.07, 'WoodDark')
            manta(b, -1.86, 1.86, [(-1.6, H + 2.47), (0, H + 3.47), (1.6, H + 2.47)], 0.24, 0.35, semente=4)
            b.k.tube((0, H + 1.15, 0.95), (0, 0.9, 0.95), 0.025, None, 6, 'SteelGrayDark')
            for s0, s1, z in ((-1, 1, -1.35), (-1, 1, 1.35)): b.k.quina(-1.5, 0, z - 0.15, 1.5, 0.95, z + 0.15, 'CastleStone')
            for x in (-1.35, 1.35): b.k.quina(x - 0.15, 0, -1.2, x + 0.15, 0.95, 1.2, 'CastleStone')
            for q in range(7): b.k.tijolo(-1.2, 0.8, -1.2 + q * 0.343 + 0.01, 1.2, 0.88, -1.2 + (q + 1) * 0.343 - 0.01, ('PlankDark', 'WoodLight')[q % 2])
            b.solido(-1.5, 0, -1.5, 1.5, 0.95, 1.5)
            b.k.tube((0, 0.86, 0.95), (0, 1.0, 0.95), 0.09, None, 8, 'SteelGrayDark')
        b.k.quina(-59.0, 0.0, -53.6, -58.8, 2.6, -53.4, 'WoodDark')
        b.k.quina(-61.6, 0.0, -53.6, -61.4, 2.6, -53.4, 'WoodDark')
        b.solido(-61.6, 0, -53.6, -58.8, 2.6, -53.4)
        with b.frame(-60.2, 0, -53.5, 0):
            b.k.quina(-1.55, 1.45, 0.1, 1.55, 2.45, 0.2, 'TrinitDark')
            escrita(b, 'MINA DE PEDRA FRIA', 0, 2.12, 0.205, 0, 0.3, 'Hay', placa=(2.9, 0.5))
            escrita(b, 'SEM ACIDENTES HÁ 0 DIAS', 0, 1.7, 0.205, 0, 0.2, 'EyeWhite', placa=(2.9, 0.4))
            travesseiro(b, -1.55, 1.55, 2.43, 0.02, 0.28, 0.12, 3)
    o.depois.append(faz)
    for i in range(6): o.poe('trilho_reto', -78.4, -76 + i * 2.0, 0)
    o.poe('vagonete', -78.4, -73.4, 0, livre='em cima do trilho')
    o.poe('vagonete', -78.4, -70.6, 0, livre='em cima do trilho')
    for x, z, n, g in ((-62.0, -75.4, 'pallet_sacos', 0), (-64.0, -75.6, 'tambores_pallet', 12), (-81.4, -58, 'bobina_cabo', 0), (-75.6, -53.4, 'caixote', 20), (-74.4, -53.6, 'caixote', 0), (-80.6, -54.0, 'pilha_lenha', 0)): o.poe(n, x, z, g)
    o.poe('pf_treno', -66.6, -55.2, 70, semente=1)
    for x, z in ((-59.6, -68.6), (-74.8, -76.6)): o.poe('p_poste_rua', x, z, 180 if z < -70 else -90, alcance=16.0, forca=8.0)


def rua_viva(o):
    o.poe('pf_bonde', ruaX - 2.0, 45.5, 0, y=0.06)
    o.poe('pf_quiosque', 30.6, 7.0, -90, semente=0)
    o.poe('pf_quiosque', -3.6, -9.6, 20, semente=1)
    o.poe('braseiro', 28.6, 17.4, 0)
    for x, z, g in ((26.0, 20.2, 150), (31.6, 18.8, -115)): o.poe('pf_banco', x, z, g, semente=1)
    o.poe('pf_treno', 5.0, -10.4, 70, semente=0)
    for pts, g in (([(-86.4, -14.6), (-58, -14.6), (-36, -14.6)], 180), ([(4, -14.6), (26, -14.6)], 180)): rede_eletrica(o, pts, g)
    for x, z in ((-8.6, 20.6), (-8.6, 4.0), (-8.6, -9.0), (32.6, 20.6), (32.6, -6.0), (12, 25.6), (12, -11.8), (3, 25.6), (21, 25.6)): o.poe('pf_poste', x, z)
    for x, z, yaw in ((-23.4, 57.6, 90), (-23.2, -4, 90), (-23.2, 22, 90), (-36, -14.6, 180), (-58, -14.6, 180), (-86.4, -14.6, 180), (4, -14.6, 180), (26, -14.6, 180), (47.0, 21, -90), (47.0, -8, -90), (56, 28.2, 0), (76, 40.6, 180), (88, 28.2, 0), (-35.9, 84.5, 90), (-8.6, -52, -90), (-8.6, -76, -90), (-26.4, -89, 90), (-33, -57.8, 180), (-52, -57.8, 180)): o.poe('p_poste_rua', x, z, yaw, alcance=16.0, forca=8.0)
    for x, z in ((-66, -45.6), (-44, -45.6), (-30, -45.6), (4, -45.8), (46, -45.6), (68, -45.6), (52, -28.6), (74, -28.6)): o.poe('pf_poste', x, z)
    for x, z, g, i in ((-3.4, 21.6, 180, 0), (6, -5.2, 0, 1), (18, -5.2, 0, 0), (-5.0, 1.2, 90, 0), (-5.0, 12.8, 90, 1), (-60, -46.4, 0, 0), (-24.6 - 9, -46.4, 0, 1), (60, -46.4, 0, 0), (-40, -28.0, 180, 1), (30, -28.0, 180, 0), (66, -28.0, 180, 1), (-24.1, 12, 90, 1)): o.poe('pf_banco', x, z, g, semente=i)
    for x, z, g, i in ((-6.6, 23.8, 150, 0), (30.8, 22.6, -150, 1), (-33, 65.6, 90, 2), (72.4, 41.0, 190, 1)): o.poe('pf_boneco_neve', x, z, g, semente=i)
    for i, (x, z, g) in enumerate(((ruaX + 2.7, 48, 2), (22, 36.9, 91), (42.4, -8, 181), (-44, -17.1, 91), (ruaX - 2.7, -74, 1), (-31, -60.4, 92))): o.poe('pf_carro_neve', x, z, g, y=0.06, semente=i % 4)
    for tipo, x, z, g in (('carro', ruaX + 2.4, 18, 0), ('viatura', -78, -17.4, 90), ('viatura', -62.0, -22.6, -90), ('picape', 52, 36.4, 90), ('jipe', -62, -58.5, 90)): o.ponto(None, 'veiculo', tipo, x, o.terreno(x, z) + 0.06, z, g)
    for x, z, g, nome, outra in ((-9.0, 28.9, 0, 'RUA PRINCIPAL', 'RUA DO SINO'), (33.4, 28.9, 0, 'RUA DO CINEMA', 'RUA DO SINO'), (-23.2, -14.6, 90, 'RUA PRINCIPAL', 'RUA DO RIO'), (-23.2, -57.6, 90, 'RUA PRINCIPAL', 'RUA DA MINA')): o.poe('p_placa_rua', x, z, g, rua=nome, outra=outra)
    for x, z in ((-8.8, 39.8), (47, 28.0), (-55, -14.6), (-8.8, -48.6)): o.poe('p_hidrante', x, z)
    for i, (x, z) in enumerate(((-23.4, 26.6), (-8.9, 11.4), (24.5, 25.4), (47.0, 0), (-9.0, -57))): o.poe('p_lixeira_rua', x, z, semente=i % 3)
    for i, (x, z) in enumerate(((-46, 25.0), (-51.6, 23.2), (27.4, 63.0), (29.0, 59.4))): o.poe('p_saco_lixo', x, z, i * 40, semente=i % 3)
    for n, x, z, g in (('caixote', -47.6, 22.9, 12), ('caixote_aberto', -44, 22.8, 0), ('barril', 29.2, 63.2, 0), ('caixote', 27.4, 57.4, 0)): o.poe(n, x, z, g)
    for x, z, w in ((-50.0, 24.0, 90), (28.4, 62.0, 180)): o.ponto(None, 'gancho', 'entrega', x, o.terreno(x, z), z, w, 1.2, 1.2)
    o.poe('braseiro', -27.4, 25.0 - 2.0, 0)
    o.poe('bote', -30, -38.4, 32, y=gelo - 0.12, semente=1, livre='bote preso no gelo do rio')
    o.poe('bote', 44, -34.0, 100, y=gelo - 0.12, semente=0, livre='bote preso no gelo do rio')
    for x, z, n in ((64, -38, 'banqueta'), (65.2, -38.6, 'caixote')): o.poe(n, x, z, 20, y=gelo, livre='em cima do gelo do rio')


def pinhal(o):
    lista = [(-60, 24, 0), (-66, 30, 1), (-58, 36, 2), (-72, 22, 3), (-64, 44, 0), (-75, 38, 2), (-58, 52, 1), (-68, 56, 0), (-60, 68, 0), (-86, 18, 1), (-50, 83, 1), (-44, 86, 0), (-78, 50, 1),
        (0, 74, 0), (6, 82, 2), (16, 74, 1), (24, 78, 0), (14, 88, 3), (34, 72, 2), (44, 76, 0), (66, 72, 2), (2, 90, 1), (76, 62, 3), (-4, 76, 3), (-14, 89, 0), (-20, 89, 3),
        (92, 8, 0), (82, 6, 1), (90, -4, 2), (80, -6, 0), (86, -16, 3), (81, -14, 1),
        (5, -51.5, 1), (12, -52.4, 3), (16.6, -50.2, 0), (36, -51.4, 2), (42, -53, 1), (58, -56, 2), (66, -52.6, 1), (54, -70, 1), (52, -78, 0), (34, -83, 3), (18, -84, 0), (2, -78, 2), (0, -56, 3), (-4, -76, 1), (-3, -86, 0), (4, -88, 3), (72, -58, 0),
        (-32, -51.6, 3), (-42, -52.4, 1), (-88, -50, 0), (-87, -62, 2), (-66, -83, 1), (-78, -83, 3), (-56, -84, 0), (-39.5, -86, 3), (-30, -87, 1), (-92, -8, 1), (-54, -4, 3)]
    pes = []
    for i, (x, z, q) in enumerate(lista):
        y = min(o.terreno(x + a, z + b) for a in (-0.4, 0, 0.4) for b in (-0.4, 0, 0.4))
        o.poe('pf_pinheiro', x, z, i * 53, y=y, semente=q, **(dict(livre='raiz enterrada na encosta') if y > 0.02 or o.terreno(x + 1, z + 1) > 0.05 else {}))
        pes.append((x, y, z, i))

    def monta_pes():
        for x, y, z, i in pes:
            a, r_ = i * 1.9, 1.25 + 0.5 * ((i * 7) % 5) / 5
            monte(bloco('pes_%d_%d' % (round(x / 30), round(z / 30))), [(x - math.cos(a) * r_, z - math.sin(a) * r_), (x, z), (x + math.cos(a) * r_, z + math.sin(a) * r_)], r_ * 1.7, 0.34 + 0.12 * (i % 3), o.terreno, i)
    o.depois.append(monta_pes)
    o.poe('pf_boneco_neve', ruaX, -87, 0, semente=1)
    for x, z in ((-7.4, -12.2), (31.8, 13.2), (30.6, -1.0)): o.poe('pf_pinheiro', x, z, x * 9, semente=3)


def gente(o):
    for x, z, g, quem in ((-60, -14.4, 180, 'guarda'), (-80, -14.6, 180, 'guarda'), (52, 41.6, 180, 'guarda'), (-10.4, -3.0, -90, 'guarda'), (-46, 24.0, 90, 'capanga'), (28.4, 54.6, 180, 'capanga'), (-70, -57, 0, 'capanga'), (24, -62, 0, 'bicho'), (46, -62, 0, 'bicho'), (-50, 60, 0, 'bicho'), (86, -26.4, 0, 'bicho'), (-36, 86, 0, 'guarda')): o.posto(x, z, g, quem, 14, y=o.terreno(x, z))
    for x, z, tag in ((26.6, -3.0, 'Outdoor'), (0.2, 20.4, 'Outdoor'), (30.6, 10.2, 'Kitchen'), (-49, 24.6, 'General'), (28.0, 60.6, 'General'), (-72, -72, 'Tools'), (-80.4, -66, 'Tools'), (-68.4, -58.6, 'Tools'), (18.0, -57.6 - 3, 'Outdoor'), (47.0, -62.4, 'Outdoor'), (-34, -44.4, 'Outdoor'), (70, -44.4, 'Fishing')): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6)
    o.ponto(None, 'saque', 'Fishing', 4.0, o.terreno(4.0, -45.0), -45.0, 0, 0.6)
    for tipo, x, z, g in (('ferramentas', -66.4, -76.2, 0), ('mercado', -52.0, 25.0, 180)): o.ponto(None, 'caixa', tipo, x, o.terreno(x, z), z, g, 1, 1, 1)
    ronda(o, (-30, 0.06, 86), (-29, 0.06, 78), (-18, 0.06, 60), (-15, 0.06, 50), (-15, 0.06, 38), (-14, 0.06, 24), (-14, 0.06, 10), (-14, 0.06, -4), (-16, 0.06, -20), (0, 0.06, -20), (16, 0.06, -20), (30, 0.06, -20), (40, 0.06, -12), (40, 0.06, 2), (40, 0.06, 16), (40, 0.06, 34), (24, 0.06, 33), (10, 0.06, 33), (-4, 0.06, 33))


def boas_vindas(o):
    def faz():
        b = bloco('boas_vindas')
        with b.frame(-40.6, 0, 91.6, 24):
            b.k.quina(-2.9, -0.4, -0.4, 2.9, 0.5, 0.4, 'CastleStoneDark')
            for x in (-2.5, 2.5): b.k.quina(x - 0.18, 0.4, -0.18, x + 0.18, 3.0, 0.18, 'WoodDark')
            b.k.quina(-2.4, 0.95, -0.1, 2.4, 2.7, 0.1, 'TimberRed')
            for g in (0, 180):
                with b.frame(0, 0, 0, g):
                    escrita(b, 'PEDRA FRIA', 0, 2.2, 0.106, 0, 0.5, 'EyeWhite', placa=(4.5, 0.75))
                    escrita(b, '1.204 HABITANTES E MEIO', 0, 1.62, 0.106, 0, 0.24, 'Hay', placa=(4.4, 0.4))
                    escrita(b, 'LIMPE AS BOTAS', 0, 1.22, 0.106, 0, 0.22, 'Hay', placa=(4.4, 0.36))
            travesseiro(b, -2.45, 2.45, 2.68, -0.2, 0.2, 0.18, 2)
            for x in (-2.5, 2.5): travesseiro(b, x - 0.2, x + 0.2, 2.98, -0.2, 0.2, 0.14, 5)
            b.solido(-2.9, -0.4, -0.4, 2.9, 2.8, 0.4)
    o.depois.append(faz)
    o.ponto(None, 'luz', 'TorchGlow', -39.6, 1.6, 93.6, 0, 8.0, 2.4)


def fase(nome):
    if '-fases' not in args(): return
    with open(os.path.join(root, 'Logs', 'pf_fases.txt'), 'a') as f: f.write('%s %s\n' % (time.strftime('%H:%M:%S'), nome))


descolaTudo = OFICINA.descola
OFICINA.descola = lambda o, blocos: descolaTudo(o, {k: b for k, b in blocos.items() if not k.startswith(('fora', 'varal', 'montes', 'pes', 'campo'))})


def pedra_fria():
    o = Obra('pedra_fria', 'TUNDRA/', 'Pedra Fria')
    o.alcance = 100
    fase('comeca')
    chao = ruas(o)
    fase('antes escadas_do_gelo')
    escadas_do_gelo(o, chao)
    fase('antes junta')
    junta(o)
    covas_das_filhas(o)
    rio(o)
    ponte(o)
    rinque_(o)
    varais(o)
    montes(o)
    fase('antes bairro_alto')
    bairro_alto(o)
    mina(o)
    rua_viva(o)
    fase('antes pinhal')
    pinhal(o)
    boas_vindas(o)
    fase('antes gente')
    gente(o)
    o.ponto(None, 'marca', 'IceDark', 0, 0, -36, 0, 160, 0, 12)
    sitio(o, 'nivelado', 98, 16)
    o.vistas += [('chegada', (-30, 1.8, 92), (-16, 5, 40)), ('praca', (-9, 1.9, -11), (18, 5, 16)), ('praca2', (33, 1.9, 26), (4, 5, 0)), ('bonde', (-10.6, 1.8, 58), (-18, 2, 42)), ('ponte', (-6, 1.8, -27.6), (-18, 2, -40)), ('gelo', (30, gelo + 1.7, -36), (-20, 0, -36)), ('alto', (28, altoBairro + 1.8, -58), (8, 4, 10)), ('escadaria', (12, 1.8, -43.4), (28, 4, -58)), ('mina', (-48, 1.8, -60), (-72, 6, -66)), ('ceu', (-10, 95, -120), (0, 0, 5)), ('ceu2', (90, 60, 110), (0, 0, 10))]
    def medida(f):
        def roda(*a, **q):
            fase('> ' + getattr(f, '__qualname__', str(f)))
            return f(*a, **q)
        return roda
    if '-fases' in args():
        o.depois = [medida(f) for f in o.depois]
        for nome in ('confere_itens', 'confere_luz', 'monta', 'janelas_da_noite'): setattr(o, nome, medida(getattr(o, nome)))
        for nome in ('olha', 'tampa_cascos', 'descola', 'poe_longe', 'cabe_escritas', 'fecha', 'export'): setattr(OFICINA, nome, medida(getattr(OFICINA, nome)))
    fase('antes termina')
    def pesa():
        total = {}
        for b in ABISMO_base.blocos.values():
            for t, k in b.kits.items():
                if k.bm.is_valid: total[b.nome.split('_')[0] + ';' + t] = total.get(b.nome.split('_')[0] + ';' + t, 0) + sum(len(f.verts) - 2 for f in k.bm.faces)
        fase('PESO ' + ' '.join('%s=%d' % q for q in sorted(total.items(), key=lambda q: -q[1])[:40]))
    if '-fases' in args(): o.depois.append(pesa)
    o.termina()
    fase('fim')


if '-casas' in args():
    import traceback
    import LUGAR_tundra_pf_casas
    for nome, faz in LUGAR_tundra_pf_casas.casas.items():
        fase(nome)
        try: faz()
        except Exception: traceback.print_exc()
pedra_fria()
