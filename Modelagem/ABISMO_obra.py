from ABISMO_vaos import *

estilos['ardosia'] = dict(base='CastleRoof', tons=('CastleRoof', 'RoofSlateDark', 'CastleRoofDark', 'CastleRoof', 'RoofSlateDark'), raros=('BossReserved05', 'RoofSlate'), topo='CastleRoofDark', moldura='CastleRoofDark', vao='WoodDark', fiada=0.72, pedra=(0.9, 2.1), tinta=0.34, relevo=0.32, alto=0.05)
estilos['ardosia_escura'] = dict(estilos['ardosia'], base='CastleRoofDark', tons=('CastleRoofDark', 'RoofSlateDark', 'SlateDark'), raros=('CastleRoof', 'CavernMossDark'))
estilos['telha'] = dict(estilos['ardosia'], base='RoofTileDark', tons=('RoofTile', 'RoofTileDark', 'TimberRed'), raros=('RoofShingle', 'TimberRedDark'), topo='TimberRedDark')
estilos['telha_barro'] = dict(estilos['telha'], tons=('RoofTile', 'RoofTileDark', 'RoofTile'), raros=('RoofRed',), topo='RoofTileDark', cume='RoofTileDark')
estilos['palha'] = dict(estilos['ardosia'], base='HayDark', tons=('Hay', 'HayDark', 'DryBush'), raros=('KhakiDark',), topo='DryBush', fiada=0.9, pedra=(1.1, 2.4))
estilos['telha_madeira'] = dict(estilos['ardosia'], base='RoofShingleDark', tons=('RoofShingle', 'RoofShingleDark', 'WoodDark'), raros=('CavernMossDark', 'DeadWood'), topo='WoodDark')
estilos['forro'] = dict(estilos['tabua'], tinta=0.3, relevo=0.0)


def lados_de(r): return max(8, 4 * round(math.tau * r / 2.1 / 4))


def ponto_em(x, z, ang, r): return (x + math.sin(math.radians(ang)) * r, z + math.cos(math.radians(ang)) * r)


def ameias(b, pts, y, fora=0.0, t=0.5, h=1.05, alto=0.95, merlao=1.25, vao=0.8, cor='CastleStone', topo='CastleStoneLight', fechado=True, solido=True, falhas=0.0, seed=1, friso=True):
    rng = random.Random(seed)
    pts = horario(pts) if fechado else list(pts)
    eixo = desloca(pts, fora) if fechado else abre_fita(pts, fora)
    dentro, borda = (desloca(pts, fora - t / 2), desloca(pts, fora + t / 2)) if fechado else (abre_fita(pts, fora - t / 2), abre_fita(pts, fora + t / 2))
    n = len(pts)
    for i in range(n if fechado else n - 1):
        j = (i + 1) % n
        a, c, d, e = borda[i], borda[j], dentro[j], dentro[i]
        k = b.k
        k.quad((a[0], y, a[1]), (c[0], y, c[1]), (c[0], y + h, c[1]), (a[0], y + h, a[1]), cor)
        k.quad((d[0], y, d[1]), (e[0], y, e[1]), (e[0], y + h, e[1]), (d[0], y + h, d[1]), cor)
        k.quad((a[0], y + h, a[1]), (c[0], y + h, c[1]), (d[0], y + h, d[1]), (e[0], y + h, e[1]), topo)
        if not fechado:
            if i == 0: k.quad((e[0], y, e[1]), (a[0], y, a[1]), (a[0], y + h, a[1]), (e[0], y + h, e[1]), cor)
            if i == n - 2: k.quad((c[0], y, c[1]), (d[0], y, d[1]), (d[0], y + h, d[1]), (c[0], y + h, c[1]), cor)
        if solido: b.casco([(p[0], yy, p[1]) for p in (a, c, d, e) for yy in (y, y + h)])
        L = math.dist(a, c)
        m = max(1, round((L + vao * 0.4) / (merlao + vao)))
        passo = L / m
        larg = passo - vao if passo - vao > 0.35 else passo * 0.6
        with b.frame(eixo[i][0], y + h, eixo[i][1], vento(eixo[i], eixo[j])):
            Lc = math.dist(eixo[i], eixo[j])
            for q in range(m):
                if rng.random() < falhas: continue
                u = Lc * (q + 0.5) / m
                quebra = rng.random() < falhas * 0.8
                a2 = alto * (rng.uniform(0.35, 0.75) if quebra else 1.0)
                k.tijolo(u - larg / 2, 0, -t / 2, u + larg / 2, a2, t / 2, cor, sem='b' if quebra else 'bc', topo=topo)
                if solido: b.solido(u - larg / 2, 0, -t / 2, u + larg / 2, a2, t / 2)
                if not quebra:
                    v = 0.08
                    o = [(u - larg / 2 - v, a2, -t / 2 - v), (u - larg / 2 - v, a2, t / 2 + v), (u + larg / 2 + v, a2, t / 2 + v), (u + larg / 2 + v, a2, -t / 2 - v)]
                    c0, c1 = (u - larg * 0.25, a2 + 0.26, 0), (u + larg * 0.25, a2 + 0.26, 0)
                    b.d.quad(o[1], o[2], c1, c0, topo)
                    b.d.quad(o[3], o[0], c0, c1, topo)
                    b.d.tri(o[0], o[1], c0, topo)
                    b.d.quad(o[0], o[3], o[2], o[1], tom(topo))
                    b.d.tri(o[2], o[3], c1, topo)
    if friso: fita(b, pts, y - 0.02, 0.2, 0.09, topo, fechado, 'd', desl=fora + t / 2)


def matacaes(b, pts, y, sai=0.55, alto=0.95, passo=0.95, larg=0.36, cor='CastleStoneLight', fechado=True, camada='d', base='CastleStone'):
    pts = horario(pts) if fechado else list(pts)
    k = getattr(b, camada)
    n = len(pts)
    for i in range(n if fechado else n - 1):
        a, c = pts[i], pts[(i + 1) % n]
        L = math.dist(a, c)
        m = max(1, round(L / passo))
        with b.frame(a[0], y, a[1], vento(a, c)):
            for q in range(m):
                u = L * (q + 0.5) / m
                p = [(-0.02, -alto), (sai * 0.36, -alto * 0.72), (sai * 0.78, -alto * 0.4), (sai, 0.0), (-0.02, 0.0)]
                x0, x1 = u - larg / 2, u + larg / 2
                for (z0, y0), (z1, y1) in zip(p[:-2], p[1:-1]): k.quad((x0, y0, z0), (x1, y0, z0), (x1, y1, z1), (x0, y1, z1), cor)
                k.pol([(x0, yy, zz) for zz, yy in p], cor)
                k.pol([(x1, yy, zz) for zz, yy in reversed(p)], cor)
    fita(b, pts, y - 0.01, 0.21, sai + 0.05, base, fechado, 'k', baixo=tom(base), costas=True)


def agua(b, p0, p1, p2, p3, e='ardosia', t=0.16, forro='forro', solido=True, seed=1, fiada=None, detalhe=True, beira=True):
    with de_telhado(b): agua_(b, p0, p1, p2, p3, e, t, forro, solido, seed, fiada, detalhe, beira)


def agua_(b, p0, p1, p2, p3, e='ardosia', t=0.16, forro='forro', solido=True, seed=1, fiada=None, detalhe=True, beira=True):
    e = estilo(e)
    rng = random.Random(seed)
    p = [Vector(q) for q in (p0, p1, p2, p3)]
    fora = (p[1] - p[0]).cross(p[3] - p[0] if (p[3] - p[0]).length > 1e-4 else p[2] - p[0]).normalized()
    k = b.k
    tri = (p[2] - p[3]).length < 0.02
    aguas_feitas.append([b.mat @ q for q in (p[:3] if tri else p)])
    telha_da_agua[id(aguas_feitas[-1])] = e['base']
    if tri: k.tri(p[0], p[1], p[2], e['base'])
    else: k.quad(*p, e['base'])
    if forro:
        d = [q - fora * t for q in p]
        cor = estilo(forro)['base']
        if tri: k.tri(d[1], d[0], d[2], cor)
        else: k.quad(d[1], d[0], d[3], d[2], cor)
        if beira: k.quad(d[0], d[1], p[1], p[0], e['topo'])
        for a, c in ((p[3], p[0]), (p[1], p[2])): k.quad(a - fora * t, c - fora * t, c, a, e['topo'])
    if solido: b.casco([q - fora * s for q in p for s in (0, max(t, 0.14))])
    if not detalhe: return
    if e.get('cobre'): return e['cobre'](b, p, fora, e, rng)
    L, H = (p[1] - p[0]).length, ((p[3] + p[2]) / 2 - (p[0] + p[1]) / 2).length
    m = max(1, round(H / (fiada or e['fiada'])))
    ponto = lambda uu, vv, z: p[0].lerp(p[1], uu).lerp(p[3].lerp(p[2], uu), vv) + fora * z
    for r in range(m):
        v0, v1 = r / m, (r + 1) / m
        larg = (ponto(1, (v0 + v1) / 2, 0) - ponto(0, (v0 + v1) / 2, 0)).length
        if larg < 0.25: continue
        u = -rng.random() * 0.5 / larg
        while u < 0.985:
            w = rng.uniform(*e['pedra']) / larg
            u0, u1 = max(0.0, u), min(1.0, u + w)
            if 1 - u1 < 0.25 / larg: u1 = 1.0
            u = 2.0 if u1 == 1.0 else u + w
            if (u1 - u0) * larg < 0.12: continue
            sorte = rng.random()
            if sorte > e['tinta'] + e['relevo']: continue
            cor = rng.choice(e['raros']) if rng.random() < 0.12 else rng.choice(e['tons'])
            z = max(0.018, e['alto'] * rng.uniform(0.7, 1.4)) if sorte < e['relevo'] else 0.018
            a, c, d, f = ponto(u0, v0, z), ponto(u1, v0, z), ponto(u1, v1, 0.012), ponto(u0, v1, 0.012)
            b.d.quad(a, c, d, f, cor)
            if z > 0.03 or r == 0: b.d.quad(ponto(u0, v0, 0), ponto(u1, v0, 0), c, a, tom(cor) if cor in sombras else 'CastleRoofDark')


