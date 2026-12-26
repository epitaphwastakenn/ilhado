import sys
from MEDUSA_olha import *

calm = 2.15
fury_beat = 1.6
lengths = [8.8, 5.2, 7.6, 6.1]


def ease(a, b, x):
    t = min(1, max(0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def lerp(a, b, t): return a + (b - a) * min(1, max(0, t))


def contraction(phase):
    phase %= 1
    if phase < 0.2: return math.sin(phase / 0.2 * math.pi * 0.5)
    if phase < 0.72: return lerp(1, -0.16, ease(0.2, 0.72, phase))
    return lerp(-0.16, 0, ease(0.72, 1, phase))


def thrust(phase):
    phase %= 1
    if phase < 0.2: return lerp(0.42, 2.15, ease(0.02, 0.2, phase))
    return 0.42 + (2.15 - 0.42) * math.exp(-(phase - 0.2) * 3.6)


def euler(x, y, z):
    x, y, z = (math.radians(q) for q in (x, y, z))
    rx = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    ry = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    rz = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return ry @ rx @ rz


def bend(point, q, shear):
    t = min(1, max(0, (7 - point[1]) / 7.3))
    wave = ease(0.04, 1, t)
    x = t * 3
    c = sum(max(0, 1 - abs(x - i)) * q[i] for i in range(4))
    opened, shut = max(0, -c), max(0, c)
    girth = 1 - 0.33 * c * wave - 0.07 * shut * wave ** 4
    y = point[1] + 0.55 * c * (1 - t) + 1.5 * opened * wave ** 3 - 0.3 * shut * wave
    return np.array([point[0] * girth + shear[0] * wave * wave, y, point[2] * girth + shear[2] * wave * wave])


class Strands:
    def __init__(self, count, weight=4.4, drag=2.3, drift=1.8, gap=0.12, firm=0.0):
        self.count, self.weight, self.drag, self.drift, self.gap, self.firm = count, weight, drag, drift, gap, firm
        self.roots, self.outward = np.zeros((count, 3)), np.zeros((count, 3))
        self.lengths = np.zeros(count)
        self.place = None
        self.guide = self.angle = self.curl = self.jet = 0.0
        self.wake = np.zeros(3)
        self.clock = 0.0

    def step(self, dt):
        if self.place is None:
            n = np.arange(10)[None, :, None]
            self.place = self.roots[:, None] + np.array([0, -1, 0]) * (self.lengths[:, None, None] / 9 * n) + self.outward[:, None] * 0.12 * n
            self.past = self.place.copy()
        self.clock += dt
        keep, s = math.exp(-self.drag * dt), np.arange(self.count)
        side = np.stack([self.outward[:, 2], 0 * s, -self.outward[:, 0]], 1)
        reach = self.lengths / 9
        wa, wb = np.sin(self.clock * 0.93 + s * 1.7), np.cos(self.clock * 0.71 + s * 2.3)
        firm = 1 - math.exp(-self.firm * dt)
        self.place[:, 0] = self.past[:, 0] = self.roots
        aim, pull = self.roots.copy(), 1 - math.exp(-self.guide * dt)
        down = np.array([0, -1.0, 0])
        for n in range(1, 10):
            t = n / 9
            now = self.place[:, n].copy()
            flow = self.outward * (np.sin(self.clock * 1.3 - t * 4.2 + s) * wb)[:, None] + side * (np.cos(self.clock * 1.1 - t * 3.6 + s * 0.7) * wa)[:, None]
            force = flow * self.drift + down * (self.weight + self.jet * (1 - t * 0.6)) + self.outward * (self.jet * 0.35 * (1 - t))
            next_ = now + (now - self.past[:, n]) * keep + self.wake * (1 - keep) * dt + force * dt * dt
            if pull > 0:
                a = math.radians(self.angle + self.curl * t)
                aim = aim + (self.outward * math.sin(a) + down * math.cos(a)) * reach[:, None]
                next_ += (aim - next_) * pull
            if n > 1: next_ += (self.place[:, n - 1] * 2 - self.place[:, n - 2] - next_) * firm * (1 - t * 0.75)
            self.past[:, n], self.place[:, n] = now, next_
        for _ in range(3):
            for n in range(1, 10):
                link = self.place[:, n] - self.place[:, n - 1]
                size = np.linalg.norm(link, axis=1)
                fix = link * ((size - reach) / np.maximum(size, 1e-4))[:, None]
                if n == 1: self.place[:, n] -= fix
                else:
                    self.place[:, n] -= fix * 0.55
                    self.place[:, n - 1] += fix * 0.45
        under = self.place[..., 1] < self.gap
        under[:, 0] = False
        self.place[..., 1] = np.where(under, self.gap, self.place[..., 1])
        self.past = np.where(under[..., None], self.past + (self.place - self.past) * 0.35, self.past)

    def pack(self, wide=1.0):
        data = np.zeros((240, 4), np.float32)
        data[:self.count * 10, :3] = self.place.reshape(-1, 3)
        data[:self.count * 10, 3] = wide
        return data


def wish(state, time, seconds=6.8):
    w = dict(hold=0, squeeze=0, lift=0, glow=1, ember=1, guide=0, angle=0, curl=0, vguide=0, vangle=0, spin=5, tremble=0, slump=0)
    if state == 'abre': w.update(hold=.85, squeeze=-.4, lift=-.7, glow=1.3, guide=7 * ease(0, 1.2, time), angle=lerp(12, 46, ease(0, 1.5, time)), curl=54, vguide=2.4, vangle=24, spin=14)
    if state == 'ciranda': w.update(hold=.8, squeeze=-.3 + .12 * math.sin(time * 5), lift=-.5, glow=1.5, ember=1.6, guide=4, angle=42 + 6 * math.sin(time * 1.9), curl=48, vguide=2, vangle=16)
    if state == 'puxa':
        c = ease(0, 1.6, time)
        w.update(hold=1, squeeze=.35 + .65 * c, lift=1.5 * c, glow=lerp(.55, 1.7, c * c), ember=1 + c, guide=5 * c, angle=-9, curl=-16, vguide=4 * c, vangle=-6, spin=5 + 60 * c, tremble=c)
    if state == 'solta':
        c = ease(.35, 1.4, time)
        w.update(hold=1, squeeze=lerp(-.62, -.2, c), lift=lerp(2.2, .9, c), glow=lerp(2, 1.1, c), ember=1.8, guide=lerp(9, 1.2, c), angle=84, curl=26, vguide=lerp(5, .8, c), vangle=46, spin=22)
    if state == 'raio': w.update(hold=.8, squeeze=.4, glow=1.8, ember=2, tremble=.6)
    if state == 'ninhada': w.update(hold=1, squeeze=.32 + .5 * math.sin(time * 15), lift=.6, glow=1.3, guide=1.5, angle=34, spin=80)
    if state == 'cansada': w.update(hold=.85, squeeze=-.42 + .05 * math.sin(time * 2.4), lift=-4.2, glow=.55 + .08 * math.sin(time * 3.1), ember=1.9 + .3 * math.sin(time * 6), vguide=3, vangle=40, spin=3, slump=5)
    if state == 'caida': w.update(hold=1, squeeze=-.55 + .04 * math.sin(time * 3), lift=-4.4 + .5 * math.exp(-time * 2.4) * math.sin(time * 9), glow=.35, ember=2.2, vguide=2.6, vangle=50, spin=0, slump=13)
    if state == 'furia':
        c = ease(.1, .8, time)
        w.update(hold=1, squeeze=lerp(.9, -.5, ease(.55, .8, time)) + .1 * math.sin(time * 20), lift=1.4 * c, glow=1 + 1.6 * c, ember=2, guide=6 * c, angle=78, curl=40, vguide=4 * c, vangle=44, spin=90, tremble=1)
    if state == 'roda': w.update(hold=.6, squeeze=.42, glow=1.35, ember=.6, spin=120)
    if state == 'coro':
        c = ease(0, seconds, time)
        w.update(hold=.75, squeeze=-.12 - .22 * c + .2 * math.sin(time * lerp(4, 11, c)), lift=-.8, glow=.95 + 1.1 * c * c, ember=.8 + c, spin=10 + 30 * c, tremble=.7 * c, guide=1.7 * ease(.1, .9, time), angle=9, vguide=1.5 * ease(.1, .9, time), vangle=7)
    return w


class Swimmer:
    def __init__(self):
        self.g = dict(hold=0.0, squeeze=0.0, lift=0.0, glow=1.0, ember=1.0, guide=0.0, angle=0.0, curl=0.0, vguide=0.0, vangle=0.0, spin=0.0, tremble=0.0, slump=0.0)
        self.q = [0.0] * 4
        self.sq = self.sqv = self.bob = self.bobv = self.spin = self.clock = self.beat = 0.0
        self.tilt, self.tiltv, self.swing, self.swingv = np.zeros(2), np.zeros(2), np.zeros(2), np.zeros(2)
        self.shear, self.shearv, self.last = np.zeros(3), np.zeros(3), np.zeros(3)
        self.pos, self.vel = np.array([0.0, hover, 0.0]), np.zeros(3)
        self.threads, self.veils = Strands(24), Strands(10, 3.6, 2.8, 2.3, 0.35)
        self.threads.lengths[:] = [lengths[i % 4] for i in range(24)]
        self.veils.lengths[:5], self.veils.lengths[5:] = 7.4, 5.0

    def step(self, state, time, going, dt, pace=4.6):
        self.clock += dt
        self.beat += dt / calm
        g, w = self.g, wish(state, time)
        goal = np.array(going, float) * pace * thrust(self.beat)
        self.vel = goal
        self.pos = self.pos + self.vel * dt
        rate = dict(squeeze=16, lift=3.4 if w['lift'] < g['lift'] else 4.6, glow=9, ember=3.6)
        for key in g:
            if key == 'angle' and w['guide'] < 0.01 or key == 'vangle' and w['vguide'] < 0.01: continue
            g[key] += (w[key] - g[key]) * (1 - math.exp(-rate.get(key, 6.5) * dt))
        natural = contraction(self.beat) * (1 if state == 'nada' else 0.82)
        aim = lerp(natural, g['squeeze'], g['hold'])
        self.sqv += ((aim - self.sq) * 420 - self.sqv * 30) * dt
        self.sq += self.sqv * dt
        self.q[0] = self.sq
        for i in range(1, 4): self.q[i] += (self.q[i - 1] - self.q[i]) * (1 - math.exp(-dt / 0.055))
        push = (self.vel - self.last) / dt
        size = np.linalg.norm(push)
        if size > 26: push *= 26 / size
        self.last = self.vel.copy()
        th = thrust(self.beat)
        self.bobv += (((th - 1) * 0.62 * (1 - g['hold'] * 0.75) - self.bob) * 9 - self.bobv * 3.2) * dt
        self.bob += self.bobv * dt
        k = 0.7 + 0.3 * th
        lean = np.array([np.clip(self.vel[2] * 2.3 * k + push[2] * 0.25, -20, 20) + g['slump'], np.clip(-self.vel[0] * 2.3 * k - push[0] * 0.25, -20, 20) + g['slump'] * 0.6])
        self.tiltv += ((lean - self.tilt) * 20 - self.tiltv * 5.5) * dt
        self.tilt += self.tiltv * dt
        lag = -self.vel * 0.085 - push * 0.022
        self.shearv += ((lag - self.shear) * 46 - self.shearv * 6.4) * dt
        self.shear += self.shearv * dt
        self.shear[1] = 0
        size = np.linalg.norm(self.shear)
        if size > 1.7: self.shear *= 1.7 / size
        drive = np.array([push[2] * 5, -push[0] * 5])
        self.swingv += (drive - self.swing * 13 - self.swingv * 0.9) * dt
        self.swing += self.swingv * dt
        size = np.linalg.norm(self.swing)
        if size > 42: self.swing *= 42 / size
        self.spin = (self.spin + g['spin'] * dt) % 360
        self.turn = euler(self.tilt[0], 0, self.tilt[1]) @ euler(0, self.spin, 0)
        self.at = self.pos + np.array([0, self.bob + g['lift'], 0])
        self.lag = euler(0, -self.spin, 0) @ self.shear
        for i in range(24):
            a = i * math.pi / 12
            way = np.array([math.sin(a), 0, math.cos(a)])
            rim = way * 5.5 + np.array([0, -0.38, 0]) if i % 2 == 0 else way * 6.42 + np.array([0, -1.22, 0])
            self.threads.roots[i] = self.at + self.turn @ bend(rim, self.q, self.lag)
            self.threads.outward[i] = self.turn @ way
        for i in range(10):
            inner = i < 5
            a = (i % 5 + (0.5 if inner else 1)) * 2 * math.pi / 5
            way = np.array([math.sin(a), 0, math.cos(a)])
            wide = 1 + 0.12 * g['vguide'] * 0.3 - 0.16 * max(0, self.q[2])
            self.veils.roots[i] = self.at + self.turn @ (way * (2.7 if inner else 3.5) * wide + self.lag * 0.4 + np.array([0, 0.15, 0]))
            self.veils.outward[i] = self.turn @ way
        jet = np.clip(self.sqv * 0.9, 0, 9)
        self.threads.jet, self.threads.guide, self.threads.angle, self.threads.curl = jet, g['guide'], g['angle'], g['curl']
        self.veils.jet, self.veils.guide, self.veils.angle = jet * 0.8, g['vguide'], g['vangle']
        move = (self.at - self.before) / dt if hasattr(self, 'before') else np.zeros(3)
        self.before = self.at.copy()
        self.threads.wake = self.threads.wake + (move * np.array([0.6, 0.86, 0.6]) - self.threads.wake) * (1 - math.exp(-14 * dt))
        self.veils.wake = self.threads.wake
        self.threads.step(dt)
        self.veils.step(dt)


def matrix(turn, at): return Matrix([[*turn[0], at[0]], [*turn[1], at[1]], [*turn[2], at[2]], [0, 0, 0, 1]])


class Theatre:
    def __init__(self, size):
        self.scene = Scene(size)
        assemble(self.scene)
        self.ground = self.scene.opaque[1]
        solid = self.scene.solid
        self.stone = batch(solid, [soup(torre, palette, (0.14, 0, 0, 0)), soup(torre.gloss, palette, (0.12, 0, 0, 0)), soup(torre.glow, palette, (1, 0, 0, 0))])
        self.metal = batch(solid, [soup(sineta, palette, (0.1, 0, 0, 0)), soup(sineta.gloss, palette, (0.1, 0, 0, 0)), soup(sineta.glow, palette, (1, 0, 0, 0)), soup(b.parts['Lume'].glow, palette, (1.6, 0, 0, 0))])
        self.kept = list(self.scene.clear)

    def draw(self, me, name, view, mood='caverna', fury=0.0):
        g = me.g
        place_ = matrix(me.turn, me.at)
        back = euler(0, -me.spin, 0)
        hang = back @ euler(me.swing[0] - me.tilt[0] * 0.55, 0, me.swing[1] - me.tilt[1] * 0.55)
        calm_ = back @ euler(me.shear[2] * 1.4, 0, -me.shear[0] * 1.4)
        def about(turn, pivot): return matrix(me.turn @ turn, me.at + me.turn @ (np.array(pivot) - turn @ np.array(pivot)))
        self.scene.opaque = [self.ground, (self.stone, about(calm_, (0, 2, 0))), (self.metal, about(hang, (0, 1.5, 0)))]
        heart = me.at + me.turn @ (np.array([0, 1.5, 0]) + hang @ np.array([0, -2.4, 0]))
        beat = me.beat % 1
        shared = dict(_Squeeze=tuple(me.q), _Shear=(*me.lag, 0), _Mood=(g['glow'], fury, 1, 0), _Beat=(beat * 1.55 - 0.08, (1 - g['hold'] * 0.6) * min(1, max(0, 1.4 - beat * 1.3)), 0, 0), _Heart=(*heart, g['ember']))
        self.scene.clear = []
        for paint, shape_, _, values, nodes, cull, write in self.kept:
            if paint is strand: self.scene.clear.append((paint, shape_, Matrix.Identity(4), {**values, '_Mood': shared['_Mood']}, me.veils.pack() if values.get('_Waves', 0) else me.threads.pack(), cull, write))
            else: self.scene.clear.append((paint, shape_, place_, {**values, **shared}, nodes, cull, write))
        k, e = g['glow'], g['ember']
        lamps = ((tuple(heart), 9.0, (9 * e, 5.6 * e, 2.6 * e)), ((me.at[0], me.at[1] + 1.6, me.at[2]), 7.0, (7.5, 4.6, 2.2)), ((me.at[0], me.at[1] - 1, me.at[2]), 34.0, (9 * k, 15 * k, 26 * k)))
        eye, focus, fov = view
        self.scene.shot(name, eye, focus, fov, me.clock, mood, lamps)


def spot(time):
    t = min(1, max(0, time / 3.6))
    turned = math.radians(560 * ease(0, 1, t))
    away = 14 * (1 - 0.42 * math.sin(t * math.pi * 3) * math.sin(t * math.pi))
    return np.array([math.sin(turned) * away, 0, math.cos(turned) * away])


def shuffle(clock): return (spot(clock + 1 / 60) - spot(clock)) * 60


def play(stage, tag, script, shots, start, end, going=(0, 0, 0), follow=True, view=((2, -1.5, 30), (0, -1.2, 0), 42)):
    me = Swimmer()
    dt, clock = 1 / 60, -4.0
    times = [start + (end - start) * i / (shots - 1) for i in range(shots)]
    k = 0
    while k < shots:
        state, since = 'nada', -4.0
        for at, name in script:
            if clock >= at: state, since = name, at
        if callable(going): me.step(state, clock - since, going(clock), dt, 1 / max(0.01, thrust(me.beat + dt / calm)))
        else: me.step(state, clock - since, going if state == 'nada' and clock >= -2.5 else (0, 0, 0), dt)
        clock += dt
        if clock < times[k]: continue
        center = me.pos if follow else np.array([0, hover, 0])
        stage.draw(me, '%s_%02d_%.2f' % (tag, k, times[k]), (tuple(center + np.array(view[0])), tuple(center + np.array(view[1])), view[2]))
        k += 1


if __name__ == '__main__':
    stage = Theatre((520, 560))
    plays = {
        'nada': ([(-9, 'nada')], 10, 0, calm, (1, 0, 0)),
        'parada': ([(-9, 'nada')], 8, 0, calm),
        'desce': ([(-9, 'nada')], 8, -3.9, -2.0),
        'ciranda': ([(0, 'abre'), (2.1, 'ciranda')], 10, 0, 3.0),
        'mare': ([(0, 'puxa'), (1.8, 'solta'), (3.75, 'raio')], 12, 0.2, 4.4),
        'ninhada': ([(0, 'ninhada')], 8, 0.1, 1.7),
        'cansada': ([(0, 'solta'), (0.8, 'cansada')], 10, 0.6, 3.4),
        'furia': ([(0, 'furia')], 10, 0, 2.3),
        'sinos': ([(0, 'roda'), (3.6, 'coro')], 16, 0.4, 8.0, shuffle),
        'caida': ([(0, 'coro'), (1.0, 'caida')], 10, 0.8, 3.4)
    }
    for name in [w for w in wanted if w in plays] or list(plays): play(stage, name, *plays[name])
    print('OK nado')
    sys.stdout.flush()
    os._exit(0)
