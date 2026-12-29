from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_ilha_balneario
from LUGAR_porto_civico import aligeira, barras, chamas, fora_em, pilastras
from OFICINA_acervo_cidade_civico import leve
from OFICINA_acervo_cidade import neon
from ABISMO_obra import cone
import numpy as np

if OFICINA_acervo_ilha_balneario not in OFICINA.modulos: OFICINA.modulos.append(OFICINA_acervo_ilha_balneario)
for dados_ in (('bl_branco', 'White', 'PlasterWhite'), ('bl_rosa', 'PlasterPink', 'PlasterPeach'), ('bl_amarelo', 'PlasterCream', 'PlasterCream'), ('bl_celeste', 'PlasterSky', 'White'), ('bl_menta', 'PlasterMint', 'White'), ('bl_pessego', 'PlasterPeach', 'PlasterCream'), ('bl_turquesa', 'LabTeal', 'LabTeal'), ('bl_noite', 'ClothNavy', 'ClothNavy'), ('bl_roxo', 'VeilDeep', 'VeilDeep'), ('bl_chiclete', 'ClothPink', 'ClothPink')): pintura(*dados_, moldura='White')
azulejaria('bl_pastilha', ('LabWhite', 'LabTeal', 'PlasterSky', 'LabTeal'))
for nome_, alto_, cima_, baixo_ in (('ch_rosa', 1.0, 'bl_branco', 'bl_rosa'), ('ch_menta', 1.0, 'bl_amarelo', 'bl_menta'), ('ch_celeste', 1.0, 'bl_branco', 'bl_celeste'), ('ch_pessego', 1.0, 'bl_amarelo', 'bl_pessego'), ('ch_banho', 1.7, 'bl_branco', 'bl_pastilha'), ('ch_cozinha', 1.6, 'bl_amarelo', 'parede_azulejo'), ('ch_boate', 1.1, 'bl_roxo', 'bl_noite'), ('ch_vip', 1.1, 'bl_chiclete', 'bl_noite'), ('ch_saguao', 0.9, 'bl_branco', 'bl_turquesa')): estilos[nome_] = dict(estilos[cima_], meia=(alto_, baixo_))
estilos['telha_mar'] = dict(estilos['telha_barro'], base='RoofBlue', tons=('RoofBlue', 'LabTeal', 'RoofBlue'), raros=('PlasterSky',), topo='White', cume='White')
estilos['telha_rosa'] = dict(estilos['telha_barro'], base='PlasterPink', tons=('PlasterPink', 'PlasterPeach', 'PlasterPink'), raros=('ClothPink',), topo='White', cume='White')
pisos.update({
    'bl_terrazzo': dict(lado=(1.4, 1.4), xadrez=('White', 'PlasterPink')),
    'bl_mar': dict(lado=(1.0, 1.0), xadrez=('White', 'LabTeal')),
    'bl_pb': dict(lado=(0.9, 0.9), xadrez=('White', 'Black')),
    'bl_carpete': dict(lado=(2.2, 2.2), xadrez=('ClothNavy', 'VeilDeep')),
    'bl_deque': dict(lado=(3.2, 0.26), tons=('PlankLight', 'WoodLight', 'PlankLight', 'PlankDark'), chance=1.0),
    'bl_peach': dict(lado=(1.6, 1.6), xadrez=('PlasterPeach', 'PlasterCream'))})
cor_piso.update(bl_terrazzo='White', bl_mar='White', bl_pb='White', bl_carpete='ClothNavy', bl_deque='PlankLight', bl_peach='PlasterPeach')
borda_piso.update(bl_terrazzo='White', bl_mar='LabTeal', bl_pb='White', bl_carpete='Black', bl_deque='WoodDark', bl_peach='White')

agua_y, areia0, areia1 = -2.2, -20.5, -42.0
px, pz, lados = -3.0, 0.0, 72
fundo_piscina, agua_piscina, deque_y = -1.05, -0.2, 0.06
torreX, circulo = -24.0, (-19.0, 7.0, 5.0)


def margem(a):
    c, s = math.cos(a), math.sin(a)
    return (1 + 0.09 * math.cos(3 * a + 0.5) + 0.06 * math.cos(2 * a - 1.0)) / math.sqrt((c / 15.0) ** 2 + (s / 8.8) ** 2)


def deque(a): return margem(a) + 3.4 + 0.7 * math.cos(5 * a + 1)


def polar(x, z): return math.atan2(z - pz, x - px), math.hypot(x - px, z - pz)


def na_piscina(a, r, y=0.0): return (px + math.cos(a) * r, y, pz + math.sin(a) * r)


ilha = (3.6, 0.6, 2.3)


