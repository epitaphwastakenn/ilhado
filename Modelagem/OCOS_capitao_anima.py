from OCOS_anima import *

vigia_ = quadro(mq=(0, -0.004, 0), q=(0, 0, 0), t=(-2, 0, 0), p=(-4, 0, 0), c=(4, 0, 0), pE=(-0.03, 0, 0), pD=(0.03, 0, 0.02), rE=(0, -16), rD=(0, 18), g=(0.33, 1.1, 0.3), d=(0, 87, 90), lE=(-0.5, 1.2, 0.2), wE=(0, -90, 180), kD=(1, -0.3, -0.7), kE=(-1, -0.5, -0.6))
guarda_ = quadro(mq=(0, -0.08, 0), q=(4, -20, 0), t=(4, -4, 0), p=(4, -6, 0), c=(-8, 28, 0), pE=(-0.05, 0, -0.22), pD=(0.0, 0, 0.24), rE=(0, -46), rD=(0, 4), g=(0.36, 1.18, 0.36), d=(-10, -40, 10), lE=(-0.52, 1.16, -0.06), wE=(-14, -101, 180), kD=(1, -0.7, -0.3), kE=(-1, -0.4, -0.7))
livre_ = quadro(guarda_, lE=None, wE=None, mq=(0, -0.09, 0), q=(4, 26, 0), t=(3, 8, 0), p=(2, 10, 0), c=(-6, -40, 0), pE=(0, 0, 0.26), pD=(0.05, 0, -0.22), rE=(0, -2), rD=(0, 48), g=(0.27, 1.47, 0.0), d=(12, -104, 0), h=(-0.12,), kD=(1, -0.5, -0.5), kE=(-1, -0.7, 0.3))


def balanca(q, t, alvo='d', forte=1.0):
    w = t * math.tau
    q['mq'] = q['mq'] + vec(0.013 * math.sin(w), 0.011 * math.sin(w * 2 + 0.5), 0.012 * math.cos(w)) * forte
    q['q'] = q['q'] + vec(1.1 * math.sin(w * 2), 2.2 * math.sin(w), 1.1 * math.sin(w)) * forte
    q['p'] = q['p'] + vec(1.4 * math.sin(w * 2 + 0.6), -2.4 * math.sin(w), 0) * forte
    q['c'] = q['c'] + vec(2 * math.sin(w * 2 + 1.2), 3 * math.sin(w + 0.6), 2.4 * math.sin(w)) * forte
    q['g'] = q['g'] + vec(0.008 * math.sin(w), 0.018 * math.sin(w * 2 + 0.9), 0.014 * math.sin(w)) * forte
    q['d'] = q['d'] + vec(3 * math.sin(w + 0.4), 4 * math.sin(w * 2 + 1.0), 0) * forte
    if 'lE' in q:
        q['lE'] = q['lE'] + vec(0, 0.01 * math.sin(w * 2 + 0.3), 0.01 * math.sin(w)) * forte
        q['wE'] = q['wE'] + vec(0, 1.8 * math.sin(w), 0) * forte
    return q


def vigilia(b):
    def pose(t):
        w = t * math.tau
        q = quadro(vigia_)
        olha = curve(t, (0, 0), (0.1, 0), (0.22, 30), (0.44, 30), (0.56, -28), (0.78, -28), (0.9, 0), (1, 0))
        q['c'] = q['c'] + vec(2.4 * math.sin(w), olha, 2 * math.sin(w + 1))
        q['mq'] = q['mq'] + vec(0.006 * math.sin(w), 0, 0)
        q['p'] = q['p'] + vec(0, olha * 0.08 - 1.5 * math.sin(w + 0.4), -0.8 * math.sin(w))
        q['wE'] = q['wE'] + vec(0, 1.2 * math.sin(w), 0)
        return chacoalha(resolve(b, q), t, 0.3)
    return pose


