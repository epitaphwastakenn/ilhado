from BICHOS_afogado import *
import BICHOS_afogado, BICHOS_lanterna, BICHOS_caranguejo_broca, BICHOS_mergulhador

if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    a = afogado((0,), (0,))
    l = BICHOS_lanterna.modelo()
    c = BICHOS_caranguejo_broca.modelo()
    m = BICHOS_mergulhador.na_mao(BICHOS_mergulhador.modelo())
    row = [(a, andar, 4.4, 0.4, 28, None), (l, BICHOS_lanterna.atraindo, 2.5, 0, 30, None), (c, {}, -0.2, 0, 24, None), (m, BICHOS_mergulhador.passo, -3.3, 0, -14, None)]
    if 'claro' in options: mostra('familia_claro', row, (2000, 800), (0.6, 1.7, 13.5), (0.5, 1.15, 0), 50)
    if 'escuro' in options:
        lamps = [((5.6, 3.0, 2.5), (0.75, 0.95, 1.0), 90, 0.2), ((0.8, 3.4, 3.4), (1.0, 0.78, 0.5), 120, 0.2), ((-5.5, 3.2, 1.8), (1.0, 0.35, 0.25), 90, 0.2), ((-1, 3.0, -3), (0.4, 0.75, 0.9), 160, 0.3), ((3.2, 1.75, 1.25), (1.0, 0.78, 0.42), 25, 0.05)]
        mostra('familia_escuro', row, (2000, 800), (0.6, 1.7, 13.5), (0.5, 1.15, 0), 50, True, spots=lamps)
    if 'longe' in options:
        mostra('familia_longe', row, (640, 360), (0.6, 1.7, 40), (0.5, 1.2, 0), 60, True, spots=[((-1, 3.0, -4), (0.4, 0.75, 0.9), 700, 0.3), ((4, 3.4, 4), (0.75, 0.95, 1.0), 160, 0.2)])