def remate(b, x, y, z, h=1.6, cor='AgedGold', bandeira=None, seed=1, yaw=0):
    with de_telhado(b): remate_(b, x, y, z, h, cor, bandeira, seed, yaw)


def remate_(b, x, y, z, h=1.6, cor='AgedGold', bandeira=None, seed=1, yaw=0):
    with b.frame(x, y, z, yaw):
        b.k.tube((0, -0.3, 0), (0, h, 0), 0.055, 0.02, 5, cor, (False, False))
        b.d.blob((0, h * 0.3, 0), (0.2, 0.17, 0.2), cor, 0, smooth=True)
        b.d.blob((0, h * 0.58, 0), 0.1, cor, 0, smooth=True)
        b.d.tube((0, -0.12, 0), (0, 0.08, 0), 0.26, 0.12, 8, tom(cor))
        if bandeira:
            for s in (1, -1):
                pts = [(0.0, h * 0.98, 0), (0.0, h * 0.98 - 0.5, 0), (0.75, h * 0.98 - 0.3, 0.09), (1.45, h * 0.98 - 0.22, -0.04)]
                b.k.pol([pts[0], pts[1], pts[2], pts[3]][::s], bandeira)


def cone(b, x, y, z, r, h, n=None, e='ardosia', beiral=0.35, barriga=0.12, seed=1, ponta=True, bandeira=None, solido=True, giro=0.0, camadas=None):
    with de_telhado(b): cone_(b, x, y, z, r, h, n, e, beiral, barriga, seed, ponta, bandeira, solido, giro, camadas)


def cone_(b, x, y, z, r, h, n=None, e='ardosia', beiral=0.35, barriga=0.12, seed=1, ponta=True, bandeira=None, solido=True, giro=0.0, camadas=None):
    n = n or lados_de(r)
    e = estilo(e)
    rng = random.Random(seed)
    re = r + beiral
    perfil = [(re, y - 0.12), (r * 0.9, y + h * barriga), (r * 0.48, y + h * 0.52), (0.05, y + h)]
    anel = lambda raio, yy: [(x + math.sin(math.radians(giro) + math.tau * (i + 0.5) / n) * raio, yy, z + math.cos(math.radians(giro) + math.tau * (i + 0.5) / n) * raio) for i in range(n)]
    linhas = [anel(*q) for q in perfil]
    k = b.k
    for a, c in zip(linhas, linhas[1:]):
        for i in range(n): k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], e['base'])
        aguas_feitas.extend([b.mat @ Vector(q) for q in (a[i], a[(i + 1) % n], c[(i + 1) % n], c[i])] for i in range(n))
    miolo = anel(max(0.2, r - 0.5), y - 0.1)
    for i in range(n): k.tri(miolo[(i + 1) % n], miolo[i], (x, y + h * 0.5, z), 'WoodDark')
    for i in range(n): k.quad(linhas[0][(i + 1) % n], linhas[0][i], miolo[i], miolo[(i + 1) % n], 'WoodDark')
    if solido:
        b.casco([Vector(p) for q in (linhas[0], linhas[1]) for p in q])
        b.casco([Vector(p) for q in (linhas[1], linhas[3]) for p in q])
    comp = [0.0]
    for (r0, y0), (r1, y1) in zip(perfil, perfil[1:]): comp.append(comp[-1] + math.hypot(r1 - r0, y1 - y0))
    m = max(3, round(comp[-1] / 0.9))

    def em(s):
        for i in range(3):
            if s <= comp[i + 1] + 1e-6:
                t = (s - comp[i]) / (comp[i + 1] - comp[i])
                return perfil[i][0] + (perfil[i + 1][0] - perfil[i][0]) * t, perfil[i][1] + (perfil[i + 1][1] - perfil[i][1]) * t
        return perfil[-1]
    cortes = [comp[i] + (comp[i + 1] - comp[i]) * j / max(1, round((comp[i + 1] - comp[i]) * m / comp[-1])) for i in range(3) for j in range(max(1, round((comp[i + 1] - comp[i]) * m / comp[-1])))] + [comp[-1]]
    for q0_, q1_ in zip(cortes, cortes[1:-1]):
        (r0, y0), (r1, y1) = em(q0_ + 1e-5), em(q1_ - 1e-5)
        if r1 < 0.3: break
        d = math.hypot(r1 - r0, y1 - y0)
        nx, ny = (y1 - y0) / d, (r0 - r1) / d
        for i in range(n):
            sorte = rng.random()
            if sorte > e['tinta'] + e['relevo'] + 0.06: continue
            partes = 2 if math.tau * r0 / n > 2.6 else 1
            a0, a1 = math.radians(giro) + math.tau * (i - 0.5) / n, math.radians(giro) + math.tau * (i + 0.5) / n
            for parte in range(partes):
                if partes > 1 and rng.random() < 0.3: continue
                lift = e['alto'] * rng.uniform(0.7, 1.5) if rng.random() < 0.6 else 0.02
                cor = rng.choice(e['raros']) if rng.random() < 0.12 else rng.choice(e['tons'])
                u0, u1 = parte / partes, (parte + 1) / partes

                def pt(u, raio, yy, s):
                    p, c = Vector((math.sin(a0), 0, math.cos(a0))), Vector((math.sin(a1), 0, math.cos(a1)))
                    v = p.lerp(c, u)
                    f = Vector((math.sin((a0 + a1) / 2) * nx, ny, math.cos((a0 + a1) / 2) * nx))
                    return Vector((x, yy, z)) + v * raio + f * s
                a, c, d2, f2 = pt(u0, r0, y0, lift), pt(u1, r0, y0, lift), pt(u1, r1, y1, 0.012), pt(u0, r1, y1, 0.012)
                b.d.quad(a, c, d2, f2, cor)
                if lift > 0.03: b.d.quad(pt(u0, r0, y0, 0), pt(u1, r0, y0, 0), c, a, 'CastleRoofDark' if 'Roof' in e['base'] else tom(cor))
    if ponta: remate(b, x, y + h - 0.15, z, max(0.9, r * 0.38), 'AgedGold', bandeira, seed, rng.uniform(0, 360))


def piramide(b, x0, x1, z0, z1, y, h, e='ardosia', beiral=0.35, cumeeira=0.0, seed=1, ponta=True, bandeira=None, forro='forro'):
    x0, x1, z0, z1 = x0 - beiral, x1 + beiral, z0 - beiral, z1 + beiral
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    longo = (x1 - x0) >= (z1 - z0)
    d = cumeeira / 2
    t0, t1 = ((cx - d, y + h, cz), (cx + d, y + h, cz)) if longo else ((cx, y + h, cz - d), (cx, y + h, cz + d))
    A, B, C, D = (x0, y - 0.1, z1), (x1, y - 0.1, z1), (x1, y - 0.1, z0), (x0, y - 0.1, z0)
    if longo: faces = [(A, B, t1, t0), (B, C, t1, t1), (C, D, t0, t1), (D, A, t0, t0)]
    else: faces = [(A, B, t1, t1), (B, C, t0, t1), (C, D, t0, t0), (D, A, t1, t0)]
    for i, f in enumerate(faces): agua(b, *f, e, forro=forro, seed=seed * 9 + i)
    with de_telhado(b): espigoes(b, A, B, C, D, t0, t1, longo, cumeeira, estilo(e).get('cume', 'CastleRoofDark'))
    if ponta:
        for q in ((t0, t1) if cumeeira > 1 else (t0,)): remate(b, q[0], q[1] - 0.1, q[2], 1.3 + h * 0.06, 'AgedGold', bandeira, seed, 30)


