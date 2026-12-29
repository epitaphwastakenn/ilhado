import math, os, random, sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter
import MATERIA
from MATERIA_texturas import Tela, X, Y, blocos, celulas, destino, grao, lascas, manchas, n, ruido, suave, veia


def pinta_barro():
    t = Tela(4.0)
    col = X * 20
    ident = np.floor(col).astype(int) % 20
    fila = np.floor(Y * 8).astype(int) % 8
    onda = np.cos((col % 1 - 0.5) * math.pi)
    capa = ident % 2 == 0
    t.h += np.where(capa, 0.052 * np.sqrt(np.clip(onda, 0, 1)), 0.018 * (1 - onda))
    t.h = gaussian_filter(t.h, 1.6, mode='wrap')
    v = np.random.default_rng(161).uniform(-1, 1, (8, 20))[fila, ident]
    t.tom *= 1 + v * 0.07
    t.cor = np.clip(0.52 + np.random.default_rng(162).uniform(-1, 1, (8, 20))[fila, ident] * 0.08, 0, 1)
    t.tom *= np.where(capa, 1.07, 0.7 + 0.2 * (1 - onda))
    sobe = (Y * 8) % 1
    t.tom *= 1 - 0.3 * suave(0.86, 1.0, sobe) + 0.12 * suave(0.05, 0.01, sobe)
    limo = suave(0.9, 2.0, ruido(163, 9) * 0.7 + ruido(164, 40) * 0.5)
    t.tom *= 1 - limo * 0.22
    grao(t, 165, 0.045, 80)
    t.grava('barro', 0.8)


def pinta_ardosia():
    t = Tela(4.0)
    rng = random.Random(171)
    linhas = []
    for j in range(16):
        ws, u0 = [rng.uniform(0.2, 0.36) for _ in range(14)], rng.uniform(0, 4)
        ws = [w * 4 / sum(ws) for w in ws]
        linhas.append((j / 4, (j + 1) / 4, [((u0 + sum(ws[:i])) % 4, w) for i, w in enumerate(ws)]))
    _, dentro = blocos(t, linhas, semente=172, tons=(0.8, 1.18), junta=0.01, raio=0.01, incl=0.05, relevo=0.006, torto=0.003, gasto=0.3, funda=0.4)
    sobe = (Y * 16) % 1
    t.gy += -0.12 * dentro
    t.tom *= 1 - 0.3 * suave(0.78, 1.0, sobe) + 0.1 * suave(0.16, 0.03, sobe)
    grao(t, 173, 0.035, 70)
    manchas(t, 174, 0.07, 4)
    t.grava('ardosia')


def pinta_asfalto():
    t = Tela(4.0)
    ident, _ = celulas(181, 60000)
    v = np.random.default_rng(182).uniform(-1, 1, 60000)
    t.tom *= 1 + v[ident] * 0.12
    t.h += v[ident] * 0.0006
    manchas(t, 183, 0.045, 3)
    t.cor = np.clip(0.5 + 0.06 * ruido(186, 4), 0, 1)
    t.grava('asfalto', 0.6)


def pinta_calcada():
    t = Tela(4.0)
    linhas = [(j * 0.5, (j + 1) * 0.5, [((j % 2) * 0.5 + i, 1.0) for i in range(4)]) for j in range(8)]
    _, dentro = blocos(t, linhas, semente=191, tons=(0.9, 1.09), junta=0.016, raio=0.012, incl=0.018, relevo=0.006, torto=0.002, gasto=0.14, funda=0.56)
    lascas(t, 192, 500, dentro, 0.04, fatia=0.1)
    manchas(t, 193, 0.07, 4)
    chiclete = suave(2.5, 2.9, ruido(194, 34))
    t.tom *= 1 - chiclete * 0.18
    grao(t, 195, 0.045, 130)
    t.grava('calcada')


def pinta_pintada():
    t = Tela(4.0)
    q = ruido(201, 4, 60) * 0.7 + ruido(202, 9, 150) * 0.5
    t.tom *= 1 + np.clip(q, -1.8, 1.8) * 0.035
    t.h += q * 0.0007
    lasca = suave(2.0, 2.3, ruido(203, 9, 44) * 0.75 + ruido(204, 40, 90) * 0.55 + ruido(205, 3) * 0.45)
    t.tom *= 1 - lasca * 0.2
    t.h -= lasca * 0.0015
    t.cor = np.clip(0.5 + lasca * 0.28 + 0.05 * ruido(206, 3), 0, 1)
    manchas(t, 207, 0.035, 4)
    t.grava('pintada')


