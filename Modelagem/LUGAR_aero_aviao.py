from OFICINA import *
from OFICINA_escada import vira
from ABISMO_marcenaria import escrita
import OFICINA_acervo_ilha_aero
from OFICINA_acervo_ilha_aero import motorRadial

if OFICINA_acervo_ilha_aero not in modulos: modulos.append(OFICINA_acervo_ilha_aero)

meioY, foraA, foraB, dentroA, dentroB = 3.9, 2.95, 3.15, 2.72, 2.93
pisoCabine, pisoPorao, pisoCarga = 4.1, 1.38, 1.5
niveis = (0.75, 0.86, 1.12, 1.5, 2.1, 2.9, 3.7, 4.1, 4.62, 4.86, 5.4, 5.66, 6.1, 6.4, 6.72, 6.96, 7.05)
reto = (-13.6, 9.6)
nariz = ((9.6, 1.0, 0.0), (11.2, 0.985, 0.0), (12.4, 0.95, -0.03), (13.3, 0.89, -0.08), (14.5, 0.73, -0.24), (15.5, 0.54, -0.44), (16.3, 0.32, -0.62), (16.75, 0.1, -0.74))
cauda = ((-13.6, 1.0, 0.0), (-15.4, 0.94, 0.1), (-17.4, 0.78, 0.42), (-19.4, 0.55, 0.92), (-21.2, 0.3, 1.42), (-22.4, 0.1, 1.72))
portas = {'frente': (-1, 6.6, 8.2, 4.1, 6.4), 'carga': (1, -8.0, -5.3, 1.5, 3.7)}


def largura(y, a, b):
    t = (y - meioY) / b
    return a * math.sqrt(max(0.0, 1 - t * t))


def aperta(y): return meioY + (y - meioY) * dentroB / foraB


def ponto(z, lado, y, escala=1.0, sobe=0.0, dentro=False):
    a, b = (dentroA, dentroB) if dentro else (foraA, foraB)
    v = aperta(y) if dentro else y
    return Vector((lado * largura(v, a, b) * escala, meioY + (v - meioY) * escala + sobe, z))


def cor_de(y): return 'SteelGrayLight' if y < 2.9 else 'Airliner' if y < 4.1 else 'AirlinerOrange' if y < 4.6 else 'AirlinerTeal' if y < 5.6 else 'Airliner'


def furo_em(lado, y0, y1, z0, z1): return any(s == lado and a - 1e-3 <= z0 and z1 <= c + 1e-3 and lo - 1e-3 <= y0 and y1 <= hi + 1e-3 for s, a, c, lo, hi in portas.values())


def janelas_z(): return [z for z in np.arange(-12.4, 9.2, 0.92) if not 6.0 < z < 8.8]


