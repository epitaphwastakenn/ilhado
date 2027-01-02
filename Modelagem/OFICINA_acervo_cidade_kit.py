from OFICINA_mer_base import *
from OFICINA_mer_base import chamas as chamasMer
import ZM_molde

chamas = {}
guardados = {}
brilhos = {
    'rack_tv': ('GhostBlue', 4.5, 0.45), 'luminaria_mesa': ('PlasterCream', 4.5, 0.55), 'poste_luz': ('TorchGlow', 15.0, 3.0), 'coreto': ('TorchGlow', 9.0, 2.0), 'guindaste_cais': ('Flash', 10.0, 1.6),
    'freezer_vidro': ('LabWhite', 4.0, 0.8), 'maquina_refri': ('Flash', 4.0, 0.8), 'jukebox': ('TorchGlow', 4.5, 1.0), 'vitrine_loja': ('Flash', 5.0, 1.2), 'prateleira_bar': ('TorchGlow', 4.0, 0.8),
    'abajur_pe': ('TorchGlow', 6.0, 1.5), 'luminaria_globo': ('TorchGlow', 8.0, 1.9), 'espelho_banheiro': ('Flash', 4.0, 1.0),
    'mesa_cirurgia': ('LabWhite', 6.0, 1.8), 'negatoscopio': ('Frost', 3.0, 0.7), 'balcao_triagem': ('LabWhite', 5.0, 1.0), 'boia_mar': ('LightBladeRed', 7.0, 1.0)}
descricoes = {}
tubo, inox, claro = 'MetalDark', 'SteelGrayLight', 'EyeWhite'


def lados_bons(lados, r): return min(lados, 5 if r < 0.012 else 6 if r < 0.03 else 8 if r < 0.07 else 12 if r < 0.2 else 18)


class Enxuta(ZM_molde.Peca):
    def bloco(self, x0, y0, z0, x1, y1, z1, cor, ch=0.0, em='k', topo=None, base=None): super().bloco(x0, y0, z0, x1, y1, z1, cor, 0.0 if ch <= 0.0125 else ch, em, topo, base)

    def caixa(self, c, s, cor, ch=0.0, rot=(0, 0, 0), em='k', topo=None): super().caixa(c, s, cor, 0.0 if ch <= 0.0125 else ch, rot, em, topo)

    def barra(self, a, b, w, h, cor, ch=0.0, em='k', giro=0.0): super().barra(a, b, w, h, cor, 0.0 if ch <= 0.0125 else ch, em, giro)

    def cano(self, pts, r, cor, lados=6, *resto, **op): return super().cano(pts, r, cor, lados_bons(lados, max(r) if hasattr(r, '__len__') else r), *resto, **op)

    def torno(self, perfil, cor, lados=12, *resto, **op): return super().torno(perfil, cor, lados_bons(lados, max(q[0] for q in perfil)), *resto, **op)


class Objeto(Enxuta):
    def __init__(self):
        super().__init__()
        self.d = ZM_molde.Camada(self, 'd')

    def texto(self, txt, c, h, cor, **op):
        ZM_molde.finura[0] = 4 if h >= 0.1 else 2
        try: return super().texto(txt, c, h, cor, **op)
        finally: ZM_molde.finura[0] = 2


camadasDe = {False: {'k': 'm', 'd': 'm', 'g': 'mg', 'v': 'mv', 'c': 'mc'}, True: {'k': 'k', 'd': 'd', 'g': 'g', 'v': 'v', 'c': 'c'}}


boiam = ('barco', 'bote', 'canoa', 'jangada', 'lancha', 'pedalinho', 'caiaque', 'balsa', 'veleiro', 'saveiro', 'boia_mar')


def sem_avesso(p, ate=0.45):
    for em in (p.k, getattr(p, 'd', None)):
        if em is None: continue
        for f in em.bm.faces: f.normal_update()
        ruins = [f for f in em.bm.faces if f.normal.y < -0.95 and max(v.co.y for v in f.verts) < ate]
        if ruins: bmesh.ops.delete(em.bm, geom=ruins, context='FACES')


def guardaMolde(p):
    saida = {}
    for tag in 'kdgvc':
        em = getattr(p, tag)
        if len(em.bm.faces):
            for v in [v for v in em.bm.verts if not v.link_faces]: em.bm.verts.remove(v)
            em.bm.verts.index_update()
            saida[tag] = ([v.co.copy() for v in em.bm.verts], [([v.index for v in f.verts], em.slots[f.material_index], f[em.liso]) for f in em.bm.faces])
        em.bm.free()
    return saida


