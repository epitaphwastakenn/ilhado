from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma import pele as corpoPele, seccoes, vela, rosto
from OFICINA_acervo_ferragem import panoPregas
from ABISMO_base import bloco

__all__ = ['corrimao_nobre', 'tapete_escada', 'cristal', 'capitone', 'maco_dinheiro', 'charuto']
vinhoVivo, vinhoFundo, ouro, ouroEscuro, noz, nozEscura = 'BossReserved04', 'RotFleshDark', 'Gold', 'AgedGold', 'WoodDark', 'RootDark'


def cristal(p, x, y, z, h=0.06, r=0.013, cor='Frost', n=6, em='k'): p.torno([(0.003, 0), (r * 0.6, -h * 0.14), (r, -h * 0.42), (r * 0.7, -h * 0.8), (0.001, -h)], cor, n, (x, y, z), em=em, liso=False)


def pes_torneados(p, pontos, h, r, cor=nozEscura, n=10):
    for x, z in pontos: tor(p, [(r * 0.5, 0), (r * 0.62, h * 0.1), (r * 0.55, h * 0.35), (r, h * 0.72), (r * 0.9, h * 0.9), (r * 1.1, h)], cor, n, (x, 0, z))


@cid('lustre_cristal', 1.5, 1.5, 1.75, 'lustre de cristal de dois andares, 18 velas, corrente e rosacea', onde='teto', luz=(0, -1.15, 0), fundo=True, brilho=('TorchGlow', 13.0, 3.0))
def lustreCristal(p, rng, i=0):
    tor(p, [(0.17, 0), (0.165, -0.02), (0.1, -0.035), (0.05, -0.06), (0.02, -0.075)][::-1], ouroEscuro, 20)
    for k in range(9): aro(p, (0, -0.095 - k * 0.042, 0), 0.02, 0.0055, ouroEscuro, 'z' if k % 2 else 'x', 8, 4, ex=0.7)
    tor(p, [(0.012, -1.62), (0.035, -1.6), (0.06, -1.55), (0.03, -1.5), (0.025, -1.42), (0.1, -1.36), (0.12, -1.3), (0.05, -1.24), (0.028, -1.18), (0.03, -1.02), (0.07, -0.98), (0.085, -0.92), (0.04, -0.86), (0.024, -0.78), (0.024, -0.62), (0.055, -0.58), (0.05, -0.53), (0.012, -0.46)], ouroEscuro, 16)
    cristal(p, 0, -1.6, 0, 0.13, 0.034, 'Frost', 8)
    for andar, n, R, y, sobe in ((0, 12, 0.62, -1.3, 0.13), (1, 6, 0.36, -0.94, 0.12)):
        for k in range(n):
            a = math.tau * (k + 0.5 * andar) / n
            c, s = math.cos(a), math.sin(a)
            q = lambda r, h: (c * r, y + h, s * r)
            tubo(p, spline([q(0.04, 0), q(R * 0.35, -0.11), q(R * 0.75, -0.12), q(R, 0.0), q(R, sobe * 0.45)], 3), [0.014, 0.013, 0.012, 0.012, 0.011, 0.011, 0.01, 0.01, 0.01, 0.01, 0.01, 0.01, 0.01], ouroEscuro, 6)
            cx_, cz = c * R, s * R
            tor(p, [(0.012, y + sobe * 0.4), (0.045, y + sobe * 0.55), (0.05, y + sobe * 0.68), (0.018, y + sobe * 0.62), (0.018, y + sobe * 0.9)], ouroEscuro, 10, (cx_, 0, cz))
            tor(p, [(0.0135, y + sobe * 0.8), (0.0135, y + sobe + 0.08), (0.004, y + sobe + 0.086)], 'CharLace', 8, (cx_, 0, cz))
            tor(p, [(0.004, y + sobe + 0.085), (0.0115, y + sobe + 0.105), (0.006, y + sobe + 0.13), (0.0005, y + sobe + 0.15)], 'TorchGlow', 6, (cx_, 0, cz), em='g')
            for t in range(3):
                w = a + (t - 1) * 0.09
                cristal(p, math.cos(w) * (R - 0.0), y + sobe * 0.52 - 0.012 * abs(t - 1), math.sin(w) * (R - 0.0), 0.075 if t == 1 else 0.055, 0.012)
            b = math.tau * (k + 1 + 0.5 * andar) / n
            tubo(p, [(math.cos(a + (b - a) * u) * R * 0.985, y + 0.03 - 0.07 * math.sin(math.pi * u), math.sin(a + (b - a) * u) * R * 0.985) for u in (0, 0.25, 0.5, 0.75, 1)], 0.003, ouroEscuro, 3)
            for t in range(1, 5):
                u = t / 5
                w, cai = a + (b - a) * u, 0.07 * math.sin(math.pi * u)
                cristal(p, math.cos(w) * R * 0.985, y + 0.03 - cai, math.sin(w) * R * 0.985, 0.034, 0.009, 'EyeWhite' if t % 2 else 'Frost', 5)
        aro(p, (0, y - 0.005, 0), R, 0.008, ouroEscuro, 'y', 36, 5)
        for k in range(n):
            a = math.tau * (k + 0.5) / n
            tubo(p, [(math.cos(a) * (0.03 + (R - 0.03) * u), y + 0.36 * (1 - u) ** 1.8 - 0.01, math.sin(a) * (0.03 + (R - 0.03) * u)) for u in (0, 0.2, 0.4, 0.6, 0.8, 1)], 0.003, ouroEscuro, 3)
            for t in range(6):
                u = (t + 0.5) / 6
                r = 0.05 + (R - 0.05) * u
                cristal(p, math.cos(a) * r, y + 0.36 * (1 - u) ** 1.8 - 0.01, math.sin(a) * r, 0.03, 0.008, 'Frost', 4)


@cid('coluna_marmore', 0.72, 0.72, 3.3, 'coluna de marmore canelada com base e capitel dourado; altura 3,3 (op alto=)', fundo=True)
def colunaMarmore(p, rng, i=0, alto=3.3):
    cx(p, -0.34, 0, -0.34, 0.34, 0.16, 0.34, 'CharStrap', 0.012)
    tor(p, [(0.32, 0.16), (0.335, 0.2), (0.32, 0.25), (0.28, 0.265), (0.27, 0.3), (0.3, 0.33), (0.285, 0.375), (0.25, 0.39)], 'CharLace', 28)
    tor(p, [(0.276, 0.262), (0.29, 0.282), (0.272, 0.302)], ouroEscuro, 28, tampas=(False, False))
    n, topo = 48, alto - 0.48
    raio = lambda t: 0.25 - 0.035 * t ** 1.6
    linhas = [[(math.cos(math.tau * k / n) * raio(t) * (0.93 if k % 3 == 1 and 0.02 < t < 0.98 else 1), 0.385 + (topo - 0.385) * t, math.sin(math.tau * k / n) * raio(t) * (0.93 if k % 3 == 1 and 0.02 < t < 0.98 else 1)) for k in range(n)] for t in (0, 0.03, 0.35, 0.7, 0.97, 1)]
    p.aneis(linhas, 'CharLace', liso=False)
    tor(p, [(0.215, topo - 0.01), (0.24, topo + 0.01), (0.24, topo + 0.03), (0.215, topo + 0.05)], ouroEscuro, 28)
    tor(p, [(0.2, topo + 0.04), (0.21, topo + 0.14), (0.25, topo + 0.27), (0.3, topo + 0.34)], 'CharLace', 24)
    for andar, m, h, base in ((0, 12, 0.17, 0.045), (1, 12, 0.27, 0.05)):
        for k in range(m):
            a = math.tau * (k + 0.5 * andar) / m
            c, s = math.cos(a), math.sin(a)
            folha = []
            for t in range(5):
                u = t / 4
                r = 0.222 + 0.02 * andar + 0.05 * u + (0.05 * (u - 0.6) / 0.4 if u > 0.6 else 0)
                y = topo + base + h * u - (0.05 * ((u - 0.6) / 0.4) ** 2 if u > 0.6 else 0)
                w = 0.055 * math.sin(math.pi * (0.25 + u * 0.62))
                folha.append([(c * (r + e * 0.012) - s * w * v, y, s * (r + e * 0.012) + c * w * v) for v, e in ((-1, 0), (0, 1), (1, 0))])
            pele(p, folha, ouroEscuro, 0.007)
    for s, t in ((1, 1), (1, -1), (-1, 1), (-1, -1)):
        tor(p, [(0.05, -0.028), (0.056, -0.02), (0.056, 0.02), (0.05, 0.028)], ouroEscuro, 14, (s * 0.235, topo + 0.34, t * 0.235), 'x' if s * t > 0 else 'z')
    cx(p, -0.33, topo + 0.385, -0.33, 0.33, topo + 0.435, 0.33, 'CharLace', 0.012)
    cx(p, -0.35, topo + 0.435, -0.35, 0.35, alto, 0.35, 'CharLace', 0.008)


