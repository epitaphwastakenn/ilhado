from LUGAR_tundra_nicolau_kit import *
from OFICINA_gruta import cova_das_salas, confere_cova

mz, P = -33.0, 1.0
coro, sinos = P + 4.2, P + 8.4
claustro = ((-7.2, 14.2, -19.0, -14.7), (-7.2, -3.9, -14.7, -9.7), (-4.9, -3.9, -9.7, -7.5), (-3.9, 3.3, -14.7, -13.5), (10.9, 14.2, -14.7, -4.0), (8.3, 10.9, -8.1, -4.0))
coberto = claustro + ((3.8, 8.3, -8.2, -7.4), (-8.3, 8.3, -7.5, 5.5), (-3.9, 3.9, -13.5, -6.9), (3.3, 10.9, -14.7, -8.1), (-7.5, -4.9, -9.7, -7.5))
dentro_, fora_ = 'nic_dentro', 'nic_escura'


class PisoDaIgreja:
    frente = math.inf

    def __init__(self, c): self.c = c

    def dist(self, x, z):
        p = self.c.volta @ Vector((x, 0, z))
        return (0.0 if any(a - 0.05 < p.x < b + 0.05 and d - 0.05 < p.z < e + 0.05 for a, b, d, e in coberto) else 2.0), 0.0


def planta(o):
    c = o.corpo('igreja', 0, mz, 0, fora=[(P - 0.02, 'castelo'), (None, fora_)], te=0.5, moderno=True, cor_soco='CastleStoneDark')
    s = {}
    op = dict(piso='nic_tabuao', parede=dentro_, teto='WoodDark')
    s['adro'] = c.sala('adro', -5.1, 5.1, 11.7, 15.7, P, ceu=True, piso='laje', fundo=1.6)
    s['nartex'] = c.sala('nartex', -4.6, 4.6, 5.4, 11.2, P, 3.7, **op)
    s['coro'] = c.sala('coro', -4.6, 4.6, 5.4, 11.2, coro, 3.7, **op)
    s['sineira'] = c.sala('sineira', -4.6, 4.6, 5.4, 11.2, sinos, 3.5, cobre=0.3, **op)
    s['nave'] = c.sala('nave', -4.2, 4.2, -7, 5.4, P, 8.4, cobre=0, **op)
    s['ala_o'] = c.sala('ala_o', -7.8, -4.6, -7, 5.0, P, 3.3, cobre=0.2, **op)
    s['ala_l'] = c.sala('ala_l', 4.6, 7.8, -7, 5.0, P, 3.3, cobre=0.2, **op)
    s['capela'] = c.sala('capela', -3.4, 3.4, -13, -7.4, P, 5.4, cobre=0, **op)
    s['sacristia'] = c.sala('sacristia', 3.8, 10.4, -14.2, -8.6, P, 3.0, cobre=0.2, **op)
    s['cripta'] = c.sala('cripta', -3.4, 10.4, -14.2, -8.6, P - 4.2, 3.2, piso='cripta', parede='castelo', teto='CastleStone', cobre=0.4, fundo=1.2)
    s['patamar'] = c.sala('patamar', -7.5, -4.9, -9.7, -7.5, P, ceu=True, piso='laje', fundo=1.6)
    for i, q in enumerate(claustro): s['claustro%d' % i] = c.sala('claustro%d' % i, *q, 0.3, ceu=True, piso='laje', fundo=1.9)
    return c, s


