from DOM_kit import *

walnut, walnut_dark, walnut_light = rgb(98, 54, 32), rgb(52, 27, 17), rgb(142, 86, 50)
wine, gold, green = rgb(108, 22, 36), rgb(220, 168, 72), rgb(28, 66, 48)


def wood(p, way=0, base=walnut):
    q = p.copy()
    q[:, way] *= 0.06
    fine = grain(q, 110, 4)
    broad = grain(q, 22, 7)
    ring = 0.5 + 0.5 * np.sin(broad * 26 + q[:, (way + 1) % 3] * 30)
    out = mix(flat(p, base), walnut_dark, ramp(0.45, 0.8, fine) * 0.55 + ring * 0.25)
    return mix(out, walnut_light, ramp(0.7, 0.95, ring) * 0.3)


def metal(p, n, base=gold):
    return mix(flat(p, base), rgb(255, 238, 178), ramp(0.1, 0.9, n[:, 1] + 0.4 * n[:, 2]))


def leather(p, n, base=wine):
    out = flat(p, base) * (0.86 + 0.28 * grain(p, 170, 3))[:, None]
    return mix(out, base * 1.7, ramp(0.55, 1, n[:, 1]) * 0.16)


def panel(u, v, wide, tall, edge=0.03):
    d = np.maximum(np.abs(u) - wide, np.abs(v) - tall)
    return line(d, edge * 0.12, 0.4), ramp(0, -0.004, d)


def desk():
    pile = Pile()
    pile.block((0, 0.745, 0), (2.1, 0.07, 0.98), 'White', 'Rig', 0.022)
    pile.block((0, 0.695, 0), (2.0, 0.04, 0.9), 'White', 'Rig', 0.008)
    for s in (-1, 1):
        pile.block((s * 0.71, 0.37, 0), (0.56, 0.62, 0.84), 'White', 'Rig', 0.012)
        pile.block((s * 0.71, 0.04, 0), (0.6, 0.08, 0.88), 'White', 'Rig', 0.016)
        for x in (-0.3, 0.3):
            for z in (-0.43, 0.43): pile.tube([(s * 0.71 + x, 0.08, z), (s * 0.71 + x, 0.1, z), (s * 0.71 + x, 0.64, z), (s * 0.71 + x, 0.675, z)], [0.04, 0.03, 0.026, 0.042], 'White', 'Rig', 8)
        for k in range(3): pile.sphere((s * 0.71, 0.17 + k * 0.2, -0.432), (0.018, 0.018, 0.016), 'Gold', 'Rig', None, 4, 8)
    pile.block((0, 0.44, 0.3), (0.88, 0.48, 0.06), 'White', 'Rig', 0.01)
    shield = [(0, 0.02), (0.075, 0.055), (0.09, 0.14), (0.05, 0.2), (0, 0.225), (-0.05, 0.2), (-0.09, 0.14), (-0.075, 0.055)]
    pile.slab(shield, 0.03, 'Gold', 'Rig', None, (0, 0.33, 0.34), 0.18, 30)

    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        out = wood(p, 0)
        top = (n[:, 1] > 0.6) & (y > 0.77)
        inset = ramp(0.0, -0.003, np.maximum(np.abs(x) - 0.92, np.abs(z) - 0.36)) * top
        out = mix(out, leather(p, n, green), inset)
        edge = np.maximum(np.abs(x) - 0.9, np.abs(z) - 0.34)
        out = mix(out, gold, (line(edge, 0.004) + line(edge + 0.02, 0.0016)) * top)
        side = np.abs(np.abs(x) - 0.71)
        body = (y > 0.09) & (y < 0.68)
        rim, field = panel(side, y - 0.375, 0.2, 0.235)
        ahead = body & (z > 0.3) & (np.abs(x) > 0.44)
        out = mix(out, walnut_dark, rim * ahead)
        out = mix(out, wood(p, 1, rgb(128, 70, 38)), field * ahead * 0.85)
        for k in range(3):
            rim, field = panel(side, y - 0.17 - k * 0.2, 0.215, 0.082)
            behind = body & (z < -0.3) & (np.abs(x) > 0.44)
            out = mix(out, walnut_dark, rim * behind)
            out = mix(out, wood(p, 0, rgb(120, 66, 38)), field * behind * 0.7)
        rim, field = panel(x, y - 0.44, 0.38, 0.185)
        middle = (np.abs(x) < 0.44) & (z > 0.3)
        out = mix(out, walnut_dark, rim * middle)
        out = mix(out, wood(p, 0, rgb(132, 74, 40)), field * middle * 0.8)
        crest = (np.abs(x) < 0.095) & (z > 0.332) & (np.abs(y - 0.44) < 0.12)
        out[crest] = metal(p, n)[crest]
        letter = (np.abs(np.abs(x) - 0.03) < 0.007) | (np.abs(np.hypot(x, y - 0.45) - 0.05) < 0.006)
        out = mix(out, wine, letter * crest * (n[:, 2] > 0.7))
        knob = (z < -0.421) & (side < 0.02) & body
        out[knob] = metal(p, -n)[knob]
        return mix(out, gold, line(y - 0.712, 0.0035) * 0.9)
    return pile, tone


