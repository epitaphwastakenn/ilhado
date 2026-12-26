import DEADZONE_base as base
from DEADZONE_predios import *
from ZONAS_carros import *
from collections import Counter

covas, capas, relevos = [], [], []
R = 24.0
tema = {'ilha': dict(fora='PlasterCream', dentro='PlasterWhite', faixa='PlasterOchre', piso='PlankDark', telha='RoofTileDark', metal='ClothOlive', aviso='Hazard', pedra='Basalt', pedra2='BasaltLight', casca='AshBark', terra='Mud', pano='LifeVest'),
        'tundra': dict(fora='Concrete', dentro='PlasterWhite', faixa='LabTeal', piso='FloorTile', telha='RoofSlate', metal='ClothKhaki', aviso='HullRed', pedra='SlateRock', pedra2='TundraRock', casca='AshBark', terra='Gravel', pano='ClothOlive'),
        'deserto': dict(fora='AdobeLight', dentro='PlasterCream', faixa='JumpOrange', piso='Concrete', telha='RoofShingleDark', metal='Sandstone', aviso='JumpOrange', pedra='RedRock', pedra2='Sandstone', casca='Soot', terra='Clay', pano='JumpOrange'),
        'abismo': dict(fora='Concrete', dentro='PlasterCream', faixa='ClothNavy', piso='CastleStoneLight', telha='CastleRoofDark', metal='SteelGrayDark', aviso='Hazard', pedra='CavernRock', pedra2='CavernRockLight', casca='FungusStem', terra='CavernRockDark', pano='CastleRoof')}


def buraco(x, z):
    y = 0.0
    for cx, cz, hx, hz, d, yaw, f in covas:
        a = math.radians(yaw)
        dx, dz = x - cx, z - cz
        y = min(y, d * (1 - block(dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a), 0, 0, hx, hz, max(0.1, f))))
    return y


def cima(x, z):
    for x0, x1, z0, z1, h in capas:
        if x0 <= x <= x1 and z0 <= z <= z1: return h
    return buraco(x, z)


def comeca(nome):
    reset()
    leve[0] = 1.0
    base.theme[0] = nome
    base.reliefs[nome] = cima
    Kit.solids.clear()
    Kit.count = 0
    getattr(Kit, 'pecas', []).clear()
    covas.clear()
    capas.clear()
    return tema[nome]


def caixa(k, x, z, yaw=0, y=0.0, tag='maleta'): return spot_at(k, 'caixa', (x, y + 0.01, z), yaw, tag=tag)


def sala(k, x, z, w, d, y=0.0, n=4, tag='', yaw=0): return spot_at(k, 'sala', (x, y, z), yaw, (w, n, d), tag)


def toca(k, x, z, y=0.0): return spot_at(k, 'toca', (x, y, z))


def luz(k, g, x, y, z, color='Flash', reach=9, power=2.0, flicker=0.2, speed=1.5, corpo='teto'):
    if corpo == 'teto':
        k.box((x, y, z), (0.9, 0.07, 0.24), 'MetalPlate', bevel=0.015)
        acende(k, g, lambda q: q.box((x, y - 0.045, z), (0.8, 0.025, 0.14), color))
    elif corpo == 'bulbo':
        k.tube((x, y + 0.5, z), (x, y + 0.12, z), 0.012, None, 4, 'Rubber')
        acende(k, g, lambda q: q.blob((x, y + 0.05, z), 0.07, color, 0))
    elif corpo == 'poste':
        k.box((x, y, z), (0.24, 0.16, 0.24), 'MetalDark', bevel=0.03)
        acende(k, g, lambda q: q.box((x, y - 0.09, z), (0.18, 0.03, 0.18), color))
    q = k.m @ Vector((x, y - 0.35, z))
    spot('luz', q.x, q.y, q.z, flicker * 100, (reach, power, speed), color)


def acende(k, g, desenha):
    g.push(k.m)
    desenha(g)
    g.stack.pop()


