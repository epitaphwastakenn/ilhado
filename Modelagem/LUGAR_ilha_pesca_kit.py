from LUGAR_porto_comercio_kit import *
from ABISMO_obra import piramide
import OFICINA_acervo_ilha_pesca, OFICINA_acervo_cidade_navio

for modulo_ in (OFICINA_acervo_ilha_pesca, OFICINA_acervo_cidade_navio):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

marY, fundoY, orla, meiaPraia = -2.2, -6.2, -2.0, 50.0
perfilPraia = ((0.25, -0.08), (0.0, 0.025), (-0.8, 0.05), (-2.6, -0.14), (-6.4, -0.95), (-10.4, -2.05), (-15.5, -3.6), (-21.0, -5.2), (-25.5, -6.5))
madeiras = ('PlankLight', 'PlankLight', 'WoodLight', 'PlankDark', 'DeadWood')


def tabuado(nome, cor, outra, moldura='PlasterWhite'): estilos[nome] = dict(estilos['tabua'], base=cor, tons=(cor, outra), raros=('WoodLight',), moldura=moldura, topo='WoodDark', vao='WoodLight', fiada=0.3, pedra=(1.6, 3.4), tinta=0.25, relevo=0.2, alto=0.016)


for dados_ in (('ripa_azul', 'GlacierBlue', 'GlacierBlue'), ('ripa_rosa', 'CharBlush', 'CharBlush'), ('ripa_verde', 'CavernGrassTip', 'CavernGrassTip'), ('ripa_ocre', 'BirchLeafGold', 'BirchLeafGold', 'TimberRed'), ('ripa_branca', 'MushroomCream', 'MushroomCream', 'ClothBlue'), ('ripa_amarela', 'MushroomCream', 'BirchLeafGold', 'PaintGreen'), ('ripa_mata', 'PaintGreen', 'PaintGreen'), ('ripa_mar', 'RoofBlue', 'RoofBlue'), ('ripa_vinho', 'TimberRed', 'TimberRedDark')): tabuado(*dados_)
estilos['ripa_crua'] = dict(estilos['tabua'], base='PlankDark', tons=('PlankLight', 'DeadWood', 'WoodDark'), raros=('WoodLight',), moldura='WoodLight', fiada=0.34, tinta=0.4, relevo=0.2)
for nome_, cima_, baixo_, alto_ in (('dentro_azul', 'porto_creme', 'ripa_azul', 1.05), ('dentro_rosa', 'porto_branco', 'ripa_rosa', 1.05), ('dentro_verde', 'porto_creme', 'ripa_mata', 1.0), ('dentro_mar', 'porto_menta', 'ripa_mar', 1.0), ('dentro_vinho', 'porto_pessego', 'ripa_vinho', 1.0), ('dentro_capela', 'porto_branco', 'ripa_azul', 1.3), ('dentro_peixe', 'porto_branco', 'parede_azulejo', 1.7), ('dentro_aula', 'porto_menta', 'ripa_amarela', 1.05), ('dentro_ocre', 'porto_creme', 'ripa_ocre', 1.05)): estilos[nome_] = dict(estilos[cima_], meia=(alto_, baixo_))
estilos['zinco'] = dict(estilos['ardosia'], base='SteelGrayLight', tons=('MetalLight', 'SteelGrayLight', 'MetalPlate'), raros=('Rust',), topo='SteelGrayDark', cume='SteelGrayDark', fiada=2.6, pedra=(0.95, 1.05), tinta=0.55, relevo=0.42, alto=0.03)
estilos['sape'] = dict(estilos['palha'], base='HayDark', tons=('Hay', 'HayDark', 'Hay'), raros=('KhakiDark',), topo='DryBush', cume='DryBush', tinta=0.55, relevo=0.4, alto=0.07)
estilos['zinco_velho'] = dict(estilos['zinco'], tons=('Rust', 'SteelGrayLight', 'MetalPlate', 'MetalLight'), raros=('Rust',))
estilos['telha_azul'] = dict(estilos['ardosia'], base='RoofBlue', tons=('RoofBlue', 'RoofSlate', 'RoofBlue'), raros=('LabTeal',), topo='ClothNavy', cume='ClothNavy')
estilos['telha_verde'] = dict(estilos['ardosia'], base='RoofGreen', tons=('RoofGreen', 'PaintGreen'), raros=('RoofGreen',), topo='PaintGreen', cume='PaintGreen')

