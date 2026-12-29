from LUGAR_aero_kit import *
from OFICINA_chao import Chao
import ZM_molde
from LUGAR_mer_kit import lampadaFora

pistaZ, meiaPista, meiaLargura = -36.0, 83.0, 9.0
patio = (-66, 66, -21, 16.4)
concreto = [patio, (-66, -34, 15, 20.8), (45.5, 67, 15, 23.9), (65, 84, 4, 24), (-83, -69, -13, 1), (68, 82, -14, 0), (-70, -65, -9.5, -2.5), (65, 69, -10.5, -3.5), (27.2, 41, 15, 20.8), (27.2, 33.6, 15, 51.4)]
asfalto = [(-meiaPista, meiaPista, pistaZ - meiaLargura, pistaZ + meiaLargura), (-58, -42, -28, -20.4), (42, 58, -28, -20.4), (-34.4, -27.4, 16.0, 53)]
ruas = [(-4.5, 4.5, 57.5, 94), (-46, 46, 51.5, 57.5), (-41, -10, 63, 80), (10, 41, 63, 80), (-28, -21, 57.5, 63), (21, 28, 57.5, 63)]
pecas = {'aeroporto_terminal': (0, 32, 0, 56, 30), 'aeroporto_torre': (38, 34, 0, 15, 15), 'aeroporto_hangar': (-50, 33, 0, 31.6, 25.6), 'aeroporto_bombeiros': (56, 30.5, 0, 19, 14), 'aeroporto_aviao': (2, -1.5, 90, 7, 38)}


def dentro(r, x, z): return r[0] <= x <= r[1] and r[2] <= z <= r[3]


def lugar(x, z, nome='chao'): return bloco('%s_%d_%d' % (nome, round(x / 36), round(z / 36)))


