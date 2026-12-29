import json, math, os, re
import numpy as np
from ABISMO_leitor import le, raiz

fundo_porta, passo_u, passo_d, sobe, baixo, cabeca = 1.15, 0.08, 0.1, 0.24, 0.16, 1.95
assentos = ('cadeira', 'banqueta', 'banco', 'com_cadeira', 'poltrona', 'sofa', 'aero_poltrona_piloto', 'com_banq')
atendem = re.compile(r'^(balcao|com_balcao|civ_balcao|civ_guiche|aero_checkin|bl_dj)')
mesas = re.compile(r'^(mesa|escrivaninha|com_mesa|bl_mesa|p_mesa|com_bancada_radio|bancada|com_penteadeira|com_costura|console|nav_radar|nav_sonar|aero_console|balcao|com_balcao|com_piano|piano|aero_painel)')
de_mao = re.compile(r'^(com_registradora|telefone$|maquina_escrever|calculadora)')
de_parede = re.compile(r'^(com_quadro|quadro|retrato|mato_trofeu|com_peixe_parede|relogio_parede|mapa_parede|civ_mapa|civ_cartaz|cartaz_navio|est_cartaz_filme|com_espelho|com_mural|nav_quadro|nav_mapa_grande|planta_navio)')
camas = re.compile(r'^(cama|com_cama|beliche|nav_beliche|mato_catre|civ_leito|civ_catre|bl_cama|est_cama|leito_bordo)')
gado = dict(carro=(2.0, 4.6, 1.5), trator=(2.0, 3.6, 2.2), colheitadeira=(3.6, 6.0, 3.0), moto=(0.8, 2.2, 1.2), caminhao=(2.5, 7.0, 3.0), viatura=(2.0, 4.6, 1.6))
quina = np.array([(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)], float)
faces_caixa = np.array([(0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 4, 5), (0, 5, 1), (2, 3, 7), (2, 7, 6), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)])


def eixo(yaw):
    a = math.radians(yaw)
    return np.array(((math.cos(a), 0, -math.sin(a)), (0, 1, 0), (math.sin(a), 0, math.cos(a))))


def base(nome): return re.sub(r'_leve$', '', nome)


def recorta(pol, lo, hi):
    for i in range(3):
        for sinal, corte in ((1, lo[i]), (-1, -hi[i])):
            novo, ant = [], pol[-1]
            for q in pol:
                a, c = ant[i] * sinal - corte, q[i] * sinal - corte
                if (a >= 0) != (c >= 0): novo.append(ant + (q - ant) * (a / (a - c)))
                if c >= 0: novo.append(q)
                ant = q
            pol = novo
            if len(pol) < 3: return ()
    return pol


malhas_b = {}


def baricentros(n):
    if n not in malhas_b:
        g = [((i + 1 / 3) / n, (j + 1 / 3) / n) for i in range(n) for j in range(n - i)] + [((i + 2 / 3) / n, (j + 2 / 3) / n) for i in range(n - 1) for j in range(n - 1 - i)]
        malhas_b[n] = np.array([(1 - a - b, a, b) for a, b in g])
    return malhas_b[n]


def pontilha(L, ids, lo, hi, malha=0.035):
    if not len(L): return np.zeros((0, 3)), np.zeros(0, int)
    lado = np.max(np.linalg.norm(L - np.roll(L, 1, axis=1), axis=2), axis=1)
    grandes, T, I = np.where(lado > 0.6)[0], [L[lado <= 0.6]], [ids[lado <= 0.6]]
    for g in grandes:
        pol = recorta(list(L[g]), lo, hi)
        if len(pol) < 3: continue
        T.append(np.array([(pol[0], pol[k], pol[k + 1]) for k in range(1, len(pol) - 1)]))
        I.append(np.full(len(pol) - 2, ids[g]))
    T, I = np.concatenate(T), np.concatenate(I)
    if not len(T): return np.zeros((0, 3)), np.zeros(0, int)
    n = np.clip(np.ceil(np.max(np.linalg.norm(T - np.roll(T, 1, axis=1), axis=2), axis=1) / malha), 1, 120).astype(int)
    P, D = [], []
    for k in np.unique(n):
        m, b = n == k, baricentros(int(k))
        P.append(np.einsum('kb,tbc->tkc', b, T[m]).reshape(-1, 3))
        D.append(np.repeat(I[m], len(b)))
    P, D = np.concatenate(P), np.concatenate(D)
    ok = ((P >= lo) & (P <= hi)).all(axis=1)
    return P[ok], D[ok]


