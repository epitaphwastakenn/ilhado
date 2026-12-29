from OFICINA_navio import *
from LUGAR_navio_pecas import *
import OFICINA_acervo_cidade_navio
from OFICINA_acervo_cidade import letreiro


def senta(sala, mesa, nome='cadeira_bordo', longe=0.72, **op):
    a = math.radians(mesa.yaw)
    return sala.poe(nome, mesa.x + math.sin(a) * longe, mesa.z + math.cos(a) * longe, mesa.yaw + 180, mesa.y - sala.y, **op)


def noite_(sala, *lugares): alerta(sala, *lugares, y=2.4, alcance=6, forca=1.3)


def lampadas(sala, *pontos, nome='calha_navio', yaw=0, **op):
    op = dict(dict(cor='PlasterWhite'), **op)
    for x, z in pontos: sala.teto(nome, x, z, yaw, **op)


def alerta(sala, *lugares, y=2.6, alcance=7.0, forca=2.4):
    for lado, u in lugares: sala.encosta('luz_vermelha', lado, u, y=y, cor='NadirRed', alcance=alcance, forca=forca * 0.55)


def porao(o, s):
    p = s['porao']
    p.poe('conteiner_azul', -6.6, -1.25, 0)
    p.poe('conteiner_ocre', -7.1, -1.25, 5, 2.64, livre=True)
    p.poe('conteiner_vazio', -22.03, -5.0, -90)
    for i, (x, z) in enumerate(((-15.4, -5.9), (-12.2, 5.6))): p.poe(('carro_lona', 'carro_amarrado')[i], x, z, (0, 180)[i], semente=i)
    p.poe('empilhadeira', -15.9, 0.6, 62)
    p.encosta('caixa_carga', 'n', -6.4)
    p.encosta('caixa_carga', 'n', -5.5)
    p.poe('carro_lona', -18.4, -5.9, 4, semente=1)
    p.poe('tambores_tres', -12.7, 1.4)
    p.poe('caixa_carga', -10.6, 1.9, 24)
    p.poe('malas', -11.6, 0.2, 60)
    p.encosta('barril', 'l', 6.0)
    p.encosta('bobina_cabo', 's', -8.4)
    lampadas(p, (-16.2, 0.0), (-2.2, 1.0), nome='lampada_porao', alcance=15, forca=4.2)
    lampadas(p, (-20.4, 2.0), nome='lampada_porao', alcance=14, forca=3.6)
    alerta(p, ('o', -1.0), ('l', 1.2), ('s', -11.0), y=3.0 - 0.3)
    p.caixa_saque('ferramentas', 's', -10.6)
    p.saque(-14.6, 3.2, 'Tools', 0.8)
    p.saque(-2.1, 4.9, 'Garage', 0.7)
    s['gal_l'].saque(-1.9, 7.4, 'Tools', 0.6)
    s['gal_s'].saque(-15.6, -7.6, 'Military', 0.6)
    p.posto(-14.4, -1.8, -40, 'guarda', 14)
    p.posto(-9.4, 2.6, 180, 'guarda', 12)
    s['gal_l'].posto(-2.0, 3.0, -90, 'guarda', 9)


    def cavernas():
        b = bloco(p.bloco)
        vigias = (-20.6, -17.4, -14.2, -11, -7.8, -4.6)
        for i in range(15):
            x = -22.7 + i * 1.55
            if min(abs(x - v) for v in vigias) < 0.6: x += 0.75
            for lado in (-1, 1):
                for y0, y1 in (((-1.5, 2.24), (2.5, 5.9)) if not (lado > 0 and x < -14.1) else ((-1.5, 5.9),)):
                    if lado > 0 and -23 < x < -17: continue
                    b.k.tijolo(x - 0.07, y0, min(lado * 8.5, lado * 8.4), x + 0.07, y1, max(lado * 8.5, lado * 8.4), 'Rust', 'bct') if not (lado > 0 and -17 < x < -14.1) else None
        for x in range(-21, -1, 3):
            if -11.5 < x < -3.5: continue
            b.k.tijolo(x - 0.1, 5.6, -8.5, x + 0.1, 5.9, 8.5, 'SteelGrayDark', 'c')
    o.depois.append(cavernas)


