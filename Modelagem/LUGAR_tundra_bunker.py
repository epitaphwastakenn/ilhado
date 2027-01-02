from LUGAR_ilha_naval_kit import *
from OFICINA_chao import Chao, pisosDeChao
from OFICINA_gruta import Morro, cova_das_salas, confere_cova, paredao, penedo
from OFICINA_acervo_tundra_bunker import neveSobre, montao, geloPendente
from OFICINA_acervo_tundra_neve import neve_telhados, neve_muros, neve_peitoris, limpos
import OFICINA_acervo_tundra_bunker, OFICINA_acervo_ilha_campo

baixo, terreo, frente, fundoSilo, bocaSilo = -5.2, 0.2, 2.0, -11.2, 12.4
siloZ, raioSilo, casca, vazioSilo = -29.14, 7.6, 0.7, 4.6
pedraFria = ('RockDark', 'RockMid', 'SlateDark')
estilos['tb_muro'] = dict(estilos['concreto'], base='ConcreteDark', tons=('ConcreteDark',), raros=('ConcreteDark',), juntas=(2.4, 1.7, 0.035, 0.01, 'SteelGrayDark'))
estilos['tb_verde'] = dict(estilos['concreto'], base='OliveLight', tons=('OliveLight',), raros=('OliveLight',), juntas=(2.4, 1.7, 0.035, 0.01, 'OliveDark'))
estilos['tb_silo'] = dict(estilos['concreto'], base='Concrete', tons=('Concrete',), raros=('Concrete',), juntas=(3.0, 2.2, 0.04, 0.01, 'ConcreteDark'))
estilos['tb_telha'] = dict(estilos['ardosia'], base='OliveDark', tons=('OliveDark', 'OliveDark', 'OliveLight'), raros=('OliveDark',), topo='SteelGrayDark', fiada=1.4, pedra=(0.8, 1.6), tinta=0.3, relevo=0.2)
estilos['tb_madeira'] = dict(estilos['tabua'], base='PlankDark', tons=('PlankDark', 'WoodDark'), raros=('DeadWood',), moldura='WoodDark', topo='WoodDark', vao='WoodDark')
parede('tb_sala', 'PlasterCream', 'OliveLight', 1.2)
parede('tb_tunel', 'Concrete', 'OliveDark', 1.1)
parede('tb_clara', 'PlasterWhite', 'LabTeal', 1.2)
parede('tb_comando', 'PlasterWhite', 'SteelGrayDark', 1.3)
pisos['tb_neve'] = dict(lado=(3.0, 3.0), tons=('Snow',), chance=0.0)
cor_piso['tb_neve'], borda_piso['tb_neve'] = 'Snow', 'SnowShadow'
pisosDeChao['tb_pisada'] = dict(pisosDeChao['terra'], tons=('SnowMid',))


class MorroBoreal(Morro):
    def altura(self, x, z):
        h = super().altura(x, z)
        k = (1 - suave_((math.hypot(x, z - siloZ) - 12.2) / 4.0)) * suave_((z + 36) / 7.0)
        if x < -15: h = max(h, 3.8 * suave_((x + 25.3) / 1.0) * (1 - suave_((abs(z + 8.1) - 2.3) / 2.6)))
        return h + (bocaSilo - 0.12 - h) * k


def luzes(s, *pts, yaw=0, cor='LabWhite', alcance=9.0, forca=1.7, nome='tb_calha'):
    for x, z in pts: s.teto(nome, x, z, yaw, cor=cor, alcance=alcance, forca=forca)


def refletores(o, c, *lugares, alcance=14, forca=3.2):
    for x, y, z, yaw in lugares: o.item(None, 'tb_luz_parede', x, y, z, yaw, corpo=c, livre='luminária presa na parede, acima da cabeça', cor='PlasterCream', alcance=alcance, forca=forca)


