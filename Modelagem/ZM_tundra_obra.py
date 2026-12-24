from ZONAS_kit import *
from ZM_tundra_grade import *

reservas, colocados, falhas = [], [], []


def zera():
    reservas.clear()
    colocados.clear()
    falhas.clear()


def ergue(planta, prefixo='a_', externo='marco_fora'):
    feitos = []
    for nome, ((xs, ys, zs), quads) in planta.faces().items():
        k = Kit('malha;' + (externo if nome == 'fora' else prefixo + nome))
        pontos = {}
        for cantos, cor in quads:
            vs = []
            for c in cantos:
                if c not in pontos: pontos[c] = k.bm.verts.new((xs[c[0]], ys[c[1]], zs[c[2]]))
                vs.append(pontos[c])
            f = k.bm.faces.new(vs)
            f.material_index = k.slot(cor)
        k.bm.normal_update()
        bmesh.ops.dissolve_limit(k.bm, angle_limit=0.01, use_dissolve_boundaries=False, verts=k.bm.verts, edges=k.bm.edges, delimit={'MATERIAL'})
        k.bake()
        shell(None, externo if nome == 'fora' else prefixo + nome)
        feitos.append(nome)
    return feitos


def reserva(caixa, nome): reservas.append((caixa, nome))


def reserva_vaos(planta, folga=0.95):
    for v in planta.vaos:
        c = v.caixa
        if v.tipo in ('janela', 'vidro'):
            e = 0.12
            reserva((c[0] - e, c[1] + e, c[2], c[3], c[4], c[5]) if v.eixo == 'x' else (c[0], c[1], c[2], c[3], c[4] - e, c[5] + e), 'janela %s-%s' % (v.a, v.b))
            continue
        e = min(1.6, max(folga, v.largura * 0.55))
        reserva((c[0] - e, c[1] + e, c[2], c[3], c[4], c[5]) if v.eixo == 'x' else (c[0], c[1], c[2], c[3], c[4] - e, c[5] + e), 'porta %s-%s' % (v.a, v.b))


def moldura(k, v, e=0.08, sai=0.045, cor=None, soleira=True):
    c, cor = v.caixa, cor or v.cor
    x, y, z = v.centro
    larg, alt, fundo = v.largura, v.altura, v.fundo
    with k.frame(x, c[2], z, 90 if v.eixo == 'x' else 0):
        borda = 0.09
        for s in (-1, 1):
            for lado in (-1, 1): k.box((s * (larg / 2 + borda / 2 - 0.02), (alt + borda) / 2, lado * (fundo / 2 + sai / 2 - 0.004)), (borda + 0.04, alt + borda, sai + 0.008), cor, bevel=0.012)
            k.box((s * (larg / 2 - e / 2 + 0.01), alt / 2 - 0.01, 0), (e, alt - 0.02, fundo + 0.02), cor)
        for lado in (-1, 1): k.box((0, alt + borda / 2 - 0.02, lado * (fundo / 2 + sai / 2 - 0.004)), (larg - 0.04, borda + 0.04, sai + 0.004), cor, bevel=0.012)
        k.box((0, alt - e / 2 + 0.01, 0), (larg - e * 2 + 0.02, e, fundo + 0.02), cor)
        if soleira: k.box((0, 0.004, 0), (larg - e * 2 + 0.02, 0.012, fundo + 0.04), 'MetalPlateDark')


