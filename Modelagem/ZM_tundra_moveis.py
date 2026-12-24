import math, random
from mathutils import Vector
import ZM_props as px
import ZM_historia as hist
import ZM_tundra_pecas as tz
import ZM_tundra_historias as th
from ZM_molde import encosta
from DEADZONE_base import Kit, spot
from ZM_tundra_planta import n2, n1, t0, a1, a2, a3, nucleo, torre, area_de

partes, cartoes, documentos = {}, [], []
apagadas = {1, 3, 4, 7, 9, 11, 32, 33, 35, 36, 38, 40, 41, 50, 52, 53, 55, 58, 59, 61, 62, 63, 67, 69, 76, 77, 81, 83, 84}
longe = ('saguao', 'corredor0e', 'corredor0o', 'acesso', 'corredor1e', 'corredor1o')


def usa(sala, sufixo='moveis'):
    nome = area_de.get(sala, 'marco_' + sala) + '.' + sala + '_' + sufixo + ('_longe' if sala in longe and sufixo == 'moveis' else '')
    if nome not in partes: partes[nome] = tuple(Kit(t + ';' + nome) for t in ('malha', 'brilho', 'vidro', 'cristal'))
    px.usar(*partes[nome])
    return partes[nome]


def fecha():
    for kits in partes.values():
        for q in kits: q.bake(34 if q.name[0] in 'mc' else None)
    partes.clear()


def desloca(x, z, yaw, dx, dz):
    a = math.radians(yaw)
    return x + dx * math.cos(a) + dz * math.sin(a), z - dx * math.sin(a) + dz * math.cos(a)


def cartao(p, yaw=0, cor='qualquer'): cartoes.append((cor, p[0], p[1] + 0.004, p[2], yaw))


def cartao_mao(f, y, yaw=0): cartoes.append(('qualquer', f.ponto('mao')[0], y + 0.008, f.ponto('mao')[2], yaw))


def documento(nome, p, yaw=0, parede=False): documentos.append((nome, p[0], p[1] + (0 if parede else 0.004), p[2], yaw, 1 if parede else 0))


def posto(x, y, z, yaw, seed=1, pc=False, cadeira='giro', itens=('papel', 'telefone', 'caneca', 'pasta'), ligado=False, giro=0, quebrado=False, **mais):
    f = px.mesa_escritorio(x, y, z, yaw, seed, itens=(('computador',) if pc else ()) + tuple(itens), **mais)
    if pc: px.computador_antigo(*f.ponto('computador'), yaw, seed, ligado=ligado, quebrado=quebrado)
    if cadeira:
        cx, cz = desloca(x, z, yaw, 0.0 if cadeira != 'caida' else 0.25, 0.78 if cadeira != 'caida' else 1.05)
        if cadeira == 'giro': px.cadeira_giratoria(cx, y, cz, yaw + 180 + giro, seed)
        elif cadeira == 'caida': px.cadeira_giratoria(cx, y, cz, yaw + 60, seed, caida=True)
        else: px.cadeira(cx, y, cz, yaw + 180 + giro, seed, cor=cadeira)
    return f


def lamp(x, y, z, yaw=0, seed=1, alcance=9.0, forca=2.0, pisca=0.1, **mais):
    if seed in apagadas: mais['acesa'] = False
    if mais.get('tipo') == 'pendente' and seed not in apagadas: mais.pop('tipo')
    if mais.get('tipo') == 'pendente': return px.lampada_teto(x, y, z, yaw, seed, alcance=alcance, forca=forca, pisca=pisca, **mais)
    return tz.calha(x, y, z, yaw, seed, alcance=alcance, forca=forca, pisca=pisca, **mais)


def saguao():
    usa('saguao')
    y = t0
    f = tz.balcao_recepcao(36.6, y, 23.6, 0)
    px.computador_antigo(*f.ponto('computador'), 180, 3, quebrado=True)
    px.cadeira_giratoria(35.6, y, 22.4, 20, 2)
    px.cadeira_giratoria(37.9, y, 22.2, 70, 4, caida=True)
    cartao(f.ponto('mesa'), 30)
    encosta(tz.banco_saguao, 45.0, y, 19.6, 270, 1, n=4)
    encosta(tz.banco_saguao, 39.0, y, 18.0, 0, 2, n=3)
    encosta(tz.banco_saguao, 33.6, y, 18.0, 0, 3, n=4)
    encosta(tz.relogio_parede, 30.6, 5.4, 25.2, 90, 1, hora=3, minuto=12, r=0.42)
    encosta(tz.cartaz, 30.6, 3.0, 23.6, 90, 1, texto='AURORA', sub='LUZ PARA TODOS OS DIAS', w=1.2, h=1.7)
    encosta(tz.cartaz, 32.0, 1.75, 18.0, 0, 2, texto='ATENÇÃO', sub='VOCÊ É O ÚLTIMO SENSOR', desenho='olho', cor='HullRed')
    encosta(tz.cartaz, 36.4, 1.75, 18.0, 0, 5, texto='1000 DIAS', sub='SEM ACIDENTES', desenho='torre', cor='LabTeal')
    encosta(px.placa, 43.0, 2.62, 18.0, 0, texto='VESTIÁRIO', simbolo='chuveiro', h=0.13)
    encosta(px.placa, 30.6, 3.2, 20.4, 90, 2, texto='TURBINAS\nCORREDOR CENTRAL', seta=('cima', 'cima'), h=0.12)
    encosta(px.placa, 38.0, 3.4, 29.5, 180, 3, texto='ADMINISTRAÇÃO\nARQUIVO', seta=('dir', 'dir'), h=0.1)
    encosta(tz.extintor, 39.9, 1.0, 29.5, 180)
    for x, z, yaw, s, cor in ((42.0, 27.0, 30, 1, 'ClothRed'), (39.6, 26.7, 110, 2, 'Leather')): px.mala(x, y, z, yaw, s, cor=cor, estado='aberta' if s == 2 else 'deitada')
    px.cone(39.2, y, 28.4, 10)
    lamp(37.8, 8.9, 25.4, 0, 1, 13, 3.0, 0.12, haste=1.4, tipo='pendente')
    lamp(33.0, 8.9, 22.5, 0, 2, 11, 2.4, 0.75, haste=1.4, tipo='pendente')
    lamp(37.8, a1 - 0.45, 19.6, 0, 3, 9, 1.8, 0.2, haste=0.08)
    usa('seguranca')
    f = px.mesa_escritorio(29.75, y, 26.6, 270, 6, w=2.2, itens=('livre', 'caneca'))
    for q in (-0.62, 0.62):
        a = desloca(29.75, 26.6, 270, q, -0.02)
        px.computador_antigo(a[0], y + 0.75, a[1], 270, 4 + int(q > 0), ligado=q < 0, teclado=False, gabinete=False)
    px.cadeira_giratoria(28.62, y, 26.5, 90, 7)
    px.esqueleto(28.62, y, 26.5, 90, 8, pose='sentado', roupa='guarda', assento=0.49)
    encosta(px.armario_metal, 25.0, y, 25.4, 90, 9, n=4, portas='fafe', cor='ClothOlive')
    encosta(px.quadro_avisos, 27.7, 1.65, 29.5, 180, 2, titulo='ESCALA')
    encosta(tz.extintor, 25.0, 1.0, 24.0, 90)
    lamp(27.6, y + 3.1, 26.5, 0, 4, 8, 1.8, 0.1)
    usa('catraca')
    for z, q in ((18.62, False), (19.95, True), (21.35, False), (22.55, False)): tz.catraca(28.7, y, z, 90, 2 if q else 1, quebrada=q)
    encosta(px.placa, 25.0, 2.78, 20.4, 90, 5, texto='SALÃO DAS TURBINAS', simbolo='atencao', cor='Hazard', letra='Black', h=0.12)
    encosta(px.placa, 26.6, 1.9, 18.0, 0, 6, texto='USO DE MÁSCARA\nOBRIGATÓRIO', simbolo='mascara', cor='Hazard', letra='Black', h=0.1)
    encosta(tz.extintor, 25.0, 1.15, 22.4, 90, 3, caixa=True)
    lamp(27.4, y + 3.1, 20.4, 90, 6, 8, 1.7, 0.75)


def arquivo():
    usa('arquivo')
    y = a1
    for i, z in enumerate((21.2, 23.3)): encosta(th.estante_simples, 25.0, y, z, 90, 11 + i, w=2.0, cheia=0.9)
    encosta(px.arquivo_gaveta, 30.3, y, 22.6, 270, 3, n=4)
    f = posto(28.4, y, 28.4, 180, 8, False, None, ('papel', 'pasta', 'livro', 'luminaria'))
    px.cadeira(28.4, y, 27.6, 15, 3, tipo='ripa', cor='WoodLight')
    encosta(tz.cartaz, 30.3, a1 + 1.6, 28.0, 270, 4, texto='SILÊNCIO', sub='O PAPEL TEM MEMÓRIA', desenho='olho', cor='PaintGreen', w=0.6, h=0.85)
    lamp(27.0, y + 3.1, 24.0, 90, 7, 9, 1.8, 0.3)


