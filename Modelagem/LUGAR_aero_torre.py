from LUGAR_aero_kit import *

pisoCabineT, faces = 18.7, 12


def anelT(r, y, n=faces): return [(math.sin(math.radians(360 * (i + 0.5) / n)) * r, y, math.cos(math.radians(360 * (i + 0.5) / n)) * r) for i in range(n)]


def argola(b, secoes, cor, tampas=(False, False), camada='k'):
    k = getattr(b, camada)
    for (r0, y0), (r1, y1) in zip(secoes, secoes[1:]):
        a, c = anelT(r0, y0), anelT(r1, y1)
        for i in range(faces):
            j = (i + 1) % faces
            m = (Vector(a[i]) + Vector(a[j])) / 2
            fora = Vector((m.x, 0, m.z)).normalized() * (y1 - y0) + Vector((0, r0 - r1, 0))
            vira(k, (a[i], a[j], c[j], c[i]), cor(i) if callable(cor) else cor, fora)
    for t, (r, y), n in ((tampas[0], secoes[0], -1), (tampas[1], secoes[-1], 1)):
        if t: vira(k, anelT(r, y), cor(0) if callable(cor) else cor, (0, n, 0))


def torre():
    o = Obra('aeroporto_torre', 'ILHA/')
    fecha_lugar(o)
    t = o.torre('torre', 0, 0, 0, 0, fora=[(0.6, 'concreto'), (4.9, 'aero_teal'), (None, 'aero_branco')], te=0.5, n=faces, moderno=True, cor_soco='ConcreteDark')
    claro = dict(teto='PlasterWhite')
    t0 = t.disco('torre0', 4.4, 0.2, 4.3, piso='granilite', parede='aero_saguao', **claro)
    t1 = t.disco('torre1', 4.4, 5.0, 4.3, piso='aero_epoxi', parede='aero_oficina', **claro)
    t2 = t.disco('torre2', 4.4, 9.8, 4.3, piso='taco', parede='aero_sala', **claro)
    r = t.disco('radio', 5.0, 14.6, 3.6, piso='taco', parede='aero_sala2', **claro)
    v = t.disco('varanda', 7.6, pisoCabineT, r0=5.9, ceu=True, piso='aero_grade', laje=0.3, desenho=False)
    q = t.disco('cabine', 5.6, pisoCabineT, 3.3, piso='granilite', parede='aero_menta', cobre=0.35, teto='PlasterWhite')
    t.parapeito(v, 1.05, 0.12, cor='PlasterWhite')
    aco = dict(folha='ferro', cor='PlasterWhite', cor_dentro='PlasterWhite')
    t.porta('torre0', 'fora', 270, w=1.6, h=2.6, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
    t.porta('torre0', 'fora', 180, w=1.5, h=2.6, **aco)
    f = t.curva('torre0', 'torre1', 30, 1, 1.7, 'concreto', 'ferro')
    f = t.curva('torre1', 'torre2', f + 62, 1, 1.7, 'concreto', 'ferro')
    f = t.curva('torre2', 'radio', f + 80, 1, 1.7, 'concreto', 'ferro')
    f = t.curva('radio', 'cabine', f + 62, 1, 1.7, 'concreto', 'ferro')
    jan = dict(tipo='janela_reta', cor='PlasterWhite', cor_dentro='PlasterWhite')
    for n in ('torre1', 'torre2'): t.janela_livre(n, (60, 180, 270), 1.5, 2.0, 1.0, menos=(0,), **jan)
    t.janela_livre('radio', (90, 180, 270), 2.0, 1.6, 1.0, menos=(0,), **jan)
    portas = (0, 180)
    for a in portas: t.porta('cabine', 'fora', a, w=1.4, h=2.5, **aco)
    for i in range(faces):
        a = i * 30
        if a in portas: continue
        aberta = a in (60, 150, 240, 330)
        t.janela('cabine', a, w=2.45, h=1.75, y=1.0, tipo='vazia' if aberta else 'janela_reta', coluna=False, cor='PlasterWhite', cor_dentro='PlasterWhite')
    t.soco(0, 360, 0, 4.4)
    p = lambda a, d: (math.sin(math.radians(a)) * d, math.cos(math.radians(a)) * d)
    x, z = p(320, 3.0)
    t0.poe('aero_longarina', *p(318, 3.3), 138, semente=1)
    t0.poe(vaso, *p(222, 3.4))
    t0.poe('com_mesa_bar', 0.2, -0.6)
    lustra(t0, ((0, 0),), 'com_globo', alcance=8, forca=1.6)
    t0.saque(-0.6, 1.4, 'General')
    t1.poe('gerador', *p(0, 0.2), 90)
    lustra(t1, ((0, 0),), 'civ_luminaria', alcance=8, forca=1.6)
    t1.poe('tambor', -1.6, 1.0)
    t1.poe('tambor', -1.7, 0.2, semente=1)
    t1.saque(1.5, -1.2, 'Tools')
    t2.poe('beliche_aco', 0.2, 1.3, 180)
    t2.poe('mesa_pequena', -0.6, -1.2)
    t2.poe('cadeira_simples', 0.3, -1.2, -90)
    lustra(t2, ((0, 0),), 'com_globo', alcance=8, forca=1.6)
    t2.saque(1.6, -0.4, 'Bedroom')
    r.poe('com_bancada_radio', -0.2, 1.1, 180)
    r.poe(giratoria, -0.2, 0.1, 0)
    r.poe('rack_servidor', 1.5, 1.0, 180, semente=0)
    r.poe('rack_servidor', 2.15, 1.0, 180, semente=1)
    r.poe('mesa_cartas', 0.4, -1.8, 180)
    lustra(r, ((0, 0),), 'com_globo', alcance=9, forca=1.6)
    r.saque(-1.8, -0.6, 'Office')
    r.posto(2.0, -0.4, 200, 'guarda', 6)
    fim = f % 360
    livre = lambda a: abs((a - fim + 180) % 360 - 180) > 30 and abs((a - (fim - 45) + 180) % 360 - 180) > 62
    for i, a in enumerate((84, 122, 212, 250, 288)):
        if livre(a): q.poe('aero_console', *p(a, 4.35), a, semente=i)
        if livre(a) and i % 2 == 0: q.poe(giratoria, *p(a, 3.3), a, semente=i)
    o.caixa(q, 'nobre', *p(30, 4.3), 210)
    o.caixa(q, 'militar', *p(60, 3.0), 240)
    q.poe('aero_console', 0, 0.62, 180, semente=0)
    q.poe('aero_console', 0, -0.62, 0, semente=2)
    lustra(q, (p(90, 2.6), p(270, 2.0)), 'com_globo', alcance=8, forca=1.4)
    q.saque(0.4, -2.2, 'Military')
    q.posto(-1.2, 2.2, 0, 'guarda', 6)
    v.posto(*p(105, 6.8), 105, 'guarda', 9)

    def faz():
        b = bloco('torre_casca')
        argola(b, ((5.12, 14.3), (5.6, 14.6), (5.6, 14.9), (5.52, 15.0)), 'AirlinerOrange')
        argola(b, ((5.55, 16.6), (6.3, 17.5), (7.62, 18.36)), 'PlasterWhite')
        argola(b, ((7.62, 18.34), (7.7, 18.36), (7.7, 18.74), (7.61, 18.76)), 'AirlinerTeal')
        argola(b, ((5.9, 21.95), (6.2, 22.0), (6.95, 22.3), (6.95, 22.36)), 'PlasterWhite')
        for i in range(2): argola(b, ((6.96, 22.36 + i * 0.4), (6.96, 22.76 + i * 0.4)), lambda j, i=i: 'TimberRed' if (i + j) % 2 else 'PlasterWhite')
        argola(b, ((6.95, 23.16), (6.8, 23.16), (6.8, 22.6)), 'PlasterWhite')
        vira(b.k, anelT(6.8, 22.62), 'ConcreteDark', (0, 1, 0))
        b.casco(anelT(6.95, 22.3) + anelT(6.95, 22.62))
        for i in range(faces):
            a, c = Vector(anelT(6.95, 22.6)[i]), Vector(anelT(6.95, 22.6)[(i + 1) % faces])
            b.casco([u + Vector((0, y, 0)) - u.normalized() * d for u in (a, c) for y in (0, 0.56) for d in (0, 0.18)])
            u, w = anelT(5.55, 16.6), anelT(7.62, 18.36)
            j = (i + 1) % faces
            b.casco([u[i], u[j], w[i], w[j], (u[i][0], 18.36, u[i][2]), (u[j][0], 18.36, u[j][2])])
        borda = 4.9 * math.cos(math.pi / faces)
        b.k.tijolo(-0.22, -0.3, borda - 0.05, 0.22, 17.0, borda + 1.75, 'AirlinerTeal')
        b.k.tijolo(-0.3, 17.0, borda - 0.05, 0.3, 17.16, borda + 1.85, 'PlasterWhite')
        b.solido(-0.22, -0.3, borda - 0.05, 0.22, 17.1, borda + 1.75)
        for i, letra in enumerate('COQUEIRO'):
            for s in (-1, 1): escrita(b, letra, s * 0.235, 15.7 - i * 1.72, borda + 0.88, 90 * s, 1.3, 'EyeWhite', 'g')
        b.k.tube((0, 22.6, 0), (0, 24.2, 0), 0.34, 0.24, 10, 'SteelGrayLight')
        for x, z, h in ((3.2, 2.4, 27.2), (-3.4, -1.6, 26.0)):
            b.k.tube((x, 22.6, z), (x, h, z), 0.09, 0.04, 6, 'PlasterWhite')
            for y in np.arange(23.4, h - 0.6, 0.8): b.d.tube((x - 0.5, y, z), (x + 0.5, y, z), 0.025, None, 4, 'SteelGrayDark')
            b.g.blob((x, h + 0.08, z), 0.14, 'Red', 1, 0, 1, True)
            spot('luz', x, h, z, 60, (10.0, 1.6, 1.5), 'Red')
        g = bloco('radar_torre')
        g.k.tijolo(-0.25, 24.2, -0.25, 0.25, 24.5, 0.25, 'SteelGrayDark')
        pts = [[(u * 2.0, 24.9 + v * 0.5 + 0.0, 0.5 - 0.42 * (1 - (u * u)) + 0.1 * v * v) for u in np.linspace(-1, 1, 9)] for v in (-1, 0, 1)]
        for a, c in zip(pts, pts[1:]):
            for i in range(8):
                f_ = (a[i], a[i + 1], c[i + 1], c[i])
                vira(g.k, f_, 'AirlinerOrange', (0, 0, 1))
                vira(g.k, [(x, y, z - 0.05) for x, y, z in f_], 'SteelGrayDark', (0, 0, -1))
        g.k.viga((0, 24.5, 0), (0, 24.9, 0.1), 0.16, 0.16, 'SteelGrayDark')
        g.k.viga((0, 24.5, 0), (0, 24.8, 0.95), 0.07, 0.07, 'SteelGrayDark')
        g.k.tijolo(-0.2, 24.7, 0.9, 0.2, 24.95, 1.05, 'SteelGrayDark')
        g.marca('gira', 'radar_torre', 0, 24.2, 0, 0, 40, 0)
        for a in (270, 180):
            x, z = p(a, 5.4)
            b.marca('luz', 'TorchGlow', x, 3.3, z, 0, 7.0, 1.2, 1.5)
            with b.frame(0, 0, 0, a):
                b.k.tijolo(-1.2, 2.95, borda - 0.02, 1.2, 3.12, borda + 1.0, 'PlasterWhite')
                b.g.tijolo(-0.3, 2.9, borda + 0.4, 0.3, 2.95, borda + 0.6, 'TorchGlow')
        with b.frame(0, 0, 0, 270): escrita(b, 'TORRE DE CONTROLE', 0, 3.5, borda + 0.06, 0, 0.34, 'EyeWhite', 'g', 2.3)
        n = bloco('torre_noite')
        for i in range(faces):
            if i % 6 == 0: continue
            with n.frame(0, 0, 0, i * 30): n.gn.quad((-1.2, 19.75, 5.52), (1.2, 19.75, 5.52), (1.2, 21.4, 5.52), (-1.2, 21.4, 5.52), 'TorchGlow')
    o.depois.append(faz)
    o.vistas += [('longe', (-34, 1.8, -40), (0, 12, 0), 24), ('norte', (20, 1.8, 30), (0, 12, 0), 22), ('cabine', (3.4, 20.4, 0.6), (-4, 19.6, -2), 14), ('varanda', (0.6, 20.4, 6.7), (6, 19.4, 1), 14)]
    o.saque_nas_salas({'torre/radio': ('Office', 4), 'torre/cabine': ('Office', 3)})
    o.termina()


if __name__ == '__main__' and ('aeroporto_torre' in args() or not args()): torre()
