from ZONAS_kit import *
from mathutils.geometry import tessellate_polygon
import json

salas, ligacoes, kits, prontas = {}, [], {}, []
casco = 0.2
reforco = [1.55]
ensolaradas = {'recepcao', 'atrio', 'hangar', 'portal', 'refeitorio', 'escada_carga'}
estilos = {}


def kit(tipo, grupo):
    chave = tipo + ';' + grupo
    if chave not in kits: kits[chave] = Kit(chave)
    return kits[chave]


def limpa():
    salas.clear(), ligacoes.clear(), kits.clear(), prontas.clear()


def estilo(nome, **dados):
    estilos[nome] = dados
    return dados


def ret(x0, x1, z0, z1): return [(x0, z0), (x1, z0), (x1, z1), (x0, z1)]


def oitavado(x0, x1, z0, z1, c): return [(x0 + c, z0), (x1 - c, z0), (x1, z0 + c), (x1, z1 - c), (x1 - c, z1), (x0 + c, z1), (x0, z1 - c), (x0, z0 + c)]


def dentro(pts, x, z):
    ok = False
    for i in range(len(pts)):
        (x0, z0), (x1, z1) = pts[i], pts[i - 1]
        if (z0 > z) != (z1 > z) and x < (x1 - x0) * (z - z0) / (z1 - z0) + x0: ok = not ok
    return ok


def area(pts): return abs(sum(pts[i - 1][0] * pts[i][1] - pts[i][0] * pts[i - 1][1] for i in range(len(pts)))) / 2


def recorta(pts, x0, x1, z0, z1):
    for eixo, limite, sinal in ((0, x0, 1), (0, x1, -1), (1, z0, 1), (1, z1, -1)):
        saida = []
        for i in range(len(pts)):
            a, b = pts[i - 1], pts[i]
            da, db = (a[eixo] - limite) * sinal, (b[eixo] - limite) * sinal
            if da >= 0: saida.append(a)
            if (da > 1e-9 and db < -1e-9) or (da < -1e-9 and db > 1e-9):
                t = da / (da - db)
                saida.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
        pts = saida
        if len(pts) < 3: return []
    limpo = []
    for p in pts:
        if not limpo or math.hypot(p[0] - limpo[-1][0], p[1] - limpo[-1][1]) > 1e-4: limpo.append(p)
    if len(limpo) > 1 and math.hypot(limpo[0][0] - limpo[-1][0], limpo[0][1] - limpo[-1][1]) < 1e-4: limpo.pop()
    return limpo if len(limpo) >= 3 else []


def plana(k, pontos, cor, normal, lisa=False):
    vs = [k.vert(p) for p in pontos]
    try: f = k.bm.faces.new(vs)
    except ValueError: return None
    f.material_index = k.slot(cor)
    f.smooth = lisa
    f.normal_update()
    if f.normal.dot(k.m.to_3x3() @ Vector(normal)) < 0: f.normal_flip()
    return f


class Sala:
    def __init__(self, nome, pontos, y, h, tipo, titulo='', externa=False, grupo=None, chao=True, teto=True, furos_chao=(), furos_teto=(), arestas=None, **cores):
        self.nome, self.y, self.h, self.titulo, self.externa = nome, y, h, titulo, externa
        area = sum(pontos[i - 1][0] * pontos[i][1] - pontos[i][0] * pontos[i - 1][1] for i in range(len(pontos)))
        self.pts = [tuple(p) for p in (pontos if area > 0 else pontos[::-1])]
        self.grupo = grupo or nome
        self.chao, self.teto, self.arestas = chao, teto, arestas
        self.furos_chao, self.furos_teto = list(furos_chao), list(furos_teto)
        self.cor = dict(estilos[tipo], **cores)
        self.tipo = tipo
        self.furos = [[] for _ in self.pts]
        salas[nome] = self

    @property
    def topo(self): return self.y + self.h

    @property
    def caixa(self): return min(p[0] for p in self.pts), max(p[0] for p in self.pts), min(p[1] for p in self.pts), max(p[1] for p in self.pts)

    @property
    def centro(self):
        x0, x1, z0, z1 = self.caixa
        return (x0 + x1) / 2, (z0 + z1) / 2

    def aresta(self, i):
        a, b = self.pts[i], self.pts[(i + 1) % len(self.pts)]
        a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
        d = b - a
        comp = d.length
        d.normalize()
        n = Vector((-d.z, 0, d.x))
        return a, d, comp, -n if self.externa else n

    def perto(self, x, z, folga=1.6):
        p = Vector((x, 0, z))
        achadas = []
        for i in range(len(self.pts)):
            if self.arestas is not None and i not in self.arestas: continue
            a, d, comp, n = self.aresta(i)
            u, longe = (p - a).dot(d), abs((p - a).dot(n))
            if -0.01 <= u <= comp + 0.01 and longe < folga: achadas.append((longe, i, u))
        return sorted(achadas)

    def recuo(self, dist):
        n = len(self.pts)
        saida = []
        for i in range(n):
            a, d0, _, n0 = self.aresta(i - 1)
            b, d1, _, n1 = self.aresta(i)
            s = n0 + n1
            saida.append(b + s * (dist / max(0.2, 1 + n0.dot(n1))))
        return saida


def faixas(sala):
    y, topo = sala.y, sala.topo
    linhas = [(min(topo, y + alto), cor) for alto, cor in sala.cor.get('faixas', ())]
    return linhas + [(topo + 0.01, sala.cor['parede'])]


def cortes(valores, lo, hi, minimo=0.004):
    saida = []
    for v in sorted(valores):
        if v < lo - 1e-6 or v > hi + 1e-6: continue
        if saida and v - saida[-1] < minimo: continue
        saida.append(v)
    return saida


