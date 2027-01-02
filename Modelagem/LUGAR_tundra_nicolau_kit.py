from LUGAR_vila_kit import *
import OFICINA
from OFICINA_mapas import *
from OFICINA_chao import Chao, pisosDeChao
from OFICINA_natureza import pedregulho
from OFICINA_acervo_tundra import *
from ABISMO_marcenaria import escrita
from ABISMO_obra import agua
import OFICINA_acervo_forma as fm
import OFICINA_acervo_cidade, OFICINA_acervo_tundra_nicolau as nic
from OFICINA_acervo_forma_lazer import tor, cx as caixa_, ripa, tubo, aro, macio, bolha

for modulo_ in (OFICINA_acervo_cidade, nic):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)


def escamas(b, p, fora, e, rng):
    H = ((p[3] + p[2]) / 2 - (p[0] + p[1]) / 2).length
    m = max(1, round(H / 0.58))
    ponto = lambda uu, vv, z: p[0].lerp(p[1], uu).lerp(p[3].lerp(p[2], uu), vv) + fora * z
    for r in range(m):
        v0, v1 = r / m, min(1.0, (r + 1.1) / m)
        larg = (ponto(1, v0, 0) - ponto(0, v0, 0)).length
        n = max(1, round(larg / 0.62))
        for i in range(n + r % 2):
            a, c = max(0.0, (i - 0.5 * (r % 2)) / n), min(1.0, (i + 1 - 0.5 * (r % 2)) / n)
            if (c - a) * larg < 0.12: continue
            g, cor, z = 0.008 / larg, rng.choice(e['tons']) if rng.random() > 0.1 else rng.choice(e['raros']), rng.uniform(0.05, 0.07)
            q = [(a + g, v0 + 0.36 / m), ((a + c) / 2, v0 + 0.02 / m), (c - g, v0 + 0.36 / m)]
            pe = [ponto(u, v, z) for u, v in q]
            b.d.pol(pe + [ponto(c - g, v1, 0.014), ponto(a + g, v1, 0.014)], cor)
            for w in range(2): b.d.quad(ponto(*q[w], 0.0), ponto(*q[w + 1], 0.0), pe[w + 1], pe[w], e['topo'])


