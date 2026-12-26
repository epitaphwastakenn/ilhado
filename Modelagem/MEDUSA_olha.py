import math, sys
sys.argv = sys.argv[:sys.argv.index('--') + 1] + ['nada'] + sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else sys.argv + ['--', 'nada']
from CHEFOES_medusa import *
from MEDUSA_vitrine import *

wanted = [a for a in sys.argv[sys.argv.index('--') + 2:]]
bell, strand, ground = Paint('LumeBell.shader'), Paint('LumeStrand.shader'), Paint('LumeFloor.shader')
bright = {'LumeWhite': 1.0, 'LumeCyan': 0.6, 'TorchGlow': 1.0, 'GeodePink': 0.6}


def curve_nodes(nodes, wide=1.0): return [(p.x, p.y, p.z, wide) for p in nodes]


def packed(lists):
    data = np.zeros((240, 4), np.float32)
    flat = [n for nodes in lists for n in nodes]
    data[:len(flat)] = flat
    return data


def strands(source, count, first=0):
    parts = []
    for k in range(count):
        corners, tints, extra = [], [], []
        for face, color in zip(source.f, source.c):
            tint = tuple(linear(palette[color]))
            for j in range(1, len(face) - 1):
                for i in (face[0], face[j], face[j + 1]):
                    corners.append(tuple(source.v[i]))
                    tints.append(tint)
                    extra.append((k + first, (k * 1.9) % 6.28, bright.get(color, 0.25), 0))
        parts.append((corners, tints, extra))
    return parts


looks = {
    'vidro': dict(_Clear=0.2, _Edge=0.88, _Power=1.7, _Shine=0.5, _Lit=0.8, _Glint=1.0, _Rim=0.95, _Wave=1.1, _Lip=0.55, _Ember=0.16, _EmberReach=2.2),
    'forro': dict(_Clear=0.6, _Edge=0.95, _Power=1.4, _Shine=0.4, _Lit=0.6, _Glint=0.3, _Rim=0.5, _Wave=0.8, _Lip=0.4, _Ember=0.3, _EmberReach=3.4),
    'traco': dict(_Clear=1, _Edge=1, _Power=1.5, _Shine=1.7, _Hot=3.4, _Lit=0.3, _Glint=0.2, _Rim=0.3, _Wave=2.4, _Ember=0, _EmberReach=1),
    'canais': dict(_Clear=1, _Edge=1, _Power=1.5, _Hot=3, _Shine=1, _Lit=0.3, _Glint=0.2, _Rim=0.2, _Wave=1.2, _Ember=0.1, _EmberReach=2),
    'veus': dict(_Clear=0.36, _Edge=0.82, _Power=1.3, _Shine=0.75, _Lit=0.5, _Glint=0.35, _Rim=0.7, _Flow=0.9, _FlowSpan=1.3, _FlowSpeed=0.45, _TipFade=0.3, _Count=10, _Waves=5, _WaveSpeed=2.0, _Twist=2.4),
    'fios': dict(_Clear=0.9, _Edge=1, _Power=1.2, _Hot=5, _Shine=1.1, _Lit=0.4, _Glint=0.3, _Rim=0.3, _Flow=2, _FlowSpan=1.2, _FlowSpeed=0.6, _TipFade=0.08, _Count=10)
}


