from ABISMO_afundado_base import *

flutua, balanca, gira, desliza, badala = range(5)


def movel(b, peca, x, y, z, yaw=0, modo=balanca, quanto=2.0, periodo=6.0): b.marca('movel', peca, x, y, z, yaw, modo, quanto, periodo)


def barco_vivo(b, x, z, yaw=0, tipo='a', quanto=1.0, periodo=5.6): movel(b, 'cast_barco_' + tipo, x, agua_y, z, yaw, flutua, quanto * 0.5, periodo)


def sino_vivo(b, x, y, z, yaw=0, periodo=300, quanto=16): movel(b, 'cast_sino', x, y, z, yaw, badala, quanto, periodo)


def peca_barco_a(): barco(bloco('barcoa'), 0, -0.08, 0, 0, 0, 0, 1.05, faixa='CastleBanner', lanterna_=True, carga='vela', assoalho=0.17)
def peca_barco_b(): barco(bloco('barcob'), 0, -0.08, 0, 0, 0, 0, 1.0, faixa='CastleRoof', carga='sacos', assoalho=0.17)
def peca_barco_c(): bote_mer(bloco('barcoc'), 0, -0.12, 0)


def peca_sino():
    b = bloco('sinovivo')
    b.k.tijolo(-0.75, -0.16, -0.14, 0.75, 0.16, 0.14, 'WoodDark')
    for s in (-0.45, 0.45): b.d.tijolo(s - 0.05, -0.42, -0.17, s + 0.05, 0.19, 0.17, 'MetalDark')
    b.d.tube((0, -0.16, 0), (0, -0.5, 0), 0.15, None, 6, 'MetalDark')
    perfil = ((0.2, 0.0), (0.5, -0.12), (0.62, -0.5), (0.7, -1.05), (0.98, -1.5), (1.04, -1.62), (0.92, -1.62), (0.6, -1.1), (0.3, -0.3))
    b.k.rings([[(math.cos(math.tau * i / 14) * q, -0.45 + v, math.sin(math.tau * i / 14) * q) for i in range(14)] for q, v in perfil], lambda i, s: 'VerdigrisDark' if i in (1, 4) else 'Verdigris', (True, False), True)
    b.d.tube((0, -0.8, 0), (0.1, -2.05, 0), 0.05, None, 5, 'MetalDark')
    b.d.blob((0.11, -2.1, 0), 0.2, 'MetalDark', 1)


def peca_contrapeso(alto):
    b = bloco('pesovivo')
    b.k.box((0, -alto - 1.7, 0), (1.7, 2.8, 1.7), 'CastleStone', bevel=0.12)
    for yy in (-0.95, 0.95): b.d.box((0, -alto - 1.7 + yy, 0), (1.8, 0.2, 1.8), 'MetalDark')
    for s in (-1, 1): b.d.box((s * 0.5, -alto - 1.7, 0), (0.18, 2.85, 1.78), 'MetalDark')
    emblema_lume(b.g, 0, -alto - 1.8, 0.875, 0.42, 'LumeCyan')
    b.d.tube((0, -alto - 0.3, 0), (0, -alto + 0.05, 0), 0.4, 0.14, 6, 'MetalDark')
    corrente_ferro(b, (0, 0, 0), (0, -alto, 0), 0.62, 'MetalDark', 'd')