estilos['nic_escama'] = dict(estilos['escama'], tons=('RoofShingleDark', 'WoodDark', 'RoofShingleDark', 'BarkDark'), raros=('DeadWood', 'RoofShingle'), cobre=escamas)
estilos['nic_dentro'] = dict(estilos['tabua'], base='PlankDark', tons=('PlankDark', 'WoodDark'), tinta=0.0, relevo=0.0, meia=(1.25, 'nic_lambri'))
estilos['nic_lambri'] = dict(estilos['tabua'], base='TimberRedDark', tons=('TimberRedDark',), tinta=0.0, relevo=0.0)
estilos['nic_verde'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight',), tinta=0.0, relevo=0.0, meia=(1.1, 'nic_lambri_verde'))
estilos['nic_lambri_verde'] = dict(estilos['tabua'], base='PaintGreen', tons=('PaintGreen',), tinta=0.0, relevo=0.0)
estilos['nic_tora'] = dict(estilos['tora'], tora=0.36)
estilos['nic_escura'] = dict(estilos['tora_escura'], tora=0.36)
estilos['nic_claro'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight',), tinta=0.0, relevo=0.0)
pisosDeChao['neve_batida'] = dict(ordem=2, alto=0.045, tons=('SnowMid',), macia=0.7)
pisos['nic_tabuao'] = dict(lado=(3.0, 0.42), tons=('PlankDark', 'WoodDark', 'PlankDark', 'WoodLight'), chance=1.0)
cor_piso['nic_tabuao'], borda_piso['nic_tabuao'] = 'PlankDark', 'WoodDark'


def depois(c, faz):
    def roda():
        with c.quadro(): faz(c.b)
    c.telhados.append(roda)


def beirais(c, x0, x1, z0, z1, y, sai, cai, lados='nslo', estilo_='nic_escama', entra=0.0, sobe=0.0, comeca=0.0, vao=0.0):
    t = c.te
    X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t + comeca, z1 + t
    a, d = sai, entra

    def faz(b):
        fora_ = [(X0 - (a if 'o' in lados else 0), Z0 - (a if 's' in lados else 0)), (X1 + (a if 'l' in lados else 0), Z0 - (a if 's' in lados else 0)), (X1 + (a if 'l' in lados else 0), Z1 + (a if 'n' in lados else 0)), (X0 - (a if 'o' in lados else 0), Z1 + (a if 'n' in lados else 0))]
        dentro_ = [(X0 + d, Z0 + d), (X1 - d, Z0 + d), (X1 - d, Z1 - d), (X0 + d, Z1 - d)]
        alto = lambda q, h: (q[0], h, q[1])
        for k, (lado, i, j) in enumerate((('s', 1, 0), ('l', 2, 1), ('n', 3, 2), ('o', 0, 3))):
            if lado in lados: agua(b, alto(fora_[i], y - cai), alto(fora_[j], y - cai), alto(dentro_[j], y + sobe), alto(dentro_[i], y + sobe), estilo_, seed=k + round(y * 7))
            if lado not in lados or entra: continue
            p = [Vector(q) for q in (alto(fora_[i], y - cai), alto(fora_[j], y - cai), alto(dentro_[j], y + sobe), alto(dentro_[i], y + sobe))]
            m = vao / (p[1] - p[0]).length if lado == 'n' else 0
            for u, v in ((0, 0.5 - m), (0.5 + m, 1)) if m else ((0, 1),): manta_(b, p[0].lerp(p[1], u), p[0].lerp(p[1], v), p[3].lerp(p[2], v), p[3].lerp(p[2], u), k + round(y * 3) + round(u * 9))
    depois(c, faz)


def manta_(b, p0, p1, p2, p3, semente):
    p0, p1, p2, p3 = (Vector(q) for q in (p0, p1, p2, p3))
    n = (p1 - p0).cross(p3 - p0).normalized()
    rng, m, linhas = random.Random(semente), max(3, round((p1 - p0).length / 0.7)), []
    for i in range(m + 1):
        t = i / m
        pe, topo = p0.lerp(p1, t), p3.lerp(p2, t)
        w, g = rng.uniform(0.22, 0.62), rng.uniform(0.8, 1.2) * (0.5 if i in (0, m) else 1.0)
        sobra = (pe - topo).normalized() * 0.07
        em_ = lambda v, e: pe.lerp(topo, v) + n * e
        linhas.append([em_(0, 0.0) + sobra * 0.3, em_(0, 0.1 * g) + sobra, em_(0.06, 0.2 * g), em_(w * 0.6, 0.22 * g), em_(w * 0.92, 0.14 * g), em_(w, 0.02)])
    with fm.dentro(b) as p: p.aneis(linhas, 'Snow', liso=True)


def empena(b, pts, z0, z1, cor='RootDark'):
    with fm.dentro(b) as p: p.aneis([[(x, y, z) for x, y in pts] for z in (z0, z1)], cor)
    b.casco([(x, y, z) for x, y in pts for z in (z0, z1)])


def bicho_de_cumeeira(c, x, y, z, yaw, s=1.0, i=0): depois(c, lambda b: desenha(b, 'nic_cabeca', x, y, z, yaw, i) if s == 1 else com_escala(b, x, y, z, yaw, s, i))


def com_escala(b, x, y, z, yaw, s, i):
    with b.frame(x, y, z, yaw, 0, 0, s): desenha(b, 'nic_cabeca', 0, 0, 0, 0, i)


def costelas(c, lado, borda, us, y0, y1, cor='BarkDark', g=0.09, sai=0.1):
    for u in us:
        q = (u - g, u + g, *sorted((borda, borda + sai if lado in 'nl' else borda - sai)))
        c.solido(*(q if lado in 'ns' else (q[2], q[3], q[0], q[1])), y0, y1, cor, fora=True)


def janela_quente(c, sala, lado, u, w=1.5, h=1.5, y=0.95, tipo='janela', **op): c.janela(sala, lado, u, w, h, y, tipo, **op)


def pinhal(o, pontos):
    for i, (x, z) in enumerate(pontos): o.poe('nic_pinheiro', x, z, (i * 67) % 360, semente=(i * 2 + i // 3) % 3)


def montes(o, lista):
    def faz():
        for i, (x, z, r, h, *e) in enumerate(lista): monte_neve(bloco('verde_monte_%d_%d' % (round(x / 24), round(z / 24))), x, o.terreno(x, z), z, r, h, i + 3, e[0] if e else 1.3, i * 47)
    o.depois.append(faz)


def lamp(o, *pontos):
    for x, z, g in pontos: o.poe('nic_lampiao', x, z, g)


def teto(c, x0, x1, z0, z1, y, h, eixo, e, beiral=0.8, abas=(True, True), cor='BarkLight', sobe=0.24, **op):
    t = c.te
    if eixo == 'x': lados = [(a, b_, z0 - t + 0.04, z1 + t - 0.04) for (a, b_), on in (((x0 - t + 0.02, x0), abas[0]), ((x1, x1 + t - 0.02), abas[1])) if on]
    else: lados = [(x0 - t + 0.04, x1 + t - 0.04, a, b_) for (a, b_), on in (((z0 - t + 0.02, z0), abas[0]), ((z1, z1 + t - 0.02), abas[1])) if on]
    for q in lados: c.solido(*q, y - 0.02, y + sobe + 0.03, cor)
    c.telhado(x0, x1, z0, z1, y + sobe, h, eixo, e, beiral, abas=abas, **op)


def cordao(b, pontos, cai=0.16, passo=0.7):
    with fm.dentro(b) as p:
        for a, c in zip(pontos, pontos[1:]):
            a, c = Vector(a), Vector(c)
            L = (c - a).length
            em_ = lambda t: a.lerp(c, t) - Vector((0, cai * 4 * t * (1 - t), 0))
            m = max(2, min(8, round(L / 1.2)))
            p.cano([em_(i / m) for i in range(m + 1)], 0.014, 'CharStrap', 4)
            n = max(1, round(L / passo))
            for i in range(n):
                q = em_((i + 0.5) / n)
                bolha(p, (q.x, q.y - 0.04, q.z), (0.05, 0.065, 0.05), 'TorchGlow', 6, 4, 'g')


def festoes(c, x0, x1, y, z, passo=1.8):
    n = max(1, round((x1 - x0) / passo))
    depois(c, lambda b: cordao(b, [(x0 + (x1 - x0) * i / n, y, z) for i in range(n + 1)]))
