from LUGAR_porto_comercio_kit import *
from LUGAR_porto_civico import escrivaninha, saque_sala
from OFICINA_acervo_cidade_civico import leve
from OFICINA_escada import vira
import OFICINA_acervo_cidade_porto, OFICINA_acervo_cidade_navio, OFICINA_acervo_ilha_aero
from LUGAR_aero_aviao import *

for modulo_ in (OFICINA_acervo_cidade_porto, OFICINA_acervo_cidade_navio, OFICINA_acervo_ilha_aero):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

for nome_, cor_ in (('branco', 'PlasterWhite'), ('creme', 'PlasterCream'), ('menta', 'PlasterMint'), ('celeste', 'PlasterSky'), ('pessego', 'PlasterPeach'), ('ocre', 'PlasterOchre')): pintura('aero_' + nome_, cor_, cor_)
pintura('aero_teal', 'AirlinerTeal', 'AirlinerTeal')
estilos['aero_ripa'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight', 'WoodLight'), raros=('PlankDark',), moldura='PlasterWhite', vao='PlankLight', topo='WoodDark', fiada=0.22, tinta=0.5, relevo=0.0)
estilos['aero_saguao'] = dict(estilos['aero_branco'], meia=(1.25, 'aero_ripa'))
estilos['aero_embarque'] = dict(estilos['aero_creme'], meia=(1.25, 'aero_teal'))
estilos['aero_servico'] = dict(estilos['aero_branco'], meia=(1.5, 'barra_verde'))
estilos['aero_lanche'] = dict(estilos['aero_creme'], meia=(1.5, 'barra_amarela'))
estilos['aero_sala'] = dict(estilos['aero_celeste'], meia=(1.1, 'aero_ripa'))
estilos['aero_sala2'] = dict(estilos['aero_pessego'], meia=(1.1, 'aero_ripa'))
estilos['aero_galpao'] = dict(estilos['chapa'], juntas=(1.25, 0, 0.1, 0.035, 'SteelGrayLight'), base='SteelGrayLight', tons=('SteelGrayLight', 'MetalPlate'), raros=('SteelGrayLight',), moldura='PlasterWhite', vao='SteelGrayDark', topo='SteelGrayDark')
estilos['aero_vermelho'] = dict(estilos['aero_branco'], base='TimberRed', tons=('TimberRed',), raros=('TimberRed',), vao='PlasterWhite')
estilos['aero_oficina'] = dict(estilos['aero_branco'], meia=(1.5, 'aero_menta'))
estilos['aero_zinco'] = dict(estilos['telha'], base='SteelGrayLight', tons=('SteelGrayLight', 'MetalPlate', 'SteelGrayLight'), raros=('Rust',), topo='SteelGrayDark', cume='SteelGrayDark', fiada=2.4, pedra=(3.0, 4.6), tinta=0.2, relevo=0.0)
pisos.update({
    'aero_grade': dict(lado=(1.2, 1.2), tons=('SteelGrayDark', 'MetalPlateDark'), chance=1.0),
    'aero_carpete': dict(lado=(2.0, 2.0), tons=('ClothNavy',), chance=0.0),
    'aero_terraco': dict(lado=(1.2, 1.2), xadrez=('PlasterCream', 'Clay')),
    'aero_epoxi': dict(lado=(3.0, 3.0), tons=('Concrete', 'ConcreteDark'), chance=0.35)})
cor_piso.update(aero_grade='SteelGrayDark', aero_carpete='ClothNavy', aero_terraco='PlasterCream', aero_epoxi='Concrete')
borda_piso.update(aero_grade='SteelGrayLight', aero_carpete='AirlinerTeal', aero_terraco='Clay', aero_epoxi='Hazard')
chaoPatio = 0.05
estante, vaso, giratoria = 'civ_estante', leve('planta_vaso', 0.6), leve('cadeira_escritorio', 0.6)


def parabola(x0, x1, alto, n): return [(x0 + (x1 - x0) * i / n, alto * (1 - (2 * i / n - 1) ** 2)) for i in range(n + 1)]


def casca(b, x0, x1, z0, z1, y, alto, t=0.2, n=12, cor='PlasterWhite', dentro='PlasterCream', nervuras=3.6, trecho=5.0):
    pts = parabola(x0, x1, alto, n)
    sobe = [t * math.hypot(1, 4 * alto / (x1 - x0) * abs(2 * i / n - 1)) for i in range(n + 1)]
    m = max(1, round((z1 - z0) / trecho))
    for (a, h, s), (c, g, r) in zip([(*p, s) for p, s in zip(pts, sobe)], [(*p, s) for p, s in zip(pts[1:], sobe[1:])]):
        for i in range(m):
            p, q = z0 + (z1 - z0) * i / m, z0 + (z1 - z0) * (i + 1) / m
            vira(b.k, ((a, y + h + s, p), (a, y + h + s, q), (c, y + g + r, q), (c, y + g + r, p)), cor, (0, 1, 0))
            vira(b.k, ((a, y + h, p), (a, y + h, q), (c, y + g, q), (c, y + g, p)), dentro, (0, -1, 0))
        for z, d in ((z0, -1), (z1, 1)):
            vira(b.k, ((a, y + h, z), (a, y + h + s, z), (c, y + g + r, z), (c, y + g, z)), cor, (0, 0, d))
            e = [(a, y + h - 0.14, z), (a, y + h + s + 0.1, z), (c, y + g + r + 0.1, z), (c, y + g - 0.14, z)]
            f = [(u, v, z - d * 0.3) for u, v, _ in e]
            vira(b.k, [(u, v, z + d * 0.02) for u, v, _ in e], cor, (0, 0, d))
            vira(b.k, (e[1], e[2], f[2], f[1]), cor, (0, 1, 0))
            vira(b.k, (e[0], e[3], f[3], f[0]), cor, (0, -1, 0))
            vira(b.k, f, dentro, (0, 0, -d))
        b.casco([(u, v, z) for z in (z0, z1) for u, v in ((a, y + h), (a, y + h + s), (c, y + g), (c, y + g + r))])
    q = max(1, round((z1 - z0) / nervuras))
    for i in range(1, q):
        z = z0 + (z1 - z0) * i / q
        for (a, h), (c, g) in zip(pts, pts[1:]): b.d.viga((a, y + h - 0.06, z), (c, y + g - 0.06, z), 0.16, 0.16, cor, 0)


def timpano(b, x0, x1, z, y, alto, n=12, fora=1, cor='PlasterWhite', noite=None, passo=1.15):
    pts = parabola(x0, x1, alto, n)
    pol = [(x, y + h, z) for x, h in pts]
    for d in (1,): vira(b.v, pol, 'Glass', (0, 0, fora))
    if noite: vira(noite.gn, [(u, v, z + fora * 0.03) for u, v, _ in pol], 'TorchGlow', (0, 0, fora))
    em = lambda x: alto * (1 - (2 * (x - x0) / (x1 - x0) - 1) ** 2)
    m = max(2, round((x1 - x0) / passo))
    for i in range(1, m):
        x = x0 + (x1 - x0) * i / m
        b.k.tijolo(x - 0.05, y, z - 0.09, x + 0.05, y + em(x) + 0.03, z + 0.09, cor, sem='bc')
    v = 1.7
    while v < alto - 0.4:
        meia = (x1 - x0) / 2 * math.sqrt(1 - v / alto)
        b.k.tijolo((x0 + x1) / 2 - meia, y + v - 0.05, z - 0.08, (x0 + x1) / 2 + meia, y + v + 0.05, z + 0.08, cor, sem='ed')
        v += 1.7
    for (a, h), (c, g) in zip(pts, pts[1:]): b.casco([(x, w, z + s * 0.06) for s in (-1, 1) for x, w in ((a, y), (c, y), (a, y + h), (c, y + g))])


def pilotiV(b, x, z, y0, y1, abre=1.7, eixo='z', cor='PlasterWhite', pe=0.2, topo=0.34):
    for s in (-1, 1):
        dx, dz = (0, s * abre) if eixo == 'z' else (s * abre, 0)
        corte = lambda y, u, w, e: [(u - 0.17, y, w - e), (u + 0.17, y, w - e), (u + 0.17, y, w + e), (u - 0.17, y, w + e)] if eixo == 'z' else [(u - e, y, w - 0.17), (u + e, y, w - 0.17), (u + e, y, w + 0.17), (u - e, y, w + 0.17)]
        a, c = corte(y0, x + dx * 0.09, z + dz * 0.09, pe), corte(y1, x + dx, z + dz, topo)
        meio = (sum(map(Vector, a), Vector()) + sum(map(Vector, c), Vector())) / 8
        for i in range(4):
            q = (a[i], a[(i + 1) % 4], c[(i + 1) % 4], c[i])
            vira(b.k, q, cor, sum(map(Vector, q), Vector()) / 4 - meio)
        b.casco(a + c)
    b.k.tijolo(x - 0.34, y0 - 0.02, z - 0.44, x + 0.34, y0 + 0.14, z + 0.44, 'ConcreteDark', sem='b')


def mural(b, u0, u1, y0, y1, cores=('LabWhite', 'ClothNavy', 'AirlinerTeal', 'PlasterOchre'), lado=0.62, semente=4, n=5):
    rng = random.Random(semente)
    m, w = round((u1 - u0) / lado), round((y1 - y0) / lado)
    a, c = (u1 - u0) / m, (y1 - y0) / w
    b.k.quad((u0, y0, 0.03), (u1, y0, 0.03), (u1, y1, 0.03), (u0, y1, 0.03), cores[0])
    for i in range(m):
        for j in range(w):
            k = rng.random()
            if k < 0.1: continue
            cor = cores[1] if k < 0.62 else cores[2] if k < 0.92 else cores[3]
            sx, sy = rng.choice((-1, 1)), rng.choice((-1, 1))
            cx, cy = u0 + a * (i + (0 if sx > 0 else 1)), y0 + c * (j + (0 if sy > 0 else 1))
            p = [(cx, cy, 0.036)] + [(cx + sx * math.cos(math.pi / 2 * q / n) * a * 0.97, cy + sy * math.sin(math.pi / 2 * q / n) * c * 0.97, 0.036) for q in range(n + 1)]
            vira(b.k, p, cor, (0, 0, 1))
    for x0, v0, x1, v1 in ((u0 - 0.08, y0 - 0.08, u1 + 0.08, y0), (u0 - 0.08, y1, u1 + 0.08, y1 + 0.08), (u0 - 0.08, y0, u0, y1), (u1, y0, u1 + 0.08, y1)): b.k.tijolo(x0, v0, 0, x1, v1, 0.07, 'PlasterWhite', sem='t')


def brises(c, lado, borda, us, y0, y1, sai=0.7, t=0.09, cor='PlasterWhite'):
    eixo, sinal = lados_ret[lado]
    for u in us:
        f = sorted((borda, borda + sinal * sai))
        c.solido(*((u - t, u + t, *f) if eixo else (*f, u - t, u + t)), y0, y1, cor, fora=True)


def placas(o, itens):
    for s, nome, x, z, yaw, i in itens: s.teto(nome, x, z, yaw, semente=i)


def fecha_lugar(o):
    o.chao = lambda x, z: chaoPatio
