import sys
only = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
sys.argv = sys.argv[:1] + ['--', 'nada', 'rapido']
from CHEFOES_dragao import *
import CHEFOES_dragao as dragon

wingBook = {
    'Folded': ((1.3, 1.3, -2.7), (0.55, 0.15, 4.5), (1, 0.55, 0), (0.02, -1.5, -3.4), (0, -1.12, -3.5), (-0.03, -0.78, -3.6), (-0.06, -0.46, -3.6), (7, 9), (-6, -14)),
    'Glide': ((3.2, 0.8, -1.1), (4.2, 0.7, 1.8), (0, 1, 0), (3.4, 0.25, -0.2), (2.7, 0.05, -2.8), (1.4, -0.12, -4.2), (-0.3, -0.25, -4.4), (5, 7), (0, 0)),
    'Raised': ((2.3, 2.7, -0.9), (3.4, 3, 1.3), (-0.7, 0.75, -0.1), (2.3, 2.7, -0.3), (1.9, 1.7, -2.4), (1, 0.7, -3.9), (-0.1, -0.2, -4.4), (-4, -6), (0, 0)),
    'Low': ((3, -0.6, -0.1), (3.6, -1.9, 2.4), (0.5, 0.85, 0.2), (2.6, -2.2, 1.2), (2.4, -2, -1.8), (1.4, -1.3, -3.8), (-0.1, -0.7, -4.4), (12, 16), (0, 0)),
    'Mantle': ((2.4, 2.4, -0.2), (3.1, 3.3, 0.9), (-0.55, 0.65, -0.75), (2.6, 2.4, 0.2), (3.4, 0.4, -0.3), (2.9, -1.6, -0.6), (1.5, -3, -0.9), (-8, -10), (0, 0)),
    'Dive': ((2.5, 1, -1.7), (3, 0.4, 3.1), (0.05, 1, 0), (1.5, 0, -3.2), (1, -0.1, -3.7), (0.5, -0.2, -4.1), (-0.15, -0.25, -4.4), (2, 3), (-4, -8)),
    'Brake': ((2.9, 1.6, 0.2), (3.9, 1.7, 1.2), (-0.25, 0.8, -0.5), (3.2, 1.3, 0.3), (2.8, 0.3, -2.1), (1.6, -0.8, -3.6), (-0.1, -1.5, -4), (9, 13), (0, 0)),
    'Perch': ((2.2, 1.9, -1.6), (1.9, 2.4, 2.9), (0.75, 0.6, -0.25), (1.6, -1.6, -2.6), (1.05, -1.5, -3.1), (0.5, -1.2, -3.5), (0, -0.85, -3.7), (8, 12), (-3, -6)),
    'Sprawl': ((3.2, -0.35, -1.5), (4.4, -0.95, 0.6), (0.12, 1, 0), (3.1, -0.35, -1.4), (2.1, -0.35, -3.3), (0.9, -0.35, -4.2), (-0.5, -0.35, -4.3), (-2, -4), (3, 5))}
base = dict(body=(0, -0.55, 0), bodyTurn=(0, 0, 0), chestTurn=(0, 0, 0), hipsTurn=(0, 0, 0), head=(0, 9.2, 9.6), look=(0, -0.14, 1), neckRise=0.55, jaw=5, ribs=7, wing='Folded', flap=0, airFront=0, airBack=0, dangle=0, claws=0, hold=0, grip=0, tailLift=-10, tailCurl=5, cup=0, root=(0, 0, 0), ground=True)


def turnZ(v, degrees, x): return Matrix.Rotation(math.radians(degrees * x), 3, 'Z') @ v


