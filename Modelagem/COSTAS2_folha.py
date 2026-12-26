import sys
from PIL import Image


def main():
    out, folder, views, numbers, wide = sys.argv[1], sys.argv[2], sys.argv[3].split(','), sys.argv[4].split(','), int(sys.argv[5]) if len(sys.argv) > 5 else 420
    columns = int(sys.argv[6]) if len(sys.argv) > 6 else 1
    rows = [[Image.open('%s/costas_%s_%s.png' % (folder, n, v)).convert('RGB') for v in views] for n in numbers]
    w, h = wide, rows[0][0].height * wide // rows[0][0].width
    lines = -(-len(rows) // columns)
    sheet = Image.new('RGB', (w * len(views) * columns, h * lines))
    for i, row in enumerate(rows):
        for j, image in enumerate(row): sheet.paste(image.resize((w, h), Image.LANCZOS), ((i % columns * len(views) + j) * w, i // columns * h))
    sheet.save(out)


main()