def vaos(c, s):
    c.escada('fora', 'adro', 0, 17.1, 's', 7.0, material='pedra', guarda=None, piso=0.34)
    c.porta('nartex', 'adro', 'n', 0, 2.0, 2.8)
    c.escada('nartex', 'coro', -3.88, 9.9, 's', 1.44, 'U', 'madeira', 'e', 'madeira')
    c.escada('coro', 'sineira', -3.88, 9.9, 's', 1.44, 'U', 'madeira', 'e', 'madeira')
    for l in 'ol':
        for z in (-5.0, -1.0, 3.0): c.abre('nave', 'ala_' + l, l, z, 2.7, 2.9, 'arco')
        for z in (-5.0, 0.0, 3.4): c.janela('ala_' + l, l, z, 1.3, 1.5, 1.1)
        for z in (-4.6, -1.0, 2.6): c.janela('nave', l, z, 1.3, 1.6, 6.3)
    c.porta('ala_o', 'patamar', 's', -6.2, 1.5, 2.6)
    c.escada('fora', 'patamar', -9.2, -8.6, 'l', 1.8, material='pedra', guarda=None)
    c.abre('nave', 'capela', 's', 0, 3.8, 4.6, 'arco')
    c.janela('capela', 'o', -10.2, 1.4, 2.0, 1.4)
    c.janela('capela', 's', -2.4, 0.9, 2.0, 2.2)
    c.janela('capela', 's', 2.4, 0.9, 2.0, 2.2)
    c.porta('capela', 'sacristia', 'l', -10.0, 1.4, 2.6)
    c.janela('sacristia', 's', 5.4, 1.5, 1.4, 1.1)
    c.escada('cripta', 'sacristia', 9.62, -9.8, 's', 1.5, 'U', 'pedra', 'd', 'madeira')
    for x in (-3.0, 3.0): c.janela('nartex', 'n', x, 1.1, 1.7, 0.9)
    for x in (-2.8, 0, 2.8): c.janela('coro', 'n', x, 1.2, 1.7, 0.9)
    for y in ('coro',):
        for l in 'ol': c.janela(y, l, 9.6, 1.2, 1.6, 0.9)
    for x in (-2.7, 0.5, 3.1): c.janela('sineira', 'n', x, 1.7, 2.1, 1.05, 'vazia', coluna=False)
    for l in 'ol':
        for z in (7.0, 9.7): c.janela('sineira', l, z, 1.6, 2.1, 1.05, 'vazia', coluna=False)


def casca(o, c):
    c.solido(3.8, 8.28, -8.2, -7.4, -1.6, P + 2.9, 'RootDark', fora=True)
    c.soco(-4.6, 4.6, 5.4, 11.2, y1=P + 0.1)
    c.soco(-7.8, 7.8, -7, 5.0, y1=P + 0.1)
    c.soco(-3.4, 3.4, -13, -7.4, y1=P + 0.1)
    c.soco(3.8, 10.4, -14.2, -8.6, y1=P + 0.1)
    teto(c, -4.2, 4.2, -7, 4.9, P + 8.4, 5.4, 'z', 'nic_escama', 0.8, tesouras=2.9, abas=(True, False), oitoes=fora_, cor='RootDark')
    teto(c, -3.4, 3.4, -13, -7.4, P + 5.4, 3.9, 'z', 'nic_escama', 0.7, tesouras=2.6, abas=(True, False), oitoes=fora_, cor='RootDark')
    teto(c, 3.8, 10.4, -14.2, -8.6, P + 3.2, 2.2, 'x', 'nic_escama', 0.55, abas=(False, True), oitoes=fora_, cor='RootDark')
    alto, baixo = P + 5.7, P + 3.3

    def abas_(b):
        agua(b, (-9.1, baixo, -8.2), (-9.1, baixo, 5.5), (-4.66, alto, 5.5), (-4.66, alto, -8.2), 'nic_escama', seed=3)
        agua(b, (9.1, baixo, 5.5), (9.1, baixo, -8.2), (4.66, alto, -8.2), (4.66, alto, 5.5), 'nic_escama', seed=4)
        for s in (-1, 1): empena(b, [(s * 4.6, P + 3.4), (s * 8.3, P + 3.4), (s * 8.3, P + 3.5), (s * 4.6, alto - 0.17)], -7.5, -7.1)
        for s in (-1, 1): empena(b, [(s * 5.0, P + 3.4), (s * 8.3, P + 3.4), (s * 8.3, P + 3.5), (s * 5.0, alto - 0.5)], 5.02, 5.45)
    depois(c, abas_)
    beirais(c, -4.6, 4.6, 5.4, 11.2, coro - 0.05, 1.3, 1.45, 'nlo', comeca=0.64, vao=3.45)
    beirais(c, -4.6, 4.6, 5.4, 11.2, sinos + 0.45, 1.25, 1.6, 'nlo')
    beirais(c, -4.6, 4.6, 5.4, 11.2, sinos + 4.6, 1.05, 1.1, 'nslo', entra=2.1, sobe=1.75)
    depois(c, torrinha)
    depois(c, portico)
    for y, abre_ in ((coro - 1.64, 3.1), (sinos - 1.2, 0)):
        for l in (-1, 1):
            lado = [(l * 6.35, y, 5.7), (l * 6.35, y, 8.1), (l * 6.35, y, 10.5), (l * 6.35, y, 12.92), (l * 4.6, y, 12.92), (l * max(abre_, 2.3), y, 12.92)] + ([] if abre_ else [(0, y, 12.92)])
            depois(c, lambda b, q=lado: cordao(b, q, 0.14))
    depois(c, lambda b: [b.marca('luz', 'TorchGlow', x, y, 15.6, 0, 15, 3.0, 1.5) for x, y in ((-5.4, 5.4), (5.4, 5.4), (0, 9.8))])
    for x, z, yaw, s, i in ((-6.0, 12.6, -45, 0.85, 0), (6.0, 12.6, 45, 0.85, 0)): bicho_de_cumeeira(c, x, sinos + 3.45, z, yaw, s, i)
    bicho_de_cumeeira(c, 0, P + 13.75, -8.25, 180, 1.15, 1)
    bicho_de_cumeeira(c, 0, P + 9.25, -14.15, 180, 0.95, 1)


