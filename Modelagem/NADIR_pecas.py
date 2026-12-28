from OFICINA import *
from ABISMO_leitor import cruzam, le
from ABISMO_meridiano import placa_mer, mastro_antena, escrita

estilos['nadir'] = dict(base='PlasterWhite', tons=('PlasterWhite',), raros=('LabWhite',), topo='ConcreteDark', moldura='SteelGrayDark', vao='SteelGrayDark', fiada=1.6, pedra=(1.2, 2.4), tinta=0.1, relevo=0.0, alto=0.02)
estilos['nadir_dentro'] = dict(estilos['mer_claro'], base='PlasterCream', tons=('PlasterCream',), raros=('PlasterCream',))
pisos['nadir'] = dict(lado=(2.0, 2.0), tons=('FloorTile',), chance=1.0)
cor_piso['nadir'] = 'FloorTile'
pisos['vinil_lab'] = dict(lado=(1.0, 1.0), xadrez=('LabWhite', 'FloorTile'), chance=1.0, falta=0)
pisos['vinil_dorm'] = dict(lado=(1.0, 1.0), xadrez=('PlasterMint', 'FloorTile'), chance=1.0, falta=0)
cor_piso['vinil_lab'] = cor_piso['vinil_dorm'] = 'FloorTile'
lidas = {}
camadas = {'malha': 'm', 'brilho': 'mg', 'cristal': 'mc', 'vidro': 'mv'}


def separa(partes, afasta=0.014):
    faces = [(p, i) for p in partes if p.campos[0] != 'solido' for i in range(len(p.tris))]
    if not faces: return
    T = np.array([p.pontos[p.tris[i]] for p, i in faces])
    cor = np.array([hash(p.cores[p.cor[p.tris[i, 0]]]) for p, i in faces])
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    n /= np.maximum(np.linalg.norm(n, axis=1), 1e-9)[:, None]
    for _ in range(12):
        lo, hi, empurra = T.min(1) - 0.012, T.max(1) + 0.012, set()
        for a in range(len(T)):
            if a in empurra: continue
            eixos = [q for q in range(3) if q != np.argmax(np.abs(n[a]))]
            for c in np.where(np.all((lo < hi[a]) & (hi > lo[a]), axis=1) & (n @ n[a] > 0.985) & (cor != cor[a]) & (np.arange(len(T)) > a))[0]:
                if c not in empurra and abs((T[c].mean(0) - T[a, 0]) @ n[a]) < 0.01 and cruzam(T[a][:, eixos], T[c][:, eixos]) > 0.002: empurra.add(int(c))
        if not empurra: break
        for c in empurra: T[c] += n[c] * afasta
    for p in partes: p.soltos = []
    for (p, _), t in zip(faces, T): p.soltos.append(t)


class Copia:
    def __init__(self, p): self.campos, self.pontos, self.tris, self.cores, self.cor = p.campos, p.pontos, p.tris, p.cores, p.cor


def modelo(nome):
    if nome not in lidas:
        lidas[nome] = [Copia(p) for p in le('DEADZONE/abismo_l_' + nome) if len(p.tris)]
        separa(lidas[nome])
    return lidas[nome]


def estampa(b, nome, x=0, y=0, z=0, yaw=0, s=1.0, pitch=0, solido=True):
    with b.frame(x, y, z, yaw, pitch, 0, s):
        for p in modelo(nome):
            if p.campos[0] == 'solido':
                if solido: b.casco([tuple(q) for q in p.pontos])
                continue
            k = getattr(b, camadas.get(p.campos[0], 'm'))
            for t, q in zip(p.tris, p.soltos): k.tri(*[tuple(v) for v in q], p.cores[p.cor[t[0]]])


def cano(k, a, c, r, cor, n=8): k.tube(a, c, r, None, n, cor)


