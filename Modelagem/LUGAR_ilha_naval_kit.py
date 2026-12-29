from OFICINA_navio import *
from OFICINA_mapas import *
from LUGAR_mer_kit import condensador, exaustor, respiro, trelica, tubo, tubulacao, viga_i
import OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_civico, OFICINA_acervo_cidade_comercio, OFICINA_acervo_cidade_casa, OFICINA_acervo_ilha_naval
from OFICINA_acervo_cidade import letreiro
from OFICINA_acervo_cidade_civico import leve

pinta = dict(raros=('Concrete',), fiada=1.6, pedra=(1.6, 3.2), tinta=0.0, relevo=0.0, alto=0.02, topo='ConcreteDark', moldura='SteelGrayDark', vao='ConcreteDark')


def parede(nome, cima, baixo=None, alto=1.25, **op):
    estilos[nome] = dict(pinta, base=cima, tons=(cima,), **op)
    estilos[nome]['raros'] = (cima,)
    if not baixo: return
    estilos[nome + '_barra'] = dict(estilos[nome], base=baixo, tons=(baixo,), raros=(baixo,))
    estilos[nome]['meia'] = (alto, nome + '_barra')


estilos['nav_muro'] = dict(estilos['concreto'], moldura='SteelGrayDark')
estilos['nav_base'] = dict(estilos['concreto'], base='ConcreteDark', tons=('ConcreteDark',), raros=('Concrete',))
def ancora_pintada(b, x, y, z, yaw, h, cor='EyeWhite', camada='d'):
    with b.frame(x, y, z, yaw):
        k, e = getattr(b, camada), h * 0.055
        caixa_ = lambda *q: k.pol([(u * h, v * h, 0) for u, v in q], cor)
        caixa_((-0.055, -0.45), (0.055, -0.45), (0.055, 0.3), (-0.055, 0.3))
        caixa_((-0.25, 0.14), (0.25, 0.14), (0.25, 0.23), (-0.25, 0.23))
        for r0, r1, a0, a1, cx, cy, n in ((0.075, 0.15, 0, 360, 0, 0.42, 14), (0.36, 0.46, 200, 340, 0, -0.02, 10)):
            for i in range(n):
                p, q = [math.radians(a0 + (a1 - a0) * j / n) for j in (i, i + 1)]
                caixa_((cx + math.cos(p) * r1, cy + math.sin(p) * r1), (cx + math.cos(q) * r1, cy + math.sin(q) * r1), (cx + math.cos(q) * r0, cy + math.sin(q) * r0), (cx + math.cos(p) * r0, cy + math.sin(p) * r0))
        caixa_((-0.54, -0.2), (-0.3, -0.2), (-0.45, 0.06))
        caixa_((0.3, -0.2), (0.54, -0.2), (0.45, 0.06))


def conduites(s, y=None, cores=('SteelGrayLight', 'HullRed')):
    x0, x1, z0, z1 = s.caixa
    v = s.y + (y or s.h - 0.26)

    def faz():
        b = bloco(s.bloco)
        with b.frame(s.c.x, s.c.y0, s.c.z, s.c.yaw):
            for i, cor in enumerate(cores):
                d, w = 0.07, v - i * 0.13
                for a, e in (((x0, z0 + d), (x1, z0 + d)), ((x0, z1 - d), (x1, z1 - d)), ((x0 + d, z0), (x0 + d, z1)), ((x1 - d, z0), (x1 - d, z1))): b.d.tube((a[0], w, a[1]), (e[0], w, e[1]), 0.035, None, 5, cor, (False, False), True)
            for a, e in (((x0, z0), (x1, z0)), ((x0, z1), (x1, z1)), ((x0, z0), (x0, z1)), ((x1, z0), (x1, z1))):
                L = math.dist(a, e)
                n = max(1, round(L / 2.6))
                for i in range(n):
                    u, w = a[0] + (e[0] - a[0]) * (i + 0.5) / n, a[1] + (e[1] - a[1]) * (i + 0.5) / n
                    b.d.box((u, v - 0.065, w), (0.24, 0.26, 0.24), 'SteelGrayDark')
    s.c.obra.depois.append(faz)


