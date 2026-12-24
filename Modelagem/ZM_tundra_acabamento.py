from ZM_tundra_obra import *
from ZM_tundra_planta import n2, n1, t0, a1, a2, a3
import ZM_tundra_moveis as moveis
import ZM_tundra_pecas as tz
import ZM_props as px

rodapes = {'corredor0e': 'WoodDark', 'corredor0o': 'WoodDark', 'escritorios': 'WoodDark', 'saguao': 'WoodDark', 'catraca': 'WoodDark', 'cantina': 'WoodDark', 'diretor': 'TimberRedDark', 'arquivo': 'SlateDark', 'controle': 'SlateDark', 'corredor1e': 'SlateDark', 'corredor1o': 'SlateDark', 'calculo': 'SlateDark', 'seguranca': 'SlateDark', 'vestiario': 'SlateDark',
           'lavanderia': 'SlateDark', 'chuveiros': 'Tarp', 'dosimetria': 'SlateDark', 'laboratorio': 'Tarp', 'terraco': 'SlateDark', 'baterias': 'SlateDark', 'quadros': 'SlateDark', 'oficina': 'SlateDark', 'acesso': 'SlateDark', 'corredor2': 'SlateDark', 'reles': 'SlateDark', 'amarela': 'WoodDark', 'vermelha': 'WoodDark', 'azul': 'SlateDark'}


def beiradas(p, nome, nivel=None):
    recuo = lambda n: 0.74 if p.vaos[n - p.base].tipo in ('azul', 'amarelo', 'vermelho') else 0.078
    i = p.indice[nome]
    s = p.salas[nome]
    y = int(np.searchsorted(p.ys, (s.y0 if nivel is None else nivel) + 0.02)) - 1
    dono = p.dono_[:, y, :]
    xs, zs = p.xs, p.zs
    trechos = []
    for eixo in (0, 1):
        d = dono if eixo == 0 else dono.T
        fixo, corre = (xs, zs) if eixo == 0 else (zs, xs)
        for a in range(d.shape[0]):
            for lado in (-1, 1):
                b = a + lado
                if not 0 <= b < d.shape[0]: continue
                face = (d[a] == i) & (d[b] == -1)
                c = 0
                while c < len(face):
                    if not face[c]:
                        c += 1
                        continue
                    e = c
                    while e + 1 < len(face) and face[e + 1]: e += 1
                    ini, fim = corre[c], corre[e + 1]
                    if c > 0 and d[b][c - 1] >= p.base: ini += recuo(d[b][c - 1])
                    if e + 1 < len(face) and d[b][e + 1] >= p.base: fim -= recuo(d[b][e + 1])
                    if fim - ini > 0.12: trechos.append((eixo, fixo[a + 1] if lado > 0 else fixo[a], -lado, ini, fim))
                    c = e + 1
    return trechos


def rodape(p, k, nome, cor, h=0.11, e=0.009):
    y = p.salas[nome].y0
    for eixo, fixo, lado, a, b in beiradas(p, nome):
        c = (fixo + lado * e / 2, y + h / 2, (a + b) / 2)
        if eixo == 0: k.box(c, (e, h, b - a), cor)
        else: k.box((c[2], c[1], c[0]), (b - a, h, e), cor)


def adesivo(k, x0, x1, z0, z1, y, cor, giro=0.0):
    if giro:
        cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
        with k.frame(cx, y, cz, giro): k.face([(x0 - cx, 0, z0 - cz), (x0 - cx, 0, z1 - cz), (x1 - cx, 0, z1 - cz), (x1 - cx, 0, z0 - cz)], cor)
        return
    k.face([(x0, y, z0), (x0, y, z1), (x1, y, z1), (x1, y, z0)], cor)


def xadrez(k, x0, x1, z0, z1, y, passo, cor, falha=0.0, semente=1):
    rng = random.Random(semente)
    x0, x1, z0, z1 = x0 + 0.03, x1 - 0.03, z0 + 0.03, z1 - 0.03
    nx, nz = max(1, round((x1 - x0) / passo)), max(1, round((z1 - z0) / passo))
    a, b = (x1 - x0) / nx, (z1 - z0) / nz
    for i in range(nx):
        for j in range(nz):
            if (i + j) % 2 or rng.random() < falha: continue
            adesivo(k, x0 + i * a, x0 + (i + 1) * a, z0 + j * b, z0 + (j + 1) * b, y + 0.006, cor)