def clutter():
    pile = Pile()
    pile.tube([(-0.72, 0.78, 0.12), (-0.72, 0.795, 0.12), (-0.72, 0.805, 0.12), (-0.72, 0.99, 0.12), (-0.72, 1.0, 0.12)], [0.075, 0.075, 0.018, 0.014, 0.01], 'Gold', 'Rig', 12)
    pile.tube([(-0.92, 1.0, 0.12), (-0.915, 1.0, 0.12), (-0.525, 1.0, 0.12), (-0.52, 1.0, 0.12)], [(0.06, 0.05), (0.075, 0.062), (0.075, 0.062), (0.06, 0.05)], 'White', 'Rig', 12)
    pile.block((0.62, 0.815, 0.1), (0.2, 0.07, 0.16), 'White', 'Rig', 0.02, None, False, (0.7, 0.7))
    pile.tube([(0.49, 0.875, 0.1), (0.5, 0.89, 0.1), (0.56, 0.885, 0.1), (0.68, 0.885, 0.1), (0.74, 0.89, 0.1), (0.75, 0.875, 0.1)], [0.026, 0.032, 0.014, 0.014, 0.032, 0.026], 'White', 'Rig', 9)
    pile.tube([(0.36, 0.78, -0.2), (0.36, 0.785, -0.2), (0.36, 0.81, -0.2), (0.36, 0.811, -0.2)], [0.05, 0.062, 0.07, 0.055], 'White', 'Rig', 12)
    pile.tube([(0.33, 0.815, -0.2), (0.42, 0.835, -0.17)], [0.011, 0.012], 'White', 'Rig', 7)
    pile.block((-0.12, 0.788, -0.12), (0.34, 0.016, 0.24), 'White', 'Rig', 0.004, euler(0, 8))
    pile.block((-0.4, 0.8, -0.16), (0.2, 0.04, 0.26), 'White', 'Rig', 0.006, euler(0, -14))
    pile.tube([(0.86, 0.78, -0.18), (0.86, 0.79, -0.18), (0.86, 0.9, -0.18), (0.86, 0.95, -0.18), (0.86, 1.02, -0.18), (0.86, 1.035, -0.18)], [0.045, 0.05, 0.05, 0.018, 0.016, 0.02], 'White', 'Rig', 10)

    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        out = metal(p, n)
        shade = (x < -0.5) & (y > 0.93) & (np.abs(z - 0.12) < 0.2) & ~(np.hypot(x + 0.72, z - 0.12) < 0.016)
        out = np.where(shade[:, None], mix(flat(p, (30, 108, 70)), rgb(150, 230, 170), ramp(0.3, 1, n[:, 1]) * 0.5), out)
        phone = (x > 0.45) & (x < 0.78) & (z > -0.05)
        out = np.where(phone[:, None], mix(flat(p, (32, 26, 28)), gold, line(np.hypot(x - 0.62, z - 0.1) - 0.032, 0.007) * (n[:, 1] > 0.6)), out)
        tray = np.hypot(x - 0.37, z + 0.19) < 0.09
        out = np.where(tray[:, None], mix(flat(p, (190, 196, 204)), rgb(110, 62, 32), ramp(0.8115, 0.813, y)), out)
        paper = (np.abs(x + 0.12) < 0.24) & (z < 0.05) & (y < 0.8) & (x > -0.3)
        ink = (np.sin(z * 260) > 0.4) & (grain(p, 120, 2) > 0.35) & (n[:, 1] > 0.7) & (np.abs(x + 0.12) < 0.14)
        out = np.where(paper[:, None], mix(flat(p, (236, 226, 200)), rgb(60, 50, 60), ink * 0.7), out)
        book = (x < -0.28) & (z < 0.0) & (y < 0.83)
        out = np.where(book[:, None], np.where((np.abs(n[:, 1]) < 0.4)[:, None], flat(p, (230, 220, 190)), leather(p, n)), out)
        bottle = np.hypot(x - 0.86, z + 0.18) < 0.06
        glass = mix(flat(p, (134, 62, 22)), rgb(236, 210, 160), line(y - 0.85, 0.03, 0.1))
        return np.where(bottle[:, None], np.where((y > 1.0)[:, None], flat(p, (60, 20, 20)), glass), out)
    return pile, tone


