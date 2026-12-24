import math, random
import ZM_props as px
import ZM_entulho as resto
import ZM_tundra_pecas as tz
import ZM_tundra_historias as th
from ZM_molde import encosta
from DEADZONE_base import spot
from ZM_tundra_moveis import usa, posto, lamp
from ZM_tundra_planta import n2, n1, t0, a1, a2, a3


def terreo():
    y = t0
    usa('saguao')
    th.fila(32.1, y, 25.4, 0, 3, tipo='malas', n=7, passo=0.66)
    for x, yaw in ((43.1, 90), (43.9, 270)): tz.banco_saguao(x, y, 24.6, yaw, 7, n=4)
    encosta(th.estante_simples, 45.0, y, 22.3, 270, 5, cheia=0.2, w=1.5)
    usa('seguranca')
    th.cama_chao(28.7, y, 24.75, 90, 1)
    encosta(th.risquinhos, 25.0, y + 1.5, 27.7, 90, 1, dias=52, cor='ClothBlack')
    usa('catraca')
    encosta(th.quadro_crachas, 28.9, y + 1.75, 23.1, 180, 1)
    usa('vestiario')
    th.fila(41.7, y, 11.2, 0, 4, tipo='botas', n=6, passo=0.4)
    encosta(tz.cabides, 40.2, 1.85, 13.56, 0, 5, w=2.4, n=7, vazios=(2, 5))
    encosta(px.banco_vestiario, 38.6, y, 13.56, 0, 9, w=1.4, coisas=False)
    usa('chuveiros')
    th.cortina(29.24, y, 7.98, 0, 3, w=1.24, h=2.0, cor='EyeWhite', rasgada=False)
    th.fila(29.24, y, 7.35, 0, 5, tipo='botas', n=1)
    usa('lavanderia')
    th.pilha_roupa(26.75, y, 16.2, 0, 2, r=1.35, h=1.15)
    usa('corredor0e')
    encosta(th.armario_tecnico, 6.4, y, 11.0, 0, 3, n=2, aberto=(1,), cor='SteelGrayLight')
    encosta(th.estante_simples, 18.6, y, 11.0, 0, 6, cheia=0.6)
    th.tambor(10.9, y, 13.45, 20, 1, cor='ClothBlue')
    th.tambor(10.2, y, 13.55, 70, 2)
    px.entulho_teto(-4.4, y, 13.0, 20, 6, r=0.95)
    usa('baterias')
    th.cama_chao(12.9, y, 9.3, 90, 3, cor='ClothNavy')
    th.tambor_queima(11.0, y, 9.6, 0, 2)
    usa('acesso')
    th.capacetes(-11.15, y, 8.4, 90, 2, n=7, m=3, passo=0.42)
    usa('corredor0o')
    encosta(th.estante_simples, -23.4, y, 11.0, 0, 8, cheia=0.5)
    th.tambor(-17.4, y, 13.5, 0, 3, cor='HullRed')
    usa('oficina')
    th.torno_mecanico(-16.1, y, 3.3, 90, 1)
    th.tela(-14.9, y, 8.0, 90, 1, w=2.0)
    th.tela(-13.62, y, 6.95, 0, 2, w=2.4)
    for i, (x, z) in enumerate(((-24.9, 10.1), (-24.2, 10.2), (-24.6, 9.5))): th.tambor(x, y, z, i * 40, i, cor=('HullRed', 'MechaYellow', 'ClothBlue')[i])
    th.estante_simples(-17.6, y, 8.9, 90, 9, cheia=0.6)
    usa('almox')
    for i, z in enumerate((3.4, 5.6, 7.8, 10.4)):
        for j, x in enumerate((-37.0, -34.98, -32.96)):
            if (i, j) in ((2, 1), (0, 2)): continue
            th.estante_simples(x, y, z, 0, 10 + i * 3 + j, w=2.0, cheia=(0.85, 0.6, 0.3)[(i + j) % 3], cor=('ClothBlue', 'SteelGrayDark')[i % 2])
    th.estante_simples(-34.98, y, 6.7, 5, 33, w=2.0, cheia=0.4, cor='ClothBlue', caida=True)


