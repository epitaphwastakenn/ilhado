from LUGAR_ilha_naval_kit import *
from LUGAR_mer_kit import placa_mer, tubulacao, condensador, respiro
import OFICINA, OFICINA_corpo, OFICINA_acervo_tundra_antenas, OFICINA_acervo_cidade_loja, OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_campo
from OFICINA_chao import Chao
import OFICINA_acervo_tundra_rua
from OFICINA_acervo_tundra_neve import neve_guardas, neve_peitoris, solta

for modulo_ in (OFICINA_acervo_tundra_antenas, OFICINA_acervo_tundra_rua, OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_campo):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

for nome_, cor_ in (('aur_laranja', 'AirlinerOrange'), ('aur_branco', 'EyeWhite')): estilos[nome_] = dict(estilos['concreto'], base=cor_, tons=(cor_,), raros=(cor_,), moldura='SteelGrayDark', vao='SteelGrayDark', topo='SteelGrayDark', juntas=(2.4, 1.7, 0.035, 0.01, 'LeadGray'))
estilos['aur_base'] = dict(estilos['concreto'], base='ConcreteDark', tons=('ConcreteDark',), raros=('ConcreteDark',))
parede('aur_sala', 'PlasterCream', 'AirlinerOrange', 1.0)
parede('aur_escuta', 'EyeWhite', 'BossReserved02', 1.0)
parede('aur_maquina', 'EyeWhite', 'SteelGrayDark', 1.2)
parede('aur_tunel', 'Concrete', 'AirlinerOrange', 0.5)
estilos['aur_quarto'] = dict(estilos['tabua'], base='PlankLight', tons=('PlankLight', 'WoodLight', 'PlankLight'), raros=('WoodLight',), moldura='WoodDark', topo='WoodDark', vao='PlankLight', fiada=0.3, tinta=0.4, relevo=0.2, alto=0.014)
estilos['aur_telha'] = dict(estilos['telha'], base='AirlinerOrange', tons=('AirlinerOrange',), raros=('AirlinerOrange',), topo='SteelGrayDark', cume='SteelGrayDark')
pisos['aur_tabua'] = dict(lado=(2.8, 0.42), tons=('PlankDark', 'WoodLight', 'PlankDark', 'PlankLight'), chance=1.0)
cor_piso['aur_tabua'], borda_piso['aur_tabua'] = 'PlankDark', 'WoodDark'
aco = dict(folha='ferro', cor='MetalPlateDark', cor_dentro='SteelGrayLight')
rubra = dict(folha='ferro', cor='HullRed', cor_dentro='SteelGrayLight')
faixas = [(1.0, 'aur_base'), (2.9, 'aur_laranja'), (None, 'aur_branco')]


def dir_(a, r): return math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r


def neve_placa(b, w, d, esp=0.26, r=0.5, semente=1, passo=1.3, torto=0.07, camada='k'):
    r = min(r, w * 0.45, d * 0.45)
    beira = (0.0, 0.12 * r, 0.4 * r, r)
    linha = lambda L: [-L / 2 + q for q in beira] + [-L / 2 + r + (L - 2 * r) * i / max(1, round((L - 2 * r) / passo)) for i in range(1, max(1, round((L - 2 * r) / passo)))] + [L / 2 - q for q in beira[::-1]]
    X, Z, k = linha(w), linha(d), getattr(b, camada)

    def pt(x, z):
        ex, ez = min(x + w / 2, w / 2 - x), min(z + d / 2, d / 2 - z)
        f = lambda e: math.sqrt(max(0.0, 1 - (1 - min(e, r) / r) ** 2))
        h = esp * min(f(ex), f(ez)) * (1 + 0.22 * ruido(x * 0.5 + semente, z * 0.5, semente * 0.7))
        t = torto * (0.5 + ruido(x * 0.7 + semente * 3, z * 0.7, 2.0))
        return Vector((x - math.copysign(t, x) if ex < r else x, h, z - math.copysign(t, z) if ez < r else z))
    g = [[pt(x, z) for z in Z] for x in X]
    m = len(Z)
    solta(k, b.mat, [p for linha_ in g for p in linha_], [q for i in range(len(X) - 1) for j in range(m - 1) for q in ((i * m + j, i * m + j + 1, (i + 1) * m + j + 1), (i * m + j, (i + 1) * m + j + 1, (i + 1) * m + j))], 'Snow')
    volta = [g[i][0] for i in range(len(X))] + [g[-1][j] for j in range(1, len(Z))] + [g[i][-1] for i in range(len(X) - 2, -1, -1)] + [g[0][j] for j in range(len(Z) - 2, 0, -1)]
    vira(k, volta, 'SnowMid', (0, -1, 0))


