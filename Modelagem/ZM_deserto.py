from ZM_deserto_planta import *
from ZM_deserto_marcas import marcas
import ZM_deserto_cenas as mobiliada
from ZM_rocha import escava, quadro, manga, arco, onda, vazamentos

seed_ = 71
luz_azul, luz_quente = 'CoreBlue', 'Flash'


def forra(v, cor='MetalPlateDark'):
    k = kit('malha', v.a.grupo)
    with k.frame(v.centro.x, 0, v.centro.z, v.yaw):
        w, p, lo = v.w / 2, v.prof / 2, v.y
        for s in (-1, 1): plana(k, [(s * w, lo - 0.05, -p), (s * w, lo - 0.05, p), (s * w, lo + v.h, p), (s * w, lo + v.h, -p)], cor, (-s, 0, 0))
        plana(k, [(-w, lo + v.h, -p), (w, lo + v.h, -p), (w, lo + v.h, p), (-w, lo + v.h, p)], cor, (0, -1, 0))
        k.box((0, lo - 0.03, 0), (v.w, 0.058, v.prof - 0.002), cor)
        k.solid(k.m, [(sx * (w + 0.1), yy, sz * (p + 0.1)) for sx in (-1, 1) for yy in (lo - 0.3, lo) for sz in (-1, 1)])


def torre_escada(nome, niveis, entrada=1.5, vira=False, cor='Concrete', aberto_em_cima=False):
    s = salas[nome]
    k = kit('malha', s.grupo)
    x0, x1, z0, z1 = s.caixa
    larg, fundo_ = x1 - x0, z1 - z0
    w = (larg - 0.2) / 2
    with k.frame((x0 + x1) / 2, 0, z1 if vira else z0, 180 if vira else 0):
        p = (w + 0.2) / 2
        for n, (y0, y1) in enumerate(zip(niveis, niveis[1:])):
            meio = (y0 + y1) / 2
            degraus = 14
            comp = degraus * 0.27
            escadaria(k, -p, entrada, 0, y0, meio, w, cor, 'ConcreteDark', 'Hazard', (False, True), degraus=degraus)
            bloco(k, (-larg / 2, meio - 0.24, entrada + comp), (larg / 2, meio, fundo_), cor, topo=cor, base_='ConcreteDark')
            with k.frame(p, 0, entrada + comp, 180): escadaria(k, 0, 0, 0, meio, y1, w, cor, 'ConcreteDark', 'Hazard', (True, False), degraus=degraus)
            ultimo = n == len(niveis) - 2
            if not (ultimo and aberto_em_cima): bloco(k, (-larg / 2, y1 - 0.24, 0), (larg / 2, y1, entrada), cor, topo=cor, base_='ConcreteDark')
            if ultimo and not aberto_em_cima: corre(k, [(-larg / 2 + 0.06, y1, entrada - 0.06), (0.02, y1, entrada - 0.06)], 'Hazard')


def buracos():
    k = kit('malha', 'estacao')
    aro(k, (38.6, 42, -20, 20.0), trilho - 0.03, L2 + 0.02, 'ConcreteDark', sem=(3,))
    fundo_via(k, 38.6, 42, -20, 20.3)
    k.solid(k.m, [(x, y, z) for x in (38.2, 42.4) for y in (trilho - 0.3, trilho) for z in (-20, 20.6)])
    aro(kit('malha', 'hangar'), poco, salas['estacao'].topo - 0.02, L0 + 0.02, 'Concrete')
    aro(kit('malha', 'hangar'), (25.4, 29.4, 11.5, 16.8), salas['escada_carga'].topo + 0.03, L0 + 0.02, 'Concrete', sem=(1,))
    plana(kit('malha', 'hangar'), [(25.4, salas['escada_carga'].topo - 0.0, 11.5), (29.4, salas['escada_carga'].topo - 0.0, 11.5), (29.4, L0 + 0.0, 11.5), (25.4, L0 + 0.0, 11.5)], 'Concrete', (0, 0, 1))
    d = kit('malha', 'deposito')
    aro(d, (-34, -22, 22, 25.6), trilho - 0.03, L2 + 0.02, 'ConcreteDark', sem=(2,))
    fundo_via(d, -34, -21.7, 22, 25.6)
    d.solid(d.m, [(x, y, z) for x in (-34.2, -21.4) for y in (trilho - 0.3, trilho) for z in (21.8, 25.8)])
    a = kit('malha', 'atrio')
    aro(a, (-3.4, 3.4, 10.6, 17.4), salas['atrio'].topo - 0.02, 7.3, 'PlasterCream')


def fundo_via(k, x0, x1, z0, z1): plana(k, [(x0, trilho, z0), (x1, trilho, z0), (x1, trilho, z1), (x0, trilho, z1)], 'Gravel', (0, 1, 0))


def via(k, a, b, y=trilho):
    a, b = Vector((a[0], y, a[1])), Vector((b[0], y, b[1]))
    d = b - a
    yaw = math.degrees(math.atan2(d.x, d.z))
    with k.frame(a.x, y, a.z, yaw):
        n = round(d.length / 0.75)
        for i in range(n): k.box((0, 0.04, (i + 0.5) * d.length / n), (2.2, 0.12, 0.24), 'WoodDark', bevel=0.012)
        for s in (-0.72, 0.72):
            k.box((s, 0.125, d.length / 2), (0.14, 0.05, d.length), 'MetalDark')
            k.box((s, 0.19, d.length / 2), (0.07, 0.1, d.length), 'MetalLight', bevel=0.01)


def atrio():
    k = kit('malha', 'atrio')
    bloco(k, (-7, L0 - 0.4, 19.2), (7, L0, 22), 'Concrete', topo='Marble', base_='PlasterWhite')
    for a, b in ((-6.985, -1.8), (1.8, 6.985)): bloco(k, (a, L0 - 0.46, 19.14), (b, L0 + 0.02, 19.21), 'Brass', solido=False)
    escadaria(k, 0, 10.8, 0, L1, L0, 3.6, 'Marble', 'Concrete', 'Brass', (True, True), 'Brass', 0.3, degraus=28)
    for s in (-1, 1):
        corre(k, [(s * 1.86, L0, 19.32), (s * 6.95, L0, 19.32)], 'Brass')
        coluna(k, s * 5.2, 20.6, L1, L0 - 0.4, 0.5, 'Marble', 'CharLeatherDark')
    esfera_meridiano(k, 0, 2.5, 14.0, 2.2)
    v = kit('vidro', 'atrio')
    claraboia(k, v, (-3.4, 3.4, 10.6, 17.4), 7.3, 1.4)


def anel(k, r, larg, esp, cor, n=28, lados_cor=None):
    fora = [(math.cos(math.tau * i / n), math.sin(math.tau * i / n)) for i in range(n)]
    linhas = [[(c * q, s * q, z) for c, s in fora] for q, z in ((r - esp, -larg / 2), (r, -larg / 2), (r, larg / 2), (r - esp, larg / 2))]
    k.rings(linhas + [linhas[0]], lambda i, _: cor if i % 2 == 0 or not lados_cor else lados_cor, (False, False), True)


def esfera_meridiano(k, x, y, z, r):
    with k.frame(x, y, z, 24, 0, 18):
        for i, (a, q) in enumerate(((0, 1.0), (60, 0.985), (120, 0.97))):
            with k.frame(0, 0, 0, a): anel(k, r * q, 0.16, 0.05, 'Brass')
        with k.frame(0, 0, 0, 0, 90): anel(k, r * 1.09, 0.22, 0.05, 'BrassDark')
        k.blob((0, 0, 0), 0.42, 'JumpOrange', 2, 0, 1, True)
        k.tube((0, -r * 1.08, 0), (0, r * 1.08, 0), 0.03, None, 6, 'BrassDark')
    topo = salas['atrio'].topo
    for dx, dz in ((1, 0), (-1, 0), (0, 1)): k.tube((x + dx * r * 0.7, y + r * 0.74, z + dz * r * 0.7), (x + dx * 3.45, topo + 0.2, z + dz * 3.45), 0.016, None, 5, 'MetalDark')
    k.path([(x, topo + 0.2, z - 3.42), (x + 0.05, topo - 0.8, z - 3.3), (x + 0.02, topo - 2.1, z - 3.36)], 0.016, 5, 'MetalDark')


