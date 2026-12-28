from OFICINA_acervo_vila_kit import *
import importlib

familias = {}
for parte in ('sala', 'oficio', 'castelo', 'fora'):
    antes = set(acervo)
    try: importlib.import_module('OFICINA_acervo_vila_' + parte)
    except ModuleNotFoundError as e:
        if 'OFICINA_acervo_vila_' not in str(e): raise
    familias[parte] = [n for n in acervo if n not in antes]


def confereTudo(nomes):
    ruins = 0
    for n in nomes:
        erros = confere_peca(n)
        p = acervo[n]
        comeca()
        b = bloco('peca')
        desenha(b, n, 0, 0, 0)
        m, tri = medida(b), b.triangulos()
        if erros or tri > 2500:
            ruins += 1
            print(n, 'tri', tri, 'real x %.2f %.2f y %.2f %.2f z %.2f %.2f' % (m[0], m[3], m[1], m[4], m[2], m[5]), *erros[:5], sep=' | ')
    print('CONFERIDAS', len(nomes), 'com erro', ruins)


def vitrinePerto(fileiras, arquivo, vao=0.45):
    comeca()
    b = bloco('vitrine')
    z, largo, alto = 0.0, 0.0, 0.0
    for fila in fileiras:
        ps = [acervo[n] for n in fila]
        total = sum(p.w for p in ps) + vao * (len(ps) - 1) + (0.9 if z == 0 else 0)
        x, fundo = total / 2, max(p.d for p in ps)
        largo, alto = max(largo, total), max(alto, max(p.h for p in ps))
        if z == 0:
            b.k.tijolo(x - 0.44, 0, z - 0.12, x, 1.45, z + 0.12, 'ClothBlue')
            b.k.blob((x - 0.22, 1.63, z), 0.15, 'PlasterCream')
            x -= 0.9
        for i, (n, p) in enumerate(zip(fila, ps)):
            m, y, q = x - p.w / 2, 0.0, z
            if p.onde == 'parede':
                y, q = (0.0 if p.h > 1.5 else 0.7), z - fundo / 2
                b.k.tijolo(m - p.w / 2 - 0.12, 0, q - 0.12, m + p.w / 2 + 0.12, y + p.h + 0.15, q, 'PlasterCream')
            elif p.onde == 'teto':
                y = p.h + 0.9
                b.k.tijolo(m - p.w / 2, y, z - 0.2, m + p.w / 2, y + 0.06, z + 0.2, 'WoodDark')
            elif p.onde == 'tampo':
                y = 0.78
                b.k.tijolo(m - p.w / 2 - 0.05, 0, z - p.d / 2 - 0.05, m + p.w / 2 + 0.05, y, z + p.d / 2 + 0.05, 'PlankDark')
            desenha(b, n, m, y, q, 0, i)
            x -= p.w + vao
        z -= fundo + 1.1 + alto * 0.45
    fecha('vitrine', exporta=False)
    acende_materiais()
    chao_foto(cor='CastleStoneDark')
    ambiente('estudio')
    meio = (z + fundo + 1.1) / 2
    longe = max(largo, -z * 1.35) * 0.95 + 1.2
    foto(arquivo, (longe * 0.12, alto * 0.45 + longe * 0.42, meio + longe * 0.86), (0, alto * 0.4, meio), 32, (1800, 1000))


if __name__ == '__main__':
    modo, *resto = args() or ['confere']
    if modo == 'confere': confereTudo([n for f in (resto or familias) for n in familias[f]])
    if modo == 'fotos':
        for lote in resto:
            saida, nomes = lote.split(':')
            vitrinePerto([f.split(',') for f in nomes.split('/')], 'acervo/' + saida)
