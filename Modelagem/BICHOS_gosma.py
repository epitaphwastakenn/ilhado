from BICHOS_kit import *


def slime(m, light, dark, shine, width=0.56, height=0.36, crown=True, skirt=8, tip=((0.0, 0.74, -0.03), (0.02, 0.95, -0.09), (0.0, 1.07, -0.2)), voxel=0.018, triangles=1500, seed=3):
    c = Clay(voxel, 0.07)
    c.ball((0, 0.33, 0), (width, height, width), 'corpo')
    c.ball((0, 0.52, -0.01), (width * 0.86, 0.38, width * 0.84), 'corpo', 0.12)
    if crown:
        c.cone(tip[0], tip[1], width * 0.42, width * 0.2, 'topo', 0.14)
        c.cone(tip[1], tip[2], width * 0.2, width * 0.075, 'ponta', 0.05)
    random = np.random.default_rng(seed)
    for i in range(skirt):
        a = math.tau * (i + 0.5) / skirt
        r = width * (0.9 + 0.1 * math.sin(i * 2.4))
        s = 0.15 + 0.035 * math.sin(i * 1.7 + 1)
        c.ball((math.sin(a) * r, 0.07, math.cos(a) * r), (s * 1.2, 0.1 + 0.02 * math.sin(i * 3.1), s * 1.2), 'corpo', 0.13)
    c.box((0, -0.2, 0), (2, 0.2, 2), 'corpo', 0.02, None, 0.005, cut=True)

    def drips(p):
        a = np.arctan2(p[:, 0], p[:, 2])
        edge = 0.24 + 0.05 * np.sin(a * 5 + 0.6) + 0.045 * np.sin(a * 9 + 2.0) + 0.03 * np.sin(a * 3)
        return edge - p[:, 1]

    c.paint(dark, drips)
    return c


def bone_stick(pile, a, b, radius, skin):
    a, b = np.array(a, float), np.array(b, float)
    t = unit(b - a)
    side = unit(np.cross(t, (0.3, 0.2, 1)))
    pile.tube([a, b], [radius, radius], 'Bone', skin, 6, 60)
    for end, out in ((a, -t), (b, t)):
        for s in (-1, 1): pile.sphere(end + side * radius * 0.95 * s + out * radius * 0.5, radius * 1.35, 'Bone', skin, None, 4, 6)


def skull_piece(pile, center, size, rot, skin):
    at = lambda x, y, z: np.array(center) + rot @ (np.array((x, y, z)) * size)
    pile.sphere(at(0, 0.15, -0.05), np.array((0.5, 0.48, 0.55)) * size, 'Bone', skin, rot, 7, 10)
    pile.block(at(0, -0.36, 0.12), np.array((0.5, 0.36, 0.5)) * size, 'Bone', skin, 0.07 * size, rot)
    for s in (-1, 1): pile.sphere(at(s * 0.2, 0.06, 0.4), np.array((0.14, 0.16, 0.12)) * size, 'EyeBlack', skin, rot, 4, 7)
    pile.sphere(at(0, -0.13, 0.46), np.array((0.06, 0.08, 0.06)) * size, 'EyeBlack', skin, rot, 3, 5)
    for k in range(4): pile.block(at((k - 1.5) * 0.12, -0.5, 0.33), np.array((0.09, 0.16, 0.08)) * size, 'CharTeeth', skin, 0.015 * size, rot)


def fish_piece(pile, center, size, rot, skin):
    at = lambda x, y, z: np.array(center) + rot @ (np.array((x, y, z)) * size)
    pile.sphere(at(0, 0, 0), np.array((0.13, 0.24, 0.46)) * size, 'ClothOrange', skin, rot, 7, 9)
    pile.sheet([[at(0, 0.02, -0.36), at(0, -0.02, -0.36)], [at(0, 0.26, -0.72), at(0, -0.26, -0.72)]], 'BruteLight', skin, 0.05 * size, 40)
    pile.sheet([[at(0, 0.2, 0.16), at(0, 0.36, 0.0)], [at(0, 0.2, -0.16), at(0, 0.3, -0.22)]], 'BruteLight', skin, 0.045 * size, 40)
    for s in (-1, 1): pile.sphere(at(s * 0.1, 0.05, 0.27), np.array((0.04, 0.06, 0.06)) * size, 'EyeWhite', skin, rot, 4, 6)
    for s in (-1, 1): pile.sphere(at(s * 0.13, 0.05, 0.285), np.array((0.02, 0.03, 0.03)) * size, 'EyeBlack', skin, rot, 3, 5)


