from LUGAR_ilha_estrada_kit import *
from LUGAR_ilha_postos import ilha_bombas
from OFICINA_acervo_tundra import *
from ABISMO_obra import telhado as telhado_
import OFICINA_acervo_tundra_estrada, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_mato
import OFICINA_acervo_mecanica as mec

for modulo_ in (OFICINA_acervo_tundra_estrada, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_mato):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

pintura('te_cromo', 'SteelGrayLight', 'SteelGrayLight', 'HullRed')
pintura('te_vinho', 'HullRed', 'HullRed', 'SteelGrayLight')
pintura('te_gelo', 'EyeWhite', 'EyeWhite', 'SteelGrayDark')
pintura('te_terra', 'RoofTileDark', 'RoofTileDark', 'PlasterCream')
pintura('te_creme', 'PlasterCream', 'PlasterOchre', 'SteelGrayDark')
meia('m_lanche', 'porto_creme', 'te_vinho', 1.15)
meia('m_mercado', 'porto_creme', 'te_terra', 1.1)
meia('m_cabana', 'porto_creme', 'est_tabua', 1.15)


def neva_leve(o, **op): neva(o, **dict(dict(degelo=0.0, grossura=0.3, gelo=0.55), **op))


def solto(o, nome, faz):
    def roda(): faz(bloco('verde_' + nome))
    o.depois.append(roda)


def montes(o, lista, nome='neve_monte'):
    def faz():
        for i, (x, z, r, h, e, g) in enumerate(lista):
            b = bloco('verde_%s_%d_%d' % (nome, round(x / 18), round(z / 18)))
            monte_neve(b, x, 0, z, r, h, i + 3, e, g)
            if h > 0.55:
                with b.frame(x, 0, z, g): b.casco([(math.cos(math.tau * q / 8) * r * e * f, y, math.sin(math.tau * q / 8) * r * f) for q in range(8) for f, y in ((0.92, -0.1), (0.5, h * 0.8))])
    o.depois.append(faz)


def beiras(o, linhas, larg=0.9, alto=0.42, nome='neve_beira'):
    def faz():
        for i, pts in enumerate(linhas):
            x, z = pts[0]
            beira_neve(bloco('verde_%s_%d_%d' % (nome, round(x / 18), round(z / 18))), pts, 0.0, larg, alto, (1,), i + 2)
    o.depois.append(faz)


def bolos(o, lista, nome='neve_topo'):
    def faz():
        for i, (x, y, z, w, d, alto, *g) in enumerate(lista): bolo_neve(bloco('verde_%s_%d_%d' % (nome, round(x / 18), round(z / 18))), x, y, z, w, d, alto, g[0] if g else 0, i + 1)
    o.depois.append(faz)


def pinheiros(o, lista):
    for i, (x, z, qual) in enumerate(lista): o.poe('te_pinheiro_' + qual, x, z, i * 67, semente=i)


def carro_soterrado(o, x, z, yaw, semente, fundo=0.42):
    o.poe('te_carro', x, z, yaw, semente=semente, y=0.03)

    def faz():
        b = bloco('verde_neve_carro_%d_%d' % (round(x / 18), round(z / 18)))
        with b.frame(x, 0, z, yaw):
            for u, w, r, h, e in ((-1.05, 0.6, 0.62, fundo, 2.6), (1.05, -0.5, 0.66, fundo * 1.1, 2.4), (0.2, 2.5, 0.6, fundo * 1.2, 1.6), (-0.2, -2.5, 0.6, fundo, 1.7)): monte_neve(b, u, 0, w, r, h, semente + round(u * 3 + w), e, 90 if abs(u) > 0.5 else 0)
    o.depois.append(faz)


def abobada(c, x0, x1, z0, z1, y, h, cor='SteelGrayLight', n=12, neve=0.26, costela=None):
    zc, rz = (z0 + z1) / 2, (z1 - z0) / 2
    secao = lambda x: [(x, y + math.sin(math.pi * i / n) * h, zc + math.cos(math.pi * i / n) * rz) for i in range(n + 1)]

    def faz(b):
        with jardim.dentro(b) as p: p.aneis([secao(x) for x in (x0, x1)], cor, (True, True), False)
        b.casco([q for x in (x0, x1) for q in secao(x)])
        if costela:
            m = max(1, round((x1 - x0) / 1.5))
            for q in range(m + 1):
                x = x0 + 0.3 + (x1 - x0 - 0.6) * q / m
                arco_ = lambda u, e: [(u, y + math.sin(math.pi * i / n) * (h + e), zc + math.cos(math.pi * i / n) * (rz + e)) for i in range(n + 1)]
                with jardim.dentro(b) as p: p.aneis([arco_(u, 0.035) + arco_(u, -0.04)[::-1] for u in (x - 0.05, x + 0.05)], costela, (True, True), False)
        if not neve: return
        m = max(4, round((x1 - x0) / 1.1))
        linhas = []
        for q in range(-1, m + 2):
            x = x0 - 0.04 + (x1 - x0 + 0.08) * max(0, min(m, q)) / m + (0.12 if q == 0 else -0.12 if q == m else 0)
            cheio = 0.25 if q in (-1, m + 1) else 1.0
            a0, a1 = 30 + 7 * math.sin(x * 1.9), 150 + 6 * math.sin(x * 1.3 + 2)
            cima, baixo = [], []
            for i in range(11):
                a = math.radians(a0 + (a1 - a0) * i / 10)
                e = neve * cheio * min(1.0, 0.25 + 3.2 * math.sin(math.pi * i / 10)) * (1 + 0.3 * math.sin(x * 1.1 + i * 0.8))
                cima.append((x, y + math.sin(a) * (h + e), zc + math.cos(a) * (rz + e * 0.9)))
                baixo.append((x, y + math.sin(a) * (h - 0.05), zc + math.cos(a) * (rz - 0.05)))
            linhas.append(cima + baixo[::-1])
        with jardim.dentro(b) as p: p.aneis(linhas, 'Snow', (True, True), True)
    depois(c, faz)


def asa_aurora(o, x, z, meia=11.4):
    zc, cw = lambda t: 2.9 * abs(t) ** 1.5, lambda t: 4.3 * (1 - 0.66 * abs(t) ** 1.25)
    yb, th = lambda t: 4.55 + 1.75 * abs(t) ** 1.7, lambda t: 0.56 - 0.36 * abs(t)

    def faz():
        b = bloco('asa')
        n = 18
        with b.frame(x, 0, z):
            def secao(t):
                a, w, y, e = zc(t), cw(t), yb(t), th(t)
                return [(t * meia, y + dy, a + dz) for dz, dy in ((-w, 0.06), (-w, e * 0.8), (-w + 0.25, e), (w - 0.25, e), (w, e * 0.8), (w + 0.07, e * 0.45), (w, 0.06), (w - 0.35, 0.0), (-w + 0.35, 0.0))]
            ts = [-1 + 2 * i / n for i in range(n + 1)]
            cores = ('LabTeal', 'EyeWhite', 'EyeWhite', 'EyeWhite', 'HullRed', 'LabTeal', 'EyeWhite', 'EyeWhite', 'EyeWhite')
            b.k.rings([secao(t) for t in ts], lambda i, q: cores[q], (True, True))
            for t0, t1 in zip(ts[::2], ts[2::2]): b.casco([q for t in (t0, t1) for k, q in enumerate(secao(t)) if k in (0, 1, 2, 3, 4, 6)])
            linhas = []
            for i, t in enumerate([-0.955] + [-0.93 + 1.86 * k / 16 for k in range(17)] + [0.955]):
                f = 0.3 if abs(t) > 0.95 else 1.0
                a, w, y, e = zc(t), cw(t) - 0.12, yb(t) + th(t), 0.3 * f
                r = lambda k: 1 + 0.32 * math.sin(t * 9 + k * 2.1)
                linhas.append([(t * meia, y + dy, a + dz * w * (1 + 0.05 * math.sin(t * 13 + dz * 4))) for dz, dy in ((-0.96, -0.05), (-1.0, e * 0.35), (-0.93, e * 0.85), (-0.5, e * r(1)), (0.0, e * r(2)), (0.5, e * r(3)), (0.86, e * 0.85), (0.94, e * 0.35), (0.9, -0.05))])
            with jardim.dentro(bloco('verde_neve_asa')) as p:
                with p.frame(x, 0, z): p.aneis(linhas, 'Snow', (True, True), True)
            for cor, dy, dz in (('LumeCyan', 0.36, 0.1), ('LightBladeGreen', 0.12, 0.07)): [b.g.tube((t0 * meia, yb(t0) + th(t0) * dy * 1.9, zc(t0) + cw(t0) + dz), (t1 * meia, yb(t1) + th(t1) * dy * 1.9, zc(t1) + cw(t1) + dz), 0.03, None, 6, cor, (True, True)) for t0, t1 in zip(ts, ts[1:])]
            for t in (-0.62, -0.36, 0.0, 0.36, 0.62):
                giro = math.degrees(math.atan2(yb(t + 0.02) - yb(t - 0.02), 0.04 * meia))
                for dz in (-0.45, 0.45):
                    with b.frame(t * meia, yb(t), zc(t) + dz * cw(t), 0, 0, giro):
                        b.d.tijolo(-0.24, -0.07, -0.8, 0.24, 0.02, 0.8, 'SteelGrayLight')
                        b.g.tijolo(-0.17, -0.085, -0.72, 0.17, -0.068, 0.72, 'Flash')
            for s in (-1, 1):
                for dz in (-1, 1):
                    pe, topo = Vector((s * 2.3, 0.2, dz * 0.5)), Vector((s * 3.1, yb(0.27) + 0.1, zc(0.27) + dz * 1.9))
                    b.k.tube(pe, topo, 0.2, 0.13, 10, 'LabTeal', (True, True))
                    b.k.tijolo(pe.x - 0.34, -0.5, pe.z - 0.34, pe.x + 0.34, 0.34, pe.z + 0.34, 'ConcreteDark')
                    for q0, q1 in ((0, 0.34), (0.34, 0.67), (0.67, 1)): b.casco([v + Vector((u * 0.17, 0, w * 0.17)) for v in (pe.lerp(topo, q0), pe.lerp(topo, q1)) for u in (-1, 1) for w in (-1, 1)])
        for u in (-0.55, 0, 0.55): spot('luz', x + u * meia, 4.3 + abs(u), z + 0.4, 0, (11, 2.0, 1.5), 'Flash')
    o.depois.append(faz)