def maquinas(o, s):
    m = s['maquinas']
    m.poe('motor_navio', 4.95, 0.0, 0)
    m.poe('caldeira', 12.2, -6.55)
    m.poe('caldeira', 9.9, -6.55)
    m.encosta('painel_eletrico', 'n', 1.6)
    m.encosta('painel_eletrico', 'n', 3.35, semente=1)
    m.encosta('tanque_diesel', 'n', 8.2)
    m.encosta('bomba', 'n', 10.6)
    m.encosta('tambor', 'n', 12.4, semente=1)
    m.caixa_saque('militar', 'l', -0.6)
    alerta(m, ('o', 0.4), ('l', 1.8), ('s', 0.6), ('n', 7.0), alcance=9.0, forca=3.4)
    lampadas(m, (4.9, 3.2), (4.9, -3.6), nome='lampada_porao', alcance=12, forca=2.4)
    s['maq_l'].encosta('registrador', 'l', 4.4)
    s['maq_l'].encosta('armario_tripulante', 'l', 6.6)
    s['maq_l'].encosta('extintor', 'l', 2.0, y=0.9)
    m.saque(0.6, -6.4, 'Tools', 0.6)
    m.saque(9.4, 0.4, 'Garage', 0.7)
    s['maq_l'].saque(12.4, 2.6, 'Office', 0.6)
    s['maq_n'].saque(3.0, 7.6, 'Tools', 0.6)
    m.posto(10.6, 1.6, -60, 'guarda', 9)
    m.posto(1.0, 6.2, 150, 'guarda', 10)
    s['maq_l'].posto(10.2, 4.4, -90, 'guarda', 8)

    def canos():
        b = bloco(m.bloco)
        for z, y, r, cor in ((-8.28, 1.5, 0.11, 'CopperWorn'), (-8.26, 1.86, 0.08, 'HullRed'), (8.26, 1.42, 0.12, 'CopperWorn'), (8.28, 1.8, 0.07, 'PaintGreen')):
            b.k.tube((-0.55, y, z), (13.35, y, z), r, None, 10, cor, (False, False), True)
            for x in (0.6, 3.6, 6.6, 9.6, 12.4):
                b.d.tube((x - 0.06, y, z), (x + 0.06, y, z), r * 1.35, None, 10, 'SteelGrayDark')
        b.k.path([(7.65, 2.55, -1.0), (7.65, 4.9, -1.0), (8.3, 5.4, -1.0), (13.38, 5.4, -1.0)], 0.24, 12, 'Rust', (False, False), True)
        for x, z in ((12.2, -7.35), (9.9, -7.35)): b.k.tube((x, 0.95, z), (x, 2.26, z), 0.2, None, 12, 'SteelGrayDark', (False, False), True)
        for x, z in ((8.8, -6.2), (8.8, 6.3), (1.2, 6.3)):
            b.k.tube((x, -1.5, z), (x, 2.26, z), 0.07, None, 6, 'SteelGrayLight', (False, False), True); b.solido(x - 0.09, -1.5, z - 0.09, x + 0.09, 2.26, z + 0.09)
    o.depois.append(canos)