def suave_(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def polar(a, r): return math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r


def bunker(o):
    c = o.corpo('bunker', 0, 0, 0, fora=[(1.4, 'tb_muro'), (None, 'tb_verde')], te=0.6, moderno=True)
    cima = dict(piso='nav_piso', parede='tb_tunel', teto='Concrete', cobre=0.8)
    sala = dict(parede='tb_sala', teto='PlasterWhite', cobre=0.6)
    c.sala('eclusa', -4.0, 4.0, -4.2, 3.0, terreo, 4.6, **cima)
    c.sala('casamata_o', -12.4, -4.6, -4.2, 3.0, terreo, 3.0, **cima)
    c.sala('casamata_l', 4.6, 12.4, -4.2, 3.0, terreo, 3.0, **cima)
    c.sala('corredor', -3.0, 3.0, -20.4, -4.8, terreo, 4.2, **cima)
    c.sala('cantina', -14.0, -3.4, -12.2, -4.8, terreo, 3.6, piso='nav_vinil_verde', **sala)
    c.sala('dormitorio', -14.0, -3.4, -20.4, -12.6, terreo, 3.6, piso='nav_vinil', **sala)
    c.sala('enfermaria', -21.0, -14.4, -20.4, -12.6, terreo, 3.4, piso='nav_vinil', parede='tb_clara', teto='PlasterWhite', cobre=0.6, fundo=6.5)
    c.sala('comando', 3.4, 17.4, -20.4, -5.6, baixo, 10.0, piso='nav_vinil', parede='tb_comando', teto='SteelGrayDark', cobre=0.6)
    c.solido(3.4, 7.0, -20.4, -5.6, terreo - 0.4, terreo, 'ConcreteDark')
    c.sala('galeria', 3.4, 7.0, -20.4, -5.6, terreo, 4.6, ceu=True, interno=True, laje=0.4, piso='nav_aco', parede='tb_comando')
    c.sala('corredor_b', -3.0, 3.0, -20.4, -4.8, baixo, 4.2, **dict(cima, cobre=0.4))
    c.sala('gerador', -14.0, -3.4, -12.4, -4.8, baixo, 4.0, piso='nav_piso', parede='nav_paiol', teto='Concrete')
    c.sala('paiol', -14.0, -3.4, -20.4, -12.8, baixo, 4.0, piso='nav_aco', parede='nav_cofre', teto='Concrete')
    c.sala('duto', -24.8, -14.4, -9.6, -6.6, baixo, 8.2, piso='nav_piso', parede='tb_tunel', teto='Concrete', cobre=0.5)
    c.sala('cabeca', -28.4, -24.8, -9.6, -6.6, terreo, 2.8, piso='nav_piso', parede='tb_tunel', teto='Concrete', cobre=0.5, fundo=3.0)
    vao = dict(tipo='vao')
    c.abre('eclusa', 'fora', 'n', 0, 4.6, 3.9, **vao)
    c.abre('eclusa', 'corredor', 's', 0, 3.6, 3.3, **vao)
    c.porta('eclusa', 'casamata_o', 'o', -1.4, 1.4, 2.5, **forte)
    c.porta('eclusa', 'casamata_l', 'l', -1.4, 1.4, 2.5, **forte)
    c.abre('corredor', 'cantina', 'o', -8.6, 2.2, 2.7, **vao)
    c.porta('corredor', 'dormitorio', 'o', -16.4, 1.4, 2.5, **ferro)
    c.abre('cantina', 'dormitorio', 's', -11.6, 1.8, 2.6, **vao)
    c.abre('dormitorio', 'enfermaria', 'o', -16.4, 1.8, 2.6, **vao)
    c.abre('corredor', 'galeria', 'l', -8.4, 2.4, 2.8, **vao)
    c.abre('corredor', 'galeria', 'l', -15.4, 2.4, 2.8, **vao)
    c.abre('corredor_b', 'comando', 'l', -10.4, 3.0, 2.9, **vao)
    c.abre('corredor_b', 'gerador', 'o', -8.6, 2.2, 2.8, **vao)
    c.porta('corredor_b', 'paiol', 'o', -16.6, 1.9, 2.6, **forte)
    c.abre('gerador', 'paiol', 's', -11.8, 1.8, 2.6, **vao)
    c.abre('gerador', 'duto', 'o', -8.1, 1.8, 2.7, **vao)
    c.porta('cabeca', 'fora', 'o', -8.1, 1.4, 2.45, **forte)
    c.abre('corredor', 'fora', 's', 0, 2.6, 3.0, **vao)
    c.abre('corredor_b', 'fora', 's', 0, 2.6, 3.0, **vao)
    c.escada('comando', 'galeria', 15.35, -19.5, 'o', 1.8, material='concreto', guarda='amarelo')
    c.escada('duto', 'cabeca', -16.45, -8.1, 'o', 3.0, material='concreto', guarda=None)
    for x0, x1 in ((-12.0, -5.0), (5.0, 12.0)):
        for i in range(2): c.janela('casamata_o' if x0 < 0 else 'casamata_l', 'n', x0 + 1.9 + i * 3.2, 2.4, 0.55, 1.4, tipo='vazia')
        c.solido(x0 - 1.2, x1 + 1.0, 2.0, 4.6, 3.35, 4.2, 'ConcreteDark', fora=True)
        for u in (x0 - 0.9, (x0 + x1) / 2 - 0.3, x1 - 0.1): c.solido(u, u + 0.6, 2.4, 4.3, -1.2, 3.35, 'ConcreteDark', fora=True)
    for s in (-1, 1): c.solido(*sorted((s * 2.75, s * 4.5)), 2.0, 5.2, -1.2, 5.6, 'ConcreteDark', fora=True)
    c.solido(-4.9, 4.9, 2.0, 5.5, 5.0, 6.9, 'Concrete', fora=True)
    for z in (-18.0, -12.9, -7.8): c.solido(6.5, 7.0, z - 0.25, z + 0.25, baixo, terreo - 0.4, 'ConcreteDark')
    c.solido(-2.75, 2.75, 3.6, 5.3, -1.0, 0.1, 'Concrete', fora=True)
    c.guardas.append(('amarelo', [[(6.9, terreo, -5.62), (6.9, terreo, -18.45)]]))
    return c


def silo(o):
    t = o.torre('silo', 0, siloZ, 0, 0, fora='tb_silo', te=casca, n=16, moderno=True)
    aneis = (('fundo', fundoSilo), ('anel_b', baixo), ('anel', terreo), ('anel_a', 6.3), ('boca', bocaSilo))
    for (nome, y), (_, acima) in zip(aneis, aneis[1:] + (('', bocaSilo + 4),)):
        r0 = 0.0 if nome == 'fundo' else vazioSilo
        t.disco(nome, raioSilo, y, acima - 0.35 - y, r0=r0, ceu=True, interno=True, piso='nav_piso', parede='tb_silo', laje=0.35, fundo=0.35 if r0 else 1.2)
        if r0: t.solido(0, 360, r0, raioSilo, y - 0.35, y, 'ConcreteDark')
    t.solido(0, 360, raioSilo, raioSilo + casca, fundoSilo - 1.2, bocaSilo)
    for de, para, a in (('fundo', 'anel_b', 60), ('anel_b', 'anel', 190), ('anel', 'anel_a', 60), ('anel_a', 'boca', 195)): t.curva(de, para, a, 1, 1.7, 'concreto', 'amarelo')
    for nome in ('anel_b', 'anel'): t.abre(nome, 'fora', 0, w=2.6, h=3.0, tipo='vao')
    for nome, y in aneis[1:]:
        t.guardas.append(('amarelo', [[(q[0], y, q[1]) for q in (t.pos(360 * i / 16 % 360, vazioSilo + 0.1) for i in range(17))]]))
    return t


def plataforma(o, morro):
    def faz():
        b, n, R = bloco('boca_silo'), 16, 11.5
        P = lambda i, r, y: Vector((math.sin(math.tau * (i + 0.5) / n) * r, y, siloZ + math.cos(math.tau * (i + 0.5) / n) * r))
        dentro = raioSilo + casca * 0.5
        for i in range(n):
            pe = min(morro.altura(P(k, R, 0).x, P(k, R, 0).z) for k in (i, i + 1)) - 1.0
            vira(b.k, [P(i, dentro, bocaSilo + 0.004), P(i + 1, dentro, bocaSilo + 0.004), P(i + 1, R, bocaSilo + 0.004), P(i, R, bocaSilo + 0.004)], 'Concrete', (0, 1, 0))
            fora = P(i + 0.5, 1, 0) - Vector((0, 0, siloZ))
            vira(b.k, [P(i, R, pe), P(i + 1, R, pe), P(i + 1, R, bocaSilo + 0.004), P(i, R, bocaSilo + 0.004)], 'ConcreteDark', fora)
            b.casco([P(k, r, y) for k in (i, i + 1) for r in (raioSilo + 0.1, R) for y in (pe, bocaSilo)])
            for k in range(2):
                a0, a1 = i + k / 2 + 0.12, i + k / 2 + 0.38
                corda = lambda a, r: P(int(a), r, bocaSilo + 0.026).lerp(P(int(a) + 1, r, bocaSilo + 0.026), a - int(a))
                vira(b.d, [corda(a0, raioSilo + 0.55), corda(a1, raioSilo + 0.55), corda(a1, raioSilo + 0.95), corda(a0, raioSilo + 0.95)], 'Hazard', (0, 1, 0))
        guardas(b, [[P(i, R - 0.25, bocaSilo) for i in np.arange(4.0, 11.01, 1.0)]], 'amarelo')
    o.depois.append(faz)


def tampa(o):
    def faz():
        b = bloco('tampa_silo')
        r, e, n, giro = 6.6, 0.8, 32, 58.0
        with b.frame(0, bocaSilo, siloZ - 9.6):
            for x in (-2.6, 2.6):
                b.k.tijolo(x - 0.45, 0, -1.0, x + 0.45, 1.5, 0.75, 'ConcreteDark', sem='b')
                b.solido(x - 0.45, 0, -1.0, x + 0.45, 1.5, 0.75)
                b.k.tube((x - 0.62, 1.1, 0), (x + 0.62, 1.1, 0), 0.3, None, 14, 'SteelGrayDark')
            b.k.tijolo(-2.15, 0, -0.9, 2.15, 1.0, 1.9, 'ConcreteDark', sem='b')
            b.solido(-2.15, 0, -0.9, 2.15, 1.0, 1.9)
            with b.frame(0, 1.1, 0, 0, -giro):
                anel = lambda q, y: [Vector((math.sin(math.tau * i / n) * q, y, 0.5 + r + math.cos(math.tau * i / n) * q)) for i in range(n)]
                perfil = ((r - 0.25, -0.2), (r, 0.0), (r, e - 0.15), (r - 0.18, e))
                niveis = [anel(*q) for q in perfil]
                for a, c in zip(niveis, niveis[1:]):
                    for i in range(n):
                        j = (i + 1) % n
                        vira(b.k, [a[i], a[j], c[j], c[i]], 'OliveDark', (a[i] + a[j]) / 2 - Vector((0, a[i].y, 0.5 + r)))
                centro = Vector((0, 0, 0.5 + r))
                for borda, y, cor, s in ((r - 0.18, e, 'OliveLight', 1), (r - 0.25, -0.2, 'SteelGrayDark', -1)):
                    a = anel(borda, y)
                    m = anel(borda * 0.5, y)
                    for i in range(n):
                        j = (i + 1) % n
                        vira(b.k, [m[i], m[j], a[j], a[i]], cor, (0, s, 0))
                        vira(b.k, [centro + Vector((0, y, 0)), m[i], m[j]], cor, (0, s, 0))
                for i in range(8):
                    a = math.tau * (i + 0.5) / 8
                    d, l = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
                    p, q = centro + d * 1.2, centro + d * (r - 0.6)
                    f = lambda w, y: [p + l * w + Vector((0, y, 0)), q + l * w + Vector((0, y, 0))]
                    esq, dir_, esq2, dir2 = f(-0.14, -0.18), f(0.14, -0.18), f(-0.1, -0.52), f(0.1, -0.52)
                    vira(b.k, [esq2[0], esq2[1], dir2[1], dir2[0]], 'OliveLight', (0, -1, 0))
                    vira(b.k, [esq[0], esq[1], esq2[1], esq2[0]], 'OliveLight', -l)
                    vira(b.k, [dir_[0], dir_[1], dir2[1], dir2[0]], 'OliveLight', l)
                    vira(b.k, [esq[1], dir_[1], dir2[1], esq2[1]], 'OliveLight', d)
                    vira(b.k, [esq[0], dir_[0], dir2[0], esq2[0]], 'OliveLight', -d)
                b.k.tube(centro + Vector((0, -0.6, 0)), centro + Vector((0, -0.15, 0)), 1.25, 1.45, 20, 'Hazard')
                for x in (-2.6, 2.6):
                    b.k.tijolo(x - 0.28, -0.32, -0.35, x + 0.28, 0.34, 2.6, 'Hazard')
                for i in range(8): b.casco([centro + Vector((math.sin(math.tau * (i + k) / 8) * r * q, y, math.cos(math.tau * (i + k) / 8) * r * q)) for k in (0, 1) for q in (0.02, 1) for y in (-0.2, e)])
            cb, sb = math.cos(math.radians(giro)), math.sin(math.radians(giro))
            for x in (-4.0, 4.0):
                pe, alvo = Vector((x, 0.55, 2.2)), Vector((x * 0.95, 1.1 + 5.2 * sb - 0.1 * cb, 5.2 * cb + 0.1 * sb))
                meio = pe.lerp(alvo, 0.55)
                b.k.tijolo(x - 0.4, 0, 1.75, x + 0.4, 0.6, 2.65, 'SteelGrayDark', sem='b')
                b.solido(x - 0.4, 0, 1.75, x + 0.4, 0.6, 2.65)
                b.k.tube(pe, meio, 0.26, None, 14, 'Hazard')
                b.k.tube(meio, alvo, 0.15, None, 12, 'MetalLight')
                b.k.tube((x - 0.45, 0.55, 2.2), (x + 0.45, 0.55, 2.2), 0.2, None, 12, 'SteelGrayDark')
                b.casco([w + Vector((u, 0, v)) for w in (pe, alvo) for u in (-0.25, 0.25) for v in (-0.2, 0.2)])
    o.depois.append(faz)


def dentroSilo(o, t):
    s = t.salas
    s['fundo'].poe('tb_berco_foguete', 0, 0, 45)
    s['fundo'].poe('tb_caixa_livre', *polar(20, 5.2), 20)
    o.caixa(s['fundo'], 'arsenal', *polar(345, 6.4), 165)
    o.caixa(s['fundo'], 'militar', *polar(255, 6.4), 75)
    for a, tag in ((170, 'Armory'), (232, 'Military'), (320, 'Armory')): s['fundo'].saque(*polar(a, 5.6), tag)
    s['fundo'].posto(*polar(0, 5.4), 180, 'guarda', 14)
    s['fundo'].posto(*polar(270, 4.9), 90, 'guarda', 14)
    s['anel_b'].posto(*polar(320, 6.1), 140, 'guarda', 8)
    s['anel_a'].posto(*polar(20, 6.1), 200, 'guarda', 8)
    s['anel_a'].poe('caixas_militares', *polar(0, 6.9), 180)
    s['anel_a'].saque(*polar(340, 6.0), 'Military')
    for nome, angs in (('fundo', (22.5, 157.5, 247.5, 337.5)), ('anel_b', (45, 157.5, 292.5)), ('anel', (45, 157.5, 315)), ('anel_a', (22.5, 157.5, 315))):
        for a in angs: s[nome].encosta('tb_luz_parede', a, None, 2.7, livre='luminária presa na parede, acima da cabeça', cor='TorchGlow' if a in (45, 157.5, 22.5, 292.5) else 'PlasterCream', alcance=17, forca=3.6)

    def faz():
        b = bloco('silo_neve')
        with b.frame(0, 0, siloZ):
            montao(b, 0.3, -0.2, 1.5, 1.35, 0.5, fundoSilo + 0.52, 4)
            for a, r, rx, rz, h, q in ((95, 3.6, 1.7, 0.9, 0.15, 5), (172, 3.8, 1.9, 1.0, 0.14, 6), (268, 3.7, 1.8, 0.9, 0.15, 7)): montao(b, *polar(a, r), rx, rz, h, fundoSilo, q, a)
            for a, y, txt in ((180, terreo, '0'), (180, baixo, '-1'), (180, 6.3, '+1'), (180, fundoSilo, '-2')):
                q = 7.6 * math.cos(math.pi / 16) - 0.025
                escrita(b, txt, *(lambda p: (p[0], y + 2.1, p[1]))(polar(a, q)), a + 180, 1.35, 'HullRed')
            for a, rr, cor in ((29, 0.13, 'HullRed'), (33, 0.09, 'SteelGrayLight'), (36.5, 0.09, 'SteelGrayLight'), (166, 0.16, 'SteelGrayLight'), (169.5, 0.08, 'CopperWorn'), (299, 0.13, 'Hazard'), (303, 0.09, 'SteelGrayLight'), (306.5, 0.16, 'SteelGrayDark')):
                facete = math.radians((a + 11.25) % 22.5 - 11.25)
                x, z = polar(a, 7.6 * math.cos(math.pi / 16) / math.cos(facete) - rr - 0.07)
                b.k.tube((x, fundoSilo - 0.05, z), (x, bocaSilo - 0.3, z), rr, None, 12, cor)
                for y in np.arange(fundoSilo + 1.2, bocaSilo - 0.5, 2.9):
                    b.k.tube((x, y, z), (x, y + 0.12, z), rr + 0.035, None, 12, 'SteelGrayDark')
                    b.d.tube((x, y + 0.06, z), (*polar(a, 7.58)[:1], y + 0.06, polar(a, 7.58)[1]), 0.05, None, 6, 'SteelGrayDark')
    o.depois.append(faz)


def trilhos(o):
    def faz():
        b = bloco('duto_miolo')
        for i in range(2, 14):
            x1, topo = -16.45 - i * 0.6, baixo + i * 2 * 0.1862 - 0.12
            b.k.tijolo(max(x1 - 0.6, -24.7), baixo + 0.02, -9.55, x1, topo, -6.65, 'ConcreteDark')
        b = bloco('trilhos')
        for z0, z1, y in ((-18.3, 5.6, terreo), (5.6, 19.0, 0.08)):
            for x in (-0.3, 0.3):
                b.k.tijolo(x - 0.075, y, z0, x + 0.075, y + 0.025, z1, 'SteelGrayDark', sem='b')
                b.k.tijolo(x - 0.03, y + 0.02, z0, x + 0.03, y + 0.07, z1, 'MetalLight', sem='b')
            n = round((z1 - z0) / 0.8)
            for i in range(n):
                z = z0 + (z1 - z0) * (i + 0.5) / n
                b.d.tijolo(-0.62, y, z - 0.1, 0.62, y + 0.018, z + 0.1, 'PlankDark', sem='b')
        for x in (-0.3, 0.3): b.k.tijolo(x - 0.03, 0.08, 5.55, x + 0.03, 0.27, 5.62, 'MetalLight', sem='b')
        for y, z, yaw in ((0.08, 19.2, 180), (terreo, -18.3, 0)):
          with b.frame(0, y, z, yaw):
            for x in (-0.6, 0.6):
                b.k.tijolo(x - 0.12, 0, -0.1, x + 0.12, 1.0, 0.14, 'HullRed', sem='b')
                b.k.tube((x, 0.85, 0.0), (x, 0.03, -0.9), 0.07, None, 8, 'SteelGrayDark')
            b.k.tijolo(-0.95, 0.55, 0.1, 0.95, 0.95, 0.36, 'PlankDark')
            for i in range(5): b.d.tijolo(-0.9 + i * 0.38, 0.6, 0.36, -0.72 + i * 0.38, 0.9, 0.372, ('Hazard', 'ClothBlack')[i % 2], sem='t')
            b.solido(-0.95, 0, -0.1, 0.95, 1.0, 0.36)
    o.depois.append(faz)


def portaDoSilo(q):
    q.encosta('nav_porta_blindada', 's', 2.16)
    for x in (-1.75, 1.75): q.encosta('tb_luz_parede', 's', x, 3.05, livre='luminária presa na parede, acima da cabeça', cor='TorchGlow', alcance=11, forca=2.8)


def dentro(o, c):
    s = c.salas
    q = s['eclusa']
    luzes(q, (-2.2, 0.8), (2.2, 0.8), (0, -2.9), cor='PlasterCream', alcance=10)
    q.encosta('extintor', 's', -3.2, 0.9)
    q.encosta('nav_quadro_turno', 's', 3.0, 1.0)
    q.poe('caixas_militares', 3.5, 1.9, -90)
    q.posto(-2.6, -2.6, 0, 'guarda', 12)
    for nome, m in (('casamata_o', -1), ('casamata_l', 1)):
        q = s[nome]
        X = lambda x: x * m
        luzes(q, (X(8.4), -0.6), cor='PlasterCream', alcance=9)
        q.poe('caixas_militares', X(11.7), 0.4, -90 * m)
        q.encosta('beliche_aco' if m < 0 else 'arara_fuzis', 's', X(8.6))
        q.encosta('nav_luz_vermelha', 's', X(6.2), 2.2, cor='NadirRed', alcance=6, forca=1.5)
        q.caixa_saque('militar', 's', X(11.2))
        q.saque(X(10.2), -2.6, 'Military')
        q.posto(X(8.4), 1.2, 0, 'guarda', 9)
    q = s['corredor']
    luzes(q, (0, -7.0), (0, -12.4), (0, -17.8), cor='PlasterCream', alcance=11, forca=2.0)
    q.encosta('extintor', 'o', -11.6, 0.9)
    q.encosta('painel_eletrico', 'l', -11.9)
    q.encosta('caixas_militares', 'o', -13.6)
    q.encosta('quadro_avisos', 'o', -19.0, 1.0)
    portaDoSilo(q)
    q.poe('vagonete_mer', 0, -17.08, 0, y=0.035, livre='roda em cima do trilho')
    q.saque(2.2, -17.4, 'Military')
    q.posto(-1.6, -12.4, 0, 'guarda', 14)
    q = s['cantina']
    for x in (-11.6, -7.4):
        m = q.poe('mesa_refeitorio', x, -7.6, 0)
        o.sobre(m, 'caneca', -0.5, 0.1)
        o.sobre(m, 'caneca', 0.4, -0.15, 40)
    q.encosta('panelas_parede', 's', -7.6, 1.75)
    q.encosta('prateleira_parede', 's', -5.0, 1.75)
    q.encosta('estante_potes', 'o', -6.6)
    for x, i in ((-12.0, 1), (-7.2, 2), (-5.0, 3)): q.encosta('civ_cartaz', 'n', x, 1.2, semente=i)
    q.encosta('fogao_industrial', 's', -7.6)
    q.encosta('pia_inox', 's', -5.4)
    q.encosta('geladeira', 's', -9.2)
    q.encosta('tb_estufa', 'o', -10.6)
    q.encosta('civ_cartaz', 'n', -9.5, 1.2)
    luzes(q, (-11.4, -8.6), (-6.2, -8.6), cor='PlasterCream')
    q.caixa_saque('mercado', 'n', -10.9)
    for x, z, t_ in ((-9.4, -9.6, 'Kitchen'), (-4.4, -10.6, 'Kitchen'), (-9.5, -5.6, 'Kitchen')): q.saque(x, z, t_)
    q.posto(-9.4, -9.4, 90, 'guarda', 10)
    q = s['dormitorio']
    for x in (-11.4, -8.6): q.encosta('beliche_aco', 's', x, semente=int(-x) % 2)
    for x in (-8.8, -7.8): q.encosta('armario_vestiario', 'n', x, semente=int(-x) % 4)
    q.encosta('beliche_aco', 'n', -5.4, semente=1)
    q.poe('mesa_refeitorio', -9.8, -16.2, 0)
    q.encosta('civ_cartaz', 'o', -13.9, 1.2, semente=1)
    luzes(q, (-11.4, -16.4), (-6.2, -16.4), cor='PlasterCream')
    q.caixa_saque('roupas', 'o', -13.6)
    for x, z in ((-11.2, -18.0), (-6.0, -18.2), (-12.9, -18.4)): q.saque(x, z, 'Bedroom')
    q.posto(-6.0, -15.6, 90, 'guarda', 10)
    q = s['enfermaria']
    for z in (-19.2, -14.0): q.poe('civ_leito_hospital', -19.8, z, 90)
    q.encosta('armario_remedios', 'n', -16.6)
    q.poe('mesa_cirurgia', -17.4, -18.6, 0)
    q.encosta('negatoscopio', 's', -19.4, 1.4)
    q.poe('suporte_soro', -18.4, -13.2, 0)
    q.encosta('pia_banheiro', 'o', -16.6, 0.43)
    luzes(q, (-17.6, -16.4), cor='LabWhite', alcance=10)
    q.caixa_saque('farmacia', 'l', -19.4)
    for x, z in ((-16.0, -15.0), (-18.2, -16.2)): q.saque(x, z, 'Pharmacy')
    comando(o, c)
    nervuras(o, c)
    embaixo(o, c)
    for n in ('corredor', 'corredor_b'): conduites(s[n], 3.95, ('SteelGrayLight', 'HullRed'))
    for n in ('cantina', 'dormitorio'): conduites(s[n], 3.35)
    for n in ('paiol', 'gerador'): conduites(s[n], 3.7)


def comando(o, c):
    s = c.salas
    q = s['comando']
    q.encosta('tb_mapa_luz', 'l', -11.8, 2.2)
    for z in (-8.8, -12.0, -15.2): senta(q, q.poe('nav_radar_mesa', 14.3, z, -90), v=1.25)
    q.poe('mesa_mapa_mer', 10.4, -11.9, 90)
    for z in (-13.0, -13.7, -14.4): q.encosta('rack_servidor', 'o', z)
    q.encosta('nav_quadro_turno', 'n', 9.0, 1.0)
    q.encosta('painel_eletrico', 'n', 15.8)
    q.encosta('cofre_grande', 's', 5.0)
    o.caixa(q, 'arsenal', 4.0, -17.6, 90)
    luzes(q, (10.4, -8.6), (10.4, -15.0), (14.6, -11.8), cor='PlasterCream', alcance=15, forca=2.8)
    luzes(q, (5.2, -8.4), (5.2, -16.6), cor='PlasterCream', alcance=8)
    for z in (-8.2, -12.0, -16.6): q.luz(4.9, 3.6, z, 'PlasterCream', 7, 1.4)
    for x, z in ((8.6, -14.6), (12.6, -17.4), (16.6, -17.6), (9.0, -7.4)): q.saque(x, z, 'Office')
    q.saque(5.6, -11.6, 'Armory')
    q.posto(9.0, -9.0, -90, 'guarda', 14)
    q.posto(12.4, -16.8, 0, 'guarda', 14)
    g = s['galeria']
    g.encosta('mesa_escritorio', 'n', 5.0)
    g.poe('cadeira_escritorio', 5.0, -7.0, 0)
    g.encosta('quadro_negro', 'o', -12.0, 1.0)
    g.encosta('banco_vestiario', 'o', -18.4)
    g.saque(5.6, -19.2, 'Office')
    g.posto(5.4, -12.0, 90, 'guarda', 9)


def nervuras(o, c):
    for x in (11.0, 13.9): c.solido(x - 0.22, x + 0.22, -5.82, -5.5, baixo, baixo + 10.0, 'SteelGrayDark')
    for z in (-7.4, -16.2): c.solido(17.2, 17.5, z - 0.22, z + 0.22, baixo, baixo + 10.0, 'SteelGrayDark')
    c.solido(7.0, 17.4, -5.76, -5.5, terreo + 0.8, terreo + 1.15, 'OliveDark')
    c.solido(17.26, 17.5, -20.4, -5.6, terreo + 0.8, terreo + 1.15, 'OliveDark')
    c.solido(7.0, 17.4, -20.5, -20.26, terreo + 2.9, terreo + 3.25, 'OliveDark')

    def faz():
        b = bloco('comando_dutos')
        y = 4.2
        b.k.tube((11.8, y, -5.7), (11.8, y, -20.3), 0.42, None, 14, 'SteelGrayLight')
        for z in (-7.0, -10.0, -13.0, -16.0, -19.0):
            b.k.tube((11.8, y, z - 0.06), (11.8, y, z + 0.06), 0.46, None, 14, 'SteelGrayDark')
            for x in (11.45, 12.15): b.d.tube((x, y, z), (x, 4.85, z), 0.018, None, 5, 'SteelGrayDark')
        for z in (-8.5, -14.5): b.k.tube((11.8, y - 0.36, z), (11.8, y - 0.62, z), 0.2, 0.34, 12, 'SteelGrayDark')
        escrita(b, 'COMANDO', 8.9, 2.6, -5.63, 180, 0.42, 'OliveDark')
        escrita(b, 'PAIOL', -8.6, baixo + 2.9, -12.84, 180, 0.6, 'HullRed')
        escrita(b, 'NADA DE CIGARRO. NEM FÓSFORO. NEM TOSSE FORTE.', -8.6, baixo + 2.45, -12.84, 180, 0.17, 'HullRed')
        escrita(b, 'SILO', 0, terreo + 3.5, -20.36, 0, 0.5, 'HullRed')
        escrita(b, 'SILO', 0, baixo + 3.5, -20.36, 0, 0.5, 'HullRed')
        for (x, y, z, yaw) in ((-2.975, terreo + 3.1, -8.6, 90), (-2.975, terreo + 2.9, -16.4, 90), (2.975, terreo + 3.15, -8.4, -90)): escrita(b, {-8.6: 'CANTINA', -16.4: 'DORMITÓRIO', -8.4: 'COMANDO'}[z], x, y, z, yaw, 0.28, 'OliveDark')
        for z, t in ((-8.6, 'GERADOR'), (-16.6, 'PAIOL')): escrita(b, t, -2.975, baixo + 3.15, z, 90, 0.28, 'OliveDark')
    o.depois.append(faz)


def embaixo(o, c):
    s = c.salas
    q = s['corredor_b']
    luzes(q, (0, -7.4), (0, -12.4), (0, -17.8), cor='PlasterCream', alcance=11, forca=2.0)
    q.encosta('caixas_militares', 'o', -12.8)
    q.encosta('painel_eletrico', 'n', -1.4)
    portaDoSilo(q)
    q.encosta('extintor', 'l', -13.4, 0.9)
    q.encosta('nav_luz_vermelha', 'l', -16.0, 2.4, cor='NadirRed', alcance=7, forca=1.7)
    for z in (-18.3,): q.encosta('tambor', 'l', z)
    q.saque(1.6, -6.2, 'Military')
    q.posto(1.2, -14.6, 180, 'guarda', 13)
    q = s['gerador']
    q.poe('tb_usina', -9.0, -8.0, 0)
    q.poe('gerador', -5.6, -9.4, 90)
    q.encosta('painel_eletrico', 'n', -4.8)
    q.encosta('tanque_diesel', 'n', -12.0)
    q.encosta('bancada_oficina', 's', -8.4)
    luzes(q, (-11.8, -8.6), (-4.6, -8.6), cor='PlasterCream', alcance=10)
    q.caixa_saque('ferramentas', 'l', -11.4)
    for x, z in ((-12.6, -10.8), (-4.6, -6.4)): q.saque(x, z, 'Tools')
    q.posto(-12.0, -8.2, 90, 'guarda', 10)
    q = s['paiol']
    q.encosta('nav_obuses', 's', -11.4)
    q.encosta('nav_cofre_armas', 's', -6.6)
    q.encosta('armario_armas', 'o', -14.4)
    q.encosta('arara_fuzis', 'n', -8.8)
    q.encosta('caixas_militares', 'n', -6.4)
    q.poe('caixas_militares', -9.6, -16.6, 0)
    q.poe('caixas_militares', -8.2, -16.6, 0, semente=1)
    luzes(q, (-11.4, -16.6), (-5.8, -16.6), cor='PlasterCream', alcance=10)
    o.caixa(q, 'arsenal', -13.3, -17.2, 90)
    o.caixa(q, 'militar', -4.2, -19.6, -45)
    for x, z in ((-11.4, -18.4), (-6.4, -15.0), (-11.6, -15.2)): q.saque(x, z, 'Armory')
    q.posto(-6.6, -17.8, 0, 'guarda', 9)
    q.posto(-11.8, -16.4, 90, 'guarda', 9)
    q = s['duto']
    luzes(q, (-15.6, -8.1), (-20.4, -8.1), cor='PlasterCream', alcance=9)
    q = s['cabeca']
    luzes(q, (-26.6, -8.1), cor='PlasterCream', alcance=8)
    q.saque(-27.6, -7.2, 'Military')


def quartel(o):
    c = o.corpo('quartel', -26, 16, 0, fora=[(1.0, 'tb_muro'), (None, 'tb_verde')], te=0.45, moderno=True)
    op = dict(h=3.1, cobre=0.25, parede='tb_sala', teto='PlasterWhite')
    c.sala('vestibulo', 1.6, 4.6, -1.6, 1.6, 0.2, piso='nav_piso', **op)
    c.sala('sala', -4.6, 1.2, -1.6, 1.6, 0.2, piso='nav_vinil_verde', **op)
    c.sala('alojamento', -4.6, 4.6, 2.0, 8.0, 0.2, piso='nav_vinil', **op)
    c.sala('radio', -4.6, 1.2, -8.0, -2.0, 0.2, piso='nav_vinil', **op)
    c.sala('banho', 1.6, 4.6, -8.0, -2.0, 0.2, piso='nav_vinil_verde', **dict(op, parede='azulejo'))
    c.telhado(-4.6, 4.6, -8.0, 8.0, 3.55, 2.9, 'z', 'tb_telha', beiral=0.6)
    c.porta('vestibulo', 'fora', 'l', 0, 1.4, 2.5, **forte)
    c.porta('sala', 'vestibulo', 'l', 0.3, 1.3, 2.5, **ferro)
    c.abre('sala', 'alojamento', 'n', -3.2, 1.6, 2.6, **livre)
    c.porta('sala', 'radio', 's', -3.4, 1.3, 2.5, **ferro)
    c.porta('vestibulo', 'banho', 's', 3.1, 1.3, 2.5, **ferro)
    c.porta('alojamento', 'fora', 'n', 3.0, 1.3, 2.5, **forte)
    for l, u in (('l', 3.6), ('l', 6.2), ('o', 4.0)): c.janela('alojamento', l, u, 1.5, 1.2, 1.1, **reta)
    c.janela('sala', 'o', 0, 1.5, 1.2, 1.1, **reta)
    c.janela('radio', 'o', -5.0, 1.8, 1.2, 1.1, **reta)
    c.janela('radio', 's', -0.9, 1.6, 1.2, 1.1, **reta)
    c.janela('banho', 'l', -5.0, 1.2, 0.7, 1.7, **reta)
    fachada(c, 'o', (-7.6, -2.4, 2.4, 7.6), 3.3)
    fachada(c, 'l', (-7.6, -2.2, 7.6), 3.3)
    fachada(c, 'n', (-4.2, 0.6, 4.6), 3.3)
    fachada(c, 's', (-4.2, 1.4, 4.6), 3.3)
    calhas(c, ((-5.05, -6.9, -1, 0), (-5.05, 6.9, -1, 0), (5.05, -6.9, 1, 0), (5.05, 6.9, 1, 0)), 3.5)
    grelhas(c, ((3.0, 2.4, -8.45, 180, 0.9, 0.5), (-1.8, 2.7, 8.45, 0, 0.9, 0.5), (-5.05, 2.3, 6.1, -90, 0.9, 0.5)))
    o.poe('ic_lenha', -31.7, 21.0, -90)
    o.poe('tanque_diesel', -25.0, 6.6, 180)

    def letra():
        with c.quadro() as b: escrita(b, 'QUARTEL', -1.8, 4.6, 8.475, 0, 0.55, 'EyeWhite')
    o.depois.append(letra)
    s = c.salas
    q = s['alojamento']
    for x in (-3.4, -0.9): q.encosta('beliche_aco', 'n', x, semente=0)
    q.encosta('armario_vestiario', 's', 4.0)
    q.encosta('armario_vestiario', 's', 3.1, semente=1)
    q.encosta('tb_estufa', 's', 1.0)
    q.poe('mesa_refeitorio', 2.5, 5.0, 0)
    luzes(q, (-2.2, 5.0), (2.4, 5.0), cor='PlasterCream', alcance=9, forca=1.5)
    q.caixa_saque('roupas', 'n', 0.9)
    for x, z in ((-1.6, 3.0), (3.6, 7.0)): q.saque(x, z, 'Bedroom')
    q.posto(-2.4, 4.8, 90, 'guarda', 8)
    q = s['sala']
    q.encosta('sofa_sala', 's', -0.4)
    q.encosta('quadro_avisos', 'n', -0.6, 1.0)
    luzes(q, (-1.8, 0), cor='PlasterCream', alcance=8, forca=1.4)
    q.saque(-3.8, -1.0, 'Living')
    q = s['vestibulo']
    q.encosta('armario_vestiario', 'n', 2.2)
    luzes(q, (3.1, 0), cor='PlasterCream', alcance=7, forca=1.3)
    q = s['radio']
    senta(q, q.encosta('com_bancada_radio', 's', -3.6))
    mesa_oficio(o, q, -0.6, -5.2, -90)
    luzes(q, (-1.8, -5.0), cor='PlasterCream', alcance=9, forca=1.5)
    q.caixa_saque('militar', 'n', 0.4)
    q.saque(-2.6, -6.4, 'Office')
    q.posto(-2.6, -4.2, 0, 'guarda', 7)
    q = s['banho']
    q.encosta('chuveiro_box', 's', 4.0)
    q.encosta('vaso_sanitario', 'o', -6.6)
    q.encosta('pia_banheiro', 'o', -5.2, 0.43)
    luzes(q, (3.1, -4.8), cor='LabWhite', alcance=7)
    q.saque(4.0, -3.4, 'Bathroom')
    o.item(None, 'tb_luz_parede', 5.06, 2.75, 0, 90, corpo=c, livre='luminária presa na parede, acima da cabeça', cor='TorchGlow', alcance=12, forca=3.0)
    return c


def fachada(c, lado, us, y1, cor='ConcreteDark', w=0.5, sai=0.16):
    x0, x1, z0, z1 = float(min(s.caixa[0] for s in c.salas.values())), float(max(s.caixa[1] for s in c.salas.values())), float(min(s.caixa[2] for s in c.salas.values())), float(max(s.caixa[3] for s in c.salas.values()))
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado] + sinal * c.te
    for u in us:
        f = sorted((borda - sinal * 0.05, borda + sinal * sai))
        c.solido(*((u - w / 2, u + w / 2, *f) if eixo else (*f, u - w / 2, u + w / 2)), -1.0, y1, cor, fora=True)


