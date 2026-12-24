import bpy, math, os, random, struct, sys
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from collections import Counter, defaultdict

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
slim = (0.29, 1.74, 0.42)
wide = (0.6, 1.85, 0.45)


class Part:
    pass


def load(name):
    data = open(os.path.join(root, 'Assets/Ilhado/Modelos', name + '.bytes'), 'rb').read()
    at = [4]

    def take(fmt):
        out = struct.unpack_from('<' + fmt, data, at[0])
        at[0] += struct.calcsize('<' + fmt)
        return out

    def text():
        n = take('i')[0]
        out = data[at[0]:at[0] + n].decode('utf8')
        at[0] += n
        return out
    _, count = take('ii')
    parts = []
    for _ in range(count):
        p = Part()
        p.name, p.parent = text(), text()
        p.pivot = Vector(take('3f'))
        verts, tris, colors, bones = take('iiii')
        p.colors = [text() for _ in range(colors)]
        for _ in range(bones): text()
        raw = struct.iter_unpack('<6fi', data[at[0]:at[0] + verts * 28])
        p.points, p.paint = [], []
        for v in raw:
            p.points.append(Vector(v[:3]) + p.pivot)
            p.paint.append(v[6])
        at[0] += verts * 28
        flat = struct.unpack_from('<%di' % tris, data, at[0])
        at[0] += tris * 4
        if bones: at[0] += verts * 32
        p.tris = [(flat[i], flat[i + 2], flat[i + 1]) for i in range(0, tris, 3)]
        p.fields = p.name.split(';')
        parts.append(p)
    return parts


def ground_mesh(ground, reach, step=2.5, turn=0.0, shift=(0.0, 0.0)):
    n = int(reach / step) + 1
    points, tris = [], []
    index = {}
    c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn))
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            index[i, j] = len(points)
            u, v = i * step + shift[0], j * step + shift[1]
            x, z = u * c + v * s, -u * s + v * c
            points.append(Vector((x, ground(x, z), z)))
    for i in range(-n, n):
        for j in range(-n, n):
            a, b, c, d = index[i, j], index[i + 1, j], index[i + 1, j + 1], index[i, j + 1]
            tris += [(a, c, b), (a, d, c)]
    return points, tris