def assemble(scene, squeeze_=(0, 0, 0, 0), shear=(0, 0, 0, 0), mood=(1, 0, 1, 0), beat=(0.5, 0.4, 0, 0), ripples=(), heart=1.0, wide=1.0, place_=Matrix.Translation((0, hover, 0)), c=0.0):
    scene.opaque, scene.clear = [], []
    plain_parts = []
    for geo, glow in ((torre, 0.14), (torre.gloss, 0.12), (torre.glow, 1), (sineta, 0.1), (sineta.gloss, 0.1), (sineta.glow, 1), (b.parts['Lume'].glow, 1.6)): plain_parts.append(soup(geo, palette, (glow, 0, 0, 0)))
    ground = moods['caverna']['floor']
    tint = tuple(linear(ground))
    floor = [(-90, 0, -90), (90, 0, -90), (90, 0, 90), (-90, 0, -90), (90, 0, 90), (-90, 0, 90)]
    man = Geo()
    for x, z in ((9.5, 6.0),):
        man.box((x, 0.45, z), (0.34, 0.9, 0.24), 'ClothRed', bevel=0)
        man.box((x, 1.18, z), (0.5, 0.6, 0.28), 'ClothRed', bevel=0)
        man.box((x, 1.65, z), (0.26, 0.3, 0.26), 'Sand', bevel=0)
    scene.opaque = [(batch(scene.solid, plain_parts), place_), (batch(scene.solid, [(floor, [tint] * 6, [(0, 0, 0, 0)] * 6), soup(man, palette)]), Matrix.Identity(4))]
    center = place_ @ Vector((0, -0.4, 0))
    shared = dict(_Squeeze=squeeze_, _Shear=shear, _Mood=mood, _Beat=beat, _Heart=(center.x, center.y, center.z, heart), _Top=7.0, _Low=-0.3)
    for k, ripple in enumerate(ripples): shared['_Ripple%d' % k] = ripple
    fringe = packed([curve_nodes(idle_nodes(k, c)[0]) for k in range(lobes * 2)])
    folds = packed([curve_nodes(resample(veil_nodes(k, 5, 2.7 * wide, 7.6)[0], 10)) for k in range(5)] + [curve_nodes(resample(veil_nodes(k + 0.5, 5, 3.5 * wide, 5.0)[0], 10)) for k in range(5)])
    veils = strands(veu, 5) + strands(renda, 5, 5)
    scene.clear = [
        (bell, batch(bell.shader, [soup(dentro.gel, palette)]), place_, {**looks['forro'], **shared}, None, 'FRONT', False),
        (bell, batch(bell.shader, [soup(dentro.glow, palette)]), place_, {**looks['canais'], **shared}, None, 'FRONT', True),
        (strand, batch(strand.shader, veils), place_, {**looks['veus'], '_Mood': mood}, folds, 'NONE', True),
        (strand, batch(strand.shader, strands(fio, lobes * 2)), place_, {**looks['fios'], '_Mood': mood}, fringe, 'NONE', True),
        (bell, batch(bell.shader, [soup(sino.glow, palette)]), place_, {**looks['traco'], **shared}, None, 'FRONT', True),
        (bell, batch(bell.shader, [soup(sino.gel, palette)]), place_, {**looks['vidro'], **shared}, None, 'FRONT', True)
    ]
    heart_ = place_ @ Vector((0, -1.0, 0))
    inside = place_ @ Vector((0, 1.6, 0.0))
    return ((tuple(heart_), 9.0, (9, 5.6, 2.6)), (tuple(inside), 7.0, (7.5, 4.6, 2.2)), ((0, hover - 1.0, 0), 34.0, (9, 15, 26)))


def resample(nodes, count): return [along(nodes, i / (count - 1))[0] for i in range(count)]


views = {'frente': ((3, 6.5, 30), (0, 8.4, 0), 40), 'perto': ((9, 9.5, 17), (0, 9.6, 0), 42), 'jogador': ((4.5, 1.7, 14), (0, 7.4, 0), 66), 'baixo': ((1.2, 1.7, 4.8), (0, 8.2, 0), 84), 'cima': ((12, 21, 16), (0, 9.5, 0), 40), 'longe': ((14, 1.7, 40), (0, 7.5, 0), 40)}

