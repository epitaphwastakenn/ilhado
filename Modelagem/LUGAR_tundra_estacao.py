from LUGAR_ilha_naval_kit import *
from LUGAR_mer_kit import lampadaFora
import LUGAR_ilha_naval_kit as naval_
from OFICINA_acervo_tundra_neve import neve_peitoris
from OFICINA_chao import Chao, pisosDeChao
from OFICINA_rocha import escava, onda, suave
from OFICINA_natureza import manchado
from ABISMO_base import area
from OFICINA_acervo_cidade_civico import leve
import ZM_molde, OFICINA
import OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_mato, OFICINA_acervo_cidade_jukebox, OFICINA_acervo_cidade_ordem, OFICINA_acervo_cidade_rua, OFICINA_acervo_cidade_saude, OFICINA_acervo_tundra_estacao

for modulo_ in (OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_mato, OFICINA_acervo_cidade_rua, OFICINA_acervo_cidade_saude):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

alto_, laje_, hangarY, fundoY, meioY = 3.0, 0.4, 0.1, -9.1, -4.5
pistaZ, meiaPista, meiaLargura = -48.0, 74.0, 8.0
laranja, branco, aco, claro_ = 'JumpOrange', 'EyeWhite', 'SteelGrayDark', 'SteelGrayLight'
gelos = ('Ice', 'GlacierIce', 'IceDark')
sonda_ = (24.0, -12.0)
hall = (14.0, 34.0, -20.0, -4.0)

pisosDeChao['te_batida'] = dict(ordem=5, alto=0.05, tons=('SnowShadow',), macia=0.8)
pisosDeChao['te_pista'] = dict(ordem=6, alto=0.05, tons=('SnowMid', 'SnowMid', 'SnowShadow'), malha=('fiada', 6.0, 4.0), beira=(('Snow', 0.6),))
liso_te = dict(raros=(branco,), fiada=1.6, pedra=(1.6, 3.2), tinta=0.0, relevo=0.0, alto=0.02, topo=aco, moldura=aco, vao=claro_)
estilos['te_laranja'] = dict(liso_te, base=laranja, tons=(laranja,), raros=(laranja,), juntas=(2.4, 0, 0.07, 0.03, 'HullRed'))
estilos['te_branco'] = dict(liso_te, base=branco, tons=(branco,), juntas=(2.4, 0, 0.07, 0.03, claro_))
estilos['te_tubo'] = dict(liso_te, base='WinterShade', tons=('WinterShade',), raros=('WinterShade',))
estilos['te_barra'] = dict(liso_te, base=aco, tons=(aco,), raros=(aco,))
estilos['te_ondulado'] = dict(liso_te, base='LabTeal', tons=('LabTeal',), raros=('LabTeal',), juntas=(0.8, 0, 0.1, 0.05, 'VerdigrisDark'))
estilos['te_gelo'] = dict(liso_te, base='Ice', tons=('Ice', 'GlacierIce'), raros=('GlacierIce',), topo='GlacierIce', moldura=aco, vao='GlacierIce')
for nome_, baixo_ in (('te_sala', 'PlankLight'), ('te_lab', 'LabTeal'), ('te_quarto', 'BossReserved05'), ('te_verde', 'TrinitLight'), ('te_ceu', 'DeepBlue'), ('te_obra', laranja)): parede(nome_, 'DeepPale' if nome_ == 'te_verde' else branco if nome_ != 'te_ceu' else 'BossReserved05', baixo_, 1.1)
pisos.update({
    'te_borracha': dict(lado=(1.2, 1.2), xadrez=('LeadGray', aco), falta=0.0),
    'te_madeira': dict(lado=(2.4, 0.3), tons=('PlankLight', 'WoodLight', 'LogEnd'), chance=1.0),
    'te_claro': dict(lado=(1.2, 1.2), xadrez=('WinterShade', 'DeepPale'), falta=0.0),
    'te_grade': dict(lado=(1.2, 1.2), tons=(aco, 'MetalPlateDark'), chance=1.0),
    'te_neve': dict(lado=(3.0, 3.0), tons=('SnowMid',), chance=0.0),
    'te_gelo': dict(lado=(2.0, 2.0), tons=('GlacierIce',), chance=0.0)})
cor_piso.update(te_borracha='LeadGray', te_madeira='PlankLight', te_claro='WinterShade', te_grade=aco, te_neve='SnowMid', te_gelo='GlacierIce')
borda_piso.update(te_borracha=laranja, te_madeira='PlankDark', te_claro='LabTeal', te_grade='Hazard', te_neve='SnowMid', te_gelo='GlacierIce')

vidraca = dict(tipo='janela_navio', cor=aco, cor_dentro=claro_)
larga = dict(tipo='janela_reta', cor=aco, cor_dentro=claro_)
passa = dict(tipo='vao')
metal = dict(folha='ferro', cor=aco, cor_dentro=claro_)
teto_ = dict(teto=branco, laje=laje_, cobre=0.4)


def luzes(s, *pts, **op): naval_.luzes(s, *pts, **dict(op, nome='te_calha'))


def anelDe(x0, x1, z0, z1, y, e=0.0, r=0.12, n=1):
    x0, x1, z0, z1 = x0 + e, x1 - e, z0 + e, z1 - e
    saida = []
    for cx_, cz_, a0 in ((x1 - r, z1 - r, 0), (x0 + r, z1 - r, 90), (x0 + r, z0 + r, 180), (x1 - r, z0 + r, 270)): saida += [Vector((cx_ + math.cos(math.radians(a0 + 90 * q / n)) * r, y, cz_ + math.sin(math.radians(a0 + 90 * q / n)) * r)) for q in range(n + 1)]
    return saida


def loft(k, aneis, cor, topo=True, fundo=False):
    centro = sum(aneis[0], Vector()) / len(aneis[0])
    for i, (a, c) in enumerate(zip(aneis, aneis[1:])):
        for q in range(len(a)):
            j = (q + 1) % len(a)
            f = (a[q], a[j], c[j], c[q])
            m = sum(f, Vector()) / 4
            e = (a[j] - a[q])
            n = Vector((e.z, 0, -e.x))
            if n.dot(m - Vector((centro.x, m.y, centro.z))) < 0: n = -n
            n = n.normalized() * max(0.02, abs(c[0].y - a[0].y)) + Vector((0, 1 if c[0].y >= a[0].y else -1, 0)) * 0.6 * ((a[0] - Vector((centro.x, a[0].y, centro.z))).length - (c[0] - Vector((centro.x, c[0].y, centro.z))).length)
            vira(k, f, cor(i, q) if callable(cor) else cor, n)
    if topo: vira(k, aneis[-1], cor(len(aneis) - 2, 0) if callable(cor) else cor, (0, 1 if aneis[-1][0].y >= aneis[0][0].y else -1, 0))
    if fundo: vira(k, aneis[0], cor(0, 0) if callable(cor) else cor, (0, -1 if aneis[-1][0].y >= aneis[0][0].y else 1, 0))


def neve(b, x0, x1, z0, z1, y, h=0.26, e=0.1, camada='k'):
    r = min(0.7, (x1 - x0) * 0.4, (z1 - z0) * 0.4)
    loft(getattr(b, camada), [anelDe(x0, x1, z0, z1, y + h * v, e + s, max(0.05, r - s), 3) for s, v in ((0.0, 0.0), (0.03, 0.45), (0.14, 0.8), (0.34, 1.0))], 'Snow')


def pingentes(b, a, c, y, semente, passo=0.42):
    rng = random.Random(semente)
    L = math.dist(a, c)
    for i in range(int(L / passo)):
        if rng.random() < 0.45: continue
        t, comp = (i + rng.random()) * passo / L, rng.uniform(0.12, 0.46)
        x, z = a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t
        b.d.tube((x, y + 0.05, z), (x + 0.01, y - comp, z), 0.035, 0.004, 5, 'GlacierIce')


def casca(b, x0, x1, z0, z1, topo, cor, base=None, sai=0.75, alto=0.55, comNeve=True, semente=1, gelo=True):
    k = b.k
    loft(k, [anelDe(x0, x1, z0, z1, topo - 0.12, -0.07), anelDe(x0, x1, z0, z1, topo + 0.04, -0.07), anelDe(x0, x1, z0, z1, topo + 0.06, 0.02), anelDe(x0, x1, z0, z1, topo + alto, sai)], lambda i, q: aco if i == 0 else cor, fundo=True)
    b.casco([tuple(p) for a in (anelDe(x0, x1, z0, z1, topo), anelDe(x0, x1, z0, z1, topo + alto, sai)) for p in a])
    if comNeve: neve(b, x0 + sai * 0.55, x1 - sai * 0.55, z0 + sai * 0.55, z1 - sai * 0.55, topo + alto * 0.72, 0.42)
    if base is not None:
        loft(k, [anelDe(x0, x1, z0, z1, base + 0.05, -0.05), anelDe(x0, x1, z0, z1, base - 0.06, -0.05), anelDe(x0, x1, z0, z1, base - 0.32, sai * 0.9)], lambda i, q: aco)
    if gelo:
        for i, (a, c) in enumerate((((x0, z0 - 0.05), (x1, z0 - 0.05)), ((x0, z1 + 0.05), (x1, z1 + 0.05)), ((x0 - 0.05, z0), (x0 - 0.05, z1)), ((x1 + 0.05, z0), (x1 + 0.05, z1)))): pingentes(b, a, c, topo - 0.1, semente * 9 + i)


def modulo(o, nome, x0, x1, z0, z1, topo, cor, fora, te=0.4, pernas=(), numero=None):
    c = o.corpo(nome, 0, 0, 0, fora=fora, te=te, moderno=True, cor_soco=aco)
    c.caixaFora = (x0, x1, z0, z1)
    o.depois.append(lambda: casca(bloco(nome + '_casca'), x0, x1, z0, z1, topo, cor, alto_ - laje_, semente=len(nome)))
    for x, z in pernas: o.poe('te_perna', x, z, 0, y=0, livre='a cabeça da perna encaixa na barriga do módulo que ela segura')
    return c


def tubo_(o, nome, partes, pernas=(), janelas=()):
    c = o.corpo(nome, 0, 0, 0, fora='te_tubo', te=0.3, moderno=True)
    salas = [c.sala(nome + '_%d' % i, *q, alto_, 2.75, piso='te_borracha', parede='te_obra', **teto_) for i, q in enumerate(partes)]
    for s in salas:
        x0, x1, z0, z1 = s.caixa
        cx_, cz_ = s.centro
        L = max(x1 - x0, z1 - z0)
        for t in ((0,) if L < 9 else (-L / 4, L / 4)): s.teto('te_calha', cx_ + (t if x1 - x0 > z1 - z0 else 0), cz_ + (t if z1 - z0 >= x1 - x0 else 0), 90 if x1 - x0 > z1 - z0 else 0, cor='PlasterCream', alcance=8, forca=1.5)
    for s in salas: conduites(s, 2.66, (claro_, laranja))
    for x, z in pernas: o.poe('te_perna', x, z, 0, y=0, livre='a cabeça da perna encaixa na barriga do corredor que ela segura')

    def faz():
        b = bloco(nome + '_casca')
        for i, s in enumerate(salas):
            x0, x1, z0, z1 = s.caixa
            ext = (x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3)
            casca(b, *ext, alto_ + 2.75 + 0.4, 'WinterShade', alto_ - laje_, 0.5, 0.36, semente=i + len(nome))
            longo = x1 - x0 > z1 - z0
            a, e = (x0, x1) if longo else (z0, z1)
            n = max(2, round((e - a) / 1.5))
            for q in range(n + 1):
                u = a + (e - a) * q / n
                for lado in (0, 1):
                    w = (ext[3] if lado else ext[2]) if longo else (ext[1] if lado else ext[0])
                    if any(abs(u - j) < 0.62 and lado == l for j, l in janelas): continue
                    fora_ = sorted((w, w + (0.09 if lado else -0.09)))
                    if c.em(*((u, alto_ + 1.2, w - (0.05 if lado else -0.05)) if longo else (w - (0.05 if lado else -0.05), alto_ + 1.2, u))) <= 0: continue
                    if longo: b.k.tijolo(u - 0.07, alto_ - 0.35, fora_[0], u + 0.07, alto_ + 3.05, fora_[1], aco)
                    else: b.k.tijolo(fora_[0], alto_ - 0.35, u - 0.07, fora_[1], alto_ + 3.05, u + 0.07, aco)
    o.depois.append(faz)
    return c