def ronda(b):
    base_ = quadro(vigia_, g=(0.36, 1.17, 0.26), d=(10, -128, 0), kD=(1, -0.9, 0), lE=(-0.47, 1.24, 0.22), wE=(0, -86, 180))
    return passada(b, base_, 1.34, 0.09, 0.62, 3, (-0.02, 0.017), 0.024, 7, 0.35, yaw=(-8, 8))


def guarda(b): return lambda t: chacoalha(resolve(b, balanca(quadro(guarda_), t)), t, 0.6)


def guarda2(b): return lambda t: chacoalha(resolve(b, balanca(quadro(livre_), t)), t, 0.8)


def guarda_passo(b): return passada(b, guarda_, 1.0, 0.075, 0.64, 2, (0.0, 0.014), 0.022, 4, 0.4, 0.02, (-30, 4), 0.03, (-10, 24))


def passo2(b): return passada(b, livre_, 1.0, 0.075, 0.64, 2, (0.0, 0.014), 0.022, 4, 0.4, 0.02, (-2, 30), 0.03, (-10, 24))


def correr(b):
    base_ = quadro(guarda_, mq=(0, -0.05, 0), q=(9, 0, 0), t=(8, 0, 0), p=(6, 0, 0), c=(-15, 0, 0), pE=(0, 0, 0), pD=(0, 0, 0), g=(0.44, 1.24, 0.0), d=(16, -126, 10), lE=(-0.5, 1.2, 0.08), wE=(-10, -112, 180))
    return passada(b, base_, 2.2, 0.17, 0.46, 9, (-0.02, 0.034), 0.022, 11, 0.9, 0.0, (-3, 5), 0.0, (-14, 46), 14)


alto = quadro(guarda_, mq=(-0.01, -0.05, -0.08), q=(-3, 22, 0), t=(-7, 14, 3), p=(-10, 16, 6), c=(6, -46, -4), pE=(-0.05, 0, 0.0), pD=(0.03, 0, -0.1), rE=(0, -30), rD=(0, 40), g=(0.4, 1.96, -0.12), d=(18, -150, -14), lE=(-0.56, 1.2, 0.02), wE=(-24, -96, 180), kD=(1, 0.1, -0.5))
contato = quadro(guarda_, mq=(0.02, -0.14, 0.16), q=(10, -10, 0), t=(10, -14, -3), p=(12, -18, -4), c=(-16, 32, 0), pE=(-0.05, 0, -0.16), pD=(0.02, 0, 0.4), rE=(24, -40), rD=(0, 4), g=(0.14, 1.3, 0.68), d=(-4, 6, -26), lE=(-0.6, 1.14, -0.14), wE=(-34, -112, 180), kD=(1, -0.5, -0.2))
baixa = quadro(contato, mq=(0.03, -0.17, 0.18), q=(13, -20, 0), t=(14, -18, -4), p=(16, -20, -6), c=(-22, 46, 0), g=(-0.24, 0.86, 0.52), d=(-66, 40, -46), lE=(-0.62, 1.1, -0.2), wE=(-40, -116, 180), kD=(0.7, -0.4, 0.5))


def corte(b): return golpe(b, [(0, guarda_), (0.32, alto, 'freia'), (0.41, quadro(alto, g=(0.4, 1.98, -0.15), mq=(-0.01, -0.045, -0.095)), 'suave'), (0.495, contato, 'forte'), (0.57, baixa, 'freia'), (0.7, quadro(baixa, mq=(0.03, -0.16, 0.15)), 'suave'), (1, guarda_)], tremor=(0.32, 0.41, 0.006))


