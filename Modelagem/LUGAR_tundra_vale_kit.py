from LUGAR_ilha_campo_kit import *
from LUGAR_ilha_mato_kit import *
import OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_luzia, OFICINA_acervo_tundra_vale
import OFICINA_chao, numpy as np
from OFICINA_chao import Chao
from OFICINA_acervo_tundra_neve import neve_guardas, neve_peitoris

for modulo_ in (OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_luzia, OFICINA_acervo_tundra_vale):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)


def tabuas(nome, tons, moldura='PlasterCream', raros=None): estilos[nome] = dict(estilos['tabua'], base=tons[0], tons=tons, raros=raros or (tons[0],), moldura=moldura, topo='WoodDark', vao=tons[0], fiada=0.3, tinta=0.4, relevo=0.2, alto=0.016)


tabuas('vl_tabua', ('PlankDark', 'WoodDark', 'PlankDark'), 'TimberRed')
tabuas('vl_vermelha', ('TimberRed', 'TimberRedDark', 'TimberRed'), 'PlasterWhite')
tabuas('vl_verde', ('PaintGreen', 'PaintGreen'), 'PlasterCream')
tabuas('vl_lambri', ('PlankLight', 'WoodLight', 'PlankLight'), 'WoodDark')
estilos['vl_reboco'] = dict(estilos['reboco_creme'], base='PlasterCream', tons=('PlasterCream', 'PlasterWhite'), raros=('StoneDust',), vao='PlasterCream', moldura='TimberRed', topo='WoodDark', descasca=False)
estilos['vl_pedra'] = dict(estilos['fundacao'], base='StoneBlockDark', tons=('StoneBlockDark', 'StoneBlock', 'CastleStoneDark'), raros=('SlateDark',), topo='CastleStoneLight', moldura='WoodDark', vao='StoneBlockDark')
estilos['vl_quente'] = dict(estilos['vl_reboco'], meia=(1.1, 'vl_lambri'), moldura='WoodDark')
tabuas('vl_escura', ('PlankDark', 'WoodDark', 'PlankDark'), 'WoodDark')
estilos['vl_saguao'] = dict(estilos['vl_reboco'], meia=(1.9, 'vl_escura'), moldura='WoodDark')
estilos['vl_quarto'] = dict(estilos['vl_reboco'], base='PlasterPeach', tons=('PlasterPeach', 'PlasterCream'), vao='PlasterPeach', meia=(1.0, 'vl_lambri'), moldura='WoodDark')
estilos['vl_mar'] = dict(estilos['duas_azulejo'])
pisos['vl_piscina'] = dict(lado=(0.6, 0.6), tons=('EyeWhite', 'PlasterSky'), chance=0.6)
cor_piso['vl_piscina'], borda_piso['vl_piscina'] = 'EyeWhite', 'LabTeal'
OFICINA_chao.pisosDeChao.update({
    'neve_batida': dict(ordem=2, alto=0.045, tons=('SnowMid',), macia=0.7),
    'pedra_limpa': dict(OFICINA_chao.pisosDeChao['laje'], tons=('CastleStone', 'StoneBlock', 'CastleStoneDark')),
    'rua_limpa': dict(OFICINA_chao.pisosDeChao['paralelepipedo'], tons=('StoneBlock', 'StoneBlockDark', 'CastleStoneDark', 'RockMid'))})


def macio_(t): return 0.0 if t <= 0 else 1.0 if t >= 1 else t * t * (3 - 2 * t)