def fuselagem(b):
    k = b.k
    estacoes = unicos([*reto, *np.linspace(*reto, 9)[1:-1], *[v for q in portas.values() for v in q[1:3]], *[v for z in janelas_z() for v in (z - 0.19, z + 0.19)]])
    vidro = lambda z0, z1: any(abs((z0 + z1) / 2 - z) < 0.05 and z1 - z0 < 0.4 for z in janelas_z())
    for lado in (-1, 1):
        for y0, y1 in zip(niveis, niveis[1:]):
            for z0, z1 in zip(estacoes, estacoes[1:]):
                if furo_em(lado, y0, y1, z0, z1): continue
                p = [ponto(z, lado, y) for z, y in ((z0, y0), (z0, y1), (z1, y1), (z1, y0))]
                q = [ponto(z, lado, y, dentro=True) for z, y in ((z0, y0), (z0, y1), (z1, y1), (z1, y0))]
                fora = Vector((lado * 0.4 if y0 < 1 or y1 > 6.9 else lado, (y0 + y1) / 2 - meioY, 0))
                if abs(y0 - 4.86) < 1e-6 and vidro(z0, z1):
                    m = [(u + v) / 2 for u, v in zip(p, q)]
                    vira(b.v, m, 'Glass', fora)
                    for i in range(4):
                        j = (i + 1) % 4
                        vira(b.d, (p[i], p[j], q[j], q[i]), 'SteelGrayLight', sum(m, Vector()) / 4 - (p[i] + p[j]) / 2)
                    continue
                vira(k, p, cor_de(y0), fora)
                y = aperta(y0)
                if y1 >= 1.5: vira(k, q, 'PlasterCream' if y0 >= 5.4 else 'PlasterMint' if y0 >= 4.1 else 'SteelGrayLight' if y0 >= 1.5 else 'SteelGrayDark', -fora)
    for s, z0, z1, y0, y1 in portas.values():
        for za, zb, ya, yb in ((z0, z0, y0, y1), (z1, z1, y0, y1)):
            ys = [y for y in niveis if ya - 1e-3 <= y <= yb + 1e-3]
            for u, v in zip(ys, ys[1:]): vira(k, (ponto(za, s, u), ponto(za, s, v), ponto(za, s, v, dentro=True), ponto(za, s, u, dentro=True)), 'SteelGrayLight', (0, 0, 1 if za == z0 else -1))
        for y, n in ((y1, -1),): vira(k, (ponto(z0, s, y), ponto(z1, s, y), ponto(z1, s, y, dentro=True), ponto(z0, s, y, dentro=True)), 'SteelGrayLight', (0, n, 0))
        x0, x1 = sorted((s * (1.4 if y0 < 2 else 2.55), s * (foraA + 0.05 if y0 > 2 else 2.0)))
        k.tijolo(x0, y0 - 0.22, z0 + 0.01, x1, y0 - 0.012, z1 - 0.01, 'SteelGrayDark')
        b.solido(x0, y0 - 0.22, z0, x1, y0, z1)
    for secoes, fim in ((nariz, 1), (cauda, -1)):
        for (z0, e0, s0), (z1, e1, s1) in zip(secoes, secoes[1:]):
            for lado in (-1, 1):
                for y0, y1 in zip(niveis, niveis[1:]):
                    p = [ponto(z0, lado, y0, e0, s0), ponto(z0, lado, y1, e0, s0), ponto(z1, lado, y1, e1, s1), ponto(z1, lado, y0, e1, s1)]
                    fora = sum(p, Vector()) / 4 - Vector((0, meioY + (s0 + s1) / 2, (z0 + z1) / 2 - fim * 1.5))
                    para_brisa = fim > 0 and abs(z0 - 13.3) < 0.01 and 5.3 < y0 < 6.6 or fim > 0 and abs(z0 - 12.4) < 0.01 and 5.3 < y0 < 6.0
                    if para_brisa:
                        vira(b.v, p, 'Glass', fora)
                        for i in range(4): b.d.tube(p[i], p[(i + 1) % 4], 0.045, None, 5, 'SteelGrayDark', (False, False))
                        continue
                    cor = cor_de(y0) if z1 < 15.6 else 'ClothBlack'
                    if fim < 0 and z1 < -17: cor = 'AirlinerTeal' if 4.1 <= y0 < 5.6 else cor
                    vira(k, p, cor, fora)
                    if fim > 0 and z0 < 13.2:
                        q = [ponto(z0, lado, y0, e0, s0, True), ponto(z0, lado, y1, e0, s0, True), ponto(z1, lado, y1, e1, s1, True), ponto(z1, lado, y0, e1, s1, True)]
                        if y1 > 4: vira(k, q, 'PlasterMint' if y0 < 5.4 else 'SteelGrayDark', -fora)
        z, e, s = secoes[-1]
        vira(k, [ponto(z, l, y, e, s) for l, ys in ((-1, niveis), (1, niveis[::-1])) for y in ys], 'ClothBlack' if fim > 0 else 'SteelGrayDark', (0, 0, fim))
    fecha_z(b, 13.3, 0.89, -0.08, 4.0, 5.36, 'SteelGrayDark')
    fecha_z(b, 9.1, 1.0, 0.0, 1.2, 3.86, 'SteelGrayDark', True)
    fecha_z(b, -13.4, 1.0, 0.0, 1.2, 7.0, 'PlasterCream', True)
    colisao(b)


def faixa_y(y0, y1, extra=()): return unicos([y0, y1, *[aperta(y) for y in niveis if y0 < aperta(y) < y1], *[y for y in extra if y0 < y < y1]])


def fecha_z(b, z, e, s, y0, y1, cor, solido=False):
    ys = faixa_y(y0, y1)
    n = -1 if z > 0 else 1
    for a, c in zip(ys, ys[1:]):
        xa, xc = largura(a, dentroA, dentroB) * e, largura(c, dentroA, dentroB) * e
        vira(b.k, ((-xa, a + s, z), (xa, a + s, z), (xc, c + s, z), (-xc, c + s, z)), cor, (0, 0, n))
    if solido: b.solido(-2.7, y0, z - 0.2, 2.7, y1, z)


def antepara(b, z, w, h, cor, piso=pisoCabine, centro=0.0, t=0.1):
    ys = faixa_y(piso, 6.8, (piso + h,))
    for a, c in zip(ys, ys[1:]):
        xa, xc = largura(a, dentroA, dentroB), largura(c, dentroA, dentroB)
        cortes = [((-xa, centro - w / 2), (-xc, centro - w / 2)), ((centro + w / 2, xa), (centro + w / 2, xc))] if c <= piso + h + 1e-3 else [((-xa, xa), (-xc, xc))]
        for (p0, p1), (q0, q1) in cortes:
            for s in (-1, 1): vira(b.k, ((p0, a, z + s * t / 2), (p1, a, z + s * t / 2), (q1, c, z + s * t / 2), (q0, c, z + s * t / 2)), cor, (0, 0, s))
            b.casco([(x, y, z + s * t / 2) for s in (-1, 1) for x, y in ((p0, a), (p1, a), (q0, c), (q1, c))])
    for x in (centro - w / 2, centro + w / 2): b.k.tijolo(x - 0.05, piso, z - t / 2 - 0.03, x + 0.05, piso + h, z + t / 2 + 0.03, 'SteelGrayLight', sem='b')
    b.k.tijolo(centro - w / 2 - 0.05, piso + h - 0.02, z - t / 2 - 0.03, centro + w / 2 + 0.05, piso + h + 0.08, z + t / 2 + 0.03, 'SteelGrayLight')