class Casas:
    lado = 3.0

    def __init__(self, a, b):
        i0, i1 = np.floor(a[:, [0, 2]] / self.lado).astype(int), np.floor(b[:, [0, 2]] / self.lado).astype(int)
        n = (i1 - i0 + 1).prod(axis=1) if len(a) else np.zeros(0, int)
        self.largos, self.onde = np.where(n > 9)[0], {}
        chaves, ids = [], []
        for i in range(3):
            for j in range(3):
                m = np.where((n <= 9) & (i0[:, 0] + i <= i1[:, 0]) & (i0[:, 1] + j <= i1[:, 1]))[0]
                chaves.append((i0[m, 0] + i) * 100003 + i0[m, 1] + j)
                ids.append(m)
        chaves, ids = np.concatenate(chaves), np.concatenate(ids)
        finos = np.where((n <= 9) & ((i1 - i0) > 2).any(axis=1))[0] if len(a) else np.zeros(0, int)
        self.largos = np.concatenate((self.largos, finos))
        ordem = np.argsort(chaves, kind='stable')
        chaves, ids = chaves[ordem], ids[ordem]
        q, ini = np.unique(chaves, return_index=True)
        for c, u, v in zip(q, ini, np.append(ini[1:], len(ids))): self.onde[int(c)] = ids[u:v]

    def perto(self, c0, c1):
        i0, i1 = np.floor(c0[[0, 2]] / self.lado).astype(int), np.floor(c1[[0, 2]] / self.lado).astype(int)
        listas = [self.onde[c] for i in range(i0[0], i1[0] + 1) for j in range(i0[1], i1[1] + 1) for c in (i * 100003 + j,) if c in self.onde]
        return np.unique(np.concatenate((self.largos, *listas)))


class Cena:
    def __init__(self, partes, info, proprias=None):
        T, cor, bloco, S, nomes, cores = [], [], [], [], [], {}
        meus = []
        for i, p in enumerate(partes):
            if not len(p.tris): continue
            if p.campos[0] == 'solido': S.append(p.pontos[p.tris])
            if p.campos[0] not in ('malha', 'brilho') or '.noite' in p.nome: continue
            de = np.array([cores.setdefault(c, len(cores)) for c in p.cores])
            T.append(p.pontos[p.tris])
            cor.append(de[p.cor[p.tris[:, 0]]])
            bloco.append(np.full(len(p.tris), len(nomes)))
            meus.append(np.full(len(p.tris), proprias is None or i < proprias))
            nomes.append(p.campos[1])
        self.itens = info.get('itens', [])
        for i, q in enumerate(self.itens):
            if q.get('tipo') != 'caixa': continue
            T.append(self.tijolo(q['centro'], q['meio'], q['yaw']))
            self.solta(cor, bloco, meus, nomes, cores, 'caixa de saque')
        for p in partes:
            if p.campos[0] != 'veiculo' or len(p.campos) < 3 or p.campos[1] not in gado: continue
            w, d, h = gado[p.campos[1]]
            T.append(self.tijolo(p.pivo + (0, h / 2 + 0.15, 0), (w / 2, h / 2, d / 2), float(p.campos[2])))
            self.solta(cor, bloco, meus, nomes, cores, 'veiculo ' + p.campos[1])
        self.T, self.cor, self.bloco, self.meu = np.concatenate(T), np.concatenate(cor), np.concatenate(bloco), np.concatenate(meus)
        self.nomes, self.cores = nomes, list(cores)
        corpos = tuple(dict.fromkeys(q['corpo'] for k in ('salas', 'vaos', 'lances') for q in info.get(k, ())))
        self.obra = np.array([n.split('.')[0] in corpos or n.startswith(tuple(q + '_' for q in corpos)) and '.moveis' not in n for n in nomes])
        self.S = np.concatenate(S) if S else np.zeros((0, 3, 3))
        self.senta = np.zeros(len(self.S), bool)
        if len(self.S):
            meio = (self.S.min(axis=1) + self.S.max(axis=1)) / 2
            for q in self.itens:
                if base(q['nome']).startswith(assentos): self.senta |= (np.abs((meio - q['centro']) @ eixo(q['yaw']).T) < np.array(q['meio']) + 0.06).all(axis=1)
        self.a, self.b, self.sa, self.sb = self.T.min(axis=1), self.T.max(axis=1), self.S.min(axis=1), self.S.max(axis=1)
        self.casa, self.casa_s = Casas(self.a, self.b), Casas(self.sa, self.sb)
        self.dono = np.full(len(self.T), -1)
        meio = self.T.mean(axis=1)
        ordem = np.argsort(meio[:, 0])
        xs = meio[ordem, 0]
        for i in sorted(range(len(self.itens)), key=lambda i: -np.prod(self.itens[i]['meio'])):
            q = self.itens[i]
            if q.get('tipo') == 'filho': continue
            r = math.hypot(q['meio'][0], q['meio'][2]) + 0.05
            k = ordem[np.searchsorted(xs, q['centro'][0] - r):np.searchsorted(xs, q['centro'][0] + r)]
            L = (meio[k] - q['centro']) @ eixo(q['yaw']).T
            self.dono[k[(np.abs(L) < np.array(q['meio']) + 0.035).all(axis=1)]] = i

    def tijolo(self, centro, meio, yaw): return ((quina * np.asarray(meio)) @ eixo(yaw) + np.asarray(centro))[faces_caixa]

    def solta(self, cor, bloco, meus, nomes, cores, nome):
        cor.append(np.full(12, cores.setdefault('WoodDark', len(cores))))
        bloco.append(np.full(12, len(nomes)))
        meus.append(np.full(12, True))
        nomes.append(nome)

    def corta(self, p, yaw, lo, hi, solido=False, usa=None, senta=True):
        E = eixo(yaw)
        cantos = np.array([(x, y, z) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]) @ E + p
        c0, c1 = cantos.min(axis=0), cantos.max(axis=0)
        T, a, b, q = (self.S, self.sa, self.sb, self.casa_s) if solido else (self.T, self.a, self.b, self.casa)
        k = q.perto(c0, c1)
        k = k[(a[k] <= c1).all(axis=1) & (b[k] >= c0).all(axis=1)]
        if usa is not None and not solido: k = k[usa[k]]
        if solido and not senta: k = k[~self.senta[k]]
        L = (T[k] - p) @ E.T
        ok = (L.min(axis=1) <= hi).all(axis=1) & (L.max(axis=1) >= lo).all(axis=1)
        return pontilha(L[ok], k[ok], np.asarray(lo, float), np.asarray(hi, float))

    def quem(self, ids):
        k = np.bincount(ids).argmax()
        i = self.dono[k]
        if i >= 0: return self.itens[i]['nome']
        n = self.nomes[self.bloco[k]]
        return n if n.startswith(('caixa de saque', 'veiculo')) else 'coisa feita a mao no bloco %s (%s)' % (n, self.cores[self.cor[k]])

    def tapa(self, P, D, w, d0, d1, teto, solto=()):
        nu, nd = max(1, int(round(2 * w / passo_u))), max(1, int(math.ceil((d1 - d0) / passo_d)))
        iu, jd = np.clip(((P[:, 0] + w) / (2 * w) * nu).astype(int), 0, nu - 1), np.clip(((P[:, 2] - d0) / passo_d).astype(int), 0, nd - 1)
        chave = iu * nd + jd
        ordem = np.argsort(chave, kind='stable')
        ini = np.searchsorted(chave[ordem], np.arange(nu * nd + 1))
        ruim = np.zeros(len(P), bool)
        for u in range(nu):
            chao = 0.0
            for d in range(nd):
                k = ordem[ini[u * nd + d]:ini[u * nd + d + 1]]
                if not len(k): continue
                y = P[k, 1]
                piso = y[(y > chao - 0.7) & (y < chao + sobe)]
                if len(piso): chao = float(piso.max())
                ruim[k[(y > chao + baixo) & (y < min(chao + cabeca, teto))]] = True
        return ruim, iu, nu


