import types
from LUGAR_ilha_campo_kit import *
from LUGAR_ilha_mato_kit import beira, estacas, escada_agua, toras, achado, placas_no_poste, bancos_de_tora, redes_ao_vento, rampa
import OFICINA_acervo_barcos, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_naval, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_mato, OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_ordem, OFICINA_acervo_cidade_porto
from OFICINA_natureza import pedregulho
import OFICINA_acervo_tundra_trabalho as neve
import OFICINA_acervo_forma as fm
from OFICINA_acervo_mecanica import amarra_barco, polia, correia, eixo_de, mancal, lenho, barrote, chanfro, torneado, cordel

for modulo_ in (neve, OFICINA_acervo_barcos, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_naval, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_mato, OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_ordem, OFICINA_acervo_cidade_porto):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

tabuado_('tabua_escura', ('WoodDark', 'PlankDark', 'WoodDark'), 'PlankLight')
tabuado_('tabua_mar', ('AirlinerTeal', 'LabTeal', 'AirlinerTeal'), 'PlasterWhite')
tabuado_('tabua_ambar', ('PlasterOchre', 'PlasterOchre', 'MechaYellow'), 'PlasterWhite')
pinheiro_ = 'tt_pinheiro'


def nova(nome, titulo):
    o = Obra(nome, 'TUNDRA/', titulo)

    def acende(chance=1.0):
        certo = types.SimpleNamespace(random=lambda: 0.0, choice=lambda q: 'TorchGlow', uniform=lambda a, c: (a + c) / 2)
        antes, OFICINA.random = OFICINA.random, types.SimpleNamespace(Random=lambda *_: certo)
        try: Obra.janelas_da_noite(o, 1.0)
        finally: OFICINA.random = antes
    o.janelas_da_noite = acende
    return o


def neveTeto(c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.55, esp=0.26, folga=0.12, semente=1, sem=None):
    t = c.te
    X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
    sobe = h / ((Z1 - Z0 if eixo == 'x' else X1 - X0) / 2)
    if eixo == 'x': q = (X0 - beiral + 0.04, X1 + beiral - 0.04, Z0 - beiral, Z1 + beiral)
    else: q = (X0 - beiral, X1 + beiral, Z0 - beiral + 0.04, Z1 + beiral - 0.04)

    def faz(b):
        with fm.dentro(b) as p:
            neve.neveDuasAguas(p, *q, y - beiral * sobe + folga, h + beiral * sobe, eixo, esp, 0.06, semente)
            yy = y - beiral * sobe - 0.02
            if eixo == 'x': beiras = [((q[0] + 0.2, yy, zz), (q[1] - 0.2, yy, zz)) for zz in (Z0 - beiral + 0.02, Z1 + beiral - 0.02)]
            else: beiras = [((xx, yy, q[2] + 0.2), (xx, yy, q[3] - 0.2)) for xx in (X0 - beiral + 0.02, X1 + beiral - 0.02)]
            for i, (a, d) in enumerate(beiras): neve.pingentes(p, a, d, round(math.dist(a, d) * 1.7), 0.55, semente + i, pula=sem if i else None)
    depois(c, faz)


def ripado(c, caixa, topo, cor='TimberRedDark', base=1.02, passo=0.92, lados='nslo', cume=None):
    X0, X1, Z0, Z1 = caixa

    def faz(b):
        for lado in lados:
            eixo = lado in 'ns'
            a, d = (X0, X1) if eixo else (Z0, Z1)
            borda = {'n': Z1, 's': Z0, 'l': X1, 'o': X0}[lado]
            n = round((d - a) / passo)
            for i in range(1, n):
                u = a + (d - a) * i / n
                alto = topo if eixo or cume is None else topo + cume * (1 - abs(u - (a + d) / 2) / ((d - a) / 2)) - 0.14
                cortes = []
                for f in c.furadas:
                    x, z, _ = f['frente']
                    if abs((z if eixo else x) - borda) > 0.25 or abs((x if eixo else z) - u) > f['w'] / 2 + 0.3: continue
                    cortes.append((f['lo'] - 0.34, f['hi'] + 0.34))
                y = base
                for p, q in sorted(cortes) + [(alto, alto)]:
                    p = min(p, alto)
                    if p - y > 0.25:
                        if eixo: b.k.tijolo(u - 0.035, y, min(borda, borda + (0.045 if lado == 'n' else -0.045)), u + 0.035, p, max(borda, borda + (0.045 if lado == 'n' else -0.045)), cor)
                        else: b.k.tijolo(min(borda, borda + (0.045 if lado == 'l' else -0.045)), y, u - 0.035, max(borda, borda + (0.045 if lado == 'l' else -0.045)), p, u + 0.035, cor)
                    y = max(y, q)
    depois(c, faz)


def chamine(c, x, z, y0, y1, r=0.13, cor='MetalDark'):
    def faz(b):
        with fm.dentro(b) as p:
            p.torno([(r, y0), (r, y1), (r * 0.8, y1 + 0.01)], cor, 14, (x, 0, z))
            p.torno([(r, y1 - 0.02), (r * 1.7, y1 + 0.12), (r * 1.7, y1 + 0.16), (0.01, y1 + 0.36)], cor, 14, (x, 0, z))
            p.torno([(r, y0 + 0.02), (r * 1.6, y0 + 0.05), (r * 1.6, y0 + 0.12), (r, y0 + 0.2)], 'SteelGrayDark', 14, (x, 0, z), tampas=(False, False))
            neve.monteNeve(p, x, y1 + 0.24, z, r * 1.6, r * 1.6, 0.16, 3, 10)
        b.casco([(x + sx * r, y, z + sz * r) for sx in (-1, 1) for sz in (-1, 1) for y in (y0, y1)])
        b.marca('fumaca', '', x, y1 + 0.5, z, 0, 0.35, 5)
    depois(c, faz)


def montes(o, *lugares, y=None):
    def faz():
        for i, (x, z, rx, rz, h) in enumerate(lugares): neve.monteNeve(bloco('neve_%d_%d' % (round(x / 20), round(z / 20))), x, (o.terreno(x, z) if y is None else y) - 0.02, z, rx, rz, h, i + 1)
    o.depois.append(faz)


def capas(o, *lugares):
    def faz():
        for i, (x, y, z, yaw, w, d, esp) in enumerate(lugares):
            b = bloco('neve_%d_%d' % (round(x / 20), round(z / 20)))
            with b.frame(x, y, z, yaw): neve.neveChapa(b, -w / 2, w / 2, -d / 2, d / 2, 0, esp, min(0.4, w * 0.3), 0.9, i + 1)
    o.depois.append(faz)


def pilhaNevada(o, x, z, yaw, semente=0):
    o.poe('ic_pilha_toras', x, z, yaw, semente=semente)

    def faz():
        b = bloco('neve_%d_%d' % (round(x / 20), round(z / 20)))
        with b.frame(x, o.terreno(x, z), z, yaw): neve.capaNeve(b, lambda u, v: (-0.78 + 1.56 * v, 1.98 - abs(v - 0.5) * 0.12, -2.45 + 4.9 * u), 4.9, 1.56, 0.26, 0.36, 0.9, semente + 3)
    o.depois.append(faz)


def tocos(o, pontos):
    def faz():
        rng = random.Random(12)
        for x, z in pontos:
            b = bloco('tocos_%d_%d' % (round(x / 24), round(z / 24)))
            r, h, y = rng.uniform(0.28, 0.46), rng.uniform(0.35, 0.65), o.terreno(x, z)
            with fm.dentro(b) as p:
                p.torno([(r * 1.5, -0.25), (r * 1.12, h * 0.35), (r, h), (r * 0.6, h + 0.015), (0.01, h + 0.02)], lambda a, k: 'BarkDark' if a < 2 else 'LogEnd', 11, (x, y, z), liso=False)
                neve.monteNeve(p, x + r * 0.12, y + h, z, r * 0.8, r * 0.75, 0.16, round(x), 11)
            b.casco([(x + math.cos(math.tau * i / 6) * r, y + v, z + math.sin(math.tau * i / 6) * r) for i in range(6) for v in (0, h)])
    o.depois.append(faz)


def calha(o, a, c, w=1.15, apoios=5):
    a, c = Vector(a), Vector(c)
    d = c - a
    yaw = math.degrees(math.atan2(d.x, d.z))
    L, cai = math.hypot(d.x, d.z), d.y

    def faz():
        b = bloco('calha')
        with b.frame(a.x, 0, a.z, yaw):
            alto = lambda t: a.y + cai * t / L
            with fm.dentro(b) as p:
                n = round(L / 2.2)
                for i in range(n):
                    t0, t1 = L * i / n, L * (i + 1) / n - 0.012
                    for k in range(4): barrote(p, (-w / 2 + (k + 0.5) * w / 4, alto(t0), t0), (-w / 2 + (k + 0.5) * w / 4, alto(t1), t1), w / 4 - 0.012, 0.07, ('PlankDark', 'WoodDark', 'PlankDark')[(i + k) % 3])
                    for s in (-1, 1):
                        for k in range(2): barrote(p, (s * (w / 2 + 0.035), alto(t0) + 0.14 + k * 0.23, t0), (s * (w / 2 + 0.035), alto(t1) + 0.14 + k * 0.23, t1), 0.07, 0.215, ('WoodDark', 'PlankDark')[(i + k) % 2])
                    m = (t0 + t1) / 2
                    barrote(p, (-w / 2 - 0.2, alto(m) - 0.1, m), (w / 2 + 0.2, alto(m) - 0.1, m), 0.12, 0.14, 'BarkDark')
                    for s in (-1, 1): barrote(p, (s * (w / 2 + 0.13), alto(m) - 0.16, m), (s * (w / 2 + 0.13), alto(m) + 0.5, m), 0.09, 0.1, 'BarkDark')
                neve.capaNeve(p, lambda u, v: (-w / 2 + 0.03 + (w - 0.06) * v, alto(0.1 + (L - 0.2) * u) + 0.036, 0.1 + (L - 0.2) * u), L, w - 0.06, 0.07, 0.14, 1.6, 5, cor='GlacierIce', sob='GlacierBlue', onda=0.5)
                for s in (-1, 1): neve.capaNeve(p, lambda u, v: (s * (w / 2 + 0.035) - 0.07 + 0.14 * v, alto(0.05 + (L - 0.1) * u) + 0.47, 0.05 + (L - 0.1) * u), L, 0.14, 0.1, 0.07, 1.4, 6 + s)
                for i in range(apoios):
                    t = L * (i + 0.6) / apoios
                    h = alto(t) - 0.17
                    if h < 0.5: continue
                    abre = 0.45 + h * 0.13
                    for s in (-1, 1): p.cano([(s * (w / 2 + abre * 0.75), -0.3, t), (s * (w / 2 - 0.05), h, t)], 0.13, 'BarkDark', 9)
                    barrote(p, (-w / 2 - 0.3, h, t), (w / 2 + 0.3, h, t), 0.2, 0.2, 'WoodDark')
                    for q in range(1, int(h / 2.2) + 1):
                        y = h * q / (int(h / 2.2) + 1)
                        x = w / 2 + abre * 0.75 * (1 - y / h)
                        barrote(p, (-x - 0.1, y, t + 0.12), (x + 0.1, y, t + 0.12), 0.09, 0.16, 'PlankDark')
                    if h > 2: barrote(p, (-w / 2 - abre * 0.65, 0.4, t - 0.1), (w / 2, h - 0.2, t - 0.1), 0.07, 0.15, 'PlankDark')
                t2 = max(0.0, (2.35 - a.y) * L / cai)
                p.aneis([[(-w / 2 + 0.02, -0.2, t), (w / 2 - 0.02, -0.2, t), (w / 2 - 0.02, alto(t) - 0.06, t), (-w / 2 + 0.02, alto(t) - 0.06, t)] for t in (t2, L - 0.02)], 'PlankDark')
                for q in range(6): barrote(p, (-w / 2, 0.02, t2 + (L - 0.15 - t2) * q / 5 + 0.05), (-w / 2, alto(t2 + (L - 0.15 - t2) * q / 5) - 0.1, t2 + (L - 0.15 - t2) * q / 5 + 0.05), 0.08, 0.1, 'WoodDark'), barrote(p, (w / 2, 0.02, t2 + (L - 0.15 - t2) * q / 5 + 0.05), (w / 2, alto(t2 + (L - 0.15 - t2) * q / 5) - 0.1, t2 + (L - 0.15 - t2) * q / 5 + 0.05), 0.08, 0.1, 'WoodDark')
                for t, r in ((L * 0.16, 0.3), (L * 0.55, 0.26), (L * 0.86, 0.29)): lenho(p, (0.03, alto(t - 1.6) + r + 0.12, t - 1.6), (-0.02, alto(t + 1.6) + r + 0.12, t + 1.6), r, 'BarkDark', r * 0.9, 12, seed=round(t))
            for i in range(apoios):
                t = L * (i + 0.6) / apoios
                h = alto(t) - 0.17
                if h < 0.5: continue
                for s in (-1, 1): b.casco([(s * (w / 2 + (0.45 + h * 0.13) * 0.75 * (1 - y / h)) + dx, y, t + dz) for y in (-0.2, h) for dx in (-0.12, 0.12) for dz in (-0.12, 0.12)])
            t2 = max(0.0, (2.35 - a.y) * L / cai)
            b.casco([(x, y, t) for t in (t2, L) for x in (-w / 2, w / 2) for y in (-0.2, alto(t))])
            n = round(L / 4)
            for i in range(n):
                t0, t1 = L * i / n, L * (i + 1) / n
                b.casco([(x, alto(t) + h, t) for t in (t0, t1) for x in (-w / 2, w / 2) for h in (-0.1, 0.08)])
                for s in (-1, 1): b.casco([(s * w / 2 + dx, alto(t) + h, t) for t in (t0, t1) for dx in (-0.04, 0.1) for h in (-0.1, 0.5)])
    o.depois.append(faz)


