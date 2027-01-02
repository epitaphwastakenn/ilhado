import importlib
from LUGAR_tundra_pf_comercio_kit import *

nomes = [n for n in args() if n in ('pf_hotel', 'pf_mercado', 'pf_cinema')]
for nome in nomes: importlib.import_module('LUGAR_tundra_' + nome)
for nome in nomes: pecasTundra[nome]()
