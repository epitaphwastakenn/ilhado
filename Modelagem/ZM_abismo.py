from ZM_abismo_obra import *
import traceback
import ZM_abismo_terreo as terreo
import ZM_abismo_alto as alto
import ZM_abismo_fundo as fundo_
import ZM_abismo_marcas as marcas_
import ZM_abismo_fora as fora_
import ZM_abismo_salas as S

seed_ = 87


def volumes():
    grupos_ = {}
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        c = grupos_.setdefault(s.grupo, [x0, x1, z0, z1, s.y, s.topo])
        grupos_[s.grupo] = [min(c[0], x0), max(c[1], x1), min(c[2], z0), max(c[3], z1), min(c[4], s.y), max(c[5], s.topo)]
    grupos_['mina'] = [-43.0, -21.4, -18.0, 30.4, S3, S2 + 3.4]
    grupos_['gruta'] = [-33.8, -9.8, -34.0, 8.6, S3, S3 + 4.2]
    grupos_['saguao'][5] = 10.8
    for nome, (x0, x1, z0, z1, y0, y1) in grupos_.items(): spot('area', (x0 + x1) / 2, y0, (z0 + z1) / 2, 0, (x1 - x0, y1 - y0, z1 - z0), nome + ('*' if nome in abertas else ''))
    for nome in ('limpa_1', 'limpa_2', 'refugio'):
        s = salas[nome]
        x0, x1, z0, z1 = s.caixa
        spot('limpo', (x0 + x1) / 2, s.y, (z0 + z1) / 2, 0, (x1 - x0, s.h, z1 - z0), s.titulo)
    for s in salas.values():
        if s.externa or s.y > -1: continue
        x0, x1, z0, z1 = s.caixa
        cova(x0, x1, z0, z1, max(-15.88, s.y), 2.2 if s.nome == 'plano' else 3.0, 0.6)
    cova(-43.4, -21.0, 6.0, 25.0, S3, 2.6, 0.6)
    cova(-41.0, -21.0, 22.0, 31.4, S3, 2.6, 0.6)
    cova(-38.0, -20.0, -20.0, 10.0, S3, 2.6, 0.6)
    cova(-33.6, -21.0, -28.0, 8.0, S3, 2.6, 0.6)
    cova(-26.0, -10.0, -34.0, -27.0, S3, 2.6, 0.6)
    cova(-34.4, -20.0, -33.6, -24.0, S3, 2.6, 0.6)
    cova(-43.4, -34.0, -19.0, 10.0, S3, 2.6, 0.6)
    cova(-23.0, -12.2, 9.0, 30.0, S3, 2.6, 0.6)
    cova(-24.0, 1.0, -26.0, 10.0, S3, 2.4, 0.6)
    spot('sombra', 0, -7.8, -6, 0, (100, 15.0, 86))
    spot('sombra', -4, -7.8, 26, 0, (62, 15.0, 22))
    spot('sombra', -1, 7.0, 2.5, 0, (50, 14.0, 21))
    for nome, x, z, yaw, w in entradas: spot('entrada', x, 0, z, yaw, (w, 0, 0), nome)
    for item in olhares() + [v for v in especiais if not v[0].startswith('fora')]:
        nome, (x, y, z), (ax, ay, az) = item[:3]
        spot('vista', x, y, z, math.degrees(math.atan2(ax - x, az - z)), (0, 0, 0), nome)
    for cor, sala_, v in (('azul', 'capela', 'corredor_s1'), ('amarelo', 'vela', 'corredor_s2'), ('vermelho', 'acordo', 'antessala')):
        s = salas[sala_]
        x0, x1, z0, z1 = s.caixa
        spot('segredo', (x0 + x1) / 2, s.y, (z0 + z1) / 2, 0, (x1 - x0, s.h, z1 - z0), cor)
        g = next(q for q in ligacoes if q.a.nome in (sala_, v) and q.b.nome in (sala_, v))
        a, d, comp, normal = next(salas[v].aresta(i) for _, i, u in salas[v].perto(g.centro.x, g.centro.z, 0.5))
        spot('porta', g.centro.x, g.y, g.centro.z, math.degrees(math.atan2(normal.x, normal.z)), (2.0, 2.6, 0), cor)
    for v in ligacoes:
        if v.tipo == 'vao':
            limpa_ = v.a if v.a.tipo == 'limpo' else v.b
            a, d, comp, normal = next(limpa_.aresta(i) for _, i, u in limpa_.perto(v.centro.x, v.centro.z, 0.5))
            spot('folha', v.centro.x, v.y, v.centro.z, math.degrees(math.atan2(-normal.x, -normal.z)) % 360, (v.w, v.h, 0), 'limpa')
        if v.tipo == 'folha': spot('folha', v.centro.x, v.y + 0.013, v.centro.z, v.yaw, (v.w - 0.06, v.h - 0.045, 0), v.mais['folha'])
        aperto = 0.8 if 'elevador' in (v.a.nome, v.b.nome) else 0.0
        if v.tipo == 'porta' and v.a.nome != 'corredor_u2' or v.tipo == 'porta' and v.b.nome != 'elevador': spot('passa', v.centro.x, v.y, v.centro.z, v.yaw, (v.w - aperto, v.h - aperto, v.prof + 1.4), v.a.nome + '-' + v.b.nome)


