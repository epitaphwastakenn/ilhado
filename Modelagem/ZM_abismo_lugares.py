from ZM_abismo_fora import *
from ZM_abismo_obra import *
import ZM_abismo as abismo
import ABISMO_base
from ZM_entulho import barraca, estacao_medida

rocha_cores = ('CavernRock', 'CavernRockDark', 'CavernRockLight')
estilo('posto_n', piso='ConcreteDark', ladrilho=1.6, junta='Soot', parede='Concrete', faixas=[(0.95, 'CavernRock'), (1.1, 'ClothNavy'), (1.16, 'AgedGold')], teto='ConcreteDark', moldura='MetalPlateDark')


def abre_lugar(nome):
    comeca('abismo')
    limpa()
    Kit.pecas.clear()
    castelos.clear()
    K.blocos.clear()
    atual[0] = nome
    usar(kit('malha', nome), kit('brilho', nome), kit('vidro', nome), kit('cristal', nome))
    return kit('malha', nome)


def fecha_lugar(arquivo, titulo_, perigo, portao=False):
    junta_castelos()
    for v in ligacoes:
        if v.tipo == 'folha': spot('folha', v.centro.x, v.y + 0.013, v.centro.z, v.yaw, (v.w - 0.06, v.h - 0.045, 0), v.mais['folha'])
        if v.tipo == 'porta': spot('passa', v.centro.x, v.y, v.centro.z, v.yaw, (v.w, v.h, v.prof + 1.2), 'porta')
    for chave, k in list(kits.items()):
        if k.bm.is_valid: k.bake(34 if chave.startswith('malha') else None)
    fecha(arquivo, titulo_, perigo, portao, raio=13)


def moveis(nome):
    g = nome + '_moveis'
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    atual[0] = nome


def levanta():
    for nome in list(salas): cobre(nome) if nome.startswith('fora_') else ergue(nome)
    molduras()


def pedras(k, lista, semente=0):
    for i, (x, z, r) in enumerate(lista):
        f = min(1.0, (12.2 - r * 1.3) / math.hypot(x, z))
        k.rock(x * f, r * 0.1, z * f, r, rocha_cores[i % 3], semente + i)


@peca
def torre_mina(p, rng, h=8.6, cor='CastleRoof'):
    for sx in (-1, 1):
        for z, zt in ((-1.5, -0.9), (1.5, 0.9)): p.barra((sx * 1.9, -0.2, z), (sx * 1.15, h, zt), 0.24, 0.24, cor)
        for t in (0.22, 0.46, 0.7, 0.92):
            y = h * t
            a, b = 1.9 - 0.75 * t, 1.5 - 0.6 * t
            p.barra((sx * a, y, -b), (sx * a, y, b), 0.12, 0.12, cor)
            if t < 0.9:
                y2, a2, b2 = h * (t + 0.24), 1.9 - 0.75 * (t + 0.24), 1.5 - 0.6 * (t + 0.24)
                p.barra((sx * a, y, -b), (sx * a2, y2, b2), 0.07, 0.07, 'Rust' if t > 0.4 else 'SteelGrayDark')
                p.barra((-sx * a, y, sx * b), (sx * a2, y2, sx * b2), 0.06, 0.06, 'SteelGrayDark')
    for t in (0.22, 0.46, 0.7, 0.92):
        a, b = 1.9 - 0.75 * t, 1.5 - 0.6 * t
        for s in (-1, 1): p.barra((-a, h * t, s * b), (a, h * t, s * b), 0.12, 0.12, cor)
    for s in (-1, 1): p.barra((s * 1.0, h, -0.6), (s * 1.6, 0.0, -6.0), 0.2, 0.2, cor)
    p.barra((-1.35, h * 0.5, -3.25), (1.35, h * 0.5, -3.25), 0.12, 0.12, cor)
    p.bloco(-1.5, h, -1.1, 1.5, h + 0.16, 1.1, 'PlankDark')
    r, c = 1.15, h + 1.35
    for x in (-0.12, 0.12): p.laco([[(x + dx, c + math.cos(math.tau * i / 20) * q, math.sin(math.tau * i / 20) * q) for i in range(20)] for q, dx in ((r * 0.88, -0.05), (r, -0.05), (r, 0.05), (r * 0.88, 0.05))], 'HullRed')
    for i in range(6):
        a = math.tau * i / 6
        for x in (-0.12, 0.12): p.barra((x, c, 0), (x, c + math.cos(a) * r * 0.9, math.sin(a) * r * 0.9), 0.07, 0.07, 'HullRed')
    p.torno([(0.16, -0.5), (0.16, 0.5)], 'MetalDark', 8, (0, c, 0), 'x')
    for s in (-1, 1): p.prisma([(-0.5, h + 0.16), (0.5, h + 0.16), (0.12, c + 0.12), (-0.12, c + 0.12)], 'x', s * 0.42 - 0.05, s * 0.42 + 0.05, cor)
    p.cano([(0, c + 0.2, r), (0, 0.7, r)], 0.03, 'MetalDark', 5)
    p.cano([(0, c + 0.8, -0.75), (-0.95, 2.73, -7.85), (1.2, 1.55, -10.15)], 0.03, 'MetalDark', 5)
    p.torno([(0.05, -1.1), (0.05, -0.8)], 'MetalLight', 8, (0, 2.65, -7.85), 'x')
    for sx in (-1, 1):
        for z, zt in ((-1.5, -0.9), (1.5, 0.9)): p.casco([(sx * x + dx, y, zz + dz) for (x, y, zz) in ((1.9, 0, z), (1.45, h * 0.6, z + (zt - z) * 0.6)) for dx in (-0.12, 0.12) for dz in (-0.12, 0.12)])
        p.casco([(sx * x + dx, y, zz + dz) for (x, y, zz) in ((1.6, 0, -6.0), (1.3, h * 0.5, -3.3)) for dx in (-0.1, 0.1) for dz in (-0.1, 0.1)])
    p.soltos = True


