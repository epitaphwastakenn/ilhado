from ABISMO_base import *

quentes = ('TorchGlow', 'TorchGlow', 'Fire', 'Flash')


def pedra(k, pts, z, alto, chanfro, cor, borda=None):
    c = Vector((sum(p[0] for p in pts) / len(pts), sum(p[1] for p in pts) / len(pts)))
    topo = []
    for i, p in enumerate(pts):
        d = c - Vector(p)
        topo.append(Vector(p) + d.normalized() * min(chanfro * 1.4, d.length * 0.35))
    k.pol([(p.x, p.y, z + alto) for p in topo], cor)
    n = len(pts)
    for i in range(n):
        a, d, e, f = pts[i], pts[(i + 1) % n], topo[(i + 1) % n], topo[i]
        k.quad((a[0], a[1], z), (d[0], d[1], z), (e.x, e.y, z + alto), (f.x, f.y, z + alto), borda or cor)


chanfro = [0.0]


def aro_faixa(k, caminho, z, larg, sai, cor, pontas=True):
    fora = abre_fita(caminho, larg)
    pe = abre_fita(caminho, larg + chanfro[0]) if chanfro[0] else fora
    escuro = tom(cor)
    for i in range(len(caminho) - 1):
        p, q, r, s = caminho[i], caminho[i + 1], fora[i + 1], fora[i]
        k.quad((p[0], p[1], z + sai), (q[0], q[1], z + sai), (r[0], r[1], z + sai), (s[0], s[1], z + sai), cor)
        k.quad((s[0], s[1], z + sai), (r[0], r[1], z + sai), (pe[i + 1][0], pe[i + 1][1], z), (pe[i][0], pe[i][1], z), cor)
        k.quad((p[0], p[1], z), (q[0], q[1], z), (q[0], q[1], z + sai), (p[0], p[1], z + sai), cor)
    if pontas:
        for i, s in ((0, 1), (len(caminho) - 1, -1)):
            p, q = caminho[i], fora[i]
            v = [(p[0], p[1], z), (p[0], p[1], z + sai), (q[0], q[1], z + sai), (q[0], q[1], z)]
            k.quad(*(v if s > 0 else v[::-1]), escuro)


def caminho_vao(f, n=None):
    w, lo, hi, s = f['w'], f['lo'], f['hi'], flecha(f)
    if s <= 0: return [(-w / 2, lo), (-w / 2, hi), (w / 2, hi), (w / 2, lo)]
    curva = curva_arco(arcos[f['tipo']], w, s, n or passos_arco(w))
    return [(-w / 2, lo)] + [(x, hi - s + y) for x, y in curva] + [(w / 2, lo)]


def passos_arco(w): return 5 if w < 1.35 else 6 if w < 2.6 else 8 if w < 5 else 10


def moldura_de(e):
    if e['base'].startswith('Plank'): return 'WoodLight'
    pedra_ = e['moldura'].startswith(('CastleStone', 'StoneBlock', 'StoneDust', 'Sandstone'))
    return 'WoodDark' if pedra_ and e['base'].startswith(('Plaster', 'Plank', 'Wood', 'Timber', 'Adobe')) else e['moldura']


def vao_de(e): return e['base'] if e['base'].startswith('Plaster') else e['vao']


