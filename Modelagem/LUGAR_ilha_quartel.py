from LUGAR_ilha_naval_kit import *
from OFICINA_chao import Chao

fossoY, andar, cupulaY = -1.2, 2.9, 6.6
centro = Vector((0.0, cupulaY, -8.0))
raioCupula = 9.2
pisos['qn_terra'] = dict(lado=(3.0, 3.0), tons=('Dirt',), chance=0.0)
cor_piso['qn_terra'], borda_piso['qn_terra'] = 'Dirt', 'Dirt'
estilos['qn_muro'] = dict(estilos['concreto'], base='ConcreteDark', tons=('ConcreteDark',), raros=('ConcreteDark',), juntas=(2.4, 1.7, 0.035, 0.01, 'SteelGrayDark'))
estilos['qn_verde'] = dict(estilos['concreto'], base='OliveLight', tons=('OliveLight',), raros=('OliveLight',), juntas=(2.4, 1.7, 0.035, 0.01, 'OliveDark'))
parede('qn_sala', 'PlasterCream', 'OliveLight', 1.2)
parede('qn_radar', 'PlasterWhite', 'LeadGray', 1.2)


def linha(o):
    c = o.corpo('linha', 0, 0, 0, fora=[(2.2, 'qn_muro'), (None, 'qn_verde')], te=0.5, moderno=True)
    terra = dict(ceu=True, sob=True, piso='qn_terra', laje=0.35)
    for i, q in enumerate(((-38.0, -21.6, 9.0, 25.4), (-21.6, -5.6, 1.0, 22.0), (-14.6, 24.0, 16.6, 30.0))): c.sala('terra%d' % i, *q, 0.06, **terra)
    c.sala('calcada', -13.0, 12.4, -20.0, 3.0, 0.06, **dict(terra, piso='nav_piso'))
    fosso = dict(ceu=True, laje=0.4, piso='nav_piso', parede='qn_muro', interno=True)
    c.sala('soleira', -9.2, -8.1, -3.6, -1.2, fossoY, **fosso)
    c.sala('trin_1', -25.5, -9.2, 15.0, 17.4, fossoY, **fosso)
    c.sala('trin_2', -11.6, -9.2, 17.4, 23.6, fossoY, **fosso)
    c.sala('trin_3', -9.2, 11.6, 21.2, 23.6, fossoY, **fosso)
    c.sala('trin_4', -11.6, -9.2, -4.0, 15.0, fossoY, **fosso)
    c.sala('saida_1', -20.0, -18.0, 11.7, 15.0, fossoY, **fosso)
    c.sala('saida_2', 2.0, 4.0, 23.6, 26.9, fossoY, **fosso)
    b = dict(h=2.7, cobre=0.9, laje=0.4, piso='nav_piso', parede='nav_tunel', teto='Concrete')
    for nome, x0, x1, z0, z1 in (('casamata_o', -33.0, -26.0, 12.5, 19.5), ('casamata_l', 12.1, 19.1, 18.9, 25.9)):
        c.sala(nome, x0, x1, z0, z1, fossoY, **b)
        c.solido(x0 - 1.4, x1 + 1.4, z0 - 1.4, z1 + 1.4, 2.25, 2.75, 'ConcreteDark', fora=True)
    c.escada('saida_1', 'terra1', -19.0, 13.55, 's', 1.8, material='concreto', guarda=None)
    c.escada('saida_2', 'terra2', 3.0, 25.05, 'n', 1.8, material='concreto', guarda=None)
    c.abre('trin_1', 'casamata_o', 'o', 16.2, 1.8, 2.45, **livre)
    c.abre('trin_3', 'casamata_l', 'l', 22.4, 1.8, 2.45, **livre)
    fresta = dict(tipo='vazia')
    for z in (14.6, 17.4): c.janela('casamata_o', 'o', z, 2.2, 0.5, 1.45, **fresta)
    for x in (-31.2, -27.8): c.janela('casamata_o', 'n', x, 2.2, 0.5, 1.45, **fresta)
    c.janela('casamata_o', 's', -29.5, 2.6, 0.5, 1.45, **fresta)
    for x in (13.9, 17.3): c.janela('casamata_l', 'n', x, 2.2, 0.5, 1.45, **fresta)
    c.janela('casamata_l', 'l', 22.4, 3.0, 0.5, 1.45, **fresta)
    c.janela('casamata_l', 's', 15.6, 2.6, 0.5, 1.45, **fresta)
    radar(c)
    return c


