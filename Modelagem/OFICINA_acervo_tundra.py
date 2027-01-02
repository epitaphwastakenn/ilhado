import importlib, os

partes = [n for n in ('neve', 'estilo', 'casa', 'familia', 'rua') if os.path.exists(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'OFICINA_acervo_tundra_%s.py' % n))]
__all__ = []
for n in partes:
    m = importlib.import_module('OFICINA_acervo_tundra_' + n)
    for q in getattr(m, '__all__', ()):
        globals()[q] = getattr(m, q)
        __all__.append(q)