def poses():
    scene = Scene((720, 900))
    front = ((3, 5.5, 31), (0, 8.2, 0), 38)
    near = ((4.5, 1.7, 14), (0, 7.4, 0), 66)
    for name, squeeze_, wide, c in (('p1_solta', (0, 0, 0, 0), 1, 0), ('p2_fecha', (0.9, 0.95, 1.0, 0.9), 0.75, 0.9), ('p3_abre', (-0.2, -0.35, -0.5, -0.6), 1.25, -0.55), ('p4_onda', (0.9, 0.5, 0.05, -0.2), 1, -0.2)):
        lamps = assemble(scene, squeeze_=squeeze_, wide=wide, c=c)
        scene.shot(name, *front, 3.0, 'caverna', lamps)
    lamps = assemble(scene, mood=(1.35, 1, 1, 0))
    scene.shot('p5_furia', *front, 3.0, 'caverna', lamps)
    lamps = assemble(scene, ripples=((2.5, 3.0, 4.4, 0.22), (-3.0, 5.0, 3.0, 0.4)), beat=(0.8, 1, 0, 0))
    scene.shot('p6_acerto', *front, 3.0, 'caverna', lamps)
    lamps = assemble(scene, mood=(1, 0, 0.5, 0))
    scene.shot('p7_some', *front, 3.0, 'caverna', lamps)
    lamps = assemble(scene)
    scene.shot('p8_noite', *front, 3.0, 'noite', lamps)
    scene.shot('p9_dia', *front, 3.0, 'dia', ())
    scene.shot('q1_dia_perto', *near, 3.0, 'dia', ())


def lay(scene, values, high=0.03):
    r = values['_Center'][3]
    x, z = values['_Center'][0], values['_Center'][2]
    sheet = [(x - r, high, z - r), (x + r, high, z - r), (x + r, high, z + r), (x - r, high, z - r), (x + r, high, z + r), (x - r, high, z + r)]
    made = batch(ground.shader, [(sheet, [(1, 1, 1)] * 6, [(0, 0, 0, 0)] * 6)])
    scene.clear.insert(0, (ground, made, Matrix.Identity(4), {'_Own': 1, '_Tall': 50, **values}, None, 'NONE', False))


def floors():
    scene = Scene((900, 700))
    over = ((6, 19, 30), (0, 2.5, 0), 50)
    eye = ((5, 1.7, 17), (0, 4.5, 0), 75)
    cases = {
        'f1_rosa': dict(_Kind=0, _Center=(0, 0, 0, 15), _Shade=0.8, _Level=1),
        'f2_rosa_falsa': dict(_Kind=0, _Center=(0, 0, 0, 15), _Shade=0, _Level=1.2),
        'f3_teia': dict(_Kind=1, _Center=(0, 0, 0, 34), _Level=0.8, _InkA=(0.1, 0.3, 0.9, 1), _InkB=(0.5, 0.95, 1.1, 1)),
        'f4_bracos': dict(_Kind=2, _Center=(0, 0, 0, 30), _Level=1, _InkA=(1.0, 0.2, 0.6, 1), _InkB=(1.2, 0.6, 1.1, 1), **{'_Arm%d' % k: (k * 1.5708 + 0.4, (12, 19, 9, 16)[k], 2.4, 1) for k in range(4)}),
        'f5_juizo': dict(_Kind=3, _Center=(0, 0, 0, 34), _Level=0.75, _Safe=(0, 1, 0, 6.2), _InkA=(0.3, 0.35, 0.9, 1), _InkC=(1.1, 1.0, 0.8, 1)),
        'f6_teia_clarao': dict(_Kind=1, _Center=(0, 0, 0, 34), _Level=1, _Flash=1, _InkA=(0.1, 0.3, 0.9, 1), _InkB=(0.5, 0.95, 1.1, 1))
    }
    for name, values in cases.items():
        lamps = assemble(scene)
        lay(scene, values)
        scene.shot(name, *over, 3.0, 'caverna', lamps)
        scene.shot(name + '_olho', *eye, 3.0, 'caverna', lamps)


def beam(scene, spread, level, at=(0, hover - 0.9, 0), top=2.1):
    points, sides = [], 48
    stops = [0, 0.12, 0.4, 1]
    ring = lambda k, t: (math.sin(k * 2 * math.pi / sides), t, math.cos(k * 2 * math.pi / sides))
    for a, c in zip(stops, stops[1:]):
        for k in range(sides): points += [ring(k, a), ring(k, c), ring(k + 1, a), ring(k + 1, a), ring(k, c), ring(k + 1, c)]
    shape_ = batch(ray.shader, [(points, [(1, 1, 1)] * len(points), [(0, 0, 0, 0)] * len(points))])
    scene.clear.insert(0, (ray, shape_, Matrix.Translation(at), {'_Span': (top, spread * 0.95, at[1], 0), '_Mood': (level, 0, 1, 0)}, None, 'NONE', False))


