from ZM_deserto_planta import *
import traceback
import ZM_deserto_pecas as P
import ZM_molde
from ZM_molde import catalogo, usar
import ZM_historia as H

folga = 0.026


atual = ['']
de_longe = {'recepcao', 'seguranca', 'memorial', 'atrio', 'hangar', 'refeitorio', 'galeria', 'controle', 'cabine_azul', 'deposito', 'estacao'}


def obra(f, *a, **op):
    antes = dict(ZM_molde.alvo)
    g = atual[0]
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    try: return (catalogo[f] if isinstance(f, str) else f)(*a, **op)
    finally: ZM_molde.alvo.update(antes)


def em(nome):
    s = salas[nome]
    g = s.grupo + '.' + nome + ('_moveis_longe' if nome in de_longe else '_moveis')
    atual[0] = s.grupo
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    return s.y


def lugar(nome, lado, u, rec=folga):
    s = salas[nome]
    alvo = {'n': (0, 1, 0), 's': (0, -1, 180), 'o': (1, 0, 90), 'l': (-1, 0, 270)}[lado]
    for i in range(len(s.pts)):
        a, d, comp, n = s.aresta(i)
        if abs(n.x - alvo[0]) + abs(n.z - alvo[1]) > 0.01: continue
        eixo = 0 if lado in 'ns' else 2
        ponta = a + d * comp
        if min(a[eixo], ponta[eixo]) - 0.01 <= u <= max(a[eixo], ponta[eixo]) + 0.01:
            return (u, a.z + n.z * rec, alvo[2]) if eixo == 0 else (a.x + n.x * rec, u, alvo[2])
    raise ValueError('%s sem parede %s em %.1f' % (nome, lado, u))


class Falta:
    pontos = {}
    def ponto(self, nome): return 0.0, 0.0, 0.0


faltam = set()


def tem(f):
    if f not in catalogo: faltam.add(f)
    return f in catalogo


def par(f, nome, lado, u, alto=0.0, **op):
    x, z, yaw = lugar(nome, lado, u)
    if not tem(f): return Falta()
    return P.encosta(catalogo[f], x, salas[nome].y + alto, z, yaw, **op)


def fixa(f, nome, lado, u, alto, rec=0.0, **op):
    x, z, yaw = lugar(nome, lado, u, rec)
    if not tem(f): return Falta()
    return catalogo[f](x, salas[nome].y + alto, z, yaw, **op)


def poe(f, x, y, z, yaw=0, **op): return catalogo[f](x, y, z, yaw, **op) if tem(f) else Falta()


def placa(nome, lado, u, alto, texto, **op): return obra(fixa, 'placa', nome, lado, u, alto, 0.002, texto=texto, **op)


def giro(f, dx, dz):
    a = math.radians(f)
    return dx * math.cos(a) + dz * math.sin(a), -dx * math.sin(a) + dz * math.cos(a)


def posto(x, y, z, yaw, seed=1, ligado=False, cadeira=True, caida=False, **op):
    op.setdefault('itens', ('caneca',))
    m = poe('mesa_escritorio', x, y, z, yaw, seed=seed, **op)
    if 'computador' in m.pontos: P.computador_antigo(*m.ponto('computador'), yaw, ligado=ligado, seed=seed % 3, gabinete=False)
    if cadeira:
        dx, dz = giro(yaw, 0.1, 0.85)
        poe('cadeira_giratoria', x + dx, y, z + dz, yaw + 180 + (seed * 37) % 50 - 25, seed=seed, caida=caida)
    return m


def planta(nome, lado, u, seed):
    x, z, yaw = lugar(nome, lado, u, 0.66)
    return poe('vaso_seco', x, salas[nome].y, z, yaw, seed=seed)


def barril(x, y, z, yaw=0, **op): return P.barril(x, y, z, yaw, lados=10, **op)


def recepcao():
    y = em('recepcao')
    b = poe('balcao_recepcao', -5.4, y, 25.3, 0, w=5.0)
    P.computador_antigo(*b.ponto('mesa'), 180, seed=2, gabinete=False)
    poe('cadeira_giratoria', -6.2, y, 24.0, 20, seed=1)
    poe('cadeira_giratoria', -3.9, y, 23.5, 200, seed=2, caida=True)
    fixa('emblema', 'recepcao', 'n', -5.4, 3.6, 0.0, r=0.95)
    for x in (-1.75, 1.75): poe('catraca', x, y, 24.7, 0, n=1, passo=1.05, seed=int(x * 4) + 9)
    poe('banco_espera', 6.4, y, 30.2, 90, n=4)
    poe('banco_espera', 4.6, y, 30.2, 270, n=4)
    poe('banco_espera', -5.8, y, 33.6, 180, n=3)
    for x, z, s in ((8.3, 23.1, 1), (-8.3, 23.1, 2), (8.3, 33.8, 3), (5.5, 27.4, 4)): poe('vaso_seco', x, y, z, s * 70, seed=s)
    poe('monte_areia', -5.2, y - 0.01, 35.0, 0, rx=3.0, rz=0.86, h=0.55, seed=1)
    poe('monte_areia', 4.0, y - 0.01, 34.9, 0, rx=2.6, rz=0.9, h=0.4, seed=2)
    poe('papeis', -3.0, y, 28.0, 0, r=1.6, n=10, seed=3)
    poe('papeis', 2.6, y, 26.6, 0, r=1.0, n=6, seed=4)
    fixa('relogio', 'recepcao', 'n', 5.4, 3.3, r=0.36)
    placa('recepcao', 'n', 5.4, 2.4, 'LABORATÓRIOS', seta='dir', cor='ClothNavy', h=0.2)
    placa('recepcao', 'o', 26.4, 2.4, 'MEMORIAL', seta='dir', cor='ClothNavy', h=0.18)
    placa('recepcao', 'l', 29.2, 2.75, 'SEGURANÇA', cor='HullRed', h=0.14)
    P.lixeira(3.3, y, 31.9, 0, seed=1, caida=True)


def seguranca():
    y = em('seguranca')
    par('painel_controle', 'seguranca', 'l', 30.4, w=2.4, cor='SteelGrayLight', ligado=True, seed=3)
    poe('cadeira_giratoria', 14.9, y, 30.5, 80, seed=5)
    par('armario_metal', 'seguranca', 'n', 12.6, n=4, cor='ClothOlive', portas='fafe', seed=2)
    m = poe('mesa_escritorio', 10.9, y, 33.0, 90, seed=6, itens=('papel', 'telefone', 'caneca'))
    poe('cadeira_giratoria', 11.8, y, 33.2, 250, seed=6)
    par('prateleira_industrial', 'seguranca', 's', 16.1 - 0.3, w=1.4, h=1.9, carga='mista', cheia=0.45, seed=4, cor='MetalPlateDark', viga='MetalPlateDark')
    fixa('relogio', 'seguranca', 'n', 15.9, 2.4)
    placa('seguranca', 'o', 29.4, 2.75, 'ACESSO RESTRITO', cor='HullRed', h=0.12)
    par('lixeira', 'seguranca', 'o', 30.0)
    fixa('extintor', 'seguranca', 'n', 14.2, 0.55, 0.0)
    cartas[1] = (*m.ponto('tampo')[:1], m.ponto('tampo')[1] + 0.004, m.ponto('tampo')[2])