def vestiario():
    usa('vestiario')
    y = t0
    encosta(px.armario_metal, 45.0, y, 15.5, 270, 1, n=4, portas='faef')
    encosta(th.armario_simples, 45.0, y, 10.4, 270, 2, n=6)
    encosta(th.armario_simples, 36.6, y, 6.5, 0, 3, n=5)
    for i, x in enumerate((37.6, 40.8)):
        th.armario_simples(x - 0.255, y, 11.2, 270, 5 + i * 2, n=6)
        th.armario_simples(x + 0.255, y, 11.2, 90, 6 + i * 2, n=6)
    px.banco_vestiario(43.4, y, 11.9, 90, 1, w=2.0, coisas=False)
    px.banco_vestiario(39.2, y, 11.2, 90, 2, w=2.0)
    px.banco_vestiario(38.6, y, 8.6, 0, 3, w=2.0)
    f = px.esqueleto(42.4, y, 9.4, 150, 11, pose='deitado', roupa='operario')
    cartao_mao(f, y, 20)
    encosta(px.placa, 34.0, 2.72, 9.4, 90, 7, texto='CHUVEIROS', simbolo='chuveiro', h=0.12)
    encosta(tz.cartaz, 34.0, 1.7, 12.6, 90, 6, texto='LAVE-SE', sub='ANTES. DEPOIS. SEMPRE.', desenho='sol', cor='LabTeal')
    encosta(tz.extintor, 39.6, 1.05, 17.7, 180)
    lamp(39.2, y + 3.2, 11.4, 90, 8, 9, 2.0, 0.1)
    lamp(42.6, y + 3.2, 15.4, 0, 9, 8, 1.6, 0.75)
    usa('chuveiros')
    for i in range(5):
        x = 26.6 + i * 1.32
        encosta(px.chuveiro, x, y, 6.5, 0, i)
        if i < 4: encosta(px.divisoria, x + 0.66, y, 6.5, 0, i, comp=1.35)
    encosta(px.placa, 29.9, 2.6, 12.9, 180, 8, texto='3 MINUTOS', simbolo='chuveiro', h=0.13)
    encosta(px.pia, 30.6, y, 12.9, 180, 1)
    encosta(px.pia, 31.6, y, 12.9, 180, 2, quebrado=True)
    encosta(px.pia, 32.6, y, 12.9, 180, 3)
    tz.poca(28.2, y, 9.6, 20, 2, r=0.9, cor='BossReserved00', borda='BossReserved01')
    lamp(29.4, y + 3.0, 9.6, 0, 10, 9, 2.0, 0.2, cor='CoreBlue')
    usa('lavanderia')
    encosta(tz.cabides, 29.6, 1.85, 17.7, 180, 1, w=2.4, n=7, vazios=(1, 4))
    for i, (x, z) in enumerate(((25.6, 14.0), (33.2, 13.8))): tz.tambor_roupa(x, y, z, i * 70, i + 1)
    encosta(tz.tambor_roupa, 31.8, y, 17.7, 180, 7, cor='HullRed')
    px.maca(29.3, y, 15.3, 82, 3, manta='LabWhite')
    encosta(px.placa, 25.0, 1.9, 16.2, 90, 9, texto='ROUPA CONTAMINADA', simbolo='trevo', cor='Hazard', letra='Black', h=0.12)
    lamp(29.3, y + 3.0, 15.6, 0, 11, 8, 1.7, 0.75)


def limpas():
    for nome, x0, x1, z0, z1, y, h, lado in (('limpa1', 18.0, 24.0, 3.6, 10.7, t0, 3.0, 1), ('limpa2', 9.0, 14.0, 1.0, 10.7, a1, 3.0, 2), ('limpa3', -19.3, -12.3, -17.8, -11.7, n2, 2.8, 3)):
        usa(nome)
        xm, zm = (x0 + x1) / 2, (z0 + z1) / 2
        if lado == 1:
            tz.arco_descon(22.2, y, 8.4, 90)
            encosta(px.banco_vestiario, 18.0, y, 5.6, 90, 4, w=1.8, coisas=False)
            encosta(px.pia, 19.9, y, 3.6, 0, 5)
            encosta(px.placa, 18.0, 2.0, 7.6, 90, 11, texto='AR LIMPO\nPODE RESPIRAR', simbolo='cruz', cor='PaintGreen', h=0.14)
            encosta(tz.cabides, 21.6, 1.85, 3.6, 0, 3, w=1.5, n=4, cor='LabWhite', vazios=(2,))
            encosta(px.placa, 19.0, 2.1, 10.7, 180, 12, texto='CORREDOR CENTRAL', seta='dir', h=0.1)
        elif lado == 2:
            tz.arco_descon(11.5, y, 8.6, 0)
            encosta(px.banco_vestiario, 14.0, y, 5.4, 270, 5, w=1.8, coisas=False)
            encosta(px.pia, 10.6, y, 1.0, 0, 6)
            encosta(px.placa, 14.0, a1 + 1.95, 7.6, 270, 13, texto='AR LIMPO\nPODE RESPIRAR', simbolo='cruz', cor='PaintGreen', h=0.14)
        else:
            tz.arco_descon(-14.0, y, -14.8, 90)
            encosta(px.banco_vestiario, -19.3, y, -13.6, 90, 6, w=1.8, coisas=False)
            encosta(px.pia, -15.4, y, -17.8, 0, 7)
            encosta(px.placa, -19.3, n2 + 1.85, -15.2, 90, 14, texto='AR LIMPO\nPODE RESPIRAR', simbolo='cruz', cor='PaintGreen', h=0.14)
        lamp(xm + (0.8 if lado == 3 else 0), y + h, zm - (1.6 if lado != 3 else 0), 90, 20 + lado, 10, 2.6, 0.0, haste=0.06, w=1.5)


def terreo_leste():
    y = t0
    usa('corredor0e')
    encosta(px.placa, 18.6, 2.2, 14.0, 180, 22, texto='REATOR\nBATERIAS\nQUADROS', seta=('esq', 'esq', 'esq'), h=0.11)
    encosta(px.placa, 11.2, 2.2, 11.0, 0, 23, texto='LIMPA 1\nESCADA LESTE', seta=('esq', 'esq'), cor='PaintGreen', h=0.11)
    encosta(px.placa, 16.0, 2.86, 11.0, 0, 24, texto='ESCADA LESTE', simbolo='escada', h=0.1)
    encosta(px.placa, -3.6, 2.2, 14.0, 180, 25, texto='ACESSO AO REATOR', simbolo='trevo', cor='Hazard', letra='Black', h=0.12)
    px.maca(14.4, y, 13.4, 90, 5, reclina=30, manta='PlasterSky')
    encosta(tz.extintor, 7.4, 1.05, 14.0, 180, 1)
    encosta(tz.extintor, -4.6, 1.2, 11.0, 0, 2, caixa=True)
    px.cadeira(2.6, y, 11.75, 30, 7, caida=True)
    px.tubulacao([(17.5, y + 2.96, 13.72), (-6.7, y + 2.96, 13.72)], 3, raio=0.09, lados=8, cor='HullRed', teto=y + 3.2)
    px.tubulacao([(17.5, y + 2.96, 13.4), (-6.7, y + 2.96, 13.4)], 4, raio=0.07, lados=8, cor='LabTeal', teto=y + 3.2, valvulas=(0,))
    for i, x in enumerate((20.8, 8.2, -3.4)): lamp(x, y + 3.2, 12.3, 0, 30 + i, 9, 1.9, (0.1, 0.75, 0.2)[i], haste=0.1)
    usa('baterias')
    for i, x in enumerate((6.6, 9.4, 12.2)):
        if i != 1: tz.estante_baterias(x, y, 7.4, 90, 1 + i, n=6, faltam=((2, True),) if i else ())
        tz.estante_baterias(x, y, 3.7, 90, 4 + i, n=7, faltam=((4, True), (5, True)) if i == 1 else (), vaza=i == 1)
    tz.poca(10.4, y, 5.6, 30, 1, r=0.75, cor='ToxicLight', borda='ToxicDark', brilha=True)
    encosta(px.placa, 14.0, 2.0, 5.6, 270, 26, texto='ÁCIDO', simbolo='atencao', cor='Hazard', letra='Black', h=0.16)
    encosta(tz.quadro_eletrico, 5.95, y, 10.7, 180, 3, n=2)
    tz.bandeja(9.4, y + 2.75, 5.6, 90, 1, l=8.8, haste=0.62)
    lamp(8.0, y + 3.4, 5.8, 90, 33, 9, 1.9, 0.3)
    usa('quadros')
    encosta(px.placa, -6.8, 2.2, 3.6, 90, 27, texto='ALTA TENSÃO', simbolo='raio', cor='Hazard', letra='Black', h=0.16)
    f = px.esqueleto(-1.4, y, 3.6, 100, 15, pose='deitado', roupa='operario')
    cartao_mao(f, y, 80)
    tz.bandeja(-1.2, y + 3.1, 6.3, 0, 2, l=10.6, haste=0.66, w=0.6, cabos=7)
    lamp(-1.2, y + 3.8, 3.4, 0, 34, 9, 2.0, 0.75)
    lamp(-1.4, y + 3.8, 8.9, 0, 35, 8, 1.6, 0.1)


