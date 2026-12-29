from OFICINA import *
from OFICINA_mapas import *
import OFICINA_acervo_cidade_comercio
from OFICINA_acervo_cidade_civico import leve, placaSala
from OFICINA_mer_base import chamas
from OFICINA_acervo_cidade import letreiro, neon, toldo
from LUGAR_mer_kit import condensador, exaustor, lampadaFora, respiro, tubulacao
from ABISMO_marcenaria import escrita
from ABISMO_obra import piramide
from OFICINA_escada_cor import escada_cor, pinta_folhas

fachada = dict(moldura='White', topo='ConcreteDark', descasca=False, relevo=0.0, tinta=0.0)
for nome_, base_ in (('menta', 'PlasterMint'), ('branco', 'PlasterWhite'), ('celeste', 'PlasterSky'), ('ocre', 'PlasterOchre'), ('creme', 'PlasterCream'), ('claro', 'Flash')): estilos['civ_' + nome_] = dict(estilos['reboco_creme'], base=base_, tons=(base_,), raros=(base_,), vao=base_, **fachada)
estilos['civ_azulejo'] = dict(estilos['azulejo'], moldura='White')
estilos['civ_lambri'] = dict(estilos['civ_creme'], base='WoodDark', tons=('WoodDark',), raros=('WoodDark',), vao='WoodDark')
estilos['meia_menta'] = dict(estilos['civ_creme'], meia=(1.3, 'civ_menta'))
estilos['meia_azul'] = dict(estilos['civ_creme'], meia=(1.3, 'civ_celeste'))
estilos['meia_azulejo'] = dict(estilos['civ_creme'], meia=(1.3, 'civ_azulejo'))
estilos['meia_alta'] = dict(estilos['civ_menta'], meia=(2.1, 'civ_azulejo'))
estilos['meia_lambri'] = dict(estilos['civ_menta'], meia=(1.1, 'civ_lambri'))
estilos['meia_sobria'] = dict(estilos['civ_creme'], meia=(1.1, 'civ_lambri'))
leves = {'maca': 0.38, 'bancada_pia': 0.38, 'carrinho_lab': 0.38, 'beliche_aco': 0.36, 'cadeira_escritorio': 0.5, 'quadro_avisos': 0.32, 'armario_vestiario': 0.7, 'cadeiras_espera': 0.6, 'suporte_soro': 0.38, 'armario_remedios': 0.18, 'cadeira_rodas': 0.22, 'console_controle': 0.4, 'capela_exaustao': 0.55, 'registrador': 0.6, 'rack_servidor': 0.5, 'civ_maquina_lanche': 0.28, 'chuveiro_box': 0.5, 'cilindros_gas': 0.5, 'estante_livros': 0.5, 'cadeira_alta': 0.4, 'lustre_nobre': 0.45, 'lustre_ferro': 0.5, 'planta_vaso': 0.55, 'lampada_gaiola': 0.5, 'bebedouro': 0.4, 'caixote': 0.6, 'mesa_policial': 0.5, 'maquina_escrever': 0.5, 'folhas_soltas': 0.4, 'civ_maquina_relogio': 0.7, 'civ_mostrador_torre': 0.8, 'sofa': 0.7, 'arara_fuzis': 0.5, 'bancada_oficina': 0.5, 'raio_x': 0.6, 'mesa_cirurgia': 0.5, 'cofre_grande': 0.4, 'armario_armas': 0.5, 'quadro_investigacao': 0.5, 'poltrona': 0.7, 'globo': 0.6, 'fogao_industrial': 0.6, 'canteiro': 0.5, 'com_caixa_dagua': 0.5, 'antena': 0.6, 'civ_ambulancia': 0.8, 'civ_leito_hospital': 0.5, 'civ_estante': 0.5, 'civ_jardineira': 0.3, 'civ_berco_hospital': 0.6, 'civ_cortina_leito': 0.62, 'hidrante_parede': 0.4, 'lixeira': 0.4, 'ventilador_pe': 0.5}
inteiros = ('cone', 'toldo', 'pasta', 'prancheta', 'balcao_triagem', 'radio_mesa', 'civ_placa', 'letreiro', 'neon', 'civ_cartaz', 'retrato', 'quadro_c', 'civ_mapa', 'civ_brasao', 'negatoscopio', 'civ_luminaria', 'telefone', 'tapete', 'mesa_', 'banco_capela', 'arquivo_aco', 'cadeira_simples', 'civ_guiche', 'civ_balcao')


def aligeira(o):
    for q in o.itens:
        if q.nome in leves or q.nome in acervo and not q.nome.startswith(inteiros):
            foco, luz_, q.nome = chama_de(q.nome), brilho_de(q.nome), leve(q.nome, leves.get(q.nome, 0.6))
            if foco: chamas[q.nome] = foco
            if luz_: q.op = dict(zip(('cor', 'alcance', 'forca'), luz_), **q.op)
        if q.nome in acervo: q.p = acervo[q.nome]


def barras(c, nomes, cor='PaintGreen', h=1.3, pe='SteelGrayDark', guarda=()):
    def faz():
        with c.quadro():
            for n in nomes:
                s = c.salas[n]
                b = bloco(s.bloco)
                b.pilha.append(c.b.mat)
                for a, e, sai, tinta in [(h - 0.045, h + 0.045, 0.03, cor), (0.0, 0.15, 0.026, pe)][:1 if n.startswith(('esc', 'torre')) else 2] + ([(0.86, 1.0, 0.08, 'WoodLight')] if n in guarda else []):
                    for x, z, yaw, u0, u1 in c.tira(s, s.y + a, s.y + e, sai):
                        if u1 - u0 < (0.45 if n.startswith('esc') else 0.12): continue
                        with b.frame(x, 0, z, yaw): b.d.tijolo(u0, s.y + a, 0, u1, s.y + e, sai, tinta, sem='t')
                b.pilha.pop()
    c.obra.depois.append(faz)


def placas(c, sala, *lista, cor='PaintGreen', y=2.86):
    for lado, u, texto in lista: c.salas[sala].encosta(placaSala(texto, cor), lado, u, y=y, livre=True)


def arandela(b, x, y, z, yaw=0, alcance=13, forca=0.9): lampadaFora(b, x, y, z, yaw, alcance, forca)



def fora_em(c, nome, lado, u, y, borda, **op):
    eixo, _ = lados_ret[lado]
    return c.obra.item(None, nome, u if eixo else borda, y, borda if eixo else u, giros[lado], corpo=c, livre=True, **op)


def pilastras(c, lado, borda, us, y0, y1, w=0.5, sai=0.14, cor='PlasterWhite'):
    eixo, sinal = lados_ret[lado]
    for u in us:
        for a, b, m, e in ((y0, y1, w / 2, sai), (y0, y0 + 0.3, w / 2 + 0.07, sai + 0.06), (y1 - 0.24, y1, w / 2 + 0.07, sai + 0.05)):
            f = sorted((borda - sinal * 0.05, borda + sinal * e))
            c.solido(*((u - m, u + m, *f) if eixo else (*f, u - m, u + m)), a, b, cor, fora=True)


def azulejos(c, lado, borda, u0, u1, y, cor='ClothBlue', passo=0.44, r=0.13, faixa=0.34):
    eixo, sinal = lados_ret[lado]
    p = lambda u, d: (u, borda + sinal * d) if eixo else (borda + sinal * d, u)

    def cheia(a, b, ya, yb):
        for u in (a, (a + b) / 2, b):
            for v in (ya, yb):
                (x, z), (xx, zz) = p(u, -0.03), p(u, 0.03)
                if c.em(x, v, z) <= 0 or c.em(xx, v, zz) != 0: return False
        return True

    def faz():
        with c.quadro():
            n = int((u1 - u0) / passo)
            for i in range(n):
                u = u0 + (i + 0.5) * (u1 - u0) / n
                if not cheia(u - passo * 0.7, u + passo * 0.7, y - faixa - 0.08, y + faixa + 0.08): continue
                x, z = p(u, 0)
                with c.b.frame(x, 0, z, giros[lado]):
                    k, m = c.b.d, (u1 - u0) / n / 2
                    k.quad((-r, y, 0.006), (0, y - r, 0.006), (r, y, 0.006), (0, y + r, 0.006), cor)
                    for v in (y - faixa, y + faixa): k.quad((-m, v - 0.03, 0.006), (m, v - 0.03, 0.006), (m, v + 0.03, 0.006), (-m, v + 0.03, 0.006), cor)
    c.obra.depois.append(faz)


def venezianas(c, lado, borda, us, y, h, w=0.5, meia=1.02, cor='PaintGreen'):
    eixo, sinal = lados_ret[lado]

    def faz():
        with c.quadro():
            for u in us:
                for s in (-1, 1):
                    a = u + s * (meia + w / 2)
                    with c.b.frame(a if eixo else borda, 0, borda if eixo else a, giros[lado]):
                        k = c.b.d
                        for x0, x1, y0, y1 in ((-w / 2, -w / 2 + 0.07, y, y + h), (w / 2 - 0.07, w / 2, y, y + h), (-w / 2 + 0.07, w / 2 - 0.07, y, y + 0.08), (-w / 2 + 0.07, w / 2 - 0.07, y + h - 0.08, y + h)): k.tijolo(x0, y0, 0, x1, y1, 0.06, cor)
                        n = round(h / 0.17)
                        for i in range(n):
                            v = y + 0.08 + (h - 0.16) * i / n
                            k.quad((-w / 2 + 0.07, v, 0.05), (w / 2 - 0.07, v, 0.05), (w / 2 - 0.07, v + (h - 0.16) / n, 0.015), (-w / 2 + 0.07, v + (h - 0.16) / n, 0.015), cor)
    c.obra.depois.append(faz)


def cadeiras(s, *pts, nome='cadeira_simples'):
    for x, z, yaw in pts: s.poe(nome, x, z, yaw)


def escrivaninha(o, s, x, z, yaw=0, coisas=('telefone', 'folhas_soltas', 'luminaria_mesa'), cadeira='cadeira_escritorio', visita=True):
    m = s.poe('mesa_escritorio', x, z, yaw)
    sn, cs = math.sin(math.radians(yaw)), math.cos(math.radians(yaw))
    s.poe(cadeira, x + sn * 0.72, z + cs * 0.72, yaw + 180)
    if visita: s.poe('cadeira_simples', x - sn * 0.8, z - cs * 0.8, yaw)
    for n, (u, v) in zip(coisas, ((-0.5, -0.1), (0.0, 0.05), (0.52, -0.15))): o.sobre(m, n, u, v)
    return m


def luzes(s, *pts, nome='civ_luminaria', alcance=14.0, forca=None):
    w, d = s.caixa[1] - s.caixa[0], s.caixa[3] - s.caixa[2]
    forca = forca or min(1.5, 0.75 + w * d / len(pts) / 90)
    for x, z in pts: s.teto(nome, x, z, cor='Flash', alcance=alcance, forca=forca)


def saque_sala(s, tag, n, margem=1.2):
    x, z = s.centro
    s.c.obra.ponto(s, 'sala', tag, x, s.y, z, 0, s.caixa[1] - s.caixa[0] - margem, n, s.caixa[3] - s.caixa[2] - margem)


