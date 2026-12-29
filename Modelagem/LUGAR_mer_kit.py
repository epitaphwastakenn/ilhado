from OFICINA import *
from OFICINA_mer_base import mer, velha, chamas
from ABISMO_marcenaria import escrita, medida_texto
from ABISMO_obra import agua, oitao
from ABISMO_natureza import capim, cristais, cogumelos
from ZM_molde import peca as peca_zm
from ZONAS_carros import carcaca
from OFICINA_acervo_ferragem import refaz, paraf, argolaCano, chapaR, redondo

estilos['forro_chapa'] = dict(estilos['chapa'], base='SteelGrayLight', topo='SteelGrayDark')


@peca_zm
def carreta(p, rng, comp=8.4, w=2.9, cor='CastleRoof', cabo=True):
    for s in (-1, 1): p.bloco(s * 0.55 - 0.1, 0.72, -comp / 2, s * 0.55 + 0.1, 0.98, comp / 2 - 1.0, 'MetalDark')
    p.bloco(-w / 2, 0.98, -comp / 2, w / 2, 1.12, comp / 2 - 1.8, cor, 0.02)
    for i in range(12): p.bloco(-w / 2 + 0.05, 1.115, -comp / 2 + 0.1 + i * (comp - 2.1) / 12, w / 2 - 0.05, 1.15, -comp / 2 + 0.02 + (i + 1) * (comp - 2.1) / 12, 'PlankDark' if i % 3 else 'PlankLight')
    p.prisma([(comp / 2 - 1.9, 0.98), (comp / 2 - 1.9, 1.12), (comp / 2 - 1.2, 1.55), (comp / 2 + 0.1, 1.55), (comp / 2 + 0.1, 1.36), (comp / 2 - 1.0, 1.36)], 'x', -0.7, 0.7, cor)
    for z in (-comp / 2 + 0.75, -comp / 2 + 1.75):
        for s in (-1, 1):
            for q in (0.0, 0.33): p.torno([(0.4, s * (w / 2 - 0.12 - q) - 0.13), (0.45, s * (w / 2 - 0.12 - q) - 0.09), (0.45, s * (w / 2 - 0.12 - q) + 0.09), (0.4, s * (w / 2 - 0.12 - q) + 0.13)], 'Rubber', 14, (0, 0.46, z), 'x')
            p.torno([(0.2, s * (w / 2) - 0.02), (0.2, s * (w / 2) + 0.03)], 'SteelGrayLight', 8, (0, 0.46, z), 'x')
        p.cano([(-w / 2 + 0.1, 0.46, z), (w / 2 - 0.1, 0.46, z)], 0.06, 'MetalDark', 6)
    for s in (-1, 1): p.bloco(s * 0.6 - 0.07, 0.0, comp / 2 - 1.6, s * 0.6 + 0.07, 0.98, comp / 2 - 1.45, 'MetalDark')
    for s in (-1, 1):
        p.bloco(s * (w / 2 - 0.2) - 0.1, 0.8, -comp / 2 - 0.03, s * (w / 2 - 0.2) + 0.1, 0.94, -comp / 2 + 0.01, 'HullRed')
        p.bloco(s * (w / 2) - 0.01, 0.99, -comp / 2 + 0.05, s * (w / 2) + 0.012, 1.09, comp / 2 - 1.85, 'Hazard')
    p.solido(-w / 2, 0.0, -comp / 2, w / 2, 1.15, comp / 2 - 1.8)
    p.solido(-0.7, 0.9, comp / 2 - 1.8, 0.7, 1.55, comp / 2 + 0.1)
    p.ponto('leito', 0, 1.15, -1.0)
    p.soltos = True


def tubo(b, p, q, r=0.05, cor='SteelGrayDark', camada='k', lados=4): getattr(b, camada).tube(p, q, r, None, lados, cor, (False, False), False, twist=math.pi / 4 if lados == 4 else 0)


def viga_i(b, p, q, w=0.24, h=0.3, cor='SteelGrayDark', camada='k'):
    p, q = Vector(p), Vector(q)
    d = q - p
    with b.frame(p.x, p.y, p.z, math.degrees(math.atan2(d.x, d.z)), -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))):
        k = getattr(b, camada)
        k.tijolo(-w / 2, h / 2 - 0.05, 0, w / 2, h / 2, d.length, cor)
        k.tijolo(-w / 2, -h / 2, 0, w / 2, -h / 2 + 0.05, d.length, cor)
        k.tijolo(-0.04, -h / 2 + 0.05, 0, 0.04, h / 2 - 0.05, d.length, cor, sem='bc')