def paredes(sala):
    k = kit('malha', sala.grupo)
    linhas = faixas(sala)
    y0, y1 = sala.y - 0.05, sala.topo + 0.03
    vs = {y0, y1} | {alto for alto, _ in linhas if alto < y1}
    for lista in sala.furos: vs |= {q for f in lista for q in (max(y0, f[2]), min(y1, f[3]))}
    vs = cortes(vs, y0, y1)
    painel = sala.cor.get('painel')
    for i in range(len(sala.pts)):
        if sala.arestas is not None and i not in sala.arestas: continue
        a, d, comp, n = sala.aresta(i)
        furos = sala.furos[i]
        us = {0.0, comp} | {q for f in furos for q in f[:2]}
        sulcos = []
        if painel and comp > painel * 1.3:
            passos = max(2, round(comp / painel))
            for q in range(1, passos):
                c = comp * q / passos
                if any(f[0] - 0.05 < c < f[1] + 0.05 for f in furos): continue
                sulcos.append((c - 0.014, c + 0.014))
                us |= {c - 0.014, c + 0.014}
        us = cortes(us, 0.0, comp)
        grade_ = {}

        def ponto(p, q):
            chave = (p, q)
            if chave not in grade_:
                u = us[p] + (-0.004 if p == 0 else 0.004 if p == len(us) - 1 else 0.0)
                grade_[chave] = k.vert((a.x + d.x * u, vs[q], a.z + d.z * u))
            return grade_[chave]
        for p in range(len(us) - 1):
            um = (us[p] + us[p + 1]) / 2
            sulco = any(lo < um < hi for lo, hi in sulcos)
            for q in range(len(vs) - 1):
                vm = (vs[q] + vs[q + 1]) / 2
                if any(f[0] < um < f[1] and f[2] < vm < f[3] for f in furos): continue
                cor = next((c for alto, c in linhas if vm < alto), sala.cor['parede'])
                f = k.bm.faces.new([ponto(p, q), ponto(p + 1, q), ponto(p + 1, q + 1), ponto(p, q + 1)])
                f.material_index = k.slot(sala.cor.get('sulco', 'ConcreteDark') if sulco else cor)
                f.normal_update()
                if f.normal.dot(k.m.to_3x3() @ n) < 0: f.normal_flip()
        solidos_parede(k, sala, a, d, comp, n, furos)


def solidos_parede(k, sala, a, d, comp, n, furos):
    lo, hi = sala.y - 0.25, sala.topo + 0.1
    esp = sala.cor.get('casco', casco)
    cuts = cortes({-esp * 0.98, comp + esp * 0.98} | {q for f in furos for q in f[:2]}, -9, comp + 9)

    def bloco_(u0, u1, y0, y1):
        if u1 - u0 < 0.03 or y1 - y0 < 0.03: return
        k.solid(k.m, [a + d * u + Vector((0, y, 0)) - n * r for u in (u0, u1) for y in (y0, y1) for r in (0.0, esp)])
    junto = None
    for u0, u1 in zip(cuts, cuts[1:]):
        m = (u0 + u1) / 2
        vazios = sorted((f[2], f[3]) for f in furos if f[0] < m < f[1])
        if not vazios:
            junto = (junto[0], u1) if junto else (u0, u1)
            continue
        if junto: bloco_(junto[0], junto[1], lo, hi)
        junto = None
        y = lo
        for q0, q1 in vazios:
            if q0 > y: bloco_(u0, u1, y, q0)
            y = max(y, q1)
        bloco_(u0, u1, y, hi)
    if junto: bloco_(junto[0], junto[1], lo, hi)