sombras.update({'Hay': 'DryBush', 'HayDark': 'DryBush', 'KhakiDark': 'DryBush', 'SteelGrayLight': 'SteelGrayDark', 'MetalLight': 'SteelGrayDark', 'MetalPlate': 'SteelGrayDark', 'Rust': 'SteelGrayDark', 'RoofBlue': 'ClothNavy', 'RoofSlate': 'ClothNavy', 'LabTeal': 'ClothNavy', 'RoofGreen': 'PineDark'})


def areia(x, z):
    if z > perfilPraia[0][0]: return -0.12
    y = perfilPraia[-1][1]
    for (z0, y0), (z1, y1) in zip(perfilPraia, perfilPraia[1:]):
        if z >= z1:
            y = y0 + (y1 - y0) * (z - z0) / (z1 - z0)
            break
    return y - 3.0 * (max(0.0, abs(x) - (meiaPraia - 10)) / 10) ** 2


def leito(x, z): return 0.0 if z > orla else max(areia(x, z), fundoY) if abs(x) < meiaPraia else fundoY


class Vila(Obra):
    def __init__(self, *dados):
        super().__init__(*dados)
        self.caibros, self.fincadas, self.lamparinas = [], [], []

    def cheio(self, x, y, z, menos=None):
        q = super().cheio(x, y, z, menos)
        if q: return q
        p = Vector((x, y, z))
        for inv, x0, x1, z0, z1, ya, yb, g in self.caibros:
            v = inv @ p
            if x0 <= v.x <= x1 and z0 <= v.z <= z1:
                topo = ya + (yb - ya) * (v.z - z0) / (z1 - z0)
                if topo - g <= v.y <= topo: return self.corpos[0], 1
        return None

    def pedaco(self, m, x0, x1, z0, z1, ya, yb, g=0.36): self.caibros.append((m.inverted(), x0, x1, z0, z1, ya, yb, g))


def lugar(x, z): return bloco('passarela_%d_%d' % (round(x / 24), round(z / 24)))


def tabua(k, x0, x1, z0, z1, ya, yb, cor, esp=0.07):
    k.quad((x0, ya, z0), (x0, yb, z1), (x1, yb, z1), (x1, ya, z0), cor)
    k.quad((x0, ya - esp, z0), (x0, yb - esp, z1), (x0, yb, z1), (x0, ya, z0), cor)
    k.quad((x1, ya, z0), (x1, yb, z1), (x1, yb - esp, z1), (x1, ya - esp, z0), cor)


def estaca(o, x, z, topo, r=0.15, sobra=0.0, perto=1.1):
    if any(math.hypot(x - a, z - c) < perto for a, c in o.fincadas): return
    o.fincadas.append((x, z))

    def faz():
        b, pe = lugar(x, z), leito(x, z)
        molha = marY + 0.35
        if pe < molha < topo:
            b.k.tube((x, pe - 0.6, z), (x, molha, z), r * 1.12, r * 1.05, 7, 'KelpDark', (False, False))
            b.k.tube((x, molha, z), (x, topo + sobra, z), r * 1.05, r * 0.92, 7, 'WoodDark', (False, True))
        else: b.k.tube((x, pe - 0.6, z), (x, topo + sobra, z), r * 1.1, r * 0.92, 7, 'WoodDark', (False, True))
        b.solido(x - r * 0.85, pe - 0.5, z - r * 0.85, x + r * 0.85, topo + sobra, z + r * 0.85)
    o.depois.append(faz)