def pose(**changes):
    p = dict(base)
    p.update(changes)
    r = Rig(s)
    r.put('Corpo', spin(p['bodyTurn']), Vector((0, 6, 0)) + vec(p['body']))
    r.bend('Peito', p['chestTurn'])
    r.bend('Quadril', p['hipsTurn'])
    for n, x in sides.items(): r.bend('Costela' + n, (0, x * p['ribs'], 0))
    start = r.at('Peito', s.pivot('Pescoco0'))
    chestR = r.world['Peito'][0]
    look = vec(p['look']).normalized()
    ahead = chestR @ Vector((0, p['neckRise'], 1)).normalized()
    length = neckStep * neckCount
    way = vec(p['head']) - start
    end = start + way.normalized() * min(max(way.length, length * 0.42), length * 0.965)
    size = length
    for _ in range(6):
        pts = []
        for i in range(21):
            t = i / 20
            pts.append(start * (2 * t ** 3 - 3 * t ** 2 + 1) + ahead * size * (t ** 3 - 2 * t ** 2 + t) + end * (3 * t ** 2 - 2 * t ** 3) + look * size * (t ** 3 - t ** 2))
        total = sum((q - o).length for o, q in zip(pts, pts[1:]))
        size = min(max(size * (length / total) ** 1.5, 0.5), length * 4)
    marks = [0.0]
    for o, q in zip(pts, pts[1:]): marks.append(marks[-1] + (q - o).length)
    up = chestR @ Vector((0, 1, 0))
    at = start
    for i in range(neckCount):
        d = marks[-1] * (i + 1) / neckCount
        k = min(max(int(np.searchsorted(marks, d, side='right')) - 1, 0), 19)
        to = pts[k].lerp(pts[k + 1], min(1, (d - marks[k]) / max(1e-6, marks[k + 1] - marks[k])))
        axis = (to - at).normalized()
        up = (up - axis * up.dot(axis)).normalized()
        r.world['Pescoco%d' % i] = (frame(axis, up), at)
        at = to
    crest = up.lerp(Vector((0, 1, 0)), 0.75)
    crest = crest - look * crest.dot(look)
    r.world['Cabeca'] = (frame(look, crest if crest.length > 0.1 else up), at)
    r.bend('Mandibula', (p['jaw'], 0, 0))
    lead, at = r.world['Quadril'][0], r.at('Quadril', s.pivot('Cauda0'))
    for i in range(tailCount):
        share = i / (tailCount - 1)
        turned = lead @ spin((p['tailLift'] * (1 - share * 1.9), p['tailCurl'], 0))
        out = turned @ Vector((0, 0, -1))
        if p['ground'] and i > 1:
            tip_ = at + out * tailStep
            floor = lerp(0.95, 0.42, share) - p['root'][1]
            if tip_.y < floor: out = (Vector((tip_.x, floor, tip_.z)) - at).normalized()
        top = turned @ Vector((0, 1, 0))
        turned = frame(-out, top - out * top.dot(out))
        r.world['Cauda%d' % i] = (turned, at)
        at = at + out * tailStep
        lead = turned
    book = wingBook[p['wing']]
    first, second, third = p['flap'], p['flap'] * 1.15, p['flap'] * 1.2
    homes = {'Garra': (2.6, 0.42, 3.05), 'Pe': (2.5, 0.42, -3.35)}
    for n, x in sides.items():
        pr = r.world['Peito'][0]
        flat = [side(v, x) for v in book[:7]]
        up = flat[2]
        at = r.at('Peito', s.pivot('Asa' + n))
        for name, following, way, angle in (('Asa', 'AsaAnte', flat[0], first), ('AsaAnte', 'AsaPunho', flat[1], second)):
            rest = s.pivot(following + n) - s.pivot(name + n)
            turned = pr @ Matrix.Rotation(math.radians(angle * x), 3, 'Z') @ frame(way, up) @ frame(rest, (0, 1, 0)).transposed()
            r.world[name + n] = (turned, at)
            at = at + turned @ rest
        r.world['AsaPunho' + n] = (r.world['AsaAnte' + n][0], at)
        for k in range(1, 5):
            rest = s.pivot('Dedo%db%s' % (k, n)) - s.pivot('Dedo%da%s' % (k, n))
            axis = Vector((0, 1, 0)).cross(rest).normalized()
            turned = pr @ Matrix.Rotation(math.radians(third * x), 3, 'Z') @ frame(flat[2 + k], up) @ frame(rest, (0, 1, 0)).transposed() @ Matrix.Rotation(math.radians(p['cup'] * 0.35), 3, axis)
            r.world['Dedo%da%s' % (k, n)] = (turned, at)
            for part, bow, hook in (('b', book[7][0] + p['cup'] * 0.7, book[8][0]), ('c', book[7][1] + p['cup'], book[8][1])):
                turned = turned @ Matrix.Rotation(math.radians(bow), 3, axis) @ Matrix.Rotation(math.radians(hook * x), 3, 'Y')
                r.put('Dedo%d%s%s' % (k, part, n), turned)
        for upper, lower, end_, toes, chain, knee, owner, air in (('Braco', 'Antebraco', 'Mao', 'Garra', front, (x * 0.35, 0.1, -1), 'Peito', p['airFront']), ('Coxa', 'Canela', 'Jarrete', 'Pe', hind, (x * 0.4, 0.2, 1), 'Quadril', p['airBack'])):
            fore = upper == 'Braco'
            rootPoint = vec(p['root'])
            toe = side(homes[toes], x) - rootPoint
            toeRest, ankleRest = s.pivot(toes + n), s.pivot(end_ + n)
            toeTurn = spin((0, 0, 0))
            ankle = toe + ankleRest - toeRest
            pr2, pp2 = r.world[owner]
            if air:
                tucked = Vector((x * 1.75, 3.5, 4.1)) if fore else Vector((x * 1.75, 3.7, -6.1))
                loose = Vector((x * 2.3, 1.9, 3.1)) if fore else Vector((x * 2.35, 1.6, -4.6))
                strike = Vector((x * 2.35, 1.75, 5.1)) if fore else Vector((x * 2.2, 2.2, -5.1))
                hang = tucked.lerp(loose, p['dangle']).lerp(strike, p['claws'])
                ankle = pp2 + pr2 @ (hang - s.pivot(owner))
                toeTurn = pr2 @ spin((lerp(64, 24, p['claws']) if fore else lerp(82, 52, p['dangle']), 0, 0))
                if fore and p['hold']:
                    ankle = pp2 + pr2 @ (Vector((x * holdAt[0], holdAt[1], holdAt[2])) - s.pivot(owner))
                    toeTurn = pr2 @ spin((0, 0, x * holdTurn[1])) @ spin((holdTurn[0], 0, 0))
            if p['grip']:
                axisPoint = Vector((0, 0, p['grip']))
                height = 6 + p['body'][1] + (3.6 + 0.35 * x if fore else -3.4 - 0.4 * x)
                out = Matrix.Rotation(math.radians((46 if fore else 52) * x), 3, 'Y') @ Vector((0, 0, -1))
                hold = Vector((0, height, axisPoint.z)) + out * 2.35
                inward = -out
                climb = pr2 @ Vector((0, 0, 1))
                climb = climb - inward * climb.dot(inward)
                toeTurn = frame(climb, -inward)
                ankle = hold - inward * 0.42 + toeTurn @ (ankleRest - toeRest)
            got = r.reach(upper + n, lower + n, end_ + n, ankle, pr2 @ Vector(knee))
            r.world[end_ + n] = (toeTurn, got)
            r.world[toes + n] = (toeTurn @ spin((fold if fore and p['hold'] else 0, 0, 0)), got + toeTurn @ (toeRest - ankleRest))
    return r


