from OFICINA import *
from ABISMO_base import muro, pavimento
from ABISMO_obra import arcada, coluna, remate, piramide, cone
from ABISMO_natureza import cristais, cristal_grande, capim, entulho, raiz, poca, cogumelos
from OFICINA_natureza import rocha, pedregulho

dir_ = lambda a, r: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r)


def passo_curva(r, w=1.5): return math.degrees(0.3 / (r - w / 2))


def telha_piramide(c, x0, x1, z0, z1, y, h, bandeira=None, telha='ardosia'):
    def faz():
        with c.b.frame(c.x, c.y0, c.z, c.yaw): piramide(c.b, x0, x1, z0, z1, y, h, telha, 0.5, 0.0, 3, True, bandeira)
    c.telhados.append(faz)


def quadro_pedra(c, x0, x1, z0, z1, y0, y1, t, cor=None, fora=False):
    for q in ((x0, x1, z0, z0 + t), (x0, x1, z1 - t, z1), (x0, x0 + t, z0 + t, z1 - t), (x1 - t, x1, z0 + t, z1 - t)): c.solido(*q, y0, y1, cor, fora)


def cantos_pedra(c, x0, x1, z0, z1, y0, y1, t, cor=None, fora=False):
    for a in (x0, x1 - t):
        for b in (z0, z1 - t): c.solido(a, a + t, b, b + t, y0, y1, cor, fora)


def cunhais(c, x0, x1, z0, z1, y0, y1, cor='CastleStoneLight', fiada=0.52, lados=(1, -1)):
    def faz():
        n = max(1, round((y1 - y0) / fiada))
        with c.b.frame(c.x, c.y0, c.z, c.yaw):
            for x, sx in ((x0, 1), (x1, -1)):
                if sx not in lados: continue
                for z, sz in ((z0, 1), (z1, -1)):
                    for i in range(n):
                        a, d = (0.78, 0.46) if i % 2 else (0.46, 0.78)
                        ya, yb = y0 + (y1 - y0) * i / n + 0.012, y0 + (y1 - y0) * (i + 1) / n - 0.012
                        c.b.d.tijolo(min(x - sx * 0.045, x + sx * a), ya, min(z - sz * 0.045, z + sz * d), max(x - sx * 0.045, x + sx * a), yb, max(z - sz * 0.045, z + sz * d), cor)
    c.telhados.append(faz)


def vela_gigante(b, x, y, z, h, r, acesa=True, semente=1):
    rng = random.Random(semente)
    n = 12
    anel = lambda q, yy: [(x + math.cos(math.tau * i / n) * q, yy, z + math.sin(math.tau * i / n) * q) for i in range(n)]
    b.k.rings([anel(r * 1.7, y), anel(r * 1.75, y + 0.05), anel(r * 1.02, y + 0.09), anel(r, y + h - 0.04), anel(r * 0.86, y + h), anel(r * 0.5, y + h - 0.05)], 'MushroomCream', (False, True), smooth=True)
    for i in range(7):
        a, d = rng.random() * math.tau, h * rng.uniform(0.12, 0.45)
        p = (x + math.cos(a) * r * 0.99, y + h - 0.03, z + math.sin(a) * r * 0.99)
        b.d.tube(p, (p[0], p[1] - d, p[2]), r * 0.11, r * 0.2, 5, 'MushroomCream')
    b.casco([p for q in (anel(r, y), anel(r, y + h)) for p in q[::2]])
    if acesa:
        b.d.tube((x, y + h - 0.05, z), (x, y + h + 0.08, z), 0.018, None, 5, 'MetalDark')
        b.g.rings([[(x + math.cos(math.tau * i / 7) * q, y + h + v, z + math.sin(math.tau * i / 7) * q) for i in range(7)] for q, v in ((0.02, 0.05), (r * 0.42, 0.16), (r * 0.34, 0.28), (0.012, 0.5))], 'Flash', smooth=True)
        luz(b, x, y + h + 0.3, z, 'TorchGlow', 9, 2.0, 0.08)


def arvore_cristal(b, x, z, h=5.0, semente=1, cores=('LumeBlue', 'VeilBlue', 'LumeBlueDeep'), nucleo='LumeCyan', acesa=True):
    rng = random.Random(semente)
    entorta = rng.uniform(-0.5, 0.5)
    tronco = [(x, -0.3, z), (x + entorta * 0.3, h * 0.25, z + 0.1), (x + entorta * 0.8, h * 0.5, z - 0.1), (x + entorta, h * 0.72, z)]
    b.d.path(tronco, [0.36, 0.25, 0.19, 0.12], 7, 'RootDark')
    b.casco([(x + math.cos(i) * 0.3, y, z + math.sin(i) * 0.3) for i in range(6) for y in (-0.2, h * 0.5)])
    for i in range(5):
        a = math.tau * i / 5 + semente
        b.d.path([(x, 0.25, z), (x + math.cos(a) * 0.5, 0.06, z + math.sin(a) * 0.5), (x + math.cos(a) * 0.95, -0.15, z + math.sin(a) * 0.95)], [0.16, 0.11, 0.05], 5, 'RootDark')
    pontas = [(tronco[-1], h * 0.3)]
    for i in range(6):
        a, t = math.tau * i / 6 + semente * 0.7, 0.42 + 0.09 * (i % 3)
        p = Vector(tronco[2]).lerp(Vector(tronco[3]), (t - 0.42) / 0.3)
        q = p + Vector((math.cos(a) * h * 0.22, h * (0.14 + 0.05 * (i % 2)), math.sin(a) * h * 0.22))
        b.d.path([tuple(p), tuple(p.lerp(q, 0.55) + Vector((0, -0.12, 0))), tuple(q)], [0.11, 0.08, 0.05], 5, 'RootDark')
        pontas.append((tuple(q), h * rng.uniform(0.16, 0.22)))
    for i, (p, s) in enumerate(pontas): cristais(b, *p, s * 0.45, s, 6, cores, nucleo, seed=semente * 10 + i, base=None, solido=False, abre=48)
    if acesa: luz(b, x + entorta, h * 0.8, z + 0.6, nucleo, 10, 1.8, 0.03, 0.6)


def pedra_talhada(b, x0, y0, z0, x1, y1, z1, cor='CastleStone', ch=0.07):
    b.k.quina(x0, y0, z0, x1, y1, z1, cor, '', None, ch)
    b.solido(x0, y0, z0, x1, y1, z1)