def nucleo(o):
    c = modulo(o, 'nucleo', -9.4, 9.4, 7.6, 24.4, 10.0, laranja, [(3.3, 'te_barra'), (6.0, 'te_laranja'), (6.45, 'te_branco'), (None, 'te_laranja')], pernas=[(x, z) for x in (-7.8, -2.6, 2.6, 7.8) for z in (9.2, 22.8)] + [(-7.8, 16), (7.8, 16)])
    r = c.sala('refeitorio', -9, 9, 8, 18, alto_, 6.6, piso='te_madeira', parede='te_sala', **teto_)
    z = c.sala('cozinha', -9, -1.2, 18.4, 24, alto_, 3.0, piso='te_claro', parede='te_lab', **teto_)
    v = c.sala('vestibulo', -0.8, 9, 18.4, 24, alto_, 3.0, piso='te_borracha', parede='te_sala', **teto_)
    m = c.sala('biblioteca', -9, 9, 18.4, 24, alto_ + 3.5, 3.1, piso='te_madeira', parede='te_sala', **teto_)
    c.vazio(-9, 9, 18, 18.4, alto_ + 3.5, alto_ + 6.6, m)
    c.escada('refeitorio', 'biblioteca', 8.1, 12.6, 'n', 1.7, material='madeira', guarda='ferro')
    c.guardas.append(('ferro', [[Vector((-8.95, alto_ + 3.5, 18.1)), Vector((7.2, alto_ + 3.5, 18.1))]]))
    p = c.sala('patamar', -1.0, 3.8, 24.4, 27.2, alto_, ceu=True, piso='te_grade', laje=0.35)
    c.escada('fora', 'patamar', 1.4, 31.7, 's', 2.2, material='ferro', guarda='amarelo')
    c.parapeito(p, 1.0, 0.12, cor=laranja, lados='nlo')
    c.porta('vestibulo', 'fora', 'n', 1.4, 2.0, 2.5, folha='ferro', cor='HullRed', cor_dentro=claro_)
    c.porta('vestibulo', 'refeitorio', 's', 2.6, 2.0, 2.5, folha='ferro', cor='PlankDark', cor_dentro='PlankDark')
    c.porta('vestibulo', 'cozinha', 'o', 21.6, 1.4, 2.5, **metal)
    c.abre('cozinha', 'refeitorio', 's', -5.0, 2.4, 2.5, **passa)
    c.abre('vestibulo', 'fora', 'n', 6.6, 1.8, 2.45, **passa)
    c.abre('cozinha', 'fora', 'n', -5.8, 1.8, 2.45, **passa)
    c.abre('refeitorio', 'fora', 'l', 9.9, 1.8, 2.45, **passa)
    c.abre('refeitorio', 'fora', 'o', 12.6, 1.8, 2.45, **passa)
    for x in (-5.9, 0, 5.9): c.janela('refeitorio', 's', x, 5.0, 5.0, 0.8, **larga)
    for q in (9.6, 15.8): c.janela('refeitorio', 'o', q, 1.8, 1.6, 4.4, **vidraca)
    for q in (9.8, 12.6): c.janela('refeitorio', 'l', q, 1.8, 1.6, 4.4, **vidraca)
    for x in (-6.6, -2.2, 2.2, 6.6): c.janela('biblioteca', 'n', x, 2.4, 1.6, 0.9, **vidraca)
    for l in 'lo': c.janela('biblioteca', l, 21.4, 2.4, 1.6, 0.9, **vidraca)
    c.janela('cozinha', 'o', 21.2, 2.0, 1.2, 1.2, **vidraca)
    c.janela('cozinha', 'n', -2.9, 1.8, 1.2, 1.2, **vidraca)
    c.janela('vestibulo', 'l', 19.6, 1.4, 1.2, 1.2, **vidraca)
    for x in (-3.8, 2.4):
        t = r.poe('te_mesa_posta', x, 10.7, 0)
        for u in (-1.0, 0.0, 1.0):
            for s in (-1, 1): r.poe('te_cadeira', x + u + (0.12 if u and s > 0 else 0), 10.7 + s * (0.86 if (u + s + x) % 2 < 1 else 1.0), 0 if s < 0 else 180 + (14 if u == 1 else 0), semente=int(x > 0))
    r.poe('com_sinuca', 1.7, 14.9, 0)
    r.poe('lareira_suspensa', -6.6, 15.6, 0)
    r.poe('poltrona_sala', -4.5, 15.6, -90, semente=1)
    r.poe('poltrona_sala', -6.6, 13.2, 0, semente=1)
    r.encosta('te_estante', 'n', -2.9)
    r.encosta('relogio_parede', 'n', 0.6, 2.3)
    r.poe('com_tapete_grande', -6.2, 15.0, 90, semente=1)
    t = r.encosta('mesa_escritorio', 'n', -1.2)
    o.sobre(t, 'maquina_cafe', -0.4, 0)
    o.sobre(t, 'garrafa_termica', 0.1, 0)
    o.sobre(t, 'caneca_mer', 0.45, 0.1)

    def festa():
        b = bloco('nucleo_refeitorio')
        for i, (p, q) in enumerate((((-9.14, 8.9, 9.4), (9.14, 8.9, 16.4)), ((-9.14, 8.9, 16.6), (9.14, 8.9, 9.2)))):
            p, q = Vector(p), Vector(q)
            for w in (p, q): b.d.tijolo(min(w.x, w.x * 0.972), 8.8, w.z - 0.07, max(w.x, w.x * 0.972), 9.0, w.z + 0.07, aco)
            linha = [p.lerp(q, t / 24) - Vector((0, 1.0 * math.sin(math.pi * t / 24), 0)) for t in range(25)]
            for u, w in zip(linha, linha[1:]): b.d.tube(u, w, 0.014, None, 4, 'Rope', (False, False))
            d = (q - p).normalized()
            lado = d.cross(Vector((0, 1, 0)))
            for t in range(1, 24):
                m, cor = linha[t], (laranja, 'LabTeal', 'Hazard', 'HullRed', branco)[(t + i) % 5]
                tri = [m - d * 0.19, m + d * 0.19, m - Vector((0, 0.42, 0))]
                for sinal in (1, -1): vira(b.d, [v + lado * 0.004 * sinal for v in tri], cor, lado * sinal)
    o.depois.append(festa)
    for x, q in ((-3.8, 10.7), (2.4, 10.7), (-6.2, 16.0), (2.2, 15.0)): r.luz(x, 5.4, q, 'TorchGlow', 12, 2.3)
    r.saque(-1.0, 12.8, 'Kitchen')
    r.saque(5.6, 8.9, 'Kitchen')
    r.saque(5.4, 16.6, 'Living')
    r.posto(-0.8, 14.0, 180, 'convidado', 12)
    z.encosta('fogao_industrial', 's', -2.2)
    z.encosta('com_freezer', 's', -8.1)
    z.encosta('pia_inox', 'o', 20.9)
    z.encosta('geladeira', 'n', -8.4)
    z.encosta('geladeira', 'n', -7.6)
    z.poe('mesa_cozinha', -3.7, 20.7, 90)
    z.encosta('armario_cozinha_alto', 'l', 19.2, 1.5)
    z.saque(-5.0, 21.4, 'Kitchen')
    z.saque(-2.4, 22.8, 'Kitchen')
    luzes(z, (-5.0, 21.2), cor='PlasterCream')
    v.encosta('te_casacos', 'l', 21.6, semente=0)
    v.encosta('te_casacos', 's', 6.4, semente=1)
    v.encosta('banco_vestiario', 'n', 4.1)
    v.encosta('quadro_avisos', 'n', 4.1, 1.05)
    luzes(v, (1.6, 21.2), (6.4, 21.2), cor='PlasterCream')
    v.caixa_saque('roupas', 'o', 23.2)
    v.saque(4.4, 21.0, 'Clothing')
    m.encosta('te_estante', 'l', 23.3)
    m.encosta('te_estante', 'o', 19.4, semente=1)
    m.poe('mesa_mapa_mer', 6.0, 21.6, 90)
    m.poe('poltrona_sala', -7.6, 22.8, 135, semente=0)
    t = m.poe('mesa_escritorio', -4.4, 21.4, 180)
    senta(m, t)
    o.sobre(t, 'radio_mesa', -0.2, 0.0)
    m.poe('aero_telescopio', 2.2, 22.9, 0)
    m.poe('sofa', 0.2, 20.2, 180)
    m.poe('com_tapete', 0.2, 21.8)
    m.encosta('planta_vaso', 'n', 4.4)
    luzes(m, (-5, 21.2), (3, 21.2), cor='PlasterCream')
    m.saque(-2.0, 22.6, 'Office')
    m.saque(4.8, 20.0, 'Living')
    return c


def laboratorio(o):
    c = modulo(o, 'lab', 17.6, 34.4, 3.6, 20.4, 6.6, branco, [(3.3, 'te_barra'), (None, 'te_branco')], pernas=[(x, z) for x in (19.2, 26, 32.8) for z in (5.2, 18.8)] + [(19.2, 12), (32.8, 12)])
    a = c.sala('lab', 18, 28, 4, 20, alto_, 3.2, piso='te_claro', parede='te_lab', **teto_)
    q = c.sala('arquivo', 28.4, 34, 11.4, 20, alto_, 3.2, piso='te_grade', parede='te_gelo', **teto_)
    e = c.sala('exame', 28.4, 34, 4, 11, alto_, 3.2, piso='te_claro', parede='te_lab', **teto_)
    c.abre('lab', 'fora', 'o', 9.9, 1.8, 2.45, **passa)
    c.abre('lab', 'fora', 'n', 25.0, 1.8, 2.45, **passa)
    c.abre('lab', 'fora', 's', 22.0, 1.8, 2.45, **passa)
    c.porta('lab', 'arquivo', 'l', 15.2, 1.5, 2.5, **metal)
    c.abre('lab', 'exame', 'l', 7.6, 2.4, 2.6, **passa)
    for z in (6.0, 14.6, 17.8): c.janela('lab', 'o', z, 2.0, 1.3, 1.1, **vidraca)
    c.janela('lab', 's', 25.4, 3.0, 1.4, 1.1, **vidraca)
    c.janela('exame', 's', 31.2, 3.0, 1.4, 1.1, **vidraca)
    c.janela('exame', 'l', 7.6, 3.0, 1.4, 1.1, **vidraca)
    c.janela('lab', 'n', 21.0, 2.4, 1.3, 1.1, **vidraca)
    a.poe('te_serra_gelo', 21.6, 13.6, 90)
    t = a.poe('bancada_lab', 24.9, 14.0, 90)
    o.sobre(t, 'microscopio', -0.4, 0)
    o.sobre(t, 'bandeja_amostras', 0.4, 0)
    a.poe('cadeira_escritorio', 26.0, 13.4, -90)
    t = a.encosta('bancada_lab', 's', 25.4)
    o.sobre(t, 'centrifuga', -0.6, 0)
    o.sobre(t, 'osciloscopio', 0.5, 0)
    a.encosta('bancada_pia', 'n', 20.4)
    a.poe('carrinho_lab', 21.9, 16.8, 20)
    a.encosta('capela_exaustao', 'l', 11.6)
    a.encosta('te_testemunhos', 'l', 18.2)
    a.encosta('geladeira_lab', 's', 18.5)
    a.encosta('armario_vidro', 's', 19.6)
    a.encosta('rack_servidor', 'l', 9.7)
    luzes(a, (21.5, 7.4), (21.5, 13.4), (21.5, 18.0), (25.6, 10.6), (25.6, 16.4), alcance=9, forca=1.6)
    a.caixa_saque('farmacia', 'o', 12.4)
    for x, z, n in ((24.0, 9.8, 'Pharmacy'), (23.4, 17.4, 'Office'), (20.0, 7.4, 'Tools')): a.saque(x, z, n)
    t = a.poe('bancada_lab', 24.6, 8.7, 0)
    o.sobre(t, 'bandeja_amostras', 0.5, 0)
    o.sobre(t, 'pasta_papeis', -0.4, 0)
    a.posto(20.4, 6.9, -90, 'convidado', 11)
    for i, z in enumerate((13.2, 18.4)): q.encosta('te_testemunhos', 'l', z, semente=i)
    q.encosta('te_testemunhos', 'l', 15.8, semente=2)
    q.encosta('te_testemunhos', 'n', 30.0, semente=0)
    q.encosta('te_testemunhos', 's', 31.0, semente=1)
    q.poe('te_caixas', 31.0, 16.0, 90, semente=2)
    luzes(q, (30.6, 13.6), (30.6, 17.6), cor='LumeWhite', alcance=8, forca=1.8)
    q.saque(29.4, 18.2, 'Office')
    e.poe('te_bloco_gelo', 31.8, 7.6, -90)
    e.encosta('registrador', 's', 29.0)
    e.poe('microfone', 29.8, 9.5, 120)
    luzes(e, (29.6, 7.6), cor='LumeWhite', alcance=8, forca=1.4)
    e.luz(31.8, 1.8, 7.6, 'LumeCyan', 6, 2.2)
    e.saque(29.2, 10.2, 'Pharmacy')
    o.caixa(e, 'militar', 33.2, 10.2, 180)

    def escreve():
        b = bloco('lab_lousa')
        b.k.tijolo(29.9, alto_ + 1.1, 10.93, 32.5, alto_ + 2.3, 11.0, aco)
        b.k.tijolo(29.96, alto_ + 1.16, 10.915, 32.44, alto_ + 2.24, 10.935, 'DeepPale')
        for t, h, y, cor in (('PROFUNDIDADE: 3021 M', 0.16, 1.98, 'BossReserved02'), ('IDADE: MAIS VELHO QUE O GELO', 0.13, 1.7, 'BossReserved02'), ('ONTEM ESTAVA VIRADO PARA O OUTRO LADO', 0.12, 1.36, 'NadirRed')): escrita(b, t, 31.2, alto_ + y, 10.903, 180, h, cor, 'd', placa=(2.3, 0.3))
    o.depois.append(escreve)
    return c