def pavimento(o):
    chao = Chao(o, raio=3.0, casas=False)
    for q in concreto: chao.praca(q, 'concreto', alto=chaoPatio, raio=2.0, nome='patio', tons=('Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'ConcreteDark'))
    for q in asfalto: chao.praca(q, 'asfalto', alto=chaoPatio, raio=3.0, nome='pista')
    chao.rua([(0, 94), (0, 54.5)], 9, faixa='centro', alto=chaoPatio, raio=3.0, nome='avenida')
    for s in (-1, 1):
        chao.calcada([(s * 5.7, 87.5), (s * 5.7, 57)], 2.6, 'cimento', ponta='redonda', solta=(0,), nome='calcada da avenida')
        chao.risca([(s * 4.2, 93.9), (s * 4.2, 60.5)], 0.14)
    chao.rua([(-46, 54.5), (46, 54.5)], 6, calcada=2.5, faixa='centro', alto=chaoPatio, raio=3.0, solta=(0, 1), nome='frente')
    for s in (-1, 1):
        lado = lambda x0, x1, z0, z1: (*sorted((s * x0, s * x1)), z0, z1)
        chao.praca(lado(6.6, 43.5, 57.6, 82.5), 'cimento', raio=2.0, nome='estacionamento')
        chao.praca(lado(10, 41, 63, 80), 'asfalto', alto=chaoPatio, raio=3.0, nome='estacionamento')
        chao.praca(lado(21, 28, 56, 64), 'asfalto', alto=chaoPatio, raio=3.0, nome='acesso')
        for x0, x1 in ((11.5, 19.5), (29.5, 39.5)): chao.canteiro(lado(x0, x1, 59.6, 62.4))
        for i in range(10):
            x = s * (12.5 + i * 2.9)
            for z0, z1 in ((63.4, 68.4), (74.6, 79.6)): chao.risca([(x, z0), (x, z1)])
    chao.praca((-27.5, 33.4, 46.0, 52), 'cimento', raio=1.0, nome='entrada')
    chao.portao(0, 94, 0, 9)
    for x in (-8.4, 0, 8.4):
        chao.pedestre(x, 54.5, 5.4, 90)
        for z in (51.5, 57.5): chao.abre(x, z, 1.7)
    chao.calcada([(-61.4, 45.4), (-61.4, 50.2), (-45.5, 50.2)], 2.0, solta=(0,), nome='fundos do hangar')
    chao.calcada([(38, 28.9), (38, 20)], 2.2, solta=(0,), nome='torre')
    chao.calcada([(48.6, 37.2), (48.6, 42.6), (33, 42.6)], 1.8, solta=(0,), nome='bombeiros')
    return chao


def risco(x0, x1, z0, z1, cor='White', y=0.012, nome='chao'):
    n = max(1, round((x1 - x0) / 18))
    for i in range(n):
        a, c = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
        lugar((a + c) / 2, (z0 + z1) / 2, nome).k.quad((a, chaoPatio + y, z0), (a, chaoPatio + y, z1), (c, chaoPatio + y, z1), (c, chaoPatio + y, z0), cor)


def faixa_curva(pts, larg=0.3, cor='Hazard', y=0.014):
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        d = Vector((x1 - x0, 0, z1 - z0))
        n = Vector((d.z, 0, -d.x)).normalized() * larg / 2
        p, q = Vector((x0, chaoPatio + y, z0)), Vector((x1, chaoPatio + y, z1))
        vira(lugar((x0 + x1) / 2, (z0 + z1) / 2).k, (p - n, p + n, q + n, q - n), cor, (0, 1, 0))


def deitada(texto, x, z, yaw, h, cor='White'):
    b = lugar(x, z)
    antes, ZM_molde.finura[0] = ZM_molde.finura[0], 7
    with b.frame(x, chaoPatio + 0.014, z, yaw): escrita(b, texto, 0, 0, 0, 0, h, cor, 'k', None, 0.0121, -90)
    ZM_molde.finura[0] = antes


def pinturas():
    z0, z1 = pistaZ - meiaLargura, pistaZ + meiaLargura
    for z in (z0 + 0.5, z1 - 0.8): risco(-meiaPista + 1, meiaPista - 1, z, z + 0.3)
    for i in range(12): risco(-52.5 + i * 9.2, -48.0 + i * 9.2, pistaZ - 0.2, pistaZ + 0.2)
    for s in (-1, 1):
        for i in range(10):
            if i in (4, 5): pass
            z = z0 + 1.7 + i * 1.62
            risco(*sorted((s * 74, s * 81)), z - 0.35, z + 0.35)
        for t in (-1, 1):
            risco(*sorted((s * 55.0, s * 61.0)), pistaZ + t * 4.2 - 0.8, pistaZ + t * 4.2 + 0.8)
        deitada('09' if s < 0 else '27', s * 68.5, pistaZ, 90 * s, 5.6)
    faixa_curva([(-60, -13.5), (60, -13.5)])
    for x in (-50, 50):
        faixa_curva([(x, -13.5), (x, -26.2)])
        for i in range(8): risco(x - 6.3 + i * 1.7, x - 5.3 + i * 1.7, -25.4, -25.0, 'Hazard')
        risco(x - 7, x + 7, -24.7, -24.4, 'Hazard')
    for x, z in ((-57, 7), (-43.5, 4), (-32, 4)):
        faixa_curva([(x, -13.5), (x, z)])
        risco(x - 1.2, x + 1.2, z, z + 0.3, 'Hazard')
    faixa_curva([(-36, -13.5), (-31, -11.5), (-26, -3.5), (18.5, -3.5 + 2)][:0] or [(24, -13.5), (24, -4), (21, -1.5), (14, -1.5)])
    for x in np.arange(-22, 23, 2.2): risco(float(x), float(x) + 1.2, 13.9, 14.1, 'ClothRed')
    for x, z, t in ((-7.7, 12.6, '1'), (7.7, 12.6, '2')): deitada(t, x, z, 0, 1.6, 'Hazard')
    for (x, z), t in (((-76, -6), 1), ((75, -7), 1)):
        b = lugar(x, z)
        for r0, r1, cor in ((5.1, 5.5, 'White'),):
            for i in range(28):
                a, c = math.tau * i / 28, math.tau * (i + 1) / 28
                b.k.quad(*[(x + math.sin(q) * r, chaoPatio + 0.012, z + math.cos(q) * r) for q, r in ((a, r0), (a, r1), (c, r1), (c, r0))], cor)
        for u0, u1, v0, v1 in ((-1.7, -1.1, -2.2, 2.2), (1.1, 1.7, -2.2, 2.2), (-1.1, 1.1, -0.3, 0.3)): risco(x + u0, x + u1, z + v0, z + v1)
        for s in (-1, 1):
            for lado in (0, 1): risco(*((x - 6.7, x + 6.7, z + s * 6.5 - 0.12, z + s * 6.5 + 0.12) if lado else (x + s * 6.5 - 0.12, x + s * 6.5 + 0.12, z - 6.38, z + 6.38)), 'Hazard')


def baliza(x, z, cor, y=chaoPatio, r=0.15):
    b = bloco('baliza_%d_%d' % (round(x / 30), round(z / 30)))
    b.d.tube((x, -0.1 if y > 0.1 else y - 0.05, z), (x, y + 0.13, z), 0.12, 0.08, 6, 'SteelGrayDark')
    b.d.blob((x, y + 0.17, z), 0.075, cor, 0, 0, 1, True)
    b.gn.blob((x, y + 0.19, z), r, cor, 0, 0, 1, True)
    if y > 0.02: b.gn.pol([(x + math.sin(math.tau * i / 10) * 0.34, y + 0.022, z + math.cos(math.tau * i / 10) * 0.34) for i in range(10)], cor)


def balizas():
    for i in range(15):
        x = -meiaPista + 1.5 + (2 * meiaPista - 3) * i / 14
        for s in (-1, 1): baliza(x, pistaZ + s * (meiaLargura - 0.2), 'EyeWhite')
    for s in (-1, 1):
        for i in range(8): baliza(s * (meiaPista - 0.3), pistaZ - 6.6 + i * 1.88, 'LightBladeGreen' if i % 2 else 'LightBladeRed', r=0.18)
        for k, x in enumerate((84.8, 86.6)):
            for i in range(-2 + k, 3 - k): baliza(s * x, pistaZ + i * 1.4, 'TorchGlow', 0.25, 0.2)
    for x in (-58, -42, 42, 58):
        for z in (-25.6, -22): baliza(x + (0.3 if x in (-58, 42) else -0.3), z, 'Electric')
    for x in np.arange(-36, 37, 9): baliza(float(x), -20.7, 'Electric')
    for x in (-65.6, 65.6):
        for z in (-20, -10, 0, 10): baliza(x, z, 'Electric')


def natureza(o, chao):
    lugares = ((-45.4, 61.6), (-34, 61.8), (-8.7, 61.8), (8.7, 61.8), (18.6, 61.8), (34, 61.8), (45.4, 61.6), (-8.7, 76), (8.7, 76), (30.2, 48.8), (-38, 47.4), (48, 47), (-42.3, 72), (42.3, 72), (66.5, 41), (70, 34), (-70, 38), (-74, 30), (28, 81.2), (-28, 81.2))
    for x, z in lugares:
        if o.terreno(x, z) > 0.02: chao.canteiro((x, z, 0.8))
    for i, (x, z) in enumerate(lugares): o.poe('p_coqueiro', x, z, i * 47, semente=i)
    for i, x in enumerate((-5.6, 5.6, 28.4)): o.poe('p_jardineira', x, 50.6, 180, semente=i)


def estacionamento(o):
    for i, (x, z, yaw) in enumerate(((-13.9, 66, 4), (-22.6, 65.8, 178), (-31.4, 77, -3), (-19.8, 77.2, 182), (13.9, 77, 0), (25.6, 66, 185), (34.4, 65.6, 6), (22.6, 77.2, 176), (-37.0, 66, 0))): o.poe(leve('p_carcaca_carro', 0.65), x, z, yaw, semente=i)
    o.poe('p_ponto_onibus', -18, 49.6, 0)
    o.poe('p_ponto_onibus', 22, 49.6, 0)
    o.poe('p_orelhao', -11, 49.4, 0, semente=0)
    o.poe('p_orelhao', -9.8, 49.4, 0, semente=1)
    o.poe('p_banca_jornal', -24.6, 48.6, 0)
    for x, z in ((-42.6, 60.2), (42.6, 60.2), (-6.6, 74), (6.6, 74), (-24, 81.6), (24, 81.6), (-6.6, 86), (6.6, 86)): o.poe('p_poste_rua', x, z, 180 if z < 62 else 90 if x < 0 and abs(x) < 10 else -90 if abs(x) < 10 else 180, semente=0)
    for x, z in ((-21.6, 50.6), (25.4, 50.4), (-20.3, 60.6), (20.3, 60.6)): o.poe('p_lixeira_rua', x, z)
    for i, (x, z, yaw) in enumerate(((-4, 49.8, 20), (8.6, 50.6, 130), (-16, 58.6, 70), (16.2, 58.6, 15))): o.poe('aero_carrinho', x, z, yaw, semente=i)
    for i, (x, z, yaw) in enumerate(((3.2, 49.4, 60), (-13.6, 48.6, 10), (9.8, 58.8, 150))): o.poe('aero_malas', x, z, yaw, semente=i)


def cerca(o, *pts):
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, z1 - z0)
        n = max(1, round(L / 3.06))
        yaw = math.degrees(math.atan2(-(z1 - z0), x1 - x0))
        for i in range(n): o.poe('aero_cerca', x0 + (x1 - x0) * (i + 0.5) / n, z0 + (z1 - z0) * (i + 0.5) / n, yaw, livre='painel de cerca encaixado no vizinho')


def patio_(o):
    o.poe('aero_tanqueiro', 17.0, -12.4, 75)
    o.poe('aero_trator_malas', -12.4, 10.2, 95)
    for i in range(3): o.poe('aero_carreta_malas', -15.6 - i * 3.1, 10.4, 90, semente=i)
    o.poe('aero_carreta_malas', -5.6, -10.4, 20, semente=0)
    o.poe('aero_tanque', 74.6, 18.6, 0, semente=0)
    o.poe('aero_tanque', 74.6, 12.6, 0, semente=1)
    for x in (68.6, 70.2): o.poe('aero_bomba', x, 6.0, 180)
    for x in (68.6, 70.2): bomba(o, x, 0.9, 6.0, 0, 1.0, 1.8, 0.8)
    o.poe('p_refletor_cais', 66.8, 23.4, 200)
    o.poe('p_refletor_cais', -67.0, 15.0, 120)
    o.poe('p_refletor_cais', -26.0, 14.8, 180)
    o.poe('p_refletor_cais', 30.6, 14.6, 180)
    cerca(o, (83.6, 4.4), (83.6, 24.2), (67.8, 24.2), (67.8, 46.4), (50.6, 46.4))
    cerca(o, (46.6, 46.4), (34.0, 46.4))
    cerca(o, (-66.2, 45.2), (-76.0, 45.2), (-76.0, 1.4))
    o.poe('aero_biruta', 24, -23.8, 0)
    o.poe('aero_biruta', -80, -21, 40)
    o.poe('aero_localizador', 0, -58, 0)
    for i, (x, z, yaw) in enumerate(((-38.6, -23.6, 180), (38.6, -23.6, 180), (0, -48.0, 0), (62.6, -23.2, 180))): o.poe('aero_placa_taxi', x, z, yaw, semente=i)
    for x, z in ((6, 4), (-2, -9), (-32, 1), (-43.6, 1), (30, 6.4)): o.poe('aero_calcos', x, z, 0)
    for x, z in ((9, 11.4), (12, 11.4), (-22, -4), (-22, 2), (24, -1.4)): o.poe('cone', x, z)
    o.poe('caixas_militares', -26.4, 9.0, 80, semente=1)
    for x, z in ((61, 12), (-60, 10), (-28, 6), (28, 8), (-6, 8), (4, -15), (-13, -9), (-14, 9), (-42, -10), (42, -10)): o.ponto(None, 'luz', 'TorchGlow', x, 7.5, z, 0, 24, 4.2, 1.5)
    for x, z in ((-25, 71), (25, 71), (0, 60), (-31, 34)): o.ponto(None, 'luz', 'TorchGlow', x, 6.5, z, 0, 20, 3.4, 1.5)
    for x, z, yaw in ((-24.2, 6.8, 0), (-22.0, 6.8, 0)): o.poe('sacos_areia', x, z, yaw)
    o.poe('tenda_campanha', 33.4, 9.4, 180)
    for x, z, yaw in ((29.4, 5.4, 0), (37.4, 5.4, 0)): o.poe('sacos_areia', x, z, yaw)
    o.poe('caixas_militares', 36.6, 8.8, 90)
    o.poe('gerador', 29.6, 9.0, 90)
    def faz():
        b = bloco('aviaozinho')
        pequeno(b, 47, chaoPatio, -4, -130, False, 'AirlinerOrange', 'PP-SOL')
    o.depois.append(faz)


def totem(o):
    def faz():
        b = bloco('totem')
        with b.frame(12.6, 0, 86.6, 0):
            for s in (-1, 1): pilotiV(b, s * 3.4, 0, -0.1, 3.0, 0.7, 'x', 'PlasterWhite', 0.16, 0.22)
            b.k.tijolo(-4.8, 3.0, -0.25, 4.8, 5.6, 0.25, 'AirlinerTeal')
            b.k.tijolo(-4.9, 2.86, -0.3, 4.9, 3.0, 0.3, 'AirlinerOrange')
            b.solido(-4.8, 2.9, -0.25, 4.8, 5.6, 0.25)
            for s in (-1, 1):
                with b.frame(0, 0, 0, 0 if s > 0 else 180):
                    escrita(b, 'AEROPORTO', 0, 4.95, 0.262, 0, 0.62, 'EyeWhite', 'g')
                    escrita(b, 'COQUEIRO', 0, 4.1, 0.262, 0, 0.78, 'TorchGlow', 'g')
                    escrita(b, 'PARTIDAS  CHEGADAS  CARGA' if s > 0 else 'VOLTE SEMPRE', 0, 3.36, 0.262, 0, 0.3, 'EyeWhite', 'k')
        g = bloco('guarita')
        with g.frame(-8.6, 0.0, 88, 0):
            g.k.tijolo(-1.3, 0, -1.2, 1.3, 0.9, 1.2, 'PlasterWhite', sem='bc')
            g.k.tijolo(-1.32, 0.9, -1.22, 1.32, 1.05, 1.22, 'AirlinerTeal')
            for x in (-1.22, 1.22):
                for z in (-1.12, 1.12): g.k.tijolo(x - 0.08, 1.05, z - 0.08, x + 0.08, 2.5, z + 0.08, 'PlasterWhite')
            for a in range(4):
                w = 1.14 if a % 2 == 0 else 1.24
                with g.frame(0, 0, 0, a * 90): vira(g.v, ((-w, 1.05, 1.24 - w * 0 - (0.12 if a % 2 == 0 else 0.02)), (w, 1.05, 1.24 - (0.12 if a % 2 == 0 else 0.02)), (w, 2.5, 1.24 - (0.12 if a % 2 == 0 else 0.02)), (-w, 2.5, 1.24 - (0.12 if a % 2 == 0 else 0.02))), 'Glass', (0, 0, 1))
            g.k.tijolo(-1.7, 2.5, -1.6, 1.7, 2.72, 1.6, 'PlasterWhite')
            g.g.tijolo(-0.4, 2.44, -0.1, 0.4, 2.5, 0.1, 'TorchGlow')
            g.solido(-1.3, 0, -1.2, 1.3, 2.7, 1.2)
            g.marca('luz', 'TorchGlow', 0, 2.2, 1.9, 0, 6, 1.0, 1.5)
            for i in range(9): g.k.tijolo(1.9 + i * 0.0, 0.9 + i * 0.44, -0.05, 2.02, 1.34 + i * 0.44, 0.05, 'ClothRed' if i % 2 else 'PlasterWhite')
            g.k.tijolo(1.78, 0, -0.18, 2.14, 1.0, 0.18, 'Hazard', sem='b')
    o.depois.append(faz)
    for x, z, yaw in ((-6.3, 83.4, 90), (6.3, 83.4, -90)): o.poe('sacos_areia_curva', x, z, yaw)


def jogo(o):
    for tipo, x, z, yaw in (('b2', -57, 3.0, 180), ('f18', -43.5, 0.5, 180), ('f16', -32, 0.5, 180), ('heli_militar', -76, -6, 180), ('heli_carga', 75, -7, 180), ('apc', 56, -16.4, 90), ('carro', -28.6, 66, 0), ('picape', 28.5, 77, 180), ('caminhao', 37.6, 56, 90), ('carro', -13.0, 56.2, -90)): veiculo(o, tipo, x, z, yaw)
    pista(o, 0, pistaZ, 90, 2 * meiaPista - 12, 2 * meiaLargura)
    for x, z, yaw, quem in ((-3.4, 80.6, 0, 'guarda'), (30, 60.0, 0, 'convidado'), (-21, 9.0 - 1.2 - 3.0, 180, 'guarda'), (33.4, 3.6, 180, 'guarda'), (66.6 - 3, 9, 90, 'guarda'), (20, 6, 0, 'bicho')): o.posto(x, z, yaw, quem, 16)
    o.caixa(None, 'militar', 37.0, 11.4, -90)
    for tag, x, z in (('Military', -23.4, 9.0), ('Military', 35.6, 6.4), ('General', -5.0, 59.8), ('Garage', 72.4, 7.4), ('Clothing', -9.0, -8.0), ('Clothing', 14.0, 60.2), ('Garage', -34, 71.4)): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6)
    ronda(o, *[(x, o.terreno(x, z), z) for x, z in ((0.0, 90), (0.0, 78), (0.0, 66), (-12, 60.2), (-24, 59.6), (12, 60.2), (30, 59.8), (-20, 71.5), (20, 71.5), (-6, 48.6), (7, 48.2), (-31, 40), (-31, 25), (-24, 12), (-4, 15), (14, 14), (28, 12), (44, 12), (44, -8), (26, -17), (6, -17), (-14, -17), (-30, -17), (-50, -17))])
    o.ponto(None, 'som', 'GeneratorBigLoop', 29.6, 1.2, 9.0, 0, 16, 0.35)
    sitio(o, 'nivelado', 95, 16)
    for q, cor in ((concreto, 'Concrete'), (asfalto, 'Asphalt'), (ruas, 'Asphalt')):
        for x0, x1, z0, z1 in q: o.ponto(None, 'marca', cor, (x0 + x1) / 2, 0, (z0 + z1) / 2, 0, x1 - x0, 0, z1 - z0)