def farol(nome, v=0):
    o = Obra(nome)
    fora = [(4.3, 'castelo'), (8.4, 'reboco_creme'), (None, 'castelo')] if not v else [(0.75, 'castelo'), (8.4, 'escuro'), (None, 'castelo')]
    t = o.torre('torre', fora=fora, te=0.8, n=16)
    base = t.disco('entrada', 5, 0.2, 3.6, piso='laje', parede='sala')
    quarto = t.disco('quarto', 5, 4.3, 3.6, piso='tabua', parede='reboco_creme')
    vigia = t.disco('vigia', 5, 8.4, 3.6, piso='tabua', parede='reboco_creme')
    alto = t.disco('varanda', 6.6, 12.5, ceu=True, piso='lajota')
    t.parapeito(alto, 1.0, 0.35)
    t.soco(13, 347, 0, 5, y1=0.7, sai=0.25)
    for y in (4.3, 8.4): t.friso(0, 360, 0, 5, y, sai=0.14)
    for i in range(16): t.solido(22.5 * i + 8, 22.5 * i + 14.5, 5.8, 6.45, 11.1, 12.0, 'CastleStoneLight', fora=True)
    for i in range(16): t.solido(22.5 * i + 8, 22.5 * i + 14.5, 5.8, 6.12, 10.5, 11.1, 'CastleStoneLight', fora=True)
    p = passo_curva(5)
    f1 = t.curva('entrada', 'quarto', 90, material='pedra')
    s2 = f1 + 60
    f2 = t.curva('quarto', 'vigia', s2, material='madeira')
    s3 = f2 + 60 - 360
    f3 = t.curva('vigia', 'varanda', s3, material='madeira')
    t.solido(s3 + p * 4, f3, 5.0, 5.26, 12.5, 13.5, 'CastleStone')
    t.porta('entrada', 'fora', 0, w=1.4, h=2.5)
    for a in (225, 315): t.janela('entrada', a, w=1.2, h=1.5, y=1.1, tipo='janela_arco')
    for a in (22.5, 337.5, 67.5, 202.5): t.janela('quarto', a, w=1.3, h=1.7, y=0.96, tipo='janela_arco')
    for a in (135, 157.5, 180, 202.5, 225): t.janela('vigia', a, w=1.4, h=1.9, y=0.96, tipo='janela_arco')
    t.janela('vigia', 0, w=1.2, h=1.6, y=1.7, tipo='janela_arco')
    base.encosta('bancada_carpinteiro', 270)
    base.encosta('barril', 247.5)
    base.encosta('caixote', 292.5)
    base.encosta('barril', 202.5)
    base.encosta('estante_potes', 337.5) if v else base.encosta('cabide', 337.5)
    base.poe('mesa_redonda', -0.6, -0.4)
    for a in (90, 180, 270): base.poe('banqueta', -0.6 + dir_(a, 0.92)[0], -0.4 + dir_(a, 0.92)[1], a + 180)
    base.encosta('tocha_parede', 45, y=1.6)
    base.encosta('tocha_parede', 292.5, y=1.6)
    base.teto('lanterna_teto', -0.6, -0.4)
    quarto.encosta('cama_solteiro', 0)
    quarto.encosta('criado_mudo', 337.5) if not v else quarto.encosta('comoda', 337.5)
    quarto.encosta('armario', 45)
    quarto.poe('tapete_redondo', 0.2, -0.6)
    quarto.poe('poltrona', -0.7, -0.6, 90)
    quarto.poe('mesa_pequena', 0.8, -0.6)
    quarto.teto('lanterna_teto', 0.2, 0.2)
    quarto.caixa_saque('vila', 90)
    quarto.encosta('lanterna_parede', 90, y=1.9)
    vigia.encosta('estante_livros', 112.5)
    vigia.encosta('estante_livros', 247.5)
    vigia.poe('telescopio', *dir_(180, 3.4), 180)
    vigia.poe('mesa_mapa', -0.4, 0.2, 0) if not v else vigia.poe('globo', -0.4, 0.2)
    if not v: vigia.poe('cadeira', -0.4, -0.95, 0)
    vigia.teto('lustre_ferro', -0.2, -0.4)
    vigia.saque(*dir_(150, 2.6), 'Hunting')
    vigia.saque(*dir_(215, 3.4), 'Office')
    base.saque(*dir_(225, 3.3), 'Tools')
    quarto.saque(*dir_(65, 3.3), 'Bedroom')
    t.solido(0, 360, 0, 1.75, 12.5, 12.75, 'CastleStoneDark')
    t.solido(0, 360, 0, 1.45, 12.75, 13.3, 'CastleStoneLight')
    o.caixa(alto, 'castelo', *dir_(270, 3.4), 90)
    alto.poe('banco_jardim', *dir_(180, 5.7), 0) if not v else alto.poe('cristal_lume_a', *dir_(180, 5.6), 0)
    for a in (150, 210): alto.poe('cristal_lume_a', *dir_(a, 5.6), a)
    alto.luz(0, 3.2, 1.9, 'LumeCyan', 30, 3.2)
    if not v:
        for i in range(8): t.solido(45 * i + 18, 45 * i + 27, 6.05, 6.6, 12.5, 17.2, 'CastleStoneLight')
        t.solido(0, 360, 5.9, 6.7, 17.2, 17.8, 'CastleStone')

        def cobre():
            cone(t.b, 0, 17.8, 0, 6.7, 6.2, 16, 'ardosia', 0.45, seed=7)
            b = bloco('cristal')
            cristal_grande(b, (0, 13.2, 0), (0.1, 17.6, 0), 0.95, ('LumeBlueDeep', 'LumeBlue', 'LumeCyan'), 'LumeWhite', 7, 3)
            for i in range(5): cristal_grande(b, (dir_(72 * i, 0.8)[0], 13.2, dir_(72 * i, 0.8)[1]), (dir_(72 * i, 1.25)[0], 14.4 + 0.3 * (i % 3), dir_(72 * i, 1.25)[1]), 0.26, seed=i + 5, solido=False)
            f = bloco('feixe')
            for s in (0, 180):
                with f.frame(0, 15.4, 0, s):
                    f.g.tube((0, 0, 1.28), (0, 0, 1.34), 0.3, 0.33, 10, 'LumeCyan', (True, True))
                    f.k.rings([[(math.cos(math.tau * i / 10) * q, math.sin(math.tau * i / 10) * q, d) for i in range(10)] for q, d in ((0.24, 1.02), (0.38, 1.36), (0.44, 1.36), (0.4, 1.2))], 'AgedGold', (False, False))
                    for a in (90, 270): f.k.tube((math.sin(math.radians(a)) * 0.4, 0, 1.2), (math.sin(math.radians(a)) * 1.25, 0, 0.0), 0.05, None, 5, 'AgedGoldDark')
            f.marca('gira', 'feixe', 0, 15.4, 0, 0, 24.0)
        o.depois.append(cobre)
    else:
        def garras():
            b = bloco('cristal')
            cristal_grande(b, (0, 13.0, 0), (0.7, 22.5, -0.3), 1.35, ('VeilDeep', 'LumeBlueDeep', 'LumeBlue', 'LumeCyan'), 'LumeCyan', 8, 4)
            for i in range(6):
                x, z = dir_(60 * i + 20, 0.95)
                cristal_grande(b, (x, 13.1, z), (x * 2.0, 15.6 + 0.9 * (i % 3), z * 2.0), 0.34, seed=i + 9, solido=False)
            for i in range(4):
                a = 90 * i + 22.5
                pts = [(*dir_(a, r)[:1], y, dir_(a, r)[1]) for r, y in ((6.3, 12.3), (6.75, 14.6), (6.3, 16.8), (4.9, 18.6), (3.1, 19.6))]
                raios = [0.62, 0.55, 0.44, 0.3, 0.06]
                if i == 2: pts, raios = pts[:3], raios[:3]
                t.b.k.path(pts, raios, 7, 'CastleStone')
                for q, w, r in zip(pts, pts[1:], raios):
                    t.b.casco([Vector(e) + Vector(d) * r * 0.8 for e in (q, w) for d in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))])
        o.depois.append(garras)
    o.calcada([(0, 6.6), (0, 12.4)], 2.4)
    o.poe('lanterna_poste', 2.2, 8.6, 180)
    o.poe('barco_virado', -8.6, 3.2, 20)
    o.poe('caixote', 7.4, 2.6, 12)
    o.poe('barril', 7.3, 3.6)
    o.depois.append(lambda: [capim(bloco('mato'), *(lambda q: (q[0], 0, q[1]))(dir_(a, 7.4 + (a % 3))), seed=a) for a in range(40, 330, 37)])
    o.vistas += [('longe', (18, 1.7, 30), (0, 11, 0), 26), ('varanda', (*dir_(200, 5.6)[:1], 14.15, dir_(200, 5.6)[1]), (0, 15, 0), 15), ('mirante', (*dir_(262, 4.4)[:1], 14.15, dir_(262, 4.4)[1]), (*dir_(140, 5)[:1], 13.6, dir_(140, 5)[1]), 15)]
    o.termina()


