from OFICINA_acervo import *
import OFICINA
import sys


def mostra(nomes):
    total = 0
    for n in nomes:
        for e in confere_peca(n):
            print('MOVEL', e)
            total += 1
    print('%d moveis, %d defeitos' % (len(nomes), total))


pedidos = [a for a in args() if not a.startswith('-')]
for m in ('ilha_aero', 'ilha_balneario', 'ilha_campo', 'ilha_estrada', 'ilha_luzia', 'ilha_mato', 'ilha_naval', 'ilha_pesca'): __import__('OFICINA_acervo_' + m)
mostra([n for n in acervo if not pedidos or any(n.startswith(p) for p in pedidos)])