def parede(k, a, b, h, t=0.22, furos=(), y0=0.0, fora='PlasterCream', dentro='PlasterWhite', barra=None, topo=None, ruina=None, v=None, moldura='WoodDark', seed=1, folha=True, pontas=(0.0, 0.0)):
    rng = random.Random(seed)
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    d = b - a
    length = d.length
    d.normalize()
    yaw = math.degrees(math.atan2(d.x, d.z)) - 90
    cuts = {0.0 - pontas[0], length + pontas[1]}
    for c, w, lo, hi, *r in furos: cuts |= {c - w / 2, c + w / 2}
    if ruina:
        n = max(2, int(length / 0.55))
        cuts |= {length * i / n for i in range(1, n)}
    cuts = sorted(cuts)
    with k.frame(a.x, y0, a.z, yaw):
        for u0, u1 in zip(cuts, cuts[1:]):
            if u1 - u0 < 0.01: continue
            m = (u0 + u1) / 2
            tall = h if not ruina else max(0.0, min(h, ruina(m / length) + rng.uniform(-0.16, 0.16)))
            gaps = sorted((lo, hi) for c, w, lo, hi, *r in furos if abs(m - c) < w / 2)
            y = 0.0
            parts = []
            for lo, hi in gaps:
                if lo > y + 0.01: parts.append((y, min(lo, tall)))
                y = max(y, hi)
            if tall > y + 0.01: parts.append((y, tall))
            for lo, hi in parts:
                if hi - lo < 0.02: continue
                if barra and lo < barra[1] < hi:
                    bloco(k, (u0, lo, -t / 2), (u1, barra[1], t / 2), fora, barra[2] if len(barra) > 2 else fora, barra[0], solido=False)
                    bloco(k, (u0, barra[1], -t / 2), (u1, hi, t / 2), fora, fora, dentro, topo, solido=False)
                    k.solid(k.m, [(x, yy, z) for x in (u0, u1) for yy in (lo, hi) for z in (-t / 2, t / 2)])
                else: bloco(k, (u0, lo, -t / 2), (u1, hi, t / 2), fora, fora, barra[0] if barra and hi <= barra[1] + 0.01 else dentro, topo)
            if ruina and tall < h - 0.4 and rng.random() < 0.4: k.path([(m, tall - 0.1, 0), (m + rng.uniform(-0.08, 0.08), tall + 0.25, 0), (m + rng.uniform(-0.3, 0.3), tall + rng.uniform(0.35, 0.7), rng.uniform(-0.25, 0.25))], 0.018, 4, 'Rust', smooth=False)
        for n, (c, w, lo, hi, *r) in enumerate(furos):
            kind = r[0] if r else 'porta'
            if kind == 'vao': continue
            e = 0.07
            for s in (-1, 1): bloco(k, (c + s * w / 2 - e / 2 - s * e / 2, lo, -t / 2 - 0.035), (c + s * w / 2 + e / 2 - s * e / 2, hi, t / 2 + 0.035), moldura, solido=False)
            bloco(k, (c - w / 2, hi - e, -t / 2 - 0.035), (c + w / 2, hi, t / 2 + 0.035), moldura, solido=False)
            if kind == 'porta' and folha:
                side = rng.choice((-1, 1))
                with k.frame(c + side * (w / 2 - 0.09), lo, -t / 2 - 0.03, side * rng.uniform(78, 96)):
                    ww = w - 0.2
                    bloco(k, (min(0, -side * ww), 0.02, -0.025), (max(0, -side * ww), hi - lo - 0.1, 0.025), 'WoodDark' if moldura.startswith('Wood') else 'MetalPlateDark', solido=False)
                    for hy in (0.5, 1.4): bloco(k, (min(-side * 0.12, -side * (ww - 0.12)), hy, -0.034), (max(-side * 0.12, -side * (ww - 0.12)), hy + 0.5, 0.034), 'WoodLight' if moldura.startswith('Wood') else 'MetalPlate', solido=False)
                    k.blob((-side * (ww - 0.08), 1.02, 0.05), 0.035, 'Brass', 0)
            if kind in ('janela', 'tabua', 'grade'):
                bloco(k, (c - w / 2 - 0.05, lo, -t / 2 - 0.07), (c + w / 2 + 0.05, lo + 0.06, t / 2 + 0.07), moldura, solido=False)
                nx, ny = max(1, round(w / 0.7)), max(1, round((hi - lo) / 0.8))
                if kind == 'grade':
                    for q in range(1, int(w / 0.16)): k.tube((c - w / 2 + q * 0.16, lo, 0), (c - w / 2 + q * 0.16, hi, 0), 0.016, None, 5, 'MetalDark', (False, False))
                else:
                    for q in range(1, nx): bloco(k, (c - w / 2 + q * w / nx - 0.02, lo, -0.03), (c - w / 2 + q * w / nx + 0.02, hi, 0.03), moldura, solido=False)
                    for q in range(1, ny): bloco(k, (c - w / 2, lo + q * (hi - lo) / ny - 0.02, -0.03), (c + w / 2, lo + q * (hi - lo) / ny + 0.02, 0.03), moldura, solido=False)
                k.solid(k.m, [(x, yy, z) for x in (c - w / 2, c + w / 2) for yy in (lo, hi) for z in (-0.05, 0.05)])
                if kind == 'tabua':
                    for q in range(3):
                        with k.frame(c + rng.uniform(-0.05, 0.05), lo + (q + 0.5) * (hi - lo) / 3, t / 2 + 0.05, 0, 0, rng.uniform(-9, 9)): k.box((0, 0, 0), (w + 0.36, 0.2, 0.035), rng.choice(('PlankLight', 'PlankDark', 'WoodLight')), bevel=0.008)
                elif v and kind == 'janela':
                    v.push(k.m)
                    for qx in range(nx):
                        for qy in range(ny):
                            if rng.random() < 0.45: continue
                            p0, p1 = c - w / 2 + qx * w / nx + 0.02, c - w / 2 + (qx + 1) * w / nx - 0.02
                            h0, h1 = lo + qy * (hi - lo) / ny + 0.03, lo + (qy + 1) * (hi - lo) / ny - 0.03
                            pts = [(p0, h0, 0), (p1, h0, 0), (p1, h1, 0), (p0, h1, 0)]
                            if rng.random() < 0.5: pts = [(p0, h0, 0), (p1, h0, 0), (p1, h0 + (h1 - h0) * rng.uniform(0.2, 0.8), 0), (p0 + (p1 - p0) * 0.4, h0 + (h1 - h0) * 0.35, 0), (p0, h1, 0)]
                            v.face(pts, 'Glass', False, True)
                    v.stack.pop()


def laje(k, x0, x1, z0, z1, y, t=0.2, cor='PlankDark', furos=(), teto=None, lado=None, solido=True):
    xs = sorted({x0, x1} | {min(x1, max(x0, f[i])) for f in furos for i in (0, 1)})
    zs = sorted({z0, z1} | {min(z1, max(z0, f[i])) for f in furos for i in (2, 3)})
    for a, b in zip(zs, zs[1:]):
        run = None
        for c, d in zip(xs, xs[1:]):
            mx, mz = (c + d) / 2, (a + b) / 2
            open_ = any(f[0] < mx < f[1] and f[2] < mz < f[3] for f in furos)
            if open_:
                if run: bloco(k, (run[0], y - t, a), (run[1], y, b), lado or cor, topo=cor, base_=teto or cor, solido=solido)
                run = None
            else: run = (run[0], d) if run else (c, d)
        if run: bloco(k, (run[0], y - t, a), (run[1], y, b), lado or cor, topo=cor, base_=teto or cor, solido=solido)


def casa(k, v, x0, x1, z0, z1, h, y0=0.0, t=0.22, frente=(), tras=(), esq=(), dir_=(), **kw):
    ruina = kw.pop('ruinas', {})
    kw.setdefault('v', v)
    parede(k, (x0, z1), (x1, z1), h, t, frente, y0, pontas=(t / 2, t / 2), ruina=ruina.get('frente'), seed=kw.pop('seed', 1) + 1, **kw)
    parede(k, (x1, z0), (x0, z0), h, t, tras, y0, pontas=(t / 2, t / 2), ruina=ruina.get('tras'), seed=2, **kw)
    parede(k, (x0, z0), (x0, z1), h, t, esq, y0, pontas=(-t / 2, -t / 2), ruina=ruina.get('esq'), seed=3, **kw)
    parede(k, (x1, z1), (x1, z0), h, t, dir_, y0, pontas=(-t / 2, -t / 2), ruina=ruina.get('dir'), seed=4, **kw)