def espigoes(b, A, B, C, D, t0, t1, longo, cumeeira, cor='CastleRoofDark'):
    for i, (p, topo) in enumerate(((A, t0 if longo else t1), (B, t1), (C, t1 if longo else t0), (D, t0))): b.d.tube(Vector(p) + Vector((0, 0.05, 0)), Vector(topo) + Vector((0, 0.05, 0)), 0.09, 0.07, 5, cor, (False, False))
    if cumeeira > 0.1: b.k.tube(Vector(t0) + Vector((0, 0.03, 0)), Vector(t1) + Vector((0, 0.03, 0)), 0.13, None, 6, cor)


def telhado(b, x0, x1, z0, z1, y, h, eixo='x', e='ardosia', beiral=0.45, oitoes=None, t=0.5, furos_oitao=(), falhas=(), seed=1, ponta=True, abas=(True, True), dentro='sala', caibros=0.0, ergue=0.0):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): telhado(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, h, 'x', e, beiral, oitoes, t, furos_oitao, falhas, seed, ponta, abas, dentro, caibros, ergue)
        return
    cz, meia = (z0 + z1) / 2, (z1 - z0) / 2
    a0, a1 = x0 - (beiral if abas[0] else 0), x1 + (beiral if abas[1] else 0)
    baixo = y + ergue - h / meia * beiral
    alto = y + ergue + h
    comp = math.hypot(meia + beiral, alto - baixo)
    incl = math.degrees(math.atan2(meia + beiral, alto - baixo))
    for s in (1, -1):
        buracos = [f for f in falhas if f[0] == s]
        if not buracos:
            p = [(a0, baixo, cz + s * (meia + beiral)), (a1, baixo, cz + s * (meia + beiral)), (a1, alto, cz), (a0, alto, cz)]
            if s < 0: p = [p[1], p[0], p[3], p[2]]
            agua(b, *p, e, seed=seed * 5 + s)
            continue
        with b.frame((a0 + a1) / 2, baixo, cz + s * (meia + beiral), 0 if s > 0 else 180, -incl):
            L = a1 - a0
            furos = [(L / 2 + (f[1] if s > 0 else -f[1]), f[2], f[3], f[4], 'vao') for f in buracos]
            muro(b, (-L / 2, -0.09), (L / 2, -0.09), 0.0, comp, 0.18, furos, fora=e, dentro='forro', seed=seed * 5 + s, fecha=(True, True), base=True)
            rng = random.Random(seed)
            for f in buracos:
                u = f[1] if s > 0 else -f[1]
                for q in range(max(2, round(f[2] / 0.8))):
                    x = u - f[2] / 2 + (q + 0.5) * f[2] / max(2, round(f[2] / 0.8))
                    fim = f[4] if rng.random() < 0.55 else f[3] + (f[4] - f[3]) * rng.uniform(0.2, 0.7)
                    b.k.tijolo(x - 0.07, f[3], -0.26, x + 0.07, fim, -0.1, 'WoodDark')
    with de_telhado(b): b.k.tube((a0 - 0.05, alto + 0.04, cz), (a1 + 0.05, alto + 0.04, cz), 0.15, None, 6, estilo(e).get('cume') or 'CastleRoofDark' if 'Roof' in estilo(e)['base'] else estilo(e)['topo'])
    if ponta:
        for x, on in ((a0 + 0.1, abas[0]), (a1 - 0.1, abas[1])):
            if on: remate(b, x, alto, cz, 1.1, 'AgedGold')
    if caibros > 0:
        n = max(1, round((x1 - x0) / caibros))
        for i in range(1, n):
            x = x0 + (x1 - x0) * i / n
            tesoura(b, x, z0, z1, y, h)
    if oitoes:
        for x, yaw, on in ((x0, -90, abas[0]), (x1, 90, abas[1])):
            if on: oitao(b, x, cz, yaw, z1 - z0, y, h, t, oitoes, dentro, [f[1:] for f in furos_oitao if (f[0] < 0) == (yaw < 0)], seed)


def tesoura(b, x, z0, z1, y, h, cor='WoodDark'):
    cz, meia = (z0 + z1) / 2, (z1 - z0) / 2
    k = b.d
    s_ = h / meia
    desce = 0.3 * math.hypot(1, s_)
    pe, ponta = min(meia * 0.5, 0.35 / s_ + 0.08), min(meia * 0.5, (desce + 0.1) / s_)
    k.tijolo(x - 0.13, y - 0.05, z0 + pe, x + 0.13, y + 0.25, z1 - pe, cor)
    k.tijolo(x - 0.1, y + 0.25, cz - 0.1, x + 0.1, y + h - 0.2, cz + 0.1, cor, sem='bc')
    for s in (-1, 1):
        k.tube((x, y + 0.1, cz + s * (meia - ponta)), (x, y + h - desce - s_ * 0.08, cz + s * 0.08), 0.11, None, 4, cor, (False, False), False, twist=math.pi / 4)
        k.tube((x, y + 0.3, cz + s * 0.1), (x, y + h * 0.5, cz + s * meia * 0.46), 0.07, None, 4, cor, (False, False), False, twist=math.pi / 4)


def oitao(b, x, z, yaw, larg, y, h, t, e, dentro='sala', furos=(), seed=1):
    ef, ed = estilo(e), estilo(dentro)
    rng = random.Random(seed * 13 + yaw)
    with b.frame(x, y, z, yaw):
        L = larg
        oitoes_feitos.append((b.mat.inverted(), L, h, t))
        lado = lambda v: L / 2 * (1 - v / h)
        f = dict(zip(('c', 'w', 'lo', 'hi', 'tipo'), furos[0])) if furos else None
        niveis = [0.0, h] if not f else sorted({0.0, f['lo'], f['hi'], h})
        for v0, v1 in zip(niveis, niveis[1:]):
            meio = (v0 + v1) / 2
            trechos = [(-lado(v0), lado(v0), -lado(v1), lado(v1))]
            if f and f['lo'] < meio < f['hi']: trechos = [(-lado(v0), f['c'] - f['w'] / 2, -lado(v1), f['c'] - f['w'] / 2), (f['c'] + f['w'] / 2, lado(v0), f['c'] + f['w'] / 2, lado(v1))]
            for a0, a1, c0, c1 in trechos:
                m = t / 2
                if c1 - c0 < 0.02:
                    b.k.tri((a0, v0, m), (a1, v0, m), (c0, v1, m), ef['base'])
                    b.k.tri((a1, v0, -m), (a0, v0, -m), (c0, v1, -m), ed['base'])
                else:
                    b.k.quad((a0, v0, m), (a1, v0, m), (c1, v1, m), (c0, v1, m), ef['base'])
                    b.k.quad((a1, v0, -m), (a0, v0, -m), (c0, v1, -m), (c1, v1, -m), ed['base'])
                b.casco([(p, v, zz) for p, v in ((a0, v0), (a1, v0), (c1, v1), (c0, v1)) for zz in (-m, m)])
                if abs(a0 - c0) > 0.01: b.k.quad((a0, v0 - 0.02, -m), (a0, v0 - 0.02, m), (c0, v1 - 0.02, m), (c0, v1 - 0.02, -m), ef['base'])
                if abs(a1 - c1) > 0.01: b.k.quad((a1, v0 - 0.02, m), (a1, v0 - 0.02, -m), (c1, v1 - 0.02, -m), (c1, v1 - 0.02, m), ef['base'])
        if ef.get('oitao'): ef['oitao'](b.d, L, h, t / 2, ef, rng, f)
        if f:
            m = t / 2
            for u, s in ((f['c'] - f['w'] / 2, 1), (f['c'] + f['w'] / 2, -1)):
                q = [(u, f['lo'], m), (u, f['lo'], -m), (u, f['hi'], -m), (u, f['hi'], m)]
                b.k.quad(*(q if s > 0 else q[::-1]), ef['vao'])
            b.k.quad((f['c'] - f['w'] / 2, f['lo'], m), (f['c'] + f['w'] / 2, f['lo'], m), (f['c'] + f['w'] / 2, f['lo'], -m), (f['c'] - f['w'] / 2, f['lo'], -m), ef['vao'])
            b.k.quad((f['c'] - f['w'] / 2, f['hi'], -m), (f['c'] + f['w'] / 2, f['hi'], -m), (f['c'] + f['w'] / 2, f['hi'], m), (f['c'] - f['w'] / 2, f['hi'], m), ef['vao'])

        def livre(lo, hi):
            a = lado(hi) - 0.05
            if a < 0.3: return []
            if f and lo < f['hi'] + 0.05 and hi > f['lo'] - 0.05: return [(-a, f['c'] - f['w'] / 2), (f['c'] + f['w'] / 2, a)]
            return [(-a, a)]
        cantaria(b.d, -L / 2, L / 2, 0.0, h, livre, t / 2, 1, ef, rng, seed * 1.7)
        cantaria(b.d, -L / 2, L / 2, 0.0, h, livre, -t / 2, -1, ed, rng, seed * 2.9)
        if f: acaba(b, f, t, ef, ed, rng, True, 'fd')


