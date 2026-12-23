def shell(s, width, depth, low, high, thick, color, middle=0.0, back=True, top=True, bottom=True, bevel=0.006):
    tall = high - low
    for side in (-1, 1): s.box((side * (width / 2 - thick / 2), middle, low + tall / 2), (thick, depth, tall), color, bevel)
    if back: s.box((0, middle + depth / 2 - 0.009, low + tall / 2), (width - thick * 2 + 0.004, 0.016, tall - 0.004), color, 0.0)
    if top: s.box((0, middle, high - thick / 2), (width - thick * 2 + 0.004, depth - 0.004, thick), color, bevel * 0.5)
    if bottom: s.box((0, middle, low + thick / 2), (width - thick * 2 + 0.004, depth - 0.004, thick), color, bevel * 0.5)


def jar(s, x, y, z, radius, height, body, lid, band=None):
    profile = [(radius * 0.86, 0, body), (radius, height * 0.08, body), (radius, height * 0.3, body)]
    if band: profile += [(radius * 1.02, height * 0.32, band), (radius * 1.02, height * 0.6, band), (radius, height * 0.62, body)]
    profile += [(radius, height * 0.72, body), (radius * 0.78, height * 0.82, body), (radius * 0.84, height * 0.83, lid), (radius * 0.84, height * 0.97, lid), (radius * 0.7, height, lid)]
    s.lathe(profile, 12, Matrix.Translation((x, y, z)))


def bottle(s, x, y, z, radius, height, glass, cap, label=None):
    profile = [(radius * 0.9, 0, glass), (radius, height * 0.04, glass), (radius, height * 0.18, glass)]
    if label: profile += [(radius * 1.03, height * 0.19, label), (radius * 1.03, height * 0.44, label), (radius, height * 0.45, glass)]
    profile += [(radius, height * 0.56, glass), (radius * 0.42, height * 0.76, glass), (radius * 0.36, height * 0.93, glass), (radius * 0.44, height * 0.935, cap), (radius * 0.42, height, cap)]
    s.lathe(profile, 11, Matrix.Translation((x, y, z)))


def kitchen_base(s, width=0.9, sink=False):
    s.box((0, 0.03, 0.05), (width - 0.05, 0.5, 0.1), bark, 0.004)
    shell(s, width, 0.56, 0.1, 0.862, 0.022, 'PlasterCream', 0.02, True, not sink, True, 0.004)
    s.box((0, -0.235, 0.115), (width - 0.042, 0.03, 0.028), 'PlasterCream', 0.003)
    s.box((0, -0.235, 0.848), (width - 0.042, 0.03, 0.026), 'PlasterCream', 0.003)
    s.box((0, -0.235, 0.672), (width - 0.042, 0.03, 0.026), 'PlasterCream', 0.003)
    s.box((0, 0.03, 0.672), (width - 0.046, 0.5, 0.012), 'PlasterCream', 0.0)


def kitchen_doors(width=0.9):
    half = width / 2 - 0.012
    for name, side in (('PortaE', 1), ('PortaD', -1)):
        s = Shape()
        framed(s, (side * half / 2, 0, 0), half - 0.008, 0.52, 0.026, main, deep, 0.055)
        pull(s, (side * (half - 0.05), -0.013, 0.15), 0.12, 'Brass', 'BrassDark', True)
        obj = s.done(name)
        obj.location = (-side * half, -0.266, 0.393)
    bpy.context.view_layer.update()


