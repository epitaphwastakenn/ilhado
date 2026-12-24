import sys
from ZM_deserto_fora import *
from ZM_entulho import barraca, estacao_medida
import ZM_deserto_planta as planta_

faixa_casa = [(0.7, 'SandstoneDark')]


def abre_lugar(nome):
    comeca('deserto')
    limpa()
    Kit.pecas.clear()
    atual[0] = nome
    usar(kit('malha', nome), kit('brilho', nome), kit('vidro', nome), kit('cristal', nome))
    return kit('malha', nome)


def fecha_lugar(arquivo, titulo, perigo, portao=False):
    for v in ligacoes:
        if v.tipo == 'folha': spot('folha', v.centro.x, v.y + 0.013, v.centro.z, v.yaw, (v.w - 0.06, v.h - 0.045, 0), v.mais['folha'])
        if v.tipo == 'porta': spot('passa', v.centro.x, v.y, v.centro.z, v.yaw, (v.w, v.h, v.prof + 1.2), 'porta')
    for chave, k in list(kits.items()): k.bake(34 if chave.startswith('malha') else None)
    fecha(arquivo, titulo, perigo, portao, raio=13)


def moveis(nome):
    g = nome + '_moveis'
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    atual[0] = g


def levanta():
    for nome in list(salas): cobre(nome) if nome.startswith('fora_') else ergue(nome)
    molduras()


def pedras(k, lista, semente=0):
    for i, (x, z, r) in enumerate(lista): k.rock(x, r * 0.12, z, r, ('RedRock', 'Sandstone', 'RedRockDark')[i % 3], semente + i)


def radar():
    k = abre_lugar('posto')
    y = 0.15
    Sala('comando', ret(-5.4, 0.4, -9.4, -3.0), y, 3.0, 'operacao', 'Comando', piso='FloorTile', junta='ConcreteDark')
    Sala('alojamento', ret(0.8, 5.0, -9.4, -3.0), y, 3.0, 'escritorio', 'Alojamento', piso='PlankDark', junta='CharLeatherDark')
    predio('fora_radar', ret_caixa(-5.4, 5.0, -9.4, -3.0), 3.95, 'AdobeLight', margem=0.35, base=-0.5, faixas=faixa_casa, borda=0.4, grupo='posto')
    for q in ('comando', 'alojamento'): salas[q].grupo = 'posto'
    porta('comando', 'fora_radar', -1.2, -2.8, 1.4, 2.3)
    janela('comando', 'fora_radar', -3.8, -2.8, 2.0, y + 1.0, y + 2.1, 2, quebra=0.5)
    janela('comando', 'fora_radar', -5.6, -6.2, 2.0, y + 1.0, y + 2.1, 2, quebra=0.3)
    janela('alojamento', 'fora_radar', 5.2, -6.2, 1.6, y + 1.0, y + 2.1, 2, quebra=0.4)
    porta('comando', 'alojamento', 0.6, -4.6, 1.2, 2.2, tipo='folha', folha='metal')
    levanta()
    lampada('comando', -2.6, -6.2, cor='Flash', alcance=8, forca=1.7, pisca=0.3)
    lampada('alojamento', 2.9, -6.2, cor='Fire', alcance=6, forca=1.4, pisca=0.1, tipo='pendente')
    moveis('posto')
    P.painel_controle(-3.6, y, -8.9, 0, seed=1, w=2.4, ligado=True)
    poe('cadeira_giratoria', -3.5, y, -7.7, 190, seed=2)
    mesa_radar(-1.6, y, -6.6)
    P.esqueleto(-3.6, y + 0.009, -4.6, 60, seed=4, roupa='jaleco')
    par('arquivo_gaveta', 'comando', 'n', -0.7, n=2, seed=3, abertas=(None, 1))
    fixa('relogio', 'comando', 'n', -1.8, 2.4)
    P.papeis(-2.6, y, -4.9 + 0.9, 0, r=0.6, n=4, seed=3)
    P.beliche(4.35, y, -8.2, 0, seed=2)
    P.cama_ferro(1.6, y, -8.2, 0, seed=3)
    par('armario_metal', 'alojamento', 'l', -4.2, n=2, portas='fa', cor='ClothOlive', seed=4)
    spot('caixa', -4.6, y, -3.9, 90, tag='maleta')
    spot('sala', -2.5, y, -6.0, 0, (4.6, 3, 5.0), 'Office')
    spot('sala', 2.9, y, -5.6, 0, (3.4, 3, 4.2), 'Bedroom')
    spot('toca', -1.6, y, -4.4, 0, (1.0, 1, 0), 'cientista')
    spot('toca', 5.6, 0, 4.0, 0, (2.0, 1, 0), 'corredor')
    atual[0] = 'marco_radar'
    m = kit('malha', 'marco_radar')
    teto_ = 3.55
    antena_grande(m, kit('brilho', 'marco_radar'), -1.2, teto_, -6.2)
    moveis('posto')
    P.escada_metal(6.1, 0, -9.5, 0, h=teto_ + 0.02, w=1.0)
    k = kit('malha', 'posto')
    bloco(k, (5.37, teto_ - 0.1, -4.34), (6.62, teto_ + 0.16, -3.1), 'MetalPlateDark', topo='MetalPlate')
    for z in (-4.2, -3.24): k.box((6.5, (teto_ - 0.1) / 2, z), (0.1, teto_ - 0.12, 0.1), 'MetalPlateDark', solid=True)
    corre(k, [(6.56, teto_ + 0.16, -4.28), (6.56, teto_ + 0.16, -3.16), (5.46, teto_ + 0.16, -3.16)], 'Hazard')
    bloco(k, (4.45, teto_ - 0.02, -4.2), (4.985, teto_ + 0.28, -3.2), 'Concrete', topo='ConcreteDark')
    spot('sala', 2.4, teto_ + 0.01, -7.0, 0, (3.0, 2, 3.0), 'Tools')
    ar_condicionado(3.6, teto_, -4.8, 0, seed=1)
    P.carro_queimado(-7.6, 0, 3.2, 28, seed=5, modelo='jipe', cor='ClothKhaki', queimado=False, detalhe=0.6, batida=0.0, falta=((1, 1),))
    P.torre_luz(7.6, 0, 1.2, 230, h=4.0, acesa=True, alcance=11, forca=2.0) 
    spot('luz', 6.6, 3.6, 0.2, 30, (11, 2.0, 2), 'Flash')
    P.gerador(-9.2, 0, -5.4, 80, seed=1)
    cabo(k, [(-8.4, 0.3, -5.6), (-7.6, 0.04, -5.9), (-6.6, 0.04, -5.6), (-5.72, 0.5, -5.2)], 0.03, 'Rubber')
    P.barril(-9.4, 0, -2.6, 20, seed=1)
    P.barril(-9.9, 0, -1.8, 70, seed=2, cor='HullRed', simbolo='fogo')
    P.placa(-2.9, 0, 9.4, 0, texto='ESTAÇÃO DE\nRADAR', cor='BrassDark', montagem='poste', h=0.2)
    P.esqueleto(3.4, 0.009, 4.4, 130, seed=6, roupa='guarda')
    pedras(k, ((-9.4, -7.6, 0.9), (9.8, -5.0, 1.1), (8.8, 7.4, 0.7), (-9.2, 7.0, 0.9)), 170)
    spot('tronco', 7.6, 0, 1.2, 0, (0.8, 0, 0))
    fecha_lugar('deserto_d_radar', 'Estação de Radar', 1)
    return [('geral', (13, 8, 15), (-0.5, 3.0, -4), 24), ('frente', (0.4, 1.8, 11.5), (-0.6, 3.4, -5), 18), ('tras', (-13, 6, -15), (0, 2.5, -4), 24), ('comando', (-0.2, 1.75, -3.4), (-4.4, 1.0, -9), 15), ('comando2', (-4.9, 1.75, -8.9), (-0.4, 1.0, -3.4), 15), ('quarto', (1.2, 1.75, -3.5), (4.6, 0.9, -9), 15)]