def tampas(sala, y, furos, cor, cima, ladrilho=None, junta=None, segunda=None, espessura=0.3, solido=True, ralos=()):
    k = kit('malha', sala.grupo)
    normal = (0, 1, 0) if cima else (0, -1, 0)
    irregular = [f for f in furos if hasattr(f[0], '__len__')]
    retos = [f for f in furos if not hasattr(f[0], '__len__')]
    x0, x1, z0, z1 = sala.caixa
    if irregular:
        laços = [[Vector((p[0], p[1], 0)) for p in sala.pts]] + [[Vector((p[0], p[1], 0)) for p in f] for f in irregular] + [[Vector((p[0], p[1], 0)) for p in ret(*f)] for f in retos]
        pontos = [p for l in laços for p in l]
        vs = [k.vert((p.x, y, p.y)) for p in pontos]
        for tri in tessellate_polygon(laços):
            try: f = k.bm.faces.new([vs[i] for i in tri])
            except ValueError: continue
            f.material_index = k.slot(cor)
            f.normal_update()
            if f.normal.dot(k.m.to_3x3() @ Vector(normal)) < 0: f.normal_flip()
            if solido: k.solid(k.m, [(pontos[i].x, yy, pontos[i].y) for i in tri for yy in (y, y - espessura if cima else y + espessura)])
        return
    xs, zs = {p[0] for p in sala.pts}, {p[1] for p in sala.pts}
    for f in retos: xs |= {f[0], f[1]}; zs |= {f[2], f[3]}
    if solido:
        cheios = [f for f in retos if f not in ralos]
        bx = cortes({p[0] for p in sala.pts} | {q for f in cheios for q in f[:2]}, x0, x1)
        bz = cortes({p[1] for p in sala.pts} | {q for f in cheios for q in f[2:4]}, z0, z1)
        for a, b in zip(bz, bz[1:]):
            junto = None
            for c, d in list(zip(bx, bx[1:])) + [(None, None)]:
                vazio = c is None or area(recorta(sala.pts, c, d, a, b)) < 0.005 or any(f[0] < (c + d) / 2 < f[1] and f[2] < (a + b) / 2 < f[3] for f in cheios)
                if not vazio:
                    junto = (junto[0], d) if junto else (c, d)
                    if d != bx[-1]: continue
                if junto:
                    p = recorta(sala.pts, junto[0], junto[1], a, b)
                    if p:
                        k.solid(k.m, [(q[0], yy, q[1]) for q in p for yy in (y, y - espessura if cima else y + espessura)])
                    junto = None
    if ladrilho:
        for eixo, lo, hi in ((xs, x0, x1), (zs, z0, z1)):
            n = max(1, round((hi - lo) / ladrilho))
            for i in range(1, n):
                c = lo + (hi - lo) * i / n
                eixo |= {c - 0.012, c + 0.012} if junta else {c}
        fx = [x0 + (x1 - x0) * i / max(1, round((x1 - x0) / ladrilho)) for i in range(1, max(1, round((x1 - x0) / ladrilho)))]
        fz = [z0 + (z1 - z0) * i / max(1, round((z1 - z0) / ladrilho)) for i in range(1, max(1, round((z1 - z0) / ladrilho)))]
    bx, bz = cortes(xs, x0, x1), cortes(zs, z0, z1)
    malha = {}

    def ponto(x, z):
        chave = (round(x, 4), round(z, 4))
        if chave not in malha: malha[chave] = k.vert((x, y, z))
        return malha[chave]
    for i, (c, d) in enumerate(zip(bx, bx[1:])):
        for j, (a, b) in enumerate(zip(bz, bz[1:])):
            mx, mz = (c + d) / 2, (a + b) / 2
            if any(f[0] < mx < f[1] and f[2] < mz < f[3] for f in retos): continue
            p = recorta(sala.pts, c, d, a, b)
            if not p: continue
            tom = cor
            if ladrilho:
                if junta and (any(abs(mx - q) < 0.012 for q in fx) or any(abs(mz - q) < 0.012 for q in fz)): tom = junta
                elif segunda and (sum(mx > q for q in fx) + sum(mz > q for q in fz)) % 2: tom = segunda
            try: f = k.bm.faces.new([ponto(*q) for q in p])
            except ValueError: continue
            f.material_index = k.slot(tom)
            f.normal_update()
            if f.normal.dot(k.m.to_3x3() @ Vector(normal)) < 0: f.normal_flip()


def aro(k, pontos, y0, y1, cor, para_dentro=True, sem=()):
    pts = [tuple(p) for p in (pontos if hasattr(pontos[0], '__len__') else ret(*pontos))]
    cx, cz = sum(p[0] for p in pts) / len(pts), sum(p[1] for p in pts) / len(pts)
    for i in range(len(pts)):
        if i in sem: continue
        a, b = pts[i - 1], pts[i]
        n = Vector((b[1] - a[1], 0, a[0] - b[0]))
        if n.dot(Vector((cx - (a[0] + b[0]) / 2, 0, cz - (a[1] + b[1]) / 2))) < 0: n = -n
        plana(k, [(a[0], y0, a[1]), (b[0], y0, b[1]), (b[0], y1, b[1]), (a[0], y1, a[1])], cor, n if para_dentro else -n)


def friso(sala, y0, y1, prof, cor, ombreira=0.09, pula=(), k=None, solido=False, so=None):
    k = k or kit('malha', sala.grupo)
    dentro_ = sala.recuo(prof)
    n_ = len(sala.pts)
    for i in range(n_):
        if i in pula or (so is not None and i not in so): continue
        a, d, comp, n = sala.aresta(i)
        trechos, u = [], 0.0
        for f in sorted(f for f in sala.furos[i] if f[2] < y1 + 0.02 and f[3] > y0 - 0.02):
            borda = f[4] if len(f) > 4 else ombreira
            if f[0] - borda > u: trechos.append((u, f[0] - borda))
            u = max(u, f[1] + borda)
        if comp > u: trechos.append((u, comp))
        for u0, u1 in trechos:
            if u1 - u0 < 0.05: continue
            fora0, fora1 = a + d * u0, a + d * u1
            canto0, canto1 = u0 == 0.0 and (i - 1) % n_ not in pula and so is None, u1 == comp and (i + 1) % n_ not in pula and so is None
            den0 = dentro_[i] if canto0 else fora0 + n * prof
            den1 = dentro_[(i + 1) % n_] if canto1 else fora1 + n * prof
            p = lambda v, y: (v.x, y, v.z)
            plana(k, [p(den0, y0), p(den1, y0), p(den1, y1), p(den0, y1)], cor, n)
            plana(k, [p(fora0, y1), p(fora1, y1), p(den1, y1), p(den0, y1)], cor, (0, 1, 0))
            if y0 > sala.y + 0.02: plana(k, [p(fora0, y0), p(fora1, y0), p(den1, y0), p(den0, y0)], cor, (0, -1, 0))
            if not canto0: plana(k, [p(fora0, y0), p(den0, y0), p(den0, y1), p(fora0, y1)], cor, -d)
            if not canto1: plana(k, [p(fora1, y0), p(den1, y0), p(den1, y1), p(fora1, y1)], cor, d)
            if solido: k.solid(k.m, [p(v, y) for v in (fora0, fora1, den0, den1) for y in (y0, y1)])


class Vao:
    pass