def popaBaixo(o, s):
    f = s['oficina']
    f.encosta('bancada_oficina', 's', 15.4)
    f.encosta('prateleira_bordo', 'n', 15.2)
    f.encosta('compressor', 's', 22.2)
    f.encosta('prateleira_bordo', 'o', -3.4)
    f.encosta('armario_tripulante', 'l', -3.0)
    f.encosta('armario_tripulante', 'l', -2.1, semente=1)
    f.encosta('mapa_parede', 'l', 0.4, y=1.3)
    f.poe('barco_virado', 15.7, 0.9, 8)
    f.poe('guincho', 21.6, -5.0, 90)
    f.poe('caixa_carga', 16.6, -5.0, 10)
    f.poe('cilindros_gas', 23.0, 3.0, -90)
    f.encosta('escada_mao', 'o', 2.4)
    lampadas(f, (18.7, -4.0), (18.7, 4.0), alcance=10)
    f.caixa_saque('ferramentas', 'l', -6.6)
    f.saque(18.6, -6.6, 'Tools', 0.7)
    f.saque(21.4, 6.2, 'Fishing', 0.7)
    f.posto(20.6, 3.0, -90, 'guarda', 10)
    f.posto(17.4, -3.0, 180, 'guarda', 10)
    d = s['despensa']
    for i, u in enumerate((25.3, 26.6, 27.9, 29.2)): d.encosta('prateleira_bordo', 'n', u, semente=i)
    d.encosta('caixa_carga', 'l', 6.2)
    d.encosta('geladeira', 'o', -4.6)
    d.encosta('sacos_pilha', 'o', -1.6)
    d.encosta('caixa_carga', 's', 25.2)
    d.encosta('caixa_carga', 's', 26.1)
    lampadas(d, (26.4, 4.0), (26.4, -3.0))
    d.saque(27.2, 5.6, 'Kitchen', 0.7)
    d.saque(26.8, -4.0, 'Market', 0.7)
    d.caixa_saque('mercado', 'l', 3.6)
    for n, z in (('despensa', 0.9), ('hall_b1', 0.6), ('hall_b2', 0.3)): s[n].encosta('lampada_bordo', 'l', z, y=2.4, cor='PlasterWhite', alcance=9, forca=2.4)
    noite_(d, ('o', 1.4), ('s', 27.6))
    noite_(s['hall_b1'], ('o', -4.6), ('s', 28.4))
    h = s['hall_b1']
    h.encosta('cadeiras_espera', 'l', 4.4)
    h.encosta('malas', 'o', 7.2)
    h.encosta('planta_navio', 'o', 4.7, y=1.3)
    h.encosta('mala_aberta', 'l', 6.9)
    h.encosta('corrimao_navio', 'o', 2.0 - 4.4, y=0.93)
    h.encosta('boia_navio', 'l', 1.6, y=1.3)
    lampadas(h, (29.4, 4.6), (28.3, -3.4))
    h.saque(30.0, 6.6, 'General', 0.6)
    h.posto(29.0, 2.6, -90, 'guarda', 9)


def cabine(o, s, l, i, historia):
    k = 1 if l == 'n' else -1
    x0, x1 = ((13.8, 18.0), (18.4, 22.8), (23.2, 27.2))[i]
    q, meio = s['cab_%s%d' % (l, i)], (x0 + x1) / 2
    vao_o, vao_l = (l, i) in (('n', 2), ('s', 1)), (l, i) in (('n', 1), ('s', 0))
    for lado, desvio in (('o', 0), ('l', 1)):
        for j, z in enumerate((2.75, 4.86)):
            if historia == 'clandestino' and (lado, j) == ('l', 1) or historia == 'mestre' and lado == 'l': continue
            q.encosta('beliche_bordo', lado, k * z, semente=i + j + desvio + (k > 0))
        q.encosta('retratos', lado, k * 4.86, y=1.95, semente=i + desvio) if historia != 'mestre' or lado == 'o' else None
    for u in ((14.9, 16.9), (19.4, 21.8), (24.2, 26.2))[i]: q.encosta('cortina_vigia', l, u, y=1.18, semente=i + (k > 0))
    if not vao_o: q.encosta('armario_tripulante', 'o', k * 6.6, semente=i)
    if not vao_l: q.encosta('armario_tripulante', 'l', k * 6.6, semente=i + 1)
    m = q.encosta('mesa_pequena', l, meio)
    q.poe('cadeira_bordo', meio, k * 7.35, 0 if k > 0 else 180, semente=i)
    lampadas(q, (meio, k * 4.6), alcance=8)
    alerta(q, (('s' if k > 0 else 'n'), meio + 1.35), alcance=4, forca=0.8, y=2.55)
    return q, meio, k, m