def piso_em(x, z):
    a, r = polar(x, z)
    if math.hypot(x - ilha[0], z - ilha[1]) < ilha[2]: return 0.15
    m = margem(a)
    if r < m - 0.9: return fundo_piscina
    if r < m - 0.45: return -0.7
    if r < m: return -0.35
    if r < deque(a): return deque_y
    return None


def tampa(b, pts, y, cor, camada='k'): getattr(b, camada).pol([(x, y, z) for x, z in horario(pts)], cor)


def prisma_(b, pts, y0, y1, cor, lado=None, solido=True, camada='k', baixo=False):
    p = horario(pts)
    k = getattr(b, camada)
    k.pol([(x, y1, z) for x, z in p], cor)
    if baixo: k.pol([(x, y0, z) for x, z in p[::-1]], lado or cor)
    for a, c in zip(p, p[1:] + p[:1]): k.quad((a[0], y0, a[1]), (a[0], y1, a[1]), (c[0], y1, c[1]), (c[0], y0, c[1]), lado or cor)
    if solido: b.casco([(x, y, z) for x, z in p for y in (y0, y1)])


def viga3(b, p, q, w, h, cor, camada='k', cor2=None):
    p, q = Vector(p), Vector(q)
    d = q - p
    lado = Vector((d.z, 0, -d.x)).normalized() * w / 2
    cima = Vector((0, h, 0))
    v = [p - lado, p + lado, q + lado, q - lado]
    k = getattr(b, camada)
    k.quad(*[u + cima for u in (v[0], v[3], v[2], v[1])], cor)
    k.quad(v[0], v[1], v[2], v[3], cor2 or cor)
    for a, c in ((0, 1), (1, 2), (2, 3), (3, 0)): k.quad(v[c], v[a], v[a] + cima, v[c] + cima, cor2 or cor)


def friso80(c, medidas, y, cores=('ClothPink', 'White', 'LabTeal'), alto=0.13, sai=0.07):
    for i, cor in enumerate(cores): c.friso(*medidas, y - i * alto, alto, sai + 0.015 * (len(cores) - i), cor)


def tijolo_vidro(c, lado, borda, u0, u1, y0, y1, passo=0.3, cor='Frost'):
    eixo, sinal = lados_ret[lado]

    def faz(b):
        nu, ny = max(1, round((u1 - u0) / passo)), max(1, round((y1 - y0) / passo))
        meio = (u0 + u1) / 2
        with b.frame(meio if eixo else borda, 0, borda if eixo else meio, giros[lado]):
            L = (u1 - u0) / 2
            b.d.tijolo(-L - 0.1, y0 - 0.1, 0, L + 0.1, y1 + 0.1, 0.05, 'White')
            for i in range(nu):
                for j in range(ny):
                    a, e = -L + (u1 - u0) * i / nu + 0.02, y0 + (y1 - y0) * j / ny + 0.02
                    b.d.quad((a, e, 0.062), (a + (u1 - u0) / nu - 0.04, e, 0.062), (a + (u1 - u0) / nu - 0.04, e + (y1 - y0) / ny - 0.04, 0.062), (a, e + (y1 - y0) / ny - 0.04, 0.062), (cor, 'PlasterSky')[(i + j) % 2])
    depois(c, faz)


