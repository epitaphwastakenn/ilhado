from OFICINA_acervo_cidade_kit import *
import unicodedata

embalagens = ('ClothRed', 'PlasterOchre', 'AirlinerTeal', 'PlasterCream', 'ClothNavy', 'JumpOrange', 'PlasterMint', 'TimberRed', 'PlasterSky', 'MechaYellow')


def apelido(texto): return re.sub(r'\W+', '_', unicodedata.normalize('NFD', texto.lower()).encode('ascii', 'ignore').decode()).strip('_')


def letreiro(texto, w=2.4, h=0.6, cor='ClothNavy', letra='PlasterCream', borda='PlasterOchre', sub='', nome=None):
    nome = nome or 'letreiro_%s_%s_%d' % (apelido(texto), cor.lower(), round(w * 100))
    if nome in acervo: return nome

    @cid(nome, w, 0.09, h, 'letreiro pintado: ' + texto, onde='parede', solido=None, centra='', fora=True)
    def faz(p, rng, i):
        p.bloco(-w / 2, 0, 0, w / 2, h, 0.05, borda, 0.012)
        p.bloco(-w / 2 + 0.045, 0.045, 0.045, w / 2 - 0.045, h - 0.045, 0.06, cor, 0.006)
        for y in (0.075, h - 0.083): p.bloco(-w / 2 + 0.08, y, 0.058, w / 2 - 0.08, y + 0.008, 0.066, borda, em='d')
        alto = h * (0.42 if sub else 0.52)
        meio = h * (0.58 if sub else 0.5)
        p.texto(texto, (0.012, meio - 0.012, 0.0635), alto, 'ClothBlack', em='d', largura=w * 0.82)
        p.texto(texto, (0, meio, 0.067), alto, letra, em='d', largura=w * 0.82)
        if sub: p.texto(sub, (0, h * 0.24, 0.066), h * 0.13, borda, em='d', largura=w * 0.7)
        for s in (-1, 1): p.torno([(0.012, 0.05), (0.009, 0.075)], 'MetalDark', 6, (s * (w / 2 - 0.022), h / 2, 0), 'z', em='d')
        p.torno([(0.006, 0.075), (0.004, 0.09)], 'MetalDark', 6, (w / 2 - 0.022, h / 2, 0), 'z', em='d')
    return nome


def neon(texto, w=1.8, h=0.5, cor='Neon', aro='LumeCyan', fundo='ClothBlack', nome=None):
    nome = nome or 'neon_%s_%s_%d' % (apelido(texto), cor.lower(), round(w * 100))
    if nome in acervo: return nome

    @cid(nome, w, 0.13, h, 'letreiro de neon aceso: ' + texto, onde='parede', solido=None, centra='', fora=True, luz=(0, h / 2, 0.45), brilho=(cor, 4.5, 0.9))
    def faz(p, rng, i):
        laje(p, 0, h / 2, 0, w, 0.06, h, min(0.12, h * 0.2), fundo, 0.012, 4, eixo='z')
        a = [(u, h / 2 + v, 0.09) for u, v in redondo(w - 0.09, h - 0.09, min(0.09, h * 0.17), 4)]
        p.cano(a, 0.011, aro, 6, em='g', fechado=True)
        p.texto(texto, (0, h / 2, 0.075), h * 0.46, 'ClothNavy', em='d', largura=w * 0.78, grosso=0.03)
        p.texto(texto, (0, h / 2, 0.1), h * 0.46, cor, em='g', largura=w * 0.78, grosso=-0.004)
        for x, y in ((-w * 0.38, h - 0.05), (w * 0.38, h - 0.05), (-w * 0.38, 0.05), (w * 0.38, 0.05)): p.torno([(0.012, 0.055), (0.009, 0.09)], 'WinterShade', 6, (x, y, 0), 'z', em='d')
        p.bloco(-0.09, h * 0.02, 0.055, 0.09, h * 0.02 + 0.04, 0.13, 'MetalDark', 0.006, em='d')
    return nome


