import math, random
from mathutils import Matrix, Vector
from ilhado_blender import export, preview, reset
from TESOURO_ilha import Peca, shots, spin, tau


def pacote():
    reset()
    p = Peca('pacote')
    w, d, h = 0.36, 0.26, 0.17
    rng = random.Random(4)
    p.box((0, 0, h / 2), (w, d, h), 'ClothKhaki', 0.014)
    for s in (-1, 1):
        x = s * (w / 2 + 0.0015)
        p.box((s * (w / 2 + 0.001), 0, h * 0.27), (0.007, d * 0.62, h * 0.4), 'ClothBrown', 0.003)
        p.box((s * (w / 2 + 0.003), 0, h * 0.43), (0.006, d * 0.34, h * 0.36), 'ClothKhaki', 0.0028)
    p.box((0, 0.07, h + 0.001), (w * 0.9, 0.052, 0.005), 'ClothBrown', 0.002)
    r = 0.0052
    def ring(points): p.tube(points, r, 'Rope', 6, True)
    e = 0.012
    for y in (-0.006, 0.006): ring([(-w / 2 - r + e, y, -0.001), (w / 2 + r - e, y, -0.001), (w / 2 + r + 0.004, y, e), (w / 2 + r + 0.006, y, h / 2), (w / 2 + r, y, h - e), (w / 2 - e, y, h + r), (0.05, y, h + r + 0.003), (-0.05, y, h + r + 0.003), (-w / 2 + e, y, h + r), (-w / 2 - r, y, h - e), (-w / 2 - r - 0.006, y, h / 2), (-w / 2 - r - 0.004, y, e)])
    for x in (-0.066, -0.054): ring([(x, -d / 2 - r + e, -0.001), (x, d / 2 + r - e, -0.001), (x, d / 2 + r, e), (x, d / 2 + r, h - e), (x, d / 2 - e, h + r), (x, 0.03, h + r + 0.004), (x, -0.03, h + r + 0.004), (x, -d / 2 + e, h + r), (x, -d / 2 - r, h - e), (x, -d / 2 - r, e)])
    top = Vector((-0.06, 0, h + 0.012))
    p.lathe([(0.004, -0.006), (0.013, -0.002), (0.014, 0.006), (0.004, 0.011)], 'Rope', 8, Matrix.Translation(top))
    for s in (-1, 1):
        p.tube([top + Vector((math.sin(tau * i / 12) * 0.018 * (1.2 if s > 0 else 1), s * (0.026 - math.cos(tau * i / 12) * 0.024), 0.004 + 0.012 * (0.5 - 0.5 * math.cos(tau * i / 12)))) for i in range(12)], 0.0042, 'Rope', 5, True)
        p.tube([top + Vector((0, 0, 0.002)), top + Vector((-0.03, s * 0.022, 0.004)), top + Vector((-0.062, s * 0.034, -0.0045))], 0.004, 'Rope', 5)
    seal = Vector((0.07, -0.004, h + 0.0045))
    blob = [0.036 + rng.uniform(-0.0035, 0.0045) for _ in range(18)]
    rim = [(math.cos(tau * i / 18) * q, math.sin(tau * i / 18) * q) for i, q in enumerate(blob)]
    low = [seal + Vector((x * 1.03, y * 1.03, -0.004)) for x, y in rim]
    mid = [seal + Vector((x, y, 0.0085)) for x, y in rim]
    lip = [seal + Vector((x * 0.84, y * 0.84, 0.0118)) for x, y in rim]
    dish = [seal + Vector((math.cos(tau * i / 18) * 0.0255, math.sin(tau * i / 18) * 0.0255, 0.0085)) for i in range(18)]
    for a, b in ((low, mid), (mid, lip), (lip, dish)):
        for i in range(18): p.face([a[i], a[(i + 1) % 18], b[(i + 1) % 18], b[i]], 'Velvet', True)
    p.face(list(reversed(low)), 'Velvet'), p.face(dish, 'Velvet')
    crown = seal + Vector((0, 0, 0.0098))
    p.box(crown + Vector((0, -0.0095, 0)), (0.03, 0.005, 0.0042), 'AgedGold', 0.001)
    for x, high in ((-0.0115, 0.013), (0, 0.018), (0.0115, 0.013)): p.box(crown + Vector((x, -0.007 + high / 2, 0)), (0.0062, high, 0.004), 'AgedGold', 0.001, None)
    for x, y in ((-0.0115, 0.0075), (0, 0.0125), (0.0115, 0.0075)): p.lathe([(0.0015, -0.002), (0.0034, 0), (0.0015, 0.003)], 'Gold', 8, Matrix.Translation(crown + Vector((x, y, 0))))
    tag = Vector((0.115, -d / 2 - 0.0022, h * 0.52))
    p.box(tag, (0.085, 0.004, 0.06), 'Paper', 0.0014)
    for k, (wide, color) in enumerate(((0.062, 'TimberRedDark'), (0.05, 'ClothBlack'), (0.056, 'ClothBlack'))): p.box(tag + Vector((0, -0.0022, 0.017 - k * 0.016)), (wide, 0.0022, 0.0055), color, 0.0006)
    p.build()
    export('MAFIA/pacote_lacrado')
    preview(shots + '/mafia_pacote.png', (20, 110, 200, 290), 32, 420)
    preview(shots + '/mafia_pacote_baixo.png', (20,), -40, 420)


pacote()