def dormitorio(o):
    c = modulo(o, 'dormitorio', -34.4, -17.6, 3.6, 20.4, 6.6, laranja, [(3.3, 'te_barra'), (None, 'te_laranja')], pernas=[(x, z) for x in (-32.8, -26, -19.2) for z in (5.2, 18.8)] + [(-32.8, 12), (-19.2, 12)])
    p = c.sala('corredor', -34, -18, 11.4, 13.8, alto_, 3.0, piso='te_borracha', parede='te_quarto', **teto_)
    d1 = c.sala('quarto_1', -34, -26.4, 4, 11, alto_, 3.0, piso='te_madeira', parede='te_quarto', **teto_)
    d2 = c.sala('quarto_2', -26, -18, 4, 11, alto_, 3.0, piso='te_madeira', parede='te_quarto', **teto_)
    e = c.sala('enfermaria', -34, -27.6, 14.2, 20, alto_, 3.0, piso='te_claro', parede='te_lab', **teto_)
    j = c.sala('jogos', -27.2, -22.4, 14.2, 20, alto_, 3.0, piso='te_madeira', parede='te_sala', **teto_)
    w = c.sala('banho', -22, -18, 14.2, 20, alto_, 3.0, piso='te_claro', parede='azulejo', **teto_)
    c.abre('corredor', 'fora', 'l', 12.6, 1.8, 2.45, **passa)
    c.porta('corredor', 'fora', 'o', 12.6, 1.5, 2.5, folha='ferro', cor='HullRed', cor_dentro=claro_)
    c.porta('quarto_1', 'corredor', 'n', -29.4, 1.4, 2.5, **metal)
    c.porta('quarto_2', 'corredor', 'n', -22.0, 1.4, 2.5, **metal)
    c.porta('enfermaria', 'corredor', 's', -30.8, 1.4, 2.5, **metal)
    c.porta('banho', 'corredor', 's', -20.0, 1.3, 2.5, **metal)
    c.abre('corredor', 'jogos', 'n', -24.8, 2.8, 2.6, **passa)
    c.abre('jogos', 'fora', 'n', -24.8, 1.8, 2.45, **passa)
    s = c.sala('saida', -37.4, -34.4, 11.2, 14.0, alto_, ceu=True, piso='te_grade', laje=0.35)
    c.escada('fora', 'saida', -35.9, 18.5, 's', 1.7, material='ferro', guarda='amarelo')
    c.parapeito(s, 1.0, 0.12, cor=laranja, lados='nso')
    for x in (-31.8, -28.4): c.janela('quarto_1', 's', x, 1.8, 1.3, 1.1, **vidraca)
    for x in (-24.0, -20.4): c.janela('quarto_2', 's', x, 1.8, 1.3, 1.1, **vidraca)
    c.janela('enfermaria', 'o', 17.2, 2.4, 1.3, 1.1, **vidraca)
    c.janela('enfermaria', 'n', -30.8, 2.4, 1.3, 1.1, **vidraca)
    c.janela('banho', 'l', 18.0, 1.4, 0.9, 1.6, **vidraca)
    c.janela('quarto_2', 'l', 7.4, 2.0, 1.3, 1.1, **vidraca)
    for i, z in enumerate((5.3, 7.9)): d1.encosta('te_beliche', 'o', z, semente=i)
    d1.encosta('te_beliche', 'l', 6.0, semente=2)
    t = d1.encosta('mesa_escritorio', 's', -29.9)
    senta(d1, t)
    o.sobre(t, 'luminaria_mesa', 0.5, -0.1)
    o.sobre(t, 'caneca_mer', -0.4, 0)
    d1.encosta('armario_vestiario', 'n', -32.8)
    d1.encosta('armario_vestiario', 'n', -31.8, semente=1)
    d1.poe('com_tapete', -30.0, 7.4, 90)
    luzes(d1, (-30.2, 7.6), cor='PlasterCream')
    d1.saque(-28.0, 9.4, 'Bedroom')
    d1.saque(-31.0, 9.6, 'Clothing')
    d2.encosta('te_beliche', 'o', 5.3, semente=0)
    d2.encosta('te_beliche', 'o', 7.9, semente=2)
    t = d2.encosta('mesa_escritorio', 's', -22.2)
    senta(d2, t)
    o.sobre(t, 'com_radio', -0.3, 0)
    d2.encosta('comoda_espelho', 'l', 9.6)
    d2.encosta('armario_vestiario', 'n', -24.6)
    d2.poe('com_tapete', -21.6, 7.6, 0)
    luzes(d2, (-21.8, 7.6), cor='PlasterCream')
    d2.caixa_saque('roupas', 'l', 5.4)
    d2.saque(-20.2, 9.0, 'Bedroom')
    d2.posto(-22.4, 8.4, 0, 'convidado', 9)
    e.encosta('maca', 'n', -32.6)
    e.encosta('armario_remedios', 'l', 18.9)
    e.encosta('armario_remedios', 'l', 17.7)
    e.poe('suporte_soro', -31.1, 19.3, 0)
    t = e.encosta('mesa_escritorio', 'o', 15.2)
    senta(e, t)
    e.poe('mesa_instrumentos', -31.1, 18.2, 0)
    luzes(e, (-30.8, 17.0))
    e.caixa_saque('farmacia', 'l', 15.6)
    e.saque(-29.2, 19.2, 'Pharmacy')
    e.saque(-32.8, 17.0, 'Pharmacy')
    j.encosta('bl_flipper', 'l', 16.2)
    j.encosta('rack_tv', 'o', 17.4)
    j.poe('poltrona_sala', -23.0, 18.5, -90, semente=0)
    luzes(j, (-24.8, 17.2), cor='PlasterCream')
    j.saque(-26.2, 18.9, 'Living')
    w.encosta('chuveiro_box', 'n', -21.4)
    w.encosta('chuveiro_box', 'n', -20.3)
    w.encosta('vaso_sanitario', 'l', 15.4)
    w.encosta('vaso_sanitario', 'l', 16.6)
    w.encosta('pia_banheiro', 'o', 16.6, 0.43)
    w.encosta('pia_banheiro', 'o', 15.8, 0.43)
    luzes(w, (-20.2, 17.0), alcance=7)
    w.saque(-18.8, 19.2, 'Bathroom')
    luzes(p, (-30.6, 12.6), (-26.0, 12.6), (-21.4, 12.6), yaw=90, cor='PlasterCream', alcance=7)
    p.posto(-25.0, 12.6, 90, 'convidado', 12)
    return c


def estufa(o):
    c = o.corpo('estufa', 0, 0, 0, fora=[(3.3, 'te_barra'), (None, 'te_branco')], te=0.4, moderno=True)
    x0, x1, z0, z1, topo = -32.0, -16.0, 29.0, 39.0, 5.8
    for x in (-30.6, -24, -17.4):
        for z in (30.4, 37.6): o.poe('te_perna', x, z, 0, y=0, livre='a cabeça da perna encaixa na barriga do módulo que ela segura')
    s = c.sala('estufa', x0, x1, z0, z1, alto_, 2.8, piso='te_claro', parede='te_verde', laje=laje_, cobre=0)
    c.abre('estufa', 'fora', 's', -24.8, 1.8, 2.45, **passa)
    c.abre('estufa', 'fora', 'l', 34.0, 1.8, 2.45, **passa)
    for x in (-29.6, -24.0, -18.4): c.janela('estufa', 'n', x, 3.6, 1.5, 0.9, **larga)
    for x in (-29.4, -20.2): c.janela('estufa', 's', x, 3.6, 1.5, 0.9, **larga)
    c.janela('estufa', 'o', 34.0, 4.4, 1.5, 0.9, **larga)
    for x, z, i in ((-30.0, 32.0, 0), (-30.0, 36.0, 1), (-27.4, 32.0, 2), (-27.4, 36.0, 0), (-20.6, 36.0, 1), (-19.6, 32.2, 2)): s.poe('te_hidroponia', x, z, 90, semente=i)
    s.poe('bancada_pia', -24.6, 38.4, 180)
    s.poe('te_cadeira', -24.4, 35.2, 160)
    s.luz(-28.7, 2.6, 34, 'BlossomPink', 9, 1.8)
    s.luz(-20.4, 2.6, 34, 'BlossomPink', 9, 1.8)
    s.luz(-24.6, 3.4, 34, 'PlasterCream', 11, 1.8)
    s.saque(-24.0, 32.6, 'Kitchen')
    s.saque(-17.0, 38.2, 'Pharmacy')
    o.caixa(s, 'mercado', -17.0, 30.0, -90)

    def faz():
        b = bloco('estufa_vidro')
        X0, X1, Z0, Z1 = x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4
        loft(b.k, [anelDe(X0, X1, Z0, Z1, alto_ - laje_ + 0.05, -0.05), anelDe(X0, X1, Z0, Z1, alto_ - laje_ - 0.06, -0.05), anelDe(X0, X1, Z0, Z1, alto_ - laje_ - 0.32, 0.66)], aco)
        n, meio, meia, sobe = 10, (Z0 + Z1) / 2, (Z1 - Z0) / 2 - 0.12, 3.0
        arco = [(meio - math.cos(math.pi * i / n) * meia, topo + 0.14 + math.sin(math.pi * i / n) * sobe) for i in range(n + 1)]
        for u0, u1, v0, v1 in ((X0 - 0.06, X1 + 0.06, Z0 - 0.06, Z0 + 0.4), (X0 - 0.06, X1 + 0.06, Z1 - 0.4, Z1 + 0.06), (X0 - 0.06, X0 + 0.4, Z0 + 0.4, Z1 - 0.4), (X1 - 0.4, X1 + 0.06, Z0 + 0.4, Z1 - 0.4)): b.k.tijolo(u0, topo, v0, u1, topo + 0.16, v1, laranja)
        m = 8
        xs = [X0 + 0.12 + (X1 - X0 - 0.24) * i / m for i in range(m + 1)]
        for i, x in enumerate(xs):
            for a, e in zip(arco, arco[1:]): b.k.tube((x, a[1], a[0]), (x, e[1], e[0]), 0.075 if i % 2 == 0 else 0.045, None, 6, laranja if i % 2 == 0 else branco)
        for q in range(1, n): b.d.tube((xs[0], arco[q][1], arco[q][0]), (xs[-1], arco[q][1], arco[q][0]), 0.032, None, 5, branco)
        for a, e in zip(arco, arco[1:]):
            fora_ = Vector((0, (a[1] + e[1]) / 2 - topo, (a[0] + e[0]) / 2 - meio))
            for u, w in zip(xs, xs[1:]): vira(b.v, ((u, a[1], a[0]), (w, a[1], a[0]), (w, e[1], e[0]), (u, e[1], e[0])), 'Glass', fora_)
            b.casco([(x, y + s, z) for x in (xs[0], xs[-1]) for z, y in (a, e) for s in (0, 0.1)])
        for x, d in ((xs[0], -1), (xs[-1], 1)):
            vira(b.v, [(x, y, z) for z, y in arco], 'Glass', (d, 0, 0))
            for q in (2, 4, 5, 6, 8): b.k.tube((x, topo + 0.1, arco[q][0]), (x, arco[q][1], arco[q][0]), 0.045, None, 6, branco)
            b.casco([(x + s, y, z) for s in (0, d * 0.06) for z, y in arco])
        topoNeve = [(z, y) for z, y in arco[3:n - 2]]
        for i, (u, w) in enumerate(((xs[0] - 0.1, xs[3]), (xs[5], xs[8] + 0.1))):
            linhas = []
            for x, h in ((u, 0.03), (u + 0.25, 0.16), ((u + w) / 2, 0.24), (w - 0.25, 0.15), (w, 0.03)): linhas.append([Vector((x, y + 0.06, z)) for z, y in topoNeve] + [Vector((x, y + 0.07 + h * math.sin(math.pi * (q + 0.35) / (len(topoNeve) - 0.3)), z)) for q, (z, y) in reversed(list(enumerate(topoNeve)))])
            k = len(linhas[0])
            for a, e in zip(linhas, linhas[1:]):
                c0 = sum(a + e, Vector()) / (2 * k)
                for q in range(k):
                    f = (a[q], a[(q + 1) % k], e[(q + 1) % k], e[q])
                    vira(b.k, f, 'Snow', sum(f, Vector()) / 4 - c0 + Vector((0, 0.3 if q >= len(topoNeve) else -0.3, 0)))
            vira(b.k, linhas[0], 'Snow', (-1, 0, 0))
            vira(b.k, linhas[-1], 'Snow', (1, 0, 0))
    o.depois.append(faz)
    o.excecao('VAO', -24, 6.0, 34, 14, 'telhado de vidro em arco sobre moldura laranja')
    return c


