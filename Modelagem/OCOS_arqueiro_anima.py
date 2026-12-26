from OCOS_anima import *

de_pe = euler(-90)
nada = 0.001


def arqueia(b, q):
    base_ = {k: v for k, v in q.items() if k not in ('a', 'w', 'puxa', 'mD', 'aD', 'seta', 'fD')}
    p = resolve(b, base_)
    W = eixo(q['w']) @ de_pe
    poleE = q.get('kE', vec(-1, -0.8, -0.2))
    R = mao(b, p, 'E', q['a'], W, poleE, 40, 0.8, W @ vec(0, -1, 0))
    p.turns['arco'] = R.T @ W
    puxa = float(q['puxa'][0])
    for name, side in (('arcoC', -1), ('arcoB', 1)): p.turns[name] = euler(side * 30 * puxa)
    p.moves['corda'] = vec(0, puxa, 0)
    hold = world(b, p)['maoE']
    grip = hold[1] + hold[0] @ (b.punho('E') - b.at('maoE'))
    nock = grip + W @ vec(0, 0.17 + puxa, 0)
    presa = float(q['mD'][0])
    livre = q.get('aD', vec(0.42, 0.9, 0.0))
    alvo = nock * presa + livre * (1 - presa)
    frame = eixo(q.get('fD', vec(0, 0, 0)))
    H = W if presa > 0.5 else frame
    if 0 < presa < 1: H = slerp(frame, W, smooth(presa))
    R = mao(b, p, 'D', alvo, H, q.get('kD', vec(1, 0.1, -0.6)), 40, 0.8, W @ vec(0, 1, 0) if presa > 0.5 else None)
    ahead = W @ vec(0, -1, 0)
    side = W @ vec(1, 0, 0)
    F = np.stack([side, np.cross(ahead, side), ahead], axis=1)
    F = slerp(frame @ euler(*q['x_seta']) if 'x_seta' in q else frame, F, smooth(presa)) if presa < 1 else F
    p.turns['flecha'] = R.T @ F
    p.scales['flecha'] = vec(1, 1, 1) * max(nada, float(q['seta'][0]))
    if 'sE' in q: p.scales['x'] = q['sE']
    return p


vigia_ = quadro(mq=(0, -0.004, 0), q=(0, 0, 0), t=(-1, 0, 0), p=(-2, 0, 0), c=(2, 0, 0), pE=(-0.012, 0, 0), pD=(0.012, 0, 0), rE=(0, -14), rD=(0, 14), a=(-0.42, 0.93, 0.2), w=(-6, 4, 0), puxa=(0,), mD=(0,), aD=(0.41, 0.87, 0.02), fD=(0, 0, 0), seta=(0,), kE=(-1, -0.5, -0.7), kD=(1, -0.5, -0.9))
guarda_ = quadro(mq=(0, -0.07, 0), q=(3, 36, 0), t=(4, 10, 0), p=(3, 12, 0), c=(-4, -56, 0), pE=(0, 0, 0.2), pD=(0.05, 0, -0.2), rE=(0, 6), rD=(0, 62), a=(-0.14, 1.08, 0.5), w=(4, 26, -22), puxa=(0.03,), mD=(1,), aD=(0.41, 0.87, 0.02), fD=(0, 0, 0), seta=(1,), kE=(-1, -0.7, 0.1), kD=(1, -0.4, -0.5))
mira_ = quadro(guarda_, mq=(0, -0.045, -0.03), q=(0, 52, 0), t=(0, 18, 0), p=(-2, 16, 0), c=(0, -84, 0), pE=(0, 0, 0.26), pD=(0.05, 0, -0.26), rE=(0, 14), rD=(0, 78), a=(-0.1, 1.5, 0.68), w=(0, 0, -5), puxa=(0.5,), kE=(-1, -0.6, 0.1), kD=(0.9, 0.5, -1))
alto_ = quadro(mira_, mq=(0, -0.09, -0.06), q=(-10, 50, 0), t=(-12, 16, 0), p=(-14, 14, 0), c=(-4, -78, 0), a=(-0.12, 1.9, 0.44), w=(0, -52, -5), puxa=(0.5,), kD=(0.9, -0.3, -1))


