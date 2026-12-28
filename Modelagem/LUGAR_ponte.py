from OFICINA import *
from OFICINA_escada import vira
from ABISMO_natureza import cristais, capim, pedras, cogumelos

soterrado[0] = -43.5
troca = {'n': 's', 's': 'n', 'l': 'o', 'o': 'l'}


def suave(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3 - 2 * t)


def garganta(x, z):
    y = -42 * (1 - suave((abs(z) - 19.5) / 6.5))
    d = abs(z - 13.8 * (1 - suave((abs(x) - 22) / 30)))
    return y - 1.15 * (1 - suave((d - 2.6) / 4.4)) * (1 - suave((abs(z) - 19.5) / 3))


class Portaria:
    def __init__(self, o, c, s):
        self.o, self.c, self.s, self.fim = o, c, s, '_n' if s > 0 else '_s'

    def faixa(self, a, b): return sorted((self.s * a, self.s * b))

    def lado(self, q): return q if self.s > 0 else troca[q]

    def sala(self, nome, x0, x1, z0, z1, y, h=3.4, **op): return self.c.sala(nome + self.fim, *self.faixa(x0, x1), *self.faixa(z0, z1), y, h, **op)

    def solido(self, x0, x1, z0, z1, y0, y1, cor=None, fora=False): self.c.solido(*self.faixa(x0, x1), *self.faixa(z0, z1), y0, y1, cor, fora)

    def abre(self, de, para, lado, u, w, h, tipo='arco', **op): self.c.abre(de + self.fim, para + self.fim if para != 'fora' else para, self.lado(lado), self.s * u, w, h, tipo, **op)

    def porta(self, de, para, lado, u, w=1.3, h=2.5): self.c.porta(de + self.fim, para + self.fim if para != 'fora' else para, self.lado(lado), self.s * u, w, h)

    def janela(self, de, lado, u, w, h, y, tipo): self.c.janela(de + self.fim, self.lado(lado), self.s * u, w, h, y, tipo)

    def escada(self, de, para, x, z, rumo, w, **op): self.c.escada(de + self.fim, para + self.fim, self.s * x, self.s * z, self.lado(rumo), w, 'U', 'pedra', 'd', 'pedra', **op)

    def poe(self, sala, nome, x, z, yaw=0, **op): return sala.poe(nome, self.s * x, self.s * z, yaw + (0 if self.s > 0 else 180), **op)

    def encosta(self, sala, nome, lado, u, **op): return sala.encosta(nome, self.lado(lado), self.s * u, **op)

    def parede(self, nome, x, y, z, yaw): return self.o.item(None, nome, self.s * x, y, self.s * z, yaw + (0 if self.s > 0 else 180), corpo=self.c)

    def posto(self, sala, x, z, yaw, quem, coleira=12): sala.posto(self.s * x, self.s * z, yaw + (0 if self.s > 0 else 180), quem, coleira)

    def guarda(self, x, z, yaw, quem, coleira=14): self.o.posto(self.s * x, self.s * z, yaw + (0 if self.s > 0 else 180), quem, coleira)

    def caixa(self, sala, tipo, lado, u): sala.caixa_saque(tipo, self.lado(lado), self.s * u)

    def saque(self, sala, x, z, tag): sala.saque(self.s * x, self.s * z, tag)


