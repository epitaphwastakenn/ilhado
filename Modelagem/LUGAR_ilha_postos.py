from LUGAR_ilha_estrada_kit import *


def ilha_bombas(o, nome, x, z, comp, pecas_, y=0.05, faixa='MechaYellow', giro=0, topo=0.2):
    def faz():
        b = bloco(nome)
        with b.frame(x, 0, z, giro):
            m = 0.62
            pts = [(-m, -comp / 2 + m)] + [(math.sin(math.radians(a)) * m, -comp / 2 + m - math.cos(math.radians(a)) * m) for a in (-60, -30, 0, 30, 60)] + [(m, -comp / 2 + m), (m, comp / 2 - m)] + [(math.sin(math.radians(a)) * m, comp / 2 - m + math.cos(math.radians(a)) * m) for a in (60, 30, 0, -30, -60)] + [(-m, comp / 2 - m)]
            placa_plana(b, pts, -0.4, topo, 'Concrete', 'Concrete', faixa)
    o.depois.append(faz)
    sn, cs = math.sin(math.radians(giro)), math.cos(math.radians(giro))
    for peca_, v, sem in pecas_:
        px, pz = x + v * sn, z + v * cs
        o.poe(peca_, px, pz, giro + 90, y=topo, semente=sem, livre='em cima da ilha das bombas')
        if peca_.startswith('est_bomba'): bomba(o, px, topo + 0.95, pz, giro + 90, 1.0, 1.9, 0.7)


def asa(o, x, z, larg, prof, baixo, alto, nome='asa'):
    def faz():
        b = bloco(nome)
        with b.frame(x, 0, z):
            n = 6
            linha = lambda s, t: (s * larg / 2 * t, baixo + (alto - baixo) * t ** 1.35)
            for s in (-1, 1):
                for i in range(n):
                    (x0, y0), (x1, y1) = linha(s, i / n), linha(s, (i + 1) / n)
                    g0, g1 = 0.55 - 0.36 * i / n, 0.55 - 0.36 * (i + 1) / n
                    r0, r1 = prof / 2 * (0.8 + 0.2 * i / n), prof / 2 * (0.8 + 0.2 * (i + 1) / n)
                    cima, baixo_ = [(x0, y0 + g0, -r0), (x0, y0 + g0, r0), (x1, y1 + g1, r1), (x1, y1 + g1, -r1)], [(x0, y0, -r0), (x1, y1, -r1), (x1, y1, r1), (x0, y0, r0)]
                    if s < 0: cima, baixo_ = cima[::-1], baixo_[::-1]
                    b.k.quad(*cima, 'PlasterWhite' if i % 2 else 'PlasterCream')
                    b.k.quad(*baixo_, 'PlasterWhite')
                    for zz in (-1, 1):
                        q = [(x0, y0, zz * r0), (x1, y1, zz * r1), (x1, y1 + g1, zz * r1), (x0, y0 + g0, zz * r0)]
                        b.k.quad(*(q if zz * s > 0 else q[::-1]), 'JumpOrange' if i < 3 else 'LabTeal')
                    b.casco([(x0, y0, -r0), (x0, y0, r0), (x1, y1, r1), (x1, y1, -r1), (x0, y0 + g0, -r0), (x0, y0 + g0, r0), (x1, y1 + g1, r1), (x1, y1 + g1, -r1)])
                    if i in (1, 3, 4):
                        xm, ym = (x0 + x1) / 2, (y0 + y1) / 2
                        inclina = math.degrees(math.atan2(y1 - y0, abs(x1 - x0))) * s
                        for zz in (-0.5, 0.5):
                            with b.frame(xm, ym, zz * prof * 0.5, 0, 0, inclina):
                                b.d.tijolo(-0.24, -0.07, -0.9, 0.24, 0.01, 0.9, 'SteelGrayLight')
                                b.g.tijolo(-0.17, -0.085, -0.82, 0.17, -0.068, 0.82, 'Flash')
                x1, y1 = linha(s, 1)
                q = [(x1, y1, -prof / 2), (x1, y1 + 0.19, -prof / 2), (x1, y1 + 0.19, prof / 2), (x1, y1, prof / 2)]
                b.k.quad(*(q if s > 0 else q[::-1]), 'LabTeal')
                for zz in (-0.27, 0.27):
                    base, topo = Vector((0, -0.5, zz * prof)), Vector((s * larg * 0.14, linha(s, 0.3)[1] + 0.05, zz * prof))
                    b.k.viga(base + Vector((s * 0.12, 0, 0)), topo, 0.34, 0.5, 'LabTeal', 0.03)
                    for q0, q1 in ((0, 0.35), (0.35, 0.7), (0.7, 1)):
                        p, r = base.lerp(topo, q0), base.lerp(topo, q1)
                        b.casco([v + Vector((u * 0.2, h * 0.2, w * 0.26)) for v in (p, r) for u in (-1, 1) for h in (-1, 1) for w in (-1, 1)])
            b.k.tijolo(-0.35, baixo - 0.05, -prof * 0.41, 0.35, baixo + 0.62, prof * 0.41, 'JumpOrange')
        for u in (-0.3, 0.3):
            for v in (-0.24, 0.24): spot('luz', x + u * larg, baixo + 0.3, z + v * prof, 0, (11, 2.0, 1.5), 'Flash')
    o.depois.append(faz)


def listras(c, x0, x1, y, z, cores=('JumpOrange', 'MechaYellow', 'LabTeal'), h=0.16, sai=0.05, lado='n'):
    def faz(b):
        for i, cor in enumerate(cores):
            v = y + i * h
            if lado == 'n': b.d.tijolo(x0, v, z, x1, v + h - 0.02, z + sai, cor, sem='')
            elif lado == 's': b.d.tijolo(x0, v, z - sai, x1, v + h - 0.02, z, cor, sem='')
            elif lado == 'l': b.d.tijolo(z, v, x0, z + sai, v + h - 0.02, x1, cor, sem='')
            else: b.d.tijolo(z - sai, v, x0, z, v + h - 0.02, x1, cor, sem='')
    depois(c, faz)


