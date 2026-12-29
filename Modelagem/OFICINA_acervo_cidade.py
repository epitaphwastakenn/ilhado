from OFICINA_acervo_cidade_kit import *
import importlib

partes = ('casa', 'loja', 'saude', 'ordem', 'rua', 'bordo')
modulosCidade = {n: importlib.import_module('OFICINA_acervo_cidade_' + n) for n in partes}
from OFICINA_acervo_cidade_loja import letreiro, neon, toldo, placaRua

titulos = {'casa': 'Casa', 'loja': 'Comércio', 'saude': 'Hospital', 'ordem': 'Delegacia, prefeitura e hotel', 'rua': 'Rua e porto', 'bordo': 'Navio'}
cabeca = '''# Acervo da cidade costeira (anos 70 a 90)

`OFICINA` já carrega tudo. Medidas em metros: largura x profundidade x altura. `(t: y)` = altura dos tampos. A frente é +z. `semente=` escolhe a variante (cor). Fotos: `v8/I_ACERVO/shots/blender/acervo/cid_*.png`. Conferir ou fotografar: `tools/blender8.sh <FRENTE> Modelagem/OFICINA_acervo_cidade_<grupo>.py [peca] [semfoto]`.

- Peça marcada `luz (x, y, z)`: acende sozinha, já com cor e força próprias (como as tochas). Para mudar: `s.poe(nome, x, z, cor='LumeCyan', alcance=6, forca=1.5)`.
- Texto e medida livres (devolvem o nome da peça): `from OFICINA_acervo_cidade import letreiro, neon, toldo, placaRua`
  - `s.encosta(letreiro('PADARIA SOL', 2.4, 0.6, 'TimberRed', 'PlasterCream', 'PlasterOchre', 'frase menor'), 'n', u, y=3)`: texto, largura, altura, fundo, letra, borda, frase
  - `neon('BAR', 1.8, 0.5, 'Neon', 'LumeCyan')`: texto, largura, altura, cor do texto, cor do aro (use `Neon LumeCyan HotSpark LightBladeRed LightBladeGreen LumeViolet`)
  - `toldo(3.0, 1.2, 'ClothRed')`: largura, quanto sai da parede, cor (listrado com branco); y 0 = ponta da franja, a 2,2 m ou mais do chão
  - `placaRua('AVENIDA CENTRAL')`
- Peça que falta: crie no seu `OFICINA_acervo_cidade_<frente>.py` com `from OFICINA_acervo_cidade_kit import *` e `@cid('nome', w, d, h, 'para que serve')`; `trabalha(__file__, {'folha': ['nome']})` mede, confere e fotografa.
'''


def lista():
    texto = cabeca
    for n in partes:
        texto += '\n## %s\n\n' % titulos[n]
        for nomes in modulosCidade[n].grupos.values():
            for q in nomes:
                p = acervo[q]
                extra = ', ocupa %g x %g no chão' % (p.pegada[3] - p.pegada[0], p.pegada[5] - p.pegada[2]) if p.pegada else ''
                extra += ' (t: %s)' % ', '.join('%g' % t[0] for t in p.tampos) if p.tampos else ''
                extra += ', sem colisão' if p.solido is None else ''
                extra += ', %d variantes' % p.variantes if p.variantes > 1 else ''
                extra += ', luz (%s)' % ', '.join('%g' % v for v in chamas[q]) if q in chamas else ''
                texto += '- `%s` %g x %g x %g, %s%s: %s\n' % (q, p.w, p.d, p.h, p.onde, extra, descricoes[q])
    return texto


if __name__ == '__main__':
    lugar = os.path.normpath(os.path.join(root, '../../docs/mapa80/acervo-cidade.md'))
    open(lugar, 'w', encoding='utf8', newline='\n').write(lista())
    print('PECAS', sum(len(g) for m in modulosCidade.values() for g in m.grupos.values()), lugar)