def arcada(b, chaves, lag=0.6, jiggle=0.5):
    def pose(t): return chacoalha(arqueia(b, passa(t, *chaves, lag=lag)), t, jiggle, 0.5, 1.6)
    return pose


def vigilia(b):
    def pose(t):
        w = t * math.tau
        q = quadro(vigia_)
        olha = curve(t, (0, 0), (0.08, 0), (0.18, 38), (0.4, 38), (0.52, -36), (0.76, -36), (0.86, 0), (1, 0))
        q['c'] = q['c'] + vec(4 + 3 * math.sin(w), olha, 2.5 * math.sin(w + 1))
        q['p'] = q['p'] + vec(0, olha * 0.16, 0)
        q['mq'] = q['mq'] + vec(0.007 * math.sin(w), 0, 0)
        q['q'] = q['q'] + vec(0, 1.2 * math.sin(w), 0.7 * math.sin(w))
        q['a'] = q['a'] + vec(0, 0.004 * math.sin(w * 2), 0)
        q['aD'] = q['aD'] + vec(0, 0.004 * math.sin(w * 2 + 1), 0.012 * math.sin(w))
        return chacoalha(arqueia(b, q), t, 0.35)
    return pose


def andada(b, base_, stride, lift, duty, lean, bob, sway, turn, swing=0.0, **rest):
    corpo = passada(b, {k: v for k, v in base_.items() if k not in ('a', 'w', 'puxa', 'mD', 'aD', 'seta', 'fD')}, stride, lift, duty, lean, bob, sway, turn, 0.0, **rest)

    def pose(t):
        w = t * math.tau
        p = corpo(t)
        q = quadro(base_)
        clank = math.exp(-6 * ((t * 2) % 1.0))
        q['a'] = q['a'] + vec(0, bob[1] * 0.8 * math.cos(w * 2) - 0.01 * clank, -0.04 * swing * math.sin(w))
        q['aD'] = q['aD'] + vec(0, bob[1] * 0.8 * math.cos(w * 2), 0.2 * swing * math.sin(w))
        r = arqueia(b, {**{k: v for k, v in q.items() if k in ('a', 'w', 'puxa', 'mD', 'aD', 'seta', 'fD', 'kE', 'kD')}, **{'q': vec(0, 0, 0)}}) if False else None
        return veste(b, p, q)
    return pose


def veste(b, p, q):
    W = eixo(q['w']) @ de_pe
    R = mao(b, p, 'E', q['a'], W, q.get('kE', vec(-1, -0.8, -0.2)), 40, 0.8, W @ vec(0, -1, 0))
    p.turns['arco'] = R.T @ W
    puxa = float(q['puxa'][0])
    for name, side in (('arcoC', -1), ('arcoB', 1)): p.turns[name] = euler(side * 30 * puxa)
    p.moves['corda'] = vec(0, puxa, 0)
    hold = world(b, p)['maoE']
    nock = hold[1] + hold[0] @ (b.punho('E') - b.at('maoE')) + W @ vec(0, 0.17 + puxa, 0)
    presa = float(q['mD'][0])
    frame = eixo(q.get('fD', vec(0, 0, 0)))
    H = W if presa >= 1 else frame if presa <= 0 else slerp(frame, W, smooth(presa))
    R = mao(b, p, 'D', nock * presa + q['aD'] * (1 - presa), H, q.get('kD', vec(1, 0.1, -0.6)), 40, 0.8, W @ vec(0, 1, 0) if presa > 0.5 else None)
    ahead, side = W @ vec(0, -1, 0), W @ vec(1, 0, 0)
    F = np.stack([side, np.cross(ahead, side), ahead], axis=1)
    p.turns['flecha'] = R.T @ (F if presa >= 1 else slerp(frame, F, smooth(max(0, presa * 2 - 1))))
    p.scales['flecha'] = vec(1, 1, 1) * max(nada, float(q['seta'][0]))
    for s, e in lados: p.turns['ombreira' + e] = slerp(np.eye(3), p.turns.get('braco' + e, np.eye(3)), 0.46)
    return p


def arqueia(b, q):
    return veste(b, resolve(b, {k: v for k, v in q.items() if k not in ('a', 'w', 'puxa', 'mD', 'aD', 'seta', 'fD')}), q)