def boca():
    k = abre_lugar('boca')
    y = 0.15
    Sala('guincho', ret(-3.6, 3.6, -12.0, -8.0), y, 3.2, 'posto_n', 'Casa do Guincho')
    predio('fora_guincho', (-3.6, 3.6, -12.0, -8.0), 4.1, 'Concrete', margem=0.3, base=-0.5, faixas=[(0.7, 'ConcreteDark')], borda=0.35, grupo='boca')
    salas['guincho'].grupo = 'boca'
    porta('guincho', 'fora_guincho', -2.2, -7.8, 1.3, 2.3)
    janela('guincho', 'fora_guincho', 1.0, -7.8, 2.8, y + 0.9, y + 2.3, 2, quebra=0.4)
    abre('guincho', 'fora_guincho', -0.95, -7.8, 0.4, 0.4, y0=2.6, tipo='nada')
    levanta()
    lampada('guincho', 0, -10, cor='TorchGlow', alcance=8, forca=1.9, pisca=0.5, ritmo=6)
    moveis('boca')
    poe('guincho_mina', 1.2, y, -10.2, 0, seed=2, cabo=False)
    par('mesa_comando', 'guincho', 'o', -10.4, w=2.0, seed=2, cor='CastleRoof')
    fixa('quadro_avisos', 'guincho', 'l', -10.0, 1.6, w=1.6, titulo='TURNOS', seed=3)
    atual[0] = 'marco_boca'
    obra('torre_mina', 0, 0, 0, 0, seed=1)
    atual[0] = 'boca'
    moveis('boca')
    aro(k, (-1.5, 1.5, -1.5, 1.5), -0.3, 0.95, 'Concrete', False)
    aro(k, (-1.15, 1.15, -1.15, 1.15), 0.0, 0.95, 'ConcreteDark')
    for a0, a1, c0, c1 in ((-1.5, 1.5, -1.5, -1.15), (-1.5, 1.5, 1.15, 1.5), (-1.5, -1.15, -1.15, 1.15), (1.15, 1.5, -1.15, 1.15)):
        plana(k, [(a0, 0.95, c0), (a1, 0.95, c0), (a1, 0.95, c1), (a0, 0.95, c1)], 'Hazard' if a1 - a0 > 2 else 'Concrete', (0, 1, 0))
    plana(k, [(-1.15, 0.02, -1.15), (1.15, 0.02, -1.15), (1.15, 0.02, 1.15), (-1.15, 0.02, 1.15)], 'Black', (0, 1, 0))
    k.solid(k.m, [(x, yy, z) for x in (-1.5, 1.5) for z in (-1.5, 1.5) for yy in (0.0, 0.95)])
    for i in range(9): k.box((-1.04 + i * 0.26, 0.87, 0), (0.06, 0.06, 2.3), 'SteelGrayDark')
    for i in range(4): k.box((0, 0.87, -0.9 + i * 0.6), (2.3, 0.05, 0.05), 'SteelGrayDark')
    cacho(0.3, 0.07, 0.2, 0, seed=3, h=1.85, n=9, solido=False)
    spot('luz', 0, 1.3, 0, 30, (7, 2.6, 0.8), 'NadirRed')
    P.trilho(((2.6, 0.01, 1.0), (5.4, 0.01, 4.2), (6.0, 0.01, 9.6)), brita=False, seed=1)
    poe('para_choque', 2.6, 0.01, 1.0, -138.8)
    poe('para_choque', 6.0, 0.01, 9.6, 6.3)
    P.vagonete(5.69, 0.106, 6.8, 6.3, seed=1, cor='CastleRoof')
    P.vagonete(7.6, 0.0, 2.2, 60, seed=3, cor='CastleRoof', tombado=True)
    for i, (x, z, a) in enumerate(((-6.6, 3.0, 80), (-8.6, 5.0, 100))): poe('berco_cilindros', x, 0, z, a, seed=i, n=4, niveis=2, estados=('aafa', 'vva-')[i])
    lume(-8.4, 0, -3.6, 0, seed=8, h=2.6, n=10)
    lume(-10.4, 0, -1.4, 50, seed=9, h=1.5, n=8, cor='LumeCyan')
    espinho(9.0, 0, -4.6, 0, seed=7, h=3.6, n=7, r=0.42)
    crosta(7.4, 0, -5.6, 0, seed=8, r=1.4)
    poste_nadir(-5.0, 0, 8.6, 130, seed=1, aceso=True)
    poe('totem', -3.4, 0, 9.6, 0, texto='POÇO DA MINA 1', sub='CAPACETE. LUZ. DUPLA.', seed=1)
    P.esqueleto(-1.0, 0.0, 3.4, 40, seed=5, roupa='JumpOrange', capacete='MechaYellow')
    P.barril(4.4, 0, -4.4, 20, seed=1, cor='CastleRoof', lados=10)
    P.barril(5.0, 0, -4.9, 70, seed=2, cor='CastleRoof', faixa='Hazard', lados=10)
    pedras(k, ((-10.8, -6.4, 1.1), (10.6, 5.0, 0.9), (10.4, -9.0, 1.2), (-9.6, 9.4, 0.9)), 40)
    spot('caixa', 3.0, y, -8.75, 270, tag='maleta')
    spot('sala', 0, y, -10, 0, (5.4, 3, 3.0), 'Tools')
    spot('sala', -7.0, 0.02, 4.0, 0, (6.0, 2, 6.0), 'Tools')
    spot('toca', -6.0, 0, 0.2, 0, (1.6, 2, 0), 'mineiro_cristal')
    spot('toca', 6.6, 0, -1.4, 0, (1.4, 1, 0), 'zumbi')
    spot('som', -8.8, 1.2, -3.0, 0, (9, 0.5, 0), 'CrystalHum')
    fecha_lugar('abismo_d_boca', 'Poço da Mina 1', 1)
    return [('geral', (14, 8, 15), (0, 3.4, -2), 22), ('frente', (0.5, 1.8, 12.4), (0, 4.0, -2), 16), ('tras', (-13, 5, -14), (0, 3, -2), 22), ('poco', (2.6, 2.4, 3.2), (-0.4, 0.0, -0.4), 16), ('guincho', (-3.0, 1.8, -8.6), (2.4, 1.0, -11.4), 15)]


