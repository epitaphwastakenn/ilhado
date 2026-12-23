import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

dark, steel, plate, rubber, black = 'MetalDark', 'MetalPlateDark', 'MetalPlate', 'Rubber', 'Black'
olive, sand, warn, red, brass = 'ClothOlive', 'ClothKhaki', 'Hazard', 'Red', 'Gold'


def clamp(p, z, length, half=17):
    p.plate(dark, [(z - length / 2, 1), (z + length / 2, 1), (z + length / 2, 13), (z + length / 2 - 4, 16), (z - length / 2 + 4, 16), (z - length / 2, 13)], half - 2, 1.6)
    for side in (-1, 1):
        p.block(steel, (side * (half - 1.5), 3, z), (5, 13, length - 6), 1.6)
    p.rod(plate, (half, 3, z), (half + 7, 3, z), 5.5, sides=8)
    p.block(black, (half + 7.2, 3, z), (0.8, 7, 1.8), 0)


def holo():
    p = Peca('Holografica')
    clamp(p, -4, 58)
    p.plate(rubber, [(-38, 14), (30, 14), (34, 20), (-32, 24), (-38, 22)], 22, 2.4, edge=dark)
    p.plate(dark, [(-37, 13), (-14, 13), (-14, 23), (-36, 25)], 19, 1.6)
    for x in (-9, 9): p.block(steel, (x, 19, -38), (9, 6, 3), 1)
    p.block(red, (0, 19, -38), (4, 4, 2.4), 0.6)
    for side in (-1, 1):
        p.plate(rubber, [(-10, 18), (32, 18), (34, 40), (24, 59), (-4, 59), (-10, 50)], 2.1, 0.9, x=side * 24.6, edge=dark)
        p.plate(dark, [(0, 26), (22, 26), (23, 38), (17, 48), (0, 48)], 0.8, 0.4, x=side * 26.8)
    p.plate(rubber, [(-10, 56), (-4, 62), (24, 62), (31, 52), (28, 50.6), (22, 58.4), (-4, 58.4), (-9, 53)], 26.6, 0.8, edge=dark)
    p.block(warn, (0, 62.2, 10), (12, 0.8, 5), 0.2)
    p.rod(steel, (24, 20, 14), (33, 20, 14), 7, sides=10)
    p.block(brass, (33.2, 20, 14), (0.8, 8, 1.8), 0)
    return p.finish()


def double():
    p = Peca('Dobro')
    clamp(p, 2, 54)
    p.plate(dark, [(-20, 15), (26, 15), (30, 24), (-24, 24)], 11, 2)
    y = 40
    p.lathe([(-46, 18.4, black), (-46, 21.4, rubber), (-42, 23, rubber), (-34, 23, rubber), (-32, 20, dark), (-6, 20, dark), (-2, 21, olive), (24, 21, olive), (28, 22, dark), (34, 25, dark), (50, 25, dark), (53, 23.6, steel), (53, 21, steel), (30, 18.6, black), (-46, 18.4, black)], (0, y), 18)
    p.plate(olive, [(-26, y - 24), (28, y - 24), (24, y - 18.6), (-22, y - 18.6)], 13, 2, edge=dark)
    p.block(red, (0, y + 21.5, 10), (3.6, 2.6, 26), 0.8)
    p.block(dark, (0, y + 20.4, 10), (9, 3, 34), 1)
    p.rod(steel, (19, y, 8), (29, y, 8), 8, sides=10)
    p.rod(steel, (0, y + 18, -16), (0, y + 27, -16), 7.5, sides=10)
    p.block(brass, (29.2, y, 8), (0.8, 9, 2), 0)
    return p.finish()