def aqueduto(nome, v=0):
    o = Obra(nome)
    alto = 7.8
    c = o.corpo('canal', fora='castelo', te=0.0)
    fim = 7.0 if not v else -1.0
    a = c.sala('passeio', -14, fim, -2.2, 2.2, alto, ceu=True, piso='laje', laje=1.0)
    x = -6.0 if v else 0.0
    patamar = c.sala('patamar', x - 6.6, x - 4, 2.2, 7.7, 3.9, ceu=True, piso='laje', laje=5.3)
    chegada = c.sala('chegada', x + 2, x + 4.4, 2.2, 4.95, alto, ceu=True, piso='laje', laje=9.2)
    c.solido(x - 4, x + 2, 2.2, 4.95, -1.4, 3.9)
    c.solido(x - 6.6, x + 4.4, 1.9, 2.2, -1.4, alto - 1.0)
    c.escada('fora', 'patamar', x + 2, 6.15, 'o', 2.4, guarda='pedra')
    c.escada('patamar', 'chegada', x - 4, 3.4, 'l', 2.4, guarda='pedra')
    for s in (a, chegada): c.parapeito(s, 0.95, 0.32)
    c.parapeito(patamar, 0.95, 0.32, abre=[('l', 3.4, 2.4)])
    c.solido(-14.15, fim, -2.36, -2.2, alto - 0.34, alto, 'CastleStoneLight', fora=True)
    partes = [(-14.0, fim, 4 if not v else 3)]
    if v:
        b2 = c.sala('fim', 3.0, 13.4, -2.2, 2.2, alto, ceu=True, piso='laje', laje=1.0)
        ponte = c.sala('pranchas', -1.0, 3.0, 0.0, 1.8, alto, ceu=True, piso='tabua', laje=0.5)
        c.parapeito(b2, 0.95, 0.32)
        partes.append((3.0, 13.4, 2))
        borda = 13.4
    else: borda = fim
    for z0, z1, h, r in ((-0.35, 0.5, 0.95, 0.5), (0.5, 1.2, 0.6, 1.0), (1.2, 1.88, 1.4, 0.7), (-1.88, -1.6, 1.3, 0.6)):
        c.solido(borda - 0.05 - r, borda, z0, z1, alto, alto + h, 'CastleStone')
    for p, q, _ in partes:
        for u in (p, q - 0.5): c.solido(u, u + 0.5, -2.12, 2.12, -1.4, alto - 1.0)
    f0 = -9.0 if not v else -8.0
    fundo = alto - 0.3
    c.vazio(f0, fim, -1.55, -0.45, fundo, alto + 2.0)
    if v: c.vazio(3.0, 9.0, -1.55, -0.45, fundo, alto + 2.0)
    quadro_pedra(c, -14, -10.4, -2.2, 2.2, alto + 3.6, alto + 4.1, 0.6, 'CastleStoneLight')
    cantos_pedra(c, -14, -10.4, -2.2, 2.2, alto, alto + 3.6, 0.6)
    telha_piramide(c, -14, -10.4, -2.2, 2.2, alto + 4.1, 2.6)
    o.caixa(a, 'castelo', -13.1, 0, 90)
    a.poe('cristal_lume_a', -13.3, 1.15, 90)
    a.poe('cristal_lume_a', -13.3, -1.15, 90)
    if v:
        o.caixa(b2, 'vila', 11.6, -0.9, -90)
        b2.saque(10.6, 1.1, 'Office')
    else: a.saque(5.0, 0.8, 'Office')
    patamar.poe('braseiro', x - 5.8, 6.8)
    meio_arco = (-14 + 7.875) if not v else 5.6

    def arcos():
        for i, (p, q, n) in enumerate(partes):
            arcada(bloco('arcos_%d' % i), (p + 0.25, 0), (q - 0.25, 0), -1.4, alto + 0.4, n, 3.7 if n != 3 else 3.2, 6.9, 3.96, 'arco', estilo('castelo', alto=0.02), seed=5 + i, fecha=(False, False))
        b = bloco('ruina')
        for i, (xx, h, larg) in enumerate(((11.6, 5.2, 2.2), (15.6, 2.4, 1.9)) if not v else ((16.0, 3.6, 1.9),)):
            muro(b, (xx - larg / 2, 0), (xx + larg / 2, 0), -1.4, h + 1.4, 3.4, (), 'castelo', 'castelo', ruina=[(0, h + 1.2), (0.5, h + 0.6), (1, h - 0.6)], seed=3 + i)
        entulho(b, 9.4 if not v else 1.0, 0, 1.2, 1.7, 14, 0.7, 4)
        entulho(b, 13.7 if not v else 14.6, 0, -1.4, 1.2, 9, 0.55, 8)
        w = bloco('lume')
        for p, q in [(f0, fim)] + ([(3.0, 9.0)] if v else []): w.g.quad((p, fundo + 0.13, -1.53), (p, fundo + 0.13, -0.47), (q, fundo + 0.13, -0.47), (q, fundo + 0.13, -1.53), 'LumeTeal')
        pts = [(0.0, fundo + 0.13), (0.35, fundo + 0.02), (0.75, fundo - 0.6), (1.0, fundo - 1.7), (1.15, fundo - 3.6), (1.22, 0.04)]
        for k, (z0, z1, d, cor) in enumerate(((-1.5, -0.5, 0.0, 'LumeTeal'), (-1.34, -1.12, 0.06, 'LumeCyan'), (-0.86, -0.7, 0.05, 'LumeCyan'))):
            for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
                q = ((fim + x0 + d, y0 + d, z0), (fim + x0 + d, y0 + d, z1), (fim + x1 + d, y1 + d * 0.2, z1), (fim + x1 + d, y1 + d * 0.2, z0))
                w.g.quad(*q, cor)
                if k == 0: w.g.quad(*q[::-1], cor)
        poca(w, fim + 1.7, 0.02, -1.0, 1.7, 'LumeTeal', True, 4)
        luz(w, fim + 1.6, 1.2, -1.0, 'LumeTeal', 12, 2.2, 0.05)
        for k in range(8): capim(w, *(lambda q: (fim + 1.7 + q[0], 0, -1.0 + q[1]))(dir_(45 * k + 10, 2.3)), 0.5, 6, k + 1)
        cogumelos(w, fim + 3.4, 0, -2.6, 0.5, 5, 0.4, 3)
        if v:
            from OFICINA_corpo import corrimao
            for z in (0.06, 1.74): corrimao(b, [(-1.0, alto, z), (3.0, alto, z)], 'madeira')
            b.k.tijolo(-1.4, alto - 0.86, 0.2, 3.4, alto - 0.52, 0.5, 'WoodDark')
            b.k.tijolo(-1.4, alto - 0.86, 1.3, 3.4, alto - 0.52, 1.6, 'WoodDark')
    o.depois.append(arcos)
    o.depois.append(lambda: bloco('acampa').marca('fogo', '', meio_arco - 0.6, 0.0, -3.9, 0, 11))
    o.poe('cama_palha', meio_arco + 1.6, -4.0, 180)
    o.poe('caixote', meio_arco - 2.6, -3.6, 15)
    o.poe('barril', meio_arco - 2.5, -4.5)
    if not v: o.caixa(None, 'vila', meio_arco + 3.4, -3.0, 180)
    o.ponto(None, 'saque', 'Camp', meio_arco, 0, -5.4, 0, 0.8)
    o.calcada([(x + 2.6, 6.15), (x + 6.5, 7.8), (x + 8, 12)], 2.4)
    o.poe('lanterna_poste', x + 4.8, 8.6, 180)
    o.vistas += [('longe', (20, 1.7, -26), (0, 6, 0), 24), ('caminho', (x + 3.2, alto + 1.65, 1.2), (-13, alto + 1.0, 0), 16), ('ponta', (-9.5, alto + 1.65, 1.0), (12, alto - 1, 0), 16), ('cascata', (fim + 7, 1.7, -6), (fim, 4.5, -0.5), 18), ('escadaria', (x + 9, 1.7, 12), (x - 2, 4.5, 3), 18), ('acampamento', (meio_arco + 4, 1.7, -10), (meio_arco, 1.5, 0), 18)]
    o.termina()