def abre(a, b, x, z, w=1.4, h=2.3, y=None, y0=None, tipo='porta', moldura=None, folga=1.6, **mais):
    a, b = salas[a], salas[b]
    base = y if y is not None else max(a.y, b.y)
    lo = base if y0 is None else y0
    melhor = None
    for la, ia, ua in a.perto(x, z, folga):
        da, na = a.aresta(ia)[1], a.aresta(ia)[3]
        for lb, ib, ub in b.perto(x, z, folga):
            nb = b.aresta(ib)[3]
            if na.dot(nb) > -0.98: continue
            custo = la + lb
            if melhor is None or custo < melhor[0]: melhor = (custo, ia, ua, ib, ub)
    if melhor is None: raise ValueError('sem parede entre %s e %s em %.1f %.1f' % (a.nome, b.nome, x, z))
    _, ia, ua, ib, ub = melhor
    pa, da, ca, na = a.aresta(ia)
    pb, db, cb, nb = b.aresta(ib)
    ua = min(max(ua, w / 2 + 0.1), ca - w / 2 - 0.1) if ca > w + 0.2 else ca / 2
    meio_a = pa + da * ua
    ub = (meio_a - pb).dot(db)
    if ub - w / 2 < -0.001 or ub + w / 2 > cb + 0.001: raise ValueError('vao fora da parede: %s %s em %.1f %.1f (%.2f de %.2f)' % (a.nome, b.nome, x, z, ub, cb))
    meio_b = pb + db * ub
    sobra = (0.74,) if tipo == 'nada' else ()
    a.furos[ia].append((ua - w / 2, ua + w / 2, lo - (0.06 if lo <= a.y + 0.01 else 0), lo + h) + sobra)
    b.furos[ib].append((ub - w / 2, ub + w / 2, lo - (0.06 if lo <= b.y + 0.01 else 0), lo + h) + sobra)
    v = Vao()
    v.a, v.b, v.w, v.h, v.y, v.tipo, v.mais = a, b, w, h, lo, tipo, mais
    v.centro = (meio_a + meio_b) / 2
    v.prof = (meio_a - meio_b).length
    v.n = na
    v.yaw = math.degrees(math.atan2(na.x, na.z))
    v.moldura = moldura or a.cor.get('moldura', 'MetalPlateDark')
    v.chao = abs(lo - a.y) < 0.02 or abs(lo - b.y) < 0.02
    ligacoes.append(v)
    return v


def porta(a, b, x, z, w=1.4, h=2.3, **mais): return abre(a, b, x, z, w, h, **mais)


def janela(a, b, x, z, w, y0, y1, nx=None, ny=1, quebra=0.0, **mais): return abre(a, b, x, z, w, y1 - y0, y0=y0, tipo='janela', nx=nx or max(1, round(w / 1.3)), ny=ny, quebra=quebra, **mais)


def molduras():
    for i, v in enumerate(ligacoes):
        if v.tipo == 'nada': continue
        k = kit('malha', v.a.grupo)
        e, prof = v.mais.get('largura', 0.11), v.prof / 2 + 0.045
        with k.frame(v.centro.x, 0, v.centro.z, v.yaw):
            w, lo, hi = v.w / 2, v.y, v.y + v.h
            cor = v.moldura
            baixo = lo - 0.04 if v.chao else lo + 0.02
            peca = lambda x0, x1, y0, y1, p=prof, c=cor, b=0.014: k.box(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, p * 2), c, bevel=b)
            for s in (-1, 1): peca(min(s * (w - 0.025), s * (w + e)), max(s * (w - 0.025), s * (w + e)), baixo, hi - 0.025)
            peca(-w - e, w + e, hi - 0.025, hi + e)
            if v.tipo == 'janela': peca(-w - e - 0.03, w + e + 0.03, lo - e, lo + 0.02, prof + 0.04)
            else: k.box((0, lo - 0.012, 0), (v.w - 0.05, 0.05, prof * 2 + 0.03), v.mais.get('soleira', 'MetalPlateDark'), bevel=0.008)
            if v.tipo == 'folha':
                for s in (-1, 1): k.box((s * (w - 0.045), (baixo + hi - 0.025) / 2, -0.022), (0.04, hi - 0.025 - baixo, 0.03), cor)
                k.box((0, hi - 0.045, -0.022), (v.w - 0.05, 0.04, 0.03), cor)
            if v.prof > 0.45 or v.tipo != 'janela':
                k.solid(k.m, [(sx * (w + 0.1), yy, sz * (v.prof / 2 + 0.1)) for sx in (-1, 1) for yy in (lo - 0.3, lo) for sz in (-1, 1)])
            if v.prof > 0.45:
                for s in (-1, 1): k.solid(k.m, [(s * q, yy, sz * v.prof / 2) for q in (w, w + 0.2) for yy in (lo - 0.2, hi + 0.2) for sz in (-1, 1)])
                k.solid(k.m, [(sx * w, yy, sz * v.prof / 2) for sx in (-1, 1) for yy in (hi, hi + 0.2) for sz in (-1, 1)])
            if v.tipo == 'janela': vidraca(k, kit('vidro', v.a.grupo), v, i)