def shafts():
    global ray
    ray = Paint('LumeRay.shader')
    scene = Scene((900, 700))
    for name, spread, level in (('r1_calma', 14.5, 0.62), ('r2_mare', 34, 1.4)):
        lamps = assemble(scene, squeeze_=(0.9, 0.95, 1, 0.9) if spread > 20 else (0, 0, 0, 0), wide=0.75 if spread > 20 else 1, c=0.9 if spread > 20 else 0)
        beam(scene, spread, level)
        lay(scene, dict(_Kind=0, _Center=(0, 0, 0, spread), _Shade=0.8, _Level=level, _InkA=(0.34, 0.24, 1, 1), _InkB=(0.1, 0.5, 0.95, 1), _InkC=(1, 0.7, 0.3, 1)))
        scene.shot(name, (9, 15, 34), (0, 4, 0), 50, 3.0, 'caverna', lamps)
        scene.shot(name + '_olho', (5, 1.7, 17), (0, 5.5, 0), 75, 3.0, 'caverna', lamps)
        scene.shot(name + '_dentro', (2.5, 1.7, 6.5), (0, 7, 0), 80, 3.0, 'noite', lamps)
        scene.shot(name + '_longe', (30, 6, 52), (0, 6, 0), 40, 3.0, 'noite', lamps)


def verdict():
    scene = Scene((900, 700))
    lamps = assemble(scene, mood=(1.4, 1, 1, 0))
    kept = list(scene.clear)
    for k, level in enumerate((0.12, 0.42, 0.68, 0.9, 1.0)):
        scene.clear = list(kept)
        lay(scene, dict(_Kind=3, _Center=(6, 0, -8, 36), _Level=level, _Flash=1 if k == 4 else 0, _Safe=(0, 1, 0, 6.4), _InkA=(0.42, 0.24, 1.0, 1), _InkB=(0.12, 0.62, 1.1, 1), _InkC=(1.15, 0.82, 0.42, 1)))
        scene.shot('j%d' % k, (-14, 25, 34), (3, 0, -3), 56, 3.0, 'caverna', lamps)
        scene.shot('j%d_olho' % k, (9, 1.7, 17), (1, 4.5, 0), 78, 3.0, 'caverna', lamps)


hub, reach, arch_top, arch_half = 6.2, 27.0, 5.2, 4.7


def arch_height(r, gap):
    d = abs(r - gap)
    return 0 if d >= arch_half else arch_top * math.cos(d / arch_half * math.pi / 2) ** 2


def tube_mesh(count=6, segments=108, sides=3, cords=3, turns=8.5):
    parts = []
    for arm in range(count):
        corners, shades, marks = [], [], []
        for cord in range(cords):
            points, tints, extra = [], [], []
            for i in range(segments + 1):
                t = i / segments
                wide = 1 - 0.35 * t
                q = 2 * math.pi * (turns * t + cord / cords)
                center = Vector((math.cos(q), 0, math.sin(q))) * (0.25 * wide if i < segments else 0)
                pearl = cord == 0 and i % 12 == 6
                r = (0.17 + 0.02 * cord) * wide * (1.55 if pearl else 1)
                color = 'LumeWhite' if cord == 0 else 'LumeCyan' if cord == 1 else 'LumeViolet'
                for k in range(sides):
                    w = q + k * 2 * math.pi / sides
                    points.append((center.x + math.cos(w) * r, t, center.z + math.sin(w) * r))
                    tints.append(tuple(linear(palette[color])))
                    extra.append((arm, arm * 1.7 + cord, (1.0, 0.5, 0.35)[cord], 0))
            for i in range(segments):
                for k in range(sides):
                    n = (k + 1) % sides
                    q = [i * sides + k, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + k]
                    for j in (q[0], q[3], q[1], q[1], q[3], q[2]):
                        corners.append(points[j])
                        shades.append(tints[j])
                        marks.append(extra[j])
        parts.append((corners, shades, marks))
    return parts


