import ctypes, hashlib, os, shutil, subprocess
import numpy as np

raiz = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
grande = ctypes.c_size_t
aponta = ctypes.c_void_p


def guarda():
    perto = os.path.join(os.path.dirname(os.path.dirname(raiz)), 'cache')
    onde = os.path.join(perto if os.path.isdir(perto) else os.path.join(raiz, 'Logs'), 'nucleo')
    os.makedirs(onde, exist_ok=True)
    return onde


def abre():
    fonte = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'OFICINA_nucleo.rs')
    with open(fonte, 'rb') as f: soma = hashlib.sha256(f.read().replace(b'\r\n', b'\n')).hexdigest()[:16]
    pronta = os.path.join(guarda(), 'nucleo_%s.dll' % soma)
    if not os.path.exists(pronta):
        rustc = shutil.which('rustc') or os.path.join(os.path.expanduser('~'), '.cargo', 'bin', 'rustc.exe')
        nova = '%s.%d.dll' % (pronta[:-4], os.getpid())
        r = subprocess.run([rustc, '-O', '-C', 'target-cpu=x86-64-v2', '--crate-type', 'cdylib', '-A', 'warnings', fonte, '-o', nova], capture_output=True, text=True)
        if not os.path.exists(nova): raise RuntimeError('o nucleo nao compilou: ' + r.stderr[-800:])
        try: os.replace(nova, pronta)
        except OSError: pass
        for resto in ('.lib', '.exp', '.dll.lib', '.dll.exp', '.pdb'):
            if os.path.exists(nova[:-4] + resto): os.remove(nova[:-4] + resto)
    q = ctypes.CDLL(pronta)
    q.cria.restype, q.furos.restype, q.contatos.restype, q.cascas.restype = aponta, grande, grande, ctypes.c_int
    return q


biblioteca = None


def nucleo():
    global biblioteca
    if biblioteca is None: biblioteca = abre()
    return biblioteca


def de(a, tipo): return np.ascontiguousarray(a, tipo)


def p(a): return aponta(a.ctypes.data)


def cascas(T, parte, longe=600):
    T, parte, g = de(T, np.float64), de(parte, np.int32), np.zeros(len(T), np.int32)
    n = nucleo().cascas(p(T), p(parte), grande(len(T)), ctypes.c_int64(longe), p(g))
    return g, n


class Malha:
    def __init__(self, T, g):
        self.T, self.g = de(T, np.float64), de(g, np.int32)
        self.n = int(self.g.max()) + 1 if len(self.g) else 0
        self.q = aponta(nucleo().cria(p(self.T), p(self.g), grande(len(self.T))))

    def __del__(self):
        if getattr(self, 'q', None): nucleo().solta(self.q)

    def raios(self, P, D, fora=None, modo=0):
        P, D = de(P, np.float64), de(D, np.float64)
        fora = np.full(len(P), -9, np.int32) if fora is None else de(np.broadcast_to(fora, len(P)), np.int32)
        k, t = np.empty(len(P)), np.empty(len(P), np.int32)
        nucleo().raios(self.q, p(P), p(D), p(fora), ctypes.c_int(modo), grande(len(P)), p(k), p(t))
        return k, t

    def furos(self, P, D):
        P, D, cap = de(P, np.float64), de(D, np.float64), max(1000, len(P) * 12)
        while True:
            quem, k, t = np.empty(cap, np.int32), np.empty(cap), np.empty(cap, np.int32)
            n = nucleo().furos(self.q, p(P), p(D), grande(len(P)), grande(cap), p(quem), p(k), p(t))
            if n <= cap: return quem[:n], k[:n], t[:n]
            cap = n

    def perto(self, P, r, fora=None):
        P = de(P, np.float64)
        fora = np.full(len(P), -9, np.int32) if fora is None else de(np.broadcast_to(fora, len(P)), np.int32)
        d, t = np.empty(len(P)), np.empty(len(P), np.int32)
        nucleo().perto(self.q, p(P), p(fora), ctypes.c_double(r), grande(len(P)), p(d), p(t))
        return d, t

    def contatos_de(self, P, r):
        lo, hi = self.T.min(axis=1), self.T.max(axis=1)
        ts = np.where(((lo < P + r) & (hi > P - r)).all(axis=1))[0]
        return [g for g in np.unique(self.g[ts]) if Malha(self.T[ts][self.g[ts] == g], self.g[ts][self.g[ts] == g]).perto(np.array([P]), r)[1][0] >= 0]

    def dentro(self, P, fora=None):
        P = de(P, np.float64)
        fora = np.full(len(P), -9, np.int32) if fora is None else de(np.broadcast_to(fora, len(P)), np.int32)
        s = np.empty(len(P), np.uint8)
        nucleo().dentro(self.q, p(P), p(fora), grande(len(P)), p(s))
        return s.astype(bool)

    def contatos(self, tol):
        cap = max(4000, self.n * 24)
        while True:
            par, onde, d = np.empty((cap, 2), np.int32), np.empty((cap, 3)), np.empty(cap)
            n = nucleo().contatos(self.q, grande(self.n), ctypes.c_double(tol), grande(cap), p(par), p(onde), p(d))
            if n <= cap: return par[:n], onde[:n], d[:n]
            cap = n

    def varas(self, tol):
        s = np.zeros((self.n, 18))
        nucleo().varas(self.q, grande(self.n), ctypes.c_double(tol), p(s))
        return s