def mesa_radar(x, y, z):
    k, g = ZM_molde.alvo['k'], ZM_molde.alvo['g']
    with k.frame(x, y, z):
        anel_ = lambda r, h, n=16: [(math.cos(math.tau * i / n) * r, h, math.sin(math.tau * i / n) * r) for i in range(n)]
        k.rings([anel_(0.5, 0), anel_(0.5, 0.08), anel_(0.42, 0.12), anel_(0.42, 0.72), anel_(0.62, 0.82), anel_(0.62, 0.92), anel_(0.52, 0.94), anel_(0.52, 0.9)], lambda i, s: 'MetalDark' if i in (0, 1, 5, 6) else 'PlasterMint', (False, False))
        g.push(k.m)
        g.rings([anel_(0.52, 0.9), anel_(0.02, 0.9)], 'ToxicDark', (False, False))
        for i in range(5): g.box((math.cos(i * 2.1) * (0.12 + 0.07 * i), 0.908, math.sin(i * 2.1) * (0.12 + 0.07 * i)), (0.05, 0.012, 0.05), 'ToxicGlow')
        g.box((0.17, 0.908, 0.1), (0.4, 0.008, 0.02), 'ToxicGlow', (-30, 0, 0))
        g.stack.pop()
        k.solid(k.m, anel_(0.6, 0, 8) + anel_(0.6, 0.92, 8))