def trecho(o, a, c, w, ya, yb=None, estacas=True, partes=1, folga=0.0, cores=madeiras, estica=0.0):
    yb = ya if yb is None else yb
    (x0, z0), (x1, z1) = a, c
    L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
    m = at(x0, 0, z0, yaw)
    o.pedaco(m, -w / 2, w / 2, 0, L, ya, yb)
    rng = random.Random(round(x0 * 31 + z0 * 17 + x1 * 7 + z1))

    def faz():
        b = lugar((x0 + x1) / 2, (z0 + z1) / 2)
        y = lambda v: ya + (yb - ya) * v / L
        with b.frame(x0, 0, z0, yaw):
            n = max(1, round(L / 0.3))
            for i in range(n):
                v0, v1 = L * i / n, L * (i + 1) / n
                des, cortes = rng.uniform(-0.006, 0.0), [-w / 2 - rng.uniform(0, 0.06)] + [-w / 2 + w * (q + (0.22 if i % 2 else -0.22)) / partes for q in range(1, partes)] + [w / 2 + rng.uniform(0, 0.06)]
                for u0, u1 in zip(cortes, cortes[1:]): tabua(b.k, u0, u1, v0 + 0.004, v1 - 0.004, y(v0) + des, y(v1) + des, rng.choice(cores))
            b.k.quad((-w / 2, ya - 0.072, 0), (w / 2, ya - 0.072, 0), (w / 2, yb - 0.072, L), (-w / 2, yb - 0.072, L), 'WoodDark')
            b.k.quad((-w / 2, ya - 0.068, 0), (-w / 2, yb - 0.068, L), (w / 2, yb - 0.068, L), (w / 2, ya - 0.068, 0), 'WoodDark')
            for v, s in ((0, -1), (L, 1)): b.k.quad(*[(u, y(v) + d, v) for u, d in ((-s * w / 2, -0.08), (s * w / 2, -0.08), (s * w / 2, -0.012), (-s * w / 2, -0.012))], 'WoodDark')
            m_ = max(2, round(w / 2.6) + 1)
            for q in range(m_):
                u = -w / 2 + 0.16 + (w - 0.32) * q / (m_ - 1)
                for lado, d in ((-1, 0), (1, 0)): b.k.quad(*[(u + lado * 0.07, yy, v) for v, yy in ((0, ya - 0.34), (L, yb - 0.34), (L, yb - 0.073), (0, ya - 0.073))][::-lado], 'WoodDark')
                for v, yy, s in ((0, ya, -1), (L, yb, 1)): b.k.quad(*[(u + a * s, yy + d, v) for a, d in ((-0.07, -0.34), (0.07, -0.34), (0.07, -0.073), (-0.07, -0.073))], 'WoodDark')
                b.k.quad((u - 0.07, ya - 0.34, 0), (u + 0.07, ya - 0.34, 0), (u + 0.07, yb - 0.34, L), (u - 0.07, yb - 0.34, L), 'WoodDark')
            b.casco([(u, yy - d, v) for u in (-w / 2, w / 2) for v, yy in ((0, ya), (L, yb)) for d in (0, 0.34)])
    o.depois.append(faz)
    if not estacas: return
    n, lados = max(1, round(L / 4.2)), [-w / 2 + 0.16, w / 2 - 0.16] if w < 6 else [-w / 2 + 0.16 + (w - 0.32) * q / round(w / 4) for q in range(round(w / 4) + 1)]
    for i in range(n + 1):
        v = 0.3 + (L - 0.6) * i / n
        for u in lados:
            p = m @ Vector((u, 0, v))
            estaca(o, p.x, p.z, ya + (yb - ya) * v / L - 0.2)


def praca(o, x0, x1, z0, z1, y, partes=3, **op): trecho(o, ((x0 + x1) / 2, z0), ((x0 + x1) / 2, z1), x1 - x0, y, partes=partes, **op)


