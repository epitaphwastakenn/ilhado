from AR_kit import *

reset()
main, second, stripe, dark, steel, pale = 'ClothOrange', 'White', 'ClothNavy', 'MetalDark', 'MetalLight', 'MetalPlate'
S = shape_ring
rings = [
    S(4.80, 0.30, 2.62, 2.28, 1.95, 2.4, 2.4), S(4.58, 0.62, 2.92, 2.28, 1.68, 2.6, 2.6), S(4.22, 0.84, 3.14, 2.26, 1.54, 2.9, 3.0), S(3.80, 0.95, 3.32, 2.26, 1.47, 3.2, 3.4), S(3.35, 1.0, 3.40, 2.26, 1.45, 3.6, 3.6),
    S(3.22, 1.0, 3.41, 2.26, 1.45, 3.6, 3.6), S(2.62, 1.0, 3.42, 2.26, 1.45, 3.6, 3.6), S(2.50, 1.0, 3.42, 2.26, 1.45, 3.6, 3.6), S(1.72, 0.99, 3.42, 2.26, 1.47, 3.6, 3.6), S(1.50, 0.92, 3.40, 2.28, 1.56, 3.6, 3.4), S(1.40, 0.80, 3.32, 2.30, 1.70, 3.6, 3.2)]


def zones(tag):
    i, j = tag
    if i < 0 or i in (0, 1, 2) and j <= 4: return 'vidro'
    if i in (5, 7) and j in (3, 4): return 'vidro'
    if j >= 6: return second
    return stripe if j == 5 else main


hull = Hull(rings, zones, 2)
hull.inset('vidro', 0.042, 'ClothBlack', 0.006)
body, inside, glass, screen = Part('Corpo'), Part('Interior'), Part('Vidro'), Part('Tela')
skin = lambda n, c: n != 'vidro'
hull.emit(body, skin)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: skin(n, c) and c.y > 1.7, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
hull.floor(inside, 1.80, [4.5, 4.3, 4.0, 3.6, 3.2, 2.8, 2.4, 2.0, 1.7, 1.52], 'MetalPlateDark')
for k in range(9): block(inside, (0, 1.806, 1.75 + k * 0.17), (1.6, 0.012, 0.035), 'MetalPlate', 0.004)
seats = [(0.46, 2.2, 3.32), (-0.46, 2.2, 3.32), (0, 2.02, 2.14)]
for x, y, z in seats[:2]: lounge(inside, x, y, z, 0.5, 0.72, 'ClothNavy')
back = Part('Costas')
lounge(back, 0, 0, 0, 0.5, 0.66, 'ClothNavy')
spun = bmesh.new()
spun.from_mesh(bpy.data.meshes.new('v'))
obj = back.build()
bm = bmesh.new()
bm.from_mesh(obj.data)
for v in bm.verts: v.co = P(-U(v.co).x, U(v.co).y + 2.02, -U(v.co).z + 2.14)
colors = [m.name for m in obj.data.materials]
inside.absorb(bm, colors, angle=30)
bpy.data.objects.remove(obj)
desk(inside, screen, 0.46, 2.36, 4.18, 0.70, hood=True, pitch=22)
desk(inside, screen, -0.46, 2.36, 4.18, 0.70, hood=True, pitch=22)
block(inside, (0, 2.06, 3.55), (0.24, 0.5, 1.0), 'MetalPlateDark', 0.03)
for k in range(4): block(inside, (0, 2.318, 3.25 + k * 0.16), (0.15, 0.02, 0.1), ('Hazard', 'MetalPlate', 'Red', 'MetalPlate')[k], 0.004)
for s in (-1, 1): block(inside, (s * 0.40, 2.18, 1.72), (0.16, 0.1, 0.42), 'MetalPlateDark', 0.02)

spine_rings = [S(1.46, 0.48, 3.44, 3.09, 2.74, 3.8, 3.8), S(0.9, 0.50, 3.50, 3.1, 2.72, 3.8, 3.8), S(-0.4, 0.52, 3.52, 3.1, 2.70, 3.8, 3.8), S(-2.0, 0.48, 3.48, 3.1, 2.74, 3.8, 3.8), S(-3.6, 0.38, 3.46, 3.14, 2.84, 3.4, 3.4), S(-5.2, 0.29, 3.52, 3.26, 3.02, 3.0, 3.0), S(-6.9, 0.22, 3.62, 3.42, 3.22, 2.8, 2.8), S(-7.9, 0.17, 3.70, 3.54, 3.36, 2.6, 2.6)]