def trelica(b, x0, x1, z0, z1, y0, y1, passo=2.4, r=0.13, fino=0.055, cor='SteelGrayDark', camada='k', faces='ftde', claro='SteelGrayLight'):
    cantos_ = [(x0, z0), (x1, z0), (x1, z1), (x0, z1)]
    for x, z in cantos_: tubo(b, (x, y0, z), (x, y1, z), r, cor, camada)
    n = max(1, round((y1 - y0) / passo))
    for i in range(4):
        if 'tdfe'[i] not in faces: continue
        a, c = cantos_[i], cantos_[(i + 1) % 4]
        for j in range(n):
            ya, yc = y0 + (y1 - y0) * j / n, y0 + (y1 - y0) * (j + 1) / n
            tubo(b, (a[0], ya, a[1]), (c[0], yc, c[1]), fino, claro, 'd' if j % 2 else camada)
            tubo(b, (c[0], ya, c[1]), (a[0], yc, a[1]), fino, claro, 'd' if j % 2 else camada)
            tubo(b, (a[0], yc, a[1]), (c[0], yc, c[1]), fino * 1.3, cor, camada)


def guarda_corpo(b, pts, y, h=1.05, cor='Hazard', poste='SteelGrayDark', camada='d', solido=True, passo=1.8):
    k = getattr(b, camada)
    for p, q in zip(pts, pts[1:]):
        p, q = Vector((p[0], y, p[-1])), Vector((q[0], y, q[-1]))
        n = max(1, round((q - p).length / passo))
        for i in range(n + 1): tubo(b, p.lerp(q, i / n), p.lerp(q, i / n) + Vector((0, h, 0)), 0.035, poste, camada)
        for v in (h, h * 0.55): k.tube(p + Vector((0, v, 0)), q + Vector((0, v, 0)), 0.04 if v == h else 0.025, None, 5, cor if v == h else poste, (True, True), False)
        if solido: b.casco([w + Vector((dx, v, dz)) for w in (p, q) for v in (0, h) for dx, dz in ((0.04, 0.04), (-0.04, -0.04))])


def respiro(b, x, y, z, yaw=0, w=1.1, h=0.7):
    with b.frame(x, y, z, yaw):
        b.k.quad((-w / 2, -h / 2, 0.012), (w / 2, -h / 2, 0.012), (w / 2, h / 2, 0.012), (-w / 2, h / 2, 0.012), 'ClothBlack')
        for a, c, e, d in ((-w / 2 - 0.06, w / 2 + 0.06, h / 2, h / 2 + 0.06), (-w / 2 - 0.06, w / 2 + 0.06, -h / 2 - 0.06, -h / 2), (-w / 2 - 0.06, -w / 2, -h / 2, h / 2), (w / 2, w / 2 + 0.06, -h / 2, h / 2)): b.k.tijolo(a, e, 0, c, d, 0.08, 'SteelGrayDark', sem='t')
        n = max(3, round(h / 0.14))
        for i in range(n):
            v = -h / 2 + h * (i + 0.5) / n
            b.k.quad((-w / 2, v - 0.035, 0.065), (w / 2, v - 0.035, 0.065), (w / 2, v + 0.045, 0.02), (-w / 2, v + 0.045, 0.02), 'SteelGrayLight')


def condensador(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        for s in (-1, 1): b.k.tijolo(s * 0.36 - 0.03, -0.08, 0, s * 0.36 + 0.03, 0, 0.5, 'SteelGrayDark')
        b.k.box((0, 0.33, 0.29), (1.0, 0.66, 0.38), 'LabWhite', bevel=0.03)
        b.d.tube((-0.14, 0.33, 0.47), (-0.14, 0.33, 0.488), 0.26, None, 14, 'SteelGrayDark')
        b.d.tube((-0.14, 0.33, 0.48), (-0.14, 0.33, 0.5), 0.06, None, 8, 'LabWhite')
        for i in range(4):
            with b.frame(-0.14, 0.33, 0.494, 0, 0, i * 45): b.d.tijolo(-0.25, -0.008, 0, 0.25, 0.008, 0.008, 'LabWhite', sem='t')
        for i in range(4): b.d.tijolo(0.2, 0.16 + i * 0.1, 0.47, 0.44, 0.2 + i * 0.1, 0.49, 'SteelGrayLight', sem='t')
        b.d.tube((0.42, 0.1, 0.12), (0.42, -0.5, 0.05), 0.03, sides=6, color='SteelGrayDark')
        b.solido(-0.5, -0.08, 0, 0.5, 0.66, 0.5)


def tubulacao(b, pts, r=0.07, cor='SteelGrayLight', passo=1.5):
    pts = [Vector(p) for p in pts]
    b.k.path(pts, r, 8, cor, (True, True), True)
    for p, q in zip(pts, pts[1:]):
        n = int((q - p).length / passo)
        for i in range(1, n + 1):
            m, d = p.lerp(q, i / (n + 1)), (q - p).normalized() * 0.05
            b.d.tube(m - d, m + d, r * 1.35, None, 8, 'SteelGrayDark')


def exaustor(b, x, y, z, r=0.32, h=0.9):
    b.k.box((x, y + 0.1, z), (r * 3, 0.24, r * 3), 'ConcreteDark', bevel=0.03)
    b.k.tube((x, y + 0.2, z), (x, y + h, z), r * 0.8, None, 12, 'SteelGrayLight')
    b.k.tube((x, y + h - 0.12, z), (x, y + h + 0.16, z), r * 1.35, r * 0.5, 12, 'SteelGrayDark')
    b.solido(x - r, y, z - r, x + r, y + h, z + r)


def lampadaFora(b, x, y, z, yaw=0, alcance=9.0, forca=1.8):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-0.12, -0.08, 0, 0.12, 0.1, 0.05, 'SteelGrayDark')
        b.k.tube((0, 0.04, 0.04), (0, 0.1, 0.36), 0.03, sides=6, color='SteelGrayDark')
        b.d.tube((0, 0.0, 0.36), (0, 0.14, 0.36), 0.2, 0.06, 10, 'SteelGrayDark')
        b.g.tube((0, -0.05, 0.36), (0, 0.0, 0.36), 0.08, 0.12, 8, 'Flash')
        luz(b, 0, -0.35, 0.5, 'Flash', alcance, forca)