def cabines(o, s):
    c = s['corredor']
    lampadas(c, (15.6, 0), (20.6, 0), (25.4, 0), alcance=7)
    alerta(c, ('n', 18.2), ('s', 22.95), y=2.6, alcance=6, forca=1.6)
    c.encosta('extintor', 's', 18.2, y=0.9)
    c.encosta('hidrante_parede', 'n', 23.0, y=0.8)
    for l in 'ns':
        for u, w in ((18.25, 0), (22.9, 1)): c.encosta('corrimao_navio', l, u, y=0.93) if (l, w) not in (('s', 0), ('n', 1)) else None
    q, x, k, m = cabine(o, s, 'n', 0, 'maquinista')
    q.encosta('roupas_gancho', 'l', k * 7.75, y=0.95)
    q.poe('caixa_ferramentas', x - 1.35, k * 7.6, 30)
    o.sobre(m, 'caneca_mer', 0.0, 0.1)
    q.encosta('cartaz_navio', 's', 14.45, y=1.3)
    q.saque(x + 0.1, k * 5.7, 'Tools', 0.5)
    q, x, k, m = cabine(o, s, 'n', 1, 'musicos')
    q.poe('mala_aberta', x + 0.2, k * 4.5, 160, semente=1)
    q.poe('microfone', x - 1.7, k * 7.7, 0)
    q.encosta('cartaz_navio', 's', 19.05, y=1.3, semente=2)
    q.encosta('roupas_gancho', 'o', k * 7.75, y=0.95, semente=1)
    q, x, k, m = cabine(o, s, 'n', 2, 'familia')
    q.poe('malas', x + 1.4, k * 7.9, 20)
    q.encosta('cartaz_navio', 's', 23.85, y=1.3, semente=1)
    q.saque(x, k * 4.6, 'Clothing', 0.5)
    q, x, k, m = cabine(o, s, 's', 0, 'cozinheiro')
    q.encosta('cartaz_navio', 'n', 14.45, y=1.3, semente=1)
    q.encosta('roupas_gancho', 'o', k * 7.75, y=0.95, semente=1)
    o.sobre(m, 'marmita', 0.0, 0.0)
    q.saque(x, k * 4.6, 'Bedroom', 0.5)
    q, x, k, m = cabine(o, s, 's', 1, 'mestre')
    e = q.encosta('mesa_escritorio', 'l', k * 3.3)
    senta(q, e, 'cadeira_bordo')
    o.sobre(e, 'luminaria_mesa', 0.5, -0.1)
    q.encosta('planta_navio', 'l', k * 3.3, y=1.35)
    q.encosta('roupas_gancho', 'l', k * 7.75, y=0.95)
    q.saque(x - 0.1, k * 5.2, 'Office', 0.5)
    q, x, k, m = cabine(o, s, 's', 2, 'clandestino')
    q.poe('mala_aberta', x + 1.4, k * 4.4, 270, semente=2)
    q.poe('mala_aberta', x + 1.4, k * 5.6, 270, semente=0)
    q.poe('caixa_carga', x + 1.3, k * 7.8, 12)
    q.saque(x, k * 5.7, 'General', 0.5)
    s['cab_n1'].posto(20.4, 6.2, 180, 'guarda', 7)

    def revira():
        b, rng = bloco('navio_cab_n1'), random.Random(8)
        cores = ('ClothRed', 'PlasterCream', 'ClothBlue', 'PlasterMint', 'ClothYellow', 'EyeWhite')
        for x0, x1, z0, z1, n in ((19.6, 21.6, 2.4, 7.0, 8), (24.4, 26.0, -7.0, -2.4, 8), (14.9, 16.9, 3.0, 6.5, 3), (24.4, 26.0, 3.0, 6.5, 3)):
            for i in range(n):
                with b.frame(rng.uniform(x0, x1), 2.53, rng.uniform(z0, z1), rng.uniform(0, 360)):
                    if i % 3 == 0: b.m.tijolo(-0.11, 0, -0.15, 0.11, 0.004 + i * 0.001, 0.15, 'EyeWhite', 'b')
                    else: trapo(b.m, rng, cores[i % 6])
    o.depois.append(revira)


