from ABISMO_kit import *

ruina_solta[0] = True
pedra_musgo[0] = False
ABISMO_base.pisos['patio'] = dict(ABISMO_base.pisos['patio'], tons=('CastleStoneDark', 'Gravel', 'RockMid', 'StoneBlock', 'StoneDust'))
for nome in ('sala', 'nobre', 'nave', 'escuro', 'cripta', 'reboco', 'reboco_creme', 'forro'): estilos[nome].update(tinta=0.0, relevo=0.0)
estilos['telha_madeira'] = dict(estilos['telha_madeira'], raros=('WoodDark', 'RoofShingleDark'))
for nome in ('castelo', 'forte', 'paredao', 'fundacao'): estilos[nome].update(tinta=0.0, relevo=estilos[nome]['relevo'] + estilos[nome]['tinta'], raros=estilos[nome]['tons'])

alto = 9.0
nobre = 9.6
n1, n2, n3, n4, n5, n6 = 15.8, 22.0, 28.2, 34.4, 40.6, 46.8
muro_h, muro_t = 9.0, 2.6
contorno = [(-44, 63), (44, 63), (72, 36), (76, -16), (52, -60), (-52, -60), (-76, -16), (-72, 36)]
raios = [5.6, 5.6, 6.0, 5.6, 6.4, 6.4, 5.6, 6.0]
podio = [(-46, 14), (46, 14), (46, -52), (39, -58.4), (-39, -58.4), (-46, -52)]
portao_z, portao_r = 63.6, 4.4
lado_x, fundo_z, frente_z = 13.0, -30.0, 6.0
nave_x, cruzeiro_z, nave_topo = 7.4, -14.6, 36.0
trono_z = -22.3
biblioteca = (17.0, 38.0, -28.0, -6.0)
mirante = (38.5, -29.0, 5.4)
aposentos = (-38.0, -17.0, -28.0, -6.0)
menagem = (-22.0, -43.5, 7.6)
capela = (24.0, 46.0, 26.5, 38.0)
quartel = (-69.0, -56.0, -8.0, 26.0)
estabulo = (57.0, 71.0, -10.0, 24.0)
escadaria_w = 10.0


def rumo(a, c): return math.degrees(math.atan2(c[0] - a[0], c[1] - a[1])) % 360


def entre(p, q, d0, d1):
    v = Vector(q) - Vector(p)
    u = v.normalized()
    return tuple(Vector(p) + u * d0), tuple(Vector(q) - u * d1)


def no_eixo(a, c, t, desl=0.0):
    v = Vector(c) - Vector(a)
    u = v.normalized()
    n = Vector((-u.y, u.x))
    p = Vector(a) + v * t + n * desl
    return p.x, p.y