def necropole():
    o = Obra('necropole')
    c = o.corpo('mausoleu', 0, 0, 0, fora='castelo', te=0.7)
    s = c.sala('jazigo', -4.5, 4.5, -14, -5, 0.6, 6.0, piso='nobre', parede='cripta', teto='CastleStoneDark', fundo=2.0, cobre=0.5)
    adro = c.sala('adro', -5.2, 5.2, -4.3, -1.5, 0.6, ceu=True, piso='lajota', fundo=2.0)
    c.solido(-5.2, 5.2, -1.5, -1.1, -1.4, 0.4, 'CastleStoneLight')
    c.solido(-5.2, 5.2, -1.1, -0.7, -1.4, 0.2, 'CastleStone')
    c.solido(-5.2, 5.2, -2.7, -1.9, 6.1, 7.1, 'CastleStoneLight')
    for x0, x1 in ((-5.2, -4.5), (4.5, 5.2)): c.solido(x0, x1, -4.3, -2.7, 6.1, 7.1, 'CastleStoneLight')
    c.solido(-4.5, 4.5, -4.3, -2.7, 6.7, 7.1, 'CastleStoneDark')
    for z in (-14.4, -10.9, -7.4):
        for x0, x1 in ((-5.75, -5.2), (5.2, 5.75)): c.solido(x0, x1, z - 0.45, z + 0.45, -1.4, 4.6, fora=True)
    c.soco(-4.5, 4.5, -14, -5, y1=1.0)
    c.telhado(-4.5, 4.5, -14, -2.6, 7.1, 3.4, 'z', 'ardosia', 0.4)
    c.porta('jazigo', 'adro', 'n', 0, 2.2, 2.9)
    for x in (-3.0, 3.0): c.janela('jazigo', 'n', x, 0.9, 2.2, y=1.9, tipo='vitral')
    c.janela('jazigo', 's', 0, 2.2, 3.4, y=1.9, tipo='vitral')
    tumba = s.poe('sarcofago', 0, -10.2)
    for x in (-1.5, 1.5):
        s.poe('pilar_vela', x, -8.8)
        s.poe('pilar_vela', x, -11.6)
    for lado in ('l', 'o'):
        for z in (-12.9, -10.75, -8.6, -6.45):
            for y in (0.45, 2.15): s.encosta('nicho_ossos', lado, z, y=y, folga=0.035)
    s.encosta('estatua_guarda', 's', -3.0)
    s.encosta('estatua_guarda', 's', 3.0)
    s.encosta('altar', 's', 0)
    s.teto('lustre_ferro', 0, -7.3)
    for z in (-9.67,): s.encosta('tocha_parede', 'o', z, y=2.0)
    s.encosta('tocha_parede', 'l', -11.82, y=2.0)
    c.solido(4.4, 4.5, -9.98, -9.37, 1.5, 2.45, 'WoodDark')
    o.ponto(s, 'papel', 'abismo_nicho', 4.385, 1.95, -9.675, -90, 1)
    o.caixa(s, 'castelo', 2.9, -5.6, 180)
    s.saque(-2.8, -12.0, 'Church')
    s.posto(0, -7.2, 0, 'armadura_oca', 14)
    s.luz(0, 3.2, -12.6, 'LumeCyan', 9, 1.6)
    for x in (-3.6, 3.6): o.poe('braseiro', x, 0.4)
    for i, (x, z, yaw) in enumerate(((11.2, -4.5, -90), (-11.2, -4.5, 90))):
        j = o.corpo('jazigo_%d' % i, x, z, yaw, fora='castelo', te=0.5)
        q = j.sala('sala', -2.2, 2.2, -2.2, 2.2, 0.2, 3.4, piso='cripta', parede='cripta', teto='CastleStoneDark')
        j.soco(-2.2, 2.2, -2.2, 2.2)
        j.friso(-2.2, 2.2, -2.2, 2.2, 4.1)
        j.telhado(-2.2, 2.2, -2.2, 2.2, 4.1, 1.9, 'z', 'ardosia', 0.3)
        j.abre('sala', 'fora', 'n', 0, 1.7, 2.7, 'ogiva')
        j.janela('sala', 's', 0, 1.0, 1.5, y=1.5, tipo='vitral')
        q.encosta('sarcofago' if i else 'sarcofago_aberto', 's', -0.2 if i else -0.35)
        q.encosta('velas_grupo', 'o', 1.4)
        q.encosta('tocha_parede', 'l', 1.2, y=1.6)
        if i: q.caixa_saque('vila', 'l', 0.0)
        else: q.saque(1.4, 0.6, 'Church')
    tipos = ('tumulo_a', 'tumulo_b', 'tumulo_c')
    rng = random.Random(8)
    for i, x in enumerate((-9.0, -6.3, -3.6, 3.6, 6.3, 9.0)):
        for k, z in enumerate((3.4, 6.8, 10.2)):
            if (i, k) in ((0, 2), (5, 2), (1, 0), (4, 1)): continue
            o.poe(tipos[(i * 2 + k) % 3], x, z, rng.uniform(-3, 3))
    o.poe('cristal_lume_c', -6.3, 3.2)
    o.poe('banco_jardim', 6.3, 6.9, -90)
    o.poe('lanterna_poste', -2.1, 8.6, 0)
    o.poe('lanterna_poste', 2.1, 3.4, 180)
    o.posto(0, 5.0, 0, 'lanceiro_oco', 15)
    o.calcada([(0, -0.5), (0, 16.6)], 2.8, falta=0.05)
    o.calcada([(1.8, 0.9), (7.4, -3.4)], 1.6)
    o.calcada([(-1.8, 0.9), (-7.4, -3.4)], 1.6)

    def fora():
        b = bloco('portal')
        muro(b, (-3.3, 13.6), (3.3, 13.6), -1.4, 6.6, 1.0, [dict(c=3.3, w=2.8, lo=-1.4, hi=4.1, tipo='ogiva', ornado=False)], estilo('castelo', alto=0.02), estilo('castelo', alto=0.02), seed=4)
        for x in (-2.55, 2.55):
            b.k.quina(x - 0.95, 5.18, 13.0, x + 0.95, 5.45, 14.2, 'CastleStoneLight', '', None, 0.05)
            piramide(b, x - 0.75, x + 0.75, 13.1, 14.1, 5.45, 1.5, 'ardosia', 0.12, seed=3)
        for i, xx in enumerate((-1.5, -4.6, 1.5, 4.6)): coluna(b, xx, -2.3, 0.6, 6.1, 0.36, feixe=False)
        m = bloco('mato')
        arvore_cristal(m, -11.4, 7.4, 5.6, 3)
        arvore_cristal(m, 11.6, 6.0, 5.0, 5, ('GeodePurple', 'LumeViolet', 'GeodePink'), 'LumeViolet')
        arvore_cristal(m, 7.6, 12.2, 4.2, 8)
        for i, (x, z) in enumerate(((-10.4, 3.6), (-7.6, 9.0), (4.9, 11.2), (10.4, 9.6), (-5.0, 5.0), (7.8, 5.2))): capim(m, x, 0, z, 0.6, 7, i + 2)
    o.depois.append(fora)
    o.vistas += [('chegada', (0.6, 1.7, 21), (0, 4.0, 0), 22), ('longe', (22, 6, 24), (0, 3, -2), 24), ('tumulos', (-6.6, 1.7, 13.2), (5, 1.5, -4), 18), ('nicho', (1.9, 2.3, -9.0), (4.4, 2.2, -9.7), 20), ('adro', (4.0, 1.7, 3.2), (-1, 3.2, -5), 17)]
    o.termina()


