import os, sys, struct
os.environ.setdefault('ILHADO_PARTS', os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Logs/CharacterParts.bytes'))
from TRAJE_foto import *
from PEITO_cores import palette, glowing

models = os.path.join(root, 'Assets/Ilhado/Modelos/COSM')


def peca(name):
    data = open(os.path.join(models, name + '.bytes'), 'rb').read()
    at = 12

    def text():
        nonlocal at
        size = struct.unpack_from('<i', data, at)[0]
        at += 4 + size
        return data[at - size:at].decode('utf8')
    text(), text()
    pivot = np.array(struct.unpack_from('<3f', data, at))
    count, total, colors, _ = struct.unpack_from('<iiii', data, at + 12)
    at += 28
    used = [text() for _ in range(colors)]
    rows = np.frombuffer(data, np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')]), count, at)
    tris = np.frombuffer(data, '<i4', total, at + count * 28).reshape(-1, 3).astype(int)
    return dict(p=rows['p'].astype(float) + pivot, n=rows['n'].astype(float), t=tris, c=np.array([palette[used[rows['c'][t[0]]]] for t in tris], float), g=np.array([used[rows['c'][t[0]]] in glowing for t in tris]), tag=name)


def presa(item, bone_name, forward=0.0):
    w = np.zeros((len(item['p']), bone_count))
    w[:, bone[bone_name]] = 1
    return dict(item, w=w, p=item['p'] + (0, 0, 0), rigid=forward)


def estampa(key, tint=None):
    m = library[key]
    colors = []
    for t in m['t']:
        s = slot_of(m['uv'][t].mean(0))
        c = tone(s) if not isinstance(s, str) else (120, 120, 120)
        colors.append(tint if tint is not None and not isinstance(s, str) and s < 64 else c)
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(colors, float), tag=key[0])


pintura = {'tronco': ((0.0, 0.93, 87), (0.93, 1.36, 192)), 'braco': ((0.02, 0.24, 192), (0.24, 0.6, 192)), 'perna': ((-0.3, 0.8, 87),)}
roupas = {'camiseta': (0, (96, 122, 152)), 'jaqueta': (1, (96, 122, 152)), 'moletom': (2, (120, 128, 96)), 'gola': (4, (112, 88, 74)), 'inverno': (10, (84, 96, 120)), 'poncho': (11, (150, 96, 70))}


def ergue(p, lift):
    across, ahead = p[:, 0] / 0.232, (p[:, 2] - 0.01) / 0.158
    away = unit(np.stack((across * np.abs(across) / 0.232, np.zeros(len(p)), ahead * np.abs(ahead) / 0.158), 1))
    crest = unit(np.array((0, 1.3, 0)) + away * 0.5)
    high = smooth(1.31, 1.36, p[:, 1]) * (1 - np.clip((np.abs(p[:, 2]) - 0.1) / 0.05, 0, 1))
    return p + unit(away * (1 - high)[:, None] + crest * high[:, None]) * lift


def gente(peito=None, roupa='camiseta', cabelo=1, colete=None, alca=None, costas=None, cintura=None, barba=None, avanco=0.0):
    shirt, tint = roupas[roupa]
    out = person(pintura, cabelo, [('Beard', barba)] if barba else ())
    out.append(estampa(('Shirt', shirt), tint))
    out.append(estampa(('Pants', 0), (72, 76, 90)))
    if colete is not None: out.append(estampa(('Vest', colete), (92, 98, 72)))
    if alca is not None: out.append(estampa(('Straps', alca), (52, 50, 52)))
    if costas: out.append(presa(peca('costas_%02d' % costas), 'Torso'))
    if cintura: out.append(presa(peca('cintura_%02d' % cintura), 'Hips'))
    if peito:
        item = presa(peca('peito_%02d' % peito), 'Torso')
        if avanco: item = dict(item, p=ergue(item['p'], avanco))
        out.append(item)
    return out


def baixo(items, pitch=30, share=6):
    p = make_pose('parado')
    p.rot[bone['Torso']] = euler(share)
    p.rot[bone['Head']] = euler(pitch - share)
    m = p.settle().matrices()
    out = []
    for item in items:
        q, n = skinned(item['p'], item['n'], item['w'], m)
        out.append(dict(item, p=q, n=n))
    return out


def bote(items, pose='parado', kind=0): return baixo(items) if pose == 'baixo' else place(items, pose, kind)


def vista(items, yaw=0, pitch=6, span=1.05, center=(0, 1.2, 0), size=(400, 440)): return items, dict(yaw=yaw, pitch=pitch, span=span, center=center, size=size)


def opcoes():
    return dict(a.split('=', 1) for a in sys.argv[1:] if '=' in a)


def main():
    o = opcoes()
    which = [int(x) for x in o.get('so', '1,2,3,4,5,6,7,8,9,10,11,12').split(',')]
    mode, suffix = o.get('modo', 'folha'), o.get('nome', '')
    folder = os.path.join(root, 'shots/m')
    jobs, columns, labels = [], 4, None
    if mode == 'folha':
        columns = 5
        for k in which:
            nu, com = bote(gente(k)), bote(gente(k, 'jaqueta', alca=1, cabelo=3))
            jobs += [vista(nu, 0), vista(nu, 35, 9), vista(nu, 90), vista(nu, 180, 9), vista(com, 20)]
    if mode == 'perto':
        columns = 3
        for k in which:
            nu = bote(gente(k))
            jobs += [vista(nu, 0, 4, 0.56, (0, 1.2, 0.1), tuple(int(v) for v in o.get("tam", "520,480").split(","))), vista(nu, 38, 14, 0.56, (0, 1.2, 0.1), tuple(int(v) for v in o.get("tam", "520,480").split(","))), vista(nu, -60, 10, 0.6, (0, 1.2, 0.1), tuple(int(v) for v in o.get("tam", "520,480").split(",")))]
    if mode == 'poses':
        columns = 7
        for k in which:
            todo = gente(k)
            jobs += [vista(bote(todo, 'correndo'), 40, 6, 1.9, (0, 0.95, 0), (340, 420)), vista(bote(todo, 'agachado'), 25, 8, 1.4, (0, 0.8, 0), (340, 420)), vista(bote(todo, 'deitado'), 40, 16, 1.5, (0, 0.25, 0.2), (340, 420)), vista(bote(todo, 'mirando'), 5, 5, 1.05, (0, 1.2, 0.1), (340, 420)), vista(bote(todo, 'mirando'), -50, 8, 1.05, (0, 1.2, 0.1), (340, 420)), vista(bote(todo, 'baixo'), 20, 2, 1.0, (0, 1.25, 0.1), (340, 420)), vista(bote(todo, 'baixo'), 90, 2, 0.8, (0, 1.3, 0.1), (340, 420))]
    if mode == 'corpos':
        columns = 7
        for k in which: jobs += [vista(bote(gente(k), 'parado', b), 25, 8, 1.1, (0, 1.15, 0), (300, 360)) for b in range(7)]
    if mode == 'roupas':
        columns = 7
        for k in which: jobs += [vista(bote(gente(k, 'jaqueta', 16, avanco=0.012)), 25, 8), vista(bote(gente(k, 'moletom', 41, avanco=0.01)), 25, 8), vista(bote(gente(k, 'gola', 1, barba=14, avanco=0.017)), 25, 8), vista(bote(gente(k, 'jaqueta', 5, colete=0, avanco=0.045)), 25, 8), vista(bote(gente(k, 'poncho', 5, avanco=0.05)), 25, 8), vista(bote(gente(k, 'inverno', 36, avanco=0.032)), 25, 8), vista(bote(gente(k, 'inverno', 5, avanco=0.032)), 90, 6)]
    if mode == 'juntos':
        columns = 6
        backs, waists = (1, 3, 5, 8, 9, 10), (2, 5, 4, 9, 10, 7)
        for i, k in enumerate(which): jobs += [vista(bote(gente(k, 'jaqueta', 1 + (i + j) % 5, costas=backs[(i + j * 2) % 6], cintura=waists[(i + j * 2) % 6])), y, 7, 1.75, (0, 1.02, 0), (330, 440)) for j, y in ((0, 0), (0, 40), (0, 200), (1, 0), (1, -40), (1, 160))]
    if mode == 'longe':
        columns = 12
        jobs = [vista(bote(gente(k, 'jaqueta' if k % 2 else 'camiseta', 1 + k % 5)), 12, 4, 2.0, (0, 0.95, 0), (150, 200)) for k in which]
    if mode == 'vitrine':
        columns = 4
        tons = ('camiseta', 'moletom', 'gola', 'jaqueta')
        jobs = [vista(bote(gente(k, tons[i % 4], (1, 3, 5, 9, 12, 2, 7, 14, 4, 11, 8, 13)[i % 12])), 18 if i % 2 else -18, 6, 0.95, (0, 1.24, 0.05), (460, 460)) for i, k in enumerate(which)]
    sheet(os.path.join(folder, mode + suffix + '.png'), shoot_all(jobs, int(o.get('nucleos', 4))), columns, labels)


if __name__ == '__main__': main()
