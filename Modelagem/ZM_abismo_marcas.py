from ZM_abismo_fundo import *
import re

caixas = [
    ('seguranca', 20.6, 25.6, 315, 'maleta'), ('museu', -33.1, 18.4, 45, 'maleta'), ('salao_rei', -21.0, 12.1, 270, 'maleta'), ('auditorio', -14.7, 1.7, 45, 'maleta'), ('doca', 43.6, -7.2, 315, 'maleta'), ('doca', 26.4, 15.3, 180, 'maleta'),
    ('direcao', -11.2, 1.8, 315, 'maleta'), ('traducao', 21.1, -2.6, 270, 'maleta'), ('cozinha', -31.1, 3.7, 135, 'maleta'), ('dorm_3', 6.0, 1.7, 315, 'maleta'), ('catalogo', 2.1, -5.6, 315, 'maleta'), ('reserva', 3.9, 21.4, 270, 'maleta'),
    ('restauro', -33.1, -2.3, 45, 'maleta'), ('lab_lume', -14.7, -5.6, 45, 'maleta'), ('bombas', 35.6, -28.8, 315, 'maleta'), ('vestiario', -35.1, -4.7, 135, 'maleta'), ('mina', -40.2, 24.8, 110, 'maleta'),
    ('nucleo', 7.6, -29.8, 330, 'nucleo'), ('mina', -36.0, 28.4, 160, 'nucleo'), ('limpa_1', 2.3, 1.7, 315, 'medica'), ('limpa_2', 8.1, 1.7, 315, 'medica'), ('refugio', -2.5, -0.6, 135, 'medica'),
    ('capela', 11.2, 24.8, 90, 'secreto'), ('capela', 15.6, 24.8, 270, 'secreto'), ('vela', -5.2, 13.1, 315, 'secreto'), ('vela', -5.2, 18.8, 225, 'secreto'), ('acordo', -7.0, 21.8, 270, 'secreto'), ('acordo', -7.0, 28.6, 270, 'secreto')]
alturas = {('controle', 9.2): 0.8, ('capela', 11.2): 0.07, ('capela', 15.6): 0.07}
cores_carta = {0: 'azul', 1: 'qualquer', 2: 'azul', 3: 'amarelo', 4: 'amarelo', 5: 'azul', 6: 'vermelho', 7: 'qualquer', 8: 'azul', 9: 'amarelo', 10: 'vermelho', 11: 'qualquer', 13: 'amarelo', 14: 'qualquer'}
ninhos = [('saguao', -3.0, 32.4, 1.6, 1, 'eco_nadir'), ('museu', -20.4, 29.0, 1.6, 2, 'zumbi'), ('salao_rei', -24.4, 10.8, 1.6, 1, 'corredor'), ('corredor_t', 6.0, 10.2, 1.2, 1, 'eco_nadir'), ('galeria', 1.0, -1.4, 1.2, 1, 'corredor'), ('doca', 33.6, 11.6, 2.4, 3, 'zumbi'),
          ('controle', 0.0, 1.0, 1.2, 1, 'eco_nadir'), ('cantina', -24.6, 9.6, 1.4, 2, 'zumbi'), ('traducao', 19.4, -1.4, 1.0, 1, 'zumbi'), ('corredor_u2', -10.0, 9.6, 1.0, 1, 'corredor'),
          ('corredor_s1', -9.6, 9.9, 1.0, 1, 'eco_nadir'), ('catalogo', -8.6, 6.4, 1.2, 1, 'verme_lume'), ('reserva', -5.0, 18.6, 1.2, 2, 'zumbi'), ('restauro', -26.2, 4.0, 1.2, 1, 'inchado'),
          ('lab_lume', -7.4, 5.2, 1.2, 1, 'verme_lume'), ('bombas', 28.0, -16.6, 1.6, 1, 'verme_lume'), ('bombas', 20.2, -12.4, 1.2, 1, 'inchado'), ('lampisteria', -25.6, 8.6, 1.4, 2, 'mineiro_cristal'), ('vestiario', -33.4, -14.6, 1.6, 2, 'mineiro_cristal'), ('plano', 39.4, -25.0, 1.0, 1, 'corredor'),
          ('nucleo', -9.4, -20.4, 1.0, 1, 'verme_lume'), ('corredor_s3', -11.8, 2.4, 1.0, 1, 'eco_nadir'), ('mina', -25.6, -20.6, 1.2, 2, 'mineiro_cristal'), ('mina', -28.8, 1.4, 1.2, 2, 'mineiro_cristal')]