def ronda(b): return andada(b, quadro(vigia_, a=(-0.4, 1.0, 0.16)), 1.28, 0.085, 0.62, 3, (-0.02, 0.016), 0.022, 7, 1.0, yaw=(-7, 7))


def guarda(b):
    def pose(t):
        w = t * math.tau
        q = quadro(guarda_)
        q['mq'] = q['mq'] + vec(0.012 * math.sin(w), 0.01 * math.sin(w * 2 + 0.5), 0.012 * math.cos(w))
        q['q'] = q['q'] + vec(1.2 * math.sin(w * 2), 2.4 * math.sin(w), 1.2 * math.sin(w))
        q['c'] = q['c'] + vec(2 * math.sin(w * 2 + 1.2), 3 * math.sin(w + 0.6), 3 * math.sin(w))
        q['a'] = q['a'] + vec(0.008 * math.sin(w), 0.014 * math.sin(w * 2 + 0.9), 0.012 * math.sin(w))
        q['w'] = q['w'] + vec(2 * math.sin(w), 2 * math.sin(w * 2), 0)
        q['puxa'] = q['puxa'] + 0.012 * math.sin(w * 2)
        return chacoalha(arqueia(b, q), t, 0.6)
    return pose


def guarda_passo(b): return andada(b, guarda_, 0.96, 0.07, 0.64, 2, (0.0, 0.014), 0.02, 4, 0.0, foot=0.02, yaw=(2, 42), wide=0.03, roll=(-10, 24))


def correr(b):
    base_ = quadro(vigia_, mq=(0, -0.05, 0), q=(9, 6, 0), t=(8, 0, 0), p=(6, 0, 0), c=(-15, -6, 0), a=(-0.42, 1.08, 0.1), w=(-16, 40, 0), aD=(0.42, 1.05, 0.1), fD=(0, -30, 0))
    return andada(b, base_, 2.1, 0.16, 0.46, 9, (-0.02, 0.034), 0.02, 12, 1.0, yaw=(-3, 5), roll=(-14, 46), kick=14)


def puxa(b): return arcada(b, [(0, guarda_), (0.24, quadro(mira_, puxa=(0.06,), a=(-0.1, 1.44, 0.6), w=(0, 8, -9)), 'suave'), (0.7, mira_, 'freia'), (1, quadro(mira_, puxa=(0.515,), mq=(0, -0.045, -0.037)))], 0.4, 0.4)


def solta(b):
    fora = quadro(mira_, puxa=(0,), mD=(0,), aD=(0.42, 1.52, -0.2), fD=(20, -30, 0), seta=(0,), a=(-0.1, 1.49, 0.71), w=(0, 5, -9))
    busca = quadro(mira_, puxa=(0,), mD=(0,), aD=(0.2, 1.64, -0.3), fD=(10, 100, 0), seta=(0,), q=(2, 44, 0), t=(2, 16, 0), p=(2, 18, 0), c=(-4, -74, 0), a=(-0.14, 1.3, 0.6), w=(2, 14, -14), kD=(1, 0.6, -0.4))
    saca = quadro(busca, aD=(0.3, 1.86, -0.14), fD=(8, 86, 0), seta=(1,))
    leva = quadro(guarda_, mD=(0.35,), aD=(0.34, 1.5, 0.12), fD=(6, 40, 0), seta=(1,), kD=(1, 0.2, -0.4))
    def pose(t):
        q = passa(t, (0, quadro(mira_, puxa=(0.515,))), (0.05, fora, 'freia'), (0.2, fora), (0.42, busca), (0.5, busca), (0.64, saca, 'freia'), (0.8, leva), (0.92, guarda_), (1, guarda_), lag=0.4)
        q['puxa'] = np.array([max(0.0, float(q['puxa'][0])) if t > 0.14 or t <= 0 else max(0.0, 0.515 * (1 - t / 0.018)) + (0.05 * math.exp(-t * 40) * math.sin(t * 300) if t > 0.018 else 0)])
        q['seta'] = np.array([1.0 if t <= 0 else 0.0 if t < 0.5 else min(1.0, (t - 0.5) / 0.06)])
        return chacoalha(arqueia(b, q), t, 0.7, 0.5, 1.6)
    return pose