def claraboia(k, v, r, y, alto, faltam=(1, 6, 7, 10)):
    x0, x1, z0, z1 = r
    e = 0.12
    for a, b in (((x0, z0), (x1, z0)), ((x1, z0), (x1, z1)), ((x1, z1), (x0, z1)), ((x0, z1), (x0, z0))): viga(k, a, b, y + 0.12, 0.2, 0.24, 'MetalPlateDark')
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    pico = Vector((cx, y + alto, cz))
    lados = [((x0, z0), (x1, z0)), ((x1, z0), (x1, z1)), ((x1, z1), (x0, z1)), ((x0, z1), (x0, z0))]
    c = 0
    for a, b in lados:
        a, b = Vector((a[0], y + e, a[1])), Vector((b[0], y + e, b[1]))
        k.tube(a, pico, 0.055, None, 6, 'MetalPlateDark')
        pontos = [a.lerp(b, i / 4) for i in range(5)]
        for i in range(1, 4): k.tube(pontos[i], pico.lerp(pontos[i], 0.06), 0.035, None, 5, 'MetalPlateDark')
        for i in range(4):
            c += 1
            if c in faltam: continue
            tri = [pontos[i], pontos[i + 1], pico.lerp(pontos[i + 1], 0.06), pico.lerp(pontos[i], 0.06)]
            n = (tri[1] - tri[0]).cross(tri[3] - tri[0]).normalized() * 0.01
            v.hull([tuple(p + n * s) for p in tri for s in (-1, 1)], 'Glass')


def cabine():
    estilos['_cab'] = dict(piso='Concrete', teto='Concrete', parede='SteelGrayDark', faixas=[(0.5, 'JumpOrange')], moldura='MetalDark')
    Sala('fora_cabine', ret(-4.9, 4.9, -32.02, -27.1), L1 - 0.5, 4.1, '_cab', externa=True, grupo='portal', arestas=(1, 2, 3))
    janela('cabine_azul', 'fora_cabine', 0, -27.25, 8.0, L1 + 0.95, L1 + 2.65, 5, quebra=0.0, montante=0.07)


def cabine_fora():
    s = salas['fora_cabine']
    ergue('fora_cabine')
    k = kit('malha', 'portal')
    x0, x1, z1 = -4.9, 4.9, -27.1
    plana(k, [(x0, s.y, -32.1), (x1, s.y, -32.1), (x1, s.y, z1), (x0, s.y, z1)], 'MetalDark', (0, -1, 0))
    plana(k, [(x0, s.topo, -32.1), (x1, s.topo, -32.1), (x1, s.topo, z1), (x0, s.topo, z1)], 'SteelGrayDark', (0, 1, 0))
    for x in (-3.9, 0, 3.9):
        k.tube((x, s.y + 0.05, z1 - 0.6), (x, s.y - 3.4, -31.95), 0.11, None, 8, 'MetalPlateDark')
        viga(k, (x, -32.0), (x, z1 - 0.2), s.y + 0.01, 0.3, 0.26, 'MetalPlateDark')
    k.solid(k.m, [(x, y, z) for x in (x0, x1) for y in (s.y, s.topo) for z in (z1, z1 + 0.02)])


