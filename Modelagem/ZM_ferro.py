from ZM_obra import *


def with_poste(k, p, d, h, cor):
    with k.frame(p.x, p.y, p.z, math.degrees(math.atan2(d.x, d.z))):
        e = 0.0225
        canto = ((-e, -e), (e, -e), (e, e), (-e, e))
        k.rings([[(a, y, b) for a, b in canto] for y in (0.0, h - 0.02)], cor, (False, False), False)


def guarda_corpo(k, pontos, h=1.05, cor='Hazard', poste=None, vao=1.5, rodape=True, colide=True, meio=True, pes=True):
    poste = poste or cor
    pts = [Vector(p) for p in pontos]
    cima = Vector((0, h, 0))
    for a, b in zip(pts, pts[1:]):
        d = b - a
        if d.length < 0.05: continue
        n = max(1, round(d.length / vao))
        for i in range(n + 1):
            if i == 0 and a is not pts[0]: continue
            p = a + d * i / n
            with_poste(k, p, d, h, poste)
            if pes: k.box((p.x, p.y + 0.008, p.z), (0.12, 0.016, 0.12), poste, (math.degrees(math.atan2(d.x, d.z)), 0, 0))
        if rodape:
            s = Vector((d.z, 0, -d.x)).normalized() * 0.012
            k.hull([p + s * q + Vector((0, y, 0)) for p in (a, b) for q in (-1, 1) for y in (0.03, 0.13)], poste)
        if colide:
            s = Vector((d.z, 0, -d.x)).normalized() * 0.04
            k.solid(k.m, [p + s * q + Vector((0, y, 0)) for p in (a, b) for q in (-1, 1) for y in (0, h)])
    k.path([p + cima for p in pts], 0.03, 6, cor)
    if meio: k.path([p + cima * 0.55 for p in pts], 0.02, 5, cor)


def lance(k, x, z, yaw, y0, y1, w=1.4, tipo='concreto', guarda=(True, True), passo=0.28, cor='Concrete', cor2='ConcreteDark', nariz='Hazard', corrimao='Hazard'):
    n = max(2, math.ceil((y1 - y0) / 0.19 - 1e-6))
    r = (y1 - y0) / n
    L = n * passo
    with k.frame(x, y0, z, yaw):
        if tipo == 'concreto':
            perfil = [(0.0, 0.0)]
            for i in range(n): perfil += [(i * passo, (i + 1) * r), ((i + 1) * passo, (i + 1) * r)]
            perfil += [(L, y1 - y0 - 0.34), (passo * 1.6, 0.0)]
            k.rings([[(s * w / 2, y, zz) for zz, y in perfil] for s in (-1, 1)], cor2 if cor2 else cor)
            for i in range(n): k.box((0, (i + 1) * r + 0.006, i * passo + 0.035), (w - 0.12, 0.012, 0.05), nariz)
        else:
            for s in (-1, 1):
                q = s * (w / 2 - 0.03)
                k.hull([(q + e, y, zz) for e in (-0.03, 0.03) for y, zz in ((0.0, 0.0), (0.0, 0.34), (r + 0.14, -0.02), (y1 - y0 - 0.3, L), (y1 - y0 - 0.002, L), (y1 - y0 - 0.002, L - 0.22))], cor2)
            for i in range(n):
                topo = (i + 1) * r
                k.box((0, topo - 0.022, (i + 0.5) * passo), (w - 0.12, 0.04, passo + 0.03), cor)
                k.box((0, topo + 0.003, i * passo + 0.02), (w - 0.14, 0.008, 0.045), nariz)
        k.solid(k.m, [(s * w / 2, y, zz) for s in (-1, 1) for y, zz in ((-0.02, -0.1), (y1 - y0, L - passo * 0.35), (y1 - y0, L), (max(-0.02, y1 - y0 - 0.5), L), (-0.02, 0.5))])
        for s, on in zip((-1, 1), guarda):
            if not on: continue
            q = s * (w / 2 - 0.05)
            guarda_corpo(k, [(q, r, passo * 0.5), (q, y1 - y0, L - passo * 0.5)], 0.95, corrimao, rodape=False, pes=False)
    return L


def escada_dobrada(k, x, z, yaw, y0, y1, w=1.5, vao=0.3, tipo='concreto', patamar=None, meio=True, lado=1, **mais):
    ym = (y0 + y1) / 2
    n = max(2, math.ceil((ym - y0) / 0.19 - 1e-6))
    L = n * 0.28
    p = (w + vao) / 2 * lado
    pat = w if patamar is None else patamar
    with k.frame(x, 0, z, yaw):
        lance(k, -p, 0, 0, y0, ym, w, tipo, (lado < 0, lado > 0), **mais)
        with k.frame(p, 0, L, 180): lance(k, 0, 0, 0, ym, y1, w, tipo, (lado < 0, lado > 0), **mais)
        a, b = -w - vao / 2, w + vao / 2
        if pat > 0: k.box((0, ym - 0.1, L + pat / 2), (b - a, 0.2, pat), mais.get('cor', 'Concrete'), top=mais.get('cor', 'Concrete'), solid=True)
        guarda_corpo(k, [(-vao / 2 + 0.05, ym, L + 0.06), (vao / 2 - 0.05, ym, L + 0.06)], 0.95, 'Hazard', rodape=False)
    return L


