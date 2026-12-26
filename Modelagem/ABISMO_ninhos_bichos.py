import importlib
import ABISMO_ninhos as ninhos
from ABISMO_kit import *

conta = [0]


def poe(partes, x, y, z, yaw=0, escala=1.0):
    m = flip @ at(x, y, z, yaw, 0, 0, escala)
    conta[0] += 1
    for nome, pilha in partes:
        tipo = 'brilho' if nome.startswith('Brilho') else 'cristal' if nome.startswith('Cristal') else 'malha'
        me = bpy.data.meshes.new('bicho')
        me.from_pydata([m @ Vector(p) for p in pilha.points], [], [tuple(int(i) for i in f) for f in pilha.faces])
        cores = list(dict.fromkeys(pilha.colors))
        for c in cores: me.materials.append(swatch(c))
        ordem = {c: i for i, c in enumerate(cores)}
        for p, c in zip(me.polygons, pilha.colors): p.material_index = ordem[c]
        me.update()
        o = bpy.data.objects.new('%s;bicho%d%s' % (tipo, conta[0], nome), me)
        bpy.context.scene.collection.objects.link(o)


def bicho(nome): return importlib.import_module('BICHOS_%s_mov' % nome)


for quem in ('morcego_lume', 'cristalino', 'cogumelao', 'fungo_curandeiro', 'aranha_geodo'): bicho(quem)


def cena(qual):
    nome, fotos = getattr(ninhos, 'ninho_' + qual)()
    arvore = ninhos.arvore_de(bloco('lapa')) if qual == 'morcego' else ninhos.arvore_de(bloco('arco')) if qual == 'lume' else None
    fecha(nome, exporta=False)
    if qual in ('morcego', 'lume'):
        m = bicho('morcego_lume')
        for i, (x, z, yaw) in enumerate(((-3.4, 0.4, 160), (-1.0, -1.6, 200), (1.6, 0.6, 175), (3.4, -1.8, 150), (0.2, -3.4, 190)) if qual == 'morcego' else ((-2.6, -1.4, 170), (0.6, -0.8, 195), (3.0, -0.2, 160))):
            y = ninhos.teto_em(arvore, x, z)
            if y: poe(m.f.posed(m.dorme), x, y - 0.98, z, yaw)
        if qual == 'morcego': poe(m.f.posed(m.f.clips[0][4][3]), -0.8, 2.6, 4.6, 20)
        else:
            c = bicho('fungo_curandeiro')
            poe(c.f.posed(c.parado(0.2)), 4.4, 0, 4.4, 40)
    if qual == 'cristal':
        c = bicho('cristalino')
        poe(c.f.posed(c.parado(0.1)), 3.0, 0, 5.2, 20)
        poe(c.f.posed(c.parado(0.5)), -2.6, 0, 3.0, -30)
    if qual == 'cogumelo':
        c = bicho('cogumelao')
        poe(c.f.posed(c.quieto), -3.6, 0, 8.7, 12)
        poe(c.f.posed(c.quieto), 9.2, 0, 1.4, 80)
        poe(c.f.posed(c.parado(0.2)), 0.2, 0, -5.4, 0)
        k = bicho('fungo_curandeiro')
        poe(k.f.posed(k.parado(0.4)), 2.6, 0, -4.4, -10)
    if qual == 'teia':
        a = bicho('aranha_geodo')
        poe(a.f.posed(a.parado(0.2)), 1.6, 0, 2.4, 10)
    acende_materiais()
    chao_foto(-0.012)
    ambiente('caverna')
    for i, (olho, alvo, lente) in enumerate(fotos): foto('com_bichos/%s%d' % (qual, i), olho, alvo, lente)


if __name__ == '__main__':
    for q in [a for a in sys.argv if a in ('morcego', 'cristal', 'cogumelo', 'teia', 'lume')] or ('morcego', 'cristal', 'cogumelo', 'teia', 'lume'): cena(q)