def escavacao():
    k = abre_lugar('escava')
    b = castelo('escava', 'ruina')
    ABISMO_base.ruina_quebrada[0] = True
    with b.frame(0, 0, 0):
        K.muro(b, (-7.6, -4.6), (-7.6, 5.4), -0.4, 3.4, 0.9, [(3.4, 1.4, 0.0, 2.5, 'portal')], fora='castelo', dentro='castelo', fecha=(True, True), ruina=[(0.0, 0.9), (0.12, 2.4), (0.55, 3.4), (0.75, 1.7), (1.0, 0.7)], seed=3)
        K.muro(b, (6.0, -8.6), (-7.2, -8.6), -0.4, 4.6, 0.9, [(5.0, 0.9, 1.4, 3.4, 'vitral'), (9.0, 1.2, 1.0, 3.2, 'quebrada')], fora='castelo', dentro='castelo', fecha=(True, True), ruina=[(0.0, 0.8), (0.16, 2.6), (0.3, 4.6), (0.33, 5.4), (0.43, 5.4), (0.47, 4.6), (0.62, 4.4), (0.8, 2.6), (1.0, 1.2)], seed=5)
        K.muro(b, (6.4, 1.6), (6.4, -8.2), -0.4, 1.5, 0.8, [], fora='castelo', dentro='castelo', fecha=(True, True), ruina=[(0.0, 0.5), (0.3, 1.3), (0.6, 0.8), (1.0, 1.5)], seed=7)
        ABISMO_base.ruina_quebrada[0] = False
        K.laje_pol(b, [(-7.15, -8.15), (6.0, -8.15), (6.0, 1.0), (-7.15, 1.0)], 0.035, t=0.52, cor='CastleStone', lado='CastleStoneDark')
        K.laje_pol(b, [(-8.45, -1.96), (-7.15, -1.96), (-7.15, -0.44), (-8.45, -0.44)], 0.036, t=0.56, cor='CastleStoneLight', lado='CastleStone')
        K.pavimento(b, -6.8, 5.8, -7.8, 1.0, 0.03, 'nobre', seed=2)
        K.estatua(b, 0.4, 0.03, -5.9, 0, s=1.9, arma='lume', h_base=0.9, quebrada=False, capa=False)
        K.refletor(b, 5.0, 0, 3.6, 214, h=2.8, alcance=13, forca=2.6)
        K.refletor(b, -5.4, 0, -2.0, 126, h=2.4, aceso=False)
        K.mesa_campo(b, 7.8, 0, 6.2, 250, seed=2)
        K.entulho(b, 4.4, 0, -6.8, r=1.5, n=10, seed=4)
        for i in range(5): K.cabo(b, ((-6.4 + i * 2.8, 0.28, -3.4), (-6.4 + i * 2.8, 0.28, 0.8)), r=0.012, cor='EyeWhite', solto=0.0)
        for i in range(3): K.cabo(b, ((-6.4, 0.28, -3.2 + i * 1.9), (4.8, 0.28, -3.2 + i * 1.9)), r=0.012, cor='EyeWhite', solto=0.0)
    for x, z in [(-6.4 + i * 2.8, q) for i in range(5) for q in (-3.4, 0.8)] + [(q, -3.2 + i * 1.9) for i in range(3) for q in (-6.4, 4.8)]:
        k.tube((x, 0.03, z), (x, 0.36, z), 0.02, 0.012, 5, 'WoodDark')
    moveis('escava')
    poe('andaime', 3.6, 0.04, -4.4, 90, w=2.6, d=1.0, niveis=1, h=2.0)
    poe('trono', -4.6, 0.03, -6.4, 24, seed=3, quebrado=True)
    P.quadro_negro(9.4, 0, 3.6, 262, seed=4, w=1.8, rodas=True, textos=('POSTO DE GUARDA', '41 PEDRAS'))
    for i, (x, z, a) in enumerate(((8.6, -2.6, 90), (8.7, -5.0, 84), (-9.0, 6.6, 30))): poe('pedra_numerada', x, 0, z, a, seed=i + 3, n=6 if i else 5)
    poe('guindaste', -1.6, 0, 6.6, 196, seed=1)
    for i, (x, z, a, c) in enumerate(((2.2, 8.9, 200, 'CastleRoof'), (6.0, 7.8, 236, 'ClothOlive'))): barraca(x, 0, z, a, seed=i, cor=c)
    P.caixote(4.4, 0, 10.6, 14, seed=2, s=0.9, texto='REINO')
    P.caixote(-3.6, 0.04, -1.2, 24, seed=4, s=0.7, texto='FRÁGIL')
    poe('escudo_chao', -4.0, 0.06, -2.0, 50, tipo='mesa', etiqueta=True)
    poe('totem', -6.4, 0, 9.4, 12, texto='SÍTIO 3: POSTO DE GUARDA', sub='TUDO AQUI TEM NÚMERO', seed=1)
    crosta(1.8, 0.04, -7.6, 0, seed=5, r=1.0)
    lume(-9.2, 0, -5.8, 20, seed=5, h=1.8, n=8)
    pedras(k, ((-11.0, 1.4, 1.0), (4.0, -11.4, 1.0), (10.8, 1.0, 0.7), (-9.6, -10.0, 0.9)), 60)
    spot('caixa', -6.2, 0.05, -7.3, 45, tag='maleta')
    spot('sala', -0.6, 0.05, -4.4, 0, (10.0, 4, 6.0), 'Deadzone')
    spot('sala', 5.4, 0.02, 8.0, 0, (6.0, 3, 4.0), 'Office')
    spot('toca', -2.6, 0, 2.6, 0, (1.8, 2, 0), 'zumbi')
    spot('toca', 1.6, 0, -3.0, 0, (1.0, 1, 0), 'eco_nadir')
    fecha_lugar('abismo_d_escavacao', 'Sítio Arqueológico', 1)
    return [('geral', (15, 9, 15), (-0.5, 1.0, -2), 22), ('frente', (1.4, 1.8, 11.8), (-1.0, 1.8, -5), 16), ('tras', (-12, 6, -14), (0, 1, -2), 22), ('ruina', (3.6, 1.8, 0.6), (-4.6, 1.4, -7), 15), ('porta', (-11.6, 1.8, 3.4), (-3, 1.4, 0.4), 16)]


