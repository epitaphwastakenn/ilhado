from OCOS_anima import *

vigia_ = quadro(mq=(0, -0.004, 0), q=(0, 0, 0), t=(-1, 0, 0), p=(-2, 0, 0), c=(2, 0, 0), pE=(-0.012, 0, 0), pD=(0.012, 0, 0), rE=(0, -14), rD=(0, 14), g=(0.44, 0.86, 0.16), d=(0, -89, -90), kD=(1, -0.5, -0.9), lE=(-0.4, 0.86, 0.03), wE=(0, 0, 0), kE=(-1, -0.5, -0.8))
guarda_ = quadro(mq=(0.0, -0.1, -0.02), q=(5, 34, 0), t=(4, 8, 0), p=(4, 8, 0), c=(-8, -48, 0), pE=(0.0, 0, 0.3), pD=(0.06, 0, -0.26), rE=(0, -2), rD=(0, 58), g=(0.32, 1.08, -0.24), d=(-10, -5, 0), h=(0.6,), kD=(0.9, -0.2, -0.9), kE=(-0.7, -1, 0.2))


def vigilia(b):
    def pose(t):
        w = t * math.tau
        q = quadro(vigia_)
        olha = curve(t, (0, 0), (0.1, 0), (0.2, -24), (0.42, -24), (0.52, 22), (0.74, 22), (0.84, 0), (1, 0))
        slip = curve(t, (0.88, 0), (0.915, 1), (0.94, 1), (0.955, 0))
        q['c'] = q['c'] + vec(3 * math.sin(w) + 7 * slip, olha, 2.5 * math.sin(w + 1) + 9 * slip)
        q['mq'] = q['mq'] + vec(0.007 * math.sin(w), 0, 0)
        q['q'] = q['q'] + vec(0, 1.2 * math.sin(w), 0.7 * math.sin(w))
        q['p'] = q['p'] + vec(0, -1.5 * math.sin(w + 0.4), -0.8 * math.sin(w))
        q['d'] = q['d'] + vec(0, 0.8 * math.sin(w), 0)
        q['lE'] = q['lE'] + vec(0, 0.004 * math.sin(w * 2) - 0.035 * slip, 0.01 * math.sin(w))
        q['oE'] = vec(0, 0, -11 * slip)
        return chacoalha(resolve(b, q), t, 0.35)
    return pose


def ronda(b):
    base_ = quadro(vigia_, g=(0.33, 1.17, 0.26), d=(8, -131, 0), kD=(1, -0.9, 0.0), lE=(-0.42, 0.87, 0.02))
    def pose(t):
        w = t * math.tau
        p = passada(b, base_, 1.28, 0.085, 0.62, 3, (-0.02, 0.016), 0.022, 7, 0.25, yaw=(-7, 7))(t)
        q = quadro(base_, lE=(-0.42, 0.88 + 0.02 * math.cos(w * 2), 0.03 - 0.2 * math.sin(w)), wE=(0, 14 * math.sin(w), 0))
        mao(b, p, 'E', q['lE'], eixo(q['wE']), vec(-1, -0.5, -0.8))
        return p
    return pose


def guarda(b):
    def pose(t):
        w = t * math.tau
        q = quadro(guarda_)
        q['mq'] = q['mq'] + vec(0.012 * math.sin(w), 0.012 * math.sin(w * 2 + 0.5), 0.016 * math.cos(w))
        q['q'] = q['q'] + vec(1.2 * math.sin(w * 2), 2.4 * math.sin(w), 1.2 * math.sin(w))
        q['p'] = q['p'] + vec(1.4 * math.sin(w * 2 + 0.6), -2.4 * math.sin(w), 0)
        q['c'] = q['c'] + vec(2 * math.sin(w * 2 + 1.2), 3 * math.sin(w + 0.6), 3 * math.sin(w))
        q['g'] = q['g'] + vec(0.008 * math.sin(w), 0.014 * math.sin(w * 2 + 0.9), 0.03 * math.sin(w))
        q['d'] = q['d'] + vec(1.8 * math.sin(w + 0.4), 2.2 * math.sin(w * 2 + 1.0), 3 * math.sin(w))
        return chacoalha(resolve(b, q), t, 0.6)
    return pose