def balcao_cozinha():
    s = Shape()
    kitchen_base(s)
    s.box((0, -0.005, 0.884), (0.92, 0.64, 0.044), 'Marble', 0.012, None, None, 3)
    s.box((0, 0.297, 0.945), (0.92, 0.024, 0.08), 'Marble', 0.006)
    s.box((0.22, -0.03, 0.918), (0.34, 0.23, 0.024), light, 0.008, spin('Z', 8))
    s.box((0.36, -0.01, 0.918), (0.05, 0.1, 0.028), dark, 0.006, spin('Z', 8))
    loaf = spin('Z', 14)
    s.cushion((0.18, -0.03, 0.966), (0.2, 0.1, 0.085), 'PlasterOchre', 0.042, 0.004, loaf, 5)
    for i in range(3): s.box(Vector((0.18, -0.03, 1.008)) + loaf @ Vector((-0.05 + i * 0.05, 0, 0)), (0.008, 0.055, 0.008), 'PlasterCream', 0.003, loaf @ spin('Z', 25), None, 1)
    jar(s, -0.34, 0.18, 0.906, 0.052, 0.2, 'PlasterWhite', dark, 'LeafDark')
    jar(s, -0.22, 0.2, 0.906, 0.045, 0.165, 'PlasterWhite', dark, 'RoofTile')
    jar(s, -0.12, 0.205, 0.906, 0.038, 0.13, 'PlasterWhite', dark, 'PlasterOchre')
    s.lathe([(0.048, 0, 'Clay'), (0.056, 0.01, 'Clay'), (0.05, 0.13, 'RoofTile'), (0.056, 0.14, 'RoofTile'), (0.056, 0.15, 'RoofTile'), (0.045, 0.15, bark), (0.042, 0.02, bark), (0, 0.02, bark)], 14, Matrix.Translation((0.37, 0.2, 0.906)), (True, False))
    for i, (tone, tall) in enumerate(((light, 0.27), (wood, 0.25), ('MetalLight', 0.28))):
        lean = Vector((math.cos(i * 2.1), math.sin(i * 2.1), 0)) * 0.045
        top = Vector((0.37, 0.2, 0.906 + tall)) + lean
        s.tube([Vector((0.37, 0.2, 0.927)) - lean * 0.4, top], 0.0055, 6, tone)
        s.blob(top + Vector((0, 0, 0.022)), (0.022, 0.01, 0.034), tone, i, 0.0, 1, spin('Z', i * 60))
    s.done('Corpo')
    g = Shape()
    for side in (-1, 1):
        x = side * 0.217
        g.box((x, 0, 0), (0.414, 0.026, 0.148), main, 0.006)
        g.box((x, -0.012, 0), (0.33, 0.01, 0.075), deep, 0.004)
        pull(g, (x, -0.017, 0), 0.12)
    g.box((0, 0.243, -0.012), (0.8, 0.474, 0.012), light, 0.0)
    for side in (-1, 1): g.box((side * 0.4, 0.243, 0.0), (0.012, 0.474, 0.09), light, 0.0)
    g.box((0, 0.475, 0.0), (0.8, 0.012, 0.09), light, 0.0)
    g.done('Gaveta').location = (0, -0.266, 0.76)
    kitchen_doors()
    c = Shape()
    for i, (x, y, r, h, body, band) in enumerate(((-0.28, 0.02, 0.07, 0.17, 'MetalPlate', 'ClothRed'), (-0.12, 0.1, 0.055, 0.14, 'MetalPlate', 'LeafMid'), (0.05, 0.0, 0.06, 0.2, 'PlasterWhite', None))): jar(c, x, y, 0.122, r, h, body, dark, band)
    c.lathe([(0.1, 0, 'MetalDark'), (0.13, 0.02, 'MetalDark'), (0.135, 0.11, 'MetalDark'), (0.125, 0.11, 'Soot'), (0.12, 0.03, 'Soot'), (0, 0.025, 'Soot')], 14, Matrix.Translation((0.26, 0.05, 0.122)), (True, False))
    c.done('Conteudo')