def terreo_oeste():
    y = t0
    usa('acesso')
    encosta(px.placa, -12.0, 2.6, 7.4, 90, 28, texto='REATOR 4', simbolo='trevo', cor='HullRed', h=0.24)
    encosta(tz.cartaz, -7.1, 1.9, 6.4, 270, 7, texto='ATENÇÃO', sub='O AR NÃO AVISA', desenho='olho', cor='HullRed', w=0.8, h=1.15)
    encosta(tz.extintor, -7.1, 1.1, 3.4, 270, 4)
    px.tubulacao([(-11.72, y + 3.72, 13.9), (-11.72, y + 3.72, 1.1)], 5, raio=0.13, lados=8, cor='HullRed', teto=y + 4.0)
    px.tubulacao([(-7.4, y + 3.74, 13.9), (-7.4, y + 3.74, 1.1)], 6, raio=0.11, lados=8, cor='LabTeal', teto=y + 4.0)
    px.lampada_emergencia(-12.0, y + 3.0, 10.0, 90, 1, alcance=9.0, forca=2.6)
    lamp(-9.55, y + 4.0, 5.0, 90, 36, 9, 1.8, 0.75)
    usa('corredor0o')
    encosta(px.placa, -16.0, 2.2, 11.0, 0, 29, texto='OFICINA\nESCADA OESTE\nALMOXARIFADO', seta=('dir', 'dir', 'dir'), h=0.11)
    encosta(px.placa, -25.4, 2.2, 14.0, 180, 30, texto='REATOR', seta='dir', simbolo='trevo', cor='Hazard', letra='Black', h=0.13)
    encosta(px.placa, -27.7, 2.86, 11.0, 0, 31, texto='ESCADA OESTE', simbolo='escada', h=0.1)
    px.caixote(-14.0, y, 13.4, 8, 3, s=0.85)
    px.caixote(-15.1, y, 13.45, -5, 4, s=0.75, aberto=True)
    encosta(tz.extintor, -21.0, 1.05, 14.0, 180, 3)
    px.tubulacao([(-12.4, y + 2.98, 13.72), (-29.6, y + 2.98, 13.72)], 7, raio=0.09, lados=8, cor='HullRed', teto=y + 3.2)
    for i, x in enumerate((-17.0, -25.6)): lamp(x, y + 3.2, 12.3, 0, 37 + i, 9, 1.8, (0.2, 0.75)[i], haste=0.1)
    usa('oficina')
    encosta(tz.bancada, -25.6, y, 4.6, 90, 1, w=2.6)
    encosta(tz.bancada, -25.6, y, 7.6, 90, 2, w=2.2)
    encosta(th.estante_simples, -12.3, y, 3.2, 270, 3, w=2.0, cheia=0.7, cor='ClothBlue')
    tz.tambor_roupa(-13.0, y, 5.6, 30, 9, cor='HullRed')
    px.empilhadeira(-19.8, y, 5.4, 200, 1, quebrada=True)
    encosta(px.cilindro_gas, -12.3, y, 8.2, 270, 1, n=3)
    tz.carretel(-22.8, y, 9.2, 0, 1, deitado=True)
    cartao((-25.2, y + 0.9 + 0.002, 4.0), 90)
    encosta(tz.cartaz, -15.4, 2.0, 10.7, 180, 8, texto='SEGURANÇA', sub='COMEÇA COM VOCÊ', desenho='sol', cor='ClothOlive')
    lamp(-22.0, y + 4.0, 5.6, 0, 39, 10, 2.1, 0.1, tipo='pendente', haste=0.7)
    lamp(-15.6, y + 4.0, 5.6, 0, 40, 9, 1.8, 0.75, tipo='pendente', haste=0.7)
    usa('almox')
    encosta(th.estante_simples, -40.0, y, 11.8, 90, 31, w=2.0, cor='ClothBlue')
    px.caixote(-31.0, y, 2.0, 12, 5, s=0.95, texto='AURORA')
    px.caixote(-32.2, y, 1.8, -8, 6, s=0.8)
    px.caixote(-31.1, y + 0.955, 2.0, 30, 7, s=0.7)
    f = posto(-32.2, y, 13.4, 180, 12, False, None, ('papel', 'prancheta', 'telefone'))
    px.cadeira_giratoria(-32.3, y, 12.5, 40, 5)
    lamp(-35.3, y + 3.8, 4.8, 0, 41, 9, 1.8, 0.75)
    lamp(-34.6, y + 3.8, 11.4, 0, 42, 9, 1.8, 0.1)


def comando():
    y = a1
    usa('controle')
    f = encosta(tz.mimico, -4.6, y, 1.0, 0, 1)
    documento('solto', f.ponto('aviso'), 0)
    encosta(th.armario_tecnico, 1.4, y, 1.0, 0, 21, n=4)
    encosta(th.armario_tecnico, 5.0, y, 1.0, 0, 22, n=4, aberto=(2,))
    m = ('medidores', 'luzes', 'registro', 'luzes')
    for i, (x, z, yaw) in enumerate(((-8.55, 5.4, -24), (-5.9, 4.75, -8), (-3.2, 4.75, 8), (-0.55, 5.4, 24))):
        px.painel_controle(x, y, z, yaw, 3 + i, w=2.4, ligado=i in (1, 3), modulos=m[i % 2:] + m[:i % 2])
        cx, cz = desloca(x, z, yaw, 0.1, 1.15)
        if i == 1: px.cadeira_giratoria(cx, y, cz, yaw + 100, 3, caida=True)
        else: px.cadeira_giratoria(cx, y, cz, yaw + 180 + (0, 0, -60, 25)[i], 4 + i, cor='LabTeal')
        if i == 0:
            f = px.esqueleto(cx, y, cz, yaw + 180, 17, pose='sentado', roupa='jaleco', assento=0.49)
    f = posto(4.6, y, 8.4, 180, 14, True, 'giro', ('telefone', 'papel', 'pasta'), True)
    cartao((4.05, y + 0.752, 8.5), 200)
    encosta(px.arquivo_gaveta, 8.7, y, 9.6, 270, 6, n=2, cor='PlasterMint')
    encosta(tz.relogio_parede, 8.7, a1 + 2.6, 7.2, 270, 2, hora=3, minuto=12, r=0.3)
    encosta(tz.extintor, -4.6, a1 + 0.95, 10.7, 180, 2)
    encosta(px.quadro_negro, -8.2, a1 + 1.65, 10.7, 180, 1, w=3.0)
    encosta(px.placa, 8.7, a1 + 2.62, 4.6, 270, 41, texto='LIMPA 2', simbolo='cruz', cor='PaintGreen', h=0.12)
    for i, (x, z) in enumerate(((-7.44, 6.64), (-1.64, 6.64), (4.63, 5.03))): lamp(x, y + 4.0, z, 0, 50 + i, 10, 2.2, (0.1, 0.75, 0.15)[i], haste=0.5)
    usa('corredor1e')
    encosta(px.placa, 5.9, a1 + 2.0, 11.0, 0, 43, texto='LIMPA 2\nESCADA LESTE\nDOSIMETRIA', seta=('esq', 'esq', 'esq'), cor='PaintGreen', h=0.11)
    encosta(px.placa, 0.4, a1 + 2.0, 11.0, 0, 44, texto='SALA DE CONTROLE', seta='dir', h=0.12)
    encosta(px.placa, 22.9, a1 + 2.0, 14.0, 180, 45, texto='ADMINISTRAÇÃO', seta='dir', h=0.11)
    encosta(tz.banco_saguao, 4.6, y, 11.0, 0, 5, n=4)
    encosta(tz.extintor, -8.4, a1 + 1.0, 11.0, 0, 5)
    for i, x in enumerate((20.4, 9.4, -7.6)): lamp(x, y + 3.1, 12.5, 0, 53 + i, 9, 1.8, (0.75, 0.1, 0.2)[i], haste=0.1)
    usa('dosimetria')
    encosta(px.cama_hospital, 18.0 + 0.65, y, 1.0, 0, 3)
    px.maca(20.4, y, 2.4, 4, 9, tipo='campanha')
    encosta(px.mesa_lab, 24.0, y, 4.0, 270, 5, w=2.4)
    encosta(th.armario_simples, 24.0, y, 7.4, 270, 14, n=3, cor='LabWhite')
    f = posto(19.0, y, 7.4, 90, 15, True, 'LabTeal', ('papel', 'prancheta'))
    cartao((19.1, y + 0.752, 7.9), 80)
    encosta(tz.cartaz, 18.0, a1 + 1.6, 4.6, 90, 9, texto='SUA DOSE', sub='É SEGREDO MÉDICO', desenho='atomo', cor='LabTeal')
    lamp(21.05, y + 3.1, 5.45, 90, 56, 10, 2.1, 0.3)


def administracao():
    y = a1
    usa('escritorios')
    n = 0
    for z in (9.0, 12.3):
        for x in (28.2, 31.0, 33.8):
            n += 1
            if n == 5: continue
            posto(x, y, z, 0 if n % 2 else 0, 30 + n, n in (1, 3, 4), ('giro', 'ClothNavy', 'caida', 'giro', None, 'ClothNavy')[n - 1], (('papel', 'caneca'), ('telefone', 'pasta', 'papel', 'luminaria'), ('papel', 'telefone'), ('pasta', 'caneca'), (), ('papel', 'livro', 'telefone', 'caneca'))[n - 1], n == 4, (n * 37) % 50 - 25, n == 3)
    px.esqueleto(31.0, y, 9.78, 180 + (2 * 37) % 50 - 25, 20, pose='sentado', roupa='jaleco', assento=0.49, cor='ClothKhaki')
    encosta(px.arquivo_gaveta, 31.0, y, 17.7, 180, 7, n=3)
    encosta(px.arquivo_gaveta, 25.0, y, 8.6, 90, 8, n=4, cor='SteelGrayLight')
    encosta(px.quadro_avisos, 25.0, a1 + 1.6, 15.4, 90, 6, titulo='AVISOS', w=2.0)
    encosta(tz.cartaz, 37.3, a1 + 1.7, 14.0, 270, 11, texto='AURORA', sub='UM DIA VOCÊ VOLTA PARA CASA', desenho='sol', cor='TimberRed')
    encosta(tz.relogio_parede, 31.0, a1 + 2.6, 6.5, 0, 3, hora=3, minuto=12)
    cartao((33.4, y + 0.752, 12.45), 10)
    tz.canteiro(36.4, y, 8.2, 90, 2, w=1.8, d=0.7)
    tz.planta_mutante(36.4, y + 0.5, 8.0, 0, 5, h=1.7, folhas=9)
    lamp(29.0, y + 3.3, 10.8, 0, 57, 10, 2.0, 0.1)
    lamp(34.0, y + 3.3, 14.6, 0, 58, 9, 1.7, 0.75)
    usa('diretor')
    f = px.mesa_escritorio(41.2, y, 9.0, 0, 41, w=2.2, d=0.95, cor='WoodDark', tampo='WoodDark', itens=('luminaria_acesa', 'livro', 'papel', 'telefone', 'caneca'))
    px.cadeira_giratoria(41.0, y, 9.95, 200, 9, cor='Leather')
    px.cadeira(40.4, y, 7.9, 10, 9, tipo='ripa', cor='WoodDark')
    px.cadeira(42.1, y, 7.8, -14, 10, tipo='ripa', cor='WoodDark')
    encosta(px.arquivo_gaveta, 45.0, y, 12.0, 270, 9, n=3, cor='WoodDark')
    encosta(tz.cartaz, 39.4, a1 + 1.8, 17.7, 180, 12, texto='INAUGURAÇÃO', sub='CHOVEU SÓ EM CIMA DELE', desenho='torre', cor='BossReserved05', w=0.9, h=1.2)
    tz.canteiro(44.4, y, 15.6, 90, 3, w=1.6, d=0.65)
    cartao(f.ponto('tampo'), 20)
    lamp(41.2, y + 3.3, 12.6, 0, 59, 9, 1.6, 0.2, tipo='pendente', haste=0.5)