estilos['nav_pintado'] = dict(estilos['concreto'], base='MetalPlate', tons=('MetalPlate',), raros=('MetalPlate',), juntas=(2.4, 1.7, 0.035, 0.01, 'LeadGray'))
estilos['nav_escuro'] = dict(estilos['concreto'], base='LeadGray', tons=('LeadGray',), raros=('LeadGray',), juntas=(2.4, 1.7, 0.035, 0.01, 'SteelGrayDark'))
estilos['nav_chapa'] = dict(estilos['chapa'], base='MetalPlateDark', tons=('MetalPlateDark',), raros=('MetalPlate',))
parede('nav_doca', 'Concrete', 'ConcreteDark', 1.5)
parede('nav_sala', 'PlasterCream', 'MetalPlateDark')
parede('nav_clara', 'PlasterWhite', 'LabTeal')
parede('nav_verde', 'PlasterCream', 'PaintGreen')
parede('nav_tunel', 'Concrete', 'MetalPlateDark', 1.0)
parede('nav_paiol', 'Concrete', 'Hazard', 0.5)
parede('nav_sub', 'PlasterCream', 'MetalPlateDark', 1.1)
parede('nav_sub_motor', 'PlasterMint', 'SteelGrayDark', 1.1)
parede('nav_cofre', 'MetalPlate', 'MetalPlateDark', 1.1)
pisos.update({
    'nav_piso': dict(lado=(3.0, 3.0), tons=('Concrete', 'ConcreteDark'), chance=0.0),
    'nav_vinil': dict(lado=(1.2, 1.2), xadrez=('FloorTile', 'MetalPlate'), falta=0.0),
    'nav_vinil_verde': dict(lado=(1.2, 1.2), xadrez=('PlasterMint', 'FloorTile'), falta=0.0),
    'nav_asfalto': dict(lado=(3.0, 3.0), tons=('Asphalt',), chance=0.0),
    'nav_aco': dict(lado=(2.0, 2.0), tons=('SteelGrayDark', 'MetalPlateDark'), chance=1.0)})
cor_piso.update({'nav_piso': 'Concrete', 'nav_vinil': 'FloorTile', 'nav_vinil_verde': 'PlasterMint', 'nav_asfalto': 'Asphalt', 'nav_aco': 'SteelGrayDark'})
borda_piso.update({'nav_piso': 'ConcreteDark', 'nav_vinil': 'SteelGrayDark', 'nav_vinil_verde': 'SteelGrayDark', 'nav_asfalto': 'ConcreteDark', 'nav_aco': 'Hazard'})
ferro = dict(folha='ferro', cor='MetalPlateDark', cor_dentro='LeadGray')
forte = dict(folha='ferro', cor='Hazard', cor_dentro='MetalPlateDark')
reta = dict(tipo='janela_reta', cor='SteelGrayDark', cor_dentro='SteelGrayDark')
livre = dict(tipo='vao')


def luzes(s, *pts, yaw=0, cor='LabWhite', alcance=9.0, forca=1.7, nome='nav_calha'):
    for x, z in pts: s.teto(nome, x, z, yaw, cor=cor, alcance=alcance, forca=forca)


def desenho(o, faz, *dados): o.depois.append(lambda: faz(*dados))


def senta(s, mesa, nome='cadeira_escritorio', u=0.0, v=0.74):
    c, q = math.cos(math.radians(mesa.yaw)), math.sin(math.radians(mesa.yaw))
    return s.poe(nome, mesa.x + u * c + v * q, mesa.z - u * q + v * c, mesa.yaw + 180)


def mesa_oficio(o, s, x, z, yaw=0, coisas=('telefone', 'folhas_soltas', 'luminaria_mesa')):
    m = s.poe('mesa_escritorio', x, z, yaw)
    senta(s, m)
    for n, (u, v) in zip(coisas, ((-0.5, -0.1), (0.0, 0.05), (0.52, -0.15))): o.sobre(m, n, u, v)
    return m


def listra(k, x0, x1, z0, z1, y, passo=0.6, cores=('Hazard', 'ClothBlack')):
    longo = x1 - x0 > z1 - z0
    n = max(1, round((x1 - x0 if longo else z1 - z0) / passo))
    for i in range(n):
        q = (x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n, z0, z1) if longo else (x0, x1, z0 + (z1 - z0) * i / n, z0 + (z1 - z0) * (i + 1) / n)
        k.quad((q[0], y, q[2]), (q[0], y, q[3]), (q[1], y, q[3]), (q[1], y, q[2]), cores[i % 2])


