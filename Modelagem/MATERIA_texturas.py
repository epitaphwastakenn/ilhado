import math, os, random, sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, distance_transform_edt
from scipy.spatial import cKDTree
import MATERIA

n = 1024
destino = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Assets', 'Ilhado', 'Modelos', 'MATERIA')
lin = (np.arange(n) + 0.5) / n
X, Y = np.meshgrid(lin, lin)


def ruido(semente, fx, fy=None):
    fy = fy or fx
    q = np.random.default_rng(semente).standard_normal((n, n))
    q = gaussian_filter(q, (n / fy / 2.6, n / fx / 2.6), mode='wrap')
    return q / q.std()


def suave(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def celulas(semente, qtd, ex=1.0, ey=1.0, treme=0.0):
    rng = np.random.default_rng(semente)
    p = rng.random((qtd, 2))
    todos = np.concatenate([(p + (i, j)) * (ex, ey) for i in (-1, 0, 1) for j in (-1, 0, 1)])
    x, y = X + ruido(semente + 1, 24) * treme, Y + ruido(semente + 2, 24) * treme
    d, i = cKDTree(todos).query(np.stack([x * ex, y * ey], -1), k=2, workers=-1)
    return i[..., 0] % qtd, d[..., 1] - d[..., 0]


def declive(h, lado): return (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * n / (2 * lado), (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * n / (2 * lado)


class Tela:
    def __init__(self, lado):
        self.lado, self.h, self.tom, self.cor = lado, np.zeros((n, n)), np.ones((n, n)), np.full((n, n), 0.5)
        self.gx, self.gy = np.zeros((n, n)), np.zeros((n, n))

    def grava(self, nome, forca=1.0, fino=False):
        dx, dy = declive(self.h, self.lado)
        g = np.stack([-(dx + self.gx) * forca, -(dy + self.gy) * forca], -1)
        g = g / np.sqrt(1 + (g ** 2).sum(-1, keepdims=True))
        q = np.concatenate([g * 0.5 + 0.5, (self.tom * 0.5)[..., None], self.cor[..., None]], -1)
        passo = np.array([2, 2, 1, 1] if fino else [4, 4, 3, 6])
        q = np.round(np.clip(q, 0, 1) * 255 / passo) * passo
        os.makedirs(destino, exist_ok=True)
        Image.fromarray(np.clip(q[::-1], 0, 255).astype(np.uint8), 'RGBA').save(os.path.join(destino, '%02d_%s.png' % (MATERIA.camadas.index(nome), nome)), optimize=True)


def blocos(t, linhas, junta=0.018, raio=0.05, semente=1, tons=(0.8, 1.2), funda=0.46, incl=0.09, relevo=0.016, torto=0.006, gasto=0.5):
    lado, rng = t.lado, random.Random(semente)
    x, y = X * lado + ruido(semente + 5, 14) * torto, Y * lado + ruido(semente + 6, 14) * torto
    borda = np.full((n, n), 0.0)
    tom, cor, ix, iy = np.full((n, n), 1.0), np.full((n, n), 0.5), np.zeros((n, n)), np.zeros((n, n))
    alto, luz_ = np.zeros((n, n)), np.zeros((n, n))
    for lo, hi, lista in linhas:
        for u, w in lista:
            for ku in (-1, 0, 1):
                for kv in (-1, 0, 1):
                    a, b, c, d = u + ku * lado, u + w + ku * lado, lo + kv * lado, hi + kv * lado
                    if b < -0.05 or a > lado + 0.05 or d < -0.05 or c > lado + 0.05: continue
                    i0, i1 = max(0, int((a - 0.05) / lado * n)), min(n, int((b + 0.05) / lado * n) + 2)
                    j0, j1 = max(0, int((c - 0.05) / lado * n)), min(n, int((d + 0.05) / lado * n) + 2)
                    if i1 <= i0 or j1 <= j0: continue
                    r2 = random.Random('%d %.3f %.3f' % (semente, u, lo))
                    q = (slice(j0, j1), slice(i0, i1))
                    xx, yy = x[q], y[q]
                    r = min(raio, (b - a) * 0.3, (d - c) * 0.3)
                    dx, dy = np.abs(xx - (a + b) / 2) - (b - a) / 2 + junta / 2 + r, np.abs(yy - (c + d) / 2) - (d - c) / 2 + junta / 2 + r
                    fora = np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)) + np.minimum(np.maximum(dx, dy), 0) - r
                    if r2.random() < gasto:
                        sx, sy = r2.choice((-1, 1)), r2.choice((-1, 1))
                        corte = r2.uniform(0.05, 0.13)
                        fora = np.maximum(fora, ((xx - (a + b) / 2) * sx - (b - a) / 2 + (yy - (c + d) / 2) * sy - (d - c) / 2 + corte) * 0.707)
                    m = fora < 0
                    if not m.any(): continue
                    borda[q] = np.where(m, -fora, borda[q])
                    v = r2.uniform(*tons)
                    tom[q] = np.where(m, v, tom[q])
                    cor[q] = np.where(m, 0.5 + r2.uniform(-0.3, 0.3), cor[q])
                    ix[q] = np.where(m, r2.uniform(-incl, incl), ix[q])
                    iy[q] = np.where(m, r2.uniform(-incl, incl), iy[q])
                    luz_[q] = np.where(m, (yy - (c + d) / 2) / (d - c), luz_[q])
    dentro = suave(0, 0.012, borda)
    chanfro = suave(0, 0.035, borda)
    t.h += chanfro * relevo
    t.gx, t.gy = t.gx + ix * dentro, t.gy + iy * dentro
    beira = suave(0.05, 0.012, borda) * dentro
    t.tom *= (funda + (1 - funda) * dentro) * (1 + (tom - 1) * dentro) * (1 + beira * np.clip(luz_ * 0.42, -0.18, 0.15)) * (1 + luz_ * 0.07 * dentro)
    t.cor = np.where(dentro > 0.5, cor, 0.62)
    return borda, dentro


def lascas(t, semente, qtd, dentro, forca=0.16, ex=1.0, ey=1.0, fatia=0.3, clara=0.07):
    ident, _ = celulas(semente, qtd, ex, ey, 0.004)
    rng = np.random.default_rng(semente + 9)
    a, b, s, v = (rng.uniform(-1, 1, qtd) for _ in range(4))
    liga = rng.random(qtd) < fatia
    m = liga[ident] * dentro
    t.gx += a[ident] * forca * m
    t.gy += b[ident] * forca * m
    t.tom *= 1 + v[ident] * clara * m


def grao(t, semente, forca=0.035, f=90): t.tom *= 1 + np.clip(ruido(semente, f), -2, 2) * forca


def manchas(t, semente, forca=0.06, f=5): t.tom *= 1 + np.clip(ruido(semente, f), -1.6, 1.6) * forca


def pinta_liso():
    t = Tela(4.0)
    ident, _ = celulas(3, 260, treme=0.01)
    v = np.random.default_rng(4).uniform(-1, 1, 260)
    t.tom *= 1 + v[ident] * 0.025
    grao(t, 5, 0.02, 120)
    t.cor = np.clip(0.5 + 0.17 * (ruido(6, 4) * 0.75 + ruido(7, 11) * 0.45), 0, 1)
    t.grava('liso', fino=True)


def pinta_muro(nome, semente, **op):
    t = Tela(MATERIA.periodo[nome])
    _, dentro = blocos(t, MATERIA.muros[nome], semente=semente, **op)
    lascas(t, semente + 20, 900 if nome == 'cantaria' else 700, dentro, 0.06, fatia=0.2)
    manchas(t, semente + 30, 0.05, 7)
    grao(t, semente + 31, 0.035)
    t.grava(nome)


def pinta_laje():
    t = Tela(4.0)
    _, dentro = blocos(t, MATERIA.fiadas(31, 4.0, (0.7, 1.0), (0.7, 1.5)), semente=33, tons=(0.84, 1.15), incl=0.05, raio=0.035, junta=0.022, relevo=0.014)
    lascas(t, 35, 500, dentro, 0.08, fatia=0.18)
    manchas(t, 36, 0.07, 6)
    grao(t, 37)
    t.grava('laje')


def pinta_bloco():
    t = Tela(4.0)
    lascas(t, 41, 420, np.ones((n, n)), 0.06, fatia=0.35, clara=0.03)
    manchas(t, 42, 0.05, 9)
    grao(t, 43, 0.04)
    furo = suave(2.3, 2.9, ruido(44, 60))
    t.tom *= 1 - furo * 0.25
    t.h -= furo * 0.004
    t.grava('bloco')


def pinta_reboco():
    t = Tela(4.0)
    ident, _ = celulas(51, 170, 1.0, 1.7, 0.02)
    rng = np.random.default_rng(52)
    a, b = (rng.uniform(-1, 1, 170) for _ in range(2))
    t.gx += gaussian_filter(a[ident], 16, mode='wrap') * 0.022
    t.gy += gaussian_filter(b[ident], 16, mode='wrap') * 0.022
    t.cor = np.clip(0.5 + 0.07 * ruido(53, 3) + 0.03 * ruido(59, 9), 0, 1)
    manchas(t, 54, 0.04, 3)
    risco = suave(0.05, 0.0, np.abs(ruido(55, 7))) * suave(0.55, 1.2, ruido(56, 3))
    t.tom *= 1 - risco * 0.3
    t.h -= risco * 0.006
    escorre = suave(0.8, 2.0, ruido(57, 26, 3))
    t.tom *= 1 - escorre * 0.09
    grao(t, 58, 0.028)
    t.grava('reboco', fino=True)


def pinta_tabuas():
    t = Tela(4.0)
    rng = random.Random(61)
    linhas, y = [], 0.0
    for j in range(16):
        ws, u0 = [], rng.uniform(0, 4)
        while sum(ws) < 3: ws.append(rng.uniform(1.6, 2.8))
        ws = [w * 4 / sum(ws) for w in ws]
        linhas.append((y, y + 0.25, [((u0 + sum(ws[:i])) % 4, w) for i, w in enumerate(ws)]))
        y += 0.25
    _, dentro = blocos(t, linhas, semente=62, tons=(0.72, 1.24), junta=0.013, raio=0.008, incl=0.05, relevo=0.01, torto=0.0025, gasto=0.12, funda=0.22)
    veia(t, 63, dentro)
    for lo, hi, lista in linhas:
        for u, w in lista:
            for p in (u + 0.07, u + w - 0.07):
                for q in (lo + 0.06, hi - 0.06):
                    d = np.hypot((X * 4 - p + 2) % 4 - 2, (Y * 4 - q + 2) % 4 - 2)
                    t.tom *= 1 - 0.6 * suave(0.013, 0.008, d)
    t.grava('tabuas')


def veia(t, semente, dentro, f=4.5):
    q = ruido(semente, f, 42) * 0.75 + ruido(semente + 1, f * 2.2, 110) * 0.5
    sulco = suave(0.55, 1.5, q)
    claro = suave(0.5, 1.6, -q)
    t.tom *= 1 + dentro * (claro * 0.13 - sulco * 0.26)
    t.h -= sulco * dentro * 0.0022
    no = random.Random(semente)
    for _ in range(7):
        x, y = no.random(), no.random()
        d = np.hypot(((X - x + 0.5) % 1 - 0.5) * 4 / 0.085, ((Y - y + 0.5) % 1 - 0.5) * 4 / 0.045)
        t.tom *= 1 - 0.34 * suave(1.0, 0.55, d) * (0.65 + 0.35 * np.cos(d * 16))


def pinta_veio():
    t = Tela(4.0)
    veia(t, 71, np.ones((n, n)))
    manchas(t, 73, 0.06, 5)
    t.grava('veio')


def pinta_telha():
    t = Tela(4.0)
    rng = random.Random(81)
    linhas = []
    for j in range(12):
        ws, u0 = [rng.uniform(0.26, 0.42) for _ in range(12)], rng.uniform(0, 4)
        ws = [w * 4 / sum(ws) for w in ws]
        linhas.append((j / 3, (j + 1) / 3, [((u0 + sum(ws[:i])) % 4, w) for i, w in enumerate(ws)]))
    _, dentro = blocos(t, linhas, semente=82, tons=(0.74, 1.24), junta=0.012, raio=0.02, incl=0.07, relevo=0.008, torto=0.005, gasto=0.45, funda=0.3)
    sobe = (Y * 12) % 1
    t.gy += -0.2 * dentro
    t.tom *= 1 - 0.42 * suave(0.72, 1.0, sobe) + 0.13 * suave(0.2, 0.03, sobe)
    grao(t, 83, 0.04, 60)
    manchas(t, 84, 0.07, 4)
    t.grava('telha')


def pinta_rocha():
    t = Tela(6.0)
    for semente, qtd, forca, clara, ey in ((91, 60, 0.3, 0.13, 1.5), (94, 420, 0.17, 0.08, 1.4)):
        ident, beira = celulas(semente, qtd, 1.0, ey, 0.006)
        rng = np.random.default_rng(semente + 1)
        a, b, v = (rng.uniform(-1, 1, qtd) for _ in range(3))
        t.gx += a[ident] * forca
        t.gy += b[ident] * forca
        t.tom *= 1 + v[ident] * clara
        if qtd < 100:
            t.tom *= 1 - 0.4 * suave(0.007, 0.0, beira)
            t.cor = np.clip(0.5 + v[ident] * 0.2, 0, 1)
    grao(t, 97, 0.05, 70)
    t.grava('rocha')


def pinta_concreto():
    t = Tela(4.8)
    linhas = [(j * 1.2, (j + 1) * 1.2, [((j % 2) * 1.2 + i * 2.4, 2.4) for i in range(2)]) for j in range(4)]
    _, dentro = blocos(t, linhas, semente=101, tons=(0.93, 1.06), junta=0.014, raio=0.004, incl=0.012, relevo=0.006, torto=0.001, gasto=0.1, funda=0.6)
    for j in range(4):
        for i in range(2):
            for p in (0.3, 2.1):
                for q in (0.25, 0.95):
                    d = np.hypot((X * 4.8 - ((j % 2) * 1.2 + i * 2.4 + p) + 2.4) % 4.8 - 2.4, (Y * 4.8 - (j * 1.2 + q) + 2.4) % 4.8 - 2.4)
                    t.tom *= 1 - 0.5 * suave(0.03, 0.022, d)
    escorre = suave(0.9, 2.2, ruido(102, 30, 2.5))
    t.tom *= 1 - escorre * 0.16
    manchas(t, 103, 0.06, 5)
    lascas(t, 104, 500, dentro, 0.05, fatia=0.1)
    grao(t, 105, 0.035, 110)
    t.grava('concreto')


def pinta_metal():
    t = Tela(4.0)
    ident, _ = celulas(111, 300, treme=0.01)
    v = np.random.default_rng(112).uniform(-1, 1, 300)
    t.tom *= 1 + gaussian_filter(v[ident], 10, mode='wrap') * 0.03
    ferrugem = suave(1.5, 2.6, ruido(113, 9) * 0.55 + ruido(114, 46) * 0.8)
    t.tom *= 1 - ferrugem * 0.16
    t.cor = np.clip(0.46 + ferrugem * 0.3, 0, 1)
    t.tom *= 1 + suave(1.9, 2.8, ruido(115, 8, 220)) * 0.16
    t.grava('metal', fino=True)


def pinta_tijolo():
    t = Tela(4.0)
    linhas = [(j / 6, (j + 1) / 6, [(((j % 2) * 0.2 + i * 0.4) % 4, 0.4) for i in range(10)]) for j in range(24)]
    _, dentro = blocos(t, linhas, semente=121, tons=(0.7, 1.26), junta=0.022, raio=0.012, incl=0.09, relevo=0.01, torto=0.004, gasto=0.25, funda=0.55)
    grao(t, 122, 0.05, 100)
    manchas(t, 123, 0.07, 5)
    t.grava('tijolo')


def pinta_azulejo():
    t = Tela(4.0)
    linhas = [(j / 4, (j + 1) / 4, [(i / 4, 0.25) for i in range(16)]) for j in range(16)]
    blocos(t, linhas, semente=131, tons=(0.93, 1.05), junta=0.01, raio=0.006, incl=0.025, relevo=0.004, torto=0.0, gasto=0.02, funda=0.62)
    manchas(t, 132, 0.035, 4)
    t.grava('azulejo')


def pinta_palha():
    t = Tela(4.0)
    q = ruido(141, 70, 6) * 0.7 + ruido(142, 150, 12) * 0.6
    t.tom *= 1 + np.clip(q, -1.8, 1.8) * 0.13
    t.h += q * 0.0018
    sobe = (Y * 5 + ruido(143, 30) * 0.05) % 1
    t.tom *= 1 - 0.32 * suave(0.75, 1.0, sobe)
    t.grava('palha')


def pinta_tecido():
    t = Tela(4.0)
    t.tom *= 1 + 0.05 * np.sin(X * math.tau * 128) * np.sin(Y * math.tau * 128)
    dobra = ruido(151, 9, 2.5)
    t.tom *= 1 + np.clip(dobra, -1.5, 1.5) * 0.06
    t.gx += np.clip(dobra, -1.5, 1.5) * 0.04
    t.grava('tecido')


def folha(arquivo):
    cores = {'cantaria': (118, 112, 104), 'pedrona': (84, 82, 84), 'laje': (92, 90, 90), 'bloco': (140, 134, 122), 'reboco': (206, 186, 150), 'tabuas': (112, 78, 48), 'veio': (96, 64, 40), 'telha': (52, 64, 96), 'rocha': (74, 78, 92), 'concreto': (128, 128, 126), 'metal': (96, 100, 108), 'tijolo': (150, 78, 60), 'azulejo': (210, 214, 214), 'palha': (176, 144, 80), 'tecido': (120, 40, 50), 'liso': (150, 150, 150)}
    s = Image.new('RGB', (2080, 2080))
    for i, nome in enumerate(MATERIA.camadas[:16]):
        arq = os.path.join(destino, '%02d_%s.png' % (i, nome))
        if not os.path.exists(arq): continue
        q = np.asarray(Image.open(arq)).astype(float) / 255
        g = q[..., :2] * 2 - 1
        nz = np.sqrt(np.clip(1 - (g ** 2).sum(-1), 0.05, 1))
        luz = np.clip(g[..., 0] * -0.45 + g[..., 1] * 0.5 + nz * 0.74, 0, 1) * 0.9 + 0.3
        base = (np.array(cores[nome]) / 255) ** 2.2
        morno = 1 + (q[..., 3:] - 0.5) * np.array([0.35, 0.05, -0.35])
        c = np.clip(base * (q[..., 2:3] * 2) * luz[..., None] * morno, 0, 1) ** (1 / 2.2)
        s.paste(Image.fromarray((c * 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS), ((i % 4) * 520, (i // 4) * 520))
    s.save(arquivo, quality=90)


if __name__ == '__main__':
    so = [a for a in sys.argv[1:] if a in MATERIA.camadas]
    for nome in so or MATERIA.camadas[:16]:
        if nome == 'cantaria': pinta_muro(nome, 21, tons=(0.76, 1.24))
        elif nome == 'pedrona': pinta_muro(nome, 25, tons=(0.76, 1.24), raio=0.07, junta=0.026, relevo=0.03, incl=0.1)
        else: globals()['pinta_' + nome]()
    folha(sys.argv[-1] if sys.argv[-1].endswith('.jpg') else 'materia.jpg')