def aguaDeNeve(b, eave0, eave1, alto0, alto1, esp=0.3, semente=1, passo=1.5, pingos=True):
    a, c, d, e = (Vector(q) for q in (eave0, eave1, alto1, alto0))
    cima = (c - a).cross(e - a).normalized()
    if cima.y < 0: cima = -cima
    L, sobe = (c - a).length, (e - a)
    H = sobe.length
    n = max(2, round(L / passo))
    aneis = []
    eixo = (c - a).normalized()
    for i in range(n + 1):
        t = i / n
        p, q = a.lerp(c, t), e.lerp(d, t)
        if i in (0, n): p, q = p - eixo * 0.09 * (1 if i == 0 else -1), q - eixo * 0.09 * (1 if i == 0 else -1)
        s = (q - p).normalized()
        f = esp * (0.78 if i in (0, n) else 1.0 + 0.22 * ruido(i * 0.83 + semente * 3.7, semente * 1.3))
        beira = 0.07 + 0.07 * ruido(i * 1.31 + semente, 7.7)
        g = 0.5 * esp if i in (0, n) else 0.0
        aneis.append([p + s * u + cima * v for u, v in ((0.04, 0.01), (-beira, 0.016), (-beira - 0.06, f * 0.38), (-beira, f * 0.8 - g * 0.2), (0.12, f), (0.5, f * 1.04), (H * 0.5, f * 1.0), (H - 0.1, f * 0.98))] + [q + Vector((0, f * 0.94 / max(0.3, cima.y), 0)), q + Vector((0, 0.008, 0))])
    b.k.rings(aneis, 'Snow', (True, True), False)
    if not pingos: return
    rng = random.Random(semente * 17)
    u = rng.uniform(0.2, 0.7)
    while u < L - 0.15:
        p = a + eixo * u
        s = (e - a).normalized()
        m, r = rng.uniform(0.16, 0.52), rng.uniform(0.022, 0.04)
        q = p - s * 0.04 + Vector((0, 0.03, 0))
        b.d.tube(q, q - Vector((0, m, 0)), r, 0.003, 5, 'Ice', (False, False), False)
        u += rng.choice((0.16, 0.24, 0.3, 0.9, 1.6))


def neve(c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.55, abas=(True, True), esp=0.3, semente=1, lados=(1, -1), pingos=True, recua=0.75):
    def faz(b):
        t = c.te
        X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
        if eixo == 'x': u0, u1, v0, v1 = X0 + t / 2, X1 - t / 2, Z0, Z1
        else: u0, u1, v0, v1 = Z0 + t / 2, Z1 - t / 2, X0, X1
        meio, meia = (v0 + v1) / 2, (v1 - v0) / 2
        ergue = h / meia * 0.07 + 0.02
        a0, a1 = u0 - (beiral if abas[0] else -recua), u1 + (beiral if abas[1] else -recua)
        baixo, alto = y + ergue - h / meia * beiral, y + ergue + h
        pt = (lambda u, v, y_: (u, y_, v)) if eixo == 'x' else (lambda u, v, y_: (v, y_, u))
        for s in lados:
            w = meio + s * (meia + beiral)
            aguaDeNeve(b, pt(a0, w, baixo), pt(a1, w, baixo), pt(a0, meio, alto), pt(a1, meio, alto), esp, semente * 5 + s, pingos=pingos)
    depois(c, faz)


def telhado_nevado(c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.55, abas=(True, True), e='ardosia_escura', semente=1, esp=0.3, pingos=True, recua=0.75, **op):
    c.telhado(x0, x1, z0, z1, y, h, eixo, e, beiral, abas=abas, **op)
    neve(c, x0, x1, z0, z1, y, h, eixo, beiral, abas, esp, semente, pingos=pingos, recua=recua)


def por_fora(c, nome, lado, u, borda, y=0.02, motivo='encostado na parede de fora, entre as janelas', **op):
    eixo, sinal = lados_ret[lado]
    d = borda + sinal * (acervo[nome].d / 2 + 0.05)
    return c.obra.item(None, nome, u if eixo else d, y, d if eixo else u, giros[lado], corpo=c, livre=motivo, **op)


def pedra_vestida(c, x0, x1, z0, z1, y0, y1, semente=1):
    def faz(b):
        rng = random.Random(semente)
        tons = ('StoneBlock', 'StoneBlockDark', 'CastleStoneDark', 'StoneDust', 'RockMid', 'CastleStone')
        y, fila = y0, 0
        while y < y1 - 0.06:
            h = min(y1 - y, rng.uniform(0.2, 0.32))
            for eixo, borda, sinal, a, d in (('z', z1, 1, x0, x1), ('z', z0, -1, x0, x1), ('x', x1, 1, z0, z1), ('x', x0, -1, z0, z1)):
                u = a
                while u < d - 0.04:
                    w = min(d - u, rng.uniform(0.28, 0.62))
                    if d - u - w < 0.16: w = d - u
                    sai = rng.uniform(0.025, 0.07)
                    p, q = sorted((borda - sinal * 0.02, borda + sinal * sai))
                    m = 0.012
                    if eixo == 'z': b.d.tijolo(u + m, y + m, p, u + w - m, y + h - m, q, rng.choice(tons))
                    else: b.d.tijolo(p, y + m, u + m, q, y + h - m, u + w - m, rng.choice(tons))
                    u += w
            y += h
            fila += 1
    depois(c, faz)


