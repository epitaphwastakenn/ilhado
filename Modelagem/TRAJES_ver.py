import sys
import numpy as np
import TRAJES_pecas as T, CORPO_kit as K, CORPO_foto as F, CORPO_calcas as B
from PIL import Image

sets = {'arcanista': (T.manto, 'calca_arcanista', T.cinto, dict(shirt=T.night, pants=T.night, vest=T.leather)), 'artilheiro': (T.camisa, 'calca_artilheiro', T.cartucheira, dict(shirt=T.burnt, pants=T.gray, vest=T.leather))}


def hide(mesh):
    p = mesh.p[mesh.tris].mean(1)
    return ((p[:, 1] > 0.24) & (p[:, 1] < 1.3) & (np.abs(p[:, 0]) < 0.26)) | ((np.abs(p[:, 0]) >= 0.26) & (p[:, 1] > 0.6))


out = 'v8/TRAJES/shots/blender/'
for name in sys.argv[1].split(','):
    top, low, vest, tints = sets[name]
    table = T.table(**tints)
    worn = [top(True).mesh(), B.build(low, True)[0].mesh(), vest().mesh()]
    bare = [top(False).mesh(), B.build(low, True)[0].mesh()]
    only = [B.build(low)[0].mesh()]
    print(name, [len(m.tris) for m in worn + bare[:1]], [len(m.p) for m in worn])
    cells = []
    for pieces, pose, yaw, high, span in ((worn, 'parado', 15, 1.1, 0.72), (worn, 'parado', 195, 1.05, 0.8), (worn, 'mirando', 60, 1.1, 0.8), (bare, 'parado', -30, 1.1, 0.72), (worn, 'parado', -40, 0.92, 0.5), (worn, 'parado', 20, 0.9, 0.5), (bare, 'parado', 165, 0.85, 1.0), (worn, 'agachado', 50, 0.5, 1.1)):
        photo = F.Photo(500, 500, yaw, 6, (0, high, 0), span)
        F.scene(photo, table, pieces, pose, hide=hide)
        cells.append(photo.image())
    F.sheet(cells, 4, out + name + '.png')
