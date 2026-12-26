from ABISMO_kit import *
from ABISMO_meridiano import *
from ABISMO_castelos_moveis import *
from MOVEIS_estudio import *
import ABISMO_vila_kit as VK
import ABISMO_ferro as FE

itens = {
    'mesa_longa': lambda b: mesa_longa(b, 0, 0, 0, 0, 3.2, toalha='CastleBanner', seed=3),
    'mesa_nua': lambda b: (mesa_longa(b, 0, 0, 0, 0, 2.4, 1.0, seed=5, escura=True), banco(b, 0, 0, 0.9, 0, 2.2)),
    'louca': lambda b: (caneco(b, -0.3, 0, 0), caneco(b, -0.12, 0, 0.05, 'AgedGold', taca=True), caneco(b, 0, 0, 0.2, tomba=90), prato(b, 0.12, 0, 0, seed=4), jarro(b, 0.42, 0, 0), castical(b, 0.72, 0, 0)),
    'cadeira': lambda b: cadeira(b, 0, 0, 0),
    'cadeira_alta': lambda b: cadeira(b, 0, 0, 0, almofada='CastleBanner', alta=True, bracos=True),
    'banqueta': lambda b: banqueta(b, 0, 0, 0),
    'trono': lambda b: trono(b, 0, 0, 0),
    'castical_alto': lambda b: castical(b, 0, 0, 0, 5, 1.0, True),
    'cama': lambda b: cama(b, 0, 0, 0, 0, 1.1),
    'cama_rica': lambda b: cama(b, 0, 0, 0, 0, 1.9, 'CastleBanner', True, True),
    'beliche_quartel': lambda b: beliche_quartel(b, 0, 0, 0),
    'barris': lambda b: (barril(b, -0.8, 0, 0, torneira=False), barril(b, 0, 0, 0, aberto=True), barril(b, 0.9, 0, 0, 0, deitado=True, torneira=True)),
    'pipas': lambda b: pipas(b, 0, 0, 0),
    'caixotes': lambda b: (caixote(b, -0.6, 0, 0), caixote(b, 0.6, 0, 0, 20, aberto=True, coisa='MushroomRed'), saco(b, 1.4, 0, 0), saco(b, 2.0, 0, 0.2, 30, deitado=True)),
    'baus': lambda b: (bau(b, -0.8, 0, 0), bau(b, 0.6, 0, 0, 0, 1.0, 70, True)),
    'suporte_armas': lambda b: suporte_armas(b, 0, 0, 0, seed=2, cheio=1.0),
    'escudos': lambda b: escudos_parede(b, 0, 1.0, 0),
    'armadura': lambda b: armadura(b, 0, 0, 0),
    'armadura_lanca': lambda b: armadura(b, 0, 0, 0, arma='alabarda', capa='CastleRoof'),
    'estante_livros': lambda b: estante_livros(b, 0, 0, 0, escada_=True),
    'livros': lambda b: (pilha_livros(b, -0.4, 0, 0, 4, 3, True), livro_aberto(b, 0.2, 0, 0), livro_aberto(b, 0.9, 0, 0, 0, 1.0, brilha=True)),
    'leitoril': lambda b: leitoril(b, 0, 0, 0),
    'escrivaninha': lambda b: escrivaninha(b, 0, 0, 0),
    'globo': lambda b: globo(b, 0, 0, 0),
    'armila': lambda b: armila(b, 0, 0, 0),
    'telescopio': lambda b: telescopio(b, 0, 0, 0, 20),
    'caldeirao': lambda b: caldeirao(b, 0, 0, 0),
    'prateleira': lambda b: (prateleira(b, -1.0, 1.0, 0), prateleira(b, 1.0, 1.0, 0, coisas='pocoes', seed=3)),
    'cozinha_forno': lambda b: cozinha_forno(b, 0, 0, 0),
    'carnes': lambda b: carnes(b, 0, 1.9, 0, n=6, seed=2),
    'altar_lume': lambda b: altar_lume(b, 0, 0, 0),
    'banco_capela': lambda b: banco_capela(b, 0, 0, 0),
    'sarcofago': lambda b: sarcofago(b, 0, 0, 0),
    'sarcofago_aberto': lambda b: sarcofago(b, 0, 0, 0, efigie=False, aberto=True),
    'ossos': lambda b: (nicho_ossos(b, 0, 0, 0), nicho_ossos(b, 1.9, 0, 0, corpo=False, seed=3), ossos(b, 0.6, 0, 1.0)),
    'estatua': lambda b: estatua(b, 0, 0, 0),
    'tapete': lambda b: tapete(b, -1.1, 1.1, -2, 2, 0),
    'tapecarias': lambda b: (tapecaria(b, -2.9, 2.9, 0), tapecaria(b, 0, 2.9, 0, tema='castelo'), tapecaria(b, 2.9, 2.9, 0, tema='descida')),
    'cortina': lambda b: (cortina(b, -1, 3, 0), cortina(b, 1, 3, 0, aberta=0.7)),
    'quadros': lambda b: (quadro(b, -1.2, 1.5, 0, seed=2), quadro(b, 0, 1.5, 0, seed=5), quadro(b, 1.2, 1.5, 0, tema='lago')),
    'espelho': lambda b: espelho(b, 0, 0, 0),
    'treino': lambda b: (boneco_treino(b, -1, 0, 0), alvo(b, 0.8, 0, 0)),
    'feno': lambda b: (feno(b, 0, 0, 0), feno(b, 1.9, 0, 0, fardo=False)),
    'carroca': lambda b: carroca(b, 0, 0, 0),
    'barraca_mercado': lambda b: barraca_mercado(b, 0, 0, 0),
    'bigorna': lambda b: bigorna(b, 0, 0, 0),
    'forja': lambda b: forja(b, 0, 0, 0),
    'grade_cela': lambda b: grade_cela(b, (-2, 0), (2, 0), 0, porta=2.0, aberta=60),
    'correntes_parede': lambda b: correntes_parede(b, 0, 2, 0),
    'manivela': lambda b: manivela(b, 0, 0, 0),
    'cama_palha': lambda b: cama_palha(b, 0, 0, 0),
    'refletor': lambda b: refletor(b, 0, 0, 0),
    'caixa_mer': lambda b: (caixa_mer(b, -0.7, 0, 0), caixa_mer(b, 0.7, 0, 0, aberta=True)),
    'mesa_campo': lambda b: mesa_campo(b, 0, 0, 0),
    'quadro_notas': lambda b: quadro_notas(b, 0, 0, 0),
    'fita_zebrada': lambda b: fita_zebrada(b, (-1.5, 0, 0), (1.5, 0, 0)),
    'placa_mer': lambda b: (placa_mer(b, 'ACESSO RESTRITO', 0, 1.5, 0), placa_mer(b, 'GERADOR', 0, 0.9, 0, 0, 1.0, 0.3, sub='NÃO DESLIGUE')),
    'sensor': lambda b: sensor(b, 0, 0, 0),
    'poste_cabo': lambda b: poste_cabo(b, 0, 0, 0),
    'jaula': lambda b: peca_jaula(),
    'mesa_redonda': lambda b: VK.mesa_redonda(b, 0, 0, 0),
    'placa_loja': lambda b: VK.placa_loja(b, 0, 2.2, 0, 0, 'caneca'),
    'banco_rua': lambda b: VK.banco_rua(b, 0, 0, 0),
    'poste_lume': lambda b: VK.poste_lume(b, 0, 0, 0),
    'barco': lambda b: VK.barco(b, 0, 0.3, 0),
    'peixes': lambda b: VK.peixes_varal(b, (-1, 0), (1, 0), 1.6),
    'varais': lambda b: (VK.bandeirolas(b, (-2.5, 2.4, 0), (2.5, 2.4, 0)), VK.varal_roupa(b, (-2.5, 1.7, 0.8), (2.5, 1.7, 0.8), 4)),
    'horta': lambda b: VK.horta(b, 0, 0, 3, 2),
    'cesto': lambda b: (VK.cesto(b, 0, 0, 0), VK.vela_solta(b, 0.6, 0, 0), VK.lenha(b, 1.6, 0, 0)),
    'oficios': lambda b: (VK.tear(b, -2.5, 0, 0), VK.roda_fiar(b, 0, 0, 0), VK.roda_oleiro(b, 2, 0, 0)),
    'alambique': lambda b: (VK.alambique(b, 0, 0, 0), VK.fole(b, 2.0, 0, 0), VK.rebolo(b, 3.4, 0, 0)),
    'lanternas': lambda b: (lanterna(b, -0.8, 2, 0), lanterna(b, 0, 2, 0, tipo='teto'), lanterna(b, 0.8, 0, 0, tipo='pe')),
    'tocha': lambda b: tocha(b, 0, 1.6, 0),
    'lustre': lambda b: lustre(b, 0, 3, 0),
    'lareira': lambda b: lareira(b, 0, 0, 0),
    'braseiro': lambda b: braseiro(b, 0, 0, 0),
    'poco': lambda b: poco(b, 0, 0, 0),
    'fonte': lambda b: fonte(b, 0, 0, 0),
    'estandartes': lambda b: (estandarte(b, -0.8, 3.2, 0), estandarte(b, 0.8, 3.2, 0, rasgado=0.6, ponta='reta')),
    'sino_torre': lambda b: sino(b, 0, 2.4, 0),
    'rack_cilindros': lambda b: FE.rack_cilindros(b, 0, 0),
    'tenda_militar': lambda b: FE.tenda_militar(b, 0, 0),
    'tanque_lume': lambda b: FE.tanque_lume(b, 0, 0),
    'guarita_mer': lambda b: FE.guarita_mer(b, 0, 0),
    'cancela': lambda b: FE.cancela(b, 0, 0),
    'oficina': lambda b: FE.oficina(b, 0, 0),
    'container_mer': lambda b: FE.container_mer(b, 0, 0, 0),
    'mesa_mapa_teto': lambda b: FE.mesa_mapa_teto(b, 0, 0, 0),
    'cabide_velas': lambda b: VK.cabide_velas(b, 0, 0, 0),
    'cartas_tina': lambda b: (VK.jogo_cartas(b, -1.2, 0, 0), VK.tina(b, 0, 0, 0), VK.vaso(b, 1.2, 0, 0), VK.gato(b, 2.0, 0, 0), VK.gato(b, 2.8, 0, 0, senta=True)),
    'canteiro': lambda b: VK.canteiro_fungo(b, 0, 0, 0),
    'barco_a': lambda b: peca_barco_a(),
    'bote_mer': lambda b: peca_barco_c(),
    'peca_sino': lambda b: peca_sino(),
    'peca_carga': lambda b: peca_carga(),
    'peca_contrapeso': lambda b: peca_contrapeso(1.5),
    'vaos': lambda b: muro(b, (-6, 0), (6, 0), 0, 5, 0.6, [(1.6, 1.3, 0, 2.4, 'arco'), (4.2, 1.0, 1.2, 3.2, 'vitral'), (6.4, 0.5, 1.2, 2.8, 'seteira'), (9.2, 2.6, 1.2, 4.0, 'rosacea')], fora='castelo', dentro='sala', fecha=(True, True)),
    'balanca': lambda b: VK.balanca(b, 0, 0, 0),
}


