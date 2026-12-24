from BDESERTO_kit import *
import BDESERTO_parasita_anima as P, BDESERTO_cientista_anima as C, BDESERTO_vidente_anima as V, BDESERTO_couracado_anima as K
from BDESERTO_anima import skinned


def familia():
    p, c, v, k = P.parasita(), C.cientista(('a', 'c')), V.completo(), K.completo()
    a = joined(p)
    return {
        'parado': skinned(p, a, P.parado(p)(0.05)), 'salto': skinned(p, a, P.voo(p)(0.5)),
        'jaleco': skinned(c, joined(c, 'a'), C.parado(c)(0.1)), 'traje': skinned(c, joined(c, 'c'), C.passo(c, 1.15, 12, 0.075)(0.1)),
        'vidente': skinned(v, joined(v), V.parado(v)(0.0)), 'carga': skinned(v, joined(v), V.carga(v)(0.9)),
        'couracado': skinned(k, joined(k), K.parado(k)(0.1)), 'aberto': skinned(k, joined(k), K.preparo(k)(0.45)),
    }


if __name__ == '__main__':
    f = familia()
    line_ = lambda yaw=0: [moved(person(), (-3.1, 0, 0.4)), moved(f['parado'], (-2.35, 0, 0.9), 28 + yaw), moved(f['salto'], (-1.7, 0.5, 0.0), 22 + yaw), moved(f['jaleco'], (-0.75, 0, 0), 12 + yaw), moved(f['traje'], (0.35, 0, 0.1), -4 + yaw), moved(f['vidente'], (1.35, 0, 0), -8 + yaw), moved(f['couracado'], (3.0, 0, 0), -22 + yaw)]
    if '-couracado' in sys.argv:
        shot('perto_couracado', [moved(f['aberto'], (0, 0, 0), 24)], (0.6, 1.8, 4.6), (0, 1.25, 0), 42, (1100, 950))
        shot('perto_couracado_c', [moved(f['couracado'], (0, 0, 0), 200)], (0.4, 1.7, 4.2), (0, 1.1, 0), 42, (1100, 950))
        sys.exit()
    lamps = [((-3, 3.0, 2.5), 90, (1, 0.72, 0.42)), ((3.5, 3.0, 2.0), 80, (0.75, 0.92, 1.0))]
    shot('fam_claro', line_(), (0, 1.5, 10.5), (0, 1.12, 0), 50, (1900, 760))
    shot('fam_zona', line_(), (0, 1.6, 10.0), (0, 1.1, 0), 48, (1900, 760), 'zona', lamps, True, (-9, 9, -3, 4))
    shot('fam_longe', line_(), (0, 1.6, 40), (0, 1.1, 0), 150, (1500, 560), 'escuro', [((0, 3.2, 6), 25, (1, 0.7, 0.4))], True, (-12, 12, -6, 5))
    shot('fam_costas', line_(180), (0, 1.6, 40), (0, 1.1, 0), 150, (1500, 560), 'escuro', [((0, 3.2, 6), 25, (1, 0.7, 0.4))], True, (-12, 12, -6, 5))
    shot('perto_couracado', [moved(f['aberto'], (0, 0, 0), 24)], (0.6, 1.8, 4.6), (0, 1.25, 0), 42, (1100, 950))
    shot('perto_couracado_b', [moved(f['couracado'], (0, 0, 0), 14)], (0.4, 1.5, 4.0), (0, 1.05, 0), 42, (1100, 950))
    shot('perto_vidente', [moved(f['carga'], (0, 0, 0), 14)], (0.3, 2.2, 2.6), (0, 1.85, 0), 42, (1000, 950))