def antena_grande(m, g, x, y, z):
    anel_ = lambda r, h, n=16: [(x + math.cos(math.tau * i / n) * r, h, z + math.sin(math.tau * i / n) * r) for i in range(n)]
    m.rings([anel_(1.7, y - 0.05), anel_(1.4, y + 1.1), anel_(1.0, y + 1.1), anel_(1.0, y + 1.7)], lambda i, s: 'Concrete' if i < 2 else 'MetalPlateDark', (False, True))
    m.solid(m.m, anel_(1.7, y, 8) + anel_(1.0, y + 1.7, 8))
    m.box((x, y + 2.35, z), (1.9, 1.35, 1.5), 'EyeWhite', bevel=0.12, solid=True)
    for s in (-1, 1): m.box((x + s * 1.05, y + 2.7, z), (0.22, 1.5, 0.7), 'JumpOrange', bevel=0.05)
    with m.frame(x, y + 3.5, z, 28, -36, 0):
        n, perfil = 24, [(0.06, 0.55), (1.4, 0.72), (2.8, 1.3), (4.3, 2.35)]
        frente = [[(math.cos(math.tau * i / n) * r, math.sin(math.tau * i / n) * r, zz) for i in range(n)] for r, zz in perfil]
        fundo_ = [[(q[0] * 1.004, q[1] * 1.004, q[2] - 0.13) for q in anel] for anel in frente]
        falta = {(2, 5), (2, 6), (1, 6), (2, 17)}
        for i in range(3):
            for q in range(n):
                if (i, q) in falta: continue
                r = (q + 1) % n
                a, b = [frente[i][q], frente[i][r], frente[i + 1][r], frente[i + 1][q]], [fundo_[i][q], fundo_[i][r], fundo_[i + 1][r], fundo_[i + 1][q]]
                plana(m, a, 'EyeWhite', (0, 0, 1), True)
                plana(m, b, 'MetalPlate', (0, 0, -1), True)
                for (vi, vq), (c, d) in (((i, (q - 1) % n), (0, 3)), ((i, r), (1, 2)), ((i + 1, q), (3, 2))):
                    if vi == 3 or (vi, vq) in falta:
                        lado = (Vector(a[c]) + Vector(a[d])) / 2 - (Vector(a[0]) + Vector(a[2])) / 2
                        plana(m, [a[c], a[d], b[d], b[c]], 'HullRed' if vi == 3 else 'MetalPlateDark', lado)
        for q in range(0, n, 4): m.path([Vector(fundo_[i][q]) + Vector((0, 0, -0.05)) for i in range(4)], 0.05, 5, 'MetalPlateDark')
        for q in (2, 10, 19): m.tube(Vector(frente[2][q]) + Vector((0, 0, -0.05)), (0, 0, 3.5), 0.045, None, 5, 'MetalPlateDark')
        m.tube((0, 0, 3.3), (0, 0, 3.95), 0.2, 0.13, 10, 'HullRed')
        m.tube((0, 0, -0.5), (0, 0, 0.6), 0.42, 0.75, 12, 'MetalPlateDark')
    g.blob((x + 0.6, y + 3.12, z + 0.5), 0.1, 'Red', 1)


@P.peca
def manequim(p, rng, pose='pe', roupa='ClothRed', calca='ClothNavy', pele='PlasterPeach', cabelo=None, queimado=False):
    if queimado: roupa, calca, pele = 'Soot', 'CharLeatherDark', 'RotSkinDark'
    base = 0.0
    if pose == 'pe':
        p.torno([(0.2, 0), (0.2, 0.02), (0.03, 0.03)], 'MetalDark', 14)
        quadril, joelhos, pes = 0.92, [(s * 0.09, 0.5, 0.02) for s in (-1, 1)], [(s * 0.09, 0.08, 0.0) for s in (-1, 1)]
    else: quadril, joelhos, pes = 0.56, [(s * 0.1, 0.54, 0.42) for s in (-1, 1)], [(s * 0.1, 0.09, 0.44) for s in (-1, 1)]
    p.torno(([(0.05, quadril - 0.125), (0.125, quadril - 0.095)] if pose == 'pe' else [(0.12, quadril - 0.088)]) + [(0.155, quadril - 0.02), (0.125, quadril + 0.13)], calca, 12)
    p.torno([(0.12, quadril + 0.115), (0.13, quadril + 0.22), (0.17, quadril + 0.4), (0.165, quadril + 0.47), (0.12, quadril + 0.53), (0.055, quadril + 0.555)], roupa, 12)
    p.torno([(0.05, quadril + 0.54), (0.045, quadril + 0.64)], pele, 8)
    p.bola((0, quadril + 0.76, 0.01), (0.095, 0.13, 0.11), pele, 1)
    p.bloco(-0.012, quadril + 0.73, 0.105, 0.012, quadril + 0.77, 0.13, pele, 0.004)
    if cabelo: p.bola((0, quadril + 0.79, -0.022), (0.108, 0.125, 0.112), cabelo, 1, chao=-0.055)
    for s, j, t in zip((-1, 1), joelhos, pes):
        p.cano([(s * 0.066, quadril + 0.03, 0.0), (s * 0.084, quadril - (0.1 if pose == 'pe' else 0.03), 0.0 if pose == 'pe' else 0.11), j, t], [0.06, 0.07, 0.056, 0.042], calca, 8)
        p.bloco(t[0] - 0.045, max(0.021 if pose == 'pe' else 0.0, t[1] - 0.09), t[2] - 0.07, t[0] + 0.045, t[1] + 0.0, t[2] + 0.17, 'ClothBlack', 0.015)
    if pose == 'pe': maos = [((s * 0.24, quadril + 0.22, 0.02), (s * 0.25, quadril - 0.02, 0.08)) for s in (-1, 1)]
    elif pose == 'mesa': maos = [((s * 0.24, quadril + 0.24, 0.06), (s * 0.15, quadril + 0.24, 0.3)) for s in (-1, 1)]
    else: maos = [((s * 0.23, quadril + 0.22, 0.02), (s * 0.14, quadril + 0.1, 0.24)) for s in (-1, 1)]
    for s, (c, h) in zip((-1, 1), maos):
        p.bola((s * 0.172, quadril + 0.445, 0), (0.06, 0.066, 0.06), roupa, 1)
        p.cano([(s * 0.168, quadril + 0.46, 0), (s * 0.196, quadril + 0.39, 0.004), c, h], [0.046, 0.053, 0.045, 0.033], roupa, 8)
        p.bola(h, (0.036, 0.036, 0.05), pele, 0)


