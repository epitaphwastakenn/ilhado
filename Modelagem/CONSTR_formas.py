import math
import sys
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import reset, export, root
import BASE_blindagem
from BASE_kit import Side, spread, border, inset
from BASE_blindagem import kit, faces, girder, braced, lames, rib, medal, show, build_all, body, low, high, steel, steel_dark, strap, iron, armor, armor_dark, armor_light, brass, brass_dark

rise, parapet, tall_top = 1.6, 1.16, 1.565
long_body = math.sqrt(2) * 1.5 - 0.15
edge = 1.496
diagonal = math.sqrt(0.5)
slope = math.atan2(rise, 3.0)
slope_half = math.hypot(rise, 3.0) / 2


def half_two(short, body=body, mark='', drop=0.0):
    k = kit(('mureta' if short else 'meiaparede') + mark + '_2')
    k.matrix = k.matrix @ Matrix.Translation((0, -drop, 0))
    bottom = 0.13
    top = parapet - 0.12 if short else tall_top - 0.13
    k.box((0, (low + top + 0.05) / 2, 0), (body * 2 + 0.104, top + 0.011 - low, 0.24), iron)
    for side in faces(k):
        braced(side, -body, 0, bottom, top, True, 1, 1)
        braced(side, 0, body, bottom, top, True, 1, 1)
        side.plate(-0.08, 0.08, bottom, top, 0.12, 0.19, 0.014, steel_dark)
        for v in spread(bottom + 0.12, top - 0.12, 0.3): side.bolt(0, v, 0.19, steel, 0.03, 0.016)
    girder(k, -body, body, low, bottom, 0.176, steel_dark)
    girder(k, -body, body, top, parapet if short else tall_top, 0.21 if short else 0.178, steel_dark)
    for side in faces(k):
        for u in spread(-body + 0.12, body - 0.12, 0.4):
            side.rivet(u, (low + bottom) / 2, 0.176, steel, 0.028, 0.018)
            side.rivet(u, (top + (parapet if short else tall_top)) / 2, 0.21 if short else 0.178, steel, 0.028, 0.018)
    return k


def half_three(short, body=body, mark='', drop=0.0):
    k = kit(('mureta' if short else 'meiaparede') + mark + '_3')
    k.matrix = k.matrix @ Matrix.Translation((0, -drop, 0))
    bottom = 0.16
    top = parapet - 0.15 if short else tall_top - 0.16
    k.box((0, (low + top + 0.05) / 2, 0), (body * 2 + 0.104, top + 0.011 - low, 0.224), iron)
    for side in faces(k):
        lames(side, -body, body, bottom, top, 2)
        for u in (-0.84, 0, 0.84) if body < 1.5 else (-1.5, -0.74, 0, 0.74, 1.5): rib(side, u, bottom, top, 0.2, 2)
    girder(k, -body, body, low, bottom, 0.186, armor_dark, 0.034)
    girder(k, -body, body, top, parapet if short else tall_top, 0.216 if short else 0.188, armor_dark, 0.034)
    for side in faces(k):
        side.plate(-body + 0.03, body - 0.03, 0.04, 0.084, 0.18, 0.194, 0.008, brass_dark)
        middle = (top + (parapet if short else tall_top)) / 2
        side.plate(-body + 0.03, body - 0.03, middle - 0.022, middle + 0.022, 0.18, 0.224 if short else 0.196, 0.008, brass_dark)
    return k


four = (((1, 0, 0), (0, 0, 1)), ((1, 0, 0), (0, 0, -1)), ((0, 0, 1), (1, 0, 0)), ((0, 0, 1), (-1, 0, 0)))