def puxa_alto(b): return arcada(b, [(0, guarda_), (0.26, quadro(alto_, puxa=(0.06,), a=(-0.12, 1.75, 0.42)), 'suave'), (0.72, alto_, 'freia'), (1, quadro(alto_, puxa=(0.515,)))], 0.4, 0.4)


def solta_alto(b):
    base_ = solta(b)
    fora = quadro(alto_, puxa=(0,), mD=(0,), aD=(0.42, 1.42, -0.28), fD=(20, -30, 0), seta=(0,))
    busca = quadro(mira_, puxa=(0,), mD=(0,), aD=(0.2, 1.64, -0.3), fD=(10, 100, 0), seta=(0,), q=(2, 44, 0), t=(2, 16, 0), p=(2, 18, 0), c=(-4, -74, 0), a=(-0.14, 1.3, 0.6), w=(2, 14, -14), kD=(1, 0.6, -0.4))
    saca = quadro(busca, aD=(0.3, 1.86, -0.14), fD=(8, 86, 0), seta=(1,))
    leva = quadro(guarda_, mD=(0.35,), aD=(0.34, 1.5, 0.12), fD=(6, 40, 0), seta=(1,), kD=(1, 0.2, -0.4))
    def pose(t):
        q = passa(t, (0, alto_), (0.05, fora, 'freia'), (0.24, fora), (0.44, busca), (0.5, busca), (0.64, saca, 'freia'), (0.8, leva), (0.92, guarda_), (1, guarda_), lag=0.4)
        q['puxa'] = np.array([max(0.0, float(q['puxa'][0])) if t > 0.14 or t <= 0 else max(0.0, 0.515 * (1 - t / 0.018))])
        q['seta'] = np.array([1.0 if t <= 0 else 0.0 if t < 0.5 else min(1.0, (t - 0.5) / 0.06)])
        return chacoalha(arqueia(b, q), t, 0.7, 0.5, 1.6)
    return pose


def coronhada(b):
    arma = quadro(guarda_, mq=(0, -0.09, -0.08), q=(2, -26, 0), t=(2, -10, 0), p=(2, -12, 0), c=(-4, 46, 0), a=(-0.46, 1.3, 0.02), w=(-40, -10, 60), mD=(0,), aD=(0.34, 1.2, 0.36), fD=(0, -60, 0), seta=(1,), kE=(-1, 0.1, -0.6))
    bate = quadro(arma, mq=(0, -0.12, 0.2), q=(10, 22, 0), t=(8, 14, 0), p=(8, 16, 0), c=(-14, -48, 0), pD=(0.05, 0, -0.1), pE=(0, 0, 0.4), rD=(24, 40), a=(0.08, 1.34, 0.72), w=(30, 0, 80), kE=(-1, -0.2, 0))
    return arcada(b, [(0, guarda_), (0.32, arma, 'freia'), (0.4, arma), (0.5, bate, 'forte'), (0.62, bate), (1, guarda_)], 0.8)


def tonto(b, base_=None, faz=None):
    base_, faz = base_ or guarda_, faz or arqueia
    volta_ = quadro(base_, mq=(-0.03, -0.05, -0.16), q=(-12, 8, 3), t=(-12, -8, 4), p=(-14, -10, 6), c=(16, 14, -16), pD=(0.05, 0, -0.38), rE=(-10, -6), a=(-0.52, 1.36, 0.2), w=(-50, -20, 30), mD=(0,), aD=(0.56, 1.44, -0.1), fD=(40, -50, 0), seta=(1,))
    curva = quadro(volta_, mq=(0.03, -0.2, -0.1), q=(18, 14, -3), t=(18, 0, -5), p=(18, -4, -6), c=(20, -10, 18), rE=(0, -6), a=(-0.42, 0.86, 0.36), w=(-20, 30, 20), aD=(0.32, 0.78, 0.3), fD=(0, 50, 0))
    def pose(t):
        q = passa(t, (0, base_), (0.1, volta_, 'freia'), (0.2, volta_), (0.4, curva, 'suave'), (0.78, curva), (1, base_))
        k = smooth((t - 0.34) / 0.1) * (1 - smooth((t - 0.76) / 0.14))
        q['c'] = q['c'] + vec(6 * k * math.sin(t * 20), 12 * k * math.sin(t * 13), 8 * k * math.cos(t * 15))
        q['q'] = q['q'] + vec(0, 0, 3 * k * math.sin(t * 13))
        return chacoalha(faz(b, q), t, 1.0 + 2.0 * math.exp(-9 * max(0, t - 0.05)), 0.4, 3)
    return pose