def observatorio(o):
    t = o.torre('cupula', 25, 34, fora=[(3.3, 'te_barra'), (6.4, 'te_branco'), (None, 'te_laranja')], te=0.45, n=16, moderno=True)
    r = 6.4
    s = t.disco('planetario', r, alto_, 3.5, piso='te_madeira', parede='te_ceu', **teto_)
    m = t.disco('mirante', r + 0.45, alto_ + 3.95, ceu=True, piso='te_borracha', laje=0.45)
    t.parapeito(m, 0.9, 0.45, cor=branco)
    fim = t.curva('planetario', 'mirante', 22.5, 1, 1.5, 'ferro', 'ferro')
    t.abre('planetario', 'fora', 180, None, 1.8, 2.45, **passa)
    t.abre('planetario', 'fora', 270, None, 1.8, 2.45, **passa)
    for a in (135, 225, 315): t.janela('planetario', a, None, 1.7, 1.3, 1.1, **vidraca)
    for a in range(30, 360, 60): o.poe('te_perna', 25 + math.sin(math.radians(a)) * 5.2, 34 + math.cos(math.radians(a)) * 5.2, a, y=0, livre='a cabeça da perna encaixa na barriga da cúpula que ela segura')
    s.poe('aero_globo', 0, 0.2, 0)
    for a in (120, 240, 330): s.poe('poltrona_sala', math.sin(math.radians(a)) * 2.3, math.cos(math.radians(a)) * 2.3, a + 180, semente=0)
    s.luz(0, 2.0, 0, 'LumeBlue', 10, 1.7)
    s.poe('com_tapete_grande', 0, 0, 0, semente=0)
    for a in (247.5, 202.5): s.encosta('te_estante', a, semente=int(a))
    s.poe('aero_telescopio', -3.9, 3.9, 135)

    def estrelas():
        b, rng = bloco('cupula_planetario'), random.Random(12)
        with b.frame(25, alto_ + 3.5 - 0.015, 34):
            pontos = []
            while len(pontos) < 90:
                a, q = rng.uniform(0, math.tau), 5.6 * math.sqrt(rng.random())
                x, z = math.sin(a) * q, math.cos(a) * q
                if x > 2.6 and z > -1.4 or any(math.hypot(x - u, z - w) < 0.35 for u, w, _ in pontos): continue
                pontos.append((x, z, rng.choice((0.03, 0.04, 0.05, 0.08))))
            for i, (x, z, t) in enumerate(pontos): vira(b.g, [(x + math.cos(math.pi * q / 4) * t * (1 if q % 2 == 0 else 0.4), 0, z + math.sin(math.pi * q / 4) * t * (1 if q % 2 == 0 else 0.4)) for q in range(8)], ('LumeWhite', 'TorchGlow', 'LumeCyan')[i % 3], (0, -1, 0))
            grandes = [q for q in pontos if q[2] > 0.045]
            for p in grandes[::2]:
                q = min((k for k in grandes if k is not p), key=lambda k: math.hypot(k[0] - p[0], k[1] - p[1]))
                d = Vector((q[0] - p[0], 0, q[1] - p[1])).normalized()
                n = Vector((d.z, 0, -d.x)) * 0.008
                u, w = Vector((p[0], 0.004, p[1])) + d * 0.1, Vector((q[0], 0.004, q[1])) - d * 0.1
                vira(b.g, (u - n, u + n, w + n, w - n), 'LumeBlue', (0, -1, 0))
    o.depois.append(estrelas)
    s.luz(0, 2.4, 3.6, 'PlasterCream', 8, 1.3)
    s.saque(-3.4, 2.2, 'Office')
    s.saque(2.6, -3.0, 'Office')
    m.poe('te_telescopio', 0, 0, 20)
    m.poe('console_controle', -3.4, 2.6, 127)
    m.poe('cadeira_escritorio', -2.7, 2.0, -53)
    m.luz(0, 2.0, 0, 'NadirRed', 9, 1.2)
    m.saque(-2.6, -3.4, 'Office')
    o.caixa(m, 'castelo', 1.2, -4.9, -14)

    def faz():
        b = bloco('cupula_vidro')
        ap = r + 0.45
        y0 = alto_ + 3.95 + 0.9
        rr = ap + 0.02
        with b.frame(25, 0, 34):
            aneis = [[Vector((math.sin(math.tau * (i + 0.5) / 16) * q, y, math.cos(math.tau * (i + 0.5) / 16) * q)) for i in range(16)] for q, y in ((ap - 0.02, alto_ - laje_ + 0.05), (ap + 0.05, alto_ - laje_ - 0.05), (ap - 0.8, alto_ - laje_ - 0.32))]
            loft(b.k, aneis, aco)
            alturas = [math.radians(q) for q in (0, 18, 36, 54, 70, 82)]
            p = lambda i, h, e=0.0: Vector((math.sin(math.tau * (i + 0.5) / 16) * math.cos(h) * (rr + e), y0 + 0.12 + math.sin(h) * (rr + e) * 0.92, math.cos(math.tau * (i + 0.5) / 16) * math.cos(h) * (rr + e)))
            anel = lambda q, y: [Vector((math.sin(math.tau * (i + 0.5) / 16) * q, y, math.cos(math.tau * (i + 0.5) / 16) * q)) for i in range(16)]
            faixa_ = [anel(rr + 0.12, y0 - 0.1), anel(rr + 0.12, y0 + 0.16), anel(rr - 0.5, y0 + 0.16), anel(rr - 0.5, y0 - 0.02)]
            for (a, e), d in zip(zip(faixa_, faixa_[1:]), ((1, 0), (0, 1), (-1, 0))):
                for i in range(16):
                    j = (i + 1) % 16
                    c0 = (a[i] + a[j]) / 2
                    vira(b.k, (a[i], a[j], e[j], e[i]), laranja, (c0.x * d[0], d[1] * 5, c0.z * d[0]))
            for i in range(16):
                vira(b.k, (faixa_[0][i], faixa_[0][(i + 1) % 16], anel(rr - 0.05, y0 - 0.1)[(i + 1) % 16], anel(rr - 0.05, y0 - 0.1)[i]), laranja, (0, -1, 0))
                for h0, h1 in zip(alturas, alturas[1:]):
                    f = (p(i, h0), p(i + 1, h0), p(i + 1, h1), p(i, h1))
                    n = sum(f, Vector()) / 4 - Vector((0, y0, 0))
                    fechada = h0 > 1.0 and i in (4, 5, 6, 7, 8, 9)
                    if fechada:
                        vira(b.k, [q + n.normalized() * 0.03 for q in f], branco, n)
                        vira(b.k, [q - n.normalized() * 0.03 for q in f], 'WinterShade', -n)
                    else: vira(b.v, f, 'Glass', n)
                    b.casco([q + n.normalized() * s for q in f for s in (0, 0.08)])
                    b.k.tube(p(i, h0), p(i, h1), 0.07 if i % 2 == 0 else 0.05, None, 6, branco)
                    if h0 > 0: b.k.tube(p(i, h0), p(i + 1, h0), 0.04, None, 5, branco)
            b.k.tube((0, p(0, alturas[-1]).y - 0.06, 0), (0, p(0, alturas[-1]).y + 0.2, 0), rr * math.cos(alturas[-1]) + 0.1, rr * math.cos(alturas[-1]) - 0.2, 16, laranja)
            neveTopo = [[p(i, math.radians(h), e) for i in range(2, 12)] for h, e in ((38, 0.05), (42, 0.16), (56, 0.24), (74, 0.2), (81, 0.08))]
            for a, e in zip(neveTopo, neveTopo[1:]):
                for u, w, g, h in zip(a, a[1:], e[1:], e): vira(b.k, (u, w, g, h), 'Snow', (u + w + g + h) / 4 - Vector((0, y0, 0)))
            for lado in (0, -1):
                f = [linha[lado] for linha in neveTopo] + [p(2 if lado == 0 else 11, math.radians(h), 0.02) for h in (81, 74, 56, 42, 38)]
                for q in range(4): vira(b.k, (f[q], f[q + 1], f[8 - q], f[9 - q]), 'Snow', f[q] - neveTopo[1][4])
        area('cupula_mirante', 25, alto_ + 3.95, 34, 12.6, 7.0, 12.6)
    o.depois.append(faz)
    return t


