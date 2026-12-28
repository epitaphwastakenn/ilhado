import sys
from ABISMO_leitor import le

ordem = {}
for nome in sys.argv[1:]:
    print('==', nome)
    for p in le(nome if '/' in nome else 'ABISMO/' + nome):
        if len(p.tris) or p.campos[0] in ('casca', 'area', 'luz', 'tocha', 'tronco', 'marca'): continue
        ordem.setdefault(p.campos[0], []).append('%s (%.1f %.1f %.1f) yaw %s [%s]' % (p.campos[1] if len(p.campos) > 1 else '', *p.pivo, p.campos[2] if len(p.campos) > 2 else '', ' '.join(p.campos[3:6])))
    for tipo, linhas in ordem.items():
        conta = {}
        for l in linhas: conta[l.split(' (')[0]] = conta.get(l.split(' (')[0], 0) + 1
        if len(linhas) > 12: print(tipo, len(linhas), conta)
        else:
            print(tipo)
            for l in linhas: print('   ', l)
    ordem.clear()