def janela(k, vidro, v, nx=None, ny=None, quebra=0.45, semente=1, cheio=False, cor=None):
    c, cor = v.caixa, cor or v.cor
    rng = random.Random(semente)
    x, y, z = v.centro
    larg, alt, fundo = v.largura, v.altura, v.fundo
    with k.frame(x, c[2], z, 90 if v.eixo == 'x' else 0):
        e = 0.07
        prof = min(fundo + 0.08, 0.62)
        for s in (-1, 1): k.box((s * (larg / 2 - e / 2 + 0.01), alt / 2, 0), (e, alt + 0.02, prof), cor)
        k.box((0, alt - e / 2 + 0.01, 0), (larg - e * 2 + 0.02, e, prof), cor)
        k.box((0, e / 2 - 0.01, 0), (larg - e * 2 + 0.02, e, prof), cor)
        for lado in (-1, 1): k.box((0, -0.03, lado * (fundo / 2 + 0.05)), (larg + 0.16, 0.06, 0.11), cor, bevel=0.012)
        nx, ny = nx or max(1, round(larg / 1.0)), ny or max(1, round(alt / 1.0))
        w, h = (larg - e * 2) / nx, (alt - e * 2) / ny
        for i in range(1, nx): k.box((-larg / 2 + e + i * w, alt / 2, 0), (0.05, alt - e * 2 + 0.01, 0.07), cor)
        for i in range(1, ny): k.box((0, e + i * h, 0), (larg - e * 2 + 0.01, 0.05, 0.06), cor)
        if quebra < 2: k.solid(k.m, [(sx * larg / 2, q, sz * 0.05) for sx in (-1, 1) for q in (0, alt) for sz in (-1, 1)])
        vidro.push(k.m)
        for i in range(nx):
            for j in range(ny):
                x0, x1, y0, y1 = -larg / 2 + e + i * w + 0.02, -larg / 2 + e + (i + 1) * w - 0.02, e + j * h + 0.02, e + (j + 1) * h - 0.02
                if cheio:
                    vidro.box(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, 0.03), 'Glass')
                    continue
                r = rng.random()
                if r < quebra * 0.55: continue
                pts = [(x0, y0, 0), (x1, y0, 0), (x1, y1, 0), (x0, y1, 0)]
                if r < quebra:
                    m = rng.uniform(0.25, 0.75)
                    pts = [(x0, y0, 0), (x1, y0, 0), (x1, y0 + (y1 - y0) * rng.uniform(0.3, 0.9), 0), (x0 + (x1 - x0) * m, y0 + (y1 - y0) * rng.uniform(0.2, 0.45), 0), (x0, y0 + (y1 - y0) * rng.uniform(0.5, 0.95), 0)]
                vidro.face(pts, 'Glass', False, True)
        vidro.stack.pop()


def folha(k, larg, alt, cor='LabTeal', visor=True, vidro=None, barra=True):
    e = 0.055
    if visor:
        a, b, c, d = larg * 0.28, larg * 0.72, alt * 0.58, alt * 0.84
        for lo, hi in (((0, 0), (larg, c)), ((0, d), (larg, alt)), ((0, c), (a, d)), ((b, c), (larg, d))): k.box(((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, 0), (hi[0] - lo[0], hi[1] - lo[1], e), cor)
        for q in (a, b): k.box((q, (c + d) / 2, 0), (0.03, d - c + 0.03, e + 0.02), 'MetalDark')
        for q in (c, d): k.box(((a + b) / 2, q, 0), (b - a - 0.03, 0.03, e + 0.02), 'MetalDark')
        if vidro:
            vidro.push(k.m)
            vidro.box(((a + b) / 2, (c + d) / 2, 0), (b - a - 0.03, d - c - 0.03, 0.012), 'Glass')
            vidro.stack.pop()
    else: k.box((larg / 2, alt / 2, 0), (larg, alt, e), cor, bevel=0.01)
    for s in (-1, 1):
        k.box((larg / 2, 0.14, s * (e / 2 + 0.004)), (larg - 0.06, 0.24, 0.012), 'MetalPlate')
        if barra:
            k.tube((larg - 0.16, 1.02, s * (e / 2 + 0.05)), (0.18, 1.02, s * (e / 2 + 0.05)), 0.016, None, 6, 'MetalLight')
            for q in (larg - 0.16, 0.18): k.tube((q, 1.02, s * e / 2), (q, 1.02, s * (e / 2 + 0.05)), 0.02, None, 6, 'MetalDark')
    for q in (0.25, alt / 2, alt - 0.25): k.tube((0, q - 0.07, 0), (0, q + 0.07, 0), 0.035, None, 7, 'MetalDark')


def porta_aberta(k, vidro, v, cor='LabTeal', dupla=False, angulo=(96, 100), lado=1, bate=1, visor=True):
    c = v.caixa
    x, y, z = v.centro
    e = 0.08
    livre = v.largura - e * 2 - 0.02
    n = 2 if dupla else 1
    with k.frame(x, c[2] + 0.02, z, 90 if v.eixo == 'x' else 0):
        for i in range(n):
            s = (-1, 1)[i] if dupla else bate
            larg = livre / n - 0.01
            with k.frame(s * (livre / 2), 0, lado * (v.fundo / 2 + 0.06), (180 if s > 0 else 0) - s * lado * angulo[i % len(angulo)] * (1 if s > 0 else 1)):
                folha(k, larg, v.altura - e - 0.05, cor, visor, vidro)
                k.solid(k.m, [(p, q, r) for p in (0, larg) for q in (0, v.altura - e) for r in (-0.04, 0.04)])


def degraus(k, x, z, yaw, y0, y1, larg=1.4, piso=0.28, cor='Concrete', lado='ConcreteDark', nariz='Hazard', cheio=False, passa=True):
    n = max(2, math.ceil((y1 - y0) / 0.19 - 1e-6))
    r = (y1 - y0) / n
    comp = n * piso
    esp = 0.16
    with k.frame(x, y0, z, yaw):
        topo = []
        for i in range(n): topo += [(i * piso, i * r), (i * piso, (i + 1) * r)]
        topo.append((comp, n * r))
        if cheio: baixo = [(comp, 0.0), (0.0, 0.0)]
        else: baixo = [(comp, n * r - r - esp), (comp - piso * 0.2, n * r - r - esp - 0.02), (piso * (1.2 + esp / r), 0.0), (0.0, 0.0)]
        if not cheio: baixo = [(comp, n * r - esp - r * 0.55), (piso * 1.9, 0.0)]
        perfil = topo + baixo
        m = len(perfil)
        esq = [k.vert((-larg / 2, q[1], q[0])) for q in perfil]
        dir_ = [k.vert((larg / 2, q[1], q[0])) for q in perfil]
        faces = []
        for i in range(m):
            j = (i + 1) % m
            if (Vector(perfil[i]) - Vector(perfil[j])).length < 1e-5: continue
            f = k.bm.faces.new([esq[i], esq[j], dir_[j], dir_[i]])
            f.material_index = k.slot(cor if i < len(topo) - 1 and i % 2 == 1 else lado)
            faces.append(f)
        for lista in (esq, dir_):
            f = k.bm.faces.new(lista)
            f.material_index = k.slot(lado)
            faces.append(f)
        k.closed(faces)
        if nariz:
            for i in range(n): k.box((0, (i + 1) * r + 0.0, i * piso + 0.02), (larg - 0.05, 0.018, 0.054), nariz)
        k.solid(k.m, [(s * larg / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -0.14), (y1 - y0, comp - piso * 0.35), (y1 - y0, comp), (y1 - y0 - 0.45, comp), (-0.02, 0.6))])
        if passa:
            spot_at(k, 'passa', (0, 0, -0.55), 0, (larg - 0.3, 2.05, 1.0), 'pe da escada')
            spot_at(k, 'passa', (0, y1 - y0, comp + 0.5), 0, (larg - 0.3, 2.05, 0.9), 'alto da escada')
    return comp