def radar(c):
    baixo_ = dict(h=3.6, laje=0.4, teto='PlasterWhite')
    alto = dict(h=3.2, teto='PlasterWhite')
    c.sala('abrigo', -7.6, 0.4, -16, -0.4, fossoY, parede='qn_sala', piso='nav_vinil_verde', **baixo_)
    c.sala('banho', 0.8, 7.6, -3.0, -0.4, fossoY, parede='azulejo', piso='nav_vinil_verde', **baixo_)
    c.sala('arsenal', 0.8, 7.6, -16.0, -10.6, fossoY, parede='nav_cofre', piso='nav_aco', **baixo_)
    c.sala('escada0', 0.8, 7.6, -10.2, -3.4, fossoY, parede='qn_sala', piso='nav_piso', **baixo_)
    c.sala('radar', -7.6, 0.4, -16, -0.4, andar, parede='qn_radar', piso='nav_vinil', **alto)
    c.sala('antessala', 0.8, 7.6, -3.0, -0.4, andar, parede='qn_sala', piso='nav_vinil', **alto)
    c.sala('oficial', 0.8, 7.6, -16.0, -10.6, andar, parede='qn_sala', piso='nav_vinil', **alto)
    c.sala('escada1', 0.8, 7.6, -10.2, -3.4, andar, parede='qn_sala', piso='nav_piso', **alto)
    c.sala('plato', -9.4, 9.4, -17.4, 1.4, cupulaY, ceu=True, sob=True, piso='nav_aco', laje=0.5)
    c.solido(-9.4, 9.4, -17.4, 1.4, 6.1, 6.6, 'ConcreteDark', fora=True)
    c.solido(-8.4, 8.4, -16.8, 0.4, 2.2, 2.6, 'Hazard', fora=True)
    for de, para in (('escada0', 'escada1'), ('escada1', 'plato')): c.escada(de, para, 6.7, -5.0, 's', 1.7, 'U', 'concreto', 'd', 'amarelo', degraus=22)
    c.porta('abrigo', 'soleira', 'o', -2.4, 1.6, 2.5, **forte)
    c.porta('abrigo', 'arsenal', 'l', -13.0, 1.4, 2.5, **forte)
    c.porta('abrigo', 'escada0', 'l', -7.4, 1.4, 2.5, **ferro)
    c.porta('abrigo', 'banho', 'l', -1.7, 1.3, 2.5, **ferro)
    c.porta('radar', 'escada1', 'l', -7.4, 1.4, 2.5, **ferro)
    c.porta('oficial', 'radar', 'o', -13.0, 1.4, 2.5, **ferro)
    c.porta('antessala', 'radar', 'o', -1.7, 1.4, 2.5, **ferro)
    c.porta('antessala', 'escada1', 's', 3.0, 1.3, 2.5, **ferro)
    b = c.sala('sacada', 8.1, 11.0, -4.6, 1.0, andar, ceu=True, laje=0.35, piso='nav_piso')
    c.escada('fora', 'sacada', 9.6, -9.1, 'n', 1.8, material='concreto', guarda='amarelo')
    c.parapeito(b, 1.0, 0.18, cor='Hazard', lados='nl')
    c.porta('antessala', 'sacada', 'l', -1.7, 1.4, 2.5, **forte)
    for z in (-13.4, -9.6, -4.6): c.janela('radar', 'o', z, 2.2, 1.0, 1.3, **reta)
    for x in (-5.6, -1.8): c.janela('radar', 'n', x, 2.2, 1.0, 1.3, **reta), c.janela('radar', 's', x, 2.2, 1.0, 1.3, **reta)
    c.janela('oficial', 's', 4.0, 2.4, 1.0, 1.3, **reta)
    c.janela('oficial', 'l', -13.4, 2.2, 1.0, 1.3, **reta)
    c.janela('antessala', 'n', 4.2, 2.4, 1.0, 1.3, **reta)
    for z in (-12.4, -4.0): c.janela('abrigo', 'o', z - 1.4, 2.0, 0.5, 2.4, **reta) if z < -5 else None


