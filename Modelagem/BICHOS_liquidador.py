from BICHOS_fera import *
from DEADZONE_mortos import trousers, shirt, sleeves, trefoil

lona, lonaEscura, chumbo, borracha = 'StoneDust', 'Gravel', 'LeadGray', 'Rubber'


class Gente(Corpo, Fera): pass


f = Gente('liquidador', hip=0.9, waist=1.02, chest=1.19, neck=1.43, shoulder=(0.255, 1.35, -0.01), elbow=(0.325, 1.07, -0.02), wrist=(0.345, 0.81, 0.02), stance=0.135, knee=0.48)
f.root = 'quadril'
f.bone('tanque', (0, 1.3, -0.3), 'peito')
f.bone('avental', (0, 0.98, 0.18), 'quadril')
f.bone('abaE', (-0.17, 0.98, 0.0), 'quadril', True)
aberto = euler(0, 0, f.spread[0])
f.bone('lanca', f.at('maoD') + aberto @ vec(0, -0.07, 0.03), 'maoD')
f.bone('mascara', (0, 1.62, 0.18), 'cabeca')
for s, e in lados: f.leg('P' + e, 'coxa' + e, 'canela' + e, 'pe' + e, (s * 0.149, 0, 0.03), (0, 0, 1))
neck = f.m['neck']
glow = Pile()
m = Massa(0.0125, 0.045)
flesh(m, f, 'RotPale', 1.12, belly=0.03)
trousers(m, f, lona, (0.97, 0.97), 0.045, 9, None, 'Mud')
shirt(m, f, lona, None, 0.05, blend=0.02, neck=None)
sleeves(m, f, lona, (0.95, 0.72), 0.046, torn=(0, 8), seed=5, gap=0.05)
m.on('camisa')
m.ball((0, 1.06, 0.05), (0.21, 0.2, 0.17), 'tronco', 0.08)
for s, e in lados:
    a, b, c = f.at('braco' + e), f.at('antebraco' + e), f.at('mao' + e)
    m.on('mangas')
    fold(m, a, b, 0.25, 0.115, 'braco' + e, 0.03, 10, 0, 0.03)
    fold(m, a, b, 0.75, 0.105, 'braco' + e, 0.028, -8, 0, 0.03)
    m.on('calca')
    a, b, c = f.at('coxa' + e), f.at('canela' + e), f.at('pe' + e)
    fold(m, a, b, 0.6, 0.142, 'coxa' + e, 0.03, 12, 0, 0.035)
    fold(m, b, c, 0.45, 0.118, 'canela' + e, 0.03, -8, 0, 0.035)
    fold(m, b, c, 0.8, 0.12, 'canela' + e, 0.03, 8, 0, 0.03)
m.on('capuz', lona, 0.02)
m.ball((0, neck + 0.255, -0.02), (0.235, 0.25, 0.245), 'cabeca', 0.03)
m.cone((0, neck + 0.12, -0.02), (0, neck - 0.08, -0.01), 0.19, 0.2, 'cabeca', 0.06)
m.ball((0, neck - 0.03, -0.005), (0.25, 0.09, 0.2), 'peito', 0.05)
m.cone((-0.03, neck + 0.47, 0.02), (0.02, neck + 0.45, -0.2), 0.05, 0.04, 'cabeca', 0.05)
m.ball((0, neck + 0.235, 0.2), (0.165, 0.185, 0.14), 'cabeca', 0.02, euler(-6), cut=True)
m.on('mascara', borracha, 0.0)
m.ball((0, neck + 0.24, 0.03), (0.185, 0.205, 0.185), 'cabeca', 0.03)
m.cone((0, neck + 0.16, 0.16), (0, neck + 0.13, 0.25), 0.085, 0.066, 'cabeca', 0.05)
m.cone((-0.12, neck + 0.33, 0.13), (0.12, neck + 0.33, 0.13), 0.04, 0.04, 'cabeca', 0.03)
for s in (-1, 1):
    m.ball((s * 0.082, neck + 0.265, 0.19), (0.076, 0.076, 0.05), 'cabeca', 0.02, euler(0, s * 16))
    m.ball((s * 0.088, neck + 0.265, 0.235), (0.058, 0.058, 0.035), 'cabeca', 0.004, euler(0, s * 16), cut=True)