def faixa_perigo(b, x0, x1, z0, z1, y, passo=0.5, camada='d', cores=('Hazard', 'ClothBlack')):
    longo = x1 - x0 > z1 - z0
    n = max(1, round((x1 - x0 if longo else z1 - z0) / passo))
    for i in range(n):
        if longo: q = (x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n, z0, z1)
        else: q = (x0, x1, z0 + (z1 - z0) * i / n, z0 + (z1 - z0) * (i + 1) / n)
        getattr(b, camada).quad((q[0], y, q[2]), (q[0], y, q[3]), (q[1], y, q[3]), (q[1], y, q[2]), cores[i % 2])


def placa_mer(b, texto, x, y, z, yaw=0, w=1.4, h=0.42, cor='LabTeal', letra='EyeWhite', camada='d', sub=None, borda='LabWhite'):
    alto = h * (0.3 if sub else 0.4)
    folga = 0.2 + h * 0.1
    cabe = max(medida_texto(texto, alto), medida_texto(sub, h * 0.17) if sub else 0) + folga
    if cabe > w * 1.3:
        alto *= w * 1.3 / cabe
        cabe = w * 1.3
    w = max(w, cabe)
    with b.frame(x, y, z, yaw):
        k = getattr(b, camada)
        k.chapa([(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)], -0.02, 0.014, borda, ch=0.008)
        k.quina(-w / 2 + 0.034, -h / 2 + 0.034, 0.012, w / 2 - 0.034, h / 2 - 0.034, 0.02, cor, sem='tb')
        k.quina(-w / 2 + 0.034, -h / 2 + 0.034, 0.019, w / 2 - 0.034, -h / 2 + 0.034 + h * 0.07, 0.0245, 'JumpOrange', sem='t')
        escrita(b, texto, 0, h * 0.15 if sub else h * 0.035, 0.0255, 0, alto, letra, camada, w - folga + 0.02)
        if sub: escrita(b, sub, 0, -h * 0.2, 0.0255, 0, h * 0.17, letra, camada, w - folga + 0.02)