def spine_zone(tag):
    i, j = tag
    if i < 0: return dark
    if i == 5: return 'Hazard'
    if j >= 5: return second if i >= 3 else dark
    if j == 4: return stripe
    return main


spine = Hull(spine_rings, spine_zone, 2)
spine.emit(body, lambda n, c: True)
for z in (0.6, -1.2, -2.6, -3.9):
    ring = [(math.sin(math.radians(a)) * 0.7, 3.1 + math.cos(math.radians(a)) * 0.6, z) for a in range(-150, 151, 15)]
    spine.ribbon(body, ring, 0.02, dark, 0.004)

foil(body, [((0, 3.45, -6.75), (0, 3.45, -8.0), 0.2, (1, 0, 0)), ((0, 3.95, -7.35), (0, 3.95, -8.35), 0.17, (1, 0, 0)), ((0, 4.95, -8.12), (0, 4.95, -8.92), 0.13, (1, 0, 0)), ((0, 5.25, -8.36), (0, 5.25, -9.02), 0.10, (1, 0, 0))], main, 0, 1, {2: 'Hazard'})
foil(body, [flat(0.05, 5.05, -8.2, -8.95, 0.08), flat(1.35, 5.05, -8.42, -8.95, 0.05), flat(1.45, 5.05, -8.5, -8.92, 0.03)], second, 0, 1, {1: 'Hazard'})
foil(body, [((0, 3.42, -7.35), (0, 3.42, -7.95), 0.14, (1, 0, 0)), ((0, 2.95, -7.75), (0, 2.95, -8.1), 0.07, (1, 0, 0))], main)
lathe(body, (-0.03, 4.72, -8.55), [(0.0, 0), (0.17, 0.0), (0.17, 0.14), (0.11, 0.21), (0.06, 0.26)], dark, (-1, 0, 0), 12)

rotor_z, rotor_y = -0.2, 4.95
block(body, (0, 3.82, -0.35), (1.0, 0.72, 1.9), main, 0.12, None, 2, (0.8, 0.86))
lathe(body, (0, 4.12, rotor_z), [(0.40, 0), (0.38, 0.1), (0.25, 0.2), (0.14, 0.26)], dark, seg=16)
for s in (-1, 1):
    x = s * 0.52
    lathe(body, (x, 3.88, -1.0), [(0.0, 0.0), (0.22, 0.02), (0.34, 0.25), (0.38, 0.7), (0.38, 2.0), (0.40, 2.02, second), (0.40, 2.30, second), (0.35, 2.42, dark), (0.27, 2.45, dark), (0.24, 2.2, 'Soot'), (0.0, 2.15, 'Black')], main, (0, 0, 1), 16, 36, capped=False)
    lathe(body, (x, 3.88, 1.2), [(0.12, 0.0), (0.1, 0.14), (0.0, 0.24)], steel, (0, 0, 1), 10)
    for k in range(3): lathe(body, (x, 3.88, -0.2 + k * 0.5), [(0.385, 0), (0.395, 0.015), (0.395, 0.05), (0.385, 0.065)], dark, (0, 0, 1), 16, capped=False)
    pipe = curve([(s * 0.55, 3.92, -0.9), (s * 0.70, 4.0, -1.3), (s * 1.08, 4.12, -1.55)], 4)
    tube(body, pipe, 0.19, dark, 12)
    end, before = Vector(pipe[-1]), Vector(pipe[-3])
    lathe(body, end, [(0.195, -0.02), (0.205, 0.03), (0.16, 0.036), (0.15, -0.1), (0.0, -0.1)], 'Soot', (end - before).normalized(), 12, capped=False)
    stub = [((s * 0.35, 3.12, 0.12), (s * 0.35, 3.12, -0.95), 0.34, (0, 1, 0)), ((s * 1.5, 2.88, -0.02), (s * 1.5, 2.88, -0.82), 0.26, (s * 0.2, 1, 0)), ((s * 2.42, 2.62, -0.12), (s * 2.42, 2.62, -0.74), 0.22, (s * 0.25, 1, 0))]
    foil(body, stub, main, 0, 1, {1: second})
    tube(body, [(s * 2.42, 2.74, -0.42), (s * 2.52, 1.35, -0.42)], 0.105, dark, 10)
    tube(body, [(s * 2.52, 1.42, -0.42), (s * 2.56, 0.74, -0.42)], 0.068, steel, 10)
    tube(body, [(s * 0.45, 2.86, -1.75), (s * 2.47, 1.75, -0.5)], 0.045, dark, 8)
    for d in (-1, 1): tube(body, [(s * 2.56, 0.86, -0.42), (s * 2.56 + d * 0.2, 0.78, -0.42), (s * 2.56 + d * 0.2, 0.46, -0.42)], 0.036, steel, 8)
    tire(body, (s * 2.56, 0.46, -0.42), 0.46, 0.3, second)
    for k, y in enumerate((1.42, 1.12, 0.82)): block(body, (s * 1.04, y, 2.92), (0.24, 0.035, 0.42), 'Hazard' if k % 2 == 0 else dark, 0.01)
    for z in (2.74, 3.1): tube(body, [(s * 0.90, 1.77, z), (s * 1.0, 1.52, z), (s * 1.04, 1.40, z), (s * 1.04, 0.80, z)], 0.02, steel, 6)
    hull.ribbon(body, [(s * 1.4, 3.12, z) for z in (3.27, 3.0, 2.8, 2.57)], 0.016, dark, 0.004)
    for z in (3.28, 2.56): hull.ribbon(body, [(s * 1.4, 1.66 + k * 0.146, z) for k in range(11)], 0.016, dark, 0.004)
    block(body, (hull.side_x(2.14, 2.70, s, 0.012), 2.14, 2.72), (0.035, 0.045, 0.16), dark, 0.012)
    tube(body, curve([(s * 0.72, 3.40, 3.5), (s * 0.95, 3.36, 3.75), (s * 1.06, 3.14, 3.82)], 3), 0.018, dark, 6)
    block(body, (s * 1.12, 3.02, 3.83), (0.16, 0.24, 0.05), dark, 0.02)