def vidraca(k, vidro, v, seed):
    rng = random.Random(seed * 7 + 3)
    w, lo, hi = v.w / 2 - 0.025, v.y + 0.02, v.y + v.h - 0.025
    nx, ny = v.mais['nx'], v.mais['ny']
    fio = v.mais.get('montante', 0.05)
    for q in range(1, nx): k.box((-w + 2 * w * q / nx, (lo + hi) / 2, 0), (fio, hi - lo, 0.09), v.moldura, bevel=0.01)
    for q in range(1, ny):
        for p in range(nx):
            x0, x1 = -w + 2 * w * p / nx + (fio / 2 if p else 0), -w + 2 * w * (p + 1) / nx - (fio / 2 if p < nx - 1 else 0)
            k.box(((x0 + x1) / 2, lo + (hi - lo) * q / ny, 0), (x1 - x0, fio, 0.08), v.moldura, bevel=0.01)
    fura = v.mais.get('passa', ())
    vidro.push(k.m)
    for p in range(nx):
        for q in range(ny):
            x0, x1 = -w + 2 * w * p / nx + (fio / 2 if p else 0), -w + 2 * w * (p + 1) / nx - (fio / 2 if p < nx - 1 else 0)
            y0, y1 = lo + (hi - lo) * q / ny + (fio / 2 if q else 0), lo + (hi - lo) * (q + 1) / ny - (fio / 2 if q < ny - 1 else 0)
            if p in fura or rng.random() < v.mais['quebra']:
                cacos(vidro, x0, x1, y0, y1, rng)
                continue
            vidro.box(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, 0.018), 'Glass')
    vidro.stack.pop()
    if not fura: k.solid(k.m, [(sx * w, yy, sz * 0.05) for sx in (-1, 1) for yy in (lo, hi) for sz in (-1, 1)])
    else:
        for p in range(nx):
            if p in fura: continue
            k.solid(k.m, [(-w + 2 * w * (p + sx) / nx, yy, sz * 0.05) for sx in (0, 1) for yy in (lo, hi) for sz in (-1, 1)])


def cacos(vidro, x0, x1, y0, y1, rng, esp=0.012):
    W, H = x1 - x0, y1 - y0
    for lado in range(4):
        n = 2 if lado in (0, 2) else 1
        for i in range(n):
            if rng.random() < 0.2: continue
            t0, t1 = i / n, (i + 1) / n
            ponta = rng.uniform(t0 + 0.15 / n, t1 - 0.15 / n)
            fundo = rng.uniform(0.12, 0.42) * (H if lado in (0, 2) else W)
            if lado == 0: tri = [(x0 + W * t0, y0), (x0 + W * t1, y0), (x0 + W * ponta, y0 + fundo)]
            elif lado == 2: tri = [(x0 + W * t0, y1), (x0 + W * t1, y1), (x0 + W * ponta, y1 - fundo * 0.6)]
            elif lado == 1: tri = [(x1, y0 + H * 0.1), (x1, y0 + H * 0.8), (x1 - fundo * 0.6, y0 + H * ponta)]
            else: tri = [(x0, y0 + H * 0.2), (x0, y0 + H * 0.9), (x0 + fundo * 0.6, y0 + H * ponta)]
            vidro.hull([(p[0], p[1], z) for p in tri for z in (-esp / 2, esp / 2)], 'Glass')


def fura(nome, x, z, w, y0, y1):
    s = salas[nome]
    _, i, u = s.perto(x, z, 0.8)[0]
    s.furos[i].append((u - w / 2, u + w / 2, y0, y1))


def ergue(nome):
    s = salas[nome]
    if nome in prontas: return s
    prontas.append(nome)
    c = s.cor
    paredes(s)
    if s.chao: tampas(s, s.y, s.furos_chao, c['piso'], True, c.get('ladrilho'), c.get('junta'), c.get('piso2'))
    if s.teto: tampas(s, s.topo, s.furos_teto, c['teto'], False, c.get('forro'), c.get('forro_junta'), None, 0.25, c.get('teto_casco', True), getattr(s, 'bolsos', ()))
    if c.get('rodape') and not s.externa: friso(s, s.y - 0.01, s.y + 0.13, 0.022, c['rodape'])
    if c.get('cornija') and not s.externa: friso(s, s.topo - 0.12, s.topo + 0.02, 0.06, c['cornija'])
    if c.get('barra') and not s.externa: friso(s, s.y + c['barra'][0], s.y + c['barra'][1], 0.034, c['barra'][2])
    return s


def predio(nome, sala, alto, cor, margem=0.4, base=-0.8, telhado='ConcreteDark', borda=0.55, faixas=(), grupo='casca', furos_teto=(), arestas=None):
    s = salas[sala] if isinstance(sala, str) else sala
    x0, x1, z0, z1 = s.caixa if hasattr(s, 'caixa') else s
    x0, x1, z0, z1 = x0 - margem, x1 + margem, z0 - margem, z1 + margem
    estilos['_' + nome] = dict(piso='Concrete', teto='Concrete', parede=cor, faixas=[(q - base, c) for q, c in faixas], moldura='MetalPlateDark')
    f = Sala(nome, ret(x0, x1, z0, z1), base, alto - base, '_' + nome, externa=True, grupo=grupo or nome, chao=False, teto=False, arestas=arestas)
    f.telhado, f.borda, f.limites, f.vaos_teto = telhado, borda, (x0, x1, z0, z1), list(furos_teto)
    return f


def cobre(nome, pingadeira='ConcreteDark'):
    s = salas[nome]
    ergue(nome)
    k = kit('malha', s.grupo)
    x0, x1, z0, z1 = s.limites
    alto, b, e = s.topo, s.borda, 0.3
    laje_y = alto - b
    if b > 0.05:
        with k.frame(0, 0, 0):
            fora, den = ret(x0 - 0.06, x1 + 0.06, z0 - 0.06, z1 + 0.06), ret(x0 + e, x1 - e, z0 + e, z1 - e)
            aro(k, fora, alto - 0.02, alto + 0.14, pingadeira, False)
            aro(k, den, laje_y - 0.02, alto + 0.14, s.cor['parede'])
            for i in range(4):
                a, b_, c, d = fora[i - 1], fora[i], den[i], den[i - 1]
                plana(k, [(a[0], alto + 0.14, a[1]), (b_[0], alto + 0.14, b_[1]), (c[0], alto + 0.14, c[1]), (d[0], alto + 0.14, d[1])], pingadeira, (0, 1, 0))
                p, q = ret(x0, x1, z0, z1)[i - 1], ret(x0, x1, z0, z1)[i]
                plana(k, [(a[0], alto - 0.02, a[1]), (b_[0], alto - 0.02, b_[1]), (q[0], alto - 0.02, q[1]), (p[0], alto - 0.02, p[1])], pingadeira, (0, -1, 0))
        for a, c in ((ret(x0, x1, z0, z0 + e), 0), (ret(x0, x1, z1 - e, z1), 0), (ret(x0, x0 + e, z0 + e, z1 - e), 0), (ret(x1 - e, x1, z0 + e, z1 - e), 0)): k.solid(k.m, [(p[0], yy, p[1]) for p in a for yy in (laje_y - 0.1, alto + 0.14)])
        area = ret(x0 + e, x1 - e, z0 + e, z1 - e)
    else: area = ret(x0, x1, z0, z1)
    falsa = Sala.__new__(Sala)
    falsa.pts, falsa.grupo = area, s.grupo
    tampas(falsa, laje_y, s.vaos_teto, s.telhado, True, 3.0, 'Soot', None, 0.3)
    return s