def half_post_two(short):
    k = kit('pilarbaixo_2' if short else 'pilarmeio_2')
    bottom, top = -0.03, 1.18 if short else 1.57
    k.box((0, (bottom + top) / 2, 0), (0.33, top - bottom, 0.33), strap, 0.03)
    bands = ((0.11, 0.26),) if short else ((0.11, 0.26), (1.45, 0.22))
    for v, h in bands:
        k.box((0, v, 0), (0.392, h, 0.392), steel_dark, 0.022)
        for axis, out in four:
            side = Side(k, axis, (0, 1, 0), out, (0, v, 0))
            for u in (-0.11, 0.11): side.bolt(u, 0, 0.196, steel, 0.032, 0.014)
    if short:
        k.box((0, 1.17, 0), (0.45, 0.1, 0.45), steel_dark, 0.024)
        Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0), (0, 1.22, 0)).bolt(0, 0, 0.0, steel, 0.09, 0.02)
    for axis, out in four: Side(k, axis, (0, 1, 0), out).plate(-0.095, 0.095, 0.27, 1.08 if short else 1.31, 0.16, 0.18, 0.012, steel)
    return k


def half_post_three(short):
    k = kit('pilarbaixo_3' if short else 'pilarmeio_3')
    bottom, top = -0.03, 1.2 if short else 1.57

    def ring(r, cut, y):
        return [(-r + cut, y, -r), (r - cut, y, -r), (r, y, -r + cut), (r, y, r - cut), (r - cut, y, r), (-r + cut, y, r), (-r, y, r - cut), (-r, y, -r + cut)]

    head = 0.24 if short else 0.206
    k.hull([ring(0.2, 0.05, bottom), ring(0.206, 0.06, bottom + 0.03), ring(0.206, 0.06, 0.24), ring(0.17, 0.06, 0.3), ring(0.17, 0.06, top - 0.24), ring(head, 0.06, top - 0.17), ring(head, 0.06, top - 0.03), ring(head - 0.012, 0.05, top)], armor_dark)
    for y in (0.33, top - 0.31): k.hull([ring(0.182, 0.064, y), ring(0.182, 0.064, y + 0.045)], brass_dark)
    for axis, out in four:
        side = Side(k, axis, (0, 1, 0), out)
        side.octagon(-0.09, 0.09, 0.44, top - 0.38, 0.035, 0.165, 0.19, 0.014, armor)
        for v, d in ((0.12, 0.206), (top - 0.1, head)): side.bolt(0, v, d, brass_dark, 0.036, 0.018, brass)
    if short: Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0), (0, top, 0)).octagon(-0.13, 0.13, -0.13, 0.13, 0.06, -0.01, 0.016, 0.01, brass_dark, brass)
    return k


def long_two():
    k = kit('paredediagonal_2')
    down, up = low - 0.015, high - 0.015
    bottom, top = 0.19, 2.95
    k.box((0, (down + up) / 2, 0), (long_body * 2 + 0.1, up - down - 0.02, 0.24), iron)
    for side in faces(k):
        for s in (-1, 1): braced(side, min(0, s * long_body), max(0, s * long_body), bottom, top, True, 1, 2)
        side.plate(-0.09, 0.09, bottom, top, 0.12, 0.192, 0.014, steel_dark)
        for v in spread(bottom + 0.16, top - 0.16, 0.4): side.bolt(0, v, 0.192, steel, 0.032, 0.016)
    for v0, v1 in ((down, bottom), (top, up)):
        girder(k, -long_body, long_body, v0, v1, 0.176, steel_dark)
        for side in faces(k):
            for u in spread(-long_body + 0.12, long_body - 0.12, 0.4): side.rivet(u, (v0 + v1) / 2, 0.176, steel, 0.03, 0.018)
    return k


def long_three():
    k = kit('paredediagonal_3')
    down, up = low - 0.015, high - 0.015
    bottom, top = 0.24, 2.9
    k.box((0, (down + up) / 2, 0), (long_body * 2 + 0.1, up - down - 0.02, 0.224), iron)
    for side in faces(k):
        lames(side, -long_body, long_body, bottom, top, 4)
        for u in (-1.5, -0.74, 0.74, 1.5): rib(side, u, bottom, top, 0.2, 4)
        medal(side, 0, (bottom + top) / 2, 0.27, 0.32)
    caps(k, bottom, top)
    for v0, v1 in ((down, bottom), (top, up)):
        girder(k, -long_body, long_body, v0, v1, 0.186, armor_dark, 0.034)
        for side in faces(k): side.plate(-long_body + 0.03, long_body - 0.03, (v0 + v1) / 2 - 0.022, (v0 + v1) / 2 + 0.022, 0.18, 0.194, 0.008, brass_dark)
    return k


