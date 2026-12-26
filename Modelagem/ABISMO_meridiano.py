from ABISMO_vila_foto import *
from ABISMO_marcenaria import escrita, medida_texto


def placa_mer(b, texto, x, y, z, yaw=0, w=1.4, h=0.42, cor='LabTeal', letra='EyeWhite', camada='d', sub=None, borda='LabWhite'):
    alto = h * (0.3 if sub else 0.4)
    folga = 0.2 + h * 0.1
    cabe = max(medida_texto(texto, alto), medida_texto(sub, h * 0.17) if sub else 0) + folga
    if cabe > w * 1.3:
        alto *= w * 1.3 / cabe
        cabe = w * 1.3
    w = max(w, cabe)
    with b.frame(x, y, z, yaw):
        k = getattr(b, camada)
        k.chapa([(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)], -0.02, 0.014, borda, ch=0.008)
        k.quina(-w / 2 + 0.034, -h / 2 + 0.034, 0.012, w / 2 - 0.034, h / 2 - 0.034, 0.02, cor, sem='tb')
        k.quina(-w / 2 + 0.034, -h / 2 + 0.034, 0.019, w / 2 - 0.034, -h / 2 + 0.034 + h * 0.07, 0.0245, 'JumpOrange', sem='t')
        for sx in (-1, 1):
            for sy in (-1, 1): k.cravo(sx * (w / 2 - 0.06), sy * (h / 2 - 0.06) + (h * 0.05 if sy < 0 else 0), 0.02, 0.013, 0.006, 'z', cor='MetalLight')
        escrita(b, texto, 0, h * 0.15 if sub else h * 0.035, 0.0255, 0, alto, letra, camada, w - folga + 0.02)
        if sub: escrita(b, sub, 0, -h * 0.2, 0.0255, 0, h * 0.17, letra, camada, w - folga + 0.02)


def mastro_antena(b, x, y, z, h=7.0, pratos=1, luz_='NadirRed', seed=1, estais=True):
    rng = random.Random(seed)
    with b.frame(x, y, z):
        n = 3
        p = lambda i, v, r=0.2: (math.cos(math.tau * i / n) * r, v, math.sin(math.tau * i / n) * r)
        for i in range(n): b.k.tube(p(i, 0), p(i, h), 0.03, None, 4, 'SteelGrayLight', (False, False))
        m = round(h / 0.7)
        for j in range(m):
            for i in range(n): b.d.tube(p(i, h * j / m), p(i + 1, h * (j + 1) / m), 0.014, None, 3, 'SteelGrayDark', (False, False))
        b.k.tijolo(-0.4, -0.1, -0.4, 0.4, 0.14, 0.4, 'Concrete', sem='b')
        b.solido(-0.22, 0, -0.22, 0.22, h, 0.22)
        b.k.tijolo(-0.22, h - 0.03, -0.22, 0.22, h + 0.02, 0.22, 'SteelGrayDark')
        b.k.tube((0, h, 0), (0, h + 1.6, 0), 0.025, 0.012, 4, 'MetalLight')
        b.g.blob((0, h + 0.12, 0), 0.09, luz_, 0)
        for i in range(pratos): prato_antena(b, 0.0, h * 0.82 - i * 1.5, 0.0, rng.uniform(0, 360), 25, 0.62)
        if estais:
            for i in range(3): b.d.tube(p(i + 0.5, h * 0.9, 0.2), p(i + 0.5, 0.05, h * 0.42), 0.008, None, 3, 'MetalLight', (False, False))


def prato_antena(b, x, y, z, yaw=0, sobe=30, r=0.6, cor='LabWhite', haste=0.35, camada='d'):
    with b.frame(x, y, z, yaw, -sobe):
        k = getattr(b, camada)
        n = 12
        anel = lambda q, d: [(math.cos(math.tau * i / n) * q, math.sin(math.tau * i / n) * q, haste + d) for i in range(n)]
        k.rings([anel(0.05, 0.0), anel(r * 0.6, r * 0.1), anel(r, r * 0.3)], cor, (True, False), True)
        k.rings([anel(r, r * 0.3), anel(r * 0.6, r * 0.13), anel(0.05, 0.03)], 'SteelGrayLight', (False, True), True)
        for i in range(3): k.tube(anel(r * 0.96, r * 0.29)[i * 4], (0, 0, haste + r * 0.95), 0.012, None, 3, 'MetalDark', (False, False))
        k.tube((0, 0, haste + r * 0.8), (0, 0, haste + r * 1.02), 0.05, None, 6, 'MetalDark')
        k.tube((0, 0, 0.1), (0, 0, haste), 0.05, None, 6, 'MetalDark')