def corrimao(k, a, b, h=1.0, cor='Hazard', poste='MetalPlateDark', vao=1.25, solido=True, rodape=True, tela=None, pontas=(True, True)):
    a, b = Vector(a), Vector(b)
    d = b - a
    plano = math.hypot(d.x, d.z)
    n = max(1, round(plano / vao))
    up = Vector((0, 1, 0))
    for i in range(n + 1):
        if i == 0 and not pontas[0] or i == n and not pontas[1]: continue
        p = a.lerp(b, i / n)
        k.tube(p - up * (0.02 if abs(d.y) < 0.05 else 0.16), p + up * h, 0.024, None, 6, poste)
        if abs(d.y) < 0.05: k.box(tuple(p + up * 0.008), (0.086, 0.03, 0.086), poste, (math.degrees(math.atan2(d.x, d.z)), 0, 0))
    k.tube(a + up * h, b + up * h, 0.032, None, 8, cor)
    k.tube(a + up * h * 0.53, b + up * h * 0.53, 0.018, None, 6, cor)
    if rodape and abs(d.y) < 0.05:
        with k.frame((a.x + b.x) / 2, a.y, (a.z + b.z) / 2, math.degrees(math.atan2(d.x, d.z)) - 90): k.box((0, 0.075, 0), (plano, 0.11, 0.012), poste)
    if tela:
        with k.frame((a.x + b.x) / 2, a.y, (a.z + b.z) / 2, math.degrees(math.atan2(d.x, d.z)) - 90): k.box((0, h * 0.52, 0), (plano - 0.05, h * 0.62, 0.015), tela)
    if solido:
        s = Vector((d.z, 0, -d.x)).normalized() * 0.04
        k.solid(k.m, [p + s * q + up * y for p in (a, b) for q in (-1, 1) for y in (0, h)])