escada_inteira = [False]


def escadaria(k, x, z, yaw, y0, y1, w=1.5, cor='Concrete', lado='ConcreteDark', friso_='Hazard', guardas=(True, True), corrimao_='MetalPlateDark', passo=0.27, base=None, macica=False, degraus=None, laje=0.24):
    if escada_inteira[0]: return escadaria_fechada(k, x, z, yaw, y0, y1, w, cor, lado, friso_, guardas, corrimao_, passo, macica, degraus, laje)
    n = degraus or max(2, math.ceil((y1 - y0) / 0.185))
    r = (y1 - y0) / n
    comp = n * passo
    grosso = 0.24
    with k.frame(x, y0, z, yaw):
        perfil = [(0.0, 0.0)]
        for i in range(n): perfil += [(i * passo, (i + 1) * r), ((i + 1) * passo, (i + 1) * r)]
        fundo = [(comp, 0.0)] if macica else [(comp, (n * r) - grosso * 1.5), (grosso * 1.6, 0.0)]
        contorno = perfil + fundo
        for s in (-1, 1):
            tri = tessellate_polygon([[Vector((p[0], p[1], 0)) for p in contorno]])
            vs = [k.vert((s * w / 2, p[1], p[0])) for p in contorno]
            for t in tri:
                try: f = k.bm.faces.new([vs[q] for q in t])
                except ValueError: continue
                f.material_index = k.slot(lado)
                f.normal_update()
                if f.normal.dot(k.m.to_3x3() @ Vector((s, 0, 0))) < 0: f.normal_flip()
        for i in range(n):
            y, a, b = (i + 1) * r, i * passo, (i + 1) * passo
            plana(k, [(-w / 2, i * r, a), (w / 2, i * r, a), (w / 2, y, a), (-w / 2, y, a)], lado, (0, 0, -1))
            plana(k, [(-w / 2, y, a), (w / 2, y, a), (w / 2, y, a + 0.05), (-w / 2, y, a + 0.05)], friso_ or cor, (0, 1, 0))
            plana(k, [(-w / 2, y, a + 0.05), (w / 2, y, a + 0.05), (w / 2, y, b), (-w / 2, y, b)], cor, (0, 1, 0))
        if not macica:
            a, b = fundo
            plana(k, [(-w / 2, a[1], a[0]), (w / 2, a[1], a[0]), (w / 2, b[1], b[0]), (-w / 2, b[1], b[0])], lado, (0, -1, 0.5))
            if a[1] < n * r - laje - 0.01: plana(k, [(-w / 2, a[1], comp), (w / 2, a[1], comp), (w / 2, n * r - laje, comp), (-w / 2, n * r - laje, comp)], lado, (0, 0, 1))
        k.solid(k.m, [(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -passo * 0.6), (y1 - y0, comp - passo * 0.45), (y1 - y0, comp), (max(-0.02, y1 - y0 - 0.5), comp), (-0.02, 0.5))])
        for s, liga in zip((-1, 1), guardas):
            if liga: corre(k, [(s * (w / 2 - 0.06), r, passo * 0.5 + 0.017), (s * (w / 2 - 0.06), y1 - y0, comp - passo * 0.5 + 0.017)], corrimao_)
    return comp