def arm_nodes(arms, turned, clock):
    data = np.zeros((240, 4), np.float32)
    for a in range(6):
        for n in range(24): data[a * 24 + n] = (0, -50 - n, 0, 0)
        if a >= arms: continue
        q = turned + a * 2 * math.pi / arms
        way, side = Vector((math.sin(q), 0, math.cos(q))), Vector((math.cos(q), 0, -math.sin(q)))
        gap = (12.5, 20, 9.7, 16.5, 22)[a]
        root_, foot = way * 5.6 + Vector((0, hover - 0.7, 0)), way * (hub - 1.4) + Vector((0, 1.0, 0))
        data[a * 24] = (*root_, 0.34)
        data[a * 24 + 1] = (*(root_.lerp(foot, 0.5) + way * 0.9), 0.5)
        for n in range(2, 24):
            t = (n - 2) / 21
            r = hub - 1 + (reach - hub + 1) * t
            p = way * r + side * math.sin(r * 0.62 - clock * 4.4 + a) * 0.24 * t + Vector((0, 0.5 + arch_height(r, gap), 0))
            data[a * 24 + n] = (*p, 1 - 0.45 * max(0, (t - 0.82) / 0.18))
    return data


looks['bracos'] = dict(_Clear=0.95, _Edge=1, _Power=1.2, _Hot=4, _Shine=1.7, _Lit=0.3, _Glint=0.3, _Rim=0.8, _Flow=3.4, _FlowSpan=5, _FlowSpeed=1.5, _TipFade=0.03, _Count=24)


def carousel():
    scene = Scene((1100, 720))
    lamps = assemble(scene, squeeze_=(-0.2, -0.25, -0.3, -0.35), mood=(1.5, 0, 1, 0), wide=1.15, c=-0.3)
    body = batch(strand.shader, tube_mesh())
    for turned, tag in ((0.35, 'a'), (0.95, 'b')):
        kept = list(scene.clear)
        scene.clear.append((strand, body, Matrix.Identity(4), {**looks['bracos'], '_Mood': (1.1, 0, 1, 0)}, arm_nodes(4, turned, 3.0), 'NONE', True))
        lay(scene, {'_Kind': 2, '_Center': (0, 0, 0, 29), '_Level': 1, '_InkA': (1.0, 0.18, 0.58, 1), '_InkB': (1.15, 0.55, 1.05, 1), '_Reach': (hub, reach, 0.8, 1), **{'_Arm%d' % k: (turned + k * math.pi / 2, (12.5, 20, 9.7, 16.5)[k], 2.5, 0.6) for k in range(4)}})
        scene.shot('g_%s_alto' % tag, (8, 24, 34), (0, 2, 2), 54, 3.0, 'caverna', lamps)
        scene.shot('g_%s_olho' % tag, (9, 1.7, 13), (1, 3, 0), 78, 3.0, 'caverna', lamps)
        scene.clear = kept