def monte(b, pts, larg=0.34, alto=0.16, semente=1, cor='Snow'):
    pts = [Vector(q) for q in pts]
    aneis = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        l = Vector((d.z, 0, -d.x)).normalized()
        f = 0.35 if i in (0, len(pts) - 1) else 1 + 0.25 * ruido(i * 0.9 + semente, 2.2)
        aneis.append([p + l * larg / 2 * u * (0.7 if f < 0.5 else 1) + Vector((0, alto * f * v, 0)) for u, v in ((-1, -0.06), (-1.04, 0.45), (-0.6, 0.92), (0, 1.0), (0.6, 0.92), (1.04, 0.45), (1, -0.06))])
    b.k.rings(aneis, cor, (True, True), False)


def neve_na_linha(c, a, d, larg=0.3, alto=0.15, semente=1):
    a, d = Vector(a), Vector(d)
    n = max(2, round((d - a).length / 1.2))
    depois(c, lambda b: monte(b, [a.lerp(d, i / n) for i in range(n + 1)], larg, alto, semente))


def varanda_madeira(c, nome, x0, x1, z0, z1, y, abre=(), postes=(), laje=0.25, recorte='PlankLight'):
    s = c.sala(nome, x0, x1, z0, z1, y, ceu=True, piso='tabuao', laje=laje)
    linha = [(x0 + 0.07, z0 + 0.02), (x0 + 0.07, z1 - 0.07), (x1 - 0.07, z1 - 0.07), (x1 - 0.07, z0 + 0.02)]
    c.guardas.append(('madeira', [[(x, y, z) for x, z in linha]]))

    def tabuinhas(b):
        for (xa, za), (xb, zb) in zip(linha, linha[1:]):
            L = math.hypot(xb - xa, zb - za)
            n = max(2, round(L / 0.3))
            with b.frame(xa, y, za, math.degrees(math.atan2(xb - xa, zb - za))):
                for i in range(n):
                    v = L * (i + 0.5) / n
                    b.d.tijolo(-0.022, 0.14, v - 0.1, 0.022, 0.9, v + 0.1, recorte)
    depois(c, tabuinhas)
    for x, z, base in postes:
        c.solido(x - 0.11, x + 0.11, z - 0.11, z + 0.11, base, y - laje, 'WoodDark')
    return s


def assenta(o, chao, M, casas, raio=60.0, folga=0.32, sobe=1.3, margem=1.9):
    chao.relevo(raio)
    f = chao.campo
    n, passo = len(f['y']), f['passo']
    e = f['x0'] + np.arange(n) * passo
    X, Z = (q.ravel() for q in np.meshgrid(e, e, indexing='ij'))
    base = np.array([M(x, z) for x, z in zip(X, Z)])
    U, W = (q.ravel() for q in np.meshgrid(np.arange(-raio, raio, 0.6), np.arange(-raio, raio, 0.6), indexing='ij'))
    y = chao.topos(U, W)
    ok = ~np.isnan(y)
    desce = np.full(len(U), folga)
    for q in chao.formas:
        if q.grupo and chao.grupos[q.grupo]['macia']: desce[q.tem(U, W)] = chao.grupos[q.grupo]['alto'] + 0.05
    P = [np.column_stack((U[ok], W[ok], (y - desce)[ok], np.full(ok.sum(), margem)))]
    for x0, x1, z0, z1, h in casas:
        A, B = (q.ravel() for q in np.meshgrid(np.arange(x0, x1 + 0.3, 0.6), np.arange(z0, z1 + 0.3, 0.6), indexing='ij'))
        P.append(np.column_stack((A, B, np.full(len(A), h), np.full(len(A), 1.2))))
    P = np.vstack(P)
    teto = np.full(len(X), 1e9)
    for i in range(0, len(P), 400):
        q = P[i:i + 400]
        d = np.hypot(X[:, None] - q[:, 0], Z[:, None] - q[:, 1])
        teto = np.minimum(teto, (q[:, 2] + sobe * np.maximum(0, d - q[:, 3])).min(1))
    fim = np.clip((raio - 1.0 - np.hypot(X, Z)) / 3.0, 0, 1)
    f['y'] = (np.minimum(base, teto) * fim).reshape(n, n)