@P.peca
def sofa_velho(p, rng, w=1.9, cor='PaintGreen'):
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.12) - 0.03, 0, sz * 0.3 - 0.03, sx * (w / 2 - 0.12) + 0.03, 0.12, sz * 0.3 + 0.03, 'WoodDark')
    p.bloco(-w / 2, 0.12, -0.42, w / 2, 0.36, 0.42, cor, 0.04)
    p.bloco(-w / 2 + 0.18, 0.34, -0.44, w / 2 - 0.18, 0.88, -0.2, cor, 0.07)
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.1) - 0.1, 0.34, -0.43, s * (w / 2 - 0.1) + 0.1, 0.62, 0.42, cor, 0.06)
    for i in range(2): p.bloco((i - 1) * (w - 0.42) / 2 + 0.01, 0.35, -0.21, i * (w - 0.42) / 2 - 0.01, 0.48, 0.41, P.mv.tom(cor), 0.045)
    p.solido(-w / 2, 0, -0.44, w / 2, 0.5, 0.42)
    p.solido(-w / 2, 0, -0.44, w / 2, 0.88, -0.2)


@P.peca
def televisor(p, rng, movel=True):
    if movel:
        p.bloco(-0.5, 0.1, -0.22, 0.5, 0.52, 0.22, 'WoodDark', 0.012)
        for sx in (-1, 1):
            for sz in (-1, 1): p.bloco(sx * 0.44 - 0.02, 0, sz * 0.17 - 0.02, sx * 0.44 + 0.02, 0.1, sz * 0.17 + 0.02, 'WoodDark')
        for s in (-1, 1): p.bloco(s * 0.245 - 0.225, 0.14, 0.215, s * 0.245 + 0.225, 0.48, 0.232, 'WoodLight', 0.006)
    y = 0.52 if movel else 0.0
    p.bloco(-0.33, y, -0.2, 0.33, y + 0.48, 0.2, 'PlankDark', 0.02)
    p.bloco(-0.28, y + 0.06, 0.195, 0.15, y + 0.42, 0.21, 'ClothBlack', 0.02)
    p.bloco(-0.245, y + 0.095, 0.205, 0.115, y + 0.385, 0.2185, 'CharLens', 0.02)
    for i in range(2): p.torno([(0.032, 0.2), (0.028, 0.228)], 'Brass', 10, (0.24, y + 0.34 - i * 0.1, 0), 'z')
    for s in (-1, 1): p.cano([(0, y + 0.47, -0.05), (s * 0.24, y + 0.88, -0.08)], 0.007, 'MetalLight', 5)
    p.solido(-0.5, 0, -0.22, 0.5, y + 0.48, 0.22)


@P.peca
def mesa_jantar(p, rng, w=1.7, d=0.95, h=0.75):
    p.bloco(-w / 2, h - 0.04, -d / 2, w / 2, h, d / 2, 'WoodLight', 0.012)
    p.bloco(-w / 2 + 0.08, h - 0.12, -d / 2 + 0.08, w / 2 - 0.08, h - 0.04, d / 2 - 0.08, 'WoodDark')
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.022, 0), (0.035, h - 0.12)], 'WoodDark', 8, (sx * (w / 2 - 0.12), 0, sz * (d / 2 - 0.12)))
    for x, z in ((-0.42, 0.28), (0.42, 0.28), (-0.42, -0.28), (0.42, -0.28)):
        p.torno([(0.07, h), (0.125, h + 0.016), (0.115, h + 0.016), (0.065, h + 0.007)], 'EyeWhite', 12, (x, 0, z))
        p.torno([(0.028, h), (0.032, h + 0.1), (0.026, h + 0.1), (0.024, h + 0.02)], 'PlasterSky', 8, (x + 0.19, 0, z))
    p.torno([(0.09, h), (0.15, h + 0.07), (0.14, h + 0.07), (0.08, h + 0.015)], 'JumpOrange', 12)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@P.peca
def cerca_branca(p, rng, comp=3.0, cor='EyeWhite', quebra=0.0):
    n = round(comp / 0.19)
    for y in (0.28, 0.66): p.bloco(-comp / 2, y, -0.035, comp / 2, y + 0.07, -0.012, cor)
    for i in range(n):
        if rng.random() < quebra: continue
        x = -comp / 2 + (i + 0.5) * comp / n
        alto = 0.92 + 0.02 * (i % 2)
        p.prisma([(x - 0.045, 0.03), (x + 0.045, 0.03), (x + 0.045, alto - 0.07), (x, alto), (x - 0.045, alto - 0.07)], 'z', -0.012, 0.012, cor)
    for s in (-1, 1): p.bloco(s * (comp / 2 - 0.05) - 0.04, -0.2, -0.115, s * (comp / 2 - 0.05) + 0.04, 0.86, -0.035, cor)
    p.solido(-comp / 2, 0, -0.1, comp / 2, 0.94, 0.02)


