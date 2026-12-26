import runpy, os, sys
from BICHOS_fera import *

antes = list(sys.argv)
sys.argv = [a for a in sys.argv if a != '-foto'] + ['-rapido']
base = runpy.run_path(os.path.join(root, 'Modelagem', 'CHEFOES_cervo.py'), run_name='escultura')
sys.argv = antes
f = base['f']
f.bones = {name: (pivot * 5.0, parent) for name, (pivot, parent) in f.bones.items()}
for _, pile, _ in f.parts: pile.points = pile.points * 5.0

nomes = ['FE', 'FD', 'TE', 'TD']
pernas = {}
for i, n in enumerate(nomes):
    a, b, c, d = (f.bones[k + n][0] for k in ('ombro', 'braco', 'canela', 'casco'))
    sola = vec(d[0], 0, 1.75 if i < 2 else -2.55)
    pernas[i] = dict(hip=a, u=b - a, m=c - b, l=d - c, sola=sola, s=sola - d, frente=i < 2, reach=np.linalg.norm(b - a) + np.linalg.norm(c - b))

lerp = lambda a, b, t: a + (b - a) * t
inv = lambda a, b, x: min(1.0, max(0.0, (x - a) / (b - a)))
smooth = lambda t: t * t * (3 - 2 * t)
grau = math.degrees


def look(d, u):
    z = unit(d)
    x = unit(np.cross(u, z))
    return np.stack([x, np.cross(z, x), z], axis=1)


def facing_(d, side): return look(d, np.cross(d, side))