def poeMolde(b, camadas, fora):
    m = b.mat
    for tag, (verts, faces) in camadas.items():
        kit = getattr(b, camadasDe[fora][tag])
        bm = kit.bm
        liso = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
        novos = [bm.verts.new(m @ v) for v in verts]
        for ids, cor, l in faces:
            f = bm.faces.new([novos[i] for i in ids])
            f.material_index = kit.slot(cor)
            f[liso], f.smooth = l, bool(l & 1)


def centraliza(p, onde, eixos):
    camadas = [getattr(p, t).bm for t in 'kdgvc']
    pts = [v.co for bm in camadas for v in bm.verts if v.link_faces]
    lo, hi = [min(q[i] for q in pts) for i in range(3)], [max(q[i] for q in pts) for i in range(3)]
    dx = -(lo[0] + hi[0]) / 2 if 'x' in eixos else 0.0
    dz = 0.0 if 'z' not in eixos else -lo[2] if onde == 'parede' else -(lo[2] + hi[2]) / 2
    dy = 0.0 if 'y' not in eixos else -hi[1] if onde == 'teto' else -lo[1]
    for bm in camadas:
        for v in bm.verts: v.co += Vector((dx, dy, dz))


def cid(nome, w, d, h, texto='', onde='chao', centra=None, luz=None, familia='cidade', variantes=1, fora=False, solido='caixa', depois=None, brilho=None, classe=None, fundo=False, inteiro=False, **op):
    eixos = centra if centra is not None else 'xyz' if solido == 'caixa' or solido is None else ''
    def guarda(faz):
        def desenhaCid(b, i=0, **variacao):
            chave = (nome, i, tuple(sorted((n, str(v)) for n, v in variacao.items())))
            if chave not in guardados:
                antes = len(Kit.solids)
                p = (classe or Objeto)()
                faz(p, random.Random(i * 7919 + sum(ord(c) * (q + 3) for q, c in enumerate(nome))), i, **variacao)
                del Kit.solids[antes:]
                if eixos: centraliza(p, onde, eixos)
                if onde == 'chao' and not fundo and not inteiro and not getattr(p, 'fundo', False): sem_avesso(p, 0.005)
                guardados[chave] = guardaMolde(p)
            poeMolde(b, guardados[chave], fora)
            if depois: depois(b, i)
        if luz: chamas[nome] = luz
        if brilho: brilhos[nome] = brilho
        descricoes[nome] = texto
        acervo.pop(nome, None)
        peca(nome, w, d, h, onde=onde, familia=familia, variantes=variantes, solido=solido, **op)(desenhaCid)
        return faz
    return guarda


def redondo(w, d, r, n=2):
    pts, n = [], 1 if n <= 2 else 2
    r = min(r, w * 0.499, d * 0.499)
    for cxx, czz, a0 in ((w / 2 - r, d / 2 - r, 0), (-w / 2 + r, d / 2 - r, 90), (-w / 2 + r, -d / 2 + r, 180), (w / 2 - r, -d / 2 + r, 270)):
        for q in range(n + 1):
            a = math.radians(a0 + 90 * q / n)
            pts.append((cxx + math.cos(a) * r, czz + math.sin(a) * r))
    return pts


def laje(p, x, y, z, w, h, d, r, cor, ch=0.008, n=2, em='k', eixo='y', liso=True, topo=None):
    monta = {'y': lambda u, v, t: (x + u, y + t, z + v), 'z': lambda u, v, t: (x + u, y + v, z + t), 'x': lambda u, v, t: (x + t, y + v, z + u)}[eixo]
    a, c = redondo(w, d, r, n), redondo(w - ch * 2, d - ch * 2, max(r - ch, 0.001), n)
    linhas = [[monta(u, v, t) for u, v in pol] for pol, t in ((c, 0), (a, ch), (a, h - ch), (c, h))]
    m = len(a)
    return p.aneis(linhas, (lambda i, q: topo if i == 2 else cor) if topo else cor, liso=liso, em=em)


def coxim(p, x, y, z, w, h, d, cor, vies=None, r=0.06, gordo=0.25, giro=(0, 0, 0), em='k', n=3):
    with p.frame(x, y, z, *giro):
        niveis = ((0.0, 0.07), (0.07, 0.022), (0.3, 0.0), (0.7, 0.0), (0.93, 0.022), (1.0, 0.07))
        linhas = [[(u, h * t, v) for u, v in redondo(w - e * 2, d - e * 2, max(0.012, r - e * 0.6), n)] for t, e in niveis]
        cume = [(u, h * (1 + gordo * 0.22), v) for u, v in redondo(w * 0.55, d * 0.55, r * 0.6, n)]
        p.aneis(linhas + [cume], cor, liso=True, em=em)
        if vies:
            for t in (0.12, 0.88):
                pts = redondo(w - 0.016, d - 0.016, r, 2)
                p.cano([(u, h * t, v) for u, v in pts], 0.007, vies, 4, em=em, fechado=True)