@peca('elevador', 3.0, 0.3, 3.0, onde='parede', familia='nadir')
def elevador(b):
    k = b.m
    k.tijolo(-1.5, 0, 0, -1.1, 2.7, 0.3, 'SteelGrayDark', sem='t')
    k.tijolo(1.1, 0, 0, 1.5, 2.7, 0.3, 'SteelGrayDark', sem='t')
    k.tijolo(-1.5, 2.4, 0, 1.5, 3.0, 0.299, 'SteelGrayDark', sem='t')
    for s in (-1, 1):
        k.tijolo(min(s * 0.02, s * 1.1), 0, 0, max(s * 0.02, s * 1.1), 2.4, 0.12, 'MetalPlate', sem='t')
        for y in (0.35, 1.25): k.tijolo(min(s * 0.12, s * 0.98), y, 0.12, max(s * 0.12, s * 0.98), y + 0.75, 0.145, 'SteelGrayLight', sem='t')
    k.tijolo(-1.1, 0, 0.12, 1.1, 0.03, 0.3, 'Hazard', sem='t')
    k.tijolo(-0.55, 2.52, 0.299, 0.55, 2.88, 0.33, 'Black', sem='t')
    b.mg.tijolo(1.24, 1.2, 0.3, 1.34, 1.3, 0.32, 'Ember', sem='t')
    k.tijolo(1.19, 1.05, 0.3, 1.39, 1.18, 0.31, 'LabWhite', sem='t')
    escrita(b, 'ELEVADOR 1', 0, 2.7, 0.334, 0, 0.17, 'EyeWhite', 'm', 1.0)


@peca('sonda', 4.2, 4.2, 15.45, solido=[(-1.5, 0, -1.5, 1.5, 15.4, 1.5)], familia='nadir')
def sonda(b):
    k, alto = b.m, 15.4
    r = lambda y: 1.4 - 0.55 * y / alto
    cantos_ = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    pt = lambda i, y: (cantos_[i % 4][0] * r(y), y, cantos_[i % 4][1] * r(y))
    for i in range(4): cano(k, pt(i, 0), pt(i, alto), 0.09, 'Hazard', 6)
    n = 9
    for j in range(n + 1):
        y = alto * j / n
        for i in range(4):
            if j: cano(k, pt(i, y - 0.05), pt(i + 1, y - 0.05), 0.045, 'SteelGrayLight', 4)
            if j < n: cano(k, pt(i + j % 2, y), pt(i + 1 - j % 2, alto * (j + 1) / n - 0.05), 0.035, 'SteelGrayLight', 4)
    cano(k, (0, 0, 0), (0, alto, 0), 0.2, 'MetalPlateDark', 12)
    for y in (3.4, 5.9, 8.8, 11.6): cano(k, (0, y, 0), (0, y + 0.35, 0), 0.34, 'MetalDark', 12)
    b.mg.tube((0, 6.8, 0), (0, 7.1, 0), 0.24, None, 12, 'NadirRed')
    for i in range(4):
        x, z = cantos_[i]
        k.tijolo(x * 1.4 - 0.3, 0, z * 1.4 - 0.3, x * 1.4 + 0.3, 0.25, z * 1.4 + 0.3, 'Concrete', sem='b')


@peca('derrick', 4.4, 4.4, 13.0, solido=[(-1.6, 0, -1.6, 1.6, 13, 1.6)], familia='nadir')
def derrick(b):
    k, alto = b.k, 11.6
    r = lambda y: 2.0 - 1.35 * y / alto
    cantos_ = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    pt = lambda i, y: (cantos_[i % 4][0] * r(y), y, cantos_[i % 4][1] * r(y))
    n = 6
    for i in range(4): cano(k, pt(i, 0), pt(i, alto), 0.12, 'Hazard', 6)
    for j in range(1, n + 1):
        y = alto * j / n
        for i in range(4):
            cano(k, pt(i, y - 0.05), pt(i + 1, y - 0.05), 0.06, 'SteelGrayLight', 4)
            cano(k, pt(i, alto * (j - 1) / n), pt(i + 1, y - 0.05), 0.045, 'SteelGrayLight', 4)
    k.tijolo(-0.9, alto, -0.9, 0.9, alto + 0.3, 0.9, 'SteelGrayDark')
    cano(k, (0, 0, 0), (0, alto, 0), 0.2, 'MetalPlateDark', 10)
    b.g.blob((0, alto + 0.6, 0), 0.32, 'NadirRed', 1)


@peca('mesa_acordo', 4.2, 1.5, 0.82, tampos=((0.82, -2.1, 2.1, -0.75, 0.75),), familia='nadir')
def mesaAcordo(b):
    k = b.m
    k.tijolo(-2.1, 0.62, -0.75, 0.0, 0.82, 0.75, 'CastleStoneLight')
    k.tijolo(-1.85, 0, -0.5, -1.25, 0.62, 0.5, 'CastleStone', sem='c')
    k.tijolo(-0.75, 0, -0.42, -0.35, 0.62, 0.42, 'CastleStoneDark', sem='c')
    k.tijolo(0.0, 0.72, -0.75, 2.1, 0.82, 0.75, 'MetalPlate', sem='e')
    k.tijolo(0.0, 0.62, -0.69, 2.0, 0.72, 0.69, 'SteelGrayDark', sem='ec')
    for x in (0.5, 1.9):
        for z in (-0.6, 0.6): k.tijolo(x - 0.05, 0, z - 0.05, x + 0.05, 0.62, z + 0.05, 'SteelGrayDark', sem='c')