def telhado_chapa(c, x0, x1, z0, z1, y, h, eixo='x', beiral=0.5, tesouras=4.0, fora='chapa', lampadas=False):
    t = c.te
    X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t

    def faz():
        b = c.b
        cx, cz = (X0 + X1) / 2, (Z0 + Z1) / 2
        L, W = (X1 - X0, Z1 - Z0) if eixo == 'x' else (Z1 - Z0, X1 - X0)
        meia = W / 2
        baixo, alto, m = y - h / meia * beiral, y + h, L / 2 + beiral
        with b.frame(c.x, c.y0, c.z, c.yaw).frame(cx, 0, cz, 0 if eixo == 'x' else 90):
            for s in (1, -1):
                p = [(-m, baixo, s * (meia + beiral)), (m, baixo, s * (meia + beiral)), (m, alto, 0), (-m, alto, 0)]
                if s < 0: p = [p[1], p[0], p[3], p[2]]
                agua(b, *p, 'chapa', 0.16, 'forro_chapa', detalhe=False)
                n = round(2 * m / 0.75)
                for i in range(n + 1):
                    u = -m + 0.05 + (2 * m - 0.1) * i / n
                    tubo(b, (u, baixo + 0.015, s * (meia + beiral)), (u, alto + 0.015, s * 0.05), 0.045, 'MetalPlateDark' if i % 4 == 0 else 'SteelGrayLight', 'd')
            b.k.tube((-m - 0.04, alto + 0.05, 0), (m + 0.04, alto + 0.05, 0), 0.17, None, 6, 'MetalPlateDark')
            for x, yaw in ((-L / 2 + t / 2, -90), (L / 2 - t / 2, 90)): oitao(b, x, 0, yaw, W, y, h, t, fora, 'forro_chapa', [], 3)
            if tesouras:
                n = max(1, round((L - 2 * t) / tesouras))
                for i in range(1, n):
                    u = -L / 2 + t + (L - 2 * t) * i / n
                    a = meia - t
                    viga_i(b, (u, y + 0.05, -a), (u, y + 0.05, a), 0.2, 0.26)
                    for s in (-1, 1):
                        viga_i(b, (u, y + 0.02, s * (a - 0.06)), (u, alto - 0.36, 0), 0.16, 0.2, camada='d')
                        for f in (0.35, 0.68): tubo(b, (u, y + 0.1, s * a * f), (u, y + h * (1 - f) - 0.3, s * a * f), 0.05, 'SteelGrayDark', 'd')
                    if lampadas:
                        for q in (-0.5, 0.5):
                            tubo(b, (u, y - 0.08, a * q), (u, y - 0.5, a * q), 0.02, 'MetalDark', 'd')
                            b.d.tube((u, y - 0.78, a * q), (u, y - 0.48, a * q), 0.34, 0.1, 10, 'MetalDark')
                            b.g.tube((u, y - 0.8, a * q), (u, y - 0.785, a * q), 0.27, None, 10, 'Flash')
    c.telhados.append(faz)


def cerca(o, a, c):
    n = max(1, round(math.dist(a, c) / 2.94))
    yaw = math.degrees(math.atan2(-(c[1] - a[1]), c[0] - a[0]))
    for i in range(n):
        f = (i + 0.5) / n
        o.poe('cerca_tela', a[0] + (c[0] - a[0]) * f, a[1] + (c[1] - a[1]) * f, yaw, livre=True)


def senta(s, mesa, nome='cadeira_escritorio', u=0.0, v=0.72):
    c, q = math.cos(math.radians(mesa.yaw)), math.sin(math.radians(mesa.yaw))
    return s.poe(nome, mesa.x + u * c + v * q, mesa.z - u * q + v * c, mesa.yaw + 180)


@peca('caminhao_mer', 3.0, 7.2, 3.36, solido=None, familia='patio', variantes=3)
def caminhaoMer(b, i): carcaca(b.k, 0, 0, 0, 'caminhao', ('ClothOlive', 'AirlinerTeal', 'JumpOrange')[i], False, y=0.0, seed=4 + i, falta=(((1, 1),), (), ((2, -1),))[i], lona=i != 1)


@peca('jipe_mer', 2.0, 4.2, 2.38, solido=None, familia='patio', variantes=2)
def jipeMer(b, i): carcaca(b.k, 0, 0, 0, 'jipe', ('ClothOlive', 'ClothKhaki')[i], False, y=0.0, seed=9 + i)


@mer('carreta_mer', 3.0, 8.6, 1.6, solido=[(-1.45, 0, -4.2, 1.45, 1.15, 2.4), (-0.7, 0.9, 2.4, 0.7, 1.55, 4.3)], centra='')
def carretaMer(p, rng, i): velha(p, rng, carreta, cor='JumpOrange')


@peca('cancela_mer', 0.7, 0.8, 1.3, familia='patio')
def cancelaMer(b, comp=7.0, sobe=68):
    b.k.box((0, 0.55, 0), (0.46, 1.1, 0.42), 'JumpOrange', bevel=0.03)
    b.d.box((0, 1.13, 0), (0.52, 0.06, 0.48), 'SteelGrayDark')
    with b.frame(0, 0.95, 0.27, 0, 0, sobe):
        for i in range(9): b.d.tijolo(comp * i / 9, -0.07, -0.035, comp * (i + 1) / 9, 0.07, 0.035, 'HullRed' if i % 2 else 'EyeWhite', sem='ed')
        b.d.tijolo(-0.4, -0.15, -0.05, 0, 0.15, 0.05, 'MetalDark')


