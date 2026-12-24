import sys
from ilhado_blender import *
from DECOR_kit import *

pasta = os.path.join(os.path.dirname(os.path.dirname(root)), 'rascunho', 'MENU')


def lugar(x, y, z, turn=None): return Matrix.Translation((x, y, z)) @ (turn.to_4x4() if turn else Matrix.Identity(4))


def pedra(s, x, y, z, size, seed, color):
    piece = bmesh.new()
    bmesh.ops.create_icosphere(piece, subdivisions=2, radius=1.0)
    for i, v in enumerate(piece.verts):
        push = 1 + (noise(seed + round(v.co.x * 3) * 1.7 + round(v.co.y * 3) * 2.9 + round(v.co.z * 3) * 4.3) - 0.5) * 0.22
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2])) * push
    s.take(piece, lugar(x, y, z, spin('Z', noise(seed + 9) * 360)), color)


def fogueira():
    s = Shape()
    s.lathe([(0.0, 0.0, 'Smoke'), (0.5, 0.0, 'Smoke'), (0.46, 0.022, 'Smoke'), (0.3, 0.035, 'Soot'), (0.0, 0.04, 'Soot')], 14)
    for i in range(10):
        a = math.tau * (i + noise(i) * 0.3) / 10
        pedra(s, math.cos(a) * 0.55, math.sin(a) * 0.55, 0.055, (0.13 + noise(i + 3) * 0.05, 0.11, 0.09 + noise(i + 7) * 0.04), i * 3.1, ('RockMid', 'RockLight', 'SlateRock')[i % 3])
    for i in range(5):
        a = math.tau * i / 5 + 0.4
        s.tube([(math.cos(a) * 0.4, math.sin(a) * 0.4, 0.05), (math.cos(a) * 0.05, math.sin(a) * 0.05, 0.2)], [0.05, 0.036], 7, 'BarkDark' if i % 2 else 'Soot')
    return s.done('fogueira')


def tripe():
    s = Shape()
    top = Vector((0, 0, 1.28))
    for i in range(3):
        a = math.tau * i / 3 + 0.5
        foot = Vector((math.cos(a) * 0.86, math.sin(a) * 0.86, 0))
        end = top + (top - foot).normalized() * (0.12 + i * 0.03)
        s.tube([foot, (foot + end) / 2 + Vector((0.012, 0, 0)), end], [0.026, 0.023, 0.018], 6, 'BarkLight')
    s.ring((0, 0, 1.27), 0.045, 0.014, 'Rope', 10, 6)
    s.tube([(0, 0, 1.26), (0, 0, 0.86)], 0.007, 5, 'MetalDark')
    s.tube([(-0.1, 0, 0.72), (-0.09, 0, 0.82), (0, 0, 0.87), (0.09, 0, 0.82), (0.1, 0, 0.72)], 0.008, 5, 'MetalDark')
    s.lathe([(0.07, 0.5, 'Soot'), (0.125, 0.52, 'Soot'), (0.14, 0.58, 'ClothBlue'), (0.12, 0.68, 'ClothBlue'), (0.075, 0.725, 'ClothBlue'), (0.08, 0.735, 'MetalDark'), (0.03, 0.76, 'ClothBlue'), (0.018, 0.768, 'Black'), (0.022, 0.785, 'Black'), (0.0, 0.795, 'Black')], 14)
    s.tube([(0.12, 0, 0.58), (0.18, 0, 0.62), (0.205, 0, 0.69), (0.235, 0, 0.7)], [0.026, 0.02, 0.015, 0.013], 7, 'ClothBlue')
    return s.done('tripe')


