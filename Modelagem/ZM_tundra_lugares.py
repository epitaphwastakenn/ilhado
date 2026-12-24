import ZONAS_kit as zk
from ZM_tundra_obra import *
import ZM_props as px
import ZM_tundra_pecas as tz
import ZM_tundra_historias as th
from ZM_molde import encosta
from ZM_tundra_acabamento import adesivo, mancha, papelada, xadrez, faixa_perigo, vigas

partes = {}


def r(nome):
    if nome not in partes: partes[nome] = tuple(Kit(t + ';' + nome) for t in ('malha', 'brilho', 'vidro', 'cristal'))
    px.usar(*partes[nome])
    return partes[nome]


def abre():
    comeca('tundra')
    zera()
    partes.clear()
    Kit.pecas.clear()


def fim(arquivo, titulo, perigo, portao=False, inteiras=()):
    for kits in partes.values():
        for q in kits: q.bake(34 if q.name[0] in 'mc' else None)
    partes.clear()
    if 'sempoda' not in args(): poda(fora=('malha;a_', 'malha;marco_fora') + tuple(inteiras))
    fecha('tundra_d_' + arquivo, titulo, perigo, portao, 13)


def dobra(k, faces):
    marcas = k.bm.faces.layers.int.values()
    for f in faces:
        copia = k.bm.faces.new([k.bm.verts.new(q.co) for q in reversed(f.verts)])
        copia.material_index = f.material_index
        for m in marcas: copia[m] = f[m]


def neve(lista):
    for i, (x, z, r_, h, *e) in enumerate(lista): px.neve_monte(x, -0.02, z, i * 67, 40 + i, r=r_, h=h)


def cerca(k, a, b, alto=2.4, arame=True):
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    d = b - a
    n = max(1, round(d.length / 2.4))
    yaw = math.degrees(math.atan2(d.x, d.z)) - 90
    for i in range(n + 1):
        p = a + d * i / n
        k.tube((p.x, -0.3, p.z), (p.x, alto + 0.1, p.z), 0.045, None, 7, 'MetalPlateDark')
        k.blob((p.x, alto + 0.12, p.z), 0.06, 'MetalPlateDark', 0)
        if arame:
            for s in (-1, 1): k.tube((p.x, alto, p.z), (p.x + d.z / d.length * s * 0.28, alto + 0.32, p.z - d.x / d.length * s * 0.28), 0.02, None, 5, 'MetalPlateDark')
    for i in range(n):
        p = a + d * (i + 0.5) / n
        w = d.length / n
        with k.frame(p.x, 0, p.z, yaw):
            for y in (0.12, alto): k.tube((-w / 2, y, 0), (w / 2, y, 0), 0.022, None, 6, 'MetalLight')
            m = round(w / 0.24)
            for q in range(m):
                x0 = -w / 2 + q * w / m
                for s in (-1, 1):
                    altura = alto - 0.12
                    passos = max(1, round(altura / (w / m) / 4))
                    k.tube((x0 if s > 0 else x0 + w / m, 0.12, 0.006 * s), (x0 + w / m if s > 0 else x0, alto, 0.006 * s), 0.0055, None, 3, 'MetalLight', (False, False), False)
    if arame:
        for s in (-1, 1):
            lado = Vector((d.z, 0, -d.x)).normalized() * 0.28 * s
            for f in (0.5, 1.0): k.tube(tuple(a + lado * f + Vector((0, alto + 0.32 * f, 0))), tuple(b + lado * f + Vector((0, alto + 0.32 * f, 0))), 0.008, None, 4, 'MetalLight', smooth=False)
    s = Vector((d.z, 0, -d.x)).normalized() * 0.05
    k.solid(k.m, [p + s * q + Vector((0, y, 0)) for p in (a, b) for q in (-1, 1) for y in (0, alto)])