def viga(k, a, b, h=0.32, w=0.2, cor='MetalPlateDark', alma=0.05, aba=0.05):
    a, b = Vector(a), Vector(b)
    d = b - a
    yaw = math.degrees(math.atan2(d.x, d.z))
    pitch = -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
    c = (a + b) / 2
    with k.frame(c.x, c.y, c.z, yaw, pitch):
        k.box((0, h / 2 - aba / 2, 0), (w, aba, d.length), cor)
        k.box((0, -h / 2 + aba / 2, 0), (w, aba, d.length), cor)
        k.box((0, 0, 0), (alma, h - aba * 2, d.length), cor)


def pilar(k, x, z, y0, y1, lado=0.36, cor='MetalPlateDark', base='ConcreteDark', faixa='Hazard', colide=True, alma=0.06):
    with k.frame(x, 0, z):
        k.box((0, y0 + 0.17, 0), (lado + 0.26, 0.34, lado + 0.26), base, bevel=0.04)
        k.box((0, y0 + 0.36, 0), (lado + 0.12, 0.04, lado + 0.12), cor)
        for sx in (-1, 1):
            for sz in (-1, 1): k.tube((sx * (lado / 2 + 0.02), y0 + 0.38, sz * (lado / 2 + 0.02)), (sx * (lado / 2 + 0.02), y0 + 0.42, sz * (lado / 2 + 0.02)), 0.022, None, 6, 'MetalLight')
        for s in (-1, 1): k.box((0, (y0 + 0.38 + y1) / 2, s * (lado / 2 - 0.03)), (lado, y1 - y0 - 0.38, 0.06), cor)
        k.box((0, (y0 + 0.38 + y1) / 2, 0), (alma, y1 - y0 - 0.38, lado - 0.12), cor)
        if faixa: k.box((0, y0 + 1.25, 0), (lado + 0.02, 0.3, lado + 0.02), faixa)
        if colide:
            q = lado / 2 + 0.02
            k.solid(k.m, [(sx * q, y, sz * q) for sx in (-1, 1) for y in (y0, y1) for sz in (-1, 1)])
            q = lado / 2 + 0.13
            k.solid(k.m, [(sx * q, y, sz * q) for sx in (-1, 1) for y in (y0, y0 + 0.34) for sz in (-1, 1)])


def trelica(k, a, b, alto=1.0, vaos=8, cor='MetalPlateDark', r=0.05):
    a, b = Vector(a), Vector(b)
    baixo = Vector((0, -alto, 0))
    viga(k, a, b, 0.18, 0.16, cor, 0.04, 0.035)
    viga(k, a + baixo, b + baixo, 0.18, 0.16, cor, 0.04, 0.035)
    d = (b - a)
    yaw = math.degrees(math.atan2(d.x, d.z))
    for i in range(vaos + 1):
        p = a + d * min(max(i / vaos, 0.006), 0.994)
        k.box((p.x, p.y - alto / 2, p.z), (0.06, alto - 0.18, 0.06), cor, (yaw, 0, 0))
    for i in range(vaos):
        p, q = a + d * i / vaos, a + d * (i + 1) / vaos
        if i % 2: p, q = p + Vector((0, -0.1, 0)), q + baixo + Vector((0, 0.1, 0))
        else: p, q = p + baixo + Vector((0, 0.1, 0)), q + Vector((0, -0.1, 0))
        k.tube(p, q, r * 0.7, None, 4, cor, (False, False))


def cano(k, pontos, r=0.09, cor='AirlinerTeal', flange='MetalPlateDark', cada=2.6, lados=8, apoio=None):
    pts = [Vector(p) for p in pontos]
    fino = [pts[0]]
    for a, b, c in zip(pts, pts[1:], pts[2:]):
        u, w = (a - b), (c - b)
        e = min(r * 2.2, u.length * 0.45, w.length * 0.45)
        p0, p1 = b + u.normalized() * e, b + w.normalized() * e
        fino += [p0, b + ((p0 - b) + (p1 - b)) * 0.29, p1]
    fino.append(pts[-1])
    k.path(fino, r, lados, cor)
    for a, b in zip(pts, pts[1:]):
        d = b - a
        if d.length < 0.8: continue
        u = d.normalized()
        n = max(1, round(d.length / cada))
        for i in range(n):
            p = a + d * (i + 0.5) / n
            k.tube(p - u * 0.035, p + u * 0.035, r * 1.32, None, lados, flange)
    return pts