covis = [('mina', -31.8, 21.2, 60, 'capataz')]
saques = [('saguao', 0, 28, 18, 10, 5, 'Office'), ('seguranca', 17.5, 29.4, 7, 8, 4, 'Armory'), ('museu', -18.4, 26.0, 8, 11, 4, 'Deadzone'), ('salao_rei', -27, 10.9, 12, 10, 3, 'Deadzone'), ('auditorio', -9.6, 4.4, 10, 6, 2, 'Office'), ('enfermaria', 9.8, 4.4, 11, 6, 6, 'Pharmacy'), ('galeria', 0, -3, 22, 5, 3, 'Deadzone'), ('doca', 33, 4, 18, 20, 7, 'Tools'),
          ('controle', 0, 0.6, 17, 12, 5, 'Deadzone'), ('direcao', -13, 4.4, 4, 6, 2, 'Office'), ('fitas', -13, -3, 4, 6, 2, 'Office'), ('radio', 13.2, 4.4, 4, 6, 3, 'Tools'), ('traducao', 16, -3, 10, 6, 3, 'Office'), ('cantina', -28, 11, 14, 10, 5, 'Kitchen'), ('cozinha', -26, 0.2, 11, 8, 5, 'Kitchen'),
          ('dorm_1', -12, 4.4, 6, 6, 3, 'Bedroom'), ('dorm_2', -4.4, 4.4, 6, 6, 3, 'Bedroom'), ('dorm_3', 3.2, 3.4, 6, 4, 2, 'Bedroom'), ('banheiro', 10.6, 5, 5, 5, 2, 'Pharmacy'), ('catalogo', -6.4, 0.8, 16, 12, 5, 'Deadzone'), ('armaduras', 9.6, 0.8, 9, 12, 4, 'Deadzone'), ('reserva', -4.8, 19.4, 16, 12, 5, 'Tools'), ('restauro', -27, 2.4, 11, 9, 4, 'Office'),
          ('lab_lume', -6.4, 0.8, 16, 12, 5, 'Deadzone'), ('eletrica', 12.7, 4.4, 4, 6, 3, 'Tools'), ('amostras', 9.6, -3, 10, 5, 4, 'Pharmacy'), ('bombas', 26.4, -14.6, 17, 26, 6, 'Tools'), ('lampisteria', -26, 6.4, 10, 9, 4, 'Tools'), ('vestiario', -27, -13.6, 15, 17, 5, 'Bedroom'), ('nucleo', -9.4, -20.4, 5, 12, 4, 'Deadzone'), ('mina', -33, 21, 15, 15, 5, 'Deadzone')]
sons = [('NadirPulse', -1.4, -10.0, -21.0, 34, 0.9), ('NadirPulse', -1.4, 6.0, -21.0, 26, 0.5), ('CrystalHum', 6.8, 1.6, 32.0, 10, 0.5), ('LiftMotor', 0, 9.0, 15.4, 13, 0.25), ('SteelCreak', 0, 24.0, 15.4, 34, 0.7), ('ServerRoom', -11.9, 6.2, -5.6, 8, 0.5), ('PumpHall', 26.0, -7.0, -14.6, 22, 0.8), ('RailCreak', 41.4, -4.0, -18.0, 20, 0.6), ('OldVent', -7.6, 2.6, 10.1, 13, 0.35), ('OldVent', 9.0, -2.8, 10.1, 13, 0.35), ('OldVent', -2.0, 7.4, 10.1, 13, 0.3),
        ('LumeDraft', -26.0, -13.4, -12.0, 18, 0.6), ('CrystalHum', -33.0, -12.0, 21.0, 18, 0.7), ('CrystalHum', -8.0, -9.0, 0.6, 9, 0.5), ('DerrickGroan', 2.4, 12.0, -25.0, 30, 0.6), ('NadirEcho', -23.6, 2.0, 25.2, 16, 0.4), ('NadirEcho', -11.0, -13.0, 25.2, 12, 0.6), ('BlackWaterHall', -38.4, -12.0, -4.0, 14, 0.4), ('CrystalHum', 13.4, -8.0, 25.0, 9, 0.35)]
