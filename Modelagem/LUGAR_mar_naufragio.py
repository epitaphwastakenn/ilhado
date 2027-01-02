from LUGAR_mar_kit import *
from LUGAR_navio_pecas import conteiner, cabeco, ancora, corrente_ferro

nomeNavio = 'BOA HORA'
quilha, borda = -1.3, 7.5
secao = ((1.0, 1.0), (1.0, 0.86), (1.0, 0.7), (0.995, 0.54), (0.985, 0.4), (0.96, 0.27), (0.88, 0.14), (0.7, 0.05), (0.36, 0.0))
perfil = [(s * fx, fy) for s, lista in ((1, secao), (-1, secao[::-1])) for fx, fy in lista]


def cor_do_casco(pts, rng):
    def cor(i, j):
        y = pts[i][j][1]
        if rng[(i * 7 + j * 3) % len(rng)] < 0.13: return 'Rust'
        return 'HullRed' if y < 2.6 else 'EyeWhite' if y < 3.0 else 'AquaDeep' if y < 6.9 else 'Airliner'
    return cor


def pedra(b, x, y, z, r, alto=1.0, semente=1, cor='RockMid'):
    bola(b.k, (x, y, z), r, cor, 2, 0.16, semente, (1, alto, 0.85))
    b.casco([(x + math.sin(a) * r * k, y + h * r * alto, z + math.cos(a) * r * 0.85 * k) for a in [math.tau * j / 8 for j in range(8)] for k, h in ((0.85, -0.5), (0.9, 0.1), (0.5, 0.8))])


def cintas(b, grade, linhas, estacoes, falta, h=0.05):
    n, m = len(grade), len(grade[0])
    fora_ = lambda i, j: (Vector((grade[i][j][0], (grade[i][j][1] - 3.2) * 0.35, 0))).normalized()
    for j in linhas:
        for i in range(2, n - 2):
            if falta(i, j) or falta(i, j - 1): continue
            a, c = Vector(grade[i][j]), Vector(grade[i + 1][j])
            f = fora_(i, j)
            b.k.rings([[tuple(p - f * 0.06 + Vector((0, 0.11, 0))), tuple(p + f * h + Vector((0, 0.08, 0))), tuple(p + f * h - Vector((0, 0.08, 0))), tuple(p - f * 0.06 - Vector((0, 0.11, 0)))] for p in (a, c)], 'Rust' if (i + j) % 5 == 0 else 'SteelGrayDark', (True, True))
            rebites(b, [a + f * (h + 0.005), c + f * (h + 0.005)], [f], 'SteelGrayLight', 0.045, 0.42)
    for i in estacoes:
        for j in range(1, m - 2):
            if j in (7, 8, 9) or falta(i, j) or falta(i - 1, j): continue
            a, c = Vector(grade[i][j]), Vector(grade[i][j + 1])
            f = fora_(i, j)
            rebites(b, [a + f * 0.01, c + f * 0.01], [f], 'SteelGrayDark', 0.05, 0.38)


