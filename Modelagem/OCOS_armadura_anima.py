from OCOS_anima import *

vigia_ = quadro(mq=(0, -0.004, 0), q=(0, 0, 0), t=(-1, 0, 0), p=(-2, 0, 0), c=(2, 0, 0), pE=(-0.012, 0, 0.0), pD=(0.012, 0, 0.0), rE=(0, -14), rD=(0, 14), g=(0.4, 1.0, 0.12), d=(2, -84, 8), e=(-0.4, 0.92, 0.1), n=(-62, 0, 0), kD=(1, -0.6, -0.9))
guarda_ = quadro(mq=(0.0, -0.085, 0.0), q=(5, 24, 0), t=(5, 6, 0), p=(5, 4, 0), c=(-9, -32, 0), pE=(0.0, 0, 0.24), pD=(0.05, 0, -0.2), rE=(0, -4), rD=(0, 46), g=(0.47, 1.33, -0.1), d=(-14, -58, 12), e=(-0.1, 1.17, 0.52), n=(-6, -6, 0), kD=(1, -0.5, -0.8))


def vigilia(b):
    def pose(t):
        w = t * math.tau
        q = quadro(vigia_)
        olha = curve(t, (0, 0), (0.12, 0), (0.2, 26), (0.4, 26), (0.5, -20), (0.72, -20), (0.82, 0), (1, 0))
        slip = curve(t, (0.86, 0), (0.9, 1), (0.925, 1), (0.945, 0))
        q['c'] = q['c'] + vec(3 * math.sin(w) + 5 * slip, olha, 3 * math.sin(w + 1) - 8 * slip)
        q['mq'] = q['mq'] + vec(0.006 * math.sin(w), 0, 0)
        q['q'] = q['q'] + vec(0, 1.2 * math.sin(w), 0.7 * math.sin(w))
        q['p'] = q['p'] + vec(0, -1.5 * math.sin(w + 0.4), -0.8 * math.sin(w))
        q['g'] = q['g'] + vec(0, -0.03 * slip + 0.004 * math.sin(w * 2), 0)
        q['d'] = q['d'] + vec(0, 5 * slip + 0.8 * math.sin(w), 0)
        q['oD'] = vec(0, 0, 9 * slip)
        return chacoalha(resolve(b, q), t, 0.35)
    return pose


def ronda(b): return passada(b, vigia_, 1.28, 0.085, 0.62, 3, (-0.02, 0.016), 0.022, 7, 0.55, yaw=(-7, 7))


def guarda(b):
    def pose(t):
        w = t * math.tau
        q = quadro(guarda_)
        q['mq'] = q['mq'] + vec(0.014 * math.sin(w), 0.012 * math.sin(w * 2 + 0.5), 0.012 * math.cos(w))
        q['q'] = q['q'] + vec(1.2 * math.sin(w * 2), 2.2 * math.sin(w), 1.2 * math.sin(w))
        q['p'] = q['p'] + vec(1.4 * math.sin(w * 2 + 0.6), -2.4 * math.sin(w), 0)
        q['c'] = q['c'] + vec(2 * math.sin(w * 2 + 1.2), 3 * math.sin(w + 0.6), 3 * math.sin(w))
        q['g'] = q['g'] + vec(0.008 * math.sin(w), 0.018 * math.sin(w * 2 + 0.9), 0.016 * math.sin(w))
        q['d'] = q['d'] + vec(3 * math.sin(w + 0.4), 4 * math.sin(w * 2 + 1.0), 0)
        q['e'] = q['e'] + vec(0.008 * math.sin(w + 1), 0.014 * math.sin(w * 2 + 0.2), 0.012 * math.sin(w * 2))
        q['n'] = q['n'] + vec(2 * math.sin(w), 1.6 * math.sin(w * 2), 1.5 * math.sin(w))
        return chacoalha(resolve(b, q), t, 0.6)
    return pose


def guarda_passo(b): return passada(b, guarda_, 0.96, 0.07, 0.64, 2, (0.0, 0.014), 0.02, 4, 0.5, 0.02, (-4, 30), 0.03, (-10, 24))


