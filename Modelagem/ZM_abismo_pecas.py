from ZM_deserto_rastros import *
import ZM_molde
from ZM_molde import trecho, letras
from ZM_moveis import tom
from ZM_natureza import familias, lente, ramo, de_frente
import ZM_deserto_pecas as P

nobres = {'cabeca_rei', 'vela_eterna', 'mostrador_elevador', 'maquete_cidadela', 'estilhaco', 'haste_sonda', 'trono', 'carro_queimado', 'helicoptero_caido', 'container', 'lustre_lume', 'relogio'}
atravessa = {'cadeira_leve', 'cadeira_giratoria', 'vaso_seco', 'computador_antigo', 'biombo', 'cadeira', 'lixeira'}
leveza, dieta = [False], [0.0095]
leves = {'trilho', 'pedra_numerada', 'estante_livros', 'balcao_lampadas', 'leitoril', 'retrato_rei', 'esqueleto', 'berco_cilindros', 'bomba_lume', 'poltronas', 'cesto_roupa', 'banco_vestiario', 'esqueleto', 'cadeira_leve', 'banco_espera', 'maquina_lanche', 'vagonete', 'mesa_comando', 'sinoptico', 'britador', 'esteira', 'quadro_mapa', 'corte_caverna', 'poste_nadir', 'computador_antigo', 'bebedouro', 'relogio', 'escora', 'mesa_lab', 'beliche', 'lixeira', 'chuveiro', 'cama_hospital', 'mesa_refeitorio', 'pia', 'mesa_escritorio', 'bancada_inox', 'armario_metal', 'prateleira_industrial'}
molda_antes = ZM_molde.molda
bloco_cheio, caixa_cheia, barra_cheia, torno_cheio, cano_cheio = ZM_molde.Peca.bloco, ZM_molde.Peca.caixa, ZM_molde.Peca.barra, ZM_molde.Peca.torno, ZM_molde.Peca.cano


def molda_nadir(nome, desenha, seed, variacao):
    antes = leveza[0]
    leveza[0] = nome not in nobres
    dieta[0] = 0.028 if nome in leves else 0.0205
    try: m = molda_antes(nome, desenha, seed, variacao)
    finally: leveza[0], dieta[0] = antes, 0.0095
    if nome in atravessa: m.solidos = []
    return m


def quina(ch): return 0.0 if leveza[0] and ch < dieta[0] else ch


def bloco_leve(self, x0, y0, z0, x1, y1, z1, cor, ch=0.0, em='k', topo=None, base=None): return bloco_cheio(self, x0, y0, z0, x1, y1, z1, cor, quina(ch), em, topo, base)


def caixa_leve(self, c, s, cor, ch=0.0, rot=(0, 0, 0), em='k', topo=None): return caixa_cheia(self, c, s, cor, quina(ch), rot, em, topo)


def barra_leve(self, a, b, w, h, cor, ch=0.0, em='k', giro=0.0): return barra_cheia(self, a, b, w, h, cor, quina(ch), em, giro)


def torno_leve(self, perfil, cor, lados=12, c=(0, 0, 0), eixo='y', tampas=(True, True), em='k', liso=True, volta=1.0, inicio=0.0):
    if leveza[0] and volta == 1.0:
        maior = max(r for r, _ in perfil)
        if maior < 0.022 and max(h for _, h in perfil) - min(h for _, h in perfil) < 0.03: return
        lados = min(lados, 5 if maior < 0.035 else 7 if maior < 0.09 else 10 if maior < 0.3 else 14 if maior < 0.9 else lados)
    return torno_cheio(self, perfil, cor, lados, c, eixo, tampas, em, liso, volta, inicio)


def cano_leve(self, pts, r, cor, lados=6, curva=0.0, tampas=(True, True), em='k', liso=True, fechado=False, achata=1.0):
    if leveza[0]:
        maior = max(r) if hasattr(r, '__len__') else r
        lados = min(lados, 4 if maior < 0.03 else 6 if maior < 0.07 else 8)
        if maior < 0.012: curva = 0.0
    return cano_cheio(self, pts, r, cor, lados, curva, tampas, em, liso, fechado, achata)


ZM_molde.molda = molda_nadir
ZM_molde.Peca.bloco, ZM_molde.Peca.caixa, ZM_molde.Peca.barra, ZM_molde.Peca.torno, ZM_molde.Peca.cano = bloco_leve, caixa_leve, barra_leve, torno_leve, cano_leve
familias.update({'LumeBlue': ('LumeBlue', 'LumeBlueDeep', 'LumeCyan'), 'LumeCyan': ('LumeCyan', 'LumeBlue', 'LumeWhite'), 'LumeViolet': ('LumeViolet', 'VeilDeep', 'LumeCyan'), 'NadirCrust': ('NadirCrust', 'NadirRedDark', 'NadirRed')})
P.mv.sombra.update({'HollowSteel': 'HollowSteelDark', 'AgedGold': 'AgedGoldDark', 'CastleBanner': 'CastleBannerDark', 'CastleRoof': 'CastleRoofDark', 'CastleStone': 'CastleStoneDark', 'CastleStoneLight': 'CastleStone', 'PlankDark': 'CharLeatherDark', 'PlankLight': 'PlankDark', 'Velvet': 'CharMouth', 'Concrete': 'ConcreteDark', 'NadirCrust': 'Black', 'LumeTeal': 'VerdigrisDark', 'PlasterOchre': 'BrassDark'})


def largura_texto(texto, h): return letras(texto, 0.012)[2] * h / 0.70


def placa_de(p, texto, c, h, cor='Brass', letra='CharLeatherDark', borda=0.6, fundo=0.012, limite=None, em='k', parafuso=None, afasta=0.0055):
    linhas = [texto] if isinstance(texto, str) else list(texto)
    w = max(largura_texto(t, h) for t in linhas)
    if limite and w + h * borda * 2 > limite:
        h *= limite / (w + h * borda * 2)
        w = max(largura_texto(t, h) for t in linhas)
    lx, ly = w / 2 + h * borda, (len(linhas) * 1.5 - 0.5) * h / 2 + h * borda * 0.85
    x, y, z = c
    p.bloco(x - lx, y - ly, z - 0.004, x + lx, y + ly, z + fundo, cor, min(0.006, fundo * 0.45))
    for i, t in enumerate(linhas): p.texto(t, (x, y + ((len(linhas) - 1) / 2 - i) * 1.5 * h, z + fundo + afasta), h, letra, em)
    if parafuso:
        for s in (-1, 1): p.torno([(h * 0.13, 0), (h * 0.09, 0.004)], parafuso, 5, (x + s * (lx - h * 0.26), y, z + fundo), 'z', (False, True), liso=False)
    return lx * 2, ly * 2


def eixos(d):
    d = Vector(d).normalized()
    u = d.cross(Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((1, 0, 0))).normalized()
    return d, u, d.cross(u)


