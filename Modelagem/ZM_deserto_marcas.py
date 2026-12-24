import os, re
from ZM_deserto_planta import *

caixas = [
    ('seguranca', 15.9, 26.9, 0, 'maleta'), ('memorial', -19.0, 25.0, 45, 'maleta'), ('hangar', 42.0, -8.9, 315, 'maleta'), ('hangar', 25.2, 8.6, 90, 'maleta'),
    ('escritorios', -20.0, 12.0, 45, 'maleta'), ('diretoria', -20.2, 5.6, 45, 'maleta'), ('servidores', -32.1, -33.1, 45, 'maleta'), ('refeitorio', -28.4, -12.2, 315, 'maleta'),
    ('lab_contencao', 28.4, -23.0, 315, 'maleta'), ('amostras', 18.1, -35.2, 45, 'maleta'), ('controle', -7.2, -0.3, 135, 'maleta'), ('celas', 14.6, -23.7, 45, 'maleta'),
    ('estacao', 31.0, -18.8, 45, 'maleta'), ('deposito', -39.0, 9.0, 45, 'maleta'), ('maquinas', -31.0, -12.6, 45, 'maleta'), ('ninho', -32.8, -15.2, 135, 'maleta'), ('capacitores', -11.0, 7.0, 135, 'maleta'),
    ('portal', 0.0, -30.6, 0, 'nucleo'), ('limpa_1', -2.6, 2.6, 90, 'medica'), ('limpa_2', 28.4, 5.4, 180, 'medica'), ('limpa_3', 13.2, 7.6, 90, 'medica'),
    ('cabine_azul', -3.6, -28.1, 180, 'secreto'), ('cabine_azul', 3.6, -28.1, 180, 'secreto'), ('sala_amarela', -41.2, 1.0, 45, 'secreto'), ('sala_amarela', -35.0, 1.0, 315, 'secreto'), ('sala_amarela', -41.2, 6.4, 135, 'secreto'),
    ('sala_vermelha', -42.6, -5.2, 45, 'secreto'), ('sala_vermelha', -42.6, -0.8, 135, 'secreto')]
cartoes = [('recepcao', -4.0, 25.4, 0, 'azul'), ('seguranca', 11.0, 34.2, 180, 'qualquer'), ('hangar', 29.0, -8.8, 0, 'azul'), ('diretoria', -18.0, 9.4, 180, 'amarelo'), ('escritorios', -10.0, 22.0, 180, 'azul'), ('arquivo', 16.2, 21.0, 200, 'qualquer'), ('vestiario', -28.8, -15.2, 180, 'azul'), ('refeitorio', -30.0, 3.8, 180, 'qualquer'), ('lab_seco', 27.8, -3.0, 270, 'amarelo'), ('controle', -2.0, -4.6, 0, 'amarelo'), ('necropsia', 21.4, -0.6, 200, 'qualquer'), ('estacao', 31.2, 18.6, 90, 'amarelo'), ('maquinas', -15.0, 6.6, 200, 'qualquer'), ('capacitores', 10.8, -4.4, 300, 'vermelho'), ('portal', 9.6, -24.0, 300, 'vermelho'), ('amostras', 22.0, -31.95, 180, 'qualquer')]
documentos = [('amostras', 24.6, -28.0, 180, 'deserto_solto'), ('cabine_azul', 0.0, -28.0, 180, 'deserto_azul'), ('sala_amarela', -38.0, 2.0, 0, 'deserto_amarelo'), ('sala_vermelha', -41.0, -3.0, 90, 'deserto_vermelho')]
ninhos = [('recepcao', -4, 30, 3, 2, 'zumbi'), ('memorial', -15, 28, 2, 1, 'corredor'), ('hangar', 28, 2, 3, 3, 'zumbi'), ('escritorios', -12, 20.8, 1.5, 2, 'zumbi'), ('refeitorio', -31, -6, 3, 2, 'corredor'), ('servidores', -25, -28, 2, 2, 'parasita'), ('lab_contencao', 22, -17, 2, 2, 'cientista'), ('celas', 21.6, -20, 2, 3, 'parasita'), ('tunel', 12, 23.8, 1.2, 2, 'zumbi'), ('deposito', -30, 16, 3, 2, 'cientista'), ('maquinas', -23, -4, 2, 1, 'inchado'), ('ninho', -21, -27, 3, 3, 'parasita'), ('ninho', -29, -25, 1, 1, 'vidente'), ('portal', 9.4, -19.4, 1.2, 1, 'vidente'), ('portal', 6.8, -11.5, 1.5, 2, 'cientista'), ('fissura', -24, -4, 2, 2, 'parasita')]
covis = [('portal', 4.5, -27.0, 330, 'couracado')]
saques = [('recepcao', 0, 28, 14, 6, 4, 'Office'), ('seguranca', 13, 30, 6, 7, 4, 'Armory'), ('memorial', -15, 29, 8, 8, 2, 'Office'), ('hangar', 33, 6, 14, 14, 5, 'Tools'), ('escritorios', -14, 17, 11, 11, 6, 'Office'), ('diretoria', -17.6, 7.4, 5, 5, 2, 'Office'), ('reuniao', -10.4, 7.4, 5, 5, 2, 'Office'), ('galeria', 0, -2, 22, 5, 3, 'Deadzone'), ('arquivo', 12, 17, 8, 8, 4, 'Office'), ('enfermaria', 15.5, 8, 7, 5, 5, 'Pharmacy'), ('servidores', -25, -28, 14, 10, 4, 'Tools'), ('vestiario', -23.6, -18, 11, 6, 4, 'Bedroom'), ('cozinha', -22, -10, 8, 6, 6, 'Kitchen'), ('refeitorio', -32, -4, 8, 14, 4, 'Kitchen'), ('lab_seco', 23, -4.4, 10, 9, 4, 'Deadzone'), ('lab_contencao', 23, -17, 10, 12, 4, 'Pharmacy'), ('amostras', 22, -30, 8, 10, 3, 'Deadzone'), ('controle', 0, -2.4, 14, 5, 3, 'Deadzone'), ('necropsia', 18, -3.6, 7, 7, 4, 'Pharmacy'), ('celas', 21.6, -19, 4, 18, 3, 'Deadzone'), ('estacao', 34, 0, 6, 34, 5, 'Tools'), ('deposito', -31, 15, 14, 12, 6, 'Tools'), ('maquinas', -23, -3, 14, 18, 5, 'Tools'), ('ninho', -24, -27, 14, 10, 4, 'Deadzone'), ('portal', 0, -14, 14, 8, 4, 'Deadzone'), ('capacitores', 0, 2, 20, 10, 4, 'Tools'), ('fissura', -24, -5, 10, 7, 3, 'Deadzone')]