def caps(k, bottom, top):
    for side in faces(k):
        for s in (-1, 1): side.plate(min(s * (long_body - 0.07), s * long_body), max(s * (long_body - 0.07), s * long_body), bottom, top, 0.1, 0.183, 0.016, armor_dark)
    return k


def wide(make, kind, name):
    saved = {key: getattr(BASE_blindagem, key) for key in ('body', 'tongue', 'low', 'high')}
    BASE_blindagem.body, BASE_blindagem.tongue = long_body, long_body + 0.052
    BASE_blindagem.low, BASE_blindagem.high = low - 0.015, high - 0.015
    k = make(kind)
    k.name = name
    for key, value in saved.items(): setattr(BASE_blindagem, key, value)
    return k


def long_openings():
    made = []
    for kind, name in (('doorway', 'batentediagonal'), ('window', 'janeladiagonal')):
        made += [wide(BASE_blindagem.wall_two, kind, name + '_2'), caps(wide(BASE_blindagem.wall_three, kind, name + '_3'), 0.24, 2.9)]
    for short in (True, False): made += [half_two(short, long_body, 'diagonal', 0.015), caps(half_three(short, long_body, 'diagonal', 0.015), 0.16, (parapet - 0.15) if short else (tall_top - 0.16))]
    return made


def beam(k, plan, y0, y1, color, bevel):
    small = inset(plan, bevel)
    k.hull([[(x, y0, z) for x, z in small], [(x, y0 + bevel, z) for x, z in plan], [(x, y1 - bevel, z) for x, z in plan], [(x, y1, z) for x, z in small]], color)


def core(k, y0, y1, gap):
    far = 1.5 - gap * (1 + math.sqrt(2))
    near = 1.5 - gap
    plan = [(-near, -near), (far, -near), (-near, far)]
    k.hull([[(x, y0, z) for x, z in plan], [(x, y1, z) for x, z in plan]], iron)


def tri_rim(k, y0, y1, thick, color, bevel):
    t = thick * math.sqrt(2)
    beam(k, [(-edge, -edge), (edge - 0.01, -edge), (edge - 0.01 - thick, -edge + thick), (-edge, -edge + thick)], y0, y1, color, bevel)
    beam(k, [(-edge, -edge + thick), (-edge + thick, -edge + thick), (-edge + thick, edge - 0.01 - thick), (-edge, edge - 0.01)], y0 + 0.001, y1 - 0.001, color, bevel)
    beam(k, [(edge, -edge), (-edge, edge), (-edge, edge - t), (edge - t, -edge)], y0 + 0.002, y1 - 0.002, color, bevel)


def tri(near, far):
    return [(-near, -near), (far, -near), (-near, far)]


def top_two(k):
    side = Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0))
    side.plate(-1.482, -0.018, -1.482, -0.018, -0.06, 0.0, 0.012, 'MetalLight')
    span = 1.482 - 0.018 - 0.036
    pieces = [[(0.018, -1.482), (0.018 + span, -1.482), (0.018, -1.482 + span)], [(-1.482, 0.018), (-1.482 + span, 0.018), (-1.482, 0.018 + span)]]
    for piece in pieces: side.polygon(piece, -0.06, 0.0, 0.012, 'MetalLight')
    step = 1.464 / 4
    for i in range(8):
        for j in range(8):
            u = -1.482 + step * (i + 0.5) + (0.036 if i > 3 else 0)
            v = -1.482 + step * (j + 0.5) + (0.036 if j > 3 else 0)
            if u + v > -0.2: continue
            turn = 1 if (i + j) % 2 == 0 else -1
            reach = 0.085
            side.bar((u - reach, v - reach * turn), (u + reach, v + reach * turn), 0.05, -0.004, 0.007, 0.006, steel)
    for u, v in ((-1.41, -1.41), (-0.09, -1.41), (-1.41, -0.09), (-0.09, -0.09), (0.09, -1.41), (-1.41, 0.09), (1.25, -1.41), (-1.41, 1.25), (0.09, -0.25), (-0.25, 0.09)): side.rivet(u, v, 0.0, steel_dark, 0.03, 0.012)