def guarda_passo(b): return passada(b, guarda_, 0.96, 0.07, 0.64, 2, (0.0, 0.014), 0.02, 4, 0.35, 0.02, (-2, 40), 0.03, (-10, 24))


def correr(b):
    base_ = quadro(guarda_, mq=(0, -0.05, 0), q=(9, 6, 0), t=(8, 0, 0), p=(6, 0, 0), c=(-15, -6, 0), pE=(0, 0, 0), pD=(0, 0, 0), g=(0.42, 1.02, -0.12), d=(-26, -17, 0), h=(0.56,))
    return passada(b, base_, 2.1, 0.16, 0.46, 9, (-0.02, 0.034), 0.02, 12, 0.8, 0.0, (-3, 5), 0.0, (-14, 46), 14)


recolhe = quadro(guarda_, mq=(0.02, -0.13, -0.17), q=(4, 48, 0), t=(4, 12, 0), p=(3, 14, 0), c=(-6, -72, 0), pE=(0, 0, 0.26), pD=(0.08, 0, -0.34), rD=(0, 70), g=(0.4, 1.17, -0.62), d=(-9, -3, 0), h=(0.66,))
fura = quadro(guarda_, mq=(-0.01, -0.17, 0.3), q=(12, 2, 0), t=(12, -10, 0), p=(12, -14, 0), c=(-22, 18, 0), pE=(-0.02, 0, 0.62), pD=(0.05, 0, -0.22), rE=(0, -2), rD=(34, 40), g=(0.1, 1.24, 0.5), d=(-3, -1, 0), h=(0.26,), kD=(1, -0.4, -0.2))


def estocada(b): return golpe(b, [(0, guarda_), (0.36, recolhe, 'freia'), (0.45, quadro(recolhe, g=(0.4, 1.17, -0.66)), 'suave'), (0.54, fura, 'forte'), (0.64, quadro(fura, mq=(-0.01, -0.17, 0.29)), 'suave'), (1, guarda_)], tremor=(0.36, 0.45, 0.004))


abre_ = quadro(guarda_, mq=(0.02, -0.1, -0.1), q=(2, 46, 0), t=(2, 20, 0), p=(0, 22, 4), c=(-2, -84, 0), pD=(0.08, 0, -0.3), rD=(0, 64), g=(0.5, 1.28, -0.2), d=(92, -10, -84), h=(0.5,), kD=(1, 0.1, -0.7), kE=(-0.3, -1, 0.5))
meio = quadro(guarda_, mq=(0.0, -0.14, 0.12), q=(8, 0, 0), t=(8, -4, 0), p=(8, -4, 0), c=(-14, 8, 0), pE=(-0.02, 0, 0.34), pD=(0.06, 0, 0.0), rD=(18, 30), g=(0.14, 1.14, 0.44), d=(6, 3, -88), h=(0.42,), kD=(1, -0.3, 0.0))
fim = quadro(meio, mq=(-0.02, -0.13, 0.12), q=(6, -28, 0), t=(6, -20, 0), p=(4, -24, -3), c=(-6, 68, 0), rD=(26, 12), g=(-0.12, 1.16, 0.44), d=(-98, -4, -96), h=(0.4,), kD=(0.8, -0.2, 0.6), kE=(-1, -0.4, -0.2))


def varrida(b): return golpe(b, [(0, guarda_), (0.32, abre_, 'freia'), (0.42, quadro(abre_, d=(99, -11, -84)), 'suave'), (0.52, meio, 'entra'), (0.62, fim, 'freia'), (0.74, quadro(fim, d=(-103, -2, -96)), 'suave'), (1, guarda_)], tremor=(0.32, 0.42, 0.005))


ergue = quadro(guarda_, mq=(0, -0.02, -0.1), q=(-6, 20, 0), t=(-10, 8, 0), p=(-14, 8, 0), c=(12, -34, 0), pE=(0, 0, 0.24), pD=(0.06, 0, -0.24), g=(0.26, 1.72, -0.2), d=(6, -142, 0), h=(0.46,), kD=(1, 0.1, 0.1), kE=(-1, 0.1, 0.5))
finca = quadro(guarda_, mq=(0.0, -0.26, 0.2), q=(24, 6, 0), t=(20, -4, 0), p=(20, -4, 0), c=(-30, 2, 0), pE=(-0.03, 0, 0.42), pD=(0.06, 0, -0.06), rE=(0, -4), rD=(26, 34), g=(0.12, 0.94, 0.5), d=(-1, 33, 0), h=(0.4,), kD=(1, -0.2, 0.1), kE=(-1, -0.2, 0.2))
puxa = quadro(finca, mq=(0.0, -0.22, 0.08), q=(14, 10, 0), t=(10, 0, 0), p=(8, 0, 0), c=(-18, -8, 0), g=(0.16, 1.0, 0.36), d=(-1, 36, 0))