def tronco():
    s = Shape()
    pontos = curve([(-1.25, 0.05, 0.19), (-0.5, -0.03, 0.21), (0.4, 0.03, 0.2), (1.2, -0.04, 0.185)], 4)
    raios = [0.17 + 0.035 * math.sin(i * 1.3) + (0.03 if i in (0, len(pontos) - 1) else 0) for i in range(len(pontos))]
    s.tube(pontos, raios, 10, 'DeadWood', caps=False)
    for i, sinal in ((0, -1), (-1, 1)):
        p, r = pontos[i], raios[i]
        turn = Matrix.Rotation(math.radians(90 * sinal), 3, 'Y')
        s.lathe([(r * 0.99, 0.0, 'BarkDark'), (r * 0.86, 0.012, 'LogEnd'), (r * 0.5, 0.004, 'WoodLight'), (r * 0.44, 0.008, 'LogEnd'), (0.0, 0.004, 'LogEnd')], 10, lugar(p.x, p.y, p.z, turn), close=(False, True), phase=0.5)
    s.tube([(0.72, 0.02, 0.28), (0.8, 0.14, 0.46), (0.79, 0.19, 0.56)], [0.06, 0.042, 0.03], 7, 'DeadWood')
    s.tube([(-0.85, 0.06, 0.24), (-0.96, 0.24, 0.3)], [0.05, 0.036], 7, 'DeadWood')
    return s.done('tronco')


def contorno(escala=1.0, cx=0.0, cz=0.0):
    fila = []
    alturas = [(0.0, 0.0), (0.075, 0.008), (0.135, 0.035), (0.182, 0.09), (0.196, 0.155), (0.18, 0.215), (0.144, 0.262), (0.121, 0.3), (0.126, 0.34), (0.143, 0.385), (0.142, 0.43), (0.113, 0.468), (0.066, 0.488), (0.0, 0.49)]
    for x, z in alturas: fila.append((x, z))
    for x, z in reversed(alturas[1:-1]): fila.append((-x, z))
    return [(cx + x * escala, cz + 0.245 + (z - 0.245) * escala) for x, z in fila]


def violao(nome, tampo, lado, braco):
    s = Shape()
    pe = Matrix(((1, 0, 0), (0, 0, -1), (0, 1, 0)))
    s.panel(contorno(), 0.1, lugar(0, 0.05, 0, pe), lado, 0.008, 2)
    s.panel(contorno(0.955), 0.006, lugar(0, -0.049, 0, pe), tampo, 0.002, 1)
    s.lathe([(0.058, 0, braco), (0.058, 0.004, braco), (0.05, 0.0045, 'Black'), (0.0, 0.0045, 'Black')], 18, lugar(0, -0.054, 0.312, pe), close=(False, True))
    s.box((0, -0.061, 0.13), (0.15, 0.014, 0.024), braco, 0.004)
    s.box((0, -0.071, 0.133), (0.085, 0.008, 0.006), 'Bone', 0.002)
    s.box((0, -0.034, 0.68), (0.05, 0.034, 0.44), lado, 0.01)
    s.box((0, -0.06, 0.645), (0.052, 0.013, 0.53), braco, 0.003)
    for z in (0.44, 0.5, 0.556, 0.61, 0.66, 0.707, 0.752, 0.794, 0.834, 0.872): s.box((0, -0.0675, z), (0.05, 0.003, 0.004), 'MetalLight', 0)
    s.box((0, -0.066, 0.905), (0.052, 0.012, 0.008), 'Bone', 0.002)
    pala = [(-0.028, 0.0), (0.028, 0.0), (0.041, 0.06), (0.043, 0.17), (0.018, 0.182), (-0.018, 0.182), (-0.043, 0.17), (-0.041, 0.06)]
    s.panel(pala, 0.022, lugar(0, -0.036, 0.9, spin('X', -9) @ pe), lado, 0.004, 1)
    for i in range(3):
        z = 0.95 + i * 0.045
        for k in (-1, 1):
            s.beam((k * 0.036, -0.034 + (z - 0.9) * 0.16, z), (k * 0.064, -0.034 + (z - 0.9) * 0.16, z), 0.009, 0.009, 'MetalLight', 0.002, segments=1)
            s.box((k * 0.07, -0.034 + (z - 0.9) * 0.16, z), (0.014, 0.012, 0.022), 'Bone', 0.004)
    for k in (-1, 0, 1): s.beam((k * 0.013, -0.0745, 0.135), (k * 0.012, -0.0715, 0.905), 0.0028, 0.0016, 'MetalLight', 0)
    return s.done(nome)