def geodesica(o):
    b, v, noite = bloco('cupula'), bloco('cupula_dentro'), bloco('cupula_noite')
    me = bmesh.new()
    bmesh.ops.create_icosphere(me, subdivisions=2, radius=1.0)
    pontos = lambda f: [Vector((q.co.x, q.co.z, q.co.y)) * raioCupula + centro + Vector((0, 0.9, 0)) for q in f.verts]
    chao_ = cupulaY - 0.02
    faces = sorted([pontos(f) for f in me.faces], key=lambda f: tuple(round(w, 2) for w in sum(f, Vector())))
    me.free()
    arestas = {}
    for f in faces:
        m = sum(f, Vector()) / 3
        n = (m - centro - Vector((0, 0.9, 0))).normalized()
        if max(q.y for q in f) < chao_ + 0.4: continue
        rumo = math.degrees(math.atan2(m.x - centro.x, m.z - centro.z)) % 360
        if m.y < chao_ + 2.9 and (rumo > 325 or rumo < 35): continue
        for a, c in ((0, 1), (1, 2), (2, 0)):
            chave = tuple(sorted((tuple(round(w, 2) for w in f[a]), tuple(round(w, 2) for w in f[c]))))
            arestas[chave] = (f[a], f[c], n)
        falta = (round(m.x * 3) + round(m.z * 5) + round(m.y)) % 13 == 3
        if falta: continue
        g = [m + (q - m) * 0.97 for q in f]
        g = [Vector((q.x, max(q.y, chao_), q.z)) for q in g]
        cor = 'EyeWhite' if (round(m.x * 7 + m.z * 3)) % 5 else 'PlasterWhite'
        vira(b.k, [q + n * 0.03 for q in g], cor, n)
        vira(v.k, [q - n * 0.03 for q in g], 'WinterShade', -n)
        b.casco([q + n * w for q in g for w in (-0.08, 0.05)])
        if (round(m.x * 11) + round(m.z * 7) + round(m.y * 5)) % 9 < 5: vira(noite.gn, [q + n * 0.06 for q in g], 'PlasterCream', n)
    for a, c, n in arestas.values():
        if a.y < chao_ - 0.05 and c.y < chao_ - 0.05: continue
        if a.y < chao_ or c.y < chao_:
            alto, fundo = (a, c) if a.y > c.y else (c, a)
            a, c = alto, alto.lerp(fundo, (alto.y - chao_) / (alto.y - fundo.y))
        b.k.tube(a, c, 0.075, None, 5, 'LeadGray', (True, True))
    base_ = raioCupula * 0.994
    n = 24
    for i in range(n):
        a0, a1 = math.tau * i / n, math.tau * (i + 1) / n
        g = (math.degrees((a0 + a1) / 2)) % 360
        if g > 350 or g < 10: continue
        p = lambda a, r, y: (centro.x + math.sin(a) * r, y, centro.z + math.cos(a) * r)
        for r0, r1, f in ((base_ + 0.12, None, 1), (base_ - 0.12, None, -1)): vira(b.k, [p(a0, r0, chao_), p(a1, r0, chao_), p(a1, r0, chao_ + 0.45), p(a0, r0, chao_ + 0.45)], 'Hazard', (math.sin(a0) * f, 0, math.cos(a0) * f))
        vira(b.k, [p(a0, base_ + 0.12, chao_ + 0.45), p(a1, base_ + 0.12, chao_ + 0.45), p(a1, base_ - 0.12, chao_ + 0.45), p(a0, base_ - 0.12, chao_ + 0.45)], 'Hazard', (0, 1, 0))
        b.casco([p(a, r, y) for a in (a0, a1) for r in (base_ - 0.12, base_ + 0.12) for y in (chao_, chao_ + 0.45)])
    q = bloco('cupula_pe')
    with q.frame(*centro):
        q.k.tube((0, 0, 0), (0, 0.5, 0), 1.5, 1.3, 14, 'ConcreteDark')
        q.k.tube((0, 0.5, 0), (0, 2.6, 0), 0.5, 0.38, 12, 'LeadGray')
        q.solido(-1.0, 0, -1.0, 1.0, 0.5, 1.0)
        q.solido(-0.4, 0, -0.4, 0.4, 5.0, 0.4)
        q.marca('gira', 'cupula_antena', 0, 2.6, 0, 0, 20, 0)
    q = bloco('cupula_antena')
    with q.frame(centro.x, centro.y + 2.6, centro.z):
        k = q.k
        k.tube((0, 0, 0), (0, 0.5, 0), 0.42, 0.36, 12, 'Hazard')
        for s in (-1, 1): k.tijolo(s * 0.55 - 0.08, 0.27, -0.35, s * 0.55 + 0.08, 2.0, 0.35, 'LeadGray')
        k.tijolo(-0.6, 0.27, -0.35, 0.6, 0.47, 0.35, 'LeadGray')
        with q.frame(0, 1.75, 0, 0, -14):
            anel = lambda r, d, m=20: [(math.cos(math.tau * i / m) * r, math.sin(math.tau * i / m) * r, d) for i in range(m)]
            raios = ((0.12, 0.32), (1.0, 0.42), (1.9, 0.72), (2.7, 1.2))
            for (r0, d0), (r1, d1) in zip(raios, raios[1:]):
                a, c = anel(r0, d0), anel(r1, d1)
                for i in range(20):
                    j = (i + 1) % 20
                    vira(k, [a[i], a[j], c[j], c[i]], 'EyeWhite', (-a[i][0] * 0.5, -a[i][1] * 0.5, 1))
                    vira(k, [(x, y, z - 0.05) for x, y, z in (a[i], a[j], c[j], c[i])], 'LeadGray', (a[i][0] * 0.5, a[i][1] * 0.5, -1))
            m = anel(2.72, 1.2)
            for i in range(20): k.tube(m[i], m[(i + 1) % 20], 0.05, None, 5, 'HullRed', (False, False))
            for i in range(3): k.tube((math.cos(math.tau * i / 3) * 1.9, math.sin(math.tau * i / 3) * 1.9, 0.72), (0, 0, 2.5), 0.04, None, 5, 'SteelGrayDark')
            k.tube((0, 0, 2.35), (0, 0, 2.75), 0.2, 0.12, 10, 'HullRed')
            k.tijolo(-0.5, -0.4, -0.5, 0.5, 0.4, 0.34, 'SteelGrayDark')
    luz(bloco('cupula_pe'), centro.x + 3.6, centro.y + 3.4, centro.z, 'PlasterCream', 13, 2.4)
    luz(bloco('cupula_pe'), centro.x - 3.6, centro.y + 3.4, centro.z, 'NadirRed', 11, 1.4)