def chair():
    pile = Pile()
    pile.block((0, 0.4, 0.02), (0.74, 0.18, 0.7), 'White', 'Rig', 0.05)
    c = Clay(0.016)
    c.box((0, 0.95, -0.36), (0.36, 0.52, 0.085), k=0.04, round=0.08)
    c.box((0, 0.5, 0.0), (0.31, 0.06, 0.33), k=0.004, round=0.05)
    for s in (-1, 1):
        c.box((s * 0.375, 0.56, -0.02), (0.065, 0.19, 0.34), k=0.03, round=0.05)
        c.cone((s * 0.385, 0.74, -0.32), (s * 0.385, 0.74, 0.28), 0.066, 0.07, k=0.02)
        c.cone((s * 0.36, 0.9, -0.33), (s * 0.35, 1.38, -0.33), 0.07, 0.075, k=0.04)
    pile.join(c.mesh(3400, 'White'))
    for s in (-1, 1):
        for z in (-0.3, 0.3): pile.tube([(s * 0.32, 0.32, z), (s * 0.33, 0.27, z), (s * 0.335, 0.1, z), (s * 0.33, 0.02, z), (s * 0.33, 0.0, z)], [0.045, 0.048, 0.026, 0.036, 0.026], 'White', 'Rig', 9)
    crest = [(-0.34, 1.44), (-0.2, 1.52), (-0.08, 1.54), (0, 1.6), (0.08, 1.54), (0.2, 1.52), (0.34, 1.44), (0.2, 1.42), (-0.2, 1.42)]
    pile.slab(crest, 0.07, 'White', 'Rig', None, (0, 0, -0.37), 0.1, 40)

    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        out = leather(p, n)
        u, v = (x / 0.15 + y / 0.17), (x / 0.15 - y / 0.17)
        du, dv = np.abs(u - np.round(u)), np.abs(v - np.round(v))
        back = (y > 0.66) & (y < 1.4) & (np.abs(x) < 0.27)
        out = mix(out, rgb(52, 8, 18), np.clip(line(du, 0.05, 0.9) + line(dv, 0.05, 0.9), 0, 1) * back * 0.75)
        out = mix(out, gold, ramp(0.075, 0.065, np.hypot(du, dv)) * back)
        nails = line(np.abs(x) - 0.385, 0.014, 0.3) * (np.sin(y * 150) > 0) * (z > 0.29) * (y > 0.42) * (y < 0.72)
        out = mix(out, gold, nails)
        frame = (y < 0.33) | ((y > 1.415) & (np.abs(z + 0.37) < 0.06) & (y > 1.43 - 0.0 * x))
        out = np.where(frame[:, None], mix(wood(p, 1), gold, line(y - 0.27, 0.008) + line(y - 1.5, 0.004) * 0), out)
        return mix(out, wood(p, 0), ramp(0.375, 0.37, y))
    keep = tone
    pile.points = pile.points * (1, 0.86, 1)
    return pile, lambda p, n: keep(p / (1, 0.86, 1), n)


