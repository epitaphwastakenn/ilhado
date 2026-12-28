from OFICINA_acervo import *
from OFICINA_mer_base import chamas, mostra
import re
import OFICINA_acervo_mer_escr, OFICINA_acervo_mer_aloj, OFICINA_acervo_mer_obra

familias = {**OFICINA_acervo_mer_escr.familias, **OFICINA_acervo_mer_aloj.familias, **OFICINA_acervo_mer_obra.familias}

if __name__ == '__main__':
    ruins = [e for nomes in familias.values() for n in nomes for e in confere_peca(n)]
    print('PECAS', sum(len(n) for n in familias.values()), 'ERROS', len(ruins))
    for e in ruins: print(e)
    if 'lista' in args():
        lugar = os.path.normpath(os.path.join(root, '../../docs/mapa80/acervo-mer.md'))
        antes = dict(re.findall(r'^- `(\w+)`.*?: (.*)$', open(lugar, encoding='utf8').read(), re.M)) if os.path.exists(lugar) else {}
        texto = open(lugar, encoding='utf8').read().split('\n## ')[0].rstrip() + '\n'
        for f, nomes in familias.items():
            texto += '\n## %s\n' % f
            for n in nomes:
                p = acervo[n]
                extra = ', %d variantes' % p.variantes if p.variantes > 1 else ''
                extra += ', luz (%s)' % ', '.join('%g' % q for q in chamas[n]) if n in chamas else ''
                texto += '- `%s` %.2f x %.2f x %.2f, %s%s: %s\n' % (n, p.w, p.d, p.h, p.onde, extra, antes.get(n, 'sem descrição'))
        open(lugar, 'w', encoding='utf8', newline='\n').write(texto)
    if 'foto' in args(): mostra(args()[args().index('foto') + 1].split(','), 'acervo/mer_escolha', 4)