def caixote():
    s = Shape()
    w, d, h = 0.52, 0.4, 0.36
    for k in range(3):
        z = 0.062 + k * 0.118
        for y in (-1, 1): s.box((0, y * (d / 2 - 0.011), z), (w, 0.022, 0.104), 'PlankLight' if (k + (y > 0)) % 2 else 'WoodLight', 0.006)
        for x in (-1, 1): s.box((x * (w / 2 - 0.011), 0, z), (0.022, d - 0.05, 0.104), 'PlankLight' if k % 2 else 'WoodLight', 0.006)
    for x in (-1, 1):
        for y in (-1, 1): s.box((x * (w / 2 - 0.045), y * (d / 2 + 0.008), h / 2), (0.05, 0.02, h), 'PlankDark', 0.005)
    for k in range(4): s.box((0, -0.147 + k * 0.098, h + 0.009), (w + 0.03, 0.09, 0.022), 'PlankLight' if k % 2 else 'WoodLight', 0.005)
    s.lathe([(0.036, 0, 'White'), (0.04, 0.004, 'White'), (0.041, 0.078, 'White'), (0.043, 0.082, 'RoofBlue'), (0.038, 0.083, 'RoofBlue'), (0.036, 0.062, 'BarkDark'), (0.0, 0.062, 'BarkDark')], 14, lugar(-0.15, -0.06, h + 0.02))
    s.tube([(-0.19, -0.06, h + 0.085), (-0.222, -0.06, h + 0.078), (-0.224, -0.06, h + 0.048), (-0.19, -0.06, h + 0.038)], 0.006, 6, 'White')
    return s.done('caixote')


def lampiao():
    s = Shape()
    s.lathe([(0.085, 0, 'HullRed'), (0.092, 0.012, 'HullRed'), (0.092, 0.05, 'HullRed'), (0.06, 0.078, 'HullRed'), (0.056, 0.092, 'MetalDark'), (0.03, 0.096, 'MetalDark')], 14)
    s.lathe([(0.058, 0.246, 'MetalDark'), (0.07, 0.256, 'HullRed'), (0.05, 0.288, 'HullRed'), (0.03, 0.3, 'MetalDark'), (0.034, 0.326, 'MetalDark'), (0.0, 0.338, 'MetalDark')], 14)
    for k in (-1, 1): s.tube([(k * 0.086, 0, 0.05), (k * 0.096, 0, 0.16), (k * 0.066, 0, 0.266)], 0.008, 6, 'HullRed')
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        s.tube([(math.cos(a) * 0.052, math.sin(a) * 0.052, 0.09), (math.cos(a) * 0.072, math.sin(a) * 0.072, 0.17), (math.cos(a) * 0.05, math.sin(a) * 0.05, 0.25)], 0.0035, 5, 'MetalDark')
    s.tube(curve([(-0.09, 0, 0.2), (-0.1, 0.05, 0.3), (0, 0.075, 0.39), (0.1, 0.05, 0.3), (0.09, 0, 0.2)], 4), 0.0045, 5, 'MetalDark')
    corpo = s.done('lampiao')
    s = Shape()
    s.lathe([(0.044, 0.09, 'Fire'), (0.064, 0.13, 'Fire'), (0.066, 0.17, 'Flash'), (0.056, 0.22, 'Fire'), (0.046, 0.25, 'Fire')], 14)
    return corpo, s.done('lampiao_brilho')