def pezinho(p, x, z, h, r0, r1, cor, inclina=0.0, n=8, y=0.0, ponta=None):
    s, t = (1 if x > 0 else -1 if x < 0 else 0), (1 if z > 0 else -1 if z < 0 else 0)
    p.cano([(x + s * inclina, y, z + t * inclina), (x, y + h, z)], [r1, r0], cor, n)
    if ponta: p.torno([(r1 + 0.003, y), (r1 + 0.004, y + 0.035)], ponta, n, (x + s * inclina, 0, z + t * inclina))


def alca(p, x, y, z, comp, cor=inox, vertical=True, r=0.008, sai=0.032, em='k'):
    a, c = ((x, y - comp / 2, z), (x, y + comp / 2, z)) if vertical else ((x - comp / 2, y, z), (x + comp / 2, y, z))
    p.cano([(a[0], a[1], z - 0.004), (a[0], a[1], z + sai), (c[0], c[1], z + sai), (c[0], c[1], z - 0.004)], r, cor, 6, 0.012, em=em)


def botao(p, x, y, z, r=0.02, cor='ClothBlack', risca=claro, em='k', sai=0.02):
    p.torno([(r, 0), (r, sai * 0.6), (r * 0.8, sai)], cor, 10, (x, y, z), 'z', em=em)
    if risca: p.bloco(x - 0.003, y, z + sai - 0.001, x + 0.003, y + r * 0.75, z + sai + 0.0025, risca, em=em)


def folhaPorta(p, x0, y0, x1, y1, z, cor, esp=0.02, fresta=0.004, almofada=None, puxa=None, em='k', ch=0.007):
    p.bloco(x0 + fresta, y0 + fresta, z, x1 - fresta, y1 - fresta, z + esp, cor, ch, em=em)
    if almofada:
        m = min(0.07, (x1 - x0) * 0.16, (y1 - y0) * 0.2)
        p.bloco(x0 + m, y0 + m, z + esp - 0.002, x1 - m, y1 - m, z + esp + 0.007, almofada, 0.006, em=em)
    if puxa: alca(p, puxa[0], puxa[1], z + esp, puxa[2] if len(puxa) > 2 else 0.12, puxa[4] if len(puxa) > 4 else inox, puxa[3] if len(puxa) > 3 else True, em=em)


def armacao(p, x0, x1, y0, y1, z0, z1, e, cor, em='k', ch=0.006):
    p.bloco(x0, y0, z0, x1, y0 + e, z1, cor, ch, em=em)
    p.bloco(x0, y1 - e, z0, x1, y1, z1, cor, ch, em=em)
    for x in (x0, x1 - e): p.bloco(x, y0 + e * 0.5, z0 + 0.001, x + e, y1 - e * 0.5, z1 - 0.001, cor, ch, em=em)


def faixas(n, cores): return [cores[q % len(cores)] for q in range(n)]


def planta(p, x, y, z, r, h, n=9, cores=('JungleGrass', 'JungleGrassDark', 'LeafMid'), seed=1, larg=0.09, em='k'):
    rng = random.Random(seed)
    for q in range(n):
        a = math.tau * q / n + rng.uniform(-0.2, 0.2)
        alto, longe = h * rng.uniform(0.65, 1.0), r * rng.uniform(0.7, 1.0)
        c, s = math.cos(a), math.sin(a)
        linhas = []
        for t, l in ((0, 0.25), (0.35, 0.8), (0.7, 1.0), (1, 0.12)):
            u, v = longe * t ** 1.3, alto * math.sin(min(1, t * 1.05) * 2.1) / math.sin(1.57)
            linhas.append([(x + c * u - s * l * larg / 2 * k, y + v - abs(k) * 0.012, z + s * u + c * l * larg / 2 * k) for k in (-1, 0, 1)])
        p.folha(linhas, cores[q % len(cores)], 0.006, em=em)


def ajustaCid(arquivo, nomes):
    texto = open(arquivo, encoding='utf8').read()
    for n in nomes:
        p = acervo[n]
        t = [0, 0, 0]
        for s in range(p.variantes):
            comeca()
            b = bloco('peca')
            desenha(b, n, 0, 0, 0, 0, s)
            m = medida(b)
            lado = lambda i: 2 * max(abs(m[i]), abs(m[i + 3]))
            t = [max(a, c) for a, c in zip(t, (lado(0), lado(2) if p.onde != 'parede' else m[5], -m[1] if p.onde == 'teto' else m[4]))]
        p.w, p.d, p.h = (math.ceil(q * 100 - 0.05) / 100 for q in t)
        texto = re.sub(r"(@cid\('%s', )[\d.]+, [\d.]+, [\d.]+" % n, lambda q: q.group(1) + '%.2f, %.2f, %.2f' % (p.w, p.d, p.h), texto)
    open(arquivo, 'w', encoding='utf8', newline='\n').write(texto)