def calhas(c, lugares, y1):
    def faz():
        with c.quadro() as b:
            for x, z, nx, nz in lugares:
                p = lambda s, y: Vector((x + nx * s, y, z + nz * s))
                b.k.path([p(0.12, y1), p(0.12, 0.35), p(0.42, 0.12)], 0.06, 8, 'SteelGrayDark', (True, True), True)
                for y in (0.9, 2.1, 3.1):
                    if y < y1 - 0.2: b.d.tube(p(-0.02, y), p(0.14, y), 0.085, None, 8, 'SteelGrayLight')
    c.obra.depois.append(faz)


def grelhas(c, lugares):
    def faz():
        with c.quadro() as b:
            for x, y, z, yaw, w, h in lugares: respiro(b, x, y, z, yaw, w, h)
    c.obra.depois.append(faz)


def garagem(o):
    c = o.corpo('garagem', 27, 14, 0, fora=[(1.2, 'tb_muro'), (None, 'tb_verde')], te=0.4, moderno=True)
    q = c.sala('vagas', -6, 6, -2.6, 7, 0.2, 4.2, piso='nav_piso', parede='tb_sala', teto='Concrete', cobre=0.3)
    f = c.sala('oficina', -6, 6, -7, -3, 0.2, 4.2, piso='nav_piso', parede='tb_sala', teto='Concrete', cobre=0.3)
    c.telhado(-6, 6, -7, 7, 4.7, 2.4, 'z', 'tb_telha', beiral=0.6)
    for u in (0.0, 4.6): c.abre('vagas', 'fora', 'o', u, 4.0, 3.6, tipo='vao')
    c.abre('vagas', 'oficina', 's', 3.6, 2.4, 2.8, **livre)
    c.porta('oficina', 'fora', 'o', -5.0, 1.4, 2.5, **ferro)
    for u in (0.0, 4.4): c.janela('vagas', 'l', u, 2.4, 1.0, 2.2, **reta)
    c.janela('oficina', 'l', -5.0, 1.8, 1.1, 1.4, **reta)
    q.encosta('tambor', 'l', 1.9)
    q.encosta('estante_aco', 'n', 4.0)
    luzes(q, (-2.6, 0), (-2.6, 4.6), (3.0, 2.2), alcance=11, forca=2.2, cor='PlasterCream')
    q.saque(4.6, 5.0, 'Garage')
    q.saque(4.4, 0.4, 'Garage')
    q.posto(3.8, 2.4, -90, 'guarda', 11)
    f.encosta('bancada_oficina', 's', 0.4)
    f.encosta('compressor', 's', 3.2)
    f.encosta('tb_estufa', 's', -2.2)
    f.encosta('estante_aco', 'n', -1.6)
    f.caixa_saque('ferramentas', 'n', -3.6)
    f.saque(5.0, -6.0, 'Tools')
    luzes(f, (-2.4, -5), (2.8, -5), cor='PlasterCream')
    fachada(c, 'l', (-6.8, -2.8, 2.2, 6.8), 4.3)
    fachada(c, 'n', (-5.8, -2.0, 2.0, 5.8), 4.3)
    fachada(c, 's', (-5.8, -2.0, 2.0, 5.8), 4.3)
    calhas(c, ((6.4, -5.9, 1, 0), (6.4, 5.9, 1, 0), (-6.4, -6.4, -1, 0)), 4.6)
    grelhas(c, ((-3.9, 3.1, -7.4, 180, 1.4, 0.7), (3.9, 3.1, 7.4, 0, 1.4, 0.7), (0, 5.6, 7.4, 0, 1.6, 0.7), (0, 5.6, -7.4, 180, 1.6, 0.7)))
    for x in (25.0, 26.1): o.poe('tambor', x, 22.4, x * 50)
    o.poe('caixas_militares', 30.8, 22.4, 0)
    o.ponto(None, 'veiculo', 'blindado_vaga', 25.0, 0.22, 18.6, -90)

    def faz():
        with c.quadro() as b:
            for u, n in ((0.0, '2'), (4.6, '1')): escrita(b, n, -6.425, 4.28, u, -90, 0.5, 'EyeWhite')
    o.depois.append(faz)
    o.item(None, 'tb_luz_parede', -6.41, 3.6, 2.3, -90, corpo=c, livre='luminária presa na parede, acima da cabeça', cor='PlasterCream', alcance=14, forca=3.2)
    return c


