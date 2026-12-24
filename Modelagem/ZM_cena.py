from ZM_molde import *
from ZM_props import *


def monta(nome, desenha, vistas, luzes=()):
    reset()
    kits = [Kit('malha;x'), Kit('brilho;x'), Kit('vidro;x'), Kit('cristal;x')]
    usar(*kits)
    Kit.solids.clear()
    Kit.pecas.clear()
    desenha(*kits)
    tri = sum(len(f.verts) - 2 for q in kits for f in q.bm.faces)
    for q in kits: q.bake(34 if q.name[0] in 'mc' else None)
    for m in bpy.data.materials: m.use_backface_culling = True
    for o in bpy.data.objects:
        for m in (o.data.materials if o.type == 'MESH' else ()):
            s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
            if o.name.startswith('brilho'):
                s.inputs['Emission Color'].default_value = s.inputs['Base Color'].default_value
                s.inputs['Emission Strength'].default_value = 2.2
            if o.name.startswith('vidro'):
                s.inputs['Alpha'].default_value = 0.14
                m.surface_render_method = 'BLENDED'
    studio((0.5, 0.55, 0.6), 0.55, 2.0, (48, 28))
    for p in luzes:
        data = bpy.data.lights.new('p', 'POINT')
        data.energy, data.shadow_soft_size = 90, 0.3
        o = bpy.data.objects.new('p', data)
        o.location = flip @ Vector(p)
        bpy.context.scene.collection.objects.link(o)
    print('CENA', nome, 'triangulos', tri, 'pecas', len(Kit.pecas), 'solidos', len(Kit.solids))
    for i, (olho, alvo_, lente) in enumerate(vistas): photo('cenas/%s_%d' % (nome, i), olho, alvo_, lente, (960, 600))


def chao(k, x0, x1, z0, z1, h=3.0, cor='FloorTile', parede='PlasterCream', barra='LabTeal'):
    k.box(((x0 + x1) / 2, -0.1, (z0 + z1) / 2), (x1 - x0, 0.2, z1 - z0), cor)
    for c, s in ((((x0 + x1) / 2, h / 2, z0 - 0.1), (x1 - x0, h, 0.2)), ((x0 - 0.1, h / 2, (z0 + z1) / 2), (0.2, h, z1 - z0))):
        k.box((c[0], 0.6, c[2]), (s[0], 1.2, s[2]), barra)
        k.box((c[0], (h + 1.2) / 2, c[2]), (s[0], h - 1.2, s[2]), parede)


def ossos(k, g, v, c):
    chao(k, -4, 4, -2, 4)
    cadeira(-3, 0, -0.6, 20)
    esqueleto(-3, 0, -0.6, 20, 5, pose='sentado', roupa='jaleco', assento=0.45)
    f = mesa_escritorio(-1, 0, -1.0, 180, 3, itens=('papel', 'telefone', 'computador'))
    computador_antigo(*f.ponto('computador'), 180, ligado=True)
    f = mesa_escritorio(1.2, 0, 0.6, 180, 3, itens=('livre', 'papel'))
    cadeira(1.2, 0, -0.12, 0, 1, cor='WoodLight', tipo='ripa')
    esqueleto(1.2, 0, -0.12, 0, 6, pose='mesa', roupa='jaleco', assento=0.47)
    f = cama_hospital(3, 0, -0.8, 0, reclina=0)
    f = cama_ferro(-2.6, 0, 2.2, 0, 2, manta=None)
    esqueleto(-2.6, 0.535, 2.2, 0, 2)
    encosta(esqueleto, -4, 0, 0.6, 90, 7, pose='encostado', roupa='guarda')
    encosta(armario_metal, 0.6, 0, -2, 0, 3, n=3)
    esqueleto(1.0, 0, 2.6, 60, 9, pose='bracos', roupa='operario')


def tecnica(k, g, v, c):
    chao(k, -5, 5, -3, 5, 3.4, 'Concrete', 'PlasterWhite', 'JumpOrange')
    encosta(servidor, -3, 0, -3, 0, 4, n=4, portas='--v-')
    encosta(painel_controle, 0.2, 0, -3, 0, 2, ligado=True)
    tanque_especime(3.2, 0, -1.8, 0, 1)
    estante_amostras(-4.7, 0, 0.6, 90, 2, acesas=3)
    f = mesa_lab(0.5, 0, 0.6, 180, 3, estante=False)
    cadeira_giratoria(0.4, 0, -0.5, 30, 1)
    esqueleto(2.2, 0, 1.8, 70, 3, roupa='jaleco')
    crescimento(4, 0, 1.2, 0, 2, r=1.3)
    placa(-1.6, 2.6, -3, 0, texto='SALA DE CONTROLE', cor='ClothNavy')
    placa(0, 3.4, 1.4, 0, texto='LABORATÓRIOS', seta='esq', montagem='teto', luminosa=True, cor='PaintGreen')
    tubulacao([(-5, 3.0, -2.7), (3.9, 3.0, -2.7), (3.9, 0.0, -2.7)], raio=0.09, valvulas=(0,), teto=3.4, cor='HullRed')
    duto_ar([(-5, 2.9, -1.4), (2, 2.9, -1.4), (2, 2.9, 5)], teto=3.4, grelhas=(0,))
    entulho_teto(-3.2, 0, 3.0, 20, 1, r=1.1, h=0.55)
    lampada_teto(-1.5, 3.4, 0.6, 0, haste=0.4)
    lampada_teto(-3.2, 3.4, 2.4, 40, 2, haste=0.5, caida=True, acesa=False)