def lucarna(b, x, y, z, yaw, w=1.3, h=1.7, fundo=1.8, e='ardosia', fora='castelo', aceso=True, seed=1, inclina=None):
    if inclina:
        return lucarna_no_telhado(b, x, y, z, yaw, w, h, e, fora, seed, inclina)
    with b.frame(x, y, z, yaw):
        muro(b, (-w / 2 - 0.25, 0), (w / 2 + 0.25, 0), 0, h, 0.2, [(w / 2 + 0.25, w * 0.72, 0.3, h - 0.12, 'janela')], fora=fora, dentro='liso', seed=seed, fecha=(True, True), solido=False)
        pe = (lambda zz: 0.0) if inclina is None else (lambda zz: min(h - 0.02, max(0.0, -zz * inclina - 0.06)))
        for s in (-1, 1): b.k.quad(*[(s * (w / 2 + 0.24), yy, zz) for yy, zz in (((pe(0), 0), (pe(-fundo), -fundo), (h, -fundo), (h, 0)) if s > 0 else ((pe(-fundo), -fundo), (pe(0), 0), (h, 0), (h, -fundo)))], estilo(fora)['base'])
        m = w / 2 + 0.45
        beira, cume = (fundo, fundo + 0.6) if inclina is None else (min(fundo, (h - 0.12) / inclina + 0.15), min(fundo + 0.6, (h + 0.75) / inclina + 0.15))
        for s in (1, -1):
            p = [(s * m, h - 0.12, 0.3), (s * m, h - 0.12, -beira), (0, h + 0.75, -cume), (0, h + 0.75, 0.3)]
            agua(b, *(p if s > 0 else [p[1], p[0], p[3], p[2]]), e, 0.1, None, False, seed + s)
        b.k.tri((-w / 2 - 0.25, h, 0.09), (w / 2 + 0.25, h, 0.09), (0, h + 0.66, 0.09), estilo(fora)['base'])
        b.solido(-w / 2 - 0.25, 0, -fundo, w / 2 + 0.25, h, 0.1)


def lucarna_no_telhado(b, x, y, z, yaw, w, h, e, fora, seed, inclina):
    fundo = lambda yy: (yy + 0.12) / inclina
    with b.frame(x, y, z, yaw):
        muro(b, (-w / 2 - 0.25, 0), (w / 2 + 0.25, 0), 0, h, 0.2, [(w / 2 + 0.25, w * 0.72, 0.3, h - 0.12, 'janela')], fora=fora, dentro='liso', seed=seed, fecha=(True, True), solido=False)
        u = w / 2 + 0.24
        for s in (-1, 1):
            q = [(s * u, -0.12 + 0.1 * inclina, -0.1), (s * u, -0.12, 0), (s * u, h, 0), (s * u, h, -fundo(h))]
            b.k.pol(q if s < 0 else q[::-1], estilo(fora)['base'])
        baixo = -0.1 + 0.35 * inclina
        b.k.quad((-u, baixo, -0.35), (u, baixo, -0.35), (u, h - 0.1, -0.35), (-u, h - 0.1, -0.35), 'CastleStoneDark')
        m = w / 2 + 0.45
        for s in (1, -1):
            p = [(s * m, h - 0.12, 0.3), (s * m, h - 0.12, -fundo(h - 0.12)), (0, h + 0.75, -fundo(h + 0.75)), (0, h + 0.75, 0.3)]
            agua(b, *(p if s > 0 else [p[1], p[0], p[3], p[2]]), e, 0.1, None, False, seed + s)
        b.k.tri((-w / 2 - 0.25, h, 0.09), (w / 2 + 0.25, h, 0.09), (0, h + 0.66, 0.09), estilo(fora)['base'])
        b.casco([(sx * u, yy, zz) for sx in (-1, 1) for yy, zz in ((-0.12, 0.1), (h, 0.1), (h, -fundo(h)), (-0.12, -0.1))])


def contraforte(b, x, z, yaw, y0, y1, w=0.9, sai=1.1, degraus=2, e='castelo', topo='CastleStoneLight', seed=1):
    e = estilo(e)
    rng = random.Random(seed * 31 + round(x * 7 + z * 3))
    with b.frame(x, 0, z, yaw):
        k = b.k
        for i in range(degraus):
            a, c = y0 + (y1 - y0) * i / degraus, y0 + (y1 - y0) * (i + 1) / degraus
            s = sai * (1 - i / (degraus + 0.35))
            prox = sai * (1 - (i + 1) / (degraus + 0.35)) if i < degraus - 1 else 0.02
            d = c - (s - prox) * 1.25
            k.quad((-w / 2, a, s), (w / 2, a, s), (w / 2, d, s), (-w / 2, d, s), e['base'])
            for lado in (-1, 1):
                u = lado * w / 2
                q = [(u, a, s), (u, a, -0.05), (u, c, -0.05), (u, c, prox), (u, d, s)]
                k.pol(q if lado > 0 else q[::-1], e['base'])
            k.quad((-w / 2 - 0.06, d - 0.02, s + 0.08), (w / 2 + 0.06, d - 0.02, s + 0.08), (w / 2 + 0.06, c + 0.03, prox), (-w / 2 - 0.06, c + 0.03, prox), topo)
            b.d.quad((-w / 2 - 0.06, d - 0.14, s + 0.08), (w / 2 + 0.06, d - 0.14, s + 0.08), (w / 2 + 0.06, d - 0.02, s + 0.08), (-w / 2 - 0.06, d - 0.02, s + 0.08), topo)
            b.d.quad((w / 2 + 0.06, d - 0.14, s + 0.08), (-w / 2 - 0.06, d - 0.14, s + 0.08), (-w / 2 - 0.06, c - 0.09, prox), (w / 2 + 0.06, c - 0.09, prox), tom(topo))
            for lado in (-1, 1):
                q = [(lado * (w / 2 + 0.06), d - 0.14, s + 0.08), (lado * (w / 2 + 0.06), c - 0.09, prox), (lado * (w / 2 + 0.06), c + 0.03, prox), (lado * (w / 2 + 0.06), d - 0.02, s + 0.08)]
                b.d.quad(*(q if lado > 0 else q[::-1]), topo)
            b.casco([(u, yy, zz) for u in (-w / 2, w / 2) for yy, zz in ((a, s), (a, -0.05), (d, s), (c, prox), (c, -0.05))])
            livre = lambda lo, hi: [(-w / 2, w / 2)]
            cantaria(b.d, -w / 2, w / 2, a, d, livre, s, 1, dict(e, pedra=(w * 0.55, w * 1.1)), rng, seed + i)


def arcobotante(b, p, q, larg=0.6, grosso=0.55, queda=0.35, cor='CastleStone', topo='CastleStoneLight'):
    p, q = Vector(p), Vector(q)
    d = Vector((q.x - p.x, 0, q.z - p.z))
    n = 6
    pts = [p.lerp(q, i / n) for i in range(n + 1)]
    with b.frame(p.x, 0, p.z, math.degrees(math.atan2(d.x, d.z))):
        L = d.length
        cima = [(L * i / n, p.y + (q.y - p.y) * i / n) for i in range(n + 1)]
        baixo = [(L * i / n, cima[i][1] - grosso - queda * (L * 0.5) * (1 - math.sin(math.pi / 2 * (1 - i / n if q.y > p.y else i / n))) * 0.9) for i in range(n + 1)]
        k = b.k
        for i in range(n):
            (z0, y0), (z1, y1), (_, a), (_, c) = cima[i], cima[i + 1], baixo[i], baixo[i + 1]
            for s in (-1, 1):
                x = s * larg / 2
                f = [(x, a, z0), (x, c, z1), (x, y1, z1), (x, y0, z0)]
                k.quad(*(f[::-1] if s > 0 else f), cor)
            k.quad((-larg / 2 - 0.05, y0, z0), (-larg / 2 - 0.05, y1, z1), (larg / 2 + 0.05, y1, z1), (larg / 2 + 0.05, y0, z0), topo)
            k.quad((larg / 2, a, z0), (larg / 2, c, z1), (-larg / 2, c, z1), (-larg / 2, a, z0), tom(cor))
            b.casco([(x, y, z) for x in (-larg / 2, larg / 2) for y, z in ((y0, z0), (y1, z1), (a, z0), (c, z1))])