class Cervo:
    def __init__(self):
        self.pos, self.cycle, self.moving, self.drop, self.rock, self.t = vec(0, 0, 0), 0.0, 0.0, 0.0, 0.0, 0.0
        self.legs = [dict(plant=p['sola'].copy(), now=p['sola'].copy(), swing=-1.0, time=0.5, fold=0.0, tilt=0.0, raised=0.0, was=False) for p in pernas.values()]
        self.pose = None

    def rhythm(self, v):
        trot, gallop = smooth(inv(3.9, 6.5, v)), smooth(inv(10.5, 17.5, v))
        stride = lerp(lerp(lerp(4.2, 7.4, inv(0.5, 3.5, v)), 10.6, trot), lerp(10.6, 22, inv(10, 26, v)), gallop)
        duty = lerp(lerp(0.64, 0.43, trot), 0.2, gallop)
        return stride, duty, [lerp(lerp(0.25, 0.5, trot), 0.44, gallop), lerp(lerp(0.75, 1.0, trot), 0.56, gallop), 0.0, lerp(0.5, 0.12, gallop)]

    def tick(self, v, pose, dt):
        self.t += dt
        self.pos = self.pos + vec(0, 0, v * dt)
        self.moving = min(1.0, max(0, self.moving + dt * 3)) if v > 0.4 else max(0, self.moving - dt * 3)
        if self.pose is None: self.pose = dict(pose)
        k = 1 - math.exp(-pose.get('sharp', 4) * dt)
        for key, value in pose.items(): self.pose[key] = lerp(np.array(self.pose.get(key, 0.0)), np.array(value), k)
        stride, duty, off = self.rhythm(v)
        period = stride / max(0.4, v)
        if v > 0.35: self.cycle = (self.cycle + dt / period) % 1
        for i, leg in enumerate(self.legs):
            p = pernas[i]
            place = (self.cycle - off[i]) % 1
            wants = v > 0.35 and place >= duty
            rest = self.pos + p['sola'] * vec(lerp(1, 0.82, inv(0, 14, v)), 1, 1)
            if leg['swing'] < 0 and wants and not leg['was']:
                leg['from'] = leg['now'].copy()
                leg['swing'] = 0.0
                leg['time'] = min(1.1, max(0.14, (1 - duty) * period * min(1, (1 - place) / max(0.05, 1 - duty) + 0.05)))
            leg['was'] = wants
            reach = inv(2, 14, v)
            if leg['swing'] < 0:
                leg['now'] = leg['plant'].copy()
                push = min(1, max(0, (place / max(0.05, duty) - 0.7) / 0.3)) if v > 0.35 else 0
                goal = push * push * (26 if p['frente'] else 34)
                leg['tilt'] += min(dt * 240, max(-dt * 240, goal - leg['tilt']))
                leg['fold'] = max(0, leg['fold'] - dt * 6)
                leg['raised'] = 0
                continue
            leg['swing'] += dt / leg['time']
            left = max(0, 1 - leg['swing']) * leg['time']
            stance = duty * period if v > 0.35 else 0
            ahead = vec(0, 0, v * (left + stance * 0.5))
            size = np.linalg.norm(ahead)
            limit = p['reach'] * (0.72 if p['frente'] else 0.66)
            if size > limit: ahead *= limit / size
            goal = rest + ahead
            t = min(1, leg['swing'])
            eased = smooth(t ** 0.92)
            arc_ = math.sin(math.pi * t ** 0.82)
            leg['raised'] = arc_ * 1.15 * (1.12 if p['frente'] else 0.92) * lerp(0.72, 1.7, reach)
            leg['now'] = lerp(leg['from'], goal, eased) + vec(0, leg['raised'], 0)
            leg['fold'] = math.sin(math.pi * min(1, t * 1.12)) * lerp(0.8, 1.25, reach)
            leg['tilt'] = lerp(38, -9, smooth(min(1, t * 1.15))) + arc_ * 26
            if leg['swing'] >= 1: leg['swing'], leg['plant'], leg['now'] = -1.0, goal, goal.copy()
        self.v = v
        self.solve(dt)

    def solve(self, dt):
        v, P = self.v, self.pose
        g = lambda k, d=0.0: P.get(k, d)
        trot, gallop, turn, mv = inv(3.9, 6.5, v), inv(10.5, 17.5, v), self.cycle * math.tau, self.moving
        bob = lerp(lerp(math.sin(turn * 2 + 0.5) * 0.1, math.sin(turn * 2 - 1.1) * 0.24, trot), math.sin(turn - 2.5) * 0.62, gallop) * mv
        rock = lerp(lerp(math.sin(turn * 2 - 0.6) * 0.7, math.sin(turn * 2) * 0.5, trot), math.sin(turn - 0.9) * 6.5, gallop) * mv
        sway = math.sin(turn + 0.4) * lerp(0.15, 0.04, trot) * mv
        core = f.bones['corpo'][0]
        lean = euler(rock + g('pitch'), 0, g('roll'))
        pivot = vec(0, core[1], -2.1)
        middle = core + vec(sway, bob + g('lift'), g('reach')) + pivot + euler(g('pitch'), 0, 0) @ (core - pivot) - core
        need = 0
        for i, leg in enumerate(self.legs):
            p = pernas[i]
            if g('free%d' % i) > 0.4: continue
            hip = self.pos + middle + lean @ (p['hip'] - core)
            tall = p['reach'] * 0.985 + np.linalg.norm(p['l']) + 0.6
            way = leg['now'] - hip
            across = math.hypot(way[0], way[2])
            need = max(need, hip[1] - leg['now'][1] - math.sqrt(max(1, tall * tall - across * across)))
        self.drop = lerp(self.drop, min(2.4, max(0, need)), 1 - math.exp(-14 * dt))
        self.core, self.lean = self.pos + middle - vec(0, self.drop, 0), lean
        twist = math.sin(turn + 0.2) * lerp(2.6, 1.2, trot) * mv * (1 - gallop)
        gather = math.sin(turn + 0.7) * 9 * gallop * mv
        nod = lerp(math.sin(turn * 2 + 2.2) * 3.4, math.sin(turn + 1.9) * 8, gallop) * mv
        self.local = {'quadril': euler(gather, -twist, twist * 0.8), 'peito': euler(-gather * 0.7, twist * 0.8, -twist * 0.7), 'pescoco1': euler(g('low') + nod * 0.6 - g('pitch') * 0.25, 0, 0), 'pescoco2': euler(g('high') + nod * 0.55, 0, 0), 'mandibula': euler(g('jaw'), 0, 0), 'cauda': euler(-g('tail') - inv(0, 14, v) * 34, 0, 0), 'orelhaE': euler(0, -g('ears'), g('ears') * 0.4), 'orelhaD': euler(0, g('ears'), -g('ears') * 0.4)}
        self.head = euler(g('head'), 0, 0)

    def frames(self, _=None):
        out = {}
        for name, (pivot, parent) in f.bones.items():
            if parent is None:
                out[name] = (self.lean, self.core)
                continue
            up, origin = out[parent]
            here = origin + up @ (pivot - f.bones[parent][0])
            if name == 'cabeca': out[name] = (self.head, here)
            elif name[:-2] in ('ombro', 'braco', 'canela', 'casco') and name[-2:] in nomes:
                i = nomes.index(name[-2:])
                if name.startswith('ombro'): self.chain(i, here, out)
            else: out[name] = (up @ self.local.get(name, np.eye(3)), here)
        return out, {}

    def chain(self, i, hip, out):
        p, leg, P = pernas[i], self.legs[i], self.pose
        g = lambda k, d=0.0: P.get(k, d)
        sole, tilt, fold = leg['now'], leg['tilt'], leg['fold']
        free = float(g('free%d' % i))
        if free > 0.001:
            loose = self.pos + p['sola'] + np.array(g('air%d' % i, vec(0, 0, 0)))
            sole, fold, tilt = lerp(sole, loose, free), lerp(fold, float(g('fold')), free), lerp(tilt, 30 * float(g('fold')), free)
        way = sole - hip
        swept = grau(math.atan2(way[2] - (p['sola'][2] - p['hip'][2]), max(0.5, -way[1])))
        bent = min(1, max(0, 1 - np.linalg.norm(way) / (p['reach'] + np.linalg.norm(p['l']))))
        shin = -swept * 0.86 + fold * 74 + bent * 38 if p['frente'] else -swept * 0.8 - fold * 16 - bent * 44
        lower = euler(shin, 0, 0)
        hoof = euler(lerp(tilt, shin * 0.7 + tilt * 0.4, 0.6 if leg['raised'] > 0.05 or free > 0.3 else 0), 0, 0)
        ankle = sole - hoof @ p['s']
        knee = ankle - lower @ p['l']
        line = knee - hip
        a, b = np.linalg.norm(p['u']), np.linalg.norm(p['m'])
        span = min((a + b) * 0.998, max(abs(a - b) * 1.05 + 0.05, np.linalg.norm(line)))
        along_ = unit(line)
        pole = vec(0, 0, -1 if p['frente'] else 1)
        pole = unit(pole - along_ * (pole @ along_))
        x = (a * a - b * b + span * span) / (2 * span)
        joint = hip + along_ * x + pole * math.sqrt(max(0, a * a - x * x))
        end = hip + along_ * span
        side = np.cross(along_, pole)
        if side[0] < 0: side = -side
        n = nomes[i]
        out['ombro' + n] = (facing_(joint - hip, side) @ facing_(p['u'], vec(1, 0, 0)).T, hip)
        out['braco' + n] = (facing_(end - joint, side) @ facing_(p['m'], vec(1, 0, 0)).T, joint)
        out['canela' + n] = (arc(lower @ p['l'], ankle - end) @ lower, end)
        out['casco' + n] = (hoof, end + out['canela' + n][0] @ p['l'])