def perfuracao(o):
    x0, x1, z0, z1 = hall
    c = o.corpo('sonda', 0, 0, 0, fora=[(1.2, 'te_barra'), (None, 'te_ondulado')], te=0.4, moderno=True, cor_soco='ConcreteDark', cor_corte='GlacierIce', cor_pilar=laranja, sem_arcos=True)
    n = c.sala('neve', 8.5, 40.0, -28.2, 0.4, 0.06, ceu=True, sob=True, piso='te_neve', laje=0.35)
    s = c.sala('salao', x0, x1, z0, z1, hangarY, 9.0, piso='te_grade', parede='te_obra', teto=branco, cobre=0.5)
    c.solido(x0, x1, -6.4, -4.0, alto_ - 0.28, alto_, aco)
    v = c.sala('varanda', x0, x1, -6.4, -4.0, alto_, 3.2, ceu=True, interno=True, piso='te_grade', parede='te_obra', teto=aco)
    v.bloco = 'sonda_salao'
    c.escada('salao', 'varanda', 33.1, -10.9, 'n', 1.7, material='ferro', guarda='amarelo')
    c.guardas.append(('amarelo', [[Vector((x0 + 0.05, alto_, -6.35)), Vector((32.2, alto_, -6.35))]]))
    q = c.sala('torre', 21.4, 26.6, -14.6, -9.4, 9.6, 8.4, oca=True, piso='te_grade', parede='te_obra', teto=branco, cobre=0.4)
    c.vazio(21.4, 26.6, -14.6, -9.4, hangarY + 8.9, 9.7, q)
    gelo_ = dict(piso='te_gelo', parede='te_gelo', teto='Ice', cobre=0.3)
    m = c.sala('poco_1', 21.2, 26.8, -15.2, -7.2, meioY, 4.1, **gelo_)
    f = c.sala('poco_2', 21.2, 26.8, -15.2, -7.2, fundoY, 4.1, **gelo_)
    k = c.sala('camara', 27.6, 35.2, -20.4, -7.2, fundoY, 7.2, **gelo_)
    c.solido(27.6, 35.2, -9.8, -7.2, meioY - 0.4, meioY, 'GlacierIce')
    b_ = c.sala('mirador', 27.6, 35.2, -9.8, -7.2, meioY, 2.6, ceu=True, interno=True, **{w: gelo_[w] for w in ('piso', 'parede', 'teto')})
    b_.bloco = 'sonda_camara'
    g = c.sala('galeria', 12.6, 20.6, -14.4, -5.6, meioY, 3.6, **gelo_)
    h = c.sala('esconderijo', 12.6, 20.6, -20.4, -6.0, fundoY, 3.3, **gelo_)
    for de, para in (('poco_2', 'poco_1'), ('poco_1', 'salao')): c.escada(de, para, 26.0, -9.9, 's', 1.6, 'U', 'concreto', 'd', 'amarelo', vao=2.4)
    c.solido(21.2, 26.8, -15.2, -13.56, fundoY, fundoY + 2.1, 'ConcreteDark')
    c.escada('camara', 'mirador', 34.3, -9.8 - 7.2, 'n', 1.7, material='ferro', guarda='amarelo')
    c.guardas.append(('amarelo', [[Vector((27.7, meioY, -9.72)), Vector((33.4, meioY, -9.72))]]))
    c.abre('poco_1', 'mirador', 'l', -8.5, 1.7, 2.45, y=0.0, **passa)
    c.abre('poco_2', 'camara', 'l', -8.5, 1.7, 2.6, **passa)
    c.abre('poco_1', 'galeria', 'o', -8.5, 1.7, 2.6, **passa)
    c.porta('poco_2', 'esconderijo', 'o', -8.5, 1.4, 2.5, folha='ferro', cor='Hazard', cor_dentro=aco)
    c.solido(28.0, 33.8, -23.5, -20.4, fundoY - 0.3, fundoY + 7.4, 'GlacierIce')
    c.vazio(28.6, 33.2, -23.0, -20.4, fundoY + 0.9, fundoY + 6.6, k)
    c.abre('salao', 'fora', 's', 18.0, 5.0, 3.4, **passa)
    c.porta('salao', 'fora', 'o', -12.0, 1.6, 2.5, folha='ferro', cor='HullRed', cor_dentro=claro_)
    c.abre('varanda', 'fora', 'n', 22.0, 1.8, 2.45, **passa)
    for x in (17.4, 24, 30.6): c.janela('salao', 's', x, 3.6, 1.6, 5.4, **larga)
    for l in 'lo': c.janela('salao', l, -12, 5.0, 1.8, 5.0, **larga)
    for l in 'nslo': c.janela('torre', l, 24 if l in 'ns' else -12, 2.4, 1.4, 5.4, **vidraca)
    s.poe('guincho', 29.6, -17.6, 0)
    s.poe('bobina_cabo', 32.4, -17.4, 90)
    t = s.poe('console_controle', 18.6, -9.6, 90)
    s.encosta('broca_reserva', 'l', -14.4)
    s.encosta('bancada_oficina', 'o', -16.6)
    s.encosta('painel_eletrico', 'o', -8.4)
    s.poe('te_caixas', 22.6, -18.9, 0, semente=0)
    s.poe('te_caixas', 25.0, -19.0, 0, semente=1)
    s.encosta('cilindros_gas', 'l', -16.6)
    for x, z in ((17.4, -12), (30.8, -12)): s.luz(x, 6.0, z, 'PlasterCream', 16, 3.6)
    s.luz(24, 7.6, -12, 'FilterBand', 13, 2.0)
    q.luz(24, 3.0, -12, 'FilterBand', 10, 1.6)
    v.luz(17, 2.4, -5.2, 'PlasterCream', 8, 1.4)
    v.luz(29, 2.4, -5.2, 'PlasterCream', 8, 1.4)
    s.caixa_saque('ferramentas', 'o', -18.6)
    s.saque(20.0, -17.4, 'Tools')
    s.saque(30.2, -9.0, 'Garage')
    s.saque(17.0, -7.4, 'Tools')
    s.posto(19.0, -13.4, 180, 'convidado', 13)
    s.posto(28.6, -8.2, 180, 'guarda', 12)
    s.poe('te_hastes', 31.0, -13.0, 90)
    s.poe('te_hastes', 17.0, -5.0, 0, semente=1)
    for x in (25.4, 26.7): s.encosta('estante_aco', 'n', x, semente=int(x))
    s.encosta('armario_vestiario', 'n', 28.2)
    s.encosta('armario_vestiario', 'n', 29.1, semente=1)
    v.saque(15.4, -5.2, 'Tools')
    for u in (m, f):
        u.luz(24.0, 2.6, -8.3, 'LumeWhite', 8, 1.8)
        u.luz(24.0, 2.2, -13.4, 'LumeCyan', 8, 1.6)
    g.encosta('te_testemunhos', 's', 15.0, semente=1, folga=0.4)
    g.encosta('te_testemunhos', 's', 17.8, semente=0, folga=0.4)
    g.poe('te_caixas', 14.4, -9.4, 90, semente=0)
    g.poe('te_serra_gelo', 17.4, -9.8, 180)
    for x in (14.8, 18.6): g.luz(x, 2.7, -9.4, 'LumeWhite', 9, 1.8)
    g.saque(19.2, -12.4, 'Tools')
    g.saque(14.6, -11.6, 'Camp')
    g.poe('te_hastes', 16.6, -6.9, 0)
    g.posto(18.8, -11.6, 90, 'bicho', 10)
    k.poe('torre_luz', 28.9, -11.6, 200, livre='refletor virado para a parede de gelo', alcance=12, forca=3.0)
    k.poe('te_treno', 31.4, -14.4, 200)
    k.poe('cavalete', 29.4, -18.6, 0)
    k.poe('cavalete', 31.6, -18.7, 8)
    k.luz(31, 3.0, -15.5, 'LumeWhite', 13, 2.0)
    k.luz(31, 2.0, -21.6, 'LumeCyan', 7, 2.6)
    k.luz(31, 5.2, -21.6, 'LumeBlue', 7, 2.0)
    k.caixa_saque('arsenal', 'o', -16.4)
    k.saque(33.0, -19.0, 'Pharmacy')
    k.saque(29.0, -13.8, 'Tools')
    k.posto(31.0, -16.6, 0, 'bicho', 12)
    k.posto(29.6, -10.6, 0, 'bicho', 12)
    h.poe('mato_catre', 14.0, -18.8, 90)
    h.poe('mato_catre', 14.0, -16.2, 90)
    t = h.poe('com_mesa_bar', 17.6, -17.6)
    o.sobre(t, 'com_radio', 0, 0)
    h.poe('te_cadeira', 17.6, -18.5, 0)
    h.poe('te_cadeira', 18.5, -17.6, -90)
    h.poe('caixas_militares', 19.6, -19.6, 0)
    h.poe('te_caixas', 13.9, -11.6, 90, semente=1)
    h.poe('te_treno', 18.9, -11.6, 0)
    h.poe('gerador', 14.2, -8.0, 90)
    h.luz(17.0, 1.6, -17.4, 'TorchGlow', 8, 2.0)
    h.luz(17.0, 2.6, -10.0, 'LumeCyan', 8, 1.0)
    o.caixa(h, 'castelo', 19.6, -15.0, -90)
    h.saque(15.8, -19.4, 'Military')
    h.saque(17.2, -12.4, 'Camp')
    h.saque(14.0, -14.2, 'Military')
    tons = dict(tons=gelos, solo=('SnowMid', 'GlacierIce'), brita_=0.25, bocas=False)
    escava(o, g, (1.7, 1.3), 1.1, 0.24, 0.16, 0.8, **tons)
    escava(o, k, (2.0, 1.8), 1.2, 0.24, 0.18, 0.85, livres=[(28.3, 33.5, fundoY + 0.6, fundoY + 6.9, -21, -20.2), (27.5, 35.3, meioY - 0.5, meioY + 2.7, -10.6, -7.1), (33.0, 35.3, fundoY, fundoY + 2.5, -19.4, -16.4)], sobe=7.0, **tons)
    escava(o, h, (1.7, 1.3), 1.1, 0.24, 0.16, 0.8, **tons)
    o.depois += [lambda: cascoDaSonda(c), lambda: torreDaSonda(o), aCoisa]
    for u in c.salas.values():
        if u.y > -0.5 or u.nome == 'mirador': continue
        a, d, e, w = u.caixa
        if u.nome == 'camara': e = -23.0
        o.cova((a + d) / 2, (e + w) / 2, (d - a) / 2 + 0.95, (w - e) / 2 + 0.95, -40.0, 0.12)
        o.ponto(None, 'seco', u.nome, (a + d) / 2, -14, (e + w) / 2, 0, d - a + 1, 16, w - e + 1)
    confereCova(o, (8.5, 40.0, -28.2, 0.4))
    return c


def confereCova(o, tampa, passo=2.5):
    X, Z = np.meshgrid(np.arange(4, 45, 0.25), np.arange(-32, 6, 0.25), indexing='ij')
    pior = {}
    for giro in range(0, 90, 9):
        a, rng = math.radians(giro), random.Random(giro)
        ox, oz = rng.uniform(0, passo), rng.uniform(0, passo)

        def no(i, j):
            gx, gz = i * passo + ox, j * passo + oz
            x, z = gx * np.cos(a) - gz * np.sin(a), gx * np.sin(a) + gz * np.cos(a)
            y = np.zeros(x.shape)
            for cx_, cz_, hx, hz, fundo, borda, yaw in o.covas:
                t = np.clip(np.hypot(np.maximum(0, abs(x - cx_) - hx), np.maximum(0, abs(z - cz_) - hz)) / max(borda, 0.1), 0, 1)
                y = np.minimum(y, fundo * (1 - t * t * (3 - 2 * t)))
            return y
        U, V = (X * np.cos(a) + Z * np.sin(a) - ox) / passo, (-X * np.sin(a) + Z * np.cos(a) - oz) / passo
        i, j = np.floor(U), np.floor(V)
        u, v = U - i, V - j
        A, B, C, D = no(i, j), no(i + 1, j), no(i + 1, j + 1), no(i, j + 1)
        Y = np.where(u >= v, A + u * (B - A) + v * (C - B), A + v * (D - A) + u * (C - D))
        fora = (Y < -0.03) & ~((X > tampa[0]) & (X < tampa[1]) & (Z > tampa[2]) & (Z < tampa[3]))
        if fora.any(): pior['COVA APARECE (15)'] = 'em (%.1f %.1f)' % (X[fora][0], Z[fora][0])
        for c in o.corpos:
            for s in c.salas.values():
                if s.y > -0.5: continue
                x0, x1, z0, z1 = s.caixa
                ruim = (Y > s.y - 0.5) & (X > x0) & (X < x1) & (Z > z0) & (Z < z1)
                if ruim.any(): pior['TERRENO DENTRO DA SALA (13) ' + s.nome] = 'em (%.1f %.1f)' % (X[ruim][0], Z[ruim][0])
    for k, v in pior.items(): o.erro(k, v)


def cascoDaSonda(c):
    b = bloco('sonda_casca')
    x0, x1, z0, z1 = hall[0] - 0.4, hall[1] + 0.4, hall[2] - 0.4, hall[3] + 0.4
    t0, t1, w0, w1 = 21.0, 27.0, -15.0, -9.0
    topo = 9.6
    loft(b.k, [anelDe(x0, x1, z0, z1, topo - 0.4, 0.05), anelDe(x0, x1, z0, z1, topo - 0.4, -0.12), anelDe(x0, x1, z0, z1, topo + 0.12, -0.12), anelDe(x0, x1, z0, z1, topo + 0.12, 0.3)], laranja, topo=False, fundo=False)
    for a, d, e, f in ((x0, x1, z0, w0), (x0, x1, w1, z1), (x0, t0, w0 - 0.6, w1 + 0.6), (t1, x1, w0 - 0.6, w1 + 0.6)): neve(b, a, d, e, f, topo - 0.02, 0.42 if f - e > 5.5 else 0.36)
    casca(b, t0, t1, w0, w1, 18.4, laranja, None, 0.9, 0.7, semente=5)
    for x in (t0 - 0.05, t1 + 0.05):
        for z in (w0 - 0.05, w1 + 0.05):
            b.k.tijolo(x - 0.14, topo, z - 0.14, x + 0.14, 18.3, z + 0.14, laranja)
    for x in (x0, x1):
        for z in (z0, z1): b.k.tijolo(x - 0.16, -0.1, z - 0.16, x + 0.16, topo, z + 0.16, laranja)
    for i, (a, d) in enumerate((((x0, z0 - 0.12), (x1, z0 - 0.12)), ((x0, z1 + 0.12), (x1, z1 + 0.12)), ((x0 - 0.12, z0), (x0 - 0.12, z1)), ((x1 + 0.12, z0), (x1 + 0.12, z1)))): pingentes(b, a, d, topo - 0.38, 60 + i)
    for yaw, x, z in ((180, 24, w0 - 0.02), (0, 24, w1 + 0.02)):
        with b.frame(x, 13.0, z, yaw):
            b.k.tijolo(-2.4, -0.8, 0, 2.4, 0.8, 0.1, branco)
            escrita(b, 'POÇO 1', 0, 0.02, 0.115, 0, 0.9, laranja, 'k', placa=(4.6, 1.5))
    b.k.tijolo(15.3, 3.5, z0 - 0.5, 20.7, 3.95, z0 - 0.02, aco)
    for i in range(6): b.k.tijolo(15.5, 2.98 + i * 0.09, z0 - 0.34 + 0.03 * (i % 2), 20.5, 3.06 + i * 0.09, z0 - 0.2, claro_)
    listra(b.d, 15.5, 20.5, z0 - 0.75, z0 - 0.35, 0.085)
    lampadaFora(b, 21.6, 3.9, z0 - 0.02, 180, 12, 2.4)
    lampadaFora(b, x0 - 0.02, 3.2, -12, -90, 10, 2.0)
    b.gn.blob((24, 19.75, -12), 0.22, 'NadirRed', 0, 0, 1, True)
    b.k.tube((24, 19.0, -12), (24, 19.65, -12), 0.06, None, 6, aco)