def colisao(b):
    for s in (-1, 1):
        for z0, z1 in ((-15.0, -8.1), (-5.2, 13.4)) if s > 0 else ((-15.0, 13.4),): b.solido(min(s * 1.9, s * 2.62), 1.68, z0, max(s * 1.9, s * 2.62), 2.0, z1)
        for z0, z1 in ((-13.4, -8.0), (-5.3, 9.1)) if s > 0 else ((-13.4, 9.1),): b.solido(min(s * 1.5, s * 1.74), 1.3, z0, max(s * 1.5, s * 1.74), 3.85, z1)
    b.solido(-1.9, 1.62, -18.3, 1.9, 1.9, -14.8)
    b.solido(-1.7, 1.62, 13.2, 1.7, 1.9, 16.0)
    grossos = (0.75, 1.12, 1.5, 2.1, 2.9, 3.7, 4.1, 4.86, 5.66, 6.4, 6.96, 7.05)
    for lado in (-1, 1):
        for y0, y1 in zip(grossos, grossos[1:]):
            zs = unicos([-13.6, 13.0, *[v for s, a, c, lo, hi in portas.values() if s == lado and lo - 1e-3 <= y0 and y1 <= hi + 1e-3 for v in (a, c)]])
            for z0, z1 in zip(zs, zs[1:]):
                if furo_em(lado, y0, y1, z0, z1): continue
                b.casco([ponto(z, lado, y, dentro=d) for z in (z0, z1) for y in (y0, y1) for d in (False, True)])
    for secoes in (((13.0, 0.9, -0.06), *nariz[4:]), cauda):
        for i in range(0, len(secoes) - 1, 2):
            a, c = secoes[i], secoes[min(i + 2, len(secoes) - 1)]
            b.casco([ponto(z, l, y, e * 0.98, s) for z, e, s in (a, c) for l in (-1, 1) for y in (0.75, 1.5, 2.9, 4.9, 6.1, 6.96)])


def asa(b, lado, raiz, ponta, x0, x1, y0, y1, grosso, cor='SteelGrayLight', beira='Airliner', solido=True):
    def perfil(x, z0, z1, y, g):
        L = z1 - z0
        return [Vector((lado * x, y + v * g, z0 + u * L)) for u, v in ((0, 0.0), (0.3, 0.42), (0.68, 0.62), (0.92, 0.36), (1, 0.0), (0.92, -0.26), (0.6, -0.34), (0.2, -0.16))]
    f = lambda t: (x0 + (x1 - x0) * t, raiz[0] + (ponta[0] - raiz[0]) * t, raiz[1] + (ponta[1] - raiz[1]) * t, y0 + (y1 - y0) * t, grosso * (1 - 0.62 * t))
    ts = (0, 0.36, 0.72, 0.96, 1.0)
    linhas = [perfil(*(f(t) if t < 1 else (lambda q: (q[0], q[1] + 0.35, q[2] - 0.35, q[3], q[4] * 0.3))(f(1)))) for t in ts]
    for i, (p, q) in enumerate(zip(linhas, linhas[1:])):
        meio = (sum(p, Vector()) + sum(q, Vector())) / 16
        for j in range(8):
            m = (j + 1) % 8
            quad = (p[j], p[m], q[m], q[j])
            vira(b.k, quad, beira if j in (3, 4) else cor if i < 3 else 'AirlinerTeal', sum(quad, Vector()) / 4 - meio)
    vira(b.k, linhas[-1], 'AirlinerTeal', (lado, 0, 0))
    if solido:
        for t0, t1 in ((0, 0.5), (0.5, 1)): b.casco([v for t in (t0, t1) for v in perfil(*f(t))])
    return f


def deriva(b, z0, z1, y0, y1, x=0.0, recua=2.6, cor='AirlinerTeal', grosso=0.22):
    base = [(z0, 0.0), (z0 + (z1 - z0) * 0.7, grosso), (z1, 0.0), (z0 + (z1 - z0) * 0.7, -grosso)]
    topo = [(z0 - 0.5, 0.0), (z0 - 0.5 + (z1 - z0) * 0.42, grosso * 0.5), (z1 - recua, 0.0), (z0 - 0.5 + (z1 - z0) * 0.42, -grosso * 0.5)]
    alt = lambda t: [Vector((x + a[1] + (c[1] - a[1]) * t, y0 + (y1 - y0) * t, a[0] + (c[0] - a[0]) * t)) for a, c in zip(base, topo)]
    ts = (0, 0.16, 0.24, 0.94, 1.0)
    for i, (t0, t1) in enumerate(zip(ts, ts[1:])):
        p, q = alt(t0), alt(t1)
        for j in range(4):
            m = (j + 1) % 4
            quad = (p[j], p[m], q[m], q[j])
            vira(b.k, quad, 'AirlinerOrange' if i in (1, 3) else cor, (1 if j < 2 else -1, 0, 0))
    vira(b.k, alt(1), 'AirlinerOrange', (0, 1, 0))
    b.casco([v for t in (0, 1) for v in alt(t)])


