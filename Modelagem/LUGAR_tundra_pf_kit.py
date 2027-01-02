from LUGAR_porto_civico import *
from ABISMO_obra import agua, oitao, piramide
from ABISMO_base import aguas_feitas, de_telhado, pisos
from OFICINA_corpo import cor_piso, borda_piso
from OFICINA_acervo_tundra_neve import neva, monte_neve, pingentes, bolo_neve, lombada

from OFICINA_acervo_tundra_estilo import estilosDoFrio, desenha_tabuado
import OFICINA_acervo_tundra

liso = dict(descasca=False, relevo=0.0, tinta=0.0)


def tabuado_sem_quina(k, u0, u1, y0, y1, livre, e, rng, lugar): desenha_tabuado(k, u0, u1, y0, y1, livre, e, rng, (*lugar[:4], False, *lugar[5:]))


def pinta(nome, de, base, **muda): estilos[nome] = dict(dict(estilos[de], base=base, tons=(base,), raros=(base,), vao=base, **liso), **muda)


pinta('pf_branco', 'civ_creme', 'MushroomCream', moldura='PaintGreen', topo='SnowShadow')
pinta('pf_vermelho', 'civ_creme', 'TimberRed', moldura='EyeWhite', topo='SnowShadow')
pinta('pf_tijolo', 'tijolo', 'Brick', moldura='CastleStoneLight', topo='CastleStone')
for nome_, base_, quina_, moldura_ in (('pf_branco', 'MushroomCream', 'EyeWhite', 'PaintGreen'), ('pf_vermelho', 'TimberRed', 'EyeWhite', 'EyeWhite')): estilos[nome_ + '_tabua'] = dict(estilosDoFrio['tabua_vermelha'], base=base_, tons=(base_,), tabuas=(base_,), mata=base_, quina_cor=quina_, moldura=moldura_, topo='SnowShadow', vao=base_, passo=0.42, desenho=tabuado_sem_quina)
estilos['pf_pedra'] = dict(estilos['sala'], tinta=0.3, relevo=0.24, alto=0.05, moldura='CastleStoneLight', topo='CastleStoneLight', descasca=False)
estilos['pf_pedra_clara'] = dict(estilos['nobre'], tons=('CastleStone', 'FloorTile', 'StoneDust'), tinta=0.34, relevo=0.24, alto=0.05, moldura='PaintGreen', topo='CastleStoneLight', descasca=False)
pinta('pf_lambri', 'civ_creme', 'WoodDark', moldura='WoodLight')
pinta('pf_tabuado', 'civ_creme', 'WoodLight', moldura='WoodDark')
pinta('pf_creme', 'civ_creme', 'PlasterCream', moldura='WoodDark')
pinta('pf_verdinho', 'civ_menta', 'PlasterMint', moldura='EyeWhite')
pinta('pf_frio', 'civ_azulejo', 'LabWhite', moldura='SteelGrayLight')
estilos['pf_sala'] = dict(estilos['pf_creme'], meia=(1.15, 'pf_lambri'))
estilos['pf_verde'] = dict(estilos['pf_creme'], base='PlasterCream', meia=(1.3, 'pf_verdinho'), moldura='EyeWhite')
estilos['pf_banho'] = dict(estilos['civ_creme'], meia=(2.1, 'pf_frio'), moldura='EyeWhite')
estilos['pf_cobre'] = dict(estilos['ardosia'], base='RoofGreen', tons=('RoofGreen', 'TrinitMid'), raros=('CopperWorn',), topo='TrinitMid')
estilos['pf_ardosia'] = dict(estilos['ardosia'], base='RoofSlate', tons=('RoofSlate', 'RoofSlateDark'), raros=('CastleRoofDark',), topo='CastleRoofDark')
pisos.update({'pf_neve': dict(lado=(2.2, 2.2), tons=('SnowMid', 'Snow'), chance=0.35), 'pf_taco': dict(lado=(1.3, 0.32), tons=('WoodLight', 'PlankLight', 'PlankDark', 'WoodLight'), chance=1.0), 'pf_hidraulico': dict(lado=(0.8, 0.8), xadrez=('Marble', 'TrinitMid')), 'pf_vinho': dict(lado=(0.9, 0.9), xadrez=('PlasterCream', 'TimberRedDark'))})
cor_piso.update(pf_neve='Snow', pf_taco='WoodLight', pf_hidraulico='Marble', pf_vinho='PlasterCream')
borda_piso.update(pf_neve='SnowShadow', pf_taco='WoodDark', pf_hidraulico='CastleStone', pf_vinho='TimberRedDark')