def fita_chao(k, x0, x1, z0, z1, y, cor='Hazard'): k.quad((x0, y, z0), (x0, y, z1), (x1, y, z1), (x1, y, z0), cor)


def pilares(c, lado, borda, us, y0, y1, w=0.7, sai=0.35, cor='ConcreteDark'):
    eixo, sinal = lados_ret[lado]
    for u in us:
        f = sorted((borda - sinal * 0.05, borda + sinal * sai))
        c.solido(*((u - w / 2, u + w / 2, *f) if eixo else (*f, u - w / 2, u + w / 2)), y0, y1, cor, fora=True)


def muralha(o, nome, a, c, alto=3.7, abre=None, mergulha=None):
    L, yaw = math.dist(a, c), math.degrees(math.atan2(-(c[1] - a[1]), c[0] - a[0]))
    q = o.corpo(nome, a[0], a[1], yaw, fora=[(1.0, 'nav_base'), (None, 'nav_pintado')], te=0.3, moderno=True)
    partes = [(0, L)] if not abre else [(0, abre[0]), (abre[1], L)]
    for u0, u1 in partes:
        q.solido(u0, u1, -0.3, 0.3, -1.2, alto)
        if mergulha: q.solido(max(u0, mergulha[0]), min(u1, mergulha[1]), -0.32, 0.32, mergulha[2], -1.2, 'ConcreteDark')
        q.solido(u0, u1, -0.4, 0.4, alto, alto + 0.18, 'ConcreteDark')
        n = max(1, round((u1 - u0) / 5.6))
        for i in range(n + 1):
            u = u0 + 0.3 + (u1 - u0 - 0.6) * i / n
            q.solido(u - 0.3, u + 0.3, -0.52, 0.52, mergulha[2] if mergulha and mergulha[0] <= u <= mergulha[1] else -1.2, alto + 0.3, 'Concrete')

    def arame():
        with q.quadro() as b:
            for u0, u1 in partes:
                n = max(1, round((u1 - u0) / 5.6))
                for i in range(n + 1):
                    u = u0 + 0.3 + (u1 - u0 - 0.6) * i / n
                    b.d.tube((u, alto + 0.3, 0), (u, alto + 0.85, 0.3), 0.03, None, 4, 'MetalDark')
                for y, z in ((0.45, 0.08), (0.65, 0.19), (0.83, 0.29)): b.d.tube((u0 + 0.3, alto + y, z), (u1 - 0.3, alto + y, z), 0.012, None, 3, 'SteelGrayLight', (False, False))
                m = int((u1 - u0) / 0.8)
                for i in range(m):
                    u = u0 + 0.4 + i * 0.8
                    b.d.tri((u, alto + 0.6, 0.17), (u + 0.09, alto + 0.67, 0.2), (u + 0.02, alto + 0.72, 0.24), 'SteelGrayLight')
            for lado in (-1, 1):
                for u0, u1 in partes:
                    b.d.quad(*[(u, y, lado * 0.312) for u, y in (((u0 + 0.02, 1.1), (u1 - 0.02, 1.1), (u1 - 0.02, 1.28), (u0 + 0.02, 1.28)) if lado > 0 else ((u1 - 0.02, 1.1), (u0 + 0.02, 1.1), (u0 + 0.02, 1.28), (u1 - 0.02, 1.28)))], 'Hazard')
    o.depois.append(arame)
    return q


def guarita(o, nome, x, z, yaw, alto=4.4, numero='1', luz_=True):
    c = o.corpo(nome, x, z, yaw, fora='nav_pintado', te=0.25, moderno=True)
    s = c.sala('ninho', -1.9, 1.9, -1.9, 1.9, alto, ceu=True, laje=0.35, piso='nav_piso')
    for u in (-1.75, 1.35):
        for v in (-1.75, 1.35): c.solido(u, u + 0.4, v, v + 0.4, -1.2, alto - 0.35, 'Concrete')
    c.solido(-1.0, 1.0, -1.0, 1.0, -1.2, alto - 0.35)
    c.escada('fora', 'ninho', 1.9 + (math.ceil(alto / 0.19) - 1) * 0.3, 0.9, 'o', 1.5, material='concreto', guarda='amarelo')
    c.parapeito(s, 1.05, 0.22, cor='MetalPlateDark')
    for u in (-1.88, 1.68):
        for v in (-1.88, 1.68): c.solido(u, u + 0.2, v, v + 0.2, alto + 1.05, alto + 2.55, 'SteelGrayDark')
    c.solido(-2.4, 2.4, -2.4, 2.4, alto + 2.55, alto + 2.8, 'ConcreteDark')
    s.poe('nav_holofote_teto', -1.0, 0.9, 0, cor='Flash', alcance=17, forca=3.0)
    s.posto(0.3, -0.7, 0, 'guarda', 5)

    def pinta_():
        with c.quadro() as b:
            for q, u, v, g in ((1, 0, 2.42, 0), (2, 0, -2.42, 180)): escrita(b, 'T%s' % numero, u, alto + 2.67, v, g, 0.2, 'Hazard')
            escrita(b, numero, 0, 2.6, 1.012, 0, 1.3, 'Hazard')
    o.depois.append(pinta_)
    return c, s