def pia_cozinha():
    s = Shape()
    kitchen_base(s, 0.9, True)
    s.box((0, -0.26, 0.76), (0.84, 0.03, 0.166), main, 0.006)
    s.box((0, -0.274, 0.76), (0.74, 0.01, 0.075), deep, 0.004)
    basin_w, basin_d, cy = 0.5, 0.36, -0.03
    y0, y1 = -0.325, 0.315
    b0, b1 = cy - basin_d / 2, cy + basin_d / 2
    side = (0.92 - basin_w) / 2
    for x in (-1, 1): s.box((x * (basin_w / 2 + side / 2), (y0 + y1) / 2, 0.884), (side, y1 - y0, 0.044), 'Marble', 0.01)
    s.box((0, (y0 + b0) / 2, 0.884), (basin_w + 0.024, b0 - y0, 0.0438), 'Marble', 0.01)
    s.box((0, (b1 + y1) / 2, 0.884), (basin_w + 0.024, y1 - b1, 0.0438), 'Marble', 0.01)
    s.box((0, 0.297, 0.945), (0.92, 0.024, 0.08), 'Marble', 0.006)
    piece = bmesh.new()
    rings = []
    for w, d, r, z in ((basin_w + 0.05, basin_d + 0.05, 0.06, 0.9065), (basin_w + 0.045, basin_d + 0.045, 0.058, 0.913), (basin_w - 0.005, basin_d - 0.005, 0.05, 0.913), (basin_w - 0.02, basin_d - 0.02, 0.05, 0.9), (basin_w - 0.05, basin_d - 0.05, 0.05, 0.745), (basin_w - 0.11, basin_d - 0.11, 0.045, 0.725)):
        rings.append([piece.verts.new((x, y + cy, z)) for x, y in rounded(w, d, r, 4)])
    for a, b in zip(rings, rings[1:]):
        for k in range(len(a)): piece.faces.new((a[k], a[(k + 1) % len(a)], b[(k + 1) % len(a)], b[k]))
    piece.faces.new(rings[-1])
    for face in piece.faces: face.normal_update()
    s.take(piece, Matrix.Identity(4), 'MetalPlate')
    s.lathe([(0.03, 0, 'MetalLight'), (0.026, 0.004, 'MetalDark'), (0, 0.003, 'MetalDark')], 12, Matrix.Translation((0, cy, 0.7255)), (False, False))
    s.lathe([(0.034, 0, 'Brass'), (0.036, 0.012, 'Brass'), (0.022, 0.02, 'Brass'), (0.018, 0.05, 'Brass')], 14, Matrix.Translation((0, 0.225, 0.906)))
    s.tube(curve([(0, 0.225, 0.93), (0, 0.225, 1.08), (0, 0.19, 1.17), (0, 0.11, 1.185), (0, 0.05, 1.13), (0, 0.045, 1.08)], 5), 0.0135, 8, 'Brass')
    s.lathe([(0.016, 0, 'BrassDark'), (0.0165, 0.022, 'BrassDark')], 10, Matrix.Translation((0, 0.045, 1.062)))
    for x in (-1, 1):
        s.lathe([(0.022, 0, 'BrassDark'), (0.022, 0.01, 'Brass'), (0.014, 0.018, 'Brass'), (0.014, 0.05, 'Brass')], 10, Matrix.Translation((x * 0.095, 0.225, 0.906)))
        for a in (20, 110): s.box((x * 0.095, 0.225, 0.962), (0.062, 0.012, 0.012), 'PlasterWhite', 0.005, spin('Z', a * x))
    bottle(s, 0.36, 0.2, 0.906, 0.032, 0.17, 'LeafLight', 'White', 'PlasterCream')
    s.box((0.36, 0.08, 0.92), (0.1, 0.065, 0.026), 'PlasterOchre', 0.009, spin('Z', 12))
    for i in range(3): plate(s, -0.355, 0.02, 0.9063 + i * 0.0082, 0.082 - i * 0.003, 'PlasterWhite', ('ClothNavy', 'PlasterWhite', 'ClothNavy')[i])
    cup(s, -0.355, 0.19, 0.906, 0.036, 0.075, 'ClothRed', 'PlasterWhite', -1)
    s.done('Corpo')
    kitchen_doors()
    c = Shape()
    jar(c, -0.27, 0.05, 0.122, 0.06, 0.2, 'MetalPlate', dark, 'ClothNavy')
    bottle(c, -0.1, 0.02, 0.122, 0.04, 0.25, 'LeafMid', 'White', 'PlasterCream')
    c.lathe([(0.11, 0, 'HullRed'), (0.13, 0.2, 'HullRed'), (0.136, 0.205, 'HullRed'), (0.12, 0.205, 'TimberRedDark'), (0.1, 0.02, 'TimberRedDark'), (0, 0.015, 'TimberRedDark')], 14, Matrix.Translation((0.2, 0.05, 0.122)), (True, False))
    c.done('Conteudo')


