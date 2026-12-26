import OCOS_armadura_anima as a
import OCOS_lanceiro_anima as l
import OCOS_arqueiro_anima as r
import OCOS_capitao_anima as c
from OCOS_kit import *


def vestido(make, looks, letters):
    b = make()
    for letter, look in zip(letters, looks): look(b, letter)
    b.fecha()
    return b


def quadro_de(modulo, b, clip, t):
    f = modulo.filme(b, [clip])
    frames = f.of(clip)[5]
    return frames[int(round(t * (len(frames) - 1)))]


if __name__ == '__main__':
    cav = vestido(a.armadura, (a.cruzado, a.legionario, a.gotico, a.remendado), 'abcd')
    lan = vestido(l.lanceiro, (l.lansquenete, l.capelo, l.lamelar), 'abc')
    arq = vestido(r.arqueiro, (r.batedor, r.vigia, r.besteiro), 'abc')
    cap = vestido(c.capitao, (c.marechal, c.condestavel), 'ab')
    todos = []

    def poe(modulo, b, look, clip, t, x, z, yaw, scale=1.0, fio=False):
        groups = girado(aparencia(b, look, quadro_de(modulo, b, clip, t), () if fio else ('fio',)), yaw, (x, 0, z))
        todos.extend(groups)

    muro = '-muro' in sys.argv
    if muro:
        for i, look in enumerate('abcd'): poe(a, cav, look, 'guarda', 0.2 * i, 1.5 - i * 1.0, 1.3, 0)
        for i, look in enumerate('abc'): poe(l, lan, look, 'guarda', 0.3 * i, 1.05 - i * 1.05, 0.0, 0)
        poe(c, cap, 'a', 'ordem', 0.6, 0.1, -1.7, 0)
        poe(r, arq, 'a', 'puxa', 0.8, 2.6, -1.2, -6, fio=True)
        poe(r, arq, 'c', 'b_mira', 0.8, -2.5, -1.0, 6, fio=True)
        foto('grupo_muro', todos, (1.9, 1.75, 8.6), (0.0, 1.45, 0), 42, (1800, 1000), 'gruta', lamps=[((-4.2, 2.6, 3.4), (1, 0.58, 0.25), 210), ((4.6, 2.4, 1.0), (0.3, 0.8, 1.0), 130), ((0.2, 3.7, -2.2), (0.35, 0.85, 1.0), 90)])
    else:
        fila = [(a, cav, 'a', 'vigilia'), (a, cav, 'b', 'vigilia'), (a, cav, 'c', 'vigilia'), (a, cav, 'd', 'vigilia'), (l, lan, 'a', 'vigilia'), (l, lan, 'b', 'vigilia'), (l, lan, 'c', 'vigilia'), (r, arq, 'a', 'vigilia'), (r, arq, 'b', 'vigilia'), (r, arq, 'c', 'b_vigilia'), (c, cap, 'a', 'vigilia'), (c, cap, 'b', 'vigilia')]
        for i, (modulo, b, look, clip) in enumerate(fila): poe(modulo, b, look, clip, 0.02, 6.6 - i * 1.2, 0, 0, fio=modulo is r)
        foto('grupo_fila', todos, (0, 2.6, 21), (0, 1.35, 0), 52, (2400, 760), 'gruta', lamps=[((-6, 3, 3.4), (1, 0.6, 0.27), 330), ((0, 3, 3.4), (1, 0.62, 0.3), 330), ((6, 3, 3.4), (1, 0.6, 0.27), 330)])