def memorial():
    y = em('memorial')
    poe('vitrine', -15.0, y, 29.4, 90, dentro='maquete', w=1.7, d=1.3, texto='O INSTITUTO')
    par('vitrine', 'memorial', 'o', 32.4, dentro='anel', texto='O ANEL', seed=1)
    par('vitrine', 'memorial', 'o', 29.6, dentro='rocha', texto='TRINITITA', seed=2)
    par('vitrine', 'memorial', 'o', 27.0, dentro='capacete', texto='1987', quebrada=True, seed=3)
    for i, (u, t) in enumerate(((-17.6, 'FUNDAÇÃO'), (-14.8, 'O PRIMEIRO TESTE'), (-12.0, 'O VISITANTE'))):
        fixa('quadro_memoria', 'memorial', 'n', u, 1.75, texto=t, n=i)
    poe('banco_espera', -12.2, y, 31.6, 180, n=3, cor='CharLeatherDark')
    poe('monte_areia', -15.2, y - 0.01, 34.1, 0, rx=3.2, rz=0.8, h=0.7, seed=4)
    poe('vaso_seco', -10.1, y, 24.75, 0, seed=6)
    fixa('emblema', 'memorial', 'l', 32.6, 2.2, 0.0, r=0.7)


def atrio():
    y = em('atrio')
    par('banco_espera', 'atrio', 'o', 17.8, n=4)
    par('maquina_lanche', 'atrio', 's', -5.6 + 2.6, seed=2)
    planta('atrio', 'o', 10.6, 8)
    planta('atrio', 'l', 9.6 + 1.6, 9)
    placa('atrio', 'n', 0, 2.85, 'GALERIA', cor='ClothNavy', h=0.2)
    placa('atrio', 'n', -5.2, 2.85, 'ADMINISTRAÇÃO', cor='BrassDark', h=0.15)
    placa('atrio', 'n', 5.2, 2.85, 'LABORATÓRIOS', cor='LabTeal', h=0.15)
    placa('atrio', 'o', 13.6, 2.85, 'ESCRITÓRIOS', cor='BrassDark', h=0.15)
    placa('atrio', 'l', 13.6, 2.85, 'ARQUIVO', cor='BrassDark', h=0.15)
    fixa('emblema', 'atrio', 'n', 0, 7.4, 0.0, r=1.5)
    fixa('relogio', 'atrio', 'n', 2.6, 3.4, r=0.3)
    poe('papeis', -3.6, y, 11.2, 0, r=1.3, n=9, seed=6)
    P.lixeira(-6.6, y, 15.2, 0, seed=3)


def escritorios():
    y = em('escritorios')
    n = 0
    for x in (-18.6, -15.4):
        for z in (15.0, 19.4):
            n += 1
            poe('divisoria_baia', x, y, z, 0, w=2.7, seed=n)
            for s in (-1, 1): poe('divisoria_baia', x + s * 1.4, y, z, 90, w=2.4, seed=n + 10 * s, recado=False) if s < 0 or x > -17 else None
            posto(x - 0.2, y, z + 0.47, 0, n * 3, n in (2, 3), caida=n == 4)
            posto(x + 0.2, y, z - 0.47, 180, n * 3 + 1, False, n != 1)
    par('arquivo_gaveta', 'escritorios', 's', -12.0, n=3, seed=1, abertas=(None, 2, None))
    planta('escritorios', 's', -9.6, 10)
    par('bebedouro', 'escritorios', 'l', 17.6)
    planta('escritorios', 'l', 23.2, 11)
    fixa('relogio', 'escritorios', 's', -16.5, 2.5)
    fixa('quadro_avisos', 'escritorios', 'o', 17.2, 1.55, w=2.0, seed=2)
    poe('papeis', -11.0, y, 15.4, 0, r=1.8, n=14, seed=8)
    poe('papeis', -13.0, y, 21.0, 0, r=1.2, n=8, seed=9)
    m = posto(-9.2, y, 20.6, 270, 31, False)
    cartas[4] = tuple(m.ponto('tampo'))


def diretoria():
    y = em('diretoria')
    m = poe('mesa_antiga', -18.2, y, 7.6, 270, w=1.9, d=0.9)
    poe('cadeira_giratoria', -19.4, y, 7.6, 100, cor='CharLeatherDark', seed=9)
    for z in (6.9, 8.3): poe('cadeira_madeira', -16.6, y, z, 270 + (8 if z > 7 else -5))
    par('estante_livros', 'diretoria', 'o', 8.6 + 0.6, w=1.8, seed=2)
    planta('diretoria', 'l', 10.1, 12)
    fixa('emblema', 'diretoria', 'o', 7.3, 1.95, 0.0, r=0.5)
    fixa('relogio', 'diretoria', 'n', -18.4, 2.4)
    p = m.ponto('tampo')
    P.papeis(-17.4, y, 9.3, 0, r=0.8, n=6, seed=12)
    cartas[3] = (p[0] + 0.05, p[1] + 0.002, p[2] + 0.45)


def reuniao():
    y = em('reuniao')
    poe('mesa_reuniao', -10.4, y, 7.4, 0, w=3.6, d=1.35)
    for i, (x, z, a, c) in enumerate(((-11.6, 8.55, 180, 0), (-9.4, 8.5, 190, 0), (-11.5, 6.2, 0, 0), (-10.0, 6.1, 14, 0), (-8.2, 5.7, 60, 1))): poe('cadeira_giratoria', x, y, z, a, seed=i + 20, caida=bool(c), cor='CharLeatherDark')
    fixa('telao', 'reuniao', 'o', 7.4, 1.0, 0.0, w=2.6, h=1.6)
    fixa('relogio', 'reuniao', 'l', 7.4, 2.5)
    planta('reuniao', 's', -13.1, 14)
    P.papeis(-8.6, y, 9.6, 0, r=0.7, n=5, seed=15)


def corredor_adm():
    y = em('corredor_adm')
    placa('corredor_adm', 'n', -12.0, 2.45, 'ALA OESTE', seta='dir', cor='ClothNavy', h=0.14)
    placa('corredor_adm', 'n', -21.0, 2.45, 'REFEITÓRIO', seta='dir', cor='JumpOrange', h=0.14)
    fixa('extintor', 'corredor_adm', 'n', -10.0, 0.5, 0.04)
    par('maquina_lanche', 'corredor_adm', 'n', -24.4, cor='ClothBlue', seed=5)
    P.papeis(-13.4, y, 2.8, 0, r=1.0, n=7, seed=20)
    par('banco_espera', 'corredor_adm', 'n', -19.8 + 0.6, n=3)
    P.maca(-23.0, y, 3.55, 96, seed=2)


def limpa_1():
    y = em('limpa_1')
    for z in (3.6, 5.6): fixa('chuveiro_descon', 'limpa_1', 'l', z, 0.0, 0.0)
    par('banco_espera', 'limpa_1', 'o', 5.6, n=3, cor='PlasterSky')
    placa('limpa_1', 's', -2.2, 2.0, 'DESCONTAMINAÇÃO A', cor='ClothBlue', h=0.1)
    fixa('relogio', 'limpa_1', 'n', 2.2, 2.3)
    fixa('extintor', 'limpa_1', 's', 2.4, 0.5, 0.0)


def limpa_2():
    y = em('limpa_2')
    for x in (24.6, 26.6): fixa('chuveiro_descon', 'limpa_2', 's', x, 0.0, 0.0)
    par('banco_espera', 'limpa_2', 'n', 25.4, n=3, cor='PlasterSky')
    placa('limpa_2', 'n', 28.0, 2.1, 'DESCONTAMINAÇÃO B', cor='ClothBlue', h=0.1)


def limpa_3():
    y = em('limpa_3')
    for x in (14.6, 16.6): fixa('chuveiro_descon', 'limpa_3', 'n', x, 0.0, 0.0)
    par('banco_espera', 'limpa_3', 's', 15.8, n=3, cor='PlasterSky')
    placa('limpa_3', 's', 15.8, 2.1, 'DESCONTAMINAÇÃO C', cor='ClothBlue', h=0.1)


