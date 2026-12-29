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

    @cid(nome, w, 0.13, h, 'letreiro de neon aceso: ' + texto, onde='parede', solido=None, centra='', fora=True, luz=(0, h / 2, 0.5))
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
        p.bloco(x + w * 0.14, y + h * 0.32, z - 0.002, x + w * 0.76, y + h * 0.68, z + 0.0045, 'PlasterCream' if cor != 'PlasterCream' else 'ClothRed')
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

if __name__ == '__main__': trabalha(__file__, grupos)