def cane(kind):
    pile = Pile()
    if kind == 'bengala':
        pile.tube([(0, 0.075, 0), (0, 0.07, 0), (0, 0.0, 0), (0, -0.76, 0), (0, -0.765, 0), (0, -0.82, 0), (0, -0.825, 0)], [0.011, 0.0175, 0.0165, 0.0125, 0.0145, 0.0125, 0.008], 'White', 'Rig', 10)
        lift = 0.0
    elif kind == 'bainha':
        pile.tube([(0, 0.02, 0), (0, 0.018, 0), (0, -0.76, 0), (0, -0.765, 0), (0, -0.82, 0), (0, -0.825, 0)], [0.012, 0.0165, 0.0125, 0.0145, 0.0125, 0.008], 'White', 'Rig', 10)
        lift = None
    else:
        pile.tube([(0, -0.1, 0), (0, -0.095, 0), (0, 0.085, 0), (0, 0.09, 0)], [0.012, 0.0165, 0.0175, 0.012], 'White', 'Rig', 10)
        rows = [((0, 0.088, 0), 0.0125, 0.0045), ((0, 0.62, 0), 0.0095, 0.0036), ((0, 0.78, 0), 0.0065, 0.0028), ((0, 0.86, 0), 0.0008, 0.0006)]
        pile.tube([r[0] for r in rows], [(r[2], r[1]) for r in rows], 'White', 'Rig', 4, smooth=20)
        lift = -0.175
    if lift is not None:
        pile.tube([(0, 0.075 + lift, 0), (0, 0.082 + lift, 0), (0, 0.095 + lift, 0), (0, 0.1 + lift, 0)], [0.017, 0.022, 0.022, 0.015], 'Gold', 'Rig', 12)
        head = Clay(0.0045)
        c = np.array((0, 0.128 + lift, 0.0))
        head.ball(c, (0.0285, 0.033, 0.031), k=0.01)
        head.cone(c + (0, 0.002, 0.02), c + (0, -0.006, 0.054), 0.017, 0.0105, k=0.012)
        head.ball(c + (0.013, 0.012, 0.024), 0.0075, k=0.004, both=True, cut=True)
        head.cone(c + (0.018, 0.022, -0.008), c + (0.026, 0.05, -0.016), 0.0095, 0.003, k=0.008, both=True)
        pile.join(head.mesh(900, 'White'))

    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        out = wood(p, 1, rgb(46, 24, 18))
        shine = mix(flat(p, (176, 182, 192)), rgb(250, 252, 255), ramp(-0.2, 0.9, n[:, 1] + 0.6 * n[:, 2]))
        if lift is not None:
            c = np.array((0, 0.128 + lift, 0.0))
            silver = np.linalg.norm((p - c) / (1, 1, 1.4), axis=1) < 0.06
            silver &= y > 0.072 + lift
            eye = np.linalg.norm(p * (1, 1, 1) - c - np.stack([np.sign(x) * 0.012, x * 0 + 0.012, x * 0 + 0.024], axis=1), axis=1) < 0.0095
            fur_line = ramp(0.55, 0.75, grain(p * (1, 0.4, 0.4), 420, 5)) * 0.55
            head_tone = mix(shine, rgb(84, 90, 104), fur_line)
            head_tone[eye] = rgb(170, 20, 34)
            out = np.where(silver[:, None], head_tone, out)
        if kind == 'espada':
            blade = y > 0.0875
            out = np.where(blade[:, None], mix(shine, rgb(120, 128, 144), line(z, 0.0022, 0.8) * 0.8), out)
            out = mix(out, gold, line(y - 0.082, 0.006, 0.1))
        elif kind == 'bengala': out = mix(out, gold, line(y - 0.03, 0.004, 0.1))
        tip = y < -0.762
        return np.where(tip[:, None], shine, out)
    return pile, tone