def casa_modelo():
    k = abre_lugar('casa')
    y = 0.15
    estilo('lar', piso='WoodLight', ladrilho=0.9, junta='WoodDark', parede='PlasterMint', faixas=[(0.95, 'EyeWhite'), (1.0, 'PlasterMint')], teto='PlasterWhite', rodape='EyeWhite', moldura='EyeWhite')
    Sala('sala_casa', ret(-5.0, 1.0, -4.6, 1.4), y, 2.75, 'lar', 'Sala')
    Sala('quarto_casa', ret(1.35, 5.0, -1.4, 1.4), y, 2.75, 'lar', 'Quarto', parede='PlasterPink', faixas=[])
    Sala('cozinha_casa', ret(1.35, 5.0, -4.6, -1.75), y, 2.75, 'lar', 'Cozinha', parede='PlasterCream', piso='FloorTile', piso2='PlasterOchre', junta=None, faixas=[(1.3, 'EyeWhite'), (1.36, 'JumpOrange')])
    predio('fora_casa', ret_caixa(-5.0, 5.0, -4.6, 1.4), 2.95, 'PlasterCream', margem=0.3, base=-0.4, faixas=[(0.55, 'Brick')], borda=0.0, telhado='PlankDark', grupo='casa')
    for q in ('sala_casa', 'quarto_casa', 'cozinha_casa'): salas[q].grupo = 'casa'
    porta('sala_casa', 'fora_casa', -0.6, 1.6, 1.2, 2.2)
    janela('sala_casa', 'fora_casa', -3.3, 1.6, 2.0, y + 0.9, y + 2.1, 2, 2, quebra=0.5)
    janela('sala_casa', 'fora_casa', -5.2, -1.6, 1.8, y + 0.9, y + 2.1, 2, 2, quebra=0.3)
    janela('quarto_casa', 'fora_casa', 3.2, 1.6, 1.6, y + 0.9, y + 2.1, 2, 2, quebra=0.4)
    janela('cozinha_casa', 'fora_casa', 5.2, -3.2, 1.4, y + 1.05, y + 2.1, 2, 2, quebra=0.4)
    porta('sala_casa', 'cozinha_casa', 1.2, -3.2, 1.2, 2.15)
    porta('sala_casa', 'quarto_casa', 1.2, 0.2, 1.1, 2.15, tipo='folha', folha='madeira')
    levanta()
    telhado_casa(k)
    lampada('sala_casa', -2.4, -1.8, cor='Fire', alcance=8, forca=1.7, pisca=0.06, tipo='pendente')
    lampada('cozinha_casa', 3.2, -3.2, cor='Flash', alcance=6, forca=1.5, pisca=0.72, ritmo=6, comp=0.9)
    moveis('casa')
    P.catalogo['mesa_jantar'](-2.6, y, -2.9, 0)
    for x, z, a, r, c, cab in ((-3.02, -3.72, 0, 'ClothNavy', 'ClothGray', 'CharLeatherDark'), (-2.18, -3.72, 0, 'ClothRed', 'ClothRed', 'BlossomYellowDark'), (-3.02, -2.08, 180, 'ClothYellow', 'Denim', 'BlossomYellowDark')):
        P.cadeira_madeira(x, y, z, a)
        manequim(x, y + 0.012, z + (0.04 if a == 0 else -0.04), a, pose='mesa', roupa=r, calca=c, cabelo=cab, seed=int(x * 9))
    P.cadeira_madeira(-2.18, y, -2.08, 180 + 24)
    sofa_velho(-3.4, y, 0.62, 180)
    televisor(-0.2, y, -4.3, 0)
    manequim(-0.8, y, -0.5, 200, roupa='ClothWhite', calca='ClothBrown', cabelo='CharLeatherDark', seed=5)
    fixa('relogio', 'sala_casa', 'n', -2.6, 2.05)
    P.bancada_inox(2.75, y, -4.6 + 0.4, 0, w=2.2, d=0.6, cuba=True, seed=2)
    P.geladeira_industrial(4.55, y, -2.2, 180, portas=1, h=1.7, cor='PlasterMint')
    manequim(2.6, y, -3.3, 180, roupa='JumpOrange', calca='EyeWhite', cabelo='TimberRed', seed=6)
    P.cama_ferro(4.4, y, -0.3, 0, seed=4, manta='PlasterSky')
    par('estante_livros', 'quarto_casa', 'n', 2.4, w=1.2, h=1.7, seed=5)
    spot('caixa', 2.1, y, 0.8, 180, tag='maleta')
    spot('sala', -2.2, y, -1.4, 0, (5, 3, 5), 'Kitchen')
    spot('sala', 3.2, y, 0, 0, (3, 2, 2.2), 'Bedroom')
    spot('toca', -4.0, 0, 5.0, 0, (1.5, 1, 0), 'corredor')
    spot('toca', -1.4, y, -1.2, 0, (0.7, 1, 0), 'zumbi')
    for x, a in ((-7.4, 0), (-4.2, 0), (4.0, 0), (7.2, 0)): cerca_branca(x, 0, 8.4, a, seed=int(x) + 9, quebra=0.12 if x > 0 else 0.3)
    for z in (6.8, 3.6): cerca_branca(-9.0, 0, z, 90, seed=int(z), quebra=0.2)
    manequim(2.4, 0.0, 6.2, 200, roupa='ClothGreen', calca='ClothKhaki', queimado=True, seed=7)
    manequim(-6.6, 0.0, 4.4, 140, roupa='ClothBlue', calca='ClothGray', cabelo='CharLeatherDark', seed=8)
    P.carro_queimado(8.4, 0, 1.6, 6, seed=9, modelo='carro', cor='PlasterMint', queimado=True, detalhe=1.0, batida=0.0, falta=())
    poste_luz(-9.6, 0, 1.4, 60, aceso=True)
    P.placa(-1.9, 0, 9.4, 0, texto='CASA MODELO 4\nNÃO ENTRE', cor='HullRed', montagem='poste', h=0.16)
    estacao_medida(-8.2, -0.02, -3.0, 40)
    pedras(kit('malha', 'casa_moveis'), ((-9.2, -6.8, 1.0), (9.4, -6.2, 1.1), (9.8, 5.4, 0.6)), 270)
    fecha_lugar('deserto_d_casa', 'Casa Modelo', 1)
    return [('geral', (12, 8, 15), (0, 1.5, -1), 24), ('frente', (-0.4, 1.7, 12), (-0.4, 1.6, 0), 18), ('tras', (-12, 7, -13), (0, 1.5, -1), 24), ('sala', (0.4, 1.75, 0.8), (-3.6, 0.9, -4), 15), ('sala2', (-4.5, 1.75, -4.1), (0, 0.9, 1), 15), ('cozinha', (1.7, 1.75, -2.2), (4.6, 0.8, -4.4), 14), ('quarto', (1.8, 1.75, 1.0), (4.8, 0.6, -1), 14)]


