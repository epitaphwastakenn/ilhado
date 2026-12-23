def layer(s, points, level, color, thick=0.004, x=0.0, z=0.0, base=0.012):
    s.panel(points, thick, facing((x, -(base + level * 0.0035), z), (0, -1, 0)), color, 0.0)


def disc(cx, cz, r, sides=20, start=0, end=360, squash=1.0):
    full = abs(end - start) >= 360
    count = sides if full else sides + 1
    return [(cx + math.cos(math.radians(start + (end - start) * i / sides)) * r, cz + math.sin(math.radians(start + (end - start) * i / sides)) * r * squash) for i in range(count)]


def band(w, low, high): return [(-w / 2, low), (w / 2, low), (w / 2, high), (-w / 2, high)]


def frame_box(s, w, h, tone, trim, wide=0.055, depth=0.036):
    s.box((0, 0.018, 0), (w + 0.06, 0.06, h + 0.06), dark, 0.0)
    for side in (-1, 1):
        s.panel([(side * (w / 2), -h / 2), (side * (w / 2 + wide), -h / 2 - wide), (side * (w / 2 + wide), h / 2 + wide), (side * (w / 2), h / 2)][::side], depth, facing((0, -0.001, 0), (0, -1, 0)), tone, 0.007)
        s.panel([(-w / 2, side * (h / 2)), (w / 2, side * (h / 2)), (w / 2 + wide, side * (h / 2 + wide)), (-w / 2 - wide, side * (h / 2 + wide))][::side], depth, facing((0, -0.001, 0), (0, -1, 0)), tone, 0.007)
    for side in (-1, 1):
        s.box((side * (w / 2 + 0.004), -0.03, 0), (0.012, 0.012, h + 0.02), trim, 0.003, None, None, 1)
        s.box((0, -0.03, side * (h / 2 + 0.004)), (w + 0.02, 0.012, 0.012), trim, 0.003, None, None, 1)


def palm(s, x, z, tall, lean, level, size=1.0):
    trunk = curve([Vector((x, 0, z)), Vector((x + lean * 0.35, 0, z + tall * 0.5)), Vector((x + lean, 0, z + tall))], 3)
    left = [(p.x - 0.008 + 0.003 * i / len(trunk), p.z) for i, p in enumerate(trunk)]
    right = [(p.x + 0.008 - 0.003 * i / len(trunk), p.z) for i, p in enumerate(trunk)]
    layer(s, left + right[::-1], level, 'BarkDark')
    top = trunk[-1]
    for i, angle in enumerate((-10, 28, 75, 118, 158, 195)):
        a = math.radians(angle)
        tip = Vector((math.cos(a), 0, math.sin(a) * 0.75 - 0.18)) * 0.13 * size
        side = Vector((-math.sin(a), 0, math.cos(a))) * 0.017 * size
        middle = tip * 0.5 + Vector((0, 0, 0.022 * size))
        shape = [(top.x, top.z), (top.x + middle.x + side.x, top.z + middle.z + side.z), (top.x + tip.x, top.z + tip.z), (top.x + middle.x - side.x, top.z + middle.z - side.z)]
        area = sum(shape[k][0] * shape[(k + 1) % 4][1] - shape[(k + 1) % 4][0] * shape[k][1] for k in range(4))
        layer(s, shape if area > 0 else shape[::-1], level + 0.4 + (i % 3) * 0.35, ('LeafDark', 'LeafMid', 'JungleLeafDark')[i % 3])


def pine(s, x, z, size, level, color='PineDark'):
    layer(s, [(x - 0.006, z), (x + 0.006, z), (x + 0.006, z + size * 0.2), (x - 0.006, z + size * 0.2)], level, 'BarkDark')
    for i in range(3):
        w = size * (0.3 - i * 0.07)
        b = z + size * (0.16 + i * 0.25)
        layer(s, [(x - w, b), (x + w, b), (x, b + size * 0.4)], level + 0.3 + i * 0.3, color)


