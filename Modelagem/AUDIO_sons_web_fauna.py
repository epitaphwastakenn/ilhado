from AUDIO_sons_web import *

short = { 'i': 'inat_', 'f': 'fsd_', 'g': 'glba_', 'n': 'nps_', 'o': 'noaa_', 'w': 'wc_' }
grizzly = 'nps_yell-YELLGrizzlyBearVocalizations20160520Android1'
roarer = 'nps_yell-YELLgrizzlyC20160626SM303143'
redfox = 'nps_yell-YELLMJ23200837redfox'
calf = 'nps_yell-YELLMJ23ElkCalf20051116'
gator = 'nps_nri-AlligatorEVER1'


def full(key):
    return short[key[0]] + key[2:] if key[1] == ':' else key


def trim(x, share=0.05, lead=0.02, trail=0.1):
    e = np.sqrt(np.convolve(x ** 2, np.ones(n(0.012)) / n(0.012), 'same'))
    spots = np.nonzero(e > e.max() * share)[0]
    return x[max(0, spots[0] - n(lead)):spots[-1] + n(trail)]


def soft(x, rise=0.012, fall=0.08):
    x = x.copy()
    a, b = min(n(rise), len(x) // 3), min(n(fall), len(x) // 2)
    x[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    x[-b:] *= np.cos(np.linspace(0, np.pi / 2, b)) ** 2
    return x


def cut(key, a, b, p=1.0, hp=90, lp=0, q=None, g=0.92, d=0, bend=0.0, rise=0.012, fall=0.09, share=0.05):
    key = full(key)
    x = tidy(key, a, b, q, g, pitch=p, bend=0) if q else web(key, a, b, p, bend)
    x = high(x, hp, 3)
    if lp: x = low(x, lp, 3)
    x = soft(trim(x, share), rise, fall)
    return unit(drive(unit(x), d) if d else x)


def voices(name, level, *takes, **options):
    A.oggFrom = 0.9
    save(name, [x if isinstance(x, np.ndarray) else cut(*x[:3], **(x[3] if len(x) > 3 else {})) for x in takes], level=level, fade=options.get('fade', 0.03))
    A.oggFrom = 5


def o(**options):
    return options


def air(x, amount=0.12, seconds=0.5, tone=2600):
    return unit(room(x, seconds, amount, tone))


def sea(x, tone=2600, amount=0.5, seconds=1.6):
    return unit(low(room(x, seconds, amount, 1500), tone, 2))


def puff(key, a, b, p=1.0, lp=0, hp=60):
    return cut(key, a, b, p=p, lp=lp, hp=hp, rise=0.02, fall=0.15)


def body(x, at, pitch=70, gain=0.5, length=0.4):
    return stack((x, 0, 1), (thud(length, pitch, length / 4), at, gain))


@sound('CowCalm', 'CowAlert', 'CowHurt')
def cow():
    voices('CowCalm', 0.2, ('f:163727', 0.1, 2.45), ('f:63618', 16.5, 19.1), ('f:58277', 0.3, 3.35, o(p=0.97)), ('f:84697', 0, 1.0, o(p=0.9)))
    voices('CowAlert', 0.23, ('f:365134', 4.4, 6.0), ('f:177253', 0.2, 2.35), ('f:177253', 5.6, 7.95))
    voices('CowHurt', 0.25, ('f:365134', 0.7, 2.05, o(p=1.1)), ('f:365134', 16.3, 17.75, o(p=1.06)), ('f:177253', 3.6, 5.2, o(p=1.14)))


@sound('PigCalm', 'PigAlert', 'PigHurt')
def pig():
    voices('PigCalm', 0.19, ('f:257858', 1.1, 1.75), ('f:257858', 3.1, 3.75), ('f:257858', 9.35, 10.1), ('f:257858', 12.5, 13.2), ('f:233173', 0.65, 1.6))
    voices('PigAlert', 0.23, ('f:352698', 0, 0.72), ('f:352698', 0.8, 1.35), ('f:352698', 1.58, 2.05), ('f:352698', 4.75, 5.5))
    voices('PigHurt', 0.24, ('f:344972', 3.05, 4.4, o(hp=200)), ('f:344972', 4.45, 5.6, o(hp=200)), ('f:344972', 6.1, 7.1, o(hp=200, p=1.06)))


@sound('SheepCalm', 'SheepAlert', 'SheepHurt', 'LambCalm')
def sheep():
    quiet = (13.5, 14.0)
    voices('SheepCalm', 0.2, ('f:57796', 8.25, 9.55), ('f:362283', 9.1, 9.95), ('f:362283', 11.65, 12.75), ('f:266687', 20.4, 21.6, o(hp=250)))
    voices('SheepAlert', 0.22, ('f:57796', 4.55, 5.5, o(p=1.05)), ('f:57796', 0.6, 1.9), ('f:57796', 18.9, 20, o(p=1.04)))
    voices('SheepHurt', 0.23, ('f:57796', 8.25, 9.55, o(p=1.24)), ('f:362283', 11.65, 12.75, o(p=1.26)), ('f:266687', 18.0, 18.8, o(p=1.2, hp=250)))
    voices('LambCalm', 0.19, ('f:62025', 0.6, 1.65, o(hp=300)), ('f:62025', 3.7, 4.35, o(hp=300)), ('f:62025', 11.0, 11.85, o(hp=300)), ('f:182509', 1.3, 2.25, o(hp=300)))


@sound('HenCalm', 'HenAlert', 'HenHurt', 'ChickPeep', 'RoosterCrow', 'RoosterAttack')
def hen():
    voices('HenCalm', 0.16, ('f:253649', 2.65, 4.4, o(hp=200)), ('f:253649', 8.95, 9.95, o(hp=200)), ('f:50358', 6.45, 7.7, o(hp=250)), ('f:50358', 7.6, 9.1, o(hp=250)), ('f:120587', 10.7, 12.4, o(hp=250, share=0.1)))
    voices('HenAlert', 0.21, ('f:120587', 2.15, 3.4, o(hp=250)), ('f:120587', 4.15, 5.75, o(hp=250)), ('f:120587', 6.4, 7.65, o(hp=250)), ('f:316921', 4.1, 5.1, o(hp=300)))
    voices('HenHurt', 0.23, ('f:120587', 7.15, 7.65, o(p=1.15, hp=300)), ('f:120587', 2.8, 3.35, o(p=1.2, hp=300)), ('f:316921', 7.0, 7.4, o(p=1.15, hp=300)))
    voices('ChickPeep', 0.13, ('f:116135', 0.05, 0.9, o(hp=2400, q=(8.9, 9.3))), ('f:116135', 2.3, 3.1, o(hp=2400, q=(8.9, 9.3))), ('f:116135', 6.9, 7.8, o(hp=2400, q=(8.9, 9.3))))
    voices('RoosterCrow', 0.22, ('f:149189', 1.6, 3.45), ('f:200339', 1.3, 3.25), ('f:351117', 0.15, 2.35), ('f:397027', 2.0, 3.95, o(hp=300)))
    out = []
    for a, b, p in ((2.8, 3.35, 0.84), (0.8, 1.2, 0.8), (7.15, 7.65, 0.82)):
        out.append(stack((cut('f:120587', a, b, p=p, hp=200), 0.06, 1), (flap(a), 0, 0.45)))
    voices('RoosterAttack', 0.23, *out)


def flap(seed, count=3, p=1.0, every=0.085):
    x = blank(0.2 + count * every)
    spots = beats('fsd_54190', 24, 0.3, 0.05)
    for k in range(count): put(x, high(speed(web('fsd_54190', spots[int(seed * 7 + k) % len(spots)] - 0.02, spots[int(seed * 7 + k) % len(spots)] + 0.11), p), 160), k * every, 0.9 - 0.15 * k)
    return unit(x)


def beats(key, count, share=0.3, gap=0.08):
    web(key, 0, 0.1)
    x = held[key]
    e = np.sqrt(np.convolve(x ** 2, np.ones(n(0.01)) / n(0.01), 'same'))[::44]
    order = np.argsort(-e)
    found = []
    for i in order:
        if e[i] < e.max() * share or len(found) >= count: break
        s = i * 44 / rate
        if s > 0.05 and s < len(x) / rate - 0.4 and all(abs(s - f) > gap for f in found): found.append(s)
    return found or [0.1]


@sound('HorseCalm', 'HorseAlert', 'HorseNeigh', 'HorseHurt')
def horse():
    voices('HorseCalm', 0.19, ('f:322449', 0.25, 1.2, o(hp=60)), ('f:322449', 1.75, 2.6, o(hp=60)), ('f:400702', 6.05, 6.85), ('f:400702', 17.6, 18.3), ('f:397236', 0.38, 0.95))
    voices('HorseAlert', 0.23, ('f:397236', 1.8, 2.4), ('f:32043', 1.15, 2.0), ('f:392307', 0.9, 1.6, o(hp=120)))
    voices('HorseNeigh', 0.25, *[air(cut(*x[:3], **x[3]), 0.1) for x in (('f:321950', 0.03, 2.4, o(hp=200)), ('f:321957', 0.1, 2.25, o(hp=200)), ('f:419231', 0.1, 2.6, o()), ('f:322445', 0.05, 1.7, o()))])
    voices('HorseHurt', 0.26, ('f:321957', 0.1, 1.05, o(p=1.1, hp=250, fall=0.2)), ('f:321950', 0.05, 1.1, o(p=1.08, hp=250, fall=0.2)), ('f:322445', 0.1, 1.3, o(p=1.18)))


@sound('ParrotCalm', 'ParrotAlert', 'ParrotHurt')
def parrot():
    voices('ParrotCalm', 0.16, ('f:56552', 0.1, 0.65, o(p=0.9, hp=400)), ('f:56552', 4.0, 4.35, o(p=0.86, hp=400)), ('f:56552', 6.6, 7.25, o(p=0.92, hp=400)), ('f:56552', 10.7, 11.45, o(p=0.94, hp=400)), ('f:56513', 0.6, 1.4, o(p=0.9, hp=400)))
    voices('ParrotAlert', 0.22, ('f:56513', 5.4, 6.15, o(hp=400)), ('f:56513', 2.3, 2.95, o(hp=400)), ('f:56513', 17.9, 18.85, o(hp=400)), ('i:2035751', 3.25, 4.45, o(hp=400)), ('i:2035751', 2.4, 3.0, o(hp=400)))
    voices('ParrotHurt', 0.23, ('f:56513', 8.45, 8.95, o(p=1.12, hp=500)), ('f:56513', 20.1, 20.75, o(p=1.1, hp=500)), ('f:56513', 12.0, 12.5, o(p=1.15, hp=500)))


@sound('JaguarCalm', 'JaguarAlert', 'JaguarHurt', 'JaguarAttack')
def jaguar():
    hush = (10.0, 10.9)
    saw = lambda a, b, p: body(cut('f:134780', a, b, p=p, hp=70, q=(0.28, 0.36), g=0.8, d=1.5), 0.05, 62, 0.25)
    voices('JaguarCalm', 0.2, cut('w:Jaguar_saw', 0.04, 1.3, p=0.9, hp=60), saw(2.68, 4.05, 0.92), saw(6.9, 8.25, 0.9), saw(9.2, 10.15, 0.88))
    growl = lambda a, b, c, e, p: stack((cut('f:97380', a, b, p=p, hp=55, d=1.6), 0, 1), (cut('f:262520', c, e, p=0.66, hp=60, lp=2600), 0.05, 0.6))
    voices('JaguarAlert', 0.24, growl(8.3, 9.0, 7.7, 9.3, 1.12), growl(9.3, 9.95, 18.5, 20.1, 1.05), growl(10.9, 11.6, 9.7, 10.5, 1.08))
    voices('JaguarHurt', 0.26, ('f:97381', 0.75, 1.65, o(p=1.06, hp=120, d=1.5)), ('f:223978', 10.3, 11.9, o(p=1.45, d=1.5)), ('f:97381', 4.15, 5.0, o(p=1.15, hp=120, d=1.5)))
    roar = lambda x, y, z: unit(drive(air(stack((x, 0, 1), (y, 0.04, 0.7), (z, 0, 0.35)), 0.16, 0.9), 1.6))
    voices('JaguarAttack', 0.3, roar(cut('f:97381', 4.1, 5.25, p=0.95, hp=80), cut('f:223978', 3.5, 5.4, p=1.25), cut('f:134780', 12.7, 13.3, p=0.8)), roar(cut('f:97380', 2.75, 4.2, p=1.16), cut('f:97381', 0.7, 1.7, hp=80), cut('f:262520', 5.6, 6.8, p=0.7)), roar(cut('f:97380', 6.85, 7.75, p=1.1), cut('f:97381', 2.85, 3.55, hp=80), cut('f:223978', 7.0, 8.7, p=1.3)), fade=0.2)


@sound('CapybaraCalm', 'CapybaraAlert', 'CapybaraHurt')
def capybara():
    purr = lambda a, b, p: unit(stack((cut('n:squirrel', a, b, p=p, hp=250, lp=3200, rise=0.08, fall=0.15), 0, 1), (cut('f:322449', 0.3, 1.0, p=1.5), 0.05, 0.25)))
    voices('CapybaraCalm', 0.14, purr(0.3, 0.62, 0.42), purr(1.2, 1.56, 0.46), purr(2.4, 2.66, 0.38), cut('i:566719', 4.15, 4.5, p=0.55, hp=300, fall=0.15))
    bark = lambda k, p: cut('i:1364388', 13.55 + 0.145 * k, 13.68 + 0.145 * k, p=p, hp=180)
    voices('CapybaraAlert', 0.22, cut('i:2008780', 2.75, 3.35, hp=350, q=(1.5, 2.5), g=0.95), stack((bark(0, 0.45), 0, 1), (cut('f:84697', 0.1, 0.35, p=2.0), 0, 0.5)), stack((bark(2, 0.48), 0, 1), (bark(3, 0.45), 0.34, 0.9), (cut('f:84697', 0.1, 0.35, p=2.1), 0, 0.45)))
    voices('CapybaraHurt', 0.23, ('f:344972', 4.5, 5.3, o(p=1.35, hp=300)), ('f:344972', 6.1, 6.9, o(p=1.4, hp=300)))


@sound('MonkeyCalm', 'MonkeyAlert', 'MonkeyHurt')
def monkey():
    voices('MonkeyCalm', 0.14, ('i:571762', 16.5, 17.9, o(hp=900, q=(12, 15))), ('i:571762', 29.5, 30.9, o(hp=900, q=(12, 15))), ('i:571765', 4.0, 5.4, o(hp=900, q=(9, 11), p=0.9)), ('i:571765', 30.1, 31.5, o(hp=900, q=(9, 11), p=0.9)))
    voices('MonkeyAlert', 0.21, ('i:1952385', 9.95, 10.45, o(hp=500)), ('i:1952385', 10.5, 11.05, o(hp=500)), ('i:1952385', 11.1, 11.75, o(hp=500)), ('i:571766', 3.65, 4.65, o(hp=500, q=(9, 11))))
    voices('MonkeyHurt', 0.22, ('i:1952385', 10.5, 11.0, o(p=1.2, hp=600)), ('i:571766', 0.9, 1.35, o(p=1.15, hp=500, q=(9, 11))), ('i:571766', 5.9, 6.35, o(p=1.2, hp=500, q=(9, 11))))


@sound('ArmadilloCalm', 'ArmadilloAlert', 'ArmadilloHurt')
def armadillo():
    sniff = lambda k, p: cut('fsd_331449', (2.02, 2.32)[k % 2], (2.24, 2.58)[k % 2], p=p * (1, 1.08, 0.94, 1.14, 0.98)[k], hp=300)
    voices('ArmadilloCalm', 0.13, *[stack((sniff(k, 1.15), 0, 1), (sniff(k + 1, 1.25), 0.3, 0.8), (cut('f:257858', 1.2, 1.6, p=1.7), 0.15, 0.25)) for k in range(4)])
    voices('ArmadilloAlert', 0.18, ('f:397236', 1.85, 2.2, o(p=1.7, hp=300)), ('f:397236', 0.4, 0.8, o(p=1.8, hp=300)))
    voices('ArmadilloHurt', 0.2, ('f:352698', 0.85, 1.3, o(p=1.7, hp=300)), ('f:352698', 1.6, 2.0, o(p=1.8, hp=300)))


@sound('CaimanCalm', 'CaimanAlert', 'CaimanHurt', 'CaimanAttack')
def caiman():
    voices('CaimanCalm', 0.2, ('i:435419', 5.0, 7.3, o(hp=45, lp=1200, fall=0.3)), ('i:435419', 10.9, 13.1, o(hp=45, lp=1200, fall=0.3)), (gator, 0.9, 3.2, o(hp=45, lp=1400, fall=0.3)))
    hiss = lambda a, p, points: shape(cut('f:415287', a, a + 1.3, p=p, hp=500, lp=7000, rise=0.05, fall=0.2), points)
    voices('CaimanAlert', 0.22, *[stack((hiss(a, p, ((0, 0), (0.15, 1), (0.6, 0.7), (1, 0))), 0, 1), (cut(gator, b, b + 1.2, p=1.1, hp=50, lp=1000, rise=0.1, fall=0.3), 0, 0.7)) for a, p, b in ((0.5, 0.75, 3.5), (1.8, 0.82, 11.2), (3.2, 0.7, 7.2))])
    voices('CaimanHurt', 0.25, (gator, 3.45, 4.3, o(p=1.3, hp=70, d=1.6)), (gator, 7.1, 7.9, o(p=1.35, hp=70, d=1.6)))
    snap = lambda k: stack((thud(0.3, 95, 0.05), 0.2, 0.9), (unit(take('ImpactWood', k)), 0.2, 0.9), (unit(take('BoneBreak', k)), 0.21, 0.4), (cut(gator, (3.45, 11.1, 19.1)[k], (4.4, 12.0, 20.0)[k], p=1.15, hp=50, d=2, fall=0.35), 0, 0.8), (unit(take('Splash', k)), 0.22, 0.35))
    voices('CaimanAttack', 0.3, snap(0), snap(1), snap(2), fade=0.15)


@sound('ToucanCalm', 'ToucanAlert')
def toucan():
    key = 'wc_Toco_Toucan_call_Ramphastos_toco_'
    voices('ToucanCalm', 0.17, (key, 1.3, 2.45, o(hp=350)), (key, 7.55, 8.35, o(hp=350)), ('i:1756628', 1.5, 3.05, o(hp=500)), ('i:1756628', 3.3, 4.2, o(hp=500)))
    voices('ToucanAlert', 0.21, (key, 8.8, 9.35, o(hp=350, p=1.08)), (key, 6.4, 6.95, o(hp=350, p=1.06)), ('i:1240299', 3.1, 3.75, o(hp=500)))


@sound('BoarCalm', 'BoarAlert', 'BoarHurt', 'BoarAttack')
def boar():
    voices('BoarCalm', 0.2, ('f:257858', 3.8, 4.4, o(p=0.8)), ('f:257858', 14.65, 15.15, o(p=0.78)), ('f:257858', 15.3, 15.8, o(p=0.8)), ('f:130783', 6.1, 6.6, o(p=0.78)))
    voices('BoarAlert', 0.24, ('f:352698', 0, 0.72, o(p=0.74, d=1.4)), ('f:352698', 4.75, 5.5, o(p=0.74, d=1.4)), ('f:130783', 15.05, 15.75, o(p=0.76, d=1.4)))
    voices('BoarHurt', 0.25, ('f:344972', 3.05, 4.1, o(p=0.82, hp=150)), ('f:344972', 4.9, 5.6, o(p=0.84, hp=150)), ('f:260640', 11.2, 12.15, o(p=0.85, hp=150)))
    voices('BoarAttack', 0.28, *[stack((cut('f:352698', a, b, p=0.7, d=2), 0, 1), (cut('f:260640', c, c + 1.0, p=0.76, hp=150), 0.03, 0.6), (thud(0.3, 75, 0.07), 0, 0.3)) for a, b, c in ((2.3, 3.2, 0.4), (3.35, 3.95, 20.6), (0.8, 1.35, 23.6))])


@sound('CrabCalm', 'CrabAlert', 'StepCrab')
def crab():
    voices('CrabCalm', 0.1, ('f:201228', 3.4, 4.0, o(hp=500, share=0.1)), ('f:201228', 4.9, 5.6, o(hp=500, share=0.1)), ('f:201228', 0.0, 0.7, o(hp=500, share=0.1)))
    voices('CrabAlert', 0.15, ('f:201228', 0.95, 1.55, o(hp=600, p=1.15, share=0.1)), ('f:201228', 2.0, 2.6, o(hp=600, p=1.2, share=0.1)), ('f:201228', 6.2, 6.8, o(hp=600, p=1.15, share=0.1)))
    voices('StepCrab', 0.09, *[stack((cut('f:201228', a, a + 0.07, p=1.5, hp=900, fall=0.03), 0, 1), (cut('f:201228', a + 0.09, a + 0.16, p=1.7, hp=900, fall=0.03), 0.05, 0.7)) for a in (1.0, 1.35, 2.05, 6.3, 7.1)])


@sound('BrownBearCalm', 'BrownBearAlert', 'BrownBearHurt', 'BrownBearAttack')
def brown_bear():
    low_end = lambda x: body(x, 0.06, 58, 0.25, 0.5)
    voices('BrownBearCalm', 0.19, ('f:210170', 7.35, 8.55, o(p=0.86, hp=60)), ('f:210170', 10.9, 11.95, o(p=0.84, hp=60)), ('f:210170', 15.65, 17.0, o(p=0.86, hp=60)), (grizzly, 26.1, 27.75, o(hp=60, fall=0.3)))
    voices('BrownBearAlert', 0.25, low_end(cut(grizzly, 16.25, 18.6, hp=60, fall=0.4, d=1.3)), low_end(cut(grizzly, 1.0, 3.4, hp=60, fall=0.3, d=1.3)), low_end(cut('f:210170', 13.8, 15.2, p=0.84, hp=60, d=1.5)))
    voices('BrownBearHurt', 0.28, ('f:210170', 0.2, 1.1, o(p=0.88, hp=70, d=1.5)), ('f:210170', 8.55, 9.3, o(p=0.86, hp=70, d=1.5)), (roarer, 3.2, 4.5, o(p=1.05, hp=70, d=1.6)))
    roar = lambda a, b, c, e, p: unit(drive(air(stack((cut(roarer, a, b, p=p, hp=55, fall=0.4), 0, 1), (cut('f:210170', c, e, p=0.78, hp=55), 0.02, 0.7), (thud(0.7, 48, 0.2), 0.03, 0.4)), 0.14, 1.1), 1.7))
    voices('BrownBearAttack', 0.32, roar(8.9, 11.4, 0.2, 1.1, 0.96), roar(25.3, 27.9, 8.55, 9.3, 0.94), roar(29.3, 31.9, 0.2, 1.1, 1.0), fade=0.25)


@sound('PolarBearCalm', 'PolarBearAlert', 'PolarBearHurt', 'PolarBearAttack')
def polar_bear():
    chuff = lambda a, b, p: body(cut('f:223978', a, b, p=p, hp=50, lp=3800), 0.05, 52, 0.25, 0.5)
    voices('PolarBearCalm', 0.19, chuff(16.95, 17.9, 0.8), chuff(18.0, 18.7, 0.78), chuff(22.3, 23.3, 0.76), cut('f:210170', 17.9, 19.2, p=0.72, hp=50))
    voices('PolarBearAlert', 0.25, *[stack((cut(grizzly, a, b, p=0.8, hp=50, fall=0.4, d=1.4), 0, 1), (cut('f:223978', c, e, p=0.72, hp=50), 0.1, 0.5)) for a, b, c, e in ((17.0, 19.0, 19.6, 20.5), (1.0, 2.8, 17.0, 17.9), (16.3, 18.0, 21.6, 22.3))])
    voices('PolarBearHurt', 0.28, (roarer, 3.2, 4.4, o(p=0.84, hp=55, d=1.7)), ('f:210170', 0.2, 1.1, o(p=0.72, hp=55, d=1.6)), (roarer, 12.45, 13.6, o(p=0.86, hp=55, d=1.6)))
    roar = lambda a, b, c, e: unit(drive(air(stack((cut(roarer, a, b, p=0.79, hp=45, fall=0.5), 0, 1), (cut('f:223978', c, e, p=0.8, hp=50), 0.05, 0.75), (thud(0.9, 42, 0.26), 0.03, 0.45)), 0.16, 1.3, 2200), 1.8))
    voices('PolarBearAttack', 0.32, roar(9.2, 11.3, 3.4, 5.4), roar(25.6, 27.7, 10.3, 12.0), roar(12.4, 14.0, 13.4, 15.1), fade=0.3)


@sound('ReindeerCalm', 'ReindeerAlert', 'ReindeerHurt')
def reindeer():
    groan = lambda a, b, p: cut('i:833908', a, b, p=p, hp=140, lp=4200, q=(5.9, 6.9), g=0.9)
    voices('ReindeerCalm', 0.18, groan(1.45, 2.2, 1.12), groan(2.5, 3.25, 1.1), groan(3.35, 3.95, 1.16), groan(5.05, 5.7, 1.14))
    voices('ReindeerAlert', 0.21, ('f:32043', 1.15, 1.95, o(p=0.9)), ('f:392307', 0.9, 1.6, o(p=0.92, hp=120)), stack((cut('f:397236', 1.8, 2.35, p=0.95), 0, 1), (groan(4.2, 4.7, 1.3), 0.28, 0.8)))
    voices('ReindeerHurt', 0.23, (calf, 0.2, 1.0, o(p=0.58)), (calf, 3.45, 4.25, o(p=0.56)), (calf, 6.85, 7.9, o(p=0.6, fall=0.25)))


@sound('ArcticFoxCalm', 'ArcticFoxAlert', 'ArcticFoxHurt')
def arctic_fox():
    voices('ArcticFoxCalm', 0.14, (redfox, 2.35, 3.0, o(p=1.18, hp=250)), ('i:133868', 4.05, 4.7, o(p=1.1, hp=350)), ('i:133868', 5.8, 6.4, o(p=1.15, hp=350)))
    voices('ArcticFoxAlert', 0.2, air(cut(redfox, 0.6, 1.2, p=1.15, hp=250)), air(cut(redfox, 4.2, 4.75, p=1.12, hp=250)), air(stack((cut(redfox, 2.35, 2.9, p=1.25, hp=250), 0, 1), (cut(redfox, 4.2, 4.75, p=1.2, hp=250), 0.42, 1))))
    voices('ArcticFoxHurt', 0.22, (redfox, 7.55, 8.15, o(p=1.32, hp=300)), (redfox, 0.6, 1.05, o(p=1.42, hp=300)))


@sound('HareAlert', 'HareHurt')
def hare():
    thump = lambda k: stack((unit(take('StepPaw', k)), 0, 0.8), (thud(0.2, 88, 0.04), 0, 0.9), (unit(take('StepPaw', k + 1)), 0.17, 0.5), (thud(0.2, 84, 0.04), 0.17, 0.6))
    voices('HareAlert', 0.17, thump(0), thump(2), thump(3))
    voices('HareHurt', 0.18, (calf, 0.25, 0.75, o(p=1.5, hp=500)), (calf, 3.55, 4.0, o(p=1.6, hp=500)))


@sound('SnowOwlCalm', 'SnowOwlAlert')
def snow_owl():
    hoot = lambda a, b, p: air(cut('f:194944', a, b, p=p, hp=200, lp=2200, q=(16, 18), g=0.95, fall=0.15), 0.25, 1.4, 1600)
    voices('SnowOwlCalm', 0.17, hoot(18.55, 19.35, 0.92), hoot(21.3, 22.05, 0.9), hoot(8.35, 9.3, 0.92), hoot(23.8, 24.5, 0.94))
    voices('SnowOwlAlert', 0.18, ('f:194944', 0.15, 1.3, o(p=1.1, hp=400)), ('f:194944', 1.8, 2.8, o(p=1.15, hp=400)), shape(cut('f:415287', 1.4, 2.2, p=1.05, hp=900, lp=8000), ((0, 0), (0.15, 1), (1, 0))))


@sound('SealCalm', 'SealAlert', 'SealHurt')
def seal():
    voices('SealCalm', 0.18, air(cut('i:1285833', 0.2, 1.45, hp=200, lp=3500, q=(6.9, 7.8), g=0.95, fall=0.2)), air(cut('i:1285833', 2.3, 4.3, hp=250, lp=3000, q=(6.9, 7.8), g=0.95, fall=0.3)), air(cut('i:521081', 0.2, 3.1, hp=380, lp=2600, q=(6.2, 6.6), g=0.95, fall=0.4)), air(cut('i:521084', 9.5, 11.0, hp=420, lp=3200, q=(3.4, 4.2), g=0.95, fall=0.2)))
    voices('SealAlert', 0.22, ('i:1705590', 0.1, 1.0, o(hp=120)), ('i:612976', 3.3, 5.1, o(hp=200, q=(5.8, 6.6), fall=0.25)), ('i:612976', 4.45, 5.3, o(hp=200, p=1.12, q=(5.8, 6.6), fall=0.2)))
    voices('SealHurt', 0.23, ('i:521084', 10.5, 11.7, o(p=1.3, hp=350, q=(3.4, 4.2), fall=0.2)), ('i:612976', 4.45, 5.2, o(p=1.3, hp=250, q=(5.8, 6.6))))


@sound('SeaLionCalm', 'SeaLionAlert', 'SeaLionHurt', 'SeaLionAttack')
def sea_lion():
    hush = (1.45, 1.95)
    barks = lambda a, b, p=1.0: air(cut('i:581289', a, b, p=p, hp=190, q=hush, g=0.95, d=1.3, fall=0.15), 0.12)
    voices('SeaLionCalm', 0.22, barks(2.8, 5.15), barks(6.15, 8.0, 0.97), barks(8.8, 10.3, 1.03), barks(13.35, 14.95, 0.95))
    steller = lambda a, b, p=1.0: air(cut('i:196687', a, b, p=p, hp=90, q=(4.25, 4.7), g=0.9, d=1.4, fall=0.2), 0.12)
    voices('SeaLionAlert', 0.25, steller(6.95, 7.75), steller(7.8, 8.6, 1.05), barks(6.15, 7.35, 1.1), steller(11.2, 11.6, 0.98))
    voices('SeaLionHurt', 0.25, ('i:647570', 0.83, 1.2, o(p=1.08, hp=200)), ('i:647570', 3.7, 4.3, o(p=1.05, hp=200)), ('i:647570', 2.72, 3.1, o(p=1.1, hp=250)))
    roar = lambda a, b, p, c: unit(drive(air(stack((cut('i:517463', a, b, p=p, hp=70, q=(3.0, 4.0), fall=0.2), 0, 1), (cut('i:196687', c, c + 1.5, p=0.9, hp=80, q=(4.25, 4.7)), 0.02, 0.6), (thud(0.5, 60, 0.12), 0.02, 0.3)), 0.14, 0.9), 1.6))
    voices('SeaLionAttack', 0.3, roar(1.05, 2.75, 0.95, 4.9), roar(5.8, 6.75, 0.92, 10.0), roar(1.05, 2.1, 1.04, 5.4), fade=0.15)


@sound('PenguinCalm', 'PenguinAlert', 'PenguinHurt')
def penguin():
    voices('PenguinCalm', 0.17, ('i:364474', 1.0, 2.0, o(hp=250)), ('i:901253', 1.85, 2.4, o(hp=300)), ('i:901253', 2.5, 3.65, o(hp=300)), ('i:2057973', 9.8, 11.1, o(hp=220, q=(18.5, 20.3), g=0.95)))
    voices('PenguinAlert', 0.21, ('i:364474', 2.2, 3.1, o(hp=250)), ('i:364474', 3.3, 4.15, o(hp=250)), ('i:901253', 12.1, 13.2, o(hp=250)), ('i:2057973', 12.95, 14.3, o(hp=220, fall=0.3, q=(18.5, 20.3), g=0.95)))
    voices('PenguinHurt', 0.22, ('i:364474', 2.2, 2.7, o(p=1.25, hp=300)), ('i:364474', 3.3, 3.75, o(p=1.3, hp=300)), ('i:901253', 13.35, 13.8, o(p=1.2, hp=300)))


@sound('CamelCalm', 'CamelAlert', 'CamelHurt')
def camel():
    key = 'f:57181'
    voices('CamelCalm', 0.19, (key, 0.55, 1.7, o(p=0.82, lp=3200, fall=0.3)), (key, 1.7, 2.85, o(p=0.8, lp=3200, rise=0.06, fall=0.25)), stack((cut(key, 2.7, 3.55, p=0.78, lp=2800, rise=0.05), 0.25, 1), (cut('f:322449', 0.3, 1.1, p=0.8), 0, 0.7)))
    voices('CamelAlert', 0.24, (key, 0.0, 3.6, o(p=0.95)), (key, 0.55, 2.3, o(p=1.02, fall=0.3)), (key, 1.9, 3.6, o(p=0.9, rise=0.04)))
    voices('CamelHurt', 0.26, (key, 0.55, 1.6, o(p=1.2, fall=0.25)), (key, 2.4, 3.55, o(p=1.18, rise=0.03)))


@sound('FennecCalm', 'FennecAlert', 'FennecHurt')
def fennec():
    voices('FennecCalm', 0.12, ('i:566719', 5.6, 6.2, o(p=0.85, hp=900)), ('i:566719', 0.4, 1.0, o(p=0.8, hp=900)), (redfox, 2.35, 2.9, o(p=1.7, hp=500)))
    yap = lambda a, p: cut(redfox, a, a + 0.38, p=p, hp=450, fall=0.06)
    voices('FennecAlert', 0.18, stack((yap(0.62, 1.7), 0, 1), (yap(4.22, 1.8), 0.24, 0.9), (yap(2.38, 1.75), 0.46, 0.9)), stack((yap(7.6, 1.65), 0, 1), (yap(0.62, 1.75), 0.26, 0.85)), yap(4.22, 1.6))
    voices('FennecHurt', 0.2, yap(7.6, 2.0), yap(0.62, 2.1))


@sound('OryxCalm', 'OryxAlert', 'OryxHurt', 'OryxAttack')
def oryx():
    voices('OryxCalm', 0.16, ('f:322449', 1.75, 2.6, o(p=1.12, hp=80)), ('i:833908', 2.5, 3.25, o(p=0.86, hp=110, lp=3200, q=(5.9, 6.9))), ('f:400702', 6.05, 6.8, o(p=0.9)))
    voices('OryxAlert', 0.21, ('i:349238', 0.25, 0.65, o(hp=250)), ('i:349238', 3.15, 3.55, o(hp=250)), ('f:32043', 1.15, 1.9, o(p=1.05)))
    voices('OryxHurt', 0.23, ('f:177253', 1.2, 2.3, o(p=1.5)), ('f:177253', 6.7, 7.6, o(p=1.55)))
    voices('OryxAttack', 0.25, body(cut('f:397236', 1.8, 2.4, p=0.8), 0.02, 66, 0.4), body(cut('f:32043', 1.15, 1.95, p=0.8), 0.02, 64, 0.4))


@sound('MeerkatCalm', 'MeerkatAlert', 'MeerkatHurt')
def meerkat():
    voices('MeerkatCalm', 0.1, ('n:squirrel', 0.3, 0.62, o(p=0.62, hp=500, lp=6000, fall=0.1)), ('i:566719', 7.0, 7.45, o(p=0.72, hp=800)), ('i:566719', 8.1, 8.4, o(p=0.66, hp=800)), ('n:squirrel', 2.2, 2.42, o(p=0.55, hp=500, lp=6000, fall=0.1)))
    voices('MeerkatAlert', 0.19, ('i:1364388', 13.45, 14.75, o(hp=500, p=0.92)), ('n:otter', 2.15, 2.45, o(hp=700, p=0.9)), ('i:1364388', 13.9, 14.75, o(hp=500)))
    voices('MeerkatHurt', 0.2, ('n:otter', 4.85, 5.15, o(hp=700, p=1.15)), ('n:otter', 6.9, 7.2, o(hp=700, p=1.1)))


@sound('HyenaCalm', 'HyenaAlert', 'HyenaHurt', 'HyenaAttack')
def hyena():
    whoop = lambda key, a, b, q, p=1.0: air(cut(key, a, b, p=p, hp=230, lp=1900, q=q, g=0.97, rise=0.05, fall=0.2), 0.22, 1.5, 1800)
    voices('HyenaCalm', 0.2, whoop('i:2229970', 2.7, 4.2, (32, 35)), whoop('i:2229970', 6.8, 8.4, (32, 35)), whoop('i:1557042', 21.0, 23.6, (55, 60)), whoop('i:1557042', 32.6, 35.1, (55, 60)))
    bits = [cut('i:1557042', a, a + 0.2, p=2.0, hp=420, lp=4200, q=(55, 60), g=0.97, rise=0.01, fall=0.05) for a in (21.9, 22.2, 33.3, 33.6, 22.5)]
    def giggle(seed, count):
        pick = np.random.default_rng(seed)
        x = blank(0.5 + count * 0.15)
        at = 0
        for k in range(count):
            put(x, speed(bits[pick.integers(len(bits))], pick.uniform(0.88, 1.05) * (1.12 if k % 3 == 1 else 1)), at, 1 - 0.05 * k)
            at += pick.uniform(0.11, 0.17)
        return air(trim(x), 0.14, 0.7)
    voices('HyenaAlert', 0.21, giggle(3, 7), giggle(5, 9), giggle(8, 6))
    voices('HyenaHurt', 0.23, (redfox, 0.6, 1.1, o(p=0.72)), (redfox, 7.55, 8.1, o(p=0.7)))
    voices('HyenaAttack', 0.27, ('f:262520', 5.65, 6.8, o(p=0.82, d=1.6)), ('f:262520', 2.15, 3.0, o(p=0.84, d=1.6)), ('f:434049', 5.95, 6.9, o(p=0.9, d=1.6)))


@sound('RattlesnakeWarn', 'RattlesnakeStrike', 'RattlesnakeHurt')
def rattlesnake():
    warn = lambda key, a, b: shape(cut(key, a, b, hp=1800, rise=0.1, fall=0.3), ((0, 0.1), (0.12, 0.8), (0.3, 1), (0.8, 0.95), (1, 0)))
    voices('RattlesnakeWarn', 0.19, warn('i:1198998', 0.9, 3.2), warn('i:2031960', 1.2, 3.6), warn('i:1164985', 0.9, 3.1), warn('i:479966', 0.9, 3.0))
    hiss = lambda a, p: shape(cut('f:415287', a, a + 0.6, p=p, hp=1400), ((0, 0), (0.06, 1), (0.3, 0.5), (1, 0)))
    voices('RattlesnakeStrike', 0.25, *[stack((hiss(a, 1.25), 0, 1), (unit(take('Swing', k)), 0.03, 0.45), (unit(take('EnemyAttack', k)), 0.12, 0.45)) for k, a in enumerate((0.6, 2.0, 3.4))])
    voices('RattlesnakeHurt', 0.2, hiss(1.2, 1.5), hiss(2.7, 1.6))


@sound('VultureCalm', 'VultureAlert')
def vulture():
    woof = lambda a, b, p=1.0: cut('i:2240107', a, b, p=p, hp=420, q=(20.2, 21.5), g=0.9)
    voices('VultureCalm', 0.15, woof(0.9, 1.9), woof(2.2, 3.4), woof(12.3, 13.1), cut('w:Turkey_Vulture', 18.45, 19.0, hp=300, q=(16, 18)))
    grate = lambda a, p: shape(cut('f:415287', a, a + 0.9, p=p, hp=350, lp=5200), ((0, 0), (0.2, 1), (0.7, 0.6), (1, 0)))
    voices('VultureAlert', 0.2, stack((grate(0.5, 0.7), 0, 1), (woof(0.9, 1.9, 0.9), 0.1, 0.8)), stack((grate(2.4, 0.66), 0, 1), (flap(3, 3, 0.7, 0.16), 0.1, 0.7)))


@sound('SunLizardCalm', 'SunLizardAlert')
def sun_lizard():
    voices('SunLizardCalm', 0.12, ('f:351301', 1.12, 1.35, o(p=1.5, hp=500)), stack((cut('f:351301', 3.78, 3.98, p=1.6, hp=500), 0, 1), (cut('f:351301', 6.38, 6.55, p=1.7, hp=500), 0.16, 0.7)), cut('i:943482', 4.72, 5.1, p=1.5, hp=500))
    voices('SunLizardAlert', 0.17, shape(cut('f:415287', 0.8, 1.5, p=1.35, hp=1500), ((0, 0), (0.1, 1), (1, 0))), cut('f:213842', 0.3, 0.9, p=1.7, hp=600, fall=0.2))


@sound('AxolotlCalm', 'AxolotlAlert')
def axolotl():
    wet_room = lambda x: unit(room(x, 1.1, 0.3, 2600))
    coo = lambda a, b, p: cut('i:566719', a, b, p=p, hp=250, lp=3500, rise=0.04, fall=0.15)
    voices('AxolotlCalm', 0.13, *[wet_room(stack((unit(take('Bubbles', k)), 0, 0.55), (coo(a, a + 0.35, p), 0.15, 0.8))) for k, (a, p) in enumerate(((4.15, 0.42), (5.62, 0.46), (7.05, 0.4)))])
    voices('AxolotlAlert', 0.17, *[wet_room(stack((coo(a, a + 0.3, 0.62), 0, 1), (unit(take('Splash', k)), 0.05, 0.35))) for k, a in enumerate((4.15, 2.15))])


@sound('GeodeBeetleCalm', 'GeodeBeetleAlert')
def geode_beetle():
    click = lambda a, b, p: cut('f:201228', a, b, p=p, hp=200, share=0.1)
    voices('GeodeBeetleCalm', 0.13, *[unit(room(stack((click(a, a + 0.5, 0.6), 0, 1), (unit(take('CrystalCrawl', k)), 0.1, 0.45)), 0.8, 0.2, 3500)) for k, a in enumerate((3.4, 4.9, 6.2))])
    voices('GeodeBeetleAlert', 0.19, *[unit(room(stack((click(a, a + 0.55, 0.8), 0, 1), (unit(take('BugChitter', k)), 0, 0.5), (unit(take('CrystalCrawl', k + 2)), 0.05, 0.6)), 0.8, 0.2, 3500)) for k, a in enumerate((0.95, 2.0))])


@sound('MossSnailCalm', 'MossSnailAlert')
def moss_snail():
    goo = lambda k, p: low(speed(unit(take('StepHop', k)), p), 1800)
    voices('MossSnailCalm', 0.12, *[unit(room(stack((goo(k, 0.5), 0, 1), (goo(k + 1, 0.42), 0.35, 0.8), (cut('f:322449', 0.3, 1.0, p=0.62, lp=900), 0.1, 0.4)), 0.9, 0.2, 1800)) for k in range(3)])
    voices('MossSnailAlert', 0.17, *[unit(room(stack((goo(k, 0.8), 0, 1), (shape(cut('f:415287', 0.8 + k, 1.6 + k, p=0.7, hp=300, lp=3000), ((0, 0), (0.2, 1), (1, 0))), 0.04, 0.4)), 0.7, 0.2, 2000)) for k in range(2)])


@sound('LumeEelCalm', 'LumeEelAttack')
def lume_eel():
    hum = lambda f, k: unit(low(high(np.sin(2 * np.pi * np.cumsum(f * (1 + 0.04 * np.sin(2 * np.pi * 3 * t(1.6)))) / rate) * (0.5 + 0.5 * np.sin(2 * np.pi * 23 * t(1.6))), 60), 900))
    moan = lambda a, b: cut('g:Humpback_whale_moo_etc_25Sep01_0840', a, b, p=0.8, hp=60, lp=900, q=(20, 23), rise=0.2, fall=0.4)
    voices('LumeEelCalm', 0.17, *[sea(soft(stack((moan(a, a + 1.5), 0, 1), (hum(f, 1), 0.1, 0.3)), 0.2, 0.5), 1500) for a, f in ((0.3, 92), (24.3, 84), (13.0, 101))], fade=0.4)
    voices('LumeEelAttack', 0.27, *[stack((unit(take('ElectricArc', k)), 0.05, 0.9), (cut('f:213842', 0.2, 1.4, p=0.62, hp=70), 0, 0.8), (unit(take('SplashBig', k)), 0.05, 0.4)) for k in range(3)], fade=0.15)


@sound('DolphinCalm', 'DolphinAlert', 'DolphinBlow')
def dolphin():
    pip = lambda a, b, p: cut('o:Tutr_dolphin', a, b, p=p, hp=900, q=(3.0, 4.5), g=0.95, rise=0.03, fall=0.06)
    whistle = lambda a, b, p: cut('o:Stfr_dolphin', a, b, p=p, hp=1700, q=(0.5, 1.1), g=0.95, rise=0.05, fall=0.1)
    clicks = lambda a, b: cut('g:2832079a', a, b, p=1.0, hp=1500, q=(6, 9), g=0.97, share=0.1)
    voices('DolphinCalm', 0.14, sea(whistle(3.05, 4.0, 0.46), 9000, 0.25, 0.8), sea(stack((pip(0.15, 0.36, 0.7), 0, 1), (pip(1.24, 1.42, 0.8), 0.38, 0.9), (clicks(11.5, 12.4), 0.6, 0.5)), 9000, 0.25, 0.8), sea(whistle(2.35, 2.9, 0.42), 9000, 0.25, 0.8), sea(stack((clicks(17.0, 18.2), 0, 0.8), (whistle(3.05, 3.7, 0.5), 0.5, 1)), 9000, 0.25, 0.8))
    voices('DolphinAlert', 0.19, sea(stack((pip(0.15, 0.36, 0.9), 0, 1), (pip(0.15, 0.36, 1.0), 0.2, 1), (pip(1.24, 1.42, 0.95), 0.4, 1)), 9000, 0.2, 0.6), sea(whistle(3.05, 3.9, 0.58), 9000, 0.2, 0.6))
    voices('DolphinBlow', 0.2, stack((cut('i:900064', 1.55, 2.0, p=1.7, hp=300), 0, 0.6), (cut('f:397236', 1.85, 2.3, p=1.2, hp=300), 0, 1)), stack((cut('i:900065', 1.0, 1.5, p=1.6, hp=300), 0, 0.5), (cut('f:397236', 0.4, 0.85, p=1.15, hp=300), 0, 1)))


@sound('WhaleSong', 'WhaleCall', 'WhaleBlow', 'WhaleSlap')
def whale():
    key = 'o:Meno_humpback'
    song = lambda *spans: sea(stack(*[(cut(key, a, b, hp=90, lp=3800, rise=0.15, fall=0.5, p=p), at, g) for a, b, p, at, g in spans]), 3200, 0.55, 2.6)
    voices('WhaleSong', 0.2, song((1.2, 4.6, 0.95, 0, 1), (6.2, 11.0, 0.95, 4.2, 0.9)), song((20.5, 28.8, 0.96, 0, 1)), song((30.7, 33.0, 0.94, 0, 1), (33.8, 36.0, 0.94, 2.8, 1), (38.2, 40.6, 0.94, 5.4, 0.9)), song((47.0, 49.4, 0.92, 0, 1), (50.6, 53.5, 0.92, 3.2, 1)), fade=1.2)
    voices('WhaleCall', 0.22, sea(cut(key, 17.0, 19.0, hp=90, p=0.9, rise=0.08, fall=0.4), 3200), sea(cut(key, 43.5, 45.4, hp=90, p=0.9, rise=0.08, fall=0.4), 3200), sea(cut('n:nri-HumpbackGLBA', 2.5, 3.2, hp=90, lp=1600, p=0.8, q=(1.6, 2.3), fall=0.2), 2000), sea(cut('g:cde82ded', 19.3, 21.1, hp=100, lp=2600, q=(10, 16), fall=0.3), 2800), fade=0.6)
    def blow(a, b, p, key, c, e):
        hiss = shape(high(low(pink(2.4), 3600), 240), ((0, 0), (0.05, 1), (0.25, 0.75), (0.6, 0.25), (1, 0)))
        real = cut(key, a, b, p=p, hp=90, rise=0.03, fall=0.3)
        spray = shape(cut('f:376799', c, e, hp=900, fall=0.5), ((0, 0), (0.15, 0.6), (1, 0)))
        return air(stack((real, 0, 1), (unit(hiss), 0.02, 0.55), (cut('f:397236', 1.85, 2.35, p=0.45, hp=60), 0, 0.8), (spray, 0.4, 0.3)), 0.22, 1.4, 2400)
    voices('WhaleBlow', 0.26, blow(1.3, 2.25, 0.72, 'i:900064', 0.5, 3.0), blow(0.95, 1.6, 0.6, 'i:900065', 5.0, 7.5), blow(1.3, 2.25, 0.62, 'i:900064', 18.7, 21.0), fade=0.4)
    slap = lambda k: air(stack((thud(1.1, 46, 0.25), 0, 1), (low(unit(take('ExplosionFar', k)), 500), 0, 0.5), (speed(unit(take('SplashBig', k)), 0.6), 0.01, 1), (speed(unit(take('SplashBig', k + 1)), 0.5), 0.22, 0.7), (cut('f:376799', 18.7, 21.8, hp=200, fall=1.0), 0.3, 0.5)), 0.2, 1.6, 2000)
    voices('WhaleSlap', 0.3, slap(0), slap(1), slap(2), fade=0.6)


@sound('OrcaCall', 'OrcaAlert', 'NarwhalCall', 'ManateeCall')
def orca():
    call = lambda a, b, p=1.0: sea(cut('i:710312', a, b, p=p, hp=350, rise=0.03, fall=0.15), 6500, 0.35, 1.4)
    far = lambda a, b, p=1.0: sea(cut('g:d708efda', a, b, p=p, hp=350, q=(8, 9.8), g=0.95, rise=0.05, fall=0.2), 5500, 0.35, 1.4)
    voices('OrcaCall', 0.18, call(1.2, 2.55), call(6.3, 7.9), far(2.7, 4.1), far(10.3, 11.9), fade=0.3)
    voices('OrcaAlert', 0.2, call(1.2, 1.75, 1.12), call(1.75, 2.55, 1.1), far(2.9, 3.9, 1.15), fade=0.2)
    white_whale = lambda a, b, p: sea(cut('o:Dele_beluga', a, b, p=p, hp=700, q=(6, 8), g=0.95, rise=0.04, fall=0.15), 6500, 0.35, 1.2)
    click = lambda a, b: cut('g:2832079a', a, b, p=0.8, hp=1200, q=(6, 9), g=0.97, share=0.1)
    voices('NarwhalCall', 0.15, white_whale(18.6, 19.5, 0.8), white_whale(19.6, 20.6, 0.78), sea(click(24.9, 27.0), 7000, 0.3, 1.0), white_whale(17.6, 18.5, 0.82), fade=0.2)
    squeak = lambda a, p: sea(cut('n:otter', a, a + 0.3, p=p, hp=450, lp=6000, rise=0.03, fall=0.08), 4500, 0.25, 0.8)
    voices('ManateeCall', 0.13, squeak(2.15, 0.62), squeak(4.85, 0.58), sea(stack((cut('n:otter', 2.15, 2.45, p=0.7, hp=450, lp=6000), 0, 1), (cut('n:otter', 6.9, 7.2, p=0.64, hp=450, lp=6000), 0.35, 0.8)), 4500, 0.25, 0.8))


@sound('TurtleBreath', 'SharkPass', 'SharkAttack', 'RaySweep', 'JellySting', 'OctopusInk', 'SeaHurt')
def sea_life():
    breath = lambda a, b, p: cut('f:400702', a, b, p=p, hp=120, lp=3800, rise=0.05, fall=0.25)
    voices('TurtleBreath', 0.13, breath(6.05, 6.85, 0.72), breath(17.6, 18.3, 0.68))
    sweep = lambda k, p, lp: unit(low(speed(unit(take('DiveStroke', k)), p), lp))
    voices('SharkPass', 0.18, *[stack((sweep(k, 0.5, 420), 0, 1), (sweep(k + 1, 0.42, 300), 0.15, 0.7)) for k in range(3)], fade=0.4)
    bite = lambda k: stack((unit(take('SplashBig', k)), 0, 0.8), (thud(0.4, 80, 0.07), 0.06, 1), (unit(take('BoneBreak', k)), 0.08, 0.6), (unit(take('ImpactFlesh', k)), 0.07, 0.7), (cut('f:223978', 19.6, 20.5, p=0.62, hp=45, lp=900), 0, 0.5))
    voices('SharkAttack', 0.3, bite(0), bite(1), bite(2), fade=0.2)
    voices('RaySweep', 0.13, *[sweep(k, 0.68, 700) for k in range(3)], fade=0.3)
    voices('JellySting', 0.19, *[stack((high(unit(take('ElectricArc', k)), 900)[:n(0.35)], 0, 0.6), (unit(take('Bubbles', k)), 0.03, 0.7)) for k in range(3)], fade=0.15)
    ink = lambda k: stack((low(cut('f:167454', 0.3 + k, 1.1 + k, p=0.8), 2500), 0, 0.7), (unit(take('Bubbles', k)), 0.05, 0.8), (sweep(k, 0.9, 1200), 0, 0.8))
    voices('OctopusInk', 0.19, ink(0), ink(1), fade=0.3)
    voices('SeaHurt', 0.2, *[stack((low(unit(take('ImpactFlesh', k)), 1600), 0, 1), (unit(take('Bubbles', k + 1)), 0.04, 0.6), (sweep(k, 1.1, 1500), 0.02, 0.5)) for k in range(3)], fade=0.15)


@sound('WingFlap', 'WingBurst', 'StepBird', 'StepHoof', 'StepHoofGallop', 'StepHoofSmall', 'StepFlipper')
def moves():
    voices('WingFlap', 0.14, *[flap(k * 0.45, 1) for k in range(5)], fade=0.05)
    voices('WingBurst', 0.2, *[flap(k + 0.3, 8, 0.95, 0.075) for k in range(3)], fade=0.1)
    hoof = [cut('fsd_362959', s - 0.02, s + 0.16, hp=90, fall=0.06) for s in beats('fsd_362959', 12, 0.25, 0.3)]
    road = [cut('fsd_165532', s - 0.02, s + 0.14, hp=70, fall=0.05) for s in beats('fsd_165532', 12, 0.35, 0.12)]
    ground = lambda k: unit(take('Footstep', k))
    voices('StepHoof', 0.17, *[stack((hoof[k], 0, 0.9), (thud(0.16, 92 + 7 * k, 0.026), 0, 0.5), (speed(ground(k), 0.9 + 0.05 * k), 0.005, 0.7)) for k in range(5)], fade=0.04)
    voices('StepHoofGallop', 0.21, *[stack((road[k], 0, 1), (thud(0.2, 78 + 6 * k, 0.038), 0, 0.6), (speed(ground(k), 0.85 + 0.05 * k), 0.01, 0.6)) for k in range(5)], fade=0.04)
    voices('StepHoofSmall', 0.12, *[stack((speed(hoof[k + 1], 1.5), 0, 0.5), (thud(0.1, 130 + 6 * k, 0.018), 0, 0.5), (speed(ground(k), 1.25), 0.003, 0.7)) for k in range(5)], fade=0.03)
    voices('StepBird', 0.08, *[high(speed(unit(take('StepGravel', k)), 1.7), 500)[:n(0.12)] for k in range(5)], fade=0.04)
    slap = lambda k: stack((low(unit(take('StepWater', k)), 2400), 0.05, 0.35), (thud(0.22, 74, 0.05), 0.02, 0.8), (speed(low(unit(take('StepGravel', k)), 2600), 0.55), 0, 0.9), (cut('f:265109', 0.1, 0.5, p=0.8), 0.04, 0.3))
    voices('StepFlipper', 0.18, *[slap(k) for k in range(4)], fade=0.12)


@sound('GrazeChew', 'BeastChew', 'BeastDrink')
def eating():
    bites = sorted(beats('fsd_423307', 18, 0.35, 0.25))
    grass = sorted(beats('fsd_365138', 18, 0.35, 0.3))
    voices('GrazeChew', 0.12, *[stack((cut('fsd_365138', grass[3 * k] - 0.1, grass[3 * k] + 0.28, hp=250), 0, 1), (cut('fsd_423307', bites[3 * k] - 0.1, bites[3 * k] + 0.25, hp=150), 0.33, 0.7)) for k in range(4)])
    voices('BeastChew', 0.17, *[stack((cut('fsd_423307', bites[3 * k + 1] - 0.1, bites[3 * k + 1] + 0.25, p=0.72, hp=90), 0, 1), (speed(unit(take('ImpactFlesh', k)), 0.8), 0.02, 0.35), (cut('fsd_423307', bites[3 * k + 2] - 0.1, bites[3 * k + 2] + 0.25, p=0.7, hp=90), 0.36, 0.8)) for k in range(4)])
    lap = lambda k, p: speed(unit(take('Drink', k))[:n(0.4)], p)
    voices('BeastDrink', 0.13, *[stack((lap(k, 0.9), 0, 1), (lap(k + 1, 0.82), 0.28, 0.8), (lap(k, 0.86), 0.56, 0.9)) for k in range(2)])


@sound('AnteaterCalm', 'AnteaterAlert')
def anteater():
    sniff = lambda k, p: cut('fsd_331449', (2.02, 2.32)[k % 2], (2.24, 2.58)[k % 2], p=p, hp=180, lp=5000)
    voices('AnteaterCalm', 0.14, *[stack((sniff(k, 0.72 + 0.06 * k), 0, 1), (sniff(k + 1, 0.66 + 0.05 * k), 0.42, 0.8)) for k in range(3)])
    voices('AnteaterAlert', 0.22, *[stack((cut('f:400702', a, a + 0.75, p=0.72, hp=70), 0, 1), (shape(cut('f:415287', b, b + 1.0, p=0.66, hp=260, lp=4200), ((0, 0), (0.15, 1), (0.6, 0.5), (1, 0))), 0.05, 0.55)) for a, b in ((6.05, 0.6), (17.6, 2.2))])


@sound('ManedWolfCalm', 'ManedWolfAlert', 'ManedWolfHurt')
def maned_wolf():
    far = lambda a, b, p=1.0: cut('i:1752371', a, b, p=p, hp=260, lp=3200, q=(6.5, 8.4), g=0.97, rise=0.04, fall=0.2)
    near = lambda a, b, p=1.0: cut('i:1187084', a, b, p=p, hp=260, lp=4200, q=(13.0, 15.0), g=0.96, rise=0.03, fall=0.15)
    voices('ManedWolfCalm', 0.2, air(far(5.1, 5.85), 0.25, 1.5, 1800), air(near(2.75, 3.4), 0.25, 1.5, 1800), air(near(11.95, 12.6), 0.25, 1.5, 1800))
    voices('ManedWolfAlert', 0.24, *[unit(drive(stack((x, 0, 1), (cut('f:434049', c, c + 0.5, p=0.85, lp=2600), 0, 0.4)), 1.4)) for x, c in ((near(6.05, 6.75, 0.95), 6.1), (near(2.75, 3.4, 0.93), 12.7))])
    voices('ManedWolfHurt', 0.23, near(6.05, 6.6, 1.35), near(11.95, 12.5, 1.4))