def corda(o, pts, y, alto=1.0, passo=2.1):
    def faz():
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
            b = lugar((x0 + x1) / 2, (z0 + z1) / 2)
            with b.frame(x0, y, z0, yaw):
                n = max(1, round(L / passo))
                for i in range(n + 1):
                    v = min(max(L * i / n, 0.06), L - 0.06)
                    b.k.tijolo(-0.055, -0.3, v - 0.055, 0.055, alto + 0.05, v + 0.055, 'WoodDark', sem='b')
                for i in range(n):
                    v0, v1 = L * i / n, L * (i + 1) / n
                    for h, cai in ((alto - 0.06, 0.09), (alto * 0.52, 0.07)):
                        q = [(0, h - cai * 4 * t * (1 - t), v0 + (v1 - v0) * t) for t in (0, 0.33, 0.67, 1)]
                        for p, r in zip(q, q[1:]): b.d.tube(p, r, 0.022, sides=4, color='Rope', caps=(False, False))
                b.solido(-0.05, 0.0, 0.0, 0.05, alto, L)
    o.depois.append(faz)


def caixote(b, x0, x1, z0, z1, ya, yb, pe, cor='WoodDark'):
    for x, s in ((x0, 1), (x1, -1)): b.k.quad(*[(x, pe, z0), (x, pe, z1), (x, yb, z1), (x, ya, z0)][::s], cor)
    b.k.quad((x0, pe, z0), (x0, ya, z0), (x1, ya, z0), (x1, pe, z0), cor)
    b.k.quad((x1, pe, z1), (x1, yb, z1), (x0, yb, z1), (x0, pe, z1), cor)
    b.k.quad((x0, ya, z0), (x0, yb, z1), (x1, yb, z1), (x1, ya, z0), cor)
    b.casco([(x, y, z) for x in (x0, x1) for z, y in ((z0, pe), (z0, ya), (z1, pe), (z1, yb))])


def escada_mar(o, x, z, yaw, y, w=1.8, ate=-3.35):
    m = at(x, 0, z, yaw)
    p, e = 0.33, 0.19
    n = math.ceil((y - ate) / e)
    fim = lambda q: m @ Vector((0, 0, q * p))
    while n > 6 and leito(fim(n).x, fim(n).z) > y - n * e + 0.1: n -= 1
    L = n * p
    o.pedaco(m, -w / 2, w / 2, 0, L, y - e, y - n * e, 0.3)

    def faz():
        b = lugar(x, z)
        with b.frame(x, y, z, yaw):
            for i in range(1, n + 1):
                fundo = y - i * e < marY + 0.15
                b.k.tijolo(-w / 2 + 0.05, -i * e - 0.06, (i - 1) * p, w / 2 - 0.05, -i * e, i * p + 0.02, 'KelpDark' if fundo else ('PlankLight', 'WoodLight')[i % 2])
            for s in (-1, 1):
                u0, u1 = sorted((s * w / 2, s * (w / 2 - 0.08)))
                pts = [(-0.05, 0.05), (L, 0.05 - n * e), (L, -0.3 - n * e), (-0.05, -0.36)]
                for u, vira_ in ((u0, 1), (u1, -1)): b.k.pol([(u, h, v) for v, h in pts][::-vira_], 'WoodDark')
                for (v0, h0), (v1, h1) in zip(pts, pts[1:] + pts[:1]): b.k.quad((u0, h0, v0), (u0, h1, v1), (u1, h1, v1), (u1, h0, v0), 'WoodDark')
            b.casco([(u, h, v) for u in (-w / 2, w / 2) for v, h in ((0, -e * 0.4), (0, -0.4), (L, -n * e), (L, -n * e - 0.3))])
            baixo = lambda v: -0.35 - v / p * e
            solo = lambda v: leito((m @ Vector((0, 0, v))).x, (m @ Vector((0, 0, v))).z) - y
            v0 = next((q * L / 20 for q in range(21) if baixo(q * L / 20) - solo(q * L / 20) < 2.15), None)
            if v0 is not None and L - v0 > 0.1: caixote(b, -w / 2 + 0.1, w / 2 - 0.1, v0, L - 0.04, baixo(v0), baixo(L - 0.04), min(solo(v0), solo(L)) - 0.4)
    o.depois.append(faz)
    for t in (0.5, 0.97):
        for s in (-1, 1):
            q = m @ Vector((s * (w / 2 - 0.04), 0, L * t))
            estaca(o, q.x, q.z, y - L * t / p * e - 0.12, 0.1, 0.0, 0.7)