def salao(o, s):
    q = s['salao']
    q.poe('piano', 7.42, -3.5, -90, 0.4)
    q.poe('banqueta', 6.55, -3.5, 0, 0.4)
    q.poe('bateria', 7.05, -1.2, -90, 0.4)
    q.poe('microfone', 5.6, -0.9, -90, 0.4)
    q.encosta(letreiro('NOITE DE ESTRELAS', 3.6, 0.6, 'ClothNavy', 'LureGlow', 'Brass'), 'l', -1.9, y=3.2)
    q.teto('lustre_salao', 2.6, 0, alcance=15, forca=3.6, cor='PlasterCream')
    for i, (x, z, g) in enumerate(((0.75, -4.6, 0), (3.3, -4.6, 0), (0.75, -1.9, 90), (0.75, 1.9, 90), (0.75, 4.6, 0), (3.5, 4.6, 0))):
        m = q.poe('mesa_baile', x, z, 0, semente=i, alcance=3.5, forca=0.8, cor='LureGlow')
        for a in (g + 90, g - 90) if i not in (2, 3) else (0, 180): q.poe('cadeira_baile', x + math.sin(math.radians(a)) * 0.84, z + math.cos(math.radians(a)) * 0.84, a + 180, semente=i)
        o.sobre(m, ('garrafas', 'vasilha', 'jarro')[i % 3], 0.0, 0.0, 20 * i)
    q.encosta('relogio', 'l', 4.7)
    q.saque(3.0, 1.9, 'Living', 0.8)
    q.posto(4.2, 0.6, 90, 'guarda', 9)
    q.posto(2.4, -2.6, 0, 'guarda', 9)

    def enfeites():
        b = bloco(q.bloco)
        n = 26
        for i in range(n):
            z0, z1 = -4.55 + 5.4 * i / n, -4.55 + 5.4 * (i + 1) / n
            d0, d1 = 0.05 + 0.06 * (i % 2), 0.05 + 0.06 * ((i + 1) % 2)
            vira(b.k, [(7.99 - d0, 6.82, z0), (7.99 - d1, 6.82, z1), (7.99 - d1, 9.5, z1), (7.99 - d0, 9.5, z0)], 'Velvet', (-1, 0, 0))
        b.k.tijolo(7.82, 9.45, -4.6, 8.0, 9.56, 0.9, 'Brass')
        cores = ('ClothRed', 'ClothYellow', 'ClothBlue', 'PlasterMint', 'JumpOrange', 'EyeWhite')
        for k_, (a, c) in enumerate((((-0.55, 10.4, -5.9), (2.6, 10.55, -0.9)), ((2.6, 10.55, 0.9), (-0.55, 10.4, 5.9)), ((2.7, 10.55, -0.9), (7.9, 10.4, -5.9)), ((2.7, 10.55, 0.9), (7.9, 10.4, 5.9)))):
            a, c = Vector(a), Vector(c)
            pts = [a.lerp(c, i / 18) - Vector((0, 1.5 * (i / 18) * (1 - i / 18), 0)) for i in range(19)]
            b.d.path(pts, 0.008, 4, 'Rope', (False, False), False)
            for i in range(1, 18):
                p, d = pts[i], (c - a).normalized() * 0.1
                f = [p - d, p + d, p + d * 0.9 - Vector((0, 0.26, 0)), p - Vector((0, 0.18, 0)), p - d * 0.9 - Vector((0, 0.26, 0))]
                for lado in (1, -1): vira(b.d, [w + Vector((-d.z, 0, d.x)) * 0.03 * lado for w in f], cores[(i + k_) % 6], Vector((-d.z, 0, d.x)) * lado)
    o.depois.append(enfeites)