def anda(low=9, high=5, head=3): return dict(low=low, high=high, head=head, tail=4, ears=4, sharp=4)


galope = dict(low=50, high=24, head=54, jaw=10, ears=-40, tail=30, pitch=2, lift=-0.3, reach=0.2, sharp=13)
mira = dict(low=56, high=30, head=58, jaw=6, ears=-34, tail=26, pitch=5, lift=-0.35, reach=-0.45, sharp=7, free1=1.0, air1=vec(0, 1.35, 0.4), fold=0.85)
convoca = dict(low=-9, high=-12, head=-26, jaw=15, ears=-30, tail=12, pitch=-6, lift=0.12)
ergue = dict(low=4, high=16, head=30, ears=-12, tail=8, pitch=-4, lift=0.05, reach=-0.25, free0=1.0, air0=vec(0, 2.5, 1.35), fold=1.0)
cansa = dict(low=60, high=30, head=34, jaw=9, ears=-8, pitch=3, lift=-0.3)
empina = dict(low=16, high=6, head=-4, jaw=24, ears=-36, tail=20, pitch=-40, lift=-0.3, reach=-0.4, free0=1.0, free1=1.0, air0=vec(0, 5.4, 0.7), air1=vec(0, 4.7, 1.15), fold=1.0)
queda = dict(low=44, high=26, head=34, jaw=6, pitch=3, roll=5, lift=-3.3, free0=1.0, free1=1.0, free2=1.0, free3=1.0, air0=vec(0, 0.3, -1.5), air1=vec(0, 0.3, -1.1), air2=vec(0, 0.05, 1.7), air3=vec(0, 0.05, 1.4), fold=0.62)
ajoelha = dict(low=30, high=10, head=34, jaw=6, pitch=15, lift=-0.9, free0=1.0, free1=1.0, air0=vec(0, 0.3, -1.5), air1=vec(0, 0.3, -1.1), fold=0.62)


class Quadro:
    pass


def tira_(name, runs, gap, size):
    frames = []
    for corpo in runs:
        q = Pose()
        q.pronto = corpo
        frames.append(q)
    old = f.frames
    f.frames = lambda pose: pose.pronto
    film(f, name, frames, gap=gap, size=size, look=6.5, lens=60, mood='neve')
    f.frames = old


def congela(c):
    out, _ = c.frames()
    return {k: (r, o - c.pos) for k, (r, o) in out.items()}, {}


def corrida(v, pose, count, warm=3.0):
    c = Cervo()
    dt = 1 / 120
    for _ in range(int(warm / dt)): c.tick(v, pose, dt)
    stride, duty, _ = c.rhythm(v)
    period = stride / v
    out = []
    for i in range(count):
        out.append(congela(c))
        for _ in range(int(round(period / count / dt))): c.tick(v, pose, dt)
    return out


def parado(pose):
    c = Cervo()
    for _ in range(300): c.tick(0.0, pose, 1 / 60)
    return congela(c)


pedido = [a for a in sys.argv if a in ('passo', 'trote', 'galope', 'poses')] or ['passo', 'trote', 'galope', 'poses']
if 'passo' in pedido: tira_('passo', corrida(3.2, anda(), 6), 9.5, (2000, 620))
if 'trote' in pedido: tira_('trote', corrida(7.5, anda(11, 6, 4), 6), 10, (2000, 620))
if 'galope' in pedido: tira_('galope', corrida(28, galope, 6), 11.5, (2000, 620))
if 'poses' in pedido:
    tira_('poses1', [parado(p) for p in (anda(-3, -2, 4), mira, convoca, ergue)], 11, (2000, 800))
    tira_('poses2', [parado(p) for p in (cansa, empina, ajoelha, queda)], 13, (2000, 900))