def rodas_do_vagao(c, xs, zs):
    def faz(b):
        for x in xs:
            for z in zs:
                s = 1 if z > 0 else -1
                for u in (-0.75, 0.75):
                    b.k.rings([[(x + u + math.cos(math.tau * i / 16) * r, 0.4 + math.sin(math.tau * i / 16) * r, z + s * d) for i in range(16)] for r, d in ((0.4, -0.07), (0.4, 0.05), (0.33, 0.07), (0.3, 0.03), (0.12, 0.04), (0.1, 0.1), (0.03, 0.12))], lambda i, q: 'SteelGrayLight' if i == 1 else 'EyeBlack', (True, True))
                b.k.tijolo(x - 1.15, 0.34, z + s * 0.08, x + 1.15, 0.5, z + s * 0.18, 'SteelGrayDark')
                for u in (-0.4, 0.4): b.k.tijolo(x + u - 0.07, 0.44, z + s * 0.02, x + u + 0.07, 0.95, z + s * 0.16, 'SteelGrayDark')
            b.solido(x - 1.2, -0.1, min(zs) - 0.1, x + 1.2, 0.8, max(zs) + 0.1)
            b.k.tijolo(x - 0.9, 0.26, min(zs) + 0.1, x + 0.9, 0.52, max(zs) - 0.1, 'EyeBlack')
        for z in (min(zs), max(zs)):
            b.k.tijolo(-8.4, -0.12, z - 0.05, 8.4, 0.02, z + 0.05, 'Rust')
        for i in range(17): b.k.tijolo(-8.2 + i * 1.02, -0.3, min(zs) - 0.4, -7.95 + i * 1.02, -0.06, max(zs) + 0.4, 'WoodDark')
    depois(c, faz)


def vagao_aurora(o):
    c = o.corpo('vagao', -12.0, -7.4, fora=[(1.72, 'te_vinho'), (None, 'te_cromo')], te=0.25, moderno=True, cor_soco='EyeBlack')
    s = c.sala('vagao', -7.4, 7.4, -2.3, 2.7, 0.9, 2.9, piso='ladrilho_vinho', parede='m_lanche', teto='EyeWhite', cobre=0.2, laje=0.45)
    coz = c.sala('cozinha', -3.4, 3.4, -6.4, -2.65, 0.9, 2.9, piso='branco', parede='m_banho', teto='PlasterWhite', cobre=0.35, fundo=2.3)
    dq = c.sala('plataforma', -5.0, 5.0, 2.95, 4.9, 0.9, ceu=True, piso='tabua', fundo=1.9)
    c.solido(-7.2, 7.2, -2.1, 2.5, -1.2, 0.46, 'EyeBlack')
    c.solido(-4.9, 4.9, -2.72, 3.0, -1.2, 0.46, 'EyeBlack')
    c.porta('vagao', 'plataforma', 'n', 0, 1.5, 2.45)
    for x in (-5.75, -2.95, 2.95, 5.75): c.janela('vagao', 'n', x, 2.2, 1.35, 1.0, 'janela_reta')
    for x in (-5.4, 5.4): c.janela('vagao', 's', x, 2.4, 1.1, 1.2, 'janela_reta')
    c.abre('vagao', 'cozinha', 's', 1.4, 1.5, 2.45, tipo='vao')
    c.janela('cozinha', 's', -1.8, 1.6, 1.0, 1.25)
    c.escada('fora', 'plataforma', 0, 6.1, 's', 2.4, material='madeira', guarda='madeira')
    c.guardas.append(('madeira', [[(-1.35, 0.9, 4.8), (-4.9, 0.9, 4.8), (-4.9, 0.9, 3.05)]]))
    c.guardas.append(('madeira', [[(1.35, 0.9, 4.8), (4.9, 0.9, 4.8), (4.9, 0.9, 3.05)]]))
    pinta_portas(c, 'HullRed', 'PlasterWhite')
    abobada(c, -7.95, 7.95, -2.75, 3.15, 3.98, 1.0, 'SteelGrayLight', costela='SteelGrayDark')
    for s_ in (-1, 1): listras(c, *sorted((s_ * 0.98, s_ * 7.65)), 1.72, 2.95)
    c.solido(-4.0, 4.0, -6.95, -2.9, 4.15, 4.35, 'SteelGrayDark', fora=True)
    rodas_do_vagao(c, (-6.2, 6.2), (-2.0, 2.4))
    letreiro(c, 'LANCHONETE EXPRESSO', 0, 4.62, 3.06, 0, 6.4, 0.62, 'BossReserved02', 'HotSpark', aceso=True, moldura='SteelGrayLight', luz=False)

    def apoio(b):
        for x in (-2.8, 2.8): b.k.tijolo(x - 0.06, 3.9, 2.9, x + 0.06, 4.7, 3.1, 'SteelGrayDark')
        for cor, y in (('LumeCyan', 3.78), ('BorealPink', 3.9)): b.g.tube((-7.6, y, 2.99), (7.6, y, 2.99), 0.025, None, 6, cor, (True, True))
        b.k.tube((-2.4, 4.2, -5.4), (-2.4, 5.6, -5.4), 0.16, None, 10, 'SteelGrayDark', (True, True))
        b.k.tube((-2.4, 5.55, -5.4), (-2.4, 5.72, -5.4), 0.26, 0.05, 10, 'SteelGrayLight', (True, True))
    depois(c, apoio)
    o.ponto(None, 'fumaca', '', -14.4, 5.8, -12.8, 0, 0.35, 6)
    bs = [s.poe('te_balcao_lanche', x, -0.95, 0, semente=0) for x in (-4.8, -2.8, -0.8, 3.7)]
    for x in (-5.4, -4.5, -3.5, -2.4, -1.5, -0.5, 3.1, 4.2): s.poe('banqueta_bar', x, -0.32, 0, semente=0)
    posta(o, bs[0], (('garrafas', -0.5, 0.0), ('prato', 0.3, 0.1)))
    posta(o, bs[1], (('cesto_pao', 0.0, 0.0),))
    posta(o, bs[2], (('caneca', -0.3, 0.12), ('com_registradora', 0.5, 0.0, 180)))
    posta(o, bs[3], (('maquina_cafe', -0.4, 0.0), ('caneca', 0.4, 0.1)))
    for x in (-6.0, -3.35, 3.35, 6.0):
        s.poe('te_banco_lanche', x - 0.98, 2.0, 90, semente=0)
        s.poe('te_banco_lanche', x + 0.98, 2.0, -90, semente=0)
        m = s.poe('com_mesa_bar', x, 2.2, 0, semente=0)
    s.encosta('com_jukebox', 'l', -0.35)
    s.encosta('est_cartaz_filme', 'o', 0.2, y=1.2, semente=1)
    s.encosta('prateleira_parede', 's', -1.6, y=1.5)
    s.encosta('relogio_parede', 's', 2.6, y=1.9)
    lustra(s, ((-5.2, 0.4), (-1.8, 0.4), (1.8, 0.4), (5.2, 0.4)), nome='com_pendente', alcance=7.5, forca=1.6)
    coz.encosta('fogao_industrial', 's', 0.5)
    coz.encosta('pia_inox', 's', 2.3)
    coz.encosta('geladeira_cidade', 'o', -5.9, semente=0)
    coz.encosta('armario_cozinha_baixo', 'o', -4.6)
    coz.caixa_saque('mercado', 'l', -4.0)
    coz.saque(0.6, -4.3, 'Kitchen')
    lustra(coz, ((0, -4.5),), nome='civ_luminaria')
    s.saque(-6.9, 0.5, 'Kitchen')
    s.posto(1.9, 0.5, 0, 'guarda')
    dq.luz(-3.0, 2.3, 4.0, 'TorchGlow', 8, 1.5)
    dq.luz(3.0, 2.3, 4.0, 'TorchGlow', 8, 1.5)
    dq.poe('p_banco_praca', 3.3, 3.5, 0)
    return c


def listras(c, x0, x1, y, z, cores=('EyeWhite', 'LabTeal'), h=0.08, sai=0.04):
    def faz(b):
        for i, cor in enumerate(cores): b.d.tijolo(x0, y + i * h, z, x1, y + (i + 1) * h - 0.015, z + sai, cor, sem='')
    depois(c, faz)