def portaria(o, c, s):
    p = Portaria(o, c, s)
    p.sala('pista', -6.2, 6.2, 6.4, 28.2, 0.05, ceu=True, piso='laje', laje=1.2, fundo=1.2)
    p.sala('soleira', -4.5, 4.5, 28.2, 29.2, 0.05, ceu=True, piso='laje')
    tunel = p.sala('tunel', -4.6, 4.6, 29.9, 37.5, 0.05, 6.4, piso='laje', parede='castelo', teto='CastleStoneDark')
    guarita = p.sala('guarita', 5.2, 11.8, 28.9, 38.9, 0.05, 6.35, piso='laje', parede='sala', teto='WoodDark')
    porteiro = p.sala('porteiro', -11.8, -5.2, 28.9, 38.9, 0.05, 6.35, piso='laje', parede='sala', teto='WoodDark')
    camara = p.sala('camara', -4.6, 4.6, 29.9, 37.5, 7.2, 4.2, piso='tabua', parede='sala', teto='PlankDark')
    leste = p.sala('leste', 5.2, 11.8, 28.9, 38.9, 7.2, 4.2, piso='tabua', parede='sala', teto='PlankDark')
    quarto = p.sala('quarto', -11.8, -5.2, 28.9, 38.9, 7.2, 4.2, piso='tabua', parede='reboco_creme', teto='PlankDark')
    altoL = p.sala('altoL', 4.5, 12.5, 28.2, 39.6, 11.9, ceu=True, piso='laje')
    altoC = p.sala('altoC', -4.5, 4.5, 29.2, 38.2, 11.9, ceu=True, piso='laje')
    altoO = p.sala('altoO', -12.5, -4.5, 28.2, 39.6, 11.9, ceu=True, piso='laje')
    passarela = p.sala('passarela', -1.5, 1.5, 6.4, 29.2, 7.2, 2.7, piso='tabua', parede='sala', teto='PlankDark', cobre=0.4, laje=0.6)
    for q in (altoL, altoC, altoO): c.parapeito(q, 1.0, 0.45, 1.2)
    c.parapeito(c.salas['pista' + p.fim], 1.1, 0.5)
    tunel.luz(0, 4.6, s * 33.7, alcance=12)
    p.abre('tunel', 'soleira', 's', 0, 8, 6)
    p.abre('tunel', 'fora', 'n', 0, 8, 6)
    p.abre('tunel', 'guarita', 'l', 30.9, 1.7, 3.2)
    p.abre('tunel', 'porteiro', 'o', 33.7, 2.4, 3.2)
    p.porta('porteiro', 'fora', 'o', 33.7)
    p.abre('camara', 'leste', 'l', 30.9, 1.7, 3.1)
    p.abre('camara', 'quarto', 'o', 33.7, 2.4, 3.0)
    p.abre('camara', 'passarela', 's', 0, 1.9, 2.55)
    p.escada('guarita', 'leste', 6.05, 31.8, 'n', 1.7, vao=3.2)
    p.escada('leste', 'altoL', 6.05, 31.8, 'n', 1.7, vao=3.2, degraus=30, piso=5.4 / 14)
    for x in (-2.7, 0, 2.7): p.janela('camara', 'n', x, 1.6, 2.2, 0.9, 'janela_arco')
    for x in (-3.3, 3.3): p.janela('camara', 's', x, 1.4, 2.0, 0.9, 'vazia')
    for sala_, xs in (('leste', (6.5, 10.5)), ('quarto', (-6.5, -10.5))):
        for x in xs:
            if sala_ == 'quarto': p.janela(sala_, 'n', x, 1.5, 2.1, 0.95, 'janela_arco')
            p.janela(sala_, 's', x, 1.5, 2.1, 0.95, 'janela_arco')
    for x in (-10.4, -7.4): p.janela('porteiro', 's', x, 1.4, 2.2, 1.2, 'janela_arco')
    for x in (-10.4, -6.6): p.janela('porteiro', 'n', x, 1.5, 2.2, 1.1, 'janela_arco')
    p.janela('guarita', 's', 7.4, 1.4, 2.2, 1.2, 'janela_arco')
    p.janela('guarita', 'n', 8.5, 2.4, 1.75, 4.45, 'janela_arco')
    p.janela('leste', 'n', 8.5, 2.0, 1.15, 2.95, 'janela_arco')
    p.janela('leste', 'l', 30.4, 1.5, 2.1, 0.95, 'janela_arco')
    for z in (30.7, 36.9): p.janela('quarto', 'o', z, 1.5, 2.1, 0.95, 'janela_arco')
    for z in (9.4, 12.6, 15.8, 19.0, 22.2, 25.4):
        for q in 'lo': p.janela('passarela', q, z, 1.9, 1.5, 0.85, 'vazia')
    for z in (11.0, 17.3, 23.6):
        for m in (-1, 1):
            for x0, x1, y0, y1 in ((4.6, 5.9, 0.0, 6.6), (3.8, 4.6, 5.2, 6.6), (2.9, 3.8, 5.75, 6.6)): p.solido(m * x0, m * x1, z - 0.55, z + 0.55, y0, y1, 'CastleStone')
        p.solido(-2.9, 2.9, z - 0.55, z + 0.55, 6.1, 6.6, 'CastleStone')
    for z in (29.0, 38.3): p.solido(12.5, 12.95, z, z + 1.0, -0.6, 6.62, 'CastleStoneLight', True)
    for x in (12.5, -12.75): p.solido(x, x + 0.25, 28.9, 39.4, 6.62, 6.95, 'CastleStoneLight', True)
    for z in (31.4, 36.6): p.parede('tocha_parede', 12.512, 2.6, z, 90)
    p.parede('tocha_parede', -12.512, 2.2, 35.3, -90)
    o.ponto(None, 'mastro', '', s * 12.85, 11.2, s * 33.2, 90 * s, 1.8, 3.9, corpo=c)
    p.solido(-6.4, 6.4, 6.4, 28.2, -0.5, -0.1, 'CastleStoneLight', True)
    p.solido(-6.2, 6.2, 6.4, 7.2, -44, -9.6, None, True)
    p.solido(-6.2, 6.2, 22.2, 28.2, -44, -1.0, None, True)
    for x0 in (4.5, -12.5):
        x1 = x0 + 8
        for x in (x0, x1 - 0.9):
            for z in ((28.2, 38.7) if x in (4.5, -5.4) else (28.2, 33.45, 38.7)): p.solido(x, x + 0.9, z, z + 0.9, 11.9, 15.2, 'CastleStoneLight')
        for a in ((x0, x1, 28.2, 28.8), (x0, x1, 39.0, 39.6), (x0, x0 + 0.6, 28.8, 39.0), (x1 - 0.6, x1, 28.8, 39.0)): p.solido(*a, 15.2, 15.7, 'WoodDark')

        def pavilhao(q=(*p.faixa(x0, x1), *p.faixa(28.2, 39.6))):
            with c.quadro(): piramide(c.b, *q, 15.3, 5.4, 'ardosia', 0.6, 3.4)
        c.telhados.append(pavilhao)

    def coberta(q=p.faixa(6.4, 29.2)):
        with c.quadro(): telhado(c.b, -2.2, 2.2, *q, 10.3, 1.45, 'z', 'ardosia', 0.5, None, 0.5, abas=(False, False), ponta=False)
    c.telhados.append(coberta)

    def arco():
        b = bloco('vao' + p.fim)
        with b.frame(0, 0, 0, 0 if s > 0 else 180):
            n, r, cz = 20, 7.5, 14.7
            pt = lambda i, rr: (cz - rr * math.cos(math.pi * i / n), -9.6 + rr * math.sin(math.pi * i / n))
            topo = -1.15
            for i in range(n):
                (z0, y0), (z1, y1) = pt(i, r), pt(i + 1, r)
                b.k.quad((-6.2, y0, z0), (6.2, y0, z0), (6.2, y1, z1), (-6.2, y1, z1), 'CastleStoneDark')
                for x, k in ((6.2, 1), (-6.2, -1)):
                    f = [(x, y0, z0), (x, topo, z0), (x, topo, z1), (x, y1, z1)]
                    b.k.quad(*(f if k > 0 else f[::-1]), 'CastleStone')
                b.casco([(x, y, z) for x in (-6.2, 6.2) for y, z in ((y0, z0), (y1, z1), (topo, z0), (topo, z1))])
                (w0, v0), (w1, v1) = pt(i, r + 0.95 if i % 2 else r + 0.75), pt(i + 1, r + 0.95 if i % 2 else r + 0.75)
                v0, v1 = min(v0, topo + 0.3), min(v1, topo + 0.3)
                for x, k in ((6.2, 1), (-6.2, -1)):
                    X = x + k * 0.14
                    cor = 'CastleStoneLight' if i % 2 else 'StoneBlock'
                    f = [(X, y0, z0), (X, v0, w0), (X, v1, w1), (X, y1, z1)]
                    b.k.quad(*(f if k > 0 else f[::-1]), cor)
                    for a, d in ((0, 3), (1, 2)):
                        u, v = f[a], f[d]
                        g = [u, v, (x, v[1], v[2]), (x, u[1], u[2])]
                        b.k.quad(*(g if (k > 0) == (a == 0) else g[::-1]), cor)
            for z0, z1 in ((7.2, 7.75), (21.65, 22.2)): b.k.tijolo(-6.5, -10.2, z0, 6.5, -9.6, z1, 'CastleStoneLight')
    o.depois.append(arco)

    for z in (11.0, 17.3, 23.6):
        for m in (-1, 1): p.parede('tocha_parede', m * 4.59, 2.1, z, -90 * m)
    for z in (14.2, 20.5):
        for m in (-1, 1): p.poe(c.salas['pista' + p.fim], 'braseiro' if m > 0 else 'estatua_guarda', m * 5.05, z, -90 * m)
    for m in (-1, 1):
        p.parede('tocha_parede', m * 4.59, 2.3, 34.6 if m > 0 else 31.2, -90 * m)
        p.parede('estandarte', m * 5.35, 3.0, 39.602, 0)
        p.parede('tocha_parede', m * 11.5, 2.4, 39.602, 0)
        for x, w in (((6.4, 1.2), (10.6, 1.2)) if m > 0 else ((8.5, 1.7),)): o.ponto(None, 'mastro', '', s * m * x, 11.3, s * 39.75, 0 if s > 0 else 180, w, 4.4, corpo=c)
        o.poe('braseiro', s * m * 6.6, s * 41.2)
        p.guarda(m * 5.0, 41.6, 0, 'lanceiro_oco')

    p.encosta(guarita, 'suporte_armas', 's', 9.7)
    p.poe(guarita, 'barril', 11.3, 29.5)
    p.encosta(guarita, 'lanterna_parede', 'l', 30.4, y=1.9)
    p.poe(guarita, 'estatua_guarda', 8.5, 36.4, 180)
    for x in (7.65, 9.35): p.poe(guarita, 'braseiro', x, 35.2)
    p.saque(guarita, 8.5, 33.4, 'Armory')
    mesa = p.poe(porteiro, 'mesa_taverna', -8.5, 36.4, 0)
    for x in (-9.1, -7.9):
        p.poe(porteiro, 'cadeira', x, 35.6, 0)
        p.poe(porteiro, 'cadeira', x, 37.2, 180)
    o.sobre(mesa, 'vela_mesa', 0.6, 0)
    o.sobre(mesa, 'caneca', -0.3, 0.2)
    o.sobre(mesa, 'pao', -0.1, -0.15)
    p.encosta(porteiro, 'suporte_armas', 'n', -8.5)
    p.encosta(porteiro, 'armadura_pe', 'o', 30.4)
    p.encosta(porteiro, 'cama_solteiro', 'l', 30.4)
    p.encosta(porteiro, 'cabide', 'l', 38.4)
    p.encosta(porteiro, 'lanterna_parede', 'o', 35.4, y=1.8)
    p.encosta(porteiro, 'lanterna_parede', 'l', 31.8, y=1.8)
    p.encosta(porteiro, 'tapecaria_a', 'o', 31.4, y=3.4)
    porteiro.teto('lustre_ferro', s * -8.5, s * 33.6)
    p.saque(porteiro, -10.8, 35.6, 'Kitchen')
    p.saque(porteiro, -7.6, 30.6, 'Clothing')

    p.poe(camara, 'tapete_grande', 0, 33.7, 90)
    p.poe(camara, 'mesa_mapa', 0, 34.0, 0)
    p.encosta(camara, 'armadura_pe', 's', -1.75)
    p.encosta(camara, 'armadura_pe', 's', 1.75)
    p.encosta(camara, 'arca', 'n', 1.35)
    p.encosta(camara, 'castical_alto', 'n', -4.1)
    p.encosta(camara, 'castical_alto', 'n', 4.1)
    camara.teto('lustre_ferro', 0, s * 34.0)
    p.saque(camara, 2.6, 35.6, 'Office')
    p.posto(camara, -2.4, 32.0, 180, 'armadura_oca')
    p.encosta(leste, 'suporte_armas', 's', 8.5)
    p.encosta(leste, 'arca', 'l', 29.7)
    p.encosta(leste, 'lanterna_parede', 's', 7.45, y=1.8)
    p.encosta(leste, 'tocha_parede', 'o', 35.0, y=4.0, livre=True)
    p.encosta(leste, 'tocha_parede', 'l', 35.6, y=-0.6, livre=True)
    for x in (6.5, 10.5): p.encosta(leste, 'tocha_parede', 'n', x, y=3.5, livre=True)
    leste.luz(p.s * 8.5, 3.4, p.s * 34.4, alcance=11, forca=1.6)
    p.saque(leste, 7.0, 29.8, 'Armory')
    p.saque(leste, 9.6, 30.8, 'Hunting')
    p.encosta(quarto, 'cama_casal', 'o', 33.7)
    p.encosta(quarto, 'criado_mudo', 'o', 35.1)
    p.encosta(quarto, 'armario', 'n', -8.5)
    escr = p.encosta(quarto, 'comoda', 's', -8.5)
    o.sobre(escr, 'pilha_livros', -0.3, 0)
    o.sobre(escr, 'vela_mesa', 0.3, 0)
    p.poe(quarto, 'tapete_grande', -8.0, 33.7, 90)
    p.encosta(quarto, 'lanterna_parede', 'l', 31.4, y=1.8)
    p.encosta(quarto, 'lanterna_parede', 'l', 36.2, y=1.8)
    p.encosta(quarto, 'quadro_b', 'l', 30.3, y=1.4)
    p.caixa(quarto, 'castelo', 'l', 37.9)
    p.saque(quarto, -10.6, 31.4, 'Bedroom')
    p.saque(quarto, -7.0, 32.0, 'Bedroom')
    for z in (10.9, 17.4, 23.9): passarela.teto('lanterna_teto', 0, s * z)
    p.saque(passarela, 0.7, 14.2, 'General')
    p.poe(altoL, 'braseiro', 11.0, 29.8)
    p.poe(altoO, 'balista', -8.5, 36.4, 0)
    p.poe(altoO, 'braseiro', -11.2, 31.6)
    p.poe(altoO, 'caixote', -6.0, 31.2)
    p.poe(altoO, 'barril', -11.4, 38.0)
    p.posto(altoL, 8.4, 29.8, 180, 'arqueiro_oco')
    p.posto(altoO, -8.5, 31.4, 180, 'arqueiro_oco')
    p.saque(altoO, -6.4, 33.4, 'Hunting')
    p.saque(altoC, 0, 33.7, 'Outdoor')
    return p