def balaustreNobre(p, x, y, z, h, cor=noz):
    tor(p, [(0.026, 0), (0.026, 0.05), (0.015, 0.075), (0.024, 0.11), (0.036, 0.2), (0.03, 0.3), (0.015, 0.4), (0.02, 0.42), (0.014, 0.44), (0.017, h * 0.62), (0.023, h * 0.8), (0.015, h * 0.88), (0.024, h * 0.93), (0.024, h)], cor, 10, (x, y, z))
    tor(p, [(0.0155, 0.402), (0.026, 0.42), (0.0155, 0.438)], ouroEscuro, 10, (x, y, z), tampas=(False, False))


@fino('mastro_nobre', 0.3, 0.3, 1.42, 'pilar de comeco de corrimao, nogueira com pinha dourada')
def mastroNobre(p, rng, i=0): pilarNobre(p, 0, 0, 0)


def pilarNobre(p, x, y, z, alto=1.1):
    with p.frame(x, y, z):
        cx(p, -0.09, 0, -0.09, 0.09, 0.2, 0.09, nozEscura, 0.012)
        cx(p, -0.072, 0.2, -0.072, 0.072, alto - 0.12, 0.072, noz, 0.01)
        for g in range(4):
            with p.frame(0, 0, 0, g * 90): almofadaPorta(p, -0.045, 0.28, 0.045, alto - 0.2, 0.071, 0.012, nozEscura, 0.01)
        cx(p, -0.088, alto - 0.12, -0.088, 0.088, alto - 0.06, 0.088, nozEscura, 0.01)
        cx(p, -0.1, alto - 0.06, -0.1, 0.1, alto, 0.1, noz, 0.014)
        tor(p, [(0.05, alto), (0.055, alto + 0.02), (0.03, alto + 0.045), (0.06, alto + 0.09), (0.075, alto + 0.14), (0.06, alto + 0.2), (0.03, alto + 0.25), (0.012, alto + 0.29), (0.001, alto + 0.3)], ouroEscuro, 14)


def corrimao_nobre(b, pts, alto=1.0, vao=0.2, pilares=True):
    from OFICINA_acervo_forma import dentro
    pts = [Vector(q) for q in pts]
    with dentro(b) as p:
        for a, c in zip(pts, pts[1:]):
            L = (c - a).length
            n = max(1, round(L / vao))
            for k in range(1, n):
                q = a.lerp(c, k / n)
                balaustreNobre(p, q.x, q.y + 0.03, q.z, alto - 0.08)
            lado = (c - a).cross(Vector((0, 1, 0))).normalized()
            varreFina(p, [a + Vector((0, 0.03, 0)), c + Vector((0, 0.03, 0))], 0.09, 0.05, nozEscura, lado)
            varreFina(p, [a + Vector((0, alto - 0.025, 0)), c + Vector((0, alto - 0.025, 0))], 0.1, 0.06, noz, lado, r=0.026, n=3, liso=True)
            varreFina(p, [a + Vector((0, alto - 0.07, 0)), c + Vector((0, alto - 0.07, 0))], 0.05, 0.02, ouroEscuro, lado)
        if pilares:
            for q in pts: pilarNobre(p, q.x, q.y, q.z, alto + 0.08)
    if hasattr(b, 'casco'):
        for a, c in zip(pts, pts[1:]):
            d = (c - a).cross(Vector((0, 1, 0))).normalized() * 0.06
            b.casco([q + d * s + Vector((0, h, 0)) for q in (a, c) for s in (-1, 1) for h in (0, alto)])


def tapete_escada(c, w=1.1, cor=vinhoVivo, barra=ouroEscuro, quais=None):
    def faz():
        from ABISMO_base import bloco
        b = bloco('tapete_' + c.nome)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for e in c.escadas:
                if e['forma'] == 'curva' or quais and (e['de'].nome if e['de'] else 'fora') not in quais: continue
                for s0, s1, g, t0, t1, yb, r in e['lances']:
                    comeco, n, m = (min(s0, s1) if g > 0 else max(s0, s1)), max(1, round(abs(s1 - s0) / e['p'])), (t0 + t1) / 2
                    larg = min(w, t1 - t0 - 0.3)
                    for f0, f1, tom_ in ((-larg / 2, -larg / 2 + 0.05, barra), (-larg / 2 + 0.05, larg / 2 - 0.05, cor), (larg / 2 - 0.05, larg / 2, barra)):
                        for k in range(n):
                            sa, y0, y1 = comeco + g * (k * e['p'] - 0.05), yb + k * r, yb + (k + 1) * r
                            sb = comeco + g * ((k + 1) * e['p'] - 0.05)
                            ponto = lambda s, t, y: (lambda q: (q[0], y, q[1]))(e['ponto'](s, t))
                            pinta(b.d, [ponto(sa, m + f0, y0 + 0.014), ponto(sa, m + f1, y0 + 0.014), ponto(sa, m + f1, y1 + 0.014), ponto(sa, m + f0, y1 + 0.014)], tom_, ponto(sa - g, m, y1))
                            pinta(b.d, [ponto(sa, m + f0, y1 + 0.014), ponto(sa, m + f1, y1 + 0.014), ponto(sb, m + f1, y1 + 0.014), ponto(sb, m + f0, y1 + 0.014)], tom_, ponto(sa, m, y1 + 9))
                    for k in range(n):
                        q0, q1 = e['ponto'](comeco + g * (k * e['p'] - 0.055), m - larg / 2 - 0.05), e['ponto'](comeco + g * (k * e['p'] - 0.055), m + larg / 2 + 0.05)
                        b.d.tube((q0[0], yb + k * r + 0.03, q0[1]), (q1[0], yb + k * r + 0.03, q1[1]), 0.011, None, 6, ouroEscuro)
    c.obra.depois.append(faz)


def pinta(k, pts, cor, fora):
    a, c, d = (Vector(q) for q in pts[:3])
    n = (c - a).cross(d - a)
    k.quad(*(pts if n.dot(Vector(fora) - a) > 0 else pts[::-1]), cor)


@cid('busto_marmore', 0.62, 0.5, 1.95, 'busto de um senhor muito serio (de monoculo) em pedestal de marmore negro', fundo=True)
def bustoMarmore(p, rng, i=0):
    cx(p, -0.24, 0, -0.24, 0.24, 0.1, 0.24, 'CharStrap', 0.014)
    cx(p, -0.18, 0.1, -0.18, 0.18, 1.04, 0.18, 'CharStrap', 0.02)
    cx(p, -0.2, 0.12, -0.2, 0.2, 0.16, 0.2, ouroEscuro, 0.008)
    cx(p, -0.23, 1.04, -0.23, 0.23, 1.12, 0.23, 'CharStrap', 0.014)
    cx(p, -0.2, 1.0, -0.2, 0.2, 1.035, 0.2, ouroEscuro, 0.008)
    laminaFina(p, [(-0.11, 0.62), (0.11, 0.62), (0.11, 0.74), (-0.11, 0.74)], 0.01, ouroEscuro, lambda u, v, t: (u, v, 0.18 + t), 0.003)
    letreiro(p, 'O FUNDADOR', (0, 0.68, 0.1925), 0.032, 'CharStrap', em='d', largura=0.18)
    M = 'CharLace'
    tor(p, [(0.12, 1.12), (0.125, 1.14), (0.07, 1.17), (0.06, 1.2)], M, 18)
    corpoPele(p, seccoes([((0, 1.18, 0), 0.09, 0.07), ((0, 1.25, 0), 0.17, 0.1), ((0, 1.33, 0), 0.25, 0.115), ((0, 1.41, 0), 0.24, 0.11), ((0, 1.47, 0), 0.13, 0.085), ((0, 1.51, 0.005), 0.072, 0.072), ((0, 1.57, 0.01), 0.066, 0.068)], 2), M, 20)
    for s in (-1, 1):
        lap = [[(s * (0.02 + 0.015 * t), 1.24 + 0.24 * t, 0.115 - 0.02 * t), (s * (0.07 + 0.05 * math.sin(t * 2.6)), 1.25 + 0.23 * t, 0.12 - 0.035 * t), (s * (0.1 + 0.03 * t), 1.28 + 0.2 * t, 0.1 - 0.05 * t)] for t in (0, 0.25, 0.5, 0.75, 1)]
        pele(p, lap if s > 0 else lap[::-1], M, 0.014)
    laminaFina(p, [(0, 1.44), (0.05, 1.465), (0.05, 1.415), (0, 1.43), (-0.05, 1.415), (-0.05, 1.465)], 0.024, M, lambda u, v, t: (u, v, 0.083 + t), 0.006)
    cab = [((0, 1.55, 0.035), 0.058, 0.06, 0.06), ((0, 1.585, 0.03), 0.082, 0.085, 0.08), ((0, 1.65, 0.01), 0.098, 0.1, 0.1), ((0, 1.72, 0.0), 0.102, 0.105, 0.108), ((0, 1.79, -0.008), 0.092, 0.09, 0.1), ((0, 1.835, -0.012), 0.06, 0.055, 0.068), ((0, 1.85, -0.012), 0.012, 0.012, 0.012)]
    linhas = [[(math.cos(a) * w, y, zc + math.sin(a) * (f if math.sin(a) > 0 else t)) for a in (math.tau * k / 22 for k in range(22))] for (x, y, zc), w, f, t in seccoes([(c, w, f, t) for c, w, f, t in cab], 2)]
    p.aneis(linhas, M, liso=True)
    corpoPele(p, seccoes([((0, 1.735, 0.1), 0.012, 0.01), ((0, 1.7, 0.125), 0.017, 0.016), ((0, 1.672, 0.138), 0.024, 0.018), ((0, 1.66, 0.112), 0.015, 0.01)], 2), M, 9)
    for s in (-1, 1):
        varreFina(p, spline([(s * 0.018, 1.742, 0.104), (s * 0.045, 1.757, 0.098), (s * 0.078, 1.742, 0.072)], 3), 0.02, 0.02, M, (0, 1, 0), escala=lambda t: 1 - 0.5 * t)
        bolha(p, (s * 0.042, 1.716, 0.086), (0.021, 0.014, 0.012), M, 9, 6)
        tubo(p, spline([(s * 0.006, 1.646, 0.114), (s * 0.04, 1.65, 0.112), (s * 0.075, 1.64, 0.09), (s * 0.092, 1.662, 0.07)], 3), [0.014, 0.016, 0.017, 0.016, 0.014, 0.012, 0.009, 0.007, 0.004, 0.003], M, 7)
        bolha(p, (s * 0.102, 1.69, -0.005), (0.014, 0.034, 0.022), M, 9, 6)
    varreFina(p, [(-0.03, 1.617, 0.108), (0, 1.614, 0.114), (0.03, 1.617, 0.108)], 0.014, 0.012, M, (0, 1, 0))
    aro(p, (0.043, 1.715, 0.103), 0.026, 0.0035, ouroEscuro, 'z', 16, 5)
    tubo(p, spline([(0.066, 1.7, 0.1), (0.098, 1.6, 0.09), (0.1, 1.5, 0.095), (0.12, 1.42, 0.1)], 4), 0.0022, ouroEscuro, 4)


