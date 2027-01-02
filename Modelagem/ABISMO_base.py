import os, re, shutil, subprocess
import DEADZONE_base as alicerce
from DEADZONE_base import *
from mathutils.bvhtree import BVHTree
import MATERIA

aguas_feitas, faces_de_telhado, oitoes_feitos = [], [], []
telha_da_agua = {}
postos_, fundo_ = [], [0]
blocos, avisos, solidos_de, escritos, sem_texto, aberturas, encostados = {}, [], [], set(), [], [], []
pasta = 'ABISMO/'

estilos = {
    'castelo': dict(base='CastleStone', tons=('Concrete', 'StoneBlock', 'StoneDust', 'Concrete', 'StoneBlock'), raros=('Scree', 'ConcreteDark'), topo='CastleStoneLight', moldura='CastleStoneLight', vao='StoneBlock', fiada=0.66, pedra=(0.8, 1.9), tinta=0.18, relevo=0.21, alto=0.055),
    'forte': dict(base='CastleStone', tons=('StoneBlock', 'Concrete', 'StoneDust', 'Concrete'), raros=('ConcreteDark', 'Gravel', 'Scree'), topo='CastleStoneLight', moldura='CastleStoneLight', vao='StoneBlock', fiada=0.86, pedra=(1.0, 2.4), tinta=0.12, relevo=0.27, alto=0.085),
    'escuro': dict(base='CastleStoneDark', tons=('StoneBlockDark', 'RockMid', 'SlateRock', 'ConcreteDark'), raros=('RockDark', 'CavernRockLight'), topo='CastleStone', moldura='CastleStone', vao='StoneBlockDark', fiada=0.7, pedra=(0.8, 2.0), tinta=0.16, relevo=0.16, alto=0.06),
    'fundacao': dict(base='CastleStoneDark', tons=('StoneBlockDark', 'ConcreteDark', 'SlateRock'), raros=('RockDark', 'MossRock', 'BasaltLight'), topo='CastleStone', moldura='CastleStone', vao='StoneBlockDark', fiada=1.0, pedra=(1.2, 2.8), tinta=0.12, relevo=0.25, alto=0.11),
    'sala': dict(base='CastleStone', tons=('StoneBlock', 'Concrete', 'StoneDust'), raros=('Scree', 'ConcreteDark'), topo='CastleStoneLight', moldura='CastleStoneLight', vao='StoneBlock', fiada=0.6, pedra=(0.8, 1.7), tinta=0.13, relevo=0.05, alto=0.035),
    'nobre': dict(base='CastleStoneLight', tons=('FloorTile', 'Concrete', 'FloorTile'), raros=('CastleStone', 'StoneDust'), topo='CastleStoneLight', moldura='CastleStone', vao='FloorTile', fiada=0.7, pedra=(0.9, 2.0), tinta=0.12, relevo=0.035, alto=0.035),
    'reboco': dict(base='PlasterWhite', tons=('Marble', 'PlasterWhite'), raros=('CastleStone', 'StoneDust', 'Scree'), topo='CastleStoneLight', moldura='CastleStone', vao='FloorTile', fiada=0.5, pedra=(0.5, 1.1), tinta=0.03, relevo=0.04, alto=0.03),
    'reboco_creme': dict(base='PlasterCream', tons=('PlasterCream', 'PlasterOchre'), raros=('CastleStone', 'StoneDust', 'Scree'), topo='CastleStoneLight', moldura='WoodDark', vao='PlasterCream', fiada=0.5, pedra=(0.5, 1.1), tinta=0.03, relevo=0.045, alto=0.03),
    'cripta': dict(base='CavernRockLight', tons=('SlateRock', 'RockMid', 'StoneBlockDark'), raros=('CavernRock', 'CavernMossDark'), topo='CastleStoneDark', moldura='CastleStoneDark', vao='SlateRock', fiada=0.62, pedra=(0.7, 1.7), tinta=0.18, relevo=0.12, alto=0.05),
    'caverna': dict(base='CavernRock', tons=('SlateDark', 'CavernRockLight', 'CavernRock'), raros=('CavernRockDark',), topo='CavernRockLight', moldura='CastleStoneDark', vao='CavernRock', fiada=0.8, pedra=(0.8, 1.8), tinta=0.3, relevo=0.2, alto=0.08),
    'tijolo': dict(base='Brick', tons=('Scree', 'Clay', 'TimberRed'), raros=('RoofShingleDark', 'CastleStone'), topo='CastleStone', moldura='CastleStone', vao='Brick', fiada=0.3, pedra=(0.4, 0.8), tinta=0.12, relevo=0.1, alto=0.025),
    'tabua': dict(base='PlankDark', tons=('WoodDark', 'PlankDark'), raros=('WoodLight', 'RoofShingleDark'), topo='WoodDark', moldura='WoodDark', vao='WoodDark', fiada=0.28, pedra=(1.2, 3.0), tinta=0.4, relevo=0.12, alto=0.02),
    'paredao': dict(base='CastleStone', tons=('Concrete', 'StoneBlock', 'StoneDust', 'Concrete'), raros=('Scree', 'ConcreteDark'), topo='CastleStoneLight', moldura='CastleStoneLight', vao='StoneBlock', fiada=1.0, pedra=(1.3, 3.0), tinta=0.02, relevo=0.045, alto=0.075),
    'nave': dict(base='CastleStoneLight', tons=('FloorTile', 'Concrete', 'StoneDust'), raros=('CastleStone', 'StoneBlock'), topo='CastleStoneLight', moldura='CastleStone', vao='FloorTile', fiada=0.95, pedra=(1.2, 2.6), tinta=0.1, relevo=0.03, alto=0.04),
    'liso': dict(base='CastleStone', tons=('CastleStone',), raros=('CastleStone',), topo='CastleStoneLight', moldura='CastleStoneLight', vao='CastleStone', fiada=1.0, pedra=(1, 2), tinta=0.0, relevo=0.0, alto=0.0)}
sombras = {'CastleStone': 'CastleStoneDark', 'CastleStoneLight': 'CastleStone', 'CastleStoneDark': 'RockDark', 'CastleRoof': 'CastleRoofDark', 'CastleBanner': 'CastleBannerDark', 'AgedGold': 'AgedGoldDark', 'WoodLight': 'WoodDark', 'WoodDark': 'RoofShingleDark', 'HollowSteel': 'HollowSteelDark', 'PlankLight': 'PlankDark', 'PlankDark': 'WoodDark', 'CavernRock': 'CavernRockDark', 'CavernRockLight': 'CavernRock', 'Velvet': 'CastleBannerDark', 'ClothNavy': 'CastleRoofDark', 'MetalDark': 'Black'}


def estilo(nome, **muda):
    e = dict(estilos[nome] if isinstance(nome, str) else nome)
    e.update(muda)
    return e


def tom(cor): return sombras.get(cor, cor)


