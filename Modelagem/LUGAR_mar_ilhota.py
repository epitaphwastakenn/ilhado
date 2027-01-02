import LUGAR_ilha_farol as F
from LUGAR_ilha_pesqueiros import *
from LUGAR_mar_kit import *

patio_ = 4.0


def altura(x, z):
    a, r = math.atan2(x, z), math.hypot(x, z)
    borda_ = 15.5 + 1.6 * math.sin(2 * a + 1) + 1.1 * math.sin(5 * a) + 0.7 * math.sin(9 * a + 2)
    y = patio_ - 13.2 * suave(borda_, borda_ + 12, r) ** 0.8 + (0.45 * math.sin(a * 7) * suave(borda_ - 1, borda_ + 3, r) * (1 - suave(borda_ + 3, borda_ + 7, r)))
    if z > 13 and abs(x) < 5: y = min(y, max(0.35, 0.9 + (18.9 - z) * 0.667 - 0.5) - 7 * suave(20, 25, z)) if abs(x) < 3.6 else min(y, 2.0)
    return y


def rochedo(o):
    def faz():
        n, aneis = 48, [0, 5, 10, 13, 14.5, 16, 17.5, 19, 21, 23.5, 27, 31]
        p = [[(math.sin(math.tau * j / n) * r, altura(math.sin(math.tau * j / n) * r, math.cos(math.tau * j / n) * r), math.cos(math.tau * j / n) * r) for j in range(n)] for r in aneis]
        rng = random.Random(3)
        for i in range(len(aneis) - 1):
            for j in range(n):
                k = (j + 1) % n
                q = [p[i][j], p[i + 1][j], p[i + 1][k], p[i][k]]
                ym = sum(v[1] for v in q) / 4
                cai = abs(p[i][j][1] - p[i + 1][j][1]) / (aneis[i + 1] - aneis[i])
                cor = 'MossGreen' if cai < 0.16 and ym > 3 else 'MossRock' if -0.8 < ym < 0.7 else rng.choice(('RockDark', 'RockMid', 'RockMid')) if ym > -5 else 'RockDark'
                b = bloco('rochedo_%d' % (j // 12))
                for camada in (b.k, b.x):
                    if i == 0: camada.tri(q[0], q[1], q[2], cor)
                    else:
                        camada.tri(q[0], q[1], q[2], cor)
                        camada.tri(q[0], q[2], q[3], cor)
        for i in range(16):
            a = i * 0.41 + 0.3
            r = 19 + (i * 7 % 5)
            x, z = math.sin(a) * r, math.cos(a) * r
            if z > 12 and abs(x) < 8: continue
            s = 1.2 + 0.5 * (i % 4)
            bola(bloco('pedras_%d' % (i // 5)).k, (x, altura(x, z) + 0.2, z), s, ('RockDark', 'RockMid', 'MossRock')[i % 3], 2, 0.15, i, (1, 0.8, 1.1))
            bloco('pedras_%d' % (i // 5)).casco([(x + dx * s * 0.75, altura(x, z) + 0.2 + dy * s * 0.6, z + dz * s * 0.8) for dx in (-1, 1) for dy in (-1, 1) for dz in (-1, 1)])
    o.depois.append(faz)


def ilhota_farol():
    o = Obra('ilhota_farol', 'MAR/', 'Farol do Fim do Mundo')
    tona(o, 0.0, 36, 8, altura)
    o.alcance = 46
    rochedo(o)
    w = o.corpo('patio', 0, 0, 0, fora='castelo', te=0.3, alto=True)
    w.sala('terreiro', -8, 8, 3.5, 14.25, patio_ + 0.1, ceu=True, piso='laje', laje=0.8, fundo=1.6)
    w.sala('cais', -3, 3, 18.2, 32, 0.9, ceu=True, piso='tabua', laje=0.34)
    w.escada('cais', 'terreiro', 0, 18.9, 's', 2.0, material='pedra', guarda='ferro')
    estaca_guia(o, [(x, z) for x in (-3.3, 3.3) for z in (24, 28.5, 32)], 2.3, -9, 0.9)
    desce_agua(o, 3.0, 26, 90, 0.9)
    t = o.torre('torre', -7.5, -5, fora=[(patio_ + 2.25, 'est_pedra'), (patio_ + 7.2, 'est_branco'), (patio_ + 12.2, 'est_vermelho'), (None, 'est_branco')], te=1.0, n=16)
    nomes, pisos = ('entrada', 'deposito', 'vigia'), ('ladrilho_vinho', 'tabua', 'taco')
    s = {}
    for i, nome in enumerate(nomes):
        t.te = (1.25, 1.05, 0.72)[i]
        s[nome] = t.disco(nome, F.raioDentro, patio_ + 0.2 + F.andar * i, F.andar - 0.5, piso=pisos[i], parede='m_farol', teto='PlasterWhite')
    F.altoLente = alto = patio_ + 0.2 + F.andar * 3
    t.te = 0.32
    s['lente'] = t.disco('lente', F.raioDentro, alto, 3.4, piso='ladrilho_vinho', parede='est_vermelho', teto='PlasterWhite', cobre=0.3)
    s['galeria'] = t.disco('galeria', F.raioVidro + 1.6, alto - 0.04, ceu=True, r0=F.raioVidro, piso='grade', laje=0.45)
    t.solido(0, 360, 0, 5.9, patio_ - 1.5, patio_ + 0.12, 'CastleStoneDark', fora=True)
    for i, (a, b_) in enumerate(zip(nomes, nomes[1:] + ('lente',))): t.curva(a, b_, 242 if i % 2 else 62, material='ferro', guarda='ferro', w=1.5)
    t.porta('entrada', 'fora', 0, w=1.35, h=2.5, folha='Red')
    t.porta('lente', 'galeria', 225, w=1.25, h=2.45, folha=False)
    for i in range(16):
        if i != 10: t.janela('lente', 22.5 * i, w=1.2, h=2.45, y=0.55, tipo='janela_reta')
    for n_, angs in (('entrada', (225, 270)), ('deposito', (45, 90, 202.5)), ('vigia', (22.5, 225, 270))):
        for a in angs: t.janela(n_, a, w=1.2, h=2.0, y=0.98, tipo='janela_arco')
    t.guardas.append(('ferro', [[(x, alto, z) for x, _, z in F.circulo(F.raioVidro + 1.43, 16)]]))
    F.cupula(o, t)

    def costas_da_moldura():
        malha = t.b.d.bm
        for f in list(malha.faces):
            m_ = f.calc_center_median()
            if not (patio_ + 0.2 < m_.y < patio_ + 2.9 and abs(m_.x + 7.5) < 1.3 and m_.z > 0.2): continue
            f.normal_update()
            g = malha.faces.new([malha.verts.new(v.co - f.normal * 0.012) for v in reversed(f.verts)])
            g.material_index = f.material_index
    o.depois.append(costas_da_moldura)
    F.lampada_grande(o, t)
    c = o.corpo('casa', 0, 0, 0, fora=[(patio_ + 1.1, 'est_pedra'), (None, 'est_cal')], te=0.4, moderno=True, cor_soco='CastleStoneDark')
    sala = c.sala('sala', 1.6, 8.0, -7.5, 2.0, patio_ + 0.25, 3.1, piso='tabua', parede='m_farol', teto='PlankDark', fundo=1.5)
    qua = c.sala('quarto', 8.4, 13.0, -7.5, -1.0, patio_ + 0.25, 3.1, piso='tabua', parede='est_cal', teto='PlankDark', fundo=1.5)
    c.telhado(1.6, 13.0, -7.5, -1.0, patio_ + 3.85, 2.3, 'x', 'telha', 0.5)
    c.telhado(1.6, 8.0, -1.0, 2.0, patio_ + 3.85, 1.2, 'z', 'telha', 0.4)
    c.porta('sala', 'fora', 'n', 4.8, 1.3, 2.5, folha='Red')
    c.porta('sala', 'quarto', 'l', -4.0, 1.3, 2.4)
    c.porta('sala', 'fora', 's', 3.2, 1.3, 2.4)
    for q, l, u in (('sala', 'o', -1.0), ('sala', 's', 6.3), ('sala', 'o', -5.4), ('quarto', 'l', -4.4), ('quarto', 's', 10.8)): c.janela(q, l, u, 1.5, 1.3, 1.0)
    sala.encosta('fogao_lenha', 'l', -0.4)
    sala.poe('mesa_redonda', 4.4, -2.4)
    for g in (90, -90): sala.poe('cadeira', 4.4 - 1.0 * math.sin(math.radians(g)), -2.4, g)
    sala.encosta('com_estante_livros', 'l', -6.4)
    sala.encosta('est_maquete_farol', 'o', -3.2)
    sala.teto('com_pendente', 4.4, -2.4, cor='TorchGlow', alcance=10, forca=2)
    sala.saque(6.6, -2.2, 'Kitchen')
    sala.saque(5.2, -5.6, 'Living')
    qua.canto('cama_solteiro_cidade', 'sl', 'l')
    qua.encosta('armario', 'n', 11.9)
    qua.caixa_saque('tesouro', 'n', 9.6)
    qua.teto('com_pendente', 10.7, -4.0, cor='TorchGlow', alcance=8, forca=1.6)
    qua.saque(10.2, -5.6, 'Bedroom')
    for n_, a, tipo in (('deposito', 215, 'ferramentas'), ('vigia', 215, 'tesouro_final')): o.ponto(None, 'caixa', tipo, t.x + F.dir_(a, 3.1)[0], s[n_].y + 0.01, t.z + F.dir_(a, 3.1)[1], a + 180, 1, 1, 1)
    for n_, y_ in (('entrada', 0), ('deposito', 1), ('vigia', 2)): s[n_].teto('com_pendente', *F.dir_(330, 2.4), cor='TorchGlow', alcance=8, forca=1.7)
    s['lente'].luz(0, 2.7, 0, 'HotSpark', 14, 3.0)
    for n_, a, tag in (('deposito', 40, 'Garage'), ('vigia', 150, 'Gold'), ('vigia', 260, 'Office')): s[n_].saque(*F.dir_(a, 1.3), tag)
    for x, z, g in ((3.5, 9, 0), (-6, 11, 30), (-2, 27, 0)): o.posto(x, z, g, 'bicho', 16, y=patio_ + 0.1 if z < 14 else 0.9)
    s['vigia'].posto(*F.dir_(0, 1.9), 180, 'bicho', 6)
    o.poe('p_caixote_peixe', 2.2, 30.8, 20, y=0.9)
    o.poe('pesca_lanterna', -2.4, 31.0, 90, y=0.9)
    o.poe('tambor', 6.6, 11.6, y=patio_ + 0.1)
    o.ponto(None, 'saque', 'Outdoor', 2.2, 0.91, 21, 0)
    o.ponto(None, 'veiculo', 'barco', -6.2, 0, 28, 0)
    jardim(o, [(20, altura(20, 9), 9), (-22, altura(-22, 4), 4), (9, altura(9, -22), -22), (-14, altura(-14, 20), 20)], 'mar', 1.1, 3)
    olhares(o, ('chegada', (18, 3, 44), (-3, 9, 0), 24), ('mar', (-46, 3, -14), (-3, 9, 0), 26), ('terreiro', (6.8, 6.2, 12.2), (-5, 8, -4), 20), ('galeria', (-1.6, alto + 1.8, -3), (20, 2, 30), 20))
    o.termina()


if __name__ == '__main__': ilhota_farol()
