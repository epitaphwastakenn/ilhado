import sys, os, re, math, importlib, traceback
from OFICINA import *
import OFICINA_acervo_tundra
from OFICINA_acervo import acervo, desenha, medida, confere_peca
from ABISMO_foto import acende_materiais, ambiente, chao_foto, foto

nomes = [a for a in args() if not a.startswith('-')]
meus = [n for q in ('casa', 'familia', 'rua') for n in re.findall(r"^@(?:cid|fino)\('([a-z_]+)'", open(os.path.join(root, 'Modelagem', 'OFICINA_acervo_tundra_%s.py' % q), encoding='utf8').read(), re.M)]
nomes = nomes[0].split(',') if nomes else meus
saida = os.path.join(root, 'shots', 'provas')
os.makedirs(saida, exist_ok=True)
log = open(os.path.join(saida, 'log.txt'), 'w', encoding='utf8')


def diz(*t):
    print(*t)
    print(*t, file=log, flush=True)


if '-lugar' in args():
    try:
        velhos, sys.argv = sys.argv, sys.argv[:sys.argv.index('--')] + ['--', 'prova_tundra', '-mesmo', '-so=1_']
        exec(compile(open(os.path.join(root, 'Modelagem', 'LUGAR_prova_tundra.py'), encoding='utf8').read(), 'prova', 'exec'), dict(__name__='prova'))
    except Exception: diz('QUEBROU lugar', traceback.format_exc())
    sys.argv = velhos
    diz('LUGAR')
for n in nomes:
    try:
        p = acervo[n]
        erros = [] if '-semconfere' in args() else confere_peca(n)
        for s in range(p.variantes):
            comeca()
            b = bloco('vitrine')
            desenha(b, n, 0, 0, 0, 0, s)
            m, tri = medida(b), b.triangulos()
            fecha('vitrine', exporta=False)
            export('PROVA/%s_%d' % (n, s), [o for o in bpy.context.scene.objects if not o.name.startswith('previa')])
            diz('PROP %-20s %d %6d tri  decl %.2f %.2f %.2f  x %.2f %.2f y %.2f %.2f z %.2f %.2f' % (n, s, tri, p.w, p.d, p.h, m[0], m[3], m[1], m[4], m[2], m[5]))
            if '-semfoto' in args() or s and '-todas' not in args(): continue
            acende_materiais()
            ambiente('estudio')
            c, r = tuple((m[i] + m[i + 3]) / 2 for i in range(3)), math.dist(m[:3], m[3:]) / 2
            d = r / math.sin(math.radians(15)) * 0.62
            for v, (ga, ge) in enumerate(((28, 12), (-150, 22), (30, -38))):
                a, e = math.radians(ga), math.radians(ge)
                foto(os.path.join(saida, '%s_%d_%d' % (n, s, v)), (c[0] + math.sin(a) * math.cos(e) * d, c[1] + math.sin(e) * d, c[2] + math.cos(a) * math.cos(e) * d), c, 30, (420, 420))
        for e in erros: diz('DEFEITO', e)
    except Exception:
        diz('QUEBROU', n, traceback.format_exc())
diz('FIM')