def cupula():
    k = kit('malha', 'marco_cupula')
    shell(None, 'marco_cupula')
    base, h, r = 0.9, 6.4, 12.75
    n, m = 24, 6
    faltam = {(19, 4), (20, 4), (19, 5), (20, 5), (21, 5), (20, 3), (21, 4), (12, 5), (13, 5)}
    cx, cz = 0.0, -19.0
    ang = [math.radians(72) * i / m for i in range(m + 1)]

    def p(i, j, fora):
        a, t = math.tau * (i + 0.5) / n, ang[j]
        q, alto = (r + 0.45, h + 0.4) if fora else (r, h)
        return (cx + math.cos(a) * q * math.cos(t), base + alto * math.sin(t), cz + math.sin(a) * q * math.cos(t))

    def centro(pts): return sum((Vector(q) for q in pts), Vector()) / len(pts)
    meio = Vector((cx, base, cz))
    for i in range(n):
        for j in range(m):
            if (i, j) in faltam: continue
            i2 = (i + 1) % n
            fora, den = [p(i, j, 1), p(i2, j, 1), p(i2, j + 1, 1), p(i, j + 1, 1)], [p(i, j, 0), p(i2, j, 0), p(i2, j + 1, 0), p(i, j + 1, 0)]
            normal = centro(fora) - meio
            plana(k, fora, 'Concrete' if j != 1 else 'JumpOrange', normal)
            plana(k, den, 'ConcreteDark' if (i // 2 + j) % 2 else 'Concrete', -normal)
            for (vi, vj), (a, b) in (((i - 1) % n, j), (0, 3)), ((i2, j), (1, 2)), ((i, j + 1), (3, 2)), ((i, j - 1), (0, 1)):
                if vj == m or (vi, vj) in faltam:
                    lado = centro([fora[a], fora[b], den[a], den[b]]) - centro(fora + den)
                    plana(k, [fora[a], fora[b], den[b], den[a]], 'StoneDust', lado)
                    if vj != m:
                        rng = random.Random(i * 31 + j * 7 + a)
                        for q in range(2):
                            c = Vector(fora[a]).lerp(Vector(fora[b]), rng.uniform(0.2, 0.8)).lerp(Vector(den[a]).lerp(Vector(den[b]), 0.5), 0.5)
                            d = lado.normalized()
                            k.path([c - d * 0.1, c + d * rng.uniform(0.3, 0.6), c + d * rng.uniform(0.6, 0.9) + Vector((0, -rng.uniform(0.2, 0.6), 0))], 0.022, 4, 'Rust', smooth=False)
    for i in range(0, n, 3):
        for j in range(m):
            if (i, j) in faltam or ((i - 1) % n, j) in faltam: continue
            a, b = Vector(p(i, j, 0)), Vector(p(i, j + 1, 0))
            d = (b - a).normalized()
            lado = Vector((-math.sin(math.tau * (i + 0.5) / n), 0, math.cos(math.tau * (i + 0.5) / n))) * 0.16
            den = lado.cross(d).normalized() * 0.32
            if den.dot(meio - a) < 0: den = -den
            k.hull([q + lado * s + den * t for q in (a, b) for s in (-1, 1) for t in (-0.15, 1)], 'ConcreteDark')
    topo_ = [p(i, m, 1) for i in range(n)]
    anel_y = base + (h + 0.4) * math.sin(ang[m])
    raio = (r + 0.45) * math.cos(ang[m])
    ring = lambda q, y: [(cx + math.cos(math.tau * (i + 0.5) / n) * q, y, cz + math.sin(math.tau * (i + 0.5) / n) * q) for i in range(n)]
    k.rings([ring(raio + 0.3, anel_y - 0.12), ring(raio + 0.3, anel_y + 0.22), ring(raio - 0.35, anel_y + 0.22), ring(raio - 0.35, anel_y - 0.12), ring(raio + 0.3, anel_y - 0.12)], 'MetalPlateDark', (False, False))
    for a in range(0, 180, 45):
        c, s = math.cos(math.radians(a)) * (raio - 0.2), math.sin(math.radians(a)) * (raio - 0.2)
        if a != 45: k.tube((cx - c, anel_y + 0.1, cz - s), (cx + c, anel_y + 0.1, cz + s), 0.07, None, 6, 'MetalPlateDark')
        else: k.path([(cx - c, anel_y + 0.1, cz - s), (cx - c * 0.2, anel_y - 0.5, cz - s * 0.2), (cx + c * 0.1, anel_y - 1.7, cz)], 0.07, 6, 'Rust', smooth=False)
    tambor = oitavado(-13.9, 13.9, -32.9, -5.1, 7.37)
    aro(k, tambor, -1.2, base + 0.35, 'Concrete', False)
    circ = [(q[0], q[2]) for q in ring(r + 0.3, 0)]
    vs = [k.vert((q[0], base + 0.35, q[1])) for q in tambor + circ]
    for t in tessellate_polygon([[Vector((q[0], q[1], 0)) for q in tambor], [Vector((q[0], q[1], 0)) for q in circ]]):
        f = k.bm.faces.new([vs[q] for q in t])
        f.material_index = k.slot('ConcreteDark')
        f.normal_update()
        if f.normal.y < 0: f.normal_flip()
    aro(k, [(q[0], q[2]) for q in ring(12.3, 0)], 0.86, base + 0.4, 'ConcreteDark')
    for i in range(8):
        a, b = tambor[i - 1], tambor[i]
        d = Vector((b[0] - a[0], 0, b[1] - a[1]))
        nn = Vector((d.z, 0, -d.x)).normalized() * 0.9
        if nn.dot(Vector(((a[0] + b[0]) / 2, 0, (a[1] + b[1]) / 2 + 19))) > 0: nn = -nn
        k.solid(k.m, [(q[0] + s.x, y, q[1] + s.z) for q in (a, b) for s in (Vector(), nn) for y in (-1.2, base + 0.35)])


def ondula(x, z, s=0.12, f=0.0): return noise.noise(Vector((x * s + f, z * s - f, f)))


dunas = [(-24.5, 30.5, 2.9, 6.5, 8.0, 0), (-14.5, 40.5, 1.5, 7.0, 3.6, 8), (14.2, 40.6, 1.0, 5.5, 3.0, -6), (21.0, 22.0, 1.1, 5.0, 6.0, 20), (47.8, 4.0, 2.4, 4.4, 11.0, 0), (31.0, -14.4, 1.6, 8.0, 4.0, 5), (-19.0, -22.0, 1.9, 6.0, 9.0, 0), (17.5, -28.0, 1.5, 5.0, 7.0, 10), (0.0, -37.6, 1.0, 7.0, 3.6, 0), (-34.0, 14.0, 1.5, 9.0, 7.0, 25), (-32.0, -24.0, 1.2, 7.0, 6.0, -20), (28.0, -30.0, 1.1, 7.0, 6.0, 30), (-8.0, 2.0, 0.7, 6.0, 4.0, 0)]
entradas = [('frente', 0, 37.4, 0, 3.2), ('leste', 34, 18.6, 0, 7.0), ('oeste', -46.5, -4.4, 270, 4.0), ('norte', -11.4, -35.0, 0, 1.5)]


def terreno(x, z):
    y = 0.07 + 0.05 * ondula(x, z, 0.35)
    for cx, cz, h, rx, rz, yaw in dunas:
        a = math.radians(yaw)
        dx, dz = x - cx, z - cz
        u, w = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
        q = 1 - (u / rx) ** 2 - (w / rz) ** 2
        if q > 0: y += h * q * q * (3 - 2 * q) * (1 + 0.25 * ondula(x, z, 0.3, 5))
    for livre_x, livre_z, rx, rz in ((0, 41, 3.4, 9), (34, 22, 5.4, 7.0), (22.4, -4, 2.0, 2.6), (-11.4, -33.6, 2.6, 3.0), (-46, -4.4, 3.5, 5.0)):
        perto = max(abs(x - livre_x) / rx, abs(z - livre_z) / rz)
        y = 0.07 + (y - 0.07) * step(0.95, 1.7, perto)
    return y


def longe_das_salas(x, z, ampla=0.0):
    return min(math.hypot(max(s.caixa[0] - x, 0, x - s.caixa[1]), max(s.caixa[2] - z, 0, z - s.caixa[3])) for s in salas.values() if not s.externa)


def superficie():
    k = Kit('terra;cobertura_instituto')
    kits['terra;cobertura_instituto'] = k
    furos = []
    for nome in ('fora_recepcao', 'fora_seguranca', 'fora_memorial', 'fora_atrio', 'fora_hangar', 'fora_escada'):
        x0, x1, z0, z1 = salas[nome].limites
        furos.append((x0 + 0.12, x1 - 0.12, z0 + 0.12, z1 - 0.12))
    tambor = oitavado(-13.75, 13.75, -32.75, -5.25, 7.3)
    passo = 1.5
    lim = 57.0
    linha = [-lim + i * passo for i in range(int(2 * lim / passo) + 1)]
    xs, zs = list(linha), list(linha)

    def gruda(eixo, valores):
        for v in valores:
            i = min(range(len(eixo)), key=lambda q: abs(eixo[q] - v))
            if abs(eixo[i] - v) < passo * 0.45: eixo[i] = v
            else: eixo.append(v)
        eixo.sort()
    gruda(xs, sorted({f[i] for f in furos for i in (0, 1)}))
    gruda(zs, sorted({f[i] for f in furos for i in (2, 3)}))
    for f in furos:
        for i, eixo in ((0, xs), (1, xs), (2, zs), (3, zs)):
            if min(abs(f[i] - q) for q in eixo) > 1e-6: eixo.append(f[i])
    xs, zs = cortes(xs, -lim, lim, 0.05), cortes(zs, -lim, lim, 0.05)
    borda_ = {}

    def altura(x, z):
        d = borda_.setdefault((x, z), max(longe_das_salas(x, z), math.hypot(x, z) - 48.2))
        if d > 7.6: return -0.6
        return terreno(x, z) * (1 - step(4.6, 7.0, d)) + (-0.5) * step(5.6, 7.6, d)
    malha = {}

    def ponto(x, z, y=None):
        c = (round(x, 3), round(z, 3))
        if c not in malha: malha[c] = k.vert((x, altura(x, z) if y is None else y, z))
        return malha[c]
    buracos_ = [tambor, [(p[0] - 0.0, p[1]) for p in rombo_fora]]

    def corta_fora(pts, buraco):
        saida = [pts]
        partes = []
        resto = pts
        n = len(buraco)
        area = sum(buraco[i - 1][0] * buraco[i][1] - buraco[i][0] * buraco[i - 1][1] for i in range(n))
        bur = buraco if area > 0 else buraco[::-1]
        for i in range(n):
            a, b = bur[i], bur[(i + 1) % n]
            nx, nz = b[1] - a[1], a[0] - b[0]
            lado = lambda q: (q[0] - a[0]) * nx + (q[1] - a[1]) * nz
            fora, den = [], []
            for j in range(len(resto)):
                p, q = resto[j - 1], resto[j]
                dp, dq = lado(p), lado(q)
                if dp * dq < -1e-12:
                    t = dp / (dp - dq)
                    m = (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t)
                    fora.append(m), den.append(m)
                if dq >= -1e-9: fora.append(q)
                if dq <= 1e-9: den.append(q)
            if len(fora) >= 3 and abs(sum(fora[j - 1][0] * fora[j][1] - fora[j][0] * fora[j - 1][1] for j in range(len(fora)))) > 1e-4: partes.append(fora)
            resto = den
            if len(resto) < 3: break
        return partes
    for x, xx in zip(xs, xs[1:]):
        for z, zz in zip(zs, zs[1:]):
            mx, mz = (x + xx) / 2, (z + zz) / 2
            if min(max(longe_das_salas(px, pz), math.hypot(px, pz) - 48.2) for px in (x, xx) for pz in (z, zz)) > 7.6 or max(math.hypot(px, pz) for px in (x, xx) for pz in (z, zz)) > 55.95: continue
            if any(f[0] < mx < f[1] and f[2] < mz < f[3] for f in furos): continue
            celas = [[(x, z), (xx, z), (xx, zz), (x, zz)]]
            for b in buracos_:
                bx0, bx1, bz0, bz1 = min(q[0] for q in b), max(q[0] for q in b), min(q[1] for q in b), max(q[1] for q in b)
                if xx <= bx0 or x >= bx1 or zz <= bz0 or z >= bz1: continue
                celas = [p for c in celas for p in corta_fora(c, b)]
            for c in celas:
                limpo = [q for i, q in enumerate(c) if math.hypot(q[0] - c[i - 1][0], q[1] - c[i - 1][1]) > 2e-3]
                if len(limpo) < 3: continue
                for i in range(1, len(limpo) - 1):
                    vs = [ponto(*limpo[0]), ponto(*limpo[i]), ponto(*limpo[i + 1])]
                    if len(set(vs)) < 3: continue
                    try: f = k.bm.faces.new(vs)
                    except ValueError: continue
                    f.normal_update()
                    if f.normal.length < 0.1 or f.calc_area() < 1e-5:
                        k.bm.faces.remove(f)
                        continue
                    f.material_index = k.slot('Dirt')
                    f.smooth = True
                    if f.normal.y < 0: f.normal_flip()
    for v in [v for v in k.bm.verts if not v.link_faces]: k.bm.verts.remove(v)
    shell(None, 'cobertura_instituto')


rombo_fora = [(-44.95, -9.4), (-43, -9.4), (-39.6, -9.0), (-37.4, -7.2), (-37.0, -4.4), (-37.6, -1.6), (-39.4, 0.2), (-43, 0.6), (-44.95, 0.6)]


def duna_refeitorio():
    s = salas['refeitorio']
    k = kit('malha', 'refeitorio')
    borda_ = rombo
    for i in range(len(borda_)):
        a, b = borda_[i - 1], borda_[i]
        if a[0] == -43 and b[0] == -43: continue
        n = Vector((b[1] - a[1], 0, a[0] - b[0]))
        if n.dot(Vector((-41 - (a[0] + b[0]) / 2, 0, -4.4 - (a[1] + b[1]) / 2))) < 0: n = -n
        ya, yb = terreno(*a) + 0.004, terreno(*b) + 0.004
        plana(k, [(a[0], s.topo - 0.03, a[1]), (b[0], s.topo - 0.03, b[1]), (b[0], s.topo + 0.3, b[1]), (a[0], s.topo + 0.3, a[1])], 'Concrete', n)
        plana(k, [(a[0], s.topo + 0.3, a[1]), (b[0], s.topo + 0.3, b[1]), (b[0], yb, b[1]), (a[0], ya, a[1])], 'Clay', n)
    t = Kit('terra;cobertura_duna')
    kits['terra;cobertura_duna'] = t

    def altura(x, z):
        lado = abs(z + 4.4)
        base = 0.07 - 0.64 * max(0.0, x + 44.7) + 0.06 * ondula(x, z, 0.5, 3) * step(-44.6, -42.6, x)
        if x < -42.95: return base + (0.05 - base) * step(3.4, 4.7, lado)
        return max(base - 0.16 * max(0.0, lado - 1.5) * step(-43.2, -41, x), s.y - 0.14)
    xs = [-45.4, -44.7, -44.0, -43.4, -43.0] + [-42.55 + i * 0.75 for i in range(13)]
    nx, nz = len(xs) - 1, 18
    m = {}
    for i, x in enumerate(xs):
        for j in range(nz + 1):
            z0_, z1_ = (-9.65, 0.85) if x < -42.95 else (-13.02, 5.02)
            z = z0_ + (z1_ - z0_) * j / nz
            m[i, j] = t.vert((x, altura(x, z) - (0.12 if i == 0 else 0), z))
    for i in range(nx):
        for j in range(nz):
            vs = [m[i, j], m[i + 1, j], m[i + 1, j + 1], m[i, j + 1]]
            if all((t.m @ v.co).y <= s.y - 0.1 for v in vs): continue
            for tri in ((0, 1, 2), (0, 2, 3)):
                f = t.bm.faces.new([vs[q] for q in tri])
                f.material_index = t.slot('Dirt')
                f.smooth = True
                f.normal_update()
                if f.normal.y < 0: f.normal_flip()
    for v in [v for v in t.bm.verts if not v.link_faces]: t.bm.verts.remove(v)
    shell(None, 'cobertura_duna')


def caverna():
    trilhas = [([(-11.0, -16.5), (-15.0, -16.2), (-18.5, -11.6), (-21, -7)], [1.6, 1.7, 2.4, 3.4]), ([(-25, -13.6), (-25, -10.5), (-24.4, -7)], [3.0, 3.1, 3.6]), ([(-20, -6), (-23, -4), (-27, -3.4)], [5.2, 6.6, 4.6]), ([(-27, -3.4), (-31, -3), (-35.4, -3)], [4.4, 2.6, 1.8])]
    bocas = ((-13.3, -16.5, 1.2, 2.4), (-34.3, -3.0, 1.3, 2.7))
    boca_rampa = -14.74

    def dist(x, z):
        melhor = -99
        for pts, raios in trilhas:
            for i in range(len(pts) - 1):
                (ax, az), (bx, bz) = pts[i], pts[i + 1]
                dx, dz = bx - ax, bz - az
                t = max(0.0, min(1.0, ((x - ax) * dx + (z - az) * dz) / (dx * dx + dz * dz)))
                melhor = max(melhor, raios[i] + (raios[i + 1] - raios[i]) * t - math.hypot(x - ax - dx * t, z - az - dz * t))
        return melhor + 0.35 * ondula(x, z, 0.45, 2)

    def chao(x, z): return L3 - 0.03 + 0.10 * ondula(x, z, 0.4, 7) * min(1.0, min([abs(x - b[0]) for b in bocas] + [math.hypot(max(0.0, abs(x + 25) - 2.2), z - boca_rampa)]) / 1.5)

    def campo(x, y, z):
        piso = chao(x, z)
        h = y - piso
        d = dist(x, z) + 0.34 * onda(x, y * 1.5, z, 0.62, 4) + 0.12 * onda(x, y * 2, z, 1.4, 6)
        teto = -12.35 if z < -12.9 else min(-10.7, -12.35 + (z + 12.9) * 1.1)
        alto = min(2.55 + 1.75 * step(0.8, 3.8, d) + 0.4 * onda(x, 0, z, 0.5, 9), teto - piso)
        f = -1.0 if z < -14.8 and x < -19 else min(h, arco(d, alto, 1.15)(max(0.0, h)))
        for bx, bz, meia, hh in bocas: f = max(f, min(meia + 0.5 - abs(z - bz), hh + 0.35 - (y - L3), 1.7 - abs(x - bx), h))
        return max(f, min(2.72 - abs(x + 25), -12.3 - y, 1.3 - abs(z - boca_rampa), h))

    def cor(p, n):
        mancha = onda(p.x, p.y, p.z, 0.28, 3)
        if n.y > 0.7: return 'Clay' if mancha > 0.16 else 'RedRockDark'
        if p.y < L3 + 0.7 + 0.5 * mancha: return 'RedRockDark'
        return 'SandstoneDark' if mancha > 0.2 else 'RedRock'
    shell(None, 'fissura.rocha')
    escava(kit('rocha', 'fissura.rocha'), campo, (-35.6, -11.8, L3 - 0.7, -10.1, -19.4, 3.8), cor, 0.55, (('x', -13.3, 1, -16.5, 3.4), ('x', -34.3, -1, -3.0, 3.4), ('z', boca_rampa, -1, -25.0, 4.0)))


def versos():
    k = kit('malha', 'fissura.rampa')
    quadro(k, 'x', -13.3, -1, -16.5, 2.4, L3, L3 + 2.4, -19.2, -13.8, L3 - 0.5, L3 + 3.2, 'ConcreteDark')
    quadro(k, 'x', -34.3, 1, -3.0, 2.6, L3, L3 + 2.7, -5.8, -0.2, L3 - 0.5, L3 + 3.6, 'ConcreteDark')
    quadro(k, 'z', -14.74, 1, -25.0, 4.4, L3 + 0.03, -12.6, -28.4, -21.6, L3 - 0.5, -12.06, 'ConcreteDark')
    manga(k, 'x', -13.3, -13.0, -16.5, 2.4, L3, L3 + 2.4, 'StoneDust', 'ConcreteDark')
    manga(k, 'x', -34.4, -34.3, -3.0, 2.6, L3, L3 + 2.7, 'StoneDust', 'ConcreteDark')
    manga(k, 'z', -14.75, -14.74, -25.0, 4.4, L3 + 0.03, -12.6, 'ConcreteDark')


def rampa_ninho():
    k, r = kit('malha', 'fissura.rampa'), kit('rocha', 'fissura.rampa')
    shell(None, 'fissura.rampa')
    x0, x1, z0, z1 = -27.2, -22.8, -21.6, -14.75
    n, m = 12, 7
    y = lambda t: fundo + (L3 - fundo + 0.03) * t
    pts = {}
    for i in range(n + 1):
        for j in range(m + 1):
            borda = 0.0 if j in (0, m) or i in (0, n) else 0.18 * ondula(i * 2.07, j * 1.93, 0.7, 4)
            pts[i, j] = r.vert((x0 + (x1 - x0) * j / m, y(i / n) + borda, z0 + (z1 - z0) * i / n))
    for i in range(n):
        for j in range(m):
            for tri in (((i, j), (i + 1, j), (i + 1, j + 1)), ((i, j), (i + 1, j + 1), (i, j + 1))):
                f = r.bm.faces.new([pts[q] for q in tri])
                f.material_index = r.slot('Clay' if ondula(i * 0.6, j * 0.6, 0.6, 5) > 0.12 else 'RedRockDark')
                f.smooth = True
                f.normal_update()
                if f.normal.y < 0: f.normal_flip()
    for x, s in ((x0, 1), (x1, -1)):
        for i in range(n):
            a, b = i / n, (i + 1) / n
            za, zb = z0 + (z1 - z0) * a, z0 + (z1 - z0) * b
            topo = fundo - 0.35
            plana(k, [(x, max(y(a), topo), za), (x, max(y(b), topo), zb), (x, fundo, zb), (x, fundo, za)], 'ConcreteDark', (s, 0, 0))
            if y(b) >= topo - 0.01: continue
            for q in range(3):
                niveis = [y(t) + (topo - y(t)) * v if y(t) < topo else topo for t, v in ((a, q / 3), (b, q / 3), (b, (q + 1) / 3), (a, (q + 1) / 3))]
                if niveis[3] - niveis[0] < 0.002:
                    plana(r, [(x, niveis[0], za), (x, niveis[1], zb), (x, niveis[2], zb)], 'SandstoneDark', (s, 0, 0))
                    continue
                plana(r, [(x, niveis[0], za), (x, niveis[1], zb), (x, niveis[2], zb), (x, niveis[3], za)], 'RedRockDark' if q == 0 else 'SandstoneDark' if ondula(i, q * 2, 0.5, 8) > 0 else 'RedRock', (s, 0, 0))
    plana(k, [(x0, fundo, -14.8), (x1, fundo, -14.8), (x1, -12.6, -14.8), (x0, -12.6, -14.8)], 'ConcreteDark', (0, 0, -1))
    plana(k, [(x0, -12.6, -14.8), (x1, -12.6, -14.8), (x1, -12.6, z1), (x0, -12.6, z1)], 'ConcreteDark', (0, -1, 0))


def escadas():
    torre_escada('escada_leste', [L2, L1], 1.7)
    torre_escada('escada_carga', [L2, L1, L0], aberto_em_cima=True)
    torre_escada('escada_norte', [L2, L1, L0], vira=True)
    k = kit('malha', 'hangar')
    corre(k, [(25.3, L0, 11.4), (25.3, L0, 16.95)], 'Hazard')
    corre(k, [(29.5, L0, 16.9), (29.5, L0, 11.4)], 'Hazard')
    corre(k, [(25.3, L0, 11.4), (27.35, L0, 11.4)], 'Hazard')
    c = kit('malha', 'descida')
    escadaria(c, 20.4, 8.0, 90, L3, L2, 2.4, 'Concrete', 'ConcreteDark', 'Hazard', (True, True), degraus=27)
    bloco(c, (20.4 + 27 * 0.27, L2 - 0.3, 6.4), (29.6, L2, 9.6), 'Concrete', topo='ConcreteDark', base_='ConcreteDark')
    p = kit('malha', 'portal')
    bloco(p, (-6.0, L2 - 0.16, -8.4), (6.0, L2, -6.0), 'MetalPlateDark', topo='MetalPlate', base_='MetalDark')
    escadaria(p, 4.9, -8.4 - 27 * 0.27, 0, L3, L2, 2.1, 'MetalPlate', 'MetalPlateDark', 'Hazard', (True, True), 'Hazard', degraus=27)
    corre(p, [(-5.94, L2, -6.05), (-5.94, L2, -8.34), (3.82, L2, -8.34)], 'Hazard', rodape_='MetalPlateDark')
    corre(p, [(5.97, L2, -8.34), (5.97, L2, -6.05)], 'Hazard', rodape_='MetalPlateDark')
    for x in (-5.6, -2.0, 2.0): coluna(p, x, -7.9, L3, L2 - 0.16, 0.2, 'MetalPlateDark', 'MetalPlateDark')
    n = kit('malha', 'ninho')
    bloco(n, (-20, fundo - 0.02, -17.2), (-14, L2, -14.2), 'ConcreteDark', topo='MetalPlate', base_='MetalDark')
    escadaria(n, -19.2, -17.2 - 11 * 0.27, 0, fundo, L2, 1.5, 'MetalPlate', 'MetalPlateDark', 'Hazard', (True, True), 'Hazard', degraus=11, laje=0.2)
    corre(n, [(-19.94, L2, -14.3), (-19.94, L2, -17.14)], 'Hazard', rodape_='MetalPlateDark')
    corre(n, [(-18.38, L2, -17.14), (-14.05, L2, -17.14)], 'Hazard', rodape_='MetalPlateDark')
    bloco(n, (-17, fundo - 0.02, -35.4), (-14, L2, -32.6), 'ConcreteDark', topo='MetalPlate', base_='MetalDark')
    escadaria(n, -17 - 11 * 0.27, -34.4, 90, fundo, L2, 1.5, 'MetalPlate', 'MetalPlateDark', 'Hazard', (True, True), 'Hazard', degraus=11, laje=0.2)
    corre(n, [(-16.94, L2, -33.6), (-16.94, L2, -32.66), (-14.05, L2, -32.66)], 'Hazard', rodape_='MetalPlateDark')
    e = kit('malha', 'estacao')
    for z, yaw in ((-13.4, 0), (15.2, 180)):
        escadaria(e, 39.12, z, yaw, trilho, L2, 1.0, 'Concrete', 'ConcreteDark', 'Hazard', (False, True) if yaw == 0 else (True, False), macica=True, degraus=6)
        bloco(e, (38.62, trilho - 0.02, z + (6 * 0.27 if yaw == 0 else -6 * 0.27 - 1.2)), (39.62, L2 - 0.002, z + (6 * 0.27 + 1.2 if yaw == 0 else -6 * 0.27)), 'ConcreteDark', topo='ConcreteDark')
    d = kit('malha', 'deposito')
    escadaria(d, -34 + 6 * 0.27, 23.8, 270, trilho, L2, 3.5, 'Concrete', 'ConcreteDark', 'Hazard', (False, False), macica=True, degraus=6)


sombras = ['atrio', 'escritorios', 'diretoria', 'reuniao', 'corredor_adm', 'limpa_1', 'galeria', 'corredor_lab', 'arquivo', 'enfermaria', 'servidores', 'vestiario', 'cozinha', 'refeitorio', 'lab_seco', 'lab_contencao', 'amostras']


def volumes():
    grupos_ = {}
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        c = grupos_.setdefault(s.grupo, [x0, x1, z0, z1, s.y, s.topo])
        grupos_[s.grupo] = [min(c[0], x0), max(c[1], x1), min(c[2], z0), max(c[3], z1), min(c[4], s.y), max(c[5], s.topo)]
    grupos_['fissura'] = [-34.3, -13.3, -14.8, 3.4, L3, -10.6]
    grupos_['recepcao'][5] = 6.0
    grupos_['tunel'][1] = 38.6
    for nome, (x0, x1, z0, z1, y0, y1) in grupos_.items():
        if y0 < -1: cova(x0, x1, z0, z1, max(-15.88, y0), 2.6, 0.6)
        spot('area', (x0 + x1) / 2, y0, (z0 + z1) / 2, 0, (x1 - x0, y1 - y0, z1 - z0), nome + ('*' if nome in ensolaradas else ''))
    for nome in ('limpa_1', 'limpa_2', 'limpa_3'):
        s = salas[nome]
        x0, x1, z0, z1 = s.caixa
        spot('limpo', (x0 + x1) / 2, s.y, (z0 + z1) / 2, 0, (x1 - x0, s.h, z1 - z0), s.titulo)
    spot('sombra', 0, -8.4, -5, 0, (92, 15.2, 66))
    spot('sombra', 0, -8.4, 20, 0, (92, 15.2, 24))
    spot('sombra', -11.4, -3.6, -39.5, 0, (6, 12, 9))
    for s in salas.values():
        if s.externa or s.y > -1: continue
        x0, x1, z0, z1 = s.caixa
        base = min(s.y, trilho) if s.nome in ('estacao', 'deposito') else s.y
        if s.nome == 'tunel':
            cova(x0, 40.4, z0, z1, base, 3.0, 0.6)
            cova(37.0, x1, z0, 22.6, base, 3.0, 0.6)
        else: cova(x0, x1, z0, z1, max(-15.88, base), 3.0, 0.6)
    cova(-34.4, -13.3, -14.8, 3.4, L3, 3.0, 0.6)
    cova(-27.2, -22.8, -21.6, -14.8, L3, 3.0, 0.6)
    cova(-21.0, -12.8, -19.4, -14.0, L3, 3.0, 0.6)
    for nome, x, z, yaw, w in entradas: spot('entrada', x, 0, z, yaw, (w, 0, 0), nome)
    for cor, sala_, v in (('azul', 'cabine_azul', 'corredor_norte'), ('amarelo', 'sala_amarela', 'deposito'), ('vermelho', 'sala_vermelha', 'antessala')):
        s = salas[sala_]
        x0, x1, z0, z1 = s.caixa
        spot('segredo', (x0 + x1) / 2, s.y, (z0 + z1) / 2, 0, (x1 - x0, s.h, z1 - z0), cor)
        g = next(q for q in ligacoes if q.a.nome in (sala_, v) and q.b.nome in (sala_, v))
        chega = salas[v].centro
        n = Vector((g.n.x, 0, g.n.z))
        a, d, comp, normal = next(salas[v].aresta(i) for _, i, u in salas[v].perto(g.centro.x, g.centro.z, 0.5))
        spot('porta', g.centro.x, g.y, g.centro.z, math.degrees(math.atan2(normal.x, normal.z)), (2.0, 2.6, 0), cor)
    for v in ligacoes:
        if v.tipo == 'vao':
            limpa_ = v.a if v.a.nome.startswith('limpa') else v.b
            a, d, comp, normal = next(limpa_.aresta(i) for _, i, u in limpa_.perto(v.centro.x, v.centro.z, 0.5))
            spot('folha', v.centro.x, v.y, v.centro.z, math.degrees(math.atan2(-normal.x, -normal.z)) % 360, (v.w, v.h, 0), 'limpa')


forros = {'corredor_adm': [(4, 0), (9, 1)], 'corredor_lab': [(5, 0), (12, 1)], 'corredor_oeste': [(0, 5), (1, 14), (1, 15)], 'corredor_leste': [(1, 9), (0, 18)], 'corredor_norte': [(4, 1), (13, 0)], 'escritorios': [(3, 4), (4, 4), (8, 2), (6, 8)], 'lab_seco': [(2, 3), (8, 6)], 'lab_contencao': [(6, 9), (7, 9), (7, 8)], 'enfermaria': [(5, 1)], 'vestiario': [(9, 3)], 'arquivo': [(2, 6)], 'amostras': [(5, 2)], 'necropsia': [(6, 5)]}


def cela_forro(s, i, j):
    x0, x1, z0, z1 = s.caixa
    nx, nz = max(1, round((x1 - x0) / s.cor['forro'])), max(1, round((z1 - z0) / s.cor['forro']))
    return x0 + (x1 - x0) * i / nx + 0.012, x0 + (x1 - x0) * (i + 1) / nx - 0.012, z0 + (z1 - z0) * j / nz + 0.012, z0 + (z1 - z0) * (j + 1) / nz - 0.012


def buracos_forro():
    for nome, celas_ in forros.items():
        salas[nome].bolsos = [cela_forro(salas[nome], i, j) for i, j in celas_]
        salas[nome].furos_teto += salas[nome].bolsos


def bolsos():
    for nome, celas_ in forros.items():
        s = salas[nome]
        k = kit('malha', s.grupo)
        y = s.topo
        for n, (i, j) in enumerate(celas_):
            x0, x1, z0, z1 = cela_forro(s, i, j)
            aro(k, (x0, x1, z0, z1), y - 0.002, y + 0.42, 'ConcreteDark')
            plana(k, [(x0, y + 0.42, z0), (x1, y + 0.42, z0), (x1, y + 0.42, z1), (x0, y + 0.42, z1)], 'Soot', (0, -1, 0))
            rng = random.Random(n * 7 + len(nome))
            cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
            k.tube((x0 - 0.007, y + 0.26, cz - 0.12), (x1 + 0.007, y + 0.26, cz - 0.12), 0.07, None, 8, 'MetalPlate')
            k.path([(cx + 0.1, y + 0.41, cz + 0.16), (cx + 0.12, y + 0.02, cz + 0.2), (cx + 0.04, y - rng.uniform(0.3, 0.75), cz + 0.17), (cx + 0.16, y - rng.uniform(0.35, 0.8), cz + 0.28)], 0.012, 5, rng.choice(('ClothYellow', 'HullRed', 'Rubber')))


arcos = {'corredor_oeste': [('z', q) for q in (-4.8, -12.6, -23.4, -31.6)], 'corredor_leste': [('z', q) for q in (-9.4, -12.4, -24.4, -32.6)], 'corredor_norte': [('x', q) for q in (-6.4, 6.4)], 'corredor_adm': [('x', q) for q in (-13.0, -19.2)], 'corredor_lab': [('x', q) for q in (11.4, 19.4)], 'eixo': [('x', q) for q in (-10.4, -1.6, 2.4, 11.4, 20.4)], 'corredor_fundo': [('x', q) for q in (-6.6, 0.2, 9.8, 18.4)]}


def arcadas():
    for nome, lista in arcos.items():
        s = salas[nome]
        k = kit('malha', s.grupo)
        tecnico = s.tipo in ('tecnico', 'operacao')
        cor, pe, prof = ('ConcreteDark', 'MetalDark', 0.16) if tecnico else ('SteelGrayLight', 'SteelGrayDark', 0.12)
        for eixo, q in lista:
            faces_ = []
            for i in range(len(s.pts)):
                a, d, comp, n = s.aresta(i)
                if abs(d.z if eixo == 'z' else d.x) < 0.99: continue
                u = (q - a.z) / d.z if eixo == 'z' else (q - a.x) / d.x
                if not 0.3 < u < comp - 0.3 or any(f[0] - 0.42 < u < f[1] + 0.42 for f in s.furos[i]): continue
                faces_.append((a + d * u, n))
            for p, n in faces_:
                with k.frame(p.x, 0, p.z, math.degrees(math.atan2(n.x, n.z))):
                    k.box((0, (s.y + s.topo) / 2, prof / 2 - 0.02), (0.42, s.h + 0.04, prof + 0.04), cor, bevel=0.02)
                    k.box((0, s.y + 0.1, prof / 2 - 0.02), (0.5, 0.26, prof + 0.1), pe, bevel=0.02)
            if len(faces_) == 2:
                (p, _), (r, _) = faces_
                viga(k, (p.x, p.z), (r.x, r.z), s.topo, 0.24, 0.42, cor)


def arquitetura():
    comeca('deserto')
    planta()
    ligar()
    cabine()
    buracos_forro()
    buracos()
    for nome in list(salas):
        s = salas[nome]
        if nome == 'fora_cabine': cabine_fora()
        elif nome.startswith('fora_'): cobre(nome)
        else: ergue(nome)
    molduras()
    for v in ligacoes:
        if v.tipo == 'nada': forra(v)
    bolsos()
    arcadas()
    atrio()
    escadas()
    cupula()
    superficie()
    duna_refeitorio()
    caverna()
    versos()
    rampa_ninho()


apagadas = {('escritorios', -11), ('arquivo', 12.2), ('vestiario', -26), ('refeitorio', -32, -9), ('corredor_leste', 15.3, -27), ('servidores', -25, -25), ('controle', 4), ('eixo', 5), ('celas', 21.6, -12.5), ('celas', 21.6, -26), ('estacao', 34.5, -8), ('estacao', 34.5, 14), ('tunel', 14), ('tunel', -14), ('deposito', -35, 14), ('maquinas', -28), ('corredor_fundo', 12), ('capacitores', -7), ('hangar', 38, -4)}


def luzes():
    def L(sala_, x, z, *resto, **op): lampada(sala_, x, z, *resto, acesa=(sala_, x) not in apagadas and (sala_, x, z) not in apagadas, **op)
    for s in (-1, 1): L('recepcao', s * 4.5, 30, cor='Flash', alcance=11, forca=1.6, pisca=0.2 if s < 0 else 0.7, ritmo=5, tipo='pendente')
    L('seguranca', 13, 31, cor='Flash', alcance=8, forca=1.8, pisca=0.75, ritmo=7)
    L('memorial', -15, 29, cor='Fire', alcance=9, forca=1.6, tipo='pendente')
    L('atrio', -6.9, 14, L1 + 2.6, 'Fire', 9, 2.0, 0.2, 1.5, 90, 'parede')
    L('atrio', 6.9, 17.5, L1 + 2.6, 'Fire', 9, 2.0, 0.2, 1.5, 270, 'parede')
    for x, z in ((29, 2), (38, 10), (38, -4)): L('hangar', x, z, cor='Flash', alcance=14, forca=2.2, tipo='industrial', pisca=0.1 if z != 10 else 0.72, ritmo=6)
    L('escritorios', -17, 20, forca=1.7)
    L('escritorios', -11, 14.5, forca=1.7, pisca=0.75, ritmo=7)
    L('diretoria', -17.6, 7.6, cor='Fire', alcance=7, forca=1.6, tipo='pendente')
    L('reuniao', -10.4, 7.6, alcance=7, forca=1.5)
    L('corredor_adm', -22, 2.8, forca=1.6)
    L('corredor_adm', -9.5, 2.8, forca=1.6, pisca=0.7, ritmo=6)
    L('limpa_1', 0, 4.6, cor='Electric', alcance=8, forca=2.6, pisca=0.02, yaw=90)
    for x in (-8.5, 8.5): L('galeria', x, -1.6, cor='Fire', alcance=9, forca=1.7, tipo='pendente')
    L('corredor_lab', 11.5, 2.8, forca=1.7)
    L('corredor_lab', 25.5, 2.8, forca=1.7, pisca=0.7, ritmo=6)
    L('arquivo', 12.2, 17, forca=1.7, pisca=0.25)
    L('enfermaria', 15.5, 8, forca=1.8)
    L('escada_leste', 10.55, 8, L1 + 2.0, 'Flash', 10, 1.9, 0.2, 2, 270, 'parede')
    L('corredor_oeste', -15.3, -6, forca=1.6, yaw=90)
    L('corredor_oeste', -15.3, -26, forca=1.6, yaw=90, pisca=0.75, ritmo=7)
    L('corredor_leste', 15.3, -8, forca=1.6, yaw=90)
    L('corredor_leste', 15.3, -27, forca=1.6, yaw=90)
    L('corredor_norte', 0, -34.5, cor='Red', forca=2.0, alcance=8)
    L('servidores', -25, -25, cor=luz_azul, alcance=10, forca=2.4, pisca=0.1)
    L('servidores', -25, -31, cor=luz_azul, alcance=10, forca=2.4, pisca=0.3)
    L('vestiario', -26, -18, forca=1.6)
    L('cozinha', -22, -10, forca=1.7, pisca=0.72, ritmo=7)
    L('refeitorio', -32, 0, cor='Flash', alcance=10, forca=1.7, tipo='pendente')
    L('refeitorio', -32, -9, cor='Flash', alcance=9, forca=1.5, tipo='pendente', pisca=0.6)
    L('lab_seco', 22.5, -4.4, forca=1.9)
    L('lab_contencao', 21, -17, forca=1.9)
    L('lab_contencao', 27, -20, cor='ToxicLight', alcance=7, forca=1.9, pisca=0.4)
    L('amostras', 22, -30, cor=luz_azul, alcance=9, forca=2.2)
    L('cabine_azul', 0, -30, cor=luz_azul, alcance=7, forca=2.2, pisca=0.05)
    L('controle', -4, -2.4, cor='Fire', alcance=8, forca=1.7)
    L('controle', 4, -2.4, cor='Fire', alcance=8, forca=1.7, pisca=0.7, ritmo=6)
    L('eixo', -8, 2.6, cor='Red', alcance=8, forca=1.9)
    L('eixo', 5, 2.6, forca=1.6)
    L('eixo', 18, 2.6, forca=1.6, pisca=0.7, ritmo=6)
    L('necropsia', 18, -3.6, forca=2.0)
    for z in (-12.5, -19, -26): L('celas', 21.6, z, cor='Red' if z == -19 else 'Flash', alcance=11, forca=2.6, pisca=0.3)
    L('celas', 26.8, -21.9, cor='Flash', alcance=5.5, forca=3.0, pisca=0.0)
    L('limpa_2', 26.1, 3.5, cor='Electric', alcance=8, forca=2.6, pisca=0.02)
    for z in (-15, -8, 5, 14): L('estacao', 34.5, z, cor='Flash', alcance=14, forca=2.8, tipo='industrial', pisca=0.72 if z == 5 else 0.1, ritmo=6)
    L('escada_carga', 29.35, 13.6, L1 + 2.2, 'Fire', 10, 2.2, 0.2, 2, 270, 'parede')
    for x in (28, 14, 0, -14): L('tunel', x, 21.25, trilho + 3.0, 'Fire', 11, 2.6, 0.75 if x == 14 else 0.2, 5, 0, 'parede')
    for x, z in ((-26, 14), (-35, 14), (-36, 23)): L('deposito', x, z, cor='Flash', alcance=14, forca=2.7, tipo='industrial', pisca=0.6 if z == 23 else 0.1)
    L('sala_amarela', -38, 3.8, cor='Flash', alcance=9, forca=2.6, pisca=0.0)
    L('maquinas', -20, -4, cor='Fire', alcance=14, forca=3.2, tipo='industrial')
    L('maquinas', -28, 2, cor='Fire', alcance=11, forca=1.9, pisca=0.5, tipo='industrial')
    L('ninho', -20, -24, cor='Magic', alcance=12, forca=2.2, pisca=0.3)
    L('ninho', -29, -28, cor='Neon', alcance=11, forca=1.8, pisca=0.3)
    L('ninho', -29, -18, cor='Magic', alcance=9, forca=1.8, pisca=0.3)
    L('corredor_fundo', -4, -34.5, cor='Red', alcance=11, forca=2.8)
    L('corredor_fundo', 12, -34.5, cor='Red', alcance=8, forca=1.8, pisca=0.7, ritmo=6)
    L('escada_norte', -12.95, -40, L1 + 2.2, 'Red', 10, 2.6, 0.2, 2, 90, 'parede')
    for x, z in ((-9, -14), (9, -24)): L('portal', x, z, L3 + 7.5, 'Fire', 18, 3.4, 0.2, 1.5, 0, 'industrial')
    spot('luz', 0, L3 + 6, -18.6, 10, (18, 5.0, 0.7), 'CoreBlue')
    for x in (-7, 7): L('capacitores', x, 1.5, cor=luz_azul, alcance=13, forca=3.2, pisca=0.4)
    L('limpa_3', 15.6, 5.7, cor='Electric', alcance=8, forca=2.6, pisca=0.02)
    L('escada_fundo', 24, 9.55, L3 + 5.4, 'Fire', 10, 2.0, 0.2, 2, 180, 'parede')
    for x, y, z, raio, f, cor in ((21.6, L2 + 1.2, -26.6, 8, 2.4, 'LichGlow'), (8.8, L2 + 1.0, -34.4, 7, 2.2, 'LichGlow'), (-16.4, L2 + 1.2, -10.4, 8, 2.4, 'LichGlow'), (-9.8, L3 + 1.4, -21.6, 9, 2.6, 'LichGlow'), (25.6, L1 + 1.0, -18.2, 6, 2.0, 'LichGlow'), (-23, L3 + 1.8, -5, 11, 3.0, 'Magic'), (-28.4, L3 + 1.4, -1.2, 8, 2.4, 'CoreBlue'), (-16.6, L3 + 1.3, -8.0, 7, 2.2, 'CoreBlue'), (-29.4, fundo + 2.4, -19.4, 9, 2.4, 'LichGlow'), (1.0, L3 + 1.4, -26.4, 9, 2.4, 'CoreBlue')): spot('luz', x, y, z, 20, (raio, f, 0.8), cor)
    L('sala_vermelha', -40.5, -3, cor='Fire', alcance=7, forca=1.6, pisca=0.0, tipo='pendente')


def fotografa(nome, vistas, tamanho=(800, 450)):
    studio((0.30, 0.29, 0.27), 0.55, 2.6)
    for m in bpy.data.materials: m.use_backface_culling = True
    if 'Glass' in bpy.data.materials:
        vidro = bpy.data.materials['Glass']
        next(n for n in vidro.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Alpha'].default_value = 0.25
        try: vidro.surface_render_method = 'BLENDED'
        except AttributeError: pass
    cena = bpy.context.scene
    for o in list(bpy.data.objects):
        if o.type != 'EMPTY' or not o.name.startswith('luz;'): continue
        f = o.name.split(';')
        dado = bpy.data.lights.new('p', 'POINT')
        cor = [linear(c) for c in palette[f[1]]]
        dado.color, dado.energy, dado.use_shadow = cor, float(f[3]) * float(f[4]) * 11, False
        dado.use_custom_distance, dado.cutoff_distance = True, float(f[3])
        l = bpy.data.objects.new('p', dado)
        l.location = o.location
        cena.collection.objects.link(l)
    for item in vistas:
        tag, olho, alvo = item[:3]
        photo(nome + '_' + tag, olho, alvo, item[3] if len(item) > 3 else 17, tamanho)


def olhares():
    saida = []
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        cx, cz = s.centro
        y = s.y + 1.65
        if x1 - x0 >= z1 - z0: a, b = (x0 + 0.9, z0 + 0.9 if z1 - z0 > 4 else cz), (x1 - 0.9, z1 - 0.9 if z1 - z0 > 4 else cz)
        else: a, b = (x0 + 0.9 if x1 - x0 > 4 else cx, z0 + 0.9), (x1 - 0.9 if x1 - x0 > 4 else cx, z1 - 0.9)
        saida.append((s.nome + '_a', (a[0], y, a[1]), (b[0], y - 0.35, b[1])))
        saida.append((s.nome + '_b', (b[0], y, b[1]), (a[0], y - 0.35, a[1])))
    return saida


fora_vistas = [('alto', (44, 40, 70), (0, 0, 0), 24), ('frente', (3, 2.2, 56), (-1, 3, 30), 20), ('costas', (-34, 14, -58), (0, 0, -10), 22), ('hangar', (42, 3, 40), (33, 3, 10), 20), ('cratera', (-54, 3.2, -4), (-40, -3, -4), 18), ('cupula', (-22, 6, -44), (0, 4, -19), 20)]


especiais = [('esp_gruta1', (-15.2, L3 + 1.6, -16.2), (-20, L3 + 1.0, -8), 15), ('esp_gruta2', (-25, L3 + 1.65, -13.6), (-20, L3 + 1.6, -4), 15), ('esp_gruta3', (-25, L3 + 1.65, -9.0), (-25, L3 + 1.9, -16), 15), ('esp_gruta4', (-18.6, L3 + 1.65, -2.0), (-25.5, L3 + 1.6, -14), 15), ('esp_gruta5', (-23, L3 + 1.65, -8), (-14, L3 + 1.4, -16.4), 15), ('esp_gruta6', (-26.6, L3 + 2.2, -16.0), (-22.6, L3 + 1.8, -12), 14), ('esp_portal_porta', (0.4, L3 + 1.7, -6.6), (0, L3 + 5.4, -20), 14), ('esp_portal_balcao', (-3.0, L2 + 1.7, -7.6), (0, L3 + 4.4, -20), 14), ('esp_portal_galeria', (0, L1 + 1.7, -4.6), (0, L3 + 5, -21), 16), ('esp_portal_tras', (-6.5, L3 + 1.7, -30.4), (1.0, L3 + 5, -18), 14), ('esp_portal_brecha', (-11.6, L3 + 1.7, -16.4), (2, L3 + 4.6, -20), 14),
              ('esp_cabine', (0.0, L1 + 1.7, -31.6), (0, L1 + 0.4, -22), 15), ('esp_fissura', (-15.0, L3 + 1.6, -14.8), (-25, L3 + 1.0, -5), 14), ('esp_fissura_porta', (-27.0, L3 + 1.6, -3.4), (-37, L3 + 1.4, -3), 16), ('esp_fissura_volta', (-32.6, L3 + 1.6, -3.0), (-20, L3 + 1.2, -6), 14), ('esp_ninho_alto', (-15.4, L2 + 1.7, -16.2), (-28, fundo + 1.4, -24), 14), ('esp_ninho_baixo', (-21.4, fundo + 1.7, -31.0), (-29, fundo + 2.4, -20), 14), ('esp_rampa', (-25, fundo + 1.7, -23.6), (-25, L3 + 0.6, -12), 15),
              ('esp_atrio_alto', (0, L0 + 1.7, 21.4), (0, L1 + 2.0, 9), 14), ('esp_atrio_baixo', (5.8, L1 + 1.7, 8.8), (-1, L0 + 1.2, 19), 14), ('esp_duna', (-43.6, 1.2, -4.4), (-33, L1 + 0.6, -4), 14), ('esp_celas', (21.6, L2 + 1.7, -9.0), (21.6, L2 + 1.4, -28), 15), ('esp_estacao', (33.0, L2 + 1.7, 17.0), (39, L2 + 1.6, -6), 15), ('esp_poco', (34.5, L0 + 1.7, 3.4), (34.5, L2, -2.4), 15), ('esp_tunel', (30.0, trilho + 1.7, 22.4), (4, trilho + 1.4, 24), 16), ('esp_balcao', (0.6, L0 + 1.7, 35.0), (-3.4, L0 + 1.4, 24), 15)]


def monta(mobilia=True):
    arquitetura()
    luzes()
    volumes()
    Kit.pecas.clear()
    mobiliada.terreno_[0], mobiliada.medidor_[0] = terreno, longe_das_salas
    marcas(*(mobiliada.mobilia() if mobilia else ()))


def termina(nome='deserto', exporta=True):
    spot('nucleo', 0, L3 + 5, -20, 0)
    for chave, k in list(kits.items()): k.bake(34 if chave.startswith('malha') else 180 if chave.startswith('rocha') else None)
    fecha(nome, 'Instituto Meridiano', 3, raio=56, exporta=exporta)
    print('SOLIDOS', len(Kit.solids), 'LUZES', sum(o.name.startswith('luz;') for o in bpy.data.objects))
    for o in sorted((o for o in bpy.data.objects if o.type == 'MESH' and not o.name.startswith('solido')), key=lambda o: -len(o.data.loop_triangles) if o.data.loop_triangles else 0)[:0]: pass


if __name__ == '__main__':
    opcoes = args()
    monta('vazio' not in opcoes)
    termina(exporta='seco' not in opcoes)
    tri = 0
    for o in bpy.data.objects:
        if o.type == 'MESH' and not o.name.startswith('solido'):
            o.data.calc_loop_triangles()
            tri += len(o.data.loop_triangles)
    print('TRIANGULOS', tri)
    if 'conta' in opcoes:
        from collections import Counter
        quanto, soma = Counter(), Counter()
        for q in Kit.pecas:
            quanto[q.nome] += 1
            soma[q.nome] += q.molde.triangulos
        for nome, n in soma.most_common(40): print('  %-24s %3d x %6d = %7d' % (nome, quanto[nome], n / quanto[nome], n))
        partes = Counter()
        for o in bpy.data.objects:
            if o.type == 'MESH' and not o.name.startswith('solido'): partes[o.name] = len(o.data.loop_triangles)
        print('  MOVEIS %d  ARQUITETURA %d' % (sum(n for q, n in partes.items() if q.endswith(('_moveis', '_moveis_longe'))), sum(n for q, n in partes.items() if not q.endswith(('_moveis', '_moveis_longe')))))
        print('  ' + ', '.join('%s %d' % q for q in partes.most_common(30)))
    quais = [o[5:] for o in opcoes if o.startswith('foto=')]
    if quais:
        vistas = especiais + olhares() + [('fora_' + v[0],) + v[1:] for v in fora_vistas]
        if quais != ['tudo']: vistas = [v for v in vistas if any(v[0].startswith(q) for q in quais[0].split(','))]
        fotografa('des', vistas)