def torrinha(b):
    y, z = sinos + 6.2, 8.3
    cz0, cz1 = z - 1.4, z + 1.4
    b.k.tijolo(-3.1, y - 1.4, cz0, 3.1, y + 2.85, cz1, 'RootDark', sem='b')
    b.solido(-3.1, y - 1.4, cz0, 3.1, y + 2.85, cz1)
    for x in (-3.02, -1.0, 1.0, 3.02):
        for zz in (cz0, cz1): b.k.tijolo(x - 0.1, y - 1.0, zz - 0.07, x + 0.1, y + 2.2, zz + 0.07, 'WoodDark')
    for zz, g in ((cz1, 0), (cz0, 180)):
        for x in (-2.0, 0, 2.0):
            with b.frame(x, y + 1.0, zz, g):
                with fm.dentro(b) as p:
                    p.aneis([[(u, v, w) for u, v in ((-0.42, -0.62), (0.42, -0.62), (0.42, 0.4), (0, 0.75), (-0.42, 0.4))] for w in (0.0, 0.07)], 'WoodDark')
                    p.aneis([[(u * 0.74, v * 0.8 + 0.02, w) for u, v in ((-0.42, -0.62), (0.42, -0.62), (0.42, 0.4), (0, 0.75), (-0.42, 0.4))] for w in (0.06, 0.085)], 'TorchGlow', em='g')
                    ripa(p, (0, -0.5, 0.1), (0, 0.6, 0.1), 0.05, 0.03, 'WoodDark')
                    ripa(p, (-0.32, 0.0, 0.1), (0.32, 0.0, 0.1), 0.05, 0.03, 'WoodDark')
    fora_, topo = [(-4.0, cz0 - 0.95), (4.0, cz0 - 0.95), (4.0, cz1 + 0.95), (-4.0, cz1 + 0.95)], y + 7.6
    meio = [(-0.7, z - 0.32), (0.7, z - 0.32), (0.7, z + 0.32), (-0.7, z + 0.32)]
    for i, j in ((1, 0), (2, 1), (3, 2), (0, 3)): agua(b, (fora_[i][0], y + 1.75, fora_[i][1]), (fora_[j][0], y + 1.75, fora_[j][1]), (meio[j][0], topo - 1.2, meio[j][1]), (meio[i][0], topo - 1.2, meio[i][1]), 'nic_escama', seed=20 + i)
    with fm.dentro(b) as p:
        p.aneis([[(x * k, yy, z + w * k) for x, w in ((-0.78, -0.4), (0.78, -0.4), (0.78, 0.4), (-0.78, 0.4))] for k, yy in ((1.0, topo - 1.4), (1.0, topo - 0.75), (1.35, topo - 0.75), (1.3, topo - 0.62), (0.5, topo + 0.5), (0.1, topo + 1.9))], 'BarkDark')
        tor(p, [(0.05, topo + 1.7), (0.05, topo + 2.3), (0.2, topo + 2.45), (0.24, topo + 2.62), (0.16, topo + 2.8), (0.04, topo + 2.9), (0.03, topo + 3.5), (0.005, topo + 3.9)], 'AgedGold', 12, (0, 0, z))
        for a in range(0, 360, 45):
            u, v = math.cos(math.radians(a)), math.sin(math.radians(a))
            p.cano([(u * 0.04, topo + 3.35 + v * 0.04, z), (u * (0.34 if a % 90 == 0 else 0.22), topo + 3.35 + v * (0.34 if a % 90 == 0 else 0.22), z)], [0.03, 0.008], 'AgedGold', 6)