def queda():
    abre()
    k, g, v, c = r('queda')
    vala = [(-8.6, 6.3), (-6.0, 4.6)]
    rng = random.Random(3)
    for i, (x, z) in enumerate(vala):
        giro = -57
        a = math.radians(33)
        for s in (-1, 1):
            for q in range(3):
                t = (q - 1) * 1.0
                px_, pz_ = x + math.cos(a) * t + math.sin(a) * s * 1.35, z - math.sin(a) * t + math.cos(a) * s * 1.35
                k.rock(px_, -0.05, pz_, rng.uniform(0.35, 0.6), ('Soil', 'SlateRock', 'RootDark')[(i + q) % 3], i * 9 + q + (s > 0) * 4, False, 0.55)
        mancha(k, x, 0.02, z, 2.7, 2.2, 'Soil', i + 1)
    mancha(k, 0.4, 0.03, 0.4, 7.6, 6.4, 'Soot', 9)
    px.helicoptero_caido(0.6, 0, 0.2, 124, 1, cor='ClothOlive', tomba=14, detalhe=0.9)
    dobra(v, list(v.bm.faces))
    r('queda_posto')
    k, g, v, c = partes['queda_posto']
    px.container(7.6, 0, -4.4, -62, 1, comp=6.0, cor='LabWhite', portas=(100, 96), texto='SOCORRO 4', dentro='WinterShade')
    x0, z0 = 7.6, -4.4
    a = math.radians(-62)
    dentro_ = lambda dx, dz: (x0 + dx * math.cos(a) + dz * math.sin(a), z0 - dx * math.sin(a) + dz * math.cos(a))
    x, z = dentro_(-0.55, -1.6)
    px.maca(x, 0.17, z, -62, 2, tipo='campanha', cor='ClothOlive')
    q = dentro_(0.72, -0.65)
    px.caixote(q[0], 0.17, q[1], -58, 11, s=0.7, texto='SOCORRO')
    q = dentro_(0.74, 0.5)
    px.mala(q[0], 0.17, q[1], 20, 12, cor='LabWhite', estado='aberta')
    q = dentro_(0.55, -2.35)
    spot('caixa', q[0], 0.17, q[1], -62, tag='maleta')
    px.torre_luz(3.4, 0, -8.2, 20, 1, h=4.2, acesa=True, giro=200)
    px.gerador(5.6, 0, -9.0, 30, 2)
    f = px.esqueleto(-3.4, 0, -3.2, 40, 3, pose='bracos', roupa='soldado')
    px.esqueleto(4.4, 0, 3.4, 250, 4, pose='deitado', roupa='soldado', capacete='aco')
    px.sacos_areia([(8.6, 0, 3.6), (6.8, 0, 6.2), (3.8, 0, 7.4)], 1, fileiras=3)
    for i, (x, z, s) in enumerate(((-6.6, -4.6, 0.95), (-7.6, -3.9, 0.8), (-6.0, -5.9, 0.7))): px.caixote(x, 0, z, i * 33, i + 3, s=s, texto='SOCORRO' if i == 0 else '')
    px.barril(-5.0, 0, -7.0, 30, 5, cor='HullRed', simbolo='fogo')
    px.barril(-4.0, 0, -7.5, 80, 6, cor='HullRed', simbolo='fogo', deitado=True)
    for i, (x, z) in enumerate(((2.4, 10.2), (-2.4, 10.6))): px.cone(x, 0, z, i * 40, i, caido=i == 1)
    px.placa(-5.4, 0, 9.4, 25, 7, texto='NÃO POUSAR', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.13)
    neve(((-9.6, -1.4, 1.9, 0.6), (9.8, 0.6, 1.6, 0.5), (0.6, -10.4, 1.8, 0.55)))
    for x, z, raio, n, tag in ((-2.0, -6.4, 2.0, 2, 'zumbi'), (2.4, 6.0, 1.2, 1, 'lobo_mutante')): spot('toca', x, 0, z, 0, (raio, n, 0), tag)
    spot('sala', 0.0, 0.0, -7.6, 0, (8, 2, 4), 'Armory')
    spot('marca', 0, 0, 0, 0, (17, 1, 17), 'Gravel')
    spot('vista', 3.0, 1.7, 11.0, 195, (0, 0, 0), 'frente')
    fim('queda', 'Queda do Socorro 4', 1)
    return [('geral', (13, 8, 15), (0, 1, 0), 22), ('frente', (3, 1.7, 12), (0, 1.4, 0), 20), ('lado', (-11, 1.7, -6), (2, 1.2, 0), 20), ('container', (4.6, 1.7, -2.4), (8.8, 1.2, -5.0), 18, (7.6, 2.3, -4.4)), ('tras', (-6, 5, -12), (1, 1, 0), 22)]


