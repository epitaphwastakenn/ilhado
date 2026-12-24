import io, math, os, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
target = os.path.join(root, 'Assets/Ilhado/Modelos/JOGADOR/mascara_trincas.bytes')
width, height, fine = 1280, 720, 2
rng = random.Random(23)
strokes = []


def run(x, y, angle, length, first, last, wide, bend=0.085, forks=0.4, depth=0):
    steps = max(3, int(length / 0.04))
    lean = rng.uniform(-0.06, 0.06)
    for i in range(steps):
        share = i / steps
        angle += lean + rng.uniform(-bend, bend) * (4.2 if rng.random() < 0.14 else 0.7)
        reach = length / steps * rng.uniform(0.6, 1.4)
        nx, ny = x + math.cos(angle) * reach, y + math.sin(angle) * reach
        order = first + (last - first) * share
        thick = wide * (1 - 0.82 * share)
        strokes.append((x, y, nx, ny, thick, order))
        x, y = nx, ny
        if depth < 2 and rng.random() < forks * 0.42:
            run(x, y, angle + rng.choice((-1, 1)) * rng.uniform(0.45, 1.05), length * (1 - share) * rng.uniform(0.35, 0.7), order + 0.02, min(1.0, last + 0.05), thick * 0.72, bend, forks * 0.7, depth + 1)


def web(x, y, rays, first, last, reach, wide):
    angles = [math.tau * (k + rng.uniform(-0.28, 0.28)) / rays for k in range(rays)]
    lengths = [reach * rng.uniform(0.55, 1.35) for _ in angles]
    for angle, length in zip(angles, lengths): run(x, y, angle, length, first, last, wide * rng.uniform(0.7, 1.1))
    for ring in (0.16, 0.34):
        for k in range(rays):
            if rng.random() < 0.42: continue
            a, b = angles[k], angles[(k + 1) % rays] + (math.tau if k == rays - 1 else 0)
            ra, rb = reach * ring * rng.uniform(0.75, 1.25), reach * ring * rng.uniform(0.75, 1.25)
            middle, rm = (a + b) / 2, (ra + rb) / 2 * rng.uniform(0.82, 0.98)
            points = [(x + math.cos(t) * r, y + math.sin(t) * r) for t, r in ((a, ra), (middle, rm), (b, rb))]
            order = first + (last - first) * (0.35 + ring)
            for p, q in zip(points, points[1:]): strokes.append((*p, *q, wide * 0.5, order))


web(1.4, 0.2, 7, 0.06, 0.3, 0.2, 0.005)
for angle, length in ((2.55, 0.62), (1.75, 0.5), (3.3, 0.36)): run(1.4, 0.2, angle, length, 0.34, 0.62, 0.0054, forks=0.8)
web(0.24, 0.79, 8, 0.4, 0.64, 0.19, 0.005)
for angle, length in ((-0.42, 0.72), (-1.2, 0.56), (0.1, 0.5)): run(0.24, 0.79, angle, length, 0.66, 0.9, 0.0054, forks=0.8)
for x, y, angle, length in ((0.55, 0.0, 1.9, 0.42), (1.78, 0.72, 3.6, 0.6), (0.0, 0.33, 0.35, 0.5), (1.0, 1.0, -1.25, 0.5), (1.05, 0.0, 1.3, 0.6)): run(x, y, angle, length, 0.76, 1.0, 0.005, forks=0.9)
web(0.95, 0.55, 9, 0.93, 1.0, 0.34, 0.004)


def raster():
    big = (width * fine, height * fine)
    line, order = Image.new('L', big, 0), Image.new('L', big, 255)
    paint, clock = ImageDraw.Draw(line), ImageDraw.Draw(order)
    scale = height * fine
    for x0, y0, x1, y1, thick, when in sorted(strokes, key=lambda s: -s[5]):
        box = (x0 * scale, y0 * scale, x1 * scale, y1 * scale)
        wide = max(1.6, thick * scale)
        paint.line(box, fill=255 if thick > 0.0012 else 190, width=max(1, round(wide)))
        clock.line(box, fill=int(when * 250), width=round(wide) + 14)
    line = line.resize((width, height), Image.LANCZOS)
    order = order.resize((width, height), Image.NEAREST)
    core = np.asarray(line, dtype=float) / 255
    soft = np.asarray(line.filter(ImageFilter.GaussianBlur(3.2)), dtype=float) / 255
    y, x = np.mgrid[0:height, 0:width]
    facet = np.zeros((height, width))
    seeds = np.array([[rng.uniform(0, width), rng.uniform(0, height)] for _ in range(70)])
    near = np.argmin(((x[..., None] - seeds[:, 0]) ** 2 + (y[..., None] - seeds[:, 1]) ** 2), axis=2)
    tone = np.array([rng.random() for _ in seeds])
    facet = tone[near]
    return np.dstack([core, np.asarray(order, dtype=float) / 255, np.clip(soft * 1.6, 0, 1), facet])


if __name__ == '__main__':
    pixels = (raster() * 255).round().astype('uint8')
    out = io.BytesIO()
    Image.fromarray(pixels, 'RGBA').save(out, 'PNG', optimize=True)
    open(target, 'wb').write(out.getvalue())
    print('EXPORTADO JOGADOR/mascara_trincas', len(strokes), 'tracos', len(out.getvalue()) // 1024, 'KB')