def casco_popa(b):
    rng = random.Random(4)
    zs = [3.4 + i * 1.3 for i in range(23)] + [33.0, 34.0, 34.8, 35.4, 35.8]
    largura = lambda z: (7.05 - 2.2 * suave(27, 34.5, z)) * math.sqrt(max(0.004, 1 - max(0, (z - 32.5) / 3.35) ** 2.4))
    pe = lambda z: quilha + 5.4 * suave(28.5, 36.2, z)
    grade = []
    for i, z in enumerate(zs):
        linha = []
        for j, (fx, fy) in enumerate(perfil):
            dz = (rng.uniform(-0.7, 0.9) if i < 2 else 0) + (1.1 * (1 - fy) if i == 0 else 0)
            linha.append((largura(z) * fx, pe(z) + (borda + 0.9 * suave(28, 36, z) - pe(z)) * fy, z + dz + 0.9 * fy * suave(31, 36, z)))
        grade.append(linha)
    sorte = [rng.random() for _ in range(211)]
    falta = lambda i, j: i == 0 and sorte[j * 3] < 0.45 or i == 1 and sorte[j * 3] < 0.2
    casca(b, grade, 0.2, cor_do_casco(grade, sorte), lambda i, j: 'Rust' if sorte[(i * 5 + j) % 211] < 0.5 else 'SteelGrayDark', lambda i, j: not falta(i, j), eixo=lambda i, j: (0, 3.5, zs[i]), petala=0.9)
    b.k.pol([tuple(q) for q in grade[-1]][::-1], 'Rust')
    b.k.pol([tuple(Vector(q) - Vector((0, 0, 0.2))) for q in grade[-1]], 'Rust')
    cintas(b, grade, (2, 4, 13, 15), (4, 8, 12, 16, 20), falta)
    for z in (4.6, 5.9):
        for s in (1, -1):
            pts = [(s * fx * 6.72, quilha + 0.3 + (borda - quilha - 0.5) * fy, z) for fx, fy in secao]
            for a, c in zip(pts, pts[1:] + [(0, pts[-1][1], z)]): b.k.tube(a, c, 0.11, 0.11, 8, 'Rust', (True, True))
    with b.frame(0, 2.1, 35.2):
        b.k.tube((0, 0, -4.5), (0, 0, 1.0), 0.26, 0.24, 14, 'SteelGrayDark', (True, True))
        bola(b.k, (0, 0, 0.95), 0.45, 'BrassDark', 2, liso=True)
        for q in range(4):
            with b.frame(0, 0, 0.9, 0, 0, q * 90 + 20): b.k.rings([[(-w, r, 0.16 * t), (-w * 0.4, r + 0.02, 0.16 * t * 0.4 + 0.05), (w, r, -0.16 * t), (w * 0.4, r - 0.02, -0.16 * t * 0.4 - 0.05)] for r, w, t in ((0.3, 0.14, 1.3), (0.6, 0.3, 1.15), (0.95, 0.44, 1), (1.3, 0.48, 0.8), (1.6, 0.36, 0.6), (1.78, 0.14, 0.5))], 'Brass' if q else 'BrassDark', (True, True), True)
    for x0, y0, z0, x1, y1, z1 in ((-0.14, -0.6, 36.5, 0.14, 4.4, 38.1), (-0.1, 3.5, 35.4, 0.1, 4.2, 36.6)): b.k.tijolo(x0, y0, z0, x1, y1, z1, 'HullRed')
    b.solido(-0.14, -0.6, 36.5, 0.14, 4.4, 38.1)
    for s in (1, -1): escrita(b, nomeNavio, s * 7.1, 5.9, 22, 90 * s, 1.0, 'EyeWhite', 'k')
    for i in range(7):
        x = -4.3 + i * 1.43
        b.k.rings([[(x - 0.5, 6.1, 6.3), (x + 0.5, 6.1, 6.3), (x + 0.5, 6.35, 6.3), (x - 0.5, 6.35, 6.3)], [(x - 0.42, 5.9 - 0.1 * (i % 3), 5.5), (x + 0.42, 5.9, 5.5), (x + 0.42, 6.05, 5.45), (x - 0.42, 6.05 - 0.1 * (i % 3), 5.45)], [(x - 0.12, 5.3 - 0.35 * (i % 3), 4.9), (x + 0.1, 5.2 - 0.35 * (i % 3), 4.9), (x + 0.1, 5.24 - 0.35 * (i % 3), 4.84), (x - 0.12, 5.34 - 0.35 * (i % 3), 4.84)]], 'Rust' if i % 2 else 'MetalPlateDark', (True, True))


def guindaste_caido(b):
    b.k.rings([[(4.7 + math.sin(math.tau * j / 16) * r_, h, 9.2 + math.cos(math.tau * j / 16) * r_) for j in range(16)] for r_, h in ((0.95, 6.5), (0.95, 6.75), (0.7, 6.85), (0.66, 7.9), (0.8, 8.0), (0.8, 8.15))], lambda i, j: 'Hazard' if i == 3 else 'BlossomYellowDark', (True, True), True)
    b.solido(4.0, 6.5, 8.5, 5.4, 8.1, 9.9)
    with b.frame(6.0, 8.1, 8.5, 118, 8, 24):
        b.k.tijolo(-1.1, -0.15, -1.3, 1.1, 0.12, 1.1, 'SteelGrayDark')
        b.k.tijolo(-1.0, 0.12, -1.3, 1.0, 1.1, -0.45, 'SteelGrayDark')
        b.k.tijolo(-1.05, 0.12, -0.2, -0.05, 1.75, 1.05, 'BlossomYellowDark')
        b.v.tijolo(-0.95, 0.75, 1.05, -0.15, 1.6, 1.08, 'Glass')
        b.solido(-1.1, -0.15, -1.3, 1.1, 1.3, 1.1)
    trelica(b, (6.8, 8.4, 7.9), (13.4, 5.6, 2.2), 0.95, 7, 'BlossomYellowDark', 0.075)
    trelica(b, (13.4, 5.6, 2.2), (22.5, 0.35, -3.6), 0.8, 9, 'BlossomYellowDark', 0.07)
    varre(b, [(22.5, 0.6, -3.6), (23.6, 0.25, -3.0), (24.6, 0.1, -3.9), (24.0, 0.08, -5.2), (22.6, 0.08, -5.8)], 5 * [0.035], 'MetalDark', 7)
    varre(b, [(22.6, 0.1, -5.8), (22.1, 0.16, -6.1), (21.8, 0.16, -5.75), (22.0, 0.16, -5.4), (22.35, 0.16, -5.35)], [0.12, 0.13, 0.13, 0.11, 0.04], 'Hazard', 9)