def moldura_piso(k, x0, x1, z0, z1, y, cor, larg=0.22, recuo=0.35):
    a, b, c, d = x0 + recuo, x1 - recuo, z0 + recuo, z1 - recuo
    adesivo(k, a, b, c, c + larg, y + 0.006, cor)
    adesivo(k, a, b, d - larg, d, y + 0.006, cor)
    adesivo(k, a, a + larg, c + larg, d - larg, y + 0.006, cor)
    adesivo(k, b - larg, b, c + larg, d - larg, y + 0.006, cor)


def forro(k, x0, x1, z0, z1, y, passo=1.2, cor='SteelGrayLight', faltam=5, semente=1, desvia=()):
    rng = random.Random(semente)
    nx, nz = max(1, round((x1 - x0) / passo)), max(1, round((z1 - z0) / passo))
    a, b = (x1 - x0) / nx, (z1 - z0) / nz
    for i in range(1, nx): k.box((x0 + i * a, y - 0.006, (z0 + z1) / 2), (0.028, 0.016, z1 - z0), cor)
    for j in range(1, nz): k.box(((x0 + x1) / 2, y - 0.004, z0 + j * b), (x1 - x0, 0.016, 0.028), cor)
    vagos = [(i, j) for i in range(nx) for j in range(nz) if not any(abs(x0 + (i + 0.5) * a - q[0]) < a and abs(z0 + (j + 0.5) * b - q[1]) < b for q in desvia)]
    rng.shuffle(vagos)
    for n, (i, j) in enumerate(vagos[:faltam]):
        u, v, w, t = x0 + i * a + 0.014, x0 + (i + 1) * a - 0.014, z0 + j * b + 0.014, z0 + (j + 1) * b - 0.014
        k.face([(u, y - 0.0075, w), (v, y - 0.0075, w), (v, y - 0.0075, t), (u, y - 0.0075, t)], 'Soot' if n % 3 else 'StoneDust')
        if n % 2 == 0:
            q = Vector(((u + v) / 2, y - 0.02, (w + t) / 2))
            fim = q + Vector((rng.uniform(-0.2, 0.2), -rng.uniform(0.4, 0.8), rng.uniform(-0.2, 0.2)))
            k.path([q + Vector((0, 0.04, 0)), q + Vector((0.05, -0.2, 0.02)), fim], 0.012, 5, 'ClothBlack')


def vigas(k, x0, x1, z0, z1, y, vao=3.2, alt=0.26, larg=0.28, cor='ConcreteDark'):
    longo = x1 - x0 >= z1 - z0
    comp = x1 - x0 if longo else z1 - z0
    n = max(1, round(comp / vao))
    for i in range(1, n):
        t = i / n
        if longo: k.box((x0 + comp * t, y - alt / 2 + 0.01, (z0 + z1) / 2), (larg, alt + 0.02, z1 - z0 + 0.04), cor)
        else: k.box(((x0 + x1) / 2, y - alt / 2 + 0.01, z0 + comp * t), (x1 - x0 + 0.04, alt + 0.02, larg), cor)


def mancha(k, x, y, z, w, h, cor, semente=1, yaw=None, sobe=0.007):
    rng = random.Random(semente)
    m = 12
    pts = []
    for i in range(m):
        a = math.tau * i / m
        q = rng.uniform(0.72, 1.08)
        pts.append((math.cos(a) * w / 2 * q, math.sin(a) * h / 2 * q))
    if yaw is None: k.face([(x + a, y + sobe, z - b) for a, b in pts], cor)
    else:
        with k.frame(x, y, z, yaw): k.face([(a, b, sobe) for a, b in pts], cor)


def escorrido(k, x, y, z, yaw, w, h, cor, semente=1, n=5):
    rng = random.Random(semente)
    with k.frame(x, y, z, yaw):
        for i in range(n):
            u = -w / 2 + (i + rng.uniform(0.2, 0.8)) * w / n
            l = rng.uniform(0.02, 0.07)
            c = h * rng.uniform(0.35, 1.0)
            k.face([(u - l, 0, 0.007), (u - l * 0.3, -c, 0.007), (u + l * 0.3, -c, 0.007), (u + l, 0, 0.007)], cor)