recuo = quadro(baixa, mq=(0.05, -0.14, 0.08), q=(8, -34, 0), t=(10, -22, -2), p=(10, -26, -4), c=(-14, 66, 0), g=(-0.46, 1.16, 0.24), d=(-122, 4, -88), kD=(0.2, 0.1, 1))
varre = quadro(contato, mq=(-0.02, -0.13, 0.2), q=(8, 12, 0), t=(8, 12, 0), p=(8, 14, 2), c=(-12, -28, 0), pE=(-0.06, 0, 0.12), pD=(0.03, 0, 0.42), rE=(20, -34), rD=(0, 8), g=(0.36, 1.32, 0.62), d=(16, -4, -92), lE=(-0.56, 1.12, 0.06), wE=(-10, -104, 180), kD=(1, -0.3, 0.1))
fora = quadro(varre, q=(6, 26, 0), t=(6, 22, 0), p=(4, 24, 4), c=(-8, -56, 0), g=(0.64, 1.42, 0.14), d=(98, -14, -100), kD=(0.6, -0.5, -1))


def reves(b): return golpe(b, [(0, baixa), (0.27, recuo, 'freia'), (0.37, quadro(recuo, g=(-0.48, 1.18, 0.2)), 'suave'), (0.48, varre, 'forte'), (0.57, fora, 'freia'), (0.7, fora), (1, guarda_)], tremor=(0.27, 0.37, 0.005))


def bate_haste(b):
    sobe = quadro(guarda_, mq=(0, -0.01, -0.05), q=(-5, -14, 0), t=(-8, -4, 0), p=(-12, -4, 0), c=(10, 18, 0), g=(0.52, 1.22, 0.1), d=(50, -30, 20), lE=(-0.22, 1.74, 0.36), wE=(0, -92, 180), kE=(-1, 0, -0.2))
    desce = quadro(sobe, mq=(0, -0.24, 0.06), q=(20, -10, 0), t=(16, -2, 0), p=(16, 0, 0), c=(-26, 12, 0), pD=(0.06, 0, 0.26), g=(0.58, 1.0, 0.12), d=(60, -10, 20), lE=(-0.18, 1.14, 0.52), wE=(0, -89, 180))
    return golpe(b, [(0, guarda_), (0.3, sobe, 'freia'), (0.38, quadro(sobe, lE=(-0.22, 1.78, 0.34)), 'suave'), (0.455, desce, 'forte'), (0.68, quadro(desce, mq=(0, -0.22, 0.05)), 'suave'), (1, guarda_)], tremor=(0.3, 0.38, 0.006, ('lE', 'g')))


def ordem(b):
    chama_ = quadro(guarda_, mq=(0, 0.004, 0.0), q=(-3, -10, 0), t=(-8, 0, 0), p=(-12, 4, 0), c=(-2, 6, 0), pE=(-0.06, 0, -0.14), pD=(0.03, 0, 0.18), rE=(0, -34), rD=(0, 6), g=(0.46, 1.62, 0.52), d=(2, -20, 0), lE=(-0.36, 1.92, 0.06), wE=(0, -92, 180), kE=(-1, 0.1, -0.3), kD=(1, -0.3, 0))
    junta = quadro(guarda_, mq=(0, -0.12, -0.02), q=(8, -16, 0), t=(8, 0, 0), p=(10, 0, 0), c=(-10, 16, 0), g=(0.4, 1.1, 0.2), d=(10, -20, 0), lE=(-0.42, 1.06, 0.12), wE=(0, -95, 180))
    def pose(t):
        q = passa(t, (0, guarda_), (0.24, junta, 'suave'), (0.48, chama_, 'freia'), (0.8, chama_), (1, guarda_))
        k = smooth((t - 0.42) / 0.08) * (1 - smooth((t - 0.76) / 0.1))
        q['wE'] = q['wE'] + vec(0, 5 * k * math.sin((t - 0.42) * 26), 0)
        W = euler(0, 0, 13 * k * math.sin((t - 0.42) * 30 + 0.6))
        q['lE'] = q['lE'] + vec(0.05 * k * math.sin((t - 0.42) * 30), 0, 0)
        p = resolve(b, q)
        turn = world(b, p)['maoE'][0]
        p.turns['haste'] = turn.T @ W @ turn @ p.turns['haste']
        return chacoalha(p, t, 0.8, 0.4, 2)
    return pose