def sarrafos(b, p, yaw, m, y, h, cor, passo=0.42):
    n = 2 * round(m / passo)
    with b.frame(*p, yaw):
        cume = lambda u: y + max(0.0, h * (1 - abs(u) / m) - 0.03)
        for i in range(n):
            a, e = -m + 2 * m * i / n + 0.004, -m + 2 * m * (i + 1) / n - 0.004
            pts = [q for q in ((a, y + 0.01), (e, y + 0.01), (e, cume(e)), (a, cume(a)))]
            b.d.pol([(u, v, 0.012) for u, v in pts], cor)
        for i in range(1, n):
            u = -m + 2 * m * i / n
            topo = h * (1 - abs(u) / m) - 0.05
            if topo > 0.15: b.d.tijolo(u - 0.028, y, 0, u + 0.028, y + topo, 0.034, cor, sem='tb')


def telhado_vale(c, x0, x1, z0, z1, y, h, e, oitoes, empenas=(), torres=(), b=0.55, yaw=0, pontas=(True, True), seed=3, dentro='forro', mata=None):
    meia, zc, t = (z1 - z0) / 2, (z0 + z1) / 2, c.te
    s = h / meia
    yb, X0, X1 = y - s * b, x0 - b * pontas[0], x1 + b * pontas[1]
    hc = s * empenas[0][1] if empenas else 0
    yt, zv = y + hc, z1 - hc / s
    if torres and not empenas:
        zv = torres[0][2]
        yt = y + s * (z1 - zv)
        hc = yt - y
    c.tetos.append((x0, x1, z0, z1, y, s, 'x') if not yaw else (z0, z1, -x1, -x0, y, s, 'z'))

    def faz():
        q, n = c.b, [seed]

        def chapa(*p):
            n[0] += 1
            agua(q, *p, e, seed=n[0])
            pol = aguas_feitas[-1]
            if len(pol) == 4:
                d = (pol[1] - pol[0]).normalized() * 0.01
                aguas_feitas[-1] = [pol[0] - d, pol[1] + d, pol[2] + d, pol[3] - d]
        with q.frame(c.x, c.y0, c.z, c.yaw), q.frame(0, 0, 0, yaw):
            chapa((X1, yb, z0 - b), (X0, yb, z0 - b), (X0, y + h, zc), (X1, y + h, zc))
            pedacos, xb, xt = [], X0, X0
            for tipo, a, r in sorted([('empena', g[0], g[1]) for g in empenas] + [('torre', g[0], g) for g in torres], key=lambda g: g[1]):
                if tipo == 'empena':
                    pedacos.append((xb, a - r - b, xt, a, z1 + b))
                    xb, xt = a + r + b, a
                else:
                    pedacos += [(xb, r[0], xt, r[0], z1 + b), (r[0], r[1], r[0], r[1], r[2])]
                    xb = xt = r[1]
            pedacos.append((xb, X1, xt, X1, z1 + b))
            for b0, b1, t0, t1, zb in pedacos:
                base = y + s * (z1 - zb)
                if b1 - b0 < 0.05 and hc:
                    chapa((t1, yt, zv), (t0, yt, zv), (b0, base, zb), (b0, base, zb))
                    chapa((t0, yt, zv), (t1, yt, zv), (t1, y + h, zc), (t0, y + h, zc))
                    continue
                if hc:
                    if zb - zv > 0.05: chapa((b0, base, zb), (b1, base, zb), (t1, yt, zv), (t0, yt, zv))
                    chapa((t0, yt, zv), (t1, yt, zv), (t1, y + h, zc), (t0, y + h, zc))
                else: chapa((b0, base, zb), (b1, base, zb), (t1, y + h, zc), (t0, y + h, zc))
            for a, r, zf in empenas:
                chapa((a - r - b, yb, z1 + b), (a - r - b, yb, zf + b), (a, yt, zf + b), (a, yt, zv))
                chapa((a + r + b, yb, zf + b), (a + r + b, yb, z1 + b), (a, yt, zv), (a, yt, zf + b))
                oitao(q, a, zf - t / 2, 0, r * 2, y, hc, t, oitoes, dentro, (), n[0] + 5)
            for x, giro_, vale in ((x0 + t / 2, -90, pontas[0]), (x1 - t / 2, 90, pontas[1])):
                if vale: oitao(q, x, zc, giro_, z1 - z0, y, h, t, oitoes, dentro, (), n[0] + 9)
    c.telhados.append(faz)

    def beirais():
        with c.quadro(), c.b.frame(0, 0, 0, yaw):
            for a, r, zf in empenas:
                renda(c.b, (a, 0, zf + b), 0, r + b, yb, yt)
                if mata: sarrafos(c.b, (a, 0, zf), 0, r, y, hc, mata)
            for x, giro_, vale in ((X0, -90, pontas[0]), (X1, 90, pontas[1])):
                if vale:
                    renda(c.b, (x, 0, zc), giro_, meia + b, yb, y + h)
                    if mata: sarrafos(c.b, (x0 if giro_ < 0 else x1, 0, zc), giro_, meia, y, h, mata)
    c.obra.depois.append(beirais)