def torre(o, c):
    guarda = c.sala('guarda', -11.8, 4.6, -5.7, 5.7, -5.6, 4.3, piso='lajota', parede='sala', teto='PlankDark')
    patamar = c.sala('patamar', 6.3, 11.8, -5.7, 5.7, -5.6, 4.3, piso='lajota', parede='sala', teto='PlankDark')
    varanda = c.sala('varanda', -15.7, -12.5, -3.8, 3.8, -5.6, ceu=True, piso='lajota', laje=0.7, fundo=0.7)
    tunel = c.sala('arco', -4.6, 4.6, -5.7, 5.7, 0.05, 6.4, piso='laje', parede='castelo', teto='CastleStoneDark')
    hall = c.sala('hall', 6.3, 11.8, -5.7, 5.7, 0.05, 6.35, piso='laje', parede='sala', teto='WoodDark')
    revista = c.sala('revista', -11.8, -5.2, -5.7, 5.7, 0.05, 6.35, piso='laje', parede='sala', teto='WoodDark')
    sent = c.sala('sentinelas', -11.8, 4.6, -5.7, 5.7, 7.2, 3.8, piso='tabua', parede='sala', teto='PlankDark')
    cima = c.sala('cima', 6.3, 11.8, -5.7, 5.7, 7.2, 3.8, piso='tabua', parede='sala', teto='PlankDark')
    sino = c.sala('sino', -5.5, 5.5, -5.7, 5.7, 11.7, 5.4, piso='laje', parede='sala', teto='PlankDark')
    altoL = c.sala('altoL', 6.2, 12.5, -6.4, 6.4, 11.7, ceu=True, piso='laje')
    altoO = c.sala('altoO', -12.5, -6.2, -6.4, 6.4, 11.7, ceu=True, piso='laje')
    topo = c.sala('topo', -6.2, 6.2, -6.4, 6.4, 17.8, ceu=True, piso='laje')
    for q in (altoL, altoO, topo): c.parapeito(q, 1.0, 0.45, 1.2)
    c.parapeito(varanda, 1.05, 0.35)
    c.solido(-12.5, 12.5, -6.4, 6.4, -44, -6.0, None, True)
    c.solido(-13.1, 13.1, -7.0, 7.0, -44, -40.4, 'CastleStoneDark', True)
    c.solido(-12.7, 12.7, -6.6, 6.6, -7.0, -6.55, 'CastleStoneLight', True)
    c.solido(-15.0, -12.5, -2.8, 2.8, -6.9, -6.3, 'CastleStone', True)
    c.solido(-14.0, -12.5, -2.8, 2.8, -7.7, -6.9, 'CastleStone', True)
    for y in (-19.0, -29.5): c.solido(-12.75, 12.75, -6.65, 6.65, y - 0.6, y, 'CastleStoneLight', True)
    for z in (-1, 1):
        for x in (-9.4, 9.4): o.ponto(None, 'mastro', '', x, -7.3, z * 6.75, 0 if z > 0 else 180, 2.2, 9.0, corpo=c)
    o.ponto(None, 'mastro', '', 12.75, 11.0, -1.4, 90, 1.8, 3.8, corpo=c)
    for y in (6.95, 11.55): c.solido(-12.65, 12.65, -6.55, 6.55, y - 0.3, y, 'CastleStoneLight', True)
    for a in (-1, 1):
        for b in (-1, 1):
            q = (*sorted((a * 5.3, a * 6.8)), *sorted((b * 5.5, b * 7.0)))
            c.solido(*q, 16.2, 21.0, 'CastleStone')
            c.solido(*sorted((a * 5.7, a * 6.6)), *sorted((b * 5.9, b * 6.8)), 15.6, 16.2, 'CastleStoneDark', True)

            def pinaculo(q=q):
                with c.quadro(): piramide(c.b, *q, 21.1, 3.8, 'ardosia', 0.35)
            c.telhados.append(pinaculo)

    def talhamar():
        b = bloco('talhamar')
        for giro in (0, 180):
            with b.frame(0, 0, 0, giro):
                v = [(12.45, 6.0), (18.0, 0.0), (12.45, -6.0)]
                for i in (0, 1):
                    (x0, z0), (x1, z1) = v[i], v[i + 1]
                    b.k.quad((x0, -44, z0), (x1, -44, z1), (x1, -11, z1), (x0, -11, z0), 'CastleStone')
                    larg = math.hypot(x1 - x0, z1 - z0)
                    yaw = math.degrees(math.atan2(z0 - z1, x1 - x0))
                    with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, yaw): cantaria(b.d, -larg / 2, larg / 2, -43.4, -11, lambda p, q: [(-larg / 2, larg / 2)], 0.0, 1, estilo('paredao'), random.Random(giro + i), giro + i)
                    b.k.tri((x0, -11, z0), (x1, -11, z1), (12.45, -8.2, 0), 'CastleStoneLight')
                b.casco([(x, y, z) for x, z in v for y in (-44, -11)] + [(12.45, -8.2, 0)])
    o.depois.append(talhamar)

    tunel.luz(0, 4.6, 0, alcance=12)
    c.abre('arco', 'pista_n', 'n', 0, 8, 6, 'arco')
    c.abre('arco', 'pista_s', 's', 0, 8, 6, 'arco')
    c.solido(4.6, 6.3, -5.7, 5.7, -5.6, 11.1)
    c.abre('arco', 'hall', 'l', -3.6, 2.4, 3.2)
    c.abre('arco', 'revista', 'o', 0, 2.6, 3.2)
    c.abre('guarda', 'patamar', 'l', -3.5, 2.4, 3.2)
    c.abre('guarda', 'varanda', 'o', 0, 2.6, 3.2)
    c.abre('sentinelas', 'cima', 'l', -3.5, 2.4, 3.0)
    c.abre('sentinelas', 'passarela_n', 'n', 0, 1.9, 2.55)
    c.abre('sentinelas', 'passarela_s', 's', 0, 1.9, 2.55)
    c.abre('sino', 'altoL', 'l', -3.7, 1.8, 2.8)
    c.abre('sino', 'altoO', 'o', 4.2, 1.8, 2.8)
    c.escada('patamar', 'hall', 7.15, -1.4, 'n', 1.7, 'U', 'pedra', 'd', 'pedra', vao=2.1, degraus=30, piso=5.4 / 14)
    c.escada('hall', 'cima', 7.15, -1.4, 'n', 1.7, 'U', 'pedra', 'd', 'pedra', vao=2.1)
    c.escada('cima', 'altoL', 7.15, -1.4, 'n', 1.7, 'U', 'pedra', 'd', 'pedra', vao=2.1, degraus=30, piso=5.4 / 14)
    c.escada('sino', 'topo', -2.82, -4.2, 'n', 1.6, 'U', 'madeira', 'e', 'madeira')
    for q in 'ns':
        c.janela('guarda', q, -9.2, 2.2, 2.2, 0.9, 'janela_arco')
        c.janela('revista', q, -8.6, 1.7, 3.2, 1.1, 'janela_arco')
        for x in (-9.6, -5.6): c.janela('sentinelas', q, x, 1.7, 2.0, 0.9, 'janela_arco')
        for x in (-3.4, 0, 3.4): c.janela('sino', q, x, 2.0, 3.4, 1.0, 'vazia', coluna=False)
    c.janela('hall', 'l', -3.9, 1.5, 2.8, 1.1, 'janela_arco')
    c.janela('hall', 's', 9.05, 1.6, 3.0, 1.1, 'janela_arco')
    c.janela('hall', 'n', 9.05, 2.0, 1.75, 4.45, 'janela_arco')
    c.janela('hall', 'n', 9.05, 1.6, 1.7, 0.5, 'janela_arco')
    c.janela('cima', 'l', -3.9, 1.5, 2.0, 0.95, 'janela_arco')
    c.janela('patamar', 'l', -3.9, 1.5, 2.0, 1.1, 'janela_arco')
    c.janela('patamar', 's', 9.05, 1.6, 2.0, 1.1, 'janela_arco')
    for z in (-4.6, 4.6): c.janela('guarda', 'o', z, 1.3, 2.2, 0.9, 'janela_arco')
    for z in (-3.0, 3.0):
        c.janela('revista', 'o', z, 1.7, 3.2, 1.1, 'janela_arco')
        c.janela('sentinelas', 'o', z, 1.9, 2.0, 0.9, 'janela_arco')
    for z in (0.6, 3.8): c.janela('sino', 'l', z, 2.0, 3.4, 1.0, 'vazia', coluna=False)

    mesa = guarda.poe('mesa_escritorio', -8.6, 1.9, 180)
    guarda.poe('cadeira_escritorio', -8.6, 1.0, 0)
    o.papel(mesa, 'abismo_ponte', -0.3, 0.05)
    o.sobre(mesa, 'luminaria_mesa', 0.5, -0.1)
    guarda.encosta('beliche_aco', 'n', -5.6)
    guarda.encosta('armario_vestiario', 'n', -3.6)
    guarda.encosta('arquivo_aco', 'n', -2.6)
    radio = guarda.encosta('mesa_taverna', 'n', -0.7)
    o.sobre(radio, 'radio_mesa', -0.3, 0)
    guarda.caixa_saque('militar', 'n', 1.4)
    longa = guarda.poe('mesa_longa', -2.0, -1.0, 0)
    for v in (-1.0, 1.0):
        for z, g in ((-1.85, 0), (-0.15, 180)): guarda.poe('banco', -2.0 + v * 1.02, z, g)
    for u in (-1.3, 1.2): o.sobre(longa, 'vela_mesa', u, 0)
    for u, n in ((-0.7, 'prato'), (-0.4, 'caneca'), (0.3, 'jarro'), (0.7, 'pao')): o.sobre(longa, n, u, 0.1)
    guarda.encosta('suporte_armas', 's', -6.4)
    guarda.encosta('suporte_armas', 's', -4.4)
    guarda.encosta('armadura_pe', 's', -1.6)
    guarda.encosta('tapecaria_a', 's', 0.4, y=1.3)
    guarda.encosta('armadura_pe', 's', 2.4)
    guarda.caixa_saque('castelo', 'l', 3.2)
    for u in (-3.0, 3.7): guarda.encosta('lanterna_parede', 's', u, y=2.0)
    for z in (-2.2, 2.2): guarda.encosta('tocha_parede', 'o', z, y=1.8)
    guarda.teto('lustre_ferro', -2.0, -1.0)
    guarda.teto('lanterna_teto', -8.6, 1.0)
    guarda.posto(-6.5, -2.6, 90, 'armadura_oca')
    for x, z, t in ((-10.6, 3.6, 'Police'), (-5.0, 1.0, 'Office'), (2.6, 1.2, 'Kitchen'), (-10.4, -3.0, 'Tools')): guarda.saque(x, z, t)
    varanda.poe('banqueta', -14.7, 2.6)
    varanda.poe('lanterna_poste', -14.6, -2.8, 0)
    patamar.canto('barril', 'sl')
    patamar.canto('caixote', 'so')
    for x in (7.5, 10.6): patamar.encosta('tocha_parede', 's', x, y=1.8)
    patamar.poe('estatua_guarda', 9.05, 3.2, 180)
    patamar.poe('braseiro', 9.05, 1.4)
    patamar.saque(9.05, -4.4, 'Tools')

    for z in (-4.2, 4.6): c.obra.item(None, 'tocha_parede', -4.59, 2.3, z, 90, corpo=c)
    for z in (-1.4, 4.2): c.obra.item(None, 'tocha_parede', 4.59, 2.3, z, -90, corpo=c)
    for x in (7.5, 10.6): hall.encosta('tocha_parede', 's', x, y=1.9)
    hall.encosta('armadura_pe', 'l', -5.2)
    hall.encosta('tocha_parede', 'o', 2.6, y=4.6, livre=True)
    hall.encosta('tocha_parede', 'l', 2.6, y=0.6, livre=True)
    mesa2 = revista.poe('mesa_taverna', -8.6, 2.6, 0)
    revista.poe('cadeira', -8.6, 3.4, 180)
    o.sobre(mesa2, 'livro_aberto', 0, 0, 180)
    o.sobre(mesa2, 'vela_mesa', 0.6, 0)
    o.sobre(mesa2, 'tinteiro', -0.5, 0)
    revista.encosta('estante_livros', 'l', 3.4)
    revista.encosta('suporte_armas', 'o', 0)
    revista.encosta('arca', 's', -10.9)
    revista.encosta('tocha_parede', 'l', 2.2, y=1.9)
    revista.encosta('tocha_parede', 'l', -2.2, y=1.9)
    revista.encosta('estandarte', 'l', -3.4, y=2.4)
    revista.caixa_saque('castelo', 's', -6.4)
    revista.teto('lustre_ferro', -8.6, 0)
    revista.posto(-9.6, -2.4, 90, 'armadura_oca')
    revista.saque(-10.6, 4.4, 'Office')
    revista.saque(-6.4, 1.8, 'Police')

    sent.poe('mesa_mapa', -5.2, 0, 90)
    sent.poe('tapete_grande', -5.2, 0, 90)
    sent.encosta('cadeira_alta', 'o', 0)
    sent.encosta('estandarte', 'o', -1.4, y=0.9)
    sent.encosta('estandarte', 'o', 1.4, y=0.9)
    sent.encosta('estante_livros', 'n', -7.6)
    sent.encosta('estante_livros', 's', -7.6)
    sent.encosta('tapecaria_b', 'n', -3.4, y=0.9)
    sent.encosta('tapecaria_b', 's', -3.4, y=0.9)
    sent.encosta('armadura_pe', 'n', -1.9)
    sent.encosta('armadura_pe', 's', -1.9)
    sent.encosta('armadura_pe', 'n', 1.9)
    sent.encosta('armadura_pe', 's', 1.9)
    for x in (-8.6, -2.0, 2.6): sent.luz(x, 2.9, 0, alcance=10)
    sent.canto('castical_alto', 'no')
    sent.canto('castical_alto', 'so')
    sent.teto('lustre_ferro', -5.2, 0)
    sent.teto('lustre_ferro', 0.6, 0)
    for z in (-1.0, 1.6): sent.encosta('tocha_parede', 'l', z, y=1.8)
    sent.caixa_saque('castelo', 'l', 3.6)
    sent.posto(-8.4, -2.6, 90, 'armadura_oca')
    for x, z, t in ((-10.4, 4.0, 'Office'), (-3.2, 2.8, 'Living'), (3.4, 0.4, 'Church')): sent.saque(x, z, t)
    cima.encosta('arca', 'l', -3.9)
    for x in (7.2, 10.9): cima.encosta('tocha_parede', 's', x, y=1.9)
    for x in (7.1, 11.0): cima.encosta('tocha_parede', 'n', x, y=3.4, livre=True)
    cima.luz(9.05, 3.2, 1.6, alcance=10, forca=1.5)
    cima.encosta('tapecaria_c', 's', 9.05, y=1.3)
    cima.saque(9.4, -4.4, 'Clothing')

    c.solido(0.7, 3.9, -1.6, 1.6, 11.7, 12.0, 'CastleStoneLight')
    sino.poe('sino_grande', 2.3, 0, 90, y=0.3)
    sino.poe('pilar_vela', 4.7, -4.9)
    sino.poe('pilar_vela', 4.7, 2.5)
    sino.poe('pilar_vela', -0.6, 4.9)
    sino.teto('lanterna_teto', 0.2, -3.4)
    sino.teto('lanterna_teto', 0.6, 3.6)
    sino.saque(3.4, -3.6, 'Church')
    altoL.poe('braseiro', 11.2, -5.1)
    altoL.poe('caixote', 7.0, -5.3)
    altoL.posto(9.2, -4.0, 180, 'arqueiro_oco')
    altoO.poe('balista', -9.6, -2.6, -90)
    altoO.poe('braseiro', -11.4, 5.0)
    altoO.poe('barril', -11.4, -5.4)
    altoO.saque(-9.4, 2.4, 'Hunting')
    topo.poe('braseiro', 5.0, -4.6)
    topo.poe('braseiro', 5.0, 4.6)
    topo.poe('balista', 1.2, 4.0, 0)
    topo.poe('estatua_guarda', -4.4, 4.6, 0)
    o.caixa(topo, 'nobre', 4.6, 0, -90)
    topo.posto(2.0, -0.6, -90, 'capitao_oco', 12)
    topo.saque(1.2, -3.4, 'Church')