def escada_dupla(k, x, z, yaw, y0, y1, larg=1.6, vao=0.18, cor='Concrete', lado='ConcreteDark', patamar=1.75, guia='Hazard'):
    meio = (y0 + y1) / 2
    p = (larg + vao) / 2
    n = max(2, math.ceil((meio - y0) / 0.19 - 1e-6))
    comp = n * 0.28
    with k.frame(x, 0, z, yaw):
        degraus(k, -p, 0, 0, y0, meio, larg, 0.28, cor, lado)
        k.box((0, meio - 0.085, comp + patamar / 2), (larg * 2 + vao, 0.17, patamar), lado, solid=True, top=cor)
        with k.frame(p, 0, comp, 180): degraus(k, 0, 0, 0, meio, y1, larg, 0.28, cor, lado)
        i = vao / 2 + 0.05
        corrimao(k, (-i, y0 + 0.19, 0.19), (-i, meio + 0.02, comp - 0.07), 0.95, guia, rodape=False)
        corrimao(k, (i, meio + 0.19, comp - 0.19), (i, y1 + 0.02, 0.07), 0.95, guia, rodape=False)
    return comp + patamar


def passarela(k, x0, x1, z0, z1, y, cor='MetalPlate', borda='MetalPlateDark', guarda=(), vigas=True, t=0.08, furos=()):
    laje(k, x0, x1, z0, z1, y, t, cor, furos, teto=borda, lado=borda)
    longo = 'x' if x1 - x0 >= z1 - z0 else 'z'
    if vigas:
        for s in (0.12, 0.88):
            if longo == 'x': k.box(((x0 + x1) / 2, y - t - 0.1, z0 + (z1 - z0) * s), (x1 - x0 - 0.02, 0.2, 0.1), borda)
            else: k.box((x0 + (x1 - x0) * s, y - t - 0.1, (z0 + z1) / 2), (0.1, 0.2, z1 - z0 - 0.02), borda)
        n = int((x1 - x0 if longo == 'x' else z1 - z0) / 1.6)
        for i in range(1, n):
            if longo == 'x': k.box((x0 + (x1 - x0) * i / n, y - t - 0.05, (z0 + z1) / 2), (0.06, 0.1, (z1 - z0) * 0.74), borda)
            else: k.box(((x0 + x1) / 2, y - t - 0.05, z0 + (z1 - z0) * i / n), ((x1 - x0) * 0.74, 0.1, 0.06), borda)
    for lado, *trecho in guarda:
        e = 0.05
        ini, fim = trecho if trecho else (None, None)
        if lado in ('z0', 'z1'):
            zz = z0 + e if lado == 'z0' else z1 - e
            corrimao(k, (x0 + e if ini is None else ini, y, zz), (x1 - e if fim is None else fim, y, zz))
        else:
            xx = x0 + e if lado == 'x0' else x1 - e
            corrimao(k, (xx, y, z0 + e if ini is None else ini), (xx, y, z1 - e if fim is None else fim))


def viga_i(k, a, b, alt=0.4, larg=0.2, cor='MetalPlateDark', alma=0.05, aba=0.05):
    a, b = Vector(a), Vector(b)
    d = b - a
    yaw = math.degrees(math.atan2(d.x, d.z))
    pitch = -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
    m = (a + b) / 2
    with k.frame(m.x, m.y, m.z, yaw, pitch):
        k.box((0, alt / 2 - aba / 2, 0), (larg, aba, d.length), cor)
        k.box((0, -alt / 2 + aba / 2, 0), (larg, aba, d.length), cor)
        k.box((0, 0, 0), (alma, alt - aba * 2 + 0.004, d.length), cor)


def pilar_i(k, x, z, y0, y1, yaw=0, tam=0.42, cor='MetalPlateDark', solido=True, base=True):
    with k.frame(x, y0, z, yaw):
        h = y1 - y0
        e = 0.03 if base else -0.03
        for s in (-1, 1): k.box((0, (h + e) / 2, s * (tam / 2 - 0.03)), (tam, h - e, 0.06), cor)
        k.box((0, (h + e) / 2, 0), (0.06, h - e, tam - 0.115), cor)
        if base:
            k.box((0, 0.03, 0), (tam + 0.26, 0.06, tam + 0.26), 'MetalDark', bevel=0.012)
            for sx in (-1, 1):
                for sz in (-1, 1): k.tube((sx * (tam / 2 + 0.07), 0.05, sz * (tam / 2 + 0.07)), (sx * (tam / 2 + 0.07), 0.11, sz * (tam / 2 + 0.07)), 0.03, None, 6, 'MetalLight')
        if solido: k.solid(k.m, [(sx * tam / 2, y, sz * tam / 2) for sx in (-1, 1) for y in (0, h) for sz in (-1, 1)])


