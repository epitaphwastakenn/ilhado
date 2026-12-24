from ZM_tecnica import *


def fita(p, pts, larg, esp, ref, cor, em='k'):
    pts = [Vector(q) for q in pts]
    n = len(pts)
    linhas = []
    for i, q in enumerate(pts):
        t = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized()
        r = Vector(ref(i) if callable(ref) else ref)
        w = (r - t * r.dot(t)).normalized()
        o = t.cross(w)
        a = (larg[i] if hasattr(larg, '__len__') else larg) / 2
        b = (esp[i] if hasattr(esp, '__len__') else esp) / 2
        linhas.append([q + w * a + o * b, q - w * a + o * b, q - w * a - o * b, q + w * a - o * b])
    return p.aneis(linhas, cor, (True, True), True, em)


def osso(p, a, b, r, cor, lados=5, forte=1.0, passa=0.35):
    a, b = Vector(a), Vector(b)
    u = (b - a).normalized()
    a, b = a - u * r * passa, b + u * r * passa
    perfil = ((0.0, 1.25), (0.055, 1.85 * forte), (0.17, 1.0), (0.83, 1.0), (0.945, 1.95 * forte), (1.0, 1.3))
    p.cano([a.lerp(b, t) for t, _ in perfil], [r * q for _, q in perfil], cor, lados)


def dobra(a, alvo_, l1, l2, polo):
    a, t = Vector(a), Vector(alvo_)
    d = t - a
    dist = min(max(d.length, abs(l1 - l2) + 0.02), (l1 + l2) * 0.998)
    u = d.normalized()
    t = a + u * dist
    x = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist)
    alto = math.sqrt(max(0.0, l1 * l1 - x * x))
    polo = Vector(polo)
    w = polo - u * polo.dot(u)
    w = w.normalized() if w.length > 1e-5 else u.orthogonal().normalized()
    return a + u * x + w * alto, t


def base_de(pos, giro):
    m = turn(*giro)
    m.translation = Vector(pos)
    return m


def caveira(p, abre=9, cor='Bone', dentes='CharTeeth', sem_queixo=False):
    niveis = ((-0.045, ((0, .098), (.019, .095), (.036, .076), (.044, .04), (.043, .0), (.034, -.022), (0, -.03))),
              (-0.008, ((0, .101), (.022, .098), (.06, .073), (.07, .03), (.064, -.03), (.046, -.07), (0, -.082))),
              (0.016, ((0, .098), (.015, .099), (.069, .077), (.079, .03), (.08, -.045), (.057, -.09), (0, -.104))),
              (0.064, ((0, .106), (.014, .109), (.066, .087), (.08, .034), (.087, -.045), (.061, -.102), (0, -.118))),
              (0.086, ((0, .107), (.022, .107), (.062, .088), (.082, .032), (.089, -.045), (.062, -.103), (0, -.12))),
              (0.127, ((0, .086), (.026, .083), (.056, .063), (.075, .02), (.078, -.045), (.052, -.092), (0, -.104))),
              (0.158, ((0, .034), (.02, .032), (.038, .018), (.047, -.01), (.045, -.042), (.029, -.064), (0, -.07))))
    em = p.k
    linhas = []
    for y, meia in niveis:
        anel = [(x, y, z) for x, z in meia] + [(-x, y, z) for x, z in meia[-2:0:-1]]
        linhas.append([em.vert(q) for q in anel])
    faces, n = [], 12

    def poe(vs, c):
        f = em.bm.faces.new(vs)
        f.material_index = em.slot(c)
        faces.append(f)
        return f
    for i in range(len(linhas) - 1):
        for k in range(n):
            quad = (linhas[i][k], linhas[i][(k + 1) % n], linhas[i + 1][(k + 1) % n], linhas[i + 1][k])
            if i == 2 and k in (1, 10):
                cs = [v.co.copy() for v in quad]
                ponto = lambda u, v: cs[0].lerp(cs[1], u).lerp(cs[3].lerp(cs[2], u), v)
                miolo = [(0.5 + math.cos(t) * 0.42, 0.5 + math.sin(t) * 0.43) for t in [math.radians(-112.5 + 45 * s) for s in range(8)]]
                dentro = em.m.to_3x3() @ Vector((0, 0.002, -0.026))
                borda = [em.bm.verts.new(ponto(u, v)) for u, v in miolo]
                fundo = [em.bm.verts.new(ponto(0.5 + (u - 0.5) * 0.8, 0.5 + (v - 0.5) * 0.8) + dentro) for u, v in miolo]
                for a, (s0, s1) in enumerate(((0, 1), (2, 3), (4, 5), (6, 7))):
                    poe((quad[a], quad[(a + 1) % 4], borda[s1], borda[s0]), cor)
                    poe((quad[(a + 1) % 4], borda[(s1 + 1) % 8], borda[s1]), cor)
                for s in range(8): poe((borda[s], borda[(s + 1) % 8], fundo[(s + 1) % 8], fundo[s]), 'BarkDark' if s in (0, 1, 2) else 'Black')
                poe(fundo, 'Black')
                continue
            poe(quad, cor)
    poe(linhas[0][::-1], cor)
    poe(linhas[-1], cor)
    em.closed(faces)
    p.marca([f for f in faces if len(f.verts) == 4 or f is faces[-1]], em)
    p.aneis([[(0, 0.024, z), (0.0145, -0.004, z - 0.004), (0.005, -0.012, z - 0.001), (-0.005, -0.012, z - 0.001), (-0.0145, -0.004, z - 0.004)] for z in (0.09, 0.1075)], 'Black')
    arco = ((-.037, .072), (-.02, .0915), (0, .0955), (.02, .0915), (.037, .072))
    fita(p, [(x, -0.053, z) for x, z in arco], 0.026, 0.012, (0, 1, 0), dentes)
    for x, z in ((-.028, .087), (-.012, .0955), (0.0, .0965), (.012, .0955), (.028, .087)): p.caixa((x, -0.055, z), (0.0026, 0.02, 0.021), 'Soot', rot=(math.degrees(x * 16), 0, 0))
    if sem_queixo: return
    with p.frame(0, 0.0, 0.012, 0, abre):
        meia = [(.071, 0.012, 0.0), (.068, -0.045, 0.004), (.052, -0.078, 0.034), (.026, -0.088, 0.074)]
        fita(p, meia + [(-x, y, z) for x, y, z in meia[::-1]], [0.026, 0.034, 0.03, 0.031, 0.031, 0.03, 0.034, 0.026], [0.011, 0.012, 0.014, 0.018, 0.018, 0.014, 0.012, 0.011], lambda i: (0, 0, 1) if i in (0, 7) else (0, 0.7, 0.7) if i in (1, 6) else (0, 1, 0), cor)
        fita(p, [(x * 0.92, -0.068, z - 0.021) for x, z in arco], 0.022, 0.011, (0, 1, 0), dentes)