def correr(b):
    base_ = quadro(guarda_, mq=(0, -0.05, 0), q=(9, 6, 0), t=(8, 0, 0), p=(6, 0, 0), c=(-15, -6, 0), pE=(0, 0, 0), pD=(0, 0, 0), g=(0.45, 1.26, -0.04), d=(16, -128, 10), e=(-0.2, 1.24, 0.42), n=(-14, -4, 0))
    return passada(b, base_, 2.15, 0.16, 0.46, 9, (-0.02, 0.034), 0.02, 12, 1.0, 0.0, (-3, 5), 0.0, (-14, 46), 14)


alto = quadro(guarda_, mq=(-0.02, -0.06, -0.07), q=(-3, 40, 0), t=(-7, 14, 3), p=(-10, 14, 6), c=(6, -58, -4), pE=(-0.02, 0, 0.26), pD=(0.06, 0, -0.24), rD=(0, 56), g=(0.36, 1.93, -0.16), d=(16, -152, -14), e=(-0.42, 1.16, 0.4), n=(-52, -8, -6), kD=(1, 0.1, -0.5))
contato = quadro(guarda_, mq=(0.02, -0.13, 0.14), q=(10, -6, 0), t=(10, -12, -3), p=(12, -16, -4), c=(-16, 26, 0), pE=(-0.02, 0, 0.18), pD=(0.03, 0, 0.32), rE=(18, -6), rD=(0, 12), g=(0.12, 1.27, 0.66), d=(-4, 8, -26), e=(-0.44, 1.1, 0.24), n=(-66, 2, -10), kD=(1, -0.5, -0.2))
baixa = quadro(contato, mq=(0.03, -0.16, 0.17), q=(13, -18, 0), t=(14, -18, -4), p=(16, -20, -6), c=(-22, 44, 0), rE=(26, -8), g=(-0.26, 0.83, 0.5), d=(-66, 44, -46), e=(-0.46, 1.08, 0.12), n=(-82, 6, -14), kD=(0.7, -0.4, 0.5))


def corte(b): return golpe(b, [(0, guarda_), (0.3, alto, 'freia'), (0.4, quadro(alto, g=(0.35, 1.95, -0.19), mq=(-0.02, -0.055, -0.085)), 'suave'), (0.485, contato, 'forte'), (0.56, baixa, 'freia'), (0.7, quadro(baixa, mq=(0.03, -0.15, 0.14)), 'suave'), (1, guarda_)], tremor=(0.3, 0.4, 0.006))


recuo = quadro(baixa, mq=(0.05, -0.14, 0.08), q=(8, -34, 0), t=(10, -24, -2), p=(10, -28, -4), c=(-14, 72, 0), g=(-0.5, 1.12, 0.18), d=(-122, 6, -88), e=(-0.36, 1.14, -0.06), n=(-104, 4, -8), kD=(0.2, 0.1, 1))
varre = quadro(contato, mq=(-0.02, -0.12, 0.2), q=(8, 16, 0), t=(8, 14, 0), p=(8, 16, 2), c=(-12, -34, 0), pE=(-0.06, 0, 0.44), pD=(0.05, 0, 0.12), rE=(0, -8), rD=(22, 34), g=(0.34, 1.26, 0.6), d=(18, 0, -92), e=(-0.4, 1.12, 0.26), n=(-60, 0, -6), kD=(1, -0.3, 0.1))
fora = quadro(varre, q=(6, 34, 0), t=(6, 24, 0), p=(4, 26, 4), c=(-8, -66, 0), g=(0.62, 1.32, 0.12), d=(98, -8, -100), e=(-0.3, 1.14, 0.38), n=(-30, -2, 0), kD=(0.6, -0.5, -1))


def reves(b): return golpe(b, [(0, baixa), (0.26, recuo, 'freia'), (0.36, quadro(recuo, g=(-0.52, 1.14, 0.14)), 'suave'), (0.47, varre, 'forte'), (0.56, fora, 'freia'), (0.7, fora), (1, guarda_)], tremor=(0.26, 0.36, 0.005))


puxa = quadro(guarda_, mq=(0.0, -0.1, -0.08), q=(3, 38, 0), t=(4, 12, 0), p=(4, 14, 0), c=(-6, -58, 0), g=(0.5, 1.42, -0.32), d=(-9, -4, 80), e=(-0.13, 1.14, 0.5), n=(-10, -4, 0), kD=(1, 0.1, -0.5))
fura = quadro(guarda_, mq=(0.02, -0.14, 0.2), q=(9, -4, 0), t=(9, -10, 0), p=(10, -16, 0), c=(-16, 24, 0), pE=(0, 0, 0.42), pD=(0.04, 0, -0.16), rE=(0, -4), rD=(26, 40), g=(0.16, 1.42, 0.68), d=(-7, 3, 84), e=(-0.26, 1.12, 0.4), n=(-26, -2, 0), kD=(1, -0.2, -0.2))