def oficina_aurora(o):
    c = o.corpo('oficina', 13.0, -7.4, fora=[(1.0, 'est_petroleo'), (None, 'est_cal')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('oficina', -5.6, 6.0, -4.6, 4.2, 0.12, 4.5, piso='cimento_liso', parede='m_oficina', teto='SteelGrayLight', vigas='z')
    l = c.sala('loja', -12.2, -5.95, -1.6, 4.2, 0.12, 3.2, piso='granilite', parede='m_diner', teto='PlasterWhite')
    e = c.sala('escritorio', -12.2, -5.95, -5.6, -2.0, 0.12, 3.2, piso='taco', parede='m_laranja', teto='PlasterWhite')
    for x in (-2.9, 2.6): c.abre('oficina', 'fora', 'n', x, 4.0, 3.5, tipo='portao')
    c.porta('loja', 'oficina', 'l', 2.4, 1.3, 2.5)
    c.porta('loja', 'fora', 'n', -7.4, 1.4, 2.5)
    c.janela('loja', 'n', -10.4, 2.8, 2.1, 0.5, 'janela_reta')
    c.janela('loja', 'o', 1.6, 2.6, 1.7, 0.9, 'janela_reta')
    c.porta('loja', 'escritorio', 's', -9.2, 1.3, 2.5)
    c.janela('escritorio', 'o', -3.8, 1.5, 1.3, 1.0)
    for x in (-3.0, 3.0): c.janela('oficina', 's', x, 2.4, 1.0, 2.4, 'janela_reta')
    c.porta('oficina', 'fora', 'l', 2.4, 1.3, 2.5)
    c.friso(-12.2, -5.95, -5.6, 4.2, 3.9, 0.5, 0.12, 'EyeWhite')
    c.solido(-12.9, -5.9, 4.5, 6.0, 3.05, 3.3, 'LabTeal', fora=True)
    c.solido(-5.6, 6.0, -3.4, 3.0, 5.12, 6.2, 'SteelGrayLight')
    abobada(c, -6.15, 6.55, -5.15, 4.75, 5.1, 1.7, 'SteelGrayLight', 14, 0.3, 'SteelGrayDark')
    pinta_portas(c, 'JumpOrange', 'PlasterWhite', servico='ferro')
    calhas(c, [(x, -4.96, 180, 4.7) for x in (-5.4, 5.8)] + [(6.36, -3.6, 90, 4.7), (-9.2, -5.96, 180, 3.5)])
    pintado(c, 'POSTO AURORA', 0.1, 1.25, -4.96, 180, 4.4, 1.0, 'LabTeal', 'EyeWhite', 'ABERTO ATÉ O SOL VOLTAR', 'MechaYellow')
    letreiro(c, 'OFICINA AURORA', 0, 4.35, 4.55, 0, 6.0, 0.72, 'BossReserved02', 'LumeCyan', aceso=True, moldura='EyeWhite', luz=False)
    letreiro(c, 'CAIXA · GELO · CORRENTE', -9.1, 3.62, 4.56, 0, 5.4, 0.46, 'HullRed', 'EyeWhite', moldura='EyeWhite', luz=False)
    s.poe('est_elevador_carro', -2.9, -0.2, 0, semente=0)
    s.encosta('bancada_oficina', 's', -4.4)
    s.encosta('compressor', 's', 0.2)
    s.encosta('est_expositor_pneus', 'l', -2.6)
    s.encosta('estante_aco', 's', 4.4, semente=1)
    s.poe('te_moto_neve', 2.7, -0.9, 200, semente=1)
    s.poe('caixa_ferramentas', 1.5, 0.3, 20)
    s.encosta('tambor', 'l', 0.3, semente=0)
    s.encosta('extintor', 'o', -3.4, y=0.95)
    for x in (-2.9, 2.7): s.teto('luminaria_teto', x, 2.6, 90, cor='Flash', alcance=10, forca=2.0)
    s.teto('luminaria_teto', 0.2, -2.4, 0, cor='Flash', alcance=10, forca=1.9)
    s.caixa_saque('ferramentas', 's', 2.4)
    s.saque(0.2, 1.8, 'Garage')
    s.saque(4.8, 0.9, 'Tools')
    s.posto(0.2, 0.4, 0, 'guarda')
    o.ponto(l, 'gancho', 'entrega', -8.9, 0.12, 0.6, 90)
    b1 = l.poe('com_balcao', -7.3, 0.5, -90, semente=2)
    posta(o, b1, (('com_registradora', 0.3, 0.0, 180), ('telefone', -0.5, 0.0)))
    l.poe('com_gondola', -10.1, 1.5, 0, semente=0)
    l.encosta('maquina_refri', 's', -11.0, semente=0)
    lustra(l, ((-9.2, 2.4),), nome='civ_luminaria')
    l.saque(-9.0, 2.6, 'Market')
    m = e.poe('mesa_escritorio', -10.6, -4.2, 90, semente=1)
    e.poe('cadeira_escritorio', -9.7, -4.2, -90)
    posta(o, m, (('luminaria_mesa', 0.5, 0.0), ('calculadora', 0.0, 0.0)))
    e.encosta('cofre_pequeno', 's', -6.6)
    e.encosta('arquivo_aco', 'l', -3.6)
    e.encosta('mapa_parede', 's', -9.0, y=1.2)
    lustra(e, ((-9.0, -3.8),), alcance=7)
    e.saque(-8.2, -4.4, 'Office')
    return c


@lugar
def posto_aurora():
    o = Obra('posto_aurora', 'TUNDRA/', 'Posto Aurora')
    sitio(o, 'nivelado', 28, 13)
    vag, ofi = vagao_aurora(o), oficina_aurora(o)
    asa_aurora(o, 0, 9.4)
    chao = Chao(o, raio=2.8)
    chao.rua([(0, 28.0), (0, 14)], 7, 'asfalto')
    chao.portao(0, 27.4, 0, 7)
    chao.praca((-19.6, 21.0, 1.4, 18.6), 'asfalto', nome='patio')
    chao.praca((8.0, 17.7, -2.8, 1.4), 'concreto', raio=0.0, nome='entrada da oficina')
    chao.praca((0.8, 7.6, -2.8, 1.4), 'cimento', raio=0.0, alto=0.08, nome='calcada da loja')
    chao.praca((-15.4, -8.6, -1.1, 1.4), 'cimento', raio=0.0, alto=0.08, nome='pe da plataforma')
    chao.liga(ofi, 'oficina', 'l', via=[(21.4, -5.0)], ate=(20.4, 2.4))
    ilha_bombas(o, 'ilha_a', -5.4, 9.4, 6.4, (('est_bomba_moderna', -1.8, 0), ('est_bomba_moderna', 1.8, 2)), faixa='LabTeal')
    ilha_bombas(o, 'ilha_b', 5.4, 9.4, 6.4, (('est_bomba_moderna', -1.8, 2), ('est_bomba_moderna', 1.8, 0)), faixa='LabTeal')
    for x in (-5.4, 5.4): o.poe('lixeira_rua', x, 9.4, 0, y=0.2, livre='entre as bombas, em cima da ilha')
    o.poe('te_letreiro_aurora', -10.6, 21.8, 12)
    for x, i in ((10.0, 0), (10.7, 2), (16.9, 1)): o.poe('tambor', x, -12.9, 0, semente=i)
    o.poe('tu_lenha', -17.0, -11.0, 180)
    o.poe('p_lixeira_rua', -7.6, -11.0, 180)
    o.poe('est_calibrador', 12.6, 17.6, 180)
    o.poe('p_orelhao', 1.5, -1.9, 0)
    o.poe('te_moto_neve', -17.4, 4.2, 150, semente=0)
    o.poe('te_boneco_neve', -5.6, 1.9, 20)
    o.poe('est_pilha_pneus', 20.0, 3.6, 30, semente=0)
    o.poe('mastro_bandeira', 10.4, 21.0, 90)
    veiculo(o, 'carro', 12.4, 9.0, 0)
    carro_soterrado(o, 17.8, 10.6, 8, 2)
    carro_soterrado(o, -16.2, 12.4, 95, 4)
    for x in (10.4, 14.6): chao.risca([(x, 6.6), (x, 12.4)], 0.12)
    for z in (6.2, 12.6): chao.risca([(-1.4, z), (1.4, z)], 0.3, 'MechaYellow')
    for x, z in ((8.4, 20.2), (-19.0, 19.6)): o.poe('p_poste_rua', x, z, 180, semente=1)
    pinheiros(o, ((-23.6, 6.0, 'a'), (-22.4, -8.6, 'b'), (-3.0, -13.6, 'a'), (23.8, -9.4, 'a'), (24.4, 12.6, 'b'), (-20.6, -14.6, 'c'), (4.8, -17.0, 'b')))
    beiras(o, ([(-20.4, 2.4), (-20.4, 18.4)], [(-17.0, 19.4), (-13.8, 19.4)], [(-7.0, 19.5), (-4.6, 21.0), (-4.3, 26.2)], [(4.3, 26.2), (4.6, 21.0), (7.6, 19.4), (20.8, 19.4)], [(21.9, 17.6), (21.9, 4.4)]))
    montes(o, ((-20.6, 0.2, 1.4, 0.9, 1.4, 30), (22.0, 1.0, 1.3, 0.8, 1.2, 0), (-3.4, 2.0 - 5.6, 1.2, 0.7, 1.3, 90), (-4.9, 25.4, 1.0, 0.6, 1.0, 0), (6.4, 21.6, 1.2, 0.8, 1.4, 60), (-13.4, 23.6, 1.1, 0.5, 1.5, 0), (19.8, -15.4, 1.6, 0.8, 1.3, 0)))
    bolos(o, ((3.85, 3.82, -8.1, 6.6, 9.8, 0.26), (3.6, 3.3, -2.2, 6.7, 1.3, 0.2), (-12.0, 4.35, -12.3, 7.6, 3.8, 0.24)))
    for x, y, z, cor in ((10.1, 3.6, -1.4, 'Flash'), (15.6, 3.6, -1.4, 'Flash'), (4.0, 2.8, -1.4, 'TorchGlow'), (-12.0, 3.4, 0.4, 'TorchGlow'), (-9.8, 3.0, 23.6, 'LumeCyan')): o.ponto(None, 'luz', cor, x, y, z, 0, 10, 1.8, 1.5)
    o.posto(-0.6, 3.6, 0, 'guarda')
    o.posto(9.0, 15.4, 30, 'guarda')
    o.ponto(None, 'saque', 'Garage', 9.2, 0.07, 4.4, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Outdoor', -18.4, 0.07, 8.0, 0, 0.6, 0)
    neva_leve(o)
    o.vistas += [('chegada', (7, 1.8, 36), (-1, 3.6, 0), 20), ('bombas', (-12.4, 1.75, 16.4), (3, 2.2, 4), 15), ('longe', (38, 9, 38), (0, 3, 0), 30), ('vagao', (-6.0, 1.75, 4.4), (-13, 2.2, -5), 15), ('totem', (-4.0, 1.75, 30.0), (-11, 4.6, 20), 15), ('fundos', (-24, 5.0, -26), (0, 2, -6), 20)]
    o.saque_nas_salas({'oficina/loja': ('Market', 10), 'vagao/vagao': ('Kitchen', 4)})
    o.termina()


def hotel_fim(o):
    c = o.corpo('hotel', -9.0, -9.6, fora=[(0.7, 'pedra_neve'), (3.1, 'tora_escura'), (None, 'tabua_vermelha')], te=0.4, moderno=True, cor_soco='CastleStoneDark')
    s = c.sala('salao', -7.0, 2.0, -5.7, 5.7, 0.2, 3.4, piso='tabua', parede='m_cabana', teto='PlankLight', vigas='z')
    co = c.sala('cozinha', 2.4, 7.0, -5.7, -0.4, 0.2, 3.4, piso='ladrilho_vinho', parede='m_banho', teto='PlasterWhite')
    me = c.sala('emporio', 2.4, 7.0, 0.0, 5.7, 0.2, 3.4, piso='tabua', parede='est_tabua', teto='PlankLight', vigas='x')
    ve = c.sala('vestibulo', -4.7, -1.7, 6.1, 8.5, 0.2, 2.9, piso='tabua', parede='tora', teto='PlankLight')
    ha = c.sala('corredor', -2.0, 2.0, -5.7, 5.7, 4.1, 2.9, piso='tabua', parede='m_ocre', teto='PlankLight')
    qs = [c.sala('quarto_%d' % (i + 1), x0, x1, z0, z1, 4.1, 2.9, piso='tabua', parede=('m_quarto', 'm_rosa', 'm_ocre', 'm_madeira')[i], teto='PlankLight') for i, (x0, x1, z0, z1) in enumerate(((-7.0, -2.4, 1.0, 5.7), (2.4, 7.0, 1.0, 5.7), (-7.0, -2.4, -5.7, 0.6), (2.4, 7.0, -5.7, 0.6)))]
    c.soco(-7.0, 7.0, -5.7, 5.7)
    c.porta('vestibulo', 'fora', 'n', -3.2, 1.4, 2.5)
    c.porta('salao', 'vestibulo', 'n', -3.2, 1.4, 2.5)
    c.abre('salao', 'emporio', 'l', 3.2, 2.0, 2.7, tipo='vao')
    c.porta('cozinha', 'emporio', 'n', 5.6, 1.25, 2.5)
    c.porta('cozinha', 'fora', 'l', -3.0, 1.3, 2.5)
    c.janela('salao', 'n', 0.4, 1.7, 1.5)
    c.janela('salao', 'n', -6.0, 1.2, 1.5)
    c.janela('salao', 'o', -3.4, 1.7, 1.4)
    c.janela('salao', 'o', 4.0, 1.7, 1.4)
    c.janela('emporio', 'n', 4.7, 2.4, 1.7)
    c.janela('emporio', 'l', 2.8, 1.8, 1.5)
    c.janela('cozinha', 's', 4.7, 1.8, 1.1, 1.25)
    c.escada('salao', 'corredor', 0.92, -1.1, 's', 1.6, forma='U', vira='d', material='madeira', guarda='madeira')
    for i, (l, u) in enumerate((('o', 2.4), ('l', 2.4), ('o', -0.25), ('l', -0.25))): c.porta('corredor', 'quarto_%d' % (i + 1), l, u, 1.25, 2.5)
    c.janela('corredor', 'n', 0, 1.8, 1.5)
    for i, (x, l) in enumerate(((-4.7, 'n'), (4.7, 'n'), (-4.7, 's'), (4.7, 's'))): c.janela('quarto_%d' % (i + 1), l, x, 1.8, 1.4)
    for i, (l, z) in enumerate((('o', 3.4), ('l', 3.4), ('o', -2.6), ('l', -2.6))): c.janela('quarto_%d' % (i + 1), l, z, 1.6, 1.4)
    c.telhado(-7.0, 7.0, -5.7, 5.7, 7.5, 4.0, 'x', 'escama', 0.75)
    calhas(c, [(x, -6.12, 180, 6.8) for x in (-6.9, 1.6)] + [(7.42, 5.3, 90, 6.8)], 'CopperWorn')
    c.telhado(-4.7, -1.7, 6.1, 8.5, 3.6, 1.5, 'z', 'escama', 0.45, abas=(False, True))
    pinta_portas(c, 'PaintGreen', 'WoodLight')
    letreiro(c, 'HOTEL FIM DA ESTRADA', 0.0, 4.02, 6.12, 0, 8.0, 0.62, 'WoodDark', 'HotSpark', aceso=True, moldura='HullRed', luz=False)
    placa(o, 2.25, 1.9, 6.115, 0, 'EMPÓRIO', 1.0, 0.5, corpo=c, sub='E CORRENTE', fundo='PlankLight', letra='HullRed')
    s.lareira('o', 1.4, ate=12.0)
    bs = [s.poe('com_balcao', x, -3.6, 0, semente=2) for x in (-5.8, -3.8)]
    posta(o, bs[1], (('com_registradora', 0.5, 0.0, 180), ('caneca', -0.4, 0.1)))
    posta(o, bs[0], (('garrafas', 0.0, 0.0),))
    s.encosta('com_garrafeira', 's', -5.0, semente=0)
    for x in (-6.2, -5.2, -4.2, -3.2): s.poe('banqueta_alta', x, -2.95)
    s.poe('te_tapete_urso', -4.9, 1.4, 90, semente=0)
    s.poe('poltrona_sala', -4.9, 3.25, 190, semente=0)
    s.poe('poltrona_sala', -3.3, 2.9, 215, semente=0)
    for x, z in ((-3.5, -1.1), (-0.8, 4.4)):
        m = s.poe('mesa_redonda', x, z, 0, semente=0)
        volta(s, m, 'ed', 'com_cadeira', semente=1)
        posta(o, m, (('caneca', 0.15, 0.1), ('prato', -0.15, -0.1)))
    s.encosta('te_raquetes', 'o', -1.1, y=1.6)
    for x, z in ((-4.6, -1.0), (-4.6, 3.6)): s.teto('est_lustre_roda', x, z)
    s.poe('com_sinuca', -1.35, 1.5, 0)
    for x, z in ((-1.35, 1.5), (0.4, 4.3)): s.teto('com_pendente', x, z, cor='PlasterCream', alcance=8, forca=1.8)
    s.encosta('com_piano', 'o', -1.1)
    s.encosta('mato_trofeu', 'n', -4.66, y=1.75, semente=1)
    s.encosta('tu_chifre', 'n', -1.5, y=1.7)
    s.encosta('tu_cabide', 'l', 0.9, y=0.65, semente=1)
    s.encosta('tu_esquis_parede', 'l', 4.95, y=0.5)
    s.encosta('com_estante_livros', 's', -3.1)
    s.poe('pilha_lenha', -6.66, 3.4, 90)
    s.saque(1.3, 4.9, 'Living')
    s.posto(1.0, 1.3, 0, 'guarda')
    ve.encosta('te_botas', 'o', 7.4)
    ve.encosta('com_arandela', 'l', 7.3, y=1.7)
    ve.luz(0 - 3.2, 2.3, 7.3, 'TorchGlow', 6, 1.4)
    co.encosta('fogao_lenha', 's', 3.2)
    co.encosta('pia_cozinha', 'l', -4.9)
    co.encosta('geladeira_cidade', 'l', -1.5, semente=0)
    co.poe('mesa_cozinha', 5.0, -2.8, 90)
    co.caixa_saque('mercado', 'o', -2.0)
    co.saque(4.0, -3.6, 'Kitchen')
    lustra(co, ((4.7, -3.0),))
    b1 = me.poe('com_balcao', 5.6, 2.1, 0, semente=2)
    posta(o, b1, (('com_registradora', 0.4, 0.0, 180),))
    me.encosta('estante_potes', 'l', 4.7)
    me.encosta('com_sapatos', 'o', 1.0)
    lustra(me, ((4.7, 3.4),))
    o.ponto(me, 'gancho', 'entrega', 4.0, 0.2, 3.6, 180)
    me.saque(4.4, 4.4, 'Market')
    for i, q in enumerate(qs):
        x0, x1, z0, z1 = q.caixa
        lado, xm, zm = ('n', 's')[i > 1], (x0 + x1) / 2, (z0 + z1) / 2
        oe = 'ol'[i % 2]
        u = {0: 1.95, 1: 1.95, 2: -4.6, 3: -4.6}[i]
        cama(q, oe, u, casal=i != 2, semente=i, criados=(1 if i < 2 else 1,), quadro=False)
        q.encosta('comoda', lado, x0 + 0.85 if i % 2 else x1 - 0.85) if i < 2 else q.encosta('guarda_roupa', 'n', x1 - 1.1 if i % 2 else x0 + 1.1)
        q.poe('com_tapete', xm, zm + (0.4 if i < 2 else 0.6), 90, semente=i)
        lustra(q, ((xm, zm),), alcance=7, forca=1.6)
        q.saque(xm + (0.6 if i % 2 else -0.6) * -1, zm + 0.3, 'Bedroom')
    qs[3].caixa_saque('roupas', 's', 3.15)
    lustra(ha, ((0, 2.6),), alcance=8)
    ha.poe('tapete_corredor', 0, 3.4, 0)
    ha.luz(0, 2.3, -3.4, 'TorchGlow', 9, 1.9)
    ha.posto(0, 4.2, 180, 'guarda')
    return c


def borracharia_fim(o):
    c = o.corpo('borracharia', 12.6, -9.6, fora=[(1.0, 'est_amarelo'), (None, 'est_tijolo')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('galpao', -5.6, 5.6, -4.0, 4.0, 0.12, 4.0, piso='cimento', parede='m_oficina', teto='SteelGrayLight', vigas='z')
    c.abre('galpao', 'fora', 'n', -2.4, 4.4, 3.4, tipo='portao')
    c.porta('galpao', 'fora', 'n', 3.6, 1.3, 2.5)
    for x in (-2.8, 2.4): c.janela('galpao', 's', x, 1.8, 1.1, 1.8)
    c.janela('galpao', 'l', 0.6, 1.8, 1.2, 1.5)
    c.telhado(-5.6, 5.6, -4.0, 4.0, 4.62, 2.0, 'x', 'ardosia', 0.7)
    pinta_portas(c, 'HullRed')
    letreiro(c, 'BORRACHARIA DO LINO', 0, 4.1, 4.36, 0, 6.4, 0.56, 'MechaYellow', 'EyeBlack', moldura='EyeBlack', luz=False)
    pintado(c, 'FUROU AQUI', 0, 2.0, -4.36, 180, 2.0, 0.8, 'MechaYellow', 'EyeBlack', 'CONSERTO AQUI')
    s.encosta('bancada_oficina', 's', -0.2)
    s.poe('est_desmonta_pneu', 1.4, 1.2, -90)
    s.encosta('compressor', 'l', -1.4)
    s.encosta('est_expositor_pneus', 'o', -1.2)
    s.encosta('est_pilha_pneus', 's', -4.6, semente=1)
    s.encosta('tanque_roupa', 'o', 2.4)
    for x in (-2.6, 2.6): s.teto('luminaria_teto', x, 0.4, 90, cor='Flash', alcance=10, forca=1.9)
    s.caixa_saque('ferramentas', 's', 4.4)
    s.saque(-1.0, -0.4, 'Garage')
    s.saque(4.2, 0.6, 'Tools')
    s.posto(-2.2, 1.4, 0, 'guarda')
    return c


def coberta_tora(o, x, z, yaw, w, d, alto, sobe, nome, placas=(), e='escama', pilares=None):
    def faz():
        b = bloco(nome)
        with b.frame(x, 0, z, yaw):
            for px in (-w / 2, w / 2):
                for pz in (-d / 2, d / 2):
                    b.k.tijolo(px - 0.26, -0.5, pz - 0.26, px + 0.26, 0.6, pz + 0.26, 'CastleStoneDark')
                    b.k.tube((px, 0.55, pz), (px, alto - 0.2, pz), 0.17, 0.15, 10, 'BarkLight', (True, True))
                    b.solido(px - 0.2, -0.5, pz - 0.2, px + 0.2, alto, pz + 0.2)
                    for sx, sz in ((-1 if px > 0 else 1, 0), (0, -1 if pz > 0 else 1)): b.d.viga((px, alto - 1.2, pz), (px + sx * 0.9, alto - 0.24, pz + sz * 0.9), 0.11, 0.13, 'WoodDark', 0)
            for s_ in (-1, 1):
                b.k.tube((-w / 2 - 0.45, alto - 0.2, s_ * d / 2), (w / 2 + 0.45, alto - 0.2, s_ * d / 2), 0.15, None, 10, 'BarkLight', (True, True))
                b.k.tube((s_ * w / 2, alto - 0.2, -d / 2 - 0.1), (s_ * w / 2, alto - 0.2, d / 2 + 0.1), 0.14, None, 10, 'BarkLight', (True, True))
                b.d.tube((s_ * w / 2, alto - 0.2, 0), (s_ * w / 2, alto + sobe - 0.16, 0), 0.1, None, 8, 'BarkLight', (True, True))
                for q in (-1, 1): b.d.tube((s_ * w / 2, alto - 0.14, q * (d / 2 - 0.25)), (s_ * w / 2, alto + sobe - 0.34, q * 0.1), 0.085, None, 8, 'BarkLight', (True, True))
            telhado_(b, -w / 2, w / 2, -d / 2, d / 2, alto + 0.08, sobe, 'x', e, 0.75, None, 0.3, ponta=False, ergue=0.1)
            for texto, sub, lado, larg, h in placas:
                with b.frame(0, 0, 0, lado):
                    zf, ym = (d if lado in (0, 180) else w) / 2 + 0.12, alto - 0.22 - h / 2
                    b.k.tijolo(-larg / 2, ym - h / 2, zf, larg / 2, ym + h / 2, zf + 0.07, 'WoodDark')
                    escrita(b, texto, 0, ym + (h * 0.14 if sub else 0), zf + 0.082, 0, h * (0.42 if sub else 0.55), 'HotSpark', 'g', larg * 0.86)
                    if sub: escrita(b, sub, 0, ym - h * 0.3, zf + 0.082, 0, h * 0.2, 'EyeWhite', 'd', larg * 0.84)
        spot('luz', x, alto - 0.7, z, 0, (11, 2.1, 1.5), 'TorchGlow')
        with b.frame(x, alto, z, yaw):
            b.d.tube((-w / 2, -0.2, 0), (w / 2, -0.2, 0), 0.1, None, 8, 'BarkLight', (True, True))
            desenha(b, 'lanterna_teto', 0, -0.27, 0, 0)
    o.depois.insert(0, faz)


@lugar
def posto_fim():
    o = Obra('posto_fim', 'TUNDRA/', 'Posto do Fim da Estrada')
    sitio(o, 'nivelado', 28, 13)
    casa_, lino = hotel_fim(o), borracharia_fim(o)
    coberta_tora(o, 2.4, 9.2, 90, 7.4, 6.4, 4.1, 1.9, 'coberta', (('GASOLINA', 'A ÚLTIMA ATÉ LUGAR NENHUM', 90, 4.4, 0.8), ('GASOLINA', 'PAGUE ANTES', -90, 4.4, 0.8)))
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 28.0), (0, 13)], 7, 'estrada_terra')
    chao.portao(0, 27.4, 0, 7)
    chao.praca((-19.6, 21.0, 1.6, 17.8), 'terra', nome='patio')
    chao.praca((7.4, 13.4, -5.2, 1.6), 'terra', raio=0.0, nome='entrada da borracharia')
    chao.liga(casa_, 'vestibulo', 'n', piso='laje_rasa')
    chao.liga(lino, 'galpao', 'n', 3.6, piso='terra')
    chao.liga(casa_, 'cozinha', 'l', piso='terra', via=[(1.6, -12.6), (2.6, -6.0)], ate=(2.8, 1.9))
    ilha_bombas(o, 'ilha_velha', 2.4, 9.2, 5.2, (('est_bomba_antiga', -1.2, 0), ('est_bomba_antiga', 1.2, 1)), faixa='HullRed', topo=0.24)
    o.poe('te_urso', -9.4, 0.4, 14, livre='de pé na neve, ao lado da porta do hotel')
    o.poe('te_tanqueiro', 15.4, 9.6, 196)
    o.poe('te_guincho', -15.0, 10.4, 130)
    o.poe('est_calibrador', 7.4, 16.6, 180)
    o.poe('est_pilha_pneus', 18.8, -3.6, 0, semente=0)
    o.poe('est_pilha_pneus', 7.0, -3.4, 40, semente=2)
    o.poe('tu_lenha', -17.0, -11.6, -90)
    o.poe('tu_lenha', -17.0, -13.6, -90)
    o.poe('tu_lenha', -10.8, -16.3, 180)
    o.poe('tu_barril', -6.0, -16.4, 0)
    o.poe('tambor', 10.0, -14.5, 0, semente=0)
    o.poe('tambor', 10.7, -14.5, 0, semente=2)
    o.poe('est_pilha_pneus', 15.4, -14.9, 90, semente=1)
    o.poe('te_treno', -5.0, 0.6, 80, semente=1)
    o.poe('banco_cidade', -15.2, 0.6, 0)
    veiculo(o, 'carro', 8.6, 4.2, 90)
    for x, z in ((-7.6, 19.6), (12.6, 19.8), (20.6, -1.2)): o.poe('p_poste_rua', x, z, 180, semente=0)
    pinheiros(o, ((-24.0, 4.0, 'a'), (-23.0, -13.0, 'a'), (-8.0, -21.4, 'b'), (4.6, -19.6, 'a'), (22.4, -15.0, 'b'), (24.6, 4.8, 'a'), (-20.4, 17.2, 'c'), (-3.4 - 21.2, -4.6, 'c')))
    beiras(o, ([(-20.4, 3.6), (-20.4, 16.0)], [(-17.6, 18.7), (-6.4, 18.8), (-4.4, 20.6), (-4.2, 26.4)], [(4.2, 26.4), (4.4, 20.6), (6.2, 18.8), (18.6, 18.7)], [(21.9, 16.2), (21.9, 3.8)]))
    montes(o, ((-20.8, 1.0, 1.5, 0.9, 1.2, 20), (22.0, 1.4, 1.3, 0.8, 1.3, 0), (5.0, -14.4, 1.4, 0.8, 1.4, 90), (-13.4, 20.6, 1.3, 0.7, 1.6, 0), (-1.2, -1.9, 0.9, 0.5, 1.4, 0), (18.4, 20.4, 1.4, 0.8, 1.3, 40)))
    for x, y, z in ((-12.2, 3.0, 1.6), (-6.0, 4.3, -1.6), (10.2, 3.7, -3.4), (16.4, 3.2, -3.4)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 10, 1.8, 1.5)
    o.posto(-3.0, 4.6, 0, 'guarda')
    o.posto(9.6, 12.6, -30, 'guarda')
    for x, z, tag in ((-18.0, 5.2, 'Outdoor'), (18.6, 3.4, 'Garage')): o.ponto(None, 'saque', tag, x, 0.05, z, 0, 0.6, 0)
    neva_leve(o, grossura=0.36, gelo=0.7)
    o.vistas += [('chegada', (6, 1.8, 36), (-2, 3.6, 0), 20), ('urso', (-7.4, 1.75, 5.4), (-10.6, 1.8, -1.0), 10), ('patio', (-6.0, 1.75, 15.6), (6, 2.2, 0), 15), ('longe', (-36, 9, 36), (0, 3, 0), 30), ('tanque', (7.0, 1.75, 3.0), (16, 1.6, 9.6), 10), ('fundos', (26, 7.0, -28), (0, 3, -6), 20)]
    o.saque_nas_salas({'hotel/emporio': ('Market', 8), 'hotel/salao': ('Living', 4)})
    o.termina()


def casa_nina(o):
    c = o.corpo('cabana', -3.6, -8.4, fora=[(0.6, 'pedra_neve'), (3.05, 'tora'), (None, 'tabua_vermelha')], te=0.42, moderno=True, cor_soco='CastleStoneDark')
    s = c.sala('sala', -6.0, 2.8, -3.8, 4.2, 0.2, 3.3, piso='tabua', parede='tora', teto='PlankLight', vigas='z')
    q = c.sala('quarto', 3.2, 7.8, -3.8, 0.8, 0.2, 3.3, piso='tabua', parede='m_cabana', teto='PlankLight')
    d = c.sala('despensa', 3.2, 7.8, 1.2, 4.2, 0.2, 3.3, piso='tabua', parede='est_tabua', teto='PlankLight')
    v = c.sala('vestibulo', -3.1, -0.1, 4.62, 7.0, 0.2, 2.8, piso='tabua', parede='tora', teto='PlankLight')
    c.soco(-6.0, 7.8, -3.8, 4.2)
    c.porta('vestibulo', 'fora', 'n', -1.6, 1.4, 2.5)
    c.porta('sala', 'vestibulo', 'n', -1.6, 1.4, 2.5)
    c.porta('sala', 'quarto', 'l', -0.4, 1.3, 2.5)
    c.porta('sala', 'despensa', 'l', 3.1, 1.3, 2.5)
    c.porta('quarto', 'fora', 'l', -2.6, 1.3, 2.5)
    c.janela('sala', 'n', -4.6, 1.7, 1.5)
    c.janela('sala', 'n', 1.4, 1.5, 1.5)
    c.janela('sala', 's', 0.6, 2.0, 1.5)
    c.janela('sala', 'o', 2.6, 1.6, 1.5)
    c.janela('quarto', 's', 5.4, 1.7, 1.4)
    c.janela('despensa', 'l', 2.7, 1.2, 1.1, 1.2)
    c.telhado(-6.0, 7.8, -3.8, 4.2, 4.0, 3.6, 'x', 'escama', 0.8)
    c.telhado(-3.1, -0.1, 4.62, 7.0, 3.5, 1.5, 'z', 'escama', 0.45, abas=(False, True))
    pinta_portas(c, 'HullRed', 'WoodLight')
    venezianas(c, 'PaintGreen', ('sala', 'quarto'))
    calhas(c, [(-5.6, -4.24, 180, 3.3), (7.5, -4.24, 180, 3.3)], 'CopperWorn')
    letreiro(c, 'CABANA DA NINA', -1.6, 3.02, 7.43, 0, 2.7, 0.46, 'WoodDark', 'HotSpark', 'ENTRE E LIMPE A BOTA', True, 'HullRed', luz=False)
    s.lareira('o', -1.4, ate=9.3)
    s.poe('te_tapete_urso', -3.9, -1.4, 90, semente=1)
    s.poe('poltrona_sala', -4.2, 0.7, 200, semente=0)
    s.poe('poltrona_sala', -4.0, -3.25, 0, semente=0)
    f = s.encosta('fogao_lenha', 's', -1.6)
    o.sobre(f, 'te_chaleira', -0.52, 0.0, 20)
    m = s.poe('mesa_redonda', 0.9, 0.2, 0, semente=0)
    volta(s, m, 'eft', 'com_cadeira', semente=1)
    o.sobre(m, 'te_samovar', 0.02, 0.0, 0)
    s.encosta('estante_potes', 'o', 0.95)
    s.encosta('estante_livros', 'l', 1.45)
    s.encosta('com_quadro', 'l', -2.4, y=1.6, semente=2)
    s.teto('ervas_teto', -1.6, -2.4)
    for x, z in ((-3.4, 1.6), (0.9, 0.2)): s.teto('est_lustre_roda', x, z)
    s.saque(-5.2, 3.4, 'Living')
    v.encosta('te_botas', 'o', 5.9)
    v.encosta('te_raquetes', 'l', 5.9, y=1.4)
    v.luz(-1.6, 2.3, 5.8, 'TorchGlow', 6, 1.4)
    cama(q, 'n', 6.7, casal=True, semente=2, criados=(-1,), quadro=False)
    q.encosta('com_quadro', 'n', 6.7, y=1.7, semente=1)
    q.encosta('arca', 'o', -2.6)
    q.poe('com_tapete', 5.2, -1.8, 0, semente=2)
    lustra(q, ((5.4, -1.5),), alcance=7, forca=1.6)
    q.saque(4.6, -2.8, 'Bedroom')
    d.encosta('estante_potes', 'n', 7.0)
    d.encosta('sacos_pilha', 'n', 5.6)
    d.poe('barril', 7.3, 1.65)
    d.teto('carnes_teto', 5.4, 2.6)
    lustra(d, ((7.0, 2.9),), alcance=6, forca=1.4)
    return c


def arco_nina(o, z):
    def faz():
        b = bloco('arco')
        with b.frame(0, 0, z):
            for s in (-1, 1):
                b.k.tube((s * 4.4, -0.5, 0), (s * 4.3, 5.0, 0), 0.24, 0.2, 12, 'BarkLight', (True, True))
                b.solido(s * 4.35 - 0.22, -0.5, -0.22, s * 4.35 + 0.22, 5.0, 0.22)
                b.d.viga((s * 4.33, 3.6, 0), (s * 3.3, 4.62, 0), 0.13, 0.13, 'WoodDark', 0)
                for x in (s * 2.3,): 
                    for e in (-0.05, 0.05): b.d.tube((x, 4.6, e), (x, 4.12, e), 0.018, None, 5, 'Rope')
            b.k.tube((-5.1, 4.78, 0), (5.1, 4.78, 0), 0.21, 0.19, 12, 'BarkLight', (True, True))
            b.k.rings([[(x, y, d) for x, y in ((-2.9, 3.35), (2.9, 3.4), (2.8, 4.18), (-2.8, 4.14))] for d in (-0.06, 0.06)], 'LogLight', (True, True))
            for g, a, c in ((0, 'CABANA DA NINA', 'TROCO · COMPRO · SIRVO CHÁ'), (180, 'VÁ COM CALMA', 'E VOLTE COM FOME')):
                with b.frame(0, 0, 0, g):
                    escrita(b, a, 0, 3.86, 0.072, 0, 0.36, 'HullRed', 'd', 5.0)
                    escrita(b, c, 0, 3.55, 0.072, 0, 0.17, 'WoodDark', 'd', 4.8)
        lombada(bloco('verde_neve_arco'), [(-5.0, 4.93, z), (0, 4.95, z), (5.0, 4.93, z)], 0.3, 0.16, 4)
        for s in (-1, 1): spot('luz', s * 2.6, 3.0, z + 1.6, 0, (9, 1.6, 1.5), 'TorchGlow')
    o.depois.append(faz)


def cerca_tora(o, linhas, nome='cerca'):
    def faz():
        for q, pts in enumerate(linhas):
            b = bloco('%s_%d' % (nome, q))
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                L, g = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
                with b.frame(x0, 0, z0, g):
                    n = max(1, round(L / 2.1))
                    for i in range(n + 1): b.k.tube((0, -0.4, L * i / n), (0, 1.16, L * i / n), 0.1, 0.09, 8, 'BarkLight', (True, True))
                    for y in (0.45, 0.88): b.k.tube((0, y, -0.12), (0, y + 0.02, L + 0.12), 0.065, None, 8, 'BarkLight', (True, True))
                    b.solido(-0.1, -0.4, 0, 0.1, 1.15, L)
                    lombada(bloco('verde_neve_' + nome), [tuple(b.mat @ Vector((0, 0.95, L * k / 4))) for k in range(5)], 0.13, 0.1, q + 1, 'd', abas=0.012)
    o.depois.append(faz)


@lugar
def cabana_nina():
    o = Obra('cabana_nina', 'TUNDRA/', 'Cabana da Nina')
    sitio(o, 'nivelado', 28, 13)
    casa_ = casa_nina(o)
    coberta_tora(o, 10.4, 5.6, -58, 6.4, 5.6, 3.7, 2.0, 'barracao', (('TROCA', 'QUEM CHEGA COM FRIO PAGA MENOS', 0, 3.6, 0.7),))
    g = math.radians(-58)
    o.ponto(None, 'vendedor', '', 10.4 - math.sin(g) * 1.1, 0.0, 5.6 - math.cos(g) * 1.1, -58)
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 28.0), (0, 12)], 6, 'estrada_terra')
    chao.portao(0, 27.4, 0, 6)
    chao.praca((0, 8.4, 7.4), 'terra', nome='largo')
    chao.liga(casa_, 'vestibulo', 'n', piso='laje_rasa')
    chao.liga(casa_, 'quarto', 'l', piso='terra', via=[(8.0, -11.0), (7.4, -2.4)], ate=(4.4, 3.4))
    for u, v, gg, i in ((-3.0, 0.2, 90, 0), (3.0, 0.2, -90, 1)):
        x, z = 10.4 + u * math.cos(g) + v * math.sin(g), 5.6 - u * math.sin(g) + v * math.cos(g)
        o.poe('te_rede_troca', x, z, -58 + gg, semente=i, livre='armada entre os pilares do barracão')
    arco_nina(o, 23.4)
    o.poe('te_coruja', -3.6, 0.55, 20)
    o.poe('te_treno', -10.6, 4.6, 40, semente=0)
    o.poe('te_moto_neve', -8.4, 9.8, 120, semente=0)
    o.poe('te_boneco_neve', 5.4, 17.0, -150)
    o.poe('pilha_lenha', -10.7, -7.5, 90)
    o.poe('pilha_lenha', -10.7, -5.6, 90, semente=1)
    o.poe('fogueira', 0.0, 9.6, 0)
    for a in (50, 170, 290): o.poe('banco', dir_(a, 2.1)[0], 9.6 + dir_(a, 2.1)[1], a + 180)
    o.poe('pesca_varal_peixe', -14.6, -1.6, 70)
    o.poe('banco_cidade', 1.0, -0.5, 0)
    o.poe('tu_lenha', -6.4, -13.3, 180)
    o.poe('tu_barril', 1.0, -13.4, 0)
    o.poe('tu_pa_neve', 3.9, 1.4, -30)
    o.ponto(None, 'gancho', 'entrega', 6.2, 0.05, 8.6, 122)
    cerca_tora(o, ([(-5.2, 23.4), (-14.6, 20.4), (-20.4, 13.0), (-22.0, 3.6)], [(5.2, 23.4), (14.6, 20.4), (20.4, 14.2)]))
    pinheiros(o, ((-17.4, 9.4, 'b'), (-19.8, -6.4, 'a'), (-13.6, -16.6, 'a'), (-2.4, -20.2, 'b'), (9.6, -17.4, 'a'), (17.6, -8.4, 'a'), (21.4, 3.4, 'b'), (-10.4, 17.6, 'c'), (11.8, 16.6, 'c'), (24.0, -3.4, 'c')))
    lampadinhas(o, (4.3, 4.6, 23.4), (9.96, 3.5, 10.18), 9, 0.6, ('HotSpark', 'MushroomRed', 'LumeCyan'), 1, 'TorchGlow', 9, 1.4)
    montes(o, ((-7.6, 1.2 - 2.0, 1.0, 0.6, 1.5, 0), (7.2, 14.6, 1.0, 0.6, 1.4, 50), (-7.4, 14.4, 1.2, 0.7, 1.3, 120), (3.6, -1.6, 0.8, 0.45, 1.3, 0), (-13.0, -11.6, 1.3, 0.8, 1.3, 90), (14.6, -3.4, 1.2, 0.7, 1.4, 30), (15.2, 10.8, 1.1, 0.7, 1.2, 0)))
    beiras(o, ([(-3.7, 22.2), (-3.8, 16.6)], [(3.8, 16.6), (3.7, 22.2)]), 0.8, 0.36)
    for x, y, z in ((-5.2, 2.7, 0.6), (0.0, 2.2, 9.6), (-8.6, 2.8, 5.0)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 10, 1.7, 1.5)
    o.ponto(None, 'som', 'FireCrackle', 0, 0.4, 9.6, 0, 12, 0.4)
    o.ponto(None, 'saque', 'Outdoor', -13.0, 0.05, 6.4, 0, 0.6, 0)
    neva_leve(o, grossura=0.36, gelo=0.6)
    o.vistas += [('chegada', (2.6, 1.8, 36), (0, 3.4, 0), 20), ('largo', (-5.4, 1.75, 14.6), (2.0, 2.2, -5), 15), ('trocador', (3.6, 1.75, 9.8), (11.0, 1.5, 5.2), 10), ('longe', (34, 9, 34), (0, 3, -2), 30), ('porta', (-1.6, 1.75, 4.6), (-5.4, 1.7, -1.6), 10), ('fundos', (-24, 6, -26), (-2, 2.6, -6), 20)]
    o.termina()


