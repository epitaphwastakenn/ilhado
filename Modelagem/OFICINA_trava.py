import contextlib, importlib, io, json, os, sys, time
from ABISMO_leitor import le, raiz

ramos = (('uso', 'OFICINA_uso'), ('liga', 'OFICINA_liga'), ('chao', 'OFICINA_piso'), ('duplo', 'OFICINA_duplo'), ('corpo', 'OFICINA_corponopiso'), ('nome', 'OFICINA_nome'))
destino = os.environ.get('ACUSA84') or os.path.join(raiz, 'Logs', 'acusa')
soAvisa = ('ABISMO/', 'DEADZONE/')


def ramos_prontos(so=None): return [(n, importlib.import_module(m)) for n, m in ramos if (not so or n in so) and os.path.exists(os.path.join(raiz, 'Modelagem', m + '.py'))]


def grava(nome, ramo, lista):
    os.makedirs(destino, exist_ok=True)
    with open(os.path.join(destino, '%s.%s.txt' % (nome, ramo)), 'w', encoding='utf8') as f:
        for q in sorted(lista, key=lambda q: (q[0], -q[1])): f.write('%s | %.2f %.2f %.2f | %s\n' % (q[0], *q[2:5], q[5]))


def acusa(mapa, so=None):
    saida = []
    for nome, modulo in ramos_prontos(so):
        lista = modulo.trava(mapa) if hasattr(modulo, 'trava') else modulo.tudo(mapa.partes[:mapa.info['proprias']], mapa.info)
        grava(mapa.nome, nome, lista)
        saida += lista
    return saida


def uma(tarefa):
    from OFICINA_confere import Mapa
    nome, pasta, so = tarefa
    t = time.time()
    m = Mapa(nome, pasta)
    with contextlib.redirect_stdout(io.StringIO()): m.confere()
    return nome, acusa(m, so), time.time() - t


if __name__ == '__main__':
    from concurrent.futures import ProcessPoolExecutor
    so = [a[4:].split(',') for a in sys.argv if a.startswith('-so=')]
    pecas = [n for a in sys.argv[1:] if not a.startswith('-') for n in a.split(',') if n]
    lista = [l.split()[0] for l in open(os.path.join(raiz, 'Modelagem', 'LUGARES.txt'), encoding='utf8') if l.strip() and l[0] not in '#-']
    onde = {n.split('/')[-1]: (n.rsplit('/', 1)[0] if '/' in n else 'ABISMO') + '/' for q in lista for n in q.split(',')}
    pecas = pecas or [n for n, p in onde.items() if p == 'ILHA/']
    total, regras = 0, {}
    with ProcessPoolExecutor(int(os.environ.get('FIOS', 5))) as fila:
        for nome, achados, t in fila.map(uma, [(n.split('/')[-1], n.rsplit('/', 1)[0] + '/' if '/' in n else onde.get(n, 'ILHA/'), so[0] if so else None) for n in pecas]):
            print('%-22s %3d   %.0f s' % (nome, len(achados), t), flush=True)
            for q in achados: regras[q[0]] = regras.get(q[0], 0) + 1
            if len(pecas) < 4:
                for q in achados: print('    %s (%.1f %.1f %.1f) %s' % (q[0], *q[2:5], q[5]))
            total += len(achados)
    print('\n'.join('%5d %s' % (n, r) for r, n in sorted(regras.items(), key=lambda q: -q[1])))
    print('TRAVAS: %d defeitos; um por linha em %s/<peca>.<ramo>.txt' % (total, destino))
    sys.exit(1 if total else 0)
