from LUGAR_porto_comercio_kit import *
import OFICINA_acervo_cidade_civico, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_pesca, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_naval
import OFICINA_acervo_cidade_casa, OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_ordem, OFICINA_acervo_cidade_rua
import OFICINA_acervo_tundra_comercio
import OFICINA_acervo_tundra_estilo
from OFICINA_acervo_tundra_neve import neva, neve_em, lombada, monte_neve
from OFICINA_mapas import *
from OFICINA_corpo import giros

for modulo_ in list(sys.modules.values()):
    if getattr(modulo_, '__name__', '').startswith('OFICINA_acervo') and modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

te = 0.45
pecasTundra = {}


def lisa(nome, base, outro=None, moldura='WoodDark', de='reboco_creme'): estilos[nome] = dict(estilos[de], base=base, tons=(base, outro or base), raros=(base,), vao=base, moldura=moldura, tinta=0.0, relevo=0.0)


for dados_ in (('tc_creme', 'PlasterCream', 'PlasterOchre'), ('tc_vinho', 'CastleBanner'), ('tc_verde', 'PaintGreen'), ('tc_branco', 'PlasterWhite'), ('tc_petroleo', 'LabTeal'), ('tc_ocre', 'PlasterOchre'), ('tc_ceu', 'PlasterSky'), ('tc_menta', 'PlasterMint')): lisa(*dados_)
estilos['tc_madeira'] = dict(estilos['tabua'], base='WoodLight', tons=('WoodLight', 'PlankLight'), raros=('LogLight',), moldura='WoodDark', topo='WoodDark', vao='WoodDark', tinta=0.4, relevo=0.0)
estilos['tc_sauna'] = dict(estilos['tabua'], base='LogLight', tons=('LogLight', 'WoodLight'), raros=('LogLight',), moldura='WoodLight', topo='WoodLight', vao='WoodLight', tinta=0.4, relevo=0.0)
estilos['tc_pinho'] = dict(estilos['tabua'], base='PaintGreen', tons=('PaintGreen', 'PineMid'), raros=('PaintGreen',), moldura='PlasterCream', topo='WoodDark', vao='PaintGreen', fiada=0.3, tinta=0.4, relevo=0.15, alto=0.016)
estilos['tc_tijolo'] = dict(estilos['tijolo'], relevo=0.0, moldura='PlasterCream', vao='Brick')


def meia(nome, cima, baixo, alto=1.1): estilos[nome] = dict(estilos[cima], meia=(alto, baixo))


for nome_, cima_, baixo_ in (('tc_saguao', 'tc_creme', 'tc_madeira'), ('tc_quarto_verde', 'tc_menta', 'tc_madeira'), ('tc_quarto_azul', 'tc_ceu', 'tc_madeira'), ('tc_quarto_ocre', 'tc_ocre', 'tc_madeira'), ('tc_familia', 'tc_vinho', 'tc_madeira'), ('tc_cozinha', 'tc_creme', 'parede_azulejo'), ('tc_foyer', 'tc_creme', 'tc_petroleo'), ('tc_mercado', 'tc_creme', 'tc_verde')): meia(nome_, cima_, baixo_)
pisos.update({
    'tc_xadrez': dict(lado=(0.9, 0.9), xadrez=('EyeWhite', 'CastleRoofDark')),
    'tc_tabua': dict(lado=(2.4, 0.32), tons=('PlankLight', 'WoodLight', 'PlankDark', 'PlankLight'), chance=1.0),
    'tc_ripa': dict(lado=(2.6, 0.24), tons=('LogLight', 'WoodLight', 'LogLight'), chance=1.0),
    'tc_carpete': dict(lado=(3.0, 3.0), tons=('CastleBanner',), chance=0.0),
    'tc_pedra': dict(lado=(1.1, 0.9), tons=('StoneBlock', 'CastleStone', 'Concrete'), chance=0.9)})
cor_piso.update(tc_xadrez='EyeWhite', tc_tabua='PlankLight', tc_ripa='LogLight', tc_carpete='CastleBanner', tc_pedra='CastleStone')
borda_piso.update(tc_xadrez='CastleRoofDark', tc_tabua='WoodDark', tc_ripa='WoodLight', tc_carpete='AgedGoldDark', tc_pedra='CastleStoneDark')


def peca_tundra(f):
    pecasTundra[f.__name__] = f
    return f


def plano(b, pts, e, semente):
    a, c, d = (Vector(q) for q in pts[:3])
    if (c - a).cross(d - a).y < 0: pts = [pts[1], pts[0], pts[3], pts[2]]
    agua(b, *pts, e, seed=semente, detalhe=False)


def duas_aguas(c, xo, xi, xr, z0, z1, y, alto, e, fora=0.45, dentro=0.0, frente=0.55, fundo=0.55, semente=3):
    def faz(b):
        for i, (x, sobra) in enumerate(((xo, fora), (xi, dentro))):
            s = 1 if x > xr else -1
            queda = (alto - y) / abs(x - xr) * sobra
            plano(b, [(x + s * sobra, y - queda, z1 + frente), (x + s * sobra, y - queda, z0 - fundo), (xr, alto, z0 - fundo), (xr, alto, z1 + frente)], e, semente + i)
        with de_telhado(b): b.k.tube((xr, alto + 0.03, z0 - fundo - 0.05), (xr, alto + 0.03, z1 + frente + 0.05), 0.14, None, 6, estilos[e].get('cume', 'CastleRoofDark'))
    depois(c, faz)