def emblema(b, x, y, z, yaw, r=0.8):
    with b.frame(x, y, z, yaw):
        b.d.tube((0, 0, -0.17), (0, 0, -0.004), r, None, 20, 'Airliner')
        b.d.pol([(math.sin(math.tau * i / 20) * r, math.cos(math.tau * i / 20) * r, 0) for i in range(20)], 'Airliner')
        b.d.pol([(math.sin(math.tau * i / 20) * r * 0.88, math.cos(math.tau * i / 20) * r * 0.88, 0.006) for i in range(20)], 'AirlinerOrange')
        q = lambda *p, cor='Airliner': vira(b.d, [(u * r, v * r, 0.013) for u, v in p], cor, (0, 0, 1))
        q((-0.1, -0.7), (0.1, -0.7), (0.12, 0.1), (0.04, 0.12))
        for a in (-100, -55, -5, 50, 100):
            s, c = math.sin(math.radians(a)), math.cos(math.radians(a))
            q((0.08, 0.1), (0.08 + s * 0.34 - c * 0.1, 0.12 + c * 0.34 + s * 0.1), (0.08 + s * 0.66, 0.02 + c * 0.6), (0.08 + s * 0.34 + c * 0.1, 0.06 + c * 0.3 - s * 0.1))


def nacele(b, x, y, z, comp, r, aberta=False, cor='Airliner', pas=4, giro=0.3, solto=False):
    k = b.k
    with b.frame(x, y, z):
        n = 16
        anel = lambda zz, rr, dy=0.0: [(math.cos(math.tau * i / n) * rr, dy + math.sin(math.tau * i / n) * rr, zz) for i in range(n)]
        corte = ((-comp, 0.18, 0.1), (-comp * 0.6, r * 0.78, 0.03), (-comp * 0.2, r, 0.0), (comp * 0.12, r, 0.0), (comp * 0.3, r * 0.82, 0.0))
        for i, (p, q) in enumerate(zip(corte, corte[1:])):
            if aberta and i >= 2: continue
            k.rings([anel(*p), anel(*q)], ('SteelGrayLight', cor, 'AirlinerOrange' if i == 2 else cor, 'SteelGrayDark')[i], (i == 0, i == len(corte) - 2 or aberta and i == 1), True)
        if aberta:
            k.rings([anel(-comp * 0.2, r * 0.7), anel(comp * 0.1, r * 0.5), anel(comp * 0.3, r * 0.32)], 'SteelGrayDark', (True, True), True)
            for i in range(6):
                a = math.tau * i / 6
                b.d.tube((math.cos(a) * r * 0.7, math.sin(a) * r * 0.7, -comp * 0.15), (math.cos(a) * r * 0.4, math.sin(a) * r * 0.4, comp * 0.28), 0.05, None, 5, 'CopperWorn')
        if not solto: helice_em(b, 0, 0, comp * 0.3, 1.75 if r > 0.5 else 1.2, pas, giro)
        b.casco(anel(-comp * 0.7, r * 0.6) + anel(comp * 0.3, r))


def helice_em(b, x, y, z, r, pas=4, giro=0.3, cor='SteelGrayDark'):
    with b.frame(x, y, z):
        b.k.rings([[(math.cos(math.tau * i / 12) * e, math.sin(math.tau * i / 12) * e, h) for i in range(12)] for e, h in ((0.24, 0), (0.24, 0.16), (0.16, 0.42), (0.02, 0.56))], 'AirlinerOrange', (True, True), True)
        for q in range(pas):
            a = giro + math.tau * q / pas
            u, v, n = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0)), Vector((0, 0, 1))
            seg = lambda t, w, inc: [u * t + v * w * s * math.cos(inc) + n * (w * s * math.sin(inc) + e + 0.1) for s, e in ((-1, 0), (0, 0.035), (1, 0), (0, -0.02))]
            b.k.rings([seg(0.18, 0.07, 0.9), seg(r * 0.4, 0.16, 0.6), seg(r * 0.8, 0.15, 0.4), seg(r * 0.92, 0.12, 0.3)], cor, (True, True))
            b.k.rings([seg(r * 0.92, 0.121, 0.3), seg(r, 0.07, 0.3)], 'Hazard', (True, True))


def roda(b, x, z, r, w=0.3):
    b.k.rings([[(x + s, r + math.sin(math.tau * i / 16) * e, z + math.cos(math.tau * i / 16) * e) for i in range(16)] for s, e in ((-w / 2, r * 0.6), (-w / 2, r * 0.93), (-w * 0.25, r), (w * 0.25, r), (w / 2, r * 0.93), (w / 2, r * 0.6))], 'Rubber', (True, True), True)
    b.k.rings([[(x + s, r + math.sin(math.tau * i / 12) * r * 0.55, z + math.cos(math.tau * i / 12) * r * 0.55) for i in range(12)] for s in (-w * 0.56, w * 0.56)], 'SteelGrayLight', (True, True), True)
    b.solido(x - w / 2, 0, z - r * 0.7, x + w / 2, r * 2, z + r * 0.7)


