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


@cid('caixa_registradora', 0.46, 0.43, 0.50, 'teclado virado para +z', onde='tampo', variantes=2)
def caixaRegistradora(p, rng, i):
    cor, base = (('TimberRed', 'BrassDark'), ('SteelGrayLight', 'SteelGrayDark'))[i]
    p.bloco(-0.21, 0, -0.2, 0.21, 0.13, 0.2, base, 0.012)
    p.bloco(-0.19, 0.025, 0.195, 0.19, 0.11, 0.212, 'MetalLight', 0.006)
    p.torno([(0.012, 0.21), (0.012, 0.226)], 'Brass', 8, (0, 0.07, 0), 'z')
    p.prisma([(-0.19, 0.128), (0.17, 0.128), (0.17, 0.17), (0.0, 0.3), (-0.03, 0.42), (-0.19, 0.42)], 'x', -0.19, 0.19, cor, encolhe=0.012)
    p.bloco(-0.16, 0.42 - 0.03, -0.17, 0.16, 0.5, -0.04, cor, 0.012)
    p.bloco(-0.135, 0.42, -0.045, 0.135, 0.485, -0.034, 'ClothBlack')
    p.texto('12,50', (0, 0.453, -0.0325), 0.045, 'LightBladeGreen', em='g')
    giro = math.degrees(math.atan2(0.13, 0.17))
    with p.frame(0, 0.172, 0.166, 0, giro):
        for a in range(6):
            for c in range(4): p.bloco(-0.15 + a * 0.052, 0.0, -0.05 - c * 0.044, -0.112 + a * 0.052, 0.018, -0.018 - c * 0.044, (claro, claro, 'PlasterOchre', claro, 'HullRed', 'ClothBlack')[a] if c or a < 4 else 'PaintGreen', 0.006 if a % 5 == 0 else 0.0)
    p.cano([(-0.19, 0.24, -0.08), (-0.225, 0.24, -0.08), (-0.225, 0.33, 0.02)], 0.009, 'MetalLight', 6)
    p.bola((-0.225, 0.335, 0.025), 0.02, 'ClothBlack', 1)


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
    p.bloco(-1.0, 0, -0.4, 1.0, 0.12, 0.4, 'SteelGrayDark', 0.01)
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


@cid('balcao_vidro', 1.61, 0.60, 1.02, 'balcão de loja com vitrine, 1,6 m; freguês em +z', tampos=[(1.02, -0.75, 0.75, -0.24, 0.24)], frente=0.8, variantes=3)
def balcaoVidro(p, rng, i):
    cor = ('WoodDark', 'PlasterMint', 'PlasterCream')[i]
    p.bloco(-0.78, 0, -0.27, 0.78, 0.08, 0.25, 'ClothBlack')
    p.bloco(-0.8, 0.075, -0.3, 0.8, 0.42, 0.28, cor, 0.01)
    p.bloco(-0.76, 0.12, 0.278, 0.76, 0.37, 0.287, 'WoodLight' if not i else claro, 0.006)
    for x in (-0.79, 0.79):
        for z in (-0.29, 0.27): p.bloco(x - 0.012, 0.41, z - 0.012, x + 0.012, 0.99, z + 0.012, inox)
    p.bloco(-0.8, 0.98, -0.3, 0.8, 1.0, 0.28, 'Glass', em='v')
    for z in (-0.3, 0.26): p.bloco(-0.805, 0.975, z - 0.004, 0.805, 1.02, z + 0.026, inox, 0.006)
    for x in (-0.805, 0.779): p.bloco(x, 0.977, -0.28, x + 0.026, 1.018, 0.262, inox, 0.0)
    p.bloco(-0.775, 0.42, 0.262, 0.775, 0.98, 0.27, 'Glass', em='v')
    for x in (-0.794, 0.786): p.bloco(x, 0.42, -0.275, x + 0.008, 0.98, 0.255, 'Glass', em='v')
    p.bloco(-0.775, 0.69, -0.27, 0.775, 0.703, 0.16, 'PlasterSky')
    for q, y in ((0, 0.42), (1, 0.703)):
        for n in range(7):
            x, c = -0.66 + n * 0.22, rng.choice(embalagens)
            t = (n + q * 2 + i) % 4
            if t == 0: p.bloco(x - 0.06, y, -0.08, x + 0.06, y + 0.07, 0.04, c, 0.008)
            elif t == 1: p.torno([(0.035, y), (0.04, y + 0.04), (0.02, y + 0.1), (0.022, y + 0.12)], c, 10, (x, 0, 0.02))
            elif t == 2:
                p.bloco(x - 0.05, y, -0.05, x + 0.05, y + 0.02, 0.05, 'Velvet')
                p.torno([(0.032, y + 0.02), (0.032, y + 0.03)], 'Brass', 12, (x, 0, 0))
            else:
                for u in range(3): p.bloco(x - 0.055, y + u * 0.025, -0.07, x + 0.055, y + 0.024 + u * 0.025, 0.05, embalagens[(n + u) % 10])