def pingentes(b, p, q, passo=0.34, alto=0.5, semente=1, camada='d'):
    p, q, rng = Vector(p), Vector(q), random.Random(semente)
    n = max(1, round((q - p).length / passo))
    for i in range(n):
        if rng.random() < 0.3: continue
        v = p.lerp(q, (i + rng.uniform(0.25, 0.75)) / n)
        h = alto * rng.uniform(0.25, 1.0) ** 1.4
        getattr(b, camada).tube(v + Vector((0, 0.03, 0)), v - Vector((0, h, 0)), 0.02 + h * 0.055, 0.004, 5, 'Ice', (True, True))


def neve_telhado(c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.55, esp=0.24, sobe=0.13, semente=1, furos=(), gelo=True):
    t = c.te
    X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
    L, W = (X1 - X0, Z1 - Z0) if eixo == 'x' else (Z1 - Z0, X1 - X0)
    meia, m = W / 2, L / 2 + beiral
    ang = math.atan2(h, meia)
    comp = (meia + beiral) / math.cos(ang)

    def faz():
        b = c.b
        with b.frame(c.x, c.y0, c.z, c.yaw), b.frame((X0 + X1) / 2, 0, (Z0 + Z1) / 2, 0 if eixo == 'x' else 90):
            for s in (0, 180):
                with b.frame(0, y + h, 0, s):
                    with b.frame(0, 0, 0, 0, math.degrees(ang)):
                        with b.frame(0, sobe, comp / 2 - 0.12): neve_placa(b, 2 * m - 0.36, comp - 0.42, esp, 0.42, semente + s)
                    if gelo:
                        zb, yb = meia + beiral - 0.1, -h - h / meia * (beiral - 0.1) + 0.02
                        pingentes(b, (-m + 0.2, yb, zb), (m - 0.2, yb, zb), 0.4, 0.5, semente + s)
    c.telhados.append(faz)


def neve_plana(c, x0, x1, z0, z1, y, esp=0.3, semente=1, r=0.5):
    def faz():
        with c.quadro() as b:
            with b.frame((x0 + x1) / 2, y, (z0 + z1) / 2): neve_placa(b, x1 - x0, z1 - z0, esp, r, semente)
    c.obra.depois.append(faz)