def top_three(k):
    side = Side(k, (1, 0, 0), (0, 0, 1), (0, 1, 0))
    near, far = 1.482, 1.482 - 0.036
    side.plate(-near, 0.5, -near, -near + 0.13, -0.06, 0.0, 0.014, armor_dark)
    side.plate(-near, -near + 0.13, -near + 0.15, 0.5, -0.06, 0.0, 0.014, armor_dark)
    side.polygon([(0.52, -near), (far, -near), (0.86, -0.86 - 0.036), (0.52, -near + 0.4)], -0.06, 0.0, 0.014, armor_dark)
    side.polygon([(-near, 0.52), (-near + 0.4, 0.52), (-0.86 - 0.036, 0.86), (-near, far)], -0.06, 0.0, 0.014, armor_dark)
    side.polygon([(-1.33, -1.33), (0.5, -1.33), (0.5, -1.06), (0.82, -0.86), (-0.86, 0.82), (-1.06, 0.5), (-1.33, 0.5)], -0.06, -0.001, 0.018, armor)
    side.polygon(tri(1.12, 0.62), -0.004, 0.005, 0.004, brass_dark)
    side.polygon(tri(1.08, 0.53), -0.004, 0.011, 0.006, armor_light, armor)
    for u, v in ((-1.4, -1.4), (0.68, -1.35), (-1.35, 0.68)): side.bolt(u, v, 0.0, brass, 0.045, 0.012, brass)


def tri_floor(level):
    k = kit('pisodiagonal_%d' % level)
    core(k, -0.168, -0.044, 0.042)
    under = Side(k, (1, 0, 0), (0, 0, 1), (0, -1, 0))
    if level == 2:
        top_two(k)
        tri_rim(k, -0.184, -0.056, 0.06, steel_dark, 0.014)
        under.polygon([(-1.42, -1.42), (-0.55, -1.42), (-0.55, 0.32), (-1.42, 1.19)], 0.17, 0.2, 0.012, steel)
        under.polygon([(-0.43, -1.42), (0.4, -1.42), (0.4, -0.63), (-0.43, 0.2)], 0.17, 0.2, 0.012, steel)
        under.polygon([(0.52, -1.42), (1.19, -1.42), (0.52, -0.75)], 0.17, 0.2, 0.012, steel)
        for x, end in ((-0.49, 0.3), (0.46, -0.65)):
            middle, length = (-1.43 + end) / 2, end + 1.43
            k.box((x, -0.255, middle), (0.05, 0.13, length), strap)
            k.box((x, -0.325, middle), (0.17, 0.034, length), strap, 0.01)
            for z in (-1.2, end - 0.23): under.bolt(x, z, 0.342, steel, 0.03, 0.012)
        return k
    top_three(k)
    tri_rim(k, -0.184, -0.056, 0.07, armor_dark, 0.018)
    under.polygon(tri(1.24, 0.72), 0.17, 0.215, 0.03, armor)
    under.polygon(tri(1.06, 0.3), 0.21, 0.236, 0.016, armor_light, armor)
    beam(k, [(-1.49, -1.49), (1.2, -1.49), (1.0, -1.29), (-1.49, -1.29)], -0.315, -0.19, armor_dark, 0.024)
    beam(k, [(-1.49, -1.29), (-1.29, -1.29), (-1.29, 1.0), (-1.49, 1.2)], -0.314, -0.19, armor_dark, 0.024)
    beam(k, [(1.15, -1.29), (-1.29, 1.15), (-1.29, 0.87), (0.87, -1.29)], -0.313, -0.19, armor_dark, 0.024)
    for x, z in ((-1.39, -1.39), (0.85, -1.39), (-1.39, 0.85)): under.bolt(x, z, 0.315, brass, 0.036, 0.014, brass)
    return k