def abrigo():
    abre()
    p = Planta(solo=-9.0)
    p.massa(-5.9, 5.9, -6.2, 6.4, -0.5, 3.32, 'Concrete', 'Concrete')
    est = dict(parede='Concrete', faixa=('PaintGreen', 1.2), piso='ConcreteDark', teto='Concrete')
    y = 0.15
    p.sala('hall', -1.3, 1.3, 1.0, 5.9, y, 2.7, **est)
    p.sala('quarto', -5.5, 5.5, -2.6, 0.7, y, 2.9, **est)
    p.sala('mantimentos', -5.5, -0.2, -5.9, -2.9, y, 2.7, **est)
    p.sala('maquinas', 0.1, 5.5, -5.9, -2.9, y, 2.7, **est)
    p.sala('radio', 1.6, 5.5, 1.0, 5.4, y, 2.7, **est)
    va = p.vao
    va('z', 0.0, 6.15, 1.8, 2.3, y, 'porta', 'MetalPlateDark')
    va('z', 0.0, 0.85, 1.6, 2.3, y, 'livre', 'MetalPlateDark')
    va('z', -3.0, -2.75, 1.2, 2.2, y, 'livre', 'MetalPlateDark')
    va('z', 3.2, -2.75, 1.2, 2.2, y, 'livre', 'MetalPlateDark')
    va('z', 3.6, 0.85, 1.2, 2.2, y, 'livre', 'MetalPlateDark')
    va('x', 5.75, -4.4, 1.2, 2.2, y, 'livre', 'MetalPlateDark')
    ergue(p, 'a_', 'marco_fora')
    k, g, v, c = r('abrigo')
    kv = partes['abrigo'][2]
    for n, q in enumerate(p.vaos):
        moldura(k, q)
        x, _, z = q.centro
        reto = 90 if q.eixo == 'x' else 0
        if n == 0: spot('folha', x, y + 0.012, z, reto, (q.largura - 0.14, q.altura - 0.08, 0), 'metal')
        else: spot('passa', x, y, z, reto, (q.largura - 0.16, q.altura - 0.08, q.fundo + 1.2), 'vao')
    t = Kit('terra;cobertura_morro')
    lados, aneis = 44, (13.0, 12.2, 11.0, 9.8, 8.7, 7.4, 5.4, 2.8)
    altos = (-0.35, 0.05, 1.0, 2.2, 3.45, 3.98, 4.12, 4.2)
    corta = lambda x, z: z > 6.16
    grade = {}
    for i, (q, h) in enumerate(zip(aneis, altos)):
        for s in range(lados):
            a = math.tau * s / lados
            x, z = math.sin(a) * q, math.cos(a) * q
            grade[i, s] = (x, h + (0.1 * noise.noise(Vector((x * 0.5, z * 0.5, 3))) if 0.5 < h < 4 else 0), z)
    recorte = lambda pol: _recorta(pol, 6.12)
    lateral = lambda pol: _fende(pol)
    for i in range(len(aneis) - 1):
        for s in range(lados):
            quad = [grade[i, s], grade[i, (s + 1) % lados], grade[i + 1, (s + 1) % lados], grade[i + 1, s]]
            for tri in ((quad[0], quad[1], quad[2]), (quad[0], quad[2], quad[3])):
                for pol in lateral(recorte(list(tri))):
                    if len(pol) > 2: _face(t, pol)
    for s in range(lados):
        for pol in lateral(recorte([grade[len(aneis) - 1, s], grade[len(aneis) - 1, (s + 1) % lados], (0, 4.22, 0)])):
            if len(pol) > 2: _face(t, pol)
    t.bake()
    shell(None, 'cobertura_morro')
    capas.append((-9.0, 9.0, -9.0, 6.0, 3.9))
    topo = lambda x: 4.75 if abs(x) < 2.6 else 4.75 - (abs(x) - 2.6) * 0.5
    for s in (-1, 1):
        degr = [(1.0, 2.6, 4.75), (2.6, 4.6, 4.5), (4.6, 6.6, 4.05), (6.6, 8.4, 3.3), (8.4, 10.0, 2.2), (10.0, 11.2, 1.1)]
        for a, b, h in degr: k.box((s * (a + b) / 2, h / 2 - 0.2, 6.3), (b - a + 0.004, h + 0.4, 0.42), 'Concrete', solid=True)
        for a, b, h in degr: k.box((s * (a + b) / 2, h + 0.06, 6.3), (b - a + 0.06, 0.14, 0.56), 'ConcreteDark', bevel=0.02)
        k.box((s * 1.7, 1.35, 7.0), (0.36, 2.9, 1.1), 'Concrete', bevel=0.03, solid=True)
    k.box((0, 3.63, 6.3), (2.02, 2.24, 0.42), 'Concrete', solid=True)
    k.box((0, 4.81, 6.3), (2.06, 0.14, 0.56), 'ConcreteDark', bevel=0.02)
    k.box((0, 2.95, 7.0), (4.2, 0.34, 1.5), 'ConcreteDark', bevel=0.04, solid=True)
    letreiro(k, 'ABRIGO 3', 0, 3.42, 6.52, 0, 0.62, 'Hazard')
    laje(k, -1.5, 1.5, 6.42, 8.4, 0.12, 0.4, 'ConcreteDark')
    k.box((0.0, 0.02, 8.75), (3.0, 0.1, 0.7), 'ConcreteDark', solid=True)
    for s in (-1, 1): k.box((8.6, 1.14, -4.4 + s * 0.86), (5.3, 2.62, 0.28), 'Concrete', solid=True)
    k.box((8.6, 2.44, -4.4), (5.34, 0.24, 2.04), 'ConcreteDark', solid=True)
    k.box((8.6, 0.0, -4.4), (5.24, 0.28, 1.5), 'ConcreteDark', solid=True)
    for s in (-1, 1): k.box((11.3, 1.2, -4.4 + s * 1.0), (0.4, 2.8, 0.44), 'ConcreteDark', bevel=0.03, solid=True)
    k.box((11.3, 2.66, -4.4), (0.4, 0.34, 1.6), 'ConcreteDark', bevel=0.03)
    spot('passa', 8.4, 0.14, -4.4, 90, (1.2, 2.0, 4.6), 'saida')
    encosta(tz.cabides, -1.3, y + 1.7, 3.9, 90, 21, w=1.8, n=5, vazios=(1, 3))
    th.fila(-1.05, y, 3.3, 0, 22, tipo='botas', n=3, passo=0.4)
    encosta(tz.cartaz, 1.3, y + 1.6, 4.3, 270, 23, texto='FECHE A PORTA', sub='DEPOIS CONTE QUEM ENTROU', desenho='olho', cor='HullRed')
    encosta(th.risquinhos, 1.3, y + 1.45, 2.4, 270, 24, dias=23, cor='ClothBlack')
    encosta(px.beliche, -1.3, y, -2.6, 0, 1, manta='ClothOlive')
    encosta(px.beliche, -5.5, y, -0.9, 90, 5, manta='ClothOlive')
    encosta(px.beliche, 1.4, y, -2.6, 0, 6, manta='ClothKhaki')
    tz.mesa_cantina(4.2, y, -1.0, 90, 3, w=1.6, posta=2)
    encosta(px.quadro_avisos, -2.0, y + 1.5, 0.7, 180, 3, titulo='REGRAS DO ABRIGO')
    encosta(px.prateleira_industrial, -4.4, y, -5.9, 0, 4, cheia=0.7)
    encosta(px.prateleira_industrial, -2.2, y, -5.9, 0, 5, cheia=0.6)
    spot('caixa', -4.8, y, -3.6, 90, tag='maleta')
    px.gerador(1.7, y, -4.85, 90, 3, ligado=True)
    encosta(tz.quadro_eletrico, 4.0, y, -5.9, 0, 6, n=2, tensao='220 V')
    encosta(px.cilindro_gas, 0.1, y, -3.6, 90, 1, n=2)
    f = px.mesa_escritorio(4.9, y, 3.4, 270, 7, itens=('livre', 'papel', 'telefone'), w=1.6)
    px.cadeira(4.05, y, 3.4, 90, 4)
    px.esqueleto(4.065, y, 3.4, 90, 6, pose='mesa', roupa='soldado', assento=0.45)
    tz.armario_rele(3.4, y, 5.1, 180, 4, n=2)
    for x, z, yaw, alc, fo, pi in ((0.0, 3.4, 90, 6, 1.6, 0.75), (-1.0, -0.9, 0, 9, 2.0, 0.1), (-2.8, -4.4, 0, 6, 1.6, 0.2), (3.4, 3.0, 0, 6, 1.7, 0.1)): tz.calha(x, y + (2.7 if z > 1 or z < -3 else 2.9), z, yaw, 1, alcance=alc, forca=fo, pisca=pi, haste=0.06)
    px.lampada_emergencia(5.5, y + 2.2, -3.6, 270, 1, alcance=5, forca=1.6)
    papelada(k, -2.4, y, -1.0, 1.2, 7, 4)
    mancha(k, 3.2, y, -3.9, 1.2, 0.8, 'SlateDark', 3)
    faixa_perigo(k, -0.85, 0.85, 7.7, 8.0, 0.12)
    for x, z, h in ((-6.4, -4.0, 1.5), (4.0, -7.4, 1.4)):
        alto = 4.0
        k.tube((x, 2.0, z), (x, alto + 1.0, z), 0.16, None, 10, 'MetalPlateDark')
        k.path([(x, alto + 0.98, z), (x, alto + 1.2, z), (x + 0.2, alto + 1.32, z), (x + 0.42, alto + 1.22, z), (x + 0.44, alto + 1.0, z)], 0.16, 10, 'MetalPlateDark')
    px.sacos_areia([(3.0, 0, 8.6), (5.6, 0, 9.2), (7.6, 0, 8.4)], 2, fileiras=3)
    px.barreira_concreto(-4.6, 0, 9.2, 12, 2)
    px.esqueleto(-3.2, 0, 7.9, 100, 8, pose='bracos', roupa='operario')
    px.mala(2.6, 0, 9.9, 30, 2, cor='ClothRed')
    spot('toca', -2.6, y, -0.8, 0, (1.0, 1, 0), 'zumbi')
    spot('toca', 4.0, 0, 10.6, 0, (1.2, 1, 0), 'corredor')
    spot('sala', -2.8, y, -4.4, 0, (4.4, 2, 2.2), 'Tools')
    spot('sala', 0.0, y, -0.9, 0, (9.6, 2, 2.6), 'Bedroom')
    spot('sombra', 0, 1.9, 0, 0, (13, 6, 14))
    spot('vista', 0.6, 1.7, 12.4, 180, (0, 0, 0), 'frente')
    for i, (x, z) in enumerate(((-9.0, 10.6 - 2.4), (9.8, 9.6 - 2.6))): spot('marca', x, 0, z, 0, (3, 1, 3), 'Gravel')
    fim('abrigo', 'Abrigo 3', 1)
    return [('geral', (12, 9, 17), (0, 1, 0), 22), ('frente', (1, 1.7, 12.6), (0, 1.8, 4), 20), ('hall', (0.4, 1.8, 5.4), (0, 1.5, -2), 16), ('quarto', (5.0, 1.8, 0.2), (-5, 1.2, -1.6), 15), ('quarto2', (-5.0, 1.8, 0.2), (5, 1.2, -1.6), 15), ('mant', (-0.6, 1.8, -3.3), (-5, 1.2, -5.6), 15), ('maq', (5.0, 1.8, -3.3), (0.6, 1.2, -5.6), 15), ('radio', (2.0, 1.8, 1.4), (5.0, 1.2, 4.8), 15), ('saida', (14, 2.0, -7), (8, 1.4, -4.4), 20), ('tras', (-10, 7, -14), (0, 1, 0), 22)]