def frente(c, saida, regra, nome, p, yaw, w, d0, d1, teto, usa=None, margem=0.06, diga='', borda=0.0):
    m = w / 2 - margem
    if m < 0.2: return
    lo, hi = (-m, -2.5, d0), (m, max(teto, 0.5) + (2.6 if d1 - d0 > 2 else 0), d1)
    P, D = c.corta(p, yaw, lo, hi, usa=usa)
    if usa is None or usa.any():
        capim = np.array([n.startswith(('mato_', 'capim', 'flor')) for n in c.nomes] + [False])
        obra_ = c.obra[c.bloco[D]] & (c.dono[D] < 0) if len(D) else np.zeros(0, bool)
        fora = obra_ & (P[:, 2] > 0.85 + borda) | capim[c.bloco[D]] & ((P[:, 1] < 0.7) | (np.abs(P[:, 0]) > m - 0.3)) if len(D) else np.zeros(0, bool)
        P, D = P[~fora], D[~fora]
    vistas = np.zeros(0, int)
    if len(P):
        ruim, iu, nu = c.tapa(P, D, m, d0, d1, teto)
        cheias = np.bincount(iu[ruim], minlength=nu)
        vistas = np.where(cheias >= 3)[0]
        largo = len(vistas) * 2 * m / nu
        if largo >= max(0.14, 0.09 * w):
            por = {}
            for i in np.unique(D[ruim]): por.setdefault(c.quem(np.array([i])), []).append(i)
            for quem, ids in sorted(por.items(), key=lambda q: -np.isin(D[ruim], q[1]).sum())[:3]:
                meu = ruim & np.isin(D, ids)
                cols = np.unique(iu[meu])
                l = len(cols) * 2 * m / nu
                if l < max(0.1, 0.06 * w) or meu.sum() < 4: continue
                Q = P[meu]
                a = Q[np.argmin(Q[:, 2])]
                g = (np.array((Q[:, 0].mean(), np.clip(np.median(Q[:, 1]), 0.1, 2.0), Q[:, 2].min())) @ eixo(yaw)) + p
                saida.append((regra, l, *g, '%s: %s tapa %.2f m dos %.2f m (%d%%), a %.2f m do vao%s, altura %.1f a %.1f' % (nome, quem, l, w, round(100 * l / w), max(0, a[2] - borda), diga, Q[:, 1].min(), Q[:, 1].max())))
    if usa is not None: return
    P, D = c.corta(p, yaw, lo, (m, hi[1], min(d1, 0.85 + borda) if d1 - d0 < 2 else d1), True)
    if not len(P): return
    ruim, iu, nu = c.tapa(P, D, m, d0, d1, teto)
    cols = [u for u in np.where(np.bincount(iu[ruim], minlength=nu) >= 3)[0] if u not in vistas and u - 1 not in vistas and u + 1 not in vistas]
    if len(cols) * 2 * m / nu < max(0.16, 0.09 * w): return
    Q = P[ruim & np.isin(iu, cols)]
    saida.append((regra, len(cols) * 2 * m / nu, *(np.array((Q[:, 0].mean(), 1.0, Q[:, 2].min())) @ eixo(yaw) + p), '%s: colisao invisivel tapa %.2f m dos %.2f m%s' % (nome, len(cols) * 2 * m / nu, w, diga)))