def hospital():
    o = Obra('hospital', 'ILHA/', 'Hospital Santa Aurora')
    c = o.corpo('hospital', 0, 0, fora=[(1.25, 'civ_azulejo'), (3.85, 'civ_menta'), (None, 'civ_claro')], te=0.45, moderno=True, cor_soco='ConcreteDark')
    a, d, e = 0.2, 4.1, 8.0
    vin = dict(piso='vinil', parede='meia_menta', teto='White')
    men = dict(vin)
    azu = dict(vin, parede='meia_alta')
    cor0 = c.sala('corredor0', -18, 18, -1.2, 1.65, a, 3.4, **men)
    saguao = c.sala('saguao', -11, 3, 2, 9, a, 3.4, **vin)
    farmacia = c.sala('farmacia', -18, -11.4, 2, 9, a, 3.4, **men)
    pronto = c.sala('pronto_socorro', 3.4, 13.5, 2, 9, a, 3.4, **vin)
    raiox = c.sala('raio_x', -13.5, -6.5, -10.4, -1.55, a, 3.4, **men)
    cons1 = c.sala('consultorio', -6.1, 0, -10.4, -1.55, a, 3.4, **vin)
    cons2 = c.sala('pediatria', 0.4, 6.5, -10.4, -1.55, a, 3.4, **men)
    refeit = c.sala('refeitorio', 6.9, 18, -10.4, -1.55, a, 3.4, **vin)
    cor1 = c.sala('corredor1', -18, 18, -1.2, 1.65, d, 3.4, **men)
    enferm = c.sala('enfermaria', -18, 3, 2, 9, d, 3.4, **vin)
    uti = c.sala('uti', 3.4, 13.5, 2, 9, d, 3.4, **men)
    cirurgia = c.sala('cirurgia', -13.5, -4, -10.4, -1.55, d, 3.4, **azu)
    preparo = c.sala('preparo', -3.6, 3.4, -10.4, -1.55, d, 3.4, **azu)
    bercario = c.sala('bercario', 3.8, 11, -10.4, -1.55, d, 3.4, piso='vinil', parede='meia_azul', teto='White')
    vest = c.sala('vestiario', 11.4, 18, -10.4, -1.55, d, 3.4, **azu)
    cor2 = c.sala('corredor2', -18, 18, -1.2, 1.65, e, 3.4, **men)
    diret = c.sala('diretoria', -13.5, -6.5, -10.4, -1.55, e, 3.4, piso='tabua', parede='civ_creme', teto='White')
    plantao = c.sala('plantao', -6.1, 1.4, -10.4, -1.55, e, 3.4, **men)
    lab = c.sala('laboratorio', 1.8, 9, -10.4, -1.55, e, 3.4, **vin)
    arquivo = c.sala('prontuarios', 9.4, 18, -10.4, -1.55, e, 3.4, **men)
    solario = c.sala('solario', -18.45, 13.45, 2.1, 9.45, e, ceu=True, piso='lajota')
    for i, y in enumerate((a, d, e, 11.9)):
        c.sala('esc_o%d' % i, -18, -13.9, -10.4, -1.55, y, 3.4, **vin)
        c.sala('esc_l%d' % i, 13.9, 18, 2, 9, y, 3.4, **vin)
    alto = c.sala('cobertura', -13.45, 18.45, -10.85, 1.55, 11.9, ceu=True, piso='concreto')
    alto2 = c.sala('cobertura_n', -13.45, 13.45, 1.55, 2.1, 11.9, ceu=True, piso='concreto')
    alto3 = c.sala('cobertura_o', -18.45, -13.45, -1.1, 2.1, 11.9, ceu=True, piso='concreto')
    for s in (solario, alto, alto2, alto3): c.parapeito(s, 1.0, 0.25, cor='Flash')
    c.soco(-18, 18, -10.4, 9)
    for y in (4.1, 8.0): c.friso(-18, 18, -10.4, 9, y, 0.4, 0.22, 'PlasterMint')
    for i in range(3):
        c.escada('esc_o%d' % i, 'esc_o%d' % (i + 1), -14.87, -4.9, 's', 1.9, 'U', escada_cor('PlasterMint', 'Concrete'), 'd', 'ferro')
        c.escada('esc_l%d' % i, 'esc_l%d' % (i + 1), 14.87, 3.86, 'n', 1.9, 'U', escada_cor('PlasterMint', 'Concrete'), 'd', 'ferro')
        c.abre('corredor%d' % i, 'esc_o%d' % i, 's', -15.95, 2.6, 2.8, 'vao')
        c.abre('corredor%d' % i, 'esc_l%d' % i, 'n', 15.95, 2.6, 2.8, 'vao')
        c.janela('esc_o%d' % i, 's', -15.95, 2.6, 1.1, 2.2, 'janela_reta')
        c.janela('esc_l%d' % i, 'n', 15.95, 2.6, 1.1, 2.2, 'janela_reta')
    c.janela('esc_o1', 'o', -3.2, 1.5, 1.6, tipo='janela_reta')
    c.janela('esc_o2', 'o', -3.2, 1.5, 1.6, tipo='janela_reta')
    c.porta('esc_o3', 'cobertura', 'l', -3.2, 1.4, 2.5, folha='ferro')
    c.porta('esc_l3', 'cobertura', 's', 16.6, 1.4, 2.5, folha='ferro')
    c.porta('saguao', 'fora', 'n', -4, 2.8, 2.7, folha='ferro')
    c.porta('pronto_socorro', 'fora', 'n', 8.4, 2.6, 2.7, folha='ferro')
    c.porta('corredor0', 'fora', 'o', 0.2, 1.6, 2.6, folha='ferro')
    c.porta('corredor0', 'fora', 'l', 0.2, 1.6, 2.6, folha='ferro')
    c.porta('refeitorio', 'fora', 's', 16, 1.6, 2.6, folha='ferro')
    c.abre('saguao', 'corredor0', 's', -4, 3.6, 2.9, 'vao')
    c.abre('saguao', 'pronto_socorro', 'l', 4.2, 2.6, 2.8, 'vao')
    c.porta('pronto_socorro', 'corredor0', 's', 11, 2.2, 2.6, folha='ferro')
    c.porta('farmacia', 'corredor0', 's', -16.6, 1.3, 2.5, folha='ferro')
    c.janela('saguao', 'o', 5.2, 2.6, 1.3, 1.1, 'vazia', para='farmacia', coluna=False)
    c.porta('raio_x', 'corredor0', 'n', -9.4, 2.0, 2.6, folha='ferro')
    c.porta('consultorio', 'corredor0', 'n', -3, 1.4, folha='ferro')
    c.porta('pediatria', 'corredor0', 'n', 3.4, 1.4, folha='ferro')
    c.abre('consultorio', 'pediatria', 'l', -8.6, 1.6, 2.6, 'vao')
    c.abre('refeitorio', 'corredor0', 'n', 11, 2.6, 2.8, 'vao')
    c.porta('enfermaria', 'corredor1', 's', -14.5, 2.0, 2.6, folha='ferro')
    c.porta('enfermaria', 'corredor1', 's', 0.4, 2.0, 2.6, folha='ferro')
    c.abre('enfermaria', 'uti', 'l', 5.5, 2.2, 2.7, 'vao')
    c.porta('uti', 'corredor1', 's', 10.4, 2.0, 2.6, folha='ferro')
    c.porta('cirurgia', 'corredor1', 'n', -8.8, 2.2, 2.6, folha='ferro')
    c.porta('cirurgia', 'preparo', 'l', -6, 1.6, 2.6, folha='ferro')
    c.porta('preparo', 'corredor1', 'n', 0, 1.6, 2.6, folha='ferro')
    c.porta('bercario', 'corredor1', 'n', 9.6, 1.4, folha='ferro')
    c.janela('bercario', 'n', 6.2, 3.2, 1.6, 0.95, 'janela_reta', para='corredor1')
    c.porta('vestiario', 'corredor1', 'n', 14.8, 1.4, folha='ferro')
    for u in (-12.2, 9.4): c.porta('corredor2', 'solario', 'n', u, 2.0, 2.6, folha='ferro')
    for u in (-15.4, -8.4, -5.0, -1.6, 1.8, 5.2): c.janela('corredor2', 'n', u, 2.2, 1.8, tipo='janela_reta')
    c.porta('diretoria', 'corredor2', 'n', -8.4, 1.4, folha='ferro')
    c.porta('plantao', 'corredor2', 'n', -0.4, 1.4, folha='ferro')
    c.porta('laboratorio', 'corredor2', 'n', 5.4, 1.4, folha='ferro')
    c.abre('laboratorio', 'prontuarios', 'l', -3.4, 1.8, 2.6, 'vao')
    c.porta('prontuarios', 'corredor2', 'n', 14, 1.4, folha='ferro')
    for s, us in (('saguao', (-9, 0.8)), ('farmacia', (-14.7,)), ('pronto_socorro', (5.2, 11.6))):
        for u in us: c.janela(s, 'n', u, 2.4, 1.7, tipo='janela_reta')
    c.janela('farmacia', 'o', 5.5, 2.4, 1.2, 1.7, 'janela_reta')
    for u in (-15.6, -12.2, -8.8, -5.4, -2.0, 1.0): c.janela('enfermaria', 'n', u, 2.2, 1.9, 0.9, 'janela_reta')
    for u in (5.4, 8.4, 11.4): c.janela('uti', 'n', u, 2.2, 1.9, 0.9, 'janela_reta')
    c.janela('enfermaria', 'o', 5.5, 2.6, 1.9, 0.9, 'janela_reta')
    for s, us in (('raio_x', (-10,)), ('consultorio', (-4.4, -1.6)), ('pediatria', (2, 4.9)), ('refeitorio', (9, 12.6)), ('cirurgia', (-11.4, -8.0)), ('preparo', (-1.8,)), ('bercario', (5.4, 9.2)), ('vestiario', (14.2,)), ('diretoria', (-11.6, -8.4)), ('plantao', (-2.4,)), ('laboratorio', (3.6, 7.2)), ('prontuarios', (11.6, 15.8))):
        for u in us: c.janela(s, 's', u, 2.2, 1.6 if s not in ('cirurgia', 'preparo', 'raio_x', 'vestiario') else 1.1, 0.95 if s not in ('cirurgia', 'preparo', 'raio_x', 'vestiario') else 1.9, 'janela_reta')
    for i, s in enumerate(('refeitorio', 'vestiario', 'prontuarios')): c.janela(s, 'l', -6, 2.6, 1.6 if i != 1 else 1.1, 0.95 if i != 1 else 1.9, 'janela_reta')
    for i in (1, 2):
        for l in 'lo': c.janela('corredor%d' % i, l, 0.2, 1.6, 1.8, tipo='janela_reta')
    c.solido(2.6, 14.4, 9.3, 13.9, 3.72, 4.1, 'White', fora=True)
    for x in (3.4, 13.4): c.solido(x - 0.2, x + 0.2, 12.9, 13.3, -1, 3.72, 'White', fora=True)
    c.solido(-6.6, -1.4, 9.3, 11.6, 3.2, 3.45, 'White', fora=True)
    for m in (-17.3, -13.9, -10.5, -7.1, -3.7, -0.5, 2.7, 3.9, 6.9, 9.9, 12.9):
        for u in ((m - 0.24, m + 0.24) if m not in (2.7, 3.9) else (m,)): c.solido(u - 0.06, u + 0.06, 9.4, 9.95, 4.1, 7.65, 'White', fora=True)
    c.solido(14.3, 17.6, 3.4, 7.6, 15.8, 17.9, 'PlasterMint', fora=True)
    c.solido(18.3, 18.75, 6.4, 9.9, 3, 17.2, 'PlasterMint', fora=True)
    mobilia_hospital(o, c)
    fachada_hospital(o, c)
    aligeira(o)
    o.termina()