molduraRica = ((0, 0), (0, 0.03), (0.012, 0.046), (0.03, 0.05), (0.045, 0.036), (0.06, 0.03), (0.075, 0.036), (0.085, 0.024), (0.085, 0.012))


def quadroRico(p, w, h, i, rng):
    x, y, m = w / 2, h, 0.085
    frisa(p, -x, 0, x, y, molduraRica, lambda a, k: (ouroEscuro, ouro, ouro, ouroEscuro, 'BrassDark', ouro, ouroEscuro, 'BrassDark')[a])
    p.k.face([(-x, 0, 0), (-x, y, 0), (x, y, 0), (x, 0, 0)], nozEscura)
    for a, b in ((-x, 0), (x, 0), (x, y), (-x, y)):
        sa, sb = 1 if a < 0 else -1, 1 if b == 0 else -1
        for dx, dy, r in ((0.03, 0.03, 0.03), (0.085, 0.022, 0.018), (0.022, 0.085, 0.018), (0.12, 0.02, 0.012), (0.02, 0.12, 0.012)): bolha(p, (a + sa * dx, b + sb * dy, 0.046), (r, r, r * 0.6), ouro, 9, 5)
    t = Pintura(p, -x + m, m, x - m, y - m, 0.014)
    if i == 0:
        t.faixas(0, 1, ('DeepBlack', 'BossReserved02', 'BossReserved02', 'BossReserved05', 'BossReserved01', 'BossReserved05', 'BossReserved02'))
        t.bola(0.72, 0.76, 0.07, 'CharFur')
        t.pol([(0, 0.4), (0.18, 0.62), (0.3, 0.5), (0.5, 0.72), (0.7, 0.5), (0.84, 0.6), (1, 0.44), (1, 0.3), (0, 0.3)], 'BossReserved00')
        t.pol([(0.5, 0.72), (0.58, 0.63), (0.53, 0.6), (0.5, 0.64), (0.44, 0.58), (0.42, 0.62)], 'EyeWhite')
        for x0, h_ in ((0.2, 0.22), (0.3, 0.3), (0.12, 0.17)):
            t.traco([(x0, 0.34), (x0, 0.34 + h_)], 0.008, 'CharStrap')
            t.pol([(x0 - 0.05, 0.34 + h_ + 0.05), (x0 + 0.05, 0.34 + h_ + 0.07), (x0 + 0.02, 0.34 + h_ - 0.02), (x0 - 0.02, 0.34 + h_ - 0.03)], 'Bone')
        t.pol([(0, 0), (1, 0), (1, 0.26), (0.6, 0.36), (0.3, 0.32), (0, 0.38)], 'EyeWhite')
        t.pol([(0.55, 0), (1, 0), (1, 0.16), (0.8, 0.2)], 'BossReserved00')
        for x0 in (0.78, 0.86, 0.93):
            for q in range(3): t.pol([(x0 - 0.045 + q * 0.01, 0.16 + q * 0.07), (x0 + 0.045 - q * 0.01, 0.16 + q * 0.07), (x0, 0.28 + q * 0.07)], 'PineDark')
    elif i == 1:
        t.faixas(0, 1, ('RotFleshDark', 'BossReserved04', 'RotFleshDark'))
        t.pol([(0.14, 0), (0.2, 0.26), (0.36, 0.4), (0.64, 0.4), (0.8, 0.26), (0.86, 0)], 'CharStrap')
        t.pol([(0.4, 0.42), (0.6, 0.42), (0.52, 0.12), (0.48, 0.12)], 'EyeWhite')
        t.pol([(0.44, 0.36), (0.5, 0.33), (0.56, 0.36), (0.56, 0.28), (0.5, 0.31), (0.44, 0.28)], 'HullRed')
        for s in (-1, 1): t.pol([(0.5 + s * 0.2, 0.86), (0.5 + s * 0.07, 0.76), (0.5 + s * 0.2, 0.64)], 'WolfGray')
        t.bola(0.5, 0.58, 0.2, 'WolfGray', 22)
        t.bola(0.5, 0.5, 0.1, 'EyeWhite', 16, 0.7)
        for s in (-1, 1):
            t.bola(0.5 + s * 0.085, 0.61, 0.045, 'BlossomYellow', 14)
            t.pol([(0.5 + s * 0.085, 0.645), (0.5 + s * 0.095, 0.61), (0.5 + s * 0.085, 0.575), (0.5 + s * 0.075, 0.61)], 'EyeBlack')
            t.pol([(0.5 + s * 0.02, 0.67), (0.5 + s * 0.15, 0.7), (0.5 + s * 0.15, 0.645)], 'WolfGray')
            for q in (-0.02, 0.01): t.traco([(0.5 + s * 0.06, 0.5), (0.5 + s * 0.27, 0.5 + q * 2)], 0.004, 'EyeWhite', fino=True)
        t.pol([(0.47, 0.54), (0.53, 0.54), (0.5, 0.505)], 'BlossomPinkDark')
        t.traco([(0.44, 0.46), (0.5, 0.485), (0.56, 0.46)], 0.008, 'EyeBlack')
        t.pol([(0.34, 0.75), (0.66, 0.75), (0.62, 0.95), (0.38, 0.95)], 'CharStrap')
        t.pol([(0.26, 0.73), (0.74, 0.73), (0.74, 0.765), (0.26, 0.765)], 'CharStrap')
        t.pol([(0.345, 0.77), (0.655, 0.77), (0.648, 0.805), (0.352, 0.805)], 'HullRed')
    elif i == 2:
        t.faixas(0, 1, ('BarkDark', 'BarkDark', 'RootDark', 'BarkDark'))
        t.ret(0, 0, 1, 0.3, 'BossReserved04')
        t.pol([(0.12, 0.3), (0.88, 0.3), (0.8, 0.18), (0.2, 0.18)], ouroEscuro)
        for u, v, r, c in ((0.3, 0.36, 0.09, 'BlossomYellow'), (0.44, 0.34, 0.085, 'BlossomYellowDark'), (0.37, 0.47, 0.085, 'BlossomYellow'), (0.68, 0.34, 0.07, 'HullRed'), (0.6, 0.42, 0.065, 'HullRed')):
            t.bola(u, v, r, c, 16, 0.85, 0.4)
            t.bola(u - r * 0.25, v + r * 0.35, r * 0.22, 'EyeWhite', 8)
        t.pol([(0.78, 0.26), (0.9, 0.26), (0.9, 0.56), (0.865, 0.66), (0.865, 0.8), (0.815, 0.8), (0.815, 0.66), (0.78, 0.56)], 'PineDark')
        t.ret(0.785, 0.34, 0.895, 0.48, 'CharFur')
        t.pol([(0.4, 0.55), (0.52, 0.62), (0.5, 0.53)], 'LeafDark')
    else:
        t.faixas(0, 1, ('PineDark', 'TrinitDark', 'PineDark'))
        t.pol([(0.12, 0), (0.24, 0.3), (0.42, 0.4), (0.6, 0.4), (0.78, 0.28), (0.9, 0)], 'BossReserved04')
        t.pol([(0.42, 0.52), (0.6, 0.52), (0.62, 0.4), (0.51, 0.27), (0.4, 0.4)], 'Skin')
        t.bola(0.51, 0.66, 0.2, 'RootDark', 22, 1.1)
        t.bola(0.51, 0.62, 0.135, 'Skin', 20, 1.25, 1.57)
        t.pol([(0.36, 0.7), (0.4, 0.84), (0.62, 0.84), (0.66, 0.7), (0.55, 0.78)], 'RootDark')
        for s in (-1, 1):
            t.bola(0.51 + s * 0.055, 0.64, 0.02, 'EyeBlack', 10, 0.6)
            t.traco([(0.51 + s * 0.025, 0.675), (0.51 + s * 0.06, 0.69), (0.51 + s * 0.09, 0.675)], 0.009, 'RootDark')
        t.traco([(0.515, 0.63), (0.525, 0.585), (0.505, 0.58)], 0.006, 'SkinDark')
        t.pol([(0.465, 0.54), (0.495, 0.555), (0.51, 0.548), (0.525, 0.555), (0.555, 0.54), (0.51, 0.52)], 'HullRed')
        for q in range(9):
            a = math.pi * (1.12 + 0.76 * q / 8)
            t.bola(0.51 + math.cos(a) * 0.12, 0.475 + math.sin(a) * 0.12, 0.013, 'EyeWhite', 8)


