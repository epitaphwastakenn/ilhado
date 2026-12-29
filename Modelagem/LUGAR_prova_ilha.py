from OFICINA import *
from OFICINA_mapas import *

lugares = {
    'aeroporto': dict(r=93, portoes=((0, 86, 0, 8), (86, -20, 90, 6)), pista=(0, -40, 90, 168, 18), posto=6, veiculos=('f16', 'helicoptero', 'caminhao', 'carro'), caixas=('militar', 'mercado', 'roupas')),
    'base_naval': dict(r=76, mar=(42, 90, 7), portoes=((0, 70, 0, 8),), posto=10, veiculos=('apc', 'heli_militar', 'caminhao'), caixas=('militar', 'militar', 'arsenal'), seco=True),
    'quartel_norte': dict(r=46, portoes=((0, 41, 0, 6),), posto=6, veiculos=('heli_carga', 'carro'), caixas=('militar', 'militar')),
    'vila_pescadores': dict(r=53, mar=(20, 60, 5), portoes=((0, 48, 0, 6), (46, 14, 90, 5)), posto=3, veiculos=('carro',), caixas=('mercado',)),
    'santa_luzia': dict(r=56, morro=(52, 11, 0), portoes=((0, -51, 180, 6),), posto=3, veiculos=('carro',), caixas=('farmacia',), ronda=True),
    'balneario': dict(r=58, mar=(30, 60, 5), portoes=((0, 53, 0, 6),), posto=3, veiculos=('carro',), caixas=('roupas',), tanque=True),
    'fazenda_palmeiral': dict(r=48, portoes=((0, 43, 0, 5),), posto=2, veiculos=('trator', 'colheitadeira'), caixas=('ferramentas',)),
    'sitio_boa_vista': dict(r=42, portoes=((0, 37, 0, 5),), posto=2, veiculos=('trator',), caixas=('ferramentas',)),
    'fazenda_morro': dict(r=44, morro=(40, 8, 0), portoes=((0, -39, 180, 5),), posto=2, veiculos=('trator',), caixas=('ferramentas',)),
    'serraria': dict(r=32, portoes=((0, 27, 0, 5),), posto=2, veiculos=('caminhao',), caixas=('ferramentas',)),
    'torre_vigia_ilha': dict(r=18, portoes=((0, 14, 0, 4),), posto=1),
    'drive_in': dict(r=34, portoes=((0, 29, 0, 6),), posto=2, veiculos=('carro',), caixas=('mercado',)),
    'posto_mare_alta': dict(r=24, portoes=((0, 19, 0, 10),), veiculos=('carro',), bomba=True),
    'posto_estrada': dict(r=24, portoes=((0, 19, 0, 10),), veiculos=('carro',), bomba=True),
    'posto_ze': dict(r=26, portoes=((0, 21, 0, 6),), vendedor=True),
    'farol_ilha': dict(r=28, portoes=((0, 23, 0, 4),), posto=1, farol=True),
    **{'pesqueiro_' + q: dict(r=20, mar=(10, 14, 3), portoes=((0, 16, 0, 4),), caixas=('ferramentas',)) for q in 'abc'},
    **{'ninho_' + q: dict(r=18, bichos=6) for q in 'abcde'},
    **{'abrigo_' + q: dict(r=16, portoes=((0, 12, 0, 4),)) for q in 'abcd'},
    **{'cabana_' + q: dict(r=12, portoes=((0, 8, 0, 4),)) for q in 'abcdef'},
}


def monta(nome, d):
    o = Obra(nome, 'PROVA/', nome)
    r = d['r']
    if 'mar' in d:
        beira, largura, calado = d['mar']
        o.agua = -2.2
        o.chao = lambda x, z: 0.0 if z > -beira + 3 else -2.2 - calado
        mar(o, beira, largura, calado)
        sitio(o, 'nivelado')
    elif 'morro' in d: sitio(o, 'acompanha', *(d['morro'][0], 20, d['morro'][1], d['morro'][2]))
    else: sitio(o, 'nivelado')
    k = min(5.0, r * 0.3)
    c = o.corpo('casa', 0, 0, 0, fora='reboco_creme', te=0.4)
    s = c.sala('sala', -k, k, -k * 0.8, k * 0.8, 0.2, 3.2, piso='tabua', parede='reboco_creme')
    c.soco(-k, k, -k * 0.8, k * 0.8)
    c.porta('sala', 'fora', 'n', 0, 1.3, 2.5)
    c.janela('sala', 's', 0, 1.6, 1.5)
    c.telhado(-k, k, -k * 0.8, k * 0.8, 3.9, 2.2, 'x', 'telha', 0.5)
    s.teto('lanterna_teto', 0, 0)
    marco = o.corpo('marco', 0, 0, 0, fora='concreto', te=0.4, alto=True)
    for a in range(0, 360, 30):
        x, z = math.sin(math.radians(a)) * (r - 0.6), math.cos(math.radians(a)) * (r - 0.6)
        y = o.terreno(x, z)
        if y > -9: marco.solido(x - 0.4, x + 0.4, z - 0.4, z + 0.4, y - 1, y + 1.4, 'Hazard', fora=True)
    if 'mar' in d: marco.solido(-largura / 2, largura / 2, -beira - 3, -beira + 9, -calado - 3, 0.1, 'Concrete', fora=True)
    for i, (x, z, yaw, w) in enumerate(d.get('portoes', ())): portao(o, x, z, yaw, w, 'principal' if i == 0 else 'lado')
    for i in range(d.get('posto', 0)): o.posto(math.sin(i * 2.4) * r * 0.45, abs(math.cos(i * 2.4)) * r * 0.45 + 6, 0, 'guarda')
    for i in range(d.get('bichos', 0)): o.posto(math.sin(i * 2.4) * r * 0.6, math.cos(i * 2.4) * r * 0.6, 0, 'bicho')
    for i, t in enumerate(d.get('veiculos', ())): veiculo(o, t, -r * 0.55 + i * 14, r * 0.62, 0, o.terreno(-r * 0.55 + i * 14, r * 0.62) + 0.1)
    for i, t in enumerate(d.get('caixas', ())): s.caixa_saque(t, ('o', 's', 'l')[i], -1.5 if i != 1 else 2.6)
    if 'pista' in d: pista(o, *d['pista'])
    if d.get('ronda'): ronda(o, *[(x, o.terreno(x, z), z) for x, z in ((0, -44), (8, -34), (0, -24), (10, -14), (14, 0), (6, 12))])
    if d.get('bomba'): bomba(o, 8, 1, 8)
    if d.get('vendedor'): o.ponto(None, 'vendedor', 'ze', 0, 0.2, -1.5, 0)
    if d.get('farol'): farol(o, 0, 9, 0)
    if d.get('tanque'): o.depois.append(lambda: tanque_prova())
    if d.get('seco'): o.ponto(None, 'seco', 'sala', 20, -5, -20, 0, 10, 6, 8)
    o.termina()


def tanque_prova():
    b = bloco('piscina')
    b.a.quad((14, 0.35, 14), (14, 0.35, 24), (24, 0.35, 24), (24, 0.35, 14), 'WaterShallow')
    tanque(b, 19, 0.35, 19, 5, 5, 1.2, redondo=False)


for nome in args():
    if nome == 'tudo': [monta(n, d) for n, d in lugares.items()]
    elif nome in lugares: monta(nome, lugares[nome])