def loja_mare(o):
    c = o.corpo('loja', -3.0, -8.0, fora=[(0.75, 'barra_verde'), (3.75, 'est_cal'), (None, 'est_cal')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('loja', -5.6, 5.6, -1.0, 5.6, 0.2, 3.4, piso='granilite', parede='m_loja', teto='PlasterWhite')
    est = c.sala('estoque', -5.6, -0.8, -5.6, -1.4, 0.2, 3.4, piso='cimento', parede='m_oficina', teto='PlasterWhite')
    esc = c.sala('escritorio', -0.4, 3.0, -5.6, -1.4, 0.2, 3.4, piso='taco', parede='m_laranja', teto='PlasterWhite')
    wc = c.sala('banheiro', 3.4, 5.6, -5.6, -1.4, 0.2, 3.4, piso='branco', parede='m_banho', teto='PlasterWhite')
    alto = c.sala('cobertura', -5.6, 5.6, -5.6, 5.6, 4.1, ceu=True, piso='concreto')
    pat = c.sala('patamar', -7.65, -5.95, -5.6, -4.0, 4.1, ceu=True, piso='concreto', laje=0.35)
    for z in (-5.5, -4.35): c.solido(-7.55, -7.25, z, z + 0.3, -0.6, 3.75, 'PlasterWhite')
    c.escada('fora', 'patamar', -6.8, 2.2, 's', 1.6, material='concreto', guarda='ferro')
    c.parapeito(alto, 1.0, 0.22, cor='PlasterWhite', lados='nsl')
    c.guardas.append(('ferro', [[(-5.5, 4.1, 5.35), (-5.5, 4.1, -3.9)]]))
    c.guardas.append(('ferro', [[(-7.55, 4.1, -4.1), (-7.55, 4.1, -5.5), (-5.5, 4.1, -5.5)]]))
    c.soco(-5.6, 5.6, -5.6, 5.6, y1=0.3)
    c.porta('loja', 'fora', 'n', 0, 2.4, 2.7)
    for x in (-3.6, 3.6): c.janela('loja', 'n', x, 3.4, 2.3, 0.45, 'janela_reta')
    c.janela('loja', 'l', 3.4, 2.6, 1.7, 0.95, 'janela_reta')
    c.porta('loja', 'estoque', 's', -3.2, 1.4, 2.5)
    c.porta('loja', 'escritorio', 's', 1.3, 1.3, 2.5)
    c.porta('banheiro', 'loja', 'n', 4.5, 1.25, 2.5)
    c.porta('estoque', 'fora', 's', -3.4, 1.7, 2.6)
    c.janela('escritorio', 's', 1.3, 1.6, 1.3, 1.1)
    c.janela('banheiro', 's', 4.5, 1.0, 0.6, 2.1)
    c.solido(-6.6, 6.6, 5.95, 7.6, 3.15, 3.4, 'JumpOrange', fora=True)
    c.friso(-5.6, 5.6, -5.6, 5.6, 4.2, 0.5, 0.1, 'PlasterCream')
    for z0, z1 in ((5.6, 5.95), (-5.95, -5.6)): c.solido(-5.95, 5.95, z0, z1, 4.1, 5.1, 'PlasterCream')
    listras(c, -5.95, 5.95, 4.35, 5.95)
    listras(c, -5.95, 5.95, 4.35, -5.95, lado='s')
    pinta_portas(c, 'LabTeal', 'PlasterWhite', servico='ferro')
    letreiro(c, 'LOJA DA MARÉ', 0, 5.75, 5.95, 0, 5.6, 0.95, 'LabTeal', 'HotSpark', 'GELO · CAFÉ · ÓLEO · ISCA', True, 'PlasterCream', luz=False)
    for x in (-2.4, 2.4): c.solido(x - 0.08, x + 0.08, 5.78, 5.96, 5.0, 6.1, 'SteelGrayDark')
    b1 = s.poe('com_balcao', 3.9, 1.95, -90, semente=1)
    b2 = s.poe('com_vitrine', 3.75, 3.9, -90, semente=0)
    posta(o, b1, (('com_registradora', 0.4, 0.0, 180), ('telefone', -0.5, 0.0)))
    s.poe('banqueta_bar', 4.85, 1.95, 0)
    s.encosta('prateleira_parede', 'l', 1.0, y=1.5)
    for z in (0.9, 2.9): 
        s.poe('com_gondola', -2.6, z + 0.22, 0, semente=0)
        s.poe('com_gondola', -2.6, z - 0.24, 180, semente=1)
    s.encosta('freezer_vidro', 'o', 3.9, semente=0)
    s.encosta('freezer_vidro', 'o', 2.5, semente=1)
    s.encosta('com_freezer', 'o', 0.9, semente=0)
    s.encosta('est_armario_oleo', 's', -0.7, semente=1)
    s.encosta('maquina_refri', 's', 2.95, semente=0)
    s.encosta('relogio_parede', 's', 1.3, y=2.75)
    lustra(s, ((-3.0, 1.8), (2.4, 1.8)), nome='civ_luminaria', alcance=9, forca=2.0)
    est.caixa_saque('mercado', 'n', -1.7)
    s.saque(0.4, 1.0, 'Market')
    s.saque(-4.2, 4.6, 'Market')
    s.posto(0.8, 3.6, 0, 'guarda')
    est.encosta('estante_aco', 'o', -4.6, semente=0)
    est.encosta('com_gondola', 'o', -2.95, semente=0)
    est.poe('sacos_pilha', -1.6, -4.9)
    est.encosta('com_engradado', 'l', -3.4, semente=0)
    est.encosta('com_engradado', 'l', -2.7, semente=1)
    est.poe('carrinho_carga', -1.3, -4.0, -90)
    lustra(est, ((-3.2, -3.5),), nome='civ_luminaria')
    est.saque(-2.6, -3.0, 'Market')
    m = esc.poe('mesa_escritorio', 1.3, -4.1, 180, semente=1)
    esc.poe('cadeira_escritorio', 1.3, -5.0, 0)
    posta(o, m, (('calculadora', 0.0, 0.05), ('luminaria_mesa', 0.55, -0.1), ('pasta_papeis', -0.45, 0.0)))
    esc.encosta('cofre_pequeno', 'l', -5.1)
    esc.encosta('arquivo_aco', 'o', -5.2)
    lustra(esc, ((1.3, -3.4),), alcance=7)
    esc.saque(0.3, -3.2, 'Office')
    wc.encosta('com_vaso', 's', 4.4, semente=0)
    wc.encosta('com_pia', 'l', -3.4, semente=0)
    wc.encosta('com_espelho', 'l', -3.4, y=1.25)
    lustra(wc, ((4.5, -3.4),), alcance=5, forca=1.4)
    alto.poe('com_caixa_dagua', 3.8, -3.8)
    alto.poe('com_antena', 4.4, 3.9)
    alto.poe('com_espreguicadeira', -2.4, 2.4, 180, semente=1)
    alto.poe('com_guarda_sol', -4.2, 2.6, 0, semente=2)
    o.caixa(alto, 'ferramentas', 0.4, -4.6, 0)
    alto.saque(1.4, 2.0, 'General')
    alto.luz(0, 2.0, 0, 'TorchGlow', 10, 1.2)
    return c


def oficina_mare(o):
    c = o.corpo('oficina', 12.2, -6.6, fora=[(1.05, 'est_petroleo'), (None, 'est_cal')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('oficina', -6.4, 6.4, -4.6, 4.2, 0.12, 4.7, piso='cimento_liso', parede='m_oficina', teto='SteelGrayLight', vigas='z', fundo=3.4)
    for x in (-3.4, 3.2): c.abre('oficina', 'fora', 'n', x, 3.9, 3.6, tipo='portao')
    c.porta('oficina', 'fora', 'l', 2.6, 1.3, 2.5)
    for z in (-2.6,): c.janela('oficina', 'l', z, 2.2, 1.2, 1.9, 'janela_reta')
    for x in (-3.4, 0.0, 3.4): c.janela('oficina', 's', x, 2.2, 1.0, 2.7, 'janela_reta')
    c.friso(-6.4, 6.4, -4.6, 4.2, 5.1, 0.45, 0.1, 'PlasterCream')
    c.solido(-6.75, 6.75, 4.2, 4.55, 4.8, 5.56, 'PlasterCream')
    listras(c, -6.75, 6.75, 4.98, 4.55)
    letreiro(c, 'OFICINA', -3.4, 4.32, 4.55, 0, 2.6, 0.6, 'JumpOrange', 'PlasterCream', moldura='PlasterCream', luz=False)
    letreiro(c, 'TROCA DE ÓLEO', 3.2, 4.32, 4.55, 0, 3.2, 0.6, 'LabTeal', 'PlasterCream', moldura='PlasterCream', luz=False)
    pinta_portas(c, 'JumpOrange', servico='ferro')
    pintado(c, 'MARÉ ALTA', 6.76, 4.2, -0.6, 90, 4.6, 1.0, 'PlasterCream', 'LabTeal', 'O POSTO QUE NÃO SECA', 'JumpOrange')
    pintado(c, 'FREIO · PNEU · FAROL', 0.0, 1.85, -4.96, 180, 6.4, 0.75, 'JumpOrange', 'PlasterCream')
    fx0, fx1, fz0, fz1 = 2.55, 3.85, -3.4, 2.6
    c.vazio(fx0, fx1, fz0, fz1, -1.3, 0.13, s)
    passos_ = 7
    for i in range(passos_): c.solido(fx0, fx1, fz1 - 0.32 * (i + 1), fz1 - 0.32 * i, -1.3, 0.12 - 1.42 * (i + 1) / (passos_ + 1), 'Concrete')

    def borda(b):
        for x0, x1, z0, z1 in ((fx0 - 0.16, fx0, fz0 - 0.16, fz1 + 0.16), (fx1, fx1 + 0.16, fz0 - 0.16, fz1 + 0.16), (fx0, fx1, fz0 - 0.16, fz0), (fx0, fx1, fz1, fz1 + 0.16)):
            comp, eixo = max(x1 - x0, z1 - z0), z1 - z0 > x1 - x0
            n = max(1, round(comp / 0.4))
            for i in range(n):
                a = (x0, z0 + comp * i / n, x1, z0 + comp * (i + 1) / n) if eixo else (x0 + comp * i / n, z0, x0 + comp * (i + 1) / n, z1)
                b.d.quad((a[0], 0.15, a[1]), (a[0], 0.15, a[3]), (a[2], 0.15, a[3]), (a[2], 0.15, a[1]), 'MechaYellow' if i % 2 else 'ClothBlack')
        for s_ in (-1, 1): b.g.tijolo((fx0 + 0.02) if s_ < 0 else (fx1 - 0.08), -0.5, -2.6, (fx0 + 0.08) if s_ < 0 else (fx1 - 0.02), -0.38, -0.6, 'Flash')
        b.marca('luz', 'Flash', (fx0 + fx1) / 2, -0.5, -1.6, 0, 5, 1.2, 1.5)
    depois(c, borda)
    o.cova(12.2 + (fx0 + fx1) / 2, -6.6 + (fz0 + fz1) / 2, 1.9, 4.0, -3.2, 1.0)
    s.poe('est_elevador_carro', -3.4, -0.4, 0, semente=0)
    s.encosta('bancada_oficina', 's', -4.9)
    s.encosta('compressor', 's', -1.4)
    s.encosta('est_expositor_pneus', 'o', -1.9)
    s.canto('est_armario_oleo', 'sl', 'l', semente=0)
    s.encosta('tambor', 'l', 0.4, semente=0)
    s.encosta('tambor', 'l', -0.3, semente=1)
    s.poe('est_pilha_pneus', 0.5, -3.7, 0, semente=1)
    s.encosta('extintor', 's', 1.75, y=0.95)
    s.encosta('caixa_disjuntor', 'o', 1.0, y=1.4)
    for x in (-3.4, 3.2): s.teto('luminaria_teto', x, 1.6, 90, cor='Flash', alcance=10, forca=2.1)
    s.teto('luminaria_teto', 0, -2.6, 0, cor='Flash', alcance=10, forca=2.0)
    s.caixa_saque('ferramentas', 's', 3.2)
    s.saque(0.2, 1.6, 'Garage')
    s.saque(-5.4, 1.8, 'Tools')
    s.posto(0.0, 0.2, 0, 'guarda')
    return c


def lavagem_mare(o):
    c = o.corpo('lavagem', -15.2, -5.6, fora=[(1.05, 'barra_azul'), (None, 'est_azul')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('tunel', -2.4, 2.4, -5.8, 5.8, 0.1, 3.9, piso='concreto', parede='parede_azulejo', teto='PlasterWhite')
    for l in 'ns': c.abre('tunel', 'fora', l, 0, 3.9, 3.4, tipo='portao')
    for z in (-3.2, 0.0, 3.2):
        for l in 'lo': c.janela('tunel', l, z, 1.7, 1.7, 1.2, 'janela_reta')
    c.friso(-2.4, 2.4, -5.8, 5.8, 4.5, 0.5, 0.12, 'PlasterCream')
    letreiro(c, 'LAVA RÁPIDO', 0, 4.95, 6.0, 0, 4.4, 0.8, 'ClothNavy', 'LumeCyan', aceso=True, moldura='PlasterCream', luz=False)
    c.solido(-2.0, -1.8, 5.7, 5.95, 4.4, 4.6, 'SteelGrayDark')
    c.solido(1.8, 2.0, 5.7, 5.95, 4.4, 4.6, 'SteelGrayDark')

    def arcos(b):
        for z in (-3.9, 1.6):
            for x0, y0, x1, y1 in ((-2.3, 0.1, -2.3, 3.7), (2.3, 0.1, 2.3, 3.7), (-2.3, 3.7, 2.3, 3.7)): b.d.viga((x0, y0, z), (x1, y1, z), 0.12, 0.12, 'MechaYellow', 0)
            for i in range(7): b.d.tube((-1.8 + i * 0.6, 3.62, z), (-1.8 + i * 0.6, 3.42, z), 0.03, 0.05, 6, 'SteelGrayLight')
        for i in range(12):
            for q in range(2): b.d.tijolo(-1.9 + i * 0.33, 2.1 + 0.12 * ((i + q) % 2), -0.4 + q * 0.12, -1.62 + i * 0.33, 4.02, -0.36 + q * 0.12, ('ClothBlue', 'EyeWhite', 'ClothRed')[(i + q) % 3])
        b.d.tijolo(-2.4, 3.9, -0.44, 2.4, 4.02, -0.2, 'SteelGrayDark', sem='t')
        for x in (-1.0, 1.0):
            for z0, z1 in ((-5.6, -0.6), (0.4, 5.6)): b.d.tijolo(x - 0.08, 0.1, z0, x + 0.08, 0.16, z1, 'MechaYellow')
    depois(c, arcos)
    for i, (x, z) in enumerate(((-1.75, -2.2), (1.75, -2.2), (-1.75, 3.4), (1.75, 3.4))):
        def escova(x=x, z=z, i=i):
            b = bloco('escova_%d' % i)
            with b.frame(-15.2 + x, 0.1, -5.6 + z):
                desenha(b, 'est_escova_lavagem', 0, 0, 0, 0, i // 2)
                b.marca('gira', 'escova_%d' % i, 0, 0, 0, 0, 60.0 if i % 2 else -60.0)
        o.depois.append(escova)
    for z in (-4.4, 4.4): s.teto('luminaria_teto', 0, z, 90, cor='Flash', alcance=9, forca=1.9)
    s.teto('luminaria_teto', 0, 0.6, 90, cor='LumeCyan', alcance=7, forca=1.4)
    s.saque(0.0, -4.8, 'Garage')
    return c


@lugar
def posto_mare_alta():
    o = Obra('posto_mare_alta', 'ILHA/', 'Posto Maré Alta')
    sitio(o, 'nivelado', 23, 12)
    asa(o, 0, 8.6, 21.0, 10.4, 4.5, 6.5)
    loja, oficina, lavagem = loja_mare(o), oficina_mare(o), lavagem_mare(o)
    chao = Chao(o, raio=2.6)
    chao.rua([(0, 23.4), (0, 14)], 7, 'asfalto')
    chao.portao(0, 23.4, 0, 7)
    chao.praca((-20.6, 20.6, 0.2, 17.2), 'asfalto', nome='patio')
    chao.praca((5.6, 19.4, -2.4, 1.4), 'asfalto', raio=0.0, nome='entrada da oficina')
    chao.praca((-17.7, -12.7, -15.4, 1.4), 'asfalto', raio=1.6, nome='lava rapido')
    chao.praca((-11.0, 5.0, -2.4, 0.6), 'cimento', raio=0.9, nome='calcada da loja')
    chao.calcada([(-9.8, -5.6), (-9.8, -1.6)], 1.9, 'cimento', solta=(0,))
    chao.liga(loja, 'estoque', 's', via=[(-6.4, -15.0)], ate=(-13.4, -14.4))
    chao.liga(oficina, 'oficina', 'l', via=[(20.6, -4.0)], ate=(20.4, 1.0))
    ilha_bombas(o, 'ilha_a', -4.6, 8.6, 7.4, (('est_bomba_moderna', -2.0, 0), ('est_bomba_moderna', 2.0, 1)))
    ilha_bombas(o, 'ilha_b', 4.6, 8.6, 7.4, (('est_bomba_moderna', -2.0, 2), ('est_bomba_moderna', 2.0, 0)))
    o.poe('lixeira_rua', -4.6, 8.6, 0, y=0.2, livre='entre as bombas, em cima da ilha')
    o.poe('lixeira_rua', 4.6, 8.6, 0, y=0.2, semente=2, livre='entre as bombas, em cima da ilha')
    o.poe('est_totem_preco', -13.8, 18.8, 20, semente=0)
    o.poe('est_calibrador', 10.8, 15.6, 180)
    o.poe('est_pilha_pneus', 6.0, -1.0, 30, semente=0)
    o.poe('orelhao', -9.4, -1.0, 0)
    o.poe('p_banco_concreto', -5.8, -1.55, 0)
    o.poe('com_jardineira', 2.8, -1.6, 0, semente=0)
    for x, z, g, v in ((8.0, 8.0, 0, 2), (17.6, 8.6, 200, 4), (-15.2, 6.2, 180, 6), (12.0, 13.0, 95, 5)): o.poe('est_carro', x, z, g, semente=v)
    veiculo(o, 'carro', -8.0, 9.4, 0)
    for x in (13.6, 16.6, 19.6): chao.risca([(x, 5.6), (x, 11.4)], 0.12)
    for z in (4.6, 12.6): chao.risca([(-1.4, z), (1.4, z)], 0.3, 'MechaYellow')
    for s in (-1, 1): chao.risca([(s * 2.2, 3.0), (s * 2.2, 14.4)], 0.12, 'White', 1.4, 0.9)
    for x, z, i in ((-22.4, 13.6, 0), (15.4, 19.6, 1), (22.2, 15.8, 2), (-22.4, 4.0, 3), (-8.6, 20.6, 1)): o.poe('p_coqueiro', x, z, i * 90, semente=i)
    for x, z in ((-11.0, 18.0), (11.0, 18.0)): o.poe('p_poste_rua', x, z, 180, semente=1)
    for x, y, z, cor in ((-6.4, 3.0, -0.4, 'TorchGlow'), (0.4, 3.0, -0.4, 'TorchGlow'), (8.8, 3.9, 0.2, 'Flash'), (15.4, 3.9, 0.2, 'Flash'), (-15.2, 4.1, 2.6, 'LumeCyan')): o.ponto(None, 'luz', cor, x, y, z, 0, 10, 1.8, 1.5)
    o.posto(-1.4, 4.0, 0, 'guarda')
    o.posto(9.6, 3.4, 40, 'guarda')
    o.ponto(None, 'saque', 'Garage', 14.8, 0.06, 10.6, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Outdoor', -11.6, 0.06, 13.4, 0, 0.6, 0)
    flores(o, [(-12.4, 19.4), (-15.2, 18.4), (-13.0, 17.8), (7.0, 19.0), (8.2, 20.2)])
    mato(o, [(-19.6, -13.6), (20.6, -12.0), (-9.4, -15.4), (8.0, -13.4), (17.6, 17.6), (-17.2, 16.4)])
    o.vistas += [('chegada', (7, 1.8, 33), (-1, 3.6, 0), 20), ('bombas', (-9.4, 1.75, 14.4), (4, 1.6, 4), 15), ('longe', (40, 6, 38), (0, 3, 0), 30), ('telhado', (1.6, 5.9, -11.4), (-1, 4.6, 6), 15), ('fosso', (13.2, 1.75, -2.6), (15.4, -0.6, -8), 15), ('lavagem', (-15.2, 1.75, 2.6), (-15.2, 1.6, -9), 15)]
    o.saque_nas_salas({'loja/loja': ('Market', 13), 'loja/estoque': ('Market', 5)})
    o.termina()


def restaurante(o):
    c = o.corpo('restaurante', -12.6, -9.2, fora=[(0.9, 'est_pedra'), (4.1, 'porto_ocre'), (None, 'est_tabua_verde')], te=0.4, moderno=True, cor_soco='CastleStoneDark')
    s = c.sala('salao', -3.4, 6.4, -2.4, 4.6, 0.2, 3.5, piso='varanda', parede='m_madeira', teto='PlankLight', vigas='z')
    coz = c.sala('cozinha', -8.0, -3.8, -2.4, 4.6, 0.2, 3.5, piso='ladrilho_vinho', parede='m_banho', teto='PlasterWhite')
    wc = c.sala('banheiro', -8.0, -4.2, -5.8, -2.8, 0.2, 3.5, piso='branco', parede='m_banho', teto='PlasterWhite')
    qt = c.sala('sobrado', -3.4, 3.0, -2.4, 4.6, 4.2, 3.0, piso='tabua', parede='m_rosa', teto='PlankLight')
    sac = c.sala('sacada', -3.8, 6.8, 5.0, 7.6, 4.2, ceu=True, piso='tabua', laje=0.3)
    laje_ = c.sala('laje', 3.4, 6.8, -2.8, 4.99, 4.2, ceu=True, piso='tabua', laje=0.5)
    var = c.sala('varanda', -3.8, 6.8, 5.0, 7.6, 0.2, ceu=True, piso='varanda')
    c.porta('salao', 'varanda', 'n', 1.4, 2.2, 2.7)
    for x in (-1.4, 4.6): c.janela('salao', 'n', x, 1.9, 1.6)
    for z in (-0.6, 2.6): c.janela('salao', 'l', z, 1.8, 1.6)
    c.abre('salao', 'cozinha', 'o', 2.8, 1.8, 2.7, tipo='arco')
    c.porta('cozinha', 'fora', 'n', -6.4, 1.3, 2.5)
    c.porta('cozinha', 'banheiro', 's', -6.6, 1.25, 2.5)
    c.janela('cozinha', 'o', 3.0, 1.8, 1.2, 1.25)
    c.janela('banheiro', 'o', -4.4, 1.0, 0.6, 1.9)
    c.escada('fora', 'laje', 5.9, -9.3, 'n', 1.6, material='madeira', guarda='madeira')
    c.porta('sobrado', 'laje', 'l', 1.4, 1.3, 2.5)
    c.porta('sobrado', 'sacada', 'n', -0.2, 1.8, 2.5)
    c.janela('sobrado', 'o', 1.2, 1.8, 1.4)
    c.janela('sobrado', 's', -0.2, 1.8, 1.4)
    c.janela('salao', 's', 0.4, 1.8, 1.0, 1.7)
    c.telhado(-3.4, 3.0, -2.4, 4.6, 7.7, 1.9, 'z', 'telha_barro', 0.55)
    c.telhado(-8.0, -4.2, -5.8, 4.6, 4.2, 1.4, 'z', 'telha_barro', 0.45)
    for x in (-3.6, 0.0, 3.4, 6.6): c.solido(x - 0.13, x + 0.13, 7.2, 7.46, 0.2, 3.9, 'WoodDark')
    c.solido(-3.8, 6.8, 7.2, 7.46, 3.62, 3.9, 'WoodDark')
    for p in ([(-3.7, 4.2, 5.05), (-3.7, 4.2, 7.5), (6.7, 4.2, 7.5), (6.7, 4.2, -2.7), (6.78, 4.2, -2.7)],): c.guardas.append(('madeira', [p[:4]]))
    c.guardas.append(('madeira', [[(3.5, 4.2, -2.7), (5.0, 4.2, -2.7)]]))
    c.solido(6.63, 6.77, 7.43, 7.57, 4.2, 6.55, 'WoodDark')
    c.guardas.append(('madeira', [[(-3.7, 0.2, 5.1), (-3.7, 0.2, 7.35), (0.0, 0.2, 7.35)]]))
    c.guardas.append(('madeira', [[(3.4, 0.2, 7.35), (6.7, 0.2, 7.35), (6.7, 0.2, 5.1)]]))
    pinta_portas(c, 'PaintGreen', 'WoodLight')
    venezianas(c, 'PaintGreen', ('sobrado',))
    letreiro(c, 'PANELA DE FERRO', 1.5, 3.76, 7.5, 0, 5.4, 0.62, 'TimberRed', 'HotSpark', aceso=True, moldura='WoodDark', luz=False)
    placa(o, 6.815, 1.5, 1.0, 90, 'PF 12', 1.1, 0.7, corpo=c, sub='ARROZ FEIJÃO E OVO', fundo='PaintGreen', letra='PlasterCream')
    pintado(c, 'COMIDA CASEIRA', -8.41, 2.5, 0.0 - 1.4, -90, 1.6, 0.9, 'TimberRed', 'PlasterCream')
    pintado(c, 'PANELA DE FERRO', 0.4, 1.05, -2.81, 180, 4.8, 0.95, 'TimberRed', 'PlasterCream', 'SÓ FECHA QUANDO ACABA')
    b1 = s.poe('com_balcao', -2.2, -1.0, 0, semente=0)
    b2 = s.poe('com_balcao', -0.18, -1.0, 0, semente=0)
    for x in (-2.8, -1.9, -0.9, 0.1): s.poe('banqueta_alta', x, -0.32)
    o.sobre(b1, 'est_estufa', 0.0, 0.0)
    posta(o, b2, (('com_registradora', 0.6, 0.0, 180), ('garrafas', -0.4, 0.0), ('caneca', 0.1, 0.1)))
    s.encosta('prateleira_parede', 's', -2.4, y=1.7)
    for x, z, i in ((-1.0, 2.7, 0), (4.8, 2.9, 1), (4.6, -0.4, 0)):
        m = s.poe('mesa_jantar', x, z, 0, semente=i + 1)
        volta(s, m, 'ft' if z < 4 else 'ed', 'com_cadeira', semente=i)
        posta(o, m, (('garrafas', 0.1, 0.0), ('prato', -0.4, 0.1)))
    s.encosta('com_jukebox', 's', 2.4)
    s.encosta('com_peixe_parede', 'o', 0.4, y=1.9)
    s.encosta('est_cartaz_filme', 'o', -1.3, y=1.3, semente=0)
    s.encosta('com_quadro', 'l', 1.0, y=1.5, semente=0)
    s.encosta('relogio_parede', 'n', 3.1, y=2.4)
    s.encosta('civ_cartaz', 'n', -2.95, y=1.4, semente=1)
    s.teto('est_lustre_roda', -0.6, 1.6)
    s.teto('est_lustre_roda', 4.0, 1.2)
    s.saque(1.4, 1.4, 'Bar')
    s.posto(1.8, 3.2, 0, 'guarda')
    coz.encosta('fogao_lenha', 'o', 0.7)
    coz.encosta('panelas_parede', 'o', 0.7, y=1.75)
    coz.encosta('pia_cozinha', 'o', 3.0)
    coz.encosta('geladeira', 's', -4.4, semente=0)
    m = coz.poe('mesa_cozinha', -6.05, 2.0, 90)
    coz.teto('carnes_teto', -5.0, 0.2)
    coz.encosta('saco_farinha', 'n', -4.6)
    lustra(coz, ((-5.9, 2.6), (-5.9, -0.6)), alcance=7.5, forca=1.7)
    coz.caixa_saque('mercado', 'l', 0.2)
    coz.saque(-5.2, 3.2, 'Kitchen')
    o.ponto(coz, 'fumaca', '', -8.75, 6.5, 0.7, 0, 0.45, 7)
    c.solido(-9.0, -8.4, 0.3, 1.1, -1.0, 6.3, 'Brick', fora=True)
    c.solido(-9.1, -8.3, 0.2, 1.2, 6.3, 6.5, 'ConcreteDark', fora=True)
    wc.encosta('com_vaso', 's', -7.3, semente=1)
    wc.encosta('com_pia', 's', -5.8, semente=1)
    wc.encosta('com_espelho', 's', -5.8, y=1.25)
    lustra(wc, ((-6.3, -4.4),), alcance=5.5, forca=1.4)
    cama(qt, 'o', -0.9, casal=True, semente=1, criados=(1,), quadro=False)
    qt.encosta('guarda_roupa', 'l', -1.35)
    qt.encosta('arca', 's', 0.1)
    qt.poe('com_tapete', 0.8, 1.2, 90, semente=2)
    qt.encosta('violao', 'l', 3.6)
    lustra(qt, ((-0.2, 1.2),))
    qt.caixa_saque('policia', 'n', -2.3)
    qt.saque(1.4, 2.8, 'Bedroom')
    for x, z, i in ((-2.4, 6.3, 0), (5.4, 6.3, 1)):
        m = var.poe('com_mesa_bar', x, z, semente=i)
        volta(var, m, 'ed', 'com_cadeira_bar', semente=i)
    var.luz(-1.8, 2.8, 6.3, 'TorchGlow', 8, 1.7)
    var.luz(4.6, 2.8, 6.3, 'TorchGlow', 8, 1.7)
    sac.poe('est_rede', -2.0, 6.7, 0, semente=2)
    sac.luz(1.5, 2.2, 6.4, 'TorchGlow', 8, 1.2)
    sac.saque(5.8, 6.6, 'General')
    return c


def borracharia(o):
    c = o.corpo('borracharia', -16.4, 6.4, 90, fora=[(1.0, 'est_amarelo'), (None, 'est_tijolo')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('galpao', -4.6, 4.6, -3.0, 3.0, 0.12, 3.7, piso='cimento', parede='m_oficina', teto='SteelGrayLight', vigas='z')
    c.abre('galpao', 'fora', 'n', -1.9, 4.2, 3.2, tipo='portao')
    c.porta('galpao', 'fora', 'n', 3.1, 1.3, 2.5)
    for x in (-2.4, 1.6): c.janela('galpao', 's', x, 1.8, 1.1, 1.7)
    c.janela('galpao', 'l', 0.6, 1.7, 1.2, 1.5)
    c.telhado(-4.6, 4.6, -3.0, 3.0, 4.32, 1.35, 'x', 'ardosia', 0.7)
    pinta_portas(c, 'TimberRed')
    letreiro(c, 'BORRACHARIA DO TIÃO', -0.4, 3.82, 3.36, 0, 5.4, 0.56, 'MechaYellow', 'ClothBlack', moldura='ClothBlack', luz=False)
    s.encosta('bancada_oficina', 's', -0.4)
    s.encosta('est_pilha_pneus', 's', 1.55, semente=1)
    s.poe('est_desmonta_pneu', 2.9, 1.0, -90)
    s.encosta('compressor', 'l', 1.9)
    s.encosta('tanque_roupa', 'o', 0.8)
    s.encosta('est_expositor_pneus', 'o', -1.0)
    pintado(c, 'PNEU É NO TIÃO', -0.4, 2.0, -3.36, 180, 1.6, 0.8, 'MechaYellow', 'ClothBlack')
    for x in (-2.4, 2.2): s.teto('luminaria_teto', x, 0, 90, cor='Flash', alcance=9, forca=1.9)
    s.caixa_saque('ferramentas', 'l', -1.4)
    s.saque(-0.4, 0.2, 'Garage')
    s.posto(-1.0, 1.4, 0, 'guarda')

    def pneuzao(b):
        for i, (u, r) in enumerate(((-4.9, 0.95), (4.9, 0.7))):
            with b.frame(u, r - 0.12, 4.1, 0, -6):
                b.k.rings([[(math.cos(math.tau * i / 18) * q, math.sin(math.tau * i / 18) * q, d) for i in range(18)] for q, d in ((r * 0.55, 0.0), (r * 0.8, -0.03), (r * 0.95, -0.01), (r, 0.08), (r, 0.36), (r * 0.95, 0.45), (r * 0.8, 0.47), (r * 0.55, 0.44), (r * 0.52, 0.22), (r * 0.55, 0.0))], lambda i_, q_: 'MechaYellow' if i_ >= 7 else 'ClothBlack' if i_ == 3 and q_ % 2 else 'Rubber', (False, False))
                b.solido(-r * 0.7, -r, 0, r * 0.7, r * 0.8, 0.45)
    depois(c, pneuzao)
    return c


def pousada(o):
    c = o.corpo('pousada', 0, 0, fora=[(0.8, 'barra_rosa'), (None, 'porto_pessego')], te=0.35, moderno=True, cor_soco='ConcreteDark')
    q = dict(piso='taco', teto='PlasterWhite')
    paredes_ = ('m_quarto', 'm_rosa', 'm_laranja', 'm_ocre')
    quartos = []
    for i, (x0, x1) in enumerate(((2.0, 6.4), (6.75, 11.15))):
        a = c.sala('quarto_%d' % (i + 1), x0, x1, -16.2, -11.4, 0.2, 3.0, parede=paredes_[i], **q)
        w = c.sala('banho_%d' % (i + 1), x0, x1, -18.8, -16.55, 0.2, 3.0, piso='branco', parede='m_banho', teto='PlasterWhite')
        u = (x0 + x1) / 2
        c.porta('quarto_%d' % (i + 1), 'fora', 'n', u - 1.1, 1.3, 2.5)
        c.janela('quarto_%d' % (i + 1), 'n', u + 1.0, 1.5, 1.3)
        c.porta('quarto_%d' % (i + 1), 'banho_%d' % (i + 1), 's', u + 1.2, 1.25, 2.5)
        c.janela('banho_%d' % (i + 1), 's', u, 1.0, 0.6, 1.9)
        cama_ = a.encosta('est_cama_motel', 'o', -13.45, semente=i)
        a.encosta('com_criado', 'o', -14.6, semente=i, cor='TorchGlow', alcance=4, forca=0.9)
        a.encosta('comoda', 'l', -13.2)
        o.sobre(o.itens[-1], 'com_tv', 0.0, 0.0, semente=i)
        a.encosta('com_quadro', 'o', -13.45, y=1.6, semente=i)
        lustra(a, ((u, -13.8),), alcance=7.5, forca=1.7)
        w.encosta('com_vaso', 's', x0 + 2.6, semente=i)
        w.canto('com_box', 'so', semente=i)
        w.encosta('com_pia', 'n', x0 + 1.7, semente=i)
        w.encosta('com_espelho', 'n', x0 + 1.7, y=1.25)
        lustra(w, ((u, -17.6),), alcance=5, forca=1.4)
        quartos.append((a, w, u))
    for i, (z0, z1) in enumerate(((-7.6, -3.2), (-2.85, 1.55))):
        n = i + 3
        a = c.sala('quarto_%d' % n, 13.6, 18.4, z0, z1, 0.2, 3.0, parede=paredes_[n - 1], **q)
        w = c.sala('banho_%d' % n, 18.75, 21.0, z0, z1, 0.2, 3.0, piso='branco', parede='m_banho', teto='PlasterWhite')
        u = (z0 + z1) / 2
        c.porta('quarto_%d' % n, 'fora', 'o', u - 1.1, 1.3, 2.5)
        c.janela('quarto_%d' % n, 'o', u + 1.0, 1.5, 1.3)
        c.porta('quarto_%d' % n, 'banho_%d' % n, 'l', u - 1.2, 1.25, 2.5)
        c.janela('banho_%d' % n, 'l', u, 1.0, 0.6, 1.9)
        a.encosta('est_cama_motel', 'n', 15.25, semente=n - 1)
        a.encosta('com_criado', 'n', 16.45, semente=n, cor='TorchGlow', alcance=4, forca=0.9)
        a.encosta('comoda', 's', 16.6)
        o.sobre(o.itens[-1], 'com_radio', 0.0, 0.0, semente=i)
        a.encosta('com_quadro', 'n', 15.25, y=1.6, semente=n)
        lustra(a, ((15.8, u),), alcance=7.5, forca=1.7)
        w.encosta('com_vaso', 'n', 20.2, semente=n)
        w.canto('com_box', 'sl', 'l', semente=i)
        w.encosta('com_pia', 'o', u + 0.9, semente=n)
        w.encosta('com_espelho', 'o', u + 0.9, y=1.25)
        lustra(w, ((19.9, u),), alcance=5, forca=1.4)
        quartos.append((a, w, u))
    v1 = c.sala('varanda_sul', 1.65, 13.2, -11.05, -9.0, 0.2, ceu=True, piso='varanda')
    v2 = c.sala('varanda_leste', 11.2, 13.25, -8.99, 1.9, 0.2, ceu=True, piso='varanda')
    c.telhado(2.0, 11.15, -18.8, -11.4, 3.7, 1.9, 'x', 'telha_barro', 0.5)
    c.telhado(13.6, 21.0, -7.6, 1.55, 3.7, 1.9, 'z', 'telha_barro', 0.5)
    for x in (1.85, 5.4, 9.0): c.solido(x - 0.1, x + 0.1, -9.25, -9.05, 0.2, 3.24, 'PlasterWhite')
    for z in (1.7, -2.0, -5.7): c.solido(11.25, 11.45, z - 0.1, z + 0.1, 0.2, 3.24, 'PlasterWhite')
    c.solido(11.2, 11.45, -9.25, -9.0, 0.2, 3.24, 'PlasterWhite')
    c.solido(1.65, 13.25, -11.05, -9.0, 3.24, 3.52, 'WoodDark')
    c.solido(11.2, 13.25, -9.0, 1.9, 3.24, 3.52, 'WoodDark')
    pinta_portas(c, 'LabTeal', 'PlasterWhite')
    letreiro(c, 'POUSADA BOA NOITE', 6.4, 3.44, -8.98, 0, 5.4, 0.62, 'ClothNavy', 'Neon', aceso=True, moldura='PlasterCream', luz=False)

    def numeros(b):
        for i, (x, z, g) in enumerate(((3.95, -11.04, 0), (8.7, -11.04, 0), (13.24, -5.55, -90), (13.24, -0.8, -90))):
            with b.frame(x, 1.9, z, g):
                b.d.tijolo(-0.16, -0.18, 0, 0.16, 0.18, 0.03, 'PlasterCream')
                escrita(b, str(i + 1), 0, 0, 0.036, 0, 0.24, 'ClothNavy')
    depois(c, numeros)
    pintado(c, 'POUSADA BOA NOITE', 21.36, 2.0, -3.02, 90, 3.0, 1.2, 'ClothNavy', 'PlasterCream', 'CAMA LIMPA E CAFÉ', 'JumpOrange')
    pintado(c, 'QUARTOS', 1.64, 2.2, -14.6, -90, 3.8, 1.2, 'PlasterCream', 'LabTeal', 'ENTRE PELA FRENTE')
    for x in (4.0, 9.0): v1.luz(x, 2.0, -9.8, 'TorchGlow', 7.5, 1.5)
    for z in (-6.0, -0.8): v2.luz(12.2, 2.0, z, 'TorchGlow', 7.5, 1.5)
    v1.poe('com_cadeira', 7.0, -10.6, 0, semente=0)
    v2.poe('com_cadeira', 12.85, -3.0, -90, semente=1)
    quartos[0][0].saque(5.2, -12.4, 'Bedroom')
    quartos[1][0].caixa_saque('roupas', 's', 8.0)
    quartos[2][0].saque(14.8, -6.6, 'Bedroom')
    quartos[3][0].caixa_saque('roupas', 'l', 0.35)
    quartos[2][1].saque(19.6, -4.4, 'Bathroom')
    quartos[1][0].posto(9.9, -13.4, 0, 'guarda')
    return c


@lugar
def posto_estrada():
    o = Obra('posto_estrada', 'ILHA/', 'Posto da Estrada')
    sitio(o, 'nivelado', 23, 12)
    casa_, tiao = restaurante(o), borracharia(o)
    pousada(o)
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 24.8), (0, 8)], 7, 'estrada_terra')
    chao.portao(0, 23.4, 0, 7)
    chao.praca((0, 5.0, 12.4), 'terra', nome='terreiro')
    chao.praca((-5.6, 1.8, 5.4, 12.2), 'cimento', raio=0.8, alto=0.09, nome='cimentado')
    chao.trilha([(-11.0, -1.9), (-7.4, 0.6)], 3.0, solta=(0,))
    chao.trilha([(-6.7, -19.2), (-3.0, -19.4), (-2.2, -14.0), (-2.2, -5.6)], 1.7, curva=4, solta=(0,))
    chao.liga(casa_, 'cozinha', 'n', piso='terra', via=[(-18.8, -1.6)], ate=(-10.6, 0.8))
    chao.trilha([(-13.2, 8.3), (-10.6, 8.0)], 4.4, solta=(0,))
    chao.liga(tiao, 'galpao', 'n', 3.1, piso='terra')
    chao.praca((1.75, 11.15, -8.95, 1.8), 'terra', nome='patio da pousada')
    ilha_bombas(o, 'ilha_velha', -1.9, 8.8, 5.6, (('est_bomba_antiga', -1.25, 0), ('est_bomba_antiga', 1.25, 1)), faixa='TimberRed', topo=0.24)

    def coberta():
        b = bloco('coberta')
        with b.frame(-1.9, 0, 8.8):
            for x in (-2.7, 2.7):
                for z in (-2.7, 2.7):
                    b.k.tijolo(x - 0.24, -0.5, z - 0.24, x + 0.24, 0.9, z + 0.24, 'CastleStone')
                    b.k.tijolo(x - 0.13, 0.9, z - 0.13, x + 0.13, 3.9, z + 0.13, 'WoodDark')
                    b.solido(x - 0.24, -0.5, z - 0.24, x + 0.24, 3.9, z + 0.24)
                    for sx, sz in ((-1 if x > 0 else 1, 0), (0, -1 if z > 0 else 1)): b.d.viga((x, 3.1, z), (x + sx * 0.8, 3.85, z + sz * 0.8), 0.1, 0.12, 'WoodDark', 0)
            for s in (-2.7, 2.7):
                b.k.tijolo(s - 0.13, 3.75, -3.1, s + 0.13, 4.0, 3.1, 'WoodDark')
                b.k.tijolo(-3.1, 3.75, s - 0.13, 3.1, 4.0, s + 0.13, 'WoodDark')
            piramide(b, -3.0, 3.0, -3.0, 3.0, 4.0, 1.9, 'telha_barro', 0.5)
            for s in (0, 180):
                with b.frame(0, 0, 0, s):
                    b.k.tijolo(-1.7, 3.98 - 0.72, 2.84, 1.7, 3.98 - 0.1, 2.92, 'TimberRed')
                    escrita(b, 'GASOLINA', 0, 3.56, 2.93, 0, 0.42, 'PlasterCream', 'd', 3.0)
        spot('luz', -1.9, 3.3, 8.8, 0, (10, 2.0, 1.5), 'TorchGlow')
    o.depois.append(coberta)
    o.poe('est_caminhao', 8.4, 9.0, 158, semente=0)
    for x, z, h in ((6.35, 13.95, 1),): o.poe('caixote', x, z, 158)
    o.poe('com_engradado', 5.72, 14.35, 158, semente=0)
    o.poe('est_totem_preco', 9.6, 18.8, -15, semente=1)
    o.poe('est_calibrador', -9.4, 11.6, 90)
    o.poe('est_pilha_pneus', -10.8, 1.0, 0, semente=0)
    o.poe('est_pilha_pneus', -10.6, 12.6, 40, semente=2)
    o.poe('est_carro', -8.9, 7.2, 86, semente=4)
    o.poe('est_carro', 8.2, -3.4, 95, semente=3)
    veiculo(o, 'carro', 9.4, 0.6, 268)
    o.poe('barril', -9.6, -0.6)
    o.poe('pilha_lenha', -21.45, -12.6, 90)
    o.poe('varal_roupa', 7.0, -21.0, 0)
    for x, z in ((-7.6, 15.6), (6.2, 17.4), (12.4, 4.2)): o.poe('p_poste_rua', x, z, 180 if z > 0 else 0, semente=0)
    for x, z, i in ((-13.4, 16.4, 0), (16.6, 13.0, 1), (17.8, 7.0, 2)): o.poe('p_arvore_rua', x, z, i * 90, semente=i)
    lampadinhas(o, (-5.9, 6.4, -1.7), (-4.7, 3.7, 6.0), 9, 0.9, ('HotSpark', 'ClothOrange'), 1, 'TorchGlow', 8, 1.2)
    lampadinhas(o, (-5.9, 6.4, -1.7), (12.4, 5.6, 4.2), 17, 1.0, ('HotSpark', 'ClothOrange'), 1, 'TorchGlow', 8, 1.2)
    for x, y, z in ((-12.0, 3.3, 5.2), (-12.0, 3.3, 9.6), (-11.0, 4.9, -0.2), (6.4, 3.8, -7.4), (9.8, 2.8, -1.0), (6.0, 3.4, 10.4)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 11, 2.0, 1.5)
    o.posto(4.0, 3.0, 0, 'guarda')
    o.posto(-5.0, 14.0, 0, 'guarda')
    for x, z, tag in ((3.8, 11.6, 'Outdoor'), (12.4, 13.4, 'Garage'), (-15.6, -16.6, 'Outdoor')): o.ponto(None, 'saque', tag, x, 0.05, z, 0, 0.6, 0)
    flores(o, [(1.2, -8.4), (10.4, 2.8), (-5.6, -0.8), (5.0, 19.8), (-5.0, 20.4)])
    mato(o, [(-21.4, 13.0), (-15.0, 13.4), (13.0, 18.4), (20.8, 5.0), (0.0, -16.6), (-19.2, -17.6), (14.6, -13.0), (-22.0, 1.6)])
    o.vistas += [('chegada', (4, 1.8, 33), (-1, 3.0, 0), 20), ('patio', (3.0, 1.75, 1.6), (-6, 2.4, 12), 15), ('longe', (-38, 6, 40), (0, 3, 0), 30), ('sacada', (-6.6, 5.9, -2.6), (3, 1.6, 12), 15), ('pousada', (4.4, 1.75, -4.4), (12, 1.6, -8), 15)]
    o.saque_nas_salas({'restaurante/salao': ('Living', 4), 'restaurante/cozinha': ('Kitchen', 2), 'restaurante/sobrado': ('Market', 4)})
    o.termina()


roda_lugares()
