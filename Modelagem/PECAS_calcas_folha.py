import sys
from PECAS_calcas_modelos import *
from TRAJE_foto import *

clothes = readClothes()
others = {'claro': (246, 146, 184), 'verde': (64, 160, 84), 'preto': (38, 38, 46), 'branco': (238, 240, 246), 'azul': (70, 112, 214), 'roxo': (112, 62, 172), 'bege': (226, 200, 156)}


def nude(hair=22, feet=True, top='proxy', shirtColor=(238, 240, 246)):
    out = person(None, hair)
    if feet:
        for name in ('FootRight', 'FootLeft'):
            m = library[name, 0]
            out.append(dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.tile(np.array(skin_tone, float), (len(m['t']), 1)), tag='Pe'))
    dye('shirt', shirtColor)
    if top == 'proxy':
        t = Traje()
        t.suit([0.925, 0.98, 1.04, 1.1, 1.16, 1.215, 1.282, 1.338, 1.362], 0.0055, 'shirt', arm=[0, 1, 2, 3, 4, 5, 6, 6.6], arm_lift=0.009, arm_slot='shirt', cuffs=True, low_hem=True)
        out.append(dressed(t.finish()))
    elif top is not None: out.append(real(top))
    return out


def real(variant, group='Shirt'):
    m = clothes[group, variant]
    colors = []
    for t in m['t']:
        s = slot_of(m['uv'][t].mean(0))
        colors.append(tone(s) if not isinstance(s, str) else tone(16))
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(colors, float), tag=group)
