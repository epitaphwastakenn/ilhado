import os
source = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'DECOR_confere.py'), encoding='utf8').read()
checks, run = source.split('for key, build in models.items():', 1)
exec(compile(checks, 'DECOR_confere.py', 'exec'))
import DEFESAS_modelos
models = DEFESAS_modelos.models
exec(compile('for key, build in models.items():' + run, 'DECOR_confere.py', 'exec'))
