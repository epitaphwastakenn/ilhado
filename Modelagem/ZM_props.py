import DEADZONE_base
from ZM_molde import catalogo, encosta, molda, pecas, usar, Pegada
from ZM_grandes import *

soltasDoChao = {'lampada_teto', 'lampada_emergencia', 'placa', 'tubulacao', 'quadro_negro', 'quadro_avisos', 'pia', 'chuveiro', 'cabide_parede', 'duto_ar', 'passarela', 'crescimento', 'cristal', 'fungo', 'gelo', 'alga'}
globals().update(catalogo)
__all__ = [n for n in dir(DEADZONE_base) if not n.startswith('_')] + ['usar', 'encosta', 'pecas', 'Pegada'] + list(catalogo)