def toldo(w=2.4, sai=1.1, cor='ClothRed', outra='PlasterWhite', cai=0.42, nome=None):
    nome = nome or 'toldo_%s_%d_%d' % (cor.lower(), round(w * 100), round(sai * 100))
    if nome in acervo: return nome
    alto = cai + 0.24

    @cid(nome, w + 0.04, sai + 0.03, alto, 'toldo listrado; y 0 = ponta da franja, ponha a 2,2 m ou mais', onde='parede', solido=None, centra='', fora=True)
    def faz(p, rng, i):
        n = max(3, round(w / 0.3)) | 1
        passo = w / n
        for q in range(n):
            x0, x1 = w / 2 - q * passo, w / 2 - (q + 1) * passo
            c = (cor, outra)[q % 2]
            m = (x0 + x1) / 2
            pano = [(x0, x1, alto, 0.0), (x0, x1, 0.2 + cai * 0.42, sai * 0.52), (x0, x1, 0.2, sai)]
            p.folha([[(a, y, z), (m, y + 0.012, z), (e, y, z)] for a, e, y, z in pano], c, 0.018, liso=False)
            r = passo / 2
            borda = [(x0, 0.205)] + [(m + math.cos(math.pi * t / 6) * r, 0.085 - math.sin(math.pi * t / 6) * 0.085) for t in range(7)] + [(x1, 0.205)]
            p.prisma(borda, 'z', sai - 0.012, sai + 0.004, c)
        p.cano([(-w / 2, 0.185, sai - 0.03), (w / 2, 0.185, sai - 0.03)], 0.016, 'MetalLight', 8)
        for x in (-w / 2 + 0.04, w / 2 - 0.04):
            p.cano([(x, 0.12, 0.0), (x, 0.185, sai - 0.03)], 0.014, 'MetalLight', 8)
            p.cano([(x, 0.12, 0.02), (x, alto - 0.05, 0.02)], 0.014, 'MetalLight', 8)
            p.bloco(x - 0.03, 0.06, 0, x + 0.03, 0.18, 0.012, 'MetalDark')
    return nome


def placaRua(rua, numero='', nome=None):
    nome = nome or 'placa_rua_' + apelido(rua)
    if nome in acervo: return nome

    @cid(nome, 0.84, 0.12, 2.75, 'placa de esquina: ' + rua, solido=[(-0.05, 0, -0.05, 0.05, 2.6, 0.05)], fora=True)
    def faz(p, rng, i):
        p.torno([(0.09, 0), (0.09, 0.03), (0.045, 0.06)], 'MetalDark', 10)
        p.cano([(0, 0, 0), (0, 2.68, 0)], 0.03, 'SteelGrayLight', 10)
        p.torno([(0.034, 2.66), (0.045, 2.69), (0.03, 2.73), (0.005, 2.75)], 'SteelGrayDark', 10)
        laje(p, 0, 2.42, -0.045, 0.84, 0.09, 0.34, 0.03, 'ClothNavy', 0.004, 3, eixo='z')
        for s in (0, 180):
            with p.frame(0, 2.42, 0, s):
                for y in (-0.152, 0.146): p.bloco(-0.4, y, 0.043, 0.4, y + 0.007, 0.05, claro, em='d')
                p.texto(rua, (0, 0.03, 0.0505), 0.1, claro, em='d', largura=0.72)
                p.texto(numero or 'PORTO COQUEIRO', (0, -0.09, 0.0505), 0.045, 'PlasterOchre', em='d', largura=0.6)
    return nome