def galeria():
    y = em('galeria')
    for fila, z in enumerate((-3.4, -1.9)):
        for x in (-7.6, -4.4, 4.4, 7.6): poe('banco_espera', x, y, z, 180, n=4, cor='CharLeatherDark', seed=fila)
    planta('galeria', 's', -12.4, 16)
    planta('galeria', 's', 12.4, 17)
    poe('camera_tripe', -10.6, y, -4.0, 160)
    poe('camera_tripe', 10.4, y, -4.2, 200)
    placa('galeria', 'n', -9.2, 2.6, 'CÂMARA DO PORTAL', cor='HullRed', h=0.18)
    fixa('relogio', 'galeria', 's', 4.0, 2.7, r=0.26)
    P.papeis(0.4, y, -1.2, 0, r=1.3, n=9, seed=22)


def corredor_lab():
    y = em('corredor_lab')
    placa('corredor_lab', 's', 12.32, 2.4, 'ENFERMARIA', seta='dir', cor='HullRed', h=0.12)
    placa('corredor_lab', 'n', 18.4, 2.4, 'LABORATÓRIOS', seta='esq', cor='LabTeal', h=0.13)
    placa('corredor_lab', 'n', 25.4, 2.4, 'CARGA', seta='esq', cor='BrassDark', h=0.13)
    P.maca(17.8, y, 3.5, 88, seed=4, manta='PlasterSky')
    fixa('extintor', 'corredor_lab', 'n', 12.4, 0.5, 0.04)
    P.papeis(20.0, y, 2.6, 0, r=1.0, n=6, seed=24)


def arquivo():
    y = em('arquivo')
    for i, x in enumerate((9.7, 12.2, 14.7)):
        for z, n in ((15.4, 3), (18.4, 3)):
            if i > 0 and z > 18: continue
            poe('arquivo_gaveta', x - 0.33, y, z, 270, n=n, seed=i * 3 + int(z), abertas=(None, None, None))
            poe('arquivo_gaveta', x + 0.33, y, z, 90, n=n, seed=i * 5 + int(z) + 1, abertas=(None, 2 if i == 1 else None, None))
    m = posto(15.9, y, 20.9, 180, 17, False)
    cartas[5] = tuple(m.ponto('tampo'))
    par('prateleira_industrial', 'arquivo', 'l', 14.6, w=1.8, carga='mista', cheia=0.45, seed=8, cor='MetalPlateDark', viga='MetalPlate')
    P.papeis(8.6, y, 19.8, 0, r=1.0, n=10, seed=26)
    P.papeis(15.2, y, 17.6, 0, r=0.9, n=7, seed=27)
    fixa('relogio', 'arquivo', 's', 9.0, 2.6)


def enfermaria():
    y = em('enfermaria')
    for i, z in enumerate((6.0, 8.0, 10.0)): par('cama_hospital', 'enfermaria', 'l', z, seed=i + 1, arrumada=i != 1)
    par('mesa_lab', 'enfermaria', 'o', 7.2, w=1.8, microscopios=0, seed=3, portas='PlasterMint')
    par('armario_metal', 'enfermaria', 'o', 9.6, n=3, portas='fef', cor='EyeWhite', seed=5)
    fixa('quadro_luz', 'enfermaria', 'n', 17.4, 1.7)
    P.lixeira(11.5, y, 5.4, 0, seed=5)
    P.papeis(15.0, y, 8.6, 0, r=0.9, n=5, seed=29)


def corredor_oeste():
    y = em('corredor_oeste')
    placa('corredor_oeste', 'o', -11.0, 2.4, 'COZINHA', seta='dir', cor='JumpOrange', h=0.13)
    placa('corredor_oeste', 'o', -15.6, 2.4, 'VESTIÁRIO', seta='esq', cor='ClothNavy', h=0.13)
    placa('corredor_oeste', 'o', -25.4, 2.4, 'SERVIDORES', seta='esq', cor='ClothNavy', h=0.13)
    fixa('extintor', 'corredor_oeste', 'l', -9.0, 0.5, 0.04)
    P.maca(-14.5, y, -12.2, 4, seed=6)
    P.papeis(-15.4, y, -26.6, 0, r=0.7, n=8, seed=30)
    par('banco_espera', 'corredor_oeste', 'l', -26.8, n=3)


def corredor_leste():
    y = em('corredor_leste')
    placa('corredor_leste', 'l', -6.4, 2.4, 'LAB. SECO', seta='esq', cor='LabTeal', h=0.13)
    placa('corredor_leste', 'l', -14.4, 2.4, 'CONTENÇÃO', seta='dir', cor='HullRed', h=0.13)
    placa('corredor_leste', 'l', -28.4, 2.4, 'AMOSTRAS', seta='dir', cor='LabTeal', h=0.13)
    fixa('extintor', 'corredor_leste', 'o', -8.0, 0.5, 0.04)
    par('banco_espera', 'corredor_leste', 'o', -27.6, n=3)
    P.papeis(15.2, y, -28.4, 0, r=0.7, n=6, seed=33)


def corredor_norte():
    y = em('corredor_norte')
    placa('corredor_norte', 's', -3.6, 2.4, 'PESSOAL AUTORIZADO', cor='HullRed', h=0.12)
    placa('corredor_norte', 'n', -9.0, 2.4, 'SAÍDA', seta='dir', cor='PaintGreen', h=0.16, luminosa=True)
    P.caixote(4.6, y, -33.55, 8, seed=1, s=0.8, texto='FRÁGIL')
    P.caixote(9.2, y, -35.4, -12, seed=2, s=0.8)
    P.caixote(8.3, y, -35.45, 6, seed=3, s=0.7)


def servidores():
    y = em('servidores')
    for i, z in enumerate((-31.4, -28.6, -25.8)):
        for x in (-29.6, -26.2, -22.8) if i != 1 else (-29.6, -22.8):
            if i == 1 and x < -25: obra('rack', x, y, z, 180, n=3, ligado=True, seed=3)
            else: obra('rack', x, y, z, 180 if i % 2 else 0, n=5, ligado=(i + int(x)) % 3 != 0, seed=i * 5 + int(-x))
    m = posto(-18.6, y, -32.6, 270, 41, True)
    par('bebedouro', 'servidores', 's', -18.4)
    for z in (-30.0, -27.2): P.tubulacao([(-32.4, y + 3.55, z), (-18.0, y + 3.55, z)], raio=0.13, cor='MetalPlateDark', teto=y + 4.0, lados=8, cada=5.0)
    placa('servidores', 'l', -24.4, 2.5, 'MANTENHA FRIO', cor='ClothNavy', h=0.12)
    P.papeis(-20.0, y, -30.4, 0, r=0.8, n=5, seed=36)


def vestiario():
    y = em('vestiario')
    par('armario_metal', 'vestiario', 'n', -27.8, n=8, portas='ffaffeff', seed=11)
    par('armario_metal', 'vestiario', 'n', -21.0, n=6, portas='fafffe', seed=12)
    par('armario_metal', 'vestiario', 's', -20.6, n=7, portas='fffafff', seed=13, cor='ClothNavy')
    for x in (-27.4, -20.8): poe('banco_vestiario', x, y, -19.2 if x < -24 else -18.0, 0, w=2.2)
    for i in range(4): par('chuveiro', 'vestiario', 's', -29.3 + i * 1.15, seed=i)
    for i in range(4): poe('divisoria', -28.72 + i * 1.15, y, -15.04, 90, comp=1.2, seed=i)
    for z in (-17.0, -18.0, -19.0): par('pia', 'vestiario', 'o', z, 0.0, seed=int(-z), quebrado=z == -18.0)
    placa('vestiario', 's', -23.6, 2.4, 'LAVE-SE. SEMPRE.', cor='ClothNavy', h=0.13)