def scope():
    p = Peca('Luneta')
    y = 44
    p.lathe([(-116, 14, black), (-116, 20, rubber), (-111, 22, rubber), (-96, 22, rubber), (-95, 21, dark), (-62, 21, dark), (-42, 15, dark), (84, 15, dark), (122, 26, dark), (176, 26, dark), (180, 27.4, steel), (190, 27.4, steel), (190, 23, steel), (182, 22.4, black), (181, 0, 'Denim')], (0, y), 18)
    p.lathe([(-107.6, 0, 'Denim'), (-108, 13.4, 'Denim'), (-116, 14, black)], (0, y), 18)
    for i in range(3): p.lathe([(-90 + i * 9, 20.6, steel), (-90 + i * 9, 22, steel), (-86 + i * 9, 22, steel), (-86 + i * 9, 20.6, steel), (-90 + i * 9, 20.6, steel)], (0, y), 18)
    for z in (-26, 52):
        p.plate(dark, [(z - 13, 1), (z + 13, 1), (z + 13, 14), (z + 9, y - 9), (z - 9, y - 9), (z - 13, 14)], 12, 2)
        for side in (-1, 1): p.block(steel, (side * 15, 3, z), (5, 12, 24), 1.6)
        p.ring(dark, (0, y, z), (0, 0, 1), 20, 14.6, 20, sides=16)
        for side in (-1, 1): p.block(steel, (side * 20, y, z), (5, 7, 18), 1.2)
        p.rod(plate, (17, 3, z), (23, 3, z), 5, sides=8)
    p.block(dark, (0, y, 13), (34, 34, 26), 4)
    p.rod(steel, (0, y + 15, 13), (0, y + 32, 13), 11, sides=12)
    p.rod(steel, (15, y, 13), (31, y, 13), 11, sides=12)
    p.rod(rubber, (-15, y, 13), (-26, y, 13), 10, sides=12)
    p.block(brass, (0, y + 24, 1.6), (2, 9, 1), 0.2)
    p.block(brass, (24, y, 1.6), (9, 2, 1), 0.2)
    return p.finish()


def rail(name, back, front):
    p = Peca(name)
    p.block(rubber, (0, -9, (back + front) / 2), (22, 14, front - back), 2)
    count = round((front - back - 4) / 10)
    step = (front - back - 4) / count
    for i in range(count): p.block(dark, (0, -2.5, back + 2 + (i + 0.5) * step), (27, 5, step * 0.58), 0.9)
    return p.finish()


def bridge():
    p = Peca('Ponte')
    p.block(dark, (0, -4, 0), (44, 7, 50), 2)
    for i in range(4): p.block(steel, (0, -1.4, -16 + i * 10.6), (26, 3, 6), 0.8)
    for side in (-1, 1):
        p.plate(dark, [(-18, -2), (22, -2), (30, -30), (30, -52), (10, -52), (2, -34), (-18, -14)], 1.9, 0.9, x=side * 20, edge=steel)
        p.rod(plate, (side * 21.5, -43, 21), (side * 24, -43, 21), 4.4, sides=8)
        p.plate(black, [(-6, -10), (14, -10), (18, -24), (8, -24)], 0.5, 0, x=side * 21.9)
    return p.finish()


def tube(p, outer, bore, length, sides=16):
    p.lathe([(-15, outer * 0.62, steel), (-15, outer * 0.9, steel), (-11, outer, dark)] + outerline(outer, length) + [(length, outer * 0.86, steel), (length, bore, steel), (length - 7, bore * 0.8, black), (length - 7, 0, black)], sides=sides)


def outerline(outer, length):
    return [(length - 4, outer, dark)]


def suppressor():
    p = Peca('Supressor')
    r, long = 20, 158
    p.lathe([(-16, 0, steel), (-16, 11, steel), (-16, 15, steel), (-13, 17, steel), (2, 17, steel), (4, 15.5, black), (7, 15.5, black), (9, r, dark), (long - 26, r, dark), (long - 25, r - 1.2, black), (long - 22, r - 1.2, black), (long - 21, r, dark), (long - 4, r, dark), (long, r - 4, steel), (long, 7.5, steel), (long - 3, 6, black), (long - 14, 6, black), (long - 14, 0, black)], sides=18)
    for i in range(6): p.lathe([(24 + i * 15, r - 0.6, rubber), (24 + i * 15, r + 1.4, rubber), (33 + i * 15, r + 1.4, rubber), (33 + i * 15, r - 0.6, rubber), (24 + i * 15, r - 0.6, rubber)], sides=18)
    return p.finish()