def valvula(k, p, r=0.12, eixo='y', cor='HullRed'):
    p = Vector(p)
    d = {'y': Vector((0, 1, 0)), 'x': Vector((1, 0, 0)), 'z': Vector((0, 0, 1))}[eixo]
    u = Vector((0, 0, 1)) if eixo != 'z' else Vector((1, 0, 0))
    w = d.cross(u)
    k.tube(p, p + d * 0.26, 0.022, None, 6, 'MetalDark')
    c = p + d * 0.26
    aro = [c + (u * math.cos(math.tau * i / 12) + w * math.sin(math.tau * i / 12)) * r for i in range(13)]
    k.path(aro, 0.016, 5, cor)
    for i in range(2):
        q = (u if i else w) * r
        k.tube(c - q, c + q, 0.012, None, 5, cor)


def setor(k, r0, r1, a0, a1, y0, y1, cor, topo=None, solido=True, lado=None):
    p = lambda r, a, y: (math.sin(math.radians(a)) * r, y, math.cos(math.radians(a)) * r)
    q = [(r0, a0), (r1, a0), (r1, a1), (r0, a1)]
    baixo, cima = [k.vert(p(r, a, y0)) for r, a in q], [k.vert(p(r, a, y1)) for r, a in q]
    faces = []
    for vs, c in ((baixo, lado or cor), (cima, topo or cor)):
        f = k.bm.faces.new(vs)
        f.material_index = k.slot(c)
        faces.append(f)
    for i in range(4):
        f = k.bm.faces.new([baixo[i], baixo[(i + 1) % 4], cima[(i + 1) % 4], cima[i]])
        f.material_index = k.slot(lado or cor)
        faces.append(f)
    k.closed(faces)
    if solido: k.solid(k.m, [p(r, a, y) for r, a in q for y in (y0, y1)])


def helice(k, cx, cz, r0, r1, a0, a1, y0, y1, cor='MetalPlate', viga_='MetalPlateDark', corrimao='Hazard'):
    n = max(2, math.ceil(abs(y0 - y1) / 0.19 - 1e-6))
    ponto = lambda r, a, y: (cx + math.sin(math.radians(a)) * r, y, cz + math.cos(math.radians(a)) * r)
    with k.frame(cx, 0, cz):
        for i in range(n):
            a, b = a0 + (a1 - a0) * i / n, a0 + (a1 - a0) * (i + 1) / n
            y = y0 + (y1 - y0) * (i + 0.5) / n
            setor(k, r0 + 0.075, r1 - 0.02, a, b + (a1 - a0) / n * 0.12, y - 0.05, y, cor, solido=False)
            k.solid(k.m, [(math.sin(math.radians(t)) * r, yy, math.cos(math.radians(t)) * r) for r in (r0, r1) for t in (a, b) for yy in (y - 0.32, y)])
            m = (a + a) / 2 + (0.5 if a1 > a0 else -0.5)
            setor(k, r0 + 0.16, r1 - 0.1, m - 0.22, m + 0.22, y + 0.001, y + 0.01, 'Hazard', solido=False)
    m = max(6, round(abs(a1 - a0) / 7.5))
    anel_ = lambda r, sobe: [ponto(r, a0 + (a1 - a0) * i / m, y0 + (y1 - y0) * i / m + sobe) for i in range(m + 1)]
    for r in (r0 + 0.02,):
        a, b = anel_(r, 0.04), anel_(r, -0.3)
        c, d = anel_(r + 0.05, 0.04), anel_(r + 0.05, -0.3)
        for i in range(m): k.hull([a[i], a[i + 1], b[i], b[i + 1], c[i], c[i + 1], d[i], d[i + 1]], viga_)
    guarda_corpo(k, anel_(r0 + 0.045, 0.045), 1.0, corrimao, rodape=False, pes=False, vao=2.4)
    for i in range(1, m):
        a = a0 + (a1 - a0) * i / m
        y = y0 + (y1 - y0) * i / m - 0.12
        k.tube(ponto(r0 + 0.08, a, y - 0.06), ponto(r1 - 0.01, a, y - 0.06), 0.045, None, 6, viga_)
        k.tube(ponto(r0 + 0.5, a, y - 0.1), ponto(r1 - 0.01, a, y - 0.95), 0.035, None, 6, viga_)