tube(body, [(0, 1.55, 3.55), (0, 0.72, 3.62)], 0.075, dark, 10)
tube(body, [(0, 0.8, 3.62), (0, 0.34, 3.64)], 0.05, steel, 8)
for s in (-1, 1): tire(body, (s * 0.15, 0.33, 3.64), 0.33, 0.18, second)
tube(body, [(-0.24, 0.33, 3.64), (0.24, 0.33, 3.64)], 0.036, steel, 8)

winch_z = -0.42
block(body, (0, 2.62, winch_z), (0.74, 0.22, 0.9), dark, 0.04, None, 2)
for s in (-1, 1): block(body, (s * 0.32, 2.40, winch_z), (0.06, 0.42, 0.5), 'Hazard', 0.02, None, 1, (1, 0.8))
lathe(body, (-0.29, 2.36, winch_z), [(0.0, 0), (0.22, 0.0), (0.22, 0.04), (0.15, 0.045), (0.15, 0.535), (0.22, 0.54), (0.22, 0.58), (0.0, 0.58)], steel, (1, 0, 0), 14)
for k in range(7): lathe(body, (-0.22 + k * 0.066, 2.36, winch_z), [(0.15, 0), (0.172, 0.02), (0.172, 0.045), (0.15, 0.064)], 'Rope', (1, 0, 0), 14, capped=False)

hook_at = Vector((0, 1.86, winch_z))
hook = Part('Gancho', hook_at)
block(hook, hook_at + Vector((0, -0.16, 0)), (0.26, 0.34, 0.2), 'Hazard', 0.05, None, 2, (0.8, 0.85))
for s in (-1, 1): lathe(hook, hook_at + Vector((s * 0.12, -0.15, 0)), [(0.11, 0), (0.11, 0.03), (0.05, 0.045), (0.0, 0.045)], 'Black', (s, 0, 0), 12)
lathe(hook, hook_at + Vector((0, -0.32, 0)), [(0.07, 0), (0.075, -0.06), (0.05, -0.1)], steel, (0, 1, 0), 10)
bend = [hook_at + Vector((0, -0.42 - 0.17 + math.cos(math.radians(a)) * 0.17, math.sin(math.radians(a)) * 0.17)) for a in range(0, 251, 25)]
tube(hook, [hook_at + Vector((0, -0.36, 0))] + bend, [0.05, 0.052, 0.056, 0.06, 0.064, 0.066, 0.066, 0.062, 0.056, 0.05, 0.042, 0.03], steel, 8)
tube(hook, [hook_at + Vector((0, 0.0, 0)), hook_at + Vector((0, 0.08, 0))], [0.07, 0.03], dark, 8)
rope = Part('Cabo')
tube(rope, [(0, 0, 0), (0, -0.25, 0), (0, -0.5, 0), (0, -0.75, 0), (0, -1, 0)], 0.034, dark, 7)
strap = Part('Cinta')
tube(strap, [(0, 0, 0), (0, -0.5, 0), (0, -1, 0)], 0.028, 'Hazard', 6)

