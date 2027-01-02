import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from ilhado_blender import export, preview, reset
import CURRAL_pecas, CURRAL_casas

args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
photo = '-foto' in args
close = '-perto' in args
wanted = [a for a in args if not a.startswith('-')]
shots = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'shots', 'curral')
os.makedirs(shots, exist_ok=True)
bad = []
for build in CURRAL_pecas.models + CURRAL_casas.models:
    name = build.__name__
    if wanted and name not in wanted: continue
    reset()
    try:
        build()
        export('CURRAL/' + name)
    except Exception as error:
        import traceback
        bad.append(name)
        print('ERRO', name, traceback.format_exc().strip().splitlines()[-3:])
        continue
    if not photo: continue
    for o in list(bpy.context.scene.objects):
        if o.name in ('Tela1', 'Tela2', 'Apagado'): bpy.data.objects.remove(o)
        elif o.name in ('Poste', 'Canto') and name.startswith('cerca'): o.location.x = -1.25 if o.name == 'Canto' else 1.25
        elif o.name == 'Poste':
            half = {'porteira': 1.8, 'portinhola': 0.75}.get(name, 1.5)
            twin = o.copy()
            bpy.context.scene.collection.objects.link(twin)
            o.location.x, twin.location.x = -half, half
    bpy.context.view_layer.update()
    preview(os.path.join(shots, name + '.png'), (325, 205) if close else (150, 325), 22 if close else 16, 760 if close else 420, None, 1.25 if close else 1.0)
print('FEITO', 'erros:', bad)