def trem(b):
    for x in (-3.9, 3.9):
        for s in (-0.32, 0.32): roda(b, x + s, -1.4, 0.56, 0.34)
        b.k.tube((x, 0.56, -1.4), (x, 2.4, -1.3), 0.13, 0.17, 10, 'SteelGrayLight')
        b.k.tube((x - 0.45, 0.56, -1.4), (x + 0.45, 0.56, -1.4), 0.08, None, 8, 'SteelGrayDark')
        b.k.viga((x, 0.9, -1.4), (x, 2.42, -2.6), 0.09, 0.09, 'SteelGrayDark')
        for s in (-1, 1): b.k.tijolo(x + s * 0.72 - 0.03, 1.2, -2.3, x + s * 0.72 + 0.03, 2.36, -0.4, 'SteelGrayLight')
        b.solido(x - 0.2, 0, -1.6, x + 0.2, 2.1, -1.2)
    for s in (-0.22, 0.22): roda(b, s, 12.2, 0.42, 0.24)
    b.k.tube((0, 0.42, 12.2), (0, 1.35, 12.0), 0.1, 0.13, 10, 'SteelGrayLight')
    b.k.tube((-0.34, 0.42, 12.2), (0.34, 0.42, 12.2), 0.06, None, 8, 'SteelGrayDark')


def exterior(b):
    fuselagem(b)
    for lado in (-1, 1):
        f = asa(b, lado, (-3.6, 3.0), (-2.6, -0.4), 2.2, 15.2, 2.3, 3.25, 0.78)
        for t, aberta in ((0.27, lado > 0), (0.6, False)):
            x, z0, z1, y, _ = f(t)
            nacele(b, lado * x, y + 0.3, z1 + 0.6, 3.4, 0.62, aberta, giro=0.4 + t + lado, solto=aberta)
        asa(b, lado, (-20.6, -17.6), (-20.4, -18.8), 0.9, 6.0, 5.3, 5.75, 0.34)
    deriva(b, -22.3, -16.2, 6.1, 12.4)
    vira(b.k, [(0.0, 6.9, -11.4), (0.0, 7.6, -16.6), (0.0, 6.4, -16.6)], 'AirlinerTeal', (1, 0, 0))
    vira(b.k, [(0.0, 6.9, -11.4), (0.0, 7.6, -16.6), (0.0, 6.4, -16.6)], 'AirlinerTeal', (-1, 0, 0))
    for s in (-1, 1): emblema(b, s * 0.17, 9.9, -19.9, 90 * s, 0.95)
    trem(b)
    for s in (-1, 1):
        for i, letra in enumerate(('COQUEIRO AÉREA',)):
            y = 6.12
            x = largura(y, foraA, foraB)
            escrita(b, letra, s * (x + 0.03), y, -0.6, 90 * s, 0.62, 'ClothNavy', 'k', pitch=-46)
        escrita(b, 'PP-CQR', s * (largura(3.9, foraA, foraB) + 0.03), 3.9, -11.4, 90 * s, 0.5, 'ClothNavy', 'k')
        for y0, y1, z0, z1 in ((4.1, 6.1, -11.0, -9.6),) + (((4.1, 6.4, 6.6, 8.2),) if s > 0 else ()):
            for ya, yb, za, zb in ((y0, y1, z0, z0), (y0, y1, z1, z1)):
                for u, v in zip([q for q in niveis if ya <= q <= yb], [q for q in niveis if ya <= q <= yb][1:]): b.d.tube(ponto(za, s, u) * 1.0, ponto(za, s, v), 0.022, None, 4, 'SteelGrayDark', (False, False))
            for y in (y0, y1): b.d.tube(ponto(z0, s, y), ponto(z1, s, y), 0.022, None, 4, 'SteelGrayDark', (False, False))
    folha_aberta(b)
    for x, y, z, cor in ((15.3, 3.25, -1.5, 'LightBladeGreen'), (-15.3, 3.25, -1.5, 'LightBladeRed'), (0, 12.5, -21.2, 'Red')): b.g.blob((x, y, z), 0.12, cor, 1, 0, 1, True)


def folha_aberta(b):
    s, z0, z1, y0, y1 = portas['frente']
    ys = [y for y in niveis if y0 - 1e-3 <= y <= y1 + 1e-3]
    for u, v in zip(ys, ys[1:]):
        p = [ponto(z, s, y) + Vector((s * 0.12, 0, 1.75)) for z, y in ((z0, u), (z0, v), (z1, v), (z1, u))]
        q = [w - Vector((s * 0.1, 0, 0)) for w in p]
        vira(b.k, p, cor_de(u), (s, 0.2, 0))
        vira(b.k, q, 'SteelGrayLight', (-s, 0, 0))
        for a, c in ((0, 1), (2, 3)): vira(b.k, (p[a], p[c], q[c], q[a]), 'SteelGrayLight', (0, 0, -1 if a == 0 else 1))
    s, z0, z1, y0, y1 = portas['carga']
    topo = ponto(z0, s, y1)
    b.k.quad(*[(topo.x + a, topo.y + c, z) for a, c, z in ((0, 0, z0 + 0.04), (0, 0, z1 - 0.04), (1.5, 1.05, z1 - 0.04), (1.5, 1.05, z0 + 0.04))], 'Airliner')
    b.k.quad(*[(topo.x + a, topo.y + c - 0.08, z) for a, c, z in ((1.5, 1.05, z0 + 0.04), (1.5, 1.05, z1 - 0.04), (0, 0, z1 - 0.04), (0, 0, z0 + 0.04))], 'SteelGrayLight')
    for z, zc in ((z0 + 0.07, z0), (z1 - 0.07, z1)): b.d.tube(ponto(zc, s, y1 - 0.8), (topo.x + 1.2, topo.y + 0.8, z), 0.035, None, 5, 'SteelGrayDark')