@peca
def guindaste(p, rng, cor='Hazard'):
    for s in (-1, 1):
        for z in (-1.1, 1.1): p.barra((s * 0.5, 0.42, z * 0.4), (s * 1.5, 0.1, z * 1.3), 0.14, 0.14, cor)
        for z in (-1.1, 1.1): p.bloco(s * 1.5 - 0.18, 0, z * 1.3 - 0.18, s * 1.5 + 0.18, 0.06, z * 1.3 + 0.18, 'MetalDark')
    p.torno([(0.7, 0.3), (0.7, 0.5), (0.42, 0.6), (0.42, 0.8)], 'MetalPlateDark', 12, liso=False)
    p.bloco(-0.5, 0.8, -1.0, 0.5, 1.9, 0.5, cor, 0.03)
    p.bloco(-0.42, 1.2, 0.49, 0.1, 1.8, 0.51, 'CharLens')
    p.bloco(-0.55, 0.8, -1.5, 0.55, 1.5, -1.0, 'MetalDark', 0.03)
    a, b = Vector((0.25, 1.7, 0.3)), Vector((0.25, 5.6, 5.6))
    d = (b - a) / 9
    for sx in (-1, 1):
        for q in (0.0, 0.42): p.barra(tuple(a + Vector((sx * 0.2, q, 0))), tuple(b + Vector((sx * 0.12, q * 0.6, 0))), 0.05, 0.05, cor)
    for i in range(9):
        u, w = a + d * i, a + d * (i + 1)
        for sx in (-1, 1): p.barra((u.x + sx * 0.19, u.y + (0.42 if i % 2 else 0), u.z), (w.x + sx * 0.19, w.y + (0 if i % 2 else 0.4), w.z), 0.03, 0.03, cor)
    p.cano([(0.25, 1.95, -0.9), (0.25, 5.95, 5.6), (0.25, 2.6, 5.9)], 0.018, 'MetalDark', 4)
    p.bloco(-0.35, 1.5, 5.45, 0.85, 2.2, 6.35, 'CastleStoneLight', 0.05)
    for s in (-1, 1): p.cano([(0.25 + s * 0.5, 2.2, 5.9), (0.25, 2.65, 5.9)], 0.014, 'MetalDark', 4)
    p.texto('C07', (0.25, 1.85, 6.3565), 0.22, 'HullRed')
    p.solido(-0.7, 0, -1.5, 0.7, 1.9, 0.6)
    for s in (-1, 1): p.solido(s * 1.5 - 0.2, 0, -1.6, s * 1.5 + 0.2, 0.5, 1.6)
    p.soltos = True