def escada(b, x, z, yaw, y0, y1, w=2.0, cor='CastleStoneLight', lado='CastleStone', guarda=(None, None), piso=0.3, cheia=True, espelho=0.2, base=None, corrimao='CastleStone', alto=0.95):
    n = max(1, math.ceil((y1 - y0) / espelho - 1e-6))
    r = (y1 - y0) / n
    L = n * piso
    fundo = 0.0 if base is None else base - y0
    with b.frame(x, y0, z, yaw):
        k = b.k
        baixo = lambda q: fundo if cheia else max(fundo, q * r / piso - 0.32)
        for i in range(n):
            y, a, c = (i + 1) * r, i * piso, (i + 1) * piso
            k.quad((-w / 2, y, a), (-w / 2, y, c), (w / 2, y, c), (w / 2, y, a), cor)
            k.quad((w / 2, y - r, a), (-w / 2, y - r, a), (-w / 2, y, a), (w / 2, y, a), lado)
            b.d.tijolo(-w / 2, y - 0.055, a - 0.045, w / 2, y + 0.004, a + 0.02, cor)
            for s in (-1, 1):
                q = [(s * w / 2, baixo(a), a), (s * w / 2, baixo(c), c), (s * w / 2, y, c), (s * w / 2, y, a)]
                k.quad(*(q[::-1] if s > 0 else q), lado)
            if not cheia: k.quad((w / 2, baixo(a), a), (w / 2, baixo(c), c), (-w / 2, baixo(c), c), (-w / 2, baixo(a), a), tom(lado))
        k.quad((-w / 2, baixo(L), L), (w / 2, baixo(L), L), (w / 2, y1 - y0, L), (-w / 2, y1 - y0, L), lado)
        H = y1 - y0
        b.casco([(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -0.1), (H, L - piso * 0.45), (H, L), (H - 0.4, L) if not cheia else (min(-0.05, fundo), L), (-0.05, 0.4) if not cheia else (min(-0.05, fundo), 0.0))])
        for s, g in zip((-1, 1), guarda):
            if not g: continue
            if g == 'muro':
                gx = s * (w / 2 + 0.14)
                q = [(0.0, fundo), (L, fundo if cheia else H - 0.5), (L, H + alto), (0.0, r + alto)]
                for lado_x, vira in ((gx - 0.14, False), (gx + 0.14, True)):
                    f = [(lado_x, yy, zz) for zz, yy in q]
                    k.quad(*(f[::-1] if vira else f), corrimao)
                k.quad((gx - 0.19, r + alto, -0.05), (gx - 0.19, H + alto, L), (gx + 0.19, H + alto, L), (gx + 0.19, r + alto, -0.05), cor)
                b.d.quad((gx - 0.19, r + alto - 0.14, -0.05), (gx - 0.19, H + alto - 0.14, L), (gx - 0.19, H + alto, L), (gx - 0.19, r + alto, -0.05), cor)
                b.d.quad((gx + 0.19, H + alto - 0.14, L), (gx + 0.19, r + alto - 0.14, -0.05), (gx + 0.19, r + alto, -0.05), (gx + 0.19, H + alto, L), cor)
                k.quad((gx + 0.14, fundo, 0), (gx - 0.14, fundo, 0), (gx - 0.14, r + alto, 0), (gx + 0.14, r + alto, 0), corrimao)
                b.casco([(gx + e * 0.14, yy, zz) for e in (-1, 1) for zz, yy in q])
                for zz, yy in ((-0.1, 0.0), (L + 0.1, H)):
                    b.k.tijolo(gx - 0.24, yy + min(0, fundo if zz < 0 else 0), zz - 0.24, gx + 0.24, yy + alto + 0.35, zz + 0.24, corrimao, sem='b')
                    b.d.tijolo(gx - 0.3, yy + alto + 0.35, zz - 0.3, gx + 0.3, yy + alto + 0.47, zz + 0.3, cor)
                    b.d.blob((gx, yy + alto + 0.68, zz), 0.22, cor, 0, smooth=True)
            else:
                gx, tom_g = s * (w / 2 - 0.1), 'MetalDark' if g == 'ferro' else 'WoodDark'
                trilho = lambda zz: alto + r * (zz / piso + 0.5)
                postes = sorted({min(n - 1, i) for i in range(1, n, 2)} | {max(1, n - 2)}) if n > 2 else [n - 1]
                zs = [(i + 0.5) * piso for i in postes if (i + 0.5) * piso <= L - 0.4] or [(postes[0] + 0.5) * piso]
                for zz in zs: b.d.tube((gx, (math.floor(zz / piso) + 1) * r - 0.01, zz), (gx, trilho(zz) - 0.02, zz), 0.035, None, 4, tom_g, (False, False))
                z0, z1 = zs[0] - 0.06, zs[-1] + 0.06
                b.d.tube((gx, trilho(z0), z0), (gx, trilho(z1), z1), 0.05, None, 5, tom_g)
                b.casco([(gx + e * 0.05, yy, zz) for e in (-1, 1) for zz, yy in ((z0, trilho(z0) - alto), (z1, trilho(z1) - alto), (z1, trilho(z1)), (z0, trilho(z0)))])
    return L


def comprimento_escada(y0, y1, piso=0.3, espelho=0.2): return max(1, math.ceil((y1 - y0) / espelho - 1e-6)) * piso


def escada_ate(b, x, z, yaw, y0, y1, w=2.0, **op):
    L = comprimento_escada(y0, y1, op.get('piso', 0.3), op.get('espelho', 0.2))
    a = math.radians(yaw)
    return escada(b, x - math.sin(a) * L, z - math.cos(a) * L, yaw, y0, y1, w, **op)


def caracol(b, x, z, y0, y1, r0, r1, ang=0.0, sentido=1, espelho=0.21, piso=0.3, cor='CastleStoneLight', lado='CastleStone', miolo=True, corrimao=False, passos=None):
    n = passos or max(1, math.ceil((y1 - y0) / espelho - 1e-6))
    r = (y1 - y0) / n
    da = max(9.0, math.degrees(piso / ((r0 + r1) / 2))) if r0 < 0.6 else math.degrees(piso / ((r0 + r1) / 2))
    q = lambda a, raio, y: Vector((x + math.sin(math.radians(a)) * raio, y, z + math.cos(math.radians(a)) * raio))
    for i in range(n):
        a0, a1 = ang + sentido * i * da, ang + sentido * (i + 1) * da
        y = y0 + (i + 1) * r
        esq, dir_ = (a0, a1) if sentido > 0 else (a1, a0)
        setor(b, x, z, r0, r1, esq, dir_, y, 0.27, cor, solido=False, teto=lado, lados='abde' if miolo is False or miolo is None and r0 > 0.3 else 'abe' if r0 > 0.02 else 'ab')
        ya, yc = y0 + (i + 0.25) * r, y0 + (i + 1.25) * r if i < n - 1 else y1
        if i % 2 == 0:
            j = min(n, i + 2)
            a2, yd = ang + sentido * j * da, y0 + (j + 0.25) * r if j < n else y1
            b.casco([p for raio in (max(r0, 0.02), r1) for p in (q(a0, raio, ya), q(a2, raio, yd), q(a0, raio, ya - 0.32), q(a2, raio, yd - 0.32))] + [q((a0 + a2) / 2, r1, (ya + yd) / 2), q((a0 + a2) / 2, r1, (ya + yd) / 2 - 0.32)])
        if corrimao and i % 2 == 0: b.d.tube(q((a0 + a1) / 2, r0 + 0.08, y), q((a0 + a1) / 2, r0 + 0.08, y + 0.95), 0.03, None, 4, 'MetalDark', (False, False))
        if corrimao: b.d.tube(q(a0, r0 + 0.08, y - r + 0.95), q(a1, r0 + 0.08, y + 0.95), 0.04, None, 4, 'MetalDark', (False, False))
    if miolo is True and r0 > 0.05: b.k.tube((x, y0, z), (x, y1 + 1.0, z), r0, None, 10, lado, (False, True), solid=True)
    return ang + sentido * n * da


def coluna(b, x, z, y0, y1, r=0.34, cor='CastleStoneLight', pe='CastleStone', n=10, solido=True, feixe=False, camada='k', capitel=True, quadrada=False):
    k = getattr(b, camada)
    with b.frame(x, y0, z):
        h = y1 - y0
        if quadrada: k.tijolo(-r, 0.3, -r, r, h - 0.35, r, cor, sem='bc')
        elif feixe:
            k.tube((0, 0.3, 0), (0, h - 0.35, 0), r * 0.82, None, 8, cor, (False, False), False)
            for i in range(4):
                a = math.pi / 4 + i * math.pi / 2
                k.tube((math.cos(a) * r * 0.86, 0.3, math.sin(a) * r * 0.86), (math.cos(a) * r * 0.86, h - 0.35, math.sin(a) * r * 0.86), r * 0.36, None, 6, cor, (False, False))
        else: k.tube((0, 0.3, 0), (0, h - 0.35, 0), r, r * 0.92, n, cor, (False, False))
        g = r * (1.25 if not feixe else 1.45)
        k.tijolo(-g, 0, -g, g, 0.2, g, pe, sem='b')
        b.d.tube((0, 0.18, 0), (0, 0.36, 0), g * 0.98, r * 1.02, n, pe, (False, True))
        if capitel:
            b.d.tube((0, h - 0.62, 0), (0, h - 0.2, 0), r * 0.98, g * 1.12, n, cor, (False, False), False)
            b.d.tube((0, h - 0.68, 0), (0, h - 0.6, 0), r * 1.14, None, n, pe)
            k.tijolo(-g * 1.05, h - 0.21, -g * 1.05, g * 1.05, h, g * 1.05, cor, sem='c')
        if solido: b.casco([(math.cos(math.tau * i / 8) * r * (1.05 if not quadrada else 1.3), yy, math.sin(math.tau * i / 8) * r * (1.05 if not quadrada else 1.3)) for i in range(8) for yy in (0, h)])