def acabamento(b):
    antepara(b, 9.5, 1.3, 2.2, 'PlasterCream')
    antepara(b, 6.0, 2.0, 2.2, 'AirlinerTeal')
    antepara(b, -5.95, 1.5, 2.2, 'AirlinerTeal')
    for s in (-1, 1):
        for z0, z1 in ((-5.8, 5.85),):
            n = 9
            for i in range(n):
                a, c = z0 + (z1 - z0) * i / n + 0.02, z0 + (z1 - z0) * (i + 1) / n - 0.02
                pts = [(2.22, 5.72), (1.62, 5.78), (1.5, 5.98), (1.56, 6.2)]
                for (x0, y0), (x1, y1) in zip(pts, pts[1:]): vira(b.d, ((s * x0, y0, a), (s * x1, y1, a), (s * x1, y1, c), (s * x0, y0, c)), 'PlasterWhite', (-s, -0.6, 0))
                b.d.tijolo(min(s * 1.5, s * 1.475), 5.9, (a + c) / 2 - 0.12, max(s * 1.5, s * 1.475), 5.94, (a + c) / 2 + 0.12, 'SteelGrayDark')
        b.d.tijolo(min(s * 0.52, s * 0.6), 6.62, -12.8, max(s * 0.52, s * 0.6), 6.66, 9.46, 'SteelGrayLight')
    for z in np.arange(-12, 9, 2.0): b.g.tijolo(-0.54, 6.62, z - 0.7, 0.54, 6.65, z + 0.7, 'TorchGlow', sem='c')
    for z in np.arange(-12.8, 9, 1.2):
        for s in (-1, 1):
            ys = [1.55, 2.1, 2.9, 3.6]
            for u, v in zip(ys, ys[1:]):
                if s > 0 and -8.2 < z < -5.1: continue
                b.d.tube((s * (largura(u, dentroA, dentroB) - 0.02), u, z), (s * (largura(v, dentroA, dentroB) - 0.02), v, z), 0.05, None, 4, 'SteelGrayDark', (False, False))


def aviao(o, x, z, yaw):
    c = o.corpo('aviao', x, z, yaw, 0.05, fora='chapa', te=0.2, alto=True, moderno=True)
    porao = c.sala('aviao_porao', -1.45, 1.45, -13.3, 9.0, pisoPorao, 2.47, ceu=True, sob=True, laje=0.15, piso='aero_grade', parede='chapa', teto='SteelGrayDark')
    cab = c.sala('aviao_cabine', -2.6, 2.6, -13.3, 9.45, pisoCabine, 2.6, ceu=True, laje=0.25, piso='aero_carpete', parede='chapa', teto='SteelGrayDark')
    com = c.sala('aviao_comando', -2.3, 2.3, 9.45, 13.2, pisoCabine, 2.6, ceu=True, laje=0.25, piso='aero_grade', parede='chapa', teto='SteelGrayDark')
    c.escada('aviao_porao', 'aviao_cabine', -0.73, -12.15, 'n', 1.4, material='ferro', guarda='ferro')
    e = o.corpo('escada_aviao', x, z, yaw, 0.05, fora='chapa', te=0.2, alto=True, moderno=True)
    e.sala('patamar_aviao', -5.2, -3.0, 6.3, 8.5, pisoCabine, ceu=True, laje=0.25, piso='aero_grade')
    e.escada('fora', 'patamar_aviao', -11.5, 7.4, 'l', 1.9, material='ferro', guarda='amarelo', solta=True)
    for px in (-5.0, -3.4):
        for pz in (6.4, 8.2): e.solido(px, px + 0.18, pz, pz + 0.18, 0.05, pisoCabine - 0.25, 'MechaYellow')
    e.guardas.append(('amarelo', [[Vector((u, pisoCabine, v)) for u, v in q] for q in (((-5.1, 6.35), (-3.1, 6.35)), ((-5.1, 8.45), (-3.1, 8.45)))]))
    e.solido(-9.0, -5.3, 6.55, 8.25, 0.3, 1.2, 'MechaYellow')
    e.solido(-8.9, -5.4, 6.6, 8.2, -0.02, 0.3, 'Rubber')
    q = o.corpo('rampa_carga', x, z, yaw, 0.05, fora='chapa', te=0.2, alto=True, moderno=True)
    q.sala('patamar_carga', 2.0, 3.9, -7.9, -5.4, pisoCarga, ceu=True, laje=0.2, piso='aero_grade')
    q.escada('fora', 'patamar_carga', 6.0, -6.65, 'o', 2.2, material='ferro', guarda='amarelo', solta=True)
    for pz in (-7.8, -5.7): q.solido(3.6, 3.8, pz, pz + 0.18, 0.05, pisoCarga - 0.2, 'MechaYellow')
    mobilia(o, porao, cab, com)

    def faz():
        for nome, desenho in (('aviao_casco', exterior), ('aviao_aviao_cabine', acabamento)):
            b = bloco(nome)
            with b.frame(x, 0.05, z, yaw): desenho(b)
        for nome, zz, comp, y, h, w in (('cabine', -1.9, 22.6, pisoCabine, 2.7, 5.2), ('porao', -2.2, 22.0, pisoPorao, 2.3, 4.4), ('comando', 11.3, 3.7, pisoCabine, 2.6, 4.4)):
            p = at(x, 0, z, yaw) @ Vector((0, y, zz))
            area('aviao_aviao_' + nome, p.x, p.y, p.z, w, h, comp, yaw)
        for u, v, zz in ((0, 3.3, 4.5), (0, 3.3, -3.0)): luz(bloco('aviao_aviao_porao'), *(at(x, 0, z, yaw) @ Vector((u, v, zz))), 'TorchGlow', 7, 1.0)
    o.depois.append(faz)
    return c