def serra(o):
    c = o.corpo('serra', 6, -9, 0, fora=[(1.0, 'campo_pedra'), (None, 'tabua_vermelha')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    g = c.sala('serra', -11, 6.6, -7, 7, 0.2, 6.0, piso='cimento', parede='tabua_clara', cobre=0)
    cal = c.sala('caldeira', 7.0, 15.4, -7, 2.0, 0.2, 3.7, piso='cimento', parede='campo_tijolo', teto='PlankDark', vigas='x', cobre=0.3)
    fer = c.sala('ferramentaria', 7.0, 15.4, 2.4, 7, 0.2, 3.7, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='z', cobre=0.3)
    c.soco(-11, 15.4, -7, 7, y1=0.18, sai=0.06)
    c.abre('serra', 'fora', 'o', 0.0, 6.0, 4.6, 'portao')
    c.abre('serra', 'fora', 'n', -5.0, 5.0, 4.4, 'portao')
    c.abre('serra', 'fora', 's', -5.4, 4.8, 4.4, 'portao')
    for x in (1.0, 4.4): c.janela('serra', 'n', x, 2.2, 1.7, 1.3)
    for x in (0.6, 4.2): c.janela('serra', 's', x, 2.2, 1.7, 1.3)
    for x in (1.0, 4.4): c.janela('serra', 'n', x, 2.2, 0.9, 4.4)
    for x in (0.6, 4.2): c.janela('serra', 's', x, 2.2, 0.9, 4.4)
    c.porta('serra', 'caldeira', 'l', -4.6, 2.0, 2.7)
    c.porta('serra', 'ferramentaria', 'l', 4.8, 1.8, 2.6)
    c.porta('caldeira', 'fora', 's', 9.0, 2.0, 2.7)
    c.porta('ferramentaria', 'fora', 'n', 9.4, 1.5, 2.5)
    c.porta('caldeira', 'ferramentaria', 'n', 13.6, 1.3, 2.5)
    c.janela('caldeira', 'l', -0.2, 1.8, 1.5, 1.2)
    c.janela('caldeira', 's', 11.6, 1.4, 1.4, 1.3)
    c.janela('ferramentaria', 'l', 4.7, 2.0, 1.5, 1.1)
    c.janela('ferramentaria', 'n', 11.8, 1.9, 1.5, 1.1)
    c.telhado(-11, 6.6, -7, 7, 6.2, 4.6, 'x', 'taubilha', 0.6, tesouras=4.2)
    c.telhado(7.62, 15.4, -7, 7, 4.2, 3.0, 'x', 'taubilha', 0.6)
    neveTeto(c, -11, 6.6, -7, 7, 6.2, 4.6, 'x', 0.6, 0.34, semente=2)
    neveTeto(c, 7.75, 15.4, -7, 7, 4.2, 3.0, 'x', 0.6, 0.3, semente=5)
    pinta_portas(c, 'WoodDark', 'PlankDark')
    xs, zs = 0.2, 1.62
    for x in (-7.2, -4.2): g.poe('ic_trilho_serra', x, zs - 1.62, 90)
    g.poe('ic_serra_fita', xs, zs, 90)
    g.poe('ic_carrinho_tora', -5.8, zs - 1.62, 90, livre='carrinho em cima do trilho da serra')
    g.poe('ic_esteira', 3.7, zs - 1.3, 90, semente=1)
    g.poe('ic_tabuas_pilha', 4.6, -4.2, 0)
    g.poe('ic_tabuas_pilha', 2.4, -4.4, 0, semente=1)
    g.poe('ic_serra_circular', -0.8, -4.6, 0)
    g.poe('ic_serragem', -0.6, 5.0, 0)
    g.poe('ic_serragem', -9.6, -5.4, 30, semente=1)
    g.poe('ic_tabuas_pilha', -9.7, 5.1, 0, semente=2)
    g.poe('tambor', 5.9, 6.3)
    g.encosta('ic_laminas', 'l', 1.4, y=1.5)
    g.caixa_saque('ferramentas', 'l', -1.4)
    g.saque(-6.4, 3.4, 'Tools')
    g.saque(2.0, 5.0, 'Garage')
    g.posto(-3.4, 4.6, 180, 'convidado')
    cal.poe('tt_maquina_vapor', 10.4, -2.0, 180)
    cal.poe('caldeira', 14.1, -4.9, 0)
    cal.poe('ic_lenha', 14.8, 0.3, 90)
    cal.poe('ic_lenha', 7.8, 1.55, 0, semente=1)
    cal.caixa_saque('militar', 's', 11.6)
    cal.saque(12.4, 0.6, 'Tools')
    cal.luz(13.8, 1.0, -1.8, 'HotSpark', 7, 1.9)
    lustra(cal, ((8.0, -5.6), (12.4, 0.2)), 'com_pendente')
    fer.encosta('bancada_carpinteiro', 'l', 4.7)
    fer.encosta('ic_ferramentas_roca', 's', 9.2, y=0.5)
    fer.encosta('pesca_muamba', 'n', 14.3)
    lustra(fer, ((11.2, 4.7),), 'com_pendente')
    fer.caixa_saque('ferramentas', 's', 11.4)
    fer.saque(11.2, 5.0, 'Tools')

    def transmissao(b):
        with fm.dentro(b) as p:
            y, z, px = 3.05, zs - 0.32, 10.4 - 1.18
            eixo_de(p, (0, y, z), 'x', 0.05, xs - 0.95, px + 0.4, 'SteelGrayLight', 'k', 12)
            for x in (xs + 1.2, 6.2, 7.6, px + 0.3):
                torneado(p, [(0.05, -0.09), (0.13, -0.08), (0.13, 0.08), (0.05, 0.09)], 'DrillIron', (x, y, z), 'x', 14)
                topo = 3.9 if x > 7 else 6.4
                barrote(p, (x, y + 0.1, z), (x, topo, z), 0.12, 0.14, 'WoodDark')
            for x in (xs + 1.2, 6.2): barrote(p, (x, 6.3, -7.0), (x, 6.3, 7.0), 0.2, 0.24, 'WoodDark')
            polia(p, (px, y, z), 0.3, 0.22, 'DrillIron', 'x', 5, 0.05, None, 0.05, 0.1, 22)
            correia(p, (px, 1.32, -3.0), 0.47, (px, y, z), 0.31, 0.16, 'Leather', 'x', 0.012)
            polia(p, (xs - 0.55, y, z), 0.34, 0.2, 'DrillIron', 'x', 5, 0.05, None, 0.05, 0.1, 22)
            polia(p, (xs - 0.55, 1.26, z), 0.34, 0.2, 'DrillIron', 'x', 5, 0.05, None, 0.05, 0.4, 22)
            correia(p, (xs - 0.55, 1.26, z), 0.35, (xs - 0.55, y, z), 0.35, 0.15, 'Leather', 'x', 0.012)
            p.torno([(0.17, 3.7), (0.17, 2.7), (0.2, 2.68)], 'MetalDark', 14, (14.1, 0, -5.7), tampas=(True, True))
            for x in (-7.6, -2.4, 3.2):
                for zz in (-3.6, 3.8):
                    p.cano([(x, 6.3, zz), (x, 5.0, zz)], 0.014, 'MetalDark', 6)
                    p.torno([(0.02, 0.36), (0.06, 0.34), (0.1, 0.24), (0.36, 0.02), (0.38, 0.0), (0.35, 0.01), (0.09, 0.21), (0.02, 0.22)], 'PaintGreen', 18, (x, 4.7, zz))
                    p.torno([(0.02, -0.03), (0.09, 0.0), (0.11, 0.07), (0.06, 0.15), (0.04, 0.24)], 'Flash', 12, (x, 4.7, zz), em='g')
            for zz in (-3.6, 3.8): barrote(p, (-10.9, 6.34, zz), (6.5, 6.34, zz), 0.14, 0.18, 'WoodDark')
    depois(c, transmissao)
    for x, z in ((-7.6, 3.8), (-2.4, 3.8), (3.2, 3.8), (-7.6, -3.6), (3.2, -3.6)): g.luz(x, 4.2, z, 'TorchGlow', 12, 2.0)

    def chaminezona(b):
        x, z, h = 14.1, -8.75, 13.4
        with fm.dentro(b) as p:
            chanfro(p, x - 1.0, -0.4, z - 1.0, x + 1.0, 2.6, z + 1.0, 'Brick', 0.05)
            chanfro(p, x - 1.1, 2.55, z - 1.1, x + 1.1, 2.8, z + 1.1, 'Concrete', 0.03)
            p.torno([(0.86, 2.7), (0.6, h - 0.9), (0.74, h - 0.8), (0.74, h - 0.5), (0.68, h - 0.4), (0.68, h), (0.44, h), (0.44, h - 0.7), (0.02, h - 0.72)], 'Brick', 20, (x, 0, z), liso=False)
            for y in (5.0, 7.6, 10.2): p.torno([(0.86 - 0.26 * (y - 2.7) / (h - 3.6), y - 0.07), (0.9 - 0.26 * (y - 2.7) / (h - 3.6), y - 0.05), (0.9 - 0.26 * (y - 2.7) / (h - 3.6), y + 0.05), (0.86 - 0.26 * (y - 2.7) / (h - 3.6), y + 0.07)], 'SteelGrayDark', 20, (x, 0, z), tampas=(False, False))
            for s in range(4):
                with p.frame(x, 2.79, z, s * 90): neve.neveChapa(p, -1.08, 1.08, 0.82, 1.1, 0, 0.16, 0.13, 0.6, s)
        b.solido(x - 1.0, -0.4, z - 1.0, x + 1.0, 2.8, z + 1.0)
        b.casco([(x + math.cos(math.tau * i / 8) * r, y, z + math.sin(math.tau * i / 8) * r) for i in range(8) for y, r in ((2.7, 0.86), (h, 0.66))])
        b.marca('fumaca', '', x, h + 0.3, z, 0, 0.6, 10)
    depois(c, chaminezona)

    def fachadas(b):
        cor = 'PlasterCream'
        for x, z, y in ((-11.46, -7.46, 6.1), (-11.46, 7.46, 6.1), (6.9, 7.46, 6.1), (6.9, -7.46, 6.1), (15.86, 7.46, 4.1), (15.86, -7.46, 4.1)): b.k.tijolo(x - 0.13, 0.95, z - 0.13, x + 0.13, y, z + 0.13, cor)
        b.k.tijolo(-11.5, 6.12, -7.3, -11.4, 6.36, 7.3, cor)
        b.k.tijolo(15.8, 4.12, -7.3, 15.9, 4.32, 7.3, cor)
        with b.frame(-11.4, 0, 0, -90):
            b.k.tijolo(-1.15, 6.9, 0, 1.15, 9.0, 0.06, cor)
            b.k.tijolo(-1.0, 7.05, 0.05, 1.0, 8.85, 0.1, 'TimberRedDark')
            for p, q in (((-0.95, 7.1), (0.95, 8.8)), ((0.95, 7.1), (-0.95, 8.8))): b.k.viga((p[0], p[1], 0.12), (q[0], q[1], 0.12), 0.14, 0.05, cor, 0)
            b.k.tijolo(-0.12, 9.3, -0.1, 0.12, 9.55, 1.5, 'WoodDark')
            with fm.dentro(b) as p:
                polia(p, (0, 9.12, 1.3), 0.16, 0.08, 'DrillIron', 'x', 4)
                p.cano([(0, 9.3, 1.3), (0, 9.12, 1.3)], 0.03, 'MetalDark', 7)
                p.cano([(0, 8.98, 1.3), (0, 7.6, 1.3)], 0.018, 'Rope', 6)
                p.cano([(0, 7.62, 1.3), (0, 7.45, 1.3), (0.1, 7.36, 1.3), (0.16, 7.46, 1.3)], 0.025, 'Rust', 7, 0.04)
        with b.frame(15.8, 0, 2.4, 90): escrita(b, 'GEADA', 0, 5.3, 0.03, 0, 0.9, cor, 'k', 3.4)
        with fm.dentro(b) as p:
            for x in (-11.2, 6.4):
                for z in (-7.46, 7.46): p.cano([(x, 6.12, z), (x, 0.22, z), (x, 0.06, z + math.copysign(0.24, z))], 0.07, 'CopperWorn', 9, 0.08)
    depois(c, fachadas)
    ripado(c, (-11.4, 7.0, -7.4, 7.4), 6.02, lados='ns')
    ripado(c, (-11.4, 7.0, -7.4, 7.4), 6.1, lados='o')
    ripado(c, (7.0, 15.8, -7.4, 7.4), 4.0, lados='ns')
    ripado(c, (7.0, 15.8, -7.4, 7.4), 4.1, lados='l')
    for z in (-3.9, -2.2): o.poe('pilha_lenha', 22.2, -9 + z, 90, semente=round(z) % 3)
    for z in (-3.9, -2.2): capas(o, (22.2, 1.02, -9 + z, 90, 1.5, 0.5, 0.16))
    letreiro(c, 'SERRARIA GEADA', -5.0, 5.3, 7.4, 0, 6.4, 0.72, 'TimberRedDark', 'PlasterCream', moldura='WoodDark')
    arandela(c, 9.4 - 1.4, 2.9, 7.4, 0, 9)
    arandela(c, 9.0 + 1.6, 2.9, -7.4, 180, 9)
    o.vistas += [('serra', (-4.0, 2.4, -3.2), (6.6, 2.0, -9), 15), ('caldeira', (14.2, 2.0, -8.0), (18.5, 1.4, -13), 15), ('serra_volta', (11.8, 2.4, -14.6), (3, 2.4, -6), 15)]
    return c


def capataz(o):
    c = o.corpo('capataz', -19.6, 15.4, 120, fora=[(0.75, 'campo_pedra'), (None, 'tabua_escura')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    s = c.sala('sala', -4.6, 1.4, -3.0, 3.0, 0.2, 3.0, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='z', cobre=1.1)
    q = c.sala('quarto', 1.8, 5.2, -3.0, 3.0, 0.2, 3.0, piso='tabuao', parede='duas_vinho', teto='PlankDark', vigas='x', cobre=1.1)
    v = c.sala('vestibulo', -3.0, 0.2, 3.4, 5.6, 0.2, 2.6, piso='tabuao', parede='tabua_clara', teto='PlankDark', cobre=0.15)
    c.soco(-4.6, 5.2, -3.0, 3.0, y1=0.5, sai=0.05)
    c.porta('sala', 'vestibulo', 'n', -1.4, 1.3, 2.4)
    c.porta('vestibulo', 'fora', 'n', -1.4, 1.3, 2.4)
    c.porta('sala', 'quarto', 'l', 1.6, 1.25, 2.4)
    c.janela('sala', 'o', 0.0, 2.0, 1.4, 1.0)
    c.janela('sala', 's', -2.8, 1.8, 1.4, 1.0)
    c.janela('quarto', 'n', 4.1, 1.5, 1.4, 1.0)
    c.janela('quarto', 'l', 0.0, 1.6, 1.4, 1.0)
    c.janela('vestibulo', 'l', 4.5, 0.9, 1.1, 1.1)
    c.telhado(-4.6, 5.2, -3.0, 3.0, 4.3, 2.9, 'x', 'taubilha', 0.55)
    c.telhado(-3.0, 0.2, 3.4, 5.6, 2.95, 0.7, 'z', 'taubilha', 0.35, abas=(True, True))
    neveTeto(c, -4.6, 5.2, -3.0, 3.0, 4.3, 2.9, 'x', 0.55, 0.32, semente=8, sem=(-3.9, 1.1))
    neveTeto(c, -3.0, 0.2, 4.25, 5.6, 2.95, 0.7, 'z', 0.35, 0.16, semente=9)
    pinta_portas(c, 'TimberRed', 'PlankLight')
    m = s.poe('escrivaninha', -3.6, 1.2, 90)
    s.poe('cadeira_simples', -2.7, 1.2, -90)
    posta(o, m, (('livro_aberto', 0.1, 0.1),))
    s.poe('tt_salamandra', 0.75, -2.35, 0, livre='o cano sobe ate o forro')
    s.encosta('pia_cozinha', 's', -4.6 + 0.9)
    m = s.poe('mesa_redonda', -2.0, -1.0)
    s.poe('banqueta', -2.0, -0.05, 180)
    s.poe('banqueta', -1.0, -1.0, -90)
    posta(o, m, (('caneca', 0.2, 0.2), ('garrafas', -0.2, -0.1)))
    s.encosta('com_quadro', 'l', -0.6, y=1.5, semente=1)
    lustra(s, ((-1.6, 0.4),), 'com_pendente')
    s.saque(-0.6, 1.6, 'Office')
    v.encosta('cabide', 'o', 5.0)
    v.encosta('lanterna_parede', 'l', 3.75, y=1.7)
    q.canto('cama_solteiro_cidade', 'sl', 's', semente=1)
    q.encosta('guarda_roupa', 's', 2.8)
    lustra(q, ((3.4, 0.4),), 'com_pendente')
    q.caixa_saque('roupas', 'l', 2.4)
    q.saque(3.0, 0.6, 'Bedroom')
    chamine(c, 0.75, -2.35, 4.4, 7.2)
    letreiro(c, 'CAPATAZ', -1.4, 2.98, 6.0, 0, 1.7, 0.3, 'WoodDark', 'PlasterCream', luz=False)
    arandela(c, -0.2, 2.1, 6.0, 0, 7, 1.0)
    return c


def estaleiro(o):
    c = o.corpo('estaleiro', -19.6, -20.4, 0, fora='tabua_escura', te=0.3, alto=True, moderno=True, madeira=True)
    y1, y2 = 3.8, 7.4
    c.sala('pe', -2.9, 2.9, -3.0, 3.0, 0.2, ceu=True, piso='tabuao', fundo=0.8)
    c.sala('meio', -2.9, 2.9, -3.0, 3.0, y1, ceu=True, piso='tabuao', laje=0.2)
    t = c.sala('alto', -2.9, 6.2, -3.0, 3.0, y2, ceu=True, piso='tabuao', laje=0.2)
    c.escada('pe', 'meio', 0.92, 1.9, 's', 1.6, 'U', 'madeira', 'd', 'madeira')
    c.escada('meio', 'alto', 0.92, 1.9, 's', 1.6, 'U', 'madeira', 'd', 'madeira')
    c.guardas.append(('madeira', [[(-2.85, y1, -2.95), (-2.85, y1, 2.95), (2.85, y1, 2.95), (2.85, y1, -2.95), (-2.85, y1, -2.95)]]))
    c.guardas.append(('madeira', [[(6.15, y2, 0.85), (6.15, y2, 2.95), (-2.85, y2, 2.95), (-2.85, y2, -2.95), (6.15, y2, -2.95), (6.15, y2, -0.85)]]))

    def estrutura(b):
        with fm.dentro(b) as p:
            pes = [(x, z) for x in (-2.95, 2.95, 6.05) for z in (-3.05, 3.05)]
            for x, z in pes:
                topo = 10.1 if x != 2.95 else y2 - 0.3
                barrote(p, (x, -0.5, z), (x, topo, z), 0.28, 0.28, 'BarkDark', 0.02)
                chanfro(p, x - 0.42, -0.5, z - 0.42, x + 0.42, 0.34, z + 0.42, 'StoneBlockDark', 0.04)
            for z in (-3.05, 3.05):
                for y in (y1 - 0.3, y2 - 0.3): barrote(p, (-3.2, y, z), ((6.3 if y > 5 else 3.2), y, z), 0.2, 0.24, 'WoodDark')
                barrote(p, (2.95, 4.9, z), (6.05, y2 - 0.5, z), 0.16, 0.18, 'WoodDark')
                barrote(p, (-3.1, 9.98, z), (6.2, 9.98, z), 0.2, 0.22, 'WoodDark')
            for x in (-2.95, 2.95, 6.05):
                for y in (y1 - 0.3, y2 - 0.3):
                    if x > 3 and y < 5: continue
                    barrote(p, (x, y, -3.2), (x, y, 3.2), 0.2, 0.24, 'WoodDark')
            for z in (-3.05, 3.05): barrote(p, (-2.95, 0.4, z), (-1.75, y1 - 0.5, z), 0.12, 0.16, 'PlankDark')
            for y in (0.5,): barrote(p, (-3.0, y, -3.0), (-3.0, y + 2.9, 3.0), 0.12, 0.16, 'PlankDark')
        for x, z in pes: b.solido(x - 0.15, -0.5, z - 0.15, x + 0.15, 10.2, z + 0.15)
        for s in (-1, 1): agua(b, *((( -3.6, 9.95, s * 3.75), (6.7, 9.95, s * 3.75), (6.7, 11.9, 0), (-3.6, 11.9, 0)) if s > 0 else ((6.7, 9.95, s * 3.75), (-3.6, 9.95, s * 3.75), (-3.6, 11.9, 0), (6.7, 11.9, 0))), 'taubilha', seed=30 + s, forro='forro')
        with fm.dentro(b) as p:
            neve.neveDuasAguas(p, -3.6, 6.7, -3.75, 3.75, 9.93, 1.95, 'x', 0.32, 0.08, 7)
            for x in (-2.95, 1.6, 6.05):
                for s in (-1, 1): barrote(p, (x, 10.08, s * 3.1), (x, 11.66, 0), 0.14, 0.16, 'WoodDark')
                barrote(p, (x, 10.1, 0), (x, 11.68, 0), 0.14, 0.14, 'WoodDark')
                barrote(p, (x, 10.04, -3.05), (x, 10.04, 3.05), 0.14, 0.18, 'WoodDark')
    depois(c, estrutura)
    t.caixa_saque('ferramentas', 'n', 4.4)
    t.poe('caixote', 5.5, -2.3, 10)
    t.saque(3.6, -1.6, 'Tools')
    t.posto(4.4, 1.0, 90, 'convidado', 6)
    o.luzes.append((c, 1.6, y2 + 2.3, 0, 'TorchGlow', 10, 1.8))
    depois(c, lambda b: desenha(b, 'lampiao', 5.4, y2, 2.5, 0))
    depois(c, lambda b: [desenha(b, 'lanterna_teto', -2.3, y - 0.2, 2.3, 0) for y in (y1, y2)])
    for y in (y1, y2): o.luzes.append((c, -2.2, y - 1.2, 2.2, 'TorchGlow', 8, 1.5))
    o.vistas += [('do_alto', (-16.2, y2 + 1.7, -20.6), (4, 1, -14), 17), ('estaleiro', (-9, 1.8, -29), (-19, 5, -20.5))]


def patioSerra(o):
    estradaFria(o, [(0, 33), (0, 24), (-1, 15), (-3, 7)], 6.0, semente=31)
    chao_batido(o, [(-27, 6), (-27, -15), (-14, -15.5), (-14, -18), (0, -18.2), (0, -17.0), (-5.8, -16.9), (-5.8, -1.0), (22.0, -1.0), (22, 5), (10, 13), (4, 19), (-6, 19), (-9, 9)], cor='Gravel', semente=32)
    o.poe('tt_portico', -20.4, -6.4, 0)

    def trilhos():
        b = bloco('trilhos')
        with fm.dentro(b) as p:
            for s in (-1, 1):
                x = -20.4 + s * 6.5
                for k in range(15): chanfro(p, x - 0.55, 0.0, -15.6 + k * 1.3, x + 0.55, 0.1, -15.34 + k * 1.3, 'WoodDark', 0.012)
                p.prisma([(x - 0.09, 0.09), (x + 0.09, 0.09), (x + 0.03, 0.12), (x + 0.045, 0.15), (x - 0.045, 0.15), (x - 0.03, 0.12)], 'z', -15.8, 3.1, 'Rust')
                for z in (-15.7, 3.0): chanfro(p, x - 0.2, 0.1, z - 0.12, x + 0.2, 0.62, z + 0.12, 'HullRed', 0.03)
        for s in (-1, 1): b.solido(-20.4 + s * 6.5 - 0.5, 0, -15.8, -20.4 + s * 6.5 + 0.5, 0.12, 3.1)
    o.depois.append(trilhos)
    for x, z, i in ((-23.6, -12.0, 0), (-23.6, -2.4, 1), (-19.6, -12.0, 2), (-19.2, 0.4, 0)): pilhaNevada(o, x, z, 0, i)
    o.poe('ic_toras_baixas', -9.6, 4.6, 70, semente=1)
    o.poe('ic_caminhao_toras', 7.4, 6.0, -72)
    o.poe('serra_tronco', -8.4, 14.4, 30)
    o.poe('ic_serragem', -10.0, 12.6, 0)
    for x, z, i in ((24.6, 1.6, 0), (24.8, -3.0, 1)):
        o.poe('ic_tabuas_pilha', x, z, 0, semente=i)
        capas(o, (x, (1.13, 0.73)[i], z, 0, 1.42, 3.2, 0.2))
    calha(o, (-13.35, 7.45, -20.4), (1.4, 1.1, -21.6))

    def batente():
        b = bloco('batente')
        with fm.dentro(b) as p:
            for z in (-23.0, -20.2):
                barrote(p, (3.4, -0.5, z), (3.4, 1.7, z), 0.3, 0.3, 'BarkDark', 0.02)
                barrote(p, (4.4, -0.2, z), (3.45, 1.4, z), 0.2, 0.2, 'BarkDark', 0.02)
            for y in (0.7, 1.25): barrote(p, (3.2, y, -23.3), (3.2, y, -19.9), 0.2, 0.34, 'WoodDark', 0.02)
            for k, (x, z, y) in enumerate(((2.0, -21.6, 0.34), (2.66, -21.6, 0.34), (2.36, -21.5, 0.92))): lenho(p, (x, y, z - 1.9), (x, y, z + 1.9), 0.33, 'BarkDark', 0.31, 12, seed=20 + k)
            neve.neveViga(p, (3.2, 1.41, -23.2), (3.2, 1.41, -20.0), 0.26, 0.1, 3)
        b.solido(1.65, 0, -23.5, 3.0, 0.9, -19.7)
        b.solido(3.0, 0, -23.3, 3.6, 1.6, -19.9)
    o.depois.append(batente)
    for x, z, g in ((4.4, 21, 180), (-12.6, 10.4, 0), (-10.6, -17.6, 0), (15.4, 1.8, 0)): o.poe('lanterna_poste', x, z, g)
    pinheiros(o, (9, 27), (15.6, 21), (21.6, 15), (28, 7), (29.6, -6), (26.4, -17), (4, -30.4), (-8, -29.6), (-30.4, -6), (-30.2, 3), (-22.6, 23.4), (-11.4, 27.6), (18.4, 8.6), (-31, -13), raio=31.4)
    tocos(o, ((-6.6, 25.6), (6.6, 25), (12.6, 17.4), (17.6, 13), (25.4, 10.8), (28.6, 0.6), (24.6, -21.6), (9.4, -26.4), (-2.4, -27), (-15.6, 22.4), (-27.6, 17.4)))
    montes(o, (4.2, 29, 1.0, 2.6, 0.7), (-4.2, 28.6, 1.1, 3.0, 0.8), (-11.6, 20.4, 2.0, 1.2, 0.8), (22.8, 7.6, 2.4, 1.4, 0.9), (-29, -9, 1.3, 2.6, 0.9), (17.6, -20.4, 2.2, 1.2, 0.8), (-6, -25.6, 2.6, 1.3, 0.8), (13.4, 13.6, 2.0, 1.2, 0.7))
    veiculo(o, 'trator', 14.6, 1.6, 250)
    placas_no_poste(o, 4.6, 30.6, -8, (('SERRARIA GEADA', 'TimberRedDark', 'EyeWhite', 0), ('TORA NÃO TEM FREIO', 'BlossomYellow', 'Black', 4)))
    o.posto(-15.0, -10.0, 0, 'bicho')
    o.posto(-26.0, 7.6, 90, 'bicho')
    o.posto(-2.0, 21.4, 0, 'convidado')
    o.posto(8.0, -21.4, 0, 'bicho')
    o.ponto(None, 'saque', 'Tools', -16.2, 0, -6.4, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Hunting', -8.6, 0, -24.4, 0, 0.6, 0)
    o.caixa(None, 'vila', -16.6, -14.0, 0)


def serraria_neve():
    o = nova('serraria_neve', 'Serraria')
    serra(o)
    capataz(o)
    estaleiro(o)
    patioSerra(o)
    sitio(o, 'nivelado', 34, 12)
    portao(o, 0, 33, 0, 6)
    ronda(o, (0, 0, 29), (0, 0, 21), (-3, 0, 12), (-9, 0, 1), (-10, 0, -9), (6, 0, 3))
    o.vistas += [('chegada', (1, 1.8, 40), (0, 4, -4)), ('aerea', (-18, 26, 38), (-3, 0, -5), 24), ('patio', (-9, 1.8, 7), (-22, 3, -8)), ('longe', (44, 7, 40), (2, 5, -8), 28)]
    o.termina()


def pinheiros(o, *pontos, raio=18.4):
    for i, (x, z, *q) in enumerate(pontos):
        k = min(1.0, raio / math.hypot(x, z))
        x, z = x * k, z * k
        o.poe(pinheiro_, x, z, i * 67 % 360, semente=q[0] if q else i % 3)


def estradaFria(o, pts, w, semente=1, solta=(), piso='estrada_terra'): return chao_de(o).rua(pts, w, piso, curva=8.0, raio=3.0, solta=solta, nome='estrada_%d' % semente, tons=('Gravel',))


def torreNeve(o):
    c = o.corpo('torre', 0, -3, 0, fora=[(8.4, 'campo_pedra'), (None, 'tabua_escura')], te=0.55, moderno=True, cor_soco='StoneBlockDark')
    m, k = 3.8, 3.4
    y1, y2, y3 = 4.5, 8.6, 12.5
    ab = c.sala('abrigo', -m, m, -k, k, 0.2, 3.8, piso='laje', parede='campo_pedra', teto='PlankDark', vigas='x', cobre=0.4)
    dep = c.sala('deposito', -m, m, -k, k, y1, 3.6, piso='tabuao', parede='campo_pedra', teto='PlankDark', vigas='x', cobre=0.4)
    rad = c.sala('radio', -m, m, -k, k, y2, 3.4, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='x', cobre=0.4)
    mir = c.sala('mirante', -4.6, 4.6, -4.4, 4.4, y3, 2.9, piso='tabuao', parede='tabua_clara', teto='PlankLight', cobre=0.3, laje=0.4)
    ves = c.sala('vestibulo', -3.2, -0.6, 3.95, 6.1, 0.2, 2.6, piso='laje', parede='tabua_clara', teto='PlankDark', cobre=0.2)
    X, Zn, Zs = 7.0, 8.0, -6.6
    for nome, q in (('var_n', (-X, X, 4.95, Zn)), ('var_s', (-X, X, Zs, -4.95)), ('var_l', (5.15, X, -4.95, 4.95)), ('var_o', (-X, -5.15, -4.95, 4.95))): c.sala(nome, *q, y3, ceu=True, piso='tabuao', laje=0.26)
    for a, d in (('abrigo', 'deposito'), ('deposito', 'radio'), ('radio', 'mirante')): c.escada(a, d, 2.98, 2.05, 's', 1.6, 'U', 'madeira', 'd', 'madeira')
    c.soco(-m, m, -k, k, y1=0.9, sai=0.1)
    for y_ in (4.2, 8.3): c.friso(-m, m, -k, k, y_)
    c.porta('abrigo', 'vestibulo', 'n', -1.9, 1.3, 2.4)
    c.porta('vestibulo', 'fora', 'n', -1.9, 1.3, 2.4)
    c.porta('mirante', 'var_n', 'n', -2.4, 1.3, 2.4)
    c.porta('mirante', 'var_o', 'o', -2.4, 1.3, 2.4)
    c.janela('abrigo', 'o', 1.3, 1.6, 1.4, 1.2)
    c.janela('abrigo', 's', -2.0, 1.4, 1.4, 1.2)
    c.janela('deposito', 'o', 0.0, 1.4, 1.4, 1.1)
    c.janela('deposito', 'n', -1.9, 1.4, 1.4, 1.1)
    for lado, u in (('o', 0.0), ('n', -1.9), ('s', -1.9)): c.janela('radio', lado, u, 1.8, 1.4, 1.0)
    c.janela('mirante', 'n', 1.4, 3.8, 1.5, 0.95)
    c.janela('mirante', 'l', 0.0, 4.4, 1.5, 0.95)
    c.janela('mirante', 'o', 1.4, 3.6, 1.5, 0.95)
    c.janela('mirante', 's', -0.6, 5.0, 1.5, 0.95)
    pinta_portas(c, 'TimberRed', 'PlankLight')
    e = 0.06
    c.guardas.append(('madeira', [[(-X + e, y3, Zs + e), (-X + e, y3, Zn - e), (X - e, y3, Zn - e), (X - e, y3, Zs + e), (-X + e, y3, Zs + e)]]))
    c.telhado(-3.2, -0.6, 3.95, 6.1, 3.0, 1.5, 'z', 'taubilha', 0.35)
    neveTeto(c, -3.2, -0.6, 4.2, 6.1, 3.0, 1.5, 'z', 0.35, 0.22, semente=4)
    ty, th = y3 + 3.2, 5.0

    def coroa(b):
        piramide(b, -X, X, Zs, Zn, ty, th, 'taubilha', 0.6, 0.0, 5, False)
        cx, cz, bx, bz = 0.0, (Zs + Zn) / 2, X + 0.6, (Zn - Zs) / 2 + 0.6
        yb, topo = ty - 0.6 * th / X + 0.27, ty + th + 0.3
        with fm.dentro(b) as p:
            for i, (a, d) in enumerate((((-1, 1), (1, 1)), ((1, 1), (1, -1)), ((1, -1), (-1, -1)), ((-1, -1), (-1, 1)))):
                A, D, T = Vector((cx + a[0] * bx, yb, cz + a[1] * bz)), Vector((cx + d[0] * bx, yb, cz + d[1] * bz)), Vector((cx, topo, cz))

                def base(u, v, A=A, D=D, T=T):
                    f = 0.02 + 0.92 * v
                    p0, p1 = A.lerp(T, f), D.lerp(T, f)
                    return p0.lerp(p1, 0.03 + 0.94 * u)
                neve.capaNeve(p, base, 2 * bx, math.hypot(bz, th), 0.42, 0.45, 1.4, 10 + i)
                neve.pingentes(p, A.lerp(D, 0.04) + Vector((0, -0.2, 0)), A.lerp(D, 0.96) + Vector((0, -0.2, 0)), 16, 0.55, 20 + i)
            neve.monteNeve(p, cx, topo - 0.02, cz, 0.6, 0.6, 0.5, 2, 14)
            p.torno([(0.34, topo - 0.1), (0.42, topo + 0.3), (0.42, topo + 0.36), (0.3, topo + 0.4)], 'DrillIron', 16, (cx, 0, cz))
            p.torno([(0.28, topo + 0.38), (0.31, topo + 0.7), (0.26, topo + 1.04)], 'TorchGlow', 16, (cx, 0, cz), em='g')
            for q in range(6): p.cano([(cx + math.cos(math.tau * q / 6) * 0.35, topo + 0.34, cz + math.sin(math.tau * q / 6) * 0.35), (cx + math.cos(math.tau * q / 6) * 0.35, topo + 1.08, cz + math.sin(math.tau * q / 6) * 0.35)], 0.025, 'DrillIron', 6)
            p.torno([(0.3, topo + 1.03), (0.48, topo + 1.06), (0.46, topo + 1.12), (0.16, topo + 1.42), (0.05, topo + 1.5), (0.035, topo + 2.4)], 'HullRed', 16, (cx, 0, cz))
            for sx in (-1, 1):
                for z in (Zs + 0.12, Zn - 0.12): barrote(p, (sx * (X - 0.12), y3 - 0.2, z), (sx * (X - 0.12), ty + 0.06, z), 0.2, 0.2, 'WoodDark', 0.015)
            for z in (Zs + 0.12, Zn - 0.12): barrote(p, (-X - 0.1, ty - 0.05, z), (X + 0.1, ty - 0.05, z), 0.18, 0.26, 'WoodDark', 0.01)
            for sx in (-1, 1): barrote(p, (sx * (X - 0.12), ty - 0.05, Zs), (sx * (X - 0.12), ty - 0.05, Zn), 0.18, 0.26, 'WoodDark', 0.01)
            for z in (Zs + 0.2, Zn - 0.2): barrote(p, (-X, y3 - 0.4, z), (X, y3 - 0.4, z), 0.22, 0.28, 'WoodDark', 0.01)
            for sx in (-1, 1): barrote(p, (sx * (X - 0.2), y3 - 0.4, Zs), (sx * (X - 0.2), y3 - 0.4, Zn), 0.22, 0.28, 'WoodDark', 0.01)
            for u in (-3.6, 0.0, 3.6):
                for s in (-1, 1): barrote(p, (s * (m + 0.45), 9.6, u * 0.95), (s * (X - 0.2), y3 - 0.45, u), 0.22, 0.24, 'WoodDark', 0.012)
                barrote(p, (u, 9.6, k + 0.45), (u, y3 - 0.45, Zn - 0.2), 0.22, 0.24, 'WoodDark', 0.012)
                barrote(p, (u, 9.6, -k - 0.45), (u, y3 - 0.45, Zs + 0.2), 0.22, 0.24, 'WoodDark', 0.012)
        b.marca('luz', 'TorchGlow', cx, topo + 1.2, cz, 0, 26, 3.0, 1.5)
        for sx in (-1, 1):
            for z in (Zs + 0.7, Zn - 0.7):
                desenha(b, 'lanterna_teto', sx * (X - 0.7), ty - 0.16, z, 0)
                b.k.tijolo(sx * (X - 0.7) - 0.05, ty - 0.17, min(z, z + math.copysign(0.62, z)), sx * (X - 0.7) + 0.05, ty - 0.07, max(z, z + math.copysign(0.62, z)), 'WoodDark')
                b.marca('luz', 'TorchGlow', sx * (X - 0.7), ty - 1.2, z, 0, 9, 1.7, 1.5)
        for sx in (-1, 1):
            for z in (Zs + 0.12, Zn - 0.12): b.solido(sx * (X - 0.12) - 0.1, y3 - 0.2, z - 0.1, sx * (X - 0.12) + 0.1, ty, z + 0.1)
    depois(c, coroa)
    for sala_ in (ab, dep, rad): sala_.encosta('lanterna_parede', 'n', 3.4, y=2.2)
    ab.poe('tt_salamandra', -3.3, -2.8, 45, livre='salamandra no canto, com o cano na parede')
    ab.poe('beliche', -3.24, -1.1, 0)
    ves.encosta('lanterna_parede', 'o', 5.0, y=1.7)
    q = ab.poe('mesa_redonda', -0.9, 0.5)
    volta(ab, q, ('f', 'd'), 'banqueta')
    posta(o, q, (('caneca', 0.2, 0.1), ('lampiao', -0.2, -0.1)))
    ab.encosta('cabide', 'o', 2.8)
    ab.caixa_saque('vila', 's', -1.9)
    ab.saque(-2.8, 1.2, 'Bedroom')
    lustra(ab, ((-1.8, 0.6),), 'lanterna_teto')
    dep.encosta('estante_aco', 's', -2.8)
    dep.encosta('nav_obuses', 'o', 2.2)
    dep.poe('sacos_areia', -1.1, -3.0, 0)
    dep.caixa_saque('arsenal', 'o', -1.2)
    dep.saque(-1.6, 0.4, 'Tools')
    lustra(dep, ((-1.8, 0.2),), 'lanterna_teto')
    rad.encosta('ic_radio_base', 'o', -1.8)
    rad.poe('cadeira_simples', -2.5, -1.8, -90)
    rad.encosta('cama_solteiro_cidade', 's', -0.6, semente=1)
    rad.encosta('com_estante_livros', 'o', 2.3)
    rad.saque(-1.2, 1.0, 'Office')
    rad.posto(-1.8, 1.6, 0, 'guarda', 8)
    lustra(rad, ((-1.8, 0.2),), 'lanterna_teto')
    mir.poe('ic_alidade', -2.6, 1.6, 180)
    mir.poe('com_cadeira_bar', -2.6, 0.5, 0)
    mir.encosta('armario', 's', -3.9)
    mir.caixa_saque('militar', 's', 4.0)
    lustra(mir, ((-2.6, -1.6), (-0.6, 3.6)), 'com_pendente')
    mir.saque(-1.4, -2.6, 'Hunting')
    vn = c.salas['var_n']
    vn.poe('ic_luneta', 1.6, 6.75, 0)
    vn.poe('sino_grande', 5.6, 7.1, 0)
    vn.posto(-4.6, 6.2, 0, 'guarda', 8)
    c.salas['var_s'].saque(-4.0, -5.7, 'Hunting')
    arandela(c, 1.8, 2.6, 3.95, 0, 9, 1.4)
    arandela(c, -0.95, 2.2, 6.65, 0, 8, 1.4)
    o.vistas += [('vista', (0.4, y3 + 1.7, 3.2), (4, y3 - 5, 50), 17), ('embaixo', (11, 7.0, 10), (0, 13, -3), 17), ('abrigo', (-0.4, 1.9, 0.0), (-3.6, 1.0, -6), 15)]


def campoTorre(o):
    chao = chao_de(o)
    estradaFria(o, [(0, 20), (0, 14), (-1.0, 9.0), (-1.9, 3.5)], 4.0, semente=42, solta=(1,), piso='terra')
    chao_batido(o, [(-4.7, 3.9), (-5.3, 5.6), (-4.4, 7.9), (-2.6, 9.3), (-0.3, 8.8), (1.9, 7.6), (2.3, 5.4), (1.1, 3.9)], cor='Gravel', semente=43)
    chao.praca((10.4, 8.6, 4.0), 'laje', tons=('StoneBlock', 'StoneBlockDark'))
    chao.trilha([(0, 13.0), (6.9, 10.4)], 2.2, 'terra', solta=(1,), nome='caminho do canhao')
    o.poe('tt_canhao', 10.4, 8.2, 60)
    o.poe('caixas_militares', 8.6, 10.6, 20)
    o.poe('sacos_areia_curva', 12.8, 6.6, 120)
    o.poe('sacos_areia', 13.4, 9.4, 90)
    o.poe('pilha_lenha', -5.9, 2.4, 90)
    capas(o, (-5.9, 1.02, 2.4, 90, 1.5, 0.5, 0.16))
    o.poe('fogueira', -8.6, 10.4)
    bancos_de_tora(o, -8.6, 10.4, 1.9, (100, 220, 340))
    o.poe('lanterna_poste', 2.8, 15.0, 180)
    placas_no_poste(o, 3.0, 17.4, -10, (('TORRE DE VIGIA', 'TimberRedDark', 'EyeWhite', 0), ('FALE BAIXO, A NEVE OUVE', 'MechaYellow', 'Black', 4)))

    def bandeiras():
        b = bloco('bandeiras')
        with fm.dentro(b) as p:
            for x, z in ((7.2, 5.0), (14.2, 12.2)):
                p.torno([(0.035, -0.3), (0.03, 3.4), (0.045, 3.42), (0.02, 3.5)], 'WoodLight', 9, (x, 0, z))
                fm.pano(p, lambda u, v: (x + 0.03 + u * 1.1, 3.3 - v * 0.62 - u * 0.12 + 0.03 * math.sin(u * 7), z + 0.09 * math.sin(u * 6.5 + v)), 8, 3, 'HullRed', esp=0.012)
    o.depois.append(bandeiras)
    pinheiros(o, (-13.6, -9.4), (12.6, -12), (-3, -17.4), (16.6, -3.6), (-16.4, 3.6), (-13, 14.4), (7.6, 17.6), (5.4, -16.4), (-10.6, -14.4))
    montes(o, (3.0, 11.0, 1.8, 1.0, 0.6), (-4.8, 13.6, 1.4, 2.0, 0.7), (6.6, -8.6, 2.4, 1.5, 1.0), (-7.4, -8.0, 1.8, 2.6, 1.1), (15.6, 6.6, 1.0, 2.0, 0.7), (-12.4, 6.4, 1.8, 1.2, 0.7))
    tocos(o, ((-10.4, 2.4), (9.8, -4.6), (-15.6, -3.4), (3.6, -13.8)))
    o.posto(-6.4, -11.4, 0, 'bicho')
    o.posto(8.6, 14.6, 0, 'convidado')
    o.posto(11.0, -7.0, 0, 'bicho')
    o.ponto(None, 'saque', 'Hunting', -8.6, 0, -4.8, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Tools', 5.2, 0, 7.4, 0, 0.6, 0)


def torre_vigia_neve():
    o = nova('torre_vigia_neve', 'Torre de Vigia')
    torreNeve(o)
    campoTorre(o)
    sitio(o, 'nivelado', 20, 10)
    portao(o, 0, 20, 0, 4)
    ronda(o, (0, 0, 17), (0, 0, 11), (5.6, 0, 11), (-5, 0, 7))
    o.vistas += [('chegada', (3, 1.8, 27), (0, 9, -3), 17), ('longe', (32, 6, 42), (0, 8, 0), 24), ('canhao', (14.4, 2.2, 13.4), (9.6, 0.9, 7.6), 15)]
    o.termina()


agua_, gelo_ = -2.2, -1.9


def barranco(o, x0=-16.6, x1=16.6, z=-10.0):
    perfil = [(2.4, -0.4), (2.0, 0.035), (0.9, 0.02), (0.1, -0.32), (-1.0, -1.05), (-2.1, -1.72), (-2.9, -2.06), (-5.4, -4.4), (-5.4, -5.4), (2.4, -5.4)]

    def faz():
        n = round((x1 - x0) / 1.5)
        for g in range(0, n, 8):
            b, linhas = bloco('barranco_%d' % g), []
            for i in range(g, min(n, g + 8) + 1):
                x = x0 + (x1 - x0) * i / n
                linhas.append([(x, h + (0.07 * neve.ondula(x * 0.6, dz, 2) if 2 < k < 7 else 0), z + dz + (0.22 * neve.ondula(x * 0.45, dz * 0.3, 5) if k < 7 else 0)) for k, (dz, h) in enumerate(perfil)])
            with fm.dentro(b) as p: p.aneis(linhas, lambda a, k: 'Snow' if k < 6 else 'SnowShadow', (True, True), True)
        b = bloco('barranco_0')
        for i in range(0, n, 3):
            a, c = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * min(n, i + 3) / n
            for (d0, h0), (d1, h1) in zip(perfil[1:7], perfil[2:8]): b.casco([(x, h, z + dz) for x in (a, c) for dz, h in ((d0, h0), (d1, h1), (d0, -5.4), (d1, -5.4))])
    o.depois.append(faz)


def lencol(o, cx, cz, rx, rz, furos=(), semente=1, n=34, topo=gelo_, fundo=-3.4, nome='gelo', corte=-11.9, cor='GlacierIce'):
    volta_ = [(cx + math.sin(math.tau * i / n) * rx * (1 + 0.07 * neve.ondula(math.sin(math.tau * i / n) * 3, math.cos(math.tau * i / n) * 3, semente)), cz + math.cos(math.tau * i / n) * rz * (1 + 0.09 * neve.ondula(math.sin(math.tau * i / n) * 3, math.cos(math.tau * i / n) * 3, semente + 1))) for i in range(n)]
    aberturas = [[(x + math.sin(math.tau * i / 20) * r * (1 + 0.06 * math.sin(i * 2.3)), z + math.cos(math.tau * i / 20) * r * (1 + 0.06 * math.cos(i * 1.9))) for i in range(20)] for x, z, r in furos]

    def faz():
        b = bloco(nome)
        with fm.dentro(b) as p:
            enc = lambda pts, f: [(cx + (x - cx) * f, cz + (z - cz) * f) for x, z in pts]
            dentro_ = enc(volta_, 1 - 0.16 / min(rx, rz))
            bocas = [[(x + (u - x) * (1 + 0.12 / r), z + (v - z) * (1 + 0.12 / r)) for u, v in pts] for pts, (x, z, r) in zip(aberturas, furos)]
            fm.tampaDe(p, [dentro_] + bocas, topo, cor)
            anel = lambda pts, y: [(x, y, z) for x, z in pts]
            p.aneis([anel(enc(volta_, 0.97), fundo), anel(volta_, topo - 0.75), anel(volta_, topo - 0.12), anel(dentro_, topo)], lambda a, k: ('GlacierBlue', 'GlacierIce', 'Frost')[a], (True, False), False)
            for pts, boca, (fx, fz, _) in zip(aberturas, bocas, furos):
                aros = [anel(boca, topo), anel(pts, topo - 0.12), anel(pts, topo - 0.75), anel(pts, fundo)]
                for k in range(3):
                    for q in range(20):
                        f = [Vector(v) for v in (aros[k][q], aros[k][(q + 1) % 20], aros[k + 1][(q + 1) % 20], aros[k + 1][q])]
                        if (f[1] - f[0]).cross(f[2] - f[0]).dot(Vector((fx, f[0].y, fz)) - f[0]) < 0: f = f[::-1]
                        p.k.face(f, ('Frost', 'GlacierIce', 'GlacierBlue')[k])
        passo, z = 0.5, min(q[1] for q in volta_)
        while z < max(q[1] for q in volta_):
            m, x, dentro__ = z + passo / 2, cx - rx * 1.2, None
            while x < cx + rx * 1.2 + passo:
                ok = dentro_de(volta_, x, m) and not any(math.hypot(x - fx, m - fz) < fr + 0.02 for fx, fz, fr in furos)
                if ok and dentro__ is None: dentro__ = x
                if not ok and dentro__ is not None:
                    if x - dentro__ > 0.3: b.solido(dentro__ - 0.1, fundo - 2.2, z, x - 0.1, topo, z + passo)
                    dentro__ = None
                x += 0.2
            z += passo
        for fx, fz, fr in furos:
            if fr < 1.2: continue
            for q in range(4):
                y, z1 = topo - 0.32 * (q + 1), fz + fr + 0.1
                z0 = fz + fr - 0.42 * (q + 1)
                meia = fr * 0.72 - 0.03 * q
                b.k.tijolo(fx - meia, fundo, z0, fx + meia, y, z1 if q == 0 else z0 + 0.44, ('Frost', 'GlacierIce')[q % 2])
                b.solido(fx - meia, fundo - 2.2, z0, fx + meia, y, z1)
    o.depois.append(faz)
    antes = o.chao
    o.chao = lambda x, z: topo if dentro_de(volta_, x, z) and z < corte and not any(math.hypot(x - fx, z - fz) < fr for fx, fz, fr in furos) else antes(x, z)
    return volta_


def olha(x, z, cx, cz): return math.degrees(math.atan2(cx - x, cz - z))


def barraca(o, nome, x, z, yaw, cor, porta_, i, y=gelo_):
    c = o.corpo(nome, x, z, yaw, y=y, fora=cor, te=0.16, alto=True, moderno=True)
    s = c.sala(nome, -1.8, 1.8, -1.7, 1.8, 0.2, 2.62, piso='tabuao', parede='tabua_clara', teto='PlankLight', cobre=0.14, laje=0.16)
    c.porta(nome, 'fora', 'n', 0.0, 1.2, 2.42)
    c.janela(nome, 'l', 0.3, 0.9, 0.9, 1.15)
    c.janela(nome, 'o', 0.3, 0.9, 0.9, 1.15)
    c.telhado(-1.8, 1.8, -1.7, 1.8, 2.96, 1.25, 'z', 'taubilha', 0.32)
    neveTeto(c, -1.8, 1.8, -1.7, 1.8, 2.96, 1.25, 'z', 0.32, 0.2, semente=i + 3)
    pinta_portas(c, porta_, porta_)
    s.poe('tt_salamandra', (-1.38, 1.38)[i % 2], -1.25, 0, livre='o cano sobe ate o forro')
    s.poe('tt_buraco', 0.0, -0.62, 0)
    s.poe('tt_banco_balde', (0.95, -0.95)[i % 2], -0.55, 0, semente=i % 3)
    s.poe('caixote', (1.35, -1.35)[i % 2], -1.25, 0) if i % 2 == 0 else None
    s.saque((0.9, -0.9)[i % 2], 0.6, 'Fishing')
    s.luz(0, 2.1, 0.2, 'TorchGlow', 7, 1.4)
    chamine(c, (-1.38, 1.38)[i % 2], -1.25, 3.05, 4.55, 0.09)

    def base(b):
        with fm.dentro(b) as p:
            for u in (-1.3, 1.3): fm.tubo(p, [(u, 0.0, -2.2), (u, 0.02, 0), (u, 0.02, 2.2), (u, 0.16, 2.5), (u, 0.3, 2.56)], 0.06, 'WoodDark', 8)
            p.cano([(0, 2.82, 0.2), (0, 2.62, 0.2)], 0.01, 'MetalDark', 6)
            p.torno([(0.02, 2.62), (0.1, 2.56), (0.12, 2.5)], 'HullRed', 14, (0, 0, 0.2))
            p.torno([(0.05, 2.55), (0.07, 2.48), (0.04, 2.42)], 'TorchGlow', 12, (0, 0, 0.2), em='g')
        b.casco([(u, h, v) for u in (-0.75, 0.75) for v, h in ((1.96, 0.0), (1.96, 0.19), (2.5, 0.0))])
        with fm.dentro(b) as p: p.aneis([[(-0.7, 0.0, 1.97), (0.7, 0.0, 1.97), (0.7, 0.18, 1.97), (-0.7, 0.18, 1.97)], [(-0.7, 0.0, 2.55), (0.7, 0.0, 2.55), (0.7, 0.03, 2.55), (-0.7, 0.03, 2.55)]], 'PlankDark')
    depois(c, base)

    def costas(b):
        for x in (-1.98, 1.98):
            for z in (-1.88, 1.98): b.k.tijolo(x - 0.07, 0.05, z - 0.07, x + 0.07, 2.84, z + 0.07, 'PlasterWhite')
        desenha(b, ('com_boia', 'com_peixe_parede')[i % 2], 0, 1.45, -1.865, 180)
        with fm.dentro(b) as p:
            for u in (-1.0, 1.0): chanfro(p, u - 0.04, 0.02, -2.4, u + 0.04, 1.0, -2.32, 'WoodDark')
            for h in (0.14, 0.9):
                chanfro(p, -1.05, h, -2.4, 1.05, h + 0.06, -2.34, 'WoodDark')
                for u in (-1.0, 1.0): chanfro(p, u - 0.03, h, -2.36, u + 0.03, h + 0.06, -1.84, 'WoodDark')
            for k in range(3):
                for q in range(7): p.cano([(-0.84 + q * 0.28 + 0.07 * (k % 2), 0.32 + k * 0.23, -2.36), (-0.84 + q * 0.28 + 0.07 * (k % 2), 0.32 + k * 0.23, -1.9)], 0.118, ('LogEnd', 'LogLight')[(q + k) % 2], 7)
            neve.neveChapa(p, -1.08, 1.08, -2.44, -1.86, 0.95, 0.14, 0.18, 0.7, i + 2)
        b.solido(-1.05, 0, -2.42, 1.05, 1.0, -1.84)
    depois(c, costas)
    arandela(c, 1.0, 2.05, 1.96, 0, 7, 1.4)
    return c


def varalDeLuz(o, pts, y, alto=3.4, cores=('TorchGlow',)):
    def faz():
        b = bloco('varal_luz')
        with fm.dentro(b) as p:
            for x, z in pts:
                p.torno([(0.07, y - 0.4), (0.055, y + alto), (0.02, y + alto + 0.05)], 'WoodDark', 9, (x, 0, z))
                neve.monteNeve(p, x, y - 0.02, z, 0.32, 0.32, 0.22, round(x), 11)
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                L = math.hypot(x1 - x0, z1 - z0)
                fio_ = [(x0 + (x1 - x0) * t / 10, y + alto - 0.05 - 0.13 * L * (1 - (t / 5 - 1) ** 2) * 0.55, z0 + (z1 - z0) * t / 10) for t in range(11)]
                p.cano(fio_, 0.012, 'Rubber', 5)
                for t in range(1, 10, 2):
                    q = fio_[t]
                    p.torno([(0.025, 0.01), (0.03, -0.05)], 'MetalDark', 8, q)
                    p.torno([(0.022, -0.05), (0.045, -0.09), (0.04, -0.14), (0.01, -0.16)], cores[t % len(cores)], 10, q, em='g')
        for x, z in pts: b.solido(x - 0.07, y, z - 0.07, x + 0.07, y + alto, z + 0.07)
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]): b.marca('luz', 'TorchGlow', (x0 + x1) / 2, y + alto - 0.7, (z0 + z1) / 2, 0, 9, 1.5, 1.5)
    o.depois.append(faz)


def placasDeGelo(o, *lugares):
    def faz():
        for i, (x, z, r) in enumerate(lugares):
            b, n = bloco('gelo_solto_%d' % (i // 4)), 9
            f = [1 + 0.22 * neve.ondula(k * 1.3, i * 2.1, i) for k in range(n)]
            anel = lambda q, y: [(x + math.sin(math.tau * k / n) * r * f[k] * q, y, z + math.cos(math.tau * k / n) * r * f[k] * q) for k in range(n)]
            with fm.dentro(b) as p: p.aneis([anel(0.8, -2.75), anel(1.0, -2.35), anel(1.0, -2.02), anel(0.92, -1.94)], lambda a, k: ('GlacierBlue', 'GlacierIce', 'Frost')[a] if a < 3 else 'Snow', (True, True), False)
            b.casco([q for y, t in ((-2.75, 0.8), (-2.0, 0.98), (-1.94, 0.92)) for q in anel(t, y)])
    o.depois.append(faz)


def chegadaPesca(o, nome, dito, cor, pts, piso='terra'):
    chao = chao_de(o)
    chao.trilha([(0.4, 15.6)] + pts, 3.4, piso, curva=5, solta=(1,), nome='caminho', tons=('Gravel',))
    portao(o, 0.4, 15.6, 0, 3.4)
    placas_no_poste(o, 3.8, 14.4, -10, ((nome, cor, 'EyeWhite', 0), (dito, 'BlossomYellow', 'Black', 5)))
    o.poe('lanterna_poste', -2.8, 12.0, 0)


def abrigo(o, nome, x, z, yaw, cor, porta_, caixa='mercado'):
    c = o.corpo(nome, x, z, yaw, fora=[(0.6, 'campo_pedra'), (None, cor)], te=0.3, moderno=True, cor_soco='StoneBlockDark')
    s = c.sala(nome, -3.0, 3.0, -2.3, 2.3, 0.2, 2.8, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='x', cobre=0.3)
    c.soco(-3.0, 3.0, -2.3, 2.3, y1=0.45, sai=0.05)
    c.porta(nome, 'fora', 'n', 0.6, 1.3, 2.4)
    c.janela(nome, 'n', -1.6, 1.5, 1.2, 1.0)
    c.janela(nome, 'o', 0.2, 1.4, 1.2, 1.0)
    c.janela(nome, 's', 0.4, 1.6, 1.2, 1.0)
    c.telhado(-3.0, 3.0, -2.3, 2.3, 3.3, 2.1, 'x', 'taubilha', 0.5)
    neveTeto(c, -3.0, 3.0, -2.3, 2.3, 3.3, 2.1, 'x', 0.5, 0.28, semente=round(x) + 20)
    pinta_portas(c, porta_, porta_)
    s.poe('tt_salamandra', 2.5, -1.8, 0, livre='o cano sobe ate o forro')
    chamine(c, 2.5, -1.8, 3.4, 5.6)
    s.canto('cama_solteiro_cidade', 'so', 's', semente=1)
    q = s.poe('mesa_pequena', -0.6, 0.3)
    s.poe('banqueta', -1.3, 0.3, 90)
    posta(o, q, (('caneca', 0.12, 0.05),))
    s.encosta('estante_potes', 'l', 0.6)
    s.caixa_saque(caixa, 's', -0.9)
    s.saque(1.2, -0.4, 'Kitchen')
    lustra(s, ((0, 0),), 'com_pendente')
    arandela(c, 1.6, 2.1, 2.6, 0, 7, 1.0)
    return c


def lagoGelado(o, cx, cz, rx, rz, furo, topo=0.06):
    fx, fz, fr = furo
    lencol(o, cx, cz, rx, rz, (furo,), 3, topo=topo, fundo=-1.6, corte=99)
    o.cova(fx, fz, fr + 0.3, fr + 0.3, -1.6, 0.4)

    def faz():
        b = bloco('furo')
        b.k.torneia([(fr + 0.2, -1.62), (fr + 0.2, -1.5), (0.01, -1.48)], 'GlacierBlue', 20, (fx, 0, fz), liso=False, tampas=(True, False))
        b.casco([(fx + math.sin(math.tau * i / 12) * (fr + 0.3), y, fz + math.cos(math.tau * i / 12) * (fr + 0.3)) for i in range(12) for y in (-2.2, -1.5)])
        b.a.pol([(fx + math.sin(math.tau * i / 20) * (fr + 0.16), -0.2, fz + math.cos(math.tau * i / 20) * (fr + 0.16)) for i in range(20)], 'WaterShallow')
        tanque(b, fx, -0.2, fz, fr + 0.1, fr + 0.1, 1.28, redondo=True)
    o.depois.append(faz)


def pesca_gelo_a():
    o = nova('pesca_gelo_a', 'Pesca no Gelo')
    y = 0.06
    lagoGelado(o, 0, -9.2, 15.4, 9.6, (0, -11.4, 1.6))
    centro = (0, -9.6)
    for i, (x, z, cor, porta_) in enumerate(((-10.2, -6.6, 'tabua_vermelha', 'PlasterWhite'), (-7.4, -13.8, 'tabua_ambar', 'TimberRed'), (7.5, -14.0, 'tabua_mar', 'PlasterWhite'), (10.4, -6.8, 'tabua_verde', 'MechaYellow'))): barraca(o, 'barraca%d' % i, x, z, olha(x, z, *centro), cor, porta_, i, y)
    varalDeLuz(o, [(-4.4, -5.4), (4.4, -5.4), (4.4, -15.6), (-4.4, -15.6)], y)
    o.poe('tt_treno', 2.9, -7.6, 50, y=y)
    o.poe('tt_trado', -2.7, -9.6, 20, y=y)
    for x, z, g, i in ((-2.7, -12.4, 60, 0), (2.5, -12.9, -60, 1), (0.6, -8.4, 180, 2)): o.poe('tt_banco_balde', x, z, g, y=y, semente=i)
    for x, z, g in ((-6.0, -9.4, 90), (6.2, -9.4, -90), (0.2, -16.6, 0)):
        o.poe('tt_buraco', x, z, g, y=y)
        a = math.radians(g)
        o.poe('tt_banco_balde', x - math.sin(a) * 1.15, z - math.cos(a) * 1.15 if g else z - 1.15, g, y=y, semente=round(x) % 3)
    montes(o, (-5.6, -3.4, 3.2, 1.4, 0.07), (6.4, -11.6, 1.7, 2.2, 0.06), (-4.2, -15.8, 2.6, 1.1, 0.07), (1.0, -5.0, 2.0, 1.0, 0.05), (-13.0, -10.4, 1.0, 0.9, 0.4), (4.8, -3.0, 1.6, 0.8, 0.35), (-3.0, -17.2, 1.2, 0.6, 0.3), (13.2, -9.8, 0.8, 1.1, 0.35), y=y)
    abrigo(o, 'aluguel', 9.8, 4.4, -75, 'tabua_escura', 'TimberRed')
    o.poe('fogueira_panela', -6.4, 5.4)
    bancos_de_tora(o, -6.4, 5.4, 1.9, (90, 210, 330))
    o.poe('pesca_varal_peixe', -12.6, 2.6, 70)
    o.poe('pesca_caixa_isopor', -9.6, 2.4, 20)
    chegadaPesca(o, 'PESCA NO GELO', 'O GELO AVISA UMA VEZ SÓ', 'AirlinerTeal', [(0.3, 10), (-0.4, 5), (0, 1.2)])
    chao_de(o).chega(0, 0.4, 1.6)
    o.posto(-3.6, -3.0, 0, 'convidado')
    achado(o, 'Fishing', -3.6, 7.6)
    o.ponto(None, 'saque', 'Fishing', 4.6, y, -11.4, 0, 0.6, 0)
    o.ponto(None, 'gancho', 'entrega', 5.4, 0, 5.4, 90, 0.8, 0.8, 0)
    pinheiros(o, (-13.6, 8.0), (13.6, 10.2), (-8.8, 12.6), (16.8, -1.0), (-16.6, -2.0))
    montes(o, (-4.4, 10.2, 1.0, 1.9, 0.6), (4.4, 9.4, 1.1, 1.8, 0.6), (-15.0, 4.6, 1.4, 1.6, 0.7), (14.6, 7.0, 1.3, 1.2, 0.7))
    tocos(o, ((-11.4, 9.6), (7.6, 12.0)))
    sitio(o, 'nivelado', 20, 8)
    o.vistas += [('chegada', (4, 1.9, 19), (-0.6, 0.4, -8)), ('aldeia', (0.2, 1.9, 1.4), (0, 0.6, -14), 17), ('lago', (-17, 4.6, -20), (0, 0, -7)), ('buraco', (2.8, 1.9, -7.4), (-0.4, -0.2, -12), 17), ('dentro', (-9.1, 1.8, -7.0), (-11.6, 0.6, -6.2), 15)]
    o.termina()


def pesca_gelo_b():
    o = nova('pesca_gelo_b', 'Rancho do Fiorde')
    beira(o, 9, 34)
    barranco(o)
    y = 0.2
    c = o.corpo('casa', 7.6, -2.3, 0, fora=[(0.65, 'campo_pedra'), (None, 'tabua_vermelha')], te=0.3, moderno=True, cor_soco='StoneBlockDark')
    s = c.sala('sala', -4.4, 1.4, -3.0, 3.0, y, 3.0, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='z', cobre=0.3)
    q = c.sala('quarto', 1.7, 5.4, -3.0, 3.0, y, 3.0, piso='tabuao', parede='duas_mar', teto='PlankDark', vigas='x', cobre=0.3)
    v = c.sala('varanda', -4.7, 5.7, -5.9, -3.3, y, ceu=True, piso='tabuao')
    n_ = c.sala('entrada', -3.4, 0.4, 3.3, 5.2, y, ceu=True, piso='tabuao')
    c.soco(-4.4, 5.4, -3.0, 3.0, y1=0.5, sai=0.05)
    c.porta('sala', 'entrada', 'n', -1.5, 1.3, 2.4)
    c.porta('sala', 'varanda', 's', -2.9, 1.3, 2.4)
    c.porta('sala', 'quarto', 'l', 1.6, 1.25, 2.4)
    c.janela('sala', 's', -0.4, 2.2, 1.5, 0.95)
    c.janela('sala', 'o', 0.4, 1.8, 1.4, 1.0)
    c.janela('quarto', 's', 3.6, 1.8, 1.4, 1.0)
    c.janela('quarto', 'n', 3.6, 1.6, 1.4, 1.0)
    c.janela('quarto', 'l', 0.0, 1.6, 1.4, 1.0)
    c.telhado(-4.4, 5.4, -3.0, 3.0, y + 3.3, 2.9, 'x', 'taubilha', 0.55)
    neveTeto(c, -4.4, 5.4, -3.0, 3.0, y + 3.3, 2.9, 'x', 0.55, 0.32, semente=31)
    c.guardas.append(('madeira', [[(-4.64, y, -5.84), (5.64, y, -5.84), (5.64, y, -3.4)]]))
    pinta_portas(c, 'PlasterWhite', 'PlankLight')
    s.poe('tt_salamandra', 0.85, -2.45, 0, livre='o cano sobe ate o forro')
    chamine(c, 0.85, -2.45, y + 3.4, y + 6.4)
    s.encosta('pia_cozinha', 'n', 0.6)
    m = s.poe('mesa_jantar', -2.4, -0.4, 0, semente=1)
    volta(s, m, (('t', 0.0), ('f', 0.0), 'e'), 'com_cadeira', semente=1)
    posta(o, m, (('caneca', 0.2, 0.0), ('pao', -0.3, 0.1)))
    s.encosta('com_boia', 'l', -0.8, y=1.5)
    s.encosta('pesca_remos', 'o', -1.9)
    s.poe('com_tapete', -0.2, 1.0, 90, semente=1)
    lustra(s, ((-2.0, -0.2),), 'com_pendente')
    s.saque(-0.2, 1.2, 'Kitchen')
    q.canto('cama_casal_cidade', 'sl', 's')
    q.encosta('comoda_espelho', 'o', -1.5)
    q.caixa_saque('roupas', 'l', 2.3)
    q.saque(2.6, 0.0, 'Bedroom')
    lustra(q, ((3.4, 0.4),), 'com_pendente')
    v.poe('mato_varas', 3.6, -3.75, 180)
    v.poe('com_cadeira', 0.6, -4.0, 180)
    v.saque(-0.6, -4.9, 'Fishing')
    arandela(c, -0.4, y + 2.1, 3.3, 0, 7, 1.2)
    arandela(c, -4.0, y + 2.1, -3.3, 180, 7, 1.2)
    t = o.corpo('doca', -4.6, -8.0, 0, fora='m_estrado', te=0.2, alto=True, moderno=True)
    t.sala('ponte', -1.2, 1.2, -9.0, 0.6, 0.14, ceu=True, piso='tabuao', laje=0.26)
    f = t.sala('fim', -4.8, 1.2, -12.4, -9.0, 0.14, ceu=True, piso='tabuao', laje=0.26)
    ripado(c, (-4.7, 5.7, -3.3, 3.3), 3.3, base=0.7, lados='ns')
    ripado(c, (-4.7, 5.7, -3.3, 3.3), 3.4, base=0.7, lados='lo')
    estacas(o, [(-4.6 + u, -8.0 - w) for u in (-1.05, 1.05) for w in (3.0, 6.0, 8.8)] + [(-4.6 + u, -8.0 - w) for u in (-4.6, -1.8, 1.05) for w in (9.2, 12.2)], -0.1, nome='estacas_doca')
    t.guardas.append(('madeira', [[(-4.7, 0.14, -9.1), (-4.7, 0.14, -12.3), (1.1, 0.14, -12.3)]]))
    escada_agua(o, -4.6 - 1.2, -8.0 - 6.2, -90, 0.14)

    def saiaDoca(b):
        for s_ in (-1, 1):
            for q in range(16): b.k.tijolo(min(s_ * 1.02, s_ * 1.14), -4.6, -5.6 + q * 0.36, max(s_ * 1.02, s_ * 1.14), -0.12, -5.27 + q * 0.36, ('PlankDark', 'WoodDark')[q % 2])
        for q in range(6): b.k.tijolo(-1.02 + q * 0.34, -4.6, -5.6, -0.71 + q * 0.34, -0.12, -5.48, ('WoodDark', 'PlankDark')[q % 2])
        b.solido(-1.14, -4.6, -5.6, 1.14, -0.12, 0.2)
    depois(t, saiaDoca)

    def telheiroDoca(b):
        with fm.dentro(b) as p:
            for x in (-4.4, 0.8):
                for z in (-12.1, -10.4): barrote(p, (x, 0.1, z), (x, 3.46, z), 0.18, 0.18, 'WoodDark', 0.012)
            for z in (-12.1, -10.4): barrote(p, (-4.9, 3.36, z), (1.3, 3.36, z), 0.16, 0.2, 'WoodDark')
            for x in (-4.4, -1.8, 0.8):
                for z0, s_ in ((-13.2, 1), (-9.3, -1)): barrote(p, (x, 2.75, z0), (x, 4.12, -11.25), 0.12, 0.14, 'WoodDark')
            for x in (-4.4, 0.8): barrote(p, (x, 3.26, -12.1), (x, 3.26, -10.4), 0.14, 0.18, 'WoodDark')
        for s_ in (-1, 1): agua(b, *(((-5.0, 2.62, -11.25 + 2.6), (1.4, 2.62, -11.25 + 2.6), (1.4, 4.2, -11.25), (-5.0, 4.2, -11.25)) if s_ > 0 else ((1.4, 2.62, -11.25 - 2.6), (-5.0, 2.62, -11.25 - 2.6), (-5.0, 4.2, -11.25), (1.4, 4.2, -11.25))), 'taubilha', seed=40 + s_, forro='forro')
        with fm.dentro(b) as p: neve.neveDuasAguas(p, -4.98, 1.38, -13.85, -8.65, 2.67, 1.56, 'x', 0.26, 0.04, 9)
        for x in (-4.4, 0.8):
            for z in (-12.1, -10.4): b.solido(x - 0.09, 0.1, z - 0.09, x + 0.09, 3.4, z + 0.09)
    depois(t, telheiroDoca)
    f.poe('pesca_mesa_limpeza', -3.4, -11.7, 0)
    f.poe('pesca_carretel', -0.6, -11.6, 0)
    f.poe('pesca_caixa_isopor', -4.2, -9.9, 90)
    f.saque(-1.8, -11.0, 'Fishing')
    f.luz(-1.8, 2.3, -11.2, 'TorchGlow', 10, 1.9)
    o.ponto(None, 'gancho', 'entrega', -6.2, 0.14, -18.0, 180, 0.8, 0.8, 0)
    for x, z in ((-3.75, -14.5), (-3.75, -19.25)): o.poe('amarrador', x, z, 0, y=0.14)
    amarra_barco(o, 'p_barco_pesca', -1.35, barcoY, -17.7, 180, [(0, (-3.75, 0.14, -19.25)), (2, (-3.75, 0.14, -14.5))], agua_)
    o.poe('p_barco_pesca', -1.35, -17.7, 180, y=barcoY, livre='barco na agua, amarrado na doca')
    g = o.corpo('galpao', -10.6, -0.6, 0, fora='tabua_escura', te=0.25, moderno=True)
    w = g.sala('galpao', -3.0, 3.0, -4.0, 4.0, 0.1, 3.2, piso='terra', parede='tabua_escura', cobre=0)
    g.abre('galpao', 'fora', 'l', 1.2, 3.0, 2.7, 'portao')
    g.abre('galpao', 'fora', 's', 0.0, 3.4, 2.7, 'portao')
    g.janela('galpao', 'o', 0.0, 1.8, 1.2, 1.3)
    g.telhado(-3.0, 3.0, -4.0, 4.0, 3.3, 2.4, 'z', 'taubilha', 0.45, tesouras=2.6)
    neveTeto(g, -3.0, 3.0, -4.0, 4.0, 3.3, 2.4, 'z', 0.45, 0.3, semente=41)
    w.poe('barco_virado', -1.9, -0.6, 0)
    w.encosta('bancada_carpinteiro', 'n', -1.0)
    w.poe('pesca_motor', 1.9, 3.2, 200)
    w.caixa_saque('ferramentas', 'l', -2.6)
    w.saque(0.4, 1.0, 'Tools')
    w.luz(0, 2.7, 0, 'TorchGlow', 10, 1.7)
    w.posto(0.6, -1.0, 90, 'convidado')
    o.poe('pesca_varal_peixe', -5.6, 6.6, 20)
    o.poe('pilha_lenha', 12.2, 1.9, 0)
    placasDeGelo(o, (3.9, -18.6, 1.5), (5.9, -15.6, 1.1), (8.8, -17.8, 1.6), (11.6, -14.8, 1.2), (-13.2, -15.8, 1.5), (-11.4, -17.8, 1.0))
    chegadaPesca(o, 'RANCHO DO FIORDE', 'CAFÉ FORTE, MAR FRACO', 'TimberRed', [(0.2, 9), (-3.6, 3), (-4.6, -6.0)])
    chao_de(o).trilha([(0.6, 8.6), (5.0, 5.4), (6.1, 2.72)], 1.8, 'terra', curva=2, solta=(1,), nome='caminho da casa', tons=('Gravel',))
    chao_de(o).trilha([(-4.0, 1.4), (-6.9, 0.8)], 2.6, 'terra', solta=(1,), nome='caminho do galpao', tons=('Gravel',))
    chao_de(o).chega(-7.2, 0.7, 1.2)
    achado(o, 'Fishing', 1.6, 3.6)
    pinheiros(o, (-14.4, 7.4), (13.8, 7.4), (-9.0, 11.6), (8.4, 12.2), (15.8, 1.0))
    montes(o, (3.0, 11.0, 1.0, 1.7, 0.6), (-4.4, 10.0, 1.2, 1.6, 0.6), (-8.2, 6.4, 1.6, 1.0, 0.6), (12.4, 4.2, 1.6, 1.2, 0.8), (-15.4, -2.0, 1.2, 2.2, 0.8))
    sitio(o, 'nivelado', 20, 8)
    o.vistas += [('chegada', (4, 1.9, 19), (-0.6, 1.4, -6)), ('mar', (12, 1.2, -32), (-1, 0.8, -9)), ('doca', (-4.6, 1.9, -7.4), (-4.8, 1.0, -20), 17), ('sala', (3.8, 1.9, -0.2), (8.6, 1.1, -4.6), 15)]
    o.termina()


barcoY = agua_ - 0.62


def iglu(o, x, z, yaw, r, cor, faixa, i):
    n, alto, meia = 20, r * 0.96, 1.0
    tv = math.asin(2.5 / alto) / (math.pi / 2)
    ts = [tv * k / 5 for k in range(6)] + [tv + (0.985 - tv) * k / 3 for k in range(1, 4)]

    def no(a, t):
        g, h = math.radians(a), t * math.pi / 2
        return (math.sin(g) * math.cos(h) * r, 0.02 + math.sin(h) * alto, math.cos(g) * math.cos(h) * r)

    def vao(t): return math.degrees(math.asin(min(1.0, meia / (r * math.cos(min(t, tv) * math.pi / 2)))))

    def casca(k, t): return no(vao(t) + (360 - 2 * vao(t)) * k / n, t)

    def faz():
        b = bloco('iglu%d' % i)
        with b.frame(x, o.terreno(x, z), z, yaw):
            with fm.dentro(b) as p:
                p.torno([(r + 0.12, -0.1), (r + 0.14, 0.0), (r + 0.06, 0.07), (0.02, 0.075)], 'PlankLight', 36)
                chanfro(p, -0.98, -0.1, r + 0.1, 0.98, 0.07, r + 0.9, 'PlankLight', 0.01)
                p.folha([[casca(k, t) for t in ts] for k in range(n + 1)], cor, 0.05, avesso='Canvas')
                p.folha([[no(vao(tv) * (k / 3 - 1), t) for t in ts[5:]] for k in range(7)], cor, 0.05, avesso='Canvas')
                p.torno([(0.02, alto + 0.05), (0.3, alto + 0.03), (0.36, alto - 0.04), (0.02, alto - 0.05)], faixa, 16)
                for k in range(0, n + 1, 4): p.cano([Vector(casca(k, t)) * 1.008 for t in [q / 10 for q in range(10)] + [0.985]], 0.035, faixa, 7)
                boca = [(1.0, 0.05), (1.0, 0.8)] + [(math.cos(math.pi * q / 14) * 1.0, 1.55 + math.sin(math.pi * q / 14) * 0.96) for q in range(15)] + [(-1.0, 0.8), (-1.0, 0.05)]
                p.folha([[(u, v, w) for u, v in boca] for w in (r * 0.46, r + 0.75)], faixa, 0.05, liso=False, avesso='Canvas')
                p.cano([(u * 1.03, v + 0.02, r + 0.75) for u, v in boca], 0.05, 'WoodDark', 8)
                for a in (52, 100, 180, -100, -52):
                    g = math.radians(a)
                    neve.monteNeve(p, math.sin(g) * (r + 0.15), 0, math.cos(g) * (r + 0.15), 0.9, 0.6, 0.5, round(a) % 9, 13)
                neve.monteNeve(p, 0, alto * 0.93, 0, r * 0.42, r * 0.42, 0.26, i, 18)
            for k in range(0, n, 2):
                for t0, t1 in ((0, 0.4), (0.4, 0.75)): b.casco([Vector(casca(j, t)) * q for j in (k, k + 2) for t in (t0, t1) for q in (0.97, 1.02)])
            b.casco([no(k * 36, 0.75) for k in range(10)] + [no(0, 1)])
            for s in (-1, 1): b.casco([(s * u, v, w) for u in (0.98, 1.06) for v in (0, 1.7) for w in (r * 0.5, r + 0.75)])
            b.solido(-0.98, -0.2, r - 0.3, 0.98, 0.07, r + 0.9)
            b.casco([(u, v, w) for u in (-1.0, 1.0) for v in (2.5, 2.6) for w in (r * 0.5, r + 0.75)])
            b.casco([(math.sin(math.tau * k / 14) * (r + 0.1), v, math.cos(math.tau * k / 14) * (r + 0.1)) for k in range(14) for v in (-0.3, 0.07)])
            b.marca('luz', 'TorchGlow', 0, 2.0, 0, 0, 8, 1.7, 1.5)
    o.depois.append(faz)
    a = math.radians(yaw)
    em = lambda u, w: (x + u * math.cos(a) + w * math.sin(a), z - u * math.sin(a) + w * math.cos(a))
    o.passagem('entrada do iglu', *(lambda q: (q[0], 0.07, q[1]))(em(0, r + 0.3)), yaw, 1.3)
    q = em(-r * 0.62, -r * 0.18)
    o.poe('mato_catre', *q, yaw, y=0.07, livre='cama encostada na lona do iglu')
    q = em(r * 0.6, -r * 0.3)
    o.poe('tt_salamandra', *q, yaw - 90, y=0.07, livre='cano sai pela lona do iglu')
    q = em(0.1, -r * 0.62)
    o.caixa(None, 'vila', *q, yaw, y=0.07)
    q = em(0.35, 0.2)
    o.ponto(None, 'saque', 'Bedroom', q[0], 0.07, q[1], yaw, 0.6, 0)


def pesca_gelo_c():
    o = nova('pesca_gelo_c', 'Porto das Focas')
    beira(o, 9, 34)
    barranco(o)
    lencol(o, 1.5, -15.4, 9.0, 5.9, ((2.4, -17.0, 1.5),), 4)
    lencol(o, -12.4, -15.4, 3.6, 2.9, (), 7, 22, nome='gelo_b')
    y = gelo_
    montes(o, (1.4, -13.2, 2.4, 0.9, 0.08), (6.6, -17.0, 2.0, 1.2, 0.07), (-4.8, -17.6, 1.6, 1.0, 0.06), y=y)
    for x, z, g, i in ((-12.6, -14.6, 60, 0), (-11.4, -16.4, 110, 1), (-13.8, -16.4, 20, 2), (-3.9, -16.8, -40, 0), (-1.6, -18.2, 150, 1), (-1.2, -14.4, 10, 2), (7.6, -14.4, -110, 1)): o.poe('tt_foca', x, z, g, y=y, semente=i)
    iglu(o, -8.6, 0.6, 60, 2.9, 'JumpOrange', 'EyeWhite', 1)
    iglu(o, 9.4, 1.0, -65, 2.9, 'AirlinerTeal', 'EyeWhite', 2)
    o.poe('mato_caiaque', 3.4, -4.0, 90)
    o.poe('pesca_varal_peixe', -12.6, -5.2, 100)
    o.poe('fogueira', 4.4, 7.0)
    bancos_de_tora(o, 4.4, 7.0, 1.8, (60, 180, 300))
    o.poe('tt_treno', -2.8, -4.4, 200)
    o.poe('tt_banco_balde', 0.1, -16.6, 90, y=y)
    o.poe('tt_trado', 5.0, -15.8, 0, y=y)
    o.poe('ic_luneta', -4.4, -14.2, 200, y=y)
    q = o.poe('mesa_pequena', -5.5, -14.6, 0, y=y)
    posta(o, q, (('livro_aberto', 0.0, 0.05),))
    varalDeLuz(o, [(-4.0, 2.2), (0.6, -1.0), (5.4, 1.6)], 0.0)

    def pedras():
        b = bloco('pedras')
        for i, (x, z, r, h) in enumerate(((-16.6, -8.6, 2.0, 1.9), (-14.4, -9.8, 1.3, 1.0), (14.6, -9.4, 1.9, 1.7), (16.6, -7.6, 1.7, 2.4), (12.8, -10.6, 1.0, 0.7), (-17.8, -6.0, 1.5, 1.4))):
            pedregulho(b, (x, h * 0.2 - 0.4, z), (r, h, r * 0.85), 50 + i, tons=('TundraRock', 'SlateDark'), chao=-3.0)
            neve.monteNeve(b, x, h * 0.72 - 0.4, z, r * 0.66, r * 0.56, 0.42, i, 14)
    o.depois.append(pedras)
    placasDeGelo(o, (-7.0, -19.2, 1.0), (12.2, -17.0, 1.3), (14.2, -14.4, 0.9))
    chegadaPesca(o, 'PORTO DAS FOCAS', 'ELAS CHEGARAM PRIMEIRO', 'JumpOrange', [(0.2, 9), (0.4, 1), (0, -6.9)])
    chao_de(o).trilha([(0.3, 3.9), (-3.7, 3.43), (-5.87, 2.18)], 1.8, 'terra', solta=(1,), nome='caminho a', tons=('Gravel',))
    chao_de(o).trilha([(0.4, 4.2), (4.4, 3.33), (6.55, 2.33)], 1.8, 'terra', solta=(1,), nome='caminho b', tons=('Gravel',))
    o.posto(1.2, 9.4, 0, 'convidado')
    achado(o, 'Fishing', -3.2, 7.4)
    o.ponto(None, 'gancho', 'entrega', -1.6, 0, -2.6, 180, 0.8, 0.8, 0)
    o.ponto(None, 'saque', 'Fishing', 4.9, y, -18.0, 0, 0.6, 0)
    pinheiros(o, (-13.0, 8.6), (13.6, 8.2), (-7.2, 12.0), (8.6, 12.8), (16.4, 1.6), (-16.6, 2.4))
    montes(o, (-4.2, 10.8, 1.2, 1.8, 0.6), (6.2, 10.8, 1.2, 1.4, 0.6), (13.2, -3.8, 1.6, 1.2, 0.8))
    sitio(o, 'nivelado', 20, 8)
    o.vistas += [('chegada', (4, 1.9, 19), (-0.6, 0.6, -8)), ('mar', (-22, 1.6, -30), (0, -0.4, -9)), ('focas', (0.6, -0.4, -13.6), (-3, -1.6, -18.6), 17), ('iglu', (-3.4, 1.8, 4.4), (-8.6, 1.0, 0.4))]
    o.termina()


feitas = dict(serraria_neve=serraria_neve, torre_vigia_neve=torre_vigia_neve, pesca_gelo_a=pesca_gelo_a, pesca_gelo_b=pesca_gelo_b, pesca_gelo_c=pesca_gelo_c)


if __name__ == '__main__':
    for nome_, faz_ in feitas.items():
        if not args() or nome_ in args(): faz_()