def escada(k, x, z, yaw, y0, y1, w=1.1, cor='WoodDark', lado='WoodLight', guarda=(True, True), passo=0.27, cheia=False):
    n = max(2, math.ceil((y1 - y0) / 0.19))
    rise = (y1 - y0) / n
    comprimento = n * passo
    with k.frame(x, y0, z, yaw):
        for i in range(n):
            low = 0.0 if cheia else max(0.0, (i - 1.4) * rise)
            bloco(k, (-w / 2, low, i * passo), (w / 2, (i + 1) * rise, (i + 1) * passo), lado, topo=cor, solido=False)
        k.solid(k.m, [(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -0.12), (y1 - y0, comprimento - passo * 0.4), (y1 - y0, comprimento), (max(-0.02, y1 - y0 - 0.6), comprimento), (-0.02, 0.5))])
        for s, on in zip((-1, 1), guarda):
            if not on: continue
            p = s * (w / 2 - 0.03)
            for i in range(0, n, 3): k.box((p, (i + 1) * rise + 0.45, (i + 0.5) * passo), (0.045, 0.92, 0.045), lado)
            k.tube((p, rise + 0.92, 0.5 * passo), (p, y1 - y0 + 0.92, comprimento - 0.5 * passo), 0.035, None, 6, cor)
            k.box((p, y1 - y0 + 0.45, comprimento - 0.5 * passo), (0.055, 0.94, 0.055), lado)
    return comprimento


def escada_ate(k, x, z, yaw, y0, y1, w=1.1, *resto, **mais):
    comprimento = max(2, math.ceil((y1 - y0) / 0.19)) * 0.27 - 0.03
    a = math.radians(yaw)
    return escada(k, x - math.sin(a) * comprimento, z - math.cos(a) * comprimento, yaw, y0, y1, w, *resto, **mais)


def escada_u(k, x, z, yaw, y0, y1, w=1.1, cor='Concrete', lado='ConcreteDark', guarda='MetalDark', vao=0.12):
    meio = (y0 + y1) / 2
    n = max(2, math.ceil((meio - y0) / 0.19))
    fundo = n * 0.27
    with k.frame(x, 0, z, yaw):
        p = (w + vao) / 2
        escada(k, -p, 0, 0, y0, meio, w, cor, lado, (False, True))
        bloco(k, (-p - w / 2, meio - 0.18, fundo), (p + w / 2, meio, fundo + w), cor, topo=cor, base_=lado)
        with k.frame(p, 0, fundo, 180): escada(k, 0, 0, 0, meio, y1, w, cor, lado, (True, False))
    return fundo + w


def grade(k, a, b, y=0.0, h=1.0, cor='MetalDark', solido=True, cheia=None):
    a, b = Vector((a[0], y, a[1])), Vector((b[0], y, b[1]))
    d = b - a
    n = max(1, round(d.length / 1.2))
    up = Vector((0, 1, 0))
    for i in range(n + 1): k.tube(a + d * i / n, a + d * i / n + up * h, 0.028, None, 5, cor)
    for q in (0.5, 1.0): k.tube(a + up * h * q, b + up * h * q, 0.022 if q < 1 else 0.032, None, 5, cor)
    if cheia:
        yaw = math.degrees(math.atan2(d.x, d.z)) - 90
        with k.frame((a.x + b.x) / 2, y, (a.z + b.z) / 2, yaw): k.box((0, h * 0.45, 0), (d.length, h * 0.7, 0.03), cheia)
    if solido:
        s = Vector((d.z, 0, -d.x)).normalized() * 0.04
        k.solid(k.m, [p + s * q + up * yy for p in (a, b) for q in (-1, 1) for yy in (0, h)])


def telhado(k, x0, x1, z0, z1, y, alto, cor='RoofTileDark', beiral=0.45, eixo='x', oitao=None, forro='PlankDark', t=0.12, falhas=(), seed=1):
    rng = random.Random(seed)
    if eixo == 'z':
        with k.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): telhado(k, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, alto, cor, beiral, 'x', oitao, forro, t, falhas, seed)
        return
    cz, half = (z0 + z1) / 2, (z1 - z0) / 2
    slope = alto / half
    n = max(2, round((x1 - x0 + beiral * 2) / 1.1))
    w = (x1 - x0 + beiral * 2) / n
    for s in (-1, 1):
        run = None
        pieces = []
        for i in range(n):
            hole = next((f for f in falhas if f[0] == s and f[1] <= i < f[2]), None)
            u0, u1 = x0 - beiral + i * w, x0 - beiral + (i + 1) * w
            if hole is None:
                run = (run[0], u1) if run else (u0, u1)
                continue
            if run: pieces.append((run[0], run[1], 0.0, 1.0))
            run = None
            pieces.append((u0, u1, 0.0, hole[3] + rng.uniform(-0.08, 0.08)))
            if hole[4] < 1: pieces.append((u0, u1, hole[4] + rng.uniform(-0.08, 0.08), 1.0))
        if run: pieces.append((run[0], run[1], 0.0, 1.0))
        eave, ridge = half + beiral, 0.0
        pt = lambda q, up: (y + alto - slope * (ridge + (eave - ridge) * q) + up, cz + s * (ridge + (eave - ridge) * q))
        for u0, u1, q0, q1 in pieces:
            if q1 - q0 < 0.05: continue
            pts = [(u, *pt(q, up)) for q in (q0, q1) for up in (0, t) for u in (u0, u1)]
            vs = [k.vert(p) for p in pts]
            faces = []
            for q, c in (((0, 1, 5, 4), forro), ((2, 6, 7, 3), cor), ((0, 2, 3, 1), cor), ((4, 5, 7, 6), cor), ((0, 4, 6, 2), cor), ((1, 3, 7, 5), cor)):
                f = k.bm.faces.new([vs[i] for i in q])
                f.material_index = k.slot(c)
                faces.append(f)
            k.closed(faces)
            k.solid(k.m, pts)
        for i in range(n + 1):
            u = x0 - beiral + i * w
            a, b = pt(0.02, -0.06), pt(0.97, -0.06)
            k.tube((u, a[0], a[1]), (u, b[0], b[1]), 0.05, None, 4, 'WoodDark', smooth=False)
        rows = 5
        for r in range(1, rows):
            a = pt(r / rows, t + 0.012)
            for u0, u1, q0, q1 in pieces:
                if q0 < r / rows < q1: k.tube((u0, a[0], a[1]), (u1, a[0], a[1]), 0.035, None, 4, cor, smooth=False)
    k.box(((x0 + x1) / 2, y + alto + t * 0.9, cz), (x1 - x0 + beiral * 2, 0.12, 0.36), cor, bevel=0.03)
    if oitao:
        for u, s in ((x0, -1), (x1, 1)):
            prism = [(u + q * 0.1, yy, zz) for q in (-1, 1) for yy, zz in ((y, z0 - 0.11), (y, z1 + 0.11), (y + alto - 0.02, cz))]
            k.hull(prism, oitao, solid=True)


