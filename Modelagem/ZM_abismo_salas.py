from ZM_abismo_grandes import *
from ZM_abismo_planta import *
from ZM_arq import lampada
import ZM_molde
from ZM_molde import catalogo, usar

folga = 0.026
atual = ['']
de_longe = {'saguao', 'museu', 'nucleo', 'doca', 'bombas', 'capela', 'controle', 'vestiario', 'plano', 'cantina', 'salao', 'terraco', 'elevador'}
cartas, papel = {}, {}
so_salas = set()


def obra(f, *a, **op):
    antes = dict(ZM_molde.alvo)
    g = atual[0]
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    try: return (catalogo[f] if isinstance(f, str) else f)(*a, **op)
    finally: ZM_molde.alvo.update(antes)


def em(nome, grupo=None, y=None):
    s = salas.get(nome)
    area = grupo or (s.grupo if s else 'mina')
    g = area + '.' + nome + ('_moveis_longe' if nome in de_longe else '_moveis')
    atual[0] = area
    usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
    return s.y if y is None else y


def lugar(nome, lado, u, rec=folga):
    s = salas[nome]
    alvo = {'n': (0, 1, 0), 's': (0, -1, 180), 'o': (1, 0, 90), 'l': (-1, 0, 270)}[lado]
    for i in range(len(s.pts)):
        a, d, comp, n = s.aresta(i)
        if abs(n.x - alvo[0]) + abs(n.z - alvo[1]) > 0.01: continue
        eixo = 0 if lado in 'ns' else 2
        ponta = a + d * comp
        if min(a[eixo], ponta[eixo]) - 0.01 <= u <= max(a[eixo], ponta[eixo]) + 0.01: return (u, a.z + n.z * rec, alvo[2]) if eixo == 0 else (a.x + n.x * rec, u, alvo[2])
    raise ValueError('%s sem parede %s em %.1f' % (nome, lado, u))


def par(f, nome, lado, u, alto=0.0, **op):
    x, z, yaw = lugar(nome, lado, u)
    return P.encosta(catalogo[f], x, salas[nome].y + alto, z, yaw, **op)


def fixa(f, nome, lado, u, alto, rec=0.0, **op):
    x, z, yaw = lugar(nome, lado, u, rec)
    return catalogo[f](x, salas[nome].y + alto, z, yaw, **op)


def poe(f, x, y, z, yaw=0, **op): return catalogo[f](x, y, z, yaw, **op)


def placa_sala(nome, lado, u, alto, texto, **op): return obra(fixa, 'placa', nome, lado, u, alto, 0.002, texto=texto, **op)


def titulo(nome, lado, u, alto, texto, **op): return obra(fixa, 'placa_nadir', nome, lado, u, alto, 0.002, texto=texto, **op)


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


def canto(nome, lado, u, seed, **op):
    x, z, yaw = lugar(nome, lado, u, 0.6)
    return poe('vaso_seco', x, salas[nome].y, z, yaw, seed=seed, **op)


def carta(i, m, dx=0.0, dz=0.0, ponto='tampo', alto=0.004):
    q = m.ponto(ponto)
    cartas[i] = (q[0] + dx, q[1] + alto, q[2] + dz)


def L(sala_, x, z, *resto, **op): lampada(sala_, x, z, *resto, **op)


def brilha(x, y, z, alcance, forca, cor, pisca=0.2, ritmo=0.8): spot('luz', x, y, z, pisca * 100, (alcance, forca, ritmo), cor)


def vivo(nome):
    f = catalogo[nome]

    def cresce(*a, **op):
        antes = dict(ZM_molde.alvo)
        g = atual[0] + '.crosta'
        usar(kit('malha', g), kit('brilho', g), kit('vidro', g), kit('cristal', g))
        try: return f(*a, **op)
        finally: ZM_molde.alvo.update(antes)
    cresce.desenha, cresce.__name__, cresce.crua = f.desenha, nome, f
    catalogo[nome] = cresce
    return cresce


crosta, cacho, espinho, veias, lume, estilhaco, haste_sonda = [vivo(q) for q in ('crosta', 'cacho', 'espinho', 'veias', 'lume', 'estilhaco', 'haste_sonda')]