def chamado(b):
    ergue = quadro(vigia_, mq=(0, -0.02, 0), c=(-6, 0, 0), p=(-6, 0, 0), a=(-0.4, 1.62, 0.3), w=(-10, -6, 0), kE=(-1, -0.4, -0.2))
    return arcada(b, [(0, guarda_), (0.28, ergue, 'freia'), (0.62, quadro(ergue, a=(-0.4, 1.66, 0.3))), (1, guarda_)], 0.6)


def baque(b): return arcada(b, [(0, guarda_), (0.22, quadro(guarda_, mq=(0, -0.09, -0.08), q=(0, 36, 0), t=(-3, 11, 0), p=(-6, 12, 0), c=(4, -58, 4)), 'freia'), (1, guarda_)], 0.3, 1.6)


def desperta(b, de=None, para=None, faz=None):
    de, para, faz = de or vigia_, para or guarda_, faz or arqueia
    morto = quadro(de, c=(26, 0, 6), p=(6, 0, 0), t=(3, 0, 0))
    acorda = quadro(de, mq=(0, 0.004, 0), c=(-14, 0, -4), p=(-9, 0, 0), t=(-4, 0, 0))
    def pose(t):
        q = passa(t, (0, morto), (0.18, morto), (0.36, acorda, 'freia'), (0.5, acorda), (1, para))
        k = math.exp(-((t - 0.36) / 0.09) ** 2)
        q['c'] = q['c'] + vec(0, 10 * k * math.sin(t * 90), 0)
        if faz is arqueia: q['seta'] = np.array([0.0 if t < 0.7 else min(1.0, (t - 0.7) / 0.08)])
        return chacoalha(faz(b, q), t, 0.4 + 3 * k, 0.2, 5)
    return pose


def empunha(b, p, q):
    W = eixo(q['bg'])
    R = mao(b, p, 'D', q['bp'], W, q.get('kD', vec(1, -0.7, -0.4)), 50, 0.7)
    p.turns['besta'] = R.T @ W
    hold = world(b, p)['maoD']
    at = hold[1] + hold[0] @ (b.punho('D') - b.at('maoD'))
    solta_ = float(q['bl'][0])
    alvo = at + W @ vec(0, -0.035, float(q['bz'][0]))
    mao(b, p, 'E', alvo * (1 - solta_) + q.get('lE_', vec(-0.4, 0.9, 0.05)) * solta_, W if solta_ < 0.5 else np.eye(3), q.get('kE', vec(-1, -0.9, 0.1)), 50, 0.7, W @ vec(0, 1, 0) if solta_ < 0.5 else None)
    d = float(q['bd'][0])
    p.moves['fiobesta'] = vec(0, 0.004 * d, -0.285 * d)
    p.turns['ramoE'], p.turns['ramoD'] = euler(0, -17 * d), euler(0, 17 * d)
    p.moves['virote'] = vec(0, 0.004, -0.27)
    p.scales['virote'] = vec(1, 1, 1) * max(nada, float(q['bv'][0]))
    for s, e in lados: p.turns['ombreira' + e] = slerp(np.eye(3), p.turns.get('braco' + e, np.eye(3)), 0.46)
    return p


proprios = ('bp', 'bg', 'bl', 'bz', 'bd', 'bv', 'lE_')


def bestaria(b, q): return empunha(b, resolve(b, {k: v for k, v in q.items() if k not in proprios + ('a', 'w', 'puxa', 'mD', 'aD', 'seta', 'fD')}), q)