def parapeito(k, x0, x1, z0, z1, y, h=0.5, cor='Concrete', t=0.22, vaos=()):
    for a, b, tag in (((x0, z1), (x1, z1), 'frente'), ((x1, z0), (x0, z0), 'tras'), ((x0, z0), (x0, z1), 'esq'), ((x1, z1), (x1, z0), 'dir')):
        if tag in vaos: continue
        parede(k, a, b, h, t, (), y, cor, cor, pontas=(t / 2, t / 2) if tag in ('frente', 'tras') else (-t / 2, -t / 2))


def cova(x0, x1, z0, z1, piso, folga=3.2, borda=0.6):
    covas.append(((x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2 + folga, (z1 - z0) / 2 + folga, piso - 0.12, 0.0, borda))


def capa(nome, x0, x1, z0, z1, furos=(), y=0.07, margem=7.4, morro=0.0, seed=1):
    k = Kit('terra;cobertura_' + nome)
    m = margem if hasattr(margem, '__len__') else (margem,) * 4
    a0, a1, b0, b1 = x0 - m[0], x1 + m[1], z0 - m[2], z1 + m[3]
    capas.append((a0 + (0.8 if m[0] > 1 else 0), a1 - (0.8 if m[1] > 1 else 0), b0 + (0.8 if m[2] > 1 else 0), b1 - (0.8 if m[3] > 1 else 0), y))
    xs = sorted({a0, a1, a0 + 0.8, a1 - 0.8} | {a0 + 0.8 + i * (a1 - a0 - 1.6) / max(1, round((a1 - a0) / 1.6)) for i in range(round((a1 - a0) / 1.6))} | {f[i] for f in furos for i in (0, 1)})
    zs = sorted({b0, b1, b0 + 0.8, b1 - 0.8} | {b0 + 0.8 + i * (b1 - b0 - 1.6) / max(1, round((b1 - b0) / 1.6)) for i in range(round((b1 - b0) / 1.6))} | {f[i] for f in furos for i in (2, 3)})
    clean = lambda vs: [v for i, v in enumerate(vs) if i == 0 or v - vs[i - 1] > 0.02]
    xs, zs = clean(xs), clean(zs)

    def height(x, z):
        edge = min([d for d, g in ((x - a0, m[0]), (a1 - x, m[1]), (z - b0, m[2]), (b1 - z, m[3])) if g > 1] or [9])
        if edge < 0.05: return -0.45
        for d, g in ((x - a0, m[0]), (a1 - x, m[1]), (z - b0, m[2]), (b1 - z, m[3])):
            if g <= 1: edge = min(edge, 1.3 + d)
        near = min([math.hypot(max(f[0] - x, 0, x - f[1]), max(f[2] - z, 0, z - f[3])) for f in furos] or [9])
        lump = morro * step(0.8, max(m) * 0.9, edge) * step(0.1, 2.5, near)
        return y + lump + (0.05 * noise.noise(Vector((x * 0.4 + seed, z * 0.4, 0))) if near > 0.3 and edge > 1.2 else 0)
    grid = {}
    for x in xs:
        for z in zs: grid[x, z] = k.vert((x, height(x, z), z))
    faces = []
    for x, xx in zip(xs, xs[1:]):
        for z, zz in zip(zs, zs[1:]):
            mx, mz = (x + xx) / 2, (z + zz) / 2
            if any(f[0] - 0.01 < mx < f[1] + 0.01 and f[2] - 0.01 < mz < f[3] + 0.01 for f in furos): continue
            for tri in ((grid[x, z], grid[x, zz], grid[xx, zz]), (grid[x, z], grid[xx, zz], grid[xx, z])):
                f = k.bm.faces.new(tri)
                f.material_index = k.slot('Dirt')
                f.smooth = True
                faces.append(f)
    for v in [v for v in k.bm.verts if not v.link_faces]: k.bm.verts.remove(v)
    k.bake()
    shell(None, 'cobertura_' + nome)


def fecha(nome, titulo, perigo, portao=False, raio=R, exporta=True):
    spot('distrito', 0, 0, 0, 0, (raio, perigo, 1 if portao else 0), titulo)
    for cx, cz, hx, hz, d, yaw, f in covas: spot('cova', cx, d, cz, yaw, (hx, f, hz))
    solids_to_objects()
    if exporta: export('DEADZONE/' + nome)


def assa(*kits):
    for k in kits: k.bake(34 if not k.name.startswith(('brilho', 'vidro')) else None)


def empilhadeira(k, x, z, yaw=0):
    with k.stand(x, z, yaw, 0.0, r=0.6):
        k.box((0, 0.62, -0.25), (1.15, 0.7, 1.7), 'MechaYellow', bevel=0.09, solid=True)
        k.box((0, 1.1, -0.85), (1.05, 0.34, 0.5), 'MechaYellow', bevel=0.09)
        k.box((0, 1.12, 0.0), (0.55, 0.12, 0.5), 'Black', bevel=0.03)
        k.box((0, 1.42, -0.28), (0.52, 0.55, 0.1), 'Black', (0, -8, 0), 0.03)
        for sx in (-1, 1):
            for zz in (-0.75, 0.5): k.tube((sx * 0.5, 0.95, zz), (sx * 0.44, 2.15, zz * 0.85), 0.035, None, 5, 'MetalDark')
            k.box((sx * 0.32, 1.25, 0.86), (0.1, 2.3, 0.1), 'MetalDark')
            k.box((sx * 0.3, 0.14, 1.45), (0.14, 0.05, 1.15), 'MetalPlateDark')
        k.box((0, 2.17, -0.1), (1.0, 0.05, 1.3), 'MetalDark', bevel=0.01)
        k.box((0, 0.45, 0.93), (0.9, 0.6, 0.06), 'MetalPlateDark')
        for sx in (-1, 1):
            for zz, r in ((-0.7, 0.26), (0.55, 0.32)):
                with k.frame(sx * 0.52, r, zz, 90): wheel(k, r, 0.2)


def cama(k, x, z, yaw=0, y=0.0, cor='ClothBlue', hospital=False, vira=False):
    with k.frame(x, y + (0.42 if vira else 0), z, yaw, 0, 90 if vira else 0):
        alto = 0.62 if hospital else 0.4
        k.box((0, alto - 0.12, 0), (0.92, 0.1, 1.96), 'MetalPlate' if hospital else 'WoodDark', bevel=0.015)
        k.box((0, alto, 0), (0.86, 0.16, 1.88), 'ClothWhite', bevel=0.05)
        k.box((0, alto + 0.03, 0.3), (0.9, 0.17, 1.2), cor, bevel=0.05)
        k.box((0, alto + 0.13, -0.72), (0.6, 0.12, 0.34), 'ClothWhite', bevel=0.05)
        for s in (-1, 1):
            for zz in (-0.9, 0.9): k.box((s * 0.4, (alto - 0.15) / 2, zz), (0.06, alto - 0.15, 0.06), 'MetalDark' if hospital else 'WoodDark')
        k.box((0, alto + 0.12, -0.98), (0.92, 0.62 if hospital else 0.8, 0.05), 'MetalPlate' if hospital else 'WoodDark', bevel=0.02)
        if hospital:
            for s in (-1, 1): k.path([(s * 0.46, alto - 0.12, -0.34), (s * 0.46, alto + 0.22, -0.3), (s * 0.46, alto + 0.22, 0.5), (s * 0.46, alto - 0.12, 0.54)], 0.018, 5, 'MetalLight', smooth=False)
        if not vira: k.solid(k.m, [(sx * 0.46, h, zz) for sx in (-1, 1) for h in (0, alto + 0.1) for zz in (-0.98, 0.95)])


def soro(k, x, z, y=0.0):
    with k.frame(x, y, z):
        k.tube((0, 0.05, 0), (0, 1.75, 0), 0.016, None, 5, 'MetalLight')
        for i in range(4): k.tube((0, 0.06, 0), (math.cos(i * math.pi / 2) * 0.24, 0.02, math.sin(i * math.pi / 2) * 0.24), 0.016, None, 4, 'MetalDark')
        k.tube((-0.14, 1.74, 0), (0.14, 1.74, 0), 0.012, None, 4, 'MetalLight')
        k.box((0.13, 1.6, 0), (0.12, 0.22, 0.05), 'PlasterSky', bevel=0.015)


def sofa(k, x, z, yaw=0, y=0.0, cor='ClothGreen', w=1.9):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.2, 0), (w, 0.42, 0.82), cor, bevel=0.05)
        k.box((0, 0.62, -0.34), (w, 0.62, 0.2), cor, (0, -8, 0), 0.06)
        for s in (-1, 1): k.box((s * (w / 2 - 0.09), 0.46, 0), (0.18, 0.34, 0.82), cor, bevel=0.05)
        for i in range(2): k.box(((i - 0.5) * (w - 0.4) / 2, 0.45, 0.05), ((w - 0.42) / 2, 0.12, 0.62), escuro.get(cor, cor), bevel=0.04)
        k.solid(k.m, [(sx * w / 2, h, zz) for sx in (-1, 1) for h, zz in ((0, 0.42), (0, -0.42), (0.52, 0.4), (0.92, -0.42))])