def costela(k, x0, x1, z, y0, y1, eixo='x', esp=0.5, sai=0.22, chanfro=0.9, cor='Concrete'):
    perfil = [(x0 - 0.05, y0), (x0 - 0.05, y1 + 0.05), (x1 + 0.05, y1 + 0.05), (x1 + 0.05, y0), (x1 - sai, y0), (x1 - sai, y1 - chanfro), (x1 - chanfro - sai * 0.4, y1 - sai), (x0 + chanfro + sai * 0.4, y1 - sai), (x0 + sai, y1 - chanfro), (x0 + sai, y0)]
    monta = (lambda u, y, t: (u, y, t)) if eixo == 'x' else (lambda u, y, t: (t, y, u))
    k.rings([[monta(u, y, z + s * esp / 2) for u, y in perfil] for s in (-1, 1)], cor)
    for a, b in ((x0 - 0.05, x0 + sai), (x1 - sai, x1 + 0.05)): k.solid(k.m, [monta(u, y, z + s * esp / 2) for u in (a, b) for y in (y0, y1 - chanfro) for s in (-1, 1)])


def quina(k, x0, x1, z0, z1, y, eixo='x', chanfro=0.7, cor='Basalt'):
    if eixo == 'x':
        for z, s in ((z0, 1), (z1, -1)): k.face([(x0, y - chanfro, z), (x1, y - chanfro, z), (x1, y, z + s * chanfro), (x0, y, z + s * chanfro)][::(1 if s < 0 else -1)], cor)
    else:
        for x, s in ((x0, 1), (x1, -1)): k.face([(x, y - chanfro, z0), (x, y - chanfro, z1), (x + s * chanfro, y, z1), (x + s * chanfro, y, z0)][::(1 if s > 0 else -1)], cor)


def lampada(k, g, x, y, z, yaw=0, cor='Flash', alcance=9, forca=2.0, pisca=0.12, ritmo=1.4, tipo='calha', acesa=True):
    with k.frame(x, y, z, yaw):
        if tipo == 'calha':
            k.rings([[(sx * 0.62, yy, zz) for zz, yy in ((-0.13, 0.01), (0.13, 0.01), (0.09, -0.07), (-0.09, -0.07))] for sx in (-1, 1)], 'MetalPlate')
            for s in (-1, 1): k.box((s * 0.6, -0.085, 0), (0.06, 0.07, 0.17), 'MetalDark')
            alvo = g if acesa else k
            alvo.push(k.m)
            for s in (-0.04, 0.04): alvo.tube((-0.57, -0.095, s), (0.57, -0.095, s), 0.02, None, 6, cor if acesa else 'EyeWhite', (False, False))
            alvo.stack.pop()
        elif tipo == 'gaiola':
            k.tube((0, 0.01, 0), (0, -0.07, 0), 0.11, 0.13, 10, 'MetalPlateDark')
            alvo = g if acesa else k
            alvo.push(k.m)
            alvo.tube((0, -0.07, 0), (0, -0.2, 0), 0.075, 0.05, 8, cor if acesa else 'EyeWhite')
            alvo.stack.pop()
            for i in range(4):
                a = math.tau * i / 4
                k.path([(math.cos(a) * 0.12, -0.06, math.sin(a) * 0.12), (math.cos(a) * 0.12, -0.17, math.sin(a) * 0.12), (math.cos(a) * 0.05, -0.245, math.sin(a) * 0.05)], 0.008, 4, 'MetalDark')
        elif tipo == 'sino':
            k.tube((0, 0, 0), (0, -0.7, 0), 0.014, None, 5, 'Rubber')
            k.tube((0, -0.66, 0), (0, -0.8, 0), 0.07, 0.08, 10, 'MetalDark')
            k.rings([[(math.cos(math.tau * i / 14) * r, yy, math.sin(math.tau * i / 14) * r) for i in range(14)] for r, yy in ((0.08, -0.79), (0.2, -0.86), (0.36, -1.0), (0.34, -1.0), (0.18, -0.875), (0.07, -0.81))], lambda i, s: 'PaintGreen' if i < 2 else 'EyeWhite', (False, True))
            alvo = g if acesa else k
            alvo.push(k.m)
            alvo.blob((0, -0.93, 0), 0.075, cor if acesa else 'EyeWhite', 1)
            alvo.stack.pop()
        elif tipo == 'parede':
            k.box((0, 0, 0.04), (0.3, 0.16, 0.08), 'MetalPlateDark', bevel=0.012)
            alvo = g if acesa else k
            alvo.push(k.m)
            alvo.box((0, 0, 0.1), (0.22, 0.1, 0.05), cor if acesa else 'EyeWhite', bevel=0.015)
            alvo.stack.pop()
    if acesa:
        baixo = {'calha': (0, -0.5, 0), 'gaiola': (0, -0.45, 0), 'sino': (0, -1.25, 0), 'parede': (0, -0.05, 0.5)}[tipo]
        with k.frame(x, y, z, yaw): q = k.m @ Vector(baixo)
        spot('luz', q.x, q.y, q.z, pisca * 100, (alcance, forca, ritmo), cor)