def torreDaSonda(o):
    b = bloco('sonda_torre')
    cx_, cz_ = 24.0, -12.5
    y0, y1 = hangarY, 16.6
    meia = lambda y: 3.35 + (0.75 - 3.35) * ((y - y0) / (y1 - y0)) ** 0.85
    canto = lambda i, y: Vector((cx_ + (-1, 1, 1, -1)[i] * meia(y), y, cz_ + (-1, -1, 1, 1)[i] * meia(y)))
    ys = [y0 + (y1 - y0) * q for q in (0, 0.2, 0.38, 0.54, 0.68, 0.8, 0.9, 1.0)]
    for i in range(4):
        for a, d in zip(ys, ys[1:]): b.k.tube(canto(i, a), canto(i, d), 0.11, None, 8, laranja, (True, True))
        p = canto(i, y0)
        b.k.tijolo(p.x - 0.28, y0, p.z - 0.28, p.x + 0.28, y0 + 0.12, p.z + 0.28, aco)
        b.casco([tuple(canto(i, y) + Vector((u, 0, w))) for y in (y0, 3.4) for u in (-0.12, 0.12) for w in (-0.12, 0.12)])
        j = (i + 1) % 4
        for n, (a, d) in enumerate(zip(ys, ys[1:])):
            if n: b.k.tube(canto(i, a), canto(j, a), 0.06, None, 6, laranja)
            if n == 0: continue
            b.d.tube(canto(i, a), canto(j, d), 0.04, None, 5, claro_)
            b.d.tube(canto(j, a), canto(i, d), 0.04, None, 5, claro_)
    b.k.tijolo(cx_ - 0.95, y1, cz_ - 0.95, cx_ + 0.95, y1 + 0.16, cz_ + 0.95, aco)
    for s in (-1, 1): b.k.tijolo(cx_ + s * 0.3 - 0.05, y1 + 0.16, cz_ - 0.4, cx_ + s * 0.3 + 0.05, y1 + 0.95, cz_ + 0.7, laranja)
    b.k.tube((cx_ - 0.24, y1 + 0.6, cz_ + 0.2), (cx_ + 0.24, y1 + 0.6, cz_ + 0.2), 0.36, None, 18, claro_)
    b.k.tube((cx_ - 0.4, y1 + 0.6, cz_ + 0.2), (cx_ + 0.4, y1 + 0.6, cz_ + 0.2), 0.07, None, 8, aco)
    furo = cz_ + 0.56
    b.k.tube((cx_, y1 + 0.6, furo), (cx_, 5.2, furo), 0.025, None, 6, 'Black')
    b.k.tube((cx_, 5.2, furo), (cx_, 4.9, furo), 0.05, 0.16, 12, aco)
    b.k.tube((cx_, 4.9, furo), (cx_, -8.9, furo), 0.16, None, 14, claro_)
    for y in np.arange(4.4, -8.6, -1.5): b.k.tube((cx_, float(y), furo), (cx_, float(y) - 0.22, furo), 0.2, None, 14, laranja)
    b.k.tube((cx_, fundoY + 0.03, furo), (cx_, fundoY + 0.24, furo), 0.62, 0.42, 16, aco)
    b.casco([(cx_ + math.cos(math.tau * q / 8) * 0.24, y, furo + math.sin(math.tau * q / 8) * 0.24) for q in range(8) for y in (fundoY, 4.9)])
    b.d.tube((cx_, y1 + 0.95, cz_ + 0.16), (28.6, 1.4, -16.9), 0.022, None, 5, 'Black')
    for y in (meioY + 2.0, fundoY + 2.0):
        for z in (-15.17,):
            for x in (22.2, 24.0, 25.8): b.d.tube((x, y - 1.9, z), (x, y + 1.9, z), 0.05, None, 6, aco)
        for x in (21.24, 26.76):
            for z in (-14.2, -12.2, -10.4): b.d.tube((x, y - 1.9, z), (x, y + 1.9, z), 0.05, None, 6, aco)


def aCoisa():
    b = bloco('sonda_camara_gelo')
    x0, x1, y0, y1, z = 28.6, 33.2, fundoY + 0.9, fundoY + 6.6, -20.42
    vira(b.v, ((x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)), 'Glass', (0, 0, 1))
    for p_, f_ in (((29.0, y0 + 0.5, -21.0), 2.2), ((32.6, y0 + 5.2, -20.9), 2.2), ((31.2, y0 + 3.3, -22.7), 3.0)): luz(b, *p_, 'LumeCyan', 6, f_)
    b.solido(x0, y0, z - 0.1, x1, y1, z + 0.02)
    cx_, rng = (x0 + x1) / 2, random.Random(5)
    def borda_(t):
        w, h = x1 - x0, y1 - y0
        t = (t % 1.0) * 2 * (w + h)
        return (x0 + t, y0, 0, 1) if t < w else (x1, y0 + t - w, -1, 0) if t < w + h else (x1 - (t - w - h), y1, 0, -1) if t < 2 * w + h else (x0, y1 - (t - 2 * w - h), 1, 0)
    n = 34
    for i in range(n):
        x, y, dx, dy = borda_((i + 0.5) / n)
        comp, larg = rng.uniform(0.35, 1.0), rng.uniform(0.34, 0.52)
        lado = (-dy, dx)
        base_ = [Vector((x - dx * 0.3 + lado[0] * larg * a, y - dy * 0.3 + lado[1] * larg * a, z + c)) for a, c in ((-1, -0.05), (-0.4, 0.3), (0.5, 0.26), (1, -0.05))]
        ponta = Vector((x + dx * comp + lado[0] * rng.uniform(-0.2, 0.2), y + dy * comp, z + 0.05))
        for a, c in zip(base_, base_[1:]): vira(b.k, (a, c, ponta), gelos[(i + (a.z > z)) % 3], (dx * 0.2, dy * 0.2, 1))
        vira(b.k, (base_[0], base_[-1], ponta), 'IceDark', (0, 0, -1))
        vira(b.k, base_, 'IceDark', (-dx, -dy, 0))
    corpo_ = [Vector(q) for q in ((28.2, y0 + 5.4, -22.3), (29.4, y0 + 4.9, -21.9), (31.0, y0 + 4.9, -21.6), (32.2, y0 + 3.9, -21.55), (32.2, y0 + 2.5, -21.5), (31.2, y0 + 1.7, -21.35), (30.2, y0 + 1.55, -21.2))]
    pts = [corpo_[0]]
    for i in range(len(corpo_) - 1):
        a, p, q, d = corpo_[max(0, i - 1)], corpo_[i], corpo_[i + 1], corpo_[min(len(corpo_) - 1, i + 2)]
        for s in range(1, 6):
            t = s / 5
            pts.append(0.5 * (2 * p + (q - a) * t + (2 * a - 5 * p + 4 * q - d) * t * t + (3 * p - a - 3 * q + d) * t ** 3))
    n = len(pts)
    raio = lambda i: (0.98 - 0.62 * i / (n - 1)) * (1.0 + 0.07 * (i % 2))
    tuboGrosso(b.k, pts, [raio(i) for i in range(n)], 12)
    for i in range(3, n - 1, 2):
        for s in (-0.55, 0.1):
            f = Vector((0, 0, 1)) * math.cos(s) + Vector((0, 1, 0)) * math.sin(s)
            b.g.blob(pts[i] + f * raio(i) * 0.97, raio(i) * 0.13, 'DeepGlow', 1, 0, i)
    corte = pts[-1] + Vector((-0.12, 0, 0))
    b.k.tube(corte + Vector((0.14, 0, 0)), corte, 0.37, None, 14, 'DeepMaw')
    b.k.tube(corte + Vector((0.02, 0, 0)), corte + Vector((-0.02, 0, 0)), 0.17, None, 10, 'Bone')
    with b.frame(29.4, y0, -20.36):
        for a, c, e, d in ((-0.8, 0.8, 0.1, 0.16), (-0.8, 0.8, 1.94, 2.0), (-0.8, -0.74, 0.16, 1.94), (0.74, 0.8, 0.16, 1.94)): b.k.tijolo(a, e, -0.02, c, d, 0.05, 'Hazard')


def tuboGrosso(k, pts, raios, n):
    aneis = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        u = d.cross(Vector((0, 0, 1))).normalized()
        w = u.cross(d)
        aneis.append([p + (u * math.cos(math.tau * q / n) + w * math.sin(math.tau * q / n)) * raios[i] for q in range(n)])
    for i, (a, c) in enumerate(zip(aneis, aneis[1:])):
        m = (pts[i] + pts[i + 1]) / 2
        for q in range(n):
            f = (a[q], a[(q + 1) % n], c[(q + 1) % n], c[q])
            vira(k, f, 'DeepBlack' if (i + q) % 5 else 'DeepBlue', sum(f, Vector()) / 4 - m)
    vira(k, aneis[0], 'DeepBlack', pts[0] - pts[1])
    vira(k, aneis[-1], 'DeepBlack', pts[-1] - pts[-2])


def hangar(o):
    c = o.corpo('hangar', 0, 0, 0, fora=[(1.2, 'te_barra'), (None, 'te_laranja')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('galpao', -56, -34, -25, -9, hangarY, 6.4, piso='te_grade', parede='te_obra', teto=branco, cobre=0.2)
    c.solido(-56.6, -33.2, -26.2, -25.4, -1.4, 0.06, 'ConcreteDark', fora=True)
    f = c.sala('oficina', -33.6, -26.4, -25, -9, hangarY, 3.4, piso='te_grade', parede='te_obra', teto=branco, cobre=0.4)
    c.abre('galpao', 'fora', 's', -48.6, 13.6, 5.0, **passa)
    c.abre('galpao', 'oficina', 'l', -13.0, 2.2, 2.6, **passa)
    c.porta('oficina', 'fora', 'l', -14.0, 1.5, 2.5, folha='ferro', cor='HullRed', cor_dentro=claro_)
    c.porta('galpao', 'fora', 'n', -45, 1.6, 2.5, folha='ferro', cor='HullRed', cor_dentro=claro_)
    c.janela('galpao', 's', -37.4, 4.0, 2.4, 2.4, **larga)
    for x in (-52, -38.5): c.janela('galpao', 'n', x, 4.0, 1.4, 3.6, **larga)
    for z in (-21, -13): c.janela('galpao', 'o', z, 4.0, 1.4, 3.6, **larga)
    c.janela('oficina', 's', -30, 3.4, 1.4, 1.1, **vidraca)
    c.janela('oficina', 'l', -20.4, 3.0, 1.4, 1.1, **vidraca)
    c.janela('oficina', 'n', -30, 3.0, 1.4, 1.1, **vidraca)
    s.poe('te_aviao', -48.6, -17.2, 180, livre=False)
    s.poe('te_trator_neve', -37.2, -19.6, 180)
    s.poe('caixa_ferramentas', -38.0, -12.0, 40)
    s.poe('te_caixas', -54.8, -10.0, 0, semente=1)
    s.encosta('compressor', 'n', -42.0)
    for x, z in ((-52, -21), (-45, -13), (-37.5, -17)): s.luz(x, 5.2, z, 'PlasterCream', 15, 3.4)
    s.caixa_saque('ferramentas', 'n', -50.0)
    s.saque(-42.4, -22.6, 'Garage')
    s.saque(-40.4, -11.0, 'Tools')
    s.posto(-41.4, -14.4, 180, 'capanga', 13)
    s.encosta('bancada_oficina', 'n', -38.4)
    s.encosta('estante_aco', 'n', -36.2)
    f.encosta('bancada_oficina', 'l', -10.8)
    f.encosta('estante_aco', 'l', -17.4)
    f.encosta('estante_aco', 'o', -18.6)
    f.encosta('estante_aco', 'o', -20.0, semente=1)
    f.encosta('gerador', 'n', -32.2)
    t = f.encosta('mesa_escritorio', 's', -31.8)
    senta(f, t)
    o.sobre(t, 'radio_mesa', 0, 0)
    f.poe('te_moto_neve', -29.0, -21.6, 200, semente=1)
    luzes(f, (-30, -21), (-30, -13), cor='PlasterCream')
    f.caixa_saque('militar', 'o', -23.0)
    f.saque(-28.0, -18.2, 'Tools')
    f.saque(-30.0, -11.0, 'Garage')
    f.posto(-30.4, -16.4, 90, 'capanga', 9)
    o.ponto(f, 'gancho', 'entrega', -31.0, hangarY, -19.4, 90, 0.8, 0.8)

    def faz():
        b = bloco('hangar_casca')
        x0, x1, z0, z1, topo = -56.4, -33.6, -25.4, -8.6, 6.7
        n, meio, meia, sobe = 12, (x0 + x1) / 2, (x1 - x0) / 2 + 0.3, 3.4
        arco = [(meio - math.cos(math.pi * i / n) * meia, topo + math.sin(math.pi * i / n) * sobe) for i in range(n + 1)]
        for a, e in zip(arco, arco[1:]):
            f_ = Vector(((a[0] + e[0]) / 2 - meio, (a[1] + e[1]) / 2 - topo + 2, 0))
            for j in range(4):
                p, q = z0 - 0.4 + (z1 - z0 + 0.8) * j / 4, z0 - 0.4 + (z1 - z0 + 0.8) * (j + 1) / 4
                vira(b.k, ((a[0], a[1], p), (e[0], e[1], p), (e[0], e[1], q), (a[0], a[1], q)), branco if j in (0, 3) else laranja, f_)
            b.casco([(x, y + s_, z) for z in (z0 - 0.4, z1 + 0.4) for x, y in (a, e) for s_ in (0, -0.1)])
        for z, d in ((z0 - 0.4, -1), (z1 + 0.4, 1)):
            vira(b.k, [(x, y, z) for x, y in arco], branco, (0, 0, d))
            b.k.tijolo(x0 - 0.3, topo - 0.16, min(z, z - d * 0.5), x1 + 0.3, topo + 0.02, max(z, z - d * 0.5), aco)
            for a, e in zip(arco, arco[1:]): b.k.tube((a[0], a[1], z + d * 0.02), (e[0], e[1], z + d * 0.02), 0.09, None, 6, aco)
        for x, d in ((x0, -1), (x1, 1)): b.k.tijolo(min(x, x + d * 0.3), topo - 0.16, z0 - 0.4, max(x, x + d * 0.3), topo + 0.02, z1 + 0.4, aco)
        linhas = []
        crista = arco[2:n - 1]
        for z, h in ((z0 - 0.3, 0.04), (z0 + 0.1, 0.26), ((z0 + z1) / 2, 0.36), (z1 - 0.1, 0.28), (z1 + 0.3, 0.04)): linhas.append([Vector((x, y - 0.03, z)) for x, y in crista] + [Vector((x, y + 0.02 + h * math.sin(math.pi * (q + 0.25) / (len(crista) - 0.5)) ** 0.6, z)) for q, (x, y) in reversed(list(enumerate(crista)))])
        k = len(linhas[0])
        for a, e in zip(linhas, linhas[1:]):
            for q in range(k):
                f_ = (a[q], a[(q + 1) % k], e[(q + 1) % k], e[q])
                if q < len(crista) - 1: continue
                vira(b.k, f_, 'Snow', Vector(((a[q].x + e[q].x) / 2 - meio, 6, 0)) if q >= len(crista) and q < k - 1 else (1 if q == len(crista) - 1 else -1, 0.2, 0))
        vira(b.k, linhas[0], 'Snow', (0, 0, -1))
        vira(b.k, linhas[-1], 'Snow', (0, 0, 1))
        for s_ in (-1, 1):
            for i in range(2):
                a, d = sorted((-48.6 + s_ * (6.9 + i * 0.55), -48.6 + s_ * (8.4 + i * 0.7)))
                z = z0 - 0.16 - i * 0.2
                if a < x0 - 0.8: a = x0 - 0.6
                b.k.tijolo(a, 0.06, z - 0.09, d, 5.35, z + 0.07, branco if i else 'WinterShade')
                b.solido(a, 0.06, z - 0.1, d, 5.35, z + 0.08)
        b.k.tijolo(x0 + 0.1, 5.35, z0 - 0.52, -39.6, 5.6, z0 - 0.02, aco)
        with b.frame(-45.0, 8.1, z0 - 0.42, 180):
            escrita(b, 'ESTAÇÃO POLAR', 0, 0, 0.02, 0, 0.95, laranja, 'k', 12.0)
        casca(b, -33.6, -26.0, z0, z1, 3.9, branco, None, 0.6, 0.45, semente=8)
        lampadaFora(b, -38.4, 5.7, z0 - 0.02, 180, 14, 2.6)
        lampadaFora(b, -25.98, 3.1, -14, 90, 10, 2.0)
        lampadaFora(b, -45, 3.2, z1 + 0.02, 0, 10, 2.0)
        listra(b.d, -55.2, -42.0, -26.4, -26.0, 0.075)
    o.depois.append(faz)
    return c


def caminhos(o):
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 88), (0, 66), (1.4, 50), (1.4, 42)], 6, 'te_batida')
    chao.portao(0, 88, 0, 6)
    chao.praca((-10.0, 12.8, 38.6, 47.4), 'te_batida', raio=3.0, nome='largo')
    chao.calcada([(1.4, 41.0), (1.4, 32.2)], 3.0, 'te_batida', solta=(1,), nome='entrada')
    chao.rua([(6, 44), (30, 46.5), (46.5, 38), (47, 10), (47, -22), (47, -34)], 5, 'te_batida', nome='rua leste')
    chao.rua([(-5, 44), (-26, 47), (-43, 40), (-45, 20), (-45, -4)], 4.4, 'te_batida', nome='rua oeste')
    chao.praca((-50.0, -40.0, -8.0, -3.0), 'te_batida', nome='porta do hangar')
    chao.rua([(47, -12), (39.6, -13.4)], 4.4, 'te_batida', solta=(1,), nome='desvio')
    chao.praca((-meiaPista, meiaPista, pistaZ - meiaLargura, pistaZ + meiaLargura), 'te_pista', raio=2.0, nome='pista')
    chao.praca((-57.0, -24.0, -40.6, -26.2), 'te_pista', raio=2.0, nome='pátio')
    chao.praca((-24.6, 52.0, -40.6, -28.2), 'te_pista', raio=2.0, nome='pátio')
    return chao