m.on('chumbo', chumbo, 0.0)
for source in ('camisa',):
    for shape in list(m.of(source, ('peito', 'tronco', 'quadril'))):
        d = dict(shape.data)
        if shape.kind == 'cone': d['ra'], d['rb'] = d['ra'] + 0.02, d['rb'] + 0.02
        else:
            d['s'] = d['s'] + 0.02
            if shape.kind == 'box': d['round'] = min(d['round'] + 0.02, float(np.min(d['s'])))
        m.put(Shape(shape.kind, d, 0.05, shape.bone), False)
m.box((0, 1.6, 0), (0.5, 0.195, 0.5), 'peito', 0.01, None, 0.0, cut=True)
m.box((0, 0.5, 0), (0.5, 0.435, 0.5), 'quadril', 0.01, None, 0.0, cut=True)
for s in (-1, 1):
    m.ball((s * 0.31, 1.33, 0.0), (0.13, 0.27, 0.3), 'peito', 0.01, None, cut=True)
    m.box((s * 0.42, 1.0, 0.0), (0.2, 0.6, 0.06), 'tronco', 0.01, None, 0.0, cut=True)
m.stain('chumbo', 'SteelGrayDark', ragged(inside(brush((0.05, 1.1, 0.24), (0.16, 0.13, 0.1))), 4, 0.08, 0.03))
m.stain(('camisa', 'mangas', 'calca', 'capuz'), lonaEscura, ragged(any_of(inside(brush((0.24, 1.0, 0.1), (0.13, 0.2, 0.2))), inside(brush((-0.16, 0.66, 0.12), (0.12, 0.2, 0.12))), inside(brush((0.12, neck + 0.4, -0.08), (0.14, 0.12, 0.2)))), 7, 0.14, 0.05))
m.stain(('camisa', 'mangas', 'calca'), 'BossReserved05', ragged(any_of(inside(brush((0.1, 1.0, -0.24), (0.1, 0.32, 0.12))), inside(stroke((0.13, 0.9, -0.16), (0.17, 0.2, -0.1), 0.05, 0.07))), 8, 0.09, 0.03))
m.stain('pele', 'MangeSkin', ragged(inside(brush(f.at('maoD') + (0, 0.02, 0), (0.12, 0.16, 0.12))), 4, 0.06, 0.02))
corpo = m.mesh(2900, fine=8)
print('corpo', len(corpo.faces))

for s in (-1, 1):
    turn = euler(0, s * 16)
    c = vec(s * 0.088, neck + 0.265, 0.205)
    corpo.tube([c + turn @ vec(0, 0, 0.008), c + turn @ vec(0, 0, 0.03)], [0.066, 0.064], 'SteelGrayLight', 'cabeca', 14, 40, caps=False)
    corpo.tube([c + turn @ vec(0, 0, 0.03), c + turn @ vec(0, 0, 0.026)], [0.064, 0.05], 'SteelGrayLight', 'cabeca', 14, 40, caps=False)
    if s < 0:
        glow.sphere(c + turn @ vec(0, 0, 0.0), (0.053, 0.053, 0.037), brilho, 'cabeca', turn, 5, 14)
        for a, b_ in (((-0.045, 0.03), (0.02, -0.005)), ((0.02, -0.005), (0.04, -0.04)), ((0.02, -0.005), (0.045, 0.02)), ((0.0, 0.005), (-0.01, -0.045))):
            h = lambda q: c + turn @ vec(q[0], q[1], 0.0385 * math.sqrt(max(0.05, 1 - (q[0] ** 2 + q[1] ** 2) / 0.0535 ** 2)) + 0.0)
            corpo.tube([h(a), h(((a[0] + b_[0]) / 2, (a[1] + b_[1]) / 2)), h(b_)], [0.0032] * 3, 'Black', 'cabeca', 4, 40)
    else:
        corpo.sphere(c + turn @ vec(0, 0, -0.03), (0.055, 0.055, 0.03), 'Black', 'cabeca', turn, 5, 12)
        glow.sphere(c + turn @ vec(-0.008, -0.004, 0.0), (0.019, 0.019, 0.012), brilho, 'cabeca', turn, 4, 10)
        for k in range(6):
            a = k * math.tau / 6 + 0.4
            if k in (1, 4): continue
            r = 0.056
            q = c + turn @ vec(math.cos(a) * r, math.sin(a) * r, 0.02)
            corpo.spike(q, c + turn @ vec(math.cos(a + 0.2) * 0.03, math.sin(a + 0.2) * 0.03, 0.022), 0.02, 'VisorShine', 'cabeca', 4, steps=1, flat=0.25, up=tuple(turn @ vec(0, 0, 1)))