def timpanos(b, f, t, ef, ed, solido, lados):
    w, hi, s = f['w'], f['hi'], flecha(f)
    curva = [(x, hi - s + y) for x, y in curva_arco(arcos[f['tipo']], w, s, passos_arco(w))]
    n, m, k = len(curva) // 2, t / 2, b.k
    for i in range(len(curva) - 1):
        p, q = curva[i], curva[i + 1]
        x = -w / 2 if i < n else w / 2
        c = (x + math.copysign(0.004, x), hi + 0.004)
        if 'f' in lados: k.tri((*c, m), (p[0], p[1], m), (q[0], q[1], m), ef['base'])
        if 'd' in lados: k.tri((*c, -m), (q[0], q[1], -m), (p[0], p[1], -m), ed['base'])
        k.quad((p[0], p[1], m), (p[0], p[1], -m), (q[0], q[1], -m), (q[0], q[1], m), vao_de(ef))
    if solido:
        for x, pontos in ((-w / 2, curva[:n + 1]), (w / 2, curva[n:])):
            meio = pontos[len(pontos) // 2]
            for a, c in ((pontos[0], meio), (meio, pontos[-1])):
                if abs((a[0] - x) * (c[1] - hi) - (c[0] - x) * (a[1] - hi)) > 0.004: b.casco([(q[0], q[1], z) for q in ((x, hi), a, c) for z in (-m, m)])


def ombreiras(k, f, z, larg, sai, cor, rng, base=True):
    w, lo, s = f['w'], f['lo'], flecha(f)
    mola = f['hi'] - s
    n = max(2, round((mola - lo) / 0.62))
    h = (mola - lo) / n
    for lado in (-1, 1):
        for j in range(n):
            l = larg * (1.55 if j % 2 else 1.0)
            x0, x1 = sorted((lado * w / 2, lado * (w / 2 + l)))
            pedra(k, [(x0, lo + j * h + 0.012), (x1, lo + j * h + 0.012), (x1, lo + (j + 1) * h - 0.012), (x0, lo + (j + 1) * h - 0.012)], z, sai * (1.0 if j % 2 else 1.25), 0.03, cor if (j + (lado > 0)) % 2 else rng.choice((cor, 'CastleStone' if cor != 'CastleStone' else 'StoneDust')))


def aduelas(k, f, z, larg, sai, cor, rng, chave='AgedGold'):
    w, s = f['w'], flecha(f)
    mola = f['hi'] - s
    n = max(5, round((w + s * 1.4) / 0.62)) | 1
    fino = curva_arco(arcos[f['tipo']], w, s, 24)
    comp = [0.0]
    for p, q in zip(fino, fino[1:]): comp.append(comp[-1] + math.dist(p, q))
    em = lambda d: next((Vector(fino[i]).lerp(Vector(fino[i + 1]), (d - comp[i]) / max(1e-6, comp[i + 1] - comp[i])) for i in range(len(fino) - 1) if comp[i + 1] >= d - 1e-6), Vector(fino[-1]))
    centro = Vector((0, -w * 0.12))
    for i in range(n):
        a, c = em(comp[-1] * i / n), em(comp[-1] * (i + 1) / n)
        meio = i == n // 2
        g = (c - a).normalized() * 0.01
        a, c = a + g, c - g
        l = larg * (1.42 if meio else 1.0 if i % 2 else 1.16)
        fa, fc = (a - centro).normalized(), (c - centro).normalized()
        pts = [a, c, c + fc * l, a + fa * l]
        pedra(k, [(p.x, p.y + mola) for p in pts], z, sai * (1.7 if meio else 1.0 if i % 2 else 1.2), 0.03, chave if meio and chave else cor if i % 2 else ('CastleStone' if cor != 'CastleStone' else 'StoneDust'))


def soleira(k, f, z, sai, cor, alto=0.16, extra=0.18):
    w, lo = f['w'], f['lo']
    k.tijolo(-w / 2 - extra, lo - alto, z - 0.02, w / 2 + extra, lo + 0.006, z + sai, cor, sem='t')


def barras(k, f, t, cor='MetalDark', passo=0.2, z=0.0, horizontais=True, grosso=0.02, finas=False):
    w, lo, hi, s = f['w'], f['lo'], f['hi'], flecha(f)
    curva = curva_arco(arcos[f['tipo']], w, s, 8) if s > 0 else None

    def alto(x):
        if not curva: return hi
        for (a, y), (c, yy) in zip(curva, curva[1:]):
            if a - 1e-6 <= x <= c + 1e-6: return hi - s + y + (yy - y) * (x - a) / max(1e-6, c - a)
        return hi - s

    def barra(x0, y0, x1, y1, g):
        if finas:
            k.quad((x0, y0, z + g), (x1, y0, z + g), (x1, y1, z + g), (x0, y1, z + g), cor)
            k.quad((x0, y0, z - g - 0.05), (x0, y1, z - g - 0.05), (x1, y1, z - g - 0.05), (x1, y0, z - g - 0.05), cor)
        else: k.tijolo(x0, y0, z - g, x1, y1, z + g, cor, sem='bc' if y1 - y0 > x1 - x0 else 'ed')
    n = max(1, round(w / passo))
    for i in range(1, n):
        x = -w / 2 + w * i / n
        barra(x - grosso, lo, x + grosso, alto(x), grosso)
    if horizontais:
        m = max(1, round((hi - s - lo) / (0.95 if finas else 0.75)))
        for j in range(1, m + 1):
            y = lo + (hi - s - lo) * j / m
            barra(-w / 2, y - grosso, w / 2, y + grosso, grosso * 1.7)


def vidro_de(b, f, z, cor_fora, cor_dentro, falta=0.0, rng=None, em='g', dentro_em='g'):
    caminho = caminho_vao(f)
    w, lo, hi, s = f['w'], f['lo'], f['hi'], flecha(f)
    if falta <= 0:
        getattr(b, em).pol([(x, y, z) for x, y in reversed(caminho)], cor_fora) if cor_fora else None
        getattr(b, dentro_em).pol([(x, y, z - 0.03) for x, y in caminho], cor_dentro) if cor_dentro else None
        return
    nx, ny = max(2, round(w / 0.45)), max(2, round((hi - s - lo) / 0.5))
    for i in range(nx):
        for j in range(ny):
            if rng.random() < falta: continue
            x0, x1, y0, y1 = -w / 2 + w * i / nx, -w / 2 + w * (i + 1) / nx, lo + (hi - s - lo) * j / ny, lo + (hi - s - lo) * (j + 1) / ny
            pts = [(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)]
            if rng.random() < 0.4: pts = [pts[q] for q in rng.choice(((0, 1, 2), (0, 1, 3), (1, 2, 3)))]
            b.v.pol(pts, 'Glass')
            b.v.pol(pts[::-1], 'Glass')


def batentes(k, w, lo, hi, z, lado, cor, larg=0.075, fundo=0.035):
    z0, z1 = sorted((z + lado * 0.057, z + lado * (0.057 + fundo)))
    k.tijolo(-w / 2, lo, z0, -w / 2 + larg, hi, z1, cor, sem='b')
    k.tijolo(w / 2 - larg, lo, z0, w / 2, hi, z1, cor, sem='b')
    k.tijolo(-w / 2 + larg, hi - larg, z0, w / 2 - larg, hi, z1, cor)


def vitral(b, f, z, rng, cores=('LumeBlue', 'LumeBlueDeep', 'VeilBlue', 'LumeCyan', 'LumeViolet'), chumbo='CastleRoofDark'):
    w, lo, hi, s = f['w'], f['lo'], f['hi'], flecha(f)
    mola = hi - s
    curva = [(x, mola + y) for x, y in curva_arco('ogiva', w, s, 6)]
    colunas = max(2, round(w / 0.85))
    altura = lambda x: next((y + (yy - y) * (x - a) / max(1e-6, c - a) for (a, y), (c, yy) in zip(curva, curva[1:]) if a - 1e-6 <= x <= c + 1e-6), mola)
    for i in range(colunas):
        x0, x1 = -w / 2 + w * i / colunas, -w / 2 + w * (i + 1) / colunas
        xm = (x0 + x1) / 2
        limite = min(altura(x0), altura(x1))
        n = max(2, round((limite - lo) / (w / colunas * 1.5)))
        h = (limite - lo) / n
        for j in range(n):
            y0, y1 = lo + j * h, lo + (j + 1) * h
            ym = (y0 + y1) / 2
            c0, c1 = cores[(i + j) % len(cores)], cores[(i * 2 + j + 2) % len(cores)]
            for zz, vira in ((z, False),):
                losango = [(xm, y0, zz), (x1, ym, zz), (xm, y1, zz), (x0, ym, zz)]
                b.vt.pol(losango[::-1] if vira else losango, c0)
                for q in ([(x0, y0, zz), (xm, y0, zz), (x0, ym, zz)], [(xm, y0, zz), (x1, y0, zz), (x1, ym, zz)], [(x1, ym, zz), (x1, y1, zz), (xm, y1, zz)], [(xm, y1, zz), (x0, y1, zz), (x0, ym, zz)]): b.vt.pol(q[::-1] if vira else q, c1)
        topo = sorted({x0, x1, xm} | {x for x, y in curva if x0 < x < x1})
        if max(altura(x) for x in topo) - limite > 0.03:
            pts = [(x0, limite), (x1, limite)] + [(x, altura(x)) for x in reversed(topo)]
            limpo = [p for q, p in enumerate(pts) if q == 0 or math.dist(p, pts[q - 1]) > 0.02]
            if len(limpo) > 2 and math.dist(limpo[0], limpo[-1]) < 0.02: limpo.pop()
            if len(limpo) > 2:
                b.vt.pol([(x, y, z) for x, y in limpo], cores[(i + n) % len(cores)])
        if i > 0: b.k.tijolo(x0 - 0.045, lo, z - 0.07, x0 + 0.045, altura(x0), z + 0.07, chumbo, sem='bc')
    m = max(1, round((mola - lo) / 2.4))
    for j in range(1, m + 1): b.k.tijolo(-w / 2, lo + (mola - lo) * j / m - 0.035, z - 0.055, w / 2, lo + (mola - lo) * j / m + 0.035, z + 0.055, chumbo, sem='ed')


def rosacea(b, f, t, ef, ed, solido, lados):
    r, m, k, n = f['w'] / 2, t / 2, b.k, 16
    cy = f['lo'] + r
    p = lambda i, q=1.0: (math.sin(math.tau * i / n) * r * q, cy + math.cos(math.tau * i / n) * r * q)
    for i in range(n):
        a, c = p(i), p(i + 1)
        meio = math.tau * (i + 0.5) / n
        x, y = r * (1 if math.sin(meio) > 0 else -1), cy + r * (1 if math.cos(meio) > 0 else -1)
        if 'f' in lados: k.tri((x, y, m), (a[0], a[1], m), (c[0], c[1], m), ef['base'])
        if 'd' in lados: k.tri((x, y, -m), (c[0], c[1], -m), (a[0], a[1], -m), ed['base'])
        k.quad((c[0], c[1], m), (a[0], a[1], m), (a[0], a[1], -m), (c[0], c[1], -m), ef['vao'])
    cores = f.get('cores', ('LumeBlue', 'VeilBlue', 'LumeBlueDeep', 'LumeViolet'))
    pedra_, petalas = f.get('cor', ef['moldura']), f.get('petalas', 8)
    for z, vira in ((0.04, 1), (-0.04, -1)):
        poe = lambda pts, cor: b.vt.pol([(u, v, 0.0) for u, v in pts][::vira], cor) if vira > 0 else None
        raio = lambda a, q: (math.sin(a) * r * q, cy + math.cos(a) * r * q)
        for i in range(petalas):
            a0, a1 = math.tau * i / petalas, math.tau * (i + 1) / petalas
            am = (a0 + a1) / 2
            poe([raio(a1, 0.3), raio(a0, 0.3), raio(a0, 0.62), raio(am, 0.72), raio(a1, 0.62)][::-1], cores[i % 2])
            poe([raio(a0, 0.62), raio(a0 - (a1 - a0) / 2, 0.72)] + [raio(a0 + (a1 - a0) * q / 4, 1.0) for q in (-2, -1, 0, 1, 2)] + [raio(a0 + (a1 - a0) / 2, 0.72)], cores[2 + i % 2])
        poe([raio(math.tau * i / 12, 0.24) for i in range(12)], 'TorchGlow')
    for i in range(petalas):
        a = math.tau * i / petalas
        d = Vector((math.sin(a), math.cos(a)))
        o = Vector((-d.y, d.x)) * (0.05 + 0.025 * r)
        q0, q1 = Vector((0, cy)) + d * r * 0.24, Vector((0, cy)) + d * r
        for z, vira in ((0.12, 1), (-0.12, -1)): k.pol([(v.x, v.y, z) for v in (q0 + o, q0 - o, q1 - o, q1 + o)][::-vira], pedra_)
        for s in (1, -1): k.quad(*[(v.x, v.y, zz) for v, zz in ((q0 + o * s, 0.12 * s), (q1 + o * s, 0.12 * s), (q1 + o * s, -0.12 * s), (q0 + o * s, -0.12 * s))][::-1], pedra_)
    for q, larg in ((0.24, 0.05 + 0.03 * r), (0.67, 0.04 + 0.02 * r)):
        for i in range(16):
            a, c = [Vector((math.sin(math.tau * j / 16), math.cos(math.tau * j / 16))) for j in (i, i + 1)]
            for z, vira in ((0.11, 1), (-0.11, -1)): k.pol([(v.x, cy + v.y, z) for v in (a * (r * q - larg), a * (r * q + larg), c * (r * q + larg), c * (r * q - larg))][::vira], pedra_)
    for volta, letra, c, larg, sai in ((0, 'f', f.get('cor', ef['moldura']), 0.42, 0.16), (180, 'd', ed['moldura'], 0.3, 0.08)):
        if letra not in lados: continue
        with b.frame(0, 0, 0, volta):
            for i in range(24):
                a, c2 = [Vector((math.sin(math.tau * j / 24), math.cos(math.tau * j / 24))) for j in (i, i + 0.97)]
                pts = [(v.x, cy + v.y) for v in (a * r, a * (r + larg), c2 * (r + larg), c2 * r)]
                pedra(b.d, pts[::-1], m, sai * (1.25 if i % 2 else 1.0), 0.03, c if i % 2 else 'CastleStone')
    if solido:
        b.solido(-r, cy - r, -0.08, r, cy + r, 0.08)


def vigia(b, f, t, ef, ed, solido):
    w, lo, hi, m, n = f['w'], f['lo'], f['hi'], t / 2, 10
    y, meia, r = (lo + hi) / 2, w / 2, w * 0.39
    voltas = [math.tau * (i + 0.5) / n for i in range(n + 1)]
    roda_ = lambda raio, z: [(math.sin(a) * raio, y + math.cos(a) * raio, z) for a in voltas]
    quina = lambda a: (lambda k: (math.sin(a) * k, y + math.cos(a) * k))(meia / max(abs(math.sin(a)), abs(math.cos(a))))
    for lado, e, c in ((1, ef, f.get('cor', moldura_de(ef))), (-1, ed, f.get('cor_dentro', 'BrassDark'))):
        for a, d in zip(voltas, voltas[1:]):
            p, q = quina(a), quina(d)
            meio = [(math.copysign(meia, math.sin((a + d) / 2)), y + math.copysign(meia, math.cos((a + d) / 2)))] if abs(p[0] - q[0]) > 1e-6 and abs(p[1] - q[1]) > 1e-6 else []
            pol = [(math.sin(a) * r, y + math.cos(a) * r), p, *meio, q, (math.sin(d) * r, y + math.cos(d) * r)]
            b.k.pol([(u, v, lado * (m - 0.004)) for u, v in (pol[::-1] if lado > 0 else pol)], e['base'])
        for r0, z0, r1, z1 in ((r + 0.11, m - 0.02, r + 0.08, m + 0.055), (r + 0.08, m + 0.055, r, m + 0.04)):
            for p, q, u, v in zip(roda_(r0, lado * z0), roda_(r0, lado * z0)[1:], roda_(r1, lado * z1)[1:], roda_(r1, lado * z1)): b.d.quad(*((q, p, v, u) if lado > 0 else (p, q, u, v)), c)
    for p, q, u, v in zip(roda_(r, -m), roda_(r, -m)[1:], roda_(r, m)[1:], roda_(r, m)): b.k.quad(p, q, u, v, 'SteelGrayDark')
    b.v.pol([(u, v, 0.0) for u, v, _ in roda_(r, 0)[:n]], 'Glass')
    if solido: b.solido(-meia, lo, -m, meia, hi, m)


def janela_navio(b, f, t, ef, ed, solido, r=0.2, n=2):
    w, lo, hi, m = f['w'] / 2, f['lo'], f['hi'], t / 2
    cantos_ = [((sx * (w - r), sy), sx, s) for sx, sy, s in ((1, hi - r, 1), (1, lo + r, -1), (-1, lo + r, -1), (-1, hi - r, 1))]
    arco = lambda c, sx, s, raio: [(c[0] + sx * math.sin(a) * raio, c[1] + s * math.cos(a) * raio) for a in [math.pi / 2 * i / n for i in range(n + 1)]]
    volta = lambda e: [p for c, sx, s in cantos_ for p in (arco(c, sx, s, r + e) if sx * s > 0 else arco(c, sx, s, r + e)[::-1])]
    dentro, fora = volta(0.0), volta(0.09)
    for lado, e, c in ((1, ef, f.get('cor', moldura_de(ef))), (-1, ed, f.get('cor_dentro', 'SteelGrayLight'))):
        base = f.get('chapa', e['base']) if lado > 0 else f.get('chapa_dentro', e['base'])
        for p, sx, s in cantos_:
            q = arco(p, sx, s, r)
            for u, v in zip(q, q[1:]):
                pts = [(sx * w, p[1] + s * r, lado * (m - 0.004)), (*v, lado * (m - 0.004)), (*u, lado * (m - 0.004))]
                b.k.pol(pts if (sx * s > 0) == (lado > 0) else pts[::-1], base)
                f_ = [(*u, -m), (*v, -m), (*v, m), (*u, m)]
                if lado > 0: b.k.pol(f_ if sx * s > 0 else f_[::-1], 'SteelGrayDark')
        k = len(dentro)
        for i in range(k):
            a, d, g, h = dentro[i], dentro[(i + 1) % k], fora[(i + 1) % k], fora[i]
            topo = [(q[0], q[1], lado * (m + 0.035)) for q in (a, d, g, h)]
            lados = [(h[0], h[1], lado * (m + 0.035)), (g[0], g[1], lado * (m + 0.035)), (g[0], g[1], lado * m), (h[0], h[1], lado * m)]
            for q in (topo, lados): b.d.pol(q if lado > 0 else q[::-1], c)
    b.v.pol([(x, y, 0.0) for x, y in dentro], 'Glass')
    if solido: b.solido(-w, lo, -0.06, w, hi, 0.06)


def acaba(b, f, t, ef, ed, rng, solido, lados):
    tipo, w, lo, hi, m = f['tipo'], f['w'], f['lo'], f['hi'], t / 2
    if tipo == 'janela_navio':
        with b.frame(f['c'], 0, 0): janela_navio(b, f, t, ef, ed, solido)
        return
    if tipo in ('vigia', 'janela_vigia'):
        with b.frame(f['c'], 0, 0): vigia(b, f, t, ef, ed, solido)
        return
    if tipo == 'rosacea':
        with b.frame(f['c'], 0, 0): rosacea(b, f, t, ef, ed, solido, lados)
        return
    grande = tipo in ('portal', 'portao')
    cor = f.get('cor', moldura_de(ef))
    dentro_cor = f.get('cor_dentro', moldura_de(ed))
    with b.frame(f['c'], 0, 0):
        if tipo in arcos and flecha(f) > 0.01: timpanos(b, f, t, ef, ed, solido, lados)
        if tipo == 'vao': return
        for volta, letra, c, e in ((0, 'f', cor, ef), (180, 'd', dentro_cor, ed)):
            if letra not in lados: continue
            ornado = f.get('ornado', not e.get('desenho') or bool(e.get('quina'))) and not c.startswith(('Wood', 'Plank', 'Roof', 'Steel', 'Metal'))
            with b.frame(0, 0, 0, volta):
                if tipo in ('porta', 'arco', 'ogiva', 'portal', 'portao'):
                    larg = f.get('larg', 0.46 if grande else 0.24)
                    sai = 0.13 if grande else 0.07
                    if not ornado or letra == 'd' and not grande: aro_faixa(b.d, caminho_vao(f), m, larg * 0.75, 0.05, c)
                    else:
                        ombreiras(b.d, f, m, larg, sai, c, rng)
                        if tipo in arcos: aduelas(b.d, f, m, larg * 1.15, sai, c, rng, f.get('chave', 'AgedGold' if grande else None))
                        else:
                            pedra(b.d, [(-w / 2 - larg * 1.5, hi + 0.01), (w / 2 + larg * 1.5, hi + 0.01), (w / 2 + larg * 1.5, hi + 0.36), (-w / 2 - larg * 1.5, hi + 0.36)], m, sai * 1.3, 0.04, c)
                            if f.get('timpano'):
                                q = dict(tipo='ogiva', w=w + larg * 2, lo=hi, hi=hi + 0.36 + w * 0.62, flecha=w * 0.62)
                                aduelas(b.d, q, m, larg * 0.8, sai, c, rng, 'AgedGold')
                        if grande:
                            q = dict(f, w=w + larg * 2.3, hi=hi + larg * 1.3)
                            aro_faixa(b.d, caminho_vao(q, 6), m, 0.16, sai * 1.6, 'CastleStoneDark' if c != 'CastleStoneDark' else 'CastleStone')
                elif tipo in ('janela', 'janela_arco', 'janela_reta', 'vazia', 'quebrada', 'vitral'):
                    larg = f.get('larg', min(0.24, 0.1 + w * 0.09))
                    aro_faixa(b.d, caminho_vao(f), m, larg, 0.07 if letra == 'f' else 0.045, c)
                    soleira(b.d, f, m, 0.17 if letra == 'f' else 0.08, c, 0.14, larg + 0.05)
                elif tipo in ('seteira', 'grade'):
                    aro_faixa(b.d, caminho_vao(f), m, 0.13 if tipo == 'seteira' else 0.16, 0.05, c)
        if tipo in ('janela', 'janela_arco', 'janela_reta'):
            aceso = f.get('aceso', True)
            if 'd' in lados and not f.get('cego'): b.v.pol([(x, y, 0.015) for x, y in reversed(caminho_vao(f))], 'Glass')
            else:
                vidro_de(b, f, 0.03, f.get('vidro', rng.choice(quentes)) if aceso else None, f.get('vidro_dentro', 'LumeBlueDeep' if aceso else None), dentro_em=f.get('dentro_em', 'g'))
                if not aceso:
                    for k, ordem in ((b.k, 1), (b.k, -1)): k.pol([(x, y, 0.02 * ordem) for x, y in caminho_vao(f)[::-ordem]], f.get('escuro', 'CastleRoofDark'))
            barras(b.d, f, t, 'MetalDark', max(0.3, w / 4), 0.03, True, 0.018, True)
            if w > 0.95: b.d.tijolo(-0.05, lo, -0.075, 0.05, hi - 0.02, 0.1, cor, sem='bc')
        elif tipo == 'quebrada':
            vidro_de(b, f, 0.02, None, None, f.get('falta', 0.55), rng)
            barras(b.d, f, t, 'MetalDark', max(0.3, w / 3), 0.02, True, 0.018, True)
        elif tipo == 'vitral': vitral(b, f, 0.0, rng, f.get('cores', ('LumeBlue', 'LumeBlueDeep', 'VeilBlue', 'LumeCyan', 'LumeViolet')))
        elif tipo == 'grade': barras(b.d, f, t, 'MetalDark', 0.17, 0, True, 0.022)
        elif tipo == 'vazia' and w > 1.1 and f.get('coluna', True): b.k.tijolo(-0.07, lo, -0.1, 0.07, hi - 0.03, 0.1, cor, sem='bc')
        if solido and tipo in ('janela', 'janela_arco', 'janela_reta', 'quebrada', 'vitral', 'grade', 'seteira') and not f.get('passa'): b.solido(-w / 2, lo, -0.06, w / 2, hi, 0.06)
        if f.get('folha'):
            tipo_folha = 'madeira' if f['folha'] is True else f['folha']
            b.marca('folha', tipo_folha, 0, lo + 0.012, f.get('folha_z', 0.0), f.get('folha_yaw', 0), w - 0.06, hi - lo - 0.05)
            topo = hi if tipo not in arcos else lo + min(hi - lo - 0.05, hi - flecha(f) - lo) + 0.01
            batentes(b.d, w, lo, topo, f.get('folha_z', 0.0), -1 if abs(f.get('folha_yaw', 0)) > 90 else 1, 'MetalDark' if tipo_folha in ('ferro', 'metal', 'limpa') else tipo_folha if tipo_folha[0].isupper() else 'WoodDark')