rendas = {'cor': 'EyeWhite'}


def prisma_z(k, pts, z0, z1, cor):
    if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1])) < 0: pts = pts[::-1]
    k.pol([(x, y, z1) for x, y in pts], cor)
    k.pol([(x, y, z0) for x, y in reversed(pts)], cor)
    for (x0_, y0_), (x1_, y1_) in zip(pts, pts[1:] + pts[:1]): k.quad((x0_, y0_, z0), (x1_, y1_, z0), (x1_, y1_, z1), (x0_, y0_, z1), cor)


def renda(b, p, yaw, m, yb, yt):
    cor = rendas['cor']
    with b.frame(*p, yaw):
        for s in (-1, 1):
            prisma_z(b.k, [(s * m, yb - 0.26), (0, yt - 0.26), (0, yt + 0.02), (s * m, yb + 0.02)], -0.01, 0.05, cor)
            n = max(3, round(math.hypot(m, yt - yb) / 0.42))
            for i in range(n):
                u0, u1 = i / n, (i + 1) / n
                f = lambda u, d: (s * m * (1 - u), yb + (yt - yb) * u - 0.26 + d)
                prisma_z(b.d, [f(u0 + 0.01, 0.01), f(u1 - 0.01, 0.01), f(u1 - 0.12 / n * 2, -0.12), f((u0 + u1) / 2, -0.2), f(u0 + 0.12 / n * 2, -0.12)], 0.0, 0.035, cor)
        prisma_z(b.k, [(-0.09, yt - 0.62), (0, yt - 0.74), (0.09, yt - 0.62), (0.09, yt - 0.1), (-0.09, yt - 0.1)], 0.0, 0.075, cor)