def tri_sides(k):
    yield Side(k, (-1, 0, 0), (0, 1, 0), (0, 0, -1)), 1.5, (-1.38, 1.46)
    yield Side(k, (0, 0, 1), (0, 1, 0), (-1, 0, 0)), 1.5, (-1.46, 1.38)
    yield Side(k, (diagonal, 0, -diagonal), (0, 1, 0), (diagonal, 0, diagonal)), 0.0, (-2.02, 2.02)


def tri_foundation(level):
    k = kit('fundacaodiagonal_%d' % level)
    core(k, -0.59, -0.03, 0.05)
    if level == 2: top_two(k)
    else: top_three(k)
    if level == 2:
        tri_rim(k, -0.14, -0.018, 0.08, steel_dark, 0.014)
        tri_rim(k, -0.598, -0.47, 0.08, steel_dark, 0.014)
    else:
        tri_rim(k, -0.135, -0.018, 0.1, armor_dark, 0.02)
        tri_rim(k, -0.598, -0.505, 0.1, armor_dark, 0.02)
    for side, out, (u0, u1) in tri_sides(k):
        count = 4 if out == 0 else 3
        width = (u1 - u0) / count
        for i in range(count):
            a, b = u0 + width * i + 0.03, u0 + width * (i + 1) - 0.03
            if level == 2:
                side.plate(a, b, -0.475, -0.135, out - 0.07, out - 0.022, 0.012, steel)
                side.rivets(border(a + 0.065, b - 0.065, -0.415, -0.195, 0.42), out - 0.022, strap, 0.022, 0.012)
            else:
                inside = side.at((a + b) / 2, -0.3, out - 0.2)
                profile = [(-0.51, out - 0.1), (-0.495, out - 0.042), (-0.42, out - 0.024), (-0.15, out - 0.08), (-0.13, out - 0.1)]
                for j in range(len(profile) - 1):
                    (v2, d2), (v3, d3) = profile[j], profile[j + 1]
                    k.face([side.at(a, v2, d2), side.at(b, v2, d2), side.at(b, v3, d3), side.at(a, v3, d3)], armor_light if j == 1 else armor, inside)
                for u in (a, b): k.face([side.at(u, v, d) for v, d in profile], armor, inside)
            if i == 0: continue
            u = u0 + width * i
            if level == 2: side.plate(u - 0.06, u + 0.06, -0.49, -0.12, out - 0.08, out - 0.008, 0.014, strap)
            else:
                side.plate(u - 0.08, u + 0.08, -0.53, -0.11, out - 0.1, out - 0.012, 0.018, armor_dark)
                side.bolt(u, -0.31, out - 0.016, brass, 0.036, 0.0125, brass)
    return k


def height_at(z):
    return (z + 1.5) * rise / 3


