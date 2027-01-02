from MAR_kit import *
from MAR_jamanta import raia, bases


def arraia():
    half = 0.36
    front = curva([(0, 0.392), (0.06, 0.386), (0.15, 0.355), (0.35, 0.285), (0.6, 0.208), (0.8, 0.14), (0.93, 0.078), (1, 0.03)])
    back = curva([(0, -0.19), (0.1, -0.185), (0.25, -0.165), (0.45, -0.13), (0.65, -0.09), (0.82, -0.045), (0.94, -0.005), (1, 0.014)])
    fat = curva([(0, 0.046), (0.12, 0.045), (0.24, 0.033), (0.4, 0.018), (0.65, 0.0095), (0.88, 0.0045), (1, 0.0014)])

    def pele(i):
        p, top = i['p'], i['side'] > 0
        x, z, c_ = np.abs(p[..., 0]), p[..., 2], i['c']
        a = x / half
        big, mid, fine = nuvem(p, 0.1, 3), nuvem(p, 0.03, 6), nuvem(p, 0.007, 5)
        c = faixa(np.clip(0.5 + 0.7 * big, 0, 1), [(0, '6f5b3e'), (0.5, '8d7550'), (1, 'a68e66')])
        c = mistura(c, 'b7a077', suave(0.75, 1.0, a + 0.1 * mid) * 0.4)
        d, who = pintas(p * vec(1, 0.1, 1), 0.052, 14)
        r = d + 0.05 * ruido(p, 0.014, 4)
        size = 0.2 + 0.16 * who
        c = mistura(c, '33486e', suave(size + 0.05, size - 0.03, r) * (who > 0.22) * 0.55)
        c = mistura(c, '3f86d6', suave(size, size - 0.06, r) * (who > 0.22) * 0.95)
        c = mistura(c, '8cc4f2', suave(0.1, 0.02, r) * (who > 0.22) * 0.45)
        spine = suave(0.008, 0.002, x) * suave(0.24, 0.18, z)
        c = mistura(c, 'd3c39d', spine * (0.5 + 0.5 * np.cos(z * 420)) * 0.8)
        hole = np.hypot((x - 0.056) / 0.012, (z - 0.243) / 0.016)
        c = mistura(c, '1d1710', suave(1.1, 0.7, hole))
        u = np.zeros(a.shape + (3,)) + rgb('e6ddca')
        u = mistura(u, 'a08b68', suave(0.82, 1.0, a + 0.08 * mid) * 0.75)
        mouth = np.hypot(x / 0.045, (z - 0.262 + 2.2 * x * x) / 0.007)
        u = mistura(u, '4a2a26', suave(1.15, 0.7, mouth))
        u = mistura(u, 'b98d80', suave(2.2, 1.2, mouth) * 0.5)
        nose = np.hypot((x - 0.034) / 0.011, (z - 0.292) / 0.006)
        u = mistura(u, '3b2a22', suave(1.15, 0.7, nose))
        for k in range(5):
            on = np.hypot((x - 0.088 + 0.006 * k) / 0.02, (z - 0.2 + 0.03 * k - 0.3 * (x - 0.08)) / 0.0035)
            u = mistura(u, '6a4a3e', suave(1.2, 0.6, on) * 0.9)
        c = np.where(top[..., None], c, u)
        return c * (1 + 0.08 * mid + 0.06 * fine)[..., None]
    b = raia('arraia', 1.5, (1024, 1024), half, front, back, fat, pele, (560, 1010), 31, 7, [0.26, 0.52, 0.76], center=0.1, belly=0.45)
    b.osso('cauda1', (0, 0.004, -0.15), 'corpo').osso('cauda2', (0, 0.004, -0.3), 'cauda1').osso('cauda3', (0, 0.004, -0.45), 'cauda2').osso('bocaPonta', (0, -0.02, 0.26), 'cabeca')

    def rabo(p):
        z = p[:, 2]
        k1, k2, k3 = suave(-0.1, -0.2, z), suave(-0.24, -0.36, z), suave(-0.39, -0.51, z)
        return {'corpo': 1 - k1, 'cauda1': k1 * (1 - k2), 'cauda2': k1 * k2 * (1 - k3), 'cauda3': k1 * k2 * k3}

    def couro(i):
        s = np.broadcast_to(i['s'], i['u'].shape)
        c = faixa(s, [(0, '8d7550'), (0.5, '6a583c'), (1, '3a3022')])
        c = mistura(c, '3f86d6', suave(0.012, 0.005, np.abs(np.abs(i['v'] - 0.5) - 0.17)) * suave(0.95, 0.7, s) * 0.8)
        return c * (1 + 0.1 * nuvem(i['p'], 0.02, 3))[..., None]
    b.cano(curva([(0, 0, 0.001, -0.06), (0.25, 0, 0.005, -0.23), (1, 0, 0.0, -0.61)]), curva([(0, 0.01), (0.1, 0.017), (0.25, 0.013), (0.6, 0.0065), (1, 0.0013)]), np.linspace(0, 1, 15), 8, (110, 360), couro, rabo, label='cauda')
    osso = lambda i: mistura(np.zeros(i['c'].shape + (3,)) + rgb('d9ccab'), '6b5a3d', suave(0.25, 0.0, i['s']) * 0.7)
    b.asa(curva([(0, 0.0045, 0.012, -0.3), (1, 0.0008, 0.034, -0.4)]), curva([(0, -0.0045, 0.012, -0.3), (1, -0.0008, 0.034, -0.4)]), lambda s: 0.0022 * (1 - 0.8 * np.asarray(s)), np.linspace(0, 1, 6), (30, 60), osso, rabo, 3, label='ferrao', flare=0)

    def iris(i):
        a = i['a'] / (math.pi / 2)
        c = mistura(np.zeros(a.shape + (3,)) + rgb('d6b44c'), '6e5420', suave(0.5, 0.75, a))
        fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
        c = mistura(c, '060505', suave(0.42, 0.34, np.hypot(fx * 0.7, fy * 1.7)))
        c = mistura(c, '8d7550', suave(0.72, 0.85, a))
        return mistura(c, 'ffffff', suave(0.15, 0.08, np.hypot(fx - 0.22, fy - 0.3)) * 0.95)
    for sign in (1, -1): b.bola((0.056 * sign, 0.038, 0.272), (0.0155, 0.0155, 0.014), (sign, 0.75, 0.35), (56, 56), iris, 'cabeca', 7, 10, label='olho')

    def voo(count, reach, waves, tail):
        out = []
        for i in range(count):
            t = i / count
            pose = {'mover': (0, 0.0006 * reach * math.sin(tau * t), 0), 'giro': (-0.1 * reach * math.cos(tau * t), 0, 0)}
            for side, k in (('D', 1), ('E', -1)):
                for j, gain in enumerate((0.4, 0.8, 1.2)):
                    ph = tau * (t - 0.13 * j)
                    pose['asa%s%d' % (side, j + 1)] = (waves * gain * math.cos(ph), 0, k * reach * gain * math.sin(ph))
            for j in range(3): pose['cauda%d' % (j + 1)] = (0.5 * tail * math.sin(tau * (t - 0.18 * j)), tail * math.sin(tau * (t - 0.2 * j - 0.1)), 0)
            out.append(pose)
        return out
    b.clipe('nadar', 1.3, voo(30, 20, 13, 7), True, 1.2)
    b.clipe('correr', 0.55, voo(20, 30, 18, 12), True, 1.83)
    calm = voo(44, 4, 4, 4)
    b.clipe('parado', 3.4, calm, True, 0.1)
    b.clipe('comer', 1.8, quadros([(0, {}), (0.25, {'giro': (10, 0, 0), 'asaD2': (6, 0, -10), 'asaE2': (6, 0, 10)}), (0.45, {'giro': (4, 5, 0), 'mover': (0, 0.01, 0)}), (0.65, {'giro': (11, -5, 0), 'asaD2': (6, 0, -10), 'asaE2': (6, 0, 10)}), (1, {})], 34, base=calm))
    w = lambda z, x=0: {'asaD1': (x, 0, z * 0.5), 'asaE1': (x, 0, -z * 0.5), 'asaD2': (x, 0, z), 'asaE2': (x, 0, -z), 'asaD3': (x, 0, z * 1.1), 'asaE3': (x, 0, -z * 1.1)}
    b.clipe('enterrar', 2.2, quadros([(0, {}), *[(0.1 + 0.11 * k, {**w(16 if k % 2 else -14, 10 if k % 2 else -8), 'giro': (0, 4 if k % 2 else -4, 0)}) for k in range(6)], (0.8, w(-5)), (1, w(-5))], 46))
    b.clipe('atacar', 0.9, quadros([(0, {}), (0.25, {'giro': (10, 0, 0), 'cauda1': (34, 12, 0), 'cauda2': (26, 10, 0), 'cauda3': (20, 0, 0), **w(-8)}), (0.5, {'giro': (16, 0, 0), 'cauda1': (78, -6, 0), 'cauda2': (58, -6, 0), 'cauda3': (34, 0, 0), **w(12)}, 'rapido'), (0.62, {'giro': (14, 0, 0), 'cauda1': (70, -4, 0), 'cauda2': (50, -4, 0), 'cauda3': (26, 0, 0), **w(8)}), (1, {})], 28))
    b.clipe('morrer', 2.2, quadros([(0, {}), (0.15, {**w(26), 'giro': (-16, 0, 6), 'cauda1': (24, 20, 0)}, 'rapido'), (0.38, {**w(-20), 'giro': (6, 0, 50), 'cauda1': (-6, -16, 0)}), (1, {**w(-18), 'giro': (6, 0, 172), 'cauda1': (-8, 16, 0), 'cauda2': (-8, 18, 0), 'cauda3': (-6, 14, 0)})], 38))
    return b.salva()


if __name__ == '__main__': arraia()