bocal = vec(0, neck + 0.126, 0.262)
corpo.tube([bocal, bocal + (0, -0.012, 0.03)], [0.062, 0.062], 'SteelGrayLight', 'cabeca', 14, 40)
tubo = lambda p: {'cabeca': np.clip((p[:, 1] - 1.36) / 0.16, 0, 1), 'peito': 1 - np.clip((p[:, 1] - 1.36) / 0.16, 0, 1)}
caixa = vec(0.1, 1.2, 0.262)
curva = [bocal + (0, -0.01, 0.025), bocal + (0.01, -0.045, 0.06), bocal + (0.05, -0.12, 0.085), bocal + (0.09, -0.2, 0.07), caixa + (0.02, 0.1, 0.02), caixa + (0.0, 0.05, 0.0)]
corpo.tube(curva, [0.036, 0.036, 0.034, 0.034, 0.034, 0.034], borracha, tubo, 9, 70)
for i in range(1, 11):
    t = i / 11 * (len(curva) - 1)
    a, b_ = vec(*curva[int(t)]), vec(*curva[int(t) + 1])
    q, d = mix(a, b_, t - int(t)), unit(b_ - a)
    corpo.tube([q - d * 0.006, q + d * 0.006], [0.042, 0.042], 'ClothBlack', tubo, 9, 40)
corpo.block(caixa, (0.16, 0.16, 0.085), 'PaintGreen', 'peito', 0.014, euler(-6, 12))
corpo.block(caixa + (0.012, -0.02, 0.045), (0.1, 0.07, 0.012), 'ClothOlive', 'peito', 0.004, euler(-6, 12))
spot, n = onto(m, (-0.085, 1.2, 0), (-0.12, 0, 1), 0.004)
corpo.block(spot, (0.13, 0.13, 0.012), 'Hazard', 'peito', 0.004, facing(n))
trefoil(corpo, spot + n * 0.0075, facing(n), 0.05, 'Black', 'peito')
belt(corpo, m, 0.99, 0.06, 'Leather', 'quadril', 0.024, 'Brass', 0.018, layer='camisa')
for s in (-1, 1):
    line = [onto(m, (s * 0.15, y, 0), (0, 0, 1), 0.012)[0] for y in np.linspace(1.02, 1.32, 5)] + [onto(m, (s * 0.17, 1.3, 0), (0, math.cos(a), math.sin(a)), 0.012, 0.5, 'camisa')[0] for a in (0.9, 0.45, 0.0, -0.45, -0.9)] + [onto(m, (s * 0.15, y, 0), (0, 0, -1), 0.012)[0] for y in (1.3, 1.18, 1.06)]
    side = s
    normal = lambda p: vec(0, p[1] - 1.28, p[2] * 0.9) if p[1] > 1.33 else vec(0, 0.1, 1 if p[2] > 0 else -1)
    strap(corpo, line, 0.05, 'Leather', follow(m), 0.014, normal)