def oeste_alto():
    y = a1
    usa('calculo')
    encosta(tz.maquina_fita, -21.4, y, 1.0, 0, 1, n=5)
    tz.maquina_fita(-21.8, y, 5.6, 0, 3, n=4)
    f = posto(-14.8, y, 8.4, 270, 16, True, 'giro', ('papel', 'caneca'), True, 10)
    posto(-14.8, y, 6.4, 270, 17, True, 'caida', ('papel', 'telefone'))
    cartao((-14.7, y + 0.752, 8.95), 260)
    encosta(px.quadro_negro, -14.6, a1 + 1.6, 1.0, 0, 3, w=2.2, h=1.1)
    tz.bandeja(-21.6, y + 2.75, 4.6, 0, 3, l=7.0, haste=0.52, w=0.5, cabos=6)
    lamp(-21.0, y + 3.3, 4.6, 0, 60, 9, 1.9, 0.1, cor='CoreBlue', haste=0.1)
    lamp(-15.8, y + 3.3, 7.4, 90, 61, 8, 1.7, 0.75)
    usa('corredor1o')
    encosta(px.placa, -23.0, a1 + 2.0, 11.0, 0, 46, texto='CANTINA\nESCADA OESTE', seta=('dir', 'dir'), h=0.11)
    encosta(px.placa, -21.0, a1 + 2.0, 14.0, 180, 47, texto='CONTROLE', seta='dir', h=0.12)
    encosta(tz.banco_saguao, -24.6, y, 14.0, 180, 6, n=3)
    lamp(-21.6, y + 3.1, 12.5, 0, 62, 9, 1.8, 0.75, haste=0.1)
    usa('cantina')
    for i, (x, z, yaw) in enumerate(((-37.4, 6.1, 0), (-34.6, 6.2, 4), (-34.5, 8.5, 0), (-37.4, 11.2, 2))): tz.mesa_cantina(x, y, z, yaw, 1 + i, posta=(2, 0, 3, 1, 2, 1)[i])
    encosta(tz.balcao_cozinha, -35.8, y, 4.6, 180, 1, w=5.2, cubas=5)
    encosta(th.estante_simples, -34.9, y, 1.0, 0, 41, cor='SteelGrayLight')
    encosta(tz.cartaz, -29.7, a1 + 1.7, 3.5, 270, 13, texto='SOPA', sub='SEGUNDA A DOMINGO', desenho='sol', cor='ClothOrange')
    encosta(px.quadro_avisos, -29.7, a1 + 1.6, 8.4, 270, 8, titulo='CARDÁPIO')
    encosta(tz.relogio_parede, -37.8, a1 + 2.7, 14.0, 180, 4, hora=3, minuto=12)
    lamp(-36.2, y + 3.5, 6.4, 0, 63, 10, 2.1, 0.1, tipo='pendente', haste=0.6)
    lamp(-33.2, y + 3.5, 11.2, 0, 64, 9, 1.8, 0.4, tipo='pendente', haste=0.6)


def alto():
    y = a2
    usa('corredor2')
    encosta(px.placa, 12.6, a2 + 2.0, 11.0, 0, 48, texto='ESCADA LESTE', seta='esq', simbolo='escada', h=0.11)
    encosta(px.placa, 6.6, a2 + 2.0, 11.0, 0, 49, texto='GALERIA DO REATOR', seta='dir', simbolo='trevo', cor='Hazard', letra='Black', h=0.11)
    encosta(px.placa, -10.6, a2 + 2.0, 11.0, 0, 50, texto='LABORATÓRIO', seta='dir', h=0.12)
    px.duto_ar([(17.0, y + 2.75, 13.5), (-13.6, y + 2.75, 13.5)], 1, w=0.6, h=0.45, teto=y + 3.1, grelhas=(0.2, 0.6))
    th.tambor(-2.6, y, 13.5, 20, 3)
    th.tambor(-3.3, y, 13.4, 70, 4, cor='ClothBlue')
    encosta(tz.extintor, 0.4, a2 + 1.0, 11.0, 0, 6)
    lamp(1.6, y + 3.1, 12.2, 0, 65, 11, 2.0, 0.3, haste=0.1)
    usa('ventilacao')
    for i, x in enumerate((-8.6, -4.8, -1.0)): tz.ventilador(x, y + 0.075, 3.0, 0, 1 + i, giro=i * 23)
    px.duto_ar([(-11.4, y + 3.5, 5.6), (13.2, y + 3.5, 5.6)], 2, w=1.0, h=0.7, teto=y + 4.1, grelhas=(0.3, 0.7))
    px.gerador(7.6, y, 4.2, 90, 1)
    th.tambor(9.4, y, 2.2, 10, 5, cor='HullRed')
    th.tambor(10.1, y, 1.9, 60, 6, cor='HullRed')
    encosta(th.armario_tecnico, 13.9, y, 5.6, 270, 23, n=2, cor='SteelGrayLight', luzes=False)
    f = encosta(px.esqueleto, -12.0, y, 6.8, 90, 21, pose='encostado', roupa='operario')
    cartao_mao(f, y, 60)
    lamp(-4.6, y + 4.1, 8.4, 0, 67, 10, 1.9, 0.2, tipo='pendente', haste=0.5)
    lamp(8.6, y + 4.1, 7.6, 0, 68, 9, 1.7, 0.75, tipo='pendente', haste=0.5)
    usa('laboratorio')
    for i, z in enumerate((3.6, 6.8)):
        px.mesa_lab(-21.6, y, z, 0, 6, w=2.4, estante=True, microscopios=0) if i == 0 else px.mesa_escritorio(-21.6, y, z, 0, 7, w=2.0, itens=('livre', 'papel', 'prancheta'))
        (px.mesa_lab(-18.4, y, z, 0, 8 + i, w=2.4, estante=False, microscopios=1) if i else th.estante_simples(-18.4, y, z, 0, 8, w=2.0, cheia=0.3, cor='SteelGrayLight'))
    encosta(px.tanque_especime, -25.6, y, 3.4, 90, 2, especime='criatura', numero='31')
    encosta(th.armario_simples, -14.4, y, 6.2, 270, 15, n=4, cor='LabWhite')
    encosta(px.quadro_negro, -14.4, a2 + 1.65, 9.9, 270, 4, w=2.4)
    encosta(px.pia, -22.0, y, 14.0, 180, 8)
    encosta(px.pia, -21.0, y, 14.0, 180, 9)
    f = posto(-17.6, y, 13.2, 180, 18, False, 'LabTeal', ('papel', 'prancheta', 'livro'))
    cartao((-18.8, y + 0.92, 7.0), 10)
    lamp(-20.0, y + 3.3, 5.2, 0, 69, 10, 2.0, 0.1)
    lamp(-19.0, y + 3.3, 11.4, 0, 70, 9, 1.7, 0.75)
    usa('terraco')
    for i, (x, z, w, yaw) in enumerate(((-38.9, 5.6, 5.0, 90), (-35.0, 4.6, 3.4, 90), (-35.0, 9.6, 3.6, 90), (-31.2, 4.4, 4.4, 90))):
        tz.canteiro(x, y, z, yaw, 10 + i, w=w, d=1.1, neve=True)
        rng = random.Random(i)
        n = round(w / 2.2)
        for q in range(n): tz.planta_mutante(x + rng.uniform(-0.15, 0.15), y + 0.49, z + (q - (n - 1) / 2) * 1.9, q * 77, 20 + i * 5 + q, h=rng.choice((1.1, 1.7, 2.3)), folhas=rng.choice((7, 9)), flor=q % 2 == 0, cor=rng.choice(('RotFlesh', 'PaintGreen', 'ToxicDark')))
    spot('luz', -36.6, a2 + 2.2, 7.0, 10, (9, 2.0, 0.8), 'ToxicGlow')