def armario(k, x, z, yaw=0, y=0.0, w=1.2, h=2.0, d=0.55, cor='WoodDark', claro='WoodLight', aberto=False):
    with k.frame(x, y, z, yaw):
        if aberto:
            for lo, hi in (((-w / 2, 0, -d / 2), (-w / 2 + 0.04, h, d / 2)), ((w / 2 - 0.04, 0, -d / 2), (w / 2, h, d / 2)), ((-w / 2, h - 0.04, -d / 2), (w / 2, h, d / 2)), ((-w / 2 + 0.04, 0, -d / 2), (w / 2 - 0.04, h - 0.04, -d / 2 + 0.03)), ((-w / 2 + 0.04, 0.05, -d / 2 + 0.03), (w / 2 - 0.04, 0.1, d / 2)), ((-w / 2 + 0.04, h * 0.6, -d / 2 + 0.03), (w / 2 - 0.04, h * 0.6 + 0.03, d / 2))): bloco(k, lo, hi, cor, solido=False)
            for s in (-1, 1):
                with k.frame(s * w / 2, 0.06, d / 2, s * 112): bloco(k, (min(0, -s * w * 0.48), 0, -0.02), (max(0, -s * w * 0.48), h - 0.12, 0.02), claro, solido=False)
        else:
            k.box((0, h / 2, 0), (w, h, d), cor, bevel=0.015)
            for s in (-1, 1):
                k.box((s * w * 0.245, h / 2, d / 2 + 0.006), (w * 0.46, h - 0.14, 0.025), claro, bevel=0.008)
                k.box((s * 0.05, h * 0.5, d / 2 + 0.03), (0.025, 0.16, 0.025), 'Brass')
        k.solid(k.m, [(sx * w / 2, yy, sz * d / 2) for sx in (-1, 1) for yy in (0, h) for sz in (-1, 1)])