def quadro_grande():
    w, h = 0.9, 0.6
    s = Shape()
    frame_box(s, w, h, dark, 'Brass')
    s.done('Corpo')
    t = Shape()
    for i, (a, b, c) in enumerate(((-0.02, 0.07, 'ClothOrange'), (0.07, 0.15, 'PlasterOchre'), (0.15, 0.23, 'ClothYellow'), (0.23, 0.3, 'PlasterCream'))): layer(t, band(w, a, b), 0, c)
    layer(t, disc(0.12, -0.02, 0.1, 18, 0, 180), 1, 'PlasterWhite')
    for i, (a, b, c) in enumerate(((-0.1, -0.02, 'Denim'), (-0.2, -0.1, 'ClothNavy'), (-0.3, -0.2, 'ClothNavy'))): layer(t, band(w, a, b), 0, c)
    for x, z, l in ((0.12, -0.035, 0.18), (0.1, -0.06, 0.13), (0.15, -0.085, 0.1), (0.11, -0.115, 0.07)): layer(t, [(x - l / 2, z - 0.005), (x + l / 2, z - 0.005), (x + l / 2 - 0.01, z + 0.005), (x - l / 2 + 0.01, z + 0.005)], 1, 'PlasterOchre')
    layer(t, [(-0.45, -0.3), (0.05, -0.3), (-0.04, -0.2), (-0.17, -0.12), (-0.3, -0.09), (-0.45, -0.08)], 1.4, 'LeafDark')
    layer(t, [(-0.45, -0.3), (0.16, -0.3), (0.05, -0.245), (-0.1, -0.21), (-0.45, -0.19)], 2.4, 'JungleLeafDark')
    palm(t, -0.25, -0.13, 0.25, 0.07, 3.2, 1.15)
    palm(t, -0.34, -0.12, 0.18, -0.04, 3.2, 0.95)
    t.done('Tela0')
    t = Shape()
    layer(t, band(w, -0.3, 0.3), 0, 'PlasterSky')
    layer(t, disc(-0.29, 0.19, 0.045, 16), 1, 'PlasterCream')
    layer(t, [(-0.45, -0.05), (0.45, -0.05), (0.45, 0.05), (0.33, 0.17), (0.2, 0.06), (0.03, 0.25), (-0.14, 0.05), (-0.25, 0.13), (-0.45, -0.02)], 1, 'SlateRock')
    layer(t, [(0.03, 0.25), (-0.035, 0.173), (-0.005, 0.15), (0.02, 0.175), (0.05, 0.14), (0.095, 0.178)], 2, 'White')
    layer(t, [(0.33, 0.17), (0.285, 0.131), (0.31, 0.115), (0.34, 0.13), (0.37, 0.13)], 2, 'White')
    layer(t, [(-0.25, 0.13), (-0.29, 0.1), (-0.265, 0.085), (-0.24, 0.1), (-0.215, 0.1)], 2, 'White')
    layer(t, [(-0.45, -0.05), (-0.45, -0.12), (0.45, -0.12), (0.45, -0.02), (0.22, -0.04), (0.0, -0.01), (-0.2, -0.05)], 2, 'PineMid')
    layer(t, band(w, -0.22, -0.12), 1.4, 'Denim')
    for x, z, l in ((0.05, -0.15, 0.2), (-0.2, -0.17, 0.14), (0.25, -0.18, 0.12)): layer(t, [(x - l / 2, z), (x + l / 2, z), (x + l / 2 - 0.01, z + 0.008), (x - l / 2 + 0.01, z + 0.008)], 2.4, 'PlasterSky')
    layer(t, [(-0.45, -0.3), (0.45, -0.3), (0.45, -0.21), (0.1, -0.235), (-0.2, -0.2), (-0.45, -0.2)], 2.6, 'PineDark')
    for x, z, k in ((-0.36, -0.23, 0.26), (-0.25, -0.24, 0.2), (0.3, -0.24, 0.24), (0.39, -0.23, 0.18), (0.19, -0.25, 0.15)): pine(t, x, z, k, 3.4, 'PineMid' if k > 0.21 else 'PineDark')
    t.done('Tela1')
    t = Shape()
    layer(t, band(w, -0.08, 0.3), 0, 'PlasterCream')
    layer(t, band(w, -0.3, -0.08), 0, 'ClothNavy')
    for cx, cz, k in ((-0.28, 0.18, 1.0), (0.3, 0.12, 0.8)):
        for dx, dz, r in ((-0.05, 0, 0.035), (0, 0.015, 0.05), (0.055, 0, 0.036)): layer(t, disc(cx + dx * k, cz + dz * k, r * k, 14), 1 + (0.4 if dz else 0), 'White')
    layer(t, [(-0.17, -0.11), (0.13, -0.11), (0.19, -0.04), (-0.22, -0.04)], 2.2, 'HullRed')
    layer(t, [(-0.215, -0.055), (0.18, -0.055), (0.19, -0.04), (-0.22, -0.04)], 3.2, 'PlasterCream')
    layer(t, [(-0.012, -0.04), (0.002, -0.04), (0.002, 0.25), (-0.012, 0.25)], 2.2, 'BarkDark')
    layer(t, [(0.012, -0.02), (0.165, -0.02), (0.012, 0.235)], 2.2, 'White')
    layer(t, [(-0.022, -0.02), (-0.022, 0.2), (-0.17, -0.02)], 2.2, 'PlasterOchre')
    layer(t, [(0.002, 0.25), (0.002, 0.215), (0.06, 0.232)], 3.2, 'HullRed')
    for row, (z, c) in enumerate(((-0.1, 'Denim'), (-0.165, 'ClothBlue'), (-0.235, 'Denim'))):
        points = [(-0.45, -0.3), (0.45, -0.3)]
        for i in range(19): points.append((0.45 - 0.05 * i, z + (0.014 if (i + row) % 2 else -0.006)))
        layer(t, points, 2.8 + row * 0.9, c)
    t.done('Tela2')
    t = Shape()
    layer(t, band(w, -0.3, 0.3), 0, 'ClothNavy')
    layer(t, disc(0.25, 0.16, 0.07, 20), 1, 'PlasterCream')
    layer(t, disc(0.28, 0.18, 0.058, 20), 2, 'ClothNavy')
    for i in range(16): layer(t, disc(-0.42 + noise(i * 3.1) * 0.84, 0.0 + noise(i * 5.7 + 2) * 0.27, 0.004 + noise(i) * 0.004, 4, 45, 405), 1, 'PlasterCream')
    layer(t, [(-0.45, -0.3), (0.45, -0.3), (0.45, -0.06), (0.25, -0.02), (0.05, -0.08), (-0.2, -0.03), (-0.45, -0.09)], 1.4, 'SlateDark')
    layer(t, [(-0.45, -0.3), (0.45, -0.3), (0.45, -0.13), (0.15, -0.15), (-0.1, -0.12), (-0.45, -0.16)], 2.2, 'SnowShadow')
    layer(t, [(-0.13, -0.17), (0.09, -0.17), (0.09, -0.06), (-0.13, -0.06)], 3.0, wood)
    layer(t, [(-0.17, -0.065), (0.13, -0.065), (0.055, 0.035), (-0.095, 0.035)], 4.0, 'Snow')
    layer(t, [(0.03, 0.03), (0.06, 0.03), (0.06, 0.07), (0.03, 0.07)], 3.0, 'RockDark')
    layer(t, [(-0.1, -0.135), (-0.045, -0.135), (-0.045, -0.085), (-0.1, -0.085)], 4.0, 'ClothYellow')
    layer(t, [(0.0, -0.17), (0.045, -0.17), (0.045, -0.085), (0.0, -0.085)], 4.0, 'BarkDark')
    for x, z, k in ((-0.33, -0.18, 0.28), (-0.24, -0.2, 0.2), (0.26, -0.19, 0.25), (0.37, -0.17, 0.19)): pine(t, x, z, k, 3.2, 'PineDark')
    layer(t, [(-0.45, -0.3), (0.45, -0.3), (0.45, -0.22), (0.1, -0.2), (-0.15, -0.23), (-0.45, -0.21)], 5.0, 'Snow')
    t.done('Tela3')