def pinturas():
    y = 0.075
    def ret_(x0, x1, z0, z1, cor):
        n = max(1, round((x1 - x0) / 16))
        for i in range(n):
            a, d = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            bloco('pista_%d' % round((a + d) / 72)).k.quad((a, y, z0), (a, y, z1), (d, y, z1), (d, y, z0), cor)
    for i in range(11): ret_(-52.4 + i * 10, -47.6 + i * 10, pistaZ - 0.2, pistaZ + 0.2, laranja)
    for s in (-1, 1):
        for i in range(8):
            z = pistaZ - 6.3 + i * 1.8
            ret_(*sorted((s * 66, s * 72)), z - 0.4, z + 0.4, laranja)
        antes, ZM_molde.finura[0] = ZM_molde.finura[0], 7
        b = bloco('pista_n%d' % s)
        with b.frame(s * 60.5, y, pistaZ, 90 * s): escrita(b, '08' if s < 0 else '26', 0, 0, 0, 0, 5.0, laranja, 'k', None, 0.0121, -90)
        ZM_molde.finura[0] = antes


def varal(o, pts, passo=5.2, semente=0):
    postes, resto = [], 0.0
    for a, d in zip(pts, pts[1:]):
        L = math.dist(a, d)
        t = resto
        while t < L:
            postes.append((a[0] + (d[0] - a[0]) * t / L, a[1] + (d[1] - a[1]) * t / L))
            t += passo
        resto = t - L
    for i, (x, z) in enumerate(postes): o.poe('te_estaca', x, z, 35 + 10 * (i % 3), semente=i % 3)

    def faz():
        for i, (a, d) in enumerate(zip(postes, postes[1:])):
            b = bloco('varal_%d_%d' % (round(a[0] / 30), round(a[1] / 30)))
            p, q = Vector((a[0], o.terreno(*a) + 1.95, a[1])), Vector((d[0], o.terreno(*d) + 1.95, d[1]))
            linha = [p.lerp(q, t / 6) - Vector((0, 0.34 * math.sin(math.pi * t / 6), 0)) for t in range(7)]
            for u, w in zip(linha, linha[1:]): b.d.tube(u, w, 0.014, None, 4, 'Rope', (False, False))
            rumo = (q - p).normalized()
            for t in range(1, 6):
                m, cor = linha[t], (laranja, 'HullRed', 'Hazard', 'LabTeal')[(t + i + semente) % 4]
                tri = [m - rumo * 0.13, m + rumo * 0.13, m - Vector((0, 0.32, 0)) + rumo.cross(Vector((0, 1, 0))) * 0.05]
                lado = rumo.cross(Vector((0, 1, 0)))
                vira(b.d, [v + lado * 0.004 for v in tri], cor, lado)
                vira(b.d, [v - lado * 0.004 for v in tri], cor, -lado)
    o.depois.append(faz)


def fora(o):
    for i in range(13):
        x = -72 + i * 12
        for s in (-1, 1): o.poe('te_farol_pista', x, pistaZ + s * 7.6 if s < 0 or not -58 < x < 53 else pistaZ + 7.6, 0)
    for s in (-1, 1):
        for i in range(4): o.poe('te_farol_pista', s * 73.4, pistaZ - 5.4 + i * 3.6, 0)
    o.poe('aero_biruta', 57, -34, 30)
    o.poe('aero_biruta', -64, -34, 200)
    o.poe('aero_placa_taxi', -60.4, -37.0, 180, semente=0)
    o.poe('aero_placa_taxi', 55, -38.4, 180, semente=1)
    pista(o, 0, pistaZ, 90, 2 * meiaPista - 10, 2 * meiaLargura)
    for x, z in ((-46, -33), (0, -33), (36, -33)): o.ponto(None, 'luz', 'TorchGlow', x, 7.0, z, 0, 22, 3.0, 1.5)
    o.poe('te_tanque', -14.0, -20.0, 0)
    o.poe('aero_bomba', -9.6, -20.0, 0)
    bomba(o, -9.6, 0.9, -20.0, 0, 1.0, 1.8, 0.8)
    o.poe('te_caixas', -18.0, -8.4, 74, semente=0)
    o.poe('te_caixas', -9.8, -8.6, 30, semente=0)
    o.poe('te_estacao_tempo', 4.0, -14.0, 0)
    o.poe('antena', 1.0, -20.6, 0)
    o.poe('te_treno', 5.6, -22.6, 70)
    o.poe('te_trator_neve', 40.6, 25.0, 10)
    o.poe('te_moto_neve', -6.4, 40.4, 150, semente=0)
    o.poe('te_boneco', 7.4, 39.4, 20)
    for i in range(5): o.poe('te_mastro', 14.6 + i * 2.6, 51.4 - i * 0.2, 20, semente=i)
    for x, z, y in ((-7.4, 52, 180), (51.6, 20, -90)): o.poe('torre_luz', x, z, y, alcance=20, forca=3.6)
    varal(o, [(4.4, 84), (4.4, 66), (6.0, 50.6)], semente=0)
    varal(o, [(-4.4, 84), (-4.4, 66), (-3.4, 50.4)], semente=1)
    varal(o, [(43.6, 34), (43.8, 12), (43.8, -8.2)], semente=2)
    varal(o, [(-41.6, 34), (-42.0, 20), (-42.0, 0)], semente=3)
    varal(o, [(6.6, -4.0), (0.0, -8.0), (-9.0, -12.6), (-22.6, -13.4)], semente=1)
    veiculo(o, 'picape', 30, 53.0, 90)
    for tag, x, z in (('Garage', -11.6, -17.6), ('Camp', 6.4, -18.0), ('General', -16.4, -11.6), ('Garage', 41.6, 28.6), ('Camp', -22, 25)): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6)
    for x, z, yaw, quem in ((-30, -31.0, 180, 'guarda'), (20, -31, 180, 'guarda'), (8, 44, 0, 'convidado'), (-38, 24, -90, 'bicho'), (4, -2, 180, 'bicho'), (44.0, -30, 180, 'guarda')): o.posto(x, z, yaw, quem, 15)
    ronda(o, *[(x, o.terreno(x, z), z) for x, z in ((0, 84), (0, 72), (0.6, 60), (1.4, 48), (14, 45), (30, 46), (43, 41), (47, 28), (47, 14), (47, 0), (47, -14), (45, -30), (30, -33), (14, -33), (-2, -33), (-18, -33), (-32, -33), (-46, -33))])
    o.ponto(None, 'fumaca', '', -6.6, 12.5, 15.6, 0, 0.45, 7)
    o.ponto(None, 'som', 'GeneratorBigLoop', -32.2, 1.2, -10.0, 0, 14, 0.35)

    def faz():
        b = bloco('entrada')
        with b.frame(1.4, 0, 24.42):
            b.k.tijolo(-4.6, 6.1, 0, 4.6, 7.0, 0.12, branco)
            escrita(b, 'ESTAÇÃO POLAR', 0, 6.56, 0.135, 0, 0.56, laranja, 'k', placa=(8.8, 0.8))
        lampadaFora(b, -0.3, 4.9, 24.42, 0, 10, 2.4)
        lampadaFora(b, 3.1, 4.9, 24.42, 0, 10, 2.4)
        lampadaFora(b, -34.42, 5.8, 14.8, -90, 9, 2.0)
        for x in (-0.7, 3.5): b.k.tube((x, 0, 26.8), (x, alto_ - 0.33, 26.8), 0.09, None, 8, aco), b.solido(x - 0.1, 0, 26.7, x + 0.1, alto_ - 0.35, 26.9)
        for z in (11.5, 13.7): b.k.tube((-37.1, 0, z), (-37.1, alto_ - 0.33, z), 0.09, None, 8, aco), b.solido(-37.2, 0, z - 0.1, -37.0, alto_ - 0.35, z + 0.1)
        for x, z, yaw, t in ((-9.42, 19.6, -90, '1'), (9.42, 16.4, 90, '1'), (-34.42, 6.4, -90, '3'), (34.42, 14.6, 90, '2')):
            with b.frame(x, 4.9, z, yaw): escrita(b, t, 0, 0, 0.02, 0, 1.5, branco if abs(x) < 10 or x < 0 else laranja, 'k')
        for x, z in ((0, 16), (-26, 12), (26, 12), (-24, 34)): luz(b, x, 2.0, z, 'TorchGlow', 13, 1.6)
        rng = random.Random(8)
        for i, (x, z, w, d, h) in enumerate(((-14.4, 5.0, 5, 3, 0.7), (13.6, 26.0, 4, 3, 0.7), (-38.0, 6.0, 3, 5, 0.8), (37.6, 12, 3, 7, 0.9), (-57.9, -17, 2.4, 8, 1.1), (-24.6, -20.4, 2.2, 6, 0.8), (-13, 30.0, 4, 4, 0.7), (-37, 35, 5, 6, 0.9), (35.0, 34, 4, 6, 0.8), (-12, 22, 2.6, 6, 0.6))): monte(b, x, z, w, d, h, i)
    o.depois.append(faz)


