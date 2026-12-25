import os, struct, sys
import numpy as np
import CORPO_kit as K
import CORPO_camisas, CORPO_calcas, CORPO_coletes, CORPO_mangas

shirts = ['camiseta', 'jaqueta', 'moletom', 'blusa_combate', 'casaco_ladrao', 'camisa_xadrez', 'camisa_florida', 'regata', 'terno', 'macacao', 'casaco_inverno', 'poncho']
pants = ['calca_jeans', 'bermuda', 'calca_cargo', 'calca_combate', 'calca_larga', 'calca_social', 'calca_macacao', 'calca_moletom', 'kilt']
vests = ['colete_tatico', 'colete_policia', 'colete_pesado', 'bolsa_ladrao', 'colete_cacador', 'colete_salva_vidas']
under = 64
shoes = {'Sneaker': (0, {87, 84, 83}), 'Sandal': (1, {74, 82}), 'Boot': (2, {72, 73})}
feet = {0: ('Sneaker', {}), 1: ('Sandal', {}), 2: ('Boot', {}), 3: ('Boot', {72: 'polishedShoe', 73: 'combatDark'}), 4: ('Sneaker', {87: 'combatDark', 84: 'combatPlate', 83: 'polishedShoe'}), 5: ('Sneaker', {87: 'polishedShoe', 84: 'polishedSole', 83: 'polishedShoe'}), 6: ('Boot', {72: 'polishedSole', 73: 'polishedShoe'}), 7: ('Sneaker', {87: 'polishedShoe', 84: 'polishedShoe', 83: 'metalLight'})}


def garments():
    out = {}
    group = K.groups.index
    for i, name in enumerate(shirts):
        out[group('Shirt'), i] = CORPO_camisas.pieces[name](False).mesh()
        out[group('Shirt'), i + under] = CORPO_camisas.pieces[name](True).mesh()
        if name not in CORPO_mangas.pieces: continue
        right = CORPO_mangas.pieces[name]()
        out[group('ViewCuffRight'), i] = right.mesh(55)
        out[group('ViewCuffLeft'), i] = K.Cloth().append(right, True).mesh(55)
    for i, name in enumerate(pants):
        out[group('Pants'), i] = CORPO_calcas.build(name)[0].mesh()
        out[group('Pants'), i + under] = CORPO_calcas.build(name, True)[0].mesh()
    for i, name in enumerate(vests): out[group('Vest'), i] = CORPO_coletes.pieces[name]().mesh()
    return out


def shoe(pieces, kind):
    base, recolor = feet[kind]
    variant, wanted = shoes[base]
    raw, tris = pieces[K.groups.index('Pants'), variant]
    slot = np.rint((raw['uv'][:, 1] / 65535 * 768 - 388) / 8).astype(int) * 16 + np.rint((raw['uv'][:, 0] / 65535 * 1024 - 900) / 8).astype(int)
    tris = tris.reshape(-1, 3)
    low = raw['p'][:, 1] / 12000 < 0.26
    keep = np.isin(slot[tris], list(wanted)).all(1) & low[tris].all(1)
    used = np.unique(tris[keep])
    remap = np.full(len(raw), -1)
    remap[used] = np.arange(len(used))
    part = raw[used].copy()
    for a, b in recolor.items():
        u, v = K.palette_uv(K.slots[b])
        part['uv'][slot[used] == a] = (round(u * 65535), round(v * 65535))
    return part, remap[tris[keep]].reshape(-1)


def main():
    built = garments()
    packed = {key: K.pack(mesh) for key, mesh in built.items()}
    folder = os.path.join(K.root, 'Assets/Ilhado/Modelos/CORPO')
    os.makedirs(folder, exist_ok=True)
    size = K.write_library(os.path.join(folder, 'roupas.bytes'), b'', packed)
    print('ROUPAS', len(packed), 'pecas', size // 1024, 'KB')
    for key, (raw, tris) in packed.items():
        if key[1] < under: print(K.groups[key[0]], key[1], len(raw), 'vert', len(tris) // 3, 'tri')
    if '-prova' not in sys.argv: return
    header, pieces = K.read_library()
    trial = dict(pieces)
    for name in ('Shirt', 'Pants'):
        for i in range(3): pieces[K.groups.index(name), i + 128] = pieces[K.groups.index(name), i]
    trial.update({key: value for key, value in pieces.items() if key[1] >= 128})
    for key in list(trial):
        if key[1] < 128 and K.groups[key[0]] in ('Shirt', 'Vest', 'Pants', 'ViewCuffRight', 'ViewCuffLeft'): del trial[key]
    order = [0, 1, 2, 3, 4, 5, 6, 0, 7]
    for key, (raw, tris) in packed.items():
        if K.groups[key[0]] == 'Pants':
            part, extra = shoe(pieces, order[key[1] % under])
            trial[key] = (np.concatenate([raw, part]), np.concatenate([tris, (extra + len(raw)).astype('<u2')]))
        else: trial[key] = (raw, tris)
    size = K.write_library(os.path.join(K.root, 'Logs/ref/prova.bytes'), header, trial)
    print('PROVA', len(trial), size // 1024, 'KB')


main()