@peca('holofote_alto', 2.3, 1.1, 9.1, solido=[(-0.4, 0, -0.4, 0.4, 5.0, 0.4)], familia='patio')
def holofoteAlto(b, h=8.5):
    b.k.box((0, 0.25, 0), (1.0, 0.5, 1.0), 'Concrete', bevel=0.05)
    trelica(b, -0.18, 0.18, -0.18, 0.18, 0.5, h, 0.8, 0.045, 0.02, camada='d')
    b.k.tijolo(-1.1, h, -0.1, 1.1, h + 0.12, 0.1, 'SteelGrayDark')
    for i in range(4):
        with b.frame(-0.9 + 0.6 * i, h + 0.34, 0.1, 0, 32):
            b.k.box((0, 0, 0), (0.42, 0.42, 0.24), 'JumpOrange', bevel=0.04)
            b.g.tijolo(-0.17, -0.17, 0.12, 0.17, 0.17, 0.135, 'Frost', sem='t')


chamas['holofote_alto'] = (0, 8.4, 0.9)


@peca('mastro_radio', 1.0, 1.0, 17.0, solido=[(-0.45, 0, -0.45, 0.45, 15, 0.45)], familia='patio')
def mastroRadio(b, h=15.0):
    b.k.box((0, 0.2, 0), (1.0, 0.4, 1.0), 'Concrete', bevel=0.04)
    p = lambda i, v: (math.cos(math.tau * i / 3) * 0.34, v, math.sin(math.tau * i / 3) * 0.34)
    m = round(h / 1.1)
    for i in range(3):
        b.k.tube(p(i, 0.3), p(i, h), 0.05, None, 5, 'HullRed' if i == 0 else 'EyeWhite', (False, True))
        for j in range(m): b.d.tube(p(i, 0.4 + (h - 0.4) * j / m), p(i + 1, 0.4 + (h - 0.4) * (j + 1) / m), 0.022, None, 3, 'SteelGrayLight', (False, False))
    b.k.tijolo(-0.42, h - 0.05, -0.42, 0.42, h + 0.03, 0.42, 'SteelGrayDark')
    b.k.tube((0, h, 0), (0, h + 1.8, 0), 0.04, 0.015, 6, 'MetalLight')
    b.g.blob((0, h + 0.15, 0), 0.14, 'NadirRed', 0)
    for v, yaw, r in ((h - 1.4, 30, 0.95), (h - 3.4, 160, 0.75), (h - 5.0, 265, 0.75)):
        for i in range(3): b.d.tube(p(i, v), p(i + 1, v), 0.035, None, 6, 'SteelGrayDark'), b.d.tube((0, v, 0), p(i, v), 0.03, None, 6, 'SteelGrayDark')
        with b.frame(0, v, 0, yaw, -14):
            anel = lambda q, d: [(math.cos(math.tau * i / 14) * q, math.sin(math.tau * i / 14) * q, 0.55 + d) for i in range(14)]
            b.d.rings([anel(0.05, 0.0), anel(r * 0.6, r * 0.1), anel(r, r * 0.3)], 'LabWhite', (True, False), True)
            b.d.rings([anel(r, r * 0.3), anel(r * 0.6, r * 0.13), anel(0.05, 0.03)], 'SteelGrayLight', (False, True), True)
            b.d.tube((0, 0, -0.02), (0, 0, 0.56 + r * 0.8), 0.045, None, 6, 'MetalDark')


def chaoHeliponto(b, i, r=8.2, y=0.24, n=32):
    anel = lambda q, v: [(math.sin(math.tau * (k + 0.5) / n) * q, v, math.cos(math.tau * (k + 0.5) / n) * q) for k in range(n)]
    b.casco(anel(r + 0.8, -0.3)[::2] + anel(r + 0.8, 0.0)[::2] + anel(r, y)[::2])