@fino('quadro_dourado', 0.95, 0.09, 1.2, 'quadro com moldura dourada: 0 velas ao luar, 1 o gato da casa de gravata, 2 limoes, 3 dama de perolas; y=1.2', onde='parede', variantes=4)
def quadroDourado(p, rng, i=0): quadroRico(p, 0.95, 1.2, i, rng)


@fino('quadro_grande', 2.0, 0.09, 1.3, 'quadro largo com moldura dourada (paisagem ao luar ou limoes); y=1.2', onde='parede', variantes=2)
def quadroGrande(p, rng, i=0): quadroRico(p, 2.0, 1.3, (0, 2)[i], rng)


def capitone(p, monta, w, h, nu, nv, cor, fundo=0.035, botao=None, esp=0.05, borda=0.02):
    m = 4
    nx, ny = nu * m, nv * m
    linhas = []
    for a in range(nx + 1):
        u = a / nx
        linha = []
        for b in range(ny + 1):
            v = b / ny
            q, r = u * nu, v * nv
            d = min(math.hypot(q - x0, r - y0) for x0 in (math.floor(q), math.floor(q) + 1) for y0 in (math.floor(r), math.floor(r) + 1))
            d2 = math.hypot(q - math.floor(q) - 0.5, r - math.floor(r) - 0.5)
            perto = min(d, d2)
            alto = fundo * min(1.0, (perto / 0.42) ** 0.7)
            beira = min(1.0, min(u, 1 - u) * nx / 1.2, min(v, 1 - v) * ny / 1.2)
            linha.append(monta((u - 0.5) * w, v * h, alto * (0.35 + 0.65 * beira) - borda * (1 - beira)))
        linhas.append(linha)
    pele(p, linhas, cor, esp)
    for a in range(nu):
        for b in range(nv): bolha(p, monta(((a + 0.5) / nu - 0.5) * w, (b + 0.5) / nv * h, 0.004), 0.011, botao or cor, 6, 4, 'd')
    for a in range(1, nu):
        for b in range(1, nv): bolha(p, monta((a / nu - 0.5) * w, b / nv * h, 0.004), 0.011, botao or cor, 6, 4, 'd')


def rolo_braco(p, x, z0, z1, y0, y1, r, cor, s):
    perfil = [(-0.055, 0.0), (0.055, 0.0), (0.06, y1 - y0 - r * 1.3)] + [(math.cos(a) * r + 0.022, y1 - y0 - r + math.sin(a) * r) for a in (math.radians(g) for g in (-35, 0, 35, 70, 105, 140, 175, 210))] + [(-0.06, y1 - y0 - r * 1.7)]
    if s < 0: perfil = [(-u, v) for u, v in reversed(perfil)]
    linhas = [[(x + u * f + (0.0 if f == 1 else s * 0.01 * 0), y0 + (v if f == 1 else (v - (y1 - y0) * 0.5) * f + (y1 - y0) * 0.5), z) for u, v in perfil] for z, f in ((z0, 0.94), (z0 + 0.02, 1), (z1 - 0.02, 1), (z1, 0.94))]
    p.aneis(linhas, cor, liso=True)
    c = (x + s * 0.022, y0 + y1 - y0 - r, z1 - 0.004)
    tor(p, [(r * 0.86, 0), (r * 0.8, 0.014), (r * 0.3, 0.02), (0.002, 0.022)], cor, 16, c, 'z')
    tor(p, [(0.014, 0.018), (0.01, 0.028)], ouroEscuro, 8, c, 'z')
    for k in range(7): prego(p, x + (0.04 if k % 2 else -0.04) * 0, y0 + 0.05 + k * (y1 - y0 - r * 2.4) / 7, z1, 0.009, ouroEscuro, 'z', 0.007)


def estofado(p, w, cor, vies, nu, assentos, d=0.86, h=0.92, pe='classico'):
    pes_torneados(p, [(s * (w / 2 - 0.09), z) for s in (-1, 1) for z in (-d / 2 + 0.09, d / 2 - 0.1)] + ([(0, d / 2 - 0.1), (0, -d / 2 + 0.09)] if w > 1.6 else []), 0.13, 0.045)
    macio(p, -w / 2 + 0.05, 0.125, -d / 2 + 0.05, w / 2 - 0.05, 0.3, d / 2 - 0.04, cor, 0.03, 0.02)
    for k in range(round(w / 0.05)):
        x = -w / 2 + 0.09 + k * (w - 0.18) / (round(w / 0.05) - 1)
        prego(p, x, 0.15, d / 2 - 0.04, 0.009, ouroEscuro, 'z', 0.007)
    larg = w - 0.3
    for k in range(assentos):
        x0, x1 = -larg / 2 + larg * k / assentos + 0.004, -larg / 2 + larg * (k + 1) / assentos - 0.004
        almofadao(p, [((x0 + x1) / 2 + u, 0.06 + v) for u, v in cantosFina(x1 - x0, d - 0.16, 0.07, 3)], 0.29, 0.15, cor, vies)
    a = math.radians(10)
    monta = lambda u, v, t: (u, 0.4 + v * math.cos(a) + t * math.sin(a), -d / 2 + 0.21 - v * math.sin(a) + t * math.cos(a))
    capitone(p, monta, larg + 0.06, h - 0.42, nu, 3, cor, 0.045, ouroEscuro if vies == ouroEscuro else cor, 0.12)
    costas = [(-w / 2 + 0.07, 0.13), (w / 2 - 0.07, 0.13), (w / 2 - 0.07, h - 0.1), (w / 2 - 0.14, h - 0.02), (0, h + 0.0), (-w / 2 + 0.14, h - 0.02), (-w / 2 + 0.07, h - 0.1)]
    laminaFina(p, costas, 0.12, cor, lambda u, v, t: (u, v, -d / 2 + 0.0 + t + 0.02 - (v - 0.13) * 0.02), 0.02)
    tubo(p, [(-w / 2 + 0.1, h - 0.03, -d / 2 + 0.1), (0, h - 0.005, -d / 2 + 0.1), (w / 2 - 0.1, h - 0.03, -d / 2 + 0.1)], [0.062, 0.068, 0.062], cor, 12)
    for s in (-1, 1): rolo_braco(p, s * (w / 2 - 0.1), -d / 2 + 0.06, d / 2 - 0.05, 0.13, 0.64, 0.08, cor, s)


@cid('poltrona_capitone', 0.98, 0.92, 1.0, 'poltrona de couro capitone: caramelo, vinho ou verde', familia='assento', frente=0.5, variantes=3, fundo=True)
def poltronaCapitone(p, rng, i=0): estofado(p, 0.94, ('Leather', 'BossReserved04', 'TrinitDark')[i], ('CharLeatherDark', 'RotFleshDark', 'PineDark')[i], 4, 1)


@cid('sofa_veludo', 2.2, 0.92, 1.0, 'sofa de veludo vinho capitone com tachas douradas e almofadas', familia='assento', frente=0.5, fundo=True)
def sofaVeludo(p, rng, i=0):
    estofado(p, 2.16, 'BossReserved04', ouroEscuro, 9, 3)
    travesseiro(p, (-0.72, 0.6, 0.02), 0.4, 0.14, 0.4, ouroEscuro, (8, -72, 0), 6, vies='BrassDark')
    travesseiro(p, (0.74, 0.6, 0.02), 0.4, 0.14, 0.4, 'CharFur', (-10, -70, 0), 6, vies=ouroEscuro)


