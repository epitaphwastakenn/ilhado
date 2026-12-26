import os, re

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
glowing = {'Fire', 'Ember', 'Neon', 'Electric', 'Magic', 'LichGlow', 'Flash', 'Xp', 'AlienGlowMid', 'AlienGlowDeep', 'DrillHot', 'DrillCore'}
text = open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
names = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', text, re.S).group(1))
values = re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', text.split('colors', 1)[1])
palette = {name: tuple(int(c) for c in value) for name, value in zip(names, values)}