@refaz('heliponto_mer', 17.92, 17.92, 0.36, 'heliponto redondo com balizas e pintura', fora=True, centra='', solido=None, familia='patio', depois=chaoHeliponto)
def helipontoMer(p, rng, i):
    r, y, n = 8.2, 0.24, 32
    anel = lambda q, v: [(math.sin(math.tau * (k + 0.5) / n) * q, v, math.cos(math.tau * (k + 0.5) / n) * q) for k in range(n)]
    p.aneis([anel(r + 0.8, 0.0), anel(r + 0.62, 0.07), anel(r + 0.06, y - 0.01), anel(r - 0.02, y)], 'ConcreteDark', (False, False))
    p.aneis([anel(r - 0.02, y - 0.03), anel(r - 0.02, y), anel(r - 0.42, y + 0.001)], 'Concrete', (False, False))
    p.disco_chao((0, y, 0), r - 0.42, 'Asphalt', n)
    marca = lambda a0, a1, r0, r1, v, cor: p.d.face([(math.sin(a) * q, v, math.cos(a) * q) for a, q in ((a0, r0), (a0, r1), (a1, r1), (a1, r0))], cor)
    for k in range(48):
        a = math.tau * k / 48
        if k % 4 != 3: marca(a, a + math.tau / 48, r * 0.78, r * 0.835, y + 0.0045, 'EyeWhite')
    for k in range(32): marca(math.tau * k / 32, math.tau * (k + 1) / 32, r * 0.52, r * 0.545, y + 0.0045, 'Hazard')
    for u0, u1, v0, v1 in ((-1.9, -1.15, -2.5, 2.5), (1.15, 1.9, -2.5, 2.5), (-1.15, 1.15, -0.375, 0.375)): p.d.face([(u0, y + 0.0045, v0), (u0, y + 0.0045, v1), (u1, y + 0.0045, v1), (u1, y + 0.0045, v0)], 'Hazard')
    for g in range(16):
        with p.frame(0, 0, 0, g * 22.5 + 5.6):
            z = r * 0.965
            p.torno([(0.13, 0), (0.13, 0.025), (0.085, 0.05)], 'SteelGrayDark', 12, (0, y - 0.004, z))
            p.torno([(0.07, 0.045), (0.072, 0.07), (0.05, 0.1), (0.015, 0.112)], 'LightBladeGreen' if g % 2 else 'Frost', 12, (0, y, z), em='g')
            for q in range(3): paraf(p, math.cos(math.tau * q / 3) * 0.105, y + 0.022, z + math.sin(math.tau * q / 3) * 0.105, 0.012, 'SteelGrayLight', 'y')
            if g % 4 == 0:
                p.torno([(0.12, 0), (0.1, 0.012)], 'SteelGrayDark', 12, (0, y - 0.002, r * 0.66), em='d')
                argolaCano(p, (0, y + 0.012, r * 0.66), 0.055, 0.012, 'Rust', 'y', 10, 5, 'd')


@refaz('tenda_lona', 3.76, 4.21, 2.92, 'barraca de lona com abas enroladas, estais e janela de tela; aberta em +z', fora=True, centra='', solido=[(-1.72, 0, -2.0, -1.62, 2.0, 2.0), (1.62, 0, -2.0, 1.72, 2.0, 2.0), (-1.7, 0, -2.05, 1.7, 2.6, -1.95)], frente=0.8, familia='acampamento', variantes=4)
def tendaLona(p, rng, i):
    cor, dentro = (('ClothKhaki', 'KhakiLight'), ('JumpOrange', 'PlasterPeach'), ('Tarp', 'BossReserved00'), ('ClothBrown', 'ClothKhaki'))[i]
    corda, pau = 'Rope', 'WoodLight'
    zs = [-2.06 + 4.12 * q / 12 for q in range(13)]
    cede = lambda z: 0.055 * math.sin(math.pi * (z + 2.0) / 2.0) ** 2
    perfil = [(0, 2.9, 0.4), (0.4, 2.67, 0.9), (0.85, 2.44, 1.0), (1.3, 2.22, 0.9), (1.69, 2.07, 0.4), (1.83, 1.99, 0.5)]
    for s in (-1, 1):
        linhas = [[(s * x, y - cede(z) * f, z) for x, y, f in perfil] + [(s * 1.838, 1.86 - 0.03 * abs(math.sin(z * 3.2)) - cede(z) * 0.5, z)] for z in zs]
        p.folha(linhas if s > 0 else linhas[::-1], cor, 0.014, avesso=dentro)
        parede = [[(s * (1.665 + 0.018 * math.sin(z * 4.3 + y * 1.5) * (0.3 + 0.7 * math.sin(math.pi * min(1, y / 2.05)))), y, z * 0.97) for y in (0.0, 0.35, 0.9, 1.5, 2.06)] for z in zs]
        p.folha(parede if s < 0 else parede[::-1], cor, 0.014, avesso=dentro)
        p.folha([[(s * (1.67 + a), y, z * 0.97) for a, y in ((0.0, 0.1), (0.025, 0.03), (0.12, 0.012))] for z in zs][::s], dentro, 0.01, em='d')
        for z in (-1.9, 0.0, 1.9): p.cano([(s * 1.61, 0, z), (s * 1.61, 2.09, z)], 0.026, pau, 8)
        p.cano([(s * 1.61, 2.015, -1.96), (s * 1.61, 2.015, 1.96)], 0.024, pau, 8)
        for z in (-1.9, 1.9): p.cano([(s * 1.61, 2.0, z), (0, 2.765, z)], 0.026, pau, 8)
        for z in (-1.9, -0.65, 0.65, 1.9):
            p.torno([(0.02, 1.965), (0.02, 1.99)], 'Brass', 8, (s * 1.8, 0, z), em='d')
            p.cano([(s * 1.8, 1.985, z), (s * 1.85, 0.05, z)], 0.007, corda, 5, em='d')
            p.barra((s * 1.835, 0.0, z), (s * 1.865, 0.16, z), 0.03, 0.03, 'WoodDark', em='d')
        p.cano([(s * 1.5, 0.03, 1.98), (s * 1.5, 0.5, 1.985), (s * 1.48, 0.82, 1.98), (s * 1.5, 1.2, 1.985), (s * 1.49, 1.62, 1.98), (s * 1.52, 2.03, 1.97)], [0.115, 0.1, 0.068, 0.1, 0.068, 0.085], dentro, 12)
        for y in (0.82, 1.62):
            argolaCano(p, (s * 1.485, y, 1.98), 0.074, 0.01, corda, 'y', 10, 5)
            p.cano([(s * 1.485, y, 2.05), (s * 1.46, y - 0.12, 2.07)], 0.008, corda, 5, em='d')
        p.folha([[(s * x, y - 0.012 - d * (0.16 + 0.03 * math.sin(x * 9)), 2.05) for x, y, _ in perfil[:5]] for d in (0, 1)][::s], cor, 0.012)
    p.cano([(0, 2.79, -2.02), (0, 2.79, 2.02)], 0.026, pau, 8)
    topo = lambda x: 2.88 - abs(x) * 0.495
    xs = [-1.66 + 3.32 * q / 12 for q in range(13)]
    p.folha([[(x, max(0.0, f * topo(x) - 0.01), -1.985 - 0.012 * math.sin(x * 5 + f * 3)) for x in xs] for f in (0, 0.25, 0.5, 0.75, 1.0)], cor, 0.014, avesso=dentro)
    chapaR(p, 0, 1.45, -2.022, 0.94, 0.05, 0.64, 0.04, dentro, 0.006, 2, eixo='z', liso=False)
    chapaR(p, 0, 1.45, -2.027, 0.8, 0.06, 0.5, 0.03, 'CharLens', 0.002, 2, eixo='z', liso=False)
    for q in range(5): p.bloco(-0.32 + q * 0.16 - 0.004, 1.2, -2.031, -0.32 + q * 0.16 + 0.004, 1.7, -2.024, 'StoneDust', em='d')
    for q in range(3): p.bloco(-0.4, 1.32 + q * 0.13 - 0.004, -2.031, 0.4, 1.32 + q * 0.13 + 0.004, -2.024, 'StoneDust', em='d')
    p.cano([(-0.48, 1.83, -2.05), (0.0, 1.822, -2.052), (0.48, 1.83, -2.05)], 0.045, cor, 10)
    for x in (-0.3, 0.3): argolaCano(p, (x, 1.825, -2.05), 0.049, 0.008, corda, 'x', 10, 5, 'd')
    p.bloco(-1.6, 0, -1.94, 1.6, 0.012, 1.92, 'OliveDark' if i != 1 else 'ClothGray')