def altos():
    y = a1
    usa('arquivo')
    for z in (21.8, 23.9): th.estante_simples(28.3, y, z, 90, int(z), w=2.0, cheia=0.85)
    th.tambor_queima(27.0, y, 26.4, 0, 1)
    usa('controle')
    encosta(th.armario_tecnico, -10.15, y, 1.0, 0, 7, n=4, aberto=(2,))
    encosta(th.risquinhos, 4.6, y + 1.7, 10.7, 180, 2, dias=43, cor='SlateDark')
    usa('corredor1e')
    for i, x in enumerate((8.7, 9.6, 10.5)): px.cadeira(x, y, 13.0, (6, 0, -8)[i], 20 + i, cor='LabTeal')
    px.esqueleto(9.6, y, 13.0, 0, 40, pose='sentado', roupa='operario', assento=0.47)
    usa('dosimetria')
    encosta(th.grafico_dose, 18.0, y + 1.95, 7.7, 90, 1)
    th.cortina(19.65, y, 2.4, 90, 4, w=2.4, h=2.2, cor='PlasterSky', teto=3.095)
    usa('escritorios')
    n = 0
    for z in (9.0, 12.3):
        for x in (28.2, 31.0, 33.8):
            n += 1
            th.divisoria_baixa(x, y, z - 0.47, 0, 40 + n, w=1.9, recados=(3, 24, 0, 5, 0, 2)[n - 1])
            th.divisoria_baixa(x - 1.02, y, z + 0.36, 90, 50 + n, w=1.6)
    posto(28.6, y, 15.5, 0, 70, False, 'giro', ('telefone', 'papel'))
    posto(31.4, y, 15.4, 0, 71, False, 'giro', ('telefone', 'pasta', 'caneca'))
    usa('diretor')
    encosta(th.estante_simples, 37.6, y, 15.0, 90, 41, cor='WoodDark', cheia=0.8, h=2.1)
    px.mala(43.2, y, 10.2, 25, 8, cor='Leather', estado='aberta')
    for z, yaw in ((13.6, 200), (15.5, -20)): px.cadeira(41.6, y, z, yaw, 11, tipo='ripa', cor='WoodDark')
    usa('calculo')
    th.armario_tecnico(-21.6, y, 8.7, 180, 8, n=4, aberto=(1,), cor='LabWhite')
    th.papel_continuo(-24.4, y, 3.6, 0, 3, l=6.4)
    usa('corredor1o')
    for x, z, yaw, cor in ((-21.2, 11.55, 90, 'ClothOlive'), (-23.5, 11.55, 90, 'ClothNavy'), (-17.4, 13.4, 270, 'ClothRed')): th.cama_chao(x, y, z, yaw, int(-x), cor=cor)
    usa('cantina')
    th.festa(-31.7, y, 8.4, 90, 1)
    encosta(th.fogao_industrial, -37.6, y, 1.0, 0, 1)
    encosta(th.geladeira_industrial, -32.3, y, 1.0, 0, 1, aberta=True)
    y = a2
    usa('corredor2')
    encosta(th.estante_simples, -8.7, y, 11.0, 0, 42, cheia=0.4)
    encosta(th.armario_tecnico, 13.0, y, 14.0, 180, 9, n=1, cor='SteelGrayLight', luzes=False)
    usa('ventilacao')
    encosta(th.filtro_ar, 1.8, y, 2.4, 90, 1)
    encosta(th.filtro_ar, 1.8, y, 4.9, 90, 2, rasgado=True)
    th.filtro_ar(5.0, y, 8.0, 180, 3, rasgado=True)
    th.cama_chao(-10.9, y, 9.4, 90, 6)
    th.tambor_queima(-9.2, y, 9.7, 0, 3)
    encosta(th.armario_tecnico, -5.6, y, 10.7, 180, 10, n=2, cor='SteelGrayLight', luzes=False)
    usa('laboratorio')
    px.tanque_especime(-24.2, y, 11.6, 90, 3, estado='quebrado', especime=None, aceso=False, numero='32')
    th.cortina(-20.2, y, 11.8, 90, 6, w=2.6, h=2.3, teto=3.295)
    px.maca(-19.2, y, 10.4, 5, 12, manta='LabWhite')
    encosta(th.estante_simples, -15.4, y, 8.36, 0, 43, cheia=0.5, cor='SteelGrayLight', w=1.6)


def limpas():
    usa('limpa1')
    encosta(tz.cartaz, 24.0, t0 + 1.7, 6.2, 270, 21, texto='RESPIRE', sub='SÓ AQUI', desenho='sol', cor='PaintGreen')
    usa('limpa2')
    encosta(th.armario_simples, 14.0, a1, 9.6, 270, 73, n=3, cor='LabWhite')
    encosta(tz.cartaz, 9.0, a1 + 1.7, 2.2, 90, 22, texto='UM POR VEZ', sub='OS OUTROS ESPERAM', desenho='olho', cor='LabTeal')
    usa('limpa3')
    encosta(th.armario_simples, -13.3, n2, -17.8, 0, 74, n=3, cor='LabWhite')
    th.cama_chao(-13.55, n2, -12.25, 90, 75, cor='ClothNavy')
    px.mala(-12.75, n2, -13.15, 95, 76, cor='ClothRed', estado='deitada')
    encosta(th.risquinhos, -13.6, n2 + 1.35, -11.7, 180, 9, dias=9, cor='ClothBlack')