def coin_piece(pile, center, size, rot, skin):
    n = rot @ np.array((0, 0, 1.0))
    c = np.array(center, float)
    pile.tube([c - n * size * 0.14, c + n * size * 0.14], [size, size], 'Gold', skin, 10, 40)


if __name__ == '__main__':
    m = Model('gosma')
    m.bone('corpo', (0, 0, 0))
    m.bone('topo', (0, 0.68, -0.02), 'corpo')
    m.bone('ponta', (0.02, 0.95, -0.09), 'topo')
    m.bone('olhos', (0, 0.6, 0.44), 'corpo')
    m.bone('boca', (0, 0.36, 0.5), 'corpo')
    c = slime(m, 'SlimeLight', 'SlimeDark', 'White')
    c.ball((0, 0.345, 0.54), (0.17, 0.085, 0.13), 'boca', 0.03, cut=True)
    c.cone((-0.2, 0.71, 0.42), (-0.07, 0.66, 0.47), 0.045, 0.05, 'corpo', 0.05, True)
    c.paint('CharMouth', inside(brush((0, 0.345, 0.54), (0.182, 0.097, 0.142))))
    c.paint('GlacierIce', inside(stroke((-0.31, 0.77, 0.15), (-0.22, 0.86, 0.06), 0.07, 0.045), brush((-0.4, 0.62, 0.2), (0.035, 0.05, 0.08))))
    for x, y, z, r in [(0.42, 0.5, -0.2, 0.06), (0.33, 0.66, -0.3, 0.04), (-0.36, 0.42, -0.38, 0.07), (0.1, 0.72, -0.4, 0.05), (0.46, 0.34, 0.22, 0.045), (-0.47, 0.36, 0.05, 0.04)]: c.paint('WaterShallow', inside(brush((x, y, z), r * 1.35)))
    c.lips = 0.16
    skin = c.mesh(1000, 'SlimeLight')
    gel = skin.split(('SlimeLight', 'SlimeDark', 'WaterShallow'))
    skin.sphere((0, 0.285, 0.47), (0.1, 0.035, 0.07), 'CharTongue', 'boca', euler(14), 5, 10)
    skin.spike((0.085, 0.4, 0.51), (0.088, 0.335, 0.525), 0.028, 'CharTeeth', 'boca', 5, steps=1)
    skin.spike((-0.05, 0.292, 0.525), (-0.052, 0.35, 0.53), 0.026, 'CharTeeth', 'boca', 5, steps=1)
    for side in (-1, 1): skin.lid((side * 0.165, 0.6, 0.405), (0.11, 0.125, 0.085), 'SlimeDark', 'corpo', 0.3, side * 16, 18, side * 18, rings=3, sides=12, grow=1.12, shell=0.12)
    skin.tube([(0.1, 0.62, -0.34), (0.2, 0.86, -0.42)], [0.03, 0.03], 'Bone', 'corpo', 7, 60)
    skin.sphere((0.185, 0.89, -0.425), (0.045, 0.045, 0.04), 'Bone', 'corpo', None, 5, 7)
    skin.sphere((0.235, 0.86, -0.43), (0.045, 0.045, 0.04), 'Bone', 'corpo', None, 5, 7)
    inside_skin = follow(c)
    skull_piece(skin, (-0.2, 0.36, -0.16), 0.2, euler(-16, -52, 14), inside_skin)
    bone_stick(skin, (0.1, 0.26, 0.02), (0.33, 0.38, -0.06), 0.022, inside_skin)
    bone_stick(skin, (-0.05, 0.6, -0.12), (0.13, 0.74, -0.02), 0.018, inside_skin)
    coin_piece(skin, (0.3, 0.56, 0.06), 0.05, euler(20, 40), inside_skin)
    coin_piece(skin, (-0.33, 0.6, 0.02), 0.042, euler(-30, 70), inside_skin)
    coin_piece(skin, (0.12, 0.3, -0.34), 0.046, euler(50, 10), inside_skin)
    m.part('Corpo', skin)
    m.part('Gel', gel)
    eyes = Pile()
    for side in (-1, 1):
        eyes.sphere((side * 0.165, 0.6, 0.405), (0.11, 0.125, 0.085), 'EyeWhite', 'olhos', euler(0, side * 18), 8, 12)
        eyes.sphere((side * 0.158, 0.585, 0.466), (0.052, 0.066, 0.034), 'EyeBlack', 'olhos', euler(0, side * 14), 6, 10)
        eyes.sphere((side * 0.158 - 0.018, 0.615, 0.494), (0.017, 0.02, 0.012), 'White', 'olhos', None, 4, 6)
    m.part('Olhos', eyes, 'olhos')
    m.finish(zoom=1.45)