def abobada(c, x0, x1, z0, z1, y, flecha, cor='MetalPlateDark', dentro='SteelGrayLight', n=12, beiral=0.5, grosso=0.16, sem_tirante=None):
    X0, X1, Z0, Z1 = x0 - c.te, x1 + c.te, z0 - c.te, z1 + c.te
    meia, cz = (Z1 - Z0) / 2, (Z0 + Z1) / 2
    raio_ = (meia * meia + flecha * flecha) / (2 * flecha)
    fim = math.asin(min(1.0, meia / raio_))
    arco = lambda r, i: (math.sin(-fim + 2 * fim * i / n) * r + cz, y + flecha - raio_ + math.cos(-fim + 2 * fim * i / n) * r)

    def faz():
        with c.quadro() as b:
            a, e = X0 - beiral, X1 + beiral
            for i in range(n):
                p, q = [arco(raio_ + grosso, j) for j in (i, i + 1)]
                r, s = [arco(raio_, j) for j in (i, i + 1)]
                m = ((p[1] + q[1]) / 2 - y - flecha + raio_, (p[0] + q[0]) / 2 - cz)
                vira(b.k, [(a, p[1], p[0]), (e, p[1], p[0]), (e, q[1], q[0]), (a, q[1], q[0])], cor, (0, *m))
                vira(b.k, [(a, r[1], r[0]), (e, r[1], r[0]), (e, s[1], s[0]), (a, s[1], s[0])], dentro, (0, -m[0], -m[1]))
                for x, f in ((a, -1), (e, 1)): vira(b.k, [(x, p[1], p[0]), (x, q[1], q[0]), (x, s[1], s[0]), (x, r[1], r[0])], 'Hazard', (f, 0, 0))
                b.casco([(x, v, w) for x in (a, e) for w, v in (p, q, r, s)])
            for j in (0, n):
                p, r = arco(raio_ + grosso, j), arco(raio_, j)
                vira(b.k, [(a, p[1], p[0]), (e, p[1], p[0]), (e, r[1], r[0]), (a, r[1], r[0])], cor, (0, -0.4, -1 if j == 0 else 1))
            m = round((e - a) / 0.9)
            for j in range(m + 1):
                x = a + 0.05 + (e - a - 0.1) * j / m
                pts = [arco(raio_ + grosso + 0.02, i) for i in range(n + 1)]
                for p, q in zip(pts, pts[1:]): b.d.tube((x, p[1], p[0]), (x, q[1], q[0]), 0.04, None, 3, 'LeadGray', (False, False))
            for x in (X0, X0 + c.te, X1 - c.te, X1):
                f = -1 if x in (X0, X1 - c.te) else 1
                pts = [arco(raio_, i) for i in range(n + 1)]
                vira(b.k, [(x, max(v, y - 0.001), w) for w, v in pts], 'MetalPlate' if x in (X0, X1) else 'PlasterCream', (f, 0, 0))
            for x in (X0, X1 - c.te):
                pts = [arco(raio_, i) for i in range(n + 1)]
                for p, q in zip(pts, pts[1:]): b.casco([(u, v, w) for u in (x, x + c.te) for w, v in (p, q, (p[0], y), (q[0], y))])
            t = max(1, round((x1 - x0) / 3.6))
            for j in range(1, t):
                x = x0 + (x1 - x0) * j / t
                pts = [arco(raio_ - 0.12, i) for i in range(n + 1)]
                for p, q in zip(pts, pts[1:]): b.k.tube((x, p[1], p[0]), (x, q[1], q[0]), 0.11, None, 4, 'SteelGrayDark', (False, False))
                if not sem_tirante or not sem_tirante[0] < x < sem_tirante[1]: b.k.tube((x, y + 0.2, z0 + 0.1), (x, y + 0.2, z1 - 0.1), 0.06, None, 4, 'SteelGrayDark', (False, False))
    c.telhados.append(faz)