letreiroPadaria = letreiro('PADARIA MARÉ ALTA', 3.0, 0.62, 'TimberRed', 'PlasterCream', 'PlasterOchre', 'PÃO QUENTE A TODA HORA', nome='letreiro_padaria')
letreiroFarmacia = letreiro('FARMÁCIA BOA SAÚDE', 3.0, 0.62, 'PaintGreen', claro, claro, nome='letreiro_farmacia')
letreiroMercado = letreiro('MERCADO DO PORTO', 4.0, 0.8, 'ClothNavy', 'PlasterCream', 'PlasterOchre', 'PEIXE FRESCO  FRUTAS  SECOS E MOLHADOS', nome='letreiro_mercado')
neonBar = neon('BAR DO CAIS', 2.2, 0.56, 'Neon', 'LumeCyan', nome='neon_bar')
neonHotel = neon('HOTEL ATLÂNTIDA', 3.4, 0.7, 'HotSpark', 'LightBladeRed', nome='neon_hotel')
neonAberto = neon('ABERTO', 0.9, 0.36, 'LightBladeGreen', 'LightBladeRed', nome='neon_aberto')
toldoVermelho = toldo(2.4, 1.1, 'ClothRed', nome='toldo_vermelho')
toldoVerde = toldo(2.4, 1.1, 'PaintGreen', nome='toldo_verde')
toldoAzul = toldo(3.6, 1.3, 'BossReserved05', nome='toldo_azul')
placaOrla = placaRua('RUA DA ORLA', nome='placa_rua')


def produto(p, x, y, z, tipo, cor, rng, w, h):
    if tipo == 0:
        p.bloco(x, y, z - 0.09, x + w - 0.008, y + h, z, cor)
        p.bloco(x + w * 0.14, y + h * 0.32, z - 0.002, x + w * 0.76, y + h * 0.68, z + 0.0055, 'PlasterCream' if cor != 'PlasterCream' else 'ClothRed')
    elif tipo == 1:
        r = min(w * 0.46, 0.05)
        p.torno([(r, y), (r, y + h * 0.93)], cor, 7, (x + w / 2, 0, z - r))
        p.torno([(r + 0.003, y + h * 0.25), (r + 0.003, y + h * 0.62)], 'PlasterCream', 7, (x + w / 2, 0, z - r), tampas=(False, False))
    else:
        r = min(w * 0.42, 0.045)
        p.torno([(r, y), (r, y + h * 0.6), (r * 0.36, y + h * 0.8), (r * 0.36, y + h * 0.93)], cor, 6, (x + w / 2, 0, z - r))
        p.torno([(r * 0.44, y + h * 0.92), (r * 0.44, y + h)], claro, 5, (x + w / 2, 0, z - r))


def fileira(p, x0, x1, y, z, rng, alto=0.24, falta=0.06):
    x = x0
    while x < x1 - 0.12:
        tipo, cor = rng.choice((0, 0, 1, 2)), rng.choice(embalagens)
        w = rng.uniform(0.13, 0.19) if tipo == 0 else 0.105
        h = alto * rng.uniform(0.72, 1.0)
        for q in range(rng.randint(2, 4)):
            if x + w > x1: break
            if rng.random() > falta: produto(p, x, y, z - rng.uniform(0, 0.015), tipo, cor, rng, w, h)
            x += w
        x += 0.015


@cid('gondola', 2.01, 0.82, 1.66, 'gôndola de mercado cheia dos dois lados, 2 m', frente=0.9, variantes=3)
def gondola(p, rng, i):
    p.bloco(-1.0, 0, -0.38, 1.0, 0.12, 0.38, 'SteelGrayDark', 0.01)
    p.bloco(-0.98, 0.115, -0.02, 0.98, 1.5, 0.02, 'PlasterWhite')
    for x in (-0.985, 0.985): p.bloco(x - 0.018, 0.1, -0.035, x + 0.018, 1.54, 0.035, inox, 0.006)
    p.bloco(-1.0, 1.5, -0.05, 1.0, 1.66, 0.05, ('TimberRed', 'PaintGreen', 'ClothNavy')[i], 0.01)
    for s in (0, 180):
        with p.frame(0, 0, 0, s):
            p.texto(('OFERTA DA SEMANA', 'SECOS E MOLHADOS', 'LIMPEZA')[i], (0, 1.58, 0.0525), 0.075, claro)
            for y, d in ((0.12, 0.39), (0.56, 0.33), (0.98, 0.29)):
                if y > 0.2: p.bloco(-0.97, y - 0.03, 0.018, 0.97, y, d, inox)
                p.bloco(-0.97, y - 0.035, d - 0.002, 0.97, y + 0.012, d + 0.012, 'MechaYellow')
                for q in range(6): p.bloco(-0.88 + q * 0.32, y - 0.028, d + 0.01, -0.8 + q * 0.32, y + 0.006, d + 0.0165, claro)
                fileira(p, -0.95, 0.95, y + 0.001, d - 0.02, rng, 0.33 if y < 0.2 else 0.3)