class Tapete:
    def __init__(self, o, corpo, furos, folga=4.4, y=0.05):
        self.caixas, self.furos, self.y, self.folga, self.frente, self.o = [], furos, y, folga, 1e6, o
        for s in corpo.salas.values():
            if s.y < -0.5: self.junta(*s.caixa)

    def junta(self, x0, x1, z0, z1, borda=0.95):
        self.caixas.append((x0 - borda, x1 + borda, z0 - borda, z1 + borda))
        self.o.cova((x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2 + borda, (z1 - z0) / 2 + borda, -40.0, 0.12)

    def longe(self, x, z): return min(math.hypot(max(a - x, 0, x - b), max(c - z, 0, z - d)) for a, b, c, d in self.caixas)

    def dist(self, x, z): return (self.longe(x, z) / self.folga, 0.0)

    def dentro(self, x, z): return self.longe(x, z) < self.folga and not any(a < x < b and c < z < d for a, b, c, d in self.furos)

    def cobre(self):
        o, cru = self.o, self.o.terreno
        o.terreno = lambda x, z: self.y if self.longe(x, z) < self.folga else cru(x, z)

        def faz():
            passo, F = 1.25, self.folga
            x0, x1, z0, z1 = min(c[0] for c in self.caixas) - F - 1, max(c[1] for c in self.caixas) + F + 1, min(c[2] for c in self.caixas) - F - 1, max(c[3] for c in self.caixas) + F + 1

            def linha(a, b, presos):
                presos = sorted(q for q in presos if a < q < b)
                saida, ant = [a], a
                for p in presos + [b]:
                    n = max(1, round((p - ant) / passo))
                    saida += [ant + (p - ant) * i / n for i in range(1, n + 1)]
                    ant = p
                return saida
            X, Z = linha(x0, x1, [v for f in self.furos for v in f[:2]]), linha(z0, z1, [v for f in self.furos for v in f[2:]])
            v = {(i, j): Vector((x, self.y + 0.05 * max(0.0, ruido(x * 0.2, z * 0.2, 3.1)) if self.longe(x, z) < F * 0.8 else -0.35, z)) for i, x in enumerate(X) for j, z in enumerate(Z)}
            for i in range(len(X) - 1):
                for j in range(len(Z) - 1):
                    q = [v[i, j], v[i, j + 1], v[i + 1, j + 1], v[i + 1, j]]
                    if all(p.y < -0.3 for p in q): continue
                    mx, mz = (X[i] + X[i + 1]) / 2, (Z[j] + Z[j + 1]) / 2
                    if any(a < mx < b and c < mz < d for a, b, c, d in self.furos): continue
                    b = bloco('neve_chao_%d_%d' % (round(mx / 24), round(mz / 24)))
                    for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))): b.t.tri(*(q[a] for a in t), 'MeadowGrass')
        o.depois.append(faz)


def enche_escada(c, x0, z0, z1, z2, y0, y1, w=1.6):
    c.solido(x0, x0 + 3.6, z0, z1, y0, y1, 'Concrete')
    c.solido(x0, x0 + w, z1, z2, y0, y1, 'Concrete')


def aba(b, dentro_, fora_, y0, y1, n=16, cor='SteelGrayDark', gelo=0.55):
    anel = lambda r, y: [Vector((math.sin(math.tau * (i + 0.5) / n) * r, y, math.cos(math.tau * (i + 0.5) / n) * r)) for i in range(n)]
    for i in range(n):
        j = (i + 1) % n
        meio = anel(1, 0)[i] + anel(1, 0)[j]
        for (ra, ya), (rb, yb), m in (((fora_, y0), (fora_, y1), meio), ((dentro_, y0), (fora_, y0), (0, -1, 0)), ((dentro_, y1), (fora_, y1), (0, 1, 0))): vira(b.k, [anel(ra, ya)[i], anel(ra, ya)[j], anel(rb, yb)[j], anel(rb, yb)[i]], cor, m)
        if gelo: pingentes(b, anel(fora_ - 0.04, y0 + 0.02)[i], anel(fora_ - 0.04, y0 + 0.02)[j], 0.36, gelo, i)