def talho(b):
    corpo = golpe(b, [(0, guarda_), (0.24, ergue, 'freia'), (0.33, quadro(ergue, g=(0.26, 1.75, -0.24)), 'suave'), (0.405, finca, 'forte'), (0.5, quadro(finca, mq=(0, -0.25, 0.19)), 'suave'), (0.56, puxa), (0.61, quadro(finca, mq=(0, -0.24, 0.17)), 'suave'), (0.68, puxa), (0.73, quadro(finca, mq=(0, -0.23, 0.16)), 'suave'), (0.82, quadro(guarda_, g=(0.34, 1.2, -0.2), d=(-6, -18, 0), q=(-4, 24, 0), c=(2, -34, 0)), 'freia'), (1, guarda_)], tremor=(0.24, 0.33, 0.006))
    return corpo


def coronhada(b):
    vira = quadro(guarda_, mq=(0.0, -0.1, -0.08), q=(2, 44, 0), t=(2, 14, 0), p=(2, 16, 0), c=(-4, -72, 0), g=(0.42, 1.2, -0.1), d=(118, -14, 0), h=(-0.34,), kD=(1, -0.2, -0.7), kE=(-0.5, -1, 0.4))
    bate = quadro(guarda_, mq=(0.0, -0.13, 0.2), q=(10, 4, 0), t=(8, -8, 0), p=(8, -10, 0), c=(-14, 14, 0), pE=(0, 0, 0.42), rD=(28, 40), g=(0.3, 1.3, 0.34), d=(174, 6, 0), h=(-0.36,), kD=(1, -0.1, -0.3), kE=(-1, -0.6, 0.3))
    return golpe(b, [(0, guarda_), (0.3, vira, 'freia'), (0.38, vira), (0.48, bate, 'forte'), (0.6, bate), (1, guarda_)])


def tonto(b):
    volta_ = quadro(guarda_, mq=(-0.02, -0.05, -0.18), q=(-12, 14, 3), t=(-12, 0, 4), p=(-14, -4, 6), c=(16, 6, -16), pD=(0.05, 0, -0.38), rE=(-10, -6), g=(0.42, 1.34, -0.2), d=(20, -64, 0), h=(0.4,))
    apoia = quadro(volta_, mq=(0.05, -0.24, 0.0), q=(20, 8, -4), t=(18, 0, -4), p=(18, 0, -5), c=(20, -8, 16), rE=(0, -6), pE=(-0.02, 0, 0.22), pD=(0.06, 0, -0.24), g=(0.24, 0.92, 0.42), d=(0, -86, -60), h=(0.34,), kD=(1, -0.3, -0.2), kE=(-1, -0.3, 0))
    def pose(t):
        q = passa(t, (0, guarda_), (0.1, volta_, 'freia'), (0.2, volta_), (0.38, apoia, 'suave'), (0.78, apoia), (1, guarda_))
        k = smooth((t - 0.34) / 0.1) * (1 - smooth((t - 0.76) / 0.14))
        q['c'] = q['c'] + vec(6 * k * math.sin(t * 20), 12 * k * math.sin(t * 13), 8 * k * math.cos(t * 15))
        q['q'] = q['q'] + vec(0, 0, 3 * k * math.sin(t * 13))
        q['mq'] = q['mq'] + vec(0.03 * k * math.sin(t * 13), 0, 0)
        return chacoalha(resolve(b, q), t, 1.0 + 2.0 * math.exp(-9 * max(0, t - 0.05)), 0.4, 3)
    return pose


def aberto(b): return tonto(b)