def cozinha():
    y = em('cozinha')
    par('fogao_industrial', 'cozinha', 's', -21.4, bocas=3)
    P.coifa(-21.4, y + 2.25, -6.4 - 0.5, 180, w=1.9, alto=0.95)
    par('bancada_inox', 'cozinha', 's', -23.6 - 0.4, w=2.4, cuba=True, seed=2)
    par('bancada_inox', 'cozinha', 's', -18.8, w=2.4, seed=3)
    par('geladeira_industrial', 'cozinha', 'n', -19.0, portas=3, seed=1)
    par('geladeira_industrial', 'cozinha', 'n', -21.4, portas=2, seed=2)
    poe('bancada_inox', -21.6, y, -10.2, 0, w=3.0, d=0.9, seed=5)
    par('prateleira_industrial', 'cozinha', 'n', -23.6, w=1.8, carga='mista', cheia=0.45, seed=14, cor='MetalPlate', viga='MetalPlate')


def refeitorio():
    y = em('refeitorio')
    for i, (x, z, a) in enumerate(((-33.4, 2.8, 0), (-30.2, 1.6 - 2.4, 90), (-33.4, -2.0 + 1.2, 90), (-33.0, -9.6, 6), (-30.0, -5.0, 90))): poe('mesa_refeitorio', x, y, z, a, seed=i + 1, bandejas=2 if i != 3 else 0)
    poe('bancada_inox', -27.4 - 0.42, y, -8.6, 270, w=2.8, d=0.6, seed=9, coisas='nada')
    par('maquina_lanche', 'refeitorio', 's', -29.6, seed=7)
    par('maquina_lanche', 'refeitorio', 's', -28.4, cor='ClothBlue', seed=8)
    par('lixeira', 'refeitorio', 's', -31.0, seed=9)
    fixa('relogio', 'refeitorio', 's', -35.0, 2.8, r=0.3)
    placa('refeitorio', 'l', -5.0, 2.4, 'BOM APETITE', cor='JumpOrange', h=0.2)
    fixa('quadro_avisos', 'refeitorio', 'n', -31.0, 1.6, w=2.0, titulo='CARDÁPIO', seed=3)


def lab_seco():
    y = em('lab_seco')
    par('mesa_lab', 'lab_seco', 'n', 19.0, w=2.4, estante=True, seed=1)
    par('mesa_lab', 'lab_seco', 'n', 21.6, w=2.4, pia=False, microscopios=2, seed=2)
    par('mesa_lab', 'lab_seco', 'n', 24.2, w=2.0, pia=False, vidros=False, seed=3)
    for i, z in enumerate((-5.3, -4.5)): poe('mesa_lab', 22.6, y, z + (0.02 if i else -0.0), 180 if i == 0 else 0, w=3.0, seed=4 + i, pia=i == 0, microscopios=1 + i)
    for i, (x, z, a) in enumerate(((21.6, -6.4, 10), (23.8, -3.3, 190))): poe('cadeira_giratoria', x, y, z, a, seed=40 + i, cor='LabTeal')
    m = par('mesa_escritorio', 'lab_seco', 'l', -3.0, seed=9)
    cartas[8] = tuple(m.ponto('tampo'))
    fixa('quadro_negro', 'lab_seco', 'l', -6.4, 1.6, w=2.4)
    par('armario_metal', 'lab_seco', 's', 26.6, n=4, portas='ffaf', cor='LabWhite', seed=15)
    par('cilindro_gas', 'lab_seco', 's', 18.4, n=3, seed=1)
    P.papeis(26.0, y, -6.8, 0, r=1.1, n=8, seed=42)


def lab_contencao():
    y = em('lab_contencao')
    k, v, g = kit('malha', 'contencao'), kit('vidro', 'contencao'), kit('brilho', 'contencao')
    parede_vidro(k, v, 25.0, -23.98, -10.02, y, salas['lab_contencao'].h, ((-11.9, 1.7), (-19.2, 1.7)))
    for i, (z, estado) in enumerate(((-13.0, 'cheio'), (-17.0, 'quebrado'), (-21.0, 'cheio'))): tanque(27.4, z, y, i, estado)
    par('mesa_lab', 'lab_contencao', 'n', 19.4, w=2.4, estante=True, seed=6)
    par('mesa_lab', 'lab_contencao', 's', 19.4, w=2.4, seed=7, vidros=False)
    par('painel_controle', 'lab_contencao', 'o', -13.4, w=1.8, ligado=True, seed=9)
    poe('mesa_necropsia', 21.4, y, -17.2, 90)
    P.foco_cirurgico(21.4, y + salas['lab_contencao'].h, -17.2, 0, alto=1.6)
    par('cilindro_gas', 'lab_contencao', 'o', -20.6, n=2, seed=2)
    placa('lab_contencao', 'l', -15.0, 3.0, 'NÃO ALIMENTE', cor='HullRed', h=0.14)
    P.papeis(23.4, y, -13.4, 0, r=1.1, n=8, seed=44)


def parede_vidro(k, v, x, z0, z1, y, h, vaos, cor='MetalPlateDark'):
    beiras = sorted([z0, z1] + [q for c, w in vaos for q in (c - w / 2, c + w / 2)])
    for a, b in zip(beiras, beiras[1:]):
        meio = (a + b) / 2
        if any(abs(meio - c) < w / 2 for c, w in vaos):
            k.box((x, y + (2.4 + h) / 2 + 0.02, meio), (0.14, h - 2.4 + 0.04, b - a - 0.13), 'LabWhite')
            continue
        n = max(1, round((b - a) / 1.9))
        k.box((x, y + 0.26, meio), (0.2, 0.56, b - a - 0.13), 'LabWhite', bevel=0.012)
        k.box((x, y + 0.57, meio), (0.26, 0.06, b - a - 0.13), 'LabTeal', bevel=0.01)
        k.box((x, y + (2.75 + h) / 2 + 0.02, meio), (0.14, h - 2.75 + 0.04, b - a - 0.13), 'LabWhite')
        for i in range(n):
            q0, q1 = a + (b - a) * i / n + (0.065 if i == 0 else 0.03), a + (b - a) * (i + 1) / n - (0.065 if i == n - 1 else 0.03)
            v.box((x, y + 1.675, (q0 + q1) / 2), (0.03, 2.146, q1 - q0 - 0.004), 'Glass')
            if i: k.box((x, y + 1.675, a + (b - a) * i / n), (0.1, 2.15, 0.06), cor, bevel=0.01)
        k.solid(k.m, [(x + sx * 0.1, yy, zz) for sx in (-1, 1) for yy in (y, y + h) for zz in (a, b)])
    for q in beiras: k.box((x, y + h / 2, min(max(q, z0 + 0.065), z1 - 0.065)), (0.22, h + 0.06, 0.13), cor, bevel=0.015)


def tanque(x, z, y, seed, estado, r=0.85, h=2.9):
    poe('tanque_especime', x, y, z, 270, seed=seed, estado=estado, r=r, h=h, aceso=estado == 'cheio', numero='0%d' % (seed + 1))


def amostras():
    y = em('amostras')
    for x in (20.6, 23.4): par('estante_amostras', 'amostras', 'n', x, tipo='potes', w=2.4, seed=int(x), camada=1)
    poe('pedestal_amostra', 22.0, y, -33.0, 0)
    cartas[15] = (22.0, y + 0.01, -31.95)
    m = poe('mesa_lab', 25.6, y, -28.4, 270, w=1.8, pia=False, estante=False, seed=11, vidros=False)
    P.poca_agua(25.45, y, -26.9, 0, r=0.34)
    p = m.ponto('tampo')
    docs['deserto_solto'] = (p[0], p[1] + 0.003, p[2] - 0.2)
    fixa('relogio', 'amostras', 's', 19.2, 2.7)
    placa('amostras', 'o', -28.6, 2.5, 'CATALOGUE TUDO', cor='LabTeal', h=0.13)