def portas(c, info, saida, usa=None):
    regra = 'PORTA TAPADA (8)'
    for v in info.get('vaos', ()):
        if not v['passagem']: continue
        p, t = np.array(v['p'], float), v['t'] / 2
        teto = min(2.2, v['h'] - 0.08)
        for giro, diga in ((0, ' de um lado'), (180, ' do outro lado')): frente(c, saida, regra, '%s de %s' % (v['nome'], v['corpo']), p, v['yaw'] + giro, v['w'], t + 0.14, t + fundo_porta, teto, usa, 0.05, diga, t)
        curva = {'arco': 0.5, 'ogiva': 0.8}.get(v['tipo'], 0.0) * v['w']
        frente(c, saida, regra, '%s de %s' % (v['nome'], v['corpo']), p, v['yaw'], v['w'], -t - 0.14, t + 0.14, min(2.0, v['h'] - 0.3 - curva), usa, 0.17, ', dentro do proprio vao')
        if v['folha']: folha(c, v, info, saida, usa)
    for v in info.get('lances', ()):
        p = np.array(v['p'], float)
        for d0, d1, margem in ((0.26, 0.56, 0.32), (0.56, fundo_porta, 0.1)): frente(c, saida, 'ESCADA TAPADA (8)', '%s de %s da %s' % (v['onde'], v['corpo'], v['nome']), p, v['yaw'], v['w'], d0, d1, 2.2, usa, margem)
        if v['corre']: frente(c, saida, 'ESCADA TAPADA (8)', 'lance da %s de %s' % (v['nome'], v['corpo']), p, v['yaw'] + 180, v['w'], 0.05, v['corre'], 2.2, usa, 0.32)
    for v in info.get('bocas', ()) + decks(info):
        p = np.array(v['p'], float)
        for giro in (0, 180): frente(c, saida, 'PASSAGEM TAPADA (8)', v['nome'], p, v['yaw'] + giro, v['w'], 0.02, fundo_porta, min(2.2, v.get('h', 2.2)), usa, v.get('margem', 0.06))