@cid('mesa_nogueira', 2.05, 1.02, 1.2, 'mesa de escritorio do chefe: nogueira, couro verde, abajur, telefone, charuto e papeis; quem trabalha fica em -z', tampos=[(0.797, -0.55, -0.26, 0.04, 0.36)], luz=(-0.72, 1.08, -0.1), fundo=True, brilho=('TorchGlow', 5.0, 1.4))
def mesaNogueira(p, rng, i=0):
    for s in (-1, 1):
        a, b = sorted((s * 0.42, s * 0.94))
        cx(p, a, 0.06, -0.42, b, 0.7, 0.42, noz, 0.008)
        cx(p, a - 0.02, 0, -0.44, b + 0.02, 0.07, 0.44, nozEscura, 0.012)
        for k in range(3):
            y = 0.12 + k * 0.19
            with p.frame(0, 0, 0, 180):
                a_, b_ = sorted((-s * 0.45, -s * 0.91))
                almofadaPorta(p, a_, y, b_, y + 0.17, 0.42, 0.02, nozEscura, 0.012)
                tubo(p, [((a_ + b_) / 2 - 0.05, y + 0.095, 0.438), ((a_ + b_) / 2 - 0.045, y + 0.075, 0.46), ((a_ + b_) / 2 + 0.045, y + 0.075, 0.46), ((a_ + b_) / 2 + 0.05, y + 0.095, 0.438)], 0.006, ouroEscuro, 6, 0.012)
        almofadaPorta(p, a + 0.05, 0.13, b - 0.05, 0.64, 0.42, 0.022, nozEscura, 0.03)
        fora = p.frame(0, 0, 0, 90 * s)
        with fora: almofadaPorta(p, -0.36, 0.13, 0.36, 0.64, 0.94, 0.02, nozEscura, 0.03)
        for z in (-0.4, 0.4): tor(p, [(0.03, 0.07), (0.036, 0.12), (0.026, 0.16), (0.024, 0.6), (0.034, 0.64), (0.036, 0.7)], nozEscura, 10, (s * 0.94, 0, z))
    cx(p, -0.43, 0.1, 0.34, 0.43, 0.7, 0.38, noz, 0.004)
    for x in (-0.21, 0.21): almofadaPorta(p, x - 0.18, 0.15, x + 0.18, 0.64, 0.38, 0.02, nozEscura, 0.025)
    cx(p, -0.43, 0.6, -0.4, 0.43, 0.7, -0.36, noz, 0.004)
    cx(p, -0.98, 0.7, -0.47, 0.98, 0.735, 0.47, nozEscura, 0.012)
    macio(p, -1.02, 0.735, -0.5, 1.02, 0.785, 0.5, noz, 0.03, 0.014)
    p.k.face([(-0.88, 0.7905, 0.38), (0.88, 0.7905, 0.38), (0.88, 0.7905, -0.38), (-0.88, 0.7905, -0.38)], ouroEscuro)
    p.k.face([(-0.865, 0.796, 0.365), (0.865, 0.796, 0.365), (0.865, 0.796, -0.365), (-0.865, 0.796, -0.365)], 'TrinitDark')
    y = 0.797
    tor(p, [(0.09, y), (0.09, y + 0.014), (0.03, y + 0.03), (0.014, y + 0.06), (0.012, y + 0.27)], ouroEscuro, 16, (-0.72, 0, -0.1))
    linhas = [[(-0.72 + u * 0.17, y + 0.27 + 0.07 * math.sin(a), -0.1 + math.cos(a) * 0.075 + 0.02) for a in (math.radians(g) for g in range(0, 181, 20))] for u in (-1, -0.9, 0, 0.9, 1)]
    pele(p, linhas, 'TrinitMid', 0.008, fundo='CharLace')
    tubo(p, [(-0.83, y + 0.29, -0.08), (-0.61, y + 0.29, -0.08)], 0.014, 'TorchGlow', 8, em='g')
    tubo(p, [(-0.72, y + 0.26, -0.1), (-0.72, y + 0.345, -0.08)], 0.008, ouroEscuro, 7)
    with p.frame(0.64, y, -0.12, 200):
        macio(p, -0.1, 0, -0.08, 0.1, 0.05, 0.08, 'CharStrap', 0.03, 0.016)
        tor(p, [(0.055, 0.045), (0.052, 0.062), (0.03, 0.066)], ouroEscuro, 18, (0, 0, 0.02))
        for k in range(10): bolha(p, (math.cos(k * 0.55) * 0.04, 0.065, 0.02 + math.sin(k * 0.55) * 0.04), 0.0065, 'CharFur', 6, 4, 'd')
        for x in (-0.06, 0.06): tubo(p, [(x, 0.04, -0.04), (x, 0.1, -0.045)], 0.009, ouroEscuro, 7)
        tubo(p, spline([(-0.115, 0.095, -0.045), (-0.07, 0.115, -0.045), (0.07, 0.115, -0.045), (0.115, 0.095, -0.045)], 3), 0.014, 'CharStrap', 8)
        for x in (-0.112, 0.112): tor(p, [(0.02, 0.075), (0.03, 0.08), (0.026, 0.1), (0.012, 0.106)], 'CharStrap', 10, (x, 0, -0.045))
    tor(p, [(0.075, y), (0.08, y + 0.012), (0.08, y + 0.026), (0.066, y + 0.026), (0.06, y + 0.012)], 'Frost', 16, (0.36, 0, 0.18), tampas=(True, True))
    charuto(p, (0.36, y + 0.022, 0.18), (0.47, y + 0.04, 0.2), True)
    for k, g in enumerate((4, -7, 2)):
        with p.frame(-0.12 + k * 0.03, y + 0.002 + k * 0.004, -0.14, g): cx(p, -0.105, 0, -0.145, 0.105, 0.0035, 0.145, ('Paper', 'EyeWhite', 'Paper')[k], 0)
    with p.frame(-0.06, y + 0.0145, -0.14, 2):
        for k in range(8): p.k.face([(-0.08, 0.003, -0.11 + k * 0.025), (0.08 - 0.05 * (k == 7), 0.003, -0.11 + k * 0.025), (0.08 - 0.05 * (k == 7), 0.003, -0.115 + k * 0.025), (-0.08, 0.003, -0.115 + k * 0.025)], 'WolfGray')
    tubo(p, [(0.08, y + 0.02, -0.2), (0.14, y + 0.028, -0.06)], [0.003, 0.007], 'CharStrap', 7)
    maco_dinheiro(p, 0.2, y, -0.02, 18)
    maco_dinheiro(p, 0.21, y + 0.036, -0.02, 6)


def charuto(p, a, b, aceso=False):
    a, b = Vector(a), Vector(b)
    tubo(p, [a, a.lerp(b, 0.06), a.lerp(b, 0.85), b], [0.0095, 0.0105, 0.0105, 0.006], 'CharLeatherDark', 8)
    tubo(p, [a.lerp(b, 0.62), a.lerp(b, 0.74)], 0.0115, ouroEscuro, 8, em='d')
    if aceso: tubo(p, [a, a.lerp(b, -0.04)], [0.0095, 0.006], 'Ember', 8, em='g')


def maco_dinheiro(p, x, y, z, giro=0, cor='TrinitLight', faixa='CharFur'):
    with p.frame(x, y, z, giro):
        cx(p, -0.078, 0, -0.034, 0.078, 0.036, 0.034, cor, 0.003)
        cx(p, -0.014, -0.0, -0.0352, 0.014, 0.0375, 0.0352, faixa, 0.001)
        p.d.face([(-0.066, 0.0372, 0.024), (-0.026, 0.0372, 0.024), (-0.026, 0.0372, -0.024), (-0.066, 0.0372, -0.024)], 'TrinitMid')
        p.d.face([(0.026, 0.0372, 0.024), (0.066, 0.0372, 0.024), (0.066, 0.0372, -0.024), (0.026, 0.0372, -0.024)], 'TrinitMid')


