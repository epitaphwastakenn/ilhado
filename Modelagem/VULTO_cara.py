from VULTO_kit import *
import VULTO_rosto as rosto

reset()
body = Body()
rosto.build(body, rosto.looks['a'])
body.shade = rosto.veil(body.points, rosto.looks['a']) * 0.0 + 1.0
show(body, np.zeros(3), 'cara')
scene = bpy.context.scene
shots = {
    'frente': ((0.0, 1.76, 1.25), (0, 1.76, 0), (0.75, 0.55, 0.55)),
    'tres': ((-0.62, 1.78, 1.05), (0, 1.76, 0.01), (0.65, 0.6, 0.5)),
    'perfil': ((-1.22, 1.76, 0.12), (0, 1.76, -0.005), (-0.5, 0.6, 0.75)),
    'nuca': ((0.55, 1.80, -1.10), (0, 1.77, -0.01), (0.3, 0.7, -0.6)),
}
for name, (eye, target, light) in shots.items(): snap(os.path.join(root, 'shots', 'c_' + name + '.png'), eye, target, 95, (800, 800), light, 4.2, 0.10)
print('CARA', len(body.points), len(body.faces))