def mao(p, pulso, direcao, palma, cor='Bone', curva=0.25, abre=1.0, lado=1):
    y = Vector(direcao).normalized()
    z = Vector(palma)
    z = (z - y * z.dot(y)).normalized()
    x = y.cross(z)
    o = Vector(pulso)
    ponto = lambda a, b, c: o + x * a + y * b + z * c
    p.aneis([[ponto(sx * w, b, sz * t) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for b, w, t in ((-0.012, 0.017, 0.012), (0.02, 0.025, 0.012), (0.078, 0.036, 0.009))], cor)
    for i, (q, c) in enumerate(((-0.03, 0.062), (-0.01, 0.075), (0.01, 0.072), (0.03, 0.055))):
        s = q * 14 * abre * 0.012
        p.cano([ponto(q, 0.072, 0), ponto(q + s, 0.078 + c * 0.55, c * curva * 0.35), ponto(q + s * 1.7, 0.078 + c * (1 - curva * 0.35), c * curva * 1.2)], [0.0095, 0.0085, 0.0055], cor, 3)
    p.cano([ponto(-lado * 0.02, 0.018, 0.002), ponto(-lado * 0.05, 0.05, 0.012), ponto(-lado * 0.056, 0.085, 0.02)], [0.009, 0.0085, 0.0055], cor, 4)


def pe(p, tornozelo, direcao, cima, cor='Bone'):
    z = Vector(direcao).normalized()
    y = Vector(cima)
    y = (y - z * y.dot(z)).normalized()
    x = y.cross(z)
    o = Vector(tornozelo)
    ponto = lambda a, b, c: o + x * a + y * b + z * c
    p.aneis([[ponto(sx * w, b, c) for sx, b in ((-1, b0), (1, b0), (1, b1), (-1, b1))] for c, w, b0, b1 in ((-0.055, 0.018, -0.055, -0.02), (-0.035, 0.026, -0.062, 0.006), (0.02, 0.026, -0.05, 0.018), (0.075, 0.034, -0.045, -0.012), (0.115, 0.038, -0.052, -0.03))], cor)
    for i in range(4):
        q = -0.0285 + i * 0.019
        p.cano([ponto(q, -0.044, 0.11), ponto(q * 1.1, -0.047, 0.16 - abs(i - 0.6) * 0.009)], [0.011, 0.008], cor, 3)


def calcado(p, tornozelo, direcao, cima, cor='CharLeatherDark', cano_=0.13, sola='ClothBlack'):
    z = Vector(direcao).normalized()
    y = Vector(cima)
    y = (y - z * y.dot(z)).normalized()
    x = y.cross(z)
    o = Vector(tornozelo)
    ponto = lambda a, b, c: o + x * a + y * b + z * c
    p.aneis([[ponto(w * math.cos(t), b, c + d * math.sin(t)) for t in [math.tau * (s + 0.5) / 8 for s in range(8)]] for b, w, d, c in ((-0.05, 0.046, 0.062, -0.012), (0.0, 0.044, 0.056, -0.008), (cano_, 0.052, 0.056, -0.004), (cano_, 0.042, 0.045, -0.004), (cano_ - 0.03, 0.038, 0.04, -0.004))], cor, liso=True)
    p.aneis([[ponto(sx * w, b, c) for sx, b in ((-1, -0.052), (1, -0.052), (1, b1), (0.6, b1 + 0.012), (-0.6, b1 + 0.012), (-1, b1))] for c, w, b1 in ((-0.066, 0.034, -0.012), (-0.03, 0.046, 0.0), (0.04, 0.05, 0.004), (0.11, 0.052, -0.022), (0.15, 0.044, -0.034), (0.17, 0.026, -0.042))], cor)
    p.aneis([[ponto(sx * w, b, c) for sx, b in ((-1, -0.072), (1, -0.072), (1, -0.05), (-1, -0.05))] for c, w in ((-0.072, 0.036), (-0.03, 0.05), (0.05, 0.054), (0.115, 0.056), (0.158, 0.046), (0.178, 0.026))], sola)


def aro_corpo(m, y, rx, frente, tras, n, abre=0.0, dx=0.0):
    pts = []
    total = n if abre == 0 else n - 1
    for s in range(n):
        t = math.radians(abre) + (math.tau - 2 * math.radians(abre)) * (s + (0.5 if abre == 0 else 0)) / total
        a, b = math.sin(t), math.cos(t)
        a, b = math.copysign(abs(a) ** 0.85, a), math.copysign(abs(b) ** 0.85, b)
        pts.append(m @ Vector((a * rx + dx, y, b * (frente if b > 0 else tras))))
    return pts


roupas = {'jaleco': dict(camisa='PlasterSky', calca='ClothNavy', bota='CharLeatherDark'), 'guarda': dict(camisa='ClothNavy', calca='ClothBlack', bota='ClothBlack', colete='MechaGray', capacete='quepe'), 'operario': dict(camisa='JumpOrange', calca='JumpOrange', bota='CharLeatherDark', faixa='LabWhite', capacete='obra'),
          'mergulhador': dict(camisa='ClothBlack', calca='ClothBlack', bota=None, lista='MechaYellow', capacete='mergulho'), 'soldado': dict(camisa='OliveDark', calca='OliveDark', bota='CharLeatherDark', colete='KhakiDark', capacete='aco'), 'paciente': dict(camisa='PlasterMint', calca=None, bota=None)}


@peca
def esqueleto(p, rng, pose='deitado', roupa=None, capacete=None, assento=0.47, mesa=0.75, cor=None, camisa=None, sujo=False):
    r = dict(roupas.get(roupa, {}))
    if cor and 'camisa' in r: r['calca' if roupa == 'jaleco' else 'camisa'] = cor
    if camisa: r['camisa'] = camisa
    capacete = r.get('capacete') if capacete is None else capacete
    jaleco, vestido = roupa == 'jaleco', bool(r)
    deitado, brucos = pose == 'deitado', pose == 'bracos'
    j = lambda a, b: rng.uniform(a, b)
    s1 = rng.choice((-1, 1))
    if deitado:
        bacia, peito, cabeca = ((0, 0.102, -0.08), (0, -90, 0)), (j(-5, 5), -88, j(-4, 4)), (0, -78, 0, s1 * j(15, 50))
        dobrada = rng.random() < 0.65
        pes = {s1: ((s1 * j(0.12, 0.2), 0.066, 0.75), (0, 1, 0.1)), -s1: ((-s1 * j(0.2, 0.3), 0.066, j(0.48, 0.58)), (-s1 * 1.0, 0.35, 0)) if dobrada else ((-s1 * j(0.12, 0.2), 0.066, 0.76), (0, 1, 0.1))}
        maos = {}
        for s in (-1, 1):
            tipo = rng.choice(('lado', 'fora', 'alto')) if s == s1 else rng.choice(('barriga', 'lado', 'fora'))
            maos[s] = {'lado': ((s * j(0.3, 0.38), 0.03, j(-0.1, 0.02)), (s, 0.1, 0.1), (s * 0.1, 0, 1), (0, 1, 0)), 'fora': ((s * j(0.56, 0.62), 0.03, j(-0.42, -0.3)), (s * 0.1, 0.05, 1), (s, 0, 0.2), (0, 1, 0)), 'alto': ((s * j(0.3, 0.4), 0.03, -0.92), (s, 0.1, 0), (-s * 0.2, 0, -1), (0, 1, 0)), 'barriga': ((s * 0.09, 0.262, -0.22), (s, 0.1, 0.3), (-s, -0.18, 0.1), (0, -1, 0))}[tipo]
    elif brucos:
        bacia, peito, cabeca = ((0, 0.1, 0.12), (180, 90, 0)), (180 + s1 * 5, 88, 0), (180, 52, 0, s1 * j(10, 28))
        pes = {s1: ((s1 * 0.16, 0.05, 0.94), (0.0, 1, 0.2)), -s1: ((-s1 * 0.3, 0.05, 0.62), (-s1, 0.1, -0.2))}
        maos = {s1: ((s1 * 0.2, 0.028, -0.93), (s1, 0.2, 0.2), (0, 0, -1), (0, -1, 0)), -s1: ((-s1 * 0.33, 0.028, -0.55), (-s1, 0.2, 0.6), (0.1, 0, -1), (0, -1, 0))}
    elif pose == 'encostado':
        bacia, peito, cabeca = ((0, 0.118, 0.235), (0, -22, 0)), (s1 * 4, -4, s1 * 3), (s1 * 10, 26, s1 * j(6, 16), 0)
        pes = {s1: ((s1 * 0.15, 0.066, 1.02), (0, 1, 0.1)), -s1: ((-s1 * 0.18, 0.076, j(0.62, 0.72)), (-s1 * 0.25, 1, 0.2)) if rng.random() < 0.6 else ((-s1 * 0.2, 0.066, 1.0), (0, 1, 0.1))}
        maos = {s: ((s * j(0.31, 0.36), 0.03, j(0.26, 0.4)), (s, 0.1, -0.5), (s * 0.25, 0, 1), (0, -1, 0)) if rng.random() < 0.6 else ((s * 0.1, 0.218, 0.45), (s, 0.0, -0.3), (-s * 0.6, 0, 0.8), (0, -1, 0)) for s in (-1, 1)}
    elif pose == 'sentado':
        bacia, peito, cabeca = ((0, assento + 0.118, -0.045), (0, -10, 0)), (0, 3, s1 * 4), (s1 * 12, 36, s1 * 10, 0)
        pes = {s: ((s * j(0.12, 0.17), 0.076, 0.36 + j(-0.05, 0.06)), (s * 0.15, 0.4, 1)) for s in (-1, 1)}
        maos = {s: ((s * 0.27, assento - 0.09, j(-0.02, 0.06)), (s, 0, -0.5), (0, -1, 0.05), (-s, 0, 0)) if s == s1 else ((s * 0.1, assento + 0.2, 0.2), (s, 0, -0.3), (-s * 0.5, -0.1, 1), (0, -1, 0)) for s in (-1, 1)}
    else:
        bacia, peito, cabeca = ((0, assento + 0.118, -0.08), (0, 12, 0)), None, None
        pes = {s: ((s * j(0.13, 0.18), 0.076, 0.22 + j(-0.06, 0.06)), (s * 0.15, 0.4, 1)) for s in (-1, 1)}
        maos = {s1: ((s1 * 0.2, mesa + 0.028, 0.66), (s1, 0.1, 0.2), (-s1 * 0.3, 0, 1), (0, -1, 0)), -s1: ((-s1 * 0.06, mesa + 0.028, 0.54), (-s1, 0.1, 0.4), (s1, 0, 0.35), (0, -1, 0))}
    mb = base_de(*bacia)

    def coluna(gp):
        mp = turn(*gp)
        cb, cp = mb.to_3x3() @ Vector((0, 1, 0)), mp.to_3x3() @ Vector((0, 1, 0))
        p0 = mb @ Vector((0, 0.02, -0.052))
        p1 = p0 + cb * 0.11
        p2 = p1 + (cb + cp).normalized() * 0.085
        centro = p2 + cp * 0.125 + mp.to_3x3() @ Vector((0, 0, 0.062))
        mp.translation = centro
        return mp, (p0, p1, p2, centro + mp.to_3x3() @ Vector((0, 0, -0.075)), centro + mp.to_3x3() @ Vector((0, 0.155, -0.045)))
    if peito is None:
        for passo in range(40, 86, 1):
            mp, eixo = coluna((0, passo, 0))
            cima = mp.to_3x3() @ Vector((0, 1, 0))
            ombro = eixo[-1] + (cima + Vector((0, 0, 1))).normalized() * 0.075
            if ombro.y - 0.098 <= mesa + 0.004: break
        cabeca = (0, 88, 0, s1 * 78)
    else: mp, eixo = coluna(peito)
    cima = mp.to_3x3() @ Vector((0, 1, 0))
    giro = turn(*cabeca[:3]) @ turn(cabeca[3])
    nuca = eixo[-1] + (cima + (giro.to_3x3() @ Vector((0, 1, 0)))).normalized() * 0.08
    mc = giro.copy()
    mc.translation = nuca - giro.to_3x3() @ Vector((0, 0, -0.03))
    baixo = min((mc @ Vector(q)).y for q in ((0, 0.05, -0.12), (0.089, 0.06, -0.04), (-0.089, 0.06, -0.04), (0, 0.17, 0), (0.05, -0.095, 0.08), (-0.05, -0.095, 0.08), (0, -0.1, 0.1), (0.07, 0.02, 0.075), (-0.07, 0.02, 0.075)))
    chao = mesa if peito is None else 0.0
    if deitado or brucos or peito is None:
        mc.translation.y += chao + 0.006 - baixo
        nuca = nuca + Vector((0, chao + 0.006 - baixo, 0))
    osso_cor = 'Bone'
    caminho = [eixo[0], eixo[1], eixo[2], eixo[3], eixo[4], (eixo[4] + nuca) / 2 + Vector((0, 0.002, 0)), nuca + giro.to_3x3() @ Vector((0, 0.02, 0))]
    fechada = vestido and not jaleco
    trechos = caminho[4:] if fechada else caminho
    p.cano(trechos, 0.0165, osso_cor, 4)
    comp = [0.0]
    for a, b in zip(trechos, trechos[1:]): comp.append(comp[-1] + (b - a).length)
    n = max(2, round(comp[-1] / 0.045))
    for i in range(n):
        d = (i + 0.5) * comp[-1] / n
        k = next(q for q in range(len(comp) - 1) if comp[q + 1] >= d - 1e-6)
        q = trechos[k].lerp(trechos[k + 1], (d - comp[k]) / max(1e-6, comp[k + 1] - comp[k]))
        u = (trechos[k + 1] - trechos[k]).normalized()
        lado = mp.to_3x3() @ Vector((1, 0, 0))
        w = 0.05 - 0.018 * i / n
        costas = lado.cross(u).normalized()
        if costas.dot(mp.to_3x3() @ Vector((0, 0, -1))) < 0: costas = -costas
        p.aneis([[q + lado * sx * w / 2 + u * h + costas * (0.018 if sz > 0 else -0.02) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for h in (-0.014, 0.014)], osso_cor)
    with p.k.push(mc): caveira(p, 26 if brucos else j(8, 20) if not (peito is None) else 6, osso_cor)
    ombros = {}
    for s in (-1, 1): ombros[s] = mp @ Vector((s * 0.172, 0.118, -0.012))
    if not fechada:
        with p.k.push(mp):
            for i, (y, w, fim, cai) in enumerate(((0.135, 0.088, 168, 0.045), (0.092, 0.122, 170, 0.06), (0.044, 0.138, 170, 0.07), (-0.006, 0.142, 166, 0.075), (-0.056, 0.136, 132, 0.07), (-0.1, 0.12, 108, 0.055))):
                raiz = 0.083 - max(0, y) * 0.194
                for s in (-1, 1):
                    pts = []
                    for q in range(2 if jaleco else 0, 5):
                        t = math.radians(3 + (fim - 3) * q / 4)
                        pts.append((s * (math.sin(t) * w + 0.008), y - cai * q / 4, -0.012 - math.cos(t) * (raiz if t < 1 else 0.09 if t < 1.6 else 0.093 * (0.86 if i == 0 else 1))))
                    fita(p, pts, 0.021, 0.0115, (0, 1, 0), osso_cor)
            p.aneis([[(sx * w, y, z + sz * 0.007) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w, z in ((-0.095, 0.007, 0.088), (-0.06, 0.017, 0.085), (0.06, 0.017, 0.078), (0.105, 0.027, 0.07), (0.122, 0.022, 0.062))], osso_cor)
            for s in (-1, 1):
                p.cano([(s * 0.012, 0.112, 0.066), (s * 0.075, 0.138, 0.05), (s * 0.168, 0.138, -0.012)], 0.0105, osso_cor, 4)
                if not jaleco: p.prisma([(s * 0.05, 0.128), (s * 0.165, 0.138), (s * 0.15, 0.085), (s * 0.075, -0.015)], 'z', -0.105, -0.09, osso_cor)
    if not fechada:
        with p.k.push(mb):
            p.aneis([[(sx * w, y, z + sz * 0.018) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w, z in ((-0.055, 0.012, -0.06), (0.0, 0.032, -0.072), (0.055, 0.042, -0.06))], osso_cor)
            if not jaleco:
                for s in (-1, 1):
                    grade = [[(s * x, y, z) for x, y, z in linha] for linha in (((0.03, 0.1, -0.082), (0.098, 0.125, -0.052), (0.145, 0.105, 0.008), (0.135, 0.058, 0.056)), ((0.026, 0.045, -0.082), (0.075, 0.05, -0.055), (0.112, 0.04, 0.0), (0.108, 0.02, 0.048)), ((0.03, -0.005, -0.068), (0.07, -0.015, -0.04), (0.098, -0.02, 0.0), (0.085, -0.02, 0.04)))]
                    p.folha(grade, osso_cor, 0.014)
                    p.cano([(s * 0.088, -0.012, 0.022), (s * 0.05, -0.028, 0.058), (0, -0.045, 0.062)], [0.016, 0.0105, 0.014], osso_cor, 4)
                    p.cano([(s * 0.088, -0.02, -0.006), (s * 0.062, -0.088, -0.02), (s * 0.03, -0.075, 0.03), (s * 0.006, -0.05, 0.056)], [0.018, 0.0175, 0.01, 0.01], osso_cor, 4)
    joelhos, cotovelos = {}, {}
    for s in (-1, 1):
        quadril = mb @ Vector((s * 0.098, -0.028, 0.004))
        joelho, tornozelo = dobra(quadril, pes[s][0], 0.42, 0.4, pes[s][1])
        joelhos[s] = (quadril, joelho, tornozelo)
        if not r.get('calca'):
            osso(p, quadril, joelho, 0.0175, osso_cor, 5)
            osso(p, joelho, tornozelo, 0.0155, osso_cor, 5)
            u = (tornozelo - joelho).normalized()
            frente = (joelho - (quadril + tornozelo) / 2)
            frente = frente.normalized() if frente.length > 0.01 else Vector((0, 1, 0))
            lado = u.cross(frente).normalized() * s * (1 if not brucos else -1)
            p.cano([joelho + u * 0.035 + lado * 0.026, joelho.lerp(tornozelo, 0.5) + lado * 0.031, tornozelo + lado * 0.02], [0.0115, 0.007, 0.0115], osso_cor, 4)
            p.cano([joelho + frente * 0.018, joelho + frente * 0.04], [0.02, 0.013], osso_cor, 5)
        u = (tornozelo - joelho).normalized()
        if deitado or pose == 'encostado': aponta = (Vector((s * 0.35, 1, 0.12)) if abs(u.y) < 0.55 else Vector((s * 0.2, 0, 1)))
        elif brucos: aponta = Vector((s * 0.25, -0.12, 1)) if abs(u.z) > 0.6 else Vector((s * 0.5, -0.1, 1))
        else: aponta = Vector((s * 0.18, 0, 1))
        sola = -u if abs(aponta.normalized().dot(u)) < 0.9 else Vector((0, 1, 0))
        if pose in ('sentado', 'mesa') or (pose == 'encostado' and abs(u.y) >= 0.55): sola, tornozelo = Vector((0, 1, 0)), Vector((tornozelo.x, 0.076, tornozelo.z))
        if brucos: sola = Vector((0, -1, 0))
        joelhos[s] = (quadril, joelho, tornozelo)
        if r.get('bota'): calcado(p, tornozelo, aponta, sola, r['bota'])
        elif capacete == 'mergulho':
            calcado(p, tornozelo, aponta, sola, 'ClothBlack', 0.05, 'ClothBlack')
            z = aponta.normalized()
            y = (sola - z * sola.dot(z)).normalized()
            x = y.cross(z)
            p.folha([[tornozelo + x * a * w + y * (-0.035 + 0.006 * (1 - abs(a))) + z * c for a in (-1, -0.33, 0.33, 1)] for c, w in ((0.05, 0.062), (0.15, 0.066), (0.28, 0.09), (0.42, 0.1))], 'MechaYellow', 0.014)
        else: pe(p, tornozelo, aponta, sola)
        alvo_, polo, direcao, palma = maos[s]
        cotovelo, pulso = dobra(ombros[s], alvo_, 0.285, 0.255, polo)
        cotovelos[s] = (ombros[s], cotovelo, pulso)
        manga = vestido
        curta = roupa == 'paciente'
        if not manga or curta:
            if not curta:
                osso(p, ombros[s], cotovelo, 0.0148, osso_cor, 5, 1.1)
                p.bola(ombros[s] - (cotovelo - ombros[s]).normalized() * 0.006 + (mp.to_3x3() @ Vector((0, 0.006, 0))), 0.0275, osso_cor, 0)
            else: osso(p, ombros[s].lerp(cotovelo, 0.55), cotovelo, 0.0148, osso_cor, 5, 1.0)
            v = (pulso - cotovelo).normalized()
            o = v.cross(Vector(palma)).normalized() * 0.0135
            for q in (-1, 1): p.cano([cotovelo + o * q * 0.7 - v * 0.018, cotovelo.lerp(pulso, 0.3) + o * q * 1.15, cotovelo.lerp(pulso, 0.75) + o * q * 1.1, pulso + o * q * 0.8 + v * 0.008], [0.0125, 0.0085, 0.0085, 0.0115], osso_cor, 4)
        mao(p, pulso, direcao, palma, osso_cor if roupa not in ('mergulhador',) else 'ClothBlack', 0.3 if palma[1] <= 0 else 0.5, 1.0, s)
    if vestido: veste(p, rng, r, roupa, pose, mb, mp, mc, joelhos, cotovelos, eixo, chao if peito is not None else -1)
    if capacete:
        with p.k.push(mc):
            if capacete == 'obra':
                with p.frame(0, 0.088, -0.012, 0, -6, 0, 0.92): capacete_obra(p)
            elif capacete == 'aco': p.torno([(0.118, 0.06), (0.122, 0.09), (0.108, 0.145), (0.07, 0.186), (0.02, 0.2)], 'OliveDark', 10, (0, 0, -0.01))
            elif capacete == 'quepe':
                p.torno([(0.098, 0.1), (0.1, 0.135), (0.126, 0.17), (0.118, 0.186), (0.03, 0.194)], lambda i, s: 'ClothBlack' if i == 0 else r.get('camisa', 'ClothNavy'), 10, (0, 0, -0.012))
                p.folha([[(x, 0.108 - abs(x) * 0.12 - q * 0.02, 0.07 + (0.055 * (1 - (x / 0.085) ** 2) + 0.012) * q) for x in (-0.085, -0.05, 0, 0.05, 0.085)] for q in (0, 1)], 'Black', 0.008)
                p.prisma([(0, 0.137), (0.016, 0.153), (0, 0.17), (-0.016, 0.153)], 'z', 0.085, 0.108, 'Brass')
            elif capacete == 'mergulho':
                p.aneis([[(sx * w, 0.042 + sy * h, z - abs(sx) * 0.018) for sx, sy in ((-0.7, -1), (0.7, -1), (1, -0.4), (1, 0.6), (0.7, 1), (-0.7, 1), (-1, 0.6), (-1, -0.4))] for z, w, h in ((0.082, 0.078, 0.038), (0.13, 0.082, 0.042), (0.13, 0.068, 0.03), (0.118, 0.066, 0.028))], 'ClothBlack')
                p.aneis([[(sx * w, 0.042 + sy * h, z) for sx, sy in ((-0.7, -1), (0.7, -1), (1, -0.4), (1, 0.6), (0.7, 1), (-0.7, 1), (-1, 0.6), (-1, -0.4))] for z, w, h in ((0.119, 0.062, 0.027), (0.123, 0.062, 0.027))], 'Glass', em='v')
                p.cano([(math.sin(t) * 0.094, 0.05, -0.02 + math.cos(t) * 0.108) for t in [math.radians(55 + q * 31.25) for q in range(9)]], 0.009, 'ClothBlack', 4)
    for tag in 'kgv':
        for v in getattr(p, tag).bm.verts:
            if v.co.y < 0.004 and (deitado or brucos or pose == 'encostado'): v.co.y = 0.004 + (v.co.y - 0.004) * 0.04
            if peito is None and v.co.y < mesa + 0.004 and v.co.z > 0.3 and v.co.y > mesa - 0.12: v.co.y = mesa + 0.004
    p.ponto('mao', *(cotovelos[s1][2] + Vector((s1 * 0.12, 0, 0.05))))
    p.ponto('lado', s1 * 0.42 if not (pose in ('sentado', 'mesa')) else s1 * 0.4, 0.004, 0.05 if deitado or brucos else 0.35)
    p.ponto('peito', *(mp @ Vector((0, -0.02, 0.14))))
    p.marcas.append(('corpo', Vector((0, 0.05, 0)), 0, (0, 0, 0), pose))


def capacete_obra(p, cor='MechaYellow'):
    p.torno([(0.128, 0.0), (0.13, 0.03), (0.118, 0.08), (0.075, 0.125), (0.02, 0.138)], cor, 10)
    p.prisma([(math.cos(math.radians(t)) * 0.148, math.sin(math.radians(t)) * (0.19 if 0 < t < 180 else 0.148)) for t in range(0, 360, 30)], 'y', 0.0, 0.014, cor)
    p.bloco(-0.018, 0.06, -0.11, 0.018, 0.147, 0.11, cor, 0.012)


def veste(p, rng, r, roupa, pose, mb, mp, mc, pernas, bracos, eixo, chao):
    jaleco = roupa == 'jaleco'
    camisa, calca = r['camisa'], r.get('calca')
    meio = (mb.translation + mp.translation) / 2
    giro = mb.to_quaternion().slerp(mp.to_quaternion(), 0.5).to_matrix().to_4x4()
    giro.translation = eixo[2] + giro.to_3x3() @ Vector((0, -0.02, 0.055))
    corpo = [(mb, -0.07, 0.142, 0.085, 0.088), (mb, 0.06, 0.15, 0.09, 0.094), (giro, 0.0, 0.128, 0.07, 0.078), (mp, -0.085, 0.148, 0.098, 0.106), (mp, 0.03, 0.158, 0.1, 0.112), (mp, 0.11, 0.176, 0.082, 0.1), (mp, 0.152, 0.12, 0.068, 0.082), (mp, 0.182, 0.056, 0.058, 0.062)]
    if calca:
        topo = [aro_corpo(m, y, rx * 1.01, f * 1.01, t * 1.01, 10) for m, y, rx, f, t in ((mb, -0.075, 0.13, 0.078, 0.08), (mb, -0.02, 0.152, 0.092, 0.096), (mb, 0.075, 0.147, 0.09, 0.094))]
        p.aneis(topo, calca, liso=True)
        for s, (quadril, joelho, tornozelo) in pernas.items():
            sobe = quadril + (quadril - joelho).normalized() * 0.03
            fim = joelho.lerp(tornozelo, 0.88)
            p.cano([sobe, quadril.lerp(joelho, 0.5), joelho, joelho.lerp(tornozelo, 0.45), fim], [0.082, 0.07, 0.058, 0.055, 0.06], calca, 7)
            if r.get('faixa'):
                q, u = joelho.lerp(tornozelo, 0.5), (tornozelo - joelho).normalized()
                p.cano([q - u * 0.022, q + u * 0.022], 0.0655, r['faixa'], 7)
            if roupa == 'soldado':
                q, u = quadril.lerp(joelho, 0.62), (joelho - quadril).normalized()
                p.cano([q - u * 0.05, q + u * 0.05], 0.074, 'OliveLight', 7)
    if not jaleco:
        inicio = 1 if calca else 0
        aros = corpo if not calca else [(mb, 0.03, 0.156, 0.097, 0.101)] + corpo[1:]
        p.aneis([aro_corpo(m, y, rx, f, t, 12) for m, y, rx, f, t in aros], camisa, liso=True)
        if roupa == 'paciente':
            for s, (quadril, joelho, _) in pernas.items(): p.cano([quadril + (quadril - joelho).normalized() * 0.04, quadril.lerp(joelho, 0.6)], [0.085, 0.092], camisa, 8)
    else:
        aberto = 34
        linhas = []
        for m, y, rx, f, t in (corpo[7], corpo[6], corpo[5], corpo[4], corpo[3], corpo[2], corpo[1]): linhas.append(aro_corpo(m, y, rx * 1.03 + 0.012, f + 0.016, t + 0.022, 13, aberto if y < 0.15 else 24))
        base = aro_corpo(mb, 0.06, 0.17, 0.106, 0.116, 13, aberto)
        desce = mb.to_3x3() @ Vector((0, -1, 0))
        centro = mb @ Vector((0, 0.06, 0))
        if pose in ('deitado', 'bracos'):
            for d, k, a in ((0.2, 1.26, 6), (0.42, 1.42, 12)): linhas.append([centro + desce * (d + 0.02 * math.sin(i * 2.3)) + (q - centro) * k + (q - centro).normalized() * 0.014 * (-1) ** i for i, q in enumerate(aro_corpo(mb, 0.06, 0.17, 0.106, 0.116, 13, aberto + a))])
        else:
            frente = mb.to_3x3() @ Vector((0, 0, 1))
            plano = Vector((frente.x, 0, frente.z)).normalized()
            for d, k in ((0.07, 1.12), (0.16, 1.3)):
                linha = []
                for i, q in enumerate(base):
                    o = q - centro
                    z = o.dot(plano)
                    alvo_ = q + desce * d + Vector((o.x, 0, 0)) * (k - 1) * 2.2 + plano * (0.16 if z > 0.02 else -0.06) * d / 0.16
                    if pose == 'encostado': alvo_.y = max(alvo_.y, 0.008 + 0.012 * (i % 2))
                    else: alvo_.y = max(alvo_.y, mb.translation.y - 0.098 + 0.01 * (i % 2)) if abs(o.x) < 0.2 and z < 0.12 else alvo_.y
                    linha.append(alvo_)
                linhas.append(linha)
        p.folha(linhas, 'LabWhite', 0.01, avesso='WinterShade')
        with p.k.push(mp):
            for s in (-1, 1):
                p.folha([[(s * 0.03, 0.188, 0.066), (s * 0.075, 0.176, 0.04)], [(s * 0.055, 0.1, 0.112), (s * 0.112, 0.112, 0.092)], [(s * 0.076, 0.01, 0.119), (s * 0.098, 0.02, 0.114)]] if s > 0 else [[(s * 0.075, 0.176, 0.04), (s * 0.03, 0.188, 0.066)], [(s * 0.112, 0.112, 0.092), (s * 0.055, 0.1, 0.112)], [(s * 0.098, 0.02, 0.114), (s * 0.076, 0.01, 0.119)]], 'WinterShade', 0.01, False)
            p.caixa((0.108, 0.01, 0.1), (0.06, 0.07, 0.012), 'WinterShade', rot=(46, 0, 0))
            p.caixa((0.112, 0.052, 0.1), (0.01, 0.05, 0.01), 'ClothBlue', rot=(46, 0, 0))
            p.caixa((-0.108, 0.015, 0.103), (0.042, 0.058, 0.012), 'LabTeal', rot=(-46, 0, 0))
    manga = 'LabWhite' if jaleco else camisa
    for s, (ombro, cotovelo, pulso) in bracos.items():
        dentro = ombro + (mp @ Vector((s * 0.1, 0.105, -0.008)) - ombro) * 0.8
        if roupa == 'paciente': p.cano([dentro, ombro, ombro.lerp(cotovelo, 0.62)], [0.06, 0.066, 0.07], manga, 7, 0.02)
        else: p.cano([dentro, ombro, ombro.lerp(cotovelo, 0.5), cotovelo, cotovelo.lerp(pulso, 0.5), cotovelo.lerp(pulso, 0.93)], [0.056, 0.06, 0.05, 0.046, 0.043, 0.047], manga, 7)
        if r.get('faixa') or roupa == 'soldado' or r.get('lista'):
            q, u = ombro.lerp(cotovelo, 0.55), (cotovelo - ombro).normalized()
            p.cano([q - u * 0.02, q + u * 0.02], 0.0585, r.get('faixa') or r.get('lista') or 'OliveLight', 7)
    if r.get('faixa') or r.get('lista'):
        c = r.get('faixa') or r['lista']
        p.aneis([aro_corpo(mp, y, 0.1625, 0.106, 0.118, 12) for y in (-0.03, 0.02)], c, liso=True)
    if r.get('colete'):
        c = r['colete']
        p.aneis([aro_corpo(m, y, rx + 0.017, f + 0.017, t + 0.016, 12) for m, y, rx, f, t in ((mp, -0.12, 0.142, 0.092, 0.1), corpo[3], corpo[4], (mp, 0.1, 0.13, 0.08, 0.1), (mp, 0.14, 0.09, 0.062, 0.085))], c, liso=True)
        with p.k.push(mp):
            for x in (-0.075, 0.0, 0.075): p.caixa((x, -0.055, 0.122 - abs(x) * 0.12), (0.062, 0.085, 0.034), tom(c), 0.006, (x * 260, 0, 0))
            p.caixa((0.08, 0.055, 0.11), (0.035, 0.07, 0.03), 'ClothBlack', 0.005, (22, 0, 0))
            p.cano([(0.09, 0.085, 0.11), (0.092, 0.15, 0.1)], 0.005, 'ClothBlack', 4)
            if roupa == 'guarda':
                p.caixa((-0.075, 0.05, 0.112), (0.09, 0.03, 0.01), 'EyeWhite', rot=(-20, 0, 0))
    if roupa in ('guarda', 'soldado', 'operario', 'mergulhador'):
        c = 'ClothBlack' if roupa != 'mergulhador' else 'MetalPlateDark'
        p.aneis([aro_corpo(mb, y, 0.1645, 0.1055, 0.11, 12) for y in (0.035, 0.072)], c, liso=True)
        with p.k.push(mb):
            p.caixa((0, 0.053, 0.108), (0.05, 0.042, 0.016), 'Brass' if roupa != 'mergulhador' else 'MetalLight', 0.004)
            if roupa in ('guarda', 'soldado'):
                p.caixa((0.166, 0.0, 0.01), (0.035, 0.13, 0.07), 'CharLeatherDark', 0.008)
                p.caixa((0.17, 0.075, 0.004), (0.022, 0.05, 0.036), 'MetalDark', 0.005)
            elif roupa == 'operario':
                p.caixa((-0.165, 0.02, 0.0), (0.035, 0.1, 0.1), 'CharLeatherDark', 0.008)
                p.cano([(-0.165, 0.05, 0.02), (-0.165, 0.13, 0.03)], 0.011, 'HullRed', 5)
            else:
                for s in (-1, 1): p.caixa((s * 0.1, 0.053, 0.088), (0.06, 0.05, 0.035), 'LeadGray', 0.006, (s * 40, 0, 0))