@peca('relevos_candeia', 5.2, 0.2, 1.7, onde='parede', solido=None, familia='nadir')
def relevos(b):
    k = b.m
    for i, x in enumerate((-1.8, 0, 1.8)):
        k.tijolo(x - 0.8, 0, 0, x + 0.8, 1.7, 0.1, 'CastleStone', sem='t')
        for q in ((x - 0.8, 0, x + 0.8, 0.12), (x - 0.8, 1.58, x + 0.8, 1.7), (x - 0.8, 0.12, x - 0.68, 1.58), (x + 0.68, 0.12, x + 0.8, 1.58)): k.tijolo(q[0], q[1], 0.1, q[2], q[3], 0.16, 'CastleStoneLight', sem='t')
    for s in (-1, 1): k.tijolo(-1.8 + s * 0.44 - 0.07, 0.24, 0.1, -1.8 + s * 0.44 + 0.07, 1.2, 0.19, 'CastleStoneLight', sem='t')
    k.tijolo(-2.35, 1.2, 0.1, -1.25, 1.34, 0.19, 'CastleStoneLight', sem='t')
    for j in range(5): k.tijolo(-2.1 + j * 0.15 - 0.03, 0.24, 0.1, -2.1 + j * 0.15 + 0.03, 1.2, 0.14, 'CastleStoneDark', sem='t')
    for y in (0.55, 0.9): k.tijolo(-2.17, y, 0.14, -1.43, y + 0.07, 0.165, 'CastleStoneDark', sem='t')
    m = 14
    for j in range(m):
        a = math.tau * j / m
        k.tijolo(math.sin(a) * 0.42 - 0.075, 0.85 + math.cos(a) * 0.42 - 0.075, 0.1, math.sin(a) * 0.42 + 0.075, 0.85 + math.cos(a) * 0.42 + 0.075, 0.17, 'CastleStoneLight', sem='t')
    k.tijolo(-0.07, 0.24, 0.1, 0.07, 0.36, 0.17, 'AgedGold', sem='t')
    k.tijolo(1.7, 0.3, 0.1, 1.9, 1.0, 0.18, 'CastleStoneLight', sem='t')
    k.pol([(1.68, 1.04, 0.15), (1.92, 1.04, 0.15), (1.8, 1.42, 0.15)], 'AgedGold')


@peca('cupula_vela', 0.6, 0.6, 0.95, onde='tampo', solido=None, familia='nadir')
def cupulaVela(b):
    b.m.tube((0, 0, 0), (0, 0.06, 0), 0.3, None, 14, 'BrassDark')
    b.m.tube((0, 0.06, 0), (0, 0.42, 0), 0.055, None, 10, 'PlasterCream')
    b.m.tube((0, 0.42, 0), (0, 0.46, 0), 0.008, None, 4, 'Black')
    b.mg.tube((0, 0.45, 0), (0, 0.6, 0), 0.028, 0.004, 6, 'TorchGlow')
    b.mv.tube((0, 0.06, 0), (0, 0.85, 0), 0.26, None, 14, 'Glass')
    b.m.tube((0, 0.85, 0), (0, 0.95, 0), 0.06, 0.03, 8, 'BrassDark')


@peca('tanque_lume', 4.2, 4.2, 5.6, solido=[(-1.9, 0, -1.9, 1.9, 5.4, 1.9)], familia='nadir')
def tanqueLume(b):
    k = b.k
    k.tube((0, 0, 0), (0, 0.4, 0), 2.1, None, 16, 'Concrete')
    k.tube((0, 0.4, 0), (0, 4.8, 0), 1.9, None, 16, 'LabWhite')
    k.tube((0, 4.8, 0), (0, 5.4, 0), 1.9, 0.6, 16, 'SteelGrayLight')
    k.tube((0, 5.4, 0), (0, 5.6, 0), 0.4, None, 10, 'SteelGrayDark')
    for y in (1.3, 4.3): k.tube((0, y, 0), (0, y + 0.16, 0), 1.95, None, 16, 'LabTeal')
    b.g.tijolo(-0.14, 1.6, 1.86, 0.14, 4.1, 1.95, 'LumeCyan', sem='t')
    placa_mer(b, 'LUME 3', 1.0, 2.6, 1.72, 32, 0.9, 0.4)


