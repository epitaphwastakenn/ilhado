from OFICINA import *
from OFICINA_acervo_forma import dentro
from OFICINA_acervo_tundra_jardim import sopro, pingente


def arco_de(w, alt, flecha, n): return [(-math.cos(math.pi * q / n) * w / 2, alt + math.sin(math.pi * q / n) * flecha) for q in range(n + 1)]


def vidraca(nome, x, z, yaw, w, L, y, alt, flecha, ferro, mureta, pedra_, pontas=(None, None), modulo=2.0, neve=1.0, fundo=0.0):
    b, n, m = bloco(nome), 10, max(2, round(L / modulo))
    perfil = arco_de(w, alt, flecha, n)
    zs = [-L / 2 + L * q / m for q in range(m + 1)]
    with b.frame(x, y, z, yaw):
        for s in (-1, 1):
            u = s * w / 2
            b.k.tijolo(u - 0.12, -fundo, -L / 2, u + 0.12, mureta, L / 2, pedra_, sem='b')
            b.k.tijolo(u - 0.122, mureta, -L / 2, u + 0.122, mureta + 0.07, L / 2, 'CastleStoneLight')
            b.solido(u - 0.1, 0, -L / 2, u + 0.1, alt, L / 2)
            for h, g in ((alt * 0.72, 0.022), (alt, 0.05)): b.k.tijolo(u - g, h - g, -L / 2, u + g, h + g, L / 2, ferro)
            for a, c in zip(zs, zs[1:]):
                meio = (a + c) / 2
                b.k.tijolo(u - 0.018, mureta + 0.07, meio - 0.018, u + 0.018, alt - 0.05, meio + 0.018, ferro)
                for v0, v1 in ((mureta + 0.07, alt * 0.72 - 0.022), (alt * 0.72 + 0.022, alt - 0.05)):
                    for c0, c1 in ((a + 0.05, meio - 0.018), (meio + 0.018, c - 0.05)): vidro(b, (u, v0, c0), (u, v0, c1), (u, v1, c1), (u, v1, c0))
        with dentro(b) as p:
            for v in zs:
                p.cano([(-w / 2, 0.0 if mureta < 0.1 else mureta, v), *[(a, h, v) for a, h in perfil], (w / 2, 0.0 if mureta < 0.1 else mureta, v)], 0.055, ferro, 6)
                for s in (-1, 1): p.torno([(0.09, mureta + 0.07), (0.085, mureta + 0.2), (0.06, mureta + 0.24)], ferro, 8, (s * w / 2, 0, v))
            for q in (2, 5, 8): p.cano([(perfil[q][0], perfil[q][1], -L / 2), (perfil[q][0], perfil[q][1], L / 2)], 0.032, ferro, 5)
            for v in zs[1:-1]: p.torno([(0.05, 0), (0.07, 0.08), (0.03, 0.16), (0.045, 0.22), (0.002, 0.42)], 'AgedGold', 7, (0, alt + flecha + 0.02, v))
            if neve:
                topo = [(a * 1.012, h + 0.05) for a, h in perfil[2:9]]
                k = max(3, round(L / 0.9))
                linhas = []
                for q in range(k + 1):
                    v, ponta = -L / 2 + 0.1 + (L - 0.2) * q / k, 0.7 if q in (0, k) else 1.0
                    corre = [i for i in range(len(topo))]
                    cima = []
                    for i in corre:
                        a, h = topo[i]
                        borda = min(i, len(topo) - 1 - i)
                        g = neve * ponta * (0.05 if borda == 0 else 0.15 if borda == 1 else 0.2) * (1 + 0.5 * sopro(q * 0.9, i * 0.8, x))
                        e = 0.12 * sopro(q * 0.7, i, z) if borda == 0 else 0
                        cima.append((a * (1 + g / w) - math.copysign(e, a) * 0.6, h + g + e * 0.5, v))
                    linhas.append(cima + [(a * 0.985, h - 0.03, v) for a, h in topo[::-1]])
                p.aneis(linhas, 'Snow', liso=True)
                for q in range(round(L * 1.2)):
                    s = 1 if q % 2 else -1
                    pingente(p, s * (w / 2 + 0.04), alt - 0.03, -L / 2 + 0.3 + (L - 0.6) * ((q * 0.618) % 1), 0.15 + 0.3 * abs(sopro(q * 1.3, x, 2)), 0.028, n=4, em='d')
        for (a0, h0), (a1, h1) in zip(perfil, perfil[1:]):
            for a, c in zip(zs, zs[1:]): vidro(b, (a0, h0, a + 0.05), (a0, h0, c - 0.05), (a1, h1, c - 0.05), (a1, h1, a + 0.05))
            b.casco([(k, h + t, v) for k, h in ((a0, h0), (a1, h1)) for t in (0, 0.1) for v in (-L / 2, L / 2)])
        for lado, porta in zip((-1, 1), pontas):
            if porta: frontao(b, lado * L / 2, w, alt, perfil, porta, ferro, mureta, pedra_, fundo)
    return b


def vidro(b, *q): b.v.pol(q, 'Glass'), b.v.pol(q[::-1], 'Glass')


def frontao(b, v, w, alt, perfil, porta, ferro, mureta, pedra_, fundo):
    lw, lh = porta
    for s in (-1, 1):
        u0, u1 = sorted((s * lw / 2, s * w / 2))
        b.k.tijolo(u0, -fundo, v - 0.12, u1, mureta, v + 0.12, pedra_, sem='b')
        b.k.tijolo(u0, mureta, v - 0.16, u1, mureta + 0.07, v + 0.16, 'CastleStoneLight')
        b.solido(u0, 0, v - 0.1, u1, alt, v + 0.1)
        e = s * (lw / 2 + 0.05)
        b.k.tijolo(e - 0.05, 0, v - 0.06, e + 0.05, alt, v + 0.06, ferro)
        n = max(1, round((u1 - u0) / 1.0))
        for q in range(1, n): b.k.tijolo(u0 + (u1 - u0) * q / n - 0.02, mureta + 0.07, v - 0.02, u0 + (u1 - u0) * q / n + 0.02, alt, v + 0.02, ferro)
        for q in range(n):
            a, c = u0 + (u1 - u0) * q / n + 0.03, u0 + (u1 - u0) * (q + 1) / n - 0.03
            vidro(b, (a, mureta + 0.07, v), (c, mureta + 0.07, v), (c, alt - 0.05, v), (a, alt - 0.05, v))
    b.k.tijolo(-w / 2, alt - 0.05, v - 0.055, w / 2, alt + 0.05, v + 0.055, ferro)
    if lh < alt - 0.1:
        b.k.tijolo(-lw / 2, lh, v - 0.05, lw / 2, lh + 0.08, v + 0.05, ferro)
        vidro(b, (-lw / 2, lh + 0.08, v), (lw / 2, lh + 0.08, v), (lw / 2, alt - 0.05, v), (-lw / 2, alt - 0.05, v))
        b.solido(-lw / 2, lh + 0.02, v - 0.06, lw / 2, alt, v + 0.06)
    vidro(b, *[(a, h, v) for a, h in perfil])
    for q in (2, 4, 5, 6, 8):
        a, h = perfil[q]
        b.k.tube((0 if q != 5 else a, alt, v), (a, h, v), 0.022, None, 5, ferro, (False, False))
    b.casco([(a, h, v + t) for a, h in perfil for t in (-0.05, 0.05)])