def torreRadar(o):
    c = o.corpo('torre', 27, 32.4, 0, fora=[(1.2, 'tb_muro'), (None, 'tb_verde')], te=0.4, moderno=True)
    op = dict(h=3.2, parede='tb_sala', teto='Concrete', piso='nav_piso')
    a = c.sala('pe', -2.9, 2.9, -2.9, 2.9, 0.2, **op)
    b_ = c.sala('sala', -2.9, 2.9, -2.9, 2.9, 3.9, **op)
    d = c.sala('topo', -3.3, 3.3, -3.3, 3.3, 7.6, ceu=True, sob=True, piso='nav_piso', laje=0.5)
    c.parapeito(d, 1.0, 0.25, cor='ConcreteDark')
    for de, para in (('pe', 'sala'), ('sala', 'topo')): c.escada(de, para, 2.12, -1.55, 'n', 1.5, 'U', 'concreto', 'e', 'amarelo', degraus=20)
    c.porta('pe', 'fora', 'o', -1.9, 1.4, 2.5, **forte)
    c.janela('pe', 'o', 1.2, 1.2, 0.8, 1.5, **reta)
    for l, u in (('o', 0.4), ('s', -1.4), ('n', -1.6)): c.janela('sala', l, u, 1.8, 1.1, 1.2, **reta)
    a.encosta('caixas_militares', 'n', -2.1)
    for l in 'nslo': c.solido(*{'n': (-3.45, 3.45, 3.25, 3.42), 's': (-3.45, 3.45, -3.42, -3.25), 'l': (3.25, 3.42, -3.45, 3.45), 'o': (-3.42, -3.25, -3.45, 3.45)}[l], 3.35, 3.75, 'ConcreteDark', fora=True)
    for x in (-3.15, 3.15):
        for z in (-3.15, 3.15): c.solido(x - 0.32, x + 0.32, z - 0.32, z + 0.32, -1.0, 7.1, 'ConcreteDark', fora=True)
    calhas(c, ((1.6, 3.3, 0, 1), (3.3, -1.4, 1, 0)), 7.0)
    grelhas(c, ((3.3, 2.4, 1.0, 90, 1.0, 0.6), (3.3, 5.6, 1.0, 90, 1.0, 0.6), (1.4, 2.4, -3.3, 180, 1.0, 0.6)))
    o.item(None, 'tb_luz_parede', -3.31, 2.8, -1.9, -90, corpo=c, livre='luminária presa na parede, acima da cabeça', cor='PlasterCream', alcance=11, forca=2.6)
    for v in (a, b_): v.encosta('tb_luz_parede', 'l', 1.0, 2.6, livre='luminária alta na parede da escada', cor='PlasterCream', alcance=8, forca=2.0)
    luzes(a, (-1.6, 0), cor='PlasterCream', alcance=8)
    a.saque(-1.2, 1.2, 'Military')
    b_.encosta('arquivo_aco', 's', -2.5)
    b_.caixa_saque('militar', 'n', -2.2)
    luzes(b_, (-1.6, 0), cor='PlasterCream', alcance=8)
    b_.saque(-1.6, -1.4, 'Office')
    b_.posto(-1.6, 0.4, -90, 'guarda', 6)
    d.poe('nav_holofote_teto', -2.2, 2.2, -30, cor='Flash', alcance=18, forca=3.0)
    d.posto(-1.0, 1.4, 0, 'guarda', 6)
    d.saque(-2.2, -0.2, 'Military')

    def radar():
        x, z, y = 27 - 1.9, 32.4 - 2.2, 7.6
        b = bloco('radar_pe')
        with b.frame(x, y, z):
            b.k.tube((0, 0, 0), (0, 0.3, 0), 0.55, 0.45, 12, 'ConcreteDark')
            b.k.tube((0, 0.3, 0), (0, 2.5, 0), 0.24, 0.2, 12, 'SteelGrayDark')
            b.solido(-0.4, 0, -0.4, 0.4, 3.0, 0.4)
            b.marca('gira', 'radar_gira', 0, 2.5, 0, 0, 24, 0)
        b = bloco('radar_gira')
        with b.frame(x, y + 2.5, z):
            k = b.k
            k.tube((0, 0, 0), (0, 0.4, 0), 0.34, 0.3, 12, 'Hazard')
            k.tijolo(-0.35, 0.36, -0.55, 0.35, 0.85, 0.35, 'OliveDark')
            f = lambda u, v, w=0.0: Vector((u * 2.1, 0.5 + v * 1.25, 0.45 + 0.75 * u * u + 0.3 * (v - 0.5) ** 2 + w))
            for q in range(7):
                v = q / 6
                pts = [f(-1 + i / 6, v) for i in range(13)]
                k.path(pts, 0.035 if q not in (0, 6) else 0.05, 5, 'HullRed' if q in (0, 6) else 'MetalLight', (True, True), False)
            for i in range(7): k.path([f(-1 + i / 3, q / 4, -0.06) for q in range(5)], 0.035, 5, 'SteelGrayDark', (True, True), False)
            for u, v in ((-0.66, 0.2), (0.66, 0.2), (0, 0.9)): k.tube(f(u, v, -0.06), (0, 0.7, -0.1), 0.035, None, 5, 'SteelGrayDark')
            for u in (-0.33, 0.33): k.tube(f(u, 0.0), (0, 0.55, 2.0), 0.03, None, 5, 'SteelGrayDark')
            k.tijolo(-0.22, 0.42, 1.9, 0.22, 0.72, 2.2, 'OliveDark')
    o.depois.append(radar)
    return c