def cabo_aereo(b, p, q, folga=0.8, r=0.022, cor='Rubber', camada='d', n=8):
    p, q = Vector(p), Vector(q)
    getattr(b, camada).path([p.lerp(q, i / n) - Vector((0, folga * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)], r, 4, cor, smooth=False)


def poste_cabo(b, x, y, z, h=5.0, yaw=0):
    with b.frame(x, y, z, yaw):
        b.k.torneia([(0.075, 0.1), (0.068, h * 0.4), (0.055, h)], 'SteelGrayDark', 7, liso=False)
        k = b.d
        k.torneia([(0.055, h - 0.01), (0.07, h), (0.03, h + 0.05)], 'MetalDark', 7, liso=False)
        k.quina(-0.52, h - 0.36, -0.045, 0.52, h - 0.27, 0.045, 'SteelGrayLight', ch=0.012, eixo=0)
        for s in (-1, 1): k.viga((s * 0.36, h - 0.33, 0), (0, h - 0.72, 0), 0.03, 0.03, 'SteelGrayLight')
        for yy in (h - 0.72, h - 0.315): k.torneia([(0.062, -0.035), (0.082, -0.03), (0.082, 0.03), (0.062, 0.035)], 'MetalDark', 7, (0, yy, 0), tampas=(False, False), liso=False)
        for s in (-1, 0, 1): k.torneia([(0.018, 0), (0.018, 0.03), (0.045, 0.04), (0.032, 0.075), (0.045, 0.085), (0.03, 0.13), (0.012, 0.15)], 'LabWhite', 7, (s * 0.42, h - 0.272, 0) if s else (0, h + 0.03, 0), liso=False)
        k.quina(-0.17, 1.2, 0.055, 0.17, 1.66, 0.21, 'JumpOrange', ch=0.014, eixo=1)
        k.quina(-0.14, 1.24, 0.2, 0.14, 1.62, 0.222, 'Rust', sem='t', eixo=1)
        k.chapa([(-0.05, 1.37), (0.05, 1.37), (0, 1.47)], 0.219, 0.228, 'Hazard')
        k.quina(0.08, 1.36, 0.22, 0.11, 1.45, 0.242, 'MetalLight', ch=0.004, eixo=1)
        for yy in (1.28, 1.58): k.torneia([(0.07, -0.02), (0.084, -0.015), (0.084, 0.015), (0.07, 0.02)], 'MetalDark', 7, (0, yy, 0), tampas=(False, False), liso=False)
        k.path([(0.0, 1.21, 0.13), (0.02, 0.9, 0.11), (0.0, 0.25, 0.1), (0.05, 0.16, 0.12)], 0.016, 4, 'Rubber', smooth=False)
        k.quina(-0.24, 0, -0.24, 0.24, 0.16, 0.24, 'Concrete', sem='b', ch=0.03, eixo=1)
        k.torneia([(0.14, 0.155), (0.14, 0.185), (0.08, 0.21)], 'MetalDark', 7, tampas=(False, False), liso=False)
        b.solido(-0.1, 0, -0.1, 0.1, h, 0.1)


def sensor(b, x, y, z, yaw=0, s=1.0, cor='LumeCyan'):
    with b.frame(x, y, z, yaw, 0, 0, s):
        k = b.d
        for i in range(3):
            a = math.tau * i / 3 + 0.4
            p = lambda r, yy: (math.cos(a) * r, yy, math.sin(a) * r)
            k.viga(p(0.42, 0.012), p(0.21, 0.52), 0.024, 0.018, 'MetalDark')
            k.viga(p(0.225, 0.48), p(0.03, 0.95), 0.034, 0.026, 'JumpOrange')
            k.torneia([(0.026, 0), (0.026, 0.016), (0.012, 0.04)], 'Rubber', 5, p(0.42, 0), liso=False)
        k.torneia([(0.05, 0.9), (0.055, 0.95), (0.03, 0.97), (0.03, 1.0)], 'MetalDark', 7, liso=False)
        k.box((0, 1.12, 0), (0.25, 0.25, 0.2), 'JumpOrange', bevel=0.022)
        for g in (-1, 1): k.quina(g * 0.125 - 0.012, 1.05, -0.05, g * 0.125 + 0.012, 1.19, 0.05, 'MetalDark')
        k.torneia([(0.07, 0.095), (0.07, 0.17), (0.058, 0.18), (0.058, 0.26), (0.078, 0.29), (0.078, 0.33), (0.062, 0.33), (0.055, 0.29)], 'MetalDark', 9, (0, 1.13, 0), 'z', liso=False)
        b.g.torneia([(0.0555, 0.286), (0.03, 0.3)], cor, 9, (0, 1.13, 0), 'z', liso=False)
        k.quina(-0.085, 1.09, -0.112, 0.085, 1.215, -0.095, 'MetalDark', sem='f')
        b.g.tijolo(-0.07, 1.14, -0.118, 0.07, 1.2, -0.111, cor, sem='f')
        for i in range(3): k.quina(-0.06 + i * 0.045, 1.102, -0.12, -0.035 + i * 0.045, 1.122, -0.11, ('HullRed', 'Hazard', 'LabWhite')[i], sem='f')
        k.torneia([(0.009, 1.24), (0.009, 1.3)], 'MetalLight', 5, (0.08, 0, -0.03), liso=False)
        b.g.blob((0.08, 1.31, -0.03), 0.02, 'LightBladeRed', 0)
        k.path([(-0.05, 1.235, -0.03), (-0.045, 1.29, -0.03), (-0.045, 1.29, 0.05), (-0.05, 1.235, 0.05)], 0.01, 4, 'Rubber', smooth=False)


def carcaca_trailer(b, w=6.4, d=2.4, h=2.35, piso=0.62, cor='LabWhite', faixa='AirlinerTeal', porta_x=1.4, nome='MERIDIANO'):
    t = 0.09
    x0, x1, z0, z1 = -w / 2, w / 2, -d / 2, d / 2
    e = dict(estilos['liso'], base=cor, topo=cor, vao='SteelGrayLight')
    i = dict(estilos['liso'], base='PlasterCream', topo=cor, vao='SteelGrayLight')
    fs = [furo(porta_x, z1, 0.95, piso, piso + 2.05, 'vao'), furo(-1.6, z1, 1.6, piso + 0.95, piso + 1.75, 'vao'), furo(-1.4, z0, 1.2, piso + 1.0, piso + 1.7, 'vao'), furo(x0, 0, 1.1, piso + 1.0, piso + 1.75, 'vao')]
    paredes(b, ret(x0, x1, z0, z1), piso, h, t, fs, fora=e, dentro=i, pedras=False, tampa=False)
    for (x, z, larg, lo, hi, yaw) in ((-1.6, z1, 1.6, 0.95, 1.75, 0), (-1.4, z0, 1.2, 1.0, 1.7, 180), (x0, 0, 1.1, 1.0, 1.75, -90)):
        with b.frame(x, piso, z, yaw):
            b.v.quad((-larg / 2, lo, 0.0), (larg / 2, lo, 0.0), (larg / 2, hi, 0.0), (-larg / 2, hi, 0.0), 'Glass')
            b.v.quad((larg / 2, lo, 0.0), (-larg / 2, lo, 0.0), (-larg / 2, hi, 0.0), (larg / 2, hi, 0.0), 'Glass')
            for v in (lo, hi): b.d.tijolo(-larg / 2 - 0.05, v - 0.03, -0.06, larg / 2 + 0.05, v + 0.03, 0.07, 'SteelGrayDark')
            for u in (-larg / 2, 0, larg / 2): b.d.tijolo(u - 0.025, lo, -0.05, u + 0.025, hi, 0.06, 'SteelGrayDark', sem='bc')
            b.solido(-larg / 2, lo, -0.03, larg / 2, hi, 0.03)
    laje(b, x0, x1, z0, z1, piso, 0.14, 'FloorTile', teto='MetalDark')
    c = 0.2
    topo = piso + h
    perfil = [(z1 + 0.05, topo), (z1 - c, topo + c), (z0 + c, topo + c), (z0 - 0.05, topo)]
    for (za, ya), (zb, yb) in zip(perfil, perfil[1:]): b.k.quad((x0 - 0.05, ya, za), (x1 + 0.05, ya, za), (x1 + 0.05, yb, zb), (x0 - 0.05, yb, zb), 'SteelGrayLight')
    for s, x in ((-1, x0 - 0.05), (1, x1 + 0.05)): b.k.pol([(x, y, z) for z, y in (perfil if s > 0 else perfil[::-1])][::-1] if s > 0 else [(x, y, z) for z, y in perfil], cor)
    b.k.quad((x0, topo, z0), (x1, topo, z0), (x1, topo, z1), (x0, topo, z1), 'PlasterWhite')
    b.solido(x0, topo, z0, x1, topo + c, z1)
    for z, yaw in ((z1 + t / 2 + 0.004, 0), (z0 - t / 2 - 0.004, 180)):
        with b.frame(0, piso, z, yaw):
            corte = [(x0, porta_x - 0.5), (porta_x + 0.5, x1)] if yaw == 0 else [(x0, x1)]
            for a, q in corte:
                b.d.quad((a, 0.42, 0), (q, 0.42, 0), (q, 0.72, 0), (a, 0.72, 0), faixa)
                b.d.quad((a, 0.34, 0), (q, 0.34, 0), (q, 0.38, 0), (a, 0.38, 0), 'JumpOrange')
            escrita(b, nome, -2.2 if yaw == 0 else 1.4, 0.57, 0.006, 0, 0.2, 'EyeWhite', largura=1.7)
    for x in (x0, x1):
        for z in (z0, z1): b.d.tijolo(x - 0.08, piso, z - 0.08, x + 0.08, topo, z + 0.08, 'SteelGrayLight', sem='bc')
    b.k.tijolo(x0 + 0.1, piso - 0.32, z0 + 0.25, x1 - 0.1, piso - 0.14, z1 - 0.25, 'MetalDark')
    for x in (-0.75, 0.15):
        for s in (-1, 1):
            b.k.tube((x, 0.3, s * (d / 2 - 0.05)), (x, 0.3, s * (d / 2 - 0.3)), 0.3, None, 12, 'Rubber')
            b.d.tube((x, 0.3, s * (d / 2 - 0.045)), (x, 0.3, s * (d / 2 - 0.1)), 0.15, None, 8, 'MetalLight')
    for x in (x0 + 0.35, x1 - 0.35):
        for s in (-1, 1): b.d.tijolo(x - 0.05, 0, s * (d / 2 - 0.3) - 0.05, x + 0.05, piso - 0.14, s * (d / 2 - 0.3) + 0.05, 'JumpOrange', sem='b')
    b.d.path([(x1, piso - 0.2, 0.5), (x1 + 1.1, piso - 0.2, 0), (x1, piso - 0.2, -0.5)], 0.05, 4, 'MetalDark', smooth=False)
    with b.frame(porta_x, piso, z1):
        for s in (-1, 1): b.d.tijolo(s * 0.5 - 0.04, 0, -0.07, s * 0.5 + 0.04, 2.08, 0.08, 'SteelGrayDark')
        b.d.tijolo(-0.54, 2.05, -0.07, 0.54, 2.13, 0.08, 'SteelGrayDark')
        b.marca('folha', 'ferro', 0, 0.012, 0, 0, 0.9, 2.02)
        for i in range(2):
            b.d.tijolo(-0.5, -0.2 * (i + 1) - 0.05, 0.1 + i * 0.28, 0.5, -0.2 * (i + 1), 0.4 + i * 0.28, 'MetalPlate')
            b.solido(-0.5, -piso, 0.05 + i * 0.28, 0.5, -0.2 * (i + 1), 0.4 + i * 0.28)
    b.solido(x0 + 0.1, 0, z0 + 0.2, x1 - 0.1, piso - 0.14, z1 - 0.2)
    return piso


def vila_trailer(b, v=0):
    p = carcaca_trailer(b)
    f = mer(b, 'mesa_escritorio', -1.7, p, -0.72, 0, 3, itens=('papel', 'telefone', 'computador'), w=1.8, d=0.65)
    mer(b, 'computador_antigo', *f.ponto('computador'), 0, ligado=True, tela='LumeCyan')
    mer(b, 'cadeira_giratoria', -1.7, p, 0.1, 190, 2, cor='ClothOlive')
    papel(b, -2.35, p + 0.765, -0.62, 192, 'abismo_vila', 0)
    mer(b, 'cama_ferro', 2.55, p, -0.45, 0, 4, manta='ClothOlive')
    mer(b, 'quadro_avisos', 0.4, p + 1.05, -1.14, 0, 3, titulo='CANDEIA', fios=True)
    prateleira(b, -2.7, p + 1.0, 0.95, 180, 0.8, 2, 'pocoes', 9)
    b.mg.tijolo(-0.7, p + 2.3, -0.12, 0.7, p + 2.34, 0.12, 'Flash', sem='c')
    luz(b, 0, p + 1.95, 0, 'Flash', 7, 1.7, 0.04, 1.0)
    caixa(b, 0.5, p, -0.8, 0, 'militar')
    saque(b, -2.8, p, 0.35, 90, 'Office', 0.7)
    sala(b, 0.4, p, 0.1, 4.6, 1.6, 2, 'Office')
    toldo_pano(b, -1.0, p + 2.3, 1.2, 3.6, 2.0, ('JumpOrange', 'LabWhite'), 0.35, False)
    for x in (-2.7, 0.7):
        b.d.tube((x, 0, 3.1), (x, p + 1.95, 3.1), 0.03, None, 5, 'MetalLight')
        b.solido(x - 0.05, 0, 3.05, x + 0.05, p + 1.9, 3.15)
    c = bloco(b.nome + '_fora')
    c.pilha[:] = b.pilha
    with externo(c):
        mesa_campo(c, -1.6, 0, 2.4, 0, 1.9, 0.75, 0.76, ('amostras', 'papeis', 'radio'), 3)
        mer(c, 'cadeira', -1.2, 0, 3.4, 170, 1, cor='JumpOrange')
        quadro_notas(c, 2.6, 0, 1.9, 20, tema='castelo', seed=4)
        mer(c, 'gerador', -5.0, 0, -0.6, 90, 2, ligado=True, cor='JumpOrange')
        mer(c, 'torre_luz', 5.2, 0, 2.6, 215, 1, alcance=14.0, forca=2.2, cor='SteelGrayLight', h=4.0)
        mer(c, 'caixote', 4.6, 0, -1.6, 10, 2, s=0.8, texto='NADIR')
        mer(c, 'cilindro_gas', -4.4, 0, 1.4, 60, 3, n=2)
        mer(c, 'barril', -5.4, 0, 1.2, 0, 4, cor='LabTeal')
        caixa_mer(c, 3.7, 0, 2.9, 30)
        refletor(c, 3.6, 0, 4.6, 180, 1.9, alcance=9, forca=1.5)
        for q, (x, z) in enumerate(((5.0, -0.4), (4.4, -0.5))): mer(c, 'caixote', x, 0, z, 30 * q, 5 + q, s=0.6)
    mastro_antena(b, -3.9, 0, -2.9, 8.0, 2, seed=3)
    prato_antena(b, 1.8, p + 2.55, 0, -120, 62, 0.7, camada='k')
    cabo_aereo(b, (-3.9, 6.4, -2.9), (1.8, p + 2.7, 0), 0.4)
    placa_mer(b, 'POSTO DE CAMPO 2', 0.0, 1.45, 5.4, 0, 1.6, 0.5, sub='ESTAÇÃO NADIR')
    for s in (-1, 1): b.d.tube((s * 0.6, 0, 5.37), (s * 0.6, 1.7, 5.37), 0.03, None, 5, 'MetalLight')
    b.solido(-0.7, 0, 5.33, 0.7, 1.7, 5.42)
    fita_zebrada(b, (-3.4, 0, 4.8), (-1.2, 0, 5.4))
    fita_zebrada(b, (1.2, 0, 5.4), (4.4, 0, 5.2))
    sensor(b, 4.9, 0, 0.9, 40)
    cabo(b, [(-5.0, 0.03, -0.2), (-3.6, 0.03, 0.4), (-3.1, 0.3, 0.2)], camada='d')
    cabo(b, [(-3.9, 0.03, -2.6), (-3.4, 0.03, -1.6), (-3.1, 0.3, -0.8)], camada='d', seed=3)
    return c


class externo(interno):
    def __enter__(self):
        self.b.m, self.b.mg, self.b.d, self.b.g
        self.antes = {q: self.b.kits[q] for q in ('m', 'mg')}
        self.b.kits['m'], self.b.kits['mg'] = self.b.kits['d'], self.b.kits['g']
        return self.b
