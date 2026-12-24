from ZONAS_kit import *
import ZM_props as px
import ZM_tundra_pecas as tz

itens = {}


def item(nome, alcance, peso, reto=False, vira=0):
    def liga(f):
        itens[nome] = (f, alcance, peso, reto, vira)
        return f
    return liga


@item('fungos', 1.2, 2.4)
def _(k):
    px.fungo(0, -0.03, 0, 0, 3, n=4, h=0.7, cor='BossReserved05', luz='CoreBlue', aceso=False, pe_='WinterShade', terra='SlateDark')
    px.fungo(0.8, -0.03, 0.5, 120, 5, n=3, h=0.4, cor='BossReserved05', luz='CoreBlue', aceso=False, pe_='WinterShade', terra='SlateDark')


@item('planta', 1.0, 2.0)
def _(k):
    tz.planta_mutante(0, 0, 0, 0, 7, h=1.6, folhas=8)
    tz.planta_mutante(0.7, 0, 0.4, 90, 8, h=1.0, folhas=6, flor=False)


def faz(nome):
    comeca('tundra')
    Kit.pecas.clear()
    kits = [Kit(t + ';peca') for t in ('malha', 'brilho', 'vidro', 'cristal')]
    px.usar(*kits)
    f, alcance, peso, reto, vira = itens[nome]
    f(kits[0])
    spot('entulho', 0, 0, 0, 0 if reto else 1, (alcance, peso, vira), nome)
    for q in kits: q.bake(34 if q.name[0] in 'mc' else None)
    solids_to_objects()
    export('DEADZONE/tundra_l_' + nome)


if __name__ == '__main__':
    for nome in [a for a in args() if a in itens] or itens: faz(nome)