def quadro_pequeno():
    w, h = 0.36, 0.46
    s = Shape()
    frame_box(s, w, h, wood, 'BrassDark', 0.045, 0.032)
    s.done('Corpo')
    t = Shape()
    layer(t, band(w, -0.23, 0.23), 0, 'PlasterOchre')
    layer(t, [(-0.13, -0.23), (0.13, -0.23), (0.115, -0.1), (0.07, -0.045), (-0.07, -0.045), (-0.115, -0.1)], 1, 'CharFurDark')
    layer(t, [(-0.045, -0.23), (0.045, -0.23), (0.05, -0.12), (0, -0.085), (-0.05, -0.12)], 2, 'PlasterWhite')
    for side in (-1, 1):
        layer(t, [(side * 0.03, 0.09), (side * 0.1, 0.06), (side * 0.098, 0.165)][::side], 1.4, 'CharFurDark')
        layer(t, [(side * 0.048, 0.095), (side * 0.088, 0.08), (side * 0.087, 0.138)][::side], 2.4, 'PlasterPink')
    layer(t, disc(0, 0.03, 0.105, 20, 0, 360, 0.86), 2.2, 'CharFurDark')
    layer(t, disc(0, -0.008, 0.055, 16, 0, 360, 0.75), 3.2, 'PlasterWhite')
    for side in (-1, 1):
        layer(t, disc(side * 0.045, 0.045, 0.021, 14), 3.2, 'LeafMid')
        layer(t, disc(side * 0.045, 0.045, 0.012, 12, 0, 360, 1.5), 4.2, 'Black')
        for k in (-1, 0, 1): layer(t, [(side * 0.05, -0.008 + k * 0.004), (side * 0.13, -0.004 + k * 0.018), (side * 0.13, -0.001 + k * 0.018), (side * 0.05, -0.005 + k * 0.004)][::side], 4.2, 'PlasterWhite')
    layer(t, [(-0.012, 0.012), (0, -0.002), (0.012, 0.012)], 4.2, 'PlasterPink')
    layer(t, [(-0.05, -0.115), (0.05, -0.115), (0.052, -0.098), (-0.052, -0.098)], 3.2, 'HullRed')
    layer(t, disc(0, -0.122, 0.014, 12), 4.2, 'Brass')
    t.done('Tela0')
    t = Shape()
    layer(t, band(w, -0.23, 0.23), 0, 'PlasterCream')
    layer(t, band(w, -0.23, -0.13), 1, 'RoofTile')
    layer(t, [(-0.05, -0.17), (0.05, -0.17), (0.07, -0.08), (0.045, -0.01), (-0.045, -0.01), (-0.07, -0.08)], 2, 'Denim')
    layer(t, [(-0.062, -0.11), (0.062, -0.11), (0.066, -0.085), (-0.066, -0.085)], 3, 'PlasterWhite')
    for i, (x, z) in enumerate(((0, 0.13), (-0.075, 0.09), (0.08, 0.1), (-0.035, 0.05), (0.045, 0.035))):
        layer(t, [(-0.003, -0.01), (0.003, -0.01), (x + 0.003, z), (x - 0.003, z)], 1.4, 'LeafDark')
        tone = ('ClothRed', 'PlasterOchre', 'BlossomPink', 'White', 'ClothOrange')[i]
        for k in range(6):
            a = math.tau * k / 6
            layer(t, disc(x + math.cos(a) * 0.02, z + math.sin(a) * 0.02, 0.0145, 8), 2.4 + (k % 2) * 0.35 + (i % 2) * 0.8, tone)
        layer(t, disc(x, z, 0.012, 10), 4.4, 'Brass')
    t.done('Tela1')
    t = Shape()
    layer(t, band(w, -0.23, 0.23), 0, 'Denim')
    layer(t, disc(0, 0, 0.15, 28), 1, 'PlasterCream')
    layer(t, disc(0, 0, 0.13, 28), 2, 'ClothNavy')
    for k in range(4):
        a = math.radians(45 + k * 90)
        n = Vector((math.cos(a), math.sin(a)))
        p = Vector((-n.y, n.x))
        layer(t, [tuple(n * 0.095), tuple(p * 0.02), tuple(-p * 0.02)], 3, 'BrassDark')
    for k in range(4):
        a = math.radians(k * 90)
        n = Vector((math.cos(a), math.sin(a)))
        p = Vector((-n.y, n.x))
        layer(t, [tuple(n * 0.125), tuple(p * 0.024), (0, 0)], 4, 'PlasterCream')
        layer(t, [tuple(n * 0.125), (0, 0), tuple(-p * 0.024)], 4, 'HullRed' if k == 1 else 'Brass')
    layer(t, disc(0, 0, 0.013, 12), 5, 'PlasterCream')
    t.done('Tela2')


def prateleira_parede():
    s = Shape()
    s.box((0, -0.122, 0), (1.0, 0.24, 0.034), wood, 0.008, None, None, 2)
    s.box((0, -0.006, -0.034), (0.92, 0.012, 0.05), dark, 0.004)
    for x in (-1, 1):
        s.box((x * 0.36, -0.011, -0.105), (0.034, 0.022, 0.18), 'MetalDark', 0.005)
        s.box((x * 0.36, -0.115, -0.024), (0.034, 0.2, 0.014), 'MetalDark', 0.004)
        path = curve([(x * 0.36, -0.018, -0.175), (x * 0.36, -0.075, -0.135), (x * 0.36, -0.13, -0.085), (x * 0.36, -0.195, -0.032)], 4)
        s.tube(path, 0.0105, 6, 'MetalDark')
        for z in (-0.06, -0.15): s.rivet((x * 0.36, -0.0215, z), (0, -1, 0), 0.0085, 'MetalLight')
    end = shelf_books(s, -0.47, -0.27, -0.11, 0.0175, 0.27, 12, 0.16)
    book(s, end + 0.03, -0.11, 0.0175, 0.03, 0.2, 0.15, 'PlasterOchre', 'BrassDark', -10)
    s.done('Corpo')


def drape(s, rows, folds, color, hem=None, thick=0.012, base=-0.085, seed=0.0):
    count = folds * 6 + 1
    piece = bmesh.new()
    rings = []
    for left, right, z, amp in rows:
        front, rear = [], []
        for i in range(count):
            t = i / (count - 1)
            wave = math.sin(t * folds * math.tau + seed) * amp
            sway = math.sin(z * 2.3 + t * 5 + seed) * amp * 0.25
            x = left + (right - left) * t
            front.append(piece.verts.new((x, base + wave + sway - thick / 2, z)))
            rear.append(piece.verts.new((x, base + wave + sway + thick / 2, z)))
        rings.append(front + rear[::-1])
    size = count * 2
    for k, (a, b) in enumerate(zip(rings, rings[1:])):
        tone = s.slot(hem if hem and k >= len(rings) - 2 else color)
        for i in range(size): piece.faces.new((a[i], b[i], b[(i + 1) % size], a[(i + 1) % size])).material_index = tone
    for ring, flip in ((rings[0], True), (rings[-1], False)):
        for i in range(count - 1):
            quad = (ring[i], ring[i + 1], ring[size - 2 - i], ring[size - 1 - i])
            piece.faces.new(quad if flip else quad[::-1]).material_index = s.slot(hem if hem and not flip else color)
    s.take(piece, Matrix.Identity(4))