def orelha(b, x, z, yaw, r=4.6):
    with b.frame(x, 0, z, yaw):
        k = b.k
        k.tijolo(-2.6, -0.4, -2.4, 2.6, 0.3, 1.4, 'ConcreteDark', sem='b')
        b.solido(-2.6, -0.4, -2.4, 2.6, 0.3, 1.4)
        y = r + 0.9
        n = 18
        with b.frame(0, y, 0, 0, -8):
            aneis = [[(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, d) for i in range(n)] for q, d in ((0.15, -0.95), (r * 0.4, -0.75), (r * 0.72, -0.3), (r, 0.45))]
            for a, c in zip(aneis, aneis[1:]):
                for i in range(n):
                    j = (i + 1) % n
                    f = [a[i], a[j], c[j], c[i]]
                    vira(k, f, 'EyeWhite' if a is not aneis[1] else 'PlasterWhite', (0, 0, 1))
                    g = [(u, v, w - 0.09) for u, v, w in f]
                    vira(k, g, 'LeadGray', (0, 0, -1))
                    b.casco(f + g)
            for i in range(n):
                p, q = aneis[-1][i], aneis[-1][(i + 1) % n]
                k.tube(p, q, 0.09, None, 5, 'HullRed', (False, False))
            for i in range(0, n, 3): k.tube((aneis[1][i][0], aneis[1][i][1], aneis[1][i][2] - 0.14), (aneis[-1][i][0], aneis[-1][i][1], aneis[-1][i][2] - 0.14), 0.06, None, 4, 'SteelGrayDark', (False, False))
            for i in range(3): k.tube((math.cos(math.tau * (i + 0.25) / 3) * r * 0.9, math.sin(math.tau * (i + 0.25) / 3) * r * 0.9, 0.2), (0, 0, 3.2), 0.05, None, 5, 'SteelGrayDark')
            k.tube((0, 0, 3.0), (0, 0, 3.5), 0.26, 0.16, 10, 'HullRed')
        for s in (-1, 1):
            for p, q in (((s * 2.0, 0.3, -2.0), (s * 1.5, y + 0.9, -0.62)), ((s * 2.0, 0.3, 0.9), (s * 1.7, y - 0.8, -0.5)), ((s * 2.0, 0.3, -2.0), (s * 1.7, y - 0.8, -0.5))):
                k.tube(p, q, 0.13, None, 6, 'Hazard')
                b.casco([Vector(w) + Vector((u, 0, v)) for w in (p, q) for u in (-0.12, 0.12) for v in (-0.12, 0.12)])
        k.tijolo(-1.7, y - 0.9, -0.95, 1.7, y - 0.65, -0.72, 'SteelGrayDark')


def garagem(o):
    c = o.corpo('garagem', 25, -23, 0, fora=[(1.2, 'qn_muro'), (None, 'qn_verde')], te=0.4, moderno=True)
    q = c.sala('vagas', -9.5, 3.5, -5, 5, 0.2, 4.2, piso='nav_piso', parede='qn_sala', teto='Concrete', cobre=0.6)
    f = c.sala('oficina', 3.9, 9.5, -5, 5, 0.2, 4.2, piso='nav_piso', parede='qn_sala', teto='Concrete', cobre=0.6)
    for u in (-6.4, 0.2): c.abre('vagas', 'fora', 'n', u, 5.0, 3.5, tipo='vao')
    c.abre('vagas', 'oficina', 'l', 1.6, 2.4, 2.8, **livre)
    c.porta('oficina', 'fora', 'l', -2.2, 1.4, 2.5, **ferro)
    for u in (-6.4, 0.2): c.janela('vagas', 's', u, 2.6, 0.9, 2.4, **reta)
    c.janela('oficina', 'n', 6.8, 2.4, 1.3, 1.3, **reta)
    c.janela('oficina', 's', 6.8, 2.4, 1.0, 2.2, **reta)
    t = c.sala('laje', -9.9, 9.9, -5.4, 5.4, 5.0, ceu=True, sob=True, piso='nav_piso', laje=0.5)
    c.parapeito(t, 0.95, 0.25, cor='ConcreteDark')
    c.escada('fora', 'laje', -17.7, -4.1, 'l', 1.7, material='ferro', guarda='amarelo')
    for u in (-9.6, -3.1, 3.5, 9.6): c.solido(u - 0.3, u + 0.3, 5.3, 6.4, -1.0, 4.7, 'ConcreteDark', fora=True)
    c.solido(-10.4, 10.4, 5.3, 6.9, 4.4, 5.0, 'Concrete', fora=True)
    q.encosta('tanque_diesel', 'o', -3.2)
    q.encosta('tambores_pallet', 's', -3.2)
    q.encosta('extintor', 's', 2.6, 0.9)
    luzes(q, (-6.4, 0), (0.2, 0), alcance=11, forca=2.2)
    q.saque(-3.0, 2.6, 'Garage', 0.7)
    q.posto(-3.1, 0.4, 0, 'guarda', 10)
    f.encosta('bancada_oficina', 's', 6.0)
    f.encosta('compressor', 'l', 1.4)
    f.encosta('gerador', 'l', 3.6)
    f.encosta('estante_aco', 'o', -3.4)
    f.encosta('painel_eletrico', 'o', -1.4)
    f.caixa_saque('ferramentas', 'n', 4.7)
    f.saque(8.4, -4.2, 'Tools', 0.6)
    luzes(f, (6.7, -1.6), (6.7, 2.6))
    t.poe('nav_antiaereo', -6.2, 0, 60)
    t.poe('nav_holofote_teto', 8.4, 3.6, 30, alcance=17, forca=3.0)
    for x, z, y in ((-6.2, 3.6, 0), (4.4, 4.2, 0)): t.poe('sacos_areia', x, z, y)
    t.poe('com_caixa_dagua', 1.6, -3.6)
    o.caixa(t, 'militar', 5.0, -4.2, 0)
    t.saque(-1.6, 1.8, 'Military', 0.6)
    t.posto(2.4, 1.2, 0, 'guarda', 9)
    conduites(q, 3.94)
    conduites(f, 3.94)

    def faz():
        with c.quadro() as b:
            for u, t_ in ((-6.4, '1'), (0.2, '2')):
                listra(b.d, u - 2.5, u + 2.5, 5.0, 5.3, 0.214)
                escrita(b, t_, u, 4.7, 6.912, 0, 0.45, 'Hazard')
            escrita(b, 'GARAGEM', 6.8, 4.7, 6.912, 0, 0.42, 'EyeWhite')
    o.depois.append(faz)
    for u in (-3.1,): o.item(None, 'nav_luz_parede', u, 3.4, 6.4, 0, corpo=c, livre='luminária presa na parede, acima da cabeça')
    return c