def _face(t, pol):
    f = t.face(pol, 'Dirt', True)
    f.normal_update()
    if f.normal.y < 0: f.normal_flip()


def _corta(pol, d):
    saida = []
    for a, b in zip(pol, pol[1:] + pol[:1]):
        x, y = d(a), d(b)
        if x >= 0: saida.append(a)
        if (x >= 0) != (y >= 0):
            q = x / (x - y)
            saida.append(tuple(a[i] + (b[i] - a[i]) * q for i in range(3)))
    return saida


def _recorta(pol, z): return _corta(pol, lambda p: z - p[2])


def _fende(pol):
    if not pol: return []
    fora = _corta(pol, lambda p: 8.45 - p[0])
    resto = _corta(pol, lambda p: p[0] - 8.45)
    return [q for q in (fora, _corta(resto, lambda p: p[2] + 3.42), _corta(resto, lambda p: -5.38 - p[2])) if len(q) > 2]


def subestacao():
    abre()
    k, g, v, c = r('patio')
    k.box((0, -0.12, -1.0), (17.0, 0.36, 15.0), 'ConcreteDark', bevel=0.04, solid=True)
    y = 0.06
    for i, (x, z, yaw, cor) in enumerate(((-4.6, -3.4, 0, 'LabTeal'), (0.4, -3.4, 0, 'LabTeal'))):
        f = tz.trafo(x, y, z, yaw, i + 1, cor=cor, ligado=i == 0)
        for q in range(3):
            p = Vector(f.ponto('fase%d' % q))
            k.path([p, p + Vector((0, 0.5, 0)), (p.x, 4.4, p.z - 0.5), (p.x, 5.75, -5.9)], 0.026, 6, 'MetalDark')
    for x in (-7.4, 3.2):
        for s in (-1, 1): k.tube((x + s * 0.55, 0, -5.9), (x + s * 0.12, 6.2, -5.9), 0.09, 0.07, 6, 'MetalPlateDark', solid=True)
        for h in (1.2, 2.6, 4.0, 5.2):
            w = 0.55 - 0.43 * h / 6.2
            k.tube((x - w, h, -5.9), (x + w, h, -5.9), 0.04, None, 5, 'MetalPlateDark')
        for h in (0.3, 1.8, 3.2, 4.5):
            w0, w1 = 0.55 - 0.43 * h / 6.2, 0.55 - 0.43 * (h + 0.9) / 6.2
            k.tube((x - w0, h, -5.9), (x + w1, h + 0.9, -5.9), 0.03, None, 5, 'MetalPlateDark')
    trelica(k, (-8.0, 6.5, -5.9), (3.8, 6.5, -5.9), 0.62, 'MetalPlateDark', 10, 0.045)
    for x in (-5.1, -4.6, -4.1, -0.1, 0.4, 0.9):
        perfil = [(0.03, 0.0)]
        for q in range(4): perfil += [(0.045, -0.04 - q * 0.08), (0.1, -0.06 - q * 0.08), (0.045, -0.1 - q * 0.08)]
        for (r0, y0), (r1, y1) in zip(perfil, perfil[1:]): k.tube((x, 5.84 + y0 * 0.36, -5.9), (x, 5.84 + y1 * 0.36, -5.9), max(0.02, r0), max(0.02, r1), 8, 'CharMouth', (True, True))
    x, z = 5.4, 2.6
    p = Planta(solo=-9.0)
    p.massa(2.4, 8.4, -0.6, 4.8, -0.24, 3.3, 'Brick', 'ConcreteDark', ('ConcreteDark', 0.5))
    p.sala('cabine', 2.65, 8.15, -0.35, 4.55, y + 0.09, 2.85, parede='PlasterMint', faixa=('LabTeal', 1.2), piso='StoneDust', teto='Concrete')
    p.vao('z', 4.2, 4.68, 1.4, 2.3, y + 0.09, 'porta', 'MetalPlateDark')
    p.vao('x', 2.52, 1.4, 1.3, 2.25, y + 0.09, 'livre', 'MetalPlateDark')
    p.vao('z', 6.7, 4.68, 1.5, 1.1, 1.15, 'janela', 'MetalPlateDark')
    p.vao('x', 8.28, 2.0, 1.6, 1.1, 1.15, 'janela', 'MetalPlateDark')
    ergue(p, 'a_', 'marco_fora')
    q, qg, qv, qc = r('cabine')
    for n, w in enumerate(p.vaos):
        a, _, b = w.centro
        reto = 90 if w.eixo == 'x' else 0
        if w.tipo == 'janela':
            janela(q, qv, w, semente=n + 3)
            continue
        moldura(q, w)
        if n == 0: spot('folha', a, y + 0.102, b, 0, (w.largura - 0.14, w.altura - 0.08, 0), 'metal')
        else: spot('passa', a, y + 0.09, b, reto, (w.largura - 0.16, w.altura - 0.08, 1.6), 'vao')
    yy = y + 0.09
    encosta(tz.quadro_eletrico, 5.4, yy, -0.35, 0, 7, n=5, abertos=(3,))
    f = px.mesa_escritorio(7.6, yy, 2.9, 270, 8, itens=('papel', 'telefone', 'luminaria_acesa'))
    px.cadeira(6.7, yy, 2.9, 70, 4, caida=False)
    px.esqueleto(4.0, yy, 2.4, 30, 9, pose='bracos', roupa='operario')
    encosta(px.placa, 8.15, 2.35, 0.5, 270, 3, texto='6 KV', simbolo='raio', cor='Hazard', letra='Black', h=0.14)
    tz.calha(5.4, yy + 2.85, 2.2, 0, 2, alcance=8, forca=1.9, pisca=0.75, haste=0.06)
    spot('caixa', 7.2, yy, 0.95, 270, tag='maleta')
    q.box((5.4, 3.38, 2.1), (6.5, 0.2, 5.9), 'ConcreteDark', bevel=0.04, solid=True)
    q.box((5.4, 3.55, 2.1), (5.9, 0.16, 5.3), 'Snow', bevel=0.06)
    r('patio')
    for i in range(4):
        x = -6.8 + i * 1.5
        k.box((x, y + 0.3, 2.6), (0.9, 0.6, 1.3), 'ConcreteDark', bevel=0.03, solid=True)
        k.box((x, y + 1.0, 2.6), (0.7, 0.8, 1.1), 'SteelGrayLight', bevel=0.03)
        for w in (-0.3, 0.3):
            k.tube((x, y + 1.36, 2.6 + w), (x, y + 1.82, 2.6 + w), 0.042, None, 8, 'CharMouth')
            for h in range(3): k.tube((x, y + 1.4 + h * 0.13, 2.6 + w), (x, y + 1.48 + h * 0.13, 2.6 + w), 0.09, 0.06, 8, 'CharMouth')
            k.tube((x, y + 1.78, 2.6 + w), (x, y + 1.93, 2.6 + w), 0.034, None, 7, 'Brass')
    for w in (-0.3, 0.3): k.tube((-6.8, y + 1.892, 2.6 + w), (-2.3, y + 1.892, 2.6 + w), 0.031, None, 6, 'Brass')
    px.placa(-1.2, 0, 9.0, 0, 4, texto='SUBESTAÇÃO NORTE', simbolo='raio', cor='Hazard', letra='Black', montagem='poste', h=0.16)
    e = 9.2
    cerca(k, (-9.4, -8.6), (9.4, -8.6))
    cerca(k, (-9.4, 6.9), (-9.4, -8.6))
    cerca(k, (9.4, -8.6), (9.4, 6.9))
    cerca(k, (-9.4, 6.9), (-1.6, 6.9))
    cerca(k, (2.0, 6.9), (9.4, 6.9))
    for x in (-1.6, 2.0): k.box((x, 1.35, 6.9), (0.16, 2.9, 0.16), 'Hazard', bevel=0.02, solid=True)
    spot('passa', 0.2, 0, 6.9, 0, (3.0, 2.2, 2.4), 'portao')
    with k.frame(2.12, 0, 7.05, -74):
        for h in (0.2, 1.3, 2.4): k.box((1.7, h, 0), (3.3, 0.07, 0.05), 'MetalPlateDark')
        for u in (0.05, 1.7, 3.33): k.box((u, 1.3, 0), (0.07, 2.27, 0.06), 'MetalPlateDark')
        for i in range(14):
            for s in (-1, 1): k.tube((0.1 + i * 0.23 if s > 0 else 0.33 + i * 0.23, 0.22, 0.006 * s), (0.33 + i * 0.23 if s > 0 else 0.1 + i * 0.23, 2.38, 0.006 * s), 0.0055, None, 3, 'MetalLight', (False, False), False)
        k.solid(k.m, [(u, h, w) for u in (0, 3.36) for h in (0.1, 2.45) for w in (-0.04, 0.04)])
    tz.carretel(-7.6, y, -0.2, 20, 5, deitado=True)
    tz.carretel(-6.4, 0.0, 9.2, 60, 6)
    px.barril(-8.2, y, 5.6, 0, 7, cor='ClothBlue', simbolo='')
    px.barril(-7.5, y, 5.9, 40, 8)
    px.esqueleto(-1.8, y, 0.4, 210, 10, pose='deitado', roupa='operario')
    tz.poca(-4.2, y, -1.4, 0, 9, r=1.1, cor='ClothBlack', borda='Soot')
    mancha(k, 0.6, y + 0.004, -1.6, 3.4, 2.2, 'Soot', 8)
    px.holofote(-8.4, y, -7.2, 40, 1, tipo='chao', alcance=11, forca=2.4)
    neve(((7.2, -5.0, 1.8, 0.6), (-8.0, -5.4, 1.2, 0.45), (0.4, 11.0, 1.4, 0.35), (-3.0, -10.6, 1.8, 0.5)))
    spot('toca', -3.0, y, 0.9, 0, (1.4, 2, 0), 'zumbi')
    spot('toca', 4.6, y, -5.6, 0, (1.2, 1, 0), 'liquidador')
    spot('sala', 5.4, yy, 2.1, 0, (5.0, 2, 4.2), 'Tools')
    spot('sala', -5.0, y, 0.6, 0, (6, 1, 3), 'Deadzone')
    spot('sombra', 5.4, 1.8, 2.1, 0, (7, 5, 7))
    spot('vista', 0.6, 1.7, 12.4, 180, (0, 0, 0), 'frente')
    fim('subestacao', 'Subestação Norte', 2)
    return [('geral', (13, 9, 15), (0, 1, -1), 22), ('frente', (0.4, 1.7, 12), (0, 2.2, 0), 18), ('patio', (-8.4, 1.7, 5.4), (0, 1.8, -4), 18), ('cabine', (3.0, 1.9, 4.2), (7.6, 1.2, 0.2), 15), ('cabine2', (7.8, 1.9, 4.2), (3.0, 1.2, 0.2), 15), ('tras', (-10, 7, -13), (0, 1, 0), 22)]