def circulo(nome, v=0):
    o = Obra(nome)
    t = o.torre('roda', fora='castelo', te=0.0, n=24)
    s = t.disco('laje', 6.4, 0.2, ceu=True, piso='laje')
    t.solido(0, 360, 6.0, 6.4, -1.4, 0.32, 'CastleStoneLight')
    t.solido(0, 360, 0, 2.7, 0.2, 0.4, 'CastleStoneLight')
    if not v:
        q = o.item(s, 'altar', 0, 0.4, 0, 0)
        for u in (-0.7, 0.7): o.sobre(q, 'vela_mesa', u, 0)
        o.sobre(q, 'livro_aberto', 0, 0.1)
    n = 10
    o.caixa(None, 'castelo', *dir_(195, 10.9), 15)
    s.saque(*dir_(150, 4.4), 'Church')
    s.saque(*dir_(250, 4.6), 'Office')

    def pedras():
        b = bloco('menires')
        for i in range(1, n):
            a = 360 * i / n
            x, z = dir_(a, 8.7)
            quem, k = ('menir_c', 1.45) if i % 3 == 0 else ('menir_a', (1.75, 1.6, 1.9)[i % 3])
            if v and i == 3:
                with b.frame(*(lambda q: (q[0], 0.25, q[1]))(dir_(a, 7.9)), a + 28, 86, 0, 1.55): desenha(b, 'menir_c', 0, 0, 0)
                continue
            if v and i == 7:
                with b.frame(x, -2.7, z, a + 180, 14, 0, 1.6): desenha(b, 'menir_a', 0, 0, 0)
                continue
            with b.frame(x, -0.12, z, a + 180, 3 * ((i * 5) % 3 - 1), 2 * ((i * 7) % 3 - 1), k): desenha(b, quem, 0, 0, 0, 0, i)
        p = bloco('portal')
        for xx in (-1.9, 1.9): pedra_talhada(p, xx - 0.55, -1.2, 8.3, xx + 0.55, 4.2, 9.2, 'CastleStoneDark', 0.12)
        if not v: pedra_talhada(p, -2.9, 4.2, 8.2, 2.9, 5.05, 9.3, 'CastleStone', 0.14)
        else:
            with p.frame(3.6, 0.0, 10.6, 24, 0, 8): pedra_talhada(p, -2.2, 0.05, -0.55, 2.2, 0.9, 0.55, 'CastleStone', 0.14)
        g = bloco('runas')
        m = 48
        for r0, r1 in ((4.95, 5.05), (3.35, 3.43)):
            for i in range(m):
                if v and (i * 7) % 11 < 3: continue
                q = [(dir_(360 * (i + e) / m, r)[0], 0.275, dir_(360 * (i + e) / m, r)[1]) for e, r in ((0, r0), (0, r1), (1, r1), (1, r0))]
                g.g.quad(*q, 'LumeCyan')
        for i in range(n):
            with g.frame(*(lambda q: (q[0], 0.275, q[1]))(dir_(360 * i / n, 4.2)), 360 * i / n):
                g.g.quad((-0.05, 0, -0.45), (-0.05, 0, 0.45), (0.05, 0, 0.45), (0.05, 0, -0.45), 'LumeCyan')
                sg = 1 if i % 2 else -1
                for w in (0.0, 0.26) if i % 3 else (0.1,):
                    q = [(0.05 * sg, 0, w), (0.05 * sg, 0, w + 0.1), (0.3 * sg, 0, w + 0.28), (0.3 * sg, 0, w + 0.18)]
                    g.g.quad(*(q if sg > 0 else q[::-1]), 'LumeCyan')
        for a in (60, 180, 300): luz(g, *(lambda q: (q[0], 1.2, q[1]))(dir_(a, 5.0)), 'LumeCyan', 9, 1.6, 0.03, 0.5)
        if v:
            with g.frame(0, 0.4, 0):
                for sg in (-1, 1):
                    with g.frame(sg * 1.35, 0, 0, sg * 12, 0, sg * -9): pedra_talhada(g, -0.75, 0, -0.6, 0.75, 0.95, 0.6, 'CastleStoneDark', 0.1)
                cristal_grande(g, (0, -0.2, 0), (0.25, 5.4, 0.1), 0.62, seed=6)
                for i in range(5):
                    x, z = dir_(72 * i + 15, 0.45)
                    cristal_grande(g, (x, -0.1, z), (x * 2.6, 1.5 + 0.5 * (i % 3), z * 2.6), 0.2, seed=i + 2, solido=False)
            luz(g, 0, 3.0, 1.2, 'LumeCyan', 16, 2.4, 0.04, 0.5)
        w = bloco('mato')
        for i in range(n): capim(w, *(lambda q: (q[0], 0, q[1]))(dir_(36 * i + 14, 9.3)), 0.5, 6, i + 1)
    o.depois.append(pedras)
    o.calcada([(0, 6.6), (0, 12.4)], 2.2)
    o.vistas += [('longe', (11, 2.2, 23), (0, 2.2, 0), 24), ('dentro', (1.2, 1.9, 5.4), (0, 1.6, -4), 15), ('cima', (9, 11, 13), (0, 0, 0), 22)]
    o.termina()


def santuario(nome, v=0):
    o = Obra(nome)
    c = o.corpo('base', fora='castelo', te=0.0)
    s = c.sala('piso', -3.6, 3.6, -3.6, 3.6, 0.2, ceu=True, piso='laje')
    c.solido(-2.7, 2.7, -2.7, 2.7, 0.2, 0.4, 'CastleStoneLight')
    if v:
        for q in ((2.4, 3.6, 2.6, 3.6), (3.0, 3.6, 1.6, 2.6), (1.4, 2.4, 3.1, 3.6), (-3.6, -3.0, -3.6, -2.4)): c.vazio(*q, -0.4, 0.6)
    if not v:
        quadro_pedra(c, -2.65, 2.65, -2.65, 2.65, 4.6, 5.3, 0.8, 'CastleStoneLight')
        telha_piramide(c, -2.65, 2.65, -2.65, 2.65, 5.3, 3.4)
    else:
        c.solido(-2.65, 2.65, -2.65, -1.85, 4.6, 5.3, 'CastleStoneLight')
        c.solido(-2.65, -1.85, -1.85, -0.7, 4.6, 5.3, 'CastleStoneLight')
        c.solido(-2.65, -1.0, -2.65, -1.85, 5.3, 5.75, 'CastleStone')
    o.item(s, 'altar', 0, 0.4, -0.35, 0)
    c.solido(-1.35, 1.35, -1.85, -1.05, 0.4, 0.85, 'CastleStoneDark')
    for x in (-3.15, 3.15): s.poe('velas_grupo', x, 0.6 if not v else -0.4)
    o.caixa(s, 'castelo' if not v else 'vila', 0, -3.15, 180)
    s.saque(-3.2, -0.9, 'Church')
    s.saque(3.2, -1.2, 'Church')
    for x in (-2.0, 2.0): o.poe('banco_jardim', x * (1.0 if not v else -1.0), 6.0 if x < 0 or not v else 6.3, 180 if x < 0 or not v else 160)

    def fora():
        b = bloco('colunas')
        pavimento(b, -2.68, 2.68, -2.68, 2.68, 0.4, 'nobre', dentro=lambda x, z: not (abs(x) < 1.4 and -1.9 < z < -1.0))
        for i, (x, z) in enumerate(((-2.25, -2.25), (2.25, -2.25), (2.25, 2.25), (-2.25, 2.25))):
            if not v or i < 2: coluna(b, x, z, 0.4, 4.6, 0.33)
            elif i == 3: coluna(b, x, z, 0.4, 1.7, 0.33, capitel=False)
        for i, (x, h) in enumerate(((-0.85, 1.25), (0.0, 1.95), (0.85, 1.25))):
            if v and i == 2: h = 0.45
            vela_gigante(b, x, 0.85, -1.45, h, 0.24, not (v and i == 2), i + 3)
        m = bloco('mato')
        for i in range(7): capim(m, *(lambda q: (q[0], 0, q[1]))(dir_(50 * i + 25, 5.6)), 0.5, 6, i + 2)
        if v:
            with b.frame(4.7, 0.36, 0.6, 8, 90):
                b.k.tube((0, -1.6, 0), (0, 1.5, 0), 0.33, 0.31, 10, 'CastleStoneLight')
                b.casco([(math.cos(math.tau * i / 8) * 0.33, y, math.sin(math.tau * i / 8) * 0.33) for i in range(8) for y in (-1.6, 1.5)])
            with b.frame(3.6, 0.1, -3.6, 35, 0, 14): pedra_talhada(b, -1.3, 0, -0.4, 1.3, 0.7, 0.4, 'CastleStoneLight', 0.08)
            entulho(b, 3.5, 0, 3.4, 1.2, 10, 0.5, 4)
            entulho(b, -4.4, 0, -3.6, 1.0, 8, 0.45, 7)
            cristais(m, 2.6, 0.35, -0.2, 0.8, 1.9, 7, seed=5, alcance=8)
            cristais(m, -4.6, 0, 1.4, 0.6, 1.1, 6, seed=9)
    o.depois.append(fora)
    o.calcada([(0, 3.8), (0, 8.8)], 2.0)
    o.vistas += [('longe', (9, 1.7, 15), (0, 3.4, 0), 24), ('altar', (0.8, 1.9, 4.6), (0, 1.9, -1.5), 18), ('tras', (-5, 2.6, -8), (0, 2.4, 0), 20)]
    o.termina()