def refeitorio(o, s):
    h = s['hall']
    h.canto('planta_vaso', 'no')
    h.encosta('boia_navio', 'l', 1.2, y=1.3)
    h.encosta('planta_navio', 'o', -0.2, y=1.3)
    h.encosta('cartaz_navio', 'l', 5.2, y=1.25, semente=2)
    h.encosta('sino_bordo', 'o', 1.2, y=1.7)
    h.encosta('corrimao_navio', 'o', -3.2, y=0.93)
    h.poe('malas', 12.6, 5.2, 30)
    lampadas(h, (10.9, 3.0), (9.1, -3.4))
    alerta(h, ('o', -2.0), alcance=6, forca=1.4)
    h.encosta(letreiro('SALÃO DE BAILE', 2.0, 0.42, 'ClothNavy', 'Brass', 'Brass'), 'o', 2.6, y=2.95)
    h.encosta(letreiro('REFEITÓRIO', 2.0, 0.42, 'ClothNavy', 'Brass', 'Brass'), 'l', 3.0, y=3.1)
    r = s['refeitorio']
    coisas = ('prato', 'caneca', 'marmita', 'garrafas', 'jarro')
    for i, (x, z) in enumerate(((17.3, -4.4), (17.3, -1.6), (17.3, 1.2), (17.3, 4.4), (19.9, -1.0), (19.9, 1.2))):
        r.poe('mesa_bordo', x, z, 0, semente=i)
        for j, u in enumerate((-0.5, 0.45)): r.item_em = o.item(r, coisas[(i + j * 2) % 5], x + u, r.y + 0.765, z + (0.12 if j % 2 else -0.1), 30 * j, livre=True)
    lampadas(r, (16.4, -2.6), (19.6, -2.6), (17.8, 2.8))
    r.encosta('extintor', 'l', 0.0, y=0.9)
    r.encosta('geladeira', 'l', -5.4 + 0.2)
    r.saque(20.6, 4.9, 'Kitchen', 0.6)
    r.saque(15.0, -3.6, 'General', 0.6)
    r.posto(15.2, 0.6, 90, 'guarda', 9)
    k = s['cozinha']
    k.poe('fogao_industrial', 24.6, -1.2, 180)
    k.poe('mesa_cozinha', 24.6, 0.6)
    k.encosta('pia_inox', 's', 23.4)
    k.encosta('armario_cozinha_baixo', 's', 25.2)
    k.encosta('armario_cozinha_baixo', 's', 26.2, semente=1)
    k.encosta('geladeira', 'l', -3.8)
    k.encosta('panelas_parede', 'l', -0.8, y=1.5)
    k.encosta('prateleira_parede', 'l', 0.8, y=1.4)
    k.encosta('prateleira_bordo', 'o', 0.0)
    lampadas(k, (24.6, -2.6), (24.6, 2.6))
    k.caixa_saque('mercado', 'n', 24.7)
    k.saque(26.2, -1.8, 'Kitchen', 0.6)
    b = s['hall_b2']
    b.encosta('arca_coletes', 'n', 31.4)
    b.encosta('cartaz_navio', 'o', -0.6, y=1.3)
    b.encosta('corrimao_navio', 'o', -3.0, y=0.93)
    alerta(b, ('o', -4.6), alcance=6, forca=1.4)
    b.encosta('boia_navio', 'l', 1.2, y=1.3)
    b.encosta('extintor', 'o', 1.6, y=0.9)
    lampadas(b, (30.0, 2.6), (28.3, -3.6))