def fogao():
    s = Shape()
    w, d = 0.7, 0.6
    s.box((0, 0.03, 0.045), (w - 0.08, d - 0.12, 0.09), 'Black', 0.004)
    s.box((0, 0.02, 0.48), (w, d - 0.06, 0.8), main, 0.018, None, None, 3)
    s.box((0, 0.0, 0.892), (w + 0.012, d + 0.01, 0.036), 'MetalPlate', 0.01)
    s.box((0, -0.01, 0.9135), (w - 0.07, d - 0.1, 0.01), 'ClothBlack', 0.004)
    s.box((0, 0.28, 1.0), (w + 0.004, 0.032, 0.2), main, 0.014, None, None, 3)
    s.box((0, 0.262, 1.02), (w - 0.09, 0.006, 0.1), 'PlasterWhite', 0.003)
    s.lathe([(0.04, 0, 'BrassDark'), (0.042, 0.008, 'Brass'), (0.034, 0.01, 'PlasterCream'), (0, 0.01, 'PlasterCream')], 16, facing((0, 0.258, 1.02), (0, -1, 0)), (False, False))
    s.beam((0, 0.2465, 1.02), (0, 0.2465, 1.045), 0.004, 0.002, 'Black', 0.0)
    s.beam((0, 0.2465, 1.02), (0.017, 0.2465, 1.012), 0.004, 0.002, 'Black', 0.0)
    for x in (-1, 1):
        for y, r in ((-0.13, 0.062), (0.11, 0.052)):
            px = x * 0.165
            s.lathe([(r, 0, 'MetalDark'), (r * 1.02, 0.007, 'MetalDark'), (r * 0.62, 0.011, 'MetalLight'), (r * 0.62, 0.019, 'MetalDark'), (0, 0.021, 'MetalDark')], 14, Matrix.Translation((px, y - 0.01, 0.918)), (False, False))
            for a in range(4):
                turn = spin('Z', 45 + a * 90)
                s.box(Vector((px, y - 0.01, 0.938)) + turn @ Vector((r * 0.95, 0, 0)), (r * 1.0, 0.0095, 0.011), 'Black', 0.003, turn, None, 1)
                s.box(Vector((px, y - 0.01, 0.93)) + turn @ Vector((r * 1.4, 0, 0)), (0.0095, 0.0095, 0.026), 'Black', 0.002, turn, None, 1)
    for i in range(5):
        x = -0.24 + i * 0.12
        s.lathe([(0.026, 0, 'BrassDark'), (0.026, 0.006, 'BrassDark'), (0.02, 0.008, 'PlasterWhite'), (0.018, 0.026, 'PlasterWhite'), (0, 0.028, 'PlasterWhite')], 12, facing((x, -0.25, 0.815), (0, -1, 0)), (False, False))
        s.box((x, -0.2775, 0.815), (0.0055, 0.006, 0.03), 'Black', 0.002, spin('Y', (0, 35, 0, -20, 0)[i]), None, 1)
    s.box((0, -0.268, 0.5), (w - 0.06, 0.04, 0.44), main, 0.014, None, None, 3)
    s.box((0, -0.286, 0.49), (0.44, 0.01, 0.24), 'MetalPlate', 0.004)
    s.box((0, -0.2895, 0.49), (0.4, 0.008, 0.2), 'Black', 0.003)
    s.panel([(-0.13, -0.08), (-0.05, -0.08), (0.05, 0.08), (-0.03, 0.08)], 0.001, facing((-0.05, -0.2938, 0.49), (0, -1, 0)), 'MetalDark', 0.0)
    pull(s, (0, -0.288, 0.665), 0.5, 'MetalPlate', 'MetalLight', False, 0.04, 0.0105)
    s.box((0, -0.262, 0.18), (w - 0.06, 0.03, 0.15), main, 0.012, None, None, 3)
    pull(s, (0, -0.277, 0.2), 0.2, 'MetalPlate', 'MetalLight', False, 0.03, 0.0085)
    pan = Matrix.Translation((-0.165, -0.14, 0.944))
    s.lathe([(0.068, 0, 'MetalDark'), (0.092, 0.03, 'MetalDark'), (0.094, 0.032, 'MetalDark'), (0.084, 0.031, 'Soot'), (0.064, 0.006, 'Soot'), (0, 0.006, 'Soot')], 16, pan, (True, False))
    s.beam((-0.225, -0.19, 0.968), (-0.345, -0.295, 0.985), 0.018, 0.01, dark, 0.004)
    s.lathe([(0.062, 0, 'HullRed'), (0.08, 0.012, 'HullRed'), (0.084, 0.05, 'HullRed'), (0.066, 0.1, 'HullRed'), (0.036, 0.122, 'HullRed'), (0.036, 0.128, 'TimberRedDark'), (0.012, 0.136, 'HullRed'), (0.013, 0.146, 'Black'), (0.008, 0.158, 'Black')], 16, Matrix.Translation((0.165, 0.1, 0.944)))
    s.tube(curve([(0.235, 0.1, 0.985), (0.275, 0.1, 1.01), (0.292, 0.1, 1.06)], 4), [0.017, 0.016, 0.0145, 0.013, 0.012, 0.011, 0.0105, 0.01, 0.0095], 8, 'HullRed')
    s.tube(curve([(0.1, 0.1, 1.045), (0.108, 0.1, 1.12), (0.165, 0.1, 1.155), (0.222, 0.1, 1.12), (0.23, 0.1, 1.045)], 4), 0.0068, 6, 'Black')
    s.done('Corpo')