def telhado_casa(k):
    x0, x1, z0, z1, y, alto = -5.8, 5.8, -5.5, 2.3, 2.95, 1.9
    meio = (z0 + z1) / 2
    t = 0.14
    faltam = {(1, 4), (1, 5), (0, 8)}
    n = 11
    for lado, zb in ((0, z0), (1, z1)):
        for i in range(n):
            a, b = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            if (lado, i) in faltam: continue
            q = [(a, y - 0.18, zb), (b, y - 0.18, zb), (b, y + alto, meio), (a, y + alto, meio)]
            cima_ = [(x, yy + t, z) for x, yy, z in q]
            n_ = (0, 1, -1 if lado == 0 else 1)
            plana(k, cima_, 'RoofShingle' if i % 2 else 'RoofShingleDark', n_)
            plana(k, q, 'PlankDark', (0, -1, 0))
            plana(k, [q[0], q[1], cima_[1], cima_[0]], 'EyeWhite', (0, 0, -1 if lado == 0 else 1))
            for j, (c, d) in ((i - 1, (0, 3)), (i + 1, (1, 2))):
                if j in (-1, n) or (lado, j) in faltam: plana(k, [q[c], q[d], cima_[d], cima_[c]], 'EyeWhite' if j in (-1, n) else 'PlankLight', (-1 if j < i else 1, 0, 0))
        for a, b in ((x0, x1),): k.solid(k.m, [(x, yy, z) for x in (a, b) for yy, z in ((y - 0.18, zb), (y - 0.04, zb), (y + alto, meio), (y + alto + t, meio))])
    k.box((0, y + alto + t, meio), (x1 - x0 + 0.02, 0.1, 0.34), 'RoofShingleDark', bevel=0.02)
    for x, s in ((-5.3, -1), (5.3, 1)):
        for dx, nx in ((0, s), (-s * 0.1, -s)): plana(k, [(x + dx, y - 0.04, z0 + 0.62), (x + dx, y - 0.04, z1 - 0.62), (x + dx, y + alto - 0.02, meio)], 'PlasterCream', (nx, 0, 0))
    for z, s in ((z0 + 0.6, -1), (z1 - 0.6, 1)):
        fundo_, dentro_ = z - s * 0.1, y + 0.135
        plana(k, [(-5.295, y, z), (5.295, y, z), (5.295, dentro_, z), (-5.295, dentro_, z)], 'PlasterCream', (0, 0, s))
        plana(k, [(-5.295, y, fundo_), (5.295, y, fundo_), (5.295, dentro_, fundo_), (-5.295, dentro_, fundo_)], 'PlasterCream', (0, 0, -s))
        plana(k, [(-5.295, dentro_, z), (5.295, dentro_, z), (5.295, dentro_, fundo_), (-5.295, dentro_, fundo_)], 'PlankLight', (0, 1, 0))
    for i in range(1, n): k.box((x0 + (x1 - x0) * i / n, y + alto * 0.5 - 0.1, meio), (0.07, 0.1, 3.98), 'WoodDark')


