import math
import sys
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import reset, export, preview, root
from BASE_kit import Kit, Side, spread, border

cell, half, storey = 3.0, 1.5, 3.2
body, low, high = 1.32, -0.035, 3.165
tongue = 1.372
door_half, door_top = 0.6, 2.2
window_half, window_low, window_high = 0.5, 1.2, 2.0
floor_depth, foundation_depth = 0.2, 0.6
to_blender = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))

steel, steel_dark, strap, iron = 'MetalPlate', 'MetalPlateDark', 'MechaGray', 'MetalDark'
armor, armor_dark, armor_light, brass, brass_dark = 'SlateDark', 'RoofSlateDark', 'SlateRock', 'Brass', 'BrassDark'


def kit(name):
    made = Kit(name)
    made.matrix = to_blender
    return made


def faces(k):
    return [Side(k, (1, 0, 0), (0, 1, 0), (0, 0, s)) for s in (1, -1)]


def slab(k, u0, u1, v0, v1, depth, color):
    a, b = (-tongue if u0 <= -body else u0 + 0.006), (tongue if u1 >= body else u1 - 0.006)
    k.box(((a + b) / 2, (v0 + v1) / 2, 0), (b - a, v1 - v0 - 0.039, depth * 2), color)


def seams(k, u, v0, v1):
    for s in (-1, 1): k.box((s * u, (v0 + v1) / 2, 0), (0.1, v1 - v0, 0.17), iron)


def girder(k, u0, u1, v0, v1, depth, color, bevel=0.022):
    k.box(((u0 + u1) / 2, (v0 + v1) / 2, 0), (u1 - u0, v1 - v0, depth * 2), color, bevel)


def braced(side, u0, u1, v0, v1, cross=True, columns=1, rows=1, step=0.3):
    gap = 0.018
    width, height = (u1 - u0) / columns, (v1 - v0) / rows
    for c in range(columns):
        for r in range(rows):
            a, b = u0 + width * c + gap, u0 + width * (c + 1) - gap
            e, f = v0 + height * r + gap, v0 + height * (r + 1) - gap
            side.plate(a, b, e, f, 0.12, 0.15, 0.014, steel)
            margin = 0.062
            side.rivets(border(a + margin, b - margin, e + margin, f - margin, step), 0.15, strap, 0.024, 0.014)
    if not cross: return
    wide = 0.15 if u1 - u0 > 1.5 else 0.11
    pad = wide * 0.62
    side.bar((u0 + pad, v0 + pad), (u1 - pad, v1 - pad), wide, 0.13, 0.176, 0.016, strap)
    side.bar((u0 + pad, v1 - pad), (u1 - pad, v0 + pad), wide, 0.13, 0.171, 0.016, strap)
    middle_u, middle_v = (u0 + u1) / 2, (v0 + v1) / 2
    size = wide * 1.5
    side.octagon(middle_u - size, middle_u + size, middle_v - size, middle_v + size, size * 0.6, 0.15, 0.188, 0.014, steel_dark)
    for i in range(4):
        angle = math.radians(45 + 90 * i)
        side.bolt(middle_u + math.cos(angle) * size * 0.58, middle_v + math.sin(angle) * size * 0.58, 0.188, steel, wide * 0.2, 0.016)
    for su, u in ((1, u0), (-1, u1)):
        for sv, v in ((1, v0), (-1, v1)):
            reach = wide * 1.75
            side.polygon([(u, v), (u + su * reach, v), (u + su * reach * 0.32, v + sv * reach * 1.0), (u, v + sv * reach)], 0.15, 0.184, 0.012, steel_dark)
            side.bolt(u + su * reach * 0.36, v + sv * reach * 0.36, 0.184, steel, wide * 0.2, 0.016)


def frame_opening(k, u, v0, v1, depth, thick, color, sill, bevel=0.018):
    for s in (-1, 1): girder(k, min(s * (u - 0.012), s * (u + thick)), max(s * (u - 0.012), s * (u + thick)), v0, v1 + thick, depth, color, bevel)
    girder(k, -u - thick - 0.03, u + thick + 0.03, v1 - 0.012, v1 + thick, depth + 0.008, color, bevel)
    if sill: girder(k, -u - thick - 0.03, u + thick + 0.03, v0 - thick, v0 + 0.012, depth + 0.02, color, bevel)
    else:
        k.box((0, 0.002, 0), (u * 2, 0.03, depth * 2 - 0.05), color)
        for s in (-1, 1): k.box((s * (u - 0.013), v1 / 2, 0), (0.05, v1, 0.02), iron)
        k.box((0, v1 - 0.013, 0), (u * 2, 0.05, 0.026), iron)