def geladeira():
    s = Shape()
    w, d, low, high, t = 0.74, 0.58, 0.08, 1.72, 0.05
    middle = 0.045
    for x in (-1, 1):
        for y in (-0.18, 0.27): s.lathe([(0.026, 0, 'Black'), (0.026, 0.03, 'Black'), (0.018, 0.034, 'MetalLight'), (0.018, 0.09, 'MetalLight')], 10, Matrix.Translation((x * 0.29, y, 0)))
    for x in (-1, 1): s.box((x * (w / 2 - t / 2), middle, (low + high) / 2 - 0.01), (t, d, high - low - 0.04), main, 0.016, None, None, 3)
    s.box((0, middle + d / 2 - 0.02, (low + high) / 2 - 0.01), (w - 0.05, 0.04, high - low - 0.05), main, 0.008)
    s.box((0, middle, low + 0.03), (w - 0.004, d, 0.06), main, 0.016, None, None, 3)
    s.box((0, middle, high - 0.03), (w + 0.004, d + 0.004, 0.09), main, 0.034, None, None, 4)
    inner = 'Airliner'
    x0 = w / 2 - t
    y_front, y_back = middle - d / 2 + 0.012, middle + d / 2 - 0.045
    for a, b in ((low + 0.06, 1.2), (1.255, high - 0.07)):
        mid, tall = (a + b) / 2, b - a
        for x in (-1, 1): s.box((x * (x0 - 0.006), (y_front + y_back) / 2, mid), (0.014, y_back - y_front, tall), inner, 0.0)
        s.box((0, y_back - 0.006, mid), (x0 * 2, 0.014, tall), inner, 0.0)
        for z in (a + 0.006, b - 0.006): s.box((0, (y_front + y_back) / 2, z), (x0 * 2, y_back - y_front, 0.014), inner, 0.0)
    s.box((0, middle - 0.002, 1.2275), (w - 0.09, d - 0.03, 0.056), inner, 0.004)
    for z in (0.46, 0.72, 0.96):
        s.box((0, 0.06, z), (x0 * 2 - 0.012, 0.44, 0.01), 'Glass', 0.0)
        s.box((0, -0.165, z), (x0 * 2 - 0.012, 0.016, 0.018), 'MetalPlate', 0.004, None, None, 1)
    s.box((0, -0.03, 0.235), (x0 * 2 - 0.03, 0.02, 0.17), 'PlasterSky', 0.008)
    s.done('Corpo')

    def door(name, a, b, grip):
        g = Shape()
        z = (b - a) / 2
        g.box((w / 2, -0.034, 0), (w - 0.004, 0.066, b - a), main, 0.032, None, None, 4)
        g.box((w / 2, 0.004, 0), (w - 0.09, 0.016, b - a - 0.09), inner, 0.006)
        g.box((w / 2, 0.0, 0), (w - 0.05, 0.012, b - a - 0.05), 'MetalLight', 0.0)
        for k in range(2 if b - a > 0.7 else 1):
            h = -z + 0.16 + k * 0.42 if b - a > 0.7 else -0.07
            g.box((w / 2, 0.052, h), (w - 0.14, 0.085, 0.014), inner, 0.004)
            g.box((w / 2, 0.092, h + 0.035), (w - 0.14, 0.01, 0.07), 'Glass', 0.003)
            for side in (-1, 1): g.box((w / 2 + side * (w / 2 - 0.075), 0.052, h + 0.03), (0.012, 0.085, 0.075), inner, 0.003)
        x = w - 0.09
        g.tube(curve([(x, -0.06, grip - 0.13), (x, -0.105, grip - 0.11), (x, -0.112, grip), (x, -0.105, grip + 0.11), (x, -0.06, grip + 0.13)], 4), 0.0135, 8, 'MetalPlate')
        for end in (-0.13, 0.13): g.rivet((x, -0.0665, grip + end), (0, -1, 0), 0.023, 'MetalLight')
        if b - a < 0.7:
            g.box((0.17, -0.0685, 0.1), (0.15, 0.006, 0.034), 'MetalPlate', 0.003, None, None, 1)
            g.box((0.17, -0.0715, 0.1), (0.125, 0.004, 0.012), 'BrassDark', 0.0)
        else:
            g.box((0.2, -0.0685, 0.24), (0.1, 0.003, 0.13), 'Paper', 0.0, spin('Y', 5))
            g.lathe([(0.012, 0, 'HullRed'), (0.012, 0.008, 'HullRed'), (0, 0.01, 'HullRed')], 10, facing((0.2, -0.069, 0.29), (0, -1, 0)), (False, False))
            g.box((0.33, -0.0685, 0.33), (0.075, 0.003, 0.075), 'PlasterOchre', 0.0, spin('Y', -7))
            g.lathe([(0.011, 0, 'ClothNavy'), (0.011, 0.008, 'ClothNavy'), (0, 0.01, 'ClothNavy')], 10, facing((0.33, -0.069, 0.355), (0, -1, 0)), (False, False))
        g.done(name).location = (-w / 2, middle - d / 2 - 0.002, (a + b) / 2)

    door('PortaE', 0.115, 1.215, 0.36)
    door('PortaE2', 1.232, 1.7, -0.06)
    bpy.context.view_layer.update()
    c = Shape()
    bottle(c, -0.22, 0.02, 0.465, 0.042, 0.23, 'White', 'ClothBlue', 'PlasterSky')
    bottle(c, -0.1, 0.06, 0.465, 0.038, 0.24, 'LeafDark', 'Brass', 'PlasterCream')
    c.box((0.15, 0.03, 0.505), (0.2, 0.16, 0.08), 'PlasterOchre', 0.008, spin('Z', 6))
    jar(c, -0.2, 0.04, 0.725, 0.05, 0.14, 'HullRed', 'White')
    jar(c, -0.06, 0.08, 0.725, 0.045, 0.12, 'PlasterOchre', 'White')
    c.lathe([(0.075, 0, 'PlasterWhite'), (0.11, 0.055, 'ClothNavy'), (0.1, 0.055, 'PlasterWhite'), (0, 0.02, 'PlasterWhite')], 14, Matrix.Translation((0.16, 0.03, 0.725)), (True, False))
    for i, (x, y, tone) in enumerate(((0.12, 0.02, 'HullRed'), (0.19, 0.0, 'LeafMid'), (0.17, 0.07, 'PlasterOchre'))): c.blob((x, y, 0.785), (0.036, 0.036, 0.034), tone, i, 0.02, 2)
    c.box((0.0, 0.03, 1.02), (0.34, 0.2, 0.09), 'PlasterWhite', 0.01, spin('Z', -4))
    c.box((-0.12, 0.05, 1.33), (0.2, 0.22, 0.11), 'PlasterSky', 0.01, spin('Z', 5))
    c.box((0.14, 0.05, 1.31), (0.18, 0.2, 0.08), 'RoofTile', 0.01, spin('Z', -8))
    c.done('Conteudo')