def cortina():
    s = Shape()
    s.tube([(-0.82, -0.117, 0), (0.82, -0.117, 0)], 0.0145, 10, 'Brass')
    for x in (-1, 1):
        s.lathe([(0.016, 0, 'BrassDark'), (0.022, 0.006, 'BrassDark'), (0.022, 0.014, 'Brass'), (0.014, 0.022, 'Brass'), (0.03, 0.045, 'Brass'), (0.034, 0.062, 'Brass'), (0.024, 0.085, 'Brass'), (0, 0.095, 'Brass')], 12, facing((x * 0.815, -0.117, 0), (x, 0, 0)), (False, False))
        s.lathe([(0.032, 0, 'BrassDark'), (0.032, 0.008, 'Brass'), (0.014, 0.014, 'Brass'), (0.012, 0.107, 'Brass')], 12, facing((x * 0.73, 0, 0), (0, -1, 0)), (True, False))
        s.ring((x * 0.73, -0.117, 0), 0.019, 0.0065, 'BrassDark', 14, 6, spin('Y', 90))
    s.done('Corpo')
    top, low = -0.03, -1.3
    levels = [0, 0.06, 0.2, 0.4, 0.6, 0.8, 0.93, 1.0]
    c = Shape()
    for side in (-1, 1):
        rows = []
        for t in levels:
            a, b = -0.03, 0.7
            rows.append((min(side * a, side * b), max(side * a, side * b), top + (low - top) * t, 0.012 + 0.016 * t))
        drape(c, rows, 6, main, deep, 0.012, -0.117 - side * 0.006, side * 0.8)
        for i in range(6): c.ring((side * (0.06 + i * 0.118), -0.117, -0.006), 0.0215, 0.004, 'BrassDark', 12, 5, spin('Y', 90))
    c.done('Fechada')
    o = Shape()
    for side in (-1, 1):
        rows = []
        for t in (0, 0.06, 0.18, 0.32, 0.46, 0.56, 0.62, 0.68, 0.8, 0.92, 0.965, 1.0):
            tie = math.exp(-((t - 0.62) / 0.2) ** 2)
            inner = 0.36 + 0.2 * tie + 0.03 * t
            rows.append((min(side * inner, side * (0.7)), max(side * inner, side * (0.7)), top + (low - top) * t, 0.022 - 0.006 * tie))
        drape(o, rows, 5, main, deep, 0.012, -0.117, side * 0.8)
        z = top + (low - top) * 0.62
        o.ring((side * 0.632, -0.118, z), 0.062, 0.0125, pale, 20, 8)
        o.lathe([(0.011, 0, 'BrassDark'), (0.016, 0.02, pale), (0.02, 0.09, pale), (0.012, 0.092, pale)], 10, Matrix.Translation((side * 0.58, -0.167, z - 0.1)))
        for i in range(4): o.ring((side * (0.4 + i * 0.09), -0.117, -0.006), 0.0215, 0.004, 'BrassDark', 12, 5, spin('Y', 90))
    o.done('Aberta')


def relogio_parede():
    s = Shape()
    face_z = 0.09
    at = facing((0, -0.0005, face_z), (0, -1, 0))
    s.lathe([(0.19, -0.045, dark), (0.19, 0, dark), (0.206, 0.012, dark), (0.206, 0.04, wood), (0.196, 0.058, wood), (0.176, 0.064, wood), (0.172, 0.062, 'Brass'), (0.163, 0.066, 'Brass'), (0.158, 0.058, 'Brass'), (0.158, 0.046, 'PlasterWhite'), (0, 0.046, 'PlasterWhite')], 32, at, (True, False))
    for i in range(12):
        a = math.tau * i / 12
        big = i % 3 == 0
        r = 0.133
        turn = spin('Y', math.degrees(a))
        s.box(Vector((0, -0.048, face_z)) + turn @ Vector((0, 0, r)), (0.012 if big else 0.0065, 0.004, 0.034 if big else 0.02), 'Black', 0.0, turn)
    s.lathe([(0.007, 0.044, 'BrassDark'), (0.007, 0.0585, 'BrassDark'), (0, 0.0585, 'BrassDark')], 10, at, (False, False))
    s.panel([(-0.115, 0.0), (-0.115, -0.22), (-0.07, -0.29), (0.07, -0.29), (0.115, -0.22), (0.115, 0.0)], 0.09, facing((0, 0.0445, -0.04), (0, -1, 0)), wood, 0.009)
    s.panel([(-0.078, 0.0), (-0.078, -0.13), (-0.05, -0.17), (0.05, -0.17), (0.078, -0.13), (0.078, 0.0)], 0.0045, facing((0, -0.044, -0.13), (0, -1, 0)), 'Brass', 0.0015, 1)
    s.panel([(-0.068, 0.0), (-0.068, -0.121), (-0.044, -0.158), (0.044, -0.158), (0.068, -0.121), (0.068, 0.0)], 0.0055, facing((0, -0.0445, -0.135), (0, -1, 0)), 'BarkDark', 0.0)
    for x in (-1, 1): s.lathe([(0.02, 0, dark), (0.026, 0.02, dark), (0.012, 0.045, wood), (0, 0.055, wood)], 10, facing((x * 0.128, -0.022, -0.075), (0, 0, -1)), (True, False))
    s.done('Corpo')
    p = Shape()
    p.box((0, 0, -0.068), (0.0055, 0.003, 0.136), 'BrassDark', 0.0)
    p.lathe([(0.026, 0, 'BrassDark'), (0.028, 0.004, 'Brass'), (0.02, 0.008, 'Brass'), (0, 0.0095, 'Brass')], 16, facing((0, 0.002, -0.128), (0, -1, 0)), (True, False))
    p.done('Pendulo').location = (0, -0.0535, -0.1)
    for name, long, wide, y in (('Horas', 0.082, 0.014, -0.053), ('Minutos', 0.124, 0.0095, -0.0575)):
        g = Shape()
        g.panel([(-wide * 0.4, -0.024), (wide * 0.4, -0.024), (wide * 0.5, long * 0.62), (0, long), (-wide * 0.5, long * 0.62)], 0.003, facing((0, 0, 0), (0, -1, 0)), 'Black', 0.0)
        if name == 'Minutos': g.lathe([(0.011, 0.002, 'Brass'), (0.011, 0.007, 'Brass'), (0, 0.009, 'Brass')], 12, facing((0, 0, 0), (0, -1, 0)), (False, False))
        g.done(name).location = (0, y, face_z)
    bpy.context.view_layer.update()