def wall_two(kind):
    k = kit({'wall': 'parede_2', 'doorway': 'batente_2', 'window': 'janela_2'}[kind])
    regions = {'wall': [(-body, body, True)], 'doorway': [(-body, -door_half, False), (door_half, body, False)], 'window': [(-body, -window_half, False), (window_half, body, False)]}[kind]
    bottom, top = 0.19, 2.95
    for u0, u1, full in regions:
        slab(k, u0, u1, low, high, 0.12, iron)
        for side in faces(k):
            if full: braced(side, u0, u1, bottom, top, True, 2, 2)
            else:
                inner = 0.07
                a, b = (u0, u1 - inner) if u0 < 0 else (u0 + inner, u1)
                braced(side, a, b, bottom, top, False, 1, 3, 0.5)
                third = (top - bottom) / 3
                for i in range(3):
                    v = bottom + third * i
                    rising = (i % 2 == 0) == (u0 < 0)
                    start, end = ((a + 0.07, v + 0.07), (b - 0.07, v + third - 0.07)) if rising else ((b - 0.07, v + 0.07), (a + 0.07, v + third - 0.07))
                    side.bar(start, end, 0.11, 0.13, 0.172, 0.016, strap)
                for i in range(1, 3):
                    v = bottom + third * i
                    side.bar((a, v), (b, v), 0.12, 0.13, 0.18, 0.014, steel_dark)
                    for u in (a + 0.08, b - 0.08): side.bolt(u, v, 0.18, steel, 0.03, 0.016)
    if kind == 'doorway':
        slab(k, -door_half, door_half, door_top, high, 0.12, iron)
        seams(k, door_half, door_top + 0.03, high - 0.05)
        for side in faces(k): braced(side, -door_half, door_half, door_top + 0.12, top, True, 1, 1, 0.55)
        frame_opening(k, door_half, low + 0.004, door_top, 0.186, 0.1, steel_dark, False)
        for side in faces(k):
            for s in (-1, 1): side.rivets([(s * 0.65, v) for v in spread(0.35, 2.1, 0.35)], 0.186, steel, 0.024, 0.014)
    if kind == 'window':
        slab(k, -window_half, window_half, low, window_low, 0.12, iron)
        slab(k, -window_half, window_half, window_high, high, 0.12, iron)
        seams(k, window_half, low + 0.05, window_low - 0.05)
        seams(k, window_half, window_high + 0.05, high - 0.05)
        for side in faces(k):
            braced(side, -window_half, window_half, bottom, window_low - 0.1, True, 1, 1, 0.5)
            braced(side, -window_half, window_half, window_high + 0.1, top, True, 1, 1, 0.5)
        frame_opening(k, window_half, window_low, window_high, 0.188, 0.1, steel_dark, True)
        for i in range(3): k.box(((i - 1) * 0.25, 1.6, 0), (0.055, 0.8, 0.055), iron, 0.012)
        k.box((0, 1.6, 0), (1.0, 0.055, 0.075), iron, 0.012)
    for v0, v1 in ((low, bottom), (top, high)):
        girder(k, -body, body, v0, v1, 0.176, steel_dark) if not (kind == 'doorway' and v0 == low) else [girder(k, a, b, v0, v1, 0.176, steel_dark) for a, b in ((-body, -door_half), (door_half, body))]
        for side in faces(k):
            for u in spread(-body + 0.12, body - 0.12, 0.4):
                if kind == 'doorway' and v0 == low and abs(u) < door_half + 0.12: continue
                side.rivet(u, (v0 + v1) / 2, 0.176, steel, 0.03, 0.018)
    return k


def lames(side, u0, u1, v0, v1, count, color=armor, lip=armor_light):
    step = (v1 - v0) / count
    for i in range(count):
        a, b = v0 + step * i + 0.014, v0 + step * (i + 1) - 0.014
        inside = side.at((u0 + u1) / 2, (a + b) / 2, 0.1)
        profile = [(a, 0.108), (a + 0.01, 0.152), (a + 0.075, 0.176), (b - 0.02, 0.124), (b, 0.112)]
        for j in range(len(profile) - 1):
            (v2, d2), (v3, d3) = profile[j], profile[j + 1]
            tone = lip if j == 1 else color
            side.kit.face([side.at(u0, v2, d2), side.at(u1, v2, d2), side.at(u1, v3, d3), side.at(u0, v3, d3)], tone, inside)
        for u in (u0, u1): side.kit.face([side.at(u, v, d) for v, d in profile], color, inside)


def rib(side, u, v0, v1, width, count):
    side.plate(u - width / 2, u + width / 2, v0, v1, 0.11, 0.187, 0.024, armor_dark)
    step = (v1 - v0) / count
    for i in range(count): side.bolt(u, v0 + step * (i + 0.5), 0.187, armor_light, 0.036, 0.018, steel_dark)