def fachadas(o):
    b = bloco('fachadas')
    for x, y, z, yaw in ((34.42, 3.7, 17.8, 90), (-34.42, 3.7, 9.4, -90), (-30.1, 3.7, 3.58, 180), (34.42, 1.7, -7.2, 90), (34.42, 1.7, -8.8, 90), (-56.42, 1.7, -10.6, -90), (-9.42, 7.4, 20.0, -90), (9.42, 7.4, 20.0, 90)): condensador(b, x, y, z, yaw)
    for x, y, z, yaw, w, h in ((-22.2, 5.5, 3.56, 180, 1.0, 0.6), (-20.0, 5.0, 20.44, 0, 1.2, 0.7), (-9.44, 5.2, 16.2, -90, 1.2, 0.7), (9.44, 5.2, 13.6, 90, 1.2, 0.7), (28.2, 5.2, 20.4, 0, 1.2, 0.7), (34.44, 4.4, -16.8, 90, 1.8, 1.2), (13.56, 4.4, -17.2, -90, 1.8, 1.2), (-56.44, 3.4, -17.0, -90, 1.8, 1.0), (28.0, 4.4, -20.44, 180, 1.8, 1.2)): respiro(b, x, y, z, yaw, w, h)
    for pts in (((33.9, 6.4, 3.48), (33.9, 3.1, 3.48), (28.6, 3.1, 3.48), (28.6, 2.5, 3.48)), ((-34.0, 6.4, 3.48), (-34.0, 3.05, 3.48), (-18.4, 3.05, 3.48), (-18.4, 2.5, 3.48)), ((34.55, 9.1, -19.2), (34.55, 1.0, -19.2), (34.55, 1.0, -13.6), (34.55, 0.0, -13.6)), ((13.45, 9.1, -5.2), (13.45, 0.9, -5.2), (13.45, 0.9, -9.6), (13.45, 0.0, -9.6)), ((31.2, 9.1, -3.45), (31.2, 1.2, -3.45), (26.0, 1.2, -3.45), (26.0, 0.0, -3.45)), ((-56.55, 6.4, -22.6), (-56.55, 0.8, -22.6), (-56.55, 0.8, -14.2), (-56.55, 0.0, -14.2)), ((-51.0, 6.4, -8.45), (-51.0, 0.0, -8.45)), ((-34.6, 6.4, -8.45), (-34.6, 1.0, -8.45), (-38.0, 1.0, -8.45), (-38.0, 0.0, -8.45)), ((-28.4, 6.4, 20.55), (-28.4, 2.9, 20.55), (-33.6, 2.9, 20.55), (-33.6, 2.5, 20.55))): tubulacao(b, pts, 0.07, claro_)
    for x, z, y in ((-3.4, 21.0, 10.3), (4.6, 13.0, 10.3), (22.4, 9.0, 6.9), (30.6, 16.4, 6.9), (-29.8, 8.0, 6.9), (-21.0, 17.0, 6.9), (17.0, -7.0, 9.7), (31.0, -17.0, 9.7)): exaustor(b, x, y, z, 0.3, 1.0)
    b.k.tube((-6.6, 10.2, 15.6), (-6.6, 12.22, 15.6), 0.3, None, 14, aco)
    b.k.tube((-6.6, 12.2, 15.6), (-6.6, 12.5, 15.6), 0.46, 0.1, 14, laranja)
    for q in range(3): b.k.tube((-6.6 + math.cos(q * 2.094) * 0.26, 12.05, 15.6 + math.sin(q * 2.094) * 0.26), (-6.6 + math.cos(q * 2.094) * 0.26, 12.24, 15.6 + math.sin(q * 2.094) * 0.26), 0.025, None, 5, aco)
    for x, z, yaw, texto, cor in ((29.6, -3.57, 0, 'POÇO', branco), (24.0, -20.43, 180, 'GELO ANTIGO', branco)):
        meia = len(texto) * 0.34 + 0.4
        with b.frame(x, 8.1, z, yaw):
            b.k.tijolo(-meia, -0.55, 0, meia, 0.55, 0.1, aco)
            escrita(b, texto, 0, 0, 0.115, 0, 0.7, cor, 'k', placa=(meia * 2 - 0.2, 1.0))


def monte(b, x, z, w, d, h, semente):
    n = 14
    rng = random.Random(semente)
    jeito = [rng.uniform(0.85, 1.15) for _ in range(n)]
    anel = lambda f, y: [Vector((x + math.cos(math.tau * q / n) * w / 2 * f * jeito[q], y, z + math.sin(math.tau * q / n) * d / 2 * f * jeito[q])) for q in range(n)]
    loft(b.k, [anel(f, h * y - 0.06) for f, y in ((1.0, 0.0), (0.86, 0.3), (0.62, 0.68), (0.34, 0.93), (0.12, 1.0))], 'Snow')


def estacao():
    o = Obra('estacao_polar', 'TUNDRA/', 'Estação Polar')
    o.alcance = 100.0
    nucleo(o)
    laboratorio(o)
    dormitorio(o)
    estufa(o)
    observatorio(o)
    perfuracao(o)
    hangar(o)
    leste = tubo_(o, 'tubo_l', [(9.7, 17.3, 8.7, 11.1)], [(13.5, 9.9)], [(13.5, 0), (13.5, 1)])
    leste.abre('tubo_l_0', 'fora', 'o', 9.9, 1.8, 2.45, **passa), leste.abre('tubo_l_0', 'fora', 'l', 9.9, 1.8, 2.45, **passa)
    for l in 'ns': leste.janela('tubo_l_0', l, 13.5, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    oeste = tubo_(o, 'tubo_o', [(-17.3, -9.7, 11.4, 13.8)], [(-13.5, 12.6)], [(-13.5, 0), (-13.5, 1)])
    oeste.abre('tubo_o_0', 'fora', 'o', 12.6, 1.8, 2.45, **passa), oeste.abre('tubo_o_0', 'fora', 'l', 12.6, 1.8, 2.45, **passa)
    for l in 'ns': oeste.janela('tubo_o_0', l, -13.5, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    norte = tubo_(o, 'tubo_n', [(-26.0, -23.6, 20.7, 28.3)], [(-24.8, 24.5)], [(24.5, 0), (24.5, 1)])
    norte.abre('tubo_n_0', 'fora', 'n', -24.8, 1.8, 2.45, **passa), norte.abre('tubo_n_0', 'fora', 's', -24.8, 1.8, 2.45, **passa)
    for l in 'lo': norte.janela('tubo_n_0', l, 24.5, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    horta = tubo_(o, 'tubo_h', [(-15.3, -4.6, 32.8, 35.2), (-7.0, -4.6, 24.7, 32.4)], [(-10.4, 34.0), (-5.8, 34.0), (-5.8, 28.4)], [(28.4, 0), (28.4, 1), (-10.4, 0), (-10.4, 1)])
    horta.abre('tubo_h_0', 'fora', 'o', 34.0, 1.8, 2.45, **passa), horta.abre('tubo_h_0', 'tubo_h_1', 's', -5.8, 1.8, 2.45, **passa), horta.abre('tubo_h_1', 'fora', 's', -5.8, 1.8, 2.45, **passa)
    for l in 'lo': horta.janela('tubo_h_1', l, 28.4, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    for l in 'ns': horta.janela('tubo_h_0', l, -10.4, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    ceu_ = tubo_(o, 'tubo_c', [(5.4, 17.92, 32.8, 35.2), (5.4, 7.8, 24.7, 32.4)], [(12.0, 34.0), (6.6, 34.0), (6.6, 28.4)], [(28.4, 0), (28.4, 1), (12.0, 0), (12.0, 1)])
    ceu_.abre('tubo_c_0', 'fora', 'l', 34.0, 1.8, 2.45, **passa), ceu_.abre('tubo_c_0', 'tubo_c_1', 's', 6.6, 1.8, 2.45, **passa), ceu_.abre('tubo_c_1', 'fora', 's', 6.6, 1.8, 2.45, **passa)
    for l in 'lo': ceu_.janela('tubo_c_1', l, 28.4, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    for l in 'ns': ceu_.janela('tubo_c_0', l, 12.0, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    alto2 = tubo_(o, 'tubo_a', [(23.8, 26.2, 20.7, 26.92)], [(25.0, 23.8)], [(23.8, 0), (23.8, 1)])
    alto2.abre('tubo_a_0', 'fora', 'n', 25.0, 1.8, 2.45, **passa), alto2.abre('tubo_a_0', 'fora', 's', 25.0, 1.8, 2.45, **passa)
    for l in 'lo': alto2.janela('tubo_a_0', l, 23.8, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    sul = tubo_(o, 'tubo_s', [(20.8, 23.2, -3.3, 3.3)], [(22.0, 0.0)], [(0.0, 0), (0.0, 1)])
    sul.abre('tubo_s_0', 'fora', 'n', 22.0, 1.8, 2.45, **passa), sul.abre('tubo_s_0', 'fora', 's', 22.0, 1.8, 2.45, **passa)
    for l in 'lo': sul.janela('tubo_s_0', l, 0.0, 0.9, 0.9, 1.15, tipo='janela_navio', cor=aco, cor_dentro=claro_)
    caminhos(o)
    fora(o)
    o.depois += [pinturas, lambda: fachadas(o), lambda: neve_peitoris(o)]
    sitio(o, 'nivelado', 95, 16)
    for x, z, w, d, cor in ((0, 16, 19, 17, 'JumpOrange'), (26, 12, 17, 17, 'EyeWhite'), (-26, 12, 17, 17, 'JumpOrange'), (-24, 34, 17, 11, 'EyeWhite'), (24, -12, 21, 17, 'LabTeal'), (-41, -17, 31, 17, 'JumpOrange')): o.ponto(None, 'marca', cor, x, 0, z, 0, w, 0, d)
    o.ponto(None, 'marca', 'EyeWhite', 25, 0, 34, 0, 14, 1, 14)
    o.ponto(None, 'marca', 'SnowShadow', 0, 0, pistaZ, 0, 2 * meiaPista, 0, 2 * meiaLargura)
    o.vistas += [('chegada', (2, 1.8, 62), (0, 6, 20), 22), ('largo', (-9, 1.8, 46), (8, 6, 26), 18), ('sul', (-6, 1.8, -10), (0, 6, 12), 20), ('leste', (47, 1.8, 26), (24, 6, 10), 20), ('perfura', (44, 1.8, -32), (24, 8, -12), 22), ('hangar', (-30, 1.8, -38), (-46, 4, -18), 20), ('pista', (-72, 1.8, -48), (0, 4, -40), 30), ('embaixo', (-16, 1.7, 8), (0, 1.6, 18), 16), ('voo', (62, 42, 74), (0, 2, 4), 40), ('voo_sul', (-52, 40, -84), (0, 2, 0), 40), ('mesa', (6.4, 4.7, 9.2), (-4, 4.0, 12.5), 14), ('coisa', (31.0, fundoY + 1.7, -12.6), (31.0, fundoY + 3.4, -21), 12), ('bloco', (29.0, 4.7, 5.0), (31.8, 4.4, 7.6), 8), ('poco', (24.0, 1.7, -8.0), (24.0, 0.0, -13.0), 12), ('luneta', (28.6, 8.6, 38.0), (24.6, 9.0, 33.6), 10)]
    o.saque_nas_salas({'nucleo/refeitorio': ('Kitchen', 5), 'nucleo/cozinha': ('Kitchen', 5), 'nucleo/vestibulo': ('Clothing', 4), 'nucleo/biblioteca': ('Office', 4), 'lab/lab': ('Pharmacy', 5), 'lab/exame': ('Office', 3), 'dormitorio/quarto_1': ('Bedroom', 4), 'dormitorio/quarto_2': ('Bedroom', 4), 'dormitorio/enfermaria': ('Pharmacy', 5), 'dormitorio/jogos': ('Living', 3), 'estufa/estufa': ('Kitchen', 4), 'sonda/salao': ('Tools', 5), 'sonda/galeria': ('Tools', 3), 'sonda/esconderijo': ('Military', 6), 'hangar/galpao': ('Garage', 5), 'hangar/oficina': ('Tools', 5)})
    o.termina()


if __name__ == '__main__': estacao()