def finca(b):
    ergue = quadro(guarda_, mq=(0, 0.0, -0.06), q=(-5, -16, 0), t=(-10, -4, 0), p=(-14, -4, 0), c=(12, 20, 0), g=(0.5, 1.2, 0.1), d=(40, -30, 20), lE=(-0.44, 1.82, 0.26), wE=(0, -90, 180), kE=(-1, 0, -0.2))
    crava = quadro(ergue, mq=(0, -0.28, 0.04), q=(22, -14, 4), t=(18, -4, 3), p=(16, -4, 3), c=(-28, 18, 0), g=(0.56, 0.98, 0.1), d=(50, -6, 20), lE=(-0.5, 1.12, 0.36), wE=(0, -89, 180))
    larga = quadro(livre_, mq=(0, -0.06, 0), q=(2, 0, 0), t=(0, 0, 0), p=(-2, 0, 0), c=(-2, 0, 0), g=(0.12, 1.3, 0.42), d=(0, -78, 0))
    solto = quadro(crava, mq=(0, -0.2, 0.02), q=(12, -8, 0), t=(8, 0, 0), p=(6, 0, 0), c=(-14, 8, 0), g=(0.34, 1.16, 0.34), d=(10, -50, 0), lE=(-0.3, 1.24, 0.42))
    def pose(t):
        if t < 0.72: q = passa(t, (0, guarda_), (0.3, ergue, 'freia'), (0.39, quadro(ergue, lE=(-0.44, 1.86, 0.24)), 'suave'), (0.47, crava, 'forte'), (0.6, quadro(crava, mq=(0, -0.26, 0.03)), 'suave'), (0.72, solto))
        else:
            q = passa(t, (0.72, quadro(solto, lE=None, wE=None, h=(0.02,))), (0.84, larga, 'suave'), (1, livre_))
        return chacoalha(resolve(b, treme(q, t, 0.3, 0.39, 0.006, ('lE',))), t, 0.8, 0.4, 2)
    return pose


d_abre = quadro(livre_, mq=(0.02, -0.09, -0.1), q=(2, 46, 0), t=(2, 20, 0), p=(0, 22, 4), c=(-2, -82, 0), rD=(0, 60), g=(0.5, 1.46, -0.22), d=(116, -34, -78), kD=(1, 0.1, -0.7), kE=(-0.2, -0.6, 0.8))
d_meio = quadro(livre_, mq=(0.0, -0.15, 0.16), q=(9, 0, 0), t=(8, -8, 0), p=(8, -10, 0), c=(-14, 16, 0), pE=(-0.02, 0, 0.24), pD=(0.04, 0, 0.3), rE=(18, -4), rD=(0, 14), g=(0.12, 1.3, 0.6), d=(4, 2, -88), kD=(1, -0.3, 0.1), kE=(-1, -0.5, 0.2))
d_fim = quadro(d_meio, mq=(-0.02, -0.15, 0.16), q=(8, -26, 0), t=(6, -20, 0), p=(6, -24, -3), c=(-8, 64, 0), g=(-0.26, 1.2, 0.42), d=(-106, 4, -94), kD=(0.4, -0.1, 0.9), kE=(-1, -0.2, -0.4))


def duelo1(b): return golpe(b, [(0, livre_), (0.3, d_abre, 'freia'), (0.4, quadro(d_abre, d=(122, -36, -78)), 'suave'), (0.5, d_meio, 'forte'), (0.59, d_fim, 'freia'), (0.74, d_fim), (1, livre_)], tremor=(0.3, 0.4, 0.006))