def barco():
    piece = bmesh.new()
    s = Shape()
    casco, faixa, dentro, borda = s.slot('RoofBlue'), s.slot('White'), s.slot('WoodLight'), s.slot('WoodDark')
    aneis = []
    n = 13
    for i in range(n):
        t = i / (n - 1)
        y = 1.55 - 3.1 * t
        w = 0.62 * (1 - max(0, (t - 0.35) / 0.65) ** 2.3) * (0.86 + 0.14 * min(1, t / 0.3)) + 0.012
        topo = 0.46 + 0.05 * (1 - t) ** 2 + 0.2 * max(0, t - 0.4) ** 1.6 * 1.6
        fundo = 0.02 + 0.32 * max(0, (t - 0.72) / 0.28) ** 2.2
        fora = [(-w, topo), (-w * 0.96, topo - (topo - fundo) * 0.3), (-w * 0.8, topo - (topo - fundo) * 0.68), (-w * 0.42, fundo), (w * 0.42, fundo), (w * 0.8, topo - (topo - fundo) * 0.68), (w * 0.96, topo - (topo - fundo) * 0.3), (w, topo)]
        g = min(0.035, w * 0.45)
        miolo = [(x * (w - g) / w, z + (0 if k in (0, 7) else g * 0.9)) for k, (x, z) in enumerate(fora)]
        aneis.append([piece.verts.new((x, y, z)) for x, z in fora + miolo[::-1]])
    for i in range(n - 1):
        a, b = aneis[i], aneis[i + 1]
        for k in range(16):
            j = (k + 1) % 16
            face = piece.faces.new((a[k], a[j], b[j], b[k]))
            face.material_index = borda if k in (7, 15) else faixa if k in (0, 6) else casco if k < 7 else dentro
    for ponta, vira in ((aneis[0], False), (aneis[-1], True)):
        for k in range(7):
            quad = [ponta[k], ponta[15 - k], ponta[14 - k], ponta[k + 1]]
            face = piece.faces.new(quad[::-1] if vira else quad)
            face.material_index = casco
    bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
    s.take(piece, Matrix.Identity(4))
    popa = [(-0.525, 0.5), (-0.505, 0.36), (-0.42, 0.18), (-0.22, 0.036), (0.22, 0.036), (0.42, 0.18), (0.505, 0.36), (0.525, 0.5)]
    s.panel(popa, 0.05, lugar(0, 1.562, 0, Matrix(((1, 0, 0), (0, 0, -1), (0, 1, 0)))), 'White', 0.005, 1)
    for y, w in ((0.85, 1.08), (0.05, 1.12), (-0.7, 0.64)): s.box((0, y, 0.34), (w, 0.2, 0.035), 'PlankLight', 0.008)
    for k, (x0, x1) in enumerate(((-0.1, -0.24), (0.13, 0.2))):
        s.tube([(x0, -0.78, 0.383), (x1, 1.95, 0.592)], 0.021, 7, 'WoodLight')
        s.box((x1 + (x1 - x0) * 0.08, 2.14, 0.607), (0.13, 0.46, 0.018), 'White' if k else 'PlankLight', 0.006, spin('X', 4.4))
    s.tube(curve([(0, -1.5, 0.63), (0.1, -1.75, 0.42), (0.02, -1.98, 0.08), (0.3, -2.3, 0.03), (0.75, -2.2, 0.03)], 4), 0.014, 6, 'Rope')
    return s.done('barco')