def ramp(level):
    k = kit('rampa_%d' % level)
    plate, trim, dark = (steel, steel_dark, strap) if level == 2 else (armor, armor_dark, brass_dark)
    ring = [(-0.092, -1.45), (height_at(-1.45) - 0.05, -1.45), (height_at(1.43) - 0.05, 1.43), (-0.092, 1.43)]
    k.hull([[(x, y, z) for y, z in ring] for x in (-1.45, 1.45)], iron)
    up = (0, math.sin(slope), math.cos(slope))
    top = Side(k, (1, 0, 0), up, (0, math.cos(slope), -math.sin(slope)), (0, rise / 2, 0))
    start, end = -slope_half + 0.03, slope_half - 0.004
    if level == 2:
        for s in (-1, 1):
            for v0, v1 in ((start, -0.01), (0.01, end)):
                a, b = (0.01, 1.5) if s > 0 else (-1.5, -0.01)
                top.plate(a, b, v0, v1, -0.05, 0.0, 0.01, 'MetalLight')
                for v in spread(v0 + 0.2, v1 - 0.2, 0.26): top.bar((a + 0.19, v), (b - 0.19, v), 0.05, -0.004, 0.02, 0.008, steel_dark)
                top.rivets([(u, v) for u in (a + 0.08, b - 0.08) for v in spread(v0 + 0.1, v1 - 0.1, 0.4)], 0.0, strap, 0.026, 0.012)
    else:
        for s in (-1, 1):
            top.plate(min(s * 1.5, s * 1.27), max(s * 1.5, s * 1.27), start, end, -0.05, 0.0, 0.014, armor_dark)
            for v in spread(start + 0.25, end - 0.25, 0.6): top.bolt(s * 1.385, v, 0.0, brass, 0.034, 0.012, brass)
        count = 7
        step = (end - start) / count
        for i in range(count):
            a, b = start + step * i + 0.008, start + step * (i + 1) - 0.008
            top.plate(-1.255, 1.255, a, b, -0.05, 0.002, 0.016, armor_light if i % 2 else armor)
            top.bar((-0.95, (a + b) / 2), (0.95, (a + b) / 2), 0.05, -0.004, 0.018, 0.008, brass_dark if i % 2 == 0 else armor_dark)
    for s in (-1, 1):
        side = Side(k, (0, 0, 1), (0, 1, 0), (s, 0, 0))
        side.polygon([(-1.462, 0.003), (1.485, height_at(1.485) - 0.018), (1.485, height_at(1.485) - 0.2), (-1.12, 0.002)], 1.43, 1.488, 0.01, trim)
        side.polygon([(-1.2, 0.002), (1.483, 0.002), (1.483, 0.11), (-0.98, 0.11)], 1.43, 1.4835, 0.012, trim)
        for a, b in ((-0.78, 0.33), (0.45, 1.46)):
            outline = [(a, 0.12), (b, 0.12), (b, height_at(b) - 0.21), (a, height_at(a) - 0.21)]
            side.polygon(outline, 1.44, 1.468, 0.012, plate)
            if level == 2: side.rivets([(a + (0.3 if a < 0 else 0.07), 0.185), (b - 0.07, 0.185), (b - 0.07, height_at(b) - 0.32)], 1.468, strap, 0.022, 0.012)
        side.plate(0.32, 0.46, 0.1, height_at(0.32) - 0.17, 1.44, 1.48, 0.012, dark if level == 2 else armor_dark)
        for z in spread(-1.2, 1.35, 0.42):
            v = height_at(z) - 0.1
            if level == 2: side.rivet(z, v, 1.488, steel, 0.026, 0.014)
            else: side.bolt(z, v, 1.488, brass, 0.028, 0.012, brass)
    back = Side(k, (1, 0, 0), (0, 1, 0), (0, 0, 1))
    if level == 2:
        for s in (-1, 1): braced(Side(k, (1, 0, 0), (0, 1, 0), (0, 0, 1), (0, 0, 1.296)), min(0, s * 1.36), max(0, s * 1.36), 0.1, 1.4, True, 1, 1)
    else: lames(Side(k, (1, 0, 0), (0, 1, 0), (0, 0, 1), (0, 0, 1.302)), -1.36, 1.36, 0.1, 1.4, 2)
    back.plate(-1.486, 1.486, 0.002, 0.1, 1.42, 1.4865, 0.014, trim)
    back.plate(-1.494, 1.494, 1.39, 1.545, 1.42, 1.503, 0.01, trim)
    for s in (-1, 1): back.plate(min(s * 1.4865, s * 1.34), max(s * 1.4865, s * 1.34), -0.03, 1.41, 1.41, 1.502, 0.004, trim)
    if level == 3: back.plate(-1.3, 1.3, 1.446, 1.49, 1.44, 1.509, 0.004, brass_dark)
    under = Side(k, (1, 0, 0), (0, 0, 1), (0, -1, 0))
    for s in (-1, 1): under.plate(min(s * 0.01, s * 1.44), max(s * 0.01, s * 1.44), -1.44, 1.44, 0.07, 0.1, 0.012, plate)
    for x in (-0.75, 0.75):
        k.box((x, -0.13, 0), (0.16, 0.07, 2.86), trim, 0.012)
        for z in (-1.2, 0, 1.2): under.bolt(x, z, 0.163, steel if level == 2 else brass, 0.03, 0.008)
    return k