def subida(o, m):
    c = o.corpo('subida_l' if m > 0 else 'subida_o', 0, 0, 0, -42, fora=[(38.0, 'paredao'), (None, 'castelo')], te=0.6, alto=True)
    X = lambda a, b: sorted((m * a, m * b))
    z0, z1 = -19.45, -14.3
    c.solido(*X(13.0, 29.4), -27.6, z0, -2, 41.4, None, True)
    for z in (-27.6, z0 - 1.0):
        c.solido(*X(29.4, 29.95), z, z + 1.0, -2, 41.0, 'CastleStoneLight', True)
        c.solido(*X(12.45, 13.0), z, z + 1.0, -2, 41.0, 'CastleStoneLight', True)
    for y in (13.9, 27.9, 41.4):
        c.solido(*X(29.4, 29.75), -26.6, z0 - 1.0, y - 0.6, y, 'CastleStoneLight', True)
        c.solido(*X(12.65, 13.0), -26.6, z0 - 1.0, y - 0.6, y, 'CastleStoneLight', True)
    for base in (0.0, 14.0):
        for x, alto, longo in ((23.6, 21.2, 7.6), (17.2, 22.0, 5.6)): o.ponto(None, 'mastro', '', m * x, base + alto, z0 + 0.45, 0, 1.8, longo, corpo=c)
    niveis = [('fora', 0.0), ('baixo', 14.0), ('meio', 28.0), ('cima', 42.05)]
    for nome, y in niveis[1:]:
        s = c.sala(nome, *X(13.0, 15.6), z0, z1, y, ceu=True, piso='lajota', laje=0.7)
        c.parapeito(s, 1.05, 0.35)
    praca = c.sala('praca', *X(13.0, 29.4), -27.6, z0, 42.05, ceu=True, piso='laje', laje=0.7)
    c.parapeito(praca, 1.05, 0.4, abre=[('s', m * 21.2, 11.0)])
    for (de, _), (para, _) in zip(niveis, niveis[1:]): c.escada(de, para, m * 15.6, -15.54, 'l' if m > 0 else 'o', 1.78, 'U', 'pedra', 'd' if m > 0 else 'e', 'pedra', **(dict(nucleo=1.24) if de == 'fora' else dict(vao=1.24, arcos=((0.0, 5.1), (6.0, 10.8)))))
    for y in (14.0, 28.0, 42.05): c.solido(*X(13.0, 29.4), -14.28, -13.58, y - 0.75, y, 'CastleStoneLight', True)

    def arcada():
        k, n = c.b.k, 14
        with c.quadro():
            for topo in (13.3, 27.3, 41.35):
                for x0, x1 in ((13.9, 20.7), (21.6, 28.5)):
                    us = [(1 - math.cos(math.pi * i / n)) / 2 for i in range(n + 1)]
                    y = lambda u: topo - 0.25 - 2.6 * (1 - math.sqrt(max(0.0, 1 - (2 * u - 1) ** 2)))
                    P = lambda u, alto, z: (m * (x0 + (x1 - x0) * u), alto, z)
                    for i, (u, w) in enumerate(zip(us, us[1:])):
                        for z, s in ((-13.66, 1), (-14.2, -1)):
                            vira(k, (P(u, y(u), z), P(w, y(w), z), P(w, topo, z), P(u, topo, z)), 'CastleStone', (0, 0, s))
                            r = lambda q: min(topo, y(q) + 0.34)
                            f = z + s * 0.05
                            vira(c.b.d, (P(u, y(u), f), P(w, y(w), f), P(w, r(w), f), P(u, r(u), f)), 'CastleStoneLight' if i % 2 else 'StoneBlock', (0, 0, s))
                            vira(c.b.d, (P(u, r(u), z), P(w, r(w), z), P(w, r(w), f), P(u, r(u), f)), 'CastleStone', (0, 1, 0))
                        vira(k, (P(u, y(u), -14.25), P(w, y(w), -14.25), P(w, y(w), -13.61), P(u, y(u), -13.61)), 'CastleStoneLight', (0, -1, 0))
                for x in (13.0, 20.7, 28.5): c.b.d.tijolo(*(lambda q: (q[0], topo - 3.0, -14.75, q[1], topo - 2.72, -13.25))(X(x - 0.12, x + 1.02)), 'CastleStoneLight')
    c.telhados.append(arcada)
    for x in (13.0, 20.7, 28.5):
        c.solido(*X(x, x + 0.9), -14.65, -13.38, -2, 43.9, None, True)
        c.solido(*X(x - 0.15, x + 1.05), -14.28, -13.23, -2, 1.0, 'CastleStoneDark', True)
        c.solido(*X(x - 0.1, x + 1.0), -14.28, -13.28, 43.9, 44.15, 'CastleStoneLight', True)
        for y in (3.0, 16.4, 30.4) if x != 20.7 else (9.0, 22.4, 36.4):
            o.luzes.append((c, m * (x + 0.45), y + 0.5, -12.6, 'TorchGlow', 14.0, 3.2))

            def lanterna(x=x, y=y):
                with c.quadro(m * (x + 0.45), y, -13.38):
                    b = bloco('luzes_' + c.nome)
                    b.pilha.append(c.b.mat)
                    b.g.tijolo(-0.2, 0.08, 0.06, 0.2, 0.72, 0.36, 'TorchGlow', sem='bc')
                    b.k.tijolo(-0.3, -0.06, 0.0, 0.3, 0.08, 0.46, 'MetalDark', sem='t')
                    b.k.tijolo(-0.3, 0.72, 0.0, 0.3, 0.86, 0.46, 'MetalDark', sem='t')
                    b.k.tijolo(-0.17, 0.86, 0.0, 0.17, 1.0, 0.32, 'MetalDark', sem='bt')
                    for u in (-0.27, 0.21): b.k.tijolo(u, 0.08, 0.36, u + 0.06, 0.72, 0.42, 'MetalDark', sem='bc')
                    b.pilha.pop()
            c.telhados.append(lanterna)

        def farol(x=x):
            with c.quadro(): desenha(c.b, 'lampiao', m * (x + 0.45), 44.15, -13.8)
        c.telhados.append(farol)
    for y in (2.0, 16.0, 30.0): o.item(None, 'tocha_parede', m * 14.2, y, z0 + 0.002, 0, corpo=c, alcance=12)
    for base in (0.0, 14.0, 28.0):
        for x, y in ((26.6, 5.6 + 2.6), (28.2, 7.0 + 2.5), (20.0, 11.4 + 2.5)): o.item(None, 'lanterna_parede', m * x, base + y, z0 + 0.002, 0, corpo=c, livre=True, alcance=12, forca=3.0)
    o.poe('placa_madeira', m * 11.4, -12.2, 0)
    o.poe('braseiro', m * 12.4, -11.6)
    for z in (-12.0, -9.0): o.poe('lanterna_poste', m * 19.5 if z == -9 else m * 14.0, z, 0, alcance=12)