b_vigia_ = quadro(mq=(0, -0.004, 0), q=(0, 0, 0), t=(-1, 0, 0), p=(-2, 0, 0), c=(2, 0, 0), pE=(-0.012, 0, 0), pD=(0.012, 0, 0), rE=(0, -14), rD=(0, 14), bp=(0.3, 1.12, 0.24), bg=(-34, -52, 0), bl=(0,), bz=(0.3,), bd=(1,), bv=(1,), kD=(1, -0.8, -0.5), kE=(-1, -0.7, 0.1), lE_=(-0.4, 0.9, 0.05))
b_guarda_ = quadro(b_vigia_, mq=(0, -0.075, 0), q=(4, 30, 0), t=(4, 6, 0), p=(4, 6, 0), c=(-8, -40, 0), pE=(0, 0, 0.22), pD=(0.05, 0, -0.2), rE=(0, 0), rD=(0, 52), bp=(0.24, 1.16, 0.2), bg=(-10, 12, 0))
b_mira_ = quadro(b_guarda_, mq=(0, -0.06, -0.01), q=(3, 34, 0), t=(3, 6, 0), p=(3, 6, 0), c=(2, -44, 10), bp=(0.13, 1.5, 0.3), bg=(0, 0, 0), kD=(1, -0.2, -0.5), kE=(-0.7, -1, 0.3))


def besteada(b, chaves, lag=0.6, jiggle=0.5):
    def pose(t): return chacoalha(bestaria(b, passa(t, *chaves, lag=lag)), t, jiggle, 0.5, 1.6)
    return pose


def b_andada(b, base_, *args, **rest):
    corpo = passada(b, {k: v for k, v in base_.items() if k not in proprios}, *args, 0.0, **rest)
    def pose(t):
        w = t * math.tau
        q = quadro(base_)
        q['bp'] = q['bp'] + vec(0, args[4][1] * 0.8 * math.cos(w * 2) - 0.01 * math.exp(-6 * ((t * 2) % 1.0)), 0.015 * math.sin(w))
        return empunha(b, corpo(t), q)
    return pose


def b_parado(base_, scan):
    def make(b):
        def pose(t):
            w = t * math.tau
            q = quadro(base_)
            olha = curve(t, (0, 0), (0.08, 0), (0.18, scan), (0.4, scan), (0.52, -scan), (0.76, -scan), (0.86, 0), (1, 0))
            q['c'] = q['c'] + vec(3 * math.sin(w * 2 + 1), olha, 2.5 * math.sin(w))
            q['mq'] = q['mq'] + vec(0.01 * math.sin(w), 0.006 * math.sin(w * 2), 0)
            q['bp'] = q['bp'] + vec(0, 0.01 * math.sin(w * 2 + 0.6), 0.008 * math.sin(w))
            q['bg'] = q['bg'] + vec(2 * math.sin(w), 2 * math.sin(w * 2), 0)
            return chacoalha(bestaria(b, q), t, 0.4)
        return pose
    return make


def b_mira(b): return besteada(b, [(0, b_guarda_), (0.42, b_mira_, 'freia'), (1, quadro(b_mira_, bp=(0.13, 1.502, 0.297)))], 0.5, 0.3)


def b_solta(b):
    coice = quadro(b_mira_, mq=(0, -0.05, -0.05), p=(-4, 6, 0), c=(-2, -44, 10), bp=(0.15, 1.52, 0.2), bg=(0, -12, 0), bd=(0,), bv=(0,))
    baixa = quadro(b_guarda_, mq=(0.0, -0.2, 0.02), q=(28, 6, 0), t=(24, 0, 0), p=(22, 0, 0), c=(-20, -4, 0), pE=(-0.03, 0, 0.1), pD=(-0.06, 0.02, 0.24), rE=(0, -6), rD=(0, 8), bp=(0.12, 0.74, 0.46), bg=(0, 86, 0), bz=(0.05,), bd=(0,), bv=(0,), kD=(1, 0.2, -0.4), kE=(-1, 0.2, -0.4))
    pega = quadro(baixa, bz=(0.24,), bl=(0,))
    iça = quadro(baixa, mq=(0, -0.08, -0.02), q=(12, 6, 0), t=(10, 0, 0), p=(8, 0, 0), c=(-14, -4, 0), bz=(-0.02,), bd=(1,))
    tira_ = quadro(b_guarda_, bl=(1,), lE_=(0.2, 0.98, 0.16), bp=(0.26, 1.14, 0.2), bg=(-24, 14, 0), bv=(0,), c=(14, -36, 0))
    poe = quadro(b_guarda_, bz=(0.12,), bp=(0.24, 1.18, 0.2), bg=(-18, 6, 0), c=(16, -34, 0), bv=(1,))
    chaves = [(0, b_mira_), (0.03, coice, 'freia'), (0.12, quadro(b_mira_, bd=(0,), bv=(0,)), 'suave'), (0.28, baixa), (0.35, pega), (0.52, iça, 'suave'), (0.57, iça), (0.7, tira_), (0.75, tira_), (0.85, poe), (0.9, poe), (1, b_guarda_)]
    def pose(t):
        q = passa(t, *chaves, lag=0.4)
        q['bd'] = np.array([1.0 if t <= 0 else 0.0 if t < 0.35 else smooth((t - 0.35) / 0.17)])
        q['bv'] = np.array([1.0 if t <= 0 or t > 0.84 else 0.0])
        return chacoalha(bestaria(b, q), t, 0.6, 0.5, 2)
    return pose