def ventila(b, x, y, z, yaw=0, w=1.5, h=1.7):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-w / 2, -0.2, -w / 2, w / 2, h, w / 2, 'Concrete', sem='b')
        b.k.tijolo(-w / 2 - 0.2, h, -w / 2 - 0.2, w / 2 + 0.2, h + 0.22, w / 2 + 0.2, 'ConcreteDark')
        for g in range(4):
            with b.frame(0, 0, 0, g * 90): respiro(b, 0, h - 0.5, w / 2, 0, w - 0.5, 0.6)
        b.solido(-w / 2, -0.2, -w / 2, w / 2, h, w / 2)
        b.solido(-w / 2 - 0.2, h, -w / 2 - 0.2, w / 2 + 0.2, h + 0.22, w / 2 + 0.2)


def nervuras(b, x0, x1, z0, z1, y, h, passo=3.2, pula=(), canos=True):
    longo = z1 - z0 > x1 - x0
    a, e = (z0, z1) if longo else (x0, x1)
    n = max(1, round((e - a) / passo))
    for i in range(n):
        u = a + (e - a) * (i + 0.5) / n
        if any(p < u + 0.2 and u - 0.2 < q for p, q in pula): continue
        for q in ((x0, x0 + 0.13, u - 0.18, u + 0.18), (x1 - 0.13, x1, u - 0.18, u + 0.18)) if longo else ((u - 0.18, u + 0.18, z0, z0 + 0.13), (u - 0.18, u + 0.18, z1 - 0.13, z1)): b.k.tijolo(q[0], y, q[2], q[1], y + h, q[3], 'ConcreteDark', sem='bc')
        q = (x0 + 0.13, x1 - 0.13, u - 0.18, u + 0.18) if longo else (u - 0.18, u + 0.18, z0 + 0.13, z1 - 0.13)
        b.k.tijolo(q[0], y + h - 0.16, q[2], q[1], y + h, q[3], 'ConcreteDark', sem='c')


def cano_teto(b, pts, r=0.06, cor='CopperWorn', passo=2.4):
    pts = [Vector(p) for p in pts]
    b.k.path(pts, r, 6, cor, (True, True), True)
    for p, q in zip(pts, pts[1:]):
        n = int((q - p).length / passo)
        for i in range(1, n + 1):
            m, d = p.lerp(q, i / (n + 1)), (q - p).normalized() * 0.04
            b.d.tube(m - d, m + d, r * 1.4, None, 6, 'SteelGrayDark')


taxas = {'canteiro_coqueiro': 0.5, 'estante_aco': 0.52, 'sacos_areia': 0.45, 'sacos_areia_curva': 0.45, 'caixas_militares': 0.6, 'jipe_mer': 0.55, 'tambores_pallet': 0.4, 'rack_servidor': 0.45, 'cadeira_escritorio': 0.6, 'painel_valvulas': 0.5, 'conteiner_fechado': 0.5, 'bancada_oficina': 0.6, 'arara_fuzis': 0.5, 'quadro_avisos': 0.5, 'armario_vidro': 0.5, 'armario_remedios': 0.5, 'empilhadeira': 0.6, 'tenda_campanha': 0.6, 'barricada': 0.6, 'cofre_grande': 0.5, 'chuveiro_box': 0.6, 'folhas_soltas': 0.4, 'bandeira_sala': 0.6}


def alivia(o):
    for q in o.itens:
        if q.nome not in taxas: continue
        nome = leve(q.nome, taxas[q.nome])
        q.p, q.nome = acervo[nome], nome


def acende_escadas(s, lado, u, alto, *nomes):
    for n in nomes: s[n].encosta('lampada_bordo', lado, u, alto, livre='luminária alta na parede da escada', cor='PlasterCream', alcance=7.5, forca=2.0)


def refletores(o, c, *lugares, alcance=14, forca=3.2):
    for x, y, z, yaw in lugares: o.item(None, 'nav_luz_parede', x, y, z, yaw, corpo=c, livre='luminária presa na parede, acima da cabeça', cor='PlasterCream', alcance=alcance, forca=forca)