def pia(k, x, z, yaw=0, y=0.0, w=1.8, cor='PlasterMint', topo='Marble', cuba=True, d=0.6):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.42, 0), (w, 0.84, d), cor, bevel=0.012)
        k.box((0, 0.87, 0.01), (w + 0.04, 0.06, d + 0.05), topo, bevel=0.012)
        n = max(1, round(w / 0.55))
        for i in range(n):
            u = -w / 2 + (i + 0.5) * w / n
            k.box((u, 0.44, d / 2 + 0.004), (w / n - 0.06, 0.66, 0.02), 'PlasterWhite', bevel=0.006)
            k.box((u + w / n * 0.34, 0.6, d / 2 + 0.025), (0.02, 0.12, 0.02), 'MetalLight')
        if cuba:
            k.box((w * 0.18, 0.905, 0), (0.5, 0.012, 0.38), 'MetalPlateDark')
            k.path([(w * 0.18, 0.9, -0.22), (w * 0.18, 1.18, -0.22), (w * 0.18, 1.2, -0.08), (w * 0.18, 1.12, -0.05)], 0.018, 5, 'MetalLight')
        k.solid(k.m, [(sx * w / 2, yy, sz * d / 2) for sx in (-1, 1) for yy in (0, 0.9) for sz in (-1, 1)])


def fogao(k, x, z, yaw=0, y=0.0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.44, 0), (0.6, 0.88, 0.6), 'LabWhite', bevel=0.02, solid=True)
        k.box((0, 0.42, 0.305), (0.46, 0.42, 0.02), 'Black', bevel=0.02)
        k.tube((-0.22, 0.7, 0.34), (0.22, 0.7, 0.34), 0.014, None, 5, 'MetalLight')
        for sx in (-0.15, 0.15):
            for sz in (-0.13, 0.13): k.tube((sx, 0.88, sz), (sx, 0.905, sz), 0.09, None, 9, 'MetalDark')


def geladeira(k, x, z, yaw=0, y=0.0, cor='PlasterCream', tomba=False):
    with k.frame(x, y + (0.34 if tomba else 0), z, yaw, -90 if tomba else 0):
        k.box((0, 0.85, 0), (0.68, 1.7, 0.64), cor, bevel=0.05, solid=True)
        k.box((0, 1.22, 0.325), (0.64, 0.015, 0.015), 'MetalDark')
        for yy, hh in ((1.42, 0.2), (0.86, 0.34)): k.box((-0.26, yy, 0.345), (0.03, hh, 0.04), 'MetalLight', bevel=0.008)


def vaso(k, x, z, yaw=0, y=0.0):
    with k.frame(x, y, z, yaw):
        k.tube((0, 0, 0.05), (0, 0.32, 0.05), 0.13, 0.19, 10, 'EyeWhite')
        k.tube((0, 0.32, 0.05), (0, 0.38, 0.05), 0.22, None, 12, 'EyeWhite')
        k.box((0, 0.55, -0.2), (0.4, 0.42, 0.18), 'EyeWhite', bevel=0.03)
        k.solid(k.m, [(sx * 0.2, h, zz) for sx in (-1, 1) for h in (0, 0.5) for zz in (-0.28, 0.25)])


def carteira(k, x, z, yaw=0, y=0.0, fallen=False):
    with k.frame(x, y + (0.3 if fallen else 0), z, yaw, 0, 86 if fallen else 0):
        k.box((0, 0.7, 0.12), (0.62, 0.035, 0.44), 'WoodLight', (0, 6, 0), 0.008)
        for s in (-1, 1): k.path([(s * 0.27, 0.0, 0.3), (s * 0.27, 0.68, 0.24), (s * 0.27, 0.68, -0.05)], 0.015, 4, 'MetalDark', smooth=False)
        k.box((0, 0.42, -0.48), (0.4, 0.03, 0.38), 'WoodLight', bevel=0.008)
        k.box((0, 0.75, -0.68), (0.4, 0.24, 0.025), 'WoodLight', (0, -8, 0), 0.008)
        for s in (-1, 1): k.path([(s * 0.18, 0.0, -0.32), (s * 0.18, 0.41, -0.34), (s * 0.18, 0.41, -0.64), (s * 0.18, 0.86, -0.7)], 0.014, 4, 'MetalDark', smooth=False)


def lousa(k, x, z, yaw=0, y=0.0, w=3.0):
    with k.frame(x, y, z, yaw):
        k.box((0, 1.6, 0.03), (w, 1.2, 0.05), 'WoodDark', bevel=0.01)
        k.box((0, 1.6, 0.06), (w - 0.14, 1.06, 0.012), 'PaintGreen')
        k.box((0, 0.98, 0.09), (w, 0.04, 0.12), 'WoodLight')
        for i in range(4): k.box((-w * 0.3 + i * 0.22, 1.86 - i * 0.12, 0.068), (0.7 - 0.12 * (i % 3), 0.025, 0.003), 'Paper')


def corpo_saco(k, x, z, yaw=0, y=0.0, cor='Black'):
    with k.frame(x, y, z, yaw):
        k.blob((0, 0.12, 0), (0.26, 0.15, 0.92), cor, 1, 0.06, int(abs(x * 7 + z * 13)) + 1, True, False, 0.6, -0.12)
        k.box((0, 0.262, 0), (0.03, 0.02, 1.5), 'MetalLight')


def paletes(k, x, z, yaw=0, y=0.0, n=3, seed=1):
    rng = random.Random(seed)
    for i in range(n):
        with k.frame(x, y + i * 0.15, z, yaw + rng.uniform(-7, 7)):
            for q in range(5): k.box((-0.5 + q * 0.25, 0.13, 0), (0.18, 0.025, 1.1), 'PlankLight' if (q + i) % 3 else 'PlankDark')
            for zz in (-0.48, 0, 0.48): k.box((0, 0.06, zz), (1.18, 0.11, 0.09), 'PlankDark')
    with k.frame(x, y, z, yaw): k.solid(k.m, [(sx * 0.6, h, sz * 0.56) for sx in (-1, 1) for h in (0, n * 0.15) for sz in (-1, 1)])


