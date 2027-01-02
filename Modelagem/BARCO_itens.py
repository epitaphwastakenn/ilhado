from BARCO_kit import *


def guarda(nome, objs):
    join(nome, objs)
    seal((nome,), (), 72)
    export('BARCO/' + nome)
    if '-semfoto' not in sys.argv: camera(os.path.join(root, 'shots', 'barcos', 'item_%s.png' % nome), (1.1, 0.9, 1.1), (0, 0.1, 0), 45, (480, 480))


reset()
m, hel = motor((0, 0.3, 0), 0.86, 'ClothRed', 'ClothWhite', True, 0.98, '15 CAVALOS')
guarda('motor_popa', m + garra((0, 0.28, 0.035), 0.86) + helice(hel, 0.125, 3, 'Brass'))
reset()
papel = [lathe((-0.15, 0.035, 0), [(0, 0), (0.014, 0), (0.014, 0.01), (0.03, 0.0), (0.033, 0.0), (0.033, 0.3), (0.03, 0.3), (0.014, 0.29), (0.014, 0.3), (0, 0.3)], ['OldBone', 'OldBone', 'MummyCloth', 'Paper', 'Paper', 'Paper', 'MummyCloth', 'OldBone', 'OldBone'], 14, (1, 0, 0), 50)]
papel += [plate([(-0.14, 0.006, 0.02), (0.14, 0.006, 0.02), (0.13, 0.004, 0.11), (-0.13, 0.008, 0.1)], (0, 1, 0), 0.005, 'Paper', 0)]
papel += [rosca((x, 0.035, 0), 0.035, 0.004, 'ClothRed', (1, 0, 0), None, 14, 5) for x in (-0.012, 0.0, 0.012)] + [tube([(0, 0.07, 0), (0.0, 0.055, 0.045), (0.01, 0.03, 0.075)], 0.004, 'ClothRed', 5)]
selo = (0.012, 0.018, 0.1)
papel += [drum(selo, 0.034, 0.012, 'Brass', (0, 1, 0.1), 18, 0.003), tube([(0.012, 0.026, 0.08), (0.012, 0.026, 0.12)], 0.0028, 'ClothNavy', 5), tube([(0.0, 0.026, 0.088), (0.024, 0.026, 0.088)], 0.0028, 'ClothNavy', 5), tube([(-0.006, 0.026, 0.11), (0.0, 0.026, 0.12), (0.012, 0.026, 0.124), (0.024, 0.026, 0.12), (0.03, 0.026, 0.11)], 0.0028, 'ClothNavy', 5), rosca((0.012, 0.026, 0.0765), 0.005, 0.002, 'ClothNavy', (0, 1, 0), None, 8, 4)]
guarda('vale_barco', papel)
reset()
feixe = []
for k, (x, y, tom, g) in enumerate(((-0.17, 0.02, 'WoodLight', 1), (0, 0.02, 'PlankLight', -1), (0.17, 0.02, 'WoodLight', 0.5), (-0.1, 0.062, 'PlankLight', -1.5), (0.09, 0.062, 'WoodLight', 1), (0.0, 0.104, 'AirlinerTeal', 0.5))): feixe.append(deita(box((x, y, 0), (0.16, 0.036, 1.1 - 0.05 * (k % 3)), tom, 0.008), (0, 1, 0), g, (x, y, 0)))
volta = [(-0.262, -0.008), (-0.262, 0.05), (-0.19, 0.092), (-0.092, 0.134), (0.092, 0.134), (0.19, 0.092), (0.262, 0.05), (0.262, -0.008), (-0.262, -0.008)]
for z in (-0.32, 0.32): feixe += [beam((*a, z), (*b, z), 0.03, 0.02, 'Rope', 0, (0, 0, 1)) for a, b in zip(volta, volta[1:])] + [rosca((0.0, 0.147, z), 0.032, 0.01, 'Rope', (0.2, 1, 0), None, 12, 5), rosca((0.045, 0.147, z + 0.01), 0.026, 0.009, 'Rope', (-0.2, 1, 0), None, 12, 5)]
feixe += [tube([(0.125, 0.1, -0.62), (0.125, 0.1, 0.45)], 0.02, 'WoodLight', 7), box((0.125, 0.1, 0.58), (0.12, 0.022, 0.3), 'ClothYellow', 0.007)]
feixe += [lathe((0.0, 0.122, 0.0), [(0, 0), (0.06, 0), (0.075, 0.1), (0.08, 0.1), (0.08, 0.11), (0.068, 0.11), (0.055, 0.012), (0, 0.012)], 'MetalPlate', 12, (0, 1, 0))] + [beam((dx, 0.13, 0.01), (0.03 + dx * 1.6, 0.285, 0.03), 0.008, 0.008, 'MetalLight', 0) for dx in (-0.02, 0.01, 0.03)]
guarda('bote_kit', feixe)