def wall_three(kind):
    k = kit({'wall': 'parede_3', 'doorway': 'batente_3', 'window': 'janela_3'}[kind])
    bottom, top = 0.24, 2.9
    regions = {'wall': [(-body, body)], 'doorway': [(-body, -door_half), (door_half, body)], 'window': [(-body, -window_half), (window_half, body)]}[kind]
    for u0, u1 in regions:
        slab(k, u0, u1, low, high, 0.112, iron)
        for side in faces(k):
            lames(side, u0, u1, bottom, top, 4)
            if kind == 'wall':
                for u in (-0.84, 0.84): rib(side, u, bottom, top, 0.2, 4)
                medal(side, 0, (bottom + top) / 2, 0.27, 0.32)
            else: rib(side, u0 + 0.17 if u0 < 0 else u1 - 0.17, bottom, top, 0.18, 4)
    if kind == 'doorway':
        slab(k, -door_half, door_half, door_top, high, 0.112, iron)
        seams(k, door_half, door_top + 0.03, high - 0.05)
        for side in faces(k): lames(side, -door_half, door_half, door_top + 0.16, top, 1)
        frame_opening(k, door_half, low + 0.004, door_top, 0.192, 0.15, armor_dark, False, 0.03)
        for side in faces(k):
            for s in (-1, 1):
                for v in (0.42, 1.1, 1.78): side.bolt(s * 0.68, v, 0.192, brass_dark, 0.032, 0.018, brass)
            side.plate(-0.2, 0.2, door_top + 0.035, door_top + 0.105, 0.19, 0.212, 0.01, brass)
    if kind == 'window':
        slab(k, -window_half, window_half, low, window_low, 0.112, iron)
        slab(k, -window_half, window_half, window_high, high, 0.112, iron)
        seams(k, window_half, low + 0.05, window_low - 0.05)
        seams(k, window_half, window_high + 0.05, high - 0.05)
        for side in faces(k):
            lames(side, -window_half, window_half, bottom, window_low - 0.13, 1)
            lames(side, -window_half, window_half, window_high + 0.13, top, 1)
        frame_opening(k, window_half, window_low, window_high, 0.194, 0.14, armor_dark, True, 0.03)
        for side in faces(k):
            for s in (-1, 1):
                for v in (1.3, 1.9): side.bolt(s * 0.575, v, 0.194, brass_dark, 0.028, 0.016, brass)
        for i in range(3): k.box(((i - 1) * 0.25, 1.6, 0), (0.08, 0.8, 0.1), armor_dark, 0.02)
        k.box((0, 1.6, 0), (1.0, 0.07, 0.07), iron, 0.014)
    for v0, v1 in ((low, bottom), (top, high)):
        spans = [(-body, body)] if not (kind == 'doorway' and v0 == low) else [(-body, -door_half), (door_half, body)]
        for a, b in spans:
            girder(k, a, b, v0, v1, 0.186, armor_dark, 0.034)
            for side in faces(k):
                inset_a, inset_b = a + 0.03, b - 0.03
                if kind == 'doorway' and v0 == low: inset_a, inset_b = (a + 0.03, b - 0.19) if a < 0 else (a + 0.19, b - 0.03)
                side.plate(inset_a, inset_b, (v0 + v1) / 2 - 0.022, (v0 + v1) / 2 + 0.022, 0.18, 0.194, 0.008, brass_dark)
    return k


def post_two():
    k = kit('pilar_2')
    bottom, top = -0.03, 3.17
    k.box((0, (bottom + top) / 2, 0), (0.33, top - bottom, 0.33), strap, 0.03)
    for v, h in ((0.11, 0.26), (1.57, 0.2), (3.03, 0.26)):
        k.box((0, v, 0), (0.392, h, 0.392), steel_dark, 0.022)
        for axis, out in (((1, 0, 0), (0, 0, 1)), ((1, 0, 0), (0, 0, -1)), ((0, 0, 1), (1, 0, 0)), ((0, 0, 1), (-1, 0, 0))):
            side = Side(k, axis, (0, 1, 0), out, (0, v, 0))
            for u in (-0.11, 0.11): side.bolt(u, 0, 0.196, steel, 0.032, 0.014)
    for axis, out in (((1, 0, 0), (0, 0, 1)), ((1, 0, 0), (0, 0, -1)), ((0, 0, 1), (1, 0, 0)), ((0, 0, 1), (-1, 0, 0))):
        side = Side(k, axis, (0, 1, 0), out)
        for v0, v1 in ((0.27, 1.44), (1.7, 2.87)): side.plate(-0.095, 0.095, v0, v1, 0.16, 0.18, 0.012, steel)
    return k


def post_three():
    k = kit('pilar_3')
    bottom, top = -0.03, 3.17

    def ring(r, cut, y):
        return [(-r + cut, y, -r), (r - cut, y, -r), (r, y, -r + cut), (r, y, r - cut), (r - cut, y, r), (-r + cut, y, r), (-r, y, r - cut), (-r, y, -r + cut)]

    k.hull([ring(0.2, 0.05, bottom), ring(0.206, 0.06, bottom + 0.03), ring(0.206, 0.06, 0.24), ring(0.17, 0.06, 0.3), ring(0.17, 0.06, 2.84), ring(0.206, 0.06, 2.9), ring(0.206, 0.06, top - 0.03), ring(0.2, 0.05, top)], armor_dark)
    for y in (0.33, 2.77): k.hull([ring(0.182, 0.064, y), ring(0.182, 0.064, y + 0.045)], brass_dark)
    for axis, out in (((1, 0, 0), (0, 0, 1)), ((1, 0, 0), (0, 0, -1)), ((0, 0, 1), (1, 0, 0)), ((0, 0, 1), (-1, 0, 0))):
        side = Side(k, axis, (0, 1, 0), out)
        for v0, v1 in ((0.46, 1.48), (1.62, 2.68)): side.octagon(-0.09, 0.09, v0, v1, 0.035, 0.165, 0.19, 0.014, armor)
        for v in (0.12, 3.03): side.bolt(0, v, 0.206, brass_dark, 0.036, 0.018, brass)
    return k