def caixote(k, x, z, yaw=0, y=0.0, s=0.9, cor='PlankLight'):
    with k.frame(x, y, z, yaw):
        k.box((0, s / 2, 0), (s, s, s), cor, solid=True)
        e = 0.09
        for a in (-1, 1):
            for b in (-1, 1):
                k.box((a * (s / 2 - e / 2 + 0.012), s / 2, b * (s / 2 - e / 2 + 0.012)), (e, s + 0.02, e), 'WoodDark')
                k.box((0, s / 2 + a * (s / 2 - e / 2 + 0.012), b * (s / 2 - e / 2 + 0.013)), (s - e, e, e), 'WoodDark')
                k.box((b * (s / 2 - e / 2 + 0.013), s / 2 + a * (s / 2 - e / 2 + 0.012), 0), (e, e, s - e), 'WoodDark')


def lona_chao(k, x, z, yaw=0, w=2.4, d=1.6, y=None, cor='Tarp'):
    chao = grid_ground(x, z) if y is None else y
    with k.frame(x, chao, z, yaw):
        n = 5
        rows = [[(-w / 2 + w * i / n, -0.04 if i in (0, n) or j in (0, 4) else 0.05 + 0.12 * abs(noise.noise(Vector((i * 0.9 + x, j * 0.8 + z, 0)))), -d / 2 + d * j / 4) for i in range(n + 1)] for j in range(5)]
        for j in range(4):
            for i in range(n): k.face([rows[j][i], rows[j + 1][i], rows[j + 1][i + 1], rows[j][i + 1]], cor, True, True)


def papeis(k, x, z, r=1.5, n=9, y=0.0, seed=1):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        with k.frame(x + math.cos(a) * d, y + 0.012 + i * 0.0015, z + math.sin(a) * d, rng.random() * 360): k.face([(-0.1, 0, -0.14), (-0.1, 0, 0.14), (0.1, 0, 0.14), (0.1, 0, -0.14)], 'Paper' if i % 4 else 'EyeWhite')


def capim(k, x, z, n=5, seed=1, cor=None, y=None):
    rng = random.Random(seed)
    base_y = grid_ground(x, z) if y is None else y
    for q in range(n):
        b = math.tau * q / n + rng.random()
        h = rng.uniform(0.3, 0.7)
        k.face([(x + math.cos(b) * 0.05 - 0.035, base_y - 0.03, z + math.sin(b) * 0.05), (x + math.cos(b) * 0.05 + 0.035, base_y - 0.03, z + math.sin(b) * 0.05), (x + math.cos(b) * 0.36, base_y + h, z + math.sin(b) * 0.36)], cor or rng.choice(('DryBush', 'HayDark', 'DeadWood')), False, True)


