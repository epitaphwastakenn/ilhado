from SILHUETA_foto import *


def main():
    mode = sys.argv[1]
    old = '-antes' in sys.argv
    looks = next(([int(v) for v in a[7:].split(',')] for a in sys.argv if a.startswith('-looks=')), [0])
    tag_ = 'antes' if old else 'depois'
    kinds = range(7)
    kindOf = next((int(a[6:]) for a in sys.argv if a.startswith('-tipo=')), 0)
    yaw = next((int(a[5:]) for a in sys.argv if a.startswith('-yaw=')), 0)
    details = {0: dict(hair=1), 1: dict(hair=3, eyes=7, brows=4, mouth=3, top=True), 2: dict(hair=9, eyes=2)}
    outfits = [o for o in (('nu', {}), ('camiseta', dict(shirt=0, pants=64)), ('jaqueta', dict(shirt=65, pants=68, vest=1))) if not any(a.startswith('-roupas=') for a in sys.argv) or o[0] in next(a[8:] for a in sys.argv if a.startswith('-roupas=')).split(',')]
    if mode == 'quadril':
        wanted = next((a[8:].split(',') for a in sys.argv if a.startswith('-roupas=')), ['nu', 'calca'])
        for name, wear in (('nu', {}), ('calca', dict(pants=4)), ('jeans', dict(pants=0))):
            if name not in wanted: continue
            people = someone(**wear)
            jobs, labels = [], []
            for look in looks:
                for y, p in views:
                    for k in kinds:
                        jobs.append((stand(people, 'parado', k, look, old), dict(hip, yaw=y, pitch=p)))
                        labels.append('%s tipo %d sil %d' % (tag_, k, look))
            sheet('shots/quadril_%s_%s.png' % (name, tag_), shoot_all(jobs, 8), 7, labels)

    if mode == 'novas':
        jobs, labels = [], []
        which = ((11, 'jeans', (62, 92, 150)), (13, 'cargo', (122, 120, 84)), (19, 'short', (86, 122, 176)), (18, 'couro', (52, 50, 56)))
        for before in (True, False):
            for number, name, tint in which:
                people = someone(novas=[('CosmeticPants', number)], pantsTint=tint, brief=tint)
                for y, p in views[:2] if '-curta' in sys.argv else views:
                    jobs.append((stand(people, 'parado', kindOf, looks[0], before), dict(hip, yaw=y, pitch=p, size=(300, 380))))
                    labels.append('%s %s' % ('ANTES' if before else 'DEPOIS', name))
        sheet('shots/calcas_novas_t%d.png' % kindOf, shoot_all(jobs, 8), len(jobs) // 2, labels)
    if mode == 'poses':
        cells, labels = [], []
        for name, wear in (('nu', {}), ('cargo', dict(pants=4)), ('bermuda', dict(pants=1))):
            people = someone(**wear)
            for pose, y, c, s_ in (('andando', 60, (0, 0.72, 0), 1.0), ('andando', 0, (0, 0.72, 0), 1.0), ('correndo', 60, (0, 0.66, 0), 1.1), ('correndo2', 200, (0, 0.66, 0), 1.1), ('agachado', 40, (0, 0.4, 0), 1.0), ('sentado', 50, (0, 0.8, 0.15), 1.0)):
                cells.append((stand(people, pose, kindOf, looks[0], old), dict(yaw=y, pitch=6, center=c, span=s_, size=(330, 380))))
                labels.append('%s %s %s' % (tag_, name, pose))
        sheet('shots/poses_%s_t%d_s%d.png' % (tag_, kindOf, looks[0]), shoot_all(cells, 8), 6, labels)
    if mode == 'busto':
        cells = []
        for wear in (dict(top=True), dict(shirt=0, pants=64, shirtTint=(240, 206, 60))):
            people = someone(**dict(details[1], **wear))
            for k, y in ((0, 0), (0, 35), (0, 90), (4, 35), (6, 35), (1, 35)): cells.append((stand(people, 'parado', k, 1), dict(bust, yaw=y, pitch=5)))
        sheet('shots/busto.png', shoot_all(cells, 8), 6)
    if mode == 'acao':
        cells, labels = [], []
        for name, wear in (('nu', dict(top=True)), ('equipada', dict(shirt=65, pants=66, vest=0, pack=1, straps=1))):
            people = someone(**dict(details[looks[0]], **wear))
            for pose, y, c, s_ in (('mirando', 25, (0, 1.0, 0.1), 1.9), ('bracos_altos', 15, (0, 1.05, 0), 2.1), ('bracos_altos', 200, (0, 1.05, 0), 2.1), ('correndo', 60, (0, 0.9, 0), 2.0), ('correndo2', 215, (0, 0.9, 0), 2.0), ('sentado', 50, (0, 1.05, 0.15), 1.7), ('deitado', 60, (0, 0.25, -0.3), 2.0)):
                cells.append((stand(people, pose, kindOf, looks[0], old), dict(yaw=y, pitch=8, center=c, span=s_, size=(330, 430))))
                labels.append('%s %s' % (name, pose))
        sheet('shots/acao_%s_t%d_s%d.png' % (tag_, kindOf, looks[0]), shoot_all(cells, 8), 7, labels)
    if mode == 'perto':
        cells, labels = [], []
        for look in looks:
            people = someone(**dict(details[look]))
            for y, p, c, s_ in ((0, 3, (0, 1.6, 0), 0.62), (35, 3, (0, 1.6, 0), 0.62), (0, 5, (0, 1.17, 0), 0.75), (35, 6, (0, 1.17, 0), 0.75), (90, 4, (0, 1.17, 0), 0.75), (180, 5, (0, 1.1, 0), 0.85)):
                cells.append((stand(people, 'parado', kindOf, look, old), dict(yaw=y, pitch=p, center=c, span=s_, size=(380, 420))))
                labels.append('sil %d tipo %d' % (look, kindOf))
        sheet('shots/perto_%s_t%d.png' % (tag_, kindOf), shoot_all(cells, 8), 6, labels)
    if mode == 'silhueta':
        cells, labels = [], []
        for name, wear in outfits:
            people = {look: someone(**dict(wear, **details[look])) for look in looks}
            for look in looks:
                for k in kinds:
                    cells.append((stand(people[look], 'parado', k, look, old), dict(whole, yaw=yaw, pitch=5)))
                    labels.append('%s t%d s%d' % (name, k, look))
        sheet('shots/silhueta_%s_y%d.png' % (tag_, yaw), shoot_all(cells, 8), 7, labels)


if __name__ == '__main__': main()