registro = []


def diz(*p):
    registro.append(' '.join(str(q) for q in p))


def material_neutro(cor=(0.2, 0.21, 0.22, 1)):
    m = bpy.data.materials.new('pisoneutro')
    m.use_nodes = True
    s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    s.inputs['Base Color'].default_value = cor
    s.inputs['Roughness'].default_value = 1
    return m


def mostra(nome, monta, pasta_='kit', tam=(1280, 960), vistas=((24, 14), (205, 10)), foto_=True, chao=True):
    comeca()
    b = bloco('t')
    ok = True
    try: monta(b)
    except Exception as erro:
        diz('QUEBROU', nome, repr(erro)[:300])
        return
    todos = [k for q in blocos.values() for k in q.kits.values()]
    achados = revista([k for k in todos if not k.name.startswith('previa')], chao)
    tri = sum(q.triangulos() for q in blocos.values())
    lo, hi = Vector((1e9,) * 3), Vector((-1e9,) * 3)
    for k in todos:
        for v in k.bm.verts:
            for i in range(3): lo[i], hi[i] = min(lo[i], v.co[i]), max(hi[i], v.co[i])
    t = hi - lo
    diz('%-18s tri %5d  %.2f x %.2f x %.2f %s' % (nome, tri, t.x, t.y, t.z, 'OK' if not achados else 'ACHADOS %d' % len(achados)))
    for a in achados[:7]: diz('      ', a)
    if not foto_: return
    poste(b.k, lo.x - 0.25, min(hi.z, lo.z + 0.1), min(0, lo.y))
    fecha('t', exporta=False)
    acende_materiais()
    chao_foto(min(0, lo.y) - 0.001)
    bpy.data.objects['chaofoto'].data.materials[0] = material_neutro()
    ambiente('estudio')
    centro, raio = (lo + hi) / 2, max(0.45, (hi - lo).length / 2)
    for i, (giro, alto) in enumerate(vistas):
        a, e = math.radians(giro), math.radians(alto)
        dist = raio * 2.75
        olho = centro + Vector((math.sin(a) * math.cos(e), math.sin(e), math.cos(a) * math.cos(e))) * dist
        foto('%s/%s_%d' % (pasta_, nome, i), olho, centro, 42, tam)


if __name__ == '__main__':
    a = args()
    pasta_ = a[0]
    so = [q for q in a[1:] if q not in ('semfoto',)]
    for nome, monta in itens.items():
        if so and not any(nome == q or (q.endswith('*') and nome.startswith(q[:-1])) for q in so): continue
        mostra(nome, monta, pasta_, foto_='semfoto' not in a)
    open(os.path.join(root, 'Logs', 'vitrine_%s.txt' % pasta_), 'w', encoding='utf8').write('\n'.join(registro))