grupos = {'loja_a': ['gondola', 'letreiro_padaria', 'letreiro_farmacia', 'letreiro_mercado', 'neon_bar', 'neon_hotel', 'neon_aberto', 'toldo_vermelho', 'toldo_verde', 'toldo_azul', 'placa_rua']}

@cid('freezer_vidro', 1.30, 0.72, 2.00, 'geladeira expositora de duas portas, acesa', frente=0.8, luz=(0, 1.2, 0.7), variantes=2)
def freezerVidro(p, rng, i):
    cor = ('ClothRed', 'ClothBlue')[i]
    p.bloco(-0.62, 0, -0.33, 0.62, 0.14, 0.3, 'SteelGrayDark', 0.01)
    for q in range(5): p.bloco(-0.5, 0.03 + q * 0.02, 0.298, 0.5, 0.04 + q * 0.02, 0.3045, 'ClothBlack')
    p.bloco(-0.65, 0.13, -0.36, 0.65, 0.2, 0.3, claro, 0.01)
    for x0, x1 in ((-0.65, -0.6), (0.6, 0.65)): p.bloco(x0, 0.19, -0.36, x1, 1.72, 0.3, claro, 0.008)
    p.bloco(-0.61, 0.19, -0.36, 0.61, 1.72, -0.31, claro)
    p.bloco(-0.61, 0.2, -0.312, 0.61, 1.7, -0.305, 'PlasterSky')
    p.bloco(-0.65, 1.7, -0.36, 0.65, 2.0, 0.33, cor, 0.015)
    p.bloco(-0.6, 1.74, 0.328, 0.6, 1.96, 0.336, claro)
    p.texto(('GELADO', 'BEM FRIO')[i], (0, 1.85, 0.341), 0.14, cor, largura=1.0)
    p.bloco(-0.58, 1.68, 0.2, 0.58, 1.7, 0.24, 'Flash', em='g')
    for y in (0.2, 0.58, 0.95, 1.32):
        if y > 0.3: p.bloco(-0.6, y - 0.018, -0.3, 0.6, y, 0.22, inox)
        fileira(p, -0.58, 0.58, y + 0.001, 0.19, rng, 0.3, 0.04)
    for s in (0, 1):
        x0 = -0.6 + s * 0.602
        for a, c, d, e in ((x0, 0.2, x0 + 0.04, 1.7), (x0 + 0.558, 0.2, x0 + 0.598, 1.7), (x0 + 0.04, 0.2, x0 + 0.558, 0.24), (x0 + 0.04, 1.66, x0 + 0.558, 1.7)): p.bloco(a, c, 0.27, d, e, 0.312, 'SteelGrayDark')
        p.bloco(x0 + 0.04, 0.24, 0.286, x0 + 0.558, 1.66, 0.294, 'Glass', em='v')
        alca(p, x0 + (0.578 if s == 0 else 0.02), 1.0, 0.312, 0.4, inox, True, 0.01, 0.035)


def cabideLoja(p, x, y, z, cor, tipo):
    with p.frame(x, y, z, 90):
        p.cano([(0, -0.09, 0), (0, -0.02, 0), (0.02, 0.015, 0), (-0.005, 0.03, 0), (-0.022, 0.01, 0)], 0.004, inox, 4)
        p.cano([(-0.2, -0.17, 0), (0, -0.09, 0), (0.2, -0.17, 0)], 0.008, 'WoodLight', 5)
        if tipo == 0: pol = [(-0.2, -0.75), (0.2, -0.75), (0.19, -0.35), (0.27, -0.42), (0.31, -0.33), (0.2, -0.16), (0.07, -0.1), (0, -0.14), (-0.07, -0.1), (-0.2, -0.16), (-0.31, -0.33), (-0.27, -0.42), (-0.19, -0.35)]
        else: pol = [(-0.28, -1.05), (0.28, -1.05), (0.12, -0.45), (0.16, -0.2), (0.07, -0.11), (0, -0.2), (-0.07, -0.11), (-0.16, -0.2), (-0.12, -0.45)]
        p.prisma(pol, 'z', -0.022, 0.022, cor)