@peca('fila_cilindros', 2.0, 0.9, 1.45, familia='nadir')
def filaCilindros(b):
    for i in range(5):
        for j in range(2):
            x, z = -0.8 + i * 0.4, -0.22 + j * 0.44
            b.m.tube((x, 0, z), (x, 1.2, z), 0.17, None, 8, 'LabTeal')
            b.m.tube((x, 1.2, z), (x, 1.34, z), 0.17, 0.07, 8, 'LabTeal')
            b.m.tube((x, 1.34, z), (x, 1.45, z), 0.05, None, 6, 'MetalDark')
            b.mg.tube((x, 0.78, z), (x, 0.86, z), 0.175, None, 8, 'LumeCyan')
    for y in (0.5, 1.02): b.m.tijolo(-1.0, y, -0.45, 1.0, y + 0.06, -0.41, 'Hazard')


@peca('viga_mina', 4.4, 0.4, 5.0, solido=[(-2.2, 0, -0.18, -1.84, 5.0, 0.18), (1.84, 0, -0.18, 2.2, 5.0, 0.18)], familia='nadir')
def vigaMina(b, h=5.0):
    k = b.m
    for x in (-2.2, 1.84): k.tijolo(x, 0, -0.18, x + 0.36, h - 0.36, 0.18, 'WoodDark', sem='b')
    k.tijolo(-2.2, h - 0.36, -0.2, 2.2, h, 0.2, 'PlankDark')
    for s in (-1, 1): k.tube((s * 1.9, h - 1.3, 0), (s * 1.0, h - 0.34, 0), 0.1, None, 4, 'WoodDark')


@peca('tampa_poco', 4.4, 4.4, 0.6, familia='nadir')
def tampaPoco(b):
    for q in ((-2.2, -2.2, 2.2, -1.8), (-2.2, 1.8, 2.2, 2.2), (-2.2, -1.8, -1.8, 1.8), (1.8, -1.8, 2.2, 1.8)): b.k.tijolo(q[0], 0, q[1], q[2], 0.6, q[3], 'Concrete', sem='b')
    b.k.quad((-1.8, 0.1, -1.8), (-1.8, 0.1, 1.8), (1.8, 0.1, 1.8), (1.8, 0.1, -1.8), 'Black')
    b.g.quad((-1.1, 0.12, -1.1), (-1.1, 0.12, 1.1), (1.1, 0.12, 1.1), (1.1, 0.12, -1.1), 'NadirRedDark')
    for i in range(13): b.m.tijolo(-1.8, 0.5, -1.74 + i * 0.28, 1.8, 0.56, -1.66 + i * 0.28, 'Rust')
    for x in (-0.9, 0.9): b.m.tijolo(x - 0.05, 0.42, -1.8, x + 0.05, 0.5, 1.8, 'MetalDark')


@peca('torre_poco', 6.0, 6.0, 9.4, solido=[(x * 2.75 - 0.2, 0, z * 2.75 - 0.2, x * 2.75 + 0.2, 6, z * 2.75 + 0.2) for x in (-1, 1) for z in (-1, 1)], familia='nadir')
def torrePoco(b):
    k = b.k
    c = lambda x, z, y: (x * (2.75 - 1.75 * y / 8.0), y, z * (2.75 - 1.75 * y / 8.0))
    q = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    for i in range(4):
        cano(k, c(*q[i], 0), c(*q[i], 8), 0.14, 'Rust', 6)
        k.tijolo(q[i][0] * 2.75 - 0.25, 0, q[i][1] * 2.75 - 0.25, q[i][0] * 2.75 + 0.25, 0.3, q[i][1] * 2.75 + 0.25, 'Concrete', sem='b')
        for y in (3.0, 5.4, 7.8): cano(k, c(*q[i], y), c(*q[(i + 1) % 4], y), 0.07, 'SteelGrayLight', 4)
        for y0, y1 in ((3.0, 5.4), (5.4, 7.8)): cano(k, c(*q[i], y0), c(*q[(i + 1) % 4], y1), 0.05, 'SteelGrayLight', 4)
    for x in (-0.35, 0.35): k.tube((x - 0.07, 8.5, 0), (x + 0.07, 8.5, 0), 0.85, None, 18, 'MetalDark')
    cano(k, (-0.9, 8.5, 0), (0.9, 8.5, 0), 0.09, 'MetalLight', 8)
    for x in (-0.95, 0.95): k.tijolo(x - 0.12, 7.8, -0.4, x + 0.12, 8.6, 0.4, 'SteelGrayDark')
    cano(k, (0, 0.5, 0.8), (0, 8.4, 0.8), 0.025, 'MetalLight', 5)