def casco_proa(b, o):
    rng = random.Random(9)
    zs = [-i * 1.35 for i in range(20)] + [-26.4, -27.4, -28.3, -29.0, -29.5, -29.8]
    largura = lambda z: 0.14 + 6.9 * max(0.0, 1 - max(0.0, min(1.0, (-z - 12) / 17.85)) ** 2.1) ** 0.8
    grade = []
    for i, z in enumerate(zs):
        linha = []
        bico = suave(12, 29.5, -z)
        for j, (fx, fy) in enumerate(perfil):
            dz = (rng.uniform(-1.0, 0.8) if i < 2 else 0) + (-1.2 * (1 - fy) if i == 0 else 0)
            f = fx * (1 - bico * 0.72 * (1 - fy) ** 0.9) * (1 + 0.12 * bico * fy)
            y = quilha + 0.5 * bico + (borda + 1.9 * bico - quilha - 0.5 * bico) * fy
            linha.append((largura(z) * f, y, z + dz + 1.6 * bico * (1 - fy) - 2.6 * bico * fy ** 1.3))
        grade.append(linha)
    sorte = [rng.random() for _ in range(197)]
    rombo = lambda i, j: 8 <= i <= 12 and 2 <= j <= 5 and not (i in (8, 12) and j in (2, 5))
    falta = lambda i, j: rombo(i, j) or i == 0 and sorte[j * 3] < 0.5 or i == 1 and sorte[j * 3] < 0.2
    casca(b, grade, 0.2, cor_do_casco(grade, sorte), lambda i, j: 'Rust' if sorte[(i * 5 + j) % 197] < 0.45 else 'MetalPlateDark', lambda i, j: not falta(i, j), eixo=lambda i, j: (0, 3.5, zs[i]), petala=1.15)
    cintas(b, grade, (2, 4, 13, 15), (4, 7, 14, 17, 20), falta)
    varre(b, [tuple(Vector(grade[-1][8]) + Vector((0, 0, 0))), tuple((Vector(grade[-1][4]) + Vector(grade[-1][13])) / 2), tuple((Vector(grade[-1][1]) + Vector(grade[-1][16])) / 2), tuple((Vector(grade[-1][0]) + Vector(grade[-1][17])) / 2 + Vector((0, 0.15, 0)))], [0.2, 0.19, 0.18, 0.2], 'HullRed', 10)
    for z in (-2.2, -3.6, -7.2, -10.0, -17.4):
        for s in (1, -1):
            pts = [(s * fx * (largura(z) - 0.33), quilha + 0.35 + (borda - quilha - 1.3) * fy, z) for fx, fy in secao]
            for a, c in zip(pts, pts[1:] + [(0, pts[-1][1], z)]): b.k.tube(a, c, 0.1, 0.1, 8, 'Rust', (True, True))

    def placa(x0, x1, z0, z1, y=6.3, cor='PlankDark'):
        b.k.tijolo(x0, y, z0, x1, y + 0.26, z1, cor)
        b.solido(x0, y, z0, x1, y + 0.26, z1)
    placa(-6.75, -3.1, -14.2, -2.4)
    placa(3.1, 6.75, -14.2, -2.4)
    placa(-3.1, 3.1, -8.6, -7.2)
    placa(-3.1, 3.1, -14.2, -13.2)
    for i in range(12):
        z0, z1 = -14.2 - i * 1.25, -15.45 - i * 1.25
        w0, w1 = max(0.1, largura(z0) - 0.3), max(0.1, largura(z1) - 0.3)
        q = [(-w0, z0), (w0, z0), (w1, z1), (-w1, z1)]
        b.k.pol([(x, 6.56, z) for x, z in q], 'PlankLight' if i % 3 else 'PlankDark')
        b.k.pol([(x, 6.3, z) for x, z in q[::-1]], 'Rust')
        b.casco([(x, y, z) for x, z in q for y in (6.3, 6.56)])
    b.k.quad((-6.7, 6.3, -14.2), (-6.7, 6.56, -14.2), (6.7, 6.56, -14.2), (6.7, 6.3, -14.2), 'PlankDark')
    for z0, z1 in ((-7.2, -2.4), (-13.2, -8.6)):
        for q in ((-3.1, -2.85, z0, z1), (2.85, 3.1, z0, z1), (-2.85, 2.85, z0, z0 + 0.25), (-2.85, 2.85, z1 - 0.25, z1)):
            b.k.tijolo(q[0], 6.5, q[2], q[1], 7.1, q[3], 'Hazard' if z0 > -8 else 'HullRed')
            b.solido(q[0], 6.5, q[2], q[1], 7.1, q[3])
    b.k.tube((0, 6.5, -16.8), (0, 12.4, -16.8), 0.24, 0.17, 12, 'BlossomYellowDark', (True, True))
    b.solido(-0.24, 6.5, -17.04, 0.24, 12.4, -16.56)
    for s in (1, -1):
        b.k.tube((0, 7.3, -16.6), (s * 2.1, 11.4, -9.5), 0.13, 0.09, 10, 'BlossomYellowDark', (True, True))
        b.k.tube((0, 12.1, -16.8), (s * 2.1, 11.4, -9.5), 0.03, 0.03, 6, 'SteelGrayDark', (True, True))
        b.k.tube((s * 2.1, 11.4, -9.5), (s * 2.1, 6.9, -9.5), 0.03, 0.03, 6, 'SteelGrayDark', (True, True))
    for s in (1, -1):
        b.k.tijolo(min(s * 6.9, s * 7.16), 4.8, -8.9, max(s * 6.9, s * 7.16), 6.0, -2.6, 'DeepBlue')
        escrita(b, nomeNavio, s * 7.17, 5.4, -5.75, 90 * s, 0.85, 'EyeWhite', 'k', placa=(6.0, 1.1))
    for s in (1, -1): cabeco(b, s * 2.2, 6.56, -20.5)
    for s in (1, -1):
        b.k.tube((s * (largura(-22) * 0.9 - 0.5), 5.2, -22.6), (s * (largura(-22) + 0.12), 5.1, -22.9), 0.34, 0.38, 14, 'SteelGrayDark', (True, True))
        with b.frame(s * (largura(-22) + 0.38), 4.9, -22.9, 90 * s, 8):
            varre(b, [(0, 0.3, 0), (0, -1.7, 0)], [0.11, 0.14], 'Rust', 9)
            varre(b, [(math.sin(a) * 0.95, -0.85 - math.cos(a) * 0.9, 0.04) for a in [math.radians(-70 + 140 * q / 8) for q in range(9)]], lambda u: 0.06 + 0.1 * math.sin(math.pi * u), 'Rust', 9)