@cid('globo_bebidas', 0.95, 1.04, 1.4, 'globo terrestre que abre e guarda bebida: garrafas e copos dentro', fundo=True)
def globoBebidas(p, rng, i=0):
    for k in range(3):
        a = math.tau * k / 3 + 0.5
        tubo(p, spline([(math.cos(a) * 0.36, 0.05, math.sin(a) * 0.36), (math.cos(a) * 0.27, 0.12, math.sin(a) * 0.27), (math.cos(a) * 0.08, 0.2, math.sin(a) * 0.08), (0, 0.22, 0)], 3), [0.03, 0.028, 0.026, 0.026, 0.026, 0.028, 0.03, 0.03, 0.03, 0.03], nozEscura, 9)
        bolha(p, (math.cos(a) * 0.37, 0.034, math.sin(a) * 0.37), 0.034, ouroEscuro, 10, 7)
        b = a + math.tau / 6
        tubo(p, spline([(math.cos(b) * 0.05, 0.24, math.sin(b) * 0.05), (math.cos(b) * 0.3, 0.36, math.sin(b) * 0.3), (math.cos(b) * 0.43, 0.62, math.sin(b) * 0.43)], 4), 0.02, noz, 8)
    tor(p, [(0.05, 0.16), (0.07, 0.19), (0.05, 0.24), (0.035, 0.27)], nozEscura, 12)
    tor(p, [(0.37, 0.6), (0.455, 0.6), (0.455, 0.64), (0.37, 0.64), (0.37, 0.6)], noz, 32, tampas=(False, False), liso=False)
    p.aneis([[(math.cos(math.tau * k / 32) * r, y, math.sin(math.tau * k / 32) * r) for k in range(32)] for r, y in ((0.372, 0.638), (0.372, 0.645), (0.46, 0.645), (0.46, 0.638))], ouroEscuro, (False, False))
    mar, terra = 'OldBone', 'CharFurDark'
    ruido_ = lambda a, h: math.sin(a * 2 + 1) * 0.6 + math.sin(a * 3 - h * 4) * 0.5 + math.cos(h * 6 + a) * 0.45
    def casca_(y0, sinal, abre):
        n, m, R = 28, 8, 0.375
        linhas = []
        for q in range(m + 1):
            t = math.radians(90 * q / m)
            linhas.append([(math.cos(math.tau * k / n) * math.cos(t) * R, sinal * math.sin(t) * R, math.sin(math.tau * k / n) * math.cos(t) * R) for k in range(n)])
        dentro_ = [[tuple(c * 0.94 for c in v) for v in l] for l in linhas]
        for l, c in ((linhas, lambda i_, k: terra if ruido_(math.tau * k / n, sinal * i_ / m) > 0.35 else mar), (dentro_, lambda i_, k: vinhoVivo)):
            for q in l[-1:]: q[:] = [(math.cos(math.tau * k / n) * 0.004, q[0][1], math.sin(math.tau * k / n) * 0.004) for k in range(n)]
        p.aneis(dentro_[::-1] + linhas, lambda i_, k: vinhoVivo if i_ < m else noz if i_ == m else (terra if ruido_(math.tau * k / n, sinal * (i_ - m - 1) / m) > 0.35 else mar), (True, True), True)
    with p.frame(0, 0.62, 0): casca_(0, -1, 0)
    with p.frame(0, 0.65, -0.3, 0, 0, 0):
        with p.frame(0, 0, 0, 0, -68, 0), p.frame(0, 0.02, 0.375): casca_(0, 1, 0)
    for s in (-1, 1): tor(p, [(0.014, -0.03), (0.014, 0.03)], ouroEscuro, 8, (s * 0.12, 0.655, -0.37), 'x')
    tor(p, [(0.345, 0.5), (0.345, 0.52)], nozEscura, 28)
    for x, z, h, c in ((-0.14, -0.1, 0.36, 'PineDark'), (0.0, -0.17, 0.33, 'CharLeatherDark'), (0.13, -0.09, 0.35, 'BossReserved04')): garrafa(p, x, 0.52, z, h, c, 'CharFur', ouroEscuro, 12)
    tor(p, [(0.05, 0.52), (0.062, 0.54), (0.062, 0.62), (0.03, 0.67), (0.026, 0.7), (0.035, 0.71)], 'ScorpionAmber', 8, (-0.17, 0, 0.09), liso=False)
    bolha(p, (-0.17, 0.735, 0.09), 0.026, 'Frost', 8, 5, liso=False)
    for x, z in ((0.0, 0.05), (0.1, 0.1), (0.02, 0.17)):
        tor(p, [(0.03, 0.52), (0.036, 0.6), (0.031, 0.6), (0.026, 0.535)], 'Frost', 10, (x, 0, z), tampas=(True, True))


@cid('gramofone', 0.68, 0.6, 1.22, 'gramofone de corneta dourada em movel com discos (som: ponto a parte)', fundo=True)
def gramofone(p, rng, i=0):
    cx(p, -0.27, 0.06, -0.24, 0.27, 0.42, 0.24, noz, 0.01)
    for x in (-0.24, 0.24):
        for z in (-0.21, 0.21): tor(p, [(0.018, 0), (0.026, 0.03), (0.02, 0.065)], nozEscura, 9, (x, 0, z))
    for k in range(9):
        x = -0.2 + k * 0.045
        ripa(p, (x, 0.13, 0.243), (x + 0.01, 0.35, 0.243), 0.012, 0.03, ('CharFur', 'BossReserved04', 'CharFur', 'PineMid')[k % 4], 0.002)
    frisa(p, -0.25, 0.1, 0.25, 0.38, ((0, 0.24), (0, 0.256), (0.02, 0.256), (0.026, 0.241)), nozEscura)
    cx(p, -0.29, 0.42, -0.26, 0.29, 0.45, 0.26, nozEscura, 0.01)
    cx(p, -0.2, 0.45, -0.2, 0.2, 0.6, 0.2, noz, 0.012)
    cx(p, -0.215, 0.6, -0.215, 0.215, 0.62, 0.215, nozEscura, 0.008)
    almofadaPorta(p, -0.16, 0.475, 0.16, 0.585, 0.2, 0.014, nozEscura, 0.02)
    tor(p, [(0.15, 0.625), (0.15, 0.638)], ouroEscuro, 28)
    tor(p, [(0.145, 0.638), (0.146, 0.643), (0.1, 0.6435), (0.098, 0.642), (0.05, 0.6425)], 'CharStrap', 28)
    tor(p, [(0.045, 0.643), (0.045, 0.6455)], 'HullRed', 20)
    tor(p, [(0.005, 0.64), (0.004, 0.655)], ouroEscuro, 7)
    tubo(p, [(0.21, 0.53, 0), (0.26, 0.53, 0), (0.26, 0.47, 0.02), (0.31, 0.47, 0.02)], 0.007, ouroEscuro, 7, 0.012)
    tubo(p, [(0.295, 0.47, 0.02), (0.335, 0.47, 0.02)], 0.013, nozEscura, 9)
    tubo(p, spline([(-0.12, 0.62, -0.16), (-0.12, 0.7, -0.17), (-0.06, 0.73, -0.14), (0.02, 0.71, -0.04), (0.04, 0.662, 0.05)], 4), 0.011, ouroEscuro, 8)
    tor(p, [(0.02, -0.012), (0.022, 0), (0.02, 0.012)], ouroEscuro, 12, (0.045, 0.66, 0.055), 'z')
    eixo = spline([(-0.12, 0.7, -0.175), (-0.12, 0.8, -0.2), (-0.08, 0.86, -0.14), (-0.03, 0.88, -0.02), (0.0, 0.89, 0.12), (0.02, 0.9, 0.24)], 3)
    m = len(eixo)
    raios = [0.014 + 0.012 * k / m + 0.25 * (k / (m - 1)) ** 4 for k in range(m)]
    linhas = []
    n = 24
    for k, q in enumerate(eixo):
        d = (eixo[min(m - 1, k + 1)] - eixo[max(0, k - 1)]).normalized()
        u = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.95 else Vector((0, 0, 1))).normalized()
        if k and u.dot(antes_) < 0: u = -u
        antes_ = u
        v = d.cross(u)
        linhas.append([q + (u * math.cos(math.tau * w / n) + v * math.sin(math.tau * w / n)) * raios[k] * (1 + (0.09 * (k / (m - 1)) ** 3 if w % 3 == 0 else 0)) for w in range(n)])
    volta = [[q.lerp(eixo[k], 0.05) - (eixo[m - 1] - eixo[m - 2]).normalized() * (0.002 if k == m - 1 else 0) for q in l] for k, l in enumerate(linhas)]
    p.aneis(linhas + volta[:4:-1], lambda a, k: (ouro if k % 3 == 1 else ouroEscuro) if a < m - 1 else ouro if a == m - 1 else vinhoVivo, (True, True), True)


@fino('relogio_pe', 0.62, 0.42, 2.25, 'relogio de pe de nogueira com pendulo e lua', frente=0.4)
def relogioPe(p, rng, i=0):
    cx(p, -0.29, 0, -0.19, 0.29, 0.1, 0.19, nozEscura, 0.014)
    cx(p, -0.26, 0.1, -0.17, 0.26, 0.55, 0.17, noz, 0.01)
    almofadaPorta(p, -0.19, 0.17, 0.19, 0.48, 0.17, 0.02, nozEscura, 0.03)
    cx(p, -0.28, 0.55, -0.185, 0.28, 0.6, 0.185, nozEscura, 0.014)
    cx(p, -0.2, 0.6, -0.15, 0.2, 1.55, -0.12, noz, 0)
    for s in (-1, 1):
        a, b = sorted((s * 0.2, s * 0.13))
        cx(p, a, 0.6, -0.15, b, 1.55, 0.13, noz, 0.006)
        tor(p, [(0.024, 0.6), (0.026, 0.66), (0.018, 0.68), (0.017, 1.47), (0.026, 1.49), (0.024, 1.55)], nozEscura, 10, (s * 0.2, 0, 0.13))
    cx(p, -0.135, 0.6, 0.09, 0.135, 0.64, 0.13, nozEscura, 0.004)
    cx(p, -0.135, 1.5, 0.09, 0.135, 1.55, 0.13, nozEscura, 0.004)
    tubo(p, [(0, 1.52, 0.0), (0, 0.86, 0.0)], 0.006, ouroEscuro, 6)
    tor(p, [(0.075, -0.008), (0.082, 0.0), (0.07, 0.012), (0.02, 0.016)], ouro, 22, (0, 0.82, 0), 'z')
    for x, y in ((-0.075, 1.0), (0.075, 1.12)):
        tubo(p, [(x, 1.52, -0.05), (x, y, -0.05)], 0.003, ouroEscuro, 4)
        tor(p, [(0.018, y - 0.2), (0.022, y - 0.19), (0.022, y - 0.02), (0.012, y)], ouroEscuro, 12, (x, 0, -0.05))
    cx(p, -0.27, 1.55, -0.18, 0.27, 1.6, 0.18, nozEscura, 0.012)
    cx(p, -0.25, 1.6, -0.165, 0.25, 2.08, 0.15, noz, 0.008)
    arco = spline([(-0.27, 2.08, 0), (-0.2, 2.13, 0), (-0.08, 2.16, 0), (0, 2.19, 0), (0.08, 2.16, 0), (0.2, 2.13, 0), (0.27, 2.08, 0)], 3)
    laminaFina(p, [(-0.27, 2.055), (0.27, 2.055)] + [(q.x, q.y) for q in reversed(arco)], 0.35, nozEscura, lambda u, v, t: (u, v, -0.17 + t), 0.01)
    tor(p, [(0.02, 2.17), (0.028, 2.19), (0.014, 2.21), (0.022, 2.225), (0.002, 2.25)], ouroEscuro, 10)
    aro(p, (0, 1.835, 0.152), 0.2, 0.016, ouroEscuro, 'z', 32, 8)
    t = Pintura(p, -0.2, 1.635, 0.2, 2.035, 0.156)
    t.bola(0.5, 0.5, 0.49, 'CharFur', 36)
    t.bola(0.5, 0.5, 0.3, 'EyeWhite', 32)
    for k in range(12):
        a = math.tau * k / 12
        c, s = math.sin(a), math.cos(a)
        t.traco([(0.5 + c * 0.35, 0.5 + s * 0.35), (0.5 + c * 0.45, 0.5 + s * 0.45)], 0.02 if k % 3 == 0 else 0.01, 'CharStrap')
    for a, l, w in ((0.9, 0.25, 0.024), (5.6, 0.37, 0.016)): t.traco([(0.5 + math.sin(a + 3.14) * 0.06, 0.5 + math.cos(a + 3.14) * 0.06), (0.5 + math.sin(a) * l, 0.5 + math.cos(a) * l)], w, 'CharStrap')
    tor(p, [(0.012, 0.155), (0.012, 0.168), (0.005, 0.172)], ouro, 10, (0, 1.835, 0), 'z')