s_abre = quadro(d_fim, mq=(0.03, -0.17, 0.06), q=(10, -36, 0), t=(12, -22, -3), p=(12, -26, -5), c=(-14, 78, 0), g=(-0.4, 0.98, 0.22), d=(-132, 22, -96))
s_meio = quadro(d_meio, mq=(-0.01, -0.12, 0.22), q=(6, 6, 0), t=(4, 8, 0), p=(2, 10, 2), c=(-6, -18, 0), pE=(-0.03, 0, 0.5), pD=(0.05, 0, 0.0), rE=(0, -4), rD=(22, 24), g=(0.18, 1.42, 0.62), d=(4, -14, -108))
s_fim = quadro(s_meio, mq=(0, -0.07, 0.18), q=(0, 26, 0), t=(-4, 18, 0), p=(-8, 20, 5), c=(2, -58, 0), g=(0.46, 1.84, 0.12), d=(88, -58, -120), kD=(1, 0.1, -0.5), kE=(-0.6, 0.1, 0.7))


def duelo2(b): return golpe(b, [(0, d_fim), (0.26, s_abre, 'freia'), (0.35, quadro(s_abre, d=(-138, 24, -96)), 'suave'), (0.47, s_meio, 'forte'), (0.57, s_fim, 'freia'), (0.72, s_fim), (1, livre_)], tremor=(0.26, 0.35, 0.006))


e_alto = quadro(livre_, mq=(0, 0.0, -0.1), q=(-7, 18, 0), t=(-11, 6, 0), p=(-15, 6, 0), c=(12, -28, 0), pE=(0, 0, 0.24), pD=(0.05, 0, -0.22), g=(0.1, 2.02, -0.1), d=(2, -152, 0), kD=(1, 0.1, 0.2), kE=(-1, 0.1, 0.4))
e_crava = quadro(livre_, mq=(0.0, -0.3, 0.24), q=(26, 4, 0), t=(20, -4, 0), p=(20, -4, 0), c=(-32, 4, 0), pE=(-0.03, 0, 0.3), pD=(0.03, 0, 0.42), rE=(30, -4), rD=(0, 8), g=(0.05, 0.86, 0.66), d=(0, 38, 0), kD=(1, -0.2, 0.1), kE=(-1, -0.2, 0.2))
e_puxa = quadro(e_crava, mq=(0, -0.24, 0.12), q=(14, 8, 0), t=(10, 0, 0), p=(6, 0, 0), c=(-16, -8, 0), g=(0.06, 0.93, 0.54), d=(0, 42, 0))


def duelo3(b): return golpe(b, [(0, livre_), (0.22, e_alto, 'freia'), (0.31, quadro(e_alto, g=(0.1, 2.05, -0.14)), 'suave'), (0.375, e_crava, 'forte'), (0.48, quadro(e_crava, mq=(0, -0.29, 0.23)), 'suave'), (0.55, e_puxa), (0.61, quadro(e_crava, mq=(0, -0.28, 0.21)), 'suave'), (0.68, e_puxa), (0.73, quadro(e_crava, mq=(0, -0.27, 0.2)), 'suave'), (0.83, quadro(livre_, g=(0.24, 1.3, 0.2), d=(8, -60, 0), q=(-4, 18, 0), c=(2, -28, 0)), 'freia'), (1, livre_)], tremor=(0.22, 0.31, 0.007))


i_recolhe = quadro(livre_, mq=(0.02, -0.18, -0.2), q=(10, 50, 0), t=(8, 12, 0), p=(6, 14, 0), c=(-14, -74, 0), pE=(0, 0, 0.3), pD=(0.07, 0, -0.36), rD=(0, 66), g=(0.42, 1.22, -0.4), d=(-4, -2, 78), kD=(1, 0.1, -0.8), kE=(-0.4, -0.9, 0.6))
i_voa = quadro(livre_, mq=(0.0, -0.22, 0.34), q=(20, -4, 0), t=(14, -10, 0), p=(12, -14, 0), c=(-34, 24, 0), pE=(-0.02, 0, 0.66), pD=(0.05, 0.06, -0.44), rE=(0, -2), rD=(52, 22), g=(0.08, 1.36, 0.62), d=(-1, 1, 84), kD=(1, -0.3, -0.1), kE=(-1, -0.6, 0.2))