def escadaria_fechada(k, x, z, yaw, y0, y1, w, cor, lado, friso_, guardas, corrimao_, passo, macica, degraus, laje):
    n = degraus or max(2, math.ceil((y1 - y0) / 0.185))
    alto = y1 - y0
    r, comp, nariz, piso_ = alto / n, n * passo, 0.028, 0.045
    fundo_ = 0.3
    sobe = alto / comp
    with k.frame(x, y0, z, yaw):
        meia = w / 2
        base = -0.03
        perfil = [(0.0, base)]
        for i in range(n): perfil += [(i * passo, (i + 1) * r - piso_ if i < n - 1 else (i + 1) * r - 0.025), ((i + 1) * passo, (i + 1) * r - piso_ if i < n - 1 else (i + 1) * r - 0.025)]
        if macica: baixo = [(comp, base)]
        else:
            folga = fundo_ / math.cos(math.atan(sobe))
            z0 = (folga + base) / sobe
            baixo = [(comp, alto - folga)] + ([(z0, base)] if z0 > 0.02 else [])
        contorno = perfil + baixo
        limpo = [contorno[0]]
        for q in contorno[1:]:
            if abs(q[0] - limpo[-1][0]) + abs(q[1] - limpo[-1][1]) > 1e-5: limpo.append(q)
        tri = tessellate_polygon([[Vector((q[0], q[1], 0)) for q in limpo]])
        aneis = {s: [k.vert((s * meia, q[1], q[0])) for q in limpo] for s in (-1, 1)}
        faces = []
        for s in (-1, 1):
            for t in tri:
                try: f = k.bm.faces.new([aneis[s][q] for q in t])
                except ValueError: continue
                f.material_index = k.slot(lado)
                f.normal_update()
                if f.normal.dot(k.m.to_3x3() @ Vector((s, 0, 0))) < 0: f.normal_flip()
        m = len(limpo)
        for i in range(m):
            a, b = i, (i + 1) % m
            f = k.bm.faces.new((aneis[-1][a], aneis[1][a], aneis[1][b], aneis[-1][b]))
            f.material_index = k.slot(lado)
            faces.append(f)
        centro = Vector((0, 0, 0))
        for i, f in enumerate(faces):
            (za, ya), (zb, yb) = limpo[i], limpo[(i + 1) % m]
            area = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(limpo, limpo[1:] + limpo[:1]))
            fora = Vector((0, -(zb - za), yb - ya)) * (1 if area > 0 else -1)
            f.normal_update()
            if f.normal.dot(k.m.to_3x3() @ fora) < 0: f.normal_flip()
        for i in range(n):
            y, a, b = (i + 1) * r, i * passo, (i + 1) * passo
            ultimo = i == n - 1
            fim = b - 0.006 if ultimo else b + 0.004
            k.box((0, y - piso_ / 2, (a - nariz + fim) / 2), (w + 0.012, piso_, fim - a + nariz), cor, bevel=0.0)
            if friso_:
                plana(k, [(-meia + 0.05, y + 0.006, a - nariz + 0.01), (meia - 0.05, y + 0.006, a - nariz + 0.01), (meia - 0.05, y + 0.006, a - nariz + 0.055), (-meia + 0.05, y + 0.006, a - nariz + 0.055)], friso_, (0, 1, 0))
        ancho = 0.035
        for s in (-1, 1):
            q = [(0.007, r * 0.35), (comp - passo * 0.6, alto - r * 0.65), (comp - passo * 0.6, alto - r * 0.65 - 0.17), (0.007, max(base, r * 0.35 - 0.17))]
            if not macica: k.hull([(s * (meia + e), yy, zz) for zz, yy in q for e in (-0.005, 0.012)], tom_escada(lado))
        k.solid(k.m, [(s * w / 2, yy, zz) for s in (-1, 1) for yy, zz in ((-0.02, -passo * 0.6), (alto, comp - passo * 0.45), (alto, comp), (max(-0.02, alto - 0.5), comp), (-0.02, 0.5))])
        for s, liga in zip((-1, 1), guardas):
            if not liga: continue
            p, q = (s * (meia - 0.075), r, passo * 0.5 + 0.017), (s * (meia - 0.075), alto, comp - passo * 0.5 + 0.017)
            corre(k, [p, q], corrimao_)
            L = Vector(q) - Vector(p)
            quantos = max(1, round(L.length / 1.15))
            for i in range(quantos + 1):
                c = Vector(p) + L * i / quantos
                k.box((c.x, c.y + 0.008, c.z), (0.11, 0.022, 0.11), corrimao_)
            for c in (p, q): k.blob((c[0], c[1] + 1.0, c[2]), 0.034, corrimao_, 0, smooth=True)
    return comp


def tom_escada(cor): return {'Concrete': 'ConcreteDark', 'ConcreteDark': 'MetalPlateDark', 'SteelGrayDark': 'MetalDark', 'MetalPlateDark': 'MetalDark'}.get(cor, cor)


def corre(k, pontos, cor='MetalPlateDark', h=1.0, meio=True, passo=1.15, solido=True, raio=0.026, rodape_=None):
    cima = [Vector(p) + Vector((0, h, 0)) for p in pontos]
    for a, b in zip(pontos, pontos[1:]):
        a, b = Vector(a), Vector(b)
        d = b - a
        n = max(1, round(d.length / passo))
        for i in range(n + 1):
            if i == 0 and a != Vector(pontos[0]): continue
            p = a + d * i / n
            k.box((p.x, p.y + h / 2 - 0.01, p.z), (raio * 1.7, h + 0.02, raio * 1.7), cor, (math.degrees(math.atan2(d.x, d.z)), 0, 0))
        if meio: k.tube(a + Vector((0, h * 0.52, 0)), b + Vector((0, h * 0.52, 0)), raio * 0.7, None, 6, cor, (True, True), True)
        if rodape_:
            lado = Vector((d.z, 0, -d.x)).normalized() * 0.012
            k.hull([v + lado * s + Vector((0, yy, 0)) for v in (a, b) for s in (-1, 1) for yy in (0.02, 0.14)], rodape_)
        if solido:
            lado = Vector((d.z, 0, -d.x)).normalized() * 0.05
            k.solid(k.m, [v + lado * s + Vector((0, yy, 0)) for v in (a, b) for s in (-1, 1) for yy in (-0.05, h)])
    k.path(cima, raio, 8, cor)