def cabine_azul():
    y = em('cabine_azul')
    k = kit('malha', 'cabine_azul.cabine_azul_moveis_longe')
    for lado, x, yaw in (('o', -4.6, 90), ('l', 4.6, 270)):
        s = 1 if yaw == 90 else -1
        k.box((x + s * 0.012, y + 1.82, -30.05), (0.03, 0.16, 4.5), 'WoodDark', bevel=0.006)
        for i in range(7): H.jaleco_gancho(x + s * 0.027, y + 1.8, -32.0 + i * 0.65, yaw, seed=i + (7 if s < 0 else 0))
    m = poe('mesa_escritorio', 0, y, -28.3, 180, seed=51, itens=('papel', 'caneca'))
    poe('cadeira_giratoria', 0.1, y, -29.3, 8, seed=52)
    docs['deserto_azul'] = (m.ponto('tampo')[0], m.ponto('tampo')[1] + 0.003, m.ponto('tampo')[2])
    fixa('relogio', 'cabine_azul', 'n', 2.4, 2.3)
    poe('camera_tripe', -1.9, y, -28.2, 14)


def controle():
    y = em('controle')
    for x, s in ((-5.0, 1), (-2.4, 2), (0.2, 3)): poe('painel_controle', x + 0.2, y, -4.9, 0, w=2.4, ligado=s != 2, seed=20 + s)
    for i, (x, a) in enumerate(((-4.8, 170), (-2.0, 200), (0.6, 176))): poe('cadeira_giratoria', x, y, -3.6, a, seed=60 + i)
    obra(par, 'rack', 'controle', 'o', -2.8, n=3, ligado=True, seed=70)
    obra(par, 'rack', 'controle', 'l', -2.6, n=3, ligado=False, seed=71)
    m = poe('mesa_escritorio', -1.2, y, -0.75, 0, seed=61, itens=('papel', 'telefone', 'pasta'))
    cartas[9] = tuple(m.ponto('tampo'))
    fixa('quadro_mapa', 'controle', 's', 1.4 - 1.4, 2.35, w=2.6)
    fixa('relogio', 'controle', 's', 2.8, 2.7)
    P.papeis(3.0, y, -2.4, 0, r=1.0, n=8, seed=62)


def eixo():
    y = em('eixo')
    placa('eixo', 'n', -9.0, 2.4, 'CASA DE MÁQUINAS', seta='dir', cor='BrassDark', h=0.13)
    placa('eixo', 'n', 0.0, 2.4, 'SALA DE CONTROLE', cor='HullRed', h=0.13)
    placa('eixo', 's', 14.0, 2.4, 'ESTAÇÃO', seta='dir', cor='BrassDark', h=0.13)
    placa('eixo', 'n', 14.0, 2.4, 'NECROPSIA', seta='esq', cor='LabTeal', h=0.13)
    for zz, r in ((3.95, 0.09), (3.7, 0.06)): P.tubulacao([(-13.0, y + 2.85, zz), (22.2, y + 2.85, zz)], raio=r, cor='MetalPlate' if r > 0.07 else 'JumpOrange', teto=y + 3.2, lados=8, cada=6.0)
    barril(-3.0, y, 3.75, 0, seed=1)
    P.caixote(12.0, y, 3.65, 5, seed=5, s=0.8, texto='AMOSTRAS')
    fixa('extintor', 'eixo', 'n', 3.4, 0.5, 0.0)
    P.papeis(4.8, y, 2.4, 0, r=1.0, n=6, seed=64)


def necropsia():
    y = em('necropsia')
    par('gavetas_frias', 'necropsia', 'l', -3.0, colunas=4, aberta=(1, 1), seed=1)
    poe('mesa_necropsia', 17.4, y, -4.8, 0)
    P.foco_cirurgico(17.4, y + salas['necropsia'].h, -4.8, 0, alto=1.2)
    poe('mesa_necropsia', 15.2, y, -4.4, 8)
    par('mesa_lab', 'necropsia', 'o', -1.4, w=2.0, seed=13, microscopios=1, vidros=False)
    fixa('quadro_luz', 'necropsia', 's', 19.8, 1.8)
    m = par('mesa_lab', 'necropsia', 's', 21.2, w=1.4, seed=14, pia=False, vidros=False, microscopios=0)
    cartas[10] = tuple(m.ponto('tampo'))
    P.maca(18.9, y, -1.4, 40, seed=8)


def celas():
    y = em('celas')
    k, v, g = kit('malha', 'celas'), kit('vidro', 'celas'), kit('brilho', 'celas')
    H = salas['celas'].h
    zs = [-30.0, -24.6, -19.2, -13.8, -8.4]
    n = 0
    for lado, (xf, xm, yaw) in {'o': (19.2, 13.6, 90), 'l': (24.0, 29.6, 270)}.items():
        for z0, z1 in zip(zs, zs[1:]):
            n += 1
            cela(k, v, g, xf, xm, z0, z1, y, H, yaw, n)


def cela(k, v, g, xf, xm, z0, z1, y, H, yaw, n):
    s = 1 if xm > xf else -1
    esp = 0.24
    if z0 > -29.9:
        a, b = sorted((xf + s * esp / 2, xm + s * 0.05))
        parede(k, (a, z0), (b, z0), H + 0.06, 0.22, (), y - 0.03, 'LabWhite', 'LabWhite', barra=('SteelGrayDark', 0.33, 'SteelGrayDark'))
    fim = z1 if z1 > -9 else z1
    aberta = n in (2, 5, 7)
    cz = (z0 + z1) / 2
    with k.frame(xf, 0, cz, yaw):
        meia = (z1 - z0) / 2
        porta_x = -meia + 0.95
        vidro0, vidro1 = porta_x + 0.75, meia - 0.12
        bloco(k, (-meia - 0.001, y - 0.03, -esp / 2), (-meia + 0.2, y + H + 0.03, esp / 2), 'SteelGrayDark')
        bloco(k, (vidro0 - 0.12, y - 0.03, -esp / 2), (vidro0, y + H + 0.03, esp / 2), 'SteelGrayDark')
        bloco(k, (vidro1, y - 0.03, -esp / 2), (meia - 0.001, y + H + 0.03, esp / 2), 'SteelGrayDark')
        bloco(k, (-meia + 0.2, y + 2.35, -esp / 2 + 0.02), (vidro0 - 0.12, y + H + 0.03, esp / 2 - 0.02), 'SteelGrayLight')
        bloco(k, (vidro0, y - 0.03, -esp / 2 + 0.02), (vidro1, y + 0.5, esp / 2 - 0.02), 'SteelGrayLight')
        bloco(k, (vidro0, y + 2.7, -esp / 2 + 0.02), (vidro1, y + H + 0.03, esp / 2 - 0.02), 'SteelGrayLight')
        bloco(k, (vidro0, y + 0.5, -esp / 2 - 0.01), (vidro1, y + 0.56, esp / 2 + 0.01), 'HullRed', solido=False)
        q = (vidro0 + vidro1) / 2
        k.box((q, y + 1.63, 0), (0.08, 2.14, 0.12), 'SteelGrayDark', bevel=0.012)
        v.push(k.m)
        rng = random.Random(n)
        for a, b in ((vidro0, q - 0.04), (q + 0.04, vidro1)):
            if n in (2, 7) and a == vidro0: cacos(v, a + 0.002, b - 0.002, y + 0.562, y + 2.698, rng, 0.03)
            else: v.box(((a + b) / 2, y + 1.63, 0), (b - a - 0.004, 2.136, 0.035), 'Glass')
        v.stack.pop()
        k.solid(k.m, [(x, yy, z) for x in ((vidro0, vidro1) if n not in (2, 7) else (q, vidro1)) for yy in (y + 0.5, y + 2.7) for z in (-0.05, 0.05)])
        larg = vidro0 - 0.12 - (-meia + 0.2)
        cx = (-meia + 0.2 + vidro0 - 0.12) / 2
        desl = larg - 0.12 if aberta else 0.0
        with k.frame(cx + desl * 1.0, 0, -esp / 2 - 0.045): 
            k.box((0, y + 1.17, 0), (larg + 0.1, 2.3, 0.07), 'SteelGrayLight', bevel=0.012, solid=True)
            k.box((0, y + 1.75, 0.0), (larg * 0.6, 0.4, 0.085), 'Black', bevel=0.01)
            for q_ in (0.35, 0.75): k.box((0, y + q_, 0), (larg * 0.8, 0.05, 0.095), 'HullRed', bevel=0.008)
        k.box((cx + 0.35, y + 2.42, -esp / 2 - 0.045), (larg * 2 + 0.3, 0.09, 0.14), 'MetalDark', bevel=0.012)
        g.push(k.m)
        g.box((vidro0 - 0.06, y + 1.5, -esp / 2 - 0.012), (0.05, 0.05, 0.03), 'ToxicGlow' if aberta else 'Red')
        g.stack.pop()
    fundo_x = xm - s * 0.03
    obra('placa', xf - s * 0.115, y + 2.95, cz + (0.6 if s > 0 else -0.6), 270 if s > 0 else 90, texto='CELA %d' % n, cor='HullRed' if aberta else 'ClothNavy', h=0.2)
    x = xm - s * 1.05
    if n == 1: P.cama_ferro(xm - s * 0.55, y, z1 - 1.35, 180, seed=n)
    if n == 8:
        P.canteiro(xm - s * 0.5, y, cz, 270, w=2.4, seed=n, niveis=2, luz=True, morto=False)
        P.canteiro(xm - s * 2.3, y, cz - 0.4, 270, w=2.4, seed=n + 1, niveis=1, luz=False, morto=False)
    if n == 5: P.mesa_necropsia(xm - s * 1.6, y, cz + 0.3, 12, seed=n)
    if n == 7: P.caixote(xm - s * 1.0, y, z1 - 1.3, 14, seed=7, s=1.2, texto='VIVO', aberto=True)
    obra('placa', xf - s * 0.115, y + 3.42, cz + (0.6 if s > 0 else -0.6), 270 if s > 0 else 90, texto=('NÃO RESPONDA', 'MANTER DORMINDO', 'MANTER SECO', 'VAZIA', 'COLETA', 'LUZ SEMPRE ACESA', 'CHEGOU ONTEM', 'NÃO DESLIGAR O RÁDIO')[n - 1], cor='SteelGrayDark', h=0.12)