def medal(side, u, v, w, h):
    side.octagon(u - w, u + w, v - h, v + h, 0.1, 0.12, 0.186, 0.02, armor_dark)
    side.octagon(u - w + 0.045, u + w - 0.045, v - h + 0.045, v + h - 0.045, 0.078, 0.18, 0.194, 0.008, brass_dark, brass)
    side.octagon(u - w + 0.066, u + w - 0.066, v - h + 0.066, v + h - 0.066, 0.068, 0.186, 0.201, 0.008, armor)
    for i in (-1, 0, 1):
        y = v + i * 0.115 - 0.03
        side.polygon([(u, y + 0.075), (u - 0.13, y), (u - 0.13, y - 0.062), (u, y + 0.013)], 0.196, 0.215, 0.008, brass)
        side.polygon([(u, y + 0.075), (u, y + 0.013), (u + 0.13, y - 0.062), (u + 0.13, y)], 0.196, 0.215, 0.008, brass)


def door_two():
    k = kit('porta_2')
    x0, x1, y0, y1 = 0.02, 1.18, 0.02, 2.18
    k.box(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, 0.084), steel_dark, 0.014)
    for s in (1, -1):
        side = Side(k, (1, 0, 0), (0, 1, 0), (0, 0, s))
        for v0, v1 in ((0.13, 0.9), (1.42, 2.07)): side.plate(x0 + 0.1, x1 - 0.1, v0, v1, 0.04, 0.054, 0.01, steel)
        side.plate(x0 + 0.1, x1 - 0.1, 0.98, 1.36, 0.04, 0.05, 0.008, steel)
        side.bar((x0 + 0.17, 0.2), (x1 - 0.17, 0.83), 0.1, 0.05, 0.068, 0.012, strap)
        side.bar((x0 + 0.17, 0.83), (x1 - 0.17, 0.2), 0.1, 0.05, 0.065, 0.012, strap)
        side.octagon(0.47, 0.73, 0.385, 0.645, 0.07, 0.05, 0.078, 0.01, steel_dark)
        side.bolt(0.6, 0.515, 0.078, steel, 0.036, 0.014)
        side.rivets([(u, v) for u in (0.07, 1.13) for v in spread(0.12, 2.08, 0.28)], 0.042, steel, 0.02, 0.012)
        side.rivets([(u, v) for v in (0.075, 2.125) for u in spread(0.24, 0.96, 0.24)], 0.042, steel, 0.02, 0.012)
        side.plate(0.36, 0.84, 1.66, 1.84, 0.05, 0.07, 0.01, steel_dark)
        side.plate(0.42, 0.78, 1.715, 1.785, 0.066, 0.0745, 0.002, 'Black')
        for v in (0.98, 1.12): k.box((1.03, v, s * 0.075), (0.045, 0.03, 0.06), iron)
        k.box((1.03, 1.05, s * 0.104), (0.05, 0.2, 0.034), iron, 0.01)
    for v in (0.3, 1.1, 1.9): k.prism((0.03, v - 0.085, 0), 0.052, 0.17, strap, 8, axis='y')
    return k


def wheel(k, u, v, d, s, radius):
    count = 10
    tube = 0.024

    def ring(i):
        a = i * math.tau / count
        out = []
        for j in range(4):
            b = j * math.tau / 4 + math.pi / 4
            r = radius + math.cos(b) * tube * 1.25
            out.append((u + math.cos(a) * r, v + math.sin(a) * r, s * (d + math.sin(b) * tube * 1.25)))
        return out

    for i in range(count): k.hull([ring(i), ring(i + 1)], brass, False, False)
    side = Side(k, (1, 0, 0), (0, 1, 0), (0, 0, s))
    for i in range(3):
        a = math.radians(90 + i * 120)
        side.bar((u, v), (u + math.cos(a) * radius, v + math.sin(a) * radius), 0.036, d - 0.012, d + 0.014, 0.006, brass_dark)
    hub = [(u + math.cos(i * math.tau / 8) * 0.055, v + math.sin(i * math.tau / 8) * 0.055) for i in range(8)]
    side.polygon(hub, 0.04, d + 0.03, 0.012, brass)