def capela(nome, v=0):
    o = Obra(nome)
    c = o.corpo('capela', 0, -1.6, 0, fora='castelo' if not v else [(1.2, 'castelo'), (None, 'reboco_creme')], te=0.6, madeira=False)
    s = c.sala('nave', -3.5, 3.5, -6, 6, 0.2, 6.0, piso='lajota', parede='nave' if not v else 'reboco_creme', cobre=0)
    c.soco(-3.5, 3.5, -6, 6, y1=0.8)
    c.telhado(-3.5, 3.5, -6, 6, 6.2, 4.2, 'z', 'ardosia' if not v else 'telha', 0.45, tesouras=3.0)
    c.solido(-2.2, 2.2, -6, -3.5, 0.2, 0.4, 'CastleStoneLight')
    if not v:
        c.janela('nave', 's', 0, 2.6, 4.2, y=1.6, tipo='vitral')
        at_ = c.sala('atrio', -2.0, 2.0, 6.6, 9.4, 0.2, 4.0, piso='laje', parede='sala', teto='CastleStoneDark')
        c.porta('nave', 'atrio', 'n', 0, 2.0, 2.7)
        c.abre('atrio', 'fora', 'n', 0, 2.4, 3.3, 'ogiva')
        for l in 'lo': c.abre('atrio', 'fora', l, 8.0, 1.6, 2.9, 'ogiva')
        c.soco(-2.0, 2.0, 6.6, 9.4, y1=0.8)
        torre, y0 = (-2.6, 2.6, 6.02, 10.0), 4.7
        at_.teto('lanterna_teto', 0, 8.0)
        for l, zs in (('l', (-1.6, 1.0, 3.6)), ('o', (0.0, 2.2, 4.4))):
            for z in zs: c.janela('nave', l, z, 1.1, 3.0, y=1.5, tipo='janela_arco')
        c.porta('nave', 'fora', 'o', -2.5, 1.3, 2.5)
        filas = {-1: (-0.6, 0.9, 2.4, 3.9), 1: (-0.6, 0.9, 2.4, 3.9)}
        frente = 8.6
    else:
        for x, h in ((-1.7, 3.0), (0, 4.0), (1.7, 3.0)): c.janela('nave', 's', x, 1.1, h, y=1.6, tipo='vitral')
        sac = c.sala('sacristia', 4.1, 8.1, 1.7, 5.7, 0.2, 3.4, piso='tabua', parede='reboco_creme', vigas='x')
        c.soco(4.1, 8.1, 1.7, 5.7, y1=0.8)
        c.porta('nave', 'fora', 'n', 0, 2.0, 2.7)
        c.janela('nave', 'n', 0, 1.9, 1.9, y=3.5, tipo='rosacea')
        c.porta('nave', 'sacristia', 'l', 3.7, 1.3, 2.5)
        c.porta('sacristia', 'fora', 'l', 3.0, 1.3, 2.5)
        c.janela('sacristia', 'n', 6.1, 1.4, 1.5, tipo='janela_arco')
        c.janela('sacristia', 's', 6.1, 1.4, 1.5, tipo='janela_arco')
        torre, y0 = (4.12, 8.7, 1.1, 6.3), 4.1
        for l, zs in (('l', (-2.0, 0.0)), ('o', (-2.4, 0.0, 2.4, 4.6))):
            for z in zs: c.janela('nave', l, z, 1.1, 3.0, y=1.5, tipo='janela_arco')
        filas = {-1: (-0.6, 0.9, 2.4, 3.9), 1: (-0.6, 0.9, 2.1)}
        cunhais(c, 4.12, 8.7, 1.1, 6.3, 1.24, 8.78, lados=(-1,))
        cunhais(c, -4.1, 4.1, -6.6, 6.6, 1.24, 6.0)
        sac.canto('armario', 'nl', 'n')
        m = sac.poe('mesa_pequena', 4.6, 5.2)
        o.sobre(m, 'vela_mesa', 0, 0)
        sac.encosta('estante_livros', 's', 4.8)
        sac.encosta('comoda', 's', 7.5)
        sac.teto('lanterna_teto', 6.1, 3.7)
        sac.caixa_saque('vila', 's', 6.15)
        frente = 5.2
    x0, x1, z0, z1 = torre
    zt = z0 if v else 6.02
    c.solido(x0, x1, zt, z1, y0, 8.8)
    c.solido(x0 - (0 if v else 0.14), x1 + 0.14, zt, z1 + 0.14, 8.8, 9.05, 'CastleStoneLight')
    cantos_pedra(c, x0, x1, zt, z1, 9.05, 12.0, 0.85)
    c.solido(x0, x1, zt, z1, 12.0, 12.6, 'CastleStoneLight')
    telha_piramide(c, x0, x1, zt, z1, 12.6, 4.4, None, 'telha' if v else 'ardosia')
    o.item(None, 'sino_grande', (x0 + x1) / 2, 9.05, (zt + z1) / 2, 0, corpo=c)
    al = o.item(s, 'altar', 0, 0.4, -5.0, 0)
    for u in (-0.75, 0.75): o.sobre(al, 'vela_mesa', u, 0)
    o.sobre(al, 'livro_aberto', 0, 0.1)
    for x in (-1.7, 1.7): o.item(s, 'castical_alto', x, 0.4, -5.3, 0)
    o.item(s, 'leitoril', -1.6, 0.4, -4.05, 180)
    for lado, zs in filas.items():
        for z in zs: s.poe('banco_capela', lado * 2.3, z, 180)
    s.poe('tapete_corredor', 0, -1.4)
    s.poe('tapete_corredor', 0, 1.8)
    s.viga_lustre('lustre_ferro', 0, 0.2, 5.2)
    s.viga_lustre('lustre_ferro', 0, 3.4, 5.2)
    o.caixa(s, 'castelo', 2.95, -4.45, -90)
    s.saque(-2.9, -4.9, 'Church')
    s.saque(0.0, 4.4, 'Church')
    s.luz(0, 3.4, -3.8, 'TorchGlow', 10, 1.8)
    s.canto('pilar_vela', 'nl')
    s.canto('pilar_vela', 'no')
    o.poe('lanterna_poste', 2.4, frente + 1.6, 180)
    o.poe('banco_jardim', -6.0, 3.6, -90)
    for i, (x, z) in enumerate(((-7.4, -5.0), (-7.4, -1.8), (-9.4, -3.4))): o.poe(('tumulo_b', 'tumulo_a', 'tumulo_c')[i], x, z, 90)
    o.ponto(None, 'saque', 'Outdoor', -6.2, 0, -7.4, 0, 0.8)
    o.calcada([(0, frente + 0.3), (0, 12.2)], 2.4)
    o.depois.append(lambda: [capim(bloco('mato'), x, 0, z, 0.5, 6, i + 1) for i, (x, z) in enumerate(((-5.2, 1.0), (-8.4, -6.8), (5.4, -5.0), (5.6, -8.0), (-5.0, -9.0), (-10.0, -1.0), (9.8, 0.4)))])
    o.vistas += [('longe', (13, 1.7, 22), (0, 6, 0), 24), ('altar', (0, 1.85, 3.6), (0, 2.6, -7.6), 16), ('lado', (-16, 3, 4), (0, 5, -1), 22)]
    o.termina()


