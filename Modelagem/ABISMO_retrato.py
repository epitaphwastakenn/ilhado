import math
import numpy as np
from PIL import Image, ImageDraw
from ABISMO_cena import paleta, gira
from ABISMO_raios import Grade


def tijolo(m, x0, y0, z0, x1, y1, z1):
    c = np.array([(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)], float)
    f = [(0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 4, 5), (0, 5, 1), (2, 3, 7), (2, 7, 6), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)]
    t = c[np.array(f)]
    n = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0])
    troca = np.einsum('ij,ij->i', n, t.mean(axis=1) - c.mean(axis=0)) < 0
    t[troca] = t[troca][:, [0, 2, 1]]
    return gira(t, m['yaw']) + m['p']


class Retrato:
    def __init__(self, cena):
        self.c = cena
        pal = paleta()
        base = np.array([pal.get(n, (255, 0, 255)) for n in cena.cores], np.float32) / 255
        extras, cores = [], []
        for m in cena.marcas.get('caixa', []):
            for q, cor in (((-0.47, 0, -0.32, 0.47, 0.51, 0.32), (0.85, 0.5, 0.15)), ((-0.12, 0.2, -0.36, 0.12, 0.4, -0.3), (1.0, 0.95, 0.1))):
                extras.append(tijolo(m, *q))
                cores.append(np.tile(np.array(cor, np.float32), (12, 1)))
        T = [cena.T, cena.terra] + extras
        self.cor = np.concatenate([base[cena.cor], np.tile(np.float32((0.2, 0.32, 0.3)), (len(cena.terra), 1))] + cores)
        self.luz = np.zeros(len(self.cor), bool)
        self.luz[:len(cena.T)] = cena.tipo[cena.parte] == 'brilho'
        self.g = Grade(np.concatenate(T))
        self.n = self.g.n / np.maximum(np.linalg.norm(self.g.n, axis=1), 1e-20)[:, None]

    def foto(self, olho, alvo, w=480, h=300, abre=70, marca=True, costas=False):
        olho, alvo = np.asarray(olho, float), np.asarray(alvo, float)
        f = alvo - olho
        f /= np.linalg.norm(f)
        r = np.cross((0, 1.0, 0), f)
        if np.linalg.norm(r) < 1e-3: r = np.array((1.0, 0, 0))
        r /= np.linalg.norm(r)
        u = np.cross(f, r)
        k = math.tan(math.radians(abre / 2))
        x, y = np.meshgrid((np.arange(w) + 0.5) / w * 2 - 1, 1 - (np.arange(h) + 0.5) / h * 2)
        d = f + (x.ravel()[:, None] * k) * r + (y.ravel()[:, None] * k * h / w) * u
        d /= np.linalg.norm(d, axis=1)[:, None]
        t, q = self.g.raios(np.broadcast_to(olho, d.shape), d, 160, lado=1)
        n = self.n[q]
        sol = np.array((0.45, 0.8, -0.4)) / np.linalg.norm((0.45, 0.8, -0.4))
        claro = 0.34 + 0.36 * np.clip(-(n * d).sum(axis=1), 0, 1) + 0.34 * np.clip(n @ sol, 0, 1)
        claro = np.where(self.luz[q], 1.15, claro)
        cor = np.where((q >= 0)[:, None], self.cor[q] ** 0.8 * claro[:, None], (0.55, 0.1, 0.45))
        nevoa = np.clip((np.where(np.isfinite(t), t, 160) - 25) / 120, 0, 0.7)[:, None]
        cor = cor * (1 - nevoa * (q >= 0)[:, None]) + np.array((0.3, 0.36, 0.45)) * nevoa * (q >= 0)[:, None]
        if costas:
            t0, q0 = self.g.raios(np.broadcast_to(olho, d.shape), d, 160)
            buraco = (q0 >= 0) & (t0 < t - 0.012)
            cor = np.where(buraco[:, None], cor * 0.45 + np.array((0.55, 0.02, 0.02)), cor)
        im = Image.fromarray((np.clip(cor, 0, 1) * 255).astype(np.uint8).reshape(h, w, 3))
        if marca:
            v = alvo - olho
            ImageDraw.Draw(im).ellipse((w / 2 - 9, h / 2 - 9, w / 2 + 9, h / 2 + 9), outline=(255, 40, 40), width=2)
        return im


def folha(ims, textos, colunas, caminho):
    w, h = ims[0].size
    linhas = -(-len(ims) // colunas)
    tela = Image.new('RGB', (w * colunas, (h + 14) * linhas), (20, 20, 20))
    d = ImageDraw.Draw(tela)
    for i, (im, tx) in enumerate(zip(ims, textos)):
        x, y = i % colunas * w, i // colunas * (h + 14)
        tela.paste(im, (x, y + 14))
        d.text((x + 3, y + 1), tx[:w // 6], fill=(255, 230, 120))
    tela.save(caminho, quality=90)