def brilho_longe(x, y, z, r=0.2, cor='TorchGlow'):
    k = bloco('luzes_%d_%d' % (round(x / 30), round(z / 30))).gn
    for ux, uz in ((r, 0), (0, r)):
        q = [(x - ux, y - r, z - uz), (x + ux, y - r, z + uz), (x + ux, y + r, z + uz), (x - ux, y + r, z - uz)]
        k.quad(*q, cor)
        k.quad(*q[::-1], cor)


def bulbo(b, x, y, z, r, cor):
    v = [(x + r, y, z), (x, y, z + r), (x - r, y, z), (x, y, z - r)]
    for i in range(4):
        b.g.tri(v[i], (x, y + r * 0.8, z), v[(i + 1) % 4], cor)
        b.g.tri(v[(i + 1) % 4], (x, y - r * 1.5, z), v[i], cor)


def colar(o, a, c, cai=0.7, passo=1.15, cores=('TorchGlow',), r=0.07):
    def faz():
        a_, c_ = Vector(a), Vector(c)
        n = max(3, round((c_ - a_).length / passo))
        pt = lambda t: a_.lerp(c_, t) - Vector((0, cai * 4 * t * (1 - t), 0))
        b = bloco('luzes_%d_%d' % (round((a_.x + c_.x) / 60), round((a_.z + c_.z) / 60)))
        m = n * 2
        for i in range(m): b.d.tube(tuple(pt(i / m)), tuple(pt((i + 1) / m)), 0.016, sides=3, color='ClothBlack', caps=(False, False))
        for i in range(n):
            q = pt((i + 0.5) / n)
            bulbo(b, q.x, q.y - 0.09, q.z, r, cores[i % len(cores)])
            brilho_longe(q.x, q.y - 0.09, q.z, 0.17, cores[i % len(cores)])
    o.depois.append(faz)


def lanterna(o, x, z, y, yaw=0, luz_=True):
    q = o.poe('pesca_lanterna', x, z, yaw, y=y, livre='mourão fincado na beira da passarela')
    m = at(x, y, z, yaw) @ Vector((0, 2.62, 0.42))
    o.depois.append(lambda: brilho_longe(m.x, m.y, m.z, 0.24))
    return q


def mastro(o, x, z, y, alto=4.6, cor='WoodDark'):
    def faz():
        b = lugar(x, z)
        b.k.tube((x, y - 0.4, z), (x, y + alto, z), 0.1, 0.07, 7, cor)
        b.solido(x - 0.08, y, z - 0.08, x + 0.08, y + alto, z + 0.08)
    o.depois.append(faz)


def palafita(o, c, x0, x1, z0, z1, passo=3.3):
    nx, nz = max(1, round((x1 - x0) / passo)), max(1, round((z1 - z0) / passo))
    for i in range(nx + 1):
        for j in range(nz + 1):
            q = c.mundo(x0 + 0.2 + (x1 - x0 - 0.4) * i / nx, 0, z0 + 0.2 + (z1 - z0 - 0.4) * j / nz)
            estaca(o, q[0], q[2], c.y0 - 0.42, 0.17, perto=0.6)

    def faz(b):
        for j in range(nz + 1):
            z = z0 + 0.2 + (z1 - z0 - 0.4) * j / nz
            b.k.tijolo(x0 - 0.15, -0.66, z - 0.11, x1 + 0.15, -0.375, z + 0.11, 'WoodDark')
        for i in range(nx):
            for z in (z0 + 0.2, z1 - 0.2):
                u0, u1 = [x0 + 0.2 + (x1 - x0 - 0.4) * q / nx for q in (i, i + 1)]
                b.d.tube((u0, -0.6, z), (u1, -1.9, z), 0.05, sides=4, color='WoodDark')
    depois(c, faz)


def esteios(c, xs, z, y0, y1, g=0.09, cor='WoodDark'):
    for x in xs: c.solido(x - g, x + g, z - g, z + g, y0, y1, cor)


def tralha(o, sala, coisas):
    for nome, x, z, *g in coisas: sala.poe(nome, x, z, g[0] if g else 0, semente=g[1] if len(g) > 1 else None)