hub = Part('Rotor', (0, rotor_y, rotor_z))
lathe(hub, (0, 4.3, rotor_z), [(0.09, 0), (0.09, rotor_y - 4.26)], steel, seg=12)
lathe(hub, (0, 4.5, rotor_z), [(0.09, 0), (0.24, 0.01), (0.24, 0.06), (0.09, 0.075)], dark, seg=16)
lathe(hub, (0, rotor_y - 0.1, rotor_z), [(0.0, 0), (0.2, 0.0), (0.30, 0.05), (0.30, 0.14), (0.2, 0.19), (0.15, 0.24), (0.0, 0.28)], dark, seg=18)
for k in range(6):
    a = math.radians(k * 60)
    d, side, c = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a))), Vector((0, 0, rotor_z))
    tube(hub, [c + d * 0.21 + side * 0.08 + Vector((0, 4.54, 0)), c + d * 0.34 + side * 0.12 + Vector((0, rotor_y - 0.04, 0))], 0.018, steel, 5)
blade = Part('Pa', (0, rotor_y, rotor_z))
block(blade, (0, rotor_y, rotor_z + 0.48), (0.15, 0.1, 0.46), steel, 0.02)
block(blade, (0, rotor_y, rotor_z + 0.76), (0.22, 0.07, 0.26), dark, 0.018)
long = 5.9
wing(blade, [((0, rotor_y, rotor_z + r), c, h, (math.cos(math.radians(tw)), math.sin(math.radians(tw)), 0), (0, 1, 0)) for r, c, h, tw in ((0.8, 0.2, 0.055, -9), (1.1, 0.36, 0.055, -8), (3.2, 0.36, 0.05, -5), (long - 0.62, 0.36, 0.045, -3), (long - 0.4, 0.36, 0.045, -3), (long - 0.08, 0.36, 0.04, -2), (long, 0.22, 0.02, -2))], 'CharLens', {3: 'White', 4: 'Hazard', 5: 'Hazard'})
tail_at = (-0.30, 4.72, -8.55)
tail = Part('RotorCauda', tail_at)
lathe(tail, (-0.26, 4.72, -8.55), [(0.05, 0), (0.05, 0.08), (0.09, 0.09), (0.09, 0.14), (0.0, 0.18)], steel, (-1, 0, 0), 10)
for k in range(4):
    a = math.radians(k * 90 + 20)
    d, s = Vector((0, math.cos(a), math.sin(a))), Vector((0, -math.sin(a), math.cos(a)))
    ahead = (s * 0.97 + Vector((-0.24, 0, 0))).normalized()
    c = Vector((-0.36, 4.72, -8.55))
    tube(tail, [c + d * 0.05, c + d * 0.22], 0.03, dark, 6)
    wing(tail, [(c + d * r, chord, 0.026, ahead, (1, 0, 0)) for r, chord in ((0.17, 0.11), (0.28, 0.19), (0.74, 0.19), (0.88, 0.19), (1.08, 0.19), (1.13, 0.12))], 'CharLens', {2: 'White', 3: 'Red', 4: 'Red'})

lens = Part('Lanternas')
aim = Vector((0, -0.42, 0.9)).normalized()
for s in (-1, 1):
    spot = Vector((s * 0.36, hull.low_y(0.36, 4.02) - 0.07, 4.02))
    tube(body, [spot + Vector((0, 0.16, -0.06)), spot - aim * 0.04], 0.03, dark, 6)
    lathe(body, spot - aim * 0.1, [(0.0, 0), (0.07, 0.01), (0.12, 0.06), (0.13, 0.14), (0.118, 0.146), (0.1, 0.1)], dark, aim, 12, capped=False)
    lathe(lens, spot - aim * 0.1, [(0.0, 0.10), (0.112, 0.105), (0.08, 0.13), (0.0, 0.142)], 'Flash', aim, 12, capped=False)