@peca('toldo_lona', 4.4, 3.4, 2.85, solido=[(s * 2.05 - 0.05, 0, z - 0.05, s * 2.05 + 0.05, 2.3, z + 0.05) for s in (-1, 1) for z in (-1.5, 1.5)], familia='acampamento', variantes=3)
def toldoLona(b, i):
    cor, avesso = (('Tarp', 'PlasterSky'), ('ClothOlive', 'OliveLight'), ('JumpOrange', 'PlasterPeach'))[i]
    alto = lambda x, z: 2.52 - z * 0.12 - 0.12 * (1 - (x / 2.15) ** 2) * (1 - (z / 1.65) ** 2) + 0.06
    xs, zs = [-2.15 + 4.3 * q / 6 for q in range(7)], [-1.65, -0.6, 0.6, 1.65]
    for x0, x1 in zip(xs, xs[1:]):
        for z0, z1 in zip(zs, zs[1:]):
            f = [(x0, alto(x0, z0), z0), (x0, alto(x0, z1), z1), (x1, alto(x1, z1), z1), (x1, alto(x1, z0), z0)]
            b.k.quad(*f, cor)
            b.k.quad(*[(x, y - 0.025, z) for x, y, z in f[::-1]], avesso)
    for s in (-1, 1):
        for z in (-1.5, 1.5): b.d.tube((s * 2.05, 0, z), (s * 2.05, alto(2.05, z), z), 0.045, None, 6, 'WoodLight')


