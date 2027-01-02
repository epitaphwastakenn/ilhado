from FAUNA_neve import *


def pinguim(nome, L, filhote=False):
    f = Bicho(nome, 512 if filhote else 1024)
    f.root = 'corpo'
    H = 1.22 if filhote else 1.0
    gordo = 1.1 if filhote else 1.0
    f.bone('corpo', (0, 0.24, -0.01))
    f.bone('quadril', (0, 0.14, -0.02), 'corpo')
    f.bone('cauda1', (0, 0.07, -0.1), 'quadril')
    f.bone('peito', (0, 0.34, 0.0), 'corpo')
    f.bone('pescoco', (0, 0.48, 0.0), 'peito')
    f.bone('cabeca', (0, 0.57, 0.01), 'pescoco')
    f.bone('mandibula', vec(0, 0.57, 0.01) + vec(0, -0.008, 0.045) * H, 'cabeca')
    f.bone('pernaFE', (-0.115, 0.43, -0.005), 'peito', True)
    f.bone('pataFE', (-0.14, 0.3, -0.015), 'pernaFE', True)
    f.bone('pernaTE', (-0.055, 0.13, -0.01), 'quadril', True)
    f.bone('canelaTE', (-0.06, 0.075, 0.012), 'pernaTE', True)
    f.bone('pataTE', (-0.06, 0.03, -0.012), 'canelaTE', True)
    for s, e in lados: f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.06, 0, 0.03))
    costas, frente = ('BossReserved01', 'WinterShade') if filhote else ('DeepBlack', 'White')
    m = Barro(0.0068, 0.02, 0.016 if filhote else 0.0035, 0.16 if filhote else 0.05, 240)
    m.on('pele', 'SteelGrayLight' if filhote else 'DeepBlack')
    m.ball((0, 0.2, 0.0), (0.125 * gordo, 0.15, 0.12 * gordo), 'quadril', 0.05)
    m.ball((0, 0.27, 0.004), (0.13 * gordo, 0.17, 0.122 * gordo), 'corpo', 0.05)
    m.ball((0, 0.37, 0.0), (0.112 * gordo, 0.14, 0.104 * gordo), 'peito', 0.05)
    m.chain([(0, 0.44, 0.0), (0, 0.51, 0.0), (0, 0.565, 0.008)], [0.083 * gordo, 0.064 * H, 0.056 * H], 'pescoco', 0.04)
    m.cone((0, 0.1, -0.08), (0, 0.03, -0.165 if not filhote else -0.13), 0.045, 0.012, 'cauda1', 0.03)
    for s, e in lados:
        m.ball((s * 0.055, 0.105, 0.0), (0.055, 0.06, 0.06), 'pernaT' + e, 0.03)
        m.cone((s * 0.06, 0.075, 0.008), (s * 0.06, 0.035, -0.008), 0.026, 0.02, 'canelaT' + e, 0.01)
        q = [(s * 0.1, 0.44, -0.002), (s * 0.132, 0.37, -0.008), (s * 0.148, 0.29, -0.016), (s * 0.155, 0.2 if not filhote else 0.235, -0.028)]
        fr = facing((s, 0.18, 0))
        for i, (c, w, h_) in enumerate(((mix(q[0], q[1], 0.5), 0.036, 0.055), (mix(q[1], q[2], 0.4), 0.037, 0.06), (mix(q[2], q[3], 0.35), 0.031, 0.055), (mix(q[2], q[3], 0.85), 0.021, 0.035))): m.ball(c, (w, h_, 0.0125 if not filhote else 0.017), ('pernaF' if i < 2 else 'pataF') + e, 0.014, fr)
    if filhote: mechas(m, 34, 4, (-0.02, 0.02, 0.2, 0.4), (30, 180), 0.03, (0, -1, 0), 1.6, 0.25, 0.02, tip=0.005)
    barriga = any_of(inside(brush((0, 0.26, 0.085), (0.112 * gordo, 0.215, 0.075))), inside(brush((0, 0.15, 0.06), (0.1, 0.1, 0.09))))
    if filhote: m.stain('pele', 'WinterShade', ragged(barriga, 3, 0.07, 0.012))
    else:
        m.stain('pele', 'SlateDark', mole(inside(brush((0, 0.3, -0.1), (0.09, 0.2, 0.07))), 0.03))
        m.stain('pele', 'White', barriga)
        m.stain('pele', 'BlossomYellow', inside(brush((0, 0.485, 0.07), (0.05, 0.055, 0.04))))
        m.stain('pele', 'BlossomYellowDark', inside(brush((0, 0.522, 0.07), (0.042, 0.036, 0.045))))
    skin = m.mesh(2000 if filhote else 2700)
    b = 'cabeca'
    P = Place((0, 0.57, 0.01), euler(0), H)
    k = Barro(0.0048, 0.012, 0.0025 if not filhote else 0.004, 0.05, 420, 2.0)
    k.on('pele', 'Soot' if filhote else 'DeepBlack')
    P.cone(k, (0, -0.005, -0.002), (0, -0.045, -0.006), 0.055, 0.045, 'pescoco', 0.02)
    P.ball(k, (0, 0.01, 0.006), (0.058, 0.055, 0.064), b, 0.02)
    P.cone(k, (0, 0.002, 0.05), (0, -0.004, 0.074), 0.024, 0.014, b, 0.014)
    P.box(k, (0, -0.032, 0.095), (0.04, 0.02, 0.035), b, 0.004, None, 0.004, cut=True)
    if filhote:
        k.stain('pele', 'CharLace', any_of(*[inside(P.brush((s * 0.03, 0.006, 0.05), (0.033, 0.036, 0.05))) for s in (1, -1)], inside(P.brush((0, -0.03, 0.04), (0.045, 0.026, 0.05)))))
        k.stain('pele', 'SteelGrayLight', lambda p: 0.57 - 0.045 * H - p[:, 1])
    else:
        for s in (1, -1):
            k.stain('pele', 'BlossomYellowDark', any_of(inside(P.brush((s * 0.058, 0.002, -0.006), (0.02, 0.024, 0.019), euler(18))), inside(P.stroke((s * 0.056, -0.012, 0.0), (s * 0.046, -0.06, 0.03), 0.011, 0.018))))
        k.stain('pele', 'BlossomYellow', inside(P.brush((0, -0.075, 0.05), (0.05, 0.03, 0.04))))
    k.emenda(m, Place((0, 0.57 - 0.034 * H, 0.01), euler(-90)), 0.0, 0.004)
    head = k.mesh(1200)
    local = Pile()
    local.tube([(0, 0.002, 0.055), (0, 0.0, 0.085), (0, -0.007, 0.115), (0, -0.02, 0.134)], [0.0165, 0.0115, 0.0075, 0.002], 'Soot', b, 8, 70, 0.95) if not filhote else local.tube([(0, 0.0, 0.055), (0, -0.003, 0.078), (0, -0.011, 0.096)], [0.0155, 0.01, 0.002], 'Soot', b, 8, 70)
    low = [(0, -0.0085, 0.05), (0, -0.0125, 0.082), (0, -0.018, 0.112), (0, -0.0215, 0.122)] if not filhote else [(0, -0.01, 0.05), (0, -0.0125, 0.072), (0, -0.0165, 0.088)]
    local.tube(low, [0.0125, 0.0085, 0.0055, 0.0015] if not filhote else [0.0115, 0.0075, 0.0015], 'JumpOrange' if not filhote else 'Soot', 'mandibula', 8, 70, 0.7)
    P.put(head, local)
    olhos(head, k, (0.012, 0.012, 0.018), (0.84, 0.16, 0.52), 0.0105 * H, 'RootDark' if not filhote else 'EyeBlack', costas if not filhote else 'WinterShade', sink=0.45, pupil=0.66 if not filhote else 0.0, opened=0.25, pitch=6, ahead=0.15, shine=0.3, place=P, rings=5)
    skin.join(head)
    for s, e in lados:
        pe = Barro(0.0045, 0.01, 0.002, 0.0, 300, 1.0)
        pe.on('pele', 'Soot')
        pe.ball((s * 0.06, 0.02, 0.0), (0.024, 0.018, 0.028), 'pataT' + e, 0.012)
        for u in (-1, 0, 1):
            pe.cone((s * 0.06 + u * 0.01, 0.016, 0.01), (s * 0.06 + u * 0.027, 0.0095, 0.072 - abs(u) * 0.01), 0.013, 0.0095, 'pataT' + e, 0.009)
        pe.cone((s * 0.06, 0.01, 0.01), (s * 0.06, 0.007, 0.055), 0.02, 0.022, 'pataT' + e, 0.008)
        pe.box((s * 0.06, -0.02, 0), (0.1, 0.02, 0.2), 'pataT' + e, 0.002, None, 0.0, cut=True)
        skin.join(pe.mesh(260))
        for u in (-1, 0, 1):
            tip = vec(s * 0.06 + u * 0.0275, 0.009, 0.078 - abs(u) * 0.01)
            skin.spike(tip, tip + (u * 0.002, -0.006, 0.015), 0.0048, 'LeadGray', 'pataT' + e, 4, steps=1)
    f.part('Corpo', skin)
    vida(f)
    return cresce(f, L)