def alojamento(o):
    c = o.corpo('aloj', -27.5, 42, fora=[(3.85, 'castelo'), (None, 'reboco_creme')], te=0.5, madeira=True, acesas=0.7)
    salao = c.sala('refeitorio', -3, 9, -4, 4, 0.2, 3.4, piso='lajota', parede='reboco_creme', vigas='x')
    cozinha = c.sala('cozinha', -8.6, -3.35, -4, 4, 0.2, 3.4, piso='lajota', parede='reboco', vigas='z')
    quarto = c.sala('dormitorio', -3, 9, -4, 4, 4.1, 2.8, piso='tabua', parede='reboco_creme', cobre=0)
    terraco = c.sala('terraco', -9.1, -3.4, -4.5, 4.5, 4.1, ceu=True, piso='lajota')
    c.soco(-8.6, 9, -4, 4)
    c.friso(-8.6, 9, -4, 4, 4.1, cor='WoodDark')
    c.parapeito(terraco, 1.0, 0.35, cor='CastleStoneLight')
    c.porta('refeitorio', 'fora', 'l', -1.9, 2.0, 2.6)
    c.porta('refeitorio', 'fora', 's', 0.9, 1.4, 2.5)
    c.abre('refeitorio', 'cozinha', 'o', -1.0, 2.4, 2.8)
    c.porta('cozinha', 'fora', 'n', -5.0)
    c.porta('dormitorio', 'terraco', 'o', -1.0, 1.4)
    for x in (-1.6, 3.6, 6.6): c.janela('refeitorio', 's', x, 1.7, 1.7, tipo='janela_arco')
    c.janela('refeitorio', 'n', -1.4, 1.7, 1.7, tipo='janela_arco')
    c.janela('cozinha', 's', -6.0, 1.8, 1.6, 1.1, tipo='janela_arco')
    c.janela('cozinha', 'o', 0, 1.8, 1.6, 1.1, tipo='janela_arco')
    for x in (-1.4, 1.6, 4.6, 7.6): c.janela('dormitorio', 's', x, 1.4, 1.5)
    for x in (-1.6, 6.4): c.janela('dormitorio', 'n', x, 1.4, 1.5)
    c.janela('dormitorio', 'l', -1.6, 1.5, 1.5)
    for x, z, yaw in ((9.512, -3.35, 90), (2.2, -4.512, 180), (-3.9, 4.512, 0)): o.item(None, 'lanterna_parede', x, 2.0, z, yaw, corpo=c)
    c.escada('refeitorio', 'dormitorio', 6.4, 3.1, 'o', 1.7, material='madeira')
    c.telhado(-3, 9, -4, 4, 6.9, 4.4, 'x', 'ardosia', 0.6, tesouras=2.6)
    salao.lareira('l', 0.9, 11.6)
    for x in (0.2, 4.8):
        mesa = salao.poe('mesa_longa', x, -1.2, 0)
        for z, g in ((-2.05, 0), (-0.35, 180)):
            for u in (-1.02, 1.02): salao.poe('banco', x + u, z, g)
        o.sobre(mesa, 'vela_mesa', 0, 0)
        for u, n in ((-1.4, 'prato'), (-1.0, 'caneca'), (0.7, 'jarro'), (1.3, 'prato')): o.sobre(mesa, n, u, 0.1)
    salao.canto('barril', 'no')
    salao.teto('lanterna_teto', 1.0, 0.4)
    salao.teto('lanterna_teto', 5.5, 0.4)
    cozinha.encosta('fogao_lenha', 'n', -7.5)
    cozinha.encosta('pia_pedra', 's', -4.1)
    cozinha.encosta('estante_potes', 'o', -1.75)
    cozinha.poe('mesa_cozinha', -6.0, 0.6, 0)
    cozinha.encosta('panelas_parede', 'n', -7.5, y=1.5)
    cozinha.canto('sacos_pilha', 'so', 's')
    cozinha.encosta('barril', 'o', 1.7)
    cozinha.teto('lanterna_teto', -6.0, -1.4)
    cozinha.teto('carnes_teto', -5.2, 2.0)
    for x in (0.1, 3.1, 6.1): quarto.encosta('beliche', 's', x)
    quarto.encosta('beliche', 'n', 8.4)
    quarto.encosta('arca', 'l', 0.9)
    quarto.encosta('armario', 'l', -3.2)
    quarto.encosta('cabide', 'o', 0.6)
    quarto.viga_lustre('lanterna_teto', 0.4, 0, 2.75)
    quarto.viga_lustre('lanterna_teto', 5.4, 0, 2.75)
    quarto.caixa_saque('castelo', 'o', 2.8)
    terraco.encosta('banco_jardim', 'o', 0, folga=0.4)
    terraco.poe('mesa_pequena', -8.3, 2.2)
    for x, z, t in ((-2.2, 2.2, 'Bar'), (2.4, 0.8, 'Kitchen'), (7.4, -3.2, 'Living')): salao.saque(x, z, t)
    cozinha.saque(-7.6, -0.6, 'Kitchen')
    for x, z, t in ((-1.6, -0.6, 'Bedroom'), (3.0, 0.4, 'Bedroom'), (7.4, 1.8, 'Clothing')): quarto.saque(x, z, t)