frente = [onto(m, (x, 0.95, 0), (x * 1.2, 0, 1), 0.016)[0] for x in np.linspace(-0.17, 0.17, 6)]
sheet_flap(corpo, frente, [vec(q[0] * 1.25, 0.47, q[2] + 0.09) for q in frente], chumbo, ('quadril', 'avental'), 6, 0.03, 4, 0.022, 'ClothBlack', 0.02, 1.7, 0.012)
for s, e in lados:
    lado = [onto(m, (0, 0.95, 0), (math.sin(math.radians(a)) * s, 0, math.cos(math.radians(a))), 0.014)[0] for a in ((55, 75, 95, 115, 130) if s > 0 else (130, 115, 95, 75, 55))]
    sheet_flap(corpo, lado, [vec(q[0] * 1.14, 0.6, q[2] * 1.12) for q in lado], chumbo, ('quadril', 'aba' + e), 4, 0.05, 6 + s, 0.02, 'ClothBlack', 0.02, 1.7, 0.01)
    if s < 0: hand(corpo, f, s, borracha, 'Bone', 1.45, 30, 1.0, 1.0, 0.02, None, 300, glove=True, seed=3)
    else:
        hand(corpo, f, s, 'MangeSkin', 'Soot', 1.55, 62, 0.8, 1.05, 0.02, 'MangeSore', 320, 1.1, seed=5)
        w, d = f.at('mao' + e), unit(f.at('mao' + e) - f.at('antebraco' + e))
        for i, (a, b_) in enumerate((((0.03, 0.05, 0.02), (0.05, -0.05, 0.035)), ((0.05, 0.03, -0.02), (0.055, -0.06, -0.01)))): glow.tube([w + aberto @ vec(*a), w + aberto @ (mix(a, b_, 0.5) + (0.01, 0, 0.005)), w + aberto @ vec(*b_)], [0.004, 0.007, 0.004], brilho, 'mao' + e, 5, 70)
    boot(corpo, f, s, borracha, 'Black', 0.25, None, None, 'Gravel', 1.35, 300, 0.0)
    band(corpo, m, f.at('canela' + e), f.at('pe' + e), 0.35, 0.04, 'Leather', 0.012, 'calca', 16, 0.014)
    band(corpo, m, f.at('braco' + e), f.at('antebraco' + e), 0.5, 0.034, 'Leather', 0.012, 'mangas', 16, 0.014)

T = vec(0, 1.27, -0.37)
fundo, topo = T + (0, -0.3, 0), T + (0, 0.3, 0)
corpo.tube([fundo + (0, -0.07, 0), fundo + (0, -0.05, 0), fundo, topo, topo + (0, 0.05, 0), topo + (0, 0.085, 0)], [0.09, 0.17, 0.205, 0.205, 0.17, 0.08], 'MechaYellow', 'tanque', 18, 50)
for y in (-0.21, 0.21): corpo.tube([T + (0, y - 0.028, 0), T + (0, y + 0.028, 0)], [0.216, 0.216], 'Black' if y < 0 else 'SteelGrayDark', 'tanque', 18, 40)
for i in range(9):
    a = math.tau * i / 9
    out = vec(math.sin(a), 0, math.cos(a))
    corpo.block(T + (0, -0.21, 0) + out * 0.215, (0.05, 0.05, 0.01), 'Hazard', 'tanque', 0.002, facing(out) @ euler(0, 0, 45))
