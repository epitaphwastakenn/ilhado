import sys
from collections import Counter
import ABISMO_base, ABISMO_vaos, ABISMO_obra, ABISMO_defesa, ABISMO_moveis, ABISMO_natureza
import ZM_molde
from ABISMO_base import Camada, Kit

pilha, conta, vezes = ['-'], Counter(), Counter()
nomes = ['cantaria', 'acaba', 'aro_faixa', 'ombreiras', 'aduelas', 'vitral', 'barras', 'vidro_de', 'agua', 'ameias', 'matacaes', 'cunhais', 'pavimento', 'reveste', 'cone', 'nervura', 'balaustrada', 'contraforte', 'vigamento', 'enxaimel', 'caracol', 'escada_torre', 'abobada', 'estatua', 'armadura', 'mesa_longa', 'castical', 'livros', 'estante_livros', 'cristais', 'cristal_grande', 'suporte_armas', 'lustre', 'tocha', 'braseiro', 'lanterna', 'escudo', 'estandarte', 'corrente_ferro', 'folhas_portao', 'entulho', 'musgo', 'hera', 'barril', 'beliche_quartel', 'mer', 'piso_redondo', 'setor', 'fita', 'coluna', 'tesoura', 'cadeira', 'banco', 'rosacea', 'cogumelos', 'escada', 'muro', 'rampa_entulho', 'grade_cela']


def quem():
    q = sys._getframe(2)
    while q and (q.f_code.co_name in ('quad', 'tri', 'pol', 'tijolo', 'almofada', 'box', 'rings', 'tube', 'path', 'blob', 'novo', '<lambda>', '<listcomp>', 'barra') or 'DEADZONE_base' in q.f_code.co_filename): q = q.f_back
    return q.f_code.co_name if q else '?'


def embrulha(f, nome):
    def novo(*a, **k):
        pilha.append(nome)
        vezes[nome] += 1
        try: return f(*a, **k)
        finally: pilha.pop()
    return novo


def liga():
    mods = [m for n, m in list(sys.modules.items()) if n.startswith(('ABISMO_', 'CIDADELA_'))]
    for nome in nomes:
        original = next((getattr(m, nome) for m in mods if hasattr(m, nome)), None)
        if original is None: continue
        novo = embrulha(original, nome)
        for m in mods:
            if getattr(m, nome, None) is original: setattr(m, nome, novo)
    for metodo, custo in (('quad', lambda a: 2), ('tri', lambda a: 1), ('pol', lambda a: len(a[0]) - 2)):
        antigo = getattr(Camada, metodo)

        def novo(self, *a, _f=antigo, _c=custo):
            conta[pilha[-1] if pilha[-1] != '-' else '*' + quem()] += _c(a)
            return _f(self, *a)
        setattr(Camada, metodo, novo)
    for metodo in ('box', 'rings', 'blob', 'hull'):
        antigo = getattr(Kit, metodo)

        def novo(self, *a, _f=antigo, **k):
            antes = len(self.bm.faces)
            r = _f(self, *a, **k)
            self.bm.faces.ensure_lookup_table()
            conta[pilha[-1] if pilha[-1] != '-' else '*' + quem()] += sum(len(f.verts) - 2 for f in self.bm.faces[antes:])
            return r
        setattr(Kit, metodo, novo)


def mostra():
    for nome, n in conta.most_common(70): print('%8d  %-18s %6d chamadas  %6.1f cada' % (n, nome, vezes[nome], n / max(1, vezes[nome])))