def voronoi(rng, r, n, estica=1.0):
    pontos = []
    for _ in range(n * 40):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        q = (math.cos(a) * d * estica, math.sin(a) * d / estica)
        if len(pontos) < n and all(math.hypot(q[0] - w[0], q[1] - w[1]) > r * 1.25 / math.sqrt(n) for w in pontos): pontos.append(q)
    beira = max(10, int(math.sqrt(n) * 4.2))
    fora = [(math.cos(math.tau * i / beira) * r * rng.uniform(1.12, 1.42) * estica, math.sin(math.tau * i / beira) * r * rng.uniform(1.12, 1.42) / estica) for i in range(beira)]
    saida = []
    for i, c in enumerate(pontos):
        pol = [(c[0] + x * r * 2, c[1] + z * r * 2) for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        for q in pontos[:i] + pontos[i + 1:] + fora:
            mx, mz, nx, nz = (c[0] + q[0]) / 2, (c[1] + q[1]) / 2, q[0] - c[0], q[1] - c[1]
            novo = []
            for (ax, az), (bx, bz) in zip(pol, pol[1:] + pol[:1]):
                da, db = (ax - mx) * nx + (az - mz) * nz, (bx - mx) * nx + (bz - mz) * nz
                if da <= 0: novo.append((ax, az))
                if da * db < 0: novo.append((ax + (bx - ax) * da / (da - db), az + (bz - az) * da / (da - db)))
            pol = novo
            if len(pol) < 3: break
        if len(pol) >= 3: saida.append((c, pol))
    return saida


def placas(p, rng, r, alto, n=16, fenda=0.05, cor='NadirCrust', segunda='NadirRedDark', brasa='NadirRed', estica=1.0, acesa=True, desce=0.02):
    contorno = []
    for c, pol in voronoi(rng, r, n, estica):
        contorno += pol
        beira = math.hypot(c[0] / estica, c[1] * estica) / r
        h = alto * (1.15 - 0.85 * beira) * rng.uniform(0.55, 1.25)
        tx, tz = rng.uniform(-0.12, 0.12), rng.uniform(-0.12, 0.12)
        cx, cz = sum(q[0] for q in pol) / len(pol), sum(q[1] for q in pol) / len(pol)
        def aperta(q, f):
            d = math.hypot(q[0] - cx, q[1] - cz) or 1
            s = max(0.3, 1 - f / d)
            return cx + (q[0] - cx) * s, cz + (q[1] - cz) * s
        baixo = [(x, -desce, z) for x, z in (aperta(q, fenda * 0.4) for q in pol)]
        topo = [(x, max(0.02, h + (x - cx) * tx + (z - cz) * tz), z) for x, z in (aperta(q, fenda + h * 0.22) for q in pol)]
        tinta = segunda if rng.random() < 0.16 else cor
        p.aneis([baixo[::-1], topo[::-1]], tinta, (False, True))
    if not contorno: return
    m = 14
    forma = []
    for i in range(m):
        a = math.tau * i / m
        d = max((math.cos(a) * x + math.sin(a) * z for x, z in contorno), default=r)
        forma.append((math.cos(a) * d * 0.80, math.sin(a) * d * 0.80))
    p.face([(x, 0.0125, z) for x, z in reversed(forma)], brasa, 'g' if acesa else 'k')


def lasca(p, rng, a, d, r, comp, cor='NadirCrust', segunda='NadirRedDark', luz='NadirRed', brasa=1, lados=6, em='c', ponta=0.72):
    a = Vector(a)
    d, u, w = eixos(d)
    fase = rng.random()
    desvio = (rng.uniform(-0.35, 0.35) * r, rng.uniform(-0.35, 0.35) * r)
    raios = [rng.uniform(0.86, 1.12) for _ in range(lados)]
    def anel(t, f): return [a + d * comp * t + (u * math.cos(math.tau * (s + fase) / lados) + w * math.sin(math.tau * (s + fase) / lados)) * r * f * raios[s] for s in range(lados)]
    pico = a + d * comp + u * desvio[0] + w * desvio[1]
    linhas = [anel(0.0, 0.82), anel(ponta * 0.75, 1.0), anel(ponta, 0.94), [pico + (q - (a + d * comp * ponta)) * 0.04 for q in anel(ponta, 0.94)]]
    claras = {rng.randrange(lados) for _ in range(max(1, lados // 3))}
    p.aneis(linhas, lambda i, s: segunda if s in claras else cor, (True, True), em=em)
    for s in rng.sample(range(lados), min(brasa, lados)):
        q0, q1 = linhas[0][s].lerp(linhas[0][(s + 1) % lados], 0.5), linhas[1][s].lerp(linhas[1][(s + 1) % lados], 0.5)
        n = (linhas[1][(s + 1) % lados] - linhas[1][s]).cross(q1 - q0).normalized()
        if n.dot(q1 - (a + d * comp * ponta * 0.75)) < 0: n = -n
        lado = (linhas[1][(s + 1) % lados] - linhas[1][s]).normalized()
        pts, g = [], max(0.008, r * 0.12)
        for k in range(5):
            t = 0.12 + 0.86 * k / 4
            pts.append(q0.lerp(q1, t) + lado * r * rng.uniform(-0.22, 0.22) + n * 0.0075)
        for k in range(4):
            e0, e1 = g * (0.35 + 0.65 * math.sin(math.pi * (k + 0.2) / 4.6)), g * (0.35 + 0.65 * math.sin(math.pi * (k + 1.2) / 4.6))
            f = p.face([tuple(pts[k] - lado * e0), tuple(pts[k] + lado * e0), tuple(pts[k + 1] + lado * e1), tuple(pts[k + 1] - lado * e1)], luz, 'g')
            f.normal_update()
            if f.normal.dot(p.m.to_3x3() @ n) < 0: f.normal_flip()
    return pico


def viva(p, rng, a, d, r, comp, niveis=5, cor='NadirCrust', segunda='NadirRedDark', luz='NadirRed', lados=6, falta=0.08, grosso=None, fenda=None, ponta=0.64, afina=0.78, em='c', desvio=None):
    a = Vector(a)
    d, u, w = eixos(d)
    fase = rng.random()
    raios = [rng.uniform(0.84, 1.14) for _ in range(lados)]
    desvio = Vector(desvio) if desvio else u * rng.uniform(-0.4, 0.4) * r + w * rng.uniform(-0.4, 0.4) * r
    grosso, fenda = grosso or r * 0.1, fenda or min(0.13, r * 0.055)
    largo = lambda t: 1.0 - (1 - afina) * t / ponta if t <= ponta else afina * (1 - (t - ponta) / (1 - ponta)) + 0.015
    def ponto(s, t, f=1.0):
        q = math.tau * (s + fase) / lados
        return a + d * comp * t + desvio * max(0.0, (t - ponta) / (1 - ponta)) + (u * math.cos(q) + w * math.sin(q)) * r * f * raios[int(s) % lados] * largo(t)
    p.aneis([[ponto(s, t, 0.9) for s in range(lados)] for t in (0.0, ponta, 0.985)], luz, (False, True), em='g')
    pontas = [ponta * rng.uniform(0.86, 1.12) for _ in range(lados)]
    for s in range(lados):
        passo = ponta / niveis
        q = [(0.0, 0.0)]
        for i in range(1, niveis):
            meio, torto = (i + rng.uniform(-0.38, 0.38)) * passo, rng.uniform(-0.42, 0.42) * passo
            q.append((max(q[-1][0] + 0.02, meio - torto), max(q[-1][1] + 0.02, meio + torto)))
        q.append((max(pontas[s], q[-1][0] + 0.02), max(pontas[(s + 1) % lados], q[-1][1] + 0.02)))
        for (e0, d0), (e1, d1) in zip(q, q[1:]):
            if rng.random() < falta and e0 > 0.05: continue
            sai = 1.0 + (rng.uniform(0.0, 0.045) if rng.random() < 0.72 else rng.uniform(0.06, 0.15))
            placa(p, [ponto(s, e0, sai), ponto(s + 1, d0, sai), ponto(s + 1, d1, sai), ponto(s, e1, sai)], fenda, grosso, segunda if rng.random() < 0.13 else cor, a + d * comp * (e0 + d1) / 2, em)
        if rng.random() > falta: placa(p, [ponto(s, q[-1][0], 1.02), ponto(s + 1, q[-1][1], 1.02), a + d * comp + desvio], fenda, grosso, segunda if rng.random() < 0.2 else cor, a + d * comp * ponta, em)


def placa(p, pts, fenda, grosso, cor, dentro_, em='c'):
    pts = [Vector(q) for q in pts]
    c = sum(pts, Vector()) / len(pts)
    n = (pts[1] - pts[0]).cross(pts[-1] - pts[0]).normalized()
    if n.dot(c - dentro_) < 0:
        pts.reverse()
        n = -n
    def aperta(q, f):
        v = c - q
        return q + v * min(0.75, f / max(1e-6, v.length) * 1.5)
    topo = [aperta(q, fenda + grosso * 0.35) for q in pts]
    base_ = [aperta(q, fenda) - n * grosso * 1.5 for q in pts]
    p.aneis([base_, topo], cor, (False, True), em=em)


@peca
def crosta(p, rng, r=1.2, alto=0.16, superficie='chao', n=11, estica=1.0, lascas=2, acesa=True):
    with de_frente(p, superficie):
        placas(p, rng, r, alto, n, max(0.03, r * 0.035), estica=estica, acesa=acesa)
        for i in range(lascas):
            a, q = rng.random() * math.tau, r * rng.uniform(0.1, 0.6)
            lasca(p, rng, (math.cos(a) * q * estica, 0.0, math.sin(a) * q / estica), (math.cos(a) * rng.uniform(0.2, 0.6), 1, math.sin(a) * rng.uniform(0.2, 0.6)), r * rng.uniform(0.05, 0.09), r * rng.uniform(0.3, 0.55))
    p.soltos = True


@peca
def cacho(p, rng, h=1.4, n=7, superficie='chao', base=True, solido=True, aberto=38):
    with de_frente(p, superficie):
        if base: placas(p, rng, h * 0.42, h * 0.1, 7, 0.035)
        for i in range(n):
            a = math.tau * i / max(1, n - 1) + rng.uniform(-0.35, 0.35)
            q = 0 if i == 0 else h * rng.uniform(0.08, 0.26)
            t = math.radians(rng.uniform(0, 8) if i == 0 else rng.uniform(14, aberto))
            comp = h * (1.0 if i == 0 else rng.uniform(0.35, 0.78))
            lasca(p, rng, (math.cos(a) * q, -0.02, math.sin(a) * q), (math.cos(a) * math.sin(t), math.cos(t), math.sin(a) * math.sin(t)), h * (0.1 if i == 0 else rng.uniform(0.05, 0.085)), comp, brasa=2 if i == 0 else 1)
        if solido and h > 0.7: p.casco([(math.cos(math.tau * s / 6) * h * 0.24, y, math.sin(math.tau * s / 6) * h * 0.24) for s in range(6) for y in (0, h * 0.75)])
    p.soltos = True


@peca
def espinho(p, rng, h=4.0, n=5, r=0.5, superficie='chao', aberto=34, solido=True, base=True, raiz=0.1):
    with de_frente(p, superficie):
        if base: placas(p, rng, r * 3.0, r * 0.7, 11, 0.07)
        for i in range(n):
            a = math.tau * i / max(1, n - 1) + rng.uniform(-0.4, 0.4)
            q = 0 if i == 0 else r * rng.uniform(1.0, 1.9)
            t = math.radians(rng.uniform(2, 9) if i == 0 else rng.uniform(16, aberto))
            comp = h * (1.0 if i == 0 else rng.uniform(0.38, 0.74))
            raio = r * (1.0 if i == 0 else rng.uniform(0.45, 0.72))
            d = Vector((math.cos(a) * math.sin(t), math.cos(t), math.sin(a) * math.sin(t)))
            b, comp = Vector((math.cos(a) * q, 0.0, math.sin(a) * q)) - d * raiz, comp + raiz
            if raio > 0.3: viva(p, rng, b, d, raio, comp, max(2, round(comp / (raio * 3.1))))
            else: lasca(p, rng, b, d, raio, comp, brasa=2)
            if solido and i == 0: p.casco([tuple(b + d * comp * t_ + e * raio * 0.8 * s) for t_ in (0.0, 0.8) for s in (-1, 1) for e in eixos(d)[1:]])
        if solido: p.casco([(math.cos(math.tau * s / 7) * q, y, math.sin(math.tau * s / 7) * q) for s in range(7) for q, y in ((r * 2.2, 0.0), (r * 2.1, h * 0.2), (r * 1.4, h * 0.42))])
    p.soltos = True


@peca
def veias(p, rng, r=1.6, n=5, superficie='parede', grosso=0.05, folhas=False):
    with de_frente(p, superficie):
        placas(p, rng, r * 0.26, r * 0.06, 6, 0.03)
        for i in range(n):
            a = math.tau * i / n + rng.uniform(-0.35, 0.35)
            d = Vector((math.cos(a), 0, math.sin(a)))
            pts = ramo(p, rng, d * r * 0.16, d, r * rng.uniform(0.6, 1.0), grosso * rng.uniform(0.8, 1.2), 'NadirCrust', 5, 0.0, 4)
            for b, c in zip(pts[:-2], pts[1:-1]):
                lado = Vector(((c - b).z, 0, -(c - b).x)).normalized() * grosso * 0.22
                alto_ = Vector((0, grosso * 1.05, 0))
                f = p.face([tuple(b - lado + alto_), tuple(b + lado + alto_), tuple(c + lado + alto_ * 0.92), tuple(c - lado + alto_ * 0.92)], 'NadirRed', 'g')
                f.normal_update()
                if f.normal.dot(p.m.to_3x3() @ Vector((0, 1, 0))) < 0: f.normal_flip()
            if folhas and i % 2 == 0:
                q = pts[2]
                lasca(p, rng, q, (d.x * 0.7, 1.0, d.z * 0.7), grosso * rng.uniform(0.8, 1.3), r * rng.uniform(0.12, 0.24), brasa=1, lados=5)
    p.soltos = True


@peca
def lume(p, rng, h=1.4, n=7, cor='LumeBlue', superficie='chao', base='CavernRockDark', acesos=3):
    clara, funda, luz = familias[cor]
    with de_frente(p, superficie):
        lente(p, rng, h * 0.4, h * 0.13, base, 9, ((1.0, 0.0), (0.82, 0.7), (0.4, 1.0)), 0.2, liso=False)
        for i in range(n):
            a = math.tau * i / max(1, n - 1) + rng.uniform(-0.35, 0.35)
            q = 0 if i == 0 else h * rng.uniform(0.1, 0.26)
            t = math.radians(rng.uniform(0, 8) if i == 0 else rng.uniform(14, 40))
            comp = h * (1.0 if i == 0 else rng.uniform(0.35, 0.8))
            aceso = i in range(acesos)
            lasca(p, rng, (math.cos(a) * q, 0.0, math.sin(a) * q), (math.cos(a) * math.sin(t), math.cos(t), math.sin(a) * math.sin(t)), h * (0.12 if i == 0 else rng.uniform(0.06, 0.1)), comp, luz if aceso and i else clara, funda if not aceso else clara, luz, 0 if aceso and i else 1, em='g' if aceso and i else 'c')
        if h > 0.8: p.casco([(math.cos(math.tau * s / 6) * h * 0.24, y, math.sin(math.tau * s / 6) * h * 0.24) for s in range(6) for y in (0, h * 0.72)])
    p.soltos = True


def emblema_lume(p, x, y, z, s, cor='AgedGold', em='k'):
    gota = [(0, 1.05), (0.32, 0.38), (0.4, -0.05), (0.26, -0.42), (0, -0.58), (-0.26, -0.42), (-0.4, -0.05), (-0.32, 0.38)]
    p.face([(x + u * s, y + v * s, z) for u, v in reversed(gota)], cor, em)
    for i in (-1, 1):
        pts = [(x + u * i * s, y + v * s, z) for u, v in ((0.56, 0.75), (0.62, 0.2), (0.6, -0.35), (0.86, 0.2))]
        f = p.face(pts, cor, em)
        f.normal_update()
        if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()


def clausulas(p, x, y, z, s, cor='AgedGold', passo=2.6, em='k', quais=(0, 1, 2), vertical=False):
    def lugar(i, u, v): return (x - (i - (len(quais) - 1) / 2) * passo * s * (0 if vertical else 1) + u * s, y - (i - (len(quais) - 1) / 2) * passo * s * (1 if vertical else 0) + v * s, z)
    def pinta(pts):
        f = p.face(pts, cor, em)
        f.normal_update()
        if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()
    for i, q in enumerate(quais):
        L = lambda u, v: lugar(i, u, v)
        if q == 0:
            for a, b in ((-0.86, -0.7), (0.7, 0.86)): pinta([L(a, -0.9), L(b, -0.9), L(b, 0.35), L(a, 0.35)])
            n = 6
            for k in range(n):
                t0, t1 = math.pi * k / n, math.pi * (k + 1) / n
                pinta([L(math.cos(t0) * 0.86, 0.35 + math.sin(t0) * 0.6), L(math.cos(t1) * 0.86, 0.35 + math.sin(t1) * 0.6), L(math.cos(t1) * 0.7, 0.35 + math.sin(t1) * 0.44), L(math.cos(t0) * 0.7, 0.35 + math.sin(t0) * 0.44)])
            for k in range(4): pinta([L(-0.47 + k * 0.28, -0.9), L(-0.37 + k * 0.28, -0.9), L(-0.37 + k * 0.28, 0.5), L(-0.47 + k * 0.28, 0.5)])
            for v in (-0.5, 0.1): pinta([L(-0.7, v - 0.05), L(0.7, v - 0.05), L(0.7, v + 0.05), L(-0.7, v + 0.05)])
        elif q == 1:
            n = 14
            for k in range(n - 1):
                t0, t1 = math.tau * k / n + 0.5, math.tau * (k + 1) / n + 0.5
                pinta([L(math.cos(t0) * 0.88, math.sin(t0) * 0.88), L(math.cos(t1) * 0.88, math.sin(t1) * 0.88), L(math.cos(t1) * 0.7, math.sin(t1) * 0.7), L(math.cos(t0) * 0.7, math.sin(t0) * 0.7)])
            pinta([L(0.45, 0.28), L(1.08, 0.36), L(0.74, 0.86)])
            pinta([L(-0.1, -0.42), L(0.1, -0.42), L(0.1, 0.06), L(-0.1, 0.06)])
            pinta([L(math.cos(math.tau * k / 8) * 0.14, 0.25 + math.sin(math.tau * k / 8) * 0.14) for k in range(8)])
        else:
            pinta([L(-0.2, -0.9), L(0.2, -0.9), L(0.2, 0.1), L(-0.2, 0.1)])
            pinta([L(0, 1.0), L(-0.2, 0.55), L(-0.14, 0.26), L(0, 0.18), L(0.14, 0.26), L(0.2, 0.55)])
            pinta([L(-0.5, -0.9), L(0.5, -0.9), L(0.5, -0.76), L(-0.5, -0.76)])


def casca_membro(p, a, b, perfil, frente, cor, crista=0.0, lados=6, borda=None):
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    f = Vector(frente)
    f = (f - d * f.dot(d)).normalized()
    s = d.cross(f)
    linhas = []
    for t, r in perfil:
        c = a.lerp(b, t)
        linhas.append([c + (s * math.sin(q) + f * math.cos(q) * (1 + crista * max(0.0, math.cos(q)) ** 6)) * r for q in [math.tau * k / lados for k in range(lados)]])
    n = len(perfil)
    p.aneis(linhas, (lambda i, k: borda if borda and i in (0, n - 2) else cor), (True, True))


def punho_aco(p, a, d, palma, cor, borda='AgedGold'):
    a = Vector(a)
    y = Vector(d).normalized()
    z = Vector(palma)
    z = (z - y * z.dot(y)).normalized()
    x = y.cross(z)
    ponto = lambda u, v, w: a + x * u + y * v + z * w
    p.aneis([[ponto(sx * w, v, sz * t) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for v, w, t in ((-0.09, 0.062, 0.05), (-0.03, 0.044, 0.036), (0.05, 0.05, 0.034), (0.09, 0.048, 0.04))], cor)
    p.aneis([[ponto(sx * w, v, c + sz * t) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for v, w, t, c in ((0.08, 0.046, 0.022, 0.0), (0.125, 0.045, 0.02, 0.022), (0.12, 0.043, 0.018, 0.06))], tom(cor))


def elmo_em(p, c, s=1.0, cor='HollowSteel', borda='AgedGold', aceso=False, coroa=False, giro=(0, 0, 0)):
    with p.frame(c[0], c[1], c[2], *giro, scale=s):
        n = 10
        anel_ = lambda y, rx, rf, rt: [(math.sin(math.tau * k / n) * rx, y, math.cos(math.tau * k / n) * (rf if math.cos(math.tau * k / n) > 0 else rt)) for k in range(n)]
        p.aneis([anel_(-0.15, 0.1, 0.12, 0.1), anel_(-0.12, 0.112, 0.138, 0.11), anel_(0.0, 0.118, 0.142, 0.118), anel_(0.075, 0.112, 0.13, 0.115), anel_(0.13, 0.076, 0.084, 0.085), anel_(0.15, 0.02, 0.02, 0.025)], cor)
        for lado in (-1, 1): p.aneis([[(lado * x, y, z) for x, y, z in ((0.012, yy - g, 0.149), (0.075, yy - g, 0.121), (0.075, yy + g, 0.121), (0.012, yy + g, 0.149))] for yy, g in ((0.022, 0.013), (0.0221, 0.0125))], 'HollowGlow' if aceso else 'Black', (True, True), em='g' if aceso else 'k')
        p.aneis([[(-0.0115, y, z), (0.0115, y, z), (0.0115, y, z + 0.016), (-0.0115, y, z + 0.016)] for y, z in ((-0.13, 0.128), (0.0, 0.142), (0.08, 0.128), (0.128, 0.09), (0.15, 0.03), (0.13, -0.06), (0.07, -0.108))], borda, (True, True))
        for lado in (-1, 1):
            p.barra((lado * 0.006, 0.043, 0.15), (lado * 0.063, 0.043, 0.13), 0.013, 0.012, borda)
            p.barra((lado * 0.06, 0.043, 0.131), (lado * 0.104, 0.043, 0.085), 0.013, 0.012, borda)
        if coroa:
            m = 10
            p.aneis([[(math.sin(math.tau * k / m) * r, y, math.cos(math.tau * k / m) * r * 1.12) for k in range(m)] for r, y in ((0.121, 0.062), (0.128, 0.062), (0.134, 0.105), (0.126, 0.105))] + [[(math.sin(math.tau * k / m) * 0.121, 0.062, math.cos(math.tau * k / m) * 0.121 * 1.12) for k in range(m)]], 'AgedGold', (False, False))
            for k in range(m):
                q = math.tau * (k + 0.5) / m
                with p.frame(math.sin(q) * 0.13, 0.1, math.cos(q) * 0.146, math.degrees(q)): p.prisma([(-0.022, 0), (0.022, 0), (0.0, 0.05 if k % 2 else 0.075)], 'z', -0.005, 0.005, 'AgedGold')


def espada_em(p, a, d, comp=1.05, lado=(1, 0, 0), cor='HollowSteel', guarda='AgedGold', cabo='CharLeatherDark', larga=0.028):
    a = Vector(a)
    d = Vector(d).normalized()
    x = Vector(lado)
    x = (x - d * x.dot(d)).normalized()
    z = d.cross(x)
    pt = lambda u, v, w: a + x * u + d * v + z * w
    p.aneis([[pt(w, v, 0), pt(0, v, e), pt(-w, v, 0), pt(0, v, -e)] for v, w, e in ((0.0, larga, 0.007), (comp * 0.82, larga * 0.72, 0.006), (comp, 0.002, 0.001))], cor)
    p.aneis([[pt(sx * 0.115, v, sz * 0.013) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for v in (-0.026, 0.004)], guarda)
    p.cano([pt(0, -0.02, 0), pt(0, -0.2, 0)], [0.014, 0.0125], cabo, 6)
    p.bola(pt(0, -0.222, 0), 0.026, guarda, 0)


def escudo_em(p, x, y, z, s=0.6, giro=(0, 0, 0), cor='CastleBanner', segunda='CastleRoof', orla='AgedGold'):
    with p.frame(x, y, z, *giro, scale=s):
        borda_ = [(-0.5, 0.55), (-0.2, 0.6), (0.0, 0.62), (0.2, 0.6), (0.5, 0.55), (0.5, 0.05), (0.36, -0.36), (0.0, -0.7), (-0.36, -0.36), (-0.5, 0.05)]
        fundo_ = lambda u, v: 0.1 * (1 - (u / 0.55) ** 2)
        p.aneis([[(u * f, v * f, fundo_(u * f, v) + dz) for u, v in borda_] for f, dz in ((1.0, -0.05), (1.06, -0.03), (1.06, 0.005), (0.96, 0.012))], lambda i, k: 'PlankDark' if i == 0 else orla, (True, False))
        meio = (0, -0.02, 0.118)
        for i in range(len(borda_)):
            a_, b_ = borda_[i], borda_[(i + 1) % len(borda_)]
            pts = [meio, (b_[0] * 0.965, b_[1] * 0.965, fundo_(b_[0], 0) + 0.012), (a_[0] * 0.965, a_[1] * 0.965, fundo_(a_[0], 0) + 0.012)]
            f = p.face(pts, cor if (a_[0] + b_[0]) <= 0 else segunda)
            f.normal_update()
            if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()
        emblema_lume(p, 0, 0.02, 0.129, 0.3, orla)


def armadura_em(p, rng, pose='guarda', cor='HollowSteel', borda='AgedGold', aceso=False, coroa=False, tabardo='CastleBanner', faltam=()):
    esc = tom(cor)
    for s in (-1, 1):
        if ('perna', s) in faltam: continue
        tz, jt, qd = Vector((s * 0.13, 0.085, 0.0)), Vector((s * 0.125, 0.5, 0.03)), Vector((s * 0.09, 0.92, 0.0))
        p.aneis([[(s * 0.13 + sx * w, y, z) for sx, y in ((-1, 0.0), (1, 0.0), (1, h), (0.5, h + 0.016), (-0.5, h + 0.016), (-1, h))] for z, w, h in ((-0.075, 0.034, 0.05), (-0.03, 0.046, 0.075), (0.05, 0.05, 0.06), (0.13, 0.044, 0.038), (0.2, 0.012, 0.014))], cor)
        for zz in (0.08,): p.aneis([[(s * 0.13 + sx * 0.052, y, z) for sx, y in ((-1, 0.004), (1, 0.004), (1, 0.052 - (zz - 0.055) * 0.4), (0.5, 0.074 - (zz - 0.055) * 0.4), (-0.5, 0.074 - (zz - 0.055) * 0.4), (-1, 0.052 - (zz - 0.055) * 0.4))] for z in (zz, zz + 0.018)], esc)
        casca_membro(p, tz, jt, ((0.0, 0.052), (0.08, 0.056), (0.55, 0.068), (0.92, 0.06), (1.0, 0.064)), (0, 0, 1), cor, 0.16, 7, borda)
        casca_membro(p, jt, qd, ((0.03, 0.068), (0.2, 0.074), (0.75, 0.09), (1.0, 0.09)), (0, 0, 1), cor, 0.12, 7)
        p.bola((jt.x, jt.y, jt.z + 0.018), (0.078, 0.076, 0.078), esc, 0, liso=False)
        p.disco((jt.x, jt.y, jt.z + 0.094), 0.02, borda, 8)
    n = 10
    def tronco(y, rx, rf, rt, cr=0.0): return [(math.sin(math.tau * k / n) * rx, y, (math.cos(math.tau * k / n) * rf * (1 + cr * max(0.0, math.cos(math.tau * k / n)) ** 8) if math.cos(math.tau * k / n) > 0 else math.cos(math.tau * k / n) * rt)) for k in range(n)]
    for i, (y0, y1, a_, b_) in enumerate(((0.9, 1.02, 0.176, 0.155), (0.82, 0.93, 0.198, 0.176), (0.74, 0.85, 0.218, 0.196))): p.aneis([tronco(y0, a_, a_ * 0.86, a_ * 0.82), tronco(y1, b_, b_ * 0.84, b_ * 0.8)], esc if i == 1 else cor, (True, True))
    p.aneis([tronco(0.985, 0.152, 0.122, 0.112), tronco(1.02, 0.146, 0.12, 0.108, 0.1), tronco(1.14, 0.166, 0.142, 0.122, 0.2), tronco(1.3, 0.196, 0.168, 0.14, 0.16), tronco(1.43, 0.188, 0.134, 0.13, 0.05), tronco(1.5, 0.13, 0.094, 0.1), tronco(1.54, 0.09, 0.08, 0.08)], lambda i, k: borda if i in (0, 5) else cor)
    p.aneis([tronco(1.51, 0.106, 0.104, 0.1), tronco(1.6, 0.092, 0.104, 0.092)], cor)
    if tabardo:
        for frente_ in (1, -1):
            linhas = []
            for y, zf, w in ((1.44, 0.15, 0.1), (1.3, 0.19, 0.13), (1.04, 0.166, 0.125), (0.78, 0.21, 0.15), (0.5, 0.2 if frente_ > 0 else 0.18, 0.17)): linhas.append([(u * w * frente_, y + (0.0 if y > 0.55 else -0.06 * (1 - abs(u))), frente_ * (zf * (1.0 if frente_ > 0 else 0.93) - 0.05 * u * u + 0.012 * math.sin(y * 9 + u * 3))) for u in (-1, 0, 1)])
            p.folha(linhas, tabardo, 0.008, avesso=tom(tabardo))
        emblema_lume(p, 0, 1.24, 0.204, 0.085, borda)
    ombro = {s: Vector((s * 0.215, 1.44, 0.0)) for s in (-1, 1)}
    if pose == 'guarda': mao = {1: (Vector((0.27, 1.12, 0.12)), Vector((0.055, 1.02, 0.3)), Vector((-0.5, -0.5, 0.6))), -1: (Vector((-0.27, 1.12, 0.12)), Vector((-0.045, 1.09, 0.3)), Vector((0.5, -0.5, 0.6)))}
    elif pose == 'solta': mao = {s: (Vector((s * 0.29, 1.15, -0.03)), Vector((s * 0.29, 0.87, 0.05)), Vector((0, -1, 0.1))) for s in (-1, 1)}
    elif pose == 'lanca': mao = {1: (Vector((0.31, 1.16, 0.05)), Vector((0.36, 1.18, 0.3)), Vector((0.1, 0.3, 1))), -1: (Vector((-0.29, 1.15, -0.03)), Vector((-0.29, 0.87, 0.05)), Vector((0, -1, 0.1)))}
    else: mao = {s: (Vector((s * 0.33, 1.2, 0.04)), Vector((s * 0.36, 0.95, 0.14)), Vector((s * 0.1, -1, 0.35))) for s in (-1, 1)}
    for s in (-1, 1):
        if ('braco', s) in faltam: continue
        cot, pul, dirm = mao[s]
        casca_membro(p, ombro[s], cot, ((0.1, 0.058), (0.95, 0.05)), (0, 0, 1), cor, 0.0, 6)
        casca_membro(p, cot, pul, ((0.0, 0.052), (0.2, 0.058), (0.85, 0.042)), (0, 0, 1), cor, 0.0, 6, borda)
        p.bola(cot, (0.066, 0.064, 0.066), esc, 0, liso=False)
        fora = (cot - (ombro[s] + pul) / 2).normalized()
        punho_aco(p, pul, dirm, (-s, 0, 0.2), cor)
        for i, (r, dy, dx) in enumerate(((0.1, 0.03, 0.0), (0.09, -0.03, 0.024))):
            perfil = [(r, -0.03), (r * 1.02, -0.012), (r * 0.82, 0.03), (r * 0.42, 0.05)] if i == 0 else [(r, -0.03), (r * 1.02, -0.012), (r * 0.9, 0.016)]
            with p.frame(ombro[s].x + s * dx, ombro[s].y + dy, 0, 0, 0, -s * (18 + i * 14)): p.torno(perfil, esc if i == 1 else cor, 8, liso=False)
    if 'elmo' not in faltam: elmo_em(p, (0, 1.735, 0.005), 1.0, cor, borda, aceso, coroa)
    elif aceso: p.bola((0, 1.66, 0), (0.035, 0.09, 0.035), 'HollowGlow', 1, 'g')


@peca
def armadura(p, rng, pose='guarda', cor='HollowSteel', aceso=False, coroa=False, tabardo='CastleBanner', base='PlankDark', arma=True, faltam=(), etiqueta=''):
    alto = 0.0
    if base:
        p.bloco(-0.42, 0, -0.36, 0.42, 0.1, 0.44, 'CharLeatherDark', 0.012)
        p.bloco(-0.38, 0.1, -0.32, 0.38, 0.16, 0.4, base, 0.012)
        alto = 0.16
        p.bloco(-0.17, 0.03, 0.436, 0.17, 0.09, 0.452, 'Brass')
        if etiqueta: p.texto(etiqueta, (0, 0.06, 0.4585), 0.036, 'CharLeatherDark', largura=0.31)
        p.cano([(0, alto, -0.1), (0, 1.0 + alto, -0.05)], 0.014, 'MetalDark', 5)
    with p.frame(0, alto, 0):
        armadura_em(p, rng, pose, cor, 'AgedGold', aceso, coroa, tabardo, faltam)
        if arma and pose == 'guarda': espada_em(p, (0, 1.0, 0.37), (0, -1, 0.0), 0.98)
        if arma and pose == 'lanca':
            p.cano([(0.385, 0.0, 0.37), (0.385, 2.25, 0.37)], 0.016, 'WoodDark', 6)
            p.aneis([[(0.385 + x * w, y, 0.37 + z * w * 0.3) for x, z in ((-1, 0), (0, -1), (1, 0), (0, 1))] for y, w in ((2.2, 0.02), (2.32, 0.045), (2.56, 0.002))], cor)
    p.solido(-0.4, 0, -0.34, 0.4, 1.9 + alto, 0.42)
    p.soltos = True


@peca
def armadura_presa(p, rng, aceso=True, cor='HollowSteel'):
    for s in (-1, 1):
        p.barra((s * 0.34, 0, 0.5), (s * 0.34, 0.94, 0.42), 0.06, 0.06, 'MetalPlateDark')
        p.barra((s * 0.34, 0, -0.62), (s * 0.34, 1.02, -0.5), 0.06, 0.06, 'MetalPlateDark')
        p.barra((s * 0.34, 0.3, 0.47), (s * 0.34, 0.34, -0.58), 0.045, 0.045, 'MetalPlateDark')
    p.bloco(-0.4, 0.93, -1.02, 0.4, 0.99, 1.02, 'MetalPlate', 0.012)
    p.bloco(-0.36, 0.99, -0.98, 0.36, 1.03, 0.98, 'SteelGrayLight', 0.012)
    with p.frame(0, 1.19, 0.9, 0, -90): armadura_em(p, rng, 'mesa', cor, 'AgedGold', aceso, False, None)
    for z in (-0.52, -0.2, 0.18, 0.62): p.folha([[(x, y, z + q) for x, y in ((-0.41, 0.95), (-0.4, 1.12), (-0.24, 1.31 if z < 0.3 else 1.24), (0.0, 1.36 if z < 0.3 else 1.27), (0.24, 1.31 if z < 0.3 else 1.24), (0.4, 1.12), (0.41, 0.95))] for q in (-0.03, 0.03)], 'Leather', 0.012, False)
    p.solido(-0.4, 0, -1.02, 0.4, 1.3, 1.02)
    p.ponto('tampo', 0.3, 1.03, 0.9)
    p.soltos = True


@peca
def elmo(p, rng, cor='HollowSteel', suporte=True, coroa=False, aceso=False, etiqueta=True, deitado=False):
    if suporte:
        p.torno([(0.085, 0), (0.085, 0.018), (0.02, 0.03), (0.016, 0.16), (0.05, 0.19)], 'PlankDark', 10)
        elmo_em(p, (0, 0.33, 0), 1.0, cor, 'AgedGold', aceso, coroa)
    elif deitado: elmo_em(p, (0, 0.125, 0), 1.0, cor, 'AgedGold', aceso, coroa, (rng.uniform(-40, 40), 78, 0))
    else: elmo_em(p, (0, 0.15, 0), 1.0, cor, 'AgedGold', aceso, coroa)
    if etiqueta:
        p.cano([(0.11, 0.12 if not suporte else 0.3, 0.05), (0.15, 0.05, 0.12), (0.16, 0.012, 0.16)], 0.003, 'Rope', 3)
        with p.frame(0.18, 0.006, 0.2, 24): p.bloco(-0.035, 0, -0.055, 0.035, 0.007, 0.055, 'KhakiLight')
    p.soltos = True


@peca
def espada_mesa(p, rng, comp=1.0, etiqueta=True, cor='HollowSteel', guarda='AgedGold'):
    espada_em(p, (-comp * 0.38, 0.018, 0), (1, 0, 0), comp, (0, 0, 1), cor, guarda)
    if etiqueta:
        p.cano([(-comp * 0.46, 0.02, 0.02), (-comp * 0.44, 0.01, 0.1)], 0.003, 'Rope', 3)
        with p.frame(-comp * 0.44, 0.003, 0.15, 8): p.bloco(-0.035, 0, -0.055, 0.035, 0.007, 0.055, 'KhakiLight')
    p.soltos = True


@peca
def escudo_chao(p, rng, s=0.62, cor='CastleBanner', segunda='CastleRoof', tipo='encostado', etiqueta=False):
    if tipo == 'parede': escudo_em(p, 0, 0, 0.05 * s + 0.01, s, (0, 0, 0), cor, segunda)
    elif tipo == 'mesa': escudo_em(p, 0, 0.03, 0, s, (0, -90, 0), cor, segunda)
    else: escudo_em(p, 0, 0.7 * s, 0.02 + 0.13 * s, s, (0, -12, 0), cor, segunda)
    if etiqueta and tipo == 'mesa':
        with p.frame(0.36, 0.0, 0.3, 24): p.bloco(-0.035, 0, -0.055, 0.035, 0.007, 0.055, 'KhakiLight')
    p.soltos = True


@peca
def estandarte(p, rng, w=1.2, h=3.2, cor='CastleBanner', faixa='AgedGold', rasgado=0.0, tipo='lume', vara=True):
    if vara:
        p.cano([(-w / 2 - 0.16, 0, 0.12), (w / 2 + 0.16, 0, 0.12)], 0.028, 'WoodDark', 6)
        for s in (-1, 1): p.bola((s * (w / 2 + 0.18), 0, 0.12), 0.05, faixa, 0)
        for s in (-0.3, 0.3): p.cano([(s * w, 0.02, 0.0), (s * w, 0.02, 0.12)], 0.014, 'MetalDark', 4)
    n, m = 6, 6
    fim = [h * (1 - 0.16 * (1 - abs(2 * i / n - 1)) - rng.random() * rasgado) for i in range(n + 1)]
    linhas = [[((i / n - 0.5) * w, -fim[i] * j / m, 0.12 + 0.024 * math.sin(i * 1.6 + 1) * (j / m) * (2 * i / n - 1) ** 2) for i in range(n + 1)] for j in range(m + 1)]
    p.folha(linhas, cor, 0.01, avesso=tom(cor))
    for lado in (0, n):
        s = 1 if lado == 0 else -1
        for j in range(m):
            a, b = linhas[j][lado], linhas[j + 1][lado]
            f = p.face([(a[0], a[1], a[2] + 0.012), (b[0], b[1], b[2] + 0.012), (b[0] + s * 0.08, b[1], b[2] + 0.014), (a[0] + s * 0.08, a[1], a[2] + 0.014)], faixa)
            f.normal_update()
            if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()
    if tipo == 'lume': emblema_lume(p, 0, -h * 0.36, 0.139, w * 0.32, faixa)
    else: clausulas(p, 0, -h * 0.42, 0.139, w * 0.2, faixa, 2.5, vertical=True)
    p.soltos = True


@peca
def tapecaria(p, rng, w=4.2, h=2.6, tipo='rei', fundo='CastleRoofDark', moldura='CastleBanner'):
    p.cano([(-w / 2 - 0.2, h / 2 + 0.05, 0.05), (w / 2 + 0.2, h / 2 + 0.05, 0.05)], 0.035, 'WoodDark', 7)
    for s in (-1, 1): p.bola((s * (w / 2 + 0.22), h / 2 + 0.05, 0.05), 0.065, 'AgedGold', 0)
    p.bloco(-w / 2, -h / 2, 0.028, w / 2, h / 2 + 0.03, 0.046, moldura)
    e = 0.16
    x0, x1, y0, y1 = -w / 2 + e, w / 2 - e, -h / 2 + e, h / 2 - e
    b = y0 + h * 0.2

    def q(pts, cor, camada):
        f = p.face([(-x, y, 0.0465 + camada * 0.0065) for x, y in pts], cor)
        f.normal_update()
        if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()

    def caixa_(xa, xb, ya, yb, cor, camada): q([(xa, ya), (xb, ya), (xb, yb), (xa, yb)], cor, camada)
    n = int(w / 0.34)
    for i in range(n):
        for y in (-h / 2 + e / 2, h / 2 - e / 2): q([(-w / 2 + (i + 0.5) * w / n + dx, y + dy) for dx, dy in ((-0.05, 0), (0, -0.05), (0.05, 0), (0, 0.05))], 'AgedGold', 1)
    caixa_(x0, x1, y0, y1, fundo, 1)
    if tipo == 'tres':
        clausulas(p, 0, 0, 0.0595, h * 0.27, 'AgedGold', 2.6)
        p.soltos = True
        return
    caixa_(x0, x1, y0, b, 'CavernMossDark', 2)
    for cx, alto, lar in ((x0 + w * 0.12, 0.3, 0.16), (x1 - w * 0.14, 0.36, 0.2), (x1 - w * 0.3, 0.2, 0.1)):
        caixa_(cx - lar * w * 0.28, cx + lar * w * 0.28, b, b + h * alto * 0.6, 'CastleStone', 2)
        for k in (-1, 1):
            tx = cx + k * lar * w * 0.26
            caixa_(tx - w * 0.022, tx + w * 0.022, b, b + h * alto, 'CastleStoneLight', 3)
            q([(tx - w * 0.032, b + h * alto), (tx + w * 0.032, b + h * alto), (tx, b + h * (alto + 0.12))], 'CastleRoof', 3)
        caixa_(cx - w * 0.012, cx + w * 0.012, b, b + h * 0.1, 'TorchGlow', 4)
    if tipo == 'rei':
        cx = -w * 0.02
        q([(cx + 0.12, b + h * 0.3), (cx + 0.2, b + h * 0.26), (cx + 0.44, b + h * 0.5), (cx + 0.38, b + h * 0.54)], 'CastleBannerDark', 2)
        q([(cx - 0.3, b), (cx + 0.3, b), (cx + 0.16, b + h * 0.36), (cx - 0.16, b + h * 0.36)], 'CastleBanner', 3)
        q([(cx - 0.1, b + h * 0.36), (cx + 0.1, b + h * 0.36), (cx + 0.09, b + h * 0.46), (cx - 0.09, b + h * 0.46)], 'Skin', 3)
        q([(cx - 0.12, b + h * 0.45), (cx + 0.12, b + h * 0.45), (cx + 0.13, b + h * 0.54), (cx + 0.06, b + h * 0.49), (cx, b + h * 0.55), (cx - 0.06, b + h * 0.49), (cx - 0.13, b + h * 0.54)], 'AgedGold', 4)
        q([(cx + 0.41 + u * 0.15, b + h * 0.58 + v * 0.18) for u, v in ((0, -1), (0.8, -0.2), (0.5, 0.5), (0, 1.1), (-0.5, 0.5), (-0.8, -0.2))], 'LumeCyan', 4)
        for i in range(7):
            a = math.pi * (0.1 + 0.8 * i / 6)
            q([(cx + 0.41 + math.cos(a + k) * r, b + h * 0.58 + math.sin(a + k) * r * 1.1) for k, r in ((-0.05, 0.24), (0.05, 0.24), (0.0, 0.36))], 'LumeWhite', 3)
    else:
        q([(-0.42, b), (0.42, b), (0.36, b + h * 0.3), (0.2, b + h * 0.52), (0, b + h * 0.58), (-0.2, b + h * 0.52), (-0.36, b + h * 0.3)], 'LumeBlueDeep', 3)
        q([(-0.24, b), (0.24, b), (0.18, b + h * 0.34), (0, b + h * 0.46), (-0.18, b + h * 0.34)], 'LumeBlue', 4)
        q([(-0.09, b), (0.09, b), (0.05, b + h * 0.26), (0, b + h * 0.36), (-0.05, b + h * 0.26)], 'LumeCyan', 5)
        for i in range(8):
            u = (0.55 + (i // 2) * 0.13) * (1 if i % 2 else -1)
            caixa_(u - 0.035, u + 0.035, b, b + 0.2, ('CastleBanner', 'AgedGold', 'PlasterOchre')[i % 3], 5)
            caixa_(u - 0.028, u + 0.028, b + 0.2, b + 0.26, 'Skin', 5)
    p.soltos = True


@peca
def pedestal(p, rng, h=0.95, w=0.62, cor='CharLeatherDark', topo='Velvet', placa=''):
    a = w / 2
    p.bloco(-a - 0.05, 0, -a - 0.05, a + 0.05, min(0.08, h * 0.45), a + 0.05, 'Black', 0.014)
    if h > 0.4:
        p.bloco(-a - 0.02, 0.075, -a - 0.02, a + 0.02, 0.12, a + 0.02, 'AgedGoldDark', 0.012)
        p.bloco(-a, 0.115, -a, a, h - 0.09, a, cor, 0.016)
        p.bloco(-a - 0.015, h - 0.095, -a - 0.015, a + 0.015, h - 0.05, a + 0.015, 'Black', 0.012)
        for g in range(4):
            with p.frame(0, 0, 0, g * 90): p.bloco(-a + 0.07, 0.19, a - 0.004, a - 0.07, h - 0.165, a + 0.008, P.mv.tom(cor) if P.mv.tom(cor) != cor else 'PlankDark', 0.006)
    else: p.bloco(-a, min(0.08, h * 0.45) - 0.005, -a, a, h - 0.045, a, cor, 0.012)
    p.bloco(-a - 0.035, h - 0.052, -a - 0.035, a + 0.035, h, a + 0.035, 'AgedGoldDark', 0.014)
    p.bloco(-a + 0.03, h - 0.005, -a + 0.03, a - 0.03, h + 0.0075, a - 0.03, topo)
    if placa: placa_de(p, placa, (0, h * 0.66, a + 0.008), 0.05, 'Brass', 'Black', 0.55, 0.012, limite=w * 1.0, parafuso='AgedGoldDark')
    p.ponto('tampo', 0, h + 0.008, 0)
    p.solido(-a - 0.03, 0, -a - 0.03, a + 0.03, h, a + 0.03)


@trecho
def cordao(p, rng, pontos=((0, 0, 0), (1.6, 0, 0)), cor='Velvet', poste='AgedGold', caido=()):
    pts = [Vector(q) for q in pontos]
    for i, q in enumerate(pts):
        if i in caido:
            with p.frame(q.x, 0.03, q.z, rng.uniform(0, 360), 90): p.torno([(0.018, 0), (0.018, 0.9), (0.035, 0.93), (0.02, 0.97)], poste, 7)
            continue
        p.torno([(0.15, 0), (0.15, 0.02), (0.05, 0.045), (0.02, 0.06), (0.018, 0.88), (0.036, 0.9), (0.036, 0.93), (0.012, 0.97)], poste, 9, (q.x, 0, q.z))
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        if i in caido or i + 1 in caido: continue
        fio = []
        for k in range(7):
            t = k / 6
            fio.append(a.lerp(b, t) + Vector((0, 0.87 - 0.24 * math.sin(math.pi * t), 0)))
        p.cano(fio, 0.02, cor, 5)
    p.soltos = True


@peca
def vitrine_alta(p, rng, w=1.5, d=1.1, h=2.5, base=0.35, cor='CharLeatherDark', quebrada=False, texto='', luz=True, fundo=None):
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.07, d / 2 - 0.05, 'Black')
    p.bloco(-w / 2, 0.07, -d / 2, w / 2, base, d / 2, cor, 0.012)
    p.bloco(-w / 2 - 0.015, base, -d / 2 - 0.015, w / 2 + 0.015, base + 0.03, d / 2 + 0.015, 'AgedGoldDark', 0.006)
    y0 = base + 0.03
    p.bloco(-w / 2 + 0.04, y0 - 0.004, -d / 2 + 0.04, w / 2 - 0.04, y0 + 0.0075, d / 2 - 0.04, 'Velvet')
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.016) - 0.016, y0, sz * (d / 2 - 0.016) - 0.016, sx * (w / 2 - 0.016) + 0.016, h - 0.14, sz * (d / 2 - 0.016) + 0.016, 'AgedGoldDark')
    p.bloco(-w / 2, h - 0.14, -d / 2, w / 2, h, d / 2, cor, 0.012)
    if luz: p.bloco(-w * 0.3, h - 0.155, -0.05, w * 0.3, h - 0.142, 0.05, 'TorchGlow', em='g')
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.016) - 0.006, y0 + 0.002, -d / 2 + 0.034, s * (w / 2 - 0.016) + 0.006, h - 0.142, d / 2 - 0.034, 'Glass', em='v')
    if fundo: p.bloco(-w / 2 + 0.034, y0 + 0.002, -d / 2 + 0.006, w / 2 - 0.034, h - 0.142, -d / 2 + 0.024, fundo)
    else: p.bloco(-w / 2 + 0.034, y0 + 0.002, -d / 2 + 0.01, w / 2 - 0.034, h - 0.142, -d / 2 + 0.022, 'Glass', em='v')
    if not quebrada: p.bloco(-w / 2 + 0.034, y0 + 0.002, d / 2 - 0.022, w / 2 - 0.034, h - 0.142, d / 2 - 0.01, 'Glass', em='v')
    else:
        for i in range(7):
            x = -w / 2 + 0.06 + (w - 0.12) * i / 6
            p.prisma([(x - 0.07, y0), (x + 0.07, y0), (x + rng.uniform(-0.05, 0.05), y0 + rng.uniform(0.1, 0.45))], 'z', d / 2 - 0.02, d / 2 - 0.012, 'Glass', em='v')
    if texto:
        p.bloco(-w * 0.26, 0.13, d / 2 - 0.002, w * 0.26, 0.27, d / 2 + 0.012, 'Brass')
        p.texto(texto, (0, 0.2, d / 2 + 0.0185), 0.06, 'CharLeatherDark', largura=w * 0.48)
    p.ponto('tampo', 0, y0 + 0.008, 0)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.soltos = True


@peca
def trono(p, rng, cor='CastleStone', luz='CastleStoneLight', quebrado=False):
    p.bloco(-1.1, 0, -0.95, 1.1, 0.18, 1.25, 'CastleStoneDark', 0.03)
    p.bloco(-0.9, 0.17, -0.94, 0.9, 0.36, 0.95, cor, 0.03)
    p.bloco(-0.49, 0.35, -0.7, 0.49, 0.86, 0.49, cor, 0.03)
    p.almofada((0, 0.9, -0.06), 0.8, 0.12, 0.9, 'CastleBanner')
    for s in (-1, 1):
        p.bloco(s * 0.6 - 0.12, 0.35, -0.67, s * 0.6 + 0.12, 1.23, 0.51, cor, 0.03)
        p.bloco(s * 0.6 - 0.15, 1.22, -0.72, s * 0.6 + 0.15, 1.32, 0.56, luz, 0.02)
        p.torno([(0.15, -0.72), (0.15, -0.5)], luz, 10, (s * 0.6, 1.22, 1.06), 'z')
        p.prisma([(s * 0.62 - 0.14, 0.345), (s * 0.62 + 0.14, 0.345), (s * 0.62 + 0.14, 2.7 if not (quebrado and s > 0) else 1.9), (s * 0.62, 3.05 if not (quebrado and s > 0) else 2.0), (s * 0.62 - 0.14, 2.7 if not (quebrado and s > 0) else 1.8)], 'z', -0.92, -0.66, luz)
    p.prisma([(-0.5, 0.86), (0.5, 0.86), (0.5, 2.5), (0.26, 2.95), (0, 3.2), (-0.26, 2.95), (-0.5, 2.5)] if not quebrado else [(-0.5, 0.86), (0.5, 0.86), (0.5, 2.0), (0.2, 2.35), (0, 2.75), (-0.26, 2.95), (-0.5, 2.5)], 'z', -0.86, -0.7, cor)
    p.prisma([(-0.36, 1.05), (0.36, 1.05), (0.36, 2.3), (0, 2.68), (-0.36, 2.3)] if not quebrado else [(-0.36, 1.05), (0.36, 1.05), (0.36, 1.9), (0, 2.4), (-0.36, 2.3)], 'z', -0.705, -0.685, 'CastleBannerDark')
    emblema_lume(p, 0, 1.75, -0.678, 0.3)
    p.solido(-1.1, 0, -0.95, 1.1, 0.18, 1.25)
    p.solido(-0.9, 0.18, -0.85, 0.9, 0.36, 0.95)
    p.solido(-0.74, 0.36, -0.92, 0.74, 1.3, 0.55)
    p.solido(-0.74, 1.3, -0.92, 0.74, 3.0, -0.64)
    p.ponto('assento', 0, 0.95, 0.0)
    p.soltos = True


@peca
def maquete_cidadela(p, rng, r=1.5):
    n = 24
    volta = lambda q, y: [(math.cos(math.tau * i / n) * q, y, math.sin(math.tau * i / n) * q) for i in range(n)]
    p.torno([(r * 0.7, 0), (r * 0.72, 0.1), (r * 0.6, 0.16), (r * 0.62, 0.66), (r * 0.98, 0.76), (r, 0.84), (r * 0.97, 0.88)], lambda i, s: 'CharLeatherDark' if i in (0, 1, 2) else 'AgedGoldDark' if i == 4 else 'PlankDark', n, liso=False)
    p.torno([(r * 0.95, 0.86), (r * 0.95, 0.89)], 'LumeBlueDeep', n)
    niveis = ((0.78, 0.9, 1.0), (0.66, 1.0, 1.1), (0.52, 1.16, 1.3), (0.34, 1.34, 1.5))
    antes = 0.885
    for q, y, _ in niveis:
        m = 13
        raios = [r * q * rng.uniform(0.86, 1.08) for _ in range(m)]
        an = lambda f, yy: [(math.cos(math.tau * i / m) * raios[i] * f - 0.05, yy, math.sin(math.tau * i / m) * raios[i] * f) for i in range(m)]
        p.aneis([an(1.06, antes - 0.02), an(1.0, y)], lambda i, s: 'CavernRock' if s % 3 else 'CavernRockDark', (False, True))
        antes = y
    topo = niveis[-1][1]
    def torre(x, z, y, q, h, cone=True):
        p.torno([(q, y), (q * 0.94, y + h), (q * 1.14, y + h), (q * 1.14, y + h * 1.06)], 'CastleStoneLight', 8, (x, 0, z), liso=False)
        if cone: p.torno([(q * 1.22, y + h * 1.06), (0.002, y + h * 1.06 + q * 3.4)], 'CastleRoof', 8, (x, 0, z), liso=False)
        p.bloco(x - q * 0.2, y + h * 0.62, z + q * 0.85, x + q * 0.2, y + h * 0.76, z + q * 1.08, 'TorchGlow', em='g')
    for a, h in ((20, 0.3), (110, 0.36), (200, 0.3), (290, 0.42)): torre(math.cos(math.radians(a)) * r * 0.27 - 0.05, math.sin(math.radians(a)) * r * 0.27, topo - 0.02, 0.055, h)
    p.bloco(-0.22, topo - 0.02, -0.16, 0.12, topo + 0.24, 0.16, 'CastleStone', 0.008)
    p.prisma([(-0.18, topo + 0.24), (0.18, topo + 0.24), (0, topo + 0.4)], 'x', -0.24, 0.14, 'CastleRoofDark')
    torre(-0.05, 0.02, topo + 0.1, 0.075, 0.6)
    for i in range(3): p.bloco(-0.17 + i * 0.1, topo + 0.08, 0.158, -0.13 + i * 0.1, topo + 0.15, 0.168, 'TorchGlow', em='g')
    for q, y, m in ((0.44, niveis[2][1], 9), (0.6, niveis[1][1], 12)):
        for i in range(m):
            a = math.tau * (i + rng.uniform(-0.2, 0.2)) / m
            x, z, s = math.cos(a) * r * q - 0.05, math.sin(a) * r * q, rng.uniform(0.035, 0.055)
            with p.frame(x, y - 0.01, z, rng.uniform(0, 90)):
                p.bloco(-s, 0, -s * 0.8, s, s * 1.4, s * 0.8, ('PlasterCream', 'CastleStoneLight', 'PlasterOchre')[i % 3])
                p.prisma([(-s, s * 1.4), (s, s * 1.4), (0, s * 2.5)], 'x', -s * 1.1, s * 1.1, 'CastleRoof' if i % 2 else 'RoofTile')
    for i in range(6):
        a = math.tau * i / 6
        p.cano([(math.cos(a) * r * 0.93, 0.88, math.sin(a) * r * 0.93), (math.cos(a) * r * 0.93, 2.3, math.sin(a) * r * 0.93)], 0.014, 'AgedGoldDark', 5)
    p.torno([(r * 0.915, 0.89), (r * 0.915, 2.28)], 'Glass', n, em='v', tampas=(False, False))
    p.torno([(r * 0.96, 2.28), (r * 0.96, 2.34), (r * 0.5, 2.42)], 'AgedGoldDark', n, liso=False)
    p.torno([(r * 0.3, 2.262), (r * 0.3, 2.279)], 'TorchGlow', 12, em='g')
    p.casco([(math.cos(math.tau * s / 10) * r, y, math.sin(math.tau * s / 10) * r) for s in range(10) for y in (0, 2.4)])
    p.ponto('borda', 0, 0.885, r * 0.97)
    p.soltos = True


@peca
def pedra_numerada(p, rng, n=6, cor='CastleStone', palete=True, w=1.1):
    y = 0.0
    if palete:
        for q in range(5): p.bloco(-w / 2 - 0.05, 0.1, -0.5 + q * 0.21, w / 2 + 0.05, 0.125, -0.34 + q * 0.21, 'PlankLight' if q % 2 else 'PlankDark')
        for x in (-w / 2 + 0.04, 0, w / 2 - 0.04): p.bloco(x - 0.045, 0, -0.5, x + 0.045, 0.1, 0.5, 'PlankDark')
        y = 0.125
    faixas_ = [(3, 0.34), (2, 0.32), (1, 0.3)]
    feito = 0
    for linha, (m, h) in enumerate(faixas_):
        for i in range(m):
            if feito >= n: break
            for zz in (-0.24, 0.24) if linha < 2 else (0.0,):
                if feito >= n: break
                lx = w / 3 - 0.03
                x = (i - (m - 1) / 2) * w / 3
                with p.frame(x + rng.uniform(-0.01, 0.01), y, zz, rng.uniform(-3, 3)):
                    p.bloco(-lx / 2, 0, -0.21, lx / 2, h, 0.21, (cor, 'CastleStoneLight', 'CastleStoneDark')[(feito * 5) % 3], 0.02)
                    p.bloco(-0.09, h * 0.32, 0.206, 0.09, h * 0.68, 0.2165, 'EyeWhite')
                    p.texto('C%d' % (41 + (feito * 17) % 58), (0, h * 0.5, 0.223), 0.07, 'HullRed', largura=0.16)
                feito += 1
        y += h
    p.solido(-w / 2 - 0.04, 0, -0.5, w / 2 + 0.04, min(y, 1.1), 0.5)
    p.soltos = True


@peca
def vela(p, rng, h=0.2, r=0.03, acesa=True, prato=True, luz=0.0, cor='MushroomCream'):
    b = 0.0
    if prato:
        p.torno([(0.05, 0), (0.075, 0.012), (0.068, 0.014), (0.03, 0.01)], 'BrassDark', 9)
        b = 0.01
    p.torno([(r, b), (r * 1.02, b + h * 0.8), (r * 0.94, b + h), (r * 0.6, b + h - 0.006)], cor, 8)
    for i in range(3):
        a = rng.random() * math.tau
        p.cano([(math.cos(a) * r, b + h * 0.96, math.sin(a) * r), (math.cos(a) * r * 1.12, b + h * rng.uniform(0.4, 0.7), math.sin(a) * r * 1.12)], [0.006, 0.0095], cor, 4)
    if acesa:
        chama(p, 0, b + h, 0, max(0.8, r / 0.035))
        if luz: p.luz(0, b + h + 0.2, 0, 'TorchGlow', luz, 1.6, 0.25, 2.2)
    else: pavio(p, 0, b + h, 0, max(0.8, r / 0.035))
    p.soltos = True


def pavio(p, x, y, z, s=1.0):
    p.cano([(x, y - 0.006 * s, z), (x + 0.002 * s, y + 0.02 * s, z)], 0.0045 * s, 'Soot', 4)


def chama(p, x, y, z, s=1.0):
    pavio(p, x, y, z, s)
    anel = lambda yy, rr, t: [(x + math.cos(math.tau * (i + t) / 6) * rr * s, y + yy * s, z + math.sin(math.tau * (i + t) / 6) * rr * s) for i in range(6)]
    p.aneis([anel(0.008, 0.007, 0.0), anel(0.03, 0.019, 0.15), anel(0.058, 0.015, 0.3), anel(0.085, 0.007, 0.45), anel(0.115, 0.0004, 0.6)], 'Fire', (True, True), True, 'g')
    p.aneis([anel(0.002, 0.009, 0.5), anel(0.022, 0.0205, 0.65), anel(0.042, 0.012, 0.8), anel(0.062, 0.0004, 0.95)], 'Flash', (True, True), True, 'g')


@peca
def placa_nadir(p, rng, texto='MUSEU DO REINO', sub='', h=0.2, cor='ClothNavy', letra='EyeWhite', luminosa=False, w=None):
    linhas = texto.split('\n')
    maior = max(P.letras(t, 0.012)[2] for t in linhas) * h / 0.7
    w = w or maior + h * 1.7
    alto = h * (1.2 + 1.45 * len(linhas)) + (h * 0.85 if sub else 0)
    p.bloco(-w / 2, -alto / 2, 0, w / 2, alto / 2, 0.035, cor, 0.008)
    for y0, y1 in ((-alto / 2 + 0.014, -alto / 2 + 0.032), (alto / 2 - 0.032, alto / 2 - 0.014)): p.bloco(-w / 2 + 0.016, y0, 0.03, w / 2 - 0.016, y1, 0.0405, 'AgedGold')
    for s in (-1, 1): p.torno([(0.013, 0), (0.013, 0.004), (0.007, 0.008)], 'MetalLight', 6, (s * (w / 2 - 0.045), 0, 0.034), 'z', (False, True), liso=False)
    y = alto / 2 - h * 1.15
    for t in linhas:
        p.texto(t, (0, y, 0.0415), h, letra, 'g' if luminosa else 'k', largura=w - h * 0.6)
        y -= h * 1.45
    if sub: p.texto(sub, (0, y + h * 0.18, 0.0415), h * 0.5, 'AgedGold', largura=w - h * 0.6)


inteiras.update({'crosta', 'cacho', 'espinho', 'veias', 'lume', 'armadura', 'armadura_presa', 'elmo', 'espada_mesa', 'escudo_chao', 'estandarte', 'tapecaria', 'trono', 'maquete_cidadela', 'vela', 'placa_nadir', 'pedra_numerada', 'vitrine_alta', 'pedestal', 'cordao'})
Kit.entram |= {'crosta', 'cacho', 'espinho', 'veias', 'lume'}