def estocada(b): return golpe(b, [(0, guarda_), (0.36, puxa, 'freia'), (0.46, quadro(puxa, g=(0.51, 1.42, -0.35)), 'suave'), (0.55, fura, 'forte'), (0.66, quadro(fura, mq=(0.02, -0.14, 0.19)), 'suave'), (1, guarda_)], tremor=(0.36, 0.46, 0.004))


encolhe = quadro(guarda_, mq=(-0.03, -0.14, -0.1), q=(8, 34, 0), t=(8, 10, 0), p=(9, 10, 0), c=(-14, -50, 4), g=(0.44, 1.16, -0.16), d=(0, -44, 20), e=(-0.1, 1.14, 0.36), n=(2, -10, 4))
empurra = quadro(guarda_, mq=(-0.02, -0.11, 0.26), q=(14, 30, 0), t=(11, 14, 0), p=(10, 16, 0), c=(-20, -56, 0), pE=(-0.02, 0, 0.5), pD=(0.05, 0, -0.12), rE=(0, -6), rD=(30, 44), g=(0.5, 1.12, -0.12), d=(16, -30, 20), e=(-0.12, 1.24, 0.82), n=(-2, -12, -2))


def escudada(b): return golpe(b, [(0, guarda_), (0.34, encolhe, 'freia'), (0.44, quadro(encolhe, mq=(-0.03, -0.15, -0.115)), 'suave'), (0.53, empurra, 'forte'), (0.64, quadro(empurra, e=(-0.12, 1.22, 0.79)), 'suave'), (1, guarda_)], tremor=(0.34, 0.44, 0.005, ('e', 'g')))


def aberto(b):
    solto = quadro(guarda_, mq=(0.0, -0.06, -0.2), q=(-14, 34, 0), t=(-14, 6, 3), p=(-16, 4, 5), c=(18, -24, -14), pE=(-0.04, 0.0, 0.14), pD=(0.06, 0, -0.4), rE=(-14, -8), rD=(0, 50), g=(0.6, 1.24, -0.16), d=(38, -20, 30), e=(-0.68, 1.3, 0.08), n=(-96, 14, 24), kD=(1, -0.3, -0.7))
    mole = quadro(solto, mq=(0.02, -0.17, -0.18), q=(14, 26, 2), t=(16, 0, -3), p=(16, -4, -5), c=(18, -16, 14), rE=(0, -8), g=(0.5, 0.78, 0.18), d=(14, 58, 10), e=(-0.56, 0.82, 0.16), n=(-70, 24, 18))
    def pose(t):
        q = passa(t, (0, guarda_), (0.12, solto, 'freia'), (0.3, solto), (0.46, mole, 'suave'), (0.74, mole), (1, guarda_))
        k = smooth((t - 0.4) / 0.1) * (1 - smooth((t - 0.74) / 0.12))
        q['c'] = q['c'] + vec(5 * k * math.sin(t * 22), 9 * k * math.sin(t * 15), 7 * k * math.cos(t * 17))
        q['mq'] = q['mq'] + vec(0.02 * k * math.sin(t * 14), 0, 0)
        return chacoalha(resolve(b, q), t, 1.0 + 2.4 * math.exp(-9 * max(0, t - 0.05)), 0.4, 3)
    return pose