def entrada(o):
    c = o.corpo('entrada', 36.4, 6.4, 0, fora=[(1.2, 'qn_muro'), (None, 'qn_verde')], te=0.35, moderno=True)
    q = c.sala('guarita', -2.1, 2.1, -2.1, 2.1, 0.2, 3.0, piso='nav_vinil', parede='qn_sala', teto='PlasterWhite', cobre=0.4)
    c.porta('guarita', 'fora', 'o', -0.8, 1.25, 2.5, **ferro)
    c.janela('guarita', 's', 0, 2.4, 1.3, 1.1, **reta)
    c.janela('guarita', 'l', 0, 2.4, 1.3, 1.1, **reta)
    c.solido(-3.0, 3.0, -3.0, 3.0, 3.6, 3.95, 'Hazard', fora=True)
    q.encosta('mesa_escritorio', 'n', 0.6)
    q.poe('cadeira_escritorio', 0.6, 0.85, 0)
    q.encosta('arquivo_aco', 'n', 1.75)
    q.encosta('relogio_parede', 'n', -1.0, 2.2)
    luzes(q, (0, 0), alcance=7)
    q.saque(1.2, -1.4, 'Office', 0.6)
    q.posto(0.2, -0.6, 90, 'guarda', 7)
    o.item(None, 'nav_luz_parede', 0, 3.0, -2.45, 180, corpo=c, livre='luminária presa na parede, acima da cabeça')
    o.poe('cancela_mer', 40.0, 5.1, 90, livre='o braço levantado passa por cima da pista')
    for z in (-6.4, -8.8): o.poe('barreira_concreto', 40.6, z, 90)


def cerca(o, a, c):
    n = max(1, round(math.dist(a, c) / 2.94))
    yaw = math.degrees(math.atan2(-(c[1] - a[1]), c[0] - a[0]))
    for i in range(n):
        f = (i + 0.5) / n
        o.poe('cerca_tela', a[0] + (c[0] - a[0]) * f, a[1] + (c[1] - a[1]) * f, yaw, livre='painel de cerca encaixado no vizinho')


