import math
import numpy as np
from PIL import Image, ImageDraw
import CORPO_kit as K

parents = [-1, 0, 1, 2, 3, 3, 2, 6, 7, 2, 9, 10, 1, 12, 13, 1, 15, 16, 2, 2, 1, 1, 8, 22, 8, 24, 8, 11, 27, 11, 29, 11, 14, 17]
local = [(0, 0, 0), (0, 0.8, 0), (0, 0.08, 0), (0, 0.52, 0), (0, 0.183, 0.228), (0, 0.3, -0.215), (-0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (-0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (-0.31, 0.405, 0), (0.31, 0.405, 0), (-0.12, 0, 0), (0.12, 0, 0), (-0.002, -0.0795, 0), (0.0106, -0.0418, 0), (-0.002, -0.0778, 0.0438), (0.0064, -0.0402, 0.0036), (0.003, -0.0285, 0.0455), (0.002, -0.0795, 0), (-0.0106, -0.0418, 0), (0.002, -0.0778, 0.0438), (-0.0064, -0.0402, 0.0036), (-0.003, -0.0285, 0.0455), (0, -0.07, 0.138), (0, -0.07, 0.138)]
library = {}


def turn(x=0, y=0, z=0):
    x, y, z = (math.radians(v) for v in (x, y, z))
    rx = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    ry = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    rz = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return ry @ rx @ rz


poses = {
    'parado': {6: (0, 0, -4), 9: (0, 0, 4), 7: (-12, 0, 0), 10: (-12, 0, 0)},
    'agachado': {'baixo': 0.33, 2: (18, 0, 0), 12: (-82, 0, -8), 15: (-40, 0, 8), 13: (95, 0, 0), 16: (100, 0, 0), 14: (-12, 0, 0), 17: (-40, 0, 0), 6: (-30, 0, -8), 9: (-30, 0, 8), 7: (-45, 0, 0), 10: (-45, 0, 0), 3: (-14, 0, 0)},
    'correndo': {2: (12, 0, 0), 12: (-55, 0, 0), 15: (32, 0, 0), 13: (60, 0, 0), 16: (55, 0, 0), 6: (45, 0, -8), 9: (-50, 0, 8), 7: (-80, 0, 0), 10: (-80, 0, 0)},
    'sentado': {'baixo': 0.4, 12: (-88, 0, -6), 15: (-88, 0, 6), 13: (70, 0, 0), 16: (70, 0, 0), 6: (-60, 0, -8), 9: (-60, 0, 8), 7: (-25, 0, 0), 10: (-25, 0, 0)},
    'mirando': {2: (4, 0, 0), 9: (-62, -12, 14), 10: (-68, 0, 0), 6: (-82, 36, -6), 7: (-22, 0, 0), 12: (-12, 0, -4), 15: (10, 0, 4)}
}


def matrices(pose):
    pose = dict(pose)
    drop = pose.pop('baixo', 0.0)
    helper = {18: 6, 19: 9, 20: 12, 21: 15}
    world, out = [], []
    rest = []
    for i, parent in enumerate(parents):
        angles = pose.get(i, (0, 0, 0))
        r = turn(*angles)
        if i in helper: r = turn(*(a * 0.5 for a in pose.get(helper[i], (0, 0, 0))))
        t = np.array(local[i], dtype=float)
        if i == 1: t = t - np.array([0, drop, 0])
        m = np.eye(4)
        m[:3, :3], m[:3, 3] = r, t
        world.append(m if parent < 0 else world[parent] @ m)
        base = np.array(local[i], dtype=float)
        rest.append(base if parent < 0 else rest[parent] + base)
        back = np.eye(4)
        back[:3, 3] = -rest[i]
        out.append(world[i] @ back)
    return np.array(out)


def posed(mesh, pose):
    if not pose: return mesh.p, mesh.n
    blend = np.einsum('vb,bij->vij', mesh.matrix(), matrices(poses[pose]))
    p = np.einsum('vij,vj->vi', blend[:, :3, :3], mesh.p) + blend[:, :3, 3]
    n = np.einsum('vij,vj->vi', blend[:, :3, :3], mesh.n)
    return p, n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-9)


def get(group, variant):
    if not library:
        _, pieces = K.read_library()
        library['pieces'] = pieces
    key = (K.groups.index(group), variant)
    if key not in library: library[key] = K.piece_mesh(library['pieces'][key])
    return library[key]


def colors_of(mesh, table, paint=None):
    u, v = mesh.uv[:, 0] * 1024, mesh.uv[:, 1] * 768
    cell = np.clip(((v - 384) // 8).astype(int), 0, 15) * 16 + np.clip(((u - 896) // 8).astype(int), 0, 15)
    inside = (u >= 896) & (v >= 384) & (v < 512)
    out = np.where(inside[:, None], table[cell], table[0])
    hair = (u >= 896) & (v >= 512) & (v < 640)
    band = np.clip((v - 512) // 32, 0, 3).astype(int)
    tones = np.array([0.66, 0.86, 1.0, 1.08])
    return np.where(hair[:, None], table[3] * tones[band][:, None], out), ~((u >= 896) & (v >= 384))


class Photo:
    def __init__(self, width, height, yaw=0, pitch=5, center=(0, 0.93, 0), span=2.0):
        self.w, self.h = width * 2, height * 2
        self.color = np.zeros((self.h, self.w, 3))
        self.color[:] = (52, 60, 72)
        self.depth = np.full((self.h, self.w), 1e9)
        self.scale = self.h / span
        self.center = np.array(center, dtype=float)
        a, b = math.radians(yaw), math.radians(pitch)
        back = np.array([math.sin(a) * math.cos(b), math.sin(b), math.cos(a) * math.cos(b)])
        right = -np.cross([0, 1, 0], back)
        right /= np.linalg.norm(right)
        up = np.cross(back, right)
        if up[1] < 0: up = -up
        self.view = np.array([right, up, back])

    def draw(self, p, n, tris, colors, paint=None, uv=None, mapped=None, hide=None):
        q = (p - self.center) @ self.view.T
        x = q[:, 0] * self.scale + self.w / 2
        y = self.h / 2 - q[:, 1] * self.scale
        z = -q[:, 2]
        m = n @ self.view.T
        for t, (a, b, c) in enumerate(tris):
            if hide is not None and hide[t]: continue
            ax, ay, bx, by, cx, cy = x[a], y[a], x[b], y[b], x[c], y[c]
            area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax)
            if area <= 1e-9: continue
            x0, x1 = max(0, int(min(ax, bx, cx))), min(self.w - 1, int(max(ax, bx, cx)) + 1)
            y0, y1 = max(0, int(min(ay, by, cy))), min(self.h - 1, int(max(ay, by, cy)) + 1)
            if x0 > x1 or y0 > y1: continue
            gx = np.arange(x0, x1 + 1) + 0.5
            gy = (np.arange(y0, y1 + 1) + 0.5)[:, None]
            w1 = ((gx - ax) * (cy - ay) - (gy - ay) * (cx - ax)) / area
            w2 = ((bx - ax) * (gy - ay) - (by - ay) * (gx - ax)) / area
            w0 = 1 - w1 - w2
            inside = (w0 >= -1e-6) & (w1 >= -1e-6) & (w2 >= -1e-6)
            if not inside.any(): continue
            deep = w0 * z[a] + w1 * z[b] + w2 * z[c]
            near = self.depth[y0:y1 + 1, x0:x1 + 1]
            inside &= deep < near
            if not inside.any(): continue
            w0, w1, w2 = w0[inside], w1[inside], w2[inside]
            normal = w0[:, None] * m[a] + w1[:, None] * m[b] + w2[:, None] * m[c]
            normal /= np.maximum(np.linalg.norm(normal, axis=1, keepdims=True), 1e-9)
            tone = np.tile(colors[a], (len(w0), 1))
            if paint is not None and mapped[a]:
                spot = w0[:, None] * uv[a] + w1[:, None] * uv[b] + w2[:, None] * uv[c]
                tone = paint(spot[:, 0] * 1024, spot[:, 1] * 768)
            key = np.clip(normal @ np.array([-0.42, 0.55, 0.72]), 0, None)
            fill = np.clip(normal @ np.array([0.8, 0.1, 0.55]), 0, None)
            rim = np.clip(normal @ np.array([0.3, 0.75, -0.6]), 0, None)
            light = 0.34 + 0.1 * normal[:, 1] + 0.62 * key + 0.16 * fill + 0.22 * rim
            near[inside] = deep[inside]
            self.color[y0:y1 + 1, x0:x1 + 1][inside] = np.clip(tone * light[:, None], 0, 255)

    def image(self):
        small = self.color.reshape(self.h // 2, 2, self.w // 2, 2, 3).mean((1, 3))
        return Image.fromarray(small.astype(np.uint8))


def body_paint(table, cover):
    def paint(u, v):
        out = np.tile(table[0], (len(u), 1))
        return out
    return paint


def scene(photo, table, pieces, pose=None, extras=(), paint=None, hide=None, head=True):
    base = [('Body', 0)]
    if head: base += [('Hair', 1), ('EyeRight', 0), ('EyeLeft', 0), ('Brows', 0), ('Nose', 0), ('Mouth', 0), ('Ears', 0)]
    for group, variant in base + list(extras):
        mesh = get(group, variant)
        p, n = posed(mesh, pose)
        colors, _ = colors_of(mesh, table)
        photo.draw(p, n, mesh.tris, colors, hide=hide(mesh) if hide and group == 'Body' else None)
    for mesh in pieces:
        p, n = posed(mesh, pose)
        colors, mapped = colors_of(mesh, table)
        photo.draw(p, n, mesh.tris, colors, paint, mesh.uv, mapped)
    return photo


def sheet(cells, columns, path, labels=None):
    w, h = cells[0].size
    rows = (len(cells) + columns - 1) // columns
    out = Image.new('RGB', (w * columns, h * rows))
    pen = ImageDraw.Draw(out)
    for i, cell in enumerate(cells):
        out.paste(cell, (i % columns * w, i // columns * h))
        if labels and i < len(labels) and labels[i]: pen.text((i % columns * w + 5, i // columns * h + 4), labels[i], fill=(255, 255, 255))
    out.save(path)
    print('FOTO', path, out.size)