@cid('cortina_pesada', 2.4, 0.26, 3.0, 'par de cortinas de veludo com sanefa, franja e cordao; poe em volta de janela de ate 1,5 m; altura 3', onde='parede', variantes=2)
def cortinaPesada(p, rng, i=0):
    cor = (vinhoVivo, 'TrinitDark')[i]
    for s in (-1, 1):
        for y0, y1, x0, x1 in ((1.25, 2.72, 0.55, 1.14), (0.02, 1.27, 0.72, 1.1)):
            n, m, linhas = 28, 8, []
            for a in range(m + 1):
                t = a / m
                y = y1 + (y0 - y1) * t
                larg = 0.0
                b0 = x0 + (0.17 * t ** 1.6 if y0 > 1 else 0) + (0.0 if y0 > 1 else -0.1 * math.sin(t * math.pi / 2))
                b1 = x1 - (0.04 * t if y0 > 1 else -0.02 * t)
                linhas.append([(s * (b0 + (b1 - b0) * k / n), y, 0.1 + 0.032 * math.sin(k / n * math.tau * 5 + 0.4 * t) + 0.012 * math.sin(k * 0.9 + a)) for k in range(n + 1)])
            pele(p, linhas if s > 0 else [l[::-1] for l in linhas], cor, 0.014)
        tubo(p, spline([(s * 0.68, 1.27, 0.1), (s * 0.8, 1.235, 0.165), (s * 0.98, 1.24, 0.165), (s * 1.12, 1.29, 0.09), (s * 1.14, 1.32, 0.0)], 3), 0.018, ouroEscuro, 8)
        for q in range(2):
            tubo(p, [(s * (0.82 + q * 0.05), 1.24, 0.17), (s * (0.82 + q * 0.055), 1.08 - q * 0.05, 0.18)], 0.007, ouroEscuro, 6)
            tor(p, [(0.012, 0.0), (0.024, -0.02), (0.02, -0.04), (0.03, -0.13), (0.026, -0.135)][::-1], ouroEscuro, 10, (s * (0.82 + q * 0.055), 1.08 - q * 0.05, 0.18))
    cx(p, -1.17, 2.86, 0, 1.17, 2.95, 0.2, nozEscura, 0.014)
    cx(p, -1.2, 2.95, 0, 1.2, 3.0, 0.23, ouroEscuro, 0.014)
    for k in range(4):
        a0, a1 = -1.15 + k * 0.575, -1.15 + (k + 1) * 0.575
        linhas = []
        for a in range(6):
            t = a / 5
            linhas.append([(a0 + (a1 - a0) * u, 2.87 - 0.05 * t - t * 0.24 * math.sin(math.pi * u) ** 0.8, 0.2 + 0.035 * math.sin(math.pi * u) * t + 0.012 * math.sin(t * 9) * math.sin(math.pi * u)) for u in (b / 10 for b in range(11))])
        pele(p, linhas, cor, 0.014)
        for b in range(1, 20):
            u = b / 20
            q = (a0 + (a1 - a0) * u, 2.82 - 0.24 * math.sin(math.pi * u) ** 0.8, 0.2 + 0.035 * math.sin(math.pi * u) - 0.002)
            ripa(p, q, (q[0], q[1] - 0.05, q[2]), 0.016, 0.01, ouroEscuro, 0, 'd')


@cid('tapete_vermelho', 1.4, 3.6, 0.03, 'passadeira vinho com barra dourada; para escada use tapete_escada(corpo)', solido=None, fundo=True)
def tapeteVermelho(p, rng, i=0):
    cx(p, -0.65, 0, -1.75, 0.65, 0.016, 1.75, vinhoFundo, 0.003)
    def cor(a, b):
        d = min(a, 25 - a, b, 69 - b)
        if d in (1, 3): return ouroEscuro
        if d == 2: return 'HullRed' if (a + b) % 4 < 2 else ouroEscuro
        if d < 4: return vinhoFundo
        u, v = a - 12.5, (b % 12) - 5.5
        if abs(u) + abs(v) in (4.0, 5.0): return 'HullRed'
        if abs(u) + abs(v) <= 1.5: return ouroEscuro
        return vinhoVivo
    tecidoFina(p, 1.27, 3.47, 0.022, 26, 70, cor)
    franjas(p, 3.5, 1.3, ouroEscuro, 0.05, 40, eixo='z')


@cid('vaso_grande', 0.7, 0.7, 1.9, 'vaso de porcelana azul e branca com galhos de inverno e bolinhas vermelhas', fundo=True, variantes=2)
def vasoGrande(p, rng, i=0):
    a, b = (('EyeWhite', 'BossReserved02'), ('CharStrap', ouroEscuro))[i]
    perfil = [(0.15, 0), (0.16, 0.03), (0.14, 0.06), (0.2, 0.2), (0.27, 0.4), (0.285, 0.55), (0.24, 0.7), (0.15, 0.8), (0.125, 0.86), (0.15, 0.93), (0.19, 0.96), (0.18, 0.965), (0.13, 0.92), (0.1, 0.85)]
    p.aneis([[(math.cos(math.tau * k / 28) * r, y, math.sin(math.tau * k / 28) * r) for k in range(28)] for r, y in perfil], lambda q, k: b if q in (0, 1, 3, 6, 9) else 'Soil' if q > 12 else a, liso=True)
    aro(p, (0, 0.962, 0), 0.187, 0.007, ouroEscuro, 'y', 28, 5)
    for k in range(9):
        g, abre = math.tau * k / 9 + rng.uniform(-0.2, 0.2), rng.uniform(0.12, 0.3)
        alto = rng.uniform(1.45, 1.86)
        pts = spline([(math.cos(g) * 0.04, 0.86, math.sin(g) * 0.04), (math.cos(g) * abre * 0.45, 1.15, math.sin(g) * abre * 0.45), (math.cos(g + 0.3) * abre, alto, math.sin(g + 0.3) * abre)], 4)
        tubo(p, pts, [0.009, 0.0085, 0.008, 0.007, 0.0065, 0.006, 0.005, 0.004, 0.002], 'BarkDark', 5)
        for q in range(2, len(pts)):
            for s in range(2):
                h = rng.uniform(0, math.tau)
                f = pts[q] + Vector((math.cos(h) * 0.05, rng.uniform(0.02, 0.06), math.sin(h) * 0.05))
                f.x, f.z = max(-0.32, min(0.32, f.x)), max(-0.32, min(0.32, f.z))
                f.y = min(f.y, 1.87)
                tubo(p, [pts[q], f], [0.003, 0.002], 'BarkDark', 4, em='d')
                bolha(p, tuple(f), 0.014, 'HullRed' if rng.random() < 0.75 else 'EyeWhite', 5, 3)