def barraca():
    s = Shape()
    alto, meia, fundo = 1.36, 1.02, 1.15
    for k in (-1, 1):
        fora = []
        for i in range(6):
            t = i / 5
            fora.append((k * meia * t, alto - (alto - 0.03) * t - 0.07 * math.sin(math.pi * t)))
        piece = bmesh.new()
        fileiras = []
        for y in (-fundo, -0.4, 0.4, fundo):
            cai = 0.05 * (1 - (y / fundo) ** 2)
            fileiras.append(([piece.verts.new((x, y, z - cai * (1 - i / 5))) for i, (x, z) in enumerate(fora)], [piece.verts.new((x - k * 0.012, y, z - 0.026 - cai * (1 - i / 5))) for i, (x, z) in enumerate(fora)]))
        for (a, b), (c, d) in zip(fileiras, fileiras[1:]):
            for i in range(5):
                piece.faces.new((a[i], a[i + 1], c[i + 1], c[i]))
                piece.faces.new((b[i], d[i], d[i + 1], b[i + 1]))
            piece.faces.new((a[5], b[5], d[5], c[5]))
            piece.faces.new((a[0], c[0], d[0], b[0]))
        for a, b in (fileiras[0], fileiras[-1]):
            for i in range(5): piece.faces.new((a[i], b[i], b[i + 1], a[i + 1]))
        bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
        s.take(piece, Matrix.Identity(4), 'Canvas')
    s.panel([(-meia + 0.06, 0.03), (meia - 0.06, 0.03), (0, alto - 0.09)], 0.02, lugar(0, fundo - 0.04, 0, Matrix(((1, 0, 0), (0, 0, -1), (0, 1, 0)))), 'ClothKhaki', 0, 1)
    for y in (-fundo - 0.03, fundo + 0.03): s.tube([(0, y, 0), (0, y, alto + 0.12)], 0.024, 7, 'BarkLight')
    s.tube([(0, -fundo - 0.12, alto - 0.0), (0, fundo + 0.12, alto - 0.0)], 0.02, 6, 'BarkLight')
    for k in (-1, 1):
        s.tube([(0, k * (fundo + 0.05), alto + 0.05), (0, k * (fundo + 1.0), 0.03)], 0.008, 5, 'Rope')
        s.box((0, k * (fundo + 1.0), 0.05), (0.035, 0.035, 0.16), 'WoodDark', 0.006, spin('X', k * 22))
    s.box((0.08, 0.1, 0.06), (0.72, 1.9, 0.1), 'ClothRed', 0.035)
    s.box((0.08, 0.82, 0.14), (0.52, 0.32, 0.12), 'ClothWhite', 0.045)
    return s.done('barraca')


def mastro():
    s = Shape()
    s.tube([(0, 0, -0.25), (0.012, 0, 1.6), (0, 0, 3.3)], [0.034, 0.03, 0.022], 7, 'BarkLight')
    s.lathe([(0.03, 3.3, 'Rope'), (0.04, 3.32, 'Rope'), (0.03, 3.36, 'Rope'), (0.0, 3.37, 'Rope')], 8)
    for z in (2.62, 3.2): s.ring((0, 0, z), 0.028, 0.009, 'Rope', 10, 5)
    pau = s.done('mastro')
    s = Shape()
    piece = bmesh.new()
    nx, nz, comp, alt = 16, 6, 1.05, 0.62
    azul, claro = s.slot('RoofBlue'), s.slot('ClothWhite')
    lados = []
    for y in (-0.004, 0.004): lados.append([[piece.verts.new((-comp * i / nx, y, -alt * (0.5 + (k / nz - 0.5) * (1 - 0.32 * i / nx)))) for k in range(nz + 1)] for i in range(nx + 1)])
    for lado, grade in enumerate(lados):
        for i in range(nx):
            for k in range(nz):
                quad = [grade[i][k], grade[i + 1][k], grade[i + 1][k + 1], grade[i][k + 1]]
                piece.faces.new(quad[::-1] if lado else quad).material_index = azul if k in (2, 3) else claro
    bmesh.ops.recalc_face_normals(piece, faces=[])
    piece.normal_update()
    s.take(piece, Matrix.Identity(4))
    pano = s.done('bandeira')
    pano.location = (-0.024, 0, 3.22)
    return pau, pano