grupos = {'loja_a': ['caixa_registradora', 'gondola', 'balcao_vidro', 'letreiro_padaria', 'letreiro_farmacia', 'letreiro_mercado', 'neon_bar', 'neon_hotel', 'neon_aberto', 'toldo_vermelho', 'toldo_verde', 'toldo_azul', 'placa_rua']}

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


@cid('freezer_sorvete', 1.31, 0.69, 0.92, 'freezer horizontal de sorvete com tampa de vidro', frente=0.7, variantes=2)
def freezerSorvete(p, rng, i):
    cor, faixa = (('PlasterSky', 'BlossomPink'), ('PlasterMint', 'ClothRed'))[i]
    for x in (-0.55, 0.55):
        for z in (-0.25, 0.25): rodizio(p, x, z, 0.08)
    p.bloco(-0.65, 0.08, -0.34, 0.65, 0.84, 0.34, claro, 0.02)
    p.bloco(-0.655, 0.2, -0.345, 0.655, 0.3, 0.345, faixa, 0.008)
    p.texto('SORVETES', (0, 0.55, 0.3445), 0.2, faixa, largura=1.0)
    for x0, z0, x1, z1 in ((-0.65, -0.34, 0.65, -0.29), (-0.65, 0.29, 0.65, 0.34), (-0.65, -0.29, -0.6, 0.29), (0.6, -0.29, 0.65, 0.29)): p.bloco(x0, 0.835, z0, x1, 0.92, z1, inox)
    p.bloco(-0.6, 0.838, -0.29, 0.6, 0.85, 0.29, 'PlasterSky')
    for q in range(8):
        for t in range(3): p.bloco(-0.56 + q * 0.142, 0.85, -0.26 + t * 0.18, -0.45 + q * 0.142, 0.88, -0.11 + t * 0.18, ('BlossomPink', 'PlasterOchre', 'BrassDark', 'PlasterMint', 'ClothRed')[(q * 2 + t) % 5])
    for s in (-1, 1):
        x0, x1 = sorted((s * 0.01, s * 0.6))
        p.bloco(x0, 0.895 + 0.01 * (s > 0), -0.29, x1, 0.9 + 0.01 * (s > 0), 0.29, 'Glass', em='v')
        p.bloco(s * 0.02 - 0.012, 0.892, -0.29, s * 0.02 + 0.012, 0.918, 0.29, inox)


def cabideLoja(p, x, y, z, cor, tipo):
    with p.frame(x, y, z, 90):
        p.cano([(0, -0.09, 0), (0, -0.02, 0), (0.02, 0.015, 0), (-0.005, 0.03, 0), (-0.022, 0.01, 0)], 0.004, inox, 4)
        p.cano([(-0.2, -0.17, 0), (0, -0.09, 0), (0.2, -0.17, 0)], 0.008, 'WoodLight', 5)
        if tipo == 0: pol = [(-0.2, -0.75), (0.2, -0.75), (0.19, -0.35), (0.27, -0.42), (0.31, -0.33), (0.2, -0.16), (0.07, -0.1), (0, -0.14), (-0.07, -0.1), (-0.2, -0.16), (-0.31, -0.33), (-0.27, -0.42), (-0.19, -0.35)]
        else: pol = [(-0.28, -1.05), (0.28, -1.05), (0.12, -0.45), (0.16, -0.2), (0.07, -0.11), (0, -0.2), (-0.07, -0.11), (-0.16, -0.2), (-0.12, -0.45)]
        p.prisma(pol, 'z', -0.022, 0.022, cor)