def relataCid(nomes):
    for n in nomes:
        erros = confere_peca(n)
        comeca()
        b = bloco('peca')
        desenha(b, n, 0, 0, 0)
        p = acervo[n]
        print('%-22s %.2f %.2f %.2f tri %d %s' % (n, p.w, p.d, p.h, b.triangulos(), '; '.join(e.replace(n, '') for e in erros[:4])))


def folhaCid(nomes, arquivo, colunas=5, tam=(2000, 1000), perto=1.0, variante=None):
    comeca()
    b = bloco('vitrine')
    linhas = [nomes[i:i + colunas] for i in range(0, len(nomes), colunas)]
    z, largo, alto, primeira = 0.0, 0.0, 0.0, 0.0
    maior, cantosFoto = max(acervo[n].w for n in nomes), []
    folga = min(0.6, 0.12 + maior * 0.2)
    for i, fila in enumerate(linhas):
        total = sum(acervo[n].w + folga for n in fila)
        largo = max(largo, total)
        fundo = max(acervo[n].d for n in fila)
        x = total / 2
        if i: z -= fundo / 2 + folga + max(acervo[n].h for n in fila) * 0.45
        for j, n in enumerate(fila):
            p = acervo[n]
            x -= (p.w + folga) / 2
            y, q = 0.0, z
            if p.onde == 'parede':
                y = 0.0 if p.h > 1.6 else 0.9
                q = z - fundo / 2
                b.k.tijolo(x - p.w / 2 - 0.12, 0, q - 0.1, x + p.w / 2 + 0.12, y + p.h + 0.15, q, 'PlasterCream')
            elif p.onde == 'teto':
                y = p.h + 0.7
                b.k.tijolo(x - p.w / 2 - 0.1, y, z - 0.15, x + p.w / 2 + 0.1, y + 0.05, z + 0.15, 'PlasterCream')
            elif p.onde == 'tampo' and folga > 0.2:
                y = 0.75
                b.k.tijolo(x - p.w / 2 - 0.08, 0, z - p.d / 2 - 0.05, x + p.w / 2 + 0.08, y, z + p.d / 2 + 0.05, 'WinterShade')
            alto = max(alto, y + p.h)
            cantosFoto += [(x + s * p.w / 2, y + (0 if p.onde != 'teto' else -p.h) + p.h * e, q + r * p.d / 2) for s in (-1, 1) for e in (0, 1) for r in (-1, 1)]
            desenha(b, n, x, y, q, 0, (i * colunas + j) if variante is None else variante)
            x -= (p.w + folga) / 2
        z -= fundo / 2
    x = largo / 2 + 0.3
    b.k.tijolo(x - 0.22, 0, -0.12, x + 0.22, 1.45, 0.12, 'ClothBlue')
    b.k.blob((x, 1.63, 0), 0.15, 'PlasterCream')
    fecha('vitrine', exporta=False)
    acende_materiais()
    chao_foto(cor='CastleStoneDark')
    ambiente('estudio')
    olhar = Vector((0.12, 0.42, 0.95)).normalized()
    lado = Vector((0, 1, 0)).cross(olhar).normalized()
    cima = olhar.cross(lado)
    tu = 18 / 34 * 0.96
    tv = tu * tam[1] / tam[0]
    us = lambda q: (q.dot(lado), q.dot(cima), q.dot(olhar))
    qs = [us(Vector(q)) for q in cantosFoto]
    dist = 0.5
    centro = Vector((0, alto * 0.3, z / 2))
    for _ in range(4000):
        c = us(centro + olhar * dist)
        folgas = [(tu * (c[2] - w) - (u - c[0]), tu * (c[2] - w) + (u - c[0]), tv * (c[2] - w) - (v - c[1]), tv * (c[2] - w) + (v - c[1])) for u, v, w in qs]
        d, e, s, i = (min(f[k] for f in folgas) for k in range(4))
        centro += lado * (e - d) * 0.25 + cima * (i - s) * 0.25
        if min(d, e, s, i) >= 0: break
        dist *= 1.01
    foto(arquivo, tuple(centro + olhar * dist * perto), tuple(centro), 34, tam)


def trabalha(arquivo, grupos):
    a = [q for q in args() if q != 'semfoto']
    for nome, nomes in grupos.items():
        if a and a[0] != 'todos' and nome not in a and not any(n in a for n in nomes): continue
        soEssas = [n for n in nomes if n in a]
        ajustaCid(arquivo, soEssas or nomes)
        relataCid(soEssas or nomes)
        if 'semfoto' not in args(): folhaCid(soEssas or nomes, 'acervo/cid_' + nome)