def calhas(c, lista, cor='SteelGrayDark'):
    def faz(b):
        for x, z, yaw, alto in lista:
            with b.frame(x, 0, z, yaw):
                b.d.tube((0, 0.18, 0.1), (0, alto, 0.1), 0.055, None, 8, cor, (True, True))
                b.d.tube((0, 0.24, 0.08), (0, 0.06, 0.34), 0.055, None, 8, cor, (True, True))
                b.d.tijolo(-0.1, alto - 0.05, 0.0, 0.1, alto + 0.16, 0.2, cor)
                for i in range(max(2, round(alto / 1.5))): b.d.tijolo(-0.085, 0.5 + i * 1.4, -0.02, 0.085, 0.56 + i * 1.4, 0.165, 'SteelGrayLight')
    depois(c, faz)


def escada_de_ferro(c, x, z, yaw, alto):
    def faz(b):
        with b.frame(x, 0, z, yaw):
            for s in (-0.24, 0.24):
                b.d.tube((s, 0.0, 0.2), (s, alto + 0.9, 0.2), 0.024, None, 7, 'MechaYellow', (True, True))
                for i in range(3): b.d.tube((s, 0.6 + i * (alto - 1.0) / 2, -0.02), (s, 0.6 + i * (alto - 1.0) / 2, 0.2), 0.02, None, 6, 'SteelGrayDark', (True, True))
            for i in range(int(alto / 0.32) + 2): b.d.tube((-0.24, 0.3 + i * 0.32, 0.2), (0.24, 0.3 + i * 0.32, 0.2), 0.016, None, 6, 'MechaYellow', (True, True))
    depois(c, faz)


