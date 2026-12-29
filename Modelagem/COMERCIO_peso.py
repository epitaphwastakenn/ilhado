import LUGAR_porto_comercio_kit as kit
from LUGAR_porto_comercio_kit import *
from collections import Counter
import importlib

for m in ('LUGAR_porto_hotel', 'LUGAR_porto_mercado', 'LUGAR_porto_sobrados', 'LUGAR_porto_bar'): importlib.import_module(m)
fica, guardado = {}, {}


def conta(self, *_, **__):
    for q in self.itens:
        if q.tipo == 'peca': guardado.setdefault(self.nome, Counter())[q.nome] += 1
    self.monta()
    print('PESO', self.nome, 'total', sum(b.triangulos() for b in blocos.values()), {t: sum(sum(len(f.verts) - 2 for f in b.kits[t].bm.faces) for b in blocos.values() if t in b.kits and b.kits[t].bm.is_valid) for t in 'k d m g v mg mv'.split()})


Obra.termina = conta
for n in args(): pecas[n]()
tri = {}
for nome, lista in guardado.items():
    for q in lista:
        if q not in tri:
            comeca()
            b = bloco('peca')
            desenha(b, q, 0, 0, 0)
            tri[q] = b.triangulos()
    print('PESO', nome, 'itens', sum(tri[q] * n for q, n in lista.items()), ' '.join('%s:%dx%d' % (q, tri[q], n) for q, n in sorted(lista.items(), key=lambda p: -tri[p[0]] * p[1])[:70]))