def trelica(k, a, b, alt=1.6, cor='MetalPlateDark', n=None, r=0.07):
    a, b = Vector(a), Vector(b)
    d = b - a
    n = n or max(2, round(d.length / 1.9))
    n += n % 2
    desce = Vector((0, -alt, 0))
    viga_i(k, a, b, 0.22, 0.2, cor, 0.05, 0.04)
    viga_i(k, a + desce, b + desce, 0.18, 0.18, cor, 0.05, 0.04)
    for i in range(n):
        p, q = a.lerp(b, i / n), a.lerp(b, (i + 1) / n)
        if i % 2 == 0: k.tube(p, q + desce, r * 0.8, None, 5, cor, smooth=False)
        else: k.tube(p + desce, q, r * 0.8, None, 5, cor, smooth=False)
        if i: k.tube(p, p + desce, r * 0.6, None, 5, cor, smooth=False)


def monte(k, x, z, r, h, y=0.0, cor='Snow', semente=1, sombra='SnowMid', lados=14):
    rng = random.Random(semente)
    fases = [rng.random() * math.tau for _ in range(3)]
    raio = lambda a, q: r * q * (1 + 0.16 * math.sin(2 * a + fases[0]) + 0.09 * math.sin(3 * a + fases[1]))
    perfil = [(1.0, -0.06), (0.93, 0.07), (0.72, 0.42), (0.42, 0.82), (0.16, 0.98)]
    aneis = [[(x + math.cos(math.tau * s / lados) * raio(math.tau * s / lados, q), y + (h * v * (1 + 0.1 * math.sin(math.tau * s / lados * 2 + fases[2])) if v > 0 else v), z + math.sin(math.tau * s / lados) * raio(math.tau * s / lados, q)) for s in range(lados)] for q, v in perfil]
    faces = k.rings(aneis, lambda i, s: sombra if i == 0 else cor, (False, True), True)
    if h > 0.45: k.solid(k.m, [(x + math.cos(math.tau * s / 8) * r * q, y + v, z + math.sin(math.tau * s / 8) * r * q) for s in range(8) for q, v in ((0.92, -0.05), (0.4, h * 0.8))])
    return faces


def quebrado(k, eixo, fixo, esp, pontos, cor='Concrete', miolo='ConcreteDark', ferro=0, semente=1):
    n = len(pontos)
    lado = lambda q, s: (q[0], q[1], fixo + s * esp / 2) if eixo == 'z' else (fixo + s * esp / 2, q[1], q[0])
    a, b = [k.vert(lado(q, -1)) for q in pontos], [k.vert(lado(q, 1)) for q in pontos]
    faces = []
    for lista in (a, b):
        f = k.bm.faces.new(lista)
        f.material_index = k.slot(cor)
        faces.append(f)
    for i in range(n):
        j = (i + 1) % n
        f = k.bm.faces.new([a[i], a[j], b[j], b[i]])
        f.material_index = k.slot(miolo)
        faces.append(f)
    k.closed(faces)


def mede(k, antes):
    k.bm.verts.ensure_lookup_table()
    return [k.bm.verts[i].co.copy() for i in range(antes, len(k.bm.verts))]