def bombeio():
    k = abre_lugar('bombeio')
    y = 0.15
    Sala('casa', ret(-5.2, 5.2, -10.6, -3.4), y, 4.6, 'posto_n', 'Bombeio 2')
    predio('fora_casa', (-5.2, 5.2, -10.6, -3.4), 5.6, 'Concrete', margem=0.35, base=-0.5, faixas=[(0.7, 'ConcreteDark'), (3.6, 'Concrete'), (3.9, 'CastleRoof')], borda=0.4, grupo='bombeio')
    salas['casa'].grupo = 'bombeio'
    porta('casa', 'fora_casa', -3.0, -3.2, 2.0, 2.6, largura=0.18)
    janela('casa', 'fora_casa', 1.8, -3.2, 3.6, y + 1.0, y + 3.2, 3, quebra=0.35)
    janela('casa', 'fora_casa', -5.4, -7.6, 2.6, y + 1.2, y + 3.0, 2, quebra=0.3)
    porta('casa', 'fora_casa', 5.4, -5.0, 1.2, 2.3)
    levanta()
    lampada('casa', -1.6, -7.0, cor='TorchGlow', alcance=11, forca=2.2, tipo='industrial', pisca=0.1)
    moveis('bombeio')
    poe('bomba_lume', 1.2, y, -7.4, 0, seed=2, estado='fundo', parada=True, h=4.2)
    par('mesa_comando', 'casa', 'n', -3.4, w=2.6, seed=4, ligado=True, cor='CastleRoof')
    par('quadro_eletrico', 'casa', 'o', -5.0, n=2, seed=2)
    titulo('casa', 's', 2.0, 3.85, 'BOMBEIO 2', h=0.26, cor='CastleRoof', letra='EyeWhite')
    tubo_lume(((0.85, y + 3.7, -7.4), (0.85, y + 4.68, -7.4)), raio=0.24, estado='fundo')
    atual[0] = 'marco_tubos'
    antes = dict(ZM_molde.alvo)
    usar(kit('malha', 'marco_tubos'), kit('brilho', 'marco_tubos'), kit('vidro', 'marco_tubos'), kit('cristal', 'marco_tubos'))
    alto = 3.1
    tubo_lume(((-10.6, -0.6, -0.6), (-10.6, alto, -0.6), (-5.2, alto, -0.6), (-5.2, alto, 2.6), (3.2, alto, 2.6)), raio=0.42, estado='azul', piso=0.0, cada=2.8)
    tubo_lume(((3.2, alto, 2.6), (9.0, alto, 2.6), (9.0, alto, -2.36)), raio=0.42, estado='vermelho', piso=0.0, cada=2.6, apoio_fim=False)
    mt0 = kit('malha', 'marco_tubos')
    mt0.tube((2.86, alto, 2.6), (3.54, alto, 2.6), 0.64, None, 12, 'MetalPlateDark')
    mt0.box((3.2, alto + 0.72, 2.6), (0.32, 0.22, 0.32), 'CastleRoofDark', bevel=0.03)
    mt0.tube((3.2, alto + 0.6, 2.6), (3.2, alto + 1.02, 2.6), 0.04, None, 6, 'MetalDark')
    mt0.tube((3.2, alto + 1.0, 2.6), (3.2, alto + 1.05, 2.6), 0.26, None, 12, 'HullRed')
    tubo_lume(((-11.8, -0.6, 0.5), (-11.8, alto, 0.5), (-6.3, alto, 0.5), (-6.3, alto, 3.7), (11.4, alto, 3.7), (11.4, -0.6, 3.7)), raio=0.3, estado='fundo', piso=0.0, cada=2.8)
    mt = kit('malha', 'marco_tubos')
    for x, z, w in ((-10.6, -0.6, 0.62), (-11.8, 0.5, 0.48), (11.4, 3.7, 0.48)):
        mt.box((x, -0.12, z), (w * 2, 0.36, w * 2), 'ConcreteDark', bevel=0.04, solid=True)
        mt.box((x, 0.075, z), (w * 1.6, 0.03, w * 1.6), 'Concrete')
    poe('tanque_lume', 9.0, 0, -4.0, 48, h=6.6, r=1.7, estado='vermelho', nivel=0.75, seed=1)
    ZM_molde.alvo.update(antes)
    atual[0] = 'bombeio'
    espinho(3.2, 0, 2.8, 0, seed=8, h=3.4, n=8, r=0.44)
    crosta(3.4, 0, 3.6, 0, seed=9, r=2.0, n=20)
    crosta(6.4, 0, 1.0, 0, seed=10, r=1.4)
    crosta(6.9, 0, -1.2, 0, seed=11, r=1.2)
    lume(-9.6, 0, -4.4, 0, seed=11, h=1.9, n=9, cor='LumeCyan')
    P.poca_acida(0.6, 0.01, 4.6, 0, r=1.3, borda='LumeBlueDeep', meio='LumeBlue', centro='LumeCyan', seed=2)
    poste_nadir(-3.6, 0, 7.4, 120, seed=2, aceso=True)
    poe('totem', -6.4, 0, 8.4, 10, texto='LINHA DE LUME 2', sub='SE VIRAR VERMELHO, CORRA', seed=1)
    for i, (x, z) in enumerate(((-7.4, -8.4), (-8.2, -8.0), (-7.8, -9.2))): P.barril(x, 0, z, i * 40, seed=i, cor='CastleRoof', faixa='Hazard', lados=10)
    for i, (x, z) in enumerate(((-9.8, 5.0), (-9.3, 5.5))): poe('cilindro_lume', x, 0, z, 0, seed=i, estado=('azul', 'vazio')[i])
    P.esqueleto(1.6, 0.0, 6.6, 220, seed=6, roupa='LabWhite')
    spot('luz', 3.2, 2.2, 4.4, 35, (10, 3.0, 0.7), 'NadirRed')
    spot('luz', -8.0, 2.2, 1.0, 15, (10, 2.4, 0.8), 'LumeCyan')
    pedras(k, ((-11.0, 9.0, 0.9), (11.2, 8.0, 1.1), (-2.0, 11.4, 0.7)), 80)
    spot('caixa', 4.4, y, -9.8, 315, tag='maleta')
    spot('sala', -1.6, y, -7, 0, (6.6, 4, 6.0), 'Tools')
    spot('toca', 5.4, 0, 6.6, 0, (1.4, 1, 0), 'verme_lume')
    spot('toca', -6.6, 0, 5.4, 0, (1.4, 2, 0), 'zumbi')
    spot('som', 1.2, 2.0, -7.4, 0, (12, 0.6, 0), 'OldPump')
    spot('som', 3.2, 1.4, 2.8, 0, (9, 0.5, 0), 'CrystalHum')
    fecha_lugar('abismo_d_bombeio', 'Bombeio 2', 2)
    return [('geral', (14, 8, 16), (0, 1.6, -2), 22), ('frente', (-1.0, 1.8, 12.4), (0.6, 2.2, -2), 16), ('tras', (13, 6, -15), (0, 1, -2), 22), ('dentro', (-4.6, 1.8, -4.0), (3, 1.6, -9.4), 14), ('quebra', (0.4, 1.8, 8.0), (4, 1.2, 1.6), 16)]


