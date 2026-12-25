from TRAJE_fofos import *
from TRAJE_anime import *
from TRAJE_militar import *

everything = lambda slot, glove=None: {'tronco': [(0, 9, slot)], 'braco': [(0.02, 9, slot)] + ([(-9, 0.02, glove)] if glove else []), 'perna': [(-9, 9, slot)]}
trajes = {
    1: (dinosaur, everything('outfitMint'), None, 'outfitMint', 0.022),
    2: (bear, everything('outfitCaramel'), None, 'outfitCaramel', 0.03),
    3: (school, {'tronco': [(0, 0.955, 'outfitNavyDeep'), (0.955, 9, 'outfitSuit')], 'braco': [(0.02, 9, 'outfitSuit')], 'perna': [(-9, 0.42, 'white'), (0.352, 0.366, 'outfitNavy'), (0.326, 0.34, 'outfitNavy'), (0.535, 9, 'outfitNavyDeep')]}, None, 'outfitSuit', 0.022),
    4: (kimono, {'tronco': [(0, 9, 'outfitPlum')], 'braco': [(0.1, 9, 'outfitPlum')], 'perna': [(-9, 0.2, 'white'), (0.2, 9, 'outfitPlum')]}, None, 'outfitPlum', 0.03),
    5: (ninja, everything('outfitInk', 'outfitInkSoft'), 'outfitInkSoft', 'outfitInk', 0.02),
    6: (overcoat, {'tronco': [(0, 0.93, 'outfitInkSoft'), (0.93, 9, 'outfitInk')], 'braco': [(-9, 0.02, 'outfitInkSoft'), (0.02, 9, 'outfitInk')], 'perna': [(-9, 9, 'outfitInkSoft')]}, 'outfitInkSoft', 'outfitInk', 0.022),
    7: (gala, {'tronco': [(0, 0.9, 'outfitNavy'), (0.9, 9, 'outfitSuit')], 'braco': [(-9, 0.02, 'white'), (0.02, 9, 'outfitSuit')], 'perna': [(-9, 0.36, 'outfitInk'), (0.36, 9, 'outfitNavy')]}, 'white', 'outfitSuit', 0.014),
    8: (leaves, everything('outfitLeafDeep'), None, 'outfitLeafDeep', 0.004),
    9: (knight, everything('outfitSteelDeep', 'outfitSteelDeep'), 'outfitSteelDeep', 'outfitSteelDeep', 0.006),
    10: (astronaut, everything('outfitSuitShade', 'outfitSuitShade'), 'outfitSuitShade', 'outfitSuit', 0.036),
}