lettered = bpy.data.curves.new('texto', 'FONT')
for sign in (-1, 1):
    data = bpy.data.curves.new('texto', 'FONT')
    data.body, data.size, data.align_x, data.align_y, data.resolution_u = 'CARGA', 0.23, 'CENTER', 'CENTER', 2
    text = bpy.data.objects.new('texto', data)
    bpy.context.scene.collection.objects.link(text)
    mesh = bpy.data.meshes.new_from_object(text.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bpy.data.objects.remove(text)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    for v in bm.verts:
        z, y = -2.75 + v.co.x * sign * 1.1, 3.2 + v.co.y
        v.co = P(spine.side_x(y, z, sign, 0.009), y, z)
    bm.normal_update()
    if sum(U(f.normal).x for f in bm.faces) * sign < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [second], angle=60)

parts = [body.build(), inside.build(), glass.build(), screen.build(), lens.build(), hub.build(), blade.build(), tail.build(), hook.build(), rope.build(), strap.build()]
parts += [handle('Manche', (0.46, 1.80, 3.84), tall=0.56), handle('Coletivo', (0.17, 2.02, 3.42), tall=0.34, lean=(0, 0.16)), handle('Alavanca', (0.4, 2.22, 1.66), tall=0.16)]
parts += [lamp('LuzEsquerda', (-2.66, 2.62, -0.42), 'Red', (-1, 0, 0), 1.3), lamp('LuzDireita', (2.66, 2.62, -0.42), 'LeafLight', (1, 0, 0), 1.3), lamp('LuzCauda', (0, 3.9, -8.36), 'White', (0, 0, -1)), lamp('LuzTopo', (0, spine.top_y(0, -3.0) - 0.01, -3.0), 'Red', (0, 1, 0), 1.3)]
for i, (x, y, z) in enumerate(seats):
    way = -1 if i == 2 else 1
    parts += [empty('Banco%d' % i, (x, y, z)), empty('Banco%dPeE' % i, (x - 0.14 * way, 1.89, z + (0.52 if i < 2 else 0.6) * way)), empty('Banco%dPeD' % i, (x + 0.14 * way, 1.89, z + (0.52 if i < 2 else 0.6) * way)), empty('Banco%dPorta' % i, (1.9 if i == 0 else -1.9, 0.05, 2.9 if i < 2 else 2.1))]
parts += [empty('MaoDireita', (0.46, 2.38, 3.84)), empty('MaoEsquerda', (0.17, 2.38, 3.58)), empty('Guincho', (0, 2.30, winch_z)), empty('Farol', (0, 1.48, 4.1)), empty('EscapeE', (-1.1, 4.12, -1.6)), empty('EscapeD', (1.1, 4.12, -1.6))]
report(parts)
if 'exporta' in args: export('AR/heli_carga', parts)
if 'fotos' in args:
    pa = bpy.data.objects['Pa']
    for k in range(6):
        copy = pa.copy()
        copy.rotation_euler = (0, 0, math.radians(k * 60 + 28))
        bpy.context.scene.collection.objects.link(copy)
    pa.hide_render = True
    bpy.data.objects['Cinta'].hide_render = True
    bpy.data.objects['Cabo'].location = P(0, 2.36, winch_z)
    bpy.data.objects['Cabo'].scale = (1, 1, 0.42)
    views = {'a': ((8.5, 3.6, 10.5), (0, 2.6, -0.8), 50), 'b': ((-13.0, 2.6, -1.6), (0, 2.9, -1.8), 60), 'c': ((-7.5, 5.6, -11.5), (0, 2.6, -1.4), 48), 'd': ((0, 2.6, 13), (0, 2.6, 0), 44), 'e': ((0.01, 19, -1.6), (0, 1.0, -1.65), 52), 'f': ((3.6, 3.6, 6.4), (0, 2.5, 3.2), 52), 'g': ((0.46, 2.96, 3.45), (0.46, 2.7, 7), 88), 'h': ((2.4, 1.0, 1.6), (0, 2.2, -0.5), 70), 'i': ((0, 2.78, 2.01), (0, 2.0, -2), 88)}
    pose(views, 'heli_carga', [a for a in args if a in views])