def tonto(b):
    volta_ = quadro(guarda_, mq=(-0.03, -0.05, -0.16), q=(-12, 8, 3), t=(-12, -8, 4), p=(-14, -14, 6), c=(16, 24, -16), pD=(0.05, 0, -0.38), rE=(-10, -6), g=(0.6, 1.62, -0.22), d=(60, -78, 20), e=(-0.5, 1.22, 0.3), n=(-60, 8, 10), kD=(1, 0, -0.6))
    curva = quadro(volta_, mq=(0.03, -0.2, -0.1), q=(18, 14, -3), t=(18, 0, -5), p=(18, -4, -6), c=(20, -10, 18), rE=(0, -6), g=(0.42, 0.86, 0.3), d=(-6, 62, 8), e=(-0.42, 0.9, 0.3), n=(-44, 18, 10), kD=(1, -0.5, -0.5))
    def pose(t):
        q = passa(t, (0, guarda_), (0.1, volta_, 'freia'), (0.2, volta_), (0.4, curva, 'suave'), (0.78, curva), (1, guarda_))
        k = smooth((t - 0.34) / 0.1) * (1 - smooth((t - 0.76) / 0.14))
        q['c'] = q['c'] + vec(6 * k * math.sin(t * 20), 12 * k * math.sin(t * 13), 8 * k * math.cos(t * 15))
        q['q'] = q['q'] + vec(0, 0, 3 * k * math.sin(t * 13))
        q['mq'] = q['mq'] + vec(0.03 * k * math.sin(t * 13), 0, 0)
        return chacoalha(resolve(b, q), t, 1.0 + 2.0 * math.exp(-9 * max(0, t - 0.05)), 0.4, 3)
    return pose


def chamado(b):
    ergue = quadro(guarda_, mq=(0, -0.03, 0.0), q=(-2, 14, 0), t=(-4, 4, 0), p=(-6, 4, 0), c=(4, -18, 0), g=(0.36, 1.5, 0.22), d=(-24, -70, 60), e=(-0.22, 1.26, 0.46), n=(12, -4, 0), kD=(1, 0.1, -0.3))
    bate = quadro(ergue, mq=(0, -0.06, 0.02), p=(2, 0, 0), g=(0.18, 1.34, 0.56), d=(-58, -28, 60), e=(-0.2, 1.22, 0.46), n=(16, -2, 0))
    volta_ = quadro(ergue, g=(0.32, 1.48, 0.28), d=(-30, -62, 60))
    return golpe(b, [(0, guarda_), (0.2, ergue, 'freia'), (0.3, bate, 'forte'), (0.42, volta_, 'freia'), (0.52, bate, 'forte'), (0.6, bate), (1, guarda_)], 0.6)


def baque(b):
    rec = quadro(guarda_, mq=(0, -0.1, -0.07), q=(0, 26, 0), t=(-3, 7, 0), p=(-5, 6, 0), c=(2, -34, 4), e=(-0.1, 1.2, 0.38), n=(-4, 8, 3), g=(0.48, 1.3, -0.14))
    return golpe(b, [(0, guarda_), (0.22, rec, 'freia'), (1, guarda_, 'suave')], 0.3, None, 1.6)


livre_ = quadro(guarda_, e=None, n=None, mq=(0, -0.09, 0), q=(4, 30, 0), t=(4, 8, 0), p=(4, 10, 0), c=(-8, -44, 0), g=(0.3, 1.2, 0.18), d=(-14, -52, 8), h=(-0.085,), kD=(1, -0.6, -0.4), kE=(-1, -0.9, 0.2))
livre_alto = quadro(alto, e=None, n=None, g=(0.18, 1.98, -0.12), d=(4, -146, -6), h=(-0.085,), kD=(1, 0.1, 0.2), kE=(-1, 0.1, 0.4))
livre_contato = quadro(contato, e=None, n=None, g=(0.06, 1.24, 0.6), d=(-3, 10, -14), h=(-0.085,), kE=(-1, -0.5, 0.2))
livre_baixa = quadro(baixa, e=None, n=None, g=(-0.12, 0.8, 0.52), d=(-34, 52, -20), h=(-0.085,), kE=(-1, -0.4, 0.2))


def guarda2(b):
    def pose(t):
        w = t * math.tau
        q = quadro(livre_)
        q['mq'] = q['mq'] + vec(0.014 * math.sin(w), 0.012 * math.sin(w * 2 + 0.5), 0)
        q['p'] = q['p'] + vec(1.4 * math.sin(w * 2 + 0.6), -3 * math.sin(w), 0)
        q['c'] = q['c'] + vec(2 * math.sin(w * 2 + 1.2), 3 * math.sin(w), 3 * math.sin(w))
        q['g'] = q['g'] + vec(0.01 * math.sin(w), 0.02 * math.sin(w * 2 + 0.9), 0.014 * math.sin(w))
        q['d'] = q['d'] + vec(4 * math.sin(w + 0.4), 5 * math.sin(w * 2 + 1.0), 0)
        return chacoalha(resolve(b, q), t, 0.8)
    return pose