def fogo(c, sala, lado, u, topo, nome='lareira_pedra', cor='CastleStone', meia=1.08):
    s = c.salas[sala]
    x0, x1, z0, z1 = s.caixa
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
    faixa = sorted((borda, borda - sinal * 0.5))
    c.solido(*((u - meia, u + meia, *faixa) if eixo else (*faixa, u - meia, u + meia)), s.y, s.y + s.h, cor)
    q = s.encosta(nome, lado, u, folga=0.51)
    if topo:
        m = 0.5
        for a, e, r in ((s.y + s.h, topo, m), (topo - 0.3, topo, m + 0.1)):
            f = sorted((borda + sinal * (r - m), borda - sinal * (0.62 + r - m)))
            c.solido(*((u - r, u + r, *f) if eixo else (*f, u - r, u + r)), a, e, cor if r == m else 'CastleStoneDark')
        w = borda - sinal * 0.31
        c.obra.ponto(s, 'fumaca', '', u if eixo else w, topo + 0.25, w if eixo else u, 0, 0.45, 7)
    return q


def festa(c, borda, y=2.72):
    if 'tu_festao' in acervo: fora_em(c, 'tu_festao', 'n', 0, y, borda)


def quinas(c, cor, *lista, w=0.36, sai=0.09):
    for lado, borda, us, y0, y1 in lista: pilastras(c, lado, borda, us, y0, y1, w, sai, cor)


def beira_da_parede(c, *trechos):
    def faz():
        with c.quadro():
            for i, (x0, z0, x1, z1) in enumerate(trechos): lombada(bloco('neve_beira_' + c.nome), [(x0, 0, z0), (x1, 0, z1)], 0.82, 0.42, 5 + i, fundo=0.05, treme=0.4, passo=0.7)
    c.obra.depois.append(faz)


def chamine_fora(c, lado, u, topo, y=2.6, cor='CastleStone'):
    borda, sinal = {'l': (c.borda_l, 1), 'o': (-c.borda_l, -1)}[lado]
    faixa = sorted((borda - sinal * 0.05, borda + sinal * 0.62))
    for m, a, e, q in ((0.85, -1.2, y, cor), (0.72, y, y + 0.2, 'CastleStoneDark'), (0.5, y + 0.2, topo, cor), (0.6, topo, topo + 0.24, 'CastleStoneDark')): c.solido(*faixa, u - m, u + m, a, e, q, fora=True)
    c.obra.ponto(list(c.salas.values())[0], 'fumaca', '', sum(faixa) / 2, topo + 0.5, u, 0, 0.45, 7)


def faixa_de_pedra(c, lado, borda, u0, u1, ys, cor='CastleStoneLight', alto=0.16, sai=0.07):
    eixo, sinal = lados_ret[lado]
    for y in ys:
        n = max(1, round((u1 - u0) / 0.4))
        for i in range(n):
            p = [u0 + (u1 - u0) * (i + k) / n for k in (0, 0.5, 1)]
            if any(c_fura(c, lado, u, y - 0.15, y + alto + 0.15) for u in p): continue
            f = sorted((borda - sinal * 0.03, borda + sinal * sai))
            c.solido(*((p[0], p[2], *f) if eixo else (*f, p[0], p[2])), y, y + alto, cor, fora=True)


def c_fura(c, lado, u, y0, y1):
    for f in c.aber:
        s = c.salas[f['de']]
        if f['para'] == 'fora' and f['lado'] == lado and abs((f['u'] if f['u'] is not None else s.centro[0]) - u) < f['w'] / 2 + 0.36 and s.y + f['lo'] < y1 and s.y + f['hi'] > y0: return True
    return False


def descidas(c, *pontos, cor='CopperWorn'):
    def faz():
        with c.quadro():
            for x, z, topo, nx, nz in pontos:
                px, pz = x + nx * 0.1, z + nz * 0.1
                tubulacao(c.b, ((px + nx * 0.34, topo + 0.12, pz + nz * 0.34), (px, topo - 0.24, pz), (px, 0.22, pz), (px + nx * 0.22, 0.1, pz + nz * 0.22)), 0.055, cor)
    c.obra.depois.append(faz)


def tudo_aceso(o): o.janelas_da_noite = lambda chance=1.0: Obra.janelas_da_noite(o, 1.0)


def lustres(s, *pts, nome='lustre_ferro', alcance=14, forca=2.4):
    for x, z in pts: s.teto(nome, x, z, cor='TorchGlow', alcance=alcance, forca=forca)