def estacao():
    y = em('estacao')
    k = kit('malha', 'estacao')
    via(k, (40.75, -19.7), (40.75, 20.2))
    obra('bonde', 40.75, trilho + 0.24, -3.2, 0, tipo='passageiro', seed=1)
    obra('bonde', 40.75, trilho + 0.24, 6.6, 0, tipo='carga', seed=2)
    for z in (5.0, 6.6, 8.2): P.caixote(40.75, trilho + 0.24 + 0.746, z, 4 * z, seed=int(z), s=1.0, texto='AMOSTRAS' if z == 6.6 else '')
    for z in (-15.5, -8.6, 4.6, 11.4): coluna(k, 37.9, z, y, salas['estacao'].topo, 0.5, 'Concrete', 'ConcreteDark')
    faixa(k, (38.45, y + 0.008, 0.0), (0.18, 40.0 - 0.1), 'Hazard')
    for z in (-11.6, 8.0): poe('banco_espera', 34.4, y, z, 90, n=4)
    par('prateleira_industrial', 'estacao', 'o', -13.6, w=2.4, h=2.6, cheia=0.45, seed=20, carga='mista')
    par('armario_metal', 'estacao', 'o', 14.6, n=5, portas='ffffa', cor='ClothOlive', seed=22)
    m = posto(31.6, y, 18.2, 90, 23, False)
    cartas[11] = tuple(m.ponto('tampo'))
    placa('estacao', 'o', 3.5, 2.95, 'LABORATÓRIOS', cor='LabTeal', h=0.2)
    placa('estacao', 'o', 7.9, 2.95, 'CÂMARA DO PORTAL', cor='HullRed', h=0.18)
    placa('estacao', 'o', 10.9, 2.95, 'SAÍDA', cor='PaintGreen', h=0.18, luminosa=True)
    placa('estacao', 'l', -8.0, 3.4, 'ESTAÇÃO MERIDIANO', cor='ClothNavy', h=0.5)
    placa('estacao', 'l', 9.0, 3.4, 'DEPÓSITO', seta='esq', cor='BrassDark', h=0.3)
    fixa('relogio', 'estacao', 'n', 34.0, 4.2, r=0.5)
    portao_tunel(k, 40.3, -20.0, y)
    barril(36.6, y, -17.8, 0, seed=4)
    barril(37.2, y, -17.2, 60, seed=5, cor='HullRed', simbolo='trevo')
    barril(36.4, y, -16.8, 20, seed=6)
    plataforma_carga(k, y)


def faixa(k, c, s, cor):
    k.face([(c[0] - s[0] / 2, c[1], c[2] - s[1] / 2), (c[0] - s[0] / 2, c[1], c[2] + s[1] / 2), (c[0] + s[0] / 2, c[1], c[2] + s[1] / 2), (c[0] + s[0] / 2, c[1], c[2] - s[1] / 2)], cor)


def via(k, a, b, y=trilho):
    a, b = Vector((a[0], y, a[1])), Vector((b[0], y, b[1]))
    d = b - a
    with k.frame(a.x, y, a.z, math.degrees(math.atan2(d.x, d.z))):
        n = round(d.length / 0.8)
        for i in range(n): k.box((0, 0.045, (i + 0.5) * d.length / n), (2.2, 0.13, 0.24), 'WoodDark', bevel=0.012)
        for s in (-0.72, 0.72):
            k.box((s, 0.13, d.length / 2), (0.15, 0.05, d.length), 'MetalDark')
            k.box((s, 0.195, d.length / 2), (0.075, 0.1, d.length - 0.02), 'MetalLight', bevel=0.01)


def portao_tunel(k, x, z, y):
    with k.frame(x, trilho, z, 0):
        k.box((0, 2.35, 0.1), (3.7, 4.7, 0.2), 'MetalPlateDark', bevel=0.03, solid=True)
        for s in (-1, 1):
            k.box((s * 0.85, 2.3, 0.23), (1.62, 4.4, 0.1), 'MetalPlate', bevel=0.02)
            for q in range(4): k.box((s * 0.85, 0.7 + q * 1.1, 0.3), (1.5, 0.14, 0.08), 'MetalPlateDark', bevel=0.015)
            k.box((s * 1.95, 2.4, 0.12), (0.3, 4.9, 0.32), 'Hazard', bevel=0.03)
        k.box((0, 4.85, 0.12), (4.2, 0.35, 0.34), 'Hazard', bevel=0.03)
        k.box((0, 2.0, 0.33), (0.5, 0.5, 0.1), 'HullRed', bevel=0.03)


def plataforma_carga(k, y):
    x0, x1, z0, z1 = poco
    with k.frame((x0 + x1) / 2, y, (z0 + z1) / 2):
        w, d = (x1 - x0) / 2, (z1 - z0) / 2
        k.box((0, 0.1, 0), (w * 2 - 0.3, 0.2, d * 2 - 0.3), 'MetalPlateDark', bevel=0.03, solid=True)
        k.box((0, 0.215, 0), (w * 2 - 0.7, 0.04, d * 2 - 0.7), 'MetalPlate', bevel=0.01)
        for sx in (-1, 1):
            for sz in (-1, 1):
                k.box((sx * (w - 0.1), 5.05, sz * (d - 0.4)), (0.16, 10.1, 0.16), 'MetalPlateDark', bevel=0.02, solid=True)
            k.tube((sx * (w - 0.1), 0.25, -(d - 0.4)), (sx * (w - 0.1), 3.6, d - 0.4), 0.035, None, 5, 'MetalPlateDark')
            k.tube((sx * (w - 0.1), 3.6, d - 0.4), (sx * (w - 0.1), 7.0, -(d - 0.4)), 0.035, None, 5, 'MetalPlateDark')
    P.caixote((x0 + x1) / 2 - 1.0, y + 0.236, (z0 + z1) / 2 - 1.2, 8, seed=30, s=1.1, texto='VIVO')
    P.caixote((x0 + x1) / 2 + 1.0, y + 0.236, (z0 + z1) / 2 + 1.0, -14, seed=31, s=0.9)
    barril((x0 + x1) / 2 + 1.2, y + 0.236, (z0 + z1) / 2 - 1.3, 0, seed=8)