def azul():
    k, g, v, c = usa('azul')
    y = n1
    x, z = 10.2, 1.9
    hist.maquete_ilha(x, y, z, 0, 1, raio=1.05)
    a = tz.trafo(7.55, y, 2.6, 90, 1)
    b = tz.trafo(12.85, y, 2.6, 270, 2)
    for f, s in ((a, 1), (b, -1)):
        for i in range(3):
            p = Vector(f.ponto('fase%d' % i))
            alto = 3.1 - 0.12 * i
            k.path([p, p + Vector((s * 0.12, 0.35, 0)), (p.x + s * 0.5, y + alto, p.z * 0.6 + z * 0.4), (x - s * 0.55, y + alto, z + (i - 1) * 0.25), (x - s * 0.22, y + 2.7 - i * 0.06, z + (i - 1) * 0.18), (x - s * 0.14, y + 2.05, z + (i - 1) * 0.1)], 0.045, 8, ('ClothBlack', 'HullRed', 'ClothBlack')[i])
    k.tube((x, y + 1.86, z), (x, y + 2.08, z), 0.36, 0.42, 18, 'MetalPlateDark')
    k.tube((x, y + 2.08, z), (x, y + 2.16, z), 0.46, None, 18, 'SteelGrayLight')
    for i in range(4):
        t = math.tau * (i + 0.5) / 4
        k.tube((x + math.cos(t) * 0.4, y + 2.1, z + math.sin(t) * 0.4), (x + math.cos(t) * 0.4, y + 3.42, z + math.sin(t) * 0.4), 0.03, None, 7, 'MetalPlateDark')
    g.tube((x, y + 1.8, z), (x, y + 1.862, z), 0.2, 0.26, 14, 'CoreBlue')
    g.tube((x, y + 1.42, z), (x, y + 1.8, z), 0.012, None, 6, 'CoreBlue')
    for s in (-1, 1): encosta(tz.quadro_eletrico, x + s * 2.9, y, 7.3, 180, 30 + s, n=1, cor='SlateRock', tensao='896 MW')
    f = px.mesa_escritorio(10.2, y, -1.0, 0, 50, w=1.4, itens=('luminaria', 'livre'))
    documento('azul', f.ponto('tampo'), 0)
    encosta(px.placa, 14.0, n1 + 2.1, -0.4, 270, 60, texto='CONTORNO', cor='ClothNavy', h=0.2)
    spot('luz', x, y + 1.7, z, 6, (8, 4.0, 0.7), 'CoreBlue')
    spot('luz', x, y + 2.9, z - 2.2, 10, (6, 1.5, 0.9), 'CoreBlue')


def amarela():
    k, g, v, c = usa('amarela')
    y = n2
    for i in range(9):
        x = -3.02 + i * 1.66
        encosta(px.cama_ferro, x, y, 3.7, 180, 7, manta='ClothKhaki', arrumada=True) if i != 8 else encosta(px.cama_ferro, x, y, 3.7, 180, 7, manta='ClothKhaki', arrumada=False)
        hist.roupa_dobrada(x, y, 0.9, 180, 2)
        k.box((x, y + 1.72, 3.69), (0.34, 0.26, 0.03), 'EyeWhite', bevel=0.006)
        px.placa(x, y + 1.72, 3.674, 180, 61 + i, texto=str(i + 1), cor='LabTeal', h=0.15)
        with k.frame(x, y + 2.2, 3.7, 180):
            k.box((0, 0, 0.04), (0.5, 0.08, 0.08), 'MetalPlate', bevel=0.012)
            (g if i != 8 else k).push(k.m)
            (g if i != 8 else k).box((0, -0.047, 0.045), (0.42, 0.018, 0.05), 'Flash' if i != 8 else 'ClothGray')
            (g if i != 8 else k).stack.pop()
    encosta(tz.relogio_parede, 11.2, n2 + 2.3, 0.0, 270, 5, hora=3, minuto=12, r=0.3)
    f = posto(3.0, y, -3.2, 0, 51, False, None, ('prancheta', 'luminaria_acesa', 'papel'), cor='PlasterMint')
    px.cadeira(3.0, y, -2.35, 200, 51, cor='LabTeal')
    documento('amarelo', f.ponto('tampo'), 0)
    encosta(th.armario_simples, 5.8, y, -3.7, 0, 52, n=4, cor='LabWhite')
    lamp(0.4, y + 3.3, -0.4, 0, 71, 9, 1.8, 0.0)
    lamp(7.4, y + 3.3, -0.4, 0, 72, 9, 1.8, 0.0)


def vermelha():
    k, g, v, c = usa('vermelha')
    y = a3
    zc = -30.0
    comp, larg = 7.4, 1.7
    x0 = 0.2
    k.box((x0, y + 0.74, zc), (comp, 0.07, larg), 'WoodDark', bevel=0.02)
    k.box((x0, y + 0.685, zc), (comp - 0.3, 0.05, larg - 0.3), 'TimberRedDark')
    for s in (-1, 0, 1):
        k.box((x0 + s * 2.6, y + 0.36, zc), (0.5, 0.62, 0.7), 'TimberRedDark', bevel=0.02)
        k.box((x0 + s * 2.6, y + 0.04, zc), (0.8, 0.08, 1.2), 'WoodDark', bevel=0.015)
    k.solid(k.m, [(x0 + s * comp / 2, y + h, zc + q * larg / 2) for s in (-1, 1) for q in (-1, 1) for h in (0, 0.775)])
    fim = Vector((x0 + comp / 2 + 0.9, y, zc))
    for i in range(6):
        for s in (-1, 1):
            x = x0 - comp / 2 + 0.75 + i * 1.18
            z = zc + s * (larg / 2 + 0.42)
            olha = math.degrees(math.atan2(fim.x - x, fim.z - z))
            px.cadeira(x, y, z, olha, 60, tipo='ripa', cor='WoodDark')
            if (i, s) != (5, 1):
                px_, pz_ = x + 0.1, zc + s * 0.52
                k.box((px_, y + 0.778, pz_), (0.29, 0.006, 0.21), 'Paper', (0, 0, 0))
                k.box((px_ + 0.2, y + 0.783, pz_), (0.014, 0.014, 0.15), 'ClothBlack')
    anel = lambda q, h, n=32: [(fim.x + math.cos(math.tau * s / n) * q, y + h, fim.z + math.sin(math.tau * s / n) * q) for s in range(n)]
    k.rings([anel(0.52, 0.002), anel(0.52, 0.007)], 'StoneDust', (False, True))
    m = 48
    fora = []
    for s in range(m):
        t = math.tau * s / m
        q = 1.72 + 0.2 * math.sin(3 * t + 0.6) + 0.1 * math.sin(5 * t + 2)
        fora.append((min(6.52, fim.x + math.cos(t) * q), y + 0.006, fim.z + math.sin(t) * q))
    c.rings([fora, [(fim.x + (p[0] - fim.x) * 0.97, y + 0.012, fim.z + (p[2] - fim.z) * 0.97) for p in fora], anel(0.56, 0.012, m), anel(0.545, 0.004, m)], 'ClothBlack', (False, False))
    hist.relogio_pulso(x0 + comp / 2 - 0.35, y + 0.776, zc + 0.05, 90, 1)
    documento('vermelho', (x0 + comp / 2 - 1.0, y + 0.776, zc - 0.1), 270)
    for i, x in enumerate((-2.6, 1.0, 4.6)): encosta(tz.cartaz, x, a3 + 1.8, -33.5, 0, 20 + i, texto=('CONTORNO', 'ACORDO', 'AURORA')[i], sub=('FASE 1', 'TODOS OS DIAS', 'LUZ PARA SEMPRE')[i], desenho=('atomo', 'olho', 'sol')[i], cor=('ClothNavy', 'TimberRedDark', 'LabTeal')[i], w=0.8, h=1.1)
    for i, x in enumerate((-1.4, 1.9)): lamp(x, y + 3.6, zc, 0, 73 + i, 9, 2.4, 0.05, tipo='pendente', haste=0.9)
    spot('luz', fim.x, y + 2.7, fim.z, 4, (6, 3.2, 0.6), 'Flash')