def fundos_do_mercado(c):
    calhas(c, [(x, -9.96, 180, 4.9) for x in (-10.6, -3.4, 4.4, 11.2)] + [(11.76, 5.6, 90, 4.9), (11.76, -3.2, 90, 4.9), (-11.76, 5.6, -90, 4.9)])
    escada_de_ferro(c, 7.4, -9.96, 180, 5.6)
    pintado(c, 'NEVASCA', -7.0, 2.9, -9.96, 180, 5.0, 1.3, 'PlasterCream', 'HullRed', 'ENTREGA SÓ DE DIA', 'MechaYellow')
    pintado(c, 'OFERTA DO MÊS', 11.76, 2.8, 1.2, 90, 4.6, 1.5, 'HullRed', 'PlasterCream', 'GELO: LEVE QUANTO QUISER', 'MechaYellow')
    pintado(c, 'NEVASCA', -11.76, 2.8, 1.4, -90, 4.6, 1.5, 'PlasterCream', 'HullRed', 'O MERCADO QUE NUNCA FECHA', 'MechaYellow')


def mercado(o):
    c = o.corpo('mercado', 0, -10.4, fora=[(1.0, 'te_terra'), (None, 'te_creme')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('loja', -11.4, 11.4, -5.0, 7.0, 0.14, 4.3, piso='granilite', parede='m_mercado', teto='PlasterWhite', vigas='z')
    d = c.sala('deposito', -11.4, 2.6, -9.6, -5.4, 0.14, 4.3, piso='cimento', parede='m_oficina', teto='SteelGrayLight')
    g = c.sala('camara_fria', 3.0, 6.8, -9.6, -5.4, 0.14, 3.0, piso='branco', parede='azulejo', teto='EyeWhite', cobre=1.8)
    e = c.sala('gerencia', 7.2, 11.4, -9.6, -5.4, 0.14, 3.2, piso='taco', parede='m_laranja', teto='PlasterWhite', cobre=1.6)
    c.porta('loja', 'fora', 'n', -7.2, 2.4, 2.7)
    for x, t in ((-10.0, 'janela_reta'), (-3.2, 'janela_reta'), (1.2, 'vazia'), (5.6, 'janela_reta'), (9.6, 'vazia')): c.janela('loja', 'n', x, 1.6 if x < -9 else 3.2, 2.2, 0.55, t)
    c.porta('loja', 'deposito', 's', -6.0, 1.8, 2.6)
    c.porta('loja', 'camara_fria', 's', 4.9, 1.3, 2.5)
    c.porta('loja', 'gerencia', 's', 9.8, 1.3, 2.5)
    c.abre('deposito', 'fora', 'o', -7.5, 3.2, 3.2, tipo='portao')
    c.janela('gerencia', 'l', -7.5, 1.5, 1.2, 1.1)
    for x0, x1, z0, z1 in ((4.0, 8.6, -2.6, 2.4), (3.2, 4.0, -1.6, 1.2), (8.6, 9.6, -1.8, 1.6), (4.8, 7.6, 2.4, 3.2), (5.2, 8.0, -3.4, -2.6)): c.vazio(x0, x1, z0, z1, 4.4, 5.2, s)
    for x0, x1, z0, z1 in ((-11.75, 11.75, 7.0, 7.35), (-11.75, 11.75, -9.95, -9.6), (-11.75, -11.4, -9.6, 7.0), (11.4, 11.75, -9.6, 7.0)): c.solido(x0, x1, z0, z1, 4.94, 5.7, 'EyeWhite')
    c.solido(-12.2, 12.2, 7.3, 9.4, 3.3, 3.56, 'HullRed', fora=True)
    for x in (-11.6, -4.0, 4.0, 11.6): c.solido(x - 0.11, x + 0.11, 9.0, 9.22, -0.4, 3.3, 'SteelGrayDark')
    pinta_portas(c, 'HullRed', 'PlasterWhite', servico='ferro')

    def ruina(b):
        rng = random.Random(4)
        for x0, z0, x1, z1 in ((8.1, -3.55, 10.1, -3.05), (4.5, 3.35, 2.9, 5.7)):
            b.k.viga((x0, 4.66, z0), (x1, 0.1, z1), 0.16, 0.24, 'SteelGrayDark', 0)
            b.casco([(x + u, y, z + v) for x, y, z in ((x0, 4.66, z0), (x1, 0.14, z1)) for u in (-0.1, 0.1) for v in (-0.1, 0.1)])
        for x, z, g_, w, h in ((4.05, -0.4, 90, 2.4, 1.3), (6.4, 2.35, 180, 2.4, 1.1)):
            with b.frame(x, 4.5, z, g_, 68): b.k.tijolo(-w / 2, -0.12, 0, w / 2, 0.0, h, 'Concrete')
        for x, z, g_, p_, w, d_ in ((5.2, 0.9, 20, 24, 1.9, 1.3), (7.6, -1.0, 70, -18, 1.6, 1.8), (6.9, 1.5, 130, 14, 1.2, 1.0)):
            with b.frame(x, 0.75, z, g_, p_, 9):
                b.k.tijolo(-w / 2, -0.12, -d_ / 2, w / 2, 0.12, d_ / 2, 'Concrete')
                b.solido(-w / 2, -0.12, -d_ / 2, w / 2, 0.12, d_ / 2)
                for k in range(4): b.d.tube((-w / 2 + 0.2 + k * w / 4.5, 0, d_ / 2 - 0.14), (-w / 2 + 0.2 + k * w / 4.5 + rng.uniform(-0.1, 0.1), rng.uniform(-0.05, 0.1), d_ / 2 + rng.uniform(0.08, 0.14)), 0.014, None, 5, 'Rust', (True, True))
        for x, z, dx, dz in ((3.2, -0.8, 0.5, 0.1), (3.2, 0.5, 0.4, -0.1), (9.6, -0.4, -0.45, 0.1), (9.6, 1.0, -0.4, 0.0), (5.6, 3.2, 0.1, -0.5), (6.8, 3.2, 0, -0.4), (6.2, -3.4, 0, 0.5), (7.4, -3.4, -0.1, 0.4)): b.d.tube((x - dx * 0.3, 4.7, z - dz * 0.3), (x + dx * 0.45, 4.66, z + dz * 0.45), 0.016, None, 5, 'Rust', (True, True))
        contorno = [(3.2, -1.6), (3.2, 1.2), (4.0, 1.2), (4.0, 2.4), (4.8, 2.4), (4.8, 3.2), (7.6, 3.2), (7.6, 2.4), (8.6, 2.4), (8.6, 1.6), (9.6, 1.6), (9.6, -1.8), (8.6, -1.8), (8.6, -2.6), (8.0, -2.6), (8.0, -3.4), (5.2, -3.4), (5.2, -2.6), (4.0, -2.6), (4.0, -1.6)]
        for (ax, az), (cx_, cz_) in zip(contorno, contorno[1:] + contorno[:1]):
            L_ = math.hypot(cx_ - ax, cz_ - az)
            ux, uz = (cx_ - ax) / L_, (cz_ - az) / L_
            dx, dz = (uz, -ux) if (6.4 - (ax + cx_) / 2) * uz - ux * (0 - (az + cz_) / 2) > 0 else (-uz, ux)
            q, sobra = 0.0, max(1, round(L_ / 0.55))
            for i in range(sobra):
                a0, a1, sai = L_ * i / sobra, L_ * (i + 1) / sobra, rng.uniform(0.1, 0.42)
                p_ = [(ax + ux * a0 - dx * 0.06, az + uz * a0 - dz * 0.06), (ax + ux * a1 - dx * 0.06, az + uz * a1 - dz * 0.06), (ax + ux * (a1 - rng.uniform(0, 0.12)) + dx * sai * 0.6, az + uz * (a1 - rng.uniform(0, 0.12)) + dz * sai * 0.6), (ax + ux * (a0 + a1) / 2 + dx * sai, az + uz * (a0 + a1) / 2 + dz * sai), (ax + ux * (a0 + 0.06) + dx * sai * 0.45, az + uz * (a0 + 0.06) + dz * sai * 0.45)]
                y0_, y1_ = rng.uniform(4.47, 4.6), rng.uniform(4.72, 4.92)
                with jardim.dentro(b) as p: p.aneis([[(u, y0_, w) for u, w in p_], [(u, y1_, w) for u, w in p_]], 'Concrete' if i % 3 else 'ConcreteDark', (True, True), False)
        n = bloco('verde_neve_dentro')
        monte_neve(n, *c.mundo(6.4, 0.14, -0.2), 2.5, 1.35, 5, 1.12, 20, n=22)
        monte_neve(n, *c.mundo(8.8, 0.14, 1.9), 1.0, 0.5, 6, 1.3, 40)
        monte_neve(n, *c.mundo(4.2, 0.14, -2.3), 0.9, 0.4, 7, 1.3, 120)
        with b.frame(6.4, 0.14, -0.2, 20): b.casco([(math.cos(math.tau * q / 10) * 2.5 * 1.12 * f, y, math.sin(math.tau * q / 10) * 2.5 * f) for q in range(10) for f, y in ((0.95, 0), (0.62, 0.72), (0.3, 1.2))])
        for x0, x1, z0, z1, h in ((-11.3, 3.0, -4.8, 6.9, 0.34), (9.7, 11.3, -9.4, 6.9, 0.3), (3.2, 9.6, 3.4, 6.9, 0.34), (3.2, 9.6, -9.4, -3.6, 0.32), (-11.3, 3.0, -9.4, -5.0, 0.3)):
            bolo_neve(n, *c.mundo((x0 + x1) / 2, 4.94, (z0 + z1) / 2), x1 - x0, z1 - z0, h, 0, round(x0 * 3 + z0), n=28)
        bolo_neve(n, *c.mundo(0, 3.56, 8.4), 24.0, 1.8, 0.26, 0, 3, n=30)
        pingentes(bloco('verde_gelo'), c.mundo(-12.0, 3.32, 9.38), c.mundo(12.0, 3.32, 9.38), 0.42, 2.4, 3, 0.035)
        b.k.tijolo(-6.4, 4.95, 7.35, 6.4, 6.55, 7.55, 'HullRed')
        for x in (-5.4, 0, 5.4): b.k.viga((x, 5.0, 6.4), (x, 6.3, 7.36), 0.08, 0.08, 'SteelGrayDark', 0), b.k.tijolo(x - 0.05, 4.9, 7.3, x + 0.05, 6.4, 7.36, 'SteelGrayDark')
        b.casco([(x, y, z) for x in (-6.4, 6.4) for y in (4.95, 6.55) for z in (7.35, 7.55)])
        escrita(b, 'NEVASCA', -0.2, 5.78, 7.565, 0, 0.9, 'EyeWhite', 'd', 9.6)
        escrita(b, 'O MERCADO QUE NUNCA FECHA', 0, 5.17, 7.565, 0, 0.22, 'HotSpark', 'd', 8.6)
        lombada(n, [c.mundo(-6.3, 6.54, 7.45), c.mundo(0, 6.54, 7.45), c.mundo(6.3, 6.54, 7.45)], 0.24, 0.18, 9)
    depois(c, ruina)
    fundos_do_mercado(c)
    for i, x in enumerate((-2.4, 0.4)): s.poe('te_caixa_mercado', x, 4.6, 0, semente=i)
    for i, z in enumerate((1.5, -0.6, -2.7)):
        for x in (-9.3, -7.24, -5.18, -2.3, -0.24)[: 5 if i < 2 else 4]: s.poe('gondola', x, z, 0, semente=round(x * 3 + z * 7))
    s.poe('te_estante_torta', 1.75, -3.1, 74)
    for x, g_ in ((-7.3, 0), (-1.3, 0)): s.teto('te_placa_corredor', x, 0.45, 0, semente=int(x < -5))
    s.poe('mato_catre', 10.6, 1.0, 0, semente=1)
    cx_ = s.poe('caixote', 10.8, 2.5)
    o.sobre(cx_, 'tu_lampiao', 0.0, 0.0)
    s.encosta('tu_cabide', 'l', -1.4, y=0.65, semente=0)
    for x, z in ((-11.1, 2.95), (-11.1, 3.4), (-11.1, 3.85)): s.poe('com_engradado', x, z, 0, semente=int(-x * 3) % 3)
    s.encosta('sacos_pilha', 'o', -2.6)
    for l, u in (('n', -5.5), ('n', -0.9), ('s', 2.9), ('o', 1.4), ('l', 6.1)):
        s.encosta('luz_emergencia', l, u, y=2.95)
        x_, z_ = s.junto(l, u, 0.9)
        s.luz(x_, 2.9, z_, 'TorchGlow', 9, 1.9)
    s.encosta('civ_cartaz', 'o', 3.6, y=1.3, semente=0)
    s.encosta('civ_cartaz', 's', 0.9, y=1.3, semente=1)
    s.poe('te_carrinho', -9.8, 4.5, 25, semente=0)
    s.poe('te_carrinho', 2.6, 2.6, 140, semente=1)
    s.encosta('freezer_vidro', 's', -10.4, semente=0)
    s.encosta('freezer_vidro', 's', -9.0, semente=1)
    s.encosta('freezer_vidro', 's', -3.4, semente=0)
    s.encosta('freezer_vidro', 's', -2.0, semente=1)
    s.encosta('com_freezer', 'l', 4.4, semente=0)
    s.poe('com_banca_fruta', -5.0, 5.0, 180, semente=0)
    for x, z in ((-8.0, 0.1), (-3.0, 3.0), (-8.0, 4.6)): s.teto('luminaria_teto', x, z, 0, cor='Flash', alcance=10, forca=1.7)
    s.luz(6.4, 3.4, -0.2, 'EyeWhite', 9, 1.1)
    o.ponto(s, 'fumaca', 'neve', 6.4, 5.4, 0.0, 0, 2.3, 5.0)
    s.posto(-3.75, 0.4, 0, 'guarda')
    s.posto(2.6, 0.6, -40, 'bicho')
    s.posto(-8.2, 3.2, 0, 'guarda')
    for x, z in ((-6.0, 0.45), (-3.74, -2.2), (3.4, 5.6), (10.4, -2.9)): s.saque(x, z, 'Market')
    d.encosta('estante_aco', 's', -8.6, semente=0)
    d.encosta('estante_aco', 's', -7.2, semente=1)
    d.poe('pallet_sacos', -2.4, -8.6, 0)
    d.poe('carrinho_carga', -4.2, -8.4, 40)
    d.encosta('com_engradado', 'l', -6.4, semente=0)
    d.encosta('com_engradado', 'l', -7.0, semente=2)
    d.encosta('estante_aco', 's', 0.6, semente=0)
    for x in (-8.0, -1.6): d.teto('luminaria_teto', x, -7.5, 0, cor='Flash', alcance=9, forca=1.6)
    d.caixa_saque('mercado', 'n', -1.0)
    d.saque(-4.6, -6.6, 'Market')
    d.posto(-2.6, -6.9, 0, 'guarda')
    g.teto('carnes_teto', 4.2, -8.4)
    g.teto('carnes_teto', 5.8, -8.4)
    g.teto('luminaria_teto', 4.9, -7.0, 0, cor='Flash', alcance=6, forca=1.3)
    g.saque(5.9, -6.6, 'Kitchen')
    m = e.poe('mesa_escritorio', 9.2, -8.3, 180, semente=1)
    e.poe('cadeira_escritorio', 9.2, -9.05, 0)
    posta(o, m, (('calculadora', 0.0, 0.05), ('luminaria_mesa', 0.55, -0.1)))
    e.encosta('cofre_pequeno', 'o', -9.0)
    e.encosta('arquivo_aco', 'o', -7.6)
    e.caixa_saque('policia', 's', 10.7)
    lustra(e, ((9.3, -7.2),), alcance=7)
    return c


@lugar
def mercado_neve():
    o = Obra('mercado_neve', 'TUNDRA/', 'Mercado Abandonado')
    sitio(o, 'nivelado', 28, 13)
    c = mercado(o)
    chao = Chao(o, raio=2.8)
    chao.rua([(0, 28.0), (0, 16)], 7, 'asfalto')
    chao.portao(0, 27.4, 0, 7)
    chao.praca((-20.0, 20.0, 1.2, 19.6), 'asfalto', nome='estacionamento')
    chao.praca((-12.6, 12.6, -3.0, 1.2), 'cimento', raio=0.0, alto=0.08, nome='calcada')
    chao.liga(c, 'deposito', 'o', piso='asfalto', via=[(-17.0, -17.9), (-17.0, -4.0)], ate=(-17.0, 2.4), w=3.4)
    for x in (-17.6, -14.6, -11.6, -8.6, -5.6): chao.risca([(x, 3.0), (x, 7.6)], 0.12)
    for x in (5.6, 8.6, 11.6, 14.6, 17.6): chao.risca([(x, 3.0), (x, 7.6)], 0.12)
    carro_soterrado(o, -13.1, 5.4, 4, 1, 0.55)
    carro_soterrado(o, 7.1, 5.2, 183, 3, 0.5)
    carro_soterrado(o, 13.2, 5.6, -5, 4, 0.6)
    carro_soterrado(o, -13.6, 15.0, 84, 2, 0.55)
    veiculo(o, 'carro', 13.0, 14.4, 95)
    o.poe('te_carrinhos', -2.4, -1.9, 90, semente=0)
    o.poe('te_carrinhos', 2.6, -1.9, 90, semente=1)
    o.poe('te_carrinho', 3.4, 7.6, 60, semente=0)
    o.poe('p_orelhao', 10.6, -2.4, 0)
    o.poe('p_cacamba', -14.0, -14.6 + 2.0, 90)
    o.poe('lixeira_rua', -9.4, -2.4, 0)
    for x, z in ((-7.6, 11.4), (7.6, 11.4)): o.poe('p_poste_rua', x, z, 180, semente=1)
    pinheiros(o, ((-23.6, 9.0, 'a'), (-22.8, -6.4, 'b'), (-19.0, -21.0, 'a'), (0.6, -24.6, 'b'), (16.6, -21.0, 'a'), (22.8, -8.6, 'a'), (24.2, 10.0, 'b'), (18.0, 23.0, 'c'), (-16.8, 23.4, 'c')))
    beiras(o, ([(-20.9, 2.6), (-20.9, 17.4)], [(-18.0, 20.5), (-6.4, 20.6), (-4.4, 22.4), (-4.2, 26.4)], [(4.2, 26.4), (4.4, 22.4), (6.4, 20.6), (18.0, 20.5)], [(20.9, 17.4), (20.9, 2.6)]), 1.0, 0.5)
    montes(o, ((-10.0, 9.6, 1.5, 0.75, 1.6, 20), (15.8, 9.4, 1.6, 0.9, 1.4, 70), (3.6, 14.6, 1.2, 0.5, 1.8, 10), (13.6, -0.6, 1.3, 0.8, 1.3, 0), (14.6, -8.4, 1.4, 1.0, 1.7, 90), (-18.4, 10.4, 1.3, 0.7, 1.4, 0), (20.6, 0.4, 1.4, 0.8, 1.2, 0), (9.6, 18.0, 1.4, 0.6, 1.8, 0)))
    o.poe('fogueira_tambor', -10.4, -1.9, 0)
    o.poe('tu_pa_neve', -3.4, 2.2, 40)
    o.ponto(None, 'gancho', 'entrega', -16.0, 0.07, -10.8, -90)
    for x, y, z in ((-7.2, 2.9, -1.6), (4.0, 2.9, -1.6)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 9, 1.4, 1.5)
    o.posto(-2.0, 6.0, 0, 'guarda')
    o.posto(10.2, 11.6, 200, 'bicho')
    o.ponto(None, 'saque', 'Outdoor', 17.4, 0.07, 12.4, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Garage', -17.8, 0.07, 6.4, 0, 0.6, 0)
    neva_leve(o, grossura=0.32)
    o.vistas += [('chegada', (6, 1.8, 36), (-1, 3.2, 0), 20), ('carros', (-7.0, 1.75, 11.6), (-14, 1.0, 4), 12), ('longe', (36, 11, 36), (0, 2.6, -4), 30), ('buraco', (-1.6, 1.75, -7.0), (6.4, 2.4, -10.8), 12), ('telhado', (-6, 10.0, 2.0), (6, 4.6, -11), 15), ('fundos', (-28, 6, -26), (0, 2, -8), 20)]
    o.saque_nas_salas({'mercado/loja': ('Market', 24), 'mercado/deposito': ('Market', 6)})
    o.termina()


roda_lugares()