def duna(b, x, z, rx, rz, h, yaw=0, semente=1, casa=None, n=26, m=8):
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    verts, faces = [], []
    for k in range(m + 1):
        r = 1 - k / m
        for i in range(n):
            a = math.tau * i / n
            f = r * (1 + 0.08 * math.sin(a * 2 + semente) + 0.05 * math.sin(a * 5 + semente * 2))
            u, v = math.cos(a) * rx * f, math.sin(a) * rz * f
            p = Vector((x + u * c + v * s, h * (math.exp(-3.2 * r * r) - math.exp(-3.2)) / (1 - math.exp(-3.2)) * (1 + 0.1 * ruido(u * 0.5 + semente, v * 0.5, 1.3)) - (0.25 if k == 0 else 0), z - u * s + v * c))
            if casa and casa[0] < p.x < casa[1] and casa[2] < p.z < casa[3]:
                d = min((p.x - casa[0], 0, casa[0]), (casa[1] - p.x, 0, casa[1]), (p.z - casa[2], 2, casa[2]), (casa[3] - p.z, 2, casa[3]))
                p[d[1]] = d[2]
            verts.append(p)
    for k in range(m):
        for i in range(n):
            j = (i + 1) % n
            faces.append((k * n + i, (k + 1) * n + i, (k + 1) * n + j, k * n + j))
    solta(b.k, b.mat, verts, faces, 'Snow')
    for lado in range(4):
        pts = [verts[k * n + (i + lado * n // 4) % n] for k in (0, 3, 5, m) for i in range(0, n // 4 + 2, 2)]
        b.casco(pts + [Vector((p.x, -0.3, p.z)) for p in pts])


def pe_de_neve(b, pontos, portas=(), semente=1, alto=0.34, largo=1.0, passo=0.7, y=0.0):
    linha = []
    for (x0, z0), (x1, z1) in zip(pontos, pontos[1:] + pontos[:1]):
        L = math.hypot(x1 - x0, z1 - z0)
        n = max(1, round(L / passo))
        linha += [((x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n), ((z1 - z0) / L, -(x1 - x0) / L)) for i in range(n)]
    gira = sum(a[0][0] * c[0][1] - c[0][0] * a[0][1] for a, c in zip(linha, linha[1:] + linha[:1]))
    lado, m = (1 if gira > 0 else -1), len(linha)
    verts, faces, some = [], [], []
    for i, ((x, z), n0) in enumerate(linha):
        n1 = linha[i - 1][1]
        d = Vector((n0[0] + n1[0], 0, n0[1] + n1[1])).normalized() * lado * (1.3 if abs(n0[0] * n1[0] + n0[1] * n1[1]) < 0.5 else 1.0)
        k = min([1.0] + [max(0.0, min(1.0, (math.hypot(x - px, z - pz) - r) / 0.9)) for px, pz, r in portas])
        onda_ = ruido(x * 0.45 + semente, z * 0.45, semente * 0.7)
        h, w = alto * (1 + 0.9 * onda_) * k, largo * (1 + 0.7 * ruido(x * 0.3 + 7, z * 0.3, semente)) * (0.3 + 0.7 * k)
        some.append(k <= 0)
        for s, f in ((-0.08, 1.0), (0.22 * w, 0.72), (0.55 * w, 0.3), (w, 0.0)): verts.append((x + d.x * s, y + h * f - (0.06 if f == 0 else 0), z + d.z * s))
    for i in range(m):
        j = (i + 1) % m
        if some[i] and some[j]: continue
        for k in range(3): faces.append((i * 4 + k, j * 4 + k, j * 4 + k + 1, i * 4 + k + 1))
    solta(b.k, b.mat, verts, faces if lado < 0 else [q[::-1] for q in faces], 'Snow')


def cabo(b, p, q, cai=0.6, r=0.03, cor='CharStrap', n=10, camada='k', lados=5):
    p, q = Vector(p), Vector(q)
    pts = [p.lerp(q, i / n) - Vector((0, 4 * cai * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
    getattr(b, camada).path(pts, r, lados, cor, (True, True), True)
    return pts


def isolador(b, x, y, z, r=0.07, h=0.3, camada='d'):
    getattr(b, camada).torneia([(r * 0.5, 0), (r, h * 0.12), (r * 0.6, h * 0.25), (r, h * 0.38), (r * 0.6, h * 0.5), (r, h * 0.64), (r * 0.6, h * 0.76), (r * 0.8, h * 0.9), (r * 0.3, h)], 'BossReserved07', 8, (x, y, z))


def ancora(b, x, z, w=1.1, h=0.62):
    b.k.tijolo(x - w / 2, -0.5, z - w / 2, x + w / 2, h - 0.12, z + w / 2, 'Concrete')
    b.k.tijolo(x - w / 2 + 0.1, h - 0.12, z - w / 2 + 0.1, x + w / 2 - 0.1, h, z + w / 2 - 0.1, 'ConcreteDark')
    b.solido(x - w / 2, -0.5, z - w / 2, x + w / 2, h, z + w / 2)
    b.k.tube((x, h - 0.05, z), (x, h + 0.2, z), 0.07, None, 8, 'SteelGrayDark')
    return Vector((x, h + 0.12, z))


def estai(b, p, a, r=0.022):
    p, a = Vector(p), Vector(a)
    b.k.tube(p, a, r, None, 5, 'SteelGrayLight', (True, True))
    d = (p - a).normalized()
    b.d.tube(a + d * 0.35, a + d * 0.95, 0.05, None, 6, 'SteelGrayDark', (True, True))
    for f in (0.3, 0.6):
        m = p.lerp(a, f)
        b.d.tube(m - d * 0.13, m + d * 0.13, 0.055, None, 6, 'BossReserved07', (True, True))


def luz_topo(b, x, y, z, pisca=0.75, alcance=22, forca=3.0):
    b.k.tube((x, y, z), (x, y + 0.25, z), 0.09, None, 8, 'SteelGrayDark')
    b.g.torneia([(0.05, 0), (0.17, 0.05), (0.17, 0.3), (0.05, 0.38)], 'NadirRed', 10, (x, y + 0.24, z))
    luz(b, x, y + 0.6, z, 'NadirRed', alcance, forca, pisca, 1.1)


def mastro(b, x, z, alto, w=0.8, passo=2.0, cor='AirlinerOrange'):
    b.k.tijolo(x - w, -0.5, z - w, x + w, 0.4, z + w, 'Concrete')
    b.solido(x - w, -0.5, z - w, x + w, 0.4, z + w)
    m, n = w / 2, max(1, round(alto / (passo * 3)))
    for i in range(n):
        y0, y1 = 0.36 + (alto - 0.36) * i / n, 0.36 + (alto - 0.36) * (i + 1) / n
        trelica(b, x - m, x + m, z - m, z + m, y0, y1, passo, 0.055, 0.022, cor if i % 2 == 0 else 'EyeWhite', 'k', claro=cor if i % 2 == 0 else 'EyeWhite')
    b.k.tijolo(x - m - 0.1, alto - 0.02, z - m - 0.1, x + m + 0.1, alto + 0.08, z + m + 0.1, 'SteelGrayDark')
    b.solido(x - m, 0.4, z - m, x + m, alto, z + m)
    luz_topo(b, x, alto + 0.08, z)


def nevaFora(o, chance=0.85):
    def coberto(p):
        for c in o.corpos:
            v = c.volta @ Vector(p)
            for s in c.salas.values():
                if s.ceu or v.y > s.y + s.h: continue
                x0, x1, z0, z1 = s.caixa
                if c.polar and math.hypot(v.x, v.z) < z1 + 0.2 or not c.polar and x0 - 0.2 < v.x < x1 + 0.2 and z0 - 0.2 < v.z < z1 + 0.2: return True
        return False

    def faz():
        todas = list(OFICINA_corpo.guardas_feitas)
        OFICINA_corpo.guardas_feitas[:] = [q for q in todas if not any(coberto(p) for p in q[1])]
        neve_guardas(o, 0.07)
        OFICINA_corpo.guardas_feitas[:] = todas
        neve_peitoris(o, 0.09, 1, chance)
    o.depois.append(faz)


def luzes(s, *pts, yaw=0, cor='LabWhite', alcance=9.0, forca=1.7, nome='ant_calha'):
    for x, z in pts: s.teto(nome, x, z, yaw, cor=cor, alcance=alcance, forca=forca)
