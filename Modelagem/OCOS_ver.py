from OCOS_armas import *

alvo = [a for a in sys.argv if a.startswith('+')]


def elmos():
    makers = [lambda p, g: elmo_grande(p, g), lambda p, g: barbuta(p, g, plume=None), lambda p, g: bacinete(p, g), lambda p, g: salada(p, g), lambda p, g: nasal(p, g), lambda p, g: chapeu(p, g), lambda p, g: morriao(p, g), lambda p, g: armete(p, g)]
    groups = []
    for i, m in enumerate(makers):
        p, g = Pile(), Pile()
        m(p, g)
        print('ELMO', i, len(p.faces), len(g.faces))
        for row, yaw in enumerate((24, 100, 200)):
            at = ((3.5 - i) * 0.66, -1.2 + (2 - row) * 0.62, 0)
            groups += [('corpo', moved(p, at, yaw)), ('brilho', moved(g, at, yaw))]
    foto('elmos', groups, (0, 1.5, 9), (0, 1.26, 0), 62, (2000, 760), 'estudio', floor=False)
    foto('elmos_gruta', groups, (0, 1.5, 9), (0, 1.26, 0), 62, (2000, 760), 'gruta', floor=False, lamps=[((-3, 3, 3), (1, 0.62, 0.28), 120)])


def armas():
    groups = []
    up = euler(-90)
    def put(make, x, y=0.0, turn=0):
        p, g = Pile(), Pile()
        make(p, g)
        print('ARMA', x, len(p.faces), len(g.faces))
        for label, q in (('corpo', p), ('brilho', g)): groups.append((label, q.moved(euler(0, turn) @ up, (x, y, 0))))
    put(lambda p, g: espada(p, g), 3.2, 0.3, 90)
    put(lambda p, g: gladio(p, g), 2.8, 0.3, 90)
    put(lambda p, g: espada(p, g, 0.98, 0.034, 0.15, long_=0.12, pommel='gota', quillon=0.03, tip=0.16), 2.35, 0.3, 90)
    put(lambda p, g: alabarda(p, g), 1.8, 0.8, 90)
    put(lambda p, g: alabarda(p, g, kind='glaive'), 1.3, 0.8, 90)
    put(lambda p, g: alabarda(p, g, kind='partasana'), 0.85, 0.8, 90)
    put(lambda p, g: arco(p, g), 0.3, 1.0, 90)
    put(lambda p, g: flecha(p, g), 0.0, 0.6, 0)
    put(lambda p, g: besta(p, g, g), -0.45, 0.9, 0)
    put(lambda p, g: virote(p, g), -0.95, 0.9, 0)
    put(lambda p, g: estandarte(p, g), -1.8, 1.2, 0)
    foto('armas', groups, (0.6, 1.5, 9), (0.6, 1.5, 0), 48, (1900, 1000), 'estudio', floor=False)


def escudos():
    groups = []
    for i, m in enumerate((triangular, torre, redondo, gota)):
        w, b = Pile(), Pile()
        m(w, b)
        print('ESCUDO', i, len(w.faces), len(b.faces))
        x = 2.6 - i * 1.7
        groups += [('corpo', moved(w, (x + 0.4, 0.6, 0), 22)), ('corpo', moved(b, (x - 0.4, 0.6, 0), 22)), ('corpo', moved(w, (x + 0.4, -0.7, 0), 205)), ('corpo', moved(b, (x - 0.4, -0.7, 0), 22))]
    foto('escudos', groups, (0, 0.2, 9), (0, 0, 0), 46, (1900, 800), 'estudio', floor=False)


if __name__ == '__main__':
    reset()
    for a in alvo: globals()[a[1:]]()