def patio(k, g, v, c):
    chao(k, -9, 9, -7, 9, 0.02, 'Gravel', 'Gravel', 'Gravel')
    helicoptero_caido(-1, 0, 0.5, 35, 1)
    container(-6.4, 0, -4.4, 80, 1, comp=6, texto='MARULHO')
    torre_luz(5, 0, -4, 0, giro=-20)
    gerador(6.8, 0, -3.2, -20, 1)
    barreira_concreto(5.4, 0, 3.4, 25)
    sacos_areia([(1.5, 0, 5.2), (3.8, 0, 5.6), (5, 0, 7)])
    carro_queimado(-6.6, 0, 4.2, 140, 1)
    barril(3.6, 0, -1.2, 0, 1)
    barril(4.3, 0, -0.8, 40, 2, deitado=True, cor='HullRed', simbolo='fogo')
    caixote(-3.2, 0, -5.4, 10, texto='PEÇAS')
    empilhadeira(1.6, 0, -4.8, -60)
    mala(2.6, 0, 3.6, 30)
    cone(3.9, 0, 2.6, 0)
    cone(4.5, 0, 1.7, 0, caido=True)
    esqueleto(1.6, 0, 2.6, -40, 8, roupa='soldado')


def perto(k, g, v, c):
    chao(k, -12, 12, -2, 4, 3.0, 'FloorTile', 'PlasterCream', 'LabTeal')
    encosta(esqueleto, -10, 0, -2, 0, 4, pose='encostado', roupa='jaleco')
    encosta(esqueleto, -8, 0, -2, 0, 7, pose='encostado')
    encosta(armario_metal, -5.5, 0, -2, 0, 9, n=3, portas='aea', cor='ClothOlive')
    encosta(servidor, -2.5, 0, -2, 0, 5, n=2)
    encosta(painel_controle, 0.5, 0, -2, 0, 3, ligado=True, w=1.8, modulos=('luzes', 'medidores', 'registro'))
    encosta(cama_hospital, 3.4, 0, -2, 0, 2)
    encosta(mesa_escritorio, 6, 0, -2, 0, 5, itens=('telefone', 'papel', 'luminaria', 'livro'))
    encosta(pia, 8.4, 0, -2, 0, 1, quebrado=True)
    encosta(vaso, 9.6, 0, -2, 0, 1)
    encosta(cabide_parede, 11, 0, -2, 0, 1, n=3, altura=1.8)
    maca(-10, 0, 2.4, 90, 1)
    esqueleto(-10, 0.83, 2.4, 90, 3, roupa='guarda')


cenas = {'perto': (perto, (((-9.4, 1.2, -0.6), (-10, 0.55, -1.75), 26), ((-8.4, 1.0, -0.8), (-8, 0.6, -1.7), 28), ((-6.2, 1.6, -0.2), (-5.4, 1.0, -1.8), 24), ((-2.9, 1.5, -0.2), (-2.5, 1.1, -1.9), 26), ((0.1, 1.55, 0.1), (0.5, 0.95, -1.6), 26), ((2.6, 1.6, 0.9), (3.4, 0.6, -0.9), 24), ((6.5, 1.5, -0.3), (6, 0.7, -1.7), 26), ((8.9, 1.6, -0.3), (8.9, 0.9, -1.9), 24), ((11.3, 1.6, -0.2), (10.9, 1.3, -1.9), 24), ((-9.2, 1.6, 1.4), (-10.1, 0.8, 2.5), 26)), ((-9, 2.6, 0), (-4, 2.6, 0), (1, 2.6, 0), (6, 2.6, 0), (10, 2.6, 0))),
         'tecnica': (tecnica, (((3.4, 1.7, 4.6), (-0.6, 1.1, -1.5), 22), ((-3.6, 1.7, 3.6), (1.6, 1.0, -1.4), 22), ((0.6, 1.7, 2.8), (3.4, 1.0, -0.6), 26)), ((0, 2.6, 1), (3, 2.6, 0))),
         'patio': (patio, (((7, 2.2, 8.6), (-1, 0.9, 0), 24), ((3.4, 1.9, 3.4), (-1.2, 1.2, 0.8), 24), ((-7.5, 2.4, 7.8), (0.5, 0.8, -2), 24)), ()),
         'ossos': (ossos, (((2.6, 1.7, 5.4), (-0.6, 0.6, 0), 24), ((-0.2, 1.6, 2.6), (-3.2, 0.5, 0.2), 24), ((3.4, 1.5, 1.8), (1.0, 0.7, 0.2), 28)), ((0, 2.6, 1),))}
if __name__ == '__main__':
    for nome in args() or cenas: monta(nome, *cenas[nome])