def build():
    made = []
    for short in (True, False): made += [half_two(short), half_three(short), half_post_two(short), half_post_three(short)]
    return made + [long_two(), long_three()] + long_openings() + [tri_floor(2), tri_floor(3), tri_foundation(2), tri_foundation(3), ramp(2), ramp(3)]


if __name__ == '__main__':
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    reset()
    objects = {}
    for k in build():
        objects[k.name] = k.finish()
        print(k.name, 'triangulos', k.triangles)
    export('CONSTR/formas', list(objects.values()))
    for k in build_all():
        if k.name not in objects: objects[k.name] = k.finish()
    folder = root + '/shots/blender/'

    def pair(name, spacing=0): return [('%s_%d' % (name, level), ((level - 2) * -spacing, 0, 0), 0) for level in (2, 3)]

    if 'muros' in args:
        spots = []
        for level in (2, 3):
            z = (level - 2) * 2.4
            spots += [('mureta_%d' % level, (0, 0, z), 0), ('pilarbaixo_%d' % level, (1.5, 0, z), 0), ('pilarbaixo_%d' % level, (-1.5, 0, z), 0), ('meiaparede_%d' % level, (-3.6, 0, z), 0), ('meiaparede_%d' % level, (-3.6, 1.6, z), 0), ('pilarmeio_%d' % level, (-2.1, 0, z), 0), ('pilarmeio_%d' % level, (-5.1, 0, z), 0), ('pilarmeio_%d' % level, (-5.1, 1.6, z), 0), ('paredediagonal_%d' % level, (-8.2, 0, z), 0), ('pilar_%d' % level, (-10.32, 0, z), 0)]
        show(objects, spots, folder + 'muros.png', (16, 196), 14, 1.25, 1700)
    if 'vaos' in args:
        for level in (2, 3):
            spots = []
            for i, name in enumerate(('batentediagonal', 'janeladiagonal')):
                x = i * -4.75
                spots += [('%s_%d' % (name, level), (x, 0, 0), 0), ('pilar_%d' % level, (x + 2.121, 0, 0), 45), ('pilar_%d' % level, (x - 2.121, 0, 0), 45)]
            spots += [('porta_%d' % level, (-0.6, 0, 0), 0)]
            for i, name in enumerate(('muretadiagonal', 'meiaparedediagonal')):
                post = 'pilarbaixo' if i == 0 else 'pilarmeio'
                spots += [('%s_%d' % (name, level), (i * -4.75, 0, 3), 0), ('%s_%d' % (post, level), (i * -4.75 + 2.121, 0, 3), 45), ('%s_%d' % (post, level), (i * -4.75 - 2.121, 0, 3), 45)]
            show(objects, spots, folder + 'vaos%d.png' % level, (16, 196), 22, 1.15, 1700)
    if 'pisos' in args:
        spots = []
        for level in (2, 3):
            x = (level - 2) * -4.4
            spots += [('pisodiagonal_%d' % level, (x, 0, 0), 0), ('pisodiagonal_%d' % level, (x - 0.12, 0, 0.12), 180), ('fundacaodiagonal_%d' % level, (x, 0, 4.4), 0), ('piso_%d' % level, (x, 0, -3.1), 0)]
        show(objects, spots, folder + 'pisos.png', (30, 210), 40, 1.15, 1700)
        show(objects, [spot for spot in spots if not spot[0].startswith('fundacao')], folder + 'tetos.png', (30,), -40, 1.1, 1700)
        show(objects, [spot for spot in spots if spot[0].startswith('fundacao')], folder + 'fundacoes.png', (30, 130, 210, 300), 14, 1.2, 1700)
    if 'rampas' in args: show(objects, [('rampa_2', (0, 0, 0), 0), ('rampa_3', (-4, 0, 0), 0)], folder + 'rampas.png', (35, 145, 215, 325), 18, 1.15, 1700)
    if 'rampasbaixo' in args: show(objects, [('rampa_2', (0, 0, 0), 0), ('rampa_3', (-4, 0, 0), 0)], folder + 'rampasbaixo.png', (35, 215), -30, 1.15, 1700)
