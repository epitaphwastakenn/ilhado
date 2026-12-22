import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

reset()
heart = 345
ink, coal, edge, rune = 'Black', 'ClothBlack', 'MetalDark', 'Magic'

body = Peca('Corpo', smooth=38)


def helix(phase, start, end, radius, pitch, steps):
    out = []
    for i in range(steps + 1):
        z = start + (end - start) * i / steps
        a = math.radians(phase) + (z - start) / pitch * math.tau
        k = min(1, (z - start) / 60 + 0.25) * min(1, (end - z) / 40 + 0.55)
        out.append((math.cos(a) * radius * k, math.sin(a) * radius * k, z))
    return out


for n in range(3):
    body.sweep(coal if n == 1 else ink, helix(n * 120, -640, 214, 9.2, 232, 60), [6, 8.6, 9.4, 9.6, 9.4, 9.8, 10.6], sides=6)
body.lathe([(-600, 0, rune), (-600, 5, rune), (210, 5.6, rune), (210, 0, rune)], sides=6)

for z in (-196, -178, -40, 74, 92):
    body.lathe([(z, 13, coal), (z, 19.5, coal), (z + 4, 21.5, edge), (z + 9, 21.5, edge), (z + 13, 19.5, coal), (z + 13, 13, coal), (z, 13, coal)], sides=8)
wrap = []
for i in range(97):
    a = i / 96 * math.tau * 8
    wrap.append((math.cos(a) * 17.6, math.sin(a) * 17.6, -160 + i / 96 * 116))
body.sweep('CharStrap', wrap, 5.6, sides=6, flat=0.62)
wrap = []
for i in range(85):
    a = i / 84 * math.tau * 7
    wrap.append((math.cos(a) * 17.6, math.sin(a) * 17.6, -24 + i / 84 * 94))
body.sweep('CharStrap', wrap, 5.6, sides=6, flat=0.62)

body.lathe([(-770, 0, ink), (-690, 11, ink), (-672, 17, coal), (-664, 19, edge), (-650, 19, edge), (-640, 12, coal), (-640, 0, coal)], sides=4, turn=math.pi / 4)
for n in range(4):
    with body.under(spin(0, 0, 45 + n * 90)):
        body.sweep(ink, spline([(15, 0, -652), (27, 0, -664), (31, 0, -690), (26, 0, -716)], 4), [6, 5, 3.4, 0.3], sides=4, flat=0.6)

body.lathe([(176, 14, coal), (180, 22, coal), (187, 25, edge), (194, 23, coal), (206, 20, ink), (222, 27, ink), (238, 38, coal), (244, 40, edge), (250, 37, coal), (256, 26, ink), (262, 0, ink)], sides=8, turn=math.pi / 8)
for n in range(8):
    with body.under(spin(0, 0, n * 45)):
        body.plate(rune, [(199, 23.4), (217, 25.2), (229, 32.6), (217, 27.6)], 2.1, 0.5)
for n in range(4):
    with body.under(spin(0, 0, n * 90)):
        body.sweep(ink, spline([(0, 24, 190), (0, 35, 178), (0, 40, 158), (0, 37, 136)], 4), [7, 5.5, 3.6, 0.3], sides=4, flat=0.6, up=(1, 0, 0))


def claw(angle, lean, size=1.0):
    path = spline([(22, 0, 236), (52, 0, 246), (72 * size, 0, 286), (74 * size, 0, 338), (59 * size, 0, 386), (34 * size + lean, 0, 420)], 6)
    with body.under(spin(0, 0, angle)):
        body.sweep(ink, path, [13, 13, 11, 9, 6.4, 0.4], sides=6, flat=0.72)
        body.sweep(ink, spline([(70 * size, 0, 296), (88 * size, 0, 300), (102 * size, 0, 318)], 4), [7, 4.6, 0.3], sides=4, flat=0.6)
        inner = [(x - 9.5 + 6 * i / len(path), y, z + 1) for i, (x, y, z) in enumerate(path[8:26])]
        body.sweep(rune, inner, [0.4, 2.4, 2.4, 1.8, 0.2], sides=4)


