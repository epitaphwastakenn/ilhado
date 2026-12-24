import ZM_ilha_fundo
import ZM_ilha_denso
from ZM_props import *
from ZM_ferro import *
from ZM_ilha_planta import *


def marcas(o):
    for sala_, x, z, yaw, y in (('seguranca', 11.2, 31.0, 180, t0), ('camara_fria', -24.9, 31.0, 180, t0), ('farmacia', -29.3, 1.2, 90, t0), ('necroterio', -31.1, -13.4, 0, t0), ('almoxarifado', -29.3, -13.2, 0, t0), ('hastes', -3.2, -31.2, 0, t0),
                                ('forca', 36.8, -11.2, 0, t0), ('oficina', 36.8, 5.1, 0, t0), ('dorm_a', -13.1, 31.0, 180, t1), ('gerencia', 11.2, 31.0, 180, t1), ('controle', -13.2, 16.6, 180, t1), ('lama', -21.2, -31.2, 0, t0),
                                ('arquivo', -19.2, -24.8, 0, s1), ('laboratorio', 10.2, -21.3, 0, s1), ('eletrica', 5.2, 16.8, 180, s1), ('doca', 31.3, 5.4, 270, s1), ('bombas', -31.3, 13.6, 180, s2), ('cisterna', 37.3, 0, 270, s2),
                                ('mergulho', 9.7, -21.8, 0, s2), ('noite', -12.3, 19.8, 180, s2)): spot('caixa', x, y + 0.01, z, yaw, tag='maleta')
    spot('caixa', 12.9, s3 + 0.01, 10.1, 0, tag='nucleo')
    for x, z, yaw, y in ((-23.1, 1.4, 90, t0), (25.2, -17.3, 0, s1), (10.2, 22.2, 180, s3)): spot('caixa', x, y + 0.01, z, yaw, tag='medica')
    for x, z, yaw, y in ((-19.4, -29.6, 90, s1), (-9.6, -29.6, 270, s1), (-11.4, 29.9, 180, s2), (-3.9, 21.4, 0, s2), (0.9, 21.4, 0, s2)): spot('caixa', x, y + 0.01, z, yaw, tag='secreto')
    for a in (100, 180, 260): spot('caixa', math.sin(math.radians(a)) * 5.65, s3 + 0.01, math.cos(math.radians(a)) * 5.65, a + 180, tag='secreto')
    for tipo, x, y, z, r, n in (('zumbi', -11, t0, 24.6, 2, 2), ('zumbi', -35.6, t0, 10.4, 1, 1), ('corredor', -34, t0, -8, 1.5, 1), ('zumbi', -8.0, t0, -4.6, 1.2, 1), ('inchado', -12.6, t0, -24.8, 1, 1), ('zumbi', 26.6, t0, 8.9, 2, 2), ('corredor', 29, t0, -2.4, 1.5, 1), ('zumbi', -20.6, t1, 23.6, 1.5, 1),
                                ('lanterna', -12.6, s1, -20, 1.5, 1), ('zumbi', 4, s1, -16.8, 1.5, 2), ('inchado', 22, s1, 2.4, 1.2, 1), ('zumbi', -13.6, s1, -3.6, 1.5, 1),
                                ('afogado', 0.4, s2, 4.1, 1.2, 2), ('afogado', 10.4, s2, 0, 1.0, 1), ('afogado', 8.0, s2, 12.7, 1.2, 2), ('afogado', 12, s2, -12.7, 1.2, 2), ('afogado', 29, s2 - 0.7, 8.2, 2.5, 2), ('afogado', 29, s2 - 0.7, -8.2, 2.5, 1), ('afogado', -29, s2 - 0.5, -10, 2.5, 1), ('lanterna', -7.0, s2, 17.4, 1, 1),
                                ('lanterna', -14.2, -12.7, -2, 1, 1), ('lanterna', -16.3, -13.75, 5.0, 1, 1), ('afogado', -2.6, s3, 13.2, 1, 2)): spot('toca', x, y + 0.02, z, 0, (r, n, 0), tipo)
    for tipo, x, y, z in (('brutal', 12, t0, -24), ('caranguejo_broca', -28, s2 - 0.5, 2.0), ('mergulhador', 0.9, s2, -18.9)): spot('covil', x, y + 0.02, z, 0, (1, 1, 0), tipo)
    for tag, sala_ in (('Office', 'administracao'), ('Office', 'seguranca'), ('Kitchen', 'cozinha'), ('Kitchen', 'refeitorio'), ('Pharmacy', 'enfermaria'), ('Pharmacy', 'cirurgia'), ('Tools', 'ferramentaria'), ('Tools', 'oficina'), ('Tools', 'almoxarifado'), ('Bedroom', 'dorm_a'), ('Bedroom', 'dorm_b'), ('Office', 'gerencia'), ('Office', 'radio'), ('Deadzone', 'laboratorio'), ('Deadzone', 'arquivo'), ('Tools', 'doca'), ('Deadzone', 'mergulho'), ('Bedroom', 'noite'), ('Deadzone', 'camera')):
        a, b, c, d, e, f = o.salas[sala_]['caixa']
        spot('sala', (a + b) / 2, c, (e + f) / 2, 0, (b - a - 1.4, 3, f - e - 1.4), tag)