def acampamento():
    k = abre_lugar('campo')
    P.helicoptero_caido(-2.2, 0.03, -4.4, 118, seed=1, cor='EyeWhite', detalhe=1.0, tomba=10)
    marca_queimada(k, -2.6, -4.6, 5.2)
    barraca(5.8, -0.02, -6.4, 210, 1, cor='JumpOrange')
    barraca(8.6, -0.02, -2.2, 260, 2, cor='ClothKhaki')
    P.mesa_lab(4.8, 0.0, 2.4, 200, w=1.8, pia=False, seed=5)
    P.estante_amostras(7.6, 0.0, 3.2, 270, seed=2, tipo='testemunhos', camada=0, n=6)
    P.caixote(6.6, 0, 5.8, 20, seed=1, s=0.9, texto='AMOSTRAS')
    P.caixote(7.5, 0, 6.4, 48, seed=2, s=0.8)
    P.caixote(6.7, 0.93, 5.85, 34, seed=3, s=0.6)
    P.torre_luz(1.6, 0, 6.6, 160, h=4.0, acesa=True)
    spot('luz', 1.4, 3.6, 5.4, 25, (12, 2.2, 2), 'Flash')
    P.gerador(-1.2, 0, 8.2, 10, seed=2, ligado=True, luz=False)
    fogueira(k, kit('brilho', 'campo'), 3.8, -1.6)
    for x, z, a in ((2.4, -1.2, 80), (4.2, -3.0, 350)): P.cadeira(x, 0.0, z, a, seed=int(x), cor='JumpOrange')
    P.esqueleto(1.0, 0.009, 1.4, 40, seed=5, roupa='jaleco', pose='bracos')
    P.esqueleto(-5.0, 0.009, 2.8, 120, seed=6, roupa='soldado')
    P.mala(2.6, 0, 3.2, 70, seed=3, estado='aberta')
    estacao_medida(-6.6, -0.02, 5.8, 30)
    P.cristal(-8.4, 0, -8.0, 0, seed=4, n=7, h=1.4)
    P.cristal(8.9, 0, -7.6, 60, seed=5, n=6, h=1.1)
    P.placa(-3.0, 0, 10.0, 0, texto='CAMPO DE\nCOLETA', cor='BrassDark', montagem='poste', h=0.2)
    P.barril(-3.0, 0, 7.4, 30, seed=6)
    spot('caixa', 3.6, 0, 5.4, 200, tag='maleta')
    spot('caixa', -8.4, 0, 1.8, 90, tag='maleta')
    spot('sala', 4.5, 0, 0.5, 0, (7, 5, 8), 'Tools')
    spot('toca', -8.0, 0, 6.4, 0, (2.0, 1, 0), 'parasita')
    spot('toca', 9.0, 0, 7.8, 0, (1.5, 1, 0), 'zumbi')
    pedras(k, ((-10.6, -2.6, 1.0), (10.8, 1.2, 0.8), (-9.0, 7.6, 0.8), (3.6, -10.4, 1.0)), 370)
    fecha_lugar('deserto_d_campo', 'Campo de Coleta', 2)
    return [('geral', (14, 9, 15), (0, 1.0, 0), 24), ('frente', (0.4, 1.8, 12.4), (0, 1.2, -2), 18), ('tras', (-12, 6, -13), (0, 1, 0), 24), ('perto', (6.4, 1.8, 1.2), (-2.6, 1.2, -4.6), 18), ('mesa', (1.6, 1.7, 0.6), (7, 0.8, 3.4), 18)]


def marca_queimada(k, x, z, r):
    rng = random.Random(3)
    n = 22
    for escala, cor, dy in ((1.0, 'CharLeatherDark', 0.0), (0.7, 'Soot', 0.008)):
        c = k.vert((x, 0.025 + dy, z))
        vs = [k.vert((x + math.cos(math.tau * i / n) * r * escala * rng.uniform(0.8, 1.05), 0.025 + dy if escala < 1 else 0.012, z + math.sin(math.tau * i / n) * r * escala * rng.uniform(0.8, 1.05))) for i in range(n)]
        for i in range(n):
            f = k.bm.faces.new((vs[i - 1], vs[i], c))
            f.material_index = k.slot(cor)
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()


def fogueira(k, g, x, z):
    for i in range(8):
        a = math.tau * i / 8
        k.rock(x + math.cos(a) * 0.42, 0.05, z + math.sin(a) * 0.42, 0.13, ('StoneBlock', 'StoneBlockDark')[i % 2], i, False)
    for i in range(4):
        a = math.tau * i / 4 + 0.3
        k.tube((x + math.cos(a) * 0.34, 0.03, z + math.sin(a) * 0.34), (x - math.cos(a) * 0.05, 0.24, z - math.sin(a) * 0.05), 0.045, 0.035, 6, 'Soot')
    k.blob((x, 0.02, z), (0.3, 0.05, 0.3), 'Cinder', 1, 0.1, 2)