def folha(c, v, info, saida, usa):
    dupla = v['w'] > 1.45
    larg = v['w'] / 2 if dupla else v['w']
    E, p = eixo(v['yaw']), np.array(v['p'], float)
    for s in ((-1, 1) if dupla else (-1,)):
        q = np.array((s * (v['w'] / 2 - 0.05), 0, -larg / 2 - v['t'] / 2)) @ E + p
        P, D = c.corta(q, v['yaw'], (-0.03, 0.12, -larg / 2 + 0.2), (0.03, v['h'] - 0.25, larg / 2 - 0.05), usa=usa)
        if len(P) > 12:
            Q = P[len(P) // 2] @ E + q
            saida.append(('FOLHA PRESA (8)', 0, *Q, '%s de %s: a folha aberta entra em %s' % (v['nome'], v['corpo'], c.quem(D))))
        for o in info.get('vaos', ()):
            if o is v or not o['passagem'] or abs(o['p'][1] - v['p'][1]) > 1: continue
            L = np.array([eixo(o['yaw']) @ (np.array((s * (v['w'] / 2 - 0.05), 0, -v['t'] / 2 - k * larg)) @ E + p - np.array(o['p'])) for k in np.linspace(0.2, 1, 9)])
            if ((np.abs(L[:, 0]) < o['w'] / 2 - 0.12) & (np.abs(L[:, 2]) < o['t'] / 2 + 0.7)).any(): saida.append(('FOLHA PRESA (8)', 0, *q, '%s de %s: a folha aberta fica atravessada na %s' % (v['nome'], v['corpo'], o['nome'])))


def decks(info):
    saida, salas = [], [s for s in info.get('salas', ()) if s['ceu'] and not s['raio']]
    for i, s in enumerate(salas):
        for o in salas[:i]:
            if o['corpo'] != s['corpo'] or abs(o['centro'][1] - s['centro'][1]) > 0.25: continue
            E = eixo(s['yaw'])
            d = E @ (np.array(o['centro']) - s['centro'])
            for a, b, ms, mo in ((0, 2, (s['w'], s['d']), (o['w'], o['d'])), (2, 0, (s['d'], s['w']), (o['d'], o['w']))):
                if abs(abs(d[a]) - (ms[0] + mo[0]) / 2) > 0.45: continue
                lo, hi = max(-ms[1] / 2, d[b] - mo[1] / 2), min(ms[1] / 2, d[b] + mo[1] / 2)
                if not 0.9 < hi - lo < 4: continue
                q = np.zeros(3)
                q[a], q[b] = math.copysign(ms[0] / 2, d[a]), (lo + hi) / 2
                saida.append(dict(nome='passagem %s-%s' % (s['nome'], o['nome']), p=list(q @ E + np.array(s['centro'])), yaw=s['yaw'] + (90 if a == 0 else 0), w=hi - lo, margem=0.24, deque=True))
    return saida


def corda_na_guarda(c, info, saida):
    haste = {'Rope'}
    if not haste & set(c.cores): return
    usa = np.isin(c.cor, [c.cores.index(q) for q in haste & set(c.cores)]) & (c.dono < 0)
    for v in decks(info) + info.get('bocas', []):
        p = np.array(v['p'], float)
        m = v['w'] / 2 + 0.3
        P, D = c.corta(p, v['yaw'], (-m, 0.55, -0.35), (m, 1.6, 0.35), usa=usa)
        if len(P) < 4: continue
        for g in info.get('guardas', ()):
            for a, b in zip(g['linha'], g['linha'][1:]):
                a, b = (eixo(v['yaw']) @ (np.array(q) - p) for q in (a, b))
                ab = (b - a)[[0, 2]]
                L = ab @ ab
                if L < 0.01 or abs(a[1]) > 0.4: continue
                t = np.clip(((P[:, [0, 2]] - a[[0, 2]]) @ ab) / L, 0, 1)
                perto = np.linalg.norm(P[:, [0, 2]] - a[[0, 2]] - t[:, None] * ab, axis=1) < 0.12
                if (perto & (P[:, 1] < 1.45)).sum() < 6: continue
                Q = P[perto].mean(axis=0) @ eixo(v['yaw']) + p
                saida.append(('CORDA NA GUARDA (8)', 0, *Q, '%s: corda passa por dentro do corrimao na boca da passagem' % v['nome']))
                break
            else: continue
            break


def profundo(P, meia, passo=0.05):
    if not len(P): return None
    ordem = np.argsort(P[:, 2])
    _, primeiro = np.unique(np.floor((P[ordem, 0] + meia) / passo).astype(int), return_index=True)
    pede = max(2, math.ceil(meia * 2 / passo * 0.25))
    return float(P[ordem[np.sort(primeiro)[pede - 1]], 2]) if len(primeiro) >= pede else None


class Uso:
    def __init__(self, c, info, pes, saida):
        self.c, self.info, self.pes, self.saida = c, info, pes, saida
        self.senta = np.array([base(q['nome']).startswith(assentos) for q in c.itens] + [False])
        self.usa = ~self.senta[c.dono] & ~((c.dono < 0) & np.array(['.moveis' in n for n in c.nomes])[c.bloco])

    def acusa(self, regra, q, texto): self.saida.append((regra, 0, *q['centro'], '%s em %s: %s' % (q['nome'], q['sala'], texto)))

    def livre_ate(self, q, giro, u, meia, longe, menos=()):
        E = eixo(q['yaw'] + giro)
        meio = q['meio'][2] if giro in (0, 180) else q['meio'][0]
        p = np.array(q['centro'], float) - (0, q['meio'][1], 0) + np.array((u, 0, meio + 0.03)) @ E
        usa = self.usa
        if len(menos): usa = usa & ~np.isin(self.c.dono, menos)
        P, D = self.c.corta(p, q['yaw'] + giro, (-meia, 0.3, 0), (meia, 1.7, longe), usa=usa)
        S, _ = self.c.corta(p, q['yaw'] + giro, (-meia, 0.3, 0), (meia, 1.7, longe), True, senta=False)
        d, quem = longe, ''
        a, c = profundo(P, meia), profundo(S, meia)
        if a is not None: d, quem = a, self.c.quem(D[np.abs(P[:, 2] - a) < 0.06])
        elif c is not None: d, quem = c, 'colisao'
        return d, quem, p

    def melhor(self, q, giro, longe, us=None, meia=0.3):
        w = q['meio'][0] if giro in (0, 180) else q['meio'][2]
        us = us if us is not None else np.arange(-max(0, w - meia), max(0, w - meia) + 0.01, 0.15)
        return max((self.livre_ate(q, giro, float(u), min(meia, w), longe) + (float(u),) for u in us), key=lambda v: v[0])

    def chega(self, q, giro, u0, u1, longe, dy=0.5):
        if self.pes is None: return True
        E = eixo(q['yaw'] + giro)
        meio = q['meio'][2] if giro in (0, 180) else q['meio'][0]
        L = (self.pes - np.array(q['centro'])) @ E.T
        y = L[:, 1] + q['meio'][1]
        return bool(((L[:, 0] >= u0) & (L[:, 0] <= u1) & (L[:, 2] > meio) & (L[:, 2] < meio + longe) & (np.abs(y) < dy)).any())

    def tudo(self):
        itens, calados = self.c.itens, set()
        for i, q in enumerate(itens):
            if q.get('tipo') == 'filho': continue
            n = base(q['nome'])
            if q.get('livre') is True and (n, q['sala']) not in calados: self.acusa('LIVRE SEM MOTIVO (6)', q, 'usa livre=True; troque por livre="o motivo" ou tire')
            if q.get('livre') is True: calados.add((n, q['sala']))
            if atendem.match(n) or n == 'com_vitrine' and any(o.get('pai') == i and base(o['nome']).startswith('com_registradora') for o in itens): self.balcao(i, q)
            elif q.get('onde') == 'chao' and q.get('frente', 0) > 0 and not n.startswith(assentos) and not camas.match(n) and q.get('tipo') == 'peca': self.frente(q)
            if de_mao.match(n): self.virado(q)
            if camas.match(n): self.cama(q)
            if n.startswith(('cadeira', 'com_cadeira', 'aero_poltrona_piloto')) and not n.startswith(('cadeira_rodas', 'com_cadeira_barbeiro', 'cadeiras')): self.cadeira(q)
            if de_parede.match(n) and q.get('onde') == 'parede': self.parede(q)

    def balcao(self, i, q):
        w = q['meio'][0]
        d, quem, p, u = self.melhor(q, 180, 1.2)
        if d < 0.86: self.acusa('SEM LUGAR PARA ATENDER (6)', q, 'atras so ha %.2f m livres (pede 0,90) por causa de %s' % (d, quem or 'parede'))
        elif not self.chega(q, 180, -w, w, 0.95): self.acusa('SEM LUGAR PARA ATENDER (6)', q, 'ninguem consegue chegar atras do balcao')
        d, quem, p, u = self.melhor(q, 0, 1.3)
        if d < 1.16: self.acusa('SEM LUGAR NA FRENTE (6)', q, 'na frente so ha %.2f m livres (pede 1,20) por causa de %s' % (d, quem or 'parede'))

    def frente(self, q):
        pede = min(0.6, q['frente'])
        d, quem, p, u = self.melhor(q, 0, pede + 0.1, meia=min(0.25, q['meio'][0]))
        if d < pede - 0.04: self.acusa('FRENTE TAPADA (6)', q, 'so %.2f m livres na frente (pede %.2f) por causa de %s' % (d, pede, quem or 'parede'))

    def virado(self, q):
        f = np.array((0, 0, 1.0)) @ eixo(q['yaw'])
        pai = self.c.itens[q['pai']] if q.get('pai') is not None else None
        balcao = pai or next((o for o in self.c.itens if o is not q and (atendem.match(base(o['nome'])) or base(o['nome']) == 'com_vitrine') and abs(o['centro'][1] + o['meio'][1] - q['centro'][1] + q['meio'][1]) < 0.12 and (np.abs(eixo(o['yaw']) @ (np.array(q['centro']) - o['centro']))[[0, 2]] < np.array(o['meio'])[[0, 2]]).all()), None)
        if balcao and q['nome'].startswith('com_registradora') and (atendem.match(base(balcao['nome'])) or base(balcao['nome']) == 'com_vitrine'):
            if f @ (np.array((0, 0, 1.0)) @ eixo(balcao['yaw'])) > -0.5: return self.acusa('VIRADO ERRADO (6)', q, 'as teclas nao estao viradas para quem atende atras do balcao')
            u = float((eixo(balcao['yaw'] + 180) @ (np.array(q['centro']) - balcao['centro']))[0])
            d, quem, _, _ = self.melhor(balcao, 180, 1.0, [u], 0.25)
            if d < 0.86: self.acusa('SEM LUGAR PARA ATENDER (6)', q, 'atras da caixa so ha %.2f m livres por causa de %s' % (d, quem or 'parede'))
            return
        if balcao and atendem.match(base(balcao['nome'])): return
        c = np.array(q['centro'])
        senta = [o for o, s in zip(self.c.itens, self.senta) if s and not base(o['nome']).startswith('banqueta') and np.linalg.norm((np.array(o['centro']) - c)[[0, 2]]) < 1.5 and abs(o['centro'][1] - c[1]) < 1.2]
        if senta:
            if max(f @ (lambda v: v / max(np.linalg.norm(v), 1e-6))((np.array(o['centro']) - c) * (1, 0, 1)) for o in senta) < 0.2: self.acusa('VIRADO ERRADO (6)', q, 'esta de costas para a cadeira de quem usa')
        elif self.pes is not None:
            L = (self.pes - c) @ eixo(q['yaw']).T
            if not ((np.abs(L[:, 0]) < 0.5) & (L[:, 2] > 0) & (L[:, 2] < 1.3) & (L[:, 1] < -0.3) & (L[:, 1] > -1.6)).any(): self.acusa('VIRADO ERRADO (6)', q, 'o lado de usar da para onde ninguem fica de pe')

    def cama(self, q):
        w, d = q['meio'][0], q['meio'][2]
        for giro, m in ((90, d), (270, d), (0, w)):
            if self.chega(q, giro, -m, m, 0.75, 0.6) and self.melhor(q, giro, 0.6)[0] > 0.5: return
        self.acusa('CAMA SEM LADO LIVRE (6)', q, 'nenhum lado com 0,50 m livre por onde se chega')

    def cadeira(self, q):
        c, f = np.array(q['centro']), np.array((0, 0, 1.0)) @ eixo(q['yaw'])
        perto = []
        for o in self.c.itens:
            if not mesas.match(base(o['nome'])) or abs(o['centro'][1] - o['meio'][1] - c[1] + q['meio'][1]) > 0.3: continue
            L = eixo(o['yaw']) @ (c - o['centro'])
            fora = np.maximum(np.abs(L[[0, 2]]) - np.array(o['meio'])[[0, 2]], 0)
            alvo = np.clip(L, -np.array(o['meio']), np.array(o['meio'])) @ eixo(o['yaw']) + o['centro']
            if np.linalg.norm(fora) < 0.55: perto.append((np.linalg.norm(fora), o, alvo))
        if not perto: return
        melhor = max(f @ (lambda v: v / max(np.linalg.norm(v), 1e-6))(((alvo if fora > 0.05 else np.array(o['centro'])) - c) * (1, 0, 1)) for fora, o, alvo in perto)
        if melhor < 0.25: self.acusa('CADEIRA DE COSTAS (6)', q, 'nao esta de frente para %s' % min(perto, key=lambda v: v[0])[1]['nome'])

    def parede(self, q):
        E, w, h = eixo(q['yaw']), q['meio'][0], q['meio'][1]
        p = np.array(q['centro'], float)
        dono = self.c.itens.index(q)
        P, D = self.c.corta(p, q['yaw'], (-w * 0.92, -h * 0.92, q['meio'][2] + 0.02), (w * 0.92, h * 0.92, 0.75), usa=self.usa & (self.c.dono != dono))
        if len(P):
            nu, nv = max(3, int(w * 2 / 0.07)), max(3, int(h * 2 / 0.07))
            cel = np.unique(np.clip(((P[:, 0] / w + 1) / 2 * nu).astype(int), 0, nu - 1) * nv + np.clip(((P[:, 1] / h + 1) / 2 * nv).astype(int), 0, nv - 1))
            if len(cel) > 0.3 * nu * nv: return self.acusa('QUADRO TAPADO (6)', q, '%d%% escondido por %s' % (round(100 * len(cel) / nu / nv), self.c.quem(D)))
        if self.pes is None: return
        L = (self.pes - p) @ E.T
        k = (np.abs(L[:, 0]) < 1.2) & (L[:, 2] > 0.2) & (L[:, 2] < 3.0) & (L[:, 1] < h) & (L[:, 1] > -4.5)
        if not k.any(): return
        alto = -float(np.max(L[k, 1]))
        if h * 2 < 1.3 and not 1.0 < alto < (3.3 if q['nome'].startswith('relogio') else 2.75): self.acusa('FORA DA ALTURA DO OLHO (6)', q, 'centro a %.1f m do chao' % alto)


def dentro_tri(p, T):
    a, b, c = T[:, 0][:, [0, 2]], T[:, 1][:, [0, 2]], T[:, 2][:, [0, 2]]
    s = lambda u, v: (v[:, 0] - u[:, 0]) * (p[2] - u[:, 1]) - (v[:, 1] - u[:, 1]) * (p[0] - u[:, 0])
    x, y, z = s(a, b), s(b, c), s(c, a)
    return ((x >= -1e-6) & (y >= -1e-6) & (z >= -1e-6)) | ((x <= 1e-6) & (y <= 1e-6) & (z <= 1e-6))


def aguas(c, partes, info, saida):
    quedas = [p for p in partes if p.campos[0] == 'queda' and len(p.campos) >= 6 and p.campos[1] != 'corre']
    if not quedas: return
    sup = [p.pontos[p.tris] for p in partes if p.campos[0] == 'agua' and len(p.tris)]
    sup = np.concatenate(sup) if sup else np.zeros((0, 3, 3))
    tanques = [(p.pivo, float(p.campos[2]), float(p.campos[3]), float(p.campos[5]), p.campos[1]) for p in partes if p.campos[0] == 'tanque' and len(p.campos) >= 6]
    correntes = info.get('correntes', ())

    def tem_agua(p, sobe_=0.3, desce=0.12):
        if len(sup) and (dentro_tri(p, sup) & (sup[:, :, 1].min(axis=1) < p[1] + sobe_) & (sup[:, :, 1].max(axis=1) > p[1] - desce)).any(): return True
        return any(abs(t[0][1] - p[1]) < max(sobe_, desce) and em_tanque(p, t) for t in tanques)

    def em_tanque(p, t):
        L = eixo(t[1]) @ (np.asarray(p) - t[0])
        return (L[0] / t[2]) ** 2 + (L[2] / t[3]) ** 2 <= 1.05 if t[4] == 'redondo' else abs(L[0]) <= t[2] + 0.05 and abs(L[2]) <= t[3] + 0.05

    def de_movel(p):
        for q in c.itens:
            if (np.abs(eixo(q['yaw']) @ (np.asarray(p) - q['centro'])) < np.array(q['meio']) + 0.15).all(): return q
        return None
    mar = info.get('agua')
    mares = [float(p.pivo[1]) for p in partes if p.campos[0] == 'mar']
    nivel_mar = mar if mar is not None else mares[0] if mares else None
    saidas_, pes = [], []
    for p in quedas:
        f, w, h, reach = np.array((0, 0, 1.0)) @ eixo(float(p.campos[2])), float(p.campos[3]), float(p.campos[4]), float(p.campos[5])
        L = p.pivo
        if de_movel(L): continue
        cabe = [L - f * k for k in (0.12, 0.3, 0.5)]
        origem = any(tem_agua(q) for q in cabe) or any(np.linalg.norm(np.array(q['p']) - L) < 1.0 for q in correntes if q.get('tipo') == 'nascente')
        fino = p.campos[1] == 'fio' or w < 0.3
        if fino and not origem:
            P, _ = c.corta(L, float(p.campos[2]), (-0.2, -0.15, -0.3), (0.2, 0.2, 0.15))
            origem = len(P) > 4
        if not origem and p.campos[1] in ('manto', 'fio'): saida.append(('AGUA SEM ORIGEM (7)', w, *L, 'queda de %.1f m de largura nasce sem agua ate a beira (corrego, calha, tanque ou bica)' % w))
        saidas_.append(L - f * 0.3)
        pe = L + f * reach - np.array((0, h, 0))
        if p.campos[1] == 'sino': pe = L - np.array((0, h, 0))
        pes.append(pe)
        if any(q.campos[0] == 'roda' and np.linalg.norm(q.pivo - pe) < 4 for q in partes): continue
        chega = tem_agua(pe, 0.25, 0.25) or nivel_mar is not None and pe[1] < nivel_mar + 0.3
        if not chega:
            saida.append(('AGUA SEM DESTINO (7)', w, *pe, 'queda de %.1f m de altura (de %.1f %.1f %.1f) acaba onde nao ha poco nem agua' % (h, *L)))
            continue
        S, _ = c.corta(L + f * (reach * 0.6), float(p.campos[2]), (-w * 0.35, -h + 0.35, -0.05), (w * 0.35, -0.35, 0.05), True) if h > 1 else ((), ())
        if len(S) > 20: saida.append(('AGUA SEM DESTINO (7)', w, *(L - (0, h / 2, 0)), 'a queda atravessa piso ou muro antes de chegar na agua'))
        if nivel_mar is not None and pe[1] < nivel_mar + 0.3: continue
        t = next((t for t in tanques if abs(t[0][1] - pe[1]) < 0.3 and em_tanque(pe, t)), None)
        if t is None or de_movel(t[0]) or t[2] * t[3] > 40 or em_tanque(L - f * 0.15, t): continue
        sai = any(em_tanque(q.pivo - np.array((0, 0, 1.0)) @ eixo(float(q.campos[2])) * 1.2, t) and abs(q.pivo[1] - t[0][1]) < 0.35 for q in quedas if q is not p)
        sai = sai or any(abs(q['p'][1] - t[0][1]) < 0.6 and em_tanque(q['p'], (t[0], t[1], t[2] + 0.9, t[3] + 0.9, 'caixa')) for q in correntes if q.get('tipo') in ('ralo', 'corrego'))
        if not sai: saida.append(('POCO SEM SAIDA (7)', 0, *t[0], 'a agua cai aqui e nao sai: falta corrego, calha, ladrao ou bueiro'))


def leva(info, p):
    E = eixo(float(p.campos[2]))
    muda = lambda q: list(np.asarray(q, float) @ E + p.pivo)
    giro = float(p.campos[2])
    return dict(vaos=[dict(v, p=muda(v['p']), yaw=v['yaw'] + giro, corpo=p.campos[1] + '/' + v['corpo'], folha=False) for v in info.get('vaos', ())], lances=[dict(v, p=muda(v['p']), yaw=v['yaw'] + giro, corpo=p.campos[1] + '/' + v['corpo'], corre=0) for v in info.get('lances', ())], bocas=[dict(v, p=muda(v['p']), yaw=v['yaw'] + giro) for v in info.get('bocas', ())])


def ficha(nome):
    caminho = os.path.join(raiz, 'Logs', 'oficina', nome + '.json')
    return json.load(open(caminho, encoding='utf8')) if os.path.exists(caminho) else {}


def uso(partes, info, pes=None):
    saida = []
    if 'vaos' not in info: return [('SEM FICHA (8)', 0, 0, 0, 0, 'peca montada antes da 0.8.4: exporte de novo para conferir porta e uso')]
    c = Cena(partes, info)
    portas(c, info, saida)
    corda_na_guarda(c, info, saida)
    for p in partes:
        if p.campos[0] == 'peca' and len(p.campos) >= 7: portas(c, leva(ficha(p.campos[1]), p), saida, np.ones(len(c.T), bool))
        if p.campos[0] == 'portao' and len(p.campos) >= 4 and float(p.campos[3]) > 1:
            for giro in (0, 180): frente(c, saida, 'PORTAO TAPADO (8)', 'portao ' + p.campos[1], p.pivo, float(p.campos[2]) + giro, float(p.campos[3]), 0.02, fundo_porta, 2.2, np.ones(len(c.T), bool), 0.45)
    Uso(c, info, pes, saida).tudo()
    aguas(c, partes, info, saida)
    limpa = {}
    for q in saida: limpa.setdefault((q[0], round(q[2] * 2), round(q[3]), round(q[4] * 2), q[5].split(':')[0]), q)
    return [q for q in limpa.values() if not any(m['regra'] in q[0] and m.get('motivo') and math.dist(m['p'], q[2:5]) <= m['raio'] for m in info.get('motivos', ()))]


def pes_de(m):
    x, y, z = m.pos(m.k[m.a_pe])
    return np.column_stack((x, y, z))


def trava(m): return uso(m.partes[:m.info['proprias']], ficha(m.nome), pes_de(m))