def trofeu_cervo():
    s = Shape()
    shield = [(0, -0.3), (0.1, -0.25), (0.17, -0.14), (0.185, 0.02), (0.17, 0.14), (0.2, 0.2), (0.11, 0.235), (0, 0.265), (-0.11, 0.235), (-0.2, 0.2), (-0.17, 0.14), (-0.185, 0.02), (-0.17, -0.14), (-0.1, -0.25)]
    s.panel(shield, 0.071, facing((0, 0.0445, 0), (0, -1, 0)), dark, 0.009)
    s.panel([(x * 0.86, z * 0.88) for x, z in shield], 0.014, facing((0, -0.025, 0), (0, -1, 0)), wood, 0.006)
    s.box((0, -0.041, -0.215), (0.1, 0.006, 0.03), 'Brass', 0.003, None, None, 1)
    fur, belly = 'LogLight', 'PlasterCream'
    neck = curve([(0, -0.052, -0.045), (0, -0.12, -0.03), (0, -0.2, 0.05), (0, -0.25, 0.14)], 4)
    s.tube(neck, [0.122 - 0.05 * (k / (len(neck) - 1)) ** 0.8 for k in range(len(neck))], 14, fur, False, 1.12, True, (0, 0, 1))
    throat = curve([(0, -0.1, -0.1), (0, -0.175, -0.075), (0, -0.255, 0.005), (0, -0.29, 0.075)], 4)
    s.tube(throat, [0.066 - 0.028 * k / (len(throat) - 1) for k in range(len(throat))], 10, belly, False, 1.0, True, (0, 0, 1))
    head = [((0, -0.17, 0.185), 0.035), ((0, -0.205, 0.182), 0.07), ((0, -0.255, 0.17), 0.08), ((0, -0.315, 0.145), 0.068), ((0, -0.375, 0.115), 0.05), ((0, -0.425, 0.09), 0.043), ((0, -0.455, 0.075), 0.036), ((0, -0.468, 0.069), 0.02)]
    s.tube([p for p, _ in head], [r for _, r in head], 14, fur, False, 0.94, True, (0, 0, 1))
    s.cushion((0, -0.41, 0.076), (0.074, 0.11, 0.05), belly, 0.024, 0.002, spin('X', 26), 5)
    s.blob((0, -0.467, 0.082), (0.025, 0.017, 0.018), 'Black', 1, 0.0, 2)
    for x in (-1, 1):
        s.blob((x * 0.068, -0.292, 0.178), (0.012, 0.017, 0.016), 'Black', 1, 0.0, 2)
        s.blob((x * 0.076, -0.299, 0.184), (0.004, 0.004, 0.004), 'White', 1, 0.0, 1)
        s.leaf((x * 0.06, -0.205, 0.21), (x * 0.205, -0.19, 0.245), 0.078, fur, belly, 0.0, 0.45, 6, (0, 0.35, 0.95))
        beam = curve([(x * 0.032, -0.215, 0.235), (x * 0.075, -0.19, 0.33), (x * 0.18, -0.165, 0.42), (x * 0.235, -0.2, 0.53), (x * 0.2, -0.26, 0.63)], 4)
        s.tube(beam, [0.0175 - 0.0125 * k / (len(beam) - 1) for k in range(len(beam))], 8, 'Bone')
        s.ring((x * 0.033, -0.214, 0.24), 0.0195, 0.0065, 'CharFurDark', 10, 6, spin('Y', x * 24))
        for i, (start, reach) in enumerate(((3, (x * 0.02, -0.12, 0.055)), (8, (x * 0.035, -0.075, 0.12)), (11, (x * 0.07, 0.02, 0.1)))):
            a = beam[start]
            tip = a + Vector(reach)
            s.tube(curve([a, (a + tip) / 2 + Vector((x * 0.012, -0.012, -0.012)), tip], 3), [0.0125, 0.0115, 0.0102, 0.0088, 0.007, 0.0052, 0.0035], 7, 'Bone')
    s.done('Corpo')


def pot(s, radius, tall, tone, rim, soil=True, saucer=True, foot=0.0):
    if saucer: s.lathe([(radius * 0.86, foot, rim), (radius * 1.02, foot + 0.012, rim), (radius * 1.05, foot + 0.026, rim), (radius * 0.98, foot + 0.026, rim), (radius * 0.8, foot + 0.014, rim), (0, foot + 0.013, rim)], 20, None, (True, False))
    z = foot + (0.0145 if saucer else 0)
    s.lathe([(radius * 0.7, z, tone), (radius * 0.74, z + 0.008, tone), (radius * 0.86, z + tall * 0.45, tone), (radius * 0.95, z + tall * 0.78, tone), (radius * 1.06, z + tall * 0.8, rim), (radius * 1.09, z + tall * 0.83, rim), (radius * 1.09, z + tall * 0.97, rim), (radius * 1.05, z + tall, rim), (radius * 0.93, z + tall, rim), (radius * 0.9, z + tall * 0.9, 'Soil'), (0, z + tall * 0.93, 'Soil')], 20, None, (True, False))
    return z + tall * 0.92


def big_leaf(s, base, tip, wide, color, back, droop):
    s.leaf(base, tip, wide, color, back, droop, 0.24, 8, None, lambda t: (0.55 + 0.9 * t if t < 0.35 else 0.87 * math.cos((t - 0.35) / 0.65 * math.pi / 2) ** 0.75 + 0.02) if t > 0.01 else 0.3)