def door_three():
    k = kit('porta_3')
    x0, x1, y0, y1 = 0.02, 1.18, 0.02, 2.18
    k.box(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, 0.096), armor_dark, 0.022)
    center, axle = 0.56, 1.03
    for s in (1, -1):
        side = Side(k, (1, 0, 0), (0, 1, 0), (0, 0, s))
        side.octagon(0.12, 1.1, 0.12, 2.08, 0.16, 0.044, 0.062, 0.014, armor)
        side.octagon(0.2, 1.0, 0.2, 0.74, 0.09, 0.056, 0.075, 0.014, armor_light, armor)
        side.octagon(0.2, 1.0, 1.52, 2.0, 0.09, 0.056, 0.075, 0.014, armor_light, armor)
        side.octagon(center - 0.17, center + 0.17, axle - 0.17, axle + 0.17, 0.1, 0.056, 0.08, 0.012, armor_dark)
        wheel(k, center, axle, 0.125, s, 0.185)
        for a, b in (((center - 0.2, axle), (0.07, axle)), ((center + 0.2, axle), (1.13, axle)), ((center, axle - 0.22), (center, 0.06)), ((center, axle + 0.22), (center, 2.14))): side.bar(a, b, 0.056, 0.05, 0.088, 0.014, iron)
        for u, v in ((0.13, axle), (0.98, axle), (center, 0.3), (center, 0.64), (center, 1.62), (center, 1.94)):
            wide, tall = (0.035, 0.055) if v == axle else (0.055, 0.035)
            side.plate(u - wide, u + wide, v - tall, v + tall, 0.05, 0.1, 0.01, brass_dark)
        for u in (0.07, 1.13):
            for v in (0.09, 0.52, 1.68, 2.11): side.bolt(u, v, 0.048, brass, 0.026, 0.014, brass)
    for v in (0.34, 1.1, 1.86): k.prism((0.032, v - 0.1, 0), 0.062, 0.2, brass_dark, 8, axis='y')
    return k


def top_two(k):
    side = Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0))
    for x in (-1, 1):
        for z in (-1, 1):
            a, b = (0.018, 1.482) if x > 0 else (-1.482, -0.018)
            e, f = (0.018, 1.482) if z > 0 else (-1.482, -0.018)
            side.plate(a, b, e, f, -0.06, 0.0, 0.012, 'MetalLight')
            count = 4
            for i in range(count):
                for j in range(count):
                    u = a + (b - a) * (i + 0.5) / count
                    v = e + (f - e) * (j + 0.5) / count
                    turn = 1 if (i + j) % 2 == 0 else -1
                    reach = 0.085
                    side.bar((u - reach, v - reach * turn), (u + reach, v + reach * turn), 0.05, -0.004, 0.007, 0.006, steel)
            for u in (a + 0.07, b - 0.07):
                for v in (e + 0.07, f - 0.07): side.rivet(u, v, 0.0, steel_dark, 0.03, 0.012)


def top_three(k):
    side = Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0))
    r, cut = 1.482, 0.62
    side.octagon(-r + 0.16, r - 0.16, -r + 0.16, r - 0.16, cut - 0.1, -0.06, 0.0, 0.02, armor)
    side.octagon(-0.8, 0.8, -0.8, 0.8, 0.39, -0.004, 0.005, 0.004, brass_dark)
    side.octagon(-0.765, 0.765, -0.765, 0.765, 0.375, -0.004, 0.011, 0.006, armor_light, armor)
    for s in (-1, 1):
        side.plate(-r + cut + 0.1, r - cut - 0.1, min(s * r, s * (r - 0.13)), max(s * r, s * (r - 0.13)), -0.06, 0.0, 0.014, armor_dark)
        side.plate(min(s * r, s * (r - 0.13)), max(s * r, s * (r - 0.13)), -r + cut + 0.1, r - cut - 0.1, -0.06, 0.0, 0.014, armor_dark)
        for t in (-1, 1):
            corner = [(s * r, t * r), (s * (r - cut - 0.07), t * r), (s * (r - cut - 0.07), t * (r - 0.14)), (s * (r - 0.14), t * (r - cut - 0.07)), (s * r, t * (r - cut - 0.07))]
            side.polygon(corner, -0.06, 0.0, 0.014, armor_dark)
            side.bolt(s * (r - 0.2), t * (r - 0.2), 0.0, brass, 0.05, 0.012, brass)


def rim(k, y, height, thick, color, bevel, reach=1.5):
    for s in (-1, 1):
        k.box((0, y, s * (reach - thick / 2)), (reach * 2 - 0.004, height, thick), color, bevel)
        k.box((s * (reach - thick / 2), y, 0), (thick, height, reach * 2 - thick * 2 + 0.03), color, bevel)


def floor_two():
    k = kit('piso_2')
    k.box((0, -0.11, 0), (2.94, 0.132, 2.94), iron)
    top_two(k)
    rim(k, -0.115, 0.13, 0.06, steel_dark, 0.014)
    under = Side(k, (1, 0, 0), (0, 0, 1), (0, -1, 0))
    for x in (-1, 0, 1):
        for z in (-1, 1): under.plate(x * 0.98 - 0.43, x * 0.98 + 0.43, 0.06 if z > 0 else -1.42, 1.42 if z > 0 else -0.06, 0.17, 0.2, 0.012, steel)
    for x in (-0.49, 0.49):
        k.box((x, -0.255, 0), (0.05, 0.13, 2.86), strap)
        k.box((x, -0.325, 0), (0.17, 0.034, 2.86), strap, 0.01)
        for z in (-0.95, -0.35, 0.35, 0.95): under.bolt(x, z, 0.342, steel, 0.03, 0.012)
    k.box((0, -0.25, 0), (2.86, 0.1, 0.12), steel_dark, 0.014)
    return k