def vida(f):
    asa = lambda e_, d=None, pra=0.0: dict(pernaFE=(pra, 0, -e_), pernaFD=(pra, 0, e_ if d is None else d))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        bate = max(0.0, onda(t, 1, 0.35)) ** 6 * onda(t, 9)
        return Pose((0.004 * s, 0, 0), dict(corpo=(0.5 * b, 0, 1.6 * s), peito=(-1 * b, 0, 0), pescoco=(2 * b, 14 * s, 0), cabeca=(2 - 2 * b, 22 * onda(t, 1, 0.08), 6 * onda(t, 1, 0.3)), cauda1=(0, 7 * onda(t, 4), 0), **asa(3 + b + 16 * abs(bate), 3 + b + 16 * abs(bate))))

    def andar(t):
        a, b = onda(t, 1, 0.0), onda(t, 2, 0.1)
        return Pose((0.026 * a, 0.004 * b, 0), dict(corpo=(3, 9 * onda(t, 1, 0.2), -13 * a), quadril=(0, 0, 6 * a), peito=(0, 0, 3 * a), pescoco=(-4 + 3 * b, 0, 5 * a), cabeca=(3 - 2 * b, -6 * onda(t, 1, 0.2), 4 * a), cauda1=(0, 14 * a, 0), pernaFE=(-8 * a, 0, -20 - 9 * a), pernaFD=(8 * a, 0, 20 - 9 * a)))

    def correr(t):
        a, b = onda(t, 1, 0.0), onda(t, 2, 0.1)
        return Pose((0.03 * a, 0.01 * b, 0), dict(corpo=(13, 10 * onda(t, 1, 0.2), -15 * a), quadril=(-6, 0, 6 * a), pescoco=(-12 + 4 * b, 0, 5 * a), cabeca=(-2, 0, 5 * a), mandibula=(10, 0, 0), pernaFE=(18, 0, -46 - 16 * b), pernaFD=(18, 0, 46 + 16 * b)))

    f.volta('parado', 4.8, parado, 56)
    f.ritmo('andar', 0.6, 0.27, dict(TE=0.0, TD=0.5), 0.6, 0.032, 18, andar, 24)
    f.ritmo('correr', 2.4, 0.56, dict(TE=0.0, TD=0.5), 0.42, 0.05, 30, correr, 20)
    deitada = dict(peito=(-4, 0, 0), pescoco=(-34, 0, 0), cabeca=(-36, 0, 0), quadril=(-4, 0, 0))
    pes = lambda a=0.0: dict(pernaTE=(36 + a, 0, 0), pernaTD=(36 - a, 0, 0), canelaTE=(6, 0, 0), canelaTD=(6, 0, 0), pataTE=(70, 0, 0), pataTD=(70, 0, 0))

    def barriga(y, lean=86, **turns):
        pivot = f.bones['corpo'][0]
        return Pose(vec(0, y, 0) - vec(0, pivot[1], 0), {**deitada, **pes(), 'corpo': (lean, 0, 0), **turns}, limp=1.0)

    def deslizar(t):
        a, c = onda(t), onda(t, 2, 0.2)
        rema = 0.5 + 0.5 * onda(t, 1, 0.1)
        return barriga(0.132 + 0.003 * c, 86 + 1.5 * c, cabeca=(-36 + 3 * c, 7 * a, 0), pernaFE=(30 * rema - 12, 0, -36 - 16 * rema), pernaFD=(30 * rema - 12, 0, 36 + 16 * rema), **{k: (v[0] + 9 * a * (1 if k.endswith('E') else -1), 0, 0) for k, v in pes().items() if k.startswith('pernaT')})

    def nadar(t):
        u = onda(t)
        d = onda(t, 1, 0.24)
        return barriga(0.24 + 0.014 * onda(t, 1, 0.5), 88 + 3 * d, pescoco=(-28 - 2 * d, 0, 0), cabeca=(-46 - 2 * d, 0, 0), mandibula=(0, 0, 0), cauda1=(5 * d, 0, 0), pernaFE=(20 * d, 0, -58 - 36 * u), pernaFD=(20 * d, 0, 58 + 36 * u), pataFE=(12 * d, 0, -18 * d), pataFD=(12 * d, 0, 18 * d))

    f.clip('deslizar', 1.0, [deslizar(i / 24) for i in range(24)], True, 2.4)
    f.clip('nadar', 0.62, [nadar(i / 24) for i in range(24)], True, 1.5)

    def comer(t):
        b, joga = onda(t, 4), max(0.0, onda(t, 1, -0.25)) ** 4
        return Pose((0, 0, 0), dict(corpo=(24 - 26 * joga, 0, 0), quadril=(-16 + 16 * joga, 0, 0), peito=(16 - 18 * joga, 0, 0), pescoco=(32 - 52 * joga, 0, 0), cabeca=(26 - 50 * joga + 5 * b, 0, 0), mandibula=(8 + 9 * b, 0, 0), **asa(14 + 12 * joga, pra=10)))

    def descansar(t):
        b = onda(t, 2)
        return Pose((0, -0.012 + 0.002 * b, 0), dict(corpo=(-2 + 0.6 * b, 0, 0), peito=(3 - b, 0, 0), pescoco=(18 + b, 16, 0), cabeca=(22, 20, 12), **asa(2)))

    f.volta('comer', 3.4, comer, 48)
    f.volta('descansar', 5.0, descansar, 36)
    calma = parado(0.0)
    canta = lambda k, s=0: Pose((0, 0.004, 0), dict(corpo=(-4, 0, 3 * s), peito=(-6, 0, 0), pescoco=(-16, 0, 4 * s), cabeca=(-32, 0, 4 * s), mandibula=(20 * k, 0, 0), pernaFE=(-16, 0, -50 - 14 * s), pernaFD=(-16, 0, 50 - 14 * s)))
    f.cena('cantar', [(0, calma), (0.5, canta(0.2), quick), (0.8, canta(1, 1)), (1.1, canta(0.7, -1)), (1.4, canta(1, 1)), (1.7, canta(0.7, -1)), (2.0, canta(1, 0)), (2.6, calma)], 50)
    tomba = Pose((0, 0, 0.02), dict(corpo=(30, 0, 0), quadril=(-18, 0, 0), pescoco=(-14, 0, 0), cabeca=(-10, 0, 0), **asa(60)))
    f.cena('deitar', [(0, calma), (0.3, tomba), (0.55, barriga(0.16, 80, pernaFE=(0, 0, -60), pernaFD=(0, 0, 60)), heavy), (0.68, barriga(0.128, 86, pernaFE=(0, 0, -44), pernaFD=(0, 0, 44)), quick), (0.9, deslizar(0.0))], 24)
    f.cena('levantar', [(0, deslizar(0.0)), (0.3, barriga(0.14, 74, pernaFE=(-20, 0, -40), pernaFD=(-20, 0, 40), pescoco=(-10, 0, 0))), (0.75, tomba), (1.0, Pose((0, 0.01, 0), dict(corpo=(-6, 0, 0), **asa(34))), quick), (1.35, calma)], 32)
    chao = barriga(0.128, 88, pescoco=(-6, 20, 0), cabeca=(-8, 34, 0), pernaFE=(10, 0, -66), pernaFD=(-6, 0, 50))
    f.cena('morrer', [(0, calma), (0.3, Pose((0, 0.02, -0.02), dict(corpo=(-12, 0, 0), cabeca=(-20, 0, 0), mandibula=(18, 0, 0), **asa(60))), quick), (0.5, tomba), (0.8, barriga(0.15, 82, pernaFE=(0, 0, -60), pernaFD=(0, 0, 60)), heavy), (0.95, chao, quick), (1.5, chao)], 34)


if __name__ == '__main__':
    for name, make in (('adulto', lambda: pinguim('pinguim', 1.1)), ('filhote', lambda: pinguim('pinguim_filhote', 0.62, True))):
        if any(a in sys.argv for a in ('adulto', 'filhote')) and name not in sys.argv: continue
        faz(make(), spots=0.24 if name == 'adulto' else 0.16)
