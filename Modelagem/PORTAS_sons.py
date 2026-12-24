from DEFESAS_sons import *


def servo(length, a, b, grit=0.3):
    f = curve([(0, a), (length * 0.18, b), (length * 0.82, b * 0.97), (length, a * 0.8)], length)
    fase = 2 * np.pi * np.cumsum(f) / rate
    x = np.sin(fase) + 0.5 * np.sin(2 * fase + 0.4) + 0.28 * np.sin(3 * fase) + 0.16 * np.sin(5.02 * fase)
    return unit(x) + unit(band(noise(length), 300, 1800)) * grit


def arrasto(length):
    base = unit(band(brown(length + 0.01)[:n(length)], 45, 260)) * 0.9
    metal = unit(band(noise(length), 700, 2600)) * 0.16
    passo = 0.75 + 0.25 * np.sin(2 * np.pi * 9.5 * t(length)) ** 4
    x = (base + metal) * passo
    for k in range(int(length / 0.21)): put(x, thud(0.09, 92, 0.018), k * 0.21 + 0.01 * AUDIO_sons.rng.random(), 0.22)
    return x * curve([(0, 0), (0.25, 0.85), (length - 0.35, 1), (length, 0.15)], length)


def chiado(length):
    return unit(band(noise(length), 1800, 7500)) * np.exp(-t(length) / (length * 0.32)) * np.clip(t(length) / 0.012, 0, 1)


def batida(peso=1.0):
    x = blank(1.5)
    put(x, thud(0.5, 46, 0.12), 0, 1.0 * peso)
    put(x, thud(0.2, 105, 0.04), 0.004, 0.5 * peso)
    put(x, ring(1.4, [118, 187, 301, 447, 690], 0.42, [1, 0.8, 0.5, 0.35, 0.2]), 0.003, 0.32 * peso)
    put(x, unit(band(noise(0.06), 500, 3500) * np.exp(-t(0.06) / 0.012)), 0, 0.35 * peso)
    return x


def trinco(p=1.0):
    x = blank(0.5)
    put(x, thud(0.12, 150 * p, 0.022), 0, 0.7)
    put(x, ring(0.45, [640 * p, 1130 * p, 1790 * p], 0.09, [1, 0.6, 0.4]), 0.002, 0.3)
    put(x, unit(high(noise(0.02), 2500) * np.exp(-t(0.02) / 0.004)), 0, 0.3)
    return x


def abre():
    fresh('VaultOpen')
    x = blank(6.0)
    put(x, unit(beep(1320, 0.09)), 0.0, 0.2)
    put(x, unit(beep(1760, 0.16)), 0.11, 0.22)
    put(x, trinco(1.0), 0.42, 0.7)
    put(x, unit(servo(0.7, 110, 260, 0.25)) * curve([(0, 0), (0.08, 1), (0.6, 0.9), (0.7, 0)], 0.7), 0.46, 0.26)
    put(x, chiado(1.2), 0.56, 0.42)
    put(x, trinco(0.8), 1.12, 0.85)
    put(x, unit(servo(3.0, 58, 132, 0.2)) * curve([(0, 0), (0.3, 1), (2.7, 0.9), (3.0, 0)], 3.0), 1.27, 0.2)
    put(x, arrasto(3.0), 1.28, 0.62)
    put(x, batida(1.0), 4.16, 0.95)
    put(x, chiado(0.5), 4.3, 0.16)
    save('VaultOpen', room(low(x, 9000), 1.1, 0.16), level=0.24)


def fecha():
    fresh('VaultClose')
    x = blank(5.2)
    for i in range(3): put(x, unit(beep(880, 0.1)), i * 0.22, 0.14)
    put(x, unit(servo(2.4, 58, 140, 0.2)) * curve([(0, 0), (0.3, 1), (2.2, 0.9), (2.4, 0)], 2.4), 0.12, 0.2)
    put(x, arrasto(2.4), 0.12, 0.62)
    put(x, batida(1.15), 2.5, 1.0)
    put(x, chiado(0.8), 2.75, 0.32)
    put(x, trinco(0.72), 3.2, 1.0)
    save('VaultClose', room(low(x, 9000), 1.1, 0.16), level=0.24)


def nega():
    fresh('CardDeny')
    x = blank(0.75)
    for at in (0.0, 0.2):
        tom = np.sign(np.sin(2 * np.pi * 196 * t(0.15))) + 0.6 * np.sign(np.sin(2 * np.pi * 233 * t(0.15)))
        put(x, unit(low(tom, 1900)) * np.clip(t(0.15) / 0.004, 0, 1) * np.clip((0.15 - t(0.15)) / 0.01, 0, 1), at, 0.6)
    put(x, trinco(1.3), 0.42, 0.35)
    save('CardDeny', x, level=0.2)


def papel(nome, ordem):
    fresh(nome)
    saida = []
    for k in range(2):
        length = 0.52
        x = blank(length)
        for i in range(26):
            at = (i / 26 * 0.4 + 0.03 * AUDIO_sons.rng.random()) if ordem else (0.36 * (i / 26) ** 1.4 + 0.02 * AUDIO_sons.rng.random())
            d = 0.012 + 0.03 * AUDIO_sons.rng.random()
            put(x, unit(band(noise(d), 1100 + 900 * AUDIO_sons.rng.random(), 8200) * np.exp(-t(d) / (d * 0.35))), at, 0.12 + 0.34 * AUDIO_sons.rng.random() * np.sin(np.pi * min(1, at / 0.42)))
        x += unit(band(noise(length), 1500, 6500)) * 0.16 * curve([(0, 0), (0.12, 1), (0.3, 0.55), (length, 0)], length)
        put(x, thud(0.08, 170, 0.014), 0.38 if ordem else 0.02, 0.2)
        saida.append(x)
    save(nome, saida, level=0.17)


def achado():
    fresh('PaperFound')
    length = 4.4
    x = blank(length)
    for at, f, g in ((0.0, 220.0, 0.5), (0.55, 261.63, 0.42), (1.15, 233.08, 0.5)):
        put(x, ring(length - at, [f, f * 2.003, f * 3.01, f * 4.2], 1.15, [1, 0.45, 0.2, 0.08], strike=0.012), at, g)
    baixo = np.sin(2 * np.pi * 55 * t(length)) + 0.4 * np.sin(2 * np.pi * 110.4 * t(length))
    x += unit(baixo) * 0.22 * curve([(0, 0), (1.2, 1), (2.6, 0.7), (length, 0)], length)
    for at in (1.9, 2.75, 3.2): put(x, ring(0.5, [1244 + at * 40, 2410], 0.07, [1, 0.3]), at, 0.07)
    save('PaperFound', room(low(x, 5200), 1.8, 0.3), level=0.2)


if __name__ == '__main__':
    for make in (abre, fecha, nega, lambda: papel('PaperOpen', True), lambda: papel('PaperClose', False), achado): make()