def guarda_louca():
    s = Shape()
    w = 1.08
    for x in (-1, 1):
        for y in (-0.16, 0.17): s.lathe([(0.02, 0, 'BrassDark'), (0.026, 0.02, 'Brass'), (0.03, 0.024, dark), (0.042, 0.1, dark)], 12, Matrix.Translation((x * 0.46, y, 0)))
    shell(s, w, 0.44, 0.1, 0.86, 0.028, wood, 0.0, True, True, True)
    s.box((0, 0.0, 0.112), (w + 0.02, 0.46, 0.03), dark, 0.008)
    s.box((0, 0.0, 0.875), (w + 0.05, 0.475, 0.036), dark, 0.01, None, None, 3)
    s.box((0, 0.02, 0.5), (w - 0.06, 0.38, 0.016), light, 0.0)
    shell(s, w - 0.06, 0.3, 0.893, 1.86, 0.026, wood, 0.07, False, True, False)
    s.box((0, 0.212, 1.37), (w - 0.1, 0.014, 0.95), main, 0.0)
    for i in range(1, 6): s.box((-0.485 + i * 0.1617, 0.2035, 1.37), (0.006, 0.004, 0.94), deep, 0.0)
    for z in (1.2, 1.5):
        s.box((0, 0.07, z), (w - 0.11, 0.27, 0.022), wood, 0.004)
        s.box((0, -0.062, z + 0.022), (w - 0.115, 0.01, 0.012), 'Brass', 0.003, None, None, 1)
    for x in (-1, 1): s.box((x * (w / 2 - 0.05), -0.088, 1.375), (0.05, 0.02, 0.95), dark, 0.005)
    s.panel([(-0.47, 0.0), (-0.47, -0.05), (-0.36, -0.075), (-0.2, -0.055), (0, -0.04), (0.2, -0.055), (0.36, -0.075), (0.47, -0.05), (0.47, 0.0)], 0.02, facing((0, -0.078, 1.845), (0, -1, 0)), dark, 0.004)
    s.box((0, 0.055, 1.875), (w + 0.0, 0.36, 0.034), dark, 0.01)
    s.box((0, 0.055, 1.907), (w + 0.05, 0.405, 0.034), wood, 0.012, None, None, 3)
    for i, x in enumerate((-0.33, -0.11, 0.11, 0.33)): standing_plate(s, x, 0.165, 1.5085, 0.096, 'PlasterWhite', ('ClothNavy', 'RoofTile', 'ClothNavy', 'RoofTile')[i])
    for i, x in enumerate((-0.38, -0.26, -0.14)): cup(s, x, 0.05, 1.211, 0.036, 0.07, ('ClothNavy', 'PlasterOchre', 'ClothNavy')[i], 'PlasterWhite', 1)
    s.lathe([(0.05, 0, 'PlasterWhite'), (0.082, 0.03, 'PlasterWhite'), (0.088, 0.075, 'ClothNavy'), (0.086, 0.09, 'PlasterWhite'), (0.05, 0.128, 'PlasterWhite'), (0.052, 0.132, 'ClothNavy'), (0.02, 0.146, 'PlasterWhite'), (0.014, 0.152, 'Brass'), (0.012, 0.166, 'Brass')], 16, Matrix.Translation((0.08, 0.06, 1.211)))
    s.tube(curve([(0.155, 0.06, 1.25), (0.2, 0.06, 1.275), (0.215, 0.06, 1.32)], 4), [0.016, 0.0155, 0.014, 0.013, 0.012, 0.011, 0.01, 0.0095, 0.009], 8, 'PlasterWhite')
    s.tube(curve([(0.0, 0.06, 1.31), (-0.045, 0.06, 1.3), (-0.045, 0.06, 1.25), (0.0, 0.06, 1.24)], 4), 0.007, 6, 'PlasterWhite')
    jar(s, 0.34, 0.07, 1.211, 0.052, 0.17, 'Glass', dark, 'PlasterOchre')
    for i in range(4): plate(s, -0.28, 0.02, 0.8932 + i * 0.0098, 0.115 - i * 0.004, 'PlasterWhite', ('ClothNavy', 'PlasterWhite')[i % 2])
    s.lathe([(0.055, 0, 'Clay'), (0.1, 0.05, 'RoofTile'), (0.106, 0.09, 'RoofTile'), (0.108, 0.096, 'PlasterCream'), (0.094, 0.096, 'PlasterCream'), (0.05, 0.03, 'Clay'), (0, 0.028, 'Clay')], 16, Matrix.Translation((0.27, 0.0, 0.894)), (True, False))
    for i, (x, y) in enumerate(((0.24, 0.02), (0.31, 0.015), (0.275, -0.04))): s.blob((x, y, 0.985), (0.038, 0.038, 0.036), ('PlasterOchre', 'HullRed', 'LeafMid')[i], i, 0.02, 2)
    s.done('Corpo')
    half = w / 2 - 0.028
    for name, side in (('PortaE', 1), ('PortaD', -1)):
        g = Shape()
        framed(g, (side * half / 2, 0, 0), half - 0.007, 0.69, 0.026, wood, light, 0.06)
        g.box((side * half / 2, -0.012, 0), (half - 0.22, 0.012, 0.48), main, 0.006)
        knob(g, (side * (half - 0.035), -0.013, 0.05), (0, -1, 0), 0.017)
        g.done(name).location = (-side * half, -0.208, 0.488)
    bpy.context.view_layer.update()
    c = Shape()
    c.box((-0.28, 0.02, 0.2), (0.3, 0.24, 0.14), 'PlasterCream', 0.01, spin('Z', 4))
    jar(c, 0.1, 0.03, 0.13, 0.07, 0.24, 'MetalPlate', dark, 'LeafMid')
    jar(c, 0.32, 0.03, 0.13, 0.06, 0.2, 'MetalPlate', dark, 'ClothRed')
    c.lathe([(0.12, 0, 'MetalDark'), (0.15, 0.03, 'MetalDark'), (0.155, 0.13, 'MetalDark'), (0.142, 0.13, 'Soot'), (0, 0.03, 'Soot')], 14, Matrix.Translation((-0.2, 0.02, 0.51)), (True, False))
    for i in range(4): c.box((0.24, 0.02, 0.525 + i * 0.034), (0.32 - i * 0.012, 0.24, 0.032), ('ClothRed', 'PlasterCream', 'ClothNavy', 'PlasterOchre')[i], 0.012, spin('Z', i * 2 - 3))
    c.done('Conteudo')