def trincheira(o):
    c = o.corpo('linha', 0, 0, 0, fora=[(2.2, 'tb_muro'), (None, 'tb_verde')], te=0.5, moderno=True)
    y = -1.2
    terra = dict(ceu=True, sob=True, piso='tb_neve', laje=0.35)
    for i, q in enumerate(((-34.4, -25.0, 27.6, 36.4), (-25.0, -4.4, 28.0, 37.4), (-12.4, -4.4, 37.4, 44.6))): c.sala('terra%d' % i, *q, 0.06, **terra)
    fosso = dict(ceu=True, laje=0.4, piso='nav_piso', parede='tb_madeira', interno=True)
    c.sala('trin_1', -26.4, -6.2, 31.6, 34.0, y, **fosso)
    c.sala('trin_2', -8.6, -6.2, 34.0, 39.0, y, **fosso)
    c.sala('saida_1', -17.0, -15.0, 28.8, 31.6, y, **fosso)
    c.sala('saida_2', -8.6, -6.2, 39.0, 42.2, y, **fosso)
    c.sala('casamata', -33.0, -26.8, 29.4, 35.6, y, h=2.7, cobre=0.9, laje=0.4, piso='nav_piso', parede='tb_tunel', teto='Concrete')
    c.solido(-34.2, -25.4, 28.0, 36.6, 2.25, 2.75, 'ConcreteDark', fora=True)
    c.escada('saida_1', 'terra1', -16.0, 30.4, 's', 2.0, material='concreto', guarda=None)
    c.escada('saida_2', 'terra2', -7.4, 40.4, 'n', 2.4, material='concreto', guarda=None)
    c.abre('trin_1', 'casamata', 'o', 32.8, 1.8, 2.45, **livre)
    for x in (-31.4, -28.6): c.janela('casamata', 'n', x, 2.0, 0.5, 1.45, tipo='vazia')
    for z in (31.2, 33.8): c.janela('casamata', 'o', z, 2.0, 0.5, 1.45, tipo='vazia')
    q = c.salas['casamata']
    luzes(q, (-30.2, 32.8), cor='PlasterCream', alcance=9)
    q.encosta('beliche_aco', 's', -30.0)
    q.encosta('caixas_militares', 'l', 30.2)
    q.caixa_saque('militar', 'l', 34.6)
    q.saque(-31.4, 34.4, 'Military')
    q.saque(-28.4, 30.6, 'Military')
    q.posto(-30.2, 33.4, 0, 'guarda', 9)
    for n, l, u in (('trin_1', 's', -22.0), ('trin_1', 'n', -13.0), ('trin_2', 'l', 36.6)): c.salas[n].encosta('nav_luz_vermelha', l, u, 0.72, cor='NadirRed', alcance=5.5, forca=1.8)
    c.salas['trin_1'].posto(-20.0, 32.8, 0, 'guarda', 8)
    for x, z, hx, hz in ((-29.9, 32.5, 4.0, 4.0), (-16.3, 32.8, 10.6, 1.8), (-7.4, 36.8, 1.8, 5.3), (-16.0, 30.0, 1.5, 1.9)): o.cova(x, z, hx, hz, -1.9, 1.3)

    def faz():
        rng, k = random.Random(3), bloco('linha_estrado').d
        for x0, x1, z0, z1 in ((-26.2, -8.8, 31.72, 33.88),):
            n = round((x1 - x0) / 1.25)
            for i in range(n):
                a = x0 + (x1 - x0) * i / n
                k.tijolo(a + 0.04, y, z0 + 0.3, a + 1.0, y + 0.05, z1 - 0.3, rng.choice(('PlankDark', 'WoodDark', 'DeadWood')), sem='b')
        b = bloco('neve_trincheira')
        neveSobre(b, -34.2, -25.4, 28.0, 36.6, 2.75, 0.4, 3)
        for i, (x0, x1, z0, z1) in enumerate(((-24.8, -17.6, 34.15, 35.3), (-17.2, -9.2, 34.15, 35.2), (-24.6, -18.2, 30.2, 31.45), (-14.2, -9.0, 30.3, 31.45), (-5.6, -4.7, 32.0, 38.4), (-10.0, -8.85, 35.6, 38.8))): neveSobre(b, x0, x1, z0, z1, 0.04, 0.42, 20 + i, 0.0, 0.6, 'k', 'Snow', 0.5)
        for i, (x, z, rx, rz) in enumerate(((-24.6, 33.6, 0.9, 0.5), (-12.4, 32.0, 1.2, 0.45), (-6.6, 35.0, 0.45, 1.0))): montao(b, x, z, rx, rz, 0.28, y, 30 + i)
    o.depois.append(faz)
    return c