def passagens(o):
    for p in o.portas:
        if p['tipo'] in ('azul', 'amarelo', 'vermelho', 'selada') or p.get('folha'): continue
        spot('passa', p['x'], p['y'], p['z'], 0 if p['eixo'] == 'x' else 90, (p['larg'] - 0.2, min(2.1, p['alt'] - 0.1), p['esp'] + 1.4), 'vao')
    for x, y, z, yaw, w, c in ((-15.85, t0, 2.6, 0, 1.0, 27), (15.85, t0, 2.6, 0, 1.0, 27), (-1.8, t0, 18.85, 90, 1.0, 43), (1.9, t0, -13.6, 90, 1.0, 36), (-1.8, t1, 18.95, 90, 1.0, 43), (4, s1, -10.35, 90, 1.0, 42), (-2.1, s1, 10.1, 90, 1.0, 34), (14.2, s1, 16.0, 0, 1.3, 8),
                               (0, s2, 12.7, 90, 1.3, 38), (0, s2, -12.7, 90, 1.3, 38), (13.7, s2, 0, 90, 1.3, 11), (-13.7, s2, 0, 90, 1.3, 11), (14.2, t0, 21.3, 90, 1.2, 2.6), (14.2, t1, 21.2, 90, 1.2, 2.6), (15.9, s2, 15.5, 90, 1.2, 2.6)): spot('passa', x, y, z, yaw, (w, 2.0, c), 'caminho')


def cartoes(o):
    por = {}
    for f in Kit.pecas: por.setdefault(f.nome, []).append(f)
    perto = lambda nome, x, z, chao: min(por[nome], key=lambda f: math.hypot(f.centro[0] - x, f.centro[2] - z) + 3 * abs(f.centro[1] - chao))
    for nome, x, z, chao, ponto, cor, yaw in (('mesa_escritorio', 11.6, 22.3, t0, 'tampo', 'qualquer', 270), ('esqueleto', -15.3, 7, t0, 'mao', 'azul', 40), ('esqueleto', -16.2, -17.95, t0, 'mao', 'qualquer', 0), ('mesa_escritorio', 8.6, 27.6, t1, 'tampo', 'amarelo', 180), ('esqueleto', -6.3, 25.2, t1, 'mao', 'azul', 70),
                                              ('esqueleto', 3.6, -13.6, s1, 'mao', 'azul', 30), ('esqueleto', 26.8, -1.4, s1, 'mao', 'amarelo', 10), ('esqueleto', 1.0, 15.2, s1, 'mao', 'qualquer', 50), ('esqueleto', -27.4, 12.2, s2, 'mao', 'amarelo', 80), ('esqueleto', 35.6, 0.4, s2, 'mao', 'vermelho', 15), ('esqueleto', 7.9, 10.75, s3, 'mao', 'vermelho', 65)):
        f = perto(nome, x, z, chao)
        p = f.ponto(ponto)
        p = (p[0], (chao if nome == 'esqueleto' else p[1]) + 0.014, p[2])
        spot('cartao', *p, yaw, (0, 0, 0), cor)
    spot('cartao', -33.16, t0 + 0.885, -7.25, 24, (0, 0, 0), 'qualquer')


def salas(o, de):
    marcas(o)
    passagens(o)
    ZM_ilha_fundo.tudo(o, de)
    ZM_ilha_denso.tudo(o, de)
    cartoes(o)