def subsolo1():
    y = n1
    usa('cabos')
    encosta(tz.suporte_cabos, 3.4, y, 10.7, 180, 1, l=5.6)
    encosta(th.estante_simples, 12.0, y, 10.7, 180, 2, cheia=0.6)
    encosta(th.estante_simples, 4.6, y, 7.6, 0, 4, cheia=0.4)
    tz.poca(2.0, y, 9.1, 10, 4, r=0.7, cor='SlateDark', borda='SlateRock')
    lamp(6.4, y + 3.2, 9.15, 0, 75, 8, 1.7, 0.75, haste=0.12)
    lamp(-2.6, y + 3.2, 9.15, 0, 76, 8, 1.6, 0.2, haste=0.12)
    usa('reles')
    px.cadeira(2.5, y, -0.25, 10, 12)
    f = px.mesa_escritorio(2.6, y, 0.5, 180, 55, itens=('livre', 'papel', 'caneca'))
    cartao(f.ponto('tampo'), 200)
    tz.bandeja(0.4, y + 2.4, 1.6, 0, 4, l=11.0, haste=0.58, w=0.5, cabos=6)
    lamp(0.4, y + 3.0, 5.4, 0, 77, 9, 1.8, 0.3, haste=0.1)
    usa('anel')
    for i, (a, b, r, cor) in enumerate((((-10.7, n1 + 2.5, -5.0), (-10.7, n1 + 2.5, -26.2), 0.12, 'HullRed'), ((10.7, n1 + 2.5, -5.0), (10.7, n1 + 2.5, -26.2), 0.12, 'LabTeal'), ((-10.4, n1 + 2.5, -26.2), (10.4, n1 + 2.5, -26.2), 0.1, 'Rust'))): px.tubulacao([(q[0], n1 + 2.63, q[2]) for q in (a, b)], 10 + i, raio=r * 0.85, cor=cor, teto=n1 + 2.8, valvulas=(0,) if i % 2 else (), gelo=i == 2, lados=8)
    encosta(px.placa, -11.0, n1 + 1.9, -13.4, 90, 74, texto='REJEITOS', seta='esq', simbolo='trevo', cor='Hazard', letra='Black', h=0.12)
    encosta(px.placa, 11.0, n1 + 1.9, -17.6, 270, 75, texto='TORRE', seta='dir', h=0.14)
    encosta(px.placa, 11.0, n1 + 1.9, -13.2, 270, 76, texto='DESCE', seta='esq', simbolo='escada', h=0.12)
    encosta(px.placa, 2.4, n1 + 1.9, -4.5, 180, 77, texto='SALA DE RELÉS', seta='esq', h=0.1)
    for i, (x, z, yaw, cor) in enumerate(((-9.6, -11.0, 90, 'LightBladeRed'), (9.6, -20.6, 90, 'LightBladeRed'))): lamp(x, y + 2.8, z, yaw, 78 + i, 9, 1.6, (0.75, 0.2)[i], haste=0.08)
    px.lampada_emergencia(-5.0, n1 + 2.2, -4.5, 180, 3, alcance=8.0, forca=1.8)
    usa('residuos')
    rng = random.Random(4)
    for i in range(4):
        for j in range(3):
            if (i, j) in ((3, 1), (1, 2)): continue
            th.tambor(-18.9 + j * 0.68, y, -13.2 - i * 0.7, rng.uniform(0, 360), 13 + i * 3 + j)
    for i in range(3): th.tambor(-18.9 + i * 0.68, y + 0.885, -13.25, i * 50, 30 + i)
    tz.poca(-14.8, y, -20.2, 0, 5, r=1.0, cor='ToxicLight', borda='ToxicDark', brilha=True)
    encosta(px.placa, -15.4, n1 + 2.1, -22.5, 0, 78, texto='REJEITOS\nNÍVEL 3', simbolo='trevo', cor='Hazard', letra='Black', h=0.18)
    f = px.esqueleto(-13.6, y, -14.4, 130, 26, pose='bracos', roupa='operario', cor='HazmatSuit')
    cartao_mao(f, y, 70)
    lamp(-13.5, y + 3.2, -17.0, 90, 80, 9, 1.8, 0.75, cor='ToxicGlow')
    usa('tunel')
    px.tubulacao([(12.8, n1 + 0.62, -21.12), (25.4, n1 + 0.62, -21.12)], 20, raio=0.24, cor='LabTeal', piso=n1)
    px.tubulacao([(12.8, n1 + 2.5, -18.8), (25.4, n1 + 2.5, -18.8)], 21, raio=0.12, lados=8, cor='Rust', teto=n1 + 2.9, gelo=True)
    lamp(15.4, y + 2.9, -20.0, 0, 81, 8, 1.6, 0.75, haste=0.08)


def subsolo2():
    y = n2
    usa('bombas')
    encosta(tz.quadro_eletrico, -22.5, y, 4.4, 90, 40, n=3, tensao='6 kV')
    encosta(px.placa, -5.8, n2 + 2.6, 2.0, 270, 80, texto='BOMBA 4\nBOMBA 5\nBOMBA 6', cor='LabTeal', h=0.2)
    encosta(px.placa, -12.6, n2 + 2.2, -3.4, 0, 81, texto='DRENAGEM', seta='esq', h=0.13)
    px.bomba_agua(-14.0, y, 3.0, 20, 1, escala=1.5, cor='HullRed')
    tz.poca(-13.6, y, 0.6, 15, 6, r=1.3, cor='SlateDark', borda='SlateRock')
    lamp(-16.4, n2 + 7.8, 2.6, 0, 82, 13, 2.6, 0.1, tipo='pendente', haste=1.2)
    lamp(-9.6, n2 + 7.8, 4.4, 0, 83, 12, 2.2, 0.75, tipo='pendente', haste=1.2)
    px.lampada_emergencia(-22.5, n2 + 2.6, 7.6, 90, 6, alcance=9.0, forca=2.0)
    usa('dreno')
    encosta(px.placa, -12.0, n2 + 1.9, -12.6, 90, 82, texto='LIMPA 3', seta='esq', simbolo='cruz', cor='PaintGreen', h=0.12)
    lamp(-10.5, y + 2.9, -10.4, 90, 84, 9, 1.7, 0.75, haste=0.08)
    usa('passagem')
    px.tubulacao([(-8.4, n2 + 2.72, -6.72), (11.0, n2 + 2.72, -6.72)], 32, raio=0.14, lados=8, cor='LabTeal', teto=n2 + 3.2)
    encosta(px.placa, 5.0, n2 + 1.9, -7.0, 0, 84, texto='ESCADA DO ANEL', seta='esq', simbolo='escada', h=0.11)
    encosta(px.placa, -4.6, n2 + 1.9, -7.0, 0, 85, texto='BOMBAS\nLIMPA 3', seta=('dir', 'dir'), cor='PaintGreen', h=0.11)
    lamp(5.6, y + 3.2, -5.5, 0, 85, 9, 1.8, 0.2, haste=0.08)


def turbina():
    k, g, v, c = usa('turbina', 'grande')
    y = t0
    for s in (-1, 1): k.box((-35.37, y + 0.045, 23.5 + s * 0.76), (9.1, 0.1, 0.08), 'Rust')
    k.box((-30.76, y + 0.29, 23.5), (0.22, 0.6, 1.8), 'HullRed', bevel=0.04, solid=True)
    w = tz.vagao_plataforma(-34.9, y + 0.1, 23.5, 90, 1, l=6.4)
    px.caixote(-36.6, y + 1.24, 23.3, 4, 60, w=1.5, h=1.0, d=1.2, texto='AURORA')
    px.caixote(-34.6, y + 1.24, 23.7, -9, 61, s=0.9)
    th.tambor(-33.2, y + 1.24, 23.2, 30, 62)
    th.tambor(-32.8, y + 1.24, 24.0, 80, 63, cor='ClothBlue')
    usa('turbina')
    px.caixote(-38.6, y, 18.4, 10, 65, s=1.0, texto='AURORA')
    px.caixote(-37.4, y, 18.2, -14, 66, s=0.8, aberto=True)
    tz.carretel(-26.2, y, 30.7, 0, 4, deitado=True)
    px.entulho_teto(-16.6, y, 21.6, 40, 1, r=1.6, telhas=True)
    px.entulho_teto(-27.8, y, 21.8, 160, 2, r=1.0)
    px.entulho_teto(-14.4, y, 27.6, 260, 3, r=1.4)
    tz.entulho(-22.4, y, 19.9, 20, 5, r=1.2, n=12)
    for x, z, r_, h, s in ((-17.4, 27.0, 1.5, 0.5, 11), (-29.0, 27.0, 1.2, 0.45, 12)): px.neve_monte(x, y, z, s * 40, s, r=r_, h=h)
    for x, z, l, yaw, s in ((-24.7, 18.92, 4.2, 0, 1), (-17.2, 17.12, 9.0, 0, 2), (-13.92, 23.6, 6.0, 90, 3)): tz.pingentes(x, 14.62, z, yaw, s, l=l, n=round(l * 2.2), maior=1.1)
    f = px.esqueleto(-29.6, y, 19.9, 70, 30, pose='bracos', roupa='operario')
    cartao_mao(f, y, 50)
    for i, (x, h) in enumerate(((19.2, 14), (12.0, 15), (1.0, 16), (-8.4, 17))): px.barril(x, y, 19.2 + 0.2 * (i % 2), i * 50, h, cor=('ClothBlue', 'MechaYellow', 'HullRed', 'ClothBlue')[i], simbolo=('', 'trevo', 'fogo', '')[i])
    px.tubulacao([(22.6, y + 3.3, 19.9), (-10.6, y + 3.3, 19.9)], 70, raio=0.3, cor='LabTeal', teto=a1 - 0.24, cada=6.0)
    px.tubulacao([(22.6, y + 3.6, 29.0), (-10.6, y + 3.6, 29.0)], 71, raio=0.2, cor='HullRed', teto=a1 - 0.24, cada=6.0)
    encosta(px.placa, 24.0, 3.1, 20.4, 270, 72, texto='SAGUÃO\nSAÍDA', seta=('cima', 'cima'), cor='PaintGreen', h=0.12)
    encosta(px.placa, 18.0, 2.0, 14.4, 0, 73, texto='CORREDOR CENTRAL', seta='esq', h=0.12)
    encosta(px.placa, -6.0, 2.4, 14.4, 0, 74, texto='REATOR 4', seta='dir', simbolo='trevo', cor='HullRed', h=0.2)
    encosta(tz.extintor, 4.4, 1.05, 14.4, 0, 8, caixa=True)
    y = a1
    for i, x in enumerate((14.0, -3.2)):
        px.placa(x, y + 0.65, 21.24, 180, 75 + i, texto='TURBINA %d' % (i + 1), cor='LabTeal', h=0.3)
    px.barreira_concreto(-10.6, y, 30.4, 90, 1)
    px.cone(-10.0, y, 28.9, 20, 2)
    encosta(tz.bancada, 20.6, y, 32.5, 180, 5, w=2.0, painel=False)
    px.caixote(1.8, y, 30.8, 15, 67, s=0.9)
    encosta(px.placa, -33.0, y + 2.0, 14.4, 0, 76, texto='CANTINA', seta='dir', h=0.13)
    encosta(px.placa, 18.4, y + 1.9, 14.4, 0, 77, texto='CONTROLE\nADMINISTRAÇÃO', seta=('esq', 'esq'), h=0.12)


