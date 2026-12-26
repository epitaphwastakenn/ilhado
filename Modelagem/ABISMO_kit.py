import inspect
from ABISMO_defesa import *
from ABISMO_moveis import *
from ABISMO_natureza import *
from ABISMO_foto import *
import ABISMO_base, ABISMO_vaos, ABISMO_obra, ABISMO_defesa, ABISMO_moveis, ABISMO_natureza, ABISMO_foto


def funcoes():
    for m in (ABISMO_base, ABISMO_vaos, ABISMO_obra, ABISMO_defesa, ABISMO_moveis, ABISMO_natureza, ABISMO_foto):
        for nome, f in m.__dict__.items():
            if inspect.isfunction(f) and f.__module__ == m.__name__: yield m.__name__, nome, f


def lista():
    antes = ''
    for modulo, nome, f in funcoes():
        if modulo != antes: print('\n### ' + modulo)
        antes = modulo
        print('- `%s%s`' % (nome, inspect.signature(f)))


if __name__ == '__main__' and 'lista' in args(): lista()