def pilastra(b, x, z, yaw, y0, y1, w=0.6, sai=0.16, cor='CastleStoneLight', pe='CastleStone', camada='k'):
    with b.frame(x, 0, z, yaw):
        k = getattr(b, camada)
        k.tijolo(-w / 2, y0, -0.02, w / 2, y1, sai, cor, sem='tbc')
        b.d.tijolo(-w / 2 - 0.08, y0, -0.02, w / 2 + 0.08, y0 + 0.35, sai + 0.08, pe, sem='tb')
        b.d.tijolo(-w / 2 - 0.08, y1 - 0.3, -0.02, w / 2 + 0.08, y1, sai + 0.1, pe, sem='t')


def nervura(b, pts, larg=0.2, alto=0.2, cor='CastleStoneLight', camada='d', solido=False):
    k = getattr(b, camada)
    pts = [Vector(p) for p in pts]
    linhas = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        lado = d.cross(Vector((0, 1, 0)))
        lado = lado.normalized() if lado.length > 1e-4 else Vector((1, 0, 0))
        baixo = d.cross(lado).normalized()
        if baixo.y > 0: baixo = -baixo
        linhas.append([p + lado * larg / 2, p + lado * larg * 0.36 + baixo * alto, p - lado * larg * 0.36 + baixo * alto, p - lado * larg / 2])
    faces = []
    for a, c in zip(linhas, linhas[1:]):
        for i in range(3):
            f = k.quad(a[i], c[i], c[i + 1], a[i + 1], cor)
            faces.append((f, (a[i] + c[i + 1]) / 2 - (a[0] + a[3] + c[0] + c[3]) / 4))
    for ponta, vizinha in ((linhas[0], linhas[1]), (linhas[-1], linhas[-2])): faces.append((k.quad(*ponta, cor), ponta[0] + ponta[3] - vizinha[0] - vizinha[3]))
    m = k.stack[-1].to_3x3()
    for f, fora in faces:
        f.normal_update()
        if f.normal.dot(m @ fora) < 0: f.normal_flip()


def abobada(b, x0, x1, z0, z1, y, alto=1.6, cor='CastleStone', nerv='CastleStoneLight', n=5, chave='AgedGold', bordas=True, tipo='ogiva'):
    cx, cz, mx, mz = (x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2, (z1 - z0) / 2
    curva = curva_arco(tipo, 2.0, 1.0, 10)

    def f(v):
        v = max(-1.0, min(1.0, v))
        for (a, h), (c, hh) in zip(curva, curva[1:]):
            if a - 1e-9 <= v <= c + 1e-9: return (h + (hh - h) * (v - a) / max(1e-9, c - a)) * alto
        return 0.0
    k = b.k
    for eixo in range(4):
        def pt(s, q):
            u, v = (s, q * s) if eixo == 0 else (-s, -q * s) if eixo == 1 else (-q * s, s) if eixo == 2 else (q * s, -s)
            return (cx + u * mx, y + f(q * s), cz + v * mz)
        m = n + 1
        for i in range(3):
            s0, s1 = i / 3, (i + 1) / 3
            for j in range(m):
                q0, q1 = -1 + 2 * j / m, -1 + 2 * (j + 1) / m
                a, c, d, e = pt(s0, q0), pt(s1, q0), pt(s1, q1), pt(s0, q1)
                if i == 0: k.tri(a, c, d, cor)
                else: k.quad(a, c, d, e, cor)
    diag = lambda sx, sz: [(cx + sx * mx * t, y + f(t) - 0.02, cz + sz * mz * t) for t in [1 - i / 4 for i in range(5)]]
    for sx in (-1, 1):
        for sz in (-1, 1): nervura(b, diag(sx, sz), 0.18, 0.2, nerv)
    if bordas:
        for s in (-1, 1):
            nervura(b, [(cx + mx * t, y + f(t) - 0.02, cz + s * mz) for t in [-1 + i / 5 for i in range(11)]], 0.3, 0.22, nerv)
            nervura(b, [(cx + s * mx, y + f(t) - 0.02, cz + mz * t) for t in [-1 + i / 5 for i in range(11)]], 0.3, 0.22, nerv)
    if chave: b.d.tube((cx, y + alto - 0.3, cz), (cx, y + alto - 0.08, cz), 0.2, 0.3, 8, chave)


def berco(b, x0, x1, z0, z1, y, alto=1.6, eixo='x', cor='CastleStone', nerv='CastleStoneLight', n=8, passo=3.0, tipo='arco'):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): berco(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, alto, 'x', cor, nerv, n, passo, tipo)
        return
    cz = (z0 + z1) / 2
    curva = curva_arco(tipo, z1 - z0, alto, n // 2)
    for (a, h), (c, hh) in zip(curva, curva[1:]): b.k.quad((x0, y + h, cz + a), (x1, y + h, cz + a), (x1, y + hh, cz + c), (x0, y + hh, cz + c), cor)
    m = max(1, round((x1 - x0) / passo))
    for i in range(m + 1): nervura(b, [(x0 + (x1 - x0) * i / m, y + h - 0.02, cz + a) for a, h in curva], 0.32, 0.2, nerv)


def vigamento(b, x0, x1, z0, z1, y, eixo='x', passo=1.6, alto=0.28, larg=0.2, cor='WoodDark', camada='d', mestre=True, furos=()):
    k = getattr(b, camada)
    troca = eixo != 'x'
    u0, u1, v0, v1 = (z0, z1, x0, x1) if troca else (x0, x1, z0, z1)
    caixa = lambda a, c, p, q: k.tijolo(p, y - alto, a, q, y, c, cor, sem='c') if troca else k.tijolo(a, y - alto, p, c, y, q, cor, sem='c')
    furos = [(f[2], f[3], f[0], f[1]) if troca else tuple(f) for f in furos]
    n = max(1, round((v1 - v0) / passo))
    vs = []
    for i in range(n + 1 if mestre else n):
        v = v0 + (v1 - v0) * (i + (0 if mestre else 0.5)) / n
        if v < v0 + 0.05: v = v0 + larg / 2
        if v > v1 - 0.05: v = v1 - larg / 2
        vs.append(v)
    corta = lambda v: [f for f in furos if f[2] - larg / 2 < v < f[3] + larg / 2]
    for v in vs:
        trechos = [(u0, u1)]
        for f in corta(v):
            trechos = [t for a, c in trechos for t in ((a, min(c, f[0] - larg)), (max(a, f[1] + larg), c)) if t[1] - t[0] > 0.05]
        for a, c in trechos: caixa(a, c, v - larg / 2, v + larg / 2)
    for f in furos:
        if not any(corta(v) for v in vs): continue
        baixo = max([v for v in vs if v < f[2] - larg / 2 and not corta(v)] or [v0 + larg / 2])
        cima = min([v for v in vs if v > f[3] + larg / 2 and not corta(v)] or [v1 - larg / 2])
        for u in (f[0] - larg / 2, f[1] + larg / 2):
            if u0 < u < u1: caixa(u - larg / 2, u + larg / 2, baixo - larg / 2, cima + larg / 2)


def arcada(b, a, c, y0, h, n, w=None, alto=None, t=0.6, tipo='ogiva', e='castelo', dentro=None, capitel=True, **op):
    L = math.dist(a, c)
    passo = L / n
    w = w or passo * 0.72
    alto = alto or min(h - 0.5, w * 1.7)
    furos = [((i + 0.5) * passo, w, y0, y0 + alto, tipo) for i in range(n)]
    furos = [dict(zip(('c', 'w', 'lo', 'hi', 'tipo'), f), ornado=False) for f in furos]
    muro(b, a, c, y0, h, t, furos, fora=e, dentro=dentro or e, **op)
    if capitel:
        with b.frame(a[0], y0, a[1], vento(a, c)):
            s = flecha(furos[0])
            for i in range(n + 1):
                u, meia = i * passo, (passo - w) / 2
                u0, u1 = max(0.0, u - meia), min(L, u + meia)
                for y, hh, g, cor in ((alto - s - 0.24, 0.26, 0.09, 'CastleStoneLight'), (0.0, 0.32, 0.08, 'CastleStoneDark')): b.d.tijolo(u0 - (g if i > 0 else 0), y, -t / 2 - g, u1 + (g if i < n else 0), y + hh, t / 2 + g, cor, sem='b' if y == 0 else '')


def friso_torre(b, casca, f, y0, ruinas):
    n = len(casca)
    fica = [i not in ruinas or min(v for _, v in ruinas[i]) + y0 > f + (3.8 if ruina_solta[0] else 0.24) for i in range(n)]
    if all(fica): return fita(b, casca, f, 0.24, 0.12, 'CastleStoneLight', True, 'd')
    direto = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(casca, casca[1:] + casca[:1])) * sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(horario(casca), horario(casca)[1:] + horario(casca)[:1])) > 0
    comeco = fica.index(False)
    trecho = []
    for k in range(comeco, comeco + n + 1):
        i = k % n
        if fica[i]: trecho = (trecho or [casca[i]]) + [casca[(i + 1) % n]]
        elif trecho:
            fita(b, trecho if direto else trecho[::-1], f, 0.24, 0.12, 'CastleStoneLight', False, 'd')
            trecho = []