corpo.tube([topo + (0, 0.08, 0), topo + (0, 0.125, 0)], [0.036, 0.036], 'Brass', 'tanque', 9, 40)
corpo.tube([topo + (-0.075, 0.13, 0), topo + (0.075, 0.13, 0)], [0.013, 0.013], 'ClothRed', 'tanque', 7, 40)
for s in (-1, 1): corpo.sphere(topo + (s * 0.075, 0.13, 0), 0.022, 'ClothRed', 'tanque', None, 5, 8)
manometro = topo + (0.1, 0.06, -0.09)
corpo.tube([topo + (0.06, 0.03, -0.05), manometro], [0.014, 0.014], 'Brass', 'tanque', 6)
corpo.tube([manometro + (0, 0.02, 0.0), manometro + (0, 0.02, -0.035)], [0.05, 0.05], 'Brass', 'tanque', 14, 40)
corpo.tube([manometro + (0, 0.02, -0.034), manometro + (0, 0.02, -0.038)], [0.041, 0.041], 'EyeWhite', 'tanque', 14, 40)
corpo.block(manometro + (0.01, 0.028, -0.041), (0.006, 0.036, 0.004), 'ClothRed', 'tanque', 0.001, euler(0, 0, -38))
placa = T + (0, 0.02, -0.207)
corpo.block(placa, (0.17, 0.17, 0.012), 'Hazard', 'tanque', 0.004, facing((0, 0, -1)) @ euler(0, 0, 0))
trefoil(corpo, placa + (0, 0, -0.008), facing((0, 0, -1)), 0.066, 'Black', 'tanque')
corpo.block(T + (0, 0, 0.17), (0.3, 0.42, 0.06), 'SteelGrayDark', 'tanque', 0.012)
fenda = Pile()
risco = [(-0.55, 0.16), (-0.85, 0.08), (-0.7, 0.02), (-1.0, -0.06), (-0.88, -0.15)]
lugar = lambda a, y, r=0.206: T + vec(math.sin(a + math.pi) * r, y, math.cos(a + math.pi) * r)
fenda.tube([lugar(a, y) for a, y in risco], [0.005, 0.014, 0.012, 0.016, 0.006], brilho, 'tanque', 5, 60)
fenda.tube([lugar(-0.88, -0.14), lugar(-0.88, -0.22, 0.216), lugar(-0.88, -0.3, 0.2), lugar(-0.86, -0.38, 0.16)], [0.012, 0.01, 0.016, 0.007], brilho, 'tanque', 6, 70)
fenda.sphere(lugar(-0.9, -0.44, 0.155), (0.014, 0.024, 0.014), brilho, 'tanque', None, 5, 7)
for a, y in ((-0.5, 0.2), (-1.12, -0.02), (-0.55, -0.06)):
    out = unit(lugar(a, 0) - T)
    corpo.block(lugar(a, y, 0.207), (0.075, 0.05, 0.008), 'SteelGrayLight', 'tanque', 0.003, facing(out) @ euler(0, 0, 30 * (a + 1)))
mao = f.at('lanca')
eixo = aberto @ unit(vec(0.0, -0.45, 1.0))
corpo.tube([mao - eixo * 0.2, mao + eixo * 0.62], [0.017, 0.017], 'MetalLight', 'lanca', 8, 40)
corpo.tube([mao - eixo * 0.1, mao + eixo * 0.13], [0.026, 0.026], borracha, 'lanca', 8, 40)
corpo.tube([mao + eixo * 0.6, mao + eixo * 0.64, mao + eixo * 0.72], [0.024, 0.036, 0.05], 'Brass', 'lanca', 10, 40)
corpo.block(mao + eixo * 0.2 + aberto @ vec(0, 0.03, 0), (0.024, 0.05, 0.06), 'ClothRed', 'lanca', 0.006, facing(eixo))
fenda.sphere(mao + eixo * 0.715, (0.036, 0.036, 0.012), brilho, 'lanca', facing(eixo), 4, 10)
a0, a1 = mao - eixo * 0.19, T + vec(0.16, -0.22, -0.02)


def mangueira(p):
    t = np.clip((p[:, 2] - a1[2]) / (a0[2] - a1[2]), 0, 1)
    return {'tanque': np.clip(1 - t * 2, 0, 1), 'antebracoD': np.where(t < 0.5, t * 2, 2 - t * 2), 'lanca': np.clip(t * 2 - 1, 0, 1)}


corpo.tube([a1, a1 + (0.12, -0.1, -0.02), a1 + (0.24, -0.16, 0.08), mix(a1, a0, 0.7) + (0.03, -0.12, 0), a0], [0.017] * 5, 'Black', mangueira, 7, 70)
f.part('Brilho', glow)
f.part('BrilhoTanque', fenda)
f.part('Corpo', corpo)
f.bake()
guarda(f)
print('triangulos', len(corpo.faces), len(glow.faces), len(fenda.faces))
if __name__ == '__main__':
    turnaround(f)
    turnaround(f, mood='zona', angles=(28, -150), size=700)
