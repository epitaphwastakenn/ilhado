import ZM_vitrine as V
from ZM_vitrine import *
from ZM_abismo_pecas import *
from ZM_abismo_grandes import *
from ZM_abismo_lotes import lotes

if __name__ == '__main__':
    V.lotes = lotes
    a = args()
    mostra(a[0], [q for q in a[1:] if q != 'semfoto'], 'semfoto' not in a)