def bore(p, z, radius):
    p.lathe([(z + 0.1, radius + 3.4, steel), (z + 1.6, radius + 2.6, steel), (z + 1.6, radius, steel), (z + 0.5, radius - 0.6, black), (z + 0.5, 0, black)], sides=14)


def brake():
    p = Peca('Freio')
    p.lathe([(-14, 0, steel), (-14, 10, steel), (-14, 13.5, steel), (-11, 15, steel), (3, 15, steel), (5, 13, dark), (62, 13, dark), (64, 7, black), (50, 6.2, black), (50, 0, black)], sides=14)
    for i in range(3):
        z = 13 + i * 18
        p.plate(plate if i == 1 else steel, [(z - 5, -14), (z + 5, -14), (z + 9, 0), (z + 5, 14), (z - 5, 14), (z - 1, 0)], 23 - i * 1.2, 2.2, edge=plate)
    p.block(steel, (0, 0, 60), (32, 25, 9), 3)
    bore(p, 64.5, 7.4)
    return p.finish()


def compensator():
    p = Peca('Compensador')
    p.lathe([(-14, 0, steel), (-14, 10, steel), (-14, 14, steel), (-11, 15.5, steel), (1, 15.5, steel), (3, 14, black), (5, 14, black)], sides=14)
    p.loft(steel, [(5, -15, 16, 15.5), (8, -16, 18, 16.5), (50, -16, 18, 16.5), (54, -13, 15, 13.5)], 5, plate)
    for i in range(3):
        z = 15 + i * 13
        p.plate(black, [(z, 10), (z + 6, 10), (z + 8, 18.6), (z + 2, 18.6)], 10, 0)
        for side in (-1, 1): p.plate(black, [(z, 3), (z + 6, 3), (z + 8, 12), (z + 2, 12)], 0.6, 0, x=side * 16.4)
    bore(p, 54, 7.2)
    return p.finish()


def hider():
    p = Peca('QuebraChamas')
    p.lathe([(-14, 0, steel), (-14, 9, steel), (-14, 12.5, steel), (-11, 14, steel), (4, 14, steel), (6, 12, dark), (12, 12, dark), (12, 7, black), (12, 0, black)], sides=14)
    for i in range(5):
        a = math.tau * (i + 0.25) / 5
        with p.under(Matrix.Rotation(a, 4, 'Z')):
            p.plate(dark, [(8, 7.4), (56, 7.6), (60, 10), (58, 13.6), (40, 14.2), (12, 13.4), (8, 12)], 3.7, 1.1, edge=steel)
    p.ring(steel, (0, 0, 38), (0, 0, 1), 12.6, 9.6, 5, sides=14, bevel=0.8)
    return p.finish()


