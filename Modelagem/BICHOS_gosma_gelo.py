from BICHOS_kit import *
from BICHOS_gosma import bone_stick, fish_piece, slime

m = Model('gosma_gelo')
m.bone('corpo', (0, 0, 0))
m.bone('topo', (0, 0.72, -0.02), 'corpo')
m.bone('ponta', (0, 0.98, -0.12), 'topo')
m.bone('olhos', (0, 0.6, 0.5), 'corpo')
m.bone('boca', (0, 0.36, 0.55), 'corpo')
c = slime(m, 'Ice', 'IceDark', 'White', 0.6, 0.38, False, 8, seed=5)
c.ball((0, 0.7, -0.02), (0.42, 0.3, 0.4), 'topo', 0.14)
c.ball((0, 0.36, 0.585), (0.2, 0.075, 0.13), 'boca', 0.03, cut=True)
c.cone((-0.27, 0.75, 0.42), (-0.06, 0.665, 0.52), 0.05, 0.055, 'corpo', 0.05, True)


def snow(p):
    a = np.arctan2(p[:, 0], p[:, 2] + 0.02)
    edge = 0.8 + 0.045 * np.sin(a * 6 + 0.8) + 0.03 * np.sin(a * 11) + 0.05 * np.cos(a)
    return p[:, 1] - edge


c.paint('Snow', snow)
c.paint('CharMouth', inside(brush((0, 0.36, 0.585), (0.212, 0.087, 0.142))))
c.paint('Frost', inside(stroke((-0.42, 0.66, 0.2), (-0.36, 0.74, 0.1), 0.055, 0.04), brush((-0.48, 0.52, 0.22), (0.035, 0.05, 0.08)), brush((0.46, 0.5, -0.26), 0.07), brush((0.5, 0.36, 0.12), 0.055), brush((-0.42, 0.44, -0.38), 0.08)))
c.lips = 0.16
skin = c.mesh(950, 'Ice')
gel = skin.split(('Ice', 'IceDark', 'Frost'))
for i, x in enumerate((-0.13, -0.065, 0.0, 0.065, 0.13)): skin.spike((x, 0.425 - abs(x) * 0.14, 0.555 - abs(x) * 0.35), (x, 0.335 + (i % 2) * 0.025, 0.565 - abs(x) * 0.35), 0.026, 'White', 'boca', 5, steps=1)
for x in (-0.1, 0.1): skin.spike((x, 0.3, 0.56), (x, 0.355, 0.565), 0.024, 'White', 'boca', 5, steps=1)
for side in (-1, 1): skin.lid((side * 0.19, 0.6, 0.455), (0.115, 0.115, 0.085), 'IceDark', 'corpo', 0.34, side * 24, 18, side * 20, rings=3, sides=12, grow=1.12, shell=0.12)
for i in range(11):
    a = math.tau * (i + 0.3) / 11
    r = 0.655 + 0.03 * math.sin(i * 2.1)
    if abs(math.sin(a)) < 0.5 and math.cos(a) > 0: continue
    skin.crystal((math.sin(a) * r * 0.93, 0.03, math.cos(a) * r * 0.93), (math.sin(a) * (r + 0.13), 0.14 + 0.08 * math.sin(i * 1.3) ** 2, math.cos(a) * (r + 0.13)), 0.055, 'GlacierIce', 'corpo', 5, 0.5)
held = follow(c)
fish_piece(skin, (-0.16, 0.42, -0.12), 0.34, euler(-14, -62, 10), held)
fish_piece(skin, (0.24, 0.6, -0.12), 0.22, euler(20, 70, -14), held)
bone_stick(skin, (0.1, 0.24, 0.08), (0.36, 0.34, -0.06), 0.022, held)
m.part('Corpo', skin)
m.part('Gel', gel)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.19, 0.6, 0.455), (0.115, 0.115, 0.085), 'EyeWhite', 'olhos', euler(0, side * 20), 8, 12)
    eyes.sphere((side * 0.18, 0.585, 0.522), (0.045, 0.058, 0.03), 'EyeBlack', 'olhos', euler(0, side * 16), 6, 10)
    eyes.sphere((side * 0.18 - 0.016, 0.612, 0.547), (0.015, 0.018, 0.01), 'White', 'olhos', None, 4, 6)
m.part('Olhos', eyes, 'olhos')
ice = Pile()
for bx, by, bz, tx, ty, tz, r, spin, tone in [
    (0.0, 0.78, -0.1, 0.02, 1.52, -0.26, 0.135, 0.1, 'Crystal'), (0.17, 0.78, -0.12, 0.42, 1.28, -0.22, 0.1, 0.5, 'Frost'), (-0.18, 0.78, -0.1, -0.46, 1.32, -0.14, 0.11, 0.2, 'Crystal'),
    (0.09, 0.72, -0.28, 0.26, 1.14, -0.66, 0.1, 0.7, 'Crystal'), (-0.12, 0.7, -0.3, -0.3, 1.04, -0.68, 0.092, 0.4, 'Frost'), (0.02, 0.8, 0.06, 0.12, 1.16, 0.16, 0.07, 0.3, 'Frost'), (-0.1, 0.8, 0.05, -0.17, 1.08, 0.13, 0.058, 0.9, 'Crystal'),
    (0.0, 0.5, -0.46, 0.03, 0.72, -0.88, 0.085, 0.3, 'Crystal'),
]: ice.crystal((bx, by, bz), (tx, ty, tz), r, tone, 'topo', 6, 0.68, spin, False, 'White' if r > 0.09 else None)
m.part('Brilho', ice, 'topo')
m.finish(zoom=1.4)