def letreiro(k, texto, x, y, z, yaw=0, h=0.4, cor='Black', fundo=None, thick=0.03):
    tracos = {
        'A': ((0, 0, 0.3, 1), (0.3, 1, 0.6, 0), (0.12, 0.38, 0.48, 0.38)), 'B': ((0, 0, 0, 1), (0, 1, 0.5, 0.95), (0.5, 0.95, 0.5, 0.52), (0.5, 0.52, 0, 0.52), (0.55, 0.5, 0.55, 0.05), (0.55, 0.05, 0, 0)), 'C': ((0.6, 1, 0, 1), (0, 1, 0, 0), (0, 0, 0.6, 0)),
        'D': ((0, 0, 0, 1), (0, 1, 0.42, 1), (0.42, 1, 0.6, 0.72), (0.6, 0.72, 0.6, 0.28), (0.6, 0.28, 0.42, 0), (0.42, 0, 0, 0)), 'E': ((0.6, 1, 0, 1), (0, 1, 0, 0), (0, 0, 0.6, 0), (0, 0.5, 0.45, 0.5)), 'G': ((0.6, 1, 0, 1), (0, 1, 0, 0), (0, 0, 0.6, 0), (0.6, 0, 0.6, 0.45), (0.6, 0.45, 0.35, 0.45)),
        'H': ((0, 0, 0, 1), (0.6, 0, 0.6, 1), (0, 0.5, 0.6, 0.5)), 'I': ((0.1, 0, 0.1, 1),), 'L': ((0, 1, 0, 0), (0, 0, 0.55, 0)), 'M': ((0, 0, 0, 1), (0, 1, 0.3, 0.45), (0.3, 0.45, 0.6, 1), (0.6, 1, 0.6, 0)), 'N': ((0, 0, 0, 1), (0, 1, 0.6, 0), (0.6, 0, 0.6, 1)),
        'O': ((0, 0, 0, 1), (0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0)), 'P': ((0, 0, 0, 1), (0, 1, 0.58, 1), (0.58, 1, 0.58, 0.48), (0.58, 0.48, 0, 0.48)), 'R': ((0, 0, 0, 1), (0, 1, 0.58, 1), (0.58, 1, 0.58, 0.5), (0.58, 0.5, 0, 0.5), (0.25, 0.5, 0.6, 0)), 'S': ((0.6, 1, 0, 1), (0, 1, 0, 0.52), (0, 0.52, 0.6, 0.52), (0.6, 0.52, 0.6, 0), (0.6, 0, 0, 0)),
        'T': ((0.3, 0, 0.3, 1), (0, 1, 0.6, 1)), 'U': ((0, 1, 0, 0), (0, 0, 0.6, 0), (0.6, 0, 0.6, 1)), 'V': ((0, 1, 0.3, 0), (0.3, 0, 0.6, 1)), 'X': ((0, 0, 0.6, 1), (0, 1, 0.6, 0)), 'Q': ((0, 0, 0, 1), (0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0), (0.35, 0.3, 0.7, -0.12)), 'F': ((0, 0, 0, 1), (0, 1, 0.6, 1), (0, 0.52, 0.45, 0.52)),
        'Z': ((0, 1, 0.6, 1), (0.6, 1, 0, 0), (0, 0, 0.6, 0)), 'J': ((0.6, 1, 0.6, 0), (0.6, 0, 0, 0), (0, 0, 0, 0.3)), 'K': ((0, 0, 0, 1), (0, 0.45, 0.6, 1), (0.15, 0.55, 0.6, 0)), 'Y': ((0, 1, 0.3, 0.5), (0.6, 1, 0.3, 0.5), (0.3, 0.5, 0.3, 0)), '0': ((0, 0, 0, 1), (0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0)), '4': ((0, 1, 0, 0.45), (0, 0.45, 0.6, 0.45), (0.6, 1, 0.6, 0)), '6': ((0.6, 1, 0, 1), (0, 1, 0, 0), (0, 0, 0.6, 0), (0.6, 0, 0.6, 0.5), (0.6, 0.5, 0, 0.5)), '8': ((0, 0, 0, 1), (0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0), (0, 0.5, 0.6, 0.5)),
        '1': ((0.05, 0.8, 0.3, 1), (0.3, 1, 0.3, 0)), '2': ((0, 1, 0.6, 1), (0.6, 1, 0.6, 0.52), (0.6, 0.52, 0, 0.48), (0, 0.48, 0, 0), (0, 0, 0.6, 0)), '3': ((0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0), (0.12, 0.5, 0.6, 0.5)), '5': ((0.6, 1, 0, 1), (0, 1, 0, 0.52), (0, 0.52, 0.6, 0.52), (0.6, 0.52, 0.6, 0), (0.6, 0, 0, 0)), '7': ((0, 1, 0.6, 1), (0.6, 1, 0.2, 0)), '9': ((0.6, 0.5, 0, 0.5), (0, 0.5, 0, 1), (0, 1, 0.6, 1), (0.6, 1, 0.6, 0), (0.6, 0, 0, 0)), '-': ((0.05, 0.5, 0.5, 0.5),)}
    total = sum(0.42 if c == ' ' else 0.36 if c == 'I' else 0.86 for c in texto) * h - 0.26 * h
    acentos = {'É': ('E', ((0.2, 1.12, 0.42, 1.3),)), 'Ú': ('U', ((0.2, 1.12, 0.42, 1.3),)), 'Ó': ('O', ((0.2, 1.12, 0.42, 1.3),)), 'Á': ('A', ((0.2, 1.12, 0.42, 1.3),)), 'Í': ('I', ((0.05, 1.12, 0.25, 1.3),)), 'Ã': ('A', ((0.05, 1.14, 0.28, 1.24), (0.28, 1.24, 0.52, 1.16))), 'Ç': ('C', ((0.34, -0.08, 0.3, -0.26),)), 'Ê': ('E', ((0.08, 1.12, 0.3, 1.28), (0.3, 1.28, 0.52, 1.12)))}
    for c, (letra, marca) in acentos.items(): tracos[c] = tracos[letra] + marca
    with k.frame(x, y, z, yaw):
        if fundo: k.box((0, h / 2, -0.03), (total + h * 0.8, h * 1.8, 0.05), fundo, bevel=0.012)
        u = -total / 2
        for c in texto:
            for x0, y0, x1, y1 in tracos.get(c, ()):
                dx, dy = (x1 - x0) * h, (y1 - y0) * h
                k.box((-u - (x0 + x1) / 2 * h, (y0 + y1) / 2 * h, thick / 2), (math.hypot(dx, dy) + 0.13 * h, 0.13 * h, thick), cor, (0, 0, -math.degrees(math.atan2(dy, dx))))
            u += (0.42 if c == ' ' else 0.36 if c == 'I' else 0.86) * h


def poste(k, g, x, z, yaw=0, h=5.2, aceso=False, lean=0, color='Flash'):
    with k.stand(x, z, yaw, 0.2, 0, lean):
        k.tube((0, 0, 0), (0, h, 0), 0.09, 0.055, 7, 'MetalPlateDark')
        k.path([(0, h - 0.05, 0), (0, h + 0.2, 0.35), (0, h + 0.22, 1.1)], 0.045, 6, 'MetalPlateDark')
        k.box((0, h + 0.2, 1.3), (0.24, 0.12, 0.55), 'MetalDark', bevel=0.03)
        alvo = g if aceso else k
        alvo.push(k.m)
        alvo.box((0, h + 0.13, 1.32), (0.17, 0.03, 0.42), color if aceso else 'Glass')
        alvo.stack.pop()
        k.solid(k.m, [(sx * 0.1, yy, sz * 0.1) for sx in (-1, 1) for yy in (0, 3) for sz in (-1, 1)])
        if aceso:
            q = k.m @ Vector((0, h - 0.1, 1.3))
            spot('luz', q.x, q.y, q.z, 74, (14, 2.6, 2.0), color)


def fotos(nome, vistas, sol=2.6, forca=0.7, cor=(0.42, 0.46, 0.4), size=(960, 560)):
    n = {'ilha': (0.42, 0.38, 0.27), 'tundra': (0.62, 0.63, 0.65), 'deserto': (0.56, 0.46, 0.33)}[base.theme[0]]
    guarda = base.reliefs[base.theme[0]]
    base.reliefs[base.theme[0]] = buraco
    show_ground(lambda x, z: tuple(c * (0.9 + 0.2 * noise.noise(Vector((x * 0.2, z * 0.2, 0)))) for c in n))
    base.reliefs[base.theme[0]] = guarda
    studio(cor, forca, sol)
    for m in bpy.data.materials: m.use_backface_culling = True
    for tag, eye, look, lens, *lamps in vistas:
        made = []
        for p in lamps:
            data = bpy.data.lights.new('p', 'POINT')
            data.energy, data.shadow_soft_size = 160, 0.4
            o = bpy.data.objects.new('p', data)
            o.location = flip @ Vector(p)
            bpy.context.scene.collection.objects.link(o)
            made.append(o)
        photo(nome + '_' + tag, eye, look, lens, size)
        for o in made: bpy.data.objects.remove(o, do_unlink=True)