def andar3(o, s):
    q = s['corredor3']
    lampadas(q, (1.4, 0), (6.2, 0))
    q.encosta('quadro_c', 'n', 2.6, y=1.4)
    q.encosta('corrimao_navio', 's', 3.7, y=0.93)
    q.encosta('extintor', 'n', 1.2, y=0.9)
    q.encosta('cartaz_navio', 'n', 4.0, y=1.3)
    c = s['capitao']
    c.encosta('cama_camarote', 's', 0.7)
    c.encosta('criado_mudo', 's', 1.9)
    m = c.encosta('mesa_escritorio', 'n', 2.25, semente=1)
    senta(c, m, 'cadeira_bordo')
    o.sobre(m, 'maquina_escrever', -0.3, 0.0)
    o.sobre(m, 'luminaria_mesa', 0.55, -0.1)
    c.encosta('cofre_pequeno', 'l', 5.5)
    c.encosta('estante_livros', 'l', 3.6)
    c.encosta('globo', 's', 3.9)
    c.poe('tapete_grande', 2.4, 3.9)
    c.caixa_saque('policia', 's', 2.9)
    lampadas(c, (3.0, 3.8), alcance=9)
    c.saque(4.4, 2.6 + 0.2, 'Office', 0.5)
    r = s['radio']
    m = r.encosta('mesa_escritorio', 'l', -3.6)
    o.sobre(m, 'radio_mesa', -0.2, 0.0)
    senta(r, m)
    r.encosta('rack_servidor', 'l', -5.3)
    r.canto('arquivo_aco', 'so', 's')
    lampadas(r, (1.0, -3.8))
    r.saque(0.4, -3.0, 'Office', 0.5)
    l = s['luxo']
    l.encosta('cama_camarote', 'l', -4.6, semente=1)
    l.encosta('comoda', 'o', -4.4)
    l.canto('malas', 'so', 's')
    l.caixa_saque('roupas', 'o', -2.7)
    lampadas(l, (5.9, -3.6))
    h = s['hall3']
    h.encosta('cartaz_navio', 'l', 5.2, y=1.25)
    h.poe('malas', 12.4, 5.2, 15)
    h.poe('mala_aberta', 9.2, 5.0, 150)
    h.encosta('corrimao_navio', 'o', -4.8, y=0.93)
    alerta(h, ('o', -3.6), alcance=6, forca=1.4)
    h.encosta('boia_navio', 'o', 3.0, y=1.3)
    lampadas(h, (10.9, 3.0), (9.1, -3.4))
    h.posto(11.4, 3.2, 180, 'guarda', 9)
    e = s['enfermaria']
    for i, z in enumerate((-4.5, -2.3)): e.encosta('leito_bordo', 'o', z, semente=i)
    e.poe('maca', 16.4, 1.0)
    e.encosta('prateleira_bordo', 'l', -1.4, semente=1)
    e.encosta('bancada_pia', 'n', 18.6)
    e.poe('carrinho_lab', 17.9, -2.0, 90)
    e.caixa_saque('farmacia', 'n', 15.2)
    lampadas(e, (16.9, -3.0), (16.9, 2.8), cor='LabWhite')
    e.saque(18.4, 0.0, 'Pharmacy', 0.6)
    e.saque(17.0, -4.8, 'Pharmacy', 0.6)
    e.posto(18.4, 3.0, -100, 'guarda', 8)


def comando(o, s):
    p = s['ponte']
    for z in (-3.9, 3.9): p.poe('console_ponte', 0.75, z, 90)
    p.poe('timao', 1.7, 0.0, 90)
    p.poe('telegrafo', 1.2, -1.6, 90)
    p.poe('poltrona', 5.2, -3.4, -90)
    p.caixa_saque('militar', 'l', -3.6)
    p.poe('radar_ponte', 1.0, 2.0 - 0.1, 90)
    p.poe('mesa_cartas', 5.6, 0.2, -90)
    m = p.encosta('mesa_escritorio', 'l', -1.9)
    o.sobre(m, 'radio_mesa', 0.1, 0.0)
    p.encosta('sino_bordo', 'l', 1.7, y=1.7)
    p.encosta('telefone_navio', 'l', 1.2, y=1.2)
    p.encosta('planta_navio', 'l', 0.0, y=1.3)
    p.encosta('relogio_parede', 'l', 0.0, y=2.4)
    p.encosta('extintor', 'l', -4.7, y=0.9)
    lampadas(p, (3.4, -2.8), (3.4, 2.8), yaw=90)
    p.saque(6.4, 5.0, 'Office', 0.5)
    p.saque(3.6, -4.8, 'Military', 0.6)
    p.posto(3.6, 1.4, -90, 'guarda', 8)
    p.posto(3.4, -1.6, 90, 'guarda', 8)
    h = s['hall4']
    h.encosta('corrimao_navio', 'o', -3.0, y=0.93)
    alerta(h, ('o', -4.6), alcance=6, forca=1.4)
    h.encosta('mapa_parede', 'o', 0.4, y=1.3)
    h.encosta('arquivo_aco', 'n', 8.8)
    lampadas(h, (10.9, 3.6), (9.1, -3.4))
    h.saque(12.2, 0.6, 'Office', 0.5)