def passo2(b): return passada(b, livre_, 1.0, 0.075, 0.62, 3, (0.0, 0.016), 0.022, 5, 0.6, 0.02, (-4, 26), 0.03, (-10, 26))


def corte2(b): return golpe(b, [(0, livre_), (0.32, livre_alto, 'freia'), (0.42, quadro(livre_alto, g=(0.18, 2.0, -0.15)), 'suave'), (0.5, livre_contato, 'forte'), (0.58, livre_baixa, 'freia'), (0.76, quadro(livre_baixa, mq=(0.03, -0.15, 0.14)), 'suave'), (1, livre_)], tremor=(0.32, 0.42, 0.007))


def desperta(b):
    morto = quadro(vigia_, c=(26, 0, 8), p=(6, 0, 0), t=(3, 0, 0), g=(0.42, 0.98, 0.14), d=(6, -70, 8))
    acorda = quadro(vigia_, mq=(0, 0.004, 0), c=(-14, 0, -4), p=(-9, 0, 0), t=(-4, 0, 0))
    def pose(t):
        q = passa(t, (0, morto), (0.18, morto), (0.36, acorda, 'freia'), (0.52, acorda), (1, guarda_))
        k = math.exp(-((t - 0.36) / 0.09) ** 2)
        q['c'] = q['c'] + vec(0, 10 * k * math.sin(t * 90), 0)
        return chacoalha(resolve(b, q), t, 0.4 + 3 * k, 0.2, 5)
    return pose


def filme(b, quais=None):
    f = Filme(b)
    lista = [
        ('vigilia', 6.4, vigilia, True, 0, ()),
        ('ronda', 1.12, ronda, True, 1.28, ((0.03, 'passo'), (0.53, 'passo'))),
        ('guarda', 2.6, guarda, True, 0, ()),
        ('guarda_passo', 0.78, guarda_passo, True, 0.96, ((0.03, 'passo'), (0.53, 'passo'))),
        ('correr', 0.62, correr, True, 2.15, ((0.03, 'passo'), (0.53, 'passo'))),
        ('corte', 1.5, corte, False, 0, ((0.42, 'vento'), (0.56, 'pisa'))),
        ('reves', 1.3, reves, False, 0, ((0.38, 'vento'), (0.5, 'pisa'))),
        ('estocada', 1.2, estocada, False, 0, ((0.47, 'vento'), (0.56, 'pisa'))),
        ('escudada', 1.15, escudada, False, 0, ((0.45, 'vento'), (0.54, 'pisa'))),
        ('aberto', 1.7, aberto, False, 0, ((0.12, 'pisa'), (0.42, 'range'))),
        ('tonto', 1.7, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('chamado', 1.3, chamado, False, 0, ((0.3, 'bate'), (0.52, 'bate'))),
        ('baque', 0.4, baque, False, 0, ()),
        ('guarda2', 2.6, guarda2, True, 0, ()),
        ('passo2', 0.78, passo2, True, 1.0, ((0.03, 'passo'), (0.53, 'passo'))),
        ('corte2', 1.55, corte2, False, 0, ((0.44, 'vento'), (0.58, 'pisa'))),
        ('desperta', 1.3, desperta, False, 0, ((0.34, 'range'),)),
    ]
    for name, seconds, make, loop, stride, marks in lista:
        if quais is None or name in quais: f.clip(name, seconds, make(b), loop, stride, marks)
    return f


if __name__ == '__main__':
    quais = [a[1:] for a in sys.argv if a.startswith('+')] or None
    look = next((a[6:] for a in sys.argv if a.startswith('-look=')), 'a')
    b = armadura()
    for letter, make in zip('abcd', (cruzado, legionario, gotico, remendado)):
        if letter == look or '-sai' in sys.argv: make(b, letter)
    b.fecha()
    f = filme(b, quais)
    if '-sai' in sys.argv:
        f.export('armadura_oca')
        b.finish()
    else:
        for name, *_ in f.clips: tira(f, look, name, 9 if name in ('corte', 'reves', 'estocada', 'escudada', 'corte2', 'aberto', 'tonto', 'chamado', 'desperta') else 6, 1.45, 48 if name not in ('correr', 'ronda', 'guarda_passo') else 78)