def espera():
    k = abre_lugar('espera')
    moveis('espera')
    atual[0] = 'marco_espera'
    antes = dict(ZM_molde.alvo)
    usar(kit('malha', 'marco_espera'), kit('brilho', 'marco_espera'), kit('vidro', 'marco_espera'), kit('cristal', 'marco_espera'))
    poe('torre_vigia', 0, 0, -7.4, 0, seed=1)
    ZM_molde.alvo.update(antes)
    atual[0] = 'espera'
    for i, (x, z, a, c) in enumerate(((-7.0, -5.6, 60, 'CastleRoof'), (-9.0, -0.6, 92, 'ClothOlive'), (-7.6, 4.6, 120, 'CastleBanner'), (7.4, -5.0, 300, 'ClothOlive'), (8.8, 0.4, 268, 'CastleRoof'))): barraca(x, 0, z, a, seed=i, cor=c)
    for i in range(6):
        a = math.tau * (i + 0.3) / 6
        poe('cadeira_madeira', math.sin(a) * 2.6, 0, 0.6 + math.cos(a) * 2.6, math.degrees(a) + 180 + i * 13 % 30 - 15, seed=i)
    P.esqueleto(math.sin(math.tau * 0.3 / 6) * 2.6, 0.0, 0.6 + math.cos(math.tau * 0.3 / 6) * 2.6, math.degrees(math.tau * 0.3 / 6) + 180 - 15, seed=7, pose='sentado', roupa='ClothNavy', assento=0.46)
    poe('mesa_refeitorio', 5.4, 0, 6.0, 30, seed=4, bandejas=2, banco='LabTeal')
    poe('dias_pe', -3.4, 0, -4.6, 24, seed=1)
    varal(4.6, 2.1, -1.8, 64, seed=3, w=3.58, n=6)
    for x, z in ((3.82, -0.19), (5.38, -3.41)): k.tube((x, -0.2, z), (x, 2.2, z), 0.04, None, 6, 'WoodDark')
    for i, t in enumerate(('mochila', 'sapatos', 'marmita', 'radio', 'livros', 'garrafa', 'retrato')): poe('lugar_na_fila', -0.2 + i * 0.05, 0.0, 5.2 + i * 0.64, 0, seed=i + 40, tipo=t, n=i + 213)
    for i, (x, z) in enumerate(((2.2, 9.0), (2.7, 9.6), (1.9, 9.9))): P.mala_leve(x, 0, z, 60 + i * 40, cor=('Leather', 'ClothNavy', 'PaintGreen')[i], seed=i)
    poe('totem', -4.4, 0, 9.6, 14, texto='CAMPO DE ESPERA', sub='A FILA COMEÇA NO 212', seed=1)
    P.gerador(9.8, 0, 5.4, 250, seed=1, cor='CastleRoof')
    poste_nadir(4.0, 0, 9.0, 236, seed=3, aceso=True)
    lume(8.8, 0, -7.4, 0, seed=13, h=2.0, n=9)
    lume(-9.0, 0, 7.4, 60, seed=14, h=1.3, n=7, cor='LumeCyan')
    crosta(-3.0, 0, -9.8, 0, seed=12, r=1.4)
    cacho(-3.6, 0, -10.2, 0, seed=9, h=1.6, n=8)
    pedras(k, ((2.0, -11.6, 0.8), (11.6, 3.2, 0.8), (7.4, -10.6, 1.0)), 90)
    spot('caixa', 4.2, 0.02, -8.8, 0, tag='maleta')
    spot('sala', -7.6, 0.02, -0.6, 0, (4.0, 4, 10.0), 'Bedroom')
    spot('sala', 6.4, 0.02, 3.4, 0, (6.0, 3, 7.0), 'Kitchen')
    spot('toca', 3.2, 0, -5.4, 0, (1.4, 2, 0), 'zumbi')
    spot('toca', -4.4, 0, 1.6, 0, (1.0, 1, 0), 'eco_nadir')
    fogueira(k, 0, 0.6)
    fecha_lugar('abismo_d_espera', 'Campo de Espera', 1)
    return [('geral', (14, 8, 15), (0, 1.4, -2), 22), ('frente', (0.6, 1.8, 12.6), (0, 1.8, -4), 16), ('tras', (-12, 6, -14), (0, 1, 0), 22), ('fogueira', (3.6, 1.8, 4.6), (-2.0, 0.8, -2.6), 16)]


def fogueira(k, x, z):
    for i in range(10):
        a = math.tau * i / 10
        k.rock(x + math.cos(a) * 0.62, 0.07, z + math.sin(a) * 0.62, 0.16, rocha_cores[i % 3], 200 + i)
    for a in (0.2, 1.3, 2.4): k.tube((x - math.cos(a) * 0.45, 0.06, z - math.sin(a) * 0.45), (x + math.cos(a) * 0.42, 0.24, z + math.sin(a) * 0.42), 0.06, None, 6, 'Soot')
    spot('fogo', x, 0.0, z, 0, (0.6, 0, 0))


@peca
def dias_pe(p, rng):
    for s in (-1, 1): p.bloco(s * 0.8 - 0.05, -0.2, -0.05, s * 0.8 + 0.05, 1.3, 0.05, 'WoodDark')
    with p.frame(0, 1.75, 0): dias_sem_subir.desenha(p, rng, '044')
    p.solido(-0.95, 0, -0.08, 0.95, 2.3, 0.08)