def pe_de_neve(o, c, chao, linhas, alto=0.34, largo=1.0, semente=1):
    def livre(x, z):
        for f in c.furadas:
            if not f['passagem']: continue
            u, v, yaw = f['frente']
            a = math.radians(yaw)
            du, dv = x - u, z - v
            if abs(du * math.cos(a) - dv * math.sin(a)) < f['w'] / 2 + 0.75 and abs(du * math.sin(a) + dv * math.cos(a)) < 1.0: return False
        return True

    def faz():
        b = bloco('neve_pe_' + c.nome)
        for n_, ((x0, z0), (x1, z1), (nx, nz)) in enumerate(linhas):
            L = math.hypot(x1 - x0, z1 - z0)
            n = max(2, round(L / 0.55))
            aneis = []

            def fecha_():
                if len(aneis) > 2: b.k.rings([a for a in aneis], 'Snow', (True, True), True)
                aneis.clear()
            for i in range(n + 1):
                t = i / n
                x, z = x0 + (x1 - x0) * t, z0 + (z1 - z0) * t
                h = alto * (0.62 + 0.75 * ruido(t * L * 0.55 + semente * 3.1, n_ * 2.7 + semente))
                w = largo * (0.85 + 0.7 * ruido(t * L * 0.42 + 9.0, n_ * 1.9 + semente))
                p = [c.mundo(x + nx * q, 0, z + nz * q) for q in (0.0, w)]
                piso = chao.topos(np.array([p[0][0] + (p[1][0] - p[0][0]) * k for k in (0.3, 0.7, 1.0)]), np.array([p[0][2] + (p[1][2] - p[0][2]) * k for k in (0.3, 0.7, 1.0)]))
                if not livre(x, z) or not np.isnan(piso).all():
                    fecha_()
                    continue
                if not aneis or i == n: h, w = h * 0.3, w * 0.55
                ponto = lambda q, y: (lambda m: Vector((m[0], o.terreno(m[0], m[2]) + y, m[2])))(c.mundo(x + nx * q, 0, z + nz * q))
                aneis.append([ponto(-0.06, -0.3), ponto(-0.06, h), ponto(w * 0.22, h * 0.92), ponto(w * 0.5, h * 0.55), ponto(w * 0.78, h * 0.2), ponto(w, -0.05), ponto(w, -0.3)])
            fecha_()
    o.depois.append(faz)


def rochas_nevadas(o, lugares, semente=1):
    def faz():
        rng = random.Random(semente)
        for x, z, s in lugares:
            b, y = bloco('rochas_%d_%d' % (round(x / 24), round(z / 24))), o.terreno(x, z)
            for k in range(3):
                q = s * (1.0, 0.62, 0.42)[k]
                u, v = x + (0 if k == 0 else rng.uniform(-1, 1) * s * 1.1), z + (0 if k == 0 else rng.uniform(-1, 1) * s * 1.1)
                h = o.terreno(u, v)
                b.k.blob((u, h + q * 0.12, v), (q, q * 0.72, q * 0.86), ('SlateDark', 'RockMid', 'SlateRock')[(k + int(s * 10)) % 3], 2, 0.2, int(abs(x) * 7 + k))
                b.k.blob((u, h + q * 0.56, v), (q * 0.84, q * 0.36, q * 0.72), 'Snow', 2, 0.08, int(abs(z) * 5 + k))
            b.casco([(x + math.cos(math.tau * i / 8) * s * 0.9, y + e, z + math.sin(math.tau * i / 8) * s * 0.78) for i in range(8) for e in (-0.5, s * 0.6)])
    o.depois.append(faz)