def torre(b, x, z, r, y0, y1, t=0.8, n=None, giro=0.0, furos=(), fora='castelo', dentro='sala', topo='cone', pe=None, frisos=(), telhado_=None, h_telhado=None, bandeira=None, ruina=None, seed=1, musgo=0.0, pontilha=True, pula=(), solido=True, sai=0.5, falhas=0.0, chao_topo=True, furo_topo=None):
    n = n or lados_de(r)
    eixo = poligono(x, z, (r - t / 2) / math.cos(math.pi / n), n, giro)
    casca = poligono(x, z, r / math.cos(math.pi / n), n, giro)
    fs = []
    fim_pe = y0 + pe.get('alto', 2.0) if pe else None
    for f in furos:
        if f['tipo'] not in soltos:
            meio = giro + round((f['ang'] - giro) * n / 360) * 360 / n
            if abs(r * math.tan(math.radians(f['ang'] - meio))) + f['w'] / 2 + 0.2 > r * math.tan(math.pi / n): f = dict(f, ang=meio)
        px, pz = ponto_em(x, z, f['ang'], r - t / 2)
        falta = fim_pe + 0.16 - f['lo'] if pe and f['tipo'] not in soltos else 0.0
        fs.append(dict(f, x=px, z=pz, lo=f['lo'] + falta, hi=f['hi'] + falta) if falta > 0 else dict(f, x=px, z=pz))
    ruinas = {i: ruina for i in range(n)} if ruina else {}
    if ruina and not callable(ruina):
        perfil = ruina
        ruinas = {i: [(0, np_interp(i / n, perfil)), (1, np_interp((i + 1) / n, perfil))] for i in range(n)}
    pe_muro[0] = (b.d.m @ Vector((x, fim_pe, z))).y if pe else None
    paredes(b, eixo, y0, y1 - y0, t, fs, fora=fora, dentro=dentro, seed=seed, ruinas=ruinas, musgo=musgo, pula=pula, solido=solido, tampa=bool(ruina) or topo == 'nada')
    pe_muro[0] = None
    if pe: talude(b, casca, y0 - pe.get('fundo', 0.0), y0 + pe.get('alto', 2.0), pe.get('sai', 0.7), pe.get('e', 'fundacao'), seed=seed, abre=[(f['x'], f['z'], f['w'] + 0.7) for f in fs if f['lo'] < y0 + 0.5 and f['tipo'] in soltos] + list(pe.get('abre', ())))
    for f in frisos: friso_torre(b, casca, f, y0, ruinas if ruina and not callable(ruina) else {})
    if ruina: return casca
    if topo in ('ameias', 'cone_ameias'):
        matacaes(b, casca, y1, sai, 0.95, 1.0)
        if chao_topo:
            if furo_topo:
                piso_redondo(b, x, z, r - t + 0.25, y1 + 0.22, 0.4, 'CastleStoneDark', 24, furo_topo, giro=giro, teto='CastleStone')
                piso_redondo(b, x, z, r + sai, y1 + 0.22, 0.4, 'CastleStoneDark', n, None, giro=giro, teto='CastleStone', r0=r - t + 0.1)
            else: piso_redondo(b, x, z, r + sai, y1 + 0.22, 0.4, 'CastleStoneDark', n, None, giro=giro, teto='CastleStone')
        ameias(b, casca, y1 + 0.22, sai - 0.25, 0.45, merlao=1.15, vao=0.75, seed=seed, falhas=falhas)
    if topo in ('cone', 'cone_ameias'):
        rt = r + 0.05 if topo == 'cone' else r - 0.9
        yt = y1 if topo == 'cone' else y1 + 2.6
        if topo == 'cone': fita(b, casca, y1 - 0.35, 0.35, 0.2, 'CastleStoneLight', True, 'k')
        else: paredes(b, poligono(x, z, (rt - 0.25) / math.cos(math.pi / n), n, giro), y1 + 0.22, 2.4, 0.5, (), fora=fora, dentro='liso', seed=seed + 3)
        cone(b, x, yt, z, rt, h_telhado or r * 2.1, n, telhado_ or 'ardosia', 0.45, seed=seed, bandeira=bandeira, giro=giro)
    return casca


class Volta(float):
    def __new__(cls, inicio, fim, furo):
        v = float.__new__(cls, fim % 360)
        v.dados = dict(inicio=inicio, fim=fim, furo=furo)
        return v

    def __getitem__(self, chave): return self.dados[chave]


def escada_torre(b, x, z, ri, niveis, ang=0.0, sentido=1, larg=1.6, n=None, giro=0.0, cor_piso='CastleStoneDark', ultimo=True, corrimao=True, guarda=True, patamar=18.0, r_miolo=None, pisos_=True, teto=None, piso=None, porta=None):
    n = min(n or 16, 16)
    r0 = max(0.0, ri - larg) if r_miolo is None else r_miolo
    if porta is not None: return caracol_portas(b, x, z, ri, niveis, porta, sentido, cor_piso, ultimo, teto)
    estreita = r0 < 0.7
    if estreita: r0 = 0.28
    lista = list(ang) if hasattr(ang, '__len__') else None
    a, voltas = lista[0] if lista else ang, []
    for i, (ya, yc) in enumerate(zip(niveis, niveis[1:])):
        if lista and i < len(lista): a = lista[i]
        passos = max(1, math.ceil((yc - ya) / 0.215 - 1e-6))
        da = max(9.0, math.degrees(0.3 / ((r0 + ri) / 2))) if r0 < 0.6 else math.degrees(0.3 / ((r0 + ri) / 2))
        fim = caracol(b, x, z, ya, yc, r0, ri + 0.03, a, sentido, passos=passos, miolo=None, corrimao=corrimao and not estreita)
        abre = min(300.0, da * math.ceil(2.5 / ((yc - ya) / passos)))
        de, ate = (fim - abre, fim) if sentido > 0 else (fim, fim + abre)
        aberto = (de % 360, ate % 360, 0.0 if estreita else r0)
        voltas.append(Volta(a, fim, aberto))
        if (i < len(niveis) - 2 or ultimo) and pisos_: piso_redondo(b, x, z, ri * 1.03 + 0.05, yc, 0.3, cor_piso, n, aberto, giro=giro, teto=teto, piso=piso)
        if guarda and not estreita:
            m = max(2, round((ate - de) / 14))
            pts = [ponto_em(x, z, de + (ate - de) * q / m, r0 - 0.08) for q in range(m + 1)]
            for p in pts: b.d.tube((p[0], yc, p[1]), (p[0], yc + 0.95, p[1]), 0.035, None, 4, 'MetalDark', (False, False))
            for p, q in zip(pts, pts[1:]):
                b.d.tube((p[0], yc + 0.95, p[1]), (q[0], yc + 0.95, q[1]), 0.045, None, 4, 'MetalDark', (False, False))
                b.casco([(w[0], yy, w[1]) for w in (p, q) for yy in (yc, yc + 1.0)] + [((p[0] + q[0]) / 2 * 0.985 + x * 0.015, yc + 0.5, (p[1] + q[1]) / 2 * 0.985 + z * 0.015)])
            borda = de if sentido > 0 else ate
            p, q = ponto_em(x, z, borda, r0 - 0.08), ponto_em(x, z, borda, ri - 0.22)
            for yy in (0.5, 0.95): b.d.tube((p[0], yc + yy, p[1]), (q[0], yc + yy, q[1]), 0.035, None, 4, 'MetalDark', (False, False))
            b.d.tube((q[0], yc, q[1]), (q[0], yc + 0.95, q[1]), 0.035, None, 4, 'MetalDark', (False, False))
            b.casco([(w[0], yy, w[1]) for w in (p, q) for yy in (yc, yc + 1.0)] + [((p[0] + q[0]) / 2 + 0.03, yc + 0.5, (p[1] + q[1]) / 2 + 0.03)])
        a = fim + sentido * patamar
    if estreita: b.k.tube((x, niveis[0], z), (x, niveis[-1] + (1.0 if ultimo else 0.0), z), r0 + 0.02, None, 10, 'CastleStone', (False, True), solid=True)
    return voltas