def tunel():
    y = em('tunel')
    k = kit('malha', 'tunel')
    via(k, (-21.8, 23.8), (36.4, 23.8))
    obra('bonde', 8.0, y + 0.24, 23.8, 90, tipo='carga', seed=5)
    obra('bonde', -1.6, y + 0.24, 23.8, 90, tipo='passageiro', seed=6, cor='LabTeal')
    for x in (-18, -9, 0, 9, 18, 27, 36): arco_tunel(k, x, y)
    for r, yy in ((0.11, 3.4), (0.07, 3.1)): P.tubulacao([(-21.2, y + yy, 26.0 - r), (36.0, y + yy, 26.0 - r)], raio=r, cor='MetalPlate' if r > 0.1 else 'HullRed', cada=4.5)
    obra('placa', 20.0, y + 2.6, 21.202, 0, texto='ESTAÇÃO', seta='esq', cor='ClothNavy', h=0.25)
    obra('placa', -12.0, y + 2.6, 21.202, 0, texto='DEPÓSITO', seta='dir', cor='BrassDark', h=0.25)


def arco_tunel(k, x, y):
    for z in (21.2, 26.2):
        s = 1 if z < 23 else -1
        k.box((x, y + 2.75, z + s * 0.11), (0.4, 5.56, 0.28), 'ConcreteDark', bevel=0.03)
        k.box((x, y + 4.9, z + s * 0.55), (0.4, 0.3, 1.2), 'ConcreteDark', (0, -s * 42, 0), 0.03)
    k.box((x, y + 5.36, 23.7), (0.4, 0.34, 5.06), 'ConcreteDark', bevel=0.03)


def deposito():
    y = em('deposito')
    k = kit('malha', 'deposito')
    via(k, (-33.0, 23.8), (-21.6, 23.8))
    obra('bonde', -28.2, trilho + 0.24, 23.8, 90, tipo='carga', seed=8)
    P.caixote(-28.9, trilho + 0.24 + 0.746, 23.8, 0, seed=33, s=1.0)
    P.caixote(-27.5, trilho + 0.24 + 0.746, 23.7, 10, seed=34, s=1.1)
    for i, z in enumerate((12.2, 14.6, 17.0)):
        for j, x in enumerate((-37.0, -33.9, -30.8)):
            if (i, j) in ((1, 2), (0, 1), (2, 0)): continue
            obra('prateleira_industrial', x, y, z, 0, w=2.8, d=0.9, h=4.2, niveis=5, cheia=0.45, seed=i * 3 + j, carga='caixas' if (i + j) % 2 else 'mista')
    par('armario_metal', 'deposito', 'l', 12.0, n=5, portas='afffe', cor='ClothOlive', seed=30)
    for i, (x, z) in enumerate(((-24.1, 16.0), (-25.4, 16.9), (-23.4, 18.6))): P.caixote(x, y, z, i * 23, seed=40 + i, s=0.9 + 0.1 * (i % 2))
    P.caixote(-24.1, y + 0.93, 16.0, 12, seed=45, s=0.7)
    placa('deposito', 'n', -37.0, 3.6, 'DEPÓSITO 7', cor='BrassDark', h=0.24)
    placa('deposito', 'n', -27.0, 3.3, 'CASA DE MÁQUINAS', cor='BrassDark', h=0.2)
    placa('deposito', 'l', 19.6, 3.4, 'ESTAÇÃO', seta='esq', cor='ClothNavy', h=0.3)
    for z in (9.2, 10.2): barril(-22.8, y, z, z * 30, seed=int(z))
    faixa(k, (-28.0, y + 0.008, 21.84), (12.0, 0.18), 'Hazard')


def sala_amarela():
    y = em('sala_amarela')
    for u in (3.6, 5.6): par('estante_perfeita', 'sala_amarela', 'l', u, w=1.8, seed=int(u))
    for u in (2.8, 4.68): par('estante_perfeita', 'sala_amarela', 'o', u, w=1.8, seed=int(u) + 5)
    par('estante_perfeita', 'sala_amarela', 'n', -38.0, w=2.6, seed=9)
    c = poe('cadeira_madeira', -38.0, y, 3.1, 0)
    docs['deserto_amarelo'] = (-38.0, y + 0.492, 3.12)
    fixa('relogio', 'sala_amarela', 'n', -38.0, 2.55)


def maquinas():
    y = em('maquinas')
    obra('turbogerador', -24.6, y, -7.6, 0, seed=1)
    obra('turbogerador', -24.6, y, -3.2, 0, seed=2, cor='MechaYellow')
    par('painel_controle', 'maquinas', 'l', -4.6, w=2.4, seed=31, ligado=True)
    P.tubulacao([(-31.6, y + 3.7, -9.2), (-17.4, y + 3.7, -9.2), (-17.4, y + 3.7, 5.4), (-31.6, y + 3.7, 5.4)], raio=0.2, cor='MetalPlateDark', teto=y + 4.4, cada=5.0)
    for x, z in ((-28.6, 5.4), (-19.8, 1.2)): coluna(kit('malha', 'maquinas'), x, z, y, salas['maquinas'].topo, 0.45, 'ConcreteDark', 'MetalDark')
    par('prateleira_industrial', 'maquinas', 'o', 2.4, w=2.4, cheia=0.45, seed=33)
    P.bomba_agua(-30.9, y, -1.0, 90, seed=34)
    m = poe('mesa_escritorio', -15.0, y, 6.5, 270, seed=35, itens=('papel', 'caneca', 'pasta'), tampo='MetalPlate')
    cartas[12] = tuple(m.ponto('tampo'))
    for i, (x, z) in enumerate(((-30.8, -8.0), (-30.7, -7.2), (-31.2, -6.6))): barril(x, y, z, i * 40, seed=50 + i, cor=('HullRed', 'ClothBlue', 'MechaYellow')[i], simbolo='trevo')


def ninho():
    y = em('ninho')
    for i, (x, z, a) in enumerate(((-17.6, -21.0, 90), (-17.6, -24.0, 90), (-20.6, -24.6, 90), (-20.6, -28.0, 90), (-17.4, -28.8, 84), (-30.6, -24.6, 90), (-32.2, -21.6, 96), (-24.4, -31.6, 0), (-28.0, -32.0, 8))): poe('canteiro', x, y, z, a, w=2.4, seed=i, luz=i % 3 != 1, morto=i % 2 == 0)
    k = kit('malha', 'ninho')
    placa('ninho', 'l', -26.0, 2.6, 'CULTIVO 3', cor='PaintGreen', h=0.24)


def corredor_fundo():
    y = em('corredor_fundo')
    P.tubulacao([(-13.2, y + 2.55, -33.35), (23.2, y + 2.55, -33.35)], raio=0.16, cor='MetalPlateDark', teto=y + 3.0, cada=4.0)
    P.tubulacao([(-13.2, y + 2.6, -33.75), (23.2, y + 2.6, -33.75)], raio=0.07, cor='HullRed', teto=y + 3.0, cada=4.0)
    placa('corredor_fundo', 'n', -8.4, 2.3, 'SAÍDA', seta='dir', cor='PaintGreen', h=0.16, luminosa=True)
    placa('corredor_fundo', 'n', 16.0, 2.2, 'CELAS', seta='esq', cor='HullRed', h=0.16)
    P.caixote(2.4, y, -35.4, 12, seed=60, s=0.8)
    barril(7.6, y, -35.5, 0, seed=61, deitado=False)


