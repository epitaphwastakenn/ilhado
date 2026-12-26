import os, sys
root_here = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.environ.setdefault('ILHADO_PARTS', os.path.join(root_here, 'Logs/CharacterParts.bytes'))
import TRAJE_corpo as B
B.groups += ['CosmeticOutfit', 'CosmeticHair', 'CosmeticHairUnderHat', 'ViewSleeveRight', 'ViewSleeveLeft', 'Shoes', 'CosmeticTop', 'CosmeticTopSnug', 'CosmeticJacket', 'CosmeticPants', 'CosmeticPantsSnug', 'CosmeticShoes']
import TRAJE_foto as F
from TRAJE_foto import *
import SILHUETA_corpo as S

skin = (232, 178, 138)
all_names = {}
for f in ('CharacterLook', 'CharacterLookOutfits', 'CharacterLookPieces'): all_names.update({n: int(v) for n, v in re.findall(r'public const int (\w+) = (\d+);', open(os.path.join(root_here, 'Assets/Ilhado/Scripts/Player', f + '.cs'), encoding='utf8').read())})
F.skin_tone = skin
cloth = (96, 100, 112)
top_tone = (232, 104, 128)
brief = (70, 112, 214)
tints = {'shirt': (196, 72, 66), 'pants': (92, 97, 110)}


def shade(c, k): return tuple(int(v * k) for v in c)


def colour(slot, wear):
    names = all_names
    table = {}
    for name in ('shirt', 'pants', 'jacket', 'shoes'):
        base = wear.get(name + 'Tint', tints.get(name, (120, 90, 70)))
        for suffix, k in (('', 1), ('Trim', 0.76), ('Dark', 0.58)):
            if name + suffix in names: table[names[name + suffix]] = shade(base, k)
    table[names['fabric']] = wear.get('brief', brief)
    table[names['fabricShade']] = shade(wear.get('brief', brief), 0.76)
    table[names['fabricTrim']] = (240, 240, 246)
    if isinstance(slot, str): slot = names[slot]
    if slot in table: return table[slot]
    return tone(slot)


def zone(name, along, x, wear):
    c = skin
    if name.startswith('perna'):
        if 'pants' in wear: c = wear.get('pantsTint', tints['pants']) if wear['pants'] % 64 not in (1, 8) or along > 0.53 else skin
        elif along > wear.get('hem', 0.6): c = wear.get('brief', brief)
    elif name == 'tronco':
        if 'shirt' in wear and along > 0.955: c = wear.get('shirtTint', tints['shirt'])
        elif 'pants' in wear and along < 0.955: c = wear.get('pantsTint', tints['pants'])
        elif 'pants' not in wear and along < 0.93: c = wear.get('brief', brief)
        elif wear.get('top') and 1.09 < along < 1.275: c = top_tone
    elif name.startswith('braco') and 'shirt' in wear and wear['shirt'] % 64 != 7:
        if along > 0.338 or wear['shirt'] % 64 not in (0, 6, 11): c = wear.get('shirtTint', tints['shirt'])
    return c


def piece(key, wear):
    m = library[key]
    colors = []
    centre = m['uv'][m['t']].mean(1)
    cache = {}
    for i in range(len(m['t'])):
        at = (round(centre[i, 0], 1), round(centre[i, 1], 1))
        if at not in cache:
            s = slot_of(centre[i])
            if s == 'cabelo': c = wear.get('hairTone', hair_tone)
            elif s == 'barba': c = hair_tone
            elif s == 'cabeca': c = skin
            elif isinstance(s, str): c = zone(s, region_along(s, centre[i]), 0, wear)
            else: c = colour(s, wear)
            cache[at] = c
        colors.append(cache[at])
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(colors, float), tag=key[0])


low_slots = {n for n in all_names if re.match('(shirt|pants|jacket|shoes)(Trim|Dark)?$', n)}


def someone(**wear):
    keys = [('Body', 0), ('EyeRight', wear.get('eyes', 0)), ('EyeLeft', wear.get('eyes', 0)), ('Brows', wear.get('brows', 0)), ('Nose', wear.get('nose', 0)), ('Mouth', wear.get('mouth', 0)), ('Ears', 0)]
    if wear.get('hair', 1): keys.append(('Hair', wear.get('hair', 1)))
    if 'pants' in wear: keys.append(('Pants', wear['pants']))
    elif 'novas' not in wear: keys.append(('Underwear', wear.get('under', 0)))
    if 'pants' not in wear or wear['pants'] % 64 == 1: keys += [('FootRight', 0), ('FootLeft', 0)]
    for name, group in (('shirt', 'Shirt'), ('vest', 'Vest'), ('pack', 'Backpack'), ('straps', 'Straps'), ('outfit', 'CosmeticOutfit')):
        if name in wear: keys.append((group, wear[name]))
    made = [piece(k, wear) for k in keys if k in library]
    for group, variant in wear.get('novas', ()):
        m = borrow().get((group, variant))
        if m is not None: made.append(dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array([colour(s, wear) if s in low_slots else tone(all_names.get(s, slot_names.get(s, 87))) for s in m['s']], float), tag=group))
    return made


def stand(items, pose='parado', kind=0, look=0, old=False):
    shape = S.Shape(kind, look, old)
    m = S.posed(pose, shape)
    out = []
    for item in items:
        p, n = shape.apply(item['p'], item['n'], item['w'])
        p, n = skinned(p, n, item['w'], m)
        out.append(dict(item, p=p, n=n))
    return out


hip = dict(center=(0, 0.72, 0), span=0.95, size=(330, 420))
whole = dict(center=(0, 0.93, 0), span=2.0, size=(270, 520))
bust = dict(center=(0, 1.2, 0), span=1.0, size=(360, 420))
views = ((0, 5), (38, 8), (90, 5), (180, 7))


def load_pieces(path):
    if not os.path.exists(path): return {}
    data = open(path, 'rb').read()
    at = 4
    total = struct.unpack_from('<i', data, at)[0]
    at += 4
    names = []
    for _ in range(total):
        size = struct.unpack_from('<i', data, at)[0]
        names.append(data[at + 4:at + 4 + size].decode())
        at += 4 + size
    count = struct.unpack_from('<i', data, at)[0]
    at += 4
    kind_ = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('s', 'u1'), ('b', 'u1', 4), ('w', 'u1', 4)])
    out = {}
    for _ in range(count):
        group, variant, points, corners = struct.unpack_from('<BBii', data, at)
        at += 10
        rows = np.frombuffer(data, kind_, points, at)
        at += points * kind_.itemsize
        tris = np.frombuffer(data, '<u2', corners, at).reshape(-1, 3).astype(int)
        at += corners * 2
        weights = np.zeros((points, bone_count))
        for k in range(4): np.add.at(weights, (np.arange(points), rows['b'][:, k]), rows['w'][:, k] / 255.0)
        weights /= np.maximum(1e-6, weights.sum(1, keepdims=True))
        tones = [names[i] for i in rows['s']]
        out[B.groups[group], variant] = dict(p=rows['p'] / 12000.0, n=unit(rows['n'].astype(float)), w=weights, t=tris, s=[tones[a] for a in tris[:, 0]])
    return out


others = {}


def borrow():
    if not others:
        for name in ('CALCAS', 'CAMISAS', 'JAQUETAS', 'TRAJEPECAS'):
            folder = os.path.join(root_here, '..', name, 'Assets/Ilhado/Modelos/COSM')
            if os.path.isdir(folder):
                for f in os.listdir(folder):
                    if f.startswith('pecas_') and f.endswith('.bytes'): others.update(load_pieces(os.path.join(folder, f)))
    return others