def papelada(k, x, y, z, r=1.4, n=8, semente=1):
    rng = random.Random(semente)
    feitos = []
    for _ in range(n * 6):
        if len(feitos) >= n: break
        a, q = rng.random() * math.tau, r * math.sqrt(rng.random())
        p = (x + math.cos(a) * q, z + math.sin(a) * q)
        if any(math.hypot(p[0] - f[0], p[1] - f[1]) < 0.37 for f in feitos): continue
        feitos.append(p)
        with k.frame(p[0], y + 0.013, p[1], rng.random() * 360): k.face([(-0.105, 0, -0.148), (-0.105, 0, 0.148), (0.105, 0, 0.148), (0.105, 0, -0.148)], 'Paper' if len(feitos) % 4 else 'EyeWhite')


def linha(k, pts, y, cor, larg=0.1):
    for a, b in zip(pts, pts[1:]):
        x0, x1 = sorted((a[0], b[0]))
        z0, z1 = sorted((a[1], b[1]))
        adesivo(k, x0 - larg / 2, x1 + larg / 2, z0 - larg / 2, z1 + larg / 2, y + 0.007, cor)


def faixa_perigo(k, x0, x1, z0, z1, y, passo=0.4):
    longo = x1 - x0 > z1 - z0
    n = max(2, round((x1 - x0 if longo else z1 - z0) / passo))
    for i in range(n):
        a, b = i / n, (i + 1) / n
        if longo: adesivo(k, x0 + (x1 - x0) * a, x0 + (x1 - x0) * b, z0, z1, y + 0.006, 'Hazard' if i % 2 else 'ClothBlack')
        else: adesivo(k, x0, x1, z0 + (z1 - z0) * a, z0 + (z1 - z0) * b, y + 0.006, 'Hazard' if i % 2 else 'ClothBlack')


def geral(p, parte):
    for nome, cor in rodapes.items(): rodape(p, parte(nome, '_moveis')[0], nome, cor)
    c = lambda nome, i=0: p.salas[nome].caixas[i]
    k = lambda nome: parte(nome, '_moveis')[0]
    q = c('cantina')
    xadrez(k('cantina'), q[0], q[1], q[4], q[5], a1, 1.0, 'Rust', 0.06, 1)
    q = c('saguao')
    moldura_piso(k('saguao'), 30.6, 42.6, 21.3, 29.5, t0, 'TimberRed', 0.24, 0.5)
    q = c('escritorios')
    forro(k('escritorios'), q[0], q[1], q[4], q[5], q[3], semente=3, desvia=((29.0, 10.8), (34.0, 14.6)))
    q = c('controle')
    moldura_piso(k('controle'), q[0], q[1], q[4] + 0.6, q[5], a1, 'LabTeal', 0.2, 0.4)
    forro(k('controle'), q[0], q[1], q[4], q[5], q[3], 1.4, semente=5, faltam=6, desvia=((-7.4, 6.6), (-1.6, 6.6), (4.6, 5.0)))
    q = c('calculo')
    forro(k('calculo'), q[0], q[1], q[4], q[5], q[3], 1.27, semente=6, faltam=4, desvia=((-21.0, 4.6), (-15.8, 7.4), (-20.5, 4.6)))
    q = c('dosimetria')
    forro(k('dosimetria'), q[0], q[1], q[4], q[5], q[3], 1.2, semente=7, faltam=3, desvia=((21.0, 5.4),))
    q = c('vestiario')
    xadrez(k('vestiario'), q[0], q[1], q[4], q[5], t0, 1.1, 'StoneDust', 0.08, 2)
    q = c('chuveiros')
    xadrez(k('chuveiros'), q[0], q[1], 7.3, q[5], t0, 0.62, 'WinterShade', 0.05, 3)
    q = c('laboratorio')
    xadrez(k('laboratorio'), q[0], q[1], q[4], q[5], a2, 1.1, 'WinterShade', 0.05, 4)
    q = c('diretor')
    adesivo(k('diretor'), 39.2, 43.2, 7.0, 11.4, a1 + 0.007, 'Velvet')
    moldura_piso(k('diretor'), 39.2, 43.2, 7.0, 11.4, a1 + 0.007, 'Brass', 0.07, 0.18)
    for nome, vao, alt in (('almox', 3.2, 0.3), ('oficina', 3.3, 0.3), ('bombas', 4.2, 0.4), ('residuos', 3.3, 0.24), ('cantina', 3.2, 0.24), ('laboratorio', 3.2, 0.24), ('quadros', 3.7, 0.24)):
        q = c(nome)
        vigas(k(nome), q[0], q[1], q[4], q[5], q[3], vao, alt)
    k0 = k('corredor0e')
    for z, cor in ((12.2, 'HullRed'), (12.42, 'LabTeal'), (12.64, 'Hazard')): linha(k0, [(23.6, z), (-6.3, z)], t0, cor)
    k1 = k('corredor0o')
    for z, cor in ((12.2, 'HullRed'), (12.42, 'LabTeal'), (12.64, 'Hazard')): linha(k1, [(-12.7, z), (-29.3, z)], t0, cor)
    k2 = k('corredor1e')
    linha(k2, [(23.6, 12.5), (-13.6, 12.5)], a1, 'LabTeal')
    k3 = k('acesso')
    faixa_perigo(k3, -11.4, -7.7, 12.9, 13.25, t0)
    faixa_perigo(k3, -11.4, -7.7, 1.7, 2.05, t0)
    for x in (-11.45, -7.65): linha(k3, [(x, 2.2), (x, 12.7)], t0, 'Hazard', 0.12)
    for nome, x, z, r, n in (('saguao', 36.4, 25.8, 1.8, 9), ('arquivo', 27.6, 25.6, 1.7, 12), ('escritorios', 32.4, 13.9, 2.4, 14), ('controle', 2.6, 6.2, 2.2, 10), ('calculo', -16.6, 5.0, 1.6, 9), ('corredor0e', 8.6, 12.6, 1.1, 6), ('dosimetria', 20.4, 8.2, 1.2, 6), ('diretor', 40.0, 13.4, 1.5, 7), ('laboratorio', -17.4, 11.0, 1.4, 7), ('reles', 1.6, 0.6, 1.4, 6)): papelada(k(nome), x, p.salas[nome].y0, z, r, n, int(x * 3))