def aeroporto():
    o = Obra('aeroporto', 'ILHA/', 'Aeroporto Coqueiro')
    o.alcance = 100.0
    chao = pavimento(o)
    o.depois += [pinturas, balizas]
    for nome, (x, z, yaw, w, d) in pecas.items():
        o.peca(nome, x, z, yaw, w, d, y=0.0, meio=(0, -3) if nome == 'aeroporto_aviao' else (0.0, 0.0))
        o.ponto(None, 'marca', 'PlasterWhite' if nome != 'aeroporto_hangar' else 'SteelGrayLight', x, 0, z, yaw, w * 0.95, 0, d * 0.95)
    estacionamento(o)
    patio_(o)
    natureza(o, chao)
    totem(o)
    jogo(o)
    o.vistas += [('chegada', (1.6, 1.9, 93), (0, 5, 40)), ('rua', (-30, 1.9, 59), (6, 6, 40)), ('patio', (-24, 1.9, -18), (10, 5, 8)), ('pista', (-78, 1.9, -36), (0, 6, -10)), ('hangar', (-28, 1.9, -8), (-52, 4, 20)), ('leste', (36, 1.9, -14), (62, 4, 16)), ('voo', (70, 45, -110), (0, 0, 10)), ('voo2', (-60, 50, 125), (0, 0, 10)), ('longe60', (-40, 3, 118), (0, 8, 30)), ('longe200', (-150, 12, 165), (0, 8, 20), 40), ('mirante', (33, 20.4, 29), (-10, 2, -12))]
    o.termina()


if 'aeroporto' in args() or not args(): aeroporto()
