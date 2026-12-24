from ZM_ilha_pecas import *

lista = {
    'broca': (lambda k, g, a: broca(k, 0, 0, 0, 20, 1.6), 2.4), 'brocacima': (lambda k, g, a: broca(k, 0, 0, 0, 20, 1.6, True), 2.4), 'mesa': (lambda k, g, a: mesa_refeitorio(k, 0, 0, 0), 3.4), 'mesacaida': (lambda k, g, a: mesa_refeitorio(k, 0, 0, 0, caida=True), 3.4),
    'fogao': (lambda k, g, a: (fogao(k, 0, 0, 0), panela(k, -0.6, 0.95, 0.1), coifa(k, 0, 1.9, 0, 0, 1.8, 3.4)), 3.6), 'lavadora': (lambda k, g, a: (lavadora(k, g, -0.5, 0, 0, 0, True), lavadora(k, g, 0.5, 0, 0, 0, False, True), cesto(k, 1.4, 0, 0.2)), 2.6), 'gavetoes': (lambda k, g, a: gavetoes(k, 0, 0, 0, 0, 3, 3, (1, 1)), 4.4), 'inox': (lambda k, g, a: (mesa_inox(k, 0, 0, 0, 0, lencol=True), foco(k, g, 0, 0, 2.0, 3.2)), 3.4),
    'lama': (lambda k, g, a: tanque_lama(k, -2, 2, -1.6, 1.6, 0), 6), 'hastes': (lambda k, g, a: feixe_hastes(k, 0, 0, 0), 7), 'ponte': (lambda k, g, a: ponte_rolante(k, -4, 4, 0, 4, 2), 7), 'guincho': (lambda k, g, a: guincho(k, 0, 0, 0), 4.4), 'torno': (lambda k, g, a: torno_mecanico(k, 0, 0, 0), 3), 'bancada': (lambda k, g, a: (bancada(k, 0, 0, 0), painel_ferramentas(k, 0, 1.8, -0.4)), 3.2),
    'gerador': (lambda k, g, a: gerador_grande(k, g, 0, 0, 0, teto=4), 6), 'ventilador': (lambda k, g, a: ventilador(k, 0, 2.3, 0, 0), 5), 'bomba': (lambda k, g, a: bomba_gigante(k, 0, 0, 0), 6), 'eletrico': (lambda k, g, a: quadro_eletrico(k, g, 0, 0, 0), 3.4), 'trafo': (lambda k, g, a: transformador(k, g, 0, 0, 0), 3), 'compressor': (lambda k, g, a: compressor(k, 0, 0, 0), 3), 'caixas': (lambda k, g, a: estante_caixas(k, 0, 0, 0), 4),
    'corte': (lambda k, g, a: corte_geologico(k, 0, 1.3, 0), 4.6), 'mapa': (lambda k, g, a: mesa_mapa(k, 0, 0, 0), 3.2), 'escafandro': (lambda k, g, a: (escafandro(k, 0, 0, 0), capacete_mergulho(k, 0.8, 0.6, 0)), 2.6), 'bacia': (lambda k, g, a: bacia(k, a, 0, 0, 0), 5), 'sondacam': (lambda k, g, a: (sonda_camera(k, g, 0, 0, 0), monitor_nuvem(k, g, 1.4, 0.6, 0)), 2.8), 'carretel': (lambda k, g, a: carretel(k, 0, 0, 0), 3), 'longa': (lambda k, g, a: (mesa_longa(k, 0, 0, 0), vela(k, g, 0, 0.774, 0), prato(k, 0.6, 0.775, 0.2)), 5),
    'sofa': (lambda k, g, a: sofa_velho(k, 0, 0, 0), 2.8), 'sinuca': (lambda k, g, a: sinuca(k, 0, 0, 0), 3), 'cofre': (lambda k, g, a: (cofre_parede(k, -1, 0, 0), estante_livros(k, 0.5, 0, 0)), 3.4), 'radio': (lambda k, g, a: (radio_mesa(k, g, 0, 0, 0), relogio(k, 0.8, 0.4, 0, 0)), 1.6)}

if __name__ == '__main__':
    pede = args() or list(lista)
    for nome in pede:
        reset()
        f, d = lista[nome]
        k, g, a = Kit('malha;x'), Kit('brilho;x'), Kit('agua;x')
        f(k, g, a)
        t = sum(len(q.verts) - 2 for q in k.bm.faces)
        k.bake(34), g.bake(), a.bake()
        print(nome, t)
        c = Kit('chao')
        c.box((0, -0.06, 0), (14, 0.1, 14), 'Concrete')
        c.bake()
        for m in bpy.data.materials: m.use_backface_culling = True
        studio((0.55, 0.6, 0.65), 0.7, 2.6, (42, 30))
        alto = {'gerador': 1.4, 'bomba': 1.8, 'ventilador': 2.2, 'ponte': 3.4, 'fogao': 1.4, 'gavetoes': 1.2, 'caixas': 1.4, 'corte': 1.2, 'inox': 1.2, 'bancada': 1.1}.get(nome, 0.5)
        photo('v_' + nome, (d * 0.62, alto + d * 0.42, d * 0.86), (0, alto, 0), 34, (480, 360))
