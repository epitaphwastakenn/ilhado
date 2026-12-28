import glob, math, os, sys, time
from collections import Counter, defaultdict
import numpy as np
import ABISMO_leitor
from ABISMO_cena import Cena, gira, raiz, modelos
from ABISMO_retrato import tijolo

saida = os.path.join(raiz, 'Logs')
fogo = ('Fire', 'Flash', 'Ember', 'TorchGlow', 'DrillHot')
plantas = ('CavernGrass', 'CavernMoss', 'Fungus', 'Leaf', 'Ivy', 'Pine', 'Vine', 'Fern', 'Moss', 'Mushroom', 'Hay', 'DryBush', 'Root', 'Bark', 'Treant', 'Scrub', 'Bush', 'Crystal', 'Geode', 'Blossom')
fios = ('LumeWhite', 'VeilBlue', 'ClothGray', 'ClothWhite', 'Rope', 'Rubber')
canos = ('MetalPlate', 'SteelGray', 'CopperWorn', 'AirlinerTeal', 'LabTeal', 'PaintGreen', 'Copper')
trilhos = ('Rust', 'MechaYellow', 'Hazard', 'JumpOrange')


class Leve(Cena):
    def __init__(self, nome):
        self.nome = nome
        self.partes, self.marcas, self.areas = [], {}, []
        self.cores, self.indice_cor = [], {}
        lista = dict(p=[], n=[], cor=[], parte=[], dono=[])
        self.bruto_solido = []
        self.junta(nome, np.zeros(3), 0.0, 0, lista, True)
        bau = self.indice_cor.setdefault('PlankDark', len(self.indice_cor))
        self.cores = [q for q, _ in sorted(self.indice_cor.items(), key=lambda q: q[1])]
        for m in self.marcas.get('caixa', []):
            t = np.asarray(tijolo(m, -0.47, 0, -0.32, 0.47, 0.51, 0.32), np.float64).reshape(-1, 3, 3)
            lista['p'].append(t)
            lista['cor'].append(np.full(len(t), bau, np.int32))
            lista['parte'].append(np.full(len(t), len(self.partes), np.int32))
            lista['dono'].append(np.full(len(t), m['dono'], np.int16))
            self.partes.append('malha;bau do jogo')
        self.T = np.concatenate(lista['p'])
        self.cor, self.parte, self.dono = (np.concatenate(lista[k]) for k in ('cor', 'parte', 'dono'))
        a, u, v = self.T[:, 0], self.T[:, 1] - self.T[:, 0], self.T[:, 2] - self.T[:, 0]
        n = np.cross(u, v)
        dobro = np.linalg.norm(n, axis=1)
        bons = dobro / 2 > 1e-7
        self.T, self.cor, self.parte, self.dono = self.T[bons], self.cor[bons], self.parte[bons], self.dono[bons]
        self.area = dobro[bons] / 2
        self.N = n[bons] / dobro[bons][:, None]
        self.tipo = np.array([p.split(';')[0] for p in self.partes])
        self.vidro = np.isin(self.tipo[self.parte], ('vidro', 'vitral'))
        self.solda()
        self.ck = None

    def grade(self, casa=1.0):
        lo, hi = self.T.min(axis=1), self.T.max(axis=1)
        i0, i1 = np.floor(lo / casa).astype(np.int64), np.floor(hi / casa).astype(np.int64)
        faixa = i1 - i0 + 1
        q = faixa.prod(axis=1)
        dono = np.repeat(np.arange(len(q)), q)
        ordem = np.arange(q.sum()) - np.repeat(np.cumsum(q) - q, q)
        f = faixa[dono]
        c = np.stack([ordem // (f[:, 1] * f[:, 2]), (ordem // f[:, 2]) % f[:, 1], ordem % f[:, 2]], axis=1) + i0[dono]
        chave = self.chave(c)
        ordem = np.argsort(chave, kind='stable')
        self.casa, self.ck, self.cd = casa, chave[ordem], dono[ordem]

    def chave(self, c): return ((c[:, 0] + 50_000) * 100_003 + (c[:, 1] + 50_000)) * 100_003 + (c[:, 2] + 50_000)

    def perto(self, lo, hi):
        if self.ck is None: self.grade()
        a, c = np.floor(np.asarray(lo) / self.casa).astype(np.int64), np.floor(np.asarray(hi) / self.casa).astype(np.int64)
        g = np.stack(np.meshgrid(*[np.arange(a[i], c[i] + 1) for i in range(3)], indexing='ij'), axis=-1).reshape(-1, 3)
        k = self.chave(g)
        ini, fim = np.searchsorted(self.ck, k), np.searchsorted(self.ck, k, side='right')
        if not (fim > ini).any(): return np.zeros(0, np.int64)
        return np.unique(np.concatenate([self.cd[i:j] for i, j in zip(ini, fim) if j > i]))


def distancia(p, t):
    a, b, c = t[:, 0], t[:, 1], t[:, 2]
    ab, ac, ap = b - a, c - a, p - a
    d1, d2 = np.einsum('ij,ij->i', ab, ap), np.einsum('ij,ij->i', ac, ap)
    bp = p - b
    d3, d4 = np.einsum('ij,ij->i', ab, bp), np.einsum('ij,ij->i', ac, bp)
    cp = p - c
    d5, d6 = np.einsum('ij,ij->i', ab, cp), np.einsum('ij,ij->i', ac, cp)
    va, vb, vc = d3 * d6 - d5 * d4, d5 * d2 - d1 * d6, d1 * d4 - d3 * d2
    den = np.maximum(va + vb + vc, 1e-20)
    v, w = vb / den, vc / den
    q = a + ab * v[:, None] + ac * w[:, None]
    for f, alvo in (((d1 <= 0) & (d2 <= 0), a), ((d3 >= 0) & (d4 <= d3), b), ((d6 >= 0) & (d5 <= d6), c)): q[f] = alvo[f]
    f = (vc <= 0) & (d1 >= 0) & (d3 <= 0)
    t_ = d1 / np.maximum(d1 - d3, 1e-20)
    q[f] = (a + ab * t_[:, None])[f]
    f = (vb <= 0) & (d2 >= 0) & (d6 <= 0)
    t_ = d2 / np.maximum(d2 - d6, 1e-20)
    q[f] = (a + ac * t_[:, None])[f]
    f = (va <= 0) & ((d4 - d3) >= 0) & ((d5 - d6) >= 0)
    t_ = (d4 - d3) / np.maximum((d4 - d3) + (d5 - d6), 1e-20)
    q[f] = (b + (c - b) * t_[:, None])[f]
    return np.linalg.norm(p - q, axis=1)


def toca(c, pts, grupo, raio=0.03):
    tris = c.perto(pts.min(axis=0) - raio, pts.max(axis=0) + raio)
    tris = tris[(c.grupo[tris] != grupo) & ~c.vidro[tris]]
    if not len(tris): return False
    for p in pts[:48]:
        t = c.T[tris]
        perto_ = (t.min(axis=1) <= p + raio).all(axis=1) & (t.max(axis=1) >= p - raio).all(axis=1)
        if perto_.any() and distancia(np.broadcast_to(p, (perto_.sum(), 3)).copy(), t[perto_]).min() <= raio: return True
    return False


def chao(c, pts):
    return bool((pts[:, 1] <= c.relevo(pts[:, 0], pts[:, 2]) + 0.04).any())


def classe(cores):
    principal = cores[0]
    if principal.startswith(fios): return 'fio'
    if principal.startswith(canos): return 'cano'
    if principal.startswith(trilhos): return 'trilho'
    return 'outro'


def ancoras(nome):
    c = Leve(nome)
    linhas = []
    g3 = np.repeat(c.grupo, 3)
    pts = c.T.reshape(-1, 3)
    ordem = np.argsort(g3, kind='stable')
    ini = np.searchsorted(g3[ordem], np.arange(c.ngrupos))
    fim = np.searchsorted(g3[ordem], np.arange(c.ngrupos), side='right')
    corde = np.zeros(c.ngrupos, np.int64)
    corde[c.grupo] = c.cor
    porg = np.argsort(c.grupo, kind='stable')
    pini, pfim = np.searchsorted(c.grupo[porg], np.arange(c.ngrupos)), np.searchsorted(c.grupo[porg], np.arange(c.ngrupos), side='right')
    tam_ = (c.ghi - c.glo).max(axis=1)
    for g in np.flatnonzero((c.gdono == 0) & (tam_ >= 0.3)):
        cor = c.cores[corde[g]]
        if cor.startswith(fogo) or cor.startswith(plantas): continue
        tipo = c.tipo[c.gparte[g]]
        if tipo in ('vidro', 'vitral', 'terra', 'rocha', 'cristal'): continue
        tam = c.ghi[g] - c.glo[g]
        if tam.max() < 0.3: continue
        v = np.unique(np.round(pts[ordem[ini[g]:fim[g]]], 4), axis=0)
        if len(v) < 4: continue
        m = v.mean(axis=0)
        _, s, eixos = np.linalg.svd(v - m, full_matrices=False)
        e = eixos[0]
        proj = (v - m) @ e
        L = proj.max() - proj.min()
        larg = np.ptp((v - m) @ eixos[1])
        alto_ = np.ptp((v - m) @ eixos[2]) if len(eixos) > 2 else 0.0
        if L < 0.3 or larg > max(0.07, 0.18 * L) or alto_ > max(0.07, 0.18 * L): continue
        tris_g = porg[pini[g]:pfim[g]]
        cores = [q for q, _ in Counter(c.cores[i] for i in c.cor[tris_g]).most_common(2)]
        k = classe(cores)
        raio = 0.03 + max(larg, alto_) / 2
        eixo = m + np.outer(np.linspace(proj.min(), proj.max(), max(3, int(L / 0.03))), e)
        pontas = []
        for lado in (1, -1):
            f = (proj * lado) >= (proj * lado).max() - 0.04
            q = np.r_[v[f], eixo[[-1 if lado > 0 else 0]]]
            pontas.append((q, chao(c, q) or toca(c, q, g) or toca(c, eixo[[-1 if lado > 0 else 0]], g, raio)))
        soltas = [q for q, ok in pontas if not ok]
        if not soltas: continue
        inclina = math.degrees(math.asin(min(1.0, abs(e[1]))))
        if len(soltas) == 1 and k == 'outro': continue
        if len(soltas) == 1 and inclina > 60 and k != 'fio':
            baixo = min(pontas, key=lambda q: q[0][:, 1].mean())
            if baixo[1]: continue
        meio = toca(c, eixo[::max(1, len(eixo) // 40)], g, raio)
        if meio and k == 'outro': continue
        grav = 3 if len(soltas) == 2 and not meio else 2 if len(soltas) == 2 or k in ('fio', 'cano', 'trilho') else 1
        p = soltas[0].mean(axis=0)
        texto = 'nenhuma ponta presa' + ('' if meio else ', não encosta em nada') if len(soltas) == 2 else 'uma ponta no ar'
        linhas.append((grav, k, '%s %s comp %.2f m inclina %.0f, ponta (%.2f %.2f %.2f): %s [%s]' % (k, '/'.join(cores), L, inclina, *p, texto, limpa(c.partes[c.gparte[g]]))))
    for g in np.flatnonzero(c.gdono == 0):
        cor = c.cores[corde[g]]
        if not cor.startswith(('ClothWhite', 'ClothGray', 'LumeWhite')): continue
        tam = c.ghi[g] - c.glo[g]
        if tam.max() < 0.25 or tam.min() < 0.12: continue
        v = np.unique(np.round(pts[ordem[ini[g]:fim[g]]], 4), axis=0)
        if chao(c, v) or toca(c, v[::max(1, len(v) // 64)], g): continue
        p = v.mean(axis=0)
        linhas.append((3, 'casulo', 'casulo ou pano %s %.2fx%.2fx%.2f m em (%.2f %.2f %.2f): não encosta em nada [%s]' % (cor, *tam, *p, limpa(c.partes[c.gparte[g]]))))
    return sorted(linhas, key=lambda q: (-q[0], q[1]))


def giro(nome):
    c = Leve(nome)
    linhas = []
    folhas = [m for m in c.marcas.get('folha', []) if m['dono'] == 0]
    if not folhas: return linhas
    ok = ~c.vidro & (c.area > 2e-5) & (c.dono == 0)
    corde = np.zeros(c.ngrupos, np.int64)
    corde[c.grupo] = c.cor
    for n, m in enumerate(folhas):
        p, yaw = np.asarray(m['p']), m['yaw']
        w, h = m['s'][0], m['s'][1]
        ao, fo = gira(np.array((1.0, 0, 0)), yaw), gira(np.array((0, 0, 1.0)), yaw)
        largo = w > 1.45
        folha = w * 0.5 - 0.006 if largo else w - 0.008
        lo, hi = p - (w + 0.3), p + (w + 0.3)
        lo[1], hi[1] = p[1], p[1] + h
        tris = c.perto(lo, hi)
        tris = tris[ok[tris]]
        if not len(tris): continue
        tri, q, a = c.amostras(tris, 1600.0, 400)
        d = q - p
        lx, ly, lz = d @ ao, d[:, 1], d @ fo
        bate = defaultdict(lambda: [0, 0.0, 180.0, None])
        for lado in ((-1, 1) if largo else (-1,)):
            hx = lado * w / 2
            rx = (lx - hx) * -lado
            r = np.hypot(rx, lz)
            ang = np.degrees(np.arctan2(-lz, rx))
            f = (r > 0.1) & (r < folha - 0.01) & (ang > 4) & (ang < 98) & (ly > 0.08) & (ly < h - 0.04) & (lz < -0.05)
            for i in np.flatnonzero(f):
                g = c.grupo[tri[i]]
                e = bate[g]
                e[0] += 1
                e[1] += a[i]
                if ang[i] < e[2]: e[2], e[3] = ang[i], q[i]
        for g, (k, area, ang, onde) in sorted(bate.items(), key=lambda q: q[1][2]):
            if area < 0.0003: continue
            cor = c.cores[corde[g]]
            tam = c.ghi[g] - c.glo[g]
            grav = 3 if ang < 70 else 2 if ang < 88 else 1
            linhas.append((grav, 'porta %d em (%.2f %.2f %.2f) largura %.2f: abre só %.0f graus, bate em %s %.2fx%.2fx%.2f m em (%.2f %.2f %.2f), %.0f cm2 no giro [%s]' % (n, *p, w, ang, cor, *tam, *onde, area * 1e4, limpa(c.partes[c.gparte[g]]))))
    return sorted(linhas, key=lambda q: -q[0])


def limpa(nome): return nome.split(' @')[0][:60] + (' @' + nome.split(' @')[1] if ' @' in nome else '')


def todas():
    nomes = sorted('ABISMO/' + os.path.basename(f)[:-6] for f in glob.glob(os.path.join(modelos, 'ABISMO', '*.bytes')))
    return nomes + sorted('DEADZONE/' + os.path.basename(f)[:-6] for f in glob.glob(os.path.join(modelos, 'DEADZONE', 'abismo*.bytes')))


def de_outra(nome, feito):
    outras = dict(q.split('=', 1) for q in os.environ.get('AMARRAS_OUTRAS', '').split(';') if '=' in q)
    raiz_ = outras.get(nome.split('/')[-1])
    if not raiz_: return feito(nome)
    antes = ABISMO_leitor.modelos
    ABISMO_leitor.modelos = os.path.join(raiz_, 'Assets', 'Ilhado', 'Modelos')
    try: return feito(nome)
    finally: ABISMO_leitor.modelos = antes


def roda(modo, nomes):
    feito = {'giro': giro, 'ancoras': ancoras}[modo]
    arquivo = os.path.join(saida, modo + '.txt')
    total, graves, linhas = Counter(), Counter(), []
    for nome in nomes:
        t = time.time()
        try: achados = de_outra(nome, feito)
        except Exception as erro:
            linhas.append('## %s: ERRO %s' % (nome, erro))
            continue
        total[nome] = len(achados)
        graves[nome] = sum(1 for q in achados if q[0] >= 3)
        linhas.append('## %s: %d achados, %d graves (%.0f s)' % (nome, len(achados), graves[nome], time.time() - t))
        linhas += ['%d %s' % (q[0], q[-1]) for q in achados]
        print(linhas[-len(achados) - 1] if achados else '## %s: 0' % nome, flush=True)
    cab = ['# %s: %d peças, %d achados, %d graves (gravidade 3 = o dono nota andando)' % (modo, len(nomes), sum(total.values()), sum(graves.values()))]
    cab += ['%s %d/%d' % (n.split('/')[-1], graves[n], total[n]) for n in nomes if total[n]]
    os.makedirs(saida, exist_ok=True)
    open(arquivo, 'w', encoding='utf8').write('\n'.join(cab + [''] + linhas) + '\n')
    print(cab[0])


if __name__ == '__main__':
    modo, pedidos = sys.argv[1], sys.argv[2:]
    nomes = todas() if not pedidos or pedidos == ['tudo'] else [q if '/' in q else ('DEADZONE/' if q.startswith('abismo') else 'ABISMO/') + q for q in pedidos]
    roda(modo, nomes)