avisos = [('saguao', 'l', 25.6, 1.75, 'esq'), ('corredor_t', 'n', 3.0, 1.75, 'esq'), ('galeria', 's', -1.9, 1.75, 'dir'), ('corredor_s2', 'n', 8.0, 1.75, 'dir'), ('amostras', 's', 4.4, 1.75, 'esq'), ('corredor_s3', 'n', -1.7, 1.75, 'esq')]


def chao_de(nome, x, z):
    if nome == 'mina': return no_piso(x, z) + 0.02
    return salas[nome].y


def marcas():
    for sala_, x, z, yaw, tag in caixas: spot('caixa', x, chao_de(sala_, x, z) + alturas.get((sala_, x), 0.0), z, yaw, (0, 0, 0), tag)
    for i, p in sorted(cartas.items()):
        if i in cores_carta: spot('cartao', p[0], p[1], p[2], (i * 47) % 360, (0, 0, 0), cores_carta[i])
    for nome, (x, y, z, yaw, parede_) in papel.items(): spot('documento', x, y, z, yaw, (parede_, 0, 0), nome)
    for sala_, x, z, r, n, tag in ninhos: spot('toca', x, chao_de(sala_, x, z), z, 0, (r, n, 0), tag)
    for sala_, x, z, yaw, tag in covis: spot('covil', x, chao_de(sala_, x, z), z, yaw, (1, 1, 0), tag)
    for sala_, x, z, w, d, n, tag in saques: spot('sala', x, chao_de(sala_, x, z), z, 0, (w, n, d), tag)
    gravados = set(re.findall(r'\b([A-Z]\w*)\b', re.search(r'enum SfxId\s*\{(.*?)\}', open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Sfx.cs'), encoding='utf8').read(), re.S).group(1)))
    for nome, x, y, z, raio, volume in sons:
        if nome in gravados: spot('som', x, y, z, 0, (raio, volume, 0), nome)
        else: print('SOM SEM NOME NO JOGO', nome)
    spot('feixe', -3.4, 11.8, -22.4, 0, (1.7, 70.0, 0), 'NadirRed')


def luzes():
    def q(sala_, x, z, *resto, **op):
        lampada(sala_, x, z, *resto, **op)
        s = salas[sala_]
        if resto and op.get('tipo') == 'industrial' and s.topo - resto[0] > 0.05: kit('malha', s.grupo).tube((x, resto[0] - 0.02, z), (x, s.topo + 0.02, z), 0.02, None, 5, 'MetalDark')
    q('saguao', 11.6, 28.0, A1 - 0.36, 'TorchGlow', 9, 1.9, 0.2, 1.5)
    q('saguao', -5.6, 20.6, A1 - 0.36, 'TorchGlow', 9, 2.0, 0.1, 1.5)
    brilha(6.8, 2.6, 31.2, 10, 2.8, 'NadirRed', 0.35, 0.7)
    brilha(-1.4, T + 2.7, 15.5, 7, 1.8, 'TorchGlow', 0.64, 6)
    q('seguranca', 17.4, 29.6, cor='Flash', alcance=9, forca=1.9, pisca=0.6, ritmo=7)
    q('museu', -24.6, 25.2, cor='TorchGlow', alcance=16, forca=3.6, tipo='pendente', pisca=0.08)
    q('museu', -17.0, 29.6, cor='TorchGlow', alcance=11, forca=2.6, tipo='pendente', pisca=0.5, ritmo=5)
    q('salao_rei', -31.0, 10.9, cor='TorchGlow', alcance=13, forca=3.4, tipo='pendente')
    brilha(-29.4, 1.6, 7.6, 8, 2.4, 'NadirRed', 0.35, 0.7)
    q('corredor_t', -13.0, 10.1, cor='TorchGlow', forca=1.8, alcance=10)
    q('corredor_t', 0.6, 10.1, cor='Flash', forca=1.7, alcance=10, pisca=0.7, ritmo=6)
    q('corredor_t', 14.6, 10.1, cor='TorchGlow', forca=1.8, alcance=11)
    q('auditorio', -9.6, 6.6, cor='TorchGlow', alcance=7, forca=1.2, tipo='pendente')
    q('limpa_1', 0, 4.6, cor='LumeWhite', alcance=8, forca=2.6, pisca=0.02, yaw=90)
    q('enfermaria', 9.8, 4.6, cor='LumeWhite', alcance=12, forca=2.2, pisca=0.3)
    q('galeria', -8.0, -2.6, cor='TorchGlow', alcance=11, forca=2.0, tipo='pendente')
    brilha(8.4, 1.8, -3.8, 10, 2.8, 'NadirRed', 0.35, 0.7)
    q('doca', 29.0, 8.0, cor='Flash', alcance=16, forca=2.6, tipo='industrial', pisca=0.1)
    q('doca', 38.6, 8.6, cor='TorchGlow', alcance=15, forca=2.4, tipo='industrial', pisca=0.7, ritmo=6)
    brilha(38.8, 2.2, -4.2, 11, 2.8, 'NadirRed', 0.35, 0.7)

    q('corredor_u1', -12.0, 10.1, cor='TorchGlow', forca=1.7, alcance=11)
    q('corredor_u1', 9.0, 10.1, cor='TorchGlow', forca=1.7, alcance=12, pisca=0.6, ritmo=6)
    q('controle', -4.6, 0.6, cor='TorchGlow', alcance=14, forca=3.0)
    q('controle', 5.4, 2.0, cor='TorchGlow', alcance=13, forca=2.8, pisca=0.6, ritmo=6)
    q('direcao', -13.0, 4.6, cor='TorchGlow', alcance=8, forca=1.9, tipo='pendente')
    q('radio', 13.2, 4.4, cor='Flash', alcance=8, forca=1.6, pisca=0.7, ritmo=7)
    q('cantina', -31.6, 11.6, cor='TorchGlow', alcance=12, forca=2.1, tipo='pendente')
    q('cantina', -24.0, 11.6, cor='TorchGlow', alcance=11, forca=1.9, tipo='pendente', pisca=0.5)
    q('cozinha', -26.4, 0.4, cor='LumeWhite', alcance=11, forca=1.9, pisca=0.7, ritmo=7)

    q('corredor_u2', -5.0, 9.8, cor='TorchGlow', alcance=15, forca=1.9)
    q('dorm_1', -12.0, 4.4, cor='TorchGlow', alcance=8, forca=1.7, tipo='pendente')
    brilha(4.4, A2 + 1.2, 5.4, 8, 2.6, 'NadirRed', 0.35, 0.7)

    q('corredor_s1', -19.0, 10.1, cor='TorchGlow', forca=1.7, alcance=12)
    q('corredor_s1', -1.0, 10.1, cor='TorchGlow', forca=1.7, alcance=12, pisca=0.6, ritmo=6)
    q('catalogo', -9.0, 1.8, cor='LumeWhite', alcance=13, forca=2.2)
    q('armaduras', 8.6, 1.4, cor='LumeWhite', alcance=11, forca=2.0, pisca=0.5, ritmo=6)
    brilha(12.4, S1 + 1.8, 4.6, 7, 2.4, 'HollowGlow', 0.12, 0.6)
    q('reserva', -5.0, 17.0, cor='TorchGlow', alcance=13, forca=2.3, tipo='industrial', pisca=0.1)
    q('reserva', -4.6, 23.6, cor='TorchGlow', alcance=11, forca=1.8, tipo='industrial', pisca=0.7, ritmo=7)
    q('capela', 9.0, 17.0, cor='LumeWhite', alcance=16, forca=2.4, tipo='industrial', pisca=0.0)

    q('corredor_s2', -14.4, 10.1, cor='TorchGlow', forca=1.8, alcance=11)
    q('corredor_s2', 13.6, 10.1, cor='TorchGlow', forca=1.8, alcance=11, pisca=0.6, ritmo=6)
    brilha(3.6, S2 + 1.4, 10.0, 10, 2.6, 'NadirRed', 0.35, 0.7)
    brilha(-12.0, S2 + 1.8, 1.8, 10, 2.6, 'LumeCyan', 0.15, 0.8)
    brilha(-3.6, S2 + 1.8, -0.4, 10, 3.0, 'NadirRed', 0.35, 0.7)
    q('limpa_2', 6.2, 4.6, cor='LumeWhite', alcance=8, forca=2.6, pisca=0.02, yaw=90)
    q('eletrica', 12.7, 4.4, cor='Fire', alcance=8, forca=1.9, pisca=0.7, ritmo=8)
    q('amostras', 9.0, -3.0, cor='LumeCyan', alcance=10, forca=2.3)
    q('bombas', 27.6, -14.6, cor='TorchGlow', alcance=18, forca=3.4, tipo='industrial')
    brilha(24.2, S2 + 2.6, -6.4, 12, 2.8, 'LumeCyan', 0.2, 0.9)
    brilha(27.0, S2 + 2.4, -23.0, 14, 3.2, 'NadirRed', 0.35, 0.7)
    q('lampisteria', -26.0, 6.4, cor='TorchGlow', alcance=13, forca=2.8, tipo='industrial')
    q('banho', -26.0, -1.4, cor='LumeWhite', alcance=9, forca=1.7, pisca=0.7, ritmo=7)
    q('vestiario', -27.0, -9.6, S2 + 5.4, cor='TorchGlow', alcance=16, forca=3.2, tipo='industrial')
    q('vestiario', -27.6, -19.4, S2 + 5.4, cor='TorchGlow', alcance=14, forca=2.8, tipo='industrial', pisca=0.7, ritmo=6)
    brilha(-15.6, S2 + 1.5, -16.4, 8, 2.4, 'NadirRed', 0.35, 0.7)
    q('plano', 38.0, -11.0, 3.2, cor='TorchGlow', alcance=13, forca=2.4, tipo='industrial')
    q('plano', 38.6, -27.4, S2 + 5.0, cor='Fire', alcance=12, forca=2.4, tipo='industrial', pisca=0.5, ritmo=6)

    brilha(-1.4, S3 + 3.4, -15.0, 22, 5.0, 'NadirRed', 0.4, 0.6)
    brilha(4.6, S3 + 3.0, -27.4, 18, 4.0, 'NadirRed', 0.4, 0.6)
    brilha(-6.6, S2 + 5.6, -20.6, 20, 4.6, 'NadirRed', 0.4, 0.6)
    brilha(2.2, T + 4.4, -20.0, 22, 4.4, 'NadirRed', 0.4, 0.6)
    brilha(1.0, S3 + 1.4, -11.6, 9, 3.0, 'LumeCyan', 0.12, 0.8)
    brilha(6.0, 13.0, -27.0, 20, 2.6, 'VeilBlue', 0.05, 0.6)
    q('refugio', 0, -3.0, cor='LumeWhite', alcance=8, forca=2.6, pisca=0.02, yaw=90)
    q('corredor_s3', -5.6, 2.6, cor='TorchGlow', alcance=10, forca=1.9, pisca=0.5)
    q('antessala', -18.4, 25.2, cor='Fire', alcance=7, forca=1.8, pisca=0.5, ritmo=5)
    q('acordo', -10.4, 25.2, cor='TorchGlow', alcance=8, forca=2.0, tipo='pendente', pisca=0.0)
    brilha(-28.4, S3 + 3.6, 24.6, 19, 4.6, 'Flash', 0.1, 1.5)
    brilha(-38.6, S3 + 2.6, 21.6, 14, 3.2, 'LumeCyan', 0.15, 0.8)
    brilha(-26.4, S3 + 2.0, -18.6, 12, 2.6, 'LumeCyan', 0.15, 0.8)
    brilha(-28.6, S3 + 2.2, 2.0, 13, 2.6, 'LumeBlue', 0.15, 0.8)
    brilha(-16.0, S3 + 1.8, -31.0, 11, 2.8, 'NadirRed', 0.35, 0.7)
    brilha(-40.8, S2 - 0.2, -7.0, 12, 2.4, 'Fire', 0.4, 5)
    q('escada_a', -16.05, 4.4, T + 2.2, 'TorchGlow', 12, 2.2, 0.2, 2, 270, 'parede')
    q('escada_a', -16.05, 4.4, S2 + 3.6, 'TorchGlow', 12, 2.2, 0.6, 5, 270, 'parede')
    q('escada_b', 19.75, 4.4, S2 + 3.6, 'TorchGlow', 12, 2.2, 0.6, 5, 270, 'parede')
    q('escada_c', -44.65, 5.2, S2 + 1.0, 'Fire', 13, 2.2, 0.4, 4, 270, 'parede')
    for sala_, x, z, yaw in (('dorm_2', -4.4, 4.4, 90), ('dorm_3', 3.2, 4.4, 90), ('banheiro', 10.6, 4.4, 90), ('fitas', -13.0, -3.05, 0), ('traducao', 16.2, -3.05, 0)): lampada(sala_, x, z, yaw=yaw, acesa=False)