def caracol_portas(b, x, z, ri, niveis, porta, sentido=1, cor_piso='CastleStoneDark', ultimo=True, teto=None, meio=34.0, r0=0.28):
    portas = list(porta) if hasattr(porta, '__len__') else [porta] * len(niveis)
    voltas = []
    b.k.tube((x, niveis[0], z), (x, niveis[-1] + 1.0, z), r0 + 0.02, None, 8, 'CastleStone', (False, True), solid=True)
    for i, (ya, yc) in enumerate(zip(niveis, niveis[1:])):
        passos = max(1, math.ceil((yc - ya) / 0.215 - 1e-6))
        arco = ((portas[i + 1] - portas[i]) * sentido) % 360 - 2 * meio
        if arco < 60: arco += 360
        while arco / passos < 9.4: arco += 360
        a = portas[i] + sentido * meio
        fim = a + sentido * arco
        q = lambda ang, raio, y: Vector((x + math.sin(math.radians(ang)) * raio, y, z + math.cos(math.radians(ang)) * raio))
        r, da = (yc - ya) / passos, arco / passos
        partes = max(1, round(da / 14))
        for s in range(passos):
            for w in range(partes):
                a0, a1 = a + sentido * (s + w / partes) * da, a + sentido * (s + (w + 1) / partes) * da
                esq, dir_ = (a0, a1) if sentido > 0 else (a1, a0)
                setor(b, x, z, r0, ri + 0.06, esq, dir_, ya + (s + 1) * r, 0.27, 'CastleStoneLight', solido=False, teto='CastleStone', lados=('a' if w == 0 else '') + ('b' if w == partes - 1 else ''))
            if s % 2 == 0:
                j = min(passos, s + 2)
                a0, a2 = a + sentido * s * da, a + sentido * j * da
                y0, y2 = ya + (s + 0.3) * r, ya + (j + 0.3) * r if j < passos else yc
                pts = [q(a0 + (a2 - a0) * t, raio, y0 + (y2 - y0) * t - d) for t in (0, 0.5, 1) for raio in (r0, ri + 0.02) for d in (0, 0.32)]
                b.casco(pts)
        final = i == len(niveis) - 2
        if not final or ultimo is not None:
            de, ate = (fim, fim + 2 * meio) if sentido > 0 else (fim - 2 * meio, fim)
            if final and ultimo is True:
                cheio = 360 - max(120, da * math.ceil(2.7 / r))
                de, ate = (de, de + cheio) if sentido > 0 else (ate - cheio, ate)
            m = max(2, round((ate - de) / 24))
            for w in range(m): setor(b, x, z, r0, ri + 0.06, de + (ate - de) * w / m, de + (ate - de) * (w + 1) / m, yc, 0.3, cor_piso, teto=teto or 'CastleStone', lados=('a' if w == 0 else '') + ('b' if w == m - 1 else ''))
            if final and ultimo is True:
                p0, p1 = q(ate if sentido > 0 else de, r0, yc), q(ate if sentido > 0 else de, ri, yc)
                for yy in (0.5, 0.95): b.d.tube(p0 + Vector((0, yy, 0)), p1 + Vector((0, yy, 0)), 0.035, None, 4, 'MetalDark', (False, False))
                b.casco([p + Vector((0, h, 0)) for p in (p0, p1) for h in (0, 1.0)] + [(p0 + p1) / 2 + Vector((0.04, 0.5, 0.04))])
        voltas.append(Volta(a, fim, ((fim - 150) % 360, fim % 360, 0.0) if sentido > 0 else (fim % 360, (fim + 150) % 360, 0.0)))
    return voltas


def degraus(b, x, z, yaw, w=2.4, y0=0.0, y1=0.6, fundo=0.36, cor='CastleStoneLight', abre=0.3, base=0.0):
    n = max(1, round((y1 - y0) / 0.2))
    r = (y1 - y0) / n
    with b.frame(x, 0, z, yaw):
        for i in range(n):
            f = (n - 1 - i)
            b.k.tijolo(-w / 2 - f * abre, y0 + i * r, 0, w / 2 + f * abre, y0 + (i + 1) * r, base + (f + 1) * fundo, cor if i % 2 == 0 else 'CastleStone', sem='tb')
        L = base + n * fundo
        b.casco([(s * (w / 2 + 0.1), y, d) for s in (-1, 1) for y, d in ((y0 - 0.1, L + 0.15), (y1, base + fundo * 0.6), (y1, 0), (y0 - 0.1, 0))])


def alinha(angulos, n):
    passo = 360 / n
    erro = lambda g: max(abs(((a - g + passo / 2) % passo) - passo / 2) for a in angulos)
    return min((passo * q / 60 for q in range(60)), key=erro)


def encaixa(ang, n, giro=0.0): return giro + round((ang - giro) * n / 360) * 360 / n


def enxaimel(b, pts, y0, h, t=0.3, furos=(), passo=1.25, cor='WoodDark', sai=0.05, larg=0.2, diagonais=0.45, travessa=None, seed=1, pula=(), camada='d', dentro=False):
    rng = random.Random(seed)
    pts = horario(pts)
    n, k = len(pts), getattr(b, camada)
    for i in range(n):
        if i in pula: continue
        a, c = pts[i], pts[(i + 1) % n]
        L = math.dist(a, c)
        d = (Vector(c) - Vector(a)).normalized()
        vaos = []
        for f in furos:
            v = Vector((f['x'], f['z'])) - Vector(a)
            u = v.dot(d)
            if (v - d * u).length < t + 0.5 and -0.1 < u < L + 0.1: vaos.append((u - f['w'] / 2, u + f['w'] / 2, f['lo'], f['hi']))
        for lado in ((0, 1) if dentro else (0,)):
            with b.frame(*((a[0], y0, a[1], vento(a, c)) if lado == 0 else (c[0], y0, c[1], vento(c, a)))):
                z = t / 2
                vs = vaos if lado == 0 else [(L - q, L - p, lo, hi) for p, q, lo, hi in vaos]
                e = t / 2 + sai if lado == 0 else -t / 2
                livre = lambda u0, u1, v0, v1: not any(p < u1 - 0.02 and q > u0 + 0.02 and lo - y0 < v1 - 0.02 and hi - y0 > v0 + 0.02 for p, q, lo, hi in vs)
                for yy in ((0.0, h - larg) if travessa is None else (0.0, travessa, h - larg)):
                    cortes = sorted({-e, L + e} | {q for p, w, lo, hi in vs if lo - y0 < yy + larg and hi - y0 > yy for q in (p, w)})
                    for p, q in zip(cortes, cortes[1:]):
                        if q - p > 0.1 and livre(p, q, yy, yy + larg): k.tijolo(p, yy, z - 0.01, q, yy + larg, z + sai, cor, sem='t')
                m = max(1, round(L / passo))
                us = sorted({L * j / m for j in range(m + 1)} | {q for p, w, lo, hi in vs for q in (p - larg / 2, w + larg / 2)})
                limpo = []
                for u in us:
                    if limpo and u - limpo[-1] < larg * 1.6: continue
                    limpo.append(u)
                for u in limpo:
                    p, q = u - larg / 2, u + larg / 2
                    if u < 0.05: p, q = -e, larg - e
                    if u > L - 0.05: p, q = L + e - larg, L + e
                    blocos_ = [(lo - y0, hi - y0) for x0, x1, lo, hi in vs if x0 < q - 0.03 and x1 > p + 0.03]
                    v = larg
                    for lo, hi in sorted(blocos_):
                        if lo > v + 0.1: k.tijolo(p, v, z - 0.01, q, lo, z + sai + 0.004, cor, sem='tbc')
                        v = max(v, hi)
                    if v < h - larg - 0.1: k.tijolo(p, v, z - 0.01, q, h - larg, z + sai + 0.004, cor, sem='tbc')
                for p, q in zip(limpo, limpo[1:]):
                    if q - p < 0.55 or rng.random() > diagonais or not livre(p, q, larg, h - larg): continue
                    v0, v1 = larg, (travessa or h - larg)
                    if rng.random() < 0.5: p, q = q, p
                    dd = Vector((q - p, v1 - v0)).normalized()
                    o = Vector((-dd.y, dd.x)) * larg * 0.42
                    f = [(p + o.x, v0 + o.y), (p - o.x, v0 - o.y), (q - o.x, v1 - o.y), (q + o.x, v1 + o.y)]
                    if sum(f[j - 1][0] * f[j][1] - f[j][0] * f[j - 1][1] for j in range(4)) < 0: f = f[::-1]
                    s = z + sai * 0.8
                    k.pol([(x, y, s) for x, y in f], cor)
                    for (x0, w0), (x1, w1) in zip(f, f[1:] + f[:1]): k.quad((x0, w0, z), (x1, w1, z), (x1, w1, s), (x0, w0, s), cor)
