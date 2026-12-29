import os, re
import numpy as np
from ABISMO_leitor import raiz


def paleta():
    texto = open(os.path.join(raiz, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
    nomes = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', texto, re.S).group(1))
    valores = re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', texto.split('colors', 1)[1])
    return {n: np.array([int(c) for c in v], float) for n, v in zip(nomes, valores)}


def retrato(q, alvo, olho, w=480, h=330, abre=1.1, raio=9.0, marca=True):
    alvo, olho, cores = np.asarray(alvo, float), np.asarray(olho, float), paleta()
    f = (alvo - olho) / np.linalg.norm(alvo - olho)
    d = np.cross([0, 1.0, 0], f)
    d /= max(np.linalg.norm(d), 1e-6)
    base = np.stack((d, np.cross(f, d), f))
    perto = np.where((q.T.min(axis=1) < alvo + raio).all(axis=1) & (q.T.max(axis=1) > alvo - raio).all(axis=1))[0]
    V, C, N, foco = (q.T[perto] - olho) @ base.T, q.C[perto], q.N[perto], w / 2 / abre
    tela, fundo = np.full((h, w, 3), 24, float), np.full((h, w), np.inf)
    luz = np.array([0.45, 0.8, -0.4]) / np.linalg.norm([0.45, 0.8, -0.4])
    for v, c, n in zip(V, C, N):
        if v[:, 2].max() < 0.05: continue
        pol = []
        for i in range(3):
            a, b = v[i], v[(i + 1) % 3]
            if a[2] >= 0.05: pol.append(a)
            if (a[2] >= 0.05) != (b[2] >= 0.05): pol.append(a + (b - a) * (0.05 - a[2]) / (b[2] - a[2]))
        m, k = np.cross(v[1] - v[0], v[2] - v[0]), None
        k = m @ v[0]
        s = np.array([(p[0] * foco / p[2] + w / 2, h / 2 - p[1] * foco / p[2]) for p in pol])
        x0, y0 = np.maximum(np.floor(s.min(axis=0)), 0).astype(int)
        x1, y1 = np.minimum(np.ceil(s.max(axis=0)), (w - 1, h - 1)).astype(int)
        if x1 < x0 or y1 < y0: continue
        X, Y = np.meshgrid(np.arange(x0, x1 + 1) + 0.5, np.arange(y0, y1 + 1) + 0.5)
        lado = [(s[(i + 1) % len(s)][0] - s[i][0]) * (Y - s[i][1]) - (s[(i + 1) % len(s)][1] - s[i][1]) * (X - s[i][0]) for i in range(len(s))]
        dentro = np.all([e >= 0 for e in lado], axis=0) | np.all([e <= 0 for e in lado], axis=0)
        den = m[0] * (X - w / 2) / foco - m[1] * (Y - h / 2) / foco + m[2]
        with np.errstate(divide='ignore', invalid='ignore'): z = np.where(np.abs(den) > 1e-9, k / den, np.inf)
        ok = dentro & (z > 0.04) & (z < fundo[y0:y1 + 1, x0:x1 + 1])
        fundo[y0:y1 + 1, x0:x1 + 1][ok] = z[ok]
        tela[y0:y1 + 1, x0:x1 + 1][ok] = cores.get(q.cores[c], np.full(3, 200.0)) * (0.62 + 0.38 * abs(n @ luz)) + 12
    if marca:
        p = (alvo - olho) @ base.T
        cx, cy = int(p[0] * foco / p[2] + w / 2), int(h / 2 - p[1] * foco / p[2])
        for r in range(9, 13):
            for a in np.arange(0, 6.3, 0.05): tela[min(max(int(cy + r * np.sin(a)), 0), h - 1), min(max(int(cx + r * np.cos(a)), 0), w - 1)] = (255, 0, 60)
    return tela.clip(0, 255).astype(np.uint8)


def melhor_olho(q, r, alvo, longe=2.4):
    alvo, melhor = np.asarray(alvo, float), (-1, None)
    for alto in (0.5, 0.15, -0.35):
        for a in np.arange(0, 2 * np.pi, np.pi / 8):
            d = np.array([np.cos(a), alto, np.sin(a)])
            d *= longe / np.linalg.norm(d)
            k = r.lanca((alvo + d * 0.03)[None], d[None])[0][0]
            nota = min(k, 1.0) - abs(alto - 0.3) * 0.1
            if nota > melhor[0]: melhor = (nota, alvo + d * min(k * 0.95, 1.0))
    return melhor[1]


def olho_livre(c, alvo, longe=2.6):
    alvo = np.array(alvo, float)
    D = np.array([(np.cos(a), alto, np.sin(a)) for alto in (0.35, 0.1, -0.4, 0.9) for a in np.arange(0, 6.28, np.pi / 8)])
    D /= np.linalg.norm(D, axis=1)[:, None]
    k = np.minimum(c.malha.raios(alvo + D * 0.06, D * longe)[0], 1)
    P = alvo + D * np.maximum(k * 0.92, 0.1)[:, None] * longe
    return P[(k - np.abs(D[:, 1] - 0.3) * 0.12 - (P[:, 1] < c.solo(P[:, 0], P[:, 2]) + 0.2)).argmax()]


def como_no_jogo(c, alvo, olho, w=460, h=340, abre=0.62):
    from PIL import Image, ImageDraw
    alvo, olho, tons = np.array(alvo, float), np.array(olho, float), paleta()
    f = (alvo - olho) / np.linalg.norm(alvo - olho)
    d = np.cross((0, 1.0, 0), f)
    d /= max(np.linalg.norm(d), 1e-6)
    X, Y = np.meshgrid((np.arange(w) - w / 2) / (w / 2) * abre, (h / 2 - np.arange(h)) / (w / 2) * abre)
    D = (f + X[..., None] * d + Y[..., None] * np.cross(f, d)).reshape(-1, 3)
    k, t = c.malha.raios(np.tile(olho, (w * h, 1)), D * 60, None, 2)
    img, ok = np.where(D[:, 1:2] > 0, ((150, 190, 230),), ((120, 150, 110),)).astype(float), np.isfinite(k)
    cor, luz = np.array([tons.get(q, np.full(3, 200.0)) for q in c.cores]), np.array((0.45, 0.8, -0.4)) / 1.0
    img[ok] = cor[c.C[t[ok]]] * (0.6 + 0.4 * np.abs(c.N[t[ok]] @ luz))[:, None]
    m = Image.fromarray(img.clip(0, 255).reshape(h, w, 3).astype(np.uint8))
    ImageDraw.Draw(m).ellipse((w / 2 - 13, h / 2 - 13, w / 2 + 13, h / 2 + 13), outline=(255, 0, 60), width=2)
    return m


def folha(c, saida, arquivo, colunas=4, cabem=24):
    from PIL import Image, ImageDraw
    w, h = 460, 380
    q = saida[::max(1, -(-len(saida) // cabem))] if saida else []
    s = Image.new('RGB', (w * colunas, h * max(1, -(-len(q) // colunas))))
    for i, a in enumerate(q):
        alvo = np.array(a[2:5])
        olho = np.array(a[6]) if len(a) > 6 else olho_livre(c, alvo)
        x, y = i % colunas * w, i // colunas * h
        s.paste(como_no_jogo(c, alvo, olho), (x, y + 40))
        t = '%s (%.1f %.1f %.1f) %s' % (a[0], *alvo, a[5])
        for j in range(3): ImageDraw.Draw(s).text((x + 3, y + 1 + 13 * j), t[j * 76:(j + 1) * 76], fill=(255, 255, 255))
    os.makedirs(os.path.dirname(arquivo), exist_ok=True)
    s.save(arquivo, quality=88)
    return arquivo