def peca_jaula():
    b = bloco('jaula')
    corrente_ferro(b, (0, 0, 0), (0, -2.2, 0), 0.3, 'MetalDark', 'd')
    y0, y1, r = -4.4, -2.3, 0.62
    n = 8
    pt = lambda i, q, y: (math.cos(math.tau * i / n) * q, y, math.sin(math.tau * i / n) * q)
    for i in range(n): b.d.path([pt(i, 0.08, y1 + 0.12), pt(i, r * 0.8, y1 - 0.22), pt(i, r, y1 - 0.8), pt(i, r, y0 + 0.2), pt(i, r * 0.7, y0)], 0.026, 4, 'MetalDark', smooth=False)
    for y, q in ((y1 - 0.24, r * 0.82), (y1 - 1.1, r * 1.01), (y0 + 0.2, r * 1.01)): b.d.rings([[pt(i, q + a, y + c) for i in range(n)] for a, c in ((-0.03, -0.04), (0.03, -0.04), (0.03, 0.04), (-0.03, 0.04), (-0.03, -0.04))], 'MetalDark', (False, False))
    b.k.pol([pt(-i, r, y0 + 0.02) for i in range(n)], 'MetalDark')
    b.k.pol([pt(i, r, y0) for i in range(n)], 'MetalDark')
    with b.frame(0.05, y0 + 0.05, -0.1, 30):
        b.d.box((0, 0.14, 0), (0.34, 0.2, 0.26), 'OldBone', bevel=0.05)
        for i in range(4): b.d.box((0, 0.42 + i * 0.11, -0.02 - i * 0.01), (0.34 - 0.03 * abs(i - 1), 0.045, 0.24), 'OldBone', bevel=0.012)
        b.d.tube((0, 0.2, -0.08), (0, 0.92, -0.12), 0.035, None, 5, 'OldBone')
        for s in (-1, 1):
            b.d.path([(s * 0.12, 0.14, 0.05), (s * 0.24, 0.5, 0.34), (s * 0.2, 0.04, 0.44)], 0.035, 4, 'OldBone', smooth=False)
            b.d.path([(s * 0.2, 0.82, -0.06), (s * 0.34, 0.5, 0.0), (s * 0.24, 0.3, 0.24)], 0.028, 4, 'OldBone', smooth=False)
    b.pilha.append(b.pilha[-1] @ at(0.08, y0 + 0.98, 0.0, 40, 24))
    caveira(b, 0, 0, 0, 0, 1.25, 'OldBone', 'd')
    b.pilha.pop()


def peca_lampiao(): lampiao(bloco('lampiaovivo'), 0, 0, 0, 1.5, 'LumeCyan', 24.0, 3.4)


def peca_carga():
    b = bloco('cargaviva')
    b.d.tube((0, 0, 0), (0, -16.4, 0), 0.035, None, 4, 'Rope', (False, False))
    with b.frame(0, -17.7, 0, 24):
        b.k.tijolo(-0.9, 0, -0.9, 0.9, 0.1, 0.9, 'PlankDark')
        for sx in (-1, 1):
            for sz in (-1, 1): b.d.tube((sx * 0.85, 0.1, sz * 0.85), (0, 1.3, 0), 0.02, None, 3, 'Rope', (False, False))
        barril(b, -0.3, 0.1, 0.2, camada='d')
        b.d.box((0.42, 0.42, -0.3), (0.66, 0.62, 0.62), 'PlankLight', (20, 0, 0), 0.03)


pecas_vivas = {'cast_barco_a': peca_barco_a, 'cast_barco_b': peca_barco_b, 'cast_barco_c': peca_barco_c, 'cast_sino': peca_sino, 'cast_contrapeso_a': lambda: peca_contrapeso(11.6), 'cast_contrapeso_b': lambda: peca_contrapeso(23.0), 'cast_jaula': peca_jaula, 'cast_lampiao': peca_lampiao, 'cast_carga': peca_carga}


if __name__ == '__main__':
    for nome, faz in pecas_vivas.items():
        comeca()
        faz()
        print(nome, sum(b.triangulos() for b in blocos.values()))
        fecha(nome, exporta='-exporta' in args())
        if '-foto' in args():
            acende_materiais()
            ambiente('estudio')
            alvo_y = {'cast_sino': -0.9, 'cast_jaula': -2.6, 'cast_lampiao': -2.0, 'cast_contrapeso_a': -12, 'cast_contrapeso_b': -24, 'cast_carga': -17}.get(nome, 0.6)
            foto('movel/' + nome, (4.6, alvo_y + 1.8, 5.4), (0, alvo_y, 0), 28, (600, 500))
    remenda('cast_barco_a', 'cast_barco_b')