def manequim(p, rng, i):
    pele = claro
    p.torno([(0.17, 0), (0.17, 0.015), (0.03, 0.03)], 'SteelGrayDark', 18)
    p.cano([(0.06, 0.02, -0.02), (0.06, 0.5, -0.02)], 0.01, inox, 6)
    corpo, baixo = (('ClothRed', 'ClothRed'), ('PlasterSky', 'ClothNavy'), ('PlasterOchre', 'Denim'))[i]
    for s in (-1, 1):
        p.cano([(s * 0.075, 0.03, 0.02), (s * 0.08, 0.1, 0), (s * 0.085, 0.3, -0.015), (s * 0.08, 0.5, 0.01), (s * 0.085, 0.84, 0)], [0.035, 0.032, 0.05, 0.048, 0.075], pele if i == 0 else baixo, 10)
        p.bola((s * 0.075, 0.04, 0.05), (0.035, 0.025, 0.08), pele if i == 0 else 'ClothBlack', 1)
        ombro, mao = (s * 0.2, 1.36, 0), ((s * 0.27, 0.86, 0.06) if s > 0 else (s * 0.2, 0.98, 0.16))
        coto = (s * 0.27, 1.1, 0.0) if s > 0 else (s * 0.33, 1.12, -0.03)
        p.cano([ombro, coto], [0.052, 0.04], corpo if i else pele, 10)
        p.cano([coto, mao], [0.036, 0.024], pele, 10)
        p.bola(mao, (0.026, 0.045, 0.022), pele, 1)
        p.bola(ombro, 0.056, corpo if i else pele, 1)
    anel = lambda w, d, y, z=0: [(math.cos(math.tau * s / 16) * w, y, z + math.sin(math.tau * s / 16) * d) for s in range(16)]
    if i == 0: p.aneis([anel(0.25, 0.22, 0.5), anel(0.2, 0.17, 0.75), anel(0.165, 0.12, 0.92), anel(0.12, 0.09, 1.06)], corpo, liso=True)
    p.aneis([anel(0.15, 0.115, 0.8), anel(0.165, 0.125, 0.9), anel(0.125, 0.092, 1.07), anel(0.16, 0.12, 1.25), anel(0.185, 0.105, 1.36), anel(0.1, 0.07, 1.43), anel(0.05, 0.048, 1.45)], lambda q, s: baixo if q < 1 else corpo, liso=True)
    p.aneis([anel(0.133, 0.1, 1.04), anel(0.133, 0.1, 1.085)], 'WoodDark', liso=True)
    p.aneis([anel(0.042, 0.042, 1.43), anel(0.04, 0.04, 1.54, 0.01), anel(0.06, 0.07, 1.57, 0.02), anel(0.075, 0.092, 1.66, 0.012), anel(0.07, 0.085, 1.74, 0), anel(0.03, 0.04, 1.785, -0.005)], pele, liso=True)
    if i == 0:
        p.torno([(0.2, 1.72), (0.2, 1.73), (0.09, 1.745), (0.085, 1.82), (0.05, 1.84)], 'PlasterCream', 18, (0, 0, -0.005))
        p.torno([(0.093, 1.745), (0.09, 1.77)], 'ClothRed', 18, (0, 0, -0.005))


