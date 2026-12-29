from LUGAR_aero_kit import *

nasce = 6.6
arcos = ((-14.45, -6, 3.3), (-6, 6, 5.0), (6, 14.45, 3.3))


def salas(o):
    c = o.corpo('terminal', 0, 0, fora=[(0.5, 'concreto'), (None, 'aero_branco')], te=0.45, moderno=True, cor_soco='ConcreteDark')
    s = {}

    def sala(nome, *medidas, **op):
        s[nome] = c.sala(nome, *medidas, **op)
        return s[nome]
    alto = dict(cobre=0, piso='granilite', teto='PlasterWhite')
    sala('saguao', -14, 14, 0.2, 14, 0.2, 6.4, parede='aero_saguao', **alto)
    sala('embarque', -14, 14, -15, -0.25, 0.2, 6.4, parede='aero_embarque', **alto)
    baixo = dict(teto='PlasterWhite')
    sala('triagem', -27, -14.45, -3.5, 14, 0.2, 3.7, piso='aero_epoxi', parede='aero_servico', **baixo)
    sala('alfandega', -27, -14.45, -15, -3.95, 0.2, 3.7, piso='vinil', parede='aero_servico', **baixo)
    sala('lanchonete', 14.45, 27, 3, 14, 0.2, 3.7, piso='ladrilho', parede='aero_lanche', **baixo)
    sala('cozinha', 19.3, 27, -4, 2.55, 0.2, 3.7, piso='branco', parede='parede_azulejo', **baixo)
    sala('escada0', 14.45, 18.85, -4.6, 2.55, 0.2, 3.7, piso='vinil', parede='aero_saguao', **baixo)
    sala('lavabo', 14.45, 18.85, -8.7, -5.05, 0.2, 3.7, piso='granilite', parede='aero_embarque', **baixo)
    sala('sanitario', 19.3, 27, -8.7, -4.45, 0.2, 3.7, piso='branco', parede='parede_azulejo', **baixo)
    sala('livraria', 14.45, 27, -15, -9.15, 0.2, 3.7, piso='taco', parede='aero_sala2', **baixo)
    sala('administracao', -27, -14.45, -1.5, 14, 4.4, 3.2, piso='taco', parede='aero_sala', **baixo)
    sala('diretoria', -27, -14.45, -8.45, -1.95, 4.4, 3.2, piso='taco', parede='aero_sala2', **baixo)
    sala('vip', -27, -14.45, -15, -8.9, 4.4, 3.2, piso='aero_carpete', parede='aero_saguao', **baixo)
    sala('escada1', 14.45, 18.85, -4.6, 2.55, 4.4, 2.9, piso='vinil', parede='aero_saguao', **baixo)
    c.solido(-14, 14, 0.2, 3.2, 4.12, 4.4, 'PlasterWhite')
    sala('mezanino', -14, 14, 0.2, 3.2, 4.4, 3.2, ceu=True, interno=True, piso='granilite', parede='aero_saguao', teto='PlasterWhite').bloco = 'terminal_saguao'
    ceu = dict(ceu=True, piso='aero_terraco')
    sala('terraco_s', 14.45, 27.45, -15.45, -5.05, 4.4, **ceu)
    sala('terraco_l', 19.3, 27.45, -5.05, 3, 4.4, **ceu)
    sala('terraco_n', 14.45, 27.45, 3, 14.45, 4.4, **ceu)
    for q, lados in (('terraco_s', 'sl'), ('terraco_l', 'l'), ('terraco_n', 'nl')): c.parapeito(s[q], 1.0, 0.2, cor='PlasterWhite', lados=lados, abre=[('l', -13.7, 2.0)] if q == 'terraco_s' else [])
    c.vazio(-13.98, 13.98, -0.25, 0.2, 5.4, 6.7, s['saguao'])
    return c, s


