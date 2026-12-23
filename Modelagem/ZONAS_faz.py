import sys, importlib
from ZONAS_kit import args, fotos
import ZONAS_comum as comum

if __name__ == '__main__':
    from ZONAS_confere import distrito
    options = args()
    for nome in [o for o in options if o not in ('foto', 'confere')]:
        tema, qual = nome.split('_', 1)
        if qual.startswith(('l_', 'b_')): vistas = importlib.import_module('ZONAS_entulho').faz(tema, qual)
        elif qual == 'portaria': vistas = comum.portaria(tema)
        else: vistas = getattr(importlib.import_module('ZONAS_' + tema), qual)()
        arquivo = tema + ('' if qual.startswith(('l_', 'b_')) else '_d') + '_' + qual
        if 'foto' in options: fotos(tema + '_' + qual, vistas)
        if 'confere' in options:
            for line in distrito('DEADZONE/' + arquivo): print(line)