@peca
def torre_vigia(p, rng, h=5.0, cor='PlankDark'):
    for sx in (-1, 1):
        for sz in (-1, 1): p.barra((sx * 1.6, -0.2, sz * 1.6), (sx * 1.25, h + 2.3, sz * 1.25), 0.2, 0.2, cor)
        for y in (1.6, 3.4):
            q = 1.6 - 0.35 * y / (h + 2.3)
            p.barra((sx * q, y, -q), (sx * q, y, q), 0.12, 0.12, cor)
            p.barra((-q, y, sx * q), (q, y, sx * q), 0.12, 0.12, cor)
        p.barra((sx * 1.55, 0.2, -1.5), (sx * 1.42, 3.4, 1.4), 0.09, 0.09, 'PlankLight')
        p.barra((-1.5, 0.2, sx * 1.55), (1.4, 3.4, sx * 1.42), 0.09, 0.09, 'PlankLight')
    for i in range(9): p.bloco(-1.7, h - 0.12, -1.7 + i * 0.38, 1.7, h, -1.36 + i * 0.38, 'PlankLight' if i % 3 else 'PlankDark')
    for s in (-1, 1):
        p.bloco(s * 1.5 - 0.05, h + 0.9, -1.5, s * 1.5 + 0.05, h + 1.0, 1.5, cor)
        p.bloco(-1.5, h + 0.9, s * 1.5 - 0.05, 1.5 if s < 0 else 0.4, h + 1.0, s * 1.5 + 0.05, cor)
        for k in range(4):
            p.bloco(s * 1.5 - 0.02, h, -1.4 + k * 0.7, s * 1.5 + 0.02, h + 0.9, -0.95 + k * 0.7, 'PlankLight' if k % 2 else cor)
    p.aneis([[(sx * w, y, sz * w) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((h + 2.2, 1.9), (h + 2.3, 1.95), (h + 3.3, 0.1))], 'CastleRoofDark')
    for i in range(14): p.barra((0.75, 0.3 + i * 0.36, 1.86 - i * 0.02), (1.25, 0.3 + i * 0.36, 1.86 - i * 0.02), 0.05, 0.05, 'PlankLight')
    for x in (0.75, 1.25): p.barra((x, 0, 1.88), (x, h + 0.9, 1.6), 0.06, 0.06, cor)
    p.solido(-1.7, h - 0.14, -1.7, 1.7, h, 1.55)
    for sx in (-1, 1):
        for sz in (-1, 1): p.casco([(sx * q + dx, y, sz * q + dz) for q, y in ((1.6, 0), (1.35, h)) for dx in (-0.1, 0.1) for dz in (-0.1, 0.1)])
    p.solido(-1.55, h, -1.55, 1.55, h + 1.0, -1.45)
    for s in (-1, 1): p.solido(s * 1.5 - 0.05, h, -1.5, s * 1.5 + 0.05, h + 1.0, 1.5)
    p.casco([(x, y, z) for x in (0.7, 1.3) for y, z in ((0, 1.95), (0, 2.6), (h, 1.62), (h, 1.55))])
    p.soltos = True


def portaria():
    k = abre_lugar('portaria')
    y = 0.15
    Sala('cabine_n', ret(5.4, 9.8, -4.0, 0.8), y, 2.9, 'posto_n', 'Guarita')
    predio('fora_cabine', (5.4, 9.8, -4.0, 0.8), 3.8, 'Concrete', margem=0.3, base=-0.5, faixas=[(0.7, 'ConcreteDark'), (2.9, 'Concrete'), (3.1, 'CastleRoof')], borda=0.35, grupo='portaria')
    salas['cabine_n'].grupo = 'portaria'
    porta('cabine_n', 'fora_cabine', 5.2, -2.8, 1.2, 2.25)
    janela('cabine_n', 'fora_cabine', 5.2, -0.6, 1.7, y + 1.0, y + 2.1, 2, quebra=0.3)
    janela('cabine_n', 'fora_cabine', 7.6, 1.0, 2.6, y + 1.0, y + 2.1, 3, quebra=0.4)
    levanta()
    lampada('cabine_n', 7.6, -1.6, cor='TorchGlow', alcance=7, forca=1.7, pisca=0.72, ritmo=6)
    b = castelo('marco_arco', 'pedra')
    ABISMO_base.ruina_quebrada[0] = True
    with b.frame(0, 0, 4.4):
        K.muro(b, (7.2, 0.8), (-7.2, 0.8), -0.6, 8.8, 1.64, [(7.2, 5.6, -0.6, 6.4, 'arco')], fora='castelo', dentro='castelo', fecha=(True, True), ruina=[(0.0, 4.6), (0.08, 6.8), (0.2, 9.6), (0.78, 9.6), (0.9, 6.2), (1.0, 3.0)], seed=4)
    ABISMO_base.ruina_quebrada[0] = False
    with b.frame(0, 0, 0):
        K.estatua(b, -5.2, 0, 7.4, 8, s=1.9, arma='espada', h_base=1.0, capa=False)
        K.estatua(b, 5.4, 0, 7.6, -10, s=1.9, arma='espada', h_base=1.0, quebrada=True, capa=False)
    atual[0] = 'marco_portico'
    antes = dict(ZM_molde.alvo)
    m = kit('malha', 'marco_portico')
    usar(m, kit('brilho', 'marco_portico'), kit('vidro', 'marco_portico'), kit('cristal', 'marco_portico'))
    for s in (-1, 1):
        for z in (2.7, 4.8): m.box((s * 3.06, 3.3, z), (0.26, 7.4, 0.26), 'SteelGrayDark', solid=z > 4)
        m.box((s * 3.06, 6.86, 3.75), (0.3, 0.3, 2.5), 'SteelGrayDark')
        for y0 in (1.6, 4.2): m.tube((s * 3.06, y0, 2.7), (s * 3.06, y0 + 2.4, 4.8), 0.05, None, 5, 'Rust')
        m.box((s * 2.9, 7.5, 6.52), (0.16, 0.9, 1.46), 'SteelGrayDark')
    for z in (2.7, 4.8): m.box((0, 6.9, z), (6.4, 0.34, 0.3), 'SteelGrayDark')
    for i in range(5): m.tube((-3.0 + i * 1.5, 6.9, 2.7), (-3.0 + (i + (1 if i < 4 else -1)) * 1.5, 6.9, 4.8), 0.05, None, 4, 'SteelGrayDark')
    m.box((0, 7.5, 7.26), (6.6, 1.15, 0.14), 'CastleRoofDark', bevel=0.02)
    letreiro_lume(0, 7.5, 7.34, 0, seed=2, h=0.78, texto='NADIR', faltam=())
    m.box((0, 7.5, 2.5), (6.0, 0.95, 0.12), 'CastleRoofDark', bevel=0.02)
    letreiro_lume(0, 7.5, 2.43, 180, seed=3, h=0.42, texto='NINGUÉM SAI', cor='NadirRed', faltam=(1,))
    ZM_molde.alvo.update(antes)
    spot('luz', 0, 6.4, 8.6, 10, (11, 2.4, 0.8), 'LumeCyan')
    moveis('portaria')
    posto(8.9, y, -1.8, 270, 3, False)
    par('armario_metal', 'cabine_n', 'n', 8.4, n=2, portas='fe', cor='CastleRoof', seed=6)
    fixa('relogio', 'cabine_n', 's', 9.3, 2.2)
    cancela_n(k, kit('brilho', 'portaria'))
    for i, (x, z, a) in enumerate(((-4.0, -2.0, 84), (-3.8, -7.4, 100), (4.0, -8.4, 78))): P.barreira_concreto(x, 0, z, a, seed=i, quebrada=i == 1)
    P.container(-8.4, 0, -4.6, 0, seed=2, comp=6.0, cor='CastleRoof', texto='TRIAGEM', portas=(108, 108))
    poe('armadura', -8.4, 0.17, -5.6, 0, seed=5, pose='guarda', base=None)
    P.placa(-3.9, 0, 10.8, 0, texto='ZONA MORTA\nVOLTE', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.22)
    P.placa(3.9, 0, 10.8, 0, texto='USO DE MÁSCARA\nOBRIGATÓRIO', simbolo='mascara', cor='Hazard', letra='Black', montagem='poste', h=0.16)
    espinho(-7.6, 0, 6.6, 0, seed=14, h=3.4, n=7, r=0.42)
    crosta(-6.4, 0, 7.4, 0, seed=15, r=1.3)
    lume(8.8, 0, 5.4, 0, seed=15, h=1.8, n=8)
    P.mala_leve(3.5, 0, 9.0, 30, cor='CastleBanner', seed=1)
    P.mala_leve(-3.3, 0, 1.0, 80, cor='PaintGreen', seed=2)
    P.cone(-2.9, 0, 9.4, 0, seed=1)
    P.cone(2.9, 0, 9.4, 0, seed=2, caido=True)
    pedras(k, ((-11.0, 2.0, 0.9), (11.4, -7.8, 1.1)), 20)
    spot('sala', 7.6, y, -1.6, 0, (3.4, 3, 3.8), 'Military')
    spot('caixa', 6.6, y, 0.22, 180, tag='maleta')
    spot('toca', -5.0, 0, -5.0, 0, (1.0, 1, 0), 'zumbi')
    spot('toca', 0.0, 0, -9.6, 0, (1.5, 1, 0), 'eco_nadir')
    spot('passa', 0, 0, 0, 0, (3.6, 2.6, 22), 'estrada')
    fecha_lugar('abismo_d_portaria', 'Portaria Nadir', 0, True)
    return [('geral', (14, 8, 18), (0, 2.6, 2), 22), ('estrada', (0.3, 1.8, 16), (0, 3.6, 0), 17), ('tras', (0.4, 1.8, -13), (0, 3.6, 2), 17), ('dentro', (5.9, 1.8, -3.4), (9.4, 1.0, 0.4), 14), ('lado', (-12, 5, -12), (0, 2, 2), 20)]


def cancela_n(k, g):
    k.box((3.1, 0.55, -1.0), (0.44, 1.2, 0.5), 'CastleRoof', bevel=0.04, solid=True)
    k.box((3.1, 1.18, -1.0), (0.3, 0.16, 0.36), 'MetalDark', bevel=0.03)
    with k.frame(3.1, 1.2, -1.0, 0, 0, -58):
        for i in range(8): k.box((-0.35 - i * 0.62, 0, 0), (0.62, 0.13, 0.08), 'HullRed' if i % 2 else 'EyeWhite')
        k.box((0.5, 0, 0), (0.7, 0.3, 0.2), 'MetalDark', bevel=0.03)
    k.box((-3.1, 0.5, -1.0), (0.16, 1.1, 0.16), 'MetalDark', bevel=0.02)


lugares = dict(portaria=portaria, boca=boca, escavacao=escavacao, bombeio=bombeio, espera=espera)


if __name__ == '__main__':
    opcoes = args()
    for nome in [o for o in opcoes if o in lugares] or list(lugares):
        vistas = lugares[nome]()
        tri = 0
        for o in bpy.data.objects:
            if o.type == 'MESH' and not o.name.startswith('solido'):
                o.data.calc_loop_triangles()
                tri += len(o.data.loop_triangles)
        for q in Kit.pecas:
            longe_ = max(math.hypot(c[0], c[-1]) for c in q.cantos)
            if longe_ > 12.95: print('LONGE', nome, q.nome, round(longe_, 2), tuple(round(v, 1) for v in tuple(q.centro)))
        print('LUGAR', nome, 'triangulos', tri, 'solidos', len(Kit.solids), 'luzes', sum(o.name.startswith('luz;') for o in bpy.data.objects))
        if 'foto' in opcoes: abismo.fotografa('lug_' + nome, vistas, inteiro=True)
