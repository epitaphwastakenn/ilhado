from TRAJE_kit import *

view_elbow = unit((0.16, -0.26, -1.0))
view_wrist = np.array((0.006, -0.008, -0.036))
view_distances = (0.012, 0.04, 0.085, 0.16, 0.27, 0.38, 0.44)
view_sizes = np.array([(0.0291, 0.0281), (0.0297, 0.0282), (0.034, 0.031), (0.0365, 0.034), (0.0385, 0.036), (0.04, 0.0375), (0.0385, 0.036)])
shrink = 0.514
arm_end = 0.787


def view_spot(side, distance, angle, lift):
    m = np.array((side, 1, 1))
    along = view_elbow * m
    w, d = (float(np.interp(distance, view_distances, view_sizes[:, k])) for k in range(2))
    outer = unit(np.array((0, 1.0, 0)) - along * along[1])
    across = np.cross(along, outer)
    c, s = math.cos(angle), math.sin(angle)
    r = (abs(s / w) ** 2.3 + abs(c / d) ** 2.3) ** (-1 / 2.3)
    return view_wrist * m + along * distance + (outer * c + across * s) * (r + lift)


def convert(p, side):
    c, _, w, d, _ = arm_station(side, arm_row(p[1]))
    x, z = p[0] - c[0], p[2] - c[2]
    size = math.hypot(x, z)
    r = (abs(x / w) ** 2.2 + abs(z / d) ** 2.2) ** (-1 / 2.2) * size if size > 1e-6 else 0
    angle = math.atan2(-side * z, side * x)
    up = p[1] - arm_end
    distance = up * shrink if up < 0.2 else 0.2 * shrink + (up - 0.2) * 1.3
    return view_spot(side, max(0.002, distance), angle, (size - r) * shrink)


def sleeve(t, side, slot, lift, high=1.13):
    names = [bone[n + tag(side)] for n in ('Arm', 'Forearm', 'Hand')]
    out = Traje()
    out.crease = t.crease
    moved = {}
    for a, b, c, s in t.faces:
        keep = True
        for k in (a, b, c):
            p = t.points[k]
            if p[0] * side < 0.15 or not 0.765 < p[1] < high or t.skins[k][names].sum() < 0.97: keep = False
        if not keep: continue
        for k in (a, b, c):
            if k not in moved: moved[k] = out.add(convert(t.points[k], side), 'Rig')
        out.faces.append((moved[a], moved[b], moved[c], s))
    before = None
    axis = view_elbow * (side, 1, 1)
    reach = min(0.29, max((out.points[k] - view_wrist * (side, 1, 1)) @ axis for k in moved.values()))
    for distance, grow in ((reach - 0.014, 0.9), (reach + 0.02, 1), (0.34, 1), (0.4, 1), (0.455, 1)):
        ring = [out.add(view_spot(side, distance, math.tau * k / 14, lift * shrink * grow + 0.002), 'Rig') for k in range(14)]
        if before: out.bridge(before, ring, slot)
        before = ring
    mesh = out.finish()
    mesh['w'] = np.tile(one('Rig'), (len(mesh['p']), 1))
    return mesh