def b_baixo(q): return {k: v for k, v in q.items()}


def filme(b, quais=None):
    f = Filme(b)
    passos = ((0.03, 'passo'), (0.53, 'passo'))
    lista = [
        ('vigilia', 7.2, vigilia, True, 0, ()),
        ('ronda', 1.12, ronda, True, 1.28, passos),
        ('guarda', 2.8, guarda, True, 0, ()),
        ('guarda_passo', 0.78, guarda_passo, True, 0.96, passos),
        ('correr', 0.62, correr, True, 2.1, passos),
        ('puxa', 1.25, puxa, False, 0, ()),
        ('solta', 1.35, solta, False, 0, ()),
        ('puxa_alto', 1.25, puxa_alto, False, 0, ()),
        ('solta_alto', 1.35, solta_alto, False, 0, ()),
        ('coronhada', 1.0, coronhada, False, 0, ((0.4, 'vento'), (0.5, 'pisa'))),
        ('aberto', 1.7, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('tonto', 1.7, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('chamado', 1.3, chamado, False, 0, ((0.28, 'range'),)),
        ('baque', 0.4, baque, False, 0, ()),
        ('desperta', 1.3, desperta, False, 0, ((0.34, 'range'),)),
        ('b_vigilia', 7.2, b_parado(b_vigia_, 34), True, 0, ()),
        ('b_ronda', 1.12, lambda b: b_andada(b, b_vigia_, 1.28, 0.085, 0.62, 3, (-0.02, 0.016), 0.022, 7, yaw=(-7, 7)), True, 1.28, passos),
        ('b_guarda', 2.8, b_parado(b_guarda_, 4), True, 0, ()),
        ('b_passo', 0.78, lambda b: b_andada(b, b_guarda_, 0.96, 0.07, 0.64, 2, (0.0, 0.014), 0.02, 4, foot=0.02, yaw=(0, 36), wide=0.03, roll=(-10, 24)), True, 0.96, passos),
        ('b_mira', 1.15, b_mira, False, 0, ()),
        ('b_solta', 2.6, b_solta, False, 0, ((0.28, 'pisa'), (0.5, 'range'), (0.86, 'range'))),
    ]
    for name, seconds, make, loop, stride, marks in lista:
        if quais is None or name in quais: f.clip(name, seconds, make(b), loop, stride, marks)
    return f


if __name__ == '__main__':
    quais = [a[1:] for a in sys.argv if a.startswith('+')] or None
    look = next((a[6:] for a in sys.argv if a.startswith('-look=')), 'a')
    b = arqueiro()
    for letter, make in zip('abc', (batedor, vigia, besteiro)):
        if letter == look or '-sai' in sys.argv: make(b, letter)
    b.fecha()
    f = filme(b, quais)
    if '-sai' in sys.argv:
        f.export('arqueiro_oco')
        b.finish()
    else:
        curtos = ('vigilia', 'guarda', 'ronda', 'guarda_passo', 'correr', 'b_vigilia', 'b_ronda', 'b_guarda', 'b_passo')
        for name, *_ in f.clips:
            groups = 6 if name in curtos else 8
            antes = globals()['aparencia']
            tira(f, look, name, groups, 1.6, 64 if name not in ('correr', 'ronda', 'guarda_passo') else 80)