class Obra:
    def __init__(self, planta):
        self.planta = planta
        self.livres = {}

    def salas_em(self, x, y, z):
        for tipo, c, ref in reversed(self.planta.ordem):
            if dentro(c, x, y, z, -1e-6): return ref if tipo == 'sala' else None
        return None

    def confere(self, nome, pontos, parede=False, toca=(), folga=0.0):
        baixo, alto = [min(p[i] for p in pontos) for i in range(3)], [max(p[i] for p in pontos) for i in range(3)]
        for caixa, dono in reservas:
            r = (caixa[0], caixa[1], caixa[2], caixa[3], caixa[4], caixa[5])
            dentro_ = [p for p in pontos if r[0] + 0.02 < p[0] < r[1] - 0.02 and r[2] + 0.06 < p[1] < r[3] - 0.02 and r[4] + 0.02 < p[2] < r[5] - 0.02]
            if dentro_ and dono not in toca: falhas.append('%s entra em %s perto de (%.1f %.1f %.1f)' % (nome, dono, *dentro_[0]))
        fora = 0
        for p in pontos[::max(1, len(pontos) // 400)]:
            if self.salas_em(p[0], p[1] + 0.02 if p[1] < baixo[1] + 0.05 else p[1], p[2]) is None: fora += 1
        if fora and not parede: falhas.append('%s corta parede: %d pontos, caixa (%.2f %.2f %.2f)-(%.2f %.2f %.2f)' % (nome, fora, *baixo, *alto))
        for outro, pts, ob, oa in colocados:
            if outro in toca: continue
            if any(baixo[i] > oa[i] - 0.03 or alto[i] < ob[i] + 0.03 for i in range(3)): continue
            if separa(pontos, pts): continue
            falhas.append('%s bate em %s perto de (%.1f %.1f %.1f)' % (nome, outro, *[(max(baixo[i], ob[i]) + min(alto[i], oa[i])) / 2 for i in range(3)]))
        colocados.append((nome, pontos, baixo, alto))


def separa(a, b):
    ha, hb = casco(a), casco(b)
    for poli in (ha, hb):
        for i in range(len(poli)):
            p, q = poli[i], poli[(i + 1) % len(poli)]
            n = (q[1] - p[1], p[0] - q[0])
            t = math.hypot(*n)
            if t < 1e-6: continue
            pa, pb = [(v[0] * n[0] + v[1] * n[1]) / t for v in ha], [(v[0] * n[0] + v[1] * n[1]) / t for v in hb]
            if max(pa) < min(pb) + 0.03 or max(pb) < min(pa) + 0.03: return True
    return False


def casco(pontos):
    pts = sorted({(round(p[0], 3), round(p[2], 3)) for p in pontos})
    if len(pts) < 3: return pts
    meia = lambda lista: [q for q in _meia(lista)][:-1]
    return meia(pts) + meia(pts[::-1])


def _meia(lista):
    out = []
    for p in lista:
        while len(out) > 1 and (out[-1][0] - out[-2][0]) * (p[1] - out[-2][1]) - (out[-1][1] - out[-2][1]) * (p[0] - out[-2][0]) <= 0: out.pop()
        out.append(p)
    return out


def camera(nome, olho, alvo, lente=18, size=(1100, 620)): photo(nome, olho, alvo, lente, size)


def poda(alcance=0.3, fora=('malha;a_', 'malha;marco_fora')):
    from mathutils.bvhtree import BVHTree
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH' and not o.name.startswith('solido')]
    pts, idx = [], []
    for o in objs:
        if o.name.startswith(('vidro', 'cristal')): continue
        b = len(pts)
        pts += [v.co.copy() for v in o.data.vertices]
        idx += [tuple(b + i for i in f.vertices) for f in o.data.polygons]
    arvore = BVHTree.FromPolygons(pts, idx)
    rng = random.Random(9)
    raios = []
    for i in range(30):
        z = 0.06 + 0.92 * (i + 0.5) / 30
        a = i * 2.39996
        q = math.sqrt(1 - z * z)
        raios.append((math.cos(a) * q, math.sin(a) * q, z))
    rng.shuffle(raios)
    raios += [(math.cos(math.tau * i / 14), math.sin(math.tau * i / 14), 0.045) for i in range(14)]
    antes = tirado = 0
    for o in objs:
        if o.name.startswith(fora) or o.name.startswith(('vidro', 'cristal')): continue
        mesh, morto = o.data, []
        for f in mesh.polygons:
            antes += len(f.vertices) - 2
            n = f.normal
            if n.length < 0.5: continue
            u = n.orthogonal().normalized()
            w = n.cross(u)
            c = f.center
            amostras = [c]
            if f.area > 0.004:
                vs = [mesh.vertices[i].co for i in f.vertices]
                amostras += [c.lerp(v, 0.95) for v in vs[::max(1, len(vs) // 8)]]
                if f.area > 0.15: amostras += [c.lerp((a + b) / 2, q) for a, b in zip(vs, vs[1:] + vs[:1]) for q in (0.55, 0.96)]
            visto = False
            for p in amostras:
                p = p + n * 0.003
                for x, y, z in raios:
                    if arvore.ray_cast(p, u * x + w * y + n * z, alcance)[0] is None:
                        visto = True
                        break
                if visto: break
            if not visto: morto.append(f.index)
        if not morto: continue
        tirado += sum(len(mesh.polygons[i].vertices) - 2 for i in morto)
        bm = bmesh.new()
        bm.from_mesh(mesh)
        bm.faces.ensure_lookup_table()
        bmesh.ops.delete(bm, geom=[bm.faces[i] for i in morto], context='FACES')
        bm.to_mesh(mesh)
        bm.free()
    print('PODA %d de %d triangulos escondidos' % (tirado, antes))