def sol80(b, x, y, z, r, cores=('ClothYellow', 'ClothOrange', 'ClothPink'), camada='g'):
    n = 18
    for k in range(6):
        y0, y1 = -r * 0.2 + k * r * 0.2, -r * 0.2 + k * r * 0.2 + r * (0.17 if k < 3 else 0.2)
        w = lambda h: math.sqrt(max(0.0, r * r - h * h))
        getattr(b, camada).quad((x - w(y0), y + y0, z), (x + w(y0), y + y0, z), (x + w(min(r * 0.999, y1)), y + min(r * 0.999, y1), z), (x - w(min(r * 0.999, y1)), y + min(r * 0.999, y1), z), cores[2 - k // 2])
        if camada == 'g': b.gn.quad((x - w(y0), y + y0, z + 0.03), (x + w(y0), y + y0, z + 0.03), (x + w(min(r * 0.999, y1)), y + min(r * 0.999, y1), z + 0.03), (x - w(min(r * 0.999, y1)), y + min(r * 0.999, y1), z + 0.03), cores[2 - k // 2])


def calcada80(o, pts, w, y=0.05, cores=('PlasterPeach', 'PlasterPink'), passo=1.3, borda='White'):
    def faz():
        v = [Vector((x, y, z)) for x, z in pts]
        lados_ = []
        for i in range(len(v)):
            ds = [(v[j + 1] - v[j]).normalized() for j in (i - 1, i) if 0 <= j < len(v) - 1]
            m = sum((Vector((d.z, 0, -d.x)) for d in ds), Vector()).normalized()
            lados_.append(m / max(0.5, m.dot(Vector((ds[0].z, 0, -ds[0].x)))) * w / 2)
        for (p, l), (q, g) in zip(zip(v, lados_), zip(v[1:], lados_[1:])):
            n = max(1, round((q - p).length / passo))
            b = bloco('passeio_%d_%d' % (round(p.x / 24), round(p.z / 24)))
            for i in range(n):
                a, c, la, lc = p.lerp(q, i / n), p.lerp(q, (i + 1) / n), l.lerp(g, i / n), l.lerp(g, (i + 1) / n)
                b.k.pol([(k.x, k.y, k.z) for k in horario3([a - la, a + la, c + lc, c - lc])], cores[i % len(cores)])
            for s in (-1, 1):
                sai = [k + e.normalized() * 0.16 * s for k, e in ((p + l * s, l), (q + g * s, g))]
                a, c = [Vector((k.x, 0.034, k.z)) for k in sai]
                b.k.quad(*horario3([Vector(((p + l * s * 0.9).x, 0.034, (p + l * s * 0.9).z)), a, c, Vector(((q + g * s * 0.9).x, 0.034, (q + g * s * 0.9).z))]), borda)
                f = [a, c, c - Vector((0, 0.3, 0)), a - Vector((0, 0.3, 0))]
                b.k.quad(*(f if s < 0 else f[::-1]), borda)
            b.casco([k + Vector((0, h, 0)) for k in (p - l, p + l, q + g, q - g) for h in (-0.3, 0.0)])
    o.depois.append(faz)


def painel80(b, x, y, z, yaw, semente=0, s=1.0):
    cores = ('ClothPink', 'LabTeal', 'ClothYellow', 'ClothOrange', 'White', 'LumeViolet')
    c = lambda i: cores[(i + semente) % len(cores)]
    with b.frame(x, y, z, yaw):
        plano = lambda pts, cor, h, em='d': getattr(b, em).pol([(u * s, v * s, h) for u, v in pts], cor)
        roda = lambda u, v, r, n=16, a0=0.0, a1=math.tau: [(u + math.cos(a0 + (a1 - a0) * i / n) * r, v + math.sin(a0 + (a1 - a0) * i / n) * r) for i in range(n if a1 - a0 > 6.2 else n + 1)]
        plano([(-1.9, 0.0), (0.1, 0.0), (-0.9, 1.9)], c(0), 0.012)
        plano([(-1.55, 0.2), (-0.25, 0.2), (-0.9, 1.45)], 'ClothNavy', 0.02)
        plano(roda(0.75, 1.25, 0.72), c(1), 0.016)
        for i in range(4): plano([(0.05 + i * 0.05, 0.86 + i * 0.22), (1.45 - i * 0.05, 0.86 + i * 0.22), (1.45 - i * 0.05, 0.94 + i * 0.22), (0.05 + i * 0.05, 0.94 + i * 0.22)], 'ClothNavy', 0.024)
        plano(roda(1.75, 0.0, 0.62, 10, 0.0, math.pi), c(2), 0.014)
        zig = [(-1.9 + 0.42 * i, 2.25 + (0.3 if i % 2 else 0.0)) for i in range(10)]
        for p, q in zip(zig, zig[1:]): b.g.tube((p[0] * s, p[1] * s, 0.04), (q[0] * s, q[1] * s, 0.04), 0.03, sides=5, color=('Neon', 'LumeCyan')[semente % 2], caps=(False, False))
        for i in range(9): plano(roda(-1.7 + (i % 3) * 0.22, 2.75 + (i // 3) * 0.22, 0.06, 7), 'White', 0.012)


def gambiarra_festa(b, pts, passo=0.6, cores=('TorchGlow', 'HotSpark', 'TorchGlow'), r=0.055, cai=0.0, fio='MetalDark'):
    resto = 0.0
    for p, q in zip(pts, pts[1:]):
        p, q = Vector(p), Vector(q)
        L = (q - p).length
        em = lambda t: p.lerp(q, t) - Vector((0, cai * 4 * t * (1 - t), 0))
        m = max(1, round(L / 1.6)) if cai else 1
        if fio:
            for i in range(m): b.d.tube(em(i / m), em((i + 1) / m), 0.012, sides=3, color=fio, caps=(False, False))
        v = resto
        while v < L:
            c = em(v / L)
            b.g.tube((c.x, c.y - r * 2.0, c.z), (c.x, c.y, c.z), r, r * 0.6, 5, cores[round((v + p.x) / passo) % len(cores)])
            v += passo
        resto = v - L


def horario3(p, sobe_=0.0):
    p = [Vector(q) + Vector((0, sobe_, 0)) for q in p]
    return p if sum(p[i - 1].x * p[i].z - p[i].x * p[i - 1].z for i in range(len(p))) < 0 else p[::-1]