def reator():
    k, g, v, c = usa('reator', 'grande')
    y = t0
    cx, cz = nucleo
    rng = random.Random(21)
    mx, mz = -9.4, -14.6
    for s in (-1, 1): k.box((mx + s * 1.3, y + 0.06, -14.0), (0.14, 0.12, 22.0), 'MetalPlateDark')
    k.box((mx, y + 0.62, mz), (3.4, 0.7, 2.6), 'Hazard', bevel=0.06, solid=True)
    for sx in (-1, 1):
        for sz in (-0.8, 0.8): k.tube((mx + sx * 1.3 - 0.1, y + 0.3, mz + sz), (mx + sx * 1.3 + 0.1, y + 0.3, mz + sz), 0.2, None, 14, 'MetalDark')
    k.box((mx, y + 1.15, mz), (2.4, 0.4, 2.0), 'MetalPlateDark', bevel=0.04)
    anel = lambda q, h, n=16: [(mx + math.cos(math.tau * s / n) * q, y + h, mz + math.sin(math.tau * s / n) * q) for s in range(n)]
    k.rings([anel(0.78, 1.3), anel(0.78, 5.0), anel(0.62, 5.3), anel(0.62, 9.4), anel(0.84, 9.7), anel(0.84, 11.0), anel(0.5, 11.4)], lambda i, s: ('LabTeal', 'MetalPlateDark', 'LabTeal', 'Hazard', 'HullRed', 'MetalPlateDark')[i], (True, True), True)
    for h in (2.2, 3.4, 4.6, 6.4, 7.8): k.rings([anel(0.79 if h < 5 else 0.63, h), anel(0.88 if h < 5 else 0.72, h), anel(0.88 if h < 5 else 0.72, h + 0.16), anel(0.79 if h < 5 else 0.63, h + 0.16)], 'MetalPlateDark', (False, False))
    k.rings([anel(0.8, 5.36, 12), anel(1.75, 5.36, 12), anel(1.75, 5.46, 12), anel(0.6, 5.46, 12)], 'MetalPlate', (False, False))
    for s in range(12):
        a, b = anel(1.68, 5.46, 12)[s], anel(1.68, 5.46, 12)[(s + 1) % 12]
        k.tube(a, (a[0], a[1] + 1.0, a[2]), 0.022, None, 5, 'MetalPlateDark')
        for h in (0.5, 1.0): k.tube((a[0], a[1] + h, a[2]), (b[0], b[1] + h, b[2]), 0.024, None, 5, 'Hazard')
    for s in (-0.22, 0.22): k.tube((mx + s, y + 1.35, mz - 0.95), (mx + s, y + 5.4, mz - 0.95), 0.025, None, 5, 'MetalDark')
    for i in range(12): k.tube((mx - 0.22, y + 1.6 + i * 0.32, mz - 0.95), (mx + 0.22, y + 1.6 + i * 0.32, mz - 0.95), 0.018, None, 5, 'MetalDark')
    k.solid(k.m, [(mx + math.cos(math.tau * s / 8) * 0.9, y + h, mz + math.sin(math.tau * s / 8) * 0.9) for s in range(8) for h in (0.9, 11.0)])
    usa('reator')
    for i in range(44):
        a, q = rng.random() * math.tau, 6.9 + 3.6 * rng.random() ** 1.6
        x, z = cx + math.cos(a) * q, cz + math.sin(a) * q
        if abs(x - mx) < 1.9 and abs(z - mz) < 1.8 or abs(x + 9.4) < 1.95 or x < -11: continue
        k.box((x, y + 0.04 + 0.004 * (i % 5), z), (0.6, 0.16 + 0.018 * (i % 5), 0.6), ('Hazard', 'ClothRed', 'LabTeal', 'MetalPlate', 'MetalPlate')[i % 5], (rng.uniform(0, 90), rng.choice((0, 0, 9)), 0), 0.05)
    tz.entulho(13.2, y, -26.6, 0, 1, r=2.2, n=20, maior=1.1, ferro=5)
    tz.entulho(9.6, y, -31.4, 90, 2, r=1.8, n=16, maior=0.9, ferro=4)
    tz.entulho(14.0, y, -19.4, 200, 3, r=1.6, n=14, maior=0.8, ferro=3)
    px.entulho_teto(1.4, y, -4.2, 30, 4, r=1.5, telhas=True)
    px.entulho_teto(-10.6, y, -26.2, 130, 5, r=1.3)
    px.neve_monte(8.4, y, -27.6, 20, 5, r=2.4, h=0.75)
    px.neve_monte(12.6, y, -15.4, 80, 6, r=1.7, h=0.5)
    px.neve_monte(1.6, y, -29.4, 150, 7, r=1.7, h=0.5)
    encosta(px.placa, -4.4, 2.6, 0.4, 180, 90, texto='REATOR 4\nNÃO FIQUE. NÃO OLHE.', simbolo='trevo', cor='Hazard', letra='Black', h=0.2)
    for i, (x, z) in enumerate(((-14.9, -3.6), (-14.2, -4.3), (-15.2, -4.9))): (px.barril if i == 0 else th.tambor)(x, y, z, i * 60, 90 + i)
    encosta(tz.quadro_eletrico, 5.0, y, 0.4, 180, 50, n=5, abertos=(1,), tensao='900 MW')
    encosta(px.quadro_avisos, -13.4, 1.65, 0.4, 180, 9, titulo='REGRAS')
    px.lampada_emergencia(-16.0, y + 3.4, -12.0, 90, 9, alcance=10.0, forca=2.4)