air = dict(airFront=1, airBack=1, neckRise=0.18, wing='Glide', tailLift=1, tailCurl=2, ground=False, ribs=10, jaw=7, body=(0, 0, 0))
book = {
    'parado': {},
    'anda': dict(body=(0, -0.75, 0), head=(0, 8.5, 10.3), jaw=10),
    'soproArma': dict(body=(0, -0.6, -1), bodyTurn=(-7, 0, 0), chestTurn=(-13, 0, 0), head=(0, 11.9, 5.6), look=(0, -0.3, 1), neckRise=0.95, jaw=20, ribs=62, wing='Perch', tailLift=-5),
    'sopro': dict(body=(0, -0.95, 0.8), bodyTurn=(5, 0, 0), chestTurn=(7, 0, 0), head=(0, 7.9, 11.2), look=(0, -0.45, 1), neckRise=0.35, jaw=41, ribs=40, wing='Perch'),
    'vendavalArma': dict(body=(0, 2.2, -1.9), bodyTurn=(-37, 0, 0), hipsTurn=(13, 0, 0), chestTurn=(-5, 0, 0), airFront=1, dangle=0.4, claws=0.35, head=(0, 14.6, 4.6), look=(0, -0.55, 1), neckRise=0.2, ribs=72, wing='Mantle', tailLift=-15, cup=-9, jaw=16),
    'vendaval': dict(body=(0, 2.9, -0.6), bodyTurn=(-22, 0, 0), hipsTurn=(13, 0, 0), chestTurn=(-5, 0, 0), airFront=1, dangle=0.4, claws=0.35, head=(0, 14.2, 6), look=(0, -0.55, 1), neckRise=0.2, ribs=72, wing='Low', tailLift=-15, cup=24, jaw=40),
    'decola': dict(body=(0, -2.05, -0.2), bodyTurn=(-7, 0, 0), head=(0, 7.9, 9.5), wing='Raised', cup=-8, jaw=12, tailLift=-4),
    'sobeAlto': dict(air, bodyTurn=(-24, 0, 0), flap=46, head=(0, 10.5, 9.6), look=(0, 0.1, 1), dangle=0.5, cup=-6),
    'sobeBaixo': dict(air, bodyTurn=(-24, 0, 0), flap=-40, head=(0, 10.5, 9.6), look=(0, 0.1, 1), dangle=0.5, cup=18),
    'plana': dict(air, bodyTurn=(3, 0, -24), head=(0, 7.7, 10.2), look=(0, -0.2, 1), cup=5),
    'mira': dict(air, bodyTurn=(-30, 0, 0), wing='Brake', flap=18, dangle=1, claws=0.45, head=(0, 11.4, 7.2), look=(0, -0.5, 1), jaw=30, cup=10),
    'carrega': dict(air, bodyTurn=(-9, 0, 6), flap=22, hold=1, dangle=0.6, ribs=84, cup=9, jaw=30, head=(1.2, 8.6, 9.6), look=(-0.25, -0.6, 0.75)),
    'mergulha': dict(air, bodyTurn=(44, 0, 0), wing='Dive', claws=0.4, head=(0, 1.6, 8.2), look=(0, -0.7, 1), jaw=30),
    'raspa': dict(air, bodyTurn=(-3, 0, 0), wing='Glide', claws=1, cup=13, flap=8, head=(0, 7.0, 10.6), look=(0, -0.2, 1), jaw=30),
    'pousa': dict(air, bodyTurn=(-28, 0, 0), wing='Brake', flap=-10, dangle=1, claws=0.75, head=(0, 11, 7.8), look=(0, -0.5, 1), cup=13),
    'cansado': dict(body=(0, -1.7, 0.25), bodyTurn=(3, 0, 1), chestTurn=(4, 0, 0), head=(0, 4.5, 10.6), look=(0, -0.05, 1), jaw=24, ribs=78, wing='Perch'),
    'caido': dict(body=(0, -3.05, 0), bodyTurn=(3, 0, 8), chestTurn=(2, 0, 3), head=(2.4, 1.9, 10.9), look=(0.22, -0.03, 1), neckRise=-0.1, jaw=16, ribs=86, wing='Sprawl', tailLift=-6),
    'ruge': dict(body=(0, 0.05, -0.5), bodyTurn=(-9, 0, 0), chestTurn=(-9, 0, 0), head=(0, 12.7, 7.3), look=(0, 0.42, 1), jaw=46, ribs=46, wing='Raised', cup=-6),
    'agarra': dict(air, bodyTurn=(-76, 0, 0), grip=5.3, neckRise=0.12, wing='Perch', head=(1, 12.8, -4.4), look=(0.2, -0.5, -1), tailLift=5, cup=4, jaw=14, ribs=20),
    'canta': dict(air, bodyTurn=(-76, 0, 0), grip=5.3, neckRise=0.12, wing='Glide', head=(0, 15.6, -1.9), look=(0, 0.8, -0.6), tailLift=5, cup=-10, jaw=46, ribs=20)}