def portaria():
    abre()
    k, g, v, c = r('marco_portal')
    zf = 3.2
    for s in (-1, 1):
        k.box((s * 4.3, 2.75, zf), (0.9, 5.7, 0.9), 'Concrete', bevel=0.06, solid=True)
        k.box((s * 4.3, 0.57, zf), (1.1, 1.3, 1.1), 'Hazard', bevel=0.06)
        for q in range(3): k.box((s * 4.3, 0.2 + q * 0.42, zf + 0.558), (1.1, 0.16, 0.014), 'ClothBlack', (0, 0, 0))
    k.box((0, 5.5, zf), (9.8, 1.0, 0.7), 'ConcreteDark', bevel=0.05, solid=True)
    k.box((0, 5.5, zf + 0.37), (7.4, 0.82, 0.08), 'LabTeal', bevel=0.02)
    letreiro(k, 'USINA AURORA', 0, 5.22, zf + 0.405, 0, 0.56, 'EyeWhite')
    k.box((0, 6.02, zf), (9.6, 0.16, 0.6), 'Snow', bevel=0.05)
    for s in (-1, 1):
        k.box((s * 4.3, 4.35, zf + 0.46), (0.62, 0.62, 0.05), 'Hazard', bevel=0.01)
        with k.frame(s * 4.3, 4.35, zf + 0.49): trefoil(k, 0.24, 'Black')
        g.blob((s * 4.3, 6.3, zf), 0.15, 'Red', 1)
        k.tube((s * 4.3, 6.0, zf), (s * 4.3, 6.2, zf), 0.1, 0.13, 8, 'MetalDark')
    spot('luz', 0, 5.0, zf + 1.4, 25, (11, 2.6, 1.0), 'Flash')
    r('marco_portal')
    px.placa(0, 5.0, zf + 0.0, 0, 1, texto='SEU FILTRO DURA 3 MINUTOS', simbolo='mascara', cor='Hazard', letra='Black', h=0.24, montagem='teto', haste=0.42)
    p = Planta(solo=-9.0)
    y = 0.15
    p.massa(-10.6, -4.9, -5.2, 1.6, -0.3, 3.25, 'Concrete', 'ConcreteDark', ('LabTeal', 0.9))
    p.sala('guarita', -10.35, -5.15, -4.95, 1.35, y, 2.8, parede='PlasterMint', faixa=('LabTeal', 1.2), piso='StoneDust', teto='PlasterWhite')
    p.vao('x', -5.02, -3.4, 1.3, 2.25, y, 'porta', 'MetalPlateDark')
    p.vao('x', -5.02, -0.6, 2.4, 1.2, 1.1, 'janela', 'MetalPlateDark')
    p.vao('z', -7.6, 1.48, 2.6, 1.2, 1.1, 'janela', 'MetalPlateDark')
    p.vao('z', -7.6, -5.08, 1.6, 1.1, 1.2, 'janela', 'MetalPlateDark')
    ergue(p, 'a_', 'marco_fora')
    q, qg, qv, qc = r('guarita')
    for n, w in enumerate(p.vaos):
        a, _, b = w.centro
        if w.tipo == 'janela':
            janela(q, qv, w, semente=n + 5)
            continue
        moldura(q, w)
        spot('folha', a, y + 0.012, b, 90, (w.largura - 0.14, w.altura - 0.08, 0), 'metal')
    q.box((-7.75, 3.35, -1.8), (6.3, 0.22, 7.4), 'ConcreteDark', bevel=0.04, solid=True)
    q.box((-7.75, 3.54, -1.8), (5.7, 0.18, 6.8), 'Snow', bevel=0.07)
    f = px.mesa_escritorio(-5.75, y, -0.5, 270, 9, w=1.8, itens=('livre', 'telefone', 'caneca', 'prancheta'))
    px.computador_antigo(*f.ponto('computador'), 270, 5, ligado=True)
    px.cadeira_giratoria(-6.65, y, -0.5, 80, 6)
    encosta(px.armario_metal, -10.35, y, -3.4, 90, 6, n=4, cor='ClothOlive', portas='ffaf')
    encosta(px.arquivo_gaveta, -9.6, y, 1.35, 180, 6, n=2, cor='PaintGreen')
    encosta(tz.relogio_parede, -10.35, 2.3, -0.8, 90, 2, hora=3, minuto=12)
    encosta(tz.extintor, -5.15, 1.05, -2.3, 270, 2)
    spot('caixa', -8.0, y, -4.3, 0, tag='maleta')
    tz.calha(-7.75, y + 2.8, -1.8, 90, 3, alcance=8, forca=1.9, pisca=0.2, haste=0.06)
    r('patio')
    pt = partes['patio'][0]
    with pt.frame(3.5, 0, 0.2):
        pt.box((0, 0.55, 0), (0.44, 1.1, 0.44), 'Hazard', bevel=0.03, solid=True)
        pt.box((0, 1.13, 0), (0.5, 0.08, 0.5), 'MetalDark', bevel=0.015)
        with pt.frame(-0.1, 1.0, 0.3, 0, 0, -58):
            for i in range(8): pt.box((-0.36 - i * 0.7, 0, 0), (0.7, 0.13, 0.07), 'HullRed' if i % 2 else 'EyeWhite')
        pt.box((0.35, 0.98, 0.3), (0.5, 0.3, 0.16), 'MetalDark', bevel=0.02)
    px.barreira_concreto(-3.9, 0, 9.4, 10, 1)
    px.barreira_concreto(3.9, 0, 7.4, -6, 2)
    px.barreira_concreto(-3.0, 0, -7.6, 8, 3, quebrada=True)
    px.sacos_areia([(5.4, 0, 6.4), (7.6, 0, 6.6), (9.2, 0, 5.4)], 3, fileiras=4)
    px.torre_luz(8.4, 0, 8.2, 220, 2, h=4.4, acesa=True)
    antes = set(pt.bm.faces)
    px.carro_queimado(8.0, 0, -2.2, 172, 1, modelo='caminhao', queimado=False, cor='ClothOlive', detalhe=0.75, batida=0.0)
    dobra(pt, [f for f in pt.bm.faces if f not in antes and pt.slots[f.material_index] in ('Black', 'Soot')])
    for i, (x, z) in enumerate(((-6.2, 5.4), (-7.0, 5.0), (-6.4, 6.3))): px.barril(x, 0, z, i * 60, i + 9, cor=('MechaYellow', 'HullRed', 'MechaYellow')[i], simbolo=('trevo', 'fogo', 'trevo')[i], deitado=i == 2)
    for i, (x, z, cor) in enumerate(((1.9, 10.6, 'ClothRed'), (-1.7, 11.3, 'Leather'), (2.4, -4.6, 'ClothNavy'), (-3.7, -10.0, 'ClothGreen'))): px.mala(x, 0, z, i * 75, i + 3, cor=cor, estado='aberta' if i == 1 else 'deitada')
    px.esqueleto(-3.4, 0, 6.4, 160, 11, pose='bracos', roupa='guarda')
    px.esqueleto(5.2, 0, -7.6, 60, 12, pose='deitado', roupa='operario', cor='HazmatSuit')
    for i, (x, z) in enumerate(((-2.9, 5.6), (2.8, 5.2), (2.7, -1.0))): px.cone(x, 0, z, i * 50, i, caido=i == 2)
    neve(((-10.4, 4.6, 1.4, 0.5), (10.6, 3.2, 1.3, 0.45), (6.2, -9.4, 1.8, 0.5), (-7.6, -8.2, 1.9, 0.55)))
    spot('toca', 5.4, 0, -9.8, 0, (1.4, 1, 0), 'zumbi')
    spot('toca', -7.4, 0, 8.6, 0, (1.4, 1, 0), 'zumbi')
    spot('sala', -7.75, y, -1.8, 0, (4.6, 3, 5.6), 'Armory')
    spot('sombra', -7.75, 1.9, -1.8, 0, (6.6, 4.6, 7.6))
    spot('passa', 0, 0, zf, 0, (4.4, 3.4, 5.0), 'estrada')
    spot('marca', 0, 0, 0, 0, (7, 0, 24), 'Gravel')
    spot('vista', 0.4, 1.7, 12.4, 180, (0, 0, 0), 'frente')
    fim('portaria', 'Portaria da Aurora', 0, True, ('malha;patio',))
    return [('geral', (13, 8, 15), (0, 1.5, 0), 22), ('frente', (0.4, 1.7, 13), (0, 3.0, 0), 18), ('dentro', (0.4, 1.7, -11), (0, 2.6, 2), 18), ('guarita', (-5.6, 1.8, 1.0), (-10, 1.2, -4.6), 15), ('guarita2', (-10.0, 1.8, 1.0), (-5.4, 1.2, -4.4), 15), ('lado', (12, 2, -9), (0, 2, 2), 20)]


lugares = {'queda': queda, 'abrigo': abrigo, 'subestacao': subestacao, 'portaria': portaria}


def preparar():
    for m in bpy.data.materials: m.use_backface_culling = True
    for o in bpy.context.scene.objects:
        if o.type != 'EMPTY' or not o.name.startswith('luz;'): continue
        campos = o.name.split(';')
        data = bpy.data.lights.new('p', 'POINT')
        data.energy, data.shadow_soft_size, data.use_shadow = float(campos[4]) * float(campos[3]) * 13, 0.3, False
        data.color = tuple(linear(q) for q in palette.get(campos[1], (255, 255, 255)))
        luz_ = bpy.data.objects.new('p', data)
        luz_.location = o.location
        bpy.context.scene.collection.objects.link(luz_)


if __name__ == '__main__':
    pedidos = [a for a in args() if a in lugares] or list(lugares)
    for nome in pedidos:
        vistas = lugares[nome]()
        if 'foto' in args():
            preparar()
            fotos('peq_' + nome, vistas, size=(900, 540))