def floor_three():
    k = kit('piso_3')
    k.box((0, -0.11, 0), (2.94, 0.132, 2.94), iron)
    top_three(k)
    rim(k, -0.115, 0.13, 0.07, armor_dark, 0.018)
    under = Side(k, (1, 0, 0), (0, 0, 1), (0, -1, 0))
    for x in (-1, 1):
        for z in (-1, 1):
            a, b = (0.12, 1.3) if x > 0 else (-1.3, -0.12)
            e, f = (0.12, 1.3) if z > 0 else (-1.3, -0.12)
            under.octagon(a + 0.03, b - 0.03, e + 0.03, f - 0.03, 0.2, 0.17, 0.215, 0.03, armor)
            under.octagon(a + 0.2, b - 0.2, e + 0.2, f - 0.2, 0.13, 0.21, 0.236, 0.016, armor_light, armor)
    for s in (0, 1):
        turn = Matrix.Rotation(math.radians(90 * s), 4, 'Y')
        saved = k.place(turn)
        k.box((0, -0.262 - s * 0.006, 0), (0.24, 0.13, 2.7 if s == 0 else 2.69), armor_dark, 0.03)
        for e in (-1, 1): k.box((e * 1.39, -0.255 - s * 0.006, 0), (0.2, 0.12, 2.98 if s == 0 else 2.56), armor_dark, 0.026)
        k.matrix = saved
    under.octagon(-0.26, 0.26, -0.26, 0.26, 0.13, 0.3, 0.345, 0.02, armor_dark)
    under.octagon(-0.17, 0.17, -0.17, 0.17, 0.09, 0.34, 0.356, 0.01, brass_dark, brass)
    for x in (-0.75, 0.75): under.bolt(x, 0, 0.334, brass, 0.036, 0.014, brass)
    for z in (-0.75, 0.75): under.bolt(0, z, 0.328, brass, 0.036, 0.014, brass)
    return k


def around(k):
    for i in range(4):
        a = math.radians(90 * i)
        u = (round(math.cos(a)), 0, -round(math.sin(a)))
        o = (round(math.sin(a)), 0, round(math.cos(a)))
        yield Side(k, u, (0, 1, 0), o)


def foundation_two():
    k = kit('fundacao_2')
    k.box((0, -0.31, 0), (2.9, 0.56, 2.9), iron)
    top_two(k)
    for index, side in enumerate(around(k)):
        e = 1.5 - (index % 2) * 0.004
        for s in (0, 1, 2):
            a = -1.46 + s * 0.98
            side.plate(a + 0.015, a + 0.945, -0.46, -0.15, 1.44, 1.478, 0.012, steel)
            side.rivets(border(a + 0.075, a + 0.885, -0.41, -0.2, 0.42), 1.478, strap, 0.022, 0.012)
        for v0, v1 in ((-0.14, -0.018), (-0.598, -0.47)):
            side.plate(-1.496 + (index % 2) * 0.05, 1.496 - (index % 2) * 0.05, v0, v1, 1.42, e, 0.014, steel_dark)
        for u in (-0.49, 0.49): side.plate(u - 0.06, u + 0.06, -0.48, -0.13, 1.42, 1.494, 0.014, strap)
    return k


def foundation_three():
    k = kit('fundacao_3')
    k.box((0, -0.31, 0), (2.9, 0.56, 2.9), iron)
    top_three(k)
    for index, side in enumerate(around(k)):
        e = 1.5 - (index % 2) * 0.004
        trim = (index % 2) * 0.06
        inside = side.at(0, -0.3, 1.3)
        profile = [(-0.5, 1.4), (-0.485, 1.458), (-0.42, 1.476), (-0.15, 1.42), (-0.14, 1.4)]
        for u0, u1 in ((-1.44, -0.52), (-0.46, 0.46), (0.52, 1.44)):
            for j in range(len(profile) - 1):
                (v2, d2), (v3, d3) = profile[j], profile[j + 1]
                k.face([side.at(u0, v2, d2), side.at(u1, v2, d2), side.at(u1, v3, d3), side.at(u0, v3, d3)], armor_light if j == 1 else armor, inside)
            for u in (u0, u1): k.face([side.at(u, v, d) for v, d in profile], armor, inside)
        for v0, v1 in ((-0.135, -0.018), (-0.598, -0.505)): side.plate(-1.496 + trim, 1.496 - trim, v0, v1, 1.4, e, 0.02, armor_dark)
        for u in (-0.49, 0.49):
            side.plate(u - 0.08, u + 0.08, -0.52, -0.12, 1.4, 1.489, 0.018, armor_dark)
            side.bolt(u, -0.31, 1.485, brass, 0.036, 0.0145, brass)
    return k


