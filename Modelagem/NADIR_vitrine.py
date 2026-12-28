from OFICINA import *
from ABISMO_leitor import le

nomes = [a for a in args() if not a.startswith('-')]
for nome in nomes:
    comeca()
    b, alcance, alto = bloco('peca'), 1.0, 1.0
    for p in le('DEADZONE/' + nome):
        if not len(p.tris) or p.campos[0] in ('solido', 'casca', 'colisao'): continue
        k = b.g if p.campos[0] == 'brilho' else b.v if p.campos[0] == 'vidro' else b.k
        for t in p.tris: k.tri(*[tuple(p.pontos[i]) for i in t], p.cores[p.cor[t[0]]])
        alcance, alto = max(alcance, float(np.abs(p.pontos[:, [0, 2]]).max())), max(alto, float(p.pontos[:, 1].max()))
    for q in b.kits.values(): q.bake(24)
    acende_materiais()
    chao_foto(cor='CavernRock')
    ambiente('estudio')
    d = max(alcance, alto * 0.7) * 2.4 + 1
    foto('vitrine/' + nome, (d * 0.6, alto * 0.6 + d * 0.3, d * 0.8), (0, alto * 0.4, 0), 28, (640, 400))