def gaivota():
    s = Shape()
    s.tube([(0, -0.3, 0.02), (0, -0.24, 0.03), (0, -0.17, 0.02), (0, 0.0, 0.0), (0, 0.17, 0.01), (0, 0.3, 0.03)], [0.012, 0.05, 0.055, 0.085, 0.055, 0.014], 8, 'White')
    s.beam((0, -0.29, 0.02), (0, -0.375, 0.005), 0.022, 0.024, 'BlossomYellowDark', 0.004, segments=1)
    s.panel([(-0.03, 0.2), (0.03, 0.2), (0.085, 0.4), (-0.085, 0.4)], 0.012, lugar(0, 0, 0.012), 'White', 0, 1)
    for k in (-1, 1): s.box((k * 0.041, -0.255, 0.045), (0.012, 0.016, 0.016), 'EyeBlack', 0.003, segments=1)
    partes = [s.done('gaivota')]
    for k, nome in ((1, 'gaivota_asa_a'), (-1, 'gaivota_asa_b')):
        s = Shape()
        piece = bmesh.new()
        linhas = [(0.0, -0.1, 0.1, 0.0), (0.28, -0.15, 0.09, 0.07), (0.5, -0.12, 0.08, 0.06), (0.74, -0.02, 0.07, 0.02), (0.9, 0.07, 0.1, -0.02)]
        cima, baixo = [], []
        for x, frente, tras, z in linhas:
            cima.append([piece.verts.new((k * x, frente, z + 0.008)), piece.verts.new((k * x, (frente + tras) / 2, z + 0.022)), piece.verts.new((k * x, tras, z + 0.006))])
            baixo.append([piece.verts.new((k * x, frente, z - 0.004)), piece.verts.new((k * x, (frente + tras) / 2, z - 0.002)), piece.verts.new((k * x, tras, z - 0.002))])
        cinza, ponta, claro = s.slot('SteelGrayLight'), s.slot('SlateDark'), s.slot('White')
        for i in range(4):
            cor = ponta if i == 3 else cinza
            for j in range(2):
                piece.faces.new((cima[i][j], cima[i + 1][j], cima[i + 1][j + 1], cima[i][j + 1])).material_index = cor
                piece.faces.new((baixo[i][j], baixo[i][j + 1], baixo[i + 1][j + 1], baixo[i + 1][j])).material_index = ponta if i == 3 else claro
            piece.faces.new((cima[i][0], baixo[i][0], baixo[i + 1][0], cima[i + 1][0])).material_index = cor
            piece.faces.new((cima[i][2], cima[i + 1][2], baixo[i + 1][2], baixo[i][2])).material_index = claro if i < 3 else ponta
        for a, b in ((cima[0], baixo[0]), (cima[-1], baixo[-1])):
            for j in range(2): piece.faces.new((a[j], a[j + 1], b[j + 1], b[j])).material_index = cinza
        bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
        s.take(piece, Matrix.Identity(4))
        asa = s.done(nome)
        asa.location = (k * 0.05, -0.02, 0.05)
        partes.append(asa)
    return partes


reset()
feitos = [fogueira(), tripe(), tronco(), violao('violao_claro', 'WoodLight', 'RootDark', 'WoodDark'), violao('violao_escuro', 'TimberRed', 'TimberRedDark', 'Soot'), caixote(), *lampiao(), barco(), barraca(), *mastro(), *gaivota()]
bpy.context.view_layer.update()
export('MENU/acampamento', feitos)
if '--costas' in sys.argv:
    for material in bpy.data.materials: material.use_backface_culling = True