def stilts():
    two, three = kit('estaca_2'), kit('estaca_3')
    two.box((0, -0.5, 0), (0.26, 1.0, 0.07), steel_dark)
    two.box((0, -0.5, 0), (0.07, 0.98, 0.2), strap)
    for s in (-1, 1): two.box((0, -0.5, s * 0.115), (0.24, 0.99, 0.045), steel)

    def ring(r, y):
        c = r * 0.42
        return [(-r + c, y, -r), (r - c, y, -r), (r, y, -r + c), (r, y, r - c), (r - c, y, r), (-r + c, y, r), (-r, y, r - c), (-r, y, -r + c)]

    three.hull([ring(0.16, -1.0), ring(0.16, 0.0)], armor_dark)
    for axis, out in (((1, 0, 0), (0, 0, 1)), ((1, 0, 0), (0, 0, -1)), ((0, 0, 1), (1, 0, 0)), ((0, 0, 1), (-1, 0, 0))): Side(three, axis, (0, 1, 0), out).plate(-0.07, 0.07, -0.995, -0.005, 0.15, 0.172, 0.01, armor)
    return [two, three]


def stairs(level):
    k = kit('escada_%d' % level)
    inset_edge, run_total, steps = 1.35, 1.8, 8
    landing = storey / 2
    rise, run = storey / (steps * 2), run_total / steps
    landing_start = -inset_edge + run_total
    slope = math.atan2(landing, run_total)
    tread, riser, stringer, rail = (steel, strap, steel_dark, iron) if level == 2 else (armor_light, armor, armor_dark, brass)
    for flight in range(2):
        x = 0.7 if flight == 0 else -0.7
        base = 0 if flight == 0 else landing

        def z_at(t):
            return -inset_edge + t if flight == 0 else landing_start - t

        for i in range(steps):
            top = base + (i + 1) * rise
            middle = z_at(run * (i + 0.5))
            k.box((x, top - 0.03, middle), (1.18, 0.06, run + 0.03), tread, 0.01)
            face = z_at(run * i + 0.036)
            k.box((x, top - 0.06 - (rise - 0.05) / 2, face), (1.14, rise - 0.05, 0.03), riser)
            lip = z_at(run * i + 0.045)
            k.box((x, top + 0.003, lip), (1.06, 0.012, 0.03), brass_dark if level == 3 else strap)
        for s in (-1, 1):
            u = x + s * 0.605
            side = Side(k, (0, 0, 1), (0, 1, 0), (s, 0, 0), (x, 0, 0))
            a, b = (z_at(0), base), (z_at(run_total), base + landing)
            height = 0.36 if level == 2 else 0.42
            low_a, low_b = (a[0], max(a[1] - height * 0.5, base - (0.0 if flight == 0 else 0.3))), (b[0], b[1] - height * 0.72)
            outline = [low_a, (a[0], a[1] + height * 0.62), (b[0], b[1] + 0.02), low_b]
            side.polygon(outline, 0.575, 0.632, 0.014, stringer)
            count = 4
            for i in range(count):
                t = (i + 0.5) / count
                v = (low_a[1] + a[1] + height * 0.62) / 2 * (1 - t) + (low_b[1] + b[1] + 0.02) / 2 * t
                w = a[0] + (b[0] - a[0]) * t
                if level == 2: side.rivet(w, v, 0.632, steel, 0.03, 0.014)
                else: side.bolt(w, v, 0.632, brass, 0.03, 0.014, brass)
        outer = 1.27 if flight == 0 else -1.27
        post_x = outer
        for t in (0.06, 0.5, 0.94):
            z, y = z_at(run_total * t), base + landing * t
            k.box((post_x, y + 0.5, z), (0.05, 0.96, 0.05), rail if level == 2 else armor_dark, 0.008)
        k_side = Side(k, (0, 0, 1), (0, 1, 0), (1, 0, 0), (outer, 0, 0))
        for lift, thick in ((0.96, 0.036), (0.56, 0.022)) if level == 2 else ((0.98, 0.04),):
            a, b = (z_at(0.0), base + lift), (z_at(run_total), base + landing + lift)
            for d in (1, -1): Side(k, (0, 0, 1), (0, 1, 0), (d, 0, 0), (outer, 0, 0)).bar(a, b, thick * 2, 0.0, thick, thick * 0.35, rail)
        if level == 3:
            a, b = (z_at(0.09), base + 0.34), (z_at(run_total - 0.09), base + landing * 0.9 + 0.34)
            for d in (1, -1): Side(k, (0, 0, 1), (0, 1, 0), (d, 0, 0), (outer, 0, 0)).polygon([a, (a[0], a[1] + 0.5), (b[0], b[1] + 0.5), b], 0.0, 0.019, 0.008, armor)
    depth = inset_edge - landing_start
    center = (landing_start + inset_edge) / 2
    k.box((0, landing - 0.06, center), (2.64, 0.12, depth), stringer, 0.016)
    top = Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0), (0, landing, 0))
    for s in (-1, 1): top.plate(0.02 if s > 0 else -1.27, 1.27 if s > 0 else -0.02, landing_start + 0.03, inset_edge - 0.05, -0.03, 0.008, 0.01, tread)
    for s in (-1, 1):
        for z in (inset_edge - 0.08, landing_start + 0.07): k.box((s * 1.25, landing / 2 - 0.05, z), (0.13, landing - 0.1, 0.13), stringer, 0.016)
    k.box((-1.25, 1.55, -inset_edge + 0.08), (0.13, 3.1, 0.13), stringer, 0.016)
    k.box((-0.09, 1.55, -inset_edge + 0.08), (0.1, 3.1, 0.1), stringer, 0.014)
    return k