abertas = {'saguao', 'nucleo', 'doca', 'elevador', 'cantina', 'plano'}
entradas = [('frente', 0, 37.4, 0, 3.2), ('doca', 34.0, 18.0, 0, 6.6), ('doca lateral', 46.0, 9.0, 90, 1.5), ('emergencia', -46.3, 10.6, 0, 1.5), ('terraco', -35.6, 33.8, 0, 1.6), ('brecha', 24.6, -48.6, 152, 3.0)]


def fotografa(nome, vistas, tamanho=(800, 450), ceu=(0.24, 0.3, 0.38), forca=0.85, sol=0.9, ganho=15, inteiro=False):
    studio(ceu, forca, sol, (62, 150))
    for m in bpy.data.materials: m.use_backface_culling = True
    if 'Glass' in bpy.data.materials:
        vidro = bpy.data.materials['Glass']
        next(n for n in vidro.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Alpha'].default_value = 0.2
        try: vidro.surface_render_method = 'BLENDED'
        except AttributeError: pass
    cena = bpy.context.scene
    try: cena.eevee.shadow_pool_size = '1024'
    except (AttributeError, TypeError): pass
    bm = bmesh.new()
    n = 48
    voltas = [[bm.verts.new(flip @ Vector((math.cos(math.tau * i / n) * r, -0.004, math.sin(math.tau * i / n) * r))) for i in range(n)] for r in ((0.05, 20.0, 200.0) if inteiro else (50.0, 90.0, 200.0))]
    for a, b in zip(voltas, voltas[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    bm.normal_update()
    for f in bm.faces:
        if f.normal.z < 0: f.normal_flip()
    me = bpy.data.meshes.new('piso')
    bm.to_mesh(me)
    me.materials.append(bpy.data.materials.new('chao'))
    next(q for q in me.materials[0].node_tree.nodes if q.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (*[linear(c) for c in palette['CavernGround']][:3], 1) if 'CavernGround' in palette else (0.05, 0.06, 0.08, 1)
    cena.collection.objects.link(bpy.data.objects.new('piso', me))
    for o in list(bpy.data.objects):
        if o.type != 'EMPTY' or not o.name.startswith('luz;'): continue
        f = o.name.split(';')
        dado = bpy.data.lights.new('p', 'POINT')
        cor = [linear(c) for c in palette[f[1]]]
        dado.color, dado.energy, dado.use_shadow = cor, float(f[3]) * float(f[4]) * ganho, False
        dado.use_custom_distance, dado.cutoff_distance = True, float(f[3])
        l = bpy.data.objects.new('p', dado)
        l.location = o.location
        cena.collection.objects.link(l)
    for item in vistas:
        tag, olho, alvo = item[:3]
        photo(nome + '_' + tag, olho, alvo, item[3] if len(item) > 3 else 17, tamanho)


def olhares():
    saida = []
    for s in salas.values():
        if s.externa: continue
        x0, x1, z0, z1 = s.caixa
        cx, cz = s.centro
        y = s.y + 1.65
        if len(s.pts) > 8: x0, x1, z0, z1, cz = -19.6, 22, 8.4, 11.8, 10.1
        if x1 - x0 >= z1 - z0: a, b = (x0 + 0.9, z0 + 0.9 if z1 - z0 > 4 else cz), (x1 - 0.9, z1 - 0.9 if z1 - z0 > 4 else cz)
        else: a, b = (x0 + 0.9 if x1 - x0 > 4 else cx, z0 + 0.9), (x1 - 0.9 if x1 - x0 > 4 else cx, z1 - 0.9)
        saida.append((s.nome + '_a', (a[0], y, a[1]), (b[0], y - 0.35, b[1])))
        saida.append((s.nome + '_b', (b[0], y, b[1]), (a[0], y - 0.35, a[1])))
    return saida


especiais = [('fora_frente', (3, 2.4, 56), (-1, 9, 20), 18), ('fora_alto', (40, 26, 66), (0, 6, 0), 22), ('fora_esq', (50, 8, 44), (8, 7, 6), 20), ('fora_dir', (-52, 6, 40), (-10, 8, 4), 20), ('fora_tras', (30, 10, -58), (8, 6, -28), 20), ('fora_lado', (-60, 12, -30), (0, 6, -10), 22), ('fora_brecha', (17, 11.5, -42), (4, 4, -22), 16),
             ('esp_saguao1', (0, T + 1.7, 34.2), (0, T + 3.6, 20), 15), ('esp_saguao2', (11.6, A1 + 1.7, 32.4), (-6, T + 2, 20), 15), ('esp_saguao3', (-2, T + 1.7, 20.6), (6, T + 4, 34), 14), ('esp_mezanino', (-11.4, A1 + 1.7, 20.4), (8, A1 + 0.6, 26), 15), ('esp_elev', (0, T + 1.7, 21.6), (0, T + 1.9, 14), 16), ('esp_elev_dentro', (0, T + 1.7, 17.6), (0, T + 5, 13.6), 14), ('esp_elev_cima', (0, A2 + 1.6, 10.4), (0, A2 - 4, 16), 14),
             ('esp_nuc_galeria', (4.3, T + 1.7, -5.6), (-2, -2, -22), 14), ('esp_nuc_controle', (0, A1 + 1.7, -5.2), (-1, -4, -22), 15), ('esp_nuc_baixo', (9.0, S3 + 1.7, -30), (-3, -4, -18), 14), ('esp_nuc_baixo2', (-8.6, S3 + 1.7, -10.6), (3, -6, -24), 14), ('esp_nuc_ponte', (4.4, S1 + 1.7, -8.0), (0, S1 - 1, -22), 15), ('esp_nuc_anel', (11.2, S2 + 1.7, -12.8), (-6, S2 + 1, -20), 15), ('esp_nuc_brecha', (9.0, 8.3 + 1.7, -29.8), (-2, -4, -16), 14), ('esp_nuc_laje', (12.4, T + 1.7, -13.2), (8.6, 7, -30), 15),
             ('esp_capela', (12.0, S1 + 1.7, 12.9), (13.2, S1 - 1.6, 24), 14), ('esp_capela2', (6.2, S2 + 1.4, 14.0), (15, S2 + 2.4, 24), 14), ('esp_plano', (39.0, T + 1.7, -8.9), (40, S2, -24), 15), ('esp_plano2', (39.4, S2 + 1.7, -28.6), (40, T, -10), 15), ('esp_bombas', (17.6, S2 + 1.7, -0.8), (33, S2 + 1.6, -26), 14), ('esp_vest', (-19.4, S2 + 1.7, -5.2), (-33, S2 + 2.6, -21), 14), ('esp_controle', (6.8, A1 + 2.4, 6.8), (-4, A1 + 1, -6), 14),
             ('esp_mina1', (-26.2, S3 + 1.7, -12), (-29.6, S3 + 1.5, 6), 15), ('esp_mina2', (-26.0, S3 + 1.7, 14.4), (-37, S3 + 3.4, 26), 14), ('esp_mina3', (-38.6, S3 + 1.7, 25), (-27, S3 + 2.6, 13), 14), ('esp_mina4', (-37.0, S2 + 1.6, -15.8), (-41.2, S2 - 0.6, -8), 15), ('esp_mina5', (-14.0, S3 + 1.7, -31.6), (-24, S3 + 1.4, -26), 15), ('esp_terraco', (-15, A1 + 1.7, 31.4), (-28, A1 + 1.2, 18), 15), ('esp_terraco2', (-24, A1 + 1.7, 18.4), (-20, A1 + 1.4, 34), 15)]


def mobilia(quais=None):
    for modulo in modulos:
        for f in modulo.ordem:
            if quais and f.__name__ not in quais: continue
            try: f()
            except Exception:
                erros.append('%s\n%s' % (f.__name__, traceback.format_exc()))
    terreo.junta_castelos()


modulos = [terreo, alto, fundo_, fora_]
erros = []


def monta(completo=True, rocha_=True, quais=None):
    arquitetura(rocha_)
    volumes()
    Kit.pecas.clear()
    if completo:
        marcas_.luzes()
        mobilia(quais)
        if not quais: marcas_.marcas()


def termina(nome='abismo', exporta=True):
    spot('nucleo', eixo_core[0], S3 + 6, eixo_core[1], 0)
    for chave, k in list(kits.items()): k.bake(34 if chave.startswith('malha') else 180 if chave.startswith('rocha') else None)
    fecha(nome, 'Estação Nadir', 3, raio=56, exporta=exporta)
    print('SOLIDOS', len(Kit.solids), 'LUZES', sum(o.name.startswith('luz;') for o in bpy.data.objects))


def relata():
    from collections import Counter
    quanto, soma, partes = Counter(), Counter(), Counter()
    for o in bpy.data.objects:
        if o.type == 'MESH' and not o.name.startswith('solido'):
            o.data.calc_loop_triangles()
            partes[o.name] = len(o.data.loop_triangles)
    movel = lambda q: q.endswith(('_moveis', '_moveis_longe'))
    print('TRIANGULOS %d  MOVEIS %d  ARQUITETURA %d' % (sum(partes.values()), sum(n for q, n in partes.items() if movel(q)), sum(n for q, n in partes.items() if not movel(q))))
    for q in getattr(Kit, 'pecas', []):
        quanto[q.nome] += 1
        soma[q.nome] += q.molde.triangulos
    for nome, n in soma.most_common(40): print('  %-24s %3d x %6d = %7d' % (nome, quanto[nome], n / quanto[nome], n))
    print('  ' + ', '.join('%s %d' % q for q in [(q, n) for q, n in partes.most_common() if not movel(q)][:42]))
    print('MOVEIS ' + ', '.join('%s %d' % q for q in [(q, n) for q, n in partes.most_common() if movel(q)][:60]))
    cascos = Counter()
    for q in getattr(Kit, 'pecas', []): cascos[q.nome] += len(q.molde.solidos)
    print('CASCOS', sum(cascos.values()), cascos.most_common(40))


if __name__ == '__main__':
    opcoes = args()
    so = [o[3:].split(',') for o in opcoes if o.startswith('so=')]
    monta('vazio' not in opcoes, 'semrocha' not in opcoes, so[0] if so else None)
    termina(exporta='seco' not in opcoes)
    if 'conta' in opcoes: relata()
    quais = [o[5:] for o in opcoes if o.startswith('foto=')]
    if quais:
        vistas = especiais + olhares()
        if quais != ['tudo']: vistas = [v for v in vistas if any(v[0].startswith(q) for q in quais[0].split(','))]
        fotografa('ab', vistas)
    open(os.path.join(root, 'Logs', 'nadir_erros.txt'), 'w', encoding='utf8').write('\n'.join(erros))
    if erros: print('ERROS', len(erros))
