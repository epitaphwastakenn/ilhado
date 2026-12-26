import numpy as np
from scipy.spatial import cKDTree

giros = np.array([(np.sin(a), 0.0, np.cos(a)) for a in np.arange(8) * np.pi / 4])


def folgas(c, olhos, alcance=14.0):
    d = np.empty((len(olhos), 8), np.float32)
    for i, g in enumerate(giros):
        t, _ = c.vista.raios(olhos, np.broadcast_to(g, olhos.shape), alcance)
        d[:, i] = np.minimum(t, alcance)
    return d


def cobre(c, pontos, nota, raio, teto, mesmo=1.2):
    escolhidos, resta = [], np.ones(len(pontos), bool)
    arv = cKDTree(pontos)
    for i in np.argsort(-nota, kind='stable'):
        if not resta[i]: continue
        perto = np.array(arv.query_ball_point(pontos[i], raio))
        perto = perto[np.abs(pontos[perto, 1] - pontos[i, 1]) < mesmo]
        v = pontos[perto] - pontos[i]
        t, _ = c.vista.raios(np.broadcast_to(pontos[i], v.shape), v, 1.0, qualquer=True)
        resta[perto[~np.isfinite(t)]] = False
        resta[i] = False
        if (~np.isfinite(t)).sum() < 5: continue
        escolhidos.append(i)
        if len(escolhidos) >= teto: break
    return escolhidos


def vistas(c, salas=70, fachadas=70):
    olhos = c.olhos
    if not len(olhos): return []
    teto, _ = c.vista.raios(olhos, np.broadcast_to((0, 1.0, 0), olhos.shape), 14)
    dentro = np.isfinite(teto)
    lista = []
    nomes = [(m['tag'].rstrip('*') or 'sala', m['p'], m['s'], m['yaw']) for m in c.marcas.get('area', []) if m['dono'] == 0]

    def lugar(p):
        melhor = ''
        menor = 1e9
        for nome, q, s, yaw in nomes:
            a = np.radians(yaw)
            dx, dz = p[0] - q[0], p[2] - q[2]
            x, z = dx * np.cos(a) - dz * np.sin(a), dx * np.sin(a) + dz * np.cos(a)
            if abs(x) <= s[0] / 2 and abs(z) <= s[2] / 2 and -0.5 <= p[1] - q[1] <= s[1] + 0.5 and s[0] * s[2] < menor: melhor, menor = nome, s[0] * s[2]
        return melhor or 'dentro'
    ids = np.flatnonzero(dentro)
    if len(ids):
        f = folgas(c, olhos[ids])
        nota = np.minimum(f, 5).min(axis=1) * 2 + np.minimum(f, 6).mean(axis=1)
        for k, i in enumerate(cobre(c, olhos[ids], nota, 5.0, salas)):
            p = olhos[ids[i]]
            giro = int(f[i][:2].argmax())
            for q in range(4):
                g = giros[(giro + q * 2) % 8]
                lista.append(dict(nome='sala%02d_%s_%d' % (k + 1, lugar(p), q + 1), olho=p, alvo=p + g * 2 - (0, 0.35, 0)))
    ids = np.flatnonzero(~dentro)
    if len(ids):
        f = folgas(c, olhos[ids], 9.0)
        q = f.argmin(axis=1)
        perto = f[np.arange(len(ids)), q]
        serve = (perto > 2.6) & (perto < 4.6)
        ids, q, perto = ids[serve], q[serve], perto[serve]
        if len(ids):
            for k, i in enumerate(cobre(c, olhos[ids], -np.abs(perto - 3.6), 5.0, fachadas)):
                p = olhos[ids[i]]
                lista.append(dict(nome='fachada%02d' % (k + 1), olho=p, alvo=p + giros[q[i]] * 3 + (0, 0.7, 0)))
    for v in lista: v['olho'], v['alvo'] = ([round(float(x), 3) for x in v[k]] for k in ('olho', 'alvo'))
    return lista
