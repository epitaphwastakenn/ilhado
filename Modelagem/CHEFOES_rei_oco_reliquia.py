from CHEFOES_rei_oco import *

crown = b.parts['Coroa']
r = Boss('reliquia_rei_oco')
peca = r.part('Reliquia', None, (0, 0, 0))
seat = Matrix.Translation((0, 0.27, 0)) @ turn((9, 0, -11)) @ Matrix.Scale(0.235, 4) @ Matrix.Translation(-crown.pivot)
for geo in [crown] + list(crown.extra.values()): peca.put(geo, seat, {brass: 'Gold'})
for name, part in b.parts.items():
    if not name.startswith('VelaC'): continue
    at = seat @ part.pivot
    peca.tube([at, at + Vector((0, 0.022, 0)), at + Vector((0.003, 0.05, 0)), at + Vector((0, 0.095, 0))], [0.004, 0.02, 0.014, 0.0], lume, 6, 0, 80)
peca.tube([(0, 0.0, 0), (0, 0.07, 0.01), (0.01, 0.18, 0.0), (-0.012, 0.3, 0.004), (0.01, 0.42, 0), (0, 0.6, 0)], [0.03, 0.085, 0.112, 0.092, 0.05, 0.0], blue, 9, 14, 80)
peca.tube([(0, 0.02, 0.05), (0.006, 0.12, 0.085), (-0.006, 0.24, 0.07), (0, 0.38, 0.02)], [0.02, 0.066, 0.052, 0.0], lume, 8, 10, 80)
peca.tube([(0, 0.05, 0.1), (0, 0.13, 0.125), (0.004, 0.23, 0.1)], [0.01, 0.034, 0.0], core, 7, 8, 80)
r.save()

if __name__ == '__main__':
    r.pose()
    for i, a in enumerate((25, 115, 205, 295)):
        t = math.radians(a)
        shoot('reliquia_%d' % i, (math.sin(t) * 1.35, 0.72, math.cos(t) * 1.35), (0, 0.33, 0), 50, (520, 520), 'caverna')