@cid('arara_roupas', 1.48, 0.63, 1.52, 'arara de loja cheia', frente=0.7, variantes=2)
def araraRoupas(p, rng, i):
    for s in (-1, 1):
        p.cano([(s * 0.7, 0.07, 0), (s * 0.7, 1.5, 0)], 0.016, inox, 8)
        p.cano([(s * 0.7, 0.08, -0.26), (s * 0.7, 0.08, 0.26)], 0.016, inox, 8)
        for z in (-0.25, 0.25): rodizio(p, s * 0.7, z, 0.08)
    p.cano([(-0.74, 1.5, 0), (0.74, 1.5, 0)], 0.016, inox, 8)
    p.cano([(-0.7, 0.25, 0), (0.7, 0.25, 0)], 0.012, inox, 8)
    cores = (('ClothRed', 'PlasterSky', 'PlasterOchre', 'ClothNavy', claro, 'AirlinerTeal'), ('BlossomPink', 'PlasterMint', 'JumpOrange', 'Denim', 'PlasterCream', 'TimberRed'))[i]
    for q in range(12): cabideLoja(p, -0.61 + q * 0.111, 1.488, 0, cores[(q * 5 + q // 4) % 6], 0 if q < 7 else 1)


@cid('manequim', 0.68, 0.44, 1.84, 'manequim vestido', variantes=3)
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


@cid('banca_frutas', 2.51, 1.57, 2.33, 'barraca de feira com frutas; freguês em +z', solido=[(-1.13, 0, -0.55, 1.13, 1.05, 0.6)], centra='', fora=True, frente=0.8, variantes=2)
def bancaFrutas(p, rng, i):
    bancaBase(p, ('PaintGreen', 'JumpOrange')[i], 'PlasterWhite')
    p.prisma([(-0.5, 0.8), (0.6, 0.66), (0.6, 0.72), (-0.5, 0.86)], 'x', -1.13, 1.13, 'PlankDark')
    p.prisma([(0.56, 0.4), (0.585, 0.4), (0.585, 0.68), (0.56, 0.68)], 'x', -1.1, 1.1, 'PlankLight')
    frutas = [('JumpOrange', 0.055, 1), ('ClothRed', 0.05, 1), ('CropGreen', 0.055, 1), ('BlossomYellow', 0.05, 2), ('GeodePurple', 0.03, 3), ('PlasterOchre', 0.075, 1), ('MushroomRed', 0.045, 1), ('JungleGrass', 0.13, 4)]
    with p.frame(0, 0.795, 0.05, 0, 7.25):
        for q in range(4):
            for t in range(2):
                x0, z0 = -1.1 + q * 0.55, -0.5 + t * 0.53
                cestoRaso(p, x0 + 0.01, z0, x0 + 0.54, z0 + 0.52, 0, 0.1)
                cor, r, tipo = frutas[(q + t * 4 + i * 3) % 8]
                meio = (x0 + 0.275, z0 + 0.26)
                if tipo == 4:
                    for u in (-0.12, 0.12):
                        for w in (-0.11, 0.11):
                            p.bola((meio[0] + u, 0.1, meio[1] + w), (0.115, 0.09, 0.1), cor, 1)
                    continue
                if tipo == 2:
                    for u in range(4):
                        for w in range(5):
                            c = (meio[0] - 0.18 + u * 0.12, 0.05 + 0.03 * (w % 2), meio[1] - 0.12)
                            a = (w - 2) * 0.012
                            p.cano([(c[0] + a - 0.02, 0.05, meio[1] - 0.2 + w * 0.035), (c[0] + a, 0.13, meio[1] - 0.05 + w * 0.035), (c[0] + a + 0.02, 0.08, meio[1] + 0.12 + w * 0.02)], [0.008, 0.02, 0.008], cor, 5)
                    continue
                p.bloco(x0 + 0.03, 0.02, z0 + 0.02, x0 + 0.52, 0.055, z0 + 0.5, cor)
                n = max(3, int(0.46 / (r * 2)))
                m = max(3, int(0.46 / (r * 2)))
                if tipo == 3: n = m = 6
                for u in range(n):
                    for w in range(m):
                        d = max(abs(u - (n - 1) / 2) / n, abs(w - (m - 1) / 2) / m)
                        p.bola((meio[0] - 0.23 + 0.46 * (u + 0.5) / n, 0.075 + (0.05 if d < 0.3 else 0) + rng.uniform(0, 0.012), meio[1] - 0.23 + 0.46 * (w + 0.5) / m), r * rng.uniform(0.95, 1.08), cor, 0)
    for q in range(4):
        x = -0.825 + q * 0.55
        p.cano([(x, 0.78, 0.55), (x, 0.98, 0.56)], 0.006, 'PlankDark', 4, em='d')
        p.bloco(x - 0.09, 0.93, 0.558, x + 0.09, 1.05, 0.57, 'MechaYellow', em='d')
        p.texto(('2,50', '1,80', '3,20', '0,90')[q], (x, 0.99, 0.5755), 0.06, 'ClothRed', em='d')
    p.cano([(-0.6, 2.05, 0.4), (-0.6, 1.72, 0.4)], 0.005, 'MetalDark', 4, em='d')
    p.torno([(0.09, 1.7), (0.09, 1.72)], 'MetalLight', 14, (-0.6, 0, 0.4), em='d')
    p.torno([(0.13, 1.5), (0.14, 1.53), (0.13, 1.525), (0.02, 1.505)], 'MetalLight', 14, (-0.6, 0, 0.4), em='d')
    for a in range(3): p.cano([(-0.6 + math.cos(a * 2.1) * 0.13, 1.53, 0.4 + math.sin(a * 2.1) * 0.13), (-0.6, 1.71, 0.4)], 0.003, 'MetalLight', 4, em='d')
    for q in range(2): cestoRaso(p, -0.95 + q * 1.0, -0.4, -0.35 + q * 1.0, 0.3, 0.01, 0.25)
    for q in range(2): p.bloco(-0.92 + q, 0.05, -0.37, -0.38 + q, 0.2, 0.27, ('JumpOrange', 'CropGreen')[q])


def peixe(p, x, y, z, comp, giro, cor, tomba=0):
    with p.frame(x, y, z, giro):
        s = comp
        def an(u, h, l): return [(math.cos(math.tau * q / 8) * h, 0.012 + max(0, l + math.sin(math.tau * q / 8) * l), u) for q in range(8)]
        p.aneis([an(-0.5 * s, 0.012 * s, 0.01 * s), an(-0.36 * s, 0.08 * s, 0.03 * s), an(-0.1 * s, 0.14 * s, 0.05 * s), an(0.15 * s, 0.1 * s, 0.04 * s), an(0.33 * s, 0.03 * s, 0.018 * s)], cor, liso=True)
        p.prisma([(0.0, 0.3 * s), (0.11 * s, 0.5 * s), (0.0, 0.43 * s), (-0.11 * s, 0.5 * s)], 'y', 0.014, 0.026, cor)
        p.prisma([(0.1 * s, -0.12 * s), (0.18 * s, 0.03 * s), (0.09 * s, 0.1 * s)], 'y', 0.018, 0.03, cor)
        p.torno([(0.016 * s, 0.07 * s), (0.012 * s, 0.086 * s)], claro, 6, (0.03 * s, 0, -0.36 * s))
        p.torno([(0.008 * s, 0.084 * s), (0.006 * s, 0.093 * s)], 'ClothBlack', 6, (0.03 * s, 0, -0.36 * s))


@cid('banca_peixe', 2.51, 1.57, 2.33, 'barraca de peixe no gelo; freguês em +z', solido=[(-1.13, 0, -0.55, 1.13, 1.0, 0.62)], centra='', fora=True, frente=0.8, variantes=2)
def bancaPeixe(p, rng, i):
    bancaBase(p, ('ClothBlue', 'ClothRed')[i], 'PlasterWhite')
    with p.frame(0, 0.78, 0.04, 0, 8):
        p.bloco(-1.13, -0.06, -0.55, 1.13, 0.02, 0.55, 'SteelGrayLight', 0.01)
        for x0, z0, x1, z1 in ((-1.13, -0.55, 1.13, -0.52), (-1.13, 0.52, 1.13, 0.55), (-1.13, -0.52, -1.1, 0.52), (1.1, -0.52, 1.13, 0.52)): p.bloco(x0, 0.015, z0, x1, 0.1, z1, 'SteelGrayLight')
        n, m = 16, 8
        alto = lambda a, b: 0.062 + 0.016 * math.sin(a * 2.7 + b * 1.9) + 0.012 * math.cos(a * 1.3 - b * 3.1)
        p.folha([[(-1.1 + 2.2 * a / n, alto(a, b), -0.52 + 1.04 * b / m) for a in range(n + 1)] for b in range(m + 1)], 'SnowMid', 0.02, liso=False)
        for q in range(34): p.caixa((rng.uniform(-1.05, 1.05), 0.085, rng.uniform(-0.48, 0.48)), (0.035, 0.03, 0.03), 'Frost', rot=(rng.uniform(0, 90), 20, 30), em='d')
        for q in range(7): peixe(p, -0.95 + q * 0.13, 0.07, -0.2 + 0.015 * (q % 2), 0.42, 180 + rng.uniform(-6, 6), ('SteelGrayLight', 'TundraRock')[q % 2])
        for q in range(6): peixe(p, 0.12 + q * 0.165, 0.07, -0.2, 0.5, 180 + rng.uniform(-6, 6), ('CrabRed', 'PlasterPeach')[q % 2])
        for q in range(9): peixe(p, -0.96 + q * 0.1, 0.07, 0.29, 0.27, 180 + rng.uniform(-8, 8), ('CavernRockLight', 'SteelGrayLight')[q % 2])
        for q in range(3):
            x, z = 0.22 + q * 0.3, 0.27
            p.bola((x, 0.105, z), (0.095, 0.045, 0.07), 'CrabRed', 1)
            for s in (-1, 1):
                for t in range(3): p.cano([(x + s * 0.07, 0.1, z - 0.04 + t * 0.035), (x + s * 0.13, 0.12, z - 0.05 + t * 0.045), (x + s * 0.155, 0.08, z - 0.05 + t * 0.05)], 0.007, 'CrabShell', 4)
                p.cano([(x + s * 0.05, 0.1, z + 0.05), (x + s * 0.09, 0.11, z + 0.11)], 0.012, 'CrabRed', 5)
                p.bola((x + s * 0.08, 0.11, z + 0.135), (0.026, 0.018, 0.035), 'CrabRed', 0)
    p.bloco(-0.4, 1.62, 0.52, 0.4, 1.88, 0.545, 'ClothNavy', 0.008, em='d')
    p.texto('PEIXE DO DIA', (0, 1.75, 0.5485), 0.09, claro, em='d', largura=0.7)
    for x in (-0.35, 0.35): p.cano([(x, 1.86, 0.53), (x, 2.04, 0.52)], 0.004, 'MetalDark', 4, em='d')
    for x, c in ((-0.6, 'ClothBlue'), (0.3, 'ClothRed')):
        p.bloco(x - 0.3, 0.0, -0.25, x + 0.3, 0.3, 0.2, c, 0.015)
        p.bloco(x - 0.32, 0.29, -0.27, x + 0.32, 0.34, 0.22, claro, 0.012)


@cid('mesa_bar', 0.77, 0.77, 1.03, 'mesa redonda de bar com garrafa e copos', tampos=[(0.76, -0.3, 0.05, -0.25, 0.1)], variantes=2)
def mesaBar(p, rng, i):
    p.torno([(0.24, 0), (0.24, 0.02), (0.06, 0.05), (0.035, 0.08)], 'ClothBlack', 18)
    p.cano([(0, 0.05, 0), (0, 0.72, 0)], 0.032, 'ClothBlack', 10)
    p.torno([(0.36, 0.725), (0.38, 0.735), (0.38, 0.755), (0.365, 0.762)], ('WoodDark', 'ClothRed')[i], 24)
    p.torno([(0.384, 0.735), (0.384, 0.752)], 'Brass', 24, tampas=(False, False))
    p.torno([(0.033, 0.762), (0.033, 0.92), (0.013, 0.99), (0.013, 1.03)], 'BrassDark', 10, (0.13, 0, 0.12))
    p.torno([(0.035, 0.8), (0.035, 0.88)], 'PlasterCream', 10, (0.13, 0, 0.12), tampas=(False, False))
    for x, z in ((0.0, 0.2), (0.22, 0.0)): p.torno([(0.025, 0.762), (0.032, 0.86), (0.027, 0.86), (0.022, 0.775)], 'PlasterOchre', 10, (x, 0, z))
    p.torno([(0.04, 0.762), (0.05, 0.785), (0.045, 0.785), (0.035, 0.77)], 'Glass', 12, (-0.02, 0, 0.27))


@cid('cadeira_bar', 0.43, 0.51, 0.87, 'cadeira dobrável de ferro de bar', variantes=3)
def cadeiraBar(p, rng, i):
    cor = ('MechaYellow', 'ClothRed', 'ClothBlue')[i]
    for s in (-1, 1):
        p.barra((s * 0.2, 0.01, 0.24), (s * 0.2, 0.86, -0.24), 0.018, 0.03, cor, 0.0)
        p.barra((s * 0.175, 0.01, -0.24), (s * 0.175, 0.44, 0.18), 0.018, 0.03, cor, 0.0)
        p.torno([(0.012, s * 0.165), (0.012, s * 0.215)], inox, 6, (0, 0.27, 0.0), 'x')
    p.bloco(-0.2, 0.435, -0.18, 0.2, 0.452, 0.2, cor, 0.006)
    for q in range(4): p.bloco(-0.18, 0.45, -0.15 + q * 0.09, 0.18, 0.458, -0.09 + q * 0.09, cor, 0.0)
    p.barra((-0.21, 0.78, -0.19), (0.21, 0.78, -0.19), 0.02, 0.14, cor, 0.007, giro=0)
    for z in (0.225, -0.225): p.bloco(-0.19, 0.05, z - 0.01, 0.19, 0.07, z + 0.01, cor)


@cid('banqueta_bar', 0.40, 0.40, 0.79, 'banqueta alta giratória', variantes=3)
def banquetaBar(p, rng, i):
    p.torno([(0.2, 0), (0.2, 0.015), (0.04, 0.04)], inox, 18)
    p.cano([(0, 0.03, 0), (0, 0.7, 0)], 0.026, inox, 10)
    p.cano([(math.cos(math.tau * s / 16) * 0.15, 0.27, math.sin(math.tau * s / 16) * 0.15) for s in range(16)], 0.011, inox, 6, fechado=True)
    for a in range(3): p.cano([(0, 0.27, 0), (math.cos(a * 2.1) * 0.15, 0.27, math.sin(a * 2.1) * 0.15)], 0.009, inox, 5)
    p.torno([(0.17, 0.69), (0.185, 0.7), (0.185, 0.725)], inox, 18)
    p.torno([(0.17, 0.72), (0.19, 0.735), (0.19, 0.765), (0.16, 0.785), (0.03, 0.79)], ('ClothRed', 'AirlinerTeal', 'WoodDark')[i], 18)


@cid('balcao_bar', 2.00, 0.68, 1.59, 'balcão de bar de 2 m com chopeira; enfileire em x, freguês em +z', tampos=[(1.08, -0.9, 0.35, -0.22, 0.25)], frente=0.8)
def balcaoBar(p, rng, i):
    p.bloco(-1.0, 0, -0.26, 1.0, 0.1, 0.18, 'ClothBlack')
    p.bloco(-1.0, 0.095, -0.28, 1.0, 1.02, 0.2, 'WoodDark')
    for q in range(4):
        x = -0.75 + q * 0.5
        p.bloco(x - 0.21, 0.2, 0.198, x + 0.21, 0.92, 0.216, 'WoodLight', 0.008)
        p.bloco(x - 0.16, 0.25, 0.214, x + 0.16, 0.87, 0.225, 'TimberRed', 0.0)
    p.bloco(-1.0, 1.015, -0.32, 1.0, 1.08, 0.34, 'WoodLight', 0.014)
    p.cano([(-1.0, 0.18, 0.34), (1.0, 0.18, 0.34)], 0.02, 'Brass', 8)
    for x in (-0.7, 0.7): p.cano([(x, 0.18, 0.34), (x, 0.18, 0.2)], 0.013, 'Brass', 6)
    p.bloco(0.48, 1.08, -0.18, 0.86, 1.1, 0.1, inox, 0.006)
    p.cano([(0.67, 1.09, -0.08), (0.67, 1.42, -0.08)], 0.035, 'Brass', 12)
    p.torno([(0.05, -0.16), (0.05, 0.16)], 'Brass', 14, (0.67, 1.43, -0.08), 'x')
    for s in (-1, 1):
        p.cano([(0.67 + s * 0.1, 1.43, -0.05), (0.67 + s * 0.1, 1.42, 0.04), (0.67 + s * 0.1, 1.34, 0.05)], 0.011, inox, 8, 0.02)
        p.cano([(0.67 + s * 0.1, 1.44, 0.01), (0.67 + s * 0.1, 1.58, 0.03)], [0.009, 0.018], ('ClothBlack', 'TimberRed')[s > 0], 8)
    p.torno([(0.038, 1.08), (0.042, 1.2), (0.036, 1.2), (0.034, 1.09)], 'PlasterOchre', 12, (0.35, 0, 0.12))
    p.torno([(0.034, 1.185), (0.036, 1.21), (0.02, 1.225)], claro, 12, (0.35, 0, 0.12))


@cid('prateleira_bar', 2.10, 0.47, 2.30, 'fundo de bar com espelho, garrafas e copos', frente=0.6, luz=(0, 2.0, 0.4))
def prateleiraBar(p, rng, i):
    p.bloco(-1.0, 0, -0.2, 1.0, 0.09, 0.15, 'ClothBlack')
    p.bloco(-1.02, 0.085, -0.22, 1.02, 0.95, 0.19, 'WoodDark', 0.01)
    for q in range(4): folhaPorta(p, -1.01 + q * 0.505, 0.1, -0.505 + q * 0.505, 0.93, 0.188, 'WoodLight', almofada='WoodDark', puxa=(-0.57 + q * 0.505 if q % 2 == 0 else -0.95 + q * 0.505, 0.75, 0.12, True, 'Brass'))
    p.bloco(-1.05, 0.94, -0.22, 1.05, 0.985, 0.22, 'WoodLight', 0.01)
    p.bloco(-1.0, 0.98, -0.22, 1.0, 2.2, -0.18, 'WoodDark')
    p.bloco(-0.92, 1.0, -0.182, 0.92, 2.1, -0.174, 'WinterShade')
    for x in (-1.0, -0.32, 0.3, 0.98): p.bloco(x - 0.02, 0.98, -0.18, x + 0.04 if x < 0.9 else x + 0.02, 2.2, 0.06, 'WoodDark')
    p.bloco(-1.05, 2.19, -0.22, 1.05, 2.3, 0.1, 'WoodLight', 0.012)
    p.bloco(-0.9, 2.17, -0.02, 0.9, 2.19, 0.02, 'HotSpark', em='g')
    for y in (0.985, 1.4, 1.8):
        if y > 1: p.bloco(-0.98, y - 0.022, -0.18, 0.98, y, 0.05, 'WoodLight')
        for a, c in ((-0.93, -0.36), (-0.25, 0.26), (0.37, 0.93)):
            x = a
            tipo = rng.random() < 0.25 and y > 1
            while x < c - 0.06:
                if tipo:
                    p.torno([(0.02, y), (0.03, y + 0.1), (0.026, y + 0.1), (0.018, y + 0.01)], 'Glass', 8, (x + 0.035, 0, -0.03))
                    x += 0.08
                else:
                    r, h = rng.uniform(0.03, 0.042), rng.uniform(0.24, 0.32)
                    cor = rng.choice(('PaintGreen', 'BrassDark', 'TimberRed', 'PlasterOchre', 'PlasterSky', 'ClothNavy', 'JumpOrange'))
                    p.torno([(r, y), (r, y + h * 0.58), (r * 0.36, y + h * 0.78), (r * 0.36, y + h)], cor, 8, (x + r, 0, -0.05))
                    p.bloco(x + r * 0.35, y + h * 0.16, -0.05 + r * 0.8, x + r * 1.65, y + h * 0.42, -0.05 + r * 1.03, 'PlasterCream')
                    x += r * 2 + 0.018


@cid('jukebox', 0.88, 0.61, 1.52, 'vitrola de ficha acesa', frente=0.7, luz=(0, 1.0, 0.6))
def jukebox(p, rng, i):
    def arcoJ(w, y1, y0=0.0, n=8): return [(w, y0)] + [(math.cos(math.pi * q / n) * w, y1 - w + math.sin(math.pi * q / n) * w) for q in range(n + 1)] + [(-w, y0)]
    p.aneis([[(x, y, z) for x, y in arcoJ(w, h, 0.06)] for w, h, z in ((0.42, 1.48, -0.3), (0.44, 1.52, -0.27), (0.44, 1.52, 0.2), (0.42, 1.49, 0.23))], 'WoodDark')
    p.bloco(-0.42, 0, -0.28, 0.42, 0.07, 0.22, 'ClothBlack')
    faixas_ = ((0.405, 0.345, 'HotSpark', 0.262), (0.34, 0.3, 'LightBladeRed', 0.252))
    for a, c, cor, sai in faixas_:
        fora_, dentro = arcoJ(a, 1.06 + a, 0.12), arcoJ(c, 1.06 + c, 0.12)
        p.aneis([[(x, y, z) for x, y in l] for l, z in ((dentro, 0.22), (dentro, sai), (fora_, sai), (fora_, 0.22))], cor, (False, False), em='g', fechado=False)
    p.aneis([[(x, y, z) for x, y in arcoJ(0.292, 1.35, 0.78)] for z in (0.225, 0.24)], 'CharLens')
    for q in range(6): p.bloco(-0.24 + q * 0.082, 0.86, 0.238, -0.175 + q * 0.082, 1.0, 0.2455, ('PlasterCream', 'PlasterOchre', 'PlasterSky')[q % 3])
    p.torno([(0.13, 0.238), (0.13, 0.249)], 'ClothBlack', 22, (0, 1.17, 0), 'z')
    p.torno([(0.045, 0.247), (0.045, 0.254)], 'ClothRed', 14, (0, 1.17, 0), 'z')
    p.bloco(-0.29, 0.66, 0.225, 0.29, 0.78, 0.3, 'Brass', 0.012)
    for q in range(10): p.bloco(-0.26 + q * 0.053, 0.735, 0.298, -0.225 + q * 0.053, 0.765, 0.308, (claro, 'ClothRed')[q // 5])
    p.bloco(-0.285, 0.12, 0.222, 0.285, 0.65, 0.236, 'TimberRed')
    for q in range(6): p.bloco(-0.25 + q * 0.088, 0.14, 0.234, -0.228 + q * 0.088, 0.63, 0.25, 'Brass', 0.0)
    p.torno([(0.09, 0.246), (0.08, 0.262)], 'Brass', 20, (0, 0.4, 0), 'z')


@cid('sinuca', 2.38, 1.41, 0.87, 'mesa de sinuca com bolas e taco; pendure uma lâmpada em cima', frente=0.6)
def sinuca(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1):
            x, z = sx * 0.93, sz * 0.47
            p.torno([(0.05, 0), (0.06, 0.05), (0.045, 0.12), (0.075, 0.3), (0.05, 0.42), (0.09, 0.5), (0.09, 0.64)], 'WoodDark', 10, (x, 0, z))
    p.bloco(-1.16, 0.58, -0.66, 1.16, 0.76, 0.66, 'WoodDark', 0.015)
    p.bloco(-1.05, 0.755, -0.55, 1.05, 0.785, 0.55, 'PaintGreen')
    for s in (-1, 1):
        for a, c in ((-1.0, -0.075), (0.075, 1.0)):
            p.bloco(a, 0.78, min(s * 0.52, s * 0.57), c, 0.825, max(s * 0.52, s * 0.57), 'JungleGrassDark')
            p.bloco(a - (0.06 if a < -0.5 else 0), 0.755, min(s * 0.568, s * 0.69), c + (0.06 if c > 0.5 else 0), 0.838, max(s * 0.568, s * 0.69), 'WoodLight', 0.01)
        p.bloco(min(s * 1.02, s * 1.07), 0.78, -0.46, max(s * 1.02, s * 1.07), 0.825, 0.46, 'JungleGrassDark')
        p.bloco(min(s * 1.068, s * 1.19), 0.755, -0.5, max(s * 1.068, s * 1.19), 0.838, 0.5, 'WoodLight', 0.01)
    for x in (-1.09, 0, 1.09):
        for s in (-1, 1):
            z = s * (0.59 if x else 0.62)
            p.torno([(0.075, 0.74), (0.082, 0.84), (0.06, 0.845)], 'Brass', 14, (x, 0, z))
            p.torno([(0.06, 0.84), (0.058, 0.8475)], 'ClothBlack', 14, (x, 0, z))
    cores = ('ClothRed', 'ClothYellow', 'ClothBlue', 'JumpOrange', 'PaintGreen', 'ClothBlack', 'TimberRed', 'GeodePurple', 'BlossomPink', 'Brass')
    q = 0
    for a in range(4):
        for c in range(a + 1):
            p.bola((0.45 + a * 0.052, 0.815, (c - a / 2) * 0.06), 0.03, cores[q], 1)
            q += 1
    p.bola((-0.5, 0.815, 0.1), 0.03, claro, 1)
    p.cano([(-0.75, 0.852, -0.3), (0.35, 0.852, -0.42)], [0.006, 0.014], 'LogLight', 8)
    p.bloco(0.7, 0.838, 0.6, 0.735, 0.865, 0.635, 'ClothBlue')
    for x in (-0.5, 0, 0.5): p.bloco(x - 0.012, 0.837, 0.61, x + 0.012, 0.8425, 0.634, claro)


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


grupos['loja_b'] = ['freezer_vidro', 'freezer_sorvete', 'arara_roupas', 'manequim', 'prateleira_farmacia', 'vitrine_loja', 'banca_frutas', 'banca_peixe']
grupos['loja_c'] = ['mesa_bar', 'cadeira_bar', 'banqueta_bar', 'balcao_bar', 'prateleira_bar', 'jukebox', 'sinuca', 'maquina_refri']


if __name__ == '__main__': trabalha(__file__, grupos)