def mobilia(o, porao, cab, com):
    fila = 0
    for z in np.arange(-4.92, 5.6, 0.98):
        for s in (-1, 1):
            if (fila * 7 + (s > 0) * 3) % 11 == 4: continue
            cab.poe('aero_poltronas', s * 1.72, float(z), 0, semente=(fila * 3 + (s > 0)) % 4)
        fila += 1
    cab.poe('aero_carrinho_servico', 0.2, 2.6, 8, semente=1)
    cab.poe('aero_malas', 1.72, 2.92, 0, semente=2)
    cab.poe('aero_galley', 1.3, -12.9, 0)
    cab.poe('aero_carrinho_servico', 2.05, -11.4, 90)
    cab.poe('aero_galley', 1.45, 8.95, 180, semente=1)
    com.poe('aero_painel_cabine', 0, 12.65, 0)
    for s in (-1, 1): com.poe('aero_poltrona_piloto', s * 0.95, 11.35, 0)
    o.caixa(com, 'militar', -1.55, 10.05, 0)
    com.saque(1.3, 10.1, 'Military')
    for z, tag in ((1.0, 'General'), (-2.2, 'Clothing'), (-8.4, 'Kitchen')): cab.saque(0.3 if z > -5 else 1.2, z, tag)
    porao.poe('aero_malas', -0.7, 7.6, 90, semente=1)
    porao.poe('aero_malas', 0.8, 5.4, 95, semente=3)
    porao.poe('aero_malas', -0.85, 3.0, 88, semente=0)
    porao.poe('caixas_militares', 0.75, 0.6, 90)
    porao.poe('aero_malas', -0.85, -2.2, 92, semente=2)
    o.caixa(porao, 'nobre', 0.4, 8.3, 180)
    o.caixa(porao, 'roupas', 0.95, -3.6, -90)
    porao.saque(0.2, 2.0, 'Military')
    porao.saque(-0.3, -4.8, 'General')
    cab.posto(1.3, -8.4, 0, 'convidado', 8)
    cab.posto(0.0, 0.0, 0, 'convidado', 8)
    porao.posto(0.1, -4.0, 0, 'bicho', 8)
    for z in (-10.4, -4.2, 0.6, 4.4, 7.6): cab.luz(0, 2.3, z, 'TorchGlow', 6.0, 1.0)
    com.luz(0, 2.0, 11.0, 'TorchGlow', 4.5, 0.8)