def launcher():
    y = -36
    p = Peca('LancaGranadas')
    p.plate(dark, [(-92, 2), (64, 2), (58, -14), (-86, -14)], 15, 2.4, edge=steel)
    for z in (-70, 40):
        for side in (-1, 1): p.block(steel, (side * 15, -5, z), (6, 14, 22), 1.6)
        p.rod(plate, (18, -5, z), (22, -5, z), 5, sides=8)
    p.loft(olive, [(-104, y - 16, y + 24, 18), (-96, y - 24, y + 28, 24), (-40, y - 25, y + 28, 25), (-34, y - 23, y + 26, 23)], 9, dark)
    p.lathe([(-34, 20, black), (-33, 20, black), (-33, 0, black)], (0, y), 16)
    p.plate(rubber, [(-100, y - 14), (-74, y - 20), (-84, y - 58), (-90, y - 64), (-112, y - 62), (-114, y - 54)], 12, 4)
    p.sweep(steel, spline([(0, y - 22, -40), (0, y - 42, -46), (0, y - 46, -62), (0, y - 34, -82)], 4), 3.2, sides=6, flat=1.6)
    p.block(warn, (0, y + 2, -68), (50.6, 10, 5), 0.6)
    p.block(red, (-25.4, y - 12, -52), (1.6, 6, 6), 0.6)
    body = p.finish()
    t = Peca('Cano')
    t.lathe([(-46, 18.6, steel), (-46, 21, steel), (-30, 22.5, olive), (-28, 24.4, olive), (28, 24.4, olive), (30, 22.4, dark), (70, 22.4, dark), (72, 24.6, steel), (84, 24.6, steel), (86, 23, steel), (86, 19, steel), (80, 18, black), (20, 18, black), (20, 0, black)], (0, y), 18)
    for i in range(5): t.lathe([(-22 + i * 10, 23.8, dark), (-22 + i * 10, 25.6, dark), (-17 + i * 10, 25.6, dark), (-17 + i * 10, 23.8, dark), (-22 + i * 10, 23.8, dark)], (0, y), 18)
    t.lathe([(56, 22, brass), (56, 23.2, brass), (61, 23.2, brass), (61, 22, brass), (56, 22, brass)], (0, y), 18)
    t.lathe([(-46, 0, black), (-46, 18.6, black)], (0, y), 18)
    return body, t.finish()


def compact():
    y = -34
    p = Peca('LancaCurto')
    p.plate(dark, [(-50, 2), (46, 2), (42, -13), (-46, -13)], 14, 2.2, edge=steel)
    for side in (-1, 1): p.block(steel, (side * 14, -5, -4), (6, 13, 40), 1.6)
    p.rod(plate, (17, -5, -4), (21, -5, -4), 5, sides=8)
    p.loft(olive, [(-62, y - 15, y + 22, 17), (-55, y - 23, y + 26, 23), (-24, y - 24, y + 26, 24), (-19, y - 22, y + 24, 22)], 8, dark)
    p.lathe([(-19, 19, black), (-18, 19, black), (-18, 0, black)], (0, y), 16)
    p.block(warn, (0, y + 2, -40), (48.6, 9, 5), 0.6)
    p.block(red, (-24.6, y - 11, -34), (1.6, 6, 6), 0.6)
    p.sweep(steel, spline([(0, y - 21, -24), (0, y - 36, -28), (0, y - 38, -42), (0, y - 22, -54)], 4), 3, sides=6, flat=1.6)
    body = p.finish()
    t = Peca('CanoCurto')
    t.lathe([(-30, 17.6, steel), (-30, 20, steel), (-16, 21.4, olive), (-14, 23.4, olive), (18, 23.4, olive), (20, 21.4, dark), (50, 21.4, dark), (52, 23.6, steel), (62, 23.6, steel), (64, 22, steel), (64, 18.4, steel), (58, 17.4, black), (10, 17.4, black), (10, 0, black)], (0, y), 18)
    for i in range(3): t.lathe([(-9 + i * 9, 22.8, dark), (-9 + i * 9, 24.6, dark), (-4.6 + i * 9, 24.6, dark), (-4.6 + i * 9, 22.8, dark), (-9 + i * 9, 22.8, dark)], (0, y), 18)
    t.lathe([(38, 21, brass), (38, 22.2, brass), (43, 22.2, brass), (43, 21, brass), (38, 21, brass)], (0, y), 18)
    t.lathe([(-30, 0, black), (-30, 17.6, black)], (0, y), 18)
    return body, t.finish()