def planta_vaso():
    s = Shape()
    level = pot(s, 0.19, 0.31, main, deep)
    for i in range(7): s.blob((math.cos(i * 2.4) * 0.1, math.sin(i * 2.4) * 0.1, level + 0.004), (0.028, 0.024, 0.014), ('RockLight', 'Gravel', 'RockMid')[i % 3], i, 0.12, 1)
    for i in range(13):
        a = i * 2.399 + 0.4
        k = i / 12
        lift = 0.95 - 0.52 * k
        reach = 0.12 + 0.24 * k
        foot = Vector((math.cos(a) * 0.035, math.sin(a) * 0.035, level - 0.01))
        joint = Vector((math.cos(a) * reach, math.sin(a) * reach, level + lift * 0.72))
        path = curve([foot, foot * 0.5 + joint * 0.5 + Vector((-math.cos(a) * 0.03, -math.sin(a) * 0.03, 0.05)), joint], 4)
        s.tube(path, [0.0105 - 0.005 * j / (len(path) - 1) for j in range(len(path))], 6, 'FernGreen')
        size = 0.3 - 0.07 * abs(k - 0.5)
        out = Vector((math.cos(a), math.sin(a), 0.35 - 0.6 * k)).normalized()
        big_leaf(s, joint - out * 0.012, joint + out * size, size * 0.82, ('LeafMid', 'JungleLeafLight', 'LeafDark')[i % 3], 'JungleLeafDark', 0.09)
    s.done('Corpo')


def vaso_flores():
    s = Shape()
    s.lathe([(0.042, 0, deep), (0.048, 0.006, deep), (0.075, 0.05, main), (0.084, 0.09, main), (0.078, 0.125, main), (0.079, 0.128, deep), (0.069, 0.146, deep), (0.05, 0.168, main), (0.038, 0.19, main), (0.04, 0.215, main), (0.052, 0.232, deep), (0.048, 0.234, deep), (0.034, 0.215, bark), (0, 0.205, bark)], 20, None, (True, False))
    heads = ((0.0, 0.0, 0.5), (0.085, 0.03, 0.44), (-0.08, 0.045, 0.45), (0.03, -0.09, 0.42), (-0.05, -0.075, 0.46), (0.1, -0.06, 0.37), (-0.12, -0.02, 0.375))
    for i, (x, y, z) in enumerate(heads):
        top = Vector((x, y, z))
        up = Vector((x * 1.6, y * 1.6, 0.18)).normalized()
        place = facing(top, up)
        path = curve([(x * 0.12, y * 0.12, 0.2), (x * 0.4, y * 0.4, 0.31), top - up * 0.008], 4)
        s.tube(path, 0.0042, 6, 'LeafDark')
        s.lathe([(0.0045, -0.017, 'LeafDark'), (0.0105, -0.006, 'LeafDark'), (0.0135, 0.0035, 'LeafDark')], 9, place)
        if i % 3 == 2:
            s.lathe([(0.006, -0.012, 'LeafDark'), (0.026, 0.004, 'PlasterWhite'), (0.031, 0.024, 'PlasterWhite'), (0.022, 0.046, 'PlasterWhite'), (0.006, 0.05, 'PlasterWhite')], 10, place)
            continue
        for r, (count, long, tilt) in enumerate(((8, 0.043, 0.012), (6, 0.03, 0.022))):
            for k in range(count):
                a = math.tau * (k + r * 0.5) / count
                tip = place @ Vector((math.cos(a) * long, math.sin(a) * long, tilt))
                foot = place @ Vector((math.cos(a) * 0.004, math.sin(a) * 0.004, 0.004 + r * 0.004))
                side = place.to_3x3() @ Vector((-math.sin(a), math.cos(a), 0))
                s.leaf(foot, tip, 0.026, pale, pale, 0.0, 0.18, 3, side)
        s.lathe([(0.011, 0.002, 'Brass'), (0.0125, 0.009, 'Brass'), (0.006, 0.015, 'Brass'), (0, 0.016, 'Brass')], 9, place, (False, False))
    for i in range(8):
        a = i * 2.399 + 1
        s.leaf((math.cos(a) * 0.02, math.sin(a) * 0.02, 0.215), (math.cos(a) * (0.11 + 0.02 * (i % 3)), math.sin(a) * (0.11 + 0.02 * (i % 3)), 0.29 + 0.03 * (i % 4)), 0.045, ('LeafMid', 'FernGreen')[i % 2], 'LeafDark', 0.03)
    s.done('Corpo')


def mosaic(s, columns, rows, cell, top, tone):
    piece = bmesh.new()
    for r in range(rows):
        c = 0
        y0, y1 = (-rows / 2 + r) * cell, (-rows / 2 + r + 1) * cell
        while c < columns:
            color = tone(c, r)
            e = c
            while e < columns and tone(e, r) == color: e += 1
            x0, x1 = (-columns / 2 + c) * cell, (-columns / 2 + e) * cell
            piece.faces.new([piece.verts.new(p) for p in ((x0, y0, top), (x1, y0, top), (x1, y1, top), (x0, y1, top))]).material_index = s.slot(color)
            c = e
    s.take(piece, Matrix.Identity(4))


def tapete_grande():
    s = Shape()
    columns, rows, cell = 46, 30, 0.05

    def tone(c, r):
        x, y = abs(c - (columns - 1) / 2), abs(r - (rows - 1) / 2)
        edge = min(columns / 2 - 0.5 - x, rows / 2 - 0.5 - y)
        if edge < 1: return deep
        if edge < 2: return 'PlasterCream'
        if edge < 4:
            k = int(c + r) % 4
            return pale if k < 2 else deep
        if edge < 5: return 'PlasterCream'
        span = (x % 12)
        near = abs(span - 0.0) if x < 6 else abs(12 - span) if span > 6 else span
        diamond = near + y
        if diamond < 1.6: return 'PlasterCream'
        if diamond < 3.1: return 'BrassDark'
        if diamond < 4.6: return 'PlasterCream'
        if diamond < 6.1: return deep
        if diamond < 7.1: return pale
        corner = (columns / 2 - 5.5 - x) + (rows / 2 - 5.5 - y)
        if corner < 2.1: return 'BrassDark'
        if corner < 3.1: return 'PlasterCream'
        return main

    mosaic(s, columns, rows, cell, 0.0125, tone)
    w, d = columns * cell, rows * cell
    s.box((0, 0, 0.0042), (w, d, 0.0078), deep, 0.0)
    for side in (-1, 1):
        s.box((side * (w / 2 + 0.004), 0, 0.0066), (0.009, d + 0.017, 0.0126), deep, 0.003, None, None, 1)
        s.box((0, side * (d / 2 + 0.004), 0.0066), (w + 0.001, 0.009, 0.0126), deep, 0.003, None, None, 1)
    for side in (-1, 1):
        for i in range(37):
            y = -d / 2 + (i + 0.5) * d / 37
            s.box((side * (w / 2 + 0.032 + noise(i + side) * 0.006), y, 0.004), (0.064, 0.016, 0.006), 'PlasterCream', 0.0, spin('Z', (noise(i * 2 + side) - 0.5) * 16))
    s.done('Corpo', 42, None, False)