def pequeno(b, x, y, z, yaw, desmontado=False, cor='AirlinerOrange', nome='PP-SOL'):
    with b.frame(x, y, z, yaw):
        k = b.k
        n = 14
        anel = lambda zz, rx, ry, cy: [(math.cos(math.tau * i / n) * rx, cy + math.sin(math.tau * i / n) * ry, zz) for i in range(n)]
        secoes = [(5.6, 0.12, 0.12, 1.55), (5.2, 0.42, 0.42, 1.6), (4.2, 0.72, 0.74, 1.72), (2.9, 0.9, 1.02, 1.95), (0, 0.95, 1.08, 2.0), (-2.4, 0.86, 0.96, 2.05), (-4.6, 0.5, 0.58, 2.3), (-6.2, 0.16, 0.22, 2.55)]
        for i, (p, q) in enumerate(zip(secoes, secoes[1:])):
            a, c = anel(*p), anel(*q)
            for j in range(n):
                m = (j + 1) % n
                f = (Vector(a[j]), Vector(a[m]), Vector(c[m]), Vector(c[j]))
                meio = sum(f, Vector()) / 4
                alto = (meio.y - (p[3] + q[3]) / 2) / max(p[2], q[2])
                faixa = cor if -0.35 < alto < 0.1 else 'Airliner' if alto > -0.4 else 'SteelGrayLight'
                if desmontado and i in (3,) and alto > -0.2 and j % 2 == 0:
                    b.d.tube(f[0], f[3], 0.03, None, 4, 'SteelGrayDark', (False, False))
                    continue
                if desmontado: vira(k, [w - (w - Vector((0, p[3], w.z))).normalized() * 0.03 for w in f], 'SteelGrayLight', Vector((0, (p[3] + q[3]) / 2, meio.z)) - meio)
                vira(k, f, 'CharLens' if i == 2 and 0.3 < alto < 0.9 else faixa, meio - Vector((0, (p[3] + q[3]) / 2, meio.z)))
        for q in (secoes[0], secoes[-1]): vira(k, anel(*q), 'SteelGrayDark', (0, 0, 1 if q[0] > 0 else -1))
        if desmontado:
            for zz in (-2.0, -1.2, -0.4): b.d.path([(math.cos(math.tau * i / 12) * 0.86, 2.02 + math.sin(math.tau * i / 12) * 0.98, zz) for i in range(13)], 0.035, 4, 'SteelGrayDark', (False, False), False)
        else:
            for s in (-1, 1):
                for i in range(4):
                    zz = 2.0 - i * 0.95
                    b.d.tijolo(min(s * 0.9, s * 0.965), 2.12, zz - 0.2, max(s * 0.9, s * 0.965), 2.5, zz + 0.2, 'CharLens')
        b.casco(anel(5.2, 0.42, 0.42, 1.6) + anel(2.9, 0.9, 1.0, 1.95) + anel(0, 0.93, 1.05, 2.0))
        b.casco(anel(0, 0.93, 1.05, 2.0) + anel(-2.4, 0.85, 0.95, 2.05) + anel(-6.2, 0.16, 0.22, 2.55))
        for s in (-1, 1):
            if desmontado and s > 0: continue
            asa(b, s, (-1.1, 1.3), (-0.7, 0.5), 0.6, 7.4, 1.35, 1.75, 0.38, 'Airliner', cor)
            nacele(b, s * 2.5, 1.55, 1.75, 2.0, 0.44, desmontado, 'Airliner', 3, 0.5 + s, desmontado)
        for s in (-1, 1): asa(b, s, (-6.2, -5.0), (-6.0, -5.4), 0.1, 2.5, 2.7, 2.8, 0.16, 'Airliner', cor, False)
        deriva(b, -6.5, -4.5, 2.6, 4.9, 0, 0.9, cor, 0.09)
        for s in (-1, 1):
            roda(b, s * 2.5, 0.3, 0.38, 0.22) if not desmontado or s < 0 else None
            if not desmontado or s < 0: k.tube((s * 2.5, 0.38, 0.3), (s * 2.5, 1.4, 0.3), 0.07, None, 8, 'SteelGrayLight')
        roda(b, 0, 4.3, 0.3, 0.18)
        b.solido(-0.35, 1.45, -5.6, 0.35, 1.8, -4.2)
        k.tube((0, 0.3, 4.3), (0, 1.2, 4.2), 0.06, None, 8, 'SteelGrayLight')
        for s in (-1, 1): escrita(b, nome, s * 0.79, 2.3, -3.1, 99 * s, 0.26, 'ClothNavy', 'k')


def asa_solta(b, x, z, yaw):
    with b.frame(x, 0, z, yaw):
        for u in (-2.2, 2.2):
            for s in (-1, 1): b.k.viga((u, 0, s * 0.7), (u, 1.0, s * 0.12), 0.1, 0.1, 'PlankDark')
            b.k.tijolo(u - 0.08, 0.98, -0.9, u + 0.08, 1.1, 0.9, 'PlankDark')
        with b.frame(-3.6, 1.2, 0.0): asa(b, 1, (-1.2, 1.2), (-0.7, 0.5), 0, 7.0, 0, 0.0, 0.38, 'Airliner', 'AirlinerOrange')


def peca_aviao():
    from LUGAR_aero_kit import chaoPatio
    o = Obra('aeroporto_aviao', 'ILHA/')
    o.chao = lambda x, z: chaoPatio
    aviao(o, 0, 0, 0)
    o.vistas += [('lado', (-34, 2.2, 8), (0, 4.5, -3), 22), ('bico', (-14, 1.8, 28), (0, 4, 2), 22), ('cauda', (18, 2.4, -34), (0, 5, -4), 22), ('perto', (-13, 1.8, 14), (0, 4, 4), 20), ('corredor', (0, 5.8, 5.4), (0, 5.2, -8), 14), ('fundo', (1.0, 5.8, -12.0), (0, 5.2, 4), 14), ('comando', (0, 5.75, 9.9), (0, 5.4, 14), 14), ('porao', (0.3, 3.1, -3.2), (-0.2, 2.6, 8), 14), ('carga', (7.6, 1.8, -9), (1, 2.6, -6.2), 18)]
    o.termina()


if __name__ == '__main__' and ('aeroporto_aviao' in args() or not args()): peca_aviao()