def desgaste(p, parte):
    k = lambda nome: parte(nome, '_moveis')[0]
    piso = (('saguao', 39.4, 25.2, 1.9, 1.3, 'StoneDust'), ('corredor0e', 3.0, 13.3, 2.4, 0.9, 'FloorTile'), ('corredor0o', -20.4, 13.3, 2.2, 0.9, 'FloorTile'), ('oficina', -19.6, 5.2, 3.4, 2.0, 'Soot'), ('oficina', -15.0, 7.4, 1.6, 1.1, 'SlateDark'), ('almox', -36.0, 10.4, 2.0, 1.3, 'SlateDark'),
            ('controle', 5.8, 3.4, 2.0, 1.3, 'FloorTile'), ('corredor1e', 12.6, 13.3, 2.0, 0.9, 'FloorTile'), ('corredor1o', -18.0, 12.4, 2.0, 1.2, 'FloorTile'), ('ventilacao', 9.0, 3.2, 2.4, 1.6, 'Soot'), ('bombas', -14.0, 3.4, 3.4, 2.4, 'Soot'),
            ('residuos', -14.0, -16.0, 2.0, 1.6, 'Soot'), ('anel', 9.6, -12.0, 1.6, 2.2, 'Soot'), ('cabos', 7.2, 9.2, 2.2, 1.0, 'Soot'), ('lavanderia', 31.6, 14.6, 1.7, 1.1, 'FloorTile'))
    for n, (nome, x, z, w, h, cor) in enumerate(piso): mancha(k(nome), x, p.salas[nome].y0 + 0.004, z, w, h, cor, n + 2)
    paredes = (('corredor0e', -2.0, 2.3, 14.0, 180), ('corredor0o', -18.0, 1.6, 14.0, 180), ('corredor1e', 18.0, a1 + 1.4, 14.0, 180), ('escritorios', 37.3, a1 + 1.2, 8.8, 270), ('cantina', -40.0, a1 + 1.4, 11.6, 90), ('oficina', -21.4, 2.6, 10.7, 180), ('quadros', 4.3, 2.4, 8.2, 270), ('lavanderia', 25.0, 1.0, 14.4, 90),
               ('laboratorio', -14.4, a2 + 1.3, 3.0, 270), ('corredor2', -2.6, a2 + 1.4, 14.0, 180), ('controle', -12.0, a1 + 2.4, 7.4, 90), ('terraco', -29.7, a2 + 1.8, 4.6, 270), ('acesso', -7.1, 2.4, 9.4, 270),
               ('reles', -1.6, n1 + 1.6, -1.4, 0), ('vestiario', 34.0, 1.4, 7.6, 90))
    for n, (nome, x, y, z, yaw) in enumerate(paredes):
        moveis.usa(nome)
        tz.reboco(x, y, z, yaw, n + 1, w=(1.5, 1.1, 1.9)[n % 3], h=(1.0, 1.3, 0.9)[n % 3])
    for n, (nome, x, y, z, yaw, w, h, cor) in enumerate((('escritorios', 28.6, a1 + 0.9, 6.5, 0, 2.2, 0.8, 'StoneDust'), ('escritorios', 33.2, a1 + 0.9, 6.5, 0, 2.2, 0.8, 'StoneDust'), ('cantina', -40.0, a1 + 0.9, 3.6, 90, 2.2, 0.8, 'StoneDust'), ('cantina', -40.0, a1 + 0.9, 8.2, 90, 2.2, 0.8, 'StoneDust'), ('piscina', -42.0, 6.5, -13.3, 90, 4.0, 2.6, 'BossReserved01'), ('piscina', -42.0, 6.5, -5.1, 90, 4.0, 2.2, 'BossReserved01'),
                                                    ('piscina', -29.7, 6.5, -26.5, 0, 4.0, 2.4, 'BossReserved01'), ('reator', -16.0, 14.0, -12.0, 90, 5.0, 4.5, 'SteelGrayDark'), ('reator', -16.0, 20.0, -24.0, 90, 6.0, 6.0, 'SteelGrayDark'), ('reator', -4.0, 19.0, 0.4, 180, 9.0, 6.0, 'SteelGrayDark'), ('turbina', -20.4, 13.6, 14.4, 0, 9.0, 5.0, 'StoneDust'), ('turbina', -23.6, 5.4, 32.5, 180, 3.2, 2.6, 'StoneDust'),
                                                    ('corredor0e', 12.4, 3.2, 14.0, 180, 2.4, 1.2, 'StoneDust'), ('bombas', -22.5, n2 + 7.6, 1.0, 90, 5.0, 4.0, 'SlateDark'), ('bombas', -12.0, n2 + 7.6, -3.4, 0, 6.0, 4.0, 'SlateDark'), ('anel', 0.0, n1 + 2.5, -26.5, 0, 5.0, 1.6, 'SlateDark'), ('tunel', 18.0, n1 + 2.7, -21.5, 0, 6.0, 1.6, 'SlateDark'))): escorrido(k(nome), x, y, z, yaw, w, h, cor, n + 1, max(4, round(w * 1.8)))


def natureza():
    for n, (nome, x, y, z, yaw, h, luz_) in enumerate((('fenda', -18.0, n2, -8.0, 10, 0.5, False), 
                                                        ('tunel', 24.6, n1, -19.3, 180, 0.5, True), ('turbina', -13.4, t0, 23.4, 120, 0.8, False))):
        moveis.usa(nome)
        px.fungo(x, y, z, yaw, n + 1, n=3, h=h, cor='BossReserved05', luz='CoreBlue', aceso=luz_, pe_='WinterShade', terra='SlateDark', alcance=3.2)
    for n, (nome, x, y, z, yaw, r_, h) in enumerate((('saguao', 34.3, t0, 28.5, 0, 0.8, 0.22), ('turbina', -38.2, t0, 20.0, 30, 0.9, 0.35), ('turbina', -38.0, t0, 27.4, 70, 0.95, 0.4), ('terraco', -36.9, a2, 12.6, 20, 1.3, 0.35), ('terraco', -33.0, a2, 7.0, 90, 0.9, 0.3), ('cantina', -39.2, a1, 3.4, 0, 0.7, 0.25))):
        moveis.usa(nome)
        px.neve_monte(x, y, z, yaw, n + 30, r=r_, h=h)
