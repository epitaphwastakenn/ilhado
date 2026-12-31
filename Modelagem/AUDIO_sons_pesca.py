import AUDIO_sons as A
from AUDIO_sons import *


@sound('ReelClick')
def reel_click():
    out = []
    for k in range(5):
        x = blank(0.06)
        f = [1180, 1240, 1130, 1290, 1205][k]
        put(x, ring(0.045, [f, f * 1.62, f * 2.71], 0.007, [1, 0.6, 0.3], 0.0002), 0.001, 0.8)
        put(x, high(white(0.004), 1800) * drop(0.004, 0.0012) * 0.45, 0)
        put(x, low(white(0.02), 420) * drop(0.02, 0.006) * 0.9, 0.002)
        put(x, ring(0.03, [f * 0.83, f * 1.4], 0.004, [0.6, 0.3], 0.0002), 0.013, 0.35)
        out.append(x)
    save('ReelClick', out, level=0.24, fade=0.01)


if __name__ == '__main__': reel_click()