def investida(b): return golpe(b, [(0, livre_), (0.3, i_recolhe, 'freia'), (0.42, quadro(i_recolhe, g=(0.42, 1.22, -0.46), mq=(0.02, -0.2, -0.24)), 'suave'), (0.5, i_voa, 'forte'), (0.68, quadro(i_voa, mq=(0, -0.2, 0.32)), 'suave'), (0.82, quadro(i_voa, mq=(0, -0.18, 0.2), rD=(30, 24), pD=(0.05, 0, -0.26))), (1, livre_)], tremor=(0.3, 0.42, 0.006))


def zonzo(b, base_, volta_, curva):
    def pose(t):
        q = passa(t, (0, base_), (0.1, volta_, 'freia'), (0.2, volta_), (0.4, curva, 'suave'), (0.78, curva), (1, base_))
        k = smooth((t - 0.34) / 0.1) * (1 - smooth((t - 0.76) / 0.14))
        q['c'] = q['c'] + vec(6 * k * math.sin(t * 20), 12 * k * math.sin(t * 13), 8 * k * math.cos(t * 15))
        q['q'] = q['q'] + vec(0, 0, 3 * k * math.sin(t * 13))
        return chacoalha(resolve(b, q), t, 1.0 + 2.0 * math.exp(-9 * max(0, t - 0.05)), 0.4, 3)
    return pose


def tonto(b):
    volta_ = quadro(guarda_, mq=(-0.03, -0.05, -0.16), q=(-12, -6, 3), t=(-12, -4, 4), p=(-14, -6, 6), c=(16, 10, -14), pE=(-0.05, 0, -0.36), rD=(-10, 6), g=(0.6, 1.5, -0.1), d=(60, -70, 20), lE=(-0.5, 1.3, 0.12), wE=(0, -80, 180))
    return zonzo(b, guarda_, volta_, quadro(volta_, mq=(-0.06, -0.24, 0.02), q=(20, -8, 5), t=(18, 0, 5), p=(16, 0, 6), c=(18, 6, -16), rD=(0, 6), g=(0.46, 0.84, 0.28), d=(10, 56, 8), lE=(-0.3, 1.12, 0.4), wE=(0, -86, 180)))


def tonto2(b):
    volta_ = quadro(livre_, mq=(-0.03, -0.05, -0.16), q=(-12, 8, 3), t=(-12, -4, 4), p=(-14, -8, 6), c=(16, 10, -14), pD=(0.05, 0, -0.38), rE=(-10, -4), g=(0.4, 1.62, 0.0), d=(40, -96, 0))
    return zonzo(b, livre_, volta_, quadro(volta_, mq=(0.0, -0.3, 0.02), q=(22, 6, 0), t=(20, 0, 0), p=(18, 0, 0), c=(20, 0, 14), pE=(-0.02, 0, 0.24), rE=(0, -4), g=(0.08, 0.98, 0.56), d=(0, 82, 90)))


def chamado(b):
    ergue = quadro(guarda_, mq=(0, -0.02, 0), q=(-3, -8, 0), t=(-6, 0, 0), p=(-10, 2, 0), c=(2, 4, 0), g=(0.48, 1.74, 0.34), d=(4, -62, 0), kD=(1, -0.1, -0.1), lE=(-0.48, 1.3, 0.12), wE=(0, -90, 180))
    aponta = quadro(ergue, mq=(0, -0.08, 0.06), q=(6, -14, 0), t=(6, -4, 0), p=(6, -6, 0), c=(-8, 20, 0), g=(0.3, 1.5, 0.76), d=(-2, 0, 0))
    return golpe(b, [(0, guarda_), (0.3, ergue, 'freia'), (0.44, ergue), (0.56, aponta, 'forte'), (0.78, aponta), (1, guarda_)], 0.6)