@cid('prateleira_farmacia', 1.48, 0.49, 2.30, 'armário de farmácia com caixas e vidros', frente=0.8, variantes=2)
def prateleiraFarmacia(p, rng, i):
    cor = (claro, 'PlasterMint')[i]
    p.bloco(-0.7, 0, -0.2, 0.7, 0.08, 0.17, 'PaintGreen')
    p.bloco(-0.72, 0.075, -0.22, 0.72, 0.62, 0.2, cor, 0.008)
    for q in range(4):
        for t in range(2): folhaPorta(p, -0.71 + q * 0.355, 0.09 + t * 0.262, -0.355 + q * 0.355, 0.352 + t * 0.262, 0.198, claro, puxa=(-0.532 + q * 0.355, 0.22 + t * 0.262, 0.09, False))
    p.bloco(-0.72, 0.62, -0.22, 0.72, 2.1, -0.19, cor)
    for x in (-0.72, 0.69): p.bloco(x, 0.62, -0.19, x + 0.03, 2.1, 0.12, cor)
    p.bloco(-0.74, 2.09, -0.225, 0.74, 2.3, 0.16, 'PaintGreen', 0.01)
    p.bloco(-0.035, 2.12, 0.158, 0.035, 2.27, 0.168, claro)
    p.bloco(-0.075, 2.16, 0.158, 0.075, 2.23, 0.1675, claro)
    for y in (0.62, 0.99, 1.36, 1.73):
        if y > 0.7: p.bloco(-0.69, y - 0.02, -0.19, 0.69, y, 0.12, 'WinterShade')
        x = -0.67
        while x < 0.6:
            t, c = rng.choice((0, 0, 1, 2)), rng.choice(('ClothRed', 'AirlinerTeal', 'PaintGreen', 'PlasterOchre', 'ClothBlue', 'BlossomPink'))
            if t == 0:
                h = rng.uniform(0.1, 0.17)
                for q in range(rng.randint(2, 4)):
                    if x > 0.6: break
                    p.bloco(x, y, -0.08, x + 0.066, y + h, 0.08, claro)
                    p.bloco(x + 0.001, y + h * 0.55, 0.078, x + 0.065, y + h * 0.85, 0.0845, c)
                    x += 0.072
            else:
                for q in range(rng.randint(2, 3)):
                    if x > 0.6: break
                    r = 0.034 if t == 1 else 0.042
                    p.torno([(r, y), (r, y + 0.13), (r * 0.6, y + 0.15)], 'BrassDark' if t == 1 else claro, 8, (x + r, 0, 0.04))
                    p.torno([(r * 0.7, y + 0.148), (r * 0.7, y + 0.18)], claro if t == 1 else c, 8, (x + r, 0, 0.04))
                    x += r * 2 + 0.01
            x += 0.03


@cid('vitrine_loja', 2.40, 1.05, 2.60, 'vitrine de rua com manequins e preços; vidro em +z', frente=0.0, luz=(0, 2.2, 0.3), variantes=2)
def vitrineLoja(p, rng, i):
    p.bloco(-1.2, 0, -0.55, 1.2, 0.45, 0.5, ('WoodDark', 'PaintGreen')[i], 0.012)
    p.bloco(-1.14, 0.44, -0.5, 1.14, 0.462, 0.44, 'PlasterCream')
    p.bloco(-1.19, 0.44, -0.54, 1.19, 2.5, -0.49, 'PlasterPeach' if not i else 'PlasterSky')
    p.bloco(-1.2, 2.42, -0.55, 1.2, 2.6, 0.5, ('WoodDark', 'PaintGreen')[i], 0.012)
    for x in (-1.17, 0, 1.17): p.bloco(x - 0.03, 0.44, 0.42, x + 0.03, 2.44, 0.49, 'Brass' if not i else claro, 0.008)
    for x in (-1.17, 1.17): p.bloco(x - 0.025, 0.44, -0.5, x + 0.025, 2.44, 0.42, 'PlasterCream')
    for x0, x1 in ((-1.14, -0.03), (0.03, 1.14)): p.bloco(x0, 0.46, 0.45, x1, 2.42, 0.458, 'Glass', em='v')
    for x, q, g in ((-0.62, i, 12), (0.45, (i + 1) % 3, -10)):
        with p.frame(x, 0.462, -0.08, g): manequim(p, rng, q)
    p.bloco(0.78, 0.462, -0.3, 1.08, 0.8, 0.0, claro, 0.01)
    for q, c in enumerate(('TimberRed', 'WoodDark')):
        with p.frame(0.86 + q * 0.13, 0.8, -0.15, 8):
            p.prisma([(-0.12, 0), (0.12, 0), (0.12, 0.03), (0.05, 0.05), (-0.03, 0.11), (-0.12, 0.11)], 'x', -0.04, 0.04, c)
    for x in (-0.1, 0.95):
        with p.frame(x, 0.462, 0.25, 0, -20): p.bloco(-0.08, 0, 0, 0.08, 0.11, 0.008, 'MechaYellow')
    for x in (-0.7, 0, 0.7): p.torno([(0.05, 2.36), (0.035, 2.42)], 'Flash', 12, (x, 0, 0.1), em='g')


