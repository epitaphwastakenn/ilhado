import os
import CORPO_kit as K, CORPO_calcas as B, MAFIA_pecas as T

group = K.groups.index
out = {}
for i, (name, make, cuff) in T.shirts.items():
    out[group('Shirt'), i], out[group('Shirt'), i + 64] = make(False).mesh(), make(True).mesh()
    right = cuff()
    out[group('ViewCuffRight'), i], out[group('ViewCuffLeft'), i] = right.mesh(55), K.Cloth().append(right, True).mesh(55)
for i, (name, make) in T.pants.items():
    out[group('Pants'), i], out[group('Pants'), i + 64] = B.build(name)[0].mesh(), B.build(name, True)[0].mesh()
    out[T.shoeGroup, i] = T.two_tone()
for i, (name, make, cuff) in T.vests.items():
    out[group('Vest'), i] = make().mesh()
    right = cuff()
    out[group('ViewCuffRight'), T.coatView], out[group('ViewCuffLeft'), T.coatView] = right.mesh(55), K.Cloth().append(right, True).mesh(55)
packed = {key: K.pack(mesh) for key, mesh in out.items()}
size = K.write_library(os.path.join(K.root, 'Assets/Ilhado/Modelos/CORPO/roupas_mafia.bytes'), b'', packed)
for key, (raw, tris) in packed.items(): print(key, len(raw), 'vert', len(tris) // 3, 'tri')
print('SAIU', size // 1024, 'KB')