def naufragio():
    o = Obra('naufragio', 'MAR/', 'Naufrágio do Boa Hora')
    fundo_do_mar(o, 20.0, 62)
    o.alcance = 62
    c = o.corpo('popa', 0, 0, 0, fora=[(6.45, 'nau_maquinas'), (None, 'casco_branco')], te=0.45, moderno=True)
    maq = dict(piso='chapa_piso', parede='nau_maquinas', teto='SteelGrayDark', escuro=True)
    por = dict(piso='porao_piso', parede='nau_porao', teto='SteelGrayDark', escuro=True)
    cab = dict(teto='Airliner', escuro=True)
    carga = c.sala('carga_re', -5.6, 5.6, 6.4, 14.4, 0.8, 5.2, **por)
    m = c.sala('maquinas', -5.6, 5.6, 14.8, 29, 0.8, 5.2, **maq)
    ref = c.sala('refeitorio', -5, 5, 14, 22, 6.5, 3.0, piso='linoleo_azul', parede='nau_celeste', **cab)
    alo = c.sala('alojamento', -5, 5, 22.4, 30, 6.5, 3.0, piso='linoleo_claro', parede='nau_menta', **cab)
    rad = c.sala('radio', -5, 5, 14, 22, 10.0, 3.0, piso='linoleo_verde', parede='nau_creme', **cab)
    cap = c.sala('capitao', -5, 5, 22.4, 30, 10.0, 3.0, piso='parquete', parede='nau_lambri', **cab)
    pon = c.sala('ponte', -5, 5, 14, 22, 13.5, 2.9, cobre=0.4, piso='parquete', parede='nau_creme', **cab)
    for nome, q in (('conves_re', (-6.75, 6.75, 6.2, 13.55)), ('bordo_l', (5.45, 6.75, 13.55, 30.45)), ('bordo_o', (-6.75, -5.45, 13.55, 30.45))): c.sala(nome, *q, 6.5, ceu=True, piso='conves')
    c.sala('tombadilho', -4.7, 4.7, 30.45, 33.6, 6.5, ceu=True, piso='conves')
    c.sala('teto_re', -5.4, 5.4, 22.5, 30.4, 13.5, ceu=True, piso='conves')
    for y_, z1_ in ((10.0, 30), (13.5, 30), (16.4, 22)): c.friso(-5, 5, 14, z1_, y_)
    c.abre('carga_re', 'fora', 's', 0, 9.4, 4.7, 'vao')
    c.abre('carga_re', 'maquinas', 'n', -2.6, 2.4, 3.0, 'vao')
    c.solido(-5.2, 5.2, 4.4, 5.95, -1.2, 0.66, 'Rust', fora=True)
    c.vazio(-3.0, 3.0, 7.6, 12.4, 5.9, 6.6, c.salas['carga_re'])
    c.vazio(2.2, 4.8, 23.2, 26.0, 5.9, 6.6, c.salas['maquinas'])
    c.vazio(-4.8, -2.2, 26.6, 29.2, 9.4, 10.1, c.salas['alojamento'])
    c.vazio(2.2, 4.8, 17.4, 20.0, 9.4, 10.1, c.salas['refeitorio'])
    c.vazio(-4.8, -2.2, 17.4, 20.0, 12.9, 13.6, c.salas['radio'])
    c.porta('refeitorio', 'conves_re', 's', 0, 2.2, 2.6, folha=False)
    c.porta('refeitorio', 'alojamento', 'n', 0, 1.8, 2.5, folha=False)
    c.porta('alojamento', 'tombadilho', 'n', 2.0, 1.8, 2.5, folha=False)
    for sala, lado, us in (('refeitorio', 'l', (16, 20)), ('refeitorio', 'o', (16, 20)), ('alojamento', 'l', (26.5,)), ('alojamento', 'o', (27.4,)), ('radio', 'l', (16,)), ('radio', 'o', (20,))):
        for u in us: c.janela(sala, lado, u, 1.6, 1.4, 1.0, 'vazia')
    c.janela('capitao', 'n', 1.8, 3.2, 1.7, 0.95)
    for u in (-3.2, 0, 3.2): c.janela('ponte', 's', u, 2.6, 1.6, 0.95, 'vazia')
    for l in 'lo':
        for u in (16, 20): c.janela('ponte', l, u, 2.6, 1.6, 0.95, 'vazia')
    for x, y, z in ((-4.6, 7.5, 24.2), (4.6, 7.5, 28.3), (3.9, 10.5, 29.2)): o.excecao('CAMA', x, y, z, 1.6, 'camarote submerso: chega-se nadando pelo alcapao, nao andando')
    bolsa_de_ar(o, 'maquinas', -5.5, 1.85, 14.9, 28.9, 4.35, 6.0)
    c.solido(1.85, 2.0, 14.8, 29, 3.9, 6.0, 'Rust')
    bolsa_de_ar(o, 'capitao', -4.95, 4.95, 22.45, 29.95, 11.05, 13.0)
    m.poe('motor_navio', 0.6, 20.4, 90)
    m.encosta('painel_valvulas', 'o', 19.5)
    m.encosta('painel_valvulas', 'o', 23.5)
    m.encosta('bancada_oficina', 'l', 17.2)
    m.caixa_saque('ferramentas', 'n', 1.4)
    m.caixa_saque('tesouro', 'o', 27)
    m.saque(4.2, 27.6, 'Garage')
    m.luz(0, 4.6, 26, 'TorchGlow', 11, 2.0)
    m.luz(0, 4.6, 17, 'HotSpark', 10, 1.6)
    ref.encosta('geladeira', 'n', -4)
    ref.encosta('fogao_industrial', 'n', 3.3)
    ref.poe('mesa_refeitorio', -2.3, 17.6, 90)
    ref.saque(-3.9, 15, 'Kitchen')
    ref.saque(1.2, 20.9, 'Kitchen')
    for u in (23.6, 26.2): alo.encosta('beliche_navio', 'o' if u < 25 else 'l', 24.2 if u < 25 else 28.3)
    alo.encosta('armario_tripulante', 'n', -1.0)
    alo.caixa_saque('roupas', 'n', -3.6)
    alo.saque(0.4, 27, 'Clothing')
    alo.saque(3.6, 29, 'Bedroom')
    mesa = rad.encosta('mesa_escritorio', 'l', 20.9)
    rad.encosta('tc_radioamador', 'o', 16)
    rad.encosta('estante_aco', 's', 0)
    rad.saque(0, 17, 'Office')
    rad.saque(-3, 21, 'Office')
    cap.canto('cama_camarote', 'nl', 'l')
    mc = cap.poe('mesa_cartas', -0.6, 25.6, 0)
    o.sobre(mc, 'luz_mesa_portatil', -0.7, 0.2)
    o.sobre(mc, 'livro_aberto', 0.2, 0.1)
    cap.encosta('cofre_grande', 'l', 24.3)
    cap.caixa_saque('tesouro_final', 'o', 24.2)
    cap.encosta('armario_tripulante', 's', -3.6)
    cap.saque(0.8, 23.4, 'Gold')
    cap.saque(3.2, 26.4, 'Gold')
    cap.encosta('com_quadro', 'o', 27.9, 1.5, semente=3, livre='quadro acima do alcapao, na parede do capitao')
    cap.luz(-0.6, 2.2, 25.4, 'TorchGlow', 11, 2.4)
    cap.luz(3, 2.2, 28, 'TorchGlow', 8, 1.3)
    pon.poe('timao', 0, 16.4, 180)
    pon.encosta('telefone_navio', 'n', -1.8, 1.4)
    pon.encosta('estante_aco', 'n', 2.6)
    pon.saque(2.4, 20, 'Military')
    c.salas['teto_re'].poe('chamine_navio', 0, 26.2)
    carga.caixa_saque('militar', 'l', 12.4)
    carga.caixa_saque('mercado', 'l', 9.2)
    carga.poe('tambores_pallet', -4.4, 9)
    carga.saque(3, 13.4, 'Market')
    carga.luz(0, 3.4, 9, 'TorchGlow', 13, 2.6)
    o.depois.append(lambda: casco_popa(bloco('casco_popa')))
    o.depois.append(lambda: guindaste_caido(bloco('guindaste_caido')))
    rede_de_luz(o, (4.2, 5.6, 1.6), (9, 2), 20)
    for x, y, z, al, f in ((4, 10, -3, 20, 4.5), (-15, 9, -18, 18, 4.0), (0, 18.6, 12, 16, 3.5), (-9, 2.6, 0, 12, 3.0)): o.luzes.append((None, x, y, z, 'EyeWhite', al, f))
    cacadores(o, (-12, 9, 8, 0), (14, 8, -12, 90))

    px, pz, giro, tomba = -13.5, -9.0, 24, -17
    proa = at(px, 1.1, pz, giro, 0, tomba)

    def faz_proa():
        b = bloco('casco_proa')
        with b.frame(px, 1.1, pz, giro, 0, tomba): casco_proa(b, o)
    o.depois.append(faz_proa)
    for z, w in ((-5, 3), (-11, 3)):
        q = proa @ Vector((0, 2.6, z))
        o.luzes.append((None, q.x, q.y, q.z, 'HotSpark', 15, 3.0))
    alto = 1 if (proa @ Vector((5, 6, 0))).y > (proa @ Vector((-5, 6, 0))).y else -1
    q = proa @ Vector((alto * 4.0, 5.6, -15.4))
    bolsa_de_ar(o, 'proa', q.x - 1.3, q.x + 1.3, q.z - 1.3, q.z + 1.3, q.y - 1.35, q.y + 0.55)
    o.luzes.append((None, q.x, q.y - 0.2, q.z, 'TorchGlow', 9, 2))

    def paiol():
        b, x, y, z = bloco('paiol_proa'), q.x, q.y, q.z
        for x0, x1, z0, z1 in ((-1.45, -1.32, -1.45, 1.45), (1.32, 1.45, -1.45, 1.45), (-1.32, 1.32, -1.45, -1.32), (-1.32, 1.32, 1.32, 1.45)):
            b.k.tijolo(x + x0, y - 1.95, z + z0, x + x1, y + 1.5, z + z1, 'Rust' if x0 < 0 else 'MetalPlateDark')
            b.solido(x + x0, y - 1.95, z + z0, x + x1, y + 1.5, z + z1)
        b.k.tijolo(x - 1.45, y + 0.5, z - 1.45, x + 1.45, y + 0.62, z + 1.45, 'MetalPlate')
        b.solido(x - 1.45, y + 0.5, z - 1.45, x + 1.45, y + 0.62, z + 1.45)
        b.k.rings([[(x + math.sin(math.tau * j / 10) * r, h, z + math.cos(math.tau * j / 10) * r) for j in range(10)] for r, h in ((0.1, y + 0.5), (0.16, y + 0.42), (0.13, y + 0.26))][::-1], 'SteelGrayDark', (True, True))
        b.g.blob((x, y + 0.22, z), 0.1, 'TorchGlow', 1)
        b.k.tijolo(x - 0.5, y - 1.65, z - 1.47, x + 0.5, y - 1.2, z - 1.45, 'Hazard')
    o.depois.append(paiol)
    q = proa @ Vector((alto * 4.0, 5.6, -15.4))
    fundo_ = proa @ Vector((-alto * 2.6, 0.4, -10.5))

    def estrado():
        b = bloco('estrado_proa')
        with b.frame(fundo_.x, 0, fundo_.z, giro):
            for i in range(7): b.k.tijolo(-1.5 + i * 0.44, 0.62, -1.1, -1.5 + i * 0.44 + 0.38, 0.72, 1.1, 'PlankDark' if i % 2 else 'PlankLight')
            for z in (-0.9, 0.7): b.k.tijolo(-1.5, 0.5, z, 1.56, 0.62, z + 0.2, 'WoodDark')
            for x in (-1.2, 1.1): b.k.tijolo(x, -0.9, -0.95, x + 0.2, 0.62, 0.95, 'WoodDark')
            b.solido(-1.5, -0.2, -1.1, 1.55, 0.72, 1.1)
    o.depois.append(estrado)
    o.ponto(None, 'caixa', 'tesouro', fundo_.x, 0.74, fundo_.z, giro + 90, 1, 1, 1)

    for x, y, z, cor in ((11, 3.5, -4, 'TorchGlow'), (-33, 5.5, 2, 'HotSpark'), (11, 3.5, 24, 'HotSpark'), (-13, 4, 26, 'TorchGlow'), (4, 4, -15, 'TorchGlow')): o.luzes.append((None, x, y, z, cor, 15, 2.6))

    def carga_solta():
        b = bloco('carga_solta')
        for x, y, z, yaw, cor, pitch, roll, aberto in ((12.0, 0.2, -1.5, 38, 'RoofTile', 0, 6, ()), (17.5, -0.3, -9, -20, 'AirlinerTeal', 4, 0, ()), (6.5, -0.15, -13, 82, 'JumpOrange', 0, 0, (1,)), (12.2, 2.55, -3.6, 62, 'BlossomYellowDark', 5, 4, ())): conteiner(b, x, y, z, yaw, cor, 6.1, pitch=pitch, roll=roll, aberto=aberto)
        for i, (x, z) in enumerate(((3.5, -3), (8.8, -6.4), (-2.5, 2.4), (20, 2.5), (2, -17.5), (10.4, -17))): desenha(b, 'tambor', x, -0.12, z, i * 50, i)
        for i, (x, z, r, a) in enumerate(((-34, 6, 4.2, 1.5), (-37, 1, 3.0, 1.1), (-31, 11.5, 2.6, 0.9), (-39.5, 8, 3.4, 1.9), (24, 20, 2.4, 0.8), (27, 17, 1.6, 0.9), (-20, 20, 1.8, 0.7))): pedra(bloco('pedras'), x, 0.1 * r, z, r, a, i + 3, 'RockMid' if i % 2 else 'RockDark')
    o.depois.append(carga_solta)
    o.ponto(None, 'caixa', 'arsenal', 6.5, 0.16, -13, 172, 1, 1, 1)
    for x, z, t in ((3.2, -3.9, 'Outdoor'), (9.4, -7.2, 'Garage'), (2.6, -16.6, 'Market'), (18, 3.4, 'Outdoor'), (-3, 3.4, 'Gold')): o.ponto(None, 'saque', t, x, 0.05, z, 0)

    def areia():
        b = bloco('areia')
        for i, (x, z, rx, rz, h, g) in enumerate(((7.4, 21, 2.6, 9.5, 1.5, 0), (-7.6, 24, 3.0, 9, 1.9, 0), (0.5, 37, 5.5, 3, 1.1, 0), (-9, 9.5, 3.2, 4.2, 0.9, 20), (8.4, 10, 2.8, 4.5, 0.8, 0), (-24, -19, 4.5, 11, 2.0, giro), (-10.5, -27, 4, 8, 1.3, giro), (-27, -35, 5, 5, 1.6, 0), (14, -6, 6, 3.5, 0.7, 40), (-34, 5, 8.5, 8, 1.3, 0), (30, 30, 7, 4, 1.0, 30), (-30, 28, 6, 4, 0.8, 70))): duna(b, x, z, rx, rz, h, i + 1, g)
    o.depois.append(areia)
    sino_de_ar(o, 4.2, 0, 1.6, 20)
    cabo_guia(o, [(5.0, 1.8, 1.0), (4.4, 3.5, 6.0), (-2.4, 3.6, 10), (-2.6, 3.45, 14.6), (-3.4, 3.7, 18), (-3.6, 4.1, 23.0)])
    cabo_guia(o, [(5.0, 1.8, 1.0), (1.6, 8.6, 5.8), (0.9, 8.85, 13.6), (0.8, 8.8, 22.2), (-2.0, 9.0, 27.6), (-3.4, 10.9, 28.0)], nome='guia2')

    def mastro():
        b = bloco('mastro')
        b.k.tube((0, 13.6, 23.4), (0, 22.9, 23.4), 0.2, 0.1, 10, 'BlossomYellowDark', (True, True))
        b.solido(-0.2, 13.6, 23.2, 0.2, 22.9, 23.6)
        b.k.tube((-2.2, 19.0, 23.4), (2.2, 19.0, 23.4), 0.07, 0.07, 8, 'BlossomYellowDark', (True, True))
        for s in (1, -1): b.k.tube((s * 2.15, 19.0, 23.4), (s * 0.02, 21.9, 23.4), 0.025, 0.025, 6, 'SteelGrayDark', (True, True))
        b.k.rings([[(math.sin(math.tau * j / 12) * r, h, 23.4 + math.cos(math.tau * j / 12) * r) for j in range(12)] for r, h in ((0.15, 20.9), (0.62, 21.0), (0.66, 21.5), (0.6, 21.5), (0.56, 21.06), (0.14, 21.04))], 'HullRed', (False, False))
        b.g.blob((0, 23.0, 23.4), 0.13, 'Electric', 1)
        esqueleto(bloco('capitao_morto'), -0.6, 10.44, 24.55, 0, 'senta', 'AquaDeep')
        b2 = bloco('capitao_morto')
        b2.k.tijolo(-0.95, 10.0, 24.2, -0.25, 10.44, 24.8, 'WoodDark')
        b2.solido(-0.95, 10.0, 24.2, -0.25, 10.44, 24.8)
        esqueleto(bloco('mergulhador_morto'), 2.4, 0.84, 15.6, 200, 'deita', 'JumpOrange')
    o.depois.append(mastro)

    def enfeita():
        b = bloco('ferrugem')
        rng = random.Random(5)
        for i in range(46):
            s, z, y, h, w = rng.choice((-1, 1)), rng.uniform(14.4, 29.6), rng.choice((9.35, 12.85)), rng.uniform(0.5, 2.2), rng.uniform(0.08, 0.34)
            b.d.tijolo(min(s * 5.45, s * 5.468), y - h, z - w, max(s * 5.45, s * 5.468), y, z + w, 'Rust' if i % 3 else 'BarkDark')
        for s in (-1, 1):
            b.k.tijolo(min(s * 5.45, s * 7.6), 13.24, 15.2, max(s * 5.45, s * 7.6), 13.5, 18.2, 'Airliner')
            b.solido(min(s * 5.45, s * 7.6), 13.24, 15.2, max(s * 5.45, s * 7.6), 13.5, 18.2)
            for z in (15.3, 18.0): b.k.viga((s * 5.47, 12.0, z), (s * 7.4, 13.26, z), 0.12, 0.12, 'SteelGrayDark')
            for z in (15.3, 16.7, 18.1): b.k.tube((s * 7.5, 13.48, z), (s * 7.5, 14.5, z), 0.035, 0.035, 6, 'BlossomYellowDark', (True, True))
            b.k.tube((s * 7.5, 14.5, 15.27), (s * 7.5, 14.5, 18.13), 0.035, 0.035, 6, 'BlossomYellowDark', (True, True))
    o.depois.append(enfeita)
    boia_de_marca(o, 9, 2, 20)
    jardim(o, [(8.6, 17), (-9.2, 20), (-9.6, 28), (10, 27), (-27, -12), (-19, -35), (-8.6, -20), (18, 6), (22, -14), (11, -19), (-33, 14), (-41, 2), (26, 23), (-24, 20), (0, -24), (30, -2), (-14, 34), (14, 36)], 'chao')
    jardim(o, [(6.2, 6.55, 9.5), (-6.2, 6.55, 9.2), (4.6, 13.6, 29), (-4.4, 13.6, 24), (4.2, 16.9, 15), (-4.0, 16.9, 20.6), (3.6, 6.55, 32.4), (-3.4, 16.9, 15)], 'casco', 0.8, 3)
    mata_de_algas(o, [(-12, 14), (12, 14), (13, 22), (-13, 27), (-30, -3), (-22, -26), (-5, -30), (22, 12), (24, -6), (2, -28), (-38, 15), (33, 14), (-26, 30), (8, 42), (-6, 41)], 4.2, 2)
    olhares(o, ('chegada', (30, 15, -22), (-2, 7, 6), 20), ('popa', (26, 9, 30), (0, 7, 20), 20), ('rasgo', (5, 3, -6), (0, 3.4, 12), 22), ('proa', (-2, 7, -24), (-18, 4, -18), 20), ('porao_proa', (-9.5, 3, -5), (-18, 3, -18), 18), ('sino', (9, 2.5, -3), (4.2, 2.2, 1.6), 22), ('cabine', (3.6, 11.9, 29.2), (-1.5, 11, 24.4), 18), ('maquinas_ar', (4.6, 5.1, 28), (-1, 3.6, 18), 18), ('tona', (-16, 21.6, -14), (0, 21, 22), 24), ('recife', (-22, 4, 14), (-36, 3, 4), 20))
    o.termina()


if __name__ == '__main__': naufragio()