def bomb():
    pile = Pile()
    pile.tube([(0, -0.062, 0), (0, -0.058, 0), (0, 0.045, 0), (0, 0.055, 0)], [0.024, 0.032, 0.032, 0.022], 'White', 'Rig', 12)
    pile.tube([(0, 0.05, 0), (0, 0.075, 0), (0, 0.08, 0)], [0.012, 0.012, 0.006], 'White', 'Rig', 8)
    pile.block((0.02, 0.05, 0), (0.01, 0.075, 0.014), 'White', 'Rig', 0.002, euler(0, 0, 12))

    def tone(p, n):
        out = mix(flat(p, (74, 82, 78)), rgb(214, 210, 196), line(p[:, 1] - 0.0, 0.016, 0.1))
        out = mix(out, wine, line(p[:, 1] - 0.0, 0.006, 0.1))
        return np.where((p[:, 1] > 0.056)[:, None], metal(p, n), out)
    return pile, tone


def key():
    pile = Pile()
    pile.tube([(0, -0.09, 0), (0, -0.085, 0), (0, 0.045, 0), (0, 0.05, 0)], [0.006, 0.0088, 0.0088, 0.006], 'Gold', 'Rig', 10)
    for y in (0.036, 0.022, -0.052): pile.tube([(0, y - 0.004, 0), (0, y - 0.003, 0), (0, y + 0.003, 0), (0, y + 0.004, 0)], [0.009, 0.0135, 0.0135, 0.009], 'Gold', 'Rig', 10)
    for a in range(3):
        t = math.tau * a / 3 + math.pi / 2
        c = np.array((math.cos(t) * 0.021, 0.082 + math.sin(t) * 0.021, 0))
        ring = [c + (math.cos(b) * 0.0195, math.sin(b) * 0.0195, 0) for b in np.linspace(0, math.tau, 13)]
        pile.tube(ring, [0.0062] * 13, 'Gold', 'Rig', 7, caps=False)
    pile.sphere((0, 0.082, 0), (0.012, 0.012, 0.0095), 'Red', 'Rig', None, 6, 10)
    pile.block((0.021, -0.078, 0), (0.03, 0.012, 0.007), 'Gold', 'Rig', 0.0015)
    pile.block((0.018, -0.06, 0), (0.024, 0.011, 0.007), 'Gold', 'Rig', 0.0015)
    pile.block((0.031, -0.069, 0), (0.008, 0.014, 0.007), 'Gold', 'Rig', 0.0015)

    def tone(p, n):
        out = mix(metal(p, n), rgb(150, 98, 34), ramp(0.55, 0.8, grain(p, 240, 3)) * 0.35)
        return mix(out, rgb(178, 18, 40), ramp(0.0135, 0.0125, np.hypot(p[:, 0], p[:, 1] - 0.082)))
    return pile, tone


if __name__ == '__main__':
    reset()
    s = Studio('dom_moveis')
    s.add('Mesa', *desk(), density=0.55, group=0, shade=0.3)
    s.add('Tralha', *clutter(), density=1.0, group=1, shade=0.5)
    s.add('Poltrona', *chair(), density=0.6, group=2)
    s.add('Bengala', *cane('bengala'), density=1.4, group=3)
    s.add('Bainha', *cane('bainha'), density=1.0, group=4)
    s.add('Espada', *cane('espada'), density=1.6, group=5)
    s.add('Granada', *bomb(), density=1.4, group=6)
    s.add('Chave', *key(), density=2.0, group=7)
    s.paint(1024 if 'rapido' in sys.argv else 2048)
    s.write()
    shots = root.replace('\\', '/') + '/shots/m/'
    made = s.stage(move={'Poltrona': (0, 0, -1.15), 'Bengala': (1.5, 0.9, 0), 'Bainha': (1.65, 0.9, 0), 'Espada': (1.8, 0.4, 0), 'Granada': (2.0, 0.5, 0), 'Chave': (2.2, 0.5, 0)})
    preview(shots + 'moveis.png', (25, 205), 22, 1000, None, 1.15)
    cut = [o for o in made if o.name.startswith(('Beng', 'Bain', 'Esp', 'Gran', 'Chav'))]
    preview(shots + 'bengala.png', (30,), 10, 900, cut)