def baque(b): return golpe(b, [(0, guarda_), (0.22, quadro(guarda_, mq=(0, -0.09, -0.06), t=(-3, -4, 0), p=(-6, -6, 0), c=(2, 28, 4)), 'freia'), (1, guarda_)], 0.3, None, 1.6)


def baque2(b): return golpe(b, [(0, livre_), (0.22, quadro(livre_, mq=(0, -0.1, -0.06), t=(-3, 8, 0), p=(-6, 10, 0), c=(2, -40, 4)), 'freia'), (1, livre_)], 0.3, None, 1.6)


def desperta(b):
    morto = quadro(vigia_, c=(28, 0, 6), p=(8, 0, 0), t=(4, 0, 0))
    acorda = quadro(vigia_, mq=(0, 0.004, 0), c=(-14, 0, -4), p=(-10, 0, 0), t=(-5, 0, 0))
    def pose(t):
        q = passa(t, (0, morto), (0.18, morto), (0.38, acorda, 'freia'), (0.54, acorda), (1, guarda_))
        k = math.exp(-((t - 0.38) / 0.09) ** 2)
        q['c'] = q['c'] + vec(0, 10 * k * math.sin(t * 90), 0)
        return chacoalha(resolve(b, q), t, 0.4 + 3 * k, 0.2, 5)
    return pose


def joelho(b, q):
    p = resolve(b, q)
    return p


def ajoelha_(b, base_, com_haste):
    extra = dict(lE=(-0.5, 1.24, 0.16), wE=(0, -84, 180)) if com_haste else {}
    final = dict(lE=(-0.44, 0.96, 0.24), wE=(0, -90, 180)) if com_haste else {}
    recua = quadro(base_, mq=(0.0, -0.05, -0.18), q=(-14, 6, 3), t=(-16, 0, 4), p=(-18, 0, 6), c=(-20, 0, -10), pE=(-0.03, 0, 0.12), pD=(0.06, 0, -0.34), rE=(-10, -4), rD=(0, 30), g=(0.42, 1.2, 0.2), d=(30, -20, 0), **extra)
    ampara = quadro(recua, mq=(0.0, -0.2, 0.0), q=(14, 4, 0), t=(12, 0, 0), p=(12, 0, 0), c=(6, 0, 8), pE=(-0.02, 0, 0.3), rE=(0, -4), rD=(26, 20), g=(0.12, 1.12, 0.5), d=(0, 80, 90), **({k: v for k, v in extra.items()}))
    cai = quadro(ampara, mq=(0.0, -0.45, 0.02), q=(8, 2, 0), t=(10, 0, 0), p=(12, 0, 0), c=(10, 0, 4), pE=(-0.02, 0, 0.34), pD=(0.05, 0.0, -0.4), rE=(0, -4), rD=(62, 10), g=(0.08, 0.92, 0.5), d=(0, 86, 90), kD=(1, -0.2, -0.3), kE=(-1, -0.2, -0.3), **final)
    curva_ = quadro(cai, mq=(0.0, -0.46, 0.03), t=(16, 0, 0), p=(20, 0, 0), c=(34, 0, 6))
    def pose(t):
        q = passa(t, (0, base_), (0.12, recua, 'freia'), (0.2, recua), (0.38, ampara, 'suave'), (0.5, cai, 'forte'), (0.6, cai), (0.84, curva_), (1, curva_))
        return chacoalha(resolve(b, q), t, 0.6 + 2.0 * math.exp(-12 * abs(t - 0.5)), 0.4, 3)
    return pose