def chamado(b):
    sobe = quadro(vigia_, lE=None, wE=None, mq=(0, -0.02, 0.0), c=(-4, 0, 0), p=(-6, 0, 0), g=(0.4, 1.18, 0.26), d=(0, -88, -60), h=(-0.3,), kE=(-1, -0.5, 0.2))
    bate = quadro(sobe, mq=(0, -0.05, 0.0), p=(4, 0, 0), c=(4, 0, 0), g=(0.4, 0.86, 0.28))
    return golpe(b, [(0, guarda_), (0.24, sobe, 'freia'), (0.34, bate, 'forte'), (0.46, sobe, 'freia'), (0.56, bate, 'forte'), (0.66, bate), (1, guarda_)], 0.6)


def baque(b):
    rec = quadro(guarda_, mq=(0, -0.11, -0.09), q=(0, 34, 0), t=(-3, 9, 0), p=(-6, 8, 0), c=(2, -50, 4), g=(0.33, 1.12, -0.32), d=(-10, -9, 6))
    return golpe(b, [(0, guarda_), (0.22, rec, 'freia'), (1, guarda_, 'suave')], 0.3, None, 1.6)


def desperta(b):
    morto = quadro(vigia_, c=(26, 0, -8), p=(6, 0, 0), t=(3, 0, 0), d=(0, -80, -90), g=(0.44, 0.87, 0.14))
    acorda = quadro(vigia_, mq=(0, 0.004, 0), c=(-14, 0, 4), p=(-9, 0, 0), t=(-4, 0, 0), h=(0.42,))
    def pose(t):
        q = passa(t, (0, morto), (0.18, morto), (0.36, acorda, 'freia'), (0.52, acorda), (1, guarda_))
        if t < 0.45: q.pop('h', None)
        else: q.pop('lE', None)
        k = math.exp(-((t - 0.36) / 0.09) ** 2)
        q['c'] = q['c'] + vec(0, 10 * k * math.sin(t * 90), 0)
        return chacoalha(resolve(b, q), t, 0.4 + 3 * k, 0.2, 5)
    return pose


def filme(b, quais=None):
    f = Filme(b)
    lista = [
        ('vigilia', 6.8, vigilia, True, 0, ()),
        ('ronda', 1.12, ronda, True, 1.28, ((0.03, 'passo'), (0.53, 'passo'))),
        ('guarda', 2.8, guarda, True, 0, ()),
        ('guarda_passo', 0.78, guarda_passo, True, 0.96, ((0.03, 'passo'), (0.53, 'passo'))),
        ('correr', 0.62, correr, True, 2.1, ((0.03, 'passo'), (0.53, 'passo'))),
        ('estocada', 1.5, estocada, False, 0, ((0.46, 'vento'), (0.55, 'pisa'))),
        ('varrida', 1.75, varrida, False, 0, ((0.42, 'vento'), (0.54, 'pisa'))),
        ('talho', 2.6, talho, False, 0, ((0.33, 'vento'), (0.4, 'pisa'), (0.56, 'range'), (0.68, 'range'))),
        ('coronhada', 1.0, coronhada, False, 0, ((0.4, 'vento'), (0.5, 'pisa'))),
        ('aberto', 1.7, aberto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('tonto', 1.7, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('chamado', 1.3, chamado, False, 0, ((0.34, 'bate'), (0.56, 'bate'))),
        ('baque', 0.4, baque, False, 0, ()),
        ('desperta', 1.3, desperta, False, 0, ((0.34, 'range'),)),
    ]
    for name, seconds, make, loop, stride, marks in lista:
        if quais is None or name in quais: f.clip(name, seconds, make(b), loop, stride, marks)
    return f


if __name__ == '__main__':
    quais = [a[1:] for a in sys.argv if a.startswith('+')] or None
    look = next((a[6:] for a in sys.argv if a.startswith('-look=')), 'a')
    b = lanceiro()
    for letter, make in zip('abc', (lansquenete, capelo, lamelar)):
        if letter == look or '-sai' in sys.argv: make(b, letter)
    b.fecha()
    f = filme(b, quais)
    if '-sai' in sys.argv:
        f.export('lanceiro_oco')
        b.finish()
    else:
        curtos = ('vigilia', 'guarda', 'ronda', 'guarda_passo', 'correr')
        for name, *_ in f.clips: tira(f, look, name, 6 if name in curtos else 8, 1.75 if name not in ('estocada', 'varrida', 'talho') else 2.3, 64 if name not in ('correr', 'ronda', 'guarda_passo') else 80)