for angle, lean in ((40, 0), (140, 5), (220, 3), (320, -4)): claw(angle, lean)


def horn(side, reach, swell, tip):
    path = []
    count = 30
    for i in range(count + 1):
        t = i / count
        a = math.radians(-90 + side * reach * t)
        r = 88 + swell * t * t
        path.append((math.cos(a) * r, 0, heart + math.sin(a) * r * 1.06))
    ahead = (Vector(path[-1]) - Vector(path[-2])).normalized()
    out = (Vector(path[-1]) - Vector((0, 0, heart))).normalized()
    for k in range(1, 6): path.append(tuple(Vector(path[count]) + ahead * tip * k / 5 + out * tip * 0.35 * (k / 5) ** 2))
    body.sweep(ink, path, [13, 15.5, 15.5, 14.2, 12.6, 10.6, 8, 5, 0.3], sides=6, flat=0.62, tint=lambda i, k: edge if k in (0, 5) and 2 < i < 30 else ink)
    return path


right = horn(1, 150, 22, 44)
left = horn(-1, 128, 14, 34)


def thorn(path, at, length, lean):
    base = Vector(path[at])
    ahead = (Vector(path[at + 1]) - base).normalized()
    out = (base - Vector((0, 0, heart))).normalized()
    way = (out + ahead * lean).normalized()
    body.sweep(ink, spline([base + out * 3, base + out * 9 + way * length * 0.4, base + out * 9 + way * length + ahead * length * 0.35], 4), [8.5, 5.4, 0.3], sides=4, flat=0.6, up=(0, 1, 0))


for path, spots in ((right, ((7, 24, 0.4), (12, 40, 0.6), (17, 30, 0.7), (22, 46, 0.9))), (left, ((8, 24, 0.4), (14, 38, 0.6), (20, 32, 0.8)))):
    for at, length, lean in spots: thorn(path, at, length, lean)

pieces = [body.finish()]

stone = Peca('Pedra', (0, 0, heart), smooth=1)
stone.gem(['Magic', 'FleaLight', 'Magic', 'LichPurple'], (0, 0, heart), 42, 70, 56, sides=6, waist=8, turn=math.pi / 6)
pieces.append(stone.finish())

shards = Peca('Lascas', (0, 0, heart), smooth=1)
for n in range(7):
    a = math.tau * n / 7
    lift = (14, -10, 22, -4, 10, -18, 4)[n]
    size = (1, 0.72, 0.86, 0.6, 1.05, 0.7, 0.8)[n]
    with shards.under(Matrix.Translation((math.cos(a) * 62, math.sin(a) * 62, heart + lift)) @ spin((25, -18, 12, 30, -25, 8, -12)[n], (10, 28, -22, 5, 18, -30, 14)[n], n * 51)):
        shards.gem(['Magic', 'LichPurple', 'FleaLight'], (0, 0, 0), 6.4 * size, 17 * size, 13 * size, sides=4)
pieces.append(shards.finish())

triangles(pieces)
export('ARSENAL/cajado')

if '--fotos' in sys.argv:
    album('modelos', 'cajado', (0, 0, -200), 1240)
    shoot('shots/modelos/cajado_6cabeca.png', (0, 1500, 330), (0, 0, 330), width=560, up=(0, 0, 1))
    shoot('shots/modelos/cajado_7cabeca.png', (900, 900, 100), (0, 0, 320), width=460, up=(0, 0, 1))
    tilt = math.radians(52)
    ahead, up = Vector((0, math.sin(tilt), math.cos(tilt))), Vector((0, math.cos(tilt), -math.sin(tilt)))
    hand = Vector((190, -205, 350))
    eye = -hand
    local = lambda v: (v[0], v[1] * math.cos(tilt) - v[2] * math.sin(tilt), v[1] * math.sin(tilt) + v[2] * math.cos(tilt))
    shoot('shots/modelos/cajado_5mao.png', local(eye), local(eye + Vector((0, 0, 1000))), fov=52, up=local((0, 1, 0)))