def pinta_zinco():
    t = Tela(4.0)
    onda = np.sin(X * math.tau * 32)
    t.h += onda * 0.012
    t.tom *= 1 + onda * 0.13
    chapa = np.floor(X * 4).astype(int) * 3 + np.floor(Y * 2).astype(int)
    v = np.random.default_rng(211).uniform(-1, 1, 16)[chapa % 16]
    t.tom *= 1 + v * 0.06
    t.tom *= 1 - 0.35 * suave(0.006, 0.0, np.abs((X * 4 + 0.5) % 1 - 0.5) / 4) - 0.3 * suave(0.005, 0.0, np.abs((Y * 2 + 0.5) % 1 - 0.5) / 2)
    ferrugem = suave(0.9, 2.1, ruido(212, 26, 3) * 0.7 + ruido(213, 6) * 0.6 + ruido(214, 60) * 0.25)
    t.tom *= 1 - ferrugem * 0.2
    t.cor = np.clip(0.46 + ferrugem * 0.42, 0, 1)
    grao(t, 215, 0.02, 120)
    t.grava('zinco', 0.75)


def pinta_adobe():
    t = Tela(4.0)
    t.h += ruido(221, 5) * 0.007 + ruido(222, 16) * 0.0022
    risca = suave(1.7, 2.3, ruido(223, 60, 170) * 0.8 + ruido(224, 12) * 0.5) + suave(1.8, 2.4, ruido(225, 170, 70) * 0.8 + ruido(226, 12) * 0.5)
    t.tom *= 1 + risca * 0.13
    racha = suave(0.03, 0.0, np.abs(ruido(227, 9))) * suave(1.0, 1.5, ruido(228, 7))
    t.tom *= 1 - racha * 0.2
    t.h -= racha * 0.006
    t.cor = np.clip(0.5 + 0.1 * ruido(229, 3) + 0.04 * ruido(230, 10), 0, 1)
    manchas(t, 231, 0.06, 3)
    grao(t, 232, 0.04, 80)
    t.grava('adobe', 0.9)


def pinta_tora():
    t = Tela(4.0)
    veia(t, 241, np.full((n, n), 0.7), 3.0)
    racha = suave(1.5, 2.1, ruido(243, 3, 55) + ruido(244, 2, 12) * 0.35)
    t.tom *= 1 - racha * 0.42
    t.h -= racha * 0.007
    lasca = suave(1.1, 1.7, ruido(245, 5, 18))
    t.tom *= 1 + lasca * 0.1
    t.cor = np.clip(0.5 + lasca * 0.12, 0, 1)
    manchas(t, 246, 0.07, 4)
    t.grava('tora')


def pinta_neve():
    t = Tela(4.0)
    t.h += ruido(251, 5) * 0.012 + ruido(252, 14) * 0.003
    brilho = suave(2.6, 3.2, ruido(253, 200))
    t.tom *= 1 + brilho * 0.1
    t.cor = np.clip(0.48 - 0.05 * ruido(254, 5), 0, 1)
    grao(t, 255, 0.012, 100)
    t.grava('neve', fino=True)


cores = {'barro': (176, 88, 58), 'ardosia': (78, 88, 104), 'asfalto': (62, 63, 66), 'calcada': (150, 149, 144), 'pintada': (120, 40, 36), 'zinco': (120, 126, 132), 'adobe': (206, 168, 122), 'tora': (150, 108, 70), 'neve': (232, 240, 248)}


def folha(arquivo):
    s = Image.new('RGB', (1560, 1560))
    for i, nome in enumerate(MATERIA.camadas[16:]):
        q = np.asarray(Image.open(os.path.join(destino, '%02d_%s.png' % (i + 16, nome)))).astype(float) / 255
        g = q[..., :2] * 2 - 1
        nz = np.sqrt(np.clip(1 - (g ** 2).sum(-1), 0.05, 1))
        luz = np.clip(g[..., 0] * -0.45 + g[..., 1] * 0.5 + nz * 0.74, 0, 1) * 0.9 + 0.3
        c = np.clip((np.array(cores[nome]) / 255) ** 2.2 * (q[..., 2:3] * 2) * luz[..., None] * (1 + (q[..., 3:] - 0.5) * np.array([0.35, 0.05, -0.35])), 0, 1) ** (1 / 2.2)
        s.paste(Image.fromarray((c * 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS), ((i % 3) * 520, (i // 3) * 520))
    s.save(arquivo, quality=90)


if __name__ == '__main__':
    so = [a for a in sys.argv[1:] if a in cores]
    for nome in so or cores: globals()['pinta_' + nome]()
    folha(sys.argv[-1] if sys.argv[-1].endswith('.jpg') else 'materia_mapas.jpg')