def fora(o, s):
    for n, lado, us in (('bordo_n', 's', (8.6, 18.75, 26.8)), ('bordo_s', 'n', (0.0 - 0.6, 11.2, 22.0, 29.0))):
        for u in us: s[n].encosta('lampada_bordo', lado, u, y=2.5, cor='LureGlow', alcance=9, forca=1.8)
    for n, lado, us in (('bordo_n', 's', (2.3, 13.4)), ('bordo_s', 'n', (2.3, 21.85)), ('barcos_n', 's', (9.2 + 3.2, 16.8)), ('barcos_s', 'n', (3.4, 16.8))):
        for u in us: s[n].encosta('boia_navio', lado, u, y=1.3)
    s['barcos_n'].encosta('arca_coletes', 's', 14.4)
    s['barcos_s'].encosta('arca_coletes', 'n', 12.0)
    for n, lado, u in (('barcos_n', 's', 8.4), ('barcos_s', 'n', 8.0)): s[n].encosta('lampada_bordo', lado, u, y=2.3, cor='LureGlow', alcance=9, forca=1.8)
    l = s['lido']
    for i, (x, z, g) in enumerate(((23.0, -6.6, 0), (25.8, -6.7, -4), (28.0, 6.6, 186), (30.8, 6.6, 182))): l.poe('espreguicadeira', x, z, g, semente=i)
    l.poe('mesa_centro', 28.0, 1.8, 90)
    l.encosta('lampada_bordo', 'o', -5.4, y=2.3, cor='LureGlow', alcance=11, forca=2.0)
    s['piscina'].luz(3.6 + 21, 0.35, 0, 'LumeTeal', 8, 1.8)
    l.saque(28.0, -2.6, 'Outdoor', 0.7)
    s['piscina'].saque(25.4, 2.6, 'General', 0.6)
    l.posto(28.2, 3.4, 90, 'guarda', 10)
    p = s['conves_proa']
    p.poe('caixa_carga', -21.6, 4.6, 14)
    p.poe('caixa_carga', -20.6, 5.3, -20)
    p.poe('tambores_tres', -8.6, 6.6, 8)
    p.poe('caixas_militares', -5.4, -6.4, 90)
    p.saque(-17.0, -6.2, 'General', 0.8)
    p.saque(-2.6, 4.8, 'Military', 0.7)
    p.posto(-16.6, 5.6, 60, 'guarda', 14)
    p.posto(-8.0, -7.9 + 0.3, -90, 'guarda', 14)
    q = s['popa']
    q.poe('caixa_carga', 34.6, -4.6, 20)
    q.saque(35.8, -1.2, 'Fishing', 0.7)
    q.posto(35.6, 1.6, 90, 'guarda', 10)
    k = s['paiol']
    k.encosta('prateleira_bordo', 'o', -3.4)
    k.encosta('arca_coletes', 'o', 2.2)
    k.encosta('caixa_carga', 's', -31.4)
    lampadas(k, (-31.8, 0), nome='lampada_porao')
    k.encosta('bobina_cabo', 'n', -33.1)
    k.saque(-31.0, 3.4, 'Fishing', 0.7)
    k.saque(-32.6, -4.2, 'Tools', 0.6)
    s['castelo'].saque(-31.0, 1.6, 'Hunting', 0.7)
    s['castelo'].posto(-31.0, -1.8, -90, 'guarda', 10)
    t = o.corpos[1]
    t.salas['mirante'].saque(-2.0, 1.2, 'Hunting', 0.5)
    for som_, x, y, z, longe, forca in (('GalleonCreak', -12, 1, 0, 30, 0.5), ('SteelCreak', 6, 2, 0, 26, 0.45), ('GeneratorBigLoop', 5, 0, 0, 20, 0.3), ('WaveBreak', -10, -2, -12, 40, 0.4), ('WaveBreak', 26, -2, -12, 40, 0.4), ('PoolEcho', 24.6, 10.5, 0, 12, 0.25), ('RoofWind', 17, 21, 0, 22, 0.35), ('OldPump', 11, 0, -5, 14, 0.25)): o.ponto(None, 'som', som_, x, y, z, 0, longe, forca)


def interior(o, s):
    for f in (porao, maquinas, popaBaixo, cabines, salao, refeitorio, andar3, comando, fora): f(o, s)
