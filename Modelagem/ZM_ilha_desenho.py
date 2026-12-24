import json, sys
from PIL import Image, ImageDraw, ImageFont

d = json.load(open(sys.argv[1], encoding='utf8'))
esc, cx = 13, 47
fonte = ImageFont.load_default(13)
nomes = ['1o ANDAR', 'TERREO', 'SUBSOLO 1', 'SUBSOLO 2', 'SUBSOLO 3']
folhas = []
for n, y in enumerate(d['niveis']):
    im = Image.new('RGB', (cx * 2 * esc, 86 * esc), (40, 44, 48))
    q = ImageDraw.Draw(im)
    px = lambda x, z: ((x + cx) * esc, (43 - z) * esc)
    corte = y + 0.6
    for tipo, grupo, (x0, x1, y0, y1, z0, z1), massa in d['ops']:
        if not y0 <= corte < y1 or x1 - x0 > 120: continue
        cor = {1: (120, 122, 126) if massa else (90, 90, 96), 2: (226, 220, 200), 3: (150, 190, 210)}.get(tipo)
        if massa and grupo == 'patio': cor = (70, 74, 78)
        if cor is None: continue
        a, b = px(x0, z1), px(x1, z0)
        q.rectangle([a, b], fill=cor)
    for p in d['portas']:
        if abs(p['y'] - y) > 0.8: continue
        w = p['larg'] / 2
        a, b = (px(p['x'] - w, p['z'] + 0.2), px(p['x'] + w, p['z'] - 0.2)) if p['eixo'] == 'x' else (px(p['x'] - 0.2, p['z'] + w), px(p['x'] + 0.2, p['z'] - w))
        q.rectangle([a, b], fill={'azul': (40, 90, 255), 'amarelo': (240, 200, 0), 'vermelho': (230, 30, 30), 'selada': (0, 190, 160)}.get(p['tipo'], (230, 130, 40)))
    for s in d['salas'].values():
        x0, x1, y0, y1, z0, z1 = s['caixa']
        if not y0 <= corte < y1: continue
        q.text(px((x0 + x1) / 2, (z0 + z1) / 2), s['titulo'], fill=(20, 20, 30), font=fonte, anchor='mm')
    q.ellipse([px(-56, 56), px(56, -56)], outline=(90, 200, 90))
    q.text((10, 10), nomes[n] + '  y=%.1f' % y, fill=(255, 255, 255), font=ImageFont.load_default(24))
    folhas.append(im)
w, h = folhas[0].size
tudo = Image.new('RGB', (w * 2, h * 3), (20, 20, 20))
for i, im in enumerate(folhas): tudo.paste(im, ((i % 2) * w, (i // 2) * h))
tudo.resize((w * 2 * 3 // 4, h * 3 * 3 // 4)).save(sys.argv[2])