def filme(b, quais=None):
    f = Filme(b)
    passos = ((0.03, 'passo'), (0.53, 'passo'))
    lista = [
        ('vigilia', 7.0, vigilia, True, 0, ()),
        ('ronda', 1.16, ronda, True, 1.34, passos),
        ('guarda', 3.0, guarda, True, 0, ()),
        ('guarda_passo', 0.82, guarda_passo, True, 1.0, passos),
        ('correr', 0.64, correr, True, 2.2, passos),
        ('guarda2', 3.0, guarda2, True, 0, ()),
        ('passo2', 0.82, passo2, True, 1.0, passos),
        ('corte', 1.45, corte, False, 0, ((0.42, 'vento'), (0.56, 'pisa'))),
        ('reves', 1.25, reves, False, 0, ((0.38, 'vento'), (0.5, 'pisa'))),
        ('bate_haste', 1.65, bate_haste, False, 0, ((0.38, 'vento'), (0.45, 'pisa'))),
        ('ordem', 1.75, ordem, False, 0, ((0.22, 'range'), (0.46, 'pisa'))),
        ('finca', 1.7, finca, False, 0, ((0.4, 'vento'), (0.47, 'pisa'), (0.8, 'range'))),
        ('duelo1', 1.3, duelo1, False, 0, ((0.4, 'vento'), (0.52, 'pisa'))),
        ('duelo2', 1.1, duelo2, False, 0, ((0.36, 'vento'), (0.48, 'pisa'))),
        ('duelo3', 2.7, duelo3, False, 0, ((0.31, 'vento'), (0.37, 'pisa'), (0.55, 'range'), (0.68, 'range'))),
        ('investida', 1.75, investida, False, 0, ((0.42, 'vento'), (0.52, 'pisa'))),
        ('aberto', 1.6, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('tonto', 1.6, tonto, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('aberto2', 1.6, tonto2, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('tonto2', 1.6, tonto2, False, 0, ((0.1, 'pisa'), (0.38, 'range'))),
        ('chamado', 1.4, chamado, False, 0, ((0.28, 'range'), (0.55, 'vento'))),
        ('baque', 0.4, baque, False, 0, ()),
        ('baque2', 0.4, baque2, False, 0, ()),
        ('desperta', 1.3, desperta, False, 0, ((0.36, 'range'),)),
        ('ajoelha', 1.75, lambda b: ajoelha_(b, guarda_, True), False, 0, ((0.12, 'pisa'), (0.5, 'bate'))),
        ('ajoelha2', 1.75, lambda b: ajoelha_(b, livre_, False), False, 0, ((0.12, 'pisa'), (0.5, 'bate'))),
    ]
    for name, seconds, make, loop, stride, marks in lista:
        if quais is None or name in quais: f.clip(name, seconds, make(b), loop, stride, marks)
    return f


if __name__ == '__main__':
    quais = [a[1:] for a in sys.argv if a.startswith('+')] or None
    look = next((a[6:] for a in sys.argv if a.startswith('-look=')), 'a')
    b = capitao()
    for letter, make in zip('ab', (marechal, condestavel)):
        if letter == look or '-sai' in sys.argv: make(b, letter)
    b.fecha()
    f = filme(b, quais)
    if '-sai' in sys.argv:
        f.export('capitao_oco')
        b.finish()
    else:
        curtos = ('vigilia', 'guarda', 'ronda', 'guarda_passo', 'correr', 'guarda2', 'passo2')
        bare = ('guarda2', 'passo2', 'duelo1', 'duelo2', 'duelo3', 'investida', 'tonto2', 'ajoelha2')
        for name, *_ in f.clips:
            old = b.parts
            if name in bare: b.parts = [p for p in old if not p[0].startswith(('haste', 'brilhohaste'))]
            tira(f, look, name, 6 if name in curtos else 8, 1.7 if name in bare else 2.1, 60 if name not in ('correr', 'ronda', 'guarda_passo') else 78)
            b.parts = old