def estante_livros():
    s = Shape()
    w, d, h = 1.04, 0.32, 1.96
    s.box((0, 0, 0.05), (w - 0.02, d - 0.03, 0.1), dark, 0.008)
    shell(s, w, d, 0.09, h - 0.05, 0.034, wood, 0.0, True, True, True)
    s.box((0, 0.0, h - 0.035), (w + 0.05, d + 0.035, 0.034), dark, 0.01, None, None, 3)
    s.box((0, -0.012, h - 0.068), (w + 0.02, d + 0.012, 0.036), wood, 0.008)
    s.box((0, 0.139, 1.0), (w - 0.07, 0.008, 1.76), dark, 0.0)
    levels = [0.124, 0.49, 0.85, 1.2, 1.54]
    for z in levels[1:]: s.box((0, 0.0, z - 0.012), (w - 0.066, d - 0.03, 0.026), wood, 0.005)
    inner = w / 2 - 0.045
    shelf_books(s, -inner, 0.1, 0.01, 0.124, 0.33, 3, 0.2)
    for i, (hh, c) in enumerate(((0.05, 'Leather'), (0.045, 'ClothNavy'), (0.038, 'Velvet'))):
        z = 0.124 + (0, 0.0497, 0.0945)[i]
        turn = spin('Z', (4, -7, 10)[i])
        s.box((0.3, 0.0, z + hh / 2), (0.26 - i * 0.015, 0.19, hh), c, 0.004, turn, None, 1)
        s.box(Vector((0.3, 0.0, z + hh / 2)) + turn @ Vector((0.004, 0, 0)), (0.257 - i * 0.015, 0.192, hh * 0.72), 'Paper', 0.0, turn)
    end = shelf_books(s, -inner, 0.31, 0.01, 0.492, 0.32, 21)
    book(s, end + 0.04, 0.012, 0.492, 0.034, 0.255, 0.17, 'RoofTile', 'Brass', 12)
    shelf_books(s, -0.12, inner, 0.01, 0.852, 0.31, 40)
    s.lathe([(0.055, 0, dark), (0.055, 0.016, dark), (0.012, 0.024, 'Brass'), (0.01, 0.045, 'Brass')], 14, Matrix.Translation((-0.32, 0.0, 0.852)))
    globe = Vector((-0.32, 0, 0.852 + 0.145))
    s.lathe([(0, -0.085, 'ClothBlue'), (0.05, -0.07, 'ClothBlue'), (0.08, -0.03, 'ClothBlue'), (0.085, 0.0, 'ClothBlue'), (0.08, 0.03, 'ClothBlue'), (0.05, 0.07, 'ClothBlue'), (0, 0.085, 'ClothBlue')], 16, Matrix.Translation(globe) @ spin('Y', 23).to_4x4(), (False, False))
    for i, (a, b, r) in enumerate(((-100, 20, 0.036), (-60, -15, 0.03), (-140, -5, 0.028), (30, 10, 0.04), (120, -20, 0.034))):
        direction = Vector((math.cos(math.radians(a)) * math.cos(math.radians(b)), math.sin(math.radians(a)) * math.cos(math.radians(b)), math.sin(math.radians(b))))
        s.lathe([(r, -0.006, 'LeafMid'), (r * 0.9, 0.003, 'LeafMid'), (0, 0.005, 'LeafMid')], 7, facing(globe + direction * 0.083, direction), (False, False))
    s.ring(globe, 0.095, 0.005, 'Brass', 24, 6, spin('Y', 23) @ spin('X', 90))
    end = shelf_books(s, -inner, 0.0, 0.01, 1.202, 0.3, 66)
    s.lathe([(0.04, 0, 'Clay'), (0.062, 0.05, 'RoofTile'), (0.066, 0.09, 'RoofTile'), (0.07, 0.095, 'RoofTile'), (0.07, 0.108, 'RoofTile'), (0.058, 0.108, 'Soil'), (0, 0.1, 'Soil')], 14, Matrix.Translation((0.27, -0.01, 1.202)), (True, False))
    for i in range(9):
        a = i * 2.399
        lean = 0.35 + 0.08 * i
        tip = Vector((math.cos(a) * 0.1 * lean * 1.5, math.sin(a) * 0.075 * lean * 1.5, 0.2 - i * 0.012))
        s.leaf((0.27 + math.cos(a) * 0.012, -0.01 + math.sin(a) * 0.012, 1.3), Vector((0.27, -0.01, 1.3)) + tip * 0.9, 0.05, 'LeafMid' if i % 2 else 'LeafLight', 'LeafDark', 0.03)
    shelf_books(s, 0.02, inner, 0.01, 1.542, 0.29, 91)
    s.box((-0.27, 0.035, 1.64), (0.24, 0.02, 0.2), 'Brass', 0.006, spin('X', -9))
    s.box((-0.27, 0.0235, 1.639), (0.2, 0.004, 0.16), 'PlasterSky', 0.0, spin('X', -9))
    s.panel([(-0.1, -0.08), (0.1, -0.08), (0.1, -0.03), (0.04, 0.0), (-0.02, -0.035), (-0.06, -0.01), (-0.1, -0.03)], 0.001, Matrix.Translation((-0.27, 0.0205, 1.639)) @ (spin('X', -9) @ spin('X', 90)).to_4x4(), 'LeafDark', 0.0)
    s.done('Corpo')