def portico(b):
    z0, z1 = 11.7, 14.2
    y = P + 3.25
    for x in (-1.75, 1.75):
        with fm.dentro(b) as p:
            tor(p, [(0.2, P), (0.22, P + 0.18), (0.15, P + 0.3), (0.13, y - 0.35), (0.2, y - 0.16), (0.2, y - 0.02)], 'WoodDark', 12, (x, 0, z1 - 0.4))
            for h in range(4): aro(p, (x, P + 0.8 + h * 0.5, z1 - 0.4), 0.145, 0.03, ('AgedGold', 'HullRed')[h % 2], 'y', 12, 5)
        b.solido(x - 0.17, P, z1 - 0.57, x + 0.17, y, z1 - 0.23)
        b.k.tijolo(x - 0.12, y - 0.05, z0 - 0.02, x + 0.12, y + 0.15, z1 + 0.1, 'WoodDark')
    b.k.tijolo(-2.0, y - 0.05, z1 - 0.53, 2.0, y + 0.15, z1 - 0.27, 'WoodDark')
    for s in (1, -1):
        q = [(2.45, y - 0.12, z1 + 0.35), (2.45, y - 0.12, z0), (0, y + 1.95, z0), (0, y + 1.95, z1 + 0.35)] if s > 0 else [(-2.45, y - 0.12, z0), (-2.45, y - 0.12, z1 + 0.35), (0, y + 1.95, z1 + 0.35), (0, y + 1.95, z0)]
        agua(b, *q, 'nic_escama', seed=31 + s)
    empena(b, [(-1.95, y + 0.14), (1.95, y + 0.14), (0, y + 1.76)], z1 - 0.48, z1 - 0.32, 'TimberRedDark')
    with b.frame(0, y + 0.62, z1 - 0.32):
        with fm.dentro(b) as p:
            for a in range(8): p.cano([(math.cos(a * math.pi / 4) * 0.1, math.sin(a * math.pi / 4) * 0.1, 0.01), (math.cos(a * math.pi / 4) * 0.36, math.sin(a * math.pi / 4) * 0.36, 0.01)], [0.045, 0.01], 'AgedGold', 6)
            bolha(p, (0, 0, 0.01), (0.12, 0.12, 0.05), 'Gold', 12, 6)
    with b.frame(0, y + 1.75, z1 + 0.42, 0, 0, 0, 0.62): desenha(b, 'nic_cabeca', 0, 0, 0, 0, 0)
    for x in (-1.75, 1.75): desenha(b, 'lanterna_parede', x, P + 1.75, z1 - 0.26, 0)
    b.marca('luz', 'TorchGlow', 0, P + 2.6, z1 - 0.9, 0, 11, 2.4, 1.5)


