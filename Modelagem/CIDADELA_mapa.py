from CIDADELA_planta import *
import CIDADELA_alto


def mapa():
    b = bloco('patio')
    caixa_ = lambda x, z, w, d, cor, yaw=0: b.marca('marca', cor, x, 0, z, yaw, w, 0, d)
    roda_ = lambda x, z, raio, cor: b.marca('marca', cor, x, 0, z, 0, raio * 2, 1, raio * 2)
    planta_ = lambda q, cor, folga=0.0: caixa_((q[0] + q[1]) / 2, (q[2] + q[3]) / 2, q[1] - q[0] + folga * 2, q[3] - q[2] + folga * 2, cor)
    for x0, x1, z0, z1 in ((-70, 70, -16, 34), (-46, 46, 30, 62), (-54, 54, -58, -14), (-58, 58, 30, 46), (-64, 64, -36, -14)): planta_((x0, x1, z0, z1), 'CavernRockLight')
    planta_((-3.6, 3.6, 14, 82), 'CastleStone')
    for i in range(8):
        p, q = contorno[i], contorno[(i + 1) % 8]
        caixa_((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, muro_t + 0.8, math.dist(p, q), 'CastleStoneLight', rumo(p, q))
    xs, zs = [p[0] for p in podio], [p[1] for p in podio]
    planta_((min(xs), max(xs), min(zs), max(zs)), 'CastleStoneDark')
    planta_((min(xs) + 1.5, max(xs) - 1.5, min(zs) + 1.5, max(zs) - 1.5), 'CastleStone')
    caixa_(0, 19.5, 10, 11, 'CastleStoneLight')
    for q in (biblioteca, aposentos): planta_(q, 'CastleRoof')
    planta_((-lado_x, lado_x, fundo_z, frente_z), 'CastleRoof')
    planta_((-1.1, 1.1, cruzeiro_z, frente_z), 'CastleRoofDark')
    roda_(0, trono_z, 7.6, 'CastleStoneDark'), roda_(0, trono_z, 4.0, 'LumeCyan')
    roda_(*mirante, 'CastleStoneDark'), roda_(mirante[0], mirante[1], 2.4, 'CastleStoneLight')
    x, z, m = menagem
    planta_((x - m, x + m, z - m, z + m), 'CastleStoneDark'), planta_((x - 2.6, x + 2.6, z - 2.6, z + 2.6), 'CastleRoof')
    planta_(capela, 'CastleRoof'), planta_((25.8 - 2.9, 25.8 + 2.9, capela[3], capela[3] + 5.8), 'CastleRoofDark')
    planta_(quartel, 'RoofTile'), planta_((58.0, 70.4, 14.6, 28.0), 'HayDark'), planta_((58.0, 70.0, -13.4, -3.4), 'CastleRoofDark')
    roda_(15.5, -46, 5.0, 'LumeTeal'), roda_(0, 46.6, 3.4, 'LumeCyan')
    for p, raio in zip(contorno, raios): roda_(p[0], p[1], raio + 0.6, 'CastleStoneLight'), roda_(p[0], p[1], raio - 1.0, 'CastleRoof')
    for s in (-1, 1): roda_(s * 7.35, portao_z, 4.8, 'CastleStoneLight'), roda_(s * 7.35, portao_z, 3.4, 'CastleRoof')


def mostras(vistas, nomes=('p_entrada', 's_porta', 's_trono', 'b_entra', 'q_quarto', 'm_conselho', 'm_farol', 'a_cripta', 'c_entra', 'a_claustro')):
    b = bloco('patio')
    for nome in nomes:
        olho, alvo_, _ = vistas[nome]
        b.marca('vista', nome, *olho, rumo((olho[0], olho[2]), (alvo_[0], alvo_[2])))
