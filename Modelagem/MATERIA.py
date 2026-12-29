import random

camadas = ('liso', 'cantaria', 'pedrona', 'laje', 'bloco', 'reboco', 'tabuas', 'veio', 'telha', 'rocha', 'concreto', 'metal', 'tijolo', 'azulejo', 'palha', 'tecido', 'barro', 'ardosia', 'asfalto', 'calcada', 'pintada', 'zinco', 'adobe', 'tora', 'neve')
periodo = {'cantaria': 4.0, 'pedrona': 6.0}
de_cor = {'CastleStone': 'cantaria', 'CastleStoneLight': 'cantaria', 'CastleStoneDark': 'pedrona', 'CavernRockLight': 'pedrona'}


def fiadas(semente, lado, alturas, larguras):
    rng = random.Random(semente)
    n = round(lado / (sum(alturas) / 2))
    hs = [rng.uniform(*alturas) for _ in range(n)]
    hs = [h * lado / sum(hs) for h in hs]
    saida, y, antes = [], 0.0, []
    for h in hs:
        for _ in range(60):
            ws = []
            while sum(ws) < lado - larguras[0] * 0.6: ws.append(rng.uniform(*larguras))
            ws = [w * lado / sum(ws) for w in ws]
            u0 = rng.uniform(0, lado)
            juntas = [(u0 + sum(ws[:i])) % lado for i in range(len(ws))]
            if all(min(abs(j - a), lado - abs(j - a)) > 0.13 for j in juntas for a in antes): break
        antes = juntas
        saida.append((y, y + h, [((u0 + sum(ws[:i])) % lado, w) for i, w in enumerate(ws)]))
        y += h
    return saida


muros = {'cantaria': fiadas(11, 4.0, (0.42, 0.6), (0.55, 1.35)), 'pedrona': fiadas(23, 6.0, (0.66, 0.96), (0.9, 2.2))}


def pedras_em(camada, u0, u1, v0, v1):
    lado = periodo[camada]
    for k in range(int(v0 // lado), int(v1 // lado) + 1):
        for lo, hi, lista in muros[camada]:
            a, b = lo + k * lado, hi + k * lado
            if b <= v0 + 0.01 or a >= v1 - 0.01: continue
            linha = []
            for q in range(int(u0 // lado) - 1, int(u1 // lado) + 1):
                for u, w in lista:
                    p = u + q * lado
                    if p + w > u0 + 0.01 and p < u1 - 0.01: linha.append((p, p + w))
            yield a, b, sorted(linha)