@peca('cancela', 5.4, 0.5, 1.5, solido=[(-2.7, 0, -0.25, -2.2, 1.3, 0.25)], familia='nadir')
def cancela(b):
    b.m.tijolo(-2.7, 0, -0.25, -2.2, 1.2, 0.25, 'Hazard', sem='b')
    b.m.tijolo(-2.62, 1.2, -0.12, -2.28, 1.4, 0.12, 'SteelGrayDark', sem='b')
    b.mg.tijolo(-2.5, 1.4, -0.05, -2.4, 1.5, 0.05, 'Ember', sem='b')


@peca('letreiro_nadir', 7.4, 0.3, 1.2, onde='parede', solido=None, familia='nadir')
def letreiro(b):
    b.k.tijolo(-3.7, 0, 0, 3.7, 1.2, 0.14, 'SteelGrayDark', sem='t')
    b.k.tijolo(-3.6, 0.1, 0.14, 3.6, 1.1, 0.17, 'LabTeal', sem='t')
    b.k.tijolo(-3.6, 0.1, 0.17, 3.6, 0.18, 0.2, 'Hazard', sem='t')
    escrita(b, 'ESTAÇÃO NADIR', 0, 0.65, 0.18, 0, 0.56, 'LumeCyan', 'g', 6.6)


@peca('espinho_nadir', 2.6, 2.6, 2.9, solido=None, familia='nadir', variantes=2)
def espinhoNadir(b, i=0, s=1.0): estampa(b, ('espinho_b', 'espinho_a')[i], 0, 0, 0, 0, s * (1.0, 0.6)[i])


@peca('crosta_nadir', 4.6, 4.8, 0.4, solido=None, familia='nadir')
def crostaNadir(b, s=1.0): estampa(b, 'crosta', 0, 0, 0, 0, s)


@peca('estatua_cavaleiro', 1.5, 1.5, 3.1, familia='nadir')
def estatuaCavaleiro(b): desenha(b, 'estatua_guarda', 0, 0.35, 0) and b.m.tijolo(-0.75, 0, -0.75, 0.75, 0.35, 0.75, 'CastleStoneDark', sem='b')


def grade(o, c, pts, tipo='amarelo', sala=None):
    def faz():
        b = bloco(sala.bloco if sala else c.nome)
        with b.frame(c.x, c.y0, c.z, c.yaw): corrimao(b, pts, tipo)
    o.depois.append(faz)


def linha_piso(o, s, pts, cor, w=0.16):
    def faz():
        b = bloco(s.bloco)
        with b.frame(s.c.x, s.c.y0, s.c.z, s.c.yaw):
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                a, c = min(x0, x1) - w / 2, max(x0, x1) + w / 2
                d, e = min(z0, z1) - w / 2, max(z0, z1) + w / 2
                b.d.tijolo(a, s.y, d, c, s.y + 0.03, e, cor, sem='b')
    o.depois.append(faz)


def faixa(o, s, cor, y0=1.05, y1=1.25, lados='nslo'):
    def faz():
        b, c = bloco(s.bloco), s.c
        x0, x1, z0, z1 = s.caixa
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for lado in lados:
                eixo, sinal = lados_ret[lado]
                borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
                p0, p1 = (x0, x1) if eixo else (z0, z1)
                ponto = lambda u, d, y: (u, y, borda + sinal * d) if eixo else (borda + sinal * d, y, u)
                n = int((p1 - p0) / 0.1)
                cheio = [all(c.em(*ponto(p0 + (i + 0.5) * 0.1, 0.05, s.y + y)) > 0 and c.em(*ponto(p0 + (i + 0.5) * 0.1, -0.05, s.y + y)) <= 0 for y in (y0, y1)) for i in range(n)]
                perto = [q.lim for q in o.itens if q.sala is s and not q.raso and q.p.onde != 'teto' and q.y0 < s.y + y1 and q.y1 > s.y + y0]
                tampado = lambda u: any(a - 0.05 < p[0] < b_ + 0.05 and d - 0.05 < p[2] < e + 0.05 for p in (ponto(u, -0.12, 0),) for a, b_, d, e in perto)
                ok = [all(cheio[max(0, i - 3):i + 4]) and not tampado(p0 + (i + 0.5) * 0.1) for i in range(n)]
                i = 0
                while i < n:
                    if not ok[i]:
                        i += 1
                        continue
                    j = i
                    while j < n and ok[j]: j += 1
                    if j - i > 3:
                        u0, u1 = p0 + i * 0.1, p0 + j * 0.1
                        f = sorted((borda, borda - sinal * 0.03))
                        b.d.tijolo(*((u0, s.y + y0, f[0], u1, s.y + y1, f[1]) if eixo else (f[0], s.y + y0, u0, f[1], s.y + y1, u1)), cor)
                    i = j
    o.depois.append(faz)


