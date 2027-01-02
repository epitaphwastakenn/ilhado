import sys, math
import numpy as np
import MAFIA_pecas as T, CORPO_kit as K, CORPO_foto as F, CORPO_calcas as B
from PIL import Image

out = K.root + '/shots/'
paint = T.paint_of()
magenta = np.array([255, 0, 255.0])


def press(mesh):
    keep = []
    for t in mesh.tris:
        arm = sum(k for i in t for b, k in mesh.w[i].items() if b in (6, 7, 8, 9, 10, 11, 18, 19)) / 3 > 0.5
        if arm and (mesh.p[t][:, 1] > 0.86).all(): continue
        keep.append(t)
    return K.Mesh(mesh.p, mesh.n, mesh.uv, mesh.w, np.array(keep))


def hidden(mesh, arms=True):
    p = mesh.p[mesh.tris].mean(1)
    return ((p[:, 1] > 0.24) & (p[:, 1] < 1.3) & (np.abs(p[:, 0]) < 0.26)) | ((np.abs(p[:, 0]) >= 0.26) & (p[:, 1] > 0.84)) | (p[:, 1] < 0.24) & (np.abs(p[:, 0]) < 0.3)


def look(pieces, pose, yaw, pitch, center, span, table, size=520, xray=False):
    photo = F.Photo(size, size, yaw, pitch, center, span)
    F.scene(photo, table, pieces, pose, paint=paint, hide=hidden)
    if not xray: return photo.image()
    count = 0
    for mesh in pieces:
        p, n = F.posed(mesh, pose)
        photo.draw(p - photo.view[2] * 0.004, n, mesh.tris[:, ::-1], np.tile(magenta, (len(p), 1)))
    pic = photo.image()
    return pic


if __name__ == '__main__':
    kind = sys.argv[1]
    shirt, snug, low, bare, shoe, coat = T.camisa(False).mesh(), T.camisa(True).mesh(), B.build('calca_mafia', True)[0].mesh(), B.build('calca_mafia')[0].mesh(), T.two_tone(), T.sobretudo().mesh()
    print({k: (len(m.tris), len(m.p)) for k, m in dict(camisa=shirt, justa=snug, calca=bare, calcaBaixo=low, sapato=shoe, sobretudo=coat).items()})
    table = T.table(shirt=T.suit, pants=T.suit, vest=T.coat)
    worn, plain = [press(snug), low, shoe, coat], [shirt, low, shoe]
    if kind == 'folha': shots = [(worn, 'parado', 12, 6, 0.93, 2.0), (worn, 'parado', 190, 6, 0.93, 2.0), (plain, 'parado', 12, 6, 0.93, 2.0), (plain, 'parado', 60, 6, 0.93, 2.0), (worn, 'parado', 20, 5, 1.15, 0.7), (plain, 'parado', -20, 5, 1.12, 0.65), (worn, 'parado', 70, 5, 0.9, 1.2), ([bare, shoe], 'parado', 35, 25, 0.12, 0.55)]
    else: shots = [(worn, 'correndo', 40, 6, 0.9, 1.9), (worn, 'correndo', 215, 6, 0.9, 1.9), (worn, 'agachado', 40, 6, 0.7, 1.6), (worn, 'sentado', 45, 6, 0.75, 1.6), (worn, 'mirando', 30, 6, 0.95, 1.8), (worn, 'mirando', 150, 6, 0.95, 1.8), (plain, 'mirando', 30, 6, 0.95, 1.8), (plain, 'agachado', 120, 6, 0.7, 1.6)]
    F.sheet([look(p, pose, yaw, pitch, (0, y, 0), span, table, xray=kind.endswith('x')) for p, pose, yaw, pitch, y, span in shots], 4, out + 'mafia_' + kind + '.png')