def vaos(c):
    vao = dict(tipo='vao')
    claro = dict(tipo='janela_reta', cor='PlasterWhite', cor_dentro='PlasterWhite')
    aco = dict(folha='ferro', cor='PlasterWhite', cor_dentro='PlasterWhite')
    for u, w in ((-8.4, 2.8), (0, 3.4), (8.4, 2.8)): c.porta('saguao', 'fora', 'n', u, w, 2.7, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
    for u, w in ((-12, 3.0), (-4.35, 3.6), (4.35, 3.6), (12, 3.0)): c.janela('saguao', 'n', u, w, 2.5, 0.45, **claro)
    for u, w in ((-12, 3.0), (-8.4, 2.8), (-4.35, 3.6), (0, 3.4), (4.35, 3.6), (8.4, 2.8), (12, 3.0)): c.janela('saguao', 'n', u, w, 2.3, 3.6, **claro)
    for u in (-7, 7):
        c.abre('saguao', 'embarque', 's', u, 3.6, 2.9, **vao)
    for u in (-7.7, 7.7):
        c.porta('embarque', 'fora', 's', u, 2.4, 2.7, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
        c.janela('embarque', 's', u, 2.4, 2.3, 3.6, **claro)
    for u, w in ((-11.3, 4.2), (-3.0, 4.0), (3.0, 4.0), (11.3, 4.2)):
        c.janela('embarque', 's', u, w, 2.5, 0.45, **claro)
        c.janela('embarque', 's', u, w, 2.3, 3.6, **claro)
    c.abre('saguao', 'triagem', 'o', 12.2, 2.4, 2.8, **vao)
    c.vazio(-14.45, -14, 7.2, 8.56, 0.2, 1.75, c.salas['triagem'])
    c.abre('triagem', 'fora', 'o', 1.0, 3.6, 3.1, **vao)
    c.porta('triagem', 'alfandega', 's', -17.2, 2.0, 2.6, **aco)
    for u in (-24.4, -20.7, -17): c.janela('triagem', 'n', u, 2.4, 0.9, 2.5, **claro)
    c.abre('embarque', 'alfandega', 'o', -9.4, 2.8, 2.8, **vao)
    c.porta('alfandega', 'fora', 's', -24.4, 2.0, 2.6, **aco)
    c.janela('alfandega', 's', -20.6, 2.8, 1.6, 1.4, **claro)
    c.janela('alfandega', 's', -16.8, 2.8, 1.6, 1.4, **claro)
    c.janela('alfandega', 'o', -9.4, 3.0, 1.4, 1.7, **claro)
    c.abre('saguao', 'lanchonete', 'l', 8.4, 6.0, 3.1, **vao)
    for u in (17.6, 21.0, 24.4): c.janela('lanchonete', 'n', u, 2.6, 2.5, 0.5, **claro)
    c.janela('lanchonete', 'l', 11.6, 3.2, 2.5, 0.5, **claro)
    c.porta('lanchonete', 'fora', 'l', 7.6, 2.2, 2.7, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
    c.abre('lanchonete', 'cozinha', 's', 25.6, 1.5, 2.5, **vao)
    c.janela('lanchonete', 's', 21.6, 3.6, 1.3, 1.1, 'vazia', para='cozinha', coluna=False)
    c.porta('cozinha', 'fora', 'l', -2.4, 1.4, 2.5, **aco)
    c.janela('cozinha', 'l', 0.6, 1.8, 1.1, 1.5, **claro)
    c.abre('saguao', 'escada0', 'l', 1.7, 1.6, 2.7, **vao)
    c.abre('embarque', 'lavabo', 'l', -6.9, 2.6, 2.7, **vao)
    c.porta('lavabo', 'sanitario', 'l', -6.6, 1.4, 2.5, **aco)
    c.janela('sanitario', 'l', -6.6, 2.2, 0.8, 2.2, **claro)
    c.abre('embarque', 'livraria', 'l', -12, 3.6, 2.8, **vao)
    for u in (17.6, 21.2, 24.8): c.janela('livraria', 's', u, 2.8, 2.3, 0.6, **claro)
    c.porta('livraria', 'fora', 'l', -10.6, 1.4, 2.5, **aco)
    c.porta('mezanino', 'administracao', 'o', 1.7, 1.8, 2.5, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
    c.porta('mezanino', 'escada1', 'l', 1.7, 1.6, 2.5, folha=False, cor='PlasterWhite', cor_dentro='PlasterWhite')
    c.porta('escada1', 'fora', 'l', 1.65, 1.6, 2.5, folha='AirlinerTeal', cor='PlasterWhite', cor_dentro='PlasterWhite')
    c.porta('administracao', 'diretoria', 's', -16.4, 1.4, 2.5, **aco)
    c.porta('diretoria', 'vip', 's', -16.4, 1.4, 2.5, **aco)
    for u in (3.0, 6.7, 10.4): c.janela('administracao', 'o', u, 2.8, 1.7, 0.9, **claro)
    c.janela('diretoria', 'o', -5.2, 3.6, 1.7, 0.9, **claro)
    c.janela('vip', 'o', -12, 3.4, 1.9, 0.7, **claro)
    for u in (-24.6, -20.7, -16.8): c.janela('vip', 's', u, 3.3, 2.1, 0.6, **claro)
    c.janela('administracao', 'l', 9.6, 5.0, 1.4, 0.95, 'vazia', para='saguao', coluna=False)
    for u in (-12.4, -7.0): c.janela('embarque', 'l', u, 3.6, 1.35, 4.85, para='fora', **claro)
    c.janela('saguao', 'l', 9.0, 5.0, 1.35, 4.85, para='fora', **claro)
    c.escada('saguao', 'mezanino', 0, 9.8, 's', 2.8, material='concreto', guarda='ferro')
    c.escada('escada0', 'escada1', 15.43, 0.85, 's', 1.95, 'U', 'concreto', 'e', 'ferro')
    c.escada('triagem', 'administracao', -26.15, 12.3, 's', 1.65, material='concreto', guarda='ferro')
    c.escada('fora', 'terraco_s', 34.05, -13.7, 'o', 1.9, material='concreto', guarda='ferro')
    c.guardas.append(('ferro', [[Vector((x, 4.4, z)) for x, z in q] for q in (((-13.95, 3.12), (-1.45, 3.12)), ((1.45, 3.12), (13.95, 3.12)))]))


def luminaria(b, x, z):
    x0, x1, alto = next(q for q in arcos if q[0] <= x <= q[1])
    topo = nasce + alto * (1 - (2 * (x - x0) / (x1 - x0) - 1) ** 2)
    b.d.tube((x, nasce + 0.9, z), (x, topo + 0.06, z), 0.025, None, 6, 'SteelGrayDark')
    b.k.tube((x, nasce + 0.84, z), (x, nasce + 1.0, z), 0.34, 0.1, 16, 'PlasterWhite')
    b.g.tube((x, nasce + 0.79, z), (x, nasce + 0.85, z), 0.27, 0.27, 16, 'TorchGlow')


def fachada(o, c):
    c.soco(-27, 27, -15, 14)
    c.friso(-27, -14.45, -15, 14, 8.1, 0.5, 0.16, 'PlasterWhite')
    c.solido(-27.5, -14.4, -15.5, 14.5, 4.02, 4.3, 'PlasterWhite', fora=True)
    brises(c, 'o', -27.45, (-14.3, -13.95, -9.95, -8.7, -7.35, -3.05, -1.7, -0.4, 0.9, 4.85, 8.55, 12.15, 13.4), 4.9, 7.6)
    c.solido(-28.25, -27.45, -15.2, 14.2, 7.6, 7.75, 'PlasterWhite', fora=True)
    c.solido(-28.25, -27.45, -15.2, 14.2, 4.72, 4.87, 'PlasterWhite', fora=True)
    c.solido(14.5, 28.7, 14.45, 16.6, 3.55, 3.8, 'PlasterWhite', fora=True)
    c.solido(27.45, 28.7, 3.2, 14.45, 3.55, 3.8, 'PlasterWhite', fora=True)
    c.solido(-27.0, -15.0, -17.4, -15.45, 7.75, 8.0, 'PlasterWhite', fora=True)
    c.solido(27.45, 27.56, -15.55, 14.55, 3.85, 4.41, 'PlasterWhite', fora=True)
    for x in (18.9, 23.4, 27.9): c.solido(x, x + 0.22, 16.1, 16.32, -0.6, 3.55, 'PlasterWhite', fora=True)
    for z in (4.0, 9.8): c.solido(28.2, 28.42, z, z + 0.22, -0.6, 3.55, 'PlasterWhite', fora=True)

    def faz(b):
        noite = bloco('terminal_noite')
        noite.pilha.append(b.mat)
        for i, (x0, x1, alto) in enumerate(arcos):
            casca(b, x0, x1, -18.6, 19.6, nasce, alto)
            timpano(b, x0, x1, 14.22, nasce, alto, 12, 1, noite=noite)
            timpano(b, x0, x1, -15.22, nasce, alto, 12, -1, noite=noite)
        noite.pilha.pop()
        for x in (-14.2, -6, 6, 14.2):
            for z0, z1 in ((14.45, 19.5), (-18.5, -15.45)): b.k.tijolo(x - 0.2, nasce - 0.4, z0, x + 0.2, nasce + 0.02, z1, 'PlasterWhite')
            pilotiV(b, x, 17.3, 0.14, nasce - 0.38, 1.7)
        for x in (-14.2, -6, 6, 14.2): pilotiV(b, x, -17.0, chaoPatio, nasce - 0.38, 1.2)
        for x in (-6, 6):
            b.k.tijolo(x - 0.2, nasce - 0.4, -15, x + 0.2, nasce + 0.02, 14, 'PlasterWhite')
            for z in (8.6, -7.6): pilotiV(b, x, z, 0.2, nasce - 0.38, 2.2)
        b.k.tijolo(-14.4, nasce - 0.42, 19.2, 14.4, nasce + 0.06, 19.5, 'PlasterWhite')
        b.k.tijolo(-13.6, nasce - 1.62, 19.24, 13.6, nasce - 0.42, 19.46, 'AirlinerTeal')
        b.k.tijolo(-13.6, nasce - 1.72, 19.22, 13.6, nasce - 1.62, 19.48, 'AirlinerOrange')
        escrita(b, 'AEROPORTO COQUEIRO', 0, nasce - 1.02, 19.475, 0, 0.86, 'EyeWhite', 'g', 25.5)
        escrita(b, 'BOA VIAGEM', 0, nasce - 1.02, 19.225, 180, 0.6, 'EyeWhite', 'k')
        with b.frame(-20.72, 0, 14.45, 0): mural(b, -5.9, 5.9, 4.5, 7.5, semente=9)
        with b.frame(-20.72, 0, 14.45, 0): mural(b, -5.9, 5.9, 0.7, 2.45, semente=4)
        for x, t in ((-7.7, 'PORTÃO 1'), (7.7, 'PORTÃO 2')):
            b.k.tijolo(x - 1.1, 3.0, -15.6, x + 1.1, 3.46, -15.45, 'AirlinerTeal')
            escrita(b, t, x, 3.23, -15.612, 180, 0.28, 'EyeWhite', 'g')
        b.k.tijolo(13.9, 3.1, 0.75, 14.0, 3.5, 2.55, 'AirlinerTeal')
        escrita(b, 'TERRAÇO', 13.888, 3.3, 1.65, -90, 0.24, 'EyeWhite', 'g')
        for x in (-11.4, -4.2, 4.2, 11.4): b.marca('luz', 'TorchGlow', x, 5.6, 16.8, 0, 9.0, 1.4, 1.5)
        for x in (-10, 0, 10): b.marca('luz', 'TorchGlow', x, 5.6, -16.6, 0, 9.0, 1.2, 1.5)
        for x in (19, 24.5): b.marca('luz', 'TorchGlow', x, 3.2, 15.4, 0, 6.0, 1.0, 1.5)
        for x, z in ((-11.4, 16.8), (-4.2, 16.8), (4.2, 16.8), (11.4, 16.8)): luminaria(b, x, z)
    depois(c, faz)


def saguao(o, s):
    q = s['saguao']
    for i, z in enumerate((3.95, 6.35, 8.75)): q.poe('aero_checkin', -10.2, z, 90, semente=i if i != 2 else 3)
    for i, z in enumerate((3.95, 6.35, 8.75)): q.poe(giratoria, -11.5, z + 0.35, 90, semente=i)
    for i in range(2): q.poe('aero_esteira', -13.38, 4.3 + i * 2.0, 90, semente=i)
    q.poe('aero_esteira_curva', -13.38, 7.9, 180)
    for x, z in ((-6.6, 4.9), (-6.6, 6.9)): q.poe('com_frade', x + 0.3, z)
    for i, (x, z, yaw) in enumerate(((3.6, 11.2, 90), (10.2, 4.4, 0), (10.2, 6.0, 180))): q.poe('aero_longarina', x, z, yaw, semente=i)
    q.poe('aero_globo', 3.9, 7.2)
    q.poe('aero_maquete', -3.9, 11.6, 0)
    q.poe('com_tapete_grande', 0, 11.7, 0, semente=0, livre='tapete embaixo dos vasos da entrada')
    for i, (x, z, yaw) in enumerate(((-7.6, 11.4, 30), (6.4, 12.4, 200), (11.9, 12.6, 95), (-8.2, 5.2, 80))): q.poe('aero_carrinho', x, z, yaw, semente=i)
    for i, (x, z, yaw) in enumerate(((-7.9, 8.9, 70), (8.2, 9.6, 20), (-2.9, 4.0, 100))): q.poe('aero_malas', x, z, yaw, semente=i)
    q.poe('civ_papeis_chao', 5.6, 9.6, 40)
    q.poe('aero_cinzeiro', 8.3, 4.4)
    q.poe(vaso, 13.4, 4.6)
    c = q.c
    c.solido(-6, 6, 3.4, 3.62, 9.2, 9.4, 'SteelGrayDark')
    q.teto('aero_painel_voos', 0, 3.5, 0, livre='painel pendurado na viga do arco').y = 9.2
    for x, z, y in ((-10, 9.6, 9.87), (0, 7.4, 11.6), (0, 12.2, 11.6), (10, 9.6, 9.87)): q.teto('aero_pendente', x, z, livre='pendurado no arco do telhado').y = y
    for x in (-10, 10): q.teto('com_globo', x, 1.7, livre='preso embaixo do mezanino', cor='TorchGlow', alcance=7, forca=1.2).y = 4.12
    q.posto(6.4, 7.4, 180, 'guarda', 12)
    q.posto(-4.6, 7.0, 90, 'convidado', 12)
    saque_sala(q, 'General', 4)
    q.caixa_saque('roupas', 'o', 2.0)
    m = s['mezanino']
    for i, x in enumerate((-10.4, 10.4)): m.poe('aero_longarina', x, 0.65, 0, semente=i + 2)
    for x in (-6.8, 6.8): m.poe('com_jardineira', x, 0.55, 0, semente=1)
    m.saque(-5.0, 1.6, 'General')


def embarque(o, s):
    q = s['embarque']
    for i, z in enumerate((-4.4, -10.8)):
        for j, x in enumerate((-10.6, -3.0, 3.0, 10.6)):
            if (i, j) in ((0, 1),): continue
            q.poe('aero_longarina', x, z, 0, semente=(i + j) % 4)
            q.poe('aero_longarina', x, z - 0.72, 180, semente=(i + j) % 4)
    q.poe('aero_raiox', -9.6, -2.8, 0, livre='esteira de raio x encostada no portico')
    q.poe('aero_portico', -7.4, -2.8, 0, livre='portico colado na maquina de raio x')
    for i, (nome, x, z, yaw) in enumerate((('maca', -3.4, -5.2, 0), ('suporte_soro', -5.1, -4.8, 0), ('civ_biombo', -3.2, -3.4, 0), ('caixas_militares', 4.3, -8.4, 80), ('aero_malas', 0.2, -8.0, 30), ('aero_malas', -10.4, -7.6, 170), ('aero_malas', 11.6, -7.4, 80), ('aero_carrinho', 1.0, -12.6, 40))): q.poe(nome, x, z, yaw, semente=i)
    q.poe('civ_papeis_chao', 2.2, -6.0, 60)
    q.encosta('com_freezer', 'n', 11.4)
    q.encosta('maquina_refri', 'n', 3.2)
    q.encosta('civ_maquina_lanche', 'n', 2.0)
    q.encosta('bebedouro', 'n', -2.4)
    q.encosta('com_mural', 'o', -4.6, y=1.6)
    for x in (-13.3, 13.3): q.poe(vaso, x, -14.2)
    for x, z, y in ((-10, -7.6, 9.87), (0, -4.6, 11.6), (0, -11, 11.6), (10, -7.6, 9.87)): q.teto('aero_pendente', x, z, livre='pendurado no arco do telhado').y = y
    q.posto(8.6, -9.0, 180, 'guarda', 12)
    q.posto(-3.4, -8.6, 90, 'bicho', 12)
    saque_sala(q, 'General', 4)
    q.saque(4.2, -7.0, 'Military')
    q.saque(-4.6, -6.0, 'Pharmacy')


def servico(o, s):
    q = s['triagem']
    for i in range(2): q.poe('aero_esteira', -14.98 - i * 2.0, 7.9, 0, semente=i + 3)
    q.poe('aero_esteira_curva', -18.58, 7.9, -90)
    q.poe('aero_esteira', -18.58, 6.3, 90, semente=1)
    q.poe('aero_carrossel', -19.2, 3.95, 0)
    q.poe('aero_trator_malas', -24.4, -1.4, -90)
    q.poe('aero_carreta_malas', -21.4, -1.4, 90, semente=0)
    q.poe('aero_carreta_malas', -23.4, 9.4, 0, semente=1)
    q.encosta('bancada_oficina', 'l', -1.6)
    q.encosta('armario_vestiario', 'n', -22.5)
    for i, (x, z, yaw) in enumerate(((-16.0, 9.8, 80), (-15.6, 6.0, 100), (-22.4, 7.0, 20))): q.poe('aero_malas', x, z, yaw, semente=i)
    lustra(q, ((-24, 1), (-18, 8.6), (-23, 11), (-17.6, -1.4)), 'civ_luminaria', alcance=9, forca=1.7)
    q.caixa_saque('ferramentas', 'l', 4.4)
    q.saque(-22.2, 1.0, 'Clothing')
    q.saque(-16.4, 1.4, 'General')
    q.posto(-23.6, 3.4, 180, 'convidado', 9)
    q = s['alfandega']
    for i, x in enumerate((-24.4, -20.8)): q.poe('aero_raiox', x, -7.2, 0, semente=i) if i else q.poe('com_balcao', x, -8.0, 0, semente=2)
    m = q.poe('mesa_reuniao_civ', -18.2, -12.8, 0)
    o.sobre(m, 'pasta_papeis', -1.0, 0)
    q.poe('aero_malas', -22.4, -13.2, 10, semente=3)
    q.poe('aero_malas', -20.6, -10.0, 60, semente=0)
    q.encosta('cofre_pequeno', 'o', -5.0)
    q.encosta('arquivo_aco', 'n', -21.0)
    q.encosta('arquivo_aco', 'n', -21.5)
    q.encosta('civ_mapa_ilha', 'n', -23.6, y=1.2)
    q.poe('caixote_aberto', -25.8, -12.2, 15)
    for z in (-13.6, -10.9): q.poe('caixas_militares', -26.3, z, 90, semente=int(-z) % 2)
    for x in (-23.0, -21.7): q.poe('civ_estante', x, -10.6, 0, semente=1)
    q.poe('com_cadeira', -18.2, -13.9, 0)
    q.poe('com_cadeira', -17.4, -11.7, 180, semente=1)
    q.poe('com_cadeira', -19.0, -11.7, 180, semente=1)
    q.encosta('retrato', 'n', -19.4, y=1.5)
    lustra(q, ((-24, -9.4), (-17.6, -9.4)), 'civ_luminaria', alcance=9, forca=1.7)
    o.caixa(q, 'policia', -19.4, -4.6, 180)
    q.saque(-18.8, -7.0, 'Clothing')
    q.saque(-22.4, -11.8, 'General')
    q.posto(-17.0, -8.6, 90, 'guarda', 9)


def leste(o, s):
    q = s['lanchonete']
    for x in (20.1, 22.1): q.poe('com_balcao', x, 4.9, 0, semente=2)
    q.poe('com_registradora', 20.6, 4.9, 180, y=1.102, livre='em cima do balcão')
    for x in (19.6, 20.6, 21.6, 22.6): q.poe('banqueta_bar', x, 5.75, semente=1)
    q.poe('com_vitrine', 24.2, 4.9, 0, semente=1)
    for i, (x, z) in enumerate(((17.2, 7.6), (21.0, 8.6), (24.6, 9.6), (18.2, 11.4), (22.6, 12.2))):
        t = q.poe('com_mesa_restaurante', x, z, semente=i)
        volta(q, t, 'ed' if i % 2 else 'ft', 'com_cadeira', semente=i % 3)
    q.encosta('com_jukebox', 'l', 5.2)
    q.encosta('com_freezer', 's', 16.2)
    q.poe(vaso, 15.2, 13.2)
    lustra(q, ((18, 7), (24, 7), (18, 11.8), (24, 11.8)), 'com_pendente', alcance=7.5, forca=1.5)
    q.saque(19.2, 9.8, 'Bar')
    q.saque(25.6, 11.6, 'Kitchen')
    q.posto(20.6, 10.4, 90, 'convidado', 9)
    q = s['cozinha']
    q.encosta('fogao_industrial', 's', 21.0)
    q.encosta('pia_inox', 's', 23.4)
    q.encosta('geladeira', 's', 25.4)
    q.encosta('com_freezer', 'o', 0.2, semente=1)
    q.poe('mesa_cozinha', 22.4, -0.4, 90)
    q.encosta('estante_potes', 'o', -2.4)
    q.poe('com_engradado', 26.4, -0.6, 10)
    q.poe('com_engradado', 26.4, 0.4, 100, semente=1)
    lustra(q, ((21.6, -1), (25, -1)), 'civ_luminaria', alcance=7, forca=1.5)
    q.saque(24.4, 0.6, 'Kitchen')
    q.saque(20.8, -1.4, 'Kitchen')
    for i, n in enumerate(('escada0', 'escada1')): lustra(s[n], ((16.65, 1.6),), 'com_globo', alcance=7, forca=1.4)
    q = s['lavabo']
    q.encosta('com_espelho', 'n', 16.6, y=1.2)
    q.encosta(vaso, 's', 18.2)
    lustra(q, ((16.6, -6.6),), 'com_globo', alcance=6, forca=1.3)
    q = s['sanitario']
    for x in (22.0, 23.4, 24.8): q.encosta('vaso_sanitario', 's', x)
    for x in (20.6, 21.8, 23.0): q.encosta('pia_banheiro', 'n', x, y=0.43)
    for x in (21.3, 22.7, 24.1, 25.5): q.c.solido(x - 0.04, x + 0.04, -8.7, -7.3, 0.4, 2.1, 'PlasterMint')
    lustra(q, ((23, -6.6),), 'civ_luminaria', alcance=7, forca=1.4)
    q.saque(25.6, -5.4, 'Bathroom')
    q = s['livraria']
    for u in (16.2, 17.6): q.encosta('com_estante_livros', 'n', u, semente=int(u) % 2)
    for u in (19.4, 21.35): q.encosta('com_gondola', 'n', u, semente=0)
    q.poe('com_vitrine', 18.4, -13.0, 0, semente=2)
    q.poe('com_vitrine', 21.2, -13.0, 0, semente=0)
    q.poe('com_balcao', 24.4, -12.6, -90, semente=1)
    q.poe('com_registradora', 24.4, -12.8, 90, y=1.102, livre='em cima do balcão')
    q.encosta('com_manequim', 'l', -14.2, semente=1)
    lustra(q, ((18.4, -12), (24, -12)), 'com_globo', alcance=8, forca=1.6)
    q.saque(19.8, -11.2, 'General')
    q.saque(25.8, -11.8, 'Clothing')


def alto(o, s):
    q = s['administracao']
    for i, (x, z) in enumerate(((-22.2, 11.4), (-18.0, 11.4), (-22.2, 7.0), (-18.0, 7.0))): escrivaninha(o, q, x, z, 180, (('telefone', 'folhas_soltas', 'luminaria_mesa'), ('maquina_escrever', 'pasta_papeis'))[i % 2] , visita=False)
    for u in (-24.0, -23.5, -21.0, -20.5): q.encosta('arquivo_aco', 'n', u)
    q.encosta('com_estante_livros', 'n', -17.4)
    q.encosta('civ_mapa_ilha', 's', -21.4, y=1.1)
    q.poe('civ_papeis_chao', -20.0, 9.2, 10)
    q.poe('mesa_cartas', -20.6, 3.4, 90)
    q.encosta('com_bancada_radio', 's', -24.6)
    q.poe(giratoria, -24.6, 0.2, 180)
    q.poe('sofa', -18.6, -0.95, 0)
    q.poe('mesa_centro', -18.6, 0.6)
    for x in (-24.4, -23.1): q.poe('civ_estante', x, 4.2, 0, semente=1)
    q.poe('civ_estante', -23.1, 3.7, 180, semente=2)
    q.poe('civ_estante', -24.4, 3.7, 180)
    q.poe('com_tapete', -18.6, 0.8, 0, semente=3)
    q.poe(vaso, -15.2, 6.4)
    lustra(q, ((-23.4, 9), (-17.6, 9), (-22, 2), (-17, 2)), 'civ_luminaria', alcance=9, forca=1.7)
    q.saque(-18.2, 3.6, 'Office')
    q.saque(-16.0, 9.4, 'Office')
    q.posto(-19.6, 5.0, 90, 'guarda', 9)
    q = s['diretoria']
    escrivaninha(o, q, -23.6, -5.0, 90, ('telefone', 'pasta_papeis', 'luminaria_mesa'))
    q.poe('com_tapete', -20.4, -5.2, 90, semente=1)
    q.encosta('sofa_saguao', 'n', -20.4)
    q.encosta('cofre_grande', 's', -25.6)
    q.encosta('com_estante_livros', 's', -23.4)
    q.encosta('retrato', 's', -21.4, y=1.4)
    q.encosta('bandeira_sala', 'n', -26.4)
    q.encosta('com_quadro', 'l', -5.2, y=1.4, semente=0)
    t = q.poe('mesa_jantar', -17.4, -5.0, 90, semente=1)
    volta(q, t, 'ft', 'com_cadeira', semente=2)
    q.poe('aero_globo', -26.0, -3.0)
    lustra(q, ((-23.6, -5.2), (-18, -5.2)), 'com_globo', alcance=8, forca=1.6)
    o.caixa(q, 'castelo', -19.2, -7.9, 0)
    q.saque(-18.4, -4.0, 'Office')
    q = s['vip']
    for i, (n, x, z, yaw) in enumerate((('sofa_sala', -24.0, -10.2, 180), ('mesa_centro', -24.0, -11.6, 0), ('poltrona_sala', -25.8, -11.8, 90), ('poltrona_sala', -22.2, -11.8, -90), ('com_tapete', -24.0, -11.8, 0))): q.poe(n, x, z, yaw, semente=1)
    q.poe('com_balcao', -18.4, -10.6, 180, semente=2)
    q.encosta('com_garrafeira', 'n', -19.4)
    for x in (-19.0, -18.2): q.poe('banqueta_bar', x, -11.4, semente=0)
    q.poe(vaso, -15.1, -12.4)
    lustra(q, ((-24, -12), (-18.4, -12)), 'com_globo', alcance=8, forca=1.6)
    q.poe('sofa_sala', -18.0, -14.4, 0, semente=2)
    q.poe('mesa_centro', -18.0, -13.2)
    q.encosta('com_quadro', 'n', -23.0, y=1.5, semente=0)
    q.saque(-20.8, -12.8, 'Bar')
    q = s['terraco_s']
    for i, x in enumerate((17.0, 20.4, 23.8)): q.poe('aero_telescopio', x, -14.6, 180, semente=i)
    for i, (x, z) in enumerate(((17.6, -8.6), (22.4, -8.0))):
        q.poe('com_guarda_sol', x, z, semente=i)
        for k, (u, yaw) in enumerate(((-1.7, 90), (1.7, -90))): q.poe('com_cadeira_bar', x + u, z, yaw, semente=k)
    q.poe('com_jardineira', 15.6, -5.5, 180, semente=0)
    for i, x in enumerate((22.1, 26.0)): q.poe('com_jardineira', x, -14.9, 0, semente=i)
    for i, (x, z) in enumerate(((16.2, -12.0), (25.6, -10.4))): q.poe('com_espreguicadeira', x, z, 180, semente=i)
    q.saque(20.0, -11.0, 'General')
    q.posto(19.6, -12.8, 180, 'guarda', 9)
    q = s['terraco_n']
    for i, (x, z) in enumerate(((18.0, 7.6), (23.4, 9.6))):
        q.poe('com_guarda_sol', x, z, semente=i + 1)
        for k, (u, yaw) in enumerate(((-1.7, 90), (1.7, -90))): q.poe('com_cadeira_bar', x + u, z, yaw, semente=k)
    for x in (17, 21, 25): q.poe('com_jardineira', x, 13.8, 180, semente=1)
    q.saque(21.0, 6.0, 'Kitchen')
    for n, x, z in (('terraco_s', 21, -10), ('terraco_n', 21, 9)): s[n].luz(x, 2.6, z, 'TorchGlow', 9, 1.0)


def terminal():
    o = Obra('aeroporto_terminal', 'ILHA/')
    fecha_lugar(o)
    c, s = salas(o)
    vaos(c)
    fachada(o, c)
    saguao(o, s)
    embarque(o, s)
    servico(o, s)
    leste(o, s)
    alto(o, s)
    placas(o, ((s['lavabo'], 'aero_aviso', 18.4, -6.6, 90, 7), (s['lanchonete'], 'aero_aviso', 15.4, 8.4, 90, 3), (s['alfandega'], 'aero_aviso', -15.4, -9.4, 90, 2)))
    o.vistas += [('rua', (24, 1.8, 46), (-4, 5, 10), 20), ('rua2', (-34, 1.8, 40), (-6, 5, 10), 20), ('patio', (20, 1.8, -44), (-2, 5, -10), 20), ('longe', (60, 14, 70), (0, 4, 0), 24), ('entrada', (0.5, 1.8, 13.2), (0, 5.2, 2), 15), ('checkin', (-3, 1.8, 10), (-12, 1.6, 5), 16), ('mezanino', (9, 6.1, 2.4), (-6, 3.4, -8), 15), ('sala_embarque', (12, 1.9, -1.2), (-6, 3, -13), 15), ('terraco', (24, 6.2, -5.2), (16, 5, -16), 16)]
    o.saque_nas_salas({'terminal/alfandega': ('Military', 6), 'terminal/triagem': ('Clothing', 5), 'terminal/livraria': ('Market', 5), 'terminal/lanchonete': ('Kitchen', 2), 'terminal/vip': ('Living', 4), 'terminal/cozinha': ('Kitchen', 3), 'terminal/embarque': ('General', 7), 'terminal/administracao': ('Office', 5), 'terminal/saguao': ('General', 4)})
    o.termina()


if __name__ == '__main__' and ('aeroporto_terminal' in args() or not args()): terminal()