def canos(o, s, lado, u0, u1, y=2.95, cores=('LabTeal', 'SteelGrayLight', 'JumpOrange')):
    x0, x1, z0, z1 = s.caixa
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
    ponto = lambda u, d, h: (u, s.y + h, borda - sinal * d) if eixo else (borda - sinal * d, s.y + h, u)

    def faz():
        b = bloco(s.bloco)
        with b.frame(s.c.x, s.c.y0, s.c.z, s.c.yaw):
            for i, cor in enumerate(cores): b.m.tube(ponto(u0, 0.16, y + i * 0.19), ponto(u1, 0.16, y + i * 0.19), 0.075, None, 8, cor)
            for i in range(max(2, round((u1 - u0) / 2.4)) + 1):
                u = u0 + 0.15 + (u1 - u0 - 0.3) * i / max(2, round((u1 - u0) / 2.4))
                a, c = ponto(u - 0.04, 0.0, y - 0.14), ponto(u + 0.04, 0.27, y + len(cores) * 0.19 - 0.05)
                b.m.tijolo(*[min(p, q) for p, q in zip(a, c)], *[max(p, q) for p, q in zip(a, c)], 'MetalDark')
    o.depois.append(faz)


def placa(o, s, lado, u, texto, cor='LabTeal', y=2.75, w=1.5, sub=None, dentro=0.05):
    x0, x1, z0, z1 = s.caixa
    eixo, sinal = lados_ret[lado]
    borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado] - sinal * dentro

    def faz():
        b = bloco(s.bloco)
        with b.frame(s.c.x, s.c.y0, s.c.z, s.c.yaw): placa_mer(b, texto, u if eixo else borda, s.y + y, borda if eixo else u, giros[lado] + 180, w, 0.36, cor, 'Black' if cor == 'Hazard' else 'EyeWhite', 'd', sub)
    o.depois.append(faz)


def marca_em(o, base, tipo, tag, u=0.0, v=0.0, yaw=0, a=0, tampo=0):
    y = base.p.tampos[tampo][0]
    c, s = math.cos(math.radians(base.yaw)), math.sin(math.radians(base.yaw))
    o.ponto(base.sala, tipo, tag, base.x + u * c + v * s, base.y + y + 0.01, base.z - u * s + v * c, base.yaw + yaw, a, corpo=base.corpo)


def lampadas(s, nx=1, nz=1, nome='luminaria_teto', dx=0.0, dz=0.0, **op):
    x0, x1, z0, z1 = s.caixa
    for i in range(nx):
        for j in range(nz): s.teto(nome, x0 + (x1 - x0) * (i + 0.5) / nx + dx, z0 + (z1 - z0) * (j + 0.5) / nz + dz, 0 if x1 - x0 >= z1 - z0 else 90, **op)


def corpo_morto(o, sala, x, z, yaw=0, y=None, qual='ossada'):
    c = sala.c if sala else None
    y = (sala.y if sala else o.terreno(x, z)) if y is None else y

    def faz():
        b = bloco(sala.bloco if sala else 'fora_mortos')
        with b.frame(*((c.x, c.y0, c.z, c.yaw) if c else (0, 0, 0, 0))): estampa(b, qual, x, y + 0.03, z, yaw, 1.0, 0, False)
    o.depois.append(faz)
    o.ponto(sala, 'corpo', 'deitado', x, y + 0.05, z, yaw)


def cristal(o, x, y, z, yaw=0, s=1.0, pitch=0, qual='espinho_a', luz_=0.0, nome='nadir', c=None):
    def faz():
        b = bloco(nome)
        with b.frame(*((c.x, c.y0, c.z, c.yaw) if c else (0, 0, 0, 0))): estampa(b, qual, x, y, z, yaw, s, pitch)
    o.depois.append(faz)
    if luz_: o.luzes.append((c, x, y + 1.6, z, 'NadirRed', luz_, 2.4))