@cid('umidor', 0.46, 0.34, 0.4, 'caixa de charutos aberta, com charutos em fila e tampa forrada', onde='tampo', fundo=True)
def umidor(p, rng, i=0):
    cx(p, -0.21, 0, -0.14, 0.21, 0.016, 0.14, nozEscura, 0.005)
    for a in ((-0.207, 0.016, -0.137, 0.207, 0.12, -0.12), (-0.207, 0.016, 0.12, 0.207, 0.12, 0.137), (-0.207, 0.016, -0.121, -0.19, 0.12, 0.121), (0.19, 0.016, -0.121, 0.207, 0.12, 0.121)): cx(p, *a, noz, 0.004)
    cx(p, -0.19, 0.06, -0.12, 0.19, 0.07, 0.12, 'LogLight', 0)
    for k in range(13): charuto(p, (-0.171 + k * 0.0285, 0.083, 0.105), (-0.171 + k * 0.0285, 0.083, -0.1))
    for k in range(7): charuto(p, (-0.157 + k * 0.0285, 0.102, 0.105), (-0.157 + k * 0.0285, 0.102, -0.1))
    with p.frame(0, 0.12, -0.14, 0, -72, 0):
        cx(p, -0.21, 0, 0, 0.21, 0.04, 0.28, noz, 0.006)
        p.k.face([(-0.185, -0.004, 0.02), (0.185, -0.004, 0.02), (0.185, -0.004, 0.26), (-0.185, -0.004, 0.26)], vinhoVivo)
        cx(p, -0.06, -0.012, 0.11, 0.06, -0.004, 0.17, ouroEscuro, 0.002)
    for x in (-0.13, 0.13): tor(p, [(0.007, -0.02), (0.007, 0.02)], ouro, 7, (x, 0.12, -0.142), 'x')
    cx(p, -0.018, 0.075, 0.139, 0.018, 0.115, 0.147, ouro, 0.003)
    tor(p, [(0.014, 0), (0.014, 0.004)], ouroEscuro, 10, (0, 0.05, 0.14), 'z')


def garrafaEspumante(p, x, y, z, s=1.0, cor='PineDark'):
    tor(p, [(0.04, 0), (0.044, 0.008), (0.044, 0.15), (0.036, 0.19), (0.018, 0.23), (0.0155, 0.27)], cor, 12, (x, y, z))
    tor(p, [(0.0455, 0.05), (0.0455, 0.12)], 'CharFur', 12, (x, y, z), tampas=(False, False))
    tor(p, [(0.046, 0.08), (0.046, 0.09)], ouroEscuro, 12, (x, y, z), tampas=(False, False), em='d')
    tor(p, [(0.0195, 0.225), (0.017, 0.27), (0.02, 0.285), (0.021, 0.3), (0.016, 0.318), (0.004, 0.322)], ouro, 12, (x, y, z))


@fino('caixa_champanhe', 0.72, 0.54, 0.6, 'caixa aberta de espumante com o selo da casa (coroa e gelo), palha e garrafas')
def caixaChampanhe(p, rng, i=0):
    for y in (0.03, 0.15, 0.27):
        for s in (-1, 1):
            cx(p, -0.33, y, s * 0.23 - 0.01, 0.33, y + 0.105, s * 0.23 + 0.01, ('LogLight', 'LogEnd', 'LogLight')[int(y * 8) % 3], 0.004)
            cx(p, s * 0.32 - 0.01, y, -0.22, s * 0.32 + 0.01, y + 0.105, 0.22, 'LogLight', 0.004)
    cx(p, -0.33, 0.01, -0.24, 0.33, 0.03, 0.24, 'PlankLight', 0.004)
    for x in (-0.3, 0.3):
        for z in (-0.205, 0.205): cx(p, x - 0.02, 0.0, z - 0.016, x + 0.02, 0.375, z + 0.016, 'PlankDark', 0.004)
        for y in (0.08, 0.2, 0.32): prego(p, x, y, 0.24, 0.006, 'SteelGrayDark', 'z', 0.004)
    laminaFina(p, [(math.cos(a) * 0.14, 0.2 + math.sin(a) * 0.135) for a in (math.tau * k / 24 for k in range(24))], 0.006, vinhoVivo, lambda u, v, t: (u, v, 0.24 + t), 0.002)
    t = Pintura(p, -0.13, 0.07, 0.13, 0.33, 0.2475)
    t.bola(0.5, 0.5, 0.46, 'CharFur', 28), t.bola(0.5, 0.5, 0.42, vinhoVivo, 28)
    t.pol([(0.24, 0.45), (0.76, 0.45), (0.8, 0.72), (0.64, 0.58), (0.5, 0.78), (0.36, 0.58), (0.2, 0.72)], ouro)
    for k in range(3): t.traco([(0.5 + math.cos(k * 1.047) * 0.13, 0.3 + math.sin(k * 1.047) * 0.13), (0.5 - math.cos(k * 1.047) * 0.13, 0.3 - math.sin(k * 1.047) * 0.13)], 0.026, 'EyeWhite')
    for k in range(60):
        x, z, g = rng.uniform(-0.28, 0.28), rng.uniform(-0.19, 0.19), rng.uniform(0, 180)
        with p.frame(x, rng.uniform(0.27, 0.31), z, g, rng.uniform(-20, 20)): cx(p, -0.055, -0.003, -0.004, 0.055, 0.003, 0.004, rng.choice(('Hay', 'HayDark')), 0, 'd')
    cx(p, -0.305, 0.24, -0.215, 0.305, 0.27, 0.215, 'HayDark', 0)
    for x in (-0.2, 0, 0.2):
        for z in (-0.105, 0.105): garrafaEspumante(p, x, 0.255, z)


@cid('dinheiro_pilha', 0.72, 0.42, 0.34, 'pilha de dinheiro em macos com um saco de moedas; poe em mesa, palete ou cofre', onde='tampo', fundo=True, variantes=2)
def dinheiroPilha(p, rng, i=0):
    for a in range(4):
        for b in range(5):
            alt = (6, 7, 5, 3)[a] - (1 if b in (0, 4) else 0) + (rng.random() < 0.3) if i == 0 else (3, 5, 4, 2)[a] - (b == 0)
            for h in range(max(1, alt)): maco_dinheiro(p, -0.24 + a * 0.163, h * 0.0375, -0.155 + b * 0.075, rng.uniform(-3, 3), rng.choice(('TrinitLight', 'TrinitLight', 'DeepSkin')), rng.choice(('CharFur', 'CharFur', 'HullRed')))


@cid('maquina_contar', 0.42, 0.4, 0.34, 'maquina de contar cedulas com visor aceso e notas saindo', onde='tampo', fundo=True, brilho=('LumeTeal', 2.0, 0.4))
def maquinaContar(p, rng, i=0):
    laminaFina(p, [(-0.17, 0), (0.17, 0), (0.17, 0.05), (0.06, 0.09), (0.02, 0.22), (-0.06, 0.27), (-0.17, 0.27)], 0.34, 'WinterShade', lambda u, v, t: (-0.17 + t, v, u), 0.012)
    for x in (-0.15, 0.15):
        for z in (-0.14, 0.14): tor(p, [(0.018, -0.008), (0.016, 0.004)], 'Rubber', 9, (x, 0, z))
    a = math.radians(17)
    face = lambda u, v, t: (u, 0.09 + v * math.cos(a) + t * math.sin(a), 0.06 - v * math.sin(a) * 1.0 + t * math.cos(a))
    laminaFina(p, [(-0.14, 0.015), (0.03, 0.015), (0.03, 0.1), (-0.14, 0.1)], 0.008, 'CharStrap', face, 0.003)
    p.g.face([face(-0.13, 0.025, 0.0095), face(0.02, 0.025, 0.0095), face(0.02, 0.09, 0.0095), face(-0.13, 0.09, 0.0095)], 'TrinitDark')
    for k in range(3):
        for q in range(2): laminaFina(p, [(0.05 + k * 0.032, 0.025 + q * 0.036), (0.075 + k * 0.032, 0.025 + q * 0.036), (0.075 + k * 0.032, 0.052 + q * 0.036), (0.05 + k * 0.032, 0.052 + q * 0.036)], 0.01, ('HullRed', 'WolfGray', 'WolfGray', 'WolfGray', 'WolfGray', 'TrinitMid')[k + q * 3], face, 0.003)
    for k, u in enumerate((-0.115, -0.08, -0.045, -0.01)): p.g.face([face(u - 0.012, 0.038, 0.011), face(u + 0.012, 0.038, 0.011), face(u + 0.012, 0.078, 0.011), face(u - 0.012, 0.078, 0.011)], 'LightBladeGreen')
    for s in (-1, 1): laminaFina(p, [(-0.15, 0.25), (-0.05, 0.25), (-0.09, 0.335), (-0.17, 0.335)], 0.01, 'CharStrap', lambda u, v, t, s=s: (s * 0.12 - 0.005 + t, v, u), 0.003)
    for k in range(7): cx(p, -0.085, 0.262 + k * 0.006, -0.15, 0.085, 0.266 + k * 0.006, -0.075, 'TrinitLight' if k % 2 else 'DeepSkin', 0)
    for k in range(6):
        with p.frame(rng.uniform(-0.006, 0.006), 0.056 + k * 0.004, 0.125, rng.uniform(-4, 4), -8): cx(p, -0.08, 0, -0.045, 0.08, 0.002, 0.06, 'TrinitLight' if k % 2 else 'DeepSkin', 0)
    for s in (-1, 1): tor(p, [(0.03, 0), (0.03, 0.02), (0.022, 0.026)], 'CharStrap', 14, (s * 0.17, 0.13, -0.05), 'x') if s > 0 else tor(p, [(0.022, -0.026), (0.03, -0.02), (0.03, 0)], 'CharStrap', 14, (-0.17, 0.13, -0.05), 'x')