holdAt, holdTurn, fold, captive = (1.28, 2.75, 5.7), (22, -80), 48, (0, 2.3, 6.45)
names = only or list(book)
if __name__ == '__main__' or True:
    for name in names:
        r = pose(**book[name])
        s.pose(r.world)
        lift = 0 if book[name].get('ground', True) else 6
        obj = None
        if name in ('agarra', 'canta'):
            obj, _ = s.shape('torre', [(s.props['Obelisco'], None)], [])
            obj.location = (0, -5.3, -5)
        shoot(s, 'p_' + name, [orbit((0, 7, 0.5), 33, a, h, 50) for a, h in ((32, 8), (90, 7))] if name not in ('agarra', 'canta') else [orbit((0, 7, 1), 34, 205, 6, 52), orbit((0, 7, 1), 34, 100, 6, 52)], False, (720, 480), ground=lift == 0, man=(6, 0, 10) if lift == 0 else None)
        if name == 'carrega':
            turned, at = r.world['Peito']
            spot = at + turned @ (Vector(captive) - s.pivot('Peito'))
            eye = spot + Vector((0, 1.6, 0))
            hearts = at + turned @ (Vector((0, 4.85, 4.6)) - s.pivot('Peito'))
            shoot(s, 'p_carrega_perto', [(tuple(spot + Vector((7, 1.2, 5))), tuple(spot + Vector((0, 1.4, -1))), 50), (tuple(spot + Vector((-1.5, 1.4, 9))), tuple(spot + Vector((0, 1.6, -1))), 50), (tuple(spot + Vector((8, 1.2, -1))), tuple(spot + Vector((0, 1.4, -1))), 50)], False, (720, 480), ground=False, man=tuple(spot))
            shoot(s, 'p_carrega_olho', [(tuple(eye), tuple(hearts), 75), (tuple(eye), tuple(eye + Vector((0, -0.6, -1))), 75), (tuple(eye), tuple(eye + Vector((1, -0.2, 0.2))), 75), (tuple(eye), tuple(eye + Vector((0, 0, 1))), 75)], False, (720, 480), ground=False, man=None)
        if obj: bpy.data.objects.remove(obj, do_unlink=True)