if '--fotos' in sys.argv:
    lugares = {'fogueira': (0, 0), 'tripe': (0, 0), 'tronco': (0, 1.4), 'violao_claro': (-1.6, 0.6), 'violao_escuro': (-2.2, 0.6), 'caixote': (1.6, 0.8), 'lampiao': (1.6, 0.8), 'lampiao_brilho': (1.6, 0.8), 'barco': (4, 1), 'barraca': (-4.4, 1), 'mastro': (3, 3), 'bandeira': (3, 3), 'gaivota': (0.4, -1.4), 'gaivota_asa_a': (0.4, -1.4), 'gaivota_asa_b': (0.4, -1.4)}
    for o in feitos:
        x, y = lugares[o.name]
        o.location = o.location + Vector((x, y, 0.38 if o.name.startswith('lampiao') else 0))
    bpy.context.view_layer.update()
    preview(os.path.join(pasta, 'camp.png'), (25, 200), 16, 1100, zoom=1.5)
    preview(os.path.join(pasta, 'viol.png'), (20, 160), 8, 700, [o for o in feitos if o.name.startswith('violao')])
    for nome in ('barco', 'barraca', 'mastro', 'bandeira'): preview(os.path.join(pasta, 'costas_' + nome + '.png'), (30, 120, 180, 300), 20, 560, [o for o in feitos if o.name.startswith(nome)])
    preview(os.path.join(pasta, 'fogo.png'), (30,), 14, 700, [o for o in feitos if o.name in ('fogueira', 'tripe', 'tronco', 'caixote', 'lampiao', 'lampiao_brilho')])
if '--cena' in sys.argv:
    texto = open(os.path.join(root, 'Assets/Ilhado/Scripts/World/MenuCamp.cs'), encoding='utf8').read()
    for linha in re.findall(r'new Seat \{ (.*?) \}', texto):
        campo = dict(re.findall(r'(\w+) = "?([\w.\-]+?)"?f?(?:,|$)', linha))
        o = bpy.data.objects.get(campo['name'])
        if not o: continue
        v = lambda nome: float(campo.get(nome, '0').rstrip('f'))
        giro = Matrix.Rotation(math.radians(-v('yaw')), 4, 'Z') @ Matrix.Rotation(math.radians(v('lean')), 4, 'X') @ Matrix.Rotation(math.radians(v('roll')), 4, 'Y')
        base = bpy.data.objects[campo['on']].matrix_world.copy() if 'on' in campo else Matrix.Identity(4)
        o.matrix_world = base @ Matrix.Translation((-v('x'), -v('z'), v('lift'))) @ giro
        bpy.context.view_layer.update()
        if campo['name'] == 'lampiao': bpy.data.objects['lampiao_brilho'].matrix_world = o.matrix_world
    pano = bpy.data.objects['bandeira']
    pano.matrix_world = bpy.data.objects['mastro'].matrix_world @ Matrix.Translation((-0.024, 0, 3.22))
    for nome in ('gaivota', 'gaivota_asa_a', 'gaivota_asa_b'): bpy.data.objects[nome].hide_render = True
    bpy.ops.mesh.primitive_plane_add(size=60)
    bpy.context.object.data.materials.append(swatch('Sand'))
    cena = bpy.context.scene
    luz = bpy.data.objects.new('sol', bpy.data.lights.new('sol', 'SUN'))
    luz.data.energy, luz.data.color = 3.5, (1, 0.8, 0.6)
    luz.rotation_euler = (math.radians(68), 0, math.radians(-35))
    cena.collection.objects.link(luz)
    cena.world = bpy.data.worlds.new('ceu')
    cena.world.use_nodes = True
    next(n for n in cena.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (0.5, 0.6, 0.75, 1)
    olho = bpy.data.objects.new('olho', bpy.data.cameras.new('olho'))
    cena.collection.objects.link(olho)
    cena.camera = olho
    cena.view_settings.view_transform = 'Standard'
    cena.render.resolution_x, cena.render.resolution_y = 1280, 720
    for nome, lugar_olho, giro, campo_v in (('cena_menu', (1.53, 7.85, 1.35), 180, 43), ('cena_perto', (0.6, 4.4, 1.3), 186, 36), ('cena_lado', (4.5, -0.6, 1.2), 98, 36)):
        olho.location = lugar_olho
        olho.rotation_euler = (math.radians(86), 0, math.radians(giro))
        olho.data.sensor_fit = 'VERTICAL'
        olho.data.angle = math.radians(campo_v)
        cena.render.filepath = os.path.join(pasta, nome + '.png')
        bpy.ops.render.render(write_still=True)