class Camada(Kit):
    def __init__(self, nome, pilha):
        super().__init__(nome)
        self.stack = pilha

    def quad(self, a, b, c, d, cor):
        m, novo = self.stack[-1], self.bm.verts.new
        f = self.bm.faces.new((novo(m @ Vector(a)), novo(m @ Vector(b)), novo(m @ Vector(c)), novo(m @ Vector(d))))
        f.material_index = self.slot(cor)
        return f

    def tri(self, a, b, c, cor):
        m, novo = self.stack[-1], self.bm.verts.new
        f = self.bm.faces.new((novo(m @ Vector(a)), novo(m @ Vector(b)), novo(m @ Vector(c))))
        f.material_index = self.slot(cor)
        return f

    def pol(self, pts, cor):
        m, novo = self.stack[-1], self.bm.verts.new
        f = self.bm.faces.new([novo(m @ Vector(p)) for p in pts])
        f.material_index = self.slot(cor)
        return f

    def tijolo(self, x0, y0, z0, x1, y1, z1, cor, sem='', topo=None):
        v = [(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
        for letra, q in (('e', (0, 1, 3, 2)), ('d', (4, 6, 7, 5)), ('b', (0, 4, 5, 1)), ('c', (2, 3, 7, 6)), ('t', (0, 2, 6, 4)), ('f', (1, 5, 7, 3))):
            if letra not in sem: self.quad(*(v[i] for i in q), topo if topo and letra == 'c' else cor)

    def almofada(self, u0, u1, v0, v1, z, alto, chanfro, lado, cor, borda=None):
        c = min(chanfro, (u1 - u0) * 0.3, (v1 - v0) * 0.3)
        s = z + lado * alto
        a, b, d, e = (u0, v0, z), (u1, v0, z), (u1, v1, z), (u0, v1, z)
        f, g, h, i = (u0 + c, v0 + c, s), (u1 - c, v0 + c, s), (u1 - c, v1 - c, s), (u0 + c, v1 - c, s)
        borda = borda or cor
        faces = [(f, g, h, i, cor), (a, b, g, f, borda), (d, e, i, h, borda), (b, d, h, g, borda), (e, a, f, i, borda)]
        for p, q, r, t, k in faces: self.quad(p, q, r, t, k) if lado > 0 else self.quad(p, t, r, q, k)


class Bloco:
    nomes = {'k': 'malha;%s', 'kp': 'malha;%s.perto', 'kl': 'malha;%s.longe', 'd': 'malha;%s.detalhe', 'm': 'malha;%s.moveis', 'g': 'brilho;%s', 'mg': 'brilho;%s.moveis', 'v': 'vidro;%s', 'mv': 'vidro;%s.moveis', 'vt': 'vitral;%s', 'mvt': 'vitral;%s.moveis', 'c': 'cristal;%s', 'mc': 'cristal;%s.moveis', 'a': 'agua;%s', 'ma': 'agua;%s.moveis', 'gn': 'brilho;%s.noite', 'pv': 'previa;%s', 't': 'terra;%s'}
    nomes.update({q + lado: nome + '.letra' + lado for q, nome in list(nomes.items()) if q in ('k', 'd', 'm', 'g', 'mg') for lado in 'NE'})
    espelhada = False

    def __init__(self, nome):
        self.nome, self.pilha, self.kits = nome, [Matrix()], {}

    def __getattr__(self, tag):
        if tag not in Bloco.nomes: raise AttributeError(tag)
        kits = self.__dict__['kits']
        if tag not in kits:
            nome = Bloco.nomes[tag] % self.nome
            kits[tag] = Camada(nome.split('.')[0] + '.chama' + ('.letra' + tag[-1] if tag[-1] in 'NE' else '') if self.nome.startswith('chama_') and tag != 'pv' else nome, self.pilha)
        return kits[tag]

    @property
    def mat(self): return self.pilha[-1]

    def frame(self, x=0, y=0, z=0, yaw=0, pitch=0, roll=0, scale=1.0):
        self.pilha.append(self.pilha[-1] @ at(x, y, z, yaw, pitch, roll, scale))
        return self

    def __enter__(self): return self

    def __exit__(self, *_): self.pilha.pop()

    def solido(self, x0, y0, z0, x1, y1, z1): Kit.solids.append([self.mat @ Vector((x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)])

    def casco(self, pts): Kit.solids.append([self.mat @ Vector(p) for p in pts])

    def marca(self, tipo, tag, x, y, z, yaw=0.0, a=0.0, b=0.0, c=0.0):
        q = self.mat @ Vector((x, y, z))
        way = self.mat.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
        return spot(tipo, q.x, q.y, q.z, math.degrees(math.atan2(way.x, way.z)), (a, b, c), tag)

    def triangulos(self): return sum(len(f.verts) - 2 for k in self.kits.values() if k.bm.is_valid for f in k.bm.faces)


class de_telhado:
    def __init__(self, b): self.b = b

    def __enter__(self): self.antes = {k: len(q.bm.faces) for k, q in self.b.kits.items()}

    def __exit__(self, *_):
        for k, q in self.b.kits.items(): faces_de_telhado.append((q, self.antes.get(k, 0), len(q.bm.faces)))


def bloco(nome):
    if nome not in blocos: blocos[nome] = Bloco(nome)
    return blocos[nome]


def comeca():
    reset()
    Bloco.espelhada = False
    blocos.clear()
    aguas_feitas.clear()
    telha_da_agua.clear()
    postos_.clear()
    fundo_[0] = 0
    faces_de_telhado.clear()
    oitoes_feitos.clear()
    avisos.clear()
    sem_texto.clear()
    aberturas.clear()
    tanques.clear()
    encostados.clear()
    Kit.solids.clear()
    Kit.count = 0
    getattr(Kit, 'pecas', []).clear()


def luz(b, x, y, z, cor='TorchGlow', alcance=9.0, forca=2.0, pisca=0.0, ritmo=1.5): spot('luz', *(b.mat @ Vector((x, y, z))), pisca * 100, (alcance, forca, ritmo), cor)
tanques = []


def tanque(b, x, y, z, hx, hz=None, fundo=0.6, yaw=0, redondo=True):
    hz = hx if hz is None else hz
    p, v = b.mat @ Vector((x, y, z)), b.mat.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    tanques.append((p, math.atan2(v.x, v.z), hx, hz, redondo))
    b.marca('tanque', 'redondo' if redondo else 'caixa', x, y, z, yaw, hx, fundo, hz)


def tanque_em(p):
    def dentro(c, a, hx, hz, redondo):
        u, v = ((p.x - c.x) * math.cos(a) - (p.z - c.z) * math.sin(a)) / hx, ((p.x - c.x) * math.sin(a) + (p.z - c.z) * math.cos(a)) / hz
        return u * u + v * v <= 1 if redondo else abs(u) <= 1 and abs(v) <= 1
    return max((t[0].y for t in tanques if t[0].y < p.y and dentro(*t)), default=None)


def queda(b, x, y, z, yaw=0, w=1.0, alcance=0.4, h=None, estilo='manto', solo=0.0):
    s, c = math.sin(math.radians(yaw)), math.cos(math.radians(yaw))
    topo, cai = b.mat @ Vector((x, y, z)), b.mat @ Vector((x + s * alcance, y, z + c * alcance))
    if h is None:
        nivel = tanque_em(topo if estilo == 'sino' else cai)
        h = topo.y - (solo if nivel is None else nivel)
    b.marca('queda', estilo, x, y, z, yaw, w, h, alcance)
    if estilo in ('sino', 'espuma'): return h
    pts = [(x + s * alcance * u / 6, y - h * (u / 6) ** 2, z + c * alcance * u / 6) for u in range(7)]
    for p, q in zip(pts, pts[1:]):
        f = [(p[0] - c * w / 2, p[1], p[2] + s * w / 2), (p[0] + c * w / 2, p[1], p[2] - s * w / 2), (q[0] + c * w / 2, q[1], q[2] - s * w / 2), (q[0] - c * w / 2, q[1], q[2] + s * w / 2)]
        b.pv.quad(*f, 'LumeCyan')
        b.pv.quad(*f[::-1], 'LumeCyan')
    return h


def roda_dagua(b, nome, x, y, z, yaw=0, raio=1.5, meia=0.4, pas=12, giro=16):
    b.marca('gira', nome, x, y, z, yaw + 90, giro, 1)
    b.marca('roda', nome, x, y, z, yaw, raio, meia, pas)


def caixa(b, x, y, z, yaw=0, tipo='castelo'): b.marca('caixa', tipo, x, y + 0.01, z, yaw, 1, 1, 1)
def posto(b, x, y, z, yaw=0, quem='armadura_oca', coleira=12): b.marca('posto', quem, x, y + 0.02, z, yaw, coleira)
def saque(b, x, y, z, yaw=0, tag='General', espaco=0.5, erguido=0): b.marca('saque', tag, x, y + 0.01, z, yaw, espaco, erguido)
def papeis_escritos():
    pasta_ = os.path.join(root, 'Assets/Ilhado/Scripts/Secrets')
    if not escritos:
        escritos.update('abismo_' + n for n in ('verga', 'cronica', 'escada', 'ponte', 'mergulho', 'vila', 'ferro', 'nicho', 'posto', 'acordo', 'catalogo', 'cripta', 'trono', 'conselho', 'celas', 'cozinha', 'ferreiro', 'farol', 'sino', 'andaime', 'ultimo'))
        for nome in os.listdir(pasta_):
            if nome.endswith('.cs'): escritos.update(re.findall(r'"([a-z]+_[a-z]+)"', open(os.path.join(pasta_, nome), encoding='utf8').read()))
    return escritos


def papel(b, x, y, z, yaw=0, quem='', empe=0):
    if quem in papeis_escritos(): b.marca('papel', quem, x, y, z, yaw, empe)
    else: sem_texto.append(quem)
def corrente(b, x, y, z, raio=2.2, altura=20, yaw=0): b.marca('corrente', '', x, y, z, yaw, raio, altura)
def folha(b, x, y, z, yaw=0, w=1.4, h=2.4, tipo='madeira'): b.marca('folha', tipo, x, y + 0.012, z, yaw, w, h)
def som(b, x, y, z, quem='CrystalHum', alcance=14, volume=0.5): b.marca('som', quem, x, y, z, 0, alcance, volume)
def sala(b, x, y, z, w, d, n=4, tag='General', yaw=0): b.marca('sala', tag, x, y, z, yaw, w, n, d)
def mesa_saque(b, x, y, z, w, d, yaw=0): b.marca('mesa', '', x, y, z, yaw, w, 0, d)
def area(nome, x, y, z, w, h, d, yaw=0, aberta=False): spot('area', x, y, z, yaw, (w, h, d), nome + ('*' if aberta else ''))


def vento(a, c):
    d = Vector((c[0] - a[0], 0, c[1] - a[1]))
    return math.degrees(math.atan2(d.x, d.z)) - 90


def ret(x0, x1, z0, z1): return [(x0, z1), (x1, z1), (x1, z0), (x0, z0)]


def poligono(x, z, r, n=16, giro=0.0): return [(x + math.sin(math.radians(giro) + math.tau * (i + 0.5) / n) * r, z + math.cos(math.radians(giro) + math.tau * (i + 0.5) / n) * r) for i in range(n)]


def giro_pol(pts): return sum(pts[i - 1][0] * pts[i][1] - pts[i][0] * pts[i - 1][1] for i in range(len(pts)))


def horario(pts): return list(pts) if giro_pol(pts) < 0 else list(reversed(pts))


def desloca(pts, d):
    n, saida = len(pts), []
    for i in range(n):
        a, b, c = Vector(pts[i - 1]), Vector(pts[i]), Vector(pts[(i + 1) % n])
        u, w = (b - a).normalized(), (c - b).normalized()
        nu, nw = Vector((-u.y, u.x)), Vector((-w.y, w.x))
        m = nu + nw
        q = m / max(0.2, m.dot(nu)) if m.length > 1e-6 else nu
        saida.append((b.x + q.x * d, b.y + q.y * d))
    return saida


def dentro_de(pts, x, z):
    ok = False
    for i in range(len(pts)):
        (x0, z0), (x1, z1) = pts[i], pts[i - 1]
        if (z0 > z) != (z1 > z) and x < (x1 - x0) * (z - z0) / (z1 - z0) + x0: ok = not ok
    return ok


def raio(p, d, alcance=8.0):
    perto = None
    for q in blocos.values():
        for tag in 'kdm':
            k = q.kits.get(tag)
            if not k or not k.bm.is_valid or not k.bm.faces: continue
            r = BVHTree.FromBMesh(k.bm).ray_cast(p, d, alcance)
            if r[0] is not None and (perto is None or r[3] < perto): perto = r[3]
    return perto


def ruido(*p): return noise.noise(Vector((*p, 0.0)[:3]))


def curva_arco(tipo, w, alto, n):
    meia = w / 2
    if tipo == 'ogiva':
        r = (meia * meia + alto * alto) / (2 * meia)
        fim = math.asin(min(1.0, alto / r))
        lado = [(meia - r + r * math.cos(fim * i / n), r * math.sin(fim * i / n)) for i in range(n + 1)]
        return [(-x, y) for x, y in lado] + [(x, y) for x, y in reversed(lado[:-1])]
    return [(-meia * math.cos(math.pi * i / (2 * n)), alto * math.sin(math.pi * i / (2 * n))) for i in range(2 * n + 1)]


arcos = {'rosacea': 'arco', 'arco': 'arco', 'ogiva': 'ogiva', 'janela': 'ogiva', 'janela_arco': 'arco', 'vazia': 'ogiva', 'quebrada': 'ogiva', 'vitral': 'ogiva', 'portal': 'ogiva', 'portao': 'arco'}
soltos = {'vao', 'porta', 'arco', 'ogiva', 'portal', 'portao'}


def furo(x, z, w, lo, hi, tipo='vao', **op): return dict(x=x, z=z, w=w, lo=lo, hi=hi, tipo=tipo, **op)


def fala(*partes): avisos.append(' '.join(str(p) for p in partes))


def flecha(f):
    if f['tipo'] not in arcos: return 0.0
    if f['tipo'] == 'rosacea': return f['w'] / 2
    if 'flecha' in f: return f['flecha']
    alto = f['w'] * (0.5 if arcos[f['tipo']] == 'arco' else 0.82)
    return min(alto, (f['hi'] - f['lo']) * 0.62)


soterrado = [-0.35]


pe_muro = [None]


ruina_solta = [False]


lascas_ruina = [False]


pedra_musgo = [True]
ruina_quebrada = [False]


def plano_materia(k, z, lado):
    o, r = k.m @ Vector((0, 0, z)), k.m.to_3x3()
    fora = r @ Vector((0, 0, lado))
    t = Vector((fora.z, 0, -fora.x)).normalized()
    s = 1 if (r @ Vector((1, 0, 0))).dot(t) > 0 else -1
    return o.dot(t), s, o.y


def pedras_da_parede(k, u0, u1, v0, v1, z, lado, camada):
    base, s, y = plano_materia(k, z, lado)
    p, q = sorted((base + s * u0, base + s * u1))
    for lo, hi, linha in MATERIA.pedras_em(camada, p, q, y + v0, y + v1): yield lo - y, hi - y, sorted(tuple(sorted((s * (a - base), s * (b - base)))) for a, b in linha)


def saliente(k, p, q, lo, hi, z, alto, lado, cor, rng, lasca=0.35):
    if rng.random() > lasca or q - p < 0.4: return k.almofada(p, q, lo, hi, z, alto, alto * 0.95, lado, cor)
    a, b = rng.uniform(0.09, 0.2), rng.uniform(0.07, 0.16)
    pts = rng.choice(([(p + a, lo), (q, lo), (q, hi), (p, hi), (p, lo + b)], [(p, lo), (q - a, lo), (q, lo + b), (q, hi), (p, hi)], [(p, lo), (q, lo), (q, hi - b), (q - a, hi), (p, hi)], [(p, lo), (q, lo), (q, hi), (p + a, hi), (p, hi - b)]))
    calombo(k, pts, z, alto, lado, cor)


def calombo(k, pts, z, alto, lado, cor):
    topo, n, s = desloca(pts, alto * 0.95), len(pts), z + lado * alto
    k.pol([(x, y, s) for x, y in (topo if lado > 0 else topo[::-1])], cor)
    for i in range(n):
        j = (i + 1) % n
        f = [(*pts[i], z), (*pts[j], z), (*topo[j], s), (*topo[i], s)]
        k.quad(*(f if lado > 0 else f[::-1]), cor)


def descascado(k, u0, u1, v0, v1, livre, z, lado, e, rng, dentro):
    area = (u1 - u0) * (v1 - v0)
    vezes = area / (38 if dentro else 20)
    vezes = int(vezes) + (rng.random() < vezes % 1)
    tons = ('CastleStone', 'StoneBlock', 'StoneDust', 'CastleStone')
    linhas = list(pedras_da_parede(k, u0, u1, v0, v1, z, lado, 'cantaria')) if vezes else []
    feitas = set()
    for _ in range(min(vezes, 6)):
        borda = rng.random()
        u = rng.choice((u0, u1)) + rng.uniform(-0.3, 0.3) if borda < 0.45 else rng.uniform(u0, u1)
        v = v0 + rng.uniform(0, 0.5) if borda < 0.75 else v1 - rng.uniform(0.1, 0.5)
        ru, rv, grupo = rng.uniform(1.0, 1.7), rng.uniform(0.6, 1.05), []
        for lo, hi, linha in linhas:
            if lo < v0 - 0.02 or hi > v1 + 0.02: continue
            vaos = livre(lo, hi)
            for p, q in linha:
                m = ((p + q) / 2 - u) / ru, ((lo + hi) / 2 - v) / rv
                if m[0] ** 2 + m[1] ** 2 > rng.uniform(0.75, 1.15) or (p, lo) in feitas: continue
                a, c = next(((max(p, x0), min(q, x1)) for x0, x1 in vaos if min(q, x1) - max(p, x0) > 0.3), (0, 0))
                if c - a < 0.3 or (c - a < q - p - 0.01 and not (abs(a - u0) < 0.01 or abs(c - u1) < 0.01)): continue
                grupo.append((p, a, c, lo, hi))
        if len(grupo) < 3: continue
        for p, a, c, lo, hi in grupo:
            feitas.add((p, lo))
            saliente(k, a + 0.012, c - 0.012, lo + 0.012, hi - 0.012, z, rng.uniform(0.012, 0.024), lado, rng.choice(tons), rng, 0.45)


def cantaria(k, u0, u1, v0, v1, livre, z, lado, e, rng, semente, musgo=0.0, dentro=False):
    if u1 - u0 < 0.3 or v1 - v0 < 0.25: return
    em_pe = abs((k.m.to_3x3() @ Vector((0, 1, 0))).y) > 0.99
    if e['base'].startswith('Plaster'):
        if em_pe and e.get('descasca'): descascado(k, u0, u1, v0, v1, livre, z, lado, e, rng, dentro)
        return
    if e['tinta'] <= 0 and e['relevo'] <= 0: return
    base_y = (k.m @ Vector((u0, 0, z))).y
    if e['base'] == 'CavernRock':
        postos = []
        for _ in range(int((u1 - u0) * (v1 - v0) * e['relevo'] * 0.9)):
            r, u, v = rng.uniform(0.35, 0.8), rng.uniform(u0, u1), rng.uniform(v0, v1)
            if not any(a < u - r and u + r < c for a, c in livre(v - r * 0.7, v + r * 0.7)) or v - r * 0.7 < v0 or v + r * 0.7 > v1 or em_pe and base_y + v - r < soterrado[0] or any(math.hypot(u - q, v - w) < r + s for q, w, s in postos): continue
            postos.append((u, v, r))
            gira = rng.uniform(0, 1)
            calombo(k, [(u + math.cos((i + gira) * math.tau / 6) * r * rng.uniform(0.8, 1.0), v + math.sin((i + gira) * math.tau / 6) * r * 0.7 * rng.uniform(0.8, 1.0)) for i in range(6)], z, e['alto'] * rng.uniform(0.6, 1.3), lado, rng.choice(e['tons']))
        return
    camada = MATERIA.de_cor.get(e['base'])
    if not camada or not em_pe: return
    m = 0.016
    for lo, hi, linha in pedras_da_parede(k, u0, u1, v0, v1, z, lado, camada):
        if lo < v0 - 0.02 or hi > v1 + 0.02 or base_y + hi < soterrado[0]: continue
        if lado > 0 and pe_muro[0] is not None and base_y + lo < pe_muro[0]: continue
        vaos = livre(lo, hi)
        for p, q in linha:
            campo = ruido((p + q) * 0.09 + semente, (lo + hi) * 0.13, semente * 0.37) + 0.5
            sorte = rng.random()
            forte = e['relevo'] * min(1.7, max(0.0, campo * 2.4 - 0.4))
            verde = musgo > 0 and lo < musgo and rng.random() < 0.14 * (1 - lo / musgo) and pedra_musgo[0]
            if sorte > forte + e['tinta'] * 0.3 and not verde: continue
            a, c = next(((max(p, x0), min(q, x1)) for x0, x1 in vaos if min(q, x1) - max(p, x0) > 0.28), (0, 0))
            if c - a < 0.28 or (c - a < q - p - 0.01 and not (abs(a - u0) < 0.01 or abs(c - u1) < 0.01)): continue
            cor = 'MossRock' if verde else rng.choice(e['raros']) if rng.random() < 0.08 else rng.choice(e['tons'])
            saliente(k, a + m, c - m, lo + m, hi - m, z, e['alto'] * rng.uniform(0.6, 1.25) if sorte < forte else 0.013, lado, cor, rng)


def bandas(e, y0, y1):
    if isinstance(e, (str, dict)): return [(y0, y1, estilo(e))]
    saida, antes = [], y0
    for limite, nome in e:
        topo = min(y1, limite) if limite is not None else y1
        if topo > antes + 0.02: saida.append((antes, topo, estilo(nome)))
        antes = max(antes, topo)
    if antes < y1 - 0.02: saida.append((antes, y1, estilo(e[-1][1])))
    return saida


def lascas(b, cortes, h, m, e, rng):
    nivel = lambda s: next((lo for p, q, lo, _ in cortes if p - 0.002 <= s <= q + 0.002), h)
    tons = (e['base'], *e['tons'][:3])
    for p, q, lo, _ in cortes:
        if lo < 0.5: continue
        for zc in (-m * 0.55, 0.0, m * 0.55):
            if rng.random() < 0.45: continue
            w = min(1.1, max(0.34, (q - p) * rng.uniform(0.7, 1.3)))
            a, d = rng.uniform(0.24, 0.5), min(m * 0.8, rng.uniform(0.5, 1.0))
            with b.frame(rng.uniform(p + 0.1, max(p + 0.1, q - 0.1)), lo + a * rng.uniform(0.05, 0.3), zc + rng.uniform(-0.2, 0.2), rng.uniform(-35, 35), rng.uniform(-24, 24), rng.uniform(-24, 24)):
                b.d.tijolo(-w / 2, -a / 2, -d / 2, w / 2, a / 2, d / 2, rng.choice(tons))
        for lado in (-1, 1):
            borda = p if lado < 0 else q
            alto = nivel(borda + lado * 0.02) - lo
            if alto < 0.5 or rng.random() < 0.3: continue
            s = min(alto, 1.3) * rng.uniform(0.6, 0.95)
            d = s * rng.uniform(0.35, 0.6)
            comp = math.hypot(s, d)
            with b.frame(borda - lado * d / 2, lo + s / 2, rng.uniform(-m * 0.6, m * 0.6), 0, 0, lado * (math.degrees(math.atan2(s, d)) - 90)):
                b.d.tijolo(-0.16, -comp / 2, -0.4, 0.16, comp / 2, 0.4, rng.choice(tons))


def muro(b, a, c, y0, h, t=0.6, furos=(), fora='castelo', dentro='sala', topo=None, ruina=None, pontas=(0.0, 0.0), fecha=(True, True), seed=None, solido=True, musgo=0.0, tampa=True, base=False, lados='fd', pedras=True):
    L = math.hypot(c[0] - a[0], c[1] - a[1])
    if L < 0.05: return
    semente = seed if seed is not None else round(a[0] * 3.7 + a[1] * 5.3 + y0 * 1.9, 2)
    rng = random.Random(semente * 1000)
    fs = []
    for f in furos:
        f = dict(zip(('c', 'w', 'lo', 'hi', 'tipo'), f)) if not isinstance(f, dict) else dict(f)
        f.setdefault('tipo', 'vao')
        f['lo'], f['hi'] = f['lo'] - y0, f['hi'] - y0
        if f['c'] - f['w'] / 2 < -0.01 or f['c'] + f['w'] / 2 > L + 0.01: fala('FURO FORA DO MURO', b.nome, tuple(round(q, 1) for q in (*a, *c)), f['tipo'], round(f['c'], 2), 'de', round(L, 2))
        fs.append(f)
    u = Vector(((c[0] - a[0]) / L, 0, (c[1] - a[1]) / L))
    for f in fs: aberturas.append((b.mat @ Vector((a[0] + u.x * f['c'], y0 + (f['lo'] + f['hi']) / 2, a[1] + u.z * f['c'])), (b.mat.to_3x3() @ u).normalized(), f['w'] / 2, (f['hi'] - f['lo']) / 2, f['tipo'], b.nome))
    cortes = []
    if ruina and ruina_solta[0]:
        perfil = ruina if callable(ruina) else lambda s: np_interp(s, ruina)
        u, onda = 0.0, 0.0
        while u < L - 0.01:
            q = min(L, u + rng.uniform(0.25, 0.8))
            if L - q < 0.2: q = L
            alvo = perfil((u + q) / 2 / L)
            onda = max(-1.8, min(1.8, onda + rng.uniform(-1.0, 1.0)))
            if alvo < h - 0.3:
                sorte = rng.random()
                alvo += onda + rng.uniform(-0.4, 0.4) + (rng.uniform(0.7, 1.4) if sorte < 0.15 else -rng.uniform(0.7, 1.4) if sorte > 0.85 else 0.0)
                if lascas_ruina[0] and abs(perfil(min(1.0, q / L)) - perfil(u / L)) / max(q - u, 0.05) > 0.45 and rng.random() < 0.65: alvo += rng.choice((-1, 1)) * rng.uniform(0.7, 1.6)
                alvo = max(0.0, min(h, round(alvo / 0.36) * 0.36))
                if alvo < h - 0.05: cortes.append((u, q, alvo, h + 1.0))
            u = q
        for f in fs:
            lado_, cima_ = (0.0, 0.1) if f['tipo'] in soltos else (0.3, 0.3)
            if any(p < f['c'] + f['w'] / 2 + lado_ and q > f['c'] - f['w'] / 2 - lado_ and lo < f['hi'] + cima_ for p, q, lo, _ in cortes): f['tipo'] = 'vao'
    elif ruina and ruina_quebrada[0]:
        perfil = ruina if callable(ruina) else lambda t: np_interp(t, ruina)
        u, antes, colunas = 0.0, None, []
        while u < L - 0.01:
            q = min(L, u + rng.uniform(0.32, 1.05))
            if L - q < 0.28: q = L
            alvo = perfil((u + q) / 2 / L) + rng.uniform(-0.6, 0.6)
            if antes is not None and abs(alvo - antes) < 0.2: alvo += rng.choice((-1, 1)) * rng.uniform(0.25, 0.5)
            alvo = max(0.0, min(h, round(alvo / 0.12) * 0.12))
            antes = alvo
            colunas.append([u, q, alvo])
            u = q
        for f in fs:
            a_, c_ = f['c'] - f['w'] / 2 - 0.05, f['c'] + f['w'] / 2 + 0.05
            grupo = [i for i, col in enumerate(colunas) if col[0] < c_ and col[1] > a_]
            if not grupo: continue
            apoio = max(colunas[grupo[0] - 1][2] if grupo[0] > 0 else 0.0, colunas[grupo[-1] + 1][2] if grupo[-1] + 1 < len(colunas) else 0.0)
            for i in grupo:
                if colunas[i][2] <= f['hi']: continue
                if colunas[i][2] < h - 0.05 or apoio <= f['hi'] + 0.05: colunas[i][2] = max(0.0, f['hi'])
        for p, q, alvo in colunas:
            if alvo < h - 0.05: cortes.append((p, q, alvo, h + 1.0))
        for f in fs:
            lado_, cima_ = (0.0, 0.1) if f['tipo'] in soltos else (0.3, 0.3)
            if any(p < f['c'] + f['w'] / 2 + lado_ and q > f['c'] - f['w'] / 2 - lado_ and lo < f['hi'] + cima_ for p, q, lo, _ in cortes): f['tipo'] = 'vao'
    elif ruina:
        n = max(2, round(L / 0.72))
        for i in range(n):
            alvo = ruina((i + 0.5) / n) if callable(ruina) else np_interp((i + 0.5) / n, ruina)
            alvo = max(0.0, min(h, round((alvo + rng.uniform(-0.25, 0.25)) / 0.36) * 0.36))
            if alvo < h - 0.05: cortes.append((L * i / n, L * (i + 1) / n, alvo, h + 1.0))
        for f in fs:
            lado_, cima_ = (0.0, 0.1) if f['tipo'] in soltos else (0.3, 0.3)
            if any(p < f['c'] + f['w'] / 2 + lado_ and q > f['c'] - f['w'] / 2 - lado_ and lo < f['hi'] + cima_ for p, q, lo, _ in cortes): f['tipo'] = 'vao'
    elif tampa: h -= 0.008
    us, vs = {0.0, L}, {0.0, h}
    for f in fs:
        us |= {max(0.0, f['c'] - f['w'] / 2), min(L, f['c'] + f['w'] / 2)}
        vs |= {max(0.0, f['lo']), min(h, f['hi'])}
    for p, q, lo, _ in cortes:
        us |= {p, q}
        vs |= {lo}
    limpa = lambda s: [v for i, v in enumerate(sorted(s)) if i == 0 or v - sorted(s)[i - 1] > 0.003]
    us, vs = limpa(us), limpa(vs)
    vazios = [(f['c'] - f['w'] / 2, f['c'] + f['w'] / 2, f['lo'], f['hi']) for f in fs] + cortes
    cheio = [[not any(p < (us[i] + us[i + 1]) / 2 < q and lo < (vs[j] + vs[j + 1]) / 2 < hi for p, q, lo, hi in vazios) for j in range(len(vs) - 1)] for i in range(len(us) - 1)]
    ea, ec = pontas
    uf = [us[0] - ea, *us[1:-1], us[-1] + ec]
    ud = [us[0] + ea, *us[1:-1], us[-1] - ec]
    M, Q = len(us) - 1, len(vs) - 1
    bf, bd = bandas(fora, y0, y0 + h), bandas(dentro, y0, y0 + h)
    ef, ed = bf[-1][2], bd[-1][2]
    corte_topo = topo or ef['topo']

    def corridas(j):
        saida, i = [], 0
        while i < M:
            if not cheio[i][j]:
                i += 1
                continue
            k = i
            while k + 1 < M and cheio[k + 1][j]: k += 1
            saida.append((i, k + 1))
            i = k + 1
        return saida

    def livre(borda):
        def achar(lo, hi):
            js = [j for j in range(Q) if vs[j + 1] > lo + 0.01 and vs[j] < hi - 0.01]
            saida, i = [], 0
            while i < M:
                if not all(cheio[i][j] for j in js):
                    i += 1
                    continue
                k = i
                while k + 1 < M and all(cheio[k + 1][j] for j in js): k += 1
                saida.append((borda[i], borda[k + 1]))
                i = k + 1
            return saida
        return achar

    def cor_em(faixas, y):
        for lo, hi, e in faixas:
            if y + y0 < hi: return e['base']
        return faixas[-1][2]['base']

    with b.frame(a[0], y0, a[1], vento(a, c)):
        k, m = b.k, t / 2
        linhas = [corridas(j) for j in range(Q)]
        for faixas, borda, z, sinal, letra in ((bf, uf, m, 1, 'f'), (bd, ud, -m, -1, 'd')):
            if letra not in lados: continue
            quebras = sorted({*vs, *[lo - y0 for lo, hi, e in faixas if 0.01 < lo - y0 < h - 0.01]})
            j = 0
            while j < len(quebras) - 1:
                meio = (quebras[j] + quebras[j + 1]) / 2
                q = next(n for n in range(Q) if vs[n] <= meio <= vs[n + 1])
                fim, cor = j + 1, cor_em(faixas, meio)
                while fim < len(quebras) - 1:
                    outro = (quebras[fim] + quebras[fim + 1]) / 2
                    r = next(n for n in range(Q) if vs[n] <= outro <= vs[n + 1])
                    if linhas[r] != linhas[q] or cor_em(faixas, outro) != cor: break
                    fim += 1
                lo, hi = quebras[j], quebras[fim]
                for i0, i1 in linhas[q]:
                    p = (borda[i0], borda[i1])
                    if sinal > 0: k.quad((p[0], lo, z), (p[1], lo, z), (p[1], hi, z), (p[0], hi, z), cor)
                    else: k.quad((p[0], lo, z), (p[0], hi, z), (p[1], hi, z), (p[1], lo, z), cor)
                j = fim
            if pedras:
                for lo, hi, e in faixas: cantaria(b.d, borda[0], borda[-1], lo - y0, hi - y0, livre(borda), z, sinal, e, rng, semente + (0 if sinal > 0 else 40), musgo if sinal > 0 else 0, sinal < 0)
        molas = {}
        for f in fs:
            if f['tipo'] in arcos: molas[round(f['c'] - f['w'] / 2, 3)] = molas[round(f['c'] + f['w'] / 2, 3)] = (f['hi'] - flecha(f) if f['tipo'] != 'rosacea' else f['lo'], f['hi'])
        for i in range(M + 1):
            j = 0
            while j < Q:
                e = cheio[i - 1][j] if i > 0 else False
                d = cheio[i][j] if i < M else False
                if i == 0 and not fecha[0] or i == M and not fecha[1]: e = d
                if e == d:
                    j += 1
                    continue
                k2 = j
                while k2 + 1 < Q and (cheio[i - 1][k2 + 1] if i > 0 else False) == e and (cheio[i][k2 + 1] if i < M else False) == d: k2 += 1
                lo, hi = vs[j], vs[k2 + 1]
                mola = molas.get(round(us[i], 3))
                if mola and lo < mola[0] < hi and hi <= mola[1] + 0.01: hi = mola[0]
                elif mola and lo >= mola[0] - 0.01 and hi <= mola[1] + 0.01: hi = lo
                j = k2 + 1
                if hi - lo < 0.01: continue
                x, xx = uf[i], ud[i]
                if e: k.quad((x, lo, m), (xx, lo, -m), (xx, hi, -m), (x, hi, m), ef['vao'])
                else: k.quad((xx, lo, -m), (x, lo, m), (x, hi, m), (xx, hi, -m), ef['vao'])
        for j in range(Q + 1):
            i = 0
            while i < M:
                baixo = cheio[i][j - 1] if j > 0 else False
                cima = cheio[i][j] if j < Q else False
                if j == 0 and not base or j == Q and not tampa: baixo = cima
                if baixo == cima:
                    i += 1
                    continue
                k2 = i
                while k2 + 1 < M and (cheio[k2 + 1][j - 1] if j > 0 else False) == baixo and (cheio[k2 + 1][j] if j < Q else False) == cima: k2 += 1
                y = vs[j]
                x0, x1, w0, w1 = uf[i], uf[k2 + 1], ud[i], ud[k2 + 1]
                if baixo:
                    if not any(f['tipo'] == 'rosacea' and abs(f['c'] - (us[i] + us[k2 + 1]) / 2) < f['w'] / 2 and abs(f['lo'] - y) < 0.01 for f in fs):
                        if j < Q: y -= 0.006
                        k.quad((x0, y, m), (x1, y, m), (w1, y, -m), (w0, y, -m), corte_topo if j == Q else ef['vao'])
                else:
                    meio_u = (us[i] + us[k2 + 1]) / 2
                    if not any(f['tipo'] in arcos and abs(f['c'] - meio_u) < f['w'] / 2 and abs(f['hi'] - y) < 0.01 for f in fs): k.quad((x0, y, m), (w0, y, -m), (w1, y, -m), (x1, y, m), ef['vao'])
                i = k2 + 1
        if cortes and lascas_ruina[0]: lascas(b, cortes, h, m, ef, random.Random(round(semente * 131) + 17))
        if solido:
            feito = [[False] * Q for _ in range(M)]
            for j in range(Q):
                for i in range(M):
                    if not cheio[i][j] or feito[i][j]: continue
                    i1 = i
                    while i1 + 1 < M and cheio[i1 + 1][j] and not feito[i1 + 1][j]: i1 += 1
                    j1 = j
                    while j1 + 1 < Q and all(cheio[q][j1 + 1] and not feito[q][j1 + 1] for q in range(i, i1 + 1)): j1 += 1
                    for q in range(i, i1 + 1):
                        for r in range(j, j1 + 1): feito[q][r] = True
                    b.casco([(x, y, z) for z, borda in ((m, uf), (-m, ud)) for x in (borda[i], borda[i1 + 1]) for y in (vs[j], vs[j1 + 1])])
        for f in fs: guarnece(b, f, t, ef, ed, rng, solido, lados)


def np_interp(t, pts):
    pts = sorted(pts)
    if t <= pts[0][0]: return pts[0][1]
    for (a, x), (c, y) in zip(pts, pts[1:]):
        if t <= c: return x + (y - x) * (t - a) / max(1e-6, c - a)
    return pts[-1][1]


def guarnece(b, f, t, ef, ed, rng, solido, lados):
    from ABISMO_vaos import acaba
    acaba(b, f, t, ef, ed, rng, solido, lados)


def paredes(b, pts, y0, h, t=0.6, furos=(), pula=(), cunhal=0.0, **op):
    pts = horario(pts)
    n = len(pts)
    dist = {i: [] for i in range(n)}
    for f in furos:
        melhor = None
        for i in range(n):
            a, c = Vector(pts[i]), Vector(pts[(i + 1) % n])
            d = c - a
            u = (Vector((f['x'], f['z'])) - a).dot(d.normalized())
            fora = (Vector((f['x'], f['z'])) - (a + d.normalized() * min(d.length, max(0, u)))).length
            if melhor is None or fora < melhor[0]: melhor = (fora, i, u)
        if melhor[0] > t + 0.6: fala('FURO LONGE DA PAREDE', b.nome, f['x'], f['z'], f['tipo'])
        dist[melhor[1]].append(dict(f, c=melhor[2]))
    semente = op.pop('seed', 0)
    ruinas = op.pop('ruinas', {})
    for i in range(n):
        if i in pula: continue
        a, c = pts[i], pts[(i + 1) % n]
        antes, depois = pts[i - 1], pts[(i + 2) % n]
        canto = lambda p, q, r: t / 2 * math.tan(max(-1.25, min(1.25, math.radians(((vento(p, q) - vento(q, r) + 540) % 360) - 180) / -2)))
        muro(b, a, c, y0, h, t, dist[i], pontas=(canto(antes, a, c), canto(a, c, depois)), seed=round(semente + i * 7.31 + a[0] * 1.3 + a[1] * 2.1 + y0, 2), ruina=ruinas.get(i), fecha=tuple(j in pula or i in ruinas or j in ruinas for j in ((i - 1) % n, (i + 1) % n)), **op)
    if cunhal > 0:
        for i in range(n):
            if i in pula or (i - 1) % n in pula: continue
            cunhais(b, pts[i - 1], pts[i], pts[(i + 1) % n], y0, y0 + h - 0.02, t, cunhal)


def cunhais(b, antes, p, depois, y0, y1, t, tamanho=0.9, cor='CastleStoneLight', sai=0.07, passo=0.92):
    u, w = (Vector(antes) - Vector(p)).normalized(), (Vector(depois) - Vector(p)).normalized()
    virada = u.x * w.y - u.y * w.x
    if virada < 0.2: return
    n = max(1, round((y1 - y0) / passo))
    h = (y1 - y0) / n
    fora = lambda d: Vector((-d.y, d.x))
    nu, nw = fora(-u), fora(w)
    m = nu + nw
    canto = Vector(p) + m / max(0.2, m.dot(nu)) * (t / 2 + sai)
    for j in range(n):
        a, c = (tamanho, tamanho * 0.55) if j % 2 else (tamanho * 0.55, tamanho)
        q0, q1, q2 = canto + u * a, canto, canto + w * c
        lo, hi = y0 + j * h + 0.02, y0 + (j + 1) * h - 0.02
        i0, i2, i1 = q0 - nu * (sai + 0.03), q2 - nw * (sai + 0.03), canto - m / max(0.2, m.dot(nu)) * (sai + 0.03)
        p3 = lambda q, y: (q.x, y, q.y)
        k = b.d
        k.quad(p3(q0, lo), p3(q1, lo), p3(q1, hi), p3(q0, hi), cor)
        k.quad(p3(q1, lo), p3(q2, lo), p3(q2, hi), p3(q1, hi), cor)
        k.quad(p3(i0, lo), p3(q0, lo), p3(q0, hi), p3(i0, hi), cor)
        k.quad(p3(q2, lo), p3(i2, lo), p3(i2, hi), p3(q2, hi), cor)
        k.quad(p3(q0, hi), p3(q1, hi), p3(i1, hi), p3(i0, hi), cor)
        k.quad(p3(q1, hi), p3(q2, hi), p3(i2, hi), p3(i1, hi), cor)
        k.quad(p3(i0, lo), p3(i1, lo), p3(q1, lo), p3(q0, lo), cor)
        k.quad(p3(i1, lo), p3(i2, lo), p3(q2, lo), p3(q1, lo), cor)


def fita(b, pts, y, h, sai, cor='CastleStoneLight', fechado=True, camada='k', baixo=None, desl=0.0, solido=False, costas=False):
    k = getattr(b, camada)
    pts = horario(pts) if fechado else list(pts)
    p0 = desloca(pts, desl) if fechado else abre_fita(pts, desl)
    p1 = desloca(pts, desl + sai) if fechado else abre_fita(pts, desl + sai)
    n = len(pts)
    for i in range(n if fechado else n - 1):
        j = (i + 1) % n
        a, c, d, e = p1[i], p1[j], p0[j], p0[i]
        k.quad((a[0], y, a[1]), (c[0], y, c[1]), (c[0], y + h, c[1]), (a[0], y + h, a[1]), cor)
        k.quad((a[0], y + h, a[1]), (c[0], y + h, c[1]), (d[0], y + h, d[1]), (e[0], y + h, e[1]), cor)
        k.quad((e[0], y, e[1]), (d[0], y, d[1]), (c[0], y, c[1]), (a[0], y, a[1]), baixo or tom(cor))
        if costas: k.quad((d[0], y, d[1]), (e[0], y, e[1]), (e[0], y + h, e[1]), (d[0], y + h, d[1]), cor)
        if solido: b.casco([(p[0], yy, p[1]) for p in (a, c, d, e) for yy in (y, y + h)])
    if not fechado:
        for i, s in ((0, 1), (n - 1, -1)):
            a, e = p1[i], p0[i]
            q = [(e[0], y, e[1]), (a[0], y, a[1]), (a[0], y + h, a[1]), (e[0], y + h, e[1])]
            k.quad(*(q if s > 0 else q[::-1]), cor)


def abre_fita(pts, d):
    n, saida = len(pts), []
    for i in range(n):
        a, b, c = Vector(pts[max(0, i - 1)]), Vector(pts[i]), Vector(pts[min(n - 1, i + 1)])
        u = (b - a).normalized() if i > 0 else (c - b).normalized()
        w = (c - b).normalized() if i < n - 1 else u
        nu, nw = Vector((-u.y, u.x)), Vector((-w.y, w.x))
        m = nu + nw
        q = m / max(0.2, m.dot(nu))
        saida.append((b.x + q.x * d, b.y + q.y * d))
    return saida


def talude(b, pts, y0, y1, sai, e='fundacao', fechado=True, solido=True, camada='k', sobra=0.0, topo=None, pedras=True, seed=1, abre=()):
    e = estilo(e)
    pts = horario(pts) if fechado else list(pts)
    faz = desloca if fechado else abre_fita
    alto, baixo = faz(pts, sobra), faz(pts, sobra + sai)
    miolo = faz(pts, -0.05)
    n, rng = len(pts), random.Random(seed)
    k = getattr(b, camada)
    for i in range(n if fechado else n - 1):
        j = (i + 1) % n
        L0 = math.dist(pts[i], pts[j])
        cortes = []
        for x, z, w in abre:
            d = (Vector(pts[j]) - Vector(pts[i])).normalized()
            u = (Vector((x, z)) - Vector(pts[i])).dot(d)
            if -w / 2 < u < L0 + w / 2 and (Vector((x, z)) - Vector(pts[i]) - d * u).length < 1.6: cortes.append(((u - w / 2) / L0, (u + w / 2) / L0))
        trechos, antes = [], 0.0
        for q0, q1 in sorted(cortes):
            if q0 > antes + 0.02: trechos.append((antes, q0))
            antes = max(antes, q1)
        if antes < 0.98: trechos.append((antes, 1.0))
        for f0, f1 in trechos:
            v = lambda lista, f, y: Vector((lista[i][0] + (lista[j][0] - lista[i][0]) * f, y, lista[i][1] + (lista[j][1] - lista[i][1]) * f))
            p = [v(baixo, f0, y0), v(baixo, f1, y0), v(alto, f1, y1), v(alto, f0, y1)]
            fundo = [v(miolo, f0, y0), v(miolo, f1, y0), v(miolo, f1, y1), v(miolo, f0, y1)]
            k.quad(*p, e['base'])
            if f0 > 0.001: k.quad(fundo[0], p[0], p[3], fundo[3], e['base'])
            if f1 < 0.999: k.quad(p[1], fundo[1], fundo[2], p[2], e['base'])
            if solido: b.casco([*p, *fundo])
            if pedras: reveste(b, p, e, rng, seed + i)
        if topo and sobra > 0.01: k.quad((alto[i][0], y1, alto[i][1]), (alto[j][0], y1, alto[j][1]), (pts[j][0], y1, pts[j][1]), (pts[i][0], y1, pts[i][1]), topo)


def reveste(b, p, e, rng, seed=1, camada='d'):
    p = [Vector(q) for q in p]
    L, H = (p[1] - p[0]).length, ((p[3] + p[2]) / 2 - (p[0] + p[1]) / 2).length
    materia = MATERIA.de_cor.get(e['base'])
    if L < 0.3 or H < 0.25 or not materia: return
    k = getattr(b, camada)
    volta = k.m.inverted()
    w = [k.m @ q for q in p]
    fora = (w[1] - w[0]).cross(w[3] - w[0]).normalized()
    if abs(fora.y) > 0.94: return
    t = Vector((0, 1, 0)).cross(fora).normalized()
    sobe = fora.cross(t)
    us, vs = [q.dot(t) for q in w], [q.dot(sobe) for q in w]
    d = w[0].dot(fora)

    def dentro(u, v):
        for i in range(4):
            a, c = (us[i], vs[i]), (us[(i + 1) % 4], vs[(i + 1) % 4])
            if (c[0] - a[0]) * (v - a[1]) - (c[1] - a[1]) * (u - a[0]) < -0.02 * math.dist(a, c): return False
        return True
    ponto = lambda u, v, z: volta @ (t * u + sobe * v + fora * (d + z))
    for lo, hi, linha in MATERIA.pedras_em(materia, min(us), max(us), min(vs), max(vs)):
        if (t * us[0] + sobe * hi + fora * d).y < soterrado[0]: continue
        for a, c in linha:
            campo = ruido((a + c) * 0.09 + seed, (lo + hi) * 0.13, 0.4) + 0.5
            sorte, forte = rng.random(), e['relevo'] * min(1.6, max(0.0, campo * 2.2 - 0.35))
            if sorte > forte + e['tinta'] * 0.3 or not all(dentro(u, v) for u in (a, c) for v in (lo, hi)): continue
            cor = rng.choice(e['raros']) if rng.random() < 0.1 else rng.choice(e['tons'])
            g, z = 0.016, e['alto'] * rng.uniform(0.6, 1.3) if sorte < forte else 0.014
            q = [ponto(u, v, 0) for u, v in ((a + g, lo + g), (c - g, lo + g), (c - g, hi - g), (a + g, hi - g))]
            s = [ponto(u, v, z) for u, v in ((a + g + z, lo + g + z), (c - g - z, lo + g + z), (c - g - z, hi - g - z), (a + g + z, hi - g - z))]
            k.quad(*s, cor)
            for i in range(4): k.quad(q[i], q[(i + 1) % 4], s[(i + 1) % 4], s[i], cor)


def corta_eixos(x0, x1, furos, eixo):
    s = {x0, x1}
    for f in furos: s |= {min(x1, max(x0, f[eixo * 2])), min(x1, max(x0, f[eixo * 2 + 1]))}
    s = sorted(s)
    return [v for i, v in enumerate(s) if i == 0 or v - s[i - 1] > 0.004]


def laje(b, x0, x1, z0, z1, y, t=0.3, cor='CastleStoneDark', furos=(), teto=None, lado=None, solido=True, piso=None, seed=1, sem_teto=False):
    xs, zs = corta_eixos(x0, x1, furos, 0), corta_eixos(z0, z1, furos, 1)
    aberto = lambda x, z: any(f[0] < x < f[1] and f[2] < z < f[3] for f in furos)
    M, N = len(xs) - 1, len(zs) - 1
    cheio = [[not aberto((xs[i] + xs[i + 1]) / 2, (zs[j] + zs[j + 1]) / 2) for j in range(N)] for i in range(M)]
    k = b.k
    feito = [[False] * N for _ in range(M)]
    for j in range(N):
        for i in range(M):
            if not cheio[i][j] or feito[i][j]: continue
            i1 = i
            while i1 + 1 < M and cheio[i1 + 1][j] and not feito[i1 + 1][j]: i1 += 1
            j1 = j
            while j1 + 1 < N and all(cheio[q][j1 + 1] and not feito[q][j1 + 1] for q in range(i, i1 + 1)): j1 += 1
            for q in range(i, i1 + 1):
                for r in range(j, j1 + 1): feito[q][r] = True
            a, c, d, e = xs[i], xs[i1 + 1], zs[j], zs[j1 + 1]
            k.quad((a, y, d), (a, y, e), (c, y, e), (c, y, d), cor)
            if not sem_teto: k.quad((a, y - t, d), (c, y - t, d), (c, y - t, e), (a, y - t, e), teto or cor)
            if solido: b.solido(a, y - t, d, c, y, e)
    lado = lado or tom(cor)
    for i in range(M):
        for j in range(N):
            if not cheio[i][j]: continue
            a, c, d, e = xs[i], xs[i + 1], zs[j], zs[j + 1]
            if i == 0 or not cheio[i - 1][j]: k.quad((a, y - t, d), (a, y - t, e), (a, y, e), (a, y, d), lado)
            if i == M - 1 or not cheio[i + 1][j]: k.quad((c, y - t, e), (c, y - t, d), (c, y, d), (c, y, e), lado)
            if j == 0 or not cheio[i][j - 1]: k.quad((c, y - t, d), (a, y - t, d), (a, y, d), (c, y, d), lado)
            if j == N - 1 or not cheio[i][j + 1]: k.quad((a, y - t, e), (c, y - t, e), (c, y, e), (a, y, e), lado)
    if piso: pavimento(b, x0, x1, z0, z1, y, piso, furos, seed)


pisos = {
    'laje': dict(lado=(0.9, 0.9), tons=('CastleStoneDark', 'ConcreteDark', 'RockMid', 'StoneBlockDark'), chance=0.94),
    'lajota': dict(lado=(1.2, 0.8), tons=('CastleStone', 'StoneDust', 'StoneBlock', 'CastleStone'), chance=0.94),
    'nobre': dict(lado=(1.0, 1.0), xadrez=('CastleStoneLight', 'CastleRoof'), chance=1.0),
    'xadrez': dict(lado=(1.2, 1.2), xadrez=('CastleStone', 'CastleStoneDark'), chance=1.0),
    'tabua': dict(lado=(2.6, 0.3), tons=('PlankDark', 'PlankDark', 'WoodDark', 'RoofShingleDark', 'WoodLight'), chance=1.0),
    'cripta': dict(lado=(1.1, 1.1), tons=('SlateRock', 'CavernRock', 'StoneBlockDark'), chance=0.92),
    'patio': dict(lado=(1.3, 1.0), tons=('CastleStoneDark', 'Gravel', 'RockMid', 'CavernMossDark', 'StoneBlockDark', 'CastleStoneDark'), chance=0.9)}


def pavimento(b, x0, x1, z0, z1, y, tipo='laje', furos=(), seed=1, dentro=None, giro=False, folga=0.0):
    p = pisos[tipo] if isinstance(tipo, str) else tipo
    rng = random.Random(seed * 77 + round(x0 * 3 + z0 * 7))
    a, c = p['lado'] if not giro else p['lado'][::-1]
    x0, x1, z0, z1 = x0 + folga, x1 - folga, z0 + folga, z1 - folga
    if a >= c: nz, nx = max(1, round((z1 - z0) / c)), None
    else: nx, nz = max(1, round((x1 - x0) / a)), None
    k = b.d
    linhas = nz or nx
    curto, longo = ((z1 - z0) / linhas, a) if nz else ((x1 - x0) / linhas, c)
    fim = (x1 - x0) if nz else (z1 - z0)
    for i in range(linhas):
        n = max(1, round(fim / longo))
        passo = fim / n
        desl = 0.0 if 'xadrez' in p else (i % 2) * 0.5 * passo + rng.uniform(-0.1, 0.1) * passo
        for j in range(n + (1 if desl > 0 else 0)):
            u0, u1 = max(0.0, j * passo - desl), min(fim, (j + 1) * passo - desl)
            if u1 - u0 < 0.15: continue
            r = (x0 + u0, x0 + u1, z0 + i * curto, z0 + (i + 1) * curto) if nz else (x0 + i * curto, x0 + (i + 1) * curto, z0 + u0, z0 + u1)
            mx, mz = (r[0] + r[1]) / 2, (r[2] + r[3]) / 2
            if 'xadrez' in p:
                cor = p['xadrez'][(i + j) % 2]
                if rng.random() < p.get('falta', 0.03): continue
            else:
                if rng.random() > p['chance']: continue
                cor = rng.choice(p['tons'])
            if dentro and not all(dentro(q, w) for q in (r[0], r[1]) for w in (r[2], r[3])): continue
            if any(f[0] < r[1] - 0.01 and f[1] > r[0] + 0.01 and f[2] < r[3] - 0.01 and f[3] > r[2] + 0.01 for f in furos): continue
            madeira = tipo == 'tabua' or p['lado'][0] > 4 * p['lado'][1]
            g, yy = 0.007 if madeira else 0.013, y + (0.011 if 'xadrez' in p else rng.uniform(0.008, 0.013))
            x_, z_, X_, Z_ = r[0] + g, r[2] + g, r[1] - g, r[3] - g
            pts = [(x_, yy, z_), (x_, yy, Z_), (X_, yy, Z_), (X_, yy, z_)]
            if not madeira and rng.random() < (0.05 if 'xadrez' in p else 0.16):
                v, q, w = rng.randrange(4), rng.uniform(0.06, 0.18), rng.uniform(0.06, 0.18)
                a_, o, d_ = Vector(pts[v - 1]), Vector(pts[v]), Vector(pts[(v + 1) % 4])
                pts[v:v + 1] = [tuple(o + (a_ - o).normalized() * q), tuple(o + (d_ - o).normalized() * w)]
            k.pol(pts, cor)


def laje_pol(b, pts, y, t=0.3, cor='CastleStoneDark', teto=None, lado=None, solido=True, sem_lado=False, sem_teto=False):
    pts = horario(pts)
    k = b.k
    k.pol([(p[0], y, p[1]) for p in pts], cor)
    if not sem_teto: k.pol([(p[0], y - t, p[1]) for p in reversed(pts)], teto or cor)
    if not sem_lado:
        for i in range(len(pts)):
            a, c = pts[i], pts[(i + 1) % len(pts)]
            k.quad((a[0], y - t, a[1]), (c[0], y - t, c[1]), (c[0], y, c[1]), (a[0], y, a[1]), lado or tom(cor))
    if solido: b.casco([(p[0], yy, p[1]) for p in pts for yy in (y - t, y)])


def setor(b, x, z, r0, r1, a0, a1, y, t=0.3, cor='CastleStoneDark', y1=None, solido=True, teto=None, lados='abde', camada='k', topo=True):
    k = getattr(b, camada)
    y1 = y if y1 is None else y1
    q = lambda a, r, yy: (x + math.sin(math.radians(a)) * r, yy, z + math.cos(math.radians(a)) * r)
    p0, p1, p2, p3 = q(a0, r0, y), q(a0, r1, y), q(a1, r1, y1), q(a1, r0, y1)
    d = lambda p: (p[0], p[1] - t, p[2])
    escuro = tom(cor)
    if topo: k.quad(p0, p1, p2, p3, cor) if r0 > 0.02 else k.tri(p0, p1, p2, cor)
    if teto != '': k.quad(d(p0), d(p3), d(p2), d(p1), teto or escuro) if r0 > 0.02 else k.tri(d(p0), d(p2), d(p1), teto or escuro)
    if 'a' in lados: k.quad(d(p0), d(p1), p1, p0, escuro)
    if 'b' in lados: k.quad(d(p2), d(p3), p3, p2, escuro)
    if 'd' in lados and r0 > 0.02: k.quad(d(p3), d(p0), p0, p3, escuro)
    if 'e' in lados: k.quad(d(p1), d(p2), p2, p1, escuro)
    if solido: b.casco([p for v in (p0, p1, p2, p3) for p in (v, d(v))])


def piso_redondo(b, x, z, r, y, t=0.3, cor='CastleStoneDark', n=16, furo_=None, teto=None, giro=0.0, r0=0.0, solido=True, piso=None):
    def arco(a0, a1, dentro_, fora, lados, bordas=(False, False)):
        m = max(1, round((a1 - a0) * n / 360))
        for i in range(m): setor(b, x, z, dentro_, fora, a0 + (a1 - a0) * i / m, a0 + (a1 - a0) * (i + 1) / m, y, t, cor, teto=teto, lados=lados + ('a' if i == 0 and bordas[0] else '') + ('b' if i == m - 1 and bordas[1] else ''), solido=solido)
    if furo_:
        de, ate, raio = furo_
        vao = (ate - de) % 360
        arco(ate, ate + 360 - vao, r0, r, 'de' if r0 > 0 else 'e', (True, True))
        if raio > max(0.05, r0): arco(de, de + vao, r0, raio, 'e' + ('d' if r0 > 0 else ''))
    else: arco(giro - 180 / n, giro + 360 - 180 / n, r0, r, 'de' if r0 > 0 else 'e')
    passo = 360 / n
    if piso:
        def livre(u, w):
            d = math.hypot(u - x, w - z)
            if d > r * math.cos(math.pi / n) - 0.02 or d < r0: return False
            if furo_ and d > furo_[2] - 0.02 and (math.degrees(math.atan2(u - x, w - z)) - furo_[0] + passo * 0.6) % 360 <= (furo_[1] - furo_[0]) % 360 + passo * 1.2: return False
            return True
        pavimento(b, x - r, x + r, z - r, z + r, y, dict(pisos[piso], lado=(1.5, 0.3), chance=0.7) if piso == 'tabua' else dict(pisos[piso], lado=(0.8, 0.8)), seed=round(x * 3 + y), dentro=livre)


def na_parede(b, quem, w, baixo, cima): encostados.append((b.mat @ Vector((0, (baixo + cima) / 2, 0)), (b.mat.to_3x3() @ Vector((1, 0, 0))).normalized(), w / 2, (cima - baixo) / 2, quem, b.nome))


def tapados():
    for p, d, w, h, quem, bloco_ in encostados:
        for q, u, w2, h2, tipo, muro_ in aberturas:
            v = p - q
            if abs(v.x) + abs(v.z) > 9 or abs(d.dot(u)) < 0.92: continue
            frente = abs(v.dot(Vector((u.z, 0, -u.x))))
            lado, alto_ = w + w2 - abs(v.dot(u)), h + h2 - abs(v.y)
            if frente < 0.95 and lado > 0.1 and alto_ > 0.12: print('TAPA %s (%s) em (%.1f %.1f %.1f) cobre %s (%s) em (%.1f %.1f %.1f): %.2f m de lado, %.2f m de alto' % (quem, bloco_, *p, tipo, muro_, *q, lado, alto_))


def fecha(nome, alisa=34, exporta=True, remata=False, **dados):
    if remata:
        import ABISMO_remata
        kits = [k for b in blocos.values() for tag, k in b.kits.items() if tag in ('k', 'd', 'm', 'g', 'mg') and len(k.bm.faces)]
        ABISMO_remata.avessos(kits, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'avessos_%s.json' % nome))
        ABISMO_remata.separa(kits)
    for b in blocos.values():
        for tag, k in list(b.kits.items()):
            if len(k.bm.faces) == 0:
                k.bm.free()
                continue
            k.bake(alisa if tag in ('k', 'd', 'm', 'kp', 'kl') else 24 if tag in ('c', 'mc') else None)
    solids_to_objects()
    if exporta: export(pasta + nome, [o for o in bpy.context.scene.objects if not o.name.startswith(('previa', 'chaofoto', 'corpo;'))])
    tapados()
    for a in dict.fromkeys(avisos): print('AVISO', a)
    if sem_texto: print('PAPEIS AINDA SEM TEXTO', ' '.join(dict.fromkeys(sem_texto)))