def capacitores():
    y = em('capacitores')
    for i, x in enumerate((-8.6, -5.0, 5.0, 8.6)):
        for j, z in enumerate((0.0, 4.6)):
            if (i, j) == (2, 1): continue
            obra('capacitor', x, y, z, i * 30, seed=i * 2 + j, h=3.2, aceso=(i + j) % 3 != 0)
    obra('capacitor', 4.2, y, 3.4, 28, seed=9, h=3.2, aceso=False, tombado=True)
    k = kit('malha', 'capacitores')
    for x in (-8.6, -5.0, 5.0, 8.6): P.tubulacao([(x, y + 3.72, -5.3), (x, y + 3.72, 7.8)], raio=0.09, cor='Brass', teto=y + 4.0, lados=8, cada=6.0)
    par('painel_controle', 'capacitores', 's', 0.0, w=1.8, seed=40)
    m = par('mesa_escritorio', 'capacitores', 'n', 10.6, seed=41, itens=('papel', 'caneca'), tampo='MetalPlate')
    cartas[13] = tuple(m.ponto('tampo'))
    placa('capacitores', 'n', -4.4, 2.6, 'ALTA TENSÃO', cor='HullRed', h=0.2)


def sala_vermelha():
    y = em('sala_vermelha')
    m = poe('mesa_antiga', -40.9, y, -3.0, 90, w=1.7, d=0.85)
    poe('cadeira_madeira', -41.85, y, -3.0, 90)
    poe('cadeira_madeira', -39.9, y, -3.0, 270)
    p = m.ponto('tampo')
    docs['deserto_vermelho'] = (p[0] + 0.02, p[1] + 0.002, p[2])
    H.caneta_molhada(p[0] + 0.05, p[1], p[2] - 0.34, 60)
    H.porta_guarda_chuva(-38.6, y, -5.2, 0)
    fixa('relogio', 'sala_vermelha', 'o', -3.0, 2.0, r=0.2)


def hangar():
    y = em('hangar')
    k = kit('malha', 'hangar')
    x0, x1, z0, z1 = poco
    P.corrimao([(x0 - 0.12, y, z1 + 0.12), (x0 - 0.12, y, z0 - 0.12), (x1 + 0.12, y, z0 - 0.12), (x1 + 0.12, y, z1 + 0.12)])
    faixa(k, ((x0 + x1) / 2, y + 0.008, z1 + 0.32), (x1 - x0 + 0.6, 0.24), 'Hazard')
    for i, (x, z, a) in enumerate(((40.6, 14.8, 0), (41.7, 13.4, 20), (40.4, 13.2, 6))): P.caixote(x, y, z, a, seed=70 + i, s=1.0)
    P.caixote(40.55, y + 1.03, 13.95, 14, seed=74, s=0.8)
    par('prateleira_industrial', 'hangar', 'l', 1.3, w=2.8, d=0.9, h=3.0, cheia=0.45, seed=75)
    par('prateleira_industrial', 'hangar', 'l', -5.2, w=2.8, d=0.9, h=3.0, cheia=0.45, seed=76, carga='caixas')
    m = par('mesa_escritorio', 'hangar', 'n', 27.2, seed=77, itens=('papel', 'telefone', 'pasta'))
    cartas[2] = tuple(m.ponto('tampo'))
    par('armario_metal', 'hangar', 'n', 37.4, n=5, portas='ffaff', cor='ClothOlive', seed=78)
    for i in range(3): barril(29.6 + 0.7 * i, y, -8.9 + 0.25 * (i % 2) + 0.4, i * 50, seed=80 + i)
    obra('container', 27.4, y, 2.2, 0, seed=1, comp=6.0, cor='JumpOrange', texto='MERIDIANO', portas=(100, 20))
    obra('empilhadeira', 32.6, y, 6.6, 205, seed=1)
    obra('carro_queimado', 39.6, y, 8.6, 186, seed=2, modelo='caminhao', queimado=False, cor='Sandstone', batida=0.0, detalhe=0.5, falta=((1, 1),))
    placa('hangar', 'n', 34.0, 4.4, 'TERMINAL DE CARGA', cor='BrassDark', h=0.5)
    ponte_rolante(k, y)


def ponte_rolante(k, y):
    s = salas['hangar']
    x0, x1, z0, z1 = s.caixa
    alto = y + 6.4
    for x in (x0 + 0.25, x1 - 0.25):
        k.box((x, alto, (z0 + z1) / 2), (0.3, 0.4, z1 - z0 - 0.1), 'MetalPlateDark', bevel=0.02)
        for z in (-8.4, -2.0, 4.6, 11.2, 16.0): k.box((x + (0.1 if x > 30 else -0.1), (y + alto) / 2 - 0.1, z), (0.28, alto - y - 0.18, 0.34), 'MetalPlateDark', bevel=0.02)
    z = -2.0
    for q in (-0.7, 0.7): k.box(((x0 + x1) / 2, alto + 0.42, z + q), (x1 - x0 - 0.2, 0.5, 0.26), 'Hazard', bevel=0.02)
    cx = 34.5
    k.box((cx, alto + 0.8, z), (1.3, 0.34, 1.9), 'MetalPlateDark', bevel=0.03)
    k.tube((cx, alto + 0.7, z), (cx, y + 3.4, z), 0.03, None, 6, 'MetalDark')
    k.box((cx, y + 3.25, z), (0.34, 0.4, 0.24), 'Hazard', bevel=0.03)
    k.path([(cx, y + 3.1, z), (cx, y + 2.85, z), (cx + 0.16, y + 2.7, z), (cx, y + 2.54, z), (cx - 0.16, y + 2.66, z)], 0.045, 6, 'MetalDark')


def escadas_placas():
    for nome, lado, u, alturas in (('escada_leste', 'o', 5.35, (0, 5)), ('escada_carga', 'o', 10.75, (0, 5)), ('escada_norte', 'l', -37.15, (0, 5, 10.15))):
        em(nome)
        for h in alturas: placa(nome, lado, u, h + 1.9, ('NÍVEL 2', 'NÍVEL 1', 'TÉRREO')[alturas.index(h)], cor='HullRed' if h == 0 else 'LabTeal' if h == 5 else 'PaintGreen', h=0.16)
    em('escada_fundo')
    placa('escada_fundo', 's', 20.2, 2.2, 'NÍVEL 3', cor='HullRed', h=0.2)


cartas, docs = {}, {}
ordem = [escadas_placas, recepcao, seguranca, memorial, atrio, escritorios, diretoria, reuniao, corredor_adm, limpa_1, limpa_2, limpa_3, galeria, corredor_lab, arquivo, enfermaria, corredor_oeste, corredor_leste, corredor_norte, servidores, vestiario, cozinha, refeitorio, lab_seco, lab_contencao, amostras, cabine_azul, controle, eixo, necropsia, celas, estacao, tunel, deposito, sala_amarela, maquinas, ninho, corredor_fundo, capacitores, sala_vermelha, hangar]


def mobilia():
    cartas.clear(), docs.clear()
    quebradas = []
    for f in ordem:
        try: f()
        except Exception as erro:
            passo = traceback.extract_tb(erro.__traceback__)
            quebradas.append('%s: %s | %s' % (f.__name__, erro, ' < '.join('%s:%d' % (q.name, q.lineno) for q in passo[-3:])))
    if quebradas: raise RuntimeError('SALAS QUEBRADAS\n' + '\n'.join(quebradas))
    if faltam: print('FALTAM PECAS', sorted(faltam))
    return cartas, docs