def fundos():
    y = n1
    usa('reles')
    encosta(th.risquinhos, -5.4, y + 1.6, 5.9, 90, 3, dias=61, cor='PlasterWhite')
    th.cama_chao(-4.4, y, 6.2, 0, 7, cor='ClothGray')
    usa('anel')
    th.tambor(-10.4, y, -8.4, 0, 4)
    th.tambor(-10.3, y, -9.1, 50, 5, cor='HullRed')
    th.tambor(6.2, y, -26.0, 50, 6, deitado=True)
    usa('residuos')
    th.casco_transporte(-13.4, y, -20.9, 0, 1, l=3.0, r=0.8)
    usa('bacia')
    resto.barraca(38.9, y, -16.9, 235, 1, cor='ClothOlive')
    th.tambor_queima(34.6, y, -18.2, 0, 4)
    for i, (x, z) in enumerate(((31.4, -14.3), (30.75, -14.4), (31.05, -13.75))): th.tambor(x, y, z, i * 50, 8 + i, cor='HullRed' if i else 'ClothBlue')
    y = n2
    usa('bombas')
    encosta(th.armario_tecnico, -5.8, y, 7.4, 270, 12, n=4, aberto=(1,), cor='SteelGrayLight')
    encosta(th.estante_simples, -18.6, y, 10.7, 180, 44, cheia=0.5)
    for i, (x, z) in enumerate(((-21.8, 1.0), (-21.2, 0.4), (-21.9, 0.2))): th.tambor(x, y, z, i * 40, 12 + i, cor=('ClothBlue', 'MechaYellow', 'ClothBlue')[i])


def saloes():
    y = t0
    usa('turbina')
    th.rotor_cavalete(16.8, y, 30.6, 0, 1)
    for i, x in enumerate((7.1, 9.15)): encosta(th.estante_simples, x, y, 32.5, 180, 50 + i, w=2.0, cheia=(0.8, 0.4, 0.6)[i], cor='ClothBlue')
    for i, (x, z, yaw, cor) in enumerate(((-3.6, 31.2, 0, 'ClothOlive'), (-5.0, 31.3, 6, 'ClothNavy'), (-6.4, 31.2, -5, 'ClothRed'), (-7.8, 31.1, 8, 'ClothOlive'))): th.cama_chao(x, y, z, yaw + 180, 60 + i, cor=cor)
    th.tambor_queima(-5.6, y, 29.0, 0, 5)
    for i, (x, z, yaw) in enumerate(((-6.6, 28.9, 100), (-5.4, 28.0, 10), (-4.5, 29.1, 260))): px.cadeira(x, y, z, yaw, 25 + i, cor=('LabTeal', 'ClothOlive', 'ClothOrange')[i], caida=i == 1)
    usa('reator')
    th.casco_transporte(11.6, y, -6.8, 65, 2)
    th.casco_transporte(-13.6, y, -21.4, 96, 3)
    th.armario_tecnico(8.6, y, -3.2, 20, 13, n=3, aberto=(0,), cor='SteelGrayLight', luzes=False)
    for i, (x, z) in enumerate(((3.4, -5.4), (4.1, -5.2), (3.8, -6.0))): th.tambor(x, y, z, i * 70, 20 + i, deitado=i == 2)
    usa('piscina')
    for x, s in ((-31.6, 4), (-26.2, 5)): th.casco_transporte(x, y, -23.3, 0, s)
    encosta(th.estante_simples, -42.0, y, -7.2, 90, 45, cheia=0.5, w=2.0)
    encosta(th.estante_simples, -42.0, y, -12.4, 90, 46, cheia=0.3, w=2.0)
    posto(-39.9, y, -3.55, 0, 52, True, 'giro', ('prancheta', 'telefone', 'caneca'), True, 20)
    encosta(th.armario_tecnico, -40.4, y, 0.4, 180, 14, n=2, cor='PlasterMint')
    encosta(th.torno_mecanico, -17.0, y, -5.6, 270, 2, cor='ClothBlue')


def tudo():
    for f in (terreo, altos, limpas, fundos, saloes): f()