def babies():
    sys.argv[-1] = 'rapido'
    import CHEFOES_medusa_filhote as young
    small = young.baby()
    scene = Scene((900, 700))
    lamps = assemble(scene)
    tall = dict(_Top=0.616, _Low=-0.026, _Grain=0.8)
    dome_ = {**tall, '_Clear': 0.34, '_Edge': 0.92, '_Power': 1.6, '_Shine': 0.7, '_Lit': 0.7, '_Glint': 0.9, '_Rim': 1.1, '_Wave': 1.2, '_Lip': 0.6, '_Ember': 0.5, '_EmberReach': 0.24}
    trace_ = {**tall, '_Clear': 1, '_Edge': 1, '_Shine': 1.7, '_Lit': 0.3, '_Glint': 0.2, '_Rim': 0.4, '_Wave': 1.6, '_Ember': 0}
    line_ = {**tall, '_Clear': 0.6, '_Edge': 0.95, '_Shine': 0.6, '_Lit': 0.6, '_Glint': 0.2, '_Rim': 0.6, '_Wave': 0.8, '_Ember': 0.6, '_EmberReach': 0.3}
    body = batch(bell.shader, [soup(small.parts['Sino'].gel, palette)])
    veins = batch(bell.shader, [soup(small.parts['Sino'].glow, palette)])
    lining_ = batch(bell.shader, [soup(small.parts['Dentro'].gel, palette)])
    hair = batch(strand.shader, strands(small.parts['Fio'], 6))
    core = batch(scene.solid, [soup(small.parts['Miolo'].glow, palette, (1.4, 0, 0, 0))])
    scene.clear = [c for c in scene.clear]
    for i, (x, y, z, c) in enumerate(((5.2, 1.9, 12.6, 0.0), (6.6, 2.3, 11.4, 0.9), (3.6, 2.6, 11.0, -0.2), (7.6, 1.6, 9.0, 0.5))):
        at = Matrix.Translation((x, y, z))
        scene.opaque.append((core, at))
        mood = (1.25, 0.55, 1, 0)
        extra = dict(_Squeeze=(c, c * 0.9, c * 0.8, c * 0.7), _Mood=mood, _Beat=(0.7, 0.8, 0, 0), _Heart=(x, y + 0.12, z, 0.7))
        data = np.zeros((240, 4), np.float32)
        for k in range(6):
            q = k * math.pi / 3
            out = Vector((math.sin(q), 0, math.cos(q)))
            length = 1.25 if k % 2 == 0 else 0.9
            for n in range(10):
                t = n / 9
                p = out * (0.5 * (1 - 0.3 * c) + 0.1 * math.sin(t * 5 + k + i)) + Vector((0, -length * t, 0))
                data[k * 10 + n] = (*p, 1)
        scene.clear += [(bell, lining_, at, {**line_, **extra}, None, 'FRONT', False), (strand, hair, at, {**looks['fios'], '_Mood': mood}, data, 'NONE', True), (bell, veins, at, {**trace_, **extra}, None, 'FRONT', True), (bell, body, at, {**dome_, **extra}, None, 'FRONT', True)]
    scene.shot('h_filhotes', (5, 1.7, 16.4), (5.4, 2.2, 10), 62, 3.0, 'caverna', lamps)
    scene.shot('h_filhote_perto', (4.6, 2.0, 14.4), (5.2, 1.9, 12.6), 50, 3.0, 'caverna', lamps)


def inside():
    scene = Scene((900, 900))
    lamps = assemble(scene)
    scene.clear = []
    bright_ = ((lamps[0][0], 12, (22, 14, 7)), (lamps[1][0], 10, (18, 11, 5.4)), ((6, 14, 12), 40, (160, 190, 230)))
    for i, (eye, focus, fov) in enumerate((((3.4, 11.4, 9.5), (0, 9.6, 0), 52), ((-9, 9.6, 3.2), (0, 9.6, 0), 50), ((2.4, 3.2, 5.6), (0, 8.6, 0), 66), ((6, 15.5, 7), (0, 10, 0), 48))): scene.shot('t_%d' % i, eye, focus, fov, 3.0, 'caverna', bright_)


if __name__ == '__main__':
    if 'torre' in wanted:
        inside()
        os._exit(0)
    if 'raios' in wanted:
        shafts()
        os._exit(0)
    if 'juizo' in wanted:
        verdict()
        os._exit(0)
    if 'ciranda' in wanted:
        carousel()
        os._exit(0)
    if 'filhotes' in wanted:
        babies()
        os._exit(0)
    if 'chao' in wanted:
        floors()
        os._exit(0)
    if 'poses' in wanted:
        poses()
        os._exit(0)
    scene = Scene()
    lamps = assemble(scene)
    for name, (eye, focus, fov) in views.items(): scene.shot('v_' + name, eye, focus, fov, 3.0, 'caverna', lamps)
    print('OK vitrine')