def dentro(o, c):
    s = c.salas
    q = s['casamata_o']
    luzes(q, (-29.5, 16), cor='PlasterCream', alcance=8)
    q.poe('caixas_militares', -32.2, 13.0, 0)
    q.encosta('nav_beliche', 'l', 13.7)
    q.encosta('caixas_militares', 'n', -29.5, semente=1)
    q.saque(-31.8, 18.4, 'Military', 0.6)
    q.posto(-30.0, 16.8, -90, 'guarda', 9)
    q = s['casamata_l']
    luzes(q, (15.6, 22.4), cor='PlasterCream', alcance=8)
    q.poe('caixas_militares', 13.0, 25.2, 0)
    q.poe('mesa_escritorio', 15.4, 20.6, 180)
    q.poe('cadeira_escritorio', 15.4, 21.5, 180)
    q.encosta('arara_fuzis', 'n', 15.6)
    q.encosta('nav_quadro_turno', 'o', 20.0, 1.0)
    q.caixa_saque('militar', 's', 18.2)
    q.saque(17.8, 24.4, 'Military', 0.6)
    q.posto(15.8, 23.4, 0, 'guarda', 9)
    q = s['abrigo']
    for z in (-14.8, -12.4): q.encosta('nav_beliche', 'o', z, semente=0)
    q.encosta('nav_beliche', 's', -4.2, semente=1)
    for z in (-10.4, -9.5): q.encosta('armario_vestiario', 'o', z, semente=int(-z))
    m = q.poe('mesa_refeitorio', -3.4, -5.0, 90)
    q.encosta('geladeira', 'n', -6.8)
    q.encosta('fogao_industrial', 'n', -5.4)
    q.encosta('pia_inox', 'n', -3.4)
    q.encosta('nav_quadro_turno', 'l', -10.8, 1.0)
    q.encosta('estante_aco', 'l', -4.6)
    luzes(q, (-3.6, -13.0), (-3.6, -8.4), (-3.6, -3.6), cor='PlasterCream')
    q.caixa_saque('roupas', 's', -1.4)
    q.saque(-1.6, -12.4, 'Bedroom', 0.6)
    q.saque(-1.2, -2, 'Kitchen', 0.6)
    q.posto(-3.0, -9.4, -90, 'guarda', 9)
    q = s['arsenal']
    q.encosta('nav_cofre_armas', 'l', -13.0)
    q.encosta('armario_armas', 'n', 2.2)
    q.encosta('nav_obuses', 'n', 4.8)
    q.encosta('caixas_militares', 's', 6.4)
    q.caixa_saque('arsenal', 's', 3.8)
    q.saque(6.2, -14.4, 'Armory', 0.6)
    q.saque(2.0, -15.2, 'Military', 0.6)
    luzes(q, (4.2, -13.2), alcance=9)
    q.posto(3.8, -13.4, -90, 'guarda', 7)
    for n in ('escada0', 'escada1'): luzes(s[n], (2.2, -7.0), alcance=9)
    s['escada0'].encosta('extintor', 'o', -5.4, 0.9)
    s['escada1'].encosta('civ_cartaz', 'o', -5.4, 1.2)
    q = s['banho']
    q.encosta('chuveiro_box', 'l', -1.7)
    q.encosta('vaso_sanitario', 's', 5.4)
    q.encosta('vaso_sanitario', 's', 4.2, semente=1)
    q.encosta('pia_banheiro', 'n', 4.8, 0.43)
    q.encosta('pia_banheiro', 'n', 3.6, 0.43)
    luzes(q, (3.0, -1.7), alcance=7)
    q.saque(2.0, -2.5, 'Bathroom', 0.6)
    q = s['antessala']
    q.encosta('armario_vestiario', 's', 4.5)
    q.encosta('armario_vestiario', 's', 5.4, semente=1)
    q.encosta('quadro_avisos', 'n', 6.5, 1.0)
    luzes(q, (4.2, -1.7), alcance=7)
    q = s['radar']
    for z, y in ((-12.6, 90), (-9.6, 90)): q.poe('nav_radar_mesa', -4.4, z, y)
    for z in (-12.6, -9.6): q.poe('cadeira_escritorio', -3.1, z, -90)
    q.poe('nav_sonar', -4.6, -6.4, 90, semente=1)
    q.encosta('rack_servidor', 'l', -15.5)
    q.encosta('rack_servidor', 'l', -14.8, semente=1)
    q.encosta('rack_servidor', 'l', -11.0)
    q.encosta('civ_mapa_ilha', 'l', -4.6, 0.9)
    q.encosta('registrador', 'l', -9.9)
    luzes(q, (-2.6, -12.8), (-2.6, -7.8), (-2.6, -2.8), cor='LabWhite')
    q.saque(-6.6, -2.0, 'Office', 0.6)
    q.saque(-1.0, -11.8, 'Office', 0.6)
    q.posto(-1.8, -4.4, 0, 'guarda', 8)
    q = s['oficial']
    mesa_oficio(o, q, 5.0, -13.4, -90)
    q.encosta('cofre_grande', 'n', 6.6)
    q.encosta('civ_estante', 'n', 4.9)
    q.encosta('civ_mapa_ilha', 'n', 2.6, 1.0)
    q.poe('bandeira_sala', 7.1, -15.5, -45)
    luzes(q, (4.2, -13.4), cor='PlasterCream')
    q.caixa_saque('militar', 's', 1.6)
    q.saque(2.6, -11.8, 'Living', 0.6)
    q = s['plato']
    q.poe('caixas_militares', -4.8, -12.6, 40)
    q.poe('gerador', -5.2, -5.4, 120)
    o.caixa(q, 'militar', -2.0, -13.6, 10)
    q.saque(2.6, -13.2, 'Armory', 0.6)
    acende_escadas(s, 's', 5.7, 3.95, 'escada0')
    for n, l, u in (('trin_1', 'n', -22.6), ('trin_1', 's', -15.0), ('trin_2', 'o', 21.0), ('trin_3', 's', -3.0), ('trin_3', 'n', 8.0), ('trin_4', 'o', 6.0), ('trin_4', 'l', 0.8)): s[n].encosta('nav_luz_vermelha', l, u, 0.72, cor='NadirRed', alcance=5.5, forca=1.8)
    refletores(o, c, (-5.0, 5.2, 0.1, 0), (5.0, 5.2, 0.1, 0), (8.1, 5.6, -12.4, 90), (-8.1, 5.2, -9.7, -90), (-1.6, 5.2, -16.5, 180), alcance=15)
    refletores(o, c, (-29.5, 1.9, 20.0, 0), (15.6, 1.9, 26.4, 0), alcance=10, forca=2.4)
    for n in ('abrigo', 'arsenal'): conduites(s[n], 3.3)
    for n in ('radar', 'oficial'): conduites(s[n], 2.96)


