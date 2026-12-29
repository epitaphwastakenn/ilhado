import OFICINA_escada
from OFICINA_escada import receitas
from OFICINA_corpo import materiais_escada


def escada_cor(cor, trim='PlasterWhite', barriga='PlasterWhite'):
    nome = 'escada_' + cor
    receitas[nome] = dict(receitas['concreto'], corpo=cor, barriga=barriga, trim=trim)
    materiais_escada[nome] = ('Concrete', cor)
    return nome


def pinta_folhas(c, fora, dentro='PlasterWhite'):
    for q in c.aber:
        if q.get('folha') is not True: continue
        aberto = q['para'] == 'fora' or c.salas[q['para']].ceu or c.salas[q['de']].ceu
        q['folha'] = fora if aberto else dentro


enfeita_ = OFICINA_escada.Lances.enfeita


def enfeita(self, F, u0, u1, linha, fora):
    if not self.e['material'].startswith('escada_'): return enfeita_(self, F, u0, u1, linha, fora)
    teto = lambda u: linha(u) - 0.3
    if u1 - u0 < 0.9 or max(teto(u0), teto(u1)) - self.y0 <= 0.7: return
    us = [u for u in (u0 + (u1 - u0) * i / 120 for i in range(121)) if teto(u) > self.pe + 0.02]
    OFICINA_escada.vira(self.d, [F(us[0], self.pe, 0.012), F(us[-1], self.pe, 0.012), F(us[-1], teto(us[-1]), 0.012), F(us[0], teto(us[0]), 0.012)], self.q['corpo'], fora)
    self.rodape(F, u0, u1, teto, fora)


OFICINA_escada.Lances.enfeita = enfeita