def cestoRaso(p, x0, z0, x1, z1, y, h, cor='PlankLight'):
    p.bloco(x0, y, z0, x1, y + 0.02, z1, cor)
    for a, b, c, d in ((x0, z0, x1, z0 + 0.018), (x0, z1 - 0.018, x1, z1), (x0, z0 + 0.018, x0 + 0.018, z1 - 0.018), (x1 - 0.018, z0 + 0.018, x1, z1 - 0.018)): p.bloco(a, y + 0.02, b, c, y + h, d, cor)


def bancaBase(p, cor, outra, inclina=12):
    for x in (-1.1, 1.1):
        for z in (-0.5, 0.5): p.bloco(x - 0.035, 0, z - 0.035, x + 0.035, 2.2 if z < 0 else 2.0, z + 0.035, 'PlankLight', 0.007)
        p.bloco(x - 0.03, 0.35, -0.47, x + 0.03, 0.43, 0.47, 'PlankDark')
    for z in (-0.5, 0.5): p.bloco(-1.07, 0.35, z - 0.025, 1.07, 0.43, z + 0.025, 'PlankDark')
    n = 11
    for q in range(n):
        x0 = 1.25 - q * 2.5 / n
        x1 = x0 - 2.5 / n
        m = (x0 + x1) / 2
        c = (cor, outra)[q % 2]
        p.folha([[(x0, y, z), (m, y + 0.01, z), (x1, y, z)] for y, z in ((2.3, -0.62), (2.2, 0.1), (2.04, 0.78))], c, 0.016, liso=False)
        p.prisma([(x1, 2.045)] + [(m - math.cos(math.pi * t / 5) * 1.25 / n, 1.95 - math.sin(math.pi * t / 5) * 0.07) for t in range(6)] + [(x0, 2.045)], 'z', 0.768, 0.784, c)
    for z, y in ((-0.5, 2.24), (0.5, 2.06)): p.bloco(-1.2, y - 0.05, z - 0.02, 1.2, y, z + 0.02, 'PlankDark')


def peixe(p, x, y, z, comp, giro, cor, tomba=0):
    with p.frame(x, y, z, giro):
        s = comp
        def an(u, h, l): return [(math.cos(math.tau * q / 8) * h, 0.012 + max(0, l + math.sin(math.tau * q / 8) * l), u) for q in range(8)]
        p.aneis([an(-0.5 * s, 0.012 * s, 0.01 * s), an(-0.36 * s, 0.08 * s, 0.03 * s), an(-0.1 * s, 0.14 * s, 0.05 * s), an(0.15 * s, 0.1 * s, 0.04 * s), an(0.33 * s, 0.03 * s, 0.018 * s)], cor, liso=True)
        p.prisma([(0.0, 0.3 * s), (0.11 * s, 0.5 * s), (0.0, 0.43 * s), (-0.11 * s, 0.5 * s)], 'y', 0.014, 0.026, cor)
        p.prisma([(0.1 * s, -0.12 * s), (0.18 * s, 0.03 * s), (0.09 * s, 0.1 * s)], 'y', 0.018, 0.03, cor)
        p.torno([(0.016 * s, 0.07 * s), (0.012 * s, 0.086 * s)], claro, 6, (0.03 * s, 0, -0.36 * s))
        p.torno([(0.008 * s, 0.084 * s), (0.006 * s, 0.093 * s)], 'ClothBlack', 6, (0.03 * s, 0, -0.36 * s))