@peca('torre_sonda', 2.08, 2.08, 6.05, solido=[(-0.35, 0, -0.35, 0.35, 3.0, 0.35)], familia='acampamento')
def torreSonda(b):
    pes = [(math.sin(a) * 1.2, math.cos(a) * 1.2) for a in (math.radians(45 + 90 * i) for i in range(4))]
    no = lambda i, f: (pes[i % 4][0] * (1 - f * 0.86), 5.5 * f, pes[i % 4][1] * (1 - f * 0.86))
    for i in range(4):
        b.k.box((pes[i][0], 0.05, pes[i][1]), (0.36, 0.1, 0.36), 'SteelGrayDark')
        b.k.tube(no(i, 0.01), no(i, 1), 0.06, None, 6, 'JumpOrange')
        b.casco([Vector(no(i, f)) + Vector((dx, 0, dz)) for f in (0, 0.4) for dx in (-0.06, 0.06) for dz in (-0.06, 0.06)])
        for f0, f1 in ((0.42, 0.62), (0.62, 0.8), (0.8, 0.98)):
            b.d.tube(no(i, f0), no(i + 1, f0), 0.03, None, 5, 'SteelGrayDark', (False, False))
            b.d.tube(no(i, f0), no(i + 1, f1), 0.022, None, 4, 'SteelGrayLight', (False, False))
    b.k.tube((0, 5.45, 0), (0, 5.75, 0), 0.24, None, 8, 'SteelGrayDark')
    b.g.blob((0, 5.92, 0), 0.12, 'NadirRed', 0)
    b.k.tube((0, 0, 0), (0, 0.5, 0), 0.34, None, 12, 'MetalPlateDark')
    b.k.tube((0, 0.5, 0), (0, 0.6, 0), 0.42, None, 12, 'SteelGrayLight')
    b.k.tube((0, 0.6, 0), (0, 5.45, 0), 0.07, None, 8, 'DrillSteel')
    b.k.box((0, 2.35, 0), (0.5, 0.7, 0.42), 'JumpOrange', bevel=0.05)
    b.d.box((0, 2.35, 0.23), (0.3, 0.4, 0.05), 'SteelGrayDark')


@peca('grade_perigo', 2.0, 0.12, 1.12, familia='acampamento')
def gradePerigo(b):
    for x in (-0.95, 0.95): b.k.tube((x, 0, 0), (x, 1.08, 0), 0.04, None, 6, 'SteelGrayDark')
    for v in (0.5, 1.04): b.k.tube((-0.95, v, 0), (0.95, v, 0), 0.036, None, 6, 'Hazard')
    b.d.tijolo(-0.4, 0.6, -0.012, 0.4, 0.95, 0.012, 'Hazard')
    b.d.tijolo(-0.33, 0.74, 0.012, 0.33, 0.8, 0.018, 'ClothBlack', sem='t')


@peca('hastes_sonda', 4.2, 1.1, 0.8, familia='acampamento')
def hastesSonda(b):
    for x in (-1.4, 1.4):
        b.k.tijolo(x - 0.08, 0, -0.52, x + 0.08, 0.12, 0.52, 'WoodDark', sem='b')
        for s in (-1, 1): b.d.tijolo(x - 0.05, 0.12, s * 0.5 - 0.03, x + 0.05, 0.78, s * 0.5 + 0.03, 'SteelGrayDark')
    fila = [(q * 0.2 - 0.4, 0.22) for q in range(5)] + [(q * 0.2 - 0.3, 0.395) for q in range(4)] + [(q * 0.2 - 0.2, 0.57) for q in range(3)]
    for i, (z, y) in enumerate(fila):
        d = ((i * 7) % 5 - 2) * 0.04
        b.k.tube((-1.95 + d, y, z), (1.95 + d, y, z), 0.095, None, 8, ('DrillSteel', 'SteelGrayLight', 'DrillWorn')[i % 3])


@peca('tora_banco', 1.7, 0.46, 0.46, familia='assento')
def toraBanco(b):
    b.k.tube((-0.82, 0.24, 0), (0.82, 0.24, 0), 0.21, 0.19, 8, 'BarkLight', (False, False))
    for s in (-1, 1): b.k.tube((s * 0.82, 0.24, 0), (s * 0.835, 0.24, 0), 0.2, None, 8, 'LogEnd')
    for s in (-1, 1): b.d.tijolo(s * 0.5 - 0.07, 0, -0.2, s * 0.5 + 0.07, 0.1, 0.2, 'WoodDark', sem='b')


@peca('saco_dormir', 0.8, 2.0, 0.2, solido=None, familia='acampamento', variantes=4)
def sacoDormir(b, i):
    cor = ('ClothNavy', 'ClothOlive', 'HullRed', 'ClothBrown')[i]
    b.k.box((0, 0.07, -0.15), (0.72, 0.14, 1.64), cor, bevel=0.05)
    b.k.box((0, 0.09, 0.8), (0.58, 0.17, 0.32), 'ClothWhite', bevel=0.06)
    b.d.box((0.05, 0.145, 0.5), (0.68, 0.03, 0.36), 'KhakiLight', bevel=0.012)