sons = [('GatewayRoom', 0, -9.6, -20, 26, 0.85), ('AlienGrowth', -29.4, -9, -21.4, 16, 0.75), ('AlienGrowth', -23, -13.6, -5, 13, 0.5), ('ServerRoom', -26, -4, -28.6, 13, 0.65), ('OldVent', 15.3, -2.2, -18, 15, 0.4), ('OldVent', -15.3, -2.2, -18, 15, 0.4), ('SandWind', -40, -0.5, -4.4, 16, 0.6), ('RailCreak', 40.7, -9.5, 2, 26, 0.7), ('RailCreak', 4, -9.5, 23.8, 26, 0.7)]


def marcas(cartas=None, folhas_docs=None):
    for sala_, x, z, yaw, tag in caixas: spot('caixa', x, salas[sala_].y if sala_ in salas else L3, z, yaw, (0, 0, 0), tag)
    for i, (sala_, x, z, yaw, tag) in enumerate(cartoes): spot('cartao', *((cartas or {}).get(i) or (x, salas[sala_].y + 0.02, z)), yaw, (0, 0, 0), tag)
    for sala_, x, z, yaw, nome in documentos: spot('documento', *((folhas_docs or {}).get(nome) or (x, salas[sala_].y + 0.02, z)), yaw, (0, 0, 0), nome)
    for sala_, x, z, r, n, tag in ninhos: spot('toca', x, salas[sala_].y if sala_ in salas else L3, z, 0, (r, n, 0), tag)
    for sala_, x, z, yaw, tag in covis: spot('covil', x, salas[sala_].y, z, yaw, (1, 1, 0), tag)
    for sala_, x, z, w, d, n, tag in saques: spot('sala', x, salas[sala_].y if sala_ in salas else L3, z, 0, (w, n, d), tag)
    gravados = set(re.findall(r'\b([A-Z]\w*)\b', re.search(r'enum SfxId\s*\{(.*?)\}', open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Sfx.cs'), encoding='utf8').read(), re.S).group(1)))
    for nome, x, y, z, raio, volume in sons:
        if nome in gravados: spot('som', x, y, z, 0, (raio, volume, 0), nome)
    faltam = sorted({q[0] for q in sons} - gravados)
    if faltam: print('SONS AINDA SEM GRAVACAO', faltam)
    for v in ligacoes:
        if v.tipo == 'folha': spot('folha', v.centro.x, v.y + 0.013, v.centro.z, v.yaw, (v.w - 0.06, v.h - 0.045, 0), v.mais['folha'])
        sobe = 0.3 if v.y == trilho else 0.0
        if v.tipo == 'porta': spot('passa', v.centro.x, v.y + sobe, v.centro.z, v.yaw, (v.w, v.h - sobe, v.prof + 1.4), v.a.nome + '-' + v.b.nome)