def criado_mudo():
    s = Shape()
    for x in (-1, 1):
        for y in (-1, 1): s.beam((x * 0.215, y * 0.175, 0.0), (x * 0.195, y * 0.155, 0.17), 0.042, 0.042, dark, 0.008, (0, 1, 0), (0.6, 0.6))
    shell(s, 0.46, 0.38, 0.165, 0.54, 0.022, wood, 0.0, True, True, True)
    s.box((0, 0.0, 0.552), (0.5, 0.415, 0.03), dark, 0.009, None, None, 3)
    s.box((0, 0.0, 0.352), (0.42, 0.36, 0.016), light, 0.0)
    s.box((0.02, 0.02, 0.5705), (0.24, 0.17, 0.008), main, 0.003, spin('Z', -10), None, 1)
    s.box((0.02, 0.02, 0.584), (0.17, 0.125, 0.022), 'Velvet', 0.004, spin('Z', 16), None, 1)
    s.box(Vector((0.02, 0.02, 0.584)) + spin('Z', 16) @ Vector((0.004, 0, 0)), (0.168, 0.127, 0.015), 'Paper', 0.0, spin('Z', 16))
    book(s, -0.12, 0.02, 0.186, 0.034, 0.145, 0.19, 'ClothNavy', 'Brass')
    book(s, -0.085, 0.02, 0.186, 0.028, 0.13, 0.18, 'RoofTile', None)
    book(s, -0.052, 0.02, 0.186, 0.032, 0.14, 0.18, 'ClothGreen', 'Brass')
    s.done('Corpo')
    g = Shape()
    g.box((0, 0, 0), (0.408, 0.024, 0.155), light, 0.007)
    g.box((0, -0.011, 0), (0.33, 0.01, 0.085), wood, 0.004)
    knob(g, (0, -0.0155, 0), (0, -1, 0), 0.0165)
    g.box((0, 0.17, -0.06), (0.38, 0.32, 0.01), light, 0.0)
    for side in (-1, 1): g.box((side * 0.187, 0.17, -0.015), (0.01, 0.32, 0.1), light, 0.0)
    g.box((0, 0.326, -0.015), (0.38, 0.01, 0.1), light, 0.0)
    g.done('Gaveta').location = (0, -0.18, 0.446)
    bpy.context.view_layer.update()


storage_models = (balcao_cozinha, pia_cozinha, fogao, geladeira, guarda_louca, estante_livros, criado_mudo)
