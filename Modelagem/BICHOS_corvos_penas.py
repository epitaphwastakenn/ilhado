from BICHOS_kit import *


def pluma(pile, base, tip, wide, tone, bone, up=(0, 1, 0), thickness=0.005, blunt=0.35, torn=0):
    base, tip = vec(*base), vec(*tip)
    ahead = tip - base
    size = np.linalg.norm(ahead)
    ahead = ahead / size
    side = unit(np.cross(vec(*up), ahead))
    top = np.cross(ahead, side)
    w, h = wide / 2, thickness
    rim = [(-w * 0.5, 0.0), (w * 0.5, 0.0), (w, size * 0.5), (w * blunt, size), (-w * blunt, size * 0.96), (-w, size * 0.45)]
    if torn: rim = [(-w * 0.5, 0.0), (w * 0.5, 0.0), (w, size * 0.42), (w * 0.1, size * 0.5), (w * 0.4, size * 0.88), (-w, size * 0.62)]
    at = lambda x, y, z: base + side * x + ahead * y + top * z
    points = [at(x, y, 0.0) for x, y in rim] + [at(0, size * 0.45, h), at(0, size * 0.45, -h * 0.4)]
    faces = []
    for i in range(6):
        n = (i + 1) % 6
        faces += [(6, i, n), (7, n, i)]
    if np.cross(points[1] - points[0], points[6] - points[0]) @ top < 0: faces = [q[::-1] for q in faces]
    return pile.raw(points, faces, tone, bone)