def guarita():
    k = abre_lugar('guarita')
    y = 0.15
    Sala('cabine_guarita', ret(4.2, 8.8, -3.2, 1.4), y, 2.8, 'operacao', 'Guarita', piso='FloorTile', junta='ConcreteDark')
    predio('fora_guarita', ret_caixa(4.2, 8.8, -3.2, 1.4), 3.7, 'AdobeLight', margem=0.3, base=-0.5, faixas=faixa_casa, borda=0.35, grupo='guarita')
    salas['cabine_guarita'].grupo = 'guarita'
    porta('cabine_guarita', 'fora_guarita', 4.0, -2.0, 1.2, 2.25)
    janela('cabine_guarita', 'fora_guarita', 4.0, 0.2, 1.7, y + 1.0, y + 2.1, 2, quebra=0.3)
    janela('cabine_guarita', 'fora_guarita', 6.5, 1.6, 2.6, y + 1.0, y + 2.1, 3, quebra=0.4)
    levanta()
    lampada('cabine_guarita', 6.5, -0.9, cor='Flash', alcance=7, forca=1.6, pisca=0.72, ritmo=6)
    moveis('guarita')
    posto(6.6, y, 0.9, 180, 3, False)
    par('armario_metal', 'cabine_guarita', 'n', 7.2, n=3, portas='fae', cor='ClothOlive', seed=6)
    P.esqueleto(6.8, y + 0.009, -1.6, 95, seed=7, roupa='guarda')
    fixa('relogio', 'cabine_guarita', 'l', -0.9, 2.2)
    spot('sala', 6.5, y, -0.8, 0, (3.6, 3, 3.6), 'Military')
    cancela(k, kit('brilho', 'guarita'))
    portico(kit('malha', 'marco_portico'))
    for x, z, a in ((-4.6, 6.6, 84), (4.4, 6.8, 96), (-3.9, -7.4, 100), (4.0, -8.2, 78)): P.barreira_concreto(x, 0, z, a, seed=int(x + z) % 5, quebrada=x < 0 and z < 0)
    P.sacos_areia([(-8.6, 0, 3.6), (-5.0, 0, 3.6), (-5.0, 0, 1.4)], fileiras=4)
    P.container(-7.6, 0, -4.2, 0, seed=2, comp=6.0, cor='AirlinerTeal', texto='TRIAGEM', portas=(108, 108))
    P.maca(-7.2, 0.17, -5.4, 0, seed=3)
    P.torre_luz(-10.4, 0, 1.6, 100, h=4.2, acesa=True)
    spot('luz', -9.4, 3.8, 1.6, 30, (12, 2.2, 2), 'Flash')
    P.placa(-3.8, 0, 10.8, 0, texto='ZONA MORTA\nVOLTE', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.22)
    P.placa(3.8, 0, 10.8, 0, texto='USO DE MÁSCARA\nOBRIGATÓRIO', simbolo='mascara', cor='Hazard', letra='Black', montagem='poste', h=0.16)
    P.cone(-2.9, 0, 9.0, 0, seed=1)
    P.cone(2.9, 0, 9.0, 0, seed=2)
    P.mala(3.4, 0, 4.4, 30, seed=7)
    P.mala(-3.3, 0, 8.0, 80, seed=8, cor='PaintGreen', estado='aberta')
    P.carro_queimado(8.2, 0, 5.8, 200, seed=11, modelo='carro', cor='EyeWhite', queimado=False, detalhe=1.0, batida=0.0, falta=())
    spot('caixa', 8.0, y, -0.2, 270, tag='maleta')
    spot('toca', -4.6, 0, -1.6, 0, (1.2, 1, 0), 'zumbi')
    spot('toca', 0.0, 0, -9.0, 0, (1.5, 1, 0), 'zumbi')
    spot('passa', 0, 0, 0, 0, (3.4, 2.4, 22), 'estrada')
    pedras(k, ((-10.0, 6.0, 0.8), (10.0, -5.8, 1.0)), 470)
    fecha_lugar('deserto_d_guarita', 'Posto de Quarentena', 0, True)
    return [('geral', (14, 8, 17), (0, 1.5, 0), 24), ('estrada', (0.3, 1.8, 14), (0, 2.2, 0), 18), ('tras', (0.4, 1.8, -14), (0, 2.2, 0), 18), ('dentro', (4.7, 1.8, -2.7), (8.2, 1.0, 1), 14), ('triagem', (-3.4, 1.8, 1.0), (-7.6, 1.2, -5), 18)]


def cancela(k, g):
    k.box((2.9, 0.55, 2.4), (0.44, 1.2, 0.5), 'JumpOrange', bevel=0.04, solid=True)
    k.box((2.9, 1.18, 2.4), (0.3, 0.16, 0.36), 'MetalDark', bevel=0.03)
    with k.frame(2.9, 1.2, 2.4, 0, 0, -62):
        for i in range(8): k.box((-0.35 - i * 0.62, 0, 0), (0.62, 0.13, 0.08), 'HullRed' if i % 2 else 'EyeWhite')
        k.box((0.5, 0, 0), (0.7, 0.3, 0.2), 'MetalDark', bevel=0.03)
    k.box((-2.9, 0.5, 2.4), (0.16, 1.1, 0.16), 'MetalDark', bevel=0.02)


def portico(m):
    for s in (-1, 1): m.box((s * 3.6, 2.6, 5.0), (0.6, 5.6, 0.6), 'ConcreteDark', bevel=0.06, solid=True)
    m.box((0, 5.6, 5.0), (8.6, 1.1, 0.5), 'SandstoneDark', bevel=0.05, solid=True)
    guarda_ = dict(ZM_molde.alvo)
    usar(m)
    P.catalogo['letreiro_grande'](0, 5.6, 5.255, 0, texto='QUARENTENA', h=0.62, cor='EyeWhite', fundo=0.05)
    P.catalogo['letreiro_grande'](0, 5.6, 4.745, 180, texto='MERIDIANO', h=0.62, cor='EyeWhite', fundo=0.05)
    ZM_molde.alvo.update(guarda_)


lugares = dict(radar=radar, casa=casa_modelo, campo=acampamento, guarita=guarita)


if __name__ == '__main__':
    opcoes = args()
    for nome in [o for o in opcoes if o in lugares] or list(lugares):
        vistas = lugares[nome]()
        tri = 0
        for o in bpy.data.objects:
            if o.type == 'MESH' and not o.name.startswith('solido'):
                o.data.calc_loop_triangles()
                tri += len(o.data.loop_triangles)
        print('LUGAR', nome, 'triangulos', tri, 'solidos', len(Kit.solids))
        if 'foto' in opcoes:
            import ZM_deserto
            base.reliefs['deserto'] = lambda x, z: 0.0
            show_ground(lambda x, z: tuple(c * (0.92 + 0.16 * noise.noise(Vector((x * 0.2, z * 0.2, 0)))) for c in (0.4, 0.28, 0.17)))
            ZM_deserto.fotografa('lug_' + nome, vistas)
