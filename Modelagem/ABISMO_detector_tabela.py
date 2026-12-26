import glob, json, os
from collections import Counter, defaultdict
from ABISMO_detector import classes, raiz, saida

nomes = dict(zfighting='z-fight', vazado='vazado', solto='solto', fresta='fresta', atravessa='atravessa', virado='virado', passagem='passagem', fino='fino', letreiro='letreiro')
linhas, soma = [], Counter()
for caminho in glob.glob(os.path.join(saida, '*.json')):
    with open(caminho, encoding='utf8') as f: d = json.load(f)
    conta = Counter()
    for a in d['achados']:
        conta[a['classe'], a['gravidade']] += 1
        soma[a['classe'], a['gravidade']] += 1
    linhas.append((os.path.basename(caminho)[:-5], d['triangulos'], conta))
linhas.sort(key=lambda q: -sum(n for (_, g), n in q[2].items() if g == 3))


def casa(conta, k): return '%d / %d' % (conta[k, 3], conta[k, 2] + conta[k, 3]) if conta[k, 3] + conta[k, 2] else '.'


texto = ['| peça | triângulos | ' + ' | '.join(nomes[k] for k in classes) + ' | graves |', '|---|---|' + '---|' * (len(classes) + 1)]
texto.append('| **TOTAL** | %d | ' % sum(q[1] for q in linhas) + ' | '.join('**%s**' % casa(soma, k) for k in classes) + ' | **%d** |' % sum(n for (_, g), n in soma.items() if g == 3))
for nome, tri, conta in linhas: texto.append('| %s | %d | ' % (nome, tri) + ' | '.join(casa(conta, k) for k in classes) + ' | %d |' % sum(n for (_, g), n in conta.items() if g == 3))
destino = os.path.join(raiz, 'docs', 'defeitos81.md')
antigo = open(destino, encoding='utf8').read() if os.path.exists(destino) else '# Defeitos do Abismo\n\n<!-- tabela -->\n'
cabeca = antigo.split('<!-- tabela -->')[0]
with open(destino, 'w', encoding='utf8') as f: f.write(cabeca + '<!-- tabela -->\n\nCada casa: graves / graves + médios. Os leves ficam só nos arquivos de `Logs/detector`.\n\n' + '\n'.join(texto) + '\n')
print('\n'.join(texto[:12]))