def tapete_redondo():
    s = Shape()
    rings = [0, 0.09, 0.2, 0.25, 0.4, 0.46, 0.62, 0.67, 0.78, 0.84]
    sides = 40
    top = 0.0125

    def tone(k, i):
        if k == 0: return 'PlasterCream'
        if k == 1: return deep if i % 5 < 3 else pale
        if k == 2: return 'PlasterCream'
        if k == 3: return main
        if k == 4: return 'BrassDark'
        if k == 5: return pale if i % 4 < 2 else main
        if k == 6: return 'PlasterCream'
        if k == 7: return deep if i % 2 else main
        return deep

    piece = bmesh.new()
    for k in range(len(rings) - 1):
        for i in range(sides):
            a, b = math.tau * i / sides, math.tau * (i + 1) / sides
            r0, r1 = rings[k], rings[k + 1]
            corners = [(math.cos(a) * r0, math.sin(a) * r0, top), (math.cos(a) * r1, math.sin(a) * r1, top), (math.cos(b) * r1, math.sin(b) * r1, top), (math.cos(b) * r0, math.sin(b) * r0, top)]
            if r0 == 0: corners = corners[:3]
            piece.faces.new([piece.verts.new(p) for p in corners]).material_index = s.slot(tone(k, i))
    s.take(piece, Matrix.Identity(4))
    s.lathe([(0.835, 0.0, deep), (0.848, 0.004, deep), (0.848, 0.009, deep), (0.842, 0.0126, deep), (0.8385, 0.0126, deep), (0.838, 0.008, deep), (0, 0.008, deep)], sides, None, (True, False))
    for i in range(sides):
        a = math.tau * (i + 0.5) / sides
        s.lathe([(0.03, 0.001, 'PlasterCream'), (0.03, 0.008, 'PlasterCream'), (0.02, 0.0105, 'PlasterCream'), (0, 0.011, 'PlasterCream')], 9, Matrix.Translation((math.cos(a) * 0.862, math.sin(a) * 0.862, 0)), (True, False))
    s.done('Corpo', 42, None, False)


def lampshade(lit, unlit, low, high, bottom, top, place, sides=24):
    middle = (low + high) / 2
    lit.lathe([(bottom, low, 'HotSpark'), (bottom + (top - bottom) * 0.3, low + (high - low) * 0.3, 'Flash'), (bottom + (top - bottom) * 0.7, low + (high - low) * 0.7, 'Flash'), (top, high, 'HotSpark'), (top - 0.004, high, 'HotSpark'), (bottom - 0.004, low, 'Flash'), (bottom, low, 'HotSpark')], sides, place, (False, False))
    unlit.lathe([(bottom, low, 'Canvas'), (top, high, 'Canvas'), (top - 0.004, high, 'PlasterCream'), (bottom - 0.004, low, 'PlasterCream'), (bottom, low, 'Canvas')], sides, place, (False, False))


def shade_trim(s, low, high, bottom, top, tone):
    for z, r in ((low, bottom), (high, top)): s.lathe([(r - 0.006, z - 0.008, tone), (r + 0.003, z - 0.008, tone), (r + 0.003, z + 0.008, tone), (r - 0.006, z + 0.008, tone), (r - 0.006, z - 0.008, tone)], 24, None, (False, False))


def abajur():
    s, g, d = Shape(), Shape(), Shape()
    s.lathe([(0.082, 0, 'BrassDark'), (0.088, 0.006, 'Brass'), (0.084, 0.018, 'Brass'), (0.05, 0.026, dark), (0.034, 0.04, wood), (0.052, 0.075, wood), (0.068, 0.115, wood), (0.064, 0.15, wood), (0.036, 0.185, wood), (0.024, 0.2, dark), (0.034, 0.21, 'Brass'), (0.034, 0.218, 'Brass'), (0.013, 0.226, 'Brass'), (0.012, 0.3, 'Brass'), (0.02, 0.304, 'BrassDark'), (0.02, 0.33, 'BrassDark')], 20)
    for a in range(3): s.tube([Vector((0, 0, 0.455)), spin('Z', a * 120) @ Vector((0.094, 0, 0.452))], 0.0025, 4, 'Brass')
    s.tube([(0, 0, 0.33), (0, 0, 0.47)], 0.004, 6, 'Brass')
    s.blob((0, 0, 0.478), (0.0105, 0.0105, 0.012), 'Brass', 1, 0.0, 2)
    s.tube(curve([(0.022, -0.004, 0.31), (0.04, -0.006, 0.28), (0.042, -0.006, 0.245)], 3), 0.0016, 4, 'BrassDark')
    s.blob((0.042, -0.006, 0.238), (0.006, 0.006, 0.009), 'Brass', 1, 0.0, 1)
    shade_trim(s, 0.262, 0.452, 0.156, 0.096, 'PlasterOchre')
    s.done('Corpo')
    lampshade(g, d, 0.262, 0.452, 0.156, 0.096, None)
    g.done('Vidro')
    d.done('Apagado')
    b = Shape()
    b.lathe([(0.012, 0.3315, 'Flash'), (0.027, 0.365, 'Flash'), (0.022, 0.39, 'Flash'), (0, 0.4, 'Flash')], 10, None, (True, False))
    b.done('Brilho')
    empty('Luz', (0, 0, 0.5))