def vertical():
    p = Peca('Vertical')
    p.plate(dark, [(-24, 2), (24, 2), (20, -13), (-20, -13)], 15, 2.2, edge=steel)
    for side in (-1, 1): p.block(steel, (side * 14.5, -4, 0), (6, 13, 34), 1.6)
    p.plate(rubber, [(-17, -10), (17, -10), (15, -30), (16, -88), (12, -97), (-13, -97), (-17, -88), (-15, -30)], 13.5, 5, edge=dark)
    for i in range(6): p.block(dark, (0, -28 - i * 11, 0), (28, 4.4, 33.5), 1.4)
    p.block(steel, (0, -98, -0.5), (23, 4, 24), 1.4)
    return p.finish()


def angled():
    p = Peca('Angular')
    p.plate(dark, [(-60, 2), (56, 2), (52, -9), (-56, -9)], 14, 2.2, edge=steel)
    for z in (-40, 38):
        for side in (-1, 1): p.block(steel, (side * 14, -4, z), (5.6, 12, 20), 1.6)
    p.plate(rubber, [(52, -7), (56, -14), (18, -24), (-18, -44), (-34, -54), (-52, -52), (-58, -40), (-56, -7)], 13.5, 4.5, edge=dark)
    p.plate(black, [(-46, -14), (-18, -14), (-22, -30), (-40, -38), (-47, -34)], 13.9, 0)
    for i in range(4):
        with p.under(Matrix.Translation((0, -27 - i * 7, 10 - i * 13)) @ spin(-31, 0, 0)): p.block(dark, (0, 0, 0), (28.4, 5, 7), 1.2)
    return p.finish()


def leg():
    p = Peca('Perna')
    p.block(steel, (0, -2, 0), (13, 17, 13), 2)
    p.rod(dark, (0, -6, 0), (0, -112, 0), 6.4, sides=10)
    p.rod(steel, (0, -106, 0), (0, -170, 0), 4.6, sides=8)
    p.ring(steel, (0, -108, 0), (0, 1, 0), 8, 5, 9, sides=10)
    p.block(rubber, (0, -174, 1), (17, 11, 19), 3)
    return p.finish()


def bipod():
    p = Peca('Bipe')
    p.plate(dark, [(-22, 2), (24, 2), (20, -13), (-18, -13)], 15, 2.2, edge=steel)
    for side in (-1, 1): p.block(steel, (side * 14.5, -4, 0), (6, 13, 32), 1.6)
    p.block(dark, (0, -17, 0), (40, 12, 17), 3)
    p.rod(plate, (-24, -18, 0), (24, -18, 0), 4.6, sides=8)
    return p.finish()


def laser():
    p = Peca('Laser')
    p.plate(dark, [(-32, -9), (28, -9), (32, -5), (32, 6), (28, 10), (-32, 10)], 8, 2.2, x=-8, edge=steel)
    p.block(rubber, (-15.6, 0, -8), (2, 11, 30), 0.8)
    p.block(warn, (-16.4, 0, 15), (1.2, 9, 8), 0.3)
    p.rod(steel, (-8, 0.5, 30), (-8, 0.5, 37), 7, sides=12)
    p.rod(red, (-8, 0.5, 35), (-8, 0.5, 37.6), 3.8, sides=10)
    p.rod(steel, (-8, 0, -31), (-8, 0, -36), 6.4, sides=10)
    return p.finish()


def build():
    body, barrel = launcher()
    small, short = compact()
    return [small, short, holo(), double(), scope(), rail('Trilho', -56, 56), rail('TrilhoLongo', -50, 76), bridge(), suppressor(), brake(), compensator(), hider(), body, barrel, vertical(), angled(), bipod(), leg(), laser()]


if __name__ == '__main__':
    reset()
    pieces = build()
    triangles(pieces)
    export('ATTACH/acessorios')
    if '--fotos' in sys.argv:
        os.makedirs('shots/pecas', exist_ok=True)
        for piece in pieces:
            for other in pieces: other.hide_render = other is not piece
            preview('shots/pecas/%s.png' % piece.name, size=300, objects=[piece])