def terreiro(o):
    o.poe('mastro_radio', -33.0, -10.0, 0)
    o.poe('mastro_bandeira', 16.4, 2.0, 0)
    for x, z, y in ((13.6, 6.2, 200), (-18.0, -3.0, 40), (28.0, -8.4, -30)): o.poe('torre_luz', x, z, y, alcance=22, forca=5.0)
    o.ponto(None, 'veiculo', 'jipe', 18.6, 0.24, -22.6, 0)
    o.ponto(None, 'veiculo', 'caminhao', 31.4, 0.06, -10.6, 0)
    o.ponto(None, 'veiculo', 'blindado_vaga', 22.6, 0.05, 5.6, 90)
    o.poe('tenda_campanha', 22.6, -4.6, -90)
    o.poe('jipe_mer', 14.6, -6.6, 24)
    o.poe('caixas_militares', 19.4, -8.0, 80)
    o.poe('conteiner_fechado', -22.0, -9.6, 168, semente=0)
    o.poe('tambores_pallet', -17.4, -13.4, 14)
    o.poe('tanque_diesel', -17.0, -17.2, 90)
    for x, z, y in ((-23.6, 21.0, 0), (-16.4, 19.0, 0), (-14.0, 26.0, 0), (-5.6, 25.4, 0), (-1.4, 25.4, 0), (7.6, 25.4, 0), (-6.6, 12.6, 90), (-6.6, 9.4, 90), (-15.2, 12.6, 0), (-22.6, 12.8, 0)): o.poe('sacos_areia', x, z, y, y=0.06)
    for x, z, y in ((-13.0, 19.8, 90), (-23.4, 18.2, 4), (-20.6, 18.2, -3), (-17.8, 18.3, 2), (0.6, 20.2, 0), (4.0, 20.2, 3), (7.4, 20.2, -2), (8.4, 24.6, 0), (-13.0, 6.0, 88), (-13.1, 3.0, 92)): o.poe('sacos_areia', x, z, y, y=0.06, semente=int(x))
    for x, z, y in ((34.6, -2.6, 90), (34.6, 10.8, 90)): o.poe('sacos_areia', x, z, y)
    for x, z, y in ((-6.0, 34.4, 8), (9.4, 34.2, -6), (15.0, 33.9, 12), (-36.6, 28.0, -40), (-41.4, 10.0, 88)): o.poe('barricada', x, z, y)
    o.ponto(None, 'saque', 'Military', 20.8, 0, -7.4, 0, 0.7, 0)
    o.ponto(None, 'saque', 'Garage', -19.6, 0, -15.2, 0, 0.7, 0)
    o.ponto(None, 'saque', 'Tools', -28.4, 0, -28.0, 0, 0.7, 0)
    for x, z, y, r in ((27.6, 6.4, 90, 16), (15.0, 8.0, 0, 16), (-14.0, -9.0, -90, 14), (-26.6, -14.0, 200, 14), (6.0, -22.0, 180, 14)): o.posto(x, z, y, 'guarda', r)


def pinta_radar(c):
    b = bloco('radar_tinta')
    escrita(b, 'QUARTEL DO NORTE', 0, 5.55, 0.112, 0, 0.62, 'EyeWhite')
    for z in (-15.4, -11.6, -7.8, -4.0, -0.6):
        with b.frame(-8.1, 0, z, -90): b.k.tijolo(-0.3, -0.3, 0, 0.3, 6.1, 0.42, 'ConcreteDark', sem='bc'), b.solido(-0.3, -0.3, 0, 0.3, 6.1, 0.42)
    for x in (-7.4, -3.7, 0.6, 7.4):
        with b.frame(x, 0, -16.5, 180): b.k.tijolo(-0.3, -0.3, 0, 0.3, 6.1, 0.42, 'ConcreteDark', sem='bc'), b.solido(-0.3, -0.3, 0, 0.3, 6.1, 0.42)
    k = bloco(c.salas['trin_1'].bloco)
    rng = random.Random(3)
    for x0, x1, z0, z1 in ((-25.4, -11.7, 15.08, 17.32), (-9.1, 11.5, 21.28, 23.52)):
        n = round((x1 - x0) / 1.25)
        for i in range(n):
            a = x0 + (x1 - x0) * i / n
            k.d.tijolo(a + 0.04, fossoY, z0 + 0.25, a + 0.94, fossoY + 0.05, z1 - 0.25, rng.choice(('PlankDark', 'WoodDark', 'DeadWood')), sem='b')


def torto(x0, x1, z0, z1, semente):
    rng, pts = random.Random(semente), []
    for (a, b), (c, d), (nx, nz) in (((x0, z0), (x1, z0), (0, -1)), ((x1, z0), (x1, z1), (1, 0)), ((x1, z1), (x0, z1), (0, 1)), ((x0, z1), (x0, z0), (-1, 0))):
        n = max(2, round(math.dist((a, b), (c, d)) / 3.4))
        for i in range(n):
            f, sai = (i + 0.5) / n, rng.uniform(0.7, 2.7)
            pts.append((a + (c - a) * f + nx * sai, b + (d - b) * f + nz * sai))
    return pts