def build_walls():
    return [wall_two(kind) for kind in ('wall', 'doorway', 'window')] + [post_two()] + [wall_three(kind) for kind in ('wall', 'doorway', 'window')] + [post_three()]


def build_all():
    return build_walls() + [door_two(), door_three(), floor_two(), floor_three(), foundation_two(), foundation_three()] + stilts() + [stairs(2), stairs(3)]


def show(objects, spots, path, angles, pitch, zoom, size=1500):
    for obj in objects.values(): obj.hide_render = True
    copies = []
    for name, place, turn in spots:
        copy = objects[name].copy()
        copy.hide_render = False
        copy.matrix_world = to_blender @ Matrix.Translation(place) @ Matrix.Rotation(math.radians(turn), 4, 'Y') @ to_blender.inverted()
        bpy.context.scene.collection.objects.link(copy)
        copies.append(copy)
    bpy.context.view_layer.update()
    preview(path, angles=angles, pitch=pitch, size=size, zoom=zoom, objects=copies)
    for copy in copies: bpy.data.objects.remove(copy, do_unlink=True)


def house(level, at):
    spots, posts = [], set()

    def put(name, x, y, z, turn): spots.append(('%s_%d' % (name, level), (at + x, y, z), turn))

    def wall(name, x, y, z, turn):
        put(name, x, y, z, turn)
        for end in (-half, half):
            a = math.radians(turn)
            posts.add((round(x + math.cos(a) * end, 2), y, round(z - math.sin(a) * end, 2)))

    for x in (0, cell):
        for z in (0, cell):
            put('fundacao', x, 0, z, 0)
            put('piso', x, storey * 2, z, 0)
            if (x, z) != (cell, cell): put('piso', x, storey, z, 0)
    for floor in (0, 1):
        y = storey * floor
        wall('janela' if floor else 'batente', 0, y, -half, 0)
        if not floor: put('porta', -door_half, y, -half, 0)
        wall('parede' if floor else 'janela', cell, y, -half, 0)
        for x in (0, cell): wall('parede', x, y, cell + half, 0)
        for z in (0, cell):
            wall('parede', -half, y, z, 90)
            wall('janela' if (z > 0) == (floor > 0) else 'parede', cell + half, y, z, 90)
    put('escada', cell, 0, cell, 90)
    for x, y, z in posts: put('pilar', x, y, z, 0)
    return spots


if __name__ == '__main__':
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    reset()
    made = build_all()
    objects = {}
    for k in made:
        objects[k.name] = k.finish()
        print(k.name, 'triangulos', k.triangles)
    export('BASE/blindagem', list(objects.values()))
    folder = root + '/shots/blender/'
    if 'paredes' in args:
        row = [('parede_%d', 0), ('batente_%d', -3), ('janela_%d', -6)]
        spots = [(name % level, (x, (level - 2) * 3.6, 0), 0) for level in (2, 3) for name, x in row] + [('pilar_%d' % level, (x, (level - 2) * 3.6, 0), 0) for level in (2, 3) for x in (1.5, -1.5, -4.5, -7.5)]
        show(objects, spots, folder + 'paredes.png', (6, 40), 10, 1.2)
    if 'portas' in args: show(objects, [('porta_2', (0, 0, 0), 0), ('porta_3', (1.6, 0, 0), 0)], folder + 'portas.png', (12, 210), 8, 1.25)
    if 'pisos' in args:
        spots = [('piso_2', (0, 0, 0), 0), ('piso_3', (3.4, 0, 0), 0), ('fundacao_2', (0, 0, 3.4), 0), ('fundacao_3', (3.4, 0, 3.4), 0)]
        show(objects, spots, folder + 'pisos.png', (30,), 38, 1.15)
        show(objects, spots[:2], folder + 'tetos.png', (30,), -40, 1.1)
        show(objects, spots[2:], folder + 'fundacoes.png', (30,), 16, 1.3)
    if 'casas' in args: show(objects, house(2, 0) + house(3, 10), folder + 'casas.png', (22, 152), 16, 1.2, 1900)
    if 'escadas' in args: show(objects, [('escada_2', (0, 0, 0), 0), ('escada_3', (3.6, 0, 0), 0)], folder + 'escadas.png', (30, 150, 215), 18, 1.1)
