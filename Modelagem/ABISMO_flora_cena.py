from ABISMO_flora_kit import *


def carrega(nome):
    if nome in feitos: return
    raw = open(os.path.join(root, 'Assets/Ilhado/Modelos', pasta, nome + '.bytes'), 'rb').read()
    at = 8

    def inteiro():
        nonlocal at
        at += 4
        return struct.unpack_from('<i', raw, at - 4)[0]

    def texto():
        nonlocal at
        n = inteiro()
        at += n
        return raw[at - n:at].decode('utf8')

    def tabela(tipo, n, colunas):
        nonlocal at
        t = np.frombuffer(raw, tipo, n * colunas, at).reshape(n, colunas)
        at += t.nbytes
        return t

    info, partes = json.loads(texto()), {}
    for _ in range(inteiro()):
        rotulo, n, cantos = texto(), inteiro(), inteiro()
        m = Malha()
        m.pos = tabela('<f4', n, 3).astype(float)
        m.normal = tabela('<i2', n, 3) / 32767
        m.olhar = tabela('<u2', n, 4) / 40000
        cor = tabela('u1', n, 5)
        m.cores, m.ao, m.tons = cor[:, :3] / 255, cor[:, 3] / 255, cor[:, 4].astype(int)
        tabela('<i2', n, 1)
        m.tri = tabela('<u2' if n < 65536 else '<i4', cantos // 3, 3).astype(int)
        partes[rotulo] = m
    feitos[nome] = (partes, info, None)


def poe(nome, x, z, yaw=None, escala=1.0, y=0.0, luz=True):
    carrega(nome)
    partes = feitos[nome][0]
    d = math.hypot(x - olho[0], z - olho[1])
    objeto(nome, 'perto' if d < 30 or 'medio' not in partes else 'medio' if d < 75 or 'longe' not in partes else 'longe', (x, y, z), yaw if yaw is not None else sorte(x, z) * 360, escala, luz and d < 45)


olho = [0, 0]


def espalha(nomes, n, x0, x1, z0, z1, vao, seed, ocupado, escala=(0.8, 1.2), livre=0.0):
    rng = random.Random(seed)
    feito = 0
    for _ in range(n * 40):
        if feito >= n: break
        x, z = rng.uniform(x0, x1), rng.uniform(z0, z1)
        if abs(x) < livre and z < 40: continue
        if any((x - a) ** 2 + (z - b) ** 2 < (vao + r) ** 2 for a, b, r in ocupado): continue
        poe(rng.choice(nomes), x, z, None, rng.uniform(*escala))
        ocupado.append((x, z, vao))
        feito += 1


def bosque():
    ocupado = []
    espalha(['guarda_a', 'guarda_b', 'guarda_c', 'pagode_a', 'pagode_b', 'sino_b', 'guarda_a'], 44, -62, 62, 12, 150, 4.6, 5, ocupado, (0.85, 1.15), 4.0)
    espalha(['sino_a', 'veu_a', 'veu_b', 'trombeta_a', 'trombeta_b', 'cacho_a', 'cacho_b'], 46, -46, 46, 6, 90, 2.0, 7, ocupado, (0.8, 1.2), 3.0)
    espalha(['jovem_a', 'jovem_b', 'jovem_c', 'bufa_a', 'bufa_b'], 40, -30, 30, 4, 50, 0.9, 9, ocupado, (0.8, 1.3), 2.2)
    espalha(['miudo_a', 'miudo_b', 'miudo_c', 'miudo_d', 'samambaia_a', 'samambaia_b', 'musgo_a', 'capim_a'], 190, -20, 20, 2.5, 34, 0.3, 11, ocupado, (0.8, 1.6), 1.2)


def campo():
    ocupado = [(-9, 22, 7), (12, 34, 6)]
    poe('geodo_g_rosa', -9, 22, 145)
    poe('geodo_g_ciano', 13, 36, 200)
    poe('arco_violeta', 1, 60, 0, 1.3)
    espalha(['cristal_g_rosa', 'cristal_g_violeta', 'cristal_g_ciano', 'cristal_l_rosa', 'cristal_l_ciano'], 16, -60, 60, 16, 130, 4.0, 5, ocupado, (0.8, 1.2), 5.0)
    espalha(['cristal_m_rosa', 'cristal_m_violeta', 'cristal_m_ciano', 'geodo_p_rosa', 'geodo_p_violeta', 'geodo_p_ciano', 'rochedo_a', 'rochedo_b'], 40, -40, 40, 6, 80, 1.7, 7, ocupado, (0.8, 1.3), 3.0)
    espalha(['cristal_p_rosa', 'cristal_p_violeta', 'samambaia_c', 'cascalho_a', 'capim_a'], 110, -20, 20, 3, 34, 0.4, 9, ocupado, (0.8, 1.5), 1.2)


def lago():
    ocupado = []
    espalha(['salgueiro_a', 'salgueiro_b', 'salgueiro_c', 'candeia_a', 'candeia_b'], 18, -48, 48, 13, 95, 4.0, 3, ocupado, (0.85, 1.15), 4.0)
    espalha(['cacho_b', 'jovem_b', 'cristal_m_gelo', 'cristal_m_ciano', 'estalagmite_a', 'coluna_b'], 16, -30, 30, 9, 60, 1.6, 7, ocupado, (0.8, 1.2), 3.0)
    espalha(['junco_a', 'junco_b', 'capim_b', 'samambaia_b', 'musgo_b', 'florsino_a', 'florsino_b'], 120, -20, 20, 3, 34, 0.35, 9, ocupado, (0.8, 1.4), 1.2)
    poe('marco_a', 2.6, 7.5, 200)


if __name__ == '__main__':
    pedidos = pedido('bosque campo lago')
    for nome in pedidos:
        for hora, mood in (('alto', dict(ambiente=(0.035, 0.09, 0.115), sol=(0.5, 0.86, 0.92), forca=0.7, lume=0.9)), ('baixo', dict(ambiente=(0.012, 0.022, 0.055), sol=(0.35, 0.42, 1.0), forca=0.22, lume=1.25))):
            cena(chao='CavernMossDark' if nome != 'campo' else 'CavernRock', **mood)
            globals()[nome]()
            gente(-0.7, 9.0)
            foto('shots/cena_%s_%s.png' % (nome, hora), (0, 1.75, 0), (0.6, 4.6, 26), 66, (1500, 860), 0.0085, (0.016, 0.07, 0.09) if hora == 'alto' else (0.006, 0.014, 0.036))
