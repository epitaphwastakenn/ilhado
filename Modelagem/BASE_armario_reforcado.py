import sys
from ITENS_kit import *

skin, skinDark, plate, plateDark = 'SlateDark', 'BasaltDark', 'MetalPlate', 'MetalPlateDark'
stud, brass = 'BrassDark', 'Brass'
wide, tall, deep = 1.5, 2.12, 0.82


def armario():
    s = Lean()
    back, front = 0.36, -0.29
    s.box((0, 0.02, 0.05), (1.44, 0.74, 0.1), skinDark, 0.024)
    for side in (-1, 1): s.box((side * 0.685, 0.035, 1.09), (0.11, 0.65, 2.0), skin, 0.02)
    for z, h in ((0.138, 0.086), (2.043, 0.105)): s.box((0, 0.035, z), (1.3, 0.64, h), skin, 0.016)
    s.box((0, 0.335, 1.09), (1.3, 0.05, 1.9), skin, 0.006)
    s.box((0, 0.306, 1.09), (1.26, 0.008, 1.82), skinDark, 0.0)
    for side in (-1, 1): s.box((side * 0.6265, 0.022, 1.09), (0.007, 0.572, 1.79), skinDark, 0.0)
    s.box((0, 0.024, 0.183), (1.244, 0.566, 0.009), 'WolfDark', 0.0)
    s.box((0, 0.024, 1.986), (1.244, 0.566, 0.009), skinDark, 0.0)
    for x in (-1, 1):
        for y in (front + 0.015, back - 0.005):
            for z in (0.17, 2.03):
                s.box((x * 0.69, y, z), (0.15, 0.13, 0.17), plate, 0.03)
                s.rivet((x * 0.765, y, z), (x, 0, 0), 0.02, stud, 8)
            s.rivet((x * 0.69, y, 2.115), (0, 0, 1), 0.02, stud, 8)
        for z in (0.62, 1.09, 1.56): s.box((x * 0.742, 0.035, z), (0.018, 0.5, 0.1), plateDark, 0.007)
        for y in (-0.15, 0.22):
            for z in (0.62, 1.09, 1.56): s.rivet((x * 0.751, y, z), (x, 0, 0), 0.013, plate, 6)
        s.box((x * 0.6875, front - 0.004, 1.09), (0.105, 0.03, 1.66), plateDark, 0.008)
        for i in range(7): s.rivet((x * 0.71, front - 0.0185, 0.42 + i * 0.223), (0, -1, 0), 0.0135, plate, 6)
        for z in (0.5, 1.09, 1.68):
            s.lathe([(0.026, 0.0, plate), (0.034, 0.006, plate), (0.034, 0.15, plate), (0.026, 0.156, plate)], 10, at(x * 0.632, -0.355, z - 0.078))
            s.box((x * 0.655, -0.328, z), (0.05, 0.05, 0.11), plateDark, 0.006)
    s.box((0, front - 0.004, 2.035), (1.23, 0.03, 0.09), plateDark, 0.008)
    s.box((0, front - 0.004, 0.142), (1.23, 0.03, 0.074), 'Black', 0.004)
    hazard(s, (-0.6, front - 0.02, 0.142), (0.6, front - 0.02, 0.142), 0.058, 24, (0, -1, 0), lift=0.004)
    s.box((0, -0.27, 1.968), (1.24, 0.016, 0.06), skinDark, 0.0)
    s.box((0, -0.27, 0.2), (1.232, 0.016, 0.03), skinDark, 0.0)
    for side in (-1, 1): s.box((side * 0.613, -0.2715, 1.08), (0.034, 0.016, 1.83), skinDark, 0.0)
    for x in (-0.36, 0.36): s.box((x, 0.364, 1.09), (0.12, 0.016, 1.62), plateDark, 0.006)
    for z in (0.4, 1.78): s.box((0, 0.3645, z), (1.16, 0.022, 0.12), plate, 0.008)
    for x in (-0.36, 0.36):
        for z in (0.4, 1.78): s.rivet((x, 0.3755, z), (0, 1, 0), 0.018, stud, 8)
    s.box((0, 0.035, 2.105), (0.9, 0.42, 0.02), plateDark, 0.006)
    for x in (-0.3, 0, 0.3): s.box((x, 0.035, 2.118), (0.06, 0.4, 0.014), skin, 0.005)
    s.box((0.02, 0.02, 1.09), (0.022, 0.56, 1.8), plateDark, 0.004)
    for z in (0.62, 1.03, 1.44): s.box((0.33, 0.03, z), (0.594, 0.54, 0.026), plate, 0.005)
    s.box((-0.3, 0.03, 1.62), (0.61, 0.54, 0.026), plate, 0.005)
    for i in range(6): s.box((-0.54 + i * 0.1, 0.277, 1.02), (0.036, 0.04, 0.05), 'Rubber', 0.006)
    s.box((-0.3, 0.29, 1.02), (0.6, 0.02, 0.07), plateDark, 0.004)
    s.box((-0.3, 0.05, 0.215), (0.58, 0.44, 0.05), 'Rubber', 0.008)
    s.done('Corpo')

    g = Lean()
    for x in (-0.3, 0.33): g.box((x, front + 0.075, 1.972), (0.5, 0.04, 0.02), 'Flash', 0.004)
    g.done('Brilho')

    c = Lean()

    def rifle(x, long, wood, scope=False):
        lean = 0.215
        c.beam((x, lean - 0.055, 0.245), (x, lean + 0.0, 0.56), 0.042, 0.1, wood, 0.012, (0, 1, 0))
        c.beam((x, lean, 0.54), (x, lean + 0.018, 0.82), 0.046, 0.075, iron, 0.01, (0, 1, 0))
        c.beam((x, lean + 0.02, 0.8), (x, lean + 0.034, 1.08), 0.044, 0.055, wood, 0.01, (0, 1, 0))
        c.tube([(x, lean + 0.028, 1.05), (x, lean + 0.06, long)], 0.011, 8, steelDark)
        c.box((x, lean - 0.055, 0.7), (0.026, 0.07, 0.13), 'Black', 0.006, spin('X', 12))
        c.beam((x, lean - 0.04, 0.6), (x, lean - 0.095, 0.57), 0.03, 0.04, iron, 0.006, (1, 0, 0))
        c.box((x, lean + 0.045, long - 0.03), (0.016, 0.03, 0.04), iron, 0.004)
        if scope: c.lathe([(0.026, 0, 'Black'), (0.026, 0.03, 'Black'), (0.017, 0.045, 'Black'), (0.017, 0.15, 'Black'), (0.024, 0.165, 'Black'), (0.024, 0.2, 'Black')], 12, at(x, lean + 0.075, 0.66))

    rifle(-0.51, 1.42, 'WoodLight')
    rifle(-0.35, 1.5, 'Black', True)
    rifle(-0.19, 1.36, 'ClothOlive')
    c.lathe([(0.075, 0.243, 'HullRed'), (0.08, 0.25, 'HullRed'), (0.08, 0.5, 'HullRed'), (0.05, 0.54, 'HullRed'), (0.02, 0.55, steelDark), (0.02, 0.58, steelDark)], 14, at(-0.075, -0.09, 0))
    c.box((-0.4, -0.12, 0.33), (0.3, 0.16, 0.18), 'ClothOlive', 0.012)
    c.box((-0.4, -0.12, 0.425), (0.31, 0.17, 0.02), 'OliveDark', 0.005)
    c.box((-0.4, -0.2015, 0.33), (0.13, 0.004, 0.05), 'Hazard', 0.0)
    c.tube(curve([(-0.47, -0.12, 0.435), (-0.46, -0.12, 0.47), (-0.34, -0.12, 0.47), (-0.33, -0.12, 0.435)], 3), 0.009, 6, iron)
    c.cushion((-0.42, 0.02, 1.735), (0.36, 0.36, 0.2), 'ClothNavy', 0.07, 0.015, None, 5)
    c.tube(curve([(-0.5, -0.02, 1.83), (-0.48, -0.03, 1.875), (-0.36, -0.03, 1.875), (-0.34, -0.02, 1.83)], 3), 0.012, 6, 'ClothBlack')
    c.blob((-0.1, 0.0, 1.69), (0.125, 0.15, 0.13), 'ClothOlive', 3, 0.0, 2)
    c.lathe([(0.135, 1.634, 'OliveDark'), (0.15, 1.64, 'OliveDark'), (0.13, 1.67, 'OliveDark')], 16, at(-0.1, 0.0, 0), phase=0.5, squash=1.18)

    def ammo(x, y, z, color, mark):
        c.box((x, y, z + 0.085), (0.15, 0.27, 0.17), color, 0.01)
        c.box((x, y, z + 0.178), (0.158, 0.28, 0.02), color, 0.004)
        c.box((x, y - 0.137, z + 0.09), (0.09, 0.004, 0.05), mark, 0.0)
        c.tube([(x, y - 0.08, z + 0.188), (x, y - 0.075, z + 0.215), (x, y + 0.075, z + 0.215), (x, y + 0.08, z + 0.188)], 0.007, 5, iron)

    for i in range(3): ammo(0.135 + i * 0.175, -0.02, 0.188, 'PaintGreen' if i != 1 else 'ClothOlive', 'Hazard' if i != 1 else 'White')
    for layer in range(3):
        for i in range(4 - layer):
            c.box((0.135 + i * 0.098 + layer * 0.049, -0.02, 0.66 + layer * 0.055), (0.088, 0.2, 0.05), 'Gold' if (i + layer) % 2 else 'Coin', 0.012, None, (1.14, 1.06))
    c.box((0.56, 0.0, 0.7), (0.11, 0.24, 0.13), 'Velvet', 0.01)
    c.box((0.56, 0.0, 0.772), (0.118, 0.25, 0.018), brass, 0.004)
    for i in range(4):
        x = 0.13 + i * 0.085
        c.lathe([(0.025, 1.044, 'ClothOlive'), (0.036, 1.056, 'ClothOlive'), (0.036, 1.1, 'ClothOlive'), (0.024, 1.118, 'ClothOlive'), (0.012, 1.122, steel), (0.012, 1.15, steel)], 10, at(x, -0.09 + (i % 2) * 0.13, 0))
        c.box((x + 0.018, -0.09 + (i % 2) * 0.13, 1.115), (0.008, 0.016, 0.06), brass, 0.0, spin('Y', 16))
    c.box((0.53, 0.0, 1.095), (0.15, 0.3, 0.1), 'White', 0.012)
    c.box((0.53, -0.152, 1.095), (0.05, 0.004, 0.016), 'HullRed', 0.0)
    c.box((0.53, -0.152, 1.095), (0.016, 0.0045, 0.05), 'HullRed', 0.0)
    for i, color in enumerate(('ClothOlive', 'ClothBlack', 'ClothKhaki')): c.box((0.19, 0.0, 1.476 + i * 0.045), (0.24 - i * 0.012, 0.32, 0.042), color, 0.016)
    for i in range(3):
        c.box((0.38 + i * 0.085, 0.02, 1.535), (0.066, 0.18, 0.16), 'HullRed' if i == 1 else 'ScorpionAmber', 0.004)
        c.box((0.38 + i * 0.085, -0.072, 1.545), (0.04, 0.004, 0.06), 'White', 0.0)
    c.done('Conteudo')

    lift = 1.09
    for name, side in (('PortaEsquerda', -1), ('PortaDireita', 1)):
        d = Lean()
        hinge = (side * 0.632, -0.355, lift)
        half = 0.3125
        x = side * (0.624 - half)
        y = -0.322
        d.box((x, y, lift), (half * 2 - 0.008, 0.075, 1.79), skin, 0.022, None, None, 2)
        d.box((x, y + 0.062, lift), (half * 2 - 0.08, 0.055, 1.68), plate, 0.012)
        for z in (-0.44, 0.44):
            d.box((x, y - 0.04, lift + z), (half * 2 - 0.09, 0.016, 0.74), plateDark, 0.007)
            d.box((x, y - 0.05, lift + z), (half * 2 - 0.17, 0.014, 0.64), skin, 0.006)
        for z in (-0.845, 0, 0.845): d.box((x, y - 0.046, lift + z), (half * 2 - 0.03, 0.028, 0.075), plate, 0.009)
        for z in (-0.845, 0.845):
            for i in range(4): d.rivet((x - 0.21 + i * 0.14, y - 0.06, lift + z), (0, -1, 0), 0.0135, stud, 6)
        for z in (0.5, 1.09, 1.68): d.box((side * 0.585, y - 0.034, z), (0.09, 0.03, 0.09), plateDark, 0.006)
        for z in (-0.62, -0.22, 0.22, 0.62): d.lathe([(0.027, 0.0, brass), (0.027, 0.045, brass), (0.02, 0.052, brass)], 10, along('X' if side < 0 else '-X', (x - side * 0.262, y + 0.062, lift + z))) if side < 0 else d.box((x - side * 0.274, y + 0.062, lift + z), (0.018, 0.034, 0.07), 'Black', 0.0)
        if side < 0:
            for z in (0.68, -0.68): louvers(d, (x, y - 0.057, lift + z * 0.72), 0.3, 0.16, 5, (0, -1, 0), 'Black', plateDark)
        else:
            d.box((x + 0.01, y - 0.066, lift + 0.46), (0.17, 0.026, 0.27), iron, 0.01)
            d.box((x + 0.01, y - 0.081, lift + 0.55), (0.128, 0.006, 0.046), 'Black', 0.0)
            for i in range(4): d.box((x - 0.031 + i * 0.027, y - 0.0845, lift + 0.55), (0.014, 0.003, 0.02), 'LeafLight', 0.0)
            for i in range(12): d.box((x - 0.032 + i % 3 * 0.042, y - 0.083, lift + 0.497 - i // 3 * 0.038), (0.031, 0.012, 0.027), 'ClothWhite' if i < 9 or i == 10 else 'HullRed' if i == 9 else 'LeafMid', 0.003)
            louvers(d, (x + 0.06, y - 0.057, lift - 0.49), 0.2, 0.16, 5, (0, -1, 0), 'Black', plateDark)
            for z in (-0.72, -0.3, 0.3, 0.72):
                d.box((0.2, y - 0.066, lift + z), (0.075, 0.026, 0.05), iron, 0.006)
                for k in (-1, 1): d.rivet((0.2 + k * 0.029, y - 0.079, lift + z), (0, -1, 0), 0.007, plate, 6)
        if side > 0: d.box((-0.004 + 0.0, y - 0.047, lift), (0.05, 0.022, 1.74), plateDark, 0.006)
        d.done(name, pivot=hinge)

    w = Lean()
    axis = (0.2, -0.382, lift)
    w.lathe([(0.06, 0.0, iron), (0.06, 0.012, plateDark), (0.036, 0.018, plateDark), (0.036, 0.06, plate), (0.05, 0.064, plate), (0.05, 0.078, plate), (0.03, 0.086, brass), (0, 0.088, brass)], 16, along('-Y', axis))
    w.ring((axis[0], axis[1] - 0.066, axis[2]), 0.135, 0.0125, plate, 26, 8, spin('X', 90))
    for i in range(5):
        angle = math.radians(90 + i * 72)
        way = Vector((math.cos(angle), 0, math.sin(angle)))
        hub = Vector((axis[0], axis[1] - 0.066, axis[2]))
        w.tube([hub + way * 0.03, hub + way * 0.17], 0.0115, 8, plate)
        w.blob(hub + way * 0.178, (0.024, 0.024, 0.024), 'HullRed', 1, 0.0, 2)
    w.done('Volante', pivot=axis)
    for name, way in (('TravaCima', 1), ('TravaBaixo', -1)):
        r = Lean()
        x = 0.2
        r.lathe([(0.019, 0.0, plate), (0.019, 0.56, plate), (0.013, 0.568, plate)], 10, Matrix.Translation((x, -0.392, lift + way * 0.17)) @ (spin('X', 0) if way > 0 else spin('X', 180)).to_4x4())
        r.done(name, pivot=(x, -0.392, lift + way * 0.17))


if __name__ == '__main__':
    reset()
    armario()
    bpy.context.view_layer.update()
    export('BASE/armario_reforcado')
    fill = bpy.data.objects['Conteudo']
    glow = bpy.data.objects['Brilho']
    fill.hide_render = True
    preview(os.path.join(root, 'shots', 'm_armario_a.png'), angles=(24, 118, 204), size=760)
    fill.hide_render = False
    for name, angle in (('PortaEsquerda', -116), ('PortaDireita', 116)):
        door = bpy.data.objects[name]
        door.rotation_euler = (0, 0, math.radians(angle))
    door = bpy.data.objects['PortaDireita'].matrix_basis.copy()
    pivot = bpy.data.objects['PortaDireita'].location.copy()
    for name in ('Volante', 'TravaCima', 'TravaBaixo'):
        piece = bpy.data.objects[name]
        spot = pivot + spin('Z', 116) @ (piece.location - pivot)
        piece.rotation_euler = (0, 0, math.radians(116))
        piece.location = spot
    bpy.context.view_layer.update()
    preview(os.path.join(root, 'shots', 'm_armario_b.png'), angles=(2, 30, 330), size=760)