class World:
    def __init__(self, name, ground, reach, turn=0.0, shift=(0.0, 0.0)):
        self.name, self.reach, self.ground = name, reach, ground
        self.parts = load(name)
        self.spots = defaultdict(list)
        solid_points, solid_tris, view_points, view_tris, owners = [], [], [], [], []
        shells = {p.fields[1] for p in self.parts if p.fields[0] == 'casca'}

        def add(points, tris, all_points, all_tris):
            base = len(all_points)
            all_points += points
            all_tris += [tuple(base + i for i in t) for t in tris]
        gp, gt = ground_mesh(ground, reach + 14, 2.5, turn, shift)
        add(gp, gt, solid_points, solid_tris)
        add(gp, gt, view_points, view_tris)
        owners += [('chao', '')] * len(gt)
        self.hulls = 0
        for p in self.parts:
            kind = p.fields[0]
            if not p.tris:
                if len(p.fields) >= 7: self.spots[kind].append((p.fields[1], p.pivot, float(p.fields[2]), tuple(float(v) for v in p.fields[3:6])))
                continue
            if kind == 'solido':
                add(p.points, p.tris, solid_points, solid_tris)
                self.hulls += 1
                continue
            add(p.points, p.tris, view_points, view_tris)
            owners += [(kind + ' ' + p.fields[1], p.colors[p.paint[t[0]]]) for t in p.tris]
            if p.fields[1] in shells and kind in ('terra', 'malha', 'rocha'): add(p.points, p.tris, solid_points, solid_tris)
        self.solid = BVHTree.FromPolygons(solid_points, solid_tris)
        self.view = BVHTree.FromPolygons(view_points, view_tris)
        self.view_points, self.view_tris, self.owners = view_points, view_tris, owners
        self.normals = []
        for t in view_tris:
            a, b, c = (view_points[i] for i in t)
            self.normals.append((b - a).cross(c - a))

    def fits(self, x, y, z, body):
        radius, height, climb = body
        for h in (climb + radius * 0.75, (climb + height) * 0.5 + 0.1, height - radius * 0.8):
            if self.solid.find_nearest(Vector((x, y + h, z)), radius * 0.97)[0] is not None: return False
        if radius >= 0.6:
            for i in range(8):
                dx, dz = math.cos(i * math.tau / 8), math.sin(i * math.tau / 8)
                u, step, last = y, (radius + 0.12) / 3, 0.0
                for n in range(3):
                    if self.solid.ray_cast(Vector((x + dx * last, u + climb, z + dz * last)), Vector((dx, 0, dz)), step)[0] is not None: return False
                    last += step
                    f = self.floor(x + dx * last, z + dz * last, u, climb, 3)
                    if f is not None: u = f
        return True

    def floor(self, x, z, y, up, down):
        hit = self.solid.ray_cast(Vector((x, y + up, z)), Vector((0, -1, 0)), up + down)
        if hit[0] is None: return None
        n = hit[1]
        if abs(n.y) < 0.62 and n.length > 0: return None
        return hit[0].y

    def flood(self, starts, body, s=0.35):
        seen = {}
        queue = []

        def key(i, j, y): return (i, j, round(y / 0.5))
        for sx, sz in starts:
            i, j = round(sx / s), round(sz / s)
            y = self.floor(i * s, j * s, 60, 0, 90)
            if y is None or not self.fits(i * s, y, j * s, body): continue
            seen[key(i, j, y)] = (i * s, y, j * s)
            queue.append((i, j, y))
        limit = (self.reach + 6) ** 2
        bad = set()
        while queue:
            nxt = []
            for i, j, y in queue:
                for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    a, b = i + di, j + dj
                    x, z = a * s, b * s
                    if x * x + z * z > limit: continue
                    q = round(y / 0.5)
                    if (a, b, q) in seen: continue
                    mark = (a, b, round(y / 0.12))
                    if mark in bad: continue
                    f = self.floor(x, z, y, body[2] + 0.02, body[2] + 0.08)
                    if f is None or not self.fits(x, f, z, body):
                        bad.add(mark)
                        continue
                    k = key(a, b, f)
                    if k in seen: continue
                    seen[k] = (x, f, z)
                    nxt.append((a, b, f))
            queue = nxt
        return seen

    def near(self, cells, p, reach=1.5, tall=1.1):
        best = 1e9
        for x, y, z in cells:
            if abs(y - p.y) > tall: continue
            d = math.hypot(x - p.x, z - p.z)
            if d < best: best = d
        return best

    def reach_report(self, starts):
        lines = []
        cells = list(self.flood(starts, slim).values())
        big = list(self.flood(starts, wide).values())
        self.cells = cells
        lines.append('ANDAVEL %d pontos, colosso %d, solidos %d' % (len(cells), len(big), self.hulls))
        for kind in ('caixa', 'sala', 'toca', 'covil', 'vista'):
            for tag, p, yaw, size in self.spots[kind]:
                if kind == 'vista': continue
                body = big if kind == 'covil' else cells
                d = self.near(body, p, tall=1.3)
                limit = 1.35 if kind == 'caixa' else 1.6 if kind == 'covil' else 2.4
                if d > limit: lines.append('INALCANCAVEL %s %s em (%.1f %.1f %.1f): falta %.1f m' % (kind, tag, p.x, p.y, p.z, d))
                if kind == 'caixa':
                    y = self.floor(p.x, p.z, p.y, 0.5, 6)
                    if y is None or abs(y - p.y) > 0.12: lines.append('CAIXA FORA DO CHAO %s em (%.1f %.1f %.1f): %.2f' % (tag, p.x, p.y, p.z, 99 if y is None else p.y - y))
        return lines

    def backs(self, count=1500, rays=120, seed=5, extra=()):
        rng = random.Random(seed)
        eyes = [Vector((x, y + 1.6, z)) for x, y, z in (rng.sample(self.cells, min(count, len(self.cells))) if self.cells else [])]
        for _ in range(count // 4):
            a, d = rng.random() * math.tau, self.reach * rng.uniform(0.2, 1.1)
            x, z = math.cos(a) * d, math.sin(a) * d
            eye = Vector((x, max(0.0, self.ground(x, z)) + rng.uniform(4, 26), z))
            cima = self.view.ray_cast(eye, Vector((0, 1, 0)), 45)
            if cima[0] is None or self.normals[cima[2]].y <= 0: eyes.append(eye)
        clusters = defaultdict(lambda: [0, set(), Vector()])
        total = 0
        for n_eye, eye in enumerate(eyes):
            for _ in range(rays):
                d = Vector((rng.gauss(0, 1), rng.gauss(0, 0.55), rng.gauss(0, 1))).normalized()
                hit = self.view.ray_cast(eye, d, 45)
                if hit[0] is None: continue
                total += 1
                if self.normals[hit[2]].dot(d) <= 0: continue
                owner = self.owners[hit[2]]
                p = hit[0]
                if any(self.normals[n[2]].dot(d) < 0 for n in self.view.find_nearest_range(p, 0.006)): continue
                key = (owner, round(p.x / 2.5), round(p.y / 2.5), round(p.z / 2.5))
                c = clusters[key]
                c[0] += 1
                c[1].add(n_eye)
                c[2] += p
        lines = ['COSTAS %d raios, %d errados' % (total, sum(c[0] for c in clusters.values()))]
        for key, c in sorted(clusters.items(), key=lambda q: -q[1][0])[:40]:
            if c[0] < 3 or len(c[1]) < 3: continue
            p = c[2] / c[0]
            lines.append('COSTA %s %s em (%.1f %.1f %.1f) x%d' % (key[0][0], key[0][1], p.x, p.y, p.z, c[0]))
        return lines

    def floating(self, gap=0.045):
        parent = {}

        def find(a):
            while parent[a] != a:
                parent[a] = parent[parent[a]]
                a = parent[a]
            return a

        def join(a, b):
            a, b = find(a), find(b)
            if a != b: parent[a] = b
        weld = {}
        ids = []
        for p in self.view_points:
            k = (round(p.x * 500), round(p.y * 500), round(p.z * 500))
            ids.append(weld.setdefault(k, len(weld)))
        for i in range(len(weld)): parent[i] = i
        ground_count = next((i for i, o in enumerate(self.owners) if o[0] != 'chao'), len(self.owners))
        first_ground = ids[self.view_tris[0][0]]
        for n, t in enumerate(self.view_tris):
            join(ids[t[0]], ids[t[1]])
            join(ids[t[0]], ids[t[2]])
            if n < ground_count: join(ids[t[0]], first_ground)
        groups = defaultdict(list)
        for n, t in enumerate(self.view_tris): groups[find(ids[t[0]])].append(n)
        home = find(first_ground)
        touching = {home}
        points = self.view_points
        tree = self.view
        links = defaultdict(set)
        for g, faces in groups.items():
            if g == home: continue
            step = max(1, len(faces) // 60)
            for n in faces[::step]:
                a, b, c = (points[i] for i in self.view_tris[n])
                for q in (a, b, c, (a + b) / 2, (b + c) / 2, (a + c) / 2, (a + b + c) / 3):
                    for hit in tree.find_nearest_range(q, gap):
                        o = find(ids[self.view_tris[hit[2]][0]])
                        if o != g:
                            links[g].add(o)
                            links[o].add(g)
            low = min((points[i] for n in faces for i in self.view_tris[n]), key=lambda v: v.y)
            if low.y < self.ground(low.x, low.z) + 0.03:
                links[g].add(home)
                links[home].add(g)
        for a, b in tree.overlap(tree):
            if a >= b: continue
            u, v = find(ids[self.view_tris[a][0]]), find(ids[self.view_tris[b][0]])
            if u == v: continue
            links[u].add(v)
            links[v].add(u)
        parity = Vector((0.31, 0.9, 0.17)).normalized()
        stack = [home]
        while stack:
            g = stack.pop()
            for o in links[g]:
                if o not in touching:
                    touching.add(o)
                    stack.append(o)
        for g in [g for g in groups if g not in touching]:
            for n in groups[g]:
                a, b, c = (points[i] for i in self.view_tris[n])
                for p, q in ((a, b), (b, c), (c, a)):
                    m = min(40, int((q - p).length / 0.05) + 1)
                    for t in range(m):
                        for hit in tree.find_nearest_range(p.lerp(q, t / m), 0.02):
                            o = find(ids[self.view_tris[hit[2]][0]])
                            if o != g:
                                links[g].add(o)
                                links[o].add(g)
        stack = list(touching)
        while stack:
            g = stack.pop()
            for o in links[g]:
                if o not in touching:
                    touching.add(o)
                    stack.append(o)
        lines = []
        lost = []
        for g, faces in groups.items():
            if g in touching: continue
            vs = [points[i] for n in faces for i in self.view_tris[n]]
            low = Vector((min(v.x for v in vs), min(v.y for v in vs), min(v.z for v in vs)))
            high = Vector((max(v.x for v in vs), max(v.y for v in vs), max(v.z for v in vs)))
            mid = (low + high) / 2
            hits = 0
            q = mid.copy()
            for _ in range(24):
                hit = tree.ray_cast(q, parity, 80)
                if hit[0] is None: break
                if find(ids[self.view_tris[hit[2]][0]]) != g: hits += 1 if self.normals[hit[2]].dot(parity) > 0 else -1
                q = hit[0] + parity * 0.002
            if hits > 0: continue
            near = 9.0
            for n in faces[::max(1, len(faces) // 40)]:
                for q in [points[i] for i in self.view_tris[n]] + [sum((points[i] for i in self.view_tris[n]), Vector()) / 3]:
                    for hit in tree.find_nearest_range(q, 0.35):
                        if find(ids[self.view_tris[hit[2]][0]]) != g: near = min(near, hit[3])
            if near < 0.012 + 0.09 * min(1.0, 0.45 / max(0.05, (high - low).length)) and (high - low).length < 1.4: continue
            lost.append(((high - low).length, self.owners[faces[0]], mid, high - low, near))
        lost.sort(key=lambda q: -q[0])
        lines.append('SOLTAS %d pecas' % len(lost))
        for size, owner, mid, box, above in lost[:40]: lines.append('SOLTA %s %s em (%.1f %.1f %.1f) tamanho %.2f x %.2f x %.2f vao %.2f' % (owner[0], owner[1], mid.x, mid.y, mid.z, box.x, box.y, box.z, above))
        return lines


def relevo(name):
    pits = []
    for p in load(name):
        if p.fields[0] == 'cova': pits.append((p.pivot.x, p.pivot.z, float(p.fields[3]), float(p.fields[5]), p.pivot.y, float(p.fields[2]), float(p.fields[4])))

    def ground(x, z):
        y = 0.0
        for cx, cz, hx, hz, d, yaw, f in pits:
            a = math.radians(yaw)
            dx, dz = x - cx, z - cz
            u, w = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
            t = min(1.0, math.hypot(max(0.0, abs(u) - hx), max(0.0, abs(w) - hz)) / max(0.1, f))
            y = min(y, d * (1 - t * t * (3 - 2 * t)))
        return y
    return ground


def distrito(name, reach=24):
    ground = relevo(name)
    lines = []
    kinds = Counter(p.fields[0] for p in load(name))
    for n, (turn, shift) in enumerate(((0, (0, 0)), (27, (1.2, 0.7)), (45, (0.4, 1.9)))):
        w = World(name, ground, reach, turn, shift)
        starts = [(0, reach - 1), (1, reach - 1), (-1, reach - 1), (0, reach + 1)]
        lines += [('(%d) ' % turn if n else '') + q for q in w.reach_report(starts)]
        chao = BVHTree.FromPolygons(*ground_mesh(ground, reach + 14, 2.5, turn, shift))
        for tag, p, yaw, size in w.spots['sala']:
            a = math.radians(yaw)
            worst = 0.0
            for i in range(9):
                for j in range(9):
                    u, q = (i / 8 - 0.5) * (size[0] + 0.5), (j / 8 - 0.5) * (size[2] + 0.5)
                    hit = chao.ray_cast(p + Vector((u * math.cos(a) + q * math.sin(a), 2.4, -u * math.sin(a) + q * math.cos(a))), Vector((0, -1, 0)), 2.39)
                    if hit[0] is not None: worst = max(worst, hit[0].y - p.y)
            if worst > 0.0: lines.append('(%d) TERRA DENTRO DA SALA %s em (%.1f %.1f %.1f): %.2f' % (turn, tag, p.x, p.y, p.z, worst))
        if n == 0:
            lines += w.backs(700, 110) + w.floating()
            lines.append('TRIANGULOS %d' % sum(len(p.tris) for p in w.parts if p.fields[0] != 'solido'))
    lines.append('CONTEUDO ' + ', '.join('%s %d' % (k, kinds[k]) for k in ('caixa', 'sala', 'toca', 'covil', 'luz', 'mesa')))
    return lines


if __name__ == '__main__':
    args = sys.argv[sys.argv.index('--') + 1:]
    import DEADZONE_base as base
    for name in [a for a in args if '_' in a]:
        print('== ' + name)
        for line in distrito('DEADZONE/' + name): print(line)
    args = [a for a in args if '_' not in a]
    for theme in args:
        base.theme[0] = theme
        w = World('DEADZONE/' + theme, base.ground, 62)
        print('== ' + theme)
        for line in w.reach_report([(0, 61), (2, 60), (-2, 60)]) + w.backs() + w.floating(): print(line)