def piscinas():
    usa('piscina')
    y = t0
    encosta(tz.cartaz, -42.0, 2.0, -9.6, 90, 14, texto='NÃO NADE', sub='NEM PENSE', desenho='olho', cor='Tarp', w=0.9, h=1.2)
    encosta(px.placa, -42.0, 2.1, -17.4, 90, 92, texto='PROFUNDIDADE 9 M', simbolo='atencao', cor='Hazard', letra='Black', h=0.16)
    encosta(px.placa, -17.0, 3.5, -22.5, 270, 93, texto='REATOR 4', simbolo='trevo', cor='HullRed', h=0.2)
    encosta(px.placa, -23.6, 2.2, 0.4, 180, 94, texto='OFICINA', seta='dir', h=0.13)
    encosta(th.armario_tecnico, -34.4, y, 0.4, 180, 51, n=4, cor='SteelGrayLight', luzes=False)
    for i in range(3): th.tambor(-40.9 + i * 0.72, y, -25.6, i * 40, 95 + i)
    encosta(tz.extintor, -17.0, 1.05, -10.4, 270, 9, caixa=True)
    px.neve_monte(-38.8, y, -23.6, 10, 8, r=1.1, h=0.35)
    usa('piscina', 'fundo_moveis')
    f = px.esqueleto(-25.6, n2, -6.4, 90, 33, pose='deitado', roupa='mergulhador')
    cartao_mao(f, n2, 30)
    tz.poca(-31.4, n2, -7.4, 0, 21, r=1.3, cor='CoreBlue', borda='WaterDeep', brilha=True)
    tz.poca(-24.0, n2, -14.4, 40, 22, r=1.1, cor='CoreBlue', borda='WaterDeep', brilha=True)
    tz.entulho(-22.6, n2, -12.4, 0, 6, r=1.1, n=12, maior=0.6, cores=('Concrete', 'ConcreteDark', 'PlasterSky'))
    usa('fenda')
    for i, (x, z, r_) in enumerate(((-19.4, -10.0, 0.55), (-17.6, -7.6, 0.5), (-13.6, -10.1, 0.5), (-13.4, -7.55, 0.45), (-18.2, -10.15, 0.35), (-18.6, -7.5, 0.35))): partes_rocha(x, n2 + 0.1, z, r_, i)
    rng = random.Random(12)
    for i in range(26):
        x = -20.1 + (i // 2) * 0.62 + rng.uniform(-0.15, 0.15)
        lado = -7.18 if i % 2 else -10.42
        if lado < -10 and -17.7 < x < -15.1: continue
        px_alvo().rock(x, n2 + rng.uniform(0.3, 2.5), lado, rng.uniform(0.42, 0.72), ('SlateRock', 'SlateDark', 'TundraRock')[i % 3], i + 20, False, 0.9)
    for i, x in enumerate((-19.2, -14.4)): tz.pingentes(x, n2 + 2.79, -8.5 + 0.6 * i, 20 * i, 5 + i, l=1.8, n=7, maior=0.7)


def partes_rocha(x, y, z, r_, i): px_alvo().rock(x, y, z, r_, ('SlateRock', 'SlateDark', 'TundraRock')[i % 3], i + 3, True, 0.9)


def px_alvo():
    import ZM_molde
    return ZM_molde.alvo['k']


def bacia():
    usa('bacia')
    x, z = torre
    y = n1
    tz.poca(x - 1.0, y + 0.004, z - 0.6, 0, 30, r=4.4, cor='Ice', borda='IceDark')
    for i, (dx, dz, r_) in enumerate(((3.0, -4.6, 1.6), (-4.4, 3.6, 1.8), (-0.4, 5.4, 1.4))): px.neve_monte(x + dx, y, z + dz, i * 70, 20 + i, r=r_, h=0.5 + 0.12 * i)
    f = px.esqueleto(x + 2.0, y, z + 2.6, 200, 34, pose='deitado', roupa='soldado')
    tz.entulho(x - 3.6, y, z - 4.6, 0, 7, r=1.5, n=14, maior=0.8)
    for i in range(3): px.fungo(x + (-5.6, 4.6, -2.0)[i], y, z + (-1.8, -1.6, -6.2)[i], i * 100, i, n=5, h=0.6, cor='BossReserved01', luz='CoreBlue', aceso=False)
    spot('luz', x, y + 2.4, z, 10, (13, 2.4, 0.7), 'GhostBlue')


def escadas():
    for sala, x, z, pisos in (('escada_l', 17.7, 9.9, ((n1, 'SUBSOLO 1\nCABOS'), (t0, 'TÉRREO\nTURBINAS'), (a1, 'PISO 1\nCONTROLE'), (a2, 'PISO 2\nVENTILAÇÃO'))), ('escada_o', -29.4, 9.95, ((n2, 'SUBSOLO 2\nBOMBAS'), (t0, 'TÉRREO\nOFICINA'), (a1, 'PISO 1\nCANTINA')))):
        usa(sala)
        for i, (y, texto) in enumerate(pisos): encosta(px.placa, x, y + 1.75, z, 270 if x > 0 else 90, 96 + i, texto=texto, cor='LabTeal', h=0.13)
    usa('escada_r')
    encosta(px.placa, 14.8, n2 + 1.8, -5.4, 270, 97, texto='ANEL DO REATOR', seta='dir', simbolo='escada', h=0.11)
    px.lampada_emergencia(14.8, n2 + 2.6, -7.6, 270, 12, alcance=7.0, forca=1.8)


def raiz():
    usa('raiz')
    encosta(px.placa, -7.0, n2 + 2.0, -17.6, 90, 98, texto='ISTO NÃO ESTAVA AQUI', simbolo='atencao', cor='Hazard', letra='Black', h=0.12)
    encosta(tz.quadro_eletrico, 7.0, n2, -15.6, 270, 52, n=3, ligado=False, abertos=(0,))


def patio():
    k, g, v, c = usa('patio', 'fixo')
    for i, (z, cor) in enumerate(((-11.6, 'LabTeal'), (-13.2, 'MetalPlate'))): px.tubulacao([(16.45, 4.3, z), (20.6 - i * 0.3, 4.3, z), (20.6 - i * 0.3, -0.2, z)], 100 + i, raio=0.42, cor=cor, lados=14, piso=0.05, cada=3.0, gelo=i == 0)
    px.trilho([(-49.6, -0.02, 23.5), (-40.75, -0.02, 23.5)], 1, bitola=1.52, dormente=0.7)
    x = -40.72
    k.box((x, 3.0, 29.5), (0.12, 5.9, 5.7), 'HullRed', bevel=0.02, solid=True)
    for z in (26.72, 28.1, 29.5, 30.9, 32.28): k.box((x - 0.09, 3.0, z), (0.12, 5.8, 0.16), 'TimberRedDark')
    for y in (0.3, 2.0, 4.0, 5.7): k.box((x - 0.085, y, 29.5), (0.07, 0.16, 5.5), 'TimberRedDark')
    k.box((x - 0.04, 6.12, 26.6), (0.26, 0.22, 12.0), 'MetalPlateDark', bevel=0.02)
    for z in (21.4, 24.2, 27.0, 29.6, 32.2): k.box((x + 0.13, 6.12, z), (0.34, 0.14, 0.16), 'MetalDark', bevel=0.02)
    for z in (27.4, 31.6): k.box((x - 0.02, 5.98, z), (0.1, 0.34, 0.4), 'MetalDark', bevel=0.02)
    px.placa(x - 0.15, 3.4, 29.5, 270, 101, texto='CARGA', simbolo='atencao', cor='Hazard', letra='Black', h=0.4)
    for i, (x, z, yaw, r_, h) in enumerate(((-36.8, 33.02, 0, 2.0, 0.9), (-24.0, 33.02, 0, 2.2, 1.1), (-17.6, 33.02, 0, 1.7, 0.6), (-4.8, 33.02, 0, 1.5, 0.5), (8.0, 33.02, 0, 2.2, 1.0), (20.8, 33.02, 0, 2.0, 0.8), (27.2, 30.02, 0, 1.6, 0.6), (45.52, 25.0, 90, 2.2, 1.0), (45.52, 12.0, 90, 2.0, 0.7), (35.0, 5.98, 180, 2.2, 0.9), (28.0, 5.98, 180, 1.8, 0.6), (-40.52, 9.0, 270, 2.2, 1.0), (-42.52, -13.4, 270, 2.4, 1.2), (-42.52, -5.0, 270, 1.8, 0.7), (-29.6, -27.02, 180, 2.0, 0.8), (-36.0, -27.02, 180, 2.0, 0.9), (-3.0, -34.02, 180, 2.4, 1.1))): encosta(px.neve_monte, x, -0.02, z, yaw, i + 60, folga=-0.02, r=r_, h=h, encosto='parede')
    px.sacos_areia([(32.2, 0, 36.4), (30.2, 0, 37.2), (28.6, 0, 36.2)], 4, fileiras=4)
    px.cone(35.2, 0, 36.6, 0, 5)
    px.cone(39.9, 0, 36.2, 0, 6, caido=True)
    px.torre_luz(26.6, 0, 34.4, 60, 3, h=4.4, acesa=True)
    px.carro_queimado(20.6, 0, 38.4, 70, 2, modelo='carro', queimado=False, cor='ClothBlue', detalhe=0.5)
    px.carro_queimado(13.0, 0, 38.0, 250, 3, modelo='picape', queimado=True, detalhe=0.5)
    px.placa(4.6, 0, 37.0, 0, 102, texto='ENTRADA PRINCIPAL', seta='esq', montagem='poste', cor='LabTeal', h=0.16)
    encosta(px.placa, 1.6, 3.05, 33.0, 0, 103, texto='TURBINAS', cor='LabTeal', h=0.2)
    tz.entulho(18.9, 0.05, -32.0, 0, 11, r=1.5, n=16, maior=0.9, ferro=3)
    tz.entulho(11.4, 0.0, -35.6, 40, 12, r=1.5, n=16, maior=0.8, ferro=3)
    tz.entulho(20.4, 0.05, -28.4, 80, 13, r=1.1, n=10, maior=0.7, ferro=2)
    for i, (x, z, l, a, h) in enumerate(((-34.0, 17.6, 2.4, 1.6, 1.3), (-2.0, 23.6, 3.4, 2.0, 1.2), (9.0, 23.6, 3.4, 2.0, 1.2), (19.6, 23.6, 3.4, 2.0, 1.2))):
        k.box((x, 15.35 + h / 2, z), (l, h, a), 'SteelGrayLight', bevel=0.04)
        k.box((x, 15.4 + h, z), (l + 0.4, 0.14, a + 0.4), 'MetalPlateDark', bevel=0.03)
        k.box((x, 15.5 + h, z), (l + 0.2, 0.12, a + 0.2), 'Snow', bevel=0.04)
        for s in (-1, 1):
            for q in range(4): k.box((x, 15.6 + q * 0.22, z + s * (a / 2 + 0.01)), (l - 0.3, 0.07, 0.05), 'MetalPlateDark')
    for i, (x, z) in enumerate(((-28.6, 6.0), (2.0, 5.0))):
        aro = lambda q, y, n=16: [(x + math.cos(math.tau * s / n) * q, y, z + math.sin(math.tau * s / n) * q) for s in range(n)]
        k.rings([aro(1.3, 13.9), aro(1.3, 16.3), aro(0.2, 16.9)], lambda i_, s: 'MetalPlate' if i_ == 0 else 'Snow', (False, True), True)
        for y in (14.6, 15.6): k.rings([aro(1.3, y), aro(1.36, y), aro(1.36, y + 0.12), aro(1.3, y + 0.12)], 'MetalPlateDark', (False, False))


def claridade():
    for x, y, z, r_, f in ((36.5, 3.4, 27.6, 10, 2.2), (31.0, a1 + 1.8, 8.2, 8, 1.6), (43.4, a1 + 1.8, 12.0, 8, 1.7), (-38.2, a1 + 1.9, 8.6, 8, 1.8), (-38.4, a1 + 1.8, 2.8, 5, 1.2), (9.8, a1 + 1.8, 12.9, 7, 1.3), (-37.6, 4.2, 23.5, 12, 2.2)): spot('luz', x, y, z, 0, (r_, f, 1.0), 'GhostBlue')
    usa('corredor0e')
    for x in (3.2, -5.4): encosta(px.lampada_emergencia, x, t0 + 2.35, 14.0, 180, 20 + int(x), alcance=7.0, forca=2.2)
    usa('corredor0o')
    encosta(px.lampada_emergencia, -13.6, t0 + 2.35, 11.0, 0, 22, alcance=7.0, forca=2.2)
    usa('corredor1e')
    encosta(px.lampada_emergencia, -11.0, a1 + 2.35, 11.0, 0, 23, alcance=7.0, forca=2.0)
    usa('ventilacao')
    encosta(px.lampada_emergencia, -11.2, a2 + 2.6, 1.0, 0, 24, alcance=8.0, forca=2.2)
    spot('luz', 10.4, t0 + 1.0, 5.6, 16, (6, 2.0, 0.8), 'ToxicGlow')
    spot('luz', -4.6, a1 + 1.7, 2.6, 22, (8, 1.6, 2.0), 'LabTeal')


def tudo(extra=None):
    cartoes.clear()
    documentos.clear()
    partes.clear()
    for f in (saguao, arquivo, vestiario, limpas, terreo_leste, terreo_oeste, comando, administracao, oeste_alto, alto, azul, amarela, vermelha, subsolo1, subsolo2, turbina, reator, piscinas, bacia, escadas, raiz, patio, claridade): f()
    if extra: extra()
    fecha()
    return cartoes, documentos