def luminaria_pe():
    s, g, d = Shape(), Shape(), Shape()
    hub = Vector((0, 0, 1.12))
    for i in range(3):
        turn = spin('Z', 90 + i * 120)
        low, high = turn @ Vector((0.27, 0, 0.0)), turn @ Vector((0.028, 0, 1.16))
        s.beam(low, high, 0.03, 0.04, wood, 0.008, turn @ Vector((1, 0, 0)), (0.7, 0.7))
        s.beam(low + (high - low) * 0.0005, low + (high - low) * 0.06, 0.026, 0.034, 'Brass', 0.006, turn @ Vector((1, 0, 0)), (0.86, 0.86))
        s.rivet(low + (high - low) * 0.925 + turn @ Vector((0.022, 0, 0.004)), turn @ Vector((1, 0, 0.2)), 0.011, 'Brass')
    s.lathe([(0.03, 1.07, 'BrassDark'), (0.046, 1.08, 'Brass'), (0.05, 1.14, 'Brass'), (0.04, 1.165, 'Brass'), (0.014, 1.175, 'Brass'), (0.013, 1.26, 'Brass'), (0.022, 1.264, 'BrassDark'), (0.022, 1.295, 'BrassDark')], 16)
    s.ring((0, 0, 0.46), 0.176, 0.0065, 'Brass', 24, 6)
    for a in range(3): s.tube([Vector((0, 0, 1.475)), spin('Z', a * 120) @ Vector((0.176, 0, 1.47))], 0.003, 4, 'Brass')
    s.tube([(0, 0, 1.295), (0, 0, 1.49)], 0.0045, 6, 'Brass')
    s.blob((0, 0, 1.498), (0.013, 0.013, 0.015), 'Brass', 1, 0.0, 2)
    shade_trim(s, 1.2, 1.47, 0.225, 0.18, 'PlasterOchre')
    s.done('Corpo')
    lampshade(g, d, 1.2, 1.47, 0.225, 0.18, None)
    g.done('Vidro')
    d.done('Apagado')
    b = Shape()
    b.lathe([(0.014, 1.2965, 'Flash'), (0.034, 1.34, 'Flash'), (0.027, 1.375, 'Flash'), (0, 1.388, 'Flash')], 12, None, (True, False))
    b.done('Brilho')
    empty('Luz', (0, 0, 1.52))


def lustre():
    m = Shape()
    m.lathe([(0.03, -0.055, 'MetalDark'), (0.085, -0.03, 'MetalDark'), (0.1, -0.01, 'MetalPlateDark'), (0.1, 0.0, 'MetalPlateDark')], 16)
    m.ring((0, 0, -0.07), 0.02, 0.006, 'MetalLight', 12, 6, spin('X', 90))
    m.done('Corpo')
    s, g, d = Shape(), Shape(), Shape()
    hook = -0.09
    wheel = -0.68
    s.ring((0, 0, hook - 0.012), 0.02, 0.006, 'MetalLight', 12, 6, spin('Y', 90))
    s.lathe([(0.016, hook - 0.06, 'MetalDark'), (0.03, hook - 0.05, 'MetalDark'), (0.03, hook - 0.036, 'MetalDark'), (0.012, hook - 0.028, 'MetalDark')], 12)
    s.lathe([(0.0, wheel - 0.1, 'Brass'), (0.018, wheel - 0.088, 'Brass'), (0.012, wheel - 0.068, 'Brass'), (0.05, wheel - 0.045, dark), (0.062, wheel - 0.02, wood), (0.062, wheel + 0.02, wood), (0.04, wheel + 0.045, dark), (0.018, wheel + 0.06, 'Brass'), (0.012, hook - 0.05, 'MetalDark')], 14, None, (False, True))
    segments = 24
    for i in range(segments):
        a, b = math.tau * i / segments, math.tau * (i + 1) / segments
        middle = (a + b) / 2
        turn = spin('Z', math.degrees(middle) + 90)
        s.box((math.cos(middle) * 0.4, math.sin(middle) * 0.4, wheel), (0.108, 0.044, 0.066), (wood, 'LogLight', wood)[i // 4 % 3], 0.006, turn)
    for z in (-0.026, 0.026): s.ring((0, 0, wheel + z), 0.424, 0.007, 'MetalDark', 32, 4)
    s.lathe([(0.3775, wheel - 0.032, 'Black'), (0.3775, wheel + 0.032, 'Black'), (0.371, wheel + 0.036, 'Black'), (0.371, wheel - 0.036, 'Black'), (0.3775, wheel - 0.032, 'Black')], 24, None, (False, False))
    for i in range(3):
        turn = spin('Z', i * 60)
        s.box((0, 0, wheel), (0.78, 0.036, 0.034), dark, 0.006, turn)
    for i in range(6):
        a = math.tau * (i + 0.5) / 6
        out = Vector((math.cos(a), math.sin(a), 0))
        if i % 2 == 0:
            count = 9
            for k in range(count):
                p = (out * 0.4 + Vector((0, 0, wheel + 0.04))).lerp(Vector((0, 0, hook - 0.045)), (k + 0.5) / count)
                q = (out * 0.4 + Vector((0, 0, wheel + 0.04))).lerp(Vector((0, 0, hook - 0.045)), (k + 0.62) / count)
                axis = (q - p).normalized().to_track_quat('X', 'Z').to_matrix()
                points = []
                for j in range(10):
                    t = math.tau * j / 10
                    points.append(p + axis @ spin('X', 90 * (k % 2)) @ Vector((math.cos(t) * 0.036, math.sin(t) * 0.016, 0)))
                s.tube(points, 0.0048, 5, 'Black', True)
        c = out * 0.4
        s.lathe([(0.022, wheel + 0.032, 'BrassDark'), (0.026, wheel + 0.05, 'Brass'), (0.05, wheel + 0.062, 'Brass'), (0.052, wheel + 0.07, 'Brass'), (0.03, wheel + 0.068, 'Brass')], 14, Matrix.Translation((c.x, c.y, 0)))
        for wax, tone in ((g, 'Canvas'), (d, 'Paper')):
            wax.lathe([(0.024, wheel + 0.064, tone), (0.0235, wheel + 0.15, tone), (0.02, wheel + 0.156, tone), (0.008, wheel + 0.152, tone)], 12, Matrix.Translation((c.x, c.y, 0)))
            wax.tube([(c.x + 0.022, c.y, wheel + 0.15), (c.x + 0.025, c.y, wheel + 0.12)], [0.0055, 0.0068], 6, tone)
        g.lathe([(0.006, 0, 'Fire'), (0.0135, 0.014, 'HotSpark'), (0.0115, 0.03, 'Flash'), (0.004, 0.052, 'Flash'), (0, 0.062, 'Flash')], 9, Matrix.Translation((c.x, c.y, wheel + 0.162)), (True, False))
        d.tube([(c.x, c.y, wheel + 0.15), (c.x + 0.002, c.y, wheel + 0.172)], 0.0028, 5, 'Black')
    pivot = (0, 0, hook)
    for shape, name in ((s, 'Pendente'), (g, 'Brilho'), (d, 'Apagado')): shape.done(name, 42, pivot)
    empty('Luz', (0, 0, wheel + 0.16))


wall_models = (quadro_grande, quadro_pequeno, prateleira_parede, cortina, relogio_parede, trofeu_cervo, planta_vaso, vaso_flores, tapete_grande, tapete_redondo, abajur, luminaria_pe, lustre)
