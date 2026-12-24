from ZM_molde import *
from ZM_props import *


def assinatura(func):
    partes = []
    for nome, q in inspect.signature(func.desenha).parameters.items():
        if nome in ('p', 'rng', 'pontos'): continue
        partes.append('%s=%r' % (nome, q.default))
    return ', '.join(partes)


def linha(nome, func):
    corrido = 'pontos' in inspect.signature(func.desenha).parameters
    variacao = dict(pontos=((0, 0, 0), (3, 0, 0))) if corrido else {}
    molde = molda(nome, func.desenha, 0, variacao)
    t = molde.hi - molde.lo
    caixa = 'percurso' if corrido else '%.2f x %.2f x %.2f' % (t.x, t.z, t.y)
    return '| `%s(%s, seed=0)` | %s | %s | %d | %s |' % (nome, 'pontos' if corrido else 'x, y, z, yaw', assinatura(func), caixa, molde.triangulos, ', '.join(molde.pontos))


print('INICIO')
for nome, func in sorted(catalogo.items()): print(linha(nome, func))
print('FIM')