def mobilia_hospital(o, c):
    s = c.salas
    for i in range(3): luzes(s['corredor%d' % i], *((x, 0.2) for x in (-13, -4.4, 4.4, 13)))
    for i in range(4):
        luzes(s['esc_o%d' % i], (-15.95, -3.2))
        luzes(s['esc_l%d' % i], (15.95, 2.7))
    for n, pts in dict(saguao=((-8, 5.5), (0, 5.5)), farmacia=((-14.7, 5.5),), pronto_socorro=((6, 5.5), (11, 5.5)), raio_x=((-10, -6),), consultorio=((-3, -6),), pediatria=((3.4, -6),), refeitorio=((9.8, -6), (15, -6)), enfermaria=((-14.6, 5.5), (-7.5, 5.5), (-0.6, 5.5)), uti=((6, 5.5), (11, 5.5)), cirurgia=((-11.8, -3.2),), preparo=((0, -6),), bercario=((7.4, -6),), vestiario=((14.7, -6),), diretoria=((-10, -6),), plantao=((-2.4, -6),), laboratorio=((5.4, -6),), prontuarios=((11.8, -6), (15.8, -6))).items(): luzes(s[n], *pts)

    barras(c, [n for n in s if not s[n].ceu and s[n].op['parede'] != 'meia_alta' and n != 'bercario'], guarda=('corredor0', 'corredor1', 'corredor2'))
    barras(c, ['cirurgia', 'preparo', 'vestiario'], 'AirlinerTeal', 2.1)
    barras(c, ['bercario'], 'ClothNavy')
    placas(c, 'corredor0', ('n', -16.6, 'FARMÁCIA'), ('n', 11, 'EMERGÊNCIA'), ('s', -9.4, 'RAIO X'), ('s', -3, 'CONSULTÓRIO'), ('s', 3.4, 'PEDIATRIA'), ('s', 11, 'REFEITÓRIO'), ('s', -15.95, 'ESCADA'))
    placas(c, 'corredor1', ('n', -14.5, 'ENFERMARIA'), ('n', 0.4, 'ENFERMARIA'), ('n', 10.4, 'UTI'), ('s', -8.8, 'CIRURGIA'), ('s', 0, 'ESTERILIZAÇÃO'), ('s', 9.6, 'BERÇÁRIO'), ('s', 14.8, 'VESTIÁRIO'))
    placas(c, 'corredor2', ('s', -8.4, 'DIRETORIA'), ('s', -0.4, 'PLANTÃO'), ('s', 5.4, 'LABORATÓRIO'), ('s', 14, 'PRONTUÁRIOS'))
    placas(c, 'saguao', ('l', 4.2, 'EMERGÊNCIA'), ('s', -4, 'CONSULTÓRIOS'), ('o', 5.2, 'FARMÁCIA'))
    for i in range(3):
        s['corredor%d' % i].encosta('extintor', 'n', 13.0 if i else -10.0, y=1.02)
        s['corredor%d' % i].encosta('hidrante_parede', 'n' if i != 1 else 's', 6.4 if i == 0 else 6.9 if i == 2 else -12.6, y=1.02)

    def canos():
        with c.quadro():
            for y in (0.2, 4.1, 8.0):
                for z, k, tinta in ((-0.98, 0.05, 'ClothRed'), (-0.82, 0.035, 'SteelGrayLight')): c.b.d.tube((-17.95, y + 3.22, z), (17.95, y + 3.22, z), k, None, 6, tinta)
                for x in range(-16, 18, 4): c.b.d.tijolo(x - 0.03, y + 3.22, -1.05, x + 0.03, y + 3.4, -0.75, 'SteelGrayDark', sem='c')
    o.depois.append(canos)
    q = s['saguao']
    q.poe('balcao_triagem', -8.4, 3.5, 0)
    q.poe('cadeira_escritorio', -8.6, 2.75, 0)
    for x, z, yaw in ((0.6, 7.2, 180), (0.6, 4.9, 0), (-7.6, 7.6, 90)): q.poe('cadeiras_espera', x, z, yaw)
    q.canto('planta_vaso', 'nl')
    q.encosta('civ_maquina_lanche', 's', 1.9)
    q.encosta('bebedouro', 's', 0.6)
    q.poe('cadeira_rodas', -1.9, 7.9, 200)
    q.poe('civ_mala_viagem', -5.6, 5.0, 30)
    q.poe('civ_papeis_chao', -3.6, 5.6, 20)
    q.encosta('relogio_parede', 's', -8.6, y=2.4)
    q.encosta('quadro_avisos', 's', -10.0, y=1.1)
    saque_sala(q, 'General', 3)

    q = s['farmacia']
    for u in (3.0, 7.4): q.encosta('armario_remedios', 'o', u)
    for u in (-17.2, -12.94): q.encosta('armario_remedios', 'n', u)
    q.poe('civ_estante', -15.4, 4.6, -90)
    q.poe('civ_estante', -14.9, 4.6, 90)
    q.encosta('geladeira_lab', 'l', 8.2)
    m = q.encosta('bancada_lab', 'l', 3.2)
    o.sobre(m, 'prancheta', 0.5, 0)
    q.poe('caixote_aberto', -13.4, 7.4, 20)
    q.caixa_saque('farmacia', 's', -14.2)
    q.caixa_saque('farmacia', 'o', 5.4)
    saque_sala(q, 'Pharmacy', 4)

    q = s['pronto_socorro']
    q.poe('civ_leito_hospital', 7.0, 3.4, 0, semente=2)
    q.poe('civ_leito_hospital', 5.0, 7.7, 180, semente=1)
    q.poe('suporte_soro', 5.9, 8.4, 0, semente=1)
    q.poe('civ_cortina_leito', 6.4, 7.6, 0, semente=1, livre=True)
    q.poe('suporte_soro', 7.9, 2.6, 0)
    q.poe('civ_monitor_sinais', 6.1, 2.5, 0)
    q.encosta('armario_remedios', 'l', 2.7)
    m = q.encosta('bancada_pia', 'l', 5.0)
    o.sobre(m, 'potes', -0.6, 0)
    q.poe('carrinho_lab', 10.4, 4.6, 70)
    q.poe('maca', 11.0, 6.4, 75)
    q.poe('civ_biombo', 12.6, 8.1, 180, livre=True)
    q.caixa_saque('farmacia', 's', 8.9)
    q.saque(9.4, 6.6, 'Pharmacy')

    q = s['corredor0']
    q.poe('maca', -12.0, -0.75, 0)
    q.poe('maca', -0.4, 1.2, 180)
    q.poe('maca', 8.6, -0.75, 0)
    q.poe('cadeira_rodas', 12.9, 1.0, 130)
    q.poe('civ_papeis_chao', 5.4, 0.3, 50)
    q.poe('civ_mala_viagem', 7.6, 1.2, 15, semente=1)

    q = s['raio_x']
    q.poe('raio_x', -10.4, -7.2, 0)
    q.encosta('sinal_perigo', 'n', -11.0, y=1.5, semente=1)
    q.encosta('negatoscopio', 'l', -4.6, y=1.2)
    q.encosta('console_controle', 'o', -4.4)
    q.poe('civ_biombo', -8.2, -3.6, 90)
    q.canto('armario_vestiario', 'sl', 'l')
    q.encosta('rack_servidor', 's', -12.8)
    q.saque(-8.2, -8.6, 'Office')
    q.saque(-7.6, -5.2, 'Pharmacy')

    for n, x0, lado in (('consultorio', -6.1, 'o'), ('pediatria', 6.5, 'l')):
        q = s[n]
        k = 1 if lado == 'o' else -1
        m = escrivaninha(o, q, x0 + k * 1.6, -5.2, 90 if k < 0 else -90)
        q.encosta('maca', lado, -8.2)
        q.encosta('armario_remedios', lado, -2.3)
        q.poe('civ_biombo', x0 + k * 1.75, -8.0, 90)
        q.encosta('pia_banheiro', 'l' if k > 0 else 'o', -5.2, y=0.43)
        q.encosta('arquivo_aco', 'l' if k > 0 else 'o', -3.9)
        q.encosta('quadro_avisos', 'l' if k > 0 else 'o', -2.6, y=1.1)
        q.saque(x0 + k * 3.4, -3.2, 'Pharmacy')
    s['pediatria'].poe('tapete_redondo', 2.9, -8.2)
    s['pediatria'].poe('caixote_aberto', 1.4, -6.6, 10)
    s['consultorio'].poe('civ_papeis_chao', -2.4, -5.6)

    q = s['refeitorio']
    for x in (9.4, 12.4):
        for z in (-8.6, -5.6): q.poe('mesa_refeitorio', x, z, 0)
    q.encosta('pia_inox', 'l', -3.4)
    q.encosta('geladeira', 'n', 16.9)
    q.encosta('fogao_industrial', 'n', 15.6)
    q.poe('civ_balcao', 14.1, -3.9, -90, semente=0)
    q.encosta('civ_maquina_lanche', 'o', -2.4)
    q.canto('lixeira', 'so')
    q.encosta('relogio_parede', 'o', -5.6, y=2.4)
    q.caixa_saque('mercado', 'l', -8.6)
    for i, u in enumerate((-9.4, -8.5, -7.6)):
        m = q.encosta('armario_cozinha_baixo', 'o', u, semente=0)
        o.sobre(m, ('microondas', 'filtro_barro', 'garrafa_termica')[i], 0, 0)
    q.encosta('com_quadro', 'o', -3.9, y=1.5, semente=0)
    q.encosta('quadro_avisos', 'n', 8.0, y=1.4)
    q.encosta('ventilador_pe', 's', 10.8)
    q.encosta('planta_vaso', 's', 14.2)
    saque_sala(q, 'Kitchen', 4)

    q = s['corredor1']
    q.poe('maca', -5.0, 1.25, 180)
    q.poe('maca', 5.0, 1.2, 180)
    q.poe('carrinho_lab', -11.4, 1.2, 0)
    q.poe('suporte_soro', -3.5, 1.3, 0)
    q.poe('civ_papeis_chao', -7.2, 0.0, 30)
    q.encosta('cadeiras_espera', 's', 2.2)

    q = s['enfermaria']
    for i, x in enumerate((-16.9, -13.9, -10.5, -7.1, -3.7)):
        q.poe('civ_leito_hospital', x, 7.85, 180, semente=i)
        q.poe('civ_cortina_leito', x + 1.35, 7.6, 0, semente=i % 3 // 2, livre=True)
        q.encosta('criado_mudo', 'n', x + 0.85, livre=True)
    for i, x in enumerate((-11.6, -8.6, -5.6, -2.6)):
        q.poe('civ_leito_hospital', x, 3.15, 0, semente=i + 1)
        if i % 2: q.poe('suporte_soro', x + 0.85, 2.5, 0, semente=i)
        else: q.poe('civ_cortina_leito', x + 1.4, 3.3, 0, semente=0, livre=True)
    m = q.poe('mesa_escritorio', -0.4, 6.4, 90)
    o.sobre(m, 'prancheta', -0.4, 0)
    o.sobre(m, 'luminaria_mesa', 0.5, -0.1)
    q.poe('cadeira_escritorio', 0.4, 6.4, -90)
    q.canto('armario_remedios', 'nl', 'l')
    q.poe('cadeira_rodas', -16.9, 3.6, 60)
    q.poe('civ_mala_viagem', -12.4, 5.6, 80, semente=1)
    q.caixa_saque('farmacia', 'l', 3.0)
    saque_sala(q, 'Pharmacy', 4)

    q = s['uti']
    for i, x in enumerate((6.9, 9.9)):
        q.poe('civ_leito_hospital', x, 7.85, 180, semente=i * 2)
        q.poe('civ_monitor_sinais', x - 0.95, 8.4, 180, semente=i)
        q.poe('suporte_soro', x + 0.95, 8.4, 0, semente=1)
    q.encosta('cilindros_gas', 'l', 7.6)
    m = q.encosta('bancada_pia', 'l', 4.6)
    q.encosta('armario_remedios', 's', 4.2)
    q.poe('civ_cortina_leito', 8.4, 7.6, 0, livre=True)
    q.poe('carrinho_lab', 7.4, 4.2, 20)
    q.encosta('registrador', 's', 6.4)
    q.saque(11.4, 6.0, 'Pharmacy')

    q = s['cirurgia']
    q.poe('mesa_cirurgia', -8.8, -6.4, 0, cor='Flash', alcance=12, forca=1.4)
    q.poe('civ_monitor_sinais', -10.2, -7.8, 60)
    q.poe('suporte_soro', -10.1, -6.4, 0)
    q.poe('carrinho_lab', -7.4, -6.4, 90)
    q.encosta('cilindros_gas', 's', -8.8)
    q.encosta('armario_remedios', 'o', -9.4)
    q.encosta('armario_remedios', 'o', -8.3)
    m = q.encosta('bancada_lab', 'o', -5.6)
    o.sobre(m, 'prancheta', 0, 0)
    q.encosta('negatoscopio', 'l', -8.6, y=1.2)
    q.encosta('lixeira', 'l', -3.0)
    q.encosta('relogio_parede', 'n', -5.6, y=2.4)
    q.caixa_saque('farmacia', 'n', -12.6)
    q.saque(-6.0, -3.4, 'Pharmacy')

    q = s['preparo']
    for u in (-9.0, -6.9): q.encosta('bancada_pia', 'l', u)
    q.encosta('armario_vestiario', 's', -2.4)
    q.encosta('armario_remedios', 's', 2.0)
    q.encosta('civ_estante', 'o', -3.4)
    q.poe('banco_vestiario', 0, -7.0, 0)
    q.poe('carrinho_lab', 0.2, -4.2, 10)
    q.encosta('capela_exaustao', 'l', -3.6)
    q.saque(-1.4, -8.4, 'Pharmacy')

    q = s['bercario']
    for i in range(8): q.poe('civ_berco_hospital', 5.0 + (i % 4) * 1.15, -3.6 - (i // 4) * 1.7, 0, semente=i)
    q.encosta('poltrona', 'l', -8.0)
    q.encosta('comoda', 'o', -8.0)
    q.encosta('bancada_pia', 's', 7.4)
    q.poe('tapete_redondo', 7.4, -7.6)
    q.encosta('armario_remedios', 'l', -3.6)
    q.saque(5.4, -8.2, 'Bedroom')

    q = s['vestiario']
    for u in (-9.6, -8.6, -7.6): q.encosta('armario_vestiario', 'o', u)
    q.poe('banco_vestiario', 13.5, -8.4, 90)
    q.encosta('chuveiro_box', 's', 16.2)
    q.encosta('chuveiro_box', 's', 17.3)
    for u in (-3.0, -4.2): q.encosta('vaso_sanitario', 'l', u)
    for u in (-2.6, -3.6): q.encosta('pia_banheiro', 'o', u, y=0.43)
    q.saque(13.2, -5.4, 'Clothing')
    q.saque(15.8, -7.4, 'Bathroom')

    q = s['diretoria']
    m = escrivaninha(o, q, -10, -7.8, 180, ('telefone', 'pasta_papeis', 'luminaria_mesa'))
    q.encosta('estante_livros', 'o', -8.6)
    q.encosta('estante_livros', 'o', -7.3)
    q.encosta('sofa', 'l', -5.8)
    q.encosta('cofre_pequeno', 'o', -5.6)
    q.poe('tapete_grande', -10, -5.2)
    q.canto('planta_vaso', 'sl')
    q.encosta('arquivo_aco', 'l', -8.4)
    q.encosta('retrato', 'l', -5.8, y=1.4)
    q.encosta('bandeira_sala', 's', -13.0)
    q.saque(-11.8, -3.4, 'Office')

    q = s['plantao']
    for z in (-9.3, -7.1): q.encosta('beliche_aco', 'o', z)
    q.encosta('beliche_aco', 'l', -9.0)
    m = q.poe('mesa_pequena', -2.6, -4.2, 0)
    o.sobre(m, 'garrafa_termica', 0, 0)
    q.poe('cadeira_simples', -3.4, -4.2, 90)
    q.poe('cadeira_simples', -1.8, -4.2, -90)
    q.encosta('armario_vestiario', 'l', -5.8)
    q.encosta('geladeira', 'n', -4.8)
    q.encosta('sofa', 'o', -4.2)
    q.poe('civ_mala_viagem', -1.8, -8.2, 100, semente=1)
    saque_sala(q, 'Bedroom', 3)

    q = s['laboratorio']
    b1 = q.poe('bancada_lab', 4.4, -6.2, 0)
    b2 = q.poe('bancada_lab', 6.4, -6.2, 0)
    o.sobre(b1, 'microscopio', -0.5, 0)
    o.sobre(b1, 'centrifuga', 0.4, 0)
    o.sobre(b2, 'osciloscopio', 0.0, 0)
    q.encosta('capela_exaustao', 'o', -7.6)
    q.encosta('geladeira_lab', 'o', -3.0)
    q.encosta('bancada_pia', 's', 5.4)
    q.encosta('armario_remedios', 'l', -8.4)
    q.encosta('quadro_branco', 'l', -6.2, y=0.9)
    q.saque(7.8, -4.0, 'Pharmacy')

    q = s['prontuarios']
    for z in (-8.4, -5.6):
        for x in (12.0, 13.3, 14.6): q.poe('civ_estante', x, z, 0)
    for u in (10.0, 10.5, 11.0): q.encosta('arquivo_aco', 'n', u)
    escrivaninha(o, q, 16.6, -4.0, 0, visita=False)
    q.poe('civ_papeis_chao', 13.4, -7.0, 0)
    q.saque(10.6, -7.2, 'Office')
    q.saque(16.6, -8.4, 'Office')

    for n, lado, u, i in (('saguao', 'o', 8.0, 0), ('saguao', 's', 2.7, 2), ('consultorio', 'o', -6.6, 0), ('consultorio', 'l', -7.2, 1), ('pediatria', 'l', -6.6, 2), ('pediatria', 'o', -4.6, 0), ('raio_x', 'l', -6.6, 1), ('raio_x', 'n', -12.2, 2), ('corredor0', 's', 6.2, 0), ('corredor0', 'n', 1.6, 1), ('corredor0', 's', -4.6, 2), ('corredor1', 's', -2.2, 2), ('corredor1', 'n', -7.4, 0), ('corredor1', 'n', 5.8, 1), ('corredor2', 's', 1.7, 3), ('corredor2', 's', 11.6, 2), ('bercario', 'l', -5.6, 1), ('laboratorio', 'o', -5.4, 3), ('pronto_socorro', 'o', 7.6, 2), ('enfermaria', 's', -6.6, 1), ('refeitorio', 'o', -7.6, 3)): s[n].encosta('civ_cartaz', lado, u, y=1.35, semente=i)

    q = s['solario']
    for x, yaw in ((-14.6, 0), (-6.8, 0), (0.0, 0), (6.4, 0)): q.poe('banco_jardim', x, 4.0, yaw)
    for x in (-10.6, -3.4, 3.2, 11.6): q.encosta('civ_jardineira', 'n', x, folga=0.3)
    q.poe('cadeira_rodas', -4.6, 6.0, 20)
    q.poe('mesa_redonda', 2.6, 6.0)
    q.saque(-12.4, 6.6, 'General')

    q = s['cobertura']
    q.poe('caixas_militares', -11.6, -9.4, 0)
    q.saque(-9.4, -8.6, 'Pharmacy')

    for n, x, z, quem in (('refeitorio', 10.6, -3.4, 'convidado'), ('enfermaria', -9.4, 5.6, 'bicho'), ('plantao', -3.4, -6.0, 'convidado'), ('cobertura', 9.4, -7.6, 'convidado')): s[n].posto(x, z, 0, quem, 10)

    def pinta():
        with c.quadro():
            b = c.b
            y, x0, z0 = 11.922, 2.5, -4.7
            for r0, r1 in ((4.9, 5.25), (3.6, 3.75)):
                for i in range(40):
                    p = [(x0 + math.sin(math.tau * k / 40) * r, y, z0 + math.cos(math.tau * k / 40) * r) for k, r in ((i, r0), (i, r1), (i + 1, r1), (i + 1, r0))]
                    b.d.quad(*p, 'PlasterWhite')
            for a, q0, q1, e in ((-1.5, -0.95, -2.2, 2.2), (0.95, 1.5, -2.2, 2.2), (-0.95, 0.95, -0.28, 0.28)): b.d.quad((x0 + a, y, z0 + q1), (x0 + a, y, z0 + e), (x0 + q0, y, z0 + e), (x0 + q0, y, z0 + q1), 'PlasterWhite')
    o.depois.append(pinta)


def fachada_hospital(o, c):
    fora_em(c, neon('HOSPITAL SANTA AURORA', 14.0, 1.25, 'Flash', 'LightBladeGreen', 'PaintGreen'), 'n', -4, 8.12, 9.46, cor='LightBladeGreen', alcance=9, forca=0.7)
    fora_em(c, neon('EMERGÊNCIA', 6.0, 0.85, 'Flash', 'Flash', 'ClothRed'), 'n', 8.5, 3.6, 13.91, cor='LightBladeRed', alcance=6, forca=0.9)
    for u, w in ((-14.7, 2.9), (-9, 2.9), (0.8, 2.9)): fora_em(c, toldo(w, 1.0, 'PaintGreen'), 'n', u, 2.86, 9.46)
    pilastras(c, 's', -10.85, (-18.2, -13.7, -6.3, 0.2, 18.2), 0.55, 11.9, 0.34, 0.16, 'PlasterMint')
    pilastras(c, 'o', -18.45, (-10.6, -1.4, 1.85, 9.2), 0.55, 8.0, 0.34, 0.16, 'PlasterMint')
    pilastras(c, 'l', 18.45, (-10.6, -1.4, 1.85), 0.55, 11.9, 0.34, 0.16, 'PlasterMint')
    azulejos(c, 'n', 9.45, -18.3, 18.3, 0.9, 'AirlinerTeal', faixa=0.24, r=0.11)
    azulejos(c, 's', -10.85, -18.3, 18.3, 0.9, 'AirlinerTeal', faixa=0.24, r=0.11)
    azulejos(c, 'o', -18.45, -10.7, 9.3, 0.9, 'AirlinerTeal', faixa=0.24, r=0.11)
    azulejos(c, 'l', 18.45, -10.7, 9.3, 0.9, 'AirlinerTeal', faixa=0.24, r=0.11)
    for i, u in enumerate((-16.4, -13.0, -9.0, 0.8)): o.poe('civ_jardineira', u, 10.0, 0, semente=i)
    o.poe('civ_ambulancia', 10.62, 11.82, 90)
    o.poe('maca', 6.0, 11.0, 0)
    o.poe('cone', 5.4, 13.2, 0)
    o.ponto(None, 'saque', 'Pharmacy', 7.6, 0, 12.4, 0, 0.8)
    q = c.salas['cobertura']
    for x in (-11.8, -9.9): q.poe('com_caixa_dagua', x, 0.4, 0)

    def faz():
        with c.quadro():
            b = c.b
            with b.frame(15.95, 13.9, 9.46):
                for a, e, z in ((0.42, 1.3, 0.12), (1.3, 0.42, 0.15)):
                    b.k.tijolo(-a - 0.1, -e - 0.1, 0, a + 0.1, e + 0.1, z - 0.04, 'PlasterWhite', sem='t')
                    b.g.tijolo(-a, -e, z - 0.05, a, e, z, 'LightBladeGreen', sem='t')
                luz(b, 0, 0, 0.9, 'LightBladeGreen', 11, 2)
            for u in (-12.6, -4.6, 5.4): arandela(b, u, 3.3, 9.46 if u < 5 else 9.46)
            for u in (-7.6, 3.6, 12.2): condensador(b, u, 5.0 if u > 0 else 8.4, -10.86, 180)
            for x in (-17.6, 11.3, 18.0): tubulacao(b, ((x, 11.6, -10.98), (x, 0.4, -10.98)), 0.07, 'PlasterWhite')
            for x in (-5.8, -8.0): exaustor(b, x, 11.9, -9.6)
            for y in (15.8, 17.9): b.k.tijolo(14.2, y, 3.3, 17.7, y + 0.14, 7.7, 'PlasterWhite')
    o.depois.append(faz)
    o.vistas += [('chegada', (-9, 1.75, 30), (0, 6, 0), 20), ('emergencia', (15.5, 1.75, 24), (8, 2.6, 9), 20), ('heliponto', (-9, 13.6, -9), (8, 12, -2), 16), ('solario', (-16.5, 9.7, 8.2), (4, 9, 3), 16)]


def delegacia():
    o = Obra('delegacia', 'ILHA/', 'Delegacia de Porto Coqueiro')
    c = o.corpo('delegacia', 0, 0, fora=[(1.3, 'civ_azulejo'), (None, 'civ_celeste')], te=0.45, moderno=True, cor_soco='CastleStoneDark')
    a, d = 0.2, 4.1
    par = dict(parede='meia_azul', teto='White')
    recep = c.sala('recepcao', -10.5, 4.1, 2, 7.9, a, 3.4, piso='xadrez', **par)
    garagem = c.sala('garagem', 4.5, 10.5, -1.3, 7.9, a, 3.4, piso='concreto', parede='meia_azul', teto='White')
    vest = c.sala('vestiario', 4.5, 10.5, -4.95, -1.65, a, 3.4, piso='vinil', parede='meia_alta', teto='White')
    arsenal = c.sala('arsenal', 4.5, 10.5, -9.5, -5.3, a, 3.4, piso='concreto', parede='concreto', teto='Concrete')
    corredor = c.sala('corredor', -1.9, 0.5, -4.3, 1.65, a, 3.4, piso='xadrez', **par)
    esc0 = c.sala('escada0', 0.85, 4.1, -4.65, 1.65, a, 3.4, piso='vinil', **par)
    interr = c.sala('interrogatorio', -1.9, 4.1, -9.5, -5.0, a, 3.4, piso='concreto', parede='meia_menta', teto='White')
    celas = c.sala('carceragem', -10.5, -2.25, -9.5, 1.65, a, 3.4, piso='concreto', parede='meia_menta', teto='Concrete')
    sala = c.sala('policiais', -10.5, 4.1, 2, 7.9, d, 3.4, piso='tabua', cobre=1.4, **par)
    deleg = c.sala('delegado', 4.5, 10.5, 2, 7.9, d, 3.4, piso='tabua', cobre=1.4, **par)
    radio = c.sala('radio', 4.5, 10.5, -3.6, 1.65, d, 3.4, piso='vinil', **par)
    dorm = c.sala('alojamento', 4.5, 10.5, -9.5, -4, d, 3.4, piso='vinil', parede='meia_menta', teto='White')
    provas = c.sala('provas', -1.9, 4.1, -9.5, -5.0, d, 3.4, piso='vinil', **par)
    corr1 = c.sala('corredor1', -1.9, 0.5, -4.3, 1.65, d, 3.4, piso='tabua', **par)
    esc1 = c.sala('escada1', 0.85, 4.1, -4.65, 1.65, d, 3.4, piso='tabua', **par)
    terraco = c.sala('terraco', -10.95, -2.35, -9.95, 1.55, d, ceu=True, piso='lajota')
    sacada = c.sala('sacada', -3.2, 9.9, 8.35, 9.75, d, ceu=True, piso='lajota', laje=0.35)
    c.parapeito(terraco, 1.0, 0.28, cor='PlasterSky')
    c.soco(-10.5, 10.5, -9.5, 7.9)
    c.friso(-10.5, 10.5, 2, 7.9, 4.0, 0.22, 0.12, 'PlasterWhite')
    c.friso(-10.5, 10.5, 2, 7.9, 8.9, 0.3, 0.16, 'PlasterWhite')
    c.friso(-10.5, -2.8, -9.5, 1.65, 4.0, 0.22, 0.12, 'PlasterWhite')
    c.telhados.append(lambda: piramide(c.b, -10.95, 10.95, 1.55, 8.35, 8.92, 2.8, 'telha', 0.65, 14.5, 7, False))
    c.friso(-1.9, 10.5, -9.5, 1.65, 8.0, 0.3, 0.16, 'PlasterWhite')
    c.escada('escada0', 'escada1', 1.62, 0.02, 's', 1.5, 'U', escada_cor('PlasterSky', 'Concrete'), 'e', 'ferro')
    c.porta('recepcao', 'fora', 'n', -3.2, 2.2, 2.6)
    c.abre('recepcao', 'corredor', 's', -0.7, 1.9, 2.7)
    c.abre('recepcao', 'escada0', 's', 2.5, 2.4, 2.7)
    c.porta('corredor', 'interrogatorio', 's', -0.9, 1.4, 2.5, folha='ferro')
    c.porta('recepcao', 'carceragem', 's', -5, 1.6, 2.5, folha='ferro')
    c.abre('corredor', 'carceragem', 'o', -1.4, 1.6, 2.6, 'vao')
    c.janela('interrogatorio', 'o', -7.1, 2.8, 1.3, 1.0, 'janela_reta', para='carceragem')
    c.porta('carceragem', 'fora', 's', -4.6, 1.4, 2.5, folha='ferro')
    c.porta('recepcao', 'garagem', 'l', 3.4, 1.4)
    c.abre('garagem', 'fora', 'n', 7.5, 4.0, 2.9, 'vao')
    c.porta('garagem', 'vestiario', 's', 8.6, 1.4)
    c.porta('vestiario', 'arsenal', 's', 6.4, 1.3, 2.5, folha='ferro')
    c.abre('policiais', 'escada1', 's', 2.5, 2.4, 2.7)
    c.abre('policiais', 'corredor1', 's', -0.7, 1.9, 2.7)
    c.porta('policiais', 'delegado', 'l', 3.6, 1.4)
    c.porta('policiais', 'sacada', 'n', 0.2, 1.8, 2.6)
    c.porta('delegado', 'sacada', 'n', 7.5, 1.8, 2.6)
    c.porta('escada1', 'radio', 'l', 0.85, 1.3)
    c.porta('radio', 'alojamento', 's', 9.2, 1.3)
    c.porta('alojamento', 'provas', 'o', -7.6, 1.3)
    c.porta('corredor1', 'provas', 's', -0.9, 1.4)
    c.porta('corredor1', 'terraco', 'o', -1.4, 1.4)
    alta = dict(tipo='janela_arco', flecha=0.75)
    for u in (-8.8, -6.2, 1.6): c.janela('recepcao', 'n', u, 1.5, 1.9, 0.9, **alta)
    for u in (-8.8, -5.8, -2.6, 2.7): c.janela('policiais', 'n', u, 1.5, 1.9, 0.9, **alta)
    for q in ('recepcao', 'policiais'): c.janela(q, 'o', 5, 1.8, 1.9, 0.9, **alta)
    for q in ('garagem', 'delegado'): c.janela(q, 'l', 5, 1.8, 1.5, 1.2)
    for z in (-7.75, -4.1, -0.3): c.janela('carceragem', 'o', z, 1.0, 0.7, 2.4, 'grade')
    c.janela('interrogatorio', 's', 1.4, 1.4, 0.7, 2.3, 'grade')
    c.janela('arsenal', 's', 7.5, 1.4, 0.7, 2.4, 'grade')
    c.janela('vestiario', 'l', -3.3, 1.5, 0.9, 2.0)
    c.janela('radio', 'l', -1, 2.4, 1.5)
    c.janela('alojamento', 'l', -7.6, 2.0, 1.5)
    c.janela('alojamento', 's', 7.9, 2.0, 1.5)
    c.janela('provas', 's', 1.4, 2.0, 1.3, 1.1)
    mobilia_delegacia(o, c)
    fachada_delegacia(o, c)
    pinta_folhas(c, 'ClothNavy')
    aligeira(o)
    o.termina()


def mobilia_delegacia(o, c):
    s = c.salas
    for n, pts in dict(recepcao=((-7.4, 5), (-0.4, 5)), corredor=((-0.7, -1.4),), escada0=((2.5, 0.9),), garagem=((7.5, 1), (7.5, 5.6)), vestiario=((7.5, -3.3),), arsenal=((7.5, -7.4),), carceragem=((-4.8, -6.4), (-4.8, -0.8)), policiais=((-7.4, 5), (-0.4, 5)), escada1=((2.5, 0.9),), corredor1=((-0.7, -1.4),), delegado=((7.5, 5),), radio=((7.5, -1),), alojamento=((7.5, -6.8),), provas=((1.1, -7),)).items(): luzes(s[n], *pts)
    barras(c, ['recepcao', 'corredor', 'escada0', 'policiais', 'delegado', 'radio', 'provas', 'corredor1', 'escada1', 'garagem'], 'ClothNavy')
    barras(c, ['interrogatorio', 'carceragem', 'alojamento'])
    barras(c, ['vestiario'], 'AirlinerTeal', 2.1)
    placas(c, 'recepcao', ('s', -5, 'CARCERAGEM'), ('s', 2.5, 'ESCADA'), ('l', 3.4, 'GARAGEM'), cor='ClothNavy')
    placas(c, 'policiais', ('l', 3.6, 'DELEGADO'), ('s', -0.7, 'PROVAS'), cor='ClothNavy')
    placas(c, 'vestiario', ('s', 6.4, 'ARSENAL'), cor='ClothNavy')
    placas(c, 'corredor', ('s', -0.9, 'INTERROGATÓRIO'), cor='ClothNavy')
    for z in (-5.9, -2.2): c.solido(-10.5, -7.04, z - 0.1, z + 0.1, 0.2, 3.6, 'Concrete')
    c.solido(-7.2, -7.0, -9.5, 1.65, 2.81, 3.6, 'Concrete')

    q = s['recepcao']
    b = q.poe('civ_balcao', -7.2, 5.0, 90, semente=1)
    o.sobre(b, 'telefone', -0.7, -0.18)
    q.poe('cadeira_escritorio', -8.2, 5.0, 90)
    q.encosta('cadeiras_espera', 'n', 1.6)
    q.encosta('quadro_avisos', 's', -2.6, y=1.1)
    q.encosta('arquivo_aco', 's', -9.9)
    q.encosta('arquivo_aco', 's', -9.4)
    q.encosta('relogio_parede', 's', -7.4, y=2.4)
    q.canto('planta_vaso', 'no')
    q.encosta('civ_brasao_porto', 'l', 6.0, y=1.3)
    q.poe('bandeira_sala', 3.6, 4.9, 0, semente=1)
    q.poe('civ_papeis_chao', -4.0, 4.8, 0)
    saque_sala(q, 'Police', 3)

    q = s['garagem']
    o.ponto(q, 'veiculo', 'viatura', 7.5, q.y + 0.05, 3.6, 0)
    m = q.encosta('bancada_oficina', 'l', -0.1)
    q.encosta('civ_estante', 's', 5.4)
    q.encosta('tambor', 'o', 6.6, semente=1)
    q.encosta('extintor', 'o', 5.2, y=0.9)
    q.caixa_saque('ferramentas', 'l', 1.9)
    q.poe('cone', 10.0, 7.2)
    q.poe('cone', 5.0, 7.2)
    o.ponto(q, 'sala', 'Garage', 7.0, q.y, 0.15, 0, 3.6, 2, 2.2)

    q = s['vestiario']
    for u in (8.2, 9.1, 10.0): q.encosta('armario_vestiario', 's', u, semente=0)
    for u in (5.1, 6.0): q.encosta('armario_vestiario', 'n', u, semente=0)
    q.poe('banco_vestiario', 8.9, -3.2, 0)
    q.poe('civ_mala_viagem', 5.2, -3.6, 20)
    saque_sala(q, 'Police', 2)

    q = s['arsenal']
    q.encosta('arara_fuzis', 'o', -7.4)
    q.encosta('armario_armas', 'l', -8.4)
    q.encosta('civ_estante', 'n', 5.12)
    q.encosta('caixas_militares', 's', 5.4)
    m = q.poe('mesa_escritorio', 7.8, -7.2, 0)
    o.sobre(m, 'caixa_municao', -0.3, 0)
    o.sobre(m, 'prancheta', 0.3, 0)
    q.caixa_saque('arsenal', 's', 7.6)
    q.caixa_saque('policia', 'n', 9.3)
    saque_sala(q, 'Armory', 2)

    q = s['interrogatorio']
    m = q.poe('mesa_escritorio', 1.5, -7.1, 90)
    o.sobre(m, 'luminaria_mesa', -0.5, -0.1)
    o.sobre(m, 'fitas_rolo', 0.3, 0)
    q.poe('cadeira_simples', 2.3, -7.1, -90)
    q.poe('cadeira_simples', 0.7, -7.4, 90)
    q.poe('cadeira_simples', 0.7, -6.6, 90)
    q.encosta('arquivo_aco', 'l', -5.4)
    q.encosta('quadro_branco', 'l', -7.6, y=0.9)
    q.teto('lampada_gaiola', 1.5, -7.1, cor='Flash', alcance=14, forca=0.75)
    q.saque(3.2, -9.0, 'Office')

    q = s['carceragem']
    for z0 in (-9.48, -5.78, -2.08):
        q.poe('grade_cela', -7.1, z0 + 1.0, 90)
        q.poe('porta_cela_aberta', -7.1, z0 + 2.73, 90, livre=True)
    for i, (z, u) in enumerate(((-8.3, -6.4), (-4.7, -2.75), (-1.0, 1.2))):
        q.encosta('civ_catre_cela', 'o', z, semente=i)
        q.encosta('vaso_sanitario', 'o', u)
    q.saque(-8.4, -7.6, 'Police')
    q.saque(-8.2, -3.6, 'Clothing')
    m = q.poe('mesa_escritorio', -2.68, -4.2, -90)
    o.sobre(m, 'telefone', -0.4, 0)
    o.sobre(m, 'marmita', 0.3, 0)
    q.poe('cadeira_escritorio', -3.5, -4.2, 90)
    q.encosta('quadro_avisos', 'n', -3.3, y=1.1)
    q.encosta('lixeira', 'l', 0.6)
    saque_sala(q, 'Police', 2, 5)

    q = s['policiais']
    for i, x in enumerate((-8.7, -6.0, -3.3)): escrivaninha(o, q, x, 5.1, 0, (('telefone', 'maquina_escrever', 'porta_lapis'), ('caneca_mer', 'folhas_soltas', 'luminaria_mesa'), ('telefone', 'pasta_papeis', 'luminaria_mesa'))[i])
    for u in (-10.2, -9.7, -9.2): q.encosta('arquivo_aco', 's', u)
    q.encosta('civ_mapa_ilha', 's', -7.4, y=0.95)
    q.encosta('quadro_investigacao', 's', -3.6, y=1.0)
    q.poe('mesa_reuniao_civ', 1.3, 4.95, 0)
    for x in (0.2, 1.3, 2.4):
        q.poe('cadeira_simples', x, 5.95, 180)
        q.poe('cadeira_simples', x, 3.95, 0)
    q.encosta('ventilador_pe', 'n', -10.15)
    m = q.encosta('mesa_pequena', 'l', 7.0)
    o.sobre(m, 'maquina_cafe', 0, 0)
    q.encosta('bebedouro', 'l', 5.6)
    saque_sala(q, 'Police', 3)

    q = s['delegado']
    q.poe('mesa_policial', 8.3, 4.8, 90)
    q.poe('cadeira_escritorio', 9.1, 4.8, -90)
    for z in (4.3, 5.4): q.poe('cadeira_simples', 7.2, z, 90)
    for u in (5.3, 6.6): q.encosta('estante_livros', 's', u)
    q.encosta('cofre_pequeno', 's', 10.1)
    q.encosta('sofa', 'o', 6.0)
    q.poe('tapete_grande', 7.2, 4.9, 90)
    q.canto('planta_vaso', 'nl')
    q.poe('bandeira_sala', 5.0, 7.4, 0)
    q.caixa_saque('policia', 's', 8.6)
    q.saque(6.4, 7.0, 'Office')

    q = s['radio']
    q.encosta('console_controle', 'n', 7.6)
    q.poe('cadeira_escritorio', 7.6, 0.2, 0)
    for u in (4.95, 5.7): q.encosta('rack_servidor', 's', u)
    m = q.encosta('mesa_escritorio', 'l', -1.0)
    o.sobre(m, 'radio_mesa', 0, 0)
    q.poe('cadeira_escritorio', 9.2, -1.0, 90)
    q.encosta('civ_mapa_ilha', 'o', -1.6, y=0.95)
    q.encosta('registrador', 's', 6.8)
    q.saque(6.4, -1.8, 'Office')

    q = s['alojamento']
    q.encosta('beliche_aco', 's', 5.6)
    q.encosta('beliche_aco', 'n', 5.6, semente=1)
    q.encosta('armario_vestiario', 'n', 7.4)
    q.encosta('comoda', 's', 9.8)
    q.poe('banco_vestiario', 8.0, -6.4, 90)
    q.saque(6.6, -7.0, 'Bedroom')

    q = s['provas']
    for z in (-8.8, -7.5): q.encosta('civ_estante', 'o', z)
    q.encosta('civ_estante', 's', 3.4)
    q.encosta('civ_estante', 'n', 1.6)
    m = q.poe('mesa_escritorio', 1.6, -7.4, 0)
    o.sobre(m, 'folhas_soltas', -0.3, 0)
    o.sobre(m, 'luminaria_mesa', 0.5, -0.1)
    q.poe('caixote', 0.4, -8.9, 12)
    q.caixa_saque('policia', 'l', -6.0)
    q.saque(0.2, -6.2, 'Police')

    for n, lado, u, i in (('recepcao', 'o', 3.0, 1), ('recepcao', 's', -3.75, 3), ('carceragem', 'l', -5.2, 3), ('corredor', 'l', -1.6, 1), ('policiais', 's', -1.95, 1), ('garagem', 's', 7.2, 1), ('alojamento', 'o', -5.4, 1)): s[n].encosta('civ_cartaz', lado, u, y=1.35, semente=i)

    q = s['terraco']
    q.poe('mesa_redonda', -7.6, -1.8)
    for x, z, y in ((-8.6, -1.8, 90), (-6.6, -1.8, -90)): q.poe('cadeira_simples', x, z, y)
    q.poe('varal', -7.0, -7.4, 0)
    q.poe('caixote', -10.0, 0.6, 10)
    q.saque(-5.2, -5.0, 'General')
    o.poe('antena', 1.2, -7.2, 0, 8.0, livre=True)
    o.poe('com_caixa_dagua', 8.6, -7.6, 0, 8.0, livre=True)
    c.guardas.append(('ferro', [[(-3.1, 4.1, 8.4), (-3.1, 4.1, 9.65), (9.8, 4.1, 9.65), (9.8, 4.1, 8.4)]]))
    for x in (-2.8, 3.3, 9.5): c.solido(x - 0.1, x + 0.1, 8.35, 9.2, 3.3, 3.75, 'PlasterWhite', fora=True)
    for lado, u in (('n', -4.9), ('n', -1.5)):
        q = o.item(s['recepcao'], 'civ_luz_policia', u, 2.6, 8.36, 0, corpo=c, livre=True, cor='Electric', alcance=11, forca=0.3)


def fachada_delegacia(o, c):
    fora_em(c, neon('DELEGACIA DE POLÍCIA', 7.4, 0.85, 'Flash', 'Electric', 'ClothNavy'), 'n', 0.6, 4.15, 9.77, cor='Electric', alcance=6, forca=0.8)
    fora_em(c, letreiro('PORTO COQUEIRO', 3.0, 0.42, 'ClothNavy', 'EyeWhite', 'PlasterWhite'), 'n', 7.5, 3.22, 8.36)
    for u in (-8.8, -6.2): fora_em(c, toldo(2.1, 0.9, 'ClothNavy'), 'n', u, 3.0, 8.36)
    fora_em(c, 'civ_brasao_porto', 'n', 4.75, 5.4, 8.36)
    pilastras(c, 'n', 8.35, (-10.75, 10.75), 4.2, 8.55, 0.4)
    pilastras(c, 'n', 8.35, (-10.75, 10.75), 0.55, 3.7, 0.4)
    pilastras(c, 'o', -10.95, (1.75, 8.15), 0.55, 8.55, 0.4)
    pilastras(c, 'l', 10.95, (1.75, 8.15), 0.55, 8.55, 0.4)
    pilastras(c, 'l', 10.95, (-9.75, -5.15), 0.55, 7.7, 0.4)
    pilastras(c, 's', -9.95, (-2.1, 4.3, 10.75), 0.55, 3.8, 0.4)
    pilastras(c, 's', -9.95, (-10.75,), 0.55, 5.1, 0.4)
    pilastras(c, 's', -9.95, (-2.1, 4.3, 10.75), 4.0, 7.7, 0.4)
    venezianas(c, 'n', 8.355, (-8.8, -5.8, -2.6), 5.0, 1.2, cor='ClothNavy', w=0.44)
    venezianas(c, 'o', -10.955, (5.0,), 5.0, 1.0, meia=1.2, cor='ClothNavy', w=0.5)
    for l, b, a, e in (('n', 8.35, -10.8, 10.8), ('s', -9.95, -10.8, 10.8), ('o', -10.95, -9.8, 8.2), ('l', 10.95, -9.8, 8.2)): azulejos(c, l, b, a, e, 0.93, 'ClothNavy', faixa=0.24, r=0.11)

    def faz():
        with c.quadro():
            b = c.b
            b.k.tijolo(5.2, 3.1, 8.36, 9.8, 3.18, 8.62, 'SteelGrayDark')
            arandela(b, 4.75, 3.0, 8.36)
            arandela(b, -4.6, 3.1, -9.96, 180)
            condensador(b, 3.4, 5.2, -9.96, 180)
            condensador(b, 5.5, 5.2, -9.96, 180)
            tubulacao(b, ((-1.6, 7.6, -10.05), (-1.6, 0.4, -10.05)), 0.06, 'PlasterWhite')
    o.depois.append(faz)
    o.vistas += [('chegada', (-7, 1.75, 23), (0, 4.0, 4), 20), ('celas', (-3.0, 1.85, 1.0), (-9.0, 1.0, -6.0), 15), ('sacada', (12, 5.6, 14), (2, 4.6, 8), 20), ('terraco', (-3.2, 5.9, -9.0), (-9, 4.6, 1), 15)]


def coluna(b, x, y0, y1, z, r=0.3, cor='PlasterWhite'):
    h = y1 - y0
    b.k.tijolo(x - r * 1.5, y0, z - r * 1.5, x + r * 1.5, y0 + 0.22, z + r * 1.5, cor)
    b.k.torneia([(r * 1.35, 0.22), (r * 1.4, 0.3), (r * 1.12, 0.4), (r, 0.5), (r * 1.02, h * 0.35), (r * 0.84, h - 0.45), (r * 1.0, h - 0.4), (r * 0.88, h - 0.34), (r * 1.3, h - 0.18)], cor, 16, (x, y0, z))
    b.k.tijolo(x - r * 1.45, y1 - 0.18, z - r * 1.45, x + r * 1.45, y1, z + r * 1.45, cor)
    b.solido(x - r, y0, z - r, x + r, y1, z + r)


def prefeitura():
    o = Obra('prefeitura', 'ILHA/', 'Prefeitura de Porto Coqueiro')
    c = o.corpo('prefeitura', 0, 0, fora=[(2.3, 'civ_azulejo'), (None, 'civ_ocre')], te=0.45, moderno=True, cor_soco='CastleStone')
    a, d, t = 1.2, 5.9, 10.6
    no = dict(parede='meia_azulejo', teto='White')
    sob = dict(parede='meia_sobria', teto='White')
    ver = dict(parede='meia_lambri', teto='White')
    saguao = c.sala('saguao', -5.2, 5.2, -6.8, 6.6, a, 4.2, piso='xadrez', **no)
    fundos = c.sala('fundos', -5.2, 5.2, -11.2, -7.15, a, 4.2, piso='xadrez', **no)
    plen = c.sala('plenario', 5.6, 15.4, -5, 6.6, a, 8.9, piso='tabua', **ver)
    arq = c.sala('arquivo', 5.6, 15.4, -11.2, -5.35, a, 4.2, piso='tabua', **sob)
    prot = c.sala('protocolo', -9.8, -5.6, 0, 6.6, a, 4.2, piso='xadrez', **no)
    atend = c.sala('tributos', -15.4, -5.6, -11.2, -0.35, a, 4.2, piso='xadrez', **ver)
    gal = c.sala('galeria', -5.2, 5.2, -6.8, 1.4, d, 5.6, piso='tabua', cobre=1.6, **sob)
    gab = c.sala('gabinete', -5.2, 5.2, 1.8, 6.6, d, 5.6, piso='tabua', cobre=1.6, **ver)
    bib = c.sala('biblioteca', -5.2, 5.2, -11.2, -7.15, d, 5.6, piso='tabua', cobre=1.6, **ver)
    reun = c.sala('reuniao', 5.6, 15.4, -11.2, -5.35, d, 4.2, piso='tabua', **sob)
    ante = c.sala('antessala', -9.8, -5.6, 0, 6.6, d, 4.2, piso='tabua', **sob)
    secr = c.sala('secretaria', -15.4, -5.6, -11.2, -0.35, d, 4.2, piso='tabua', **sob)
    torre = [c.sala('torre%d' % i, -15.4, -10.2, 0, 6.6, y, h, piso=p, cobre=0.5, **sob) for i, (y, h, p) in enumerate(((a, 4.2, 'tabua'), (d, 4.2, 'tabua'), (t, 3.9, 'tabua'), (15.0, 4.1, 'tabua'), (19.6, 3.4, 'lajota')))]
    portico = c.sala('portico', -5.65, 5.65, 7.05, 9.8, a, ceu=True, piso='nobre')
    sacada = c.sala('sacada', -5.65, 5.65, 7.05, 9.8, d, ceu=True, piso='lajota', laje=0.55)
    telo = c.sala('terraco_o', -15.85, -5.65, -11.65, -0.45, t, ceu=True, piso='lajota')
    telp = c.sala('terraco_p', -9.75, -5.65, -0.45, 7.05, t, ceu=True, piso='lajota')
    pat = c.sala('patamar', -1.1, 1.5, -13.3, -11.65, a, ceu=True, piso='laje')
    for s in (telo, telp): c.parapeito(s, 1.0, 0.3, cor='PlasterWhite')
    c.guardas.append(('pedra', [[(-5.48, 5.9, 7.2), (-5.48, 5.9, 9.63), (5.48, 5.9, 9.63), (5.48, 5.9, 7.2)]]))
    c.parapeito(portico, 1.0, 0.24, cor='PlasterWhite', abre=[('n', 0, 6.9)])
    c.parapeito(pat, 1.0, 0.24, cor='PlasterWhite', abre=[('o', -12.35, 1.3)])
    for q in ((5.65, 15.85, 6.75, 7.05), (5.65, 15.85, -11.65, -11.35), (15.55, 15.85, -11.35, 6.75)): c.solido(*q, t, t + 1.0, 'PlasterWhite', fora=True)
    c.soco(-15.4, 15.4, -11.2, 6.6, -1.4, 1.2)
    for x0, x1, z0, z1, y, h in ((-15.4, 15.4, -11.2, 6.6, 5.75, 0.3), (-15.4, 15.4, -11.2, 6.6, 10.5, 0.4), (-15.4, -10.2, 0, 6.6, 15.0, 0.35), (-15.4, -10.2, 0, 6.6, 19.6, 0.4), (-15.4, -10.2, 0, 6.6, 23.5, 0.4)): c.friso(x0, x1, z0, z1, y, h, 0.16, 'PlasterWhite')
    c.telhado(-5.2, 5.2, -11.2, 6.6, 13.1, 3.0, 'z', 'telha', 0.6)
    c.telhados.append(lambda: piramide(c.b, 5.98, 15.52, -11.32, 6.72, 10.62, 2.3, 'telha', 0.0, 9.0, 5, False))
    c.telhados.append(lambda: piramide(c.b, -16.2, -9.4, -0.8, 7.4, 23.5, 4.4, 'telha', 0.3, 0.0, 7, True))
    c.escada('fora', 'portico', 0, 11.45, 's', 7.0, material='pedra', guarda='pedra')
    c.escada('fora', 'patamar', -2.75, -12.35, 'l', 1.4, material='pedra', guarda='ferro')
    c.escada('saguao', 'galeria', -2.5, -1.3, 's', 1.7, 'U', 'pedra', 'd', 'pedra')
    c.escada('saguao', 'galeria', 2.5, -1.3, 's', 1.7, 'U', 'pedra', 'e', 'pedra')
    for i in range(4): c.escada('torre%d' % i, 'torre%d' % (i + 1), -14.63, 1.3, 'n', 1.5, 'U', 'madeira', 'd', 'madeira')
    c.porta('saguao', 'fora', 'n', 0, 2.6, 3.2)
    for u in (-3.3, 3.3): c.porta('saguao', 'fora', 'n', u, 1.6, 3.0)
    c.abre('saguao', 'plenario', 'l', 3.4, 2.2, 3.2)
    c.abre('saguao', 'protocolo', 'o', 3.4, 2.2, 3.2)
    c.abre('saguao', 'fundos', 's', 0, 2.2, 3.0)
    c.porta('fundos', 'fora', 's', 0.2, 1.8, 2.8)
    c.porta('fundos', 'arquivo', 'l', -9.2, 1.4)
    c.abre('fundos', 'tributos', 'o', -9.2, 2.0, 2.9)
    c.porta('arquivo', 'plenario', 'n', 13.6, 1.4)
    c.abre('protocolo', 'tributos', 's', -7.7, 2.4, 3.0)
    c.porta('protocolo', 'torre0', 'o', 5.4, 1.4)
    c.abre('galeria', 'biblioteca', 's', 0, 1.9, 2.8)
    c.porta('galeria', 'gabinete', 'n', 0, 2.0, 2.8)
    c.porta('galeria', 'antessala', 'o', 0.72, 1.2)
    c.porta('antessala', 'gabinete', 'l', 4.6, 1.4)
    c.porta('antessala', 'secretaria', 's', -7.7, 1.6)
    c.porta('antessala', 'torre1', 'o', 5.4, 1.4)
    c.porta('biblioteca', 'reuniao', 'l', -9.2, 1.4)
    c.porta('biblioteca', 'secretaria', 'o', -9.2, 1.4)
    c.janela('reuniao', 'n', 10.5, 5.0, 2.0, 1.0, 'vazia', para='plenario')
    for u in (-3.6, 0, 3.6): c.porta('gabinete', 'sacada', 'n', u, 1.6, 2.9)
    c.porta('torre2', 'terraco_p', 'l', 5.4, 1.4)
    alta = dict(tipo='janela_arco', flecha=0.75)
    for u in (8, 10.5, 13): c.janela('plenario', 'n', u, 1.5, 2.6, 0.9, **alta)
    for u in (8, 10.5, 13): c.janela('plenario', 'n', u, 1.5, 2.4, 5.5, **alta)
    for u in (-3, 0.8, 4.6):
        c.janela('plenario', 'l', u, 1.5, 2.6, 0.9, **alta)
        c.janela('plenario', 'l', u, 1.5, 2.4, 5.5, **alta)
    for q, y in (('arquivo', 0), ('reuniao', 1)):
        for u in (8, 13): c.janela(q, 's', u, 1.5, 2.3, 0.9, **alta)
        c.janela(q, 'l', -8.3, 1.5, 2.3, 0.9, **alta)
    for u in (-3.2, 3.4): c.janela('fundos', 's', u, 1.5, 2.3, 0.9, **alta)
    for q in ('protocolo', 'antessala'): c.janela(q, 'n', -7.7, 1.5, 2.5, 0.9, **alta)
    for q in ('tributos', 'secretaria'):
        for u in (-9, -5.8, -2.6): c.janela(q, 'o', u, 1.5, 2.4, 0.9, **alta)
        for u in (-13, -8.2): c.janela(q, 's', u, 1.5, 2.4, 0.9, **alta)
    for u in (-3, 3.2): c.janela('biblioteca', 's', u, 1.5, 2.3, 0.9, **alta)
    for i in range(3): c.janela('torre%d' % i, 'n', -11.4, 1.3, 2.3, 0.9, **alta)
    for u in (-14.1, -11.5): c.janela('torre4', 'n', u, 1.7, 1.9, 0.95, 'vazia', coluna=False, flecha=0.8)
    for u in (1.6, 5.0):
        c.janela('torre4', 'l', u, 1.7, 1.9, 0.95, 'vazia', coluna=False, flecha=0.8)
        c.janela('torre4', 'o', u, 1.7, 1.9, 0.95, 'vazia', coluna=False, flecha=0.8)
    c.janela('torre4', 's', -11.5, 1.7, 1.9, 0.95, 'vazia', coluna=False, flecha=0.8)

    def fora():
        with c.quadro():
            for x in (-5.2, -4.1, -1.9, 1.9, 4.1, 5.2): coluna(bloco('colunas'), x, 1.2, 5.35, 9.5 if abs(x) > 3.6 else 9.35)
    o.depois.append(fora)
    mobilia_prefeitura(o, c)
    barras(c, [n for n in c.salas if not c.salas[n].ceu and c.salas[n].op['parede'] == 'meia_azulejo'], 'ClothNavy')
    barras(c, [n for n in c.salas if not c.salas[n].ceu and c.salas[n].op['parede'] in ('meia_lambri', 'meia_sobria')], 'WoodLight', 1.1, 'WoodDark')
    fachada_prefeitura(o, c)
    pinta_folhas(c, 'PaintGreen')
    aligeira(o)
    o.termina()


def mobilia_prefeitura(o, c):
    s = c.salas
    for n, pts in dict(fundos=((0, -9.2),), arquivo=((8, -8.3), (13, -8.3)), protocolo=((-7.7, 3.3),), tributos=((-13, -5.8), (-8.4, -5.8)), gabinete=((3, 4.2),), biblioteca=((0, -9.2),), reuniao=((10.5, -8.3),), antessala=((-7.7, 3.3),), secretaria=((-13, -5.8), (-8.4, -5.8))).items():
        for x, z in pts: s[n].teto('ventilador_teto' if n == 'x' else 'lustre_ferro' if n in ('gabinete', 'biblioteca', 'reuniao') else 'civ_luminaria', x, z, cor='Flash' if n not in ('gabinete', 'biblioteca', 'reuniao') else 'TorchGlow', alcance=14, forca=1.4)
    for n, x, z in (('saguao', 0, 1.8), ('galeria', 0, -2.4), ('plenario', 10.5, -0.6), ('plenario', 10.5, 3.6)): s[n].teto('lustre_nobre', x, z, cor='TorchGlow', alcance=18 if n == 'plenario' else 13, forca=4.2 if n == 'plenario' else 2.8)
    for i in range(5): s['torre%d' % i].teto('lampada_gaiola', -11.2, 2.0, cor='Flash', alcance=12, forca=0.9)

    q = s['saguao']
    q.poe('tapete_corredor', 0, 1.6)
    q.poe('tapete_corredor', 0, -3.4)
    for l in 'lo':
        q.encosta('banco', l, 1.1)
        q.encosta('planta_vaso', l, 5.4, semente=0)
    b = q.poe('civ_balcao', 2.6, 1.2, 0, semente=2)
    o.sobre(b, 'telefone', -0.7, -0.18)
    q.poe('civ_papeis_chao', -2.2, 3.2, 0)
    q.poe('civ_mala_viagem', 1.7, 4.4, 40)
    q.saque(-2.8, 1.0, 'Office')

    q = s['fundos']
    q.encosta('geladeira', 'n', 2.0)
    m = q.encosta('pia_inox', 'n', 3.6)
    m = q.encosta('mesa_pequena', 'n', -2.0)
    o.sobre(m, 'maquina_cafe', 0, 0)
    q.encosta('mesa_refeitorio', 's', -2.7)
    q.encosta('bebedouro', 'n', -3.0)
    q.encosta('quadro_avisos', 'n', -4.2, y=1.1)
    saque_sala(q, 'Kitchen', 2)

    q = s['plenario']
    c.solido(6.6, 13.0, -5, -2.4, 1.2, 1.5, 'WoodDark')
    q.poe('mesa_reuniao_civ', 9.2, -3.4, 0, 0.3)
    for x in (8.1, 9.2, 10.3): q.poe('cadeira_alta', x, -4.5, 0, 0.3)
    q.poe('pulpito', 12.0, -3.2, 0, 0.3)
    for x in (7.0, 11.4): q.poe('bandeira_sala', x, -4.6, 0, 0.3, semente=0 if x < 10 else 1)
    q.encosta('civ_brasao_porto', 's', 9.2, y=2.3)
    for z in (-0.4, 1.0, 2.4, 3.8, 5.2):
        for x in (9.4, 12.6): q.poe('banco_capela', x, z, 180)
    q.poe('civ_papeis_chao', 7.4, 0.2, 30)
    q.encosta('retrato', 'l', -1.1, y=1.2)
    q.encosta('retrato', 'l', 2.7, y=1.2)
    q.caixa_saque('mercado', 'l', -4.2)
    saque_sala(q, 'Office', 3)

    q = s['arquivo']
    for x in (8.0, 9.3, 10.6, 11.9):
        q.poe('civ_estante', x, -8.05, 0)
        q.poe('civ_estante', x, -8.5, 180)
    for u in (6.0, 6.5, 7.0, 7.5): q.encosta('arquivo_aco', 'n', u)
    for u in (9.4, 10.7): q.encosta('estante_livros', 'n', u)
    escrivaninha(o, q, 14.0, -9.4, 0, visita=False)
    q.poe('caixote', 6.2, -10.5, 8)
    q.poe('civ_papeis_chao', 12.8, -6.7, 0)
    saque_sala(q, 'Office', 3)

    q = s['protocolo']
    q.encosta('banco', 'o', 2.6)
    q.canto('planta_vaso', 'nl')
    q.encosta('quadro_avisos', 'o', 2.6, y=1.3)
    q.encosta('bebedouro', 'l', 0.8)
    q.poe('mesa_redonda', -7.7, 5.0)

    q = s['tributos']
    for z in (-2.2, -4.2, -6.2, -8.2):
        q.poe('civ_guiche', -10.9, z, 90)
        q.poe('cadeira_escritorio', -11.8, z, 90)
    for z in (-3.2, -6.6): q.poe('mesa_escritorio', -13.6, z, 90)
    for u in (-14.9, -14.4, -13.9): q.encosta('arquivo_aco', 'n', u)
    q.encosta('cofre_pequeno', 'n', -13.0)
    for z in (-3.4, -6.4): q.poe('cadeiras_espera', -7.6, z, -90, semente=2)
    q.encosta('relogio_parede', 'l', -4.4, y=2.6)
    q.poe('civ_papeis_chao', -9.2, -8.6, 0)
    q.caixa_saque('policia', 'o', -10.4)
    saque_sala(q, 'Office', 3)

    q = s['galeria']
    for x in (-3.4, 3.4): q.teto('luminaria_globo', x, 0.2, cor='TorchGlow', alcance=10, forca=2.2)
    q.encosta('cadeira_alta', 'l', 0.6)
    q.encosta('retrato', 'n', -2.4, y=1.3)
    q.encosta('retrato', 'n', 2.4, y=1.3)
    q.encosta('quadro_c', 'l', -3.8, y=1.6)
    q.encosta('quadro_c', 'o', -3.8, y=1.6)

    q = s['gabinete']
    q.teto('luminaria_globo', -2.6, 4.2, cor='TorchGlow', alcance=10, forca=2.2)
    q.poe('mesa_policial', 2.8, 3.9, 90)
    q.poe('cadeira_alta', 3.75, 3.9, -90)
    for z in (3.3, 4.5): q.poe('cadeira_alta', 1.6, z, 90)
    q.poe('tapete_grande', -1.6, 4.0, 90)
    q.encosta('cofre_grande', 's', 4.55)
    q.encosta('civ_brasao_porto', 's', 3.0, y=2.0)
    for u in (-3.0, -1.75): q.encosta('estante_livros', 's', u)
    q.poe('bandeira_sala', 4.7, 5.0, 0)
    q.poe('poltrona', -1.6, 4.6, 200)
    q.caixa_saque('policia', 's', -4.4)
    q.saque(-0.6, 3.2, 'Office')
    q.saque(0.2, 4.6, 'Living')

    q = s['biblioteca']
    for u in (-4.5, -3.2, -1.9, 1.9, 3.2, 4.5): q.encosta('estante_livros', 'n', u)
    m = q.poe('mesa_redonda', -2.6, -9.6)
    o.sobre(m, 'pilha_livros', 0, 0)
    for x, yaw in ((-3.5, 90), (-1.7, -90)): q.poe('cadeira', x, -9.6, yaw)
    q.poe('poltrona', 2.8, -10.2, 0)
    q.poe('globo', 1.6, -10.2)
    q.poe('tapete_redondo', 2.6, -9.0)
    q.saque(0.0, -10.4, 'Office')

    q = s['reuniao']
    q.poe('mesa_reuniao_civ', 10.5, -8.2, 0)
    for x in (9.4, 10.5, 11.6):
        q.poe('cadeira_alta', x, -7.1, 180)
        q.poe('cadeira_alta', x, -9.3, 0)
    q.encosta('estante_livros', 'n', 6.5)
    q.encosta('estante_livros', 's', 10.5)
    q.canto('planta_vaso', 'nl')
    q.poe('bandeira_sala', 6.2, -10.6, 0)
    saque_sala(q, 'Office', 2)

    q = s['antessala']
    q.encosta('sofa', 'o', 2.6)
    q.encosta('arquivo_aco', 's', -9.5)
    q.encosta('arquivo_aco', 's', -9.0)
    escrivaninha(o, q, -7.0, 2.6, 0, ('telefone', 'maquina_escrever', 'porta_lapis'), visita=False)
    q.encosta('quadro_c', 'o', 2.6, y=1.4)
    q.saque(-6.2, 4.0, 'Office')

    q = s['secretaria']
    for i, (x, z) in enumerate(((-12.6, -3.0), (-10.0, -3.0), (-12.6, -5.8), (-10.0, -5.8), (-12.6, -8.6), (-10.0, -8.6))): escrivaninha(o, q, x, z, 0, (('maquina_escrever', 'folhas_soltas'), ('telefone', 'calculadora'))[i % 2], visita=False)
    for u in (-14.9, -14.4, -13.9, -13.4): q.encosta('arquivo_aco', 'n', u)
    q.encosta('civ_estante', 'l', -4.4)
    q.encosta('civ_estante', 'l', -5.7)
    q.encosta('quadro_avisos', 'l', -2.4, y=1.1)
    q.poe('civ_papeis_chao', -7.8, -6.4, 0)
    saque_sala(q, 'Office', 3)

    s['torre0'].poe('caixote', -10.8, 0.8, 5)
    s['torre0'].poe('barril', -10.7, 3.2)
    s['torre1'].encosta('estante_livros', 'l', 2.0)
    s['torre1'].saque(-11.0, 4.0, 'General')
    s['torre2'].poe('caixote', -10.8, 1.0, 12)
    s['torre2'].poe('caixote', -10.8, 2.2, -6)
    q = s['torre3']
    q.poe('civ_maquina_relogio', -11.1, 3.4, -90)
    s['torre4'].poe('caixote', -10.8, 3.3, 5)
    s['torre4'].saque(-11.2, 5.4, 'Hunting')
    s['torre3'].saque(-10.9, 0.9, 'Tools')
    for n, x, z, quem in (('plenario', 7.2, 2.0, 'convidado'), ('tributos', -8.4, -9.4, 'convidado'), ('secretaria', -7.6, -8.0, 'bicho')): s[n].posto(x, z, 0, quem, 10)
    q = s['terraco_o']
    for x in (-14.0, -9.6): q.poe('canteiro', x, -10.8, 0)
    q.poe('banco_jardim', -11.8, -10.6, 0)
    q.poe('caixote', -6.8, -10.4, 8)
    q.saque(-12.0, -6.0, 'General')
    q = s['sacada']
    for x in (-4.9, 4.9): q.poe('planta_vaso', x, 9.0, 0, semente=0)
    y = 15.0 + 2.45
    for lado, x, z in (('n', -12.8, 7.05), ('s', -12.8, -0.45), ('l', -9.75, 3.3), ('o', -15.85, 3.3)):
        o.item(None, 'civ_mostrador_torre', x, y - 1.35, z, giros[lado], corpo=c, livre=True)

    def eixos():
        with c.quadro():
            k = c.b.d
            k.tube((-11.1, 17.0, 3.3), (-11.1, y, 3.3), 0.03, sides=6, color='SteelGrayLight')
            for a in ((-12.8, y, 6.6), (-12.8, y, 0.0), (-15.4, y, 3.3)): k.tube((-12.8, y, 3.3), a, 0.025, sides=6, color='SteelGrayLight')
            k.tube((-12.8, y, 3.3), (-10.2, y, 3.3), 0.025, sides=6, color='SteelGrayLight')
            k.box((-12.8, y, 3.3), (0.22, 0.22, 0.22), 'Brass', bevel=0.02)
            k.box((-11.1, y, 3.3), (0.16, 0.16, 0.16), 'Brass', bevel=0.02)
    o.depois.append(eixos)


def fachada_prefeitura(o, c):
    fora_em(c, letreiro('PREFEITURA MUNICIPAL', 7.4, 0.72, 'PlasterOchre', 'TimberRedDark', 'PlasterWhite'), 'n', 0, 9.28, 7.06)
    fora_em(c, 'civ_brasao_porto', 'n', 0, 11.35, 7.06)
    pilastras(c, 'n', 7.05, (6.35, 9.25, 11.75, 15.55), 1.25, 10.1)
    pilastras(c, 'n', 7.05, (-15.55, -10.05, -5.95), 1.25, 10.1)
    pilastras(c, 'n', 7.05, (-5.4, 5.4), 10.55, 12.9, 0.46)
    pilastras(c, 'n', 7.05, (-15.55, -10.05), 10.6, 14.6, 0.5)
    pilastras(c, 'n', 7.05, (-15.55, -10.05), 15.05, 19.15, 0.5)
    pilastras(c, 'o', -15.85, (-0.15, 6.75), 10.6, 14.6, 0.5)
    pilastras(c, 'o', -15.85, (-0.15, 6.75), 15.05, 19.15, 0.5)
    pilastras(c, 'l', -9.75, (-0.15, 6.75), 15.05, 19.15, 0.5)
    pilastras(c, 's', -0.45, (-15.55, -10.05), 15.05, 19.15, 0.5)
    pilastras(c, 'l', 15.85, (-11.35, -5.15, 6.75), 1.25, 10.1)
    pilastras(c, 'o', -15.85, (-11.35, -0.4, 6.75), 1.25, 10.1)
    pilastras(c, 's', -11.65, (-15.55, -10.6, -5.4, 5.4, 10.5, 15.55), 1.25, 10.1)
    for l, b, a, e in (('n', 7.05, -15.7, -5.8), ('n', 7.05, 5.8, 15.7), ('s', -11.65, -15.7, 15.7), ('o', -15.85, -11.5, 6.9), ('l', 15.85, -11.5, 6.9)): azulejos(c, l, b, a, e, 1.72, 'ClothBlue', faixa=0.36)

    def urna(b, x, z, y):
        with b.frame(x, y, z):
            b.k.tijolo(-0.22, 0, -0.22, 0.22, 0.24, 0.22, 'PlasterWhite')
            b.k.torneia([(0.13, 0.24), (0.07, 0.36), (0.2, 0.56), (0.25, 0.8), (0.15, 0.92), (0.19, 0.98), (0.05, 1.1), (0.06, 1.2), (0.01, 1.28)], 'PlasterWhite', 10, (0, 0, 0))

    def dentes(b, lado, borda, u0, u1, y):
        eixo, sinal = lados_ret[lado]
        n = round((u1 - u0) / 0.5)
        for i in range(n):
            u = u0 + (i + 0.5) * (u1 - u0) / n
            f = sorted((borda, borda + sinal * 0.13))
            b.d.tijolo(*((u - 0.1, y - 0.2, f[0], u + 0.1, y, f[1]) if eixo else (f[0], y - 0.2, u - 0.1, f[1], y, u + 0.1)), 'PlasterWhite', sem='t')

    def faz():
        with c.quadro():
            b = c.b
            for x, z in ((15.65, 6.85), (9.25, 6.9), (11.75, 6.9), (6.1, 6.85), (15.65, -11.45), (-15.65, -11.45), (-10.6, -11.5), (10.5, -11.5)): urna(b, x, z, 11.6)
            for q in (('n', 7.05, -15.8, 15.8, 10.1), ('l', 15.85, -11.6, 7, 10.1), ('o', -15.85, -11.6, 7, 10.1), ('n', 7.05, -15.8, -9.8, 19.2), ('l', -9.75, -0.4, 7, 19.2), ('o', -15.85, -0.4, 7, 19.2)): dentes(b, *q)
            for x in (-2.0, 2.0): arandela(b, x, 4.7, 7.06)
            arandela(b, 0.2, 4.4, -11.66, 180)
            arandela(b, -12.8, 14.3, 7.06)
            respiro(b, 0, 12.0, -11.66, 180, 1.8, 1.0)
            for x in (-5.9, 5.95): tubulacao(b, ((x, 10.0, -11.76), (x, 0.5, -11.76)), 0.06, 'PlasterOchre')
    o.depois.append(faz)
    for x in (-2.4, 2.4): c.salas['sacada'].poe('bandeira_sala', x, 9.2, 0, semente=0 if x < 0 else 1)
    o.vistas += [('chegada', (9, 1.75, 30), (-3, 8, 0), 20), ('saguao', (0, 2.9, 5.8), (0, 3.2, -6), 15), ('plenario', (14.6, 2.9, 6.0), (8.6, 3.2, -4), 15), ('mirante', (-11.0, 21.2, 0.7), (-14.6, 20.6, 7), 15), ('relogio', (-11.4, 16.6, 0.6), (-12.2, 16.6, 5), 15), ('terraco', (-6.2, 12.3, -10.8), (-14, 12.5, 2), 16)]


for nome in args():
    if nome in ('hospital', 'delegacia', 'prefeitura'): globals()[nome]()