def moveis(o, c, s):
    n = s['nave']
    for z in (3.4, 1.9, 0.4, -1.1, -2.6):
        for x in (-1.84, 1.84): n.poe('banco_capela', x, z, 180)
    for z in (2.6, -0.8): n.poe('tapete_corredor', 0, z)
    for z in (2.0, -4.0): n.viga_lustre('lustre_ferro', 0, z, 5.4, eixo='x', alcance=15, forca=3.6)
    for l in 'ol':
        for z in (-3.0, 1.0): n.encosta('lanterna_parede', l, z, y=2.1, alcance=7, forca=1.2)
    for l in 'ol':
        for z in (-3.0, 1.0): n.encosta('tapecaria_b', l, z, y=3.5)
    n.poe('leitoril', -2.6, -5.4, 20)
    n.saque(2.2, -5.4, 'General')
    n.posto(0.3, -4.6, 0, 'guarda')
    k = s['capela']
    k.encosta('nic_retabulo', 's', 0)
    for x in (-2.5, 2.5): k.poe('castical_alto', x, -11.0, alcance=5, forca=0.8)
    k.poe('tapete_grande', 0, -9.6, 90)
    k.encosta('arca', 'o', -8.4)
    a = s['ala_o']
    a.encosta('comoda', 'o', -2.6)
    o.sobre(o.itens[-1], 'vela_mesa', 0, 0)
    a.encosta('banco', 'o', 1.6)
    a.teto('lanterna_teto', -6.2, -1.0, alcance=9, forca=2.0)
    a.saque(-6.9, 4.2, 'General')
    a = s['ala_l']
    a.encosta('estante_livros', 'n', 6.2)
    a.encosta('velas_grupo', 'l', -2.6)
    a.encosta('banco', 'l', 1.6)
    a.encosta('arca', 's', 6.2)
    a.teto('lanterna_teto', 6.2, -1.0, alcance=9, forca=2.0)
    a.saque(5.6, -5.4, 'Clothing')
    x = s['nartex']
    x.encosta('cabide', 'l', 10.6)
    x.encosta('banco', 'l', 8.2)
    x.encosta('nic_mural', 'l', 6.4, y=1.3, semente=0)
    x.poe('tapete_redondo', 1.4, 8.4)
    x.teto('lanterna_teto', 0.2, 8.4, alcance=12, forca=2.6)
    x.saque(3.9, 6.0, 'Clothing')
    q = s['coro']
    c.guardas.append(('madeira', [[(-4.17, coro, 5.46), (4.17, coro, 5.46)]]))
    for u in (-1.3, 2.7): c.solido(u - 0.15, u + 0.15, 5.42, 5.72, P, P + 3.7, 'WoodDark')
    q.poe('leitoril', 1.4, 7.4, 180)
    q.encosta('banco', 'l', 9.4)
    q.poe('nic_soldado', 3.9, 6.0, -60, semente=0)
    q.encosta('arca', 'n', 1.4)
    q.teto('lanterna_teto', 1.6, 8.6, alcance=9, forca=2.2)
    q.saque(2.8, 9.4, 'Office')
    t = s['sineira']
    t.teto('nic_sino', 1.9, 8.3, 0)
    t.poe('caixote', 3.9, 10.6)
    t.luz(1.9, 2.9, 9.9, 'TorchGlow', 12, 2.4)
    t.encosta('lanterna_parede', 's', 3.6, y=2.1, alcance=8, forca=1.8)
    t.saque(3.6, 6.4, 'Armory')
    t.posto(1.6, 10.4, 0, 'guarda')
    r = s['sacristia']
    r.encosta('armario', 'n', 5.0)
    r.encosta('comoda', 'o', -12.2)
    o.sobre(o.itens[-1], 'lampiao', -0.2, 0)
    m = r.poe('mesa_pequena', 5.4, -13.2)
    o.sobre(m, 'livro_aberto', 0, 0)
    r.teto('lanterna_teto', 5.6, -11.0, alcance=9, forca=2.2)
    r.saque(6.2, -11.4, 'Clothing')
    g = s['cripta']
    for u in (-1.6, 1.6): g.poe('sarcofago', u, -12.9, 0)
    g.encosta('nicho_ossos', 'o', -11.4, y=0.6)
    g.encosta('nicho_ossos', 'n', -1.6, y=0.6)
    g.encosta('nicho_ossos', 'n', 1.4, y=0.6)
    g.poe('velas_grupo', 0, -13.7)
    for u in (0.0, 4.6): g.encosta('tocha_parede', 'n' if u else 's', u, y=1.6)
    g.luz(3.0, 2.6, -11.4, 'TorchGlow', 9, 1.8)
    for u in (3.4,): c.solido(u - 0.28, u + 0.28, -11.7, -11.1, P - 4.2, P - 0.9, 'CastleStone')
    g.caixa_saque('nobre', 's', 4.9)
    g.posto(2.0, -10.2, -90, 'guarda')
    g.poe('nic_cavalo_balanco', 0.0, -10.4, 150, semente=2)
    g.encosta('nic_urso', 'n', 5.6, semente=0)
    g.poe('castical_alto', -2.9, -9.2, alcance=6, forca=1.2)
    g.saque(5.6, -10.6, 'General')
    for u in (-3.9, 3.9): s['adro'].poe('nic_lampiao', u, 13.8, 0)
    s['adro'].posto(2.8, 12.8, 0, 'guarda')


def igreja_(o):
    c, s = planta(o)
    vaos(c, s)
    casca(o, c)
    moveis(o, c, s)
    cova_das_salas(o, c, -20.0, 1.0)
    confere_cova(o, PisoDaIgreja(c), meio=(3.5, mz - 9.0))
    q = s['claustro0']
    for x in (-6.5, 13.5): q.poe('nic_lampiao', x, -18.3, 0 if x < 0 else -90)
    q.poe('banco_jardim', 1.0, -18.4, 0)
    q.poe('nic_lenha', 8.0, -15.15, 180, semente=0)
    o.depois.append(lambda: lombada(bloco('verde_claustro'), [(x, 0.3, mz - 18.85) for x in (-5.4, -4.2, -3.0, -1.8, -0.9)], 0.5, 0.3, 4, abas=0.05))
    o.ponto(None, 'seco', 'cripta', 3.5, -6, mz - 11.4, 0, 16, 7, 8)
    return c, s