def lampada(sala, x, z, y=None, cor='Flash', alcance=9, forca=2.0, pisca=0.15, ritmo=1.5, yaw=0, tipo='calha', acesa=True, comp=1.3):
    s = salas[sala] if isinstance(sala, str) else sala
    k, g = kit('malha', s.grupo), kit('brilho', s.grupo)
    y = s.topo if y is None else y
    with k.frame(x, y, z, yaw):
        alvo = g if acesa else k
        cupula_, tom_ = (g, 'Rubber') if (s.grupo in ensolaradas or s.y > -0.5) and acesa else (k, 'MetalPlateDark')
        if tipo == 'calha':
            k.box((0, -0.035, 0), (comp, 0.09, 0.3), 'MetalPlate', bevel=0.02)
            for q in (-1, 1): k.box((q * (comp / 2 - 0.03), -0.095, 0), (0.05, 0.045, 0.26), 'MetalPlateDark', bevel=0.008)
            alvo.push(k.m)
            for q in (-0.065, 0.065): alvo.tube((-comp / 2 + 0.06, -0.1, q), (comp / 2 - 0.06, -0.1, q), 0.022, None, 6, cor if acesa else 'LabWhite', smooth=False)
            alvo.stack.pop()
        elif tipo == 'pendente':
            k.tube((0, 0.02, 0), (0, -0.62, 0), 0.012, None, 5, 'Rubber')
            cupula_.push(k.m)
            cupula_.rings([[(math.cos(math.tau * s_ / 12) * r, yy, math.sin(math.tau * s_ / 12) * r) for s_ in range(12)] for r, yy in ((0.05, -0.58), (0.09, -0.66), (0.27, -0.82), (0.29, -0.86), (0.25, -0.845), (0.07, -0.7))], tom_, (True, True), True)
            cupula_.stack.pop()
            alvo.push(k.m)
            alvo.blob((0, -0.8, 0), (0.075, 0.09, 0.075), cor if acesa else 'LabWhite', 1, 0, 1, True)
            alvo.stack.pop()
        elif tipo == 'industrial':
            k.tube((0, 0.02, 0), (0, -0.35, 0), 0.03, None, 6, 'MetalDark')
            cupula_.push(k.m)
            cupula_.rings([[(math.cos(math.tau * s_ / 14) * r, yy, math.sin(math.tau * s_ / 14) * r) for s_ in range(14)] for r, yy in ((0.1, -0.33), (0.13, -0.5), (0.36, -0.68), (0.38, -0.74), (0.34, -0.72), (0.12, -0.55))], tom_, (True, True), True)
            cupula_.stack.pop()
            alvo.push(k.m)
            alvo.tube((0, -0.69, 0), (0, -0.705, 0), 0.3, None, 14, cor if acesa else 'LabWhite')
            alvo.stack.pop()
        elif tipo == 'parede':
            k.box((0, 0, 0.05), (0.2, 0.3, 0.12), 'MetalPlateDark', bevel=0.02)
            alvo.push(k.m)
            alvo.box((0, 0.0, 0.125), (0.13, 0.2, 0.05), cor if acesa else 'LabWhite', bevel=0.015)
            alvo.stack.pop()
        if not acesa: return
        fundo = {'calha': -0.55, 'pendente': -1.35, 'industrial': -1.6, 'parede': 0.0, 'nada': 0.0}[tipo]
        q = k.m @ Vector((0, fundo, 0.45 if tipo == 'parede' else 0))
    spot('luz', q.x, q.y, q.z, pisca * 100, (alcance * 1.12, forca * reforco[0], ritmo), cor)


def viga(k, a, b, y, alt=0.35, larg=0.22, cor='ConcreteDark', solido=False):
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    d = b - a
    with k.frame((a.x + b.x) / 2, y - alt / 2 + 0.03, (a.z + b.z) / 2, math.degrees(math.atan2(d.x, d.z))): k.box((0, 0, 0), (larg, alt + 0.06, d.length + 0.06), cor, bevel=0.02, solid=solido)


def coluna(k, x, z, y0, y1, lado=0.45, cor='Concrete', pe='ConcreteDark', yaw=0, solido=True):
    with k.frame(x, 0, z, yaw):
        k.box((0, (y0 + y1) / 2, 0), (lado, y1 - y0 + 0.06, lado), cor, bevel=0.035)
        k.box((0, y0 + 0.11, 0), (lado + 0.12, 0.32, lado + 0.12), pe, bevel=0.03)
        if solido: k.solid(k.m, [(sx * lado / 2, yy, sz * lado / 2) for sx in (-1, 1) for yy in (y0, y1) for sz in (-1, 1)])


def pilastra(sala, x, z, larg=0.5, prof=0.14, cor=None, solido=False):
    s = salas[sala]
    k = kit('malha', s.grupo)
    achada = s.perto(x, z, 1.2)
    if not achada: return
    _, i, u = achada[0]
    a, d, comp, n = s.aresta(i)
    if any(f[0] - 0.12 < u + larg / 2 and f[1] + 0.12 > u - larg / 2 for f in s.furos[i]): return
    p = a + d * u
    with k.frame(p.x, 0, p.z, math.degrees(math.atan2(n.x, n.z))): k.box((0, (s.y + s.topo) / 2, prof / 2 - 0.03), (larg, s.h + 0.06, prof + 0.06), cor or s.cor.get('cornija') or 'ConcreteDark', bevel=0.025, solid=solido)


def placa_texto(sala, x, y, z, texto, h=0.22, cor='EyeWhite', fundo='LabTeal', yaw=None):
    s = salas[sala]
    k = kit('malha', s.grupo)
    achada = s.perto(x, z, 1.5)
    _, i, u = achada[0]
    a, d, comp, n = s.aresta(i)
    p = a + d * u + n * 0.075
    letreiro(k, texto, p.x, y, p.z, math.degrees(math.atan2(n.x, n.z)) if yaw is None else yaw, h, cor, fundo, 0.012)


def desenha_planta(caminho):
    dados = [dict(nome=s.nome, titulo=s.titulo, pts=s.pts, y=s.y, h=s.h, externa=s.externa) for s in salas.values()]
    vaos = [dict(a=v.a.nome, b=v.b.nome, x=v.centro.x, z=v.centro.z, w=v.w, y=v.y, yaw=v.yaw, tipo=v.tipo) for v in ligacoes]
    open(caminho, 'w', encoding='utf8').write(json.dumps(dict(salas=dados, vaos=vaos)))