def torre_vigia():
    o = Obra('torre_vigia')
    c = o.corpo('torre', fora='castelo', te=0.8)
    ys = (0.2, 4.3, 8.4)
    a, b, d = (c.sala(n, -3.5, 3.5, -3.5, 3.5, y, 3.6, piso=p, parede='sala', vigas='x') for n, y, p in zip(('guarda', 'dormitorio', 'comando'), ys, ('laje', 'tabua', 'tabua')))
    e = c.sala('terraco', -5, 5, -5, 5, 12.5, ceu=True, piso='laje')
    var = c.sala('sacada', -0.4, 3.6, 4.3, 6.3, 8.4, ceu=True, piso='lajota')
    c.parapeito(e, 1.0, 0.45, 1.2)
    c.parapeito(var, 1.0, 0.3)
    c.soco(-3.5, 3.5, -3.5, 3.5, y1=0.8, sai=0.2)
    c.friso(-3.5, 3.5, -3.5, 3.5, 4.3)
    c.friso(-3.5, 3.5, -3.5, 3.5, 8.4)
    for lado in (-1, 1):
        for i in range(7):
            u = -4.2 + 1.4 * i
            for p, q, y0, y1 in ((4.3, 4.95, 11.4, 12.0), (4.3, 4.65, 10.8, 11.4)):
                c.solido(u - 0.18, u + 0.18, *sorted((lado * p, lado * q)), y0, y1, 'CastleStoneLight', fora=True)
                c.solido(*sorted((lado * p, lado * q)), u - 0.18, u + 0.18, y0, y1, 'CastleStoneLight', fora=True)
    for x in (-0.1, 3.0): c.solido(x, x + 0.35, 4.3, 5.6, 7.2, 7.9, 'CastleStoneLight', fora=True)
    for sx in (-1, 1):
        for sz in (-1, 1): c.solido(*sorted((sx * 3.4, sx * 4.9)), *sorted((sz * 3.4, sz * 4.9)), -1.4, 2.6, fora=True)
        for sz in (-1, 1): c.solido(*sorted((sx * 3.4, sx * 4.6)), *sorted((sz * 3.4, sz * 4.6)), 2.6, 6.6, fora=True)
    cantos_pedra(c, -5, 5, -5, 5, 12.5, 16.0, 0.75)
    quadro_pedra(c, -5, 5, -5, 5, 16.0, 16.5, 0.75, 'WoodDark')
    telha_piramide(c, -5, 5, -5, 5, 16.5, 5.0, 'CastleBanner')
    for p, q in (('guarda', 'dormitorio'), ('dormitorio', 'comando'), ('comando', 'terraco')): c.escada(p, q, -2.74, -0.99, 'n', 1.5, 'U', 'pedra', 'd', 'pedra')
    c.porta('guarda', 'fora', 'n', 1.7, 1.4, 2.5)
    c.janela('guarda', 'l', 0.4, 1.0, 1.5, y=1.2, tipo='janela_arco')
    c.janela('guarda', 's', 1.6, 1.0, 1.5, y=1.2, tipo='janela_arco')
    for s in ('dormitorio', 'comando'):
        c.janela(s, 'l', -1.4, 1.4, 1.8, tipo='janela_arco')
        c.janela(s, 's', 1.6, 1.4, 1.8, tipo='janela_arco')
        c.janela(s, 's', -1.7, 1.2, 1.8, tipo='janela_arco')
    c.janela('dormitorio', 'n', 1.7, 1.4, 1.8, tipo='janela_arco')
    c.janela('comando', 'l', 1.8, 1.4, 1.8, tipo='janela_arco')
    c.porta('comando', 'sacada', 'n', 1.6, 1.3, 2.5)
    a.encosta('suporte_armas', 's', -1.6)
    a.canto('barril', 'sl')
    a.poe('mesa_redonda', 2.0, -1.0)
    for q in (0, 180, 270): a.poe('banqueta', 2.0 + dir_(q, 0.92)[0], -1.0 + dir_(q, 0.92)[1], q + 180)
    a.encosta('escudo_parede', 'l', 2.2, y=1.6)
    a.encosta('tocha_parede', 'l', -1.4, y=1.6)
    a.encosta('tocha_parede', 'n', 0.5, y=1.7)
    b.encosta('beliche', 'l', 1.0)
    b.canto('armario', 'nl', 'l')
    b.encosta('arca', 'l', -2.9)
    b.encosta('tocha_parede', 'n', 0.4, y=1.7)
    b.teto('lanterna_teto', 1.8, -1.6)
    b.caixa_saque('vila', 's', 0.62)
    d.poe('mesa_mapa', 1.6, -0.45, 90)
    d.encosta('estante_livros', 'l', 0.4)
    d.caixa_saque('castelo', 's', 0.62)
    d.teto('lustre_ferro', 1.8, -0.9)
    d.encosta('tocha_parede', 'n', 0.4, y=1.7)
    d.posto(0.9, 1.6, 0, 'armadura_oca', 14)
    a.poe('tapecaria_c', -0.19, 0.6, 90, 0.35)
    for q in (a, b, d): q.encosta('lanterna_parede', 'n', -1.85, y=3.75, livre=True, alcance=8, forca=2.4)
    a.saque(0.6, 0.6, 'Armory')
    b.saque(1.6, -0.6, 'Hunting')
    d.saque(0.4, 0.9, 'Office')
    e.poe('balista', 2.4, 2.4, 40)
    e.poe('braseiro', 3.6, -3.6)
    e.poe('caixote', -3.7, -3.8, 8)
    e.saque(2.4, -1.8, 'Armory')
    o.posto(3.4, 8.2, 0, 'lanceiro_oco', 18)
    o.poe('lanterna_poste', 0.2, 7.4, 0)
    o.poe('estandarte', -4.33, 0, -90, y=4.9)
    o.poe('boneco_treino', -6.8, 3.0, -90)
    o.poe('pilha_lenha', 6.0, 0.6, 90)
    o.poe('barril', 6.0, 2.2)
    o.calcada([(1.7, 5.4), (1.7, 7.6), (0, 11)], 2.2)
    o.depois.append(lambda: [capim(bloco('mato'), *(lambda q: (q[0], 0, q[1]))(dir_(q, 7.6)), 0.5, 6, q) for q in (70, 130, 170, 215, 250, 330)])
    o.vistas += [('longe', (20, 1.7, 30), (0, 10.5, 0), 24), ('terraco', (-3.9, 14.15, -2.6), (4, 13.4, 3), 15), ('sacada', (14, 6, 16), (1, 9, 4), 24)]
    o.termina()