@cid('banqueta_bar', 0.40, 0.40, 0.79, 'banqueta alta giratória', variantes=3)
def banquetaBar(p, rng, i):
    p.torno([(0.2, 0), (0.2, 0.015), (0.04, 0.04)], inox, 18)
    p.cano([(0, 0.03, 0), (0, 0.7, 0)], 0.026, inox, 10)
    p.cano([(math.cos(math.tau * s / 16) * 0.15, 0.27, math.sin(math.tau * s / 16) * 0.15) for s in range(16)], 0.011, inox, 6, fechado=True)
    for a in range(3): p.cano([(0, 0.27, 0), (math.cos(a * 2.1) * 0.15, 0.27, math.sin(a * 2.1) * 0.15)], 0.009, inox, 5)
    p.torno([(0.17, 0.69), (0.185, 0.7), (0.185, 0.725)], inox, 18)
    p.torno([(0.17, 0.72), (0.19, 0.735), (0.19, 0.765), (0.16, 0.785), (0.03, 0.79)], ('ClothRed', 'AirlinerTeal', 'WoodDark')[i], 18)


@cid('maquina_refri', 0.90, 0.77, 1.86, 'máquina de refrigerante acesa', frente=0.8, luz=(0, 1.3, 0.7), variantes=2)
def maquinaRefri(p, rng, i):
    cor, faixa, nome = (('ClothRed', claro, 'KOLÁ'), ('ClothBlue', 'MechaYellow', 'GUARÁ SOL'))[i]
    for x in (-0.36, 0.36):
        for z in (-0.3, 0.28): p.torno([(0.03, 0), (0.03, 0.06)], 'ClothBlack', 8, (x, 0, z))
    p.bloco(-0.45, 0.05, -0.38, 0.45, 1.86, 0.34, cor, 0.03)
    p.bloco(-0.41, 0.72, 0.338, 0.41, 1.8, 0.352, inox)
    p.bloco(-0.39, 1.34, 0.35, 0.39, 1.78, 0.3585, faixa, em='g')
    p.texto(nome, (0, 1.56, 0.363), 0.2, cor, largura=0.68)
    p.bloco(-0.39, 0.74, 0.35, 0.16, 1.32, 0.3585, 'ClothBlack')
    for a in range(5):
        for c in range(2):
            x, y = -0.335 + a * 0.108, 0.79 + c * 0.27
            p.torno([(0.036, y), (0.036, y + 0.14), (0.03, y + 0.15)], ('ClothRed', 'JumpOrange', 'PaintGreen', 'ClothBlue', 'MechaYellow')[(a + c) % 5], 10, (x, 0, 0.345))
            p.bloco(x - 0.03, y - 0.035, 0.357, x + 0.03, y - 0.012, 0.366, 'Flash', em='g')
    p.bloco(0.2, 0.74, 0.35, 0.39, 1.32, 0.3585, 'SteelGrayDark')
    p.bloco(0.24, 1.2, 0.357, 0.35, 1.25, 0.364, 'ClothBlack')
    p.bloco(0.285, 1.1, 0.357, 0.305, 1.16, 0.3645, 'Brass')
    p.torno([(0.022, 0.357), (0.02, 0.372)], inox, 10, (0.295, 1.03, 0), 'z')
    p.bloco(0.25, 0.8, 0.357, 0.34, 0.88, 0.3645, 'ClothBlack')
    p.bloco(-0.3, 0.3, 0.338, 0.3, 0.55, 0.36, inox, 0.008)
    p.bloco(-0.26, 0.33, 0.358, 0.26, 0.52, 0.3645, 'ClothBlack')
    p.bloco(-0.38, 0.12, 0.338, 0.38, 0.2, 0.346, 'ClothBlack')


grupos['loja_b'] = ['freezer_vidro', 'prateleira_farmacia', 'vitrine_loja']
grupos['loja_c'] = ['banqueta_bar', 'maquina_refri']


if __name__ == '__main__': trabalha(__file__, grupos)