def caminhos(o):
    chao = Chao(o, raio=3.0)
    chao.rua([(43, 1), (33.4, 1)], 7, faixa='centro')
    for z in (-2.2, 4.2): chao.risca([(42.9, z), (35.0, z)], 0.14)
    chao.portao(43, 1, 90, 7)
    chao.praca([(12.2, -1.8), (13.6, -17.0), (34.6, -17.0), (34.6, 8.4), (12.2, 8.4)], 'concreto', alto=0.06, nome='patio', tons=('Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'ConcreteDark'))
    chao.praca(torto(-38.0, -21.6, 9.0, 25.4, 3), 'terra', raio=2.0, nome='terra remexida')
    chao.praca(torto(-21.6, -5.6, 2.6, 22.0, 6), 'terra', raio=2.0, nome='terra remexida')
    chao.praca((-18.0, -12.6, -1.6, 4.4), 'terra', raio=1.5, nome='terra remexida')
    chao.praca(torto(-14.6, 24.0, 16.6, 30.0, 8), 'terra', raio=2.0, nome='terra remexida')
    chao.trilha([(27.9, 16.0), (31.6, 12.6), (31.6, 7.8)], 1.8, solta=(0,))
    chao.trilha([(-23.4, -25.1), (-16.8, -22.0), (-12.6, -17.6)], 1.8, solta=(0,))
    chao.trilha([(-14.0, -29.6), (-12.0, -22.4), (-9.4, -19.6)], 1.6, solta=(0,))
    chao.trilha([(3.4, -32.4), (3.4, -19.6)], 1.6, solta=(0,))
    chao.trilha([(6.2, -27.1), (3.4, -25.6)], 1.8, solta=(0,))
    return chao


def quartel():
    o = Obra('quartel_norte', 'ILHA/', 'Quartel do Norte')
    c = linha(o)
    for x, z, hx, hz in ((-29.5, 16.0, 4.6, 4.6), (-17.4, 16.2, 9.4, 2.4), (-10.4, 10.0, 2.4, 14.4), (1.2, 22.4, 12.0, 2.4), (15.6, 22.4, 4.6, 4.6), (-0.6, -8.2, 9.2, 8.6), (-19.0, 13.4, 1.8, 2.6), (3.0, 25.0, 1.8, 2.4)): o.cova(x, z, hx, hz, -1.9, 1.3)
    dentro(o, c)
    garagem(o)
    entrada(o)
    guarita(o, 'torre_1', -34.0, -26.0, 0, alto=5.2, numero='4')
    guarita(o, 'torre_2', 27.0, 27.0, 90, alto=5.2, numero='5')
    caminhos(o)
    terreiro(o)
    for a, e in (((-30, -34), (-12, -44)), ((-12, -44), (12, -44.4)), ((12, -44.4), (36.4, -32)), ((36.4, -32), (43, -10)), ((43, -10), (43, -3.2)), ((43, 5.4), (42.6, 11)), ((42.6, 11), (34, 30)), ((34, 30), (20, 35.4)), ((20, 35.4), (6.4, 35.8)), ((1.4, 36.0), (-12, 36.4)), ((-12, 36.4), (-38, 31.6)), ((-38, 31.6), (-45, 14)), ((-45, 14), (-44, 0)), ((-44, 0), (-41, -20)), ((-41, -20), (-30, -34))): cerca(o, a, e)

    def faz():
        orelha(bloco('orelha_1'), -14.0, -32.0, 205)
        orelha(bloco('orelha_2'), 3.4, -34.4, 170)
        for x, z in ((-14.0, -28.4), (3.4, -31.0)):
            q = bloco('orelha_luz')
            q.k.tijolo(x - 0.3, 0, z - 0.3, x + 0.3, 0.35, z + 0.3, 'SteelGrayDark', sem='b')
            q.g.tijolo(x - 0.24, 0.35, z - 0.24, x + 0.24, 0.38, z + 0.24, 'Flash')
            luz(q, x, 1.2, z, 'PlasterCream', 13, 3.4)
        b = bloco('patio_norte')
        listra(b.d, 33.8, 34.4, -2.2, 4.2, 0.074)
    o.depois += [lambda: geodesica(o), faz, lambda: pinta_radar(c)]
    alivia(o)
    sitio(o, 'nivelado', 43, 18)
    ronda(o, *[(x, 0.06, z) for x, z in ((36, 0), (28, 0), (20, 0), (13, 10), (4, 12), (-4, 4), (14, -12), (14, -20), (4, -23.5))])
    for x, z, w, d, cor in ((0, -8, 17, 17, 'EyeWhite'), (25, -23, 21, 12, 'OliveDark'), (-29.5, 16, 9, 9, 'ConcreteDark'), (15.6, 22.4, 9, 9, 'ConcreteDark')): o.ponto(None, 'marca', cor, x, 0, z, 0, w, 1 if cor == 'EyeWhite' else 0, d)
    o.vistas += [('chegada', (52, 1.9, 2), (0, 6, -8), 18), ('norte', (6, 1.8, 44), (0, 6, -8), 18), ('sul', (-22, 1.8, -52), (-6, 6, -20), 18), ('cupula', (4.6, 8.4, -4.2), (-1.4, 10.6, -10.4), 13), ('cupula_vista', (-1.0, 8.4, -4.0), (3.6, 7.8, 24), 14), ('trincheira', (-22.6, 0.5, 16.2), (-9, -0.2, 16.4), 14), ('trincheira_2', (-9.0, 0.5, 22.4), (10, 0.0, 22.3), 14), ('patio', (30, 1.8, -10.6), (4, 4.6, -8), 16), ('garagem', (18, 1.8, -8.4), (25, 2.4, -22), 16), ('alto_60', (46, 30, 42), (0, 2, -6), 18), ('alto_150', (100, 48, 100), (0, 4, -6), 30)]
    o.saque_nas_salas({'linha/casamata_o': ('Military', 3), 'linha/casamata_l': ('Military', 3), 'linha/abrigo': ('Bedroom', 5), 'linha/arsenal': ('Military', 8), 'linha/radar': ('Office', 4), 'garagem/vagas': ('Garage', 4), 'garagem/oficina': ('Tools', 3)})
    o.termina()


if __name__ == '__main__' and 'quartel_norte' in args(): quartel()