def patio(o):
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 48), (0, 24)], 7, faixa='centro')
    chao.portao(0, 48, 0, 7)
    chao.praca([(-15.0, 5.3), (19.6, 5.3), (19.6, 27.0), (-15.0, 27.0)], 'concreto', alto=0.08, nome='patio', tons=('Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'ConcreteDark'))
    chao.praca((12.6, 36.2, 4.4), 'concreto', alto=0.06, nome='canhao')
    chao.trilha([(-20.2, 16.0), (-14.6, 16.0)], 2.0, 'tb_pisada', solta=(0,))
    chao.trilha([(-23.0, 25.2), (-19.6, 25.6), (-17.0, 27.3)], 1.8, 'tb_pisada', solta=(0, 1))
    chao.trilha([(-29.9, -8.1), (-33.6, -5.0), (-33.8, 6.0), (-33.4, 20.0), (-31.0, 26.4)], 1.6, 'tb_pisada', solta=(0, 1))
    chao.trilha([(12.6, 32.2), (10.6, 26.4)], 2.0, 'tb_pisada')
    chao.trilha([(23.1, 30.5), (18.0, 29.8), (14.0, 26.6)], 1.8, 'tb_pisada', solta=(0,))
    chao.praca(torto(-34.4, -25.0, 27.6, 36.4, 3, 0.9), 'tb_pisada', raio=2.0, nome='neve remexida')
    chao.praca(torto(-25.0, -5.6, 28.0, 37.4, 6), 'tb_pisada', raio=2.0, nome='neve remexida')
    chao.praca(torto(-12.4, -5.6, 37.4, 43.0, 8), 'tb_pisada', raio=1.5, nome='neve remexida')
    o.poe('tb_canhao_lona', 12.6, 36.2, 25)
    for i in range(7):
        a = 45 + i * 41
        x, z = polar(a, 3.75)
        o.poe('tb_sacos', 12.6 + x, 36.2 + z, a, semente=i % 2)
    for x, z, y in ((17.6, 25.4, 200),): o.poe('torre_luz', x, z, y, alcance=22, forca=5.0)
    o.poe('mastro_bandeira', -6.6, 24.0, 0)
    for x, z, y in ((-10.6, 9.0, 20), (-9.2, 10.0, 70), (15.6, 8.2, -20)): o.poe('caixas_militares', x, z, y)
    o.poe('tambor', 16.8, 9.4, 14)
    o.poe('tambor', 16.2, 9.9, 50)
    o.poe('tanque_diesel', 17.0, 12.6, 90)
    o.poe('tb_caixa_livre', -11.6, 20.4, 84, y=0.08)
    o.poe('caixas_militares', -12.2, 22.6, 96, semente=1)
    o.poe('vagonete_mer', 0, 15.4, 0, y=0.115, livre='roda em cima do trilho')
    o.poe('tb_porta_blindada', 2.95, 7.7, -90)
    for x, z, y in ((-4.6, 9.4, 0), (5.6, 13.0, 0), (6.6, 22.0, 90), (-7.0, 27.8, 0)): o.poe('tb_sacos', x, z, y)
    for x, z, y in ((5.8, 42.0, -12),): o.poe('barricada', x, z, y)
    o.poe('cancela_mer', 5.0, 38.6, 0, livre='o braço levantado passa por cima da pista')
    o.ponto(None, 'veiculo', 'jipe', 11.0, 0.12, 20.6, 60)
    for tag, x, z in (('Military', -8.0, 12.4), ('Garage', 15.0, 15.0), ('Military', 15.0, 29.2), ('Tools', -9.0, 24.6)): o.ponto(None, 'saque', tag, x, 0, z, 0, 0.7, 0)
    for x, z, y, r in ((-6.0, 14.0, 0, 16), (7.0, 17.0, 0, 16), (3.4, 32.0, 0, 16), (-14.0, 12.0, 0, 14), (12.6, 30.6, 0, 13)): o.posto(x, z, y, 'guarda', r)
    return chao


def torto(x0, x1, z0, z1, semente, solta=2.2):
    rng, pts = random.Random(semente), []
    for (a, b), (c, d), (nx, nz) in (((x0, z0), (x1, z0), (0, -1)), ((x1, z0), (x1, z1), (1, 0)), ((x1, z1), (x0, z1), (0, 1)), ((x0, z1), (x0, z0), (-1, 0))):
        n = max(2, round(math.dist((a, b), (c, d)) / 3.4))
        for i in range(n):
            f, sai = (i + 0.5) / n, rng.uniform(0.3, solta)
            pts.append((a + (c - a) * f + nx * sai, b + (d - b) * f + nz * sai))
    return pts


def cercado(o):
    def linha(a, c):
        n = max(1, math.ceil(math.dist(a, c) / 3.0))
        yaw = math.degrees(math.atan2(-(c[1] - a[1]), c[0] - a[0]))
        for i in range(n):
            f = (i + 0.5) / n
            o.poe('tb_cerca', a[0] + (c[0] - a[0]) * f, a[1] + (c[1] - a[1]) * f, yaw, semente=2 if i == n - 1 else int(i % 5 == 2), livre='painel de cerca encaixado no vizinho')
    for a, c in (((-4.6, 46.6), (-19.0, 45.4)), ((-19.0, 45.4), (-35.4, 34.4)), ((4.6, 46.6), (19.0, 45.2)), ((19.0, 45.2), (33.0, 36.9)), ((33.0, 36.9), (38.0, 24.0)), ((38.0, 24.0), (36.6, 9.6)), ((-35.4, 34.4), (-40.0, 20.0)), ((-40.0, 20.0), (-37.0, 5.0))): linha(a, c)


def paisagem(o, morro):
    topo = lambda x: morro.altura(x, frente)
    esq = next(x for x in np.arange(-8, -40, -0.1) if topo(x) < 0.15)
    dir_ = next(x for x in np.arange(8, 40, 0.1) if topo(x) < 0.15)
    paredao(o, float(esq), float(dir_), frente, topo, (((-4.4, 4.4), (-0.6, 5.5)), ((-13.0, 13.0), (-0.6, 3.9))), 7, 0.9, tons=pedraFria)

    def faz():
        b, rng = bloco('neve_frente'), random.Random(5)
        for i, (x0, x1) in enumerate(((-13.2, -5.0), (5.0, 13.0))): neveSobre(b, x0, x1, 2.3, 4.6, 4.2, 0.42, 40 + i, 0.08, 0.7, lados='nlo')
        neveSobre(b, -4.9, 4.9, 2.5, 5.5, 6.9, 0.5, 44, 0.08, 0.7, lados='nlo')
        geloPendente(b, -4.6, 4.6, 5.02, 5.42, 15, 6, 0.55)
        for i, (x0, x1) in enumerate(((-13.0, -5.8), (5.8, 12.8))): geloPendente(b, x0, x1, 3.37, 4.5, 12, 7 + i, 0.42)
        for i, (x, z, r) in enumerate(((-24.0, 2.6, 1.2), (23.8, 2.6, 1.1))):
            penedo(b, (x, r * 0.35, z), (r * 1.25, r, r * 0.9), 300 + i, i * 35, ('RockMid',), 28, 2.0)
            montao(b, x, z + 0.2, r * 1.7, r * 1.4, r * 0.55, 0.0, 330 + i)
        for i in range(12):
            a = rng.uniform(100, 260)
            x, z = polar(a, rng.uniform(19, 28))
            z -= 19
            r = rng.uniform(0.7, 1.7)
            if math.hypot(x, z - siloZ) < 15 or x < -22 and z > -13: continue
            y = min(morro.altura(x + u, z + v) for u in (-r, 0, r) for v in (-r, 0, r))
            penedo(b, (x, y + r * 0.4, z), (r * 1.3, r, r), 200 + i, rng.uniform(0, 180), ('RockMid',), 28, 2.0)
        for i, (x, z, rx, rz, h) in enumerate(((-14.4, 14.0, 1.3, 3.4, 0.8), (18.8, 21.6, 1.2, 3.0, 0.75), (-10.0, 26.6, 3.6, 1.1, 0.7), (9.0, 26.6, 3.0, 1.0, 0.6), (-4.7, 33.0, 0.9, 3.4, 0.6), (4.8, 32.0, 0.9, 4.2, 0.65), (12.8, 5.9, 2.4, 0.9, 0.5), (-12.6, 5.8, 2.2, 0.9, 0.5), (-17.2, 3.9, 3.2, 1.2, 0.9), (17.4, 3.9, 3.4, 1.2, 0.9))): montao(b, x, z, rx, rz, h, 0.02, 60 + i)
        neveSobre(b, -29.0, -20.6, -10.2, -6.0, 3.5, 0.38, 97)
        k = bloco('letreiro')
        for x, z, yaw in ((-26.6, -5.99, 0), (-26.6, -10.21, 180)): respiro(k, x, 1.9, z, yaw, 1.8, 1.2)
        for x, rr in ((-27.4, 0.34), (-25.9, 0.42)):
            k.k.tube((x, 3.45, -8.1), (x, 4.7, -8.1), rr, None, 14, 'SteelGrayLight')
            k.k.tube((x, 4.62, -8.1), (x, 4.74, -8.1), rr + 0.06, None, 14, 'SteelGrayDark')
            k.k.tube((x, 4.95, -8.1), (x, 5.3, -8.1), rr + 0.24, 0.06, 14, 'OliveDark')
            for g in range(4): k.k.tube((x + math.cos(g * math.pi / 2) * rr * 0.9, 4.6, -8.1 + math.sin(g * math.pi / 2) * rr * 0.9), (x + math.cos(g * math.pi / 2) * rr * 0.9, 5.05, -8.1 + math.sin(g * math.pi / 2) * rr * 0.9), 0.025, None, 5, 'SteelGrayDark')
            k.solido(x - rr, 3.4, -8.1 - rr, x + rr, 5.2, -8.1 + rr)
        escrita(k, 'BUNKER BOREAL', 0, 5.95, 5.512, 0, 0.8, 'EyeWhite', placa=(8.6, 1.2))
        listra(k.d, -2.3, 2.3, 5.62, 5.92, 0.106)
    o.depois.append(faz)


def neve_geral(o):
    limpos[:] = [(28.4, 32.6, 1.75)]
    aguas = neve_telhados(o, 0.3, 0.5, 0.0, 3, 0.46)
    neve_muros(o, 0.16, 1.1, aguas, 3, ('quartel', 'garagem', 'torre'))
    neve_peitoris(o, semente=3)


def entorno(o, c):
    refletores(o, c, (-3.6, 3.4, 5.21, 0), (3.6, 3.4, 5.21, 0), alcance=15, forca=3.4)
    refletores(o, c, (-8.5, 2.9, 4.31, 0), (8.5, 2.9, 4.31, 0), alcance=11, forca=2.4)
    refletores(o, c, (-29.01, 2.7, -8.1, -90), alcance=12, forca=2.6)


def bunkerBoreal():
    o = Obra('bunker_boreal', 'TUNDRA/', 'Bunker Boreal')
    o.alcance = 60
    h = 7.85
    furos = ((-h, h, siloZ - h, siloZ + h), (-28.75, -24.2, -9.95, -6.25))
    morro = MorroBoreal(0, -18.9, 30.8, 12, frente, 1.9, 0.75, 3, furos)
    c = bunker(o)
    t = silo(o)
    cova_das_salas(o, c)
    for g in (0, 22.5, 45, 67.5): o.cova(0, siloZ, 6.6, 6.6, -40.0, 0.12, g)
    o.ponto(None, 'seco', 'bunker', 0, -20, -18, 0, 60, 26, 44)
    morro.confere(o)
    o.excecao('VAO', -15.0, 11.7, -13.5, 2.5, 'copa de pinheiro em cima do morro: nao e telhado')
    o.excecao('VAO', -1.6, 13.4, -38.8, 3.0, 'tampa do silo aberta de proposito, erguida pelos dois pistoes')
    todos, o.corpos = o.corpos, [c]
    confere_cova(o, morro)
    o.corpos = todos
    morro.desenha(o, passo=1.9, cor='Snow')
    plataforma(o, morro)
    tampa(o)
    dentro(o, c)
    dentroSilo(o, t)
    trilhos(o)
    entorno(o, c)
    quartel(o)
    garagem(o)
    torreRadar(o)
    trincheira(o)
    patio(o)
    cercado(o)
    paisagem(o, morro)
    o.depois.append(lambda: neve_geral(o))
    for i, (x, z) in enumerate(((-16.4, -14.0), (-21.4, -24.6), (15.6, -9.4), (20.4, -17.4), (-14.6, -38.0), (17.0, -33.4), (12.4, -42.6), (36.0, -6.4), (-36.6, -22.0))):
        o.poe('tb_pinheiro', x, z, i * 67, y=morro.altura(x, z) - 0.05, semente=i % 3, livre='pinheiro plantado na encosta do morro, que e terreno da peca')
    sitio(o, 'nivelado', 49, 14)
    ronda(o, *[(x, 0.08, z) for x, z in ((0, 44), (0, 34), (2, 24), (10, 14), (4, 9), (-6, 8), (-10, 14), (-6, 22))])
    for x, z, w, d, cor, r in ((0, -19, 58, 58, 'RockMid', 1), (0, siloZ, 18, 18, 'ConcreteDark', 1), (-26, 16, 10, 17, 'OliveDark', 0), (27, 14, 13, 15, 'OliveDark', 0), (27, 32, 7, 7, 'ConcreteDark', 0)): o.ponto(None, 'marca', cor, x, 0, z, 0, w, r, d)
    for x in range(-30, 31, 5):
        for z in range(-46, 3, 5):
            if morro.dist(x, z)[0] < 0.97: o.ponto(None, 'tronco', '', x, 0, z, 0, 4)
    o.vistas += [('chegada', (3, 1.8, 50), (0, 6, 0), 18), ('patio', (10, 1.8, 23), (-3, 4, 2), 16), ('portal', (-1.5, 1.8, 13), (0.5, 3.4, 2), 18), ('alto', (46, 32, 46), (0, 4, -8), 18), ('tampa', (13, 14.2, -15), (0, 15, -33), 16), ('silo_cima', (0, 14.0, -23.6), (0.6, -8, -31), 14), ('silo_baixo', (4.6, fundoSilo + 1.7, siloZ + 4.6), (-1.6, 3, siloZ - 3), 13), ('silo_anel', (0, 1.9, -22.4), (0.5, -3.5, -33), 14), ('comando_alto', (6.2, 1.9, -17.6), (15, -3.0, -9), 14), ('corredor', (0, 1.9, -5.6), (0, 1.6, -20), 16), ('canhao', (17.0, 1.8, 41.0), (12.6, 1.4, 36), 20), ('trincheira', (-24.6, 0.5, 32.9), (-10, -0.2, 32.6), 14), ('respiro', (-34, 1.8, -4), (-26, 1.6, -8), 18), ('costas', (30, 16, -58), (0, 10, -30), 18), ('quartel', (-16, 1.8, 24), (-26, 2.4, 16), 18), ('garagem', (15, 1.8, 24), (24, 2.4, 14), 18), ('torre', (20, 1.8, 28), (27, 7, 32), 18)]
    o.termina()


if __name__ == '__main__' and 'bunker_boreal' in args(): bunkerBoreal()