def chapa_parede(b, pts, z, t, cor, sentido):
    area = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1]))
    pts = pts if area > 0 else pts[::-1]
    a, d = (z + t / 2, z - t / 2)
    b.k.pol([(u, v, a) for u, v in pts], cor), b.k.pol([(u, v, d) for u, v in pts[::-1]], cor)
    b.casco([(u, v, w) for u, v in pts for w in (a, d)])


def enxaimel(b, z, sentido, linhas, larg=0.18, cor='WoodDark'):
    with b.frame(0, 0, z, 0 if sentido > 0 else 180):
        for (x0, y0), (x1, y1) in linhas:
            if sentido < 0: x0, x1 = -x0, -x1
            b.k.viga((x0, y0, 0.0), (x1, y1, 0.0), larg, 0.12, cor, 0)


def luzes(s, pontos, nome='com_pendente', alcance=9, forca=1.9): lustra(s, pontos, nome, alcance=alcance, forca=forca)


def abajures(s, *lugares):
    for x, z in lugares: s.poe('abajur_pe', x, z, alcance=5, forca=0.9)


def mesa_posta(o, s, x, z, nome='com_mesa_restaurante', lugares='ft', cadeira='com_cadeira', semente=0, giro=0):
    q = s.poe(nome, x, z, giro, semente=semente)
    volta(s, q, lugares, cadeira, semente=semente)
    posta(o, q, [(n, u, v) for n, u, v in ((('prato', 0.0, 0.25), ('prato', 0.0, -0.25)) if nome == 'com_mesa_restaurante' else (('garrafas', 0.1, 0.0), ('caneca', -0.2, 0.12)))])
    return q


def retas(c):
    for q in c.aber:
        if q['tipo'] in ('janela', 'vazia'): q.setdefault('flecha', 0.0), q.setdefault('ornado', False)


def tudo_aceso(o):
    acende = o.janelas_da_noite
    o.janelas_da_noite = lambda: acende(1.0)


def pano_lateral(b, eixo, plano_, sai, a0, a1, y0, y1, cor='PlasterCream'):
    p, q = sorted((plano_, plano_ + sai))
    a0, a1 = sorted((a0, a1))
    if eixo == 'x': b.k.tijolo(p, y0, a0, q, y1, a1, cor)
    else: b.k.tijolo(a0, y0, p, a1, y1, q, cor)


def calha(b, x, z, yaw, y0, y1, cor='SteelGrayDark'):
    with b.frame(x, 0, z, yaw):
        b.d.tube((0, y0 + 0.16, 0.11), (0, y1, 0.11), 0.055, None, 7, cor)
        b.d.tube((0, y0 + 0.2, 0.11), (0, y0 + 0.06, 0.26), 0.055, None, 7, cor)
        n = max(1, round((y1 - y0) / 1.8))
        for i in range(n + 1): b.d.tijolo(-0.085, y0 + 0.35 + (y1 - y0 - 0.5) * i / n, 0, 0.085, y0 + 0.43 + (y1 - y0 - 0.5) * i / n, 0.17, cor)


def escada_de_ferro(b, x, z, yaw, y0, y1, cor='CharStrap'):
    with b.frame(x, 0, z, yaw):
        for s in (-1, 1): b.k.tijolo(s * 0.24 - 0.025, y0, 0.16, s * 0.24 + 0.025, y1 + 0.5, 0.2, cor)
        for i in range(round((y1 - y0) / 0.3)): b.d.tube((-0.24, y0 + 0.2 + i * 0.3, 0.18), (0.24, y0 + 0.2 + i * 0.3, 0.18), 0.014, None, 5, cor)
        for i in range(round((y1 - y0) / 2.0) + 1):
            y = min(y1 - 0.1, y0 + 0.4 + i * 2.0)
            for s in (-1, 1): b.d.tijolo(s * 0.24 - 0.025, y, 0, s * 0.24 + 0.025, y + 0.05, 0.18, cor)


estilos['tc_pinho'] = dict(estilos['tabua_verde'], quina_cor='PlasterCream', moldura='PlasterCream')
estilos['cine_fora'] = dict(estilos['tabua_azul'], base='LabTeal', tons=('LabTeal',), tabuas=('LabTeal', 'LabTeal', 'AirlinerTeal'), mata='LabTeal', quina_cor='PlasterCream', moldura='PlasterCream', vao='LabTeal')


def neve_no_pe(o, trechos, base=0.0):
    def faz():
        for i, (x0, z0, x1, z1) in enumerate(trechos):
            L, lado = math.hypot(x1 - x0, z1 - z0), abs(z1 - z0) > abs(x1 - x0)
            x, z = (x0 + x1) / 2, (z0 + z1) / 2
            if lado: x -= math.copysign(0.22, x)
            else: z -= math.copysign(0.22, z)
            partes = max(1, round(L / 3.2))
            for k in range(partes):
                d = (k + 0.5) / partes - 0.5
                monte_neve(bloco('neve_pe'), x + (x1 - x0) * d, base, z + (z1 - z0) * d, 0.46, 0.34 + 0.1 * ((i + k) % 3), i * 5 + k, L / partes / 0.92 * 1.12, 90 if lado else 0)
    o.depois.append(faz)