def estabulo(o):
    c = o.corpo('estabulo', 27.5, 43, fora=[(1.3, 'castelo'), (None, 'tabua')], te=0.45)
    s = c.sala('baias', -7, 7, -3.5, 3.5, 0.1, 3.4, piso='laje', parede='tabua', cobre=0)
    for x in (-4.6, 0, 4.6): c.abre('baias', 'fora', 's', x, 3.4, 3.0, 'vao')
    c.porta('baias', 'fora', 'o', -1.2, 1.4, 2.5, folha=False)
    for x in (-4.6, 0, 4.6): c.janela('baias', 'n', x, 1.4, 1.1, 1.4, 'vazia')
    for x in (-2.3, 2.3): c.solido(x - 0.15, x + 0.15, 0.2, 3.5, 0.1, 1.5, 'WoodDark')
    c.telhado(-7, 7, -3.5, 3.5, 3.5, 3.4, 'x', 'palha', 0.7, tesouras=2.4, dentro='tabua')
    o.item(None, 'lanterna_parede', -7.462, 2.0, 0.4, -90, corpo=c)
    for x in (-5.6, -3.6): s.encosta('cama_palha', 'n', x)
    s.encosta('sacos_pilha', 'n', 0)
    s.encosta('barril', 'n', 6.5)
    s.canto('caixote', 'no')
    s.encosta('bancada_carpinteiro', 'l', 1.6)
    s.viga_lustre('lanterna_teto', -4.0, 0, 3.0)
    s.viga_lustre('lanterna_teto', 4.0, 0, 3.0)
    s.caixa_saque('castelo', 'n', 3.9)
    s.saque(-4.0, 0.6, 'Farm')
    s.saque(0.6, 1.2, 'Farm')
    s.saque(5.2, -1.0, 'Tools')
    o.poe('poco', 19.5, 33.4, 0)
    o.poe('tenda_campanha', 37.87, 34.073, 180)
    o.poe('tenda_campanha', 33.0, 32.8, 180)
    o.poe('carroca', 38.6, 42.0, 0)
    o.poe('pilha_lenha', 24.0, 47.4, 0)
    o.poe('boneco_treino', 24.2, 31.6, 180)
    o.poe('boneco_treino', 26.8, 31.6, 180)
    o.poe('alvo', 29.6, 31.2, 0)
    o.poe('caixote', 37.2, 38.0, 20)
    o.poe('barril', 36.2, 37.2, 0)
    o.poe('lanterna_poste', 22.8, 36.0, 0)
    o.poe('lanterna_poste', 35.4, 35.6, 180)
    o.ponto(None, 'saque', 'Camp', 33.0, 0.0, 30.2, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Camp', 38.0, 0.0, 30.6, 0, 0.6, 0)
    o.poe('fogueira', 35.4, 30.6)


def arsenal(o):
    c = o.corpo('arsenal', 23, -42, fora='castelo', te=0.6, acesas=0.8)
    a = c.sala('armaria', -6, 4, -4, 4, 0.2, 4.2, piso='laje', parede='sala', cobre=0)
    f = c.sala('forja', 4.4, 10, -4, 4, 0.2, 3.4, piso='laje', parede='sala', vigas='z')
    t = c.sala('mirante', 4.7, 10.6, -4.6, 4.6, 4.1, ceu=True, piso='laje')
    c.soco(-6, 10, -4, 4)
    c.parapeito(t, 1.0, 0.45, 1.1)
    c.telhado(-6, 4, -4, 4, 4.4, 4.2, 'x', 'ardosia', 0.5, tesouras=2.5)
    c.porta('armaria', 'fora', 'n', -1.0, 2.2, 2.7)
    c.porta('armaria', 'fora', 'o', -1.5, 1.4)
    c.abre('armaria', 'forja', 'l', 0, 2.6, 2.9)
    c.abre('forja', 'fora', 'n', 7.2, 3.0, 2.9)
    for x in (-4.2, 2.2): c.janela('armaria', 'n', x, 1.6, 2.2, 1.0, 'janela_arco')
    for x in (-3.6, 1.6): c.janela('armaria', 's', x, 1.6, 1.8, 1.5, 'janela_arco')
    c.janela('forja', 'l', 1.6, 1.7, 1.6, 1.0, 'janela_arco')
    for x, z, yaw in ((-2.75, 4.612, 0), (0.75, 4.612, 0), (-1.0, -4.612, 180), (-6.612, -0.2, -90), (10.612, 3.3, 90)): o.item(None, 'tocha_parede', x, 2.2, z, yaw, corpo=c)
    c.escada('fora', 'mirante', 16.9, -3.4, 'o', 1.8, material='pedra', guarda='pedra')
    for x in (-5.2, -1.0): a.encosta('suporte_armas', 's', x)
    a.encosta('armadura_pe', 's', 0.25)
    a.encosta('suporte_armas', 'l', 2.9)
    a.encosta('suporte_armas', 'l', -2.6)
    a.encosta('armadura_pe', 'o', 0.4)
    a.encosta('escudo_parede', 'o', 1.6, y=1.4)
    mesa = a.poe('mesa_taverna', -1.0, -0.2, 0)
    o.sobre(mesa, 'martelo_ferreiro', -0.4, 0)
    o.sobre(mesa, 'lampiao', 0.5, 0)
    a.viga_lustre('lustre_ferro', -1.0, 0, 4.0)
    a.caixa_saque('castelo', 'o', 3.2)
    a.posto(1.6, 1.2, 0, 'armadura_oca')
    f.lareira('s', 7.2, 8.4, 'forja')
    f.poe('bigorna', 7.2, -0.9, 0)
    f.encosta('bancada_ferreiro', 'l', -1.4)
    f.canto('barril', 'sl')
    f.canto('caixote', 'so')
    f.teto('lanterna_teto', 7.2, 1.4)
    for x, z, g in ((-4.4, 1.0, 'Armory'), (2.4, -1.2, 'Armory'), (-3.0, -2.2, 'Armory')): a.saque(x, z, g)
    f.saque(5.6, -1.0, 'Tools')
    f.saque(8.8, 2.8, 'Garage')
    t.poe('braseiro', 9.4, 3.4)
    t.poe('caixote', 5.6, 3.6)
    t.saque(7.4, 0, 'Hunting')


def casa(o):
    c = o.corpo('casa', -25, -41.5, fora=[(3.85, 'castelo'), (None, 'reboco_creme')], te=0.5, madeira=True, acesas=0.7)
    s = c.sala('sala', -5, 5, -4, 4, 0.2, 3.4, piso='tabua', parede='reboco_creme', vigas='x')
    q = c.sala('aposento', -5, 5, -4, 4, 4.1, 2.8, piso='tabua', parede='reboco_creme', cobre=0)
    v = c.sala('sacada', -5.5, 5.5, 4.5, 7.2, 4.1, ceu=True, piso='tabua')
    c.soco(-5, 5, -4, 4)
    c.friso(-5, 5, -4, 4, 4.1, cor='WoodDark')
    c.parapeito(v, 1.0, 0.3)
    for x in (-5.5, -0.25, 5.0): c.solido(x, x + 0.5, 6.7, 7.2, -0.6, 3.6, 'CastleStone', True)
    c.telhado(-5, 5, -4, 4, 6.9, 4.4, 'x', 'ardosia', 0.6, tesouras=2.6)
    c.porta('sala', 'fora', 'n', 1.8, 2.0, 2.6)
    c.porta('sala', 'fora', 'l', 1.4)
    c.porta('aposento', 'sacada', 'n', 0, 1.8, 2.5)
    c.janela('sala', 'n', -2.8, 1.8, 1.7, tipo='janela_arco')
    c.janela('sala', 'o', 2.6, 1.7, 1.7, tipo='janela_arco')
    c.janela('sala', 'l', -1.4, 1.7, 1.7, tipo='janela_arco')
    for x in (-3.2, 3.2): c.janela('aposento', 'n', x, 1.5, 1.5)
    c.janela('aposento', 'o', 1.6, 1.5, 1.5)
    for x, z, yaw in ((3.25, 4.512, 0), (5.512, 2.6, 90), (-3.0, -4.512, 180)): o.item(None, 'lanterna_parede', x, 2.0, z, yaw, corpo=c)
    c.escada('sala', 'aposento', -2.6, -3.1, 'l', 1.7, material='madeira')
    s.lareira('o', -0.4, 11.6)
    mesa = s.poe('mesa_redonda', 0.4, 0.8)
    for x, z, g in ((0.4, 1.75, 180), (0.4, -0.15, 0), (1.35, 0.8, -90), (-0.55, 0.8, 90)): s.poe('cadeira', x, z, g)
    o.sobre(mesa, 'vela_mesa', 0, 0)
    o.sobre(mesa, 'garrafas', 0.2, 0.25)
    s.poe('poltrona', -2.6, 1.0, -110)
    s.canto('cabide', 'nl')
    s.teto('lanterna_teto', 0.4, 0.8)
    q.encosta('cama_casal', 'l', 0.4)
    q.encosta('armario', 'o', -0.4)
    q.encosta('arca', 'o', -2.4)
    q.encosta('criado_mudo', 'l', 1.7)
    q.poe('tapete_redondo', 0, 1.0)
    q.viga_lustre('lanterna_teto', 0, 0.8, 2.75)
    q.caixa_saque('castelo', 'l', 3.1)
    q.saque(-3.4, 2.6, 'Bedroom')
    q.saque(1.6, 2.2, 'Clothing')
    s.saque(3.4, 2.2, 'Living')
    s.saque(-1.2, 2.8, 'Bar')
    v.poe('banco_jardim', -3.4, 5.6, 0)
    v.saque(3.6, 5.8, 'Outdoor')
    o.poe('banco_jardim', -14.8, -40.4, 90)
    o.poe('barril', -31.4, -36.8)
    o.poe('pilha_lenha', -25.0, -46.8, 180)
    o.poe('lanterna_poste', -17.0, -34.0, 0)


def natureza():
    b = bloco('mato_fundo')
    for i, (x, z, r, h) in enumerate(((-24, -8, 1.3, 2.6), (24, 1.5, 1.2, 2.2), (-34, -15, 1.5, 3.2), (35, -13, 1.6, 3.0), (30, 16.5, 1.2, 2.4), (-29, 17, 1.2, 2.2))): cristais(b, x, garganta(x, z), z, r, h, 7, seed=i + 2)
    for i, (x, z) in enumerate(((-20, 2), (22, -5), (9, -11), (-10, -16), (33, 6), (-33, -4))): pedras(b, x, garganta(x, z), z, 1.4, 5, 0.6, i + 1)
    for i, (x, z) in enumerate(((-17, -9), (12, -9.5), (20, -3), (-27, -12), (26, -9), (6, -9))): capim(b, x, garganta(x, z), z, 0.9, 8, i + 1)


def ponte():
    o = Obra('ponte')
    o.chao = garganta
    c = o.corpo('ponte', fora=[(-6.8, 'paredao'), (None, 'castelo')], te=0.7, desde=-43.0, acesas=0.65)
    portaria(o, c, 1)
    portaria(o, c, -1)
    torre(o, c)
    for a, x0, x1 in ((1, 12.5, 44), (1, -44, -12.5), (-1, 29.6, 44), (-1, -44, -29.6)):
        z = sorted((a * 28.2, a * 28.75))
        c.solido(x0, x1, *z, -0.8, 1.05, 'CastleStone')
        n = max(1, round((x1 - x0) / 6))
        for i in range(1, n + 1) if x0 == 12.5 else range(0, n) if x1 == -12.5 else range(0, n + 1):
            x = x0 + (x1 - x0) * i / n
            c.solido(x - 0.45, x + 0.45, z[0] - 0.12, z[1] + 0.12, -0.8, 1.5, 'CastleStoneLight')
    subida(o, 1)
    subida(o, -1)
    alojamento(o)
    estabulo(o)
    arsenal(o)
    casa(o)
    c.salas['quarto_s'].posto(7.4, -31.8, 0, 'capitao_oco')
    o.posto(23, -34.2, 0, 'armadura_oca')
    o.calcada([(0, 38.6), (0, 47)], 7.6)
    o.calcada([(0, -38.6), (0, -47)], 7.6)
    o.calcada([(-4.4, 44), (-17, 40.2)], 2.2)
    o.calcada([(4.4, 45.5), (15.4, 42.4), (17.2, 37.6), (27, 37.2)], 2.2)
    o.calcada([(4.4, -45), (14.2, -42.2), (15.0, -35.4), (30, -35.4)], 2.2)
    o.calcada([(21.2, -28.4), (21.4, -33.6)], 2.6)
    o.calcada([(-4.4, -45), (-15.0, -42), (-16.4, -33.2), (-23.2, -33.0)], 2.2)
    o.calcada([(-21.2, -28.4), (-21.4, -31.6)], 2.6)
    o.depois.append(natureza)
    o.ponto(None, 'som', 'CrystalHum', 0, -36, 0, 0, 24, 0.35)
    o.ponto(None, 'marca', 'CastleStone', 0, 0, 0, 0, 12, 0, 56)
    for m in (-1, 1):
        for x in (15.5, 21, 26.5): o.ponto(None, 'tronco', '', m * x, -42, -16.5, 0, 4)
    o.vistas += [('estrada', (3, 2.6, 64), (0, 8, 30)), ('lado', (52, 9, 33), (0, 2, 0)), ('garganta', (44, -36, -2), (0, -8, 0)), ('fundo_oeste', (-42, -38, 6), (-8, -18, -8)), ('pista', (2.0, 1.7, 26.5), (0, 3.2, 0)), ('subida', (6, -40.2, -9), (22, -20, -17)), ('topo', (4.0, 19.6, -4.4), (-3, 14, 34)), ('patio', (13.5, 2.2, 45), (32, 1.5, 36)), ('sul', (-6, 2.4, -62), (4, 7, -30)), ('sul_leste', (12, 3, -58), (24, 3, -38)), ('aloj', (-12, 2.4, 52), (-28, 4, 41)), ('ameias', (3.4, 13.9, 36.4), (-4, 13.2, 20)), ('escada_garganta', (13.8, -26.2, -15.4), (24, -21, -16.5)), ('sino', (4.6, 13.6, 4.8), (-2, 13.6, -2)), ('subida_fora', (21, -20, 14), (21, -21, -16)), ('varanda', (-13.2, -3.9, 2.6), (-24, -9, -14)), ('muralha', (30, 3, 24), (10, 5, 34)), ('dono57', (11.3, 8.95, -4.6), (7.6, 9.4, 2.6)), ('dono59', (9.05, -3.9, -1.7), (9.9, 1.8, 3.6)), ('dono_leste', (11.2, 9.0, 29.4), (7.2, 9.0, 36.6)), ('dono_patamar', (11.0, 5.4, 5.0), (7.4, 5.4, -2.6)), ('dono_cima', (6.2, 9.2, -4.8), (10.2, 7.6, 1.0)), ('dono_hall', (6.0, 1.7, -4.9), (9.6, 3.0, 1.0)), ('garganta_sobe', (11.5, -40.2, -11.5), (22, -34.0, -17.0)), ('garganta_arcos', (14.0, -20.0, -1.0), (22, -19.0, -17.0)), ('garganta_frente', (21, -39, 8), (21, -16, -17))]
    o.termina()


ponte()