def torre_rachada():
    o = Obra('torre_rachada')
    c = o.corpo('torre', fora='castelo', te=0.8, musgo=0.25)
    a = c.sala('guarda', -3.5, 3.5, -3.5, 3.5, 0.2, 3.6, piso='laje', parede='sala', vigas='x')
    b = c.sala('dormitorio', -3.5, 3.5, -3.5, 3.5, 4.3, 3.6, piso='laje', parede='sala')
    d = c.sala('topo', -4.3, 4.3, -4.3, 4.3, 8.4, ceu=True, piso='laje')
    c.soco(-3.5, 3.5, -3.5, 3.5, y1=0.8, sai=0.2)
    c.friso(-3.5, 3.5, -3.5, 3.5, 4.3)
    for sx, sz in ((-1, -1), (1, -1), (-1, 1)):
        c.solido(*sorted((sx * 3.4, sx * 4.9)), *sorted((sz * 3.4, sz * 4.9)), -1.4, 2.6, fora=True)
        c.solido(*sorted((sx * 3.4, sx * 4.6)), *sorted((sz * 3.4, sz * 4.6)), 2.6, 6.6, fora=True)
    for x0, z0, y0 in ((3.4, -0.2, 7.2), (2.9, 0.5, 6.1), (2.3, 1.3, 5.3), (1.7, 2.0, 5.3), (1.0, 2.7, 6.0), (0.4, 3.4, 6.9)): c.vazio(x0, 4.32, z0, 4.32, max(y0, 5.3), 8.6)
    for x0, z0, x1 in ((3.5, -1.3, 4.3), (2.9, -0.6, 4.3), (2.2, 0.1, 4.3), (1.5, 0.9, 4.3), (0.9, 1.8, 4.3), (0.5, 3.0, 4.3)): c.vazio(x0, 4.32, z0, 4.32, 7.7, 8.6)
    oeste = (6.6, 5.9, 6.2, 5.0, 4.2, 3.0, 2.2, 1.4)
    for i, h in enumerate(oeste):
        z = -4.3 + i * 1.075
        if i in (2, 5):
            c.solido(-4.3, -3.5, z, z + 1.075, 8.4, 9.4)
            if i == 2: c.solido(-4.3, -3.5, z, z + 1.075, 11.2, 8.4 + h)
        else: c.solido(-4.3, -3.5, z, z + 1.075, 8.4, 8.4 + h)
    sul = (5.4, 4.6, 4.9, 3.4, 2.4, 1.6, 1.2)
    for i, h in enumerate(sul):
        x = -3.5 + i * 1.114
        if i == 2:
            c.solido(x, x + 1.114, -4.3, -3.5, 8.4, 9.4)
            c.solido(x, x + 1.114, -4.3, -3.5, 11.2, 8.4 + h)
        else: c.solido(x, x + 1.114, -4.3, -3.5, 8.4, 8.4 + h)
    for i, h in enumerate((1.3, 1.0, 1.1, 0.9)): c.solido(-3.5 + i, -2.5 + i, 3.5, 4.3, 8.4, 8.4 + h)
    for i, h in enumerate((1.1, 0.9, 1.0)): c.solido(3.5, 4.3, -3.5 + i * 0.73, -2.77 + i * 0.73, 8.4, 8.4 + h)
    for p, q in (('guarda', 'dormitorio'), ('dormitorio', 'topo')): c.escada(p, q, -2.74, -0.99, 'n', 1.5, 'U', 'pedra', 'd', 'pedra')
    c.porta('guarda', 'fora', 'n', 1.4, 1.4, 2.5)
    c.janela('guarda', 'l', -0.4, 1.0, 1.5, y=1.2, tipo='janela_arco')
    c.janela('guarda', 's', 1.6, 1.0, 1.5, y=1.2, tipo='janela_arco')
    for x in (-1.7, 1.6): c.janela('dormitorio', 's', x, 1.3, 1.8, tipo='vazia')
    c.janela('dormitorio', 'l', -2.2, 1.2, 1.8, tipo='vazia')
    a.encosta('suporte_armas', 's', -1.6)
    a.canto('barril', 'sl')
    a.poe('mesa_taverna', 2.2, -1.9, 0)
    a.poe('banco', 2.2, -1.15, 180)
    a.encosta('tocha_parede', 'l', 1.6, y=1.6)
    a.encosta('tocha_parede', 'o', -2.9, y=1.6)
    b.canto('caixote', 'sl')
    b.caixa_saque('vila', 's', 0.62)
    b.encosta('tocha_parede', 'l', -0.9, y=1.7)
    for q in (a, b): q.encosta('lanterna_parede', 'n', -1.85, y=3.75, livre=True, alcance=8, forca=2.4)
    b.posto(0.9, -1.4, 40, 'arqueiro_oco', 8)
    o.caixa(d, 'castelo', 0.75, -2.95, 0)
    a.saque(0.6, 1.2, 'Armory')
    b.saque(2.4, -0.4, 'Hunting')
    o.posto(2.0, 8.6, 0, 'armadura_oca', 16)

    def fora():
        r = bloco('ruina')
        tonsPedra, rng = ('CastleStoneLight', 'CastleStone', 'StoneBlock'), random.Random(21)

        def quebra(eixo, f0, f1, passos, semente):
            ponto = lambda u, y, f: Vector((f, y, u) if eixo == 'z' else (u, y, f))
            for i, (u0, u1, topo) in enumerate(passos):
                for lado, viz in ((u0, i - 1), (u1, i + 1)):
                    if not 0 <= viz < len(passos) or passos[viz][2] - topo < 0.12: continue
                    sobe = min(1.5, passos[viz][2] - topo) * rng.uniform(0.75, 0.95)
                    foge = (1 if lado == u0 else -1) * min((u1 - u0) * 0.92, 0.35 + sobe * rng.uniform(0.7, 1.0))
                    pts = []
                    for f, k in ((f0 + 0.03, rng.uniform(0.8, 1)), (f1 - 0.03, rng.uniform(0.8, 1))):
                        pts += [ponto(lado, topo - 0.1, f), ponto(lado, topo + sobe * k, f), ponto(lado + foge * k, topo - 0.1, f), ponto(lado + foge * k * 0.5, topo + sobe * 0.62 * k, f), ponto(lado + foge * k * 0.86, topo + sobe * 0.2, f)]
                    rocha(r, pts, tonsPedra, semente + i * 2 + (lado == u1))
        quebra('z', -4.3, -3.5, [(-4.3 + i * 1.075, -3.225 + i * 1.075, 9.4 if i == 5 else 8.4 + h) for i, h in enumerate(oeste)], 100)
        quebra('x', -4.3, -3.5, [(-3.5 + i * 1.114, -2.386 + i * 1.114, 8.4 + h) for i, h in enumerate(sul)], 130)
        quebra('x', 3.5, 4.3, [(-3.5, -2.5, 9.7), (-2.5, -1.5, 9.4), (-1.5, -0.5, 9.5), (-0.5, 0.5, 9.3), (0.5, 1.0, 6.9), (1.0, 1.7, 6.0), (1.7, 3.5, 5.3)], 160)
        quebra('z', 3.5, 4.3, [(-3.5, -2.77, 9.5), (-2.77, -2.04, 9.3), (-2.04, -1.3, 9.4), (-1.3, -0.2, 7.7), (-0.2, 0.5, 7.2), (0.5, 1.3, 6.1), (1.3, 3.5, 5.3)], 190)
        for i, (x, z, larga, h, giro) in enumerate(((3.0, -0.95, 0.62, 0.8, 10), (2.15, -0.25, 0.6, 1.0, 40), (1.4, 0.55, 0.62, 0.75, 50), (0.75, 1.45, 0.62, 0.95, 70), (0.2, 2.6, 0.55, 0.8, 80))): pedregulho(r, (x, 8.4 + h * 0.36, z), (larga, h * 0.62, 0.36), 220 + i, 16, (giro, 0, 0), tonsPedra, chao=8.36)
        entulho(r, 5.9, 0, 4.4, 2.0, 18, 0.9, 5)
        entulho(r, 7.6, 0, 1.6, 1.3, 10, 0.6, 9)
        entulho(r, 4.6, 0, 7.0, 1.0, 8, 0.5, 11)
        with r.frame(7.8, 0.25, 5.4, 30, 0, 12): pedra_talhada(r, -1.2, 0, -0.45, 1.2, 0.9, 0.45, 'CastleStone', 0.1)
        entulho(r, 2.6, 4.3, 2.6, 0.8, 7, 0.34, 6)
        for p, q in (((3.4, 8.1, -3.0), (3.9, 7.9, 0.6)), ((0.2, 8.15, 3.3), (2.6, 7.7, 3.9))): r.d.tube(p, q, 0.13, 0.12, 6, 'WoodDark')
        cristais(r, 6.6, 0.1, -2.4, 0.8, 1.8, 7, seed=4, alcance=8)
        cristais(r, 3.0, 4.32, 3.0, 0.45, 0.9, 5, seed=8, alcance=6)
        for q in (70, 130, 170, 215, 250, 330): capim(bloco('mato'), *(lambda w: (w[0], 0, w[1]))(dir_(q, 7.8)), 0.5, 6, q)
    o.depois.append(fora)
    o.calcada([(1.4, 5.2), (1.0, 11)], 2.2)
    o.vistas += [('longe', (18, 1.7, 22), (0, 7, 0), 24), ('rombo', (9, 8, 11), (0, 7, 0), 20), ('topo', (-0.8, 10.05, -1.6), (5, 8.6, 4), 15), ('quarto', (-0.2, 5.95, -2.6), (3, 5.4, 3), 15)]
    o.termina()


pecas = {'farol_lume': lambda: farol('farol_lume'), 'farol_lume_2': lambda: farol('farol_lume_2', 1), 'aqueduto': lambda: aqueduto('aqueduto'), 'aqueduto_2': lambda: aqueduto('aqueduto_2', 1), 'necropole': necropole, 'circulo': lambda: circulo('circulo'), 'circulo_2': lambda: circulo('circulo_2', 1), 'santuario': lambda: santuario('santuario'), 'santuario_partido': lambda: santuario('santuario_partido', 1), 'capela': lambda: capela('capela'), 'capela_2': lambda: capela('capela_2', 1), 'torre_vigia': torre_vigia, 'torre_rachada': torre_rachada}
if __name__ == '__main__':
    import traceback
    quais = [a for a in args() if a in pecas] or list(pecas)
    for q in quais:
        try: pecas[q]()
        except Exception:
            print('QUEBROU', q)
            traceback.print_exc()
